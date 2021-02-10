Imports System.Web.SessionState
Imports AcessData
Imports PINE.DBUtil
Imports PINE.Security

Public Class Global_asax
    Inherits System.Web.HttpApplication

    Sub Application_Start(ByVal sender As Object, ByVal e As EventArgs)
        ' Fires when the application is started
        Application("CompanyID") = ConfigurationManager.AppSettings("CompanyID")
        Dim DatabaseType = ConnectionManagement.DBType.IELocal
        ConnectionManagement.DefaultConnection = ConnectionManagement.GetConnection(DatabaseType, Application("CompanyID"))
    End Sub

    Sub Session_Start(ByVal sender As Object, ByVal e As EventArgs)
        Try
            ' Fires when the session is started
            Dim clsUser As New clsUser(DBConnection.connection)
            Dim UserLan As String = User.Identity.Name.ToString
            Dim dt As New DataTable
            dt = clsUser.GetUserByLogin(UserLan)
            If dt.Rows.Count > 0 Then
                Session("UserName") = dt.Rows(0)("UserName")
                Session("Division") = dt.Rows(0)("Division")
            Else
                Session("UserName") = "None User"
                Session("Division") = "None Division"
            End If
            Dim userLogin As String = Request.ServerVariables("REMOTE_USER")
            Dim _Security As New SystemUserBL(ConnectionManagement.DefaultConnection) 'ConnectionManagement.GetConnection(ConnectionManagement.DBType.IE, Application("CompanyID"))
            Dim myUser As SystemUser = _Security.GetClassByLogin(userLogin)
            If Not myUser Is Nothing Then
                With myUser
                    Session("MyUser") = myUser
                    Session("UserID") = .UserID
                    Session("UserLogin") = .UserLogin
                End With
            Else
                Session("MyUser") = ""
                Session("UserID") = ""
                Session("UserLogin") = ""
            End If


            Session("Month") = Month(DateTime.Now)
            Session("Year") = Year(DateTime.Now)
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Sub Application_BeginRequest(ByVal sender As Object, ByVal e As EventArgs)
        ' Fires at the beginning of each request
    End Sub

    Sub Application_AuthenticateRequest(ByVal sender As Object, ByVal e As EventArgs)
        ' Fires upon attempting to authenticate the use
    End Sub

    Sub Application_Error(ByVal sender As Object, ByVal e As EventArgs)
        ' Fires when an error occurs
    End Sub

    Sub Session_End(ByVal sender As Object, ByVal e As EventArgs)
        ' Fires when the session ends
        Session.Remove("UserName")
        Session.Remove("Division")
        Session.Remove("Month")
        Session.Remove("Year")
    End Sub

    Sub Application_End(ByVal sender As Object, ByVal e As EventArgs)
        ' Fires when the application ends
    End Sub

End Class