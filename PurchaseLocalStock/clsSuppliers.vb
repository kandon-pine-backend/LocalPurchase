Imports System.Data.SqlClient
Public Class clsSuppliers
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

    Public Function GetSupplier() As DataTable
        Try
            Dim ds As New DataSet
            Dim cSQL As String = ""
            cSQL = " SELECT     SupplierID, SupplierName   FROM Supplier   ORDER BY  SupplierName "
            Dim adapter As New SqlDataAdapter(cSQL, conn)
            adapter.Fill(ds)
            Return ds.Tables(0)
        Catch ex As Exception
            Throw ex
        End Try
    End Function
    Public Function GetSupplierName(ByVal SupplierID As String) As String
        Try
            Dim result As String = ""
            If SupplierID <> "" Then
                Dim cSQL As String = ""
                cSQL = " SELECT	 SupplierName "
                cSQL &= " FROM Supplier  "
                cSQL &= " WHERE  "
                cSQL &= "    SupplierID  = '" & SupplierID & "'"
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

    Public Function GetSupplierInLot(ByVal ProductID As String) As DataTable
        Try
            Dim ds As New DataSet
            Dim cSQL As String = ""
            cSQL = " SELECT DISTINCT L.SupplierID, S.SupplierName FROM Lot L LEFT OUTER JOIN Supplier S ON L.SupplierID=S.SupplierID WHERE ProductID='" & ProductID & "' ORDER BY S.SupplierName "
            Dim adapter As New SqlDataAdapter(cSQL, conn)
            adapter.Fill(ds)
            Return ds.Tables(0)
        Catch ex As Exception
            Throw ex
        End Try
    End Function


End Class
