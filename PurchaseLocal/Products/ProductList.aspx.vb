Imports AcessData
Imports System.Data
Imports System.Data.SqlClient

Partial Public Class ProductList
    Inherits System.Web.UI.Page
    Dim clsSupplier As New PurchaseLocalStock.clsSuppliers(DBConnection.connection)
    Dim _ProductID As String = ""
    Dim _Mode As String = ""
    Private Sub ProductEntry_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        Dim clsWebUtility As New clsWebUtility
        clsWebUtility.ShowMasterDetail(Master)
        clsWebUtility.litPageName.Text = "Products"
        clsWebUtility.litMode.Text = " List "
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        '****************** ย้าย ระบบ Product ไปอยู่ที่ Project LocalCommonWeb ************************
        'Response.Redirect("/LocalCommonWeb/Product/ProductList.aspx")
        '*********************************************
        If Not IsPostBack Then
            ShowData("")
        End If
    End Sub



    Private Sub ShowData(ByVal ProductName As String)
        Dim clsProducts As New PurchaseLocalStock.clsProducts(DBConnection.connection)
        Dim dtRaw As DataTable = clsProducts.GetProducs("", ProductName, True)
        If dtRaw.Rows.Count = 0 Then Exit Sub
        Dim StrHeadTable As String = "<table width='100%' border='0' cellspacing='0' cellpadding='0' class='DETAIL_TABLE'>"
        Dim StrFooterTable As String = "</table>"
        Dim strContent As String = ""
        Dim dtDistinctL1 As DataTable = New DataView(dtRaw, "", "L1_ID", DataViewRowState.CurrentRows).ToTable(True, "L1_ID")
        'Dim dtDistinctL2 As DataTable = New DataView(dtRaw, "", "L2_ID", DataViewRowState.CurrentRows).ToTable(True, "L2_ID")
        'Dim dtDistinctL3 As DataTable = New DataView(dtRaw, "", "L3_ID", DataViewRowState.CurrentRows).ToTable(True, "L3_ID")
        'Dim dtDistinctL4 As DataTable = New DataView(dtRaw, "", "L4_ID", DataViewRowState.CurrentRows).ToTable(True, "L4_ID")


        If dtDistinctL1.Rows.Count > 0 Then
            For i As Integer = 0 To dtDistinctL1.Rows.Count - 1
                Dim L1_ID As String = dtDistinctL1.Rows(i)("L1_ID").ToString()
                strContent &= "  <tr><td width='65' align='right' class='TD_RedBG' height='30'>Level 1&nbsp;: &nbsp;</td><td colspan='4' class='TD_RedBG' >" & clsProducts.GetProductID_L1_OneField(L1_ID, " L1_Name") & "</th></tr>"
                '---------- L2 ----------------------
                'Dim drL2() As DataRow = dtRaw.Select(, "L2_ID", DataViewRowState.CurrentRows)
                Dim dtDistinctL2 As DataTable = New DataView(dtRaw, "ProductID LIKE '" & L1_ID & "%'", "L2_ID", DataViewRowState.CurrentRows).ToTable(True, "L2_ID")
                For Each _drL2 As DataRow In dtDistinctL2.Rows
                    Dim L2_ID As String = _drL2.Item("L2_ID").ToString
                    strContent &= " <tr><td height='20' colspan='4'  class='BG_LightPurple' style='color:White; font-weight:bold'>&nbsp;&nbsp;Level 2 : " & clsProducts.GetProductID_L2_OneField(L2_ID, " L2_Name") & "</td></tr>"
                    '---------- L3 ----------------------
                    Dim dtDistinctL3 As DataTable = New DataView(dtRaw, "ProductID LIKE '" & L1_ID & L2_ID & "%'", "L3_ID", DataViewRowState.CurrentRows).ToTable(True, "L3_ID")
                    For Each _drL3 As DataRow In dtDistinctL3.Rows
                        Dim L3_ID As String = _drL3.Item("L3_ID").ToString
                        strContent &= " <tr><td height='20' colspan='4'  class='BG_LightRed' style='color:#F33; font-weight:bold'>&nbsp;&nbsp;&nbsp;&nbsp;Level 3 : " & clsProducts.GetProductID_L3_OneField(L3_ID, " L3_Name") & "</td></tr>"
                        '---------- L4 ----------------------
                        Dim drL4() As DataRow = dtRaw.Select("ProductID LIKE '" & L1_ID & L2_ID & L3_ID & "%'", "ProductNameShow", DataViewRowState.CurrentRows)
                        strContent &= "<tr><td>&nbsp;</td><td>"
                        strContent &= " <table width='100%'  cellspacing='0' cellpadding='3' border='1'  bordercolor='#FFCCCC'>"
                        Dim HalfRecord As Integer = 0
                        If drL4.Length > 0 Then
                            HalfRecord = Math.Ceiling(drL4.Length / 2)
                        End If
                        For j As Integer = 0 To HalfRecord - 1
                            '---------- ใส่ค่า Product ซ้าย  & ขวา  -------------------------
                            strContent &= " <tr>"
                            'Col Left 
                            strContent &= "  <td width='50' align='right' class='TdBorderThin BorderRed2 ArGray12' >" & j + 1 & ".</td> " & _
                                          "  <td width='145' align='center' class='TdBorderThin BorderRed2 ArGray12' >" & _
                                             clsWebUtility.GenProductLink(drL4(j).Item("ProductID"), drL4(j).Item("ProductID"), "ArGray12WithLine") & _
                                          "  </td>" & _
                                          "  <td width='40%' class='TdBorderThin BorderRed2'>" & _
                                                clsWebUtility.GenProductLink(drL4(j).Item("ProductID"), drL4(j).Item("ProductNameShow"), "ArGray12WithLine") & _
                                          "  </td>"
                            'Col Right
                            If (HalfRecord + j) <= (drL4.Length - 1) Then ' Index ดังนั้น (drL3.Length - 1)
                                strContent &= "<td width='50' align='right' class='TdBorderThin BorderRed2 ArGray12'>" & (HalfRecord + j) + 1 & ".</td> " & _
                                              "<td width='145' align='center' class='TdBorderThin BorderRed2 ArGray12'>" & _
                                              clsWebUtility.GenProductLink(drL4(HalfRecord + j).Item("ProductID"), drL4(HalfRecord + j).Item("ProductID"), "ArGray12WithLine") & _
                                              "</td>" & _
                                              "<td width='40%' class='TdBorderThin BorderRed2'>" & _
                                              clsWebUtility.GenProductLink(drL4(HalfRecord + j).Item("ProductID"), drL4(HalfRecord + j).Item("ProductNameShow"), "ArGray12WithLine") & _
                                              "</td>"
                            Else
                                strContent &= "  <td width='200'  colspan='2' class='TdBorderThin BorderRed2'>&nbsp;</td>" & _
                                            "    <td width='40%' colspan='2' class='TdBorderThin BorderRed2'>&nbsp;</td>"
                            End If
                            strContent &= "</tr>"
                            '----------END ใส่ค่า Product ซ้าย  & ขวา   ------------------------
                        Next
                        strContent &= "</table>"
                        strContent &= "</td></tr>"
                        '----------END L4 ---------------------
                    Next
                    '----------END L3 ----------------------


                Next
                '----------END L2 ----------------------

                strContent &= "  "
            Next

        End If

        litTableHTML.Text = StrHeadTable & strContent & StrFooterTable
    End Sub

    Protected Sub btAdd_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btAdd.Click
        Response.Redirect("ProductEntry.aspx?btmode=add")
    End Sub

    Protected Sub btFind_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btFind.Click
        ShowData(txtProductName.Text.ToString)
    End Sub
End Class