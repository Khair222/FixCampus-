Option Strict On
Option Explicit On

' =====================================================================
' FrmDataMasterAdmin  (menggantikan menu Kelola Fasilitas & Kategori lama)
' Admin mengatur data pilihan yang muncul di form Buat Laporan:
'   Lokasi (mis. FMIPA), Unit milik lokasi (mis. 5), dan Fasilitas.
' Setiap jenis data bisa ditambah, diubah, dan dihapus.
' =====================================================================
Public Class FrmDataMasterAdmin
    Private Enum JenisData
        Lokasi
        Unit
        Fasilitas
    End Enum

    Private mode As JenisData = JenisData.Lokasi
    Private idTerpilih As Integer = 0
    Private ReadOnly bsData As New BindingSource()
    Private tlpRingkasan As TableLayoutPanel

    Public Sub New()
        InitializeComponent()
        ModTema.TerapkanTema(Me)
        ModTema.BulatkanTombol(btnTabLokasi)
        ModTema.BulatkanTombol(btnTabUnit)
        ModTema.BulatkanTombol(btnTabFasilitas)
        txtNama.MaxLength = 120
        txtKode.MaxLength = 20
        ' Kartu kanan setinggi isinya, tanpa ruang kosong di bawah
        ' Kartu ringkasan mengisi sisa kolom kanan
        tlpRingkasan = ModTema.TambahKartuRingkasan(pnlKartuFormData, "Ringkasan Data Master",
                                                    "Pilihan untuk formulir Buat Laporan.")
    End Sub

    Private Sub FrmDataMasterAdmin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If Not ModSession.HarusRole("Admin") Then
            Me.Enabled = False
            Exit Sub
        End If
        GantiMode(JenisData.Lokasi)
    End Sub

    ' ---------------------------- TAB ----------------------------
    Private Sub btnTab_Click(sender As Object, e As EventArgs) Handles btnTabLokasi.Click, btnTabUnit.Click, btnTabFasilitas.Click
        If sender Is btnTabUnit Then
            GantiMode(JenisData.Unit)
        ElseIf sender Is btnTabFasilitas Then
            GantiMode(JenisData.Fasilitas)
        Else
            GantiMode(JenisData.Lokasi)
        End If
    End Sub

    Private Function NamaJenis() As String
        Select Case mode
            Case JenisData.Unit : Return "Unit"
            Case JenisData.Fasilitas : Return "Fasilitas"
            Case Else : Return "Lokasi"
        End Select
    End Function

    Private Sub GantiMode(jenisBaru As JenisData)
        mode = jenisBaru
        ModTema.GayaTombol(btnTabLokasi, If(mode = JenisData.Lokasi, "utama", "sekunder"))
        ModTema.GayaTombol(btnTabUnit, If(mode = JenisData.Unit, "utama", "sekunder"))
        ModTema.GayaTombol(btnTabFasilitas, If(mode = JenisData.Fasilitas, "utama", "sekunder"))

        Dim nama As String = NamaJenis()
        lblJudulData.Text = "Daftar " & nama
        lblNama.Text = "Nama " & nama.ToLowerInvariant()

        Select Case mode
            Case JenisData.Unit
                lblPetunjukData.Text = "Unit menjadi pilihan setelah pelapor memilih lokasinya (mis. FMIPA -> Unit 5)."
            Case JenisData.Fasilitas
                lblPetunjukData.Text = "Fasilitas yang sudah dipakai laporan tidak bisa dihapus, tetapi bisa dinonaktifkan."
            Case Else
                lblPetunjukData.Text = "Menghapus lokasi juga menghapus unit di dalamnya. Laporan lama tetap aman."
        End Select

        Dim modeUnit As Boolean = (mode = JenisData.Unit)
        lblLokasiInduk.Visible = modeUnit
        cboLokasiInduk.Visible = modeUnit
        lblKode.Visible = (mode = JenisData.Fasilitas)
        txtKode.Visible = (mode = JenisData.Fasilitas)

        If modeUnit Then
            Dim dtLokasi As DataTable = ModDataMaster.TabelPilihanLokasi()
            cboLokasiInduk.DataSource = dtLokasi
            cboLokasiInduk.DisplayMember = "nama_lokasi"
            cboLokasiInduk.ValueMember = "id"
        End If

        txtCari.Clear()
        Bersihkan()
        MuatData()
    End Sub

    ' ---------------------------- DATA ----------------------------
    Private Sub MuatData()
        Dim dt As DataTable
        Select Case mode
            Case JenisData.Unit
                dt = ModDataMaster.AmbilUnit(txtCari.Text)
            Case JenisData.Fasilitas
                dt = ModDataMaster.AmbilFasilitas(txtCari.Text)
            Case Else
                dt = ModDataMaster.AmbilLokasi(txtCari.Text)
        End Select
        If dt Is Nothing Then Exit Sub

        bsData.DataSource = dt
        dgvData.AutoGenerateColumns = True
        dgvData.DataSource = bsData
        AturKolom()
        dgvData.ClearSelection()
        lblJumlahData.Text = dt.Rows.Count.ToString() & " data"
        Dim n As Integer() = ModDataMaster.HitungRingkasan()
        ModTema.IsiRingkasan(tlpRingkasan, New List(Of Tuple(Of String, Integer, Color)) From {
            Tuple.Create("Lokasi / gedung", n(0), ModTema.WarnaUtama),
            Tuple.Create("Unit", n(1), ModTema.WarnaUngu),
            Tuple.Create("Fasilitas aktif", n(2), ModTema.WarnaSukses),
            Tuple.Create("Fasilitas nonaktif", n(3), ModTema.WarnaTeksRedup)
        })
    End Sub

    Private Sub AturKolom()
        Dim judul As New Dictionary(Of String, String) From {
            {"nama_lokasi", "Lokasi"}, {"nama_unit", "Unit"}, {"kode_fasilitas", "Kode"},
            {"nama_fasilitas", "Fasilitas"}, {"keterangan", "Keterangan"},
            {"status_aktif", "Status"}, {"jumlah_unit", "Jumlah Unit"}
        }
        For Each kol As DataGridViewColumn In dgvData.Columns
            If judul.ContainsKey(kol.DataPropertyName) Then
                kol.HeaderText = judul(kol.DataPropertyName)
                kol.Visible = True
            Else
                kol.Visible = False   ' id, lokasi_id, aktif, lokasi (fasilitas)
            End If
        Next

        ModTema.AturLebarKolom(dgvData)
    End Sub

    Private Sub btnCari_Click(sender As Object, e As EventArgs) Handles btnCari.Click
        MuatData()
    End Sub

    Private Sub txtCari_KeyDown(sender As Object, e As KeyEventArgs) Handles txtCari.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            MuatData()
        End If
    End Sub

    Private Sub dgvData_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvData.CellClick
        If e.RowIndex < 0 Then Exit Sub
        Dim baris As DataRowView = TryCast(dgvData.Rows(e.RowIndex).DataBoundItem, DataRowView)
        If baris IsNot Nothing Then IsiForm(baris)
    End Sub

    Private Sub IsiForm(baris As DataRowView)
        errData.Clear()
        idTerpilih = Convert.ToInt32(baris("id"))
        txtKeterangan.Text = Convert.ToString(baris("keterangan"))
        chkAktif.Checked = Convert.ToBoolean(baris("aktif"))

        Select Case mode
            Case JenisData.Unit
                txtNama.Text = Convert.ToString(baris("nama_unit"))
                cboLokasiInduk.SelectedValue = Convert.ToInt32(baris("lokasi_id"))
            Case JenisData.Fasilitas
                txtNama.Text = Convert.ToString(baris("nama_fasilitas"))
                txtKode.Text = Convert.ToString(baris("kode_fasilitas"))
            Case Else
                txtNama.Text = Convert.ToString(baris("nama_lokasi"))
        End Select

        lblJudulFormData.Text = "Ubah " & NamaJenis()
        lblJudulFormDataSub.Text = "Ubah data lalu klik Simpan Ubah, atau Hapus."
        btnUbah.Enabled = True
        btnHapus.Enabled = True
    End Sub

    Private Sub Bersihkan()
        idTerpilih = 0
        txtNama.Clear()
        txtKode.Clear()
        txtKeterangan.Clear()
        chkAktif.Checked = True
        If cboLokasiInduk.Items.Count > 0 Then cboLokasiInduk.SelectedIndex = 0
        errData.Clear()
        lblJudulFormData.Text = "Tambah " & NamaJenis()
        lblJudulFormDataSub.Text = "Isi data lalu klik Tambah, atau pilih baris untuk diubah."
        btnUbah.Enabled = False
        btnHapus.Enabled = False
        dgvData.ClearSelection()
    End Sub

    Private Sub btnBersihkan_Click(sender As Object, e As EventArgs) Handles btnBersihkan.Click
        Bersihkan()
        txtNama.Focus()
    End Sub

    Private Function ValidasiInput() As Boolean
        errData.Clear()
        Dim valid As Boolean = True
        Dim nama As String = txtNama.Text.Trim()

        If nama.Length < 2 Then
            errData.SetError(txtNama, "Nama minimal 2 karakter.")
            valid = False
        ElseIf nama.Length > 120 Then
            errData.SetError(txtNama, "Nama maksimal 120 karakter.")
            valid = False
        End If

        If mode = JenisData.Unit AndAlso (cboLokasiInduk.SelectedValue Is Nothing OrElse cboLokasiInduk.SelectedIndex < 0) Then
            errData.SetError(cboLokasiInduk, "Pilih lokasi tempat unit ini berada.")
            valid = False
        End If

        If mode = JenisData.Fasilitas AndAlso txtKode.Text.Trim().Length > 20 Then
            errData.SetError(txtKode, "Kode maksimal 20 karakter.")
            valid = False
        End If

        Return valid
    End Function

    Private Function LokasiIndukId() As Integer
        If cboLokasiInduk.SelectedValue Is Nothing Then Return 0
        Dim id As Integer = 0
        Integer.TryParse(Convert.ToString(cboLokasiInduk.SelectedValue), id)
        Return id
    End Function

    Private Sub btnTambah_Click(sender As Object, e As EventArgs) Handles btnTambah.Click
        If Not ModSession.HarusRole("Admin") OrElse Not ValidasiInput() Then Exit Sub

        Dim berhasil As Boolean
        Select Case mode
            Case JenisData.Unit
                berhasil = ModDataMaster.TambahUnit(LokasiIndukId(), txtNama.Text, txtKeterangan.Text, chkAktif.Checked)
            Case JenisData.Fasilitas
                berhasil = ModDataMaster.TambahFasilitas(txtKode.Text, txtNama.Text, txtKeterangan.Text, chkAktif.Checked)
            Case Else
                berhasil = ModDataMaster.TambahLokasi(txtNama.Text, txtKeterangan.Text, chkAktif.Checked)
        End Select

        If berhasil Then
            MuatData()
            Bersihkan()
            MessageBox.Show(NamaJenis() & " berhasil ditambahkan.", "Kelola Data Master", MessageBoxButtons.OK, MessageBoxIcon.Information)
        ElseIf ModKoneksi.SqlStateTerakhir = "23505" Then
            TandaiDataKembar(0)
        End If
    End Sub

    Private Sub btnUbah_Click(sender As Object, e As EventArgs) Handles btnUbah.Click
        If Not ModSession.HarusRole("Admin") Then Exit Sub
        If idTerpilih = 0 Then
            MessageBox.Show("Pilih data pada tabel terlebih dahulu.", "Kelola Data Master", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If
        If Not ValidasiInput() Then Exit Sub

        Dim berhasil As Boolean
        Select Case mode
            Case JenisData.Unit
                berhasil = ModDataMaster.UbahUnit(idTerpilih, LokasiIndukId(), txtNama.Text, txtKeterangan.Text, chkAktif.Checked)
            Case JenisData.Fasilitas
                berhasil = ModDataMaster.UbahFasilitas(idTerpilih, txtKode.Text, txtNama.Text, txtKeterangan.Text, chkAktif.Checked)
            Case Else
                berhasil = ModDataMaster.UbahLokasi(idTerpilih, txtNama.Text, txtKeterangan.Text, chkAktif.Checked)
        End Select

        If berhasil Then
            MuatData()
            Bersihkan()
            MessageBox.Show("Perubahan " & NamaJenis().ToLowerInvariant() & " berhasil disimpan.", "Kelola Data Master", MessageBoxButtons.OK, MessageBoxIcon.Information)
        ElseIf ModKoneksi.SqlStateTerakhir = "23505" Then
            TandaiDataKembar(idTerpilih)
        End If
    End Sub

    ' Menunjukkan kolom mana yang kembar (nama atau kode fasilitas)
    Private Sub TandaiDataKembar(idKecuali As Integer)
        If mode = JenisData.Fasilitas AndAlso Not ModDataMaster.NamaFasilitasDipakai(txtNama.Text, idKecuali) AndAlso txtKode.Text.Trim() <> "" Then
            errData.SetError(txtKode, "Kode fasilitas ini sudah dipakai.")
        ElseIf mode = JenisData.Unit Then
            errData.SetError(txtNama, "Unit dengan nama ini sudah ada di lokasi " & cboLokasiInduk.Text & ".")
        Else
            errData.SetError(txtNama, NamaJenis() & " dengan nama ini sudah ada.")
        End If
    End Sub

    Private Sub btnHapus_Click(sender As Object, e As EventArgs) Handles btnHapus.Click
        If Not ModSession.HarusRole("Admin") Then Exit Sub
        If idTerpilih = 0 Then
            MessageBox.Show("Pilih data pada tabel terlebih dahulu.", "Kelola Data Master", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        Dim nama As String = txtNama.Text.Trim()

        ' Fasilitas yang sudah dipakai laporan hanya bisa dinonaktifkan
        If mode = JenisData.Fasilitas Then
            Dim dipakai As Integer = ModDataMaster.JumlahLaporanFasilitas(idTerpilih)
            If dipakai < 0 Then Exit Sub
            If dipakai > 0 Then
                Dim pilih As DialogResult = MessageBox.Show(NamaJenis() & " """ & nama & """ sudah dipakai oleh " & dipakai.ToString() &
                    " laporan sehingga tidak dapat dihapus." & vbCrLf & vbCrLf & "Nonaktifkan saja supaya tidak muncul lagi sebagai pilihan?",
                    "Hapus " & NamaJenis(), MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                If pilih = DialogResult.Yes Then
                    Dim ok As Boolean = ModDataMaster.NonaktifkanFasilitas(idTerpilih)
                    If ok Then
                        MuatData()
                        Bersihkan()
                    End If
                End If
                Exit Sub
            End If
        End If

        Dim pesan As String = "Hapus " & NamaJenis().ToLowerInvariant() & " """ & nama & """?"
        If mode = JenisData.Lokasi Then pesan &= vbCrLf & vbCrLf & "Semua unit di dalam lokasi ini ikut terhapus. Laporan yang sudah ada tidak terpengaruh." &
                                                   vbCrLf & "Bila lokasi hanya sementara tidak dipakai, sebaiknya hilangkan centang Aktif saja."
        If MessageBox.Show(pesan, "Konfirmasi Hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) <> DialogResult.Yes Then Exit Sub

        Dim berhasil As Boolean
        Select Case mode
            Case JenisData.Unit
                berhasil = ModDataMaster.HapusUnit(idTerpilih)
            Case JenisData.Fasilitas
                berhasil = ModDataMaster.HapusFasilitas(idTerpilih)
            Case Else
                berhasil = ModDataMaster.HapusLokasi(idTerpilih)
        End Select

        If berhasil Then
            MuatData()
            Bersihkan()
        End If
    End Sub
End Class
