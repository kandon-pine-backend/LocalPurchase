Imports PINE.Utility.DataConvertion
Imports PINE.DBUtil
Imports PurchaseLocalData

Public Class PurchaseGroupReportForm
    Inherits System.Web.UI.Page
    Private counter As Integer = 0
    Private column As Integer = 2
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Lookup()
        End If
    End Sub

#Region "Format U/I"
    Private Sub Lookup()
        txtRYear.Text = Now.Year
        Dim clsReport As New clsReport(ConnectionManagement.GetConnection(ConnectionManagement.DBType.Enterprise, Application("CompanyID")))
        Dim dt As DataTable = clsReport.GetSearchDT_Level1(String.Empty)
        With repDetail
            .DataSource = dt
            .DataBind()
        End With
    End Sub
#End Region

#Region "U/I Method"
    Protected Sub btSearch_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btSearch.Click
        Dim url As String = "PurchaseGroupReport.aspx?ProductID={0}&ProductName={1}&DateBy={2}&RYear={3}&chkCat={4}"
        url = String.Format(url, txtProductID.Text, txtProductName.Text, rdDateBy.SelectedValue, StringToInt(txtRYear.Text), Request("chkL1"))
        Response.Redirect(url)
    End Sub
    Protected Sub repDetail_ItemDataBound(sender As Object, e As RepeaterItemEventArgs) Handles repDetail.ItemDataBound
        If e.Item.ItemType = ListItemType.Separator Then
            counter += 1
            If ((counter Mod column) <> 0) Then
                e.Item.Visible = False
            End If
        End If
    End Sub
#End Region
End Class