Imports PurchaseLocalStock
Partial Public Class StoreChkStockSelectInsert
    Inherits System.Web.UI.Page
    Dim dtSource As DataTable
#Region "Data Management"
    Private Function GetRangeBL() As clsChkStockRangeBL
        Static RangeBL As clsChkStockRangeBL = Nothing
        If RangeBL Is Nothing Then
            RangeBL = New clsChkStockRangeBL(DBConnection.connection)
        End If
        Return RangeBL
    End Function
    Private Function GetMonthBL() As clsChkStockMonthBL
        Static MonthBL As clsChkStockMonthBL = Nothing
        If MonthBL Is Nothing Then
            MonthBL = New clsChkStockMonthBL(DBConnection.connection)
        End If
        Return MonthBL
    End Function
    Private Function GetProductsBL() As clsChkStockProductsBL
        Static ProductsBL As clsChkStockProductsBL = Nothing
        If ProductsBL Is Nothing Then
            ProductsBL = New clsChkStockProductsBL(DBConnection.connection)
        End If
        Return ProductsBL
    End Function
#End Region
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        GetParam()
        If Not IsPostBack Then
            If HID.Value <> 0 And HItemNo.Value <> 0 Then
                'เก็บไว้ ตอน Load ครั้งแรกเท่านั้น
                If Request.UrlReferrer IsNot Nothing Then : HPrevPage.Value = Request.UrlReferrer.ToString() : Else : HPrevPage.Value = "" : End If
                If Request.Form("chk") IsNot Nothing Then
                    InsertSelectProductID(Request.Form("chk").ToString())
                End If
            End If
        End If
    End Sub

    Private Sub GetParam()
        If Request("ID") IsNot Nothing Then : HID.Value = Request("ID").Trim.ToLower : Else : HID.Value = 0 : End If
        If Request("Mode") IsNot Nothing Then : HMode.Value = Request("Mode").Trim.ToLower : Else : HMode.Value = "" : End If
        If Request("ItemNo") IsNot Nothing Then : HItemNo.Value = Request("ItemNo").Trim.ToLower : Else : HItemNo.Value = 0 : End If
    End Sub

    Private Sub InsertSelectProductID(ByVal Products As String)
        Dim AffectRow As Integer = 0
        Dim splitParam() As String = Products.Split(",")
        Dim listP As New List(Of clsChkStockProductsClass)
        Dim objP As clsChkStockProductsClass
        For i As Integer = 0 To splitParam.Length - 1
            If splitParam(i) <> "" Then
                objP = New clsChkStockProductsClass
                objP.ID = HID.Value
                objP.ItemNo = HItemNo.Value
                objP.ProductID = splitParam(i)
                objP.ProductNameShow = ""
                listP.Add(objP)
            End If
        Next
        If listP.Count > 0 Then
            AffectRow = GetProductsBL.InsertSelect(listP)
        End If
        If AffectRow > 0 Then
            litMsg.Text = "<div class='ArLime14B'>Completed!</div> "
        Else
            litMsg.Text = "<div class='ArRed14B'>Not Completed!</div> "
        End If
    End Sub
    Private Sub ShowMessage(ByVal Msg As String)
        ClientScript.RegisterClientScriptBlock(Me.GetType(), "ShowOverQty", "alert('" & Msg.Replace("'", "").Replace("+", "").Replace("-", "") & "');", True)
    End Sub

    Protected Sub Button1_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btAddAgian.Click
        Response.Redirect(HPrevPage.Value)
    End Sub

    Protected Sub btGotoView_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btGotoView.Click
        'ไปหน้า View
        Response.Redirect("StoreChkStockFinalView.aspx?ID=" & HID.Value & "&ItemNo=" & HItemNo.Value)
    End Sub
End Class