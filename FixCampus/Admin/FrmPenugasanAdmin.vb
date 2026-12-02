Option Strict On
Option Explicit On

Public Class FrmPenugasanAdmin
    Private ReadOnly bsLaporan As New BindingSource()

    Public Sub New()
        InitializeComponent()
        ModTema.TerapkanTema(Me)
        dgvLaporanTerverifikasi.ScrollBars = ScrollBars.Vertical
        dgvLaporanTerverifikasi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    End Sub

    Private Sub FrmPenugasanAdmin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If Not ModSession.HarusRole("Admin") Then
            Me.Enabled = False
            Exit Sub
        End If
        MuatLaporan()
    End Sub

    Private Sub MuatLaporan()
        ' Laporan Diverifikasi + laporan Ditugaskan yang teknisinya sudah nonaktif (perlu pengganti)
        Dim dt As DataTable = ModLaporan.AmbilLaporanSiapDitugaskan()
        If dt Is Nothing Then Exit Sub

        bsLaporan.DataSource = dt
        dgvLaporanTerverifikasi.AutoGenerateColumns = False
        dgvLaporanTerverifikasi.DataSource = bsLaporan
        lblJudulTabel.Text = "Laporan Siap Ditugaskan (" & dt.Rows.Count.ToString() & ")"

        If dt.Rows.Count = 0 Then
            dgvLaporanTerverifikasi.ClearSelection()
            lblKodeTerpilih.Text = "Belum ada laporan yang siap ditugaskan"
            lblRingkasanTerpilih.Text = "Laporan yang sudah diverifikasi oleh admin akan muncul di sini."
            btnTugaskan.Enabled = False
        Else
            If dgvLaporanTerverifikasi.Rows.Count > 0 Then
                dgvLaporanTerverifikasi.CurrentCell = dgvLaporanTerverifikasi.Rows(0).Cells("colKode")
                dgvLaporanTerverifikasi.Rows(0).Selected = True
            End If
            TampilkanTerpilih()
        End If
    End Sub

    Private Sub dgvLaporanTerverifikasi_SelectionChanged(sender As Object, e As EventArgs) Handles dgvLaporanTerverifikasi.SelectionChanged
        TampilkanTerpilih()
    End Sub

    Private Sub dgvLaporanTerverifikasi_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvLaporanTerverifikasi.CellDoubleClick
        If e.RowIndex < 0 Then Exit Sub
        BukaFormPenugasan()
    End Sub

    Private Sub TampilkanTerpilih()
        Dim baris As DataRowView = Nothing
        If dgvLaporanTerverifikasi.CurrentRow IsNot Nothing Then
            baris = TryCast(dgvLaporanTerverifikasi.CurrentRow.DataBoundItem, DataRowView)
        End If

        If baris Is Nothing Then
            lblKodeTerpilih.Text = "Belum ada laporan dipilih"
            lblRingkasanTerpilih.Text = "Pilih salah satu laporan terverifikasi untuk membuat penugasan."
            btnTugaskan.Enabled = False
            Exit Sub
        End If

        lblKodeTerpilih.Text = Convert.ToString(baris("kode_laporan")) & "  ·  Prioritas " & Convert.ToString(baris("prioritas"))
        lblRingkasanTerpilih.Text = Convert.ToString(baris("fasilitas")) & "  ·  " & ModLaporan.TeksLokasi(baris)
        If PerluPengganti(baris) Then
            lblKodeTerpilih.Text &= "  ·  perlu teknisi pengganti"
            lblRingkasanTerpilih.Text &= vbCrLf & "Teknisi sebelumnya (" & Convert.ToString(baris("teknisi")) & ") sudah tidak aktif."
        End If
        btnTugaskan.Enabled = True
    End Sub

    Private Sub btnTugaskan_Click(sender As Object, e As EventArgs) Handles btnTugaskan.Click
        BukaFormPenugasan()
    End Sub

    Private Sub BukaFormPenugasan()
        If Not ModSession.HarusRole("Admin") Then Exit Sub

        Dim baris As DataRowView = Nothing
        If dgvLaporanTerverifikasi.CurrentRow IsNot Nothing Then
            baris = TryCast(dgvLaporanTerverifikasi.CurrentRow.DataBoundItem, DataRowView)
        End If
        If baris Is Nothing Then
            MessageBox.Show("Pilih laporan yang ingin ditugaskan terlebih dahulu.", "Penugasan Teknisi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        Dim idLaporan As Integer = 0
        If Not Integer.TryParse(Convert.ToString(baris("id")), idLaporan) OrElse idLaporan <= 0 Then
            MessageBox.Show("Data laporan yang dipilih tidak valid.", "Penugasan Teknisi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim kode As String = Convert.ToString(baris("kode_laporan"))
        Dim fasilitas As String = Convert.ToString(baris("fasilitas"))
        Dim lokasi As String = ModLaporan.TeksLokasi(baris)
        Dim prioritas As String = Convert.ToString(baris("prioritas"))
        Dim deskripsi As String = Convert.ToString(baris("deskripsi"))

        Dim teknisiLama As String = If(PerluPengganti(baris), Convert.ToString(baris("teknisi")), "")
        Using frm As New FrmDialogPenugasanAdmin(idLaporan, kode, fasilitas, lokasi, prioritas, deskripsi, teknisiLama)
            Dim pemilik As Form = Nothing
            If Me.Parent IsNot Nothing Then pemilik = Me.Parent.FindForm()

            Dim hasil As DialogResult
            If pemilik IsNot Nothing AndAlso pemilik IsNot Me Then
                hasil = frm.ShowDialog(pemilik)
            Else
                hasil = frm.ShowDialog()
            End If

            If hasil = DialogResult.OK Then MuatLaporan()
        End Using
    End Sub

    ' Laporan yang sudah Ditugaskan muncul di sini hanya bila teknisinya nonaktif
    Private Shared Function PerluPengganti(baris As DataRowView) As Boolean
        Return baris IsNot Nothing AndAlso Convert.ToString(baris("status")) = ModLaporan.StatusDitugaskan
    End Function

    ' Baris yang perlu teknisi pengganti diberi warna kuning muda
    Private Sub dgvLaporanTerverifikasi_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgvLaporanTerverifikasi.CellFormatting
        If e.RowIndex < 0 Then Exit Sub
        Dim baris As DataRowView = TryCast(dgvLaporanTerverifikasi.Rows(e.RowIndex).DataBoundItem, DataRowView)
        If PerluPengganti(baris) Then
            e.CellStyle.BackColor = ModTema.WarnaPeringatanMuda
            e.CellStyle.ForeColor = ModTema.WarnaTeks
        End If
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        If Not ModSession.HarusRole("Admin") Then Exit Sub
        MuatLaporan()
    End Sub
End Class
