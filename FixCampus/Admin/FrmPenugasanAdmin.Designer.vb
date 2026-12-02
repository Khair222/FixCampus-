Option Strict On
Option Explicit On

Imports System.ComponentModel
Imports System.Drawing
Imports System.Windows.Forms

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmPenugasanAdmin
    Inherits Form

    Private components As IContainer
    Friend WithEvents tlpPenugasan As TableLayoutPanel
    Friend WithEvents pnlKartuTabel As PanelKartu
    Friend WithEvents tlpTabel As TableLayoutPanel
    Friend WithEvents lblJudulTabel As Label
    Friend WithEvents btnRefresh As Button
    Friend WithEvents dgvLaporanTerverifikasi As DataGridView
    Friend WithEvents colId As DataGridViewTextBoxColumn
    Friend WithEvents colKode As DataGridViewTextBoxColumn
    Friend WithEvents colTanggal As DataGridViewTextBoxColumn
    Friend WithEvents colFasilitas As DataGridViewTextBoxColumn
    Friend WithEvents colTempat As DataGridViewTextBoxColumn
    Friend WithEvents colPrioritas As DataGridViewTextBoxColumn
    Friend WithEvents lblKodeTerpilih As Label
    Friend WithEvents lblRingkasanTerpilih As Label
    Friend WithEvents btnTugaskan As Button
    Friend WithEvents lblPetunjuk As Label

    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then components.Dispose()
        MyBase.Dispose(disposing)
    End Sub

    Private Sub InitializeComponent()
        components = New Container()
        tlpPenugasan = New TableLayoutPanel()
        pnlKartuTabel = New PanelKartu()
        tlpTabel = New TableLayoutPanel()
        lblJudulTabel = New Label()
        btnRefresh = New Button()
        dgvLaporanTerverifikasi = New DataGridView()
        colId = New DataGridViewTextBoxColumn()
        colKode = New DataGridViewTextBoxColumn()
        colTanggal = New DataGridViewTextBoxColumn()
        colFasilitas = New DataGridViewTextBoxColumn()
        colTempat = New DataGridViewTextBoxColumn()
        colPrioritas = New DataGridViewTextBoxColumn()
        lblKodeTerpilih = New Label()
        lblRingkasanTerpilih = New Label()
        btnTugaskan = New Button()
        lblPetunjuk = New Label()

        tlpPenugasan.SuspendLayout()
        pnlKartuTabel.SuspendLayout()
        tlpTabel.SuspendLayout()
        CType(dgvLaporanTerverifikasi, ISupportInitialize).BeginInit()
        SuspendLayout()
        '
        ' tlpPenugasan
        '
        tlpPenugasan.ColumnCount = 1
        tlpPenugasan.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        tlpPenugasan.Controls.Add(pnlKartuTabel, 0, 0)
        tlpPenugasan.Dock = DockStyle.Fill
        tlpPenugasan.Margin = New Padding(0)
        tlpPenugasan.Name = "tlpPenugasan"
        tlpPenugasan.RowCount = 1
        tlpPenugasan.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        tlpPenugasan.TabIndex = 0
        '
        ' pnlKartuTabel
        '
        pnlKartuTabel.Controls.Add(tlpTabel)
        pnlKartuTabel.Dock = DockStyle.Fill
        pnlKartuTabel.Margin = New Padding(0)
        pnlKartuTabel.Name = "pnlKartuTabel"
        pnlKartuTabel.Padding = New Padding(26, 22, 26, 20)
        pnlKartuTabel.TabIndex = 0
        '
        ' tlpTabel
        '
        tlpTabel.ColumnCount = 2
        tlpTabel.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        tlpTabel.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        tlpTabel.Controls.Add(lblJudulTabel, 0, 0)
        tlpTabel.Controls.Add(btnRefresh, 1, 0)
        tlpTabel.Controls.Add(dgvLaporanTerverifikasi, 0, 1)
        tlpTabel.Controls.Add(lblKodeTerpilih, 0, 2)
        tlpTabel.Controls.Add(lblRingkasanTerpilih, 0, 3)
        tlpTabel.Controls.Add(btnTugaskan, 1, 2)
        tlpTabel.Controls.Add(lblPetunjuk, 0, 4)
        tlpTabel.Dock = DockStyle.Fill
        tlpTabel.Margin = New Padding(0)
        tlpTabel.Name = "tlpTabel"
        tlpTabel.RowCount = 5
        tlpTabel.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpTabel.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        tlpTabel.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpTabel.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpTabel.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpTabel.SetColumnSpan(dgvLaporanTerverifikasi, 2)
        tlpTabel.SetColumnSpan(lblPetunjuk, 2)
        tlpTabel.TabIndex = 0
        '
        ' lblJudulTabel
        '
        lblJudulTabel.Anchor = AnchorStyles.Left
        lblJudulTabel.AutoSize = True
        lblJudulTabel.Font = New Font("Segoe UI Semibold", 14.0F)
        lblJudulTabel.ForeColor = Color.FromArgb(15, 23, 42)
        lblJudulTabel.Margin = New Padding(0, 0, 0, 4)
        lblJudulTabel.Name = "lblJudulTabel"
        lblJudulTabel.Text = "Laporan Siap Ditugaskan"
        '
        ' btnRefresh
        '
        btnRefresh.Anchor = AnchorStyles.Right
        btnRefresh.Margin = New Padding(12, 0, 0, 4)
        btnRefresh.Name = "btnRefresh"
        btnRefresh.Size = New Size(136, 42)
        btnRefresh.TabIndex = 1
        btnRefresh.Tag = "sekunder"
        btnRefresh.Text = "Muat Ulang"
        '
        ' dgvLaporanTerverifikasi
        '
        dgvLaporanTerverifikasi.AllowUserToAddRows = False
        dgvLaporanTerverifikasi.AllowUserToDeleteRows = False
        dgvLaporanTerverifikasi.AutoGenerateColumns = False
        dgvLaporanTerverifikasi.BackgroundColor = Color.White
        dgvLaporanTerverifikasi.BorderStyle = BorderStyle.None
        dgvLaporanTerverifikasi.Columns.AddRange(New DataGridViewColumn() {colId, colKode, colTanggal, colFasilitas, colTempat, colPrioritas})
        dgvLaporanTerverifikasi.Cursor = Cursors.Hand
        dgvLaporanTerverifikasi.Dock = DockStyle.Fill
        dgvLaporanTerverifikasi.Margin = New Padding(0, 18, 0, 18)
        dgvLaporanTerverifikasi.MultiSelect = False
        dgvLaporanTerverifikasi.Name = "dgvLaporanTerverifikasi"
        dgvLaporanTerverifikasi.ReadOnly = True
        dgvLaporanTerverifikasi.RowHeadersVisible = False
        dgvLaporanTerverifikasi.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvLaporanTerverifikasi.TabIndex = 0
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
        colKode.MinimumWidth = 155
        colKode.FillWeight = 145.0F
        '
        ' colTanggal
        '
        colTanggal.DataPropertyName = "tanggal_laporan"
        colTanggal.DefaultCellStyle.Format = "dd MMM yyyy"
        colTanggal.HeaderText = "Tanggal"
        colTanggal.Name = "colTanggal"
        colTanggal.ReadOnly = True
        colTanggal.MinimumWidth = 105
        colTanggal.FillWeight = 100.0F
        '
        ' colFasilitas
        '
        colFasilitas.DataPropertyName = "fasilitas"
        colFasilitas.HeaderText = "Fasilitas"
        colFasilitas.Name = "colFasilitas"
        colFasilitas.ReadOnly = True
        colFasilitas.MinimumWidth = 110
        colFasilitas.FillWeight = 110.0F
        '
        ' colTempat
        '
        colTempat.DataPropertyName = "tempat"
        colTempat.HeaderText = "Lokasi / Ruangan"
        colTempat.Name = "colTempat"
        colTempat.ReadOnly = True
        colTempat.MinimumWidth = 190
        colTempat.FillWeight = 180.0F
        '
        ' colPrioritas
        '
        colPrioritas.DataPropertyName = "prioritas"
        colPrioritas.HeaderText = "Prioritas"
        colPrioritas.Name = "colPrioritas"
        colPrioritas.ReadOnly = True
        colPrioritas.MinimumWidth = 105
        colPrioritas.FillWeight = 100.0F
        '
        ' lblKodeTerpilih
        '
        lblKodeTerpilih.AutoSize = True
        lblKodeTerpilih.Font = New Font("Segoe UI Semibold", 11.0F)
        lblKodeTerpilih.ForeColor = Color.FromArgb(15, 23, 42)
        lblKodeTerpilih.Margin = New Padding(0, 2, 0, 2)
        lblKodeTerpilih.Name = "lblKodeTerpilih"
        lblKodeTerpilih.Text = "Belum ada laporan dipilih"
        '
        ' lblRingkasanTerpilih
        '
        lblRingkasanTerpilih.AutoSize = True
        lblRingkasanTerpilih.Font = New Font("Segoe UI", 9.5F)
        lblRingkasanTerpilih.ForeColor = Color.FromArgb(100, 116, 139)
        lblRingkasanTerpilih.Margin = New Padding(0, 0, 0, 12)
        lblRingkasanTerpilih.Name = "lblRingkasanTerpilih"
        lblRingkasanTerpilih.Text = "Pilih salah satu laporan terverifikasi untuk membuat penugasan."
        '
        ' btnTugaskan
        '
        btnTugaskan.Anchor = AnchorStyles.Right
        btnTugaskan.Margin = New Padding(18, 0, 0, 8)
        btnTugaskan.Name = "btnTugaskan"
        btnTugaskan.Size = New Size(190, 46)
        btnTugaskan.TabIndex = 2
        btnTugaskan.Tag = "utama"
        btnTugaskan.Text = "Tugaskan Teknisi"
        btnTugaskan.Enabled = False
        '
        ' lblPetunjuk
        '
        lblPetunjuk.AutoSize = True
        lblPetunjuk.Font = New Font("Segoe UI", 9.5F)
        lblPetunjuk.ForeColor = Color.FromArgb(100, 116, 139)
        lblPetunjuk.Margin = New Padding(0, 2, 0, 0)
        lblPetunjuk.Name = "lblPetunjuk"
        lblPetunjuk.Text = "Hanya laporan berstatus Diverifikasi yang tampil di sini. Klik dua kali laporan atau pilih baris lalu tekan Tugaskan Teknisi."
        '
        ' FrmPenugasanAdmin
        '
        AutoScaleDimensions = New SizeF(96.0F, 96.0F)
        AutoScaleMode = AutoScaleMode.Dpi
        BackColor = Color.FromArgb(241, 245, 249)
        ClientSize = New Size(1100, 660)
        Controls.Add(tlpPenugasan)
        Font = New Font("Segoe UI", 10.5F)
        FormBorderStyle = FormBorderStyle.None
        Name = "FrmPenugasanAdmin"
        Text = "Penugasan Teknisi"
        tlpTabel.ResumeLayout(False)
        tlpTabel.PerformLayout()
        pnlKartuTabel.ResumeLayout(False)
        tlpPenugasan.ResumeLayout(False)
        CType(dgvLaporanTerverifikasi, ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub
End Class
