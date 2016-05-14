Imports System.Data
Imports PurchaseLocalData
Imports PurchaseLocalStock
Imports System.Data.SqlClient

Partial Public Class StockTransferEntry
    Inherits System.Web.UI.Page
    Dim dtSource As New DataTable
    Dim drSourceDetail As DataRow
    Dim dtLocationInRepeater As DataTable
    Dim ItemNo As Int64 = 0
    Dim DocNo As String = ""
    Dim LotID_WHID As String = ""
    Dim RowCSS As String = ""
    Dim oWHLocation As clsWHLocation
    Dim DefaultRows As Int16 = 15
    Dim RowIndex As Int16 = 0
    Dim oTransfer As New clsTransfer(DBConnection.connectionEnt)
    Dim objList As New ListManagement
#Region " Web Control "
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        GetParam()
        lblErrorMsg.Text = ""
        Try
            If Not IsPostBack Then
                PanelTransferFrom.Visible = False
                PanelTransferTo.Visible = False

                If HTransferID.Value = "" Then
                    PanelTransferFrom.Visible = True
                    btnSave.Visible = True
                    btnSaveEdit.Visible = False
                    BindingDetail()
                    If Session("UserName") IsNot Nothing Then : LoadDDL_FromUserName(Session("UserName").ToString) : End If
                    txtFromTransferDate.Text = DateTime.Today.ToString("dd MMM yyyy")
                    LoadInitDDLFrom_To_Company()
                Else
                    LoadInitDDLFrom_To_Company()
                    BindingHead()
                    BindingDetail()
                    ' ------------- แสดงปุ่ม โดยดูว่ามีการ UpdateStock ไปแล้วหรือยัง --------------
                    Dim FromUpdatStock As Boolean = oTransfer.GetFromUpdateStock(HTransferID.Value)
                    If FromUpdatStock = False Then
                        PanelTransferFrom.Visible = True
                        btnSave.Visible = False
                        btnSaveEdit.Visible = True
                        ShowSideFrom()
                    Else 'ถ้า Update ฝั่งขาออกแล้ว  ต้องมาดูขารับว่า Update หรือยัง ถ้ายังแสดงปุ่ม Receive รับเข้า
                        Dim ToUpdatStock As Boolean = oTransfer.GetToUpdateStock(HTransferID.Value)
                        If ToUpdatStock = False Then
                            PanelTransferTo.Visible = True
                            btReceive.Visible = True
                            ShowSideTo()
                        End If
                    End If
                    ' ------------------------------------------------------------------
                End If
            End If
        Catch ex As Exception
            Throw ex
        End Try


    End Sub


#End Region

#Region " Binding Head "
    Private Sub BindingHead()
        Dim dtHead As New DataTable
        dtHead = oTransfer.GetTransfer(HTransferID.Value)
        If dtHead.Rows.Count = 1 Then
            With dtHead.Rows(0)
                txtFromTransferDate.Text = CDate(.Item("FromTransferDate")).ToString("dd MMM yyyy")
                ddlFromCompanyID.SelectedValue = .Item("FromCompanyID").ToString
                ddlFromCompany_SelectedIndexChanged(ddlFromCompanyID, Nothing) : ddlFromCompanyID.Enabled = False 'เมื่อ ใส่ค่า ddlWHID ตาม ddlFromCompany แล้วให้ Disable เลย
                ddlFromWHID.SelectedValue = .Item("FromWHID").ToString
                ddlToCompanyID.SelectedValue = .Item("ToCompanyID").ToString
                LoadDDL_FromUserName(.Item("FromUserName").ToString)
                '------------ Panel ฝั่ง To -----------------------------
                If CBool(.Item("FromUpdateStock")) = True Then 'Update ฝั่ง From แล้ว
                    If .Item("ToTransferDate") IsNot DBNull.Value Then
                        txtToTransferDate.Text = CDate(.Item("ToTransferDate")).ToString("dd MMM yyyy")
                    Else
                        txtToTransferDate.Text = DateTime.Today.ToString("dd MMM yyyy")
                    End If
                    '-------- ใส่ datasource ddlToWHID ตาม ddlToCompany ที่ใส่ไว้ก่อนหน้า -------------------------------------------------------
                    With ddlToWHID
                        If ddlToCompanyID.SelectedValue <> "" Then
                            .DataSource = objList.AssignWHByCompany(ddlToCompanyID.SelectedValue)
                            .DataValueField = "key"
                            .DataTextField = "value"
                            .DataBind()
                        Else
                            .Items.Clear()
                        End If
                    End With
                    If .Item("ToWHID").ToString <> "" Then : ddlToWHID.SelectedValue = .Item("ToWHID").ToString : End If
                    '---------------------------------------------------------------
                    If .Item("ToUserName") IsNot DBNull.Value Then
                        LoadDDL_ToUserName(.Item("ToUserName").ToString)
                    Else
                        LoadDDL_ToUserName(Session("UserName").ToString)
                    End If
                End If
                '------------END Panel ฝั่ง To -----------------------------
            End With
        End If
    End Sub

