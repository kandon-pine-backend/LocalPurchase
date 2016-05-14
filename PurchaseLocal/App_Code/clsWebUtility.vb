Imports System.Data
Imports Microsoft.VisualBasic
Imports System.Data.SqlClient
Imports System.Globalization
Imports System.Threading




Public Class clsWebUtility
    'Inherits clsConnectionManager
    Protected Sql As String
    Protected TableName As String
    Protected _DV As DataView
    Protected _DT As DataTable
    Protected _Sort As String
    Protected trans As SqlTransaction
    ' Private Shared en As System.IFormatProvider = System.Globalization.CultureInfo.CreateSpecificCulture("en-AU").DateTimeFormat
    '***************** วันที่ ไป Set ไว้ที่  Web.config แแล้ว  <globalization culture="en-AU" uiCulture="en-AU" />
    Public litPageName As New Literal
    Public litMode As New Literal
    Private Shared en As System.IFormatProvider = System.Globalization.CultureInfo.CreateSpecificCulture("en-AU").DateTimeFormat



    Public Sub ShowMasterDetail(ByVal Master As MasterPage)
        litPageName = CType(Master.FindControl("litPageName"), Literal)
        litMode = CType(Master.FindControl("litmode"), Literal)
    End Sub

    Public Shared Function DistinctDT(ByVal dt As DataTable, ByVal ParamArray Field() As String) As DataTable
        Dim dtOutput As New DataTable
        Dim _fieldSort As String = "" 'จะ Sort หลังจาก Distinct ให้ด้วย
        For i As Integer = 0 To Field.Length - 1
            _fieldSort &= Field(i)
            If i <> Field.Length - 1 Then
                _fieldSort &= ","
            End If
        Next
        If dt.Rows.Count > 0 And Field.Length > 0 Then
            dtOutput = New DataView(dt, "", _fieldSort, DataViewRowState.CurrentRows).ToTable(True, Field)
        End If
        Return dtOutput
    End Function
    Public Shared Function DistinctDateDT(ByVal dt As DataTable, ByVal FieldDateString As String, Optional ByVal Sort As String = "ASC") As DataTable
        'Distinct ให้เหลือแค่ Date  แต่ Field ยังเป็น String อยู่
        Dim dtDistinct As New DataTable
        If dt.Rows.Count > 0 And FieldDateString.Length > 0 Then
            dtDistinct = New DataView(dt, "", FieldDateString, DataViewRowState.CurrentRows).ToTable(True, FieldDateString)
        End If
        ' ทำให้เป็น Field DateTime
        Dim dtDate As New DataTable
        dtDate.Columns.Add(New DataColumn(FieldDateString, Type.GetType("System.DateTime")))
        Dim dr As DataRow
        For i As Integer = 0 To dtDistinct.Rows.Count - 1
            dr = dtDate.NewRow
            dr(FieldDateString) = CDate(dtDistinct.Rows(i)(0))
            dtDate.Rows.Add(dr)
        Next
        ' Sort Date
        Dim dtOutput As New DataTable
        dtOutput = New DataView(dtDate, "", FieldDateString & " " & Sort, DataViewRowState.CurrentRows).ToTable()

        Return dtOutput
    End Function

#Region " Date and Time Output is String  "
    Public Shared Function CV_ObjToDate_ddMMyyyy(ByVal ObjDate As Object) As String
        Dim _Val As String = "", _date As DateTime = DateTime.MinValue
        If ObjDate IsNot Nothing Then
            If ObjDate IsNot System.DBNull.Value Then
                _date = DirectCast(ObjDate, DateTime)
                If _date <> DateTime.MinValue Then
                    _Val = _date.ToString("dd/MM/yyyy")
                End If
            End If
        End If
        Return _Val
    End Function
    Public Shared Function CV_ObjToDate_ddMMyyyyHHmm(ByVal ObjDate As Object) As String
        Dim _Val As String = "", _date As DateTime = DateTime.MinValue
        If ObjDate IsNot Nothing Then
            If ObjDate IsNot System.DBNull.Value Then
                _date = DirectCast(ObjDate, DateTime)
                If _date <> DateTime.MinValue Then
                    _Val = _date.ToString("dd/MM/yyyy HH:mm")
                End If
            End If
        End If
        Return _Val
    End Function
    Public Shared Function CV_ObjToStr_dd_MMM_yyyy(ByVal ObjDate As Object) As String
        Dim _Val As String = "", _date As DateTime = DateTime.MinValue
        If ObjDate IsNot Nothing Then
            If ObjDate IsNot System.DBNull.Value Then
                _date = DirectCast(ObjDate, DateTime)
                If _date <> DateTime.MinValue Then
                    _Val = _date.ToString("dd MMM yyyy")
                End If
            End If
        End If
        Return _Val
    End Function
    Public Shared Function CV_ObjToDate_HHmm(ByVal ObjDate As Object, ByVal Separator As String) As String
        Dim _Val As String = "", _date As DateTime = DateTime.MinValue
        If ObjDate IsNot Nothing Then
            If ObjDate IsNot System.DBNull.Value Then
                _date = DirectCast(ObjDate, DateTime)
                If _date <> DateTime.MinValue Then
                    _Val = _date.ToString("HH" & Separator & "mm")
                End If
            End If
        End If
        Return _Val
    End Function
    Public Shared Function CV_strToDate_ddMMyyHHmm(ByVal Str As String) As String
        Dim _date As DateTime = DateTime.MinValue

        DateTime.TryParse(Str, _date)
        If _date = DateTime.MinValue Then
            Return ""
        Else
            Return _date.ToString("dd/MM/yyyy HH:mm")
        End If
    End Function

    Public Shared Function CV_ObjToDate_dd_MM_yyyy_With_HTMLNull(ByVal ObjDate As Object) As String
        Dim _Val As String = "&nbsp;", _date As DateTime = DateTime.MinValue
        If ObjDate IsNot Nothing Then
            If ObjDate IsNot System.DBNull.Value Then
                _date = DirectCast(ObjDate, DateTime)
                If _date <> DateTime.MinValue Then
                    _Val = _date.ToString("dd/MM/yyyy")
                End If
            End If
        End If
        Return _Val
    End Function
    Public Shared Function CV_ObjToStr_dd_MMM_yyyy_With_HTMLNull(ByVal ObjDate As Object) As String
        Dim _Val As String = "&nbsp;", _date As DateTime = DateTime.MinValue
        If ObjDate IsNot Nothing Then
            If ObjDate IsNot System.DBNull.Value Then
                _date = DirectCast(ObjDate, DateTime)
                If _date <> DateTime.MinValue Then
                    _Val = _date.ToString("dd MMM yyyy")
                End If
            End If
        End If
        Return _Val
    End Function

    Public Shared Function GetTimeMinute(ByVal TimeString As String) As Integer
        Dim output As Integer = 0
        Dim ArrTime As String() = TimeString.Split(":")
        If ArrTime.Length <> 2 Then 'เผื่อ บางคนใช้ . ในการเว้นระหว่าง Hr & Minute
            ArrTime = TimeString.Split(".")
        End If
        Dim Hr As Integer = 0
        Dim Mm As Integer = 0
        If ArrTime.Length = 2 Then
            If Integer.TryParse(ArrTime(0), Hr) And Integer.TryParse(ArrTime(1), Mm) Then
                output = (Hr * 60) + Mm 'เอาชั่วโมงมาทำเป็นนาที แล้วบวกเศษนาทีเข้าไป
            End If
        End If
        Return output
    End Function
    Public Shared Function CV_MinuteToHrs(ByVal ObjMinute As Object, Optional ByVal HasSec As Boolean = True, Optional ByVal ZeroRed As Boolean = False, Optional ByVal NotShowZero As Boolean = False) As String
        Dim Output As String = ""
        Dim MinuteInt As Integer
        Dim MinuteStr As String = CV_ObjToStr(ObjMinute) 'เอา Object ไปทำมาเป็น Str ก่อน
        If MinuteStr <> "" Then
            If Integer.TryParse(MinuteStr, MinuteInt) Then 'เอา str มาทำเป็น Integer 
                Output = (MinuteInt \ 60) & ":" & (MinuteInt Mod 60) 'เอา Integer Minute มาทำเป็น Hrs.
                If ZeroRed = True And MinuteInt = 0 Then 'ถ้าต้องการให้ค่า 0 มีสีแดง
                    Output = "<font color='red' style='font-weight:bold'>0</font>"
                End If
                If NotShowZero = True And MinuteInt = 0 Then
                    Output = ""
                End If
                If HasSec = True Then 'ถ้าต้องการให้ แสดง วินาที ด้วย (Default คือต้องมี)
                    Output &= ":00"
                End If
            End If
        End If
        Return Output
    End Function

