Option Strict On
Option Explicit On

Public Module ModSession
    Public Property UserId As Integer
    Public Property NamaLengkap As String = ""
    Public Property Role As String = ""
    Public Property Username As String = ""
    Public Property Email As String = ""

    Public Sub Mulai(user As ClsUser)
        UserId = user.Id
        NamaLengkap = user.NamaLengkap
        Role = user.Role
        Username = user.Username
        Email = user.Email
    End Sub

    Public Sub Logout()
        ' Sesi Supabase Auth ikut diakhiri
        If UserId > 0 Then ModKoneksi.Keluar()
        UserId = 0
        NamaLengkap = ""
        Role = ""
        Username = ""
        Email = ""
    End Sub

    Public Function HarusRole(ParamArray peran() As String) As Boolean
        For Each item As String In peran
            If Role.ToLower() = item.ToLower() Then
                Return True
            End If
        Next
        MessageBox.Show("Anda tidak memiliki hak akses untuk fitur ini.", "Akses Ditolak", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Return False
    End Function
End Module
