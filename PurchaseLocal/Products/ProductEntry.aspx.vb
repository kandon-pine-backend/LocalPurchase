Imports AcessData
Imports System.Data
Imports System.Data.SqlClient


Partial Public Class ProductEntry
    Inherits System.Web.UI.Page
    Dim clsSupplier As New PurchaseLocalStock.clsSuppliers(DBConnection.connection)
    Dim _ProductID As String = ""
    Dim _Mode As String = ""
    Private Sub ProductEntry_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        Dim clsWebUtility As New clsWebUtility
        clsWebUtility.ShowMasterDetail(Master)
        clsWebUtility.litPageName.Text = "Product"
        clsWebUtility.litMode.Text = " "
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Request("productid") IsNot Nothing Then 'ต้องเอาค่ามาเก็บใน HiddenField ก่อนเนื่องจากส่งค่ามาแบบ Post เพราะ Refresh ตอน PostBack ค่ามันจะหาย
            HProductID.Value = Request("ProductID").ToString
        End If
        If Request("btmode") IsNot Nothing Then
            HbtMode.Value = Request("btmode").ToString.Trim.ToLower
        End If
        '****************** ย้าย ระบบ Product ไปอยู่ที่ Project LocalCommonWeb ************************
        Response.Redirect("/LocalCommonWeb/Product/ProductEntry.aspx?productid=" & HProductID.Value & "&btmode=" & HbtMode.Value)
        '*********************************************

        If Not IsPostBack Then
            ShowDLL()
            '----- Load ค่าตาม โหมด ----------------------
            If HbtMode.Value.ToLower = "add" Then
                btSave.Visible = True
                If Session("UserName") IsNot Nothing Then
                    If ddlPurchaseOfficer.Items.FindByText(Session("UserName").ToString) IsNot Nothing Then
                        ddlPurchaseOfficer.SelectedValue = Session("UserName").ToString
                    End If
                End If
            ElseIf HbtMode.Value.ToLower = "edit" Then
                ddlProductLevel1.Enabled = False
                ddlProductLevel2.Enabled = False
                ddlProductLevel3.Enabled = False
                txtProductID.Enabled = False
                btSaveEdit.Visible = True
                ShowData()
            End If
            '---------------------------------------
        End If
    End Sub

    Private Sub ShowDLL()
        Dim clsProducts As New PurchaseLocalStock.clsProducts(DBConnection.connection)
        Dim clsPack As New PurchaseLocalStock.clsPack(DBConnection.connection)
        Dim clsUser As New PurchaseLocalStock.clsUser(DBConnection.connection)
        Dim clsUnit As New PurchaseLocalStock.clsUnit(DBConnection.connection)


        Dim dtProductID_L1 As DataTable = clsProducts.GetProductID_L1("")
        Dim ProductGroupLevel1 As DataTable = clsProducts.GetProductGroup()
        Dim dtProductClass As DataTable = clsProducts.GetProductClass
        Dim dtSupplier As DataTable = clsSupplier.GetSupplier()
        Dim dtUser As DataTable = clsUser.GetUser
        Dim dtUnit As DataTable = clsUnit.GetUnit

        With ddlProductLevel1
            .DataSource = dtProductID_L1
            .DataValueField = "L1_ID"
            .DataTextField = "L1_Name"
            .DataBind()
            .Items.Insert(0, New ListItem("", ""))
        End With
        Dim dtProductID_L2 As DataTable = clsProducts.GetProductID_L2("")
        With ddlProductLevel2
            .DataSource = dtProductID_L2
            .DataValueField = "L2_ID"
            .DataTextField = "L2_Name"
            .DataBind()
            .Items.Insert(0, New ListItem("", ""))
        End With
        With ddlProductGroupIDL1
            .DataSource = ProductGroupLevel1
            .DataValueField = "GroupID"
            .DataTextField = "GroupName"
            .DataBind()
            .Items.Insert(0, New ListItem("", ""))
        End With
        With ddlPack
            .DataSource = clsPack.GetPack()
            .DataValueField = "PackID"
            .DataTextField = "Pack"
            .DataBind()
            .Items.Insert(0, New ListItem("", ""))
        End With
        With ddlCategory
            .DataSource = dtProductClass
            .DataValueField = "Code"
            .DataTextField = "Class"
            .DataBind()
            .Items.Insert(0, New ListItem("", ""))
        End With
        With ddlSupplierID1
            .DataSource = dtSupplier
            .DataValueField = "SupplierID"
            .DataTextField = "SupplierName"
            .DataBind()
            .Items.Insert(0, New ListItem("", ""))
        End With
        With ddlSupplierID2
            .DataSource = dtSupplier
            .DataValueField = "SupplierID"
            .DataTextField = "SupplierName"
            .DataBind()
            .Items.Insert(0, New ListItem("", ""))
        End With
        With ddlPurchaseOfficer
            .DataSource = dtUser
            .DataValueField = "UserName"
            .DataTextField = "UserName"
            .DataBind()
            .Items.Insert(0, New ListItem("", ""))
        End With
        With ddlUnit
            .DataSource = dtUnit
            .DataValueField = "Unit"
            .DataTextField = "Unit"
            .DataBind()
            .Items.Insert(0, New ListItem("", ""))
        End With

        fuBrochure.Attributes.Add("onchange", "callme(this,'" & txtBrochure.ClientID & "');")
        fuSpecification.Attributes.Add("onchange", "callme(this,'" & txtSpecification.ClientID & "');")
        fuPicture1.Attributes.Add("onchange", "callme(this,'" & txtPicture1.ClientID & "');")
        fuPicture2.Attributes.Add("onchange", "callme(this,'" & txtPicture2.ClientID & "');")
        fuPicture3.Attributes.Add("onchange", "callme(this,'" & txtPicture3.ClientID & "');")
        fuHealthSafety.Attributes.Add("onchange", "callme(this,'" & txtHealthSafety.ClientID & "');")
        fuTechnicalData.Attributes.Add("onchange", "callme(this,'" & txtTechnicalData.ClientID & "');")

    End Sub

    Private Sub ShowData()
        If HProductID.Value.Trim = "" Then Exit Sub
        Dim clsProducts As New PurchaseLocalStock.clsProducts(DBConnection.connection)
        Dim dt As DataTable = clsProducts.GetProducs(HProductID.Value.Trim, "")
        If dt.Rows.Count = 1 Then
            With dt.Rows(0)
                Dim _ProductID As String = .Item("ProductID").ToString.Trim
                Dim _ProductLevel1 As String = _ProductID.Substring(0, 1)
                Dim _ProductLevel2 As String = _ProductID.Substring(1, 1)
                Dim _ProductLevel3 As String = _ProductID.Substring(2, 3)
                Dim _Running As String = _ProductID.Substring(5, 5)

                Dim _ProductGroupID As String = .Item("ProductGroupID").ToString.Trim
                Dim _ProductGroup As String = IIf(_ProductGroupID.Length > 0, _ProductGroupID.Substring(0, 6), "")

                Dim ProductInsteadID As String = .Item("ProductInsteadID").ToString.Trim

                ddlProductLevel1.SelectedValue = _ProductLevel1 'L1 ถูก Load DataSource ตั้งแต่แรกแล้ว  แล้วเอามา SelectValue
                ddlProductLevel1_SelectedIndexChanged(ddlProductLevel1, Nothing) 'โหลด L2 
                ddlProductLevel2.SelectedValue = _ProductLevel2 'เลือก L2 
                ddlProductLevel2_SelectedIndexChanged(ddlProductLevel2, Nothing) ' โหลด 3 
                ddlProductLevel3.SelectedValue = _ProductLevel3 ' เลือก L 3
                ddlProductLevel3_SelectedIndexChanged(ddlProductLevel3, Nothing) ' แสดง DEtail ของ L3
                litL4_ID.Text = _Running

                If _ProductGroup <> "" And _ProductGroupID <> "" Then
                    ddlProductGroupIDL1.SelectedValue = _ProductGroup
                    ddlProductGroupIDL1_SelectedIndexChanged(ddlProductGroupIDL1, Nothing)
                    ddlProductGroupIDL2.SelectedValue = _ProductGroupID
                    litProductGroupID.Text = _ProductGroupID
                End If

                'ใส่ตัวเลือกให้ อะไหล่ทดแทน
                With ddlProductInstead ' isnull(ProductInsteadID,'') = '' คือเลือกตัวที่เป็น ProductID ตัวหลักเท่านั้น มาเป็นตัวอะไหล่ทดแทนได้
                    .DataSource = clsProducts.GetProductByID(_ProductLevel1 & _ProductLevel2 & _ProductLevel3, "", " isnull(ProductInsteadID,'') = '' ")
                    .DataValueField = "ProductID"
                    .DataTextField = "ProductNameShow"
                    .DataBind()
                    .Items.Insert(0, New ListItem("", ""))
                    If ProductInsteadID <> "" Then .SelectedValue = ProductInsteadID
                End With

                txtStockMin.Text = .Item("StockMin").ToString.Trim
                txtStockMax.Text = .Item("StockMax").ToString.Trim

                ddlUnit.SelectedValue = .Item("Unit").ToString.Trim
                ddlCategory.SelectedValue = .Item("Category").ToString.Trim
                ddlPurchaseOfficer.SelectedValue = .Item("PurchaseOfficer").ToString.Trim
                ddlPack.SelectedValue = .Item("PackID").ToString.Trim
                ddlSupplierID1.SelectedValue = .Item("SupplierID1").ToString.Trim
                ddlSupplierID2.SelectedValue = .Item("SupplierID2").ToString.Trim


                txtBrochure.Text = .Item("Brochure").ToString.Trim
                txtSpecification.Text = .Item("Specification").ToString.Trim
                txtPicture1.Text = .Item("Picture1").ToString.Trim
                txtPicture2.Text = .Item("Picture2").ToString.Trim
                txtPicture3.Text = .Item("Picture3").ToString.Trim
                txtHealthSafety.Text = .Item("HealthSafety").ToString.Trim
                txtTechnicalData.Text = .Item("TechnicalData").ToString.Trim

                txtProductID.Text = _ProductID
                txtProductName.Text = .Item("ProductName").ToString.Trim
                txtBrand.Text = .Item("Brand").ToString.Trim
                txtCapacity.Text = .Item("Capacity").ToString.Trim
                txtModel.Text = .Item("Model").ToString.Trim
                txtSize.Text = .Item("Size").ToString.Trim
                txtMaterial.Text = .Item("Material").ToString.Trim
                txtColor.Text = .Item("Color").ToString.Trim
                txtKPIDays.Text = .Item("KPIDays").ToString.Trim
                txtPriceApprove.Text = .Item("PriceApprove").ToString.Trim
                txtDescription.Text = .Item("Description").ToString.Trim
                txtTarriffNo.Text = .Item("TarriffNo").ToString.Trim
                txtTarriffDescription.Text = .Item("TarriffDescription").ToString.Trim
                txtThaiTarriffDescription.Text = .Item("ThaiTarriffDescription").ToString.Trim
                txtImportDutyRate.Text = .Item("ImportDutyRate").ToString.Trim
                txtExpDay.Text = .Item("ExpDay").ToString.Trim
                ' txtPacking.Text = .Item("Packing").ToString.Trim
                txtContractPrice.Text = .Item("ContractPrice").ToString.Trim
                txtContractCurrency.Text = .Item("ContractCurrency").ToString.Trim
                txtAccCode.Text = .Item("AccCode").ToString.Trim

            End With

        End If


    End Sub