#End Region

#Region " Date and Time Output is Date  "
    Public Shared Function CV_ObjToDate_ddMMyy(ByVal ObjDate As Object) As DateTime
        Dim _date As DateTime = DateTime.MinValue
        If ObjDate IsNot Nothing Then
            If ObjDate IsNot System.DBNull.Value Then
                _date = DirectCast(ObjDate, DateTime)
            End If
        End If
        Return _date
    End Function
    Public Shared Function CV_strDBFormatToDate(ByVal strDT As String) As DateTime
        Dim _date As DateTime = DateTime.MinValue
        If strDT <> "" Then
            Dim ArrWithT As String() = strDT.Split("T") 'DBFormat คือ yyyy-MM-ddT00:00:00
            If ArrWithT.Length > 0 Then
                Dim ArrDate As String() = ArrWithT(0).Split("-")
                If ArrDate.Length = 3 Then
                    _date = New Date(ArrDate(0), ArrDate(1), ArrDate(2)) ' yyyy-MM-dd
                End If
            End If
        End If
        Return _date
    End Function
    Public Shared Function CV_StrToDT_Time00(ByVal strDT As String) As DateTime
        If strDT <> "" Then
            Dim ddt As DateTime = DateTime.Parse(strDT & "  00:00:00", en)
            Return ddt
        Else
            Return DateTime.MinValue
        End If
    End Function
    Public Shared Function CV_StrToDT_Time59(ByVal strDT As String) As DateTime
        If strDT <> "" Then
            Dim ddt As DateTime = DateTime.Parse(strDT & "  23:59:59", en)
            Return ddt
        Else
            Return DateTime.MinValue
        End If
    End Function
    Public Shared Function CV_StrToDateAndTime(ByVal strDT As String, ByVal strTime As String) As DateTime
        'Format ที่ส่งมาต้อง  strDT = dd/MM/yyyy , strTime = HH:mm
        Dim Output As DateTime = DateTime.MinValue

        If strDT <> "" And strTime <> "" Then
            Dim ArrDate As String() = strDT.Split("/")
            Dim ArrTime As String() = strTime.Split(":")
            If ArrTime.Length <> 2 Then 'เผื่อ บางคนใช้ . ในการเว้นระหว่าง Hr & Minute
                ArrTime = strTime.Split(".")
            End If
            If ArrDate.Length = 3 And ArrTime.Length = 2 Then
                Output = New DateTime(ArrDate(2).Trim, ArrDate(1).Trim, ArrDate(0).Trim, ArrTime(0).Trim, ArrTime(1).Trim, 0)
            End If
        End If

        Return Output
    End Function
#End Region


#Region " Double"
    Public Shared Function CV_StrToDouble(ByVal _Val As String) As Object
        Dim _Double As Double
        If Double.TryParse(_Val, _Double) Then
            Return _Double
        Else
            Return DBNull.Value
        End If
    End Function
    Public Shared Function CV_ObjToDouble(ByVal _ObjDouble As Object) As Double
        Dim _Double As Double = Nothing
        If _ObjDouble IsNot Nothing Then
            If _ObjDouble IsNot System.DBNull.Value Then
                _Double = _ObjDouble.ToString
            End If
        End If
        Return _Double
    End Function
    Public Shared Function CV_ObjToDouble(ByVal _ObjDouble As Object, ByVal init As Double) As Double
        Dim _Double As Double = init
        If _ObjDouble IsNot Nothing Then
            If _ObjDouble IsNot System.DBNull.Value Then
                _Double = _ObjDouble.ToString
            End If
        End If
        Return _Double
    End Function
    Public Shared Function CV_ObjToDoubleWithFormat(ByVal _ObjDouble As Object, Optional ByVal Format As String = "N2") As String
        '          N:                     1,054.32 
        '          N0:                    1,054 
        '          N1:                    1,054.3 
        '          N2:                    1,054.32 
        '          N3:                    1,054.322 
        Dim _Output As String = ""
        If _ObjDouble IsNot Nothing Then
            If _ObjDouble IsNot System.DBNull.Value Then
                _Output = String.Format("{0:" & Format & "}", _ObjDouble)
            End If
        End If
        Return _Output
    End Function
    Public Shared Function CV_ObjToDoubleWithFormatRedChr(ByVal _ObjDouble As Object, ByVal NotLower As Double, Optional ByVal Format As String = "N2") As String
        '          N:                     1,054.32 
        '          N0:                    1,054 
        '          N1:                    1,054.3 
        '          N2:                    1,054.32 
        '          N3:                    1,054.322 
        Dim _Output As String = ""
        If _ObjDouble IsNot Nothing Then
            If _ObjDouble IsNot System.DBNull.Value Then
                If CDbl(_ObjDouble) < NotLower Then
                    _Output = "<font color='red'>" & String.Format("{0:" & Format & "}", _ObjDouble) & "</font>"
                Else
                    _Output = String.Format("{0:" & Format & "}", _ObjDouble)
                End If
            End If
        End If
        Return _Output
    End Function
    Public Shared Function CV_StrToStrDoubleWithHTMLNull(ByVal _Val As String, ByVal _decimal As Integer) As String
        Dim _Double As Double
        If Double.TryParse(_Val, _Double) Then
            Dim StrDecimal As String = ""
            For i As Integer = 0 To _decimal - 1
                StrDecimal &= "#"
            Next

            Return String.Format("{0:#,###." & StrDecimal & "}", _Double)
        Else
            Return "&nbsp;"
        End If
    End Function
