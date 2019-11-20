Imports System.Data
Imports System.Data.SqlClient
Imports PINE.DBUtil
Imports PurchaseLocalStock
Imports PINE.Local.Common.Product.Data
Imports PINE.Local.Common.Product.BL
Class ListManagement

#Region " Warehouse In Company "
    Public Function AssignWHByCompany(ByVal CompanyID As String) As Dictionary(Of String, String)
        Dim oCompany As New clsCompany(DBConnection.connectionEnt)
        Dim DBName As String = oCompany.GetDBNameByCompanyID(CompanyID)
        Dim output As New Dictionary(Of String, String)
        Dim objList As New ListManagement
        output = objList.LoadWHByCompany(DBName)
        Return output
    End Function

    Public Function LoadWHByCompany(ByVal DBName As String) As Dictionary(Of String, String)
        Dim Output As New Dictionary(Of String, String)
        Dim cSQL As String = "SELECT * FROM " & DBName & ".dbo.Warehouse "
        'cSQL &= " Order By WHName "
        Dim conn As SqlConnection = DBConnection.connection
        If conn.State = ConnectionState.Closed Then conn.Open()
        Try
            Dim cmd As New SqlCommand(cSQL, conn)
            Dim reader As SqlDataReader = cmd.ExecuteReader
            If reader.HasRows Then
                While reader.Read
                    Output.Add(reader("WHID").ToString, reader("WHName").ToString)
                End While
            End If
        Catch ex As Exception
            Throw ex
        Finally
            conn.Close()
        End Try
        Return Output
    End Function

