Imports PurchaseLocalStock
Partial Public Class StoreChkStockRangeEntry
    Inherits System.Web.UI.Page

#Region "Data Management"

    Private Function GetBL() As clsChkStockRangeBL
        Static BL As clsChkStockRangeBL = Nothing
        If BL Is Nothing Then
            BL = New clsChkStockRangeBL(DBConnection.connection)
        End If
        Return BL
    End Function
    Private Function GetMonthBL() As clsChkStockMonthBL
        Static MonthBL As clsChkStockMonthBL = Nothing
        If MonthBL Is Nothing Then
            MonthBL = New clsChkStockMonthBL(DBConnection.connection)
        End If
        Return MonthBL
    End Function
    Private Function GetEmpBL() As clsEmployeeBL
        Static EmpBL As clsEmployeeBL = Nothing
        If EmpBL Is Nothing Then
            EmpBL = New clsEmployeeBL(DBConnection.connectionEnt)
        End If
        Return EmpBL
    End Function
#End Region
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        GetParam()
        If Not IsPostBack Then
            If HMode.Value = "add" Then
                GetDateDefault()
                BindMonth()
                GetDDL("")
            ElseIf HMode.Value = "edit" And HID.Value <> "0" And HItemNo.Value <> "0" Then
                BindRange()
            ElseIf HMode.Value = "complete" Then
                BindRange()
                btSave.Visible = False
            End If
        End If
    End Sub

    Private Sub GetParam()
        If Request("ID") IsNot Nothing Then : HID.Value = Request("ID").Trim.ToLower : Else : HID.Value = 0 : End If
        If Request("Mode") IsNot Nothing Then : HMode.Value = Request("Mode").Trim.ToLower : Else : HMode.Value = "" : End If
        If Request("ItemNo") IsNot Nothing Then : HItemNo.Value = Request("ItemNo").Trim.ToLower : Else : HItemNo.Value = 0 : End If
    End Sub

    Protected Sub btSave_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btSave.Click
        If txtDetail.Text <> "" And txtChkDate.Text <> "" Then
            Dim AffectRow As Integer = 0
            Dim BL As clsChkStockRangeBL = GetBL()
            If HMode.Value = "add" Then
                Dim NewItemNo As Integer = -1
                NewItemNo = BL.GetNextID(HID.Value)
                Dim listR As New List(Of clsChkStockRangeClass)
                listR.Add(New clsChkStockRangeClass(HID.Value, NewItemNo, CDate(txtChkDate.Text), txtDetail.Text.Trim, False, Nothing, Nothing, False, False))
                AffectRow = BL.Insert(listR)
            ElseIf HMode.Value = "edit" And HID.Value <> "0" And HItemNo.Value <> "0" Then
                AffectRow = BL.Update(HID.Value, HItemNo.Value, CDate(txtChkDate.Text), txtDetail.Text.Trim, chkComplete.Checked, txtCompleteDate.Text, ddlCompleteBy.SelectedValue)
            End If
            If AffectRow > 0 Then
                btBack_Click(Nothing, Nothing)
            End If
        End If
    End Sub
    Private Sub GetDateDefault()
        txtChkDate.Text = Date.Today.ToString("dd MMM yyyy")
    End Sub
    Private Sub GetDDL(ByVal defaultUser As String)
        Dim listEmp As List(Of clsEmployeeClass) = GetEmpBL.GetClass("")
        With ddlCompleteBy
            .DataSource = listEmp
            .DataValueField = "EmpName"
            .DataTextField = "EmpName"
            .DataBind()
            If defaultUser.Trim = "" Then 'ถ้าครั้งแรก หรือ ยังไม่ระบุ ก็ให้ใช้ชื่อคน คีย์ข้อมูล
                Dim U() As String = clsEmployeeBL.SplitUserName(Session("UserName"))
                If U.Length = 2 Then
                    Dim UExist As clsEmployeeClass = listEmp.Find(Function(x) x.FirstName = U(0).Trim And x.LastName = U(1).Trim)
                    If UExist IsNot Nothing Then
                        .SelectedValue = UExist.EmpName
                    End If
                End If
            Else
                .SelectedValue = defaultUser
            End If
        End With
    End Sub
    Private Sub BindMonth()
        '**** Head ***********
        Dim listM As New List(Of clsChkStockMonthClass)
        Dim _MonthBL As clsChkStockMonthBL = GetMonthBL()
        listM = _MonthBL.GetClass(" WHERE ID = " & HID.Value)
        If listM.Count > 0 Then
            With listM(0)
                litID.Text = .ID
                litMonth.Text = MonthName(.ChkMonth)
                litYear.Text = .ChkYear
            End With
        End If
    End Sub
    Private Sub BindRange()
        BindMonth()
        '**** Detail ***********
        Dim listR As New List(Of clsChkStockRangeClass)
        Dim BL As clsChkStockRangeBL = GetBL()
        listR = BL.GetClass(" WHERE ID = " & HID.Value & " AND ItemNo = " & HItemNo.Value)
        If listR.Count > 0 Then
            With listR(0)
                litID.Text = .ID
                litItemNo.Text = .ItemNo
                txtDetail.Text = .Detail
                txtChkDate.Text = .ChkDate.ToString("dd MMM yyyy")
                If .IsSaveLot Then ' ถ้า Save ข้อมูลไปแล้ว ก็ต้อง
                    txtChkDate.Enabled = False
                    PanelHidCalendar.Visible = False
                End If
                PanelComplete.Visible = True
                chkComplete.Checked = .Complete
                If .Complete = True Then
                    txtCompleteDate.Text = .CompleteDate.ToString("dd MMM yyyy")
                Else
                    txtCompleteDate.Text = Date.Today.ToString("dd MMM yyyy")
                End If
                GetDDL(.CompleteBy)
            End With
        End If

    End Sub

    Private Sub btBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btBack.Click
        Response.Redirect("StoreChkStockMonthList.aspx")
    End Sub
End Class