#End Region

#Region " String Split Text "
    Public Shared Function CV_ObjToStr(ByVal Obj As Object) As String
        Dim _Val As String = ""
        If Obj IsNot Nothing Then
            If Obj IsNot System.DBNull.Value Then
                Return Obj.ToString.Trim
            End If
        End If
        Return _Val
    End Function
    Public Shared Function AddDigit(ByVal num As Integer, ByVal digits As Integer) As String
        Dim i As Integer
        Dim Result As String = ""

        For i = 1 To digits - num.ToString().Length
            Result &= "0"
        Next
        Result &= num.ToString()
        Return Result

    End Function


    Public Shared Function StripHTMLTags(ByVal HTMLToStrip As String) As String
        Dim stripped As String
        If HTMLToStrip <> "" Then
            stripped = Regex.Replace(HTMLToStrip, "<(.|\n)+?>", String.Empty)
            Return stripped
        Else
            Return ""
        End If
    End Function


    Public Shared Function SubStringData(ByVal OriginalData As String, ByVal NumCharacter As Integer, Optional ByVal StripTageOrNot As Boolean = False) As String

        If StripTageOrNot = True Then 'ถ้าต้องการเอา Tag HTML ออกก่อนตัดคำ
            OriginalData = StripHTMLTags(OriginalData)
        End If
        If OriginalData.Length > NumCharacter Then
            Return OriginalData.Substring(0, NumCharacter) & "..."
        Else
            Return OriginalData
        End If
    End Function
    Public Shared Function SubStringDataReverse(ByVal OriginalData As String, ByVal NumCharacter As Integer, Optional ByVal StripTageOrNot As Boolean = False) As String

        If StripTageOrNot = True Then 'ถ้าต้องการเอา Tag HTML ออกก่อนตัดคำ
            OriginalData = StripHTMLTags(OriginalData)
        End If
        If OriginalData.Length > NumCharacter Then
            Return OriginalData.Substring((OriginalData.Length - NumCharacter), NumCharacter)
        Else
            Return OriginalData
        End If
    End Function
    Public Shared Function SplitOnlyFName(ByVal Obj As Object) As String
        Dim _Val As String = "&nbsp;"
        If Obj IsNot Nothing Then
            If Obj IsNot System.DBNull.Value Then
                Dim _Split() As String = Obj.ToString.Trim.Split(" ")
                If _Split.Length > 0 Then
                    _Val = _Split(0)
                End If
            End If
        End If
        Return _Val
    End Function
    Public Shared Function FillBraces(ByVal oStr As Object, ByVal Fill As Boolean)
        Dim Output As String = ""
        If oStr IsNot Nothing Then
            If oStr IsNot DBNull.Value Then
                If oStr.ToString <> "" Then
                    If Fill = True Then
                        Output = "{" & oStr.ToString.Replace("{", "").Replace("}", "") & "}" 'เอาปีกกาออก(เผื่อUsers ใส่ปีกกาเอง) แล้วเติมไปใหม่ล้อมรอบข้อความ
                    Else
                        Output = oStr.ToString.Replace("{", "").Replace("}", "") 'เอาปีกกาออก เพื่อแสดงให่ Users เห็น แล้วตอน Save ค่อยใส่ใหม่
                    End If
                End If
            End If
        End If
        Return Output
    End Function
    Public Shared Function PlanActMearsure(ByVal ObjMin As Object, ByVal ObjMax As Object, ByVal StrOutput As String) As String
        Dim _Val As String = StrOutput
        Dim DouMin As Double
        Dim DouMax As Double
        Dim DouOutput As Double
        If ObjMin IsNot Nothing And ObjMax IsNot Nothing And StrOutput <> "" Then
            If ObjMin IsNot System.DBNull.Value And ObjMax IsNot System.DBNull.Value Then
                If Double.TryParse(ObjMin, DouMin) And Double.TryParse(ObjMax, DouMax) And Double.TryParse(StrOutput, DouOutput) Then
                    If DouOutput >= DouMin And DouOutput <= DouMax Then
                        _Val = "<font style='color:#00CC66;font-weight:bold;'>" & StrOutput & "</font>" 'ถ้าอยู่ในช่วง ให้เป้นสีเขียว
                    Else
                        _Val = "<font style='color:#FF0000;font-weight:bold;'>" & StrOutput & "</font>" 'นอกนั้นแดงหมด
                    End If
                End If
            End If
        End If
        Return _Val
    End Function
    Public Shared Function PlanActStatus(ByVal ActStatus As Object, ByVal StrOutput As String) As String
        Dim _Val As String = StrOutput
        Dim IntActStatus As Integer
        If ActStatus IsNot Nothing And StrOutput <> "" Then
            If ActStatus IsNot System.DBNull.Value Then
                If Integer.TryParse(ActStatus, IntActStatus) Then
                    Select Case IntActStatus
                        Case 1
                            _Val = "<font style='color:#00CC66;font-weight:bold;'>" & StrOutput & "</font>"
                        Case 2
                            _Val = "<font style='color:#FF0000;font-weight:bold;'>" & StrOutput & "</font>"
                        Case 3
                            _Val = "<font style='color:#FF9933;font-weight:bold;'>" & StrOutput & "</font>"
                    End Select
                End If
            End If
        End If
        Return _Val
    End Function

    Public Shared Function FindStringInString(ByVal str As String, ByVal lookFor As String) As Boolean
        Dim output As Boolean = False  ' Default คือ คำที่ส่งมา หาไม่เจอ

        If InStr(str, lookFor) <> 0 Then
            output = True
        End If

        Return output

    End Function
    Public Shared Function blankHTML(ByVal v As String) As String
        If v.Trim = "" Then
            Return "&nbsp;"
        Else
            Return v
        End If
    End Function
#End Region

#Region " Boolean "
    Public Shared Function CV_ObjToBoolean(ByVal ObjDate As Object, ByVal DefaultVal As Boolean) As Boolean
        Dim _val As Boolean = DefaultVal
        If ObjDate IsNot Nothing Then
            If ObjDate IsNot System.DBNull.Value Then
                _val = DirectCast(ObjDate, Boolean)
            End If
        End If
        Return _val
    End Function
    Public Shared Function CV_StrToHTMLNull(ByVal _Val As String) As String
        If _Val = "" Then
            Return "&nbsp;"
        Else
            Return _Val.Trim
        End If
    End Function
    Public Shared Function CV_ObjToHTMLNull(ByVal Obj As Object) As String
        Dim _Val As String = "&nbsp;"
        If Obj IsNot Nothing Then
            If Obj IsNot System.DBNull.Value Then
                If Obj.ToString.Trim <> "" Then
                    Return Obj.ToString.Trim
                End If
            End If
        End If
        Return _Val
    End Function


    Public Shared Function SplitOnlyFName(ByVal _Val As String) As String
        If _Val = "" Then
            Return "&nbsp;"
        Else
            Dim _Split() As String = _Val.Trim.Split(" ")
            If _Split.Length > 0 Then
                Return _Split(0)
            Else
                Return "&nbsp;"
            End If

        End If
    End Function