#End Region

    '#Region "Employee"

    '    Public Function LoadEmployee(ByVal empType As EmployeeBL.EmployeeTypeEnum, ByVal Application As System.Web.HttpApplicationState) As Dictionary(Of String, String)
    '        Dim appVarName As String = "List_Employee_" & empType.ToString
    '        Dim dic As Dictionary(Of String, String)
    '        If Application(appVarName) Is Nothing Then
    '            Dim BL As New EmployeeBL(ConnectionManagement.GetConnection(ConnectionManagement.DBType.Enterprise, Application("CompanyID")))
    '            dic = BL.GetEmployeeDic(empType)
    '            Application.Lock()
    '            Application(appVarName) = dic
    '            Application.UnLock()
    '        Else
    '            dic = CType(Application(appVarName), Dictionary(Of String, String))
    '        End If
    '        Return dic
    '    End Function

    '    Public Sub FormatCboEmployee(ByVal empType As EmployeeBL.EmployeeTypeEnum, _
    '                                 ByVal cbo As DropDownList, _
    '                                 ByVal Application As System.Web.HttpApplicationState, _
    '                                 Optional ByVal showBlank As Boolean = True)
    '        With cbo
    '            .DataTextField = "Value"
    '            .DataValueField = "Key"
    '            .DataSource = LoadEmployee(empType, Application)
    '            .DataBind()
    '            If showBlank Then .Items.Insert(0, New ListItem("", ""))
    '        End With
    '    End Sub

    '#End Region

    '#Region "User"

    '    Public Function LoadUser(ByVal Application As System.Web.HttpApplicationState) As Dictionary(Of String, String)
    '        Dim appVarName As String = "List_User"
    '        Dim dic As Dictionary(Of String, String)
    '        If Application(appVarName) Is Nothing Then
    '            Dim BL As New SystemUserBL(ConnectionManagement.GetConnection(ConnectionManagement.DBType.Enterprise, Application("CompanyID")))
    '            Dim dt As DataTable = BL.GetListActive()
    '            dic = New Dictionary(Of String, String)
    '            For Each row As DataRow In dt.Rows
    '                dic.Add(row("UserID"), row("UserName"))
    '            Next
    '            Application.Lock()
    '            Application(appVarName) = dic
    '            Application.UnLock()
    '        Else
    '            dic = CType(Application(appVarName), Dictionary(Of String, String))
    '        End If
    '        Return dic
    '    End Function

    '    Public Sub FormatCboUser(ByVal cbo As DropDownList, _
    '                             ByVal Application As System.Web.HttpApplicationState, _
    '                             Optional ByVal showBlank As Boolean = True, _
    '                             Optional ByVal blankText As String = "")
    '        With cbo
    '            .DataTextField = "Value"
    '            .DataValueField = "Value"
    '            .DataSource = LoadUser(Application)
    '            .DataBind()
    '            If showBlank Then .Items.Insert(0, New ListItem(blankText, ""))
    '        End With
    '    End Sub

    '#End Region

    '#Region "Packing"

    '    Public Function LoadPacking(ByVal Application As System.Web.HttpApplicationState) As PackingClass
    '        Dim pk As PackingClass
    '        If TypeOf (Application("List_Packing")) Is PackingClass Then
    '            pk = CType(Application("List_Packing"), PackingClass)
    '        Else
    '            Dim BL As New PackingBL(ConnectionManagement.DefaultConnection)
    '            pk = BL.GetPackingClass()
    '            Application.Lock()
    '            Application("List_Packing") = pk
    '            Application.UnLock()
    '        End If
    '        'If Application("List_Packing") Is Nothing Or Application("List_Packing") = "" Then
    '        '    Dim BL As New PackingBL(ConnectionManagement.DefaultConnection)
    '        '    pk = BL.GetPackingClass()
    '        '    Application.Lock()
    '        '    Application("List_Packing") = pk
    '        '    Application.UnLock()
    '        'Else
    '        '    pk = CType(Application("List_Packing"), PackingClass)
    '        'End If
    '        Return pk
    '    End Function

    '    Public Sub FormatCboPacking(ByVal cbo As DropDownList, ByVal Application As System.Web.HttpApplicationState, Optional ByVal fieldName As String = "DisplayText")
    '        Dim pk As PackingClass = LoadPacking(Application)
    '        With cbo
    '            .Items.Clear()
    '            .Items.Add(New ListItem("", 0))
    '            For Each p As PackingClass.PackingStruct In pk.PackingList
    '                .Items.Add(New ListItem(p.DisplayText, p.PackID))
    '            Next
    '            '.DataTextField = fieldName
    '            '.DataValueField = "PackID"
    '            '.DataSource = pk.PackingList
    '            .DataBind()
    '        End With
    '    End Sub

    '#End Region

    '#Region "Signature"

    '    Public Function LoadSignature(ByVal Application As System.Web.HttpApplicationState) As SignatureClass
    '        Dim sig As SignatureClass
    '        If Application("List_Signature") Is Nothing Then
    '            Dim BL As New SignatureBL(ConnectionManagement.DefaultConnection)
    '            sig = BL.GetSignatureClass()
    '            Application.Lock()
    '            Application("List_Signature") = sig
    '            Application.UnLock()
    '        Else
    '            sig = CType(Application("List_Signature"), SignatureClass)
    '        End If
    '        Return sig
    '    End Function

    '    Public Sub FormatCboSignature(ByVal cbo As DropDownList, ByVal Application As System.Web.HttpApplicationState, Optional ByVal fieldName As String = "Name")
    '        Dim sig As SignatureClass = LoadSignature(Application)
    '        With cbo
    '            .DataTextField = fieldName
    '            .DataValueField = fieldName
    '            .DataSource = sig.SignatureList
    '            .DataBind()
    '        End With
    '    End Sub

    '#End Region

    '#Region "Unit"

    '    Public Function LoadUnit(ByVal Application As System.Web.HttpApplicationState) As List(Of String)
    '        Dim lst As List(Of String)
    '        If Application("List_Unit") Is Nothing Then
    '            Dim BL As New UnitBL(ConnectionManagement.DefaultConnection)
    '            lst = BL.GetList()
    '            Application.Lock()
    '            Application("List_Unit") = lst
    '            Application.UnLock()
    '        Else
    '            lst = CType(Application("List_Unit"), List(Of String))
    '        End If
    '        Return lst
    '    End Function

    '    Public Sub FormatCboUnit(ByVal cbo As DropDownList, ByVal Application As System.Web.HttpApplicationState, Optional ByVal showEmpty As Boolean = False, Optional ByVal emptyText As String = "")
    '        With cbo
    '            If showEmpty Then
    '                .Items.Add(New ListItem(emptyText, ""))
    '            End If
    '            .DataSource = LoadUnit(Application)
    '            .DataBind()
    '        End With
    '    End Sub

    '#End Region

    '#Region "Currency"

    '    Public Function LoadCurrency(ByVal Application As System.Web.HttpApplicationState) As List(Of String)
    '        Dim lst As List(Of String)
    '        If Application("List_Currency") Is Nothing Then
    '            Dim BL As New CurrencyBL(ConnectionManagement.DefaultConnection)
    '            lst = BL.GetList()
    '            lst.Insert(0, "")
    '            Application.Lock()
    '            Application("List_Currency") = lst
    '            Application.UnLock()
    '        Else
    '            lst = CType(Application("List_Currency"), List(Of String))
    '        End If
    '        Return lst
    '    End Function

    '    Public Sub FormatCboCurrency(ByVal cbo As DropDownList, ByVal Application As System.Web.HttpApplicationState)
    '        With cbo
    '            .DataSource = LoadCurrency(Application)
    '            .DataBind()
    '        End With
    '    End Sub

    '#End Region

    '#Region "Competitor"

    '    Public Function LoadCompetitor(ByVal Application As System.Web.HttpApplicationState) As Dictionary(Of Integer, String)
    '        Dim cpt As Dictionary(Of Integer, String)
    '        If Application("List_Competitor") Is Nothing Then
    '            cpt = New Dictionary(Of Integer, String)
    '            cpt.Add(0, "")
    '            Dim BL As New CompetitorBL(ConnectionManagement.DefaultConnection)
    '            Dim dt As DataTable = BL.GetList()
    '            For Each row As DataRow In dt.Rows
    '                cpt.Add(row("CompetitorID"), row("CompetitorName"))
    '            Next
    '            Application.Lock()
    '            Application("List_Competitor") = cpt
    '            Application.UnLock()
    '        Else
    '            cpt = CType(Application("List_Competitor"), Dictionary(Of Integer, String))
    '        End If
    '        Return cpt
    '    End Function

    '    Public Sub FormatCboCompetitor(ByVal cbo As DropDownList, ByVal Application As System.Web.HttpApplicationState)
    '        Dim cpt As Dictionary(Of Integer, String) = LoadCompetitor(Application)
    '        With cbo
    '            .DataSource = cpt
    '            .DataTextField = "Value"
    '            .DataValueField = "Key"
    '            .DataBind()
    '        End With
    '    End Sub

    '#End Region

    '#Region "Salesman"

    '    Public Sub FormatCboSalesman(ByVal cbo As DropDownList)
    '        With cbo
    '            .DataSource = SalesmanBL.GetSalesman()
    '            .DataBind()
    '        End With
    '    End Sub

    '#End Region

    '#Region "Customer"

    '    Public Sub FormatCboCustomerType(ByVal cbo As DropDownList, Optional ByVal showNumber As Boolean = True)
    '        With cbo
    '            .Items.Clear()
    '            For i As Integer = 1 To CustomerType.Items.Count
    '                If showNumber Then
    '                    .Items.Add(New ListItem(i & ". " & CustomerType.Items(i - 1), i))
    '                Else
    '                    .Items.Add(New ListItem(CustomerType.Items(i - 1), i))
    '                End If
    '            Next
    '            .DataBind()
    '        End With
    '    End Sub

    '    Public Sub FormatCboCustomerZone(ByVal cbo As DropDownList, Optional ByVal showNumber As Boolean = True)
    '        With cbo
    '            .Items.Clear()
    '            For i As Integer = 1 To CustomerZone.Items.Count
    '                If showNumber Then
    '                    .Items.Add(New ListItem(i & ". " & CustomerZone.Items(i - 1), i))
    '                Else
    '                    .Items.Add(New ListItem(CustomerZone.Items(i - 1), i))
    '                End If
    '            Next
    '            .DataBind()
    '        End With
    '    End Sub

    '    Public Sub FormatCboCustomerStatus(ByVal cbo As DropDownList)
    '        With cbo
    '            Dim k() As String = [Enum].GetNames(GetType(CustomerBL.CustomerStatusEnum))
    '            Dim v() As Integer = [Enum].GetValues(GetType(CustomerBL.CustomerStatusEnum))
    '            .Items.Clear()
    '            For i As Integer = 0 To k.Count - 1
    '                .Items.Add(New ListItem(k(i), v(i)))
    '            Next
    '        End With
    '    End Sub

    '    Public Sub FormatCboCustomerContactType(ByVal cbo As DropDownList)
    '        With cbo
    '            Dim k() As String = [Enum].GetNames(GetType(CustomerContact.ContactTypeEnum))
    '            Dim v() As Integer = [Enum].GetValues(GetType(CustomerContact.ContactTypeEnum))
    '            .Items.Clear()
    '            For i As Integer = 0 To k.Count - 1
    '                .Items.Add(New ListItem(k(i), v(i)))
    '            Next
    '        End With
    '    End Sub

    '    Public Sub FormatRdlCustomerStatus(ByVal rdl As RadioButtonList)
    '        With rdl
    '            Dim k() As String = [Enum].GetNames(GetType(CustomerBL.CustomerStatusEnum))
    '            Dim v() As Integer = [Enum].GetValues(GetType(CustomerBL.CustomerStatusEnum))
    '            .Items.Clear()
    '            For i As Integer = 0 To k.Count - 1
    '                If v(i) >= 0 Then
    '                    .Items.Add(New ListItem(k(i), v(i)))
    '                End If
    '            Next
    '        End With
    '    End Sub

    '    '-- Station
    '    Public Function LoadPath(ByVal Application As System.Web.HttpApplicationState) As List(Of String)
    '        Dim appVarName As String = "List_CustomerPath"
    '        Dim dic As List(Of String)
    '        If Application(appVarName) Is Nothing Then
    '            Dim cSQL As String = "SELECT Zone, PathMain, PathSub FROM CustomerPath ORDER BY Zone, PathMain, PathSub"
    '            Dim dt As DataTable = SqlReader.ExecuteTable(cSQL, ConnectionManagement.GetConnection(ConnectionManagement.DBType.Enterprise, Application("CompanyID")))

    '            dic = New List(Of String)
    '            For Each row As DataRow In dt.Rows
    '                dic.Add(row("Zone") & row("PathMain") & row("PathSub"))
    '            Next
    '            Application.Lock()
    '            Application(appVarName) = dic
    '            Application.UnLock()
    '        Else
    '            dic = CType(Application(appVarName), List(Of String))
    '        End If
    '        Return dic
    '    End Function

    '    Public Sub FormatCboPath(ByVal application As HttpApplicationState, ByVal cbo As DropDownList, ByVal zone As Integer, Optional ByVal showEmpty As Boolean = False, Optional ByVal emptyText As String = "")
    '        Dim lstPath As List(Of String) = LoadPath(application)
    '        With cbo
    '            cbo.Items.Clear()
    '            If showEmpty Then
    '                .Items.Add(New ListItem(emptyText, ""))
    '            End If
    '            For Each s As String In lstPath
    '                If s.StartsWith(CStr(zone)) Then
    '                    .Items.Add(New ListItem(s.Substring(1), s.Substring(1)))
    '                End If
    '            Next
    '            .DataBind()
    '        End With
    '    End Sub

    '#End Region

    '#Region "Payment"

    '    Public Sub FormatCboPaymentBy(ByVal cbo As DropDownList)
    '        With cbo
    '            .Items.Clear()
    '            Dim a() As Integer = [Enum].GetValues(GetType(CustomerClass.PaymentByEnum))
    '            For i As Integer = 0 To a.Count - 1
    '                .Items.Add(New ListItem([Enum].GetName(GetType(CustomerClass.PaymentByEnum), a(i)), a(i)))
    '            Next
    '        End With
    '    End Sub

    '#End Region

    '#Region "Schedule"
    '    '-- Schedule Type
    '    Public Function LoadScheduleType(ByVal Application As System.Web.HttpApplicationState) As Dictionary(Of Integer, String)
    '        Dim dic As Dictionary(Of Integer, String)
    '        If Application("List_ScheduleType") Is Nothing Then
    '            Dim BL As New ScheduleBL(ConnectionManagement.GetConnection(ConnectionManagement.DBType.Schedule, Application("CompanyID")))
    '            '      If showAll Then
    '            dic = BL.GetScheduleTypeDic()
    '            '      Else
    '            '           dic = BL.GetScheduleTypeSearchDic()
    '            '      End If
    '            Application.Lock()
    '            Application("List_ScheduleType") = dic
    '            Application.UnLock()
    '        Else
    '            dic = CType(Application("List_ScheduleType"), Dictionary(Of Integer, String))            
    '        End If
    '        Return dic
    '    End Function

    '    Public Sub FormatCboScheduleType(ByVal cbo As DropDownList, ByVal Application As System.Web.HttpApplicationState, Optional ByVal showAll As Boolean = True, Optional ByVal showProductDelivery As Boolean = True, Optional ByVal showEmpty As Boolean = False, Optional ByVal emptyText As String = "")
    '        With cbo
    '            .Items.Clear()
    '            If showEmpty Then
    '                .Items.Add(New ListItem(emptyText, 0))
    '            End If
    '            Dim denyType As String = "[1][2][3][80][90]" '-- [5] เปิดให้คีย์ส่งตัวอย่างได้ เพราะการ Post ส่งตัวอย่างจะ Post ไปหน้าคีย์
    '            Dim dic As Dictionary(Of Integer, String) = LoadScheduleType(Application)
    '            For i As Integer = 0 To dic.Count - 1
    '                If Not showAll AndAlso denyType.IndexOf("[" & dic.Keys(i) & "]") >= 0 Then
    '                    'ไม่ Add Item นี้
    '                ElseIf dic.Keys(i) = 1 Then
    '                    If showProductDelivery Then
    '                        .Items.Add(New ListItem(dic.Values(i), dic.Keys(i)))
    '                    End If
    '                Else
    '                    .Items.Add(New ListItem(dic.Values(i), dic.Keys(i)))
    '                End If
    '            Next
    '        End With
    '    End Sub

    '    Public Function GetScheduleTypeDescription(ByVal application As System.Web.HttpApplicationState, ByVal id As Integer) As String
    '        Dim dic As Dictionary(Of Integer, String) = LoadScheduleType(application)
    '        If dic.Keys.Contains(id) Then
    '            Return dic(id)
    '        Else
    '            Return ""
    '        End If
    '    End Function

    '    '-- Pallet
    '    Public Sub FormatCboPallet(ByVal cbo As DropDownList, Optional ByVal showEmpty As Boolean = False, Optional ByVal emptyText As String = "")
    '        With cbo
    '            .Items.Clear()
    '            If showEmpty Then
    '                .Items.Add(New ListItem(emptyText, 0))
    '            End If
    '            Dim dic As Dictionary(Of Integer, String) = TruckBL.GetPalletReq()
    '            For i As Integer = 0 To dic.Count - 1
    '                .Items.Add(New ListItem(dic.Values(i), dic.Keys(i)))
    '            Next
    '        End With
    '    End Sub

    '    '-- Station
    '    Public Function LoadStation(ByVal Application As System.Web.HttpApplicationState) As List(Of StationClass)
    '        Dim appVarName As String = "List_Station"
    '        Dim lst As List(Of StationClass)
    '        If Application(appVarName) Is Nothing Then
    '            Dim BL As New TruckBL(ConnectionManagement.GetConnection(ConnectionManagement.DBType.Schedule, Application("CompanyID")))
    '            Dim dt As DataTable = BL.GetListStation()
    '            lst = New List(Of StationClass)
    '            For Each row As DataRow In dt.Rows
    '                lst.Add(New StationClass(row))
    '            Next
    '            Application.Lock()
    '            Application(appVarName) = lst
    '            Application.UnLock()
    '        Else
    '            lst = CType(Application(appVarName), List(Of StationClass))
    '        End If
    '        Return lst
    '    End Function

    '    Public Function FindStation(ByVal application As HttpApplicationState, ByVal stationID As String) As StationClass
    '        Dim lst As List(Of StationClass) = LoadStation(application)
    '        Dim foundStation As StationClass = Nothing
    '        For Each s As StationClass In lst
    '            If s.StationID = stationID Then
    '                foundStation = s
    '                Exit For
    '            End If
    '        Next
    '        Return foundStation
    '    End Function

    '    Public Function GetStation(ByVal application As HttpApplicationState) As Dictionary(Of String, String)
    '        Dim dic As New Dictionary(Of String, String)
    '        Dim lst As List(Of StationClass) = LoadStation(application)
    '        For Each st As StationClass In lst
    '            dic.Add(st.StationID, st.StationName)
    '        Next
    '        Return dic
    '    End Function

    '    Public Sub FormatCboStation(ByVal application As HttpApplicationState, ByVal cbo As DropDownList, Optional ByVal showEmpty As Boolean = False, Optional ByVal emptyText As String = "")
    '        With cbo
    '            .DataTextField = "StationName"
    '            .DataValueField = "StationID"
    '            .DataSource = LoadStation(application)
    '            .DataBind()
    '            If showEmpty Then
    '                .Items.Insert(0, New ListItem(emptyText, ""))
    '            End If
    '        End With
    '        'With cbo
    '        '    .Items.Clear()
    '        '    If showEmpty Then
    '        '        .Items.Add(New ListItem(emptyText, ""))
    '        '    End If
    '        '    Dim dic As Dictionary(Of String, String) = TruckBL.GetStation()
    '        '    For i As Integer = 0 To dic.Count - 1
    '        '        .Items.Add(New ListItem(dic.Values(i), dic.Keys(i)))
    '        '    Next
    '        'End With
    '    End Sub

    '    '-- Truck type
    '    Public Sub FormatCboTruckType(ByVal application As System.Web.HttpApplicationState, ByVal cbo As DropDownList, Optional ByVal showEmpty As Boolean = False, Optional ByVal emptyText As String = "")
    '        With cbo
    '            .Items.Clear()
    '            If showEmpty Then
    '                .Items.Add(New ListItem(emptyText, 0))
    '            End If
    '            Dim dic As Dictionary(Of Integer, String) = LoadTruckType()   '-- เปลี่ยนมาใช้ Hardcode เหมือนเดิม เพื่อเรียงลำดับให้สวยงาม
    '            For i As Integer = 0 To dic.Count - 1
    '                .Items.Add(New ListItem(dic.Values(i), dic.Keys(i)))
    '            Next
    '        End With
    '    End Sub

    '    Public Sub FormatChlTruckType(ByVal application As System.Web.HttpApplicationState, ByVal chl As CheckBoxList)
    '        With chl
    '            .DataTextField = "Value"
    '            .DataValueField = "Key"
    '            .DataSource = LoadTruckType()   '-- เปลี่ยนมาใช้ Hardcode เหมือนเดิม เพื่อเรียงลำดับให้สวยงาม
    '            .DataBind()
    '        End With
    '    End Sub

    '    '-- Truck Feature
    '    Public Sub FormatCboTruckFeature(ByVal application As System.Web.HttpApplicationState, ByVal cbo As DropDownList, Optional ByVal showEmpty As Boolean = False, Optional ByVal emptyText As String = "")
    '        With cbo
    '            .Items.Clear()
    '            If showEmpty Then
    '                .Items.Add(New ListItem(emptyText, ""))
    '            End If
    '            Dim dic As Dictionary(Of String, String) = LoadTruckFeature(application)
    '            For i As Integer = 0 To dic.Count - 1
    '                .Items.Add(New ListItem(dic.Values(i), dic.Keys(i)))
    '            Next
    '        End With
    '    End Sub

    '    Public Sub FormatChlTruckFeature(ByVal application As System.Web.HttpApplicationState, ByVal chl As CheckBoxList)
    '        With chl
    '            .DataTextField = "Value"
    '            .DataValueField = "Key"
    '            .DataSource = LoadTruckFeature(application)
    '            .DataBind()
    '        End With
    '    End Sub

    '    '-- Truck Conveyer ----------
    '    Public Sub FormatCboTruckConveyer(ByVal application As System.Web.HttpApplicationState, ByVal cbo As DropDownList, Optional ByVal showEmpty As Boolean = False, Optional ByVal emptyText As String = "")
    '        With cbo
    '            .Items.Clear()
    '            If showEmpty Then
    '                .Items.Add(New ListItem(emptyText, 0))
    '            End If
    '            Dim dic As Dictionary(Of Integer, String) = LoadTruckConveyer(application)
    '            For i As Integer = 0 To dic.Count - 1
    '                .Items.Add(New ListItem(dic.Values(i), dic.Keys(i)))
    '            Next
    '        End With
    '    End Sub

    '    Public Sub FormatChlTruckConveyer(ByVal application As System.Web.HttpApplicationState, ByVal chl As CheckBoxList)
    '        With chl
    '            .DataTextField = "Value"
    '            .DataValueField = "Key"
    '            .DataSource = LoadTruckConveyer(application)
    '            .DataBind()
    '        End With
    '    End Sub

    '    Public Function FindTruckConveyer(ByVal application As System.Web.HttpApplicationState, ByVal conveyerID As Integer) As String
    '        Dim dic As Dictionary(Of Integer, String) = LoadTruckConveyer(application)
    '        Return FindTruckConveyer(dic, conveyerID)
    '    End Function

    '    Public Function FindTruckConveyer(ByVal dic As Dictionary(Of Integer, String), ByVal conveyerID As Integer) As String
    '        If dic.Keys.Contains(conveyerID) Then
    '            Return dic(conveyerID)
    '        Else
    '            Return ""
    '        End If
    '    End Function

    '    '-- Truck
    '    Public Function LoadTruck(ByVal application As System.Web.HttpApplicationState) As Dictionary(Of String, String)
    '        Dim appVarName As String = "List_Truck"
    '        Dim dic As Dictionary(Of String, String)
    '        If application(appVarName) Is Nothing Then
    '            Dim BL As New TruckBL(ConnectionManagement.GetConnection(ConnectionManagement.DBType.Schedule, application("CompanyID")))
    '            Dim dt As DataTable = BL.GetListTruckOnly()
    '            dic = New Dictionary(Of String, String)
    '            For Each row As DataRow In dt.Rows
    '                dic.Add(row("TruckID"), row("TruckID") & " : " & row("TruckName"))
    '            Next
    '            application.Lock()
    '            application(appVarName) = dic
    '            application.UnLock()
    '        Else
    '            dic = CType(application(appVarName), Dictionary(Of String, String))
    '        End If
    '        Return dic
    '    End Function

    '    Public Sub FormatCboTruck(ByVal cbo As DropDownList, _
    '                             ByVal Application As System.Web.HttpApplicationState, _
    '                             Optional ByVal showBlank As Boolean = True)
    '        With cbo
    '            .DataTextField = "Value"
    '            .DataValueField = "Key"
    '            .DataSource = LoadTruck(Application)
    '            .DataBind()
    '            If showBlank Then .Items.Insert(0, New ListItem("", ""))
    '        End With
    '    End Sub

    '    '-- Trail
    '    Public Function LoadTrail(ByVal application As System.Web.HttpApplicationState) As Dictionary(Of String, String)
    '        Dim appVarName As String = "List_Trail"
    '        Dim dic As Dictionary(Of String, String)
    '        If application(appVarName) Is Nothing Then
    '            Dim BL As New TruckBL(ConnectionManagement.GetConnection(ConnectionManagement.DBType.Schedule, application("CompanyID")))
    '            Dim dt As DataTable = BL.GetListTrailOnly()
    '            dic = New Dictionary(Of String, String)
    '            For Each row As DataRow In dt.Rows
    '                dic.Add(row("TruckID"), row("TruckID") & " : " & row("TruckName"))
    '            Next
    '            application.Lock()
    '            application(appVarName) = dic
    '            application.UnLock()
    '        Else
    '            dic = CType(application(appVarName), Dictionary(Of String, String))
    '        End If
    '        Return dic
    '    End Function

    '    Public Sub FormatCboTrail(ByVal cbo As DropDownList, _
    '                             ByVal Application As System.Web.HttpApplicationState, _
    '                             Optional ByVal showBlank As Boolean = True)
    '        With cbo
    '            .DataTextField = "Value"
    '            .DataValueField = "Key"
    '            .DataSource = LoadTrail(Application)
    '            .DataBind()
    '            If showBlank Then .Items.Insert(0, New ListItem("", ""))
    '        End With
    '    End Sub

    '    Public Function LoadTruckType(ByVal application As System.Web.HttpApplicationState) As Dictionary(Of Integer, String)
    '        Dim appVarName As String = "List_TruckType"
    '        Dim dic As Dictionary(Of Integer, String)
    '        If application(appVarName) Is Nothing Then
    '            Dim BL As New TruckBL(ConnectionManagement.GetConnection(ConnectionManagement.DBType.Schedule, application("CompanyID")))
    '            dic = BL.GetTruckType()
    '            application.Lock()
    '            application(appVarName) = dic
    '            application.UnLock()
    '        Else
    '            dic = CType(application(appVarName), Dictionary(Of Integer, String))
    '        End If
    '        Return dic
    '    End Function

    '    Public Function LoadTruckType() As Dictionary(Of Integer, String) 'List ประเภทรถแบบไม่ดึงจากฐานข้อมูล        
    '        Static dic As Dictionary(Of Integer, String) = Nothing
    '        If dic Is Nothing Then
    '            dic = New Dictionary(Of Integer, String)
    '            dic.Add(4, "Pickup")
    '            dic.Add(6, "6-Wheel")
    '            dic.Add(10, "10-WHeel")
    '            dic.Add(18, "Trailer")
    '            dic.Add(8, "Trail")
    '            dic.Add(3, "Personal")
    '            dic.Add(2, "Messenger")
    '        End If
    '        Return dic
    '    End Function

    '    Public Function LoadTruckFeature(ByVal application As System.Web.HttpApplicationState) As Dictionary(Of String, String)
    '        Dim appVarName As String = "List_TruckFeature"
    '        Dim dic As Dictionary(Of String, String)
    '        If application(appVarName) Is Nothing Then
    '            Dim BL As New TruckBL(ConnectionManagement.GetConnection(ConnectionManagement.DBType.Schedule, application("CompanyID")))
    '            dic = BL.GetTruckFeature()
    '            application.Lock()
    '            application(appVarName) = dic
    '            application.UnLock()
    '        Else
    '            dic = CType(application(appVarName), Dictionary(Of String, String))
    '        End If
    '        Return dic
    '    End Function

    '    Public Function LoadTruckConveyer(ByVal application As System.Web.HttpApplicationState) As Dictionary(Of Integer, String)
    '        Dim appVarName As String = "List_TruckConveyer"
    '        Dim dic As Dictionary(Of Integer, String)
    '        If application(appVarName) Is Nothing Then
    '            Dim BL As New TruckBL(ConnectionManagement.GetConnection(ConnectionManagement.DBType.Schedule, application("CompanyID")))
    '            dic = BL.GetTruckConveyer()
    '            application.Lock()
    '            application(appVarName) = dic
    '            application.UnLock()
    '        Else
    '            dic = CType(application(appVarName), Dictionary(Of Integer, String))
    '        End If
    '        Return dic
    '    End Function

    '#End Region

    '#Region "Products"

    '    '-- Product Category
    '    Public Function LoadProductCategory(ByVal application As System.Web.HttpApplicationState, Optional ByVal companyID As Integer = 0) As Dictionary(Of String, String)
    '        Dim dic As Dictionary(Of String, String)
    '        If companyID = 0 OrElse companyID = application("CompanyID") Then
    '            Dim appVarName As String = "List_ProductCategory"
    '            If application(appVarName) Is Nothing Then
    '                Dim BL As New ProductCategory(ConnectionManagement.DefaultConnection)
    '                dic = BL.GetDictionary()
    '                application.Lock()
    '                application(appVarName) = dic
    '                application.UnLock()
    '            Else
    '                dic = CType(application(appVarName), Dictionary(Of String, String))
    '            End If
    '        Else
    '            Dim BL As New ProductCategory(ConnectionManagement.GetConnection(ConnectionManagement.DBType.IE, companyID))
    '            dic = BL.GetDictionary()
    '        End If
    '        Return dic
    '    End Function

    '    Public Sub FormatCboProductCategory(ByVal cbo As DropDownList, _
    '                                        ByVal Application As System.Web.HttpApplicationState, _
    '                                        Optional ByVal showBlank As Boolean = True, _
    '                                        Optional ByVal companyID As Integer = 0)
    '        With cbo
    '            .DataTextField = "Value"
    '            .DataValueField = "Key"
    '            .DataSource = LoadProductCategory(Application, companyID)
    '            .DataBind()
    '            If showBlank Then .Items.Insert(0, New ListItem("", ""))
    '        End With
    '    End Sub

    '    '-- Product 
    '    Public Function LoadProduct(ByVal application As System.Web.HttpApplicationState, Optional ByVal companyID As Integer = 0) As Dictionary(Of String, String)
    '        Dim dic As Dictionary(Of String, String)
    '        If companyID = 0 OrElse companyID = application("CompanyID") Then
    '            Dim appVarName As String = "List_Product"
    '            If application(appVarName) Is Nothing Then
    '                Dim BL As New ProductBL(ConnectionManagement.DefaultConnection)
    '                dic = BL.GetDictionary()
    '                application.Lock()
    '                application(appVarName) = dic
    '                application.UnLock()
    '            Else
    '                dic = CType(application(appVarName), Dictionary(Of String, String))
    '            End If
    '        Else
    '            Dim BL As New ProductBL(ConnectionManagement.GetConnection(ConnectionManagement.DBType.IE, companyID))
    '            dic = BL.GetDictionary()
    '        End If
    '        Return dic
    '    End Function

    '    Public Sub FormatCboProduct(ByVal cbo As DropDownList, _
    '                                ByVal Application As System.Web.HttpApplicationState, _
    '                                Optional ByVal showBlank As Boolean = True, _
    '                                Optional ByVal companyID As Integer = 0)
    '        With cbo
    '            .DataTextField = "Value"
    '            .DataValueField = "Key"
    '            .DataSource = LoadProduct(Application, companyID)
    '            .DataBind()
    '            If showBlank Then .Items.Insert(0, New ListItem("", ""))
    '        End With
    '    End Sub

    '    '-- Truck Sim]

    '    Public Function LoadSIM(ByVal application As System.Web.HttpApplicationState, Optional ByVal companyID As Integer = 0) As Dictionary(Of String, String)
    '        Dim dic As Dictionary(Of String, String)
    '        Dim appVarName As String = "List_SimNo"
    '        If application(appVarName) Is Nothing Then
    '            Dim _connSchedule As System.Data.SqlClient.SqlConnection = ConnectionManagement.GetConnection(ConnectionManagement.DBType.Schedule, application("CompanyID"))
    '            Dim _connMappoint As System.Data.SqlClient.SqlConnection = ConnectionManagement.GetConnection(ConnectionManagement.DBType.MapPointGPS, application("CompanyID"))
    '            Dim _connDTC As System.Data.SqlClient.SqlConnection = ConnectionManagement.GetConnection(ConnectionManagement.DBType.DTCGPS, application("CompanyID"))
    '            Dim _connEnt As System.Data.SqlClient.SqlConnection = ConnectionManagement.GetConnection(ConnectionManagement.DBType.Enterprise, application("CompanyID"))
    '            Dim BL = New GpsCustomerBL(_connSchedule, _connMappoint, _connDTC, _connEnt)
    '            dic = BL.GetSimDictionary()
    '            application.Lock()
    '            application(appVarName) = dic
    '            application.UnLock()
    '        Else
    '            dic = CType(application(appVarName), Dictionary(Of String, String))
    '        End If
    '        Return dic
    '    End Function

    '    Public Sub FormatCboTruckSim(ByVal cbo As DropDownList, _
    '                                 ByVal application As System.Web.HttpApplicationState, _
    '                                 Optional ByVal showEmpty As Boolean = False, Optional ByVal emptyText As String = "")
    '        With cbo
    '            .DataTextField = "Value"
    '            .DataValueField = "Key"
    '            .DataSource = LoadSIM(application)
    '            .DataBind()
    '            If showEmpty Then .Items.Insert(0, New ListItem("", ""))
    '        End With
    '    End Sub


    '#End Region

    '#Region "Product Type"

    '    Public Function LoadProductType(ByVal Application As System.Web.HttpApplicationState) As ProductTypeClass
    '        Dim pk As ProductTypeClass
    '        If TypeOf (Application("List_ProductType")) Is ProductTypeClass Then
    '            pk = CType(Application("List_ProductType"), ProductTypeClass)
    '        Else
    '            Dim BL As New ProductTypeBL(ConnectionManagement.DefaultConnection)
    '            pk = BL.GetProductTypeClass()
    '            Application.Lock()
    '            Application("List_ProductType") = pk
    '            Application.UnLock()
    '        End If

    '        Return pk
    '    End Function

    '    Public Sub FormatCboProductType(ByVal cbo As DropDownList, ByVal Application As System.Web.HttpApplicationState, Optional ByVal showBlank As Boolean = True)
    '        Dim pk As ProductTypeClass = LoadProductType(Application)
    '        With cbo
    '            .Items.Clear()
    '            .Items.Add(New ListItem("", 0))
    '            For Each p As ProductTypeClass.ProductTypeStruct In pk.ProductTypeList
    '                .Items.Add(New ListItem(p.Name, p.ID))
    '            Next
    '            .DataBind()
    '            If showBlank Then .Items.Insert(0, New ListItem("", ""))
    '        End With
    '    End Sub

    '#End Region

