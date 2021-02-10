Imports System.Data
Imports PurchaseLocalData
Imports PurchaseLocalStock
Imports System.Data.SqlClient
Imports PINE.Common.DocumentTrace.BL
Imports PINE.Common.DocumentTrace.Data

Partial Public Class PurchasingReceiveEntry
    Inherits System.Web.UI.Page

    Protected Friend _isQuotation As Boolean
    Protected Friend _isInvoice As Boolean
    Protected Friend _isTaxInvoice As Boolean
    Protected Friend _isBilling As Boolean
    Protected Friend _isReceipt As Boolean

    Public dtWH As New DataTable
    Public dtReceiveByPO As New DataTable
    Public dtReceiveDetail As DataTable
    Public dtPoDetail As DataTable
    Dim thisCluster As String = "2P"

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

                If DBConnection.companyCode = "PiM" Then lblCompany.Text = row("Company").ToString

            Next

            Dim clsUser As New clsUser(DBConnection.connection)
            Dim dtUser As DataTable = clsUser.GetUser
            With ddlReceiveBy
                .DataSource = dtUser
                .DataTextField = "UserName"
                .DataValueField = "UserName"
                .DataBind()
                If Session("UserName") IsNot Nothing Then
                    Dim drExist() As DataRow = dtUser.Select("UserName = '" & Session("UserName").ToString & "'") 'New DataView(dtUser, , "", DataViewRowState.CurrentRows)
                    If drExist.Length > 0 Then
                        .SelectedValue = Session("UserName")
                    End If
                End If

            End With

            If hidMode.Value.Trim.ToLower = "add" Then
                txtReceiveDate.Text = Date.Now.ToString("dd MMM yyyy")
            End If

            Dim ReceiveID As String = HidReceiveID.Value.Trim
            Dim oS As New clsPurchaseReceive(DBConnection.connection)
            dtReceiveByPO = oS.GetReceiveDetailByPO(hidPOID.Value, hidRID.Value) ' ดึงมาเพื่อดูว่า ทั้ง POID นี้ ที่ Add เข้า Receive ไปมีอะไรบ้าง เพื่อมาเทียบจำนวน และลบกับจำวนเต็มใน PO
            dtReceiveDetail = New DataTable
            If ReceiveID = "0" Or ReceiveID = "" Then : Exit Try : End If
            Dim dtReceive As DataTable = oS.GetReceive(ReceiveID)
            dtReceiveDetail = oS.GetReceiveDetail(ReceiveID)
            If dtReceive.Rows.Count = 0 Then : Exit Try : End If
            With dtReceive.Rows(0)
                txtReceiveDate.Text = CDate(.Item("ReceiveDate")).ToString("dd MMM yyyy")
                Dim drExist() As DataRow = dtUser.Select("UserName = '" & .Item("ReceiveBy").ToString & "'")
                If drExist.Length > 0 Then : ddlReceiveBy.SelectedValue = .Item("ReceiveBy").ToString : End If
            End With
            txtReceiveID.Text = ReceiveID
        Catch ex As Exception
            Throw ex
        End Try
    End Sub
#End Region

