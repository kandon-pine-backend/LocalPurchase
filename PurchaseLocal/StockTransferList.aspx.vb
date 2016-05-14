Imports System.Data
Imports PurchaseLocalData
Imports PurchaseLocalStock
Imports System.Data.SqlClient

Partial Public Class StockTransferList
    Inherits System.Web.UI.Page
    Dim dtSourcePending As New DataTable
    Dim dtSourceInproReceive As New DataTable
    Dim dtSourceInproSent As New DataTable

    Dim drSourceDetail As DataRow
    Dim dtLocationInRepeater As DataTable
    Dim ItemNo As Int64 = 0
    Dim DocNo As String = ""
    Dim LotID_WHID As String = ""
    Dim RowCSS As String = ""
    Dim oWHLocation As clsWHLocation
    Dim DefaultRows As Int16 = 15
    Dim RowIndex As Int16 = 0
    Dim PendingNo As Integer = 0
    Dim objList As New ListManagement
    Private Enum UpdateStockAction
        Insert = 1
        Update = 2
        Delete = 3
    End Enum

#Region " Web Control "
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        lblErrorMsg.Text = ""
        Try
            If Not IsPostBack Then
              
                Dim CurrentMonth As String = Month(DateTime.Today()).ToString()
                Dim CurrentYear As String = Year(DateTime.Today()).ToString()
                litMonth.Text = CurrentMonth
                litMonthName.Text = MonthName(CurrentMonth)
                litYear.Text = CurrentYear
                LoadInitDDLFrom_To_Company()
                LoadRpt()

            End If
        Catch ex As Exception
            Throw ex
        End Try


    End Sub


#End Region
#Region " Load Repeater "
    Private Sub LoadPending()
        'If chkPending.Checked Then
        '    Dim ConnEnt As SqlConnection = DBConnection.connectionEnt
        '    Dim clsT As New clsTransfer(ConnEnt)
        '    dtSourcePending = clsT.GetTransferList(" isnull(T.FromUpdateStock,0) = 0 ", " T.FromTransferDate , T.FromCompany ")
        'Else
        '    dtSourcePending = New DataTable
        'End If
        'With rptPending
        '    .DataSource = dtSourcePending
        '    .DataBind()
        '    .Visible = True
        '    If dtSourcePending.Rows.Count = 0 Then : .Visible = False : End If
        'End With



    End Sub
    Private Sub LoadRpt()
        Dim ConnEnt As SqlConnection = DBConnection.connectionEnt
        Dim clsT As New clsTransfer(ConnEnt)
        Dim oCompany As New clsCompany(ConnEnt)
        dtSourceInproReceive = New DataTable
        dtSourceInproSent = New DataTable
        Dim _ThisCompanyID As Integer = 0
        _ThisCompanyID = oCompany.GetCompanyIDByCompanyCode(DBConnection.companyCode, "L")

        Dim Condition As String = ""

        If _
            ddlFromCompanyID.SelectedValue <> "" Or _
            ddlFromWHID.SelectedValue <> "" Or _
            ddlToCompanyID.SelectedValue <> "" Or _
            ddlToWHID.SelectedValue <> "" Then
            ' เดี๋ยวใส่เงื่อนไข
            Condition = "0=0"
            If ddlFromCompanyID.SelectedValue <> "" Then Condition &= " AND isnull(T.FromCompanyID,0) = " & ddlFromCompanyID.SelectedValue
            If ddlFromWHID.SelectedValue <> "" Then Condition &= " AND isnull(T.FromWHID,'') = '" & ddlFromWHID.SelectedValue & "'"
            If ddlToCompanyID.SelectedValue <> "" Then Condition &= " AND isnull(T.ToCompanyID,0) = " & ddlToCompanyID.SelectedValue
            If ddlToWHID.SelectedValue <> "" Then Condition &= " AND isnull(T.ToWHID,'') = '" & ddlToWHID.SelectedValue & "'"

            Condition &= " AND Month(T.FromTransferDate) = " & litMonth.Text & _
                                                  " AND Year(T.FromTransferDate) =  " & litYear.Text

        Else
            Condition = "  (   isnull(T.FromCompanyID,0) = " & _ThisCompanyID & _
                                                    "   OR isnull(T.ToCompanyID  ,0) = " & _ThisCompanyID & _
                                                    "   )" & _
                            " AND Month(T.FromTransferDate) = " & litMonth.Text & _
                                                    " AND Year(T.FromTransferDate) =  " & litYear.Text
        End If

        If txtProductNameSearch.Text.Trim <> "" Then
            ddlFromCompanyID.SelectedIndex = -1
            ddlFromWHID.DataSource = New DataTable
            ddlToCompanyID.SelectedIndex = -1
            ddlToWHID.DataSource = New DataTable
            chkPending.Checked = False
            Condition = "  TDetail.FromProductName LIKE '%" & txtProductNameSearch.Text.Trim & "%'"
        End If

        If chkPending.Checked Then
            txtProductNameSearch.Text = ""
            ddlFromCompanyID.SelectedIndex = -1
            ddlFromWHID.DataSource = New DataTable
            ddlToCompanyID.SelectedIndex = -1
            ddlToWHID.DataSource = New DataTable
            Condition = "  (   isnull(T.FromCompanyID,0) = " & _ThisCompanyID & _
                                                   "   OR isnull(T.ToCompanyID  ,0) = " & _ThisCompanyID & _
                                                   "   )" & _
                       "  AND " & _
                       "   ( isnull(T.FromUpdateStock,0) =  0  OR isnull(T.ToUpdateStock,0) =  0 ) "
        End If

        ' โอนของมาแล้ว (T.FromUpdateStock = 1) , เรา ยังไม่ได้รับเข้า (T.ToUpdateStock = 0) , ส่งมาที่บริษัท นี้  (T.ToCompany = 'PIM')
        dtSourceInproReceive = clsT.GetTransferList(Condition _
                                                  , " T.FromTransferDate DESC , T.FromCompanyID ")
        rptTransfer.DataSource = dtSourceInproReceive
        rptTransfer.DataBind()

    End Sub