#End Region


    'Public Shared Function CV_ObjToDate_ddMMyy(ByVal ObjDate As Object) As String
    '    Dim _Val As String = "", _date As DateTime = DateTime.MinValue
    '    If ObjDate IsNot Nothing Then
    '        If ObjDate IsNot System.DBNull.Value Then
    '            _date = DirectCast(ObjDate, DateTime)
    '            If _date <> DateTime.MinValue Then
    '                _Val = _date.ToString("ddMMyy")
    '            End If
    '        End If
    '    End If
    '    Return _Val
    'End Function


    Public Shared Function GetColor(ByVal ColorName As String, ByVal IndexForShade As Integer) As Integer
        Dim Output As Integer = RGB(255, 255, 255)
        If ColorName = "Yellow" Then
            Select Case IndexForShade
                Case 1
                    Return RGB(255, 204, 0)
                Case 2
                    Return RGB(255, 255, 0)
                Case 3
                    Return RGB(255, 255, 153)
                Case 4
                    Return RGB(255, 255, 204)
                Case 5
                    Return RGB(255, 204, 153)
                Case 6
                    Return RGB(128, 128, 0)
                Case 7
                    Return RGB(204, 255, 204)
            End Select
        End If

        If ColorName = "Violet" Then
            Select Case IndexForShade
                Case 1
                    Return RGB(102, 0, 102)
                Case 2
                    Return RGB(128, 0, 128)
                Case 3
                    Return RGB(153, 51, 102)
                Case 4
                    Return RGB(255, 0, 255)
                Case 5
                    Return RGB(255, 128, 128)
                Case 6
                    Return RGB(255, 153, 204)
                Case 7
                    Return RGB(204, 153, 255)
                Case 8
                    Return RGB(192, 192, 192)
                Case 9
                    Return RGB(128, 128, 128)
                Case 10
                    Return RGB(255, 153, 0)
            End Select
        End If

        If ColorName = "Green" Then
            Select Case IndexForShade
                Case 1
                    Return RGB(0, 128, 0)
                Case 2
                    Return RGB(0, 255, 0)
                Case 3
                    Return RGB(0, 128, 128)
                Case 4
                    Return RGB(0, 51, 0)
                Case 5
                    Return RGB(51, 153, 102)
                Case 6
                    Return RGB(153, 204, 0)
            End Select
        End If

        If ColorName = "DarkRed" Then
            Select Case IndexForShade
                Case 1
                    Return RGB(128, 0, 0)
                Case 2
                    Return RGB(153, 51, 0)
                Case 3
                    Return RGB(255, 0, 0)
                Case 4
                    Return RGB(255, 0, 255)
                Case 5
                    Return RGB(255, 128, 128)
                Case 6
                    Return RGB(255, 153, 0)
            End Select
        End If

        If ColorName = "Blue" Then
            Select Case IndexForShade
                Case 1
                    Return RGB(0, 0, 255)
                Case 2
                    Return RGB(51, 102, 255)
                Case 3
                    Return RGB(0, 204, 255)
                Case 4
                    Return RGB(0, 102, 204)
                Case 5
                    Return RGB(102, 102, 153)
                Case 6
                    Return RGB(153, 153, 255)
                Case 7
                    Return RGB(153, 204, 255)
                Case 8
                    Return RGB(204, 255, 255)
            End Select
        End If


        If ColorName = "Turquoise" Then
            Select Case IndexForShade
                Case 1
                    Return RGB(0, 128, 128)
                Case 2
                    Return RGB(0, 255, 255)
                Case 3
                    Return RGB(51, 204, 204)
                Case 4
                    Return RGB(51, 153, 102)
                Case 5
                    Return RGB(153, 204, 0)
                Case 6
                    Return RGB(0, 51, 0)
                Case 7
                    Return RGB(0, 204, 255)
                Case 8
                    Return RGB(102, 102, 153)
            End Select
        End If


        Return Output
    End Function

#Region " -------------- Excel ------------------------ "
    'Public Shared Sub FillHrsInCell(ByVal _xlsSheet As Microsoft.Office.Interop.Excel.Worksheet, ByVal _Row As Integer, ByVal _Col As Integer, ByVal _Minutes As Integer)
    '    If _Minutes <> 0 Then
    '        _xlsSheet.Cells(_Row, _Col).NumberFormat = "[h]:mm:ss"
    '        _xlsSheet.Cells(_Row, _Col).Value = (_Minutes \ 60) & ":" & (_Minutes Mod 60) & ":00" 'เอา นาที มาตีเป็น HH.mm (ส่วน ss เป็น 00)
    '    End If
    'End Sub