#Region "dropdown Event "
    Protected Sub ddlProductLevel1_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) Handles ddlProductLevel1.SelectedIndexChanged
        Dim ddl As DropDownList = sender
        Dim Val As String = ddl.SelectedValue.Trim
        FillLable("L1", Val, "", "")
    End Sub
    Protected Sub ddlProductLevel2_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlProductLevel2.SelectedIndexChanged
        Dim ddl As DropDownList = sender
        Dim Val As String = ddl.SelectedValue.Trim
        If Val <> "" Then
            FillLable("L2", ddlProductLevel1.SelectedValue.Trim(), Val, "")
        End If
    End Sub
    Private Sub ddlProductLevel3_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlProductLevel3.SelectedIndexChanged
        Dim ddl As DropDownList = sender
        Dim Val As String = ddl.SelectedValue.Trim
        If Val <> "" Then
            FillLable("L3", "", "", Val)
        End If
    End Sub
    Private Sub FillLable(ByVal cluster As String, ByVal L1_ID As String, ByVal L2_ID As String, ByVal L3_ID As String)
        Dim clsProducts As New PurchaseLocalStock.clsProducts(DBConnection.connection)
        Select Case cluster
            Case "L1"
                If L1_ID = "" Then
                    litL1_ID.Text = ""
                    litL1_Name.Text = ""
                Else
                    litL1_ID.Text = L1_ID
                    litL1_Name.Text = clsProducts.GetProductID_L1_OneField(L1_ID)
                End If
                '*---- Hard Code ลงไปเลย --------------
                ' 1	Spare Parts	อะไหล่	 '2	Consumable	วัสดุสิ้นเปลีอง ใช้แล้วหมดไป เช่น ดอกสว่าน	  '3	Office materials	อุปกรณ์สำนักงาน	 
                'A(Asset) 'C(Consumable) 'e(Expense) 'S(Spare) 'T(Tools) 
                If L1_ID = "1" Then
                    ddlCategory.SelectedValue = "S"
                ElseIf L1_ID = "2" Or L1_ID = "3" Then
                    ddlCategory.SelectedValue = "C"
                End If
            Case "L2"
                '-- Show Label ON L2
                litL2_ID.Text = L2_ID
                litL2_Name.Text = clsProducts.GetProductID_L2_OneField(L2_ID)
                '--- Clear ProductID เผื่อในกรณีเลือกไว้ แล้วเปลี่ยน
                litL3_ID.Text = ""
                litL4_ID.Text = ""
                txtProductID.Text = ""
                '--  Assign Data To  DDL and Clear Lable ON L3
                With ddlProductLevel3
                    .DataSource = clsProducts.GetProductID_L3("", L2_ID, L1_ID)
                    .DataValueField = "L3_ID"
                    .DataTextField = "L3_Name"
                    .DataBind()
                    .Items.Insert(0, New ListItem("", ""))
                End With

                If IsPostBack Then 'ต้องมาจากการ Postback เท่านั้น ถึงมีการ Default ค่า ProductGroup 
                    '-- Default Product ตัวคุม --- 
                    Dim defaultVal() As String = clsProducts.GetProductID_L2_DefaultProductGroup(L2_ID)
                    Dim DefaultProductGroupID1 As String = defaultVal(0)
                    Dim DefaultProductGroupID2 As String = defaultVal(1)
                    If DefaultProductGroupID1 <> "" Then
                        ddlProductGroupIDL1.SelectedValue = DefaultProductGroupID1
                        ddlProductGroupIDL1_SelectedIndexChanged(ddlProductGroupIDL1, Nothing)
                        If DefaultProductGroupID2 <> "" Then
                            ddlProductGroupIDL2.SelectedValue = DefaultProductGroupID1 & "-" & DefaultProductGroupID2
                            ddlProductGroupIDL2_SelectedIndexChanged(ddlProductGroupIDL2, Nothing)
                        End If
                    End If
                End If


            Case "L3"
                litL3_ID.Text = L3_ID
                litL4_ID.Text = "" 'Clear and Assign New Running
                txtProductID.Text = "" 'Clear and Assign New Running
                If litL1_ID.Text.Trim <> "" And litL2_ID.Text.Trim <> "" And litL3_ID.Text.Trim <> "" Then
                    litL4_ID.Text = clsProducts.GetNextRunning(litL1_ID.Text.Trim, litL2_ID.Text.Trim, litL3_ID.Text.Trim)
                    txtProductID.Text = litL1_ID.Text.Trim & litL2_ID.Text.Trim & litL3_ID.Text.Trim & litL4_ID.Text.Trim
                    If ddlProductLevel3.SelectedItem IsNot Nothing Then : txtProductName.Text = ddlProductLevel3.SelectedItem.Text : End If
                    'ใส่ตัวเลือกให้ อะไหล่ทดแทน
                    With ddlProductInstead ' isnull(ProductInsteadID,'') = '' คือเลือกตัวที่เป็น ProductID ตัวหลักเท่านั้น มาเป็นตัวอะไหล่ทดแทนได้
                        .DataSource = clsProducts.GetProductByID(litL1_ID.Text.Trim & litL2_ID.Text.Trim & litL3_ID.Text.Trim, "", " isnull(ProductInsteadID,'') = '' ")
                        .DataValueField = "ProductID"
                        .DataTextField = "ProductNameShow"
                        .DataBind()
                        .Items.Insert(0, New ListItem("", ""))
                    End With
                End If
            Case "ProductGroup" ' เมื่อกด ddlProductGroupIDL1 แล้วให้มาใส่ค่าใน ddlProductGroupIDL2
                With ddlProductGroupIDL2
                    .DataSource = clsProducts.GetProductByGroupID(L1_ID)
                    .DataValueField = "ProductID"
                    .DataTextField = "ProductName"
                    .DataBind()
                    .Items.Insert(0, New ListItem("", ""))
                End With
            Case "ProductGroupID" ' เมื่อกด ddlProductGroupIDL1 แล้วให้มาใส่ค่าใน ddlProductGroupIDL2
                litProductGroupID.Text = L2_ID
        End Select

    End Sub

    Private Sub ddlProductGroupIDL1_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlProductGroupIDL1.SelectedIndexChanged
        Dim ddl As DropDownList = sender
        Dim Val As String = ddl.SelectedValue.Trim
        litProductGroupID.Text = ""
        If Val <> "" Then
            FillLable("ProductGroup", Val, "", "")
        End If
    End Sub

    Private Sub ddlProductGroupIDL2_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlProductGroupIDL2.SelectedIndexChanged
        Dim ddl As DropDownList = sender
        Dim Val As String = ddl.SelectedValue.Trim
        litProductGroupID.Text = ""
        If Val <> "" Then
            FillLable("ProductGroupID", "", Val, "")
        End If
    End Sub
