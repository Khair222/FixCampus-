Option Strict On
Option Explicit On

Imports System.ComponentModel
Imports System.Globalization
Imports System.Drawing.Drawing2D

' =====================================================================
' FrmDetailLaporan
' Jendela informasi lengkap satu laporan. Muncul saat laporan diklik.
'  - Admin   : melihat informasi + Tindakan Admin (prioritas, verifikasi, tolak)
'  - Pelapor : hanya melihat informasi, riwayat status, foto kerusakan, dan foto bukti
' =====================================================================
Public Class FrmDetailLaporan
    Private ReadOnly laporanId As Integer
    Private statusSekarang As String = ""
    Private teknisiAktif As Boolean = True
    Private gambarFoto As Image = Nothing
    Private gambarKerusakan As Image = Nothing
    Private ReadOnly budayaId As New CultureInfo("id-ID")

    ' True jika ada perubahan data, supaya halaman pemanggil memuat ulang tabelnya
    <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property AdaPerubahan As Boolean = False

    Public Sub New()
        Me.New(0)
    End Sub

    Public Sub New(idLaporan As Integer)
        InitializeComponent()
        laporanId = idLaporan
        ModTema.TerapkanTema(Me)
        PercantikTampilan()
        CancelButton = btnTutup

        ' Tindakan admin hanya tampil untuk Admin
        If ModSession.Role <> "Admin" Then
            pnlTindakan.Visible = False
            tlpKanan.RowStyles(1).SizeType = SizeType.Absolute
            tlpKanan.RowStyles(1).Height = 0
            lblInfoBawah.Text = "Hubungi admin bila ada informasi laporan yang keliru."
        End If
    End Sub

    ' Halaman detail dibuat seperti tiket layanan: identitas laporan tampil kuat
    ' di header, detail dan riwayat memiliki aksen berbeda, tanpa mengubah data.
    Private Sub PercantikTampilan()
        pnlJudul.Height = ModTema.Skala(Me, 96)
        pnlJudul.BackColor = ModTema.WarnaSidebar
        AddHandler pnlJudul.Paint, AddressOf PnlJudul_Paint
        pnlGarisJudul.BackColor = Color.FromArgb(96, 165, 250)
        pnlGarisJudul.Height = ModTema.Skala(Me, 3)

        lblKode.ForeColor = Color.White
        lblKode.Location = New Point(ModTema.Skala(Me, 26), ModTema.Skala(Me, 16))
        lblTanggal.ForeColor = Color.FromArgb(203, 213, 225)
        lblTanggal.Location = New Point(ModTema.Skala(Me, 28), ModTema.Skala(Me, 54))

        pnlInfo.BorderStyle = BorderStyle.None
        pnlInfo.BackColor = Color.White
        lblInfoJudul.BackColor = Color.FromArgb(239, 246, 255)
        lblInfoJudul.ForeColor = ModTema.WarnaUtamaGelap
        lblInfoJudul.Padding = New Padding(ModTema.Skala(Me, 10), ModTema.Skala(Me, 6), ModTema.Skala(Me, 10), ModTema.Skala(Me, 6))
        lblInfoJudul.Margin = New Padding(0, 0, 0, ModTema.Skala(Me, 12))

        pnlRiwayat.WarnaAksen = ModTema.WarnaUtama
        pnlRiwayat.WarnaTepi = Color.FromArgb(219, 234, 254)
        lblRiwayatJudul.BackColor = Color.FromArgb(239, 246, 255)
        lblRiwayatJudul.ForeColor = ModTema.WarnaUtamaGelap
        lblRiwayatJudul.Padding = New Padding(ModTema.Skala(Me, 10), 0, 0, 0)

        pnlTindakan.WarnaAksen = ModTema.WarnaPeringatan
        pnlTindakan.WarnaTepi = Color.FromArgb(253, 230, 138)
        pnlTindakan.BackColor = Color.FromArgb(255, 251, 235)
        lblTindakanJudul.ForeColor = Color.FromArgb(146, 64, 14)
        lblTindakanInfo.ForeColor = Color.FromArgb(146, 64, 14)

        pnlBawah.BackColor = Color.FromArgb(248, 250, 255)
        pnlGarisBawah.BackColor = Color.FromArgb(191, 219, 254)
        lblInfoBawah.ForeColor = ModTema.WarnaUtamaGelap
    End Sub

    Private Sub PnlJudul_Paint(sender As Object, e As PaintEventArgs)
        Dim area As Rectangle = pnlJudul.ClientRectangle
        If area.Width <= 0 OrElse area.Height <= 0 Then Exit Sub
        Using kuas As New LinearGradientBrush(area, Color.FromArgb(15, 23, 42), Color.FromArgb(30, 64, 175), LinearGradientMode.ForwardDiagonal)
            e.Graphics.FillRectangle(kuas, area)
        End Using
    End Sub

    Private Sub FrmDetailLaporan_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ActiveControl = btnTutup
        If Not MuatData() Then
            MessageBox.Show("Laporan tidak ditemukan atau Anda tidak memiliki akses.", "Detail Laporan", MessageBoxButtons.OK, MessageBoxIcon.Information)
            BeginInvoke(New Action(AddressOf Close))
        End If
    End Sub

    Private Function MuatData() As Boolean
        Dim row As DataRow = ModLaporan.AmbilDetailLaporan(laporanId)
        If row Is Nothing Then Return False

        statusSekarang = Convert.ToString(row("status"))
        lblKode.Text = Convert.ToString(row("kode_laporan"))
        lblTanggal.Text = "Dilaporkan " & Convert.ToDateTime(row("tanggal_laporan")).ToString("dddd, dd MMMM yyyy", budayaId)
        Text = "Detail Laporan " & lblKode.Text & " - FixCampus"

        ModTema.JadikanBadge(lblStatus, statusSekarang)
        Dim prioritas As String = Convert.ToString(row("prioritas"))
        lblPrioritas.Visible = (prioritas <> "-" AndAlso prioritas <> "")
        If lblPrioritas.Visible Then ModTema.JadikanBadge(lblPrioritas, prioritas)

        lblPelapor.Text = Convert.ToString(row("pelapor"))
        lblLokasiGedung.Text = Convert.ToString(row("lokasi"))
        lblUnit.Text = Convert.ToString(row("unit"))
        lblRuangan.Text = Convert.ToString(row("ruangan"))
        lblFasilitas.Text = Convert.ToString(row("fasilitas"))
        ' Laporan baru: detail lokasi = "ruangan, Unit x, lokasi" (sudah tampil di atas) -> baris disembunyikan
        Dim detailLokasi As String = Convert.ToString(row("lokasi_detail"))
        Dim otomatis As String = Convert.ToString(row("ruangan")) & ", Unit " & Convert.ToString(row("unit")) & ", " & Convert.ToString(row("lokasi"))
        lblLokasi.Text = detailLokasi
        lblLokasi.Visible = (detailLokasi.Trim() <> "" AndAlso Not String.Equals(detailLokasi, otomatis, StringComparison.OrdinalIgnoreCase))
        lblLokasiJudul.Visible = lblLokasi.Visible
        lblTeknisi.Text = Convert.ToString(row("teknisi"))
        teknisiAktif = Not row.Table.Columns.Contains("teknisi_aktif") OrElse row.IsNull("teknisi_aktif") OrElse Convert.ToBoolean(row("teknisi_aktif"))
        If statusSekarang = ModLaporan.StatusDitugaskan AndAlso Not teknisiAktif Then lblTeknisi.Text &= "  (akun nonaktif)"

        If row.IsNull("tanggal_target") Then
            lblTarget.Text = "-"
            lblTarget.ForeColor = ModTema.WarnaTeks
        Else
            Dim target As Date = Convert.ToDateTime(row("tanggal_target")).Date
            lblTarget.Text = target.ToString("dddd, dd MMMM yyyy", budayaId)
            If target < Date.Today AndAlso statusSekarang = ModLaporan.StatusDitugaskan Then
                lblTarget.Text &= "  (lewat target)"
                lblTarget.ForeColor = ModTema.WarnaBahaya
            Else
                lblTarget.ForeColor = ModTema.WarnaTeks
            End If
        End If

        Dim catatanAdmin As String = Convert.ToString(row("catatan_admin"))
        lblCatatanAdmin.Text = If(catatanAdmin.Trim() = "", "-", catatanAdmin)

        Dim alasan As String = Convert.ToString(row("alasan_penolakan"))
        lblAlasan.Text = alasan
        lblAlasan.ForeColor = ModTema.WarnaBahayaGelap
        lblAlasan.Visible = (statusSekarang = ModLaporan.StatusDitolak AndAlso alasan.Trim() <> "")
        lblAlasanJudul.Visible = lblAlasan.Visible

        txtDeskripsi.Text = Convert.ToString(row("deskripsi"))

        ' Foto kerusakan yang dilampirkan pelapor (opsional)
        If gambarKerusakan IsNot Nothing Then
            picFotoKerusakan.Image = Nothing
            gambarKerusakan.Dispose()
            gambarKerusakan = Nothing
        End If
        If row.Table.Columns.Contains("ada_foto_kerusakan") AndAlso Not row.IsNull("ada_foto_kerusakan") AndAlso Convert.ToBoolean(row("ada_foto_kerusakan")) Then
            gambarKerusakan = ModFoto.BytesKeGambar(ModLaporan.AmbilFotoKerusakan(laporanId))
        End If
        picFotoKerusakan.Image = gambarKerusakan
        picFotoKerusakan.Visible = (gambarKerusakan IsNot Nothing)
        lblFotoKerusakanInfo.Text = If(gambarKerusakan IsNot Nothing, "Foto dari pelapor saat laporan dibuat. Klik foto untuk memperbesar.", "Pelapor tidak melampirkan foto.")

        ' Hasil perbaikan & foto bukti dari teknisi
        If gambarFoto IsNot Nothing Then
            picFoto.Image = Nothing
            gambarFoto.Dispose()
            gambarFoto = Nothing
        End If
        Dim catatanPerbaikan As String = Convert.ToString(row("catatan_perbaikan"))
        If statusSekarang = ModLaporan.StatusSelesai Then
            txtCatatanPerbaikan.Text = If(catatanPerbaikan.Trim() = "", "(tidak ada catatan)", catatanPerbaikan)
            If Convert.ToBoolean(row("ada_foto")) Then
                gambarFoto = ModFoto.BytesKeGambar(ModLaporan.AmbilFotoBukti(laporanId))
            End If
            picFoto.Image = gambarFoto
            picFoto.Visible = (gambarFoto IsNot Nothing)
            lblFotoInfo.Text = If(gambarFoto IsNot Nothing, "Foto bukti perbaikan. Klik foto untuk memperbesar.", "Tidak ada foto bukti untuk laporan ini.")
        Else
            txtCatatanPerbaikan.Text = "Belum ada hasil perbaikan."
            picFoto.Visible = False
            lblFotoInfo.Text = "Catatan dan foto bukti akan muncul setelah teknisi menandai laporan Selesai."
        End If

        dgvRiwayat.AutoGenerateColumns = False
        dgvRiwayat.DataSource = ModLaporan.TabelRiwayatStatus(laporanId)
        dgvRiwayat.ClearSelection()
        ModTema.KolomRingkas(dgvRiwayat)
        dgvRiwayat.RowTemplate.Height = ModTema.Skala(Me, 42)
        dgvRiwayat.ColumnHeadersHeight = ModTema.Skala(Me, 42)

        AturTindakan(prioritas)
        Return True
    End Function

    Private Sub AturTindakan(prioritas As String)
        If ModSession.Role <> "Admin" Then Exit Sub

        If cboPrioritas.Items.Contains(prioritas) Then
            cboPrioritas.SelectedItem = prioritas
        Else
            cboPrioritas.SelectedIndex = -1
        End If

        Dim bisaPrioritas As Boolean = (statusSekarang <> ModLaporan.StatusSelesai AndAlso statusSekarang <> ModLaporan.StatusDitolak)
        Dim bisaVerifikasi As Boolean = (statusSekarang = ModLaporan.StatusMenunggu)
        Dim bisaTolak As Boolean = (statusSekarang = ModLaporan.StatusMenunggu OrElse statusSekarang = ModLaporan.StatusDiverifikasi)

        cboPrioritas.Enabled = bisaPrioritas
        btnSimpanPrioritas.Enabled = bisaPrioritas
        btnVerifikasi.Enabled = bisaVerifikasi
        txtAlasanPenolakan.Enabled = bisaTolak
        btnTolak.Enabled = bisaTolak

        ' Sembunyikan tindakan yang memang tidak berlaku untuk status laporan saat ini.
        lblPrioritasJudul.Visible = bisaPrioritas
        cboPrioritas.Visible = bisaPrioritas
        btnSimpanPrioritas.Visible = bisaPrioritas
        btnVerifikasi.Visible = bisaVerifikasi
        lblAlasanTolakJudul.Visible = bisaTolak
        txtAlasanPenolakan.Visible = bisaTolak
        btnTolak.Visible = bisaTolak

        Select Case statusSekarang
            Case ModLaporan.StatusMenunggu
                lblTindakanInfo.Text = "Tentukan prioritas lalu verifikasi laporan, atau tolak bila laporan tidak valid."
            Case ModLaporan.StatusDiverifikasi
                lblTindakanInfo.Text = "Laporan sudah diverifikasi. Tugaskan teknisi lewat menu Penugasan Teknisi, atau tolak laporan."
            Case ModLaporan.StatusDitugaskan
                If teknisiAktif Then
                    lblTindakanInfo.Text = "Laporan sedang dikerjakan teknisi. Prioritas masih bisa diubah."
                Else
                    lblTindakanInfo.Text = "Akun teknisi laporan ini sudah nonaktif. Pilih teknisi pengganti lewat menu Penugasan Teknisi."
                End If
            Case ModLaporan.StatusSelesai
                lblTindakanInfo.Text = "Laporan sudah selesai diperbaiki. Tidak ada tindakan lagi."
            Case ModLaporan.StatusDitolak
                lblTindakanInfo.Text = "Laporan ini telah ditolak."
            Case Else
                lblTindakanInfo.Text = ""
        End Select

        ' Baris kosong diperkecil supaya panel riwayat mendapat ruang lebih luas.
        Dim tinggiPrioritas As Integer = If(bisaPrioritas, 22 + 36, 0)
        Dim tinggiVerifikasi As Integer = If(bisaVerifikasi, 42, 0)
        Dim tinggiPenolakan As Integer = If(bisaTolak, 22 + 48 + 40, 0)

        tlpTindakan.SuspendLayout()
        tlpTindakan.RowStyles(0).Height = ModTema.Skala(Me, 28)
        tlpTindakan.RowStyles(1).Height = ModTema.Skala(Me, 42)
        tlpTindakan.RowStyles(2).Height = ModTema.Skala(Me, If(bisaPrioritas, 22, 0))
        tlpTindakan.RowStyles(3).Height = ModTema.Skala(Me, If(bisaPrioritas, 36, 0))
        tlpTindakan.RowStyles(4).Height = ModTema.Skala(Me, If(bisaVerifikasi, 42, 0))
        tlpTindakan.RowStyles(5).Height = ModTema.Skala(Me, If(bisaTolak, 22, 0))
        tlpTindakan.RowStyles(6).Height = ModTema.Skala(Me, If(bisaTolak, 48, 0))
        tlpTindakan.RowStyles(7).Height = ModTema.Skala(Me, If(bisaTolak, 40, 0))
        tlpTindakan.ResumeLayout(True)

        Dim tinggiIsi As Integer = ModTema.Skala(Me, 28 + 42) +
                                   ModTema.Skala(Me, tinggiPrioritas + tinggiVerifikasi + tinggiPenolakan)
        Dim tinggiKartu As Integer = tinggiIsi + pnlTindakan.Padding.Vertical + pnlTindakan.Margin.Vertical
        tlpKanan.RowStyles(1).SizeType = SizeType.Absolute
        tlpKanan.RowStyles(1).Height = tinggiKartu
        tlpKanan.PerformLayout()
    End Sub

    Private Sub btnSimpanPrioritas_Click(sender As Object, e As EventArgs) Handles btnSimpanPrioritas.Click
        If Not ModSession.HarusRole("Admin") Then Exit Sub
        If cboPrioritas.SelectedIndex < 0 Then
            MessageBox.Show("Pilih prioritas terlebih dahulu.", "Prioritas", MessageBoxButtons.OK, MessageBoxIcon.Information)
            cboPrioritas.Focus()
            Exit Sub
        End If
        If ModLaporan.UbahPrioritas(laporanId, cboPrioritas.Text) Then
            AdaPerubahan = True
            MuatData()
        End If
    End Sub

    Private Sub btnVerifikasi_Click(sender As Object, e As EventArgs) Handles btnVerifikasi.Click
        If Not ModSession.HarusRole("Admin") Then Exit Sub
        If statusSekarang <> ModLaporan.StatusMenunggu Then
            MessageBox.Show("Hanya laporan Menunggu yang dapat diverifikasi.", "Status Laporan", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If
        If cboPrioritas.SelectedIndex < 0 Then
            MessageBox.Show("Pilih prioritas sebelum memverifikasi laporan.", "Prioritas", MessageBoxButtons.OK, MessageBoxIcon.Information)
            cboPrioritas.Focus()
            Exit Sub
        End If

        If Not ModLaporan.UbahPrioritas(laporanId, cboPrioritas.Text) Then Exit Sub
        AdaPerubahan = True
        Dim catatan As String = "Prioritas " & cboPrioritas.Text & " ditetapkan dan laporan diverifikasi oleh Admin"
        If ModLaporan.UbahStatusLaporan(laporanId, ModLaporan.StatusDiverifikasi, catatan) Then
            MessageBox.Show("Laporan berhasil diverifikasi.", "FixCampus", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
        MuatData()
    End Sub

    Private Sub btnTolak_Click(sender As Object, e As EventArgs) Handles btnTolak.Click
        If Not ModSession.HarusRole("Admin") Then Exit Sub
        If statusSekarang <> ModLaporan.StatusMenunggu AndAlso statusSekarang <> ModLaporan.StatusDiverifikasi Then
            MessageBox.Show("Hanya laporan Menunggu atau Diverifikasi yang dapat ditolak.", "Status Laporan", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If
        If txtAlasanPenolakan.Text.Trim().Length < 5 Then
            MessageBox.Show("Alasan penolakan minimal 5 karakter.", "Tolak Laporan", MessageBoxButtons.OK, MessageBoxIcon.Information)
            txtAlasanPenolakan.Focus()
            Exit Sub
        End If

        Dim jawab As DialogResult = MessageBox.Show("Tolak laporan " & lblKode.Text & "?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If jawab <> DialogResult.Yes Then Exit Sub

        If ModLaporan.UbahStatusLaporan(laporanId, ModLaporan.StatusDitolak, txtAlasanPenolakan.Text) Then
            AdaPerubahan = True
            txtAlasanPenolakan.Clear()
            MuatData()
        End If
    End Sub

    Private Sub picFoto_Click(sender As Object, e As EventArgs) Handles picFoto.Click
        ModFoto.TampilkanFotoBesar(Me, gambarFoto, "Foto Bukti Perbaikan - " & lblKode.Text)
    End Sub

    Private Sub picFotoKerusakan_Click(sender As Object, e As EventArgs) Handles picFotoKerusakan.Click
        ModFoto.TampilkanFotoBesar(Me, gambarKerusakan, "Foto Kerusakan - " & lblKode.Text)
    End Sub

    Private Sub btnTutup_Click(sender As Object, e As EventArgs) Handles btnTutup.Click
        Close()
    End Sub

    Private Sub FrmDetailLaporan_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        picFoto.Image = Nothing
        If gambarFoto IsNot Nothing Then
            gambarFoto.Dispose()
            gambarFoto = Nothing
        End If
        picFotoKerusakan.Image = Nothing
        If gambarKerusakan IsNot Nothing Then
            gambarKerusakan.Dispose()
            gambarKerusakan = Nothing
        End If
    End Sub
End Class
