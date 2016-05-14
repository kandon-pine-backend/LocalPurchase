Imports System.Data
Imports PurchaseLocalData
Imports PurchaseLocalStock
Imports System.Data.SqlClient

Partial Public Class StoreList
    Inherits System.Web.UI.Page
    Dim dtStoreExist As New DataTable
    Dim dtSource As New DataTable
    Dim dtDistinctDateAndCluster As New DataTable
    Dim drSourceDetail() As DataRow
    Dim drX() As DataRow
    Dim drDateAndCluster() As DataRow
    Dim RunningNo As Int64 = 0
    Dim PrevDocID As String = ""
    Dim PrevCluster As String = ""
    Dim PrevLotID_WHID As String = ""
    Dim RowCSS As String = ""

    '**** Get Param URL ส่งมา 2 ตัว แต่ ยังไม่ได้ใช้ LotID ****
    Dim _ParamProductID As String = ""
    Dim _ParamLotID As String = ""

#Region " Binding Head "

#End Region

#Region " Stock DataGrid "
    Private Sub BindingDetail()
        Dim oS As New clsStore(DBConnection.connection, DBConnection.GetCompanyID(DBConnection.poCompany))

        Dim dtG_Date As New DataTable
        Dim arrWHID As String = GetParamWHID()
        If chkPending.Checked Then : txtSearch.Text = "" : End If

        dtSource = oS.GetList(ddlField.SelectedValue.Trim, txtSearch.Text, txtDateSearch.Text, txtDateSearch.Text, arrWHID, chkPending.Checked)
        '***** เอา TRANSFER OF PRODUCT ออกจาก List เนื่องจากเป็น แค่ตัวหลอก ไว้ Adjust ***********
        If dtSource.Rows.Count > 0 Then : dtSource = New DataView(dtSource, "ProductName <> 'TRANSFER OF PRODUCT'", "DocDate DESC", DataViewRowState.CurrentRows).ToTable : End If
        '*****************************************************************************
        dtG_Date = clsWebUtility.DistinctDateDT(dtSource, "DocDate")
        dtDistinctDateAndCluster = clsWebUtility.DistinctDT(dtSource, "DocDate", "Cluster")
        'DocID in Table Store
        Dim dtx As DataTable = clsWebUtility.DistinctDT(dtSource, "DocID")
        Dim _DocID As String = ""
        For i As Integer = 0 To dtx.Rows.Count - 1
            _DocID &= dtx.Rows(i)(0).ToString
            If i <> dtx.Rows.Count - 1 Then
                _DocID &= ","
            End If
        Next
        If _DocID.Trim <> "" Then
            dtStoreExist = oS.GetStoreByDocID(_DocID)
        End If


        rptStore.DataSource = dtG_Date
        rptStore.DataBind()

        KeepSession()
    End Sub

    Private Sub rptStore_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.RepeaterItemEventArgs) Handles rptStore.ItemDataBound
        ' ** 1 DocID อาจมีได้ หลาย Cluster เช่น Tranfer มีทั้ง เข้า (2F) และออก (3F) เลยต้องวนลูป แยก Cluster อีกที :drDateAndCluster
        If e.Item.ItemType = ListItemType.Item Or e.Item.ItemType = ListItemType.AlternatingItem Then
            Dim oS As New clsStore(DBConnection.connection, DBConnection.GetCompanyID(DBConnection.poCompany))
            Dim litDocDate As Literal = e.Item.FindControl("litDocDate")
            Dim litRow As Literal = e.Item.FindControl("litRow")
            Dim _DocDate As String = CDate(e.Item.DataItem("DocDate")).ToString("dd MMM yyyy")
            Dim _Cluster As String = "", _DocID As String = ""
            litDocDate.Text = "<tr ><td colspan='13' Height='20' align='center'  valign='middle' class='TdBorderThin ArBlack12B' style='background-color:#F69'>" & _DocDate & "</td></tr>"
            litRow.Text = ""
            PrevLotID_WHID = ""
            drDateAndCluster = clsWebUtility.DistinctDT(dtSource, "DocID", "Cluster", "DocDate").Select("DocDate='" & _DocDate & "'", "DocID,Cluster", DataViewRowState.CurrentRows)
            For Each drD_C As DataRow In drDateAndCluster
                _Cluster = drD_C("Cluster").ToString
                _DocID = drD_C("DocID").ToString
                drSourceDetail = dtSource.Select("DocID = " & _DocID & " AND Cluster = '" & _Cluster & "' AND DocDate='" & _DocDate & "' ", "DocNo,Cluster,LotID,WHID,ProductName,WHQtyIN,WHQtyOut", DataViewRowState.CurrentRows)
                Dim _DocLink As String = "", _ProductID As String = "", _ProductName As String = "", _LocationID As String = "", _LocationQty As String = ""
                Dim _WHID As String = "", _WHQty As String = "", _WHQtyIN As String = "", _WHQtyOut As String = "", _Unit As String = "", _Note As String = ""
                Dim _RunningNo As String = "", _LotID As String = "", btEdit As String = "", _ShowForIT As String = ""
                Dim _Status As String = "", _ClusterDesc As String = ""


                For Each dr As DataRow In drSourceDetail
                    _ProductID = dr("ProductID").ToString
                    _ProductName = dr("ProductNameShow").ToString
                    _LotID = dr("LotID").ToString
                    _WHID = dr("WHID").ToString
                    _WHQty = dr("WHQty").ToString
                    _WHQtyIN = dr("WHQtyIN").ToString
                    _WHQtyOut = dr("WHQtyOut").ToString
                    _Unit = dr("Unit").ToString
                    _LocationID = dr("LocationID").ToString
                    _LocationQty = dr("LocationQty").ToString
                    _Note = dr("Note").ToString
                    _ShowForIT = "PID:" & _ProductID & "LotID:" & _LotID & "WHID:" & _WHID & "WHQty:" & _WHQty
                    _ClusterDesc = oS.getDesc_ByCluster(_Cluster)
                    If _DocID <> PrevDocID Or _Cluster <> PrevCluster Then 'ถ้า DocID & Cluster ไม่ใช่ตัวเดิมให้ แสดงผล เพื่อจะได้รู้ว่ามันคนละแถวกัน
                        PrevDocID = _DocID
                        PrevCluster = _Cluster
                        _DocLink = dr("DocLink").ToString
                        RunningNo += 1
                        _RunningNo = RunningNo
                        RowCSS = IIf(RowCSS = "tbDetail0", "tbDetail1", "tbDetail0")
                        ' ดูว่า DocID นี้มี ข้อมูลใน Store หรือยัง โดย dtStoreExist จะดึง ข้อมูลทั้งหมดมา แล้ว เพราะ บางที่ DocID นี้ อาจ อยู่อีก Store หรือไม่ตรงกับเงื่อนไขที่ค้นหาList นี้
                        drX = Nothing
                        drX = dtStoreExist.Select("DocID = " & _DocID & " AND Cluster = '" & _Cluster & "'", "", DataViewRowState.CurrentRows)
                        If drX.Length > 0 Then
                            If CBool(drX(0)("UpdateStock")) Then
                                _Status = "<font face='Wingdings' size='5pt'  style='color:green; font-weight:bolder;'>&#0074;</font>"
                            Else
                                _Status = "<font face='Wingdings' size='5pt'  style='color:orange; font-weight:bolder;'>&#0075;</font>"
                            End If
                            btEdit = "<a href='StoreView.aspx?DocID=" & _DocID & "&Cluster=" & _Cluster & "' target='_self' style='color:#0066FF;'>View</a>"
                        Else
                            _Status = "<font face='Wingdings' size='5pt'  style='color:#666666; font-weight:bolder;'>&#0075;</font>"
                            btEdit = "<a href='StoreEntry.aspx?DocID=" & _DocID & "&Cluster=" & _Cluster & "&Mode=add' target='_self' style='color:#0066FF;'>Add</a>"
                        End If
                    Else
                        _DocLink = ""
                        _RunningNo = ""
                        btEdit = ""
                        _Status = ""
                        _ClusterDesc = ""
                    End If

                    If (_LotID & _WHID) <> PrevLotID_WHID Then
                        PrevLotID_WHID = (_LotID & _WHID)
                    Else
                        _ProductName = ""
                        _WHID = ""
                        _WHQtyIN = ""
                        _WHQtyOut = ""
                        _Unit = ""
                    End If
                    litRow.Text &= "<tr class='" & RowCSS & "'>"
                    litRow.Text &= "<td class='TdBorderThin' valign='top' align='center'>" & blankHTML(_RunningNo) & "</td>"
                    litRow.Text &= "<td class='TdBorderThin' valign='top' align='center'>" & blankHTML(_ClusterDesc) & "</td>"
                    litRow.Text &= "<td class='TdBorderThin' valign='top' align='center'>" & blankHTML(_Status) & "</td>"
                    litRow.Text &= "<td class='TdBorderThin' valign='top' >" & blankHTML(_DocLink) & "</td>"
                    litRow.Text &= "<td class='TdBorderThin' valign='top' >" & blankHTML(_ProductName) & "</td>"
                    litRow.Text &= "<td class='TdBorderThin' valign='top' align='center'>" & blankHTML(_WHID) & "</td>"
                    litRow.Text &= "<td class='TdBorderThin' valign='top' align='right'>" & blankHTML(_WHQtyIN) & "</td>"
                    litRow.Text &= "<td class='TdBorderThin' valign='top' align='right'>" & blankHTML(_WHQtyOut) & "</td>"
                    litRow.Text &= "<td class='TdBorderThin' valign='top' align='center'>" & blankHTML(_Unit) & "</td>"
                    litRow.Text &= "<td class='TdBorderThin' valign='top' align='center'>" & blankHTML(_LocationID) & "</td>"
                    litRow.Text &= "<td class='TdBorderThin' valign='top' align='right'>" & blankHTML(_LocationQty) & "</td>"
                    litRow.Text &= "<td class='TdBorderThin' valign='top' align='center'>" & blankHTML(_Note) & "</td>"
                    litRow.Text &= "<td class='TdBorderThin' valign='top' align='center'>" & blankHTML(btEdit)
                    If Session("Division").ToString = "IT" Then
                        litRow.Text &= "<br/>" & _ShowForIT
                    End If
                    litRow.Text &= "</td>"
                    litRow.Text &= "</tr>"
                Next 'For Each dr As DataRow In drSourceDetail วนแถว
            Next 'For Each drD_C As DataRow In drDateAndCluster วน DocDate & Cluster
        End If ' ***If e.Item.ItemType = ListItemType.Item Or e.Item.ItemType = ListItemType.AlternatingItem Then
    End Sub