#End Region


    Public Shared Function AddRow_Datable(ByVal DT As DataTable, ByVal _rows As Integer) As DataTable
        If DT IsNot Nothing Then
            Dim Current_Rows As Integer = DT.Rows.Count
            If Current_Rows < _rows Then
                For i As Integer = 1 To (_rows - Current_Rows)
                    Dim _row As DataRow = DT.NewRow()
                    DT.Rows.Add(_row)
                Next
            End If
        End If
        Return DT
    End Function




    Public Shared Function ExistRowInDataTable(ByVal DT As DataTable, ByVal strFilter As String) As Boolean
        If DT.Rows.Count > 0 Then
            Dim _rows As DataRow()
            _rows = DT.Select(strFilter)
            If _rows.Length <= 0 Then
                Return False
            Else
                Return True
            End If

        End If
    End Function

    Public Shared Sub HideEditButton(ByVal mode As Object, ByVal btEdit As Button)
        If mode IsNot Nothing Then
            Dim _mode As String = HttpContext.Current.Request("mode").ToString.Trim()
            If _mode = "view" Then
                btEdit.Visible = False
            End If
        End If
    End Sub
    Public Shared Function MonthList() As DataTable
        Dim _DTMonth As DataTable = New DataTable
        With _DTMonth
            .Columns.Add(New DataColumn("id", Type.GetType("System.String")))
            .Columns.Add(New DataColumn("m", Type.GetType("System.String")))
            For i As Integer = 1 To 12
                Dim row As DataRow
                row = .NewRow()
                row("id") = i
                row("m") = MonthName(i)
                .Rows.Add(row)
            Next
        End With

        Return _DTMonth

    End Function
    Public Shared Function YearList() As DataTable
        Dim _DTYear As DataTable = New DataTable
        With _DTYear
            .Columns.Add(New DataColumn("id", Type.GetType("System.String")))
            .Columns.Add(New DataColumn("y", Type.GetType("System.String")))
            For i As Integer = 2006 To 2100
                Dim row As DataRow
                row = .NewRow()
                row("id") = i
                row("y") = i
                .Rows.Add(row)
            Next
        End With

        Return _DTYear

    End Function
    Public Shared Function GetThaiMonth(ByVal _M As String) As String
        Dim ArrMonth() As String
        Dim Output As String = ""
        If _M <> "" Then
            ArrMonth = New String() {"ไม่ระบุ", "มกราคม", "กุมภาพันธ์", "มีนาคม", "เมษายน", "พฤษภาคม", "มิถุนายน", "กรกฎาคม", "สิงหาคม", "กันยายน", "ตุลาคม", "พฤศจิกายน", "ธันวาคม"}
            Output = ArrMonth(_M)
        End If
        Return Output

    End Function
    Public Shared Function GetThaiDate(ByVal d As DateTime) As String
        Return d.Day & " " & GetThaiMonth(d.Month) & " " & d.Year + 543
    End Function


    Public Shared Function ExtendedDataTableRow(ByVal dt As DataTable, ByVal addRows As Integer) As DataTable
        For Each _dc As DataColumn In dt.Columns
            _dc.AllowDBNull = True
        Next
        For i As Integer = 1 To addRows
            With dt
                Dim dr As DataRow = .NewRow
                dt.Rows.Add(dr)
            End With
        Next
        Return dt
    End Function

    'Public Shared Sub FillExcelRng(ByVal Rng As Microsoft.Office.Interop.Excel.Range, ByVal BGColorIndex As Integer, ByVal FontColorIndex As Integer, ByVal FontBold As Boolean, ByVal AlignText As Microsoft.Office.Interop.Excel.XlHAlign, ByVal Val As String)
    '    Rng.Interior.ColorIndex = BGColorIndex
    '    Rng.Font.ColorIndex = FontColorIndex
    '    Rng.Font.Bold = FontBold
    '    Rng.HorizontalAlignment = AlignText
    '    Rng.Value = Val
    'End Sub

    Public Shared Function GetWeekOfMonth(ByVal _d As Date) As Integer
        'วันอาทิตย์เป็นวันแรกของ Week
        Dim DayNo As Integer = 0
        Dim DateNo As Integer = 0
        Dim StartingDay As Integer = 0
        Dim PayPerEndDate As Date = Date.Today
        Dim week As Integer = 1
        StartingDay = PayPerEndDate.AddDays(-(PayPerEndDate.Day - 1)).DayOfWeek
        DayNo = PayPerEndDate.DayOfWeek
        DateNo = PayPerEndDate.Day
        week = Fix(DateNo / 7)
        If DateNo Mod 7 > 0 Then
            week += 1
        End If
        If StartingDay > DayNo Then
            week += 1
        End If
        Return week
    End Function




    '*****************---------***********************************************

    Public Enum PR_Mode
        View = 1
        Entry = 2
    End Enum

    Public Enum CompanyName
        PINE = 1
        PINE_Met = 2
        PIM = 3
    End Enum

    Private Shared Function GetCompanyLink(ByVal CompanyID As String) As String
        Select Case CompanyID
            Case "1"
                Return "ppoffice"
            Case "2"
                Return "pmoffice"
            Case "3"
                Return "pimoffice"
            Case Else
                Return ""
        End Select
    End Function

#Region " Request "
    Public Shared Function GetRequestLink(ByVal JobID As String, ByVal JobIDText As String, Optional ByVal DefaultIfNull As String = "") As String
        'Ex. http://pinepacific/aspnet/Schedule/Request/DeliveryJobView.aspx?JobID=157050744
        If JobID = "" Then Return DefaultIfNull
        Dim child_view As String = "index.asp?main=/aspnet/Schedule/Request/DeliveryJobView.aspx?JobID=" & JobID
        Dim _Link As String = "<a href='http://pinepacific/" & child_view & "' target='_blank' style='color:#0066FF;'>" & JobIDText & "</a>"
        Return _Link
    End Function
#End Region


#Region " PR Link & Button "
    Public Shared Function GetPRLink(ByVal CompanyID As String, ByVal PRNo As String, ByVal PRNoText As String) As String
        Dim root As String = GetCompanyLink(CompanyID)
        Dim child_view As String = "index.asp?main=WebPurchaseRequest/PRView.aspx?btMove=Find&cFind=" & PRNo
        Dim PR_View_Link As String = "<a href='http://" & root & "/" & child_view & "' target='_blank' style='color:#0066FF;'>" & PRNoText & "</a>"
        Return PR_View_Link
    End Function
    Public Shared Function GetPRLinkWithColor(ByVal CompanyID As String, ByVal PRNo As String, ByVal PRNoText As String, ByVal PR_Status As String) As String
        Dim root As String = GetCompanyLink(CompanyID)
        Dim child_view As String = "index.asp?main=WebPurchaseRequest/PRView.aspx?btMove=Find&cFind=" & PRNo
        Dim ColorLink As String = ""
        Select Case PR_Status
            Case "1"
                ColorLink = "color:#00CC66;"
            Case "2"
                ColorLink = "color:#CC6600;"
            Case "3"
                ColorLink = "color:#FF0000;"
            Case "4"
                ColorLink = "color:#FFCC00;"
            Case Else
                ColorLink = ""
        End Select
        Dim PR_View_Link As String = "<a href='http://" & root & "/" & child_view & "' target='_blank' style='" & ColorLink & "'>" & PRNoText & "</a>"
        Return PR_View_Link
    End Function
    Public Shared Function GetPRAddLink(ByVal CompanyID As String, ByVal Bt_text As String, ByVal RepairID As String, ByVal ForDiv As String, ByVal _Class As String) As String
        Dim root As String = GetCompanyLink(CompanyID)
        Dim child_entry As String = "index.asp?main=WebPurchaseRequest/PREntry.aspx?repairid=" & RepairID & "&btAction=Repair&ForDiv=" & ForDiv
        Dim ButtonID As String = GetRandomNumber(5, NUMERIC)
        Dim PR_Entry_Link As String = "<input type='button'  name='" & ButtonID & "' id='" & ButtonID & "' value='" & Bt_text & "' onclick=" & Chr(34) & "window.open('http://" & root & "/" & child_entry & "','_blank','','')" & Chr(34) & " class='" & _Class & "' />" '"<a href='http://" & root & "/" & child_entry & "' target='_top' style='color:#666666;'>" & PRNoText & "</a>"
        Return PR_Entry_Link
    End Function
    Public Shared Function GetPRStatus(ByVal PR_Status As String, ByVal PR_Text As String) As String
        'CASE PR.[Status] WHEN 0 THEN 'Waiting' WHEN 1 THEN 'Approved' WHEN 2 THEN 'Need Correct' WHEN 3 THEN 'Deleted' WHEN 4 THEN 'Acknowlege'
        Select Case PR_Status
            Case "1"
                Return "<font color='#00CC66' style='font-weight:bold;'>" & PR_Text & "</font>"
            Case "2"
                Return "<font color='#CC6600' style='font-weight:bold;'>" & PR_Text & "</font>"
            Case "3"
                Return "<font color='#FF0000' style='font-weight:bold;'>" & PR_Text & "</font>"
            Case "4"
                Return "<font color='#FFCC00' style='font-weight:bold;'>" & PR_Text & "</font>"
            Case Else
                Return PR_Text
        End Select
    End Function
