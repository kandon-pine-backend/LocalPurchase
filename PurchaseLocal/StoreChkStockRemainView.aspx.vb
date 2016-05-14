Imports PurchaseLocalStock
Partial Public Class StoreChkStockRemainView
    Inherits System.Web.UI.Page
    Dim _PrevProductID As String = ""
#Region "Data Management"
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
            If HMonth.Value <> 0 And HYear.Value <> 0 Then
                litMonth.Text = MonthName(HMonth.Value)
                litYear.Text = HYear.Value
                BindProductSelect()
            End If
        End If
    End Sub

    Private Sub GetParam()
        If Request("M") IsNot Nothing Then : HMonth.Value = Request("M").Trim.ToLower : Else : HMonth.Value = 0 : End If
        If Request("Y") IsNot Nothing Then : HYear.Value = Request("Y").Trim.ToLower : Else : HYear.Value = 0 : End If
        If Request("Mode") IsNot Nothing Then : HMode.Value = Request("Mode").Trim.ToLower : Else : HMode.Value = "" : End If
    End Sub

    Private Sub BindProductSelect()
        _PrevProductID = ""
        Dim listR As List(Of clsChkStockProductsClass)
        listR = GetProductsBL.GetClassNotChkStock(False, HMonth.Value, HYear.Value, DBConnection.GetCompanyID(DBConnection.poCompany))
        rptList.DataSource = listR.OrderBy(Function(x) x.ProductNameShow).ToList
        rptList.DataBind()
    End Sub
    Private Sub rptList_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.RepeaterItemEventArgs) Handles rptList.ItemDataBound
        If e.Item.ItemType = ListItemType.Item Or e.Item.ItemType = ListItemType.AlternatingItem Then
            Dim litNo As Literal = e.Item.FindControl("litNo")
            Dim litProductID As Literal = e.Item.FindControl("litProductID")
            Dim litProductNameShow As Literal = e.Item.FindControl("litProductNameShow")
            Dim litDateInStock As Literal = e.Item.FindControl("litDateInStock")
            Dim litWHID As Literal = e.Item.FindControl("litWHID")
            Dim litLocationID As Literal = e.Item.FindControl("litLocationID")
            Dim litStockMin As Literal = e.Item.FindControl("litStockMin")
            Dim litStockMax As Literal = e.Item.FindControl("litStockMax")
            Dim litLotID As Literal = e.Item.FindControl("litLotID")
            Dim litQuantity As Literal = e.Item.FindControl("litQuantity")
            Dim obj As clsChkStockProductsClass = e.Item.DataItem
            With obj
                litNo.Text = e.Item.ItemIndex + 1
                litProductID.Text = .ProductID
                litProductNameShow.Text = .ProductNameShow
                If _PrevProductID = .ProductID Then
                    litProductID.Visible = False
                    litProductNameShow.Visible = False
                End If
                litDateInStock.Text = clsWebUtility.CV_ObjToDate_ddMMyyyy(.DateInStock)
                litWHID.Text = .WHID
                litLocationID.Text = .LocationID
                litStockMin.Text = .StockMin
                litStockMax.Text = .StockMax
                litLotID.Text = .LotID
                litQuantity.Text = .StockIE
                _PrevProductID = .ProductID
            End With
        End If
    End Sub
    Private Sub btBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btBack.Click
        Response.Redirect("StoreChkStockMonthList.aspx")
    End Sub
    Private Sub ShowMessage(ByVal Msg As String)
        ClientScript.RegisterClientScriptBlock(Me.GetType(), "ShowOverQty", "alert('" & Msg.Replace("'", "").Replace("+", "").Replace("-", "") & "');", True)
    End Sub
End Class

