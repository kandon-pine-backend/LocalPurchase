
Imports PurchaseLocalStock

Partial Public Class StockSummary
    Inherits System.Web.UI.Page
    Dim dtSource As DataTable
    Dim dtQtyForPR As DataTable
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not IsPostBack Then
                LoadWHDDL()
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
        dtSource = oS.GetStockSummary(txtProductID.Text, txtProductName.Text, ddlWHID.SelectedValue, ddlLocationID.SelectedValue, txtDateSearch.Text, chkLowerMin.Checked, chkLowerMax.Checked, chkPostToPR.Checked)
        dtHead = clsWebUtility.DistinctDT(dtSource, "ProductID", "ProductNameShow", "UnitCost", "WHID", "Unit", "StockMin", "StockMax", "PRQty", "POQty")
        Binding(dtHead)

        If chkPostToPR.Checked Then
            Col_PR_PO.Text = " <td rowspan='2' class='TdBorderThin BG_LightRed ArGray11'>PR.</td>"
            Col_PR_PO.Text &= "<td rowspan='2' class='TdBorderThin BG_LightRed ArGray11'>PO.</td>"
            Col_QtyPost.Text = "<td rowspan='2' class='TdBorderThin BG_LightRed ArGray11'>Qty. For Post</td>"
            btPostToPR.Visible = True
        Else
            Col_PR_PO.Text = ""
            Col_QtyPost.Text = ""
            btPostToPR.Visible = False
        End If
        ' btHidShow_Click(Nothing, Nothing)
    End Sub
    Private Sub Binding(ByVal dtH As DataTable)
        litRows.Text = ""
        Dim _tr As String = "", RowCSS As String = ""
        Dim _No As String = 0, _pid As String = "", _pname As String = "", _min As String = "", _max As String = "", _WHID As String = "", _WHQty As String = "", _Unit As String = "", _UnitCost As String = "", _LocationID As String = "", _LocationQty As String = ""
        Dim _Prevpid As String = "", _Prevpname As String = "", _Prevmin As String = "", _Prevmax As String = "", _PrevWHQty As String = "", _PRQty As String = "", _POQty As String = ""
        Dim _drLocationQty() As DataRow
        Dim _ObjWHQty As Object
        Dim _ObjWHQtyAll As Object, _WHQtyALL As String = ""
        Dim _QtyToPR As Double = 0
        Dim _NoInt As Integer = 0
        Dim ColNo As String = "", ColProd As String = "" _
            , ColMin As String = "", ColMax As String = "" _
            , ColWH As String = "", ColPRQty As String = "", ColPOQty As String = "", ColQtyForPR As String = "" _
            , ColWHQty As String = "", ColUnit As String = "", ColShelf As String = "", ColShelfQty As String = ""
        For i As Integer = 0 To dtH.Rows.Count - 1
            With dtH.Rows(i)
                _pid = .Item("ProductID").ToString.Trim
                _pname = .Item("ProductNameShow").ToString.Trim
                _min = .Item("StockMin").ToString.Trim
                _max = .Item("StockMax").ToString.Trim
                _PRQty = .Item("PRQty").ToString.Trim
                _POQty = .Item("POQty").ToString.Trim
                _WHID = .Item("WHID").ToString
                _Unit = .Item("Unit").ToString
                _UnitCost = .Item("UnitCost").ToString
                _LocationID = ""
                _LocationQty = ""
                _drLocationQty = dtSource.Select("ProductID = '" & _pid & "' AND  WHID = '" & _WHID & "' ", "LocQty DESC")

                _ObjWHQty = dtSource.Compute("SUM(LocQty)", "ProductID='" & _pid & "' AND WHID = '" & _WHID & "'") ' .Item("WHQty").ToString
                If _ObjWHQty IsNot DBNull.Value Then : _WHQty = _ObjWHQty : Else : _WHQty = "" : End If
                _ObjWHQtyAll = dtSource.Compute("SUM(LocQty)", "ProductID='" & _pid & "'") 'PID นี้มีจำนวน คงเหลือเท่าใหร่
                If _ObjWHQtyAll IsNot DBNull.Value Then : _WHQtyALL = _ObjWHQtyAll : Else : _WHQtyALL = "" : End If
            End With
            If _pid <> _Prevpid Then
                _Prevpid = _pid
                _NoInt += 1
                _No = _NoInt
                RowCSS = IIf(RowCSS = "tbDetail0", "tbDetail1", "tbDetail0")
            Else
                _pid = "" : _No = "" : _min = "" : _max = "" : _PRQty = "" : _POQty = ""
            End If

            If _pname <> _Prevpname Then : _Prevpname = _pname : Else : _pname = "" : End If

            If _drLocationQty.Length > 0 Then
                For Each _myDr As DataRow In _drLocationQty
                    _LocationID &= _myDr("LocationID").ToString & " <br/>"
                    _LocationQty &= _myDr("LocQty").ToString & " <br/>"
                Next
            End If


            '------- Prepare Column ----------------------
            ColNo = clsWebUtility.blankHTML(_No)
            ColProd = ""
            If _No <> "" And chkPostToPR.Checked Then
                _QtyToPR = 0
                If _WHQtyALL <> "" And _max <> "" Then 'เอา StockMax -จำนวนที่เพิ่งสั่งไปในPR -จำนวนที่เพิ่งสั่งไปในPO - จำนวนคงเหลือ   จะได้จำนวนที่ต้องสั่งของเข้า Stock 
                    _QtyToPR = CDbl(_max) - CDbl(_PRQty) - CDbl(_POQty) - CDbl(_WHQtyALL)
                    If _QtyToPR < 0 Then 'ถ้าน้อยกว่า 0 แสดงว่า เหลือของมากกว่า StockMax ซึ่งไม่ต้องสั่งแล้ว
                        _QtyToPR = 0
                    End If
                End If
                'เตรียมข้อมูลใส่ CheckBox เพื่อส่งค่าผ่าน RequestForm ไป ค่าที่ส่งไปคือ ProductID , ราคาต่อหน่วย , จำนวนที่จะสั่งซื้อ (จำนวนจะเท่ากับ  จำนวน Max Stock - จำนวนของที่เหลืออยู่ )
                ColProd &= "<input type='checkbox' name='chk' value='" & _pid & "^" & _UnitCost & "^" & _QtyToPR.ToString & "' text=' ' />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;"
            End If
            ColProd &= clsWebUtility.blankHTML(_pname)
            If _pid <> "" Then
                ColProd &= "&nbsp;&nbsp;<font size='-5' color='#999999'>[" & clsWebUtility.GenProductLink(_pid, _pid, "") & "]</font> "
            End If
            ColMin = clsWebUtility.blankHTML(_min)
            ColMax = clsWebUtility.blankHTML(_max)
            ColWH = clsWebUtility.blankHTML(_WHID)
            If chkPostToPR.Checked Then 'ถ้ามีการ Post ไป PR จะต้องแสดง Col เพิ่ม (หัว Col เพิ่มแล้วตอนกดปุ่ม btSearch)
                ColPRQty = "<td align='center' class='TdBorderThin'>" & clsWebUtility.blankHTML(_PRQty) & "</td>"
                ColPOQty = "<td align='center' class='TdBorderThin'>" & clsWebUtility.blankHTML(_POQty) & "</td>"
                ColQtyForPR = "<td align='center' class='TdBorderThin'>" & clsWebUtility.blankHTML(_QtyToPR.ToString) & "</td>"
            Else
                ColPRQty = ""
                ColPOQty = ""
                ColQtyForPR = ""
            End If
            ColWHQty = _WHQty
            ColUnit = clsWebUtility.blankHTML(_Unit)
            ColShelf = clsWebUtility.blankHTML(_LocationID)
            ColShelfQty = clsWebUtility.blankHTML(_LocationQty)
            '------- Prepare Column  END------------------

            _tr &= String.Format(" <tr class='{0}'>" & _
              "   <td class='TdBorderThin' valign='top' align='center'>{1}</td>" & _
             "    <td class='TdBorderThin' nowrap valign='top' align='left'>{2}</td>" & _
             "    <td align='center' class='TdBorderThin'>{3}</td>" & _
             "    <td align='center' class='TdBorderThin'>{4}</td>" & _
             "    <td align='center' class='TdBorderThin'>{5}</td>" & _
             "                                            {6}     " & _
             "                                            {7}     " & _
             "    <td align='center' class='TdBorderThin'>{8}</td>" & _
             "                                            {9}     " & _
             "    <td align='center' class='TdBorderThin'>{10}</td>" & _
             "    <td align='center' valign='top' class='TdBorderThin'>{11}</td>" & _
             "    <td align='center' valign='top' class='TdBorderThin'>{12}</td>" & _
             "  </tr>" _
             , RowCSS _
             , ColNo _
             , ColProd _
             , ColMin _
             , ColMax _
             , ColWH _
             , ColPRQty _
             , ColPOQty _
             , ColWHQty _
             , ColQtyForPR _
             , ColUnit _
             , ColShelf _
             , ColShelfQty _
             )

        Next

        litRows.Text = _tr
    End Sub
    Private Sub LoadWHDDL()
        Dim oWHLocation As New clsWHLocation(DBConnection.connection)
        Dim dtWH As DataTable = oWHLocation.GetWH()
        With ddlWHID
            .DataSource = dtWH
            .DataTextField = "WHID"
            .DataValueField = "WHID"
            .DataBind()
            .Items.Insert(0, New ListItem("", ""))
        End With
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
    Private Sub ddlWHID_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlWHID.SelectedIndexChanged
        Dim oWHLocation As New clsWHLocation(DBConnection.connection)
        Dim dtLocationID As DataTable = oWHLocation.GetWHLocationByWHID(ddlWHID.SelectedValue)
        With ddlLocationID
            .DataSource = dtLocationID
            .DataTextField = "LocationID"
            .DataValueField = "LocationID"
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