#End Region

#Region " PO Link & Button "
    Public Shared Function GetPOLink(ByVal CompanyID As String, ByVal PONo As String, ByVal PONoText As String) As String
        Dim root As String = GetCompanyLink(CompanyID)
        Dim child_view As String = "index.asp?main=WebPurchaseLocal/PurchasingView.aspx?btMove=Find&cFind=" & PONo
        Dim PO_View_Link As String = "<a href='http://" & root & "/" & child_view & "' target='_blank' style='color:#0066FF;'>" & PONoText & "</a>"
        Return PO_View_Link
    End Function
    Public Shared Function GetPOLinkWithColor(ByVal CompanyID As String, ByVal PONo As String, ByVal PONoText As String, ByVal UpdateStock As String) As String
        Dim root As String = GetCompanyLink(CompanyID)
        Dim ColorLink As String = "" ' ถ้า True = UpdateStock แล้ว(สีเขียว) , นอกนั้นยัง (สีเหลือง)
        Select Case UpdateStock.Trim.ToLower
            Case "true"
                ColorLink = "color:#00CC66;"
            Case "false"
                ColorLink = "color:#FFCC00;"
            Case Else
                ColorLink = "color:#FFCC00;"
        End Select
        Dim child_view As String = "index.asp?main=WebPurchaseLocal/PurchasingView.aspx?btMove=Find&cFind=" & PONo
        Dim PO_View_Link As String = "<a href='http://" & root & "/" & child_view & "' target='_blank' style='" & ColorLink & "'>" & PONoText & "</a>"
        Return PO_View_Link
    End Function
#End Region


#Region " Withdraw Link & Button "
    Public Shared Function GetWDAddLink_withPO(ByVal CompanyID As String, ByVal Bt_text As String, ByVal RepairID As String, ByVal PONo As String, ByVal POUpdateStatus As String, ByVal ForDiv As String, ByVal _Class As String) As String
        Dim Entry_Link As String = ""
        If PONo <> "" And POUpdateStatus = "true" Then
            Dim root As String = GetCompanyLink(CompanyID)
            Dim child_entry As String = "index.asp?main=Entry/WithdrawEntry.asp?repairid=" & RepairID & "&ForDiv=" & ForDiv & "&purchaseid=" & PONo & "&btMode=Add"
            Dim ButtonID As String = GetRandomNumber(5, NUMERIC)
            Entry_Link = "<input type='button'  name='" & ButtonID & "' id='" & ButtonID & "' value='" & Bt_text & "' onclick=" & Chr(34) & "window.open('http://" & root & "/" & child_entry & "','_blank','','')" & Chr(34) & " class='" & _Class & "' />"
        End If
        Return Entry_Link
    End Function
    Public Shared Function GetWDAddLink(ByVal CompanyID As String, ByVal Bt_text As String, ByVal RepairID As String, ByVal ForDiv As String, ByVal _Class As String) As String
        Dim Entry_Link As String = ""
        Dim root As String = GetCompanyLink(CompanyID)
        Dim child_entry As String = "index.asp?main=Entry/WithdrawEntry.asp?repairid=" & RepairID & "&ForDiv=" & ForDiv & "&btMode=Add"
        Dim ButtonID As String = GetRandomNumber(5, NUMERIC)
        Entry_Link = "<input type='button'  name='" & ButtonID & "' id='" & ButtonID & "' value='" & Bt_text & "' onclick=" & Chr(34) & "window.open('http://" & root & "/" & child_entry & "','_blank','','')" & Chr(34) & " class='" & _Class & "' />"
        Return Entry_Link
    End Function
    Public Shared Function GetWDMTAddLink(ByVal CompanyID As String, ByVal Bt_text As String, ByVal RepairID As String, ByVal ForDiv As String, ByVal _Class As String) As String
        Dim Entry_Link As String = ""
        Dim root As String = GetCompanyLink(CompanyID)
        Dim child_entry As String = "index.asp?main=maintenance/WithdrawEntry.aspx?repairid=" & RepairID & "&btMode=Add&WDID=0&ForDiv=" & ForDiv
        Dim ButtonID As String = GetRandomNumber(5, NUMERIC)
        Entry_Link = "<input type='button'  name='" & ButtonID & "' id='" & ButtonID & "' value='" & Bt_text & "' onclick=" & Chr(34) & "window.open('http://" & root & "/" & child_entry & "','_blank','','')" & Chr(34) & " class='" & _Class & "' />"
        Return Entry_Link
    End Function
    Public Shared Function GetWDLink(ByVal CompanyID As String, ByVal WDNo As String, ByVal WDNoText As String) As String
        Dim root As String = GetCompanyLink(CompanyID)
        Dim child_view As String = "index.asp?main=Entry/WithdrawView.asp?btMove=Find&cFind=" & WDNo
        If CompanyID = "0" Then
            root = HttpContext.Current.Request.Url.Host
            child_view = "index.asp?main=maintenance/WithdrawView.aspx?cFind=" & WDNo
        End If
        Dim PO_View_Link As String = "<a href='http://" & root & "/" & child_view & "' target='_blank' style='color:#0066FF;'>" & WDNoText & "</a>"
        Return PO_View_Link
    End Function
#End Region

#Region " Repair Link & Button "
    Public Shared Function GetRepairLink(ByVal MT_ID As String, ByVal MT_IDText As String) As String
        Dim child_view As String = "MTByIDView.aspx?mtid=" & MT_ID
        Dim Link As String = "<a href='" & child_view & "' style='color:#03F;text-decoration:underline;'>" & MT_IDText & "</a>"
        Return Link
    End Function
    Public Shared Function GetRepairLink(ByVal MT_ID As String) As String
        Dim Link As String = "http://pimoffice/index.asp?main=Maintenance_mc/MTByIDView.aspx?mtid=" & MT_ID
        Return Link
    End Function
    Public Shared Function GetRepairLinkNewWin(ByVal MT_ID As String, ByVal MT_IDText As String) As String
        Dim ALink As String = ""
        If MT_ID <> "" Then
            Dim Link As String = "http://pimoffice/index.asp?main=Maintenance_mc/MTByIDView.aspx?mtid=" & MT_ID
            ALink = "<a href='" & Link & "' target='_blank' style='color:#03F;text-decoration:underline;'>" & MT_IDText & "</a>"
        End If
        Return ALink
    End Function
    Public Shared Function GetCreateRepair(ByVal McID As String, ByVal CpNo As String, ByVal DisplayText As String, ByVal _Class As String) As String
        Dim Entry_Link As String = ""
        Dim child_entry As String = "MTByID.aspx?mode=add&defaultmcid=" & McID & "&cpno=" & CpNo
        Dim ButtonID As String = GetRandomNumber(5, NUMERIC)
        Entry_Link = "<input type='button'  name='" & ButtonID & "' id='" & ButtonID & "' value='" & DisplayText & "' onclick=" & Chr(34) & "javascript:location.href='" & child_entry & "'" & Chr(34) & " class='" & _Class & "' />"
        Return Entry_Link
    End Function
