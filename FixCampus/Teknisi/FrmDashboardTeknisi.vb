Option Strict On
Option Explicit On

Public Class FrmDashboardTeknisi
    Private btnBeranda As Button
    Private btnTugas As Button
    Private btnProfil As Button

    Public Sub New()
        InitializeComponent()
        SiapkanMenu()
    End Sub

    Public Sub New(frmLogin As FrmLogin)
        Me.New()
        Me.formLogin = frmLogin
    End Sub

    Protected Overrides ReadOnly Property RoleDiharapkan As String
        Get
            Return "Teknisi"
        End Get
    End Property

    Private Sub SiapkanMenu()
        JudulBeranda = "Dashboard Teknisi"
        SubJudulBeranda = "Ringkasan tugas perbaikan yang diberikan kepada Anda"
        lblLaporanTerbaru.Text = "Tugas Terbaru"
        lblPetunjukTabel.Text = "Klik salah satu tugas untuk membuka halaman Tugas Perbaikan."

        ' Kolom tabel beranda untuk teknisi
        colTanggal.Visible = False
        colPelapor.Visible = False
        colTarget.Visible = True

        ' Teknisi hanya memegang laporan Ditugaskan atau Selesai, jadi filter status disesuaikan
        cboFilterStatus.Items.Clear()
        cboFilterStatus.Items.AddRange(New Object() {"Semua", ModLaporan.StatusDitugaskan, ModLaporan.StatusSelesai})
        cboFilterStatus.SelectedIndex = 0

        TambahJudulMenu("Utama")
        btnBeranda = TambahMenu("Dashboard", "beranda", AddressOf TampilkanBeranda)
        JadikanMenuBeranda(btnBeranda)

        TambahJudulMenu("Pekerjaan")
        btnTugas = TambahMenu("Tugas Perbaikan", "perbaiki", Sub() BukaTugas(0))

        TambahJudulMenu("Akun")
        btnProfil = TambahMenu("Profil Saya", "profil", AddressOf BukaProfil)
    End Sub

    Protected Overrides Sub MuatBeranda()
        Dim dt As DataTable = ModLaporan.AmbilLaporan("", "Semua")
        Dim total As Integer = 0
        Dim perlu As Integer = 0
        Dim selesai As Integer = 0
        Dim terlambat As Integer = 0

        If dt IsNot Nothing Then
            For Each row As DataRow In dt.Rows
                total += 1
                Dim status As String = Convert.ToString(row("status"))
                If status = ModLaporan.StatusSelesai Then
                    selesai += 1
                ElseIf status = ModLaporan.StatusDitugaskan Then
                    perlu += 1
                    If Not row.IsNull("tanggal_target") AndAlso Convert.ToDateTime(row("tanggal_target")).Date < Date.Today Then
                        terlambat += 1
                    End If
                End If
            Next
        End If

        AturKartu(1, "Total Tugas", total, "daftar", ModTema.WarnaUtamaMuda, ModTema.WarnaUtama)
        AturKartu(2, "Perlu Dikerjakan", perlu, "perbaiki", ModTema.WarnaUnguMuda, ModTema.WarnaUngu)
        AturKartu(3, "Lewat Target", terlambat, "peringatan", ModTema.WarnaBahayaMuda, ModTema.WarnaBahaya)
        AturKartu(4, "Selesai", selesai, "selesai", ModTema.WarnaSuksesMuda, ModTema.WarnaSukses)
        MuatTabelTerbaru()
    End Sub

    Protected Overrides Sub LaporanDiklik(laporanId As Integer)
        BukaTugas(laporanId)
    End Sub

    Private Sub BukaTugas(laporanId As Integer)
        If Not ModSession.HarusRole("Teknisi") Then Exit Sub
        TampilkanForm(New FrmTugasTeknisi(laporanId), "Tugas Perbaikan",
                      "Pilih tugas, tulis catatan perbaikan, lampirkan foto bukti, lalu tandai selesai", btnTugas)
    End Sub

    Private Sub BukaProfil()
        TampilkanForm(New FrmProfil(), "Profil Saya", "Informasi akun dan pengaturan kata sandi", btnProfil)
    End Sub
End Class
