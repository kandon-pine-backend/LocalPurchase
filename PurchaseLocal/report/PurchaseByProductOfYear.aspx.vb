Imports PurchaseLocalData


Partial Public Class PurchaseByProductOfYear
    Inherits System.Web.UI.Page

#Region "Filed"
    Protected Friend _TableReportProductGroup As New DataTable
    Protected Friend _HeaderReportProductGroup As New DataTable
#End Region

#Region "GetParamter"
    Private Sub GetParameter()
        Try
            DateBy.Value = Request("DateBy")
            RYear.Value = Request("RYear")
            chkCat.Value = Request("chkCat")
            ProductID.Value = Request("ProductID")
            ProductName.Value = Request("ProductName")
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Private Sub BindingFiledTable()
        Try
            Dim clsReport As New clsReport(DBConnection.connection)
            _HeaderReportProductGroup = clsReport.LoadHeaderReportPurchaseGroup
            'If chkCat.Value.Length > 0 Then
            '    chkCat.Value = chkCat.Value.Remove(chkCat.Value.Length - 1, 1)
            'End If
            _TableReportProductGroup = clsReport.LoadDataReportPurchaseGroupOfYear(ProductID.Value, ProductName.Value, DateBy.Value, RYear.Value, chkCat.Value)
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

#End Region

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

End Class