Imports System.Data
Imports PurchaseLocalData
Imports PurchaseLocalStock
Imports System.Data.SqlClient

Partial Public Class StoreEntry
    Inherits System.Web.UI.Page
    Dim dtSource As New DataTable
    Dim drSourceDetail() As DataRow
    Dim dtLocationInRepeater As DataTable
    Dim RunningNo As Int64 = 0
    Dim DocNo As String = ""
    Dim LotID_WHID As String = ""
    Dim RowCSS As String = ""
    Dim oWHLocation As clsWHLocation
    Dim dtLocationInUse As DataTable 'Location ที่มีของอยู่ หรือมีเคยวางของไว้แล้ว
#Region " Binding Head "

#End Region

#Region " Stock DataGrid "
    Private Sub BindingDetail()
        Dim oS As New clsStore(DBConnection.connection, DBConnection.GetCompanyID(DBConnection.poCompany))
        If HDocID.Value = "" Or HCluster.Value = "" Or HMode.Value = "" Then
            Exit Sub
        End If
        Dim clsUser As New clsUser(DBConnection.connection)
        Dim dtUser As DataTable = clsUser.GetUser
        With ddlReceiveBy
            .DataSource = dtUser
            .DataTextField = "UserName"
            .DataValueField = "UserName"
            .DataBind()
            If Session("UserName") IsNot Nothing Then
                Dim drExist() As DataRow = dtUser.Select("UserName = '" & Session("UserName").ToString & "'") 'New DataView(dtUser, , "", DataViewRowState.CurrentRows)
                If drExist.Length > 0 Then
                    .SelectedValue = Session("UserName")
                End If
            End If
        End With
        dtSource = oS.GetByDocID(HDocID.Value, HCluster.Value)
        Dim dtHead As New DataTable, drExistReceiveBy() As DataRow
        If dtSource.Rows.Count > 0 Then
            With dtSource.Rows(0)
                litDocNo.Text = .Item("DocLink").ToString
                litDocDate.Text = .Item("DocDate").ToString
                drExistReceiveBy = dtSource.Select("ReceiveBy <> ''", "", DataViewRowState.CurrentRows) 'เพราะบางที Row แรก ของ DataTable 'dtSource' อาจไม่มีชื่อ
                If drExistReceiveBy.Length > 0 Then
                    ddlReceiveBy.SelectedValue = drExistReceiveBy(0)("ReceiveBy").ToString
                End If
            End With
            oWHLocation = New clsWHLocation(DBConnection.connection)
            dtHead = clsWebUtility.DistinctDT(dtSource, "ProductID", "ProductNameShow", "WHID", "LotID", "WHQty", "Unit", "ItemNo")
            GetdtLocationInUse()


        End If
        rptStoreDetail.DataSource = dtHead
        rptStoreDetail.DataBind()
    End Sub

    Private Sub rptStore_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.RepeaterItemEventArgs) Handles rptStoreDetail.ItemDataBound
        If e.Item.ItemType = ListItemType.Item Or e.Item.ItemType = ListItemType.AlternatingItem Then
            Dim litNO As Literal = e.Item.FindControl("litNo")
            Dim litProductNameShow As Literal = e.Item.FindControl("litProductNameShow")
            Dim litProductID As Literal = e.Item.FindControl("litProductID")
            Dim litWHID As Literal = e.Item.FindControl("litWHID")
            Dim litLotID As Literal = e.Item.FindControl("litLotID")
            Dim litUnit As Literal = e.Item.FindControl("litUnit")
            Dim litWHQty As Literal = e.Item.FindControl("litWHQty")
            Dim HItemNo As HiddenField = e.Item.FindControl("HItemNo")

            Dim ProductID As String = e.Item.DataItem("ProductID")
            Dim ProductNameShow As String = e.Item.DataItem("ProductNameShow").ToString
            Dim WHID As String = e.Item.DataItem("WHID")
            Dim LotID As String = e.Item.DataItem("LotID")
            Dim WHQty As String = e.Item.DataItem("WHQty")
            Dim Unit As String = e.Item.DataItem("Unit")
            Dim ItemNo As String = e.Item.DataItem("ItemNo")
            Dim DefaultLocationID As String = "", LocationQuantity As String = "", Note As String = ""

            litNO.Text = e.Item.ItemIndex + 1
            litProductNameShow.Text = clsWebUtility.GenProductLink(ProductID, ProductNameShow, "")
            litProductID.Text = ProductID
            litWHID.Text = WHID
            litLotID.Text = LotID
            litWHQty.Text = WHQty
            litUnit.Text = Unit
            HItemNo.Value = ItemNo

            drSourceDetail = dtSource.Select("ProductID = '" & ProductID & "' AND WHID = '" & WHID & "' AND LotID = " & LotID, "WHQty DESC", DataViewRowState.CurrentRows)
            dtLocationInRepeater = oWHLocation.GetWHLocationByWHID(WHID)
            For i As Integer = 1 To 5
                DefaultLocationID = "" : LocationQuantity = "" : Note = ""
                Dim ddlLocation As DropDownList = e.Item.FindControl("ddlLocationID" & i)
                Dim txtQuantity As TextBox = e.Item.FindControl("txtQuantity" & i)
                Dim txtNote As TextBox = e.Item.FindControl("txtNote" & i)
                If i <= drSourceDetail.Length And drSourceDetail.Length > 0 Then
                    DefaultLocationID = drSourceDetail(i - 1)("LocationID").ToString
                    LocationQuantity = drSourceDetail(i - 1)("LocationQty").ToString
                    Note = drSourceDetail(i - 1)("Note").ToString
                End If
                If i = 1 And HMode.Value = "add" Then
                    LocationQuantity = WHQty
                End If
                txtQuantity.Text = LocationQuantity
                txtNote.Text = Note
                'DefaultLocationID คือ ค่าที่เอามาแสดงในMode Edit ถ้าก่อนหน้านี้มีการใส่ Location อยู่แล้ว
                LoadDDLInRepeater(ddlLocation, dtLocationInRepeater, "LocationID", "LocationID", DefaultLocationID)
                'ตัวคัดกรอง Location ถ้าเคยมีการรับของ Lot
                'HilightLoc(ddlLocation, LotID, WHID)
                HilightLoc(ddlLocation, ProductID, WHID)
            Next

        End If
    End Sub

    Private Sub LoadDDLInRepeater(ByVal ddlLocationID As DropDownList, ByVal dtSourceLocation As DataTable, ByVal DataValue As String, ByVal DataText As String, Optional ByVal DefaultSelect As String = "")
        With ddlLocationID
            .DataSource = dtSourceLocation
            .DataTextField = DataText
            .DataValueField = DataValue
            .DataBind()
            If DefaultSelect <> "" Then 'ต้อง Check ก่อนว่าค่าที่จะ Select มีใน Datasource หรือไม่ ไม่อย่างนั้นจะเกิด Error
                Dim drCheck() As DataRow = dtSourceLocation.Select(DataValue & "='" & DefaultSelect & "'")
                If drCheck.Length > 0 Then
                    .SelectedValue = DefaultSelect
                End If
            End If

        End With

    End Sub
