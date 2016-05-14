Imports System.Data.SqlClient
Public Class clsChkStockReportBL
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
    Private DA As clsChkStockReportDA


#End Region
    Public Sub New(ByVal Connection As SqlConnection)
        _conn = Connection
        DA = New clsChkStockReportDA(Connection)
    End Sub

    Public Function GetClass(ByVal _Where As String) As List(Of clsChkStockReportClass)
        Dim listObj As List(Of clsChkStockReportClass) = DA.GetClass(_Where)
        Return listObj
    End Function
    Public Function GetClass(ByVal ID As Integer, ByVal ItemNo As Integer) As List(Of clsChkStockReportClass)
        Dim listObj As List(Of clsChkStockReportClass) = DA.GetClass(" WHERE ID = " & ID & " AND ItemNo = " & ItemNo)
        Return listObj
    End Function
    Public Function InsertSelect(ByVal StockReport As List(Of clsChkStockReportClass)) As Integer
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
            For Each obj As clsChkStockReportClass In StockReport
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
    Public Function Insert(ByVal StockReport As List(Of clsChkStockReportClass)) As Integer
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
            For Each obj As clsChkStockReportClass In StockReport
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
                           ByVal Complete As Boolean) As Integer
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
            AffectedRow = DA.Update(ID, Complete)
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
    
    Public Function Delete(ByVal ID As Integer) As Integer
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
            DA.Delete(ID)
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

    Public Function GetProductIDQuery(ByVal ID As Integer, ByVal ItemNo As Integer) As String
        Return DA.GetProductIDQuery(ID, ItemNo)
    End Function
End Class
