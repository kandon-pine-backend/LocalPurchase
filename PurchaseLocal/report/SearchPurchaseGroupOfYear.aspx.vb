Imports PurchaseLocalData
Partial Public Class SearchPurchaseGroupOfYear
    Inherits System.Web.UI.Page

#Region "Filed"
    Protected Friend _TableGroupProduct As New DataTable
#End Region

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not IsPostBack Then
                LoadGroupProduct()
            End If
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Protected Sub btSearch_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btSearch.Click
        Try
            Response.Redirect("PurchaseByProductOfYear.aspx?ProductID=" & Request("ProductID") & "&ProductName=" & Request("ProductName") & "&DateBy=" & Request("DateBy") & "&RYear=" & Request("RYear") & "&chkCat=" & Request("chkCat"))
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

#Region "Load GroupProduct"
    Private Sub LoadGroupProduct()
        Try
            Dim clsReport As New clsReport(DBConnection.connection)
            _TableGroupProduct = Utility.SelectDistinct(clsReport.LoadHeaderReportPurchaseGroup, "GroupID")
        Catch ex As Exception
            Throw ex
        End Try
    End Sub
#End Region

End Class