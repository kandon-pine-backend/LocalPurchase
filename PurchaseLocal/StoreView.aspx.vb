Imports System.Data
Imports PurchaseLocalData
Imports PurchaseLocalStock
Imports System.Data.SqlClient

Partial Public Class StoreView
    Inherits System.Web.UI.Page
    Dim dtSource As New DataTable
    Dim drSourceDetail() As DataRow
    Dim dtLocationInRepeater As DataTable
    Dim RunningNo As Int64 = 0
    Dim DocNo As String = ""
    Dim LotID_WHID As String = ""
    Dim RowCSS As String = ""
    Dim oWHLocation As clsWHLocation



#Region " Data Binding "
    Private Sub BindingDetail()
        Dim oS As New clsStore(DBConnection.connection, DBConnection.GetCompanyID(DBConnection.poCompany))
        If HDocID.Value = "" Or HCluster.Value = "" Then : Exit Sub : End If
        If oS.getIncrease_Decrease_ByCluster(HCluster.Value) = "-" Then
            litDirection.Text = "<font style='color:#B7081C'>OUT</font>"
        Else
            litDirection.Text = "<font style='color:#009756'>IN</font>"
        End If
        dtSource = oS.GetByDocID(HDocID.Value, HCluster.Value)
        Dim dtWH As New DataTable, drExistReceiveBy() As DataRow
        If dtSource.Rows.Count > 0 Then
            With dtSource.Rows(0)
                litDocNo.Text = .Item("DocLink").ToString
                litDocDate.Text = .Item("DocDate").ToString
                drExistReceiveBy = dtSource.Select("ReceiveBy <> ''", "", DataViewRowState.CurrentRows) 'เพราะบางที Row แรก ของ DataTable 'dtSource' อาจไม่มีชื่อ
                If drExistReceiveBy.Length > 0 Then
                    litReceiveBy.Text = drExistReceiveBy(0)("ReceiveBy").ToString
                End If
            End With
            oWHLocation = New clsWHLocation(DBConnection.connection)
            dtWH = clsWebUtility.DistinctDT(dtSource, "ProductID", "ProductNameShow", "WHID", "LotID", "WHQty", "Unit", "ItemNo")
        End If
        rptStoreDetail.DataSource = dtWH
        rptStoreDetail.DataBind()

        '***** Show AND Hidden Button *****
        If oS.GetUpdateStock(HDocID.Value, HCluster.Value) Then
            btnRollback.Visible = True
        Else
            btnEdit.Visible = True
            If oS.GetExistData(HDocID.Value, HCluster.Value) Then 'ถ้ามีข้อมูลอยู่แล้วถึงจะแสดงปุ่ม updatstock หรือ ลบ ได้
                btnUpdateStock.Visible = True
                btnDel.Visible = True
                btnUpdateStock.Attributes.Add("onclick", "if(!confirm('Are you sure you want to update Shelf ?')) return false;")
                btnDel.Attributes.Add("onclick", "if(!confirm('Are you sure you want to delete Doc No : " & litDocNo.Text & " ?')) return false;")
            End If
        End If
        '*****END Show AND Hidden Button *****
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
            Dim litLocationIDQty As Literal = e.Item.FindControl("litLocationIDQty")
            Dim litNote As Literal = e.Item.FindControl("litNote")

            Dim ProductID As String = e.Item.DataItem("ProductID")
            Dim ProductNameShow As String = e.Item.DataItem("ProductNameShow").ToString
            Dim WHID As String = e.Item.DataItem("WHID")
            Dim LotID As String = e.Item.DataItem("LotID")
            Dim WHQty As String = e.Item.DataItem("WHQty")
            Dim Unit As String = e.Item.DataItem("Unit")
            Dim ItemNo As String = e.Item.DataItem("ItemNo")
            Dim _trLocationIDQty As String = "", _trNote As String = "", DefaultLocationID As String = "", LocationQuantity As String = "", Note As String = ""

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
            For i As Integer = 0 To drSourceDetail.Length - 1
                _trLocationIDQty &= "<tr><td align='center' width='150'>" & drSourceDetail(i)("LocationID").ToString & "</td><td  width='50'>" & drSourceDetail(i)("LocationQty").ToString & "</td></tr>"
                _trNote &= "<tr><td>" & drSourceDetail(i)("Note").ToString & "</td></tr>"
            Next
            If drSourceDetail.Length > 0 Then
                litLocationIDQty.Text = "<table width='200' border='0' cellspacing='0' cellpadding='3'>" & _trLocationIDQty & "</table>"
                litNote.Text = "<table width='100%' border='0' cellspacing='0' cellpadding='3'>" & _trNote & "</table>"
            End If

        End If
    End Sub


