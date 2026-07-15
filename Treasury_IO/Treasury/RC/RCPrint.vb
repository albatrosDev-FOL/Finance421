Imports CrystalDecisions.CrystalReports.Engine
Imports System
Imports DB_Component_V2
Imports System.Drawing.Printing
Imports CrystalDecisions.Shared
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.IO

Namespace Treasury_IO
    Public Class RCPrint
        Inherits IntegraMenuUserC.ucIntegraBase
#Region " Windows Form Designer generated code "

        Public Sub New()
            MyBase.New()

            'This call is required by the Windows Form Designer.
            InitializeComponent()
            'Add any initialization after the InitializeComponent() call
        End Sub

        'Form overrides dispose to clean up the component list.
        Protected Overloads Overrides Sub Dispose(ByVal disposing As Boolean)
            If disposing Then
                If Not (components Is Nothing) Then
                    components.Dispose()
                End If
            End If
            MyBase.Dispose(disposing)
        End Sub

        'Required by the Windows Form Designer
        Private components As System.ComponentModel.IContainer

        'NOTE: The following procedure is required by the Windows Form Designer
        'It can be modified using the Windows Form Designer.  
        'Do not modify it using the code editor.
        Friend WithEvents imgListToolBar As System.Windows.Forms.ImageList
        Friend WithEvents DsRolOpcion1 As Rol.dsRolOpcion
        Friend WithEvents DsRolOpcion2 As Rol.dsRolOpcion
        Friend WithEvents Panel2 As System.Windows.Forms.Panel
        Friend WithEvents cmdPrint As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents Panel1 As System.Windows.Forms.Panel

        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.components = New System.ComponentModel.Container()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(RCPrint))
            Me.imgListToolBar = New System.Windows.Forms.ImageList(Me.components)
            Me.Panel2 = New System.Windows.Forms.Panel()
            Me.Panel1 = New System.Windows.Forms.Panel()
            Me.DsRolOpcion1 = New Rol.dsRolOpcion()
            Me.DsRolOpcion2 = New Rol.dsRolOpcion()
            Me.cmdPrint = New IntegraMenuUserC.uscIntegraBoton()
            CType(Me.DsRolOpcion1, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.DsRolOpcion2, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.SuspendLayout()
            '
            'imageList1
            '
            Me.imageList1.ImageStream = CType(resources.GetObject("imageList1.ImageStream"), System.Windows.Forms.ImageListStreamer)
            Me.imageList1.Images.SetKeyName(0, "add.png")
            Me.imageList1.Images.SetKeyName(1, "back.png")
            Me.imageList1.Images.SetKeyName(2, "cancel.png")
            Me.imageList1.Images.SetKeyName(3, "delete.png")
            Me.imageList1.Images.SetKeyName(4, "edit.png")
            Me.imageList1.Images.SetKeyName(5, "i.png")
            Me.imageList1.Images.SetKeyName(6, "next.png")
            Me.imageList1.Images.SetKeyName(7, "play.png")
            Me.imageList1.Images.SetKeyName(8, "save.png")
            Me.imageList1.Images.SetKeyName(9, "search.png")
            Me.imageList1.Images.SetKeyName(10, "settings.png")
            '
            'imgListToolBar
            '
            Me.imgListToolBar.ImageStream = CType(resources.GetObject("imgListToolBar.ImageStream"), System.Windows.Forms.ImageListStreamer)
            Me.imgListToolBar.TransparentColor = System.Drawing.Color.Transparent
            Me.imgListToolBar.Images.SetKeyName(0, "")
            Me.imgListToolBar.Images.SetKeyName(1, "")
            Me.imgListToolBar.Images.SetKeyName(2, "")
            Me.imgListToolBar.Images.SetKeyName(3, "")
            Me.imgListToolBar.Images.SetKeyName(4, "")
            Me.imgListToolBar.Images.SetKeyName(5, "")
            Me.imgListToolBar.Images.SetKeyName(6, "")
            Me.imgListToolBar.Images.SetKeyName(7, "")
            Me.imgListToolBar.Images.SetKeyName(8, "")
            Me.imgListToolBar.Images.SetKeyName(9, "")
            Me.imgListToolBar.Images.SetKeyName(10, "")
            Me.imgListToolBar.Images.SetKeyName(11, "")
            '
            'Panel2
            '
            Me.Panel2.Dock = System.Windows.Forms.DockStyle.Fill
            Me.Panel2.Location = New System.Drawing.Point(0, 0)
            Me.Panel2.Name = "Panel2"
            Me.Panel2.Size = New System.Drawing.Size(944, 387)
            Me.Panel2.TabIndex = 5
            '
            'Panel1
            '
            Me.Panel1.Dock = System.Windows.Forms.DockStyle.Bottom
            Me.Panel1.Location = New System.Drawing.Point(0, 387)
            Me.Panel1.Name = "Panel1"
            Me.Panel1.Size = New System.Drawing.Size(944, 28)
            Me.Panel1.TabIndex = 4
            '
            'DsRolOpcion1
            '
            Me.DsRolOpcion1.DataSetName = "dsRolOpcion"
            Me.DsRolOpcion1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
            '
            'DsRolOpcion2
            '
            Me.DsRolOpcion2.DataSetName = "dsRolOpcion"
            Me.DsRolOpcion2.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
            '
            'cmdPrint
            '
            Me.cmdPrint.Location = New System.Drawing.Point(668, 62)
            Me.cmdPrint.Name = "cmdPrint"
            Me.cmdPrint.Size = New System.Drawing.Size(63, 22)
            Me.cmdPrint.TabIndex = 10
            Me.cmdPrint.Text = "Ver..."
            '
            'RCPrint
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.cmdPrint)
            Me.Name = "RCPrint"
            Me.Size = New System.Drawing.Size(741, 96)
            Me.Controls.SetChildIndex(Me.cmdPrint, 0)
            CType(Me.DsRolOpcion1, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.DsRolOpcion2, System.ComponentModel.ISupportInitialize).EndInit()
            Me.ResumeLayout(False)

        End Sub