#End Region

#Region " Stock DataGrid "
    Private Sub BindingDetail()
        If HTransferID.Value <> "" Then
            dtSource = oTransfer.GetTransferDetail(HTransferID.Value)
            If dtSource.Rows.Count >= DefaultRows Then 'ถ้าข้อมูลเกิน ที่กำหนด ให้ แสดงข้อมูลตามที่เกิน แล้วบวกอีก 5 แถวไว้ให้คีย์เพิ่ม
                DefaultRows = (dtSource.Rows.Count + 5)
            End If
        End If
        ' ------------- Assign Data To Grid --------------------------
        Dim Source As New ArrayList
        For i As Integer = 1 To DefaultRows
            Source.Add(i)
        Next
        rptTransferDetail.DataSource = Source
        rptTransferDetail.DataBind()
        ' ------------------------------------------------------------
    End Sub

    Private Sub rptTransferDetail_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.RepeaterItemEventArgs) Handles rptTransferDetail.ItemDataBound
        If e.Item.ItemType = ListItemType.Item Or e.Item.ItemType = ListItemType.AlternatingItem Then
            Dim litNO As Literal = e.Item.FindControl("litNo")
            'Dim litbtProductSearch As Literal = e.Item.FindControl("litbtProductSearch")
            Dim txtFromProductName As TextBox = e.Item.FindControl("txtFromProductName")
            Dim txtFromProductID As TextBox = e.Item.FindControl("txtFromProductID")
            Dim txtFromLotID As TextBox = e.Item.FindControl("txtFromLotID")
            'Dim litbtLotSearch As Literal = e.Item.FindControl("litbtLotSearch")
            Dim txtFromLotSupplier As TextBox = e.Item.FindControl("txtFromLotSupplier")
            Dim txtFromQuantity As TextBox = e.Item.FindControl("txtFromQuantity")
            Dim txtFromUnit As TextBox = e.Item.FindControl("txtFromUnit")
            Dim imgProductSearch As Image = CType(e.Item.FindControl("imgProductSearch"), Image)
            Dim imgLotSearch As Image = CType(e.Item.FindControl("imgLotSearch"), Image)
            litNO.Text = e.Item.ItemIndex + 1
            If e.Item.ItemIndex <= (dtSource.Rows.Count - 1) And dtSource.Rows.Count > 0 Then
                drSourceDetail = dtSource.Rows(e.Item.ItemIndex)
                txtFromProductID.Text = drSourceDetail("FromProductID").ToString
                txtFromProductName.Text = drSourceDetail("FromProductName").ToString
                txtFromLotID.Text = drSourceDetail("FromLotID").ToString
                txtFromLotSupplier.Text = drSourceDetail("FromLotSupplier").ToString
                txtFromQuantity.Text = drSourceDetail("FromQuantity").ToString
                txtFromUnit.Text = drSourceDetail("FromUnit").ToString
            End If

            '        Dim litWHID As Literal = e.Item.FindControl("litWHID")
            '        Dim litLotID As Literal = e.Item.FindControl("litLotID")
            '        Dim litUnit As Literal = e.Item.FindControl("litUnit")
            '        Dim litWHQty As Literal = e.Item.FindControl("litWHQty")
            '        Dim HItemNo As HiddenField = e.Item.FindControl("HItemNo")

            '        Dim ProductID As String = e.Item.DataItem("ProductID")
            '        Dim ProductName As String = e.Item.DataItem("ProductName").ToString
            '        Dim WHID As String = e.Item.DataItem("WHID")
            '        Dim LotID As String = e.Item.DataItem("LotID")
            '        Dim WHQty As String = e.Item.DataItem("WHQty")
            '        Dim Unit As String = e.Item.DataItem("Unit")
            '        Dim ItemNo As String = e.Item.DataItem("ItemNo")
            '        Dim DefaultLocationID As String = "", LocationQuantity As String = "", Note As String = ""

            '        litNO.Text = e.Item.ItemIndex + 1
            '        litProductName.Text = ProductName
            '        litProductID.Text = ProductID
            '        litWHID.Text = WHID
            '        litLotID.Text = LotID
            '        litWHQty.Text = WHQty
            '        litUnit.Text = Unit
            '        HItemNo.Value = ItemNo

            'litbtProductSearch.Text = "<input type='button' name='luProduct' value='...' onclick=" & Chr(34) & "Lookup('StockTransferLookupProduct.asp?i=" & e.Item.ItemIndex & "&ProductID='+" & txtFromProductID.ClientID & ".value+'&ProductName='+" & txtFromProductName.ClientID & ".value)" & Chr(34) & ">"
            'litbtLotSearch.Text = ""
            '                                                                                                  "Lookup('StockTransferLookupProduct.asp?i=<%=i%>&ProductID='+document.Form1.ProductID<%=i%>.value+'&ProductName='+document.Form1.ProductName<%=i%>.value)"
            '        drSourceDetail = dtSource.Select("ProductID = '" & ProductID & "' AND WHID = '" & WHID & "' AND LotID = " & LotID, "WHQty DESC", DataViewRowState.CurrentRows)
            '        dtLocationInRepeater = oWHLocation.GetWHLocationByWHID(WHID)
            '        For i As Integer = 1 To 5
            '            DefaultLocationID = "" : LocationQuantity = "" : Note = ""
            '            Dim ddlLocation As DropDownList = e.Item.FindControl("ddlLocationID" & i)
            '            Dim txtQuantity As TextBox = e.Item.FindControl("txtQuantity" & i)
            '            Dim txtNote As TextBox = e.Item.FindControl("txtNote" & i)
            '            If i <= drSourceDetail.Length And drSourceDetail.Length > 0 Then
            '                DefaultLocationID = drSourceDetail(i - 1)("LocationID").ToString
            '                LocationQuantity = drSourceDetail(i - 1)("LocationQty").ToString
            '                Note = drSourceDetail(i - 1)("Note").ToString
            '            End If
            '            If i = 1 And HMode.Value = "add" Then
            '                LocationQuantity = WHQty
            '            End If
            '            txtQuantity.Text = LocationQuantity
            '            txtNote.Text = Note
            '            LoadDDLInRepeater(ddlLocation, dtLocationInRepeater, "LocationID", "LocationID", DefaultLocationID)
            '        Next
            'Assing Javascript function open popup product
            Dim eventHandler As String = String.Format("popup_product('{0}','{1}','{2}','{3}')", txtFromProductID.ClientID, txtFromProductName.ClientID, _
                                                      txtFromProductName.ClientID, txtFromUnit.ClientID)
            imgProductSearch.Attributes.Add("onclick", eventHandler)
            'LookupLot(productid,companyname, whid,  ctrllotid, ctrllotsupplier, ctrlQuantity , ctrlunit)
            Dim eventOpen As String = String.Format("LookupLot('{0}','{1}', '{2}','{3}','{4}','{5}','{6}')", _
                                                    txtFromProductID.ClientID, _
                                                    ddlFromCompanyID.ClientID, _
                                                    ddlFromWHID.ClientID, _
                                                    txtFromLotID.ClientID, _
                                                    txtFromLotSupplier.ClientID, _
                                                    txtFromQuantity.ClientID, _
                                                    txtFromUnit.ClientID)
            imgLotSearch.Attributes.Add("onclick", eventOpen)
        End If
    End Sub

    'Private Sub LoadDDLInRepeater(ByVal ddlLocationID As DropDownList, ByVal dtSourceLocation As DataTable, ByVal DataValue As String, ByVal DataText As String, Optional ByVal DefaultSelect As String = "")
    '    With ddlLocationID
    '        .DataSource = dtSourceLocation
    '        .DataTextField = DataText
    '        .DataValueField = DataValue
    '        .DataBind()
    '        If DefaultSelect <> "" Then 'ต้อง Check ก่อนว่าค่าที่จะ Select มีใน Datasource หรือไม่ ไม่อย่างนั้นจะเกิด Error
    '            Dim drCheck() As DataRow = dtSourceLocation.Select(DataValue & "='" & DefaultSelect & "'")
    '            If drCheck.Length > 0 Then
    '                .SelectedValue = DefaultSelect
    '            End If
    '        End If

    '    End With

    'End Sub
