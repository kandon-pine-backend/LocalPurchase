Public Partial Class testReplace
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    End Sub


    Protected Sub Button1_Click(ByVal sender As Object, ByVal e As EventArgs) Handles Button1.Click
        Dim oP As New PurchaseLocalStock.clsProducts(DBConnection.connection)
        Dim field As String = ""
        field = ReplaceSQL(",ม้วน", "upper(Unit)", "ROLLS")
        field = oP.ReplaceSQL("/", field)
        field = oP.ReplaceSQL("\", field)
        field = oP.ReplaceSQL("(", field)
        field = oP.ReplaceSQL(")", field)
        field = oP.ReplaceSQL(",", field)
        field = oP.ReplaceSQL("''", field)
        field = oP.ReplaceSQL("*", field)
        field = oP.ReplaceSQL("-", field)
        field = oP.ReplaceSQL(".", field)
        field = oP.ReplaceSQL("""", field)



    End Sub
    Public Function ReplaceSQL(ByVal _Char As String, ByVal field As String, ByVal _CharNew As String) As String
        Dim output As String = ""
        output = "REPLACE("
        output &= field
        output &= ", '" & _Char & "','" & _CharNew & "')"
        Return output
    End Function
End Class