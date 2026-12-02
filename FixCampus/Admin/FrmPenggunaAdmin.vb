Option Strict On
Option Explicit On

Public Class FrmPenggunaAdmin
    Private ReadOnly bsPengguna As New BindingSource()
    Private idTerpilih As Integer = 0
    Private tlpRingkasan As TableLayoutPanel

    Public Sub New()
        InitializeComponent()
        ModTema.TerapkanTema(Me)
        ' Batas panjang mengikuti kolom tabel users supaya tidak gagal saat disimpan
        txtUsername.MaxLength = 20
        txtNama.MaxLength = 120
        txtEmail.MaxLength = 150
        txtNomorIdentitas.MaxLength = 40
        ' Kartu kanan setinggi isinya, tanpa ruang kosong di bawah
        ' Kartu ringkasan mengisi sisa kolom kanan
        tlpRingkasan = ModTema.TambahKartuRingkasan(pnlKartuFormPengguna, "Ringkasan Akun",
                                                    "Akun nonaktif tidak dapat login.")
    End Sub

    Private Sub FrmPenggunaAdmin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If Not ModSession.HarusRole("Admin") Then
            Me.Enabled = False
            Exit Sub
        End If

        BersihkanForm()
        MuatData()

    End Sub

    Private Sub MuatData()
        Dim dt As DataTable = ModPengguna.AmbilPengguna(txtCari.Text)
        If dt Is Nothing Then Exit Sub

        bsPengguna.DataSource = dt
        dgvPengguna.AutoGenerateColumns = False
        dgvPengguna.DataSource = bsPengguna
        dgvPengguna.ClearSelection()
        lblJumlahPengguna.Text = dt.Rows.Count.ToString() & " akun"
        PerbaruiRingkasan(dt)
    End Sub

    Private Sub PerbaruiRingkasan(dt As DataTable)
        Dim admin As Integer = 0, teknisi As Integer = 0, mahasiswa As Integer = 0, nonaktif As Integer = 0
        For Each r As DataRow In dt.Rows
            Select Case Convert.ToString(r("role"))
                Case "Admin" : admin += 1
                Case "Teknisi" : teknisi += 1
                Case "Mahasiswa" : mahasiswa += 1
            End Select
            If Not Convert.ToBoolean(r("aktif")) Then nonaktif += 1
        Next
        ModTema.IsiRingkasan(tlpRingkasan, New List(Of Tuple(Of String, Integer, Color)) From {
            Tuple.Create("Total akun", dt.Rows.Count, ModTema.WarnaTeks),
            Tuple.Create("Mahasiswa (pelapor)", mahasiswa, ModTema.WarnaUtama),
            Tuple.Create("Teknisi", teknisi, ModTema.WarnaUngu),
            Tuple.Create("Admin", admin, ModTema.WarnaPeringatan),
            Tuple.Create("Akun nonaktif", nonaktif, ModTema.WarnaBahaya)
        })
    End Sub

    Private Sub txtCari_KeyDown(sender As Object, e As KeyEventArgs) Handles txtCari.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            MuatData()
        End If
    End Sub


    Private Sub btnCari_Click(sender As Object, e As EventArgs) Handles btnCari.Click, btnRefresh.Click
        If Not ModSession.HarusRole("Admin") Then Exit Sub
        MuatData()
    End Sub

    Private Sub dgvPengguna_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvPengguna.CellClick
        If e.RowIndex < 0 Then Exit Sub

        Dim baris As DataRowView = TryCast(dgvPengguna.Rows(e.RowIndex).DataBoundItem, DataRowView)
        If baris Is Nothing Then Exit Sub
        errPengguna.Clear()

        idTerpilih = ModValidasi.AmbilId(dgvPengguna)
        txtUsername.Text = Convert.ToString(baris("username"))
        txtUsername.ReadOnly = True
        txtNama.Text = Convert.ToString(baris("nama_lengkap"))
        txtEmail.Text = Convert.ToString(baris("email"))
        txtNomorIdentitas.Text = Convert.ToString(baris("nomor_identitas"))
        cboRole.Text = Convert.ToString(baris("role"))
        chkAktif.Checked = Convert.ToBoolean(baris("aktif"))
        txtPassword.Clear()
        lblJudulFormPengguna.Text = "Ubah Akun"
        lblJudulFormPenggunaSub.Text = "Akun @" & txtUsername.Text & " sedang dipilih."
        AturTombol()
    End Sub

    Private Sub AturTombol()
        Dim adaPilihan As Boolean = (idTerpilih > 0)
        btnTambah.Enabled = Not adaPilihan
        btnUbah.Enabled = adaPilihan
        btnUbahPassword.Enabled = adaPilihan
        btnNonaktifkan.Enabled = adaPilihan
    End Sub

    Private Sub btnBersihkan_Click(sender As Object, e As EventArgs) Handles btnBersihkan.Click
        BersihkanForm()
        txtUsername.Focus()
    End Sub

    Private Function ValidasiInput(perluPassword As Boolean) As Boolean
        errPengguna.Clear()
        Dim valid As Boolean = True

        If Not ModValidasi.PanjangMinimal(txtNama, errPengguna, 3, "Nama minimal 3 karakter.") Then
            valid = False
        End If

        Dim username As String = txtUsername.Text.Trim()
        If username = "" OrElse username.Length < 4 OrElse username.Length > 20 OrElse Not UsernameValid(username) Then
            errPengguna.SetError(txtUsername, "Username 4-20 karakter, hanya huruf, angka, titik, dan garis bawah.")
            valid = False
        End If

        If cboRole.SelectedIndex < 0 Then
            errPengguna.SetError(cboRole, "Pilih role terlebih dahulu.")
            valid = False
        End If

        If perluPassword AndAlso txtPassword.Text.Trim().Length < 6 Then
            errPengguna.SetError(txtPassword, "Password minimal 6 karakter.")
            valid = False
        End If

        Dim email As String = txtEmail.Text.Trim()
        If email <> "" AndAlso (Not email.Contains("@") OrElse Not email.Contains(".")) Then
            errPengguna.SetError(txtEmail, "Format email tidak valid.")
            valid = False
        End If

        Return valid
    End Function

    ' Cek karakter username hanya huruf, angka, titik, atau underscore
    Private Function UsernameValid(teks As String) As Boolean
        For Each c As Char In teks
            If Not (Char.IsLetterOrDigit(c) OrElse c = "."c OrElse c = "_"c) Then
                Return False
            End If
        Next
        Return True
    End Function

    Private Sub btnTambah_Click(sender As Object, e As EventArgs) Handles btnTambah.Click
        If Not ModSession.HarusRole("Admin") Then Exit Sub

        idTerpilih = 0
        txtUsername.ReadOnly = False
        If Not ValidasiInput(True) Then Exit Sub

        Select Case ModPengguna.TambahPengguna(txtUsername.Text, txtPassword.Text, txtNama.Text, txtEmail.Text, txtNomorIdentitas.Text, cboRole.Text)
            Case ModPengguna.HasilBerhasil
                MessageBox.Show("Akun @" & txtUsername.Text.Trim() & " berhasil ditambahkan." & vbCrLf &
                                "Login memakai " & If(txtEmail.Text.Trim() = "", "username", "email") & " dan password yang diisi.",
                                "Kelola Pengguna", MessageBoxButtons.OK, MessageBoxIcon.Information)
                MuatData()
                BersihkanForm()
            Case ModPengguna.HasilUsernameDipakai
                errPengguna.SetError(txtUsername, "Username sudah dipakai.")
            Case ModPengguna.HasilEmailDipakai
                errPengguna.SetError(txtEmail, "Email sudah dipakai akun lain (email dipakai untuk login).")
            Case ModPengguna.HasilIdentitasDipakai
                errPengguna.SetError(txtNomorIdentitas, "Nomor identitas sudah dipakai akun " & cboRole.Text & " lain.")
        End Select
    End Sub

    Private Sub btnUbah_Click(sender As Object, e As EventArgs) Handles btnUbah.Click
        If Not ModSession.HarusRole("Admin") Then Exit Sub
        If Not ValidasiInput(False) Then Exit Sub

        If idTerpilih = 0 Then
            errPengguna.SetError(dgvPengguna, "Pilih akun yang akan diubah.")
            Exit Sub
        End If

        If idTerpilih = ModSession.UserId AndAlso (cboRole.Text <> "Admin" OrElse Not chkAktif.Checked) Then
            MessageBox.Show("Akun yang sedang digunakan tidak dapat dinonaktifkan atau diubah rolenya.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' Teknisi yang masih punya tugas aktif: tugasnya harus dialihkan ke teknisi lain
        Dim roleLama As String = ""
        Dim dtAkun As DataTable = TryCast(bsPengguna.DataSource, DataTable)
        If dtAkun IsNot Nothing Then
            For Each r As DataRow In dtAkun.Rows
                If Convert.ToInt32(r("id")) = idTerpilih Then
                    roleLama = Convert.ToString(r("role"))
                    Exit For
                End If
            Next
        End If
        If roleLama = "Teknisi" AndAlso (cboRole.Text <> "Teknisi" OrElse Not chkAktif.Checked) Then
            Dim aktif As Integer = ModPengguna.JumlahTugasAktif(idTerpilih)
            If aktif > 0 Then
                Dim jawab As DialogResult = MessageBox.Show(
                    "Teknisi ini masih memiliki " & aktif.ToString() & " tugas yang belum selesai." & vbCrLf & vbCrLf &
                    "Jika dilanjutkan, tugas tersebut akan muncul di menu Penugasan Teknisi dengan tanda ""perlu teknisi pengganti"" " &
                    "supaya bisa dialihkan ke teknisi lain." & vbCrLf & vbCrLf & "Lanjutkan?",
                    "Tugas Aktif Teknisi", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
                If jawab <> DialogResult.Yes Then Exit Sub
            End If
        End If

        Select Case ModPengguna.UbahPengguna(idTerpilih, txtNama.Text, txtEmail.Text, txtNomorIdentitas.Text, cboRole.Text, chkAktif.Checked)
            Case ModPengguna.HasilBerhasil
                ' Admin mengubah akunnya sendiri: nama & email di sesi ikut diperbarui
                If idTerpilih = ModSession.UserId Then
                    ModSession.NamaLengkap = txtNama.Text.Trim()
                    ModSession.Email = txtEmail.Text.Trim()
                    Dim dashboard As FrmDashboardDasar = If(Me.Parent IsNot Nothing, TryCast(Me.Parent.FindForm(), FrmDashboardDasar), Nothing)
                    If dashboard IsNot Nothing Then dashboard.PerbaruiIdentitasAkun()
                End If
                MessageBox.Show("Data pengguna berhasil diperbarui.", "FixCampus", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Dim idTetap As Integer = idTerpilih
                MuatData()
                PilihAkun(idTetap)
            Case ModPengguna.HasilEmailDipakai
                errPengguna.SetError(txtEmail, "Email sudah dipakai akun lain (email dipakai untuk login).")
            Case ModPengguna.HasilIdentitasDipakai
                errPengguna.SetError(txtNomorIdentitas, "Nomor identitas sudah dipakai akun " & cboRole.Text & " lain.")
        End Select
    End Sub

    ' Setelah tabel dimuat ulang, akun yang sedang diubah tetap terpilih di form
    Private Sub PilihAkun(id As Integer)
        For Each row As DataGridViewRow In dgvPengguna.Rows
            Dim b As DataRowView = TryCast(row.DataBoundItem, DataRowView)
            If b IsNot Nothing AndAlso Convert.ToInt32(b("id")) = id Then
                dgvPengguna.CurrentCell = row.Cells(dgvPengguna.Columns.GetFirstColumn(DataGridViewElementStates.Visible).Index)
                row.Selected = True
                idTerpilih = id
                chkAktif.Checked = Convert.ToBoolean(b("aktif"))
                AturTombol()
                Exit Sub
            End If
        Next
        BersihkanForm()
    End Sub

    Private Sub btnUbahPassword_Click(sender As Object, e As EventArgs) Handles btnUbahPassword.Click
        If Not ModSession.HarusRole("Admin") Then Exit Sub

        If idTerpilih = 0 Then
            errPengguna.SetError(dgvPengguna, "Pilih akun terlebih dahulu.")
            Exit Sub
        End If

        If txtPassword.Text.Trim().Length < 6 Then
            errPengguna.SetError(txtPassword, "Password minimal 6 karakter.")
            Exit Sub
        End If

        errPengguna.Clear()
        If ModPengguna.UbahPassword(idTerpilih, txtPassword.Text) Then
            MessageBox.Show("Password berhasil diperbarui.", "FixCampus", MessageBoxButtons.OK, MessageBoxIcon.Information)
            txtPassword.Clear()
        End If
    End Sub

    Private Sub btnNonaktifkan_Click(sender As Object, e As EventArgs) Handles btnNonaktifkan.Click
        If Not ModSession.HarusRole("Admin") Then Exit Sub

        If idTerpilih = 0 Then
            errPengguna.SetError(dgvPengguna, "Pilih akun yang akan dinonaktifkan.")
            Exit Sub
        End If

        Dim sebelumnya As Boolean = chkAktif.Checked
        chkAktif.Checked = False
        btnUbah_Click(sender, e)
        ' Bila batal / gagal disimpan, centang Aktif dikembalikan seperti semula
        If idTerpilih > 0 AndAlso StatusAktifTersimpan(idTerpilih) Then chkAktif.Checked = sebelumnya
    End Sub

    Private Function StatusAktifTersimpan(id As Integer) As Boolean
        Dim dt As DataTable = TryCast(bsPengguna.DataSource, DataTable)
        If dt Is Nothing Then Return False
        For Each r As DataRow In dt.Rows
            If Convert.ToInt32(r("id")) = id Then Return Convert.ToBoolean(r("aktif"))
        Next
        Return False
    End Function

    Private Sub BersihkanForm()
        idTerpilih = 0
        txtUsername.ReadOnly = False
        txtUsername.Clear()
        txtPassword.Clear()
        txtNama.Clear()
        txtEmail.Clear()
        txtNomorIdentitas.Clear()
        cboRole.SelectedIndex = 2
        chkAktif.Checked = True
        errPengguna.Clear()
        dgvPengguna.ClearSelection()
        lblJudulFormPengguna.Text = "Akun Baru"
        lblJudulFormPenggunaSub.Text = "Isi untuk akun baru atau pilih akun di tabel."
        AturTombol()
    End Sub


End Class