Imports PurchaseLocalStock
Partial Public Class StoreChkStockSelectPrint
    Inherits System.Web.UI.Page
    Dim dtSource As DataTable
    Dim _ChkDate As DateTime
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
#End Region
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        GetParam()
        If Not IsPostBack Then
            If HID.Value <> 0 And HItemNo.Value <> 0 Then
                BindRange()
                BindProductSelect()
            End If
            litPrintDate.Text = Date.Now.ToString("dd MMM yyyy HH:mm:ss")
        End If
    End Sub

    Private Sub GetParam()
        If Request("ID") IsNot Nothing Then : HID.Value = Request("ID").Trim.ToLower : Else : HID.Value = 0 : End If
        If Request("Mode") IsNot Nothing Then : HMode.Value = Request("Mode").Trim.ToLower : Else : HMode.Value = "" : End If
        If Request("ItemNo") IsNot Nothing Then : HItemNo.Value = Request("ItemNo").Trim.ToLower : Else : HItemNo.Value = 0 : End If
    End Sub
    Private Sub BindMonth()
        '**** Head ***********
        Dim listM As New List(Of clsChkStockMonthClass)
        Dim _MonthBL As clsChkStockMonthBL = GetMonthBL()
        listM = _MonthBL.GetClass(" WHERE ID = " & HID.Value)
        If listM.Count > 0 Then
            With listM(0)
                litID.Text = .ID
                litMonth.Text = clsWebUtility.GetThaiMonth(.ChkMonth)
                litYear.Text = .ChkYear + 543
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
                litChkDate.Text = clsWebUtility.GetThaiDate(.ChkDate)
                _ChkDate = .ChkDate
            End With
        End If

    End Sub
    Private Sub BindProductSelect()
        Dim oS As New clsStore(DBConnection.connection, DBConnection.GetCompanyID(DBConnection.poCompany))
        dtSource = oS.GetStockSummary("", "", "", "", _ChkDate.ToString("dd MMM yyyy 23:59:00"), False, False, False, _
                                      "", _
                                      GetProductsBL.GetProductIDQuery(HID.Value, HItemNo.Value) _
                                      )
        If dtSource.Rows.Count > 0 Then
            dtSource = New DataView(dtSource, "", "ProductNameShow ASC,LocQty DESC", DataViewRowState.CurrentRows).ToTable()
        End If
        '<td class="TdBorderThin">ลำดับ</td>
        '<td class="TdBorderThin">ชื่ออะไหล่</td>
        '<td class="TdBorderThin">Shelf</td>
        '<td class="TdBorderThin">Min</td>
        '<td class="TdBorderThin">Max</td>
        '<td class="TdBorderThin">ยอดปัจจุบัน</td>
        '<td class="TdBorderThin">ยอดคงเหลือ</td>

        Dim _tr As String = "", _pid As String = "", _pname As String = "", _WHID As String = "", _Unit As String = "", _LocationID As String = ""
        Dim _Min As Double = 0, _Max As Double = 0
        Dim _LocQty As Double = 0, OldProductName As String = ""
        Dim _Runing As Integer = 0, CurrPname As String = "", CurrRuning As String = ""
        For i As Integer = 0 To dtSource.Rows.Count - 1
            _pid = dtSource(i)("ProductID").ToString.Trim
            _pname = dtSource(i)("ProductNameShow").ToString.Trim
            _LocationID = dtSource(i)("LocationID").ToString
            _Unit = dtSource(i)("Unit").ToString
            _Min = IIf(dtSource(i)("StockMin").ToString <> "", dtSource(i)("StockMin"), 0)
            _Max = IIf(dtSource(i)("StockMax").ToString <> "", dtSource(i)("StockMax"), 0) 'dtSource(i)("StockMax").ToString
            _LocQty = 0
            If dtSource(i)("LocQty") IsNot DBNull.Value Then
                _LocQty = dtSource(i)("LocQty")
            End If
            If OldProductName <> _pname Then
                CurrPname = _pname
                OldProductName = _pname
                _Runing += 1
                CurrRuning = _Runing
            Else
                CurrPname = "&nbsp;"
                CurrRuning = "&nbsp;"
            End If

            _tr &= "<tr height='25'>"
            _tr &= "<td align='center'>" & CurrRuning & "</td>"
            _tr &= "<td >" & CurrPname & "</td>"
            _tr &= "<td align='center'>" & _LocationID & "</td>"
            _tr &= "<td align='center'>" & _Min & "</td>"
            _tr &= "<td align='center'>" & _Max & "</td>"
            _tr &= "<td align='right'>" & _LocQty & "&nbsp;</td>"
            _tr &= "<td >&nbsp;</td>"
            _tr &= "</tr>"

        Next
        litRows.Text = _tr
    End Sub

  

 

 


End Class