#End Region

#Region " Variables"
        Public Event Desechar(ByVal TagID As Integer)
        Private AccountNumber As String
        Private mdtTime As Date
        Private mdatSelectedDate As Date = Date.Today.AddDays(-1)
        Private mstrDefaultAccount As String
        Private mintItemNumber As Integer
        Private mintRowCount As Integer
        Private mintCustomerID As Integer = 0
        Private mintThirdPartyID As Integer = 0
        Private mintConceptID As Integer
        Private mstrVar As System.String
        Private mdecRCTotal As Decimal
        Private mintDocumentNumber As Integer
        Private mintTravelAgencyBrachId As Integer
        Private mdsDSRC As DataSet
        Private mstrRC As String
        Private mstrLocalCoin As String

        '******Sumas*****************
        Private mdecTotalBills As Decimal = 0.0
        Private mdecTotalConcepts As Decimal = 0.0
        Private mdecTotalPayment As Decimal = 0.0
        Private mdecValueToPay As Decimal = 0.0
        Private mdecRemainningPayment As Decimal

        Private mdecTotalBilling As Decimal

        '****Datasets****
        Private mdsInvoice As DataSet
        Private mdsPaymentDetail As DataSet
        Private mdsConcepts As DataSet
        Private mdsAccountMovement As DataSet
        Private mdsBalance As DataSet
        Private mdsInvoicewithBalance As DataSet
        Private mdsIssuedRC As DataSet

        Private bControlImp As Boolean 'Propiedad control impresión factura
        Private objParameters As Collection
        Const AnularRC = 254
        Private blnDelRC As Boolean
        Private mstrCoinIataCodeRC As String
        Private bManual As Boolean 'Propiedad indica impresión opción administrador

        Public Report As String
        Public strSp As String
        Public InitialNumber As String
        Public EndNumber As String
        Public Ok As Boolean
        Private dsFormts As DataSet
        Private oparams As Collection
        Private mstrNumeroRC As String

        Public Event CargarReporte(ByVal Report As Integra_Report.Integra_report.ReportDocument)
#End Region
#Region " Enumeradores"
        Public Enum TipoDepoistoEnum
            Anulado
            Aplicado
            Devuelto
        End Enum
#End Region
#Region " Propiedades"
        Public Property impManual() As Boolean  ' add epiraneque
            Get
                Return bManual
            End Get
            Set(ByVal Value As Boolean)
                bManual = Value
            End Set
        End Property
        Public Property ControlImp() As Boolean  ' add epiraneque 13/09/2006
            Get
                Return bControlImp
            End Get
            Set(ByVal Value As Boolean)
                bControlImp = Value
            End Set
        End Property
        Public Property NumeroRC() As String
            Get
                Return mstrNumeroRC
            End Get
            Set(ByVal Value As String)
                mstrNumeroRC = Value
            End Set
        End Property
