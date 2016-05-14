Imports System.Data.SqlClient
Public Class clsEmployeeDA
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
    Const SqlSelect As String = "SELECT * FROM  Employee "
    Public Function GetClass(ByVal searchCriteria As String) As List(Of clsEmployeeClass)
        Dim clsUtility As New clsUtility
        Dim cSQL As String = SqlSelect & " " & searchCriteria
        Dim DataRead As System.Data.SqlClient.SqlDataReader
        Dim listObj As New List(Of clsEmployeeClass)
        Dim obj As New Object
        Dim cmd As SqlCommand
        cmd = New SqlCommand(cSQL, _conn)
        If _conn.State = ConnectionState.Closed Then _conn.Open()
        DataRead = cmd.ExecuteReader()
        Try
            If DataRead.HasRows Then
                While DataRead.Read
                    listObj.Add( _
                           New clsEmployeeClass( _
                               clsUtility.NullToInteger(DataRead.Item("EmployeeID")), _
                               clsUtility.NullToString(DataRead.Item("FirstName")), _
                               clsUtility.NullToString(DataRead.Item("LastName")), _
                               clsUtility.NullToString(DataRead.Item("DivisionCode")), _
                               clsUtility.NullToInteger(DataRead.Item("CompanyID")), _
                               clsUtility.NullToString(DataRead.Item("EmployeeCode")), _
                               clsUtility.NullToString(DataRead.Item("TFirstName")), _
                               clsUtility.NullToString(DataRead.Item("TLastName")), _
                               clsUtility.NullToBoolean(DataRead.Item("Active")), _
                               clsUtility.NullToString(DataRead.Item("DisplayName")), _
                               clsUtility.NullToBoolean(DataRead.Item("Driver")), _
                               clsUtility.NullToBoolean(DataRead.Item("Trucker")), _
                               clsUtility.NullToBoolean(DataRead.Item("Service")) _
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
     
End Class