#Region "Stock DataGrid"

    Private Sub BindingDetail()
        'Get WH  DDL In Repeater
        Dim oWHLocation As New clsWHLocation(DBConnection.connection)
        dtWH = oWHLocation.GetWH()
        dtPoDetail = LoadDetailPurchasing()
        rptReceive.DataSource = dtPoDetail
        rptReceive.DataBind()
    End Sub

    Private Function LoadDetailPurchasing() As DataTable
        Try
            Dim clsPurchaseLocal As New clsPurchaseLocal(DBConnection.connection)
            Dim dt As New DataTable
            dt = clsPurchaseLocal.GetPurchaseOrderDetail(hidPOID.Value, hidRID.Value)
            Return dt
        Catch ex As Exception
            Throw ex
        End Try
    End Function



    Private Sub rptReceive_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.RepeaterItemEventArgs) Handles rptReceive.ItemDataBound
        If e.Item.ItemType = ListItemType.Item Or e.Item.ItemType = ListItemType.AlternatingItem Then
            Dim PO_ItemNo As Integer = e.Item.DataItem("No")
            Dim InReceiveQty As Object
            Dim TotalQtyInPO As Double = e.Item.DataItem("TotalQty")
            Dim drReceiveDetail() As DataRow
            For i As Integer = 1 To 5 'Todo :ตอนนี้รับเข้าได้ 5 แถว มีControls อยู่ 5 ตัว
                Dim ddlReceiveWHID As DropDownList = e.Item.FindControl("ddlReceiveWHID" & i)
                Dim txtReceiveQuantity As TextBox = e.Item.FindControl("txtReceiveQuantity" & i)
                Dim txtReceiveNote As TextBox = e.Item.FindControl("txtReceiveNote" & i)
                Dim txtLotSupplier As TextBox = e.Item.FindControl("txtLotSupplier1") ' & i)
                'Binding ค่าใส่  ddlReceiveWHID เช่นค่า STO,MN,PD ..
                LoadDDLInRepeater(ddlReceiveWHID, dtWH, "WHID", "WHID")

                If i = 1 And hidMode.Value.Trim.ToLower = "add" Then
                    'ถ้าเป็นการ Receive ครั้งแรก ให้เอาค่าช่อง PO Qty มา Default ในช่องรับเข้าให้เลย
                    'txtReceiveQuantity.Text = TotalQtyInPO
                    '                    'หรือ ถ้า กดรับเข้าครั้ง ต่อๆมา ให้เอาค่าที่รับเข้าครั้งแรก ไปลบจำนวนเต็มใน PO เพื่อให้เหลือ จำนวนที่ยังต้องรับเข้าอีกในครั้งนี้
                    InReceiveQty = dtReceiveByPO.Compute("SUM(Quantity)", "ItemNo=" & PO_ItemNo)
                    If InReceiveQty IsNot DBNull.Value Then
                        InReceiveQty = CDbl(InReceiveQty)
                        If TotalQtyInPO > InReceiveQty Then
                            'txtReceiveQuantity.Text = TotalQtyInPO - InReceiveQty
                            '                            If dtReceiveByPO.Select("ItemNo=" & PO_ItemNo).Count > 0 Then txtLotSupplier.Text = dtReceiveByPO.Select("ItemNo=" & PO_ItemNo)(0)("LotSupplier").ToString
                        ElseIf InReceiveQty >= TotalQtyInPO Then
                            'txtReceiveQuantity.Text = 0
                            txtReceiveQuantity.Text = ""
                        End If
                    End If
                    '------------------------
                End If

                If hidMode.Value.Trim.ToLower = "edit" And dtReceiveDetail.Rows.Count > 0 Then
                    drReceiveDetail = dtReceiveDetail.Select("ItemNo=" & PO_ItemNo)
                    If (i - 1) <= (drReceiveDetail.Length - 1) Then '(i-1) เนื่องจาก i เริ่มจากเลข 1 
                        With drReceiveDetail(i - 1)
                            txtReceiveQuantity.Text = FormatNumber(.Item("Quantity"), 2)
                            ddlReceiveWHID.SelectedValue = .Item("WHID").ToString
                            txtReceiveNote.Text = .Item("Note").ToString.Trim
                            txtLotSupplier.Text = .Item("LotSupplier").ToString.Trim
                        End With
                    End If
                End If

            Next

        End If
    End Sub
    Private Sub LoadDDLInRepeater(ByVal ddlWH As DropDownList, ByVal dtSource As DataTable, ByVal DataValue As String, ByVal DataText As String, Optional ByVal DefaultSelect As String = "")
        With ddlWH
            .DataSource = dtSource
            .DataTextField = DataText
            .DataValueField = DataValue
            .DataBind()
            If DefaultSelect <> "" Then 'ต้อง Check ก่อนว่าค่าที่จะ Select มีใน Datasource หรือไม่ ไม่อย่างนั้นจะเกิด Error
                Dim drCheck() As DataRow = dtSource.Select(DataValue & "='" & DefaultSelect & "'")
                If drCheck.Length > 0 Then
                    .SelectedValue = DefaultSelect
                End If
            End If

        End With

    End Sub
#End Region

#Region "BindingControl"

    Public Sub GetParameter()
        Try
            Dim clsPurchaseLocal As New clsPurchaseLocal(DBConnection.connection)
            If Request("cFind") IsNot Nothing Then hidPOID.Value = Request("cFind") Else hidPOID.Value = 0
            If Request("RID") IsNot Nothing Then
                hidRID.Value = Request("RID")
            Else
                hidRID.Value = -1 'clsPurchaseLocal.GetMaxRevisionID(hidPOID.Value) - 1
            End If
            If Request("ReceiveID") IsNot Nothing Then HidReceiveID.Value = Request("ReceiveID") Else HidReceiveID.Value = 0 'ReceiveID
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



    Private Sub HideControl(ByVal ctrl As Control, ByVal status As Boolean)
        Try
            ctrl.Visible = status
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

