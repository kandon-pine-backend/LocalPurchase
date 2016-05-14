Imports System.Data
Imports System.Data.SqlClient

Public Class clsLog
    Inherits clsUtility
    Public Function Insert(ByVal Conn As SqlConnection, ByVal Tran As SqlTransaction, _
                           ByVal LogNo As String, ByVal LogType As String, ByVal LogUserName As String, ByVal LogAction As String, _
                                 Optional ByVal LogDateOccur As DateTime = Nothing) As Integer
        Dim rowAffected As Integer = 0
        If LogNo <> "" And LogAction <> "" And LogType <> "" Then
            '*******เพื่อป้องกันความผิดพลาด การ A (Add) , D (Delete), C (Completed) จะเกิด Log แค่ครั้งเดียว จึงต้องมีการ Delete Log ทิ้งเพื่อความมั่นใจ*******
            If LogAction = "A" Or LogAction = "D" Or LogAction = "C" Then
                Del(Conn, Tran, LogNo, LogType, LogAction)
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

    Public Function Del(ByVal Conn As SqlConnection, ByVal Tran As SqlTransaction, _
                      ByVal LogNo As String, ByVal LogType As String, ByVal LogAction As String _
                      ) As Integer
        Dim rowAffected As Integer = 0
        If LogNo <> "" And LogAction <> "" And LogType <> "" Then
            Try
                Sql = " DELETE FROM [MT_Log]   "
                Sql &= " WHERE LogNo = @LogNo"
                Sql &= " AND  LogType = @LogType"
                Sql &= " AND  LogAction = @LogAction"

                Dim cmd As New SqlCommand(Sql, Conn, Tran)
                cmd.Parameters.Add("@LogNo", SqlDbType.VarChar).Value = LogNo
                cmd.Parameters.Add("@LogType", SqlDbType.VarChar).Value = LogType
                cmd.Parameters.Add("@LogAction", SqlDbType.VarChar).Value = LogAction
                rowAffected = cmd.ExecuteNonQuery()
            Catch ex As Exception
                Throw New System.Exception(ex.Message)
            End Try
        End If
        Return rowAffected

    End Function

    Public Function GetDetailHTML(ByVal LogNo As String, ByVal LogType As String) As String
        Dim Output As String = ""
        Sql = " SELECT     LogID, LogNo, LogType, LogUserName, LogDateOccur, LogAction"
        Sql &= " FROM       MT_Log"
        Sql &= " WHERE     (LogType = '" & LogType & "') AND (LogNo = '" & LogNo & "')"
        Sql &= " ORDER BY LogDateOccur"
        Dim dt As DataTable = GetDataTableFromSQL(Sql, 0)
        If dt.Rows.Count > 0 Then
            For i As Integer = 0 To dt.Rows.Count - 1
                Output &= "[" & clsUtility.CV_ObjToDate_ddMMyyyyHHmm(dt.Rows(i)("LogDateOccur")) & "]  "
                If dt.Rows(i)("LogAction").ToString = "A" Then
                    Output &= "Create by : " & dt.Rows(i)("LogUserName").ToString
                ElseIf dt.Rows(i)("LogAction").ToString = "E" Then
                    Output &= "Edit by : " & dt.Rows(i)("LogUserName").ToString
                ElseIf dt.Rows(i)("LogAction").ToString = "D" Then
                    Output &= "Delete by : " & dt.Rows(i)("LogUserName").ToString
                ElseIf dt.Rows(i)("LogAction").ToString = "C" Then
                    Output &= "Completed by : " & dt.Rows(i)("LogUserName").ToString
                Else
                    Output &= dt.Rows(i)("LogAction").ToString & "  by : " & dt.Rows(i)("LogUserName").ToString
                End If
                If i <> dt.Rows.Count - 1 Then
                    Output &= "<br/>"
                End If
            Next
        End If

        Return Output
    End Function
    Public Function ChkActive(ByVal LogNo As String, ByVal LogType As String, ByVal LogAction As String) As Boolean
        Dim MaxID As String = ""
        If LogNo <> "" And LogAction <> "" And LogType <> "" Then
            Sql = " select  LogAction "
            Sql &= " from MT_Log "
            Sql &= " WHERE LogNo = '" & LogNo & "'"
            Sql &= " AND  LogType = '" & LogType & "'"
            Sql &= " AND  LogAction = '" & LogAction & "'"
            MaxID = MyExecuteScalar(Sql, 0)
        End If

        If MaxID <> "" Then
            Return True
        Else
            Return False
        End If
    End Function
    'Public Function GetNewOrder() As Integer
    '    Sql = " select  MAX(SetOrder) "
    '    Sql &= " from MT_McSets "
    '    Dim MaxID As String = MyExecuteScalar(Sql, 0)
    '    If MaxID <> "" Then
    '        Return CInt(MaxID) + 1
    '    Else
    '        Return 0
    '    End If
    'End Function

    'Public Function UpdateName(ByVal Conn As SqlConnection, ByVal Tran As SqlTransaction, _
    '                      ByVal SetID As String, ByVal SetName As String _
    '                      ) As Integer
    '    Dim rowAffected As Integer = 0
    '    If SetID <> "" And SetName <> "" Then
    '        Try
    '            Sql = " UPDATE  [MT_McSets] SET "
    '            Sql &= " SetName = @SetName  "
    '            Sql &= " WHERE SetID = @SetID"
    '            Sql &= " "
    '            Sql &= " "

    '            Dim cmd As New SqlCommand(Sql, Conn, Tran)
    '            cmd.Parameters.Add("@SetID", SqlDbType.Int).Value = SetID
    '            cmd.Parameters.Add("@SetName", SqlDbType.VarChar).Value = SetName
    '            rowAffected = cmd.ExecuteNonQuery()
    '        Catch ex As Exception
    '            Throw New System.Exception(ex.Message)
    '        End Try
    '    End If
    '    Return rowAffected

    'End Function

    'Public Function UpdateActive(ByVal Conn As SqlConnection, ByVal Tran As SqlTransaction, _
    '                      ByVal SetID As String, ByVal SetActive As Boolean _
    '                      ) As Integer
    '    Dim rowAffected As Integer = 0
    '    If SetID <> "" Then
    '        Try
    '            Sql = " UPDATE  [MT_McSets] SET "
    '            Sql &= " SetActive = @SetActive "
    '            If SetActive = False Then
    '                Sql &= " ,SetInActiveDate = getdate() "
    '            Else
    '                Sql &= " ,SetInActiveDate = NULL "
    '            End If
    '            Sql &= " WHERE SetID = @SetID"

    '            Dim cmd As New SqlCommand(Sql, Conn, Tran)
    '            cmd.Parameters.Add("@SetID", SqlDbType.Int).Value = SetID
    '            cmd.Parameters.Add("@SetActive", SqlDbType.Bit).Value = SetActive
    '            rowAffected = cmd.ExecuteNonQuery()
    '        Catch ex As Exception
    '            Throw New System.Exception(ex.Message)
    '        End Try
    '    End If
    '    Return rowAffected

    'End Function
    'Public Function GetInputProducts(ByVal RPstd_ID As String) As DataTable

    '    Sql = "  SELECT RSI.*,P.ProductName  "
    '    Sql &= " FROM   RepackStdInput AS RSI LEFT JOIN Products AS P  "
    '    Sql &= "        ON RSI.ProductID = P.ProductID "
    '    Sql &= " WHERE   RSI.RPstd_ID =  " & IIf(RPstd_ID = "", "-9999", RPstd_ID)
    '    'Sql &= " ORDER BY  P.ProductName "
    '    Return GetDataTableFromSQL(Sql, 0)
    'End Function
    'Public Function GetOutputProducts(ByVal RPstd_ID As String) As DataTable

    '    Sql = "  SELECT RSO.*,P.ProductName  "
    '    Sql &= " FROM   RepackStdOutput AS RSO LEFT JOIN Products AS P  "
    '    Sql &= "        ON RSO.ProductID = P.ProductID "
    '    Sql &= " WHERE   RSO.RPstd_ID =  " & IIf(RPstd_ID = "", "-9999", RPstd_ID)
    '    'Sql &= " ORDER BY  P.ProductName "
    '    Return GetDataTableFromSQL(Sql, 0)
    'End Function
    'Public Function GetProductsList(ByVal RPstd_Active As String, ByVal In_Out As String, ByVal ProductName As String) As DataTable
    '    Sql = "  SELECT RS.RPstd_ID"
    '    Sql &= " 	 , RS.RPstd_Active"
    '    Sql &= " 	 , RSI.ProductID AS ProductID_In"
    '    Sql &= " 	 , RSI.ProductName  as ProductName_In"
    '    Sql &= " 	 , RSO.ProductID AS ProductID_Out"
    '    Sql &= " 	 , RSO.ProductName  AS ProductName_Out"
    '    Sql &= " 	 , RSO.ShowOnPlan"
    '    Sql &= " FROM"
    '    Sql &= " 	RepackStd AS RS "
    '    Sql &= " 	INNER JOIN "
    '    Sql &= "        (SELECT RepackStdInput.*,Products.ProductName FROM  RepackStdInput INNER JOIN Products ON RepackStdInput.ProductID = Products.ProductID) AS RSI    "
    '    Sql &= " 		ON RS.RPstd_ID = RSI.RPstd_ID "
    '    Sql &= " 	INNER JOIN  "
    '    Sql &= "        (SELECT RepackStdOutput.*,Products.ProductName FROM  RepackStdOutput INNER JOIN Products ON RepackStdOutput.ProductID = Products.ProductID)  AS RSO "
    '    Sql &= " 		ON RS.RPstd_ID = RSO.RPstd_ID "
    '    Sql &= " WHERE"
    '    Sql &= " 	(RS.RPstd_Active = " & RPstd_Active & ") "
    '    If In_Out <> "" And ProductName.Trim <> "" Then
    '        Sql &= " AND "

    '        If In_Out = "in" Then
    '            'Sql &= " AND RSI.ProductName LIKE '%" & ProductName & "%'	"
    '            Sql &= " RS.RPstd_ID IN ("
    '            Sql &= " SELECT RepackStdInput.RPstd_ID FROM  RepackStdInput INNER JOIN Products ON RepackStdInput.ProductID = Products.ProductID  WHERE Products.ProductName LIKE '%" & ProductName & "%' "
    '            Sql &= "              )"

    '        ElseIf In_Out = "out" Then
    '            'Sql &= " AND RSO.ProductName LIKE '%" & ProductName & "%'	"
    '            Sql &= " RS.RPstd_ID IN ("
    '            Sql &= " SELECT RepackStdOutput.RPstd_ID FROM  RepackStdOutput INNER JOIN Products ON RepackStdOutput.ProductID = Products.ProductID  WHERE Products.ProductName LIKE '%" & ProductName & "%' "
    '            Sql &= "              )"
    '        End If
    '    End If

    '    Return GetDataTableFromSQL(Sql, 0)
    'End Function
    'Public Function isExist(ByVal DT_Input As DataTable, ByVal DT_Output As DataTable, Optional ByVal ExceptRPstd_ID As String = "") As Boolean
    '    Dim OutPut As Boolean = False

    '    If DT_Input.Rows.Count > 0 And DT_Output.Rows.Count > 0 Then
    '        '**** เอาทุก RPstd_Id และทุก ProductID ใน RPstdId 
    '        Sql = " SELECT * FROM RepackStdInput AS TB1 WHERE RPstd_ID IN  "
    '        Sql &= "    (    "
    '        Sql &= "     SELECT DISTINCT  RPstd_ID FROM RepackStdInput   WHERE    "
    '        Sql &= "     ProductID IN ( "
    '        For i As Integer = 0 To DT_Input.Rows.Count - 1
    '            Sql &= "'" & DT_Input.Rows(i)("ProductID").ToString.Trim & "'"
    '            If i <> DT_Input.Rows.Count - 1 Then
    '                Sql &= " , "
    '            End If
    '        Next
    '        Sql &= "                 )"
    '        Sql &= "    )     "
    '        If ExceptRPstd_ID <> "" Then 'ใช้ในกรณี update เพื่อดูว่า มันจะไปซ้ำกับตัวอื่นหรือไม่ (โดย WHERE เอาตัวมันเองออก)
    '            Sql &= " AND RPstd_ID <> " & ExceptRPstd_ID
    '        End If

    '        Dim DT_Input_DB As DataTable = GetDataTableFromSQL(Sql, 0)
    '        Dim DTExistInput As DataTable = New DataTable
    '        DTExistInput.Columns.Add(New DataColumn("RPstd_ID", System.Type.GetType("System.String")))

    '        If DT_Input_DB.Rows.Count > 0 Then
    '            Dim DT_DistinctID As DataTable = (New DataView(DT_Input_DB)).ToTable(True, "RPstd_ID")
    '            For i As Integer = 0 To DT_DistinctID.Rows.Count - 1
    '                Dim _RPStdID As String = DT_DistinctID.Rows(i)(0).ToString
    '                Dim DT_Product_ByID As DataTable = (New DataView(DT_Input_DB, "RPstd_ID = " & _RPStdID, "ProductID", DataViewRowState.CurrentRows)).ToTable(True, "ProductID")

    '                If DT_Input.Rows.Count = DT_Product_ByID.Rows.Count Then 'เทียบ จำนวน ต้องเท่ากัน  ก่อน!
    '                    Dim AmountOfPrductCount As Integer = DT_Product_ByID.Rows.Count
    '                    Dim AmountOfPrductCheck As Integer = 0
    '                    '************ "--นับดู--" ว่าใน DB ID นี้  ตรงกับ ที่ user เลือกทุกตัวใหม
    '                    For j As Integer = 0 To DT_Input.Rows.Count - 1
    '                        Dim DR() As DataRow = DT_Product_ByID.Select("ProductID='" & DT_Input.Rows(j)("ProductID").ToString & "'")
    '                        If DR.Length > 0 Then
    '                            AmountOfPrductCheck += 1 'ถ้าเจอว่ามี Product อยุ่ให้นับ
    '                        End If
    '                    Next
    '                    If AmountOfPrductCount = AmountOfPrductCheck Then 'จำนวนทั้งหมดของ RPstd_ID ตรงกับที่ Userเลือกไว้(DT_Input) ทุกตัว
    '                        Dim _r As DataRow
    '                        _r = DTExistInput.NewRow()
    '                        _r("RPstd_ID") = _RPStdID
    '                        DTExistInput.Rows.Add(_r) 'ให้เอา RPstd_ID ของตัวนี้ใส่ไว้ เพื่อเอาไปเทียบกับฝั่ง Output (แสดงว่า ฝั่ง Input มีการใส่ซ้ำแล้ว)
    '                    End If
    '                    '***************************************************************************
    '                End If
    '            Next
    '        End If

    '        ' ถ้ามี Input ซ้ำ ก็ให้มาดูฝั้ง Output โดยใช้ RPstd_ID ที่ซ้ำฝั่ง Input มา WHERE ด้วย
    '        If DTExistInput.Rows.Count > 0 Then
    '            For i As Integer = 0 To DTExistInput.Rows.Count - 1 'เอา DT Input มาวนเอา StdID ที่ซ้ำในฝั่ง Input มาดูว่า Output ซ้ำหริอเปล่า
    '                Sql = " SELECT OutPutTB.RPstd_ID "
    '                Sql &= "  FROM "
    '                Sql &= "(  "

    '                Sql &= "    SELECT    RSO.RPstd_ID     "
    '                Sql &= "            , count(RSO.ProductID) AS CountProductsONWhere   "
    '                Sql &= "            , (SELECT  count(A.ProductID) FROM RepackStdOutput AS A  WHERE A.RPstd_ID = RSO.RPstd_ID) AS CountProductsONthisID   "
    '                Sql &= "    FROM RepackStdOutput AS RSO          "
    '                Sql &= "    WHERE"
    '                Sql &= "        RSO.RPstd_ID =  " & DTExistInput.Rows(i)("RPstd_ID").ToString
    '                Sql &= "    AND RSO.ProductID IN ( "
    '                For j As Integer = 0 To DT_Output.Rows.Count - 1
    '                    Sql &= "'" & DT_Output.Rows(j)("ProductID").ToString.Trim & "'"
    '                    If j <> DT_Output.Rows.Count - 1 Then
    '                        Sql &= ","
    '                    End If
    '                Next
    '                Sql &= "                         )"
    '                Sql &= "    GROUP BY RSO.RPstd_ID  "
    '                Sql &= ") AS OutPutTB  "
    '                Sql &= "    "
    '                Sql &= " WHERE "
    '                Sql &= "        OutPutTB.CountProductsONWhere =   " & DT_Output.Rows.Count 'จำนวนต้องเท่ากับที่ WHERE IN
    '                Sql &= "    AND OutPutTB.CountProductsONthisID =    " & DT_Output.Rows.Count 'และต้องเท่ากับที่Product ทั้งหมดที่อยู่ใน RPstdID นี้
    '                Sql &= "        "

    '                Dim DTExistOutput As DataTable = GetDataTableFromSQL(Sql, 0)
    '                If DTExistOutput.Rows.Count > 0 Then 'เจอว่า Output ก็มีซ้ำ                ก็ให้ Reuurn ว่าซ้ำเลย
    '                    Return True
    '                End If
    '            Next
    '        End If


    '    End If
    '    Return OutPut
    'End Function


    ''*************




    'Public Function Update(ByVal Conn As SqlConnection, ByVal Tran As SqlTransaction, _
    '                       ByVal RPstd_ID As String, ByVal DT_Input As DataTable, ByVal DT_Output As DataTable _
    '                       ) As Integer



    '    Dim rowAffected As Integer = 0
    '    If RPstd_ID <> "" Then

    '        Try

    '            Sql = " DELETE FROM [RepackStdInput] "
    '            Sql &= " WHERE  RPstd_ID = " & RPstd_ID
    '            Sql &= " DELETE FROM [RepackStdOutput] "
    '            Sql &= " WHERE  RPstd_ID = " & RPstd_ID


    '            With DT_Input
    '                For i As Integer = 0 To .Rows.Count - 1
    '                    Dim ProductID As String = .Rows(i)("ProductID").ToString.Trim
    '                    Sql &= " INSERT INTO [RepackStdInput]    "
    '                    Sql &= "  (RPstd_ID, ProductID)   "
    '                    Sql &= "     VALUES"
    '                    Sql &= "  (" & RPstd_ID & ",'" & ProductID & "')   "
    '                    Sql &= "     "
    '                Next
    '            End With

    '            With DT_Output
    '                For i As Integer = 0 To .Rows.Count - 1
    '                    Dim ProductID As String = .Rows(i)("ProductID").ToString.Trim
    '                    Dim ShowOnPlan As String = IIf(.Rows(i)("ShowOnPlan").ToString.ToLower.Trim = "true", "1", "0")
    '                    Sql &= " INSERT INTO [RepackStdOutput]    "
    '                    Sql &= "  (RPstd_ID, ProductID, ShowOnPlan)   "
    '                    Sql &= "     VALUES"
    '                    Sql &= "  (" & RPstd_ID & ",'" & ProductID & "'," & ShowOnPlan & ")   "
    '                    Sql &= "     "
    '                Next
    '            End With


    '            Dim cmd As New SqlCommand(Sql, Conn, Tran)

    '            rowAffected = cmd.ExecuteNonQuery()

    '        Catch ex As Exception
    '            Throw New System.Exception(ex.Message)
    '        End Try

    '    End If

    '    Return rowAffected
    'End Function

    'Public Function ActiveStatus(ByVal Conn As SqlConnection, ByVal Tran As SqlTransaction, _
    '                       ByVal RPstd_ID As String, ByVal _ActiveStatus As Boolean _
    '                       ) As Integer

    '    Dim rowAffected As Integer = 0
    '    If RPstd_ID <> "" Then

    '        Try

    '            Sql = " UPDATE [RepackStd] "
    '            Sql &= " SET  "
    '            Sql &= " RPstd_Active =  " & IIf(_ActiveStatus = True, "1", "0")
    '            Sql &= " WHERE  RPstd_ID = " & RPstd_ID

    '            Dim cmd As New SqlCommand(Sql, Conn, Tran)

    '            rowAffected = cmd.ExecuteNonQuery()

    '        Catch ex As Exception
    '            Throw New System.Exception(ex.Message)
    '        End Try

    '    End If

    '    Return rowAffected
    'End Function

    'Public Function Del(ByVal Conn As SqlConnection, ByVal Tran As SqlTransaction, _
    '                       ByVal RPstd_ID As String _
    '                       ) As Integer

    '    Dim rowAffected As Integer = 0
    '    If RPstd_ID <> "" Then

    '        Try

    '            Sql = " DELETE FROM [RepackStdInput] "
    '            Sql &= " WHERE  RPstd_ID = " & RPstd_ID
    '            Sql &= " DELETE FROM [RepackStdOutput] "
    '            Sql &= " WHERE  RPstd_ID = " & RPstd_ID
    '            Sql &= " DELETE FROM [RepackStd] "
    '            Sql &= " WHERE  RPstd_ID = " & RPstd_ID


    '            Dim cmd As New SqlCommand(Sql, Conn, Tran)

    '            rowAffected = cmd.ExecuteNonQuery()

    '        Catch ex As Exception
    '            Throw New System.Exception(ex.Message)
    '        End Try

    '    End If

    '    Return rowAffected
    'End Function
End Class



