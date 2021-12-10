Imports System.Data
Imports AcessData
Imports PurchaseLocalData
Imports PurchaseLocalStock
Imports System.Data.SqlClient
Imports PINE.Common.DocumentTrace.Data
Imports PINE.Common.DocumentTrace.BL
Imports PINE.Utility.DataConvertion

Partial Public Class PurchasingView
    Inherits System.Web.UI.Page

    Protected Friend TablePurchasingDueDate As New DataTable
    Protected Friend TablePurchasingJournal As New DataTable
    Protected Friend _TableCompare As New DataTable
    Protected Friend _TableRequest As New DataTable
    Protected Friend _TableEvaluation As New DataTable

    Protected Friend _isQuotation As Boolean
    Protected Friend _isInvoice As Boolean
    Protected Friend _isTaxInvoice As Boolean
    Protected Friend _isBilling As Boolean
    Protected Friend _isReceipt As Boolean

    Protected Friend _HistoryPO As New DataTable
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
            If Request("btMode") IsNot Nothing Then hidMode.Value = Request("btMode") Else hidMode.Value = String.Empty
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Private Sub IntialControl(ByVal dt As DataTable)
        Try
            'BindingDefaultControl()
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
                lblInvoice.Text = row("INVNO").ToString
                lblInvoiceDate.Text = Utility.FDate(row("INVDate").ToString)
                lblTax.Text = row("BLNO").ToString
                lblTaxDate.Text = Utility.FDate(row("BLDate").ToString)
                lblEstimateDep1.Text = Utility.FDate(row("EstimateDep1").ToString)
                lblEstimateDep2.Text = Utility.FDate(row("EstimateDep2").ToString)
                lblEstimateDep3.Text = Utility.FDate(row("EstimateDep3").ToString)
                lblEstimateDep4.Text = Utility.FDate(row("EstimateDep4").ToString)
                lblDateArrive.Text = Utility.FDate(row("DateArrive").ToString)
                lblEstimateArr1.Text = Utility.FDate(row("EstimateArr1").ToString)
                lblEstimateArr2.Text = Utility.FDate(row("EstimateArr2").ToString)
                lblEstimateArr3.Text = Utility.FDate(row("EstimateArr3").ToString)
                lblEstimateArr4.Text = Utility.FDate(row("EstimateArr4").ToString)
                lblReceiveBy.Text = row("InsuranceNo").ToString
                lblInfoDate1.Text = Utility.FDate(row("InfoDate1").ToString)
                lblInfoDate2.Text = Utility.FDate(row("InfoDate2").ToString)
                lblInfoDate3.Text = Utility.FDate(row("InfoDate3").ToString)
                lblInfoDate4.Text = Utility.FDate(row("InfoDate4").ToString)
                lblLocation.Text = row("ReceiveLocation").ToString
                lblDivisionRequest.Text = row("PRDivision").ToString
                lblDivisionRequest.ForeColor = Drawing.Color.Blue
                lblRequestBy.Text = row("ShippingAgent").ToString
                lblTotal.Text = FormatNumber(row("TotalPrice"), 2)
                lblDivisionFor.Text = row("ForDivision").ToString
                lblDivisionFor.ForeColor = Drawing.Color.Blue
                lblFor.Text = row("InsuranceCompany").ToString
                lblPRNo.Text = row("PRNO").ToString
                lblPRDate.Text = Utility.FDate(row("PRDate").ToString)
                lblRepairNo.Text = "<a href='/maintenance_mc/Pine/IMByID.aspx?repairid=" & row("TRNO").ToString & "&mode=view'>" & row("TRNO").ToString & "</a>"
                lblVatRate.Text = row("VatRate").ToString
                lblVat.Text = FormatNumber(row("Vat"), 2)
                lblGrandTotal.Text = FormatNumber(row("GrandTotal"), 2)
                lblCompare.Text = row("CP").ToString
                hidCompare.Value = row("CP").ToString
                hidPaymentBy.Value = row("PaymentBy").ToString
                lblPurchaseOfficer.Text = row("PurchaseOfficer").ToString
                'lblUpload.Text = row("UploadCompare").ToString
                hidCancelPO.Value = row("CancelPO")
                hidPrintNote.Value = row("PrintNote")
                lblNote.Text = row("Note").ToString
                lblNoteForShipment.Text = row("NoteForShipmentReport").ToString
                hidSendDocDate.Value = row("SendDocDate").ToString
                hidDocComplete.Value = row("DocComplete").ToString
                hidReceiveDocDate.Value = row("ReceiveDocDate").ToString
                hidIncompleteNote.Value = row("InCompleteNote").ToString
                lblNoteForApprove.Text = row("NoteForApprove").ToString
                txtNoteForApprove.Text = Utility.DeFeed(row("NoteForApprove").ToString)
                lblApproveBy.Text = row("ApprovedBy").ToString
                lblApproveDate.Text = Utility.FDate(row("ApprovedDate").ToString)
                lLotShipment.Text = row("LotShipment").ToString

                If DBConnection.poCompany = "PS" Then
                    'lLotShipment.Text = row("LotShipment").ToString
                    LotShipment.Text = row("LotShipment").ToString
                End If

                lblDiscount.Text = FormatNumber(IIf(String.IsNullOrEmpty(row("TotalDiscount").ToString), 0.0, row("TotalDiscount").ToString), 2)
                If row("Condition1") IsNot DBNull.Value Then hidTermCondition1.Value = row("Condition1") Else hidTermCondition1.Value = False
                If row("Condition2") IsNot DBNull.Value Then hidTermCondition2.Value = row("Condition2") Else hidTermCondition2.Value = False
                If row("Condition3") IsNot DBNull.Value Then hidTermCondition3.Value = row("Condition3") Else hidTermCondition3.Value = False
                If row("Condition4") IsNot DBNull.Value Then hidTermCondition4.Value = row("Condition4") Else hidTermCondition4.Value = False
                If row("Condition5") IsNot DBNull.Value Then hidTermCondition5.Value = row("Condition5") Else hidTermCondition5.Value = False
                lblCompare.Text = row("CP").ToString & " " & row("Compare").ToString
                txtPurchse.Text = row("PurchaseID").ToString '& "-R" & row("RevisionId").ToString
                hidPOID.Value = row("PurchaseID").ToString
                hidRID.Value = row("RevisionId").ToString
                hidJRID.Value = row("JRID").ToString
                hidAccount.Value = row("Account").ToString
                hidPCGroup.Value = row("PCGroup").ToString
                hidPCSubGroup.Value = row("PCSubGroup").ToString
                hidUpdate.Value = row("UpdateStock").ToString
                hidApprovedStatus.Value = row("ApprovedStaus").ToString
                If DBConnection.companyCode = "PiM" Then lblCompany.Text = row("Company").ToString
                HideControl(CBool(row("CancelPO")), Utility.ConvertNumberObject(row("ApprovedStaus")), CBool(row("UpdateStock")))

                If row("isQuotation") IsNot DBNull.Value Then _isQuotation = row("isQuotation") Else _isQuotation = False
                If row("isInvoice") IsNot DBNull.Value Then _isInvoice = row("isInvoice") Else _isInvoice = False
                If row("isTaxInvoice") IsNot DBNull.Value Then _isTaxInvoice = row("isTaxInvoice") Else _isTaxInvoice = False
                If row("isBilling") IsNot DBNull.Value Then _isBilling = row("isBilling") Else _isBilling = False
                If row("isReceipt") IsNot DBNull.Value Then _isReceipt = row("isReceipt") Else _isReceipt = False

                If NullToBoolean(row("UpdateCosting")) = True Then
                    btEdit.Visible = False
                Else
                    btEdit.Visible = True
                End If

            Next
            'litBtPostTransfer.Text = "<input type='button' value='Post Transfer' style='font-family: Tahoma; font-size: 9pt; cursor: hand;' " &
            '                         " onclick=" & Chr(34) & "window.open('http://" & clsWebUtility.getRootURL & "/index.asp?main=aspnet/Schedule/Request/DeliveryJobDestination.aspx?JobType=15&DestinationType=5&DocID=" & hidPOID.Value & "' " &
            '                         " ,'', 'menubar=yes, scrollbars=yes, top=0, left=0, height=728, width=1024' )" & Chr(34) & " />"
            LoadDefualtGrid()
            BindingTablePurchasingDueDate()
            BindingTableJournal()
            BindingTableComparePrice()
            LoadRequestDetail()
            Evaluation()

            BindingDocumentTrace(hidPOID.Value, hidRID.Value)

            If InStr(Session("Division"), "IT") > 0 _
            Or Session("UserName") = "Shananshida Samyo" _
            Or Session("UserName") = "Suparat Sanghekul" Then
                btRollback.Visible = True
            End If
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Private Sub BindingTablePurchasingDueDate()
        Try
            Dim clsPurchaseLocal As New clsPurchaseLocal(DBConnection.connection)
            TablePurchasingDueDate = clsPurchaseLocal.GetPurchasingDueDate(hidPOID.Value, hidRID.Value)
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Private Sub Evaluation()
        Try
            Dim clsPurchaseLocal As New clsPurchaseLocal(DBConnection.connection)
            _TableEvaluation = clsPurchaseLocal.GetCauseEvaluation(hidPOID.Value)
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Private Sub BindingTableJournal()
        Try
            Dim clsPurchaseLocal As New clsPurchaseLocal(DBConnection.connectionAccount)
            If Not String.IsNullOrEmpty(hidJRID.Value) Then TablePurchasingJournal = clsPurchaseLocal.GetJournal(hidJRID.Value)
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

    Private Sub LoadDefualtGrid()
        Try
            Dim dt As New DataTable
            dt = LoadDetailPurchasing()
            Dim count As Integer = dt.Rows.Count
            With repeaterProduct
                .DataSource = dt
                .DataBind()
            End With

            Dim Total As Double = Utility.ConvertNumberObject(lblTotal.Text)
            Dim disCount As Double = Utility.ConvertNumberObject(lblDiscount.Text)
            Dim AverageDiscount As Double = Utility.Divide(disCount, Total)
            Dim PriceDiscount As Double = 0
            For Each row As DataRow In dt.Rows
                PriceDiscount += Utility.ConvertNumberObject(row("Amount")) - (Utility.ConvertNumberObject(row("Amount")) * AverageDiscount)
            Next
            PriceAterDiscount.Text = Utility.CFormatNumber(PriceDiscount)
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Private Function TablePurchaseOrder() As DataTable
        Try
            Dim clsPurchaseLocal As New clsPurchaseLocal(DBConnection.connection)
            Dim dt As New DataTable
            dt = clsPurchaseLocal.GetPurchaseOrderByID(hidPOID.Value, hidRID.Value)
            _HistoryPO = clsPurchaseLocal.GetAllPORevised(hidPOID.Value)
            Return dt
        Catch ex As Exception
            Throw ex
        End Try
    End Function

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

    Private Function ActionText(action As String) As String
        Select Case action
            Case "A"
                Return "Create by"
            Case "C"
                Return "Cancel by"
            Case "D"
                Return "Delete by"
            Case "E"
                Return "Edit by"
            Case "I"
                Return "Receive by"
            Case "P"
                Return "Print by"
            Case "R"
                Return "Rollback by"
            Case "U"
                Return "Update by"
            Case Else
                Return ""
        End Select
    End Function