#End Region

#Region " Utility "
    Private Sub GetParam()
        If Request("DocID") IsNot Nothing Then : HDocID.Value = Request("DocID") : Else : HDocID.Value = 0 : End If
        If Request("Cluster") IsNot Nothing Then : HCluster.Value = Request("Cluster") : Else : HCluster.Value = 0 : End If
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
    Private Function ExcLotLocation(ByVal dt As DataTable, ByVal LotID As Integer, ByVal WHID As String, ByVal LocationID As String, ByVal Quantity As Double, ByVal IncreOrDecre As String) As DataRow
        Dim _dr As DataRow
        _dr = dt.NewRow
        _dr("LotID") = LotID
        _dr("WHID") = WHID
        _dr("LocationID") = LocationID
        _dr("Quantity") = Quantity
        _dr("increaseORdecrease") = IncreOrDecre
        Return _dr
    End Function
#End Region

#Region " Web Control "
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        GetParam()
        lblErrorMsg.Text = ""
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
    Private Sub btnList_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnList.Click
        Response.Redirect("StoreList.aspx")
    End Sub
    Protected Sub btnEdit_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnEdit.Click
        'ต้องมาดังตรงนี้อีกที เพราะบางที กด Add มาจากหน้า List แล้ว กด Back มันจะวิ่งมาหน้านี้ ทำให้ Mode อาจจะไม่ใช่ Mode  Edit อย่างเดียว 
        Dim MyMode As String = ""
        Dim oS As New clsStore(DBConnection.connection, DBConnection.GetCompanyID(DBConnection.poCompany))
        If oS.GetExistData(HDocID.Value, HCluster.Value) Then ' ถ้ามีแล้ว กดไป ก็ต้อง ส่ง  Mode Edit
            MyMode = "edit"
        Else
            MyMode = "add"
        End If
        Response.Redirect("StoreEntry.aspx?DocID=" & HDocID.Value & "&Cluster=" & HCluster.Value & "&Mode=" & MyMode)
    End Sub

    Protected Sub btnDel_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnDel.Click

        Dim Success As Boolean = False
        Dim oS As New clsStore(DBConnection.connection, DBConnection.GetCompanyID(DBConnection.poCompany))
        If oS.GetUpdateStock(HDocID.Value, HCluster.Value) = False Then 'เช็คอีกครั้งว่า ยังไม่ได้มีการ UpdateStock 
            Dim conn As SqlConnection = DBConnection.connection
            conn.Open()
            Dim transaction As SqlTransaction = conn.BeginTransaction()
            Try
                Dim oSExcute As New clsStore(conn, transaction, DBConnection.GetCompanyID(DBConnection.poCompany))
                oSExcute.Delete(HDocID.Value.Trim, HCluster.Value.Trim)
                oSExcute.DeleteDetail(HDocID.Value.Trim, HCluster.Value.Trim)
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
        End If

        If Success = True Then
            Response.Redirect("StoreList.aspx")
        End If

    End Sub

    Private Sub btnUpdateStock_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnUpdateStock.Click
        Dim oS As New clsStore(DBConnection.connection, DBConnection.GetCompanyID(DBConnection.poCompany))
        Dim oPO As New clsPurchaseLocal(DBConnection.connection)
        Dim dtInsert As DataTable = oPO.GetBlankLotLocation, dtUpdate As DataTable = oPO.GetBlankLotLocation
        If oS.GetUpdateStock(HDocID.Value, HCluster.Value) = False Then 'เช็คอีกครั้งว่า ยังไม่ได้ UpdateStock นะ
            ' เช็คว่า ใส่ จำนวนของทุก LocationID  ในแต่ละรายการ   = WHQty หรือไม่
            dtSource = oS.GetByDocID(HDocID.Value, HCluster.Value)
            Dim dtDistinct As DataTable = clsWebUtility.DistinctDT(dtSource, "LotID", "WHID")
            Dim _SUM_WHQty As Double = 0, _SUM_LocationQty As Double = 0 'จะดูว่า ผลรวมของ Qty WHID ต้องเท่ากับ Qtyของ LocationID จึงจะถือว่า จัดเรียงของเข้า Shelf ครบทุกชิ้น
            Dim _ObjSUM_WHQty As Object, _ObjSUM_LocationQty As Object
            Dim _ShelfOk As Integer = 0
            Dim _LotID As Integer = 0, _WHID As String = "", _LocationID As String = "", _LotIDIn As String = "", _PName As String = ""
            Dim _dr As DataRow, _drAll() As DataRow
            Dim _IncreOrDecre As String = ""
            Dim dtWHQty As DataTable = clsWebUtility.DistinctDT(dtSource, "WHID", "LotID", "WHQty")
            For Each dr As DataRow In dtDistinct.Rows
                _SUM_WHQty = 0 : _SUM_LocationQty = 0
                _ObjSUM_WHQty = dtWHQty.Compute("SUM(WHQty)", "LotID = " & dr("LotID").ToString & " AND WHID = '" & dr("WHID") & "'")
                _ObjSUM_LocationQty = dtSource.Compute("SUM(LocationQty)", "LotID = " & dr("LotID").ToString & " AND WHID = '" & dr("WHID") & "' AND LocationID <> ''")
                If _ObjSUM_WHQty IsNot DBNull.Value Then : _SUM_WHQty = _ObjSUM_WHQty : End If
                If _ObjSUM_LocationQty IsNot DBNull.Value Then : _SUM_LocationQty = _ObjSUM_LocationQty : End If
                If _SUM_WHQty = _SUM_LocationQty Then
                    _ShelfOk += 1
                End If
            Next




            If dtWHQty.Rows.Count <> _ShelfOk Then 'จัดของเข้า Shelf ยังไม่ครบ ทุกรายการ ของ WH
                ShowMessage("Quantity on shelf not equal to location !")
                Exit Sub
            End If


            '-------- เอา Lot ในหน้านี้  ไปหาว่าเคยจัด shelf ไปแล้วหรือเปล่า -------------------------
            Dim dtx As DataTable = clsWebUtility.DistinctDT(dtSource, "LotID")
            For i As Integer = 0 To dtx.Rows.Count - 1
                _LotIDIn &= dtx.Rows(i)(0).ToString
                If i <> dtx.Rows.Count - 1 Then : _LotIDIn &= "," : End If
            Next
            Dim dtLotLocationExist As DataTable = oPO.GetLotLocation(_LotIDIn, "", "")
            '-------- ถ้า Cluster นี้ยังไม่ได้ ใส่คำนิยามว่า จะ - หรือ + จะไม่สามารถ Saveได้ ---------------
            _IncreOrDecre = oS.getIncrease_Decrease_ByCluster(HCluster.Value.Trim)
            If _IncreOrDecre = "" Then
                ShowMessage(" Cannot Identify Cluster! + Or - ")
                Exit Sub
            End If
            '----------------------------------------------------------------------

            '----------------------------------------------------------------------

            For i As Integer = 0 To dtSource.Rows.Count - 1
                With dtSource
                    _PName = .Rows(i)("ProductNameShow")
                    _LotID = .Rows(i)("LotID")
                    _WHID = .Rows(i)("WHID").ToString
                    _LocationID = .Rows(i)("LocationID").ToString
                    _SUM_LocationQty = .Rows(i)("LocationQty")
                    '--------- ถ้าจะเบิก -----------------------------------
                    If _IncreOrDecre = "-" Then
                        If dtLotLocationExist.Rows.Count = 0 Then 'ถ้าจะเบิก หรือ transfer out ต้องมีของใน shelf ถึงจะเบิกได้
                            ShowMessage("There is not enough " & _PName & " (LotID:" & _LotID & ") in shelf  ")
                            Exit Sub
                        Else ' ถ้ามีของ ใน Shelf ให้มาดูว่าจำนวน พอที่จะเบิกหรือไม่
                            _drAll = dtLotLocationExist.Select("LotID = " & _LotID & " AND WHID = '" & _WHID & "' AND LocationID = '" & _LocationID & "' AND Quantity >= " & _SUM_LocationQty)
                            If _drAll.Length = 0 Then 'อาจ ไม่มี LotID หรือ WHID หรือ shelf หรือ จำนวนหรือไม่พอเบิก ใน ระบบ shelf
                                ShowMessage("There is not enough " & _PName & " (LotID:" & _LotID & ") in shelf  ")
                                Exit Sub
                            End If
                        End If
                    End If
                    '---------END ถ้าจะเบิก --------------------------------

                    'ถ้าทุกLotID ที่Store "มี" ยัง "ไม่อยู่ใน LotLocation" เลย ก็ Add 
                    If dtLotLocationExist.Rows.Count = 0 Then
                        dtInsert.Rows.Add(ExcLotLocation(dtInsert, _LotID, _WHID, _LocationID, (_IncreOrDecre & _SUM_LocationQty.ToString), ""))
                    Else

                        _drAll = dtLotLocationExist.Select("LotID = " & _LotID & " AND WHID = '" & _WHID & "' AND LocationID = '" & _LocationID & "'")
                        If _drAll.Length > 0 Then
                            dtUpdate.Rows.Add(ExcLotLocation(dtUpdate, _LotID, _WHID, _LocationID, _SUM_LocationQty, _IncreOrDecre))
                        Else
                            dtInsert.Rows.Add(ExcLotLocation(dtInsert, _LotID, _WHID, _LocationID, (_IncreOrDecre & _SUM_LocationQty.ToString), ""))
                        End If
                    End If
                End With

            Next

            If dtInsert.Rows.Count = 0 And dtUpdate.Rows.Count = 0 Then : Exit Sub : End If

            Dim Success As Boolean = False
            Dim conn As SqlConnection = DBConnection.connection
            conn.Open()
            Dim trans As SqlTransaction = conn.BeginTransaction()
            Try
                Dim oPOExcute As New clsPurchaseLocal(conn, trans)
                Dim oSExcute As New clsStore(conn, trans, DBConnection.GetCompanyID(DBConnection.poCompany))

                For i As Integer = 0 To dtInsert.Rows.Count - 1
                    With dtInsert.Rows(i)
                        oPOExcute.InsertLotLocation(.Item("LotID").ToString.Trim, .Item("WHID").ToString, .Item("LocationID").ToString, .Item("Quantity"))
                    End With
                Next

                For i As Integer = 0 To dtUpdate.Rows.Count - 1
                    With dtUpdate.Rows(i)
                        oPOExcute.UpdateLotLocation(.Item("LotID").ToString.Trim, .Item("WHID").ToString, .Item("LocationID").ToString, .Item("Quantity"), .Item("increaseORdecrease").ToString)
                    End With
                Next

                oSExcute.UpdateStatus(HDocID.Value.Trim, HCluster.Value.Trim, True)

                trans.Commit()
                Success = True
            Catch ex As Exception
                trans.Rollback()
                Throw ex
            Finally
                trans = Nothing
                conn.Close()
            End Try
            If Success = True Then
                ReloadPage()
            End If

        End If
    End Sub


    Protected Sub btnRollback_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnRollback.Click
        Dim oPO As New clsPurchaseLocal(DBConnection.connection)
        Dim dtInsert As DataTable = oPO.GetBlankLotLocation
        Dim dtUpdate As DataTable = oPO.GetBlankLotLocation
        Dim dtDelete As DataTable = oPO.GetBlankLotLocation

        Dim _LotID As Integer = 0
        Dim _WHID As String = ""
        Dim _LocationID As String = ""
        Dim _Quantity As Double = 0

        Dim objStoreQty As Object, objLotLocationQty As Object

        Dim oS As New clsStore(DBConnection.connection, DBConnection.GetCompanyID(DBConnection.poCompany))
        Dim dtSTO As DataTable = oS.GetCompareQty(HDocID.Value, HCluster.Value)
        Dim _IncreOrDecre As String = oS.getIncrease_Decrease_ByCluster(HCluster.Value.Trim)
        If _IncreOrDecre = "+" Then : _IncreOrDecre = "-" : ElseIf _IncreOrDecre = "-" Then : _IncreOrDecre = "+" : End If 'Revert 
        '-----------------------------** Prepare ***--------------------------------------------
        For i As Integer = 0 To dtSTO.Rows.Count - 1
            With dtSTO.Rows(i)
                objStoreQty = .Item("StoreQty")
                objLotLocationQty = .Item("LotLocationQty")
                _LotID = .Item("LotID")
                _WHID = .Item("WHID")
                _LocationID = .Item("LocationID")
                If objStoreQty IsNot DBNull.Value And objLotLocationQty IsNot DBNull.Value Then
                    'ถ้ามีข้อมูล Table Store และ LotLocation ให้เอามาเทียบกันว่าจะ +/- ไปที่ LotLocation 
                    If _IncreOrDecre = "+" Then
                        If (objStoreQty + objLotLocationQty) = 0 Then 'ถ้ามันเท่ากันแสดงว่า ถ้าเอาค่าฝั่ง Store ไป + (ex. 1 + -1 = 0) มันกลายเป็น 0  ควรจะลบออกไปเลย
                            dtDelete.Rows.Add(ExcLotLocation(dtDelete, _LotID, _WHID, _LocationID, 0, ""))
                        Else
                            dtUpdate.Rows.Add(ExcLotLocation(dtUpdate, _LotID, _WHID, _LocationID, objStoreQty, _IncreOrDecre))
                        End If
                    ElseIf _IncreOrDecre = "-" Then
                        If objLotLocationQty > 0 And ((objStoreQty - objLotLocationQty) = 0) Then 'ถ้ามันเท่ากันแสดงว่า ถ้าเอาค่าฝั่ง Store ไปลบ มันก็จะกลายเป็น 0 ซึ่งควรจะลบออกไปเลย
                            dtDelete.Rows.Add(ExcLotLocation(dtDelete, _LotID, _WHID, _LocationID, 0, ""))
                        Else '< 0
                            dtUpdate.Rows.Add(ExcLotLocation(dtUpdate, _LotID, _WHID, _LocationID, objStoreQty, _IncreOrDecre))
                        End If
                    End If
                ElseIf objStoreQty IsNot DBNull.Value And objLotLocationQty Is DBNull.Value Then  'ถ้าฝั่ง Table Store มี  แต่ LotLocation ไม่มี ให้ Insert
                    dtInsert.Rows.Add(ExcLotLocation(dtInsert, _LotID, _WHID, _LocationID, objStoreQty, ""))
                End If
            End With
        Next
        '-----------------------------** Excute ***--------------------------------------------
        If dtSTO.Rows.Count <> (dtInsert.Rows.Count + dtUpdate.Rows.Count + dtDelete.Rows.Count) Then
            'ถ้าข้อมูล Excute ได้ไม่ครบทุกแถว ห้าม Excute
            dtInsert.Dispose() : dtUpdate.Dispose() : dtDelete.Dispose()
            ShowMessage("Cannot Rollback! \n Data not completed")
            Exit Sub
        End If

        Dim Success As Boolean = False
        Dim conn As SqlConnection = DBConnection.connection
        conn.Open()
        Dim trans As SqlTransaction = conn.BeginTransaction()
        Try
            Dim oPOExcute As New clsPurchaseLocal(conn, trans)
            Dim oSExcute As New clsStore(conn, trans, DBConnection.GetCompanyID(DBConnection.poCompany))

            For i As Integer = 0 To dtInsert.Rows.Count - 1
                With dtInsert.Rows(i)
                    _LotID = .Item("LotID") : _WHID = .Item("WHID") : _LocationID = .Item("LocationID") : _Quantity = .Item("Quantity")
                    oPOExcute.InsertLotLocation(_LotID, _WHID, _LocationID, _Quantity)
                End With
            Next

            For i As Integer = 0 To dtUpdate.Rows.Count - 1
                With dtUpdate.Rows(i)
                    _LotID = .Item("LotID") : _WHID = .Item("WHID") : _LocationID = .Item("LocationID") : _Quantity = .Item("Quantity") : _IncreOrDecre = .Item("increaseORdecrease")
                    oPOExcute.UpdateLotLocation(_LotID, _WHID, _LocationID, _Quantity, _IncreOrDecre)
                End With
            Next

            For i As Integer = 0 To dtDelete.Rows.Count - 1
                With dtDelete.Rows(i)
                    _LotID = .Item("LotID") : _WHID = .Item("WHID") : _LocationID = .Item("LocationID")
                    oPOExcute.DeleteLotLocation(_LotID, _WHID, _LocationID)
                End With
            Next

            oSExcute.UpdateStatus(HDocID.Value.Trim, HCluster.Value.Trim, False)

            trans.Commit()
            Success = True
        Catch ex As Exception
            trans.Rollback()
            Throw ex
        Finally
            trans = Nothing
            conn.Close()
        End Try
        If Success = True Then
            ReloadPage()
        End If
        '-----------------------------** END Excute ***--------------------------------------------
    End Sub

#End Region


  
    
    
End Class