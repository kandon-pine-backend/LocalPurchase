Imports PINE.Utility.DataConvertion
Imports PINE.Utility.DataFormating
Imports PINE.DBUtil
Imports PurchaseLocalData
Imports System.Web.Services
Imports System.Web.Script.Serialization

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

            Dim searchByCriteria As String = "WHERE YEAR(" & issueDate & ") = " & YR & " AND L1_ID IN (" & catageory & ") AND CancelPO = 0 "
            If productId <> "" Then searchByCriteria &= " AND ProductID = '" & productId & "' "
            If productName <> "" And productName <> "%" Then searchByCriteria &= " AND ProductName LIKE '" & productName & "' "
            Dim clsReport As New clsReport(ConnectionManagement.DefaultConnection)
            hidIssue.Value = issueDate
            hidYear.Value = YR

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
            ltMN.Text &= "<th>" & MonthName(i, True) & " </th>"
            ltTotal.Text &= "<td style='text-align:right'><strong>" & FNumber(NullToDouble(dt.Compute("SUM([" & i & "])", "")), 2, True, "") & "</<strong></td>"
        Next
        ltTotal.Text &= "<td style='text-align:right'><strong>" & FNumber(NullToDouble(dt.Compute("SUM(Total)", "")), 2, True, "") & "</<strong></td>"
        Dim dv As New DataView(dt, "", "Total DESC", DataViewRowState.CurrentRows)
        With repDetail
            .DataSource = dv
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
        'If e.Item.ItemType = ListItemType.Item Or e.Item.ItemType = ListItemType.AlternatingItem Then
        '    Dim ltTotal As Literal = e.Item.FindControl("ltTotal")
        '    Dim dr As DataRow() = _dt.Select("L1_ID =" & NullToInteger(DataBinder.Eval(e.Item.DataItem, "L1_ID")), "")
        '    Dim total As Double = 0
        '    For i As Integer = 1 To 12
        '        If dr.Length > 0 Then
        '            total += NullToDouble(dr(0)("" & i & ""))
        '        End If
        '    Next
        '    ltTotal.Text = FNumber(total, 2, True, "")
        'End If
    End Sub

#End Region
    <WebMethod()>
    Public Shared Function GetData(level1 As Integer, year As Integer, issueDate As String) As String
        Dim searchByCriteria As String = "WHERE YEAR(" & issueDate & ") = " & year & " AND L1.L1_ID = " & level1 & " AND CancelPO = 0  "
        Dim clsReport As New clsReport(ConnectionManagement.DefaultConnection)
        Dim dt As DataTable = clsReport.GetReportDT_Level2(searchByCriteria, issueDate)
        Dim serializer As New JavaScriptSerializer
        Dim rows As New List(Of Dictionary(Of String, Object))
        Dim row As Dictionary(Of String, Object)
        Dim dv As New DataView(dt, "", "Total DESC", DataViewRowState.CurrentRows)
        For Each drView As DataRowView In dv
            Dim dr As DataRow = drView.Row
            row = New Dictionary(Of String, Object)
            For Each col As DataColumn In dt.Columns
                row.Add(col.ColumnName, dr(col))
            Next
            rows.Add(row)
        Next
        Return serializer.Serialize(rows)
    End Function
    <WebMethod()>
    Public Shared Function GetDataLevel3(level1 As Integer, level2 As String, year As Integer, issueDate As String) As String
        Dim searchByCriteria As String = "WHERE YEAR(" & issueDate & ") = " & year & " AND L1.L1_ID = " & level1 & " AND L2.L2_ID = '" & level2 & "' AND CancelPO = 0  "
        Dim clsReport As New clsReport(ConnectionManagement.DefaultConnection)
        Dim dt As DataTable = clsReport.GetReportDT_Level3(searchByCriteria, issueDate)
        Dim serializer As New JavaScriptSerializer
        Dim rows As New List(Of Dictionary(Of String, Object))
        Dim row As Dictionary(Of String, Object)
        Dim dv As New DataView(dt, "", "Total DESC", DataViewRowState.CurrentRows)
        For Each drView As DataRowView In dv
            Dim dr As DataRow = drView.Row
            row = New Dictionary(Of String, Object)
            For Each col As DataColumn In dt.Columns
                row.Add(col.ColumnName, dr(col))
            Next
            rows.Add(row)
        Next
        Return serializer.Serialize(rows)
    End Function
End Class