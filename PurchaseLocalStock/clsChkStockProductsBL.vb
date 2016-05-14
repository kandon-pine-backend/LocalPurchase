Imports System.Data.SqlClient
Public Class clsChkStockProductsBL
#Region "Properties & Variables"

    Private _tran As SqlTransaction
    Public Property Transaction() As SqlTransaction
        Get
            Return _tran
        End Get
        Set(ByVal value As SqlTransaction)
            _tran = value
            If Not DA Is Nothing Then
                DA.Transaction = _tran
            End If
        End Set
    End Property

    Private _conn As SqlConnection
    Public Property Connection() As SqlConnection
        Get
            Return _conn
        End Get
        Set(ByVal value As SqlConnection)
            _conn = value
        End Set
    End Property

    Private _dt As DataTable
    Private DA As clsChkStockProductsDA


#End Region
    Public Sub New(ByVal Connection As SqlConnection)
        _conn = Connection
        DA = New clsChkStockProductsDA(Connection)
    End Sub
    Public Sub New(ByVal Connection As SqlConnection, ByVal Transaction As SqlTransaction)
        _conn = Connection
        _tran = Transaction
        DA = New clsChkStockProductsDA(Connection, Transaction)
    End Sub

    Public Function GetClass(ByVal _Where As String) As List(Of clsChkStockProductsClass)
        Dim listObj As List(Of clsChkStockProductsClass) = DA.GetClass(_Where)
        Return listObj
    End Function
    Public Function GetClass(ByVal ID As Integer, ByVal ItemNo As Integer) As List(Of clsChkStockProductsClass)
        Dim listObj As List(Of clsChkStockProductsClass) = DA.GetClass(" WHERE ID = " & ID & " AND ItemNo = " & ItemNo)
        Return listObj
    End Function
    Public Function GetClassNotSaveLot(ByVal ID As Integer, ByVal ItemNo As Integer, ByVal ChkStockDate As DateTime, ByVal ComID As Integer) As List(Of clsChkStockProductsClass)
        Dim listObj As List(Of clsChkStockProductsClass) = DA.getClassNotSaveLot(ID, ItemNo, ChkStockDate, ComID)
        Return listObj
    End Function
    Public Function GetProductIDQuery(ByVal ID As Integer, ByVal ItemNo As Integer) As String
        Return DA.GetProductIDQuery(ID, ItemNo)
    End Function
    Public Function GetProductIDQuery(ByVal ID As Integer) As String
        Return DA.GetProductIDQuery(ID)
    End Function
    Public Function GetProductIDInMonthQuery(ByVal _MONTH As Integer, ByVal _YEAR As Integer) As String
        Return DA.GetProductIDInMonthQuery(_MONTH, _YEAR)
    End Function
    Public Function GetClassNotChkStock(ByVal GetTop As Boolean, ByVal _Month As Integer, ByVal _Year As Integer, ByVal ComID As Integer) As List(Of clsChkStockProductsClass)
        Return DA.getClassNotChkStock(GetTop, _Month, _Year, ComID)
    End Function
    Public Function InsertSelect(ByVal StockProducts As List(Of clsChkStockProductsClass)) As Integer
        Dim AffectedRow As Integer = 0
        Dim newID As Integer = 0
        Dim isControlTran As Boolean = (_tran Is Nothing) 'ถ้าไม่ได้เปิด Transaction มาแล้ว ก็จะไม่ยุ่งกับการควบคุม Transaction เลย
        Try
            '-- Prepare connection/transaction
            If _conn.State = ConnectionState.Closed Then _conn.Open()
            If isControlTran Then
                _tran = _conn.BeginTransaction
            End If
            DA.Transaction = _tran
            For Each obj As clsChkStockProductsClass In StockProducts
                With obj
                    AffectedRow += DA.InsertSelect(.ID, _
                       .ItemNo, _
                       .ProductID, _
                       .ProductNameShow _
                       )
                End With
            Next
            '-- Commit Transaction
            If isControlTran Then
                _tran.Commit()
            End If
        Catch ex As Exception
            If isControlTran AndAlso Not _tran Is Nothing Then _tran.Rollback()
            Throw ex
        Finally
            If isControlTran Then
                _tran = Nothing
                _conn.Close()
            End If
        End Try
        Return AffectedRow
    End Function
    Public Function UpdateStockIE(ByVal StockProducts As List(Of clsChkStockProductsClass)) As Integer
        Dim AffectedRow As Integer = 0
        Dim newID As Integer = 0
        Dim isControlTran As Boolean = (_tran Is Nothing) 'ถ้าไม่ได้เปิด Transaction มาแล้ว ก็จะไม่ยุ่งกับการควบคุม Transaction เลย
        Try
            '-- Prepare connection/transaction
            If _conn.State = ConnectionState.Closed Then _conn.Open()
            If isControlTran Then
                _tran = _conn.BeginTransaction
            End If
            DA.Transaction = _tran
            For Each obj As clsChkStockProductsClass In StockProducts
                With obj
                    AffectedRow += DA.UpdateStockIE(.ID, _
                       .ItemNo, _
                       .ProductID, _
                       .WHID, _
                       .LocationID, _
                       .LotID, _
                       .StockIE, _
                       .Diff _
                       )
                End With
            Next
            '-- Commit Transaction
            If isControlTran Then
                _tran.Commit()
            End If
        Catch ex As Exception
            If isControlTran AndAlso Not _tran Is Nothing Then _tran.Rollback()
            Throw ex
        Finally
            If isControlTran Then
                _tran = Nothing
                _conn.Close()
            End If
        End Try
        Return AffectedRow
    End Function

    Public Function Insert(ByVal StockProducts As List(Of clsChkStockProductsClass)) As Integer
        Dim AffectedRow As Integer = 0
        Dim newID As Integer = 0
        Dim isControlTran As Boolean = (_tran Is Nothing) 'ถ้าไม่ได้เปิด Transaction มาแล้ว ก็จะไม่ยุ่งกับการควบคุม Transaction เลย
        Try
            '-- Prepare connection/transaction
            If _conn.State = ConnectionState.Closed Then _conn.Open()
            If isControlTran Then
                _tran = _conn.BeginTransaction
            End If
            DA.Transaction = _tran
            For Each obj As clsChkStockProductsClass In StockProducts
                With obj
                    AffectedRow += DA.Insert(.ID, _
                       .ItemNo, _
                       .ProductID, _
                       .ProductNameShow, _
                       .StockMin, _
                       .StockMax, _
                       .WHID, _
                        .LocationID, _
                        .LotID, _
                        .DateInStock, _
                        .StockIE, _
                        .StockReal, _
                        .Diff, _
                        .Unit, _
                        .Complete, _
                        .Note _
                       )
                End With
            Next
            '-- Commit Transaction
            If isControlTran Then
                _tran.Commit()
            End If
        Catch ex As Exception
            If isControlTran AndAlso Not _tran Is Nothing Then _tran.Rollback()
            Throw ex
        Finally
            If isControlTran Then
                _tran = Nothing
                _conn.Close()
            End If
        End Try
        Return AffectedRow
    End Function
    Public Function Update(ByVal ID As Integer, _
                           ByVal Complete As Boolean ) As Integer
        Dim AffectedRow As Integer = 0
        Dim newID As Integer = 0
        Dim isControlTran As Boolean = (_tran Is Nothing) 'ถ้าไม่ได้เปิด Transaction มาแล้ว ก็จะไม่ยุ่งกับการควบคุม Transaction เลย
        Try
            '-- Prepare connection/transaction
            If _conn.State = ConnectionState.Closed Then _conn.Open()
            If isControlTran Then
                _tran = _conn.BeginTransaction
            End If
            DA.Transaction = _tran
            DA.Update(ID, Complete)
            If isControlTran Then
                _tran.Commit()
            End If
        Catch ex As Exception
            If isControlTran AndAlso Not _tran Is Nothing Then _tran.Rollback()
            Throw ex
        Finally
            If isControlTran Then
                _tran = Nothing
                _conn.Close()
            End If
        End Try
        Return AffectedRow
    End Function
    Public Function Delete(ByVal ID As Integer, ByVal ItemNo As String, ByVal ProductID As String, ByVal LotID As Integer) As Integer
        Dim AffectedRow As Integer = 0
        Dim newID As Integer = 0
        Dim isControlTran As Boolean = (_tran Is Nothing) 'ถ้าไม่ได้เปิด Transaction มาแล้ว ก็จะไม่ยุ่งกับการควบคุม Transaction เลย
        Try
            '-- Prepare connection/transaction
            If _conn.State = ConnectionState.Closed Then _conn.Open()
            If isControlTran Then
                _tran = _conn.BeginTransaction
            End If
            DA.Transaction = _tran
            AffectedRow = DA.Delete(ID, ItemNo, ProductID, LotID)
            If isControlTran Then
                _tran.Commit()
            End If
        Catch ex As Exception
            If isControlTran AndAlso Not _tran Is Nothing Then _tran.Rollback()
            Throw ex
        Finally
            If isControlTran Then
                _tran = Nothing
                _conn.Close()
            End If
        End Try
        Return AffectedRow
    End Function
    Public Function DeleteALL(ByVal ID As Integer, ByVal ItemNo As String) As Integer
        Dim AffectedRow As Integer = 0
        Dim newID As Integer = 0
        Dim isControlTran As Boolean = (_tran Is Nothing) 'ถ้าไม่ได้เปิด Transaction มาแล้ว ก็จะไม่ยุ่งกับการควบคุม Transaction เลย
        Try
            '-- Prepare connection/transaction
            If _conn.State = ConnectionState.Closed Then _conn.Open()
            If isControlTran Then
                _tran = _conn.BeginTransaction
            End If
            DA.Transaction = _tran
            AffectedRow = DA.DeleteALL(ID, ItemNo)
            If isControlTran Then
                _tran.Commit()
            End If
        Catch ex As Exception
            If isControlTran AndAlso Not _tran Is Nothing Then _tran.Rollback()
            Throw ex
        Finally
            If isControlTran Then
                _tran = Nothing
                _conn.Close()
            End If
        End Try
        Return AffectedRow
    End Function

End Class