#End Region

#Region "Javascript"

    Private Sub AssginJavaScriptControl()
        Try
            Dim eventControl As String = String.Format("return chkdel('{0}')", "Do you want Delete POID : " & hidPOID.Value &
                                                       " R" & hidRID.Value & " ?")
            btDel.Attributes.Add("onclick", eventControl)
            'eventControl = String.Format("return ValidationUpdateStock('{0}','{1}')", lblDateArrive.ClientID, "Do you want to update stock?")
            'btDocComplete.Attributes.Add("onclick", eventControl)
            'eventControl = String.Format("return chkdel('{0}')", "Do you want RollBack POID : " & hidPOID.Value & _
            '                                           " R" & hidRID.Value & " ?")
            'btRollback.Attributes.Add("onclick", eventControl)
            eventControl = String.Format("return chkdel('{0}')", "Do you want Move POID : " & hidPOID.Value &
                                                       " R" & hidRID.Value & " ?")
            'btMove.Attributes.Add("onclick", eventControl)
            eventControl = String.Format("return chkdel('{0}')", "Are you sure you want to Send Document of this purchase order?")
            btAction.Attributes.Add("onclick", eventControl)
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

#End Region

#Region "UpdateStock"

    Private Function GetMaxLotID() As Integer
        Try
            Dim clsPurchaseLocal = New clsPurchaseLocal(DBConnection.connection)
            Dim LotID As Integer = clsPurchaseLocal.FindLotID
            Return LotID
        Catch ex As Exception
            Throw ex
        End Try
    End Function

    'Private Sub UpdateStock()
    '    Dim LotID As Integer = GetMaxLotID()
    '    Dim dt As New DataTable
    '    dt = LoadDetailPurchasing()
    '    Dim conn As SqlConnection = DBConnection.connection
    '    conn.Open()
    '    Dim transaction As SqlTransaction = conn.BeginTransaction()
    '    Try
    '        Dim clsPurchaseLocal = New clsPurchaseLocal(conn, transaction)
    '        Dim _LotShipment As String = hidPOID.Value

    '        Dim SupplierCertificate As String = String.Empty
    '        If DBConnection.poCompany = "PP" Then
    '            SupplierCertificate = "http://pinepacific/Product/"
    '        ElseIf DBConnection.poCompany = "PIM" Then
    '            SupplierCertificate = "http://pim/Product/"
    '        ElseIf DBConnection.poCompany = "PM" Then
    '            SupplierCertificate = "http://pinepacific/MProduct/"
    '        ElseIf DBConnection.poCompany = "PS" Then
    '            SupplierCertificate = "http://pinepacific/Product/"
    '            _LotShipment = LotShipment.Text
    '        End If

    '        For Each row As DataRow In dt.Rows
    '            For i As Integer = 1 To 5
    '                LotID += 1
    '                If row("Quantity" & i) > 0 Then
    '                    'clsPurchaseLocal.InsertLot(LotID, row("ProductID"), SupplierCertificate & row("ProductID") & "/Lot/" & LotID & ".pdf", _
    '                    '                           row("PurchaseID"), lblDateOrder.Text, row("Quantity" & i), row("Unit"), String.Empty, _
    '                    '                           lblDateArrive.Text, row("UnitCost"), row("Quantity" & i), hidSupplierID.Value, String.Empty, _
    '                    '                           _LotShipment, row("Currency"), row("Per"), row("AmtQty"), hidAccount.Value, _
    '                    '                           IIf(row("Currency") = "฿", row("AmtQty"), 0), row("H_Quality1").ToString, row("H_Quality2").ToString, row("H_Quality3").ToString, _
    '                    '                           row("H_Quality4").ToString, row("H_Quality5").ToString, row("H_Quality6").ToString, row("H_Quality7").ToString, _
    '                    '                           row("H_Quality8").ToString, row("H_Quality9").ToString, row("H_QualityA").ToString)
    '                    'clsPurchaseLocal.UpdatePurchaseOrderDetail("LotID" & i, LotID, hidPOID.Value, hidRID.Value, row("NO"))
    '                    'clsPurchaseLocal.InsertStockCard(row("ProductID"), row("ProductName"), lblDateArrive.Text, "2P", hidPOID.Value, hidPOID.Value, _
    '                    '                                 hidSupplierID.Value, lblSupplier.Text, _LotShipment, LotID, row("Quantity" & i), _
    '                    '                                row("Unit"), row("AmtQty"), row("Currency"), IIf(row("Currency") = "฿", row("AmtQty"), 0), _
    '                    '                                hidSupplierID.Value, lblSupplier.Text, 0, hidAccount.Value)
    '                    Dim UnitCost As Double = Utility.Divide(row("Amount") - row("SharingDisCount"), Utility.ConvertNumberObject(row("Quantity" & i)))
    '                    Dim AmtQty As Double = Utility.Divide(row("Amount") - row("SharingDisCount"), Utility.ConvertNumberObject(row("Quantity" & i)))
    '                    clsPurchaseLocal.InsertLot(LotID, row("ProductID"), SupplierCertificate & row("ProductID") & "/Lot/" & LotID & ".pdf", _
    '                                               row("PurchaseID"), lblDateOrder.Text, row("Quantity" & i), row("Unit"), String.Empty, _
    '                                               lblDateArrive.Text, UnitCost, row("Quantity" & i), hidSupplierID.Value, String.Empty, _
    '                                               _LotShipment, row("Currency"), row("Per"), AmtQty, hidAccount.Value, _
    '                                               IIf(row("Currency") = "Baht", AmtQty, 0), row("H_Quality1").ToString, row("H_Quality2").ToString, row("H_Quality3").ToString, _
    '                                               row("H_Quality4").ToString, row("H_Quality5").ToString, row("H_Quality6").ToString, row("H_Quality7").ToString, _
    '                                               row("H_Quality8").ToString, row("H_Quality9").ToString, row("H_QualityA").ToString)
    '                    clsPurchaseLocal.UpdatePurchaseOrderDetail("LotID" & i, LotID, hidPOID.Value, hidRID.Value, row("NO"))
    '                    clsPurchaseLocal.InsertStockCard(row("ProductID"), row("ProductName"), lblDateArrive.Text, "2P", hidPOID.Value, hidPOID.Value, _
    '                                                     hidSupplierID.Value, lblSupplier.Text, _LotShipment, LotID, row("Quantity" & i), _
    '                                                    row("Unit"), AmtQty, row("Currency"), IIf(row("Currency") = "Baht", AmtQty, 0), _
    '                                                    hidSupplierID.Value, lblSupplier.Text, 0, hidAccount.Value)

    '                    If DBConnection.poCompany = "PS" Then
    '                        clsPurchaseLocal.InsertLotWareHouse(LotID, "P/P", row("Quantity" & i))
    '                    End If
    '                End If
    '            Next
    '        Next
    '        If DBConnection.poCompany = "PS" Then
    '            clsPurchaseLocal.UpdatePurchasing(hidPOID.Value, hidRID.Value, _LotShipment)
    '        Else
    '            clsPurchaseLocal.UpdateStatus(hidPOID.Value, hidRID.Value)
    '        End If

    '        transaction.Commit()
    '    Catch ex As Exception
    '        transaction.Rollback()
    '        Throw ex
    '    Finally
    '        transaction = Nothing
    '        conn.Close()
    '    End Try
    'End Sub

    Private Sub RollBack()
        Dim conn As SqlConnection = DBConnection.connection
        conn.Open()
        Dim transaction As SqlTransaction = conn.BeginTransaction()
        Try
            Dim clsPurchaseLocal = New clsPurchaseLocal(conn, transaction)
            If clsPurchaseLocal.ValidationRollback(hidPOID.Value) = 0 Then
                clsPurchaseLocal.DeleteLot(hidPOID.Value)
                clsPurchaseLocal.DeleteStockCard(hidPOID.Value)
                clsPurchaseLocal.UpdateRollBackPurchaseOrderDetail(hidPOID.Value, hidRID.Value)
                ' clsPurchaseLocal.UpdateRollBackPurchaseOrder(hidPOID.Value, hidRID.Value)

                If DBConnection.poCompany = "PS" Then
                    clsPurchaseLocal.DeleteLotWareHouse(hidPOID.Value)
                    clsPurchaseLocal.UpdateRollBackPurchaseOrder(hidPOID.Value, hidRID.Value, "")
                Else
                    clsPurchaseLocal.UpdateRollBackPurchaseOrder(hidPOID.Value, hidRID.Value)
                End If

                transaction.Commit()
            Else
                Page.ClientScript.RegisterClientScriptBlock(GetType(String), "Validation", "alert('Cannot rollback data because product is used');", True)
            End If
        Catch ex As Exception
            transaction.Rollback()
            Throw ex
        Finally
            transaction = Nothing
            conn.Close()
        End Try
    End Sub

    Private Function ValidationRollback() As Boolean
        Try
            Dim clsPurchaseLocal = New clsPurchaseLocal(DBConnection.connection)
            Dim useCount As Integer = clsPurchaseLocal.CheckRollback(hidPOID.Value)
            If useCount > 0 Then
                Return False
            Else
                Return True
            End If
        Catch ex As Exception
            Throw ex
        End Try
    End Function

    Private Function ActionPR(ByVal POID As Integer, ByVal PRNO As String) As Boolean
        Try
            Dim clsPurchaseLocal = New clsPurchaseLocal(DBConnection.connection)
            Return clsPurchaseLocal.PRCancelOrDelete(hidPOID.Value, PRNO)
        Catch ex As Exception
            Throw ex
        End Try
    End Function

    Private Function GetNextPOID(ByVal dateOrder As String, ByVal conection As SqlConnection) As Integer
        Try
            Dim clsPurchaseLocal = New clsPurchaseLocal(conection)
            Dim nextPOID As Integer = clsPurchaseLocal.GetMaxPurchaseID(Utility.FDate(dateOrder))
            Return nextPOID
        Catch ex As Exception
            Throw ex
        End Try
    End Function

    Private Function GetNextRID(ByVal PurchaseID As Integer, ByVal conection As SqlConnection) As Integer
        Try
            Dim clsPurchaseLocal = New clsPurchaseLocal(conection)
            Dim RID As Integer = clsPurchaseLocal.GetMaxRevisionID(PurchaseID)
            Return RID
        Catch ex As Exception
            Throw ex
        End Try
    End Function

    Private Function GetNextPRID(ByVal RequestDate As String, ByVal connection As SqlConnection, ByVal transaction As SqlTransaction) As String
        Try
            Dim clsPurchaseLocal = New clsPurchaseLocal(connection, transaction)
            Dim dbName As String = String.Empty
            Dim company As String = String.Empty

            Dim PRNO As String = clsPurchaseLocal.GetMaxPRNO(RequestDate, dbName, company)
            Return PRNO
        Catch ex As Exception
            Throw ex
        End Try
    End Function

    Private Function GetPurchaseRequest(ByVal PRNO As String) As DataTable
        Try
            Dim dt As New DataTable
            Dim clsPurchaseLocal As New clsPurchaseLocal(DBConnection.connection)
            dt = clsPurchaseLocal.GetPurchaseRequest(PRNO)
            Return dt
        Catch ex As Exception
            Throw ex
        End Try
    End Function

    Private Function GetPurchaseRequestNote(ByVal PRNO As String) As DataTable
        Try
            Dim dt As New DataTable
            Dim clsPurchaseLocal As New clsPurchaseLocal(DBConnection.connection)
            dt = clsPurchaseLocal.GetPurchaseRequestNote(PRNO)
            Return dt
        Catch ex As Exception
            Throw ex
        End Try
    End Function

    Private Function GetNextPRNote(ByVal PRNO As String) As Integer
        Try
            Dim clsPurchaseLocal = New clsPurchaseLocal(DBConnection.connection)
            Dim itemNo As Integer = clsPurchaseLocal.GetMaxItemNote(PRNO)
            Return itemNo
        Catch ex As Exception
            Throw ex
        End Try
    End Function

