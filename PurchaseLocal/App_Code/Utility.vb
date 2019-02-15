Imports System.Data
Imports System.Text.RegularExpressions
Imports System.Xml
Imports System.Collections.Generic
Imports System.IO
Imports System.Globalization
Imports System
Public Class Utility
    'GetLastDayOfMonth
    Private Shared culEN As New System.Globalization.CultureInfo("en-US")
    Private Shared culTH As New System.Globalization.CultureInfo("th-TH")
    Public Shared ReadOnly Property CultureEn() As CultureInfo
        Get
            Return culEN
        End Get
    End Property

    Public Shared ReadOnly Property CultureTh() As CultureInfo
        Get
            Return culTH
        End Get
    End Property
    Public Shared Function GetLastDayOfMonth(ByVal CurrentDate As DateTime) As DateTime
        With CurrentDate
            Return (New DateTime(.Year, .Month, Date.DaysInMonth(.Year, .Month)))
        End With
    End Function

    'GetFirstDayOfMonth
    Public Shared Function GetFirstDayOfMonth(ByVal CurrentDate As DateTime) As DateTime
        Return (New DateTime(CurrentDate.Year, CurrentDate.Month, 1))
    End Function

    'StripHTMLTags
    Public Shared Function StripHTMLTags(ByVal HTMLToStrip As String) As String
        Dim stripped As String
        If HTMLToStrip <> String.Empty Then
            stripped = Regex.Replace(HTMLToStrip, "<(.|\n)+?>", String.Empty)
            Return stripped
        Else
            Return String.Empty
        End If
    End Function

    'Function Distinct DataTable
    Public Shared Function SelectDistinct(ByVal dt As DataTable, ByVal keyfield As String) As DataTable
        Dim newTable As DataTable = dt.Clone()
        Dim list As New ArrayList()
        If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
            For Each r As DataRow In dt.Rows
                If list.Count > 0 AndAlso Not list.Contains(r(keyfield)) Then
                    newTable.ImportRow(r)
                    list.Add(r(keyfield))
                ElseIf list.Count = 0 Then
                    newTable.ImportRow(r)
                    list.Add(r(keyfield))
                End If
            Next
        Else
            newTable = dt.Clone()
        End If
        Return newTable
    End Function

    'Function join datatable
    Public Shared Function JoinMethod(ByVal LeftTable As DataTable, ByVal RightTable As DataTable, ByVal LeftPrimaryColumn As String, ByVal RightPrimaryColumn As String) As DataTable
        'first create the datatable columns 
        Dim mydataSet As New DataSet()
        mydataSet.Tables.Add("  ")
        Dim myDataTable As DataTable = mydataSet.Tables(0)

        'add left table columns 
        Dim dcLeftTableColumns As DataColumn() = New DataColumn(LeftTable.Columns.Count - 1) {}
        LeftTable.Columns.CopyTo(dcLeftTableColumns, 0)

        For Each LeftTableColumn As DataColumn In dcLeftTableColumns
            If Not myDataTable.Columns.Contains(LeftTableColumn.ToString()) Then
                myDataTable.Columns.Add(LeftTableColumn.ToString())
            End If
        Next

        'now add right table columns 
        Dim dcRightTableColumns As DataColumn() = New DataColumn(RightTable.Columns.Count - 1) {}
        RightTable.Columns.CopyTo(dcRightTableColumns, 0)

        For Each RightTableColumn As DataColumn In dcRightTableColumns
            If Not myDataTable.Columns.Contains(RightTableColumn.ToString()) Then
                If RightTableColumn.ToString() <> RightPrimaryColumn Then
                    myDataTable.Columns.Add(RightTableColumn.ToString())
                End If
            End If
        Next

        'add left-table data to mytable 
        For Each LeftTableDataRows As DataRow In LeftTable.Rows
            myDataTable.ImportRow(LeftTableDataRows)
        Next

        Dim var As New ArrayList()
        'this variable holds the id's which have joined 
        Dim LeftTableIDs As New ArrayList()
        LeftTableIDs = DataSetToArrayList(0, LeftTable)

        'import righttable which having not equal Id's with lefttable 
        For Each rightTableDataRows As DataRow In RightTable.Rows
            If LeftTableIDs.Contains(rightTableDataRows(0)) Then
                Dim wherecondition As String = "[" + myDataTable.Columns(LeftPrimaryColumn).ColumnName & "]='" & rightTableDataRows(RightPrimaryColumn).ToString() & "'"
                Dim dr As DataRow() = myDataTable.[Select](wherecondition)
                Dim iIndex As Integer = myDataTable.Rows.IndexOf(dr(0))

                For Each dc As DataColumn In RightTable.Columns
                    If dc.Ordinal <> 0 Then
                        myDataTable.Rows(iIndex)(dc.ColumnName.ToString().Trim()) = rightTableDataRows(dc.ColumnName.ToString().Trim()).ToString()
                    End If
                Next
            Else
                Dim count As Integer = myDataTable.Rows.Count
                Dim row As DataRow = myDataTable.NewRow()
                row(0) = rightTableDataRows(0).ToString()
                myDataTable.Rows.Add(row)
                For Each dc As DataColumn In RightTable.Columns
                    If dc.Ordinal <> 0 Then
                        myDataTable.Rows(count)(dc.ColumnName.ToString().Trim()) = rightTableDataRows(dc.ColumnName.ToString().Trim()).ToString()
                    End If
                Next
            End If
        Next

        Return myDataTable
    End Function

    Private Shared Function DataSetToArrayList(ByVal ColumnIndex As Integer, ByVal dataTable As DataTable) As ArrayList
        Dim output As New ArrayList()
        For Each row As DataRow In dataTable.Rows
            output.Add(row(ColumnIndex))
        Next
        Return output
    End Function

    'Function GetData From xml File
    Public Shared Function GetListXML(ByVal elementNode As String) As Dictionary(Of Integer, String)
        Try
            Dim result As New Dictionary(Of Integer, String)
            Dim xml As New XmlDocument()
            'xml.Load("D:\project\PurchaseOrder\WebPurchaseOrder\xml\BasicInformation.xml")
            xml.Load(DBConnection.xmlFile)
            Dim m_nodelist As XmlNodeList = xml.SelectNodes("Element/" & elementNode)
            For Each node As XmlNode In m_nodelist
                result.Add(CInt(node.ChildNodes.Item(0).InnerText), node.ChildNodes.Item(1).InnerText)
            Next
            Return result
        Catch ex As Exception
            Throw ex
        End Try
    End Function

    Public Shared Function GetListXMLS(ByVal elementNode As String) As Dictionary(Of String, Integer)
        Try
            Dim result As New Dictionary(Of String, Integer)
            Dim xml As New XmlDocument()
            xml.Load(DBConnection.xmlFile)

            Dim m_nodelist As XmlNodeList = xml.SelectNodes("Element/" & elementNode)
            For Each node As XmlNode In m_nodelist
                result.Add(node.ChildNodes.Item(1).InnerText, CInt(node.ChildNodes.Item(0).InnerText))
            Next
            Return result
        Catch ex As Exception
            Throw ex
        End Try
    End Function

    Public Shared Function GetCategoryXMLS(ByVal elementNode As String) As Dictionary(Of String, String)
        Try
            Dim result As New Dictionary(Of String, String)
            Dim xml As New XmlDocument()
            xml.Load(DBConnection.xmlFile)

            Dim m_nodelist As XmlNodeList = xml.SelectNodes("Element/" & elementNode)
            For Each node As XmlNode In m_nodelist
                result.Add(node.ChildNodes.Item(1).InnerText, node.ChildNodes.Item(0).InnerText)
            Next
            Return result
        Catch ex As Exception
            Throw ex
        End Try
    End Function

    Public Shared Function LineFeed(ByVal ctrl As TextBox) As String
        Try
            Dim reuslt As String = String.Empty
            If Not String.IsNullOrEmpty(ctrl.Text.Trim) Then reuslt = Replace(ctrl.Text, Chr(13) & Chr(10), "<br>")
            Return reuslt
        Catch ex As Exception
            Throw ex
        End Try
    End Function

    Public Shared Function DeFeed(ByVal comment As String) As String
        Dim reuslt As String = String.Empty
        If Not String.IsNullOrEmpty(comment.Trim) Then
            reuslt = Replace(comment, Chr(13) & Chr(10), "")
            reuslt = Replace(comment, "<br>", Chr(13) & Chr(10))
            reuslt = Replace(reuslt, "<br/>", Chr(13) & Chr(10))
            reuslt = Replace(reuslt, "<BR>", Chr(13) & Chr(10))
            reuslt = Replace(reuslt, "<B>", Chr(13) & Chr(10))
            reuslt = Replace(reuslt, "<b>", Chr(13) & Chr(10))
        End If
        Return reuslt
    End Function

    '-- แปลงวันที่ให้อยู่ในรูป d MMM yyyy
    Public Shared Function FMDate(ByVal dDate As Date, Optional ByVal culture As CultureInfo = Nothing) As String
        If IsDBNull(dDate) Or dDate = Nothing Then
            Return ""
        Else
            Dim cul As CultureInfo
            If culture Is Nothing Then
                cul = culEN
            Else
                cul = culture
            End If
            Return dDate.ToString("d MMM yyyy", cul)
        End If
    End Function
    Public Shared Function FDate(ByVal strDate As Object) As String
        Dim result As String = String.Empty
        If strDate IsNot DBNull.Value AndAlso Not String.IsNullOrEmpty(strDate.ToString) Then
            result = CDate(strDate).ToString("dd MMM yyyy")
        End If
        Return result
    End Function
    Public Shared Function PureName(ByVal varTemp As String) As String
        Try
            Dim Name As String = String.Empty
            If String.IsNullOrEmpty(varTemp) Then
                Name = ""
            ElseIf InStr(varTemp, " ") < 0 Then
                Name = varTemp
            Else
                Name = Left(varTemp, InStr(varTemp, " "))
            End If
            Return Name
        Catch ex As Exception
            Throw ex
        End Try
    End Function

    Public Shared Function CFormatNumber(ByVal obj As Object) As String
        Dim result As String = String.Empty
        If obj IsNot DBNull.Value Then
            Dim n As Integer = 2
            'Dim spliter As String() = obj.ToString.Split(CChar("."))
            'If spliter.Length > 1 Then
            '    n = 0
            '    Dim dec As Double = CDbl(spliter(1))
            '    Dim digit As Integer = spliter(1).Length - 1
            '    For i As Integer = digit To 0 Step -1
            '        If CDbl(dec.ToString.Substring(i, 1)) > 0 Then
            '            n += 1
            '        End If
            '    Next
            '    If n < 2 Then n = 2
            'End If
            result = FormatNumber(obj, n)
        End If
        Return result
    End Function

    Public Shared Function ConvertNumberObject(ByVal obj As Object) As Double
        If (obj Is DBNull.Value Or obj Is Nothing) OrElse obj.ToString = "" Then
            Return 0
        Else
            Return CDbl(obj)
        End If
    End Function

    Public Shared Function Divide(ByVal Summary As Double, ByVal Division As Double) As Double
        If Division = 0 Then
            Return 0
        Else
            Return Summary / Division
        End If
    End Function

    Public Shared Function getValInColumn(ByVal ColName As String, ByVal dr As DataRow) As String
        Dim output As String = ""
        If dr.Table.Columns.Contains(ColName) Then
            output = dr(ColName).ToString
        End If
        Return output
    End Function
    Public Shared Function Devide(ByVal number As Single, ByVal devider As Single) As Single
        If devider = 0 Then
            Return 0
        Else
            Return number / devider
        End If
    End Function