#End Region

#Region " Save & Edit "

    Protected Sub btSave_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btSave.Click
        If ValidateCtl() <> "" Then
            Exit Sub
        End If
        Dim Success As Boolean = False
        '--------------------  Save File  Upload และ Get URL   - ----------------------------------
        Dim _FileUpload() As String = SaveFile()
        Dim URLPicture1 As String = _FileUpload(0)
        Dim URLPicture2 As String = _FileUpload(1)
        Dim URLPicture3 As String = _FileUpload(2)
        Dim URLSpecification As String = _FileUpload(3)
        Dim URLTechnicalData As String = _FileUpload(4)
        Dim URLBrochure As String = _FileUpload(5)
        Dim URLHealthSafety As String = _FileUpload(6)
        '-------------------------------------------------------

        Dim con As SqlConnection = DBConnection.connectionEnt '************ ProductID ที่เพิ่มใหม่ทุกตัวต้อง Insert ลง Ent_db แต่ทุก Off_..... จะมี View ดึงไป
        con.Open()
        Dim trans As SqlTransaction = con.BeginTransaction()
        Dim clsProducts As New PurchaseLocalStock.clsProducts(con, trans)
        Try
            '---- Insert Products -------
            clsProducts.Insert(txtProductID.Text.Trim, txtProductName.Text, _
                               txtBrand.Text.Trim, txtCapacity.Text.Trim, txtModel.Text.Trim, txtSize.Text.Trim, txtMaterial.Text.Trim, txtColor.Text.Trim, _
                                litProductGroupID.Text.Trim, ddlProductInstead.SelectedValue.Trim, ddlUnit.SelectedValue.Trim, _
                                 URLBrochure, URLPicture1, URLPicture2, URLPicture3, URLSpecification, URLHealthSafety, URLTechnicalData, _
                                 ddlSupplierID1.SelectedValue.Trim, ddlSupplierID2.SelectedValue.Trim, _
                                 txtKPIDays.Text.Trim, ddlCategory.SelectedValue.Trim, txtPriceApprove.Text.Trim, _
                                 ddlPurchaseOfficer.SelectedValue.Trim, txtDescription.Text.Trim, txtTarriffNo.Text.Trim, txtTarriffDescription.Text.Trim, txtThaiTarriffDescription.Text.Trim, _
                             txtImportDutyRate.Text.Trim, txtExpDay.Text.Trim, _
                                 ddlPack.SelectedValue.Trim, txtContractPrice.Text.Trim, txtContractCurrency.Text.Trim, txtAccCode.Text.Trim, txtStockMin.Text, txtStockMax.Text, True)
            '--- Insert Log -------------
            Dim clsDocumentTrace As New PurchaseLocalStock.clsDocumentTrace(con, trans)
            If Session("UserName") IsNot Nothing Then
                clsDocumentTrace.Insert("PRD", "0", txtProductID.Text.Trim, Session("UserName").ToString, "A")
            Else
                clsDocumentTrace.Insert("PRD", "0", txtProductID.Text.Trim, "", "A")
            End If
            '-------------------------
            trans.Commit()
            Success = True
        Catch ex As Exception
            trans.Rollback()
            Throw ex
        Finally
            trans = Nothing
            con.Close()
        End Try
        If Success = True Then
            BackToView(txtProductID.Text.Trim)
        End If
    End Sub

    Private Sub btSaveEdit_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btSaveEdit.Click
        If ValidateCtl() <> "" Then
            Exit Sub
        End If
        Dim Success As Boolean = False
        '--------------------  Save File  Upload และ Get URL   - ----------------------------------
        Dim _FileUpload() As String = SaveFile()
        Dim URLPicture1 As String = _FileUpload(0)
        Dim URLPicture2 As String = _FileUpload(1)
        Dim URLPicture3 As String = _FileUpload(2)
        Dim URLSpecification As String = _FileUpload(3)
        Dim URLTechnicalData As String = _FileUpload(4)
        Dim URLBrochure As String = _FileUpload(5)
        Dim URLHealthSafety As String = _FileUpload(6)
        '-------------------------------------------------------

        Dim con As SqlConnection = DBConnection.connectionEnt '************ ProductID ที่เพิ่มใหม่ทุกตัวต้อง Insert ลง Ent_db แต่ทุก Off_..... จะมี View ดึงไป
        con.Open()
        Dim trans As SqlTransaction = con.BeginTransaction()
        Dim clsProducts As New PurchaseLocalStock.clsProducts(con, trans)
        Try
            '---- Update Products -------
            clsProducts.Update(txtProductID.Text.Trim, txtProductName.Text, _
                               txtBrand.Text.Trim, txtCapacity.Text.Trim, txtModel.Text.Trim, txtSize.Text.Trim, txtMaterial.Text.Trim, txtColor.Text.Trim, _
                                litProductGroupID.Text.Trim, ddlProductInstead.SelectedValue.Trim, ddlUnit.SelectedValue.Trim, _
                                 URLBrochure, URLPicture1, URLPicture2, URLPicture3, URLSpecification, URLHealthSafety, URLTechnicalData, _
                                 ddlSupplierID1.SelectedValue.Trim, ddlSupplierID2.SelectedValue.Trim, _
                                 txtKPIDays.Text.Trim, ddlCategory.SelectedValue.Trim, txtPriceApprove.Text.Trim, _
                                 ddlPurchaseOfficer.SelectedValue.Trim, txtDescription.Text.Trim, txtTarriffNo.Text.Trim, txtTarriffDescription.Text.Trim, txtThaiTarriffDescription.Text.Trim, _
                             txtImportDutyRate.Text.Trim, txtExpDay.Text.Trim, _
                                 ddlPack.SelectedValue.Trim, txtContractPrice.Text.Trim, txtContractCurrency.Text.Trim, txtStockMin.Text, txtStockMax.Text, txtAccCode.Text.Trim)
            '--- Insert Log -------------
            Dim clsDocumentTrace As New PurchaseLocalStock.clsDocumentTrace(con, trans)
            If Session("UserName") IsNot Nothing Then
                clsDocumentTrace.Insert("PRD", "0", txtProductID.Text.Trim, Session("UserName").ToString, "E")
            Else
                clsDocumentTrace.Insert("PRD", "0", txtProductID.Text.Trim, "", "E")
            End If
            '-------------------------
            trans.Commit()
            Success = True
        Catch ex As Exception
            trans.Rollback()
            Throw ex
        Finally
            trans = Nothing
            con.Close()
        End Try
        If Success = True Then
            BackToView(txtProductID.Text.Trim)
        End If
    End Sub

    Protected Sub btCancel_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btCancel.Click
        BackToView(txtProductID.Text.Trim)
    End Sub

    Private Function SaveFile() As String()
        Dim Arr(6) As String
        Dim URLPicture1 As String = "", URLPicture2 As String = "", URLPicture3 As String = "", URLSpecification As String = "", URLTechnicalData As String = "", URLBrochure As String = "", URLHealthSafety As String = ""
        If txtPicture1.Text.Trim <> "" Or txtPicture2.Text.Trim <> "" Or txtPicture3.Text.Trim <> "" Or txtSpecification.Text.Trim <> "" Or txtTechnicalData.Text.Trim <> "" Or txtBrochure.Text.Trim <> "" Or txtHealthSafety.Text.Trim <> "" Then
            clsWebUtility.CreateDirectory(txtProductID.Text.Trim) 'เข้าไป Check ว่ามี Folder Products  ที่ Server หรือยัง ถ้ายัง ให้สร้างไว้
            Dim URLPicture1_New As String = clsWebUtility.SaveFile(fuPicture1, txtProductID.Text.Trim).Trim
            Dim URLPicture2_New As String = clsWebUtility.SaveFile(fuPicture2, txtProductID.Text.Trim).Trim
            Dim URLPicture3_New As String = clsWebUtility.SaveFile(fuPicture3, txtProductID.Text.Trim).Trim
            Dim URLSpecification_New As String = clsWebUtility.SaveFile(fuSpecification, txtProductID.Text.Trim).Trim
            Dim URLTechnicalData_New As String = clsWebUtility.SaveFile(fuTechnicalData, txtProductID.Text.Trim).Trim
            Dim URLBrochure_New As String = clsWebUtility.SaveFile(fuBrochure, txtProductID.Text.Trim).Trim
            Dim URLHealthSafety_New As String = clsWebUtility.SaveFile(fuHealthSafety, txtProductID.Text.Trim).Trim


            URLPicture1 = IIf(URLPicture1_New <> "", URLPicture1_New, txtPicture1.Text.Trim) ' txtPicture1.Text เป็น URL เก่าตอน Gen อยู่แล้ว  ถ้าไม่มีการ Upload เข้ามาใหม่ (URLPicture1_New จะมี <>"") ก็ให้ใชัค่าเก่า Save
            URLPicture2 = IIf(URLPicture2_New <> "", URLPicture2_New, txtPicture2.Text.Trim)
            URLPicture3 = IIf(URLPicture3_New <> "", URLPicture3_New, txtPicture3.Text.Trim)
            URLSpecification = IIf(URLSpecification_New <> "", URLSpecification_New, txtSpecification.Text.Trim)
            URLTechnicalData = IIf(URLTechnicalData_New <> "", URLTechnicalData_New, txtTechnicalData.Text.Trim)
            URLBrochure = IIf(URLBrochure_New <> "", URLBrochure_New, txtBrochure.Text.Trim)
            URLHealthSafety = IIf(URLHealthSafety_New <> "", URLHealthSafety_New, txtHealthSafety.Text.Trim)
        End If
        Arr(0) = URLPicture1
        Arr(1) = URLPicture2
        Arr(2) = URLPicture3
        Arr(3) = URLSpecification
        Arr(4) = URLTechnicalData
        Arr(5) = URLBrochure
        Arr(6) = URLHealthSafety
        Return Arr
    End Function
    Private Sub BackToView(ByVal ProductID As String)
        If ProductID <> "" Then
            Response.Redirect("ProductView.aspx?productid=" & ProductID)
        Else 'ถ้าไม่มี ProductId ให้กลับไปหน้า List เลย
            Response.Redirect("ProductList.aspx")
        End If

    End Sub
#End Region
#Region " Validate Controls "
    Private Function ValidateCtl() As String
        litErrorMsg.Text = ""
        Dim ErrorMsg As String = ""
        If txtProductID.Text = "" Or txtProductName.Text = "" Then
            ErrorMsg &= "Please fill ProductID Or ProductName. </br>"
        End If
        If litProductGroupID.Text.Trim = "" Then
            ErrorMsg &= "Please fill Product Group. </br>"
        End If
        If ddlUnit.SelectedValue = "" Then
            ErrorMsg &= "Please fill Unit. </br>"
        End If
        litErrorMsg.Text = ErrorMsg
        Return ErrorMsg
    End Function
#End Region

End Class