Imports AmadeusApi
Imports Products
Imports DB_Component_V2
Imports CrystalDecisions.CrystalReports.Engine
Imports System.IO ' for the StreamWriter
Imports System.Text ' for the UnicodeEncoding
Imports System.Drawing.Printing
Imports CrystalDecisions.Shared
Imports System.Runtime.InteropServices
Imports FEEConfiguration
Imports System
Imports FeeCliente
Imports BackOffice.Backoffice
Imports System.Windows.Forms

Namespace Billing_IO
    Public Class frmFPrint
        Inherits IntegraMenuUserC.ucIntegraBase
#Region " Variables de Modulo"
        Private timer As Timer
        Private tipo As Integer = 0
        Private oParametro1 As Collection
        Private frmPrim As frmMain
        Private mintInvoiceID As Integer
        Private mintRowCount As Integer
        Private oParams As Collection
        Private dsProducts As DataSet
        Private dsEmployees As DataSet
        Private dsPaymentMethods As DataSet
        Const PRODUCTS As Integer = 0
        Const SUBPRODUCTS As Integer = 1
        Const PRODUCTTYPES As Integer = 2
        Private objCustomer As Customer.clsCustomer
        Private dsPNR As New Billing.dsTravelFile
        Private File() As stFile
        Private LocalCoin() As Boolean
        Private dtDepositsApplied As DataTable
        Dim dsInvoice As DataSet
        Private Details(0) As Integer
        Private FileIdIndex As Integer
        Private FDetailIndex As Integer
        Private bLoadCCenter As Boolean
        Private bLoadEmployeeId As Boolean
        Private bLoadReasonCode As Boolean
        Private oTravelFile As New Billing.clsFile
        Private ManualElement As Integer
        Private BillComplete As Boolean
        Dim MontoLetras As String
        Private objParameters As Collection
        Dim SaveReference As Boolean = False
        Private intManual As Integer
        Private TRM As Decimal
        Const DOLARES As String = "USD"
        Private strNumero As String = ""    ' add manuel
        Private strNumeroFacturaGenerada As String = ""
        Private blnDel As Boolean
        Private bControlImp As Boolean 'Propiedad control impresión factura
        Private bManual As Boolean 'Propiedad indica impresión opción administrador
        'ojh 12/06/2007
        Private bMostrarCodigoComision As Boolean
        'fin ojh
        Dim strRemarkComision As String
        Const AnularFac = 253
        Dim bFee As Boolean = False 'Indica si el usuario actual puede agregar el pago el fee automaticamente
        Const CobrarFee = 451
        Const ElaboraFacturaFechaFutura = 502
        Dim bElaboraFacturaFechaFutura As Boolean = False 'permiso para elaborar facturas con fecha futura

        'Variable Para manejar si existe cupo disponible - Req-01/V1019
        Dim CreditAvailableQuota As Boolean

        'variables para el almacenamiento de la informacion de la agencia proveedora del Fee
        Dim AgencyFeeSupplierId As Integer
        Dim AgencyFeeSupplierName As String


        Private mFechaActual As String
        Private mFacturaaTrazar As String

        Private mblnPermitirEditar As Boolean
        '24/05/2006 ojh Nueva propiedad Modificacion de Expedientes
        Public FromFile As Boolean
        Friend WithEvents DsRolOpcion1 As Rol.dsRolOpcion
        Friend WithEvents DsRolOpcion2 As Rol.dsRolOpcion
        Friend WithEvents CachedrptUniviajes1 As BackOffice.CachedrptUniviajes
        Friend WithEvents CachedrptUniviajes2 As BackOffice.CachedrptUniviajes
        Friend WithEvents CachedrptUniviajes3 As BackOffice.CachedrptUniviajes
        Friend WithEvents CachedrptUniviajes4 As BackOffice.CachedrptUniviajes
        Friend WithEvents CachedrptUniviajes5 As BackOffice.CachedrptUniviajes
        Public isTemporal As Boolean
        Public mFileIDs As ArrayList
        Public mstrCustomerIDFromFile As String

        Public Event Desechar(ByVal TagID As Integer)
        Private blnCorrecto As Boolean = True
        Private mblnEsDA As Boolean
        Friend WithEvents CachedrptUniviajes6 As BackOffice.CachedrptUniviajes
        Friend WithEvents CachedrptUniviajes7 As BackOffice.CachedrptUniviajes

        Private mintLoading As Integer

        Private intS As Integer
        Private intA As Integer
        Private mdsEm As New DataSet
        Private AgyBranchId As String

        Private ofrmPrintInvoice As frmPrintInvoiceRange

        Public InitialNumber As String
        Public EndNumber As String
        Public Ok As Boolean
        Private dsFormts As DataSet
        Private Report As String
        Private strSp As String

        Public Event CargarReporte(ByVal Report As Integra_Report.Integra_report.ReportDocument)
        Private dr() As DataRow
        Public Enum TipoMensajeEnum
            SinCupo
            Cupo1
            Cupo2
        End Enum
        Private mintTipoMensajeEnum As TipoMensajeEnum
        Friend WithEvents dgtcInvoiceId As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents dgtcAgyBranchId As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents dgtcBranch As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents dgtcState As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents dgtcValue As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents dgtcCoin As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents dgtcExpiration As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents dgtcDate As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DgtcCustomer As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DgtcNumber As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents Label3 As System.Windows.Forms.Label
        Friend WithEvents cboInvoiceFormat As System.Windows.Forms.ComboBox
        Friend WithEvents cmdok As IntegraMenuUserC.uscIntegraBoton
#End Region
#Region " Propiedades"
        Public Property EsDA() As Boolean
            Get
                Return mblnEsDA
            End Get
            Set(ByVal Value As Boolean)
                mblnEsDA = Value
            End Set
        End Property
        Public Property ManejoCupo() As TipoMensajeEnum
            Get
                Return mintTipoMensajeEnum
            End Get
            Set(ByVal Value As TipoMensajeEnum)
                mintTipoMensajeEnum = Value
            End Set
        End Property
        Public Property Correcto() As Boolean
            Get
                Return blnCorrecto
            End Get
            Set(ByVal Value As Boolean)
                blnCorrecto = Value
            End Set
        End Property
        Public Property NumeroFacturaGenerada() As String
            Get
                Return strNumeroFacturaGenerada
            End Get
            Set(ByVal Value As String)
                strNumeroFacturaGenerada = Value
            End Set
        End Property
        Public Property CustomerDocNumberFromFile As String
            Get
                Return mstrCustomerIDFromFile
            End Get
            Set(value As String)
                mstrCustomerIDFromFile = value
            End Set
        End Property
        Public Property FileIDs() As ArrayList
            Get
                Return mFileIDs
            End Get
            Set(ByVal Value As ArrayList)
                mFileIDs = Value

            End Set
        End Property


        Public Property Numero() As String  ' add manuel
            Get
                Return strNumero
            End Get
            Set(ByVal Value As String)
                strNumero = Value
            End Set
        End Property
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
        Public Property Manual() As Integer
            Get
                Return intManual
            End Get
            Set(ByVal Value As Integer)
                intManual = Value
            End Set
        End Property

        Private SearchOK As Boolean
#End Region
#Region " Estructuras"
        Public Structure stFile

            Private frmPrim As frmMain
            Dim Id As Integer
            Dim State As FileState
            Dim BillComplete As Boolean
            Dim Details As Object
        End Structure
#End Region
#Region " Enumeradores"
        Public Enum FileState
            InMemory
            Saved
        End Enum