#End Region

#Region " Machine Link & Button "
    Public Shared Function GetMcLink(ByVal McID As String, ByVal McIDText As String) As String
        Dim child_view As String = "MachineView.aspx?mcid=" & McID
        Dim Link As String = "<a href='" & child_view & "' style='color:#03F;text-decoration:underline;'>" & McIDText & "</a>"
        Return Link
    End Function
    Public Shared Function GetMcLinkNewWin(ByVal McID As String, ByVal McIDText As String) As String
        Dim ALink As String = ""
        If McID <> "" Then
            Dim Link As String = "http://pimoffice/index.asp?main=Maintenance_mc/MachineView.aspx?mcid=" & McID
            ALink = "<a href='" & Link & "' target='_blank' style='color:#03F;text-decoration:underline;'>" & McIDText & "</a>"
        End If
        Return ALink
    End Function
#End Region

#Region " Compare Date & Button "
    Public Shared Function GetCompareDetailButton(ByVal _criteria As String, ByVal _criteriaval As String, ByVal _criteriashow As String, ByVal _MM As String, ByVal _MMShow As String, ByVal _YY As String, ByVal jobType As String) As String
        Dim child_entry As String = ""
        Dim _C As String = "criteria="
        Dim _CVal As String = "criteriaval="
        Dim _CShow As String = "criteriashow="
        Dim _M As String = "month="
        Dim _MShow As String = "monthshow="
        Dim _Y As String = "year="
        Dim _JT As String = "jobtype="

        _C &= _criteria
        _CVal &= _criteriaval
        _CShow &= HttpContext.Current.Server.UrlEncode(_criteriashow)
        _M &= _MM
        _MShow &= _MMShow
        _Y &= _YY
        _JT &= jobType

        child_entry = "ReportCompareDateDetail.aspx?"
        child_entry &= _C
        child_entry &= "&" & _CVal
        child_entry &= "&" & _CShow
        child_entry &= "&" & _M
        child_entry &= "&" & _MShow
        child_entry &= "&" & _Y
        child_entry &= "&" & _JT
        Dim ButtonID As String = GetRandomNumber(5, NUMERIC)
        Dim Entry_Link As String = "<input type='button'  name='" & ButtonID & "' id='" & ButtonID & "' value='Detail' onclick=" & Chr(34) & "javascript:location.href='" & child_entry & "'" & Chr(34) & " class='ACTION_BUTTON_SMALL' />"
        Return Entry_Link
    End Function
#End Region

#Region " Remain Days of Date Change Spare Part "
    Public Shared Function GetHighlightRemain(ByVal _Days As String) As String
        'CASE PR.[Status] WHEN 0 THEN 'Waiting' WHEN 1 THEN 'Approved' WHEN 2 THEN 'Need Correct' WHEN 3 THEN 'Deleted' WHEN 4 THEN 'Acknowlege'
        If _Days = "" Then
            Return ""
        End If

        Dim IntDays As Integer
        Dim Output As String = ""
        '_Days คือผลจากการ Diff Date ของวันปัจจจุบันกับวันที่ต้องการเปลี่ยนอ่ะไหล่ 0 = วันเดียวกัน ,   > 0  ใกล้ถึงวันครบกำหนดเปลี่ยนอะไหล่ , < 0 เลยกำหนดเปลี่ยนแล้ว
        If Integer.TryParse(_Days, IntDays) Then
            Select Case IntDays
                Case 0
                    Output = "<font color='#FFCC00' style='font-weight:bold;'>" & "Today" & "</font>"
                Case Is > 0
                    Output = "<font color='#00CC66' style='font-weight:bold;'>" & IntDays & "</font>"
                Case Is < 0
                    Output = "<font color='#FF0000' style='font-weight:bold;'>" & Math.Abs(IntDays) & "</font>"
                Case Else
                    Output = ""
            End Select
        End If

        Return Output

    End Function
#End Region

#Region "Post Param To MT Page "
    Public Shared Function GetPostToMT(ByVal ProductionNo As String, ByVal ProductionID As String, ByVal ProductionItem As String, ByVal _Text As String, ByVal _Class As String) As String
        Dim Entry_Link As String = ""
        Dim child_entry As String = "MTByID.aspx?no=" & ProductionNo & "&id=" & ProductionID & "&item=" & ProductionItem
        Dim ButtonID As String = GetRandomNumber(5, NUMERIC)
        Entry_Link = "<input type='button'  name='" & ButtonID & "' id='" & ButtonID & "' value='" & _Text & "' onclick=" & Chr(34) & "window.open('" & child_entry & "','_blank','','')" & Chr(34) & " class='" & _Class & "' />"
        Return Entry_Link
    End Function
