Imports PurchaseLocalStock
Partial Public Class StoreChkStockMonthList
    Inherits System.Web.UI.Page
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
    Private Function GetProductsChkBL() As clsChkStockProductsBL
        Static ProductsChkBL As clsChkStockProductsBL = Nothing
        If ProductsChkBL Is Nothing Then
            ProductsChkBL = New clsChkStockProductsBL(DBConnection.connection)
        End If
        Return ProductsChkBL
    End Function
#End Region
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not IsPostBack Then
                GetDDL(Date.Today.Year)
                btnFind_Click(Nothing, Nothing)
            End If
        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    Private Sub GetDDL(ByVal _YID As String)
        Dim dtY As DataTable = clsWebUtility.YearList
        With ddlYear
            .DataSource = dtY
            .DataValueField = "id"
            .DataTextField = "y"
            .DataBind()
        End With
        If _YID <> "" Then : ddlYear.SelectedValue = _YID : End If
    End Sub

    Protected Sub btnFind_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnFind.Click
        Dim listM As New List(Of clsChkStockMonthClass)
        Dim listRAll As New List(Of clsChkStockRangeClass)
        Dim listR As New List(Of clsChkStockRangeClass)
        Dim listP As New List(Of clsChkStockProductsClass)
        Dim MBL As clsChkStockMonthBL = GetMonthBL()
        Dim RBL As clsChkStockRangeBL = GetRangeBL()
        listM = MBL.GetClass(" WHERE ChkYear = " & ddlYear.SelectedValue & " ORDER BY chkMonth DESC,ID ") ' เดือนล่าสุดอยู่บน
        If listM.Count > 0 Then
            listRAll = RBL.GetClass(" WHERE ID IN (" & getIDs(listM) & ") ORDER BY ChkDate ")
        End If
        Dim HeadTable As String = "<table width='100%' border='0' cellspacing='0' cellpadding='2' class='DETAIL_TABLE'>"
        Dim FooterTable As String = "</table>"
        Dim _tr As String = "", ID As Integer = 0
        Dim btMonthEdit As String = "", btMonthEditPattern As String = "<a href='StoreChkStockMonthEntry.aspx?Mode={0}&ID={1}' class='{2}'>&nbsp;&nbsp;{3}</a>"
        Dim btRangeEdit As String = "", btRangeEditPattern As String = "<a href='StoreChkStockRangeEntry.aspx?Mode={0}&ID={1}&ItemNo={2}' class='{3}'>&nbsp;&nbsp;{4}</a>"
        Dim LinkProducts As String = "", btSelectEntryPattern As String = "<a class='ArGray12B' href='StoreChkStockSelectEntry.aspx?Mode={0}&ID={1}&ItemNo={2}'>{3} &nbsp;&nbsp;[{4}]</a>"
        Dim btSelectViewPattern As String = "<a class='ArGray12B' href='StoreChkStockFinalView.aspx?Mode={0}&ID={1}&ItemNo={2}'>{3} &nbsp;&nbsp;[{4}]</a>"

        For Each _M As clsChkStockMonthClass In listM
            With _M
                ID = .ID
                '--------- ส่วนของ การสร้าง Month-------------------------------------
                If .Complete = False Then : btMonthEdit = String.Format(btMonthEditPattern, "edit", ID, "ACTION_BUTTON_SMALL", " Edit ") : Else : btMonthEdit = String.Format(btMonthEditPattern, "complete", ID, "ACTION_BUTTON_GREEN_SMALL", " View ") : End If
                _tr &= "<tr><td align='left' class='BG_LightRed' style='font-size:16px; color:#800000; font-weight: bold;'  height='25' colspan='2'>&nbsp;&nbsp;" & MonthName(.ChkMonth) & " &nbsp; " & .ChkYear & " &nbsp;&nbsp;&nbsp;" & btMonthEdit & "</td></tr>"
                '----------------------------------------------------------------
                listR = listRAll.FindAll(Function(x) x.ID = ID)
                For Each _r As clsChkStockRangeClass In listR
                    '--------- ส่วนของ การสร้าง Range --------------------------------
                    If _r.Complete = False Then : btRangeEdit = String.Format(btRangeEditPattern, "edit", ID, _r.ItemNo, "ACTION_BUTTON_SMALL", " Edit ") : Else : btRangeEdit = String.Format(btRangeEditPattern, "complete", ID, _r.ItemNo, "ACTION_BUTTON_GREEN_SMALL", " View ") : End If
                    '--------- ส่วนของ Link เพื่อเข้าไปหน้าจอ เลือกตรวจอะไหล่อะไรบ้าง /หรือถ้ามีข้อมูลอะไหล่ที่จะตรวจอยุ่แล้ว ให้ไปหน้า View เลย
                    listP = GetProductsChkBL.GetClass("WHERE ID =" & ID & " AND ItemNo = " & _r.ItemNo)
                    If listP.Count > 0 Then
                        LinkProducts = String.Format(btSelectViewPattern, "view", ID, _r.ItemNo, _r.Detail, _r.ChkDate.ToString("dd MMM yyyy"))
                    Else
                        LinkProducts = String.Format(btSelectEntryPattern, "edit", ID, _r.ItemNo, _r.Detail, _r.ChkDate.ToString("dd MMM yyyy"))
                    End If
                    '--------------------------------------------------------------------------------------------
                    _tr &= " <tr><td height='20' colspan='2' class='BG_LightRed2 ArGray12B'>&nbsp;&nbsp;#" & _r.ItemNo & " : " & LinkProducts & "&nbsp;&nbsp;&nbsp;" & btRangeEdit & "</td></tr> "
                Next
                '----------- เพิ่มปุ่ม Add Range --------------------------------------
                _tr &= GetProductNotChkStock(.ChkMonth, .ChkYear) 'ดูว่ายังมี Product ที่ยังไม่ได้เช็ต Stock ณเดือนนี้อีกใหม
                btRangeEdit = String.Format(btRangeEditPattern, "add", ID, 0, "ACTION_BUTTON_SMALL", " Add New ")
                _tr &= " <tr><td height='20' colspan='2' class='BG_LightRed2' style='color:#F33; font-weight:bold'>&nbsp;" & btRangeEdit & "</td></tr> "
                _tr &= " <tr><td width='65'>&nbsp;</td><td >&nbsp;</td></tr>"
                '-----------------------------------------------------------------
            End With
        Next

        litMonthYear.Text = HeadTable & _tr & FooterTable
    End Sub
    Private Function getIDs(ByVal l As List(Of clsChkStockMonthClass)) As String
        Dim Output As String = ""
        Dim _r As clsChkStockMonthClass
        For i As Integer = 0 To l.Count - 1
            _r = l(i)
            Output &= _r.ID
            If i <> (l.Count - 1) Then
                Output &= ","
            End If
        Next
        Return Output
    End Function
    Private Function GetProductNotChkStock(ByVal _Month As Integer, ByVal _Year As Integer) As String
        Dim _trForStockNotChk As String = ""
        Dim listP As New List(Of clsChkStockProductsClass)
        listP = GetProductsChkBL.GetClassNotChkStock(True, _Month, _Year, DBConnection.GetCompanyID(DBConnection.poCompany))
        If listP.Count > 0 Then
            _trForStockNotChk = " <tr><td height='20' colspan='2' class='BG_LightRed2' >&nbsp;" & _
                                  "<a style='color:#F33; font-weight:bold; text-decoration: none; border-bottom: 1px solid red;' href='StoreChkStockRemainView.aspx?M=" & _Month & "&Y=" & _Year & "&Mode=View'>Not checked !</a>" & _
                                  "</td></tr> "
        End If
        Return _trForStockNotChk
    End Function

    Protected Sub btAddNew_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btAddNew.Click
        Response.Redirect("StoreChkStockMonthEntry.aspx?Mode=add")
    End Sub

    Protected Sub btnNext_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnNext.Click
        ddlYear.SelectedValue = ddlYear.SelectedValue + 1
        btnFind_Click(Nothing, Nothing)
    End Sub

    Private Sub btnPrev_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnPrev.Click
        ddlYear.SelectedValue = ddlYear.SelectedValue - 1
        btnFind_Click(Nothing, Nothing)
    End Sub
End Class