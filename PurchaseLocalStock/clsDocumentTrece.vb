Imports System.Data.SqlClient
Public Class clsDocumentTrace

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

   

#Region " Document Trace "
     

    'Action : A = Add
    'Action : E = Edit
    'Action : D = Del
    'Action : U = Update
    'Action : P = Print Document
    'Action : Y = Active
    'Action : N = InActive

    Public Function Insert(ByVal DocArea As String, ByVal DocID As String, ByVal DocNo As String, ByVal UserName As String, ByVal Action As String _
                           ) As Integer
        Dim rowAffected As Integer = 0
        If DocArea <> "" And DocID <> "" Then

            Try

                Dim cSQL As String = " INSERT INTO  [DocumentTrace]"
                cSQL &= " (DocArea,  DocID, DocNo, UserName, DateOccur, Action) "
                cSQL &= "     VALUES"
                cSQL &= " ('" & DocArea & "', " & DocID & ",'" & DocNo & "','" & UserName & "',getdate(),'" & Action & "' ) "

                Dim cmd As SqlCommand
                If trn Is Nothing Then
                    cmd = New SqlCommand(cSQL, conn)
                Else
                    cmd = New SqlCommand(cSQL, conn, trn)
                End If
                

                cmd.ExecuteNonQuery()
            Catch ex As Exception
                Throw New System.Exception(ex.Message)
            End Try

        End If

        Return rowAffected



    End Function


    Public Function GetAll(ByVal ProductID As String, ByVal DocArea As String _
                           ) As DataTable
        Dim DT As DataTable = New DataTable
        If ProductID <> "" Then
            Try
                Dim ds As New DataSet
                Dim cSQL As String = ""
                cSQL = " SELECT * "
                cSQL &= " ,( CASE WHEN Action = 'A' THEN 'Create By' WHEN Action = 'E' THEN 'Edit By' WHEN Action = 'Y' THEN 'Active' WHEN Action = 'N' THEN 'InActive' WHEN Action = 'P' THEN 'Print By' END) AS ActionText "
                cSQL &= " FROM  [DocumentTrace]"
                cSQL &= " WHERE DocNo = '" & ProductID & "'"
                cSQL &= " AND DocArea = '" & DocArea & "' "
                cSQL &= " ORDER BY  DateOccur "
                Dim adapter As New SqlDataAdapter(cSQL, conn)
                adapter.Fill(ds)
                Return ds.Tables(0)
            Catch ex As Exception
                Throw ex
            End Try


        End If

        Return DT



    End Function

#End Region
End Class
