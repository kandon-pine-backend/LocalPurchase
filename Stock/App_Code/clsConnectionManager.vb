Imports Microsoft.VisualBasic
Imports System.Data
Imports System.Data.SqlClient
Imports System.Configuration

Public Class clsConnectionManager
    Protected conStr_Maintenance As String = ConfigurationManager.ConnectionStrings("MaintenanceConnStr").ConnectionString
    Protected conStr_PimDB As String = ConfigurationManager.ConnectionStrings("pim_dbConnectionString").ConnectionString
    Protected conStr_Ent_db As String = ConfigurationManager.ConnectionStrings("Ent_dbConnectionString").ConnectionString

    Public Function GetConnection(Optional ByVal ChooseConStr As Integer = 0) As SqlConnection
        Dim _conStr As String = ""
        If ChooseConStr = 0 Then
            _conStr = conStr_Maintenance
        ElseIf ChooseConStr = 1 Then
            _conStr = conStr_PimDB
        ElseIf ChooseConStr = 2 Then
            _conStr = conStr_Ent_db
        End If
        Return New SqlConnection(_conStr)
    End Function

    Public Function FastExecute(ByVal SQLStr As String, Optional ByVal ChooseConStr As Integer = 0) As Integer
        Dim comm As SqlCommand
        Dim SuccessRows As Integer
        Dim _conStr As String = ""
        If ChooseConStr = 0 Then
            _conStr = conStr_Maintenance
        ElseIf ChooseConStr = 1 Then
            _conStr = conStr_PimDB
        ElseIf ChooseConStr = 2 Then
            _conStr = conStr_Ent_db
        End If
        Dim _Conn As New SqlConnection(_conStr)
        Try
            'If Not GetLabConnection() Is Nothing Then GetLabConnection.Close()

            comm = New SqlCommand(SQLStr, _Conn)
            comm.Connection.Open()
            SuccessRows = comm.ExecuteNonQuery()
            comm.Connection.Close()


            Return SuccessRows


        Catch Ex As Exception
            Throw New System.Exception(Ex.Message)
        Finally
            'If Not _Conn Is Nothing Then _Conn.Close()
        End Try
    End Function

    Public Function GetDataTableFromSQL(ByVal SQLStr As String, Optional ByVal ChooseConStr As Integer = 0) As DataTable
        'Dim DA As SqlDataAdapter
        Dim DT As DataTable
        Dim i As Integer
        Dim _conStr As String = ""
        If ChooseConStr = 0 Then
            _conStr = conStr_Maintenance
        ElseIf ChooseConStr = 1 Then
            _conStr = conStr_PimDB
        ElseIf ChooseConStr = 2 Then
            _conStr = conStr_Ent_db
        End If

        Dim _Conn As New SqlConnection(_conStr)
        Try
            If Not _Conn Is Nothing Then _Conn.Close()
            Dim command As SqlCommand = New SqlCommand(SQLStr, _Conn)
            _Conn.Open()
            Dim dr As SqlDataReader = command.ExecuteReader()
            DT = New DataTable
            DT.Load(dr)
            'DA = New SqlDataAdapter(SQLStr, _Conn)
            'DT = New DataTable
            'DA.Fill(DT)
            _Conn.Close()
        Catch OleEx As SqlException
            Dim Err As String = "SQL Statement: " & SQLStr & vbNewLine
            For i = 0 To OleEx.Errors.Count - 1
                Err += "Index #" + i.ToString() + vbNewLine _
               + "   Message: " + OleEx.Errors(i).Message + vbNewLine _
               + "   Source: " + OleEx.Errors(i).Source + vbNewLine
            Next
            Throw New System.Exception(Err)
        Catch Ex As Exception
            Throw New System.Exception(Ex.Message)
        Finally
            If Not _Conn Is Nothing Then _Conn.Close()
        End Try
        Return DT
    End Function


    Public Function MyExecuteScalar(ByVal SQLStr As String, Optional ByVal ChooseConStr As Integer = 0) As String
        Dim comm As SqlCommand
        Dim myReturnData As String
        Dim ReturnObj As Object
        Dim _conStr As String = ""
        If ChooseConStr = 0 Then
            _conStr = conStr_Maintenance
        ElseIf ChooseConStr = 1 Then
            _conStr = conStr_PimDB
        ElseIf ChooseConStr = 2 Then
            _conStr = conStr_Ent_db
        End If

        Dim _Conn As New SqlConnection(_conStr)
        Try

            comm = New SqlCommand(SQLStr, _Conn)

            comm.Connection.Open()
            ReturnObj = comm.ExecuteScalar()
            comm.Connection.Close()

            If ReturnObj Is Nothing Or ReturnObj Is DBNull.Value Then
                myReturnData = ""
            Else
                myReturnData = ReturnObj.ToString()
            End If
            Return myReturnData

        Catch Ex As Exception
            Throw New System.Exception(Ex.Message)
        Finally
            If Not _Conn Is Nothing Then _Conn.Close()

        End Try

    End Function


    Public Function MyExecuteReader(ByVal SQLStr As String, ByVal NumberOfField As Integer, Optional ByVal ChooseConStr As Integer = 0) As String()

        Dim _conStr As String = ""
        If ChooseConStr = 0 Then
            _conStr = conStr_Maintenance
        ElseIf ChooseConStr = 1 Then
            _conStr = conStr_PimDB
        ElseIf ChooseConStr = 2 Then
            _conStr = conStr_Ent_db
        End If
        Dim _Conn As New SqlConnection(_conStr)


        Dim command As SqlCommand = New SqlCommand(SQLStr, _Conn)
        _Conn.Open()

        Dim dr As SqlDataReader = command.ExecuteReader()
        Dim Val(NumberOfField - 1) As String
        If dr.HasRows Then
            While dr.Read
                For i As Integer = 0 To NumberOfField - 1
                    Val(i) = Convert.ToString(dr(i))  'reader.GetString(i)
                Next
                Exit While
            End While
        Else
            For i As Integer = 0 To NumberOfField - 1
                Val(i) = ""
            Next
        End If
        dr.Close()
        _Conn.Close()


        Return Val
    End Function



End Class