#Region "STRING TO ..."

    Public Shared Function StringToDouble(ByVal value As String) As Double
        If value Is Nothing Or value = "" Then
            Return 0
        Else
            Dim nAmt As Double
            If Double.TryParse(value, nAmt) Then
                Return nAmt
            Else
                Return 0
            End If
        End If
    End Function

    Public Shared Function StringToDate(ByVal value As String) As Date
        Dim d As Date
        If Date.TryParse(value, culEN, Globalization.DateTimeStyles.None, d) Then
            Return d
        ElseIf Date.TryParse(value, culTH, Globalization.DateTimeStyles.None, d) Then
            Return d
        Else
            Return Nothing
        End If
    End Function

    Public Shared Function StringToTime(ByVal value As String) As Date
        value = value.Replace(".", ":")
        Dim d As Date
        If Date.TryParse(value, culEN, Globalization.DateTimeStyles.None, d) Then
            Return Date.MinValue.AddTicks(d.TimeOfDay.Ticks)
        Else
            Return Nothing
        End If
    End Function

    Public Shared Function StringToInt(ByVal val As String) As Integer
        If val = String.Empty Then
            Return 0
        Else
            Dim n As Integer
            If Integer.TryParse(val, n) Then
                Return n
            Else
                Return 0
            End If
        End If
    End Function

    Public Shared Function StringToLong(ByVal val As String) As Long
        If val = String.Empty Then
            Return 0
        Else
            Dim n As Long
            If Long.TryParse(val, n) Then
                Return n
            Else
                Return 0
            End If
        End If
    End Function

    Public Shared Function StringToBoolean(ByVal val As String) As Boolean
        If val = String.Empty Then
            Return False
        ElseIf val.ToUpper = "TRUE" Or val.ToUpper = "YES" Then
            Return True
        ElseIf val.ToUpper = "FALSE" Or val.ToUpper = "NO" Then
            Return False
        ElseIf IsNumeric(val) Then
            If CInt(val) = 0 Then
                Return False
            Else
                Return True
            End If
        Else
            Return False
        End If
    End Function

