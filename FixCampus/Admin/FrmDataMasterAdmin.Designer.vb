Option Strict On
Option Explicit On

Imports System.ComponentModel
Imports System.Drawing
Imports System.Windows.Forms

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmDataMasterAdmin
    Inherits Form

    Private components As IContainer
    Friend WithEvents tlpDataMaster As TableLayoutPanel
    Friend WithEvents pnlKartuTab As PanelKartu
    Friend WithEvents tlpKartuTab As TableLayoutPanel
    Friend WithEvents btnTabLokasi As Button
    Friend WithEvents btnTabUnit As Button
    Friend WithEvents btnTabFasilitas As Button
    Friend WithEvents txtCari As TextBox
    Friend WithEvents btnCari As Button
    Friend WithEvents pnlKartuData As PanelKartu
    Friend WithEvents dgvData As DataGridView
    Friend WithEvents pnlJarakData As Panel
    Friend WithEvents pnlJudulData As Panel
    Friend WithEvents lblJudulData As Label
    Friend WithEvents lblJumlahData As Label
    Friend WithEvents lblPetunjukData As Label
    Friend WithEvents pnlKartuFormData As PanelKartu
    Friend WithEvents tlpFormData As TableLayoutPanel
    Friend WithEvents pnlJudulFormData As Panel
    Friend WithEvents lblJudulFormData As Label
    Friend WithEvents lblJudulFormDataSub As Label
    Friend WithEvents lblLokasiInduk As Label
    Friend WithEvents cboLokasiInduk As ComboBox
    Friend WithEvents lblKode As Label
    Friend WithEvents txtKode As TextBox
    Friend WithEvents lblNama As Label
    Friend WithEvents txtNama As TextBox
    Friend WithEvents lblKeterangan As Label
    Friend WithEvents txtKeterangan As TextBox
    Friend WithEvents chkAktif As CheckBox
    Friend WithEvents tlpTombolData As TableLayoutPanel
    Friend WithEvents btnTambah As Button
    Friend WithEvents btnUbah As Button
    Friend WithEvents btnHapus As Button
    Friend WithEvents btnBersihkan As Button
    Friend WithEvents errData As ErrorProvider

    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then components.Dispose()
        MyBase.Dispose(disposing)
    End Sub

    Private Sub InitializeComponent()
        components = New Container()
        tlpDataMaster = New TableLayoutPanel()
        pnlKartuTab = New PanelKartu()
        tlpKartuTab = New TableLayoutPanel()
        btnTabLokasi = New Button()
        btnTabUnit = New Button()
        btnTabFasilitas = New Button()
        txtCari = New TextBox()
        btnCari = New Button()
        pnlKartuData = New PanelKartu()
        dgvData = New DataGridView()
        pnlJarakData = New Panel()
        pnlJudulData = New Panel()
        lblJudulData = New Label()
        lblJumlahData = New Label()
        lblPetunjukData = New Label()
        pnlKartuFormData = New PanelKartu()
        tlpFormData = New TableLayoutPanel()
        pnlJudulFormData = New Panel()
        lblJudulFormData = New Label()
        lblJudulFormDataSub = New Label()
        lblLokasiInduk = New Label()
        cboLokasiInduk = New ComboBox()
        lblKode = New Label()
        txtKode = New TextBox()
        lblNama = New Label()
        txtNama = New TextBox()
        lblKeterangan = New Label()
        txtKeterangan = New TextBox()
        chkAktif = New CheckBox()
        tlpTombolData = New TableLayoutPanel()
        btnTambah = New Button()
        btnUbah = New Button()
        btnHapus = New Button()
        btnBersihkan = New Button()
        errData = New ErrorProvider(components)
        tlpDataMaster.SuspendLayout()
        pnlKartuTab.SuspendLayout()
        tlpKartuTab.SuspendLayout()
        pnlKartuData.SuspendLayout()
        CType(dgvData, ISupportInitialize).BeginInit()
        pnlJudulData.SuspendLayout()
        pnlKartuFormData.SuspendLayout()
        tlpFormData.SuspendLayout()
        pnlJudulFormData.SuspendLayout()
        tlpTombolData.SuspendLayout()
        CType(errData, ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' tlpDataMaster
        ' 
        tlpDataMaster.BackColor = Color.FromArgb(CByte(241), CByte(245), CByte(249))
        tlpDataMaster.ColumnCount = 2
        tlpDataMaster.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 62F))
        tlpDataMaster.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 38F))
        tlpDataMaster.Controls.Add(pnlKartuTab, 0, 0)
        tlpDataMaster.Controls.Add(pnlKartuData, 0, 1)
        tlpDataMaster.Controls.Add(pnlKartuFormData, 1, 1)
        tlpDataMaster.Dock = DockStyle.Fill
        tlpDataMaster.Location = New Point(0, 0)
        tlpDataMaster.Margin = New Padding(0)
        tlpDataMaster.Name = "tlpDataMaster"
        tlpDataMaster.RowCount = 2
        tlpDataMaster.RowStyles.Add(New RowStyle(SizeType.Absolute, 80F))
        tlpDataMaster.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlpDataMaster.Size = New Size(1040, 620)
        tlpDataMaster.TabIndex = 0
        ' 
        ' pnlKartuTab
        ' 
        pnlKartuTab.BackColor = Color.White
        tlpDataMaster.SetColumnSpan(pnlKartuTab, 2)
        pnlKartuTab.Controls.Add(tlpKartuTab)
        pnlKartuTab.Dock = DockStyle.Fill
        pnlKartuTab.Location = New Point(0, 0)
        pnlKartuTab.Margin = New Padding(0, 0, 0, 16)
        pnlKartuTab.Name = "pnlKartuTab"
        pnlKartuTab.Padding = New Padding(18, 14, 18, 14)
        pnlKartuTab.Size = New Size(1040, 64)
        pnlKartuTab.TabIndex = 0
        ' 
        ' tlpKartuTab
        ' 
        tlpKartuTab.ColumnCount = 7
        tlpKartuTab.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 132F))
        tlpKartuTab.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 132F))
        tlpKartuTab.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 144F))
        tlpKartuTab.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 20F))
        tlpKartuTab.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlpKartuTab.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 240F))
        tlpKartuTab.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 100F))
        tlpKartuTab.Controls.Add(btnTabLokasi, 0, 0)
        tlpKartuTab.Controls.Add(btnTabUnit, 1, 0)
        tlpKartuTab.Controls.Add(btnTabFasilitas, 2, 0)
        tlpKartuTab.Controls.Add(txtCari, 5, 0)
        tlpKartuTab.Controls.Add(btnCari, 6, 0)
        tlpKartuTab.Dock = DockStyle.Fill
        tlpKartuTab.Location = New Point(18, 14)
        tlpKartuTab.Margin = New Padding(0)
        tlpKartuTab.Name = "tlpKartuTab"
        tlpKartuTab.RowCount = 1
        tlpKartuTab.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlpKartuTab.Size = New Size(1004, 36)
        tlpKartuTab.TabIndex = 0
        ' 
        ' btnTabLokasi
        ' 
        btnTabLokasi.Dock = DockStyle.Fill
        btnTabLokasi.Location = New Point(0, 0)
        btnTabLokasi.Margin = New Padding(0, 0, 8, 0)
        btnTabLokasi.Name = "btnTabLokasi"
        btnTabLokasi.Size = New Size(124, 36)
        btnTabLokasi.TabIndex = 0
        btnTabLokasi.Tag = "utama"
        btnTabLokasi.Text = "Lokasi"
        btnTabLokasi.UseVisualStyleBackColor = True
        ' 
        ' btnTabUnit
        ' 
        btnTabUnit.Dock = DockStyle.Fill
        btnTabUnit.Location = New Point(132, 0)
        btnTabUnit.Margin = New Padding(0, 0, 8, 0)
        btnTabUnit.Name = "btnTabUnit"
        btnTabUnit.Size = New Size(124, 36)
        btnTabUnit.TabIndex = 1
        btnTabUnit.Tag = "sekunder"
        btnTabUnit.Text = "Unit"
        btnTabUnit.UseVisualStyleBackColor = True
        ' 
        ' btnTabFasilitas
        ' 
        btnTabFasilitas.Dock = DockStyle.Fill
        btnTabFasilitas.Location = New Point(264, 0)
        btnTabFasilitas.Margin = New Padding(0, 0, 8, 0)
        btnTabFasilitas.Name = "btnTabFasilitas"
        btnTabFasilitas.Size = New Size(136, 36)
        btnTabFasilitas.TabIndex = 2
        btnTabFasilitas.Tag = "sekunder"
        btnTabFasilitas.Text = "Fasilitas"
        btnTabFasilitas.UseVisualStyleBackColor = True
        ' 
        ' txtCari
        ' 
        txtCari.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        txtCari.BorderStyle = BorderStyle.FixedSingle
        txtCari.Font = New Font("Segoe UI", 10F)
        txtCari.Location = New Point(664, 1)
        txtCari.Margin = New Padding(0, 0, 8, 0)
        txtCari.Name = "txtCari"
        txtCari.PlaceholderText = "Cari nama..."
        txtCari.Size = New Size(232, 34)
        txtCari.TabIndex = 3
        ' 
        ' btnCari
        ' 
        btnCari.Dock = DockStyle.Fill
        btnCari.Location = New Point(904, 0)
        btnCari.Margin = New Padding(0)
        btnCari.Name = "btnCari"
        btnCari.Size = New Size(100, 36)
        btnCari.TabIndex = 4
        btnCari.Tag = "lembut"
        btnCari.Text = "Cari"
        btnCari.UseVisualStyleBackColor = True
        ' 
        ' pnlKartuData
        ' 
        pnlKartuData.BackColor = Color.White
        pnlKartuData.Controls.Add(dgvData)
        pnlKartuData.Controls.Add(pnlJarakData)
        pnlKartuData.Controls.Add(pnlJudulData)
        pnlKartuData.Controls.Add(lblPetunjukData)
        pnlKartuData.Dock = DockStyle.Fill
        pnlKartuData.Location = New Point(0, 80)
        pnlKartuData.Margin = New Padding(0, 0, 10, 0)
        pnlKartuData.Name = "pnlKartuData"
        pnlKartuData.Padding = New Padding(20, 14, 20, 10)
        pnlKartuData.Size = New Size(634, 540)
        pnlKartuData.TabIndex = 1
        ' 
        ' dgvData
        ' 
        dgvData.AllowUserToAddRows = False
        dgvData.AllowUserToDeleteRows = False
        dgvData.BackgroundColor = Color.White
        dgvData.BorderStyle = BorderStyle.None
        dgvData.ColumnHeadersHeight = 34
        dgvData.Cursor = Cursors.Hand
        dgvData.Dock = DockStyle.Fill
        dgvData.Location = New Point(20, 56)
        dgvData.MultiSelect = False
        dgvData.Name = "dgvData"
        dgvData.ReadOnly = True
        dgvData.RowHeadersVisible = False
        dgvData.RowHeadersWidth = 62
        dgvData.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvData.Size = New Size(594, 448)
        dgvData.TabIndex = 0
        ' 
        ' pnlJarakData
        ' 
        pnlJarakData.Dock = DockStyle.Top
        pnlJarakData.Location = New Point(20, 48)
        pnlJarakData.Name = "pnlJarakData"
        pnlJarakData.Size = New Size(594, 8)
        pnlJarakData.TabIndex = 1
        ' 
        ' pnlJudulData
        ' 
        pnlJudulData.Controls.Add(lblJudulData)
        pnlJudulData.Controls.Add(lblJumlahData)
        pnlJudulData.Dock = DockStyle.Top
        pnlJudulData.Location = New Point(20, 14)
        pnlJudulData.Name = "pnlJudulData"
        pnlJudulData.Size = New Size(594, 34)
        pnlJudulData.TabIndex = 2
        ' 
        ' lblJudulData
        ' 
        lblJudulData.Dock = DockStyle.Fill
        lblJudulData.Font = New Font("Segoe UI Semibold", 12F)
        lblJudulData.ForeColor = Color.FromArgb(CByte(15), CByte(23), CByte(42))
        lblJudulData.Location = New Point(0, 0)
        lblJudulData.Margin = New Padding(0)
        lblJudulData.Name = "lblJudulData"
        lblJudulData.Size = New Size(454, 34)
        lblJudulData.TabIndex = 0
        lblJudulData.Text = "Daftar Lokasi"
        lblJudulData.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblJumlahData
        ' 
        lblJumlahData.Dock = DockStyle.Right
        lblJumlahData.Font = New Font("Segoe UI", 9.25F)
        lblJumlahData.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        lblJumlahData.Location = New Point(454, 0)
        lblJumlahData.Margin = New Padding(0)
        lblJumlahData.Name = "lblJumlahData"
        lblJumlahData.Size = New Size(140, 34)
        lblJumlahData.TabIndex = 1
        lblJumlahData.Text = "0 data"
        lblJumlahData.TextAlign = ContentAlignment.MiddleRight
        ' 
        ' lblPetunjukData
        ' 
        lblPetunjukData.Dock = DockStyle.Bottom
        lblPetunjukData.Font = New Font("Segoe UI", 8.75F)
        lblPetunjukData.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        lblPetunjukData.Location = New Point(20, 504)
        lblPetunjukData.Margin = New Padding(0)
        lblPetunjukData.Name = "lblPetunjukData"
        lblPetunjukData.Size = New Size(594, 26)
        lblPetunjukData.TabIndex = 3
        lblPetunjukData.Text = "Klik baris untuk mengubah atau menghapus data. Data ini menjadi pilihan di form Buat Laporan."
        lblPetunjukData.TextAlign = ContentAlignment.BottomLeft
        ' 
        ' pnlKartuFormData
        ' 
        pnlKartuFormData.AutoScroll = True
        pnlKartuFormData.BackColor = Color.White
        pnlKartuFormData.Controls.Add(tlpFormData)
        pnlKartuFormData.Dock = DockStyle.Fill
        pnlKartuFormData.Location = New Point(654, 80)
        pnlKartuFormData.Margin = New Padding(10, 0, 0, 0)
        pnlKartuFormData.Name = "pnlKartuFormData"
        pnlKartuFormData.Padding = New Padding(22, 18, 22, 18)
        pnlKartuFormData.Size = New Size(386, 540)
        pnlKartuFormData.TabIndex = 2
        ' 
        ' tlpFormData
        ' 
        tlpFormData.AutoSize = True
        tlpFormData.AutoSizeMode = AutoSizeMode.GrowAndShrink
        tlpFormData.ColumnCount = 1
        tlpFormData.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlpFormData.Controls.Add(pnlJudulFormData, 0, 0)
        tlpFormData.Controls.Add(lblLokasiInduk, 0, 1)
        tlpFormData.Controls.Add(cboLokasiInduk, 0, 2)
        tlpFormData.Controls.Add(lblKode, 0, 3)
        tlpFormData.Controls.Add(txtKode, 0, 4)
        tlpFormData.Controls.Add(lblNama, 0, 5)
        tlpFormData.Controls.Add(txtNama, 0, 6)
        tlpFormData.Controls.Add(lblKeterangan, 0, 7)
        tlpFormData.Controls.Add(txtKeterangan, 0, 8)
        tlpFormData.Controls.Add(chkAktif, 0, 9)
        tlpFormData.Controls.Add(tlpTombolData, 0, 10)
        tlpFormData.Dock = DockStyle.Top
        tlpFormData.Location = New Point(22, 18)
        tlpFormData.Margin = New Padding(0)
        tlpFormData.Name = "tlpFormData"
        tlpFormData.RowCount = 11
        tlpFormData.RowStyles.Add(New RowStyle())
        tlpFormData.RowStyles.Add(New RowStyle())
        tlpFormData.RowStyles.Add(New RowStyle())
        tlpFormData.RowStyles.Add(New RowStyle())
        tlpFormData.RowStyles.Add(New RowStyle())
        tlpFormData.RowStyles.Add(New RowStyle())
        tlpFormData.RowStyles.Add(New RowStyle())
        tlpFormData.RowStyles.Add(New RowStyle())
        tlpFormData.RowStyles.Add(New RowStyle())
        tlpFormData.RowStyles.Add(New RowStyle())
        tlpFormData.RowStyles.Add(New RowStyle())
        tlpFormData.Size = New Size(316, 557)
        tlpFormData.TabIndex = 0
        ' 
        ' pnlJudulFormData
        ' 
        pnlJudulFormData.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        pnlJudulFormData.Controls.Add(lblJudulFormData)
        pnlJudulFormData.Controls.Add(lblJudulFormDataSub)
        pnlJudulFormData.Location = New Point(0, 0)
        pnlJudulFormData.Margin = New Padding(0, 0, 0, 12)
        pnlJudulFormData.Name = "pnlJudulFormData"
        pnlJudulFormData.Size = New Size(316, 68)
        pnlJudulFormData.TabIndex = 0
        ' 
        ' lblJudulFormData
        ' 
        lblJudulFormData.AutoSize = True
        lblJudulFormData.Font = New Font("Segoe UI Semibold", 12F)
        lblJudulFormData.ForeColor = Color.FromArgb(CByte(15), CByte(23), CByte(42))
        lblJudulFormData.Location = New Point(0, 0)
        lblJudulFormData.Margin = New Padding(0)
        lblJudulFormData.Name = "lblJudulFormData"
        lblJudulFormData.Size = New Size(175, 32)
        lblJudulFormData.TabIndex = 0
        lblJudulFormData.Text = "Tambah Lokasi"
        ' 
        ' lblJudulFormDataSub
        ' 
        lblJudulFormDataSub.AutoSize = True
        lblJudulFormDataSub.Font = New Font("Segoe UI", 8.75F)
        lblJudulFormDataSub.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        lblJudulFormDataSub.Location = New Point(1, 38)
        lblJudulFormDataSub.Margin = New Padding(0)
        lblJudulFormDataSub.Name = "lblJudulFormDataSub"
        lblJudulFormDataSub.Size = New Size(437, 25)
        lblJudulFormDataSub.TabIndex = 1
        lblJudulFormDataSub.Text = "Isi data lalu klik Tambah, atau pilih baris untuk diubah."
        ' 
        ' lblLokasiInduk
        ' 
        lblLokasiInduk.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        lblLokasiInduk.AutoSize = True
        lblLokasiInduk.Font = New Font("Segoe UI Semibold", 9.25F)
        lblLokasiInduk.ForeColor = Color.FromArgb(CByte(15), CByte(23), CByte(42))
        lblLokasiInduk.Location = New Point(0, 60)
        lblLokasiInduk.Margin = New Padding(0, 0, 0, 4)
        lblLokasiInduk.Name = "lblLokasiInduk"
        lblLokasiInduk.Size = New Size(65, 25)
        lblLokasiInduk.TabIndex = 1
        lblLokasiInduk.Text = "Lokasi"
        ' 
        ' cboLokasiInduk
        ' 
        cboLokasiInduk.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        cboLokasiInduk.DropDownStyle = ComboBoxStyle.DropDownList
        cboLokasiInduk.FlatStyle = FlatStyle.System
        cboLokasiInduk.Font = New Font("Segoe UI", 10F)
        cboLokasiInduk.FormattingEnabled = True
        cboLokasiInduk.Location = New Point(0, 89)
        cboLokasiInduk.Margin = New Padding(0, 0, 0, 12)
        cboLokasiInduk.Name = "cboLokasiInduk"
        cboLokasiInduk.Size = New Size(316, 36)
        cboLokasiInduk.TabIndex = 2
        ' 
        ' lblKode
        ' 
        lblKode.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        lblKode.AutoSize = True
        lblKode.Font = New Font("Segoe UI Semibold", 9.25F)
        lblKode.ForeColor = Color.FromArgb(CByte(15), CByte(23), CByte(42))
        lblKode.Location = New Point(0, 134)
        lblKode.Margin = New Padding(0, 0, 0, 4)
        lblKode.Name = "lblKode"
        lblKode.Size = New Size(290, 50)
        lblKode.TabIndex = 3
        lblKode.Text = "Kode fasilitas (kosongkan untuk otomatis)"
        ' 
        ' txtKode
        ' 
        txtKode.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        txtKode.BorderStyle = BorderStyle.FixedSingle
        txtKode.Font = New Font("Segoe UI", 10F)
        txtKode.Location = New Point(0, 188)
        txtKode.Margin = New Padding(0, 0, 0, 12)
        txtKode.Name = "txtKode"
        txtKode.Size = New Size(316, 34)
        txtKode.TabIndex = 4
        ' 
        ' lblNama
        ' 
        lblNama.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        lblNama.AutoSize = True
        lblNama.Font = New Font("Segoe UI Semibold", 9.25F)
        lblNama.ForeColor = Color.FromArgb(CByte(15), CByte(23), CByte(42))
        lblNama.Location = New Point(0, 234)
        lblNama.Margin = New Padding(0, 0, 0, 4)
        lblNama.Name = "lblNama"
        lblNama.Size = New Size(64, 25)
        lblNama.TabIndex = 5
        lblNama.Text = "Nama"
        ' 
        ' txtNama
        ' 
        txtNama.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        txtNama.BorderStyle = BorderStyle.FixedSingle
        txtNama.Font = New Font("Segoe UI", 10F)
        txtNama.Location = New Point(0, 263)
        txtNama.Margin = New Padding(0, 0, 0, 12)
        txtNama.Name = "txtNama"
        txtNama.Size = New Size(316, 34)
        txtNama.TabIndex = 6
        ' 
        ' lblKeterangan
        ' 
        lblKeterangan.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        lblKeterangan.AutoSize = True
        lblKeterangan.Font = New Font("Segoe UI Semibold", 9.25F)
        lblKeterangan.ForeColor = Color.FromArgb(CByte(15), CByte(23), CByte(42))
        lblKeterangan.Location = New Point(0, 309)
        lblKeterangan.Margin = New Padding(0, 0, 0, 4)
        lblKeterangan.Name = "lblKeterangan"
        lblKeterangan.Size = New Size(200, 25)
        lblKeterangan.TabIndex = 7
        lblKeterangan.Text = "Keterangan (opsional)"
        ' 
        ' txtKeterangan
        ' 
        txtKeterangan.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        txtKeterangan.BorderStyle = BorderStyle.FixedSingle
        txtKeterangan.Font = New Font("Segoe UI", 10F)
        txtKeterangan.Location = New Point(0, 338)
        txtKeterangan.Margin = New Padding(0, 0, 0, 10)
        txtKeterangan.Multiline = True
        txtKeterangan.Name = "txtKeterangan"
        txtKeterangan.ScrollBars = ScrollBars.Vertical
        txtKeterangan.Size = New Size(316, 70)
        txtKeterangan.TabIndex = 8
        ' 
        ' chkAktif
        ' 
        chkAktif.Anchor = AnchorStyles.Left
        chkAktif.AutoSize = True
        chkAktif.Checked = True
        chkAktif.CheckState = CheckState.Checked
        chkAktif.Font = New Font("Segoe UI", 9.5F)
        chkAktif.ForeColor = Color.FromArgb(CByte(15), CByte(23), CByte(42))
        chkAktif.Location = New Point(0, 418)
        chkAktif.Margin = New Padding(0, 0, 0, 10)
        chkAktif.Name = "chkAktif"
        chkAktif.Size = New Size(289, 29)
        chkAktif.TabIndex = 9
        chkAktif.Text = "Aktif (muncul sebagai pilihan)"
        ' 
        ' tlpTombolData
        ' 
        tlpTombolData.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        tlpTombolData.ColumnCount = 2
        tlpTombolData.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50F))
        tlpTombolData.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50F))
        tlpTombolData.Controls.Add(btnTambah, 0, 0)
        tlpTombolData.Controls.Add(btnUbah, 1, 0)
        tlpTombolData.Controls.Add(btnHapus, 0, 1)
        tlpTombolData.Controls.Add(btnBersihkan, 1, 1)
        tlpTombolData.Location = New Point(0, 465)
        tlpTombolData.Margin = New Padding(0, 8, 0, 0)
        tlpTombolData.Name = "tlpTombolData"
        tlpTombolData.RowCount = 2
        tlpTombolData.RowStyles.Add(New RowStyle(SizeType.Absolute, 46F))
        tlpTombolData.RowStyles.Add(New RowStyle(SizeType.Absolute, 46F))
        tlpTombolData.AutoSize = True
        tlpTombolData.Size = New Size(316, 92)
        tlpTombolData.TabIndex = 10
        ' 
        ' btnTambah
        ' 
        btnTambah.Dock = DockStyle.Fill
        btnTambah.Location = New Point(0, 0)
        btnTambah.Margin = New Padding(0, 0, 5, 6)
        btnTambah.Name = "btnTambah"
        btnTambah.Size = New Size(153, 40)
        btnTambah.TabIndex = 0
        btnTambah.Tag = "utama"
        btnTambah.Text = "Tambah"
        btnTambah.UseVisualStyleBackColor = True
        ' 
        ' btnUbah
        ' 
        btnUbah.Dock = DockStyle.Fill
        btnUbah.Location = New Point(163, 0)
        btnUbah.Margin = New Padding(5, 0, 0, 6)
        btnUbah.Name = "btnUbah"
        btnUbah.Size = New Size(153, 40)
        btnUbah.TabIndex = 1
        btnUbah.Tag = "lembut"
        btnUbah.Text = "Simpan Ubah"
        btnUbah.UseVisualStyleBackColor = True
        ' 
        ' btnHapus
        ' 
        btnHapus.Dock = DockStyle.Fill
        btnHapus.Location = New Point(0, 46)
        btnHapus.Margin = New Padding(0, 0, 5, 0)
        btnHapus.Name = "btnHapus"
        btnHapus.Size = New Size(153, 46)
        btnHapus.TabIndex = 2
        btnHapus.Tag = "bahayalembut"
        btnHapus.Text = "Hapus"
        btnHapus.UseVisualStyleBackColor = True
        ' 
        ' btnBersihkan
        ' 
        btnBersihkan.Dock = DockStyle.Fill
        btnBersihkan.Location = New Point(163, 46)
        btnBersihkan.Margin = New Padding(5, 0, 0, 0)
        btnBersihkan.Name = "btnBersihkan"
        btnBersihkan.Size = New Size(153, 46)
        btnBersihkan.TabIndex = 3
        btnBersihkan.Tag = "sekunder"
        btnBersihkan.Text = "Bersihkan"
        btnBersihkan.UseVisualStyleBackColor = True
        ' 
        ' errData
        ' 
        errData.ContainerControl = Me
        ' 
        ' FrmDataMasterAdmin
        ' 
        AutoScaleDimensions = New SizeF(144F, 144F)
        AutoScaleMode = AutoScaleMode.Dpi
        BackColor = Color.FromArgb(CByte(241), CByte(245), CByte(249))
        ClientSize = New Size(1040, 620)
        Controls.Add(tlpDataMaster)
        Font = New Font("Segoe UI", 9.75F)
        FormBorderStyle = FormBorderStyle.None
        Name = "FrmDataMasterAdmin"
        Text = "Kelola Data Master"
        tlpDataMaster.ResumeLayout(False)
        pnlKartuTab.ResumeLayout(False)
        tlpKartuTab.ResumeLayout(False)
        tlpKartuTab.PerformLayout()
        pnlKartuData.ResumeLayout(False)
        CType(dgvData, ISupportInitialize).EndInit()
        pnlJudulData.ResumeLayout(False)
        pnlKartuFormData.ResumeLayout(False)
        pnlKartuFormData.PerformLayout()
        tlpFormData.ResumeLayout(False)
        tlpFormData.PerformLayout()
        pnlJudulFormData.ResumeLayout(False)
        pnlJudulFormData.PerformLayout()
        tlpTombolData.ResumeLayout(False)
        CType(errData, ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub
End Class