#End Region

        Private Sub frmPayBiilRC_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load


            'Me.lblTituloControl.Visible = False
            'Me.tlbPrincipal.Visible = False

            Me.cmdPrint.Location = New System.Drawing.Point(8, 8)
            Me.cmdPrint.Visible = True
            Dim odb As DB_Component_V2.DataBaseCompV2.clsDbOperation
            Const INVOICEFORMAT As Integer = 1
            odb = New DB_Component_V2.DataBaseCompV2.clsDbOperation
            odb.UDLFile = System.Environment.SystemDirectory & "/databasesconnections/" & gstrBackOfficeUDLName
            oparams = New Collection
            AddParameterR("@travelagencybranchId", gintTravelAgencyBranchID, DbType.Int64)
            odb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            odb.SPName = "sp_ListRCFormats"
            If odb.ExecuteSP(oparams) Then
                dsFormts = odb.Dataset
            End If

            Dim enResult As Windows.Forms.DialogResult
            Dim ofrmPrintRC As FrmPrintRCRange
            Dim RCId As Integer
            Dim RCNumber As String
            Dim dr() As DataRow
            Dim DocId As Integer
            Dim decMonto As Decimal
            Dim strIataCoin As String
            Dim dsRC As DataSet
            Dim ImpOrg As Boolean

            ImpOrg = True






        End Sub
        Private Overloads Function AddParameterR(ByVal Name As String, ByVal Value As Object, ByVal Type As DbType)
            Dim oParam As New SqlClient.SqlParameter(Name, Value)
            oParam.DbType = Type
            oparams.Add(oParam)
        End Function
        Private Sub Search()
            Dim dsRC As New DataSet
            Dim objNewForm As New frmSearhRC
            Dim blnSearchOK As Boolean = False




            objNewForm.IssuedRC = dsRC
            objNewForm.ShowDialog()
            dsRC = objNewForm.IssuedRC
            If objNewForm.SearchOk = True Then
                Try
                    'StylesIssuedRC(dsRC)
                Catch ex As Exception
                    MsgBox("¡Imposible realizar la búsqueda!")
                End Try
            End If
            objNewForm = Nothing
        End Sub
        Private Sub AccountingDocumentNumber()
            Dim objTreasury As New Treasury.clsRC

            Try
                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.TravelAgencyBranchID = gintTravelAgencyBranchID
                objTreasury.AccountingDocumentID = 4
                mintDocumentNumber = objTreasury.LoadAccountingDocumentNumber.Tables(0).Rows(0).Item("DocumentNumber")
                mintTravelAgencyBrachId = gintTravelAgencyBranchID
            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objTreasury = Nothing
            End Try
        End Sub

        Private Function LoadReport()
            Dim objReport As New Treasury.clsTreasuryReports
            Dim rptReport As New Integra_Report.Integra_report.ReportDocument

            Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table
            rptReport.Load("..\Treasury\TreasuryReports\RC.rpt")
            tbCurrent = rptReport.Database.Tables(0)
            tbCurrent.SetDataSource(mdsDSRC.Tables(0))
            Dim objfrmReportView As frmReportView1
            objfrmReportView = New frmReportView1
            objfrmReportView.Source = rptReport
            objfrmReportView.EnableOnlyPdf = True
            objfrmReportView.Show()
            objfrmReportView = Nothing

            objReport = Nothing
        End Function

        Function LoadDataSetToFillReport()
            Dim objReport As New Treasury.clsRC

            objReport.UdlFileName = gstrBackOfficeUDLName
            objReport.DocumentNumber = CType(mstrRC, String)
            objReport.TravelAgencyBranchID = gintTravelAgencyBranchID
            mdsDSRC = objReport.ListRCToPrint

            objReport = Nothing
        End Function

        Function ReturnBankID(ByVal strString As String) As String
            Dim intPos As Integer
            Dim intLen As Integer
            Dim strBankID As String
            intPos = InStr(strString, "-")
            strBankID = Mid(strString, 1, intPos - 1)
            Return strBankID
        End Function

        Function ReturnAccountNumber(ByVal strString As String) As String
            Dim intPos As Integer
            Dim intLen As Integer
            Dim strBankID As String
            intLen = Len(strString)
            intPos = InStr(strString, "-")
            strBankID = Mid(strString, intPos + 1, intLen - intPos)
            Return strBankID
        End Function

        Function ReturnCoinIATACode(ByVal strString As String) As String
            Dim intPos As Integer
            Dim intLen As Integer
            Dim strBankID As String
            intLen = Len(strString)
            intPos = InStr(strString, "-")
            strBankID = Mid(strString, intLen - 2, 3)
            Return strBankID
        End Function
