Imports System.Data.SqlClient
Imports System.Configuration

Public Class DBConnection

#Region "Field"
    Private Shared _ConnectionString As String = ConfigurationManager.ConnectionStrings("ApplicationSetting").ConnectionString
    Private Shared _ConnectionStringEnt As String = ConfigurationManager.ConnectionStrings("UserApplication").ConnectionString
    Private Shared _ConnectionStringAccount As String = ConfigurationManager.ConnectionStrings("AccountApplication").ConnectionString
    Private Shared _CompanySetting1 As String = ConfigurationManager.ConnectionStrings("CompanySetting1").ConnectionString
    Private Shared _CompanySetting2 As String = ConfigurationManager.ConnectionStrings("CompanySetting2").ConnectionString
    Private Shared _CompanySetting3 As String = ConfigurationManager.ConnectionStrings("CompanySetting3").ConnectionString
#End Region

#Region "Shared"


    'Public Shared connection As New SqlConnection(_ConnectionString)
    'Public Shared connection1 As New SqlConnection(_CompanySetting1)
    'Public Shared connection2 As New SqlConnection(_CompanySetting2)
    'Public Shared connection3 As New SqlConnection(_CompanySetting3)

    Private Shared _conn As SqlConnection
    Public Shared Function connection() As SqlConnection
        _conn = New SqlConnection(_ConnectionString)
        'End If
        Return _conn
    End Function
    Private Shared _conn1 As SqlConnection
    Public Shared Function connection1() As SqlConnection
        _conn1 = New SqlConnection(_CompanySetting1)
        'End If
        Return _conn1
    End Function
    Private Shared _conn2 As SqlConnection
    Public Shared Function connection2() As SqlConnection
        _conn2 = New SqlConnection(_CompanySetting2)
        'End If
        Return _conn2
    End Function
    Private Shared _conn3 As SqlConnection
    Public Shared Function connection3() As SqlConnection
        _conn3 = New SqlConnection(_CompanySetting3)
        'End If
        Return _conn3
    End Function

    Public Shared connectionEnt As New SqlConnection(_ConnectionStringEnt)
    Public Shared connectionAccount As New SqlConnection(_ConnectionStringAccount)
    'use appsetting
    Public Shared xmlFile As String = ConfigurationSettings.AppSettings("xmlFile")
    Public Shared companyCode As String = ConfigurationSettings.AppSettings("CompanyCode")
    Public Shared poCompany As String = ConfigurationSettings.AppSettings("POCompany")
    Public Shared PostRequest As String = ConfigurationSettings.AppSettings("PostRequest")
    Public Shared PinePacific_AddressE As String = ConfigurationSettings.AppSettings("PinePacific_AddressE")

    Public Shared PinePacific_AddressT As String = ConfigurationSettings.AppSettings("PinePacific_AddressT")
    Public Shared PIM_AddressT As String = ConfigurationSettings.AppSettings("PIM_AddressT")
    Public Shared Location_SARABURI As String = ConfigurationSettings.AppSettings("Location_SARABURI")
    Public Shared CompanyID As String = ConfigurationSettings.AppSettings("CompanyID")
#End Region

    Public Shared Function DBName() As String
        Dim str As String = String.Empty
        Select Case poCompany
            Case "PS"
                str = "shell_db."
            Case "PP"
                str = "off_pp."
            Case "PIM"
                str = "off_pim."
            Case "PM"
                str = "off_pm."
        End Select
        Return str
    End Function

    Public Shared Function PineDBName() As String
        Dim str As String = String.Empty
        Select Case poCompany
            Case "PS"
                str = "shell_db."
            Case "PP"
                str = "off_pp."
            Case "PIM"
                str = "off_pim."
            Case "PM"
                str = "off_pm."
                'Case "PS"
                '    str = "shell_db."
                'Case "PP"
                '    str = "Endeavour."
                'Case "PIM"
                '    str = "Pim_db."
                'Case "PM"
                '    str = "Pinemetalloid."
        End Select
        Return str
    End Function

    Public Shared Function DBName(ByVal CompanyName As String) As String
        Dim str As String = String.Empty
        Select Case CompanyName.Trim
            Case "PIM"
                str = "off_pim"
            Case "PM"
                str = "off_pm"
            Case "PP"
                str = "off_pp"
        End Select
        Return str
    End Function
    Public Shared Function GetCompanyID(ByVal CompanyName As String) As Integer
        Dim ID As Integer = 0
        Select Case CompanyName.Trim
            Case "PIM"
                ID = 7
            Case "PM"
                ID = 6
            Case "PP"
                ID = 5
            Case "PS"
                ID = 4
        End Select
        Return ID
    End Function

    'Public Shared Function GetConnByCompanyCode(ByVal CompanyCode As String) As SqlConnection
    '    Select Case CompanyCode.Trim
    '        Case "PIM"
    '            Return connection1
    '        Case "P/M"
    '            Return connection2
    '        Case "P/P"
    '            Return connection3
    '        Case Else
    '            Return Nothing
    '    End Select
    'End Function
    Public Shared Function GetConnByCompanyID(ByVal CompanyID As Integer) As SqlConnection
        Select Case CompanyID
            Case 3, 7
                'PIM
                Return connection1()
            Case 2, 6
                'P/M
                Return connection2()
            Case 1, 5
                'P/P
                Return connection3
            Case Else
                Return Nothing
        End Select
    End Function
    Public Shared Function ProductConnInsert() As SqlConnection
        ' ถ้า เป้น Products ของ PIM จะใช้ Table off_pim 
        ' แต่ถ้าเป็น Pine หรือ Pine Met. จะใช้ Table กลาง  ที่ Ent_db
        Select Case companyCode
            Case "PI"
                Return connection1
            Case Else
                Return connectionEnt
        End Select
    End Function
    
End Class
