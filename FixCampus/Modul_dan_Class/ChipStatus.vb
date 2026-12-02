Option Strict On
Option Explicit On

Imports System.ComponentModel
Imports System.Drawing.Drawing2D

' =====================================================================
' ChipStatus
' Tombol filter berbentuk pil: teks status + badge jumlah, mis. [Menunggu (1)].
' Digambar sendiri supaya ringkas, bersudut bulat, dan tidak terpotong.
' =====================================================================
Public Class ChipStatus
    Inherits Control

    Private _aktif As Boolean = False
    Private _jumlah As Integer = 0
    Private sedangHover As Boolean = False
    Private ReadOnly fontTeks As New Font("Segoe UI Semibold", 10.0F)
    Private ReadOnly fontJumlah As New Font("Segoe UI Semibold", 8.5F)

    Public Sub New()
        SetStyle(ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or
                 ControlStyles.ResizeRedraw Or ControlStyles.UserPaint Or ControlStyles.Selectable, True)
        Cursor = Cursors.Hand
        TabStop = True
        BackColor = Color.White
    End Sub

    <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property Aktif As Boolean
        Get
            Return _aktif
        End Get
        Set(value As Boolean)
            _aktif = value
            Invalidate()
        End Set
    End Property

    <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property Jumlah As Integer
        Get
            Return _jumlah
        End Get
        Set(value As Integer)
            _jumlah = Math.Max(0, value)
            UkurUlang()
            Invalidate()
        End Set
    End Property

    Protected Overrides Sub OnTextChanged(e As EventArgs)
        MyBase.OnTextChanged(e)
        UkurUlang()
        Invalidate()
    End Sub

    Private Function Px(nilai As Integer) As Integer
        Return ModTema.Skala(Me, nilai)
    End Function

    ' Lebar mengikuti teks: [jarak][teks][jarak kecil][badge][jarak]
    Private Sub UkurUlang()
        Dim lebarTeks As Integer = TextRenderer.MeasureText(Text, fontTeks, Size.Empty, TextFormatFlags.NoPadding).Width
        Dim lebarAngka As Integer = LebarBadge()
        Width = Px(14) + lebarTeks + Px(8) + lebarAngka + Px(10)
        Height = Px(36)
    End Sub

    Private Function LebarBadge() As Integer
        Dim lebarAngka As Integer = TextRenderer.MeasureText(_jumlah.ToString(), fontJumlah, Size.Empty, TextFormatFlags.NoPadding).Width
        Return Math.Max(Px(22), lebarAngka + Px(12))
    End Function

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g As Graphics = e.Graphics
        g.Clear(If(Parent IsNot Nothing, Parent.BackColor, Color.White))
        g.SmoothingMode = SmoothingMode.AntiAlias

        Dim latar As Color
        Dim warnaTeks As Color
        Dim latarBadge As Color
        Dim warnaBadge As Color
        If _aktif Then
            latar = If(sedangHover, ModTema.WarnaUtamaGelap, ModTema.WarnaUtama)
            warnaTeks = Color.White
            latarBadge = Color.FromArgb(70, 255, 255, 255)
            warnaBadge = Color.White
        Else
            latar = If(sedangHover, Color.FromArgb(226, 232, 240), Color.FromArgb(241, 245, 249))
            warnaTeks = Color.FromArgb(51, 65, 85)
            latarBadge = Color.White
            warnaBadge = If(_jumlah > 0, ModTema.WarnaUtama, ModTema.WarnaTeksRedup)
        End If

        ' Pil
        Dim kotak As New RectangleF(0.5F, 0.5F, Width - 1.5F, Height - 1.5F)
        Using jalur As GraphicsPath = ModTema.JalurBulat(kotak, kotak.Height / 2)
            Using kuas As New SolidBrush(latar)
                g.FillPath(kuas, jalur)
            End Using
            If Focused AndAlso ShowFocusCues Then
                Using pena As New Pen(ModTema.WarnaUtamaGelap, Px(2))
                    g.DrawPath(pena, jalur)
                End Using
            End If
        End Using

        ' Teks status
        Dim lebarBadgeIni As Integer = LebarBadge()
        Dim areaTeks As New Rectangle(Px(14), 0, Width - Px(14) - Px(8) - lebarBadgeIni - Px(10), Height)
        TextRenderer.DrawText(g, Text, fontTeks, areaTeks, warnaTeks,
                              TextFormatFlags.VerticalCenter Or TextFormatFlags.Left Or TextFormatFlags.NoPadding Or TextFormatFlags.EndEllipsis)

        ' Badge jumlah
        Dim tinggiBadge As Integer = Px(22)
        Dim kotakBadge As New RectangleF(Width - Px(10) - lebarBadgeIni, (Height - tinggiBadge) / 2.0F, lebarBadgeIni, tinggiBadge)
        Using jalurBadge As GraphicsPath = ModTema.JalurBulat(kotakBadge, tinggiBadge / 2.0F)
            Using kuas As New SolidBrush(latarBadge)
                g.FillPath(kuas, jalurBadge)
            End Using
        End Using
        TextRenderer.DrawText(g, _jumlah.ToString(), fontJumlah, Rectangle.Round(kotakBadge), warnaBadge,
                              TextFormatFlags.VerticalCenter Or TextFormatFlags.HorizontalCenter Or TextFormatFlags.NoPadding)
    End Sub

    Protected Overrides Sub OnMouseEnter(e As EventArgs)
        MyBase.OnMouseEnter(e)
        sedangHover = True
        Invalidate()
    End Sub

    Protected Overrides Sub OnMouseLeave(e As EventArgs)
        MyBase.OnMouseLeave(e)
        sedangHover = False
        Invalidate()
    End Sub

    Protected Overrides Sub OnGotFocus(e As EventArgs)
        MyBase.OnGotFocus(e)
        Invalidate()
    End Sub

    Protected Overrides Sub OnLostFocus(e As EventArgs)
        MyBase.OnLostFocus(e)
        Invalidate()
    End Sub

    ' Spasi / Enter juga memilih chip (bisa dipakai tanpa mouse)
    Protected Overrides Sub OnKeyDown(e As KeyEventArgs)
        MyBase.OnKeyDown(e)
        If e.KeyCode = Keys.Space OrElse e.KeyCode = Keys.Enter Then
            e.Handled = True
            OnClick(EventArgs.Empty)
        End If
    End Sub

    Protected Overrides Sub OnDpiChangedAfterParent(e As EventArgs)
        MyBase.OnDpiChangedAfterParent(e)
        UkurUlang()
    End Sub

    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing Then
            fontTeks.Dispose()
            fontJumlah.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub
End Class
