Option Strict On
Option Explicit On

Public Module ModValidasi
    Public Function WajibIsi(k As Control, err As ErrorProvider, pesan As String) As Boolean
        If k.Text.Trim() = "" Then
            err.SetError(k, pesan)
            Return False
        End If
        err.SetError(k, "")
        Return True
    End Function

    Public Function PanjangMinimal(k As Control, err As ErrorProvider, minimal As Integer, pesan As String) As Boolean
        If k.Text.Trim().Length < minimal Then
            err.SetError(k, pesan)
            Return False
        End If
        err.SetError(k, "")
        Return True
    End Function

    Public Function SemuaHuruf(teks As String) As Boolean
        If teks.Trim() = "" Then Return False

        For Each karakter As Char In teks
            If Not Char.IsLetter(karakter) AndAlso karakter <> " "c Then
                Return False
            End If
        Next
        Return True
    End Function

    Public Function SemuaDigit(teks As String, minimal As Integer, maksimum As Integer) As Boolean
        If teks.Length < minimal OrElse teks.Length > maksimum Then Return False

        For Each karakter As Char In teks
            If karakter < "0"c OrElse karakter > "9"c Then
                Return False
            End If
        Next
        Return True
    End Function

    Public Function AmbilId(dgv As DataGridView) As Integer
        If dgv.CurrentRow Is Nothing Then Return 0

        Dim baris As DataRowView = TryCast(dgv.CurrentRow.DataBoundItem, DataRowView)
        If baris IsNot Nothing AndAlso baris.Row.Table.Columns.Contains("id") Then
            Dim hasilBaris As Integer = 0
            If Integer.TryParse(Convert.ToString(baris("id")), hasilBaris) Then
                Return hasilBaris
            End If
        End If

        For Each col As DataGridViewColumn In dgv.Columns
            If col.DataPropertyName = "id" OrElse col.Name = "id" Then
                Dim hasil As Integer = 0
                If Integer.TryParse(Convert.ToString(dgv.CurrentRow.Cells(col.Index).Value), hasil) Then
                    Return hasil
                End If
            End If
        Next

        Return 0
    End Function

    Public Function EscapeFilter(teks As String) As String
        Return teks.Replace("'", "''").Replace("[", "[[]").Replace("%", "[%]").Replace("*", "[*]")
    End Function
End Module
