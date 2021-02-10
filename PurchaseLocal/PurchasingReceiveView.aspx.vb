Imports System.Data
Imports PurchaseLocalStock
Imports PurchaseLocalData
Imports System.Data.SqlClient
Imports PINE.Common.DocumentTrace.BL
Imports PINE.Common.DocumentTrace.Data
Imports PINE.Stock.Location.Data
Imports PINE.Stock.Location.BL
Imports PINE.Security
Imports PINE.Utility.DataConvertion
Partial Public Class PurchasingReceiveView
    Inherits System.Web.UI.Page
    Public dtWH As New DataTable
    Dim thisCluster As String = "2P"
    Dim dateFormat As String = "dd MMM yyyy"
    Private AreaCode As String = "P/O"

#Region " Binding Head "
    Private Sub BindingHeadControl()
        Dim oPurchaseLocal As New clsPurchaseLocal(DBConnection.connection)
        Dim dt As New DataTable
        dt = oPurchaseLocal.GetPurchaseOrderByID(hidPOID.Value, hidRID.Value)
        Try
            For Each row As DataRow In dt.Rows
                lblPOID.Text = DBConnection.poCompany & row("PurchaseID").ToString & " R" & row("RevisionId").ToString
                lblDateOrder.Text = CDate(row("DateOrder")).ToString("dd MMM yyyy")
                lblSupplier.Text = row("SupplierName").ToString
                hidSupplierID.Value = row("SupplierID").ToString
                lblContact.Text = row("Attn").ToString
                lblTel.Text = row("AgentTel").ToString
                BindingPaymnetBy(row("PaymentBy"))
                lblCredit.Text = row("PaymentReference").ToString
                lblDateOfDelivery.Text = Utility.FDate(row("EstimateDep1").ToString)
                lblInvoiceDate.Text = Utility.FDate(row("INVDate").ToString)
                lblTax.Text = row("BLNO").ToString
                lblTaxDate.Text = Utility.FDate(row("BLDate").ToString)
                lblDivisionRequest.Text = row("PRDivision").ToString
                lblDivisionRequest.ForeColor = Drawing.Color.Blue
                lblRequestBy.Text = row("ShippingAgent").ToString
                lblDivisionFor.Text = row("ForDivision").ToString
                lblDivisionFor.ForeColor = Drawing.Color.Blue
                lblFor.Text = row("InsuranceCompany").ToString
                lblPRNo.Text = row("PRNO").ToString
                lblPRDate.Text = Utility.FDate(row("PRDate").ToString)
                lblRepairNo.Text = "<a href='/maintenance_mc/Pine/IMByID.aspx?repairid=" & row("TRNO").ToString & "&mode=view'>" & row("TRNO").ToString & "</a>"
                lblCompare.Text = row("CP").ToString
                lblPurchaseOfficer.Text = row("PurchaseOfficer").ToString
                lblApproveBy.Text = row("ApprovedBy").ToString
                lblApproveDate.Text = Utility.FDate(row("ApprovedDate").ToString)
                'If DBConnection.poCompany = "PS" Then
                lLotShipment.Text = row("LotShipment").ToString
                'End If
                lblCompare.Text = row("CP").ToString & " " & row("Compare").ToString
                hidPOID.Value = row("PurchaseID").ToString
                hidRID.Value = row("RevisionId").ToString
                hidAccount.Value = row("Account").ToString
                If DBConnection.companyCode = "PiM" Then lblCompany.Text = row("Company").ToString

                If CBool(row("UpdateStock")) = False Then
                    btAddReceive.Visible = True
                    lblStatus.ForeColor = Drawing.Color.Red
                    lblStatus.Text = "Not update"
                Else
                    lblStatus.ForeColor = Drawing.Color.Green
                    lblStatus.Text = "Updated"
                End If
            Next

            BindingDocumentTrace(hidPOID.Value, hidRID.Value)
        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    Private Sub BindingDocumentTrace(purchaseId As Integer, revisionId As Integer)
        Dim BL As New DocumentTraceBL(DBConnection.connection)
        Dim docs As List(Of DocumentTraceClass) = BL.GetClass("P/O", purchaseId, purchaseId & "R" & revisionId)
        If docs IsNot Nothing Then
            ltDocumentTrace.Text = "<ul>"
            For Each doc As DocumentTraceClass In docs
                ltDocumentTrace.Text &= "<li>[" & doc.DateOccur.ToString("dd MMM yyyy HH:mm") & "] " & doc.ActionText & " " & doc.UserName
            Next
            ltDocumentTrace.Text &= "</ul>"
        End If
    End Sub

#End Region

