Option Strict On
Option Explicit On

' =====================================================================
' FrmManajemenLaporanAdmin
' Daftar semua laporan. Tindakan admin (prioritas, verifikasi, tolak)
' tidak lagi di halaman ini, tetapi di jendela FrmDetailLaporan yang
' muncul saat salah satu laporan diklik.
' =====================================================================
Public Class FrmManajemenLaporanAdmin
    Private ReadOnly bsLaporan As New BindingSource()
    Private ReadOnly laporanAwal As Integer
    Private sedangMemuat As Boolean = False

    Public Sub New()
        Me.New(0)
    End Sub

    ' laporanIdAwal > 0: laporan yang diklik di dashboard langsung dipilih & dibuka
    Public Sub New(laporanIdAwal As Integer)
        InitializeComponent()
        laporanAwal = laporanIdAwal
        ModTema.TerapkanTema(Me)
        cboFilterStatus.Items.AddRange(ModLaporan.DaftarFilterStatus)
        cboFilterStatus.SelectedIndex = 0
    End Sub

    Private Sub FrmManajemenLaporanAdmin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If Not ModSession.HarusRole("Admin") Then
            Me.Enabled = False
            Exit Sub
        End If

        MuatData()
        If laporanAwal > 0 Then
            ' Dipilih & dibuka setelah halaman selesai tampil
            BeginInvoke(New Action(Sub()
                                       ModLaporan.PilihBaris(dgvLaporan, laporanAwal)
                                       BukaDetail(laporanAwal)
                                   End Sub))
        End If
    End Sub

    Private Sub btnCari_Click(sender As Object, e As EventArgs) Handles btnCari.Click, btnRefresh.Click, cboFilterStatus.SelectionChangeCommitted
        If Not ModSession.HarusRole("Admin") Then Exit Sub
        MuatData()
    End Sub

    Private Sub txtCari_KeyDown(sender As Object, e As KeyEventArgs) Handles txtCari.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            MuatData()
        End If
    End Sub

    Private Sub MuatData()
        Dim dt As DataTable = ModLaporan.AmbilLaporan(txtCari.Text, cboFilterStatus.Text)
        If dt Is Nothing Then Exit Sub

        sedangMemuat = True
        bsLaporan.DataSource = dt
        dgvLaporan.AutoGenerateColumns = False
        dgvLaporan.DataSource = bsLaporan
        dgvLaporan.ClearSelection()
        sedangMemuat = False
        lblJumlahLaporan.Text = dt.Rows.Count.ToString() & " laporan"
    End Sub

    ' Klik salah satu laporan -> muncul jendela informasi + tindakan admin
    Private Sub dgvLaporan_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvLaporan.CellClick
        If e.RowIndex < 0 OrElse sedangMemuat Then Exit Sub
        Dim id As Integer = ModLaporan.IdDariBaris(dgvLaporan, e.RowIndex)
        ' BeginInvoke: tabel selesai memproses klik dulu, baru jendela detail dibuka
        If id > 0 Then BeginInvoke(New Action(Sub() BukaDetail(id)))
    End Sub

    Private Sub dgvLaporan_KeyDown(sender As Object, e As KeyEventArgs) Handles dgvLaporan.KeyDown
        If e.KeyCode = Keys.Enter AndAlso dgvLaporan.CurrentRow IsNot Nothing Then
            e.SuppressKeyPress = True
            BukaDetail(ModLaporan.IdDariBaris(dgvLaporan, dgvLaporan.CurrentRow.Index))
        End If
    End Sub

    Private Sub BukaDetail(laporanId As Integer)
        If laporanId <= 0 OrElse IsDisposed Then Exit Sub
        Try
            Using frm As New FrmDetailLaporan(laporanId)
                frm.ShowDialog(Me)
                If frm.AdaPerubahan Then
                    MuatData()
                    ModLaporan.PilihBaris(dgvLaporan, laporanId)
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("Detail laporan tidak dapat dibuka." & vbCrLf & ex.Message, "Manajemen Laporan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub
End Class
