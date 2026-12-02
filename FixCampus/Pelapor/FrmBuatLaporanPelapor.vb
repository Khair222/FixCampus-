Option Strict On
Option Explicit On

Imports System.Drawing.Drawing2D
Imports System.IO

' =====================================================================
' FrmBuatLaporanPelapor
' Isian laporan (3 bagian):
'   1. Informasi pelapor : Pelapor (otomatis) dan tanggal kejadian
'   2. Lokasi & fasilitas: Lokasi (cbo), Unit (cbo 1-10, tanpa mengetik), Ruangan (ketik), Fasilitas (cbo)
'   3. Deskripsi         : teks bebas (min. 10 karakter)
' Kartu kanan: FOTO KERUSAKAN (opsional), sama tinggi dengan kartu form
'   - Ambil Foto  : memotret langsung lewat webcam (FrmKamera)
'   - Unggah File : memilih file JPG/PNG/BMP
'   - Seret & lepas file gambar ke area foto, atau tempel (Ctrl+V)
'   Foto otomatis dikecilkan (maks. 1280 px, JPEG) lalu disimpan di laporan.foto_kerusakan
' =====================================================================
Public Class FrmBuatLaporanPelapor
    Private Const MaksDeskripsi As Integer = 1000
    Private Const MinDeskripsi As Integer = 10

    Private fotoKerusakan As Byte() = Nothing
    Private sedangSeret As Boolean = False

    Public Sub New()
        InitializeComponent()
        ModTema.TerapkanTema(Me)
        PercantikTampilan()
        SusunBarisTombol()
        ofdFoto.Filter = ModFoto.FilterFileFoto

        ' Kartu form memenuhi seluruh area halaman; deskripsi & kotak foto ikut membesar.
        ' Pada layar pendek halaman bisa digulir supaya tidak ada yang terpotong.
        pnlLatar.AutoScrollMinSize = New Size(ModTema.Skala(Me, 860), ModTema.Skala(Me, 600))

        ' Kotak foto bisa menerima seret & lepas
        picFoto.AllowDrop = True
        For Each k As Control In New Control() {pnlAreaFoto, picFoto, lblPlaceholderFoto}
            AddHandler k.DragEnter, AddressOf AreaFoto_DragEnter
            AddHandler k.DragLeave, AddressOf AreaFoto_DragLeave
            AddHandler k.DragDrop, AddressOf AreaFoto_DragDrop
        Next
        AddHandler lblPlaceholderFoto.Click, Sub(s As Object, e As EventArgs) btnUnggahFoto.PerformClick()

        ttBantuan.SetToolTip(btnAmbilFoto, "Memotret langsung memakai webcam / kamera laptop")
        ttBantuan.SetToolTip(btnUnggahFoto, "Pilih foto dari komputer (JPG, PNG, BMP)")
        ttBantuan.SetToolTip(picFoto, "Klik untuk memperbesar foto")
        ttBantuan.SetToolTip(txtNamaPelapor, "Diisi otomatis dari akun yang sedang login")
        ttBantuan.SetToolTip(btnBersihkan, "Kosongkan isian laporan yang belum dikirim")
    End Sub

    ' Warna dipakai sebagai penanda kelompok: biru untuk formulir utama,
    ' ungu-biru untuk lampiran foto. Keduanya tetap lembut agar mudah dibaca.
    Private Sub PercantikTampilan()
        pnlKartuForm.WarnaAksen = ModTema.WarnaUtama
        pnlKartuFoto.WarnaAksen = ModTema.WarnaUngu
        pnlKartuFoto.BackColor = Color.FromArgb(252, 250, 255)
        pnlKartuFoto.WarnaTepi = Color.FromArgb(221, 214, 254)

        pnlJudulForm.BackColor = Color.FromArgb(248, 250, 255)
        lblKodeLaporan.BackColor = ModTema.WarnaUtamaMuda
        lblKodeLaporan.ForeColor = ModTema.WarnaUtamaGelap
        lblKodeLaporan.Padding = New Padding(ModTema.Skala(Me, 8), 0, ModTema.Skala(Me, 8), 0)

        pnlAreaFoto.BackColor = Color.FromArgb(248, 250, 255)
        picFoto.BackColor = pnlAreaFoto.BackColor
        lblPlaceholderFoto.BackColor = pnlAreaFoto.BackColor
        lblPlaceholderFoto.ForeColor = Color.FromArgb(71, 85, 105)

        lblInfoAlur.BackColor = Color.FromArgb(239, 246, 255)
        lblInfoAlur.ForeColor = ModTema.WarnaUtamaGelap
        lblInfoAlur.Padding = New Padding(ModTema.Skala(Me, 10), ModTema.Skala(Me, 6), ModTema.Skala(Me, 10), ModTema.Skala(Me, 6))
    End Sub

    ' Baris paling bawah: [keterangan] ......... [Bersihkan] [Kirim Laporan]
    ' Dulu tombol berada di kolom kanan saja (lebar 50%), sehingga Bersihkan
    ' terdorong keluar dan teksnya terpotong. Sekarang baris ini memakai lebar
    ' penuh kartu: tombol selalu utuh, keterangan di kiri turun baris bila sempit.
    Private Sub SusunBarisTombol()
        tlpForm.SuspendLayout()
        tlpForm.Controls.Remove(lblInfoAlur)
        tlpForm.Controls.Remove(flpTombolLaporan)

        Dim tlpBawah As New TableLayoutPanel()
        tlpBawah.Name = "tlpBarisTombol"
        tlpBawah.ColumnCount = 2
        tlpBawah.RowCount = 1
        tlpBawah.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        tlpBawah.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        tlpBawah.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpBawah.AutoSize = True
        tlpBawah.AutoSizeMode = AutoSizeMode.GrowAndShrink
        tlpBawah.Dock = DockStyle.Fill
        tlpBawah.Margin = New Padding(0)
        tlpBawah.BackColor = tlpForm.BackColor

        lblInfoAlur.AutoSize = True
        lblInfoAlur.Dock = DockStyle.Fill
        lblInfoAlur.TextAlign = ContentAlignment.MiddleLeft
        lblInfoAlur.Margin = New Padding(0, 0, ModTema.Skala(Me, 16), 0)

        ' Ukuran tombol dihitung dari teksnya (tidak lagi tetap 120 px)
        Dim minLebar As Integer = ModTema.Skala(Me, 130)
        Dim tinggi As Integer = ModTema.Skala(Me, 44)
        btnBersihkan.AutoSize = True
        btnBersihkan.AutoSizeMode = AutoSizeMode.GrowOnly
        btnBersihkan.MinimumSize = New Size(minLebar, tinggi)
        btnBersihkan.Padding = New Padding(ModTema.Skala(Me, 14), 0, ModTema.Skala(Me, 14), 0)
        btnBersihkan.TextAlign = ContentAlignment.MiddleCenter
        btnBersihkan.Margin = New Padding(0, 0, ModTema.Skala(Me, 12), 0)
        btnSimpan.AutoSize = True
        btnSimpan.AutoSizeMode = AutoSizeMode.GrowOnly
        btnSimpan.MinimumSize = New Size(ModTema.Skala(Me, 160), tinggi)
        btnSimpan.Padding = New Padding(ModTema.Skala(Me, 14), 0, ModTema.Skala(Me, 14), 0)
        flpTombolLaporan.Anchor = AnchorStyles.Right

        tlpBawah.Controls.Add(lblInfoAlur, 0, 0)
        tlpBawah.Controls.Add(flpTombolLaporan, 1, 0)
        tlpForm.Controls.Add(tlpBawah, 0, 13)
        tlpForm.SetColumnSpan(tlpBawah, 2)
        tlpForm.ResumeLayout(True)
    End Sub

    Private Sub FrmBuatLaporanPelapor_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If Not ModSession.HarusRole("Mahasiswa") Then
            Me.Enabled = False
            Exit Sub
        End If

        btnBersihkan.CausesValidation = False
        txtDeskripsi.MaxLength = MaksDeskripsi
        txtNamaPelapor.Text = ModSession.NamaLengkap

        ' Lokasi
        IsiCombo(cboLokasi, ModDataMaster.DaftarNamaLokasi())

        ' Fasilitas
        Dim daftarFasilitas As New List(Of String)()
        For Each f As ClsFasilitas In ModLaporan.AmbilDaftarFasilitas()
            If Not daftarFasilitas.Contains(f.NamaFasilitas) Then daftarFasilitas.Add(f.NamaFasilitas)
        Next
        IsiCombo(cboFasilitas, daftarFasilitas)

        dtpTanggal.MaxDate = Date.Today
        dtpTanggal.Value = Date.Today
        BersihkanForm()

        ' Data pilihan berasal dari menu Kelola Data Master (admin)
        If cboLokasi.Items.Count = 0 Then errLaporan.SetError(cboLokasi, "Belum ada data lokasi. Minta admin menambahkannya di Kelola Data Master.")
        If cboFasilitas.Items.Count = 0 Then errLaporan.SetError(cboFasilitas, "Belum ada data fasilitas. Minta admin menambahkannya di Kelola Data Master.")
        ActiveControl = cboLokasi
    End Sub


    Private Sub IsiCombo(cbo As ComboBox, daftar As List(Of String))
        cbo.BeginUpdate()
        cbo.Items.Clear()
        For Each item As String In daftar
            cbo.Items.Add(item)
        Next
        cbo.EndUpdate()
        cbo.SelectedIndex = -1
        cbo.Text = ""
    End Sub

    ' Pilihan unit mengikuti lokasi yang dipilih
    Private Sub cboLokasi_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboLokasi.SelectedIndexChanged
        errLaporan.SetError(cboLokasi, "")
        errLaporan.SetError(cboUnit, "")
        lblUnit.Text = If(cboLokasi.SelectedIndex < 0, "Unit *  (pilih lokasi dulu)", "Unit *")
        If cboLokasi.SelectedIndex < 0 Then
            cboUnit.Items.Clear()
            cboUnit.Text = ""
            cboUnit.Enabled = False
            Exit Sub
        End If
        ' Unit cukup dipilih (1 sampai 10), tanpa mengetik
        IsiCombo(cboUnit, DaftarUnit(cboLokasi.Text))
        cboUnit.Enabled = True
        cboUnit.Focus()
    End Sub

    ' Pilihan unit: 1-10, ditambah unit khusus dari Kelola Data Master (mis. "Lantai 1").
    ' Unit yang dinonaktifkan admin untuk lokasi ini tidak ditawarkan.
    Private Shared Function DaftarUnit(namaLokasi As String) As List(Of String)
        Dim daftar As New List(Of String)()
        Dim nonaktif As List(Of String) = ModDataMaster.DaftarNamaUnitNonaktif(namaLokasi)
        For i As Integer = 1 To 10
            Dim nomor As String = i.ToString()
            If Not nonaktif.Exists(Function(n) String.Equals(n, nomor, StringComparison.OrdinalIgnoreCase)) Then daftar.Add(nomor)
        Next
        For Each u As String In ModDataMaster.DaftarNamaUnit(namaLokasi)
            Dim nama As String = If(u, "").Trim()
            If nama <> "" AndAlso Not daftar.Contains(nama) Then daftar.Add(nama)
        Next
        Return daftar
    End Function

    Private Sub Input_Changed(sender As Object, e As EventArgs) Handles cboUnit.SelectedIndexChanged, txtRuangan.TextChanged, cboFasilitas.SelectedIndexChanged,
                                                                        txtDeskripsi.TextChanged
        errLaporan.SetError(CType(sender, Control), "")
    End Sub

    ' ---------------------------- DESKRIPSI ----------------------------
    Private Sub txtDeskripsi_TextChanged(sender As Object, e As EventArgs) Handles txtDeskripsi.TextChanged
        Dim panjang As Integer = txtDeskripsi.Text.Trim().Length
        lblJumlahKarakter.Text = txtDeskripsi.TextLength.ToString() & " / " & MaksDeskripsi.ToString() & " karakter"
        If panjang = 0 Then
            lblJumlahKarakter.Text &= " (min. " & MinDeskripsi.ToString() & ")"
            lblJumlahKarakter.ForeColor = ModTema.WarnaTeksRedup
        ElseIf panjang < MinDeskripsi Then
            lblJumlahKarakter.Text &= " · kurang " & (MinDeskripsi - panjang).ToString() & " lagi"
            lblJumlahKarakter.ForeColor = ModTema.WarnaPeringatan
        Else
            lblJumlahKarakter.ForeColor = ModTema.WarnaSukses
        End If
    End Sub

    ' ---------------------------- FOTO ----------------------------
    Private Sub btnAmbilFoto_Click(sender As Object, e As EventArgs) Handles btnAmbilFoto.Click
        Try
            Using frm As New FrmKamera()
                If frm.ShowDialog(Me) = DialogResult.OK AndAlso frm.HasilFoto IsNot Nothing Then
                    PasangFoto(frm.HasilFoto, "Foto dari kamera")
                End If
            End Using
        Catch ex As Exception
            ' Mis. paket OpenCvSharp belum ter-restore
            MessageBox.Show("Kamera tidak dapat dibuka: " & ex.Message & vbCrLf & vbCrLf &
                            "Gunakan tombol Unggah File sebagai gantinya.", "Ambil Foto", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    Private Sub btnUnggahFoto_Click(sender As Object, e As EventArgs) Handles btnUnggahFoto.Click
        If ofdFoto.ShowDialog(Me) <> DialogResult.OK Then Exit Sub
        MuatFotoDariFile(ofdFoto.FileName)
    End Sub

    Private Sub MuatFotoDariFile(lokasiFile As String)
        Try
            Cursor = Cursors.WaitCursor
            Dim data As Byte() = ModFoto.SiapkanFoto(lokasiFile)
            PasangFoto(data, Path.GetFileName(lokasiFile))
        Catch ex As Exception
            MessageBox.Show("File tidak dapat dipakai sebagai foto." & vbCrLf & ex.Message, "Foto Kerusakan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Finally
            Cursor = Cursors.Default
        End Try
    End Sub

    ' Menyimpan foto ke variabel form lalu menampilkannya
    Private Sub PasangFoto(data As Byte(), sumber As String)
        If data Is Nothing OrElse data.Length = 0 Then Exit Sub
        If data.Length > ModFoto.UkuranMaksimumByte Then
            MessageBox.Show("Ukuran foto terlalu besar. Pilih foto lain.", "Foto Kerusakan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        Dim gambar As Image = ModFoto.BytesKeGambar(data)
        If gambar Is Nothing Then
            MessageBox.Show("Foto tidak dapat ditampilkan.", "Foto Kerusakan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        fotoKerusakan = data
        TampilkanFoto(gambar)
        lblFotoInfo.Text = "Foto terlampir: " & sumber & " (" & (data.Length \ 1024).ToString() & " KB)." & vbCrLf & "Klik foto untuk memperbesar."
        lblFotoInfo.ForeColor = Color.FromArgb(22, 101, 52)
    End Sub

    Private Sub TampilkanFoto(gambar As Image)
        Dim lama As Image = picFoto.Image
        picFoto.Image = gambar
        If lama IsNot Nothing Then lama.Dispose()
        Dim adaFoto As Boolean = (gambar IsNot Nothing)
        picFoto.Visible = adaFoto
        lblPlaceholderFoto.Visible = Not adaFoto
        btnHapusFoto.Visible = adaFoto
        btnAmbilFoto.Text = If(adaFoto, "Foto Ulang", "Ambil Foto")
        btnUnggahFoto.Text = If(adaFoto, "Ganti File", "Unggah File")
        pnlAreaFoto.Invalidate()
    End Sub

    Private Sub HapusFoto()
        fotoKerusakan = Nothing
        TampilkanFoto(Nothing)
        lblFotoInfo.Text = "Format JPG / PNG. Foto otomatis dikecilkan sebelum dikirim."
        lblFotoInfo.ForeColor = ModTema.WarnaTeksRedup
    End Sub

    Private Sub btnHapusFoto_Click(sender As Object, e As EventArgs) Handles btnHapusFoto.Click
        HapusFoto()
    End Sub

    Private Sub picFoto_Click(sender As Object, e As EventArgs) Handles picFoto.Click
        ModFoto.TampilkanFotoBesar(Me, picFoto.Image, "Foto Kerusakan")
    End Sub

    ' Garis putus-putus di sekeliling area foto (biru saat file diseret ke atasnya)
    Private Sub pnlAreaFoto_Paint(sender As Object, e As PaintEventArgs) Handles pnlAreaFoto.Paint
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
        Dim warna As Color = If(sedangSeret, ModTema.WarnaUtama, Color.FromArgb(203, 213, 225))
        Dim tebal As Single = If(sedangSeret, 2.0F, 1.5F) * pnlAreaFoto.DeviceDpi / 96.0F
        Dim r As New RectangleF(tebal / 2, tebal / 2, pnlAreaFoto.Width - tebal - 1, pnlAreaFoto.Height - tebal - 1)
        Using jalur As GraphicsPath = ModTema.JalurBulat(r, 10.0F * pnlAreaFoto.DeviceDpi / 96.0F)
            Using pena As New Pen(warna, tebal)
                If picFoto.Image Is Nothing Then pena.DashStyle = DashStyle.Dash
                e.Graphics.DrawPath(pena, jalur)
            End Using
        End Using
    End Sub

    Private Sub pnlAreaFoto_Resize(sender As Object, e As EventArgs) Handles pnlAreaFoto.Resize
        pnlAreaFoto.Invalidate()
    End Sub

    Private Sub AturSorotSeret(aktif As Boolean)
        sedangSeret = aktif
        Dim latar As Color = If(aktif, ModTema.WarnaUtamaMuda, Color.FromArgb(248, 250, 255))
        pnlAreaFoto.BackColor = latar
        lblPlaceholderFoto.BackColor = latar
        picFoto.BackColor = latar
        pnlAreaFoto.Invalidate()
    End Sub

    Private Shared Function FileDariSeret(e As DragEventArgs) As String
        If e.Data Is Nothing OrElse Not e.Data.GetDataPresent(DataFormats.FileDrop) Then Return Nothing
        Dim daftar As String() = TryCast(e.Data.GetData(DataFormats.FileDrop), String())
        If daftar Is Nothing OrElse daftar.Length = 0 Then Return Nothing
        If Not ModFoto.FileGambarDidukung(daftar(0)) Then Return Nothing
        Return daftar(0)
    End Function

    Private Sub AreaFoto_DragEnter(sender As Object, e As DragEventArgs)
        If FileDariSeret(e) IsNot Nothing Then
            e.Effect = DragDropEffects.Copy
            AturSorotSeret(True)
        Else
            e.Effect = DragDropEffects.None
        End If
    End Sub

    Private Sub AreaFoto_DragLeave(sender As Object, e As EventArgs)
        AturSorotSeret(False)
    End Sub

    Private Sub AreaFoto_DragDrop(sender As Object, e As DragEventArgs)
        AturSorotSeret(False)
        Dim lokasiFile As String = FileDariSeret(e)
        If lokasiFile IsNot Nothing Then MuatFotoDariFile(lokasiFile)
    End Sub

    ' Ctrl+V: tempel gambar dari papan klip (mis. hasil Snipping Tool) bila fokus tidak di kotak teks
    Private Sub FrmBuatLaporanPelapor_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        If e.Control AndAlso e.KeyCode = Keys.V AndAlso Not TypeOf ActiveControl Is TextBox AndAlso Not TypeOf ActiveControl Is ComboBox Then
            Try
                If Clipboard.ContainsImage() Then
                    Using gambar As Image = Clipboard.GetImage()
                        PasangFoto(ModFoto.SiapkanFotoDariGambar(gambar), "Gambar dari clipboard")
                    End Using
                    e.Handled = True
                    e.SuppressKeyPress = True
                ElseIf Clipboard.ContainsFileDropList() AndAlso Clipboard.GetFileDropList().Count > 0 Then
                    Dim lokasiFile As String = Clipboard.GetFileDropList()(0)
                    If ModFoto.FileGambarDidukung(lokasiFile) Then
                        MuatFotoDariFile(lokasiFile)
                        e.Handled = True
                        e.SuppressKeyPress = True
                    End If
                End If
            Catch ex As Exception
                MessageBox.Show("Gambar dari clipboard tidak dapat dipakai." & vbCrLf & ex.Message, "Foto Kerusakan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try
        End If
    End Sub

    ' ---------------------------- VALIDASI & SIMPAN ----------------------------
    Private Function ValidasiInput() As Boolean
        errLaporan.Clear()
        Dim valid As Boolean = True
        Dim pertamaSalah As Control = Nothing

        If cboLokasi.SelectedIndex < 0 Then
            errLaporan.SetError(cboLokasi, "Pilih lokasi.")
            If pertamaSalah Is Nothing Then pertamaSalah = cboLokasi
            valid = False
        End If

        If cboUnit.SelectedIndex < 0 Then
            errLaporan.SetError(cboUnit, "Pilih unit.")
            If pertamaSalah Is Nothing Then pertamaSalah = cboUnit
            valid = False
        End If

        If txtRuangan.Text.Trim().Length < 2 Then
            errLaporan.SetError(txtRuangan, "Ketik nama atau nomor ruangan.")
            If pertamaSalah Is Nothing Then pertamaSalah = txtRuangan
            valid = False
        End If

        If cboFasilitas.SelectedIndex < 0 Then
            errLaporan.SetError(cboFasilitas, "Pilih fasilitas yang rusak.")
            If pertamaSalah Is Nothing Then pertamaSalah = cboFasilitas
            valid = False
        End If

        If dtpTanggal.Value.Date > Date.Today Then
            errLaporan.SetError(dtpTanggal, "Tanggal tidak boleh lebih besar dari hari ini.")
            If pertamaSalah Is Nothing Then pertamaSalah = dtpTanggal
            valid = False
        End If

        If Not ModValidasi.PanjangMinimal(txtDeskripsi, errLaporan, MinDeskripsi, "Deskripsi minimal " & MinDeskripsi.ToString() & " karakter.") Then
            If pertamaSalah Is Nothing Then pertamaSalah = txtDeskripsi
            valid = False
        End If

        If pertamaSalah IsNot Nothing AndAlso pertamaSalah.Enabled Then pertamaSalah.Focus()
        Return valid
    End Function

    Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
        If Not ModSession.HarusRole("Mahasiswa") OrElse Not ValidasiInput() Then Exit Sub

        ' Pengingat ringan bila belum ada foto (tetap boleh dikirim tanpa foto)
        If fotoKerusakan Is Nothing Then
            Dim jawab As DialogResult = MessageBox.Show("Laporan belum dilengkapi foto kerusakan." & vbCrLf &
                                                        "Foto membantu teknisi memahami masalahnya lebih cepat." & vbCrLf & vbCrLf &
                                                        "Kirim tanpa foto?", "Kirim Laporan", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            If jawab <> DialogResult.Yes Then Exit Sub
        End If

        Dim teksAsli As String = btnSimpan.Text
        btnSimpan.Enabled = False
        btnSimpan.Text = "Mengirim..."
        Cursor = Cursors.WaitCursor
        Dim berhasil As Boolean
        Try
            btnSimpan.Refresh()
            berhasil = ModLaporan.BuatLaporan(cboLokasi.Text, cboUnit.Text, txtRuangan.Text, cboFasilitas.Text,
                                              txtDeskripsi.Text, dtpTanggal.Value.Date, fotoKerusakan)
        Finally
            Cursor = Cursors.Default
            btnSimpan.Text = teksAsli
            btnSimpan.Enabled = True
        End Try

        If berhasil Then
            Dim kode As String = ModLaporan.KodeLaporanTerakhir
            Dim denganFoto As Boolean = (fotoKerusakan IsNot Nothing)
            BersihkanForm()
            lblKodeLaporan.Text = "Terkirim: " & kode
            lblKodeLaporan.BackColor = ModTema.WarnaSuksesMuda
            lblKodeLaporan.ForeColor = Color.FromArgb(22, 101, 52)
            MessageBox.Show("Laporan berhasil dikirim" & If(denganFoto, " beserta foto kerusakan", "") & "." & vbCrLf & vbCrLf &
                            "Kode laporan: " & kode & vbCrLf &
                            "Pantau statusnya di menu Riwayat Laporan.", "Laporan Terkirim", MessageBoxButtons.OK, MessageBoxIcon.Information)
            cboLokasi.Focus()
        End If
    End Sub

    Private Sub btnBersihkan_Click(sender As Object, e As EventArgs) Handles btnBersihkan.Click
        Dim jawab As DialogResult = MessageBox.Show(
            "Semua isian laporan yang belum dikirim akan dikosongkan, termasuk lokasi, unit, ruangan, fasilitas, deskripsi, dan foto." & vbCrLf & vbCrLf &
            "Nama pelapor tetap terisi dan tanggal kejadian dikembalikan ke hari ini." & vbCrLf & vbCrLf &
            "Apakah Anda yakin ingin membersihkan formulir?",
            "Konfirmasi Bersihkan Form", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2)

        If jawab <> DialogResult.Yes Then Exit Sub

        BersihkanForm()
        cboLokasi.Focus()
    End Sub

    Private Sub BersihkanForm()
        cboLokasi.SelectedIndex = -1
        cboUnit.Items.Clear()
        cboUnit.Enabled = False
        lblUnit.Text = "Unit *  (pilih lokasi dulu)"
        txtRuangan.Clear()
        cboFasilitas.SelectedIndex = -1
        txtDeskripsi.Clear()
        txtDeskripsi_TextChanged(txtDeskripsi, EventArgs.Empty)
        HapusFoto()
        lblKodeLaporan.Text = "Kode: otomatis saat dikirim"
        lblKodeLaporan.BackColor = Color.FromArgb(241, 245, 249)
        lblKodeLaporan.ForeColor = ModTema.WarnaTeksRedup
        dtpTanggal.MaxDate = Date.Today
        dtpTanggal.Value = Date.Today
        errLaporan.Clear()
    End Sub

    Private Sub FrmBuatLaporanPelapor_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        Dim lama As Image = picFoto.Image
        picFoto.Image = Nothing
        If lama IsNot Nothing Then lama.Dispose()
    End Sub
End Class