#Region "DATASETS"
        Private Sub CreatePaymentMethods()
            Dim objPaymentMethods As New Treasury.clsCreateTreassuryDatasets
            mdsPaymentDetail = objPaymentMethods.CreatePaymentMethods
            objPaymentMethods = Nothing
        End Sub

        Private Sub CreateConceptDataset()
            Dim objConcepts As New Treasury.clsCreateTreassuryDatasets
            mdsConcepts = objConcepts.ConceptsDatasetAndTP
            objConcepts = Nothing
        End Sub

        Private Sub CreateInvoiceDataset()
            Dim objInvoice As New Treasury.clsCreateTreassuryDatasets
            mdsInvoice = objInvoice.CreateInvoiceDatasetRC
            mdsInvoicewithBalance = objInvoice.CreateInvoiceDatasetRC
            objInvoice = Nothing
        End Sub

        Private Sub mCreateDataSetBalance()
            Dim objBalance As New Treasury.clsCreateTreassuryDatasets
            mdsBalance = objBalance.CreateDataSetBalance
            objBalance = Nothing
        End Sub
#End Region
        Private Sub cmdPrintInvoice_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
            LoadDataSetToFillReport()
            LoadReport()
        End Sub
        Private Function PrintReport(ByVal strInitialRC As String, ByVal strFinalRC As String, ByVal bOriginal As Boolean, Optional ByVal Report As String = "")
            Dim rptReport As New Integra_Report.Integra_report.ReportDocument
            Dim oCrParam As New CrystalDecisions.Shared.ParameterField
            Dim strReportPath As String
            Dim strReportName As String
            Dim objReportFormats As New ReportFormats.clsFormats
            Dim strMontoLetras As String
            Dim decAmount As Decimal
            Dim strCoin As String
            Dim decTRM As Decimal
            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            Dim objparameter As SqlClient.SqlParameter
            ' epiraneque  21/09/2006
            ' Ajuste para establecer conexión del reporte con la base de datos con seguridad
            Dim MyTable As CrystalDecisions.CrystalReports.Engine.Table
            Dim myLogin As CrystalDecisions.Shared.TableLogOnInfo
            Dim intPwd As Integer
            Try
                objReportFormats.UdlFileName = gstrBackOfficeUDLName
                objReportFormats.FormatTypeID = 2   'Recibo de Caja
                objReportFormats.DefaultReport = True
                objReportFormats.LoadReportFormats()

                With objReportFormats
                    strReportPath = .ReportPath
                    strReportName = .ReportName
                End With
            Catch ex As Exception
                MessageBox.Show("No se pudo cargar los datos del reporte", "Recibo de Caja", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Function
            Finally
                objReportFormats = Nothing
            End Try

            If strReportName = "rcEstandar.rpt" Then
                Dim poneCopia As Integer
                poneCopia = 0


                Dim dsRC As DataSet
                Dim objDatabaseR As New DataBaseCompV2.clsDbOperation

                objDatabaseR.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objDatabaseR.SPName = "SP_PrintRC"
                objDatabaseR.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
                objParameters = New Collection

                AddParameter("@InitialRC", DbType.String, strInitialRC, ParameterDirection.Input)
                AddParameter("@FinalRC", DbType.String, strFinalRC, ParameterDirection.Input)
                AddParameter("@BranchID", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)

                If objDatabaseR.ExecuteSP(objParameters) Then
                    dsRC = objDatabaseR.Dataset
                    Dim rReport As New Integra_Report.Integra_report.ReportDocument
                    Dim rReport1 As New ReportDocument
                    Dim rReport2 As New ReportDocument
                    Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table
                    Dim tbCurrent1 As CrystalDecisions.CrystalReports.Engine.Table
                    Dim tbCurrent2 As CrystalDecisions.CrystalReports.Engine.Table

                    rReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Treasury\rcEstandar.rpt")
                    'rReport.SetParameterValue("copin", poneCopia)
                    rReport.SetParameterValue("copin", poneCopia)

                    tbCurrent = rReport.Database.Tables(0)
                    tbCurrent.SetDataSource(dsRC.Tables(0))

                    rReport1 = rReport.OpenSubreport("Concepto")
                    tbCurrent1 = rReport1.Database.Tables(0)
                    tbCurrent1.SetDataSource(dsRC.Tables(1))

                    rReport2 = rReport.OpenSubreport("Pagos")
                    tbCurrent2 = rReport2.Database.Tables(0)
                    tbCurrent2.SetDataSource(dsRC.Tables(2))


                    RaiseEvent CargarReporte(rReport)

                    'Me.PrintViewer.ParameterFieldInfo = rReport.ParameterFields
                    'Me.PrintViewer.ReportSource = rReport

                    'Me.PrintViewer.DisplayToolbar = True
                    'Me.tabListDetail.SelectedTab = Me.Tabprint
                End If
                ' copiar el printdocument aquí
                Exit Function
            End If

            Try
                objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objParameters = New Collection

                AddParameter("@DocumentNumber", DbType.String, strInitialRC, ParameterDirection.Input)
                AddTxParameterDec("@decAmount", System.Data.SqlDbType.Decimal, 0, ParameterDirection.Output, CType(18, Byte), CType(4, Byte))
                AddParameter("@strNameCoin", DbType.String, "xxxxxxxxxxxxxxxxxxxx", ParameterDirection.InputOutput)
                AddTxParameterDec("@TRM", System.Data.SqlDbType.Decimal, 0, ParameterDirection.Output, CType(18, Byte), CType(2, Byte))

                objDatabase.SPName = "sp_AmountforRC"

                If objDatabase.ExecuteSP(objParameters) Then
                    objparameter = objParameters.Item(2)
                    decAmount = objparameter.Value
                    objparameter = objParameters.Item(3)
                    strCoin = objparameter.Value
                    objparameter = objParameters.Item(4)
                    decTRM = objparameter.Value
                Else
                    Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
                    Return False
                End If

                strCoin = strCoin.ToUpper()
                strMontoLetras = ValorLetras(decAmount, strCoin)
                rptReport.Load(Directory.GetCurrentDirectory().ToString() & strReportPath & strReportName)
                'rptReport.SetDatabaseLogon(gstrDBUser, gstrDBPassword, gstrDBServerName, gstrDBName)
                'rptReport.Refresh()
                rptReport.SetParameterValue("@InitialRC", strInitialRC)
                rptReport.SetParameterValue("@FinalRC", strFinalRC)
                rptReport.SetParameterValue("@BranchID", gintTravelAgencyBranchID)

                'epiraneque Control de impresión recibo original o copia
                'If strReportName = "RCPanturismo.rpt" Then
                rptReport.SetParameterValue("@Original", bOriginal)
                rptReport.SetParameterValue("@Manual", Me.impManual)
                'End If
                '*******************************************************************************
                If strReportName.ToLower = "rc.rpt" Then
                    rptReport.SetParameterValue("@TRM", decTRM)
                End If
                ' epiraneque  21/09/2006
                ' Ajuste para establecer conexión del reporte con la base de datos con seguridad
                intPwd = Len(gstrDBPassword)
                If intPwd > 0 Then
                    For Each MyTable In rptReport.Database.Tables
                        myLogin = MyTable.LogOnInfo
                        myLogin.ConnectionInfo.Password = gstrDBPassword
                        myLogin.ConnectionInfo.UserID = gstrDBUser
                        MyTable.ApplyLogOnInfo(myLogin)
                    Next
                End If
                '*******************************************************************************
                PrintDocument(rptReport)
            Catch ex As Exception
                MessageBox.Show("Imposible Generar Reporte", "Recibo de Caja", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try
        End Function

        Private Function PrintDocument(ByVal Report As ReportDocument)
            Dim MyTable As CrystalDecisions.CrystalReports.Engine.Table
            Dim myLogin As CrystalDecisions.Shared.TableLogOnInfo
            Dim PaperDefault As New PrintDocument
            Dim NamePaper As String
            Me.mintThirdPartyID = 0


            Dim objfrmReportView As frmReportView1
            objfrmReportView = New frmReportView1
            objfrmReportView.Source = Report
            objfrmReportView.EnableOnlyPdf = True
            objfrmReportView.Show()
            Me.Refresh()
        End Function

        Private Function SearchRCTopTen()
            Dim objSearch As New Treasury.clsRC
            Try
                objSearch.UdlFileName = gstrBackOfficeUDLName
                objSearch.ID = 3
                objSearch.TravelAgencyBranchID = gintTravelAgencyBranchID
                objSearch.DocumentNumber = 0
                objSearch.InitialDate = DateAdd(DateInterval.Day, -1, Date.Now)
                objSearch.FinalDate = DateAdd(DateInterval.Day, 1, Date.Now)

                If objSearch.SearchRC.Tables.Count > 0 Then
                    'StylesIssuedRC(objSearch.SearchRC())
                End If
            Catch ex As Exception
                MsgBox(ex.ToString)
            Finally
                objSearch = Nothing
            End Try
        End Function



        Private Function LoadThirdPartyDeposit(ByVal intDepositID As Integer, ByVal strDocument As String, ByVal TipoDeposito As TipoDepoistoEnum) As Boolean
            Dim blnResult As Boolean
            Dim objTreasury As New Treasury.Treasury.clsDeposits
            Try
                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.ID = intDepositID
                objTreasury.TravelAgencyBranchID = gintTravelAgencyBranchID

                With objTreasury
                    Select Case TipoDeposito
                        Case TipoDepoistoEnum.Anulado
                            If .LoadDepositAnulled(intDepositID, strDocument, Treasury.Treasury.clsDeposits.TipoDepositoEnum.Anulado) Then
                                blnResult = True
                            End If
                        Case TipoDepoistoEnum.Aplicado
                            If .LoadDepositAnulled(intDepositID, strDocument, Treasury.Treasury.clsDeposits.TipoDepositoEnum.Aplicado) Then
                                blnResult = True
                            End If
                        Case TipoDepoistoEnum.Devuelto
                            If .LoadDepositAnulled(intDepositID, strDocument, Treasury.Treasury.clsDeposits.TipoDepositoEnum.Devuelto) Then
                                blnResult = True
                            End If
                    End Select
                End With
            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objTreasury = Nothing
            End Try

            Return blnResult
        End Function
        Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
            Dim oParam = New SqlClient.SqlParameter

            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)
        End Function

        Private Function AddTxParameterDec(ByVal Name As String, ByVal Type As System.Data.SqlDbType, ByVal size As Integer, ByVal Direction As Data.ParameterDirection,
                  ByVal Pres As Byte, ByVal Scale As Byte)

            Dim oParam As New SqlClient.SqlParameter(Name, Type, size)
            oParam.Precision = Pres
            oParam.Scale = Scale
            oParam.Direction = Direction
            objParameters.Add(oParam)
        End Function

        ' Function PrintDocument (SOBRECARGA)
        ' Obj: Enviar a cola de impresion el reporte bajo un papel definido  
        ' report: Reporte a imprimir
        ' Paper: nombre papel a imprimir predefinido en la impresora
        Private Function PrintDocument(ByVal report As ReportDocument, ByVal Paper As Object)
            Dim PaperDefault As New PrintDocument
            Dim NamePaper As String
            NamePaper = PaperDefault.PrinterSettings.DefaultPageSettings.PaperSize.PaperName

            Dim Print As New PrintToPrint
            'Print.End_.Value = report.FormatEngine.GetLastPageNumber(New CrystalDecisions.Shared.ReportPageRequestContext) - 1
            Print.End_.Value = 1
            Print.ShowDialog()

            If Print.Ok Then
                If NamePaper = Print.PaperDefault Then
                    report.PrintOptions.PrinterName = Print.PrintDefault
                    report.PrintToPrinter(Print.copias.Value, Print.Coll.Checked, Print.Init.Value, Print.End_.Value)
                Else
                    If MsgBox("No existe el papel definido para impresión, o este no esta como defecto " & _
                        Chr(13) & "Puede que la impresion no coincida con el formato, Realmente desea imprimir al factura?", MsgBoxStyle.YesNo, "Papel No definido") = MsgBoxResult.Yes Then
                        report.PrintOptions.PrinterName = Print.PrintDefault
                        report.PrintToPrinter(Print.copias.Value, Print.Coll.Checked, Print.Init.Value, Print.End_.Value)
                    End If
                End If
            End If
        End Function

        ' Function GetPrint
        ' Obj: Obtener la impresora predeterminada en el SO 
        Private Function GetPrint() As String
            Dim pd As New PrintDocument
            Return pd.PrinterSettings.PrinterName
        End Function



        Private Sub cmdPrint_Click_1(sender As System.Object, e As System.EventArgs) Handles cmdPrint.Click
            PrintReport(Me.NumeroRC, Me.NumeroRC, True, Report)
        End Sub
    End Class
End Namespace

