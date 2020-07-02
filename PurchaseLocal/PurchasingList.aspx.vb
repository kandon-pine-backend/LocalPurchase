Imports PurchaseLocalData

Partial Public Class PurchasingList
    Inherits System.Web.UI.Page

#Region "InitialControl"
    Private Sub InitialControl(ByVal showAll As Boolean)
        Try
            Dim clsPurchaseLocal As New clsPurchaseLocal(DBConnection.connection)
            Dim condition As String = String.Empty
            Dim dt As New DataTable
            If String.IsNullOrEmpty(txtSupplier.Text) Then
                lblFormTime.Text = "( " & MonthName(Session("Month")) & " " & Session("Year") & " )"
            Else
                lblFormTime.Text = " ( Customer Name = " & txtSupplier.Text & " )"
                condition = " AND SupplierName LIKE '%" & txtSupplier.Text & "%'"
            End If

            If chkMy.Checked And chkMy.Visible Then
                condition = " AND P.PurchaseOfficer = '" & Session("UserName") & "'"
            End If

            dt = clsPurchaseLocal.GetPurchaseOrderByMonth(Session("Month"), Session("Year"), condition, showAll)
            repeaterList.DataSource = Utility.SelectDistinct(dt, "NewKey")
            repeaterList.DataBind()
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

                'If (InStr(Session("Division"), "PL") > 0 Or InStr(Session("Division"), "PC") > 0) And Session("UserName") <> "Patthawadee Suanyim" Then
                '    chkMy.Visible = True
                'Else
                chkMy.Visible = False
                'End If

                InitialControl(ddlRevision.SelectedValue)

                'Use for web iot
                'If Session("UserName") Is Nothing OrElse Session("UserName") = "None User" Then
                '    Response.Redirect("Default.aspx")
                'End If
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
            Dim hidApproveByDivision As New HiddenField
            If e.Item.ItemType = ListItemType.Item Or e.Item.ItemType = ListItemType.AlternatingItem Then
                lblStatus = CType(e.Item.FindControl("lblStatus"), Label)
                hidUpdateStock = CType(e.Item.FindControl("hidUpdateStock"), HiddenField)
                hidCancelPO = CType(e.Item.FindControl("hidCancelPO"), HiddenField)
                hidUpdateCosting = CType(e.Item.FindControl("hidUpdateCosting"), HiddenField)
                btUpdate = CType(e.Item.FindControl("btUpdate"), Button)
                lblETD = CType(e.Item.FindControl("lblETD"), Label)
                lblETA = CType(e.Item.FindControl("lblETA"), Label)
                hidApproveByDivision = CType(e.Item.FindControl("hidApproveByDivision"), HiddenField)
                lblApprove = CType(e.Item.FindControl("lblApprove"), Label)
                hidApprove = CType(e.Item.FindControl("hidApprove"), HiddenField)

                Select Case hidApprove.Value
                    Case 0
                        lblApprove.ForeColor = Drawing.Color.CornflowerBlue
                        lblApprove.Text = "Purpose [ " & hidApproveByDivision.Value & " ] "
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

    Protected Sub btAdd_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btAdd.Click
        Response.Redirect("PurchasingEntry.aspx?btMode=Add&POID=0")
    End Sub

    Protected Sub btAddFromPR_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btAddFromPR.Click
        Try
            Response.Redirect("PurchasingSelectPR.aspx?btMode=Add from P/R")
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Protected Sub ddlRevision_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) Handles ddlRevision.SelectedIndexChanged
        InitialControl(ddlRevision.SelectedValue)
    End Sub

    Protected Sub btFind_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btFind.Click
        InitialControl(ddlRevision.SelectedValue)
    End Sub

    Protected Sub chkMy_CheckedChanged(sender As Object, e As EventArgs) Handles chkMy.CheckedChanged
        InitialControl(ddlRevision.SelectedValue)
    End Sub

    Protected Sub btSort_Click(sender As Object, e As EventArgs) Handles btSort.Click
        Try
            Select Case hidSortBy.Value
                Case "DESC"
                    hidSortBy.Value = "ASC"
                Case Else
                    hidSortBy.Value = "DESC"
            End Select

            Dim clsPurchaseLocal As New clsPurchaseLocal(DBConnection.connection)
            Dim condition As String = String.Empty
            Dim dt As New DataTable
            If String.IsNullOrEmpty(txtSupplier.Text) Then
                lblFormTime.Text = "( " & MonthName(Session("Month")) & " " & Session("Year") & " )"
            Else
                lblFormTime.Text = " ( Customer Name = " & txtSupplier.Text & " )"
                condition = " AND SupplierName LIKE '%" & txtSupplier.Text & "%'"
            End If

            If chkMy.Checked And chkMy.Visible Then
                condition = " AND P.PurchaseOfficer = '" & Session("UserName") & "'"
            End If

            Dim sort As String = " Order By PurchaseID " & hidSortBy.Value

            dt = clsPurchaseLocal.GetPurchaseOrderByMonth(Session("Month"), Session("Year"), condition, ddlRevision.SelectedValue, sort)
            repeaterList.DataSource = Utility.SelectDistinct(dt, "NewKey")
            repeaterList.DataBind()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Protected Sub btsortUser_Click(sender As Object, e As EventArgs) Handles btsortUser.Click
        Try
            Select Case hidSortBy.Value
                Case "DESC"
                    hidSortBy.Value = "ASC"
                Case Else
                    hidSortBy.Value = "DESC"
            End Select

            Dim clsPurchaseLocal As New clsPurchaseLocal(DBConnection.connection)
            Dim condition As String = String.Empty
            Dim dt As New DataTable
            If String.IsNullOrEmpty(txtSupplier.Text) Then
                lblFormTime.Text = "( " & MonthName(Session("Month")) & " " & Session("Year") & " )"
            Else
                lblFormTime.Text = " ( Customer Name = " & txtSupplier.Text & " )"
                condition = " AND SupplierName LIKE '%" & txtSupplier.Text & "%'"
            End If

            If chkMy.Checked And chkMy.Visible Then
                condition = " AND P.PurchaseOfficer = '" & Session("UserName") & "'"
            End If

            Dim sort As String = " Order By TEMP.PurchaseOfficer " & hidSortBy.Value

            dt = clsPurchaseLocal.GetPurchaseOrderByMonth(Session("Month"), Session("Year"), condition, ddlRevision.SelectedValue, sort)
            repeaterList.DataSource = Utility.SelectDistinct(dt, "NewKey")
            repeaterList.DataBind()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

#End Region

End Class