#Region " Stock DataGrid "
    Private Sub BindingDetail()
        Dim oReceive As New clsPurchaseReceive(DBConnection.connection)
        Dim dt As New DataTable
        dt = oReceive.GetReceiveByPO(hidPOID.Value, hidRID.Value)
        rptReceiveAll.DataSource = dt
        rptReceiveAll.DataBind()
    End Sub
    Private Sub rptReceiveAll_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.RepeaterItemEventArgs) Handles rptReceiveAll.ItemDataBound
        If e.Item.ItemType = ListItemType.Item Or e.Item.ItemType = ListItemType.AlternatingItem Then
            Dim btPrintSticker As Button = e.Item.FindControl("btPrintSticker")
            Dim btUpdateStock As Button = e.Item.FindControl("btUpdateStock")
            Dim btApprove As Button = e.Item.FindControl("btApprove")
            Dim btCheck As Button = e.Item.FindControl("btCheck")
            Dim btEdit As Button = e.Item.FindControl("btEdit")
            Dim btDel As Button = e.Item.FindControl("btDel")
            Dim btRollback As Button = e.Item.FindControl("btRollback")
            Dim litReceiveDate As Literal = e.Item.FindControl("litReceiveDate")
            Dim litReceiveBy As Literal = e.Item.FindControl("litReceiveBy")
            Dim litEditDate As Literal = e.Item.FindControl("litEditDate")
            Dim litEditBy As Literal = e.Item.FindControl("litEditBy")
            Dim litSetLocation As Literal = e.Item.FindControl("litSetLocation")
            Dim rptReceive As Repeater = e.Item.FindControl("rptReceive")
            AddHandler rptReceive.ItemDataBound, AddressOf rptReceive_ItemDataBound

            Dim UpdateStock As Boolean = e.Item.DataItem("UpdateStock")
            Dim approve As Boolean = Nulltoboolean(e.Item.DataItem("Approve"))
            Dim isCheck As Boolean = Nulltoboolean(e.Item.DataItem("isCheck"))
            Dim ReceiveID As Integer = e.Item.DataItem("ReceiveID")

            '------------ show  Receive Date --------------------------
            litReceiveDate.Text = CDate(e.Item.DataItem("ReceiveDate")).ToString(dateFormat)
            litReceiveBy.Text = e.Item.DataItem("ReceiveBy").ToString()
            If e.Item.DataItem("EditDate") IsNot Nothing Then : litEditDate.Text = CDate(e.Item.DataItem("EditDate")).ToString("dd MMM yyyy HH:mm:ss") : End If
            litEditBy.Text = e.Item.DataItem("EditBy").ToString()
            '----------------------------------------------------------
            '----------- HIDE & SHOW Button ---------------------------
            btRollback.Visible = False
            If UpdateStock = True Then
                btUpdateStock.Visible = False : btEdit.Visible = False : btDel.Visible = False : btPrintSticker.Visible = True ' : btRollback.Visible = True 
                Dim sysUser As SystemUser = TryCast(Session("MyUser"), SystemUser)
                Dim userRight As UserRightClass = sysuser.UserRights.Where(Function(p) p.AreaCode = AreaCode).FirstOrDefault
                If userRight IsNot Nothing Then
                    If userRight.AllowAdd And (Not approve) Then
                        btApprove.Visible = True
                    Else
                        btApprove.Visible = False
                    End If

                    'If userRight.AllowSpecial2 And isCheck And Not approve Then
                    '    btApprove.Visible = True
                    'Else
                    '    btApprove.Visible = False
                    'End If
                Else
                    btApprove.Visible = False
                    btCheck.Visible = False
                End If
                If sysUser.Division = "IT" Then btRollback.Visible = True
                setBtCommands(btApprove, "approve", ReceiveID)
                setBtCommands(btCheck, "check", ReceiveID)
                setBtCommands(btRollback, "rollback", ReceiveID)
                setBtCommands(btPrintSticker, "printsticker", ReceiveID)
            Else
                btUpdateStock.Visible = True : btEdit.Visible = True : btDel.Visible = True : btPrintSticker.Visible = False : btApprove.Visible = False : btCheck.Visible = False ' : btRollback.Visible = False 
                btUpdateStock.Attributes.Add("onclick", "if(!confirm('Are you sure you want to update receive date : " & litReceiveDate.Text & " ?')) return false;")
                btDel.Attributes.Add("onclick", "if(!confirm('Are you sure you want to delete receive date : " & litReceiveDate.Text & " ?')) return false;")
                btEdit.PostBackUrl = "PurchasingReceiveEntry.aspx?cFind=" & hidPOID.Value.Trim & "&RID=" & hidRID.Value.Trim & "&ReceiveID=" & ReceiveID & "&btMode=edit"
                setBtCommands(btDel, "delete", ReceiveID)
                setBtCommands(btUpdateStock, "updatestock", ReceiveID)
            End If
            '----------------------------------------------------------

            '------------- Binding Data To detail ---------------------
            Dim oDP As New clsPurchaseLocal(DBConnection.connection)
            Dim dt As DataTable = oDP.GetDetailedPurchasingByReceiveID(ReceiveID)
            rptReceive.DataSource = dt
            rptReceive.DataBind()
            '----------------------------------------------------------

            '--------------- SHOW Location -------------------------
            ShowSetLocation(litSetLocation, ReceiveID)
            '-------------------------------------------------------
        End If
    End Sub
    Private Sub rptReceiveAll_ItemCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.RepeaterCommandEventArgs) Handles rptReceiveAll.ItemCommand
        Dim ExcuteSuccess As Boolean = False
        '-------------------------------------------------------------------------------------------------------------------------------------------------
        If e.CommandName = "printsticker" And e.CommandArgument <> "" Then
            Response.Redirect("/StockWeb/Barcode/PurchasingReceivePrintSticker.aspx?cFind=" & hidPOID.Value.Trim & "&RID=" & hidRID.Value.Trim & "&ReceiveID=" & e.CommandArgument)
            'Response.Redirect("PurchasingReceivePrintSticker.aspx?ReceiveID=" & e.CommandArgument & "&cFind=" & hidPOID.Value.Trim & "&RID=" & hidRID.Value.Trim)
        End If
        '-------------------------------------------------------------------------------------------------------------------------------------------------
        If e.CommandName = "delete" And e.CommandArgument <> "" Then
            ExcuteSuccess = DelProcess(e)
        End If
        '-------------------------------------------------------------------------------------------------------------------------------------------------
        If e.CommandName = "updatestock" And e.CommandArgument <> "" Then
            ExcuteSuccess = UpdateStockProcess(e)
        End If
        '-------------------------------------------------------------------------------------------------------------------------------------------------
        'If e.CommandName = "check" And e.CommandArgument <> "" Then
        '    ExcuteSuccess = CheckProcess(e)
        'End If
        '-------------------------------------------------------------------------------------------------------------------------------------------------
        If e.CommandName = "approve" And e.CommandArgument <> "" Then
            ExcuteSuccess = ApproveProcess(e)
        End If
        '-------------------------------------------------------------------------------------------------------------------------------------------------
        If e.CommandName = "rollback" And e.CommandArgument <> "" Then
            ExcuteSuccess = RollbackProcess(e)
        End If
        '-- ถ้า Update หรือ Delete ผ่าน ให้ Reload หน้านี้ --------------------------------------------------------------------------------
        If ExcuteSuccess = True Then
            ReloadPage()
        End If
        '------------------------------------------------------------------------------------------------------------------------
    End Sub
    Protected Sub rptReceive_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.RepeaterItemEventArgs)
        If e.Item.ItemType = ListItemType.Item Or e.Item.ItemType = ListItemType.AlternatingItem Then
            Dim litReceiveQuantity As Literal = e.Item.FindControl("litReceiveQuantity")
            Dim litReceiveWHID As Literal = e.Item.FindControl("litReceiveWHID")
            Dim litReceiveNote As Literal = e.Item.FindControl("litReceiveNote")
            Dim litNetUnitCost As Literal = e.Item.FindControl("litNetUnitCost")
            Dim litLotID As Literal = e.Item.FindControl("litLotID")
            Dim litLotSupplier As Literal = e.Item.FindControl("litLotSupplier")
            litNetUnitCost.Text = FormatNumber(
                                  Utility.Divide(e.Item.DataItem("Amount") - e.Item.DataItem("SharingDisCount"), Utility.ConvertNumberObject(e.Item.DataItem("TotalQty"))) _
                                  , 2)
            Dim ReceiveID As Integer = e.Item.DataItem("ReceiveID")
            Dim NoInPO As Integer = e.Item.DataItem("No")
            Dim oReceive As New clsPurchaseReceive(DBConnection.connection)
            Dim dt As DataTable = oReceive.GetReceiveByPOItemNo(ReceiveID, NoInPO)
            Dim _WHID As String = "", _Note As String = "", _LotID As String = "", _LotSupplier As String = ""
            For i As Integer = 0 To dt.Rows.Count - 1

                _WHID = dt.Rows(i)("WHID").ToString 'WHID ต้องมีอยู่แล้ว
                _Note = IIf(dt.Rows(i)("Note").ToString = "", "&nbsp;", dt.Rows(i)("Note").ToString)
                _LotID = IIf(dt.Rows(i)("LotID").ToString = "0", "&nbsp;", dt.Rows(i)("LotID").ToString)
                _LotSupplier = IIf(dt.Rows(i)("LotSupplier").ToString = "", "&nbsp;", dt.Rows(i)("LotSupplier").ToString)

                If i = 0 Then litReceiveQuantity.Text = "<table width='100%' border='0' cellspacing='2' cellpadding='0'  bordercolor = '#FFCCFF'>"
                litReceiveQuantity.Text &= "<tr><td class='TdBorderThinBottom' align='right' style='font-weight:bold'>" & FormatNumber(dt.Rows(i)("Quantity"), 2) & "</td></tr>"
                If i = (dt.Rows.Count - 1) Then litReceiveQuantity.Text &= "</table>"

                If i = 0 Then litReceiveWHID.Text = "<table width='100%' border='0' cellspacing='2' cellpadding='0'  bordercolor = '#FFCCFF'>"
                litReceiveWHID.Text &= "<tr><td class='TdBorderThinBottom'>" & _WHID & "</td></tr>"
                If i = (dt.Rows.Count - 1) Then litReceiveWHID.Text &= "</table>"

                If i = 0 Then litReceiveNote.Text = "<table width='100%' border='0' cellspacing='2' cellpadding='0'  bordercolor = '#FFCCFF'>"
                litReceiveNote.Text &= "<tr><td class='TdBorderThinBottom'>" & _Note & "</td></tr>"
                If i = (dt.Rows.Count - 1) Then litReceiveNote.Text &= "</table>"

                If i = 0 Then litLotID.Text = "<table width='100%' border='0' cellspacing='2' cellpadding='0'  bordercolor = '#FFCCFF'>"
                litLotID.Text &= "<tr><td class='TdBorderThinBottom'><a href='/Entry/LotView.asp?btMove=Find&cFind=" & _LotID & "'>" & _LotID & "</a></td></tr>"
                If i = (dt.Rows.Count - 1) Then litLotID.Text &= "</table>"

                If i = 0 Then litLotSupplier.Text = "<table width='100%' border='0' cellspacing='2' cellpadding='0'  bordercolor = '#FFCCFF'>"
                litLotSupplier.Text &= "<tr><td class='TdBorderThinBottom'><a href='/Entry/LotView.asp?btMove=Find&cFind=" & _LotID & "'>" & _LotSupplier & "</a></td></tr>"
                If i = (dt.Rows.Count - 1) Then litLotSupplier.Text &= "</table>"
            Next

        End If
    End Sub
    Private Sub ShowSetLocation(litSetLocation As Literal, ReceiveID As Integer)
        Dim BL As New StoreBL(DBConnection.GetConnByCompanyID(DBConnection.CompanyID))
        Dim store As StoreClass = BL.GetClassByID_Cluster(ReceiveID, thisCluster)
        Dim imgLocation As String = ""
        If store Is Nothing Then
            store = New StoreClass(ReceiveID, thisCluster, Nothing, False, "", Nothing, "")
            'ช่องว่าง
            imgLocation = "/ImageLibrary/icChecking.gif"
        Else
            Select Case store.UpdateStock
                Case True
                    'เครื่องหมายถูกสีเขียว
                    imgLocation = "/ImageLibrary/icCheck_Approve.gif"
                Case False
                    'เครื่องหมายถูกสีดำ
                    imgLocation = "/ImageLibrary/icChecked.gif"
            End Select
        End If

        litSetLocation.Text = String.Format("<img src='{0}' style='cursor:pointer' onclick='window.location={1}' />", imgLocation, ChrW(34) & BL.GetLink(store) & ChrW(34))

    End Sub
