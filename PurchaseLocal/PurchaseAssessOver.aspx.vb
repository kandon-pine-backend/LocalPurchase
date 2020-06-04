Imports System.Data
Imports PurchaseLocalData
Imports System.Data.SqlClient

Partial Public Class PurchaseAssessOver
    Inherits System.Web.UI.Page

#Region "Filed"
    Private _Count As Integer = 0
    Private _Late As Integer = 0
#End Region

#Region "Function"

    Private Sub InitialControl()
        Try
            Dim clsPurchaseLocal As New clsPurchaseLocal(DBConnection.connection)
            Dim dt As New DataTable

            Dim condition As String = String.Empty
            condition = " AND datediff(DAY, RequestDate, isnull(DateArrive, getdate())) - dbo.CountSunday(RequestDate, isnull(DateArrive, getdate())) > 5 " &
                         "AND SpecialSpec = 0 " &
                         "AND KPIDays = 5 "

            If InStr(Session("Division"), "PL") > 0 Or InStr(Session("Division"), "PC") > 0 Then
                condition &= " AND ( AcknowledgeBy = '" & Session("UserName") & "' Or AcknowledgeBy IS NULL) "
            End If

            Dim dDate As Date = Utility.StringToDate(hidDate.Value)

            'dt = clsPurchaseLocal.GetReportAssessment(Session("Month"), Session("Year"), condition)
            dt = clsPurchaseLocal.GetReportAssessment(dDate.Month, dDate.Year, condition)
            OrderingWith3Days.DataSource = Utility.SelectDistinct(dt, "PRNO")
            OrderingWith3Days.DataBind()

            condition = " AND datediff(DAY, RequestDate, isnull(DateArrive, getdate())) - dbo.CountSunday(RequestDate, isnull(DateArrive, getdate())) > 7 " & _
                        "AND SpecialSpec = 0 " & _
                        "AND KPIDays = 7 "
            If InStr(Session("Division"), "PL") > 0 Or InStr(Session("Division"), "PC") > 0 Then
                condition &= " AND ( AcknowledgeBy = '" & Session("UserName") & "' Or AcknowledgeBy IS NULL) "
            End If
            dt = clsPurchaseLocal.GetReportAssessment(dDate.Month, dDate.Year, condition)
            OrderingWith7Days.DataSource = Utility.SelectDistinct(dt, "PRNO")
            OrderingWith7Days.DataBind()

            '" AND isnull(DateArrive, getdate()) > isnull(EstimateDep1, getdate()) " & _
            condition = " AND isnull(DateArrive,getdate()) > EstimateDep1" & _
                       " AND SpecialSpec = 1 "
            If InStr(Session("Division"), "PL") > 0 Or InStr(Session("Division"), "PC") > 0 Then
                condition &= " AND (AcknowledgeBy = '" & Session("UserName") & "' Or AcknowledgeBy IS NULL) "
            End If
            dt = clsPurchaseLocal.GetReportAssessment(dDate.Month, dDate.Year, condition)
            OrderingComfirmSupplier.DataSource = Utility.SelectDistinct(dt, "PRNO")
            OrderingComfirmSupplier.DataBind()
            lblMode.Text = "( " & MonthName(dDate.Month) & " " & dDate.Year & " )"
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

#End Region

#Region "Get Value GridLineProdcut"

    Private Function GetValueCauseDetail() As DataTable
        Try
            Dim dt As New DataTable
            dt.Columns.Add("PRNO", GetType(String))
            dt.Columns.Add("RID", GetType(Integer))
            dt.Columns.Add("PurchaseID", GetType(Integer))
            dt.Columns.Add("causeID", GetType(Integer))

            For Each item As RepeaterItem In OrderingWith3Days.Items
                Dim row As DataRow = dt.NewRow
                'If CType(item.FindControl("listCauseLate"), DropDownList).SelectedValue > 0 Then
                row("PRNO") = CType(item.FindControl("hidPRNO"), HiddenField).Value
                'row("RID") = CType(item.FindControl("hidRID"), HiddenField).Value
                'row("PurchaseID") = CType(item.FindControl("hidPOID"), HiddenField).Value
                row("causeID") = CType(item.FindControl("listCauseLate"), DropDownList).SelectedValue
                dt.Rows.Add(row)
                'End If
            Next

            For Each item As RepeaterItem In OrderingWith7Days.Items
                Dim row As DataRow = dt.NewRow
                'If CType(item.FindControl("listCauseLate"), DropDownList).SelectedValue > 0 Then
                row("PRNO") = CType(item.FindControl("hidPRNO"), HiddenField).Value
                'row("RID") = CType(item.FindControl("hidRID"), HiddenField).Value
                'row("PurchaseID") = CType(item.FindControl("hidPOID"), HiddenField).Value
                row("causeID") = CType(item.FindControl("listCauseLate"), DropDownList).SelectedValue
                dt.Rows.Add(row)
                'End If
            Next

            For Each item As RepeaterItem In OrderingComfirmSupplier.Items
                Dim row As DataRow = dt.NewRow
                'If CType(item.FindControl("listCauseLate"), DropDownList).SelectedValue > 0 Then
                row("PRNO") = CType(item.FindControl("hidPRNO"), HiddenField).Value
                'row("RID") = CType(item.FindControl("hidRID"), HiddenField).Value
                'row("PurchaseID") = CType(item.FindControl("hidPOID"), HiddenField).Value
                row("causeID") = CType(item.FindControl("listCauseLate"), DropDownList).SelectedValue
                dt.Rows.Add(row)
                'End If
            Next

            Return dt
        Catch ex As Exception
            Throw ex
        End Try
    End Function

