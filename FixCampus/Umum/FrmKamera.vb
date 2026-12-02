Option Strict On
Option Explicit On

Imports System.Threading
Imports System.Threading.Tasks

' =====================================================================
' FrmKamera
' Jendela untuk memotret langsung dari webcam laptop / kamera USB.
' Memakai paket NuGet OpenCvSharp4.Windows (sudah tercantum di .vbproj).
'
' Cara pakai:
'     Using frm As New FrmKamera()
'         If frm.ShowDialog(Me) = DialogResult.OK Then data = frm.HasilFoto
'     End Using
'
' HasilFoto sudah berupa JPEG yang dikecilkan (maks. 1280 px).
' Catatan: nama OpenCvSharp ditulis lengkap (OpenCvSharp.Mat, dst.) karena
' OpenCvSharp juga punya tipe Size/Point yang bentrok dengan System.Drawing.
' Form ini dibuat lewat kode (tanpa file Designer).
' =====================================================================
Public Class FrmKamera
    Inherits Form

    ' ---------------------------- KONTROL ----------------------------
    Private ReadOnly lblJudul As New Label()
    Private ReadOnly lblSub As New Label()
    Private ReadOnly cboKamera As New ComboBox()
    Private ReadOnly pnlLayar As New PanelKartu()
    Private ReadOnly picLayar As New PictureBox()
    Private ReadOnly lblStatus As New Label()
    Private ReadOnly btnAmbil As New Button()
    Private ReadOnly btnUlangi As New Button()
    Private ReadOnly btnGunakan As New Button()
    Private ReadOnly btnBatal As New Button()

    ' ---------------------------- KAMERA ----------------------------
    Private kamera As OpenCvSharp.VideoCapture = Nothing
    Private cts As CancellationTokenSource = Nothing
    Private tugasBaca As Task = Nothing
    Private ReadOnly kunciFrame As New Object()
    Private frameTerakhir As Byte() = Nothing       ' frame terbaru (BMP) dari kamera
    Private fotoTerambil As Byte() = Nothing        ' frame yang dibekukan saat tombol Ambil diklik
    Private sedangMenggambar As Integer = 0         ' 1 = UI masih menggambar frame sebelumnya
    Private sedangMenutup As Boolean = False
    Private nomorSesi As Integer = 0                ' naik setiap kamera diganti, supaya hasil buka lama diabaikan

    ''' <summary>Foto hasil jepretan (JPEG, sudah dikecilkan). Nothing bila dibatalkan.</summary>
    Public ReadOnly Property HasilFoto As Byte() = Nothing

    Public Sub New()
        Me.New("Ambil Foto Kerusakan")
    End Sub

    ' judul: mis. "Foto Bukti Perbaikan" untuk teknisi
    Public Sub New(judul As String)
        SiapkanTampilan()
        lblJudul.Text = judul
        Text = judul & " - FixCampus"
    End Sub

    Private Sub SiapkanTampilan()
        SuspendLayout()
        Font = New Font("Segoe UI", 9.75F)
        ' Ukuran diatur manual lewat ModTema.Skala, jadi tidak perlu penskalaan otomatis
        AutoScaleMode = AutoScaleMode.None
        StartPosition = FormStartPosition.CenterParent
        FormBorderStyle = FormBorderStyle.Sizable
        MinimizeBox = False
        ShowIcon = False
        ShowInTaskbar = False
        KeyPreview = True
        BackColor = ModTema.WarnaLatar
        ClientSize = New Size(ModTema.Skala(Me, 820), ModTema.Skala(Me, 640))
        MinimumSize = New Size(ModTema.Skala(Me, 620), ModTema.Skala(Me, 520))
        Padding = New Padding(ModTema.Skala(Me, 20))

        Dim tlp As New TableLayoutPanel()
        tlp.Dock = DockStyle.Fill
        tlp.ColumnCount = 2
        tlp.RowCount = 3
        tlp.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        tlp.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        tlp.RowStyles.Add(New RowStyle(SizeType.Absolute, ModTema.Skala(Me, 64)))
        tlp.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        tlp.RowStyles.Add(New RowStyle(SizeType.AutoSize))

        ' Judul
        Dim pnlJudul As New Panel()
        pnlJudul.Dock = DockStyle.Fill
        pnlJudul.Margin = New Padding(0)
        lblJudul.Text = "Ambil Foto Kerusakan"
        lblJudul.Font = New Font("Segoe UI Semibold", 14.0F)
        lblJudul.ForeColor = ModTema.WarnaTeks
        lblJudul.AutoSize = True
        lblJudul.Location = New Point(0, 0)
        lblSub.Text = "Arahkan kamera ke objek yang ingin difoto, lalu tekan Ambil Foto (atau tombol Spasi)."
        lblSub.Font = New Font("Segoe UI", 9.0F)
        lblSub.ForeColor = ModTema.WarnaTeksRedup
        lblSub.AutoSize = True
        lblSub.Location = New Point(1, ModTema.Skala(Me, 30))
        pnlJudul.Controls.Add(lblJudul)
        pnlJudul.Controls.Add(lblSub)

        cboKamera.DropDownStyle = ComboBoxStyle.DropDownList
        cboKamera.Width = ModTema.Skala(Me, 150)
        cboKamera.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        cboKamera.Margin = New Padding(ModTema.Skala(Me, 12), ModTema.Skala(Me, 6), 0, 0)
        cboKamera.Items.AddRange(New Object() {"Kamera 1", "Kamera 2", "Kamera 3"})
        cboKamera.SelectedIndex = 0

        ' Layar pratinjau
        pnlLayar.Dock = DockStyle.Fill
        pnlLayar.BackColor = Color.FromArgb(15, 23, 42)
        pnlLayar.WarnaTepi = Color.FromArgb(15, 23, 42)
        pnlLayar.Radius = 14
        pnlLayar.Padding = New Padding(ModTema.Skala(Me, 6))
        pnlLayar.Margin = New Padding(0)
        picLayar.Dock = DockStyle.Fill
        picLayar.SizeMode = PictureBoxSizeMode.Zoom
        picLayar.BackColor = Color.FromArgb(15, 23, 42)
        lblStatus.Dock = DockStyle.Fill
        lblStatus.TextAlign = ContentAlignment.MiddleCenter
        lblStatus.ForeColor = Color.FromArgb(203, 213, 225)
        lblStatus.BackColor = Color.FromArgb(15, 23, 42)
        lblStatus.Font = New Font("Segoe UI", 10.5F)
        pnlLayar.Controls.Add(picLayar)
        pnlLayar.Controls.Add(lblStatus)
        lblStatus.BringToFront()

        ' Tombol
        Dim flp As New FlowLayoutPanel()
        flp.Dock = DockStyle.Fill
        flp.AutoSize = True
        flp.FlowDirection = FlowDirection.RightToLeft
        flp.WrapContents = False
        flp.Margin = New Padding(0, ModTema.Skala(Me, 14), 0, 0)
        AturTombol(btnGunakan, "Gunakan Foto", "sukses", 150)
        AturTombol(btnAmbil, "Ambil Foto", "utama", 150)
        AturTombol(btnUlangi, "Ulangi", "sekunder", 110)
        AturTombol(btnBatal, "Batal", "sekunder", 110)
        flp.Controls.Add(btnGunakan)
        flp.Controls.Add(btnAmbil)
        flp.Controls.Add(btnUlangi)
        flp.Controls.Add(btnBatal)

        tlp.Controls.Add(pnlJudul, 0, 0)
        tlp.Controls.Add(cboKamera, 1, 0)
        tlp.Controls.Add(pnlLayar, 0, 1)
        tlp.SetColumnSpan(pnlLayar, 2)
        tlp.Controls.Add(flp, 0, 2)
        tlp.SetColumnSpan(flp, 2)
        Controls.Add(tlp)

        CancelButton = btnBatal
        AddHandler btnAmbil.Click, AddressOf btnAmbil_Click
        AddHandler btnUlangi.Click, AddressOf btnUlangi_Click
        AddHandler btnGunakan.Click, AddressOf btnGunakan_Click
        AddHandler btnBatal.Click, Sub(s As Object, e As EventArgs) Close()
        AddHandler cboKamera.SelectionChangeCommitted, Sub(s As Object, e As EventArgs) NyalakanKamera(cboKamera.SelectedIndex)
        AturMode(False)
        btnAmbil.Enabled = False
        TampilkanStatus("Menyalakan kamera...")
        ResumeLayout(True)
    End Sub

    Private Sub AturTombol(btn As Button, teks As String, jenis As String, lebar As Integer)
        btn.Text = teks
        btn.Size = New Size(ModTema.Skala(Me, lebar), ModTema.Skala(Me, 40))
        btn.Margin = New Padding(ModTema.Skala(Me, 10), 0, 0, 0)
        ModTema.GayaTombol(btn, jenis)
    End Sub

    ' ---------------------------- SIKLUS HIDUP ----------------------------
    Protected Overrides Sub OnShown(e As EventArgs)
        MyBase.OnShown(e)
        NyalakanKamera(0)
    End Sub

    Protected Overrides Sub OnFormClosing(e As FormClosingEventArgs)
        sedangMenutup = True
        MatikanKamera()
        MyBase.OnFormClosing(e)
    End Sub

    Protected Overrides Sub OnFormClosed(e As FormClosedEventArgs)
        Dim lama As Image = picLayar.Image
        picLayar.Image = Nothing
        If lama IsNot Nothing Then lama.Dispose()
        MyBase.OnFormClosed(e)
    End Sub

    Protected Overrides Sub OnKeyDown(e As KeyEventArgs)
        If e.KeyCode = Keys.Space AndAlso btnAmbil.Visible AndAlso btnAmbil.Enabled Then
            e.Handled = True
            e.SuppressKeyPress = True
            btnAmbil.PerformClick()
            Return
        End If
        MyBase.OnKeyDown(e)
    End Sub

    ' ---------------------------- KAMERA ----------------------------
    Private Sub NyalakanKamera(indeks As Integer)
        MatikanKamera()
        fotoTerambil = Nothing
        AturMode(False)
        btnAmbil.Enabled = False
        TampilkanStatus("Menyalakan kamera...")

        nomorSesi += 1
        Dim sesi As Integer = nomorSesi
        Task.Run(Function() BukaKamera(indeks)).ContinueWith(
            Sub(t As Task(Of OpenCvSharp.VideoCapture))
                If sesi <> nomorSesi OrElse sedangMenutup OrElse IsDisposed Then
                    ' Jendela sudah ditutup / kamera sudah diganti: lepas kamera yang terlambat terbuka
                    If t.Status = TaskStatus.RanToCompletion AndAlso t.Result IsNot Nothing Then t.Result.Dispose()
                    Exit Sub
                End If

                If t.IsFaulted Then
                    Dim pesan As String = If(t.Exception IsNot Nothing, t.Exception.GetBaseException().Message, "")
                    TampilkanStatus("Komponen kamera (OpenCvSharp) tidak dapat dimuat." & vbCrLf &
                                    "Pastikan paket NuGet sudah ter-restore, lalu Rebuild Solution." & vbCrLf & vbCrLf &
                                    "Sementara itu, gunakan tombol Unggah File." & vbCrLf & vbCrLf & pesan)
                    Exit Sub
                End If

                kamera = t.Result
                If kamera Is Nothing Then
                    TampilkanStatus("Kamera tidak ditemukan atau sedang dipakai aplikasi lain." & vbCrLf & vbCrLf &
                                    "• Tutup aplikasi lain yang memakai kamera (Zoom, Meet, Camera)." & vbCrLf &
                                    "• Cek Settings > Privacy & security > Camera: izinkan aplikasi desktop." & vbCrLf &
                                    "• Coba pilih kamera lain di kanan atas, atau gunakan Unggah File.")
                    Exit Sub
                End If

                cts = New CancellationTokenSource()
                Dim token As CancellationToken = cts.Token
                Dim kameraAktif As OpenCvSharp.VideoCapture = kamera
                tugasBaca = Task.Run(Sub() BacaFrame(kameraAktif, token))
                btnAmbil.Enabled = True
            End Sub, TaskScheduler.FromCurrentSynchronizationContext())
    End Sub

    ' Dijalankan di thread latar karena membuka kamera bisa memakan 1-3 detik
    Private Shared Function BukaKamera(indeks As Integer) As OpenCvSharp.VideoCapture
        ' DirectShow biasanya paling cepat & stabil di Windows; Media Foundation sebagai cadangan
        For Each api As OpenCvSharp.VideoCaptureAPIs In {OpenCvSharp.VideoCaptureAPIs.DSHOW, OpenCvSharp.VideoCaptureAPIs.MSMF}
            Dim cap As New OpenCvSharp.VideoCapture(indeks, api)
            If cap.IsOpened() Then
                cap.Set(OpenCvSharp.VideoCaptureProperties.FrameWidth, 1280)
                cap.Set(OpenCvSharp.VideoCaptureProperties.FrameHeight, 720)
                Return cap
            End If
            cap.Dispose()
        Next
        Return Nothing
    End Function

    ' Loop pembaca frame (thread latar)
    Private Sub BacaFrame(cap As OpenCvSharp.VideoCapture, token As CancellationToken)
        Dim gagalBeruntun As Integer = 0
        Using mat As New OpenCvSharp.Mat()
            While Not token.IsCancellationRequested
                Dim berhasil As Boolean = False
                Try
                    berhasil = cap.Read(mat) AndAlso Not mat.Empty()
                Catch ex As Exception
                    berhasil = False
                End Try

                If Not berhasil Then
                    gagalBeruntun += 1
                    If gagalBeruntun = 60 Then
                        LaporkanKeUi(Sub() TampilkanStatus("Kamera tidak mengirim gambar. Coba pilih kamera lain atau gunakan Unggah File."))
                    End If
                    Thread.Sleep(30)
                    Continue While
                End If
                gagalBeruntun = 0

                ' BMP lebih cepat dibuat daripada JPEG; dikompres nanti saat foto dipakai
                Dim data As Byte() = mat.ToBytes(".bmp")
                SyncLock kunciFrame
                    frameTerakhir = data
                End SyncLock

                ' Lewati frame bila UI belum selesai menggambar frame sebelumnya
                If Interlocked.CompareExchange(sedangMenggambar, 1, 0) = 0 Then
                    Dim gambar As Image = ModFoto.BytesKeGambar(data)
                    If gambar Is Nothing Then
                        Interlocked.Exchange(sedangMenggambar, 0)
                    ElseIf Not LaporkanKeUi(Sub() TampilkanFrame(gambar)) Then
                        gambar.Dispose()
                        Interlocked.Exchange(sedangMenggambar, 0)
                        Exit While
                    End If
                End If
                Thread.Sleep(10)
            End While
        End Using
    End Sub

    ' Menjalankan aksi di thread UI. False bila jendela sudah tertutup.
    Private Function LaporkanKeUi(aksi As Action) As Boolean
        If sedangMenutup OrElse IsDisposed OrElse Not IsHandleCreated Then Return False
        Try
            BeginInvoke(aksi)
            Return True
        Catch ex As InvalidOperationException
            ' termasuk ObjectDisposedException: jendela sudah ditutup
            Return False
        End Try
    End Function

    Private Sub TampilkanFrame(gambar As Image)
        Try
            If sedangMenutup OrElse IsDisposed OrElse fotoTerambil IsNot Nothing Then
                gambar.Dispose()
                Exit Sub
            End If
            lblStatus.Visible = False
            Dim lama As Image = picLayar.Image
            picLayar.Image = gambar
            If lama IsNot Nothing Then lama.Dispose()
        Finally
            Interlocked.Exchange(sedangMenggambar, 0)
        End Try
    End Sub

    Private Sub MatikanKamera()
        If cts IsNot Nothing Then
            cts.Cancel()
            Try
                If tugasBaca IsNot Nothing Then tugasBaca.Wait(1500)
            Catch ex As AggregateException
                ' diabaikan: loop berhenti karena dibatalkan
            End Try
            cts.Dispose()
            cts = Nothing
        End If
        tugasBaca = Nothing
        If kamera IsNot Nothing Then
            Try
                kamera.Release()
                kamera.Dispose()
            Catch ex As Exception
                ' kamera sudah terlepas
            End Try
            kamera = Nothing
        End If
        SyncLock kunciFrame
            frameTerakhir = Nothing
        End SyncLock
    End Sub

    ' ---------------------------- TAMPILAN ----------------------------
    Private Sub TampilkanStatus(pesan As String)
        lblStatus.Text = pesan
        lblStatus.Visible = True
        lblStatus.BringToFront()
    End Sub

    ' False = mode pratinjau langsung, True = foto sudah diambil (menunggu konfirmasi)
    Private Sub AturMode(sudahDiambil As Boolean)
        btnAmbil.Visible = Not sudahDiambil
        btnUlangi.Visible = sudahDiambil
        btnGunakan.Visible = sudahDiambil
        cboKamera.Enabled = Not sudahDiambil
        If sudahDiambil Then
            lblSub.Text = "Periksa hasilnya. Klik Gunakan Foto bila sudah jelas, atau Ulangi."
            AcceptButton = btnGunakan
        Else
            lblSub.Text = "Arahkan kamera ke objek yang ingin difoto, lalu tekan Ambil Foto (atau tombol Spasi)."
            AcceptButton = Nothing
        End If
    End Sub

    Private Sub btnAmbil_Click(sender As Object, e As EventArgs)
        Dim data As Byte()
        SyncLock kunciFrame
            data = frameTerakhir
        End SyncLock
        If data Is Nothing Then
            MessageBox.Show("Gambar dari kamera belum tersedia. Tunggu sebentar lalu coba lagi.", "Kamera", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        fotoTerambil = data
        Dim beku As Image = ModFoto.BytesKeGambar(data)
        Dim lama As Image = picLayar.Image
        picLayar.Image = beku
        If lama IsNot Nothing Then lama.Dispose()
        lblStatus.Visible = False
        AturMode(True)
        btnGunakan.Focus()
    End Sub

    Private Sub btnUlangi_Click(sender As Object, e As EventArgs)
        fotoTerambil = Nothing
        AturMode(False)
        btnAmbil.Focus()
    End Sub

    Private Sub btnGunakan_Click(sender As Object, e As EventArgs)
        If fotoTerambil Is Nothing Then Exit Sub
        Try
            Cursor = Cursors.WaitCursor
            _HasilFoto = ModFoto.SiapkanFotoDariBytes(fotoTerambil)
        Catch ex As Exception
            MessageBox.Show("Foto gagal diproses: " & ex.Message, "Kamera", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        Finally
            Cursor = Cursors.Default
        End Try
        DialogResult = DialogResult.OK
        Close()
    End Sub
End Class
