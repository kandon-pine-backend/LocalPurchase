Imports PurchaseLocalStock
Imports PurchaseLocalData
Imports System.Drawing
Imports System.Net.Sockets

Public Class PurchasingReceivePrintSticker
    Inherits System.Web.UI.Page
    Dim CompanyID As Integer = 0
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            GetParameter()
            BindData()
        End If
    End Sub
    Public Sub GetParameter()
        CompanyID = DBConnection.GetCompanyID(DBConnection.poCompany)
        Try
            If Request("cFind") IsNot Nothing Then hidPOID.Value = Request("cFind") Else hidPOID.Value = 0
            If Request("RID") IsNot Nothing Then
                hidRID.Value = Request("RID")
            Else
                hidRID.Value = -1 'clsPurchaseLocal.GetMaxRevisionID(hidPOID.Value) - 1
            End If
            If Request("ReceiveID") IsNot Nothing Then hidReceiveID.Value = Request("ReceiveID") Else hidReceiveID.Value = "0"
            If Request("btMode") IsNot Nothing Then hidMode.Value = Request("btMode") Else hidMode.Value = String.Empty
        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    Public Sub BindData()

        Dim oDP As New clsPurchaseLocal(DBConnection.connection)
        Dim dt As DataTable = oDP.GetDetailedPurchasingByReceiveID(hidReceiveID.Value)
        rptReceive.DataSource = dt
        rptReceive.DataBind()
    End Sub

    Private Sub btBack_Click(sender As Object, e As EventArgs) Handles btBack.Click
        Response.Redirect("PurchasingReceiveView.aspx?cFind=" & hidPOID.Value & "&RID" & hidRID.Value)
    End Sub

    Protected Sub btPrint_Click(sender As Object, e As EventArgs) Handles btPrint.Click
        PrintSticker(GetDataFromUI())
    End Sub
