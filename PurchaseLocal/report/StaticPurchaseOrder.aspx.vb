Imports PurchaseLocalData

Partial Public Class StaticPurchaseOrder
    Inherits System.Web.UI.Page

    Protected Friend dt As DataTable
    Protected Friend arrayList As New ArrayList
    Protected Friend arrayList7 As New ArrayList
    Protected Friend _count As Integer
    Private Sub BindingParameter()
        Try
            Dim clsPurchasLocal As New clsPurchaseLocal(DBConnection.connection)
            dt = clsPurchasLocal.GetReportAssessment(Session("Year"))

            Dim dictionary As New Dictionary(Of Integer, String)
            dictionary = Utility.GetListXML("StaticAssess3")
            For Each data As KeyValuePair(Of Integer, String) In dictionary
                arrayList.Add(data.Value)
            Next
            _count = arrayList.Count
            dictionary = New Dictionary(Of Integer, String)
            dictionary = Utility.GetListXML("StaticAssess7")
            For Each data As KeyValuePair(Of Integer, String) In dictionary
                arrayList7.Add(data.Value)
            Next
            lblMode.Text = "List : " & Session("Year")

        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Response.Redirect("StatisticReport.aspx")
        Try
            If Not IsPostBack Then
                If Request("QMon") IsNot Nothing Then Session("Month") = Request("QMon")
                If Request("QMon") IsNot Nothing Then Session("Year") = Request("QYear")
                BindingParameter()
            End If
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Protected Sub Prev_Click(ByVal sender As Object, ByVal e As EventArgs) Handles Prev.Click
        Session("Year") -= 1
        BindingParameter()
    End Sub

    Protected Sub btNext_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btNext.Click
        Session("Year") += 1
        BindingParameter()
    End Sub
End Class