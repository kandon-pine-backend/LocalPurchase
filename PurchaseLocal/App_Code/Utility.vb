Option Strict On
Option Explicit On

Imports System.Data
Imports System.Text.RegularExpressions
Imports System.Xml
Imports System.Collections.Generic
Imports System.IO

Public Class Utility
    'GetLastDayOfMonth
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
End Class
