Imports System.Data
Imports PurchaseLocalData
Imports System.Data.SqlClient
Imports AcessData
Imports PINE.Common.DocumentTrace.Data
Imports PINE.Common.DocumentTrace.BL
Imports PINE.Utility.DataConvertion

Partial Public Class PurchasingEntry
    Inherits System.Web.UI.Page

#Region "Field"
    Private _Count As Integer = 0
    Private _Validation As Boolean = True
    Private ListManagement As New ListManagement
#End Region

#Region "Function Defualt Data"

    Public Sub GetParameter()
        Try
            If Request("POID") IsNot Nothing Then hidPOID.Value = Request("POID") Else hidPOID.Value = 0
            If Request("RID") IsNot Nothing Then hidRID.Value = Request("RID") Else hidRID.Value = 0
            If Request("btMode") IsNot Nothing Then hidMode.Value = Request("btMode") Else hidMode.Value = String.Empty
            If Request("PRNO") IsNot Nothing Then hidPRNo.Value = Request("PRNO") Else hidPRNo.Value = String.Empty
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Private Function AssingRowDefualt(ByVal strTextValue As String, ByVal strValue As String, ByVal dt As DataTable, ByVal addRow As Boolean)
        Try
            If addRow Then
                Dim row As DataRow = dt.NewRow
                row(strValue) = String.Empty
                row(strTextValue) = String.Empty
                dt.Rows.InsertAt(row, 0)
            End If
            Return dt
        Catch ex As Exception
            Throw ex
        End Try
    End Function

    Private Sub LoadDefaultControl()
        Try
            Dim clsUser As New clsUser(DBConnection.connection)
            Dim clsPurchaseComapre As New clsPurchaseCompare(DBConnection.connection)
            Dim clsCompany As New clsCompany(DBConnection.connectionEnt)
            Dim clsPCGroup As New clsPCGroup(DBConnection.connection)
            Dim dt As New DataTable
            dt = clsUser.GetListAll
            'Load user to control dropdownlist purchase officer
            With ddlPurchaseOfficer
                .DataSource = AssingRowDefualt("UserName", "UserName", dt, True)
                .DataTextField = "UserName"
                .DataValueField = "UserName"
                .DataBind()
            End With
            ddlPurchaseOfficer.SelectedValue = Session("UserName").ToString
            'Load Compare pirce to Control dropdownlist compare pirce
            dt = clsPurchaseComapre.GetListPurchaseCompareAll
            With ddlCompare
                .DataSource = AssingRowDefualt("Compare", "CP", dt, True)
                .DataTextField = "Compare"
                .DataValueField = "CP"
                .DataBind()
            End With
            dt = AssingRowDefualt("DivisionCode", "DivisionCode", clsUser.GetDivision, True)
            With ddlDivisionRequest
                .DataSource = dt
                .DataTextField = "DivisionCode"
                .DataValueField = "DivisionCode"
                .DataBind()
            End With
            With ddlDivisionFor
                .DataSource = dt
                .DataTextField = "DivisionCode"
                .DataValueField = "DivisionCode"
                .DataBind()
            End With
            'Load Location Receive Order
            Dim dictionary As New Dictionary(Of Integer, String)
            dictionary = Utility.GetListXML("ReceiveLocation")
            ddlLocation.Items.Add(New ListItem(String.Empty, String.Empty))
            For Each data As KeyValuePair(Of Integer, String) In dictionary
                With ddlLocation
                    .Items.Add(New ListItem(data.Value, data.Value))
                End With
            Next
            
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Private Sub IntialControl()
        Try
            LoadDefaultControl()
            Select Case hidMode.Value.Trim
                Case "Post"
                    btAcion.Text = "SaveAdd"
                    BindingControlSaveAdd()
                    LoadControlDefualtGrid(LoadDataTable)
                    LoadFooterControlPR()
                Case "Add from P/R"
                    btAcion.Text = "SaveAdd"
                    Dim strNewKeyPRNO As String()

                    If Request("Selected") IsNot Nothing Then
                        strNewKeyPRNO = Request("Selected").Split(",")
                        For Each strPRNO As String In strNewKeyPRNO
                            hidPRNo.Value &= "'" & strPRNO & "',"
                        Next
                    End If
                    If hidPRNo.Value.Length > 0 Then hidPRNo.Value = hidPRNo.Value.Remove(hidPRNo.Value.Length - 1, 1)
                    BindingControlSaveAdd()
                    LoadControlDefualtGrid(LoadDataTable, True)
                Case "Add"
                    btAcion.Text = "SaveAdd"
                    BindingControlSaveAdd()
                    LoadControlDefualtGrid(LoadDataTable)
                Case "Edit"
                    btAcion.Text = "SaveEdit"
                    BindingControlEdit()
                    LoadControlDefualtGrid(LoadDataTable)
                Case "Revise"
                    Dim clspurchaseLocal As New clsPurchaseLocal(DBConnection.connection)
                    btAcion.Text = "Revise"
                    BindingControlEdit()
                    LoadControlDefualtGrid(LoadDataTable)
                    lblPOID.Text = DBConnection.poCompany & "Reviece"
                Case "Insert P/R"
                    btAcion.Text = "SaveEdit"
                    BindingControlEdit()
                    Dim strNewKeyPRNO As String()

                    If Request("Selected") IsNot Nothing Then
                        strNewKeyPRNO = Request("Selected").Split(",")
                        For Each strPRNO As String In strNewKeyPRNO
                            hidPRNo.Value &= "'" & strPRNO & "',"
                        Next
                    End If
                    If hidPRNo.Value.Length > 0 Then hidPRNo.Value = hidPRNo.Value.Remove(hidPRNo.Value.Length - 1, 1)
                    LoadControlDefualtGrid(LoadDataTable, True)
                Case Else
                    btAcion.Text = "SaveAdd"
                    BindingControlSaveAdd()
                    LoadControlDefualtGrid(LoadDataTable)
            End Select
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Private Sub BindingControlSaveAdd()
        Try '
            lblPOID.Text = DBConnection.poCompany & "autorun"
            txtDateOrder.Text = DateTime.Now.ToString("dd MMM yyyy")
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Private Sub BindingControlEdit()
        Try
            Dim clsPurchaseLocal As New clsPurchaseLocal(DBConnection.connection)
            Dim dt As New DataTable
            dt = clsPurchaseLocal.GetPurchaseOrderByID(hidPOID.Value, hidRID.Value)
            For Each row As DataRow In dt.Rows
                lblPOID.Text = DBConnection.poCompany & row("PurchaseID").ToString & " R" & row("RevisionId").ToString
                txtDateOrder.Text = CDate(row("DateOrder")).ToString("dd MMM yyyy")
                txtSupplier.Text = row("SupplierName").ToString
                hidSupplierID.Value = row("SupplierID").ToString
                txtContact.Text = row("Attn").ToString
                txtTel.Text = row("AgentTel").ToString
                BindingPaymnetBy(row("PaymentBy"))
                txtCredit.Text = row("PaymentReference").ToString
                txtDateOfDelivery.Text = row("Delivery_Shipment").ToString
                txtInvoice.Text = row("INVNO").ToString
                txtInvoiceDate.Text = Utility.FDate(row("INVDate").ToString)
                txtTax.Text = row("BLNO").ToString
                txtTaxDate.Text = Utility.FDate(row("BLDate").ToString)
                txtDateOfDelivery.Text = Utility.FDate(row("EstimateDep1").ToString)
                txtEstimateDep2.Text = Utility.FDate(row("EstimateDep2").ToString)
                txtEstimateDep3.Text = Utility.FDate(row("EstimateDep3").ToString)
                txtEstimateDep4.Text = Utility.FDate(row("EstimateDep4").ToString)
                txtDateArrive.Text = Utility.FDate(row("DateArrive").ToString)
                EstimateArr1.Text = Utility.FDate(row("EstimateArr1").ToString)
                EstimateArr2.Text = Utility.FDate(row("EstimateArr2").ToString)
                EstimateArr3.Text = Utility.FDate(row("EstimateArr3").ToString)
                EstimateArr4.Text = Utility.FDate(row("EstimateArr4").ToString)
                txtReceiveBy.Text = row("InsuranceNo").ToString
                InfoDate1.Text = Utility.FDate(row("InfoDate1").ToString)
                InfoDate2.Text = Utility.FDate(row("InfoDate2").ToString)
                InfoDate3.Text = Utility.FDate(row("InfoDate3").ToString)
                InfoDate4.Text = Utility.FDate(row("InfoDate4").ToString)
                ddlLocation.SelectedValue = row("ReceiveLocation").ToString
                ddlDivisionRequest.SelectedValue = row("PRDivision").ToString
                txtRequestBy.Text = row("ShippingAgent").ToString
                txtTotal.Text = row("TotalPrice").ToString
                ddlDivisionFor.SelectedValue = row("ForDivision").ToString
                txtFor.Text = row("InsuranceCompany").ToString
                txtPRNo.Text = row("PRNO").ToString
                txtPRDate.Text = Utility.FDate(row("PRDate").ToString)
                txtRepairNo.Text = row("TRNO").ToString
                txtVatRate.Text = row("VatRate").ToString
                txtVat.Text = row("Vat").ToString
                txtGrandTotal.Text = row("GrandTotal").ToString
                ddlCompare.SelectedValue = row("CP").ToString
                ddlPurchaseOfficer.SelectedValue = row("PurchaseOfficer").ToString
                ChkCancelPO.Checked = row("CancelPO")
                checkNote.Checked = row("PrintNote")
                txtNote.Text = Utility.DeFeed(row("Note").ToString)
                txtNoteForShipment.Text = Utility.DeFeed(row("NoteForShipmentReport").ToString)
                If String.IsNullOrEmpty(row("TotalDiscount").ToString) Then txtDiscount.Text = 0 Else txtDiscount.Text = row("TotalDiscount").ToString
                If row("Condition1") IsNot DBNull.Value Then CheckBox1.Checked = row("Condition1") Else CheckBox1.Checked = False
                If row("Condition2") IsNot DBNull.Value Then CheckBox2.Checked = row("Condition2") Else CheckBox2.Checked = False
                If row("Condition3") IsNot DBNull.Value Then CheckBox3.Checked = row("Condition3") Else CheckBox3.Checked = False
                If row("Condition4") IsNot DBNull.Value Then CheckBox4.Checked = row("Condition4") Else CheckBox4.Checked = False
                If row("Condition5") IsNot DBNull.Value Then CheckBox5.Checked = row("Condition5") Else CheckBox5.Checked = False
                ddlCompare.SelectedValue = row("NewKey").ToString
            Next
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Private Sub BindingPaymnetBy(ByVal paymentBy As String)
        Select Case paymentBy
            Case "T/T"
                radCash.Checked = True
                txtCredit.Enabled = False
            Case "L/C"
                radCredit.Checked = True
                txtCredit.Enabled = True
            Case "INS"
                radInstallment.Checked = True
                txtCredit.Enabled = False
        End Select
    End Sub

    Private Function LoadDataTable() As DataTable
        Try
            Dim clsPurchaseLocal As New clsPurchaseLocal(DBConnection.connection)
            Dim dt As New DataTable
            dt = clsPurchaseLocal.GetPurchaseOrderDetail(hidPOID.Value, hidRID.Value)
            Return dt
        Catch ex As Exception
            Throw ex
        End Try
    End Function

    Private Sub LoadControlDefualtGrid(ByVal dt As DataTable, Optional ByVal post As Boolean = False)
        Try
            Dim dtRDetail As New DataTable
            Dim clsPurchaseLocal As New clsPurchaseLocal(DBConnection.connection)
            'dtRDetail in mean table purchaseRequestDeatial
            Dim PRNo As String = String.Empty
            If post Then
                dtRDetail = clsPurchaseLocal.GetPurchaseRequestDetailed(hidPRNo.Value)
            Else
                dtRDetail = clsPurchaseLocal.GetPurchaseRequestDetail(hidPRNo.Value)
            End If


            Dim prCount As Integer = 0
            Dim count As Integer = dt.Rows.Count
            Dim aNote(8, prCount) As String
            For Each rows As DataRow In dtRDetail.Rows
                Dim row As DataRow = dt.NewRow
                count += 1
                row("PurchaseID") = hidPOID.Value
                row("No") = count
                row("TotalQty") = rows("Quantity")
                row("Unit") = rows("Unit")
                row("UnitCost") = 0
                row("Discount") = 0
                row("Amount") = 0
                row("UnitCost") = 0
                row("ProductID") = rows("ProductID").ToString
                row("ProductName") = rows("ProductName").ToString
                row("SProductName") = rows("Detail").ToString & " " & rows("Brand").ToString & " " & rows("Capacity").ToString & " " & rows("Model").ToString & " " & rows("Size").ToString & " " & rows("Material").ToString & " " & rows("Color").ToString
                row("PRNO") = rows("PRNO")
                row("ItemNo") = rows("ItemNo")
                If DBConnection.poCompany = "PS" Then
                    row("AssetID") = "E"
                End If
                'row("NewKey") = rows("NewKey")
                dt.Rows.Add(row)
                If post Then
                    'Collect P/R description to form note.
                    Dim FoundItem As Integer = 0
                    For j = 1 To UBound(aNote, 2)
                        If aNote(0, j) = rows("PRNO") Then
                            FoundItem = j
                            Exit For
                        End If
                    Next
                    If FoundItem > 0 Then
                        If Len(aNote(5, FoundItem)) > 0 Then aNote(5, FoundItem) = aNote(5, FoundItem) & ", "
                        aNote(5, FoundItem) = aNote(5, FoundItem) & (count)
                    Else
                        Dim PurposeFor As String = ""
                        PurposeFor = Utility.getValInColumn("PurposeFor", rows).Trim

                        prCount = prCount + 1
                        ReDim Preserve aNote(8, prCount)
                        aNote(0, prCount) = rows("PRNO")
                        aNote(1, prCount) = rows("RequestBy")
                        aNote(2, prCount) = rows("Division")
                        aNote(3, prCount) = rows("Purpose") & IIf(PurposeFor <> "", " " & PurposeFor, "")
                        aNote(4, prCount) = rows("ForDivision")
                        aNote(5, prCount) = count
                        aNote(6, prCount) = rows("RequestDate")
                        'aNote(7, prCount) = rows("NewKey")
                        aNote(8, prCount) = rows("RepairNo")
                    End If
                End If
            Next
            If post Then
                If prCount > 1 Then
                    txtNote.Text = ""
                    For j = 1 To UBound(aNote, 2)
                        txtNote.Text = txtNote.Text & "No : " & aNote(5, j) & vbNewLine
                        txtNote.Text = txtNote.Text & "Item : " & aNote(7, j) & " "
                        If aNote(8, j) <> "" Then txtNote.Text = txtNote.Text & "Repair No. : " & aNote(8, j)
                        txtNote.Text = txtNote.Text & vbNewLine
                        txtNote.Text = txtNote.Text & "P/R : " & aNote(0, j) & " Date : " & aNote(6, j) & " By : " & aNote(1, j) & " [" & aNote(2, j) & "]" & vbNewLine
                        txtNote.Text = txtNote.Text & "For : " & aNote(3, j) & " [" & aNote(4, j) & "]" & vbNewLine & vbNewLine

                        txtPRNo.Text = aNote(0, j)
                        txtPRDate.Text = Utility.FDate(aNote(6, j))
                        txtRequestBy.Text = aNote(1, j)
                        txtFor.Text = aNote(3, j)
                        txtRepairNo.Text = aNote(8, j)
                        'ddlOverallItem.SelectedValue = aNote(7, 1)
                        ddlDivisionFor.SelectedValue = aNote(4, 1)
                        ddlDivisionRequest.SelectedValue = aNote(2, 1)
                    Next
                Else
                    txtPRNo.Text = aNote(0, 1)
                    txtPRDate.Text = Utility.FDate(aNote(6, 1))
                    txtRequestBy.Text = aNote(1, 1)
                    txtFor.Text = aNote(3, 1)
                    txtRepairNo.Text = aNote(8, 1)
                    'ddlOverallItem.SelectedValue = aNote(7, 1)
                    ddlDivisionFor.SelectedValue = aNote(4, 1)
                    ddlDivisionRequest.SelectedValue = aNote(2, 1)
                End If
            End If
            count = dt.Rows.Count
            Dim defualtRow As Integer = 0
            Dim limitRow As Integer = 19

            If limitRow > count Then defualtRow = limitRow Else defualtRow = count + 4

            For i As Integer = count To defualtRow
                Dim row As DataRow = dt.NewRow
                row("PurchaseID") = hidPOID.Value
                row("No") = (i + 1)
                row("TotalQty") = 0
                row("UnitCost") = 0
                row("Amount") = 0
                row("Discount") = 0
                row("UnitCost") = 0
                If DBConnection.poCompany = "PS" Then
                    row("AssetID") = "E"
                End If
                dt.Rows.Add(row)
            Next
            _Count = dt.Rows.Count
            With repeaterProduct
                .DataSource = dt
                .DataBind()
            End With
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Private Sub LoadFooterControlPR()
        Dim PurposeFor As String = ""
        Try
            Dim clsPurchaseLocal As New clsPurchaseLocal(DBConnection.connection)
            Dim dt As New DataTable
            dt = clsPurchaseLocal.GetPurchaseRequest(hidPRNo.Value)
            For Each row As DataRow In dt.Rows
                PurposeFor = Utility.getValInColumn("PurposeFor", row).Trim
                txtRequestBy.Text = row("RequestBy").ToString
                ddlDivisionRequest.SelectedValue = row("Division").ToString
                txtFor.Text = row("Purpose").ToString & IIf(PurposeFor <> "", " " & PurposeFor, "")
                ddlDivisionFor.SelectedValue = row("ForDivision").ToString
                txtPRNo.Text = row("PRNO").ToString
                txtPRDate.Text = Utility.FDate(row("RequestDate").ToString)
                txtRepairNo.Text = row("RepairNo").ToString
            Next
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Private Function GetNextPOID(ByVal dateOrder As String) As Integer
        Try
            Dim clsPurchaseLocal = New clsPurchaseLocal(DBConnection.connection)
            Dim nextPOID As Integer = clsPurchaseLocal.GetMaxPurchaseID(Utility.FDate(dateOrder))
            Return nextPOID
        Catch ex As Exception
            Throw ex
        End Try
    End Function

    Private Function GetNextRID(ByVal PurchaseID As Integer) As Integer
        Try
            Dim clsPurchaseLocal = New clsPurchaseLocal(DBConnection.connection)
            Dim RID As Integer = clsPurchaseLocal.GetMaxRevisionID(PurchaseID)
            Return RID
        Catch ex As Exception
            Throw ex
        End Try
    End Function