#End Region

#Region "Web Control"

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not IsPostBack Then
                If Request("QMon") IsNot Nothing Then Session("Month") = Request("QMon")
                If Request("QMon") IsNot Nothing Then Session("Year") = Request("QYear")
                hidDate.Value = Now
                InitialControl()
            End If
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Protected Sub btSave_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btSave.Click
        Dim conn As SqlConnection = DBConnection.connection
        conn.Open()
        Dim transaction As SqlTransaction = conn.BeginTransaction()
        Try
            Dim clsPurchaseLocal As New clsPurchaseLocal(conn, transaction)
            Dim dt As New DataTable
            dt = GetValueCauseDetail()
            For Each row As DataRow In dt.Rows
                clsPurchaseLocal.UpdatePurchaseRequestDetail(row("PRNO"), row("CauseID"))
            Next

            transaction.Commit()
        Catch ex As Exception
            transaction.Rollback()
            Throw ex
        Finally
            conn.Close()
            Response.Redirect("report/PurchaseAssessment.aspx")
        End Try
    End Sub

    Protected Sub btPrev_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btPrev.Click
        Try
            Dim newDate As DateTime = Utility.GetFirstDayOfMonth(CDate("1" & "/" & Session("Month") & "/" & Session("Year")))
            newDate = newDate.AddMonths(-1)
            Session("Month") = Month(newDate)
            Session("Year") = Year(newDate)

            Dim dDate As Date = Utility.StringToDate(hidDate.Value)
            dDate = dDate.AddMonths(-1)
            hidDate.Value = dDate
            InitialControl()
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
            InitialControl()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Protected Sub OrderingWith3Days_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.RepeaterItemEventArgs) Handles OrderingWith3Days.ItemDataBound
        Try
            Dim hidCauseID As New HiddenField
            Dim listCauseLate As New DropDownList
            Dim dt As New DataTable
            Dim clsPurchaseLocal As New clsPurchaseLocal(DBConnection.connection)
            dt = clsPurchaseLocal.GetCauseLate
            Dim row As DataRow = dt.NewRow
            row("CauseID") = 0
            row("CauseName") = "Please Select Cause"
            dt.Rows.InsertAt(row, 0)
            If e.Item.ItemType = ListItemType.Item Or e.Item.ItemType = ListItemType.AlternatingItem Then
                listCauseLate = CType(e.Item.FindControl("listCauseLate"), DropDownList)
                hidCauseID = CType(e.Item.FindControl("hidCauseID"), HiddenField)
                With listCauseLate
                    .DataSource = dt
                    .DataValueField = "CauseID"
                    .DataTextField = "CauseName"
                    .DataBind()
                    .SelectedValue = hidCauseID.Value
                End With
            End If
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Protected Sub OrderingWith7Days_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.RepeaterItemEventArgs) Handles OrderingWith7Days.ItemDataBound
        Try
            Dim hidCauseID As New HiddenField
            Dim listCauseLate As New DropDownList
            Dim dt As New DataTable
            Dim clsPurchaseLocal As New clsPurchaseLocal(DBConnection.connection)
            dt = clsPurchaseLocal.GetCauseLate
            Dim row As DataRow = dt.NewRow
            row("CauseID") = 0
            row("CauseName") = "Please Select Cause"
            dt.Rows.InsertAt(row, 0)
            If e.Item.ItemType = ListItemType.Item Or e.Item.ItemType = ListItemType.AlternatingItem Then
                listCauseLate = CType(e.Item.FindControl("listCauseLate"), DropDownList)
                hidCauseID = CType(e.Item.FindControl("hidCauseID"), HiddenField)
                With listCauseLate
                    .DataSource = dt
                    .DataValueField = "CauseID"
                    .DataTextField = "CauseName"
                    .DataBind()
                    .SelectedValue = hidCauseID.Value
                End With
            End If
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Protected Sub OrderingComfirmSupplier_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.RepeaterItemEventArgs) Handles OrderingComfirmSupplier.ItemDataBound
        Try
            Dim hidCauseID As New HiddenField
            Dim listCauseLate As New DropDownList
            Dim dt As New DataTable
            Dim clsPurchaseLocal As New clsPurchaseLocal(DBConnection.connection)
            dt = clsPurchaseLocal.GetCauseLate
            Dim row As DataRow = dt.NewRow
            row("CauseID") = 0
            row("CauseName") = "Please Select Cause"
            dt.Rows.InsertAt(row, 0)
            If e.Item.ItemType = ListItemType.Item Or e.Item.ItemType = ListItemType.AlternatingItem Then
                listCauseLate = CType(e.Item.FindControl("listCauseLate"), DropDownList)
                hidCauseID = CType(e.Item.FindControl("hidCauseID"), HiddenField)
                With listCauseLate
                    .DataSource = dt
                    .DataValueField = "CauseID"
                    .DataTextField = "CauseName"
                    .DataBind()
                    .SelectedValue = hidCauseID.Value
                End With
            End If
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

#End Region

End Class