Option Strict On
Option Explicit On

Imports System.ComponentModel
Imports System.Drawing
Imports System.Windows.Forms

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmManajemenLaporanAdmin
    Inherits Form

    Private components As IContainer
    Friend WithEvents tlpManajemen As TableLayoutPanel
    Friend WithEvents pnlKartuFilter As PanelKartu
    Friend WithEvents tlpKartuFilter As TableLayoutPanel
    Friend WithEvents txtCari As TextBox
    Friend WithEvents cboFilterStatus As ComboBox
    Friend WithEvents btnCari As Button
    Friend WithEvents btnRefresh As Button
    Friend WithEvents lblJumlahLaporan As Label
    Friend WithEvents pnlKartuTabel As PanelKartu
    Friend WithEvents dgvLaporan As DataGridView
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
    Friend WithEvents pnlJarakTabel As Panel
    Friend WithEvents pnlJudulTabel As Panel
    Friend WithEvents lblJudulTabel As Label
    Friend WithEvents lblPetunjuk As Label

    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then components.Dispose()
        MyBase.Dispose(disposing)
    End Sub

    Private Sub InitializeComponent()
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
        tlpManajemen = New TableLayoutPanel()
        pnlKartuFilter = New PanelKartu()
        tlpKartuFilter = New TableLayoutPanel()
        txtCari = New TextBox()
        cboFilterStatus = New ComboBox()
        btnCari = New Button()
        btnRefresh = New Button()
        lblJumlahLaporan = New Label()
        pnlKartuTabel = New PanelKartu()
        dgvLaporan = New DataGridView()
        pnlJarakTabel = New Panel()
        pnlJudulTabel = New Panel()
        lblJudulTabel = New Label()
        lblPetunjuk = New Label()
        tlpManajemen.SuspendLayout()
        pnlKartuFilter.SuspendLayout()
        tlpKartuFilter.SuspendLayout()
        pnlKartuTabel.SuspendLayout()
        CType(dgvLaporan, ISupportInitialize).BeginInit()
        pnlJudulTabel.SuspendLayout()
        SuspendLayout()
        ' 
        ' tlpManajemen
        ' 
        tlpManajemen.BackColor = Color.FromArgb(CByte(241), CByte(245), CByte(249))
        tlpManajemen.ColumnCount = 1
        tlpManajemen.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlpManajemen.Controls.Add(pnlKartuFilter, 0, 0)
        tlpManajemen.Controls.Add(pnlKartuTabel, 0, 1)
        tlpManajemen.Dock = DockStyle.Fill
        tlpManajemen.Location = New Point(0, 0)
        tlpManajemen.Margin = New Padding(0)
        tlpManajemen.Name = "tlpManajemen"
        tlpManajemen.RowCount = 2
        tlpManajemen.RowStyles.Add(New RowStyle(SizeType.Absolute, 80F))
        tlpManajemen.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlpManajemen.Size = New Size(1040, 620)
        tlpManajemen.TabIndex = 0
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
        tlpKartuFilter.ColumnCount = 7
        tlpKartuFilter.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlpKartuFilter.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 170F))
        tlpKartuFilter.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 100F))
        tlpKartuFilter.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 10F))
        tlpKartuFilter.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 165F))
        tlpKartuFilter.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 16F))
        tlpKartuFilter.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 110F))
        tlpKartuFilter.Controls.Add(txtCari, 0, 0)
        tlpKartuFilter.Controls.Add(cboFilterStatus, 1, 0)
        tlpKartuFilter.Controls.Add(btnCari, 2, 0)
        tlpKartuFilter.Controls.Add(btnRefresh, 4, 0)
        tlpKartuFilter.Controls.Add(lblJumlahLaporan, 6, 0)
        tlpKartuFilter.Dock = DockStyle.Fill
        tlpKartuFilter.Location = New Point(18, 14)
        tlpKartuFilter.Margin = New Padding(0)
        tlpKartuFilter.Name = "tlpKartuFilter"
        tlpKartuFilter.RowCount = 1
        tlpKartuFilter.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlpKartuFilter.Size = New Size(1004, 36)
        tlpKartuFilter.TabIndex = 0
        ' 
        ' txtCari
        ' 
        txtCari.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        txtCari.BorderStyle = BorderStyle.FixedSingle
        txtCari.Font = New Font("Segoe UI", 10F)
        txtCari.Location = New Point(0, 1)
        txtCari.Margin = New Padding(0, 0, 10, 0)
        txtCari.Name = "txtCari"
        txtCari.PlaceholderText = "Cari kode laporan, nama pelapor, fasilitas, unit, atau ruangan..."
        txtCari.Size = New Size(484, 34)
        txtCari.TabIndex = 0
        ' 
        ' cboFilterStatus
        ' 
        cboFilterStatus.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        cboFilterStatus.DropDownStyle = ComboBoxStyle.DropDownList
        cboFilterStatus.FlatStyle = FlatStyle.System
        cboFilterStatus.Font = New Font("Segoe UI", 10F)
        cboFilterStatus.FormattingEnabled = True
        cboFilterStatus.Location = New Point(494, 1)
        cboFilterStatus.Margin = New Padding(0, 0, 10, 0)
        cboFilterStatus.Name = "cboFilterStatus"
        cboFilterStatus.Size = New Size(160, 36)
        cboFilterStatus.TabIndex = 1
        ' 
        ' btnCari
        ' 
        btnCari.Dock = DockStyle.Fill
        btnCari.Location = New Point(664, 0)
        btnCari.Margin = New Padding(0)
        btnCari.Name = "btnCari"
        btnCari.Size = New Size(92, 36)
        btnCari.TabIndex = 2
        btnCari.Tag = "utama"
        btnCari.Text = "Cari"
        btnCari.UseVisualStyleBackColor = True
        ' 
        ' btnRefresh
        ' 
        btnRefresh.Dock = DockStyle.Fill
        btnRefresh.Location = New Point(774, 0)
        btnRefresh.Margin = New Padding(0)
        btnRefresh.Name = "btnRefresh"
        btnRefresh.Size = New Size(165, 36)
        btnRefresh.TabIndex = 3
        btnRefresh.Tag = "sekunder"
        btnRefresh.Text = "Muat Ulang"
        btnRefresh.UseVisualStyleBackColor = True
        ' 
        ' lblJumlahLaporan
        ' 
        lblJumlahLaporan.Anchor = AnchorStyles.Right
        lblJumlahLaporan.AutoSize = True
        lblJumlahLaporan.Font = New Font("Segoe UI", 9.25F)
        lblJumlahLaporan.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        lblJumlahLaporan.Location = New Point(920, 5)
        lblJumlahLaporan.Margin = New Padding(0)
        lblJumlahLaporan.Name = "lblJumlahLaporan"
        lblJumlahLaporan.Size = New Size(92, 25)
        lblJumlahLaporan.TabIndex = 4
        lblJumlahLaporan.Text = "0 laporan"
        ' 
        ' pnlKartuTabel
        ' 
        pnlKartuTabel.BackColor = Color.White
        pnlKartuTabel.Controls.Add(dgvLaporan)
        pnlKartuTabel.Controls.Add(pnlJarakTabel)
        pnlKartuTabel.Controls.Add(pnlJudulTabel)
        pnlKartuTabel.Controls.Add(lblPetunjuk)
        pnlKartuTabel.Dock = DockStyle.Fill
        pnlKartuTabel.Location = New Point(0, 80)
        pnlKartuTabel.Margin = New Padding(0)
        pnlKartuTabel.Name = "pnlKartuTabel"
        pnlKartuTabel.Padding = New Padding(20, 14, 20, 10)
        pnlKartuTabel.Size = New Size(1040, 540)
        pnlKartuTabel.TabIndex = 1
        ' 
        ' dgvLaporan
        ' 
        ' Kolom tabel dgvLaporan
        dgvLaporan.Columns.AddRange(New DataGridViewColumn() {colId, colKode, colTanggal, colPelapor, colLokasi, colUnit, colRuangan, colFasilitas, colPrioritas, colStatus, colTeknisi})
        colId.DataPropertyName = "id"
        colId.HeaderText = "ID"
        colId.Name = "colId"
        colId.ReadOnly = True
        colId.Visible = False
        colKode.DataPropertyName = "kode_laporan"
        colKode.HeaderText = "Kode Laporan"
        colKode.Name = "colKode"
        colKode.ReadOnly = True
        colTanggal.DataPropertyName = "tanggal_laporan"
        colTanggal.HeaderText = "Tanggal"
        colTanggal.Name = "colTanggal"
        colTanggal.ReadOnly = True
        colTanggal.DefaultCellStyle.Format = "dd MMM yyyy"
        colTanggal.DefaultCellStyle.NullValue = "-"
        colPelapor.DataPropertyName = "pelapor"
        colPelapor.HeaderText = "Pelapor"
        colPelapor.Name = "colPelapor"
        colPelapor.ReadOnly = True
        colLokasi.DataPropertyName = "tempat"
        colLokasi.HeaderText = "Lokasi"
        colLokasi.Name = "colLokasi"
        colLokasi.ReadOnly = True
        colUnit.DataPropertyName = "unit"
        colUnit.HeaderText = "Unit"
        colUnit.Name = "colUnit"
        colUnit.Visible = False
        colUnit.ReadOnly = True
        colRuangan.DataPropertyName = "ruangan"
        colRuangan.HeaderText = "Ruangan"
        colRuangan.Name = "colRuangan"
        colRuangan.Visible = False
        colRuangan.ReadOnly = True
        colFasilitas.DataPropertyName = "fasilitas"
        colFasilitas.HeaderText = "Fasilitas"
        colFasilitas.Name = "colFasilitas"
        colFasilitas.ReadOnly = True
        colPrioritas.DataPropertyName = "prioritas"
        colPrioritas.HeaderText = "Prioritas"
        colPrioritas.Name = "colPrioritas"
        colPrioritas.ReadOnly = True
        colStatus.DataPropertyName = "status"
        colStatus.HeaderText = "Status"
        colStatus.Name = "colStatus"
        colStatus.ReadOnly = True
        colTeknisi.DataPropertyName = "teknisi"
        colTeknisi.HeaderText = "Teknisi"
        colTeknisi.Name = "colTeknisi"
        colTeknisi.ReadOnly = True
        dgvLaporan.AllowUserToAddRows = False
        dgvLaporan.AllowUserToDeleteRows = False
        dgvLaporan.BackgroundColor = Color.White
        dgvLaporan.BorderStyle = BorderStyle.None
        dgvLaporan.ColumnHeadersHeight = 34
        dgvLaporan.Cursor = Cursors.Hand
        dgvLaporan.Dock = DockStyle.Fill
        dgvLaporan.Location = New Point(20, 56)
        dgvLaporan.MultiSelect = False
        dgvLaporan.Name = "dgvLaporan"
        dgvLaporan.ReadOnly = True
        dgvLaporan.RowHeadersVisible = False
        dgvLaporan.RowHeadersWidth = 62
        dgvLaporan.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvLaporan.Size = New Size(1000, 448)
        dgvLaporan.TabIndex = 0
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
        lblJudulTabel.Text = "Daftar Laporan"
        lblJudulTabel.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblPetunjuk
        ' 
        lblPetunjuk.Dock = DockStyle.Bottom
        lblPetunjuk.Font = New Font("Segoe UI", 8.75F)
        lblPetunjuk.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        lblPetunjuk.Location = New Point(20, 504)
        lblPetunjuk.Margin = New Padding(0)
        lblPetunjuk.Name = "lblPetunjuk"
        lblPetunjuk.Size = New Size(1000, 26)
        lblPetunjuk.TabIndex = 3
        lblPetunjuk.Text = "Klik salah satu laporan untuk membuka informasi lengkap dan Tindakan Admin."
        lblPetunjuk.TextAlign = ContentAlignment.BottomLeft
        ' 
        ' FrmManajemenLaporanAdmin
        ' 
        AutoScaleDimensions = New SizeF(144F, 144F)
        AutoScaleMode = AutoScaleMode.Dpi
        BackColor = Color.FromArgb(CByte(241), CByte(245), CByte(249))
        ClientSize = New Size(1040, 620)
        Controls.Add(tlpManajemen)
        Font = New Font("Segoe UI", 9.75F)
        FormBorderStyle = FormBorderStyle.None
        Name = "FrmManajemenLaporanAdmin"
        Text = "Manajemen Laporan"
        tlpManajemen.ResumeLayout(False)
        pnlKartuFilter.ResumeLayout(False)
        tlpKartuFilter.ResumeLayout(False)
        tlpKartuFilter.PerformLayout()
        pnlKartuTabel.ResumeLayout(False)
        CType(dgvLaporan, ISupportInitialize).EndInit()
        pnlJudulTabel.ResumeLayout(False)
        ResumeLayout(False)
    End Sub
End Class
