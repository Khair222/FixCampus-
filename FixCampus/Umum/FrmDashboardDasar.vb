Option Strict On
Option Explicit On

Imports System.ComponentModel
Imports System.Globalization

' =====================================================================
' FrmDashboardDasar
' Kerangka dashboard yang dipakai bersama oleh Admin, Teknisi, dan
' Pelapor (visual inheritance). Isinya: sidebar menu berikon, header,
' kartu statistik, dan tabel laporan terbaru.
' Form turunan cukup menambah menu lewat TambahMenu() dan mengisi
' kartu lewat MuatBeranda().
' =====================================================================
Public Class FrmDashboardDasar
    Protected formLogin As FrmLogin
    Protected ReadOnly bsLaporan As New BindingSource()
    Private sedangKeluar As Boolean = False
    Private menuAktif As Button = Nothing
    Private menuBeranda As Button = Nothing
    Private ReadOnly budayaId As New CultureInfo("id-ID")

    <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Protected Property JudulBeranda As String = "Dashboard"
    <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Protected Property SubJudulBeranda As String = "Ringkasan laporan kerusakan fasilitas kampus"
    <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Protected Property JumlahBarisTerbaru As Integer = 10

    Public Sub New()
        InitializeComponent()
        If LicenseManager.UsageMode = LicenseUsageMode.Designtime Then Return

        ModTema.TerapkanTema(Me)
        TerapkanTemaDashboard()
        ModTema.GayaMenu(btnKeluarAplikasi, "keluar")
        btnKeluarAplikasi.ForeColor = Color.FromArgb(252, 165, 165)

        cboFilterStatus.Items.Clear()
        cboFilterStatus.Items.AddRange(ModLaporan.DaftarFilterStatus)
        cboFilterStatus.SelectedIndex = 0
    End Sub

    ' Tema dashboard mengacu pada referensi: sidebar navy, header yang lega,
    ' kartu besar bersudut lembut, dan tabel sebagai pusat perhatian.
    Private Sub TerapkanTemaDashboard()
        pnlSidebar.BackColor = ModTema.WarnaSidebar
        AddHandler pnlSidebar.Paint, AddressOf PnlSidebar_Paint
        pnlSidebar.Padding = New Padding(ModTema.Skala(Me, 16), 0, ModTema.Skala(Me, 16), ModTema.Skala(Me, 14))

        pnlLogo.Height = ModTema.Skala(Me, 108)
        lblAplikasi.Location = New Point(ModTema.Skala(Me, 66), ModTema.Skala(Me, 23))
        lblAplikasi.Font = New Font("Segoe UI Semibold", 17.0F)
        lblSubAplikasi.Location = New Point(ModTema.Skala(Me, 68), ModTema.Skala(Me, 57))
        lblSubAplikasi.ForeColor = Color.FromArgb(182, 206, 241)
        TambahLogoSidebar()

        pnlAkun.BackColor = Color.FromArgb(10, 45, 91)
        pnlAkun.WarnaTepi = Color.FromArgb(63, 106, 164)
        pnlAkun.Radius = ModTema.Skala(Me, 14)

        pnlHeader.Height = ModTema.Skala(Me, 104)
        pnlHeader.BackColor = Color.White
        lblJudulHalaman.Location = New Point(ModTema.Skala(Me, 30), ModTema.Skala(Me, 17))
        lblJudulHalaman.Font = New Font("Segoe UI Semibold", 20.0F)
        lblSubJudul.Location = New Point(ModTema.Skala(Me, 32), ModTema.Skala(Me, 57))
        lblSubJudul.Font = New Font("Segoe UI", 10.5F)
        pnlGarisHeader.BackColor = Color.FromArgb(216, 228, 241)

        pnlKonten.BackColor = ModTema.WarnaLatar
        pnlKonten.Padding = New Padding(ModTema.Skala(Me, 26), ModTema.Skala(Me, 22), ModTema.Skala(Me, 26), ModTema.Skala(Me, 22))
        tlpBeranda.RowStyles(0).SizeType = SizeType.Absolute
        tlpBeranda.RowStyles(0).Height = ModTema.Skala(Me, 124)

        For Each kartu As PanelKartu In {pnlKartu1, pnlKartu2, pnlKartu3, pnlKartu4, pnlKartuTabel}
            kartu.Radius = ModTema.Skala(Me, 16)
            kartu.WarnaTepi = Color.FromArgb(216, 228, 241)
        Next
        pnlKartuTabel.WarnaAksen = ModTema.WarnaUtama
        lblLaporanTerbaru.ForeColor = ModTema.WarnaTeks
        lblPetunjukTabel.BackColor = Color.FromArgb(239, 246, 255)
        lblPetunjukTabel.ForeColor = ModTema.WarnaUtamaGelap
        lblPetunjukTabel.Padding = New Padding(ModTema.Skala(Me, 10), ModTema.Skala(Me, 5), ModTema.Skala(Me, 10), ModTema.Skala(Me, 5))
    End Sub

    Private Sub TambahLogoSidebar()
        If pnlLogo.Controls.ContainsKey("picLogoDashboard") Then Exit Sub
        Dim ukuran As Integer = ModTema.Skala(Me, 46)
        Dim logo As New PictureBox() With {
            .Name = "picLogoDashboard",
            .Location = New Point(ModTema.Skala(Me, 8), ModTema.Skala(Me, 24)),
            .Size = New Size(ukuran, ukuran),
            .SizeMode = PictureBoxSizeMode.CenterImage,
            .BackColor = Color.Transparent,
            .Image = ModTema.IkonKotak("gedung", ukuran, Color.FromArgb(40, 96, 165, 250), Color.FromArgb(191, 219, 254)),
            .TabStop = False
        }
        pnlLogo.Controls.Add(logo)
        logo.BringToFront()
    End Sub

    Private Sub PnlSidebar_Paint(sender As Object, e As PaintEventArgs)
        Dim area As Rectangle = pnlSidebar.ClientRectangle
        If area.Width <= 0 OrElse area.Height <= 0 Then Exit Sub
        Using kuas As New Drawing2D.LinearGradientBrush(area, Color.FromArgb(4, 27, 58), Color.FromArgb(9, 54, 108), Drawing2D.LinearGradientMode.Vertical)
            e.Graphics.FillRectangle(kuas, area)
        End Using
    End Sub

    ' Role yang boleh membuka dashboard ini (diisi form turunan)
    Protected Overridable ReadOnly Property RoleDiharapkan As String
        Get
            Return ""
        End Get
    End Property

    ' ---------------------------- MENU ----------------------------
    Protected Function TambahMenu(teks As String, namaIkon As String, aksi As Action) As Button
        Dim btn As New Button()
        btn.Text = teks
        btn.Height = ModTema.Skala(Me, 50)
        btn.Width = LebarMenu()
        btn.Margin = New Padding(0, 0, 0, ModTema.Skala(Me, 2))
        ModTema.GayaMenu(btn, namaIkon)
        AddHandler btn.Click, Sub(s As Object, e As EventArgs) aksi()
        flpMenu.Controls.Add(btn)
        Return btn
    End Function

    Protected Sub TambahJudulMenu(teks As String)
        Dim lbl As New Label()
        lbl.Text = teks.ToUpperInvariant()
        lbl.AutoSize = False
        lbl.Width = LebarMenu()
        lbl.Height = ModTema.Skala(Me, 26)
        lbl.Margin = New Padding(0, ModTema.Skala(Me, 4), 0, 0)
        lbl.Padding = New Padding(ModTema.Skala(Me, 12), 0, 0, ModTema.Skala(Me, 4))
        lbl.TextAlign = ContentAlignment.BottomLeft
        lbl.Font = New Font("Segoe UI Semibold", 8.0F)
        lbl.ForeColor = Color.FromArgb(100, 116, 139)
        flpMenu.Controls.Add(lbl)
    End Sub

    Protected Sub JadikanMenuBeranda(btn As Button)
        menuBeranda = btn
    End Sub

    Private Function LebarMenu() As Integer
        Return Math.Max(ModTema.Skala(Me, 180), flpMenu.ClientSize.Width - flpMenu.Padding.Horizontal - 2)
    End Function

    Private Sub flpMenu_Resize(sender As Object, e As EventArgs) Handles flpMenu.Resize
        For Each c As Control In flpMenu.Controls
            c.Width = LebarMenu()
        Next
    End Sub

    Protected Sub TandaiAktif(btn As Button)
        If menuAktif IsNot Nothing Then ModTema.AturMenuAktif(menuAktif, False)
        menuAktif = btn
        If menuAktif IsNot Nothing Then ModTema.AturMenuAktif(menuAktif, True)
    End Sub

    ' ---------------------------- HALAMAN ----------------------------
    Private Sub FrmDashboardDasar_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If RoleDiharapkan <> "" AndAlso ModSession.Role <> RoleDiharapkan Then
            MessageBox.Show("Dashboard ini tidak sesuai dengan role akun yang sedang login.", "Akses Ditolak", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Me.Close()
            Exit Sub
        End If

        lblNamaAkun.Text = ModSession.NamaLengkap
        lblRoleAkun.Text = "@" & ModSession.Username & "  •  " & NamaRole(ModSession.Role)
        picAvatar.Image = ModTema.Avatar(ModSession.NamaLengkap, ModTema.Skala(Me, 40), ModTema.WarnaUtama)
        ModTema.JadikanBadge(lblRole, NamaRole(ModSession.Role))
        lblRole.BackColor = ModTema.WarnaUtamaMuda
        lblRole.ForeColor = ModTema.WarnaUtamaGelap

        TampilkanBeranda()
        PerbaruiJam()
        tmrJam.Start()
    End Sub

    Public Shared Function NamaRole(role As String) As String
        If role = "Mahasiswa" Then Return "Pelapor"
        Return role
    End Function

    Public Sub PerbaruiIdentitasAkun()
        lblNamaAkun.Text = ModSession.NamaLengkap
        lblRoleAkun.Text = "@" & ModSession.Username & "  •  " & NamaRole(ModSession.Role)
        Dim gambarLama As Image = picAvatar.Image
        picAvatar.Image = ModTema.Avatar(ModSession.NamaLengkap, ModTema.Skala(Me, 40), ModTema.WarnaUtama)
        If gambarLama IsNot Nothing Then gambarLama.Dispose()
    End Sub

    Protected Sub TampilkanBeranda()
        TutupFormAnak()
        pnlBeranda.Visible = True
        pnlBeranda.BringToFront()
        lblJudulHalaman.Text = JudulBeranda
        lblSubJudul.Text = SubJudulBeranda
        TandaiAktif(menuBeranda)
        MuatBeranda()
    End Sub

    ' Diisi oleh form turunan: kartu statistik + tabel
    Protected Overridable Sub MuatBeranda()
        MuatTabelTerbaru()
    End Sub

    Private Sub TutupFormAnak()
        For i As Integer = pnlKonten.Controls.Count - 1 To 0 Step -1
            Dim frm As Form = TryCast(pnlKonten.Controls(i), Form)
            If frm IsNot Nothing Then
                pnlKonten.Controls.Remove(frm)
                frm.Close()
                frm.Dispose()
            End If
        Next
    End Sub

    Public Sub TampilkanForm(f As Form, judul As String, subJudul As String, Optional menu As Button = Nothing)
        TutupFormAnak()
        pnlBeranda.Visible = False
        lblJudulHalaman.Text = judul
        lblSubJudul.Text = subJudul
        If menu IsNot Nothing Then TandaiAktif(menu)
        ModTema.TampilkanDiPanel(pnlKonten, f)
    End Sub

    ' ---------------------------- KARTU & TABEL ----------------------------
    Protected Sub AturKartu(nomor As Integer, judul As String, nilai As Integer, namaIkon As String, latarIkon As Color, warnaIkon As Color)
        Dim kartu As PanelKartu = Nothing
        Dim lblJudul As Label = Nothing
        Dim lblNilai As Label = Nothing
        Select Case nomor
            Case 1 : kartu = pnlKartu1 : lblJudul = lblJudulKartu1 : lblNilai = lblNilaiKartu1
            Case 2 : kartu = pnlKartu2 : lblJudul = lblJudulKartu2 : lblNilai = lblNilaiKartu2
            Case 3 : kartu = pnlKartu3 : lblJudul = lblJudulKartu3 : lblNilai = lblNilaiKartu3
            Case 4 : kartu = pnlKartu4 : lblJudul = lblJudulKartu4 : lblNilai = lblNilaiKartu4
            Case Else : Exit Sub
        End Select
        lblJudul.Text = judul
        lblNilai.Text = nilai.ToString("N0", budayaId)
        lblNilai.ForeColor = warnaIkon
        kartu.WarnaAksen = warnaIkon
        PasangIkonKartu(kartu, namaIkon, latarIkon, warnaIkon)

        ' Komposisi kartu mengikuti referensi: ikon di kiri, judul dan angka
        ' tersusun vertikal di kanan sehingga angka lebih mudah dipindai.
        Dim kiriIsi As Integer = ModTema.Skala(kartu, 78)
        lblJudul.Location = New Point(kiriIsi, ModTema.Skala(kartu, 20))
        lblNilai.Location = New Point(kiriIsi, ModTema.Skala(kartu, 45))
    End Sub

    ' Ikon kecil di kanan atas membedakan kartu statistik tanpa mengurangi ruang angka.
    Private Sub PasangIkonKartu(kartu As PanelKartu, namaIkon As String, latarIkon As Color, warnaIkon As Color)
        If kartu Is Nothing OrElse Not ModTema.AdaIkon(namaIkon) Then Exit Sub

        Dim pic As PictureBox = TryCast(kartu.Controls("picIkonRingkasan"), PictureBox)
        If pic Is Nothing Then
            pic = New PictureBox() With {
                .Name = "picIkonRingkasan",
                .BackColor = Color.Transparent,
                .SizeMode = PictureBoxSizeMode.CenterImage,
                .Anchor = AnchorStyles.Top Or AnchorStyles.Right,
                .TabStop = False
            }
            kartu.Controls.Add(pic)
        End If

        Dim ukuran As Integer = ModTema.Skala(kartu, 38)
        pic.Size = New Size(ukuran, ukuran)
        pic.Location = New Point(ModTema.Skala(kartu, 20), ModTema.Skala(kartu, 20))
        Dim gambarLama As Image = pic.Image
        pic.Image = ModTema.IkonKotak(namaIkon, ukuran, latarIkon, warnaIkon)
        If gambarLama IsNot Nothing Then gambarLama.Dispose()
        pic.BringToFront()
    End Sub

    Protected Overridable Sub MuatTabelTerbaru()
        Dim dt As DataTable = ModLaporan.AmbilLaporan(txtCariPelapor.Text, cboFilterStatus.Text)
        If dt Is Nothing Then Exit Sub
        While dt.Rows.Count > JumlahBarisTerbaru
            dt.Rows.RemoveAt(dt.Rows.Count - 1)
        End While
        bsLaporan.DataSource = dt
        dgvLaporanTerbaru.AutoGenerateColumns = False
        dgvLaporanTerbaru.DataSource = bsLaporan
        dgvLaporanTerbaru.ClearSelection()
    End Sub

    Private Sub btnCari_Click(sender As Object, e As EventArgs) Handles btnCari.Click, cboFilterStatus.SelectionChangeCommitted
        MuatTabelTerbaru()
    End Sub

    Private Sub txtCariPelapor_KeyDown(sender As Object, e As KeyEventArgs) Handles txtCariPelapor.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            MuatTabelTerbaru()
        End If
    End Sub

    Private Sub dgvLaporanTerbaru_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvLaporanTerbaru.CellClick
        If e.RowIndex < 0 Then Exit Sub
        Dim id As Integer = ModLaporan.IdDariBaris(dgvLaporanTerbaru, e.RowIndex)
        If id > 0 Then BeginInvoke(New Action(Sub() LaporanDiklik(id)))
    End Sub

    ' Aksi saat baris laporan di beranda diklik (diisi form turunan)
    Protected Overridable Sub LaporanDiklik(laporanId As Integer)
    End Sub

    ' ---------------------------- JAM & LAIN-LAIN ----------------------------
    Private Sub PerbaruiJam()
        lblWaktu.Text = Date.Now.ToString("dddd, dd MMMM yyyy   HH:mm", budayaId)
    End Sub

    Private Sub tmrJam_Tick(sender As Object, e As EventArgs) Handles tmrJam.Tick
        PerbaruiJam()
    End Sub

    Private Sub btnTentang_Click(sender As Object, e As EventArgs) Handles btnTentang.Click
        MessageBox.Show("FixCampus - Sistem Pelaporan Kerusakan Fasilitas Kampus" & vbCrLf & vbCrLf &
                        "Kelompok: Fathul, Inggrid, Jere, Bede" & vbCrLf &
                        "Pemrograman Visual - D3 Teknik Informatika",
                        "Tentang FixCampus", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub btnKeluarAplikasi_Click(sender As Object, e As EventArgs) Handles btnKeluarAplikasi.Click
        Dim jawab As DialogResult = MessageBox.Show("Keluar dari akun FixCampus?", "Konfirmasi Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If jawab = DialogResult.Yes Then
            sedangKeluar = True
            ModSession.Logout()
            Me.Close()
        End If
    End Sub

    Private Sub FrmDashboardDasar_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        tmrJam.Stop()
        If Not sedangKeluar Then
            ModSession.Logout()
        End If
    End Sub
End Class