#End Region

#Region " Utility "
    Public Sub GetParameter()
        Try
            Dim clsPurchaseLocal As New clsPurchaseLocal(DBConnection.connection)
            If Request("cFind") IsNot Nothing Then hidPOID.Value = Request("cFind") Else hidPOID.Value = 0
            If Request("RID") IsNot Nothing Then
                hidRID.Value = Request("RID")
            Else
                hidRID.Value = -1 'clsPurchaseLocal.GetMaxRevisionID(hidPOID.Value) - 1
            End If

            If Request("btMode") IsNot Nothing Then hidMode.Value = Request("btMode") Else hidMode.Value = String.Empty
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Private Sub BindingPaymnetBy(ByVal paymentBy As String)
        Try
            Select Case paymentBy
                Case "T/T"
                    lblPayment.Text = "Cash"
                Case "L/C"
                    lblPayment.Text = "Credit"
                Case "INS"
                    lblPayment.Text = "Installment"
            End Select
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Protected Friend Function displayCheck(ByVal isChk As Boolean)
        If isChk Then
            displayCheck = "&#0254;"
        Else
            displayCheck = "&#0168;"
        End If
    End Function

    Private Sub setBtCommands(ByVal bt As Button, ByVal sCommand As String, ByVal sArgument As String)
        bt.CommandName = sCommand
        bt.CommandArgument = sArgument
    End Sub


    Private Sub ReloadPage()
        Dim url As String = Request.Url.AbsoluteUri
        Response.Redirect(url)
    End Sub

    Private Sub ShowMessage(ByVal Msg As String)
        ClientScript.RegisterClientScriptBlock(Me.GetType(), "ShowOverQty", "alert('" & Msg.Replace("'", "").Replace("+", "").Replace("-", "") & "');", True)
    End Sub
#End Region

#Region " Web Control "
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        lblErrorMsg.Text = ""
        Try
            If Not IsPostBack Then
                GetParameter()
                BindingHeadControl()
                BindingDetail()
            End If
        Catch ex As Exception
            Throw ex
        End Try
    End Sub
#End Region

#Region " Button "
    Protected Sub btAddReceive_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btAddReceive.Click
        Dim url As String = "PurchasingReceiveEntry.aspx?cFind=" & hidPOID.Value.Trim & "&RID=" & hidRID.Value.Trim & "&ReceiveID=0&btMode=add"
        Response.Redirect(url)
    End Sub

