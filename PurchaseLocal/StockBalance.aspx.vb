
Imports PurchaseLocalStock

Partial Public Class StockBalance
    Inherits System.Web.UI.Page
    Dim dtSourceBF As DataTable
    Dim dtSource As DataTable
    Dim dtQtyForPR As DataTable
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not IsPostBack Then
                ' LoadWHDDL()
                LoadProductLevel()
                txtDateSearch.Text = Date.Today.ToString("dd MMM yyyy")
                PanelSearch.Visible = True

                'txtProductID.Text = "700710-301" '"550000-007"
                ' btSearch_Click(Nothing, Nothing)
            End If
        Catch ex As Exception
            Throw ex
        End Try
    End Sub



    Private Sub btSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btSearch.Click

        Dim oS As New clsStore(DBConnection.connection, DBConnection.GetCompanyID(DBConnection.poCompany))
        Dim dtHead As DataTable
        dtSource = oS.GetStockBalance(txtProductID.Text, txtProductName.Text, txtDateSearch.Text)
        dtSourceBF = oS.GetStockBalanceBF(txtProductID.Text, txtProductName.Text, txtDateSearch.Text)
        dtHead = clsWebUtility.DistinctDT(dtSource, "ProductID", "ProductNameShow")
        Binding(dtHead)

        btHidShow_Click(Nothing, Nothing)
    End Sub
    Private Sub Binding(ByVal dtP_Distinct As DataTable)
        litRows.Text = ""
        Dim _tb As String = "", RowCSS As String = ""

        Dim _BF As String, drBF() As DataRow
        Dim drSource() As DataRow

        Dim oS As New clsStore(DBConnection.connection, DBConnection.GetCompanyID(DBConnection.poCompany))

        Dim _DocDate As String, _DocID As String, _DocRef As String, _PurchaseID As String, _SupplierName As String, _LotShipment As String, _UnitCost As String, _Quantity As Double = 0, _Received As String, _Delivered As String, _Balance As Double = 0, _Cluster As String = ""
        Dim _IncOrDec As String = "", _ProductNameShow As String = "", _ProductID As String = "", _PrevMonth As String = ""
        For i As Integer = 0 To dtP_Distinct.Rows.Count - 1
            _ProductNameShow = dtP_Distinct.Rows(i)("ProductNameShow").ToString
            _ProductID = dtP_Distinct.Rows(i)("ProductID").ToString
            _Balance = 0
            drBF = dtSourceBF.Select("ProductID = '" & dtP_Distinct.Rows(i)("ProductID") & "'")
            If drBF.Length > 0 Then
                _BF = drBF(0)("Quantity").ToString
                _Balance = CDbl(_BF)
            Else
                _BF = "0"
            End If
            '**** เอา หัว ชื่อสินค้า และ หัว ตาราง มาด้วย
            _tb &= " <table border='0' width='100%' cellspacing='0' cellpadding='0' >"
            _tb &= "    <tr><th colspan='8' align='left' class='TdBorderThin'>[" & _ProductID & "] : " & _ProductNameShow & "</th></tr>"
            _tb &= "    <tr>"
            _tb &= "    <th class='TdBorderThin'>Date.</th>"
            _tb &= "    <th class='TdBorderThin'>Doc. Ref</th>"
            _tb &= "    <th class='TdBorderThin'>Particulars</th>"
            _tb &= "    <th class='TdBorderThin'>Lot Shipment</th>"
            _tb &= "    <th class='TdBorderThin'>Unit Price</th>"
            _tb &= "    <th class='TdBorderThin'>Received</th>"
            _tb &= "    <th class='TdBorderThin'>Delivered</th>"
            _tb &= "    <th class='TdBorderThin' style='font-size:xx-small'>Balance</th>"
            _tb &= "    </tr>"
            '**แถวแรกเป็น BF
            _tb &= "  <tr class='tbDetail1'>"
            _tb &= "    <td class='TdBorderThin' >&nbsp;</td>"
            _tb &= "    <td class='TdBorderThin' >&nbsp;</td>"
            _tb &= "    <td class='TdBorderThin' >B/F</td>"
            _tb &= "    <td class='TdBorderThin' >&nbsp;</td>"
            _tb &= "    <td class='TdBorderThin' >&nbsp;</td>"
            _tb &= "    <td class='TdBorderThin' >&nbsp;</td>"
            _tb &= "    <td class='TdBorderThin' >&nbsp;</td>"
            _tb &= "    <td class='TdBorderThin'  align='right'>" & _BF & "</td>"
            _tb &= "    </tr>"

            'Date. \Doc. Ref \Particulars \Lot Shipment \Unit Price\Received\Delivered\Balance
            drSource = dtSource.Select("ProductID = '" & _ProductID & "'", "DocDate,DocID,Quantity")
            Dim _RowNum As Integer = 0
            For Each dr As DataRow In drSource
                _DocID = dr("DocID").ToString
                _DocDate = CDate(dr("DocDate")).ToString("dd MMM yyyy")
                _Cluster = dr("Cluster").ToString
                If _Cluster = "2P" Then
                    _PurchaseID = dr("PurchaseID").ToString
                    _SupplierName = dr("SupplierName").ToString
                    _DocRef = "PO NO." & _PurchaseID & " : " & _SupplierName
                Else
                    _DocRef = oS.getDesc_ByCluster(_Cluster)
                End If
                _LotShipment = dr("LotShipment").ToString
                _UnitCost = dr("UnitCost").ToString
                _Quantity = dr("Quantity")
                _Received = ""
                _Delivered = ""
                _IncOrDec = oS.getIncrease_Decrease_ByCluster(_Cluster)
                If _IncOrDec = "+" Then
                    _Received = _Quantity
                ElseIf _IncOrDec = "-" Then
                    _Delivered = _Quantity
                End If
                _Balance += _Quantity
                RowCSS = IIf(RowCSS = "tbDetail0", "tbDetail1", "tbDetail0")
                _RowNum += 1
                If _RowNum = 1 Then : _PrevMonth = CDate(_DocDate).Month.ToString : End If
                If _PrevMonth <> CDate(_DocDate).Month.ToString Then
                    RowCSS = "BG_LightGreen"
                    _PrevMonth = CDate(_DocDate).Month.ToString
                End If
                _tb &= " <tr class='" & RowCSS & "'>"
                _tb &= " <td class='TdBorderThin' align='center'>" & _DocDate & "</td>"
                _tb &= " <td align='center' class='TdBorderThin' >" & _DocID & "</td>"
                _tb &= " <td class='TdBorderThin'>" & _DocRef & "</td>"
                _tb &= " <td align='center' class='TdBorderThin' >" & clsWebUtility.blankHTML(_LotShipment) & "</td>"
                _tb &= " <td align='right' class='TdBorderThin' >" & _UnitCost & "฿</td>"
                _tb &= " <td align='right' class='TdBorderThin' >" & clsWebUtility.blankHTML(_Received) & "</td>"
                _tb &= " <td class='TdBorderThin' align='right'>" & clsWebUtility.blankHTML(_Delivered) & "</td>"
                _tb &= " <td class='TdBorderThin' align='right'>" & _Balance & "</td>"
                _tb &= " </tr>"
            Next
            _tb &= " </table><br/><br/><br/>"
        Next 'For i As Integer = 0 To dtP_Distinct.Rows.Count - 1

        litRows.Text = _tb
    End Sub
    
    Private Sub LoadProductLevel()
        Dim clsProducts As New PurchaseLocalStock.clsProducts(DBConnection.connection)
        Dim dtProductID_L1 As DataTable = clsProducts.GetProductID_L1("")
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
    End Sub
    Private Sub ddlProductLevel1_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlProductLevel1.SelectedIndexChanged
        Dim ddl As DropDownList = sender
        Dim Val As String = ddl.SelectedValue.Trim
        ShowProductID(Val, ddlProductLevel2.SelectedValue.Trim, ddlProductLevel3.SelectedValue.Trim)
    End Sub
    Private Sub ddlProductLevel2_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlProductLevel2.SelectedIndexChanged
        Dim ddl As DropDownList = sender
        Dim Val As String = ddl.SelectedValue.Trim
        If Val <> "" Then
            '--  Assign Data To  DDL and Clear Lable ON L3
            Dim clsProducts As New PurchaseLocalStock.clsProducts(DBConnection.connection)
            With ddlProductLevel3
                .DataSource = clsProducts.GetProductID_L3("", Val, ddlProductLevel1.SelectedValue.Trim())
                .DataValueField = "L3_ID"
                .DataTextField = "L3_Name"
                .DataBind()
                .Items.Insert(0, New ListItem("", ""))
            End With
        End If
        ShowProductID(ddlProductLevel1.SelectedValue.Trim(), Val, ddlProductLevel3.SelectedValue.Trim)
    End Sub
    Protected Sub ddlProductLevel3_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) Handles ddlProductLevel3.SelectedIndexChanged
        Dim ddl As DropDownList = sender
        Dim Val As String = ddl.SelectedValue.Trim
        ShowProductID(ddlProductLevel1.SelectedValue.Trim, ddlProductLevel2.SelectedValue.Trim, Val)
    End Sub

    Private Sub ShowProductID(ByVal L1_ID As String, ByVal L2_ID As String, ByVal L3_ID As String)
        txtProductID.Text = L1_ID & L2_ID & L3_ID
    End Sub


    Protected Sub btHidShow_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btHidShow.Click
        If PanelSearch.Visible Then
            PanelSearch.Visible = False
            btHidShow.Text = " Show Search Pane"
        Else
            PanelSearch.Visible = True
            btHidShow.Text = " Hide Search Pane"
        End If
    End Sub
End Class