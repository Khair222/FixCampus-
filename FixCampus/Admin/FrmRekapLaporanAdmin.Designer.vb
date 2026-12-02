Option Strict On
Option Explicit On

Imports System.ComponentModel
Imports System.Drawing
Imports System.Windows.Forms

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmRekapLaporanAdmin
    Inherits Form

    Private components As IContainer
    Friend WithEvents tlpRekap As TableLayoutPanel
    Friend WithEvents pnlKartuFilter As PanelKartu
    Friend WithEvents tlpKartuFilter As TableLayoutPanel
    Friend WithEvents lblDari As Label
    Friend WithEvents dtpDariTanggal As DateTimePicker
    Friend WithEvents lblSampai As Label
    Friend WithEvents dtpSampaiTanggal As DateTimePicker
    Friend WithEvents lblStatus As Label
    Friend WithEvents cboFilterStatus As ComboBox
    Friend WithEvents btnTampilkan As Button
    Friend WithEvents btnEkspor As Button
    Friend WithEvents tlpKartuRekap As TableLayoutPanel
    Friend WithEvents pnlRekap1 As PanelKartu
    Friend WithEvents lblJudulRekap1 As Label
    Friend WithEvents lblNilaiRekap1 As Label
    Friend WithEvents pnlRekap2 As PanelKartu
    Friend WithEvents lblJudulRekap2 As Label
    Friend WithEvents lblNilaiRekap2 As Label
    Friend WithEvents pnlRekap3 As PanelKartu
    Friend WithEvents lblJudulRekap3 As Label
    Friend WithEvents lblNilaiRekap3 As Label
    Friend WithEvents pnlRekap4 As PanelKartu
    Friend WithEvents lblJudulRekap4 As Label
    Friend WithEvents lblNilaiRekap4 As Label
    Friend WithEvents pnlKartuTabel As PanelKartu
    Friend WithEvents dgvRekap As DataGridView
    Friend WithEvents pnlJarakTabel As Panel
    Friend WithEvents pnlJudulTabel As Panel
    Friend WithEvents lblJudulTabel As Label
    Friend WithEvents lblPetunjuk As Label
    Friend WithEvents errRekap As ErrorProvider

    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then components.Dispose()
        MyBase.Dispose(disposing)
    End Sub

    Private Sub InitializeComponent()
        components = New Container()
        tlpRekap = New TableLayoutPanel()
        pnlKartuFilter = New PanelKartu()
        tlpKartuFilter = New TableLayoutPanel()
        lblDari = New Label()
        dtpDariTanggal = New DateTimePicker()
        lblSampai = New Label()
        dtpSampaiTanggal = New DateTimePicker()
        lblStatus = New Label()
        cboFilterStatus = New ComboBox()
        btnTampilkan = New Button()
        btnEkspor = New Button()
        tlpKartuRekap = New TableLayoutPanel()
        pnlRekap1 = New PanelKartu()
        lblJudulRekap1 = New Label()
        lblNilaiRekap1 = New Label()
        pnlRekap2 = New PanelKartu()
        lblJudulRekap2 = New Label()
        lblNilaiRekap2 = New Label()
        pnlRekap3 = New PanelKartu()
        lblJudulRekap3 = New Label()
        lblNilaiRekap3 = New Label()
        pnlRekap4 = New PanelKartu()
        lblJudulRekap4 = New Label()
        lblNilaiRekap4 = New Label()
        pnlKartuTabel = New PanelKartu()
        dgvRekap = New DataGridView()
        pnlJarakTabel = New Panel()
        pnlJudulTabel = New Panel()
        lblJudulTabel = New Label()
        lblPetunjuk = New Label()
        errRekap = New ErrorProvider(components)
        tlpRekap.SuspendLayout()
        pnlKartuFilter.SuspendLayout()
        tlpKartuFilter.SuspendLayout()
        tlpKartuRekap.SuspendLayout()
        pnlRekap1.SuspendLayout()
        pnlRekap2.SuspendLayout()
        pnlRekap3.SuspendLayout()
        pnlRekap4.SuspendLayout()
        pnlKartuTabel.SuspendLayout()
        CType(dgvRekap, ISupportInitialize).BeginInit()
        pnlJudulTabel.SuspendLayout()
        CType(errRekap, ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' tlpRekap
        ' 
        tlpRekap.BackColor = Color.FromArgb(CByte(241), CByte(245), CByte(249))
        tlpRekap.ColumnCount = 1
        tlpRekap.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlpRekap.Controls.Add(pnlKartuFilter, 0, 0)
        tlpRekap.Controls.Add(tlpKartuRekap, 0, 1)
        tlpRekap.Controls.Add(pnlKartuTabel, 0, 2)
        tlpRekap.Dock = DockStyle.Fill
        tlpRekap.Location = New Point(0, 0)
        tlpRekap.Margin = New Padding(0)
        tlpRekap.Name = "tlpRekap"
        tlpRekap.RowCount = 3
        tlpRekap.RowStyles.Add(New RowStyle(SizeType.Absolute, 96F))
        tlpRekap.RowStyles.Add(New RowStyle(SizeType.Absolute, 150F))
        tlpRekap.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlpRekap.Size = New Size(1040, 620)
        tlpRekap.TabIndex = 0
        ' 
        ' pnlKartuFilter
        ' 
        pnlKartuFilter.BackColor = Color.White
        pnlKartuFilter.Controls.Add(tlpKartuFilter)
        pnlKartuFilter.Dock = DockStyle.Fill
        pnlKartuFilter.Location = New Point(0, 0)
        pnlKartuFilter.Margin = New Padding(0, 0, 0, 16)
        pnlKartuFilter.Name = "pnlKartuFilter"
        pnlKartuFilter.Padding = New Padding(18, 14, 18, 14)
        pnlKartuFilter.Size = New Size(1040, 64)
        pnlKartuFilter.TabIndex = 0
        ' 
        ' tlpKartuFilter
        ' 
        tlpKartuFilter.ColumnCount = 9
        tlpKartuFilter.ColumnStyles.Add(New ColumnStyle())
        tlpKartuFilter.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 200F))
        tlpKartuFilter.ColumnStyles.Add(New ColumnStyle())
        tlpKartuFilter.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 200F))
        tlpKartuFilter.ColumnStyles.Add(New ColumnStyle())
        tlpKartuFilter.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 200F))
        tlpKartuFilter.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlpKartuFilter.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 120F))
        tlpKartuFilter.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 140F))
        tlpKartuFilter.Controls.Add(lblDari, 0, 0)
        tlpKartuFilter.Controls.Add(dtpDariTanggal, 1, 0)
        tlpKartuFilter.Controls.Add(lblSampai, 2, 0)
        tlpKartuFilter.Controls.Add(dtpSampaiTanggal, 3, 0)
        tlpKartuFilter.Controls.Add(lblStatus, 4, 0)
        tlpKartuFilter.Controls.Add(cboFilterStatus, 5, 0)
        tlpKartuFilter.Controls.Add(btnTampilkan, 7, 0)
        tlpKartuFilter.Controls.Add(btnEkspor, 8, 0)
        tlpKartuFilter.Dock = DockStyle.Fill
        tlpKartuFilter.Location = New Point(18, 14)
        tlpKartuFilter.Margin = New Padding(0)
        tlpKartuFilter.Name = "tlpKartuFilter"
        tlpKartuFilter.RowCount = 1
        tlpKartuFilter.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlpKartuFilter.Size = New Size(1004, 36)
        tlpKartuFilter.TabIndex = 0
        ' 
        ' lblDari
        ' 
        lblDari.Anchor = AnchorStyles.Left
        lblDari.AutoSize = True
        lblDari.Font = New Font("Segoe UI Semibold", 10.5F)
        lblDari.ForeColor = Color.FromArgb(CByte(15), CByte(23), CByte(42))
        lblDari.Location = New Point(0, 5)
        lblDari.Margin = New Padding(0, 0, 8, 0)
        lblDari.Name = "lblDari"
        lblDari.Size = New Size(48, 25)
        lblDari.TabIndex = 0
        lblDari.Text = "Dari"
        ' 
        ' dtpDariTanggal
        ' 
        dtpDariTanggal.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        dtpDariTanggal.CustomFormat = "dd MMM yyyy"
        dtpDariTanggal.Font = New Font("Segoe UI", 11F)
        dtpDariTanggal.Format = DateTimePickerFormat.Custom
        dtpDariTanggal.Location = New Point(56, 1)
        dtpDariTanggal.Margin = New Padding(0, 0, 16, 0)
        dtpDariTanggal.Name = "dtpDariTanggal"
        dtpDariTanggal.Size = New Size(134, 34)
        dtpDariTanggal.TabIndex = 1
        ' 
        ' lblSampai
        ' 
        lblSampai.Anchor = AnchorStyles.Left
        lblSampai.AutoSize = True
        lblSampai.Font = New Font("Segoe UI Semibold", 10.5F)
        lblSampai.ForeColor = Color.FromArgb(CByte(15), CByte(23), CByte(42))
        lblSampai.Location = New Point(206, 5)
        lblSampai.Margin = New Padding(0, 0, 8, 0)
        lblSampai.Name = "lblSampai"
        lblSampai.Size = New Size(75, 25)
        lblSampai.TabIndex = 2
        lblSampai.Text = "Sampai"
        ' 
        ' dtpSampaiTanggal
        ' 
        dtpSampaiTanggal.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        dtpSampaiTanggal.CustomFormat = "dd MMM yyyy"
        dtpSampaiTanggal.Font = New Font("Segoe UI", 11F)
        dtpSampaiTanggal.Format = DateTimePickerFormat.Custom
        dtpSampaiTanggal.Location = New Point(289, 1)
        dtpSampaiTanggal.Margin = New Padding(0, 0, 16, 0)
        dtpSampaiTanggal.Name = "dtpSampaiTanggal"
        dtpSampaiTanggal.Size = New Size(134, 34)
        dtpSampaiTanggal.TabIndex = 3
        ' 
        ' lblStatus
        ' 
        lblStatus.Anchor = AnchorStyles.Left
        lblStatus.AutoSize = True
        lblStatus.Font = New Font("Segoe UI Semibold", 10.5F)
        lblStatus.ForeColor = Color.FromArgb(CByte(15), CByte(23), CByte(42))
        lblStatus.Location = New Point(439, 5)
        lblStatus.Margin = New Padding(0, 0, 8, 0)
        lblStatus.Name = "lblStatus"
        lblStatus.Size = New Size(64, 25)
        lblStatus.TabIndex = 4
        lblStatus.Text = "Status"
        ' 
        ' cboFilterStatus
        ' 
        cboFilterStatus.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        cboFilterStatus.DropDownStyle = ComboBoxStyle.DropDownList
        cboFilterStatus.FlatStyle = FlatStyle.System
        cboFilterStatus.Font = New Font("Segoe UI", 11F)
        cboFilterStatus.FormattingEnabled = True
        cboFilterStatus.Location = New Point(511, 1)
        cboFilterStatus.Margin = New Padding(0, 0, 10, 0)
        cboFilterStatus.Name = "cboFilterStatus"
        cboFilterStatus.Size = New Size(140, 36)
        cboFilterStatus.TabIndex = 5
        ' 
        ' btnTampilkan
        ' 
        btnTampilkan.Dock = DockStyle.Fill
        btnTampilkan.Location = New Point(744, 0)
        ' Margin pada tombol pertama memberi celah kecil tanpa memisahkan
        ' kelompok aksi dari filter yang ada di sebelah kirinya.
        btnTampilkan.Margin = New Padding(0, 0, 10, 0)
        btnTampilkan.Name = "btnTampilkan"
        btnTampilkan.Size = New Size(112, 36)
        btnTampilkan.TabIndex = 6
        btnTampilkan.Tag = "utama"
        btnTampilkan.Text = "Tampilkan"
        btnTampilkan.UseVisualStyleBackColor = True
        ' 
        ' btnEkspor
        ' 
        btnEkspor.Dock = DockStyle.Fill
        btnEkspor.Location = New Point(864, 0)
        btnEkspor.Margin = New Padding(0)
        btnEkspor.Name = "btnEkspor"
        btnEkspor.Size = New Size(140, 36)
        btnEkspor.TabIndex = 7
        btnEkspor.Tag = "sukses"
        btnEkspor.Text = "Ekspor CSV"
        btnEkspor.UseVisualStyleBackColor = True
        ' 
        ' tlpKartuRekap
        ' 
        tlpKartuRekap.ColumnCount = 4
        tlpKartuRekap.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25F))
        tlpKartuRekap.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25F))
        tlpKartuRekap.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25F))
        tlpKartuRekap.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25F))
        tlpKartuRekap.Controls.Add(pnlRekap1, 0, 0)
        tlpKartuRekap.Controls.Add(pnlRekap2, 1, 0)
        tlpKartuRekap.Controls.Add(pnlRekap3, 2, 0)
        tlpKartuRekap.Controls.Add(pnlRekap4, 3, 0)
        tlpKartuRekap.Dock = DockStyle.Fill
        tlpKartuRekap.Location = New Point(0, 80)
        tlpKartuRekap.Margin = New Padding(0, 0, 0, 16)
        tlpKartuRekap.Name = "tlpKartuRekap"
        tlpKartuRekap.RowCount = 1
        tlpKartuRekap.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlpKartuRekap.Size = New Size(1040, 88)
        tlpKartuRekap.TabIndex = 1
        ' 
        ' pnlRekap1
        ' 
        pnlRekap1.BackColor = Color.White
        pnlRekap1.Controls.Add(lblNilaiRekap1)
        pnlRekap1.Controls.Add(lblJudulRekap1)
        pnlRekap1.Dock = DockStyle.Fill
        pnlRekap1.Location = New Point(0, 0)
        pnlRekap1.Margin = New Padding(0, 0, 12, 0)
        pnlRekap1.Name = "pnlRekap1"
        pnlRekap1.Padding = New Padding(26, 20, 22, 16)
        pnlRekap1.Size = New Size(248, 88)
        pnlRekap1.TabIndex = 0
        ' 
        ' lblJudulRekap1
        ' 
        lblJudulRekap1.AutoSize = False
        lblJudulRekap1.Dock = DockStyle.Top
        lblJudulRekap1.Height = 34
        lblJudulRekap1.Font = New Font("Segoe UI", 10.5F)
        lblJudulRekap1.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        lblJudulRekap1.Location = New Point(22, 20)
        lblJudulRekap1.Margin = New Padding(0)
        lblJudulRekap1.Name = "lblJudulRekap1"
        lblJudulRekap1.Size = New Size(126, 25)
        lblJudulRekap1.TabIndex = 0
        lblJudulRekap1.Text = "Total Laporan"
        ' 
        ' lblNilaiRekap1
        ' 
        lblNilaiRekap1.AutoSize = False
        lblNilaiRekap1.Dock = DockStyle.Fill
        lblNilaiRekap1.TextAlign = ContentAlignment.MiddleLeft
        lblNilaiRekap1.Font = New Font("Segoe UI Semibold", 24F)
        lblNilaiRekap1.ForeColor = Color.FromArgb(CByte(15), CByte(23), CByte(42))
        lblNilaiRekap1.Location = New Point(19, 40)
        lblNilaiRekap1.Margin = New Padding(0)
        lblNilaiRekap1.Name = "lblNilaiRekap1"
        lblNilaiRekap1.Size = New Size(47, 55)
        lblNilaiRekap1.TabIndex = 1
        lblNilaiRekap1.Text = "0"
        ' 
        ' pnlRekap2
        ' 
        pnlRekap2.BackColor = Color.White
        pnlRekap2.Controls.Add(lblNilaiRekap2)
        pnlRekap2.Controls.Add(lblJudulRekap2)
        pnlRekap2.Dock = DockStyle.Fill
        pnlRekap2.Location = New Point(266, 0)
        pnlRekap2.Margin = New Padding(6, 0, 6, 0)
        pnlRekap2.Name = "pnlRekap2"
        pnlRekap2.Padding = New Padding(26, 20, 22, 16)
        pnlRekap2.Size = New Size(248, 88)
        pnlRekap2.TabIndex = 1
        ' 
        ' lblJudulRekap2
        ' 
        lblJudulRekap2.AutoSize = False
        lblJudulRekap2.Dock = DockStyle.Top
        lblJudulRekap2.Height = 34
        lblJudulRekap2.Font = New Font("Segoe UI", 10.5F)
        lblJudulRekap2.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        lblJudulRekap2.Location = New Point(22, 20)
        lblJudulRekap2.Margin = New Padding(0)
        lblJudulRekap2.Name = "lblJudulRekap2"
        lblJudulRekap2.Size = New Size(105, 25)
        lblJudulRekap2.TabIndex = 0
        lblJudulRekap2.Text = "Menunggu"
        ' 
        ' lblNilaiRekap2
        ' 
        lblNilaiRekap2.AutoSize = False
        lblNilaiRekap2.Dock = DockStyle.Fill
        lblNilaiRekap2.TextAlign = ContentAlignment.MiddleLeft
        lblNilaiRekap2.Font = New Font("Segoe UI Semibold", 24F)
        lblNilaiRekap2.ForeColor = Color.FromArgb(CByte(15), CByte(23), CByte(42))
        lblNilaiRekap2.Location = New Point(19, 40)
        lblNilaiRekap2.Margin = New Padding(0)
        lblNilaiRekap2.Name = "lblNilaiRekap2"
        lblNilaiRekap2.Size = New Size(47, 55)
        lblNilaiRekap2.TabIndex = 1
        lblNilaiRekap2.Text = "0"
        ' 
        ' pnlRekap3
        ' 
        pnlRekap3.BackColor = Color.White
        pnlRekap3.Controls.Add(lblNilaiRekap3)
        pnlRekap3.Controls.Add(lblJudulRekap3)
        pnlRekap3.Dock = DockStyle.Fill
        pnlRekap3.Location = New Point(526, 0)
        pnlRekap3.Margin = New Padding(6, 0, 6, 0)
        pnlRekap3.Name = "pnlRekap3"
        pnlRekap3.Padding = New Padding(26, 20, 22, 16)
        pnlRekap3.Size = New Size(248, 88)
        pnlRekap3.TabIndex = 2
        ' 
        ' lblJudulRekap3
        ' 
        lblJudulRekap3.AutoSize = False
        lblJudulRekap3.Dock = DockStyle.Top
        lblJudulRekap3.Height = 34
        lblJudulRekap3.Font = New Font("Segoe UI", 10.5F)
        lblJudulRekap3.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        lblJudulRekap3.Location = New Point(22, 20)
        lblJudulRekap3.Margin = New Padding(0)
        lblJudulRekap3.Name = "lblJudulRekap3"
        lblJudulRekap3.Size = New Size(106, 25)
        lblJudulRekap3.TabIndex = 0
        lblJudulRekap3.Text = "Ditugaskan"
        ' 
        ' lblNilaiRekap3
        ' 
        lblNilaiRekap3.AutoSize = False
        lblNilaiRekap3.Dock = DockStyle.Fill
        lblNilaiRekap3.TextAlign = ContentAlignment.MiddleLeft
        lblNilaiRekap3.Font = New Font("Segoe UI Semibold", 24F)
        lblNilaiRekap3.ForeColor = Color.FromArgb(CByte(15), CByte(23), CByte(42))
        lblNilaiRekap3.Location = New Point(19, 40)
        lblNilaiRekap3.Margin = New Padding(0)
        lblNilaiRekap3.Name = "lblNilaiRekap3"
        lblNilaiRekap3.Size = New Size(47, 55)
        lblNilaiRekap3.TabIndex = 1
        lblNilaiRekap3.Text = "0"
        ' 
        ' pnlRekap4
        ' 
        pnlRekap4.BackColor = Color.White
        pnlRekap4.Controls.Add(lblNilaiRekap4)
        pnlRekap4.Controls.Add(lblJudulRekap4)
        pnlRekap4.Dock = DockStyle.Fill
        pnlRekap4.Location = New Point(792, 0)
        pnlRekap4.Margin = New Padding(12, 0, 0, 0)
        pnlRekap4.Name = "pnlRekap4"
        pnlRekap4.Padding = New Padding(26, 20, 22, 16)
        pnlRekap4.Size = New Size(248, 88)
        pnlRekap4.TabIndex = 3
        ' 
        ' lblJudulRekap4
        ' 
        lblJudulRekap4.AutoSize = False
        lblJudulRekap4.Dock = DockStyle.Top
        lblJudulRekap4.Height = 34
        lblJudulRekap4.Font = New Font("Segoe UI", 10.5F)
        lblJudulRekap4.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        lblJudulRekap4.Location = New Point(22, 20)
        lblJudulRekap4.Margin = New Padding(0)
        lblJudulRekap4.Name = "lblJudulRekap4"
        lblJudulRekap4.Size = New Size(70, 25)
        lblJudulRekap4.TabIndex = 0
        lblJudulRekap4.Text = "Selesai"
        ' 
        ' lblNilaiRekap4
        ' 
        lblNilaiRekap4.AutoSize = False
        lblNilaiRekap4.Dock = DockStyle.Fill
        lblNilaiRekap4.TextAlign = ContentAlignment.MiddleLeft
        lblNilaiRekap4.Font = New Font("Segoe UI Semibold", 24F)
        lblNilaiRekap4.ForeColor = Color.FromArgb(CByte(15), CByte(23), CByte(42))
        lblNilaiRekap4.Location = New Point(19, 40)
        lblNilaiRekap4.Margin = New Padding(0)
        lblNilaiRekap4.Name = "lblNilaiRekap4"
        lblNilaiRekap4.Size = New Size(47, 55)
        lblNilaiRekap4.TabIndex = 1
        lblNilaiRekap4.Text = "0"
        ' 
        ' pnlKartuTabel
        ' 
        pnlKartuTabel.BackColor = Color.White
        pnlKartuTabel.Controls.Add(dgvRekap)
        pnlKartuTabel.Controls.Add(pnlJarakTabel)
        pnlKartuTabel.Controls.Add(pnlJudulTabel)
        pnlKartuTabel.Controls.Add(lblPetunjuk)
        pnlKartuTabel.Dock = DockStyle.Fill
        pnlKartuTabel.Location = New Point(0, 184)
        pnlKartuTabel.Margin = New Padding(0)
        pnlKartuTabel.Name = "pnlKartuTabel"
        pnlKartuTabel.Padding = New Padding(20, 14, 20, 10)
        pnlKartuTabel.Size = New Size(1040, 436)
        pnlKartuTabel.TabIndex = 2
        ' 
        ' dgvRekap
        ' 
        dgvRekap.AllowUserToAddRows = False
        dgvRekap.AllowUserToDeleteRows = False
        dgvRekap.BackgroundColor = Color.White
        dgvRekap.BorderStyle = BorderStyle.None
        dgvRekap.ColumnHeadersHeight = 34
        dgvRekap.Dock = DockStyle.Fill
        dgvRekap.Location = New Point(20, 56)
        dgvRekap.MultiSelect = False
        dgvRekap.Name = "dgvRekap"
        dgvRekap.ReadOnly = True
        dgvRekap.RowHeadersVisible = False
        dgvRekap.RowHeadersWidth = 62
        dgvRekap.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvRekap.Size = New Size(1000, 344)
        dgvRekap.TabIndex = 0
        ' 
        ' pnlJarakTabel
        ' 
        pnlJarakTabel.Dock = DockStyle.Top
        pnlJarakTabel.Location = New Point(20, 48)
        pnlJarakTabel.Name = "pnlJarakTabel"
        pnlJarakTabel.Size = New Size(1000, 8)
        pnlJarakTabel.TabIndex = 1
        ' 
        ' pnlJudulTabel
        ' 
        pnlJudulTabel.Controls.Add(lblJudulTabel)
        pnlJudulTabel.Dock = DockStyle.Top
        pnlJudulTabel.Location = New Point(20, 14)
        pnlJudulTabel.Name = "pnlJudulTabel"
        pnlJudulTabel.Size = New Size(1000, 34)
        pnlJudulTabel.TabIndex = 2
        ' 
        ' lblJudulTabel
        ' 
        lblJudulTabel.Dock = DockStyle.Fill
        lblJudulTabel.Font = New Font("Segoe UI Semibold", 12F)
        lblJudulTabel.ForeColor = Color.FromArgb(CByte(15), CByte(23), CByte(42))
        lblJudulTabel.Location = New Point(0, 0)
        lblJudulTabel.Margin = New Padding(0)
        lblJudulTabel.Name = "lblJudulTabel"
        lblJudulTabel.Size = New Size(1000, 34)
        lblJudulTabel.TabIndex = 0
        lblJudulTabel.Text = "Rekap per Lokasi"
        lblJudulTabel.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblPetunjuk
        ' 
        lblPetunjuk.Dock = DockStyle.Bottom
        lblPetunjuk.Font = New Font("Segoe UI", 8.75F)
        lblPetunjuk.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        lblPetunjuk.Location = New Point(20, 400)
        lblPetunjuk.Margin = New Padding(0)
        lblPetunjuk.Name = "lblPetunjuk"
        lblPetunjuk.Size = New Size(1000, 26)
        lblPetunjuk.TabIndex = 3
        lblPetunjuk.Text = "File CSV disimpan di folder Documents dan bisa dibuka dengan Excel."
        lblPetunjuk.TextAlign = ContentAlignment.BottomLeft
        ' 
        ' errRekap
        ' 
        errRekap.ContainerControl = Me
        ' 
        ' FrmRekapLaporanAdmin
        ' 
        AutoScaleDimensions = New SizeF(144F, 144F)
        AutoScaleMode = AutoScaleMode.Dpi
        BackColor = Color.FromArgb(CByte(241), CByte(245), CByte(249))
        ClientSize = New Size(1040, 620)
        Controls.Add(tlpRekap)
        Font = New Font("Segoe UI", 9.75F)
        FormBorderStyle = FormBorderStyle.None
        Name = "FrmRekapLaporanAdmin"
        Text = "Rekap Laporan"
        tlpRekap.ResumeLayout(False)
        pnlKartuFilter.ResumeLayout(False)
        tlpKartuFilter.ResumeLayout(False)
        tlpKartuFilter.PerformLayout()
        tlpKartuRekap.ResumeLayout(False)
        pnlRekap1.ResumeLayout(False)
        pnlRekap1.PerformLayout()
        pnlRekap2.ResumeLayout(False)
        pnlRekap2.PerformLayout()
        pnlRekap3.ResumeLayout(False)
        pnlRekap3.PerformLayout()
        pnlRekap4.ResumeLayout(False)
        pnlRekap4.PerformLayout()
        pnlKartuTabel.ResumeLayout(False)
        CType(dgvRekap, ISupportInitialize).EndInit()
        pnlJudulTabel.ResumeLayout(False)
        CType(errRekap, ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub
End Class
