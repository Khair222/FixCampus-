Option Strict On
Option Explicit On

Imports System.ComponentModel
Imports System.Drawing
Imports System.Windows.Forms

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmTugasTeknisi
    Inherits Form

    Private components As IContainer
    ' ---- Halaman 1: daftar tugas ----
    Friend WithEvents tlpTugas As TableLayoutPanel
    Friend WithEvents pnlKartuFilter As PanelKartu
    Friend WithEvents tlpKartuFilter As TableLayoutPanel
    Friend WithEvents lblFilter As Label
    Friend WithEvents cboFilterStatus As ComboBox
    Friend WithEvents txtCari As TextBox
    Friend WithEvents btnCari As Button
    Friend WithEvents btnRefresh As Button
    Friend WithEvents lblJumlahTugas As Label
    Friend WithEvents pnlKartuTabel As PanelKartu
    Friend WithEvents dgvTugas As DataGridView
    Friend WithEvents colId As DataGridViewTextBoxColumn
    Friend WithEvents colKode As DataGridViewTextBoxColumn
    Friend WithEvents colFasilitas As DataGridViewTextBoxColumn
    Friend WithEvents colTempat As DataGridViewTextBoxColumn
    Friend WithEvents colPrioritas As DataGridViewTextBoxColumn
    Friend WithEvents colTarget As DataGridViewTextBoxColumn
    Friend WithEvents colStatus As DataGridViewTextBoxColumn
    Friend WithEvents pnlJarakTabel As Panel
    Friend WithEvents pnlJudulTabel As Panel
    Friend WithEvents lblJudulTabel As Label
    Friend WithEvents lblJudulTabelSub As Label
    Friend WithEvents pnlAksiTabel As Panel
    Friend WithEvents btnKerjakan As Button
    ' ---- Halaman 2: selesaikan tugas ----
    Friend WithEvents pnlHalamanDetail As Panel
    Friend WithEvents tlpHalamanDetail As TableLayoutPanel
    Friend WithEvents pnlBarDetail As PanelKartu
    Friend WithEvents btnKembali As Button
    Friend WithEvents lblKodeTugas As Label
    Friend WithEvents lblStatusTugas As Label
    Friend WithEvents pnlKartuInfo As PanelKartu
    Friend WithEvents tlpInfo As TableLayoutPanel
    Friend WithEvents lblJudulInfo As Label
    Friend WithEvents lblLokasiTugas As Label
    Friend WithEvents lblTargetTugas As Label
    Friend WithEvents lblDeskripsi As Label
    Friend WithEvents txtDeskripsi As TextBox
    Friend WithEvents lblCatatanAdmin As Label
    Friend WithEvents txtCatatanAdmin As TextBox
    Friend WithEvents lblFotoPelaporJudul As Label
    Friend WithEvents pnlFotoPelapor As Panel
    Friend WithEvents picFotoPelapor As PictureBox
    Friend WithEvents lblFotoPelaporKosong As Label
    Friend WithEvents pnlKartuSelesai As PanelKartu
    Friend WithEvents tlpSelesai As TableLayoutPanel
    Friend WithEvents lblJudulSelesai As Label
    Friend WithEvents lblCatatanPerbaikan As Label
    Friend WithEvents txtCatatanPerbaikan As TextBox
    Friend WithEvents lblFotoJudul As Label
    Friend WithEvents pnlAreaFoto As Panel
    Friend WithEvents picFotoBukti As PictureBox
    Friend WithEvents lblPlaceholderFoto As Label
    Friend WithEvents flpFoto As FlowLayoutPanel
    Friend WithEvents btnAmbilFoto As Button
    Friend WithEvents btnPilihFoto As Button
    Friend WithEvents btnHapusFoto As Button
    Friend WithEvents lblFotoInfo As Label
    Friend WithEvents btnSelesaikan As Button
    Friend WithEvents errTugas As ErrorProvider
    Friend WithEvents ofdFoto As OpenFileDialog

    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then components.Dispose()
        MyBase.Dispose(disposing)
    End Sub

    Private Sub InitializeComponent()
        components = New Container()
        Dim gayaColTarget As New DataGridViewCellStyle()
        tlpTugas = New TableLayoutPanel()
        pnlKartuFilter = New PanelKartu()
        tlpKartuFilter = New TableLayoutPanel()
        lblFilter = New Label()
        cboFilterStatus = New ComboBox()
        txtCari = New TextBox()
        btnCari = New Button()
        btnRefresh = New Button()
        lblJumlahTugas = New Label()
        pnlKartuTabel = New PanelKartu()
        dgvTugas = New DataGridView()
        colId = New DataGridViewTextBoxColumn()
        colKode = New DataGridViewTextBoxColumn()
        colFasilitas = New DataGridViewTextBoxColumn()
        colTempat = New DataGridViewTextBoxColumn()
        colPrioritas = New DataGridViewTextBoxColumn()
        colTarget = New DataGridViewTextBoxColumn()
        colStatus = New DataGridViewTextBoxColumn()
        pnlJarakTabel = New Panel()
        pnlJudulTabel = New Panel()
        lblJudulTabel = New Label()
        lblJudulTabelSub = New Label()
        pnlAksiTabel = New Panel()
        btnKerjakan = New Button()
        pnlHalamanDetail = New Panel()
        tlpHalamanDetail = New TableLayoutPanel()
        pnlBarDetail = New PanelKartu()
        btnKembali = New Button()
        lblKodeTugas = New Label()
        lblStatusTugas = New Label()
        pnlKartuInfo = New PanelKartu()
        tlpInfo = New TableLayoutPanel()
        lblJudulInfo = New Label()
        lblLokasiTugas = New Label()
        lblTargetTugas = New Label()
        lblDeskripsi = New Label()
        txtDeskripsi = New TextBox()
        lblCatatanAdmin = New Label()
        txtCatatanAdmin = New TextBox()
        lblFotoPelaporJudul = New Label()
        pnlFotoPelapor = New Panel()
        picFotoPelapor = New PictureBox()
        lblFotoPelaporKosong = New Label()
        pnlKartuSelesai = New PanelKartu()
        tlpSelesai = New TableLayoutPanel()
        lblJudulSelesai = New Label()
        lblCatatanPerbaikan = New Label()
        txtCatatanPerbaikan = New TextBox()
        lblFotoJudul = New Label()
        pnlAreaFoto = New Panel()
        picFotoBukti = New PictureBox()
        lblPlaceholderFoto = New Label()
        flpFoto = New FlowLayoutPanel()
        btnAmbilFoto = New Button()
        btnPilihFoto = New Button()
        btnHapusFoto = New Button()
        lblFotoInfo = New Label()
        btnSelesaikan = New Button()
        errTugas = New ErrorProvider(components)
        ofdFoto = New OpenFileDialog()
        tlpTugas.SuspendLayout()
        pnlKartuFilter.SuspendLayout()
        tlpKartuFilter.SuspendLayout()
        pnlKartuTabel.SuspendLayout()
        CType(dgvTugas, ISupportInitialize).BeginInit()
        pnlJudulTabel.SuspendLayout()
        pnlAksiTabel.SuspendLayout()
        pnlHalamanDetail.SuspendLayout()
        tlpHalamanDetail.SuspendLayout()
        pnlBarDetail.SuspendLayout()
        pnlKartuInfo.SuspendLayout()
        tlpInfo.SuspendLayout()
        pnlFotoPelapor.SuspendLayout()
        CType(picFotoPelapor, ISupportInitialize).BeginInit()
        pnlKartuSelesai.SuspendLayout()
        tlpSelesai.SuspendLayout()
        pnlAreaFoto.SuspendLayout()
        CType(picFotoBukti, ISupportInitialize).BeginInit()
        flpFoto.SuspendLayout()
        CType(errTugas, ISupportInitialize).BeginInit()
        SuspendLayout()
        '
        ' ==================== HALAMAN 1: DAFTAR TUGAS ====================
        '
        ' tlpTugas
        '
        tlpTugas.ColumnCount = 1
        tlpTugas.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        tlpTugas.Controls.Add(pnlKartuFilter, 0, 0)
        tlpTugas.Controls.Add(pnlKartuTabel, 0, 1)
        tlpTugas.Dock = DockStyle.Fill
        tlpTugas.Margin = New Padding(0)
        tlpTugas.Name = "tlpTugas"
        tlpTugas.RowCount = 2
        tlpTugas.RowStyles.Add(New RowStyle(SizeType.Absolute, 84.0F))
        tlpTugas.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        tlpTugas.Size = New Size(1100, 660)
        tlpTugas.TabIndex = 0
        '
        ' pnlKartuFilter
        '
        pnlKartuFilter.Controls.Add(tlpKartuFilter)
        pnlKartuFilter.Dock = DockStyle.Fill
        pnlKartuFilter.Margin = New Padding(0, 0, 0, 16)
        pnlKartuFilter.Name = "pnlKartuFilter"
        pnlKartuFilter.Padding = New Padding(22, 12, 22, 12)
        pnlKartuFilter.TabIndex = 0
        '
        ' tlpKartuFilter
        '
        tlpKartuFilter.ColumnCount = 6
        tlpKartuFilter.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        tlpKartuFilter.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 200.0F))
        tlpKartuFilter.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        tlpKartuFilter.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        tlpKartuFilter.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        tlpKartuFilter.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        tlpKartuFilter.Controls.Add(lblFilter, 0, 0)
        tlpKartuFilter.Controls.Add(cboFilterStatus, 1, 0)
        tlpKartuFilter.Controls.Add(txtCari, 2, 0)
        tlpKartuFilter.Controls.Add(btnCari, 3, 0)
        tlpKartuFilter.Controls.Add(btnRefresh, 4, 0)
        tlpKartuFilter.Controls.Add(lblJumlahTugas, 5, 0)
        tlpKartuFilter.Dock = DockStyle.Fill
        tlpKartuFilter.Margin = New Padding(0)
        tlpKartuFilter.Name = "tlpKartuFilter"
        tlpKartuFilter.RowCount = 1
        tlpKartuFilter.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        tlpKartuFilter.TabIndex = 0
        '
        ' lblFilter
        '
        lblFilter.Anchor = AnchorStyles.Left
        lblFilter.AutoSize = True
        lblFilter.Font = New Font("Segoe UI Semibold", 10.5F)
        lblFilter.ForeColor = Color.FromArgb(51, 65, 85)
        lblFilter.Margin = New Padding(0, 0, 12, 0)
        lblFilter.Name = "lblFilter"
        lblFilter.Text = "Tampilkan"
        '
        ' cboFilterStatus
        '
        cboFilterStatus.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        cboFilterStatus.DropDownStyle = ComboBoxStyle.DropDownList
        cboFilterStatus.Font = New Font("Segoe UI", 11.0F)
        cboFilterStatus.Items.AddRange(New Object() {"Perlu Dikerjakan", "Selesai", "Semua"})
        cboFilterStatus.Margin = New Padding(0, 0, 12, 0)
        cboFilterStatus.Name = "cboFilterStatus"
        cboFilterStatus.TabIndex = 0
        '
        ' txtCari
        '
        txtCari.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        txtCari.Font = New Font("Segoe UI", 11.0F)
        txtCari.Margin = New Padding(0, 0, 12, 0)
        txtCari.Name = "txtCari"
        txtCari.PlaceholderText = "Cari kode, fasilitas, ruangan, atau lokasi..."
        txtCari.TabIndex = 1
        '
        ' btnCari
        '
        btnCari.Anchor = AnchorStyles.Left
        btnCari.Margin = New Padding(0, 0, 10, 0)
        btnCari.Name = "btnCari"
        btnCari.Size = New Size(100, 40)
        btnCari.TabIndex = 2
        btnCari.Tag = "utama"
        btnCari.Text = "Cari"
        '
        ' btnRefresh
        '
        btnRefresh.Anchor = AnchorStyles.Left
        btnRefresh.Margin = New Padding(0)
        btnRefresh.Name = "btnRefresh"
        btnRefresh.Size = New Size(124, 40)
        btnRefresh.TabIndex = 3
        btnRefresh.Tag = "sekunder"
        btnRefresh.Text = "Muat Ulang"
        '
        ' lblJumlahTugas
        '
        lblJumlahTugas.Anchor = AnchorStyles.Right
        lblJumlahTugas.AutoSize = True
        lblJumlahTugas.Font = New Font("Segoe UI Semibold", 10.5F)
        lblJumlahTugas.ForeColor = Color.FromArgb(100, 116, 139)
        lblJumlahTugas.Margin = New Padding(18, 0, 0, 0)
        lblJumlahTugas.Name = "lblJumlahTugas"
        lblJumlahTugas.Text = "0 tugas"
        '
        ' pnlKartuTabel
        '
        pnlKartuTabel.Controls.Add(dgvTugas)
        pnlKartuTabel.Controls.Add(pnlJarakTabel)
        pnlKartuTabel.Controls.Add(pnlJudulTabel)
        pnlKartuTabel.Controls.Add(pnlAksiTabel)
        pnlKartuTabel.Dock = DockStyle.Fill
        pnlKartuTabel.Margin = New Padding(0)
        pnlKartuTabel.Name = "pnlKartuTabel"
        pnlKartuTabel.Padding = New Padding(24, 18, 24, 16)
        pnlKartuTabel.TabIndex = 1
        '
        ' dgvTugas
        '
        dgvTugas.AllowUserToAddRows = False
        dgvTugas.AllowUserToDeleteRows = False
        dgvTugas.AutoGenerateColumns = False
        dgvTugas.BackgroundColor = Color.White
        dgvTugas.BorderStyle = BorderStyle.None
        dgvTugas.Columns.AddRange(New DataGridViewColumn() {colId, colKode, colFasilitas, colTempat, colPrioritas, colTarget, colStatus})
        dgvTugas.Cursor = Cursors.Hand
        dgvTugas.Dock = DockStyle.Fill
        dgvTugas.MultiSelect = False
        dgvTugas.Name = "dgvTugas"
        dgvTugas.ReadOnly = True
        dgvTugas.RowHeadersVisible = False
        dgvTugas.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvTugas.TabIndex = 0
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
        ' colFasilitas
        '
        colFasilitas.DataPropertyName = "fasilitas"
        colFasilitas.HeaderText = "Fasilitas"
        colFasilitas.Name = "colFasilitas"
        colFasilitas.ReadOnly = True
        '
        ' colTempat
        '
        colTempat.DataPropertyName = "tempat"
        colTempat.HeaderText = "Lokasi"
        colTempat.Name = "colTempat"
        colTempat.ReadOnly = True
        '
        ' colPrioritas
        '
        colPrioritas.DataPropertyName = "prioritas"
        colPrioritas.HeaderText = "Prioritas"
        colPrioritas.Name = "colPrioritas"
        colPrioritas.ReadOnly = True
        '
        ' colTarget
        '
        gayaColTarget.Format = "dd MMM yyyy"
        gayaColTarget.NullValue = "-"
        colTarget.DefaultCellStyle = gayaColTarget
        colTarget.DataPropertyName = "tanggal_target"
        colTarget.HeaderText = "Target"
        colTarget.Name = "colTarget"
        colTarget.ReadOnly = True
        '
        ' colStatus
        '
        colStatus.DataPropertyName = "status"
        colStatus.HeaderText = "Status"
        colStatus.Name = "colStatus"
        colStatus.ReadOnly = True
        '
        ' pnlJarakTabel
        '
        pnlJarakTabel.Dock = DockStyle.Top
        pnlJarakTabel.Name = "pnlJarakTabel"
        pnlJarakTabel.Size = New Size(400, 12)
        '
        ' pnlJudulTabel
        '
        pnlJudulTabel.Controls.Add(lblJudulTabel)
        pnlJudulTabel.Controls.Add(lblJudulTabelSub)
        pnlJudulTabel.Dock = DockStyle.Top
        pnlJudulTabel.Name = "pnlJudulTabel"
        pnlJudulTabel.Size = New Size(400, 56)
        '
        ' lblJudulTabel
        '
        lblJudulTabel.AutoSize = True
        lblJudulTabel.Font = New Font("Segoe UI Semibold", 14.0F)
        lblJudulTabel.ForeColor = Color.FromArgb(15, 23, 42)
        lblJudulTabel.Location = New Point(0, 0)
        lblJudulTabel.Name = "lblJudulTabel"
        lblJudulTabel.Text = "Daftar Tugas"
        '
        ' lblJudulTabelSub
        '
        lblJudulTabelSub.AutoSize = True
        lblJudulTabelSub.Font = New Font("Segoe UI", 10.0F)
        lblJudulTabelSub.ForeColor = Color.FromArgb(100, 116, 139)
        lblJudulTabelSub.Location = New Point(1, 31)
        lblJudulTabelSub.Name = "lblJudulTabelSub"
        lblJudulTabelSub.Text = "Klik dua kali pada tugas (atau pilih lalu klik Kerjakan Tugas) untuk membuka jendela penyelesaian."
        '
        ' pnlAksiTabel
        '
        pnlAksiTabel.Controls.Add(btnKerjakan)
        pnlAksiTabel.Dock = DockStyle.Bottom
        pnlAksiTabel.Name = "pnlAksiTabel"
        pnlAksiTabel.Padding = New Padding(0, 14, 0, 0)
        pnlAksiTabel.Size = New Size(400, 60)
        '
        ' btnKerjakan
        '
        btnKerjakan.Dock = DockStyle.Right
        btnKerjakan.Name = "btnKerjakan"
        btnKerjakan.Size = New Size(200, 46)
        btnKerjakan.TabIndex = 1
        btnKerjakan.Tag = "utama"
        btnKerjakan.Text = "Kerjakan Tugas  >"
        '
        ' ==================== HALAMAN 2: SELESAIKAN TUGAS ====================
        '
        ' pnlHalamanDetail
        '
        pnlHalamanDetail.AutoScroll = True
        pnlHalamanDetail.Controls.Add(tlpHalamanDetail)
        pnlHalamanDetail.Dock = DockStyle.Fill
        pnlHalamanDetail.Name = "pnlHalamanDetail"
        pnlHalamanDetail.TabIndex = 1
        pnlHalamanDetail.Visible = False
        '
        ' tlpHalamanDetail
        '
        tlpHalamanDetail.ColumnCount = 2
        tlpHalamanDetail.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 46.0F))
        tlpHalamanDetail.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 54.0F))
        tlpHalamanDetail.Controls.Add(pnlBarDetail, 0, 0)
        tlpHalamanDetail.Controls.Add(pnlKartuInfo, 0, 1)
        tlpHalamanDetail.Controls.Add(pnlKartuSelesai, 1, 1)
        tlpHalamanDetail.Dock = DockStyle.Fill
        tlpHalamanDetail.Margin = New Padding(0)
        tlpHalamanDetail.Name = "tlpHalamanDetail"
        tlpHalamanDetail.RowCount = 2
        tlpHalamanDetail.RowStyles.Add(New RowStyle(SizeType.Absolute, 74.0F))
        tlpHalamanDetail.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        tlpHalamanDetail.SetColumnSpan(pnlBarDetail, 2)
        tlpHalamanDetail.TabIndex = 0
        '
        ' pnlBarDetail
        '
        pnlBarDetail.Controls.Add(btnKembali)
        pnlBarDetail.Controls.Add(lblStatusTugas)
        pnlBarDetail.Controls.Add(lblKodeTugas)
        pnlBarDetail.Dock = DockStyle.Fill
        pnlBarDetail.Margin = New Padding(0, 0, 0, 16)
        pnlBarDetail.Name = "pnlBarDetail"
        pnlBarDetail.Padding = New Padding(16, 0, 20, 0)
        pnlBarDetail.TabIndex = 0
        '
        ' btnKembali
        '
        btnKembali.Location = New Point(16, 12)
        btnKembali.Name = "btnKembali"
        btnKembali.Size = New Size(96, 34)
        btnKembali.TabIndex = 0
        btnKembali.Tag = "sekunder"
        btnKembali.Text = "Tutup"
        '
        ' lblKodeTugas
        '
        lblKodeTugas.Dock = DockStyle.Fill
        lblKodeTugas.Font = New Font("Segoe UI Semibold", 15.0F)
        lblKodeTugas.ForeColor = Color.FromArgb(15, 23, 42)
        lblKodeTugas.Name = "lblKodeTugas"
        lblKodeTugas.Padding = New Padding(112, 0, 0, 0)
        lblKodeTugas.Text = "LPR-0000"
        lblKodeTugas.TextAlign = ContentAlignment.MiddleLeft
        '
        ' lblStatusTugas
        '
        lblStatusTugas.Font = New Font("Segoe UI Semibold", 9.5F)
        lblStatusTugas.Location = New Point(950, 16)
        lblStatusTugas.Name = "lblStatusTugas"
        lblStatusTugas.Size = New Size(112, 28)
        lblStatusTugas.Text = "Ditugaskan"
        lblStatusTugas.TextAlign = ContentAlignment.MiddleCenter
        '
        ' pnlKartuInfo
        '
        pnlKartuInfo.Controls.Add(tlpInfo)
        pnlKartuInfo.Dock = DockStyle.Fill
        pnlKartuInfo.Margin = New Padding(0, 0, 8, 0)
        pnlKartuInfo.Name = "pnlKartuInfo"
        pnlKartuInfo.Padding = New Padding(26, 22, 26, 22)
        pnlKartuInfo.TabIndex = 1
        '
        ' tlpInfo
        '
        tlpInfo.ColumnCount = 1
        tlpInfo.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        tlpInfo.Controls.Add(lblJudulInfo, 0, 0)
        tlpInfo.Controls.Add(lblLokasiTugas, 0, 1)
        tlpInfo.Controls.Add(lblTargetTugas, 0, 2)
        tlpInfo.Controls.Add(lblDeskripsi, 0, 3)
        tlpInfo.Controls.Add(txtDeskripsi, 0, 4)
        tlpInfo.Controls.Add(lblCatatanAdmin, 0, 5)
        tlpInfo.Controls.Add(txtCatatanAdmin, 0, 6)
        tlpInfo.Controls.Add(lblFotoPelaporJudul, 0, 7)
        tlpInfo.Controls.Add(pnlFotoPelapor, 0, 8)
        tlpInfo.Dock = DockStyle.Fill
        tlpInfo.Margin = New Padding(0)
        tlpInfo.Name = "tlpInfo"
        tlpInfo.RowCount = 9
        tlpInfo.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpInfo.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpInfo.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpInfo.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpInfo.RowStyles.Add(New RowStyle(SizeType.Absolute, 96.0F))
        tlpInfo.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpInfo.RowStyles.Add(New RowStyle(SizeType.Absolute, 70.0F))
        tlpInfo.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpInfo.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        tlpInfo.TabIndex = 0
        '
        ' lblJudulInfo
        '
        lblJudulInfo.AutoSize = True
        lblJudulInfo.Font = New Font("Segoe UI Semibold", 13.0F)
        lblJudulInfo.ForeColor = Color.FromArgb(15, 23, 42)
        lblJudulInfo.Margin = New Padding(0, 0, 0, 8)
        lblJudulInfo.Name = "lblJudulInfo"
        lblJudulInfo.Text = "Informasi Kerusakan"
        '
        ' lblLokasiTugas
        '
        lblLokasiTugas.AutoSize = True
        lblLokasiTugas.Font = New Font("Segoe UI", 11.0F)
        lblLokasiTugas.ForeColor = Color.FromArgb(30, 41, 59)
        lblLokasiTugas.Margin = New Padding(0, 0, 0, 4)
        lblLokasiTugas.Name = "lblLokasiTugas"
        lblLokasiTugas.Text = "-"
        '
        ' lblTargetTugas
        '
        lblTargetTugas.AutoSize = True
        lblTargetTugas.Font = New Font("Segoe UI Semibold", 10.5F)
        lblTargetTugas.ForeColor = Color.FromArgb(100, 116, 139)
        lblTargetTugas.Margin = New Padding(0, 0, 0, 16)
        lblTargetTugas.Name = "lblTargetTugas"
        lblTargetTugas.Text = "-"
        '
        ' lblDeskripsi
        '
        lblDeskripsi.AutoSize = True
        lblDeskripsi.Font = New Font("Segoe UI Semibold", 10.5F)
        lblDeskripsi.ForeColor = Color.FromArgb(51, 65, 85)
        lblDeskripsi.Margin = New Padding(0, 0, 0, 6)
        lblDeskripsi.Name = "lblDeskripsi"
        lblDeskripsi.Text = "Deskripsi kerusakan"
        '
        ' txtDeskripsi
        '
        txtDeskripsi.BackColor = Color.FromArgb(248, 250, 252)
        txtDeskripsi.BorderStyle = BorderStyle.FixedSingle
        txtDeskripsi.Dock = DockStyle.Fill
        txtDeskripsi.Font = New Font("Segoe UI", 11.0F)
        txtDeskripsi.Margin = New Padding(0, 0, 0, 14)
        txtDeskripsi.Multiline = True
        txtDeskripsi.Name = "txtDeskripsi"
        txtDeskripsi.ReadOnly = True
        txtDeskripsi.ScrollBars = ScrollBars.Vertical
        txtDeskripsi.TabStop = False
        '
        ' lblCatatanAdmin
        '
        lblCatatanAdmin.AutoSize = True
        lblCatatanAdmin.Font = New Font("Segoe UI Semibold", 10.5F)
        lblCatatanAdmin.ForeColor = Color.FromArgb(51, 65, 85)
        lblCatatanAdmin.Margin = New Padding(0, 0, 0, 6)
        lblCatatanAdmin.Name = "lblCatatanAdmin"
        lblCatatanAdmin.Text = "Catatan dari admin"
        '
        ' txtCatatanAdmin
        '
        txtCatatanAdmin.BackColor = Color.FromArgb(248, 250, 252)
        txtCatatanAdmin.BorderStyle = BorderStyle.FixedSingle
        txtCatatanAdmin.Dock = DockStyle.Fill
        txtCatatanAdmin.Font = New Font("Segoe UI", 11.0F)
        txtCatatanAdmin.Margin = New Padding(0, 0, 0, 14)
        txtCatatanAdmin.Multiline = True
        txtCatatanAdmin.Name = "txtCatatanAdmin"
        txtCatatanAdmin.ReadOnly = True
        txtCatatanAdmin.ScrollBars = ScrollBars.Vertical
        txtCatatanAdmin.TabStop = False
        '
        ' lblFotoPelaporJudul
        '
        lblFotoPelaporJudul.AutoSize = True
        lblFotoPelaporJudul.Font = New Font("Segoe UI Semibold", 10.5F)
        lblFotoPelaporJudul.ForeColor = Color.FromArgb(51, 65, 85)
        lblFotoPelaporJudul.Margin = New Padding(0, 0, 0, 6)
        lblFotoPelaporJudul.Name = "lblFotoPelaporJudul"
        lblFotoPelaporJudul.Text = "Foto kerusakan dari pelapor"
        '
        ' pnlFotoPelapor
        '
        pnlFotoPelapor.BackColor = Color.FromArgb(248, 250, 252)
        pnlFotoPelapor.Controls.Add(picFotoPelapor)
        pnlFotoPelapor.Controls.Add(lblFotoPelaporKosong)
        pnlFotoPelapor.Dock = DockStyle.Fill
        pnlFotoPelapor.Margin = New Padding(0)
        pnlFotoPelapor.MinimumSize = New Size(0, 120)
        pnlFotoPelapor.Name = "pnlFotoPelapor"
        pnlFotoPelapor.Padding = New Padding(3)
        '
        ' picFotoPelapor
        '
        picFotoPelapor.BackColor = Color.FromArgb(248, 250, 252)
        picFotoPelapor.Cursor = Cursors.Hand
        picFotoPelapor.Dock = DockStyle.Fill
        picFotoPelapor.Name = "picFotoPelapor"
        picFotoPelapor.SizeMode = PictureBoxSizeMode.Zoom
        picFotoPelapor.TabStop = False
        picFotoPelapor.Visible = False
        '
        ' lblFotoPelaporKosong
        '
        lblFotoPelaporKosong.BackColor = Color.FromArgb(248, 250, 252)
        lblFotoPelaporKosong.Dock = DockStyle.Fill
        lblFotoPelaporKosong.Font = New Font("Segoe UI", 10.0F)
        lblFotoPelaporKosong.ForeColor = Color.FromArgb(100, 116, 139)
        lblFotoPelaporKosong.Name = "lblFotoPelaporKosong"
        lblFotoPelaporKosong.Text = "Pelapor tidak melampirkan foto."
        lblFotoPelaporKosong.TextAlign = ContentAlignment.MiddleCenter
        '
        ' pnlKartuSelesai
        '
        pnlKartuSelesai.Controls.Add(tlpSelesai)
        pnlKartuSelesai.Dock = DockStyle.Fill
        pnlKartuSelesai.Margin = New Padding(8, 0, 0, 0)
        pnlKartuSelesai.Name = "pnlKartuSelesai"
        pnlKartuSelesai.Padding = New Padding(26, 22, 26, 22)
        pnlKartuSelesai.TabIndex = 2
        '
        ' tlpSelesai
        '
        tlpSelesai.ColumnCount = 1
        tlpSelesai.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        tlpSelesai.Controls.Add(lblJudulSelesai, 0, 0)
        tlpSelesai.Controls.Add(lblCatatanPerbaikan, 0, 1)
        tlpSelesai.Controls.Add(txtCatatanPerbaikan, 0, 2)
        tlpSelesai.Controls.Add(lblFotoJudul, 0, 3)
        tlpSelesai.Controls.Add(pnlAreaFoto, 0, 4)
        tlpSelesai.Controls.Add(flpFoto, 0, 5)
        tlpSelesai.Controls.Add(btnSelesaikan, 0, 6)
        tlpSelesai.Dock = DockStyle.Fill
        tlpSelesai.Margin = New Padding(0)
        tlpSelesai.Name = "tlpSelesai"
        tlpSelesai.RowCount = 7
        tlpSelesai.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpSelesai.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpSelesai.RowStyles.Add(New RowStyle(SizeType.Absolute, 110.0F))
        tlpSelesai.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpSelesai.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        tlpSelesai.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpSelesai.RowStyles.Add(New RowStyle(SizeType.Absolute, 66.0F))
        tlpSelesai.TabIndex = 0
        '
        ' lblJudulSelesai
        '
        lblJudulSelesai.AutoSize = True
        lblJudulSelesai.Font = New Font("Segoe UI Semibold", 13.0F)
        lblJudulSelesai.ForeColor = Color.FromArgb(15, 23, 42)
        lblJudulSelesai.Margin = New Padding(0, 0, 0, 14)
        lblJudulSelesai.Name = "lblJudulSelesai"
        lblJudulSelesai.Text = "Laporan Perbaikan"
        '
        ' lblCatatanPerbaikan
        '
        lblCatatanPerbaikan.AutoSize = True
        lblCatatanPerbaikan.Font = New Font("Segoe UI Semibold", 10.5F)
        lblCatatanPerbaikan.ForeColor = Color.FromArgb(51, 65, 85)
        lblCatatanPerbaikan.Margin = New Padding(0, 0, 0, 6)
        lblCatatanPerbaikan.Name = "lblCatatanPerbaikan"
        lblCatatanPerbaikan.Text = "Catatan perbaikan *"
        '
        ' txtCatatanPerbaikan
        '
        txtCatatanPerbaikan.Dock = DockStyle.Fill
        txtCatatanPerbaikan.Font = New Font("Segoe UI", 11.0F)
        txtCatatanPerbaikan.Margin = New Padding(1, 1, 1, 14)
        txtCatatanPerbaikan.MaxLength = 1000
        txtCatatanPerbaikan.Multiline = True
        txtCatatanPerbaikan.Name = "txtCatatanPerbaikan"
        txtCatatanPerbaikan.PlaceholderText = "Jelaskan perbaikan yang dilakukan, misalnya: plafon diganti, celah ditambal (minimal 10 karakter)"
        txtCatatanPerbaikan.ScrollBars = ScrollBars.Vertical
        txtCatatanPerbaikan.TabIndex = 1
        '
        ' lblFotoJudul
        '
        lblFotoJudul.AutoSize = True
        lblFotoJudul.Font = New Font("Segoe UI Semibold", 10.5F)
        lblFotoJudul.ForeColor = Color.FromArgb(51, 65, 85)
        lblFotoJudul.Margin = New Padding(0, 0, 0, 6)
        lblFotoJudul.Name = "lblFotoJudul"
        lblFotoJudul.Text = "Foto bukti perbaikan *"
        '
        ' pnlAreaFoto
        '
        pnlAreaFoto.BackColor = Color.FromArgb(248, 250, 252)
        pnlAreaFoto.Controls.Add(picFotoBukti)
        pnlAreaFoto.Controls.Add(lblPlaceholderFoto)
        pnlAreaFoto.Dock = DockStyle.Fill
        pnlAreaFoto.Margin = New Padding(0)
        pnlAreaFoto.MinimumSize = New Size(0, 150)
        pnlAreaFoto.Name = "pnlAreaFoto"
        pnlAreaFoto.Padding = New Padding(3)
        '
        ' picFotoBukti
        '
        picFotoBukti.BackColor = Color.FromArgb(248, 250, 252)
        picFotoBukti.Cursor = Cursors.Hand
        picFotoBukti.Dock = DockStyle.Fill
        picFotoBukti.Name = "picFotoBukti"
        picFotoBukti.SizeMode = PictureBoxSizeMode.Zoom
        picFotoBukti.TabStop = False
        picFotoBukti.Visible = False
        '
        ' lblPlaceholderFoto
        '
        lblPlaceholderFoto.BackColor = Color.FromArgb(248, 250, 252)
        lblPlaceholderFoto.Cursor = Cursors.Hand
        lblPlaceholderFoto.Dock = DockStyle.Fill
        lblPlaceholderFoto.Font = New Font("Segoe UI", 10.5F)
        lblPlaceholderFoto.ForeColor = Color.FromArgb(100, 116, 139)
        lblPlaceholderFoto.Name = "lblPlaceholderFoto"
        lblPlaceholderFoto.Text = "Belum ada foto bukti" & vbCrLf & "Klik Ambil Foto untuk memotret hasil perbaikan."
        lblPlaceholderFoto.TextAlign = ContentAlignment.MiddleCenter
        '
        ' flpFoto
        '
        flpFoto.AutoSize = True
        flpFoto.AutoSizeMode = AutoSizeMode.GrowAndShrink
        flpFoto.Controls.Add(btnAmbilFoto)
        flpFoto.Controls.Add(btnPilihFoto)
        flpFoto.Controls.Add(btnHapusFoto)
        flpFoto.Controls.Add(lblFotoInfo)
        flpFoto.Dock = DockStyle.Fill
        flpFoto.Margin = New Padding(0, 12, 0, 0)
        flpFoto.Name = "flpFoto"
        flpFoto.WrapContents = True
        '
        ' btnAmbilFoto
        '
        btnAmbilFoto.Margin = New Padding(0, 0, 10, 6)
        btnAmbilFoto.Name = "btnAmbilFoto"
        btnAmbilFoto.Size = New Size(150, 44)
        btnAmbilFoto.TabIndex = 2
        btnAmbilFoto.Tag = "utama:kamera"
        btnAmbilFoto.Text = "Ambil Foto"
        '
        ' btnPilihFoto
        '
        btnPilihFoto.Margin = New Padding(0, 0, 10, 6)
        btnPilihFoto.Name = "btnPilihFoto"
        btnPilihFoto.Size = New Size(150, 44)
        btnPilihFoto.TabIndex = 3
        btnPilihFoto.Tag = "sekunder:foto"
        btnPilihFoto.Text = "Unggah File"
        '
        ' btnHapusFoto
        '
        btnHapusFoto.Margin = New Padding(0, 0, 14, 6)
        btnHapusFoto.Name = "btnHapusFoto"
        btnHapusFoto.Size = New Size(100, 44)
        btnHapusFoto.TabIndex = 4
        btnHapusFoto.Tag = "bahayalembut"
        btnHapusFoto.Text = "Hapus"
        '
        ' lblFotoInfo
        '
        lblFotoInfo.AutoSize = True
        lblFotoInfo.Font = New Font("Segoe UI", 10.0F)
        lblFotoInfo.ForeColor = Color.FromArgb(100, 116, 139)
        lblFotoInfo.Margin = New Padding(0, 12, 0, 6)
        lblFotoInfo.Name = "lblFotoInfo"
        lblFotoInfo.Text = "Foto wajib dilampirkan."
        '
        ' btnSelesaikan
        '
        btnSelesaikan.Dock = DockStyle.Fill
        btnSelesaikan.Margin = New Padding(0, 12, 0, 0)
        btnSelesaikan.Name = "btnSelesaikan"
        btnSelesaikan.TabIndex = 5
        btnSelesaikan.Tag = "sukses"
        btnSelesaikan.Text = "Tandai Selesai"
        '
        ' errTugas
        '
        errTugas.BlinkStyle = ErrorBlinkStyle.NeverBlink
        errTugas.ContainerControl = Me
        '
        ' ofdFoto
        '
        ofdFoto.Title = "Pilih foto bukti perbaikan"
        '
        ' FrmTugasTeknisi
        '
        AutoScaleDimensions = New SizeF(96.0F, 96.0F)
        AutoScaleMode = AutoScaleMode.Dpi
        BackColor = Color.FromArgb(241, 245, 249)
        ClientSize = New Size(1100, 660)
        Controls.Add(pnlHalamanDetail)
        Controls.Add(tlpTugas)
        Font = New Font("Segoe UI", 10.5F)
        FormBorderStyle = FormBorderStyle.None
        Name = "FrmTugasTeknisi"
        Text = "Tugas Perbaikan"
        flpFoto.ResumeLayout(False)
        flpFoto.PerformLayout()
        CType(picFotoBukti, ISupportInitialize).EndInit()
        pnlAreaFoto.ResumeLayout(False)
        tlpSelesai.ResumeLayout(False)
        tlpSelesai.PerformLayout()
        pnlKartuSelesai.ResumeLayout(False)
        CType(picFotoPelapor, ISupportInitialize).EndInit()
        pnlFotoPelapor.ResumeLayout(False)
        tlpInfo.ResumeLayout(False)
        tlpInfo.PerformLayout()
        pnlKartuInfo.ResumeLayout(False)
        pnlBarDetail.ResumeLayout(False)
        tlpHalamanDetail.ResumeLayout(False)
        pnlHalamanDetail.ResumeLayout(False)
        pnlAksiTabel.ResumeLayout(False)
        pnlJudulTabel.ResumeLayout(False)
        pnlJudulTabel.PerformLayout()
        CType(dgvTugas, ISupportInitialize).EndInit()
        pnlKartuTabel.ResumeLayout(False)
        tlpKartuFilter.ResumeLayout(False)
        tlpKartuFilter.PerformLayout()
        pnlKartuFilter.ResumeLayout(False)
        tlpTugas.ResumeLayout(False)
        CType(errTugas, ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub
End Class
