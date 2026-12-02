Option Strict On
Option Explicit On

' =====================================================================
' ModPengguna (versi Supabase)
' Login memakai Supabase Auth. Data akun diambil & diubah lewat fungsi fc_*
' yang memeriksa role di database, jadi tidak bisa dilewati dari luar aplikasi.
' =====================================================================
Public Module ModPengguna
    Public Property PesanLoginTerakhir As String = ""
    ' EMAIL_SALAH, PASSWORD_SALAH, AKUN_NONAKTIF
    Public Property StatusLoginTerakhir As String = ""

    Public Const HasilBerhasil As Integer = 1
    Public Const HasilUsernameDipakai As Integer = 2
    Public Const HasilEmailDipakai As Integer = 3
    Public Const HasilIdentitasDipakai As Integer = 4
    Public Const HasilGagal As Integer = -1

    Private Const KolomPengguna As String = "id,username,nama_lengkap,email,nomor_identitas,role,aktif,status_aktif"

    ' Login dengan email (atau username untuk akun tanpa email)
    Public Function Login(email As String, password As String) As ClsUser
        PesanLoginTerakhir = ""
        StatusLoginTerakhir = ""

        Dim info As DataRow = ModKoneksi.RpcBarisDiam("fc_info_login", "p_login", email.Trim())
        If Not ModKoneksi.RpcBerhasil Then
            PesanLoginTerakhir = If(ModKoneksi.PesanErrorTerakhir = "", "Tidak dapat terhubung ke Supabase.", ModKoneksi.PesanErrorTerakhir)
            Return Nothing
        End If
        If info Is Nothing OrElse info.IsNull("email") Then
            StatusLoginTerakhir = "EMAIL_SALAH"
            Return Nothing
        End If

        Dim hasil As String = ModKoneksi.Masuk(Convert.ToString(info("email")), password)
        Select Case hasil
            Case ""
                ' lanjut
            Case "PASSWORD_SALAH", "AKUN_NONAKTIF"
                StatusLoginTerakhir = hasil
                Return Nothing
            Case "KONEKSI"
                PesanLoginTerakhir = "Tidak dapat terhubung ke Supabase. Periksa koneksi internet."
                Return Nothing
            Case Else
                PesanLoginTerakhir = hasil
                Return Nothing
        End Select

        Dim pengguna As ClsUser = AmbilProfilSaya()
        If pengguna Is Nothing Then
            ' Akun Auth ada tetapi tidak terhubung ke data FixCampus / nonaktif
            If ModKoneksi.PesanErrorTerakhir.ToLowerInvariant().Contains("nonaktif") Then StatusLoginTerakhir = "AKUN_NONAKTIF"
            PesanLoginTerakhir = ModKoneksi.PesanErrorTerakhir
            ModKoneksi.Keluar()
            Return Nothing
        End If
        Return pengguna
    End Function

    ' Hasil: HasilBerhasil, HasilUsernameDipakai, HasilEmailDipakai, HasilIdentitasDipakai, HasilGagal
    Public Function DaftarMahasiswa(username As String, password As String, nama As String, email As String, nim As String) As Integer
        If Not ModValidasi.SemuaHuruf(nama) Then Return HasilGagal
        If Not ModValidasi.SemuaDigit(nim.Trim(), 8, 20) Then Return HasilGagal
        Return ModKoneksi.RpcInteger("fc_daftar_mahasiswa", HasilGagal,
            "p_username", username.Trim(), "p_password", password, "p_nama", nama.Trim(),
            "p_email", email.Trim(), "p_nim", nim.Trim())
    End Function

    Public Function AmbilPengguna(cari As String) As DataTable
        If Not ModSession.HarusRole("Admin") Then Return New DataTable()
        Return ModKoneksi.RpcTabel("fc_ambil_pengguna", KolomPengguna, "p_cari", If(cari, "").Trim())
    End Function

    Public Function AmbilDaftarTeknisi() As List(Of ClsUser)
        Dim daftar As New List(Of ClsUser)()
        If Not ModSession.HarusRole("Admin") Then Return daftar
        Dim tabel As DataTable = ModKoneksi.RpcTabel("fc_daftar_teknisi", "id,username,nama_lengkap,role,aktif")
        If tabel Is Nothing Then Return daftar
        For Each baris As DataRow In tabel.Rows
            daftar.Add(New ClsUser With {
                .Id = Convert.ToInt32(baris("id")),
                .Username = Convert.ToString(baris("username")),
                .NamaLengkap = Convert.ToString(baris("nama_lengkap")),
                .Role = Convert.ToString(baris("role")),
                .Aktif = Convert.ToBoolean(baris("aktif"))
            })
        Next
        Return daftar
    End Function

    Public Function TambahPengguna(username As String, password As String, nama As String, email As String, identitas As String, role As String) As Integer
        If Not ModSession.HarusRole("Admin") Then Return HasilGagal
        Return ModKoneksi.RpcInteger("fc_tambah_pengguna", HasilGagal,
            "p_username", username.Trim(), "p_password", password, "p_nama", nama.Trim(),
            "p_email", If(email, "").Trim(), "p_identitas", If(identitas, "").Trim(), "p_role", role)
    End Function

    Public Function UbahPengguna(id As Integer, nama As String, email As String, identitas As String, role As String, aktif As Boolean) As Integer
        If Not ModSession.HarusRole("Admin") Then Return HasilGagal
        Return ModKoneksi.RpcInteger("fc_ubah_pengguna", HasilGagal,
            "p_id", id, "p_nama", nama.Trim(), "p_email", If(email, "").Trim(),
            "p_identitas", If(identitas, "").Trim(), "p_role", role, "p_aktif", aktif)
    End Function

    Public Function UbahPassword(id As Integer, password As String) As Boolean
        If Not ModSession.HarusRole("Admin") Then Return False
        Return ModKoneksi.RpcBoolean("fc_ubah_password", "p_id", id, "p_password", password)
    End Function

    ' Tugas teknisi yang belum selesai (status Ditugaskan)
    Public Function JumlahTugasAktif(teknisiId As Integer) As Integer
        Return ModKoneksi.RpcInteger("fc_jumlah_tugas_aktif", 0, "p_id", teknisiId)
    End Function

    ' Data akun yang sedang login (untuk sesi & halaman Profil)
    Public Function AmbilProfilSaya() As ClsUser
        Dim baris As DataRow = ModKoneksi.RpcBarisDiam("fc_profil_saya")
        If baris Is Nothing Then Return Nothing
        Return New ClsUser With {
            .Id = Convert.ToInt32(baris("id")),
            .Username = Convert.ToString(baris("username")),
            .NamaLengkap = Convert.ToString(baris("nama_lengkap")),
            .Email = Convert.ToString(baris("email")),
            .NomorIdentitas = Convert.ToString(baris("nomor_identitas")),
            .Role = Convert.ToString(baris("role")),
            .Aktif = Convert.ToBoolean(baris("aktif"))
        }
    End Function

    ' Hasil: 1 = berhasil, 0 = email sudah dipakai akun lain, -1 = gagal.
    Public Function UbahProfilSendiri(nama As String, email As String) As Integer
        If ModSession.UserId <= 0 Then Return -1
        Return ModKoneksi.RpcInteger("fc_ubah_profil_sendiri", -1, "p_nama", nama.Trim(), "p_email", email.Trim())
    End Function

    ' Hasil: 1 = berhasil, 0 = kata sandi lama salah, -1 = gagal
    Public Function GantiPasswordSendiri(passwordLama As String, passwordBaru As String) As Integer
        If ModSession.UserId <= 0 Then Return -1
        Return ModKoneksi.RpcInteger("fc_ganti_password_sendiri", -1, "p_lama", passwordLama, "p_baru", passwordBaru)
    End Function
End Module
