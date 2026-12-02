Option Strict On
Option Explicit On

Imports System.ComponentModel
Imports System.Drawing
Imports System.Windows.Forms

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmProfil
    Inherits Form

    Private components As IContainer
    Friend WithEvents tlpProfil As TableLayoutPanel
    ' Banner identitas
    Friend WithEvents pnlBanner As PanelKartu
    Friend WithEvents tlpBanner As TableLayoutPanel
    Friend WithEvents picAvatarBesar As PictureBox
    Friend WithEvents lblNamaProfil As Label
    Friend WithEvents lblBannerSub As Label
    Friend WithEvents lblRoleProfil As Label
    ' Statistik singkat
    Friend WithEvents tlpStat As TableLayoutPanel
    Friend WithEvents pnlStat1 As PanelKartu
    Friend WithEvents lblStatJudul1 As Label
    Friend WithEvents lblStatNilai1 As Label
    Friend WithEvents pnlStat2 As PanelKartu
    Friend WithEvents lblStatJudul2 As Label
    Friend WithEvents lblStatNilai2 As Label
    Friend WithEvents pnlStat3 As PanelKartu
    Friend WithEvents lblStatJudul3 As Label
    Friend WithEvents lblStatNilai3 As Label
    ' Informasi akun
    Friend WithEvents pnlKartuAkun As PanelKartu
    Friend WithEvents tlpAkun As TableLayoutPanel
    Friend WithEvents lblJudulAkun As Label
    Friend WithEvents lblUsernameJudul As Label
    Friend WithEvents lblUsername As Label
    Friend WithEvents lblNamaJudul As Label
    Friend WithEvents lblEmailJudul As Label
    Friend WithEvents lblIdentitasJudul As Label
    Friend WithEvents lblIdentitas As Label
    Friend WithEvents lblRoleJudul As Label
    Friend WithEvents lblRole As Label
    Friend WithEvents lblStatusAkunJudul As Label
    Friend WithEvents lblStatusAkun As Label
    Friend WithEvents lblInfoAkun As Label
    Friend WithEvents txtNamaProfil As TextBox
    Friend WithEvents txtEmailProfil As TextBox
    Friend WithEvents flpTombolProfil As FlowLayoutPanel
    Friend WithEvents btnSimpanProfil As Button
    Friend WithEvents btnBatalkanProfil As Button
    ' Ganti kata sandi
    Friend WithEvents pnlKartuSandi As PanelKartu
    Friend WithEvents tlpSandi As TableLayoutPanel
    Friend WithEvents lblJudulSandi As Label
    Friend WithEvents lblSubSandi As Label
    Friend WithEvents lblSandiLama As Label
    Friend WithEvents txtSandiLama As TextBox
    Friend WithEvents lblSandiBaru As Label
    Friend WithEvents txtSandiBaru As TextBox
    Friend WithEvents lblKonfirmasiSandi As Label
    Friend WithEvents txtKonfirmasiSandi As TextBox
    Friend WithEvents chkLihatSandi As CheckBox
    Friend WithEvents lblSyaratSandi As Label
    Friend WithEvents flpTombolSandi As FlowLayoutPanel
    Friend WithEvents btnSimpanSandi As Button
    Friend WithEvents btnBersihkanSandi As Button
    Friend WithEvents errProfil As ErrorProvider

    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then components.Dispose()
        MyBase.Dispose(disposing)
    End Sub

    Private Sub InitializeComponent()
        components = New Container()
        tlpProfil = New TableLayoutPanel()
        pnlBanner = New PanelKartu()
        tlpBanner = New TableLayoutPanel()
        picAvatarBesar = New PictureBox()
        lblNamaProfil = New Label()
        lblBannerSub = New Label()
        lblRoleProfil = New Label()
        tlpStat = New TableLayoutPanel()
        pnlStat1 = New PanelKartu()
        lblStatJudul1 = New Label()
        lblStatNilai1 = New Label()
        pnlStat2 = New PanelKartu()
        lblStatJudul2 = New Label()
        lblStatNilai2 = New Label()
        pnlStat3 = New PanelKartu()
        lblStatJudul3 = New Label()
        lblStatNilai3 = New Label()
        pnlKartuAkun = New PanelKartu()
        tlpAkun = New TableLayoutPanel()
        lblJudulAkun = New Label()
        lblUsernameJudul = New Label()
        lblUsername = New Label()
        lblNamaJudul = New Label()
        lblEmailJudul = New Label()
        lblIdentitasJudul = New Label()
        lblIdentitas = New Label()
        lblRoleJudul = New Label()
        lblRole = New Label()
        lblStatusAkunJudul = New Label()
        lblStatusAkun = New Label()
        lblInfoAkun = New Label()
        txtNamaProfil = New TextBox()
        txtEmailProfil = New TextBox()
        flpTombolProfil = New FlowLayoutPanel()
        btnSimpanProfil = New Button()
        btnBatalkanProfil = New Button()
        pnlKartuSandi = New PanelKartu()
        tlpSandi = New TableLayoutPanel()
        lblJudulSandi = New Label()
        lblSubSandi = New Label()
        lblSandiLama = New Label()
        txtSandiLama = New TextBox()
        lblSandiBaru = New Label()
        txtSandiBaru = New TextBox()
        lblKonfirmasiSandi = New Label()
        txtKonfirmasiSandi = New TextBox()
        chkLihatSandi = New CheckBox()
        lblSyaratSandi = New Label()
        flpTombolSandi = New FlowLayoutPanel()
        btnSimpanSandi = New Button()
        btnBersihkanSandi = New Button()
        errProfil = New ErrorProvider(components)
        tlpProfil.SuspendLayout()
        pnlBanner.SuspendLayout()
        tlpBanner.SuspendLayout()
        CType(picAvatarBesar, ISupportInitialize).BeginInit()
        tlpStat.SuspendLayout()
        pnlStat1.SuspendLayout()
        pnlStat2.SuspendLayout()
        pnlStat3.SuspendLayout()
        pnlKartuAkun.SuspendLayout()
        tlpAkun.SuspendLayout()
        flpTombolProfil.SuspendLayout()
        pnlKartuSandi.SuspendLayout()
        tlpSandi.SuspendLayout()
        flpTombolSandi.SuspendLayout()
        CType(errProfil, ISupportInitialize).BeginInit()
        SuspendLayout()
        '
        ' tlpProfil  (banner | statistik | info akun + ganti sandi)
        '
        tlpProfil.ColumnCount = 2
        tlpProfil.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 45.0F))
        tlpProfil.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 55.0F))
        tlpProfil.Controls.Add(pnlBanner, 0, 0)
        tlpProfil.Controls.Add(tlpStat, 0, 1)
        tlpProfil.Controls.Add(pnlKartuAkun, 0, 2)
        tlpProfil.Controls.Add(pnlKartuSandi, 1, 2)
        tlpProfil.Dock = DockStyle.Fill
        tlpProfil.Margin = New Padding(0)
        tlpProfil.Name = "tlpProfil"
        tlpProfil.RowCount = 3
        tlpProfil.RowStyles.Add(New RowStyle(SizeType.Absolute, 120.0F))
        tlpProfil.RowStyles.Add(New RowStyle(SizeType.Absolute, 96.0F))
        tlpProfil.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        tlpProfil.SetColumnSpan(pnlBanner, 2)
        tlpProfil.SetColumnSpan(tlpStat, 2)
        tlpProfil.Size = New Size(1100, 700)
        tlpProfil.TabIndex = 0
        '
        ' pnlBanner
        '
        pnlBanner.BackColor = Color.FromArgb(37, 99, 235)
        pnlBanner.Controls.Add(tlpBanner)
        pnlBanner.Dock = DockStyle.Fill
        pnlBanner.Margin = New Padding(0, 0, 0, 16)
        pnlBanner.Name = "pnlBanner"
        pnlBanner.Padding = New Padding(28, 18, 28, 18)
        pnlBanner.Radius = 14
        pnlBanner.WarnaTepi = Color.FromArgb(37, 99, 235)
        '
        ' tlpBanner
        '
        tlpBanner.BackColor = Color.FromArgb(37, 99, 235)
        tlpBanner.ColumnCount = 3
        tlpBanner.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 110.0F))
        tlpBanner.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        tlpBanner.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        tlpBanner.Controls.Add(picAvatarBesar, 0, 0)
        tlpBanner.Controls.Add(lblNamaProfil, 1, 0)
        tlpBanner.Controls.Add(lblBannerSub, 1, 1)
        tlpBanner.Controls.Add(lblRoleProfil, 2, 0)
        tlpBanner.Dock = DockStyle.Fill
        tlpBanner.Margin = New Padding(0)
        tlpBanner.Name = "tlpBanner"
        tlpBanner.RowCount = 2
        tlpBanner.RowStyles.Add(New RowStyle(SizeType.Percent, 55.0F))
        tlpBanner.RowStyles.Add(New RowStyle(SizeType.Percent, 45.0F))
        tlpBanner.SetRowSpan(picAvatarBesar, 2)
        tlpBanner.SetRowSpan(lblRoleProfil, 2)
        '
        ' picAvatarBesar
        '
        picAvatarBesar.BackColor = Color.FromArgb(37, 99, 235)
        picAvatarBesar.Dock = DockStyle.Fill
        picAvatarBesar.Margin = New Padding(0)
        picAvatarBesar.Name = "picAvatarBesar"
        picAvatarBesar.SizeMode = PictureBoxSizeMode.CenterImage
        picAvatarBesar.TabStop = False
        '
        ' lblNamaProfil
        '
        lblNamaProfil.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        lblNamaProfil.AutoSize = True
        lblNamaProfil.Font = New Font("Segoe UI Semibold", 18.0F)
        lblNamaProfil.ForeColor = Color.White
        lblNamaProfil.Margin = New Padding(10, 0, 0, 0)
        lblNamaProfil.Name = "lblNamaProfil"
        lblNamaProfil.Text = "Nama Pengguna"
        '
        ' lblBannerSub
        '
        lblBannerSub.Anchor = AnchorStyles.Top Or AnchorStyles.Left
        lblBannerSub.AutoSize = True
        lblBannerSub.Font = New Font("Segoe UI", 11.0F)
        lblBannerSub.ForeColor = Color.FromArgb(219, 234, 254)
        lblBannerSub.Margin = New Padding(12, 2, 0, 0)
        lblBannerSub.Name = "lblBannerSub"
        lblBannerSub.Text = "@username"
        '
        ' lblRoleProfil
        '
        lblRoleProfil.Anchor = AnchorStyles.Right
        lblRoleProfil.BackColor = Color.White
        lblRoleProfil.Font = New Font("Segoe UI Semibold", 11.0F)
        lblRoleProfil.ForeColor = Color.FromArgb(29, 78, 216)
        lblRoleProfil.Margin = New Padding(12, 0, 0, 0)
        lblRoleProfil.Name = "lblRoleProfil"
        lblRoleProfil.Size = New Size(130, 38)
        lblRoleProfil.Text = "Role"
        lblRoleProfil.TextAlign = ContentAlignment.MiddleCenter
        '
        ' tlpStat
        '
        tlpStat.ColumnCount = 3
        tlpStat.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.33F))
        tlpStat.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.33F))
        tlpStat.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.34F))
        tlpStat.Controls.Add(pnlStat1, 0, 0)
        tlpStat.Controls.Add(pnlStat2, 1, 0)
        tlpStat.Controls.Add(pnlStat3, 2, 0)
        tlpStat.Dock = DockStyle.Fill
        tlpStat.Margin = New Padding(0, 0, 0, 16)
        tlpStat.Name = "tlpStat"
        tlpStat.RowCount = 1
        tlpStat.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        '
        ' pnlStat1..3
        '
        pnlStat1.Controls.Add(lblStatNilai1)
        pnlStat1.Controls.Add(lblStatJudul1)
        pnlStat1.Dock = DockStyle.Fill
        pnlStat1.Margin = New Padding(0, 0, 8, 0)
        pnlStat1.Name = "pnlStat1"
        pnlStat1.Padding = New Padding(24, 16, 20, 12)
        pnlStat1.WarnaAksen = Color.FromArgb(37, 99, 235)
        pnlStat2.Controls.Add(lblStatNilai2)
        pnlStat2.Controls.Add(lblStatJudul2)
        pnlStat2.Dock = DockStyle.Fill
        pnlStat2.Margin = New Padding(8, 0, 8, 0)
        pnlStat2.Name = "pnlStat2"
        pnlStat2.Padding = New Padding(24, 16, 20, 12)
        pnlStat2.WarnaAksen = Color.FromArgb(217, 119, 6)
        pnlStat3.Controls.Add(lblStatNilai3)
        pnlStat3.Controls.Add(lblStatJudul3)
        pnlStat3.Dock = DockStyle.Fill
        pnlStat3.Margin = New Padding(8, 0, 0, 0)
        pnlStat3.Name = "pnlStat3"
        pnlStat3.Padding = New Padding(24, 16, 20, 12)
        pnlStat3.WarnaAksen = Color.FromArgb(22, 163, 74)
        '
        lblStatJudul1.Dock = DockStyle.Top
        lblStatJudul1.Font = New Font("Segoe UI", 10.5F)
        lblStatJudul1.ForeColor = Color.FromArgb(100, 116, 139)
        lblStatJudul1.Name = "lblStatJudul1"
        lblStatJudul1.Size = New Size(200, 26)
        lblStatJudul1.Text = "Total"
        lblStatNilai1.Dock = DockStyle.Fill
        lblStatNilai1.Font = New Font("Segoe UI Semibold", 24.0F)
        lblStatNilai1.ForeColor = Color.FromArgb(37, 99, 235)
        lblStatNilai1.Name = "lblStatNilai1"
        lblStatNilai1.Text = "0"
        lblStatNilai1.TextAlign = ContentAlignment.MiddleLeft
        lblStatJudul2.Dock = DockStyle.Top
        lblStatJudul2.Font = New Font("Segoe UI", 10.5F)
        lblStatJudul2.ForeColor = Color.FromArgb(100, 116, 139)
        lblStatJudul2.Name = "lblStatJudul2"
        lblStatJudul2.Size = New Size(200, 26)
        lblStatJudul2.Text = "Proses"
        lblStatNilai2.Dock = DockStyle.Fill
        lblStatNilai2.Font = New Font("Segoe UI Semibold", 24.0F)
        lblStatNilai2.ForeColor = Color.FromArgb(217, 119, 6)
        lblStatNilai2.Name = "lblStatNilai2"
        lblStatNilai2.Text = "0"
        lblStatNilai2.TextAlign = ContentAlignment.MiddleLeft
        lblStatJudul3.Dock = DockStyle.Top
        lblStatJudul3.Font = New Font("Segoe UI", 10.5F)
        lblStatJudul3.ForeColor = Color.FromArgb(100, 116, 139)
        lblStatJudul3.Name = "lblStatJudul3"
        lblStatJudul3.Size = New Size(200, 26)
        lblStatJudul3.Text = "Selesai"
        lblStatNilai3.Dock = DockStyle.Fill
        lblStatNilai3.Font = New Font("Segoe UI Semibold", 24.0F)
        lblStatNilai3.ForeColor = Color.FromArgb(22, 163, 74)
        lblStatNilai3.Name = "lblStatNilai3"
        lblStatNilai3.Text = "0"
        lblStatNilai3.TextAlign = ContentAlignment.MiddleLeft
        '
        ' pnlKartuAkun
        '
        pnlKartuAkun.Controls.Add(tlpAkun)
        pnlKartuAkun.AutoScroll = True
        pnlKartuAkun.Dock = DockStyle.Fill
        pnlKartuAkun.Margin = New Padding(0, 0, 8, 0)
        pnlKartuAkun.Name = "pnlKartuAkun"
        pnlKartuAkun.Padding = New Padding(22, 14, 22, 12)
        '
        ' tlpAkun
        '
        tlpAkun.AutoSize = True
        tlpAkun.AutoSizeMode = AutoSizeMode.GrowAndShrink
        tlpAkun.ColumnCount = 2
        tlpAkun.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 170.0F))
        tlpAkun.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        tlpAkun.Controls.Add(lblJudulAkun, 0, 0)
        tlpAkun.Controls.Add(lblUsernameJudul, 0, 1)
        tlpAkun.Controls.Add(lblUsername, 1, 1)
        tlpAkun.Controls.Add(lblNamaJudul, 0, 2)
        tlpAkun.Controls.Add(txtNamaProfil, 1, 2)
        tlpAkun.Controls.Add(lblEmailJudul, 0, 3)
        tlpAkun.Controls.Add(txtEmailProfil, 1, 3)
        tlpAkun.Controls.Add(lblIdentitasJudul, 0, 4)
        tlpAkun.Controls.Add(lblIdentitas, 1, 4)
        tlpAkun.Controls.Add(lblRoleJudul, 0, 5)
        tlpAkun.Controls.Add(lblRole, 1, 5)
        tlpAkun.Controls.Add(lblStatusAkunJudul, 0, 6)
        tlpAkun.Controls.Add(lblStatusAkun, 1, 6)
        tlpAkun.Controls.Add(flpTombolProfil, 0, 7)
        tlpAkun.SetColumnSpan(flpTombolProfil, 2)
        tlpAkun.Controls.Add(lblInfoAkun, 0, 8)
        tlpAkun.SetColumnSpan(lblInfoAkun, 2)
        tlpAkun.Dock = DockStyle.Top
        tlpAkun.Margin = New Padding(0)
        tlpAkun.Name = "tlpAkun"
        tlpAkun.RowCount = 9
        tlpAkun.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpAkun.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpAkun.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpAkun.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpAkun.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpAkun.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpAkun.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpAkun.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpAkun.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpAkun.SetColumnSpan(lblJudulAkun, 2)
        '
        ' lblJudulAkun
        '
        lblJudulAkun.AutoSize = True
        lblJudulAkun.Font = New Font("Segoe UI Semibold", 13.0F)
        lblJudulAkun.ForeColor = Color.FromArgb(15, 23, 42)
        lblJudulAkun.Margin = New Padding(0, 0, 0, 12)
        lblJudulAkun.Name = "lblJudulAkun"
        lblJudulAkun.Text = "Informasi Akun"
        '
        ' baris info akun (judul abu-abu kiri, isi tebal kanan)
        '
        lblUsernameJudul.AutoSize = True
        lblUsernameJudul.Font = New Font("Segoe UI", 10.5F)
        lblUsernameJudul.ForeColor = Color.FromArgb(100, 116, 139)
        lblUsernameJudul.Margin = New Padding(0, 4, 0, 4)
        lblUsernameJudul.Name = "lblUsernameJudul"
        lblUsernameJudul.Text = "Username"
        lblUsername.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        lblUsername.AutoSize = True
        lblUsername.Font = New Font("Segoe UI Semibold", 11.0F)
        lblUsername.ForeColor = Color.FromArgb(15, 23, 42)
        lblUsername.Margin = New Padding(0, 4, 0, 4)
        lblUsername.Name = "lblUsername"
        lblUsername.Text = "-"
        lblNamaJudul.AutoSize = True
        lblNamaJudul.Font = New Font("Segoe UI", 10.5F)
        lblNamaJudul.ForeColor = Color.FromArgb(100, 116, 139)
        lblNamaJudul.Margin = New Padding(0, 4, 0, 4)
        lblNamaJudul.Name = "lblNamaJudul"
        lblNamaJudul.Text = "Nama lengkap"
        lblEmailJudul.AutoSize = True
        lblEmailJudul.Font = New Font("Segoe UI", 10.5F)
        lblEmailJudul.ForeColor = Color.FromArgb(100, 116, 139)
        lblEmailJudul.Margin = New Padding(0, 4, 0, 4)
        lblEmailJudul.Name = "lblEmailJudul"
        lblEmailJudul.Text = "Email"
        lblIdentitasJudul.AutoSize = True
        lblIdentitasJudul.Font = New Font("Segoe UI", 10.5F)
        lblIdentitasJudul.ForeColor = Color.FromArgb(100, 116, 139)
        lblIdentitasJudul.Margin = New Padding(0, 4, 0, 4)
        lblIdentitasJudul.Name = "lblIdentitasJudul"
        lblIdentitasJudul.Text = "NIM / No. Identitas"
        lblIdentitas.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        lblIdentitas.AutoSize = True
        lblIdentitas.Font = New Font("Segoe UI Semibold", 11.0F)
        lblIdentitas.ForeColor = Color.FromArgb(15, 23, 42)
        lblIdentitas.Margin = New Padding(0, 4, 0, 4)
        lblIdentitas.Name = "lblIdentitas"
        lblIdentitas.Text = "-"
        lblRoleJudul.AutoSize = True
        lblRoleJudul.Font = New Font("Segoe UI", 10.5F)
        lblRoleJudul.ForeColor = Color.FromArgb(100, 116, 139)
        lblRoleJudul.Margin = New Padding(0, 4, 0, 4)
        lblRoleJudul.Name = "lblRoleJudul"
        lblRoleJudul.Text = "Role"
        lblRole.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        lblRole.AutoSize = True
        lblRole.Font = New Font("Segoe UI Semibold", 11.0F)
        lblRole.ForeColor = Color.FromArgb(15, 23, 42)
        lblRole.Margin = New Padding(0, 4, 0, 4)
        lblRole.Name = "lblRole"
        lblRole.Text = "-"
        lblStatusAkunJudul.AutoSize = True
        lblStatusAkunJudul.Font = New Font("Segoe UI", 10.5F)
        lblStatusAkunJudul.ForeColor = Color.FromArgb(100, 116, 139)
        lblStatusAkunJudul.Margin = New Padding(0, 4, 0, 4)
        lblStatusAkunJudul.Name = "lblStatusAkunJudul"
        lblStatusAkunJudul.Text = "Status akun"
        lblStatusAkun.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        lblStatusAkun.AutoSize = True
        lblStatusAkun.Font = New Font("Segoe UI Semibold", 11.0F)
        lblStatusAkun.ForeColor = Color.FromArgb(22, 163, 74)
        lblStatusAkun.Margin = New Padding(0, 4, 0, 4)
        lblStatusAkun.Name = "lblStatusAkun"
        lblStatusAkun.Text = "-"
        '
        ' txtNamaProfil dan txtEmailProfil (data profil dapat diedit sendiri)
        '
        txtNamaProfil.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        txtNamaProfil.Font = New Font("Segoe UI", 10.0F)
        txtNamaProfil.Margin = New Padding(0, 2, 0, 4)
        txtNamaProfil.Name = "txtNamaProfil"
        txtNamaProfil.PlaceholderText = "Masukkan nama lengkap"
        txtNamaProfil.BorderStyle = BorderStyle.FixedSingle
        txtNamaProfil.BackColor = Color.White
        txtNamaProfil.Height = 32
        txtNamaProfil.TabIndex = 0
        txtEmailProfil.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        txtEmailProfil.Font = New Font("Segoe UI", 10.0F)
        txtEmailProfil.Margin = New Padding(0, 2, 0, 4)
        txtEmailProfil.Name = "txtEmailProfil"
        txtEmailProfil.PlaceholderText = "nama@email.com"
        txtEmailProfil.BorderStyle = BorderStyle.FixedSingle
        txtEmailProfil.BackColor = Color.White
        txtEmailProfil.Height = 32
        txtEmailProfil.TabIndex = 1
        '
        ' flpTombolProfil
        '
        flpTombolProfil.AutoSize = True
        flpTombolProfil.AutoSizeMode = AutoSizeMode.GrowAndShrink
        flpTombolProfil.Controls.Add(btnSimpanProfil)
        flpTombolProfil.Controls.Add(btnBatalkanProfil)
        flpTombolProfil.Dock = DockStyle.Top
        flpTombolProfil.FlowDirection = FlowDirection.LeftToRight
        flpTombolProfil.Margin = New Padding(0, 5, 0, 0)
        flpTombolProfil.Name = "flpTombolProfil"
        flpTombolProfil.WrapContents = False
        flpTombolProfil.Height = 38
        '
        ' btnSimpanProfil
        '
        btnSimpanProfil.Margin = New Padding(0, 0, 8, 0)
        btnSimpanProfil.Name = "btnSimpanProfil"
        btnSimpanProfil.Size = New Size(168, 38)
        btnSimpanProfil.TabIndex = 2
        btnSimpanProfil.Tag = "utama"
        btnSimpanProfil.Text = "Simpan Perubahan"
        '
        ' btnBatalkanProfil
        '
        btnBatalkanProfil.Margin = New Padding(0)
        btnBatalkanProfil.Name = "btnBatalkanProfil"
        btnBatalkanProfil.Size = New Size(112, 38)
        btnBatalkanProfil.TabIndex = 3
        btnBatalkanProfil.Tag = "sekunder"
        btnBatalkanProfil.Text = "Batalkan"
        '
        ' lblInfoAkun
        '
        lblInfoAkun.AutoSize = False
        lblInfoAkun.BackColor = Color.FromArgb(248, 250, 252)
        lblInfoAkun.Font = New Font("Segoe UI", 9.0F)
        lblInfoAkun.ForeColor = Color.FromArgb(71, 85, 105)
        lblInfoAkun.Margin = New Padding(0, 8, 0, 0)
        lblInfoAkun.Name = "lblInfoAkun"
        lblInfoAkun.Padding = New Padding(10, 4, 10, 4)
        lblInfoAkun.Size = New Size(400, 38)
        lblInfoAkun.Text = "Username, nomor identitas, role, dan status akun dikelola oleh administrator."
        lblInfoAkun.TextAlign = ContentAlignment.MiddleLeft
        '
        ' pnlKartuSandi
        '
        pnlKartuSandi.Controls.Add(tlpSandi)
        pnlKartuSandi.AutoScroll = True
        pnlKartuSandi.Dock = DockStyle.Fill
        pnlKartuSandi.Margin = New Padding(8, 0, 0, 0)
        pnlKartuSandi.Name = "pnlKartuSandi"
        pnlKartuSandi.Padding = New Padding(20, 14, 20, 12)
        '
        ' tlpSandi
        '
        tlpSandi.ColumnCount = 1
        tlpSandi.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        tlpSandi.Controls.Add(lblJudulSandi, 0, 0)
        tlpSandi.Controls.Add(lblSubSandi, 0, 1)
        tlpSandi.Controls.Add(lblSandiLama, 0, 2)
        tlpSandi.Controls.Add(txtSandiLama, 0, 3)
        tlpSandi.Controls.Add(lblSandiBaru, 0, 4)
        tlpSandi.Controls.Add(txtSandiBaru, 0, 5)
        tlpSandi.Controls.Add(lblKonfirmasiSandi, 0, 6)
        tlpSandi.Controls.Add(txtKonfirmasiSandi, 0, 7)
        tlpSandi.Controls.Add(chkLihatSandi, 0, 8)
        tlpSandi.Controls.Add(lblSyaratSandi, 0, 9)
        tlpSandi.Controls.Add(flpTombolSandi, 0, 10)
        tlpSandi.AutoSize = True
        tlpSandi.AutoSizeMode = AutoSizeMode.GrowAndShrink
        tlpSandi.Dock = DockStyle.Top
        tlpSandi.Margin = New Padding(0)
        tlpSandi.Name = "tlpSandi"
        tlpSandi.RowCount = 11
        tlpSandi.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpSandi.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpSandi.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpSandi.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpSandi.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpSandi.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpSandi.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpSandi.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpSandi.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpSandi.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpSandi.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        '
        ' lblJudulSandi
        '
        lblJudulSandi.AutoSize = True
        lblJudulSandi.Font = New Font("Segoe UI Semibold", 13.0F)
        lblJudulSandi.ForeColor = Color.FromArgb(15, 23, 42)
        lblJudulSandi.Margin = New Padding(0)
        lblJudulSandi.Name = "lblJudulSandi"
        lblJudulSandi.Text = "Ganti Kata Sandi"
        '
        ' lblSubSandi
        '
        lblSubSandi.AutoSize = True
        lblSubSandi.Font = New Font("Segoe UI", 10.0F)
        lblSubSandi.ForeColor = Color.FromArgb(100, 116, 139)
        lblSubSandi.Margin = New Padding(0, 2, 0, 5)
        lblSubSandi.Name = "lblSubSandi"
        lblSubSandi.Text = "Masukkan kata sandi lama, lalu buat kata sandi baru."
        '
        ' kolom sandi
        '
        lblSandiLama.AutoSize = True
        lblSandiLama.Font = New Font("Segoe UI Semibold", 10.5F)
        lblSandiLama.ForeColor = Color.FromArgb(51, 65, 85)
        lblSandiLama.Margin = New Padding(0, 0, 0, 2)
        lblSandiLama.Name = "lblSandiLama"
        lblSandiLama.Text = "Kata sandi lama"
        txtSandiLama.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        txtSandiLama.Font = New Font("Segoe UI", 11.0F)
        txtSandiLama.Margin = New Padding(0, 0, 0, 2)
        txtSandiLama.Name = "txtSandiLama"
        txtSandiLama.Height = 32
        txtSandiLama.BorderStyle = BorderStyle.FixedSingle
        txtSandiLama.BackColor = Color.White
        txtSandiLama.TabIndex = 0
        txtSandiLama.UseSystemPasswordChar = True
        lblSandiBaru.AutoSize = True
        lblSandiBaru.Font = New Font("Segoe UI Semibold", 10.5F)
        lblSandiBaru.ForeColor = Color.FromArgb(51, 65, 85)
        lblSandiBaru.Margin = New Padding(0, 0, 0, 2)
        lblSandiBaru.Name = "lblSandiBaru"
        lblSandiBaru.Text = "Kata sandi baru"
        txtSandiBaru.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        txtSandiBaru.Font = New Font("Segoe UI", 11.0F)
        txtSandiBaru.Margin = New Padding(0, 0, 0, 2)
        txtSandiBaru.Name = "txtSandiBaru"
        txtSandiBaru.Height = 32
        txtSandiBaru.BorderStyle = BorderStyle.FixedSingle
        txtSandiBaru.BackColor = Color.White
        txtSandiBaru.TabIndex = 1
        txtSandiBaru.UseSystemPasswordChar = True
        lblKonfirmasiSandi.AutoSize = True
        lblKonfirmasiSandi.Font = New Font("Segoe UI Semibold", 10.5F)
        lblKonfirmasiSandi.ForeColor = Color.FromArgb(51, 65, 85)
        lblKonfirmasiSandi.Margin = New Padding(0, 0, 0, 2)
        lblKonfirmasiSandi.Name = "lblKonfirmasiSandi"
        lblKonfirmasiSandi.Text = "Ulangi kata sandi baru"
        txtKonfirmasiSandi.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        txtKonfirmasiSandi.Font = New Font("Segoe UI", 11.0F)
        txtKonfirmasiSandi.Margin = New Padding(0, 0, 0, 2)
        txtKonfirmasiSandi.Name = "txtKonfirmasiSandi"
        txtKonfirmasiSandi.Height = 32
        txtKonfirmasiSandi.BorderStyle = BorderStyle.FixedSingle
        txtKonfirmasiSandi.BackColor = Color.White
        txtKonfirmasiSandi.TabIndex = 2
        txtKonfirmasiSandi.UseSystemPasswordChar = True
        '
        ' chkLihatSandi
        '
        chkLihatSandi.AutoSize = True
        chkLihatSandi.Font = New Font("Segoe UI", 10.5F)
        chkLihatSandi.ForeColor = Color.FromArgb(51, 65, 85)
        chkLihatSandi.Margin = New Padding(0, 0, 0, 2)
        chkLihatSandi.Name = "chkLihatSandi"
        chkLihatSandi.TabIndex = 3
        chkLihatSandi.Text = "Tampilkan kata sandi"
        '
        ' lblSyaratSandi
        '
        lblSyaratSandi.AutoSize = True
        lblSyaratSandi.Font = New Font("Segoe UI", 9.0F)
        lblSyaratSandi.ForeColor = Color.FromArgb(100, 116, 139)
        lblSyaratSandi.Margin = New Padding(0)
        lblSyaratSandi.Name = "lblSyaratSandi"
        lblSyaratSandi.Text = "Minimal 8 karakter dan berbeda dari kata sandi lama."
        '
        ' flpTombolSandi
        '
        flpTombolSandi.AutoSize = True
        flpTombolSandi.AutoSizeMode = AutoSizeMode.GrowAndShrink
        flpTombolSandi.Controls.Add(btnSimpanSandi)
        flpTombolSandi.Controls.Add(btnBersihkanSandi)
        flpTombolSandi.Dock = DockStyle.Top
        flpTombolSandi.Margin = New Padding(0, 4, 0, 0)
        flpTombolSandi.Name = "flpTombolSandi"
        flpTombolSandi.WrapContents = False
        flpTombolSandi.FlowDirection = FlowDirection.LeftToRight
        flpTombolSandi.Height = 36
        '
        ' btnSimpanSandi
        '
        btnSimpanSandi.Margin = New Padding(0, 0, 10, 0)
        btnSimpanSandi.Name = "btnSimpanSandi"
        btnSimpanSandi.Size = New Size(170, 36)
        btnSimpanSandi.TabIndex = 4
        btnSimpanSandi.Tag = "utama"
        btnSimpanSandi.Text = "Simpan Kata Sandi"
        '
        ' btnBersihkanSandi
        '
        btnBersihkanSandi.Margin = New Padding(0)
        btnBersihkanSandi.Name = "btnBersihkanSandi"
        btnBersihkanSandi.Size = New Size(108, 36)
        btnBersihkanSandi.TabIndex = 5
        btnBersihkanSandi.Tag = "sekunder"
        btnBersihkanSandi.Text = "Bersihkan"
        '
        ' errProfil
        '
        errProfil.BlinkStyle = ErrorBlinkStyle.NeverBlink
        errProfil.ContainerControl = Me
        '
        ' FrmProfil
        '
        AutoScaleDimensions = New SizeF(96.0F, 96.0F)
        AutoScaleMode = AutoScaleMode.Dpi
        BackColor = Color.FromArgb(241, 245, 249)
        ClientSize = New Size(1100, 700)
        Controls.Add(tlpProfil)
        Font = New Font("Segoe UI", 10.5F)
        FormBorderStyle = FormBorderStyle.None
        Name = "FrmProfil"
        Text = "Profil Saya"
        flpTombolSandi.ResumeLayout(False)
        flpTombolProfil.ResumeLayout(False)
        tlpSandi.ResumeLayout(False)
        tlpSandi.PerformLayout()
        pnlKartuSandi.ResumeLayout(False)
        tlpAkun.ResumeLayout(False)
        tlpAkun.PerformLayout()
        pnlKartuAkun.ResumeLayout(False)
        pnlKartuAkun.PerformLayout()
        pnlStat3.ResumeLayout(False)
        pnlStat2.ResumeLayout(False)
        pnlStat1.ResumeLayout(False)
        tlpStat.ResumeLayout(False)
        CType(picAvatarBesar, ISupportInitialize).EndInit()
        tlpBanner.ResumeLayout(False)
        tlpBanner.PerformLayout()
        pnlBanner.ResumeLayout(False)
        tlpProfil.ResumeLayout(False)
        CType(errProfil, ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub
End Class