#End Region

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
        Friend WithEvents ttAdvanceSearch As System.Windows.Forms.ToolTip
        Friend WithEvents imgListToolBar As System.Windows.Forms.ImageList

        '<System.Diagnostics.DebuggerStepThrough()>
        Private Sub InitializeComponent()
            Me.components = New System.ComponentModel.Container()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmFPrint))
            Me.imgListToolBar = New System.Windows.Forms.ImageList(Me.components)
            Me.ttAdvanceSearch = New System.Windows.Forms.ToolTip(Me.components)
            Me.DsRolOpcion1 = New Rol.dsRolOpcion()
            Me.DsRolOpcion2 = New Rol.dsRolOpcion()
            Me.CachedrptUniviajes1 = New BackOffice.CachedrptUniviajes()
            Me.CachedrptUniviajes2 = New BackOffice.CachedrptUniviajes()
            Me.CachedrptUniviajes3 = New BackOffice.CachedrptUniviajes()
            Me.CachedrptUniviajes4 = New BackOffice.CachedrptUniviajes()
            Me.CachedrptUniviajes5 = New BackOffice.CachedrptUniviajes()
            Me.CachedrptUniviajes6 = New BackOffice.CachedrptUniviajes()
            Me.CachedrptUniviajes7 = New BackOffice.CachedrptUniviajes()
            Me.dgtcInvoiceId = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.dgtcAgyBranchId = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.dgtcBranch = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.dgtcState = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.dgtcValue = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.dgtcCoin = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.dgtcExpiration = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.dgtcDate = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DgtcCustomer = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DgtcNumber = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.Label3 = New IntegraMenuUserC.uscLabel()
            Me.cboInvoiceFormat = New System.Windows.Forms.ComboBox()
            Me.cmdok = New IntegraMenuUserC.uscIntegraBoton()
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
            'dgtcInvoiceId
            '
            Me.dgtcInvoiceId.Format = ""
            Me.dgtcInvoiceId.FormatInfo = Nothing
            Me.dgtcInvoiceId.Width = 0
            '
            'dgtcAgyBranchId
            '
            Me.dgtcAgyBranchId.Format = ""
            Me.dgtcAgyBranchId.FormatInfo = Nothing
            Me.dgtcAgyBranchId.ReadOnly = True
            Me.dgtcAgyBranchId.Width = 0
            '
            'dgtcBranch
            '
            Me.dgtcBranch.Alignment = System.Windows.Forms.HorizontalAlignment.Center
            Me.dgtcBranch.Format = ""
            Me.dgtcBranch.FormatInfo = Nothing
            Me.dgtcBranch.HeaderText = "Sucursal"
            Me.dgtcBranch.ReadOnly = True
            Me.dgtcBranch.Width = 200
            '
            'dgtcState
            '
            Me.dgtcState.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.dgtcState.Format = ""
            Me.dgtcState.FormatInfo = Nothing
            Me.dgtcState.HeaderText = "Estado Doc."
            Me.dgtcState.Width = 70
            '
            'dgtcValue
            '
            Me.dgtcValue.Alignment = System.Windows.Forms.HorizontalAlignment.Center
            Me.dgtcValue.Format = "###,###,###.00"
            Me.dgtcValue.FormatInfo = Nothing
            Me.dgtcValue.HeaderText = "Valor Total"
            Me.dgtcValue.Width = 80
            '
            'dgtcCoin
            '
            Me.dgtcCoin.Alignment = System.Windows.Forms.HorizontalAlignment.Center
            Me.dgtcCoin.Format = ""
            Me.dgtcCoin.FormatInfo = Nothing
            Me.dgtcCoin.HeaderText = "Moneda"
            Me.dgtcCoin.Width = 60
            '
            'dgtcExpiration
            '
            Me.dgtcExpiration.Alignment = System.Windows.Forms.HorizontalAlignment.Center
            Me.dgtcExpiration.Format = ""
            Me.dgtcExpiration.FormatInfo = Nothing
            Me.dgtcExpiration.HeaderText = "Vencimiento"
            Me.dgtcExpiration.Width = 120
            '
            'dgtcDate
            '
            Me.dgtcDate.Alignment = System.Windows.Forms.HorizontalAlignment.Center
            Me.dgtcDate.Format = ""
            Me.dgtcDate.FormatInfo = Nothing
            Me.dgtcDate.HeaderText = "Fecha"
            Me.dgtcDate.Width = 120
            '
            'DgtcCustomer
            '
            Me.DgtcCustomer.Format = ""
            Me.DgtcCustomer.FormatInfo = Nothing
            Me.DgtcCustomer.HeaderText = "Nombre Cliente"
            Me.DgtcCustomer.Width = 150
            '
            'DgtcNumber
            '
            Me.DgtcNumber.Alignment = System.Windows.Forms.HorizontalAlignment.Center
            Me.DgtcNumber.Format = ""
            Me.DgtcNumber.FormatInfo = Nothing
            Me.DgtcNumber.HeaderText = "Factura No."
            Me.DgtcNumber.Width = 75
            '
            'Label3
            '
            Me.Label3.BackColor = System.Drawing.SystemColors.MenuHighlight
            Me.Label3.Location = New System.Drawing.Point(1, 62)
            Me.Label3.Name = "Label3"
            Me.Label3.Size = New System.Drawing.Size(47, 18)
            Me.Label3.TabIndex = 10
            Me.Label3.Text = "Formato:"
            '
            'cboInvoiceFormat
            '
            Me.cboInvoiceFormat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboInvoiceFormat.DropDownWidth = 150
            Me.cboInvoiceFormat.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.0!)
            Me.cboInvoiceFormat.Location = New System.Drawing.Point(49, 62)
            Me.cboInvoiceFormat.Name = "cboInvoiceFormat"
            Me.cboInvoiceFormat.Size = New System.Drawing.Size(95, 20)
            Me.cboInvoiceFormat.TabIndex = 8
            '
            'cmdok
            '
            Me.cmdok.Location = New System.Drawing.Point(147, 60)
            Me.cmdok.Name = "cmdok"
            Me.cmdok.Size = New System.Drawing.Size(33, 23)
            Me.cmdok.TabIndex = 9
            Me.cmdok.Text = "Ver"
            '
            'frmFPrint
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.Label3)
            Me.Controls.Add(Me.cboInvoiceFormat)
            Me.Controls.Add(Me.cmdok)
            Me.Name = "frmFPrint"
            Me.Size = New System.Drawing.Size(901, 91)
            Me.Controls.SetChildIndex(Me.cmdok, 0)
            Me.Controls.SetChildIndex(Me.cboInvoiceFormat, 0)
            Me.Controls.SetChildIndex(Me.Label3, 0)
            CType(Me.DsRolOpcion1, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.DsRolOpcion2, System.ComponentModel.ISupportInitialize).EndInit()
            Me.ResumeLayout(False)

        End Sub
