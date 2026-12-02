Option Strict On
Option Explicit On

Imports System.IO
Imports System.Text

Public Class FrmRekapLaporanAdmin
    Private ReadOnly bsRekap As New BindingSource()

    Public Sub New()
        InitializeComponent()
        ModTema.TerapkanTema(Me)
        PercantikTampilan()
        pnlRekap1.WarnaAksen = ModTema.WarnaUtama : lblNilaiRekap1.ForeColor = ModTema.WarnaUtama
        pnlRekap2.WarnaAksen = ModTema.WarnaPeringatan : lblNilaiRekap2.ForeColor = ModTema.WarnaPeringatan
        pnlRekap3.WarnaAksen = ModTema.WarnaUngu : lblNilaiRekap3.ForeColor = ModTema.WarnaUngu
        pnlRekap4.WarnaAksen = ModTema.WarnaSukses : lblNilaiRekap4.ForeColor = ModTema.WarnaSukses
        cboFilterStatus.Items.AddRange(ModLaporan.DaftarFilterStatus)
        cboFilterStatus.SelectedIndex = 0
    End Sub

    ' Filter dibuat lebih ringkas agar tombol aksi tidak terpotong pada lebar
    ' panel dashboard. Aksen biru membedakan pengaturan periode dari tabel hasil.
    Private Sub PercantikTampilan()
        pnlKartuFilter.BackColor = Color.FromArgb(248, 250, 255)
        pnlKartuFilter.WarnaTepi = Color.FromArgb(191, 219, 254)
        pnlKartuFilter.WarnaAksen = ModTema.WarnaUtama
        pnlKartuTabel.WarnaAksen = ModTema.WarnaUngu
        ModTema.BulatkanTombol(btnTampilkan)
        ModTema.BulatkanTombol(btnEkspor)

        For Each lbl As Label In {lblDari, lblSampai, lblStatus}
            lbl.ForeColor = ModTema.WarnaUtamaGelap
        Next

        ' Total kebutuhan lebar menjadi sekitar 940px (sebelumnya lebih dari
        ' 1.000px), sehingga masih muat pada area konten dashboard.
        tlpKartuFilter.ColumnStyles(1).Width = ModTema.Skala(Me, 150)
        tlpKartuFilter.ColumnStyles(3).Width = ModTema.Skala(Me, 150)
        tlpKartuFilter.ColumnStyles(5).Width = ModTema.Skala(Me, 155)
        ' Kedua aksi utama dibuat seimbang dan diberi sela kecil agar tampak
        ' sebagai satu kelompok, tetapi tidak menyatu menjadi satu tombol.
        tlpKartuFilter.ColumnStyles(7).Width = ModTema.Skala(Me, 150)
        tlpKartuFilter.ColumnStyles(8).Width = ModTema.Skala(Me, 150)
        btnTampilkan.Margin = New Padding(0, 0, ModTema.Skala(Me, 8), 0)
        btnEkspor.Margin = New Padding(0)
        btnTampilkan.MinimumSize = New Size(ModTema.Skala(Me, 142), 0)
        btnEkspor.MinimumSize = New Size(ModTema.Skala(Me, 150), 0)

        lblPetunjuk.BackColor = Color.FromArgb(239, 246, 255)
        lblPetunjuk.ForeColor = ModTema.WarnaUtamaGelap
        lblPetunjuk.Padding = New Padding(ModTema.Skala(Me, 10), ModTema.Skala(Me, 5), ModTema.Skala(Me, 10), ModTema.Skala(Me, 5))
    End Sub

    Private Sub FrmRekapLaporanAdmin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If Not ModSession.HarusRole("Admin") Then
            Me.Enabled = False
            Exit Sub
        End If

        dtpDariTanggal.MaxDate = Date.Today
        dtpSampaiTanggal.MaxDate = Date.Today
        dtpDariTanggal.Value = New Date(Date.Today.Year, Date.Today.Month, 1)
        dtpSampaiTanggal.Value = Date.Today
        MuatRekap()

    End Sub

    Private Sub btnTampilkan_Click(sender As Object, e As EventArgs) Handles btnTampilkan.Click
        MuatRekap()
    End Sub

    Private Sub MuatRekap()
        If Not ModSession.HarusRole("Admin") Then Exit Sub
        errRekap.Clear()

        If dtpDariTanggal.Value.Date > dtpSampaiTanggal.Value.Date Then
            errRekap.SetError(dtpDariTanggal, "Tanggal awal tidak boleh lebih besar dari tanggal akhir.")
            Exit Sub
        End If

        ' Rekap dihitung di database (fungsi fc_rekap, khusus admin)
        Dim dt As DataTable = ModLaporan.AmbilRekap(dtpDariTanggal.Value.Date, dtpSampaiTanggal.Value.Date, cboFilterStatus.Text)

        If dt Is Nothing Then Exit Sub

        If dt.Rows.Count = 0 Then
            bsRekap.DataSource = dt
            dgvRekap.DataSource = bsRekap
            AturJudulKolom()

            lblNilaiRekap1.Text = "0"
            lblNilaiRekap2.Text = "0"
            lblNilaiRekap3.Text = "0"
            lblNilaiRekap4.Text = "0"
            Exit Sub
        End If

        ' Tambahkan baris TOTAL di paling bawah
        Dim barisTotal As DataRow = dt.NewRow()
        barisTotal("lokasi") = "TOTAL"

        Dim daftarKolom() As String = {"menunggu", "diverifikasi", "ditugaskan", "selesai", "ditolak", "total"}
        For Each kolom As String In daftarKolom
            Dim jumlah As Integer = 0
            For Each row As DataRow In dt.Rows
                Dim angka As Integer = 0
                Integer.TryParse(Convert.ToString(row(kolom)), angka)
                jumlah += angka
            Next
            barisTotal(kolom) = jumlah
        Next

        dt.Rows.Add(barisTotal)
        bsRekap.DataSource = dt
        dgvRekap.DataSource = bsRekap
        AturJudulKolom()

        AturKartu(barisTotal)
    End Sub

    Private Sub AturJudulKolom()
        If dgvRekap.Columns.Contains("lokasi") Then dgvRekap.Columns("lokasi").HeaderText = "Lokasi"
        If dgvRekap.Columns.Contains("menunggu") Then dgvRekap.Columns("menunggu").HeaderText = "Menunggu"
        If dgvRekap.Columns.Contains("diverifikasi") Then dgvRekap.Columns("diverifikasi").HeaderText = "Diverifikasi"
        If dgvRekap.Columns.Contains("ditugaskan") Then dgvRekap.Columns("ditugaskan").HeaderText = "Ditugaskan"
        If dgvRekap.Columns.Contains("selesai") Then dgvRekap.Columns("selesai").HeaderText = "Selesai"
        If dgvRekap.Columns.Contains("ditolak") Then dgvRekap.Columns("ditolak").HeaderText = "Ditolak"
        If dgvRekap.Columns.Contains("total") Then dgvRekap.Columns("total").HeaderText = "Total"
        ModTema.AturLebarKolom(dgvRekap)
    End Sub

    Private Sub AturKartu(barisTotal As DataRow)
        Dim total As Integer = 0
        Dim menunggu As Integer = 0
        Dim ditugaskan As Integer = 0
        Dim selesai As Integer = 0

        Integer.TryParse(Convert.ToString(barisTotal("total")), total)
        Integer.TryParse(Convert.ToString(barisTotal("menunggu")), menunggu)
        Integer.TryParse(Convert.ToString(barisTotal("ditugaskan")), ditugaskan)
        Integer.TryParse(Convert.ToString(barisTotal("selesai")), selesai)

        lblNilaiRekap1.Text = total.ToString()
        lblNilaiRekap2.Text = menunggu.ToString()
        lblNilaiRekap3.Text = ditugaskan.ToString()
        lblNilaiRekap4.Text = selesai.ToString()
    End Sub

    Private Sub btnEkspor_Click(sender As Object, e As EventArgs) Handles btnEkspor.Click
        If Not ModSession.HarusRole("Admin") Then Exit Sub

        If dgvRekap.Rows.Count = 0 Then
            MessageBox.Show("Tidak ada data rekap untuk diekspor.", "Ekspor CSV", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        Dim folderDokumen As String = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
        Dim filePath As String = Path.Combine(folderDokumen, "rekap.csv")
        Dim writer As StreamWriter = Nothing

        Try
            writer = New StreamWriter(filePath, False, Encoding.UTF8)
            writer.WriteLine("sep=;")

            ' Tulis header kolom
            Dim listHeader As New List(Of String)
            For Each col As DataGridViewColumn In dgvRekap.Columns
                If col.Visible Then
                    listHeader.Add(col.HeaderText)
                End If
            Next
            writer.WriteLine(String.Join(";", listHeader))

            ' Tulis isi baris data
            For Each baris As DataGridViewRow In dgvRekap.Rows
                If baris.IsNewRow Then Continue For

                Dim listIsi As New List(Of String)
                For Each sel As DataGridViewCell In baris.Cells
                    If dgvRekap.Columns(sel.ColumnIndex).Visible Then
                        Dim teks As String = Convert.ToString(sel.Value).Replace("""", """""")
                        listIsi.Add("""" & teks & """")
                    End If
                Next
                writer.WriteLine(String.Join(";", listIsi))
            Next

            MessageBox.Show("File berhasil disimpan di Documents: " & filePath, "Ekspor CSV", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Catch ex As Exception
            MessageBox.Show("Gagal mengekspor file CSV. Pastikan file tidak sedang dibuka di Excel." & vbCrLf & ex.Message, "Ekspor CSV", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Finally
            If writer IsNot Nothing Then
                writer.Close()
            End If
        End Try
    End Sub

    Private ReadOnly fontTotal As New Font("Segoe UI Semibold", 9.75F)

    ' Baris TOTAL ditebalkan supaya mudah dibaca
    Private Sub dgvRekap_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgvRekap.CellFormatting
        If e.RowIndex < 0 OrElse Not dgvRekap.Columns.Contains("lokasi") Then Exit Sub
        If Convert.ToString(dgvRekap.Rows(e.RowIndex).Cells("lokasi").Value) = "TOTAL" Then
            e.CellStyle.Font = fontTotal
            e.CellStyle.BackColor = Color.FromArgb(241, 245, 249)
        End If
    End Sub
End Class
