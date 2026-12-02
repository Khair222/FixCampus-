Option Strict On
Option Explicit On

Public Class FrmDashboardPelapor
    Private btnBeranda As Button
    Private btnBuatLaporan As Button
    Private btnRiwayat As Button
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
            Return "Mahasiswa"
        End Get
    End Property

    Private Sub SiapkanMenu()
        JudulBeranda = "Dashboard Pelapor"
        SubJudulBeranda = "Ringkasan laporan kerusakan fasilitas yang Anda kirim"
        lblLaporanTerbaru.Text = "Laporan Saya"
        lblPetunjukTabel.Text = "Klik salah satu laporan untuk melihat detail, foto kerusakan, riwayat status, dan foto bukti perbaikan."

        ' Kolom tabel beranda untuk pelapor
        colPelapor.Visible = False
        colPrioritas.Visible = False
        colTeknisi.Visible = True

        TambahJudulMenu("Utama")
        btnBeranda = TambahMenu("Dashboard", "beranda", AddressOf TampilkanBeranda)
        JadikanMenuBeranda(btnBeranda)

        TambahJudulMenu("Laporan")
        btnBuatLaporan = TambahMenu("Buat Laporan", "tambah", AddressOf BukaBuatLaporan)
        btnRiwayat = TambahMenu("Riwayat Laporan", "riwayat", AddressOf BukaRiwayat)

        TambahJudulMenu("Akun")
        btnProfil = TambahMenu("Profil Saya", "profil", AddressOf BukaProfil)
    End Sub

    Protected Overrides Sub MuatBeranda()
        Dim jumlah As Dictionary(Of String, Integer) = ModLaporan.JumlahPerStatus()
        AturKartu(1, "Total Laporan Saya", jumlah("Total"), "dokumen", ModTema.WarnaUtamaMuda, ModTema.WarnaUtama)
        AturKartu(2, "Dalam Antrean", jumlah(ModLaporan.StatusMenunggu) + jumlah(ModLaporan.StatusDiverifikasi), "jam", ModTema.WarnaPeringatanMuda, ModTema.WarnaPeringatan)
        AturKartu(3, "Sedang Diperbaiki", jumlah(ModLaporan.StatusDitugaskan), "perbaiki", ModTema.WarnaUnguMuda, ModTema.WarnaUngu)
        AturKartu(4, "Selesai", jumlah(ModLaporan.StatusSelesai), "selesai", ModTema.WarnaSuksesMuda, ModTema.WarnaSukses)
        MuatTabelTerbaru()
    End Sub

    Protected Overrides Sub LaporanDiklik(laporanId As Integer)
        Using frm As New FrmDetailLaporan(laporanId)
            frm.ShowDialog(Me)
            If frm.AdaPerubahan Then MuatBeranda()
        End Using
    End Sub

    Private Sub BukaBuatLaporan()
        If Not ModSession.HarusRole("Mahasiswa") Then Exit Sub
        TampilkanForm(New FrmBuatLaporanPelapor(), "Buat Laporan", "Isi informasi kerusakan fasilitas kampus", btnBuatLaporan)
    End Sub

    Private Sub BukaRiwayat()
        If Not ModSession.HarusRole("Mahasiswa") Then Exit Sub
        TampilkanForm(New FrmRiwayatLaporanPelapor(), "Riwayat Laporan", "Pantau perkembangan laporan yang telah dikirim", btnRiwayat)
    End Sub

    Private Sub BukaProfil()
        TampilkanForm(New FrmProfil(), "Profil Saya", "Informasi akun dan pengaturan kata sandi", btnProfil)
    End Sub
End Class
