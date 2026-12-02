Option Strict On
Option Explicit On

' =====================================================================
' ModDataMaster (versi Supabase)
' Data pilihan yang dikelola admin di menu "Kelola Data Master":
' Lokasi (mis. FMIPA), Unit (mis. 5), dan Fasilitas.
' Semua perubahan lewat fungsi fc_* (hanya admin). Ganti nama lokasi/unit
' ikut memperbarui laporan lama di database.
' =====================================================================
Public Module ModDataMaster
    ' Hasil fungsi fc_simpan_*: 1 berhasil, 0 nama sudah ada, 2 kode sudah ada, -1 gagal.
    ' Untuk data kembar, SqlStateTerakhir diisi "23505" (dipakai form untuk menandai kolom).
    Private Function HasilSimpan(kode As Integer) As Boolean
        If kode = 1 Then Return True
        If kode = 0 OrElse kode = 2 Then ModKoneksi.SqlStateTerakhir = "23505"
        If kode = -1 AndAlso ModKoneksi.RpcBerhasil Then
            MessageBox.Show("Data tidak valid atau sudah tidak ada. Muat ulang halaman.", "Kelola Data Master", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
        Return False
    End Function

    ' ============================== LOKASI ==============================
    Public Function AmbilLokasi(cari As String) As DataTable
        If Not ModSession.HarusRole("Admin") Then Return New DataTable()
        Return ModKoneksi.RpcTabel("fc_ambil_lokasi", "id,nama_lokasi,keterangan,aktif,status_aktif,jumlah_unit", "p_cari", If(cari, "").Trim())
    End Function

    Public Function TambahLokasi(nama As String, keterangan As String, aktif As Boolean) As Boolean
        Return UbahLokasi(0, nama, keterangan, aktif)
    End Function

    Public Function UbahLokasi(id As Integer, nama As String, keterangan As String, aktif As Boolean) As Boolean
        If Not ModSession.HarusRole("Admin") Then Return False
        Return HasilSimpan(ModKoneksi.RpcInteger("fc_simpan_lokasi", -1, "p_id", id, "p_nama", nama.Trim(),
                                                 "p_keterangan", If(keterangan, ""), "p_aktif", aktif))
    End Function

    ' Unit di dalam lokasi ikut terhapus. Laporan lama tidak terpengaruh (menyimpan nama sebagai teks).
    Public Function HapusLokasi(id As Integer) As Boolean
        If Not ModSession.HarusRole("Admin") Then Return False
        Return ModKoneksi.RpcBoolean("fc_hapus_lokasi", "p_id", id)
    End Function

    ' Daftar lokasi (id + nama) untuk ComboBox di halaman Unit
    Public Function TabelPilihanLokasi() As DataTable
        If Not ModSession.HarusRole("Admin") Then Return New DataTable()
        Return ModKoneksi.RpcTabel("fc_pilihan_lokasi", "id,nama_lokasi")
    End Function

    ' ============================== UNIT ==============================
    Public Function AmbilUnit(cari As String) As DataTable
        If Not ModSession.HarusRole("Admin") Then Return New DataTable()
        Return ModKoneksi.RpcTabel("fc_ambil_unit", "id,lokasi_id,nama_unit,nama_lokasi,keterangan,aktif,status_aktif", "p_cari", If(cari, "").Trim())
    End Function

    Public Function TambahUnit(lokasiId As Integer, nama As String, keterangan As String, aktif As Boolean) As Boolean
        Return UbahUnit(0, lokasiId, nama, keterangan, aktif)
    End Function

    Public Function UbahUnit(id As Integer, lokasiId As Integer, nama As String, keterangan As String, aktif As Boolean) As Boolean
        If Not ModSession.HarusRole("Admin") Then Return False
        Return HasilSimpan(ModKoneksi.RpcInteger("fc_simpan_unit", -1, "p_id", id, "p_lokasi_id", lokasiId, "p_nama", nama.Trim(),
                                                 "p_keterangan", If(keterangan, ""), "p_aktif", aktif))
    End Function

    Public Function HapusUnit(id As Integer) As Boolean
        If Not ModSession.HarusRole("Admin") Then Return False
        Return ModKoneksi.RpcBoolean("fc_hapus_unit", "p_id", id)
    End Function

    ' ============================== FASILITAS ==============================
    Public Function AmbilFasilitas(cari As String) As DataTable
        If Not ModSession.HarusRole("Admin") Then Return New DataTable()
        Return ModKoneksi.RpcTabel("fc_ambil_fasilitas", "id,kode_fasilitas,nama_fasilitas,lokasi,keterangan,aktif,status_aktif", "p_cari", If(cari, "").Trim())
    End Function

    ' Nama fasilitas dipakai pelapor untuk memilih, jadi tidak boleh kembar (huruf besar/kecil diabaikan)
    Public Function NamaFasilitasDipakai(nama As String, Optional idKecuali As Integer = 0) As Boolean
        Dim hasil As Object = ModKoneksi.RpcNilaiDiam("fc_nama_fasilitas_dipakai", "p_nama", If(nama, "").Trim(), "p_id", idKecuali)
        Return TypeOf hasil Is Boolean AndAlso DirectCast(hasil, Boolean)
    End Function

    Public Function TambahFasilitas(kode As String, nama As String, keterangan As String, aktif As Boolean) As Boolean
        Return UbahFasilitas(0, kode, nama, keterangan, aktif)
    End Function

    Public Function UbahFasilitas(id As Integer, kode As String, nama As String, keterangan As String, aktif As Boolean) As Boolean
        If Not ModSession.HarusRole("Admin") Then Return False
        Return HasilSimpan(ModKoneksi.RpcInteger("fc_simpan_fasilitas", -1, "p_id", id, "p_kode", If(kode, "").Trim(),
                                                 "p_nama", nama.Trim(), "p_keterangan", If(keterangan, ""), "p_aktif", aktif))
    End Function

    ' Fasilitas yang sudah dipakai laporan tidak dihapus (form menawarkan nonaktifkan)
    Public Function HapusFasilitas(id As Integer) As Boolean
        If Not ModSession.HarusRole("Admin") Then Return False
        Return ModKoneksi.RpcBoolean("fc_hapus_fasilitas", "p_id", id)
    End Function

    Public Function NonaktifkanFasilitas(id As Integer) As Boolean
        If Not ModSession.HarusRole("Admin") Then Return False
        Return ModKoneksi.RpcBoolean("fc_nonaktifkan_fasilitas", "p_id", id)
    End Function

    ' Jumlah laporan yang memakai fasilitas (-1 bila gagal dibaca)
    Public Function JumlahLaporanFasilitas(id As Integer) As Integer
        Return ModKoneksi.RpcInteger("fc_jumlah_laporan_fasilitas", -1, "p_id", id)
    End Function

    ' ====================== RINGKASAN & PILIHAN FORM LAPORAN ======================
    ' Jumlah data master untuk kartu Ringkasan: lokasi, unit, fasilitas aktif, fasilitas nonaktif
    Public Function HitungRingkasan() As Integer()
        Dim hasil As Integer() = {0, 0, 0, 0}
        Dim baris As DataRow = ModKoneksi.RpcBarisDiam("fc_ringkasan_master")
        If baris Is Nothing Then Return hasil
        Dim kolom As String() = {"lokasi", "unit", "fasilitas_aktif", "fasilitas_nonaktif"}
        For i As Integer = 0 To 3
            If baris.Table.Columns.Contains(kolom(i)) Then hasil(i) = ModKoneksi.KeInteger(baris(kolom(i)), 0)
        Next
        Return hasil
    End Function

    Private Function DaftarTeks(dt As DataTable) As List(Of String)
        Dim daftar As New List(Of String)()
        If dt Is Nothing OrElse Not dt.Columns.Contains("nilai") Then Return daftar
        For Each row As DataRow In dt.Rows
            daftar.Add(Convert.ToString(row("nilai")).Trim())
        Next
        Return daftar
    End Function

    Public Function DaftarNamaLokasi() As List(Of String)
        If Not ModSession.HarusRole("Mahasiswa", "Admin") Then Return New List(Of String)()
        Return DaftarTeks(ModKoneksi.RpcTabel("fc_nama_lokasi_aktif", "nilai"))
    End Function

    ' Unit aktif di lokasi terpilih
    Public Function DaftarNamaUnit(namaLokasi As String) As List(Of String)
        If Not ModSession.HarusRole("Mahasiswa", "Admin") Then Return New List(Of String)()
        If namaLokasi Is Nothing OrElse namaLokasi.Trim() = "" Then Return New List(Of String)()
        Return DaftarTeks(ModKoneksi.RpcTabel("fc_nama_unit", "nilai", "p_lokasi", namaLokasi, "p_aktif", True))
    End Function

    ' Unit yang dinonaktifkan admin di lokasi terpilih (tidak ditawarkan ke pelapor)
    Public Function DaftarNamaUnitNonaktif(namaLokasi As String) As List(Of String)
        If namaLokasi Is Nothing OrElse namaLokasi.Trim() = "" Then Return New List(Of String)()
        Return DaftarTeks(ModKoneksi.RpcTabel("fc_nama_unit", "nilai", "p_lokasi", namaLokasi, "p_aktif", False))
    End Function
End Module
