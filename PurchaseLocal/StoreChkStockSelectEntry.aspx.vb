Imports PurchaseLocalStock
Imports PINE.Local.Common.Product.BL
Imports PINE.Local.Common.Product.Data
Imports PINE.DBUtil


Partial Public Class StoreChkStockSelectEntry
    Inherits System.Web.UI.Page
    Dim dtSource As DataTable
#Region "Data Management"
    Private Function GetRangeBL() As clsChkStockRangeBL
        Static RangeBL As clsChkStockRangeBL = Nothing
        If RangeBL Is Nothing Then
            RangeBL = New clsChkStockRangeBL(DBConnection.connection)
        End If
        Return RangeBL
    End Function
    Private Function GetMonthBL() As clsChkStockMonthBL
        Static MonthBL As clsChkStockMonthBL = Nothing
        If MonthBL Is Nothing Then
            MonthBL = New clsChkStockMonthBL(DBConnection.connection)
        End If
        Return MonthBL
    End Function
    Private Function GetProductsBL() As clsChkStockProductsBL
        Static ProductsBL As clsChkStockProductsBL = Nothing
        If ProductsBL Is Nothing Then
            ProductsBL = New clsChkStockProductsBL(DBConnection.connection)
        End If
        Return ProductsBL
    End Function

    Private Function GetProductL1BL() As off_ProductID_L1BL
        Static ProductL1BL As off_ProductID_L1BL = Nothing
        If ProductL1BL Is Nothing Then
            ProductL1BL = New off_ProductID_L1BL(ConnectionManagement.GetConnection(ConnectionManagement.DBType.Enterprise, Application("CompanyID")))
        End If
        Return ProductL1BL
    End Function
    Private Function GetProductL2BL() As off_ProductID_L2BL
        Static ProductL2BL As off_ProductID_L2BL = Nothing
        If ProductL2BL Is Nothing Then
            ProductL2BL = New off_ProductID_L2BL(ConnectionManagement.GetConnection(ConnectionManagement.DBType.Enterprise, Application("CompanyID")))
        End If
        Return ProductL2BL
    End Function

    Private Function GetProductL3BL() As off_ProductID_L3BL
        Static ProductL3BL As off_ProductID_L3BL = Nothing
        If ProductL3BL Is Nothing Then
            ProductL3BL = New off_ProductID_L3BL(ConnectionManagement.GetConnection(ConnectionManagement.DBType.Enterprise, Application("CompanyID")))
        End If
        Return ProductL3BL
    End Function
