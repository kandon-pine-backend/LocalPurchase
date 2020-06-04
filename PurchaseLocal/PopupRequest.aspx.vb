Imports PurchaseLocalData

Partial Public Class PopupRequest
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not IsPostBack Then
                repDetail.DataSource = New DataTable
                repDetail.DataBind()
                GetParameter()
                LoadPRNo()
            End If
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Private Sub GetParameter()
        Try
            hidMonth.value = Request("Month")
            hidYear.value = Request("Year")
            hidKPIDay.Value = Request("KPIDay")
            hidKPIStatus.Value = Request("KPIStatus")
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Private Sub LoadPRNo()
        Dim connection As New DBConnection
        Try
            Dim clsPR As New clsPurchaseLocal(DBConnection.connection)
            Dim dt As New DataTable
            Dim condition As String = String.Empty
            dt = clsPR.GetKPIPRNo(hidMonth.Value, hidYear.Value)

            condition = "KPIDays=" & hidKPIDay.Value
            Select Case hidKPIStatus.Value
                Case "ALL"
                    condition &= " "
                Case "Cancel"
                    condition &= " AND Status = 3 "
                Case "NotCancel"
                    condition &= " AND Status <> 3 "
                Case "ByKPI"
                    condition &= " AND Status <> 3 AND SpecialSpec  = 0 AND Status <> 3 AND SpecialSpec  = 0 "
                Case "KPIOK"
                    condition &= " AND Status <> 3 AND SpecialSpec  = 0 AND  TotalPR <= KPIDays "
                Case "Confirm"
                    condition &= " AND Status <> 3 AND SpecialSpec  = 1 "
                Case "NotKPI"
                    condition &= " AND ((Status <> 3   AND TotalPR > " & hidKPIDay.Value & " AND SpecialSpec  = 0) OR (SpecialSpec  = 1 AND Confirm > 0 AND Status <> 3 AND UpdateStock = 1))  "
                Case "Ship"
                    condition &= " AND Status <> 3 AND SpecialSpec  = 1 AND Delivery > " & hidMonth.Value & " AND UpdateStock = 0 "
                Case Else
                    condition &= " AND Status <> 3 AND Not (SpecialSpec  = 1 AND Delivery > " & hidMonth.Value & " AND UpdateStock = 0)  "
            End Select

            Dim dv As DataView = New DataView(dt, condition, "PRDate ASC ", DataViewRowState.CurrentRows)
            Dim dtConvert As DataTable = Utility.SelectDistinct(dv.ToTable, "PRNO")
            repDetail.DataSource = dtConvert
            repDetail.DataBind()
            lbItem.Text = "Item : " & dtConvert.Rows.Count
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Protected Sub repDetail_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.RepeaterItemEventArgs) Handles repDetail.ItemDataBound
        If e.Item.ItemType = ListItemType.Item Or e.Item.ItemType = ListItemType.AlternatingItem Then
            Dim PRDate As Label = e.Item.FindControl("PRDate")
            PRDate.Text = Utility.FDate(PRDate.Text)
            Dim PRNo As HyperLink = e.Item.FindControl("PRNo")
            'PRNo.NavigateUrl = "../WebPurchaseRequest/PRView.aspx?btMove=Find&cFind=" & PRNo.Text
            PRNo.ForeColor = Drawing.Color.Blue
            PRNo.Style.Add("cursor", "pointer")
            PRNo.Attributes.Add("onclick", "parent.location.href='../WebPurchaseRequest/PRView.aspx?btMove=Find&cFind=" & PRNo.Text & "'")
        End If
    End Sub
End Class