Option Strict On
Option Explicit On

Public Class ClsRiwayatStatus
    Public Property Id As Integer
    Public Property LaporanId As Integer
    Public Property StatusLama As String = ""
    Public Property StatusBaru As String = ""
    Public Property Keterangan As String = ""
    Public Property NamaPengubah As String = ""
    Public Property WaktuPerubahan As Date
End Class