#End Region


    Private Function RollbackProcess(ByVal e As System.Web.UI.WebControls.RepeaterCommandEventArgs) As Boolean
        Dim ReceiveID As String = e.CommandArgument ' ถ้ามีการ จัด Shelf ไปแล้วห้าม Rollback
        ' **** ถ้าจะ clsPCGลายทาง ต้อง ใช้ Connection ของ db ปลายทาง connTo
        Dim oSforRollback As New StoreBL(DBConnection.GetConnByCompanyID(DBConnection.CompanyID))
        Dim ObjStore As StoreClass = oSforRollback.GetClassByID_Cluster(ReceiveID, thisCluster)
        If ObjStore IsNot Nothing AndAlso ObjStore.DocID <> 0 Then
            Dim _popup As String = "window.open('/StockWeb/Location/StoreRedirect.aspx?DocID=" & ReceiveID & "&Cluster=" & thisCluster & "'," &
                                 "'popup_window'," &
                                 "'');"
            ClientScript.RegisterStartupScript(Me.GetType(), "script", _popup, True)
            Exit Function
        End If
        ' -------------------------------------------


        Dim ReceiveDate As String = DirectCast(e.Item.FindControl("litReceiveDate"), Literal).Text
        Dim ExcuteSuccess As Boolean = False
        Dim oPO = New clsPurchaseLocal(DBConnection.connection)
        Dim oS As New clsPurchaseReceive(DBConnection.connection)

        Dim dtSCLotQty As DataTable = oPO.GetStockCardsByReceiveID(ReceiveID)
        Dim dtLot As DataTable = oPO.GetLotByReceiveID(ReceiveID)
        Dim dtLotWH As DataTable = oPO.GetLotWarehouseByReceiveID(ReceiveID)
        Dim dtReceiveDetail As DataTable = oS.GetReceiveDetail(ReceiveID)

        Dim dtReceiveDetailGroupBy As DataTable = oS.GetBlankDetailDT 'ใช้เก็บข้อมูลแค่ 3 field คือ LotID,WHID,Quantity
        Dim dtReceiveDetailItemNo As DataTable = oS.GetBlankDetailDT 'ใช้เก็บข้อมูลแค่ 1 field คือ ItemNo

        If dtReceiveDetail.Rows.Count = 0 Or dtLotWH.Rows.Count = 0 Then : Exit Function : End If

        '--------- DECLARE -------------------
        Dim _SUM As Double = 0, _LotID As Integer = 0, _WHID As String = "", _dr As DataRow = Nothing
        Dim _QtyInReceiveByLotID As Double = 0, _QtyInReceiveByLotID_WHID As Double = 0, _QtyInLotWH As Double = 0, RowsCanRollBack As Integer = 0

        '----หา Sum By LotID,WHID ของ Table *** PurchaseReceiveDetail *****
        Dim dtLotID_Distinct_Receive As DataTable =
            New DataView(dtReceiveDetail, "", "", DataViewRowState.CurrentRows).ToTable(True, "LotID", "WHID")
        For i As Integer = 0 To dtLotID_Distinct_Receive.Rows.Count - 1
            _LotID = dtLotID_Distinct_Receive.Rows(i)("LotID")
            _WHID = dtLotID_Distinct_Receive.Rows(i)("WHID")
            _SUM = dtReceiveDetail.Compute("SUM(Quantity)", "LotID=" & _LotID & " AND WHID = '" & _WHID & "'")
            _dr = dtReceiveDetailGroupBy.NewRow
            _dr("LotID") = _LotID : _dr("WHID") = _WHID : _dr("Quantity") = _SUM
            dtReceiveDetailGroupBy.Rows.Add(_dr)
        Next

        '---- ' มาเทียบดูว่า [Quantity ของ Receive] กับ [Quantity ของ LotWarehouse] สามารถลบได้ ทุก LotID,WHID หรือไม่
        For i As Integer = 0 To dtReceiveDetailGroupBy.Rows.Count - 1
            With dtReceiveDetailGroupBy.Rows(i)
                _LotID = .Item("LotID")
                _WHID = .Item("WHID")
                _QtyInReceiveByLotID_WHID = CDbl(.Item("Quantity"))
                _QtyInLotWH = 0 : _dr = Nothing  ' เคลียร์ค่า 
                If dtLotWH.Select("LotID=" & _LotID & " AND WHID = '" & _WHID & "'", "", DataViewRowState.CurrentRows).Length > 0 Then
                    _dr = dtLotWH.Select("LotID=" & _LotID & " AND WHID = '" & _WHID & "'", "", DataViewRowState.CurrentRows)(0)
                End If
                If _dr IsNot Nothing Then : _QtyInLotWH = _dr("Quantity") : End If
                If _QtyInReceiveByLotID_WHID <= _QtyInLotWH Then : RowsCanRollBack += 1 : End If
            End With
        Next

        If dtReceiveDetailGroupBy.Rows.Count <> RowsCanRollBack Then
            ShowMessage("Can not rollback! Because Quantity Is Not Enough.")
            ExcuteSuccess = False
        Else
            ExcuteSuccess = True
        End If

        If ExcuteSuccess = False Then : Return ExcuteSuccess : End If

        '----- ประกาศ DataTable เพื่อไว้ใส่ข้อมูล ก่อนนำไปInsert ------
        Dim dtPreLotUpdate As DataTable = oPO.GetBlankLot
        Dim dtPreLotDel As DataTable = oPO.GetBlankLot
        Dim dtPreLotWarehouseUpdate As DataTable = oPO.GetBlankLotWarehouse
        Dim dtPreLotWarehouseDel As DataTable = oPO.GetBlankLotWarehouse
        Dim dtPreStockCardsUpdate As DataTable = oPO.GetBlankStockCards
        Dim dtPreStockCardsDel As DataTable = oPO.GetBlankStockCards
        Dim dtPreReceiveDetailUpdate As DataTable = oS.GetBlankDetailDT
        Dim dtPreLotForUpdateLotID0 As DataTable = oPO.GetBlankLot '
        '--END ประกาศ DataTable เพื่อไว้ใส่ข้อมูล ก่อนนำไปInsert ------

        Dim _mydrAll() As DataRow = Nothing
        Dim _mydtLot_Distinct As DataTable = Nothing
        Dim _mydtWH_Distinct As DataTable = Nothing
        Dim _mydr As DataRow = Nothing

        _mydtLot_Distinct = New DataView(dtReceiveDetailGroupBy, "", "LotID", DataViewRowState.CurrentRows).ToTable(True, "LotID")

        For i As Integer = 0 To _mydtLot_Distinct.Rows.Count - 1
            '------------- Lot ---------------------------------
            _LotID = _mydtLot_Distinct(i)("LotID")
            _QtyInReceiveByLotID = FormatNumber(dtReceiveDetailGroupBy.Compute("SUM(Quantity)", "LotID=" & _LotID), 4) 'ต้องเอาจำนวน ทั้งหมดที่อยู่ใน LotID นี้ เพราะ Table Lot จะไม่มี WHID 
            _mydrAll = Nothing : _mydr = Nothing
            _mydrAll = dtLot.Select("LotID = " & _LotID)
            If _mydrAll.Length > 0 Then
                If _QtyInReceiveByLotID = _mydrAll(0)("Quantity") And _QtyInReceiveByLotID = _mydrAll(0)("AmountInStock") Then ' ถ้าที่เรามี เท่ากับ Quantity และ AmountInStock แสดงว่าถ้าเอาไปลบมันจะ 0 ดังนั้นจึงต้องลบไปเลย
                    _mydr = dtPreLotDel.NewRow
                    _mydr("LotID") = _LotID
                    dtPreLotDel.Rows.Add(_mydr)
                ElseIf _QtyInReceiveByLotID < _mydrAll(0)("Quantity") And _QtyInReceiveByLotID < _mydrAll(0)("AmountInStock") Then
                    _mydr = dtPreLotUpdate.NewRow
                    _mydr("LotID") = _LotID
                    _mydr("Quantity") = _QtyInReceiveByLotID 'เอาค่าไป ลบ ออกจาก Quantity
                    _mydr("AmountInStock") = _QtyInReceiveByLotID 'เอาค่าไป ลบ ออกจาก AmountInStock
                    dtPreLotUpdate.Rows.Add(_mydr)
                End If
            End If
            '------------- LotWarehouse ---------------------------------
            'เอา LotID มาหา ว่ามี WHID กี่แถว ** DataTable mydtReceiveDetail มี LotID และ WHID และ Quatity ที่จะนำไปหักลบ
            _mydtWH_Distinct = New DataView(dtReceiveDetail, "LotID = " & _LotID, "WHID", DataViewRowState.CurrentRows).ToTable(True, "WHID")
            If _mydtWH_Distinct.Rows.Count > 0 Then
                For Each drW As DataRow In _mydtWH_Distinct.Rows
                    _WHID = drW("WHID")
                    '-------------      StockCards ---------------------------------
                    _mydrAll = Nothing : _mydr = Nothing ' StockCards ต้องดูที่ DocDate ด้วย เนื่องจาก ตอนรับเข้า อาจมีเลข LotID เดียวแต่ รับเข้าหลายวัน และ"วันที่จะไม่ซ้ำกัน" 
                    _mydrAll = dtSCLotQty.Select("LotID = " & _LotID & " AND DocDate = '" & ReceiveDate & "' AND WHID = '" & _WHID & "'")
                    If _mydrAll.Length > 0 Then
                        _mydr = dtPreStockCardsDel.NewRow ' เป็นการ Delete อย่างเดียว เพราะตอน รับเข้าก็มีแต่ Insert อย่างเดียว
                        _mydr("LotID") = _LotID
                        _mydr("DocDate") = ReceiveDate
                        _mydr("WHID") = _WHID
                        dtPreStockCardsDel.Rows.Add(_mydr)
                    End If
                    '-------------END   StockCards ---------------------------------
                    ' Qty ใน PurchaseReceiveDetail ที่มี LotID , WHID ตรงกัน แล้วเอาจำนวนมาเปลียบเทียบกัน กับ LotWarehouse ที่updatestock ไปแล้ว
                    _QtyInReceiveByLotID_WHID = New DataView(dtReceiveDetail, "LotID = " & _LotID & "AND WHID = '" & _WHID & "'", "", DataViewRowState.CurrentRows).ToTable.Compute("SUM(Quantity)", "")
                    _mydrAll = Nothing : _mydr = Nothing
                    _mydrAll = dtLotWH.Select("LotID = " & _LotID & "AND WHID = '" & _WHID & "'", "", DataViewRowState.CurrentRows)
                    If _mydrAll.Length > 0 Then
                        If _QtyInReceiveByLotID_WHID = _mydrAll(0)("Quantity") Then
                            _mydr = dtPreLotWarehouseDel.NewRow
                            _mydr("LotID") = _LotID
                            _mydr("WHID") = _WHID
                            dtPreLotWarehouseDel.Rows.Add(_mydr)
                        ElseIf _QtyInReceiveByLotID_WHID < _mydrAll(0)("Quantity") Then
                            _mydr = dtPreLotWarehouseUpdate.NewRow
                            _mydr("LotID") = _LotID
                            _mydr("WHID") = _WHID
                            _mydr("Quantity") = _QtyInReceiveByLotID_WHID 'เอาค่าไป หักลบ ออกจาก Quantity ที่อยู่ใน WHID นี้
                            dtPreLotWarehouseUpdate.Rows.Add(_mydr)
                        End If
                    End If
                Next
            End If  ' END _mydtWH_Distinct.Rows.Count > 0 Then
            '-------------END LotWarehouse ---------------------------------

        Next

        ''''''''''''''''  ขั้นตอนการ Rollback '''''''''''''''''''''''''''''''''''''''
        Dim conn As SqlConnection = DBConnection.connection
        conn.Open()
        Dim transaction As SqlTransaction = conn.BeginTransaction()
        Try
            oS = New clsPurchaseReceive(conn, transaction)
            oPO = New clsPurchaseLocal(conn, transaction)
            '***********  Lot ****************************************
            For Each _r As DataRow In dtPreLotDel.Rows
                oPO.DeleteLotByID(_r("LotID"))
            Next
            For Each _r As DataRow In dtPreLotUpdate.Rows
                oPO.UpdateLot(_r("LotID"), _r("Quantity"), "-")
            Next
            '***************************************************
            '************* Update LotID **************************************
            dtPreLotForUpdateLotID0.Merge(dtPreLotDel)
            dtPreLotForUpdateLotID0.Merge(dtPreLotUpdate)
            dtPreLotForUpdateLotID0 = New DataView(dtPreLotForUpdateLotID0, "", "LotID", DataViewRowState.CurrentRows).ToTable(True, "LotID")
            For Each _r As DataRow In dtPreLotForUpdateLotID0.Rows 'ถ้าเกิด Lot ลบทิ้ง ต้องแก้ LotID ให้เป็น 0 ใส่ใน DetailPurchasing 
                dtReceiveDetailItemNo = New DataView(dtReceiveDetail, "LotID=" & _r("LotID"), "", DataViewRowState.CurrentRows).ToTable(True, "ItemNo")
                For Each _rr As DataRow In dtReceiveDetailItemNo.Rows 'วน Update ตาม ItemNo
                    oPO.UpdatePurchaseOrderDetail("LotID1", 0, hidPOID.Value, hidRID.Value, _rr("ItemNo")) 'เอา LotID กลับไป Update Table [PurchaseOrderDetail]
                    oS.UpdateLot(ReceiveID, _rr("ItemNo"), 0, "") 'เอา LotID 0 กลับไป Update Table [ReceiveDetail]
                Next
            Next
            '***************************************************
            '************* Warehouse **************************************
            For Each _r As DataRow In dtPreLotWarehouseDel.Rows
                oPO.DeleteLotWareHouse(_r("LotID"), _r("WHID"))
            Next
            For Each _r As DataRow In dtPreLotWarehouseUpdate.Rows
                oPO.UpdateLotWareHouse(_r("LotID"), _r("WHID"), _r("Quantity"), "-")
            Next
            '***************************************************
            '************* StockCards **************************************
            For Each _r As DataRow In dtPreStockCardsDel.Rows
                oPO.DeleteStockCard(_r("LotID"), thisCluster, _r("DocDate"), _r("WHID"))
            Next
            '***************************************************
            If dtPreStockCardsDel.Rows.Count > 0 Then 'อย่างน้อยที่ Table StockCards ต้องมีการลบ 
                oS.UpdateActiveStatus(ReceiveID, False) 'update ที่ Table Receive เพื่อให้รู้ว่า การรับเข้ารายการนี้ Rolback แล้ว
                oPO.UpdateRollBackPurchaseOrder(hidPOID.Value, hidRID.Value) 'ไปเคลียร์ UpdateStock ที่ PO
            End If

            ' Document Trace
            Dim BL As New DocumentTraceBL(conn)
            BL.Transaction = transaction
            BL.Insert(New DocumentTraceClass(0, "P/O", hidPOID.Value, hidPOID.Value & "R" & hidRID.Value, Session("UserName"), Now, "R"))
            transaction.Commit()
            ExcuteSuccess = True
        Catch ex As Exception
            transaction.Rollback()
            Throw ex
        Finally
            transaction = Nothing
            conn.Close()
        End Try

        Return ExcuteSuccess


    End Function

    Private Function ApproveProcess(ByVal e As System.Web.UI.WebControls.RepeaterCommandEventArgs) As Boolean
        Dim ReceiveID As String = e.CommandArgument
        Dim ExcuteSuccess As Boolean = False
        Dim conn As SqlConnection = DBConnection.connection
        conn.Open()
        Dim transaction As SqlTransaction = conn.BeginTransaction()
        Try
            Dim oReceive As New clsPurchaseReceive(conn, transaction)
            oReceive.UpdateApprove(ReceiveID, True, Session("UserName"), Now)

            Dim BL As New DocumentTraceBL(conn)
            BL.Transaction = transaction
            BL.Insert(New DocumentTraceClass(0, "P/O", hidPOID.Value, Trim(hidPOID.Value) & "R" & Trim(hidRID.Value), Session("UserName"), Now, "G"))
            transaction.Commit()
            ExcuteSuccess = True
        Catch ex As Exception
            transaction.Rollback()
            Throw ex
        Finally
            transaction = Nothing
            conn.Close()
        End Try

        Return ExcuteSuccess
    End Function
    Private Function CheckProcess(ByVal e As System.Web.UI.WebControls.RepeaterCommandEventArgs) As Boolean
        Dim ReceiveID As String = e.CommandArgument
        Dim ExcuteSuccess As Boolean = False
        Dim conn As SqlConnection = DBConnection.connection
        conn.Open()
        Dim transaction As SqlTransaction = conn.BeginTransaction()
        Try
            Dim oReceive As New clsPurchaseReceive(conn, transaction)
            oReceive.UpdateCheck(ReceiveID, True, Session("UserName"), Now)

            Dim BL As New DocumentTraceBL(conn)
            BL.Transaction = transaction
            BL.Insert(New DocumentTraceClass(0, "P/O", hidPOID.Value, Trim(hidPOID.Value) & "R" & Trim(hidRID.Value), Session("UserName"), Now, "K"))
            transaction.Commit()
            ExcuteSuccess = True
        Catch ex As Exception
            transaction.Rollback()
            Throw ex
        Finally
            transaction = Nothing
            conn.Close()
        End Try

        Return ExcuteSuccess
    End Function
    Private Function UpdateStockProcess(ByVal e As System.Web.UI.WebControls.RepeaterCommandEventArgs) As Boolean
        Dim ReceiveID As String = e.CommandArgument
        Dim ExcuteSuccess As Boolean = False

        Dim clsPurchaseLocal_ForGetID = New clsPurchaseLocal(DBConnection.connection)
        Dim LotID As Integer = clsPurchaseLocal_ForGetID.FindLotID
        Dim litReceiveDate As Literal = e.Item.FindControl("litReceiveDate")
        Dim _ReceiveDate As Date = Date.ParseExact(litReceiveDate.Text, dateFormat, Nothing)
        Dim _LastLotSupplier As Integer = clsPurchaseLocal_ForGetID.LastLotSupplier(_ReceiveDate)

        Dim _LotShipment As String = lLotShipment.Text 'hidPOID.Value 'ถ้าไม่มี LotShipment ให้เอา  POID  
        Dim SupplierCertificate As String = String.Empty
        If DBConnection.poCompany = "PP" Then
            SupplierCertificate = "http://pinepacific/Product/"
        ElseIf DBConnection.poCompany = "PIM" Then
            SupplierCertificate = "http://pim/Product/"
        ElseIf DBConnection.poCompany = "PM" Then
            SupplierCertificate = "http://pinepacific/MProduct/"
        ElseIf DBConnection.poCompany = "PS" Then
            SupplierCertificate = "http://pinepacific/Product/"
            '_LotShipment = lLotShipment.Text
        End If

        '--------------     Declear Variable In Loop --------------------
        Dim _ProductID As String = "", _ProductName As String = "", _PurchaseID As Integer = 0, _Unit As String = "", _Currency As String = "", _Per As String = "", _UnitCostBaht As Double = 0
        Dim _H_Quality1 As String = "", _H_Quality2 As String = "", _H_Quality3 As String = "", _H_Quality4 As String = "", _H_Quality5 As String = "", _H_Quality6 As String = "", _H_Quality7 As String = "", _H_Quality8 As String = "", _H_Quality9 As String = "", _H_QualityA As String = ""
        Dim _SUM_STO_Quantity As Double = 0, _SUM_STO_Quantity_ByWH As Double = 0, _SUM_STO_Quantity_ByLoc As Double = 0, _LotSupplier_Current As String = ""
        Dim _dtReceiveDetail As New DataTable, _dtReceiveDetail_ByWH As New DataTable, _dtReceiveDetail_ByLoc As New DataTable
        Dim _SUM_STO_Quantity_Prev As Double = 0, o_SUM_STO_Quantity_Prev As Object
        Dim _TotalQty As Double = 0, _LotIDPrev As Integer = 0
        Dim _drExistWH() As DataRow
        Dim _drLot As DataRow, _drLotWH As DataRow, _drLotLoc As DataRow, _drReceive As DataRow, _drStockCards As DataRow
        Dim _NoInPO As Integer = 0, _NetUnitCost As Double = 0, _LotID_Current As Integer = 0

        '--------------END Declear Variable --------------------

        '-------------------- Prepare Data ------------------------------------
        Dim connPre As SqlConnection = DBConnection.connection
        connPre.Open()
        Dim oS As New clsPurchaseReceive(connPre)
        Dim oDP As New clsPurchaseLocal(connPre)
        Dim dtReceive As DataTable = oS.GetReceive(ReceiveID)
        Dim dtReceiveDetail As DataTable = oS.GetReceiveDetail(ReceiveID)
        Dim dtReceiveDetailUpdated As DataTable = oS.GetReceiveDetailByPO(hidPOID.Value, hidRID.Value, "1") 'ข้อมูลทั้งหมดของ Receive ที่เป็นของ PO นี้ ที่ UpdateStockไปแล้ว
        Dim dtPoDetail As DataTable = oDP.GetDetailedPurchasingByReceiveID(ReceiveID) 'DetailedPurchasing ซึ่งเกี่ยวข้องกับ ReceiveID นี้ทั้งหมด
        connPre.Close()
        '----- ประกาศ DataTable เพื่อไว้ใส่ข้อมูล ก่อนนำไปInsert ------
        Dim dtPreLotInsert As DataTable = oDP.GetBlankLot
        Dim dtPreLotUpdate As DataTable = oDP.GetBlankLot
        Dim dtPreLotWarehouseInsert As DataTable = oDP.GetBlankLotWarehouse
        Dim dtPreLotWarehouseUpdate As DataTable = oDP.GetBlankLotWarehouse
        Dim dtPreStockCards As DataTable = oDP.GetBlankStockCards
        Dim dtPreReceiveDetailUpdate As DataTable = oS.GetBlankDetailDT
        '--END ประกาศ DataTable เพื่อไว้ใส่ข้อมูล ก่อนนำไปInsert ------
        Try
            For Each rPoDetail As DataRow In dtPoDetail.Rows
                _NoInPO = rPoDetail("No")
                _NetUnitCost = Utility.Divide(rPoDetail("Amount") - rPoDetail("SharingDisCount"), Utility.ConvertNumberObject(rPoDetail("TotalQty"))) 'Utility.ConvertNumberObject(row("TotalQty"))
                _TotalQty = rPoDetail("TotalQty") ' จำนวน ใน PO  ที่รายการนี้  (No)
                _ProductID = rPoDetail("ProductID")
                _PurchaseID = rPoDetail("PurchaseID")
                _ProductName = rPoDetail("ProductName")
                _Unit = rPoDetail("Unit")
                _Currency = rPoDetail("Currency")
                _Per = rPoDetail("Per")
                If rPoDetail("Currency") = "Baht" Then : _UnitCostBaht = _NetUnitCost : Else : _UnitCostBaht = 0 : End If
                _H_Quality1 = rPoDetail("H_Quality1").ToString : _H_Quality2 = rPoDetail("H_Quality2").ToString : _H_Quality3 = rPoDetail("H_Quality3").ToString : _H_Quality4 = rPoDetail("H_Quality4").ToString : _H_Quality5 = rPoDetail("H_Quality5").ToString
                _H_Quality6 = rPoDetail("H_Quality6").ToString : _H_Quality7 = rPoDetail("H_Quality7").ToString : _H_Quality8 = rPoDetail("H_Quality8").ToString : _H_Quality9 = rPoDetail("H_Quality9").ToString : _H_QualityA = rPoDetail("H_QualityA").ToString
                _LotIDPrev = 0 : _LotID_Current = 0 : _LotSupplier_Current = "" : _drExistWH = Nothing
                _SUM_STO_Quantity_Prev = 0 'เคลียร์ ค่า

                If dtReceiveDetail.Rows.Count > 0 Then 'No ใน Table DetailPurchasing = ItemNo ใน Table ReceiveDetail
                    _dtReceiveDetail = New DataView(dtReceiveDetail, "ItemNo  = " & _NoInPO, "", DataViewRowState.CurrentRows).ToTable
                    If _dtReceiveDetail.Rows.Count > 0 Then : _SUM_STO_Quantity = _dtReceiveDetail.Compute("SUM(Quantity)", "") : End If
                    'If _dtReceiveDetail.Rows.Count > 0 Then : _LotSupplier_Current = _dtReceiveDetail.Rows(0)("LotSupplier") : End If
                End If
                If _SUM_STO_Quantity <= 0 Then : Exit Try : End If
                '--------------     หา จำนวน ใน PO ของรายการนี้ มาเทียบกับ ใน Table PurchaseReceive (แต่ต้อง Sum มาให้ตรงกับรายการเดียวกัย PO) ถ้าใน Receive เกิน ให้เตือน ---------
                If dtReceiveDetailUpdated.Rows.Count > 0 Then 'ถ้ามี การ Updated Stock ไปแล้วบางส่วน 
                    o_SUM_STO_Quantity_Prev = dtReceiveDetailUpdated.Compute("SUM(Quantity)", "ItemNo=" & _NoInPO)
                    If o_SUM_STO_Quantity_Prev IsNot DBNull.Value Then
                        _SUM_STO_Quantity_Prev = o_SUM_STO_Quantity_Prev ' SUM จำนวนทั้งหมด ที่ UpdateStockไปแล้ว  ที่รายการนี้  ItemNo 
                        _LotIDPrev = dtReceiveDetailUpdated.Select("ItemNo=" & _NoInPO, "")(0)("LotID") 'ถ้า PO No เดียวกัน จะได้ LotID เดียวกัน จึงใช้แค่ row 0 
                        _LotSupplier_Current = dtReceiveDetailUpdated.Select("ItemNo=" & _NoInPO, "")(0)("LotSupplier")
                    End If
                End If
                If (_SUM_STO_Quantity_Prev + _SUM_STO_Quantity) > _TotalQty Then ' (SUMจำนวนทั้งหมด ที่ UpdateStockไปแล้ว) + (SUMจำนวนทั้งหมด ที่กำลังจะ UpdateStock) ต้องห้ามเกินจำนวน ในPO
                    ShowMessage("Can not update stock  because Qty. of  " & _ProductName & " more than PO. ")
                    ExcuteSuccess = False
                    Exit Try
                End If
                '--------------END หา จำนวน ใน PO ของรายการนี้ มาเทียบกับ ใน Table purchasReceive (แต่ต้อง Sum มาให้ตรงกับรายการเดียวกัย PO) ถ้าใน Receive เกิน ให้เตือน ---------
                _drLot = Nothing : _drReceive = Nothing : _drLotWH = Nothing : _drLotLoc = Nothing

                If _LotIDPrev > 0 Then 'ถ้ามี LotID แล้ว ให้เอา Qty ไปบวกเพิ่ม
                    _LotID_Current = _LotIDPrev
                    _drLot = dtPreLotUpdate.NewRow
                    _drLot("LotID") = _LotID_Current
                    _drLot("Quantity") = _SUM_STO_Quantity
                    dtPreLotUpdate.Rows.Add(_drLot)
                Else 'ถ้าไม่เคยมี LotID มาก่อน แสดงว่า ต้องเพิ่ม 
                    LotID += 1
                    _LastLotSupplier += 1
                    _LotID_Current = LotID
                    _LotSupplier_Current = _ReceiveDate.AddYears(543).ToString("yy") & "-" & _ReceiveDate.ToString("MM") & "-" & _ReceiveDate.ToString("dd") & "-" & _LastLotSupplier.ToString.PadLeft(3, "0") 'LotSupplier ใช้ระบบ Run User ไม่ต้องกรอกแล้ว
                    _drLot = dtPreLotInsert.NewRow
                    _drLot("LotID") = _LotID_Current
                    _drLot("ProductID") = _ProductID
                    _drLot("SupplierCertificate") = SupplierCertificate & rPoDetail("ProductID") & "/Lot/" & LotID & ".pdf"
                    _drLot("PurchaseID") = _PurchaseID
                    _drLot("DateOrder") = lblDateOrder.Text
                    _drLot("Quantity") = _SUM_STO_Quantity
                    _drLot("Unit") = _Unit
                    _drLot("VesselName") = ""
                    _drLot("DateInStock") = litReceiveDate.Text
                    _drLot("UnitCost") = _NetUnitCost
                    _drLot("AmountInStock") = _SUM_STO_Quantity
                    _drLot("SupplierID") = hidSupplierID.Value
                    _drLot("LotSupplier") = _LotSupplier_Current
                    _drLot("LotShipment") = _LotShipment
                    _drLot("MUnit") = _Currency
                    _drLot("Per") = _Per
                    _drLot("Multiplier") = 1 '_NetUnitCost
                    _drLot("Account") = hidAccount.Value
                    _drLot("UnitCostBaht") = _UnitCostBaht
                    _drLot("H_Quality1") = _H_Quality1 : _drLot("H_Quality2") = _H_Quality2 : _drLot("H_Quality3") = _H_Quality3 : _drLot("H_Quality4") = _H_Quality4 : _drLot("H_Quality5") = _H_Quality5
                    _drLot("H_Quality6") = _H_Quality6 : _drLot("H_Quality7") = _H_Quality7 : _drLot("H_Quality8") = _H_Quality8 : _drLot("H_Quality9") = _H_Quality9 : _drLot("H_QualityA") = _H_QualityA
                    dtPreLotInsert.Rows.Add(_drLot)
                End If

                _drReceive = dtPreReceiveDetailUpdate.NewRow  'ถ้าเกิด Lot ใหม่ ต้องเอา ข้อมูลกลับไป ใส่ใน ReceiveDetail และ DetailPurchasing 
                _drReceive("ReceiveID") = ReceiveID
                _drReceive("ItemNo") = _NoInPO
                _drReceive("LotID") = _LotID_Current
                _drReceive("LotSupplier") = _LotSupplier_Current
                dtPreReceiveDetailUpdate.Rows.Add(_drReceive)


                '------ Warehouse -----------------
                _dtReceiveDetail_ByWH = New DataView(_dtReceiveDetail, "", "Quantity DESC", DataViewRowState.CurrentRows).ToTable(True, "WHID")
                Dim myWHID As String = ""
                For Each drWH As DataRow In _dtReceiveDetail_ByWH.Rows 'WHID ซึ่ง Distinct แล้ว
                    myWHID = drWH("WHID").ToString
                    _SUM_STO_Quantity_ByWH = _dtReceiveDetail.Compute("SUM(Quantity)", "WHID='" & myWHID & "'")
                    '-----      StockCards ------------ 
                    _drStockCards = dtPreStockCards.NewRow
                    _drStockCards("ProductID") = _ProductID
                    _drStockCards("ProductName") = _ProductName
                    _drStockCards("DocDate") = litReceiveDate.Text
                    _drStockCards("cluster") = thisCluster
                    _drStockCards("DocID") = ReceiveID 'hidPOID.Value
                    _drStockCards("DocNo") = ReceiveID 'hidPOID.Value
                    _drStockCards("RefID") = hidSupplierID.Value
                    _drStockCards("RefName") = lblSupplier.Text
                    _drStockCards("LotShipment") = _LotShipment
                    _drStockCards("LotID") = _LotID_Current
                    _drStockCards("Quantity") = _SUM_STO_Quantity_ByWH
                    _drStockCards("Unit") = _Unit
                    _drStockCards("Price") = _NetUnitCost
                    _drStockCards("Currency") = _Currency
                    _drStockCards("UnitCostBaht") = _UnitCostBaht
                    _drStockCards("SupplierID") = hidSupplierID.Value
                    _drStockCards("SupplierName") = lblSupplier.Text
                    _drStockCards("CostingComplete") = 0
                    _drStockCards("Account") = hidAccount.Value
                    _drStockCards("WHID") = myWHID
                    dtPreStockCards.Rows.Add(_drStockCards)
                    '----- END  StockCards ------------ 

                    _drExistWH = dtReceiveDetailUpdated.Select(
                    "ItemNo = " & _NoInPO & " AND WHID='" & myWHID & "'", "WHID", DataViewRowState.CurrentRows
                    )
                    If _drExistWH.Length = 0 Then
                        _drLotWH = dtPreLotWarehouseInsert.NewRow
                        _drLotWH("LotID") = _LotID_Current
                        _drLotWH("WHID") = myWHID
                        _drLotWH("Quantity") = _SUM_STO_Quantity_ByWH
                        dtPreLotWarehouseInsert.Rows.Add(_drLotWH)
                    Else 'ถ้าเคย updated stock แล้วมีข้อมูลใน LotWarehouse แล้ว ให้ + จำนวนเพิมไป
                        _drLotWH = dtPreLotWarehouseUpdate.NewRow
                        _drLotWH("LotID") = _drExistWH(0)("LotID")
                        _drLotWH("WHID") = myWHID
                        _drLotWH("Quantity") = _SUM_STO_Quantity_ByWH
                        dtPreLotWarehouseUpdate.Rows.Add(_drLotWH)
                    End If
                Next
                '------END Warehouse -----------------
            Next

            ExcuteSuccess = True

        Catch ex As Exception
            ExcuteSuccess = False
            Throw ex
        Finally

        End Try
        '--------------------END Prepare Data ------------------------------------

        If ExcuteSuccess = False Then : Return ExcuteSuccess : End If ' ถ้ามี Error ข้างบน ไม่ต้อง Update Lot เลย


        Dim conn As SqlConnection = DBConnection.connection
        conn.Open()
        Dim transaction As SqlTransaction = conn.BeginTransaction()
        Try
            Dim oReceive As New clsPurchaseReceive(conn, transaction)
            Dim oPO = New clsPurchaseLocal(conn, transaction)
            '***********  Lot ****************************************
            For Each _r As DataRow In dtPreLotInsert.Rows
                oPO.InsertLot(_r("LotID"), _r("ProductID"), _r("SupplierCertificate"), _r("PurchaseID"), _r("DateOrder"),
                                      _r("Quantity"), _r("Unit"), _r("VesselName"), _r("DateInStock"), _r("UnitCost"), _r("AmountInStock"),
                                     _r("SupplierID"), _r("LotSupplier"), _r("LotShipment"), _r("MUnit"), _r("Per"),
                                       _r("Multiplier"), _r("Account"), _r("UnitCostBaht"),
                                      _r("H_Quality1"), _r("H_Quality2"), _r("H_Quality3"), _r("H_Quality4"), _r("H_Quality5"), _r("H_Quality6"), _r("H_Quality7"), _r("H_Quality8"), _r("H_Quality9"), _r("H_QualityA") _
                                      , "")
            Next
            For Each _r As DataRow In dtPreLotUpdate.Rows
                oPO.UpdateLot(_r("LotID"), _r("Quantity"), "+")
            Next
            '***************************************************
            '************* Update LotID **************************************
            For Each _r As DataRow In dtPreReceiveDetailUpdate.Rows 'ถ้าเกิด Lot ใหม่ ต้องเอา ข้อมูลกลับไป ใส่ใน ReceiveDetail และ DetailPurchasing 
                oPO.UpdatePurchaseOrderDetail("LotID1", _r("LotID"), hidPOID.Value, hidRID.Value, _r("ItemNo")) 'เอา LotID กลับไป Update Table [PurchaseOrderDetail]
                oReceive.UpdateLot(_r("ReceiveID"), _r("ItemNo"), _r("LotID"), _r("LotSupplier")) 'เอา LotID กลับไป Update Table [ReceiveDetail]
            Next
            '***************************************************
            '************* Warehouse **************************************
            For Each _r As DataRow In dtPreLotWarehouseInsert.Rows
                oPO.InsertLotWareHouse(_r("LotID"), _r("WHID"), _r("Quantity"))
            Next
            For Each _r As DataRow In dtPreLotWarehouseUpdate.Rows
                oPO.UpdateLotWareHouse(_r("LotID"), _r("WHID"), _r("Quantity"), "+")
            Next
            '***************************************************
            '************* StockCards **************************************
            For Each _r As DataRow In dtPreStockCards.Rows
                oPO.InsertStockCard(_r("ProductID"), _r("ProductName"), _r("DocDate"), _r("cluster"), _r("DocID"), _r("DocNo"),
                                                     _r("RefID"), _r("RefName"), _r("LotShipment"),
                                                    _r("LotID"),
                                                     _r("Quantity"),
                                                    _r("Unit"), _r("Price"), _r("Currency"), _r("UnitCostBaht"),
                                                    _r("SupplierID"), _r("SupplierName"), _r("CostingComplete"), _r("Account"), _r("WHID"))
            Next
            '***************************************************
            oReceive.UpdateActiveStatus(ReceiveID, True) 'update ที่ table PurchaseReceive เพื่อให้รู้ว่า การรับเข้ารายการนี้ เสร็จแล้ว


            '---------------- มาเช็คว่า รับเข้าครบ หรือยัง ถ้าครบจะไป updatestock = 1 ที่ Purchasing ---------------------------------------
            Dim dtPO As DataTable = oPO.GetPurchaseOrderDetail(hidPOID.Value, hidRID.Value)
            dtReceiveDetailUpdated = oReceive.GetReceiveDetailByPO(hidPOID.Value, hidRID.Value, "1")
            Dim RowsOfFullReceive As Integer = 0
            For Each r As DataRow In dtPO.Rows
                _NoInPO = r("No")
                _TotalQty = r("TotalQty")
                _SUM_STO_Quantity_Prev = 0
                If dtReceiveDetailUpdated.Rows.Count > 0 Then 'ถ้ามี การ Updated Stock ไปแล้วบางส่วน 
                    o_SUM_STO_Quantity_Prev = dtReceiveDetailUpdated.Compute("SUM(Quantity)", "ItemNo=" & _NoInPO)
                    If o_SUM_STO_Quantity_Prev IsNot DBNull.Value Then
                        _SUM_STO_Quantity_Prev = o_SUM_STO_Quantity_Prev ' SUM จำนวนทั้งหมด ที่ UpdateStockไปแล้ว  ที่รายการนี้  ItemNo 
                    End If
                End If
                If _TotalQty = _SUM_STO_Quantity_Prev Then
                    RowsOfFullReceive += 1
                End If
            Next
            If dtPO.Rows.Count = RowsOfFullReceive Then
                oPO.UpdatePurchasing(hidPOID.Value, hidRID.Value, _LotShipment)
            End If
            '----------------END มาเช็คว่า รับเข้าครบ หรือยัง ถ้าครบจะไป updatestock = 1 ที่ Purchasing ---------------------------------------
            ' Document Trace
            Dim BL As New DocumentTraceBL(conn)
            BL.Transaction = transaction
            BL.Insert(New DocumentTraceClass(0, "P/O", hidPOID.Value, Trim(hidPOID.Value) & "R" & Trim(hidRID.Value), Session("UserName"), Now, "U"))
            transaction.Commit()
            ExcuteSuccess = True
        Catch ex As Exception
            transaction.Rollback()
            Throw ex
        Finally
            transaction = Nothing
            conn.Close()
        End Try

        Return ExcuteSuccess
    End Function

    Private Function DelProcess(ByVal e As System.Web.UI.WebControls.RepeaterCommandEventArgs) As Boolean
        Dim ReceiveID As String = e.CommandArgument
        Dim ExcuteSuccess As Boolean = False
        Dim conn As SqlConnection = DBConnection.connection
        conn.Open()
        Dim transaction As SqlTransaction = conn.BeginTransaction()
        Try
            Dim oReceive As New clsPurchaseReceive(conn, transaction)
            ' Delete All 
            oReceive.DeleteReceive(ReceiveID)
            oReceive.DeleteReceiveDetail(ReceiveID)
            '------------
            ' Document Trace
            Dim BL As New DocumentTraceBL(conn)
            BL.Transaction = transaction
            BL.Insert(New DocumentTraceClass(0, "P/O", hidPOID.Value, Trim(hidPOID.Value) & "R" & Trim(hidRID.Value), Session("UserName"), Now, "I"))
            transaction.Commit()
            ExcuteSuccess = True
        Catch ex As Exception
            transaction.Rollback()
            Throw ex
        Finally
            transaction = Nothing
            conn.Close()
        End Try
        Return ExcuteSuccess
    End Function

    Protected Sub btBack_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btBack.Click
        Response.Redirect("PurchasingView.aspx?btMode=View&cFind=" & hidPOID.Value & "&RID=" & hidRID.Value)
    End Sub
End Class