Option Strict On
Option Explicit On

Imports System.ComponentModel
Imports System.Drawing
Imports System.Windows.Forms

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmPenggunaAdmin
    Inherits Form

    Private components As IContainer
    Friend WithEvents tlpPengguna As TableLayoutPanel
    Friend WithEvents pnlKartuFilter As PanelKartu
    Friend WithEvents tlpKartuFilter As TableLayoutPanel
    Friend WithEvents txtCari As TextBox
    Friend WithEvents btnCari As Button
    Friend WithEvents btnRefresh As Button
    Friend WithEvents lblJumlahPengguna As Label
    Friend WithEvents pnlKartuTabel As PanelKartu
    Friend WithEvents dgvPengguna As DataGridView
    Friend WithEvents colId As DataGridViewTextBoxColumn
    Friend WithEvents colUsername As DataGridViewTextBoxColumn
    Friend WithEvents colNama As DataGridViewTextBoxColumn
    Friend WithEvents colEmail As DataGridViewTextBoxColumn
    Friend WithEvents colIdentitas As DataGridViewTextBoxColumn
    Friend WithEvents colRole As DataGridViewTextBoxColumn
    Friend WithEvents colStatusAktif As DataGridViewTextBoxColumn
    Friend WithEvents pnlJarakTabel As Panel
    Friend WithEvents pnlJudulTabel As Panel
    Friend WithEvents lblJudulTabel As Label
    Friend WithEvents lblPetunjuk As Label
    Friend WithEvents pnlKartuFormPengguna As PanelKartu
    Friend WithEvents tlpFormPengguna As TableLayoutPanel
    Friend WithEvents pnlJudulFormPengguna As Panel
    Friend WithEvents lblJudulFormPengguna As Label
    Friend WithEvents lblJudulFormPenggunaSub As Label
    Friend WithEvents lblUsername As Label
    Friend WithEvents txtUsername As TextBox
    Friend WithEvents lblPassword As Label
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents lblNama As Label
    Friend WithEvents txtNama As TextBox
    Friend WithEvents lblEmail As Label
    Friend WithEvents lblNomorIdentitas As Label
    Friend WithEvents txtEmail As TextBox
    Friend WithEvents txtNomorIdentitas As TextBox
    Friend WithEvents lblRole As Label
    Friend WithEvents cboRole As ComboBox
    Friend WithEvents chkAktif As CheckBox
    Friend WithEvents tlpTombolPengguna As TableLayoutPanel
    Friend WithEvents btnTambah As Button
    Friend WithEvents btnUbah As Button
    Friend WithEvents btnUbahPassword As Button
    Friend WithEvents btnNonaktifkan As Button
    Friend WithEvents btnBersihkan As Button
    Friend WithEvents errPengguna As ErrorProvider

    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then components.Dispose()
        MyBase.Dispose(disposing)
    End Sub

    Private Sub InitializeComponent()
        colId = New DataGridViewTextBoxColumn()
        colUsername = New DataGridViewTextBoxColumn()
        colNama = New DataGridViewTextBoxColumn()
        colEmail = New DataGridViewTextBoxColumn()
        colIdentitas = New DataGridViewTextBoxColumn()
        colRole = New DataGridViewTextBoxColumn()
        colStatusAktif = New DataGridViewTextBoxColumn()
        components = New Container()
        tlpPengguna = New TableLayoutPanel()
        pnlKartuFilter = New PanelKartu()
        tlpKartuFilter = New TableLayoutPanel()
        txtCari = New TextBox()
        btnCari = New Button()
        btnRefresh = New Button()
        lblJumlahPengguna = New Label()
        pnlKartuTabel = New PanelKartu()
        dgvPengguna = New DataGridView()
        pnlJarakTabel = New Panel()
        pnlJudulTabel = New Panel()
        lblJudulTabel = New Label()
        lblPetunjuk = New Label()
        pnlKartuFormPengguna = New PanelKartu()
        tlpFormPengguna = New TableLayoutPanel()
        pnlJudulFormPengguna = New Panel()
        lblJudulFormPengguna = New Label()
        lblJudulFormPenggunaSub = New Label()
        lblUsername = New Label()
        txtUsername = New TextBox()
        lblPassword = New Label()
        txtPassword = New TextBox()
        lblNama = New Label()
        txtNama = New TextBox()
        lblEmail = New Label()
        lblNomorIdentitas = New Label()
        txtEmail = New TextBox()
        txtNomorIdentitas = New TextBox()
        lblRole = New Label()
        cboRole = New ComboBox()
        chkAktif = New CheckBox()
        tlpTombolPengguna = New TableLayoutPanel()
        btnTambah = New Button()
        btnUbah = New Button()
        btnUbahPassword = New Button()
        btnNonaktifkan = New Button()
        btnBersihkan = New Button()
        errPengguna = New ErrorProvider(components)
        tlpPengguna.SuspendLayout()
        pnlKartuFilter.SuspendLayout()
        tlpKartuFilter.SuspendLayout()
        pnlKartuTabel.SuspendLayout()
        CType(dgvPengguna, ISupportInitialize).BeginInit()
        pnlJudulTabel.SuspendLayout()
        pnlKartuFormPengguna.SuspendLayout()
        tlpFormPengguna.SuspendLayout()
        pnlJudulFormPengguna.SuspendLayout()
        tlpTombolPengguna.SuspendLayout()
        CType(errPengguna, ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' tlpPengguna
        ' 
        tlpPengguna.BackColor = Color.FromArgb(CByte(241), CByte(245), CByte(249))
        tlpPengguna.ColumnCount = 2
        tlpPengguna.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 60F))
        tlpPengguna.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 40F))
        tlpPengguna.Controls.Add(pnlKartuFilter, 0, 0)
        tlpPengguna.Controls.Add(pnlKartuTabel, 0, 1)
        tlpPengguna.Controls.Add(pnlKartuFormPengguna, 1, 1)
        tlpPengguna.Dock = DockStyle.Fill
        tlpPengguna.Location = New Point(0, 0)
        tlpPengguna.Margin = New Padding(0)
        tlpPengguna.Name = "tlpPengguna"
        tlpPengguna.RowCount = 2
        tlpPengguna.RowStyles.Add(New RowStyle(SizeType.Absolute, 80F))
        tlpPengguna.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlpPengguna.Size = New Size(1040, 620)
        tlpPengguna.TabIndex = 0
        ' 
        ' pnlKartuFilter
        ' 
        pnlKartuFilter.BackColor = Color.White
        tlpPengguna.SetColumnSpan(pnlKartuFilter, 2)
        pnlKartuFilter.Controls.Add(tlpKartuFilter)
        pnlKartuFilter.Dock = DockStyle.Fill
        pnlKartuFilter.Location = New Point(0, 0)
        pnlKartuFilter.Margin = New Padding(0, 0, 0, 16)
        pnlKartuFilter.Name = "pnlKartuFilter"
        pnlKartuFilter.Padding = New Padding(18, 14, 18, 14)
        pnlKartuFilter.Size = New Size(1040, 64)
        pnlKartuFilter.TabIndex = 0
        ' 
        ' tlpKartuFilter
        ' 
        tlpKartuFilter.ColumnCount = 6
        tlpKartuFilter.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlpKartuFilter.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 100F))
        tlpKartuFilter.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 10F))
        tlpKartuFilter.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 165F))
        tlpKartuFilter.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 16F))
        tlpKartuFilter.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 110F))
        tlpKartuFilter.Controls.Add(txtCari, 0, 0)
        tlpKartuFilter.Controls.Add(btnCari, 1, 0)
        tlpKartuFilter.Controls.Add(btnRefresh, 3, 0)
        tlpKartuFilter.Controls.Add(lblJumlahPengguna, 5, 0)
        tlpKartuFilter.Dock = DockStyle.Fill
        tlpKartuFilter.Location = New Point(18, 14)
        tlpKartuFilter.Margin = New Padding(0)
        tlpKartuFilter.Name = "tlpKartuFilter"
        tlpKartuFilter.RowCount = 1
        tlpKartuFilter.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlpKartuFilter.Size = New Size(1004, 36)
        tlpKartuFilter.TabIndex = 0
        ' 
        ' txtCari
        ' 
        txtCari.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        txtCari.BorderStyle = BorderStyle.FixedSingle
        txtCari.Font = New Font("Segoe UI", 10F)
        txtCari.Location = New Point(0, 1)
        txtCari.Margin = New Padding(0, 0, 10, 0)
        txtCari.Name = "txtCari"
        txtCari.PlaceholderText = "Cari username atau nama lengkap..."
        txtCari.Size = New Size(654, 34)
        txtCari.TabIndex = 0
        ' 
        ' btnCari
        ' 
        btnCari.Dock = DockStyle.Fill
        btnCari.Location = New Point(664, 0)
        btnCari.Margin = New Padding(0)
        btnCari.Name = "btnCari"
        btnCari.Size = New Size(92, 36)
        btnCari.TabIndex = 1
        btnCari.Tag = "utama"
        btnCari.Text = "Cari"
        btnCari.UseVisualStyleBackColor = True
        ' 
        ' btnRefresh
        ' 
        btnRefresh.Dock = DockStyle.Fill
        btnRefresh.Location = New Point(774, 0)
        btnRefresh.Margin = New Padding(0)
        btnRefresh.Name = "btnRefresh"
        btnRefresh.Size = New Size(165, 36)
        btnRefresh.TabIndex = 2
        btnRefresh.Tag = "sekunder"
        btnRefresh.Text = "Muat Ulang"
        btnRefresh.UseVisualStyleBackColor = True
        ' 
        ' lblJumlahPengguna
        ' 
        lblJumlahPengguna.Anchor = AnchorStyles.Right
        lblJumlahPengguna.AutoSize = True
        lblJumlahPengguna.Font = New Font("Segoe UI", 9.25F)
        lblJumlahPengguna.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        lblJumlahPengguna.Location = New Point(920, 5)
        lblJumlahPengguna.Margin = New Padding(0)
        lblJumlahPengguna.Name = "lblJumlahPengguna"
        lblJumlahPengguna.Size = New Size(68, 25)
        lblJumlahPengguna.TabIndex = 3
        lblJumlahPengguna.Text = "0 akun"
        ' 
        ' pnlKartuTabel
        ' 
        pnlKartuTabel.BackColor = Color.White
        pnlKartuTabel.Controls.Add(dgvPengguna)
        pnlKartuTabel.Controls.Add(pnlJarakTabel)
        pnlKartuTabel.Controls.Add(pnlJudulTabel)
        pnlKartuTabel.Controls.Add(lblPetunjuk)
        pnlKartuTabel.Dock = DockStyle.Fill
        pnlKartuTabel.Location = New Point(0, 80)
        pnlKartuTabel.Margin = New Padding(0, 0, 10, 0)
        pnlKartuTabel.Name = "pnlKartuTabel"
        pnlKartuTabel.Padding = New Padding(20, 14, 20, 10)
        pnlKartuTabel.Size = New Size(614, 540)
        pnlKartuTabel.TabIndex = 1
        ' 
        ' dgvPengguna
        ' 
        ' Kolom tabel dgvPengguna
        dgvPengguna.Columns.AddRange(New DataGridViewColumn() {colId, colUsername, colNama, colEmail, colIdentitas, colRole, colStatusAktif})
        colId.DataPropertyName = "id"
        colId.HeaderText = "ID"
        colId.Name = "colId"
        colId.ReadOnly = True
        colId.Visible = False
        colUsername.DataPropertyName = "username"
        colUsername.HeaderText = "Username"
        colUsername.Name = "colUsername"
        colUsername.ReadOnly = True
        colNama.DataPropertyName = "nama_lengkap"
        colNama.HeaderText = "Nama Lengkap"
        colNama.Name = "colNama"
        colNama.ReadOnly = True
        colEmail.DataPropertyName = "email"
        colEmail.HeaderText = "Email"
        colEmail.Name = "colEmail"
        colEmail.ReadOnly = True
        colIdentitas.DataPropertyName = "nomor_identitas"
        colIdentitas.HeaderText = "NIM / NIP"
        colIdentitas.Name = "colIdentitas"
        colIdentitas.ReadOnly = True
        colRole.DataPropertyName = "role"
        colRole.HeaderText = "Role"
        colRole.Name = "colRole"
        colRole.ReadOnly = True
        colStatusAktif.DataPropertyName = "status_aktif"
        colStatusAktif.HeaderText = "Status"
        colStatusAktif.Name = "colStatusAktif"
        colStatusAktif.ReadOnly = True
        dgvPengguna.AllowUserToAddRows = False
        dgvPengguna.AllowUserToDeleteRows = False
        dgvPengguna.BackgroundColor = Color.White
        dgvPengguna.BorderStyle = BorderStyle.None
        dgvPengguna.ColumnHeadersHeight = 34
        dgvPengguna.Cursor = Cursors.Hand
        dgvPengguna.Dock = DockStyle.Fill
        dgvPengguna.Location = New Point(20, 56)
        dgvPengguna.MultiSelect = False
        dgvPengguna.Name = "dgvPengguna"
        dgvPengguna.ReadOnly = True
        dgvPengguna.RowHeadersVisible = False
        dgvPengguna.RowHeadersWidth = 62
        dgvPengguna.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvPengguna.Size = New Size(574, 448)
        dgvPengguna.TabIndex = 0
        ' 
        ' pnlJarakTabel
        ' 
        pnlJarakTabel.Dock = DockStyle.Top
        pnlJarakTabel.Location = New Point(20, 48)
        pnlJarakTabel.Name = "pnlJarakTabel"
        pnlJarakTabel.Size = New Size(574, 8)
        pnlJarakTabel.TabIndex = 1
        ' 
        ' pnlJudulTabel
        ' 
        pnlJudulTabel.Controls.Add(lblJudulTabel)
        pnlJudulTabel.Dock = DockStyle.Top
        pnlJudulTabel.Location = New Point(20, 14)
        pnlJudulTabel.Name = "pnlJudulTabel"
        pnlJudulTabel.Size = New Size(574, 34)
        pnlJudulTabel.TabIndex = 2
        ' 
        ' lblJudulTabel
        ' 
        lblJudulTabel.Dock = DockStyle.Fill
        lblJudulTabel.Font = New Font("Segoe UI Semibold", 12F)
        lblJudulTabel.ForeColor = Color.FromArgb(CByte(15), CByte(23), CByte(42))
        lblJudulTabel.Location = New Point(0, 0)
        lblJudulTabel.Margin = New Padding(0)
        lblJudulTabel.Name = "lblJudulTabel"
        lblJudulTabel.Size = New Size(574, 34)
        lblJudulTabel.TabIndex = 0
        lblJudulTabel.Text = "Daftar Akun"
        lblJudulTabel.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblPetunjuk
        ' 
        lblPetunjuk.Dock = DockStyle.Bottom
        lblPetunjuk.Font = New Font("Segoe UI", 8.75F)
        lblPetunjuk.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        lblPetunjuk.Location = New Point(20, 504)
        lblPetunjuk.Margin = New Padding(0)
        lblPetunjuk.Name = "lblPetunjuk"
        lblPetunjuk.Size = New Size(574, 26)
        lblPetunjuk.TabIndex = 3
        lblPetunjuk.Text = "Klik baris untuk mengubah data akun, reset password, atau menonaktifkan akun."
        lblPetunjuk.TextAlign = ContentAlignment.BottomLeft
        ' 
        ' pnlKartuFormPengguna
        ' 
        pnlKartuFormPengguna.AutoScroll = True
        pnlKartuFormPengguna.BackColor = Color.White
        pnlKartuFormPengguna.Controls.Add(tlpFormPengguna)
        pnlKartuFormPengguna.Dock = DockStyle.Fill
        pnlKartuFormPengguna.Location = New Point(634, 80)
        pnlKartuFormPengguna.Margin = New Padding(10, 0, 0, 0)
        pnlKartuFormPengguna.Name = "pnlKartuFormPengguna"
        pnlKartuFormPengguna.Padding = New Padding(22, 18, 22, 18)
        pnlKartuFormPengguna.Size = New Size(406, 540)
        pnlKartuFormPengguna.TabIndex = 2
        ' 
        ' tlpFormPengguna
        ' 
        tlpFormPengguna.AutoSize = True
        tlpFormPengguna.AutoSizeMode = AutoSizeMode.GrowAndShrink
        tlpFormPengguna.ColumnCount = 2
        tlpFormPengguna.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50F))
        tlpFormPengguna.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50F))
        tlpFormPengguna.Controls.Add(pnlJudulFormPengguna, 0, 0)
        tlpFormPengguna.Controls.Add(lblUsername, 0, 1)
        tlpFormPengguna.Controls.Add(txtUsername, 0, 2)
        tlpFormPengguna.Controls.Add(lblPassword, 0, 3)
        tlpFormPengguna.Controls.Add(txtPassword, 0, 4)
        tlpFormPengguna.Controls.Add(lblNama, 0, 5)
        tlpFormPengguna.Controls.Add(txtNama, 0, 6)
        tlpFormPengguna.Controls.Add(lblEmail, 0, 7)
        tlpFormPengguna.Controls.Add(lblNomorIdentitas, 1, 7)
        tlpFormPengguna.Controls.Add(txtEmail, 0, 8)
        tlpFormPengguna.Controls.Add(txtNomorIdentitas, 1, 8)
        tlpFormPengguna.Controls.Add(lblRole, 0, 9)
        tlpFormPengguna.Controls.Add(cboRole, 0, 10)
        tlpFormPengguna.Controls.Add(chkAktif, 1, 10)
        tlpFormPengguna.Controls.Add(tlpTombolPengguna, 0, 11)
        tlpFormPengguna.Dock = DockStyle.Top
        tlpFormPengguna.Location = New Point(22, 18)
        tlpFormPengguna.Margin = New Padding(0)
        tlpFormPengguna.Name = "tlpFormPengguna"
        tlpFormPengguna.RowCount = 12
        tlpFormPengguna.RowStyles.Add(New RowStyle())
        tlpFormPengguna.RowStyles.Add(New RowStyle())
        tlpFormPengguna.RowStyles.Add(New RowStyle())
        tlpFormPengguna.RowStyles.Add(New RowStyle())
        tlpFormPengguna.RowStyles.Add(New RowStyle())
        tlpFormPengguna.RowStyles.Add(New RowStyle())
        tlpFormPengguna.RowStyles.Add(New RowStyle())
        tlpFormPengguna.RowStyles.Add(New RowStyle())
        tlpFormPengguna.RowStyles.Add(New RowStyle())
        tlpFormPengguna.RowStyles.Add(New RowStyle())
        tlpFormPengguna.RowStyles.Add(New RowStyle())
        tlpFormPengguna.RowStyles.Add(New RowStyle())
        tlpFormPengguna.Size = New Size(336, 564)
        tlpFormPengguna.TabIndex = 0
        ' 
        ' pnlJudulFormPengguna
        ' 
        pnlJudulFormPengguna.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        tlpFormPengguna.SetColumnSpan(pnlJudulFormPengguna, 2)
        pnlJudulFormPengguna.Controls.Add(lblJudulFormPengguna)
        pnlJudulFormPengguna.Controls.Add(lblJudulFormPenggunaSub)
        pnlJudulFormPengguna.Location = New Point(0, 0)
        pnlJudulFormPengguna.Margin = New Padding(0, 0, 0, 12)
        pnlJudulFormPengguna.Name = "pnlJudulFormPengguna"
        pnlJudulFormPengguna.Size = New Size(336, 68)
        pnlJudulFormPengguna.TabIndex = 0
        ' 
        ' lblJudulFormPengguna
        ' 
        lblJudulFormPengguna.AutoSize = True
        lblJudulFormPengguna.Font = New Font("Segoe UI Semibold", 12F)
        lblJudulFormPengguna.ForeColor = Color.FromArgb(CByte(15), CByte(23), CByte(42))
        lblJudulFormPengguna.Location = New Point(0, 0)
        lblJudulFormPengguna.Margin = New Padding(0)
        lblJudulFormPengguna.Name = "lblJudulFormPengguna"
        lblJudulFormPengguna.Size = New Size(130, 32)
        lblJudulFormPengguna.TabIndex = 0
        lblJudulFormPengguna.Text = "Data Akun"
        ' 
        ' lblJudulFormPenggunaSub
        ' 
        lblJudulFormPenggunaSub.AutoSize = True
        lblJudulFormPenggunaSub.Font = New Font("Segoe UI", 8.75F)
        lblJudulFormPenggunaSub.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        lblJudulFormPenggunaSub.Location = New Point(1, 38)
        lblJudulFormPenggunaSub.Margin = New Padding(0)
        lblJudulFormPenggunaSub.Name = "lblJudulFormPenggunaSub"
        lblJudulFormPenggunaSub.Size = New Size(351, 25)
        lblJudulFormPenggunaSub.TabIndex = 1
        lblJudulFormPenggunaSub.Text = "Isi untuk akun baru atau pilih akun di tabel."
        ' 
        ' lblUsername
        ' 
        lblUsername.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        lblUsername.AutoSize = True
        tlpFormPengguna.SetColumnSpan(lblUsername, 2)
        lblUsername.Font = New Font("Segoe UI Semibold", 9.25F)
        lblUsername.ForeColor = Color.FromArgb(CByte(15), CByte(23), CByte(42))
        lblUsername.Location = New Point(0, 60)
        lblUsername.Margin = New Padding(0, 0, 0, 4)
        lblUsername.Name = "lblUsername"
        lblUsername.Size = New Size(98, 25)
        lblUsername.TabIndex = 1
        lblUsername.Text = "Username"
        ' 
        ' txtUsername
        ' 
        txtUsername.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        txtUsername.BorderStyle = BorderStyle.FixedSingle
        tlpFormPengguna.SetColumnSpan(txtUsername, 2)
        txtUsername.Font = New Font("Segoe UI", 10F)
        txtUsername.Location = New Point(0, 89)
        txtUsername.Margin = New Padding(0, 0, 0, 10)
        txtUsername.Name = "txtUsername"
        txtUsername.Size = New Size(336, 34)
        txtUsername.TabIndex = 2
        ' 
        ' lblPassword
        ' 
        lblPassword.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        lblPassword.AutoSize = True
        tlpFormPengguna.SetColumnSpan(lblPassword, 2)
        lblPassword.Font = New Font("Segoe UI Semibold", 9.25F)
        lblPassword.ForeColor = Color.FromArgb(CByte(15), CByte(23), CByte(42))
        lblPassword.Location = New Point(0, 133)
        lblPassword.Margin = New Padding(0, 0, 0, 4)
        lblPassword.Name = "lblPassword"
        lblPassword.Size = New Size(254, 25)
        lblPassword.TabIndex = 3
        lblPassword.Text = "Password (akun baru / reset)"
        ' 
        ' txtPassword
        ' 
        txtPassword.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        txtPassword.BorderStyle = BorderStyle.FixedSingle
        tlpFormPengguna.SetColumnSpan(txtPassword, 2)
        txtPassword.Font = New Font("Segoe UI", 10F)
        txtPassword.Location = New Point(0, 162)
        txtPassword.Margin = New Padding(0, 0, 0, 10)
        txtPassword.Name = "txtPassword"
        txtPassword.Size = New Size(336, 34)
        txtPassword.TabIndex = 4
        txtPassword.UseSystemPasswordChar = True
        ' 
        ' lblNama
        ' 
        lblNama.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        lblNama.AutoSize = True
        tlpFormPengguna.SetColumnSpan(lblNama, 2)
        lblNama.Font = New Font("Segoe UI Semibold", 9.25F)
        lblNama.ForeColor = Color.FromArgb(CByte(15), CByte(23), CByte(42))
        lblNama.Location = New Point(0, 206)
        lblNama.Margin = New Padding(0, 0, 0, 4)
        lblNama.Name = "lblNama"
        lblNama.Size = New Size(137, 25)
        lblNama.TabIndex = 5
        lblNama.Text = "Nama lengkap"
        ' 
        ' txtNama
        ' 
        txtNama.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        txtNama.BorderStyle = BorderStyle.FixedSingle
        tlpFormPengguna.SetColumnSpan(txtNama, 2)
        txtNama.Font = New Font("Segoe UI", 10F)
        txtNama.Location = New Point(0, 235)
        txtNama.Margin = New Padding(0, 0, 0, 10)
        txtNama.Name = "txtNama"
        txtNama.Size = New Size(336, 34)
        txtNama.TabIndex = 6
        ' 
        ' lblEmail
        ' 
        lblEmail.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        lblEmail.AutoSize = True
        lblEmail.Font = New Font("Segoe UI Semibold", 9.25F)
        lblEmail.ForeColor = Color.FromArgb(CByte(15), CByte(23), CByte(42))
        lblEmail.Location = New Point(0, 279)
        lblEmail.Margin = New Padding(0, 0, 0, 4)
        lblEmail.Name = "lblEmail"
        lblEmail.Size = New Size(59, 25)
        lblEmail.TabIndex = 7
        lblEmail.Text = "Email"
        ' 
        ' lblNomorIdentitas
        ' 
        lblNomorIdentitas.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        lblNomorIdentitas.AutoSize = True
        lblNomorIdentitas.Font = New Font("Segoe UI Semibold", 9.25F)
        lblNomorIdentitas.ForeColor = Color.FromArgb(CByte(15), CByte(23), CByte(42))
        lblNomorIdentitas.Location = New Point(168, 279)
        lblNomorIdentitas.Margin = New Padding(0, 0, 0, 4)
        lblNomorIdentitas.Name = "lblNomorIdentitas"
        lblNomorIdentitas.Padding = New Padding(10, 0, 0, 0)
        lblNomorIdentitas.Size = New Size(111, 25)
        lblNomorIdentitas.TabIndex = 8
        lblNomorIdentitas.Text = "NIM / NIP"
        ' 
        ' txtEmail
        ' 
        txtEmail.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        txtEmail.BorderStyle = BorderStyle.FixedSingle
        txtEmail.Font = New Font("Segoe UI", 10F)
        txtEmail.Location = New Point(0, 308)
        txtEmail.Margin = New Padding(0, 0, 10, 10)
        txtEmail.Name = "txtEmail"
        txtEmail.Size = New Size(158, 34)
        txtEmail.TabIndex = 9
        ' 
        ' txtNomorIdentitas
        ' 
        txtNomorIdentitas.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        txtNomorIdentitas.BorderStyle = BorderStyle.FixedSingle
        txtNomorIdentitas.Font = New Font("Segoe UI", 10F)
        txtNomorIdentitas.Location = New Point(178, 308)
        txtNomorIdentitas.Margin = New Padding(10, 0, 0, 10)
        txtNomorIdentitas.Name = "txtNomorIdentitas"
        txtNomorIdentitas.Size = New Size(158, 34)
        txtNomorIdentitas.TabIndex = 10
        ' 
        ' lblRole
        ' 
        lblRole.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        lblRole.AutoSize = True
        lblRole.Font = New Font("Segoe UI Semibold", 9.25F)
        lblRole.ForeColor = Color.FromArgb(CByte(15), CByte(23), CByte(42))
        lblRole.Location = New Point(0, 352)
        lblRole.Margin = New Padding(0, 0, 0, 4)
        lblRole.Name = "lblRole"
        lblRole.Size = New Size(49, 25)
        lblRole.TabIndex = 11
        lblRole.Text = "Role"
        ' 
        ' cboRole
        ' 
        cboRole.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        cboRole.DropDownStyle = ComboBoxStyle.DropDownList
        cboRole.FlatStyle = FlatStyle.System
        cboRole.Font = New Font("Segoe UI", 10F)
        cboRole.FormattingEnabled = True
        cboRole.Items.AddRange(New Object() {"Admin", "Teknisi", "Mahasiswa"})
        cboRole.Location = New Point(0, 381)
        cboRole.Margin = New Padding(0, 0, 10, 10)
        cboRole.Name = "cboRole"
        cboRole.Size = New Size(158, 36)
        cboRole.TabIndex = 12
        ' 
        ' chkAktif
        ' 
        chkAktif.Anchor = AnchorStyles.Left
        chkAktif.AutoSize = True
        chkAktif.Checked = True
        chkAktif.CheckState = CheckState.Checked
        chkAktif.Font = New Font("Segoe UI", 9.5F)
        chkAktif.ForeColor = Color.FromArgb(CByte(15), CByte(23), CByte(42))
        chkAktif.Location = New Point(178, 383)
        chkAktif.Margin = New Padding(10, 0, 0, 10)
        chkAktif.Name = "chkAktif"
        chkAktif.Size = New Size(122, 29)
        chkAktif.TabIndex = 13
        chkAktif.Text = "Akun aktif"
        ' 
        ' tlpTombolPengguna
        ' 
        tlpTombolPengguna.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        tlpTombolPengguna.ColumnCount = 2
        tlpFormPengguna.SetColumnSpan(tlpTombolPengguna, 2)
        tlpTombolPengguna.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50F))
        tlpTombolPengguna.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50F))
        tlpTombolPengguna.Controls.Add(btnTambah, 0, 0)
        tlpTombolPengguna.Controls.Add(btnUbah, 1, 0)
        tlpTombolPengguna.Controls.Add(btnUbahPassword, 0, 1)
        tlpTombolPengguna.Controls.Add(btnNonaktifkan, 1, 1)
        tlpTombolPengguna.Controls.Add(btnBersihkan, 0, 2)
        tlpTombolPengguna.Location = New Point(0, 432)
        tlpTombolPengguna.Margin = New Padding(0, 8, 0, 0)
        tlpTombolPengguna.Name = "tlpTombolPengguna"
        tlpTombolPengguna.RowCount = 3
        tlpTombolPengguna.RowStyles.Add(New RowStyle(SizeType.Absolute, 44F))
        tlpTombolPengguna.RowStyles.Add(New RowStyle(SizeType.Absolute, 44F))
        tlpTombolPengguna.RowStyles.Add(New RowStyle(SizeType.Absolute, 44F))
        tlpTombolPengguna.AutoSize = True
        tlpTombolPengguna.Size = New Size(336, 132)
        tlpTombolPengguna.TabIndex = 14
        ' 
        ' btnTambah
        ' 
        btnTambah.Dock = DockStyle.Fill
        btnTambah.Location = New Point(0, 0)
        btnTambah.Margin = New Padding(0, 0, 5, 6)
        btnTambah.Name = "btnTambah"
        btnTambah.Size = New Size(163, 38)
        btnTambah.TabIndex = 0
        btnTambah.Tag = "utama"
        btnTambah.Text = "Tambah Akun"
        btnTambah.UseVisualStyleBackColor = True
        ' 
        ' btnUbah
        ' 
        btnUbah.Dock = DockStyle.Fill
        btnUbah.Location = New Point(173, 0)
        btnUbah.Margin = New Padding(5, 0, 0, 6)
        btnUbah.Name = "btnUbah"
        btnUbah.Size = New Size(163, 38)
        btnUbah.TabIndex = 1
        btnUbah.Tag = "lembut"
        btnUbah.Text = "Simpan Ubah"
        btnUbah.UseVisualStyleBackColor = True
        ' 
        ' btnUbahPassword
        ' 
        btnUbahPassword.Dock = DockStyle.Fill
        btnUbahPassword.Location = New Point(0, 44)
        btnUbahPassword.Margin = New Padding(0, 0, 5, 6)
        btnUbahPassword.Name = "btnUbahPassword"
        btnUbahPassword.Size = New Size(163, 38)
        btnUbahPassword.TabIndex = 2
        btnUbahPassword.Tag = "sekunder"
        btnUbahPassword.Text = "Reset Password"
        btnUbahPassword.UseVisualStyleBackColor = True
        ' 
        ' btnNonaktifkan
        ' 
        btnNonaktifkan.Dock = DockStyle.Fill
        btnNonaktifkan.Location = New Point(173, 44)
        btnNonaktifkan.Margin = New Padding(5, 0, 0, 6)
        btnNonaktifkan.Name = "btnNonaktifkan"
        btnNonaktifkan.Size = New Size(163, 38)
        btnNonaktifkan.TabIndex = 3
        btnNonaktifkan.Tag = "bahayalembut"
        btnNonaktifkan.Text = "Nonaktifkan"
        btnNonaktifkan.UseVisualStyleBackColor = True
        ' 
        ' btnBersihkan
        ' 
        tlpTombolPengguna.SetColumnSpan(btnBersihkan, 2)
        btnBersihkan.Dock = DockStyle.Fill
        btnBersihkan.Location = New Point(0, 88)
        btnBersihkan.Margin = New Padding(0)
        btnBersihkan.Name = "btnBersihkan"
        btnBersihkan.Size = New Size(336, 44)
        btnBersihkan.TabIndex = 4
        btnBersihkan.Tag = "sekunder"
        btnBersihkan.Text = "Bersihkan Form"
        btnBersihkan.UseVisualStyleBackColor = True
        ' 
        ' errPengguna
        ' 
        errPengguna.ContainerControl = Me
        ' 
        ' FrmPenggunaAdmin
        ' 
        AutoScaleDimensions = New SizeF(144F, 144F)
        AutoScaleMode = AutoScaleMode.Dpi
        BackColor = Color.FromArgb(CByte(241), CByte(245), CByte(249))
        ClientSize = New Size(1040, 620)
        Controls.Add(tlpPengguna)
        Font = New Font("Segoe UI", 9.75F)
        FormBorderStyle = FormBorderStyle.None
        Name = "FrmPenggunaAdmin"
        Text = "Kelola Pengguna"
        tlpPengguna.ResumeLayout(False)
        pnlKartuFilter.ResumeLayout(False)
        tlpKartuFilter.ResumeLayout(False)
        tlpKartuFilter.PerformLayout()
        pnlKartuTabel.ResumeLayout(False)
        CType(dgvPengguna, ISupportInitialize).EndInit()
        pnlJudulTabel.ResumeLayout(False)
        pnlKartuFormPengguna.ResumeLayout(False)
        pnlKartuFormPengguna.PerformLayout()
        tlpFormPengguna.ResumeLayout(False)
        tlpFormPengguna.PerformLayout()
        pnlJudulFormPengguna.ResumeLayout(False)
        pnlJudulFormPengguna.PerformLayout()
        tlpTombolPengguna.ResumeLayout(False)
        CType(errPengguna, ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub
End Class