#End Region

#Region "NULL TO ..."

    Public Shared Function NullToString(ByVal value) As String
        If IsDBNull(value) Then
            Return ""
        ElseIf value Is Nothing Or value = Nothing Then
            Return ""
        ElseIf (TypeOf value Is String Or TypeOf value Is Char) AndAlso value = Chr(0) Then
            Return ""
        Else
            Return value.ToString()
        End If
    End Function

    Public Shared Function NullToInteger(ByVal value) As Integer
        If IsDBNull(value) Then
            Return 0
        Else
            Return value
        End If
    End Function

    Public Shared Function NullToDouble(ByVal value) As Double
        If IsDBNull(value) Then
            Return 0
        Else
            Return value
        End If
    End Function

    Public Shared Function NullToSingle(ByVal value) As Single
        If IsDBNull(value) Then
            Return 0
        Else
            Return value
        End If
    End Function

    Public Shared Function NullToDateTime(ByVal value) As DateTime
        If IsDBNull(value) Then
            Return Nothing
        Else
            Return value
        End If
    End Function

    Public Shared Function NullToBoolean(ByVal value) As Boolean
        If IsDBNull(value) Then
            Return False
        Else
            Return value
        End If
    End Function

    Public Shared Function NullToTriState(ByVal value) As TriState
        If IsDBNull(value) Then
            Return TriState.UseDefault
        ElseIf value Then
            Return TriState.True
        Else
            Return TriState.False
        End If
    End Function

    'Public Shared Function NullToObject(ByVal value) As Object
    '    If IsDBNull(value) Then
    '        Return Nothing
    '    Else
    '        Return value
    '    End If
    'End Function

    Public Shared Function NullToObject(ByVal row As DataRow, ByVal columnName As String) As Object
        'Dim col As DataColumn = row.Table.Columns(columnName)
        'Select Case col.DataType.Name
        '    Case "String"
        '        Return NullToString(row(columnName))
        '    Case "Interger"
        '        Return NullToInteger(row(columnName))
        '    Case "Double"
        '        Return NullToDouble(row(columnName))
        '    Case Else
        '        Return NullToObject(row(columnName))
        'End Select
        Return NullToObject(row.Table.Columns(columnName).DataType.Name, row(columnName))
    End Function

    Public Shared Function NullToObject(ByVal row As DataRowView, ByVal columnName As String) As Object
        Return NullToObject(row.DataView.Table.Columns(columnName).DataType.Name, row(columnName))
    End Function

    Public Shared Function NullToObject(ByVal typeName As String, ByVal value As Object) As Object

        Select Case typeName
            Case "String", "Char"
                Return NullToString(value)
            Case "Interger", "Int16", "Int32", "Int64"
                Return NullToInteger(value)
            Case "Double"
                Return NullToDouble(value)
            Case Else
                'Return NullToObject(row(columnName))
                Return value
        End Select
    End Function

#End Region
    '-- แปลงตัวเลขใหนอยู่ในรูป #,##0.00 (กำหนดตำแหน่งทศนิยมได้)
    Public Shared Function FNumber(ByVal value As Double, Optional ByVal digit As Integer = 2, Optional ByVal isHideZeroDecimal As Boolean = False, Optional ByVal zerotext As String = "#.##") As String
        If value = 0 AndAlso zerotext <> "#.##" Then
            Return zerotext
        Else
            Dim sFormat As String = "#,##0"
            If digit > 0 Then
                sFormat &= "."
                sFormat = sFormat.PadRight(6 + digit, "0")
            End If
            If isHideZeroDecimal Then
                Dim sDot As String = "."
                sDot = sDot.PadRight(digit + 1, "0")
                Return value.ToString(sFormat).Replace(sDot, "")
            Else
                Return value.ToString(sFormat)
            End If
        End If
    End Function
End Class