#Region " Get Data From UI "
    Private Function GetDataFromUI() As List(Of PrintStcikerClass)
        Dim _HProductName As HiddenField
        Dim _HLotSupplier As HiddenField
        Dim _HBarcodeCode As HiddenField
        Dim _hidNo As HiddenField
        Dim _txtSticker As TextBox
        Dim NumberOfPrint As Integer = 0
        Dim listOf As New List(Of PrintStcikerClass)
        For Each it As RepeaterItem In rptReceive.Items
            _HProductName = it.FindControl("HProductName")
            _HLotSupplier = it.FindControl("HLotSupplier")
            _HBarcodeCode = it.FindControl("HBarcodeCode") ' Format : ProductID CompanyID LotID
            _hidNo = it.FindControl("hidNo") 'No in PODetail
            _txtSticker = it.FindControl("txtSticker")
            NumberOfPrint = 0
            If _txtSticker.Text.Trim <> "" AndAlso _HBarcodeCode.Value.Trim <> "" AndAlso Integer.TryParse(_txtSticker.Text.Trim, NumberOfPrint) Then
                If NumberOfPrint > 0 Then
                    For i As Integer = 0 To NumberOfPrint - 1
                        Dim obj As New PrintStcikerClass
                        obj.ProductName = _HProductName.Value.Trim
                        obj.LotSupplier = _HLotSupplier.Value.Trim
                        obj.Barcode = _HBarcodeCode.Value.Trim
                        listOf.Add(obj)
                    Next
                End If
            End If
        Next
        Return listOf
    End Function
    Private Sub PrintSticker(listOf As List(Of PrintStcikerClass))
        '^XA
        '^XFE:PINEPROD.ZPL^ FS
        '^FN1^FD123456789012345678901234567890123456^FS
        '^FN2^FD123456789012345678901234567890123456^FS
        '^FN3^FDLot Sup.: 63-02-07-0012^FS
        '^FN4^FD2345678910 5 2345678910^FS
        '^FN5^FDMA,1234567890 5 1234567890^FS
        '^XZ
        ' Printer IP Address and communication port
        Dim ipAddress As String = "172.16.50.60" '// ZPL Command(s) ดู Page : 116
        Dim port As Integer = 9100
        'Dim mydata As String = txtMyData.Text.Trim()
        Dim ZPLString As String = ""
        'ZPLString = "^XA
        '            ^XFE:PINEPROD.ZPL^FS
        '            ^FN1^FD{0}^FS
        '            ^FN2^FD{1}^FS
        '            ^FN3^FDLot Sup.: {2}^FS
        '            ^FN4^FD{3}^FS
        '            ^FN5^FDMA,{4}^FS
        '            ^XZ"
        '123456789012345678901234567890123456

        Dim arialBold As New Font("Angsana UPC", 14.0F)
        Dim txtMaster As String = "เครื่องกรอง เส้นผ่านศูนย์กลาง 20 นิ้ว ความสูงรวมขา 150 ซ.ม"
        Dim textOrigin As Integer = FontLengthInPixels(txtMaster, arialBold)
        Dim dataPrint As String
        For i As Integer = 0 To listOf.Count - 1
            ZPLString = ""
            Dim bc As String = listOf(i).Barcode
            Dim pname As String = listOf(i).ProductName
            Dim lotsup As String = listOf(i).LotSupplier
            Dim pnameLine1 As String = ""
            Dim pnameLine2 As String = ""
            If FontLengthInPixels(pname, arialBold) > textOrigin Then
                Dim divide2 As Integer = Math.Floor(pname.Length / 2)
                Dim modCheck As Integer = pname.Length Mod 2
                If modCheck > 0 Then
                    divide2 += 1
                End If
                pnameLine1 = pname.Substring(0, divide2)
                pnameLine2 = pname.Substring(divide2, pname.Length - (divide2))
            Else
                pnameLine1 = pname
                pnameLine2 = " "
            End If
            'dataPrint = String.Format(ZPLString, pnameLine1, pnameLine2, lotsup, bc, bc)
            'dataPrint = "^XA
            '            ^XFE:PINEPROD.ZPL^FS
            '            ^FO50,150^A@N,18,10,E:ANG000.FNT^FDเครื่องกรอง เส้นผ่านศูนย์กลาง 20 นิ้ว ความสูงรวมขา 150 ซ.ม. ความหนา 3 ม.ม. หน้าวาล์วบอสยู^FS
            '            ^FO50,187^A@N,18,10,E:ANG000.FNT^FD 2 นิ้ว บรรจุสารกรองคาร์บอน+แมงกานีส บรรจุสารกรอง 175ลิตร อัตราการผลิต 7800/ช.ม. สแตนเลส^FS
            '            ^FN3^FDLot Sup.: 63-02-07-0012^FS
            '            ^FN4^FD2345678910 5 2345678910^FS
            '            ^FN5^FDMA,1234567890 5 1234567890^FS
            '            ^XZ"
            '            dataPrint = "^XA^A@N,18,10,E:ANG000.FNT
            '^FO100,100^FH^FDธนากร1.^FS
            '^A@N,18,10^FH^FO100,150^FDธนากร2^FS^XZ"
            ''dataPrint = "^XA

            ''^CI28
            ''^FO60,75
            ''^ASN,36,20^FH^FDAlvaro Jes_c3_bas P_c3_a9rez Pe_c3_b1aranda^FS

            ''^XZ"
            'dataPrint = "^XA

            '^CI28
            '^FO50,150
            '^ASN,36,20^FH^FD_e0_b8_81^FS

            '^XZ"
            Dim pnameLine1Command(1) As String : pnameLine1Command(0) = "" : pnameLine1Command(1) = ""
            Dim pnameLine2Command(1) As String : pnameLine2Command(0) = "" : pnameLine2Command(1) = ""
            If pnameLine1 <> "" Then
                pnameLine1Command = CommanSendAndCallProImage(pnameLine1, "1", 50, 150)
                ZPLString &= pnameLine1Command(0)
            End If
            If pnameLine2 <> "" Then
                pnameLine2Command = CommanSendAndCallProImage(pnameLine2, "2", 50, 187)
                ZPLString &= pnameLine2Command(0)
            End If

            ZPLString &= "^XA
                        ^FO70,224^AON,27,15^FDLot Sup.:" & lotsup & "^FS
                        ^BY2,3,83^FT104,115^BCN,,Y,N,N,A
                        ^FD" & bc & "^FS
                        ^FT608,109^BQN,2,3
                        ^FH\^FDLA," & bc & "^FS
                        ^FO42,18^GB675,235,2^FS"
            ZPLString &= pnameLine1Command(1)
            ZPLString &= pnameLine2Command(1)
            ZPLString &= "^XZ"
            Try

                Dim client As System.Net.Sockets.TcpClient = New System.Net.Sockets.TcpClient()
                client.Connect(ipAddress, port)
                Dim writer As System.IO.StreamWriter = New System.IO.StreamWriter(client.GetStream())
                writer.Write(ZPLString)
                writer.Flush()
                writer.Close()
                client.Close()
            Catch ex As Exception
            End Try
        Next
        'Dim xdataPrint As String = "^XA^A@N,18,10,E:ANG000.FNT
        '    ^FO50,150^FH^FDธนากร1.^FS
        '   ^A@N,18,10^FH^FO50,187^FDธนากร2^FS^XZ"
        '    Dim xdataPrint As String = "^XA" &
        '"^FO50,50" &
        '"^A@N,18,10,E:ANG000.FNT" &
        '"^FDHello, World!ธนากร^FS" &
        '"^XZ"
        '        Dim xdataPrint As String = "^XA
        '~TA000~JSN^LT0^MNW^MTT^PON^PMN^LH0,0^JMA^PR5,5^MD15^LRN^CI0
        '^MMT
        '^PW759
        '^LL0272
        '^LS0
        '^FO50,150^A@N,18,10,E:TAH001.FNT^FDธนากร^FS
        '^X"
        '        ZPLString = "^XA

        '^CI28
        '^FO60,75
        '^ASN,36,20^FH^FD" & ZebraEncode("ธนากร") & "^FS

        '^XZZ"

        '        ZPLString = "^XA
        '^CI28
        '^LL500
        '^FO50,50
        '^AA,20,20
        '^FH^FDU+00A1 in UTF8 = _c2_a1 , _e0_b8_98^FS
        '^XZ"
        '        ZPLString = "^XA^FO32,128^GFA,11264,11264,00088,:Z64:
        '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:B9AC
        '^FO96,192^GFA,01024,01024,00016,:Z64:
        'eJztjDEKwzAQBEeouFI/sD4i8i4XIRbkY0qVb+gJl86FwZEuBIIJmLTBU80etwsHBz8wEYuoW0zArWXSuMhqAv5WdUxDkGsXkPyoaQyDv3fpA0oi4ItJG1DORKSYtEJ1MxdiNuEtr0vLJ0L2ldmk5Y+xwJe8Ze9/r/9nPAENNTn0:8198
        '^BY2,3,83^FT104,115^BCN,,Y,N,N,A
        '^FO42,18^GB675,235,2^FS^XZ"

        '        ZPLString = "^XA

        '^FO50,150^A@N,18,10,E:ANG000.FNT^FDธนากร1^FS
        '^FO50,187^A@N,18,10,E:ANG000.FNT^FDคุณาวุฒิ2^FS

        '^FO70,224^AON,27,15^FDLotABC^FS 

        '^BY2,3,83^FT104,115^BCN,,Y,N,N,A
        '^FD123^FS
        '^FT608,109^BQN,2,3
        '^FH\^FDLA,1234QR code^FS
        '^FO42,18^GB675,235,2^FS
        '^XZ"
        '        'PrintZPL(ipAddress, xdataPrint)
        '        Try
        '            Dim client As System.Net.Sockets.TcpClient = New System.Net.Sockets.TcpClient()
        '            client.Connect(ipAddress, port)
        '            Dim writer As System.IO.StreamWriter = New System.IO.StreamWriter(client.GetStream())
        '            writer.Write(ZPLString)
        '            writer.Flush()
        '            writer.Close()
        '            client.Close()
        '        Catch ex As Exception
        '        End Try
    End Sub

    Public Function CommanSendAndCallProImage(pname As String, suffixPic As String, ByVal Xaxis As Integer, ByVal Yaxis As Integer) As String()
        Dim MyPnameImg1 As Image = DrawText(pname)
        Dim MyPnameBinaryData1 As Byte() = converterImageToByte(MyPnameImg1)
        Dim zplImageData1 As String = converterByteToZplImage(MyPnameBinaryData1)
        Dim zplToSend As String = "^XA" & "^MNN" & "^LL500" & "~DYR:ProPIC" & suffixPic & ",P,P," & MyPnameBinaryData1.Length & ",," & zplImageData1 & "^XZ"
        Dim printImage As String = "^FO" & Xaxis & "," & Yaxis & "^IMR:ProPIC" & suffixPic & ".PNG^FS" '"^XA^FO" & Xaxis & "," & Yaxis & "^IMR:ProPIC" & suffixPic & ".PNG^FS^XZ"
        Dim output(1) As String
        output(0) = zplToSend
        output(1) = printImage
        Return output
    End Function
    Public Function DrawText(ByVal text As String) As Image
        Dim objFont As Font = New Font("Tahoma", 20.0F)
        Dim textColor As Color = Color.FromName("Black")
        Dim backColor As Color = Color.FromName("White")

        ' first, create a dummy bitmap just to get a graphics object
        Dim img As Image = New Bitmap(1, 1)
        Dim drawing As Graphics = Graphics.FromImage(img)

        ' measure the string to see how big the image needs to be
        Dim textSize As SizeF = drawing.MeasureString(text, objFont)

        ' free up the dummy image and old graphics object
        img.Dispose()
        drawing.Dispose()

        ' create a new image of the right size
        img = New Bitmap(CType(textSize.Width, Integer), CType(textSize.Height, Integer))

        drawing = Graphics.FromImage(img)

        ' paint the background
        drawing.Clear(backColor)

        ' create a brush for the text
        Dim textBrush As Brush = New SolidBrush(textColor)

        drawing.DrawString(text, objFont, textBrush, 0, 0)

        drawing.Save()

        textBrush.Dispose()
        drawing.Dispose()

        Return img

    End Function
    Public Shared Function converterImageToByte(ByVal x As Image) As Byte()
        Dim _imageConverter As ImageConverter = New ImageConverter()
        Dim xByte As Byte() = CType(_imageConverter.ConvertTo(x, GetType(Byte())), Byte())
        Return xByte
    End Function
    Public Shared Function converterByteToZplImage(binaryData As Byte()) As String
        Dim zplImageData As String = String.Empty
        For Each b As Byte In binaryData
            Dim hexRep As String = String.Format("{0:X}", b)
            If hexRep.Length = 1 Then hexRep = "0" & hexRep
            zplImageData += hexRep
        Next
        Return zplImageData
    End Function

    Sub PrintZPL(ByVal pIP As String, ByVal psZPL As String)
        Dim lAddress As Net.IPEndPoint
        Dim lSocket As System.Net.Sockets.Socket = Nothing
        Dim lNetStream As System.Net.Sockets.NetworkStream = Nothing
        Dim lBytes As Byte()

        Try

            lAddress = New Net.IPEndPoint(Net.IPAddress.Parse(pIP), 9100)
            lSocket = New Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp)
            lSocket.Connect(lAddress)
            lNetStream = New NetworkStream(lSocket)

            lBytes = System.Text.Encoding.ASCII.GetBytes(psZPL)
            lNetStream.Write(lBytes, 0, lBytes.Length)
        Catch ex As Exception

        Finally
            If Not lNetStream Is Nothing Then
                lNetStream.Close()
            End If
            If Not lSocket Is Nothing Then
                lSocket.Close()
            End If
        End Try
    End Sub
    Private Shared Function ZebraEncode(ByVal text As String) As String
        Dim ret = New StringBuilder()
        Dim unicodeCharacterList = New Dictionary(Of Char, String)()

        For Each ch In text

            If Not unicodeCharacterList.ContainsKey(ch) Then
                Dim bytes = Encoding.UTF8.GetBytes(ch.ToString())

                If bytes.Length > 1 Then
                    Dim hexCode = String.Empty

                    For Each b In bytes
                        hexCode += $"_{BitConverter.ToString(New Byte() {b}).ToLower()}"
                    Next

                    unicodeCharacterList(ch) = hexCode
                Else
                    unicodeCharacterList(ch) = ch.ToString()
                End If

                ret.Append(unicodeCharacterList(ch))
            Else
                ret.Append(unicodeCharacterList(ch))
            End If
        Next

        Return ret.ToString()
    End Function
    Function RemoveCharacter(ByVal stringToCleanUp)
        Dim characterToRemove As String = ""
        characterToRemove = Chr(34) + "#$%&'*+-.~^"
        Dim firstThree As Char() = characterToRemove.Take(12).ToArray()
        For index = 1 To firstThree.Length - 1
            stringToCleanUp = stringToCleanUp.ToString.Replace(firstThree(index), "")
        Next
        Return stringToCleanUp
    End Function
    Private Function FontLengthInPixels(inputString As String, FontStyle As Font) As Integer

        ' Pick a large, arbitrary number for the width (500) in my case
        Dim bmap As New Bitmap(500, 100)
        Dim g As Graphics = Graphics.FromImage(bmap)
        g.FillRectangle(Brushes.Black, bmap.GetBounds(GraphicsUnit.Pixel))
        g.DrawString(inputString, FontStyle, Brushes.White, New Point(0, 0))


        ' Scan backwards to forwards, since we know the first pixel location is 0,0; we need to find the LAST and subtract
        ' the bitmap width from it to find the width.
        For x = -(bmap.Width - 1) To -1

            ' Scan from the 5th pixel to the 10th, we'll find something within that range!
            For y = 5 To 10

                Dim col As Color = bmap.GetPixel(Math.Abs(x), y)

                ' Look for white (ignore alpha)
                If col.R = 255 And col.G = 255 And col.B = 255 Then
                    Return Math.Abs(x) ' We got it!
                End If
            Next
        Next

        ' Lets do this approx
        Return 0
    End Function
