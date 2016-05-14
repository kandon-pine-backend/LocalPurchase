Imports System.Data
Imports PurchaseLocalData
Imports PurchaseLocalStock
Imports System.Data.SqlClient

Partial Public Class StockTransferView
    Inherits System.Web.UI.Page
    Dim dtSource As New DataTable
    Dim drSourceDetail As DataRow
    Dim dtLocationInRepeater As DataTable
    Dim ItemNo As Int64 = 0
    Dim DocNo As String = ""
    Dim LotID_WHID As String = ""
    Dim RowCSS As String = ""
    Dim oWHLocation As clsWHLocation
    Dim DefaultRows As Int16 = 15
    Dim RowIndex As Int16 = 0

    Dim btTextPost As String = "Post Request"
    Dim btTextPostDel As String = "Delete Request"

    Private Enum UpdateStockAction
        Insert = 1
        Update = 2
        Delete = 3
    End Enum

#Region " Web Control "
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        GetParam()
        lblErrorMsg.Text = ""
        Try
            If Not IsPostBack Then
                If HTransferID.Value <> "" Then
                    BindingHead()
                    BindingDetail()
                End If
            End If
        Catch ex As Exception
            Throw ex
        End Try


    End Sub


#End Region

#Region " Binding Head "
    Private Sub BindingHead()
        Dim oCompany As New clsCompany(DBConnection.connectionEnt)

        Dim dtHead As New DataTable
        Dim oTransfer As New clsTransfer(DBConnection.connectionEnt)
        dtHead = oTransfer.GetTransfer(HTransferID.Value)
        If dtHead.Rows.Count = 1 Then
            With dtHead.Rows(0)
                litFromTransferDate.Text = CDate(.Item("FromTransferDate")).ToString("dd MMM yyyy")
                litFromCompany.Text = oCompany.GetCompanyNameByCompanyID(.Item("FromCompanyID").ToString.Trim)
                HFromCompanyID.Value = .Item("FromCompanyID").ToString
                litFromWHID.Text = .Item("FromWHID").ToString
                HFromStation.Value = .Item("FromStation").ToString
                HFromWHID.Value = .Item("FromWHID").ToString
                litToCompany.Text = oCompany.GetCompanyNameByCompanyID(.Item("ToCompanyID").ToString.Trim)
                HToCompanyID.Value = .Item("ToCompanyID").ToString
                litFromUserName.Text = .Item("FromUserName").ToString
                '------------ Panel ฝั่ง To -----------------------------
                If .Item("ToTransferDate") IsNot DBNull.Value Then : litToTransferDate.Text = CDate(.Item("ToTransferDate")).ToString("dd MMM yyyy") : End If
                '--------   -------------------------------------------------------
                If .Item("ToWHID").ToString <> "" Then : litToWHID.Text = .Item("ToWHID").ToString : HToWHID.Value = .Item("ToWHID").ToString : HToStation.Value = .Item("ToStation").ToString : End If
                '---------------------------------------------------------------
                If .Item("ToUserName") IsNot DBNull.Value Then
                    litToUserName.Text = .Item("ToUserName").ToString
                End If

                ShowPostButton(oCompany, oTransfer)
                '------------END Panel ฝั่ง To -----------------------------
                ShowButton(.Item("FromUpdateStock"), .Item("ToUpdateStock"))
            End With
        End If
    End Sub

    Private Sub ShowPostButton(ByVal oCompany As Object, ByVal oTransfer As Object)
        btPostToRequest.Text = btTextPost
        btPostToRequest.Attributes.Add("class", "ACTION_BUTTON_MID")
        btPostToRequest.Visible = False
        '

        Dim dtJobDetail As DataTable = New DataTable, _FStation As String = HFromStation.Value.Trim, _TStation As String = HToStation.Value.Trim
        Dim _JobID As Integer = 0, _StationID As String = "", _DestinationID As String = ""
        ' HFromCompanyID.Value คือ CompanyID ของ App นี้ (ต้นทาง)
        dtJobDetail = oTransfer.GetJobDetail( _
                                HTransferID.Value, _
                                HFromCompanyID.Value _
                                )
        If dtJobDetail.Rows.Count = 1 Then
            With dtJobDetail.Rows(0)
                _JobID = .Item("JobID").ToString
                _StationID = .Item("StationID").ToString
                _DestinationID = .Item("DestinationID").ToString
            End With
            litRequestID.Text = clsWebUtility.GetRequestLink(_JobID, _JobID)
        End If

        If _FStation = "" Or _TStation = "" Then : Exit Sub : End If

        If _JobID = 0 Then 'ถ้ายังไม่ Add Request
            If _FStation <> _TStation Then 'ถ้าคนละ  Station  
                btPostToRequest.Visible = True
            End If
        Else 'มีRequestแล้ว 
            'ให้มาเช็คว่ามีการแก้ From To Station หรือเปล่า ถ้ามี ให้แสดงปุ่ม Postอีกครั้ง
            If _StationID <> _FStation Or _DestinationID <> _TStation Then
                btPostToRequest.Visible = True
            End If
            'แต่ถ้ามีการแก้ไข แล้ว ทำให้ From To เป็น Station เดียวกัน ก็ให้แสดงปุ่ม Post เป็นปุ่ม ลบ Request เลย
            If _FStation = _TStation Then
                btPostToRequest.Text = btTextPostDel
                btPostToRequest.Attributes.Remove("class")
                btPostToRequest.Attributes.Add("class", "ACTION_BUTTON_Orange")
                btPostToRequest.Visible = True
            End If
        End If

    End Sub
    Private Sub ShowButton(ByVal FromUpdateStock As Object, ByVal ToUpdateStock As Object)
        Dim _FS As Boolean = False, _TS As Boolean = False
        If FromUpdateStock IsNot DBNull.Value Then
            _FS = CBool(FromUpdateStock)
        End If
        If ToUpdateStock IsNot DBNull.Value Then
            _TS = CBool(ToUpdateStock)
        End If

        btDelete.Visible = ShowButtonByStatus(_FS, _TS, "CanDel")
        btDelete.Attributes.Add("onclick", "if(!confirm('Are you sure you want to delete ?')) return false;")

        btEditFrom.Visible = ShowButtonByStatus(_FS, _TS, "CanEditFrom")
        btUpdateStockFrom.Visible = ShowButtonByStatus(_FS, _TS, "CanUpdateFrom")
        btUpdateStockFrom.Attributes.Add("onclick", "if(!confirm('Are you sure that you want to update stock ?')) return false;")
        btRollbackFrom.Visible = ShowButtonByStatus(_FS, _TS, "CanRollbackFrom")
        btRollbackFrom.Attributes.Add("onclick", "if(!confirm('Are you sure that you want to rollback data ?')) return false;")

        btEditTO.Visible = ShowButtonByStatus(_FS, _TS, "CanEditTo")
        btUpdateStockTo.Visible = ShowButtonByStatus(_FS, _TS, "CanUpdateTo")
        btUpdateStockTo.Attributes.Add("onclick", "if(!confirm('Are you sure that you want to update stock ?')) return false;")
        btRollbackTo.Visible = ShowButtonByStatus(_FS, _TS, "CanRollbackTo")
        btRollbackTo.Attributes.Add("onclick", "if(!confirm('Are you sure that you want to rollback data ?')) return false;")

        ' Show ปุ่ม โดยดูว่า ต่าง Station กันหรือเปล่า ถ้าต่างจึงจะ Show ปุ่ม 
        ' และดุว่ามีการ Post ไปแล้วหรือยัง


    End Sub

    Private Function ShowButtonByStatus(ByVal _FS As Boolean, ByVal _TS As Boolean, ByVal Cluster As String) As Boolean
        Dim output As Boolean = False
        Select Case Cluster
            Case "CanDel"
                If _FS = False And _TS = False Then 'ยังไม่ UpdateSTock ทั้งคู่
                    output = True 'แสดงปุ่ม ลบ เพราะว่ามันยังสามารถลบทิ้งได้
                End If
            Case "CanEditFrom"
                If _FS = False And _TS = False Then
                    output = True
                End If
            Case "CanUpdateFrom"
                If _FS = False And _TS = False Then
                    output = True
                End If
            Case "CanRollbackFrom"
                If _FS = True And _TS = False Then
                    output = True
                End If
            Case "CanEditTo"
                If _FS = True And _TS = False Then
                    output = True
                End If
            Case "CanUpdateTo"
                If _FS = True And _TS = False Then
                    output = True
                End If
            Case "CanRollbackTo"
                If _FS = True And _TS = True Then
                    output = True
                End If
        End Select
        Return output
    End Function