#End Region

#Region "Web Control"

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            _HistoryPO = New DataTable
            If Not IsPostBack Then
                GetParameter()
                IntialControl(TablePurchaseOrder)
                AssginJavaScriptControl()
            End If
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Protected Sub btnAdd_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnAdd.Click
        Try
            Response.Redirect("PurchasingEntry.aspx?btMode=Add&POId=0&RID=0")
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Protected Sub btnFind_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnFind.Click
        Try
            hidPOID.Value = txtPurchse.Text
            hidRID.Value = -1
            IntialControl(TablePurchaseOrder)
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Protected Sub btnFirstPrev_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnFirstPrev.Click
        Try
            Dim clsPurchaseLocal As New clsPurchaseLocal(DBConnection.connection)
            Dim dt As New DataTable
            dt = clsPurchaseLocal.StepFindPurchaseOrder("FirstPrev", hidPOID.Value, hidRID.Value)
            If dt.Rows.Count > 0 Then _HistoryPO = clsPurchaseLocal.GetAllPORevised(dt.Rows(0)("PurchaseID"))
            IntialControl(dt)
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Protected Sub Prev_Click(ByVal sender As Object, ByVal e As EventArgs) Handles Prev.Click
        Try
            Dim clsPurchaseLocal As New clsPurchaseLocal(DBConnection.connection)
            Dim dt As New DataTable
            dt = clsPurchaseLocal.StepFindPurchaseOrder("Prev", hidPOID.Value, hidRID.Value)
            If dt.Rows.Count > 0 Then _HistoryPO = clsPurchaseLocal.GetAllPORevised(dt.Rows(0)("PurchaseID"))
            IntialControl(dt)
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Protected Sub btnNext_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnNext.Click
        Try
            Dim clsPurchaseLocal As New clsPurchaseLocal(DBConnection.connection)
            Dim dt As New DataTable
            dt = clsPurchaseLocal.StepFindPurchaseOrder("Next", hidPOID.Value, hidRID.Value)
            If dt.Rows.Count > 0 Then _HistoryPO = clsPurchaseLocal.GetAllPORevised(dt.Rows(0)("PurchaseID"))
            IntialControl(dt)
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Protected Sub btnEndNext_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnEndNext.Click
        Try
            Dim clsPurchaseLocal As New clsPurchaseLocal(DBConnection.connection)
            Dim dt As New DataTable
            dt = clsPurchaseLocal.StepFindPurchaseOrder("EndNext", hidPOID.Value, hidRID.Value)
            If dt.Rows.Count > 0 Then _HistoryPO = clsPurchaseLocal.GetAllPORevised(dt.Rows(0)("PurchaseID"))
            IntialControl(dt)
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Protected Sub btEdit_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btEdit.Click
        Try
            If lblStatus.Text = "Approve" Or lblStatus.Text = "Updated" Then
                Response.Redirect("PurchasingEntries.aspx?btMode=Edit&POID=" & hidPOID.Value & "&RID=" & hidRID.Value)
            Else
                Response.Redirect("PurchasingEntry.aspx?btMode=Edit&POID=" & hidPOID.Value & "&RID=" & hidRID.Value)
            End If
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Protected Sub btDel_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btDel.Click
        Dim conn As SqlConnection = DBConnection.connection
        conn.Open()
        Dim transaction As SqlTransaction = conn.BeginTransaction()
        Try
            Dim clsPurchaseLocal = New clsPurchaseLocal(conn, transaction)
            clsPurchaseLocal.DeletePurchasing(hidPOID.Value)
            clsPurchaseLocal.DeleteDetailedPurchasing(hidPOID.Value)
            'Clear PR
            clsPurchaseLocal.ClearPR(hidPOID.Value)

            ' Document Trace
            Dim BL As New DocumentTraceBL(conn)
            BL.Transaction = transaction
            BL.Insert(New DocumentTraceClass(0, "P/O", hidPOID.Value, Trim(hidPOID.Value) & "R" & Trim(hidRID.Value), Session("UserName"), Now, "D"))
            transaction.Commit()
        Catch ex As Exception
            transaction.Rollback()
            Throw ex
        Finally
            conn.Close()
            Dim url As String = "PurchasingList.aspx"
            Response.Redirect(url)
        End Try
    End Sub

    Protected Sub btReviece_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btReviece.Click
        Try
            Response.Redirect("PurchasingEntry.aspx?btMode=Revise&POId=" & hidPOID.Value & "&RID=" & hidRID.Value)
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Protected Sub btReceive_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btReceive.Click
        Try
            Dim url As String = "PurchasingReceiveView.aspx?cFind=" & hidPOID.Value & "&RID=" & hidRID.Value
            ' ดูว่า เคยมีการรับเข้าหรือยัง ถ้ายัง ให้ไปหน้า Add เลย
            Dim oReceive As New clsPurchaseReceive(DBConnection.connection)
            Dim Exist As Boolean = oReceive.GetReceiveExist2(hidPOID.Value, hidRID.Value) 'oReceive.GetReceiveByPO(hidPOID.Value, hidRID.Value)
            If Exist = False And lblStatus.Text = "Updated" Then
                ' ถ้ายังไม่เคย Receive แต่ มีstutus updated แล้ว  
                ' ให้จบการทำงาน  แล้วแจ้ง Admin เพื่อให้ Rollback เอาการรับเข้าแบบเก่าออกก่อน
                Page.ClientScript.RegisterClientScriptBlock(GetType(String), "Alert", "alert('Please Contact Your Administrator')", True)
                Exit Sub
            End If
            If Exist = False Then ' ถ้ายัง ให้ไปหน้า Add เลย
                url = "PurchasingReceiveEntry.aspx?cFind=" & hidPOID.Value.Trim & "&RID=" & hidRID.Value.Trim & "&ReceiveID=0&btMode=add"
            End If
            Response.Redirect(url)
        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    Protected Sub btRollback_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btRollback.Click
        '-------- ปุ่มนี้ เป็น ปุ่ม Rollback แบบเก่า ทำมาเพื่อ ให้Rollback แบบเก่า แลัวให้ users ไป Recive แบบใหม่ ---------------------
        Dim oReceive As New clsPurchaseReceive(DBConnection.connection)
        Dim Exist As Boolean = oReceive.GetReceiveExist2(hidPOID.Value, hidRID.Value)
        If Exist = False Then ' ถ้ายังไม่ Receive จึง Rollback ได้
            Try
                If ValidationRollback() Then
                    RollBack()
                    Dim url As String = "PurchasingView.aspx?btMode=Find&cFind=" & hidPOID.Value & "&RID=" & hidRID.Value
                    Response.Redirect(url)
                Else
                    Page.ClientScript.RegisterClientScriptBlock(GetType(String), "Alert", "alert('Cannot rollback this P/O. Some product have been used as follow.')", True)
                End If
            Catch ex As Exception
                Throw ex
            End Try
        End If
    End Sub

    Protected Sub btAction_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btAction.Click
        Response.Redirect("../Entry/PurchasingSendDocumentAction.asp?btAction=Send Document&PurchaseID=" & hidPOID.Value & "&RID=" & hidRID.Value)
    End Sub

    'Protected Sub repeaterProduct_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.RepeaterItemEventArgs) Handles repeaterProduct.ItemDataBound
    '    Dim lblSharingDiscount As New Label
    '    Dim lblAmount As New Label
    '    Dim NetAmount As New Label
    '    If e.Item.ItemType = ListItemType.Item Or e.Item.ItemType = ListItemType.AlternatingItem Then
    '        lblSharingDiscount = CType(e.Item.FindControl("lblSharingDiscount"), Label)
    '        lblAmount = CType(e.Item.FindControl("lblAmount"), Label)
    '        NetAmount = CType(e.Item.FindControl("NetAmount"), Label)
    '        NetAmount.Text = Utility.CFormatNumber(Utility.ConvertNumberObject(lblAmount.Text) - Utility.ConvertNumberObject(lblSharingDiscount.Text))
    '    End If
    'End Sub

