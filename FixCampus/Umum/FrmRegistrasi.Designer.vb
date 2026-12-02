Option Strict On
Option Explicit On

Imports System.ComponentModel
Imports System.Drawing
Imports System.Windows.Forms

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmRegistrasi
    Inherits Form

    Private components As IContainer
    Friend WithEvents tlpReg As TableLayoutPanel
    Friend WithEvents lblNama As Label
    Friend WithEvents txtNama As TextBox
    Friend WithEvents lblNim As Label
    Friend WithEvents lblEmail As Label
    Friend WithEvents txtNim As TextBox
    Friend WithEvents txtEmail As TextBox
    Friend WithEvents lblUsernameReg As Label
    Friend WithEvents txtUsername As TextBox
    Friend WithEvents lblPasswordReg As Label
    Friend WithEvents lblKonfirmasi As Label
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents txtKonfirmasi As TextBox
    Friend WithEvents chkLihatPassword As CheckBox
    Friend WithEvents lblInfoReg As Label
    Friend WithEvents pnlBawahReg As Panel
    Friend WithEvents btnDaftar As Button
    Friend WithEvents btnBatal As Button
    Friend WithEvents pnlGarisReg As Panel
    Friend WithEvents pnlHeaderReg As Panel
    Friend WithEvents lblJudulReg As Label
    Friend WithEvents lblSubReg As Label
    Friend WithEvents errRegistrasi As ErrorProvider

    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then components.Dispose()
        MyBase.Dispose(disposing)
    End Sub

    Private Sub InitializeComponent()
        components = New Container()
        tlpReg = New TableLayoutPanel()
        lblNama = New Label()
        txtNama = New TextBox()
        lblNim = New Label()
        lblEmail = New Label()
        txtNim = New TextBox()
        txtEmail = New TextBox()
        lblUsernameReg = New Label()
        txtUsername = New TextBox()
        lblPasswordReg = New Label()
        lblKonfirmasi = New Label()
        txtPassword = New TextBox()
        txtKonfirmasi = New TextBox()
        chkLihatPassword = New CheckBox()
        lblInfoReg = New Label()
        pnlBawahReg = New Panel()
        btnDaftar = New Button()
        btnBatal = New Button()
        pnlGarisReg = New Panel()
        pnlHeaderReg = New Panel()
        lblJudulReg = New Label()
        lblSubReg = New Label()
        errRegistrasi = New ErrorProvider(components)
        tlpReg.SuspendLayout()
        pnlBawahReg.SuspendLayout()
        pnlHeaderReg.SuspendLayout()
        CType(errRegistrasi, ISupportInitialize).BeginInit()
        SuspendLayout()
        '
        ' tlpReg
        '
        tlpReg.ColumnCount = 2
        tlpReg.RowCount = 10
        tlpReg.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
        tlpReg.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
        tlpReg.RowStyles.Add(New RowStyle(SizeType.Absolute, 30.0F))
        tlpReg.RowStyles.Add(New RowStyle(SizeType.Absolute, 40.0F))
        tlpReg.RowStyles.Add(New RowStyle(SizeType.Absolute, 30.0F))
        tlpReg.RowStyles.Add(New RowStyle(SizeType.Absolute, 40.0F))
        tlpReg.RowStyles.Add(New RowStyle(SizeType.Absolute, 30.0F))
        tlpReg.RowStyles.Add(New RowStyle(SizeType.Absolute, 40.0F))
        tlpReg.RowStyles.Add(New RowStyle(SizeType.Absolute, 30.0F))
        tlpReg.RowStyles.Add(New RowStyle(SizeType.Absolute, 40.0F))
        tlpReg.RowStyles.Add(New RowStyle(SizeType.Absolute, 34.0F))
        tlpReg.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        tlpReg.Controls.Add(lblNama, 0, 0)
        tlpReg.Controls.Add(txtNama, 0, 1)
        tlpReg.Controls.Add(lblNim, 0, 2)
        tlpReg.Controls.Add(lblEmail, 1, 2)
        tlpReg.Controls.Add(txtNim, 0, 3)
        tlpReg.Controls.Add(txtEmail, 1, 3)
        tlpReg.Controls.Add(lblUsernameReg, 0, 4)
        tlpReg.Controls.Add(txtUsername, 0, 5)
        tlpReg.Controls.Add(lblPasswordReg, 0, 6)
        tlpReg.Controls.Add(lblKonfirmasi, 1, 6)
        tlpReg.Controls.Add(txtPassword, 0, 7)
        tlpReg.Controls.Add(txtKonfirmasi, 1, 7)
        tlpReg.Controls.Add(chkLihatPassword, 0, 8)
        tlpReg.Controls.Add(lblInfoReg, 0, 9)
        tlpReg.SetColumnSpan(lblNama, 2)
        tlpReg.SetColumnSpan(txtNama, 2)
        tlpReg.SetColumnSpan(lblUsernameReg, 2)
        tlpReg.SetColumnSpan(txtUsername, 2)
        tlpReg.SetColumnSpan(chkLihatPassword, 2)
        tlpReg.SetColumnSpan(lblInfoReg, 2)
        tlpReg.Dock = DockStyle.Fill
        tlpReg.Margin = New Padding(0)
        tlpReg.Name = "tlpReg"
        tlpReg.Padding = New Padding(36, 16, 36, 12)
        '
        ' lblNama
        '
        lblNama.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        lblNama.AutoSize = True
        lblNama.Font = New Font("Segoe UI Semibold", 9.25F)
        lblNama.ForeColor = Color.FromArgb(15, 23, 42)
        lblNama.Margin = New Padding(0, 0, 0, 4)
        lblNama.Name = "lblNama"
        lblNama.Text = "Nama lengkap"
        '
        ' txtNama
        '
        txtNama.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        txtNama.BorderStyle = BorderStyle.FixedSingle
        txtNama.Font = New Font("Segoe UI", 10.5F)
        txtNama.Margin = New Padding(0, 0, 0, 0)
        txtNama.Name = "txtNama"
        txtNama.PlaceholderText = "Sesuai data akademik"
        '
        ' lblNim
        '
        lblNim.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        lblNim.AutoSize = True
        lblNim.Font = New Font("Segoe UI Semibold", 9.25F)
        lblNim.ForeColor = Color.FromArgb(15, 23, 42)
        lblNim.Margin = New Padding(0, 0, 0, 4)
        lblNim.Name = "lblNim"
        lblNim.Text = "NIM"
        '
        ' lblEmail
        '
        lblEmail.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        lblEmail.AutoSize = True
        lblEmail.Font = New Font("Segoe UI Semibold", 9.25F)
        lblEmail.ForeColor = Color.FromArgb(15, 23, 42)
        lblEmail.Margin = New Padding(0, 0, 0, 4)
        lblEmail.Name = "lblEmail"
        lblEmail.Padding = New Padding(10, 0, 0, 0)
        lblEmail.Text = "Email"
        '
        ' txtNim
        '
        txtNim.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        txtNim.BorderStyle = BorderStyle.FixedSingle
        txtNim.Font = New Font("Segoe UI", 10.5F)
        txtNim.Margin = New Padding(0, 0, 10, 0)
        txtNim.Name = "txtNim"
        txtNim.PlaceholderText = "8-20 digit angka"
        '
        ' txtEmail
        '
        txtEmail.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        txtEmail.BorderStyle = BorderStyle.FixedSingle
        txtEmail.Font = New Font("Segoe UI", 10.5F)
        txtEmail.Margin = New Padding(10, 0, 0, 0)
        txtEmail.Name = "txtEmail"
        txtEmail.PlaceholderText = "nama@email.com"
        '
        ' lblUsernameReg
        '
        lblUsernameReg.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        lblUsernameReg.AutoSize = True
        lblUsernameReg.Font = New Font("Segoe UI Semibold", 9.25F)
        lblUsernameReg.ForeColor = Color.FromArgb(15, 23, 42)
        lblUsernameReg.Margin = New Padding(0, 0, 0, 4)
        lblUsernameReg.Name = "lblUsernameReg"
        lblUsernameReg.Text = "Username"
        '
        ' txtUsername
        '
        txtUsername.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        txtUsername.BorderStyle = BorderStyle.FixedSingle
        txtUsername.Font = New Font("Segoe UI", 10.5F)
        txtUsername.Margin = New Padding(0, 0, 0, 0)
        txtUsername.Name = "txtUsername"
        txtUsername.PlaceholderText = "Minimal 4 karakter"
        '
        ' lblPasswordReg
        '
        lblPasswordReg.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        lblPasswordReg.AutoSize = True
        lblPasswordReg.Font = New Font("Segoe UI Semibold", 9.25F)
        lblPasswordReg.ForeColor = Color.FromArgb(15, 23, 42)
        lblPasswordReg.Margin = New Padding(0, 0, 0, 4)
        lblPasswordReg.Name = "lblPasswordReg"
        lblPasswordReg.Text = "Password"
        '
        ' lblKonfirmasi
        '
        lblKonfirmasi.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        lblKonfirmasi.AutoSize = True
        lblKonfirmasi.Font = New Font("Segoe UI Semibold", 9.25F)
        lblKonfirmasi.ForeColor = Color.FromArgb(15, 23, 42)
        lblKonfirmasi.Margin = New Padding(0, 0, 0, 4)
        lblKonfirmasi.Name = "lblKonfirmasi"
        lblKonfirmasi.Padding = New Padding(10, 0, 0, 0)
        lblKonfirmasi.Text = "Ulangi password"
        '
        ' txtPassword
        '
        txtPassword.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        txtPassword.BorderStyle = BorderStyle.FixedSingle
        txtPassword.Font = New Font("Segoe UI", 10.5F)
        txtPassword.Margin = New Padding(0, 0, 10, 0)
        txtPassword.Name = "txtPassword"
        txtPassword.PlaceholderText = "Minimal 8 karakter"
        txtPassword.UseSystemPasswordChar = True
        '
        ' txtKonfirmasi
        '
        txtKonfirmasi.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        txtKonfirmasi.BorderStyle = BorderStyle.FixedSingle
        txtKonfirmasi.Font = New Font("Segoe UI", 10.5F)
        txtKonfirmasi.Margin = New Padding(10, 0, 0, 0)
        txtKonfirmasi.Name = "txtKonfirmasi"
        txtKonfirmasi.PlaceholderText = "Ketik ulang password"
        txtKonfirmasi.UseSystemPasswordChar = True
        '
        ' chkLihatPassword
        '
        chkLihatPassword.Anchor = AnchorStyles.Left
        chkLihatPassword.AutoSize = True
        chkLihatPassword.Font = New Font("Segoe UI", 9.0F)
        chkLihatPassword.ForeColor = Color.FromArgb(100, 116, 139)
        chkLihatPassword.Margin = New Padding(0)
        chkLihatPassword.Name = "chkLihatPassword"
        chkLihatPassword.Text = "Tampilkan password"
        '
        ' lblInfoReg
        '
        lblInfoReg.Anchor = AnchorStyles.Top Or AnchorStyles.Left
        lblInfoReg.AutoSize = True
        lblInfoReg.Font = New Font("Segoe UI", 8.75F)
        lblInfoReg.ForeColor = Color.FromArgb(100, 116, 139)
        lblInfoReg.Margin = New Padding(0, 6, 0, 0)
        lblInfoReg.Name = "lblInfoReg"
        lblInfoReg.Text = "Setelah mendaftar, silakan login menggunakan username dan password yang baru dibuat."
        '
        ' pnlBawahReg
        '
        pnlBawahReg.Controls.Add(btnDaftar)
        pnlBawahReg.Controls.Add(btnBatal)
        pnlBawahReg.Controls.Add(pnlGarisReg)
        pnlBawahReg.BackColor = Color.White
        pnlBawahReg.Dock = DockStyle.Bottom
        pnlBawahReg.Name = "pnlBawahReg"
        pnlBawahReg.Size = New Size(760, 72)
        '
        ' btnDaftar
        '
        btnDaftar.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnDaftar.Location = New Point(548, 16)
        btnDaftar.Margin = New Padding(0, 0, 0, 0)
        btnDaftar.Name = "btnDaftar"
        btnDaftar.Size = New Size(180, 40)
        btnDaftar.Tag = "utama"
        btnDaftar.Text = "Daftar Sekarang"
        btnDaftar.UseVisualStyleBackColor = True
        '
        ' btnBatal
        '
        btnBatal.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnBatal.Location = New Point(428, 16)
        btnBatal.Margin = New Padding(0, 0, 0, 0)
        btnBatal.Name = "btnBatal"
        btnBatal.Size = New Size(110, 40)
        btnBatal.Tag = "sekunder"
        btnBatal.Text = "Batal"
        btnBatal.UseVisualStyleBackColor = True
        '
        ' pnlGarisReg
        '
        pnlGarisReg.BackColor = Color.FromArgb(226, 232, 240)
        pnlGarisReg.Dock = DockStyle.Top
        pnlGarisReg.Name = "pnlGarisReg"
        pnlGarisReg.Size = New Size(760, 1)
        '
        ' pnlHeaderReg
        '
        pnlHeaderReg.Controls.Add(lblJudulReg)
        pnlHeaderReg.Controls.Add(lblSubReg)
        pnlHeaderReg.BackColor = Color.FromArgb(15, 23, 42)
        pnlHeaderReg.Dock = DockStyle.Top
        pnlHeaderReg.Name = "pnlHeaderReg"
        pnlHeaderReg.Size = New Size(760, 112)
        '
        ' lblJudulReg
        '
        lblJudulReg.Anchor = AnchorStyles.Top Or AnchorStyles.Left
        lblJudulReg.AutoSize = True
        lblJudulReg.Font = New Font("Segoe UI Semibold", 16.0F)
        lblJudulReg.ForeColor = Color.White
        lblJudulReg.Location = New Point(32, 18)
        lblJudulReg.Margin = New Padding(0, 0, 0, 0)
        lblJudulReg.Name = "lblJudulReg"
        lblJudulReg.Text = "Daftar Akun Pelapor"
        '
        ' lblSubReg
        '
        lblSubReg.Anchor = AnchorStyles.Top Or AnchorStyles.Left
        lblSubReg.AutoSize = True
        lblSubReg.Font = New Font("Segoe UI", 9.25F)
        lblSubReg.ForeColor = Color.FromArgb(203, 213, 225)
        lblSubReg.Location = New Point(34, 52)
        lblSubReg.Margin = New Padding(0, 0, 0, 0)
        lblSubReg.Name = "lblSubReg"
        lblSubReg.Text = "Akun mahasiswa untuk melaporkan kerusakan fasilitas kampus."
        '
        ' errRegistrasi
        '
        errRegistrasi.ContainerControl = Me
        '
        ' FrmRegistrasi
        '
        AutoScaleDimensions = New SizeF(96.0F, 96.0F)
        AutoScaleMode = AutoScaleMode.Dpi
        AcceptButton = btnDaftar
        BackColor = Color.White
        CancelButton = btnBatal
        ClientSize = New Size(760, 570)
        Font = New Font("Segoe UI", 9.75F)
        FormBorderStyle = FormBorderStyle.FixedDialog
        MaximizeBox = False
        MinimizeBox = False
        Name = "FrmRegistrasi"
        ShowIcon = False
        ShowInTaskbar = False
        StartPosition = FormStartPosition.CenterParent
        Text = "Registrasi Pelapor - FixCampus"
        Controls.Add(tlpReg)
        Controls.Add(pnlBawahReg)
        Controls.Add(pnlHeaderReg)
        pnlHeaderReg.ResumeLayout(False)
        pnlHeaderReg.PerformLayout()
        pnlBawahReg.ResumeLayout(False)
        pnlBawahReg.PerformLayout()
        tlpReg.ResumeLayout(False)
        tlpReg.PerformLayout()
        CType(errRegistrasi, ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub
End Class
