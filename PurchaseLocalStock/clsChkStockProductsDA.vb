Imports System.Data.SqlClient


Public Class clsChkStockProductsDA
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
    Const SqlSelect As String = "SELECT * FROM StoreChkStockProducts "
    Const SqlSelectProductID As String = "SELECT ProductID FROM StoreChkStockProducts "
    'Const SqlSelectProductIDInMonth As String = "SELECT DISTINCT P.ProductID " & _
    '                                            " FROM	StoreChkStockRange AS R INNER JOIN " & _
    '                                            "       StoreChkStockProducts AS P ON R.ID = P.ID AND R.ItemNo = P.ItemNo "
    'Modify Date 2014-11-05 :เนื่องจาก ให้ไปเอา Month Year ที่ Check Stock จาก Table "StoreChkStockMonth" แทน 
    'เนื่องจาก มีการ Check ค่อมเดือนกัน เราจึงต้องไปเทียบเดือนปี จาก Table "StoreChkStockMonth" 
    Const SqlSelectProductIDInMonth As String = "SELECT DISTINCT P.ProductID " & _
                                                " FROM	 StoreChkStockMonth AS M INNER JOIN StoreChkStockRange AS R " & _
                                                "        ON M.ID = R.ID " & _
                                                "       INNER JOIN " & _
                                                "       StoreChkStockProducts AS P ON R.ID = P.ID AND R.ItemNo = P.ItemNo "
    Const sqlInsertSelect As String = "INSERT INTO  StoreChkStockProducts ( " &
                               " ID, ItemNo, ProductID, ProductNameShow ,LotID , LocationID  " &
                               " )" &
                               " VALUES " &
                               " ( " &
                               " @ID, @ItemNo, @ProductID, @ProductNameShow ,0 , '' " &
                               " )"
    Const sqlInsert As String = "INSERT INTO  StoreChkStockProducts ( " & _
                               " ID, ItemNo, ProductID, ProductNameShow, StockMin, StockMax, WHID, LocationID, LotID, DateInStock, StockIE, StockReal, Diff ,Unit , Complete,Note " & _
                               " )" & _
                               " VALUES " & _
                               " ( " & _
                               " @ID, @ItemNo, @ProductID, @ProductNameShow, @StockMin, @StockMax, @WHID, @LocationID, @LotID, @DateInStock, @StockIE, @StockReal, @Diff, @Unit , @Complete ,@Note " & _
                               " )"
    Const sqlUpdate As String = "UPDATE StoreChkStockProducts SET Complete = @Complete  " & _
                               " WHERE ID = @ID AND ItemNo = @ItemNo "
    Const sqlUpdateStockIE As String = "UPDATE StoreChkStockProducts SET StockIE = @StockIE ,Diff = @Diff " & _
                                        " WHERE ID = @ID AND ItemNo = @ItemNo AND ProductID = @ProductID AND WHID = @WHID AND LocationID = @LocationID AND LotID = @LotID "
    Const sqlDelete As String = "DELETE FROM StoreChkStockProducts WHERE ID = @ID  AND ItemNo = @ItemNo AND ProductID = @ProductID AND LotID = @LotID "
    Const sqlDeleteALL As String = "DELETE FROM StoreChkStockProducts WHERE ID = @ID  AND ItemNo = @ItemNo "
    Public Function GetClass(ByVal searchCriteria As String) As List(Of clsChkStockProductsClass)
        Dim clsUtility As New clsUtility
        Dim cSQL As String = SqlSelect & " " & searchCriteria
        Dim DataRead As System.Data.SqlClient.SqlDataReader
        Dim listObj As New List(Of clsChkStockProductsClass)
        Dim obj As New Object
        Dim cmd As SqlCommand
        cmd = New SqlCommand(cSQL, _conn)
        If _conn.State = ConnectionState.Closed Then _conn.Open()
        DataRead = cmd.ExecuteReader()
        Try
            'SELECT ID, ItemNo, ProductID, ProductNameShow, StockMin, StockMax, WHID, LocationID, LotID, DateInStock, StockIE, StockReal, Diff, Complete, Note
            If DataRead.HasRows Then
                While DataRead.Read
                    listObj.Add( _
                           New clsChkStockProductsClass( _
                               clsUtility.NullToInteger(DataRead.Item("ID")), _
                               clsUtility.NullToInteger(DataRead.Item("ItemNo")), _
                               clsUtility.NullToString(DataRead.Item("ProductID")), _
                               clsUtility.NullToString(DataRead.Item("ProductNameShow")), _
                               clsUtility.NullToDouble(DataRead.Item("StockMin")), _
                               clsUtility.NullToDouble(DataRead.Item("StockMax")), _
                               clsUtility.NullToString(DataRead.Item("WHID")), _
                               clsUtility.NullToString(DataRead.Item("LocationID")), _
                               clsUtility.NullToInteger(DataRead.Item("LotID")), _
                               clsUtility.NullToDateTime(DataRead.Item("DateInStock")), _
                               Math.Round(clsUtility.NullToDouble(DataRead.Item("StockIE")), 2), _
                               Math.Round(clsUtility.NullToDouble(DataRead.Item("StockReal")), 2), _
                               Math.Round(clsUtility.NullToDouble(DataRead.Item("Diff")), 2), _
                               clsUtility.NullToString(DataRead.Item("Unit")), _
                               clsUtility.NullToBoolean(DataRead.Item("Complete")), _
                               clsUtility.NullToString(DataRead.Item("Note")) _
                             ) _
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
    Public Function getClassNotSaveLot(ByVal ID As Integer, ByVal ItemNo As Integer, ByVal ChkStockDate As DateTime, ByVal ComID As Integer) As List(Of clsChkStockProductsClass)

        Dim listObj As New List(Of clsChkStockProductsClass)
        Dim obj As New Object

        Dim oS As New clsStore(_conn, ComID)
        Dim dtSource As DataTable = oS.GetStockSummary("", "", "", "", ChkStockDate.ToString("dd MMM yyyy 23:59:00"), False, False, False, _
                                      "", _
                                      GetProductIDQuery(ID, ItemNo), _
                                      True _
                                      )
        For i As Integer = 0 To dtSource.Rows.Count - 1
            listObj.Add( _
                           New clsChkStockProductsClass(0, 0, _
                               clsUtility.NullToString(dtSource.Rows(i).Item("ProductID")), _
                                clsUtility.NullToString(dtSource.Rows(i).Item("ProductNameShow")), _
                                clsUtility.NullToDouble(dtSource.Rows(i).Item("StockMin")), _
                                clsUtility.NullToDouble(dtSource.Rows(i).Item("StockMax")), _
                                clsUtility.NullToString(dtSource.Rows(i).Item("WHID")), _
                                clsUtility.NullToString(dtSource.Rows(i).Item("LocationID")), _
                                clsUtility.NullToInteger(dtSource.Rows(i).Item("LotID")), _
                                clsUtility.NullToDateTime(dtSource.Rows(i).Item("DateInStock")), _
                                clsUtility.NullToDouble(dtSource.Rows(i).Item("LocQty")), _
                                0, _
                                0, _
                                clsUtility.NullToString(dtSource.Rows(i).Item("LotUnit")), _
                                False, _
                                "") _
                                )
        Next

        Return listObj
    End Function
    Public Function getClassNotChkStock(ByVal GetTop As Boolean, ByVal _Month As Integer, ByVal _Year As Integer, ByVal ComID As Integer) As List(Of clsChkStockProductsClass)

        Dim listObj As New List(Of clsChkStockProductsClass)
        Dim obj As New Object

        Dim oS As New clsStore(_conn, ComID)
        Dim dtSource As DataTable = oS.GetStockNotChkStock(GetTop, _Month, _Year, _
                                                           GetProductIDInMonthQuery(_Month, _Year) _
                                                           )
        For i As Integer = 0 To dtSource.Rows.Count - 1
            listObj.Add( _
                           New clsChkStockProductsClass(0, 0, _
                               clsUtility.NullToString(dtSource.Rows(i).Item("ProductID")), _
                                clsUtility.NullToString(dtSource.Rows(i).Item("ProductNameShow")), _
                                clsUtility.NullToDouble(dtSource.Rows(i).Item("StockMin")), _
                                clsUtility.NullToDouble(dtSource.Rows(i).Item("StockMax")), _
                                clsUtility.NullToString(dtSource.Rows(i).Item("WHID")), _
                                clsUtility.NullToString(dtSource.Rows(i).Item("LocationID")), _
                                clsUtility.NullToInteger(dtSource.Rows(i).Item("LotID")), _
                                clsUtility.NullToDateTime(dtSource.Rows(i).Item("DateInStock")), _
                                clsUtility.NullToDouble(dtSource.Rows(i).Item("LocQty")), _
                                0, _
                                0, _
                                clsUtility.NullToString(dtSource.Rows(i).Item("LotUnit")), _
                                False, _
                                "") _
                                )
        Next

        Return listObj
    End Function

    Public Function GetProductIDQuery(ByVal ID As Integer, ByVal ItemNo As Integer) As String
        Return SqlSelectProductID & " WHERE ID = " & ID & " AND ItemNo = " & ItemNo
    End Function
    Public Function GetProductIDQuery(ByVal ID As Integer) As String
        Return SqlSelectProductID & " WHERE ID = " & ID
    End Function
    Public Function GetProductIDInMonthQuery(ByVal _MONTH As Integer, ByVal _YEAR As Integer) As String
        Return SqlSelectProductIDInMonth & " WHERE M.ChkMonth = " & _MONTH & " AND M.ChkYear = " & _YEAR
    End Function

    Public Function InsertSelect(ByVal ID As Integer, _
                       ByVal ItemNo As Integer, _
                       ByVal ProductID As String, _
                       ByVal ProductNameShow As String _
                           ) As Integer
        'ID, ItemNo, ProductID, ProductNameShow, LotID
        Dim cSQL As String = sqlInsertSelect
        Dim cmd As SqlCommand
        If _tran Is Nothing Then
            cmd = New SqlCommand(cSQL, _conn)
        Else
            cmd = New SqlCommand(cSQL, _conn, _tran)
        End If
        '<ListOf_Param_to_CmdParam>
        cmd.Parameters.AddWithValue("@ID", ID)
        cmd.Parameters.AddWithValue("@ItemNo", ItemNo)
        cmd.Parameters.AddWithValue("@ProductID", ProductID)
        cmd.Parameters.AddWithValue("@ProductNameShow", ProductNameShow)
        '<End ListOf_Param_to_CmdParam>
        Dim retValue As Integer = cmd.ExecuteNonQuery()
        Return retValue
    End Function
    Public Function Insert(ByVal ID As Integer, _
                       ByVal ItemNo As Integer, _
                       ByVal ProductID As String, _
                       ByVal ProductNameShow As String, _
                       ByVal StockMin As Double, _
                       ByVal StockMax As Double, _
                       ByVal WHID As String, _
                        ByVal LocationID As String, _
                        ByVal LotID As Integer, _
                        ByVal DateInStock As DateTime, _
                        ByVal StockIE As Double, _
                        ByVal StockReal As Double, _
                        ByVal Diff As Double, _
                        ByVal Unit As String, _
                        ByVal Complete As Boolean, _
                        ByVal Note As String _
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
        cmd.Parameters.AddWithValue("@ProductID", ProductID)
        cmd.Parameters.AddWithValue("@ProductNameShow", ProductNameShow)
        cmd.Parameters.AddWithValue("@StockMin", StockMin)
        cmd.Parameters.AddWithValue("@StockMax", StockMax)
        cmd.Parameters.AddWithValue("@WHID", WHID)
        cmd.Parameters.AddWithValue("@LocationID", LocationID)
        cmd.Parameters.AddWithValue("@LotID", LotID)
        cmd.Parameters.AddWithValue("@DateInStock", DateInStock)
        cmd.Parameters.AddWithValue("@StockIE", StockIE)
        cmd.Parameters.AddWithValue("@StockReal", StockReal)
        cmd.Parameters.AddWithValue("@Diff", Diff)
        cmd.Parameters.AddWithValue("@Unit", Unit)
        cmd.Parameters.AddWithValue("@Complete", Complete)
        cmd.Parameters.AddWithValue("@Note", Note)

        '<End ListOf_Param_to_CmdParam>
        Dim retValue As Integer = cmd.ExecuteNonQuery()
        Return retValue
    End Function
    Public Function UpdateStockIE(ByVal ID As Integer, _
                       ByVal ItemNo As Integer, _
                       ByVal ProductID As String, _
                       ByVal WHID As String, _
                       ByVal LocationID As String, _
                       ByVal LotID As Integer, _
                       ByVal StockIE As Double, _
                       ByVal Diff As Double _
                           ) As Integer
        Dim cSQL As String = sqlUpdateStockIE
        Dim cmd As SqlCommand
        If _tran Is Nothing Then
            cmd = New SqlCommand(cSQL, _conn)
        Else
            cmd = New SqlCommand(cSQL, _conn, _tran)
        End If
        '<ListOf_Param_to_CmdParam>
        cmd.Parameters.AddWithValue("@ID", ID)
        cmd.Parameters.AddWithValue("@ItemNo", ItemNo)
        cmd.Parameters.AddWithValue("@ProductID", ProductID)
        cmd.Parameters.AddWithValue("@WHID", WHID)
        cmd.Parameters.AddWithValue("@LocationID", LocationID)
        cmd.Parameters.AddWithValue("@LotID", LotID)
        cmd.Parameters.AddWithValue("@StockIE", StockIE)
        cmd.Parameters.AddWithValue("@Diff", Diff)
        '<End ListOf_Param_to_CmdParam>
        Dim retValue As Integer = cmd.ExecuteNonQuery()
        Return retValue
    End Function
    Public Function Update(ByVal ID As Integer, _
                           ByVal Complete As Boolean)
        Dim cSQL As String = sqlUpdate
        Dim cmd As SqlCommand
        If _tran Is Nothing Then
            cmd = New SqlCommand(cSQL, _conn)
        Else
            cmd = New SqlCommand(cSQL, _conn, _tran)
        End If
        '<ListOf_Param_to_CmdParam>
        cmd.Parameters.AddWithValue("@ID", ID)
        cmd.Parameters.AddWithValue("@Complete", Complete)
        '<End ListOf_Param_to_CmdParam>
        Dim retValue As Integer = cmd.ExecuteNonQuery()
        Return retValue
    End Function

    Public Function Delete(ByVal ID As Integer, ByVal ItemNo As String, ByVal ProductID As String, ByVal LotID As Integer) As Integer
        Dim cSQL As String = sqlDelete
        Dim cmd As SqlCommand
        If _tran Is Nothing Then
            cmd = New SqlCommand(cSQL, _conn)
        Else
            cmd = New SqlCommand(cSQL, _conn, _tran)
        End If
        '<ListOf_KeyParam_to_CmdParam>
        cmd.Parameters.Add("ID", SqlDbType.Int).Value = ID ' PK
        cmd.Parameters.Add("ItemNo", SqlDbType.Int).Value = ItemNo ' PK
        cmd.Parameters.Add("ProductID", SqlDbType.VarChar).Value = ProductID
        cmd.Parameters.Add("LotID", SqlDbType.Int).Value = LotID
        '<ListOf_KeyParam_to_CmdParam>
        Dim retValue As Integer = cmd.ExecuteNonQuery()
        Return retValue
    End Function
    Public Function DeleteALL(ByVal ID As Integer, ByVal ItemNo As String) As Integer
        Dim cSQL As String = sqlDeleteALL
        Dim cmd As SqlCommand
        If _tran Is Nothing Then
            cmd = New SqlCommand(cSQL, _conn)
        Else
            cmd = New SqlCommand(cSQL, _conn, _tran)
        End If
        '<ListOf_KeyParam_to_CmdParam>
        cmd.Parameters.Add("ID", SqlDbType.Int).Value = ID ' PK
        cmd.Parameters.Add("ItemNo", SqlDbType.Int).Value = ItemNo ' PK
        '<ListOf_KeyParam_to_CmdParam>
        Dim retValue As Integer = cmd.ExecuteNonQuery()
        Return retValue
    End Function
End Class