#End Region

#Region " Utility "
    Private Sub GetParam()
        If Request("TransferID") IsNot Nothing Then : HTransferID.Value = Request("TransferID") : Else : HTransferID.Value = "" : End If
        'If Request("modeview") IsNot Nothing Then : HModeView.Value = Request("modeview") : Else : HModeView.Value = "" : End If
    End Sub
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
    Private Sub ShowSideFrom()
        txtToTransferDate.Enabled = False
        ddlToWHID.Enabled = False
        ddlToUserName.Enabled = False
    End Sub
    Private Sub ShowSideTo()
        txtFromTransferDate.Enabled = False
        ddlFromCompanyID.Enabled = False
        ddlFromWHID.Enabled = False
        ddlToCompanyID.Enabled = False
        ddlFromUserName.Enabled = False
    End Sub

    Private Function GetDataFromUI() As DataTable
        ItemNo = 0
        Dim dtDetail As DataTable = oTransfer.GetBlankDetailDT
        Dim dr As DataRow
        Dim Str_Qty As String = "", _FromLotID As String = ""

        Dim oPur As New clsPurchaseLocal( _
                                                   DBConnection.GetConnByCompanyID(ddlFromCompanyID.SelectedValue) _
                                                   )
        Dim dtLot As New DataTable
        For Each rptItems As RepeaterItem In rptTransferDetail.Items
            Str_Qty = 0
            '.Columns.Add(New DataColumn("TransferID", Type.GetType("System.Int32")))
            '.Columns.Add(New DataColumn("ItemNo", Type.GetType("System.Int32")))
            '.Columns.Add(New DataColumn("FromProductID", Type.GetType("System.String")))
            '.Columns.Add(New DataColumn("FromProductName", Type.GetType("System.String")))
            '.Columns.Add(New DataColumn("FromLotID", Type.GetType("System.Int32")))
            '.Columns.Add(New DataColumn("FromLotSupplier", Type.GetType("System.String")))
            '.Columns.Add(New DataColumn("FromLotShipment", Type.GetType("System.String")))
            '.Columns.Add(New DataColumn("FromQuantity", Type.GetType("System.Double")))
            '.Columns.Add(New DataColumn("FromUnit", Type.GetType("System.String")))
            '.Columns.Add(New DataColumn("FromUnitCost", Type.GetType("System.Double")))
            '.Columns.Add(New DataColumn("FromUnitCostBaht", Type.GetType("System.Double")))
            '.Columns.Add(New DataColumn("FromMUnit", Type.GetType("System.String")))
            '.Columns.Add(New DataColumn("FromMFGDate", Type.GetType("System.String")))
            '.Columns.Add(New DataColumn("FromPurchaseID", Type.GetType("System.Int32")))
            '.Columns.Add(New DataColumn("FromDateOrder", Type.GetType("System.String")))
            '.Columns.Add(New DataColumn("ToLotID", Type.GetType("System.Int32")))
            dr = dtDetail.NewRow
            dr("FromProductID") = DirectCast(rptItems.FindControl("txtFromProductID"), TextBox).Text.Trim
            dr("FromProductName") = DirectCast(rptItems.FindControl("txtFromProductName"), TextBox).Text.Trim
            dr("FromLotID") = DirectCast(rptItems.FindControl("txtFromLotID"), TextBox).Text.Trim
            dr("FromLotSupplier") = DirectCast(rptItems.FindControl("txtFromLotSupplier"), TextBox).Text.Trim
            dr("FromUnit") = DirectCast(rptItems.FindControl("txtFromUnit"), TextBox).Text.Trim
            '---ถ้าจำนวน ไม่เป็นตัวเลข หรือ ไม่ใส่ จะให้เป็น 0         ------------------------------   
            Str_Qty = DirectCast(rptItems.FindControl("txtFromQuantity"), TextBox).Text.Trim
            If Str_Qty <> "" Then : dr("FromQuantity") = Str_Qty : Else : dr("FromQuantity") = 0 : End If
            '---เอาค่าจาก Field Lot ของ DB ต้นทาง มาใส่ไว้นี่ให้หมด ------------------------------
            If dr("FromLotID").ToString <> "" Then
                dtLot = oPur.GetLot(dr("FromLotID").ToString)
                If dtLot.Rows.Count = 1 Then
                    With dtLot.Rows(0)
                        dr("FromLotShipment") = .Item("LotShipment")
                        dr("FromUnitCost") = .Item("UnitCost")
                        dr("FromUnitCostBaht") = .Item("UnitCostBaht")
                        dr("FromMUnit") = .Item("MUnit")
                        If .Item("MFGDate").ToString() <> "" Then
                            dr("FromMFGDate") = CDate(.Item("MFGDate")).ToString("dd MMM yyyy")
                        End If
                        dr("FromPurchaseID") = .Item("PurchaseID").ToString
                        If .Item("DateOrder").ToString() <> "" Then
                            dr("FromDateOrder") = CDate(.Item("DateOrder")).ToString("dd MMM yyyy")
                        End If
                    End With
                End If
            End If
            '-------------------------------------------------------------------------
            If dr("FromProductID").ToString <> "" And dr("FromLotID").ToString <> "" Then
                ItemNo += 1
                dr("ItemNo") = ItemNo
                dtDetail.Rows.Add(dr)
            End If
        Next
        Return dtDetail
    End Function

    Private Sub LoadDDL_FromUserName(ByVal DefaultFromUserName As String)
        Dim clsUser As New clsUser(DBConnection.connectionEnt)
        Dim dtUser As DataTable = clsUser.GetUser
        With ddlFromUserName
            .DataSource = dtUser
            .DataTextField = "UserName"
            .DataValueField = "UserName"
            .DataBind()
            .Items.Insert(0, New ListItem("", ""))
            Dim drExist() As DataRow = dtUser.Select("UserName = '" & DefaultFromUserName & "'")
            If drExist.Length > 0 Then
                .SelectedValue = DefaultFromUserName
            End If
        End With
    End Sub
    Private Sub LoadDDL_ToUserName(ByVal DefaultToUserName As String)
        Dim clsUser As New clsUser(DBConnection.connectionEnt)
        Dim dtUser As DataTable = clsUser.GetUser
        With ddlToUserName
            .DataSource = dtUser
            .DataTextField = "UserName"
            .DataValueField = "UserName"
            .DataBind()
            .Items.Insert(0, New ListItem("", ""))
            Dim drExist() As DataRow = dtUser.Select("UserName = '" & DefaultToUserName & "'")
            If drExist.Length > 0 Then
                .SelectedValue = DefaultToUserName
            End If
        End With
    End Sub
    Private Sub LoadInitDDLFrom_To_Company()
        Dim oCompany As New clsCompany(DBConnection.connectionEnt)
        Dim source As Dictionary(Of Integer, String) = oCompany.GetCompanyList("L") 'L = Company ทั้งหมดที่เป็น Local 
        With ddlFromCompanyID
            .DataSource = source
            .DataValueField = "key"
            .DataTextField = "value"
            .DataBind()
        End With
        With ddlToCompanyID
            .DataSource = source
            .DataValueField = "key"
            .DataTextField = "value"
            .DataBind()
        End With
        If HTransferID.Value = "" Then
            ddlFromCompanyID.SelectedValue = oCompany.GetCompanyIDByCompanyCode(DBConnection.companyCode, "L")
            ddlFromCompany_SelectedIndexChanged(ddlFromCompanyID, Nothing)
            ddlFromCompanyID.Enabled = False 'เมื่อ ใส่ค่า ddlWHID ตาม ddlFromCompany แล้วให้ Disable เลย
            ddlToCompanyID.SelectedValue = oCompany.GetCompanyIDByCompanyCode(DBConnection.companyCode, "L")
        End If
    End Sub