#End Region
    Private Sub rptReceive_ItemDataBound(sender As Object, e As RepeaterItemEventArgs) Handles rptReceive.ItemDataBound
        If e.Item.ItemType = ListItemType.Item Or e.Item.ItemType = ListItemType.AlternatingItem Then
            Dim litReceiveQuantity As Literal = e.Item.FindControl("litReceiveQuantity")
            Dim litLotID As Literal = e.Item.FindControl("litLotID")
            Dim litLotSupplier As Literal = e.Item.FindControl("litLotSupplier")
            Dim lblPUnit As Literal = e.Item.FindControl("lblPUnit")
            Dim tr As HtmlControl = e.Item.FindControl("tr")
            Dim txtSticker As TextBox = e.Item.FindControl("txtSticker")
            Dim HProductName As HiddenField = e.Item.FindControl("HProductName")
            Dim HLotSupplier As HiddenField = e.Item.FindControl("HLotSupplier")
            Dim HBarcodeCode As HiddenField = e.Item.FindControl("HBarcodeCode")


            Dim ReceiveID As Integer = e.Item.DataItem("ReceiveID")
            Dim NoInPO As Integer = e.Item.DataItem("No")
            Dim oReceive As New clsPurchaseReceive(DBConnection.connection)
            Dim dt As DataTable = oReceive.GetReceiveTotalQtyByPOItemNo(ReceiveID, NoInPO)
            Dim _WHID As String = "", _Note As String = "", _LotID As String = "", _LotSupplier As String = "", _LotSupplierText As String = "", _Unit As String = ""
            Dim _Qty As Double = 0
            Dim _ProductID As String = "", _ProductNameShow As String = ""
            Dim _LotIDInt As Integer = 0


            For i As Integer = 0 To dt.Rows.Count - 1
                _LotID = IIf(dt.Rows(i)("LotID").ToString = "0", "&nbsp;", dt.Rows(i)("LotID").ToString)
                _LotSupplier = dt.Rows(i)("LotSupplier").ToString.Trim
                _LotSupplierText = IIf(_LotSupplier = "", "&nbsp;", _LotSupplier)
                _Unit = IIf(dt.Rows(i)("Unit").ToString = "", "&nbsp;", dt.Rows(i)("Unit").ToString)
                _Qty = clsWebUtility.CV_ObjToDouble(dt.Rows(i)("Quantity"), 0)
                _ProductID = dt.Rows(i)("ProductID").ToString.Trim
                _LotIDInt = IIf(dt.Rows(i)("LotID").ToString = "0", 0, dt.Rows(i)("LotID"))
                _ProductNameShow = dt.Rows(i)("ProductNameShow").ToString.Trim

                If i = 0 Then litReceiveQuantity.Text = "<table width='100%' border='0' cellspacing='2' cellpadding='0'  bordercolor = '#FFCCFF'>"
                litReceiveQuantity.Text &= "<tr><td align='right' style='font-weight:bold'>" & FormatNumber(_Qty, 2) & "</td></tr>"
                If i = (dt.Rows.Count - 1) Then litReceiveQuantity.Text &= "</table>"

                If i = 0 Then litLotID.Text = "<table width='100%' border='0' cellspacing='2' cellpadding='0'  bordercolor = '#FFCCFF'>"
                litLotID.Text &= "<tr><td><a href='/Entry/LotView.asp?btMove=Find&cFind=" & _LotID & "'>" & _LotID & "</a></td></tr>"
                If i = (dt.Rows.Count - 1) Then litLotID.Text &= "</table>"

                If i = 0 Then litLotSupplier.Text = "<table width='100%' border='0' cellspacing='2' cellpadding='0'  bordercolor = '#FFCCFF'>"
                litLotSupplier.Text &= "<tr><td><a href='/Entry/LotView.asp?btMove=Find&cFind=" & _LotID & "'>" & _LotSupplierText & "</a></td></tr>"
                If i = (dt.Rows.Count - 1) Then litLotSupplier.Text &= "</table>"
                lblPUnit.Text = _Unit

                txtSticker.Text = IIf(_Qty > 20, 20, _Qty) 'ป้องกัน User ไม่ได้แก้ตัวเลข ถ้าสินค้ามีหน่วยเป็น Liter , Mater
                HBarcodeCode.Value = _ProductID & " " & CompanyID & " " & _LotIDInt
                HProductName.Value = _ProductNameShow
                HLotSupplier.Value = _LotSupplier
            Next
            If e.Item.ItemIndex Mod 2 > 0 Then
                tr.Attributes("Class") = "tbDetail1"
            Else
                tr.Attributes("Class") = "tbDetail0"
            End If
        End If
    End Sub
End Class

Public Class PrintStcikerClass
    Public Sub New()

    End Sub
    Private _ProductName As String
    Public Property ProductName() As String
        Get
            Return _ProductName
        End Get
        Set(ByVal value As String)
            _ProductName = value
        End Set
    End Property
    Private _LotSupplier As String
    Public Property LotSupplier() As String
        Get
            Return _LotSupplier
        End Get
        Set(ByVal value As String)
            _LotSupplier = value
        End Set
    End Property
    Private _Barcode As String
    Public Property Barcode() As String
        Get
            Return _Barcode
        End Get
        Set(ByVal value As String)
            _Barcode = value
        End Set
    End Property
End Class