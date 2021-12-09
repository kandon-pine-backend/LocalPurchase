Imports System.Data
Imports AcessData
Imports PurchaseLocalData
Imports System.Data.SqlClient
Imports PINE.Common.DocumentTrace.Data
Imports PINE.Common.DocumentTrace.BL
Imports PINE.Utility.DataConvertion
Imports PINE.Utility.DataFormating

Partial Public Class PurchasingEntries
    Inherits System.Web.UI.Page

#Region "BindingControl"
    Public Sub GetParameter()
        Try
            If Request("POID") IsNot Nothing Then hidPOID.Value = Request("POID") Else hidPOID.Value = 0
            If Request("RID") IsNot Nothing Then hidRID.Value = Request("RID") Else hidRID.Value = 0
            btAcion.Text = "Save Edit"
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Private Function TablePurchaseOrder() As DataTable
        Try
            Dim clsPurchaseLocal As New clsPurchaseLocal(DBConnection.connection)
            Dim dt As New DataTable
            dt = clsPurchaseLocal.GetPurchaseOrderByID(hidPOID.Value, hidRID.Value)
            Return dt
        Catch ex As Exception
            Throw ex
        End Try
    End Function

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
        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    Private Function RunningLotShipment(dDate As Date, type As String) As String
        Dim result As String = ""
        If dDate = Nothing Then
            ShowError("Please input data receive date.")
            Return result
        Else
            Try
                Dim clsPurchaseLocal As New clsPurchaseLocal(DBConnection.connection)
                result = clsPurchaseLocal.NextLotShipment(dDate, type)
            Catch ex As Exception
                ShowError(ex.Message)
            End Try
            Return result
        End If
    End Function

    Private Sub IntialControl(ByVal dt As DataTable)
        Try
            For Each row As DataRow In dt.Rows
                lblPOID.Text = DBConnection.poCompany & row("PurchaseID").ToString & " R" & row("RevisionId").ToString
                lblDateOrder.Text = CDate(row("DateOrder")).ToString("dd MMM yyyy")
                lblSupplier.Text = row("SupplierName").ToString
                hidSupplierID.Value = row("SupplierID").ToString
                lblContact.Text = row("Attn").ToString
                lblTel.Text = row("AgentTel").ToString
                'BindingPaymnetBy(row("PaymentBy"))
                'lblCredit.Text = row("PaymentReference").ToString
                BindingPaymnetBy(row("PaymentBy"))
                txtCredit.Text = row("PaymentReference").ToString

                lblDateOfDelivery.Text = Utility.FDate(row("EstimateDep1").ToString)
                txtInvoice.Text = row("INVNO").ToString
                txtInvoiceDate.Text = Utility.FDate(row("INVDate").ToString)
                txtTax.Text = row("BLNO").ToString
                txtTaxDate.Text = Utility.FDate(row("BLDate").ToString)

                Dim lotShipment As String = row("LotShipment").ToString
                txtLotShipment.Text = lotShipment
                If lotShipment.Length > 2 Then
                    If lotShipment.Substring(0, 2) = "EN" Then
                        rdEN.Checked = True
                    ElseIf lotShipment.Substring(0, 2) = "LC" Then
                        rdLC.Checked = True
                    End If
                End If


                lblEstimateDep1.Text = Utility.FDate(row("EstimateDep1").ToString)
                lblEstimateDep2.Text = Utility.FDate(row("EstimateDep2").ToString)
                lblEstimateDep3.Text = Utility.FDate(row("EstimateDep3").ToString)
                lblEstimateDep4.Text = Utility.FDate(row("EstimateDep4").ToString)
                txtDateArrive.Text = Utility.FDate(row("DateArrive").ToString)
                lblEstimateArr1.Text = Utility.FDate(row("EstimateArr1").ToString)
                lblEstimateArr2.Text = Utility.FDate(row("EstimateArr2").ToString)
                lblEstimateArr3.Text = Utility.FDate(row("EstimateArr3").ToString)
                lblEstimateArr4.Text = Utility.FDate(row("EstimateArr4").ToString)
                txtReceiveBy.Text = row("InsuranceNo").ToString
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
                ddlCompare.SelectedValue = row("CP").ToString
                lblPurchaseOfficer.Text = row("PurchaseOfficer").ToString
                lblApproveBy.Text = row("ApprovedBy").ToString
                lblApproveDate.Text = Utility.FDate(row("ApprovedDate").ToString)
                lblDiscount.Text = FormatNumber(IIf(String.IsNullOrEmpty(row("TotalDiscount").ToString), 0.0, row("TotalDiscount").ToString), 2)
                'lblCompare.Text = row("CP").ToString & " " & row("Compare").ToString
                hidPOID.Value = row("PurchaseID").ToString
                hidRID.Value = row("RevisionId").ToString

                hidPrintNote.Value = row("PrintNote")
                lblNote.Text = row("Note").ToString
                txtNoteForShipment.Text = Utility.DeFeed(row("NoteForShipmentReport").ToString)
                lblNoteForApprove.Text = row("NoteForApprove").ToString
                If row("Condition1") IsNot DBNull.Value Then hidTermCondition1.Value = row("Condition1") Else hidTermCondition1.Value = False
                If row("Condition2") IsNot DBNull.Value Then hidTermCondition2.Value = row("Condition2") Else hidTermCondition2.Value = False
                If row("Condition3") IsNot DBNull.Value Then hidTermCondition3.Value = row("Condition3") Else hidTermCondition3.Value = False
                If row("Condition4") IsNot DBNull.Value Then hidTermCondition4.Value = row("Condition4") Else hidTermCondition4.Value = False
                If row("Condition5") IsNot DBNull.Value Then hidTermCondition5.Value = row("Condition5") Else hidTermCondition5.Value = False

            Next
            LoadDefualtGrid()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Private Sub BindingPaymnetBy(ByVal paymentBy As String)
        'Try
        '    Select Case paymentBy
        '        Case "T/T"
        '            lblPayment.Text = "Cash"
        '        Case "L/C"
        '            lblPayment.Text = "Credit"
        '        Case "INS"
        '            lblPayment.Text = "Installment"
        '    End Select
        'Catch ex As Exception
        '    Throw ex
        'End Try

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
    Private Sub ShowError(ByVal msg As String)
        lbError.Text = msg
        lbError.Visible = True
    End Sub
    Private Sub HideError()
        lbError.Text = ""
        lbError.Visible = False
    End Sub
