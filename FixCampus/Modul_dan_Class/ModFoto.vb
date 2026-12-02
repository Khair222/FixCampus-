Option Strict On
Option Explicit On

Imports System.Drawing.Drawing2D
Imports System.Drawing.Imaging
Imports System.IO

' =====================================================================
' ModFoto
' Mengolah foto (foto kerusakan dari pelapor & foto bukti dari teknisi): dikecilkan (maks. 1280 px) dan disimpan
' sebagai JPEG supaya ukuran data di database tetap kecil.
' =====================================================================
Public Module ModFoto
    Public Const UkuranMaksimumByte As Integer = 3 * 1024 * 1024
    ' Batas file asli sebelum dikecilkan (foto HP bisa 5-12 MB)
    Public Const UkuranFileAsliMaksimum As Long = 25L * 1024 * 1024
    Public Const FilterFileFoto As String = "File gambar (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp"

    ' Membaca file foto, memutar sesuai orientasi kamera, mengecilkan, lalu mengubah ke JPEG
    Public Function SiapkanFoto(lokasiFile As String, Optional sisiMaksimum As Integer = 1280) As Byte()
        Dim info As New FileInfo(lokasiFile)
        If info.Length > UkuranFileAsliMaksimum Then
            Throw New InvalidOperationException("Ukuran file lebih dari " & (UkuranFileAsliMaksimum \ (1024 * 1024)).ToString() & " MB.")
        End If
        Return SiapkanFotoDariBytes(File.ReadAllBytes(lokasiFile), sisiMaksimum)
    End Function

    ' Foto dari papan klip (Ctrl+V) atau sumber lain berupa Image
    Public Function SiapkanFotoDariGambar(gambar As Image, Optional sisiMaksimum As Integer = 1280) As Byte()
        If gambar Is Nothing Then Return Nothing
        Using ms As New MemoryStream()
            gambar.Save(ms, ImageFormat.Png)
            Return SiapkanFotoDariBytes(ms.ToArray(), sisiMaksimum)
        End Using
    End Function

    ' Versi umum: data gambar apa pun (JPG/PNG/BMP dari file atau kamera) -> JPEG kecil
    Public Function SiapkanFotoDariBytes(dataFile() As Byte, Optional sisiMaksimum As Integer = 1280) As Byte()
        If dataFile Is Nothing OrElse dataFile.Length = 0 Then Return Nothing
        Using ms As New MemoryStream(dataFile)
            Using asli As Image = Image.FromStream(ms)
                PutarSesuaiExif(asli)

                Dim skala As Double = Math.Min(1.0, sisiMaksimum / CDbl(Math.Max(asli.Width, asli.Height)))
                Dim lebar As Integer = Math.Max(1, CInt(asli.Width * skala))
                Dim tinggi As Integer = Math.Max(1, CInt(asli.Height * skala))

                Using hasil As New Bitmap(lebar, tinggi)
                    Using g As Graphics = Graphics.FromImage(hasil)
                        g.Clear(Color.White)
                        g.InterpolationMode = InterpolationMode.HighQualityBicubic
                        g.SmoothingMode = SmoothingMode.HighQuality
                        g.PixelOffsetMode = PixelOffsetMode.HighQuality
                        g.DrawImage(asli, 0, 0, lebar, tinggi)
                    End Using
                    Return KeJpeg(hasil, 82L)
                End Using
            End Using
        End Using
    End Function

    Private Function KeJpeg(gambar As Image, kualitas As Long) As Byte()
        Dim encoderJpeg As ImageCodecInfo = Nothing
        For Each codec As ImageCodecInfo In ImageCodecInfo.GetImageEncoders()
            If codec.FormatID = ImageFormat.Jpeg.Guid Then
                encoderJpeg = codec
                Exit For
            End If
        Next

        Using keluaran As New MemoryStream()
            If encoderJpeg Is Nothing Then
                gambar.Save(keluaran, ImageFormat.Jpeg)
            Else
                Using parameter As New EncoderParameters(1)
                    parameter.Param(0) = New EncoderParameter(Encoder.Quality, kualitas)
                    gambar.Save(keluaran, encoderJpeg, parameter)
                End Using
            End If
            Return keluaran.ToArray()
        End Using
    End Function

    ' Foto dari HP sering tersimpan miring; tag EXIF 0x0112 memberi tahu arah putarnya
    Private Sub PutarSesuaiExif(gambar As Image)
        Const TagOrientasi As Integer = &H112
        If Array.IndexOf(gambar.PropertyIdList, TagOrientasi) < 0 Then Exit Sub
        Dim item As PropertyItem = gambar.GetPropertyItem(TagOrientasi)
        If item Is Nothing OrElse item.Value Is Nothing OrElse item.Value.Length = 0 Then Exit Sub

        Select Case item.Value(0)
            Case 3
                gambar.RotateFlip(RotateFlipType.Rotate180FlipNone)
            Case 6
                gambar.RotateFlip(RotateFlipType.Rotate90FlipNone)
            Case 8
                gambar.RotateFlip(RotateFlipType.Rotate270FlipNone)
        End Select
    End Sub

    ' True bila ekstensi file termasuk gambar yang didukung (dipakai saat seret & lepas)
    Public Function FileGambarDidukung(lokasiFile As String) As Boolean
        Dim ext As String = Path.GetExtension(If(lokasiFile, "")).ToLowerInvariant()
        Return ext = ".jpg" OrElse ext = ".jpeg" OrElse ext = ".png" OrElse ext = ".bmp"
    End Function

    ' Mengubah data byte dari database menjadi gambar untuk PictureBox
    Public Function BytesKeGambar(data() As Byte) As Image
        If data Is Nothing OrElse data.Length = 0 Then Return Nothing
        Try
            Using ms As New MemoryStream(data)
                Using sementara As Image = Image.FromStream(ms)
                    Return New Bitmap(sementara)
                End Using
            End Using
        Catch ex As Exception
            Return Nothing
        End Try
    End Function

    ' Membuka foto dalam jendela besar
    Public Sub TampilkanFotoBesar(pemilik As IWin32Window, gambar As Image, judul As String)
        If gambar Is Nothing Then Exit Sub
        Using frm As New Form()
            frm.Text = judul
            frm.StartPosition = FormStartPosition.CenterParent
            frm.Size = New Size(960, 720)
            frm.MinimizeBox = False
            frm.ShowIcon = False
            frm.BackColor = Color.FromArgb(15, 23, 42)
            Dim pic As New PictureBox()
            pic.Dock = DockStyle.Fill
            pic.SizeMode = PictureBoxSizeMode.Zoom
            pic.Image = gambar
            frm.Controls.Add(pic)
            frm.ShowDialog(pemilik)
            pic.Image = Nothing
        End Using
    End Sub
End Module
