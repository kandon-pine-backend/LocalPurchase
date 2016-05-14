Imports PurchaseLocalData

Partial Public Class ReportEvaluationSupplier
    Inherits System.Web.UI.Page

#Region "Table Report"
    Protected Friend dtHeader As New DataTable
    Protected Friend dtDetial As New DataTable
#End Region

    Private Sub BindingDetailReport()
        Try
            Dim clsPurchaseLocal As New clsPurchaseLocal(DBConnection.connection)
            dtDetial = clsPurchaseLocal.EvaluationSupplier(Session("Year"))
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Private Sub BindingHeaderReport()
        Try
            lblMode.Text = "List : " & Session("Year")
            Dim clsPurchaseLocal As New clsPurchaseLocal(DBConnection.connection)
            dtHeader = clsPurchaseLocal.GetCauseEvaluation(0)
            BindingDetailReport()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            If Request("QMon") IsNot Nothing Then Session("Month") = Request("QMon")
            If Request("QMon") IsNot Nothing Then Session("Year") = Request("QYear")
            BindingHeaderReport()
        End If
    End Sub

    Protected Sub Prev_Click(ByVal sender As Object, ByVal e As EventArgs) Handles Prev.Click
        Session("Year") -= 1
        BindingHeaderReport()
    End Sub

    Protected Sub btNext_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btNext.Click
        Session("Year") += 1
        BindingHeaderReport()
    End Sub

   Protected Sub ddlQuater_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) Handles ddlQuater.SelectedIndexChanged
          BindingHeaderReport()
    End Sub
End Class