#End Region

#Region " Get Data From UI "
    Private Function GetDataFromUI() As DataTable
        Dim dt As New DataTable
        dt = clsPurchaseReceive.GetBlankDetailDT
        Dim _hidProductId As HiddenField
        Dim _hidNo As HiddenField
        Dim _ddlReceiveWHID As DropDownList
        Dim _txtReceiveQuantity As TextBox
        Dim _txtReceiveNote As TextBox
        Dim _txtLotSupplier As TextBox
        Dim MyReceiveQuantity As Double = 0
        Dim MyOKValues As Boolean = True 'เช็คว่า ค่าที่ใส่ครบถ้วนหรือไม่ 

        For Each it As RepeaterItem In rptReceive.Items
            _hidProductId = it.FindControl("hidProductId")
            _hidNo = it.FindControl("hidNo") 'No in PODetail

            'Todo : ตอนนี้ 1 แถว รับเข้าได้ 5 Shelf แต่ถ้ามีการเพิ่ม ให้มาเพิ่มตรงนี้
            For ControlsInRow As Integer = 1 To 5
                _ddlReceiveWHID = it.FindControl("ddlReceiveWHID" & ControlsInRow)
                _txtReceiveQuantity = it.FindControl("txtReceiveQuantity" & ControlsInRow)
                _txtReceiveNote = it.FindControl("txtReceiveNote" & ControlsInRow)
                _txtLotSupplier = it.FindControl("txtLotSupplier" & ControlsInRow)
                MyOKValues = True
                '--- Check Data 
                If _txtReceiveQuantity.Text.Trim = "" Then
                    MyOKValues = False
                End If
                If Double.TryParse(_txtReceiveQuantity.Text.Trim, MyReceiveQuantity) = False Then
                    MyOKValues = False
                Else
                    If MyReceiveQuantity = 0 Then
                        MyOKValues = False
                    End If
                End If
                '--- END Check Data
                If MyOKValues = True Then
                    With dt
                        Dim row As DataRow
                        row = .NewRow()
                        row("ReceiveDetailID") = 0 'จะไปใส่ตอน Insert
                        row("ReceiveID") = 0 'จะไปใส่ตอน Insert
                        row("ItemNo") = CInt(_hidNo.Value.Trim)
                        row("ProductID") = _hidProductId.Value.Trim
                        row("LotID") = 0 'ยังไม่รู้ Lot
                        row("WHID") = _ddlReceiveWHID.SelectedValue
                        row("LotSupplier") = _txtLotSupplier.Text
                        row("Quantity") = MyReceiveQuantity
                        row("Note") = _txtReceiveNote.Text
                        .Rows.Add(row)
                    End With
                End If
                '-------------------
            Next
            'ENDTodo
        Next

        Return dt
    End Function
#End Region

