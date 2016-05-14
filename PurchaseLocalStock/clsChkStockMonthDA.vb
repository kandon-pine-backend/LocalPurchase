Imports System.Data.SqlClient
Public Class clsChkStockMonthDA
    Private _conn As SqlConnection
    Public Property Connection() As SqlConnection
        Get
            Return _conn
        End Get
        Set(ByVal value As SqlConnection)
            _conn = value
        End Set
    End Property

    Private _tran As SqlTransaction
    Public Property Transaction() As SqlTransaction
        Get
            Return _tran
        End Get
        Set(ByVal value As SqlTransaction)
            _tran = value
        End Set
    End Property

    Public Sub New(ByVal Connection As SqlConnection)
        _conn = Connection
    End Sub

    Public Sub New(ByVal Connection As SqlConnection, ByVal Transaction As SqlTransaction)
        _conn = Connection
        _tran = Transaction
    End Sub
    Const SqlSelect As String = "SELECT * FROM  StoreChkStockMonth "
    Const SqlSelectMaxID As String = "SELECT Max(ID) AS ID FROM  StoreChkStockMonth"
    Const sqlInsert As String = "INSERT INTO  StoreChkStockMonth ( " & _
                               " ID, ChkMonth, ChkYear, Complete " & _
                               " )" & _
                               " VALUES " & _
                               " ( " & _
                               " @ID, @ChkMonth, @ChkYear, @Complete " & _
                               " )"
    Const sqlUpdate As String = "UPDATE StoreChkStockMonth SET ChkMonth = @ChkMonth, ChkYear = @ChkYear, Complete = @Complete , CompleteDate = @CompleteDate , CompleteBy = @CompleteBy  " & _
                               " WHERE ID = @ID "
    Const sqlDelete As String = "DELETE FROM StoreChkStockMonth WHERE ID = @ID "
    Public Function GetClass(ByVal searchCriteria As String) As List(Of clsChkStockMonthClass)
        Dim clsUtility As New clsUtility
        Dim cSQL As String = SqlSelect & " " & searchCriteria
        Dim DataRead As System.Data.SqlClient.SqlDataReader
        Dim listObj As New List(Of clsChkStockMonthClass)
        Dim obj As New Object
        Dim cmd As SqlCommand
        cmd = New SqlCommand(cSQL, _conn)
        If _conn.State = ConnectionState.Closed Then _conn.Open()
        DataRead = cmd.ExecuteReader()
        Try
            If DataRead.HasRows Then
                While DataRead.Read
                    listObj.Add( _
                           New clsChkStockMonthClass( _
                               clsUtility.NullToInteger(DataRead.Item("ID")), _
                               clsUtility.NullToInteger(DataRead.Item("ChkMonth")), _
                               clsUtility.NullToInteger(DataRead.Item("ChkYear")), _
                               clsUtility.NullToBoolean(DataRead.Item("Complete")), _
                               clsUtility.NullToDateTime(DataRead.Item("CompleteDate")), _
                               clsUtility.NullToString(DataRead.Item("CompleteBy"))) _
                            )
                End While
            End If
        Catch ex As Exception
            Throw ex
        Finally
            DataRead.Close()
            If _conn.State = ConnectionState.Open Then
                _conn.Close()
            End If
        End Try

        Return listObj
    End Function
    Public Function GetNextID() As Integer
        Dim cSQL As String = SqlSelectMaxID
        Dim DataRead As System.Data.SqlClient.SqlDataReader
        Dim NextID As Integer = 1
        Dim cmd As SqlCommand
        cmd = New SqlCommand(cSQL, _conn)
        If _conn.State = ConnectionState.Closed Then _conn.Open()
        DataRead = cmd.ExecuteReader()
        If DataRead.HasRows Then
            While DataRead.Read
                If DataRead.Item("ID") IsNot DBNull.Value Then
                    NextID = DataRead.Item("ID") + 1
                End If
            End While
        End If
        DataRead.Close() : DataRead = Nothing
        If _conn.State = ConnectionState.Open Then : _conn.Close() : End If
        Return NextID
    End Function
    Public Function Insert(ByVal ID As Integer, _
                       ByVal ChkMonth As Integer, _
                       ByVal ChkYear As Integer, _
                       ByVal Complete As Boolean _
                           ) As Integer
        Dim cSQL As String = sqlInsert
        Dim cmd As SqlCommand
        If _tran Is Nothing Then
            cmd = New SqlCommand(cSQL, _conn)
        Else
            cmd = New SqlCommand(cSQL, _conn, _tran)
        End If
        '<ListOf_Param_to_CmdParam>
        cmd.Parameters.AddWithValue("@ID", ID)
        cmd.Parameters.AddWithValue("@ChkMonth", ChkMonth)
        cmd.Parameters.AddWithValue("@ChkYear", ChkYear)
        cmd.Parameters.AddWithValue("@Complete", Complete)
        '<End ListOf_Param_to_CmdParam>
        Dim retValue As Integer = cmd.ExecuteNonQuery()
        Return retValue
    End Function

    Public Function Update(ByVal ID As Integer, _
                           ByVal ChkMonth As Integer, _
                           ByVal ChkYear As Integer, _
                           ByVal Complete As Boolean, _
                           ByVal CompleteDate As DateTime, _
                           ByVal CompleteBy As String)
        Dim cSQL As String = sqlUpdate
        Dim cmd As SqlCommand
        If _tran Is Nothing Then
            cmd = New SqlCommand(cSQL, _conn)
        Else
            cmd = New SqlCommand(cSQL, _conn, _tran)
        End If
        '<ListOf_Param_to_CmdParam>
        cmd.Parameters.AddWithValue("@ID", ID)
        cmd.Parameters.AddWithValue("@ChkMonth", ChkMonth)
        cmd.Parameters.AddWithValue("@ChkYear", ChkYear)
        cmd.Parameters.AddWithValue("@Complete", Complete)
        If CompleteDate <> Nothing Then
            cmd.Parameters.AddWithValue("@CompleteDate", CompleteDate)
        Else
            cmd.Parameters.AddWithValue("@CompleteDate", DBNull.Value)
        End If

        cmd.Parameters.AddWithValue("@CompleteBy", CompleteBy)
        '<End ListOf_Param_to_CmdParam>
        Dim retValue As Integer = cmd.ExecuteNonQuery()
        Return retValue
    End Function

    Public Function Delete(ByVal ID As String) As Integer
        Dim cSQL As String = sqlDelete
        Dim cmd As SqlCommand
        If _tran Is Nothing Then
            cmd = New SqlCommand(cSQL, _conn)
        Else
            cmd = New SqlCommand(cSQL, _conn, _tran)
        End If
        '<ListOf_KeyParam_to_CmdParam>
        cmd.Parameters.Add("ID", SqlDbType.Int).Value = ID ' PK
        '<ListOf_KeyParam_to_CmdParam>
        Dim retValue As Integer = cmd.ExecuteNonQuery()
        Return retValue
    End Function
End Class
