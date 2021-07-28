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
            Dim dDate As Date = Utility.StringToDate(hidDate.Value)
            lblMode.Text = "( " & MonthName(dDate.Month) & " " & dDate.Year & " )"
            _TableAssessment = clsPurchaseLocal.GetReportAssessment(dDate.Month, dDate.Year, condition)
            FillDataToUI(_TableAssessment)
        Catch ex As Exception
            Throw ex
        End Try
    End Sub
#End Region

#Region "Web Control"

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not IsPostBack Then
                'If Request("QMon") IsNot Nothing Then Session("Month") = Request("QMon")
                'If Request("QMon") IsNot Nothing Then Session("Year") = Request("QYear")
                hidDate.Value = Utility.FDate(DateTime.Now)  '"1 May 2020" 'Now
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
            Dim dDate As Date = Utility.StringToDate(hidDate.Value)
            dDate = dDate.AddMonths(-1)
            hidDate.Value = dDate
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
            Dim dDate As Date = Utility.StringToDate(hidDate.Value)
            dDate = dDate.AddMonths(1)
            hidDate.Value = dDate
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

#Region "Format U/I"

    Private Sub FillDataToUI(dt As DataTable)
        Dim dv As New DataView(dt, "SpecialSpec = 0", "KPIDays,RequestDate ,PRNO", DataViewRowState.CurrentRows)
        Dim kpiday As Integer = -1
        ltReport.Text = ""
        For Each rowView As DataRowView In dv
            Dim row As DataRow = rowView.Row
            If kpiday <> Utility.NullToInteger(row("KPIDays")) Then
                kpiday = Utility.NullToInteger(row("KPIDays"))
                'Header
                ltReport.Text &= "<tr>
                                    <th colspan='13' class='CAPTION'>Record PR For Spare part<br /> (Ordering within " & kpiday & " days)</th>               
                                 </tr>
                                 <tr>
                                    <th>PRDate</th>
                                    <th>P/R No.</th>
                                    <th>Request By</th>
                                    <th>Purpose</th>
                                    <th>Acknowledge.</th>
                                    <th>Acknowledge <br/>Date</th>
                                    <th>Time for<br/>Acknowledge</th>
                                    <th>Approve</th> 
                                    <th>Approve <br/>Date</th>
                                    <th>Time for <br/>Clear Space</th>
                                    <th>KPI</th>
                                    <th>Cause Late</th>
                                 </tr>"
                Dim prno As String = ""
                Dim drRow As DataRow() = dt.Select("KPIDays = " & kpiday & " AND SpecialSpec = 0", "RequestDate ,PRNO")
                For Each dr As DataRow In drRow
                    If prno <> Utility.NullToString(dr("PRNo")) Then
                        prno = Utility.NullToString(dr("PRNo"))
                        ltReport.Text &= "<tr onclick='showLayer(A" & prno.Replace("-", "") & ")';>
                                            <td>" & Utility.FMDate(Utility.NullToDateTime(dr("RequestDate"))) & "</td>
                                            <td><a href='../../WebPurchaseRequest/PRView.aspx?btMove=Find&cFind=" & prno & "'>" & prno & "</a></td>
                                            <td>" & Utility.NullToString(dr("RequestBy")) & "</td>
                                            <td>" & Utility.NullToString(dr("Purpose")) & "</td>
                                            <td>" & Utility.NullToString(dr("AcknowledgeBy")) & "</td>
                                            <td>" & Utility.FMDate(Utility.NullToDateTime(dr("AcknowledgeDate"))) & "</td>
                                            <td>" & Utility.FNumber(Utility.NullToInteger(dr("TimingAck")), 2, True, "") & "</td>
                                            <td>" & Utility.NullToString(dr("ApprovedBy")) & "</td>
                                            <td>" & Utility.FMDate(Utility.NullToDateTime(dr("ApprovedDate"))) & "</td>
                                            <td>" & Utility.FNumber(Utility.NullToInteger(dr("ClearSpec")), 2, True, "") & "</td>
                                            <td>" & IIf(Utility.NullToInteger(dr("TotalDateReceive")) > kpiday, "<img src='../images/icCheck_No.gif' />", "<img src='../images/icCheck_Approve.gif' />") & "</td>
                                            <td>" & Utility.NullToString(dr("CauseName")) & "</td>
                                          </tr>
                                          <tr style='position: absolute; visibility: hidden;' id='A" & prno.Replace("-", "") & "'>
                                             <td colspan='12'>
                                                <table>
                                                    <tr>
                                                      <th>P/O Date</th>
                                                      <th>P/O No.</th>
                                                      <th>Supplier</th>
                                                      <th>Date of Delivery</th>
                                                      <th>W/H PC <br/> Receive</th>
                                                      <th>Total date after <br/> receive P/R.</th>
                                                      <th>Cause Late</th>                                                      
                                                    </tr>"
                        Dim rows As DataRow() = dt.Select("PRNo='" & prno & "' AND KPIDays=" & kpiday & " AND SpecialSpec= 0 ", "PurchaseID")
                        Dim purchasdId As Integer = 0
                        For Each r As DataRow In rows
                            If purchasdId <> Utility.NullToInteger(r("PurchaseID")) Then
                                purchasdId = Utility.NullToInteger(r("PurchaseID"))
                                ltReport.Text &= "<tr>
                                                <td>" & Utility.FMDate(Utility.NullToDateTime(r("DateOrder"))) & "</td>
                                                <td><a href='../PurchasingView.aspx?btMove=Find&cFind=" & purchasdId & "'>" & purchasdId & "</a></td>
                                                <td><a href='../../Entry/SupplierView.asp?btMove=Find&cFind=" & Utility.NullToString(r("SupplierID")) & "'>" & Utility.NullToString(r("SupplierName")) & "</a></td>
                                                <td>" & Utility.FMDate(Utility.NullToDateTime(r("ETD"))) & "</td>
                                                <td>" & Utility.FMDate(Utility.NullToDateTime(r("DateArrive"))) & "</td>
                                                <td>" & Utility.NullToInteger(r("TotalDateReceive")) & "</td>
                                                <td></td>
                                              </tr>"
                            End If
                        Next
                        ltReport.Text &= "</table>
                                             </td>
                                          </tr>"
                    End If
                Next
            End If
        Next
        '------------- Confirm ------------------
        dv = New DataView(dt, "SpecialSpec = 1", "KPIDays,RequestDate ,PRNO", DataViewRowState.CurrentRows)
        'Header
        ltReport.Text &= "<tr>
                            <th colspan='13' class='CAPTION'>Record PR For Confirm Supplier<br /> (Ordering on time as negotiate with supplier)</th>               
                            </tr>
                            <tr>
                            <th>PRDate</th>
                            <th>P/R No.</th>
                            <th>Request By</th>
                            <th>Purpose</th>
                            <th>Acknowledge.</th>
                            <th>Acknowledge <br/>Date</th>
                            <th>Time for<br/>Acknowledge</th>
                            <th>Approve</th> 
                            <th>Approve <br/>Date</th>
                            <th>Time for <br/>Clear Space</th>
                            <th>KPI</th>
                            <th>Cause Late</th>
                         </tr>"
        Dim _prno As String = ""
        Dim _drRow As DataRow() = dt.Select("SpecialSpec = 1", "RequestDate ,PRNO")
        For Each dr As DataRow In _drRow
            If _prno <> Utility.NullToString(dr("PRNo")) Then
                _prno = Utility.NullToString(dr("PRNo"))
                ltReport.Text &= "<tr onclick='showLayer(A" & _prno.Replace("-", "") & ")';>
                                            <td>" & Utility.FMDate(Utility.NullToDateTime(dr("RequestDate"))) & "</td>
                                            <td><a href='../../WebPurchaseRequest/PRView.aspx?btMove=Find&cFind=" & _prno & "'>" & _prno & "</a></td>
                                            <td>" & Utility.NullToString(dr("RequestBy")) & "</td>
                                            <td>" & Utility.NullToString(dr("Purpose")) & "</td>
                                            <td>" & Utility.NullToString(dr("AcknowledgeBy")) & "</td>
                                            <td>" & Utility.FMDate(Utility.NullToDateTime(dr("AcknowledgeDate"))) & "</td>
                                            <td>" & Utility.FNumber(Utility.NullToInteger(dr("TimingAck")), 2, True, "") & "</td>
                                            <td>" & Utility.NullToString(dr("ApprovedBy")) & "</td>
                                            <td>" & Utility.FMDate(Utility.NullToDateTime(dr("ApprovedDate"))) & "</td>
                                            <td>" & Utility.FNumber(Utility.NullToInteger(dr("ClearSpec")), 2, True, "") & "</td>
                                            <td>" & IIf(Utility.NullToInteger(dr("TotalDateReceive")) > kpiday, "<img src='../images/icCheck_No.gif' />", "<img src='../images/icCheck_Approve.gif' />") & "</td>
                                            <td>" & Utility.NullToString(dr("CauseName")) & "</td>
                                          </tr>
                                          <tr style='position: absolute; visibility: hidden;' id='A" & _prno.Replace("-", "") & "'>
                                             <td colspan='12'>
                                                <table>
                                                    <tr>
                                                      <th>P/O Date</th>
                                                      <th>P/O No.</th>
                                                      <th>Supplier</th>
                                                      <th>Date of Delivery</th>
                                                      <th>W/H PC <br/> Receive</th>
                                                      <th>Total date after <br/> receive P/R.</th>                                                      
                                                    </tr>"
                Dim rows As DataRow() = dt.Select("PRNo='" & _prno & "' AND SpecialSpec= 1 ", "PurchaseID")
                Dim purchasdId As Integer = 0
                For Each r As DataRow In rows
                    If purchasdId <> Utility.NullToInteger(r("PurchaseID")) Then
                        purchasdId = Utility.NullToInteger(r("PurchaseID"))
                        ltReport.Text &= "<tr>
                                                <td>" & Utility.FMDate(Utility.NullToDateTime(r("DateOrder"))) & "</td>
                                                <td><a href='../PurchasingView.aspx?btMove=Find&cFind=" & purchasdId & "'>" & purchasdId & "</a></td>
                                                <td><a href='../../Entry/SupplierView.asp?btMove=Find&cFind=" & Utility.NullToString(r("SupplierID")) & "'>" & Utility.NullToString(r("SupplierName")) & "</a></td>
                                                <td>" & Utility.FMDate(Utility.NullToDateTime(r("ETD"))) & "</td>
                                                <td>" & Utility.FMDate(Utility.NullToDateTime(r("DateArrive"))) & "</td>
                                                <td>" & Utility.NullToInteger(r("TotalDateReceive")) & "</td>
                                              </tr>"
                    End If
                Next
                ltReport.Text &= "</table>
                                             </td>
                                          </tr>"
            End If
        Next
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