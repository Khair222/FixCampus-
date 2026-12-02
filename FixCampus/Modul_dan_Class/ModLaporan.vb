Option Strict On
Option Explicit On

Imports System.Collections.Generic
Imports System
Imports System.Data
Imports System.Windows.Forms

' =====================================================================
' ModLaporan (versi Supabase)
' Semua data laporan diambil & diubah lewat fungsi fc_* di database.
' Batas data per role (mahasiswa: laporannya, teknisi: tugasnya, admin: semua)
' dan alur status diperiksa DI DATABASE, bukan hanya di aplikasi.
' =====================================================================
Public Module ModLaporan
    Public Const StatusMenunggu As String = "Menunggu"
    Public Const StatusDiverifikasi As String = "Diverifikasi"
    Public Const StatusDitugaskan As String = "Ditugaskan"
    Public Const StatusSelesai As String = "Selesai"
    Public Const StatusDitolak As String = "Ditolak"

    Public ReadOnly DaftarStatus As String() = {StatusMenunggu, StatusDiverifikasi, StatusDitugaskan, StatusSelesai, StatusDitolak}
    Public ReadOnly DaftarFilterStatus As String() = {"Semua", StatusMenunggu, StatusDiverifikasi, StatusDitugaskan, StatusSelesai, StatusDitolak}
    Public Property KodeLaporanTerakhir As String = ""

    ' Kolom data laporan (sama untuk semua tabel & halaman detail)
    Private Const KolomLaporan As String =
        "id,kode_laporan,pelapor_id,pelapor,fasilitas_id,fasilitas,lokasi,unit,ruangan,tempat,lokasi_detail,deskripsi," &
        "tanggal_laporan,prioritas,status,alasan_penolakan,teknisi_id,teknisi,teknisi_aktif,tanggal_target,catatan_admin," &
        "catatan_perbaikan,waktu_selesai,ada_foto,ada_foto_kerusakan,dibuat_pada"

    Public Function AmbilLaporan(cari As String, status As String) As DataTable
        If status Is Nothing OrElse status.Trim() = "" Then status = "Semua"
        Return ModKoneksi.RpcTabel("fc_ambil_laporan", KolomLaporan, "p_cari", If(cari, "").Trim(), "p_status", status)
    End Function

    ' Daftar untuk menu Penugasan Teknisi (khusus admin):
    '  - laporan Diverifikasi yang belum punya teknisi, dan
    '  - laporan Ditugaskan yang teknisinya sudah nonaktif (perlu teknisi pengganti).
    Public Function AmbilLaporanSiapDitugaskan() As DataTable
        If ModSession.Role <> "Admin" Then Return New DataTable()
        Return ModKoneksi.RpcTabel("fc_laporan_siap_ditugaskan", KolomLaporan)
    End Function

    ' Satu laporan lengkap (dipakai halaman detail)
    Public Function AmbilDetailLaporan(laporanId As Integer) As DataRow
        If laporanId <= 0 Then Return Nothing
        Return ModKoneksi.RpcBaris("fc_detail_laporan", "p_id", laporanId)
    End Function

    ' Lokasi & unit dipilih dari data master; ruangan diketik bebas oleh pelapor
    Public Function BuatLaporan(namaLokasi As String, namaUnit As String, ruangan As String, namaFasilitas As String,
                                deskripsi As String, Optional tanggalLaporan As Date = Nothing,
                                Optional fotoKerusakan As Byte() = Nothing) As Boolean
        If Not ModSession.HarusRole("Mahasiswa") Then Return False
        If tanggalLaporan = Date.MinValue Then tanggalLaporan = Date.Today
        If fotoKerusakan IsNot Nothing AndAlso fotoKerusakan.Length = 0 Then fotoKerusakan = Nothing
        If fotoKerusakan IsNot Nothing AndAlso fotoKerusakan.Length > ModFoto.UkuranMaksimumByte Then
            MessageBox.Show("Ukuran foto kerusakan terlalu besar.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If

        ' Database memeriksa lokasi/unit aktif, membuat kode laporan, dan menyimpan riwayat sekaligus
        Dim kode As Object = ModKoneksi.RpcNilai("fc_buat_laporan",
            "p_lokasi", If(namaLokasi, "").Trim(), "p_unit", If(namaUnit, "").Trim(), "p_ruangan", If(ruangan, "").Trim(),
            "p_fasilitas", If(namaFasilitas, "").Trim(), "p_deskripsi", If(deskripsi, "").Trim(),
            "p_tanggal", tanggalLaporan.Date, "p_foto", fotoKerusakan)
        If Not ModKoneksi.RpcBerhasil OrElse kode Is Nothing Then Return False
        KodeLaporanTerakhir = Convert.ToString(kode)
        Return True
    End Function

    ' Hanya laporan milik sendiri yang masih Menunggu dan belum ditugaskan
    Public Function HapusLaporanMahasiswa(laporanId As Integer) As Boolean
        If Not ModSession.HarusRole("Mahasiswa") Then Return False
        If laporanId <= 0 Then Return False
        Dim jumlah As Integer = ModKoneksi.RpcInteger("fc_hapus_laporan", -1, "p_id", laporanId)
        If jumlah = 1 Then Return True
        If jumlah = 0 Then
            MessageBox.Show("Laporan tidak dapat dihapus. Hanya laporan milik Anda yang masih berstatus Menunggu dan belum ditugaskan yang boleh dihapus.",
                "Hapus Laporan", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
        Return False
    End Function

    ' Admin: verifikasi atau tolak laporan
    Public Function UbahStatusLaporan(laporanId As Integer, statusBaru As String, keterangan As String) As Boolean
        If Not ModSession.HarusRole("Admin") Then Return False
        Return ModKoneksi.RpcBoolean("fc_ubah_status", "p_id", laporanId, "p_status", statusBaru, "p_keterangan", If(keterangan, ""))
    End Function

    ' Admin menugaskan teknisi untuk laporan Diverifikasi, atau mengganti teknisi pada laporan
    ' Ditugaskan (mis. teknisi lama dinonaktifkan). Penggantian dicatat di riwayat status.
    Public Function TugaskanTeknisi(laporanId As Integer, teknisiId As Integer, target As Date, catatan As String) As Boolean
        If Not ModSession.HarusRole("Admin") Then Return False
        If target.Date < Date.Today Then
            MessageBox.Show("Tanggal target tidak boleh di masa lalu.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return False
        End If
        Return ModKoneksi.RpcBoolean("fc_tugaskan_teknisi", "p_id", laporanId, "p_teknisi", teknisiId,
                                     "p_target", target.Date, "p_catatan", If(catatan, ""))
    End Function

    ' Teknisi menyelesaikan tugas, wajib dengan catatan & foto bukti
    Public Function SelesaikanPekerjaan(laporanId As Integer, catatan As String, fotoBukti As Byte()) As Boolean
        If Not ModSession.HarusRole("Teknisi") Then Return False
        If catatan Is Nothing OrElse catatan.Trim().Length < 10 Then Return False
        If fotoBukti Is Nothing OrElse fotoBukti.Length = 0 Then Return False
        Return ModKoneksi.RpcBoolean("fc_selesaikan_tugas", "p_id", laporanId, "p_catatan", catatan.Trim(), "p_foto", fotoBukti)
    End Function

    ' Foto bukti hanya bisa dibuka admin, teknisi yang bertugas, dan pelapor pemilik laporan
    Public Function AmbilFotoBukti(laporanId As Integer) As Byte()
        If laporanId <= 0 Then Return Nothing
        Return Base64KeBytes(ModKoneksi.RpcNilai("fc_foto_bukti", "p_id", laporanId))
    End Function

    ' Foto kerusakan yang dilampirkan pelapor saat membuat laporan
    Public Function AmbilFotoKerusakan(laporanId As Integer) As Byte()
        If laporanId <= 0 Then Return Nothing
        Return Base64KeBytes(ModKoneksi.RpcNilai("fc_foto_kerusakan", "p_id", laporanId))
    End Function

    Private Function Base64KeBytes(nilai As Object) As Byte()
        Dim teks As String = TryCast(nilai, String)
        If String.IsNullOrWhiteSpace(teks) Then Return Nothing
        Try
            Return Convert.FromBase64String(teks.Replace(vbLf, "").Replace(vbCr, ""))
        Catch ex As FormatException
            Return Nothing
        End Try
    End Function

    Public Function UbahPrioritas(laporanId As Integer, prioritas As String) As Boolean
        If Not ModSession.HarusRole("Admin") Then Return False
        If prioritas <> "Rendah" AndAlso prioritas <> "Sedang" AndAlso prioritas <> "Tinggi" Then Return False
        Return ModKoneksi.RpcBoolean("fc_ubah_prioritas", "p_id", laporanId, "p_prioritas", prioritas)
    End Function

    ' Rekap per lokasi untuk halaman Rekap Laporan (admin)
    Public Function AmbilRekap(dari As Date, sampai As Date, status As String) As DataTable
        If Not ModSession.HarusRole("Admin") Then Return Nothing
        Return ModKoneksi.RpcTabel("fc_rekap", "lokasi,menunggu,diverifikasi,ditugaskan,selesai,ditolak,total",
                                   "p_dari", dari.Date, "p_sampai", sampai.Date, "p_status", If(status, "Semua"))
    End Function

    Public Function AmbilRiwayatStatus(laporanId As Integer) As List(Of ClsRiwayatStatus)
        Dim daftar As New List(Of ClsRiwayatStatus)()
        If Not ModSession.HarusRole("Mahasiswa", "Admin", "Teknisi") Then Return daftar
        Dim dt As DataTable = ModKoneksi.RpcTabel("fc_riwayat_status", "id,laporan_id,status_lama,status_baru,keterangan,nama_lengkap,waktu_perubahan",
                                                  "p_id", laporanId)
        If dt Is Nothing Then Return daftar
        For Each row As DataRow In dt.Rows
            daftar.Add(New ClsRiwayatStatus With {.Id = Convert.ToInt32(row("id")), .LaporanId = Convert.ToInt32(row("laporan_id")), .StatusLama = Convert.ToString(row("status_lama")), .StatusBaru = Convert.ToString(row("status_baru")), .Keterangan = Convert.ToString(row("keterangan")), .NamaPengubah = If(row.IsNull("nama_lengkap"), "Sistem", Convert.ToString(row("nama_lengkap"))), .WaktuPerubahan = WaktuLokal(row("waktu_perubahan"))})
        Next
        Return daftar
    End Function

    ' Riwayat status dalam bentuk DataTable untuk ditampilkan di tabel
    Public Function TabelRiwayatStatus(laporanId As Integer) As DataTable
        Dim dt As New DataTable()
        dt.Columns.Add("status_lama")
        dt.Columns.Add("status_baru")
        dt.Columns.Add("keterangan")
        dt.Columns.Add("nama_pengubah")
        dt.Columns.Add("waktu_perubahan", GetType(Date))
        If laporanId <= 0 Then Return dt
        For Each item As ClsRiwayatStatus In AmbilRiwayatStatus(laporanId)
            dt.Rows.Add(item.StatusLama, item.StatusBaru, item.Keterangan, item.NamaPengubah, item.WaktuPerubahan)
        Next
        Return dt
    End Function

    Public Function HitungPerStatus() As DataTable
        If Not ModSession.HarusRole("Admin", "Mahasiswa", "Teknisi") Then Return New DataTable()
        Return ModKoneksi.RpcTabel("fc_hitung_per_status", "status,jumlah")
    End Function

    ' Mengubah hasil HitungPerStatus menjadi kamus status -> jumlah
    Public Function JumlahPerStatus() As Dictionary(Of String, Integer)
        Dim hasil As New Dictionary(Of String, Integer)(StringComparer.OrdinalIgnoreCase)
        For Each s As String In DaftarStatus
            hasil(s) = 0
        Next
        hasil("Total") = 0
        Dim dt As DataTable = HitungPerStatus()
        If dt Is Nothing Then Return hasil
        For Each row As DataRow In dt.Rows
            Dim jml As Integer = 0
            Integer.TryParse(Convert.ToString(row("jumlah")), jml)
            Dim status As String = Convert.ToString(row("status"))
            If hasil.ContainsKey(status) Then
                hasil(status) += jml
            Else
                hasil(status) = jml
            End If
            hasil("Total") += jml
        Next
        Return hasil
    End Function

    Public Function AmbilDaftarFasilitas() As List(Of ClsFasilitas)
        If Not ModSession.HarusRole("Mahasiswa", "Admin") Then Return New List(Of ClsFasilitas)()
        Dim daftar As New List(Of ClsFasilitas)()
        Dim dt As DataTable = ModKoneksi.RpcTabel("fc_daftar_fasilitas_aktif", "id,kode_fasilitas,nama_fasilitas,lokasi,keterangan,aktif")
        If dt Is Nothing Then Return daftar
        For Each row As DataRow In dt.Rows
            daftar.Add(New ClsFasilitas With {.Id = Convert.ToInt32(row("id")), .KodeFasilitas = Convert.ToString(row("kode_fasilitas")), .NamaFasilitas = Convert.ToString(row("nama_fasilitas")), .Lokasi = Convert.ToString(row("lokasi")), .Keterangan = Convert.ToString(row("keterangan")), .Aktif = Convert.ToBoolean(row("aktif"))})
        Next
        Return daftar
    End Function

    ' Mengambil id laporan dari baris yang diklik di tabel
    Public Function IdDariBaris(dgv As DataGridView, rowIndex As Integer) As Integer
        If rowIndex < 0 OrElse rowIndex >= dgv.Rows.Count Then Return 0
        Dim baris As DataRowView = TryCast(dgv.Rows(rowIndex).DataBoundItem, DataRowView)
        If baris Is Nothing OrElse Not baris.Row.Table.Columns.Contains("id") Then Return 0
        Dim id As Integer = 0
        Integer.TryParse(Convert.ToString(baris("id")), id)
        Return id
    End Function

    ' Memilih baris dengan id tertentu (mis. setelah pindah dari dashboard)
    Public Sub PilihBaris(dgv As DataGridView, laporanId As Integer)
        If laporanId <= 0 Then Exit Sub
        For Each row As DataGridViewRow In dgv.Rows
            Dim baris As DataRowView = TryCast(row.DataBoundItem, DataRowView)
            If baris Is Nothing Then Continue For
            If Convert.ToString(baris("id")) = laporanId.ToString() Then
                dgv.ClearSelection()
                Dim kolomTerlihat As DataGridViewColumn = dgv.Columns.GetFirstColumn(DataGridViewElementStates.Visible)
                If kolomTerlihat IsNot Nothing Then dgv.CurrentCell = row.Cells(kolomTerlihat.Index)
                row.Selected = True
                Exit For
            End If
        Next
    End Sub
    ' Teks lokasi ringkas, mis. "Ruangan B3006  •  Unit 5  •  FMIPA" (bagian yang kosong dilewati)
    Public Function TeksLokasi(baris As DataRowView) As String
        Dim bagian As New List(Of String)()
        Dim ruangan As String = Convert.ToString(baris("ruangan"))
        Dim unit As String = Convert.ToString(baris("unit"))
        Dim lokasi As String = Convert.ToString(baris("lokasi"))
        If ruangan <> "" AndAlso ruangan <> "-" Then bagian.Add("Ruangan " & ruangan)
        If unit <> "" AndAlso unit <> "-" Then bagian.Add("Unit " & unit)
        If lokasi <> "" AndAlso lokasi <> "-" Then bagian.Add(lokasi)
        If bagian.Count = 0 Then Return "Lokasi tidak dicatat"
        Return String.Join("  •  ", bagian)
    End Function
    ' Waktu dari database ditampilkan dalam jam komputer (WIB)
    Public Function WaktuLokal(nilai As Object) As Date
        If nilai Is Nothing OrElse nilai Is DBNull.Value Then Return Date.MinValue
        Dim waktu As Date = Convert.ToDateTime(nilai)
        If waktu.Kind = DateTimeKind.Utc Then waktu = waktu.ToLocalTime()
        Return waktu
    End Function
End Module
