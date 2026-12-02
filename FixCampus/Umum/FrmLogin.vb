Option Strict On
Option Explicit On

Imports System.Drawing.Drawing2D

Public Class FrmLogin

    Public Sub New()
        InitializeComponent()
        ModTema.TerapkanTema(Me)
        TengahkanIsiTombol(btnLogin)
        TengahkanIsiTombol(btnRegistrasi)
        TengahkanIsiTombol(btnKeluar)
        RapikanIkonFitur()

    End Sub

    ' Layout bawaan Button WinForms tidak selalu memusatkan gabungan gambar dan
    ' teks (terutama saat DPI layar 125%/150%). Label ini dihitung ukurannya
    ' sendiri, lalu ditempatkan tepat di tengah tombol.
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

        ' Sembunyikan isi bawaan tombol; label di atasnya menjadi satu grup visual.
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

    ' Ikon fitur di panel kiri dibuat dalam kotak yang seragam. Ini menggantikan
    ' garis dekoratif lama agar sejalan dengan ikon pada tombol, tanpa menggeser
    ' area formulir login di kanan.
    Private Sub RapikanIkonFitur()
        Dim garis() As Panel = {pnlGarisFitur1, pnlGarisFitur2, pnlGarisFitur3}
        Dim judul() As Label = {lblFitur1, lblFitur2, lblFitur3}
        Dim subjudul() As Label = {lblFitur1Sub, lblFitur2Sub, lblFitur3Sub}
        Dim namaIkon() As String = {"kirim", "riwayat", "foto"}

        For i As Integer = 0 To garis.Length - 1
            Dim garisLama As Panel = garis(i)
            garisLama.Visible = False

            Dim ukuran As Integer = ModTema.Skala(pnlBrand, 32)
            Dim ikon As New PictureBox() With {
                .Name = "picFitur" & (i + 1).ToString(),
                .Size = New Size(ukuran, ukuran),
                .Location = New Point(garisLama.Left, garisLama.Top + Math.Max(0, (garisLama.Height - ukuran) \ 2)),
                .SizeMode = PictureBoxSizeMode.CenterImage,
                .BackColor = Color.Transparent,
                .TabStop = False,
                .Image = ModTema.IkonKotak(namaIkon(i), ukuran, Color.FromArgb(38, 96, 165, 250), Color.White)
            }
            pnlBrand.Controls.Add(ikon)
            ikon.BringToFront()

            Dim kiriTeks As Integer = garisLama.Left + ukuran + ModTema.Skala(pnlBrand, 12)
            judul(i).Left = kiriTeks
            subjudul(i).Left = kiriTeks
        Next
    End Sub

    ' Latar panel kiri dibuat gradasi biru gelap
    Private Sub pnlBrand_Paint(sender As Object, e As PaintEventArgs) Handles pnlBrand.Paint
        Dim r As Rectangle = pnlBrand.ClientRectangle
        If r.Width <= 0 OrElse r.Height <= 0 Then Exit Sub
        Using kuas As New LinearGradientBrush(r, Color.FromArgb(15, 23, 42), Color.FromArgb(30, 58, 138), LinearGradientMode.ForwardDiagonal)
            e.Graphics.FillRectangle(kuas, r)
        End Using
    End Sub

    ' Bingkai kotak input berubah biru saat sedang diketik
    Private Sub Input_Enter(sender As Object, e As EventArgs) Handles txtUsername.Enter, txtPassword.Enter
        Dim kotak As PanelKartu = TryCast(CType(sender, Control).Parent, PanelKartu)
        If kotak IsNot Nothing Then kotak.WarnaTepi = ModTema.WarnaUtama
    End Sub

    Private Sub Input_Leave(sender As Object, e As EventArgs) Handles txtUsername.Leave, txtPassword.Leave
        Dim kotak As PanelKartu = TryCast(CType(sender, Control).Parent, PanelKartu)
        If kotak IsNot Nothing Then kotak.WarnaTepi = ModTema.WarnaGaris
    End Sub

    Private Sub KotakInput_Click(sender As Object, e As EventArgs) Handles pnlUsername.Click, pnlPassword.Click
        If sender Is pnlUsername Then
            txtUsername.Focus()
        Else
            txtPassword.Focus()
        End If
    End Sub

    Private Function ValidasiInput() As Boolean
        errLogin.Clear()
        Dim valid As Boolean = True

        If txtUsername.Text.Trim() = "" Then
            errLogin.SetError(pnlUsername, "Email wajib diisi.")
            valid = False
        End If
        If txtPassword.Text.Trim() = "" Then
            errLogin.SetError(pnlPassword, "Password wajib diisi.")
            valid = False
        End If

        Return valid
    End Function

    Private Sub Input_TextChanged(sender As Object, e As EventArgs) Handles txtUsername.TextChanged, txtPassword.TextChanged
        Dim ctrl As Control = CType(sender, Control)
        errLogin.SetError(ctrl.Parent, "")
    End Sub

    Private Sub chkLihatPassword_CheckedChanged(sender As Object, e As EventArgs) Handles chkLihatPassword.CheckedChanged
        txtPassword.UseSystemPasswordChar = Not chkLihatPassword.Checked
    End Sub

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        If Not ValidasiInput() Then Exit Sub

        ' Koneksi lewat Supabase (HTTPS) + cek versi fungsi database
        Cursor = Cursors.WaitCursor
        Dim terhubung As Boolean = ModKoneksi.TesKoneksi()
        If Not terhubung Then
            Cursor = Cursors.Default
            Exit Sub
        End If

        Dim user As ClsUser = ModPengguna.Login(txtUsername.Text, txtPassword.Text)
        Cursor = Cursors.Default
        If user Is Nothing Then
            Select Case ModPengguna.StatusLoginTerakhir
                Case "EMAIL_SALAH"
                    MessageBox.Show("Email Anda salah atau tidak terdaftar.", "Login gagal", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Case "AKUN_NONAKTIF"
                    MessageBox.Show("Akun ini sedang dinonaktifkan. Hubungi admin FixCampus.", "Login gagal", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Case "PASSWORD_SALAH"
                    MessageBox.Show("Password Anda salah.", "Login gagal", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Case Else
                    If ModPengguna.PesanLoginTerakhir.Trim() = "" Then
                        MessageBox.Show("Email atau password tidak dapat diverifikasi.", "Login gagal", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Else
                        MessageBox.Show("Login tidak dapat diproses." & vbCrLf & ModPengguna.PesanLoginTerakhir,
                                        "Koneksi Database", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    End If
            End Select
            txtPassword.Clear()
            txtPassword.Focus()
            Exit Sub
        End If

        ModSession.Mulai(user)
        txtPassword.Clear()
        Me.Hide()

        Dim dashboard As Form = Nothing
        Select Case ModSession.Role
            Case "Admin"
                dashboard = New FrmDashboardAdmin(Me)
            Case "Mahasiswa"
                dashboard = New FrmDashboardPelapor(Me)
            Case "Teknisi"
                dashboard = New FrmDashboardTeknisi(Me)
            Case Else
                MessageBox.Show("Role akun tidak dikenali.", "Login gagal", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                ModSession.Logout()
                Me.Show()
                Exit Sub
        End Select

        dashboard.ShowDialog(Me)
        dashboard.Dispose()

        ModSession.Logout()
        txtUsername.Clear()
        txtPassword.Clear()
        Me.Show()
        Me.Activate()
        txtUsername.Focus()
    End Sub

    Private Sub btnRegistrasi_Click(sender As Object, e As EventArgs) Handles btnRegistrasi.Click
        Using frm As New FrmRegistrasi()
            frm.ShowDialog(Me)
        End Using

        txtUsername.Focus()
    End Sub

    Private Sub btnKeluar_Click(sender As Object, e As EventArgs) Handles btnKeluar.Click
        Dim jawab As DialogResult = MessageBox.Show("Tutup aplikasi FixCampus?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If jawab = DialogResult.Yes Then
            Application.Exit()
        End If
    End Sub
End Class
