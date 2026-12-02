Option Strict On
Option Explicit On

Public Class FrmDashboardAdmin
    Private btnBeranda As Button
    Private btnManajemen As Button
    Private btnPenugasan As Button
    Private btnRekap As Button
    Private btnDataMaster As Button
    Private btnPengguna As Button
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
            Return "Admin"
        End Get
    End Property

    Private Sub SiapkanMenu()
        JudulBeranda = "Dashboard Admin"
        SubJudulBeranda = "Ringkasan pengelolaan laporan dan fasilitas kampus"
        lblPetunjukTabel.Text = "Klik salah satu laporan untuk langsung membuka Manajemen Laporan beserta tindakan admin."

        ' Kolom tabel beranda untuk admin

        TambahJudulMenu("Utama")
        btnBeranda = TambahMenu("Dashboard", "beranda", AddressOf TampilkanBeranda)
        JadikanMenuBeranda(btnBeranda)

        TambahJudulMenu("Laporan")
        btnManajemen = TambahMenu("Manajemen Laporan", "daftar", Sub() BukaManajemenLaporan(0))
        btnPenugasan = TambahMenu("Penugasan Teknisi", "tugaskan", AddressOf BukaPenugasan)
        btnRekap = TambahMenu("Rekap Laporan", "grafik", AddressOf BukaRekap)

        TambahJudulMenu("Pengaturan")
        btnDataMaster = TambahMenu("Kelola Data Master", "master", AddressOf BukaDataMaster)
        btnPengguna = TambahMenu("Kelola Pengguna", "pengguna", AddressOf BukaPengguna)
        btnProfil = TambahMenu("Profil Saya", "profil", AddressOf BukaProfil)
    End Sub

    Protected Overrides Sub MuatBeranda()
        Dim jumlah As Dictionary(Of String, Integer) = ModLaporan.JumlahPerStatus()
        AturKartu(1, "Total Laporan", jumlah("Total"), "dokumen", ModTema.WarnaUtamaMuda, ModTema.WarnaUtama)
        AturKartu(2, "Menunggu Verifikasi", jumlah(ModLaporan.StatusMenunggu), "jam", ModTema.WarnaPeringatanMuda, ModTema.WarnaPeringatan)
        AturKartu(3, "Sedang Ditugaskan", jumlah(ModLaporan.StatusDitugaskan), "perbaiki", ModTema.WarnaUnguMuda, ModTema.WarnaUngu)
        AturKartu(4, "Selesai Diperbaiki", jumlah(ModLaporan.StatusSelesai), "selesai", ModTema.WarnaSuksesMuda, ModTema.WarnaSukses)
        MuatTabelTerbaru()
    End Sub

    ' Klik pelapor/laporan di dashboard -> langsung ke Manajemen Laporan
    Protected Overrides Sub LaporanDiklik(laporanId As Integer)
        BukaManajemenLaporan(laporanId)
    End Sub

    Private Sub BukaManajemenLaporan(laporanId As Integer)
        If Not ModSession.HarusRole("Admin") Then Exit Sub
        TampilkanForm(New FrmManajemenLaporanAdmin(laporanId), "Manajemen Laporan",
                      "Klik laporan untuk melihat informasi lengkap dan melakukan tindakan admin", btnManajemen)
    End Sub

    Private Sub BukaPenugasan()
        If Not ModSession.HarusRole("Admin") Then Exit Sub
        TampilkanForm(New FrmPenugasanAdmin(), "Penugasan Teknisi", "Tetapkan teknisi dan target penyelesaian untuk laporan terverifikasi", btnPenugasan)
    End Sub

    Private Sub BukaRekap()
        If Not ModSession.HarusRole("Admin") Then Exit Sub
        TampilkanForm(New FrmRekapLaporanAdmin(), "Rekap Laporan", "Statistik laporan berdasarkan periode dan lokasi", btnRekap)
    End Sub

    Private Sub BukaDataMaster()
        If Not ModSession.HarusRole("Admin") Then Exit Sub
        TampilkanForm(New FrmDataMasterAdmin(), "Kelola Data Master", "Atur pilihan lokasi, unit, dan fasilitas", btnDataMaster)
    End Sub

    Private Sub BukaPengguna()
        If Not ModSession.HarusRole("Admin") Then Exit Sub
        TampilkanForm(New FrmPenggunaAdmin(), "Kelola Pengguna", "Kelola akun Admin, Teknisi, dan Mahasiswa", btnPengguna)
    End Sub

    Private Sub BukaProfil()
        TampilkanForm(New FrmProfil(), "Profil Saya", "Informasi akun dan pengaturan kata sandi", btnProfil)
    End Sub
End Class
