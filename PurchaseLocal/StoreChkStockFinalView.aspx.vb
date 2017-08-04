Imports PurchaseLocalStock
Imports System.Data.SqlClient

Partial Public Class StoreChkStockFinalView
    Inherits System.Web.UI.Page
    Dim dtSource As DataTable
    Dim ModeChkStock As Boolean = False
    Dim _PrevProductID As String = ""
#Region "Data Management "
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
    'Private Function GetReportBL() As clsChkStockReportBL
    '    Static ReportBL As clsChkStockReportBL = Nothing
    '    If ReportBL Is Nothing Then
    '        ReportBL = New clsChkStockReportBL(DBConnection.connection)
    '    End If
    '    Return ReportBL
    'End Function
#End Region

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        GetParam()
        If Not IsPostBack Then
            If HID.Value <> 0 And HItemNo.Value <> 0 Then
                BindRange()
                BindProductSelect()
            End If

        End If
    End Sub

#Region "BindHead "
    Private Sub BindMonth()
        '**** Head ***********
        Dim listM As New List(Of clsChkStockMonthClass)
        Dim _MonthBL As clsChkStockMonthBL = GetMonthBL()
        listM = _MonthBL.GetClass(" WHERE ID = " & HID.Value)
        If listM.Count > 0 Then
            With listM(0)
                litID.Text = .ID
                litMonth.Text = MonthName(.ChkMonth)
                litYear.Text = .ChkYear
            End With
        End If
    End Sub
    Private Sub BindRange()
        BindMonth()
        '**** Detail ***********
        Dim listR As New List(Of clsChkStockRangeClass)
        Dim BL As clsChkStockRangeBL = GetRangeBL()
        listR = BL.GetClass(" WHERE ID = " & HID.Value & " AND ItemNo = " & HItemNo.Value)
        If listR.Count > 0 Then
            With listR(0)
                litID.Text = .ID
                litItemNo.Text = .ItemNo
                litDetail.Text = .Detail
                litChkDate.Text = .ChkDate.ToString("dd MMM yyyy")
                HIsSaveLot.Value = .IsSaveLot
                HIsChkComplete.Value = .IsChkComplete
                ' ********** ปุ่ม Add Product *************
                If .IsSaveLot Then
                    btAddProduct.Visible = False
                    btReCal.Visible = True
                Else 'ถ้ายังไม่ไม่ได้ Save Lot ก็ให้ Add Product ได้เรื่อยๆ
                    btAddProduct.Visible = True
                    btReCal.Visible = False
                End If
                '************* ปุ่ม Complete & Edit **************************
                If .IsChkComplete Then
                    btComplete.Visible = False
                    btEdit.Visible = False
                Else
                    btEdit.Visible = True
                    btComplete.Visible = True
                    btComplete.Attributes.Add("onclick", "if(!confirm('Are you sure you want to complete ?')) return false;")
                End If
            End With
        End If

    End Sub
#End Region