#Region "Unit"

    Public Function LoadUnit(ByVal Application As System.Web.HttpApplicationState) As List(Of String)
        Dim lst As List(Of String)
        If Application("List_Unit") Is Nothing Then
            Dim BL As New UnitBL(ConnectionManagement.DefaultConnection)
            lst = BL.GetList()
            Application.Lock()
            Application("List_Unit") = lst
            Application.UnLock()
        Else
            lst = CType(Application("List_Unit"), List(Of String))
        End If
        Return lst
    End Function

    Public Sub FormatCboUnit(ByVal cbo As DropDownList, ByVal Application As System.Web.HttpApplicationState, Optional ByVal showEmpty As Boolean = False, Optional ByVal emptyText As String = "")
        With cbo
            If showEmpty Then
                .Items.Add(New ListItem(emptyText, ""))
            End If
            .DataSource = LoadUnit(Application)
            .DataBind()
        End With
    End Sub

#End Region

#Region "Packing"
    Public Function LoadPacking(ByVal Application As System.Web.HttpApplicationState) As PackingClass
        Dim pk As PackingClass
        If TypeOf (Application("List_Packing")) Is PackingClass Then
            pk = CType(Application("List_Packing"), PackingClass)
        Else
            Dim BL As New PackingBL(ConnectionManagement.DefaultConnection)
            pk = BL.GetPackingClass()
            Application.Lock()
            Application("List_Packing") = pk
            Application.UnLock()
        End If
        'If Application("List_Packing") Is Nothing Or Application("List_Packing") = "" Then
        '    Dim BL As New PackingBL(ConnectionManagement.DefaultConnection)
        '    pk = BL.GetPackingClass()
        '    Application.Lock()
        '    Application("List_Packing") = pk
        '    Application.UnLock()
        'Else
        '    pk = CType(Application("List_Packing"), PackingClass)
        'End If
        Return pk
    End Function

    Public Sub FormatCboPacking(ByVal cbo As DropDownList, ByVal Application As System.Web.HttpApplicationState, Optional ByVal fieldName As String = "DisplayText")
        Dim pk As PackingClass = LoadPacking(Application)
        With cbo
            .Items.Clear()
            .Items.Add(New ListItem("", 0))
            For Each p As PackingClass.PackingStruct In pk.PackingList
                .Items.Add(New ListItem(p.DisplayText, p.PackID))
            Next
            '.DataTextField = fieldName
            '.DataValueField = "PackID"
            '.DataSource = pk.PackingList
            .DataBind()
        End With
    End Sub

#End Region
End Class
