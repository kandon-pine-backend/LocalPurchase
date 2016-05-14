Imports System.Data
Imports System.Data.SqlClient

Public Class clsProducts
    Inherits clsUtility
    Public Function Insert(ByVal Conn As SqlConnection, ByVal Tran As SqlTransaction, _
                               ByVal LogNo As String, ByVal LogType As String, ByVal LogUserName As String, ByVal LogAction As String, _
                                     Optional ByVal LogDateOccur As DateTime = Nothing) As Integer
        Dim rowAffected As Integer = 0
        If LogNo <> "" And LogAction <> "" And LogType <> "" Then
            '*******เพื่อป้องกันความผิดพลาด การ A (Add) , D (Delete), C (Completed) จะเกิด Log แค่ครั้งเดียว จึงต้องมีการ Delete Log ทิ้งเพื่อความมั่นใจ*******
            If LogAction = "A" Or LogAction = "D" Or LogAction = "C" Then
                'Del(Conn, Tran, LogNo, LogType, LogAction)
            End If
            '**********************************************************************************************
            Try
                Sql = " INSERT INTO  [MT_Log]"
                Sql &= " (LogNo, LogType, LogUserName, LogDateOccur, LogAction) "
                Sql &= "     VALUES"
                Sql &= " (@LogNo, @LogType, @LogUserName, " & IIf(LogDateOccur <> Nothing And LogDateOccur <> DateTime.MinValue, "'" & LogDateOccur.ToString("yyyy-MM-dd") & "'", "getdate()") & ", @LogAction) "
                Dim cmd As New SqlCommand(Sql, Conn, Tran)
                cmd.Parameters.Add("@LogNo", SqlDbType.VarChar).Value = LogNo
                cmd.Parameters.Add("@LogType", SqlDbType.VarChar).Value = LogType
                cmd.Parameters.Add("@LogUserName", SqlDbType.VarChar).Value = LogUserName
                cmd.Parameters.Add("@LogAction", SqlDbType.VarChar).Value = LogAction
                rowAffected = cmd.ExecuteNonQuery()
            Catch ex As Exception
                Throw New System.Exception(ex.Message)
            End Try
        End If
        Return rowAffected

    End Function


End Class



 