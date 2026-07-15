Imports System.Configuration
Imports System.Xml
Imports DB_Component_V2
Imports DB_Component_V2.DataBaseCompV2
Imports IntegraServices.Mercado
Imports IntegraUtil
Imports WebServiceSupplierEB
Imports BackOffice
Imports IntegraElectronicBilling
Imports Billing
Imports AmadeusLATAM.MBO.Model
Imports Billing_IO.Billing_IO
Imports System.IO
Imports System.Windows.Forms
Imports System.Drawing.Printing

Public Class SendDocs
    Implements IDatabase
    Private _id As Integer
    Private _DocumentId As Integer
    Private _DocType As Integer
    Private _DocumentNumber As String
    Private _DocDate As DateTime
    Private _ErrorID As Integer
    Private _ErrorCode As Integer
    Private _Categoria As Integer
    Private _SendErrors As List(Of SendErrors)
    Private objParameters As Collection
    Private _phase As Integer
    Private clearCufePhase2 As String = ""
    Private ObjElectronicBilling As ElectronicBilling
    Private Cufe As String
    Private _Contigency As Integer
    Private _gintTravelAgencyBranchID As Integer
    Private PDFFile As Byte()
    Private IdPritingInvoice As String
    Private oParams As Collection
    Private _gstrDBUser As String
    Private _gstrDBPassword As String
    Private _gstrDBServerName As String
    Private _gstrDBName As String
    Private MontoLetras As String
    Private PrintViewer As CrystalDecisions.Windows.Forms.CrystalReportViewer
    Private _UdlFileName As String
    Public Enum TipoContingenciaEnum
        Neither = 0
        Dian = 1
        Ebill = 2
        Both = 3
        Parametro = 4
    End Enum
    Public Enum CategoryEnun
        AfectaFirma
        contingenciaDIANXML
        contingenciaPropiaXML
        sinrespuestaDIAN
        Ninguna
    End Enum
    Public Enum SupplierType
        Ptesa = 1
        Innapsis = 2
        Alkosto = 3
    End Enum
    Public Property ElectronicBilling() As ElectronicBilling
        Get
            Return ObjElectronicBilling
        End Get
        Set(ByVal value As ElectronicBilling)
            ObjElectronicBilling = value
        End Set
    End Property

    Public Property DBError As String Implements IDatabase.DBError
        Get
            Throw New NotImplementedException()
        End Get
        Set(value As String)
            Throw New NotImplementedException()
        End Set
    End Property

    Public Property DBErrorId As Integer Implements IDatabase.DBErrorId
        Get
            Throw New NotImplementedException()
        End Get
        Set(value As Integer)
            Throw New NotImplementedException()
        End Set
    End Property

    Public Property UdlFileName As String Implements IDatabase.UdlFileName
        Get
            Return _UdlFileName
        End Get
        Set(value As String)
            _UdlFileName = value
        End Set
    End Property

    Public Property Contigency As Integer
        Get
            Return _Contigency
        End Get
        Set(value As Integer)
            _Contigency = value
        End Set
    End Property

    Public Sub New()
        Me.LoadError()
        _phase = BackOffice.Backoffice.gMPhase
        _gintTravelAgencyBranchID = BackOffice.Backoffice.gintTravelAgencyBranchID
        _gstrDBUser = BackOffice.Backoffice.gstrDBUser
        _gstrDBPassword = BackOffice.Backoffice.gstrDBPassword
        _gstrDBServerName = BackOffice.Backoffice.gstrDBServerName
        _gstrDBName = BackOffice.Backoffice.gstrDBName

        Select Case EstaEnContingencia()
            Case TipoContingenciaEnum.Parametro
                Contigency = CInt(TipoContingenciaEnum.Parametro)
                MsgBox("El sistema Finance se encuentra en Contingencia", MsgBoxStyle.OkOnly, "Facturación")
            Case TipoContingenciaEnum.Dian
                Contigency = CInt(TipoContingenciaEnum.Dian)
                MsgBox("La DIAN se encuentra en Contingencia", MsgBoxStyle.OkOnly, "Facturación")
            Case TipoContingenciaEnum.Ebill
                Contigency = CInt(TipoContingenciaEnum.Ebill)
                MsgBox("El proveedor de Facturación Electrónica se encuentra en Contingencia", MsgBoxStyle.OkOnly, "Facturación")
            Case TipoContingenciaEnum.Both
                Contigency = CInt(TipoContingenciaEnum.Both)
                MsgBox("Tanto la DIAN como el proveedor de Facturación Electrónica se encuentran en Contingencia", MsgBoxStyle.OkOnly, "Facturación")
        End Select
    End Sub
    Private Function EstaEnContingencia() As TipoContingenciaEnum
        Dim TipoContingencia As TipoContingenciaEnum
        Dim objAccountingDocuments As New AccountingDocuments.clsConsecutiveOfDocuments
        objAccountingDocuments.UdlFileName = "BackOffice.udl"
        Try
            TipoContingencia = CType(objAccountingDocuments.LoadContingenceType(), TipoContingenciaEnum)
        Catch ex As Exception
        End Try
        objAccountingDocuments = Nothing
        Return TipoContingencia
    End Function

    Public Sub SendDocuments(ByVal Ds As DataSet)
        Dim workRow() As DataRow
        Dim row As DataRow
        Dim catErrorByDoc As CategoryEnun
        workRow = Ds.Tables(0).Select("Send1='" & True & "'")


        If workRow.Count > 0 Then
            For Each row In workRow
                _id = Convert.ToInt32(row("ID"))
                _DocType = Convert.ToInt32(row("DocumentID"))
                _DocumentId = Convert.ToInt32(row("InvoiceID"))
                _DocumentNumber = row("DocumentNumber").ToString()
                _DocDate = Convert.ToDateTime(row("DocDate"))
                _ErrorID = Convert.ToInt32(row("ErrorId"))
                catErrorByDoc = GetErrorCategory(_ErrorID)
                Select Case catErrorByDoc
                    Case CategoryEnun.AfectaFirma
                        SendElectronicBillingByAfectaFirma(Contigency)
                    Case CategoryEnun.contingenciaDIANXML
                        SendElectronicBillingByContigenciaDIAN(Contigency)
                    Case CategoryEnun.contingenciaPropiaXML
                        SendElectronicBillingByContigenciaPropia(Contigency)
                    Case CategoryEnun.sinrespuestaDIAN
                        SendElectronicBillingBysinRespuestaDIAN()
                    Case CategoryEnun.Ninguna
                        If _ErrorCode <> 994 Then
                            SendElectronicBillingNinguna(Contigency)
                        End If

                End Select
            Next
        End If
    End Sub
    Private Function SendElectronicBillingByAfectaFirma(ByVal _ContingencyValue As Integer) As Boolean

        Dim cufe As String = ""
        Dim alkosto As Boolean = False
        If (ConfigurationManager.AppSettings.AllKeys.Contains("alkosto")) Then
            If ConfigurationManager.AppSettings("alkosto").ToString().Equals("1") Then
                alkosto = True
            End If
        End If

        Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        odb.UDLFile = System.Environment.SystemDirectory & "/databasesconnections/" & Me.UdlFileName
        If Not GenerateCUFEV2(odb, alkosto, cufe, _ContingencyValue) Then
            Return False
        Else
            If _ContingencyValue = 0 Or _ContingencyValue = 1 Then
                Me.Cufe = cufe
            End If
            Try
                If _ContingencyValue = 0 Or _ContingencyValue = 1 Then
                    generateQrImage(Me._DocumentId, Me.Cufe, alkosto)
                    If alkosto AndAlso _phase = 2 Then
                        SendXMLFactura()
                    End If
                End If
            Catch ex As Exception
                MsgBox("Error generando QR: " & ex.Message)
            End Try
        End If
        If _ContingencyValue = 0 Or _ContingencyValue = 1 Then

            Dim print As New AmadeusLATAM.MBO.Printing.InvoicePrinting()
            Dim pdfFile As Byte()

            Dim Prefix As String
            Prefix = setPrefix(_gintTravelAgencyBranchID, Contigency)


            If ValidateToPrint(Me._DocumentNumber, Me._DocumentNumber, _gintTravelAgencyBranchID.ToString(), Prefix) Then
                pdfFile = print.GeneratePrinting(Me._DocumentId)
                Me.generateGraphicRepresentation(8, pdfFile, Contigency)
            End If

            'Dim Prefix As String
            'Prefix = setPrefix(_gintTravelAgencyBranchID, Contigency)


            'Prefix = "CI68"
            'Dim ofrmPrintInvoice As frmPrintInvoiceRange
            'ofrmPrintInvoice = New frmPrintInvoiceRange

            'With ofrmPrintInvoice
            '    .InitialNumber = Replace(Me._DocumentNumber, Prefix, "")
            '    .EndNumber = Replace(Me._DocumentNumber, Prefix, "")
            '    .Prefix = Prefix
            '    .EnableCancel = False
            'End With
            'ofrmPrintInvoice.Refresh()
            'ofrmPrintInvoice.ShowDialog()
            'ofrmPrintInvoice.Init()
            'If ofrmPrintInvoice.Ok Then
            '    If PrintInvoice(ofrmPrintInvoice.InitialNumber, ofrmPrintInvoice.EndNumber, ofrmPrintInvoice.Report, ofrmPrintInvoice.cboInvoiceFormat.SelectedValue, ofrmPrintInvoice.strSp, _gintTravelAgencyBranchID, True, ofrmPrintInvoice.Prefix, True) Then
            '        Me.generateGraphicRepresentation(8, GetPDFFile(), Contigency)
            '    End If
            'End If
        End If

        Return True
    End Function
    Private Function ValidateToPrint(ByVal initnumber As String, ByVal finalnumber As String, ByVal travelBranchid As String, ByVal pref As String) As Boolean
        Dim clsInv As New Billing.clsInvoice With {
            .UdlFileName = "BackOffice.udl"
        }
        Dim res As Boolean = True
        Dim ds_error_states As DataSet
        Dim message As String = ""
        initnumber = Replace(initnumber, pref, "")
        finalnumber = Replace(finalnumber, pref, "")
        ds_error_states = clsInv.ValidateToPrint(initnumber, finalnumber, travelBranchid, pref)
        If ds_error_states.Tables(0).Rows.Count > 0 Then
            For Each dr As DataRow In ds_error_states.Tables(0).Rows
                message += dr("InvoiceNumber").ToString() + ", "
            Next
            res = False
        End If

        Return res
    End Function
    Private Overloads Function AddParameter(ByVal Name As String, ByVal Value As Object, ByVal Type As DbType)
        Dim oParam As New SqlClient.SqlParameter(Name, Value)
        oParam.DbType = Type
        oParams.Add(oParam)
    End Function
    Private Function IsADOReport(ByVal Format As String) As Boolean
        Dim odb As New DataBaseCompV2.clsDbOperation
        Dim IsADO As Boolean
        Dim strSP As String
        Dim row As DataRow
        Dim dsFormts As DataSet
        Dim strReportName As String = ""

        odb.UDLFile = "BackOffice.udl"
        oParams = New Collection
        AddParameter("@travelagencybranchId", _gintTravelAgencyBranchID, DbType.Int64)

        odb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        odb.SPName = "sp_ListInvoiceFormats"
        If odb.ExecuteSP(oParams) Then
            dsFormts = odb.Dataset
            For Each row In dsFormts.Tables(0).Rows
                If row.Item("ReportName") = Format Then
                    IsADO = row.Item("IsADO")
                End If
            Next
        End If
        Return IsADO
    End Function

    Private Function PrintInvoice(ByVal InitialInvoiceNumber As String, ByVal EndInvoiceNumber As String, ByVal ReportName As String, ByVal Format As String, ByVal SP As String, ByVal AgyBranchId As String, ByVal vOriginal As Boolean, ByVal Prefix As String, Optional ByVal PDF As Boolean = False) As Boolean
        Dim rptReport As New Integra_Report.Integra_report.ReportDocument
        Dim oCrParam As New CrystalDecisions.Shared.ParameterField
        Dim MyTable As CrystalDecisions.CrystalReports.Engine.Table
        Dim myLogin As CrystalDecisions.Shared.TableLogOnInfo
        Dim Parametros As String
        If ValidateToPrint(InitialInvoiceNumber, EndInvoiceNumber, AgyBranchId, Prefix) Then
            Parametros = InitialInvoiceNumber + "" + EndInvoiceNumber + " " + ReportName + " " + Format + " " + SP + " " + AgyBranchId
            If PDF Then
                IdPritingInvoice = InitialInvoiceNumber
            End If
            GeneraQR(InitialInvoiceNumber, EndInvoiceNumber, AgyBranchId)

            Try
                If IsADOReport(Format) = False Then
                    rptReport.Load(Directory.GetCurrentDirectory().ToString() & ReportName)
                    rptReport.SetDatabaseLogon(_gstrDBUser, _gstrDBPassword, _gstrDBServerName, _gstrDBName)
                    rptReport.SetParameterValue("@InitialInvoiceNumber", InitialInvoiceNumber)
                    rptReport.SetParameterValue("@EndInvoiceNumber", EndInvoiceNumber)
                    rptReport.SetParameterValue("@travelagencybranchId", AgyBranchId.ToString)
                    rptReport.SetParameterValue("@Prefix", Prefix.ToString)
                    rptReport.SetParameterValue("PicturePath", Directory.GetCurrentDirectory().ToString() & "\CodeQR\CodeQR")
                    Dim objBranchParameter As New appAgyBranchParameter.AppAgyBranchParameter
                    objBranchParameter.ParameterId = 10
                    objBranchParameter.TravelAgencyBranchId = CInt(AgyBranchId)
                    objBranchParameter.UdlFileName = "BackOffice.udl"
                    objBranchParameter.GetParameterValue()
                    If objBranchParameter.booleanValue Then
                        rptReport.SetParameterValue("@Original", vOriginal)
                        rptReport.SetParameterValue("@Manual", False)
                    End If
                    objBranchParameter = Nothing

                    For Each MyTable In rptReport.Database.Tables
                        myLogin = MyTable.LogOnInfo
                        myLogin.ConnectionInfo.Password = _gstrDBPassword
                        myLogin.ConnectionInfo.UserID = _gstrDBUser
                        MyTable.ApplyLogOnInfo(myLogin)
                    Next
                    PrintDocument(rptReport, PDF)

                Else
                    Dim dsFac As New DataSet
                    Dim objDatabase1 As New DataBaseCompV2.clsDbOperation

                    objDatabase1.UDLFile = "BackOffice.udl"
                    objDatabase1.SPName = SP
                    objDatabase1.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
                    objParameters = New Collection

                    AddParameter("@InvoiceIni", DbType.String, InitialInvoiceNumber, ParameterDirection.Input)
                    AddParameter("@InvoiceFin", DbType.String, EndInvoiceNumber, ParameterDirection.Input)
                    AddParameter("@TravelAgyBranchId", DbType.Int32, AgyBranchId, ParameterDirection.Input)
                    AddParameter("@Prefix", DbType.String, Prefix, ParameterDirection.Input)

                    If objDatabase1.ExecuteSP(objParameters) Then
                        dsFac = objDatabase1.Dataset
                        Dim row As DataRow
                        Dim strFac As String
                        Dim strMoneda As String
                        strFac = ""
                        For Each row In dsFac.Tables(0).Rows
                            If row.Item("InvoiceNumber") <> strFac Then
                                strMoneda = row.Item("CoinIATACode")
                                strFac = row.Item("InvoiceNumber")
                                MontoLetras = BackOffice.Backoffice.ValorLetras(row.Item("totFactura"), strMoneda)
                            End If
                            row.BeginEdit()
                            row.Item("Monto") = MontoLetras
                            row.EndEdit()
                        Next

                        Dim rptReport1 As New Integra_Report.Integra_report.ReportDocument
                        Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table
                        rptReport1.SetParameterValue("PicturePath", Directory.GetCurrentDirectory().ToString() & "\CodeQR\CodeQR")
                        rptReport1.Load(Directory.GetCurrentDirectory().ToString() & ReportName)
                        Dim objBranchParameter As New appAgyBranchParameter.AppAgyBranchParameter
                        objBranchParameter.ParameterId = 10
                        objBranchParameter.TravelAgencyBranchId = CInt(AgyBranchId)
                        objBranchParameter.UdlFileName = "BackOffice.udl"
                        objBranchParameter.GetParameterValue()

                        If objBranchParameter.booleanValue Then
                            rptReport1.SetParameterValue("@Original", vOriginal)
                            rptReport1.SetParameterValue("@Manual", False)
                        End If
                        objBranchParameter = Nothing

                        tbCurrent = rptReport1.Database.Tables(0)
                        tbCurrent.SetDataSource(dsFac.Tables(0))
                        PrintDocument(rptReport1, PDF)
                    End If
                End If
                Return True
            Catch ex As Exception
                MessageBox.Show("Imposible Generar Reporte ", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try
        Else
            Return False
        End If
    End Function
    Private Sub PrintDocument(ByVal Report As Integra_Report.Integra_report.ReportDocument, Optional ByVal PDF As Boolean = False)
        Dim PaperDefault As New PrintDocument
        Dim NamePaper As String
        Try
            NamePaper = PaperDefault.PrinterSettings.DefaultPageSettings.PaperSize.PaperName
            If NamePaper = "Amadeus" Then
                Me.PrintViewer.DisplayToolbar = True
                PrintViewer.ReportSource = Report
                PrintViewer.ParameterFieldInfo = Report.ParameterFields
            Else
                Me.PrintViewer.DisplayToolbar = True
                PrintViewer.ReportSource = Report
                PrintViewer.ParameterFieldInfo = Report.ParameterFields
            End If

            If PDF Then
                Dim random As Random = New Random()
                PrintViewer.Refresh()
                GeneratePDF(IdPritingInvoice + "_" + random.Next(0, 1000000).ToString(), Report)
            End If
        Catch ex As Exception
            Throw ex
        End Try
        'Me.Refresh()
    End Sub
    Private Sub GeneratePDF(nombreArchivo As String, report As Integra_Report.Integra_report.ReportDocument)
        Try
            Dim bytes As Byte() = New Byte(-1) {}
            Dim rutaTemp As String = System.Configuration.ConfigurationManager.AppSettings("pdfpath").ToString()
            Dim rutaFile As String = System.Configuration.ConfigurationManager.AppSettings("pdfpath").ToString & "\" & nombreArchivo & ".pdf"
            If (Not Directory.Exists(rutaTemp)) Then
                Directory.CreateDirectory(rutaTemp)
            End If
            report.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, rutaFile)
            bytes = System.IO.File.ReadAllBytes(rutaFile)
            PDFFile = bytes
        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    Public Function GetPDFFile() As Byte()
        Return PDFFile
    End Function
    Private Sub generateGraphicRepresentation(ByVal type As Integer, ByVal archivo As Byte(), ByVal ContigencyValueA As Integer)
        Try
            Dim alkosto As Boolean = False
            If (ConfigurationManager.AppSettings.AllKeys.Contains("alkosto")) Then
                If ConfigurationManager.AppSettings("alkosto").ToString().Equals("1") Then
                    alkosto = True
                End If
            End If
            If alkosto AndAlso _phase = 2 Then
                If ContigencyValueA = 0 Or ContigencyValueA = 1 Then
                    GenerateGraphicRepresentationAlkosto(archivo, Me._DocumentId, type)
                End If
            End If

            If Not IsNothing(ElectronicBilling) Then
                If ElectronicBilling.Cufe <> "" And Not IsNothing(ElectronicBilling.Cufe) Then
                    ElectronicBilling.SendGraphicRepresentation(type, archivo,true)
                End If
            End If

        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Private Sub GenerateGraphicRepresentationAlkosto(archivo As Byte(), id As Integer, ByVal type As Integer)
        Dim dsInvoice As DataSet
        Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objParameters = New Collection
        odb.UDLFile = "BackOffice.udl"
        odb.SPName = "FE_GetDataInvoicePDFAlkosto"
        odb.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        AddParameter("@IdInvoice", DbType.Int32, id, ParameterDirection.Input)
        odb.ExecuteSP(objParameters)
        dsInvoice = odb.Dataset

        Dim GetCufe As New WebServiceSupplierEB.ClientWS
        GetCufe.SendGraphicRepresentation(dsInvoice, archivo, type)
    End Sub

    Private Function setPrefix(AgyBranchId As Integer, ByVal ContingencyValue As Integer) As String
        Dim dsFac As New DataSet
        Dim objDatabase As New DataBaseCompV2.clsDbOperation
        Dim Prefix As String
        objDatabase.UDLFile = "BackOffice.udl"
        objDatabase.SPName = "FE_LoadPrefix"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        objParameters = New Collection
        AddParameter("@TravelAgyBranchId", DbType.Int32, AgyBranchId, ParameterDirection.Input)


        AddParameter("@AccID", DbType.Int32, _DocType, ParameterDirection.Input)

        Prefix = ""
        If objDatabase.ExecuteSP(objParameters) Then
            dsFac = objDatabase.Dataset
            Dim row As DataRow
            Dim strFac As String
            Dim strMoneda As String
            Prefix = ""

            For Each row In dsFac.Tables(0).Rows
                Prefix = row.Item("Prefix")
            Next
        End If
        Return Prefix
    End Function

    Public Function GeneraQR(ByVal InvoiceID As Integer, ByVal CUFE As String, ByVal ClearCUFE As String) As String

        ' A traves de este metodo se genera el CUFE para la Fatruacion Electronica

        Dim CodeQR As String
        Dim CUFESHA As String
        Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dr As SqlClient.SqlDataReader
        Dim QR As New Integra_Base.Integra_Base.QRCode
        objParameters = New Collection
        Try
            AddParameter("@InvoiceId", DbType.Int64, InvoiceID, ParameterDirection.Input)
            AddParameter("@phase", DbType.Int32, _phase, ParameterDirection.Input)

            odb.UDLFile = "BackOffice.udl"
            odb.SPName = "FE_GenerateQRdata"
            odb.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataReader
            If odb.ExecuteSP(objParameters) Then
                dr = odb.SqlDataReader
                If dr.Read Then
                    QR.InvoiceNumber = dr.Item("NumeroFactura").ToString
                    QR.DateInvoice = dr.Item("FechaFactura")
                    QR.InvoiceValue = dr.Item("ValorFactura")
                    QR.Nit = dr.Item("Nit")
                    QR.DocumentNumber = dr.Item("DocAdquiriente")
                    QR.TaxValue = dr.Item("ValorIva")
                    QR.OtherTaxValue = dr.Item("ValorOtrosImp")
                    QR.OtherTaxesValue = dr.Item("ValFacImp")
                    If _phase = 2 Then
                        QR.HourInv = dr.Item("HorFac").ToString()
                    End If
                    dr = Nothing
                End If
            End If
            odb = Nothing
            QR.Cufe = CUFE
            CodeQR = QR.GetCodeQR()

            odb = New DB_Component_V2.DataBaseCompV2.clsDbOperation
            objParameters = New Collection
            AddParameter("@InvoiceId", DbType.Int64, InvoiceID, ParameterDirection.Input)
            AddParameter("@CUFE", DbType.String, CUFE, ParameterDirection.Input)
            AddParameter("@QR", DbType.String, CodeQR, ParameterDirection.Input)
            AddParameter("@ClearCUFE", DbType.String, ClearCUFE, ParameterDirection.Input)
            odb.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & Me.UdlFileName
            odb.SPName = "FE_SaveCUFE"
            odb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
            If odb.ExecuteSP(objParameters) Then
                Return True
            Else
                '    Return False
            End If

        Catch ex As Exception
            Throw New Exception("Error de QR : " + ex.Message)
        End Try
    End Function

    Private Sub generateQrImage(ByVal idInvoice As Integer, ByVal cufe As String, ByVal alkosto As Boolean)
        Try
            Dim ClearCUFE As String
            If _phase = 2 And alkosto Then
                ClearCUFE = clearCufePhase2
            Else
                ClearCUFE = Me.GeneraClearCUFE(idInvoice)
            End If
            Me.GeneraQR(idInvoice, cufe, ClearCUFE)
        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    Public Function GeneraClearCUFE(ByVal InvoiceID As Integer) As String
        Dim CLTec As String
        Dim CodeQR As String
        Dim CUFESHA As String
        Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dr As SqlClient.SqlDataReader
        Dim CUFE As New Integra_Base.Integra_Base.CUFE
        objParameters = New Collection
        Try
            AddParameter("@InvoiceId", DbType.Int64, InvoiceID, ParameterDirection.Input)

            odb.UDLFile = "BackOffice.udl"
            odb.SPName = "FE_GenerateCUFE"
            odb.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataReader
            If odb.ExecuteSP(objParameters) Then
                dr = odb.SqlDataReader
                If dr.Read Then
                    Return dr.Item("NumeroFactura").ToString() & dr.Item("FechaFactura").ToString() &
                     dr.Item("ValorFactura").ToString() & "01" & dr.Item("ValorIva").ToString() &
                     "02" & dr.Item("ValorOtrosImp").ToString() & "03" & "0.00" &
                      dr.Item("ValFacImp").ToString() &
                      dr.Item("NitFacturador") &
                      dr.Item("Nit").ToString() &
                       dr.Item("DocAdquiriente").ToString() &
                    dr.Item("ClaveTecnica").ToString()
                    dr = Nothing
                End If
            End If
            odb = Nothing
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Function

    Private Sub SendXMLFactura()
        Try
            Dim modelInv As New ModelInvoice()
            modelInv.Invoiceid = Me._DocumentId.ToString()
            modelInv.InvoiceNumber = Me._DocumentNumber
            modelInv.setModel(_phase, _Contigency)
            modelInv.updateProcessWS()
            modelInv.callWs(2, _DocType, Me._DocumentNumber, Me._DocDate.ToString())
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub


    Private Function SendElectronicBillingByContigenciaDIAN(ByVal _ContingencyValue As Integer) As Boolean
        Dim cufe As String = ""
        Dim alkosto As Boolean = False
        If (ConfigurationManager.AppSettings.AllKeys.Contains("alkosto")) Then
            If ConfigurationManager.AppSettings("alkosto").ToString().Equals("1") Then
                alkosto = True
            End If
        End If

        Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        odb.UDLFile = System.Environment.SystemDirectory & "/databasesconnections/" & Me.UdlFileName
        If Not GenerateCUFEV2(odb, alkosto, cufe, _ContingencyValue) Then
            Return False
        Else
            If _ContingencyValue = 0 Or _ContingencyValue = 1 Then
                Me.Cufe = cufe
            End If
            Try
                If _ContingencyValue = 0 Or _ContingencyValue = 1 Then
                    generateQrImage(Me._DocumentId, Me.Cufe, alkosto)
                    If alkosto AndAlso _phase = 2 Then
                        SendXMLFactura()
                    End If
                End If
            Catch ex As Exception
                MsgBox("Error generando QR: " & ex.Message)
            End Try
        End If
        If _ContingencyValue = 0 Or _ContingencyValue = 1 Then

            Dim print As New AmadeusLATAM.MBO.Printing.InvoicePrinting()
            Dim pdfFile As Byte()

            Dim Prefix As String
            Prefix = setPrefix(_gintTravelAgencyBranchID, Contigency)


            If ValidateToPrint(Me._DocumentNumber, Me._DocumentNumber, _gintTravelAgencyBranchID.ToString(), Prefix) Then
                pdfFile = print.GeneratePrinting(Me._DocumentId)
                Me.generateGraphicRepresentation(8, pdfFile, Contigency)
            End If

            'Dim Prefix As String
            'Prefix = setPrefix(_gintTravelAgencyBranchID, Contigency)


            'Prefix = "CI68"
            'Dim ofrmPrintInvoice As frmPrintInvoiceRange
            'ofrmPrintInvoice = New frmPrintInvoiceRange

            'With ofrmPrintInvoice
            '    .InitialNumber = Replace(Me._DocumentNumber, Prefix, "")
            '    .EndNumber = Replace(Me._DocumentNumber, Prefix, "")
            '    .Prefix = Prefix
            '    .EnableCancel = False
            'End With
            'ofrmPrintInvoice.Refresh()
            'ofrmPrintInvoice.ShowDialog()
            'ofrmPrintInvoice.Init()
            'If ofrmPrintInvoice.Ok Then
            '    If PrintInvoice(ofrmPrintInvoice.InitialNumber, ofrmPrintInvoice.EndNumber, ofrmPrintInvoice.Report, ofrmPrintInvoice.cboInvoiceFormat.SelectedValue, ofrmPrintInvoice.strSp, _gintTravelAgencyBranchID, True, ofrmPrintInvoice.Prefix, True) Then
            '        Me.generateGraphicRepresentation(8, GetPDFFile(), Contigency)
            '    End If
            'End If
        End If

        Return True
    End Function
    Private Function SendElectronicBillingByContigenciaPropia(ByVal _ContingencyValue As Integer) As Boolean
        Dim cufe As String = ""
        Dim alkosto As Boolean = False
        If (ConfigurationManager.AppSettings.AllKeys.Contains("alkosto")) Then
            If ConfigurationManager.AppSettings("alkosto").ToString().Equals("1") Then
                alkosto = True
            End If
        End If

        Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        odb.UDLFile = System.Environment.SystemDirectory & "/databasesconnections/" & Me.UdlFileName
        If Not GenerateCUFEV2(odb, alkosto, cufe, _ContingencyValue) Then
            Return False
        Else
            If _ContingencyValue = 0 Or _ContingencyValue = 1 Then
                Me.Cufe = cufe
            End If
            Try
                If _ContingencyValue = 0 Or _ContingencyValue = 1 Then
                    generateQrImage(Me._DocumentId, Me.Cufe, alkosto)
                    If alkosto AndAlso _phase = 2 Then
                        SendXMLFactura()
                    End If
                End If
            Catch ex As Exception
                MsgBox("Error generando QR: " & ex.Message)
            End Try
        End If
        If _ContingencyValue = 0 Or _ContingencyValue = 1 Then

            Dim print As New AmadeusLATAM.MBO.Printing.InvoicePrinting()
            Dim pdfFile As Byte()

            Dim Prefix As String
            Prefix = setPrefix(_gintTravelAgencyBranchID, Contigency)


            If ValidateToPrint(Me._DocumentNumber, Me._DocumentNumber, _gintTravelAgencyBranchID.ToString(), Prefix) Then
                pdfFile = print.GeneratePrinting(Me._DocumentId)
                Me.generateGraphicRepresentation(8, pdfFile, Contigency)
            End If

            'Dim Prefix As String
            'Prefix = setPrefix(_gintTravelAgencyBranchID, Contigency)


            'Prefix = "CI68"
            'Dim ofrmPrintInvoice As frmPrintInvoiceRange
            'ofrmPrintInvoice = New frmPrintInvoiceRange

            'With ofrmPrintInvoice
            '    .InitialNumber = Replace(Me._DocumentNumber, Prefix, "")
            '    .EndNumber = Replace(Me._DocumentNumber, Prefix, "")
            '    .Prefix = Prefix
            '    .EnableCancel = False
            'End With
            'ofrmPrintInvoice.Refresh()
            'ofrmPrintInvoice.ShowDialog()
            'ofrmPrintInvoice.Init()
            'If ofrmPrintInvoice.Ok Then
            '    If PrintInvoice(ofrmPrintInvoice.InitialNumber, ofrmPrintInvoice.EndNumber, ofrmPrintInvoice.Report, ofrmPrintInvoice.cboInvoiceFormat.SelectedValue, ofrmPrintInvoice.strSp, _gintTravelAgencyBranchID, True, ofrmPrintInvoice.Prefix, True) Then
            '        Me.generateGraphicRepresentation(8, GetPDFFile(), Contigency)
            '    End If
            'End If
        End If

        Return True
    End Function
    Private Sub SendElectronicBillingBysinRespuestaDIAN()
        Dim objBasicTables As New BasicTables.clsBasicTable
        Dim dsDatos As New DataSet
        Dim CodeError As String = ""
        Dim DescrError As String = ""
        objBasicTables.UdlFileName = "BackOffice.udl"
        dsDatos = objBasicTables.LoadDocsWithoutResponseDIAN(Me._DocumentNumber, Me._DocType)
        If Not IsNothing(dsDatos) Then
            If dsDatos.Tables.Count > 0 Then
                If dsDatos.Tables(0).Rows.Count > 0 Then
                    CodeError = dsDatos.Tables(0).Rows(0)("Code").ToString()
                    DescrError = dsDatos.Tables(0).Rows(0)("DescError").ToString()
                    objBasicTables.UpdateDocsWithoutResponseDIAN(CodeError,me._DocumentNumber,Me._DocType)
                End If
            End If
        End If
    End Sub

    Public Function SendElectronicBillingNinguna(ByVal _ContingencyValue As Integer) As Boolean
        Dim cufe As String = ""
        Dim alkosto As Boolean = False
        If (ConfigurationManager.AppSettings.AllKeys.Contains("alkosto")) Then
            If ConfigurationManager.AppSettings("alkosto").ToString().Equals("1") Then
                alkosto = True
            End If
        End If
        Try
            'Traer el Cufe del Invoice qr
            Dim objBasicTables As New BasicTables.clsBasicTable
            Dim dsDatos As New DataSet

            objBasicTables.UdlFileName = "BackOffice.udl"
            dsDatos = objBasicTables.LoadCUFEByInvoice(Me._DocumentId)

            Me.Cufe = dsDatos.Tables(0).Rows(0)("CUFE").ToString()
            'Fin Cufe
            If _ContingencyValue = 0 Or _ContingencyValue = 1 Then
                generateQrImage(Me._DocumentId, Me.Cufe, alkosto)
                If alkosto AndAlso _phase = 2 Then
                    SendXMLFactura()
                End If
            End If
        Catch ex As Exception
            MsgBox("Error generando QR: " & ex.Message)
        End Try

        If _ContingencyValue = 0 Or _ContingencyValue = 1 Then

            Dim print As New AmadeusLATAM.MBO.Printing.InvoicePrinting()
            Dim pdfFile As Byte()

            Dim Prefix As String
            Prefix = setPrefix(_gintTravelAgencyBranchID, Contigency)


            If ValidateToPrint(Me._DocumentNumber, Me._DocumentNumber, _gintTravelAgencyBranchID.ToString(), Prefix) Then
                pdfFile = print.GeneratePrinting(Me._DocumentId)
                Me.generateGraphicRepresentation(8, pdfFile, Contigency)
            End If
        End If

        Return True
    End Function
    Private Function GetErrorCategory(ByVal errorID As Integer) As CategoryEnun
        Dim catError As CategoryEnun
        For Each sendE As SendErrors In _SendErrors
            If sendE.ID = errorID Then
                _ErrorCode = sendE.Codigo
                If sendE.Afecta Then
                    catError = CategoryEnun.AfectaFirma
                ElseIf sendE.ContingenciaDIAN Then
                    catError = CategoryEnun.contingenciaDIANXML
                ElseIf sendE.ContingenciaPropia Then
                    catError = CategoryEnun.contingenciaPropiaXML
                ElseIf sendE.SinRespuestaDIAN Then
                    catError = CategoryEnun.sinrespuestaDIAN
                Else
                    catError = CategoryEnun.Ninguna
                End If
            End If
        Next
        Return catError
    End Function

    Private Sub LoadError()
        Dim objBasicTables As New BasicTables.clsBasicTable
        Dim dsDatos As New DataSet
        Dim sendError As SendErrors
        Try
            objBasicTables.UdlFileName = "BackOffice.udl"
            dsDatos = objBasicTables.LoadErrorForEB()
            _SendErrors = New List(Of SendErrors)
            For Each dr As DataRow In dsDatos.Tables(0).Rows
                sendError = New SendErrors
                sendError.Afecta = IIf(IsDBNull(dr("Afecta")), False, CBool(dr("Afecta")))
                sendError.Codigo = CInt(dr("Codigo"))
                sendError.ID = CInt(dr("Id"))
                sendError.ContingenciaDIAN = CBool(dr("ContingenciaDIAN"))
                sendError.ContingenciaPropia = CBool(dr("ContingenciaPropia"))
                sendError.SinRespuestaDIAN = CBool(dr("SinRespuestaDIAN"))
                sendError.Texto = dr("Texto").ToString()
                sendError.Detalle = dr("Detalle").ToString()
                _SendErrors.Add(sendError)
            Next
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            objBasicTables = Nothing
        End Try
    End Sub
    Private Function GenerateCUFEV2(odb As clsDbOperation, ByVal alkosto As Boolean, ByRef cufe As String, ByVal ContingencyValue As Integer) As Boolean
        Try
            Dim dsSupplier As DataSet = New DataSet
            Dim svcService As SvcElectronicBilling
            cufe = ""
            If alkosto Then
                If ContingencyValue = 0 Or ContingencyValue = 1 Then
                    If generateDummyCufe() Then
                        If GeneraCUFE(Me._DocumentId, Me._DocumentNumber, odb, cufe, ContingencyValue) Then
                            Return True
                        Else
                            Return False
                        End If
                    Else
                        Return False
                    End If
                Else
                    Return True
                End If
            Else
                If (establishConnection(svcService, dsSupplier)) Then
                    If generaCUFE(dsSupplier, svcService, odb, cufe) Then
                        Return True
                    Else
                        Return False
                    End If
                Else
                    Return False
                End If
            End If
            Return True
        Catch ex As Exception
            Throw ex
        End Try
    End Function
    Private Function generaCUFE(ByVal dsSupplier As DataSet, ByVal svcService As SvcElectronicBilling, odb As clsDbOperation, ByRef cufe As String) As Boolean
        Try
            DefineSupplierEB(Me._DocumentId, True, dsSupplier, svcService, odb)
            cufe = ElectronicBilling.GenerateCUFEInvoice(odb)
            Return True
        Catch ex As Exception
            Throw ex
        End Try
    End Function
    Private Sub DefineSupplierEB(ByVal documentId As Integer, ByVal invoice As Boolean, ByVal dsSupplier As DataSet, ByVal svcService As SvcElectronicBilling, odb As clsDbOperation)
        Try
            Dim supplier As Integer = 0
            If Not dsSupplier Is Nothing Then
                If dsSupplier.Tables.Count > 0 Then
                    supplier = Convert.ToInt32(dsSupplier.Tables(0).Rows(0)("FE_SupplierID"))
                    Select Case supplier
                        Case SupplierType.Alkosto
                            ElectronicBilling = New ElectronicBillingAlkosto()
                        Case SupplierType.Ptesa
                            ElectronicBilling = New ElectronicBillingMercado(svcService, documentId, invoice, dsSupplier.Tables(0), odb)
                        Case SupplierType.Innapsis
                            ElectronicBilling = New ElectronicBillingMercadoInnapsis(svcService, documentId, invoice, dsSupplier.Tables(0), odb)
                    End Select
                End If
            End If
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Public Function generateDummyCufe() As Boolean
        Dim getCufeDummy As New ClientWS
        Dim res As Boolean = False
        Try
            getCufeDummy.DummyWSPetition()
            res = True
        Catch ex As Exception
            Throw ex
        End Try
        Return res
    End Function
    Public Function GeneraCUFE(ByVal InvoiceID As Integer, ByVal numberInvoice As String, odb As clsDbOperation, ByRef cufe As String, ByVal ContingencyValue As Integer) As Boolean
        Dim dsXML As DataSet
        Dim objIntegraXML As IntegraUtil.ElectronicBillingXMLAlkosto = New ElectronicBillingXMLAlkosto()
        Dim xmlInvoice As XmlDocument
        Dim nameSpaceUrlAlkosto As String = ""
        Dim nameSpaceRootAlkosto As Integer = 1
        Dim timeOut As Integer = 5

        Dim objBasicTables As New BasicTables.clsBasicTable

        'objParameters = New Collection
        Try
            '    AddParameter("@InvoiceId", DbType.Int64, InvoiceID, ParameterDirection.Input)
            '    If _phase = 2 Then
            '        AddParameter("@Contingency", DbType.Int64, ContingencyValue, ParameterDirection.Input)
            '        odb.SPName = "FE_loadInfoInvoiceXMLAlkostoPhase2"
            '    Else
            '        odb.SPName = "FE_loadInfoInvoiceXMLAlkosto"
            '    End If


            '    odb.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            '    If odb.ExecuteSP_Tx_Result(objParameters, False) Then
            'dsXML = odb.Dataset
            'End If
            'odb = Nothing
            objBasicTables.UdlFileName = "BackOffice.udl"
            dsXML = objBasicTables.LoadXmlInvoiceToEB(_phase, InvoiceID, ContingencyValue, _DocType)

            If (ConfigurationManager.AppSettings.AllKeys.Contains("NameSpaceUrlAlkosto")) Then
                nameSpaceUrlAlkosto = ConfigurationManager.AppSettings("NameSpaceUrlAlkosto").ToString()
            End If
            If (ConfigurationManager.AppSettings.AllKeys.Contains("NameSpaceRootAlkosto")) Then
                nameSpaceRootAlkosto = Convert.ToInt32(ConfigurationManager.AppSettings("NameSpaceRootAlkosto"))
            End If
            If (ConfigurationManager.AppSettings.AllKeys.Contains("TimeOutAlkosto")) Then
                timeOut = Convert.ToInt32(ConfigurationManager.AppSettings("TimeOutAlkosto"))
            Else
                timeOut = 5
            End If
            xmlInvoice = objIntegraXML.ObtenerXML("WS_FEGENERAR", "gen", nameSpaceUrlAlkosto, dsXML, If(nameSpaceRootAlkosto.Equals(1), True, False))
            Dim GetCufe As New WebServiceSupplierEB.ClientWS
            cufe = GetCufe.CreateCUFEWS(numberInvoice, xmlInvoice, 2, timeOut, True, _phase)

            clearCufePhase2 = GetCufe.ClearCufe
            Return True
        Catch ex As Exception
            Throw ex
        End Try
    End Function

    Public Overloads Sub AddParameter(ByVal Name As String, ByVal Type As System.Data.DbType, ByVal Value As Object, ByVal Direction As System.Data.ParameterDirection) Implements IDatabase.AddParameter
        Dim oParam = New SqlClient.SqlParameter

        oParam.ParameterName = Name
        oParam.DbType = Type
        oParam.Value = Value
        oParam.Direction = Direction
        objParameters.Add(oParam)
    End Sub
    Private Function establishConnection(ByRef svcService As SvcElectronicBilling, ByRef dsSupplier As DataSet) As Boolean
        Try
            Dim supplier As Integer = 0
            Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
            objParameters = New Collection
            odb.UDLFile = "BackOffice.udl"
            odb.SPName = "FE_GetSupplierElectronicBilling"
            odb.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            odb.ExecuteSP(objParameters)
            dsSupplier = odb.Dataset

            If Not dsSupplier Is Nothing Then
                If dsSupplier.Tables.Count > 0 Then
                    supplier = Convert.ToInt32(dsSupplier.Tables(0).Rows(0)("FE_SupplierID"))
                    Select Case supplier
                        Case SupplierType.Ptesa
                            svcService = New SvcPtesa(dsSupplier.Tables(0).Rows(0)("URL").ToString(), Convert.ToInt32(dsSupplier.Tables(0).Rows(0)("TimeOutCufe")), Convert.ToInt32(dsSupplier.Tables(0).Rows(0)("TimeOutGeneral")))
                        Case SupplierType.Innapsis
                            svcService = New SvcInnapsis(dsSupplier.Tables(0).Rows(0)("URL").ToString(), dsSupplier.Tables(0).Rows(0)("headerToken").ToString(), dsSupplier.Tables(0).Rows(0)("urlToken").ToString(), Convert.ToInt32(dsSupplier.Tables(0).Rows(0)("TimeOutCufe")), Convert.ToInt32(dsSupplier.Tables(0).Rows(0)("TimeOutGeneral")))
                    End Select
                End If
            End If
            Return svcService.VerifyStatusPage()
        Catch ex As Exception
            Throw ex
        End Try
    End Function
End Class
