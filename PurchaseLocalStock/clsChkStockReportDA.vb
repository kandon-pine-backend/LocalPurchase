Imports System.Data.SqlClient
Public Class clsChkStockReportDA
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
   
    Public Function GetClass(ByVal searchCriteria As String) As List(Of clsChkStockProductsClass)
        Dim clsUtility As New clsUtility
        Dim cSQL As String = ""
        Dim cSQLSelect As String = ""
        cSQLSelect &= " SELECT  L.ProductID, P.ProductNameShow, LL.LotID, L.DateInStock, LL.WHID, LL.LocationID, LL.Quantity AS StockIE, P.StockMin, P.StockMax, P.Unit"
        cSQLSelect &= " FROM    LotLocation AS LL INNER JOIN Lot AS L ON LL.LotID = L.LotID "
        cSQLSelect &= "		INNER JOIN  Products AS P ON L.ProductID = P.ProductID"


        cSQL &= cSQLSelect
        cSQL &= " WHERE	L.ProductID IN (SELECT ProductID FROM StoreChkStockProducts " & searchCriteria & " )"
        cSQL &= "	AND LL.Quantity > 0 "

        cSQL &= " UNION ALL "

        cSQL &= cSQLSelect
        cSQL &= " WHERE	L.ProductID IN ("
        cSQL &= "   SELECT ProductID FROM StoreChkStockProducts  " & searchCriteria
        '* ตรงนี้เป้นการตัด Qty ใน LotID ที่ มากกว่า 0 ทำให้เหลือแค่ ProductID ที่เป็น 0
        cSQL &= "   AND L.ProductID NOT IN(SELECT  L.ProductID "
        cSQL &= "						FROM    LotLocation AS LL INNER JOIN Lot AS L ON LL.LotID = L.LotID "
        cSQL &= "								INNER JOIN  Products AS P ON L.ProductID = P.ProductID"
        cSQL &= "						WHERE	L.ProductID IN (SELECT ProductID FROM StoreChkStockProducts " & searchCriteria & ")"
        cSQL &= "	AND LL.Quantity > 0) "
        cSQL &= " )"


        Dim DataRead As System.Data.SqlClient.SqlDataReader
        Dim listObj As New List(Of clsChkStockProductsClass)
        Dim obj As New Object
        Dim cmd As SqlCommand
        cmd = New SqlCommand(cSQL, _conn)
        If _conn.State = ConnectionState.Closed Then _conn.Open()
        DataRead = cmd.ExecuteReader()
        Try
            ' ByVal ProductID As String, _
            '       ByVal ProductNameShow As String, _
            '       ByVal StockMin As Double, _
            '       ByVal StockMax As Double, _
            '       ByVal WHID As String, _
            '       ByVal LocationID As String, _
            '       ByVal LotID As Integer, _
            ', LL.DateInStock
            '       ByVal Quantity As Double, _
            '       ByVal Unit As String _
            If DataRead.HasRows Then
                While DataRead.Read
                    listObj.Add( _
                           New clsChkStockProductsClass(0, 0, _
                               clsUtility.NullToString(DataRead.Item("ProductID")), _
                                clsUtility.NullToString(DataRead.Item("ProductNameShow")), _
                                clsUtility.NullToDouble(DataRead.Item("StockMin")), _
                                clsUtility.NullToDouble(DataRead.Item("StockMax")), _
                                clsUtility.NullToString(DataRead.Item("WHID")), _
                                clsUtility.NullToString(DataRead.Item("LocationID")), _
                                clsUtility.NullToInteger(DataRead.Item("LotID")), _
                                 clsUtility.NullToDateTime(DataRead.Item("DateInStock")), _
                                clsUtility.NullToDouble(DataRead.Item("StockIE")), _
                                 0, _
                                0, _
                                 False, _
                                 "") _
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

   
End Class
