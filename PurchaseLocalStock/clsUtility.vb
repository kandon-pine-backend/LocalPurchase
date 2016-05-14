Public Class clsUtility
    Public Shared Function AddDigit(ByVal num As Integer, ByVal digits As Integer) As String
        Dim i As Integer
        Dim Result As String = ""

        For i = 1 To digits - num.ToString().Length
            Result &= "0"
        Next
        Result &= num.ToString()
        Return Result

    End Function
    Public Shared Function BlankToDBNull(ByVal val As String) As Object
        If val.Trim = "" Then
            Return DBNull.Value
        Else
            Return val.Trim
        End If
    End Function
    Public Shared Function NotIntToDBNull(ByVal val As String) As Object
        Dim i As Integer = Integer.MinValue
        If val.Trim = "" Then
            Return DBNull.Value
        Else
            Integer.TryParse(val, i)
            If i <> Integer.MinValue Then
                Return i
            Else
                Return DBNull.Value
            End If
        End If
    End Function
#Region "NULL TO ..."
    ' Modify Date 2014 07 01 : Copy มาจาก  Schedule
    Public Shared Function NullToString(ByVal value) As String
        If IsDBNull(value) Then
            Return ""
        ElseIf value Is Nothing Or value = Nothing Then
            Return ""
        ElseIf (TypeOf value Is String Or TypeOf value Is Char) AndAlso value = Chr(0) Then
            Return ""
        Else
            Return value.ToString()
        End If
    End Function

    Public Shared Function NullToInteger(ByVal value) As Integer
        If IsDBNull(value) Then
            Return 0
        Else
            Return value
        End If
    End Function

    Public Shared Function NullToDouble(ByVal value) As Double
        If IsDBNull(value) Then
            Return 0
        Else
            Return value
        End If
    End Function

    Public Shared Function NullToSingle(ByVal value) As Single
        If IsDBNull(value) Then
            Return 0
        Else
            Return value
        End If
    End Function

    Public Shared Function NullToDateTime(ByVal value) As DateTime
        If IsDBNull(value) Then
            Return Nothing
        Else
            Return value
        End If
    End Function

    Public Shared Function NullToBoolean(ByVal value) As Boolean
        If IsDBNull(value) Then
            Return False
        Else
            Return value
        End If
    End Function

    Public Shared Function NullToTriState(ByVal value) As TriState
        If IsDBNull(value) Then
            Return TriState.UseDefault
        ElseIf value Then
            Return TriState.True
        Else
            Return TriState.False
        End If
    End Function

#End Region
End Class