#Region "Web Control"

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        lblErrorMsg.Text = ""
        Try
            If Not IsPostBack Then
                GetParameter()
                BindingHeadControl()
                BindingDetail()
                'AssginJavaScriptControl()
            End If
        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    Protected Sub btSave_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btSave.Click

        Dim _receiveDate As Date = CDate(txtReceiveDate.Text.Trim)
        Dim _DateOrder As Date = CDate(lblDateOrder.Text.Trim)
        Dim _dtReceiveDetail As DataTable
        Dim ReceiveID As String = HidReceiveID.Value.Trim
        Dim Success As Boolean = False
        Try
            Dim oReceiveForCheck As New clsPurchaseReceive(DBConnection.connection)
            If ReceiveID = "0" Or hidMode.Value.Trim.ToLower = "add" Then
                'Mode : Insert 'วัน1 รับได้ครั้งเดียว ถ้ารับเกิน 1 ครั้ง ถือว่าซ้ำ
                If oReceiveForCheck.GetReceiveExist(hidPOID.Value.Trim, _receiveDate, CInt(hidRID.Value.Trim)) = False Then
                    Dim _NewReceiveID As Integer = oReceiveForCheck.GetMaxReceiveID(_receiveDate)
                    Dim _NewReceiveDetailID As Integer = oReceiveForCheck.GetMaxReceiveDetailID

                    Dim conn As SqlConnection = DBConnection.connection
                    conn.Open()
                    Dim transaction As SqlTransaction = conn.BeginTransaction()
                    Try
                        Dim oReceive As New clsPurchaseReceive(conn, transaction)
                        ' Insert Head 
                        oReceive.InsertReceive(_NewReceiveID, _receiveDate, hidPOID.Value.Trim, CInt(hidRID.Value.Trim), _DateOrder, False, Session("UserName").ToString.Trim, DateTime.Now, ddlReceiveBy.SelectedValue.Trim)
                        ' Insert Detail
                        _dtReceiveDetail = GetDataFromUI()
                        With _dtReceiveDetail
                            For i As Integer = 0 To .Rows.Count - 1
                                oReceive.InsertReceiveDetailID(_NewReceiveDetailID, _NewReceiveID,
                                                           .Rows(i)("ItemNo"),
                                                           .Rows(i)("ProductID"),
                                                           .Rows(i)("LotID"),
                                                           .Rows(i)("WHID").ToString,
                                                           .Rows(i)("Quantity"),
                                                           .Rows(i)("Note").ToString,
                                                           .Rows(i)("LotSupplier").ToString
                                                           )
                                _NewReceiveDetailID += 1
                            Next
                        End With
                        '------------
                        ' Document Trace
                        Dim BL As New DocumentTraceBL(conn)
                        BL.Transaction = transaction
                        BL.Insert(New DocumentTraceClass(0, "P/O", hidPOID.Value, Trim(hidPOID.Value) & "R" & Trim(hidRID.Value), Session("UserName"), Now, "I"))
                        transaction.Commit()
                        Success = True
                    Catch ex As Exception
                        transaction.Rollback()
                        Throw ex
                    Finally
                        transaction = Nothing
                        conn.Close()
                    End Try

                Else 'มีข้อมูลซ้ำ
                    ShowMessage("-- ข้อมูลซ้ำ -- ")
                End If
            Else
                'Mode : Update 
                If oReceiveForCheck.GetReceiveExist(hidPOID.Value.Trim, _receiveDate, CInt(hidRID.Value.Trim), ReceiveID) = False Then
                    Dim _NewReceiveDetailID As Integer = oReceiveForCheck.GetMaxReceiveDetailID

                    Dim conn As SqlConnection = DBConnection.connection
                    conn.Open()
                    Dim transaction As SqlTransaction = conn.BeginTransaction()
                    Try
                        Dim oReceive As New clsPurchaseReceive(conn, transaction)
                        ' Insert Head 
                        oReceive.UpdateReceive(ReceiveID, _receiveDate, Nothing, Nothing, Nothing, False, Session("UserName").ToString.Trim, DateTime.Now, ddlReceiveBy.SelectedValue.Trim)
                        ' Clear Detail 
                        oReceive.DeleteReceiveDetail(ReceiveID)
                        ' Insert Detail
                        _dtReceiveDetail = GetDataFromUI()
                        With _dtReceiveDetail
                            For i As Integer = 0 To .Rows.Count - 1
                                oReceive.InsertReceiveDetailID(_NewReceiveDetailID, ReceiveID,
                                                           .Rows(i)("ItemNo"),
                                                           .Rows(i)("ProductID"),
                                                           .Rows(i)("LotID"),
                                                           .Rows(i)("WHID").ToString,
                                                           .Rows(i)("Quantity"),
                                                           .Rows(i)("Note").ToString,
                                                           .Rows(i)("LotSupplier").ToString
                                                           )
                                _NewReceiveDetailID += 1
                            Next
                        End With
                        '------------
                        ' Document Trace
                        Dim BL As New DocumentTraceBL(conn)
                        BL.Transaction = transaction
                        BL.Insert(New DocumentTraceClass(0, "P/O", hidPOID.Value, Trim(hidPOID.Value) & "R" & Trim(hidRID.Value), Session("UserName"), Now, "I"))
                        transaction.Commit()
                        Success = True
                    Catch ex As Exception
                        transaction.Rollback()
                        Throw ex
                    Finally
                        transaction = Nothing
                        conn.Close()
                    End Try

                Else 'มีข้อมูลซ้ำ
                    ShowMessage("-- ข้อมูลซ้ำ -- ")
                End If
            End If
            If Success = True Then
                Dim url As String = "PurchasingReceiveView.aspx?btMode=Find&cFind=" & hidPOID.Value & "&RID=" & hidRID.Value
                Response.Redirect(url)
            End If

        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    Protected Sub btnFind_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnFind.Click
        Try
            hidPOID.Value = txtReceiveID.Text
            hidRID.Value = -1
            BindingHeadControl()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub
#End Region




#Region " Utility "
    Private Sub ShowMessage(ByVal Msg As String)
        ClientScript.RegisterClientScriptBlock(Me.GetType(), "ShowOverQty", "alert('" & Msg & "');", True)
    End Sub
#End Region


End Class