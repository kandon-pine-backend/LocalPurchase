Public Partial Class StoreRedirect
    Inherits System.Web.UI.Page
    Private Sub GetParam()
        If Request("DocID") IsNot Nothing Then : HDocID.Value = Request("DocID") : Else : HDocID.Value = "" : End If
        If Request("Cluster") IsNot Nothing Then : HCluster.Value = Request("Cluster") : Else : HCluster.Value = "" : End If
    End Sub
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        GetParam()
        Try
            If Not IsPostBack Then
                btYes.Attributes.Add("onclick", "javascript:window.location.href='StoreView.aspx?DocID=" & HDocID.Value.Trim & "&Cluster=" & HCluster.Value.Trim & "'; return false;")
                btNo.Attributes.Add("onclick", "window.close(); return false;")
            End If
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    'Protected Sub btYes_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btYes.Click

    'End Sub
End Class