Option Strict On
Option Explicit On

Imports System.Drawing
Imports System.Windows.Forms

Public Class FrmDialogPenugasanAdmin
    Inherits Form

    Private ReadOnly idLaporan As Integer
    Private ReadOnly cboTeknisi As New ComboBox()
    Private ReadOnly dtpTanggalTarget As New DateTimePicker()
    Private ReadOnly txtCatatan As New TextBox()
    Private ReadOnly btnSimpan As New Button()
    Private ReadOnly btnBatal As New Button()
    Private ReadOnly lblTargetTeks As New Label()
    Private judulDialog As Label
    Private subJudulDialog As Label
    Private pnlPeringatan As PanelKartu
    Private lblPeringatan As Label
    Private ReadOnly budayaId As New Globalization.CultureInfo("id-ID")
    Private ReadOnly warnaTepiInput As Color = Color.FromArgb(203, 213, 225)

    ' teknisiLama diisi bila laporan sudah Ditugaskan tetapi teknisinya nonaktif (ganti teknisi)
    Public Sub New(laporanId As Integer, kode As String, fasilitas As String, lokasi As String, prioritas As String, deskripsi As String,
                   Optional teknisiLama As String = "")
        MyBase.New()
        idLaporan = laporanId
        InitializeDialog(kode, fasilitas, lokasi, prioritas, deskripsi)
        If teknisiLama <> "" Then
            Text = "Ganti Teknisi - FixCampus"
            judulDialog.Text = "Ganti Teknisi"
            subJudulDialog.Text = "Pilih teknisi pengganti untuk laporan ini."
            lblPeringatan.Text = "Teknisi sebelumnya (" & teknisiLama & ") sudah tidak aktif. Riwayat penggantian akan dicatat."
            pnlPeringatan.Visible = True
            btnSimpan.Text = "Simpan Pengganti"
        End If
        MuatDaftarTeknisi()
    End Sub

    Private Function Px(nilai As Integer) As Integer
        Return ModTema.Skala(Me, nilai)
    End Function

    ' ------------------------------------------------------------------
    ' Tampilan (semua ukuran mengikuti skala layar):
    '   Judul + subjudul
    '   [Kartu laporan: kode + badge prioritas, fasilitas · lokasi, deskripsi]
    '   (peringatan kuning bila mengganti teknisi)
    '   Pilih teknisi | Target selesai (+ tombol cepat 1/3/7 hari) | Catatan
    '   ------------------------------------------- [Batal] [Simpan]
    ' ------------------------------------------------------------------
    Private Sub InitializeDialog(kode As String, fasilitas As String, lokasi As String, prioritas As String, deskripsi As String)
        SuspendLayout()
        Text = "Tugaskan Teknisi - FixCampus"
        StartPosition = FormStartPosition.CenterParent
        FormBorderStyle = FormBorderStyle.FixedDialog
        MaximizeBox = False
        MinimizeBox = False
        ShowInTaskbar = False
        ShowIcon = False
        BackColor = Color.White
        Font = New Font("Segoe UI", 10.0F)
        AutoScaleMode = AutoScaleMode.None

        Dim lebar As Integer = Px(620)
        Dim root As New TableLayoutPanel()
        root.Dock = DockStyle.Top
        root.AutoSize = True
        root.AutoSizeMode = AutoSizeMode.GrowAndShrink
        root.BackColor = Color.White
        root.Padding = New Padding(Px(28), Px(24), Px(28), Px(22))
        root.ColumnCount = 1
        root.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        Dim isiLebar As Integer = lebar - root.Padding.Horizontal

        ' ---------- judul ----------
        judulDialog = New Label With {.AutoSize = True, .Text = "Tugaskan Teknisi", .Font = New Font("Segoe UI Semibold", 16.0F),
                                      .ForeColor = ModTema.WarnaTeks, .Margin = New Padding(0)}
        subJudulDialog = New Label With {.AutoSize = True, .Text = "Tentukan teknisi yang menangani laporan dan target penyelesaiannya.",
                                         .Font = New Font("Segoe UI", 9.75F), .ForeColor = ModTema.WarnaTeksRedup,
                                         .MaximumSize = New Size(isiLebar, 0), .Margin = New Padding(0, Px(2), 0, Px(18))}
        TambahBaris(root, judulDialog)
        TambahBaris(root, subJudulDialog)

        ' ---------- kartu ringkasan laporan ----------
        Dim kartu As New PanelKartu()
        kartu.BackColor = Color.FromArgb(248, 250, 252)
        kartu.WarnaTepi = ModTema.WarnaGaris
        kartu.WarnaAksen = ModTema.WarnaUtama
        kartu.Radius = 12
        kartu.AutoSize = True
        kartu.AutoSizeMode = AutoSizeMode.GrowAndShrink
        kartu.Dock = DockStyle.Fill
        kartu.Padding = New Padding(Px(20), Px(14), Px(18), Px(16))
        kartu.Margin = New Padding(0, 0, 0, Px(18))
        Dim lebarKartu As Integer = isiLebar - kartu.Padding.Horizontal

        Dim tlpKartu As New TableLayoutPanel With {.Dock = DockStyle.Top, .AutoSize = True, .AutoSizeMode = AutoSizeMode.GrowAndShrink,
                                                   .BackColor = kartu.BackColor, .ColumnCount = 2, .Margin = New Padding(0)}
        tlpKartu.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        tlpKartu.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))

        Dim lblKode As New Label With {.AutoSize = True, .Text = kode, .Font = New Font("Segoe UI Semibold", 12.5F),
                                       .ForeColor = ModTema.WarnaTeks, .BackColor = kartu.BackColor, .Anchor = AnchorStyles.Left,
                                       .Margin = New Padding(0)}
        Dim lblPrioritas As New Label With {.AutoSize = True, .Text = "Prioritas " & prioritas, .Font = New Font("Segoe UI Semibold", 9.0F),
                                            .Padding = New Padding(Px(12), Px(4), Px(12), Px(4)), .Anchor = AnchorStyles.Right,
                                            .BackColor = kartu.BackColor, .Margin = New Padding(Px(8), 0, 0, 0)}
        Dim latarBadge As Color = Color.FromArgb(241, 245, 249)
        Dim depanBadge As Color = ModTema.WarnaTeks
        ModTema.WarnaBadge(prioritas, latarBadge, depanBadge)
        lblPrioritas.ForeColor = depanBadge
        AddHandler lblPrioritas.Paint, Sub(sender As Object, e As PaintEventArgs) GambarPil(DirectCast(sender, Label), e, latarBadge, kartu.BackColor)
        tlpKartu.RowCount = 1
        tlpKartu.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpKartu.Controls.Add(lblKode, 0, 0)
        tlpKartu.Controls.Add(lblPrioritas, 1, 0)

        Dim lblTempat As New Label With {.AutoSize = True, .Text = fasilitas & "   ·   " & lokasi, .Font = New Font("Segoe UI", 9.75F),
                                         .ForeColor = Color.FromArgb(71, 85, 105), .BackColor = kartu.BackColor,
                                         .MaximumSize = New Size(lebarKartu, 0), .Margin = New Padding(0, Px(4), 0, Px(12))}
        TambahBarisKartu(tlpKartu, lblTempat)

        Dim lblJudulDeskripsi As New Label With {.AutoSize = True, .Text = "DESKRIPSI KERUSAKAN", .Font = New Font("Segoe UI Semibold", 8.25F),
                                                 .ForeColor = ModTema.WarnaTeksRedup, .BackColor = kartu.BackColor, .Margin = New Padding(0, 0, 0, Px(3))}
        TambahBarisKartu(tlpKartu, lblJudulDeskripsi)

        Dim teksDeskripsi As String = If(String.IsNullOrWhiteSpace(deskripsi), "(tidak ada deskripsi)", deskripsi.Trim())
        Dim lblDeskripsi As New Label With {.AutoSize = True, .Text = teksDeskripsi, .Font = New Font("Segoe UI", 10.0F),
                                            .ForeColor = ModTema.WarnaTeks, .BackColor = kartu.BackColor, .AutoEllipsis = True,
                                            .MaximumSize = New Size(lebarKartu, Px(96)), .Margin = New Padding(0)}
        TambahBarisKartu(tlpKartu, lblDeskripsi)
        kartu.Controls.Add(tlpKartu)
        TambahBaris(root, kartu)

        ' ---------- peringatan ganti teknisi (disembunyikan bila tidak perlu) ----------
        pnlPeringatan = New PanelKartu With {.BackColor = ModTema.WarnaPeringatanMuda, .WarnaTepi = Color.FromArgb(253, 230, 138),
                                             .Radius = 10, .Dock = DockStyle.Fill, .Height = Px(48), .Visible = False,
                                             .Padding = New Padding(Px(14), 0, Px(14), 0), .Margin = New Padding(0, 0, 0, Px(16))}
        lblPeringatan = New Label With {.Dock = DockStyle.Fill, .Font = New Font("Segoe UI", 9.5F), .ForeColor = Color.FromArgb(146, 64, 14),
                                        .BackColor = ModTema.WarnaPeringatanMuda, .TextAlign = ContentAlignment.MiddleLeft}
        pnlPeringatan.Controls.Add(lblPeringatan)
        TambahBaris(root, pnlPeringatan)

        ' ---------- pilih teknisi ----------
        TambahBaris(root, BuatLabel("Pilih teknisi", True))
        cboTeknisi.DropDownStyle = ComboBoxStyle.DropDownList
        cboTeknisi.FlatStyle = FlatStyle.System
        cboTeknisi.Font = New Font("Segoe UI", 10.5F)
        cboTeknisi.Dock = DockStyle.Fill
        cboTeknisi.Margin = New Padding(0, 0, 0, Px(16))
        TambahBaris(root, cboTeknisi)

        ' ---------- target selesai ----------
        TambahBaris(root, BuatLabel("Target selesai", True))
        Dim flpTarget As New FlowLayoutPanel With {.AutoSize = True, .AutoSizeMode = AutoSizeMode.GrowAndShrink, .WrapContents = False,
                                                   .BackColor = Color.White, .Margin = New Padding(0, 0, 0, Px(4))}
        dtpTanggalTarget.Format = DateTimePickerFormat.Custom
        dtpTanggalTarget.CustomFormat = "dd / MM / yyyy"
        dtpTanggalTarget.Font = New Font("Segoe UI", 10.5F)
        dtpTanggalTarget.Width = Px(160)
        dtpTanggalTarget.MinDate = Date.Today
        dtpTanggalTarget.Value = Date.Today.AddDays(3)
        dtpTanggalTarget.Margin = New Padding(0, 0, Px(12), 0)
        dtpTanggalTarget.Anchor = AnchorStyles.Left
        flpTarget.Controls.Add(dtpTanggalTarget)
        For Each hari As Integer In {1, 3, 7}
            Dim jumlahHari As Integer = hari
            Dim btnCepat As New Button With {.Text = "+" & hari.ToString() & " hari", .Size = New Size(Px(78), dtpTanggalTarget.Height),
                                             .Margin = New Padding(0, 0, Px(6), 0), .Tag = "sekunder"}
            AddHandler btnCepat.Click, Sub(sender As Object, e As EventArgs) dtpTanggalTarget.Value = Date.Today.AddDays(jumlahHari)
            flpTarget.Controls.Add(btnCepat)
        Next
        TambahBaris(root, flpTarget)

        ' Tanggal dalam bahasa Indonesia, mis. "Kamis, 03 Desember 2026 · 3 hari lagi"
        lblTargetTeks.AutoSize = True
        lblTargetTeks.Font = New Font("Segoe UI", 9.5F)
        lblTargetTeks.ForeColor = ModTema.WarnaUtamaGelap
        lblTargetTeks.Margin = New Padding(0, Px(2), 0, Px(16))
        AddHandler dtpTanggalTarget.ValueChanged, Sub(sender As Object, e As EventArgs) PerbaruiTeksTarget()
        PerbaruiTeksTarget()
        TambahBaris(root, lblTargetTeks)

        ' ---------- catatan ----------
        TambahBaris(root, BuatLabel("Catatan untuk teknisi", False))
        Dim kotakCatatan As New PanelKartu With {.Radius = 8, .WarnaTepi = warnaTepiInput, .Dock = DockStyle.Fill, .Height = Px(92),
                                                 .Padding = New Padding(Px(12), Px(8), Px(8), Px(8)), .Margin = New Padding(0, 0, 0, Px(20)),
                                                 .Cursor = Cursors.IBeam}
        txtCatatan.Multiline = True
        txtCatatan.BorderStyle = BorderStyle.None
        txtCatatan.ScrollBars = ScrollBars.Vertical
        txtCatatan.Font = New Font("Segoe UI", 10.0F)
        txtCatatan.PlaceholderText = "Contoh: bawa alat atau suku cadang yang diperlukan."
        txtCatatan.MaxLength = 500
        txtCatatan.Dock = DockStyle.Fill
        kotakCatatan.Controls.Add(txtCatatan)
        AddHandler kotakCatatan.Click, Sub(sender As Object, e As EventArgs) txtCatatan.Focus()
        AddHandler txtCatatan.Enter, Sub(sender As Object, e As EventArgs) kotakCatatan.WarnaTepi = ModTema.WarnaUtama
        AddHandler txtCatatan.Leave, Sub(sender As Object, e As EventArgs) kotakCatatan.WarnaTepi = warnaTepiInput
        TambahBaris(root, kotakCatatan)

        ' ---------- tombol ----------
        Dim garis As New Panel With {.Height = 1, .Dock = DockStyle.Fill, .BackColor = ModTema.WarnaGaris, .Margin = New Padding(0, 0, 0, Px(16))}
        TambahBaris(root, garis)
        Dim pnlTombol As New FlowLayoutPanel With {.AutoSize = True, .AutoSizeMode = AutoSizeMode.GrowAndShrink, .WrapContents = False,
                                                   .FlowDirection = FlowDirection.RightToLeft, .Anchor = AnchorStyles.Right,
                                                   .BackColor = Color.White, .Margin = New Padding(0)}
        btnSimpan.Text = "Simpan Penugasan"
        btnSimpan.Tag = "utama"
        btnSimpan.Size = New Size(Px(190), Px(42))
        btnSimpan.Margin = New Padding(0)
        AddHandler btnSimpan.Click, AddressOf btnSimpan_Click
        btnBatal.Text = "Batal"
        btnBatal.Tag = "sekunder"
        btnBatal.Size = New Size(Px(110), Px(42))
        btnBatal.Margin = New Padding(0, 0, Px(10), 0)
        btnBatal.DialogResult = DialogResult.Cancel
        pnlTombol.Controls.Add(btnSimpan)
        pnlTombol.Controls.Add(btnBatal)
        TambahBaris(root, pnlTombol)

        AcceptButton = btnSimpan
        CancelButton = btnBatal

        Controls.Add(root)
        ModTema.TerapkanTema(Me)
        ' Tinggi jendela mengikuti isi
        ClientSize = New Size(lebar, root.GetPreferredSize(New Size(lebar, 0)).Height)
        AddHandler root.SizeChanged, Sub(sender As Object, e As EventArgs) ClientSize = New Size(lebar, root.Height)
        ResumeLayout(True)
    End Sub

    Private Sub TambahBaris(tlp As TableLayoutPanel, k As Control)
        tlp.RowCount += 1
        tlp.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlp.Controls.Add(k, 0, tlp.RowCount - 1)
    End Sub

    Private Sub TambahBarisKartu(tlp As TableLayoutPanel, k As Control)
        tlp.RowCount += 1
        tlp.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlp.Controls.Add(k, 0, tlp.RowCount - 1)
        tlp.SetColumnSpan(k, 2)
    End Sub

    Private Function BuatLabel(teks As String, wajib As Boolean) As Label
        Dim lbl As New Label()
        lbl.AutoSize = True
        lbl.Text = teks & If(wajib, " *", "  (opsional)")
        lbl.Font = New Font("Segoe UI Semibold", 9.75F)
        lbl.ForeColor = Color.FromArgb(51, 65, 85)
        lbl.Margin = New Padding(0, 0, 0, Px(6))
        Return lbl
    End Function

    ' Badge pil bersudut bulat di belakang teks label
    Private Sub GambarPil(lbl As Label, e As PaintEventArgs, latar As Color, latarInduk As Color)
        e.Graphics.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias
        e.Graphics.Clear(latarInduk)
        Dim r As New RectangleF(0, 0, lbl.Width - 1, lbl.Height - 1)
        Using jalur As Drawing2D.GraphicsPath = ModTema.JalurBulat(r, r.Height / 2)
            Using kuas As New SolidBrush(latar)
                e.Graphics.FillPath(kuas, jalur)
            End Using
        End Using
        TextRenderer.DrawText(e.Graphics, lbl.Text, lbl.Font, lbl.ClientRectangle, lbl.ForeColor,
                              TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter)
    End Sub

    Private Sub PerbaruiTeksTarget()
        Dim target As Date = dtpTanggalTarget.Value.Date
        Dim selisih As Integer = CInt((target - Date.Today).TotalDays)
        Dim keterangan As String = If(selisih = 0, "hari ini", If(selisih = 1, "besok", selisih.ToString() & " hari lagi"))
        lblTargetTeks.Text = target.ToString("dddd, dd MMMM yyyy", budayaId) & "   ·   " & keterangan
    End Sub

    Private Sub MuatDaftarTeknisi()
        Dim daftarTeknisi As List(Of ClsUser) = ModPengguna.AmbilDaftarTeknisi()
        cboTeknisi.DataSource = daftarTeknisi
        cboTeknisi.DisplayMember = "NamaLengkap"
        cboTeknisi.ValueMember = "Id"

        If daftarTeknisi.Count = 0 Then
            cboTeknisi.Enabled = False
            btnSimpan.Enabled = False
            MessageBox.Show("Belum ada akun teknisi aktif. Tambahkan teknisi melalui menu Kelola Pengguna.",
                            "Teknisi Belum Tersedia", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub btnSimpan_Click(sender As Object, e As EventArgs)
        If Not ModSession.HarusRole("Admin") Then Exit Sub

        If cboTeknisi.SelectedValue Is Nothing Then
            MessageBox.Show("Pilih teknisi terlebih dahulu.", "Validasi Penugasan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            cboTeknisi.Focus()
            Exit Sub
        End If

        If dtpTanggalTarget.Value.Date < Date.Today Then
            MessageBox.Show("Tanggal target tidak boleh di masa lalu.", "Validasi Penugasan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            dtpTanggalTarget.Focus()
            Exit Sub
        End If

        Dim teknisiId As Integer = 0
        If Not Integer.TryParse(Convert.ToString(cboTeknisi.SelectedValue), teknisiId) OrElse teknisiId <= 0 Then
            MessageBox.Show("Data teknisi yang dipilih tidak valid.", "Validasi Penugasan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        btnSimpan.Enabled = False
        Try
            If ModLaporan.TugaskanTeknisi(idLaporan, teknisiId, dtpTanggalTarget.Value.Date, txtCatatan.Text) Then
                MessageBox.Show("Teknisi berhasil ditugaskan.", "FixCampus", MessageBoxButtons.OK, MessageBoxIcon.Information)
                DialogResult = DialogResult.OK
                Close()
            End If
        Finally
            If Not IsDisposed AndAlso DialogResult <> DialogResult.OK Then btnSimpan.Enabled = True
        End Try
    End Sub
End Class