#End Region
#Region "Javascript"
    Private Sub AssginJavaScriptControl()
        Try
            Dim eventControl As String = String.Format("validatePayment('{0}','{1}','{2}','{3}')", radCash.ClientID, radCredit.ClientID, txtCredit.ClientID, radInstallment.ClientID)
            radCash.Attributes.Add("onclick", eventControl)
            radCredit.Attributes.Add("onclick", eventControl)
            radInstallment.Attributes.Add("onclick", eventControl)
        Catch ex As Exception
            Throw ex
        End Try
    End Sub
#End Region

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not IsPostBack Then
                GetParameter()
                DefaultControl()
                IntialControl(TablePurchaseOrder)
                AssginJavaScriptControl()
            Else
                HideError()
            End If
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Private Sub DefaultControl()
        Dim clsPurchaseComapre As New clsPurchaseCompare(DBConnection.connection)
        Dim dt As New DataTable
        dt = clsPurchaseComapre.GetListPurchaseCompareAll
        With ddlCompare
            .DataSource = AssingRowDefualt("Compare", "CP", dt, True)
            .DataTextField = "Compare"
            .DataValueField = "CP"
            .DataBind()
        End With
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

    Protected Sub btAcion_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btAcion.Click
        Try
            SaveEditData()
            Dim url As String = "PurchasingView.aspx?btMode=Find&cFind=" & hidPOID.Value & "&RID=" & hidRID.Value
            Response.Redirect(url)
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Public Sub SaveEditData()
        Dim _ConnForGet As New clsPurchaseLocal(DBConnection.connection)
        Dim dtLotIDUpdated As DataTable = _ConnForGet.GetLotIDIsUpdated(hidPOID.Value, hidRID.Value)
        Dim conn As SqlConnection = DBConnection.connection
        conn.Open()
        Dim transaction As SqlTransaction = conn.BeginTransaction()
        Try
            Dim paymentBy As String = String.Empty

            If radCash.Checked Then paymentBy = "T/T" Else If radCredit.Checked Then paymentBy = "L/C" Else If radInstallment.Checked Then paymentBy = "INS"

            Dim clsPurchaseLocal = New clsPurchaseLocal(conn, transaction)
            clsPurchaseLocal.UpdatePurchaseOrder(hidPOID.Value, hidRID.Value, txtInvoice.Text.Trim, txtInvoiceDate.Text.Trim,
                                                 txtTax.Text.Trim, txtTaxDate.Text.Trim, txtDateArrive.Text.Trim,
                                                 txtReceiveBy.Text, Utility.LineFeed(txtNoteForShipment), ChkCancelPO.Checked,
                                                 ddlCompare.SelectedValue, txtLotShipment.Text.Trim, paymentBy, txtCredit.Text.Trim)
            ' ** Replace Lot Shipment In Lot ,StockCards Table
            For i As Integer = 0 To dtLotIDUpdated.Rows.Count - 1
                Dim LotID As Integer = dtLotIDUpdated.Rows(i)("LotID")
                clsPurchaseLocal.UpdateLotShipment(LotID, txtLotShipment.Text.Trim)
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

    Protected Sub btCancel_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btCancel.Click
        Dim url As String = "PurchasingView.aspx?btMode=Find&cFind=" & hidPOID.Value & "&RID=" & hidRID.Value
        Response.Redirect(url)
    End Sub

    Protected Sub rdEN_CheckedChanged(sender As Object, e As EventArgs) Handles rdEN.CheckedChanged
        Dim dDate As Date = StringToDate(txtDateArrive.Text)
        txtLotShipment.Text = RunningLotShipment(dDate, "EN")
    End Sub

    Protected Sub rdLC_CheckedChanged(sender As Object, e As EventArgs) Handles rdLC.CheckedChanged
        Dim dDate As Date = StringToDate(txtDateArrive.Text)
        txtLotShipment.Text = RunningLotShipment(dDate, "LC")
    End Sub

    Private Sub rdAD_CheckedChanged(sender As Object, e As EventArgs) Handles rdAD.CheckedChanged
        Dim dDate As Date = StringToDate(txtDateArrive.Text)
        txtLotShipment.Text = RunningLotShipment(dDate, "AD")
    End Sub

    Private Sub rdSH_CheckedChanged(sender As Object, e As EventArgs) Handles rdSH.CheckedChanged
        Dim dDate As Date = StringToDate(txtDateArrive.Text)
        txtLotShipment.Text = RunningLotShipment(dDate, "SH")
    End Sub
End Class