#End Region

#Region " Stock DataGrid "
    Private Sub BindingDetail()
        If HTransferID.Value <> "" Then
            Dim oTransfer As New clsTransfer(DBConnection.connectionEnt)
            dtSource = oTransfer.GetTransferDetail(HTransferID.Value)
            If dtSource.Rows.Count >= DefaultRows Then 'ถ้าข้อมูลเกิน ที่กำหนด ให้ แสดงข้อมูลตามที่เกิน แล้วบวกอีก 5 แถวไว้ให้คีย์เพิ่ม
                DefaultRows = (dtSource.Rows.Count + 5)
            End If
        End If
        ' ------------- Assign Data To Grid --------------------------
        Dim Source As New ArrayList
        For i As Integer = 1 To DefaultRows
            Source.Add(i)
        Next
        rptTransferDetail.DataSource = Source
        rptTransferDetail.DataBind()
        ' ------------------------------------------------------------
    End Sub

    Private Sub rptTransferDetail_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.RepeaterItemEventArgs) Handles rptTransferDetail.ItemDataBound
        If e.Item.ItemType = ListItemType.Item Or e.Item.ItemType = ListItemType.AlternatingItem Then
            Dim litNO As Literal = e.Item.FindControl("litNo")
            Dim litFromProductName As Literal = e.Item.FindControl("litFromProductName")
            Dim litFromProductID As Literal = e.Item.FindControl("litFromProductID")
            Dim litFromLotID As Literal = e.Item.FindControl("litFromLotID")
            Dim litToLotID As Literal = e.Item.FindControl("litToLotID")
            Dim litFromLotSupplier As Literal = e.Item.FindControl("litFromLotSupplier")
            Dim litFromQuantity As Literal = e.Item.FindControl("litFromQuantity")
            Dim litFromUnit As Literal = e.Item.FindControl("litFromUnit")
            Dim HFromProductID As HiddenField = e.Item.FindControl("HFromProductID")
            Dim HFromProductName As HiddenField = e.Item.FindControl("HFromProductName")
            Dim HFromLotID As HiddenField = e.Item.FindControl("HFromLotID")
            Dim HFromQuantity As HiddenField = e.Item.FindControl("HFromQuantity")
            Dim HToLotID As HiddenField = e.Item.FindControl("HToLotID")
            Dim HItemNo As HiddenField = e.Item.FindControl("HItemNo")

            litNO.Text = e.Item.ItemIndex + 1
            litFromProductID.Text = "&nbsp;"
            litFromProductName.Text = "&nbsp;"
            litFromLotID.Text = "&nbsp;"
            litToLotID.Text = "&nbsp;"
            litFromLotSupplier.Text = "&nbsp;"
            litFromQuantity.Text = "&nbsp;"
            litFromUnit.Text = "&nbsp;"
            HFromProductID.Value = ""
            HFromProductName.Value = "&nbsp;"
            HFromLotID.Value = "0"
            HToLotID.Value = "0"
            HFromQuantity.Value = "0"
            HItemNo.Value = "0"
            If e.Item.ItemIndex <= (dtSource.Rows.Count - 1) And dtSource.Rows.Count > 0 Then
                drSourceDetail = dtSource.Rows(e.Item.ItemIndex)
                litFromProductID.Text = clsWebUtility.blankHTML(drSourceDetail("FromProductID").ToString)
                HFromProductID.Value = drSourceDetail("FromProductID").ToString
                litFromProductName.Text = clsWebUtility.blankHTML(drSourceDetail("FromProductName").ToString)
                HFromProductName.Value = drSourceDetail("FromProductName").ToString
                litFromLotID.Text = clsWebUtility.blankHTML(drSourceDetail("FromLotID").ToString)
                HFromLotID.Value = drSourceDetail("FromLotID").ToString
                If drSourceDetail("ToLotID").ToString <> "0" Then litToLotID.Text = drSourceDetail("ToLotID").ToString
                HToLotID.Value = drSourceDetail("ToLotID").ToString
                litFromLotSupplier.Text = clsWebUtility.blankHTML(drSourceDetail("FromLotSupplier").ToString)
                litFromQuantity.Text = clsWebUtility.blankHTML(drSourceDetail("FromQuantity").ToString)
                HFromQuantity.Value = drSourceDetail("FromQuantity").ToString
                litFromUnit.Text = clsWebUtility.blankHTML(drSourceDetail("FromUnit").ToString)
                HItemNo.Value = drSourceDetail("ItemNo")
            End If
        End If
    End Sub

#End Region

#Region " Utility "
    Private Sub GetParam()
        If Request("TransferID") IsNot Nothing Then : HTransferID.Value = Request("TransferID") : Else : HTransferID.Value = "" : End If
        'If Request("ModeView") IsNot Nothing Then : HModeView.Value = Request("ModeView") : Else : HModeView.Value = "" : End If
    End Sub

    Private Sub ReloadPage()
        Dim url As String = Request.Url.AbsoluteUri
        Response.Redirect(url)
    End Sub
    Private Sub ShowMessage(ByVal Msg As String)
        ClientScript.RegisterClientScriptBlock(Me.GetType(), "ShowOverQty", "alert('" & Msg.Replace("'", "").Replace("+", "").Replace("-", "") & "');", True)
    End Sub
#End Region


#Region " Button "
    Private Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnList.Click
        Response.Redirect("StockTransferList.aspx")
    End Sub
    Protected Sub btnAdd_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnAdd.Click
        Response.Redirect("StockTransferEntry.aspx")
    End Sub
    Protected Sub btEditFrom_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btEditFrom.Click
        Response.Redirect("StockTransferEntry.aspx?transferid=" & HTransferID.Value)
    End Sub
    Private Sub btEditTO_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btEditTO.Click
        Response.Redirect("StockTransferEntry.aspx?transferid=" & HTransferID.Value)
    End Sub


