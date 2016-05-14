Imports System.Data.SqlClient
Public Class clsCompany
    Private conn As SqlConnection
    Public Property Connection() As SqlConnection
        Get
            Return conn
        End Get
        Set(ByVal value As SqlConnection)
            conn = value
        End Set
    End Property

    Private trn As SqlTransaction
    Public Property Transaction() As SqlTransaction
        Get
            Return trn
        End Get
        Set(ByVal value As SqlTransaction)
            trn = value
        End Set
    End Property

    Public Sub New(ByVal Connection As SqlConnection)
        conn = Connection
    End Sub

    Public Sub New(ByVal Connection As SqlConnection, ByVal Transaction As SqlTransaction)
        conn = Connection
        trn = Transaction
    End Sub



#Region " SELECT "
    Public Function GetCompany(ByVal CompanyType As String) As DataTable
        Try
            Dim ds As New DataSet
            Dim cSQL As String = ""
            cSQL = " SELECT * FROM Company "
            If CompanyType <> "" Then
                cSQL &= " WHERE CompanyType IN ('" & CompanyType & "')"
            End If

            Dim adapter As New SqlDataAdapter(cSQL, conn)
            adapter.Fill(ds)
            Return ds.Tables(0)
        Catch ex As Exception
            Throw ex
        End Try
    End Function
    Public Function GetCompanyIDByCompanyCode(ByVal CompanyCode As String, ByVal CompanyType As String) As Integer
        Try
            Dim result As Integer = 0
            If CompanyCode <> "" And CompanyType <> "" Then
                Dim cSQL As String = ""
                cSQL = " SELECT	Top 1 CompanyID FROM Company "
                cSQL &= " WHERE  "
                cSQL &= "       CompanyCode  = '" & CompanyCode & "'"
                cSQL &= "   AND CompanyType  = '" & CompanyType & "'"
                Dim cmd As SqlCommand
                cmd = New SqlCommand(cSQL, conn)
                If conn.State = ConnectionState.Closed Then conn.Open()
                Dim obj As New Object
                obj = cmd.ExecuteScalar
                If obj IsNot DBNull.Value And obj <> Nothing Then
                    result = obj.ToString
                End If
            End If
            Return result
        Catch ex As Exception
            Throw ex
        Finally
            conn.Close()
        End Try
    End Function
    Public Function GetDBNameByCompanyID(ByVal CompanyID As Integer) As String
        Try
            Dim result As String = ""
            If CompanyID > 0 Then
                Dim cSQL As String = ""
                cSQL = " SELECT	Top 1 DBName FROM Company "
                cSQL &= " WHERE  "
                cSQL &= "       CompanyID  = " & CompanyID
                Dim cmd As SqlCommand
                cmd = New SqlCommand(cSQL, conn)
                If conn.State = ConnectionState.Closed Then conn.Open()
                Dim obj As New Object
                obj = cmd.ExecuteScalar
                If obj IsNot DBNull.Value And obj <> Nothing Then
                    result = obj.ToString
                End If
            End If
            Return result
        Catch ex As Exception
            Throw ex
        Finally
            conn.Close()
        End Try
    End Function
    Public Function GetCompanyNameByCompanyID(ByVal CompanyID As Integer) As String
        Try
            Dim result As String = ""
            If CompanyID > 0 Then
                Dim cSQL As String = ""
                cSQL = " SELECT	Top 1 CompanyName FROM Company "
                cSQL &= " WHERE  "
                cSQL &= "       CompanyID  = " & CompanyID
                Dim cmd As SqlCommand
                cmd = New SqlCommand(cSQL, conn)
                If conn.State = ConnectionState.Closed Then conn.Open()
                Dim obj As New Object
                obj = cmd.ExecuteScalar
                If obj IsNot DBNull.Value And obj <> Nothing Then
                    result = obj.ToString
                End If
            End If
            Return result
        Catch ex As Exception
            Throw ex
        Finally
            conn.Close()
        End Try
    End Function
    Public Function GetDBNameByCompanyCode(ByVal CompanyCode As String, ByVal CompanyType As String) As String
        Try
            Dim result As String = ""
            If CompanyCode <> "" And CompanyType <> "" Then
                Dim cSQL As String = ""
                cSQL = " SELECT	Top 1 DBName FROM Company "
                cSQL &= " WHERE  "
                cSQL &= "       CompanyCode  = '" & CompanyCode & "'"
                cSQL &= "   AND CompanyType  = '" & CompanyType & "'"
                Dim cmd As SqlCommand
                cmd = New SqlCommand(cSQL, conn)
                If conn.State = ConnectionState.Closed Then conn.Open()
                Dim obj As New Object
                obj = cmd.ExecuteScalar
                If obj IsNot DBNull.Value And obj <> Nothing Then
                    result = obj.ToString
                End If
            End If
            Return result
        Catch ex As Exception
            Throw ex
        Finally
            conn.Close()
        End Try
    End Function
    Public Function GetCompanyName(ByVal CompanyCode As String, ByVal CompanyType As String) As String
        Try
            Dim result As String = ""
            If CompanyCode <> "" And CompanyType <> "" Then
                Dim cSQL As String = ""
                cSQL = " SELECT	Top 1 CompanyName FROM Company "
                cSQL &= " WHERE  "
                cSQL &= "       CompanyCode  = '" & CompanyCode & "'"
                cSQL &= "   AND CompanyType  = '" & CompanyType & "'"
                Dim cmd As SqlCommand
                cmd = New SqlCommand(cSQL, conn)
                If conn.State = ConnectionState.Closed Then conn.Open()
                Dim obj As New Object
                obj = cmd.ExecuteScalar
                If obj IsNot DBNull.Value And obj <> Nothing Then
                    result = obj.ToString
                End If
            End If
            Return result
        Catch ex As Exception
            Throw ex
        Finally
            conn.Close()
        End Try
    End Function
    Public Function GetCompanyList(ByVal CompanyType As String) As Dictionary(Of Integer, String)

        Dim cSQL As String = ""
        Dim Output As New Dictionary(Of Integer, String)

        cSQL = " SELECT CompanyID AS [Key] , CompanyName AS [Text] FROM Company "
        If CompanyType <> "" Then
            cSQL &= " WHERE CompanyType IN ('" & CompanyType & "')"
        End If

        If conn.State = ConnectionState.Closed Then conn.Open()
        Try
            Dim cmd As New SqlCommand(cSQL, conn)
            Dim reader As SqlDataReader = cmd.ExecuteReader
            If reader.HasRows Then
                While reader.Read
                    Output.Add(reader("Key").ToString, reader("Text").ToString)
                End While
            End If
        Catch ex As Exception
            Throw ex
        Finally
            conn.Close()
        End Try
        Return Output
    End Function
#End Region
End Class
