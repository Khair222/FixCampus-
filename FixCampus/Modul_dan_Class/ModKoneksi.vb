Option Strict On
Option Explicit On

Imports System.Globalization
Imports System.IO
Imports System.Net.Http
Imports System.Text.Json
Imports System.Threading.Tasks

' =====================================================================
' ModKoneksi  (versi aman - Supabase)
' Aplikasi TIDAK lagi terhubung langsung ke PostgreSQL dan tidak menyimpan
' password database. Yang dipakai hanya:
'   - Project URL + publishable key (appsettings.json, aman dilihat orang)
'   - Supabase Auth untuk login
'   - Fungsi fc_* di database (RPC). Semua tabel terkunci; setiap fungsi
'     memeriksa siapa yang login dan apa rolenya.
' Panggilan ke Supabase berjalan di thread terpisah lalu ditunggu, supaya
' form-form lama tetap bisa memanggilnya secara biasa (tanpa Async/Await).
' =====================================================================
Public Module ModKoneksi
    ' Versi fungsi database yang dibutuhkan aplikasi (lihat fc_versi di FixCampus-Supabase-Aman.sql)
    Public Const VersiSkema As Integer = 7

    Public Property SqlStateTerakhir As String = ""
    Public Property PesanErrorTerakhir As String = ""
    ' True bila panggilan RPC terakhir berhasil (membedakan "hasil kosong" dan "gagal")
    Public Property RpcBerhasil As Boolean = False

    Private klienAktif As Supabase.Client = Nothing
    Private ReadOnly kunciKlien As New Object()

    ' ------------------------------ PENGATURAN ------------------------------
    ' appsettings.json:
    ' { "Supabase": { "Url": "https://xxxx.supabase.co", "Key": "sb_publishable_..." } }
    Private Function BacaPengaturan(ByRef url As String, ByRef key As String) As Boolean
        url = "" : key = ""
        Dim lokasiFile As String = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "appsettings.json")
        If Not File.Exists(lokasiFile) Then Return False
        Using dokumen As JsonDocument = JsonDocument.Parse(File.ReadAllText(lokasiFile))
            Dim bagian As JsonElement
            If Not dokumen.RootElement.TryGetProperty("Supabase", bagian) Then Return False
            Dim nilai As JsonElement
            If bagian.TryGetProperty("Url", nilai) Then url = If(nilai.GetString(), "").Trim()
            If bagian.TryGetProperty("Key", nilai) Then key = If(nilai.GetString(), "").Trim()
        End Using
        Return url <> "" AndAlso key <> ""
    End Function

    Public Function AdaKonfigurasi() As Boolean
        Try
            Dim url As String = "", key As String = ""
            Return BacaPengaturan(url, key)
        Catch ex As Exception
            Return False
        End Try
    End Function

    ' Menjalankan pekerjaan async Supabase di thread pool lalu menunggu hasilnya.
    ' Task.Run mencegah deadlock dengan thread UI WinForms.
    Private Function Tunggu(Of T)(kerja As Func(Of Task(Of T))) As T
        Return Task.Run(kerja).GetAwaiter().GetResult()
    End Function

    Private Function Klien() As Supabase.Client
        SyncLock kunciKlien
            If klienAktif Is Nothing Then
                Dim url As String = "", key As String = ""
                If Not BacaPengaturan(url, key) Then
                    Throw New InvalidOperationException("File appsettings.json belum berisi Supabase Url dan Key.")
                End If
                Dim opsi As New Supabase.SupabaseOptions With {
                    .AutoConnectRealtime = False,
                    .AutoRefreshToken = True
                }
                Dim baru As New Supabase.Client(url, key, opsi)
                Tunggu(Function() baru.InitializeAsync())
                klienAktif = baru
            End If
            Return klienAktif
        End SyncLock
    End Function

    ' Cek koneksi + versi fungsi database. Menampilkan pesan bila gagal.
    Public Function TesKoneksi() As Boolean
        If Not AdaKonfigurasi() Then
            MessageBox.Show("File appsettings.json belum diisi Supabase Url dan Key (publishable key).",
                            "Koneksi Supabase", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If
        Dim versi As Object = RpcNilaiDiam("fc_versi")
        If Not RpcBerhasil Then
            If PesanErrorTerakhir.Contains("fc_versi") OrElse SqlStateTerakhir = "PGRST202" OrElse SqlStateTerakhir = "42883" Then
                MessageBox.Show("Fungsi database FixCampus belum dipasang." & vbCrLf &
                                "Jalankan file FixCampus-Supabase-Aman.sql di Supabase SQL Editor.",
                                "Database Perlu Diperbarui", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Else
                MessageBox.Show("Tidak dapat terhubung ke Supabase. Periksa koneksi internet dan isi appsettings.json." &
                                vbCrLf & vbCrLf & PesanErrorTerakhir,
                                "Koneksi Supabase", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
            Return False
        End If
        If KeInteger(versi, 0) < VersiSkema Then
            MessageBox.Show("Fungsi database FixCampus masih versi lama." & vbCrLf &
                            "Jalankan ulang file FixCampus-Supabase-Aman.sql di Supabase SQL Editor.",
                            "Database Perlu Diperbarui", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If
        Return True
    End Function

    ' ------------------------------ LOGIN ------------------------------
    ' Hasil: "" berhasil, "PASSWORD_SALAH", "AKUN_NONAKTIF", "KONEKSI", atau pesan lain
    Public Function Masuk(email As String, password As String) As String
        PesanErrorTerakhir = ""
        Try
            Dim c As Supabase.Client = Klien()
            Dim sesi As Object = Tunggu(Function() c.Auth.SignIn(email, password))
            If sesi Is Nothing Then Return "PASSWORD_SALAH"
            Return ""
        Catch ex As Exception
            PesanErrorTerakhir = PesanDariException(ex)
            Dim teks As String = (ex.Message & " " & PesanErrorTerakhir).ToLowerInvariant()
            If teks.Contains("banned") Then Return "AKUN_NONAKTIF"
            If teks.Contains("invalid login") OrElse teks.Contains("invalid_credentials") OrElse teks.Contains("invalid_grant") OrElse
               teks.Contains("invalid credentials") Then Return "PASSWORD_SALAH"
            If AdaGangguanJaringan(ex) Then Return "KONEKSI"
            Return PesanErrorTerakhir
        End Try
    End Function

    Public Sub Keluar()
        Try
            If klienAktif IsNot Nothing AndAlso klienAktif.Auth.CurrentSession IsNot Nothing Then
                Dim c As Supabase.Client = klienAktif
                Tunggu(Function() KeluarAsync(c))
            End If
        Catch ex As Exception
            ' Sesi lokal tetap dianggap selesai walau server tidak terjangkau
        End Try
    End Sub

    Private Async Function KeluarAsync(c As Supabase.Client) As Task(Of Boolean)
        ' Local: hanya sesi di komputer ini (akun yang sama di komputer lain tetap login)
        Await c.Auth.SignOut(Supabase.Gotrue.Constants.SignOutScope.Local)
        Return True
    End Function

    ' ------------------------------ RPC ------------------------------
    ' pasangan = nama1, nilai1, nama2, nilai2, ...  (nama = nama parameter fungsi, mis. "p_cari")
    Private Function BuatParameter(pasangan() As Object) As Dictionary(Of String, Object)
        Dim hasil As New Dictionary(Of String, Object)()
        If pasangan Is Nothing Then Return hasil
        For i As Integer = 0 To pasangan.Length - 2 Step 2
            Dim nilai As Object = pasangan(i + 1)
            If TypeOf nilai Is Date Then
                nilai = DirectCast(nilai, Date).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
            ElseIf TypeOf nilai Is Byte() Then
                nilai = Convert.ToBase64String(DirectCast(nilai, Byte()))
            ElseIf TypeOf nilai Is DBNull Then
                nilai = Nothing
            End If
            hasil(Convert.ToString(pasangan(i))) = nilai
        Next
        Return hasil
    End Function

    ' Memanggil fungsi database; hasilnya teks JSON. Nothing bila gagal.
    Private Function PanggilRpc(nama As String, tampilkan As Boolean, pasangan() As Object) As String
        SqlStateTerakhir = ""
        PesanErrorTerakhir = ""
        RpcBerhasil = False
        Try
            Dim c As Supabase.Client = Klien()
            Dim parameter As Dictionary(Of String, Object) = BuatParameter(pasangan)
            Dim respon As Supabase.Postgrest.Responses.BaseResponse = Tunggu(Function() c.Rpc(nama, parameter))
            RpcBerhasil = True
            Return If(respon Is Nothing, "", If(respon.Content, ""))
        Catch ex As Exception
            PesanErrorTerakhir = PesanDariException(ex)
            If tampilkan Then
                If AdaGangguanJaringan(ex) Then
                    MessageBox.Show("Tidak dapat terhubung ke Supabase. Periksa koneksi internet lalu coba lagi.", "Koneksi",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Else
                    MessageBox.Show(PesanErrorTerakhir, "FixCampus", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
            End If
            Return Nothing
        End Try
    End Function

    ' Pesan yang bisa dibaca dari error Supabase. Error PostgREST berbentuk
    ' JSON {"code":"P0001","message":"..."}; pesan dari fungsi fc_* sudah berbahasa Indonesia.
    Private Function PesanDariException(ex As Exception) As String
        Dim teks As String = If(ex.Message, "")
        Dim awal As Integer = teks.IndexOf("{"c)
        If awal >= 0 Then
            Try
                Using dok As JsonDocument = JsonDocument.Parse(teks.Substring(awal))
                    Dim akar As JsonElement = dok.RootElement
                    Dim nilai As JsonElement
                    If akar.ValueKind = JsonValueKind.Object Then
                        If akar.TryGetProperty("code", nilai) AndAlso nilai.ValueKind = JsonValueKind.String Then SqlStateTerakhir = If(nilai.GetString(), "")
                        For Each kunci As String In {"message", "msg", "error_description", "error"}
                            If akar.TryGetProperty(kunci, nilai) AndAlso nilai.ValueKind = JsonValueKind.String Then
                                Return If(nilai.GetString(), teks)
                            End If
                        Next
                    End If
                End Using
            Catch
                ' bukan JSON: pakai teks apa adanya
            End Try
        End If
        If ex.InnerException IsNot Nothing AndAlso teks.Trim() = "" Then Return ex.InnerException.Message
        Return teks
    End Function

    Private Function AdaGangguanJaringan(ex As Exception) As Boolean
        Dim e As Exception = ex
        While e IsNot Nothing
            If TypeOf e Is HttpRequestException OrElse TypeOf e Is TaskCanceledException OrElse TypeOf e Is System.Net.Sockets.SocketException Then Return True
            e = e.InnerException
        End While
        Return False
    End Function

    ' Hasil berupa tabel (daftar data). kolomDefault dipakai bila hasil kosong supaya
    ' tabel tetap punya kolom yang dibutuhkan form (mis. untuk filter).
    Public Function RpcTabel(nama As String, kolomDefault As String, ParamArray pasangan() As Object) As DataTable
        Dim isi As String = PanggilRpc(nama, True, pasangan)
        If isi Is Nothing Then Return Nothing
        Return JsonKeTabel(isi, kolomDefault)
    End Function

    ' Satu baris (objek JSON). Nothing bila gagal atau tidak ada data.
    Public Function RpcBaris(nama As String, ParamArray pasangan() As Object) As DataRow
        Dim isi As String = PanggilRpc(nama, True, pasangan)
        If isi Is Nothing Then Return Nothing
        Dim dt As DataTable = JsonKeTabel(isi, "")
        If dt.Rows.Count = 0 Then Return Nothing
        Return dt.Rows(0)
    End Function

    Public Function RpcBarisDiam(nama As String, ParamArray pasangan() As Object) As DataRow
        Dim isi As String = PanggilRpc(nama, False, pasangan)
        If isi Is Nothing Then Return Nothing
        Dim dt As DataTable = JsonKeTabel(isi, "")
        If dt.Rows.Count = 0 Then Return Nothing
        Return dt.Rows(0)
    End Function

    ' Nilai tunggal: Long, Double, Boolean, String, atau Nothing
    Public Function RpcNilai(nama As String, ParamArray pasangan() As Object) As Object
        Return NilaiDariJson(PanggilRpc(nama, True, pasangan))
    End Function

    Public Function RpcNilaiDiam(nama As String, ParamArray pasangan() As Object) As Object
        Return NilaiDariJson(PanggilRpc(nama, False, pasangan))
    End Function

    Public Function RpcInteger(nama As String, nilaiGagal As Integer, ParamArray pasangan() As Object) As Integer
        Dim hasil As Object = RpcNilai(nama, pasangan)
        If Not RpcBerhasil Then Return nilaiGagal
        Return KeInteger(hasil, nilaiGagal)
    End Function

    Public Function RpcBoolean(nama As String, ParamArray pasangan() As Object) As Boolean
        Dim hasil As Object = RpcNilai(nama, pasangan)
        Return RpcBerhasil AndAlso TypeOf hasil Is Boolean AndAlso DirectCast(hasil, Boolean)
    End Function

    Public Function KeInteger(nilai As Object, cadangan As Integer) As Integer
        If nilai Is Nothing Then Return cadangan
        Dim angka As Integer
        If Integer.TryParse(Convert.ToString(nilai, CultureInfo.InvariantCulture), NumberStyles.Integer, CultureInfo.InvariantCulture, angka) Then Return angka
        Return cadangan
    End Function

    ' ------------------------------ JSON -> DataTable ------------------------------
    Private Function NilaiDariJson(isi As String) As Object
        If String.IsNullOrWhiteSpace(isi) Then Return Nothing
        Using dok As JsonDocument = JsonDocument.Parse(isi)
            Dim e As JsonElement = dok.RootElement
            Select Case e.ValueKind
                Case JsonValueKind.True : Return True
                Case JsonValueKind.False : Return False
                Case JsonValueKind.Number
                    Dim l As Long
                    If e.TryGetInt64(l) Then Return l
                    Return e.GetDouble()
                Case JsonValueKind.String : Return e.GetString()
                Case JsonValueKind.Null, JsonValueKind.Undefined : Return Nothing
                Case Else : Return e.GetRawText()
            End Select
        End Using
    End Function

    ' Tipe kolom ditentukan dari namanya supaya selalu konsisten (juga saat datanya kosong)
    Private Function TipeKolom(nama As String) As Type
        Select Case nama
            Case "aktif", "ada_foto", "ada_foto_kerusakan", "teknisi_aktif"
                Return GetType(Boolean)
            Case "id", "jumlah", "jumlah_unit", "menunggu", "diverifikasi", "ditugaskan", "selesai", "ditolak", "total",
                 "fasilitas_aktif", "fasilitas_nonaktif"
                Return GetType(Integer)
        End Select
        If nama.EndsWith("_id") Then Return GetType(Integer)
        If nama.StartsWith("tanggal_") OrElse nama.StartsWith("waktu_") OrElse nama.EndsWith("_pada") Then Return GetType(Date)
        Return GetType(String)
    End Function

    Private Sub PastikanKolom(dt As DataTable, nama As String)
        If nama <> "" AndAlso Not dt.Columns.Contains(nama) Then dt.Columns.Add(nama, TipeKolom(nama))
    End Sub

    Private Function JsonKeTabel(isi As String, kolomDefault As String) As DataTable
        Dim dt As New DataTable()
        For Each k As String In If(kolomDefault, "").Split(","c)
            PastikanKolom(dt, k.Trim())
        Next
        If String.IsNullOrWhiteSpace(isi) Then Return dt

        Using dok As JsonDocument = JsonDocument.Parse(isi)
            Dim akar As JsonElement = dok.RootElement
            Dim daftar As New List(Of JsonElement)()
            If akar.ValueKind = JsonValueKind.Array Then
                For Each el As JsonElement In akar.EnumerateArray()
                    daftar.Add(el)
                Next
            ElseIf akar.ValueKind = JsonValueKind.Object Then
                daftar.Add(akar)
            End If

            For Each el As JsonElement In daftar
                If el.ValueKind = JsonValueKind.Object Then
                    For Each p As JsonProperty In el.EnumerateObject()
                        PastikanKolom(dt, p.Name)
                    Next
                    Dim baris As DataRow = dt.NewRow()
                    For Each p As JsonProperty In el.EnumerateObject()
                        baris(p.Name) = NilaiKolom(p.Value, dt.Columns(p.Name).DataType)
                    Next
                    dt.Rows.Add(baris)
                Else
                    ' Daftar nilai tunggal, mis. ["FMIPA","Perpustakaan"]
                    PastikanKolom(dt, "nilai")
                    Dim baris As DataRow = dt.NewRow()
                    baris("nilai") = NilaiKolom(el, GetType(String))
                    dt.Rows.Add(baris)
                End If
            Next
        End Using
        Return dt
    End Function

    Private Function NilaiKolom(v As JsonElement, tipe As Type) As Object
        If v.ValueKind = JsonValueKind.Null OrElse v.ValueKind = JsonValueKind.Undefined Then Return DBNull.Value
        Try
            If tipe Is GetType(Boolean) Then
                If v.ValueKind = JsonValueKind.True Then Return True
                If v.ValueKind = JsonValueKind.False Then Return False
                Return Convert.ToBoolean(v.GetString(), CultureInfo.InvariantCulture)
            ElseIf tipe Is GetType(Integer) Then
                If v.ValueKind = JsonValueKind.Number Then Return CInt(v.GetInt64())
                Return Integer.Parse(v.GetString(), CultureInfo.InvariantCulture)
            ElseIf tipe Is GetType(Date) Then
                Dim teks As String = v.GetString()
                If teks.Length <= 10 Then
                    Return Date.ParseExact(teks, "yyyy-MM-dd", CultureInfo.InvariantCulture)
                End If
                ' TIMESTAMPTZ dari Supabase (UTC) diubah ke jam komputer (WIB)
                Return DateTimeOffset.Parse(teks, CultureInfo.InvariantCulture).LocalDateTime
            End If
        Catch
            ' Bila format tidak sesuai, nilai dikosongkan daripada membuat form error
            Return DBNull.Value
        End Try
        If v.ValueKind = JsonValueKind.String Then Return v.GetString()
        Return v.GetRawText()
    End Function
End Module
