Imports System.Data
Imports AcessData
Imports PurchaseLocalData
Imports PurchaseLocalStock
Imports System.Data.SqlClient
Imports PINE.Common.DocumentTrace.Data
Imports PINE.Common.DocumentTrace.BL
Imports PINE.Utility.DataConvertion
Public Class DocumentReceive
    Inherits System.Web.UI.Page
    Private _PurchaseID As String = ""
    Private _SupplierID As String = ""
    Private _SupplierName As String = ""
    Protected _OldProductName As String = ""
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not IsPostBack Then
                GetParameter()
                BindingControl()
            End If
        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    Private Sub GetParameter()
        Try
            hidPurchaseID.Value = Request("PurchaseID")
        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    Private Sub BindingControl()
        Try
            Dim clsPurchaseLocal As New clsPurchaseLocal(DBConnection.connection)
            Dim dt As New DataTable
            dt = clsPurchaseLocal.GetPurchaseOrderByID(hidPurchaseID.Value, 0)
            For Each row As DataRow In dt.Rows
                litSupplierName.Text = row("SupplierName").ToString
                radin.Checked = True
                raout.Checked = False 'row("IsOverseas")
                litInvNo.Text = row("InvNO").ToString
                litLotShipment.Text = row("LotShipment").ToString
            Next
            dt = New DataTable
            dt = clsPurchaseLocal.GetPurchaseOrderDetail(hidPurchaseID.Value, 0)
            ViewState("DT") = dt
            ListView1.DataBind()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Protected Sub ListView1_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.ListViewItemEventArgs) Handles ListView1.ItemDataBound
        If e.Item.ItemType = ListViewItemType.DataItem Then
            Dim HProductName As HiddenField = e.Item.FindControl("HProductName")
            Dim litProductName As Literal = e.Item.FindControl("litProductName")
            Dim ListView2 As ListView = e.Item.FindControl("ListView2")
            If HProductName.Value.Trim <> _OldProductName Then
                litProductName.Text = HProductName.Value.Trim
            Else
                litProductName.Text = "&nbsp;"
            End If


            _OldProductName = HProductName.Value.Trim
            Dim dt As New DataTable
            dt = clsPurchaseReceive.GetBlankDetailDT
            For i As Integer = 0 To 5
                With dt
                    Dim row As DataRow
                    row = .NewRow()
                    row("ReceiveDetailID") = 0 'จะไปใส่ตอน Insert
                    row("ReceiveID") = 0 'จะไปใส่ตอน Insert
                    row("ItemNo") = i + 1
                    row("ProductID") = ""
                    row("LotID") = 0 'ยังไม่รู้ Lot
                    row("WHID") = ""
                    row("LotSupplier") = ""
                    row("Quantity") = 0
                    row("Note") = ""
                    .Rows.Add(row)
                End With
            Next
            'Dim clsShipment As New clsShipment(DBConnection.connection)
            ''Dim dt As New DataTable
            If ListView2 IsNot Nothing Then
                ListView2.DataSource = dt 'DefaultRow(clsShipment.GetShipmentReceive(CInt(hidShipmentID.Value), CInt(0), String.Empty))
                ListView2.DataBind()
            End If
        End If
    End Sub

    Protected Sub DataPager1_PreRender(ByVal sender As Object, ByVal e As EventArgs) Handles DataPager1.PreRender
        Try
            Dim CurrentPage As Integer = CInt(DataPager1.StartRowIndex / (DataPager1.PageSize)) + 1
            Dim TotalPage As Integer = CInt(DataPager1.TotalRowCount / DataPager1.PageSize)
            litCurrentPage.Text = CurrentPage
            litTotalPage.Text = IIf(TotalPage = 0, 1, TotalPage)

            '******** ถ้ามีหน้าเดียวแล้ว มีข้อมูลไม่ถึง 12 แถว (Ex.DataPager1.PageSize = 12)
            If DataPager1.StartRowIndex = 0 And ViewState("DT") IsNot Nothing Then
                Dim DT As DataTable = ViewState("DT")
                Dim _BlankItems As Integer = 0

                If DT.Rows.Count < DataPager1.PageSize Then
                    _BlankItems = DataPager1.PageSize - DT.Rows.Count
                End If

                If _BlankItems > 0 Then
                    For i = 1 To _BlankItems
                        Dim EmptyRow As DataRow = DT.NewRow()
                        'EmptyRow("LotSupplier") = "&nbsp;"
                        DT.Rows.Add(EmptyRow)
                    Next
                    ViewState("DT") = DT
                End If
            End If
            'ถ้าเป้นหน้าสุดท้าย 
            If CurrentPage = TotalPage And ViewState("DT") IsNot Nothing Then
                'หาว่าหน้าสุดท้ายที่เหลือขาดกี่ Item ถึงเต็มหน้า
                'เช่น แถวทั้งหมด 30 แถว หน้าละ 12 แถว
                '30 Mod 12 = .66 ปัดเศษ .7 
                'ดังนั้น เหลืออีก 12 - 7  = 3 item ถึงเต็ม หน้าสุดท้าย
                Dim DT As DataTable = ViewState("DT")
                Dim _BlankItems As Integer = 0
                Dim LeaveItems As Integer = (DT.Rows.Count Mod DataPager1.PageSize)  'Item ที่เหลืออยู่ในหน้าสุดท้าย  แต่ไม่เต็มหน้า
                If LeaveItems > 0 Then 'ถ้ามีItems เหลืออยู๋ในหน้าสุดท้าย
                    _BlankItems = DataPager1.PageSize - LeaveItems
                End If

                If _BlankItems > 0 Then
                    For i = 1 To _BlankItems
                        Dim EmptyRow As DataRow = DT.NewRow()
                        'EmptyRow("LotSupplier") = "&nbsp;"
                        DT.Rows.Add(EmptyRow)
                    Next
                    ViewState("DT") = DT
                End If
            End If
            If ViewState("DT") IsNot Nothing Then
                Dim DT As DataTable = ViewState("DT")
                If DT.Rows.Count > 0 Then
                    '' List View ++++
                    ListView1.DataSource = DT
                    ListView1.DataBind()
                End If
            End If
        Catch ex As Exception
            Throw ex
        End Try
    End Sub
End Class