Imports PINE.Common.DocumentTrace.BL
Imports PINE.Common.DocumentTrace.Data
Imports PurchaseLocalData
Partial Public Class PurchasingPreview
    Inherits System.Web.UI.Page
    Dim thisCluster As String = "2P"
#Region "Font"
    Protected Friend fsMS8 As Integer
    Protected Friend fsMSA As Integer
    Protected Friend fsMSC As Integer
    Protected Friend fsTable As Integer
    Protected Friend fsPine As Integer
    Protected Friend fsAddr As Integer
    Protected Friend fsPO As Integer
#End Region

#Region "Friend Table Report"
    Protected Friend HeaderReport As New DataTable
    Protected Friend cCurrency As String
    Protected Friend pageCurrent As Integer
    Protected Friend pageEnd As Integer
#End Region

    Dim currentPage As Integer = 1
    Dim recordsPerPage As Integer = 20

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsNothing(Request.QueryString("Page")) Then
            currentPage = CInt(Request.QueryString("Page"))
        End If
        If Not IsPostBack Then
            SetFontSize()
            GetParameter()
            BindingHeaderReport()
            BindingPagerAndGrid()
            BindingQRCode()
            ' Document Trace
            Dim BL As New DocumentTraceBL(DBConnection.connection)
            BL.Insert(New DocumentTraceClass(0, "P/O", hidPOID.Value, Trim(hidPOID.Value) & "R" & Trim(hidRID.Value), Session("UserName"), Now, "P"))
        End If
    End Sub

#Region "Set Value Font Size Page"
    Private Sub SetFontSize()
        If InStr(Request.ServerVariables("HTTP_USER_AGENT"), "MSIE 6.0") > 0 Then
            fsMS8 = 5
            fsMSA = 6
            fsMSC = 8
            fsTable = 7
            fsPine = 20
            fsAddr = 6
            fsPO = 10
        Else
            fsMS8 = 8
            fsMSA = 10
            fsMSC = 10
            fsTable = 12
            fsPine = 20
            fsAddr = 9
            fsPO = 14
        End If
    End Sub
#End Region

#Region "GetParameter"
    Private Sub GetParameter()
        hidPOID.Value = Trim(Request("PurchaseID"))
        hidRID.Value = Trim(Request("RevisionID"))
    End Sub
#End Region

    Private Sub BindingHeaderReport()
        Dim clsReport As New clsReport(DBConnection.connection)
        HeaderReport = clsReport.GetHeaderPurchaseReport(hidPOID.Value, hidRID.Value)
    End Sub

    Private Sub BindingPagerAndGrid()
        Dim clsReport As New clsReport(DBConnection.connection)
        Dim DetailReport As New DataTable
        DetailReport = clsReport.GetDetailPurchaseReport(hidPOID.Value, hidRID.Value)
        Dim itemCount As Integer = DetailReport.Rows.Count
        Dim row As Integer = DetailReport.Rows.Count Mod recordsPerPage
        Dim rowDefualt As Integer = 0
        If row > 0 Then
            rowDefualt = recordsPerPage - row
            For i As Integer = 1 To rowDefualt
                Dim drRow As DataRow = DetailReport.NewRow
                DetailReport.Rows.Add(drRow)
            Next
        End If

        Dim page As PagedDataSource = New PagedDataSource
        page.DataSource = DetailReport.DefaultView
        page.AllowPaging = True
        page.PageSize = recordsPerPage
        page.CurrentPageIndex = currentPage - 1

        CreatePaging(DetailReport.Rows.Count, page.PageCount, itemCount)

        If DetailReport.Rows.Count > 0 Then cCurrency = DetailReport.Rows(0)("Currency").ToString
        RepeaterDetail.DataSource = page
        RepeaterDetail.DataBind()
    End Sub

    Private Sub BindingQRCode()
        Dim qr As String = ""
        qr = DBConnection.GetCompanyID(DBConnection.poCompany).ToString().Trim & " "
        qr &= thisCluster & " "
        qr &= hidPOID.Value
        Dim qrEncode As String = HttpContext.Current.Server.UrlEncode(qr)
        litQR.Text = "<img id='imgQRcode' width='120' height='120' alt='" & qr & "' src='../QRcode.ashx?code=" & qrEncode & "' />"
    End Sub
    Sub CreatePaging(ByVal intTotalRecords As Integer, ByVal intTotalPages As Integer, ByVal itemCount As Integer)
        If intTotalRecords Mod recordsPerPage = 0 Then
            intTotalPages = CInt(Int(intTotalRecords / recordsPerPage))
        Else
            intTotalPages = CInt(Int(intTotalRecords / recordsPerPage) + 1)
        End If
        pageCurrent = currentPage
        pageEnd = intTotalPages
        TotalMessages.Text = "Page <b>" & currentPage & "</b> of <b>" & intTotalPages & "</b>"
        RecordsCount.Text = "<b> Total : " & itemCount & "</b> Records"
        Dim i As Integer
        Dim NavigationText As String = ""
        'If currentPage > 1 Then
        '    NavigationText += "<a href=" & Request.ServerVariables("SCRIPT_NAME") & "?PurchaseID=" & hidPOID.Value & "&RevisionID=" & hidRID.Value & "&Page=" & currentPage - 1 & "><<</a> "
        'End If
        For i = 1 To intTotalPages
            If currentPage = i Then
                NavigationText += "<b>" & i & "</b>    "
            Else
                NavigationText += "<a href=" & Request.ServerVariables("SCRIPT_NAME") & "?PurchaseID=" & hidPOID.Value & "&RevisionID=" & hidRID.Value & "&Page=" & i & ">" & i & "</a> "
            End If
        Next i
        'If currentPage < intTotalPages Then
        '    NavigationText += "<a href=" & Request.ServerVariables("SCRIPT_NAME") & "?PurchaseID=" & hidPOID.Value & "&RevisionID=" & hidRID.Value & "&Page=" & currentPage + 1 & ">>></a> "
        'End If
        PagingLabel.Text = NavigationText
    End Sub
    'Protected Function ShowProductName(ByVal ProductID As String, ByVal ProductName As String) As String
    '    '<!-- ถ้าเป็นProductID ที่ตั้งใหม่ (จะไม่มีขีด) ให้แสดงชื่อ ProductName ด้วย  เพราะตอนPost มาจาก PR SProductNAme คือส่วนของ Detail,color..... -->
    '    If ProductID.Trim.Contains("-") = False Then
    '        Return ProductName.Trim & "&nbsp;"
    '    Else
    '        Return ""
    '    End If
    'End Function
End Class