#End Region
        'Public Sub LoadInvoice()
        '    If btnConfirmar_Click() Then
        '        PopulateInvoiceList(dsInvoice.Tables(0))
        '        Me.Button1.PerformClick()
        '    End If


        'End Sub

        Private Function btnConfirmar_Click() As Boolean
            Dim oinvoice As New Billing.clsInvoice
            Dim blnResult As Boolean
            oinvoice.UdlFileName = gstrBackOfficeUDLName
            oinvoice.TravelAgencyBranchId = gintTravelAgencyBranchID
            oinvoice.Number = Me.NumeroFacturaGenerada
            Me.dsInvoice = oinvoice.LIST(False)
            If dsInvoice.Tables(0).Rows.Count = 0 Then
                'MessageBox.Show("Factura no Encontrada", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                blnResult = False
            Else
                blnResult = True
            End If
            Return blnResult
        End Function
        Private Sub frmCustomer_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Me.mFechaActual = DateAndTime.Now.Year & DateAndTime.Now.Month & DateAndTime.Now.Day
            ManualElement = 10000
            Me.Cursor = Cursors.WaitCursor
            Try
                'Call LoadParameters()
            Catch ex As Exception
                Dim exe As New IntegraExceptions.clsException
                exe.SaveException(ex.Message.ToString, ex.StackTrace.ToString, System.Reflection.MethodInfo.GetCurrentMethod.Name, "", ex.Source.ToString)
                MessageBox.Show("Imposible cargar formulario" & vbNewLine & ex.Message, "Carga de formulario", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try
            Me.Cursor = Cursors.Default


            Me.Label3.Location = New System.Drawing.Point(0, 8)
            Me.cboInvoiceFormat.Location = New System.Drawing.Point(64, 8)
            Me.cmdok.Location = New System.Drawing.Point(158, 8)

            Dim odb As DB_Component_V2.DataBaseCompV2.clsDbOperation
            Const INVOICEFORMAT As Integer = 1
            'Dim dsFormts As DataSet
            odb = New DB_Component_V2.DataBaseCompV2.clsDbOperation
            odb.UDLFile = System.Environment.SystemDirectory & "/databasesconnections/" & gstrBackOfficeUDLName
            oParams = New Collection
            AddParameter("@travelagencybranchId", gintTravelAgencyBranchID, DbType.Int64)

            odb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            odb.SPName = "sp_ListInvoiceFormats"
            If odb.ExecuteSP(oParams) Then
                dsFormts = odb.Dataset
                cboInvoiceFormat.DisplayMember = "FormatName"
                cboInvoiceFormat.ValueMember = "ReportName"
                cboInvoiceFormat.DataSource = dsFormts.Tables(0)
            End If

            'Me.txtFromNumber.Text = Me.InitialNumber
            'Me.txttoNumber.Text = Me.EndNumber







            timer = New Timer()
            timer.Interval = 1

            AddHandler timer.Tick, AddressOf timer_Click

            timer.Start()


        End Sub
        Private Sub timer_Click(s As Object, eventarg As EventArgs)

            DirectCast(s, Timer).Stop()
            If btnConfirmar_Click() Then
                PopulateInvoiceList(dsInvoice.Tables(0))
                'Me.Imprimir()
            End If


        End Sub
#Region "ToolBar"
        Private Sub PopulateInvoiceList(ByVal dtInvoice As DataTable)
            'Me.grdListInvoice.DataSource = dtInvoice
            'With grdListInvoice.TableStyles(0)
            '    .MappingName = dsInvoice.Tables(0).TableName
            '    .GridColumnStyles(0).MappingName = "InvoiceNumber"
            '    .GridColumnStyles(1).MappingName = "Nombre"
            '    .GridColumnStyles(2).MappingName = "Invoicedate"
            '    .GridColumnStyles(3).MappingName = "ExpirationDate"
            '    .GridColumnStyles(4).MappingName = "CoinIATACode"
            '    .GridColumnStyles(5).MappingName = "InvoiceValue"
            '    .GridColumnStyles(6).MappingName = "Estado"
            '    .GridColumnStyles(7).MappingName = "TravelAgencyBranchName"
            '    .GridColumnStyles(8).MappingName = "TravelAgyBranchId"
            '    .GridColumnStyles(9).MappingName = "InvoiceId"
            'End With
        End Sub
#End Region

        Private Function PrintReference(ByVal ReferenceID As Integer, ByVal Monto As String)
            Dim rptReport As New Integra_Report.Integra_report.ReportDocument
            Dim MyTable As CrystalDecisions.CrystalReports.Engine.Table
            Dim myLogin As CrystalDecisions.Shared.TableLogOnInfo
            Dim oCrParam As New CrystalDecisions.Shared.ParameterField
            'application.LocalUserAppDataPath
            Try
                rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Billing\rptReferenceReport.rpt")
                rptReport.SetDatabaseLogon(gstrDBUser, gstrDBPassword, gstrDBServerName, gstrDBName)

                rptReport.Refresh()
                rptReport.SetParameterValue("ReferenceId", ReferenceID)
                rptReport.SetParameterValue("MontoLetras", Monto)
            Catch ex As Exception
                MessageBox.Show("Imposible Generar Reporte", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try

            For Each MyTable In rptReport.Database.Tables
                myLogin = MyTable.LogOnInfo
                myLogin.ConnectionInfo.Password = gstrDBPassword
                myLogin.ConnectionInfo.UserID = gstrDBUser
                MyTable.ApplyLogOnInfo(myLogin)
            Next

            Dim objfrmReportView As frmReportView
            objfrmReportView = New frmReportView
            'objfrmReportView.MdiParent = Me.MdiParent
            objfrmReportView.Source = rptReport
            objfrmReportView.EnableOnlyPdf = True
            ' 'objfrmReportView.crvReportView.RefreshReport()
            objfrmReportView.Show()
        End Function

        Private Function ValidateInvoiceNumber() As Boolean
            Dim oinv As New Billing.clsInvoice
            oinv.TravelAgencyBranchId = gintTravelAgencyBranchID
            oinv.UdlFileName = gstrBackOfficeUDLName
            If Not oinv.DuplicateInvoiceNumber(1) Then
                Return True
            Else
                Return False
            End If

            Return True
        End Function

        Private Function ValidateStockTikets() As Boolean
            Dim dr As DataRow
            Dim strserie As String
            Dim strnumber As String
            Dim intSupplier As Integer
            Dim drows() As DataRow
            Dim drowsTicket() As DataRow
            Dim SubProductType As Integer
            Dim bNational As Boolean
            Dim bVoucher As Boolean
            Dim bresult As Boolean
            Const INPROCESS As Integer = 5
            Const FACTURADO As Int16 = 1
            Const PORFACTURAR As Integer = 2
            Dim SubProductId As Integer
            Dim drTicket() As DataRow

            bresult = True
            For Each dr In dsPNR.Tables("FileDetails").Rows
                drows = dsProducts.Tables(PRODUCTS).Select("Id=" & dr.Item("ProductId"))
                SubProductType = drows(0).Item("ProductTypeId")
                drowsTicket = dsPNR.Tables("Ticket").Select("Element=" & dr.Item("Element"))
                SubProductId = dr.Item("ProductId")

                If drowsTicket.GetLength(0) > 0 Then
                    If (SubProductType <= 2) Or (SubProductType = 4) Then

                        'CAMBIO ANGELINA GARCIA, AJUSTE DE LA BOBLE FACTURACION

                        If SubProductType = 1 Then
                            bNational = True
                        Else
                            bNational = False
                        End If
                        If SubProductType = 4 Then
                            bVoucher = True
                        Else
                            bVoucher = False
                        End If

                        If Not drowsTicket(0).Item("Iselectronic") Then
                            strserie = Mid(dr.Item("AmadeusValidationValue"), 1, 4)
                            strnumber = Mid(dr.Item("AmadeusValidationValue"), 6)
                            intSupplier = dr.Item("SupplierId")

                            'If SubProductType = 1 Then
                            '    bNational = True
                            'Else
                            '    bNational = False
                            'End If
                            'If SubProductType = 4 Then
                            '    bVoucher = True
                            'Else
                            '    bVoucher = False
                            'End If

                            If IsTicketInStock(strserie, strnumber, intSupplier, FACTURADO, bNational, bVoucher) Then
                                MessageBox.Show("El tiquete " & dr.Item("AmadeusValidationValue") & "  se encuentra facturado", "Stock", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                bresult = False
                                Exit Function
                            Else
                                If Not IsTicketInStock(strserie, strnumber, intSupplier, PORFACTURAR, bNational, bVoucher) _
                                                    And Not IsTicketInStock(strserie, strnumber, intSupplier, INPROCESS, bNational, bVoucher) Then
                                    MessageBox.Show("El tiquete " & dr.Item("AmadeusValidationValue") & " no se encontro en el Stock", "Stock", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                    bresult = False
                                    Exit Function
                                End If
                            End If
                        Else
                            strserie = Mid(dr.Item("AmadeusValidationValue"), 1, 4)
                            strnumber = Mid(dr.Item("AmadeusValidationValue"), 6)
                            intSupplier = dr.Item("SupplierId")
                            If IsTicketInStock(strserie, strnumber, intSupplier, FACTURADO, bNational) Then
                                MessageBox.Show("El tiquete " & dr.Item("AmadeusValidationValue") & "  se encuentra facturado", "Stock", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                bresult = False
                                Exit Function
                            End If
                        End If
                        'If VerifyTAByTravelAgyBranch() And (SubProductType <= 2) Then
                        '    drTicket = dsPNR.Tables("FileDetails").Select("AmadeusValidationValue ='" & strserie & "*" & strnumber & "'")
                        '    If drTicket.Length > 0 Then
                        '        If Mid(dr.Item("AmadeusValidationValue"), 5, 1) = "*" Then
                        '            If ValidateTA(strserie, strnumber, SubProductId) Then
                        '                bresult = True
                        '            Else
                        '                bresult = False
                        '                Exit Function
                        '            End If
                        '        End If
                        '    Else
                        '        MessageBox.Show("Debe existir el producto 'Tarifa Administrativa' para el documento: " & strserie & "-" & strnumber)
                        '        bresult = False
                        '        Exit Function
                        '    End If
                        'End If
                    End If
                Else
                    'If VerifyTAByTravelAgyBranch() And (SubProductType <= 2) Then
                    '    If Mid(dr.Item("AmadeusValidationValue"), 5, 1) = "*" Then
                    '        If ValidateTA(strserie, strnumber, SubProductId) Then
                    '            bresult = True
                    '        Else
                    '            MessageBox.Show("Debe existir el producto 'Tarifa Administrativa' para el documento: " & strserie & "-" & strnumber)
                    '            bresult = False
                    '            Exit Function
                    '        End If
                    '    End If
                    'End If
                End If
            Next
            Return bresult
        End Function

        Private Function IsTicketInStock(ByVal SERIE As String, _
                                         ByVal NUMERO As String, _
                                         ByVal Supplier As Integer, _
                                         ByVal STATE As Integer, ByVal National As Boolean) As Boolean
            Dim oTicket As New clsTicket

            oTicket.UDLFileName = gstrBackOfficeUDLName
            oTicket.Serie = Trim(SERIE)
            oTicket.Number = Trim(NUMERO)
            oTicket.National = National
            oTicket.StateId = STATE
            oTicket.TravelAgencyBranchID = gintTravelAgencyBranchID
            oTicket.SupplierId = Supplier

            Return oTicket.ExistInStock
        End Function

        Private Function IsTicketInStock(ByVal SERIE As String, ByVal NUMERO As String, _
                      ByVal Supplier As Integer, ByVal STATE As Integer, ByVal National As Boolean, ByVal IsVoucher As Boolean) As Boolean
            Dim oTicket As New clsTicket

            oTicket.UDLFileName = gstrBackOfficeUDLName
            oTicket.Serie = Trim(SERIE)
            oTicket.Number = Trim(NUMERO)
            oTicket.National = National
            oTicket.StateId = STATE
            oTicket.TravelAgencyBranchID = gintTravelAgencyBranchID
            oTicket.SupplierId = Supplier
            oTicket.Voucher = IsVoucher

            Return oTicket.ExistInStock
        End Function
        Private Overloads Function AddParameter(ByVal Name As String, ByVal Value As Object, ByVal Type As DbType)
            Dim oParam As New SqlClient.SqlParameter(Name, Value)
            oParam.DbType = Type
            oParams.Add(oParam)

        End Function
        Private Sub GeneraQR(InitialInvoiceNumber As String, EndInvoiceNumber As String, AgyBranchId As String)
            Dim oInvoice As New Billing.clsInvoice
            Dim rptReport As New Integra_Report.Integra_report.ReportDocument
            Dim oCrParam As New CrystalDecisions.Shared.ParameterField
            Dim MyTable As CrystalDecisions.CrystalReports.Engine.Table
            Dim myLogin As CrystalDecisions.Shared.TableLogOnInfo
            Dim crParamDefs As CrystalDecisions.Shared.ParameterFields
            Dim crParamDef As CrystalDecisions.Shared.ParameterFields
            Dim Parametros As String

            Dim dsQR As New DataSet
            Dim objDatabase_QR As New DataBaseCompV2.clsDbOperation

            objDatabase_QR.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase_QR.SPName = "sp_QRFacturaEstandar"
            objDatabase_QR.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            objParameters = New Collection

            AddParameter("@InvoiceIni", DbType.String, InitialInvoiceNumber, ParameterDirection.Input)
            AddParameter("@InvoiceFin", DbType.String, EndInvoiceNumber, ParameterDirection.Input)
            AddParameter("@TravelAgyBranchId", DbType.Int32, AgyBranchId, ParameterDirection.Input)
            Dim QR As New Integra_Base.Integra_Base.QRCode
            If objDatabase_QR.ExecuteSP(objParameters) Then
                dsQR = objDatabase_QR.Dataset
                Dim row As DataRow
                Dim strFac As String
                strFac = ""
                If Directory.Exists(Directory.GetCurrentDirectory().ToString() & "\CodeQR\") Then
                    System.IO.Directory.Delete(Directory.GetCurrentDirectory().ToString() & "\CodeQR\", vbYes)
                End If
                Directory.CreateDirectory(Directory.GetCurrentDirectory().ToString() & "\CodeQR\")

                For Each row In dsQR.Tables(0).Rows
                    'CJaramillo - Solo se genera el QR en caso de tenerlo
                    If Not String.IsNullOrEmpty(row.Item("CodeQR")) Then
                        'Dim CUFE As String
                        'Dim ClearCUFE As String
                        'ClearCUFE = oInvoice.GeneraClearCUFE(row.Item("InvoiceId"))
                        'CUFE = oInvoice.GeneraCUFE(row.Item("InvoiceId")) 'llamado 2
                        'oInvoice.GeneraQR(row.Item("InvoiceId"), CUFE, ClearCUFE) 'llamado 2
                        QR.GetImageCodeQR(row.Item("CodeQR"), row.Item("InvoiceNumber"), Directory.GetCurrentDirectory().ToString() & "\CodeQR\")
                    End If
                    'Antes
                    'QR.GetImageCodeQR(row.Item("CodeQR"), row.Item("InvoiceNumber"), Directory.GetCurrentDirectory().ToString() & "\CodeQR\")
                Next
            End If

        End Sub

        Private Function PrintInvoice(ByVal InvoiceID As Integer, ByVal Monto As String, ByVal vOriginal As Boolean)
            Dim rptReport As New Integra_Report.Integra_report.ReportDocument
            Dim MyTable As CrystalDecisions.CrystalReports.Engine.Table
            Dim myLogin As CrystalDecisions.Shared.TableLogOnInfo
            'solo aquí entran las resumida
            Dim blnResumen As Boolean
            Dim Parametros As String
            Parametros = InvoiceID.ToString + " " + Monto + " "
            blnResumen = False
            GeneraQR(GetInvoice(InvoiceID), GetInvoice(InvoiceID), gintTravelAgencyBranchID.ToString)
            If Me.tipo = 1 Then     ' resumida

                blnResumen = True
                '''''''''''''''''''''''''''''''''''''''''''''''''
                Dim IsADO As Boolean = False
                Dim strSP As String = "                                    "
                Dim strReportName As String = "                                       "
                Dim strReportPath As String = "                                        "

                Dim objDatabase9 As New DB_Component_V2.DataBaseCompV2.clsDbOperation
                objDatabase9.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objDatabase9.SPName = "sp_GetDocumentFormat"
                objDatabase9.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
                objParameters = New Collection

                AddParameter("@intTravelAgencyBranchId", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)
                AddParameter("@intFormatTypeId", DbType.Int32, 12, ParameterDirection.Input)
                AddParameter("@strReportPath", DbType.String, strReportPath, ParameterDirection.InputOutput)
                AddParameter("@strSP", DbType.String, strSP, ParameterDirection.InputOutput)
                AddParameter("@strReportName", DbType.String, strReportName, ParameterDirection.InputOutput)
                AddParameter("@bitIsADO", DbType.Boolean, IsADO, ParameterDirection.InputOutput)

                If objDatabase9.ExecuteSP(objParameters) Then

                    strReportPath = objParameters.Item(3).value()
                    strSP = objParameters.Item(4).value()
                    strReportName = objParameters.Item(5).value()
                    IsADO = objParameters.Item(6).value()

                    If strReportName = "NO" Then   ' no existe formato

                        Dim oCrParam As New CrystalDecisions.Shared.ParameterField
                        Try
                            rptReport.SetParameterValue("PicturePath", Directory.GetCurrentDirectory().ToString() & "\CodeQR\CodeQR")
                            rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Billing\rptInvoiceReportResumen.rpt")
                            rptReport.SetDatabaseLogon(gstrDBUser, gstrDBPassword, gstrDBServerName, gstrDBName)
                            rptReport.Refresh()
                            rptReport.SetParameterValue("InvoiceId", InvoiceID)
                            rptReport.SetParameterValue("MontoLetras", Monto)
                            'epiraneque control de impresión factura en original o copia, 13/09/2006
                            rptReport.SetParameterValue("Original", vOriginal)

                        Catch ex As Exception
                            Dim exe As New IntegraExceptions.clsException
                            exe.SaveException(ex.Message.ToString, ex.StackTrace.ToString, System.Reflection.MethodInfo.GetCurrentMethod.Name, Parametros, ex.Source.ToString)

                            MessageBox.Show("Imposible Generar Reporte", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        End Try
                        For Each MyTable In rptReport.Database.Tables
                            myLogin = MyTable.LogOnInfo
                            myLogin.ConnectionInfo.Password = gstrDBPassword
                            myLogin.ConnectionInfo.UserID = gstrDBUser
                            MyTable.ApplyLogOnInfo(myLogin)
                        Next

                        PrintDocument(rptReport)


                    Else    ' es resummida y tiene formato

                        If IsADO Then

                            Dim objDatabase8 As New DB_Component_V2.DataBaseCompV2.clsDbOperation
                            objDatabase8.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                            objDatabase8.SPName = strSP
                            objDatabase8.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
                            objParameters = New Collection
                            AddParameter("@intInvoiceId", DbType.Int32, InvoiceID, ParameterDirection.Input)
                            Dim dsFac As DataSet

                            If objDatabase8.ExecuteSP(objParameters) Then

                                dsFac = objDatabase8.Dataset
                                Dim row As DataRow
                                Dim strFac As String
                                Dim strMoneda As String
                                Dim MontoLetras As String
                                strFac = ""

                                For Each row In dsFac.Tables(0).Rows
                                    If row.Item("InvoiceNumber") <> strFac Then
                                        strMoneda = row.Item("CoinIATACode")
                                        strFac = row.Item("InvoiceNumber")
                                        MontoLetras = ValorLetras(row.Item("totFactura"), strMoneda)
                                    End If
                                    row.BeginEdit()
                                    row.Item("Monto") = MontoLetras
                                    row.EndEdit()
                                Next

                                Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table
                                rptReport.Load(
                                    Application.StartupPath & strReportPath & strReportName)

                                tbCurrent = rptReport.Database.Tables(0)
                                tbCurrent.SetDataSource(dsFac.Tables(0))
                                For Each MyTable In rptReport.Database.Tables
                                    myLogin = MyTable.LogOnInfo
                                    myLogin.ConnectionInfo.Password = gstrDBPassword
                                    myLogin.ConnectionInfo.UserID = gstrDBUser
                                    MyTable.ApplyLogOnInfo(myLogin)
                                Next
                                PrintDocument(rptReport)
                            End If

                        Else    '' tiene formato, no es ado

                            Dim oCrParam As New CrystalDecisions.Shared.ParameterField
                            'application.LocalUserAppDataPath
                            Try
                                rptReport.SetParameterValue("PicturePath", Directory.GetCurrentDirectory().ToString() & "\CodeQR\CodeQR")
                                rptReport.Load(Directory.GetCurrentDirectory().ToString() & strReportPath & strReportName)
                                rptReport.SetDatabaseLogon(gstrDBUser, gstrDBPassword, gstrDBServerName, gstrDBName)
                                'rptReport.Refresh()
                                rptReport.SetParameterValue("@InvoiceId", InvoiceID)
                                rptReport.SetParameterValue("@TravelAgyBranchId", gintTravelAgencyBranchID)
                                rptReport.SetParameterValue("@MontoLetras", Monto)
                            Catch ex As Exception
                                Dim exe As New IntegraExceptions.clsException
                                exe.SaveException(ex.Message.ToString, ex.StackTrace.ToString, System.Reflection.MethodInfo.GetCurrentMethod.Name, Parametros, ex.Source.ToString)

                                MessageBox.Show("Imposible Generar Reporte", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                            End Try
                            For Each MyTable In rptReport.Database.Tables
                                myLogin = MyTable.LogOnInfo
                                myLogin.ConnectionInfo.Password = gstrDBPassword
                                myLogin.ConnectionInfo.UserID = gstrDBUser
                                MyTable.ApplyLogOnInfo(myLogin)
                            Next
                            PrintDocument(rptReport)

                        End If  '' fin isado

                    End If      '' fin strReportName = "NO" (es resummida y tiene formato)

                End If      '' fin objDatabase9


                ''''''''''''''''''''''''''''''''''''''''''
                Dim objDatabase1 As New DataBaseCompV2.clsDbOperation
                Dim dsRemision As New DataSet

                objDatabase1.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objDatabase1.SPName = "sp_InvoiceSummarized"

                objDatabase1.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
                objParameters = New Collection

                AddParameter("@intBillID", DbType.Int32, InvoiceID, ParameterDirection.Input)

                If objDatabase1.ExecuteSP(objParameters) Then

                    dsRemision = objDatabase1.Dataset

                    Dim rptReport1 As New Integra_Report.Integra_report.ReportDocument
                    Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table

                    rptReport1.Load(
                        Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Billing\rptRemision.rpt")

                    tbCurrent = rptReport1.Database.Tables(0)
                    tbCurrent.SetDataSource(dsRemision.Tables(0))
                    For Each MyTable In rptReport1.Database.Tables
                        myLogin = MyTable.LogOnInfo
                        myLogin.ConnectionInfo.Password = gstrDBPassword
                        myLogin.ConnectionInfo.UserID = gstrDBUser
                        MyTable.ApplyLogOnInfo(myLogin)
                    Next
                    Dim objfrmReportView1 As frmReportView
                    objfrmReportView1 = New frmReportView

                    objfrmReportView1.MdiParent = frmPrim
                    objfrmReportView1.Source = rptReport1
                    objfrmReportView1.EnableOnlyPdf = True
                    objfrmReportView1.Show()
                    objfrmReportView1 = Nothing
                End If


            Else      ''  final de la resumida

                '''''''''''''''''''''''''   fin  manuel
                '' If blnResumen = False Then  ' manuel

                Dim oCrParam As New CrystalDecisions.Shared.ParameterField
                'application.LocalUserAppDataPath
                Try
                    Dim odb As DB_Component_V2.DataBaseCompV2.clsDbOperation
                    Dim drrows() As DataRow
                    Dim strReportName As String

                    ' add manuel
                    Dim IsADO As Boolean
                    Dim strSP As String

                    Const INVOICEFORMAT As Integer = 1
                    Dim dsFormts As DataSet
                    odb = New DB_Component_V2.DataBaseCompV2.clsDbOperation
                    odb.UDLFile = System.Environment.SystemDirectory & "/databasesconnections/" & gstrBackOfficeUDLName
                    oParams = New Collection
                    AddParameter("@travelagencybranchId", gintTravelAgencyBranchID, DbType.Int64)

                    odb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
                    odb.SPName = "sp_ListInvoiceFormats"
                    If odb.ExecuteSP(oParams) Then
                        dsFormts = odb.Dataset
                        drrows = dsFormts.Tables(0).Select("Default=1")
                        If drrows.GetLength(0) > 0 Then
                            strReportName = drrows(0).Item("Reportname")

                            ' add manuel
                            IsADO = drrows(0).Item("IsADO")
                            'strSP = drrows(0).Item("sp")
                        End If
                    End If

                    If IsADO = False Then
                        rptReport.SetParameterValue("PicturePath", Directory.GetCurrentDirectory().ToString() & "\CodeQR\CodeQR")
                        rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Billing\" & strReportName)
                        rptReport.SetDatabaseLogon(gstrDBUser, gstrDBPassword, gstrDBServerName, gstrDBName)
                        rptReport.Refresh()
                        rptReport.SetParameterValue("@InitialInvoiceNumber", GetInvoice(InvoiceID))
                        rptReport.SetParameterValue("@EndInvoiceNumber", GetInvoice(InvoiceID))
                        rptReport.SetParameterValue("@travelagencybranchId", gintTravelAgencyBranchID.ToString)
                        'epiraneque Control de impresión factura en original o copia, 13/09/2006
                        rptReport.SetParameterValue("@Original", vOriginal)
                        For Each MyTable In rptReport.Database.Tables
                            myLogin = MyTable.LogOnInfo
                            myLogin.ConnectionInfo.Password = gstrDBPassword
                            myLogin.ConnectionInfo.UserID = gstrDBUser
                            MyTable.ApplyLogOnInfo(myLogin)
                        Next

                        PrintDocument(rptReport)
                    Else
                        ' add manuel

                        ofrmPrintInvoice = New frmPrintInvoiceRange

                        ' If Not IsNothing(grdListInvoice.CurrentCell) Then

                        ' oInvoice.Number
                        If Len(Me.Numero) > 0 Then

                            ofrmPrintInvoice.InitialNumber = Me.Numero
                            ofrmPrintInvoice.EndNumber = Me.Numero
                            Me.Numero = ""
                        Else

                            'ofrmPrintInvoice.InitialNumber = grdListInvoice.Item(grdListInvoice.CurrentCell.RowNumber, 0)
                            'ofrmPrintInvoice.EndNumber = grdListInvoice.Item(grdListInvoice.CurrentCell.RowNumber, 0)

                        End If

                        ofrmPrintInvoice.ShowDialog()

                        strReportName = drrows(0).Item("Reportname")
                        strSP = drrows(0).Item("sp")

                        If ofrmPrintInvoice.Ok = True Then

                            strReportName = ofrmPrintInvoice.Report

                            '''''''''''''''
                            Dim dsFac As New DataSet
                            Dim objDatabase1 As New DataBaseCompV2.clsDbOperation

                            objDatabase1.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName

                            If IsDBNull(ofrmPrintInvoice.strSp) Then
                                strSP = "sp_FacturaEstandar"
                            Else
                                strSP = ofrmPrintInvoice.strSp
                            End If

                            objDatabase1.SPName = strSP

                            objDatabase1.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
                            objParameters = New Collection

                            AddParameter("@InvoiceIni", DbType.String, ofrmPrintInvoice.InitialNumber, ParameterDirection.Input)
                            AddParameter("@InvoiceFin", DbType.String, ofrmPrintInvoice.EndNumber, ParameterDirection.Input)
                            AddParameter("@TravelAgyBranchId", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)
                            'ofrmPrintInvoice.Report  ' es el reporte (1 2 3)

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
                                        MontoLetras = ValorLetras(row.Item("totFactura"), strMoneda)

                                    End If

                                    row.BeginEdit()
                                    row.Item("Monto") = MontoLetras
                                    row.EndEdit()

                                Next

                                Dim rptReport1 As New Integra_Report.Integra_report.ReportDocument
                                Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table
                                rptReport1.SetParameterValue("PicturePath", Directory.GetCurrentDirectory().ToString() & "\CodeQR\CodeQR")

                                rptReport1.Load( _
                                    Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Billing\" & strReportName)


                                ' rptReport.SetParameterValue("ReportNo", Me.txtReporte.Text)
                                tbCurrent = rptReport1.Database.Tables(0)
                                tbCurrent.SetDataSource(dsFac.Tables(0))

                                For Each MyTable In rptReport1.Database.Tables
                                    myLogin = MyTable.LogOnInfo
                                    myLogin.ConnectionInfo.Password = gstrDBPassword
                                    myLogin.ConnectionInfo.UserID = gstrDBUser
                                    MyTable.ApplyLogOnInfo(myLogin)
                                Next
                                PrintDocument(rptReport1)
                            Else
                                MsgBox("Error al generar el reporte ")
                            End If
                        End If

                    End If

                    '''''''''''''''''''''''''''''  fin manuel
                Catch ex As Exception
                    Dim exe As New IntegraExceptions.clsException
                    exe.SaveException(ex.Message.ToString, ex.StackTrace.ToString, System.Reflection.MethodInfo.GetCurrentMethod.Name, Parametros, ex.Source.ToString)

                    MessageBox.Show("Imposible Generar Reporte " & Chr(13) & ex.ToString, "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End Try
            End If


        End Function
        Private Overloads Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
            Dim oParam = New SqlClient.SqlParameter
            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)
        End Function
        '   
        ' Function PrintDocument (SOBRECARGA)
        ' Obj: Enviar a cola de impresion el reporte bajo un papel definido  
        ' report: Reporte a imprimir
        ' Paper: nombre papel a imprimir predefinido en la impresora
        '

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

        'Private Sub Print_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        '    Me.PrintDocument(Me.PrintViewer.ReportSource, "Amadeus")
        'End Sub

        ' Function PrintDocument
        ' Obj: Obtener la vista preliminar del reporte a imprimir 
        ' report: Reporte a imprimir

        'Private Function PrintDocument(ByVal Report As CrystalDecisions.CrystalReports.Engine.ReportDocument)

        Private Function PrintDocument(ByVal Report As Integra_Report.Integra_report.ReportDocument)
            Dim PaperDefault As New PrintDocument
            Dim NamePaper As String
            NamePaper = PaperDefault.PrinterSettings.DefaultPageSettings.PaperSize.PaperName
            'If NamePaper = "Amadeus" Then
            '    Me.PrintViewer.DisplayToolbar = True
            '    PrintViewer.ReportSource = Report
            '    PrintViewer.ParameterFieldInfo = Report.ParameterFields
            '    tabListDetail.SelectedTab = TabPrint
            'Else
            RaiseEvent CargarReporte(Report)
            'Me.PrintViewer.DisplayToolbar = True
            'PrintViewer.ReportSource = Report
            'PrintViewer.ParameterFieldInfo = Report.ParameterFields
            'tabListDetail.SelectedTab = TabPrint
            'End If
        End Function
        Private Function GetPrint() As String
            Dim pd As New PrintDocument
            Return pd.PrinterSettings.PrinterName
        End Function

        'Function PrintInvoice
        'OBj: imprimir las facturas
        'InitialInvoiceNumber:Número de factura inicial a imprimir
        'EndInvoiceNumber:Número de factura final a imprimir
        'ReportName: Nombre del reporte a usar
        'Format: nombre del formato a usar
        'Sp Nombre del Store Procedure en el caso de ser ADO

        Private Function PrintInvoice(ByVal InitialInvoiceNumber As String, ByVal EndInvoiceNumber As String, ByVal ReportName As String, ByVal Format As String, ByVal SP As String, ByVal AgyBranchId As String, ByVal vOriginal As Boolean)

            '' aqui nunca se imprimen facturas resumidas
            Dim rptReport As New Integra_Report.Integra_report.ReportDocument
            Dim oCrParam As New CrystalDecisions.Shared.ParameterField
            Dim MyTable As CrystalDecisions.CrystalReports.Engine.Table
            Dim myLogin As CrystalDecisions.Shared.TableLogOnInfo
            Dim crParamDefs As CrystalDecisions.Shared.ParameterFields
            Dim crParamDef As CrystalDecisions.Shared.ParameterFields
            Dim Parametros As String
            Parametros = InitialInvoiceNumber + "" + EndInvoiceNumber + " " + ReportName + " " + Format + " " + SP + " " + AgyBranchId
            GeneraQR(InitialInvoiceNumber, EndInvoiceNumber, AgyBranchId)
            Try
                If IsADOReport(Format) = False Then


                    rptReport.SetParameterValue("PicturePath", Directory.GetCurrentDirectory().ToString() & "\CodeQR\CodeQR")
                    rptReport.Load(Directory.GetCurrentDirectory().ToString() & ReportName)
                    rptReport.SetDatabaseLogon(gstrDBUser, gstrDBPassword, gstrDBServerName, gstrDBName)
                    rptReport.SetParameterValue("@InitialInvoiceNumber", InitialInvoiceNumber)
                    rptReport.SetParameterValue("@EndInvoiceNumber", EndInvoiceNumber)
                    rptReport.SetParameterValue("@travelagencybranchId", AgyBranchId.ToString)

                    ' Validacion de control de mensaje de copia en factura
                    Dim objBranchParameter As New appAgyBranchParameter.AppAgyBranchParameter
                    objBranchParameter.ParameterId = 10
                    objBranchParameter.TravelAgencyBranchId = CInt(AgyBranchId)
                    objBranchParameter.UdlFileName = gstrBackOfficeUDLName
                    objBranchParameter.GetParameterValue()
                    If objBranchParameter.booleanValue Then
                        rptReport.SetParameterValue("@Original", vOriginal)
                        rptReport.SetParameterValue("@Manual", Me.impManual)
                    End If
                    objBranchParameter = Nothing

                    'epiraneque Control de impresión factura en original o copia, 13/09/2006
                    'If ReportName = "rptFacturaPanturismo.rpt" Then
                    '    rptReport.SetParameterValue("@Original", vOriginal)
                    '    rptReport.SetParameterValue("@Manual", Me.impManual)
                    'End If
                    For Each MyTable In rptReport.Database.Tables
                        myLogin = MyTable.LogOnInfo
                        myLogin.ConnectionInfo.Password = gstrDBPassword
                        myLogin.ConnectionInfo.UserID = gstrDBUser
                        MyTable.ApplyLogOnInfo(myLogin)
                    Next
                    PrintDocument(rptReport)

                Else
                    Dim dsFac As New DataSet
                    Dim objDatabase1 As New DataBaseCompV2.clsDbOperation

                    objDatabase1.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                    objDatabase1.SPName = SP
                    objDatabase1.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
                    objParameters = New Collection

                    AddParameter("@InvoiceIni", DbType.String, InitialInvoiceNumber, ParameterDirection.Input)
                    AddParameter("@InvoiceFin", DbType.String, EndInvoiceNumber, ParameterDirection.Input)
                    AddParameter("@TravelAgyBranchId", DbType.Int32, AgyBranchId, ParameterDirection.Input)

                    'If ReportName = "rptFacturaPanturismo.rpt" Then
                    '    AddParameter("@Original", DbType.Boolean, vOriginal, ParameterDirection.Input)
                    '    AddParameter("@Manual", DbType.Boolean, Me.impManual, ParameterDirection.Input)
                    'End If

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
                                MontoLetras = ValorLetras(row.Item("totFactura"), strMoneda)
                            End If
                            row.BeginEdit()
                            row.Item("Monto") = MontoLetras
                            row.EndEdit()
                        Next

                        Dim rptReport1 As New Integra_Report.Integra_report.ReportDocument
                        Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table
                        rptReport1.SetParameterValue("PicturePath", Directory.GetCurrentDirectory().ToString() & "\CodeQR\CodeQR")
                        rptReport1.Load(Directory.GetCurrentDirectory().ToString() & ReportName)

                        ' Validacion de control de mensaje de copia en factura
                        Dim objBranchParameter As New appAgyBranchParameter.AppAgyBranchParameter
                        objBranchParameter.ParameterId = 10
                        objBranchParameter.TravelAgencyBranchId = CInt(AgyBranchId)
                        objBranchParameter.UdlFileName = gstrBackOfficeUDLName
                        objBranchParameter.GetParameterValue()

                        If objBranchParameter.booleanValue Then
                            rptReport1.SetParameterValue("@Original", vOriginal)
                            rptReport1.SetParameterValue("@Manual", Me.impManual)
                        End If
                        objBranchParameter = Nothing

                        tbCurrent = rptReport1.Database.Tables(0)
                        tbCurrent.SetDataSource(dsFac.Tables(0))
                        PrintDocument(rptReport1)
                    End If
                End If
            Catch ex As Exception
                Dim exe As New IntegraExceptions.clsException
                exe.SaveException(ex.Message.ToString, ex.StackTrace.ToString, System.Reflection.MethodInfo.GetCurrentMethod.Name, Parametros, ex.Source.ToString)

                MessageBox.Show("Imposible Generar Reporte ", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try

        End Function

        'Function IsADOReport
        'OBj: Obtener si un reporte es elaborado haciendo uso de ADO o No
        'Format: Nombre del formato a consultar

        Private Function IsADOReport(ByVal Format As String) As Boolean
            Dim odb As New DataBaseCompV2.clsDbOperation
            Dim IsADO As Boolean
            Dim strSP As String
            Dim row As DataRow
            Dim dsFormts As DataSet
            Dim strReportName As String


            odb.UDLFile = System.Environment.SystemDirectory & "/databasesconnections/" & gstrBackOfficeUDLName
            oParams = New Collection
            AddParameter("@travelagencybranchId", gintTravelAgencyBranchID, DbType.Int64)

            odb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            odb.SPName = "sp_ListInvoiceFormats"
            If odb.ExecuteSP(oParams) Then
                dsFormts = odb.Dataset
                'drrows = dsFormts.Tables(0).Select("ReportName=rptFSubaTCamaraR.rpt")
                For Each row In dsFormts.Tables(0).Rows
                    If row.Item("ReportName") = Format Then
                        IsADO = row.Item("IsADO")
                    End If


                Next

            End If
            Return IsADO
        End Function

        'Function GetInvoice
        'Obj: Obtener el Numero de la Factura a partir de su ID
        'InvoiceID: ID de la factura

        Private Function GetInvoice(ByVal InvoiceID As String) As String
            Dim objDatabase1 As New DataBaseCompV2.clsDbOperation
            Dim dsFac As New DataSet
            Dim row As DataRow
            Dim InvoiceNumber As String

            objDatabase1.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objParameters = New Collection
            AddParameter("@Invoice", DbType.String, InvoiceID, ParameterDirection.Input)

            objDatabase1.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            objDatabase1.SPName = "SP_GetInvoiceID"


            If objDatabase1.ExecuteSP(objParameters) Then
                dsFac = objDatabase1.Dataset
                For Each row In dsFac.Tables(0).Rows
                    InvoiceNumber = row.Item("InvoiceNumber")
                Next
            End If
            Return InvoiceNumber
        End Function

        Private Function AdiParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)

            ' manuel
            Dim oPu = New SqlClient.SqlParameter

            oPu.ParameterName = Name
            oPu.DbType = Type
            oPu.Value = Value
            oPu.Direction = Direction
            oParametro1.Add(oPu)

        End Function

        '   Function GetTypeInvoice
        '   Objetivo:Obtener el tipo de factura a imprimir
        '   InvoiceId:Id de la factura a obtener el tipo

        Private Function GetTypeInvoice(ByVal InvoiceId As Integer) As Integer
            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            Dim TypeInvoice As Integer

            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.SPName = "sp_GetTypeInvoice"

            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
            oParametro1 = New Collection
            AdiParameter("@intBillID", DbType.Int32, InvoiceId, ParameterDirection.Input)
            AdiParameter("@intType", DbType.Byte, 0, ParameterDirection.InputOutput)

            Dim blnResumen As Boolean
            blnResumen = False

            If objDatabase.ExecuteSP(oParametro1) Then
                If oParametro1.Item(2).value() = 1 Then 'Resumida
                    TypeInvoice = 1
                Else
                    TypeInvoice = 0
                End If

            End If
            Return TypeInvoice
        End Function
        Private Function gListAllDestinations() As DataSet
            'Dim objBasicTables As New BasicTables.clsBasicTable
            'Dim dsThirdParty As New DataSet
            'Dim dtRow As DataRow

            'objBasicTables.UdlFileName = gstrBackOfficeUDLName
            'objBasicTables.TableName = strTableName
            'objBasicTables.Name = ""

            'dsThirdParty = objBasicTables.List

            'objBasicTables = Nothing

            'dtRow = dsThirdParty.Tables(0).NewRow
            'dtRow.Item("ID") = 0
            'dtRow.Item("Name") = "Todos"
            'dsThirdParty.Tables(0).Rows.Add(dtRow)

            'Return dsThirdParty
            Dim dtRow As DataRow
            Dim objDb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
            Dim dsDestination As DataSet
            objDb.UDLFile = System.Environment.SystemDirectory & "/databasesConnections/" & gstrBackOfficeUDLName
            objDb.SPName = "sp_list_DestinationsSalesType"
            objDb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            Try
                If objDb.ExecuteSP() Then
                    dsDestination = objDb.Dataset
                    dtRow = dsDestination.Tables(0).NewRow
                    dtRow.Item("ID") = 0
                    dtRow.Item("Name") = "Seleccione..."
                    dsDestination.Tables(0).Rows.Add(dtRow)
                    'cbodestination.DataSource = dsDestination.Tables(0)
                    'cbodestination.DisplayMember = "Name"
                    'cbodestination.ValueMember = "ID"

                    dtRow = dsDestination.Tables(1).NewRow
                    dtRow.Item("ID") = 0
                    dtRow.Item("Name") = "Seleccione..."
                    dsDestination.Tables(1).Rows.Add(dtRow)
                    'cboSalesType.DataSource = dsDestination.Tables(1)
                    'cboSalesType.DisplayMember = "Name"
                    'cboSalesType.ValueMember = "ID"

                    Return dsDestination
                Else
                    MessageBox.Show("Imposible Traer listado de Destinos", "Listado Destinos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
            Catch ex As Exception
                Dim exe As New IntegraExceptions.clsException
                exe.SaveException(ex.Message.ToString, ex.StackTrace.ToString, System.Reflection.MethodInfo.GetCurrentMethod.Name, "", ex.Source.ToString)

                MessageBox.Show("Imposible Traer listado de Destinos", "Listado Destinos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try
        End Function

        'Private Sub frmInvoice_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        '    gTlbRestoreToolBarState(Me.Name)
        'End Sub

        Private Sub frmInvoice_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Leave
            gTlbSaveToolBarState(Me.Name)
        End Sub


        Private Sub btnOtraSuc_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
            Dim ImpFacOtraSuc As New frmPrintInvoiceTravelAgencyBranch
            ImpFacOtraSuc.Show()
        End Sub

        Private Sub txtTMR_KeyPress(sender As Object, e As System.Windows.Forms.KeyPressEventArgs)
            CharOnly(e)
            'If Not IsNumeric(e.KeyChar) Then
            '    e.Handled = True
            'End If
        End Sub

        Private Sub txtTMR_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)

            'If IsNumeric(txtTMR.Text) Then
            '    TRM = txtTMR.Text
            'End If
        End Sub

        Public Sub CharOnly(ByVal e As KeyPressEventArgs)
            Try
                If [Char].IsSymbol(e.KeyChar) OrElse [Char].IsWhiteSpace(e.KeyChar) OrElse [Char].IsLetter(e.KeyChar) Then
                    e.Handled = True
                End If
            Catch ex As Exception
                Throw ex
            End Try
        End Sub

        Private Function ValidateTA(ByVal Serie As String, ByVal Number As String, ByVal SubProductId As Integer) As Boolean
            Dim dr As DataRow
            Dim drProducts() As DataRow
            Dim drTicket() As DataRow
            Dim bNational As Boolean
            Dim bresult As Boolean
            Dim strSql As String
            Dim SubProductTypeID As Integer

            bresult = True

            SubProductTypeID = ExtractSubProductTypeId(SubProductId)

            'drProducts = dsProducts.Tables(PRODUCTS).Select("ProductTypeId='" & SubProductTypeID & "'")
            'drTicket = dsPNR.Tables("FileDetails").Select("AmadeusValidationValue ='" & Serie & "*" & Number & "'")

            If SubProductTypeID = 24 Then 'And drTicket.Length() > 0 Then
                bresult = True
            Else
                bresult = False
            End If

            Return bresult

        End Function

        Public Function ExtractSubProductTypeId(ByVal SubProductId As Integer) As Integer

            Dim dsState As DataSet
            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            Dim objparam1 As SqlClient.SqlParameter

            objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            objParameters = New Collection

            AddParameter("@SubProductId", DbType.Int32, SubProductId, ParameterDirection.Input)

            objDatabase.SPName = "sp_ExtractSubProductTypeId"
            Try
                If objDatabase.ExecuteSP(objParameters) Then
                    Return objDatabase.Dataset.Tables(0).Rows(0).Item(0)
                Else
                    Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
                End If
            Catch ex As Exception
                Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            End Try
        End Function

        Public Function VerifyTAByTravelAgyBranch() As Boolean
            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            Dim BillTA As Integer

            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.SPName = "sp_VerifyTAByTravelAgyBranch"

            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
            oParametro1 = New Collection
            AdiParameter("@intTABId", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)
            AdiParameter("@intTA", DbType.Byte, 0, ParameterDirection.InputOutput)

            Dim blnResumen As Boolean
            blnResumen = False

            If objDatabase.ExecuteSP(oParametro1) Then
                If oParametro1.Item(2).value() = 1 Then 'Cobra TA
                    BillTA = 1
                Else
                    BillTA = 0
                End If

            End If
            Return BillTA


        End Function
        Private Sub CargarInfo()
            If GetTypeInvoice(dr(0).Item("InvoiceId")) = 1 Then
                Me.tipo = 1
                PrintInvoice(CInt(dr(0).Item("InvoiceId")), MontoLetras, True)
            Else
                Me.tipo = 0
                PrintInvoice(NumeroFacturaGenerada, NumeroFacturaGenerada, Report, cboInvoiceFormat.SelectedValue, strSp, AgyBranchId, True)
            End If


        End Sub


        Private Sub Imprimir()
            ''''' 1

            Dim enResult As Windows.Forms.DialogResult
            Dim ofrmPrintInvoice As frmPrintInvoiceRange
            Dim invoiceId As Integer
            Dim InvoiceNumber As String

            Dim DocId As Integer
            Dim decMonto As Decimal
            Dim strIataCoin As String

            Dim ImpOrg As Boolean

            ImpOrg = False
            'Factura Especifica

            '' solo aqui es posible imprimir la f. resumida
            '' seleccionada por la grilla sin rango y no generada en el momento
            '' de la facturación

            If Not IsNothing(dsInvoice) Then
                If dsInvoice.Tables.Count > 0 Then
                    If dsInvoice.Tables(0).Rows.Count > 0 Then
                        InvoiceNumber = dsInvoice.Tables(0).Rows(0)(1)
                        decMonto = dsInvoice.Tables(0).Rows(0)(6)
                        strIataCoin = dsInvoice.Tables(0).Rows(0)(4)
                        dr = dsInvoice.Tables(0).Select("InvoiceNumber='" & InvoiceNumber & "'")
                        AgyBranchId = dsInvoice.Tables(0).Rows(0)(9)
                        MontoLetras = ValorLetras(decMonto, strIataCoin)

                        If dr.GetLength(0) > 0 Then
                            Me.CargarInfo()
                        End If
                    End If
                End If
            End If




        End Sub


        Private Sub Button1_Click(sender As System.Object, e As System.EventArgs)
            Me.Imprimir()
        End Sub

        Private Sub cmdok_Click(sender As System.Object, e As System.EventArgs) Handles cmdok.Click
            Report = cboInvoiceFormat.SelectedValue
            Dim workRow() As DataRow
            workRow = dsFormts.Tables(0).Select("ReportName='" & _
                cboInvoiceFormat.SelectedValue & "'")

            If IsDBNull(workRow(0).Item("sp")) Then
                strSp = "sp_FacturaEstandar"
            Else
                strSp = workRow(0).Item("sp")
            End If
            Me.Ok = True
            Me.Imprimir()
        End Sub
    End Class
    
End Namespace


