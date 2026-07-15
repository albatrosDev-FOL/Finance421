Imports System.Xml
Imports System.IO
Imports System.Windows.Forms
Imports System.Configuration

Public Class IstoManager

    Dim appXml As New XmlDocument()
    Private _active As Boolean
    Public Property Active() As Boolean
        Get
            Return _active
        End Get
        Set(ByVal value As Boolean)
            _active = value
        End Set
    End Property

    Public Shared Sub UpdateIsto(ByVal xml As String, ByVal active As Boolean)
        Dim WebConfig As XDocument = XDocument.Load(xml)
        WebConfig = XDocument.Parse(WebConfig.ToString())
        Dim xd As XDocument = XDocument.Parse(WebConfig.ToString())
        Dim xelement As XElement = xelement.Load(xml)
        Dim appConfig As IEnumerable(Of XElement) = xelement.Elements()
        For Each appset As XElement In xd.Descendants("configuration").Descendants("appSettings").Elements
            Select Case appset.FirstAttribute.Value.ToString
                Case "Isto"
                    appset.LastAttribute.Value = IIf(active, "1", "0")
            End Select
        Next appset
        Dim xdoc As System.Xml.XmlDocument = ToXmlDocument(xd)
        xdoc.Save(xml)
    End Sub
    Public Shared Sub UpdateDOC(ByVal xml As String, ByVal dteFechaCorte As String)
        Dim WebConfig As XDocument = XDocument.Load(xml)
        WebConfig = XDocument.Parse(WebConfig.ToString())
        Dim xd As XDocument = XDocument.Parse(WebConfig.ToString())
        Dim xelement As XElement = xelement.Load(xml)
        Dim appConfig As IEnumerable(Of XElement) = xelement.Elements()
        For Each appset As XElement In xd.Descendants("configuration").Descendants("appSettings").Elements
            Select Case appset.FirstAttribute.Value.ToString
                Case "DOC"
                    appset.LastAttribute.Value = dteFechaCorte
            End Select
        Next appset
        Dim xdoc As System.Xml.XmlDocument = ToXmlDocument(xd)
        xdoc.Save(xml)
    End Sub


    Public Shared Function ReadIsto() As Boolean
        Dim config As Configuration = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None)
        Return CBool(config.AppSettings.Settings("Isto").Value)
    End Function

    Private Shared Function ToXmlDocument(xDocument As XDocument) As System.Xml.XmlDocument
        Dim xmlDocument = New System.Xml.XmlDocument()
        Using xmlReader = xDocument.CreateReader()
            xmlDocument.Load(xmlReader)
        End Using
        Return xmlDocument
    End Function
End Class
