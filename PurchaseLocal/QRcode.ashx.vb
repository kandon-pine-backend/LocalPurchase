Imports System
Imports System.Collections.Generic
Imports System.Linq
Imports System.Web

Public Class QRcode
    Implements System.Web.IHttpHandler

    Sub ProcessRequest(ByVal context As HttpContext) Implements IHttpHandler.ProcessRequest

        Dim myText As String = context.Request.QueryString.[Get]("code")
        myText = HttpContext.Current.Server.UrlDecode(myText)
        context.Response.ContentType = "image/gif"

        If myText.Length > 0 Then
            Dim qe As MessagingToolkit.QRCode.Codec.QRCodeEncoder = New MessagingToolkit.QRCode.Codec.QRCodeEncoder()
            Dim bm As System.Drawing.Bitmap = qe.Encode(myText)
            bm.Save(context.Response.OutputStream, System.Drawing.Imaging.ImageFormat.Gif)
        End If

    End Sub

    ReadOnly Property IsReusable() As Boolean Implements IHttpHandler.IsReusable
        Get
            Return False
        End Get
    End Property

End Class