#End Region
    '# 



#Region " Utility "
#Region " Load DDL "
    Private Sub LoadInitDDLFrom_To_Company()
        Dim oCompany As New clsCompany(DBConnection.connectionEnt)
        Dim source As Dictionary(Of Integer, String) = oCompany.GetCompanyList("L") 'L = Company ทั้งหมดที่เป็น Local 
        With ddlFromCompanyID
            .DataSource = source
            .DataValueField = "key"
            .DataTextField = "value"
            .DataBind()
            .Items.Insert(0, New ListItem("ALL", ""))
        End With
        With ddlToCompanyID
            .DataSource = source
            .DataValueField = "key"
            .DataTextField = "value"
            .DataBind()
            .Items.Insert(0, New ListItem("ALL", ""))
        End With
    End Sub

    Protected Sub ddlFromCompanyID_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) Handles ddlFromCompanyID.SelectedIndexChanged
        Dim ddl As DropDownList = sender
        With ddlFromWHID  'เปลี่ยนแค่ตรงนี้
            If ddl.SelectedValue <> "" Then
                .DataSource = objList.AssignWHByCompany(ddl.SelectedValue)
                .DataValueField = "key"
                .DataTextField = "value"
                .DataBind()
            Else
                .Items.Clear()
            End If
        End With
    End Sub

    Protected Sub ddlToCompanyID_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) Handles ddlToCompanyID.SelectedIndexChanged
        Dim ddl As DropDownList = sender
        With ddlToWHID  'เปลี่ยนแค่ตรงนี้
            If ddl.SelectedValue <> "" Then
                .DataSource = objList.AssignWHByCompany(ddl.SelectedValue)
                .DataValueField = "key"
                .DataTextField = "value"
                .DataBind()
            Else
                .Items.Clear()
            End If
        End With
    End Sub
