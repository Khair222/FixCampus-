Option Strict On
Option Explicit On

Public Class ClsFasilitas
    Public Property Id As Integer
    Public Property KodeFasilitas As String = ""
    Public Property NamaFasilitas As String = ""
    Public Property Lokasi As String = ""
    Public Property Keterangan As String = ""
    Public Property Aktif As Boolean

    Public Overrides Function ToString() As String
        Return NamaFasilitas
    End Function
End Class
