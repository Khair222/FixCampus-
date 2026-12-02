Option Strict On
Option Explicit On

Imports System.ComponentModel
Imports System.Drawing.Drawing2D

' =====================================================================
' PanelKartu
' Panel putih bersudut bulat dengan garis tepi tipis (gaya "card").
' Bisa dipakai langsung dari Toolbox Designer setelah project di-build.
' =====================================================================
Public Class PanelKartu
    Inherits Panel

    Private _radius As Integer = 12
    Private _warnaTepi As Color = Color.FromArgb(226, 232, 240)

    Public Sub New()
        SetStyle(ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or
                 ControlStyles.ResizeRedraw Or ControlStyles.UserPaint, True)
        BackColor = Color.White
        Padding = New Padding(16)
    End Sub

    <Category("Tampilan"), DefaultValue(12), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)>
    Public Property Radius As Integer
        Get
            Return _radius
        End Get
        Set(value As Integer)
            _radius = Math.Max(0, value)
            Invalidate()
        End Set
    End Property

    <Category("Tampilan"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)>
    Public Property WarnaTepi As Color
        Get
            Return _warnaTepi
        End Get
        Set(value As Color)
            _warnaTepi = value
            Invalidate()
        End Set
    End Property

    Private _warnaAksen As Color = Color.Empty

    ' Garis warna tipis di sisi kiri kartu (kosong = tidak ada)
    <Category("Tampilan"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)>
    Public Property WarnaAksen As Color
        Get
            Return _warnaAksen
        End Get
        Set(value As Color)
            _warnaAksen = value
            Invalidate()
        End Set
    End Property

    Private Function ShouldSerializeWarnaAksen() As Boolean
        Return Not _warnaAksen.IsEmpty
    End Function

    Private Sub ResetWarnaAksen()
        WarnaAksen = Color.Empty
    End Sub

    Private Function ShouldSerializeWarnaTepi() As Boolean
        Return _warnaTepi <> Color.FromArgb(226, 232, 240)
    End Function

    Private Sub ResetWarnaTepi()
        WarnaTepi = Color.FromArgb(226, 232, 240)
    End Sub

    Protected Overrides Sub OnPaintBackground(e As PaintEventArgs)
        Dim latarInduk As Color = WarnaInduk()
        e.Graphics.Clear(latarInduk)
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias

        Dim r As Single = CSng(_radius * DeviceDpi / 96.0)
        Dim kotak As New RectangleF(0.5F, 0.5F, Width - 1.5F, Height - 1.5F)
        Using jalur As GraphicsPath = ModTema.JalurBulat(kotak, r)
            Using kuas As New SolidBrush(BackColor)
                e.Graphics.FillPath(kuas, jalur)
            End Using
            If Not _warnaAksen.IsEmpty AndAlso _warnaAksen.A > 0 Then
                Dim simpan As Drawing2D.GraphicsState = e.Graphics.Save()
                e.Graphics.SetClip(jalur)
                Using kuasAksen As New SolidBrush(_warnaAksen)
                    e.Graphics.FillRectangle(kuasAksen, 0, 0, CSng(4 * DeviceDpi / 96.0), Height)
                End Using
                e.Graphics.Restore(simpan)
            End If
            If _warnaTepi.A > 0 Then
                Using pena As New Pen(_warnaTepi)
                    e.Graphics.DrawPath(pena, jalur)
                End Using
            End If
        End Using
    End Sub

    Private Function WarnaInduk() As Color
        Dim p As Control = Parent
        While p IsNot Nothing AndAlso p.BackColor.A < 255
            p = p.Parent
        End While
        If p Is Nothing Then Return ModTema.WarnaLatar
        Return p.BackColor
    End Function

    Protected Overrides Sub OnParentBackColorChanged(e As EventArgs)
        MyBase.OnParentBackColorChanged(e)
        Invalidate()
    End Sub
End Class