#End Region

    '******************** GEN Unique Number *******************************************
    Public Const ALPHA As String = "ABCDEFGHIJKLMNOPQRSTUVWXYZ"
    Public Const NUMERIC As String = "0123456789"
    Public Const ALPHA_NUMERIC As String = ALPHA + NUMERIC
    '//
    '//  Creates a random password
    '//    
    'public static string GetRandomNumber(int length, string characterSet)    
    '{    
    'string randomData = "";    
    'int position = 0;    
    'byte[] data = new byte[length];    
    'int characterSetLength = characterSet.Length;    
    'System.Security.Cryptography.RandomNumberGenerator random = System.Security.Cryptography.RandomNumberGenerator.Create();    
    'random.GetBytes(data);    
    'for (int index = 0; (index < length); index++)    
    '{    
    'position = data[index];    
    'position = (position % characterSetLength);    
    'randomData = (randomData + characterSet.Substring(position, 1));    
    '}    
    'return randomData;    
    '}    
    Public Shared Function GetRandomNumber(ByVal _length As Integer, ByVal characterSet As String) As String
        Dim randomData As String = ""
        Dim position As Integer = 0
        Dim data(_length) As Byte '= New Byte() {}
        Dim characterSetLength As Integer = characterSet.Length
        Dim random As System.Security.Cryptography.RandomNumberGenerator = System.Security.Cryptography.RandomNumberGenerator.Create()
        random.GetBytes(data)
        For index As Integer = 0 To _length - 1
            position = data(index)
            position = (position Mod characterSetLength)
            randomData = (randomData + characterSet.Substring(position, 1))
        Next
        Return randomData
    End Function

    Public Shared Function getJobTypeVal(ByVal JobText As String) As String
        Select Case JobText.ToLower
            Case "all"
                Return ""
            Case "repair"
                Return "1,2,3"
            Case "build"
                Return "4"
            Case Else
                Return ""
        End Select
    End Function

    '**********************************************************************************

    Public Shared Function Prefix() As String
        Return ConfigurationManager.AppSettings("PrefixID").ToString.Trim
    End Function
    '*************************************************************************************
    Public Shared Function GenNCRLink(ByVal _NCRNo As String) As String
        Dim BtPurchase As String = " <a href='/index.asp?main=/WebNCR/NCRView.aspx?btMove=Find&cFind=" & _NCRNo & "' target='_top' style='color:#666666;'>" & _NCRNo & "</a>"
        Return BtPurchase
    End Function
    Public Shared Function GenSupplierLink(ByVal _SupplierID As String, ByVal SupplierName As String, Optional ByVal TargetBlank As Boolean = False) As String
        Dim BtPurchase As String = " <a href='/index.asp?main=/Entry/SupplierView.asp?btMove=Find&cFind=" & _SupplierID & "' "
        BtPurchase &= IIf(TargetBlank = True, " target='_blank' ", " target='_top' ")
        BtPurchase &= " style='color:#666666;'>" & SupplierName & "</a>" 'ของจริง
        'Dim BtPurchase As String = " <a href='http://localhost/pinepacific/index.asp?main=/pinepacific/Entry/SupplierView.asp?btMove=Find&cFind=" & _SupplierID & "' target='_top' style='color:#666666;'>" & SupplierName & "</a>"  ' ตัว test
        Return BtPurchase
    End Function
    Public Shared Function GenProductLink(ByVal _ProductID As String, ByVal ProductName As String, ByVal _Class As String) As String
        Dim _Link As String = " <a href='/index.asp?main=/WebPurchaseLocal/Products/ProductView.aspx?productid=" & _ProductID & "' target='_top' " & " class='" & _Class & "' >" & ProductName & "</a>" 'ของจริง
        ' Dim BtPurchase As String = " <a href='http://localhost/pinepacific/index.asp?main=/pinepacific/Entry/ProductView.asp?btMove=Find&cFind=" & _ProductID & "' target='_top' style='color:#666666;'>" & ProductName & "</a>" ' ตัว test
        Return _Link
    End Function
    Public Shared Function GenLotView(ByVal _LotID As String, ByVal LotDisplay As String) As String
        Dim BtLotView As String = " <a href='/index.asp?main=/Entry/LotView.asp?btMove=Find&cFind=" & _LotID & "' target='_top' style='color:#666666;'>" & LotDisplay & "</a>" 'ของจริง
        'Dim BtLotView As String = " <a href='http://localhost/pinepacific/index.asp?main=/pinepacific/Entry/LotView.asp?btMove=Find&cFind=" & _LotID & "' target='_top' style='color:#666666;'>" & LotDisplay & "</a>" '  ตัว test
        Return BtLotView
    End Function
    Public Shared Function GenRepackIDLink(ByVal RP_ID As String) As String
        If RP_ID = "" Then
            Return ""
        End If
        Dim BtRepackID As String = " <a href='RepackEntryView.aspx?rp_id=" & RP_ID & "' target='_top' style='color:#666666;'>" & Prefix() & RP_ID & "</a>" 'ของจริง
        Return BtRepackID
    End Function





    '*************************************** สำหรับการ Upload File **********************************************
    Public Shared DriveP As String = "\\pine\DataP\OfficeMaterial"
    Public Shared URL_Doc As String = "http://pinepacific/OfficeMaterial"
    Public Shared Function DriveP_TO_Http_PINE(ByVal Val As String, ByVal DefaultImg As Boolean) As String
        Dim OutPut As String = ""
        If DefaultImg = True Then
            OutPut = "../image/Pic/undercon.gif"
        End If
        If Val.Length > 3 Then
            Dim Http_PINE As String = "http://pinepacific/"
            Dim Drive As String = Val.Substring(0, 3).ToLower
            If Drive = "p:\" Then
                OutPut = Http_PINE & Val.Substring(3, Val.Length - 3)
            End If
        End If
        Return OutPut
    End Function

    Public Shared Function Http_PINE_TO_DriveP(ByVal Val As String, ByVal DefaultImg As Boolean) As String
        Dim OutPut As String = ""
        If DefaultImg = True Then
            OutPut = "../image/Pic/undercon.gif"
        End If
        If Val.Length >= URL_Doc.Length Then
            OutPut = Val.Replace(URL_Doc, DriveP)
            OutPut = Slash_TO_BackSlash(OutPut)
            'Dim Http_PINE As String = "http://pinepacific/"
            'Dim Drive As String = Val.Substring(0, 3).ToLower
            'If Drive = "p:\" Then
            '    OutPut = Http_PINE & Val.Substring(3, Val.Length - 3)
            'End If
        End If
        Return OutPut
    End Function

    Public Shared Function BackSlash_TO_Slash(ByVal Val As String) As String
        If Val.Length > 0 Then
            Val = Val.Replace("\", "/")
        End If
        Return Val
    End Function

    Public Shared Function Slash_TO_BackSlash(ByVal Val As String) As String
        If Val.Length > 0 Then
            Val = Val.Replace("/", "\")
        End If
        Return Val
    End Function

    Public Shared Sub CreateDirectory(ByVal ProductID As String)
        'If (Not System.IO.Directory.Exists(YourPath)) Then
        '    System.IO.Directory.CreateDirectory(YourPath)

        'Defult ว่ายังไม่มี Folder ไว้ก่อน
        Dim Path As String = DriveP & "\" & ProductID
        If Not System.IO.Directory.Exists(Path) Then
            System.IO.Directory.CreateDirectory(Path)
        End If

    End Sub

    Public Shared Function SaveFile(ByVal FileUploadControl As FileUpload, ByVal ProductID As String) As String
        Dim URLForSave As String = ""
        Dim FileName As String = FileUploadControl.FileName
        If FileName <> "" Then
            Dim Path As String = DriveP & "\" & ProductID & "\" & FileName
            FileUploadControl.SaveAs(Path)
            URLForSave = URL_Doc & "/" & ProductID & "/" & FileName
        End If
        Return URLForSave
    End Function

    Public Shared Function GetCompanyName(ByVal CompanyName As String) As String
        Dim str As String = String.Empty
        Select Case CompanyName.Trim
            Case "PIM"
                str = "PIM"
            Case "PM"
                str = "Pine Metalloid"
            Case "PP"
                str = "Pine Pacific"
        End Select
        Return str
    End Function
    Public Shared Function GetCompanyName() As String
        Dim str As String = String.Empty
        Select Case DBConnection.poCompany.Trim
            Case "PIM"
                str = "PIM"
            Case "PM"
                str = "Pine Metalloid"
            Case "PP"
                str = "Pine Pacific"
        End Select
        Return str
    End Function
    Public Shared Function getRootURL() As String
        Dim str As String = String.Empty
        Select Case DBConnection.poCompany.Trim
            Case "PS"
                str = "pinepacific"
            Case "PP"
                str = "pinepacific"
            Case "PIM"
                str = "pim"
            Case "PM"
                str = "pinemetalloid"
        End Select
        Return str
    End Function
End Class