#Region " From "
    Protected Sub btUpdateStockFrom_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btUpdateStockFrom.Click
        Dim connFrom As SqlConnection, ConnEnt As SqlConnection
        connFrom = DBConnection.GetConnByCompanyID(HFromCompanyID.Value)
        ConnEnt = DBConnection.connectionEnt

        Dim Success As Boolean = False
        Dim clsT As New clsTransfer(ConnEnt)
        Dim clsP As New clsPurchaseLocal(connFrom)

        Dim dtLotWH_Update As New DataTable, dtStockCards As New DataTable
        dtStockCards = clsP.GetBlankStockCards
        dtLotWH_Update = clsP.GetBlankLotWarehouse
        Dim _valifyData As String() = ValidateUpdateStockFrom(connFrom, HFromWHID.Value, dtLotWH_Update, dtStockCards)

        If _valifyData(0) = "1" Then
            connFrom.Open()
            Dim transFrom As SqlTransaction = connFrom.BeginTransaction()
            Dim transEnt As SqlTransaction = Nothing
            Try
                clsP = New clsPurchaseLocal(connFrom, transFrom)
                'UPDATE  Lot & LotWarehouse
                For i As Integer = 0 To dtLotWH_Update.Rows.Count - 1
                    With dtLotWH_Update.Rows(i)
                        clsP.UpdateLotAmountInStock(.Item("LotID"), .Item("Quantity"), "-") ' ไม่ว่าจะ Update -  หรือ Del Record ก็ต้องไป - ที่ AmountInstock ด้วย
                        clsP.UpdateLotWareHouse(.Item("LotID"), .Item("WHID"), .Item("Quantity"), "-")
                    End With
                Next
                'INSERT STOCKCARDS
                StockCardsExcute(clsP, dtStockCards, UpdateStockAction.Insert)
                '----------- Update  transfer Status -----------
                ConnEnt.Open()
                transEnt = ConnEnt.BeginTransaction()
                Dim oTransfer As New clsTransfer(ConnEnt, transEnt)
                oTransfer.UpdateUpdateStockFrom(HTransferID.Value, True)
                '---------------------------------------------
                transFrom.Commit()
                transEnt.Commit()

                Success = True
            Catch ex As Exception
                If connFrom.State = ConnectionState.Open Then transFrom.Rollback()
                If ConnEnt.State = ConnectionState.Open Then transEnt.Rollback()
                Throw ex
            Finally
                If connFrom.State = ConnectionState.Open Then connFrom.Close()
                If ConnEnt.State = ConnectionState.Open Then ConnEnt.Close()
            End Try
        Else
            ShowMessage(_valifyData(1))
        End If
        If Success = True Then
            ReloadPage()
        End If
    End Sub
    Private Sub btRollbackFrom_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btRollbackFrom.Click
        Dim connFrom As SqlConnection, ConnEnt As SqlConnection
        connFrom = DBConnection.GetConnByCompanyID(HFromCompanyID.Value)
        ConnEnt = DBConnection.connectionEnt

        ' ถ้าจะ Rollback ถ้ามีการ จัด Shelf ไปแล้วห้าม Rollback
        Dim oS As New clsStore(connFrom, DBConnection.GetCompanyID(HFromCompanyID.Value))
        Dim dtStore As New DataTable
        dtStore = oS.GetByDocID(HTransferID.Value, "3F")
        If dtStore.Rows.Count > 0 Then
            If dtStore.Rows(0)("LocationID") IsNot DBNull.Value Then
                Dim _page As String = "window.open('StoreRedirect.aspx?DocID=" & HTransferID.Value & "&Cluster=3F'," & _
                                     "'popup_window'," & _
                                     "'');"
                ClientScript.RegisterStartupScript(Me.GetType(), "script", _page, True)
                Exit Sub
            End If
        End If
        ' -------------------------------------------


        Dim Success As Boolean = False
        Dim clsT As New clsTransfer(ConnEnt)
        Dim clsP As New clsPurchaseLocal(connFrom)
        Dim dtStockCards As New DataTable
        Dim dtLotWH_Update As New DataTable
        dtStockCards = clsP.GetBlankStockCards
        dtLotWH_Update = clsP.GetBlankLotWarehouse
        Dim _valifyData As String() = ValidateRollbackFrom(connFrom, HFromWHID.Value, dtLotWH_Update, dtStockCards)
        If _valifyData(0) = "1" Then
            connFrom.Open()
            Dim transFrom As SqlTransaction = connFrom.BeginTransaction()
            Dim transEnt As SqlTransaction = Nothing
            Try
                clsP = New clsPurchaseLocal(connFrom, transFrom)
                'update Lot & LotWarehouse
                For i As Integer = 0 To dtLotWH_Update.Rows.Count - 1
                    With dtLotWH_Update.Rows(i)
                        clsP.UpdateLotAmountInStock(.Item("LotID"), .Item("Quantity"), "+")
                        clsP.UpdateLotWareHouse(.Item("LotID"), .Item("WHID"), .Item("Quantity"), "+")
                    End With
                Next
                'Delete STOCKCARDS
                StockCardsExcute(clsP, dtStockCards, UpdateStockAction.Delete)
                '----------- Update  transfer Status -----------
                ConnEnt.Open()
                transEnt = ConnEnt.BeginTransaction()
                Dim oTransfer As New clsTransfer(ConnEnt, transEnt)
                oTransfer.UpdateUpdateStockFrom(HTransferID.Value, False)
                '---------------------------------------------
                transFrom.Commit()
                transEnt.Commit()

                Success = True
            Catch ex As Exception
                If connFrom.State = ConnectionState.Open Then transFrom.Rollback()
                If ConnEnt.State = ConnectionState.Open Then transEnt.Rollback()
                Throw ex
            Finally
                If connFrom.State = ConnectionState.Open Then connFrom.Close()
                If ConnEnt.State = ConnectionState.Open Then ConnEnt.Close()
            End Try
        Else
            ShowMessage(_valifyData(1))
        End If
        If Success = True Then
            ReloadPage()
        End If
    End Sub
#End Region