#End Region

#Region " Utility "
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

    Private Sub GetParamURL()
        If Request("productid") IsNot Nothing Then
            _ParamProductID = Request("productid").ToString
        End If
        If Request("lotid") IsNot Nothing Then
            _ParamLotID = Request("lotid").ToString
        End If
    End Sub

    Private Function GetParamWHID() As String
        Dim arrWHID As String = ""
        For i As Integer = 0 To chkWHID.Items.Count - 1
            If chkWHID.Items(i).Selected Then
                arrWHID &= "'" & chkWHID.Items(i).Value & "',"
            End If
            If i = chkWHID.Items.Count - 1 Then
                If arrWHID.Length > 1 Then
                    If arrWHID.Substring(arrWHID.Length - 1, 1) = "," Then
                        arrWHID = arrWHID.Substring(0, arrWHID.Length - 1)
                    End If
                End If
            End If
        Next
        Return arrWHID
    End Function

    Private Sub AssignParamWHID(ByVal _ParamWHID As String)
        Dim arrWHID() As String = _ParamWHID.Replace("'", "").Split(",")
        For i As Integer = 0 To arrWHID.Length - 1
            For ii As Integer = 0 To chkWHID.Items.Count - 1
                If chkWHID.Items(ii).Value = arrWHID(i).ToString Then
                    chkWHID.Items(ii).Selected = True
                End If
            Next
        Next
    End Sub
    Private Function blankHTML(ByVal v As String) As String
        If v.Trim = "" Then
            Return "&nbsp;"
        Else
            Return v
        End If
    End Function

    Private Sub LoadCboWH()
        Dim oWHLocation As New clsWHLocation(DBConnection.connection)
        Dim dt As DataTable = oWHLocation.GetWH()
        With chkWHID
            .DataSource = dt
            .DataValueField = "WHID"
            .DataTextField = "WHID"
            .DataBind()
            '.Items(0).Selected = True
        End With
    End Sub
    Private Sub CheckedAllCboWH()
        For Each it As ListItem In chkWHID.Items
            If it.Value <> "---" Then
                it.Selected = True
            End If
        Next
    End Sub
    Private Sub KeepSession()
        Session("SddlField") = ddlField.SelectedValue
        Session("StxtSearch") = txtSearch.Text
        Session("StxtDateSearch") = txtDateSearch.Text
        Session("SchkPending") = chkPending.Checked
        Session("SchkWHID") = GetParamWHID()
    End Sub

    Private Sub LoadSession()
        If Session("SddlField") IsNot Nothing _
        And Session("StxtSearch") IsNot Nothing _
        And Session("StxtDateSearch") IsNot Nothing _
        And Session("SchkPending") IsNot Nothing _
        And Session("SchkWHID") IsNot Nothing Then
            ddlField.SelectedValue = Session("SddlField").ToString
            txtSearch.Text = Session("StxtSearch").ToString
            txtDateSearch.Text = Session("StxtDateSearch").ToString
            chkPending.Checked = Session("SchkPending")
            AssignParamWHID(Session("SchkWHID").ToString)
        End If
    End Sub