#End Region


    Private Sub ReloadPage()
        Dim url As String = Request.Url.AbsoluteUri
        Response.Redirect(url)
    End Sub
    Private Sub ShowMessage(ByVal Msg As String)
        ClientScript.RegisterClientScriptBlock(Me.GetType(), "ShowOverQty", "alert('" & Msg.Replace("'", "").Replace("+", "").Replace("-", "") & "');", True)
    End Sub

    Private Function ShowSymbol(ByVal status As Object) As String
        Dim output As String = ""
        If status IsNot DBNull.Value Then
            If CBool(status) = True Then
                output = "<font face='Wingdings' size='4pt'>&#0254;</font>"
            Else
                output = "<font face='Wingdings' size='4pt'>&#0168;</font>"
            End If
        End If
        Return output
    End Function
    Private Function ShowShortDate(ByVal _date As Object) As String
        Dim output As String = ""
        If _date IsNot DBNull.Value Then
            output = CDate(_date).ToString("dd/MM/yy")
        End If
        Return output
    End Function
#End Region


#Region " Button "


#End Region




    Dim PrevTransferID As String = ""
    Dim PrevDate As String = ""


    Private Sub rptTransfer_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.RepeaterItemEventArgs) Handles rptTransfer.ItemDataBound
        If e.Item.ItemType = ListItemType.Header Then
            PrevTransferID = ""
        End If

        If e.Item.ItemType = ListItemType.Item Or e.Item.ItemType = ListItemType.AlternatingItem Then
            Dim litDateSparate As Literal = e.Item.FindControl("litDateSparate")
            Dim litRowClass As Literal = e.Item.FindControl("litRowClass")
            Dim litNO As Literal = e.Item.FindControl("litNo")
            Dim litTransferID As Literal = e.Item.FindControl("litTransferID")
            Dim litFromCompanyName As Literal = e.Item.FindControl("litFromCompanyName")
            Dim litFromWHID As Literal = e.Item.FindControl("litFromWHID")
            Dim litFromTransferDate As Literal = e.Item.FindControl("litFromTransferDate")
            Dim litFromProductName As Literal = e.Item.FindControl("litFromProductName")
            Dim litFromLotID As Literal = e.Item.FindControl("litFromLotID")
            Dim litFromQuantity As Literal = e.Item.FindControl("litFromQuantity")
            Dim litFromUnit As Literal = e.Item.FindControl("litFromUnit")
            Dim litFromUpdateStock As Literal = e.Item.FindControl("litFromUpdateStock")
            Dim litRequestID As Literal = e.Item.FindControl("litRequestID")
            Dim litToCompanyName As Literal = e.Item.FindControl("litToCompanyName")
            Dim litToWHID As Literal = e.Item.FindControl("litToWHID")
            Dim litToLotID As Literal = e.Item.FindControl("litToLotID")
            Dim litToTransferDate As Literal = e.Item.FindControl("litToTransferDate")
            Dim litToUserName As Literal = e.Item.FindControl("litToUserName")
            Dim litToUpdateStock As Literal = e.Item.FindControl("litToUpdateStock")

            Dim _TransferID As String = e.Item.DataItem("TransferID").ToString.Trim

            If _TransferID <> PrevTransferID Then
                PendingNo += 1
                PrevTransferID = _TransferID
                litNO.Text = PendingNo & "."
                litTransferID.Text = "<a href='StockTransferView.aspx?TransferID=" & _TransferID & "' >" & _TransferID & "</a>"
                litFromTransferDate.Text = ShowShortDate(e.Item.DataItem("FromTransferDate"))

                If RowCSS = "class='BODY0'" Then
                    RowCSS = "class='BODY1'"
                Else
                    RowCSS = "class='BODY0'"
                End If
                litFromCompanyName.Text = GetCompanyNameByCompanyID(e.Item.DataItem("FromCompanyID"))
                litFromWHID.Text = e.Item.DataItem("FromWHID").ToString
                litFromUpdateStock.Text = ShowSymbol(e.Item.DataItem("FromUpdateStock"))
                litToCompanyName.Text = GetCompanyNameByCompanyID(e.Item.DataItem("ToCompanyID"))
                litToWHID.Text = clsWebUtility.blankHTML(e.Item.DataItem("ToWHID").ToString)
                litToTransferDate.Text = clsWebUtility.blankHTML(ShowShortDate(e.Item.DataItem("ToTransferDate")))
                litToUserName.Text = clsWebUtility.blankHTML( _
                                            clsWebUtility.SplitOnlyFName( _
                                                  (e.Item.DataItem("ToUserName").ToString) _
                                                                        ) _
                                                            )
                litToUpdateStock.Text = clsWebUtility.blankHTML(ShowSymbol(e.Item.DataItem("ToUpdateStock")))
                litRequestID.Text = clsWebUtility.GetRequestLink(e.Item.DataItem("JobID").ToString, e.Item.DataItem("JobID").ToString, "&nbsp;")
            Else
                litNO.Text = "&nbsp;"
                litTransferID.Text = "&nbsp;"
                litFromTransferDate.Text = "&nbsp;"
                litFromCompanyName.Text = "&nbsp;"
                litFromWHID.Text = "&nbsp;"
                litFromUpdateStock.Text = "&nbsp;"
                litToCompanyName.Text = "&nbsp;"
                litToWHID.Text = "&nbsp;"
                litToTransferDate.Text = "&nbsp;"
                litToUserName.Text = "&nbsp;"
                litToUpdateStock.Text = "&nbsp;"
                litRequestID.Text = "&nbsp;"
            End If

            If PrevDate <> e.Item.DataItem("FromTransferDate").ToString Then
                PrevDate = e.Item.DataItem("FromTransferDate").ToString
                litDateSparate.Text = "<tr><td colspan='17' style='background-color:#83DEB0;color:#060;' align='center'>" & CDate(e.Item.DataItem("FromTransferDate")).ToString("dd MMM yyyy") & "</td></tr>"
            End If

            'litFromCompanyNameName()
            'litFromWHID()
            'litFromTransferDate()
            'litFromProductName()
            'litFromLotID()
            'litFromQuantity()
            'litFromUnit()
            'litFromUpdateStock()
            'litRequestID()
            'litToCompanyName()
            'litToWHID()
            'litToLotID()
            'litToTransferDate()
            'litToUserName()
            'litToUpdateStock()

            litRowClass.Text = RowCSS
            litFromProductName.Text = clsWebUtility.GenProductLink( _
                                                        e.Item.DataItem("FromProductID").ToString, _
                                                        e.Item.DataItem("FromProductName").ToString, "")
            litFromLotID.Text = e.Item.DataItem("FromLotID").ToString
            litFromQuantity.Text = e.Item.DataItem("FromQuantity").ToString
            litFromUnit.Text = e.Item.DataItem("FromUnit").ToString

            litToLotID.Text = clsWebUtility.blankHTML( _
                                                        IIf(e.Item.DataItem("ToLotID").ToString = "0", "", e.Item.DataItem("ToLotID").ToString) _
                                                      )

        End If

    End Sub
    

    Private Sub chkPending_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkPending.CheckedChanged
        LoadRpt()
    End Sub

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnSearch.Click
        LoadRpt()
    End Sub

    Protected Sub btnPrevMonth_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnPrevMonth.Click

    End Sub

    Protected Sub btnAdd_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnAdd.Click
        Response.Redirect("StockTransferEntry.aspx")
    End Sub

    Private Function GetCompanyNameByCompanyID(ByVal CompanyID As Integer)
        Dim _conn As SqlConnection = DBConnection.connectionEnt
        Dim oCompany As New clsCompany(_conn)
        Return oCompany.GetCompanyNameByCompanyID(CompanyID)
    End Function

    
End Class