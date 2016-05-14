Imports PurchaseLocalStock
Partial Public Class StoreChkStockMonthEntry
    Inherits System.Web.UI.Page

#Region "Data Management"

    Private Function GetBL() As clsChkStockMonthBL
        Static BL As clsChkStockMonthBL = Nothing
        If BL Is Nothing Then
            BL = New clsChkStockMonthBL(DBConnection.connection)
        End If
        Return BL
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
                GetDDL(Date.Today.Month, Date.Today.Year, "")
            ElseIf HMode.Value = "edit" And HID.Value <> "0" Then
                BindData()
            ElseIf HMode.Value = "complete" Then
                BindData()
                btSave.Visible = False
            End If
        End If
    End Sub

    Private Sub GetParam()
        If Request("ID") IsNot Nothing Then : HID.Value = Request("ID").Trim.ToLower : Else : HID.Value = 0 : End If
        If Request("Mode") IsNot Nothing Then : HMode.Value = Request("Mode").Trim.ToLower : Else : HMode.Value = "" : End If
    End Sub

    Protected Sub btSave_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btSave.Click
        If ddlMonth.SelectedValue <> "" And ddlYear.SelectedValue <> "" Then
            Dim AffectRow As Integer = 0
            Dim BL As clsChkStockMonthBL = GetBL()
            If HMode.Value = "add" Then
                Dim NewID As Integer = -1
                NewID = BL.GetNextID
                Dim listM As New List(Of clsChkStockMonthClass)
                listM.Add(New clsChkStockMonthClass(NewID, ddlMonth.SelectedValue, ddlYear.SelectedValue, False, Nothing, Nothing))
                AffectRow = BL.Insert(listM)
            ElseIf HMode.Value = "edit" And HID.Value <> "0" Then
                AffectRow = BL.Update(HID.Value, ddlMonth.SelectedValue, ddlYear.SelectedValue, chkComplete.Checked, txtCompleteDate.Text, ddlCompleteBy.SelectedValue)
            End If
            If AffectRow > 0 Then
                btBack_Click(Nothing, Nothing)
            End If
        End If
    End Sub
    Private Sub GetDDL(ByVal _MID As String, ByVal _YID As String, ByVal defaultUser As String)
        Dim dtM As DataTable = clsWebUtility.MonthList
        Dim dtY As DataTable = clsWebUtility.YearList
        Dim listEmp As List(Of clsEmployeeClass) = GetEmpBL.GetClass("")
        With ddlMonth
            .DataSource = dtM
            .DataValueField = "id"
            .DataTextField = "m"
            .DataBind()
        End With
        With ddlYear
            .DataSource = dtY
            .DataValueField = "id"
            .DataTextField = "y"
            .DataBind()
        End With
        If _MID <> "" Then : ddlMonth.SelectedValue = _MID : End If
        If _YID <> "" Then : ddlYear.SelectedValue = _YID : End If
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
    Private Sub BindData()
        Dim listM As New List(Of clsChkStockMonthClass)
        Dim BL As clsChkStockMonthBL = GetBL()
        listM = BL.GetClass(" WHERE ID = " & HID.Value)
        If listM.Count > 0 Then
            With listM(0)
                litID.Text = .ID
                GetDDL(.ChkMonth, .ChkYear, .CompleteBy)
                PanelComplete.Visible = True
                chkComplete.Checked = .Complete
                If .Complete = True Then
                    txtCompleteDate.Text = .CompleteDate.ToString("dd MMM yyyy")
                Else
                    txtCompleteDate.Text = Date.Today.ToString("dd MMM yyyy")
                End If
            End With
        End If
    End Sub

    Protected Sub btBack_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btBack.Click
        Response.Redirect("StoreChkStockMonthList.aspx")
    End Sub
End Class