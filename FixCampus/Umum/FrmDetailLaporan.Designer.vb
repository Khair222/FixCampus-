Option Strict On
Option Explicit On

Imports System.ComponentModel
Imports System.Drawing
Imports System.Windows.Forms

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmDetailLaporan
    Inherits Form

    Private components As IContainer
    Friend WithEvents tlpIsi As TableLayoutPanel
    Friend WithEvents pnlInfo As PanelScrollHalus
    Friend WithEvents tlpInfo As TableLayoutPanel
    Friend WithEvents lblInfoJudul As Label
    Friend WithEvents lblPelaporJudul As Label
    Friend WithEvents lblPelapor As Label
    Friend WithEvents lblLokasiGedungJudul As Label
    Friend WithEvents lblLokasiGedung As Label
    Friend WithEvents lblUnitJudul As Label
    Friend WithEvents lblUnit As Label
    Friend WithEvents lblRuanganJudul As Label
    Friend WithEvents lblRuangan As Label
    Friend WithEvents lblFasilitasJudul As Label
    Friend WithEvents lblFasilitas As Label
    Friend WithEvents lblLokasiJudul As Label
    Friend WithEvents lblLokasi As Label
    Friend WithEvents lblTeknisiJudul As Label
    Friend WithEvents lblTeknisi As Label
    Friend WithEvents lblTargetJudul As Label
    Friend WithEvents lblTarget As Label
    Friend WithEvents lblCatatanAdminJudul As Label
    Friend WithEvents lblCatatanAdmin As Label
    Friend WithEvents lblAlasanJudul As Label
    Friend WithEvents lblAlasan As Label
    Friend WithEvents lblDeskripsiJudul As Label
    Friend WithEvents txtDeskripsi As TextBox
    Friend WithEvents lblFotoKerusakanJudul As Label
    Friend WithEvents picFotoKerusakan As PictureBox
    Friend WithEvents lblFotoKerusakanInfo As Label
    Friend WithEvents lblHasilJudul As Label
    Friend WithEvents txtCatatanPerbaikan As TextBox
    Friend WithEvents picFoto As PictureBox
    Friend WithEvents lblFotoInfo As Label
    Friend WithEvents tlpKanan As TableLayoutPanel
    Friend WithEvents pnlRiwayat As PanelKartu
    Friend WithEvents dgvRiwayat As DataGridView
    Friend WithEvents colRiwayatStatus As DataGridViewTextBoxColumn
    Friend WithEvents colRiwayatKeterangan As DataGridViewTextBoxColumn
    Friend WithEvents colRiwayatOleh As DataGridViewTextBoxColumn
    Friend WithEvents colRiwayatWaktu As DataGridViewTextBoxColumn
    Friend WithEvents pnlJarakRiwayat As Panel
    Friend WithEvents lblRiwayatJudul As Label
    Friend WithEvents pnlTindakan As PanelKartu
    Friend WithEvents tlpTindakan As TableLayoutPanel
    Friend WithEvents lblTindakanJudul As Label
    Friend WithEvents lblTindakanInfo As Label
    Friend WithEvents lblPrioritasJudul As Label
    Friend WithEvents cboPrioritas As ComboBox
    Friend WithEvents btnSimpanPrioritas As Button
    Friend WithEvents btnVerifikasi As Button
    Friend WithEvents lblAlasanTolakJudul As Label
    Friend WithEvents txtAlasanPenolakan As TextBox
    Friend WithEvents btnTolak As Button
    Friend WithEvents pnlBawah As Panel
    Friend WithEvents btnTutup As Button
    Friend WithEvents lblInfoBawah As Label
    Friend WithEvents pnlGarisBawah As Panel
    Friend WithEvents pnlJudul As Panel
    Friend WithEvents lblKode As Label
    Friend WithEvents lblTanggal As Label
    Friend WithEvents lblPrioritas As Label
    Friend WithEvents lblStatus As Label
    Friend WithEvents pnlGarisJudul As Panel

    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then components.Dispose()
        MyBase.Dispose(disposing)
    End Sub

    Private Sub InitializeComponent()
        components = New Container()
        Dim gayaColRiwayatWaktu As DataGridViewCellStyle = New DataGridViewCellStyle()
        tlpIsi = New TableLayoutPanel()
        pnlInfo = New PanelScrollHalus()
        tlpInfo = New TableLayoutPanel()
        lblInfoJudul = New Label()
        lblPelaporJudul = New Label()
        lblPelapor = New Label()
        lblLokasiGedungJudul = New Label()
        lblLokasiGedung = New Label()
        lblUnitJudul = New Label()
        lblUnit = New Label()
        lblRuanganJudul = New Label()
        lblRuangan = New Label()
        lblFasilitasJudul = New Label()
        lblFasilitas = New Label()
        lblLokasiJudul = New Label()
        lblLokasi = New Label()
        lblTeknisiJudul = New Label()
        lblTeknisi = New Label()
        lblTargetJudul = New Label()
        lblTarget = New Label()
        lblCatatanAdminJudul = New Label()
        lblCatatanAdmin = New Label()
        lblAlasanJudul = New Label()
        lblAlasan = New Label()
        lblDeskripsiJudul = New Label()
        txtDeskripsi = New TextBox()
        lblFotoKerusakanJudul = New Label()
        picFotoKerusakan = New PictureBox()
        lblFotoKerusakanInfo = New Label()
        lblHasilJudul = New Label()
        txtCatatanPerbaikan = New TextBox()
        picFoto = New PictureBox()
        lblFotoInfo = New Label()
        tlpKanan = New TableLayoutPanel()
        pnlRiwayat = New PanelKartu()
        dgvRiwayat = New DataGridView()
        colRiwayatStatus = New DataGridViewTextBoxColumn()
        colRiwayatKeterangan = New DataGridViewTextBoxColumn()
        colRiwayatOleh = New DataGridViewTextBoxColumn()
        colRiwayatWaktu = New DataGridViewTextBoxColumn()
        pnlJarakRiwayat = New Panel()
        lblRiwayatJudul = New Label()
        pnlTindakan = New PanelKartu()
        tlpTindakan = New TableLayoutPanel()
        lblTindakanJudul = New Label()
        lblTindakanInfo = New Label()
        lblPrioritasJudul = New Label()
        cboPrioritas = New ComboBox()
        btnSimpanPrioritas = New Button()
        btnVerifikasi = New Button()
        lblAlasanTolakJudul = New Label()
        txtAlasanPenolakan = New TextBox()
        btnTolak = New Button()
        pnlBawah = New Panel()
        btnTutup = New Button()
        lblInfoBawah = New Label()
        pnlGarisBawah = New Panel()
        pnlJudul = New Panel()
        lblKode = New Label()
        lblTanggal = New Label()
        lblPrioritas = New Label()
        lblStatus = New Label()
        pnlGarisJudul = New Panel()
        tlpIsi.SuspendLayout()
        pnlInfo.SuspendLayout()
        tlpInfo.SuspendLayout()
        CType(picFoto, ISupportInitialize).BeginInit()
        CType(picFotoKerusakan, ISupportInitialize).BeginInit()
        tlpKanan.SuspendLayout()
        pnlRiwayat.SuspendLayout()
        CType(dgvRiwayat, ISupportInitialize).BeginInit()
        pnlTindakan.SuspendLayout()
        tlpTindakan.SuspendLayout()
        pnlBawah.SuspendLayout()
        pnlJudul.SuspendLayout()
        SuspendLayout()
        '
        ' tlpIsi
        '
        tlpIsi.ColumnCount = 2
        tlpIsi.RowCount = 1
        tlpIsi.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 52.0F))
        tlpIsi.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 48.0F))
        tlpIsi.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        tlpIsi.Controls.Add(pnlInfo, 0, 0)
        tlpIsi.Controls.Add(tlpKanan, 1, 0)
        tlpIsi.BackColor = Color.FromArgb(241, 245, 249)
        tlpIsi.Dock = DockStyle.Fill
        tlpIsi.Margin = New Padding(0)
        tlpIsi.Name = "tlpIsi"
        tlpIsi.Padding = New Padding(20, 18, 20, 18)
        '
        ' pnlInfo
        '
        pnlInfo.Controls.Add(tlpInfo)
        pnlInfo.AutoScroll = True
        pnlInfo.BackColor = Color.White
        pnlInfo.BorderStyle = BorderStyle.FixedSingle
        pnlInfo.Dock = DockStyle.Fill
        pnlInfo.Margin = New Padding(0, 0, 8, 0)
        pnlInfo.Name = "pnlInfo"
        pnlInfo.Padding = New Padding(22, 18, 22, 18)
        '
        ' tlpInfo
        '
        tlpInfo.ColumnCount = 2
        tlpInfo.RowCount = 20
        tlpInfo.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 145.0F))
        tlpInfo.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        tlpInfo.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpInfo.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpInfo.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpInfo.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpInfo.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpInfo.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpInfo.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpInfo.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpInfo.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpInfo.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpInfo.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpInfo.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpInfo.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpInfo.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpInfo.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpInfo.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpInfo.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpInfo.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpInfo.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpInfo.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpInfo.Controls.Add(lblInfoJudul, 0, 0)
        tlpInfo.Controls.Add(lblPelaporJudul, 0, 1)
        tlpInfo.Controls.Add(lblPelapor, 1, 1)
        tlpInfo.Controls.Add(lblLokasiGedungJudul, 0, 2)
        tlpInfo.Controls.Add(lblLokasiGedung, 1, 2)
        tlpInfo.Controls.Add(lblUnitJudul, 0, 3)
        tlpInfo.Controls.Add(lblUnit, 1, 3)
        tlpInfo.Controls.Add(lblRuanganJudul, 0, 4)
        tlpInfo.Controls.Add(lblRuangan, 1, 4)
        tlpInfo.Controls.Add(lblFasilitasJudul, 0, 5)
        tlpInfo.Controls.Add(lblFasilitas, 1, 5)
        tlpInfo.Controls.Add(lblLokasiJudul, 0, 6)
        tlpInfo.Controls.Add(lblLokasi, 1, 6)
        tlpInfo.Controls.Add(lblTeknisiJudul, 0, 7)
        tlpInfo.Controls.Add(lblTeknisi, 1, 7)
        tlpInfo.Controls.Add(lblTargetJudul, 0, 8)
        tlpInfo.Controls.Add(lblTarget, 1, 8)
        tlpInfo.Controls.Add(lblCatatanAdminJudul, 0, 9)
        tlpInfo.Controls.Add(lblCatatanAdmin, 1, 9)
        tlpInfo.Controls.Add(lblAlasanJudul, 0, 10)
        tlpInfo.Controls.Add(lblAlasan, 1, 10)
        tlpInfo.Controls.Add(lblDeskripsiJudul, 0, 11)
        tlpInfo.Controls.Add(txtDeskripsi, 0, 12)
        tlpInfo.Controls.Add(lblFotoKerusakanJudul, 0, 13)
        tlpInfo.Controls.Add(picFotoKerusakan, 0, 14)
        tlpInfo.Controls.Add(lblFotoKerusakanInfo, 0, 15)
        tlpInfo.Controls.Add(lblHasilJudul, 0, 16)
        tlpInfo.Controls.Add(txtCatatanPerbaikan, 0, 17)
        tlpInfo.Controls.Add(picFoto, 0, 18)
        tlpInfo.Controls.Add(lblFotoInfo, 0, 19)
        tlpInfo.SetColumnSpan(lblFotoKerusakanJudul, 2)
        tlpInfo.SetColumnSpan(picFotoKerusakan, 2)
        tlpInfo.SetColumnSpan(lblFotoKerusakanInfo, 2)
        tlpInfo.SetColumnSpan(lblInfoJudul, 2)
        tlpInfo.SetColumnSpan(lblDeskripsiJudul, 2)
        tlpInfo.SetColumnSpan(txtDeskripsi, 2)
        tlpInfo.SetColumnSpan(lblHasilJudul, 2)
        tlpInfo.SetColumnSpan(txtCatatanPerbaikan, 2)
        tlpInfo.SetColumnSpan(picFoto, 2)
        tlpInfo.SetColumnSpan(lblFotoInfo, 2)
        tlpInfo.AutoSize = True
        tlpInfo.AutoSizeMode = AutoSizeMode.GrowAndShrink
        tlpInfo.Dock = DockStyle.Top
        tlpInfo.Margin = New Padding(0)
        tlpInfo.Name = "tlpInfo"
        tlpInfo.Size = New Size(540, 600)
        '
        ' lblInfoJudul
        '
        lblInfoJudul.Anchor = AnchorStyles.Left
        lblInfoJudul.AutoSize = True
        lblInfoJudul.Font = New Font("Segoe UI Semibold", 12.0F)
        lblInfoJudul.ForeColor = Color.FromArgb(15, 23, 42)
        lblInfoJudul.Margin = New Padding(0, 0, 0, 8)
        lblInfoJudul.Name = "lblInfoJudul"
        lblInfoJudul.Text = "Informasi Laporan"
        '
        ' lblPelaporJudul
        '
        lblPelaporJudul.Anchor = AnchorStyles.Top Or AnchorStyles.Left
        lblPelaporJudul.AutoSize = True
        lblPelaporJudul.Font = New Font("Segoe UI", 9.25F)
        lblPelaporJudul.ForeColor = Color.FromArgb(100, 116, 139)
        lblPelaporJudul.Margin = New Padding(0, 5, 8, 5)
        lblPelaporJudul.Name = "lblPelaporJudul"
        lblPelaporJudul.Text = "Pelapor"
        '
        ' lblPelapor
        '
        lblPelapor.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        lblPelapor.AutoSize = True
        lblPelapor.Font = New Font("Segoe UI", 9.75F)
        lblPelapor.ForeColor = Color.FromArgb(15, 23, 42)
        lblPelapor.Margin = New Padding(0, 5, 0, 5)
        lblPelapor.Name = "lblPelapor"
        lblPelapor.Text = "-"
        '
        ' lblLokasiGedungJudul
        '
        lblLokasiGedungJudul.Anchor = AnchorStyles.Top Or AnchorStyles.Left
        lblLokasiGedungJudul.AutoSize = True
        lblLokasiGedungJudul.Font = New Font("Segoe UI", 9.25F)
        lblLokasiGedungJudul.ForeColor = Color.FromArgb(100, 116, 139)
        lblLokasiGedungJudul.Margin = New Padding(0, 5, 8, 5)
        lblLokasiGedungJudul.Name = "lblLokasiGedungJudul"
        lblLokasiGedungJudul.Text = "Lokasi"
        '
        ' lblLokasiGedung
        '
        lblLokasiGedung.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        lblLokasiGedung.AutoSize = True
        lblLokasiGedung.Font = New Font("Segoe UI", 9.75F)
        lblLokasiGedung.ForeColor = Color.FromArgb(15, 23, 42)
        lblLokasiGedung.Margin = New Padding(0, 5, 0, 5)
        lblLokasiGedung.Name = "lblLokasiGedung"
        lblLokasiGedung.Text = "-"
        '
        ' lblUnitJudul
        '
        lblUnitJudul.Anchor = AnchorStyles.Top Or AnchorStyles.Left
        lblUnitJudul.AutoSize = True
        lblUnitJudul.Font = New Font("Segoe UI", 9.25F)
        lblUnitJudul.ForeColor = Color.FromArgb(100, 116, 139)
        lblUnitJudul.Margin = New Padding(0, 5, 8, 5)
        lblUnitJudul.Name = "lblUnitJudul"
        lblUnitJudul.Text = "Unit"
        '
        ' lblUnit
        '
        lblUnit.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        lblUnit.AutoSize = True
        lblUnit.Font = New Font("Segoe UI", 9.75F)
        lblUnit.ForeColor = Color.FromArgb(15, 23, 42)
        lblUnit.Margin = New Padding(0, 5, 0, 5)
        lblUnit.Name = "lblUnit"
        lblUnit.Text = "-"
        '
        ' lblRuanganJudul
        '
        lblRuanganJudul.Anchor = AnchorStyles.Top Or AnchorStyles.Left
        lblRuanganJudul.AutoSize = True
        lblRuanganJudul.Font = New Font("Segoe UI", 9.25F)
        lblRuanganJudul.ForeColor = Color.FromArgb(100, 116, 139)
        lblRuanganJudul.Margin = New Padding(0, 5, 8, 5)
        lblRuanganJudul.Name = "lblRuanganJudul"
        lblRuanganJudul.Text = "Ruangan"
        '
        ' lblRuangan
        '
        lblRuangan.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        lblRuangan.AutoSize = True
        lblRuangan.Font = New Font("Segoe UI", 9.75F)
        lblRuangan.ForeColor = Color.FromArgb(15, 23, 42)
        lblRuangan.Margin = New Padding(0, 5, 0, 5)
        lblRuangan.Name = "lblRuangan"
        lblRuangan.Text = "-"
        '
        ' lblFasilitasJudul
        '
        lblFasilitasJudul.Anchor = AnchorStyles.Top Or AnchorStyles.Left
        lblFasilitasJudul.AutoSize = True
        lblFasilitasJudul.Font = New Font("Segoe UI", 9.25F)
        lblFasilitasJudul.ForeColor = Color.FromArgb(100, 116, 139)
        lblFasilitasJudul.Margin = New Padding(0, 5, 8, 5)
        lblFasilitasJudul.Name = "lblFasilitasJudul"
        lblFasilitasJudul.Text = "Fasilitas"
        '
        ' lblFasilitas
        '
        lblFasilitas.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        lblFasilitas.AutoSize = True
        lblFasilitas.Font = New Font("Segoe UI", 9.75F)
        lblFasilitas.ForeColor = Color.FromArgb(15, 23, 42)
        lblFasilitas.Margin = New Padding(0, 5, 0, 5)
        lblFasilitas.Name = "lblFasilitas"
        lblFasilitas.Text = "-"
        '
        ' lblLokasiJudul
        '
        lblLokasiJudul.Anchor = AnchorStyles.Top Or AnchorStyles.Left
        lblLokasiJudul.AutoSize = True
        lblLokasiJudul.Font = New Font("Segoe UI", 9.25F)
        lblLokasiJudul.ForeColor = Color.FromArgb(100, 116, 139)
        lblLokasiJudul.Margin = New Padding(0, 5, 8, 5)
        lblLokasiJudul.Name = "lblLokasiJudul"
        lblLokasiJudul.Text = "Detail Lokasi"
        '
        ' lblLokasi
        '
        lblLokasi.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        lblLokasi.AutoSize = True
        lblLokasi.Font = New Font("Segoe UI", 9.75F)
        lblLokasi.ForeColor = Color.FromArgb(15, 23, 42)
        lblLokasi.Margin = New Padding(0, 5, 0, 5)
        lblLokasi.Name = "lblLokasi"
        lblLokasi.Text = "-"
        '
        ' lblTeknisiJudul
        '
        lblTeknisiJudul.Anchor = AnchorStyles.Top Or AnchorStyles.Left
        lblTeknisiJudul.AutoSize = True
        lblTeknisiJudul.Font = New Font("Segoe UI", 9.25F)
        lblTeknisiJudul.ForeColor = Color.FromArgb(100, 116, 139)
        lblTeknisiJudul.Margin = New Padding(0, 5, 8, 5)
        lblTeknisiJudul.Name = "lblTeknisiJudul"
        lblTeknisiJudul.Text = "Teknisi"
        '
        ' lblTeknisi
        '
        lblTeknisi.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        lblTeknisi.AutoSize = True
        lblTeknisi.Font = New Font("Segoe UI", 9.75F)
        lblTeknisi.ForeColor = Color.FromArgb(15, 23, 42)
        lblTeknisi.Margin = New Padding(0, 5, 0, 5)
        lblTeknisi.Name = "lblTeknisi"
        lblTeknisi.Text = "-"
        '
        ' lblTargetJudul
        '
        lblTargetJudul.Anchor = AnchorStyles.Top Or AnchorStyles.Left
        lblTargetJudul.AutoSize = True
        lblTargetJudul.Font = New Font("Segoe UI", 9.25F)
        lblTargetJudul.ForeColor = Color.FromArgb(100, 116, 139)
        lblTargetJudul.Margin = New Padding(0, 5, 8, 5)
        lblTargetJudul.Name = "lblTargetJudul"
        lblTargetJudul.Text = "Target Selesai"
        '
        ' lblTarget
        '
        lblTarget.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        lblTarget.AutoSize = True
        lblTarget.Font = New Font("Segoe UI", 9.75F)
        lblTarget.ForeColor = Color.FromArgb(15, 23, 42)
        lblTarget.Margin = New Padding(0, 5, 0, 5)
        lblTarget.Name = "lblTarget"
        lblTarget.Text = "-"
        '
        ' lblCatatanAdminJudul
        '
        lblCatatanAdminJudul.Anchor = AnchorStyles.Top Or AnchorStyles.Left
        lblCatatanAdminJudul.AutoSize = True
        lblCatatanAdminJudul.Font = New Font("Segoe UI", 9.25F)
        lblCatatanAdminJudul.ForeColor = Color.FromArgb(100, 116, 139)
        lblCatatanAdminJudul.Margin = New Padding(0, 5, 8, 5)
        lblCatatanAdminJudul.Name = "lblCatatanAdminJudul"
        lblCatatanAdminJudul.Text = "Catatan Admin"
        '
        ' lblCatatanAdmin
        '
        lblCatatanAdmin.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        lblCatatanAdmin.AutoSize = True
        lblCatatanAdmin.Font = New Font("Segoe UI", 9.75F)
        lblCatatanAdmin.ForeColor = Color.FromArgb(15, 23, 42)
        lblCatatanAdmin.Margin = New Padding(0, 5, 0, 5)
        lblCatatanAdmin.Name = "lblCatatanAdmin"
        lblCatatanAdmin.Text = "-"
        '
        ' lblAlasanJudul
        '
        lblAlasanJudul.Anchor = AnchorStyles.Top Or AnchorStyles.Left
        lblAlasanJudul.AutoSize = True
        lblAlasanJudul.Font = New Font("Segoe UI", 9.25F)
        lblAlasanJudul.ForeColor = Color.FromArgb(100, 116, 139)
        lblAlasanJudul.Margin = New Padding(0, 5, 8, 5)
        lblAlasanJudul.Name = "lblAlasanJudul"
        lblAlasanJudul.Text = "Alasan Ditolak"
        '
        ' lblAlasan
        '
        lblAlasan.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        lblAlasan.AutoSize = True
        lblAlasan.Font = New Font("Segoe UI", 9.75F)
        lblAlasan.ForeColor = Color.FromArgb(15, 23, 42)
        lblAlasan.Margin = New Padding(0, 5, 0, 5)
        lblAlasan.Name = "lblAlasan"
        lblAlasan.Text = "-"
        '
        ' lblDeskripsiJudul
        '
        lblDeskripsiJudul.Anchor = AnchorStyles.Left
        lblDeskripsiJudul.AutoSize = True
        lblDeskripsiJudul.Font = New Font("Segoe UI Semibold", 10.0F)
        lblDeskripsiJudul.ForeColor = Color.FromArgb(15, 23, 42)
        lblDeskripsiJudul.Margin = New Padding(0, 14, 0, 6)
        lblDeskripsiJudul.Name = "lblDeskripsiJudul"
        lblDeskripsiJudul.Text = "Deskripsi Kerusakan"
        '
        ' txtDeskripsi
        '
        txtDeskripsi.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        txtDeskripsi.BackColor = Color.FromArgb(248, 250, 252)
        txtDeskripsi.BorderStyle = BorderStyle.FixedSingle
        txtDeskripsi.Font = New Font("Segoe UI", 10.0F)
        txtDeskripsi.Margin = New Padding(0, 0, 0, 0)
        txtDeskripsi.Multiline = True
        txtDeskripsi.Name = "txtDeskripsi"
        txtDeskripsi.ReadOnly = True
        txtDeskripsi.ScrollBars = ScrollBars.Vertical
        txtDeskripsi.Size = New Size(200, 92)
        '
        ' lblFotoKerusakanJudul
        '
        lblFotoKerusakanJudul.Anchor = AnchorStyles.Left
        lblFotoKerusakanJudul.AutoSize = True
        lblFotoKerusakanJudul.Font = New Font("Segoe UI Semibold", 10.0F)
        lblFotoKerusakanJudul.ForeColor = Color.FromArgb(15, 23, 42)
        lblFotoKerusakanJudul.Margin = New Padding(0, 16, 0, 6)
        lblFotoKerusakanJudul.Name = "lblFotoKerusakanJudul"
        lblFotoKerusakanJudul.Text = "Foto Kerusakan dari Pelapor"
        '
        ' picFotoKerusakan
        '
        picFotoKerusakan.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        picFotoKerusakan.BackColor = Color.FromArgb(248, 250, 252)
        picFotoKerusakan.BorderStyle = BorderStyle.FixedSingle
        picFotoKerusakan.Cursor = Cursors.Hand
        picFotoKerusakan.Margin = New Padding(0, 0, 0, 4)
        picFotoKerusakan.Name = "picFotoKerusakan"
        picFotoKerusakan.Size = New Size(400, 240)
        picFotoKerusakan.SizeMode = PictureBoxSizeMode.Zoom
        picFotoKerusakan.TabStop = False
        '
        ' lblFotoKerusakanInfo
        '
        lblFotoKerusakanInfo.Anchor = AnchorStyles.Left
        lblFotoKerusakanInfo.AutoSize = True
        lblFotoKerusakanInfo.Font = New Font("Segoe UI", 8.75F)
        lblFotoKerusakanInfo.ForeColor = Color.FromArgb(100, 116, 139)
        lblFotoKerusakanInfo.Margin = New Padding(0, 0, 0, 4)
        lblFotoKerusakanInfo.Name = "lblFotoKerusakanInfo"
        lblFotoKerusakanInfo.Text = "Klik foto untuk memperbesar."
        '
        ' lblHasilJudul
        '
        lblHasilJudul.Anchor = AnchorStyles.Left
        lblHasilJudul.AutoSize = True
        lblHasilJudul.Font = New Font("Segoe UI Semibold", 10.0F)
        lblHasilJudul.ForeColor = Color.FromArgb(15, 23, 42)
        lblHasilJudul.Margin = New Padding(0, 16, 0, 6)
        lblHasilJudul.Name = "lblHasilJudul"
        lblHasilJudul.Text = "Hasil Perbaikan"
        '
        ' txtCatatanPerbaikan
        '
        txtCatatanPerbaikan.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        txtCatatanPerbaikan.BackColor = Color.FromArgb(248, 250, 252)
        txtCatatanPerbaikan.BorderStyle = BorderStyle.FixedSingle
        txtCatatanPerbaikan.Font = New Font("Segoe UI", 10.0F)
        txtCatatanPerbaikan.Margin = New Padding(0, 0, 0, 0)
        txtCatatanPerbaikan.Multiline = True
        txtCatatanPerbaikan.Name = "txtCatatanPerbaikan"
        txtCatatanPerbaikan.ReadOnly = True
        txtCatatanPerbaikan.ScrollBars = ScrollBars.Vertical
        txtCatatanPerbaikan.Size = New Size(200, 72)
        '
        ' picFoto
        '
        picFoto.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        picFoto.BackColor = Color.FromArgb(248, 250, 252)
        picFoto.BorderStyle = BorderStyle.FixedSingle
        picFoto.Cursor = Cursors.Hand
        picFoto.Margin = New Padding(0, 10, 0, 4)
        picFoto.Name = "picFoto"
        picFoto.Size = New Size(400, 240)
        picFoto.SizeMode = PictureBoxSizeMode.Zoom
        picFoto.TabStop = False
        '
        ' lblFotoInfo
        '
        lblFotoInfo.Anchor = AnchorStyles.Left
        lblFotoInfo.AutoSize = True
        lblFotoInfo.Font = New Font("Segoe UI", 8.75F)
        lblFotoInfo.ForeColor = Color.FromArgb(100, 116, 139)
        lblFotoInfo.Margin = New Padding(0, 0, 0, 4)
        lblFotoInfo.Name = "lblFotoInfo"
        lblFotoInfo.Text = "Klik foto untuk memperbesar."
        '
        ' tlpKanan
        '
        tlpKanan.ColumnCount = 1
        tlpKanan.RowCount = 2
        tlpKanan.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        tlpKanan.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        tlpKanan.RowStyles.Add(New RowStyle(SizeType.Absolute, 310.0F))
        tlpKanan.Controls.Add(pnlRiwayat, 0, 0)
        tlpKanan.Controls.Add(pnlTindakan, 0, 1)
        tlpKanan.Dock = DockStyle.Fill
        tlpKanan.Margin = New Padding(8, 0, 0, 0)
        tlpKanan.Name = "tlpKanan"
        '
        ' pnlRiwayat
        '
        pnlRiwayat.Controls.Add(dgvRiwayat)
        pnlRiwayat.Controls.Add(pnlJarakRiwayat)
        pnlRiwayat.Controls.Add(lblRiwayatJudul)
        pnlRiwayat.Dock = DockStyle.Fill
        pnlRiwayat.Margin = New Padding(0, 0, 0, 0)
        pnlRiwayat.Name = "pnlRiwayat"
        pnlRiwayat.Padding = New Padding(20, 16, 20, 16)
        '
        ' dgvRiwayat
        '
        dgvRiwayat.Columns.AddRange(New DataGridViewColumn() {colRiwayatStatus, colRiwayatKeterangan, colRiwayatOleh, colRiwayatWaktu})
        dgvRiwayat.AllowUserToAddRows = False
        dgvRiwayat.AllowUserToDeleteRows = False
        dgvRiwayat.AutoGenerateColumns = False
        dgvRiwayat.BackgroundColor = Color.White
        dgvRiwayat.BorderStyle = BorderStyle.None
        dgvRiwayat.Dock = DockStyle.Fill
        dgvRiwayat.MultiSelect = False
        dgvRiwayat.Name = "dgvRiwayat"
        dgvRiwayat.ReadOnly = True
        dgvRiwayat.RowHeadersVisible = False
        dgvRiwayat.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        '
        ' colRiwayatStatus
        '
        colRiwayatStatus.DataPropertyName = "status_baru"
        colRiwayatStatus.HeaderText = "Status"
        colRiwayatStatus.Name = "colRiwayatStatus"
        colRiwayatStatus.ReadOnly = True
        '
        ' colRiwayatKeterangan
        '
        colRiwayatKeterangan.DataPropertyName = "keterangan"
        colRiwayatKeterangan.HeaderText = "Keterangan"
        colRiwayatKeterangan.Name = "colRiwayatKeterangan"
        colRiwayatKeterangan.ReadOnly = True
        '
        ' colRiwayatOleh
        '
        colRiwayatOleh.DataPropertyName = "nama_pengubah"
        colRiwayatOleh.HeaderText = "Oleh"
        colRiwayatOleh.Name = "colRiwayatOleh"
        colRiwayatOleh.ReadOnly = True
        colRiwayatOleh.Visible = False
        '
        ' colRiwayatWaktu
        '
        gayaColRiwayatWaktu.Format = "dd/MM/yy HH:mm"
        colRiwayatWaktu.DefaultCellStyle = gayaColRiwayatWaktu
        colRiwayatWaktu.DataPropertyName = "waktu_perubahan"
        colRiwayatWaktu.HeaderText = "Waktu"
        colRiwayatWaktu.Name = "colRiwayatWaktu"
        colRiwayatWaktu.ReadOnly = True
        '
        ' pnlJarakRiwayat
        '
        pnlJarakRiwayat.Dock = DockStyle.Top
        pnlJarakRiwayat.Name = "pnlJarakRiwayat"
        pnlJarakRiwayat.Size = New Size(400, 8)
        '
        ' lblRiwayatJudul
        '
        lblRiwayatJudul.Anchor = AnchorStyles.Top Or AnchorStyles.Left
        lblRiwayatJudul.AutoSize = False
        lblRiwayatJudul.Dock = DockStyle.Top
        lblRiwayatJudul.Font = New Font("Segoe UI Semibold", 12.0F)
        lblRiwayatJudul.ForeColor = Color.FromArgb(15, 23, 42)
        lblRiwayatJudul.Margin = New Padding(0, 0, 0, 0)
        lblRiwayatJudul.Name = "lblRiwayatJudul"
        lblRiwayatJudul.Size = New Size(400, 34)
        lblRiwayatJudul.Text = "Riwayat Status"
        lblRiwayatJudul.TextAlign = ContentAlignment.MiddleLeft
        '
        ' pnlTindakan
        '
        pnlTindakan.Controls.Add(tlpTindakan)
        pnlTindakan.Dock = DockStyle.Fill
        pnlTindakan.Margin = New Padding(0, 12, 0, 0)
        pnlTindakan.Name = "pnlTindakan"
        pnlTindakan.Padding = New Padding(20, 16, 20, 16)
        '
        ' tlpTindakan
        '
        tlpTindakan.ColumnCount = 2
        tlpTindakan.RowCount = 8
        tlpTindakan.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        tlpTindakan.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 120.0F))
        tlpTindakan.RowStyles.Add(New RowStyle(SizeType.Absolute, 28.0F))
        tlpTindakan.RowStyles.Add(New RowStyle(SizeType.Absolute, 42.0F))
        tlpTindakan.RowStyles.Add(New RowStyle(SizeType.Absolute, 22.0F))
        tlpTindakan.RowStyles.Add(New RowStyle(SizeType.Absolute, 36.0F))
        tlpTindakan.RowStyles.Add(New RowStyle(SizeType.Absolute, 42.0F))
        tlpTindakan.RowStyles.Add(New RowStyle(SizeType.Absolute, 22.0F))
        tlpTindakan.RowStyles.Add(New RowStyle(SizeType.Absolute, 48.0F))
        tlpTindakan.RowStyles.Add(New RowStyle(SizeType.Absolute, 40.0F))
        tlpTindakan.Controls.Add(lblTindakanJudul, 0, 0)
        tlpTindakan.Controls.Add(lblTindakanInfo, 0, 1)
        tlpTindakan.Controls.Add(lblPrioritasJudul, 0, 2)
        tlpTindakan.Controls.Add(cboPrioritas, 0, 3)
        tlpTindakan.Controls.Add(btnSimpanPrioritas, 1, 3)
        tlpTindakan.Controls.Add(btnVerifikasi, 0, 4)
        tlpTindakan.Controls.Add(lblAlasanTolakJudul, 0, 5)
        tlpTindakan.Controls.Add(txtAlasanPenolakan, 0, 6)
        tlpTindakan.Controls.Add(btnTolak, 0, 7)
        tlpTindakan.SetColumnSpan(lblTindakanJudul, 2)
        tlpTindakan.SetColumnSpan(lblTindakanInfo, 2)
        tlpTindakan.SetColumnSpan(lblPrioritasJudul, 2)
        tlpTindakan.SetColumnSpan(btnVerifikasi, 2)
        tlpTindakan.SetColumnSpan(lblAlasanTolakJudul, 2)
        tlpTindakan.SetColumnSpan(txtAlasanPenolakan, 2)
        tlpTindakan.SetColumnSpan(btnTolak, 2)
        tlpTindakan.Dock = DockStyle.Fill
        tlpTindakan.Margin = New Padding(0)
        tlpTindakan.Name = "tlpTindakan"
        '
        ' lblTindakanJudul
        '
        lblTindakanJudul.Anchor = AnchorStyles.Left
        lblTindakanJudul.AutoSize = True
        lblTindakanJudul.Font = New Font("Segoe UI Semibold", 12.0F)
        lblTindakanJudul.ForeColor = Color.FromArgb(15, 23, 42)
        lblTindakanJudul.Margin = New Padding(0, 0, 0, 0)
        lblTindakanJudul.Name = "lblTindakanJudul"
        lblTindakanJudul.Text = "Tindakan Admin"
        '
        ' lblTindakanInfo
        '
        lblTindakanInfo.AutoSize = False
        lblTindakanInfo.Dock = DockStyle.Fill
        lblTindakanInfo.Font = New Font("Segoe UI", 8.75F)
        lblTindakanInfo.ForeColor = Color.FromArgb(100, 116, 139)
        lblTindakanInfo.Margin = New Padding(0)
        lblTindakanInfo.Name = "lblTindakanInfo"
        lblTindakanInfo.Text = "Pilih tindakan untuk laporan ini."
        '
        ' lblPrioritasJudul
        '
        lblPrioritasJudul.Anchor = AnchorStyles.Left
        lblPrioritasJudul.AutoSize = True
        lblPrioritasJudul.Font = New Font("Segoe UI Semibold", 9.0F)
        lblPrioritasJudul.ForeColor = Color.FromArgb(15, 23, 42)
        lblPrioritasJudul.Margin = New Padding(0, 0, 0, 0)
        lblPrioritasJudul.Name = "lblPrioritasJudul"
        lblPrioritasJudul.Text = "Prioritas"
        '
        ' cboPrioritas
        '
        cboPrioritas.Items.AddRange(New Object() {"Rendah", "Sedang", "Tinggi"})
        cboPrioritas.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        cboPrioritas.DropDownStyle = ComboBoxStyle.DropDownList
        cboPrioritas.FlatStyle = FlatStyle.System
        cboPrioritas.Font = New Font("Segoe UI", 10.0F)
        cboPrioritas.FormattingEnabled = True
        cboPrioritas.Margin = New Padding(0, 0, 0, 0)
        cboPrioritas.Name = "cboPrioritas"
        '
        ' btnSimpanPrioritas
        '
        btnSimpanPrioritas.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        btnSimpanPrioritas.Margin = New Padding(8, 0, 0, 0)
        btnSimpanPrioritas.Name = "btnSimpanPrioritas"
        btnSimpanPrioritas.Size = New Size(120, 38)
        btnSimpanPrioritas.Tag = "lembut"
        btnSimpanPrioritas.Text = "Simpan"
        btnSimpanPrioritas.UseVisualStyleBackColor = True
        '
        ' btnVerifikasi
        '
        btnVerifikasi.Dock = DockStyle.Fill
        btnVerifikasi.Margin = New Padding(0, 6, 0, 4)
        btnVerifikasi.Name = "btnVerifikasi"
        btnVerifikasi.Size = New Size(120, 38)
        btnVerifikasi.Tag = "utama"
        btnVerifikasi.Text = "Terima & Verifikasi Laporan"
        btnVerifikasi.UseVisualStyleBackColor = True
        '
        ' lblAlasanTolakJudul
        '
        lblAlasanTolakJudul.Anchor = AnchorStyles.Left
        lblAlasanTolakJudul.AutoSize = True
        lblAlasanTolakJudul.Font = New Font("Segoe UI Semibold", 9.0F)
        lblAlasanTolakJudul.ForeColor = Color.FromArgb(15, 23, 42)
        lblAlasanTolakJudul.Margin = New Padding(0, 0, 0, 0)
        lblAlasanTolakJudul.Name = "lblAlasanTolakJudul"
        lblAlasanTolakJudul.Text = "Alasan penolakan"
        '
        ' txtAlasanPenolakan
        '
        txtAlasanPenolakan.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        txtAlasanPenolakan.BorderStyle = BorderStyle.FixedSingle
        txtAlasanPenolakan.Dock = DockStyle.Fill
        txtAlasanPenolakan.Font = New Font("Segoe UI", 10.0F)
        txtAlasanPenolakan.Margin = New Padding(0, 0, 0, 0)
        txtAlasanPenolakan.Multiline = True
        txtAlasanPenolakan.Name = "txtAlasanPenolakan"
        txtAlasanPenolakan.PlaceholderText = "Tulis alasan bila laporan ditolak (min. 5 karakter)"
        txtAlasanPenolakan.ScrollBars = ScrollBars.Vertical
        '
        ' btnTolak
        '
        btnTolak.Dock = DockStyle.Fill
        btnTolak.Margin = New Padding(0, 6, 0, 0)
        btnTolak.Name = "btnTolak"
        btnTolak.Size = New Size(120, 38)
        btnTolak.Tag = "bahaya"
        btnTolak.Text = "Tolak Laporan"
        btnTolak.UseVisualStyleBackColor = True
        '
        ' pnlBawah
        '
        pnlBawah.Controls.Add(btnTutup)
        pnlBawah.Controls.Add(lblInfoBawah)
        pnlBawah.Controls.Add(pnlGarisBawah)
        pnlBawah.BackColor = Color.White
        pnlBawah.Dock = DockStyle.Bottom
        pnlBawah.Name = "pnlBawah"
        pnlBawah.Size = New Size(1060, 64)
        '
        ' btnTutup
        '
        btnTutup.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnTutup.Location = New Point(916, 13)
        btnTutup.Margin = New Padding(0, 0, 0, 0)
        btnTutup.Name = "btnTutup"
        btnTutup.Size = New Size(120, 38)
        btnTutup.Tag = "sekunder"
        btnTutup.Text = "Tutup"
        btnTutup.UseVisualStyleBackColor = True
        '
        ' lblInfoBawah
        '
        lblInfoBawah.Anchor = AnchorStyles.Top Or AnchorStyles.Left
        lblInfoBawah.AutoSize = True
        lblInfoBawah.Font = New Font("Segoe UI", 8.75F)
        lblInfoBawah.ForeColor = Color.FromArgb(100, 116, 139)
        lblInfoBawah.Location = New Point(24, 24)
        lblInfoBawah.Margin = New Padding(0, 0, 0, 0)
        lblInfoBawah.Name = "lblInfoBawah"
        lblInfoBawah.Text = "Perubahan status langsung tersimpan ke database."
        '
        ' pnlGarisBawah
        '
        pnlGarisBawah.BackColor = Color.FromArgb(226, 232, 240)
        pnlGarisBawah.Dock = DockStyle.Top
        pnlGarisBawah.Name = "pnlGarisBawah"
        pnlGarisBawah.Size = New Size(1060, 1)
        '
        ' pnlJudul
        '
        pnlJudul.Controls.Add(lblKode)
        pnlJudul.Controls.Add(lblTanggal)
        pnlJudul.Controls.Add(lblPrioritas)
        pnlJudul.Controls.Add(lblStatus)
        pnlJudul.Controls.Add(pnlGarisJudul)
        pnlJudul.BackColor = Color.White
        pnlJudul.Dock = DockStyle.Top
        pnlJudul.Name = "pnlJudul"
        pnlJudul.Size = New Size(1060, 76)
        '
        ' lblKode
        '
        lblKode.Anchor = AnchorStyles.Top Or AnchorStyles.Left
        lblKode.AutoSize = True
        lblKode.Font = New Font("Segoe UI Semibold", 15.0F)
        lblKode.ForeColor = Color.FromArgb(15, 23, 42)
        lblKode.Location = New Point(24, 12)
        lblKode.Margin = New Padding(0, 0, 0, 0)
        lblKode.Name = "lblKode"
        lblKode.Text = "LPR-0000-0000-0000"
        '
        ' lblTanggal
        '
        lblTanggal.Anchor = AnchorStyles.Top Or AnchorStyles.Left
        lblTanggal.AutoSize = True
        lblTanggal.Font = New Font("Segoe UI", 9.0F)
        lblTanggal.ForeColor = Color.FromArgb(100, 116, 139)
        lblTanggal.Location = New Point(26, 44)
        lblTanggal.Margin = New Padding(0, 0, 0, 0)
        lblTanggal.Name = "lblTanggal"
        lblTanggal.Text = "Dilaporkan -"
        '
        ' lblPrioritas
        '
        lblPrioritas.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        lblPrioritas.Font = New Font("Segoe UI Semibold", 8.75F)
        lblPrioritas.Location = New Point(826, 25)
        lblPrioritas.Name = "lblPrioritas"
        lblPrioritas.Size = New Size(96, 28)
        lblPrioritas.Text = "Prioritas"
        lblPrioritas.TextAlign = ContentAlignment.MiddleCenter
        '
        ' lblStatus
        '
        lblStatus.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        lblStatus.Font = New Font("Segoe UI Semibold", 8.75F)
        lblStatus.Location = New Point(930, 25)
        lblStatus.Name = "lblStatus"
        lblStatus.Size = New Size(110, 28)
        lblStatus.Text = "Status"
        lblStatus.TextAlign = ContentAlignment.MiddleCenter
        '
        ' pnlGarisJudul
        '
        pnlGarisJudul.BackColor = Color.FromArgb(226, 232, 240)
        pnlGarisJudul.Dock = DockStyle.Bottom
        pnlGarisJudul.Name = "pnlGarisJudul"
        pnlGarisJudul.Size = New Size(1060, 1)
        '
        ' FrmDetailLaporan
        '
        AutoScaleDimensions = New SizeF(96.0F, 96.0F)
        AutoScaleMode = AutoScaleMode.Dpi
        BackColor = Color.FromArgb(241, 245, 249)
        ClientSize = New Size(1100, 760)
        Font = New Font("Segoe UI", 9.75F)
        MinimizeBox = False
        MinimumSize = New Size(960, 640)
        Name = "FrmDetailLaporan"
        ShowIcon = False
        ShowInTaskbar = False
        StartPosition = FormStartPosition.CenterParent
        Text = "Detail Laporan - FixCampus"
        Controls.Add(tlpIsi)
        Controls.Add(pnlBawah)
        Controls.Add(pnlJudul)
        pnlJudul.ResumeLayout(False)
        pnlJudul.PerformLayout()
        pnlBawah.ResumeLayout(False)
        pnlBawah.PerformLayout()
        tlpTindakan.ResumeLayout(False)
        tlpTindakan.PerformLayout()
        pnlTindakan.ResumeLayout(False)
        pnlTindakan.PerformLayout()
        CType(dgvRiwayat, ISupportInitialize).EndInit()
        pnlRiwayat.ResumeLayout(False)
        pnlRiwayat.PerformLayout()
        tlpKanan.ResumeLayout(False)
        tlpKanan.PerformLayout()
        CType(picFoto, ISupportInitialize).EndInit()
        CType(picFotoKerusakan, ISupportInitialize).EndInit()
        tlpInfo.ResumeLayout(False)
        tlpInfo.PerformLayout()
        pnlInfo.ResumeLayout(False)
        pnlInfo.PerformLayout()
        tlpIsi.ResumeLayout(False)
        tlpIsi.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub
End Class
