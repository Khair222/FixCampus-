Option Strict On
Option Explicit On

Imports System.Drawing.Drawing2D
Imports System.Globalization

' =====================================================================
' FrmTugasTeknisi
' Dua halaman dalam satu form (bukan layar terbelah):
'   Halaman 1 - Daftar Tugas  : tabel penuh. Klik DUA KALI (atau Kerjakan Tugas / Enter)
'   Halaman 2 - Selesaikan    : informasi kerusakan + laporan perbaikan, ada tombol Kembali
' Alur teknisi:
'   1. Klik dua kali tugas -> halaman Selesaikan Tugas terbuka
'   2. Baca deskripsi, catatan admin, dan foto dari pelapor (bila ada)
'   3. Tulis catatan perbaikan
'   4. Lampirkan foto bukti: Ambil Foto (kamera langsung) atau Unggah File
'   5. Tandai Selesai
' =====================================================================
Public Class FrmTugasTeknisi
    Private ReadOnly bsTugas As New BindingSource()
    Private ReadOnly laporanAwal As Integer
    Private ReadOnly budayaId As New CultureInfo("id-ID")
    Private laporanId As Integer = 0
    Private statusTerpilih As String = ""
    Private fotoBaru As Byte() = Nothing
    Private gambarTampil As Image = Nothing
    Private gambarPelapor As Image = Nothing
    Private dlgDetail As Form = Nothing
    Private menutupDariKode As Boolean = False

    Public Sub New()
        Me.New(0)
    End Sub

    ' laporanIdAwal > 0: tugas yang diklik di dashboard langsung dibuka
    Public Sub New(laporanIdAwal As Integer)
        InitializeComponent()
        laporanAwal = laporanIdAwal
        ModTema.TerapkanTema(Me)
        PercantikTampilan()
        ofdFoto.Filter = ModFoto.FilterFileFoto
        cboFilterStatus.SelectedIndex = 0
        ' Ruang gulir bila jendela pendek, supaya tombol Tandai Selesai tetap terjangkau
        pnlHalamanDetail.AutoScrollMinSize = New Size(ModTema.Skala(Me, 860), ModTema.Skala(Me, 640))
        AddHandler lblPlaceholderFoto.Click, AddressOf picFotoBukti_Click
        AddHandler pnlBarDetail.Resize, Sub(s As Object, e As EventArgs) AturBarDetail()
        AddHandler pnlFotoPelapor.Paint, AddressOf KotakFoto_Paint
        AddHandler pnlFotoPelapor.Resize, Sub(s As Object, e As EventArgs) pnlFotoPelapor.Invalidate()
    End Sub

    ' Warna membedakan pekerjaan yang dibaca (biru) dari bukti penyelesaian
    ' yang harus dikirim (hijau). Struktur dan alur kerja teknisi tetap sama.
    Private Sub PercantikTampilan()
        pnlKartuFilter.BackColor = Color.FromArgb(248, 250, 255)
        pnlKartuFilter.WarnaTepi = Color.FromArgb(191, 219, 254)
        pnlKartuFilter.WarnaAksen = ModTema.WarnaUtama
        pnlKartuTabel.WarnaAksen = ModTema.WarnaUngu
        lblJumlahTugas.BackColor = ModTema.WarnaUtamaMuda
        lblJumlahTugas.ForeColor = ModTema.WarnaUtamaGelap
        lblJumlahTugas.Padding = New Padding(ModTema.Skala(Me, 11), ModTema.Skala(Me, 5), ModTema.Skala(Me, 11), ModTema.Skala(Me, 5))

        pnlBarDetail.BackColor = ModTema.WarnaSidebar
        AddHandler pnlBarDetail.Paint, AddressOf PnlBarDetail_Paint
        lblKodeTugas.ForeColor = Color.White

        pnlKartuInfo.WarnaAksen = ModTema.WarnaUtama
        pnlKartuInfo.WarnaTepi = Color.FromArgb(191, 219, 254)
        pnlKartuSelesai.WarnaAksen = ModTema.WarnaSukses
        pnlKartuSelesai.WarnaTepi = Color.FromArgb(187, 247, 208)
        pnlKartuSelesai.BackColor = Color.FromArgb(250, 255, 252)
        lblJudulSelesai.ForeColor = ModTema.WarnaSuksesGelap

        pnlFotoPelapor.BackColor = Color.FromArgb(248, 250, 255)
        picFotoPelapor.BackColor = pnlFotoPelapor.BackColor
        lblFotoPelaporKosong.BackColor = pnlFotoPelapor.BackColor
        pnlAreaFoto.BackColor = Color.FromArgb(247, 254, 249)
        picFotoBukti.BackColor = pnlAreaFoto.BackColor
        lblPlaceholderFoto.BackColor = pnlAreaFoto.BackColor
        lblPlaceholderFoto.ForeColor = Color.FromArgb(22, 101, 52)
    End Sub

    Private Sub PnlBarDetail_Paint(sender As Object, e As PaintEventArgs)
        Dim area As Rectangle = pnlBarDetail.ClientRectangle
        If area.Width <= 0 OrElse area.Height <= 0 Then Exit Sub
        Using kuas As New LinearGradientBrush(area, Color.FromArgb(15, 23, 42), Color.FromArgb(30, 64, 175), LinearGradientMode.ForwardDiagonal)
            e.Graphics.FillRectangle(kuas, area)
        End Using
    End Sub

    Private Sub FrmTugasTeknisi_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If Not ModSession.HarusRole("Teknisi") Then
            Me.Enabled = False
            Exit Sub
        End If

        ' Jika tugas dari dashboard sudah selesai, tampilkan semua supaya tetap terlihat
        If laporanAwal > 0 Then cboFilterStatus.SelectedItem = "Semua"
        MuatTugas()
        If laporanAwal > 0 Then
            ' Dipilih setelah tabel tampil supaya baris aktif tidak kembali ke baris pertama
            BeginInvoke(New Action(Sub()
                                       ModLaporan.PilihBaris(dgvTugas, laporanAwal)
                                       BukaTugasTerpilih()
                                   End Sub))
        End If
    End Sub

    ' ---------------------------- DAFTAR TUGAS ----------------------------
    Private Sub MuatTugas()
        laporanId = 0
        Dim dt As DataTable = ModLaporan.AmbilLaporan(txtCari.Text, "Semua")
        If dt Is Nothing Then Exit Sub

        ' Kolom gabungan "Ruangan · Unit · Lokasi" supaya tabel ringkas dan tidak terpotong
        If Not dt.Columns.Contains("tempat") Then
            dt.Columns.Add("tempat", GetType(String))
            For Each r As DataRow In dt.Rows
                Dim bagian As New List(Of String)()
                For Each kolom As String In {"ruangan", "unit", "lokasi"}
                    Dim nilai As String = Convert.ToString(r(kolom)).Trim()
                    If nilai <> "" AndAlso nilai <> "-" Then bagian.Add(If(kolom = "unit", "Unit " & nilai, nilai))
                Next
                r("tempat") = If(bagian.Count = 0, "-", String.Join(" · ", bagian))
            Next
        End If

        Dim dv As New DataView(dt)
        Select Case cboFilterStatus.Text
            Case "Perlu Dikerjakan"
                dv.RowFilter = "status = 'Ditugaskan'"
            Case "Selesai"
                dv.RowFilter = "status = 'Selesai'"
        End Select

        bsTugas.DataSource = dv
        dgvTugas.AutoGenerateColumns = False
        dgvTugas.DataSource = bsTugas
        lblJumlahTugas.Text = dv.Count.ToString() & " tugas"
        TampilkanDaftar()
    End Sub

    ' Grid otomatis memilih baris pertama setelah diisi; dibersihkan supaya
    ' detail baru muncul setelah teknisi benar-benar mengklik tugas
    Private Sub dgvTugas_DataBindingComplete(sender As Object, e As DataGridViewBindingCompleteEventArgs) Handles dgvTugas.DataBindingComplete
        If laporanId = 0 Then
            dgvTugas.ClearSelection()
            dgvTugas.CurrentCell = Nothing
        End If
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click, btnCari.Click, cboFilterStatus.SelectionChangeCommitted
        If Not ModSession.HarusRole("Teknisi") Then Exit Sub
        MuatTugas()
    End Sub

    Private Sub txtCari_KeyDown(sender As Object, e As KeyEventArgs) Handles txtCari.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            MuatTugas()
        End If
    End Sub

    ' Klik dua kali -> buka halaman Selesaikan Tugas
    Private Sub dgvTugas_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvTugas.CellDoubleClick
        If e.RowIndex < 0 Then Exit Sub
        BukaTugasTerpilih()
    End Sub

    ' Enter pada baris terpilih juga membuka tugas
    Private Sub dgvTugas_KeyDown(sender As Object, e As KeyEventArgs) Handles dgvTugas.KeyDown
        If e.KeyCode = Keys.Enter AndAlso dgvTugas.CurrentRow IsNot Nothing Then
            e.Handled = True
            BukaTugasTerpilih()
        End If
    End Sub

    Private Sub btnKerjakan_Click(sender As Object, e As EventArgs) Handles btnKerjakan.Click
        If dgvTugas.CurrentRow Is Nothing OrElse dgvTugas.SelectedRows.Count = 0 Then
            MessageBox.Show("Pilih salah satu tugas di tabel terlebih dahulu.", "Tugas Perbaikan", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If
        BukaTugasTerpilih()
    End Sub


    Private Sub btnKembali_Click(sender As Object, e As EventArgs) Handles btnKembali.Click
        If fotoBaru IsNot Nothing OrElse (txtCatatanPerbaikan.Text.Trim() <> "" AndAlso Not txtCatatanPerbaikan.ReadOnly) Then
            Dim jawab As DialogResult = MessageBox.Show("Catatan/foto yang belum disimpan akan dibuang. Tutup jendela ini?",
                                                        "Tutup", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            If jawab <> DialogResult.Yes Then Exit Sub
        End If
        TampilkanDaftar()
    End Sub

    Private Function BarisTerpilih() As DataRowView
        If dgvTugas.CurrentRow Is Nothing Then Return Nothing
        Return TryCast(dgvTugas.CurrentRow.DataBoundItem, DataRowView)
    End Function

    ' ---------------------------- DETAIL ----------------------------
    ' Halaman 1: daftar tugas
    Private Sub TampilkanDaftar()
        laporanId = 0
        statusTerpilih = ""
        fotoBaru = Nothing
        txtCatatanPerbaikan.Clear()
        TampilkanFoto(Nothing)
        TampilkanFotoPelapor(Nothing)
        errTugas.Clear()
        dgvTugas.ClearSelection()
        dgvTugas.CurrentCell = Nothing
        ' Tutup jendela Selesaikan Tugas bila sedang terbuka
        If dlgDetail IsNot Nothing AndAlso dlgDetail.Visible Then
            menutupDariKode = True
            dlgDetail.Close()
            menutupDariKode = False
        End If
        If bsTugas.Count = 0 Then
            lblJudulTabelSub.Text = "Tidak ada tugas pada filter ini. Coba pilih ""Semua"" pada Tampilkan."
        Else
            lblJudulTabelSub.Text = "Klik dua kali pada tugas (atau pilih lalu klik Kerjakan Tugas) untuk membuka jendela penyelesaian."
        End If
    End Sub

    Private Sub BukaTugasTerpilih()
        Dim baris As DataRowView = BarisTerpilih()
        If baris Is Nothing Then
            TampilkanDaftar()
            Exit Sub
        End If
        errTugas.Clear()

        Dim idBaru As Integer = 0
        Integer.TryParse(Convert.ToString(baris("id")), idBaru)
        If idBaru <> laporanId Then
            ' Pindah tugas: foto & catatan yang belum disimpan dibuang
            fotoBaru = Nothing
            txtCatatanPerbaikan.Clear()
        End If
        laporanId = idBaru

        statusTerpilih = Convert.ToString(baris("status"))
        lblKodeTugas.Text = Convert.ToString(baris("kode_laporan"))
        ModTema.JadikanBadge(lblStatusTugas, statusTerpilih)
        lblLokasiTugas.Text = Convert.ToString(baris("fasilitas")) & "   ·   " & ModLaporan.TeksLokasi(baris)

        Dim prioritas As String = Convert.ToString(baris("prioritas"))
        If baris.Row.IsNull("tanggal_target") Then
            lblTargetTugas.Text = "Prioritas " & prioritas
            lblTargetTugas.ForeColor = ModTema.WarnaTeksRedup
        Else
            Dim target As Date = Convert.ToDateTime(baris("tanggal_target")).Date
            lblTargetTugas.Text = "Prioritas " & prioritas & "   ·   Target " & target.ToString("dddd, dd MMMM yyyy", budayaId)
            Dim terlambat As Boolean = (target < Date.Today AndAlso statusTerpilih = ModLaporan.StatusDitugaskan)
            If terlambat Then lblTargetTugas.Text &= "  (lewat target)"
            lblTargetTugas.ForeColor = If(terlambat, ModTema.WarnaBahaya, ModTema.WarnaTeksRedup)
        End If

        txtDeskripsi.Text = Convert.ToString(baris("deskripsi"))
        Dim catatanAdmin As String = Convert.ToString(baris("catatan_admin"))
        txtCatatanAdmin.Text = If(catatanAdmin.Trim() = "", "(tidak ada catatan)", catatanAdmin)

        ' Foto dari pelapor langsung ditampilkan di kartu Informasi Kerusakan
        Dim adaFotoKerusakan As Boolean = baris.Row.Table.Columns.Contains("ada_foto_kerusakan") AndAlso
                                          Not baris.Row.IsNull("ada_foto_kerusakan") AndAlso Convert.ToBoolean(baris("ada_foto_kerusakan"))
        TampilkanFotoPelapor(If(adaFotoKerusakan, ModFoto.BytesKeGambar(ModLaporan.AmbilFotoKerusakan(laporanId)), Nothing))

        If statusTerpilih = ModLaporan.StatusSelesai Then
            ' Tugas selesai: tampilkan catatan & foto yang sudah tersimpan
            txtCatatanPerbaikan.Text = Convert.ToString(baris("catatan_perbaikan"))
            Dim fotoTersimpan As Image = Nothing
            If Convert.ToBoolean(baris("ada_foto")) Then fotoTersimpan = ModFoto.BytesKeGambar(ModLaporan.AmbilFotoBukti(laporanId))
            TampilkanFoto(fotoTersimpan)
        Else
            TampilkanFoto(ModFoto.BytesKeGambar(fotoBaru))
        End If

        AturInput()
        If dlgDetail Is Nothing Then TampilkanJendelaDetail()
    End Sub

    Private Sub AturInput()
        Dim bisaSelesai As Boolean = (laporanId > 0 AndAlso statusTerpilih = ModLaporan.StatusDitugaskan)
        txtCatatanPerbaikan.ReadOnly = Not bisaSelesai
        txtCatatanPerbaikan.BackColor = If(bisaSelesai, Color.White, Color.FromArgb(248, 250, 252))
        btnAmbilFoto.Visible = bisaSelesai
        btnPilihFoto.Visible = bisaSelesai
        btnHapusFoto.Visible = bisaSelesai AndAlso fotoBaru IsNot Nothing
        btnSelesaikan.Enabled = bisaSelesai
        btnAmbilFoto.Text = If(fotoBaru Is Nothing, "Ambil Foto", "Foto Ulang")
        btnPilihFoto.Text = If(fotoBaru Is Nothing, "Unggah File", "Ganti File")

        If statusTerpilih = ModLaporan.StatusSelesai Then
            lblFotoInfo.Text = "Tugas sudah selesai. Klik foto untuk memperbesar."
            lblFotoInfo.ForeColor = ModTema.WarnaTeksRedup
            lblPlaceholderFoto.Text = "Tidak ada foto bukti untuk tugas ini."
            btnSelesaikan.Text = "Tugas Sudah Selesai"
        ElseIf fotoBaru Is Nothing Then
            lblFotoInfo.Text = "Foto wajib dilampirkan."
            lblFotoInfo.ForeColor = ModTema.WarnaTeksRedup
            lblPlaceholderFoto.Text = "Belum ada foto bukti" & vbCrLf & "Klik Ambil Foto untuk memotret hasil perbaikan."
            btnSelesaikan.Text = "Tandai Selesai"
        Else
            lblFotoInfo.Text = "Foto siap (" & (fotoBaru.Length \ 1024).ToString() & " KB) · klik untuk memperbesar"
            lblFotoInfo.ForeColor = Color.FromArgb(22, 101, 52)
            btnSelesaikan.Text = "Tandai Selesai"
        End If
    End Sub

    Private Sub TampilkanFoto(gambar As Image)
        picFotoBukti.Image = Nothing
        If gambarTampil IsNot Nothing Then gambarTampil.Dispose()
        gambarTampil = gambar
        picFotoBukti.Image = gambarTampil
        picFotoBukti.Visible = (gambarTampil IsNot Nothing)
        lblPlaceholderFoto.Visible = (gambarTampil Is Nothing)
        pnlAreaFoto.Invalidate()
    End Sub

    ' Bar atas jendela detail: Tutup di kiri, kode di tengah-kiri, label status di kanan (semua sejajar tengah)
    Private Sub AturBarDetail()
        Dim tengah As Integer = pnlBarDetail.ClientSize.Height \ 2
        btnKembali.Location = New Point(pnlBarDetail.Padding.Left, tengah - btnKembali.Height \ 2)
        lblStatusTugas.Location = New Point(pnlBarDetail.ClientSize.Width - pnlBarDetail.Padding.Right - lblStatusTugas.Width,
                                            tengah - lblStatusTugas.Height \ 2)
        lblKodeTugas.Padding = New Padding(btnKembali.Width + ModTema.Skala(Me, 18), 0, lblStatusTugas.Width + ModTema.Skala(Me, 12), 0)
    End Sub

    ' Selesaikan Tugas dibuka sebagai jendela terpisah (seperti Detail Laporan milik admin).
    ' Panel pnlHalamanDetail dipindah sementara ke jendela itu, lalu dikembalikan saat ditutup.
    Private Sub TampilkanJendelaDetail()
        Dim layar As Rectangle = Screen.FromControl(Me).WorkingArea
        dlgDetail = New Form()
        dlgDetail.Text = "Selesaikan Tugas " & lblKodeTugas.Text & " - FixCampus"
        dlgDetail.StartPosition = FormStartPosition.CenterScreen
        dlgDetail.AutoScaleMode = AutoScaleMode.None
        dlgDetail.ShowIcon = False
        dlgDetail.MinimizeBox = False
        dlgDetail.ShowInTaskbar = False
        dlgDetail.BackColor = ModTema.WarnaLatar
        dlgDetail.Font = Font
        dlgDetail.Padding = New Padding(ModTema.Skala(Me, 18))
        dlgDetail.Size = New Size(Math.Min(ModTema.Skala(Me, 1280), layar.Width - 40), Math.Min(ModTema.Skala(Me, 840), layar.Height - 40))
        dlgDetail.MinimumSize = New Size(ModTema.Skala(Me, 900), ModTema.Skala(Me, 600))
        AddHandler dlgDetail.FormClosing, AddressOf JendelaDetail_FormClosing

        Controls.Remove(pnlHalamanDetail)
        pnlHalamanDetail.Visible = True
        pnlHalamanDetail.AutoScrollPosition = New Point(0, 0)
        dlgDetail.Controls.Add(pnlHalamanDetail)
        AddHandler dlgDetail.Shown, Sub(s As Object, e As EventArgs)
                                        If Not txtCatatanPerbaikan.ReadOnly Then txtCatatanPerbaikan.Focus() Else btnKembali.Focus()
                                    End Sub
        Try
            dlgDetail.ShowDialog(FindForm())
        Finally
            dlgDetail.Controls.Remove(pnlHalamanDetail)
            pnlHalamanDetail.Visible = False
            Controls.Add(pnlHalamanDetail)
            dlgDetail.Dispose()
            dlgDetail = Nothing
        End Try
        TampilkanDaftar()
    End Sub

    ' Tombol X jendela: minta konfirmasi bila ada catatan/foto yang belum disimpan
    Private Sub JendelaDetail_FormClosing(sender As Object, e As FormClosingEventArgs)
        If menutupDariKode Then Exit Sub
        If fotoBaru IsNot Nothing OrElse (txtCatatanPerbaikan.Text.Trim() <> "" AndAlso Not txtCatatanPerbaikan.ReadOnly) Then
            Dim jawab As DialogResult = MessageBox.Show("Catatan/foto yang belum disimpan akan dibuang. Tutup jendela ini?",
                                                        "Tutup", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            If jawab <> DialogResult.Yes Then e.Cancel = True
        End If
    End Sub

    Private Sub TampilkanFotoPelapor(gambar As Image)
        picFotoPelapor.Image = Nothing
        If gambarPelapor IsNot Nothing Then gambarPelapor.Dispose()
        gambarPelapor = gambar
        picFotoPelapor.Image = gambarPelapor
        picFotoPelapor.Visible = (gambarPelapor IsNot Nothing)
        lblFotoPelaporKosong.Visible = (gambarPelapor Is Nothing)
        pnlFotoPelapor.Invalidate()
    End Sub

    ' Garis tepi kotak foto: putus-putus saat kosong
    Private Sub KotakFoto_Paint(sender As Object, e As PaintEventArgs) Handles pnlAreaFoto.Paint
        Dim pnl As Panel = DirectCast(sender, Panel)
        Dim kosong As Boolean = If(pnl Is pnlAreaFoto, gambarTampil Is Nothing, gambarPelapor Is Nothing)
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
        Dim tebal As Single = 1.5F * pnl.DeviceDpi / 96.0F
        Dim r As New RectangleF(tebal / 2, tebal / 2, pnl.Width - tebal - 1, pnl.Height - tebal - 1)
        Dim warnaTepi As Color = If(pnl Is pnlAreaFoto, Color.FromArgb(134, 239, 172), Color.FromArgb(191, 219, 254))
        Using jalur As GraphicsPath = ModTema.JalurBulat(r, 10.0F * pnl.DeviceDpi / 96.0F)
            Using pena As New Pen(warnaTepi, tebal)
                If kosong Then pena.DashStyle = DashStyle.Dash
                e.Graphics.DrawPath(pena, jalur)
            End Using
        End Using
    End Sub

    Private Sub pnlAreaFoto_Resize(sender As Object, e As EventArgs) Handles pnlAreaFoto.Resize
        pnlAreaFoto.Invalidate()
    End Sub

    ' ---------------------------- FOTO ----------------------------
    Private Sub picFotoPelapor_Click(sender As Object, e As EventArgs) Handles picFotoPelapor.Click
        If gambarPelapor IsNot Nothing Then ModFoto.TampilkanFotoBesar(Me, gambarPelapor, "Foto Kerusakan dari Pelapor - " & lblKodeTugas.Text)
    End Sub

    Private Function BolehUbahFoto() As Boolean
        Return laporanId > 0 AndAlso statusTerpilih = ModLaporan.StatusDitugaskan
    End Function

    Private Sub PasangFotoBukti(data As Byte())
        If data Is Nothing OrElse data.Length = 0 Then Exit Sub
        If data.Length > ModFoto.UkuranMaksimumByte Then
            MessageBox.Show("Ukuran foto terlalu besar. Pilih foto lain.", "Foto Bukti", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        fotoBaru = data
        TampilkanFoto(ModFoto.BytesKeGambar(fotoBaru))
        errTugas.SetError(pnlAreaFoto, "")
        AturInput()
    End Sub

    ' Kamera langsung (webcam laptop / kamera USB)
    Private Sub btnAmbilFoto_Click(sender As Object, e As EventArgs) Handles btnAmbilFoto.Click
        If Not BolehUbahFoto() Then Exit Sub
        Try
            Using frm As New FrmKamera("Foto Bukti Perbaikan")
                If frm.ShowDialog(Me) = DialogResult.OK AndAlso frm.HasilFoto IsNot Nothing Then PasangFotoBukti(frm.HasilFoto)
            End Using
        Catch ex As Exception
            MessageBox.Show("Kamera tidak dapat dibuka: " & ex.Message & vbCrLf & vbCrLf &
                            "Gunakan tombol Unggah File sebagai gantinya.", "Ambil Foto", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    Private Sub btnPilihFoto_Click(sender As Object, e As EventArgs) Handles btnPilihFoto.Click
        If Not BolehUbahFoto() Then Exit Sub
        If ofdFoto.ShowDialog(Me) <> DialogResult.OK Then Exit Sub
        Try
            Cursor = Cursors.WaitCursor
            PasangFotoBukti(ModFoto.SiapkanFoto(ofdFoto.FileName))
        Catch ex As Exception
            MessageBox.Show("File tidak dapat dibaca sebagai gambar." & vbCrLf & ex.Message, "Foto Bukti", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Finally
            Cursor = Cursors.Default
        End Try
    End Sub

    Private Sub btnHapusFoto_Click(sender As Object, e As EventArgs) Handles btnHapusFoto.Click
        fotoBaru = Nothing
        TampilkanFoto(Nothing)
        AturInput()
    End Sub

    Private Sub picFotoBukti_Click(sender As Object, e As EventArgs) Handles picFotoBukti.Click
        If gambarTampil IsNot Nothing Then
            ModFoto.TampilkanFotoBesar(Me, gambarTampil, "Foto Bukti - " & lblKodeTugas.Text)
        ElseIf BolehUbahFoto() Then
            btnAmbilFoto.PerformClick()
        End If
    End Sub

    ' ---------------------------- SELESAIKAN ----------------------------
    Private Function ValidasiInput() As Boolean
        errTugas.Clear()
        Dim valid As Boolean = True

        If laporanId = 0 Then
            errTugas.SetError(lblKodeTugas, "Pilih tugas terlebih dahulu.")
            valid = False
        ElseIf statusTerpilih <> ModLaporan.StatusDitugaskan Then
            errTugas.SetError(lblKodeTugas, "Tugas ini sudah tidak bisa diubah.")
            valid = False
        End If

        If txtCatatanPerbaikan.Text.Trim().Length < 10 Then
            errTugas.SetError(txtCatatanPerbaikan, "Catatan perbaikan minimal 10 karakter.")
            If valid Then txtCatatanPerbaikan.Focus()
            valid = False
        End If

        If fotoBaru Is Nothing OrElse fotoBaru.Length = 0 Then
            errTugas.SetError(pnlAreaFoto, "Lampirkan foto bukti perbaikan.")
            valid = False
        End If

        Return valid
    End Function

    Private Sub btnSelesaikan_Click(sender As Object, e As EventArgs) Handles btnSelesaikan.Click
        If Not ModSession.HarusRole("Teknisi") Then Exit Sub
        If Not ValidasiInput() Then Exit Sub

        Dim jawab As DialogResult = MessageBox.Show("Tandai tugas " & lblKodeTugas.Text & " sebagai Selesai?" & vbCrLf &
                                                    "Catatan dan foto bukti akan dikirim ke admin dan pelapor.",
                                                    "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If jawab <> DialogResult.Yes Then Exit Sub

        Dim idSelesai As Integer = laporanId
        Cursor = Cursors.WaitCursor
        btnSelesaikan.Enabled = False
        Dim berhasil As Boolean
        Try
            berhasil = ModLaporan.SelesaikanPekerjaan(idSelesai, txtCatatanPerbaikan.Text, fotoBaru)
        Finally
            Cursor = Cursors.Default
            btnSelesaikan.Enabled = True
        End Try

        If berhasil Then
            fotoBaru = Nothing
            laporanId = 0
            MessageBox.Show("Tugas berhasil diselesaikan.", "FixCampus", MessageBoxButtons.OK, MessageBoxIcon.Information)
            MuatTugas()
        End If
    End Sub

    Private Sub FrmTugasTeknisi_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        TampilkanFoto(Nothing)
        TampilkanFotoPelapor(Nothing)
    End Sub
End Class