#Region "BindDetail "
    Private Sub BindProductSelect()
        _PrevProductID = "" 'เคลียร์ค่า
        Dim listR As List(Of clsChkStockProductsClass)
        If CBool(HIsSaveLot.Value) = False Then
            listR = GetProductsBL.GetClassNotSaveLot(HID.Value, HItemNo.Value, CDate(litChkDate.Text), DBConnection.GetCompanyID(DBConnection.poCompany))
        Else
            listR = GetProductsBL.GetClass(HID.Value, HItemNo.Value)
        End If
        rptList.DataSource = listR.OrderBy(Function(x) x.ProductNameShow).ToList
        rptList.DataBind()
    End Sub

    Private Sub rptList_ItemCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.RepeaterCommandEventArgs) Handles rptList.ItemCommand
        If e.CommandName = "Del" And e.CommandArgument <> "" Then
            Dim ProductID As String = "", LotID As String = ""
            Dim sp() As String = e.CommandArgument.ToString.Split("^")
            ProductID = sp(0) : LotID = sp(1)
            If GetProductsBL.Delete(HID.Value, HItemNo.Value, ProductID, LotID) > 0 Then
                Response.Redirect(Request.Url.AbsoluteUri)
            End If
        End If
    End Sub

    Private Sub rptList_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.RepeaterItemEventArgs) Handles rptList.ItemDataBound
        If e.Item.ItemType = ListItemType.Item Or e.Item.ItemType = ListItemType.AlternatingItem Then
            Dim litNo As Literal = e.Item.FindControl("litNo")
            Dim litProductID As Literal = e.Item.FindControl("litProductID")
            Dim litProductNameShow As Literal = e.Item.FindControl("litProductNameShow")
            Dim litWHID As Literal = e.Item.FindControl("litWHID")
            Dim litLocationID As Literal = e.Item.FindControl("litLocationID")
            Dim litStockMin As Literal = e.Item.FindControl("litStockMin")
            Dim litStockMax As Literal = e.Item.FindControl("litStockMax")
            Dim litLotID As Literal = e.Item.FindControl("litLotID")
            Dim litQuantity As Literal = e.Item.FindControl("litQuantity")
            Dim litDateInStock As Literal = e.Item.FindControl("litDateInStock")
            Dim litStockReal As Literal = e.Item.FindControl("litStockReal")
            Dim txtStockReal As TextBox = e.Item.FindControl("txtStockReal")
            Dim linkDelProductLot As LinkButton = e.Item.FindControl("linkDelProductLot")
            Dim litDiff As Literal = e.Item.FindControl("litDiff")
            Dim litAdjust As Literal = e.Item.FindControl("litAdjust")
            Dim litUnit As Literal = e.Item.FindControl("litUnit")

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
                litDiff.Text = IIf(.Diff <> 0, "<font color='red'>" & .Diff & "</font>", "&nbsp;")
                litUnit.Text = clsWebUtility.blankHTML(.Unit)
                litAdjust.Text = "&nbsp;"
                If CBool(HIsChkComplete.Value) And .Diff <> 0 Then ' ถ้า กรอก ข้อมูลครบแล้ว กด Complete แล้ว ให้แสดง ปุ่ม Add to Adjust
                    litAdjust.Text = "<a href='/Entry/StockAdjustmentEntry.asp?LotID=" & .LotID & "&WHID=" & .WHID & "&button1=" & .LotID & "&Quantity=" & .Diff & "' target='_blank' > adjust </a>"
                End If
                If ModeChkStock Then 'ถ้ากดปุ่ม Edit มา ให้แสดง TextBox 
                    txtStockReal.Text = .StockReal
                    txtStockReal.Visible = True
                    litStockReal.Visible = False
                    linkDelProductLot.Visible = False
                Else
                    litStockReal.Text = .StockReal
                    litStockReal.Visible = True
                    txtStockReal.Visible = False
                    linkDelProductLot.Visible = True
                    'linkDelProductLot.Attributes.Add("onclick", "if(!confirm('Are you sure you want to delete LotID : " & .LotID & " ?')) return false;")
                    linkDelProductLot.Attributes.Add("onclick", "return confirmDel('" & .LotID & "')")
                    ' ************ ถ้ายังไม่ได้ SaveLot เวลา Delete ต้อง Delete ด้วย  LotID = 0 ************
                    linkDelProductLot.CommandArgument = .ProductID & "^" & IIf(CBool(HIsSaveLot.Value) = False, 0, .LotID)
                    linkDelProductLot.CommandName = "Del"
                End If
                _PrevProductID = .ProductID
            End With
        End If
    End Sub
#End Region

