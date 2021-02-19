Imports System.Data.SqlClient
Public Class clsWHLocation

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

    Public Function GetWH() As DataTable
        Try
            Dim ds As New DataSet
            Dim cSQL As String = ""
            cSQL = " SELECT WHID, MAX(OrderList) AS OList FROM WHLocation  "
            cSQL &= " GROUP BY WHID "
            cSQL &= " ORDER BY WHID ASC"
            cSQL &= "  "
            Dim adapter As New SqlDataAdapter(cSQL, conn)
            adapter.Fill(ds)
            Return ds.Tables(0)
        Catch ex As Exception
            Throw ex
        End Try
    End Function
    Public Function GetWHLocation() As DataTable
        Try
            Dim ds As New DataSet
            Dim cSQL As String = ""
            cSQL = " SELECT  WHID,LocationID FROM WHLocation   "
            cSQL &= " ORDER BY OrderList "
            cSQL &= "  "
            Dim adapter As New SqlDataAdapter(cSQL, conn)
            adapter.Fill(ds)
            Return ds.Tables(0)
        Catch ex As Exception
            Throw ex
        End Try
    End Function
    Public Function GetWHLocationByWHID(ByVal WHID As String) As DataTable
        Try
            Dim ds As New DataSet
            Dim cSQL As String = ""
            cSQL = " SELECT  WHID,LocationID FROM WHLocation   "
            cSQL &= " WHERE WHID =  '" & WHID & "'"
            cSQL &= " ORDER BY OrderList "
            cSQL &= "  "
            Dim adapter As New SqlDataAdapter(cSQL, conn)
            adapter.Fill(ds)
            Return ds.Tables(0)
        Catch ex As Exception
            Throw ex
        End Try
    End Function
    Public Function GetStationByWHID(ByVal WHID As String) As String
        Dim result As String = ""
        Try
            Dim ds As New DataSet
            Dim cSQL As String = ""
            cSQL = "SELECT Top 1 Station FROM Warehouse"
            cSQL &= " WHERE WHID = '" & WHID & "'"
            cSQL &= "  "
            Dim cmd As SqlCommand
            cmd = New SqlCommand(cSQL, conn)
            If conn.State = ConnectionState.Closed Then conn.Open()
            Dim obj As New Object
            obj = cmd.ExecuteScalar
            If obj IsNot DBNull.Value And obj <> Nothing Then
                result = obj.ToString
            End If
            Return result
        Catch ex As Exception
            Throw ex
        Finally
            conn.Close()
        End Try
    End Function
End Class
