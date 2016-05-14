Imports PurchaseLocalData

Partial Public Class PurchaseByProduct
    Inherits System.Web.UI.Page

#Region "Filed"
    Protected Friend _TableReportProductGroup As New DataTable
    Protected Friend _HeaderReportProductGroup As New DataTable
#End Region

#Region "GetParamter"
    Private Sub GetParameter()
        Try
            SearchBy.Value = Request("SearchBy")
            GroupBy.Value = Request("GroupBy")
            FromDate.Value = Request("FromDate")
            ToDate.Value = Request("ToDate")
            SortBy.value = Request("SortBy")
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Private Sub BindingFiledTable()
        Try
            Dim clsReport As New clsReport(DBConnection.connection)
            _HeaderReportProductGroup = clsReport.LoadHeaderReportPurchaseGroup
            _TableReportProductGroup = clsReport.LoadDataReportPurchaseGroup(SearchBy.Value, FromDate.Value, ToDate.Value, SortBy.value)
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

#End Region


#Region "WebControl"

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not IsPostBack Then
                GetParameter()
                BindingFiledTable()
            End If
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

#End Region

End Class