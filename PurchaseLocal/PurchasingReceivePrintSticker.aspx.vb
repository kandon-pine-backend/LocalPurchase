Public Class PurchasingReceivePrintSticker
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            GetParameter()
        End If
    End Sub
    Public Sub GetParameter()
        Try
            If Request("cFind") IsNot Nothing Then hidPOID.Value = Request("cFind") Else hidPOID.Value = 0
            If Request("RID") IsNot Nothing Then
                hidRID.Value = Request("RID")
            Else
                hidRID.Value = -1 'clsPurchaseLocal.GetMaxRevisionID(hidPOID.Value) - 1
            End If
            If Request("ReceiveID") IsNot Nothing Then hidReceiveID.Value = Request("ReceiveID") Else hidReceiveID.Value = String.Empty
            If Request("btMode") IsNot Nothing Then hidMode.Value = Request("btMode") Else hidMode.Value = String.Empty
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Private Sub btBack_Click(sender As Object, e As EventArgs) Handles btBack.Click
        Response.Redirect("PurchasingReceiveView.aspx?cFind=" & hidPOID.Value & "&RID" & hidRID.Value)
    End Sub
End Class