#Region "Button "
    Private Sub btBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btBack.Click
        Response.Redirect("StoreChkStockMonthList.aspx")
    End Sub
    Protected Sub btPrintPreview_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btPrintPreview.Click
        ClientScript.RegisterClientScriptBlock(Me.GetType(), "PrintPreview", _
                                               "window.open('StoreChkStockSelectPrint.aspx?ID=" & HID.Value.Trim & "&ItemNo=" & HItemNo.Value & "'); ", True)
    End Sub
    Protected Sub btAddProduct_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btAddProduct.Click
        Response.Redirect("StoreChkStockSelectEntry.aspx?Mode=edit&ID=" & HID.Value.Trim & "&ItemNo=" & HItemNo.Value)
    End Sub
    Protected Sub btComplete_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btComplete.Click
        If GetRangeBL.UpdateIsChkComplete(HID.Value, HItemNo.Value, True) > 0 Then
            Response.Redirect(Request.Url.AbsoluteUri)
        End If
    End Sub

    Protected Sub btEdit_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btEdit.Click
        If ModeChkStock = False Then
            ModeChkStock = True 'บอกว่าเป็น Mode Edit แล้ว
            BindProductSelect()
            btEdit.Visible = False
            btComplete.Visible = False
            btSave.Visible = True
            'ถ้ายังไม่ได้ Save Lot แล้วมีการ Save ครั้งแรก ก็เตือนว่า ระบบจะเอาค่า In Stock & LotID   ณ ตอนนี้ ไปใช้ตอน ไม่มีการดึงค่าจาก IE มาอีก เพื่อไม่ให้ตัวเลขคลาดเคลื่อน
            If CBool(HIsSaveLot.Value) = False Then
                ' btSave.Attributes.Add("onclick", "if(!confirm('When you save at first time. System will keep these stock quantities for next time. Are you sure you want to save ?')) return false;")
                btSave.Attributes.Add("onClick", "return confirm('When you save at first time. System will keep these stock quantities for next time. Are you sure you want to save ?');")
            End If
        End If
    End Sub

    Protected Sub btSave_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btSave.Click
        Dim listP As New List(Of clsChkStockProductsClass)
        For Each _r As RepeaterItem In rptList.Items
            Dim _ProductID As String = DirectCast(_r.FindControl("litProductID"), Literal).Text
            Dim _ProductNameShow As String = DirectCast(_r.FindControl("litProductNameShow"), Literal).Text
            Dim _DateInStock As String = DirectCast(_r.FindControl("litDateInStock"), Literal).Text
            Dim _WHID As String = DirectCast(_r.FindControl("litWHID"), Literal).Text
            Dim _LocationID As String = DirectCast(_r.FindControl("litLocationID"), Literal).Text
            Dim _StockMin As String = DirectCast(_r.FindControl("litStockMin"), Literal).Text
            Dim _StockMax As String = DirectCast(_r.FindControl("litStockMax"), Literal).Text
            Dim _LotID As String = DirectCast(_r.FindControl("litLotID"), Literal).Text
            Dim _Quantity As String = DirectCast(_r.FindControl("litQuantity"), Literal).Text
            Dim _StockReal As String = DirectCast(_r.FindControl("txtStockReal"), TextBox).Text
            Dim _Unit As String = DirectCast(_r.FindControl("litUnit"), Literal).Text

            Dim _Diff As Double = CDbl(_StockReal) - CDbl(_Quantity)

            listP.Add(New clsChkStockProductsClass(HID.Value, HItemNo.Value, _ProductID, _ProductNameShow, _StockMin, _StockMax, _WHID, _LocationID, _LotID, _DateInStock, _Quantity, _StockReal, _Diff, _Unit, False, ""))
        Next
        If listP.Count > 0 Then

            '------------- Check สินค้าที่ LotID เดียวกันแต่วางอยู่คนละ Shelf(LocationID) กัน ให้เตือน   ------------------------------------------
            'var result = priceLog.GroupBy(s => s.LogDateTime.ToString("MMM yyyy")).Select(grp => new PriceLog() { LogDateTime = Convert.ToDateTime(grp.Key), Price = (int)grp.Average(p => p.Price) }).ToList();
            'Dim customers = GetCustomerList()

            'Dim customersByCountry = From cust In customers
            '               Order By cust.City
            '               Group By CountryName = cust.Country
            'Into RegionalCustomers = Group, Count() 
            '               Order By CountryName
            '' ************* Modify Date : 2017 08 04 อนุญาตให้ 1 Lot วางได้มากว่า 1 Location พี่บุ๋มแจ้งมา ****************************
            'Dim _DuplicateData = From x In listP _
            '                     Group By x.ProductID, x.ProductNameShow, x.WHID, x.LotID _
            '                     Into CountOfD = Group, Count()

            'Dim ErrMsg As String = ""
            'For Each CountOfDuplicate In _DuplicateData
            '    If CountOfDuplicate.Count > 1 Then
            '        ErrMsg &= "<a href ='StoreList.aspx?productid=" & CountOfDuplicate.ProductID & "&lotid=" & CountOfDuplicate.LotID & "' target='_blank'>" & _
            '                    " [" & CountOfDuplicate.ProductID & "] " & _
            '                    CountOfDuplicate.ProductNameShow & _
            '                                 " WH : " & CountOfDuplicate.WHID & _
            '                                 " LotID : " & CountOfDuplicate.LotID & _
            '                                 " Count : " & CountOfDuplicate.Count & _
            '                                 "</a></br>"
            '    End If
            'Next
            'If ErrMsg <> "" Then
            '    litMsg.Text = "The same lot number have different locations. </br>" & ErrMsg
            '    Exit Sub
            'End If
            '' *************************************************************************************
            '-------------------------------------------------------

            Dim Success As Boolean = False
            'ประกาศ Obj ใหม่ เนื่องจาก ต้องการ Control Trans เอง
            Dim conn As SqlConnection = DBConnection.connection
            Dim trans As SqlTransaction = Nothing
            conn.Open()
            trans = conn.BeginTransaction
            Dim MyProductsBL As New clsChkStockProductsBL(conn, trans)
            Dim MyRangeBL As New clsChkStockRangeBL(conn, trans)
            Try
                MyProductsBL.DeleteALL(HID.Value, HItemNo.Value)
                MyProductsBL.Insert(listP)
                MyRangeBL.UpdateIsSaveLot(HID.Value, HItemNo.Value, True)
                trans.Commit()
                Success = True
            Catch ex As Exception
                trans.Rollback()
                Throw ex
            Finally
                trans = Nothing
                conn.Close()
            End Try
            If Success = True Then
                Response.Redirect(Request.Url.AbsoluteUri)
            End If
        End If
    End Sub

    Protected Sub btReCal_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btReCal.Click
        Dim listCurrent As List(Of clsChkStockProductsClass)
        Dim listSaved As List(Of clsChkStockProductsClass)
        Dim listUpdate As New List(Of clsChkStockProductsClass)
        Dim ObjCurrentSame As clsChkStockProductsClass
        Dim _ProductID As String = "", _WHID As String = "", _LocationID As String = "", _LotID As Integer = 0, _StockIE As Double = 0, _StockReal As Double = 0, _Diff As Double = 0
        Dim AffectedRow As Integer = 0
        listCurrent = GetProductsBL.GetClassNotSaveLot(HID.Value, HItemNo.Value, CDate(litChkDate.Text), DBConnection.GetCompanyID(DBConnection.poCompany))
        listSaved = GetProductsBL.GetClass(HID.Value, HItemNo.Value)
        For i As Integer = 0 To listSaved.Count - 1
            With listSaved(i)
                _ProductID = .ProductID
                _WHID = .WHID
                _LocationID = .LocationID
                _LotID = .LotID
            End With
            ObjCurrentSame = listCurrent.Find(Function(x) _
                                                   x.ProductID = _ProductID _
                                                   And x.WHID = _WHID _
                                                   And x.LocationID = _LocationID _
                                                   And x.LotID = _LotID)
            If listSaved(i).StockIE <> ObjCurrentSame.StockIE Then 'ถ้า Stock ณปัจจุบัน ไม่ตรงกับที่เคย Save ไป ให้ปรับ ยอด StockIE ให้เป็นปัจจับัน และ ยอด Diff ให้ถูกต้อง
                _StockIE = ObjCurrentSame.StockIE
                _StockReal = listSaved(i).StockReal
                _Diff = _StockReal - _StockIE
                listUpdate.Add( _
                                New clsChkStockProductsClass(HID.Value, HItemNo.Value, _ProductID, "", 0, 0, _WHID, _LocationID, _LotID, Nothing, _StockIE, _StockReal, _Diff, "", False, "") _
                               )
            End If
        Next
        AffectedRow = GetProductsBL.UpdateStockIE(listUpdate) ' Update Field StockIE และ Diff
        If AffectedRow > 0 Then
            ShowMessage("Re Cal Completed!")
            Response.Redirect(Request.Url.AbsoluteUri)
        End If
    End Sub