#Region "  To "
    Protected Sub btPostToRequest_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btPostToRequest.Click

        Dim clsCompany As New clsCompany(DBConnection.connectionEnt)
        Dim svc As New DeliveryJobServices.DeliveryJobService
        Dim retValue(1) As String
        If btPostToRequest.Text = btTextPost Then 'ถ้าเป้นการ Post หรือ เป็นการ POst ซ้ำ
            retValue = svc.PostTransferLocal(HFromCompanyID.Value, HTransferID.Value)
        ElseIf btPostToRequest.Text = btTextPostDel Then ' ถ้าเป็นการ ลบการ Post
            If svc.DeleteTransfer(HFromCompanyID.Value, 15, HTransferID.Value) Then
                retValue(0) = "1"
            Else
                retValue(0) = "0"
                retValue(1) = "Can not delete request."
            End If
        End If

        If retValue(0) = "1" Then : ReloadPage() : Else : lblErrorMsg.Text = retValue(1) : End If

    End Sub
    Private Sub btUpdateStockTo_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btUpdateStockTo.Click
        If ValidateCtrlTo() = False Then : ShowMessage("Please fill out form.") : Exit Sub : End If

        Dim connFrom As SqlConnection, connTo As SqlConnection, ConnEnt As SqlConnection
        connFrom = DBConnection.GetConnByCompanyID(HFromCompanyID.Value)
        connTo = DBConnection.GetConnByCompanyID(HToCompanyID.Value)
        ConnEnt = DBConnection.connectionEnt

        Dim Success As Boolean = False
        Dim clsT As New clsTransfer(ConnEnt)
        Dim clsP As New clsPurchaseLocal(connTo)
        Dim dtLot_Update As DataTable, dtLot_Insert As New DataTable, dtLotWH_Update As New DataTable, dtLotWH_Insert As New DataTable, dtStockCards As New DataTable, dtTranferDetailToLotID As New DataTable
        dtLot_Update = clsP.GetBlankLot
        dtLot_Insert = clsP.GetBlankLot
        dtLotWH_Update = clsP.GetBlankLotWarehouse
        dtLotWH_Insert = clsP.GetBlankLotWarehouse
        dtStockCards = clsP.GetBlankStockCards
        dtTranferDetailToLotID = clsT.GetBlankDetailDT

        Dim _valifyData As String()
        If HFromCompanyID.Value = HToCompanyID.Value Then
            _valifyData = ValidateUpdateStockToSameDB(connTo, HToWHID.Value, dtLot_Update, dtLotWH_Insert, dtLotWH_Update, dtStockCards, dtTranferDetailToLotID)
        Else
            _valifyData = ValidateUpdateStockTo(connFrom, connTo, HToWHID.Value, dtStockCards, dtLot_Insert, dtLotWH_Insert, dtTranferDetailToLotID)
        End If

        If _valifyData(0) = "1" Then
            connTo.Open()

            Dim transTo As SqlTransaction = connTo.BeginTransaction()
            Dim transEnt As SqlTransaction = Nothing
            Try
                clsP = New clsPurchaseLocal(connTo, transTo)
                'UPDATE Lot 
                For i As Integer = 0 To dtLot_Update.Rows.Count - 1
                    With dtLot_Update.Rows(i)
                        clsP.UpdateLotAmountInStock(.Item("LotID"), .Item("AmountInStock"), "+")
                    End With
                Next
                'INSERT Lot 
                LotExcute(clsP, dtLot_Insert, UpdateStockAction.Insert)

                'UPDATE LotWarehouse 
                For i As Integer = 0 To dtLotWH_Update.Rows.Count - 1
                    With dtLotWH_Update.Rows(i)
                        clsP.UpdateLotWareHouse(.Item("LotID"), .Item("WHID"), .Item("Quantity"), "+")
                    End With
                Next
                'Insert  LotWarehouse
                For i As Integer = 0 To dtLotWH_Insert.Rows.Count - 1
                    With dtLotWH_Insert.Rows(i)
                        clsP.InsertLotWareHouse(.Item("LotID"), .Item("WHID"), .Item("Quantity"))
                    End With
                Next

                'INSERT STOCKCARDS
                StockCardsExcute(clsP, dtStockCards, UpdateStockAction.Insert)

                '----------- Update ToLotID  & transfer Status -----------
                ConnEnt.Open()
                transEnt = ConnEnt.BeginTransaction()
                Dim oTransfer As New clsTransfer(ConnEnt, transEnt)
                For i As Integer = 0 To dtTranferDetailToLotID.Rows.Count - 1
                    With dtTranferDetailToLotID.Rows(i)
                        oTransfer.UpdateToLotID(HTransferID.Value, .Item("ItemNo"), .Item("ToLotID"))
                    End With
                Next
                oTransfer.UpdateUpdateStockTo(HTransferID.Value, True)
                '---------------------------------------------
                transTo.Commit()
                transEnt.Commit()
                Success = True
            Catch ex As Exception
                If connTo.State = ConnectionState.Open Then transTo.Rollback()
                If ConnEnt.State = ConnectionState.Open Then transEnt.Rollback()
                Throw ex
            Finally
                If connTo.State = ConnectionState.Open Then connTo.Close()
                If ConnEnt.State = ConnectionState.Open Then ConnEnt.Close()
            End Try
        Else
            ShowMessage(_valifyData(1))
        End If
        If Success = True Then
            ReloadPage()
        End If
    End Sub
    Private Sub btRollbackTo_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btRollbackTo.Click
        Dim connTo As SqlConnection, ConnEnt As SqlConnection
        connTo = DBConnection.GetConnByCompanyID(HToCompanyID.Value)
        ConnEnt = DBConnection.connectionEnt


        '-- ถ้าจะ Rollback ถ้ามีการ จัด Shelf ไปแล้วห้าม Rollback
        ' **** ถ้าจะ rollback ปลายทาง ต้อง ใช้ Connection ของ db ปลายทาง connTo
        Dim oS As New clsStore(connTo, DBConnection.GetCompanyID(HToCompanyID.Value))
        Dim dtStore As New DataTable
        dtStore = oS.GetByDocID(HTransferID.Value, "2F")
        If dtStore.Rows.Count > 0 Then
            If dtStore.Rows(0)("LocationID") IsNot DBNull.Value Then
                Dim _page As String = "window.open('StoreRedirect.aspx?DocID=" & HTransferID.Value & "&Cluster=2F'," & _
                                     "'popup_window'," & _
                                     "'');"
                ClientScript.RegisterStartupScript(Me.GetType(), "script", _page, True)
                Exit Sub
            End If
        End If
        ' -------------------------------------------


        Dim Success As Boolean = False
        Dim clsP As New clsPurchaseLocal(connTo)
        Dim dtLot_Delete As DataTable, dtLot_Update As DataTable, dtLotWH_Update As DataTable, dtLotWH_Delete As New DataTable, dtStockCards As New DataTable
        dtLot_Delete = clsP.GetBlankLot
        dtLot_Update = clsP.GetBlankLot
        dtLotWH_Update = clsP.GetBlankLotWarehouse
        dtLotWH_Delete = clsP.GetBlankLotWarehouse
        dtStockCards = clsP.GetBlankStockCards

        Dim _valifyData As String()
        If HFromCompanyID.Value = HToCompanyID.Value Then
            _valifyData = ValidateRollbackToSameDB(connTo, HToWHID.Value, dtLot_Update, dtLotWH_Delete, dtLotWH_Update, dtStockCards)
        Else
            _valifyData = ValidateRollbackTo(connTo, HToWHID.Value, dtLot_Delete, dtLotWH_Delete, dtStockCards)
        End If

        If _valifyData(0) = "1" Then
            connTo.Open()
            Dim transTo As SqlTransaction = connTo.BeginTransaction()
            Dim transEnt As SqlTransaction = Nothing
            Try
                clsP = New clsPurchaseLocal(connTo, transTo) '
                'Update Lot  
                For i As Integer = 0 To dtLot_Update.Rows.Count - 1
                    With dtLot_Update.Rows(i)
                        clsP.UpdateLotAmountInStock(.Item("LotID"), .Item("Quantity"), "-")
                    End With
                Next

                'Delete Lot  
                For i As Integer = 0 To dtLot_Delete.Rows.Count - 1
                    With dtLot_Delete.Rows(i)
                        clsP.DeleteLotByID(.Item("LotID"))
                    End With
                Next

                'Update LotWarehouse
                For i As Integer = 0 To dtLotWH_Update.Rows.Count - 1
                    With dtLotWH_Update.Rows(i)
                        clsP.UpdateLotWareHouse(.Item("LotID"), .Item("WHID"), .Item("Quantity"), "-")
                    End With
                Next

                'Delete LotWarehouse
                For i As Integer = 0 To dtLotWH_Delete.Rows.Count - 1
                    With dtLotWH_Delete.Rows(i)
                        clsP.DeleteLotWareHouse(.Item("LotID"), .Item("WHID"))
                    End With
                Next

                'Delete STOCKCARDS 'ที่ต้องลบที่ละ LotID เพราะ ไม่มั่นใจว่า ถ้าลบโดย Where แค่  DocID จะพอใหม เพราะDocID อาจซ้ำกับระบบอื่นที่ใช่อยู่ก็ได้
                StockCardsExcute(clsP, dtStockCards, UpdateStockAction.Delete)

                '----------- Update ToLotID = 0  & transfer Status = false -----------
                ConnEnt.Open()
                transEnt = ConnEnt.BeginTransaction()
                Dim oTransfer As New clsTransfer(ConnEnt, transEnt)
                oTransfer.UpdateTo(HTransferID.Value, DateTime.MinValue, "", "", "", DateTime.MinValue)
                oTransfer.UpdateToLotID(HTransferID.Value, 0, 0) ' Update ให้ ToLotID ทุกตัวเป็น 0 ให้หมด
                oTransfer.UpdateUpdateStockTo(HTransferID.Value, False)

                transTo.Commit()
                transEnt.Commit()
                Success = True
            Catch ex As Exception
                If connTo.State = ConnectionState.Open Then transTo.Rollback()
                If ConnEnt.State = ConnectionState.Open Then transEnt.Rollback()
                Throw ex
            Finally
                If connTo.State = ConnectionState.Open Then connTo.Close()
                If ConnEnt.State = ConnectionState.Open Then ConnEnt.Close()
            End Try
        Else
            ShowMessage(_valifyData(1))
        End If
        If Success = True Then
            ReloadPage()
        End If
    End Sub
#End Region

#Region " Delete "
    Private Sub btDelete_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btDelete.Click
        Dim Success As Boolean = False
        Dim ConnEnt As SqlConnection
        ConnEnt = DBConnection.connectionEnt
        Try
            ConnEnt.Open()
            Dim oTransfer As New clsTransfer(ConnEnt)
            oTransfer.DelTransfer(HTransferID.Value)
            oTransfer.DelTransferDetail(HTransferID.Value)
            Success = True
        Catch ex As Exception
            Throw ex
        Finally
            If ConnEnt.State = ConnectionState.Open Then ConnEnt.Close()
        End Try
        If Success = True Then
            ReloadPage()
        End If
    End Sub
#End Region