#End Region

#Region " Utility "
    Private Sub GetParam()
        ' If Request("StoreID") IsNot Nothing Then : HStoreID.Value = Request("StoreID") : Else : HStoreID.Value = 0 : End If
        If Request("DocID") IsNot Nothing Then : HDocID.Value = Request("DocID") : Else : HDocID.Value = 0 : End If
        If Request("Cluster") IsNot Nothing Then : HCluster.Value = Request("Cluster") : Else : HCluster.Value = 0 : End If
        If Request("Mode") IsNot Nothing Then : HMode.Value = Request("Mode") : Else : HMode.Value = 0 : End If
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

    Private Function GetDataFromUI() As DataTable
        Dim txtQuantity As TextBox, HItemNo As HiddenField
        Dim dtDetail As DataTable = clsStore.GetBlankShelfManagement
        Dim dr As DataRow
        For Each rptItems As RepeaterItem In rptStoreDetail.Items
            'DocID, Cluster, ItemNo, ProductID, LotID, WHID, LocationID, Quantity, N ote
            For i As Integer = 1 To 5
                HItemNo = DirectCast(rptItems.FindControl("HItemNo"), HiddenField)
                txtQuantity = DirectCast(rptItems.FindControl("txtQuantity" & i), TextBox)
                dr = dtDetail.NewRow
                dr("DocID") = HDocID.Value.Trim
                'dr("DocNo") = 
                dr("DocDate") = litDocDate.Text
                dr("Cluster") = HCluster.Value.Trim
                dr("ProductID") = DirectCast(rptItems.FindControl("litProductID"), Literal).Text
                dr("ProductNameShow") = DirectCast(rptItems.FindControl("litProductNameShow"), Literal).Text
                dr("Unit") = DirectCast(rptItems.FindControl("litUnit"), Literal).Text
                dr("LotID") = DirectCast(rptItems.FindControl("litLotID"), Literal).Text
                dr("ItemNo") = IIf(HItemNo.Value <> "", HItemNo.Value.Trim, 0)
                dr("WHID") = DirectCast(rptItems.FindControl("litWHID"), Literal).Text
                dr("WHQty") = DirectCast(rptItems.FindControl("litWHQty"), Literal).Text
                dr("LocationID") = DirectCast(rptItems.FindControl("ddlLocationID" & i), DropDownList).SelectedValue.Trim
                If txtQuantity.Text <> "" Then
                    dr("LocationQty") = txtQuantity.Text
                End If
                dr("Note") = DirectCast(rptItems.FindControl("txtNote" & i), TextBox).Text
                dtDetail.Rows.Add(dr)
            Next
        Next
        Return dtDetail
    End Function



#End Region