#End Region

#Region "Javascript"
    Private Sub AssginJavaScriptControl()
        Try
            Dim eventControl As String = String.Format("validatePayment('{0}','{1}','{2}','{3}')", radCash.ClientID, radCredit.ClientID, txtCredit.ClientID, radInstallment.ClientID)
            radCash.Attributes.Add("onclick", eventControl)
            radCredit.Attributes.Add("onclick", eventControl)
            radInstallment.Attributes.Add("onclick", eventControl)
            eventControl = String.Format("Discount('{0}','{1}','{2}','{3}','{4}')", txtTotal.ClientID, txtDiscount.ClientID, txtVatRate.ClientID, txtVat.ClientID, txtGrandTotal.ClientID)
            txtDiscount.Attributes.Add("onblur", eventControl)
            txtVatRate.Attributes.Add("onblur", eventControl)
        Catch ex As Exception
            Throw ex
        End Try
    End Sub
#End Region

#Region "Get Value GridLineProdcut"

    Private Function GetValueProductDetail() As DataTable
        Try
            Dim clsPurchaseLocal As New clsPurchaseLocal(DBConnection.connection)
            Dim dt As New DataTable
            dt = clsPurchaseLocal.GetPurchaseOrderDetail(hidPOID.Value, hidRID.Value).Clone
            Dim count As Integer = 0
            For Each Items As RepeaterItem In repeaterProduct.Items
                Dim hidProductId As New HiddenField
                Dim txtSProductName As New TextBox
                Dim txtTotalQty As New TextBox
                Dim cboUnit As New DropDownList
                Dim txtPUnitCost As New TextBox
                Dim txtAmount As New TextBox
                Dim ddlAsset As New DropDownList
                Dim txtNote As New TextBox
                Dim txtProduct As New TextBox
                Dim txtDiscount As New TextBox
                Dim hidAmount As New HiddenField
                Dim txtPRNo As New TextBox
                Dim txtPRItem As New TextBox
                Dim cboPack As New DropDownList
                'Dim chkPrint As New CheckBox
                'Dim hidPRNO As New HiddenField
                'Dim hidItemPRNo As New HiddenField
                If Items.ItemType = ListItemType.Item OrElse Items.ItemType = ListItemType.AlternatingItem Then
                    hidProductId = CType(Items.FindControl("hidProductId"), WebControls.HiddenField)
                    txtSProductName = CType(Items.FindControl("txtSProductName"), WebControls.TextBox)
                    txtTotalQty = CType(Items.FindControl("txtTotalQty"), WebControls.TextBox)
                    cboUnit = CType(Items.FindControl("cboUnit"), WebControls.DropDownList)
                    txtPUnitCost = CType(Items.FindControl("txtPUnitCost"), WebControls.TextBox)
                    txtAmount = CType(Items.FindControl("txtAmount"), WebControls.TextBox)
                    ddlAsset = CType(Items.FindControl("ddlAsset"), WebControls.DropDownList)
                    txtNote = CType(Items.FindControl("txtNote"), WebControls.TextBox)
                    txtProduct = CType(Items.FindControl("txtProduct"), WebControls.TextBox)
                    hidAmount = CType(Items.FindControl("hidAmount"), WebControls.HiddenField)
                    txtPRNo = CType(Items.FindControl("txtPRNo"), WebControls.TextBox)
                    txtPRItem = CType(Items.FindControl("txtPRItem"), WebControls.TextBox)
                    cboPack = CType(Items.FindControl("cboPack"), DropDownList)
                    'hidPRNO = CType(Items.FindControl("hidPRNO"), WebControls.HiddenField)
                    'hidItemPRNo = CType(Items.FindControl("hidItemPRNo"), WebControls.HiddenField)
                    txtDiscount = CType(Items.FindControl("txtDiscount"), WebControls.TextBox)
                    'chkPrint = CType(Items.FindControl("chkPrint"), CheckBox)
                End If
                If Not String.IsNullOrEmpty(txtTotalQty.Text.Trim) AndAlso txtTotalQty.Text > 0 Then
                    count += 1
                    Dim row As DataRow = dt.NewRow
                    row("PurchaseID") = hidPOID.Value
                    row("RevisionID") = hidRID.Value
                    row("No") = count
                    row("ProductID") = hidProductId.Value
                    row("ProductName") = txtProduct.Text.Trim
                    row("SProductName") = txtSProductName.Text.Trim
                    row("TotalQty") = IIf(String.IsNullOrEmpty(txtTotalQty.Text), 0, txtTotalQty.Text)
                    row("Unit") = cboUnit.SelectedValue
                    row("UnitCost") = IIf(String.IsNullOrEmpty(txtPUnitCost.Text), 0, txtPUnitCost.Text)
                    row("Amount") = IIf(String.IsNullOrEmpty(hidAmount.Value), 0, hidAmount.Value)
                    row("AssetID") = ddlAsset.SelectedValue
                    row("PriceNote") = txtNote.Text
                    Dim pcGroup As Integer = 0
                    Dim pcSubGroup As Integer = 0
                    row("Discount") = IIf(String.IsNullOrEmpty(txtDiscount.Text), 0, txtDiscount.Text)
                    row("PCGroup") = pcGroup
                    row("PCSubGroup") = pcSubGroup
                    row("PackID") = cboPack.SelectedValue
                    row("PRNO") = txtPRNo.Text
                    row("ItemNo") = IIf(String.IsNullOrEmpty(txtPRItem.Text), 0, txtPRItem.Text)
                    row("GShow") = False 'chkPrint.Checked
                    'row("PRNO") = hidPRNo.Value
                    'row("ItemNo") = IIf(String.IsNullOrEmpty(hidItemPRNo.Value), 0, hidItemPRNo.Value)
                    dt.Rows.Add(row)
                End If
            Next
            Return dt
        Catch ex As Exception
            Throw ex
        End Try
    End Function

