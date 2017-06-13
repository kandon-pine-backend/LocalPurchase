Imports AcessData
Imports System.Data
Imports System.Data.SqlClient

Partial Public Class ProductView
    Inherits System.Web.UI.Page
    Dim clsSupplier As New PurchaseLocalStock.clsSuppliers(DBConnection.connection)
    Dim _ProductID As String = ""
    Dim _Mode As String = ""
    Private Sub ProductEntry_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        Dim clsWebUtility As New clsWebUtility
        clsWebUtility.ShowMasterDetail(Master)
        clsWebUtility.litPageName.Text = "Product"
        clsWebUtility.litMode.Text = " View "
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            If Request("productid") IsNot Nothing Then 'ต้องเอาค่ามาเก็บใน HiddenField ก่อนเนื่องจากส่งค่ามาแบบ Post เพราะ Refresh ตอน PostBack ค่ามันจะหาย

                '****************** ย้าย ระบบ Product ไปอยู่ที่ Project LocalCommonWeb ************************
                Response.Redirect("/LocalCommonWeb/Product/ProductView.aspx?productid=" & Request("productid"))
                '*********************************************
                txtProductID.Text = Request("productid").ToString
                litProductID.Text = Request("productid").ToString
            End If
            If Request("btmode") IsNot Nothing Then
                HbtMode.Value = Request("btmode").ToString.Trim.ToLower
            End If

            ShowData()
            ShowLog()
        End If
    End Sub



    Private Sub ShowData()
        If litProductID.Text.Trim = "" Then Exit Sub
        Dim clsProducts As New PurchaseLocalStock.clsProducts(DBConnection.connection)
        Dim clsPack As New PurchaseLocalStock.clsPack(DBConnection.connection)
        Dim dt As DataTable = clsProducts.GetProducs(litProductID.Text.Trim, "")

        If dt.Rows.Count = 1 Then
            With dt.Rows(0)

                Dim Active As Boolean = clsWebUtility.CV_ObjToBoolean(.Item("Active"), True)
                If Active = True Then : btInactive.Visible = True : Else : btActive.Visible = True : End If

                Dim _ProductID As String = litProductID.Text.Trim
                Dim _ProductLevel1 As String = _ProductID.Substring(0, 1)
                Dim _ProductLevel2 As String = _ProductID.Substring(1, 1)
                Dim _ProductLevel3 As String = _ProductID.Substring(2, 3)

                litL1_Name.Text = clsProducts.GetProductID_L1_OneField(_ProductLevel1)
                litL2_Name.Text = clsProducts.GetProductID_L2_OneField(_ProductLevel2)
                litL3_Name.Text = clsProducts.GetProductID_L3_OneField(_ProductLevel3)
                ' ProdouctGRoupID ก็เป็น ProductID ตัวนึง ที่มี '-'
                ' _ProductInsteadID ก็เป้น ProductID ตัวนึงที่มี ไม่ตัวลูก
                Dim _ProductGroupID As String = .Item("ProductGroupID").ToString.Trim
                Dim _ProductInsteadID As String = .Item("ProductInsteadID").ToString.Trim

                litProductGroupID.Text = _ProductGroupID
                litProductGroupName.Text = clsProducts.GetProductName(_ProductGroupID)

                litProductInsteadID.Text = _ProductInsteadID
                litProductInsteadName.Text = clsProducts.GetProductName(_ProductInsteadID)

                litCategoryName.Text = clsProducts.GetProductClassName(.Item("Category").ToString.Trim)

                litBrochure.Text = "<a href='" & .Item("Brochure").ToString.Trim & "' target='_blank' class='ArGray12BWithLine' >" & .Item("Brochure").ToString.Trim & "</a>"
                litSpecification.Text = "<a href='" & .Item("Specification").ToString.Trim & "' target='_blank' class='ArGray12BWithLine'  >" & .Item("Specification").ToString.Trim & "</a>"
                litPicture1.Text = "<a href='" & .Item("Picture1").ToString.Trim & "' target='_blank' class='ArGray12BWithLine'  >" & .Item("Picture1").ToString.Trim & "</a>"
                litPicture2.Text = "<a href='" & .Item("Picture2").ToString.Trim & "' target='_blank' class='ArGray12BWithLine'  >" & .Item("Picture2").ToString.Trim & "</a>"
                litPicture3.Text = "<a href='" & .Item("Picture3").ToString.Trim & "' target='_blank' class='ArGray12BWithLine'  >" & .Item("Picture3").ToString.Trim & "</a>"
                litHealthSafety.Text = "<a href='" & .Item("Brochure").ToString.Trim & "' target='_blank' class='ArGray12BWithLine'  >" & .Item("HealthSafety").ToString.Trim & "</a>"
                litTechnicalData.Text = "<a href='" & .Item("Brochure").ToString.Trim & "' target='_blank' class='ArGray12BWithLine'  >" & .Item("TechnicalData").ToString.Trim & "</a>"

                litSupplierID1.Text = .Item("SupplierID1").ToString.Trim
                litSupplierID2.Text = .Item("SupplierID2").ToString.Trim
                litSupplierName1.Text = clsWebUtility.GenSupplierLink(litSupplierID1.Text, clsSupplier.GetSupplierName(litSupplierID1.Text), True)
                litSupplierName2.Text = clsWebUtility.GenSupplierLink(litSupplierID2.Text, clsSupplier.GetSupplierName(litSupplierID2.Text), True)

                litProductName.Text = .Item("ProductName").ToString.Trim
                litBrand.Text = .Item("Brand").ToString.Trim
                litCapacity.Text = .Item("Capacity").ToString.Trim
                litModel.Text = .Item("Model").ToString.Trim
                litSize.Text = .Item("Size").ToString.Trim
                litMaterial.Text = .Item("Material").ToString.Trim
                litColor.Text = .Item("Color").ToString.Trim
                litUnit.Text = .Item("Unit").ToString.Trim
                litStockMin.Text = .Item("StockMin").ToString.Trim
                litStockMax.Text = .Item("StockMax").ToString.Trim
                litKPIDays.Text = .Item("KPIDays").ToString.Trim
                litPriceApprove.Text = .Item("PriceApprove").ToString.Trim
                litPack.Text = clsPack.GetPackName(.Item("PackID").ToString.Trim)
                litPurchaseOfficer.Text = .Item("PurchaseOfficer").ToString.Trim
                litDescription.Text = .Item("Description").ToString.Trim
                litTarriffNo.Text = .Item("TarriffNo").ToString.Trim
                litTarriffDescription.Text = .Item("TarriffDescription").ToString.Trim
                litThaiTarriffDescription.Text = .Item("ThaiTarriffDescription").ToString.Trim
                litImportDutyRate.Text = .Item("ImportDutyRate").ToString.Trim
                litExpDay.Text = .Item("ExpDay").ToString.Trim
                litContractPrice.Text = .Item("ContractPrice").ToString.Trim
                litContractCurrency.Text = .Item("ContractCurrency").ToString.Trim
                litAccCode.Text = .Item("AccCode").ToString.Trim

            End With

        End If
        Dim dtSupplierInLot As DataTable = clsSupplier.GetSupplierInLot(litProductID.Text.Trim)
        rptSupplierList.DataSource = dtSupplierInLot
        rptSupplierList.DataBind()

    End Sub

    Private Sub ShowLog()
        If litProductID.Text.Trim = "" Then Exit Sub
        Dim clsDocumentTrace As New PurchaseLocalStock.clsDocumentTrace(DBConnection.connectionEnt)
        Dim DT_Log As DataTable = clsDocumentTrace.GetAll(litProductID.Text.Trim, "PRD")
        rptLog.DataSource = DT_Log
        rptLog.DataBind()
    End Sub
    Protected Sub btList_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btList.Click
        If txtProductID.Text = "" Then
            Exit Sub
        End If
        Response.Redirect("ProductList.aspx")
    End Sub

    Private Sub btFind_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btFind.Click
        If txtProductID.Text.Length <> 10 Then
            Exit Sub
        End If
        Response.Redirect("ProductView.aspx?productid=" & txtProductID.Text.Trim)

    End Sub

    Protected Sub btEdit_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btEdit.Click
        If txtProductID.Text.Length <> 10 Then
            Exit Sub
        End If
        Response.Redirect("ProductEntry.aspx?btmode=edit&productid=" & txtProductID.Text.Trim)
    End Sub

    Protected Sub btAdd_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btAdd.Click
        Response.Redirect("ProductEntry.aspx?btmode=add")
    End Sub

    Protected Sub btActive_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btActive.Click
        Dim con As SqlConnection = DBConnection.connectionEnt
        Dim Success As Boolean = False
        con.Open()
        Dim trans As SqlTransaction = con.BeginTransaction()
        Dim clsProducts As New PurchaseLocalStock.clsProducts(con, trans)
        Try
            clsProducts.UpdateActiveStatus(litProductID.Text.Trim, True)
            '--- Insert Log Action Y = Yes ใช้งาน -------------
            Dim clsDocumentTrace As New PurchaseLocalStock.clsDocumentTrace(con, trans)
            If Session("UserName") IsNot Nothing Then
                clsDocumentTrace.Insert("PRD", "0", txtProductID.Text.Trim, Session("UserName").ToString, "Y")
            Else
                clsDocumentTrace.Insert("PRD", "0", txtProductID.Text.Trim, "", "Y")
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
            Response.Redirect("ProductView.aspx?productid=" & litProductID.Text.Trim)
        End If
    End Sub

    Private Sub btInactive_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btInactive.Click
        Dim con As SqlConnection = DBConnection.connectionEnt
        Dim Success As Boolean = False
        con.Open()
        Dim trans As SqlTransaction = con.BeginTransaction()
        Dim clsProducts As New PurchaseLocalStock.clsProducts(con, trans)
        Try
            clsProducts.UpdateActiveStatus(litProductID.Text.Trim, False)
            '--- Insert Log Action N = No ไม่ใช้งาน -------------
            Dim clsDocumentTrace As New PurchaseLocalStock.clsDocumentTrace(con, trans)
            If Session("UserName") IsNot Nothing Then
                clsDocumentTrace.Insert("PRD", "0", txtProductID.Text.Trim, Session("UserName").ToString, "N")
            Else
                clsDocumentTrace.Insert("PRD", "0", txtProductID.Text.Trim, "", "N")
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
            Response.Redirect("ProductView.aspx?productid=" & litProductID.Text.Trim)
        End If

    End Sub

    Protected Sub btShowLot_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btShowLot.Click
        Response.Redirect("/Entry/ProductLotlist.asp?ProductID=" & litProductID.Text.Trim)
    End Sub
End Class