Imports PINE.DBUtil
Imports PINE.Security

Public Class _Default
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            txtLoginName.Text = Session("UserLogin")
            If Request("CLR_APP_VAR") <> "" Then
                Application.Remove(Request("CLR_APP_VAR"))
            End If

            AppVarDiv.InnerHtml = ShowAppVar()
            AppVarDiv.Attributes.Add("Title", "Application Variable")

            CurrConDiv.InnerHtml = ShowCurrentConnection()
        End If
    End Sub

    Protected Sub btChangeUser_Click(sender As Object, e As EventArgs) Handles btChangeUser.Click
        'Try
        '    Dim clsUser As New AccessData.clsUser(DBConnection.MainConnection)
        '    Dim UserLan As String = txtLoginName.Text
        '    Dim dt As New DataTable
        '    dt = clsUser.GetUserByLogin(UserLan)
        '    If dt.Rows.Count > 0 Then
        '        Session("UserName") = dt.Rows(0)("UserName")
        '        Session("Division") = dt.Rows(0)("Division")
        '        Session("Name1") = dt.Rows(0)("Name1")
        '    Else
        '        Session("UserName") = "None User"
        '        Session("Division") = "None Division"
        '    End If
        '    Session("Month") = Month(DateTime.Now)
        '    Session("Year") = Year(DateTime.Now)
        'Catch ex As Exception
        '    Throw ex
        'End Try
        Dim userLogin As String = txtLoginName.Text
        If Not userLogin.StartsWith("PINEPACIFIC\", StringComparison.OrdinalIgnoreCase) Then
            If userLogin = "Napat-NB\Napat" Then 'TODO: เอาออกก่อน Publish (USER)
                userLogin = "PINEPACIFIC\Napatr"
            ElseIf Environment.MachineName = "PC-TANAKORN" Then 'TODO: เอาออกก่อน Publish (USER)
                userLogin = "PINEPACIFIC\tanakorn"
            ElseIf Environment.MachineName = "PC-ADISORN" Then 'TODO: เอาออกก่อน Publish (USER)
                userLogin = "PINEPACIFIC\adisorn"
            Else
                userLogin = "PINEPACIFIC\" & userLogin
            End If
        End If
        Dim a = ConnectionManagement.DefaultConnection

        Dim myUser As SystemUser = UserManagement.FindUser(userLogin)
        With myUser
            Session("myUser") = myUser
            Session("UserID") = .UserID
            Session("UserName") = .UserName
            Session("UserLogin") = .UserLogin
            Session("Division") = .Division
        End With
        Session("Month") = Month(DateTime.Now)
        Session("Year") = Year(DateTime.Now)
    End Sub

    Private Function ShowAppVar() As String
        Dim s As String = ""

        For Each v As String In Application.AllKeys
            If Not v Is Nothing Then
                s &= v &
                     ": " & Application(v).ToString() &
                     "<a href='Default.aspx?CLR_APP_VAR=" & v & "'><img src='/ImageLibrary/icDelete.gif' border='0'></a>" &
                     "<br />"
            Else
                s &= v &
                     ": Nothing" &
                     "<a href='Default.aspx?CLR_APP_VAR=" & v & "'><img src='/ImageLibrary/icDelete.gif' border='0'></a>" &
                     "<br />"
            End If
        Next

        Return s
    End Function

    Private Function ShowCurrentConnection() As String
        Dim s As String = ""
        s &= "DataSource (Server):" & DBConnection.connection.DataSource & "<br/>"
        s &= "Database           :" & DBConnection.connection.Database & "<br/>"
        s &= "Connection String  : " & DBConnection.connection.ConnectionString.Replace("sa", "....").Replace("endeavour", "....") & "<br/>"
        Return s
    End Function
End Class