#End Region

#Region "Save & UpdateData"

    Private Sub TransactionSave(ByVal action As String)
        Try
            Select Case action
                Case "SaveAdd"
                    SaveAddData()
                Case "SaveEdit"
                    SaveEditData()
                Case "Revise"
                    ReviseData()
            End Select
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Public Sub SaveAddData()
        Dim nextPOID As Integer = GetNextPOID(txtDateOrder.Text)
        Dim nextRID As Integer = GetNextRID(nextPOID)
        Dim dt As New DataTable
        dt = GetValueProductDetail()
        Dim conn As SqlConnection = DBConnection.connection
        conn.Open()
        Dim transaction As SqlTransaction = conn.BeginTransaction()
        Try
            Dim paymentBy As String = String.Empty
            Dim Company As String = String.Empty

            If "PiM" <> DBConnection.companyCode Then
                Company = DBConnection.companyCode
            Else
                Company = ddCompany.SelectedValue
            End If

            If radCash.Checked Then paymentBy = "T/T" Else If radCredit.Checked Then paymentBy = "L/C" Else If radInstallment.Checked Then paymentBy = "INS"
            Dim pcgroub As Integer = 0
            Dim subpcgroup As Integer = 0
            Dim clsPurchaseLocal = New clsPurchaseLocal(conn, transaction)

            Dim priceafterdiscount As Double = 0
            Dim discount As Double = 0.0
            If Not String.IsNullOrEmpty(txtDiscount.Text.Trim) Then discount = txtDiscount.Text

            priceafterdiscount = Utility.Divide(discount, Utility.ConvertNumberObject(txtTotal.Text))

            clsPurchaseLocal.InsertPurchaseOrder(nextPOID, nextRID, txtDateOrder.Text, hidSupplierID.Value.Trim, txtDateOfDelivery.Text.Trim, EstimateArr2.Text.Trim, _
                                                 EstimateArr3.Text.Trim, EstimateArr4.Text.Trim, txtDateArrive.Text.Trim, Utility.LineFeed(txtNote).Trim, txtDateOfDelivery.Text.Trim, _
                                                 txtEstimateDep2.Text.Trim, txtEstimateDep3.Text.Trim, txtEstimateDep4.Text.Trim, txtRequestBy.Text, txtContact.Text.Trim, _
                                                 txtDateOfDelivery.Text.Trim, CheckBox1.Checked, CheckBox2.Checked, CheckBox3.Checked, CheckBox4.Checked, CheckBox5.Checked, _
                                                 txtTotal.Text, txtVatRate.Text, txtVat.Text, txtGrandTotal.Text, ddlPurchaseOfficer.SelectedValue, checkNote.Checked, InfoDate1.Text.Trim, _
                                                 InfoDate2.Text.Trim, InfoDate3.Text.Trim, InfoDate4.Text.Trim, Utility.LineFeed(txtNoteForShipment).Trim, String.Empty, txtInvoiceDate.Text.Trim, _
                                                 txtTax.Text.Trim, txtTaxDate.Text.Trim, txtRepairNo.Text.Trim, txtInvoice.Text.Trim, paymentBy, txtCredit.Text, txtFor.Text.Trim, _
                                                 txtReceiveBy.Text.Trim, txtPRNo.Text.Trim, txtPRDate.Text.Trim, ddlCompare.SelectedValue, pcgroub, subpcgroup, ddlDivisionRequest.SelectedValue, _
                                                 ddlDivisionFor.SelectedValue, ddlLocation.SelectedValue, String.Empty, String.Empty, Company, discount)
            For Each row As DataRow In dt.Rows
                clsPurchaseLocal.InsertPurchaseOrderDetailed(nextPOID, nextRID, row("No"), row("ProductID"), row("TotalQty"), row("Unit"),
                                                             row("UnitCost"), row("Amount"), String.Empty, row("SProductName"), row("PackID"),
                                                             row("PriceNote"), row("PCGroup"), row("PCSubGroup"), row("assetID"), row("Discount"),
                                                             row("Amount") * priceafterdiscount, If(row("PRNO") IsNot DBNull.Value, row("PRNo"), ""),
                                                             If(row("ItemNo") IsNot DBNull.Value, row("ItemNo"), 0), row("GShow"))
                If row("PRNO") IsNot DBNull.Value And Not String.IsNullOrEmpty(row("PRNO").ToString) Then
                    clsPurchaseLocal.UpdatePurchaseRequestDetail(nextPOID, row("NO"), row("PRNO"), row("ItemNo"))
                End If
            Next
            hidPOID.Value = nextPOID
            hidRID.Value = nextRID

            ' Document Trace
            Dim BL As New DocumentTraceBL(conn)
            BL.Transaction = transaction
            BL.Insert(New DocumentTraceClass(0, "P/O", nextPOID, nextPOID & "R" & nextRID, Session("UserName"), Now, "A"))
            transaction.Commit()
        Catch ex As Exception
            transaction.Rollback()
            Throw ex
        Finally
            transaction = Nothing
            conn.Close()
        End Try
    End Sub

    Public Sub ReviseData()
        Dim nextPOID As Integer = hidPOID.Value
        Dim nextRID As Integer = GetNextRID(nextPOID)
        Dim dt As New DataTable
        dt = GetValueProductDetail()
        Dim conn As SqlConnection = DBConnection.connection
        conn.Open()
        Dim transaction As SqlTransaction = conn.BeginTransaction()
        Try
            ' Document Trace
            Dim BL As New DocumentTraceBL(conn)
            BL.Transaction = transaction
            Dim paymentBy As String = String.Empty

            If radCash.Checked Then paymentBy = "T/T" Else If radCredit.Checked Then paymentBy = "L/C" Else If radInstallment.Checked Then paymentBy = "INS"
            Dim pcgroub As Integer = 0
            Dim subpcgroup As Integer = 0
            Dim clsPurchaseLocal = New clsPurchaseLocal(conn, transaction)

            Dim Company As String = String.Empty

            If "PiM" <> DBConnection.companyCode Then
                Company = DBConnection.companyCode
            Else
                Company = ddCompany.SelectedValue
            End If
            Dim priceafterdiscount As Double = 0
            Dim discount As Double = 0.0
            If Not String.IsNullOrEmpty(txtDiscount.Text.Trim) Then discount = txtDiscount.Text

            priceafterdiscount = Utility.Divide(discount, Utility.ConvertNumberObject(txtTotal.Text))

            clsPurchaseLocal.InsertPurchaseOrder(nextPOID, nextRID, txtDateOrder.Text, hidSupplierID.Value.Trim, txtDateOfDelivery.Text.Trim, EstimateArr2.Text.Trim,
                                                 EstimateArr3.Text.Trim, EstimateArr4.Text.Trim, txtDateArrive.Text.Trim, Utility.LineFeed(txtNote).Trim, txtDateOfDelivery.Text.Trim,
                                                 txtEstimateDep2.Text.Trim, txtEstimateDep3.Text.Trim, txtEstimateDep4.Text.Trim, txtRequestBy.Text, txtContact.Text.Trim,
                                                 txtDateOfDelivery.Text.Trim, CheckBox1.Checked, CheckBox2.Checked, CheckBox3.Checked, CheckBox4.Checked, CheckBox5.Checked,
                                                 txtTotal.Text, txtVatRate.Text, txtVat.Text, txtGrandTotal.Text, ddlPurchaseOfficer.SelectedValue, checkNote.Checked, InfoDate1.Text.Trim,
                                                 InfoDate2.Text.Trim, InfoDate3.Text.Trim, InfoDate4.Text.Trim, Utility.LineFeed(txtNoteForShipment).Trim, String.Empty, txtInvoiceDate.Text.Trim,
                                                 txtTax.Text.Trim, txtTaxDate.Text.Trim, txtRepairNo.Text.Trim, txtInvoice.Text.Trim, paymentBy, txtCredit.Text, txtFor.Text.Trim,
                                                 txtReceiveBy.Text.Trim, txtPRNo.Text.Trim, txtPRDate.Text.Trim, ddlCompare.SelectedValue, pcgroub, subpcgroup, ddlDivisionRequest.SelectedValue,
                                                 ddlDivisionFor.SelectedValue, ddlLocation.SelectedValue, String.Empty, DateTime.Now.ToString("dd MMM yyyy"), Company, discount)
            For Each row As DataRow In dt.Rows
                clsPurchaseLocal.InsertPurchaseOrderDetailed(nextPOID, nextRID, row("No"), row("ProductID"), row("TotalQty"), row("Unit"),
                                                             row("UnitCost"), row("Amount"), String.Empty, row("SProductName"), row("PackID"),
                                                             row("PriceNote"), row("PCGroup"), row("PCSubGroup"), row("assetID"), row("Discount"),
                                                             row("Amount") * priceafterdiscount, If(row("PRNO") IsNot DBNull.Value, row("PRNo"), ""),
                                                             If(row("ItemNo") IsNot DBNull.Value, row("ItemNo"), 0), row("GShow"))
                If row("PRNO") IsNot DBNull.Value And Not String.IsNullOrEmpty(row("PRNO").ToString) Then
                    clsPurchaseLocal.UpdatePurchaseRequestDetail(nextPOID, row("NO"), row("PRNO"), row("ItemNo"))
                End If
            Next
            Dim NoteForShipmentReport As String = Utility.LineFeed(txtNoteForShipment).Trim
            If Not String.IsNullOrEmpty(NoteForShipmentReport) Then
                NoteForShipmentReport &= " <br/> Revise to " & DBConnection.poCompany & nextPOID & " R" & nextRID
            Else
                NoteForShipmentReport &= "Revise to " & DBConnection.poCompany & nextPOID & " R" & nextRID
            End If
            clsPurchaseLocal.UpdateCancel(hidPOID.Value, hidRID.Value, NoteForShipmentReport, String.Empty)
            '-- Cancel P/O
            BL.Insert(New DocumentTraceClass(0, "P/O", hidPOID.Value, Trim(hidPOID.Value) & "R" & Trim(hidRID.Value), Session("UserName"), Now, "C"))

            hidPOID.Value = nextPOID
            hidRID.Value = nextRID
            '-- Add New P/O Revise
            BL.Insert(New DocumentTraceClass(0, "P/O", hidPOID.Value, Trim(hidPOID.Value) & "R" & Trim(hidRID.Value), Session("UserName"), Now, "A"))

            transaction.Commit()
        Catch ex As Exception
            transaction.Rollback()
            Throw ex
        Finally
            transaction = Nothing
            conn.Close()
        End Try
    End Sub

    Public Sub SaveEditData()
        Dim dt As New DataTable
        dt = GetValueProductDetail()
        Dim conn As SqlConnection = DBConnection.connection
        conn.Open()
        Dim transaction As SqlTransaction = conn.BeginTransaction()
        Try
            Dim paymentBy As String = String.Empty

            If radCash.Checked Then paymentBy = "T/T" Else If radCredit.Checked Then paymentBy = "L/C" Else If radInstallment.Checked Then paymentBy = "INS"
            Dim pcgroub As Integer = 0
            Dim subpcgroup As Integer = 0
            Dim clsPurchaseLocal = New clsPurchaseLocal(conn, transaction)
            'Update Table Purchasing
            Dim Company As String = String.Empty

            If "PiM" <> DBConnection.companyCode Then
                Company = DBConnection.companyCode
            Else
                Company = ddCompany.SelectedValue
            End If
            Dim priceafterdiscount As Double = 0
            Dim discount As Double = 0.0
            If Not String.IsNullOrEmpty(txtDiscount.Text.Trim) Then discount = txtDiscount.Text

            priceafterdiscount = Utility.Divide(discount, Utility.ConvertNumberObject(txtTotal.Text))

            clsPurchaseLocal.UpdatePurchaseOrder(hidPOID.Value, hidRID.Value, txtDateOrder.Text, hidSupplierID.Value, txtDateOfDelivery.Text.Trim, EstimateArr2.Text.Trim, EstimateArr3.Text.Trim, _
                                                 EstimateArr4.Text.Trim, txtDateArrive.Text.Trim, Utility.LineFeed(txtNote), ChkCancelPO.Checked, txtDateOfDelivery.Text.Trim, _
                                                 txtEstimateDep2.Text.Trim, txtEstimateDep3.Text.Trim, txtEstimateDep4.Text.Trim, txtRequestBy.Text, txtTel.Text.Trim, _
                                                 txtContact.Text.Trim, txtDateOfDelivery.Text.Trim, CheckBox1.Checked, CheckBox2.Checked, CheckBox3.Checked, CheckBox4.Checked, CheckBox5.Checked, _
                                                 txtTotal.Text, txtVatRate.Text, txtVat.Text, txtGrandTotal.Text, ddlPurchaseOfficer.SelectedValue, checkNote.Checked, InfoDate1.Text.Trim, _
                                                 InfoDate2.Text.Trim, InfoDate3.Text.Trim, InfoDate4.Text.Trim, Utility.LineFeed(txtNoteForShipment), String.Empty, txtInvoiceDate.Text.Trim, _
                                                 txtTax.Text.Trim, txtTaxDate.Text.Trim, txtRepairNo.Text.Trim, txtInvoice.Text.Trim, paymentBy, txtCredit.Text.Trim, txtFor.Text.Trim, _
                                                 txtReceiveBy.Text.Trim, txtPRNo.Text.Trim, txtPRDate.Text.Trim, ddlCompare.SelectedValue, pcgroub, subpcgroup, ddlDivisionRequest.SelectedValue, _
                                                 ddlDivisionFor.SelectedValue, ddlLocation.SelectedValue, String.Empty, Company, discount)
            'Delete Table Detailed Purchasing
            clsPurchaseLocal.DeleteDetailedPurchasing(hidPOID.Value, hidRID.Value)
            'clear Purchase Request
            clsPurchaseLocal.ClearPR(hidPOID.Value)
            'Insert Table Detailed Purchasing
            For Each row As DataRow In dt.Rows
                clsPurchaseLocal.InsertPurchaseOrderDetailed(hidPOID.Value, hidRID.Value, row("No"), row("ProductID"), row("TotalQty"), row("Unit"),
                                                             row("UnitCost"), row("Amount"), String.Empty, row("SProductName"), row("PackID"),
                                                             row("PriceNote"), row("PCGroup"), row("PCSubGroup"), row("assetID"), row("Discount"),
                                                             row("Amount") * priceafterdiscount, If(row("PRNO") IsNot DBNull.Value, row("PRNo"), ""),
                                                             If(row("ItemNo") IsNot DBNull.Value, row("ItemNo"), 0), row("GShow"))
                If row("PRNO") IsNot DBNull.Value And Not String.IsNullOrEmpty(row("PRNO").ToString) Then
                    clsPurchaseLocal.UpdatePurchaseRequestDetail(hidPOID.Value, row("NO"), row("PRNO"), row("ItemNo"))
                End If
            Next

            ' Document Trace
            Dim BL As New DocumentTraceBL(conn)
            BL.Transaction = transaction
            BL.Insert(New DocumentTraceClass(0, "P/O", hidPOID.Value, Trim(hidPOID.Value) & "R" & Trim(hidRID.Value), Session("UserName"), Now, "E"))
            transaction.Commit()
        Catch ex As Exception
            transaction.Rollback()
            Throw ex
        Finally
            transaction = Nothing
            conn.Close()
        End Try
    End Sub