#End Region
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        GetParam()
        If Not IsPostBack Then
            LoadProductLevel()
            If HID.Value <> 0 And HItemNo.Value <> 0 Then
                BindRange()
                btSelect.PostBackUrl = "StoreChkStockSelectInsert.aspx?ID=" & HID.Value & "&ItemNo=" & HItemNo.Value
            End If

        End If
    End Sub

    Private Sub GetParam()
        If Request("ID") IsNot Nothing Then : HID.Value = Request("ID").Trim.ToLower : Else : HID.Value = 0 : End If
        If Request("Mode") IsNot Nothing Then : HMode.Value = Request("Mode").Trim.ToLower : Else : HMode.Value = "" : End If
        If Request("ItemNo") IsNot Nothing Then : HItemNo.Value = Request("ItemNo").Trim.ToLower : Else : HItemNo.Value = 0 : End If
    End Sub


    Private Sub BindProductSelect()


        Dim ProductExclude As String = ""
        If chkExclude.Checked Then
            ProductExclude = GetProductsBL.GetProductIDQuery(HID.Value)
        Else
            ProductExclude = GetProductsBL.GetProductIDQuery(HID.Value, HItemNo.Value)
        End If


        Dim oS As New clsStore(DBConnection.connection, DBConnection.GetCompanyID(DBConnection.poCompany))
        dtSource = oS.GetStockSummary(txtProductID.Text, txtProductName.Text, "", "", litChkDate.Text & " 23:59:00 ", False, False, False, _
                                      ProductExclude _
                                      )
        If chkInstock.Checked And dtSource.Rows.Count > 0 Then
            dtSource = New DataView(dtSource, "LocQty > 0", "ProductNameShow ASC,LocQty DESC", DataViewRowState.CurrentRows).ToTable()
        End If
        '<tr>
        '<td class='TdBorderThin'>No.</td>
        '<td class='TdBorderThin'>
        '<input id='chkAll' type='checkbox' onclick='javascript: CheckBoxListSelect ('chk','chkAll')' /> 
        'Product(Name)
        '</td>
        '<td class='TdBorderThin'>WHID</td>
        '<td class='TdBorderThin'>Lot ID</td>
        '<td class='TdBorderThin'>Shelf</td>
        '<td width='80'class='TdBorderThin'>In Stock </td>
        '<td class='TdBorderThin' style='font-size:xx-small'>Unit</td>
        '</tr>   
        Dim _tr As String = "", _pid As String = "", _pname As String = "", _WHID As String = "", _Unit As String = "", _LocationID As String = ""
        Dim _LocQty As Double = 0, _PrevPid As String = ""
        For i As Integer = 0 To dtSource.Rows.Count - 1
            _pid = dtSource(i)("ProductID").ToString.Trim
            _pname = dtSource(i)("ProductNameShow").ToString.Trim
            _WHID = dtSource(i)("WHID").ToString
            _LocationID = dtSource(i)("LocationID").ToString
            _Unit = dtSource(i)("Unit").ToString
            _LocQty = 0
            If dtSource(i)("LocQty") IsNot DBNull.Value Then
                _LocQty = dtSource(i)("LocQty")
            End If
            _tr &= "<tr>"
            _tr &= "<td class='TdBorderThin' align='center'>" & (i + 1) & "</td>"
            _tr &= "<td class='TdBorderThin'>"

            If _PrevPid <> _pid Then 'ถ้ามันซ้ำมันจะทำให้เกิด Dubpicate Key
                _tr &= "<input type='checkbox' name='chk' value='" & _pid & "' text=' ' /> "
                _tr &= _pname
            Else : _tr &= "&nbsp;" : End If

            _tr &= "</td>"
            _tr &= "<td class='TdBorderThin' align='center'>" & _WHID & "</td>"
            _tr &= "<td class='TdBorderThin' align='center'>" & _LocationID & "</td>"
            _tr &= "<td width='80'class='TdBorderThin' align='right'>" & _LocQty & "</td>"
            _tr &= "<td class='TdBorderThin' align='center'>" & clsWebUtility.blankHTML(_Unit) & "</td>"
            _tr &= "</tr>  "
            _PrevPid = _pid
        Next
        litRows.Text = _tr
    End Sub

    Private Sub btBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btBack.Click
        Response.Redirect("StoreChkStockMonthList.aspx")
    End Sub

