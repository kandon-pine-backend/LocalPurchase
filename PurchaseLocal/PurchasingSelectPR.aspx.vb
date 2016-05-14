Imports PurchaseLocalData

Partial Public Class PurchasingSelectPR
    Inherits System.Web.UI.Page

#Region "Field"
    Protected Friend _TablePRSelectedPR As New DataTable
#End Region

#Region "GetParameter"
    Private Sub GetParameter()
        Try
            hidPOID.Value = Request("POID")
            hidRID.Value = Request("RID")
            hidAction.Value = Request("btMode")
           
        Catch ex As Exception
            Throw ex
        End Try
    End Sub
#End Region

#Region "BindingGrid"
    Private Sub BindingGridControl()
        Try
            Dim clsPurchaseLocal As New clsPurchaseLocal(DBConnection.connection)
            Select Case hidAction.Value
                Case "Add from P/R"
                    lblPRMode.Text = "Select P/R"
                    _TablePRSelectedPR = clsPurchaseLocal.PurchasingSeletedPR
                    btMode.Text = "Add from P/R"
                Case "Insert P/R"
                    _TablePRSelectedPR = clsPurchaseLocal.PurchasingSeletedPR
                    lblPRMode.Text = "Insert P/R to P/O" & hidPOID.Value
                    btMode.Text = "Insert P/R"
            End Select
        Catch ex As Exception
            Throw ex
        End Try
    End Sub
#End Region

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not IsPostBack Then
                GetParameter()
                BindingGridControl()
            End If
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Protected Sub btMode_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btMode.Click
        Try
            Dim PRNOItem As String = Request("seleted")
            If PRNOItem.Trim.Length > 0 Then
                Dim strPRNO As String() = PRNOItem.Split(",")
                PRNOItem = String.Empty
                For Each str As String In strPRNO
                    PRNOItem &= str & ","
                Next
                PRNOItem = PRNOItem.Remove(PRNOItem.Length - 1, 1)
            End If
            Response.Redirect("PurchasingEntry.aspx?btMode=" & hidAction.Value & "&Selected=" & PRNOItem & "&POID=" & IIf(String.IsNullOrEmpty(hidPOID.Value.Trim), 0, hidPOID.Value) & "&RID=" & IIf(String.IsNullOrEmpty(hidRID.Value.Trim), 0, hidRID.Value))
        Catch ex As Exception
            Throw ex
        End Try
    End Sub
End Class