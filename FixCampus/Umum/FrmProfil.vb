Option Strict On
Option Explicit On

' =====================================================================
' FrmProfil
' Halaman "Profil Saya": ubah nama/email sendiri + ganti kata sandi.
' =====================================================================
Public Class FrmProfil

    Private namaProfilAwal As String = ""
    Private emailProfilAwal As String = ""

    Public Sub New()
        InitializeComponent()
        AturLayoutProfil()
        ModTema.TerapkanTema(Me)
        txtNamaProfil.MaxLength = 120
        txtEmailProfil.MaxLength = 150
    End Sub

    ' ------------------------------------------------------------------
    ' Tata letak disusun lewat kode (tinggi mengikuti isi + skala DPI),
    ' supaya tidak ada teks/tombol yang terpotong di layar 100%-150%.
    '   [ Banner biru: avatar | nama + username·email | badge role ]
    '   [ 3 kartu statistik: angka besar + keterangan ]
    '   [ Informasi Akun ]  [ Ganti Kata Sandi ]   (tinggi sama, setinggi isi)
    ' Halaman bisa digulir bila jendela pendek.
    ' ------------------------------------------------------------------
    Private ReadOnly warnaTepiInput As Color = Color.FromArgb(203, 213, 225)

    Private Function Px(nilai As Integer) As Integer
        Return ModTema.Skala(Me, nilai)
    End Function

    Private Sub AturLayoutProfil()
        SuspendLayout()
        AutoScroll = True
        BackColor = ModTema.WarnaLatar

        ' ---------------- kerangka halaman ----------------
        tlpProfil.SuspendLayout()
        tlpProfil.Controls.Clear()
        tlpProfil.ColumnStyles.Clear()
        tlpProfil.RowStyles.Clear()
        tlpProfil.Dock = DockStyle.Top
        tlpProfil.AutoSize = True
        tlpProfil.AutoSizeMode = AutoSizeMode.GrowAndShrink
        tlpProfil.ColumnCount = 2
        tlpProfil.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
        tlpProfil.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
        tlpProfil.RowCount = 3
        tlpProfil.RowStyles.Add(New RowStyle(SizeType.Absolute, Px(112)))
        tlpProfil.RowStyles.Add(New RowStyle(SizeType.Absolute, Px(100)))
        tlpProfil.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpProfil.Controls.Add(pnlBanner, 0, 0)
        tlpProfil.SetColumnSpan(pnlBanner, 2)
        tlpProfil.Controls.Add(tlpStat, 0, 1)
        tlpProfil.SetColumnSpan(tlpStat, 2)
        tlpProfil.Controls.Add(pnlKartuAkun, 0, 2)
        tlpProfil.Controls.Add(pnlKartuSandi, 1, 2)

        SusunBanner()
        SusunStatistik()
        SusunKartuAkun()
        SusunKartuSandi()

        tlpProfil.ResumeLayout(True)
        ResumeLayout(True)
    End Sub

    ' ---------------- banner ----------------
    Private Sub SusunBanner()
        pnlBanner.Dock = DockStyle.Fill
        pnlBanner.Radius = 14
        pnlBanner.BackColor = ModTema.WarnaUtama
        pnlBanner.WarnaTepi = ModTema.WarnaUtama
        pnlBanner.Margin = New Padding(0, 0, 0, Px(14))
        pnlBanner.Padding = New Padding(Px(24), Px(12), Px(24), Px(12))

        tlpBanner.SuspendLayout()
        tlpBanner.Controls.Clear()
        tlpBanner.ColumnStyles.Clear()
        tlpBanner.RowStyles.Clear()
        tlpBanner.Dock = DockStyle.Fill
        tlpBanner.BackColor = ModTema.WarnaUtama
        tlpBanner.Margin = New Padding(0)
        tlpBanner.ColumnCount = 3
        tlpBanner.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        tlpBanner.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        tlpBanner.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        tlpBanner.RowCount = 2
        tlpBanner.RowStyles.Add(New RowStyle(SizeType.Percent, 50.0F))
        tlpBanner.RowStyles.Add(New RowStyle(SizeType.Percent, 50.0F))

        picAvatarBesar.Size = New Size(Px(64), Px(64))
        picAvatarBesar.SizeMode = PictureBoxSizeMode.Zoom
        picAvatarBesar.BackColor = ModTema.WarnaUtama
        picAvatarBesar.Anchor = AnchorStyles.Left
        picAvatarBesar.Margin = New Padding(0, 0, Px(18), 0)
        tlpBanner.Controls.Add(picAvatarBesar, 0, 0)
        tlpBanner.SetRowSpan(picAvatarBesar, 2)

        lblNamaProfil.AutoSize = True
        lblNamaProfil.Font = New Font("Segoe UI Semibold", 16.0F)
        lblNamaProfil.ForeColor = Color.White
        lblNamaProfil.BackColor = ModTema.WarnaUtama
        lblNamaProfil.Anchor = AnchorStyles.Left Or AnchorStyles.Bottom
        lblNamaProfil.Margin = New Padding(0)
        lblNamaProfil.AutoEllipsis = True
        tlpBanner.Controls.Add(lblNamaProfil, 1, 0)

        lblBannerSub.AutoSize = True
        lblBannerSub.Font = New Font("Segoe UI", 10.0F)
        lblBannerSub.ForeColor = Color.FromArgb(219, 234, 254)
        lblBannerSub.BackColor = ModTema.WarnaUtama
        lblBannerSub.Anchor = AnchorStyles.Left Or AnchorStyles.Top
        lblBannerSub.Margin = New Padding(0, Px(2), 0, 0)
        tlpBanner.Controls.Add(lblBannerSub, 1, 1)

        ' Badge role berbentuk pil putih
        lblRoleProfil.AutoSize = True
        lblRoleProfil.Font = New Font("Segoe UI Semibold", 10.0F)
        lblRoleProfil.ForeColor = ModTema.WarnaUtamaGelap
        lblRoleProfil.BackColor = ModTema.WarnaUtama
        lblRoleProfil.Padding = New Padding(Px(18), Px(7), Px(18), Px(7))
        lblRoleProfil.Anchor = AnchorStyles.Right
        lblRoleProfil.Margin = New Padding(Px(16), 0, 0, 0)
        lblRoleProfil.TextAlign = ContentAlignment.MiddleCenter
        AddHandler lblRoleProfil.Paint, AddressOf BadgeRole_Paint
        tlpBanner.Controls.Add(lblRoleProfil, 2, 0)
        tlpBanner.SetRowSpan(lblRoleProfil, 2)
        tlpBanner.ResumeLayout(True)
    End Sub

    ' Latar pil putih digambar di belakang teks role
    Private Sub BadgeRole_Paint(sender As Object, e As PaintEventArgs)
        Dim lbl As Label = DirectCast(sender, Label)
        e.Graphics.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias
        e.Graphics.Clear(ModTema.WarnaUtama)
        Dim r As New RectangleF(0, 0, lbl.Width - 1, lbl.Height - 1)
        Using jalur As Drawing2D.GraphicsPath = ModTema.JalurBulat(r, r.Height / 2)
            Using kuas As New SolidBrush(Color.White)
                e.Graphics.FillPath(kuas, jalur)
            End Using
        End Using
        TextRenderer.DrawText(e.Graphics, lbl.Text, lbl.Font, lbl.ClientRectangle, lbl.ForeColor,
                              TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter)
    End Sub

    ' ---------------- kartu statistik ----------------
    Private Sub SusunStatistik()
        tlpStat.SuspendLayout()
        tlpStat.Dock = DockStyle.Fill
        tlpStat.Margin = New Padding(0, 0, 0, Px(14))
        tlpStat.ColumnStyles.Clear()
        tlpStat.ColumnCount = 3
        For i As Integer = 0 To 2
            tlpStat.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.33F))
        Next
        tlpStat.RowStyles.Clear()
        tlpStat.RowCount = 1
        tlpStat.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))

        SusunSatuStat(pnlStat1, lblStatNilai1, lblStatJudul1, ModTema.WarnaUtama, New Padding(0, 0, Px(7), 0))
        SusunSatuStat(pnlStat2, lblStatNilai2, lblStatJudul2, ModTema.WarnaPeringatan, New Padding(Px(7), 0, Px(7), 0))
        SusunSatuStat(pnlStat3, lblStatNilai3, lblStatJudul3, ModTema.WarnaSukses, New Padding(Px(7), 0, 0, 0))
        tlpStat.ResumeLayout(True)
    End Sub

    Private Sub SusunSatuStat(kartu As PanelKartu, lblNilai As Label, lblJudul As Label, warna As Color, margin As Padding)
        kartu.SuspendLayout()
        kartu.Controls.Clear()
        kartu.Dock = DockStyle.Fill
        kartu.Margin = margin
        kartu.WarnaAksen = warna
        kartu.Padding = New Padding(Px(22), Px(8), Px(16), Px(8))

        Dim tlp As New TableLayoutPanel()
        tlp.Dock = DockStyle.Fill
        tlp.BackColor = Color.White
        tlp.Margin = New Padding(0)
        tlp.ColumnCount = 1
        tlp.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        tlp.RowCount = 2
        tlp.RowStyles.Add(New RowStyle(SizeType.Percent, 58.0F))
        tlp.RowStyles.Add(New RowStyle(SizeType.Percent, 42.0F))

        lblNilai.AutoSize = True
        lblNilai.Font = New Font("Segoe UI Semibold", 20.0F)
        lblNilai.ForeColor = warna
        lblNilai.BackColor = Color.White
        lblNilai.Anchor = AnchorStyles.Left Or AnchorStyles.Bottom
        lblNilai.Margin = New Padding(0)
        If lblNilai.Text.Trim() = "" Then lblNilai.Text = "0"

        lblJudul.AutoSize = True
        lblJudul.Font = New Font("Segoe UI", 9.75F)
        lblJudul.ForeColor = ModTema.WarnaTeksRedup
        lblJudul.BackColor = Color.White
        lblJudul.Anchor = AnchorStyles.Left Or AnchorStyles.Top
        lblJudul.Margin = New Padding(Px(2), 0, 0, 0)

        tlp.Controls.Add(lblNilai, 0, 0)
        tlp.Controls.Add(lblJudul, 0, 1)
        kartu.Controls.Add(tlp)
        kartu.ResumeLayout(True)
    End Sub

    ' ---------------- bantuan kartu & input ----------------
    Private Sub SiapkanKartu(kartu As PanelKartu, margin As Padding)
        kartu.AutoScroll = False
        ' Setinggi isinya; kedua kartu sama tinggi karena berada di baris yang sama
        kartu.AutoSize = True
        kartu.AutoSizeMode = AutoSizeMode.GrowAndShrink
        kartu.Dock = DockStyle.Fill
        kartu.Margin = margin
        kartu.Padding = New Padding(Px(24), Px(20), Px(24), Px(22))
    End Sub

    Private Function BuatTabel(tlp As TableLayoutPanel, kolom As Integer) As TableLayoutPanel
        tlp.SuspendLayout()
        tlp.Controls.Clear()
        tlp.ColumnStyles.Clear()
        tlp.RowStyles.Clear()
        tlp.Dock = DockStyle.Top
        tlp.AutoSize = True
        tlp.AutoSizeMode = AutoSizeMode.GrowAndShrink
        tlp.BackColor = Color.White
        tlp.Margin = New Padding(0)
        tlp.ColumnCount = kolom
        tlp.RowCount = 0
        Return tlp
    End Function

    Private Sub TambahBaris(tlp As TableLayoutPanel)
        tlp.RowCount += 1
        tlp.RowStyles.Add(New RowStyle(SizeType.AutoSize))
    End Sub

    Private Sub GayaJudulKartu(lbl As Label, teks As String)
        lbl.Text = teks
        lbl.AutoSize = True
        lbl.Font = New Font("Segoe UI Semibold", 13.0F)
        lbl.ForeColor = ModTema.WarnaTeks
        lbl.BackColor = Color.White
        lbl.Margin = New Padding(0, 0, 0, Px(2))
    End Sub

    Private Sub GayaKeterangan(lbl As Label, Optional marginBawah As Integer = 16)
        lbl.AutoSize = True
        lbl.Font = New Font("Segoe UI", 9.5F)
        lbl.ForeColor = ModTema.WarnaTeksRedup
        lbl.BackColor = Color.White
        lbl.Margin = New Padding(0, 0, 0, Px(marginBawah))
    End Sub

    Private Sub GayaLabelIsian(lbl As Label)
        lbl.AutoSize = True
        lbl.Font = New Font("Segoe UI Semibold", 9.75F)
        lbl.ForeColor = Color.FromArgb(51, 65, 85)
        lbl.BackColor = Color.White
        lbl.Margin = New Padding(0, 0, 0, Px(6))
    End Sub

    ' Kotak teks dibungkus kotak bersudut bulat (tepi biru saat diketik)
    Private Function BungkusInput(txt As TextBox, margin As Padding) As PanelKartu
        Dim kotak As New PanelKartu()
        kotak.Radius = 8
        kotak.WarnaTepi = warnaTepiInput
        kotak.Height = Px(40)
        kotak.Dock = DockStyle.Fill
        kotak.Margin = margin
        kotak.Padding = New Padding(Px(12), 0, Px(12), 0)
        kotak.Cursor = Cursors.IBeam

        If txt.Parent IsNot Nothing Then txt.Parent.Controls.Remove(txt)
        txt.BorderStyle = BorderStyle.None
        txt.Font = New Font("Segoe UI", 10.5F)
        txt.Margin = New Padding(0)
        txt.Dock = DockStyle.None
        txt.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        kotak.Controls.Add(txt)

        Dim atur As EventHandler = Sub(s As Object, e As EventArgs)
                                       txt.Width = kotak.ClientSize.Width - kotak.Padding.Horizontal
                                       txt.Location = New Point(kotak.Padding.Left, (kotak.ClientSize.Height - txt.Height) \ 2)
                                   End Sub
        AddHandler kotak.Resize, atur
        AddHandler kotak.Click, Sub(s As Object, e As EventArgs) txt.Focus()
        AddHandler txt.Enter, Sub(s As Object, e As EventArgs) kotak.WarnaTepi = ModTema.WarnaUtama
        AddHandler txt.Leave, Sub(s As Object, e As EventArgs) kotak.WarnaTepi = warnaTepiInput
        atur(kotak, EventArgs.Empty)
        Return kotak
    End Function

    Private Sub SiapkanBarisTombol(flp As FlowLayoutPanel, btnUtama As Button, btnKedua As Button, lebarUtama As Integer)
        If flp.Parent IsNot Nothing Then flp.Parent.Controls.Remove(flp)
        flp.AutoSize = True
        flp.AutoSizeMode = AutoSizeMode.GrowAndShrink
        flp.WrapContents = False
        flp.BackColor = Color.White
        flp.Dock = DockStyle.None
        flp.Anchor = AnchorStyles.Left
        flp.Margin = New Padding(0, Px(18), 0, 0)
        flp.Padding = New Padding(0)
        btnUtama.Size = New Size(Px(lebarUtama), Px(42))
        btnUtama.Margin = New Padding(0, 0, Px(10), 0)
        btnKedua.Size = New Size(Px(110), Px(42))
        btnKedua.Margin = New Padding(0)
    End Sub

    ' ---------------- kartu Informasi Akun ----------------
    Private Sub SusunKartuAkun()
        SiapkanKartu(pnlKartuAkun, New Padding(0, 0, Px(7), 0))
        Dim t As TableLayoutPanel = BuatTabel(tlpAkun, 2)
        t.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, Px(132)))
        t.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))

        GayaJudulKartu(lblJudulAkun, "Informasi Akun")
        TambahBaris(t) : t.Controls.Add(lblJudulAkun, 0, t.RowCount - 1) : t.SetColumnSpan(lblJudulAkun, 2)
        Dim lblSubAkun As New Label With {.Text = "Nama dan email bisa Anda ubah sendiri."}
        GayaKeterangan(lblSubAkun, 14)
        TambahBaris(t) : t.Controls.Add(lblSubAkun, 0, t.RowCount - 1) : t.SetColumnSpan(lblSubAkun, 2)

        ' Baris isian yang bisa diubah
        TambahBarisIsian(t, lblNamaJudul, "Nama lengkap", BungkusInput(txtNamaProfil, New Padding(0, Px(4), 0, Px(4))))
        TambahBarisIsian(t, lblEmailJudul, "Email", BungkusInput(txtEmailProfil, New Padding(0, Px(4), 0, Px(4))))

        ' Garis pemisah
        Dim garis As New Panel With {.Height = 1, .Dock = DockStyle.Fill, .BackColor = ModTema.WarnaGaris,
                                     .Margin = New Padding(0, Px(12), 0, Px(10))}
        TambahBaris(t) : t.Controls.Add(garis, 0, t.RowCount - 1) : t.SetColumnSpan(garis, 2)

        ' Baris informasi (hanya dibaca)
        TambahBarisInfo(t, lblUsernameJudul, lblUsername)
        TambahBarisInfo(t, lblIdentitasJudul, lblIdentitas)
        TambahBarisInfo(t, lblRoleJudul, lblRole)
        TambahBarisInfo(t, lblStatusAkunJudul, lblStatusAkun)

        SiapkanBarisTombol(flpTombolProfil, btnSimpanProfil, btnBatalkanProfil, 172)
        TambahBaris(t) : t.Controls.Add(flpTombolProfil, 0, t.RowCount - 1) : t.SetColumnSpan(flpTombolProfil, 2)

        lblInfoAkun.Text = "Username, NIM/ID, role, dan status akun dikelola oleh admin."
        lblInfoAkun.AutoSize = True
        lblInfoAkun.Font = New Font("Segoe UI", 9.0F)
        lblInfoAkun.ForeColor = ModTema.WarnaTeksRedup
        lblInfoAkun.BackColor = Color.White
        lblInfoAkun.Margin = New Padding(0, Px(12), 0, 0)
        TambahBaris(t) : t.Controls.Add(lblInfoAkun, 0, t.RowCount - 1) : t.SetColumnSpan(lblInfoAkun, 2)

        pnlKartuAkun.Controls.Clear()
        pnlKartuAkun.Controls.Add(t)
        t.ResumeLayout(True)
    End Sub

    Private Sub TambahBarisIsian(t As TableLayoutPanel, lbl As Label, teks As String, kotak As Control)
        TambahBaris(t)
        lbl.Text = teks
        lbl.AutoSize = True
        lbl.Font = New Font("Segoe UI", 10.0F)
        lbl.ForeColor = ModTema.WarnaTeksRedup
        lbl.BackColor = Color.White
        lbl.Anchor = AnchorStyles.Left
        lbl.Margin = New Padding(0, 0, Px(8), 0)
        t.Controls.Add(lbl, 0, t.RowCount - 1)
        t.Controls.Add(kotak, 1, t.RowCount - 1)
    End Sub

    Private Sub TambahBarisInfo(t As TableLayoutPanel, judul As Label, nilai As Label)
        TambahBaris(t)
        judul.AutoSize = True
        judul.Font = New Font("Segoe UI", 10.0F)
        judul.ForeColor = ModTema.WarnaTeksRedup
        judul.BackColor = Color.White
        judul.Anchor = AnchorStyles.Left
        judul.Margin = New Padding(0, Px(5), Px(8), Px(5))
        nilai.AutoSize = True
        nilai.Font = New Font("Segoe UI Semibold", 10.5F)
        nilai.BackColor = Color.White
        nilai.Anchor = AnchorStyles.Left
        nilai.Margin = New Padding(0, Px(5), 0, Px(5))
        If nilai IsNot lblStatusAkun Then nilai.ForeColor = ModTema.WarnaTeks
        t.Controls.Add(judul, 0, t.RowCount - 1)
        t.Controls.Add(nilai, 1, t.RowCount - 1)
    End Sub

    ' ---------------- kartu Ganti Kata Sandi ----------------
    Private Sub SusunKartuSandi()
        SiapkanKartu(pnlKartuSandi, New Padding(Px(7), 0, 0, 0))
        Dim t As TableLayoutPanel = BuatTabel(tlpSandi, 2)
        t.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
        t.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))

        GayaJudulKartu(lblJudulSandi, "Ganti Kata Sandi")
        TambahBaris(t) : t.Controls.Add(lblJudulSandi, 0, t.RowCount - 1) : t.SetColumnSpan(lblJudulSandi, 2)
        lblSubSandi.Text = "Masukkan kata sandi lama, lalu buat kata sandi baru."
        GayaKeterangan(lblSubSandi, 14)
        TambahBaris(t) : t.Controls.Add(lblSubSandi, 0, t.RowCount - 1) : t.SetColumnSpan(lblSubSandi, 2)

        ' Kata sandi lama | kata sandi baru (berdampingan)
        GayaLabelIsian(lblSandiLama) : lblSandiLama.Text = "Kata sandi lama"
        GayaLabelIsian(lblSandiBaru) : lblSandiBaru.Text = "Kata sandi baru"
        lblSandiBaru.Margin = New Padding(Px(8), 0, 0, Px(6))
        TambahBaris(t)
        t.Controls.Add(lblSandiLama, 0, t.RowCount - 1)
        t.Controls.Add(lblSandiBaru, 1, t.RowCount - 1)
        TambahBaris(t)
        t.Controls.Add(BungkusInput(txtSandiLama, New Padding(0, 0, Px(8), Px(14))), 0, t.RowCount - 1)
        t.Controls.Add(BungkusInput(txtSandiBaru, New Padding(Px(8), 0, 0, Px(14))), 1, t.RowCount - 1)

        ' Konfirmasi (lebar penuh)
        GayaLabelIsian(lblKonfirmasiSandi) : lblKonfirmasiSandi.Text = "Ulangi kata sandi baru"
        TambahBaris(t) : t.Controls.Add(lblKonfirmasiSandi, 0, t.RowCount - 1) : t.SetColumnSpan(lblKonfirmasiSandi, 2)
        Dim kotakKonfirmasi As PanelKartu = BungkusInput(txtKonfirmasiSandi, New Padding(0, 0, 0, Px(10)))
        TambahBaris(t) : t.Controls.Add(kotakKonfirmasi, 0, t.RowCount - 1) : t.SetColumnSpan(kotakKonfirmasi, 2)

        chkLihatSandi.AutoSize = True
        chkLihatSandi.Font = New Font("Segoe UI", 9.75F)
        chkLihatSandi.ForeColor = ModTema.WarnaTeks
        chkLihatSandi.BackColor = Color.White
        chkLihatSandi.Margin = New Padding(0, 0, 0, Px(4))
        TambahBaris(t) : t.Controls.Add(chkLihatSandi, 0, t.RowCount - 1) : t.SetColumnSpan(chkLihatSandi, 2)

        lblSyaratSandi.Text = "Minimal 8 karakter dan berbeda dari kata sandi lama."
        GayaKeterangan(lblSyaratSandi, 0)
        lblSyaratSandi.Font = New Font("Segoe UI", 9.0F)
        TambahBaris(t) : t.Controls.Add(lblSyaratSandi, 0, t.RowCount - 1) : t.SetColumnSpan(lblSyaratSandi, 2)

        SiapkanBarisTombol(flpTombolSandi, btnSimpanSandi, btnBersihkanSandi, 172)
        TambahBaris(t) : t.Controls.Add(flpTombolSandi, 0, t.RowCount - 1) : t.SetColumnSpan(flpTombolSandi, 2)

        pnlKartuSandi.Controls.Clear()
        pnlKartuSandi.Controls.Add(t)
        t.ResumeLayout(True)
    End Sub

    Private Sub FrmProfil_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim akun As ClsUser = ModPengguna.AmbilProfilSaya()
        If akun Is Nothing Then
            akun = New ClsUser With {
                .NamaLengkap = ModSession.NamaLengkap,
                .Username = ModSession.Username,
                .Email = ModSession.Email,
                .Role = ModSession.Role,
                .Aktif = True
            }
        End If

        TampilkanDataProfil(akun)
        IsiStatistik()
    End Sub

    Private Sub TampilkanDataProfil(akun As ClsUser)
        namaProfilAwal = If(akun.NamaLengkap, "").Trim()
        emailProfilAwal = If(akun.Email, "").Trim()

        picAvatarBesar.Image = ModTema.Avatar(namaProfilAwal, ModTema.Skala(Me, 64), ModTema.WarnaUtamaGelap)
        lblNamaProfil.Text = namaProfilAwal
        lblBannerSub.Text = "@" & akun.Username & If(emailProfilAwal = "", "", "   ·   " & emailProfilAwal)
        lblRoleProfil.Text = FrmDashboardDasar.NamaRole(akun.Role)

        lblUsername.Text = "@" & akun.Username
        txtNamaProfil.Text = namaProfilAwal
        txtEmailProfil.Text = emailProfilAwal
        lblIdentitas.Text = If(akun.NomorIdentitas.Trim() = "", "-", akun.NomorIdentitas)
        Select Case akun.Role
            Case "Mahasiswa"
                lblIdentitasJudul.Text = "NIM"
            Case "Teknisi"
                lblIdentitasJudul.Text = "ID Teknisi"
            Case "Admin"
                lblIdentitasJudul.Text = "ID Admin"
            Case Else
                lblIdentitasJudul.Text = "Nomor Identitas"
        End Select
        lblRole.Text = FrmDashboardDasar.NamaRole(akun.Role)
        lblStatusAkun.Text = If(akun.Aktif, "Aktif", "Nonaktif")
        lblStatusAkun.ForeColor = If(akun.Aktif, ModTema.WarnaSukses, ModTema.WarnaBahaya)
    End Sub

    ' Statistik singkat sesuai role (angka diambil dari laporan yang boleh dilihat akun ini)
    Private Sub IsiStatistik()
        Dim j As Dictionary(Of String, Integer) = ModLaporan.JumlahPerStatus()
        Dim menunggu As Integer = j(ModLaporan.StatusMenunggu)
        Dim diverifikasi As Integer = j(ModLaporan.StatusDiverifikasi)
        Dim ditugaskan As Integer = j(ModLaporan.StatusDitugaskan)
        Select Case ModSession.Role
            Case "Mahasiswa"
                AturStat("Laporan saya", j("Total"), "Sedang diproses", menunggu + diverifikasi + ditugaskan)
            Case "Teknisi"
                AturStat("Total tugas", j("Total"), "Perlu dikerjakan", ditugaskan)
            Case Else
                AturStat("Total laporan", j("Total"), "Perlu ditindak", menunggu + diverifikasi)
        End Select
        lblStatJudul3.Text = "Selesai diperbaiki"
        lblStatNilai3.Text = j(ModLaporan.StatusSelesai).ToString()
    End Sub

    Private Sub AturStat(judul1 As String, nilai1 As Integer, judul2 As String, nilai2 As Integer)
        lblStatJudul1.Text = judul1
        lblStatNilai1.Text = nilai1.ToString()
        lblStatJudul2.Text = judul2
        lblStatNilai2.Text = nilai2.ToString()
    End Sub

    Private Function ValidasiProfil() As Boolean
        errProfil.SetError(txtNamaProfil, "")
        errProfil.SetError(txtEmailProfil, "")
        Dim valid As Boolean = True
        Dim nama As String = txtNamaProfil.Text.Trim()
        Dim email As String = txtEmailProfil.Text.Trim()

        If nama = "" Then
            errProfil.SetError(txtNamaProfil, "Nama lengkap wajib diisi.")
            valid = False
        ElseIf nama.Length > 120 Then
            errProfil.SetError(txtNamaProfil, "Nama lengkap maksimal 120 karakter.")
            valid = False
        End If

        If email = "" Then
            errProfil.SetError(txtEmailProfil, "Email wajib diisi.")
            valid = False
        ElseIf email.Length > 150 Then
            errProfil.SetError(txtEmailProfil, "Email maksimal 150 karakter.")
            valid = False
        Else
            Try
                Dim alamat As New System.Net.Mail.MailAddress(email)
                If alamat.Address <> email Then Throw New FormatException()
            Catch
                errProfil.SetError(txtEmailProfil, "Masukkan alamat email yang valid.")
                valid = False
            End Try
        End If

        Return valid
    End Function

    Private Sub btnSimpanProfil_Click(sender As Object, e As EventArgs) Handles btnSimpanProfil.Click
        If Not ValidasiProfil() Then Exit Sub

        Dim nama As String = txtNamaProfil.Text.Trim()
        Dim email As String = txtEmailProfil.Text.Trim()

        If nama = namaProfilAwal AndAlso String.Equals(email, emailProfilAwal, StringComparison.OrdinalIgnoreCase) Then
            MessageBox.Show("Belum ada perubahan pada profil Anda.", "Profil Saya", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        Dim konfirmasi As DialogResult = MessageBox.Show(
            "Simpan perubahan nama dan email profil Anda?", "Konfirmasi Perubahan Profil",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If konfirmasi <> DialogResult.Yes Then Exit Sub

        Dim hasil As Integer = ModPengguna.UbahProfilSendiri(nama, email)
        Select Case hasil
            Case 1
                ModSession.NamaLengkap = nama
                ModSession.Email = email
                namaProfilAwal = nama
                emailProfilAwal = email

                lblNamaProfil.Text = nama
                lblBannerSub.Text = "@" & ModSession.Username & "   ·   " & email
                Dim gambarLama As Image = picAvatarBesar.Image
                picAvatarBesar.Image = ModTema.Avatar(nama, ModTema.Skala(Me, 64), ModTema.WarnaUtamaGelap)
                If gambarLama IsNot Nothing Then gambarLama.Dispose()

                ' Perbarui nama dan avatar pada sidebar dashboard yang sedang terbuka.
                If Me.Parent IsNot Nothing Then
                    Dim dashboard As FrmDashboardDasar = TryCast(Me.Parent.FindForm(), FrmDashboardDasar)
                    If dashboard IsNot Nothing Then dashboard.PerbaruiIdentitasAkun()
                End If

                MessageBox.Show("Nama dan email berhasil diperbarui.", "Profil Saya", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Case 0
                errProfil.SetError(txtEmailProfil, "Email tersebut sudah digunakan akun lain.")
                txtEmailProfil.Focus()
            Case Else
                ' Pesan kesalahan database sudah ditampilkan oleh ModKoneksi.
        End Select
    End Sub

    Private Sub btnBatalkanProfil_Click(sender As Object, e As EventArgs) Handles btnBatalkanProfil.Click
        txtNamaProfil.Text = namaProfilAwal
        txtEmailProfil.Text = emailProfilAwal
        errProfil.SetError(txtNamaProfil, "")
        errProfil.SetError(txtEmailProfil, "")
    End Sub

    Private Sub ProfilInput_TextChanged(sender As Object, e As EventArgs) Handles txtNamaProfil.TextChanged, txtEmailProfil.TextChanged
        errProfil.SetError(CType(sender, Control), "")
    End Sub

    Private Sub chkLihatSandi_CheckedChanged(sender As Object, e As EventArgs) Handles chkLihatSandi.CheckedChanged
        Dim tampil As Boolean = chkLihatSandi.Checked
        txtSandiLama.UseSystemPasswordChar = Not tampil
        txtSandiBaru.UseSystemPasswordChar = Not tampil
        txtKonfirmasiSandi.UseSystemPasswordChar = Not tampil
    End Sub

    Private Sub Input_TextChanged(sender As Object, e As EventArgs) Handles txtSandiLama.TextChanged, txtSandiBaru.TextChanged, txtKonfirmasiSandi.TextChanged
        errProfil.SetError(CType(sender, Control), "")
    End Sub

    Private Function ValidasiSandi() As Boolean
        errProfil.Clear()
        Dim valid As Boolean = True

        If txtSandiLama.Text = "" Then
            errProfil.SetError(txtSandiLama, "Kata sandi lama wajib diisi.")
            valid = False
        End If

        If txtSandiBaru.Text.Length < 8 Then
            errProfil.SetError(txtSandiBaru, "Kata sandi baru minimal 8 karakter.")
            valid = False
        ElseIf txtSandiBaru.Text = txtSandiLama.Text Then
            errProfil.SetError(txtSandiBaru, "Kata sandi baru harus berbeda dari kata sandi lama.")
            valid = False
        End If

        If txtKonfirmasiSandi.Text <> txtSandiBaru.Text Then
            errProfil.SetError(txtKonfirmasiSandi, "Konfirmasi kata sandi tidak sama.")
            valid = False
        End If

        Return valid
    End Function

    Private Sub btnSimpanSandi_Click(sender As Object, e As EventArgs) Handles btnSimpanSandi.Click
        If Not ValidasiSandi() Then Exit Sub

        Dim hasil As Integer = ModPengguna.GantiPasswordSendiri(txtSandiLama.Text, txtSandiBaru.Text)
        Select Case hasil
            Case 1
                MessageBox.Show("Kata sandi berhasil diganti. Gunakan kata sandi baru saat login berikutnya.",
                                "Ganti Kata Sandi", MessageBoxButtons.OK, MessageBoxIcon.Information)
                BersihkanSandi()
            Case 0
                errProfil.SetError(txtSandiLama, "Kata sandi lama salah.")
                txtSandiLama.SelectAll()
                txtSandiLama.Focus()
            Case Else
                ' Pesan kesalahan database sudah ditampilkan oleh ModKoneksi
        End Select
    End Sub

    Private Sub btnBersihkanSandi_Click(sender As Object, e As EventArgs) Handles btnBersihkanSandi.Click
        BersihkanSandi()
    End Sub

    Private Sub BersihkanSandi()
        txtSandiLama.Clear()
        txtSandiBaru.Clear()
        txtKonfirmasiSandi.Clear()
        chkLihatSandi.Checked = False
        errProfil.Clear()
    End Sub
End Class
