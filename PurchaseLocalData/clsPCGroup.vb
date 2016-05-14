Imports System.Data.SqlClient

Public Class clsPCGroup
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
    '
    Public Function GetPCGroup() As DataTable
        Try
            Dim ds As New DataSet
            Dim cSQL As String = "SELECT Distinct cast(GR.PCGroup AS VARCHAR) + '.' + cast(PCSubGroup AS VARCHAR) NewKey " & _
            ",GR.PCGroup,GR.Description AS GroupDesc,SUB.PCSubGroup ,SUB.Description AS SubDesc " & _
            "FROM PurchaseGroup AS GR LEFT OUTER JOIN PurchaseSubGroup AS SUB ON GR.PCGroup = SUB.PCGroup " & _
            "ORDER BY GR.PCGroup ,SUB.PCSubGroup "
            Dim adapter As New SqlDataAdapter(cSQL, conn)
            adapter.Fill(ds)
            Return ds.Tables(0)
        Catch ex As Exception
            Throw ex
        End Try
    End Function

End Class
