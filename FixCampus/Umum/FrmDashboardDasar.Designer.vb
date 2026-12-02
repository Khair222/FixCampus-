Option Strict On
Option Explicit On

Imports System.ComponentModel
Imports System.Drawing
Imports System.Windows.Forms

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmDashboardDasar
    Inherits Form

    Private components As IContainer

    Friend WithEvents pnlSidebar As Panel
    Friend WithEvents pnlLogo As Panel
    Friend WithEvents lblAplikasi As Label
    Friend WithEvents lblSubAplikasi As Label
    Friend WithEvents flpMenu As FlowLayoutPanel
    Friend WithEvents pnlAkun As PanelKartu
    Friend WithEvents picAvatar As PictureBox
    Friend WithEvents lblNamaAkun As Label
    Friend WithEvents lblRoleAkun As Label
    Friend WithEvents pnlJarakAkun As Panel
    Friend WithEvents btnKeluarAplikasi As Button

    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lblJudulHalaman As Label
    Friend WithEvents lblSubJudul As Label
    Friend WithEvents pnlHeaderKanan As Panel
    Friend WithEvents lblWaktu As Label
    Friend WithEvents lblRole As Label
    Friend WithEvents btnTentang As Button
    Friend WithEvents pnlGarisHeader As Panel

    Friend WithEvents pnlKonten As Panel
    Friend WithEvents pnlBeranda As Panel
    Friend WithEvents tlpBeranda As TableLayoutPanel
    Friend WithEvents tlpKartu As TableLayoutPanel
    Friend WithEvents pnlKartu1 As PanelKartu
    Friend WithEvents lblJudulKartu1 As Label
    Friend WithEvents lblNilaiKartu1 As Label
    Friend WithEvents pnlKartu2 As PanelKartu
    Friend WithEvents lblJudulKartu2 As Label
    Friend WithEvents lblNilaiKartu2 As Label
    Friend WithEvents pnlKartu3 As PanelKartu
    Friend WithEvents lblJudulKartu3 As Label
    Friend WithEvents lblNilaiKartu3 As Label
    Friend WithEvents pnlKartu4 As PanelKartu
    Friend WithEvents lblJudulKartu4 As Label
    Friend WithEvents lblNilaiKartu4 As Label

    Friend WithEvents pnlKartuTabel As PanelKartu
    Friend WithEvents tlpFilterTabel As TableLayoutPanel
    Friend WithEvents lblLaporanTerbaru As Label
    Friend WithEvents cboFilterStatus As ComboBox
    Friend WithEvents txtCariPelapor As TextBox
    Friend WithEvents btnCari As Button
    Friend WithEvents pnlJarakTabel As Panel
    Friend WithEvents lblPetunjukTabel As Label
    Friend WithEvents dgvLaporanTerbaru As DataGridView
    Friend WithEvents colId As DataGridViewTextBoxColumn
    Friend WithEvents colKode As DataGridViewTextBoxColumn
    Friend WithEvents colTanggal As DataGridViewTextBoxColumn
    Friend WithEvents colPelapor As DataGridViewTextBoxColumn
    Friend WithEvents colLokasi As DataGridViewTextBoxColumn
    Friend WithEvents colUnit As DataGridViewTextBoxColumn
    Friend WithEvents colRuangan As DataGridViewTextBoxColumn
    Friend WithEvents colFasilitas As DataGridViewTextBoxColumn
    Friend WithEvents colPrioritas As DataGridViewTextBoxColumn
    Friend WithEvents colStatus As DataGridViewTextBoxColumn
    Friend WithEvents colTeknisi As DataGridViewTextBoxColumn
    Friend WithEvents colTarget As DataGridViewTextBoxColumn
    Friend WithEvents tmrJam As Timer

    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then components.Dispose()
        MyBase.Dispose(disposing)
    End Sub

    Private Sub InitializeComponent()
        components = New Container()
        Dim gayaTanggal As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim gayaTarget As DataGridViewCellStyle = New DataGridViewCellStyle()
        pnlSidebar = New Panel()
        pnlLogo = New Panel()
        lblAplikasi = New Label()
        lblSubAplikasi = New Label()
        flpMenu = New FlowLayoutPanel()
        pnlAkun = New PanelKartu()
        picAvatar = New PictureBox()
        lblNamaAkun = New Label()
        lblRoleAkun = New Label()
        pnlJarakAkun = New Panel()
        btnKeluarAplikasi = New Button()
        pnlHeader = New Panel()
        lblJudulHalaman = New Label()
        lblSubJudul = New Label()
        pnlHeaderKanan = New Panel()
        lblWaktu = New Label()
        lblRole = New Label()
        btnTentang = New Button()
        pnlGarisHeader = New Panel()
        pnlKonten = New Panel()
        pnlBeranda = New Panel()
        tlpBeranda = New TableLayoutPanel()
        tlpKartu = New TableLayoutPanel()
        pnlKartu1 = New PanelKartu()
        lblJudulKartu1 = New Label()
        lblNilaiKartu1 = New Label()
        pnlKartu2 = New PanelKartu()
        lblJudulKartu2 = New Label()
        lblNilaiKartu2 = New Label()
        pnlKartu3 = New PanelKartu()
        lblJudulKartu3 = New Label()
        lblNilaiKartu3 = New Label()
        pnlKartu4 = New PanelKartu()
        lblJudulKartu4 = New Label()
        lblNilaiKartu4 = New Label()
        pnlKartuTabel = New PanelKartu()
        tlpFilterTabel = New TableLayoutPanel()
        lblLaporanTerbaru = New Label()
        cboFilterStatus = New ComboBox()
        txtCariPelapor = New TextBox()
        btnCari = New Button()
        pnlJarakTabel = New Panel()
        lblPetunjukTabel = New Label()
        dgvLaporanTerbaru = New DataGridView()
        colId = New DataGridViewTextBoxColumn()
        colKode = New DataGridViewTextBoxColumn()
        colTanggal = New DataGridViewTextBoxColumn()
        colPelapor = New DataGridViewTextBoxColumn()
        colLokasi = New DataGridViewTextBoxColumn()
        colUnit = New DataGridViewTextBoxColumn()
        colRuangan = New DataGridViewTextBoxColumn()
        colFasilitas = New DataGridViewTextBoxColumn()
        colPrioritas = New DataGridViewTextBoxColumn()
        colStatus = New DataGridViewTextBoxColumn()
        colTeknisi = New DataGridViewTextBoxColumn()
        colTarget = New DataGridViewTextBoxColumn()
        tmrJam = New Timer(components)
        pnlSidebar.SuspendLayout()
        pnlLogo.SuspendLayout()
        pnlAkun.SuspendLayout()
        CType(picAvatar, ISupportInitialize).BeginInit()
        pnlHeader.SuspendLayout()
        pnlHeaderKanan.SuspendLayout()
        pnlKonten.SuspendLayout()
        pnlBeranda.SuspendLayout()
        tlpBeranda.SuspendLayout()
        tlpKartu.SuspendLayout()
        pnlKartu1.SuspendLayout()
        pnlKartu2.SuspendLayout()
        pnlKartu3.SuspendLayout()
        pnlKartu4.SuspendLayout()
        pnlKartuTabel.SuspendLayout()
        tlpFilterTabel.SuspendLayout()
        CType(dgvLaporanTerbaru, ISupportInitialize).BeginInit()
        SuspendLayout()
        '
        ' pnlSidebar
        '
        pnlSidebar.BackColor = Color.FromArgb(15, 23, 42)
        pnlSidebar.Controls.Add(flpMenu)
        pnlSidebar.Controls.Add(pnlAkun)
        pnlSidebar.Controls.Add(pnlJarakAkun)
        pnlSidebar.Controls.Add(btnKeluarAplikasi)
        pnlSidebar.Controls.Add(pnlLogo)
        pnlSidebar.Dock = DockStyle.Left
        pnlSidebar.Location = New Point(0, 0)
        pnlSidebar.Name = "pnlSidebar"
        pnlSidebar.Padding = New Padding(12, 0, 12, 12)
        pnlSidebar.Size = New Size(248, 760)
        pnlSidebar.TabIndex = 0
        '
        ' pnlLogo
        '
        pnlLogo.Controls.Add(lblAplikasi)
        pnlLogo.Controls.Add(lblSubAplikasi)
        pnlLogo.Dock = DockStyle.Top
        pnlLogo.Location = New Point(12, 0)
        pnlLogo.Name = "pnlLogo"
        pnlLogo.Size = New Size(224, 80)
        pnlLogo.TabIndex = 0
        '
        ' lblAplikasi
        '
        lblAplikasi.AutoSize = True
        lblAplikasi.Font = New Font("Segoe UI Semibold", 15.75F)
        lblAplikasi.ForeColor = Color.White
        lblAplikasi.Location = New Point(8, 16)
        lblAplikasi.Name = "lblAplikasi"
        lblAplikasi.Size = New Size(108, 30)
        lblAplikasi.TabIndex = 1
        lblAplikasi.Text = "FixCampus"
        '
        ' lblSubAplikasi
        '
        lblSubAplikasi.AutoSize = True
        lblSubAplikasi.Font = New Font("Segoe UI", 8.25F)
        lblSubAplikasi.ForeColor = Color.FromArgb(148, 163, 184)
        lblSubAplikasi.Location = New Point(11, 46)
        lblSubAplikasi.Name = "lblSubAplikasi"
        lblSubAplikasi.Size = New Size(139, 13)
        lblSubAplikasi.TabIndex = 2
        lblSubAplikasi.Text = "Pelaporan Fasilitas Kampus"
        '
        ' flpMenu
        '
        flpMenu.AutoScroll = True
        flpMenu.Dock = DockStyle.Fill
        flpMenu.FlowDirection = FlowDirection.TopDown
        flpMenu.Location = New Point(12, 92)
        flpMenu.Name = "flpMenu"
        flpMenu.Padding = New Padding(0)
        flpMenu.Size = New Size(224, 494)
        flpMenu.TabIndex = 1
        flpMenu.WrapContents = False
        '
        ' pnlAkun
        '
        pnlAkun.BackColor = Color.FromArgb(30, 41, 59)
        pnlAkun.Controls.Add(picAvatar)
        pnlAkun.Controls.Add(lblNamaAkun)
        pnlAkun.Controls.Add(lblRoleAkun)
        pnlAkun.Dock = DockStyle.Bottom
        pnlAkun.Location = New Point(12, 586)
        pnlAkun.Name = "pnlAkun"
        pnlAkun.Padding = New Padding(0)
        pnlAkun.Radius = 10
        pnlAkun.Size = New Size(224, 58)
        pnlAkun.TabIndex = 2
        pnlAkun.WarnaTepi = Color.FromArgb(51, 65, 85)
        '
        ' picAvatar
        '
        picAvatar.BackColor = Color.Transparent
        picAvatar.Location = New Point(10, 9)
        picAvatar.Name = "picAvatar"
        picAvatar.Size = New Size(40, 40)
        picAvatar.SizeMode = PictureBoxSizeMode.CenterImage
        picAvatar.TabIndex = 0
        picAvatar.TabStop = False
        '
        ' lblNamaAkun
        '
        lblNamaAkun.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        lblNamaAkun.AutoEllipsis = True
        lblNamaAkun.BackColor = Color.Transparent
        lblNamaAkun.Font = New Font("Segoe UI Semibold", 9.75F)
        lblNamaAkun.ForeColor = Color.White
        lblNamaAkun.Location = New Point(58, 10)
        lblNamaAkun.Name = "lblNamaAkun"
        lblNamaAkun.Size = New Size(156, 20)
        lblNamaAkun.TabIndex = 1
        lblNamaAkun.Text = "Nama Pengguna"
        '
        ' lblRoleAkun
        '
        lblRoleAkun.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        lblRoleAkun.AutoEllipsis = True
        lblRoleAkun.BackColor = Color.Transparent
        lblRoleAkun.Font = New Font("Segoe UI", 8.25F)
        lblRoleAkun.ForeColor = Color.FromArgb(148, 163, 184)
        lblRoleAkun.Location = New Point(58, 30)
        lblRoleAkun.Name = "lblRoleAkun"
        lblRoleAkun.Size = New Size(156, 18)
        lblRoleAkun.TabIndex = 2
        lblRoleAkun.Text = "Role"
        '
        ' pnlJarakAkun
        '
        pnlJarakAkun.Dock = DockStyle.Bottom
        pnlJarakAkun.Location = New Point(12, 650)
        pnlJarakAkun.Name = "pnlJarakAkun"
        pnlJarakAkun.Size = New Size(224, 8)
        pnlJarakAkun.TabIndex = 3
        '
        ' btnKeluarAplikasi
        '
        btnKeluarAplikasi.Dock = DockStyle.Bottom
        btnKeluarAplikasi.FlatStyle = FlatStyle.Flat
        btnKeluarAplikasi.ForeColor = Color.FromArgb(252, 165, 165)
        btnKeluarAplikasi.Location = New Point(12, 658)
        btnKeluarAplikasi.Name = "btnKeluarAplikasi"
        btnKeluarAplikasi.Size = New Size(224, 40)
        btnKeluarAplikasi.TabIndex = 4
        btnKeluarAplikasi.Text = "Keluar"
        btnKeluarAplikasi.UseVisualStyleBackColor = False
        '
        ' pnlHeader
        '
        pnlHeader.BackColor = Color.White
        pnlHeader.Controls.Add(lblJudulHalaman)
        pnlHeader.Controls.Add(lblSubJudul)
        pnlHeader.Controls.Add(pnlHeaderKanan)
        pnlHeader.Controls.Add(pnlGarisHeader)
        pnlHeader.Dock = DockStyle.Top
        pnlHeader.Location = New Point(248, 0)
        pnlHeader.Name = "pnlHeader"
        pnlHeader.Size = New Size(1032, 78)
        pnlHeader.TabIndex = 1
        '
        ' lblJudulHalaman
        '
        lblJudulHalaman.AutoSize = True
        lblJudulHalaman.Font = New Font("Segoe UI Semibold", 15.75F)
        lblJudulHalaman.ForeColor = Color.FromArgb(15, 23, 42)
        lblJudulHalaman.Location = New Point(26, 12)
        lblJudulHalaman.Name = "lblJudulHalaman"
        lblJudulHalaman.Size = New Size(117, 30)
        lblJudulHalaman.TabIndex = 0
        lblJudulHalaman.Text = "Dashboard"
        '
        ' lblSubJudul
        '
        lblSubJudul.AutoSize = True
        lblSubJudul.Font = New Font("Segoe UI", 9.25F)
        lblSubJudul.ForeColor = Color.FromArgb(100, 116, 139)
        lblSubJudul.Location = New Point(29, 44)
        lblSubJudul.Name = "lblSubJudul"
        lblSubJudul.Size = New Size(160, 17)
        lblSubJudul.TabIndex = 1
        lblSubJudul.Text = "Ringkasan laporan kampus"
        '
        ' pnlHeaderKanan
        '
        pnlHeaderKanan.Controls.Add(lblWaktu)
        pnlHeaderKanan.Controls.Add(lblRole)
        pnlHeaderKanan.Controls.Add(btnTentang)
        pnlHeaderKanan.Dock = DockStyle.Right
        pnlHeaderKanan.Location = New Point(562, 0)
        pnlHeaderKanan.Name = "pnlHeaderKanan"
        pnlHeaderKanan.Size = New Size(470, 77)
        pnlHeaderKanan.TabIndex = 2
        '
        ' lblWaktu
        '
        lblWaktu.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        lblWaktu.Font = New Font("Segoe UI", 9.0F)
        lblWaktu.ForeColor = Color.FromArgb(100, 116, 139)
        lblWaktu.Location = New Point(8, 25)
        lblWaktu.Name = "lblWaktu"
        lblWaktu.Size = New Size(250, 28)
        lblWaktu.TabIndex = 0
        lblWaktu.Text = "Senin, 01 Januari 2026  08:00"
        lblWaktu.TextAlign = ContentAlignment.MiddleRight
        '
        ' lblRole
        '
        lblRole.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        lblRole.BackColor = Color.FromArgb(219, 234, 254)
        lblRole.Font = New Font("Segoe UI Semibold", 8.75F)
        lblRole.ForeColor = Color.FromArgb(30, 64, 175)
        lblRole.Location = New Point(266, 26)
        lblRole.Name = "lblRole"
        lblRole.Size = New Size(100, 26)
        lblRole.TabIndex = 1
        lblRole.Text = "Role"
        lblRole.TextAlign = ContentAlignment.MiddleCenter
        '
        ' btnTentang
        '
        btnTentang.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnTentang.Location = New Point(374, 22)
        btnTentang.Name = "btnTentang"
        btnTentang.Size = New Size(90, 34)
        btnTentang.TabIndex = 2
        btnTentang.Tag = "sekunder"
        btnTentang.Text = "Tentang"
        btnTentang.UseVisualStyleBackColor = True
        '
        ' pnlGarisHeader
        '
        pnlGarisHeader.BackColor = Color.FromArgb(226, 232, 240)
        pnlGarisHeader.Dock = DockStyle.Bottom
        pnlGarisHeader.Location = New Point(0, 77)
        pnlGarisHeader.Name = "pnlGarisHeader"
        pnlGarisHeader.Size = New Size(1032, 1)
        pnlGarisHeader.TabIndex = 3
        '
        ' pnlKonten
        '
        pnlKonten.BackColor = Color.FromArgb(241, 245, 249)
        pnlKonten.Controls.Add(pnlBeranda)
        pnlKonten.Dock = DockStyle.Fill
        pnlKonten.Location = New Point(248, 78)
        pnlKonten.Name = "pnlKonten"
        pnlKonten.Padding = New Padding(24, 20, 24, 20)
        pnlKonten.Size = New Size(1032, 682)
        pnlKonten.TabIndex = 2
        '
        ' pnlBeranda
        '
        pnlBeranda.Controls.Add(tlpBeranda)
        pnlBeranda.Dock = DockStyle.Fill
        pnlBeranda.Location = New Point(24, 20)
        pnlBeranda.Name = "pnlBeranda"
        pnlBeranda.Size = New Size(984, 642)
        pnlBeranda.TabIndex = 0
        '
        ' tlpBeranda
        '
        tlpBeranda.ColumnCount = 1
        tlpBeranda.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        tlpBeranda.Controls.Add(tlpKartu, 0, 0)
        tlpBeranda.Controls.Add(pnlKartuTabel, 0, 1)
        tlpBeranda.Dock = DockStyle.Fill
        tlpBeranda.Location = New Point(0, 0)
        tlpBeranda.Name = "tlpBeranda"
        tlpBeranda.RowCount = 2
        tlpBeranda.RowStyles.Add(New RowStyle(SizeType.Absolute, 104.0F))
        tlpBeranda.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        tlpBeranda.Size = New Size(984, 642)
        tlpBeranda.TabIndex = 0
        '
        ' tlpKartu
        '
        tlpKartu.ColumnCount = 4
        tlpKartu.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25.0F))
        tlpKartu.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25.0F))
        tlpKartu.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25.0F))
        tlpKartu.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25.0F))
        tlpKartu.Controls.Add(pnlKartu1, 0, 0)
        tlpKartu.Controls.Add(pnlKartu2, 1, 0)
        tlpKartu.Controls.Add(pnlKartu3, 2, 0)
        tlpKartu.Controls.Add(pnlKartu4, 3, 0)
        tlpKartu.Dock = DockStyle.Fill
        tlpKartu.Location = New Point(0, 0)
        tlpKartu.Margin = New Padding(0)
        tlpKartu.Name = "tlpKartu"
        tlpKartu.RowCount = 1
        tlpKartu.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        tlpKartu.Size = New Size(984, 104)
        tlpKartu.TabIndex = 0
        '
        ' pnlKartu1
        '
        pnlKartu1.Controls.Add(lblJudulKartu1)
        pnlKartu1.Controls.Add(lblNilaiKartu1)
        pnlKartu1.Dock = DockStyle.Fill
        pnlKartu1.Margin = New Padding(0, 0, 12, 0)
        pnlKartu1.Name = "pnlKartu1"
        pnlKartu1.TabIndex = 0
        '
        ' lblJudulKartu1
        '
        lblJudulKartu1.AutoSize = True
        lblJudulKartu1.Font = New Font("Segoe UI", 9.25F)
        lblJudulKartu1.ForeColor = Color.FromArgb(100, 116, 139)
        lblJudulKartu1.Location = New Point(22, 20)
        lblJudulKartu1.Name = "lblJudulKartu1"
        lblJudulKartu1.Size = New Size(84, 17)
        lblJudulKartu1.TabIndex = 1
        lblJudulKartu1.Text = "Total Laporan"
        '
        ' lblNilaiKartu1
        '
        lblNilaiKartu1.AutoSize = True
        lblNilaiKartu1.Font = New Font("Segoe UI Semibold", 20.25F)
        lblNilaiKartu1.ForeColor = Color.FromArgb(15, 23, 42)
        lblNilaiKartu1.Location = New Point(19, 40)
        lblNilaiKartu1.Name = "lblNilaiKartu1"
        lblNilaiKartu1.Size = New Size(30, 37)
        lblNilaiKartu1.TabIndex = 2
        lblNilaiKartu1.Text = "0"
        '
        ' pnlKartu2
        '
        pnlKartu2.Controls.Add(lblJudulKartu2)
        pnlKartu2.Controls.Add(lblNilaiKartu2)
        pnlKartu2.Dock = DockStyle.Fill
        pnlKartu2.Margin = New Padding(6, 0, 6, 0)
        pnlKartu2.Name = "pnlKartu2"
        pnlKartu2.TabIndex = 1
        '
        ' lblJudulKartu2
        '
        lblJudulKartu2.AutoSize = True
        lblJudulKartu2.Font = New Font("Segoe UI", 9.25F)
        lblJudulKartu2.ForeColor = Color.FromArgb(100, 116, 139)
        lblJudulKartu2.Location = New Point(22, 20)
        lblJudulKartu2.Name = "lblJudulKartu2"
        lblJudulKartu2.Size = New Size(64, 17)
        lblJudulKartu2.TabIndex = 1
        lblJudulKartu2.Text = "Menunggu"
        '
        ' lblNilaiKartu2
        '
        lblNilaiKartu2.AutoSize = True
        lblNilaiKartu2.Font = New Font("Segoe UI Semibold", 20.25F)
        lblNilaiKartu2.ForeColor = Color.FromArgb(15, 23, 42)
        lblNilaiKartu2.Location = New Point(19, 40)
        lblNilaiKartu2.Name = "lblNilaiKartu2"
        lblNilaiKartu2.Size = New Size(30, 37)
        lblNilaiKartu2.TabIndex = 2
        lblNilaiKartu2.Text = "0"
        '
        ' pnlKartu3
        '
        pnlKartu3.Controls.Add(lblJudulKartu3)
        pnlKartu3.Controls.Add(lblNilaiKartu3)
        pnlKartu3.Dock = DockStyle.Fill
        pnlKartu3.Margin = New Padding(6, 0, 6, 0)
        pnlKartu3.Name = "pnlKartu3"
        pnlKartu3.TabIndex = 2
        '
        ' lblJudulKartu3
        '
        lblJudulKartu3.AutoSize = True
        lblJudulKartu3.Font = New Font("Segoe UI", 9.25F)
        lblJudulKartu3.ForeColor = Color.FromArgb(100, 116, 139)
        lblJudulKartu3.Location = New Point(22, 20)
        lblJudulKartu3.Name = "lblJudulKartu3"
        lblJudulKartu3.Size = New Size(68, 17)
        lblJudulKartu3.TabIndex = 1
        lblJudulKartu3.Text = "Ditugaskan"
        '
        ' lblNilaiKartu3
        '
        lblNilaiKartu3.AutoSize = True
        lblNilaiKartu3.Font = New Font("Segoe UI Semibold", 20.25F)
        lblNilaiKartu3.ForeColor = Color.FromArgb(15, 23, 42)
        lblNilaiKartu3.Location = New Point(19, 40)
        lblNilaiKartu3.Name = "lblNilaiKartu3"
        lblNilaiKartu3.Size = New Size(30, 37)
        lblNilaiKartu3.TabIndex = 2
        lblNilaiKartu3.Text = "0"
        '
        ' pnlKartu4
        '
        pnlKartu4.Controls.Add(lblJudulKartu4)
        pnlKartu4.Controls.Add(lblNilaiKartu4)
        pnlKartu4.Dock = DockStyle.Fill
        pnlKartu4.Margin = New Padding(12, 0, 0, 0)
        pnlKartu4.Name = "pnlKartu4"
        pnlKartu4.TabIndex = 3
        '
        ' lblJudulKartu4
        '
        lblJudulKartu4.AutoSize = True
        lblJudulKartu4.Font = New Font("Segoe UI", 9.25F)
        lblJudulKartu4.ForeColor = Color.FromArgb(100, 116, 139)
        lblJudulKartu4.Location = New Point(22, 20)
        lblJudulKartu4.Name = "lblJudulKartu4"
        lblJudulKartu4.Size = New Size(45, 17)
        lblJudulKartu4.TabIndex = 1
        lblJudulKartu4.Text = "Selesai"
        '
        ' lblNilaiKartu4
        '
        lblNilaiKartu4.AutoSize = True
        lblNilaiKartu4.Font = New Font("Segoe UI Semibold", 20.25F)
        lblNilaiKartu4.ForeColor = Color.FromArgb(15, 23, 42)
        lblNilaiKartu4.Location = New Point(19, 40)
        lblNilaiKartu4.Name = "lblNilaiKartu4"
        lblNilaiKartu4.Size = New Size(30, 37)
        lblNilaiKartu4.TabIndex = 2
        lblNilaiKartu4.Text = "0"
        '
        ' pnlKartuTabel
        '
        pnlKartuTabel.Controls.Add(dgvLaporanTerbaru)
        pnlKartuTabel.Controls.Add(pnlJarakTabel)
        pnlKartuTabel.Controls.Add(tlpFilterTabel)
        pnlKartuTabel.Controls.Add(lblPetunjukTabel)
        pnlKartuTabel.Dock = DockStyle.Fill
        pnlKartuTabel.Margin = New Padding(0, 16, 0, 0)
        pnlKartuTabel.Name = "pnlKartuTabel"
        pnlKartuTabel.Padding = New Padding(20, 14, 20, 10)
        pnlKartuTabel.TabIndex = 1
        '
        ' tlpFilterTabel
        '
        tlpFilterTabel.ColumnCount = 4
        tlpFilterTabel.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        tlpFilterTabel.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 160.0F))
        tlpFilterTabel.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 230.0F))
        tlpFilterTabel.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 104.0F))
        tlpFilterTabel.Controls.Add(lblLaporanTerbaru, 0, 0)
        tlpFilterTabel.Controls.Add(cboFilterStatus, 1, 0)
        tlpFilterTabel.Controls.Add(txtCariPelapor, 2, 0)
        tlpFilterTabel.Controls.Add(btnCari, 3, 0)
        tlpFilterTabel.Dock = DockStyle.Top
        tlpFilterTabel.Name = "tlpFilterTabel"
        tlpFilterTabel.RowCount = 1
        tlpFilterTabel.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        tlpFilterTabel.Size = New Size(944, 44)
        tlpFilterTabel.TabIndex = 0
        '
        ' lblLaporanTerbaru
        '
        lblLaporanTerbaru.Anchor = AnchorStyles.Left
        lblLaporanTerbaru.AutoSize = True
        lblLaporanTerbaru.Font = New Font("Segoe UI Semibold", 12.0F)
        lblLaporanTerbaru.ForeColor = Color.FromArgb(15, 23, 42)
        lblLaporanTerbaru.Margin = New Padding(0)
        lblLaporanTerbaru.Name = "lblLaporanTerbaru"
        lblLaporanTerbaru.Size = New Size(132, 21)
        lblLaporanTerbaru.TabIndex = 0
        lblLaporanTerbaru.Text = "Laporan Terbaru"
        '
        ' cboFilterStatus
        '
        cboFilterStatus.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        cboFilterStatus.DropDownStyle = ComboBoxStyle.DropDownList
        cboFilterStatus.FlatStyle = FlatStyle.System
        cboFilterStatus.Font = New Font("Segoe UI", 10.0F)
        cboFilterStatus.FormattingEnabled = True
        cboFilterStatus.Margin = New Padding(8, 0, 0, 0)
        cboFilterStatus.Name = "cboFilterStatus"
        cboFilterStatus.Size = New Size(152, 25)
        cboFilterStatus.TabIndex = 1
        '
        ' txtCariPelapor
        '
        txtCariPelapor.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        txtCariPelapor.BorderStyle = BorderStyle.FixedSingle
        txtCariPelapor.Font = New Font("Segoe UI", 10.0F)
        txtCariPelapor.Margin = New Padding(8, 0, 0, 0)
        txtCariPelapor.Name = "txtCariPelapor"
        txtCariPelapor.PlaceholderText = "Cari kode, nama, unit..."
        txtCariPelapor.Size = New Size(222, 25)
        txtCariPelapor.TabIndex = 2
        '
        ' btnCari
        '
        btnCari.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        btnCari.Margin = New Padding(8, 0, 0, 0)
        btnCari.Name = "btnCari"
        btnCari.Size = New Size(96, 34)
        btnCari.TabIndex = 3
        btnCari.Tag = "utama"
        btnCari.Text = "Cari"
        btnCari.UseVisualStyleBackColor = True
        '
        ' pnlJarakTabel
        '
        pnlJarakTabel.Dock = DockStyle.Top
        pnlJarakTabel.Name = "pnlJarakTabel"
        pnlJarakTabel.Size = New Size(944, 8)
        pnlJarakTabel.TabIndex = 1
        '
        ' lblPetunjukTabel
        '
        lblPetunjukTabel.Dock = DockStyle.Bottom
        lblPetunjukTabel.Font = New Font("Segoe UI", 8.75F)
        lblPetunjukTabel.ForeColor = Color.FromArgb(100, 116, 139)
        lblPetunjukTabel.Name = "lblPetunjukTabel"
        lblPetunjukTabel.Size = New Size(944, 26)
        lblPetunjukTabel.TabIndex = 3
        lblPetunjukTabel.Text = "Klik salah satu laporan untuk melihat detailnya."
        lblPetunjukTabel.TextAlign = ContentAlignment.BottomLeft
        '
        ' dgvLaporanTerbaru
        '
        dgvLaporanTerbaru.AllowUserToAddRows = False
        dgvLaporanTerbaru.AllowUserToDeleteRows = False
        dgvLaporanTerbaru.AutoGenerateColumns = False
        dgvLaporanTerbaru.BackgroundColor = Color.White
        dgvLaporanTerbaru.BorderStyle = BorderStyle.None
        dgvLaporanTerbaru.Columns.AddRange(New DataGridViewColumn() {colId, colKode, colTanggal, colPelapor, colLokasi, colUnit, colRuangan, colFasilitas, colPrioritas, colStatus, colTeknisi, colTarget})
        dgvLaporanTerbaru.Cursor = Cursors.Hand
        dgvLaporanTerbaru.Dock = DockStyle.Fill
        dgvLaporanTerbaru.Name = "dgvLaporanTerbaru"
        dgvLaporanTerbaru.ReadOnly = True
        dgvLaporanTerbaru.RowHeadersVisible = False
        dgvLaporanTerbaru.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvLaporanTerbaru.TabIndex = 2
        '
        ' colId
        '
        colId.DataPropertyName = "id"
        colId.HeaderText = "ID"
        colId.Name = "colId"
        colId.ReadOnly = True
        colId.Visible = False
        '
        ' colKode
        '
        colKode.DataPropertyName = "kode_laporan"
        colKode.HeaderText = "Kode Laporan"
        colKode.Name = "colKode"
        colKode.ReadOnly = True
        '
        ' colTanggal
        '
        gayaTanggal.Format = "dd MMM yyyy"
        colTanggal.DataPropertyName = "tanggal_laporan"
        colTanggal.DefaultCellStyle = gayaTanggal
        colTanggal.HeaderText = "Tanggal"
        colTanggal.Name = "colTanggal"
        colTanggal.ReadOnly = True
        '
        ' colPelapor
        '
        colPelapor.DataPropertyName = "pelapor"
        colPelapor.HeaderText = "Pelapor"
        colPelapor.Name = "colPelapor"
        colPelapor.ReadOnly = True
        '
        ' colLokasi
        '
        colLokasi.DataPropertyName = "tempat"
        colLokasi.HeaderText = "Lokasi"
        colLokasi.Name = "colLokasi"
        colLokasi.ReadOnly = True
        '
        ' colUnit
        '
        colUnit.DataPropertyName = "unit"
        colUnit.HeaderText = "Unit"
        colUnit.Name = "colUnit"
        colUnit.Visible = False
        colUnit.ReadOnly = True
        '
        ' colRuangan
        '
        colRuangan.DataPropertyName = "ruangan"
        colRuangan.HeaderText = "Ruangan"
        colRuangan.Name = "colRuangan"
        colRuangan.Visible = False
        colRuangan.ReadOnly = True
        '
        ' colFasilitas
        '
        colFasilitas.DataPropertyName = "fasilitas"
        colFasilitas.HeaderText = "Fasilitas"
        colFasilitas.Name = "colFasilitas"
        colFasilitas.ReadOnly = True
        '
        ' colPrioritas
        '
        colPrioritas.DataPropertyName = "prioritas"
        colPrioritas.HeaderText = "Prioritas"
        colPrioritas.Name = "colPrioritas"
        colPrioritas.ReadOnly = True
        '
        ' colStatus
        '
        colStatus.DataPropertyName = "status"
        colStatus.HeaderText = "Status"
        colStatus.Name = "colStatus"
        colStatus.ReadOnly = True
        '
        ' colTeknisi
        '
        colTeknisi.DataPropertyName = "teknisi"
        colTeknisi.HeaderText = "Teknisi"
        colTeknisi.Name = "colTeknisi"
        colTeknisi.ReadOnly = True
        colTeknisi.Visible = False
        '
        ' colTarget
        '
        gayaTarget.Format = "dd MMM yyyy"
        gayaTarget.NullValue = "-"
        colTarget.DataPropertyName = "tanggal_target"
        colTarget.DefaultCellStyle = gayaTarget
        colTarget.HeaderText = "Target"
        colTarget.Name = "colTarget"
        colTarget.ReadOnly = True
        colTarget.Visible = False
        '
        ' tmrJam
        '
        tmrJam.Interval = 1000
        '
        ' FrmDashboardDasar
        '
        AutoScaleDimensions = New SizeF(96.0F, 96.0F)
        AutoScaleMode = AutoScaleMode.Dpi
        BackColor = Color.FromArgb(241, 245, 249)
        ClientSize = New Size(1280, 760)
        Controls.Add(pnlKonten)
        Controls.Add(pnlHeader)
        Controls.Add(pnlSidebar)
        Font = New Font("Segoe UI", 9.75F)
        MinimumSize = New Size(1100, 680)
        Name = "FrmDashboardDasar"
        StartPosition = FormStartPosition.CenterScreen
        Text = "FixCampus"
        WindowState = FormWindowState.Maximized
        pnlSidebar.ResumeLayout(False)
        pnlLogo.ResumeLayout(False)
        pnlLogo.PerformLayout()
        pnlAkun.ResumeLayout(False)
        CType(picAvatar, ISupportInitialize).EndInit()
        pnlHeader.ResumeLayout(False)
        pnlHeader.PerformLayout()
        pnlHeaderKanan.ResumeLayout(False)
        pnlKonten.ResumeLayout(False)
        pnlBeranda.ResumeLayout(False)
        tlpBeranda.ResumeLayout(False)
        tlpKartu.ResumeLayout(False)
        pnlKartu1.ResumeLayout(False)
        pnlKartu1.PerformLayout()
        pnlKartu2.ResumeLayout(False)
        pnlKartu2.PerformLayout()
        pnlKartu3.ResumeLayout(False)
        pnlKartu3.PerformLayout()
        pnlKartu4.ResumeLayout(False)
        pnlKartu4.PerformLayout()
        pnlKartuTabel.ResumeLayout(False)
        tlpFilterTabel.ResumeLayout(False)
        tlpFilterTabel.PerformLayout()
        CType(dgvLaporanTerbaru, ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub
End Class
