Option Strict On
Option Explicit On

Imports System.ComponentModel
Imports System.Drawing
Imports System.Windows.Forms

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmBuatLaporanPelapor
    Inherits Form

    Private components As IContainer
    Friend WithEvents pnlLatar As Panel
    Friend WithEvents tlpRoot As TableLayoutPanel
    ' ---- Kartu kiri: form ----
    Friend WithEvents pnlKartuForm As PanelKartu
    Friend WithEvents tlpForm As TableLayoutPanel
    Friend WithEvents pnlJudulForm As Panel
    Friend WithEvents lblJudulForm As Label
    Friend WithEvents lblJudulFormSub As Label
    Friend WithEvents lblKodeLaporan As Label
    Friend WithEvents lblSeksiPelapor As Label
    Friend WithEvents lblNamaPelapor As Label
    Friend WithEvents lblTanggal As Label
    Friend WithEvents txtNamaPelapor As TextBox
    Friend WithEvents dtpTanggal As DateTimePicker
    Friend WithEvents lblSeksiLokasi As Label
    Friend WithEvents lblLokasi As Label
    Friend WithEvents lblUnit As Label
    Friend WithEvents cboLokasi As ComboBox
    Friend WithEvents cboUnit As ComboBox
    Friend WithEvents lblRuangan As Label
    Friend WithEvents lblFasilitas As Label
    Friend WithEvents txtRuangan As TextBox
    Friend WithEvents cboFasilitas As ComboBox
    Friend WithEvents lblSeksiDeskripsi As Label
    Friend WithEvents txtDeskripsi As TextBox
    Friend WithEvents lblJumlahKarakter As Label
    Friend WithEvents pnlGarisBawah As Panel
    Friend WithEvents lblInfoAlur As Label
    Friend WithEvents flpTombolLaporan As FlowLayoutPanel
    Friend WithEvents btnSimpan As Button
    Friend WithEvents btnBersihkan As Button
    ' ---- Kartu kanan: foto ----
    Friend WithEvents pnlKartuFoto As PanelKartu
    Friend WithEvents tlpFoto As TableLayoutPanel
    Friend WithEvents lblSeksiFoto As Label
    Friend WithEvents lblFotoSub As Label
    Friend WithEvents pnlAreaFoto As Panel
    Friend WithEvents picFoto As PictureBox
    Friend WithEvents lblPlaceholderFoto As Label
    Friend WithEvents tlpAksiFoto As TableLayoutPanel
    Friend WithEvents btnAmbilFoto As Button
    Friend WithEvents btnUnggahFoto As Button
    Friend WithEvents btnHapusFoto As Button
    Friend WithEvents lblFotoInfo As Label
    Friend WithEvents pnlGarisFoto As Panel
    Friend WithEvents lblTipsFoto As Label
    Friend WithEvents ofdFoto As OpenFileDialog
    Friend WithEvents ttBantuan As ToolTip
    Friend WithEvents errLaporan As ErrorProvider

    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then components.Dispose()
        MyBase.Dispose(disposing)
    End Sub

    Private Sub InitializeComponent()
        components = New Container()
        pnlLatar = New Panel()
        tlpRoot = New TableLayoutPanel()
        pnlKartuForm = New PanelKartu()
        tlpForm = New TableLayoutPanel()
        pnlJudulForm = New Panel()
        lblJudulForm = New Label()
        lblJudulFormSub = New Label()
        lblKodeLaporan = New Label()
        lblSeksiPelapor = New Label()
        lblNamaPelapor = New Label()
        lblTanggal = New Label()
        txtNamaPelapor = New TextBox()
        dtpTanggal = New DateTimePicker()
        lblSeksiLokasi = New Label()
        lblLokasi = New Label()
        lblUnit = New Label()
        cboLokasi = New ComboBox()
        cboUnit = New ComboBox()
        lblRuangan = New Label()
        lblFasilitas = New Label()
        txtRuangan = New TextBox()
        cboFasilitas = New ComboBox()
        lblSeksiDeskripsi = New Label()
        txtDeskripsi = New TextBox()
        lblJumlahKarakter = New Label()
        pnlGarisBawah = New Panel()
        lblInfoAlur = New Label()
        flpTombolLaporan = New FlowLayoutPanel()
        btnSimpan = New Button()
        btnBersihkan = New Button()
        pnlKartuFoto = New PanelKartu()
        tlpFoto = New TableLayoutPanel()
        lblSeksiFoto = New Label()
        lblFotoSub = New Label()
        pnlAreaFoto = New Panel()
        picFoto = New PictureBox()
        lblPlaceholderFoto = New Label()
        tlpAksiFoto = New TableLayoutPanel()
        btnAmbilFoto = New Button()
        btnUnggahFoto = New Button()
        btnHapusFoto = New Button()
        lblFotoInfo = New Label()
        pnlGarisFoto = New Panel()
        lblTipsFoto = New Label()
        ofdFoto = New OpenFileDialog()
        ttBantuan = New ToolTip(components)
        errLaporan = New ErrorProvider(components)
        pnlLatar.SuspendLayout()
        tlpRoot.SuspendLayout()
        pnlKartuForm.SuspendLayout()
        tlpForm.SuspendLayout()
        pnlJudulForm.SuspendLayout()
        flpTombolLaporan.SuspendLayout()
        pnlKartuFoto.SuspendLayout()
        tlpFoto.SuspendLayout()
        pnlAreaFoto.SuspendLayout()
        CType(picFoto, ISupportInitialize).BeginInit()
        tlpAksiFoto.SuspendLayout()
        CType(errLaporan, ISupportInitialize).BeginInit()
        SuspendLayout()
        '
        ' pnlLatar (bisa digulir bila layar pendek)
        '
        pnlLatar.AutoScroll = True
        pnlLatar.BackColor = Color.FromArgb(241, 245, 249)
        pnlLatar.Controls.Add(tlpRoot)
        pnlLatar.Dock = DockStyle.Fill
        pnlLatar.Name = "pnlLatar"
        pnlLatar.TabIndex = 0
        '
        ' tlpRoot  (form 60% | foto 40%)
        '
        tlpRoot.ColumnCount = 2
        tlpRoot.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 60.0F))
        tlpRoot.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 40.0F))
        tlpRoot.Controls.Add(pnlKartuForm, 0, 0)
        tlpRoot.Controls.Add(pnlKartuFoto, 1, 0)
        tlpRoot.Dock = DockStyle.Fill
        tlpRoot.Margin = New Padding(0)
        tlpRoot.Name = "tlpRoot"
        tlpRoot.RowCount = 1
        tlpRoot.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        tlpRoot.TabIndex = 0
        '
        ' ===================== KARTU FORM =====================
        '
        pnlKartuForm.Controls.Add(tlpForm)
        pnlKartuForm.Dock = DockStyle.Fill
        pnlKartuForm.Margin = New Padding(0, 0, 8, 0)
        pnlKartuForm.Name = "pnlKartuForm"
        pnlKartuForm.Padding = New Padding(28, 22, 28, 18)
        pnlKartuForm.TabIndex = 0
        '
        ' tlpForm
        '
        tlpForm.ColumnCount = 2
        tlpForm.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
        tlpForm.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
        tlpForm.Controls.Add(pnlJudulForm, 0, 0)
        tlpForm.Controls.Add(lblSeksiPelapor, 0, 1)
        tlpForm.Controls.Add(lblNamaPelapor, 0, 2)
        tlpForm.Controls.Add(lblTanggal, 1, 2)
        tlpForm.Controls.Add(txtNamaPelapor, 0, 3)
        tlpForm.Controls.Add(dtpTanggal, 1, 3)
        tlpForm.Controls.Add(lblSeksiLokasi, 0, 4)
        tlpForm.Controls.Add(lblLokasi, 0, 5)
        tlpForm.Controls.Add(lblUnit, 1, 5)
        tlpForm.Controls.Add(cboLokasi, 0, 6)
        tlpForm.Controls.Add(cboUnit, 1, 6)
        tlpForm.Controls.Add(lblRuangan, 0, 7)
        tlpForm.Controls.Add(lblFasilitas, 1, 7)
        tlpForm.Controls.Add(txtRuangan, 0, 8)
        tlpForm.Controls.Add(cboFasilitas, 1, 8)
        tlpForm.Controls.Add(lblSeksiDeskripsi, 0, 9)
        tlpForm.Controls.Add(txtDeskripsi, 0, 10)
        tlpForm.Controls.Add(lblJumlahKarakter, 0, 11)
        tlpForm.Controls.Add(pnlGarisBawah, 0, 12)
        tlpForm.Controls.Add(lblInfoAlur, 0, 13)
        tlpForm.Controls.Add(flpTombolLaporan, 1, 13)
        tlpForm.Dock = DockStyle.Fill
        tlpForm.Margin = New Padding(0)
        tlpForm.Name = "tlpForm"
        tlpForm.RowCount = 14
        tlpForm.RowStyles.Add(New RowStyle(SizeType.Absolute, 62.0F))
        tlpForm.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpForm.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpForm.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpForm.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpForm.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpForm.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpForm.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpForm.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpForm.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpForm.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        tlpForm.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpForm.RowStyles.Add(New RowStyle(SizeType.Absolute, 25.0F))
        tlpForm.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpForm.SetColumnSpan(pnlJudulForm, 2)
        tlpForm.SetColumnSpan(lblSeksiPelapor, 2)
        tlpForm.SetColumnSpan(lblSeksiLokasi, 2)
        tlpForm.SetColumnSpan(lblSeksiDeskripsi, 2)
        tlpForm.SetColumnSpan(txtDeskripsi, 2)
        tlpForm.SetColumnSpan(lblJumlahKarakter, 2)
        tlpForm.SetColumnSpan(pnlGarisBawah, 2)
        tlpForm.TabIndex = 0
        '
        ' pnlJudulForm
        '
        pnlJudulForm.Controls.Add(lblKodeLaporan)
        pnlJudulForm.Controls.Add(lblJudulForm)
        pnlJudulForm.Controls.Add(lblJudulFormSub)
        pnlJudulForm.Dock = DockStyle.Fill
        pnlJudulForm.Margin = New Padding(0)
        pnlJudulForm.Name = "pnlJudulForm"
        pnlJudulForm.Size = New Size(600, 62)
        '
        lblJudulForm.AutoSize = True
        lblJudulForm.Font = New Font("Segoe UI Semibold", 15.0F)
        lblJudulForm.ForeColor = Color.FromArgb(15, 23, 42)
        lblJudulForm.Location = New Point(0, 0)
        lblJudulForm.Name = "lblJudulForm"
        lblJudulForm.Text = "Laporkan Kerusakan"
        '
        lblJudulFormSub.AutoSize = True
        lblJudulFormSub.Font = New Font("Segoe UI", 10.0F)
        lblJudulFormSub.ForeColor = Color.FromArgb(100, 116, 139)
        lblJudulFormSub.Location = New Point(1, 32)
        lblJudulFormSub.Name = "lblJudulFormSub"
        lblJudulFormSub.Text = "Kolom bertanda * wajib diisi."
        '
        lblKodeLaporan.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        lblKodeLaporan.BackColor = Color.FromArgb(241, 245, 249)
        lblKodeLaporan.Font = New Font("Segoe UI Semibold", 9.5F)
        lblKodeLaporan.ForeColor = Color.FromArgb(100, 116, 139)
        lblKodeLaporan.Location = New Point(380, 4)
        lblKodeLaporan.Name = "lblKodeLaporan"
        lblKodeLaporan.Size = New Size(220, 28)
        lblKodeLaporan.Text = "Kode: otomatis saat dikirim"
        lblKodeLaporan.TextAlign = ContentAlignment.MiddleCenter
        '
        ' judul bagian
        '
        lblSeksiPelapor.AutoSize = True
        lblSeksiPelapor.Font = New Font("Segoe UI Semibold", 9.5F)
        lblSeksiPelapor.ForeColor = Color.FromArgb(37, 99, 235)
        lblSeksiPelapor.Margin = New Padding(0, 4, 0, 8)
        lblSeksiPelapor.Name = "lblSeksiPelapor"
        lblSeksiPelapor.Text = "1   INFORMASI PELAPOR"
        lblSeksiLokasi.AutoSize = True
        lblSeksiLokasi.Font = New Font("Segoe UI Semibold", 9.5F)
        lblSeksiLokasi.ForeColor = Color.FromArgb(37, 99, 235)
        lblSeksiLokasi.Margin = New Padding(0, 8, 0, 8)
        lblSeksiLokasi.Name = "lblSeksiLokasi"
        lblSeksiLokasi.Text = "2   LOKASI && FASILITAS"
        lblSeksiDeskripsi.AutoSize = True
        lblSeksiDeskripsi.Font = New Font("Segoe UI Semibold", 9.5F)
        lblSeksiDeskripsi.ForeColor = Color.FromArgb(37, 99, 235)
        lblSeksiDeskripsi.Margin = New Padding(0, 8, 0, 8)
        lblSeksiDeskripsi.Name = "lblSeksiDeskripsi"
        lblSeksiDeskripsi.Text = "3   DESKRIPSI KERUSAKAN *"
        '
        ' label kolom
        '
        lblNamaPelapor.AutoSize = True
        lblNamaPelapor.Font = New Font("Segoe UI Semibold", 10.25F)
        lblNamaPelapor.ForeColor = Color.FromArgb(51, 65, 85)
        lblNamaPelapor.Margin = New Padding(0, 0, 10, 4)
        lblNamaPelapor.Name = "lblNamaPelapor"
        lblNamaPelapor.Text = "Pelapor"
        lblTanggal.AutoSize = True
        lblTanggal.Font = New Font("Segoe UI Semibold", 10.25F)
        lblTanggal.ForeColor = Color.FromArgb(51, 65, 85)
        lblTanggal.Margin = New Padding(10, 0, 0, 4)
        lblTanggal.Name = "lblTanggal"
        lblTanggal.Text = "Tanggal kejadian *"
        lblLokasi.AutoSize = True
        lblLokasi.Font = New Font("Segoe UI Semibold", 10.25F)
        lblLokasi.ForeColor = Color.FromArgb(51, 65, 85)
        lblLokasi.Margin = New Padding(0, 0, 10, 4)
        lblLokasi.Name = "lblLokasi"
        lblLokasi.Text = "Lokasi / gedung *"
        lblUnit.AutoSize = True
        lblUnit.Font = New Font("Segoe UI Semibold", 10.25F)
        lblUnit.ForeColor = Color.FromArgb(51, 65, 85)
        lblUnit.Margin = New Padding(10, 0, 0, 4)
        lblUnit.Name = "lblUnit"
        lblUnit.Text = "Unit *"
        lblRuangan.AutoSize = True
        lblRuangan.Font = New Font("Segoe UI Semibold", 10.25F)
        lblRuangan.ForeColor = Color.FromArgb(51, 65, 85)
        lblRuangan.Margin = New Padding(0, 0, 10, 4)
        lblRuangan.Name = "lblRuangan"
        lblRuangan.Text = "Ruangan *"
        lblFasilitas.AutoSize = True
        lblFasilitas.Font = New Font("Segoe UI Semibold", 10.25F)
        lblFasilitas.ForeColor = Color.FromArgb(51, 65, 85)
        lblFasilitas.Margin = New Padding(10, 0, 0, 4)
        lblFasilitas.Name = "lblFasilitas"
        lblFasilitas.Text = "Fasilitas yang rusak *"
        '
        ' isian
        '
        txtNamaPelapor.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        txtNamaPelapor.Font = New Font("Segoe UI", 11.0F)
        txtNamaPelapor.Margin = New Padding(0, 0, 10, 14)
        txtNamaPelapor.Name = "txtNamaPelapor"
        txtNamaPelapor.ReadOnly = True
        txtNamaPelapor.TabStop = False
        dtpTanggal.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        dtpTanggal.CustomFormat = "dd MMMM yyyy"
        dtpTanggal.Font = New Font("Segoe UI", 11.0F)
        dtpTanggal.Format = DateTimePickerFormat.Custom
        dtpTanggal.Margin = New Padding(10, 0, 0, 14)
        dtpTanggal.Name = "dtpTanggal"
        dtpTanggal.TabIndex = 1
        cboLokasi.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        cboLokasi.DropDownStyle = ComboBoxStyle.DropDownList
        cboLokasi.Font = New Font("Segoe UI", 11.0F)
        cboLokasi.Margin = New Padding(0, 0, 10, 14)
        cboLokasi.Name = "cboLokasi"
        cboLokasi.TabIndex = 2
        cboUnit.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        cboUnit.DropDownStyle = ComboBoxStyle.DropDownList
        cboUnit.Font = New Font("Segoe UI", 11.0F)
        cboUnit.Margin = New Padding(10, 0, 0, 14)
        cboUnit.Name = "cboUnit"
        cboUnit.TabIndex = 3
        txtRuangan.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        txtRuangan.Font = New Font("Segoe UI", 11.0F)
        txtRuangan.Margin = New Padding(0, 0, 10, 14)
        txtRuangan.MaxLength = 120
        txtRuangan.Name = "txtRuangan"
        txtRuangan.PlaceholderText = "Contoh: B3006"
        txtRuangan.TabIndex = 4
        cboFasilitas.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        cboFasilitas.DropDownStyle = ComboBoxStyle.DropDownList
        cboFasilitas.Font = New Font("Segoe UI", 11.0F)
        cboFasilitas.Margin = New Padding(10, 0, 0, 14)
        cboFasilitas.Name = "cboFasilitas"
        cboFasilitas.TabIndex = 5
        '
        ' txtDeskripsi
        '
        txtDeskripsi.Dock = DockStyle.Fill
        txtDeskripsi.Font = New Font("Segoe UI", 11.0F)
        txtDeskripsi.Margin = New Padding(1, 1, 1, 0)
        txtDeskripsi.MaxLength = 1000
        txtDeskripsi.MinimumSize = New Size(0, 90)
        txtDeskripsi.Multiline = True
        txtDeskripsi.Name = "txtDeskripsi"
        txtDeskripsi.PlaceholderText = "Contoh: AC di depan kelas tidak dingin dan meneteskan air sejak Senin."
        txtDeskripsi.ScrollBars = ScrollBars.Vertical
        txtDeskripsi.TabIndex = 6
        '
        lblJumlahKarakter.AutoSize = True
        lblJumlahKarakter.Font = New Font("Segoe UI", 9.5F)
        lblJumlahKarakter.ForeColor = Color.FromArgb(100, 116, 139)
        lblJumlahKarakter.Margin = New Padding(0, 6, 0, 0)
        lblJumlahKarakter.Name = "lblJumlahKarakter"
        lblJumlahKarakter.Text = "0 / 1000 karakter (min. 10)"
        '
        pnlGarisBawah.BackColor = Color.FromArgb(226, 232, 240)
        pnlGarisBawah.Dock = DockStyle.Fill
        pnlGarisBawah.Margin = New Padding(0, 12, 0, 12)
        pnlGarisBawah.Name = "pnlGarisBawah"
        '
        lblInfoAlur.Anchor = AnchorStyles.Left
        lblInfoAlur.AutoSize = True
        lblInfoAlur.Font = New Font("Segoe UI", 9.5F)
        lblInfoAlur.ForeColor = Color.FromArgb(100, 116, 139)
        lblInfoAlur.Margin = New Padding(0, 0, 10, 0)
        lblInfoAlur.Name = "lblInfoAlur"
        lblInfoAlur.Text = "Status laporan bisa dipantau" & vbCrLf & "di menu Riwayat Laporan."
        '
        flpTombolLaporan.Anchor = AnchorStyles.Right
        flpTombolLaporan.AutoSize = True
        flpTombolLaporan.AutoSizeMode = AutoSizeMode.GrowAndShrink
        flpTombolLaporan.Controls.Add(btnSimpan)
        flpTombolLaporan.Controls.Add(btnBersihkan)
        flpTombolLaporan.FlowDirection = FlowDirection.RightToLeft
        flpTombolLaporan.Margin = New Padding(0)
        flpTombolLaporan.Name = "flpTombolLaporan"
        flpTombolLaporan.WrapContents = False
        btnSimpan.Margin = New Padding(0)
        btnSimpan.Name = "btnSimpan"
        btnSimpan.Size = New Size(160, 44)
        btnSimpan.TabIndex = 7
        btnSimpan.Tag = "utama"
        btnSimpan.Text = "Kirim Laporan"
        btnBersihkan.Margin = New Padding(0, 0, 10, 0)
        btnBersihkan.Name = "btnBersihkan"
        btnBersihkan.Size = New Size(120, 44)
        btnBersihkan.TabIndex = 8
        btnBersihkan.Tag = "bahayalembut"
        btnBersihkan.Text = "Bersihkan"
        btnBersihkan.UseVisualStyleBackColor = False
        '
        ' ===================== KARTU FOTO =====================
        '
        pnlKartuFoto.Controls.Add(tlpFoto)
        pnlKartuFoto.Dock = DockStyle.Fill
        pnlKartuFoto.Margin = New Padding(8, 0, 0, 0)
        pnlKartuFoto.Name = "pnlKartuFoto"
        pnlKartuFoto.Padding = New Padding(24, 22, 24, 18)
        pnlKartuFoto.TabIndex = 1
        '
        tlpFoto.ColumnCount = 1
        tlpFoto.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        tlpFoto.Controls.Add(lblSeksiFoto, 0, 0)
        tlpFoto.Controls.Add(lblFotoSub, 0, 1)
        tlpFoto.Controls.Add(pnlAreaFoto, 0, 2)
        tlpFoto.Controls.Add(tlpAksiFoto, 0, 3)
        tlpFoto.Controls.Add(pnlGarisFoto, 0, 4)
        tlpFoto.Controls.Add(lblTipsFoto, 0, 5)
        tlpFoto.Dock = DockStyle.Fill
        tlpFoto.Margin = New Padding(0)
        tlpFoto.Name = "tlpFoto"
        tlpFoto.RowCount = 6
        tlpFoto.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpFoto.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpFoto.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        tlpFoto.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpFoto.RowStyles.Add(New RowStyle(SizeType.Absolute, 25.0F))
        tlpFoto.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        '
        lblSeksiFoto.AutoSize = True
        lblSeksiFoto.Font = New Font("Segoe UI Semibold", 13.0F)
        lblSeksiFoto.ForeColor = Color.FromArgb(15, 23, 42)
        lblSeksiFoto.Margin = New Padding(0)
        lblSeksiFoto.Name = "lblSeksiFoto"
        lblSeksiFoto.Text = "Foto Kerusakan"
        '
        lblFotoSub.AutoSize = True
        lblFotoSub.Font = New Font("Segoe UI", 10.0F)
        lblFotoSub.ForeColor = Color.FromArgb(100, 116, 139)
        lblFotoSub.Margin = New Padding(0, 4, 0, 14)
        lblFotoSub.Name = "lblFotoSub"
        lblFotoSub.Text = "Opsional, tapi sangat membantu teknisi."
        '
        pnlAreaFoto.AllowDrop = True
        pnlAreaFoto.BackColor = Color.FromArgb(248, 250, 252)
        pnlAreaFoto.Controls.Add(picFoto)
        pnlAreaFoto.Controls.Add(lblPlaceholderFoto)
        pnlAreaFoto.Cursor = Cursors.Hand
        pnlAreaFoto.Dock = DockStyle.Fill
        pnlAreaFoto.Margin = New Padding(0)
        pnlAreaFoto.MinimumSize = New Size(0, 140)
        pnlAreaFoto.Name = "pnlAreaFoto"
        pnlAreaFoto.Padding = New Padding(4)
        '
        picFoto.BackColor = Color.FromArgb(248, 250, 252)
        picFoto.Cursor = Cursors.Hand
        picFoto.Dock = DockStyle.Fill
        picFoto.Name = "picFoto"
        picFoto.SizeMode = PictureBoxSizeMode.Zoom
        picFoto.TabStop = False
        picFoto.Visible = False
        '
        lblPlaceholderFoto.AllowDrop = True
        lblPlaceholderFoto.BackColor = Color.FromArgb(248, 250, 252)
        lblPlaceholderFoto.Cursor = Cursors.Hand
        lblPlaceholderFoto.Dock = DockStyle.Fill
        lblPlaceholderFoto.Font = New Font("Segoe UI", 10.0F)
        lblPlaceholderFoto.ForeColor = Color.FromArgb(100, 116, 139)
        lblPlaceholderFoto.Name = "lblPlaceholderFoto"
        lblPlaceholderFoto.Text = "Belum ada foto" & vbCrLf & vbCrLf & "Seret gambar ke sini" & vbCrLf & "atau tekan Ctrl+V"
        lblPlaceholderFoto.TextAlign = ContentAlignment.MiddleCenter
        '
        ' tlpAksiFoto  (Ambil Foto | Unggah File, lalu Hapus, lalu keterangan)
        '
        tlpAksiFoto.AutoSize = True
        tlpAksiFoto.AutoSizeMode = AutoSizeMode.GrowAndShrink
        tlpAksiFoto.ColumnCount = 2
        tlpAksiFoto.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
        tlpAksiFoto.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
        tlpAksiFoto.Controls.Add(btnAmbilFoto, 0, 0)
        tlpAksiFoto.Controls.Add(btnUnggahFoto, 1, 0)
        tlpAksiFoto.Controls.Add(btnHapusFoto, 0, 1)
        tlpAksiFoto.Controls.Add(lblFotoInfo, 0, 2)
        tlpAksiFoto.Dock = DockStyle.Fill
        tlpAksiFoto.Margin = New Padding(0, 12, 0, 0)
        tlpAksiFoto.Name = "tlpAksiFoto"
        tlpAksiFoto.RowCount = 3
        tlpAksiFoto.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpAksiFoto.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpAksiFoto.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpAksiFoto.SetColumnSpan(btnHapusFoto, 2)
        tlpAksiFoto.SetColumnSpan(lblFotoInfo, 2)
        '
        btnAmbilFoto.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        btnAmbilFoto.Margin = New Padding(0, 0, 5, 8)
        btnAmbilFoto.Name = "btnAmbilFoto"
        btnAmbilFoto.Size = New Size(200, 42)
        btnAmbilFoto.TabIndex = 9
        btnAmbilFoto.Tag = "utama:kamera"
        btnAmbilFoto.Text = "Ambil Foto"
        btnUnggahFoto.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        btnUnggahFoto.Margin = New Padding(5, 0, 0, 8)
        btnUnggahFoto.Name = "btnUnggahFoto"
        btnUnggahFoto.Size = New Size(200, 42)
        btnUnggahFoto.TabIndex = 10
        btnUnggahFoto.Tag = "sekunder:foto"
        btnUnggahFoto.Text = "Unggah File"
        btnHapusFoto.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        btnHapusFoto.Margin = New Padding(0, 0, 0, 8)
        btnHapusFoto.Name = "btnHapusFoto"
        btnHapusFoto.Size = New Size(400, 38)
        btnHapusFoto.TabIndex = 11
        btnHapusFoto.Tag = "bahayalembut"
        btnHapusFoto.Text = "Hapus Foto"
        btnHapusFoto.Visible = False
        '
        lblFotoInfo.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        lblFotoInfo.AutoSize = True
        lblFotoInfo.Font = New Font("Segoe UI", 9.5F)
        lblFotoInfo.ForeColor = Color.FromArgb(100, 116, 139)
        lblFotoInfo.Margin = New Padding(0)
        lblFotoInfo.Name = "lblFotoInfo"
        lblFotoInfo.Text = "Format JPG / PNG. Foto otomatis dikecilkan sebelum dikirim."
        '
        pnlGarisFoto.BackColor = Color.FromArgb(226, 232, 240)
        pnlGarisFoto.Dock = DockStyle.Fill
        pnlGarisFoto.Margin = New Padding(0, 12, 0, 12)
        pnlGarisFoto.Name = "pnlGarisFoto"
        '
        lblTipsFoto.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        lblTipsFoto.AutoSize = True
        lblTipsFoto.Font = New Font("Segoe UI", 9.5F)
        lblTipsFoto.ForeColor = Color.FromArgb(71, 85, 105)
        lblTipsFoto.Margin = New Padding(0)
        lblTipsFoto.Name = "lblTipsFoto"
        lblTipsFoto.Text = "Tips: foto dari dekat, pastikan cukup cahaya, dan tampilkan bagian yang rusak dengan jelas."
        '
        ofdFoto.Title = "Pilih Foto Kerusakan"
        errLaporan.BlinkStyle = ErrorBlinkStyle.NeverBlink
        errLaporan.ContainerControl = Me
        '
        ' FrmBuatLaporanPelapor
        '
        AutoScaleDimensions = New SizeF(96.0F, 96.0F)
        AutoScaleMode = AutoScaleMode.Dpi
        BackColor = Color.FromArgb(241, 245, 249)
        ClientSize = New Size(1100, 700)
        Controls.Add(pnlLatar)
        Font = New Font("Segoe UI", 10.5F)
        FormBorderStyle = FormBorderStyle.None
        KeyPreview = True
        Name = "FrmBuatLaporanPelapor"
        Text = "Buat Laporan"
        tlpAksiFoto.ResumeLayout(False)
        tlpAksiFoto.PerformLayout()
        CType(picFoto, ISupportInitialize).EndInit()
        pnlAreaFoto.ResumeLayout(False)
        tlpFoto.ResumeLayout(False)
        tlpFoto.PerformLayout()
        pnlKartuFoto.ResumeLayout(False)
        flpTombolLaporan.ResumeLayout(False)
        pnlJudulForm.ResumeLayout(False)
        pnlJudulForm.PerformLayout()
        tlpForm.ResumeLayout(False)
        tlpForm.PerformLayout()
        pnlKartuForm.ResumeLayout(False)
        tlpRoot.ResumeLayout(False)
        pnlLatar.ResumeLayout(False)
        CType(errLaporan, ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub
End Class
