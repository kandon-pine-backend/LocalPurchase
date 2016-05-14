Imports System.Data.SqlClient
Public Class clsEmployeeBL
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
    Private DA As clsEmployeeDA


#End Region
    Public Sub New(ByVal Connection As SqlConnection)
        _conn = Connection
        DA = New clsEmployeeDA(Connection)
    End Sub

    Public Function GetClass(ByVal _Where As String) As List(Of clsEmployeeClass)
        Dim listObj As List(Of clsEmployeeClass) = DA.GetClass(_Where)
        Return listObj
    End Function
    Public Shared Function SplitUserName(ByVal _UserName As Object) As String()
        Dim Output(1) As String
        If _UserName IsNot Nothing Then
            Dim _U As String = _UserName.ToString()
            Output = _U.Split(" ")
        End If
        Return Output
    End Function
End Class
