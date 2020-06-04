Imports PurchaseLocalData
Public Class StatisticReport
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            If Utility.StringToDate(hidDate.Value) = Nothing Then
                hidDate.Value = Now
            End If

            Dim dt As DataTable = GetBL.GetReportAssessmentByDate(Utility.StringToDate(hidDate.Value))
            FillDataToUI(dt)
        End If
    End Sub

#Region "Format U/I"
    Private Sub FillDataToUI(dt As DataTable)
        Dim dDate As Date = Utility.StringToDate(hidDate.Value)
        lblMode.Text = "Year " & dDate.Year
        Dim dv As New DataView(dt, "", "KPIDays,Month", DataViewRowState.CurrentRows)
        Dim kpiday As Integer = -1
        ltReport.Text = ""
        For Each rowView As DataRowView In dv
            Dim row As DataRow = rowView.Row
            If kpiday <> Utility.NullToInteger(row("KPIDays")) Then
                kpiday = Utility.NullToInteger(row("KPIDays"))
                'Header
                ltReport.Text &= "<tr>
                                    <th colspan='13' class='CAPTION'>เพิ่มความสามารถในการควบคุมการจัดซื้ออะไหล่ภายใน " & kpiday & " วัน นับจากวันที่ได้รับใบขอซื้อ Q1,Q2,Q3,Q4 >= 90%</th>               
                                 </tr>
                                 <tr>
                                    <th>Month</th>"
                For i As Integer = 1 To 12
                    ltReport.Text &= "<th>" & MonthName(i, True) & "</th>"
                Next
                ltReport.Text &= "</tr>"

                'Detail
                Dim allPR As String = "<tr><td>ใบ PR ทั้งหมด</td>{0}</tr>"
                Dim allPRCancel As String = "<tr><td>ใบ ยกเลิก</td>{0}</tr>"
                Dim allPRSkip As String = "<tr><td>จำนวน PR ที่ไม่สามารถสรุปได้ภายในเดือน</td>{0}</tr>"
                Dim allPRTotal As String = "<tr><td>คงเหลือ</td>{0}</tr>"
                Dim allKPI As String = "<tr><td>จัดซื้ออะไหล่ภายใน " & kpiday & " วัน</td>{0}</tr>"
                Dim allKPIComfirm As String = "<tr><td>จัดซื้ออะไหล่เกิน " & kpiday & " วันแต่เป็นวันที่ confirm กับ Supplier</td>{0}</tr>"
                Dim allKPIError As String = "<tr><td>ไม่สามารถทำได้ตาม KPI</td>{0}</tr>"
                Dim allKPIM As String = "<tr><td>KPI/Month (%)</td>{0}</tr>"

                Dim allPRDetail As String = ""
                Dim allRPCancelDetail As String = ""
                Dim allPRSkipDetail As String = ""
                Dim allPRTotalDetail As String = ""
                Dim allKPIDetail As String = ""
                Dim allKPIComfirmDetail As String = ""
                Dim allKPIErrorDetail As String = ""
                Dim allKPIMDetail As String = ""

                Dim sizes(8, 11) As Double
                For i As Integer = 1 To 12
                    sizes(0, i - 1) = New DataView(dt, "Month=" & i & " AND KPIDays = " & kpiday, "PRNo", DataViewRowState.CurrentRows).ToTable(True, "PRNo").Rows.Count
                    sizes(1, i - 1) = New DataView(dt, "Month=" & i & " AND KPIDays = " & kpiday & " AND Status = 3", "PRNo", DataViewRowState.CurrentRows).ToTable(True, "PRNo").Rows.Count
                    sizes(2, i - 1) = New DataView(dt, "Month=" & i & " AND KPIDays = " & kpiday & " AND Delivery > " & i & " AND SpecialSpec  = 1 AND Status <> 3 AND UpdateStock = 0 ", "PRNo", DataViewRowState.CurrentRows).ToTable(True, "PRNo").Rows.Count
                    sizes(3, i - 1) = sizes(0, i - 1) - sizes(1, i - 1) - sizes(2, i - 1)
                    sizes(4, i - 1) = New DataView(dt, "Month=" & i & " AND KPIDays = " & kpiday & " AND Status <> 3 AND SpecialSpec  = 0 ", "PRNo", DataViewRowState.CurrentRows).ToTable(True, "PRNo").Rows.Count
                    sizes(5, i - 1) = New DataView(dt, "Month=" & i & " AND KPIDays = " & kpiday & " AND Status <> 3 AND SpecialSpec  = 1 ", "PRNo", DataViewRowState.CurrentRows).ToTable(True, "PRNo").Rows.Count
                    'sizes(6, i - 1) = New DataView(dt, "Month=" & i & " AND KPIDays = " & kpiday & " AND ((Status <> 3   AND TotalPR > " & kpiday & " AND SpecialSpec  = 0) OR (SpecialSpec  = 1 AND Confirm > 0 AND Status <> 3 AND Delivery <= " & i & " ))", "PRNo", DataViewRowState.CurrentRows).ToTable(True, "PRNo").Rows.Count
                    sizes(6, i - 1) = New DataView(dt, "Month=" & i & "AND KPIDays = " & kpiday & " AND ((Status <> 3   AND TotalPR > " & kpiday & " AND SpecialSpec  = 0) OR (SpecialSpec  = 1 AND Confirm > 0 AND Status <> 3 AND UpdateStock = 1))", "PRNo", DataViewRowState.CurrentRows).ToTable(True, "PRNo").Rows.Count
                    sizes(7, i - 1) = IIf(sizes(6, i - 1) = 0 And sizes(3, i - 1) = 0, 0, 1 - Utility.Devide(sizes(6, i - 1), sizes(3, i - 1))) 'IIf(Utility.Devide(sizes(6, i - 1), sizes(3, i - 1)) <> 0, 1 - Utility.Devide(sizes(6, i - 1), sizes(3, i - 1)), 0)


                    allPRDetail &= "<td style='text-align:center'><a onclick='popup_request(" & i & "," & dDate.Year & "," & kpiday & ",""All"")'>" & sizes(0, i - 1) & "</a></td>"
                    allRPCancelDetail &= "<td style='text-align:center'><a onclick='popup_request(" & i & "," & dDate.Year & "," & kpiday & ",""Cancel"")'>" & sizes(1, i - 1) & "</a></td>"
                    allPRSkipDetail &= "<td style='text-align:center'><a onclick='popup_request(" & i & "," & dDate.Year & "," & kpiday & ",""Ship"")'>" & sizes(2, i - 1) & "</a></td>"
                    'allPRTotalDetail &= "<td style='text-align:center'>" & sizes(3, i - 1) & "</td>"
                    allPRTotalDetail &= "<td style='text-align:center'><a onclick='popup_request(" & i & "," & dDate.Year & "," & kpiday & ",""Total"")'>" & sizes(3, i - 1) & "</td>"
                    allKPIDetail &= "<td style='text-align:center'><a onclick='popup_request(" & i & "," & dDate.Year & "," & kpiday & ",""ByKPI"")'>" & sizes(4, i - 1) & "</a></td>"
                    allKPIComfirmDetail &= "<td style='text-align:center'><a onclick='popup_request(" & i & "," & dDate.Year & "," & kpiday & ",""Confirm"")'>" & sizes(5, i - 1) & "</a></td>"
                    allKPIErrorDetail &= "<td style='text-align:center'><a onclick='popup_request(" & i & "," & dDate.Year & "," & kpiday & ",""NotKPI"")'>" & sizes(6, i - 1) & "</a></td>"
                    allKPIMDetail &= "<td style='text-align:center'>" & IIf(sizes(7, i - 1) <> 0, Utility.FNumber(sizes(7, i - 1) * 100, 0, True, "") & "%", 0) & "</td>"
                Next

                allPR = String.Format(allPR, allPRDetail)
                allPRCancel = String.Format(allPRCancel, allRPCancelDetail)
                allPRSkip = String.Format(allPRSkip, allPRSkipDetail)
                allPRTotal = String.Format(allPRTotal, allPRTotalDetail)
                allKPI = String.Format(allKPI, allKPIDetail)
                allKPIComfirm = String.Format(allKPIComfirm, allKPIComfirmDetail)
                allKPIError = String.Format(allKPIError, allKPIErrorDetail)
                allKPIM = String.Format(allKPIM, allKPIMDetail)

                ltReport.Text &= "<tr>" &
                                    allPR &
                                    allPRCancel &
                                    allPRSkip &
                                    allPRTotal &
                                    allKPI &
                                    allKPIComfirm &
                                    allKPIError &
                                    allKPIM &
                                 "</tr>"
                ltReport.Text &= "<tr>
                                 <td>KPI/Quarter (%)</td>"
                For i As Integer = 1 To 12 Step 3
                    Dim quarter As Double = 0
                    For j = i To i + 2
                        quarter += sizes(7, j - 1)
                    Next
                    ltReport.Text &= "<td colspan='3' style='text-align:center'B>" & IIf(quarter <> 0, Utility.FNumber(Utility.Devide(quarter, 3) * 100, 0, True, "") & "%", "") & "</td>"
                Next
                ltReport.Text &= "<tr>"
            End If
        Next

    End Sub

#End Region

#Region "Data Management"

    Public Function GetBL() As clsPurchaseLocal
        Static BL As clsPurchaseLocal
        If BL Is Nothing Then
            BL = New clsPurchaseLocal(DBConnection.connection)
        End If
        Return BL
    End Function

#End Region

#Region "U/I Method"
    Protected Sub Prev_Click(sender As Object, e As EventArgs) Handles Prev.Click
        Dim dDate As Date = Utility.StringToDate(hidDate.Value)
        dDate = dDate.AddYears(-1)
        hidDate.Value = dDate
        Dim dt As DataTable = GetBL.GetReportAssessmentByDate(dDate)
        FillDataToUI(dt)
    End Sub

    Protected Sub btNext_Click(sender As Object, e As EventArgs) Handles btNext.Click
        Dim dDate As Date = Utility.StringToDate(hidDate.Value)
        dDate = dDate.AddYears(1)
        hidDate.Value = dDate
        Dim dt As DataTable = GetBL.GetReportAssessmentByDate(dDate)
        FillDataToUI(dt)
    End Sub
#End Region

End Class