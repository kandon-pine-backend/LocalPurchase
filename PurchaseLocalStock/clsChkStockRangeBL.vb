Imports System.Data.SqlClient
Public Class clsChkStockRangeBL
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
    Private DA As clsChkStockRangeDA


#End Region
    Public Sub New(ByVal Connection As SqlConnection)
        _conn = Connection
        DA = New clsChkStockRangeDA(Connection)
    End Sub
    Public Sub New(ByVal Connection As SqlConnection, ByVal Transaction As SqlTransaction)
        _conn = Connection
        _tran = Transaction
        DA = New clsChkStockRangeDA(Connection, Transaction)
    End Sub
    Public Function GetClass(ByVal _Where As String) As List(Of clsChkStockRangeClass)
        Dim listObj As List(Of clsChkStockRangeClass) = DA.GetClass(_Where)
        Return listObj
    End Function
    Public Function GetNextID(ByVal ID As Integer) As Integer
        Return DA.GetNextItemNo(ID)
    End Function
    Public Function Insert(ByVal StockRange As List(Of clsChkStockRangeClass)) As Integer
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
            For Each obj As clsChkStockRangeClass In StockRange
                With obj
                    AffectedRow += DA.Insert(.ID, .ItemNo, .ChkDate, .Detail, .Complete)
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
                           ByVal ItemNo As Integer, _
                           ByVal ChkDate As DateTime, _
                           ByVal Detail As String, _
                           ByVal Complete As Boolean, _
                           ByVal CompleteDate As DateTime, _
                           ByVal CompleteBy As String) As Integer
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
            AffectedRow = DA.Update(ID, ItemNo, ChkDate, Detail, Complete, CompleteDate, CompleteBy)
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
    Public Function UpdateIsSaveLot(ByVal ID As Integer, _
                          ByVal ItemNo As Integer, _
                          ByVal IsSaveLot As Boolean) As Integer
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
            AffectedRow = DA.UpdateIsSaveLot(ID, ItemNo, IsSaveLot)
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
    Public Function UpdateIsChkComplete(ByVal ID As Integer, _
                          ByVal ItemNo As Integer, _
                          ByVal IsChkComplete As Boolean) As Integer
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
            AffectedRow = DA.UpdateIsChkComplete(ID, ItemNo, IsChkComplete)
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
    Public Function Delete(ByVal ID As Integer, ByVal ItemNo As String) As Integer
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
            AffectedRow = DA.Delete(ID, ItemNo)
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