#End Region

    Private Sub GetParam()
        If Request("ID") IsNot Nothing Then : HID.Value = Request("ID").Trim.ToLower : Else : HID.Value = 0 : End If
        If Request("Mode") IsNot Nothing Then : HMode.Value = Request("Mode").Trim.ToLower : Else : HMode.Value = "" : End If
        If Request("ItemNo") IsNot Nothing Then : HItemNo.Value = Request("ItemNo").Trim.ToLower : Else : HItemNo.Value = 0 : End If
    End Sub

    Private Sub ShowMessage(ByVal Msg As String)
        ClientScript.RegisterClientScriptBlock(Me.GetType(), "ShowOverQty", "alert('" & Msg.Replace("'", "").Replace("+", "").Replace("-", "") & "');", True)
    End Sub

    Private Class DuplicateData
        Public Sub New()

        End Sub

        Private _ProductID As String
        Public Property ProductID() As String
            Get
                Return _ProductID
            End Get
            Set(ByVal value As String)
                _ProductID = value
            End Set
        End Property


        Private _WHID As String
        Public Property WHID() As String
            Get
                Return _WHID
            End Get
            Set(ByVal value As String)
                _WHID = value
            End Set
        End Property


        Private _LotID As Integer
        Public Property LotID() As Integer
            Get
                Return _LotID
            End Get
            Set(ByVal value As Integer)
                _LotID = value
            End Set
        End Property


        Private _CountOfLocationID As Integer
        Public Property CountOfLocationID() As Integer
            Get
                Return _CountOfLocationID
            End Get
            Set(ByVal value As Integer)
                _CountOfLocationID = value
            End Set
        End Property


    End Class
End Class