#End Region

#Region "Approval Purchase Order"

    Protected Sub btApprove_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btApprove.Click
        ApprovedPO(1)
        Dim url As String = "PurchasingView.aspx?btMode=Find&cFind=" & hidPOID.Value & "&RID=" & hidRID.Value
        Response.Redirect(url)
    End Sub

    Protected Sub btNotApprove_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btNotApprove.Click
        ApprovedPO(3)
        Dim url As String = "PurchasingView.aspx?btMode=Find&cFind=" & hidPOID.Value & "&RID=" & hidRID.Value
        Response.Redirect(url)
    End Sub

    Protected Sub btNeedCorrect_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btNeedCorrect.Click
        ApprovedPO(2)
        Dim url As String = "PurchasingView.aspx?btMode=Find&cFind=" & hidPOID.Value & "&RID=" & hidRID.Value
        Response.Redirect(url)
    End Sub

    Private Sub ApprovedPO(ByVal status As Integer)
        Dim dt As New DataTable
        dt = LoadDetailPurchasing()
        Dim conn As SqlConnection = DBConnection.connection
        conn.Open()
        Dim transaction As SqlTransaction = conn.BeginTransaction()
        Try
            Dim clsPurchaseLocal = New clsPurchaseLocal(conn, transaction)
            clsPurchaseLocal.UpdateApprove(hidPOID.Value, hidRID.Value, Session("UserName"), status, Utility.LineFeed(txtNoteForApprove))
            If status = 3 Then
                For Each row As DataRow In dt.Rows
                    Dim itemNo As Integer = 0
                    If row("ItemNo") IsNot DBNull.Value Then itemNo = row("ItemNo")
                    clsPurchaseLocal.CancelPurchaseRequestDetial(DBConnection.DBName, row("PRNO").ToString, "Reject", itemNo)
                Next
            End If

            transaction.Commit()
        Catch ex As Exception
            transaction.Rollback()
            Throw ex
        Finally
            transaction = Nothing
            conn.Close()
        End Try
    End Sub

    Private Sub ReApprovedPO()
        Dim dt As New DataTable
        dt = LoadDetailPurchasing()
        Dim conn As SqlConnection = DBConnection.connection
        conn.Open()
        Dim transaction As SqlTransaction = conn.BeginTransaction()
        Try
            Dim clsPurchaseLocal = New clsPurchaseLocal(conn, transaction)
            clsPurchaseLocal.UpdateApprove(hidPOID.Value, hidRID.Value)
            If hidApprovedStatus.Value = 3 Then
                For Each row As DataRow In dt.Rows
                    Dim itemNo As Integer = 0
                    If row("ItemNo") IsNot DBNull.Value Then itemNo = row("ItemNo")
                    clsPurchaseLocal.CancelPurchaseRequestDetial(DBConnection.DBName, row("PRNO").ToString, "", itemNo, 0)
                Next
            End If

            transaction.Commit()
        Catch ex As Exception
            transaction.Rollback()
            Throw ex
        Finally
            transaction = Nothing
            conn.Close()
        End Try
    End Sub

    Protected Sub btReApprove_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btReApprove.Click
        Dim oReceive As New clsPurchaseReceive(DBConnection.connection)
        Dim Exist As Boolean = oReceive.GetReceiveExist2(hidPOID.Value, hidRID.Value)
        If Exist = False Then
            ' ถ้ายังไม่เคย Receive แต่ มีstutus updated แล้ว  
            ReApprovedPO()
            Dim url As String = "PurchasingView.aspx?btMode=Find&cFind=" & hidPOID.Value & "&RID=" & hidRID.Value
            Response.Redirect(url)
        Else
            '  แจ้ง ว่าต้องไป delete รายการที่ Receiveไปแล้ว ก่อนถึง ReApprove ได้
            Page.ClientScript.RegisterClientScriptBlock(GetType(String), "Alert", "alert('Please Delete Received.')", True)
            Exit Sub
        End If


    End Sub

