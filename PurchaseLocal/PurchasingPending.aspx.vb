Imports PurchaseLocalData

Partial Public Class PurchasingPending
    Inherits System.Web.UI.Page

#Region "InitialControl"
    Private Sub InitialControl(ByVal groupDivision As Integer)
        Try
            Dim clsPurchaseLocal As New clsPurchaseLocal(DBConnection.connection)
            Dim condition As String = String.Empty
            Dim dt As New DataTable
            If String.IsNullOrEmpty(txtSupplier.Text) Then
                lblFormTime.Text = "( " & MonthName(Session("Month")) & " " & Session("Year") & " )"
            Else
                lblFormTime.Text = " ( Customer Name = " & txtSupplier.Text & " )"
                condition = " AND SupplierName LIKE '%" & txtSupplier.Text & "%' "
            End If

            If groupDivision = 0 Then
                'If InStr(Session("Division"), "IT") > 0 Or InStr(Session("Division"), "MM") > 0 Then
                condition = " AND CancelPO = 0 AND UpdateStock = 0 AND ApprovedStaus = 0 " & _
                "AND ((PD.Category = 'A' OR (PD.Category = 'T' AND DP.Amount > PD.PriceApprove)) " & _
                "OR P.GrandTotal > 20000) "
            ElseIf groupDivision = 1 Then
                'ElseIf Session("UserName").ToString = "Patthawadee Suanyim" Then
                condition = " AND CancelPO = 0 AND UpdateStock = 0 AND ApprovedStaus = 0 " & _
               "AND (PD.Category <> 'A' OR PD.Category IS NULL OR (PD.Category = 'T' AND DP.Amount <= PD.PriceApprove)) " & _
               "AND P.GrandTotal < 20000 "
                'End If
            ElseIf groupDivision = 2 Then
            condition = " AND CancelPO = 0 AND UpdateStock = 0 AND ApprovedStaus = 0 "
            End If
            dt = clsPurchaseLocal.GetPurchaseApproveOrderByMonth(condition)
            repeaterList.DataSource = dt
            repeaterList.DataBind()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub
#End Region

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not IsPostBack Then
                If Request("QMon") IsNot Nothing Then Session("Month") = Request("QMon")
                If Request("QMon") IsNot Nothing Then Session("Year") = Request("QYear")

                'Dim groupDivision As Integer = 0
                If InStr(Session("Division"), "IT") > 0 Or InStr(Session("Division"), "MM") > 0 Then
                    'groupDivision = 0
                    ddlRevision.SelectedValue = 0
                ElseIf Session("UserName").ToString = "Patthawadee Suanyim" Then
                    'groupDivision = 1
                    ddlRevision.SelectedValue = 1
                End If

                InitialControl(ddlRevision.SelectedValue)
            End If
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Protected Sub repeaterList_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.RepeaterItemEventArgs) Handles repeaterList.ItemDataBound
        Try
            Dim lblStatus As New Label
            Dim lblETD As New Label
            Dim lblETA As New Label
            Dim hidUpdateStock As New HiddenField
            Dim hidCancelPO As New HiddenField
            Dim hidUpdateCosting As New HiddenField
            Dim lblApprove As New Label
            Dim hidApprove As New HiddenField
            Dim btUpdate As New Button
            If e.Item.ItemType = ListItemType.Item Or e.Item.ItemType = ListItemType.AlternatingItem Then
                lblStatus = CType(e.Item.FindControl("lblStatus"), Label)
                hidUpdateStock = CType(e.Item.FindControl("hidUpdateStock"), HiddenField)
                hidCancelPO = CType(e.Item.FindControl("hidCancelPO"), HiddenField)
                hidUpdateCosting = CType(e.Item.FindControl("hidUpdateCosting"), HiddenField)
                btUpdate = CType(e.Item.FindControl("btUpdate"), Button)
                lblETD = CType(e.Item.FindControl("lblETD"), Label)
                lblETA = CType(e.Item.FindControl("lblETA"), Label)

                lblApprove = CType(e.Item.FindControl("lblApprove"), Label)
                hidApprove = CType(e.Item.FindControl("hidApprove"), HiddenField)

                Select Case hidApprove.Value
                    Case 0
                        lblApprove.ForeColor = Drawing.Color.CornflowerBlue
                        lblApprove.Text = "Purpose"
                    Case 1
                        lblApprove.ForeColor = Drawing.Color.Green
                        lblApprove.Text = "Approve"
                    Case 2
                        lblApprove.ForeColor = Drawing.Color.Orange
                        lblApprove.Text = "Need Correct"
                    Case 3
                        lblApprove.ForeColor = Drawing.Color.Red
                        lblApprove.Text = "Reject"
                End Select



                If CBool(hidUpdateStock.Value) Then
                    lblStatus.Text = "Yes"
                ElseIf CBool(hidCancelPO.Value) Then
                    lblStatus.ForeColor = Drawing.Color.Red
                    lblStatus.Text = "-Cancel-"
                    btUpdate.Visible = False
                Else
                    lblStatus.ForeColor = Drawing.Color.Red
                    lblStatus.Text = "No"
                    btUpdate.Visible = False
                End If
                If Not String.IsNullOrEmpty(lblETD.Text) Then lblETD.Text = CDate(lblETD.Text).ToString("dd MMM yyyy")
                If Not String.IsNullOrEmpty(lblETA.Text) Then lblETA.Text = CDate(lblETA.Text).ToString("dd MMM yyyy")
            End If
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Protected Sub ddlRevision_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) Handles ddlRevision.SelectedIndexChanged
        InitialControl(ddlRevision.SelectedValue)
    End Sub

    Protected Sub Prev_Click(ByVal sender As Object, ByVal e As EventArgs) Handles Prev.Click
        Try
            Dim newDate As DateTime = Utility.GetFirstDayOfMonth(CDate("1" & "/" & Session("Month") & "/" & Session("Year")))
            newDate = newDate.AddMonths(-1)
            Session("Month") = Month(newDate)
            Session("Year") = Year(newDate)
            InitialControl(ddlRevision.SelectedValue)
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
            InitialControl(ddlRevision.SelectedValue)
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Protected Sub btFind_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btFind.Click
        InitialControl(ddlRevision.SelectedValue)
    End Sub
End Class