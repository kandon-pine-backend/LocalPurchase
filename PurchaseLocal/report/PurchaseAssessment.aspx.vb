Imports System.Data
Imports PurchaseLocalData

Partial Public Class PurchaseAssessment
    Inherits System.Web.UI.Page

#Region "Filed"
    Private _Count As Integer = 0
    Private _Late As Integer = 0
    Protected Friend _TableAssessment As New DataTable
#End Region

#Region "InitialControl"
    Private Sub InitialControl(ByVal condition As String)
        Try
            Dim clsPurchaseLocal As New clsPurchaseLocal(DBConnection.connection)
            lblMode.Text = "( " & MonthName(Session("Month")) & " " & Session("Year") & " )"
            _TableAssessment = clsPurchaseLocal.GetReportAssessment(Session("Month"), Session("Year"), condition)
        Catch ex As Exception
            Throw ex
        End Try
    End Sub
#End Region

#Region "Web Control"

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not IsPostBack Then
                If Request("QMon") IsNot Nothing Then Session("Month") = Request("QMon")
                If Request("QMon") IsNot Nothing Then Session("Year") = Request("QYear")
                Select Case listKPI.SelectedValue
                    Case 0
                        InitialControl(String.Empty)
                    Case 1
                        InitialControl(" AND (SpecialSpec = 0 AND KPIDays >= datediff(DAY,RequestDate,isnull(DateArrive,getdate())) - dbo.CountSunday(RequestDate,isnull(DateArrive,getdate())) OR (SpecialSpec = 1 AND EstimateDep1 >= DateArrive )) ")
                    Case 2
                        InitialControl("AND ( SpecialSpec = 0 AND KPIDays < datediff(DAY,RequestDate,isnull(DateArrive,getdate())) - dbo.CountSunday(RequestDate,isnull(DateArrive,getdate()))OR (SpecialSpec = 1 AND isnull(EstimateDep1,getdate()) < isnull(DateArrive,getdate()) AND PO.PurchaseID IS NOT NULL  )) ")
                End Select
            End If
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Protected Sub Prev_Click(ByVal sender As Object, ByVal e As EventArgs) Handles Prev.Click
        Try
            Dim newDate As DateTime = Utility.GetFirstDayOfMonth(CDate("1" & "/" & Session("Month") & "/" & Session("Year")))
            newDate = newDate.AddMonths(-1)
            Session("Month") = Month(newDate)
            Session("Year") = Year(newDate)
            Select Case listKPI.SelectedValue
                Case 0
                    InitialControl(String.Empty)
                Case 1
                    InitialControl(" AND (SpecialSpec = 0 AND KPIDays >= datediff(DAY,RequestDate,isnull(DateArrive,getdate())) - dbo.CountSunday(RequestDate,isnull(DateArrive,getdate())) OR (SpecialSpec = 1 AND isnull(EstimateDep1,getdate()) >= isnull(DateArrive,getdate()))) ")
                Case 2
                    InitialControl("AND ( SpecialSpec = 0 AND KPIDays < datediff(DAY,RequestDate,isnull(DateArrive,getdate())) - dbo.CountSunday(RequestDate,isnull(DateArrive,getdate()))OR (SpecialSpec = 1 AND isnull(EstimateDep1,getdate()) < isnull(DateArrive,getdate()) AND PO.PurchaseID IS NOT NULL  )) ")
            End Select
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Protected Sub btNext_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btNext.Click
        Try
            Dim newDate As DateTime = Utility.GetFirstDayOfMonth(CDate("1" & "/" & Session("Month") & "/" & Session("Year")))
            newDate = newDate.AddMonths(+1)
            Session("Month") = Month(newDate)
            Session("Year") = Year(newDate)
            Select Case listKPI.SelectedValue
                Case 0
                    InitialControl(String.Empty)
                Case 1
                    InitialControl(" AND (SpecialSpec = 0 AND KPIDays >= datediff(DAY,RequestDate,isnull(DateArrive,getdate())) - dbo.CountSunday(RequestDate,isnull(DateArrive,getdate())) OR (SpecialSpec = 1 AND isnull(EstimateDep1,getdate()) >= isnull(DateArrive,getdate()))) ")
                Case 2
                    InitialControl("AND ( SpecialSpec = 0 AND KPIDays < datediff(DAY,RequestDate,isnull(DateArrive,getdate())) - dbo.CountSunday(RequestDate,isnull(DateArrive,getdate()))OR (SpecialSpec = 1 AND isnull(EstimateDep1,getdate()) < isnull(DateArrive,getdate()) AND PO.PurchaseID IS NOT NULL  )) ")
            End Select
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

#End Region

    Protected Sub btNote_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btNote.Click
        Try
            Response.Redirect("../PurchaseAssessOver.aspx")
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Protected Sub listKPI_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) Handles listKPI.SelectedIndexChanged
        Select Case listKPI.SelectedValue
            Case 0
                InitialControl(String.Empty)
            Case 1
                InitialControl(" AND (SpecialSpec = 0 AND KPIDays >= datediff(DAY,RequestDate,isnull(DateArrive,getdate())) - dbo.CountSunday(RequestDate,isnull(DateArrive,getdate())) OR (SpecialSpec = 1 AND isnull(EstimateDep1,getdate()) >= isnull(DateArrive,getdate()))) ")
            Case 2
                InitialControl("AND ( SpecialSpec = 0 AND KPIDays < datediff(DAY,RequestDate,isnull(DateArrive,getdate())) - dbo.CountSunday(RequestDate,isnull(DateArrive,getdate()))OR (SpecialSpec = 1 AND isnull(EstimateDep1,getdate()) < isnull(DateArrive,getdate()) AND PO.PurchaseID IS NOT NULL  )) ")
        End Select

    End Sub
End Class