Imports System.Data.SqlClient
Public Class clsChkStockRangeDA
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
    Const SqlSelect As String = "SELECT * FROM  StoreChkStockRange "
    Const SqlSelectMaxID As String = "SELECT Max(ItemNo) AS ItemNo FROM  StoreChkStockRange " & _
                                     " WHERE ID = @ID "
    Const sqlInsert As String = "INSERT INTO  StoreChkStockRange ( " & _
                               " ID, ItemNo, ChkDate , Detail, Complete  " & _
                               " )" & _
                               " VALUES " & _
                               " ( " & _
                               " @ID, @ItemNo, @ChkDate , @Detail, @Complete " & _
                               " )"
    Const sqlUpdate As String = "UPDATE StoreChkStockRange SET ChkDate = @ChkDate , Detail =@Detail , Complete = @Complete , CompleteDate = @CompleteDate , CompleteBy = @CompleteBy  " & _
                               " WHERE ID = @ID AND ItemNo = @ItemNo "
    Const sqlUpdateIsSaveLot As String = "UPDATE StoreChkStockRange SET IsSaveLot = @IsSaveLot " & _
                               " WHERE ID = @ID AND ItemNo = @ItemNo "
    Const sqlUpdateIsChkComplete As String = "UPDATE StoreChkStockRange SET IsChkComplete = @IsChkComplete " & _
                               " WHERE ID = @ID AND ItemNo = @ItemNo "
    Const sqlDelete As String = "DELETE FROM StoreChkStockRange WHERE ID = @ID AND ItemNo = @ItemNo "
    Public Function GetClass(ByVal searchCriteria As String) As List(Of clsChkStockRangeClass)
        Dim clsUtility As New clsUtility
        Dim cSQL As String = SqlSelect & " " & searchCriteria
        Dim DataRead As System.Data.SqlClient.SqlDataReader
        Dim listObj As New List(Of clsChkStockRangeClass)
        Dim obj As New Object
        Dim cmd As SqlCommand
        cmd = New SqlCommand(cSQL, _conn)
        If _conn.State = ConnectionState.Closed Then _conn.Open()
        DataRead = cmd.ExecuteReader()
        Try
            If DataRead.HasRows Then
                While DataRead.Read
                    listObj.Add( _
                           New clsChkStockRangeClass( _
                                clsUtility.NullToInteger(DataRead.Item("ID")), _
                                clsUtility.NullToInteger(DataRead.Item("ItemNo")), _
                                clsUtility.NullToDateTime(DataRead.Item("ChkDate")), _
                                clsUtility.NullToString(DataRead.Item("Detail")), _
                                clsUtility.NullToBoolean(DataRead.Item("Complete")), _
                                clsUtility.NullToDateTime(DataRead.Item("CompleteDate")), _
                                clsUtility.NullToString(DataRead.Item("CompleteBy")), _
                                clsUtility.NullToBoolean(DataRead.Item("IsSaveLot")), _
                                clsUtility.NullToBoolean(DataRead.Item("IsChkComplete"))) _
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
    Public Function GetNextItemNo(ByVal ID As Integer) As Integer
        Dim cSQL As String = SqlSelectMaxID
        Dim DataRead As System.Data.SqlClient.SqlDataReader
        Dim NextID As Integer = 1
        Dim cmd As SqlCommand
        cmd = New SqlCommand(cSQL, _conn)
        If _conn.State = ConnectionState.Closed Then _conn.Open()
        cmd.Parameters.AddWithValue("@ID", ID)
        DataRead = cmd.ExecuteReader()
        If DataRead.HasRows Then
            While DataRead.Read
                If DataRead.Item("ItemNo") IsNot DBNull.Value Then
                    NextID = DataRead.Item("ItemNo") + 1
                End If
            End While
        End If
        DataRead.Close() : DataRead = Nothing
        If _conn.State = ConnectionState.Open Then : _conn.Close() : End If
        Return NextID
    End Function
    Public Function Insert(ByVal ID As Integer, _
                           ByVal ItemNo As Integer, _
                           ByVal ChkDate As DateTime, _
                           ByVal Detail As String, _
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
        cmd.Parameters.AddWithValue("@ItemNo", ItemNo)
        cmd.Parameters.AddWithValue("@ChkDate", ChkDate)
        cmd.Parameters.AddWithValue("@Detail", Detail)
        cmd.Parameters.AddWithValue("@Complete", Complete)
        cmd.Parameters.AddWithValue("@IsSaveLot", False)
        '<End ListOf_Param_to_CmdParam>
        Dim retValue As Integer = cmd.ExecuteNonQuery()
        Return retValue
    End Function

    Public Function Update(ByVal ID As Integer, _
                           ByVal ItemNo As Integer, _
                           ByVal ChkDate As DateTime, _
                           ByVal Detail As String, _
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
        cmd.Parameters.AddWithValue("@ItemNo", ItemNo)
        cmd.Parameters.AddWithValue("@ChkDate", ChkDate)
        cmd.Parameters.AddWithValue("@Detail", Detail)
        cmd.Parameters.AddWithValue("@Complete", Complete)
        cmd.Parameters.AddWithValue("@CompleteDate", CompleteDate)
        cmd.Parameters.AddWithValue("@CompleteBy", CompleteBy)
        '<End ListOf_Param_to_CmdParam>
        Dim retValue As Integer = cmd.ExecuteNonQuery()
        Return retValue
    End Function

    Public Function Delete(ByVal ID As String, ByVal ItemNo As String) As Integer
        Dim cSQL As String = sqlDelete
        Dim cmd As SqlCommand
        If _tran Is Nothing Then
            cmd = New SqlCommand(cSQL, _conn)
        Else
            cmd = New SqlCommand(cSQL, _conn, _tran)
        End If
        '<ListOf_KeyParam_to_CmdParam>
        cmd.Parameters.AddWithValue("@ID", ID) ' PK
        cmd.Parameters.AddWithValue("@ItemNo", ItemNo) ' PK
        '<ListOf_KeyParam_to_CmdParam>
        Dim retValue As Integer = cmd.ExecuteNonQuery()
        Return retValue
    End Function
    Public Function UpdateIsSaveLot(ByVal ID As Integer, _
                          ByVal ItemNo As Integer, _
                          ByVal IsSaveLot As Boolean )
        Dim cSQL As String = sqlUpdateIsSaveLot
        Dim cmd As SqlCommand
        If _tran Is Nothing Then
            cmd = New SqlCommand(cSQL, _conn)
        Else
            cmd = New SqlCommand(cSQL, _conn, _tran)
        End If
        '<ListOf_Param_to_CmdParam>
        cmd.Parameters.AddWithValue("@ID", ID)
        cmd.Parameters.AddWithValue("@ItemNo", ItemNo)
        cmd.Parameters.AddWithValue("@IsSaveLot", IsSaveLot)
        '<End ListOf_Param_to_CmdParam>
        Dim retValue As Integer = cmd.ExecuteNonQuery()
        Return retValue
    End Function
    Public Function UpdateIsChkComplete(ByVal ID As Integer, _
                          ByVal ItemNo As Integer, _
                          ByVal IsChkComplete As Boolean)
        Dim cSQL As String = sqlUpdateIsChkComplete
        Dim cmd As SqlCommand
        If _tran Is Nothing Then
            cmd = New SqlCommand(cSQL, _conn)
        Else
            cmd = New SqlCommand(cSQL, _conn, _tran)
        End If
        '<ListOf_Param_to_CmdParam>
        cmd.Parameters.AddWithValue("@ID", ID)
        cmd.Parameters.AddWithValue("@ItemNo", ItemNo)
        cmd.Parameters.AddWithValue("@IsChkComplete", IsChkComplete)
        '<End ListOf_Param_to_CmdParam>
        Dim retValue As Integer = cmd.ExecuteNonQuery()
        Return retValue
    End Function
End Class
