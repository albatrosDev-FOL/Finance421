Imports System.Windows.Forms

Public Class frmStsGuide

    Private Sub Button3_Click(sender As System.Object, e As System.EventArgs) Handles Button3.Click
        Dim url As String
        url = Environment.GetFolderPath(System.Environment.SpecialFolder.ProgramFilesX86) & "\Amadeus\AIBM\IntegraMenu.exe.config"
        Dim WebConfig As XDocument = XDocument.Load(url)
        WebConfig = XDocument.Parse(WebConfig.ToString())
        Dim xd As XDocument = XDocument.Parse(WebConfig.ToString())
        Dim xelement As XElement = xelement.Load(url)
        Dim appConfig As IEnumerable(Of XElement) = xelement.Elements()
        Dim objEncriop As New Integra_Base.Integra_Base.Encriptar
        For Each appset As XElement In xd.Descendants("configuration").Descendants("appSettings").Elements
            Select Case appset.FirstAttribute.Value.ToString
                Case "GUIDE"
                    appset.LastAttribute.Value = 0
            End Select
        Next appset
        Dim xdoc As System.Xml.XmlDocument = Me.ToXmlDocument(xd)
        xdoc.Save(url)
        Me.Close()
    End Sub
    Private Function ToXmlDocument(xDocument As XDocument) As System.Xml.XmlDocument
        Dim xmlDocument = New System.Xml.XmlDocument()
        Using xmlReader = xDocument.CreateReader()
            xmlDocument.Load(xmlReader)
        End Using
        Return xmlDocument
    End Function

    Private Sub Button2_Click(sender As System.Object, e As System.EventArgs) Handles Button2.Click
        Me.Close()
    End Sub

    Private Sub frmStsGuide_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Button1_Click(sender As System.Object, e As System.EventArgs) Handles Button1.Click
        Dim HelpLink As New IntegraHelp.frmGuide
        HelpLink.VideoStart()
        HelpLink.ShowDialog()
        Me.Close()
    End Sub
End Class