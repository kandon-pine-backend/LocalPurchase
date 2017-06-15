Imports PINE.Utility.DataConvertion
Imports PINE.Utility.DataFormating
Imports PINE.DBUtil
Imports PurchaseLocalData

Public Class PurchaseGroupReport
    Inherits System.Web.UI.Page
    Private _dt As DataTable
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Dim issueDate As String = Request("DateBy")
            Dim YR As Integer = StringToInt(Request("RYear"))
            Dim catageory As String = Request("chkCat")
            Dim productId As String = Request("ProductID")
            Dim productName As String = Request("ProductName")

            ltYear.Text = YR
            ltPrint.Text = FDate(Now)

            Dim searchByCriteria As String = "WHERE YEAR(" & issueDate & ") = " & YR & " AND L1_ID IN (" & catageory & ") "
            If productId <> "" Then searchByCriteria &= " AND ProductID = '" & productId & "' "
            If productName <> "" And productName <> "%" Then searchByCriteria &= " AND ProductName LIKE '" & productName & "' "
            Dim clsReport As New clsReport(ConnectionManagement.DefaultConnection)

            Dim dt As DataTable = clsReport.GetReportDT_Level1(searchByCriteria, issueDate)
            FillDataToUI(dt)
        End If
    End Sub

#Region "Format U/I"
    Private Sub FillDataToUI(dt As DataTable)
        _dt = dt
        ltMN.Text = ""
        ltTotal.Text = ""
        For i As Integer = 1 To 12
            ltMN.Text &= "<th>" & MonthName(i, True) & " (%)</th>"
            ltTotal.Text &= "<td style='text-align:right'><strong>" & FNumber(NullToDouble(dt.Compute("SUM([" & i & "])", "")), 2, True, "") & "</<strong></td>"
        Next
        With repDetail
            .DataSource = dt
            .DataBind()
        End With
    End Sub
#End Region

#Region "Utility"
    Protected Function FMNumber(val) As String
        Return FNumber(NullToDouble(val), 2, True, "")
    End Function
#End Region

#Region "U/I Method"
    Protected Sub repDetail_ItemDataBound(sender As Object, e As RepeaterItemEventArgs) Handles repDetail.ItemDataBound
        If e.Item.ItemType = ListItemType.Item Or e.Item.ItemType = ListItemType.AlternatingItem Then
            Dim ltTotal As Literal = e.Item.FindControl("ltTotal")
            Dim dr As DataRow() = _dt.Select("L1_ID =" & NullToInteger(DataBinder.Eval(e.Item.DataItem, "L1_ID")), "")
            Dim total As Double = 0
            For i As Integer = 1 To 12
                If dr.Length > 0 Then
                    total += NullToDouble(dr(0)("" & i & ""))
                End If
            Next
            ltTotal.Text = FNumber(total, 2, True, "")
        End If
    End Sub

#End Region
End Class