#End Region

#Region " Web Control "
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        lblErrorMsg.Text = ""
        Try
            If Not IsPostBack Then
                GetParamURL()
                LoadCboWH()
                CheckedAllCboWH()
                txtDateSearch.Text = Today.ToString("dd MMM yyyy")
                If _ParamProductID <> "" Then
                    ddlField.SelectedValue = "ProductID"
                    txtSearch.Text = _ParamProductID 'ถ้าเป็นการส่งค่ามาจากหน้า Check Stock
                Else
                    LoadSession() 'ถ้าก่อนหน้านี้เคย Search ไว้แล้วให้ Load ค่ามา ให้เหมือนเดิม
                End If
                BindingDetail()
            End If
        Catch ex As Exception
            Throw ex
        End Try
    End Sub
#End Region
#Region " Button "
    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnFind.Click
        Try
            BindingDetail()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    Protected Sub btnNext_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnNext.Click
        Dim _date As Date
        If Date.TryParse(txtDateSearch.Text, _date) Then
            txtDateSearch.Text = _date.AddDays(1).ToString("dd MMM yyyy")
        End If
        BindingDetail()
    End Sub
    Protected Sub btnPrev_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnPrev.Click
        Dim _date As Date
        If Date.TryParse(txtDateSearch.Text, _date) Then
            txtDateSearch.Text = _date.AddDays(-1).ToString("dd MMM yyyy")
        End If
        BindingDetail()
    End Sub
#End Region


     
    
End Class