#End Region


#Region " Button "
    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnSave.Click, btnSaveEdit.Click
        'TransferID	int	Unchecked
        'FromTransferDate	smalldatetime	Unchecked
        'FromCompany	char(3)	Unchecked
        'FromWHID	char(3)	Unchecked
        'FromUserName	varchar(100)	Checked
        'FromEditDate	datetime	Checked
        'FromUpdateStock	bit	Checked
        'ToTransferDate	smalldatetime	Checked
        'ToCompany	char(3)	Unchecked
        Dim _TransferID As Integer = 0, _NextTransferID As Integer = 0, _FromTransferDate As String = "", _FromCompanyID As Integer = 0, _FromWHID As String = "", _FromStation As String = "", _ToCompanyID As Integer = 0, _FromUserName As String = "", _FromEditDate As DateTime = Date.Today.ToString("dd MMM yyyy")
        _TransferID = IIf(HTransferID.Value.Trim <> "", HTransferID.Value.Trim, 0)
        _FromTransferDate = txtFromTransferDate.Text.Trim
        _FromCompanyID = ddlFromCompanyID.SelectedValue.Trim
        _FromWHID = ddlFromWHID.SelectedValue.Trim
        _FromStation = GetStationByWHID_CompanyID(_FromCompanyID, _FromWHID)
        _FromUserName = ddlFromUserName.SelectedValue.Trim
        _ToCompanyID = ddlToCompanyID.SelectedValue.Trim
        Dim oT_ForID As New clsTransfer(DBConnection.connectionEnt)
        _NextTransferID = oT_ForID.GetMaxTransferID
        If _FromTransferDate = "" Or _FromCompanyID = 0 Or _FromWHID = "" Or _ToCompanyID = 0 Or _FromUserName = "" Then
            ShowMessage("Please fill out form.")
            Exit Sub
        End If

        Dim dtDetail As DataTable = GetDataFromUI()
        If dtDetail.Rows.Count = 0 Then : Exit Sub : End If
        Dim Success As Boolean = False
        Dim conn As SqlConnection = DBConnection.connectionEnt
        conn.Open()
        Dim transaction As SqlTransaction = conn.BeginTransaction()
        Try
            Dim oT As New clsTransfer(conn, transaction)
            ' Insert Or Update Head  โดยดูจาก ปุ่มว่า ปุ่มใดใช้งานอยู่
            If btnSave.Visible And PanelTransferFrom.Visible Then
                oT.InsertFrom(_NextTransferID, _FromTransferDate, _FromCompanyID, _FromWHID, _FromStation, _FromUserName, _FromEditDate, _ToCompanyID)
                _TransferID = _NextTransferID
                HTransferID.Value = _NextTransferID
            End If
            If btnSaveEdit.Visible And PanelTransferFrom.Visible Then
                oT.UpdateFrom(_TransferID, _FromTransferDate, _FromCompanyID, _FromWHID, _FromStation, _FromUserName, _FromEditDate, _ToCompanyID)
            End If
            ' Delete
            oT.DelTransferDetail(_TransferID)
            ' And Insert Detail
            With dtDetail
                For i As Integer = 0 To .Rows.Count - 1
                    oT.InsertTransferDetail(_TransferID, .Rows(i)("ItemNo").ToString, .Rows(i)("FromProductID").ToString, .Rows(i)("FromProductName").ToString, .Rows(i)("FromLotID").ToString, .Rows(i)("FromLotSupplier").ToString, .Rows(i)("FromLotShipment").ToString, .Rows(i)("FromQuantity").ToString, .Rows(i)("FromUnit").ToString, .Rows(i)("FromUnitCost").ToString, .Rows(i)("FromUnitCostBaht").ToString, .Rows(i)("FromMUnit").ToString, .Rows(i)("FromMFGDate").ToString, .Rows(i)("FromPurchaseID").ToString, .Rows(i)("FromDateOrder").ToString)
                Next
            End With
            '------------
            transaction.Commit()
            Success = True
        Catch ex As Exception
            transaction.Rollback()
            Throw ex
        Finally
            transaction = Nothing
            conn.Close()
        End Try
        If Success = True Then
            btnBack_Click(Nothing, Nothing)
        End If

    End Sub