#End Region



    Private Function ValidateCtrlTo() As Boolean
        If HToWHID.Value = "" Or litToTransferDate.Text = "" Or litToUserName.Text = "" Then
            Return False
        Else
            Return True
        End If
    End Function


    Private Function ValidateUpdateStockFrom(ByVal connFrom As SqlConnection, _
                                  ByVal WHIDFrom As String, _
                                  ByRef dtLotWH_Update As DataTable, _
                                  ByRef dtStockCards As DataTable _
                                  ) As String()

        Dim output(1) As String
        output(0) = "0" : output(1) = ""

        Dim NumberOfLots As Int16 = 0
        Dim Lots As String = ""
        GetLotsInGrid(NumberOfLots, Lots, True)
        Dim dr() As DataRow, drLotWH As DataRow, drSC As DataRow
        Dim PassRows As Int16 = 0

        'DECLARE สำหรับ Lot Table
        Dim _ProductID As String = ""
        Dim _Quantity As Double = 0
        'DECLARE สำหรับ Transfer 
        Dim _FromProductID As String = ""
        Dim _FromProductName As String = ""
        Dim _FromLotID As Integer = 0
        Dim _FromQuantity As Double = 0

        Dim clsP As New clsPurchaseLocal(connFrom)
        Dim dtLotAndWH As DataTable = clsP.GetLotAndWHByLotID(Lots)
        For Each it As RepeaterItem In rptTransferDetail.Items
            _FromProductID = DirectCast(it.FindControl("HFromProductID"), HiddenField).Value
            _FromProductName = DirectCast(it.FindControl("HFromProductName"), HiddenField).Value
            _FromLotID = DirectCast(it.FindControl("HFromLotID"), HiddenField).Value
            _FromQuantity = DirectCast(it.FindControl("HFromQuantity"), HiddenField).Value
            If _FromLotID = "0" Then ' ถ้า FormLotID = 0 แสดงว่า ไม่มี Lot มันเป็น แถวเปล่า
                Continue For
            End If

            dr = dtLotAndWH.Select( _
                                 "LotID=" & _FromLotID & _
                                 " AND WHID = '" & WHIDFrom & "'" _
                                 , "")

            If dr.Length = 1 Then 'ต้องมี LotID & WHID อยู่ถึงจะเบิกออกไปได้
                _ProductID = dr(0)("ProductID").ToString
                _Quantity = CDbl(dr(0)("Quantity"))
                'จะตัดของในStock จำนวนที่เรามีต้องน้อยกว่าหรือเท่ากับที่มีใน Table Lot  (_FromQuantity <= _AmountInStock)
                If _FromProductID = _ProductID And _FromQuantity <= _Quantity Then
                    With dtLotWH_Update
                        drLotWH = .NewRow
                        drLotWH("LotID") = _FromLotID
                        drLotWH("WHID") = WHIDFrom
                        drLotWH("Quantity") = _FromQuantity
                        .Rows.Add(drLotWH)
                    End With
                    ''------------------ เอาค่าใส่ StockCards Row ----------------------
                    With dtStockCards
                        drSC = .NewRow 'สร้าง Rows สำหรับ StockCards 
                        drSC("ProductID") = _FromProductID
                        drSC("ProductName") = _FromProductName
                        drSC("DocDate") = litFromTransferDate.Text.Trim   ' ให้เป็น String ก่อน เพื่อให้ใส่ dd MMM yyyy ได้
                        drSC("cluster") = "3F" 'หักลบ ออกจาก Stock
                        drSC("DocID") = HTransferID.Value
                        drSC("DocNo") = HTransferID.Value
                        drSC("RefID") = dr(0)("SupplierID")
                        drSC("RefName") = dr(0)("SupplierName")
                        drSC("LotShipment") = dr(0)("LotShipment")
                        drSC("LotID") = _FromLotID
                        drSC("Quantity") = -_FromQuantity 'ให้เปนค่า ลบ  ตามที่กรอกไว้
                        drSC("Unit") = dr(0)("Unit")
                        drSC("Price") = dr(0)("UnitCost")
                        drSC("Currency") = dr(0)("MUnit")
                        drSC("UnitCostBaht") = dr(0)("UnitCost")
                        drSC("SupplierID") = dr(0)("SupplierID")
                        drSC("SupplierName") = dr(0)("SupplierName")
                        drSC("CostingComplete") = 1
                        drSC("Account") = dr(0)("Account")
                        drSC("WHID") = WHIDFrom
                        .Rows.Add(drSC)
                    End With
                    PassRows += 1
                End If
            End If

        Next
        If NumberOfLots = PassRows Then
            output(0) = "1"
            output(1) = "PASS"
        Else
            output(0) = "0"
            output(1) = "Some Rows data not correct."
        End If
        Return output
    End Function
    Private Function ValidateRollbackFrom(ByVal conn As SqlConnection, _
                                  ByVal WHIDFrom As String, _
                                  ByRef dtLotWH_Update As DataTable, _
                                  ByRef dtStockCards As DataTable) As String()

        Dim output(1) As String
        output(0) = "0" : output(1) = ""

        Dim NumberOfLots As Int16 = 0
        Dim Lots As String = ""
        GetLotsInGrid(NumberOfLots, Lots, True)
        Dim dr() As DataRow, drSC As DataRow
        Dim PassRows As Int16 = 0

        'DECLARE สำหรับ Transfer 
        Dim _FromProductID As String = ""
        Dim _FromProductName As String = ""
        Dim _FromLotID As Integer = 0
        Dim _ToLotID As Integer = 0
        Dim _FromQuantity As Double = 0
        Dim clsP As New clsPurchaseLocal(conn)

        Dim dtLotAndWH As DataTable = clsP.GetLotAndWHByLotID(Lots)
        Dim drLotWH As DataRow
        For Each it As RepeaterItem In rptTransferDetail.Items
            _FromProductID = DirectCast(it.FindControl("HFromProductID"), HiddenField).Value
            _FromProductName = DirectCast(it.FindControl("HFromProductName"), HiddenField).Value
            _FromLotID = DirectCast(it.FindControl("HFromLotID"), HiddenField).Value
            _FromQuantity = DirectCast(it.FindControl("HFromQuantity"), HiddenField).Value
            _ToLotID = DirectCast(it.FindControl("HToLotID"), HiddenField).Value
            If _ToLotID <> "0" Then 'ถ้า Rollback ต้องดูว่า Lot ยังไม่ถูกสร้างในฝั่ง To : ต้องให้User ไปย้อนฝั่ง To มาก่อน
                output(0) = "0"
                output(1) = "You have to rollback Receive Stock ."
                Return output
            End If
            If _FromLotID = "0" Then ' ถ้า FormLotID = 0 แสดงว่า ไม่มี Lot มันเป็น แถวเปล่า
                Continue For
            End If
            dr = dtLotAndWH.Select( _
                                 "LotID=" & _FromLotID & _
                                 " AND WHID = '" & WHIDFrom & "'" _
                                 , "")
            If dr.Length = 1 Then 'ถ้าใน LotWarehouse มีข้อมูล ให้ไป + Quantity กลับมา
                With dtLotWH_Update
                    drLotWH = .NewRow
                    drLotWH("LotID") = _FromLotID
                    drLotWH("WHID") = WHIDFrom
                    drLotWH("Quantity") = _FromQuantity
                    .Rows.Add(drLotWH)
                End With
                With dtStockCards
                    drSC = .NewRow 'สร้าง Rows สำหรับ Rollbacks StockCards 
                    drSC("LotID") = _FromLotID
                    drSC("cluster") = "3F"
                    drSC("DocID") = HTransferID.Value
                    drSC("WHID") = WHIDFrom
                    .Rows.Add(drSC)
                End With
                PassRows += 1
            End If

        Next

        If NumberOfLots = PassRows Then
            output(0) = "1"
            output(1) = "PASS"
        Else
            output(0) = "0"
            output(1) = "Some Rows data not correct."
        End If
        Return output
    End Function

    Private Function ValidateUpdateStockTo(ByVal connFrom As SqlConnection, _
                                           ByVal connTo As SqlConnection, _
                                  ByVal WHIDTo As String, _
                                  ByRef dtStockCards As DataTable, _
                                  ByRef dtLot As DataTable, _
                                  ByRef dtLotWH_Insert As DataTable, _
                                  ByRef dtTranferDetail As DataTable) As String()

        Dim output(1) As String
        output(0) = "0" : output(1) = ""

        Dim NumberOfLots As Int16 = 0
        Dim Lots As String = ""
        GetLotsInGrid(NumberOfLots, Lots, True)
        Dim drFrom() As DataRow, drSC As DataRow, drLot As DataRow, drTransferDeatil As DataRow
        Dim PassRows As Int16 = 0

        'DECLARE สำหรับ Lot Table
        Dim _ProductID As String = ""
        Dim _ProductName As String = ""
        Dim _DocID As Integer = 0
        Dim _LotID As Integer = 0
        Dim _Quantity As Double = 0
        Dim _SupplierName As String = ""
        'DECLARE สำหรับ Transfer 
        Dim _FromProductID As String = ""
        Dim _FromProductName As String = ""
        Dim _FromLotID As Integer = 0
        Dim _FromQuantity As Double = 0
        Dim _ToLotID As Integer = 0
        Dim _ItemNo As Integer = 0

        Dim clsSup As New clsSuppliers(connFrom)
        Dim clsP_From As New clsPurchaseLocal(connFrom)
        Dim clsP_To As New clsPurchaseLocal(connTo)
        _ToLotID = clsP_To.FindLotID()

        Dim dtLotFrom As DataTable = clsP_From.GetLot(Lots)
        Dim drLotWH As DataRow
        For Each it As RepeaterItem In rptTransferDetail.Items
            _FromProductID = DirectCast(it.FindControl("HFromProductID"), HiddenField).Value
            _FromProductName = DirectCast(it.FindControl("HFromProductName"), HiddenField).Value
            _FromLotID = DirectCast(it.FindControl("HFromLotID"), HiddenField).Value
            _FromQuantity = DirectCast(it.FindControl("HFromQuantity"), HiddenField).Value
            _ItemNo = DirectCast(it.FindControl("HItemNo"), HiddenField).Value
            drFrom = dtLotFrom.Select("LotID=" & _FromLotID, "")

            If drFrom.Length = 1 Then
                _ToLotID += 1
                _SupplierName = clsSup.GetSupplierName(drFrom(0)("SupplierID"))
                ''------------------ เอาค่าใส่ StockCards Row ----------------------
                drSC = dtStockCards.NewRow 'สร้าง Rows สำหรับ StockCards 
                drSC("ProductID") = _FromProductID
                drSC("ProductName") = _FromProductName
                drSC("DocDate") = litToTransferDate.Text.Trim   ' ให้เป็น String ก่อน เพื่อให้ใส่ dd MMM yyyy ได้
                drSC("cluster") = "2F" 'ย้ายเข้า Stock
                drSC("DocID") = HTransferID.Value
                drSC("DocNo") = HTransferID.Value
                drSC("RefID") = drFrom(0)("SupplierID")
                drSC("RefName") = _SupplierName
                drSC("LotShipment") = drFrom(0)("LotShipment")
                drSC("LotID") = _ToLotID ' เปลี่ยแค่ตรงนี้ ให้เป็น LotId ของปลายทาง
                drSC("Quantity") = _FromQuantity 'จำนวนปลายทาง จะต้องเท่ากับจำนวนต้นทาง
                drSC("Unit") = drFrom(0)("Unit")
                drSC("Price") = drFrom(0)("UnitCost")
                drSC("Currency") = drFrom(0)("MUnit")
                drSC("UnitCostBaht") = drFrom(0)("UnitCost")
                drSC("SupplierID") = drFrom(0)("SupplierID")
                drSC("SupplierName") = _SupplierName
                drSC("CostingComplete") = 1
                drSC("Account") = drFrom(0)("Account")
                drSC("WHID") = WHIDTo
                dtStockCards.Rows.Add(drSC)
                '-------------- Lot ---------------------
                drLot = dtLot.NewRow
                drLot("LotID") = _ToLotID 'เปลี่ยแค่ตรงนี้ ให้เป็น LotId ของปลายทาง 
                drLot("ProductID") = _FromProductID
                drLot("SupplierCertificate") = ""
                drLot("PurchaseID") = 0 ' PO ต้องว่าง เพราะจะเอา PO ต้นทางมาใส่ไม่ได้ มันคนละ DB กัน
                drLot("DateOrder") = ""
                drLot("Quantity") = _FromQuantity  'จำนวนปลายทาง จะต้องเท่ากับจำนวนต้นทาง
                drLot("Unit") = drFrom(0)("Unit")
                drLot("VesselName") = ""
                drLot("DateInStock") = litToTransferDate.Text.Trim 'วันที่รับเข้า
                drLot("UnitCost") = drFrom(0)("UnitCost")
                drLot("UnitCostBaht") = drFrom(0)("UnitCost")
                drLot("AmountInStock") = _FromQuantity 'สร้าง LotID ใหม่ ดังนั้น AmountInStock  = Quantity 
                drLot("SupplierID") = drFrom(0)("SupplierID")
                drLot("LotSupplier") = drFrom(0)("LotSupplier")
                drLot("LotShipment") = drFrom(0)("LotShipment")
                drLot("MUnit") = drFrom(0)("MUnit")
                drLot("Per") = drFrom(0)("Per")
                drLot("Multiplier") = drFrom(0)("Multiplier")
                drLot("Account") = drFrom(0)("Account")
                drLot("Note1") = "Transfer From " & litFromCompany.Text & " PO : " & drFrom(0)("PurchaseID") & " PO Date : " & drFrom(0)("DateOrder")
                dtLot.Rows.Add(drLot)
                '-------------- Lot WH ----------
                With dtLotWH_Insert
                    drLotWH = .NewRow
                    drLotWH("LotID") = _ToLotID
                    drLotWH("WHID") = WHIDTo
                    drLotWH("Quantity") = _FromQuantity
                    .Rows.Add(drLotWH)
                End With
                '-------- TranferDetail For Update ToLotID --
                With dtTranferDetail
                    drTransferDeatil = .NewRow
                    drTransferDeatil("ItemNo") = _ItemNo
                    drTransferDeatil("ToLotID") = _ToLotID
                    .Rows.Add(drTransferDeatil)
                End With
                PassRows += 1
            End If

        Next
        If NumberOfLots = PassRows Then
            output(0) = "1"
            output(1) = "PASS"
        Else
            output(0) = "0"
            output(1) = "Some Rows data not correct."
        End If
        Return output
    End Function
    Private Function ValidateRollbackTo(ByVal connTo As SqlConnection, _
                                    ByVal WHIDTo As String, _
                                    ByRef dtLot_Delete As DataTable, _
                                    ByRef dtLotWH_Delete As DataTable, _
                                    ByRef dtStockCards As DataTable) As String()

        Dim output(1) As String
        output(0) = "0" : output(1) = ""

        Dim NumberOfLots As Int16 = 0 'จำนวน LotId ที่มีอยู่
        Dim Lots As String = "" 'Str ที่เอาไว้ Where เพื่อดึงข้อมูล Lot มาในครั้งเดียว
        GetLotsInGrid(NumberOfLots, Lots, False) 'ต้องเอา LotID ฝั่ง To (ฝั่งปลายทาง)
        Dim dr() As DataRow, drLot As DataRow, drLotWH As DataRow, drSC As DataRow
        Dim PassRows As Int16 = 0

        'DECLARE สำหรับ Transfer 
        'Dim _FromProductID As String = ""
        'Dim _FromProductName As String = ""
        'Dim _FromLotID As Integer = 0
        Dim _ToLotID As Integer = 0
        Dim _FromQuantity As Double = 0
        Dim clsP_To As New clsPurchaseLocal(connTo)

        Dim dtLotAndWH As DataTable = clsP_To.GetLotAndWHByLotID(Lots)

        For Each it As RepeaterItem In rptTransferDetail.Items
            '_FromProductID = DirectCast(it.FindControl("HFromProductID"), HiddenField).Value
            '_FromProductName = DirectCast(it.FindControl("HFromProductName"), HiddenField).Value
            '_FromLotID = DirectCast(it.FindControl("HFromLotID"), HiddenField).Value
            _FromQuantity = DirectCast(it.FindControl("HFromQuantity"), HiddenField).Value
            _ToLotID = DirectCast(it.FindControl("HToLotID"), HiddenField).Value
            If _ToLotID = "0" Then ' ถ้า ToLotID = 0 แสดงว่า ไม่มี Lot มันเป็น แถวเปล่า
                Continue For
            End If
            'ต้องดู จำนวน ใน Lotwarehouse ปลายทางว่า ยังมีจำนวน เท่าเดิมหรือไม่ 'ถ้ามีถึงจะลบ (rollback ได้)
            dr = dtLotAndWH.Select( _
                                 "LotID=" & _ToLotID & _
                                 " AND WHID = '" & WHIDTo & "'" & _
                                 " AND Quantity = " & _FromQuantity _
                                 , "")
            If dr.Length = 1 Then
                With dtLotWH_Delete
                    drLotWH = .NewRow
                    drLotWH("LotID") = _ToLotID
                    drLotWH("WHID") = WHIDTo
                    drLotWH("Quantity") = _FromQuantity
                    .Rows.Add(drLotWH)
                End With
                With dtLot_Delete
                    drLot = .NewRow
                    drLot("LotID") = _ToLotID
                    .Rows.Add(drLot)
                End With
                With dtStockCards
                    drSC = .NewRow 'สร้าง Rows สำหรับ Rollbacks StockCards 
                    drSC("LotID") = _ToLotID
                    drSC("cluster") = "2F"
                    drSC("DocID") = HTransferID.Value
                    drSC("WHID") = WHIDTo
                    .Rows.Add(drSC)
                End With
                PassRows += 1
            Else
                output(0) = "0"
                output(1) = "Quantity on lot : " & _ToLotID & " warehouse : " & WHIDTo & " not enought to rollback."
                Return output
            End If

            
        Next

        If NumberOfLots = PassRows Then
            output(0) = "1"
            output(1) = "PASS"
        Else
            output(0) = "0"
            output(1) = "Some Rows data not correct."
        End If
        Return output
    End Function

    Private Function ValidateUpdateStockToSameDB(ByVal connTo As SqlConnection, _
                                      ByVal WHIDTo As String, _
                                      ByRef dtLot_Update As DataTable, _
                                      ByRef dtLotWH_Insert As DataTable, _
                                      ByRef dtLotWH_Update As DataTable, _
                                      ByRef dtStockCards As DataTable, _
                                      ByRef dtTranferDetail As DataTable) As String()
        Dim output(1) As String
        output(0) = "0" : output(1) = ""

        Dim NumberOfLots As Int16 = 0
        Dim Lots As String = ""
        GetLotsInGrid(NumberOfLots, Lots, True)
        Dim drFrom() As DataRow, drSC As DataRow, drLot As DataRow, drTransferDeatil As DataRow
        Dim PassRows As Int16 = 0

        Dim _SupplierName As String = ""
        'DECLARE สำหรับ Transfer 
        Dim _FromProductID As String = ""
        Dim _FromProductName As String = ""
        Dim _FromLotID As Integer = 0
        Dim _FromQuantity As Double = 0
        Dim _ItemNo As Integer = 0

        Dim clsSup As New clsSuppliers(connTo)
        Dim clsP_From As New clsPurchaseLocal(connTo)

        Dim dtLotAndWH As DataTable = clsP_From.GetLotAndWHByLotID(Lots)
        Dim drLotWH As DataRow
        For Each it As RepeaterItem In rptTransferDetail.Items
            _FromProductID = DirectCast(it.FindControl("HFromProductID"), HiddenField).Value
            _FromProductName = DirectCast(it.FindControl("HFromProductName"), HiddenField).Value
            _FromLotID = DirectCast(it.FindControl("HFromLotID"), HiddenField).Value
            _FromQuantity = DirectCast(it.FindControl("HFromQuantity"), HiddenField).Value
            _ItemNo = DirectCast(it.FindControl("HItemNo"), HiddenField).Value

            If _FromLotID = "0" Then ' ถ้า FormLotID = 0 แสดงว่า ไม่มี Lot มันเป็น แถวเปล่า
                Continue For
            End If

            drFrom = dtLotAndWH.Select( _
                                 "LotID=" & _FromLotID & _
                                 " AND WHID = '" & WHIDTo & "'" _
                                 , "")

            If drFrom.Length = 1 Then 'มี LotWarehouse อยู่แล้ว ให้ใช้การ Update
                _SupplierName = clsSup.GetSupplierName(drFrom(0)("SupplierID"))
                '-------- TranferDetail For Update ToLotID ซึ่งเป็น ToLotID เดียวกับ FromLotID --
                With dtTranferDetail
                    drTransferDeatil = .NewRow
                    drTransferDeatil("ItemNo") = _ItemNo
                    drTransferDeatil("ToLotID") = _FromLotID
                    .Rows.Add(drTransferDeatil)
                End With
                '-------------- Lot ---------------------
                With dtLot_Update
                    drLot = .NewRow
                    drLot("LotID") = _FromLotID
                    drLot("AmountInStock") = _FromQuantity 'ต้องเอา จำนวนบวกลับเข้าไป เนื่องจากตอนเบิกมีการลบ จำนวนออก
                    .Rows.Add(drLot)
                End With
                '-------------- Lot WH -----------------
                With dtLotWH_Update
                    drLotWH = .NewRow
                    drLotWH("LotID") = _FromLotID
                    drLotWH("WHID") = WHIDTo
                    drLotWH("Quantity") = _FromQuantity
                    .Rows.Add(drLotWH)
                End With
                ''------------------ StockCards ----------------------
                With dtStockCards
                    drSC = .NewRow 'สร้าง Rows สำหรับ StockCards 
                    drSC("ProductID") = _FromProductID
                    drSC("ProductName") = _FromProductName
                    drSC("DocDate") = litToTransferDate.Text.Trim
                    drSC("cluster") = "2F" 'ย้ายเข้า Stock
                    drSC("DocID") = HTransferID.Value
                    drSC("DocNo") = HTransferID.Value
                    drSC("RefID") = drFrom(0)("SupplierID")
                    drSC("RefName") = _SupplierName
                    drSC("LotShipment") = drFrom(0)("LotShipment")
                    drSC("LotID") = _FromLotID 'ใช้ LotID เดียวกัน
                    drSC("Quantity") = _FromQuantity 'จำนวนปลายทาง จะต้องเท่ากับจำนวนต้นทาง
                    drSC("Unit") = drFrom(0)("Unit")
                    drSC("Price") = drFrom(0)("UnitCost")
                    drSC("Currency") = drFrom(0)("MUnit")
                    drSC("UnitCostBaht") = drFrom(0)("UnitCost")
                    drSC("SupplierID") = drFrom(0)("SupplierID")
                    drSC("SupplierName") = _SupplierName
                    drSC("CostingComplete") = 1
                    drSC("Account") = drFrom(0)("Account")
                    drSC("WHID") = WHIDTo ' WHID ปลายทาง
                    .Rows.Add(drSC)
                End With
                PassRows += 1
            ElseIf drFrom.Length = 0 Then ' ยังไม่มี LotWarehouse นี้ ต้องเพิ่ม
                Dim _dtLot As DataTable = clsP_From.GetLot(_FromLotID)
                If _dtLot.Rows.Count = 1 Then
                    _SupplierName = clsSup.GetSupplierName(_dtLot.Rows(0)("SupplierID"))
                    '-------- TranferDetail For Update ToLotID ซึ่งเป็น ToLotID เดียวกับ FromLotID --
                    With dtTranferDetail
                        drTransferDeatil = .NewRow
                        drTransferDeatil("ItemNo") = _ItemNo
                        drTransferDeatil("ToLotID") = _FromLotID
                        .Rows.Add(drTransferDeatil)
                    End With
                    '-------------- Lot ---------------------
                    With dtLot_Update
                        drLot = .NewRow
                        drLot("LotID") = _FromLotID
                        drLot("AmountInStock") = _FromQuantity 'ต้องเอา จำนวนบวกลับเข้าไป เนื่องจากตอนเบิกมีการลบ จำนวนออก
                        .Rows.Add(drLot)
                    End With
                    '-------------- Lot WH เปลี่ยน dtLotWH_Update เป็น  dtLotWH_Insert-----------------
                    With dtLotWH_Insert
                        drLotWH = .NewRow
                        drLotWH("LotID") = _FromLotID
                        drLotWH("WHID") = WHIDTo
                        drLotWH("Quantity") = _FromQuantity
                        .Rows.Add(drLotWH)
                    End With
                    ''------------------ StockCards  เปลี่ยน drFrom(0) เป็น  _dtLot.Rows(0) ----------------------
                    With dtStockCards
                        drSC = .NewRow 'สร้าง Rows สำหรับ StockCards 
                        drSC("ProductID") = _FromProductID
                        drSC("ProductName") = _FromProductName
                        drSC("DocDate") = litToTransferDate.Text.Trim
                        drSC("cluster") = "2F" 'ย้ายเข้า Stock
                        drSC("DocID") = HTransferID.Value
                        drSC("DocNo") = HTransferID.Value
                        drSC("RefID") = _dtLot.Rows(0)("SupplierID")
                        drSC("RefName") = _SupplierName
                        drSC("LotShipment") = _dtLot.Rows(0)("LotShipment")
                        drSC("LotID") = _FromLotID 'ใช้ LotID เดียวกัน
                        drSC("Quantity") = _FromQuantity 'จำนวนปลายทาง จะต้องเท่ากับจำนวนต้นทาง
                        drSC("Unit") = _dtLot.Rows(0)("Unit")
                        drSC("Price") = _dtLot.Rows(0)("UnitCost")
                        drSC("Currency") = _dtLot.Rows(0)("MUnit")
                        drSC("UnitCostBaht") = _dtLot.Rows(0)("UnitCost")
                        drSC("SupplierID") = _dtLot.Rows(0)("SupplierID")
                        drSC("SupplierName") = _SupplierName
                        drSC("CostingComplete") = 1
                        drSC("Account") = _dtLot.Rows(0)("Account")
                        drSC("WHID") = WHIDTo ' WHID ปลายทาง
                        .Rows.Add(drSC)
                    End With
                    PassRows += 1
                End If ' If _dtLot.Rows.Count = 1 Then
            End If

        Next
        If NumberOfLots = PassRows Then
            output(0) = "1"
            output(1) = "PASS"
        Else
            output(0) = "0"
            output(1) = "Some Rows data not correct."
        End If
        Return output
    End Function
    Private Function ValidateRollbackToSameDB(ByVal connTo As SqlConnection, _
                                  ByVal WHIDTo As String, _
                                  ByRef dtLot_Update As DataTable, _
                                  ByRef dtLotWH_Delete As DataTable, _
                                  ByRef dtLotWH_Update As DataTable, _
                                  ByRef dtStockCards As DataTable) As String()

        Dim output(1) As String
        output(0) = "0" : output(1) = ""

        Dim NumberOfLots As Int16 = 0 'จำนวน LotId ที่มีอยู่
        Dim Lots As String = "" 'Str ที่เอาไว้ Where เพื่อดึงข้อมูล Lot มาในครั้งเดียว
        GetLotsInGrid(NumberOfLots, Lots, True) 'Lot ปลายทาง คือตัวเดียวกับ Lot ต้นทาง
        Dim dr() As DataRow, drLot As DataRow, drLotWH As DataRow, drSC As DataRow
        Dim PassRows As Int16 = 0
        Dim _Quantity As Double = 0
        'DECLARE สำหรับ Transfer 
        Dim _FromLotID As Integer = 0
        Dim _FromQuantity As Double = 0
        Dim clsP_To As New clsPurchaseLocal(connTo)

        Dim dtLotAndWH As DataTable = clsP_To.GetLotAndWHByLotID(Lots)

        For Each it As RepeaterItem In rptTransferDetail.Items
            _FromLotID = DirectCast(it.FindControl("HFromLotID"), HiddenField).Value
            _FromQuantity = DirectCast(it.FindControl("HFromQuantity"), HiddenField).Value

            If _FromLotID = "0" Then ' ถ้า ToLotID = 0 แสดงว่า ไม่มี Lot มันเป็น แถวเปล่า
                Continue For
            End If

            dr = dtLotAndWH.Select( _
                                 "LotID=" & _FromLotID & _
                                 " AND WHID = '" & WHIDTo & "'" _
                                , "")
            If dr.Length = 1 Then
                _Quantity = dr(0)("Quantity")
                ' ดูว่าเป็น จำนวนเต็ม WHID หรือไม่ ถ้าใช่ ตอน Rollback  ต้องลบออก
                If _Quantity = _FromQuantity Then
                    With dtLotWH_Delete
                        drLotWH = .NewRow
                        drLotWH("LotID") = _FromLotID
                        drLotWH("WHID") = WHIDTo
                        .Rows.Add(drLotWH)
                    End With
                ElseIf _FromQuantity < _Quantity Then 'ถ้าจำนวนที่ Rollback น้อยกว่า Quantity ต้อง Delete ออก
                    With dtLotWH_Update
                        drLotWH = .NewRow
                        drLotWH("LotID") = _FromLotID
                        drLotWH("WHID") = WHIDTo
                        drLotWH("Quantity") = _FromQuantity
                        .Rows.Add(drLotWH)
                    End With
                End If

                With dtLot_Update 'เอาไว้ - AmountInStock 
                    drLot = .NewRow
                    drLot("LotID") = _FromLotID
                    drLot("Quantity") = _FromQuantity
                    .Rows.Add(drLot)
                End With


                ''------------------ StockCards  ----------------------
                With dtStockCards
                    drSC = .NewRow 'สร้าง Rows สำหรับ Rollbacks StockCards 
                    drSC("LotID") = _FromLotID
                    drSC("cluster") = "2F"
                    drSC("DocID") = HTransferID.Value
                    drSC("WHID") = WHIDTo
                    .Rows.Add(drSC)
                End With
                PassRows += 1

            End If

        Next

        If NumberOfLots = PassRows Then
            output(0) = "1"
            output(1) = "PASS"
        Else
            output(0) = "0"
            output(1) = "Some Rows data not correct."
        End If
        Return output
    End Function


    Private Sub GetLotsInGrid(ByRef NumberOfLots As Integer, ByRef Lots As String, ByVal isFrom As Boolean)
        Dim _HLotIDVal As String = ""
        For Each it As RepeaterItem In rptTransferDetail.Items
            If isFrom Then
                _HLotIDVal = DirectCast(it.FindControl("HFromLotID"), HiddenField).Value
            Else
                _HLotIDVal = DirectCast(it.FindControl("HToLotID"), HiddenField).Value
            End If
            If _HLotIDVal <> "" And _HLotIDVal <> "0" Then
                Lots &= _HLotIDVal & ","
                NumberOfLots += 1
            End If
        Next
        If Lots <> "" Then : Lots = Lots.Substring(0, Lots.Length - 1) : End If
    End Sub


    Private Sub StockCardsExcute(ByRef clsP As Object, ByVal dtStockCards As DataTable, ByVal action As UpdateStockAction)
        If action = UpdateStockAction.Insert Then
            For i As Integer = 0 To dtStockCards.Rows.Count - 1
                With dtStockCards.Rows(i)
                    clsP.InsertStockCard(.Item("ProductID"), _
                                         .Item("ProductName"), _
                                         .Item("DocDate"), _
                                         .Item("cluster"), _
                                         .Item("DocID"), _
                                         .Item("DocNo"), _
                                         .Item("RefID"), _
                                         .Item("RefName"), _
                                         .Item("LotShipment"), _
                                         .Item("LotID"), _
                                         .Item("Quantity"), _
                                         .Item("Unit"), _
                                         .Item("Price"), _
                                         .Item("Currency"), _
                                         .Item("UnitCostBaht"), _
                                         .Item("SupplierID"), _
                                         .Item("SupplierName"), _
                                         .Item("CostingComplete"), _
                                         .Item("Account"), _
                                         .Item("WHID") _
                                          )
                End With
            Next
        ElseIf action = UpdateStockAction.Delete Then
            For i As Integer = 0 To dtStockCards.Rows.Count - 1
                With dtStockCards.Rows(i)
                    clsP.DeleteStockCard(.Item("LotID"), _
                                         .Item("cluster"), _
                                         "", _
                                         .Item("WHID"), _
                                         .Item("DocID") _
                                          )
                End With
            Next
        End If
    End Sub

    Private Sub LotExcute(ByRef clsP As Object, ByVal dtLot_Insert As DataTable, ByVal action As UpdateStockAction)
        If action = UpdateStockAction.Insert Then
            For i As Integer = 0 To dtLot_Insert.Rows.Count - 1
                With dtLot_Insert.Rows(i)
                    clsP.InsertLot( _
                     .Item("LotID"), _
                     .Item("ProductID"), _
                     .Item("SupplierCertificate"), _
                     .Item("PurchaseID"), _
                     .Item("DateOrder"), _
                     .Item("Quantity"), _
                     .Item("Unit"), _
                     .Item("VesselName"), _
                     .Item("DateInStock"), _
                     .Item("UnitCost"), _
                     .Item("AmountInStock"), _
                     .Item("SupplierID"), _
                     .Item("LotSupplier"), _
                     .Item("LotShipment"), _
                     .Item("MUnit"), _
                     .Item("Per"), _
                     .Item("Multiplier"), _
                     .Item("Account"), _
                     .Item("UnitCostBaht"), _
                     "", "", "", "", "", "", "", "", "", "", _
                     .Item("Note1") _
                    )
                End With
            Next
        End If
    End Sub

End Class