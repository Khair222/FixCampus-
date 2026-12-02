Option Strict On
Option Explicit On

' =====================================================================
' FrmRiwayatLaporanPelapor
' Satu tabel penuh + filter status berbentuk "chip" (dengan jumlah tiap status).
'  - Klik chip      : saring laporan per status
'  - Klik dua kali  : buka jendela Detail Laporan (info lengkap, foto, riwayat status)
'  - Hapus Laporan  : hanya untuk laporan Menunggu yang belum ditugaskan
' =====================================================================
Public Class FrmRiwayatLaporanPelapor
    Private ReadOnly bsRiwayat As New BindingSource()
    Private dtSemua As DataTable = Nothing
    Private statusAktif As String = "Semua"
    Private ReadOnly chipStatus As New Dictionary(Of String, ChipStatus)()
    Private pnlKotakCari As PanelKartu
    Private flpCari As FlowLayoutPanel
    Private modeDuaBaris As Boolean = False

    Public Sub New()
        InitializeComponent()
        ModTema.TerapkanTema(Me)
        PercantikTampilan()
        BuatChipStatus()
        SusunKartuFilter()
    End Sub

    ' Memberi aksen warna seperlunya agar halaman riwayat terasa hidup,
    ' tetapi tabel tetap menjadi pusat perhatian.
    Private Sub PercantikTampilan()
        pnlKartuFilter.BackColor = Color.FromArgb(248, 250, 255)
        pnlKartuFilter.WarnaTepi = Color.FromArgb(191, 219, 254)
        pnlKartuFilter.WarnaAksen = ModTema.WarnaUtama
        pnlKartuTabel.WarnaAksen = ModTema.WarnaUtama

        lblJumlahLaporan.BackColor = ModTema.WarnaUtamaMuda
        lblJumlahLaporan.ForeColor = ModTema.WarnaUtamaGelap
        lblJumlahLaporan.Padding = New Padding(ModTema.Skala(Me, 12), ModTema.Skala(Me, 5), ModTema.Skala(Me, 12), ModTema.Skala(Me, 5))
        lblJumlahLaporan.Margin = New Padding(ModTema.Skala(Me, 12), 0, 0, 0)

        lblInfoHapus.BackColor = Color.FromArgb(255, 251, 235)
        lblInfoHapus.ForeColor = Color.FromArgb(146, 64, 14)
        lblInfoHapus.Padding = New Padding(ModTema.Skala(Me, 10), ModTema.Skala(Me, 5), ModTema.Skala(Me, 10), ModTema.Skala(Me, 5))
    End Sub

    Private Sub FrmRiwayatLaporanPelapor_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If Not ModSession.HarusRole("Mahasiswa") Then
            Me.Enabled = False
            Exit Sub
        End If
        MuatData()
    End Sub

    ' ---------------------------- CHIP STATUS ----------------------------
    ' Chip berbentuk pil dengan badge jumlah, mis. [Menunggu (1)]
    Private Sub BuatChipStatus()
        flpStatus.SuspendLayout()
        flpStatus.AutoScroll = False
        flpStatus.WrapContents = False
        flpStatus.BackColor = ModTema.WarnaKartu
        For Each status As String In ModLaporan.DaftarFilterStatus
            Dim chip As New ChipStatus()
            chip.Text = status
            chip.Tag = status
            chip.Margin = New Padding(0, 0, ModTema.Skala(Me, 8), 0)
            AddHandler chip.Click, AddressOf Chip_Click
            flpStatus.Controls.Add(chip)
            chipStatus(status) = chip
        Next
        flpStatus.ResumeLayout(True)
        AturGayaChip()
    End Sub

    Private Sub AturGayaChip()
        For Each pasangan As KeyValuePair(Of String, ChipStatus) In chipStatus
            pasangan.Value.Aktif = (pasangan.Key = statusAktif)
        Next
    End Sub

    ' ---------------------------- KARTU FILTER ----------------------------
    ' Kiri: chip status. Kanan: kotak cari bersudut bulat (ikon + teks) dan tombol Cari.
    ' Bila jendela terlalu sempit, kotak cari turun ke baris kedua (chip tidak terpotong).
    Private Sub SusunKartuFilter()
        tlpFilter.SuspendLayout()
        tlpFilter.Controls.Remove(txtCari)
        tlpFilter.Controls.Remove(btnCari)

        pnlKotakCari = New PanelKartu()
        pnlKotakCari.Radius = 10
        pnlKotakCari.WarnaTepi = Color.FromArgb(203, 213, 225)
        pnlKotakCari.Size = New Size(ModTema.Skala(Me, 290), ModTema.Skala(Me, 40))
        pnlKotakCari.Margin = New Padding(0, 0, ModTema.Skala(Me, 8), 0)
        pnlKotakCari.Cursor = Cursors.IBeam
        ' Ikon bisa Nothing (tema memakai PakaiIkon = False). Dulu DrawImage(Nothing)
        ' membuat form ini error saat dibuka, jadi ikon hanya digambar bila ada.
        Dim ikon As Bitmap = ModTema.Ikon("cari", ModTema.Skala(Me, 16), ModTema.WarnaTeksRedup)
        Dim jarakKiri As Integer = If(ikon IsNot Nothing, ModTema.Skala(Me, 38), ModTema.Skala(Me, 12))
        pnlKotakCari.Padding = New Padding(jarakKiri, 0, ModTema.Skala(Me, 10), 0)
        If ikon IsNot Nothing Then
            AddHandler pnlKotakCari.Paint, Sub(s As Object, e As PaintEventArgs)
                                               e.Graphics.DrawImage(ikon, ModTema.Skala(Me, 13), (pnlKotakCari.Height - ikon.Height) \ 2)
                                           End Sub
        End If
        AddHandler pnlKotakCari.Click, Sub(s As Object, e As EventArgs) txtCari.Focus()

        txtCari.BorderStyle = BorderStyle.None
        txtCari.Font = New Font("Segoe UI", 10.5F)
        txtCari.PlaceholderText = "Cari kode, fasilitas, ruangan..."
        txtCari.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        txtCari.Margin = New Padding(0)
        pnlKotakCari.Controls.Add(txtCari)
        AddHandler pnlKotakCari.Resize, AddressOf AturKotakCari
        ' Tepi biru saat sedang mengetik
        AddHandler txtCari.Enter, Sub(s As Object, e As EventArgs) pnlKotakCari.WarnaTepi = ModTema.WarnaUtama
        AddHandler txtCari.Leave, Sub(s As Object, e As EventArgs) pnlKotakCari.WarnaTepi = Color.FromArgb(203, 213, 225)

        btnCari.Size = New Size(ModTema.Skala(Me, 84), ModTema.Skala(Me, 40))
        btnCari.Margin = New Padding(0)
        btnCari.Anchor = AnchorStyles.None

        flpCari = New FlowLayoutPanel()
        flpCari.AutoSize = True
        flpCari.AutoSizeMode = AutoSizeMode.GrowAndShrink
        flpCari.WrapContents = False
        flpCari.BackColor = ModTema.WarnaKartu
        flpCari.Margin = New Padding(ModTema.Skala(Me, 16), 0, 0, 0)
        flpCari.Anchor = AnchorStyles.Right
        flpCari.Controls.Add(pnlKotakCari)
        flpCari.Controls.Add(btnCari)

        tlpFilter.ColumnStyles.Clear()
        tlpFilter.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        tlpFilter.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        tlpFilter.ColumnCount = 2
        tlpFilter.RowStyles.Clear()
        tlpFilter.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        tlpFilter.RowCount = 1
        tlpFilter.Controls.Add(flpStatus, 0, 0)
        tlpFilter.Controls.Add(flpCari, 1, 0)
        flpStatus.Anchor = AnchorStyles.Left
        flpStatus.Dock = DockStyle.None
        flpStatus.AutoSize = True
        flpStatus.AutoSizeMode = AutoSizeMode.GrowAndShrink
        tlpFilter.ResumeLayout(True)

        AturKotakCari(pnlKotakCari, EventArgs.Empty)
        AddHandler pnlKartuFilter.Resize, Sub(s As Object, e As EventArgs) AturModeFilter()
    End Sub

    ' Kotak teks di tengah vertikal kotak cari
    Private Sub AturKotakCari(sender As Object, e As EventArgs)
        txtCari.Width = pnlKotakCari.ClientSize.Width - pnlKotakCari.Padding.Horizontal
        txtCari.Location = New Point(pnlKotakCari.Padding.Left, (pnlKotakCari.ClientSize.Height - txtCari.Height) \ 2)
    End Sub

    ' Satu baris bila cukup lebar; dua baris (chip di atas, kotak cari di bawah) bila sempit
    Private Sub AturModeFilter()
        If flpCari Is Nothing OrElse pnlKartuFilter.Width <= 0 Then Exit Sub
        Dim lebarChip As Integer = 0
        For Each c As Control In flpStatus.Controls
            lebarChip += c.Width + c.Margin.Horizontal
        Next
        Dim tersedia As Integer = pnlKartuFilter.ClientSize.Width - pnlKartuFilter.Padding.Horizontal
        Dim perluDuaBaris As Boolean = lebarChip + flpCari.Width + flpCari.Margin.Horizontal > tersedia
        If perluDuaBaris = modeDuaBaris AndAlso tlpRiwayat.RowStyles(0).Height > 0 Then Exit Sub
        modeDuaBaris = perluDuaBaris

        tlpFilter.SuspendLayout()
        If modeDuaBaris Then
            tlpFilter.ColumnStyles(1).SizeType = SizeType.Absolute
            tlpFilter.ColumnStyles(1).Width = 0
            tlpFilter.RowCount = 2
            If tlpFilter.RowStyles.Count < 2 Then tlpFilter.RowStyles.Add(New RowStyle(SizeType.Percent, 50.0F))
            tlpFilter.RowStyles(0).SizeType = SizeType.Percent : tlpFilter.RowStyles(0).Height = 50
            tlpFilter.RowStyles(1).SizeType = SizeType.Percent : tlpFilter.RowStyles(1).Height = 50
            tlpFilter.SetCellPosition(flpCari, New TableLayoutPanelCellPosition(0, 1))
            flpCari.Anchor = AnchorStyles.Left
            flpCari.Margin = New Padding(0)
            tlpRiwayat.RowStyles(0).Height = ModTema.Skala(Me, 132)
        Else
            tlpFilter.ColumnStyles(1).SizeType = SizeType.AutoSize
            tlpFilter.SetCellPosition(flpCari, New TableLayoutPanelCellPosition(1, 0))
            tlpFilter.RowCount = 1
            While tlpFilter.RowStyles.Count > 1
                tlpFilter.RowStyles.RemoveAt(tlpFilter.RowStyles.Count - 1)
            End While
            tlpFilter.RowStyles(0).SizeType = SizeType.Percent : tlpFilter.RowStyles(0).Height = 100
            flpCari.Anchor = AnchorStyles.Right
            flpCari.Margin = New Padding(ModTema.Skala(Me, 16), 0, 0, 0)
            tlpRiwayat.RowStyles(0).Height = ModTema.Skala(Me, 74)
        End If
        tlpFilter.ResumeLayout(True)
    End Sub

    Protected Overrides Sub OnLoad(e As EventArgs)
        MyBase.OnLoad(e)
        modeDuaBaris = Not modeDuaBaris
        AturModeFilter()
    End Sub

    Private Sub Chip_Click(sender As Object, e As EventArgs)
        Dim chip As ChipStatus = DirectCast(sender, ChipStatus)
        Dim statusDipilih As String = Convert.ToString(chip.Tag)
        If Not ModLaporan.DaftarFilterStatus.Contains(statusDipilih) Then Exit Sub

        statusAktif = statusDipilih
        AturGayaChip()
        TerapkanFilter()
    End Sub

    ' ---------------------------- DATA ----------------------------
    Private Sub btnCari_Click(sender As Object, e As EventArgs) Handles btnCari.Click
        If Not ModSession.HarusRole("Mahasiswa") Then Exit Sub
        MuatData()
    End Sub

    Private Sub txtCari_KeyDown(sender As Object, e As KeyEventArgs) Handles txtCari.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            MuatData()
        End If
    End Sub

    Private Sub MuatData()
        dtSemua = ModLaporan.AmbilLaporan(txtCari.Text, "Semua")
        If dtSemua Is Nothing Then Exit Sub

        ' Jumlah per status ditampilkan di chip, mis. "Menunggu (2)"
        Dim jumlah As New Dictionary(Of String, Integer)()
        For Each r As DataRow In dtSemua.Rows
            Dim st As String = Convert.ToString(r("status"))
            If jumlah.ContainsKey(st) Then jumlah(st) += 1 Else jumlah(st) = 1
        Next
        For Each pasangan As KeyValuePair(Of String, ChipStatus) In chipStatus
            Dim n As Integer = If(pasangan.Key = "Semua", dtSemua.Rows.Count, If(jumlah.ContainsKey(pasangan.Key), jumlah(pasangan.Key), 0))
            pasangan.Value.Jumlah = n
        Next
        AturModeFilter()
        AturGayaChip()
        TerapkanFilter()
    End Sub

    Private Sub TerapkanFilter()
        If dtSemua Is Nothing Then Exit Sub
        Dim dv As New DataView(dtSemua)
        If statusAktif <> "Semua" Then dv.RowFilter = "status = '" & statusAktif.Replace("'", "''") & "'"

        bsRiwayat.DataSource = dv
        dgvRiwayatLaporan.AutoGenerateColumns = False
        dgvRiwayatLaporan.DataSource = bsRiwayat
        dgvRiwayatLaporan.ClearSelection()
        lblJumlahLaporan.Text = dv.Count.ToString() & " laporan"

        Dim kosong As Boolean = (dv.Count = 0)
        lblKosong.Visible = kosong
        dgvRiwayatLaporan.Visible = Not kosong
        If kosong Then
            If dtSemua.Rows.Count = 0 AndAlso txtCari.Text.Trim() = "" Then
                lblKosong.Text = "Belum ada laporan." & vbCrLf & "Buat laporan pertama Anda lewat menu Buat Laporan."
            Else
                lblKosong.Text = "Tidak ada laporan yang cocok dengan filter ini."
            End If
        End If
        PerbaruiTombol()
    End Sub

    ' ---------------------------- PILIHAN & TOMBOL ----------------------------
    Private Sub dgvRiwayatLaporan_SelectionChanged(sender As Object, e As EventArgs) Handles dgvRiwayatLaporan.SelectionChanged
        PerbaruiTombol()
    End Sub

    Private Function BarisTerpilih() As DataRowView
        If dgvRiwayatLaporan.CurrentRow Is Nothing OrElse dgvRiwayatLaporan.SelectedRows.Count = 0 Then Return Nothing
        Return TryCast(dgvRiwayatLaporan.CurrentRow.DataBoundItem, DataRowView)
    End Function

    Private Function BolehDihapus(baris As DataRowView) As Boolean
        If baris Is Nothing Then Return False
        Dim teknisiId As Integer = 0
        Integer.TryParse(Convert.ToString(baris("teknisi_id")), teknisiId)
        Return Convert.ToString(baris("status")) = ModLaporan.StatusMenunggu AndAlso teknisiId = 0
    End Function

    Private Sub PerbaruiTombol()
        Dim baris As DataRowView = BarisTerpilih()
        btnLihatDetail.Enabled = (baris IsNot Nothing)
        btnHapusLaporan.Enabled = BolehDihapus(baris)
    End Sub

    Private Sub BukaDetail()
        Dim baris As DataRowView = BarisTerpilih()
        If baris Is Nothing Then Exit Sub
        Dim laporanId As Integer = ModValidasi.AmbilId(dgvRiwayatLaporan)
        If laporanId = 0 Then Exit Sub
        Using frm As New FrmDetailLaporan(laporanId)
            frm.ShowDialog(Me)
            If frm.AdaPerubahan Then MuatData()
        End Using
    End Sub

    Private Sub btnLihatDetail_Click(sender As Object, e As EventArgs) Handles btnLihatDetail.Click
        BukaDetail()
    End Sub

    Private Sub dgvRiwayatLaporan_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvRiwayatLaporan.CellDoubleClick
        If e.RowIndex >= 0 Then BukaDetail()
    End Sub

    Private Sub dgvRiwayatLaporan_KeyDown(sender As Object, e As KeyEventArgs) Handles dgvRiwayatLaporan.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.Handled = True
            BukaDetail()
        End If
    End Sub

    Private Sub btnHapusLaporan_Click(sender As Object, e As EventArgs) Handles btnHapusLaporan.Click
        If Not ModSession.HarusRole("Mahasiswa") Then Exit Sub

        Dim baris As DataRowView = BarisTerpilih()
        Dim laporanId As Integer = ModValidasi.AmbilId(dgvRiwayatLaporan)
        If baris Is Nothing OrElse laporanId = 0 Then
            MessageBox.Show("Pilih laporan yang ingin dihapus terlebih dahulu.", "Hapus Laporan", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If
        If Not BolehDihapus(baris) Then
            MessageBox.Show("Laporan hanya dapat dihapus selama masih berstatus Menunggu dan belum ditugaskan.", "Hapus Laporan", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        Dim kode As String = Convert.ToString(baris("kode_laporan"))
        Dim jawab As DialogResult = MessageBox.Show("Hapus laporan " & kode & "? Riwayat status awalnya juga akan dihapus.", "Konfirmasi Hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
        If jawab <> DialogResult.Yes Then Exit Sub

        If ModLaporan.HapusLaporanMahasiswa(laporanId) Then
            MuatData()
            MessageBox.Show("Laporan berhasil dihapus.", "FixCampus", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub
End Class
