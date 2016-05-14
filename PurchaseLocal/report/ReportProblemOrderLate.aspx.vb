Imports System.Data
Imports PurchaseLocalData
Imports System.Data.SqlClient

Partial Public Class ReportProblemOrderLate
    Inherits System.Web.UI.Page

#Region "Filed"
    Protected Friend _dtDetail As New DataTable
    Protected Friend _dtCountLate As New DataTable
#End Region

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            InitialControl()
        End If
    End Sub

    Protected Sub Prev_Click(ByVal sender As Object, ByVal e As EventArgs) Handles Prev.Click
        Try
            Dim newDate As DateTime = Utility.GetFirstDayOfMonth(CDate("1" & "/" & Session("Month") & "/" & Session("Year")))
            newDate = newDate.AddYears(-1)
            Session("Year") = Year(newDate)
            InitialControl()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Protected Sub btNext_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btNext.Click
        Try
            Dim newDate As DateTime = Utility.GetFirstDayOfMonth(CDate("1" & "/" & Session("Month") & "/" & Session("Year")))
            newDate = newDate.AddYears(+1)
            Session("Year") = Year(newDate)
            InitialControl()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Private Sub InitialControl()
        Dim clsPurchaseLocal As New clsPurchaseLocal(DBConnection.connection)
        _dtDetail = clsPurchaseLocal.GetCauseLate
        _dtCountLate = clsPurchaseLocal.SumCauseLate(Session("Year"))
        lblMode.Text = "List : " & Session("Year") & " Year"
    End Sub
End Class