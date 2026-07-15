Imports System.Xml
Imports System.Collections.Generic

Public Class Form1
    Public ObjParameters As Collection
    Public MstrUdlFileName As String = "BackOffice.udl"

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click, Label2.Click

    End Sub

    Private Sub btnGenerar_Click(sender As Object, e As EventArgs) Handles btnGenerar.Click
        Dim xmlInvoice As New XmlDocument

        xmlInvoice = GenerateCUFENote(Convert.ToInt32(txtNotaID.Text))

        txtXMLNOTA.Text = xmlInvoice.ToString()

    End Sub

    Public Function GenerateCUFENote(ByVal NoteId As Integer) As XmlDocument
        Dim dsXML As DataSet
        Dim xmlInvoice As XmlDocument = New XmlDocument()
        Dim nameSpaceUrlAlkosto As String = ""
        Dim nameSpaceRootAlkosto As Integer = 1


        Dim objXMLMercado As IntegraUtil.ElectronicBillingXMLMercado = New IntegraUtil.ElectronicBillingXMLMercado()

        Try
            Dim odb As DB_Component_V2.DataBaseCompV2.clsDbOperation = New DB_Component_V2.DataBaseCompV2.clsDbOperation()
            odb.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & "BackOffice.udl"
            odb.SPName = "FE_loadInfoNoteXML"
            odb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            ObjParameters = New Collection()

            AddParameter("@idNote", DbType.Int32, NoteId.ToString(), ParameterDirection.Input)

            If odb.ExecuteSP(ObjParameters) Then
                dsXML = odb.Dataset
            Else
                Throw New System.Exception(odb.ErrorNumber.ToString() & " " + odb.ErrorDescription)
            End If

            xmlInvoice = objXMLMercado.ObtenerXML("Amadeus_AITM_FE", "aitm_fe", "http://www.w3.org/2001/Amadeus_AITM_FE", dsXML, "1")


        Catch ex As Exception

        End Try
    End Function
    Private Sub AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As System.Data.ParameterDirection)
        Dim oParam As Microsoft.Data.SqlClient.SqlParameter = New Microsoft.Data.SqlClient.SqlParameter With {
        .ParameterName = Name,
        .DbType = Type,
        .Value = Value,
        .Direction = Direction
    }
        ObjParameters.Add(oParam)
    End Sub

End Class