#Region "Product Level For Search"
    Enum ProductLevel
        Level1 = 1
        Level2 = 2
        Level3 = 3
    End Enum
    Private Sub LoadProductLevel()

        Dim listOfProductL1 As New List(Of off_ProductID_L1Class)
        listOfProductL1 = GetProductL1BL.GetListOf()
        With ddlProductLevel1
            .DataSource = listOfProductL1
            .DataValueField = "L1_ID"
            .DataTextField = "L1_Name"
            .DataBind()
            .Items.Insert(0, New ListItem("", ""))
        End With
    End Sub
    Private Sub ddlProductLevel1_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlProductLevel1.SelectedIndexChanged
        Dim ddl As DropDownList = sender
        Dim Val As String = ddl.SelectedValue.Trim
        FillLable(ProductLevel.Level1, Val, "", "")
    End Sub
    Private Sub ddlProductLevel2_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlProductLevel2.SelectedIndexChanged
        Dim ddl As DropDownList = sender
        Dim Val As String = ddl.SelectedValue.Trim
        FillLable(ProductLevel.Level2, ddlProductLevel1.SelectedValue.Trim(), Val, "")
    End Sub
    Protected Sub ddlProductLevel3_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) Handles ddlProductLevel3.SelectedIndexChanged
        Dim ddl As DropDownList = sender
        Dim Val As String = ddl.SelectedValue.Trim
        FillLable(ProductLevel.Level3, ddlProductLevel1.SelectedValue.Trim(), ddlProductLevel2.SelectedValue.Trim(), Val)
    End Sub

    Private Sub BindDDL_L2(L1_ID As String)
        If L1_ID = "" Then
            ddlProductLevel2.Items.Clear()
            txtProductID.Text = ""
        Else
            '--  Assign Data To  DDL 
            Dim listOfL2 As New List(Of off_ProductID_L2Class)
            listOfL2 = GetProductL2BL.GetListOfBy_L1_ID(L1_ID)
            With ddlProductLevel2
                .DataSource = listOfL2
                .DataValueField = "L2_ID"
                .DataTextField = "L2_Name"
                .DataBind()
                .Items.Insert(0, New ListItem("", ""))
            End With
            '-- END Assign -----------------------------
        End If
    End Sub
    Private Sub BindDDL_L3(L1_ID As String, L2_ID As String)
        If L1_ID = "" Or L2_ID = "" Then
            ddlProductLevel3.Items.Clear()
            txtProductID.Text = ""
        Else
            '--  Assign Data To  DDL 
            Dim listOfL3 As New List(Of off_ProductID_L3Class)
            listOfL3 = GetProductL3BL.GetListOfBy_L1_ID_L2_ID(L1_ID, L2_ID)
            With ddlProductLevel3
                .DataSource = listOfL3
                .DataValueField = "L3_ID"
                .DataTextField = "L3_Name"
                .DataBind()
                .Items.Insert(0, New ListItem("", ""))
            End With
            '-- END Assign -----------------------------
        End If
    End Sub
    Private Sub ClearL_L4()
        ' litL4_ID.Text = ""
        txtProductID.Text = ""
        txtProductName.Text = ""
    End Sub
    Private Sub FillLable(ByVal cluster As ProductLevel, ByVal L1_ID As String, ByVal L2_ID As String, ByVal L3_ID As String)
        Dim L4_ID As String = ""
        ClearL_L4()
        Select Case cluster
            Case ProductLevel.Level1
                If L1_ID = "" Then
                    BindDDL_L2("") ' เคลียร์ค่าออกไปก่อน
                    BindDDL_L3("", "")  ' เคลียร์ค่าออก 
                Else
                    Dim objL1 As off_ProductID_L1Class = GetProductL1BL.GetClassByID(L1_ID)

                    BindDDL_L2("") ' เคลียร์ค่าออกไปก่อน
                    BindDDL_L2(L1_ID) ' ใส่ค่าใหม่
                    BindDDL_L3("", "")  ' เคลียร์ค่าออก
                End If
            Case ProductLevel.Level2
                Dim objL2 As off_ProductID_L2Class = GetProductL2BL.GetClassByID(L1_ID, L2_ID)
                '--- Clear ProductID เผื่อในกรณีเลือกไว้ แล้วเปลี่ยน
                BindDDL_L3("", "")  ' เคลียร์ค่าออก
                BindDDL_L3(L1_ID, L2_ID) ' ใส่ค่าใหม่
            Case ProductLevel.Level3

        End Select
        txtProductID.Text = L1_ID & L2_ID & L3_ID & L4_ID
    End Sub

#End Region
#Region " BindHead "
    Private Sub BindMonth()
        '**** Head ***********
        Dim listM As New List(Of clsChkStockMonthClass)
        Dim _MonthBL As clsChkStockMonthBL = GetMonthBL()
        listM = _MonthBL.GetClass(" WHERE ID = " & HID.Value)
        If listM.Count > 0 Then
            With listM(0)
                litID.Text = .ID
                litMonth.Text = MonthName(.ChkMonth)
                litYear.Text = .ChkYear
            End With
        End If
    End Sub
    Private Sub BindRange()
        BindMonth()
        '**** Detail ***********
        Dim listR As New List(Of clsChkStockRangeClass)
        Dim BL As clsChkStockRangeBL = GetRangeBL()
        listR = BL.GetClass(" WHERE ID = " & HID.Value & " AND ItemNo = " & HItemNo.Value)
        If listR.Count > 0 Then
            With listR(0)
                litID.Text = .ID
                litItemNo.Text = .ItemNo
                litDetail.Text = .Detail
                litChkDate.Text = .ChkDate.ToString("dd MMM yyyy")
            End With
        End If

    End Sub
#End Region
    Private Sub btSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btSearch.Click
        BindProductSelect()
    End Sub
 
     
End Class