#End Region

#Region "Web Control"

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not IsPostBack Then
                GetParameter()
                IntialControl()
                AssginJavaScriptControl()
            End If
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Protected Sub repeaterProduct_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.RepeaterItemEventArgs) Handles repeaterProduct.ItemDataBound
        Try
            Dim clsPCGroup As New clsPCGroup(DBConnection.connection)
            Dim hidAsset As New HiddenField
            Dim ddlAsset As New DropDownList
            Dim hidProductId As New HiddenField
            Dim txtProduct As New TextBox
            Dim txtSProductName As New TextBox
            'Dim txtPUnit As New TextBox
            Dim txtTotalQty As New TextBox
            Dim txtPUnitCost As New TextBox
            Dim txtDiscountItem As New TextBox
            Dim txtAmount As New TextBox
            Dim hidAmount As New HiddenField
            Dim Image As New Image
            Dim lblError As New Label
            Dim cboUnit As New DropDownList
            Dim cboPack As New DropDownList
            Dim hidPackID As New HiddenField
            'Dim chkPrint As New CheckBox
            If e.Item.ItemType = ListItemType.Item Or e.Item.ItemType = ListItemType.AlternatingItem Then
                ddlAsset = CType(e.Item.FindControl("ddlAsset"), DropDownList)
                hidAsset = CType(e.Item.FindControl("hidAsset"), HiddenField)
                Image = CType(e.Item.FindControl("imgProductSearch"), Image)
                hidProductId = CType(e.Item.FindControl("hidProductId"), HiddenField)
                txtProduct = CType(e.Item.FindControl("txtProduct"), TextBox)
                txtSProductName = CType(e.Item.FindControl("txtSProductName"), TextBox)
                'txtPUnit = CType(e.Item.FindControl("txtPUnit"), TextBox)
                cboUnit = CType(e.Item.FindControl("cboUnit"), DropDownList)
                cboPack = CType(e.Item.FindControl("cboPack"), DropDownList)
                hidPackID = CType(e.Item.FindControl("hidPackID"), HiddenField)
                txtTotalQty = CType(e.Item.FindControl("txtTotalQty"), TextBox)
                txtPUnitCost = CType(e.Item.FindControl("txtPUnitCost"), TextBox)
                txtAmount = CType(e.Item.FindControl("txtAmount"), TextBox)
                hidAmount = CType(e.Item.FindControl("hidAmount"), HiddenField)
                txtDiscountItem = CType(e.Item.FindControl("txtDiscount"), TextBox)
                'chkPrint = CType(e.Item.FindControl("chkPrint"), CheckBox)
                lblError = CType(e.Item.FindControl("lblError"), Label)

                If String.IsNullOrEmpty(txtDiscountItem.Text.Trim) Then txtDiscountItem.Text = 0

                If txtSProductName.Text.Trim.Length > 100 Then
                    lblError.Text = "The supplier product exceeds 100 characters"
                End If

                ListManagement.FormatCboUnit(cboUnit, Application, True)
                cboUnit.SelectedValue = NullToString(DataBinder.Eval(e.Item.DataItem, "Unit"))
                ListManagement.FormatCboPacking(cboPack, Application, True)
                cboPack.SelectedValue = StringToInt(hidPackID.Value)
                'chkPrint.Checked = NullToBoolean(DataBinder.Eval(e.Item.DataItem, "GShow"))

                Dim dt As New DataTable
                Dim clsPurchaseLocal As New clsPurchaseLocal(DBConnection.connection)
                dt = clsPurchaseLocal.GetListCategory
                With ddlAsset
                    .DataSource = dt
                    .DataTextField = "Class"
                    .DataValueField = "Code"
                    .DataBind()
                End With

                ddlAsset.SelectedValue = hidAsset.Value

                'Assing Javascript function open popup product
                Dim eventHandler As String = String.Format("popup_product('{0}','{1}','{2}','{3}')", hidProductId.ClientID, txtProduct.ClientID,
                                                          txtSProductName.ClientID, cboUnit.ClientID)
                Image.Attributes.Add("onclick", eventHandler)
                eventHandler = String.Format("calulateAmount('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}')", txtTotalQty.ClientID, txtPUnitCost.ClientID, txtAmount.ClientID, _Count, _
                                             txtTotal.ClientID, txtVat.ClientID, txtVatRate.ClientID, txtGrandTotal.ClientID, hidAmount.ClientID, txtDiscountItem.ClientID, txtDiscount.ClientID)
                txtTotalQty.Attributes.Add("onblur", eventHandler)
                txtPUnitCost.Attributes.Add("onblur", eventHandler)
                txtDiscountItem.Attributes.Add("onblur", eventHandler)
            End If
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Protected Sub btCancel_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btCancel.Click
        Try
            If hidMode.Value = "Edit" Then Response.Redirect("PurchasingView.aspx?btMode=View&cFind=" & hidPOID.Value & "&RID=" & hidRID.Value) _
            Else Response.Redirect("PurchasingList.aspx")
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Protected Sub btAcion_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btAcion.Click
        Try
            lblErrorSupplier.Visible = False
            If _Validation Then
                If hidSupplierID.Value <> "" Then
                    TransactionSave(btAcion.Text)
                    Dim url As String = "PurchasingView.aspx?btMode=Find&cFind=" & hidPOID.Value & "&RID=" & hidRID.Value
                    Response.Redirect(url)
                Else
                    lblErrorSupplier.Visible = True
                End If
            End If
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

#End Region

    Protected Sub CustomValidatorFor_ServerValidate(ByVal source As Object, ByVal args As System.Web.UI.WebControls.ServerValidateEventArgs) Handles CustomValidatorFor.ServerValidate
        If args.Value.Trim.Length <= 50 Then
            args.IsValid = True
            _Validation = True
        Else
            args.IsValid = False
            _Validation = False
        End If
    End Sub

End Class