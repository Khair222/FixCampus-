Option Strict On
Option Explicit On

Imports System.ComponentModel
Imports System.Drawing
Imports System.Windows.Forms

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmLogin
    Inherits Form

    Private components As IContainer
    Friend WithEvents pnlFormLogin As Panel
    Friend WithEvents lblSelamat As Label
    Friend WithEvents lblSubLogin As Label
    Friend WithEvents lblUsername As Label
    Friend WithEvents pnlUsername As PanelKartu
    Friend WithEvents txtUsername As TextBox
    Friend WithEvents lblPassword As Label
    Friend WithEvents pnlPassword As PanelKartu
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents chkLihatPassword As CheckBox
    Friend WithEvents btnLogin As Button
    Friend WithEvents lblBelumPunya As Label
    Friend WithEvents btnRegistrasi As Button
    Friend WithEvents btnKeluar As Button
    Friend WithEvents pnlBrand As Panel
    Friend WithEvents pnlGarisBrand As Panel
    Friend WithEvents lblBrand As Label
    Friend WithEvents lblTagline As Label
    Friend WithEvents pnlGarisFitur1 As Panel
    Friend WithEvents lblFitur1 As Label
    Friend WithEvents lblFitur1Sub As Label
    Friend WithEvents pnlGarisFitur2 As Panel
    Friend WithEvents lblFitur2 As Label
    Friend WithEvents lblFitur2Sub As Label
    Friend WithEvents pnlGarisFitur3 As Panel
    Friend WithEvents lblFitur3 As Label
    Friend WithEvents lblFitur3Sub As Label
    Friend WithEvents errLogin As ErrorProvider

    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then components.Dispose()
        MyBase.Dispose(disposing)
    End Sub

    Private Sub InitializeComponent()
        components = New Container()
        pnlFormLogin = New Panel()
        lblSelamat = New Label()
        lblSubLogin = New Label()
        lblUsername = New Label()
        pnlUsername = New PanelKartu()
        txtUsername = New TextBox()
        lblPassword = New Label()
        pnlPassword = New PanelKartu()
        txtPassword = New TextBox()
        chkLihatPassword = New CheckBox()
        btnLogin = New Button()
        lblBelumPunya = New Label()
        btnRegistrasi = New Button()
        btnKeluar = New Button()
        pnlBrand = New Panel()
        pnlGarisBrand = New Panel()
        lblBrand = New Label()
        lblTagline = New Label()
        pnlGarisFitur1 = New Panel()
        lblFitur1 = New Label()
        lblFitur1Sub = New Label()
        pnlGarisFitur2 = New Panel()
        lblFitur2 = New Label()
        lblFitur2Sub = New Label()
        pnlGarisFitur3 = New Panel()
        lblFitur3 = New Label()
        lblFitur3Sub = New Label()
        errLogin = New ErrorProvider(components)
        pnlFormLogin.SuspendLayout()
        pnlUsername.SuspendLayout()
        pnlPassword.SuspendLayout()
        pnlBrand.SuspendLayout()
        CType(errLogin, ISupportInitialize).BeginInit()
        SuspendLayout()
        '
        ' pnlFormLogin
        '
        pnlFormLogin.Controls.Add(lblSelamat)
        pnlFormLogin.Controls.Add(lblSubLogin)
        pnlFormLogin.Controls.Add(lblUsername)
        pnlFormLogin.Controls.Add(pnlUsername)
        pnlFormLogin.Controls.Add(lblPassword)
        pnlFormLogin.Controls.Add(pnlPassword)
        pnlFormLogin.Controls.Add(chkLihatPassword)
        pnlFormLogin.Controls.Add(btnLogin)
        pnlFormLogin.Controls.Add(lblBelumPunya)
        pnlFormLogin.Controls.Add(btnRegistrasi)
        pnlFormLogin.Controls.Add(btnKeluar)
        pnlFormLogin.BackColor = Color.White
        pnlFormLogin.Dock = DockStyle.Fill
        pnlFormLogin.Name = "pnlFormLogin"
        '
        ' lblSelamat
        '
        lblSelamat.Anchor = AnchorStyles.Top Or AnchorStyles.Left
        lblSelamat.AutoSize = True
        lblSelamat.Font = New Font("Segoe UI Semibold", 20.0F)
        lblSelamat.ForeColor = Color.FromArgb(15, 23, 42)
        lblSelamat.Location = New Point(78, 86)
        lblSelamat.Margin = New Padding(0, 0, 0, 0)
        lblSelamat.Name = "lblSelamat"
        lblSelamat.Text = "Selamat Datang"
        '
        ' lblSubLogin
        '
        lblSubLogin.Anchor = AnchorStyles.Top Or AnchorStyles.Left
        lblSubLogin.AutoSize = True
        lblSubLogin.Font = New Font("Segoe UI", 9.75F)
        lblSubLogin.ForeColor = Color.FromArgb(100, 116, 139)
        lblSubLogin.Location = New Point(81, 128)
        lblSubLogin.Margin = New Padding(0, 0, 0, 0)
        lblSubLogin.Name = "lblSubLogin"
        lblSubLogin.Text = "Masuk ke akun FixCampus Anda untuk melanjutkan."
        '
        ' lblUsername
        '
        lblUsername.Anchor = AnchorStyles.Top Or AnchorStyles.Left
        lblUsername.AutoSize = True
        lblUsername.Font = New Font("Segoe UI Semibold", 9.25F)
        lblUsername.ForeColor = Color.FromArgb(15, 23, 42)
        lblUsername.Location = New Point(80, 180)
        lblUsername.Margin = New Padding(0, 0, 0, 0)
        lblUsername.Name = "lblUsername"
        lblUsername.Text = "Email"
        '
        ' pnlUsername
        '
        pnlUsername.Controls.Add(txtUsername)
        pnlUsername.Location = New Point(80, 204)
        pnlUsername.Name = "pnlUsername"
        pnlUsername.Padding = New Padding(14, 12, 12, 8)
        pnlUsername.Radius = 8
        pnlUsername.Size = New Size(400, 44)
        '
        ' txtUsername
        '
        txtUsername.Anchor = AnchorStyles.Top Or AnchorStyles.Left
        txtUsername.BorderStyle = BorderStyle.None
        txtUsername.Dock = DockStyle.Fill
        txtUsername.Font = New Font("Segoe UI", 10.5F)
        txtUsername.Margin = New Padding(0, 0, 0, 0)
        txtUsername.Name = "txtUsername"
        txtUsername.PlaceholderText = "Masukkan email (atau username)"
        '
        ' lblPassword
        '
        lblPassword.Anchor = AnchorStyles.Top Or AnchorStyles.Left
        lblPassword.AutoSize = True
        lblPassword.Font = New Font("Segoe UI Semibold", 9.25F)
        lblPassword.ForeColor = Color.FromArgb(15, 23, 42)
        lblPassword.Location = New Point(80, 264)
        lblPassword.Margin = New Padding(0, 0, 0, 0)
        lblPassword.Name = "lblPassword"
        lblPassword.Text = "Password"
        '
        ' pnlPassword
        '
        pnlPassword.Controls.Add(txtPassword)
        pnlPassword.Location = New Point(80, 288)
        pnlPassword.Name = "pnlPassword"
        pnlPassword.Padding = New Padding(14, 12, 12, 8)
        pnlPassword.Radius = 8
        pnlPassword.Size = New Size(400, 44)
        '
        ' txtPassword
        '
        txtPassword.Anchor = AnchorStyles.Top Or AnchorStyles.Left
        txtPassword.BorderStyle = BorderStyle.None
        txtPassword.Dock = DockStyle.Fill
        txtPassword.Font = New Font("Segoe UI", 10.5F)
        txtPassword.Margin = New Padding(0, 0, 0, 0)
        txtPassword.Name = "txtPassword"
        txtPassword.PlaceholderText = "Masukkan password"
        txtPassword.UseSystemPasswordChar = True
        '
        ' chkLihatPassword
        '
        chkLihatPassword.AutoSize = True
        chkLihatPassword.Font = New Font("Segoe UI", 9.0F)
        chkLihatPassword.ForeColor = Color.FromArgb(100, 116, 139)
        chkLihatPassword.Location = New Point(81, 342)
        chkLihatPassword.Name = "chkLihatPassword"
        chkLihatPassword.Text = "Tampilkan password"
        '
        ' btnLogin
        '
        btnLogin.Location = New Point(80, 380)
        btnLogin.Margin = New Padding(0, 0, 0, 0)
        btnLogin.Name = "btnLogin"
        btnLogin.Size = New Size(400, 46)
        btnLogin.Tag = "utama"
        btnLogin.Text = "Masuk"
        btnLogin.UseVisualStyleBackColor = True
        '
        ' lblBelumPunya
        '
        lblBelumPunya.Anchor = AnchorStyles.Top Or AnchorStyles.Left
        lblBelumPunya.AutoSize = True
        lblBelumPunya.Font = New Font("Segoe UI", 9.0F)
        lblBelumPunya.ForeColor = Color.FromArgb(100, 116, 139)
        lblBelumPunya.Location = New Point(80, 448)
        lblBelumPunya.Margin = New Padding(0, 0, 0, 0)
        lblBelumPunya.Name = "lblBelumPunya"
        lblBelumPunya.Text = "Belum punya akun pelapor?"
        '
        ' btnRegistrasi
        '
        btnRegistrasi.Location = New Point(80, 472)
        btnRegistrasi.Margin = New Padding(0, 0, 0, 0)
        btnRegistrasi.Name = "btnRegistrasi"
        btnRegistrasi.Size = New Size(400, 40)
        btnRegistrasi.Tag = "lembut"
        btnRegistrasi.Text = "Daftar Akun Pelapor"
        btnRegistrasi.UseVisualStyleBackColor = True
        '
        ' btnKeluar
        '
        btnKeluar.Location = New Point(80, 522)
        btnKeluar.Margin = New Padding(0, 0, 0, 0)
        btnKeluar.Name = "btnKeluar"
        btnKeluar.Size = New Size(400, 40)
        btnKeluar.Tag = "sekunder"
        btnKeluar.Text = "Tutup Aplikasi"
        btnKeluar.UseVisualStyleBackColor = True
        '
        ' pnlBrand
        '
        pnlBrand.Controls.Add(pnlGarisBrand)
        pnlBrand.Controls.Add(lblBrand)
        pnlBrand.Controls.Add(lblTagline)
        pnlBrand.Controls.Add(pnlGarisFitur1)
        pnlBrand.Controls.Add(lblFitur1)
        pnlBrand.Controls.Add(lblFitur1Sub)
        pnlBrand.Controls.Add(pnlGarisFitur2)
        pnlBrand.Controls.Add(lblFitur2)
        pnlBrand.Controls.Add(lblFitur2Sub)
        pnlBrand.Controls.Add(pnlGarisFitur3)
        pnlBrand.Controls.Add(lblFitur3)
        pnlBrand.Controls.Add(lblFitur3Sub)
        pnlBrand.BackColor = Color.FromArgb(15, 23, 42)
        pnlBrand.Dock = DockStyle.Left
        pnlBrand.Name = "pnlBrand"
        pnlBrand.Size = New Size(440, 620)
        '
        ' pnlGarisBrand
        '
        pnlGarisBrand.BackColor = Color.FromArgb(37, 99, 235)
        pnlGarisBrand.Location = New Point(50, 110)
        pnlGarisBrand.Name = "pnlGarisBrand"
        pnlGarisBrand.Size = New Size(48, 5)
        '
        ' lblBrand
        '
        lblBrand.Anchor = AnchorStyles.Top Or AnchorStyles.Left
        lblBrand.AutoSize = True
        lblBrand.BackColor = Color.Transparent
        lblBrand.Font = New Font("Segoe UI Semibold", 26.0F)
        lblBrand.ForeColor = Color.White
        lblBrand.Location = New Point(42, 128)
        lblBrand.Margin = New Padding(0, 0, 0, 0)
        lblBrand.Name = "lblBrand"
        lblBrand.Text = "FixCampus"
        '
        ' lblTagline
        '
        lblTagline.Anchor = AnchorStyles.Top Or AnchorStyles.Left
        lblTagline.AutoSize = False
        lblTagline.BackColor = Color.Transparent
        lblTagline.Font = New Font("Segoe UI", 12.0F)
        lblTagline.ForeColor = Color.FromArgb(203, 213, 225)
        lblTagline.Location = New Point(49, 180)
        lblTagline.Margin = New Padding(0, 0, 0, 0)
        lblTagline.Name = "lblTagline"
        lblTagline.Size = New Size(320, 50)
        lblTagline.Text = "Sistem Pelaporan Kerusakan Fasilitas Kampus"
        '
        ' pnlGarisFitur1
        '
        pnlGarisFitur1.BackColor = Color.FromArgb(96, 165, 250)
        pnlGarisFitur1.Location = New Point(50, 288)
        pnlGarisFitur1.Name = "pnlGarisFitur1"
        pnlGarisFitur1.Size = New Size(3, 38)
        '
        ' lblFitur1
        '
        lblFitur1.Anchor = AnchorStyles.Top Or AnchorStyles.Left
        lblFitur1.AutoSize = True
        lblFitur1.BackColor = Color.Transparent
        lblFitur1.Font = New Font("Segoe UI Semibold", 10.0F)
        lblFitur1.ForeColor = Color.White
        lblFitur1.Location = New Point(62, 287)
        lblFitur1.Margin = New Padding(0, 0, 0, 0)
        lblFitur1.Name = "lblFitur1"
        lblFitur1.Text = "Lapor kerusakan dengan cepat"
        '
        ' lblFitur1Sub
        '
        lblFitur1Sub.Anchor = AnchorStyles.Top Or AnchorStyles.Left
        lblFitur1Sub.AutoSize = True
        lblFitur1Sub.BackColor = Color.Transparent
        lblFitur1Sub.Font = New Font("Segoe UI", 8.75F)
        lblFitur1Sub.ForeColor = Color.FromArgb(148, 163, 184)
        lblFitur1Sub.Location = New Point(63, 307)
        lblFitur1Sub.Margin = New Padding(0, 0, 0, 0)
        lblFitur1Sub.Name = "lblFitur1Sub"
        lblFitur1Sub.Text = "Pilih unit, ruangan, dan fasilitas"
        '
        ' pnlGarisFitur2
        '
        pnlGarisFitur2.BackColor = Color.FromArgb(96, 165, 250)
        pnlGarisFitur2.Location = New Point(50, 344)
        pnlGarisFitur2.Name = "pnlGarisFitur2"
        pnlGarisFitur2.Size = New Size(3, 38)
        '
        ' lblFitur2
        '
        lblFitur2.Anchor = AnchorStyles.Top Or AnchorStyles.Left
        lblFitur2.AutoSize = True
        lblFitur2.BackColor = Color.Transparent
        lblFitur2.Font = New Font("Segoe UI Semibold", 10.0F)
        lblFitur2.ForeColor = Color.White
        lblFitur2.Location = New Point(62, 343)
        lblFitur2.Margin = New Padding(0, 0, 0, 0)
        lblFitur2.Name = "lblFitur2"
        lblFitur2.Text = "Pantau status perbaikan"
        '
        ' lblFitur2Sub
        '
        lblFitur2Sub.Anchor = AnchorStyles.Top Or AnchorStyles.Left
        lblFitur2Sub.AutoSize = True
        lblFitur2Sub.BackColor = Color.Transparent
        lblFitur2Sub.Font = New Font("Segoe UI", 8.75F)
        lblFitur2Sub.ForeColor = Color.FromArgb(148, 163, 184)
        lblFitur2Sub.Location = New Point(63, 363)
        lblFitur2Sub.Margin = New Padding(0, 0, 0, 0)
        lblFitur2Sub.Name = "lblFitur2Sub"
        lblFitur2Sub.Text = "Dari menunggu hingga selesai"
        '
        ' pnlGarisFitur3
        '
        pnlGarisFitur3.BackColor = Color.FromArgb(96, 165, 250)
        pnlGarisFitur3.Location = New Point(50, 400)
        pnlGarisFitur3.Name = "pnlGarisFitur3"
        pnlGarisFitur3.Size = New Size(3, 38)
        '
        ' lblFitur3
        '
        lblFitur3.Anchor = AnchorStyles.Top Or AnchorStyles.Left
        lblFitur3.AutoSize = True
        lblFitur3.BackColor = Color.Transparent
        lblFitur3.Font = New Font("Segoe UI Semibold", 10.0F)
        lblFitur3.ForeColor = Color.White
        lblFitur3.Location = New Point(62, 399)
        lblFitur3.Margin = New Padding(0, 0, 0, 0)
        lblFitur3.Name = "lblFitur3"
        lblFitur3.Text = "Bukti foto hasil perbaikan"
        '
        ' lblFitur3Sub
        '
        lblFitur3Sub.Anchor = AnchorStyles.Top Or AnchorStyles.Left
        lblFitur3Sub.AutoSize = True
        lblFitur3Sub.BackColor = Color.Transparent
        lblFitur3Sub.Font = New Font("Segoe UI", 8.75F)
        lblFitur3Sub.ForeColor = Color.FromArgb(148, 163, 184)
        lblFitur3Sub.Location = New Point(63, 419)
        lblFitur3Sub.Margin = New Padding(0, 0, 0, 0)
        lblFitur3Sub.Name = "lblFitur3Sub"
        lblFitur3Sub.Text = "Dilampirkan langsung oleh teknisi"
        '
        ' errLogin
        '
        errLogin.ContainerControl = Me
        '
        ' FrmLogin
        '
        AutoScaleDimensions = New SizeF(96.0F, 96.0F)
        AutoScaleMode = AutoScaleMode.Dpi
        AcceptButton = btnLogin
        BackColor = Color.White
        ClientSize = New Size(1000, 620)
        Font = New Font("Segoe UI", 9.75F)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        Name = "FrmLogin"
        ShowIcon = False
        StartPosition = FormStartPosition.CenterScreen
        Text = "Login - FixCampus"
        Controls.Add(pnlFormLogin)
        Controls.Add(pnlBrand)
        pnlBrand.ResumeLayout(False)
        pnlBrand.PerformLayout()
        pnlPassword.ResumeLayout(False)
        pnlPassword.PerformLayout()
        pnlUsername.ResumeLayout(False)
        pnlUsername.PerformLayout()
        pnlFormLogin.ResumeLayout(False)
        pnlFormLogin.PerformLayout()
        CType(errLogin, ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub
End Class
