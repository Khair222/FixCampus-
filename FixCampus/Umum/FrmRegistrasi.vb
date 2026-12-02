Option Strict On
Option Explicit On

Imports System.Drawing.Drawing2D

Public Class FrmRegistrasi

    Public Sub New()
        InitializeComponent()
        TataTampilan()
        ModTema.TerapkanTema(Me)
        TengahkanIsiTombol(btnDaftar)
        TengahkanIsiTombol(btnBatal)
        ' Batas panjang mengikuti kolom tabel users
        txtUsername.MaxLength = 20
        txtNama.MaxLength = 120
        txtEmail.MaxLength = 150
        txtNim.MaxLength = 20
    End Sub

    ' ---------------------------- TAMPILAN ----------------------------
    ' Form registrasi dibuat lebih padat agar fokus pengguna tetap pada data
    ' yang diisi, bukan pada ruang kosong di antara form dan tombol aksi.
    Private Sub TataTampilan()
        BackColor = ModTema.WarnaLatar

        Dim px = Function(nilai As Integer) ModTema.Skala(Me, nilai)
        pnlHeaderReg.Height = px(112)
        pnlBawahReg.Height = px(72)
        pnlBawahReg.BackColor = Color.White
        tlpReg.Padding = New Padding(px(36), px(16), px(36), px(12))
        tlpReg.BackColor = Color.White

        Dim tinggiLabel As Integer = px(26)
        Dim tinggiInput As Integer = px(44)
        For Each nomor As Integer In {0, 2, 4, 6}
            tlpReg.RowStyles(nomor).SizeType = SizeType.Absolute
            tlpReg.RowStyles(nomor).Height = tinggiLabel
        Next
        For Each nomor As Integer In {1, 3, 5, 7}
            tlpReg.RowStyles(nomor).SizeType = SizeType.Absolute
            tlpReg.RowStyles(nomor).Height = tinggiInput
        Next
        tlpReg.RowStyles(8).SizeType = SizeType.Absolute
        tlpReg.RowStyles(8).Height = px(30)
        tlpReg.RowStyles(9).SizeType = SizeType.Absolute
        tlpReg.RowStyles(9).Height = px(46)

        BungkusInput(txtNama)
        BungkusInput(txtNim)
        BungkusInput(txtEmail)
        BungkusInput(txtUsername)
        BungkusInput(txtPassword)
        BungkusInput(txtKonfirmasi)

        lblInfoReg.AutoSize = False
        lblInfoReg.Dock = DockStyle.Fill
        lblInfoReg.BackColor = ModTema.WarnaUtamaMuda
        lblInfoReg.ForeColor = ModTema.WarnaUtamaGelap
        lblInfoReg.Font = New Font("Segoe UI", 8.75F)
        lblInfoReg.Padding = New Padding(px(14), 0, px(10), 0)
        lblInfoReg.Margin = New Padding(0, px(4), 0, 0)
        lblInfoReg.TextAlign = ContentAlignment.MiddleLeft
        lblInfoReg.Text = "Data Anda dipakai untuk akun pelapor dan dapat diperbarui setelah masuk."

        BuatHeaderMenarik()
    End Sub

    ' Mengganti kotak input bergaris tipis dengan kartu kecil bersudut lembut.
    Private Sub BungkusInput(txt As TextBox)
        Dim posisi As TableLayoutPanelCellPosition = tlpReg.GetPositionFromControl(txt)
        Dim rentangKolom As Integer = tlpReg.GetColumnSpan(txt)
        Dim marginLama As Padding = txt.Margin
        tlpReg.Controls.Remove(txt)

        Dim kartu As New PanelKartu() With {
            .Dock = DockStyle.Fill,
            .Margin = marginLama,
            .Padding = New Padding(ModTema.Skala(Me, 12), 0, ModTema.Skala(Me, 12), 0),
            .Radius = ModTema.Skala(Me, 8),
            .WarnaTepi = Color.FromArgb(203, 213, 225),
            .BackColor = Color.White,
            .Cursor = Cursors.IBeam
        }

        txt.BorderStyle = BorderStyle.None
        txt.BackColor = Color.White
        txt.Margin = New Padding(0)
        txt.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        kartu.Controls.Add(txt)
        tlpReg.Controls.Add(kartu, posisi.Column, posisi.Row)
        If rentangKolom > 1 Then tlpReg.SetColumnSpan(kartu, rentangKolom)

        Dim letakkanTeks = Sub()
                                 txt.Left = kartu.Padding.Left
                                 txt.Width = Math.Max(1, kartu.ClientSize.Width - kartu.Padding.Horizontal)
                                 txt.Top = Math.Max(0, (kartu.ClientSize.Height - txt.Height) \ 2)
                             End Sub
        letakkanTeks()
        AddHandler kartu.Resize, Sub(s As Object, e As EventArgs) letakkanTeks()
        AddHandler kartu.Click, Sub(s As Object, e As EventArgs) txt.Focus()
        AddHandler txt.Enter, Sub(s As Object, e As EventArgs) kartu.WarnaTepi = ModTema.WarnaUtama
        AddHandler txt.Leave, Sub(s As Object, e As EventArgs) kartu.WarnaTepi = Color.FromArgb(203, 213, 225)
    End Sub

    Private Sub BuatHeaderMenarik()
        Dim px = Function(nilai As Integer) ModTema.Skala(Me, nilai)
        AddHandler pnlHeaderReg.Paint, AddressOf HeaderReg_Paint

        Dim ikon As New PictureBox() With {
            .Size = New Size(px(46), px(46)),
            .Location = New Point(px(34), px(32)),
            .Image = ModTema.IkonKotak("pengguna", px(46), Color.FromArgb(45, 96, 165, 250), Color.White),
            .SizeMode = PictureBoxSizeMode.CenterImage,
            .BackColor = Color.Transparent,
            .TabStop = False
        }
        pnlHeaderReg.Controls.Add(ikon)
        ikon.BringToFront()

        lblJudulReg.Location = New Point(px(96), px(22))
        lblJudulReg.Font = New Font("Segoe UI Semibold", 16.5F)
        lblSubReg.Location = New Point(px(98), px(58))

        Dim badge As New Label() With {
            .AutoSize = True,
            .Text = "PENDAFTARAN MAHASISWA",
            .Font = New Font("Segoe UI Semibold", 7.5F),
            .ForeColor = Color.FromArgb(191, 219, 254),
            .BackColor = Color.Transparent,
            .Location = New Point(px(98), px(10))
        }
        pnlHeaderReg.Controls.Add(badge)
        badge.BringToFront()
    End Sub

    Private Sub HeaderReg_Paint(sender As Object, e As PaintEventArgs)
        Dim area As Rectangle = pnlHeaderReg.ClientRectangle
        If area.Width <= 0 OrElse area.Height <= 0 Then Exit Sub
        Using kuas As New LinearGradientBrush(area, Color.FromArgb(15, 23, 42), Color.FromArgb(30, 64, 175), LinearGradientMode.ForwardDiagonal)
            e.Graphics.FillRectangle(kuas, area)
        End Using
    End Sub

    ' Button WinForms cenderung menata gambar dan teks secara terpisah.
    ' Label ini menjadi satu grup visual yang selalu diletakkan tepat di tengah.
    Private Sub TengahkanIsiTombol(btn As Button)
        Dim gambar As Image = btn.Image
        If gambar Is Nothing OrElse String.IsNullOrWhiteSpace(btn.Text) Then Exit Sub

        Dim isi As New Label() With {
            .Name = "lblIsi" & btn.Name,
            .Text = btn.Text,
            .Image = gambar,
            .AutoSize = False,
            .BackColor = Color.Transparent,
            .ForeColor = btn.ForeColor,
            .Font = btn.Font,
            .ImageAlign = ContentAlignment.MiddleLeft,
            .TextAlign = ContentAlignment.MiddleRight,
            .Cursor = btn.Cursor,
            .TabStop = False
        }

        btn.Image = Nothing
        btn.ForeColor = btn.BackColor
        btn.Controls.Add(isi)

        Dim aturPosisi = Sub()
                              Dim ukuranTeks As Size = TextRenderer.MeasureText(isi.Text, isi.Font)
                              Dim lebarGambar As Integer = If(isi.Image Is Nothing, 0, isi.Image.Width)
                              Dim lebarIsi As Integer = lebarGambar + ModTema.Skala(btn, 6) + ukuranTeks.Width
                              isi.Bounds = New Rectangle(Math.Max(0, (btn.ClientSize.Width - lebarIsi) \ 2), 0,
                                                         lebarIsi, btn.ClientSize.Height)
                          End Sub
        aturPosisi()
        AddHandler btn.Resize, Sub(s As Object, e As EventArgs) aturPosisi()
        AddHandler btn.FontChanged, Sub(s As Object, e As EventArgs) aturPosisi()
        AddHandler isi.Click, Sub(s As Object, e As EventArgs) btn.PerformClick()
    End Sub

    Private Function ValidasiInput() As Boolean
        errRegistrasi.Clear()
        Dim valid As Boolean = True

        If txtNama.Text.Trim() = "" Then
            errRegistrasi.SetError(txtNama, "Nama lengkap wajib diisi.")
            valid = False
        ElseIf Not ModValidasi.SemuaHuruf(txtNama.Text) Then
            errRegistrasi.SetError(txtNama, "Nama lengkap hanya boleh berisi huruf dan spasi.")
            valid = False
        End If

        If txtNim.Text.Trim() = "" Then
            errRegistrasi.SetError(txtNim, "NIM wajib diisi.")
            valid = False
        ElseIf Not ModValidasi.SemuaDigit(txtNim.Text.Trim(), 8, 20) Then
            errRegistrasi.SetError(txtNim, "NIM harus terdiri dari 8 sampai 20 digit angka.")
            valid = False
        End If

        If txtEmail.Text.Trim() = "" Then
            errRegistrasi.SetError(txtEmail, "Email wajib diisi.")
            valid = False
        ElseIf Not txtEmail.Text.Contains("@") OrElse Not txtEmail.Text.Contains(".") Then
            errRegistrasi.SetError(txtEmail, "Format email belum benar.")
            valid = False
        End If

        If txtUsername.Text.Trim() = "" Then
            errRegistrasi.SetError(txtUsername, "Username wajib diisi.")
            valid = False
        ElseIf txtUsername.Text.Trim().Length < 4 OrElse txtUsername.Text.Trim().Length > 20 Then
            errRegistrasi.SetError(txtUsername, "Username 4-20 karakter.")
            valid = False
        ElseIf Not UsernameValid(txtUsername.Text.Trim()) Then
            errRegistrasi.SetError(txtUsername, "Username hanya boleh huruf, angka, titik, dan garis bawah.")
            valid = False
        End If

        If txtPassword.Text = "" Then
            errRegistrasi.SetError(txtPassword, "Password wajib diisi.")
            valid = False
        ElseIf txtPassword.Text.Length < 8 Then
            errRegistrasi.SetError(txtPassword, "Password minimal 8 karakter.")
            valid = False
        End If

        If txtKonfirmasi.Text = "" Then
            errRegistrasi.SetError(txtKonfirmasi, "Ulangi password terlebih dahulu.")
            valid = False
        ElseIf txtPassword.Text <> txtKonfirmasi.Text Then
            errRegistrasi.SetError(txtKonfirmasi, "Password tidak sama.")
            valid = False
        End If

        Return valid
    End Function

    Private Shared Function UsernameValid(teks As String) As Boolean
        For Each c As Char In teks
            If Not (Char.IsLetterOrDigit(c) OrElse c = "."c OrElse c = "_"c) Then Return False
        Next
        Return True
    End Function

    Private Sub Input_TextChanged(sender As Object, e As EventArgs) Handles txtNama.TextChanged, txtNim.TextChanged, txtEmail.TextChanged, txtUsername.TextChanged, txtPassword.TextChanged, txtKonfirmasi.TextChanged
        Dim ctrl As Control = CType(sender, Control)
        errRegistrasi.SetError(ctrl, "")
    End Sub

    Private Sub txtNama_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtNama.KeyPress
        If Not Char.IsControl(e.KeyChar) AndAlso Not Char.IsLetter(e.KeyChar) AndAlso e.KeyChar <> " "c Then
            e.Handled = True
        End If
    End Sub

    Private Sub txtNim_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtNim.KeyPress
        If Not Char.IsControl(e.KeyChar) AndAlso (e.KeyChar < "0"c OrElse e.KeyChar > "9"c) Then
            e.Handled = True
        End If
    End Sub

    Private Sub chkLihatPassword_CheckedChanged(sender As Object, e As EventArgs) Handles chkLihatPassword.CheckedChanged
        txtPassword.UseSystemPasswordChar = Not chkLihatPassword.Checked
        txtKonfirmasi.UseSystemPasswordChar = Not chkLihatPassword.Checked
    End Sub

    Private Sub btnDaftar_Click(sender As Object, e As EventArgs) Handles btnDaftar.Click
        If Not ValidasiInput() Then Exit Sub

        If Not ModKoneksi.TesKoneksi() Then Exit Sub

        Dim hasil As Integer = ModPengguna.DaftarMahasiswa(
            txtUsername.Text.Trim(), txtPassword.Text,
            txtNama.Text.Trim(), txtEmail.Text.Trim(), txtNim.Text.Trim())

        Select Case hasil
            Case ModPengguna.HasilBerhasil
                MessageBox.Show("Registrasi berhasil. Silakan login menggunakan email " & txtEmail.Text.Trim() & ".",
                                "Registrasi Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Me.DialogResult = DialogResult.OK
                Me.Close()
            Case ModPengguna.HasilUsernameDipakai
                errRegistrasi.SetError(txtUsername, "Username sudah dipakai akun lain.")
                txtUsername.Focus()
            Case ModPengguna.HasilEmailDipakai
                errRegistrasi.SetError(txtEmail, "Email sudah terdaftar. Gunakan email lain atau login dengan email tersebut.")
                txtEmail.Focus()
            Case ModPengguna.HasilIdentitasDipakai
                errRegistrasi.SetError(txtNim, "NIM sudah terdaftar pada akun pelapor lain.")
                txtNim.Focus()
            Case Else
                MessageBox.Show("Registrasi belum berhasil. Periksa kembali data yang diisi.",
                                "Registrasi Gagal", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Select
    End Sub

    Private Sub btnBatal_Click(sender As Object, e As EventArgs) Handles btnBatal.Click
        Me.Close()
    End Sub
End Class
