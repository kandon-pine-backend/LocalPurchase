Imports System.Data.SqlClient
Public Class clsPack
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

    Public Function GetPack() As DataTable
        Try
            Dim ds As New DataSet
            Dim cSQL As String = ""
            cSQL = " SELECT ID, PackID ,convert(varchar(10),Qty)+' '+Unit+'/'+Pack as Pack FROM Pack  Order by Unit ,Qty "
            Dim adapter As New SqlDataAdapter(cSQL, conn)
            adapter.Fill(ds)
            Return ds.Tables(0)
        Catch ex As Exception
            Throw ex
        End Try
    End Function
    Public Function GetPackName(ByVal PackID As String) As String
        Try
            Dim result As String = ""
            If PackID <> "" Then
                Dim cSQL As String = ""
                cSQL = " SELECT	 convert(varchar(10),Qty)+' '+Unit+'/'+Pack "
                cSQL &= " FROM Pack  "
                cSQL &= " WHERE  "
                cSQL &= "    PackID  = " & PackID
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
End Class