#End Region

#Region "Load data for xml"
    Protected Friend Function LoadDictionaryXML(ByVal Roof As String) As Dictionary(Of Integer, String)
        Try
            Dim dictionary As New Dictionary(Of Integer, String)
            'ddlPriceCondition
            dictionary = Utility.GetListXML(Roof)
            Return dictionary
        Catch ex As Exception
            Throw ex
        End Try
    End Function
#End Region

#Region "Load Schdule Request"

    Private Sub LoadRequestDetail()
        Try
            Dim clsPurchaseLocal As New clsPurchaseLocal(DBConnection.connection)
            _TableRequest = clsPurchaseLocal.SchduleRequest(DBConnection.PineDBName, hidPOID.Value, DBConnection.CompanyID)
        Catch ex As Exception
            Throw ex
        End Try
    End Sub
#End Region

#Region "Load compare pirce"
    Private Sub BindingTableComparePrice()
        Try
            Dim clsComparePrice As New clsComparePrice(DBConnection.connection)
            _TableCompare = clsComparePrice.GetComparePriceByPRNO(hidPOID.Value)
        Catch ex As Exception
            Throw ex
        End Try
    End Sub
#End Region

    Private Sub HideControl(ByVal isCancel As Boolean, ByVal approve As Integer, ByVal updatestock As Boolean)
        If isCancel Then
            lblStatus.ForeColor = Drawing.Color.Red
            lblStatus.Text = "Not update"
            'HideControl(btRollback, False)
            HideControl(btReviece, False)
            HideControl(btEdit, False)
            HideControl(btDel, False)
            'HideControl(btDocComplete, False)
            HideControl(btApprove, False)
            HideControl(btNotApprove, False)
            HideControl(btNeedCorrect, False)
            HideControl(txtNoteForApprove, False)
            HideControl(lblNoteForApprove, True)
            HideControl(btReApprove, False)
            'HideControl(btPrintReceive, False)
        ElseIf updatestock Then
            lblStatus.ForeColor = Drawing.Color.Green
            lblStatus.Text = "Updated"
            'HideControl(btRollback, True)
            HideControl(btReviece, False)
            ' ถ้า Update Stock (กด Receive เต็มจำนวนไปแล้ว) ยังให้แก้เลขเอกสารได้อีก เนื่องจาก PC มีการกรอกเอกสารย้อนหลังได้
            'HideControl(btEdit, False) 
            HideControl(btDel, False)
            'HideControl(btDocComplete, False)
            HideControl(btApprove, False)
            HideControl(btNotApprove, False)
            HideControl(btNeedCorrect, False)
            HideControl(txtNoteForApprove, False)
            HideControl(lblNoteForApprove, True)
            HideControl(btReApprove, False)
            HideControl(lLotShipment, True)
            HideControl(LotShipment, False)
            HideControl(btReceive, True) '***รับเข้า
            'HideControl(btPrintReceive, True)
        Else

            Select Case approve
                Case 0
                    lblStatus.ForeColor = Drawing.Color.Red
                    lblStatus.Text = "Not update"
                    btEdit.Visible = True
                    ' HideControl(btRollback, False)
                    HideControl(btReviece, False)
                    HideControl(btEdit, True)
                    HideControl(btDel, True)
                    'HideControl(btPrintReceive, False)
                    'HideControl(btDocComplete, False)
                    If InStr(Session("Division"), "IT") > 0 Or InStr(Session("Division"), "MM") > 0 Or Session("UserName") = "Patthawadee Suanyim" Then
                        HideControl(btApprove, True)
                        HideControl(btNotApprove, True)
                        HideControl(btNeedCorrect, True)
                        HideControl(txtNoteForApprove, True)
                        HideControl(lblNoteForApprove, False)
                        HideControl(btReApprove, False)
                    Else
                        HideControl(btApprove, False)
                        HideControl(btNotApprove, False)
                        HideControl(btNeedCorrect, False)
                        HideControl(txtNoteForApprove, False)
                        HideControl(lblNoteForApprove, True)
                        HideControl(btReApprove, False)
                    End If
                Case 1
                    lblStatus.ForeColor = Drawing.Color.Green
                    lblStatus.Text = "Approve"
                    'HideControl(btRollback, False)
                    '****************ดูว่ามีรับเข้าไปบ้างหรือยัง ถ้ารับแล้วแม้เพียงบางส่วน ก็ไม่ให้ "Revise" เลย ************************
                    Dim oReceive As New clsPurchaseReceive(DBConnection.connection)
                    Dim isReceived As Boolean = oReceive.GetReceiveExist2(hidPOID.Value, hidRID.Value)
                    If isReceived Then
                        HideControl(btReviece, False)
                    Else
                        HideControl(btReviece, True)
                    End If
                    '****************************************
                    HideControl(btEdit, True)
                    HideControl(btDel, False)
                    If DBConnection.poCompany <> "PS" Then
                        'HideControl(btDocComplete, True)
                    Else
                        If Not String.IsNullOrEmpty(lblDateArrive.Text) And (InStr(Session("Division"), "IT") > 0 Or InStr(Session("Division"), "OP") > 0) Then
                            HideControl(LotShipment, True)
                            'HideControl(btDocComplete, True)
                        Else
                            HideControl(LotShipment, False)
                            'HideControl(btDocComplete, False)
                        End If
                    End If
                    'HideControl(LotShipment, True)
                    HideControl(btApprove, False)
                    HideControl(btNotApprove, False)
                    HideControl(btNeedCorrect, False)
                    HideControl(txtNoteForApprove, False)
                    HideControl(lblNoteForApprove, True)
                    'HideControl(btPrintReceive, True)
                    'lLotShipment.Visible = False
                    If InStr(Session("Division"), "IT") > 0 Or InStr(Session("Division"), "MM") > 0 Then
                        HideControl(btReApprove, True)
                    ElseIf Session("UserName") = "Patthawadee Suanyim" And Session("UserName") = lblApproveBy.Text Then
                        HideControl(btReApprove, True)
                    Else
                        HideControl(btReApprove, False)
                    End If
                    HideControl(btReceive, True) '***รับเข้า
                Case 2
                    lblStatus.ForeColor = Drawing.Color.Orange
                    lblStatus.Text = "Need Correct"
                    'HideControl(btRollback, False)
                    HideControl(btReviece, True)
                    HideControl(btEdit, False)
                    HideControl(btDel, False)
                    'HideControl(btDocComplete, False)
                    HideControl(btApprove, False)
                    HideControl(btNotApprove, False)
                    HideControl(btNeedCorrect, False)
                    HideControl(txtNoteForApprove, False)
                    HideControl(lblNoteForApprove, True)
                    'HideControl(btPrintReceive, False)
                    If InStr(Session("Division"), "IT") > 0 Or InStr(Session("Division"), "MM") > 0 Then
                        HideControl(btReApprove, True)
                    ElseIf Session("UserName") = "Patthawadee Suanyim" And Session("UserName") = lblApproveBy.Text Then
                        HideControl(btReApprove, True)
                    Else
                        HideControl(btReApprove, False)
                    End If
                Case 3
                    lblStatus.ForeColor = Drawing.Color.Red
                    lblStatus.Text = "Reject"
                    'HideControl(btRollback, False)
                    HideControl(btReviece, False)
                    HideControl(btEdit, False)
                    HideControl(btDel, False)
                    'HideControl(btDocComplete, False)
                    HideControl(btApprove, False)
                    HideControl(btNotApprove, False)
                    HideControl(btNeedCorrect, False)
                    HideControl(txtNoteForApprove, False)
                    HideControl(lblNoteForApprove, True)
                    'HideControl(btPrintReceive, False)
                    If InStr(Session("Division"), "IT") > 0 Or InStr(Session("Division"), "MM") > 0 Then
                        HideControl(btReApprove, True)
                    ElseIf Session("UserName") = "Patthawadee Suanyim" And Session("UserName") = lblApproveBy.Text Then
                        HideControl(btReApprove, True)
                    Else
                        HideControl(btReApprove, False)
                    End If
            End Select
        End If
    End Sub

    Protected Friend Function GetFileName(ByVal FullFile As String) As String
        Try
            Dim result As String = String.Empty
            Dim strPath() As String
            FullFile = Replace(FullFile, "\", "/")
            If FullFile IsNot Nothing Then strPath = FullFile.Split("/") Else strPath = Nothing

            If strPath IsNot Nothing AndAlso strPath.Length > 0 Then
                result = strPath(strPath.Length - 1)
            End If

            Return result
        Catch ex As Exception
            Throw ex
        End Try
    End Function

    Protected Sub btEvaluation_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btEvaluation.Click
        EvaluationSupplier()
        Dim url As String = "PurchasingView.aspx?btMode=Find&cFind=" & hidPOID.Value & "&RID=" & hidRID.Value
        Response.Redirect(url)
    End Sub

    Private Sub EvaluationSupplier()
        Dim conn As SqlConnection = DBConnection.connection
        conn.Open()
        Dim transaction As SqlTransaction = conn.BeginTransaction()
        Try
            Dim clsPurchaseLocal = New clsPurchaseLocal(conn, transaction)
            clsPurchaseLocal.DeleteEvaluation(hidPOID.Value)

            Dim causeId As String = Request("Evaluation")
            If causeId IsNot Nothing AndAlso causeId.Length > 0 Then
                For Each Str As String In causeId.Split(",")
                    clsPurchaseLocal.InsertEvaluation(hidPOID.Value, Str)
                Next
            End If
            transaction.Commit()
        Catch ex As Exception
            transaction.Rollback()
            Throw ex
        Finally
            transaction = Nothing
            conn.Close()
        End Try
    End Sub

End Class