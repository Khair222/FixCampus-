Option Strict On
Option Explicit On

Imports System.Drawing
Imports System.Windows.Forms

' Panel untuk konten panjang yang perlu di-scroll dengan pengecatan lebih stabil.
Public Class PanelScrollHalus
    Inherits Panel

    Public Sub New()
        SetStyle(ControlStyles.AllPaintingInWmPaint Or
                 ControlStyles.OptimizedDoubleBuffer Or
                 ControlStyles.ResizeRedraw, True)
        DoubleBuffered = True
        BackColor = Color.White
        AutoScroll = True
    End Sub
End Class
