Option Strict On
Option Explicit On

Imports System.Drawing.Drawing2D
Imports System.Drawing.Text

' =====================================================================
' ModTema
' Pusat tampilan aplikasi: palet warna, ikon, gaya tombol, gaya tabel,
' dan badge status. Semua form memanggil ModTema.TerapkanTema(Me)
' sehingga tampilannya seragam.
'
'
' Ikon memakai font bawaan Windows (Segoe Fluent Icons / Segoe MDL2 Assets),
' sehingga tidak menambah aset gambar atau dependensi baru ke aplikasi.
'
' Gaya tombol bisa diatur dari Designer melalui properti Tag:
'     Tag = "utama"    -> tombol biru
'     Tag = "bahaya"   -> tombol merah
' Jenis: utama, sukses, bahaya, sekunder, lembut, bahayalembut
' =====================================================================
Public Module ModTema

    ' ---------------------------- PALET ----------------------------
    Public ReadOnly WarnaSidebar As Color = Color.FromArgb(15, 23, 42)
    Public ReadOnly WarnaSidebarHover As Color = Color.FromArgb(30, 41, 59)
    Public ReadOnly WarnaSidebarTeks As Color = Color.FromArgb(203, 213, 225)
    Public ReadOnly WarnaLatar As Color = Color.FromArgb(241, 245, 249)
    Public ReadOnly WarnaKartu As Color = Color.White
    Public ReadOnly WarnaGaris As Color = Color.FromArgb(226, 232, 240)
    Public ReadOnly WarnaTeks As Color = Color.FromArgb(15, 23, 42)
    Public ReadOnly WarnaTeksRedup As Color = Color.FromArgb(100, 116, 139)
    Public ReadOnly WarnaUtama As Color = Color.FromArgb(37, 99, 235)
    Public ReadOnly WarnaUtamaGelap As Color = Color.FromArgb(29, 78, 216)
    Public ReadOnly WarnaUtamaMuda As Color = Color.FromArgb(219, 234, 254)
    Public ReadOnly WarnaSukses As Color = Color.FromArgb(22, 163, 74)
    Public ReadOnly WarnaSuksesGelap As Color = Color.FromArgb(21, 128, 61)
    Public ReadOnly WarnaSuksesMuda As Color = Color.FromArgb(220, 252, 231)
    Public ReadOnly WarnaBahaya As Color = Color.FromArgb(220, 38, 38)
    Public ReadOnly WarnaBahayaGelap As Color = Color.FromArgb(185, 28, 28)
    Public ReadOnly WarnaBahayaMuda As Color = Color.FromArgb(254, 226, 226)
    Public ReadOnly WarnaPeringatan As Color = Color.FromArgb(217, 119, 6)
    Public ReadOnly WarnaPeringatanMuda As Color = Color.FromArgb(254, 243, 199)
    Public ReadOnly WarnaUngu As Color = Color.FromArgb(124, 58, 237)
    Public ReadOnly WarnaUnguMuda As Color = Color.FromArgb(237, 233, 254)

    ' Ukuran huruf sedikit diperbesar supaya lebih jelas dibaca
    Private ReadOnly FontTombol As New Font("Segoe UI Semibold", 10.5F)
    Private ReadOnly FontMenu As New Font("Segoe UI", 11.0F)
    Private ReadOnly FontMenuAktif As New Font("Segoe UI Semibold", 11.0F)
    Private ReadOnly FontBadge As New Font("Segoe UI Semibold", 9.0F)
    Private ReadOnly FontGrid As New Font("Segoe UI", 10.5F)
    Private ReadOnly FontHeaderGrid As New Font("Segoe UI Semibold", 10.0F)

    ' ---------------------------- SKALA DPI ----------------------------
    ' Mengubah ukuran dasar 96 DPI menjadi ukuran sesuai DPI layar saat ini
    Public Function Skala(kontrol As Control, px As Integer) As Integer
        Dim dpi As Integer = kontrol.DeviceDpi
        If dpi <= 0 Then dpi = 96
        Return CInt(Math.Round(px * dpi / 96.0))
    End Function

    ' ---------------------------- IKON ----------------------------
    Private ReadOnly daftarIkon As New Dictionary(Of String, Integer)(StringComparer.OrdinalIgnoreCase) From {
        {"beranda", &HE80F}, {"tambah", &HE710}, {"ubah", &HE70F}, {"hapus", &HE74D},
        {"simpan", &HE74E}, {"segarkan", &HE72C}, {"cari", &HE721}, {"pengaturan", &HE713},
        {"pengguna", &HE716}, {"profil", &HE77B}, {"kunci", &HE72E}, {"izin", &HE8D7},
        {"keluar", &HE7E8}, {"perbaiki", &HE90F}, {"kamera", &HE722}, {"foto", &HE91B},
        {"centang", &HE73E}, {"setuju", &HE8FB}, {"batal", &HE711}, {"bersihkan", &HE894},
        {"kalender", &HE787}, {"grafik", &HE9D2}, {"tugaskan", &HE8FA}, {"daftar", &HE9D5},
        {"lokasi", &HE707}, {"gedung", &HE825}, {"tag", &HE8EC}, {"info", &HE946},
        {"peringatan", &HE7BA}, {"email", &HE715}, {"jam", &HE823}, {"filter", &HE71C},
        {"lihat", &HE890}, {"unduh", &HE896}, {"mata", &HE7B3}, {"kirim", &HE724},
        {"selesai", &HE930}, {"dokumen", &HE8A5}, {"riwayat", &HE81C}, {"folder", &HE8B7},
        {"master", &HE8F1}, {"identitas", &HE779}, {"bendera", &HE7C1}, {"buka", &HE8E5}
    }

    Private namaFontIkon As String = Nothing
    Private sudahCekFontIkon As Boolean = False
    Private ReadOnly cacheIkon As New Dictionary(Of String, Bitmap)()

    Private Function FontIkon() As String
        If Not sudahCekFontIkon Then
            sudahCekFontIkon = True
            Try
                Using koleksi As New InstalledFontCollection()
                    For Each kandidat As String In {"Segoe Fluent Icons", "Segoe MDL2 Assets"}
                        For Each keluarga As FontFamily In koleksi.Families
                            If String.Equals(keluarga.Name, kandidat, StringComparison.OrdinalIgnoreCase) Then
                                namaFontIkon = kandidat
                                Exit For
                            End If
                        Next
                        If namaFontIkon IsNot Nothing Then Exit For
                    Next
                End Using
            Catch ex As Exception
                namaFontIkon = Nothing
            End Try
        End If
        Return namaFontIkon
    End Function

    Public Function AdaIkon(nama As String) As Boolean
        Return nama IsNot Nothing AndAlso daftarIkon.ContainsKey(nama)
    End Function

    ' Menggambar ikon menjadi Bitmap. jarakKanan = ruang kosong di kanan (untuk tombol).
    Public Property PakaiIkon As Boolean = True

    Public Function Ikon(nama As String, ukuran As Integer, warna As Color, Optional jarakKanan As Integer = 0) As Bitmap
        If Not PakaiIkon OrElse Not AdaIkon(nama) OrElse ukuran <= 0 Then Return Nothing
        Dim kunci As String = nama & "|" & ukuran & "|" & warna.ToArgb() & "|" & jarakKanan
        Dim hasil As Bitmap = Nothing
        If cacheIkon.TryGetValue(kunci, hasil) Then Return hasil

        hasil = New Bitmap(ukuran + jarakKanan, ukuran)
        Dim fontNama As String = FontIkon()
        If fontNama IsNot Nothing Then
            Using g As Graphics = Graphics.FromImage(hasil)
                g.TextRenderingHint = TextRenderingHint.AntiAlias
                g.SmoothingMode = SmoothingMode.AntiAlias
                Using f As New Font(fontNama, ukuran * 0.78F, FontStyle.Regular, GraphicsUnit.Pixel)
                    Using kuas As New SolidBrush(warna)
                        Using sf As New StringFormat()
                            sf.Alignment = StringAlignment.Center
                            sf.LineAlignment = StringAlignment.Center
                            g.DrawString(ChrW(daftarIkon(nama)), f, kuas, New RectangleF(0, 1, ukuran, ukuran), sf)
                        End Using
                    End Using
                End Using
            End Using
        End If
        cacheIkon(kunci) = hasil
        Return hasil
    End Function

    ' Ikon di dalam kotak bulat berwarna (dipakai di kartu statistik & judul kartu)
    Public Function IkonKotak(nama As String, ukuran As Integer, latar As Color, warnaIkon As Color) As Bitmap
        Dim bmp As New Bitmap(ukuran, ukuran)
        Using g As Graphics = Graphics.FromImage(bmp)
            g.SmoothingMode = SmoothingMode.AntiAlias
            Using jalur As GraphicsPath = JalurBulat(New RectangleF(0, 0, ukuran - 1, ukuran - 1), ukuran * 0.28F)
                Using kuas As New SolidBrush(latar)
                    g.FillPath(kuas, jalur)
                End Using
            End Using
            Dim ukuranIkon As Integer = CInt(ukuran * 0.52)
            Dim ikonBmp As Bitmap = Ikon(nama, ukuranIkon, warnaIkon)
            If ikonBmp IsNot Nothing Then
                g.DrawImage(ikonBmp, (ukuran - ukuranIkon) \ 2, (ukuran - ukuranIkon) \ 2, ukuranIkon, ukuranIkon)
            End If
        End Using
        Return bmp
    End Function

    ' Avatar bulat berisi inisial nama
    Public Function Avatar(nama As String, ukuran As Integer, latar As Color) As Bitmap
        Dim inisial As String = ""
        For Each kata As String In (If(nama, "")).Split(New Char() {" "c}, StringSplitOptions.RemoveEmptyEntries)
            inisial &= Char.ToUpperInvariant(kata(0))
            If inisial.Length = 2 Then Exit For
        Next
        If inisial = "" Then inisial = "?"

        Dim bmp As New Bitmap(ukuran, ukuran)
        Using g As Graphics = Graphics.FromImage(bmp)
            g.SmoothingMode = SmoothingMode.AntiAlias
            g.TextRenderingHint = TextRenderingHint.AntiAlias
            Using kuas As New SolidBrush(latar)
                g.FillEllipse(kuas, 0, 0, ukuran - 1, ukuran - 1)
            End Using
            Using f As New Font("Segoe UI Semibold", ukuran * 0.36F, FontStyle.Regular, GraphicsUnit.Pixel)
                Using sf As New StringFormat()
                    sf.Alignment = StringAlignment.Center
                    sf.LineAlignment = StringAlignment.Center
                    g.DrawString(inisial, f, Brushes.White, New RectangleF(0, 0, ukuran, ukuran), sf)
                End Using
            End Using
        End Using
        Return bmp
    End Function

    Public Function JalurBulat(r As RectangleF, radius As Single) As GraphicsPath
        Dim jalur As New GraphicsPath()
        Dim d As Single = Math.Min(radius * 2, Math.Min(r.Width, r.Height))
        If d <= 1 Then
            jalur.AddRectangle(r)
            Return jalur
        End If
        jalur.AddArc(r.X, r.Y, d, d, 180, 90)
        jalur.AddArc(r.Right - d, r.Y, d, d, 270, 90)
        jalur.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90)
        jalur.AddArc(r.X, r.Bottom - d, d, d, 90, 90)
        jalur.CloseFigure()
        Return jalur
    End Function


    ' ---------------------------- PENERAPAN TEMA ----------------------------
    ' Dipanggil sekali di setiap form (setelah InitializeComponent).
    Public Sub TerapkanTema(induk As Control)
        For Each c As Control In induk.Controls
            If TypeOf c Is Button Then
                Dim btn As Button = DirectCast(c, Button)
                Dim tag As String = TryCast(btn.Tag, String)
                If tag IsNot Nothing AndAlso tag <> "" AndAlso Not tag.StartsWith("menu", StringComparison.OrdinalIgnoreCase) Then
                    Dim bagian() As String = tag.Split(":"c)
                    GayaTombol(btn, bagian(0), If(bagian.Length > 1, bagian(1), ""))
                End If
            ElseIf TypeOf c Is DataGridView Then
                GayaGrid(DirectCast(c, DataGridView))
            ElseIf TypeOf c Is TextBox Then
                Dim txt As TextBox = DirectCast(c, TextBox)
                If txt.ReadOnly Then txt.BackColor = Color.FromArgb(248, 250, 252)
                If txt.Multiline AndAlso txt.BorderStyle <> BorderStyle.None Then BingkaiInput(txt)
            ElseIf TypeOf c Is ComboBox Then
                ' Gaya System = tampilan bawaan Windows yang punya garis tepi jelas
                DirectCast(c, ComboBox).FlatStyle = FlatStyle.System
            End If

            If c.HasChildren AndAlso Not TypeOf c Is DataGridView Then
                TerapkanTema(c)
            End If
        Next
        GeserYangBertumpuk(induk)
    End Sub

    ' Pada panel biasa (posisi kontrol absolut), kontrol satu baris yang jadi bertumpuk
    ' setelah tombol diperlebar digeser ke kanan, dengan jarak minimal 10 px
    Private Sub GeserYangBertumpuk(induk As Control)
        If TypeOf induk Is TableLayoutPanel OrElse TypeOf induk Is FlowLayoutPanel Then Exit Sub
        Dim daftar As New List(Of Control)()
        For Each k As Control In induk.Controls
            If k.Dock = DockStyle.None AndAlso (k.Anchor And AnchorStyles.Right) = 0 AndAlso k.Visible Then daftar.Add(k)
        Next
        If daftar.Count < 2 Then Exit Sub
        daftar.Sort(Function(a, b) a.Left.CompareTo(b.Left))
        Dim jarak As Integer = Skala(induk, 10)
        For i As Integer = 1 To daftar.Count - 1
            Dim kanan As Control = daftar(i)
            For j As Integer = 0 To i - 1
                Dim kiri As Control = daftar(j)
                ' Dianggap satu baris bila tumpang-tindih vertikalnya >= 60% tinggi kontrol yang lebih pendek
                ' (judul + subjudul yang bertumpuk ke bawah tidak ikut digeser)
                Dim tumpang As Integer = Math.Min(kiri.Bottom, kanan.Bottom) - Math.Max(kiri.Top, kanan.Top)
                Dim satuBaris As Boolean = tumpang >= 0.6 * Math.Min(kiri.Height, kanan.Height)
                If satuBaris AndAlso kiri.Left < kanan.Left AndAlso kiri.Right + jarak > kanan.Left Then
                    kanan.Left = kiri.Right + jarak
                End If
            Next
        Next
    End Sub

    ' Garis tepi tambahan digambar di induk kontrol (dipakai untuk kotak teks multiline)
    Private ReadOnly kontrolBerbingkai As New HashSet(Of Control)()

    Public Sub BingkaiInput(k As Control)
        If k.Parent Is Nothing OrElse kontrolBerbingkai.Contains(k) Then Exit Sub
        kontrolBerbingkai.Add(k)
        Dim induk As Control = k.Parent
        AddHandler induk.Paint, Sub(s As Object, e As PaintEventArgs)
                                    If Not k.Visible OrElse k.IsDisposed Then Exit Sub
                                    Using pena As New Pen(Color.FromArgb(148, 163, 184))
                                        e.Graphics.DrawRectangle(pena, k.Left - 1, k.Top - 1, k.Width + 1, k.Height + 1)
                                    End Using
                                End Sub
        AddHandler k.Resize, Sub(s As Object, e As EventArgs) induk.Invalidate()
        AddHandler k.Move, Sub(s As Object, e As EventArgs) induk.Invalidate()
        AddHandler k.VisibleChanged, Sub(s As Object, e As EventArgs) induk.Invalidate()
        AddHandler k.Disposed, Sub(s As Object, e As EventArgs) kontrolBerbingkai.Remove(DirectCast(s, Control))
    End Sub

    ' ---------------------------- TOMBOL ----------------------------
    Private ReadOnly warnaAsliTombol As New Dictionary(Of Button, Color())()
    Private ReadOnly radiusTombolMembulat As New Dictionary(Of Button, Single)()

    ' Dipakai hanya pada kelompok aksi/tab tertentu. Bentuk membulat tidak
    ' diterapkan global supaya tombol pada tabel dan dialog tetap proporsional.
    Public Sub BulatkanTombol(btn As Button, Optional radiusDesain As Single = 8.0F)
        If btn Is Nothing OrElse btn.IsDisposed Then Exit Sub
        Dim baru As Boolean = Not radiusTombolMembulat.ContainsKey(btn)
        radiusTombolMembulat(btn) = radiusDesain

        Dim terapkan = Sub()
                            If btn.IsDisposed OrElse btn.ClientSize.Width < 2 OrElse btn.ClientSize.Height < 2 Then Exit Sub
                            Dim radius As Single = radiusDesain * btn.DeviceDpi / 96.0F
                            Using jalur As GraphicsPath = JalurBulat(New RectangleF(0, 0, btn.ClientSize.Width - 1, btn.ClientSize.Height - 1), radius)
                                Dim regionBaru As New Region(jalur)
                                Dim regionLama As Region = btn.Region
                                btn.Region = regionBaru
                                If regionLama IsNot Nothing Then regionLama.Dispose()
                            End Using
                        End Sub

        terapkan()
        If Not baru Then Return
        ' Handler cukup satu kali untuk setiap tombol; pemanggilan berikutnya
        ' hanya memperbarui radiusnya.
        AddHandler btn.Resize, Sub(s As Object, e As EventArgs) terapkan()
        AddHandler btn.Disposed, Sub(s As Object, e As EventArgs) radiusTombolMembulat.Remove(DirectCast(s, Button))
    End Sub

    ' Menentukan ikon dari fungsi tombol. Tombol masih dapat menentukan ikon sendiri
    ' lewat Tag, misalnya "utama:kamera"; pemetaan ini dipakai untuk tombol lainnya.
    Private Function IkonUntukTombol(btn As Button, namaIkon As String) As String
        If AdaIkon(namaIkon) Then Return namaIkon

        Dim nama As String = If(btn.Name, "").ToLowerInvariant()
        Dim teks As String = If(btn.Text, "").ToLowerInvariant()
        Dim kunci As String = nama & " " & teks

        If kunci.Contains("cari") Then Return "cari"
        If kunci.Contains("refresh") OrElse kunci.Contains("muat ulang") Then Return "segarkan"
        If kunci.Contains("ulangi") Then Return "segarkan"
        If kunci.Contains("ambil foto") OrElse kunci.Contains("foto ulang") Then Return "kamera"
        If kunci.Contains("gunakan foto") Then Return "centang"
        If kunci.Contains("unggah") OrElse kunci.Contains("pilih foto") OrElse kunci.Contains("ganti file") Then Return "foto"
        If kunci.Contains("hapus") Then Return "hapus"
        If kunci.Contains("bersih") Then Return "bersihkan"
        If kunci.Contains("tugaskan") OrElse kunci.Contains("penugasan") Then Return "tugaskan"
        If kunci.Contains("kerjakan") OrElse kunci.Contains("perbaikan") Then Return "perbaiki"
        If kunci.Contains("selesai") Then Return "selesai"
        If kunci.Contains("verifikasi") OrElse kunci.Contains("terima") Then Return "setuju"
        If kunci.Contains("tolak") OrElse kunci.Contains("nonaktif") Then Return "peringatan"
        If kunci.Contains("prioritas") Then Return "bendera"
        If kunci.Contains("simpan") Then Return "simpan"
        If kunci.Contains("kirim") Then Return "kirim"
        If kunci.Contains("ubah") Then Return "ubah"
        If kunci.Contains("tambah") Then Return "tambah"
        If kunci.Contains("reset password") OrElse kunci.Contains("sandi") Then Return "kunci"
        If kunci.Contains("login") OrElse kunci.Contains("masuk") Then Return "kunci"
        If kunci.Contains("daftar") OrElse kunci.Contains("registrasi") Then Return "pengguna"
        If kunci.Contains("lokasi") Then Return "lokasi"
        If kunci.Contains("unit") Then Return "gedung"
        If kunci.Contains("fasilitas") Then Return "tag"
        If kunci.Contains("ekspor") Then Return "unduh"
        If kunci.Contains("tampilkan") OrElse kunci.Contains("lihat") OrElse kunci.Contains("detail") Then Return "lihat"
        If kunci.Contains("tentang") Then Return "info"
        If kunci.Contains("keluar") OrElse kunci.Contains("tutup aplikasi") Then Return "keluar"
        If kunci.Contains("batal") OrElse kunci.Contains("tutup") Then Return "batal"
        Return ""
    End Function

    Public Sub GayaTombol(btn As Button, jenis As String, Optional namaIkon As String = "")
        Dim tagLama As TagTombol = TryCast(btn.Tag, TagTombol)
        Dim teksTampil As String = If(btn.Text <> "", btn.Text, If(tagLama Is Nothing, "", tagLama.TeksTampil))
        Dim latar As Color = WarnaUtama
        Dim depan As Color = Color.White
        Dim hover As Color = WarnaUtamaGelap
        Dim tepi As Color = WarnaUtama
        Dim tebalTepi As Integer = 0

        Select Case jenis.Trim().ToLowerInvariant()
            Case "sukses"
                latar = WarnaSukses : hover = WarnaSuksesGelap : tepi = latar
            Case "bahaya"
                latar = WarnaBahaya : hover = WarnaBahayaGelap : tepi = latar
            Case "sekunder"
                latar = Color.White : depan = WarnaTeks : hover = Color.FromArgb(241, 245, 249)
                tepi = Color.FromArgb(203, 213, 225) : tebalTepi = 1
            Case "lembut"
                latar = WarnaUtamaMuda : depan = WarnaUtamaGelap : hover = Color.FromArgb(191, 219, 254) : tepi = latar
            Case "bahayalembut"
                latar = WarnaBahayaMuda : depan = WarnaBahayaGelap : hover = Color.FromArgb(254, 202, 202) : tepi = latar
        End Select

        btn.UseVisualStyleBackColor = False
        btn.FlatStyle = FlatStyle.Flat
        btn.FlatAppearance.BorderSize = tebalTepi
        btn.FlatAppearance.BorderColor = tepi
        btn.FlatAppearance.MouseOverBackColor = hover
        btn.FlatAppearance.MouseDownBackColor = hover
        btn.BackColor = latar
        btn.ForeColor = depan
        ' Tombol utama masuk dibuat sedikit lebih menonjol karena menjadi aksi
        ' pertama pada halaman login; tombol lain tetap memakai ukuran standar.
        If String.Equals(btn.Name, "btnLogin", StringComparison.OrdinalIgnoreCase) Then
            btn.Font = New Font("Segoe UI Semibold", 12.0F)
        Else
            btn.Font = FontTombol
        End If
        btn.Cursor = Cursors.Hand

        namaIkon = IkonUntukTombol(btn, namaIkon)

        Dim ikonAktif As Image = Nothing
        Dim ikonNonaktif As Image = Nothing
        If AdaIkon(namaIkon) Then
            ' Ikon dan teks diperlakukan sebagai satu grup yang berada di tengah
            ' tombol, sehingga tombol lebar tidak terlihat berat di sisi kiri.
            Dim ukuranIkon As Integer = If(String.Equals(btn.Name, "btnLogin", StringComparison.OrdinalIgnoreCase),
                                           Skala(btn, 20), Skala(btn, 16))
            ikonAktif = Ikon(namaIkon, ukuranIkon, depan, Skala(btn, 5))
            ikonNonaktif = Ikon(namaIkon, ukuranIkon, Color.FromArgb(148, 163, 184), Skala(btn, 5))
            btn.Padding = Padding.Empty
            btn.ImageAlign = ContentAlignment.MiddleCenter
            btn.TextAlign = ContentAlignment.MiddleCenter
            btn.TextImageRelation = TextImageRelation.ImageBeforeText
        End If

        ' Warna saat tombol nonaktif dibuat abu-abu supaya jelas tidak bisa diklik
        Dim baru As Boolean = Not warnaAsliTombol.ContainsKey(btn)
        warnaAsliTombol(btn) = New Color() {latar, depan, tepi}
        btn.Tag = New TagTombol(jenis, namaIkon, ikonAktif, ikonNonaktif, teksTampil)
        PastikanTeksMuat(btn)
        If baru Then
            AddHandler btn.EnabledChanged, AddressOf Tombol_EnabledChanged
            AddHandler btn.TextChanged, Sub(s As Object, e As EventArgs)
                                          Dim tombol As Button = DirectCast(s, Button)
                                          PastikanTeksMuat(tombol)
                                          Dim data As TagTombol = TryCast(tombol.Tag, TagTombol)
                                          Dim warnaTombol() As Color = Nothing
                                          If data IsNot Nothing AndAlso warnaAsliTombol.TryGetValue(tombol, warnaTombol) Then
                                              If tombol.Text <> "" Then data.TeksTampil = tombol.Text
                                              AturIsiTombolTengah(tombol, If(tombol.Enabled, data.IkonAktif, data.IkonNonaktif),
                                                                   If(tombol.Enabled, warnaTombol(1), Color.FromArgb(148, 163, 184)))
                                          End If
                                      End Sub
            AddHandler btn.Disposed, Sub(s As Object, e As EventArgs) warnaAsliTombol.Remove(DirectCast(s, Button))
        End If
        Tombol_EnabledChanged(btn, EventArgs.Empty)
    End Sub

    ' Tombol yang berada dalam FlowLayout/TableLayout tidak boleh diubah ukurannya
    ' otomatis: satu tombol yang melebar akan mendorong atau menutupi fitur lain.
    ' Ikon tetap ditata di dalam ukuran tombol yang sudah dirancang oleh form.
    Public Sub PastikanTeksMuat(btn As Button)
        If btn Is Nothing OrElse btn.AutoSize OrElse String.IsNullOrEmpty(btn.Text) Then Exit Sub
        If TypeOf btn.Parent Is FlowLayoutPanel OrElse TypeOf btn.Parent Is TableLayoutPanel Then Exit Sub

        Dim ukuran As Size = TextRenderer.MeasureText(btn.Text, btn.Font)
        Dim lebarPerlu As Integer = ukuran.Width + Skala(btn, 28) + btn.Padding.Horizontal
        If btn.Image IsNot Nothing Then lebarPerlu += btn.Image.Width + Skala(btn, 6)
        Dim tinggiPerlu As Integer = ukuran.Height + Skala(btn, 12)

        Dim kiriKanan As AnchorStyles = AnchorStyles.Left Or AnchorStyles.Right
        Dim lebarIkutWadah As Boolean = btn.Dock = DockStyle.Fill OrElse btn.Dock = DockStyle.Top OrElse btn.Dock = DockStyle.Bottom OrElse
                                        (btn.Dock = DockStyle.None AndAlso (btn.Anchor And kiriKanan) = kiriKanan)
        Dim tinggiIkutWadah As Boolean = btn.Dock = DockStyle.Fill OrElse btn.Dock = DockStyle.Left OrElse btn.Dock = DockStyle.Right
        If Not lebarIkutWadah AndAlso btn.Width < lebarPerlu Then btn.Width = lebarPerlu
        If Not tinggiIkutWadah AndAlso btn.Height < tinggiPerlu Then btn.Height = tinggiPerlu

        ' Tombol Dock Kiri/Kanan di panel setinggi tetap (mis. baris judul): tinggikan panelnya
        If (btn.Dock = DockStyle.Left OrElse btn.Dock = DockStyle.Right) AndAlso btn.Parent IsNot Nothing AndAlso
           Not TypeOf btn.Parent Is TableLayoutPanel AndAlso
           (btn.Parent.Dock = DockStyle.Top OrElse btn.Parent.Dock = DockStyle.Bottom) Then
            Dim tinggiPanel As Integer = tinggiPerlu + btn.Parent.Padding.Vertical
            If btn.Parent.Height < tinggiPanel Then btn.Parent.Height = tinggiPanel
        End If

        ' Tombol Dock Fill di sel TableLayoutPanel berukuran tetap: lebarkan kolom/baris selnya
        Dim tlp As TableLayoutPanel = TryCast(btn.Parent, TableLayoutPanel)
        If tlp IsNot Nothing AndAlso btn.Dock = DockStyle.Fill Then
            Dim kolom As Integer = tlp.GetColumn(btn)
            If kolom >= 0 AndAlso kolom < tlp.ColumnStyles.Count AndAlso tlp.GetColumnSpan(btn) = 1 Then
                Dim gaya As ColumnStyle = tlp.ColumnStyles(kolom)
                Dim perlu As Integer = lebarPerlu + btn.Margin.Horizontal
                If gaya.SizeType = SizeType.Absolute AndAlso gaya.Width < perlu Then gaya.Width = perlu
            End If
            Dim baris As Integer = tlp.GetRow(btn)
            If baris >= 0 AndAlso baris < tlp.RowStyles.Count AndAlso tlp.GetRowSpan(btn) = 1 Then
                Dim gayaBaris As RowStyle = tlp.RowStyles(baris)
                Dim perluTinggi As Integer = tinggiPerlu + btn.Margin.Vertical
                If gayaBaris.SizeType = SizeType.Absolute AndAlso gayaBaris.Height < perluTinggi Then gayaBaris.Height = perluTinggi
            End If
        End If
    End Sub

    ' Menambahkan kartu "Ringkasan" di bawah kartu form kolom kanan supaya kolom kanan
    ' sama tinggi dengan tabel di kiri (tidak ada halaman kosong). Mengembalikan tabel isi
    ' ringkasan yang diisi lewat IsiRingkasan().
    Public Function TambahKartuRingkasan(kartuForm As Control, judul As String, keterangan As String) As TableLayoutPanel
        Dim tlpInduk As TableLayoutPanel = TryCast(kartuForm.Parent, TableLayoutPanel)
        If tlpInduk Is Nothing Then Return Nothing

        Dim posisi As TableLayoutPanelCellPosition = tlpInduk.GetPositionFromControl(kartuForm)
        Dim marginLama As Padding = kartuForm.Margin

        Dim wadah As New Panel()
        wadah.Dock = DockStyle.Fill
        wadah.Margin = marginLama
        wadah.Padding = New Padding(0)
        wadah.BackColor = WarnaLatar

        ' Kolom kanan dibagi menjadi area form yang dapat di-scroll dan ringkasan
        ' dengan tinggi tetap proporsional. Ini mencegah kartu form menutupi ringkasan.
        Dim tlpWadah As New TableLayoutPanel()
        tlpWadah.Dock = DockStyle.Fill
        tlpWadah.Margin = New Padding(0)
        tlpWadah.Padding = New Padding(0)
        tlpWadah.ColumnCount = 1
        tlpWadah.RowCount = 3
        tlpWadah.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        tlpWadah.RowStyles.Add(New RowStyle(SizeType.Percent, 64.0F))
        tlpWadah.RowStyles.Add(New RowStyle(SizeType.Absolute, Skala(wadah, 8)))
        tlpWadah.RowStyles.Add(New RowStyle(SizeType.Percent, 36.0F))

        tlpInduk.SuspendLayout()
        tlpInduk.Controls.Remove(kartuForm)
        kartuForm.Margin = New Padding(0)
        kartuForm.Dock = DockStyle.Fill
        Dim panelScroll As ScrollableControl = TryCast(kartuForm, ScrollableControl)
        If panelScroll IsNot Nothing Then panelScroll.AutoScroll = True
        kartuForm.BackColor = Color.White

        Dim jarak As New Panel()
        jarak.Dock = DockStyle.Fill
        jarak.Margin = New Padding(0)
        jarak.BackColor = WarnaLatar

        Dim kartu As New PanelKartu()
        kartu.Dock = DockStyle.Fill
        kartu.Margin = New Padding(0)
        kartu.Padding = New Padding(Skala(wadah, 14), Skala(wadah, 10), Skala(wadah, 14), Skala(wadah, 10))
        kartu.BackColor = Color.White

        Dim tlpKonten As New TableLayoutPanel()
        tlpKonten.Dock = DockStyle.Fill
        tlpKonten.Margin = New Padding(0)
        tlpKonten.Padding = New Padding(0)
        tlpKonten.ColumnCount = 1
        tlpKonten.RowCount = 3
        tlpKonten.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        tlpKonten.RowStyles.Add(New RowStyle(SizeType.Absolute, Skala(wadah, 28)))
        tlpKonten.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        tlpKonten.RowStyles.Add(New RowStyle(SizeType.Absolute, Skala(wadah, 30)))

        Dim lblJudul As New Label()
        lblJudul.Text = judul
        lblJudul.Font = New Font("Segoe UI Semibold", 11.0F)
        lblJudul.ForeColor = WarnaTeks
        lblJudul.Dock = DockStyle.Fill
        lblJudul.TextAlign = ContentAlignment.MiddleLeft
        lblJudul.Margin = New Padding(0)

        Dim lblKet As New Label()
        lblKet.Text = keterangan
        lblKet.Font = New Font("Segoe UI", 8.25F)
        lblKet.ForeColor = WarnaTeksRedup
        lblKet.Dock = DockStyle.Fill
        lblKet.TextAlign = ContentAlignment.MiddleLeft
        lblKet.AutoEllipsis = True
        lblKet.Margin = New Padding(0)

        Dim tlpIsi As New TableLayoutPanel()
        tlpIsi.Dock = DockStyle.Fill
        tlpIsi.Margin = New Padding(0)
        tlpIsi.Padding = New Padding(0)
        tlpIsi.AutoSize = False
        tlpIsi.ColumnCount = 2
        tlpIsi.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        tlpIsi.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))

        tlpKonten.Controls.Add(lblJudul, 0, 0)
        tlpKonten.Controls.Add(tlpIsi, 0, 1)
        tlpKonten.Controls.Add(lblKet, 0, 2)
        kartu.Controls.Add(tlpKonten)

        tlpWadah.Controls.Add(kartuForm, 0, 0)
        tlpWadah.Controls.Add(jarak, 0, 1)
        tlpWadah.Controls.Add(kartu, 0, 2)
        wadah.Controls.Add(tlpWadah)
        tlpInduk.Controls.Add(wadah, posisi.Column, posisi.Row)
        tlpInduk.ResumeLayout(True)
        Return tlpIsi
    End Function

    ' Mengisi ringkasan dalam baris yang padat agar seluruh angka terlihat
    ' pada kartu ringkasan meskipun tinggi panel terbatas.
    Public Sub IsiRingkasan(tlpIsi As TableLayoutPanel, baris As List(Of Tuple(Of String, Integer, Color)))
        If tlpIsi Is Nothing Then Exit Sub

        tlpIsi.SuspendLayout()
        tlpIsi.Controls.Clear()
        tlpIsi.RowStyles.Clear()
        tlpIsi.RowCount = Math.Max(1, baris.Count)

        If baris.Count > 0 Then
            Dim tinggiBaris As Single = 100.0F / CSng(baris.Count)
            For i As Integer = 0 To baris.Count - 1
                tlpIsi.RowStyles.Add(New RowStyle(SizeType.Percent, tinggiBaris))

                Dim lblNama As New Label()
                lblNama.Text = baris(i).Item1
                lblNama.AutoSize = False
                lblNama.Dock = DockStyle.Fill
                lblNama.TextAlign = ContentAlignment.MiddleLeft
                lblNama.Font = New Font("Segoe UI", 8.75F)
                lblNama.ForeColor = Color.FromArgb(51, 65, 85)
                lblNama.Margin = New Padding(0)

                Dim lblNilai As New Label()
                lblNilai.Text = baris(i).Item2.ToString()
                lblNilai.AutoSize = False
                lblNilai.Dock = DockStyle.Fill
                lblNilai.TextAlign = ContentAlignment.MiddleRight
                lblNilai.Font = New Font("Segoe UI Semibold", 11.5F)
                lblNilai.ForeColor = baris(i).Item3
                lblNilai.Margin = New Padding(Skala(tlpIsi, 8), 0, 0, 0)

                tlpIsi.Controls.Add(lblNama, 0, i)
                tlpIsi.Controls.Add(lblNilai, 1, i)
            Next
        End If

        tlpIsi.ResumeLayout(True)
    End Sub

    Private Sub Tombol_EnabledChanged(sender As Object, e As EventArgs)
        Dim btn As Button = DirectCast(sender, Button)
        Dim warna() As Color = Nothing
        If Not warnaAsliTombol.TryGetValue(btn, warna) Then Exit Sub
        Dim info As TagTombol = TryCast(btn.Tag, TagTombol)

        If btn.Enabled Then
            btn.BackColor = warna(0)
            btn.ForeColor = warna(1)
            btn.FlatAppearance.BorderColor = warna(2)
            If info IsNot Nothing Then AturIsiTombolTengah(btn, info.IkonAktif, warna(1))
        Else
            btn.BackColor = Color.FromArgb(226, 232, 240)
            btn.ForeColor = Color.FromArgb(148, 163, 184)
            btn.FlatAppearance.BorderColor = Color.FromArgb(226, 232, 240)
            If info IsNot Nothing Then AturIsiTombolTengah(btn, info.IkonNonaktif, Color.FromArgb(148, 163, 184))
        End If
    End Sub

    ' Button WinForms tidak benar-benar memusatkan gabungan gambar dan teks
    ' secara konsisten. Label ini menjadi satu grup visual yang lebarnya
    ' dihitung sendiri, kemudian ditempatkan tepat di tengah tombol.
    Private Sub AturIsiTombolTengah(btn As Button, gambar As Image, warnaTeks As Color)
        Const namaKontrol As String = "lblIsiTombolTengah"
        If btn Is Nothing OrElse gambar Is Nothing Then Exit Sub

        Dim isi As Label = TryCast(btn.Controls(namaKontrol), Label)
        If isi Is Nothing Then
            isi = New Label() With {
                .Name = namaKontrol,
                .AutoSize = False,
                .BackColor = Color.Transparent,
                .ImageAlign = ContentAlignment.MiddleLeft,
                .TextAlign = ContentAlignment.MiddleRight,
                .Cursor = btn.Cursor,
                .TabStop = False
            }
            btn.Controls.Add(isi)
            AddHandler isi.Click, Sub(s As Object, e As EventArgs) btn.PerformClick()
            AddHandler btn.Resize, Sub(s As Object, e As EventArgs) LetakkanIsiTombolTengah(btn, isi)
            AddHandler btn.FontChanged, Sub(s As Object, e As EventArgs) LetakkanIsiTombolTengah(btn, isi)
        End If

        Dim data As TagTombol = TryCast(btn.Tag, TagTombol)
        isi.Text = If(data Is Nothing, btn.Text, data.TeksTampil)
        isi.Image = gambar
        isi.ForeColor = warnaTeks
        isi.Font = btn.Font
        btn.Image = Nothing
        btn.ForeColor = btn.BackColor
        ' Hanya label di atas tombol yang menggambar teks. Ini mencegah teks
        ' ganda pada tombol yang sedang nonaktif.
        If btn.Text <> "" Then btn.Text = ""
        LetakkanIsiTombolTengah(btn, isi)
        isi.BringToFront()
    End Sub

    Private Sub LetakkanIsiTombolTengah(btn As Button, isi As Label)
        If btn Is Nothing OrElse isi Is Nothing OrElse isi.IsDisposed Then Exit Sub
        Dim ukuranTeks As Size = TextRenderer.MeasureText(isi.Text, isi.Font)
        Dim lebarGambar As Integer = If(isi.Image Is Nothing, 0, isi.Image.Width)
        Dim lebarIsi As Integer = lebarGambar + Skala(btn, 6) + ukuranTeks.Width
        isi.Bounds = New Rectangle(Math.Max(0, (btn.ClientSize.Width - lebarIsi) \ 2), 0,
                                  lebarIsi, btn.ClientSize.Height)
    End Sub

    ' Data kecil yang disimpan di Tag tombol setelah diberi gaya
    Public Class TagTombol
        Public ReadOnly Property Jenis As String
        Public ReadOnly Property NamaIkon As String
        Public ReadOnly Property IkonAktif As Image
        Public ReadOnly Property IkonNonaktif As Image
        Public Property TeksTampil As String

        Public Sub New(jenis As String, namaIkon As String, ikonAktif As Image, ikonNonaktif As Image, teksTampil As String)
            Me.Jenis = jenis
            Me.NamaIkon = namaIkon
            Me.IkonAktif = ikonAktif
            Me.IkonNonaktif = ikonNonaktif
            Me.TeksTampil = teksTampil
        End Sub

        Public Overrides Function ToString() As String
            Return Jenis & ":" & NamaIkon
        End Function
    End Class

    ' ---------------------------- MENU SIDEBAR ----------------------------
    Public Sub GayaMenu(btn As Button, namaIkon As String)
        btn.UseVisualStyleBackColor = False
        btn.FlatStyle = FlatStyle.Flat
        btn.FlatAppearance.BorderSize = 0
        btn.FlatAppearance.MouseOverBackColor = WarnaSidebarHover
        btn.FlatAppearance.MouseDownBackColor = WarnaSidebarHover
        btn.Cursor = Cursors.Hand
        btn.TextAlign = ContentAlignment.MiddleLeft
        btn.ImageAlign = ContentAlignment.MiddleLeft
        btn.TextImageRelation = TextImageRelation.ImageBeforeText
        btn.Padding = New Padding(Skala(btn, 18), 0, 0, 0)
        btn.Tag = "menu:" & namaIkon
        AturMenuAktif(btn, False)
    End Sub

    Public Sub AturMenuAktif(btn As Button, aktif As Boolean)
        Dim namaIkon As String = ""
        Dim tag As String = TryCast(btn.Tag, String)
        If tag IsNot Nothing AndAlso tag.StartsWith("menu:", StringComparison.OrdinalIgnoreCase) Then namaIkon = tag.Substring(5)

        If aktif Then
            btn.BackColor = WarnaUtama
            btn.ForeColor = Color.White
            btn.Font = FontMenuAktif
            btn.FlatAppearance.MouseOverBackColor = WarnaUtama
            btn.FlatAppearance.MouseDownBackColor = WarnaUtama
        Else
            btn.BackColor = WarnaSidebar
            btn.ForeColor = WarnaSidebarTeks
            btn.Font = FontMenu
            btn.FlatAppearance.MouseOverBackColor = WarnaSidebarHover
            btn.FlatAppearance.MouseDownBackColor = WarnaSidebarHover
        End If
        btn.Image = Ikon(namaIkon, Skala(btn, 18), btn.ForeColor, Skala(btn, 12))
    End Sub

    ' ---------------------------- TABEL ----------------------------
    Private ReadOnly gridTerpasang As New HashSet(Of DataGridView)()

    Public Sub GayaGrid(dgv As DataGridView)
        dgv.SuspendLayout()
        dgv.BorderStyle = BorderStyle.None
        dgv.BackgroundColor = Color.White
        dgv.EnableHeadersVisualStyles = False
        dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
        dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
        dgv.GridColor = Color.FromArgb(238, 242, 247)
        dgv.RowHeadersVisible = False
        dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgv.MultiSelect = False
        dgv.ReadOnly = True
        dgv.AllowUserToAddRows = False
        dgv.AllowUserToDeleteRows = False
        dgv.AllowUserToResizeRows = False
        dgv.ScrollBars = ScrollBars.Both

        dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        dgv.ColumnHeadersHeight = Skala(dgv, 44)
        With dgv.ColumnHeadersDefaultCellStyle
            .BackColor = Color.FromArgb(248, 250, 252)
            .ForeColor = WarnaTeksRedup
            .SelectionBackColor = Color.FromArgb(248, 250, 252)
            .SelectionForeColor = WarnaTeksRedup
            .Font = FontHeaderGrid
            .Alignment = DataGridViewContentAlignment.MiddleLeft
            .Padding = New Padding(Skala(dgv, 8), 0, Skala(dgv, 4), 0)
            .WrapMode = DataGridViewTriState.False
        End With

        dgv.RowTemplate.Height = Skala(dgv, 46)
        With dgv.DefaultCellStyle
            .BackColor = Color.White
            .ForeColor = WarnaTeks
            .Font = FontGrid
            .SelectionBackColor = Color.FromArgb(232, 240, 254)
            .SelectionForeColor = WarnaTeks
            .Padding = New Padding(Skala(dgv, 8), 0, Skala(dgv, 4), 0)
            .WrapMode = DataGridViewTriState.False
        End With
        dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 251, 253)

        AturLebarKolom(dgv)

        If Not gridTerpasang.Contains(dgv) Then
            gridTerpasang.Add(dgv)
            AddHandler dgv.CellPainting, AddressOf Grid_CellPainting
            AddHandler dgv.DataBindingComplete, Sub(s As Object, e As DataGridViewBindingCompleteEventArgs) AturLebarKolom(DirectCast(s, DataGridView))
            AddHandler dgv.Disposed, Sub(s As Object, e As EventArgs) gridTerpasang.Remove(DirectCast(s, DataGridView))
        End If
        dgv.ResumeLayout(True)
    End Sub

    ' Kolom memenuhi lebar tabel sesuai bobot isinya
    Public Sub AturLebarKolom(dgv As DataGridView)
        For Each kol As DataGridViewColumn In dgv.Columns
            If Not kol.Visible Then Continue For
            Dim kunci As String = (kol.DataPropertyName & " " & kol.Name & " " & kol.HeaderText).ToLowerInvariant()
            Dim bobot As Single = 1.0F
            Dim minimum As Integer = 75

            If kunci.Contains("tempat") Then
                bobot = 1.8F : minimum = 170
            ElseIf kunci.Contains("deskripsi") OrElse kunci.Contains("catatan") OrElse kunci.Contains("alasan") OrElse kunci.Contains("keterangan") Then
                bobot = 2.2F : minimum = 140
            ElseIf kunci.Contains("unit") AndAlso Not kunci.Contains("jumlah") Then
                bobot = 0.6F : minimum = 50
            ElseIf kunci.Contains("lokasi") OrElse kunci.Contains("ruangan") Then
                bobot = 1.2F : minimum = 80
            ElseIf kunci.Contains("email") Then
                bobot = 1.5F : minimum = 110
            ElseIf kunci.Contains("kode") Then
                bobot = 1.4F : minimum = 165
            ElseIf kunci.Contains("tanggal") OrElse kunci.Contains("waktu") OrElse kunci.Contains("target") Then
                bobot = 1.0F : minimum = 112
            ElseIf kunci.Contains("status") OrElse kunci.Contains("prioritas") OrElse kunci.Contains("aktif") OrElse kunci.Contains("role") Then
                bobot = 0.95F : minimum = 115
            ElseIf kunci.Contains("nama") OrElse kunci.Contains("pelapor") OrElse kunci.Contains("fasilitas") _
                   OrElse kunci.Contains("kategori") OrElse kunci.Contains("teknisi") OrElse kunci.Contains("username") Then
                bobot = 1.2F : minimum = 85
            ElseIf kunci.Contains("jumlah") OrElse kunci.Contains("total") OrElse kunci.Contains("menunggu") OrElse kunci.Contains("selesai") _
                   OrElse kunci.Contains("ditolak") OrElse kunci.Contains("ditugaskan") OrElse kunci.Contains("diverifikasi") Then
                bobot = 0.8F : minimum = 90
            End If

            kol.MinimumWidth = Skala(dgv, minimum)
            kol.FillWeight = bobot * 100.0F
            kol.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            kol.SortMode = DataGridViewColumnSortMode.Automatic
        Next
    End Sub

    ' Untuk tabel kecil (mis. riwayat status) supaya tidak muncul scroll ke samping
    Public Sub KolomRingkas(dgv As DataGridView)
        For Each kol As DataGridViewColumn In dgv.Columns
            kol.MinimumWidth = Skala(dgv, 60)
        Next
        dgv.ScrollBars = ScrollBars.Vertical
    End Sub

    ' Kolom status / prioritas / role / aktif digambar sebagai "badge" bulat
    Private Sub Grid_CellPainting(sender As Object, e As DataGridViewCellPaintingEventArgs)
        If e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Exit Sub
        Dim dgv As DataGridView = DirectCast(sender, DataGridView)
        Dim nama As String = dgv.Columns(e.ColumnIndex).DataPropertyName.ToLowerInvariant()
        If nama <> "status" AndAlso nama <> "prioritas" AndAlso nama <> "status_baru" AndAlso nama <> "role" AndAlso nama <> "status_aktif" Then Exit Sub

        Dim teks As String = Convert.ToString(e.FormattedValue)
        Dim latar As Color
        Dim depan As Color
        If Not WarnaBadge(teks, latar, depan) Then Exit Sub

        e.PaintBackground(e.CellBounds, True)
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit

        Dim ukuranTeks As Size = TextRenderer.MeasureText(g, teks, FontBadge)
        Dim tinggi As Integer = Skala(dgv, 26)
        Dim lebar As Integer = Math.Min(ukuranTeks.Width + Skala(dgv, 18), e.CellBounds.Width - Skala(dgv, 12))
        Dim kotak As New Rectangle(e.CellBounds.X + Skala(dgv, 8), e.CellBounds.Y + (e.CellBounds.Height - tinggi) \ 2, lebar, tinggi)

        Using jalur As GraphicsPath = JalurBulat(kotak, tinggi / 2.0F)
            Using kuas As New SolidBrush(latar)
                g.FillPath(kuas, jalur)
            End Using
        End Using
        TextRenderer.DrawText(g, teks, FontBadge, kotak, depan,
                              TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPadding)
        e.Handled = True
    End Sub

    Public Function WarnaBadge(teks As String, ByRef latar As Color, ByRef depan As Color) As Boolean
        Select Case teks
            Case "Menunggu", "Sedang"
                latar = WarnaPeringatanMuda : depan = Color.FromArgb(146, 64, 14)
            Case "Diverifikasi", "Admin"
                latar = WarnaUnguMuda : depan = Color.FromArgb(91, 33, 182)
            Case "Ditugaskan", "Dalam Proses", "Teknisi"
                latar = WarnaUtamaMuda : depan = Color.FromArgb(30, 64, 175)
            Case "Selesai", "Aktif"
                latar = WarnaSuksesMuda : depan = Color.FromArgb(22, 101, 52)
            Case "Ditolak", "Tinggi"
                latar = WarnaBahayaMuda : depan = Color.FromArgb(153, 27, 27)
            Case "Rendah", "Mahasiswa"
                latar = Color.FromArgb(224, 242, 254) : depan = Color.FromArgb(3, 105, 161)
            Case "Nonaktif"
                latar = Color.FromArgb(241, 245, 249) : depan = Color.FromArgb(71, 85, 105)
            Case Else
                Return False
        End Select
        Return True
    End Function

    ' Label biasa dijadikan badge (mis. status di halaman detail)
    Public Sub JadikanBadge(lbl As Label, teks As String)
        Dim latar As Color
        Dim depan As Color
        If Not WarnaBadge(teks, latar, depan) Then
            latar = Color.FromArgb(241, 245, 249)
            depan = WarnaTeks
        End If
        lbl.Text = teks
        lbl.BackColor = latar
        lbl.ForeColor = depan
    End Sub

    ' ---------------------------- FORM ISI ----------------------------
    ' Menempelkan form isi ke panel konten dashboard
    Public Sub TampilkanDiPanel(host As Panel, f As Form)
        f.TopLevel = False
        f.FormBorderStyle = FormBorderStyle.None
        f.Dock = DockStyle.Fill
        host.Controls.Add(f)
        f.BringToFront()
        f.Show()
    End Sub
End Module