#End Region

    Private Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Response.Redirect("StockTransferView.aspx?transferid=" & HTransferID.Value)
    End Sub

    Private Sub ddlFromCompany_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlFromCompanyID.SelectedIndexChanged
        Dim ddl As DropDownList = sender
        With ddlFromWHID  'เปลี่ยนแค่ตรงนี้
            If ddl.SelectedValue <> "" Then
                .DataSource = objList.AssignWHByCompany(ddl.SelectedValue)
                .DataValueField = "key"
                .DataTextField = "value"
                .DataBind()
            Else
                .Items.Clear()
            End If
        End With
    End Sub
    'Private Sub ddlToCompany_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlToCompany.SelectedIndexChanged
    '    'Dim ddl As DropDownList = sender
    '    'With ddlToLocation  'เปลี่ยนแค่ตรงนี้
    '    '    If ddl.SelectedValue <> "" Then
    '    '        .DataSource = AssignWHByCompany(ddl.SelectedValue)
    '    '        .DataValueField = "key"
    '    '        .DataTextField = "value"
    '    '        .DataBind()
    '    '    Else
    '    '        .Items.Clear()
    '    '    End If
    '    'End With
    'End Sub
    

    Private Function GetStationByWHID_CompanyID(ByVal CompanyID As Integer, ByVal WHID As String)
        Dim Station As String = ""
        Dim _conn As SqlConnection = DBConnection.GetConnByCompanyID(CompanyID)
        Dim oWH As New clsWHLocation(_conn)
        Station = oWH.GetStationByWHID(WHID)
        Return Station
    End Function

    Private Sub btReceive_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btReceive.Click
        'ToTransferDate	smalldatetime	Checked
        'ToCompany	char(3)	Unchecked
        'ToWHID	char(3)	Checked
        'ToUserName	varchar(50)	Checked
        'ToEditDate	datetime	Checked
        Dim _TransferID As Integer = 0, _ToTransferDate As String = "", _ToCompanyID As Integer = 0, _ToWHID As String = "", _ToStation As String = "", _ToUserName As String = "", _ToEditDate As DateTime = Date.Today.ToString("dd MMM yyyy")
        _TransferID = HTransferID.Value.Trim
        _ToTransferDate = txtToTransferDate.Text.Trim
        _ToCompanyID = ddlToCompanyID.SelectedValue.Trim
        _ToWHID = ddlToWHID.SelectedValue.Trim
        _ToStation = GetStationByWHID_CompanyID(_ToCompanyID, _ToWHID)
        _ToUserName = ddlToUserName.SelectedValue.Trim
        If _ToTransferDate = "" Or _ToWHID = "" Or _ToUserName = "" Then
            ShowMessage("Please fill out form.")
            Exit Sub
        End If
        Dim Success As Boolean = False
        Dim conn As SqlConnection = DBConnection.connectionEnt
        conn.Open()
        Dim transaction As SqlTransaction = conn.BeginTransaction()
        Try
            Dim oT As New clsTransfer(conn, transaction)
            '   Update Head 
            oT.UpdateTo(_TransferID, _ToTransferDate, _ToWHID, _ToStation, _ToUserName, _ToEditDate)
            '------------
            transaction.Commit()
            Success = True
        Catch ex As Exception
            transaction.Rollback()
            Throw ex
        Finally
            transaction = Nothing
            conn.Close()
        End Try
        If Success = True Then
            btnBack_Click(Nothing, Nothing)
        End If
    End Sub
End Class