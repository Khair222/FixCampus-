Option Strict On
Option Explicit On

Imports System.ComponentModel
Imports System.Drawing
Imports System.Windows.Forms

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmRiwayatLaporanPelapor
    Inherits Form

    Private components As IContainer
    Friend WithEvents tlpRiwayat As TableLayoutPanel
    Friend WithEvents pnlKartuFilter As PanelKartu
    Friend WithEvents tlpFilter As TableLayoutPanel
    Friend WithEvents flpStatus As FlowLayoutPanel
    Friend WithEvents txtCari As TextBox
    Friend WithEvents btnCari As Button
    Friend WithEvents pnlKartuTabel As PanelKartu
    Friend WithEvents tlpTabel As TableLayoutPanel
    Friend WithEvents lblJudulTabel As Label
    Friend WithEvents lblJumlahLaporan As Label
    Friend WithEvents lblPetunjuk As Label
    Friend WithEvents pnlIsiTabel As Panel
    Friend WithEvents dgvRiwayatLaporan As DataGridView
    Friend WithEvents colId As DataGridViewTextBoxColumn
    Friend WithEvents colKode As DataGridViewTextBoxColumn
    Friend WithEvents colTanggal As DataGridViewTextBoxColumn
    Friend WithEvents colFasilitas As DataGridViewTextBoxColumn
    Friend WithEvents colTempat As DataGridViewTextBoxColumn
    Friend WithEvents colTeknisi As DataGridViewTextBoxColumn
    Friend WithEvents colStatus As DataGridViewTextBoxColumn
    Friend WithEvents colTeknisiId As DataGridViewTextBoxColumn
    Friend WithEvents lblKosong As Label
    Friend WithEvents lblInfoHapus As Label
    Friend WithEvents flpAksi As FlowLayoutPanel
    Friend WithEvents btnLihatDetail As Button
    Friend WithEvents btnHapusLaporan As Button
    Friend WithEvents errRiwayat As ErrorProvider

    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then components.Dispose()
        MyBase.Dispose(disposing)
    End Sub

    Private Sub InitializeComponent()
        components = New Container()
        tlpRiwayat = New TableLayoutPanel()
        pnlKartuFilter = New PanelKartu()
        tlpFilter = New TableLayoutPanel()
        flpStatus = New FlowLayoutPanel()
        txtCari = New TextBox()
        btnCari = New Button()
        pnlKartuTabel = New PanelKartu()
        tlpTabel = New TableLayoutPanel()
        lblJudulTabel = New Label()
        lblJumlahLaporan = New Label()
        lblPetunjuk = New Label()
        pnlIsiTabel = New Panel()
        dgvRiwayatLaporan = New DataGridView()
        colId = New DataGridViewTextBoxColumn()
        colKode = New DataGridViewTextBoxColumn()
        colTanggal = New DataGridViewTextBoxColumn()
        colFasilitas = New DataGridViewTextBoxColumn()
        colTempat = New DataGridViewTextBoxColumn()
        colTeknisi = New DataGridViewTextBoxColumn()
        colStatus = New DataGridViewTextBoxColumn()
        colTeknisiId = New DataGridViewTextBoxColumn()
        lblKosong = New Label()
        lblInfoHapus = New Label()
        flpAksi = New FlowLayoutPanel()
        btnLihatDetail = New Button()
        btnHapusLaporan = New Button()
        errRiwayat = New ErrorProvider(components)
        tlpRiwayat.SuspendLayout()
        pnlKartuFilter.SuspendLayout()
        tlpFilter.SuspendLayout()
        pnlKartuTabel.SuspendLayout()
        tlpTabel.SuspendLayout()
        pnlIsiTabel.SuspendLayout()
        CType(dgvRiwayatLaporan, ISupportInitialize).BeginInit()
        flpAksi.SuspendLayout()
        CType(errRiwayat, ISupportInitialize).BeginInit()
        SuspendLayout()
        '
        ' tlpRiwayat
        '
        tlpRiwayat.ColumnCount = 1
        tlpRiwayat.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        tlpRiwayat.Controls.Add(pnlKartuFilter, 0, 0)
        tlpRiwayat.Controls.Add(pnlKartuTabel, 0, 1)
        tlpRiwayat.Dock = DockStyle.Fill
        tlpRiwayat.Margin = New Padding(0)
        tlpRiwayat.Name = "tlpRiwayat"
        tlpRiwayat.RowCount = 2
        tlpRiwayat.RowStyles.Add(New RowStyle(SizeType.Absolute, 86.0F))
        tlpRiwayat.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        tlpRiwayat.Size = New Size(1100, 660)
        tlpRiwayat.TabIndex = 0
        '
        ' pnlKartuFilter
        '
        pnlKartuFilter.Controls.Add(tlpFilter)
        pnlKartuFilter.Dock = DockStyle.Fill
        pnlKartuFilter.Margin = New Padding(0, 0, 0, 16)
        pnlKartuFilter.Name = "pnlKartuFilter"
        pnlKartuFilter.Padding = New Padding(20, 13, 20, 13)
        pnlKartuFilter.TabIndex = 0
        '
        ' tlpFilter  (chip status | kotak cari | tombol cari)
        '
        tlpFilter.ColumnCount = 3
        tlpFilter.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        tlpFilter.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 210.0F))
        tlpFilter.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 90.0F))
        tlpFilter.Controls.Add(flpStatus, 0, 0)
        tlpFilter.Controls.Add(txtCari, 1, 0)
        tlpFilter.Controls.Add(btnCari, 2, 0)
        tlpFilter.Dock = DockStyle.Fill
        tlpFilter.Margin = New Padding(0)
        tlpFilter.Name = "tlpFilter"
        tlpFilter.RowCount = 1
        tlpFilter.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        tlpFilter.TabIndex = 0
        '
        ' flpStatus  (chip filter dibuat lewat kode)
        '
        flpStatus.Dock = DockStyle.Fill
        flpStatus.AutoScroll = True
        flpStatus.WrapContents = False
        flpStatus.FlowDirection = FlowDirection.LeftToRight
        flpStatus.Margin = New Padding(0)
        flpStatus.Name = "flpStatus"
        flpStatus.TabIndex = 0
        '
        ' txtCari
        '
        txtCari.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        txtCari.Font = New Font("Segoe UI", 11.0F)
        txtCari.Margin = New Padding(12, 0, 8, 0)
        txtCari.Name = "txtCari"
        txtCari.PlaceholderText = "Cari kode, fasilitas, ruangan..."
        txtCari.TabIndex = 1
        '
        ' btnCari
        '
        btnCari.Anchor = AnchorStyles.Left
        btnCari.Margin = New Padding(0)
        btnCari.Name = "btnCari"
        btnCari.Size = New Size(90, 40)
        btnCari.TabIndex = 2
        btnCari.Tag = "utama"
        btnCari.Text = "Cari"
        '
        ' pnlKartuTabel
        '
        pnlKartuTabel.Controls.Add(tlpTabel)
        pnlKartuTabel.Dock = DockStyle.Fill
        pnlKartuTabel.Margin = New Padding(0)
        pnlKartuTabel.Name = "pnlKartuTabel"
        pnlKartuTabel.Padding = New Padding(24, 20, 24, 18)
        pnlKartuTabel.TabIndex = 1
        '
        ' tlpTabel
        '
        tlpTabel.ColumnCount = 2
        tlpTabel.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        tlpTabel.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        tlpTabel.Controls.Add(lblJudulTabel, 0, 0)
        tlpTabel.Controls.Add(lblJumlahLaporan, 1, 0)
        tlpTabel.Controls.Add(lblPetunjuk, 0, 1)
        tlpTabel.Controls.Add(pnlIsiTabel, 0, 2)
        tlpTabel.Controls.Add(lblInfoHapus, 0, 3)
        tlpTabel.Controls.Add(flpAksi, 1, 3)
        tlpTabel.Dock = DockStyle.Fill
        tlpTabel.Margin = New Padding(0)
        tlpTabel.Name = "tlpTabel"
        tlpTabel.RowCount = 4
        tlpTabel.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpTabel.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpTabel.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        tlpTabel.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpTabel.SetColumnSpan(lblPetunjuk, 2)
        tlpTabel.SetColumnSpan(pnlIsiTabel, 2)
        tlpTabel.TabIndex = 0
        '
        ' lblJudulTabel
        '
        lblJudulTabel.AutoSize = True
        lblJudulTabel.Font = New Font("Segoe UI Semibold", 13.0F)
        lblJudulTabel.ForeColor = Color.FromArgb(15, 23, 42)
        lblJudulTabel.Margin = New Padding(0)
        lblJudulTabel.Name = "lblJudulTabel"
        lblJudulTabel.Text = "Laporan Saya"
        '
        ' lblJumlahLaporan
        '
        lblJumlahLaporan.Anchor = AnchorStyles.Right
        lblJumlahLaporan.AutoSize = True
        lblJumlahLaporan.Font = New Font("Segoe UI Semibold", 10.0F)
        lblJumlahLaporan.ForeColor = Color.FromArgb(100, 116, 139)
        lblJumlahLaporan.Margin = New Padding(12, 0, 0, 0)
        lblJumlahLaporan.Name = "lblJumlahLaporan"
        lblJumlahLaporan.Text = "0 laporan"
        '
        ' lblPetunjuk
        '
        lblPetunjuk.AutoSize = True
        lblPetunjuk.Font = New Font("Segoe UI", 9.75F)
        lblPetunjuk.ForeColor = Color.FromArgb(100, 116, 139)
        lblPetunjuk.Margin = New Padding(0, 4, 0, 12)
        lblPetunjuk.Name = "lblPetunjuk"
        lblPetunjuk.Text = "Klik dua kali pada laporan untuk melihat detail lengkap, foto, dan riwayat statusnya."
        '
        ' pnlIsiTabel  (tabel + pesan kosong)
        '
        pnlIsiTabel.Controls.Add(dgvRiwayatLaporan)
        pnlIsiTabel.Controls.Add(lblKosong)
        pnlIsiTabel.Dock = DockStyle.Fill
        pnlIsiTabel.Margin = New Padding(0, 0, 0, 12)
        pnlIsiTabel.Name = "pnlIsiTabel"
        '
        ' dgvRiwayatLaporan
        '
        dgvRiwayatLaporan.AllowUserToAddRows = False
        dgvRiwayatLaporan.AllowUserToDeleteRows = False
        dgvRiwayatLaporan.AutoGenerateColumns = False
        dgvRiwayatLaporan.BackgroundColor = Color.White
        dgvRiwayatLaporan.BorderStyle = BorderStyle.None
        dgvRiwayatLaporan.Columns.AddRange(New DataGridViewColumn() {colId, colKode, colTanggal, colFasilitas, colTempat, colTeknisi, colStatus, colTeknisiId})
        dgvRiwayatLaporan.Cursor = Cursors.Hand
        dgvRiwayatLaporan.Dock = DockStyle.Fill
        dgvRiwayatLaporan.MultiSelect = False
        dgvRiwayatLaporan.Name = "dgvRiwayatLaporan"
        dgvRiwayatLaporan.ReadOnly = True
        dgvRiwayatLaporan.RowHeadersVisible = False
        dgvRiwayatLaporan.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvRiwayatLaporan.TabIndex = 0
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
        colTanggal.DataPropertyName = "tanggal_laporan"
        colTanggal.DefaultCellStyle.Format = "dd MMM yyyy"
        colTanggal.HeaderText = "Tanggal"
        colTanggal.Name = "colTanggal"
        colTanggal.ReadOnly = True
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
        ' colTeknisi
        '
        colTeknisi.DataPropertyName = "teknisi"
        colTeknisi.HeaderText = "Teknisi"
        colTeknisi.Name = "colTeknisi"
        colTeknisi.ReadOnly = True
        '
        ' colStatus
        '
        colStatus.DataPropertyName = "status"
        colStatus.HeaderText = "Status"
        colStatus.Name = "colStatus"
        colStatus.ReadOnly = True
        '
        ' colTeknisiId
        '
        colTeknisiId.DataPropertyName = "teknisi_id"
        colTeknisiId.HeaderText = "Teknisi ID"
        colTeknisiId.Name = "colTeknisiId"
        colTeknisiId.ReadOnly = True
        colTeknisiId.Visible = False
        '
        ' lblKosong
        '
        lblKosong.BackColor = Color.White
        lblKosong.Dock = DockStyle.Fill
        lblKosong.Font = New Font("Segoe UI", 11.0F)
        lblKosong.ForeColor = Color.FromArgb(100, 116, 139)
        lblKosong.Name = "lblKosong"
        lblKosong.Text = "Belum ada laporan."
        lblKosong.TextAlign = ContentAlignment.MiddleCenter
        lblKosong.Visible = False
        '
        ' lblInfoHapus
        '
        lblInfoHapus.Anchor = AnchorStyles.Left
        lblInfoHapus.AutoSize = True
        lblInfoHapus.Font = New Font("Segoe UI", 9.5F)
        lblInfoHapus.ForeColor = Color.FromArgb(100, 116, 139)
        lblInfoHapus.Margin = New Padding(0)
        lblInfoHapus.Name = "lblInfoHapus"
        lblInfoHapus.Text = "Laporan hanya bisa dihapus selama masih berstatus Menunggu."
        '
        ' flpAksi
        '
        flpAksi.AutoSize = True
        flpAksi.AutoSizeMode = AutoSizeMode.GrowAndShrink
        flpAksi.Controls.Add(btnHapusLaporan)
        flpAksi.Controls.Add(btnLihatDetail)
        flpAksi.Margin = New Padding(12, 0, 0, 0)
        flpAksi.Name = "flpAksi"
        flpAksi.WrapContents = False
        '
        ' btnHapusLaporan
        '
        btnHapusLaporan.Margin = New Padding(0, 0, 10, 0)
        btnHapusLaporan.Name = "btnHapusLaporan"
        btnHapusLaporan.Size = New Size(150, 44)
        btnHapusLaporan.TabIndex = 1
        btnHapusLaporan.Tag = "bahayalembut"
        btnHapusLaporan.Text = "Hapus Laporan"
        '
        ' btnLihatDetail
        '
        btnLihatDetail.Margin = New Padding(0)
        btnLihatDetail.Name = "btnLihatDetail"
        btnLihatDetail.Size = New Size(170, 44)
        btnLihatDetail.TabIndex = 2
        btnLihatDetail.Tag = "utama"
        btnLihatDetail.Text = "Lihat Detail  >"
        '
        ' errRiwayat
        '
        errRiwayat.ContainerControl = Me
        '
        ' FrmRiwayatLaporanPelapor
        '
        AutoScaleDimensions = New SizeF(96.0F, 96.0F)
        AutoScaleMode = AutoScaleMode.Dpi
        BackColor = Color.FromArgb(241, 245, 249)
        ClientSize = New Size(1100, 660)
        Controls.Add(tlpRiwayat)
        Font = New Font("Segoe UI", 10.5F)
        FormBorderStyle = FormBorderStyle.None
        Name = "FrmRiwayatLaporanPelapor"
        Text = "Riwayat Laporan"
        flpAksi.ResumeLayout(False)
        CType(dgvRiwayatLaporan, ISupportInitialize).EndInit()
        pnlIsiTabel.ResumeLayout(False)
        tlpTabel.ResumeLayout(False)
        tlpTabel.PerformLayout()
        pnlKartuTabel.ResumeLayout(False)
        tlpFilter.ResumeLayout(False)
        tlpFilter.PerformLayout()
        pnlKartuFilter.ResumeLayout(False)
        pnlKartuFilter.PerformLayout()
        tlpRiwayat.ResumeLayout(False)
        tlpRiwayat.PerformLayout()
        CType(errRiwayat, ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub
End Class