#Region " Web Control "
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        GetParam()
        lblErrorMsg.Text = ""
        If HMode.Value.Trim.ToLower = "add" Then
            btnSave.Visible = True
            btnSaveEdit.Visible = False
        ElseIf HMode.Value.Trim.ToLower = "edit" Then
            btnSaveEdit.Visible = True
            btnSave.Visible = False
        End If
        Try
            If Not IsPostBack Then
                BindingDetail()
            End If
        Catch ex As Exception
            Throw ex
        End Try
    End Sub
#End Region
#Region " Button "
    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnSave.Click, btnSaveEdit.Click
        Dim EditBy As String = Session("UserName").ToString
        Dim EditDate As DateTime = Today.Now
        Dim ReceiveBy As String = ddlReceiveBy.SelectedValue.Trim
        Dim dtDetail As DataTable = GetDataFromUI()
        If dtDetail.Rows.Count = 0 Then : Exit Sub : End If
        Dim Success As Boolean = False
        Dim conn As SqlConnection = DBConnection.connection
        conn.Open()
        Dim transaction As SqlTransaction = conn.BeginTransaction()
        Try
            Dim oS As New clsStore(conn, transaction, DBConnection.GetCompanyID(DBConnection.poCompany))

            If DirectCast(sender, Button).ID = "btnSaveEdit" Then
                oS.Delete(HDocID.Value.Trim, HCluster.Value.Trim)
                oS.DeleteDetail(HDocID.Value.Trim, HCluster.Value.Trim)
            End If

            ' Insert Head 
            oS.Insert(HDocID.Value.Trim, HCluster.Value.Trim, litDocDate.Text, False, EditBy, EditDate, ReceiveBy)
            ' Insert Detail
            With dtDetail
                For i As Integer = 0 To .Rows.Count - 1
                    If .Rows(i)("LocationQty").ToString.Trim = "" Then : Continue For : End If

                    oS.InsertStoreDetail(.Rows(i)("DocID"), .Rows(i)("Cluster"), _
                                               .Rows(i)("ItemNo"), _
                                               .Rows(i)("ProductID"), _
                                               .Rows(i)("LotID"), _
                                               .Rows(i)("WHID").ToString, _
                                               .Rows(i)("LocationID").ToString, _
                                               .Rows(i)("LocationQty"), _
                                               .Rows(i)("Note").ToString _
                                               )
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
    Private Sub GetdtLocationInUse()
        Dim Lots As String = ""
        Dim dtX As DataTable = New DataTable
        If dtSource.Rows.Count > 0 Then
            dtX = clsWebUtility.DistinctDT(dtSource, "LotID")
            For i As Integer = 0 To dtX.Rows.Count - 1
                Lots &= dtX(i)(0).ToString.Trim & ","
            Next
        End If
        If Lots <> "" Then
            Lots = Lots.Substring(0, Lots.Length - 1)
            Dim oP As New clsPurchaseLocal(DBConnection.connection)
            dtLocationInUse = oP.GetLotLocationBySameProduct(Lots)
        End If
    End Sub

    'Private Sub HilightLoc(ByRef ddlLocation As DropDownList, ByVal LotID As String, ByVal WHID As String)
    '    Dim Seleted As Boolean = False ' 1 ddl selected ได้ 1 ครั้ง  ดังนั้น ถ้าใน รายการนี้มี2->n เราเลือกแค่ตัวแรกให้ตัวเดียว
    '    If dtLocationInUse.Rows.Count > 0 Then
    '        For Each it As ListItem In ddlLocation.Items
    '            Dim drX As DataRow() = dtLocationInUse.Select( _
    '                                                         "  LotID = " & LotID & _
    '                                                         "  AND WHID = '" & WHID & "'" & _
    '                                                         "  AND LocationID = '" & it.Value & "'" _
    '                                                          )
    '            If drX.Length > 0 Then
    '                If Seleted = False And HMode.Value = "add" Then
    '                    it.Selected = True
    '                    Seleted = True
    '                End If
    '                it.Attributes.Add("style", "background-color:#47F9D5;")
    '            End If
    '        Next
    '    End If

    'End Sub
    Private Sub HilightLoc(ByRef ddlLocation As DropDownList, ByVal ProductID As String, ByVal WHID As String)
        Dim Seleted As Boolean = False ' 1 ddl selected ได้ 1 ครั้ง  ดังนั้น ถ้าใน รายการนี้มี2->n เราเลือกแค่ตัวแรกให้ตัวเดียว
        If dtLocationInUse.Rows.Count > 0 Then
            For Each it As ListItem In ddlLocation.Items
                Dim drX As DataRow() = dtLocationInUse.Select( _
                                                             "  ProductID = '" & ProductID & "'" & _
                                                             "  AND WHID = '" & WHID & "'" & _
                                                             "  AND LocationID = '" & it.Value & "'" _
                                                              )
                If drX.Length > 0 Then
                    If Seleted = False And HMode.Value = "add" Then
                        it.Selected = True
                        Seleted = True
                    End If
                    it.Attributes.Add("style", "background-color:#47F9D5;")
                End If
            Next
        End If

    End Sub

    Private Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Response.Redirect("StoreView.aspx?DocID=" & HDocID.Value.Trim & "&Cluster=" & HCluster.Value.Trim)
    End Sub
End Class