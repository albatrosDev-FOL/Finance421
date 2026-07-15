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
Imports WebServiceSupplierEB
Imports Billing
Imports Integra_Report.Integra_report
Imports System.Drawing
Imports BusinessUnit
Imports System.Configuration
Imports System.Text.RegularExpressions

Namespace Billing_IO
    Public Class frmInvoiceUC
        Inherits IntegraMenuUserC.ucIntegraBase
#Region " Variables de Modulo"
        Private timer As Timer
        Private time_Res As Timer
        Private tipo As Integer = 0
        Private oParametro1 As Collection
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
        Private EsPorDescarga As Boolean
        Private intCount As Integer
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

        Public isTemporal As Boolean
        Public isFromDA As Boolean
        Public mFileIDs As ArrayList
        Friend WithEvents CheckBox1 As System.Windows.Forms.CheckBox
        Friend WithEvents Button1 As IntegraMenuUserC.uscIntegraBoton
        Public mstrCustomerIDFromFile As String

        Public Event Desechar(ByVal TagID As Integer)
        Private blnCorrecto As Boolean = True
        Private mblnEsDA As Boolean


        Private mintLoading As Integer

        Private intS As Integer
        Private intA As Integer
        Private mdsEm As New DataSet
        Friend WithEvents dgtcServiceSupplierName As DataGridTextBoxColumn

        Public Enum TipoMensajeEnum
            SinCupo
            Cupo1
            Cupo2
        End Enum
        Public Enum TipoContingenciaEnum
            Neither = 0
            Dian = 1
            Ebill = 2
            Both = 3
            Parametro = 4
        End Enum
        Private mintTipoMensajeEnum As TipoMensajeEnum
        'CJaramillo 07/11/2018 - [EB]
        Private PDFFile As Byte()
        Private PDFFileNote As Byte()
        Friend WithEvents dgtcPrefix As DataGridTextBoxColumn
        Friend WithEvents PnlFactura2 As Panel
        Friend WithEvents pnlDatosfactura1 As Panel
        Friend WithEvents pnlFactura3 As Panel
        Friend WithEvents pnlFactura4 As Panel
        Friend WithEvents pnlListadoFacturasImp As Panel
        Friend WithEvents pnlImprimir As Panel
        Friend WithEvents pnlExpedienteBoton As Panel
        Friend WithEvents pnlRemisionBoton As Panel
        Friend WithEvents pnlFacturaBoton As Panel
        Friend WithEvents pnlVerExpedientes As Panel
        Friend WithEvents pnlAgregarItems As Panel
        Friend WithEvents pnlEliminarItems As Panel
        Friend WithEvents dgtcTipo As DataGridTextBoxColumn
        Friend WithEvents dgtcType As DataGridTextBoxColumn
        Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
        Friend WithEvents UscLabel1 As IntegraMenuUserC.uscLabel
        Friend WithEvents cboUNegocio As ComboBox
        Private IdPritingInvoice As String
        Friend WithEvents cboConditionOfSale As ComboBox
        Friend WithEvents UscLabel2 As IntegraMenuUserC.uscLabel
        Private strNombrePDF As String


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
        Public Property PermitirEditar() As Boolean
            Get
                Return mblnPermitirEditar
            End Get
            Set(ByVal Value As Boolean)
                mblnPermitirEditar = Value
                If Not mblnPermitirEditar Then
                    Me.tabListDetail.TabPages.Remove(Me.tabInvoice)
                End If
            End Set
        End Property
#End Region
#Region " Estructuras"
        Public Structure stFile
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
        Friend WithEvents tabListDetail As System.Windows.Forms.TabControl
        Friend WithEvents tabList As System.Windows.Forms.TabPage
        Friend WithEvents grdListInvoice As System.Windows.Forms.DataGrid
        Friend WithEvents tabInvoice As System.Windows.Forms.TabPage
        Friend WithEvents lblCustomer As IntegraMenuUserC.uscLabel
        Friend WithEvents cmdCustomerSearch As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents ttAdvanceSearch As System.Windows.Forms.ToolTip
        Friend WithEvents txtPNR As System.Windows.Forms.TextBox
        Friend WithEvents cmdDownloadPNR As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtCustomer As System.Windows.Forms.TextBox
        Friend WithEvents txtAddress As System.Windows.Forms.TextBox
        Friend WithEvents txtIdentification As System.Windows.Forms.TextBox
        Friend WithEvents gpbCustomer As System.Windows.Forms.GroupBox
        Friend WithEvents Label1 As IntegraMenuUserC.uscLabel
        Friend WithEvents lblAddress As IntegraMenuUserC.uscLabel
        Friend WithEvents Label4 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtPhone As System.Windows.Forms.TextBox
        Friend WithEvents lblInvoiceExpiration As IntegraMenuUserC.uscLabel
        Friend WithEvents lblinvoicedate As IntegraMenuUserC.uscLabel
        Friend WithEvents lblDestination As IntegraMenuUserC.uscLabel
        Friend WithEvents Label5 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label6 As IntegraMenuUserC.uscLabel
        Friend WithEvents lblSalesType As IntegraMenuUserC.uscLabel
        Friend WithEvents cboSalesType As System.Windows.Forms.ComboBox
        Friend WithEvents grdInvoiceDetails As System.Windows.Forms.DataGrid
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents dgtbcProduct As clsComboBoxColumn.DataGridComboBoxColumn
        Friend WithEvents dgtbcDocument As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents dgtbcFare As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents dgtbcTotal As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents dgbcBill As System.Windows.Forms.DataGridBoolColumn
        Friend WithEvents cbodestination As System.Windows.Forms.ComboBox
        Friend WithEvents CmdBill As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents dtpInvoiceDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents dtpInvoiceExpiration As System.Windows.Forms.DateTimePicker
        Friend WithEvents lblObservations As IntegraMenuUserC.uscLabel
        Friend WithEvents txtObservations As System.Windows.Forms.TextBox
        Friend WithEvents cboCoin As System.Windows.Forms.ComboBox
        Friend WithEvents lblCoin As IntegraMenuUserC.uscLabel
        Friend WithEvents cboSalesMan As System.Windows.Forms.ComboBox
        Friend WithEvents cboAgent As System.Windows.Forms.ComboBox
        Friend WithEvents cmdAddItem As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents dgtcPax As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents dgtcReasonCode As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents dgtcCostCenter As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents dtgcEmployee As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents txtTMR As System.Windows.Forms.TextBox
        Friend WithEvents lblTmr As IntegraMenuUserC.uscLabel
        Friend WithEvents DataGridTableStyle2 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DgtcNumber As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DgtcCustomer As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents dgtcDate As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents dgtcExpiration As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents dgtcCoin As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents dgtcValue As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents dgtcState As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTableStyle3 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents dgtcProduct As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents dgtcDocument As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents dgtcTitular As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents dgtcFare As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents dgtcFareWithtaxes As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents gpbInvoice As System.Windows.Forms.GroupBox
        Friend WithEvents ViewFiles As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdPrintInvoice As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents Label2 As IntegraMenuUserC.uscLabel
        Friend WithEvents cboGDS As System.Windows.Forms.ComboBox
        Friend WithEvents lblGDS As IntegraMenuUserC.uscLabel
        Friend WithEvents cmdDeleteItem As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdReference As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtTotal As System.Windows.Forms.TextBox
        Friend WithEvents Label3 As IntegraMenuUserC.uscLabel
        Friend WithEvents cmdFile As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtServiceOrder As System.Windows.Forms.TextBox
        Friend WithEvents Label7 As IntegraMenuUserC.uscLabel
        Friend WithEvents TabPrint As System.Windows.Forms.TabPage
        Private WithEvents PrintViewer As CrystalDecisions.Windows.Forms.CrystalReportViewer
        Friend WithEvents Print As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents imgListToolBar As System.Windows.Forms.ImageList
        Friend WithEvents dgtcBranch As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents dgtcAgyBranchId As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents dgtcInvoiceId As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents dgtbcSupplier As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents chkOriginal As System.Windows.Forms.CheckBox
        Friend WithEvents btnExportar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents pnlEnd As System.Windows.Forms.Panel
        Private MessageDay As String


        '<System.Diagnostics.DebuggerStepThrough()>
        Private Sub InitializeComponent()
            Me.components = New System.ComponentModel.Container()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmInvoiceUC))
            Me.tabListDetail = New System.Windows.Forms.TabControl()
            Me.tabList = New System.Windows.Forms.TabPage()
            Me.CheckBox1 = New System.Windows.Forms.CheckBox()
            Me.Button1 = New IntegraMenuUserC.uscIntegraBoton()
            Me.chkOriginal = New System.Windows.Forms.CheckBox()
            Me.cmdPrintInvoice = New IntegraMenuUserC.uscIntegraBoton()
            Me.grdListInvoice = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle2 = New System.Windows.Forms.DataGridTableStyle()
            Me.DgtcNumber = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DgtcCustomer = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.dgtcDate = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.dgtcExpiration = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.dgtcCoin = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.dgtcValue = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.dgtcState = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.dgtcBranch = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.dgtcAgyBranchId = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.dgtcInvoiceId = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.dgtcPrefix = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.dgtcTipo = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.tabInvoice = New System.Windows.Forms.TabPage()
            Me.grdInvoiceDetails = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
            Me.dgbcBill = New System.Windows.Forms.DataGridBoolColumn()
            Me.dgtbcProduct = New clsComboBoxColumn.DataGridComboBoxColumn()
            Me.dgtcPax = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.dgtbcDocument = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.dgtbcFare = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.dgtbcTotal = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.dgtcCostCenter = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.dtgcEmployee = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.dgtcReasonCode = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.dgtbcSupplier = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.dgtcServiceSupplierName = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTableStyle3 = New System.Windows.Forms.DataGridTableStyle()
            Me.dgtcProduct = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.dgtcDocument = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.dgtcTitular = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.dgtcFare = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.dgtcFareWithtaxes = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.ViewFiles = New IntegraMenuUserC.uscIntegraBoton()
            Me.cmdAddItem = New IntegraMenuUserC.uscIntegraBoton()
            Me.cmdDeleteItem = New IntegraMenuUserC.uscIntegraBoton()
            Me.gpbInvoice = New System.Windows.Forms.GroupBox()
            Me.cboConditionOfSale = New System.Windows.Forms.ComboBox()
            Me.UscLabel2 = New IntegraMenuUserC.uscLabel()
            Me.UscLabel1 = New IntegraMenuUserC.uscLabel()
            Me.cboUNegocio = New System.Windows.Forms.ComboBox()
            Me.Label7 = New IntegraMenuUserC.uscLabel()
            Me.txtServiceOrder = New System.Windows.Forms.TextBox()
            Me.lblGDS = New IntegraMenuUserC.uscLabel()
            Me.cboGDS = New System.Windows.Forms.ComboBox()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.lblTmr = New IntegraMenuUserC.uscLabel()
            Me.txtTMR = New System.Windows.Forms.TextBox()
            Me.lblCoin = New IntegraMenuUserC.uscLabel()
            Me.cboCoin = New System.Windows.Forms.ComboBox()
            Me.txtObservations = New System.Windows.Forms.TextBox()
            Me.lblObservations = New IntegraMenuUserC.uscLabel()
            Me.dtpInvoiceExpiration = New System.Windows.Forms.DateTimePicker()
            Me.dtpInvoiceDate = New System.Windows.Forms.DateTimePicker()
            Me.cbodestination = New System.Windows.Forms.ComboBox()
            Me.cboSalesType = New System.Windows.Forms.ComboBox()
            Me.lblSalesType = New IntegraMenuUserC.uscLabel()
            Me.Label6 = New IntegraMenuUserC.uscLabel()
            Me.Label5 = New IntegraMenuUserC.uscLabel()
            Me.lblDestination = New IntegraMenuUserC.uscLabel()
            Me.cboSalesMan = New System.Windows.Forms.ComboBox()
            Me.cboAgent = New System.Windows.Forms.ComboBox()
            Me.lblinvoicedate = New IntegraMenuUserC.uscLabel()
            Me.lblInvoiceExpiration = New IntegraMenuUserC.uscLabel()
            Me.txtPNR = New System.Windows.Forms.TextBox()
            Me.cmdDownloadPNR = New IntegraMenuUserC.uscIntegraBoton()
            Me.gpbCustomer = New System.Windows.Forms.GroupBox()
            Me.txtPhone = New System.Windows.Forms.TextBox()
            Me.Label4 = New IntegraMenuUserC.uscLabel()
            Me.lblAddress = New IntegraMenuUserC.uscLabel()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.cmdCustomerSearch = New IntegraMenuUserC.uscIntegraBoton()
            Me.lblCustomer = New IntegraMenuUserC.uscLabel()
            Me.txtCustomer = New System.Windows.Forms.TextBox()
            Me.txtIdentification = New System.Windows.Forms.TextBox()
            Me.txtAddress = New System.Windows.Forms.TextBox()
            Me.pnlEnd = New System.Windows.Forms.Panel()
            Me.CmdBill = New IntegraMenuUserC.uscIntegraBoton()
            Me.cmdReference = New IntegraMenuUserC.uscIntegraBoton()
            Me.cmdFile = New IntegraMenuUserC.uscIntegraBoton()
            Me.txtTotal = New System.Windows.Forms.TextBox()
            Me.Label3 = New IntegraMenuUserC.uscLabel()
            Me.TabPrint = New System.Windows.Forms.TabPage()
            Me.btnExportar = New IntegraMenuUserC.uscIntegraBoton()
            Me.Print = New IntegraMenuUserC.uscIntegraBoton()
            Me.imgListToolBar = New System.Windows.Forms.ImageList(Me.components)
            Me.PrintViewer = New CrystalDecisions.Windows.Forms.CrystalReportViewer()
            Me.ttAdvanceSearch = New System.Windows.Forms.ToolTip(Me.components)
            Me.tabListDetail.SuspendLayout()
            Me.tabList.SuspendLayout()
            CType(Me.grdListInvoice, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.tabInvoice.SuspendLayout()
            CType(Me.grdInvoiceDetails, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.gpbInvoice.SuspendLayout()
            Me.gpbCustomer.SuspendLayout()
            Me.pnlEnd.SuspendLayout()
            Me.TabPrint.SuspendLayout()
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
            'tabListDetail
            '
            Me.tabListDetail.Controls.Add(Me.tabList)
            Me.tabListDetail.Controls.Add(Me.tabInvoice)
            Me.tabListDetail.Controls.Add(Me.TabPrint)
            Me.tabListDetail.Dock = System.Windows.Forms.DockStyle.Fill
            Me.tabListDetail.Location = New System.Drawing.Point(0, 59)
            Me.tabListDetail.Margin = New System.Windows.Forms.Padding(4)
            Me.tabListDetail.Name = "tabListDetail"
            Me.tabListDetail.SelectedIndex = 0
            Me.tabListDetail.Size = New System.Drawing.Size(1182, 649)
            Me.tabListDetail.TabIndex = 23
            '
            'tabList
            '
            Me.tabList.Controls.Add(Me.CheckBox1)
            Me.tabList.Controls.Add(Me.Button1)
            Me.tabList.Controls.Add(Me.chkOriginal)
            Me.tabList.Controls.Add(Me.cmdPrintInvoice)
            Me.tabList.Controls.Add(Me.grdListInvoice)
            Me.tabList.Location = New System.Drawing.Point(4, 22)
            Me.tabList.Margin = New System.Windows.Forms.Padding(4)
            Me.tabList.Name = "tabList"
            Me.tabList.Size = New System.Drawing.Size(1174, 623)
            Me.tabList.TabIndex = 0
            Me.tabList.Text = "Lista"
            '
            'CheckBox1
            '
            Me.CheckBox1.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.CheckBox1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.CheckBox1.Location = New System.Drawing.Point(850, 525)
            Me.CheckBox1.Margin = New System.Windows.Forms.Padding(4)
            Me.CheckBox1.Name = "CheckBox1"
            Me.CheckBox1.Size = New System.Drawing.Size(224, 22)
            Me.CheckBox1.TabIndex = 4
            Me.CheckBox1.Text = "Imprimir documento sin marca COPIA "
            Me.CheckBox1.Visible = False
            '
            'Button1
            '
            Me.Button1.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.Button1.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.Button1.Image = CType(resources.GetObject("Button1.Image"), System.Drawing.Image)
            Me.Button1.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
            Me.Button1.Location = New System.Drawing.Point(1115, 525)
            Me.Button1.Margin = New System.Windows.Forms.Padding(4)
            Me.Button1.Name = "Button1"
            Me.Button1.Size = New System.Drawing.Size(32, 22)
            Me.Button1.TabIndex = 3
            Me.Button1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            Me.Button1.UseVisualStyleBackColor = False
            '
            'chkOriginal
            '
            Me.chkOriginal.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.chkOriginal.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.chkOriginal.Location = New System.Drawing.Point(1373, 961)
            Me.chkOriginal.Margin = New System.Windows.Forms.Padding(4)
            Me.chkOriginal.Name = "chkOriginal"
            Me.chkOriginal.Size = New System.Drawing.Size(299, 20)
            Me.chkOriginal.TabIndex = 2
            Me.chkOriginal.Text = "Imprimir documento sin marca COPIA "
            Me.chkOriginal.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
            Me.chkOriginal.Visible = False
            '
            'cmdPrintInvoice
            '
            Me.cmdPrintInvoice.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.cmdPrintInvoice.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.cmdPrintInvoice.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
            Me.cmdPrintInvoice.Image = Global.Billing_IO.My.Resources.Resources.icono_impresora
            Me.cmdPrintInvoice.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
            Me.cmdPrintInvoice.Location = New System.Drawing.Point(1680, 952)
            Me.cmdPrintInvoice.Margin = New System.Windows.Forms.Padding(4)
            Me.cmdPrintInvoice.Name = "cmdPrintInvoice"
            Me.cmdPrintInvoice.Size = New System.Drawing.Size(73, 56)
            Me.cmdPrintInvoice.TabIndex = 1
            Me.cmdPrintInvoice.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            Me.cmdPrintInvoice.UseVisualStyleBackColor = False
            '
            'grdListInvoice
            '
            Me.grdListInvoice.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.grdListInvoice.DataMember = ""
            Me.grdListInvoice.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdListInvoice.Location = New System.Drawing.Point(4, 4)
            Me.grdListInvoice.Margin = New System.Windows.Forms.Padding(4)
            Me.grdListInvoice.Name = "grdListInvoice"
            Me.grdListInvoice.ReadOnly = True
            Me.grdListInvoice.Size = New System.Drawing.Size(1144, 513)
            Me.grdListInvoice.TabIndex = 0
            Me.grdListInvoice.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle2})
            '
            'DataGridTableStyle2
            '
            Me.DataGridTableStyle2.DataGrid = Me.grdListInvoice
            Me.DataGridTableStyle2.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DgtcNumber, Me.DgtcCustomer, Me.dgtcDate, Me.dgtcExpiration, Me.dgtcCoin, Me.dgtcValue, Me.dgtcState, Me.dgtcBranch, Me.dgtcAgyBranchId, Me.dgtcInvoiceId, Me.dgtcPrefix, Me.dgtcTipo})
            Me.DataGridTableStyle2.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DgtcNumber
            '
            Me.DgtcNumber.Alignment = System.Windows.Forms.HorizontalAlignment.Center
            Me.DgtcNumber.Format = ""
            Me.DgtcNumber.FormatInfo = Nothing
            Me.DgtcNumber.HeaderText = "Factura No."
            Me.DgtcNumber.Width = 75
            '
            'DgtcCustomer
            '
            Me.DgtcCustomer.Format = ""
            Me.DgtcCustomer.FormatInfo = Nothing
            Me.DgtcCustomer.HeaderText = "Nombre Cliente"
            Me.DgtcCustomer.Width = 150
            '
            'dgtcDate
            '
            Me.dgtcDate.Alignment = System.Windows.Forms.HorizontalAlignment.Center
            Me.dgtcDate.Format = ""
            Me.dgtcDate.FormatInfo = Nothing
            Me.dgtcDate.HeaderText = "Fecha"
            Me.dgtcDate.Width = 120
            '
            'dgtcExpiration
            '
            Me.dgtcExpiration.Alignment = System.Windows.Forms.HorizontalAlignment.Center
            Me.dgtcExpiration.Format = ""
            Me.dgtcExpiration.FormatInfo = Nothing
            Me.dgtcExpiration.HeaderText = "Vencimiento"
            Me.dgtcExpiration.Width = 120
            '
            'dgtcCoin
            '
            Me.dgtcCoin.Alignment = System.Windows.Forms.HorizontalAlignment.Center
            Me.dgtcCoin.Format = ""
            Me.dgtcCoin.FormatInfo = Nothing
            Me.dgtcCoin.HeaderText = "Moneda"
            Me.dgtcCoin.Width = 60
            '
            'dgtcValue
            '
            Me.dgtcValue.Alignment = System.Windows.Forms.HorizontalAlignment.Center
            Me.dgtcValue.Format = "###,###,###.00"
            Me.dgtcValue.FormatInfo = Nothing
            Me.dgtcValue.HeaderText = "Valor Total"
            Me.dgtcValue.Width = 80
            '
            'dgtcState
            '
            Me.dgtcState.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.dgtcState.Format = ""
            Me.dgtcState.FormatInfo = Nothing
            Me.dgtcState.HeaderText = "Estado Doc."
            Me.dgtcState.Width = 70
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
            'dgtcAgyBranchId
            '
            Me.dgtcAgyBranchId.Format = ""
            Me.dgtcAgyBranchId.FormatInfo = Nothing
            Me.dgtcAgyBranchId.ReadOnly = True
            Me.dgtcAgyBranchId.Width = 0
            '
            'dgtcInvoiceId
            '
            Me.dgtcInvoiceId.Format = ""
            Me.dgtcInvoiceId.FormatInfo = Nothing
            Me.dgtcInvoiceId.Width = 0
            '
            'dgtcPrefix
            '
            Me.dgtcPrefix.Format = ""
            Me.dgtcPrefix.FormatInfo = Nothing
            Me.dgtcPrefix.Width = 0
            '
            'dgtcTipo
            '
            Me.dgtcTipo.Format = ""
            Me.dgtcTipo.FormatInfo = Nothing
            Me.dgtcTipo.HeaderText = "Tipo"
            Me.dgtcTipo.Width = 150
            '
            'tabInvoice
            '
            Me.tabInvoice.AutoScroll = True
            Me.tabInvoice.Controls.Add(Me.grdInvoiceDetails)
            Me.tabInvoice.Controls.Add(Me.ViewFiles)
            Me.tabInvoice.Controls.Add(Me.cmdAddItem)
            Me.tabInvoice.Controls.Add(Me.cmdDeleteItem)
            Me.tabInvoice.Controls.Add(Me.gpbInvoice)
            Me.tabInvoice.Controls.Add(Me.gpbCustomer)
            Me.tabInvoice.Controls.Add(Me.pnlEnd)
            Me.tabInvoice.Location = New System.Drawing.Point(4, 22)
            Me.tabInvoice.Margin = New System.Windows.Forms.Padding(4)
            Me.tabInvoice.Name = "tabInvoice"
            Me.tabInvoice.Size = New System.Drawing.Size(1174, 623)
            Me.tabInvoice.TabIndex = 1
            Me.tabInvoice.Text = "Detalles"
            '
            'grdInvoiceDetails
            '
            Me.grdInvoiceDetails.AllowSorting = False
            Me.grdInvoiceDetails.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.grdInvoiceDetails.DataMember = ""
            Me.grdInvoiceDetails.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdInvoiceDetails.Location = New System.Drawing.Point(5, 341)
            Me.grdInvoiceDetails.Margin = New System.Windows.Forms.Padding(4)
            Me.grdInvoiceDetails.Name = "grdInvoiceDetails"
            Me.grdInvoiceDetails.ReadOnly = True
            Me.grdInvoiceDetails.Size = New System.Drawing.Size(1157, 212)
            Me.grdInvoiceDetails.TabIndex = 23
            Me.grdInvoiceDetails.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1, Me.DataGridTableStyle3})
            '
            'DataGridTableStyle1
            '
            Me.DataGridTableStyle1.AllowSorting = False
            Me.DataGridTableStyle1.DataGrid = Me.grdInvoiceDetails
            Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.dgbcBill, Me.dgtbcProduct, Me.dgtcPax, Me.dgtbcDocument, Me.dgtbcFare, Me.dgtbcTotal, Me.dgtcCostCenter, Me.dtgcEmployee, Me.dgtcReasonCode, Me.dgtbcSupplier, Me.dgtcServiceSupplierName})
            Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.DataGridTableStyle1.ReadOnly = True
            '
            'dgbcBill
            '
            Me.dgbcBill.HeaderText = "Facturar"
            Me.dgbcBill.NullValue = "False"
            Me.dgbcBill.Width = 50
            '
            'dgtbcProduct
            '
            Me.dgtbcProduct.Format = ""
            Me.dgtbcProduct.FormatInfo = Nothing
            Me.dgtbcProduct.HeaderText = "Producto"
            Me.dgtbcProduct.ReadOnly = True
            Me.dgtbcProduct.Width = 75
            '
            'dgtcPax
            '
            Me.dgtcPax.Format = ""
            Me.dgtcPax.FormatInfo = Nothing
            Me.dgtcPax.HeaderText = "Titular"
            Me.dgtcPax.Width = 110
            '
            'dgtbcDocument
            '
            Me.dgtbcDocument.Format = ""
            Me.dgtbcDocument.FormatInfo = Nothing
            Me.dgtbcDocument.HeaderText = "Documento"
            Me.dgtbcDocument.ReadOnly = True
            Me.dgtbcDocument.Width = 75
            '
            'dgtbcFare
            '
            Me.dgtbcFare.Format = "###,###,###.00"
            Me.dgtbcFare.FormatInfo = Nothing
            Me.dgtbcFare.HeaderText = "Tarifa"
            Me.dgtbcFare.ReadOnly = True
            Me.dgtbcFare.Width = 60
            '
            'dgtbcTotal
            '
            Me.dgtbcTotal.Format = "###,###,###.00"
            Me.dgtbcTotal.FormatInfo = Nothing
            Me.dgtbcTotal.HeaderText = "Total"
            Me.dgtbcTotal.ReadOnly = True
            Me.dgtbcTotal.Width = 60
            '
            'dgtcCostCenter
            '
            Me.dgtcCostCenter.Format = ""
            Me.dgtcCostCenter.FormatInfo = Nothing
            Me.dgtcCostCenter.HeaderText = "Centro Costo"
            Me.dgtcCostCenter.Width = 70
            '
            'dtgcEmployee
            '
            Me.dtgcEmployee.Format = ""
            Me.dtgcEmployee.FormatInfo = Nothing
            Me.dtgcEmployee.HeaderText = "Id Empleado"
            Me.dtgcEmployee.Width = 70
            '
            'dgtcReasonCode
            '
            Me.dgtcReasonCode.Format = ""
            Me.dgtcReasonCode.FormatInfo = Nothing
            Me.dgtcReasonCode.HeaderText = "Reason Code"
            Me.dgtcReasonCode.Width = 70
            '
            'dgtbcSupplier
            '
            Me.dgtbcSupplier.Format = ""
            Me.dgtbcSupplier.FormatInfo = Nothing
            Me.dgtbcSupplier.HeaderText = "Proveedor"
            Me.dgtbcSupplier.Width = 250
            '
            'dgtcServiceSupplierName
            '
            Me.dgtcServiceSupplierName.Format = ""
            Me.dgtcServiceSupplierName.FormatInfo = Nothing
            Me.dgtcServiceSupplierName.HeaderText = "Proveedor del Servicio"
            Me.dgtcServiceSupplierName.NullText = ""
            Me.dgtcServiceSupplierName.Width = 250
            '
            'DataGridTableStyle3
            '
            Me.DataGridTableStyle3.AllowSorting = False
            Me.DataGridTableStyle3.DataGrid = Me.grdInvoiceDetails
            Me.DataGridTableStyle3.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.dgtcProduct, Me.dgtcDocument, Me.dgtcTitular, Me.dgtcFare, Me.dgtcFareWithtaxes})
            Me.DataGridTableStyle3.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.DataGridTableStyle3.ReadOnly = True
            '
            'dgtcProduct
            '
            Me.dgtcProduct.Format = ""
            Me.dgtcProduct.FormatInfo = Nothing
            Me.dgtcProduct.HeaderText = "Producto"
            Me.dgtcProduct.Width = 150
            '
            'dgtcDocument
            '
            Me.dgtcDocument.Format = ""
            Me.dgtcDocument.FormatInfo = Nothing
            Me.dgtcDocument.HeaderText = "Documento"
            Me.dgtcDocument.Width = 150
            '
            'dgtcTitular
            '
            Me.dgtcTitular.Format = ""
            Me.dgtcTitular.FormatInfo = Nothing
            Me.dgtcTitular.HeaderText = "Titular"
            Me.dgtcTitular.Width = 200
            '
            'dgtcFare
            '
            Me.dgtcFare.Format = "###,###,###.00"
            Me.dgtcFare.FormatInfo = Nothing
            Me.dgtcFare.HeaderText = "Tarifa"
            Me.dgtcFare.Width = 120
            '
            'dgtcFareWithtaxes
            '
            Me.dgtcFareWithtaxes.Format = ""
            Me.dgtcFareWithtaxes.FormatInfo = Nothing
            Me.dgtcFareWithtaxes.HeaderText = "Total"
            Me.dgtcFareWithtaxes.Width = 120
            '
            'ViewFiles
            '
            Me.ViewFiles.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.ViewFiles.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.ViewFiles.Location = New System.Drawing.Point(761, 303)
            Me.ViewFiles.Margin = New System.Windows.Forms.Padding(4)
            Me.ViewFiles.Name = "ViewFiles"
            Me.ViewFiles.Size = New System.Drawing.Size(143, 29)
            Me.ViewFiles.TabIndex = 18
            Me.ViewFiles.Text = "Ver Expedientes"
            Me.ViewFiles.UseVisualStyleBackColor = False
            '
            'cmdAddItem
            '
            Me.cmdAddItem.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.cmdAddItem.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.cmdAddItem.Location = New System.Drawing.Point(912, 303)
            Me.cmdAddItem.Margin = New System.Windows.Forms.Padding(4)
            Me.cmdAddItem.Name = "cmdAddItem"
            Me.cmdAddItem.Size = New System.Drawing.Size(121, 29)
            Me.cmdAddItem.TabIndex = 20
            Me.cmdAddItem.Text = "Agregar Item"
            Me.cmdAddItem.UseVisualStyleBackColor = False
            '
            'cmdDeleteItem
            '
            Me.cmdDeleteItem.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.cmdDeleteItem.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.cmdDeleteItem.Location = New System.Drawing.Point(1041, 303)
            Me.cmdDeleteItem.Margin = New System.Windows.Forms.Padding(4)
            Me.cmdDeleteItem.Name = "cmdDeleteItem"
            Me.cmdDeleteItem.Size = New System.Drawing.Size(121, 29)
            Me.cmdDeleteItem.TabIndex = 19
            Me.cmdDeleteItem.Text = "Eliminar Item"
            Me.cmdDeleteItem.UseVisualStyleBackColor = False
            '
            'gpbInvoice
            '
            Me.gpbInvoice.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.gpbInvoice.Controls.Add(Me.cboConditionOfSale)
            Me.gpbInvoice.Controls.Add(Me.UscLabel2)
            Me.gpbInvoice.Controls.Add(Me.UscLabel1)
            Me.gpbInvoice.Controls.Add(Me.cboUNegocio)
            Me.gpbInvoice.Controls.Add(Me.Label7)
            Me.gpbInvoice.Controls.Add(Me.txtServiceOrder)
            Me.gpbInvoice.Controls.Add(Me.lblGDS)
            Me.gpbInvoice.Controls.Add(Me.cboGDS)
            Me.gpbInvoice.Controls.Add(Me.Label2)
            Me.gpbInvoice.Controls.Add(Me.lblTmr)
            Me.gpbInvoice.Controls.Add(Me.txtTMR)
            Me.gpbInvoice.Controls.Add(Me.lblCoin)
            Me.gpbInvoice.Controls.Add(Me.cboCoin)
            Me.gpbInvoice.Controls.Add(Me.txtObservations)
            Me.gpbInvoice.Controls.Add(Me.lblObservations)
            Me.gpbInvoice.Controls.Add(Me.dtpInvoiceExpiration)
            Me.gpbInvoice.Controls.Add(Me.dtpInvoiceDate)
            Me.gpbInvoice.Controls.Add(Me.cbodestination)
            Me.gpbInvoice.Controls.Add(Me.cboSalesType)
            Me.gpbInvoice.Controls.Add(Me.lblSalesType)
            Me.gpbInvoice.Controls.Add(Me.Label6)
            Me.gpbInvoice.Controls.Add(Me.Label5)
            Me.gpbInvoice.Controls.Add(Me.lblDestination)
            Me.gpbInvoice.Controls.Add(Me.cboSalesMan)
            Me.gpbInvoice.Controls.Add(Me.cboAgent)
            Me.gpbInvoice.Controls.Add(Me.lblinvoicedate)
            Me.gpbInvoice.Controls.Add(Me.lblInvoiceExpiration)
            Me.gpbInvoice.Controls.Add(Me.txtPNR)
            Me.gpbInvoice.Controls.Add(Me.cmdDownloadPNR)
            Me.gpbInvoice.Location = New System.Drawing.Point(0, 84)
            Me.gpbInvoice.Margin = New System.Windows.Forms.Padding(4)
            Me.gpbInvoice.Name = "gpbInvoice"
            Me.gpbInvoice.Padding = New System.Windows.Forms.Padding(4)
            Me.gpbInvoice.Size = New System.Drawing.Size(1163, 217)
            Me.gpbInvoice.TabIndex = 25
            Me.gpbInvoice.TabStop = False
            Me.gpbInvoice.Text = "Datos de Factura"
            '
            'cboConditionOfSale
            '
            Me.cboConditionOfSale.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboConditionOfSale.FormattingEnabled = True
            Me.cboConditionOfSale.Items.AddRange(New Object() {"Contado", "Crédito"})
            Me.cboConditionOfSale.Location = New System.Drawing.Point(955, 148)
            Me.cboConditionOfSale.Name = "cboConditionOfSale"
            Me.cboConditionOfSale.Size = New System.Drawing.Size(196, 21)
            Me.cboConditionOfSale.TabIndex = 53
            '
            'UscLabel2
            '
            Me.UscLabel2.AutoSize = True
            Me.UscLabel2.Location = New System.Drawing.Point(955, 128)
            Me.UscLabel2.Name = "UscLabel2"
            Me.UscLabel2.Size = New System.Drawing.Size(100, 13)
            Me.UscLabel2.TabIndex = 54
            Me.UscLabel2.Text = "Condición de Venta"
            '
            'UscLabel1
            '
            Me.UscLabel1.AutoSize = True
            Me.UscLabel1.Location = New System.Drawing.Point(955, 20)
            Me.UscLabel1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.UscLabel1.Name = "UscLabel1"
            Me.UscLabel1.Size = New System.Drawing.Size(102, 13)
            Me.UscLabel1.TabIndex = 45
            Me.UscLabel1.Text = "Unidad de Negocio:"
            '
            'cboUNegocio
            '
            Me.cboUNegocio.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboUNegocio.Location = New System.Drawing.Point(955, 42)
            Me.cboUNegocio.Margin = New System.Windows.Forms.Padding(4)
            Me.cboUNegocio.Name = "cboUNegocio"
            Me.cboUNegocio.Size = New System.Drawing.Size(196, 21)
            Me.cboUNegocio.TabIndex = 10
            '
            'Label7
            '
            Me.Label7.AutoSize = True
            Me.Label7.Location = New System.Drawing.Point(213, 72)
            Me.Label7.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label7.Name = "Label7"
            Me.Label7.Size = New System.Drawing.Size(95, 13)
            Me.Label7.TabIndex = 43
            Me.Label7.Text = "Orden de Servicio:"
            '
            'txtServiceOrder
            '
            Me.txtServiceOrder.Location = New System.Drawing.Point(213, 94)
            Me.txtServiceOrder.Margin = New System.Windows.Forms.Padding(4)
            Me.txtServiceOrder.MaxLength = 20
            Me.txtServiceOrder.Name = "txtServiceOrder"
            Me.txtServiceOrder.Size = New System.Drawing.Size(153, 20)
            Me.txtServiceOrder.TabIndex = 42
            '
            'lblGDS
            '
            Me.lblGDS.AutoSize = True
            Me.lblGDS.Location = New System.Drawing.Point(955, 74)
            Me.lblGDS.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblGDS.Name = "lblGDS"
            Me.lblGDS.Size = New System.Drawing.Size(33, 13)
            Me.lblGDS.TabIndex = 41
            Me.lblGDS.Text = "GDS:"
            '
            'cboGDS
            '
            Me.cboGDS.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboGDS.Location = New System.Drawing.Point(955, 95)
            Me.cboGDS.Margin = New System.Windows.Forms.Padding(4)
            Me.cboGDS.Name = "cboGDS"
            Me.cboGDS.Size = New System.Drawing.Size(116, 21)
            Me.cboGDS.TabIndex = 15
            '
            'Label2
            '
            Me.Label2.AutoSize = True
            Me.Label2.Location = New System.Drawing.Point(1083, 72)
            Me.Label2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(33, 13)
            Me.Label2.TabIndex = 39
            Me.Label2.Text = "PNR:"
            '
            'lblTmr
            '
            Me.lblTmr.AutoSize = True
            Me.lblTmr.Location = New System.Drawing.Point(117, 72)
            Me.lblTmr.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblTmr.Name = "lblTmr"
            Me.lblTmr.Size = New System.Drawing.Size(34, 13)
            Me.lblTmr.TabIndex = 37
            Me.lblTmr.Text = "TRM:"
            '
            'txtTMR
            '
            Me.txtTMR.Location = New System.Drawing.Point(117, 94)
            Me.txtTMR.Margin = New System.Windows.Forms.Padding(4)
            Me.txtTMR.Name = "txtTMR"
            Me.txtTMR.Size = New System.Drawing.Size(84, 20)
            Me.txtTMR.TabIndex = 12
            Me.txtTMR.Text = "1"
            '
            'lblCoin
            '
            Me.lblCoin.AutoSize = True
            Me.lblCoin.Location = New System.Drawing.Point(21, 72)
            Me.lblCoin.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblCoin.Name = "lblCoin"
            Me.lblCoin.Size = New System.Drawing.Size(49, 13)
            Me.lblCoin.TabIndex = 34
            Me.lblCoin.Text = "Moneda:"
            '
            'cboCoin
            '
            Me.cboCoin.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboCoin.Location = New System.Drawing.Point(21, 94)
            Me.cboCoin.Margin = New System.Windows.Forms.Padding(4)
            Me.cboCoin.Name = "cboCoin"
            Me.cboCoin.Size = New System.Drawing.Size(87, 21)
            Me.cboCoin.TabIndex = 11
            '
            'txtObservations
            '
            Me.txtObservations.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
            Me.txtObservations.Location = New System.Drawing.Point(21, 149)
            Me.txtObservations.Margin = New System.Windows.Forms.Padding(4)
            Me.txtObservations.MaxLength = 8000
            Me.txtObservations.Multiline = True
            Me.txtObservations.Name = "txtObservations"
            Me.txtObservations.ScrollBars = System.Windows.Forms.ScrollBars.Both
            Me.txtObservations.Size = New System.Drawing.Size(927, 59)
            Me.txtObservations.TabIndex = 17
            '
            'lblObservations
            '
            Me.lblObservations.AutoSize = True
            Me.lblObservations.Location = New System.Drawing.Point(21, 126)
            Me.lblObservations.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblObservations.Name = "lblObservations"
            Me.lblObservations.Size = New System.Drawing.Size(81, 13)
            Me.lblObservations.TabIndex = 31
            Me.lblObservations.Text = "Observaciones:"
            '
            'dtpInvoiceExpiration
            '
            Me.dtpInvoiceExpiration.CustomFormat = "dd/MM/yyyy"
            Me.dtpInvoiceExpiration.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpInvoiceExpiration.Location = New System.Drawing.Point(181, 42)
            Me.dtpInvoiceExpiration.Margin = New System.Windows.Forms.Padding(4)
            Me.dtpInvoiceExpiration.Name = "dtpInvoiceExpiration"
            Me.dtpInvoiceExpiration.Size = New System.Drawing.Size(185, 20)
            Me.dtpInvoiceExpiration.TabIndex = 7
            '
            'dtpInvoiceDate
            '
            Me.dtpInvoiceDate.CustomFormat = "dd/MM/yyyy"
            Me.dtpInvoiceDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpInvoiceDate.Location = New System.Drawing.Point(21, 42)
            Me.dtpInvoiceDate.Margin = New System.Windows.Forms.Padding(4)
            Me.dtpInvoiceDate.Name = "dtpInvoiceDate"
            Me.dtpInvoiceDate.Size = New System.Drawing.Size(148, 20)
            Me.dtpInvoiceDate.TabIndex = 6
            '
            'cbodestination
            '
            Me.cbodestination.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cbodestination.Location = New System.Drawing.Point(737, 94)
            Me.cbodestination.Margin = New System.Windows.Forms.Padding(4)
            Me.cbodestination.Name = "cbodestination"
            Me.cbodestination.Size = New System.Drawing.Size(208, 21)
            Me.cbodestination.TabIndex = 14
            '
            'cboSalesType
            '
            Me.cboSalesType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboSalesType.Location = New System.Drawing.Point(737, 42)
            Me.cboSalesType.Margin = New System.Windows.Forms.Padding(4)
            Me.cboSalesType.Name = "cboSalesType"
            Me.cboSalesType.Size = New System.Drawing.Size(208, 21)
            Me.cboSalesType.TabIndex = 9
            '
            'lblSalesType
            '
            Me.lblSalesType.AutoSize = True
            Me.lblSalesType.Location = New System.Drawing.Point(737, 20)
            Me.lblSalesType.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblSalesType.Name = "lblSalesType"
            Me.lblSalesType.Size = New System.Drawing.Size(57, 13)
            Me.lblSalesType.TabIndex = 21
            Me.lblSalesType.Text = "Tipo Viaje:"
            '
            'Label6
            '
            Me.Label6.AutoSize = True
            Me.Label6.Location = New System.Drawing.Point(384, 20)
            Me.Label6.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label6.Name = "Label6"
            Me.Label6.Size = New System.Drawing.Size(56, 13)
            Me.Label6.TabIndex = 20
            Me.Label6.Text = "Vendedor:"
            '
            'Label5
            '
            Me.Label5.AutoSize = True
            Me.Label5.Location = New System.Drawing.Point(384, 72)
            Me.Label5.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label5.Name = "Label5"
            Me.Label5.Size = New System.Drawing.Size(67, 13)
            Me.Label5.TabIndex = 19
            Me.Label5.Text = "Tiqueteador:"
            '
            'lblDestination
            '
            Me.lblDestination.AutoSize = True
            Me.lblDestination.Location = New System.Drawing.Point(737, 72)
            Me.lblDestination.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblDestination.Name = "lblDestination"
            Me.lblDestination.Size = New System.Drawing.Size(46, 13)
            Me.lblDestination.TabIndex = 18
            Me.lblDestination.Text = "Destino:"
            '
            'cboSalesMan
            '
            Me.cboSalesMan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboSalesMan.Location = New System.Drawing.Point(384, 42)
            Me.cboSalesMan.Margin = New System.Windows.Forms.Padding(4)
            Me.cboSalesMan.Name = "cboSalesMan"
            Me.cboSalesMan.Size = New System.Drawing.Size(344, 21)
            Me.cboSalesMan.TabIndex = 8
            '
            'cboAgent
            '
            Me.cboAgent.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboAgent.Location = New System.Drawing.Point(384, 94)
            Me.cboAgent.Margin = New System.Windows.Forms.Padding(4)
            Me.cboAgent.Name = "cboAgent"
            Me.cboAgent.Size = New System.Drawing.Size(344, 21)
            Me.cboAgent.TabIndex = 13
            '
            'lblinvoicedate
            '
            Me.lblinvoicedate.AutoSize = True
            Me.lblinvoicedate.Location = New System.Drawing.Point(21, 20)
            Me.lblinvoicedate.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblinvoicedate.Name = "lblinvoicedate"
            Me.lblinvoicedate.Size = New System.Drawing.Size(79, 13)
            Me.lblinvoicedate.TabIndex = 10
            Me.lblinvoicedate.Text = "Fecha Factura:"
            '
            'lblInvoiceExpiration
            '
            Me.lblInvoiceExpiration.AutoSize = True
            Me.lblInvoiceExpiration.Location = New System.Drawing.Point(185, 20)
            Me.lblInvoiceExpiration.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblInvoiceExpiration.Name = "lblInvoiceExpiration"
            Me.lblInvoiceExpiration.Size = New System.Drawing.Size(101, 13)
            Me.lblInvoiceExpiration.TabIndex = 12
            Me.lblInvoiceExpiration.Text = "Fecha Vencimiento:"
            '
            'txtPNR
            '
            Me.txtPNR.Location = New System.Drawing.Point(1085, 94)
            Me.txtPNR.Margin = New System.Windows.Forms.Padding(4)
            Me.txtPNR.MaxLength = 6
            Me.txtPNR.Name = "txtPNR"
            Me.txtPNR.Size = New System.Drawing.Size(68, 20)
            Me.txtPNR.TabIndex = 15
            '
            'cmdDownloadPNR
            '
            Me.cmdDownloadPNR.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.cmdDownloadPNR.Location = New System.Drawing.Point(1087, 116)
            Me.cmdDownloadPNR.Margin = New System.Windows.Forms.Padding(4)
            Me.cmdDownloadPNR.Name = "cmdDownloadPNR"
            Me.cmdDownloadPNR.Size = New System.Drawing.Size(64, 25)
            Me.cmdDownloadPNR.TabIndex = 16
            Me.cmdDownloadPNR.Text = "Descargar"
            Me.cmdDownloadPNR.UseVisualStyleBackColor = False
            '
            'gpbCustomer
            '
            Me.gpbCustomer.Controls.Add(Me.txtPhone)
            Me.gpbCustomer.Controls.Add(Me.Label4)
            Me.gpbCustomer.Controls.Add(Me.lblAddress)
            Me.gpbCustomer.Controls.Add(Me.Label1)
            Me.gpbCustomer.Controls.Add(Me.cmdCustomerSearch)
            Me.gpbCustomer.Controls.Add(Me.lblCustomer)
            Me.gpbCustomer.Controls.Add(Me.txtCustomer)
            Me.gpbCustomer.Controls.Add(Me.txtIdentification)
            Me.gpbCustomer.Controls.Add(Me.txtAddress)
            Me.gpbCustomer.Location = New System.Drawing.Point(0, 0)
            Me.gpbCustomer.Margin = New System.Windows.Forms.Padding(4)
            Me.gpbCustomer.Name = "gpbCustomer"
            Me.gpbCustomer.Padding = New System.Windows.Forms.Padding(4)
            Me.gpbCustomer.Size = New System.Drawing.Size(1163, 82)
            Me.gpbCustomer.TabIndex = 24
            Me.gpbCustomer.TabStop = False
            Me.gpbCustomer.Text = "Datos del Cliente"
            '
            'txtPhone
            '
            Me.txtPhone.Location = New System.Drawing.Point(999, 42)
            Me.txtPhone.Margin = New System.Windows.Forms.Padding(4)
            Me.txtPhone.Name = "txtPhone"
            Me.txtPhone.ReadOnly = True
            Me.txtPhone.Size = New System.Drawing.Size(132, 20)
            Me.txtPhone.TabIndex = 5
            '
            'Label4
            '
            Me.Label4.AutoSize = True
            Me.Label4.Location = New System.Drawing.Point(997, 12)
            Me.Label4.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label4.Name = "Label4"
            Me.Label4.Size = New System.Drawing.Size(52, 13)
            Me.Label4.TabIndex = 17
            Me.Label4.Text = "Telefono:"
            '
            'lblAddress
            '
            Me.lblAddress.AutoSize = True
            Me.lblAddress.Location = New System.Drawing.Point(757, 16)
            Me.lblAddress.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblAddress.Name = "lblAddress"
            Me.lblAddress.Size = New System.Drawing.Size(55, 13)
            Me.lblAddress.TabIndex = 16
            Me.lblAddress.Text = "Dirección:"
            '
            'Label1
            '
            Me.Label1.AutoSize = True
            Me.Label1.Location = New System.Drawing.Point(21, 16)
            Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(73, 13)
            Me.Label1.TabIndex = 15
            Me.Label1.Text = "Identificación:"
            '
            'cmdCustomerSearch
            '
            Me.cmdCustomerSearch.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.cmdCustomerSearch.Location = New System.Drawing.Point(221, 38)
            Me.cmdCustomerSearch.Margin = New System.Windows.Forms.Padding(4)
            Me.cmdCustomerSearch.Name = "cmdCustomerSearch"
            Me.cmdCustomerSearch.Size = New System.Drawing.Size(32, 23)
            Me.cmdCustomerSearch.TabIndex = 2
            Me.cmdCustomerSearch.Text = "..."
            Me.ttAdvanceSearch.SetToolTip(Me.cmdCustomerSearch, "Busqueda Avanzada")
            Me.cmdCustomerSearch.UseVisualStyleBackColor = False
            '
            'lblCustomer
            '
            Me.lblCustomer.AutoSize = True
            Me.lblCustomer.Location = New System.Drawing.Point(258, 16)
            Me.lblCustomer.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblCustomer.Name = "lblCustomer"
            Me.lblCustomer.Size = New System.Drawing.Size(82, 13)
            Me.lblCustomer.TabIndex = 7
            Me.lblCustomer.Text = "Nombre Cliente:"
            '
            'txtCustomer
            '
            Me.txtCustomer.Location = New System.Drawing.Point(261, 40)
            Me.txtCustomer.Margin = New System.Windows.Forms.Padding(4)
            Me.txtCustomer.Name = "txtCustomer"
            Me.txtCustomer.ReadOnly = True
            Me.txtCustomer.Size = New System.Drawing.Size(491, 20)
            Me.txtCustomer.TabIndex = 3
            '
            'txtIdentification
            '
            Me.txtIdentification.Location = New System.Drawing.Point(18, 42)
            Me.txtIdentification.Margin = New System.Windows.Forms.Padding(4)
            Me.txtIdentification.Name = "txtIdentification"
            Me.txtIdentification.Size = New System.Drawing.Size(197, 20)
            Me.txtIdentification.TabIndex = 1
            '
            'txtAddress
            '
            Me.txtAddress.Location = New System.Drawing.Point(760, 42)
            Me.txtAddress.Margin = New System.Windows.Forms.Padding(4)
            Me.txtAddress.Name = "txtAddress"
            Me.txtAddress.ReadOnly = True
            Me.txtAddress.Size = New System.Drawing.Size(231, 20)
            Me.txtAddress.TabIndex = 4
            '
            'pnlEnd
            '
            Me.pnlEnd.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
            Me.pnlEnd.Controls.Add(Me.CmdBill)
            Me.pnlEnd.Controls.Add(Me.cmdReference)
            Me.pnlEnd.Controls.Add(Me.cmdFile)
            Me.pnlEnd.Controls.Add(Me.txtTotal)
            Me.pnlEnd.Controls.Add(Me.Label3)
            Me.pnlEnd.Dock = System.Windows.Forms.DockStyle.Bottom
            Me.pnlEnd.Location = New System.Drawing.Point(0, 575)
            Me.pnlEnd.Margin = New System.Windows.Forms.Padding(4)
            Me.pnlEnd.Name = "pnlEnd"
            Me.pnlEnd.Size = New System.Drawing.Size(1174, 48)
            Me.pnlEnd.TabIndex = 34
            '
            'CmdBill
            '
            Me.CmdBill.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.CmdBill.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.CmdBill.Enabled = False
            Me.CmdBill.Location = New System.Drawing.Point(1079, 4)
            Me.CmdBill.Margin = New System.Windows.Forms.Padding(4)
            Me.CmdBill.Name = "CmdBill"
            Me.CmdBill.Size = New System.Drawing.Size(78, 25)
            Me.CmdBill.TabIndex = 22
            Me.CmdBill.Text = "Factura"
            Me.CmdBill.UseVisualStyleBackColor = False
            '
            'cmdReference
            '
            Me.cmdReference.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.cmdReference.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.cmdReference.Enabled = False
            Me.cmdReference.Location = New System.Drawing.Point(999, 4)
            Me.cmdReference.Margin = New System.Windows.Forms.Padding(4)
            Me.cmdReference.Name = "cmdReference"
            Me.cmdReference.Size = New System.Drawing.Size(78, 25)
            Me.cmdReference.TabIndex = 21
            Me.cmdReference.Text = "Remisión"
            Me.cmdReference.UseVisualStyleBackColor = False
            '
            'cmdFile
            '
            Me.cmdFile.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.cmdFile.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.cmdFile.Location = New System.Drawing.Point(915, 4)
            Me.cmdFile.Margin = New System.Windows.Forms.Padding(4)
            Me.cmdFile.Name = "cmdFile"
            Me.cmdFile.Size = New System.Drawing.Size(78, 25)
            Me.cmdFile.TabIndex = 28
            Me.cmdFile.Text = "Expediente"
            Me.cmdFile.UseVisualStyleBackColor = False
            '
            'txtTotal
            '
            Me.txtTotal.Location = New System.Drawing.Point(56, 0)
            Me.txtTotal.Margin = New System.Windows.Forms.Padding(4)
            Me.txtTotal.Name = "txtTotal"
            Me.txtTotal.ReadOnly = True
            Me.txtTotal.Size = New System.Drawing.Size(144, 20)
            Me.txtTotal.TabIndex = 26
            Me.txtTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'Label3
            '
            Me.Label3.AutoSize = True
            Me.Label3.Dock = System.Windows.Forms.DockStyle.Left
            Me.Label3.Location = New System.Drawing.Point(0, 0)
            Me.Label3.Name = "Label3"
            Me.Label3.Size = New System.Drawing.Size(34, 13)
            Me.Label3.TabIndex = 27
            Me.Label3.Text = "Total:"
            '
            'TabPrint
            '
            Me.TabPrint.Controls.Add(Me.btnExportar)
            Me.TabPrint.Controls.Add(Me.Print)
            Me.TabPrint.Controls.Add(Me.PrintViewer)
            Me.TabPrint.Location = New System.Drawing.Point(4, 22)
            Me.TabPrint.Margin = New System.Windows.Forms.Padding(4)
            Me.TabPrint.Name = "TabPrint"
            Me.TabPrint.Size = New System.Drawing.Size(1174, 623)
            Me.TabPrint.TabIndex = 2
            Me.TabPrint.Text = "Vista Impresión"
            '
            'btnExportar
            '
            Me.btnExportar.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.btnExportar.FlatStyle = System.Windows.Forms.FlatStyle.Popup
            Me.btnExportar.Image = CType(resources.GetObject("btnExportar.Image"), System.Drawing.Image)
            Me.btnExportar.Location = New System.Drawing.Point(406, 3)
            Me.btnExportar.Margin = New System.Windows.Forms.Padding(4)
            Me.btnExportar.Name = "btnExportar"
            Me.btnExportar.Size = New System.Drawing.Size(32, 23)
            Me.btnExportar.TabIndex = 2
            Me.btnExportar.UseVisualStyleBackColor = False
            '
            'Print
            '
            Me.Print.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.Print.FlatStyle = System.Windows.Forms.FlatStyle.Popup
            Me.Print.ForeColor = System.Drawing.SystemColors.Control
            Me.Print.ImageIndex = 11
            Me.Print.ImageList = Me.imgListToolBar
            Me.Print.Location = New System.Drawing.Point(368, 3)
            Me.Print.Margin = New System.Windows.Forms.Padding(4)
            Me.Print.Name = "Print"
            Me.Print.RightToLeft = System.Windows.Forms.RightToLeft.No
            Me.Print.Size = New System.Drawing.Size(32, 23)
            Me.Print.TabIndex = 1
            Me.Print.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            Me.Print.UseVisualStyleBackColor = False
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
            'PrintViewer
            '
            Me.PrintViewer.ActiveViewIndex = -1
            Me.PrintViewer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
            Me.PrintViewer.Cursor = System.Windows.Forms.Cursors.Default
            Me.PrintViewer.Dock = System.Windows.Forms.DockStyle.Fill
            Me.PrintViewer.Location = New System.Drawing.Point(0, 0)
            Me.PrintViewer.Margin = New System.Windows.Forms.Padding(4)
            Me.PrintViewer.Name = "PrintViewer"
            Me.PrintViewer.ShowExportButton = False
            Me.PrintViewer.ShowGroupTreeButton = False
            Me.PrintViewer.ShowPrintButton = False
            Me.PrintViewer.ShowRefreshButton = False
            Me.PrintViewer.Size = New System.Drawing.Size(1174, 623)
            Me.PrintViewer.TabIndex = 0
            '
            'frmInvoiceUC
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.tabListDetail)
            Me.Margin = New System.Windows.Forms.Padding(4)
            Me.Name = "frmInvoiceUC"
            Me.Size = New System.Drawing.Size(1182, 708)
            Me.Controls.SetChildIndex(Me.tabListDetail, 0)
            Me.tabListDetail.ResumeLayout(False)
            Me.tabList.ResumeLayout(False)
            CType(Me.grdListInvoice, System.ComponentModel.ISupportInitialize).EndInit()
            Me.tabInvoice.ResumeLayout(False)
            CType(Me.grdInvoiceDetails, System.ComponentModel.ISupportInitialize).EndInit()
            Me.gpbInvoice.ResumeLayout(False)
            Me.gpbInvoice.PerformLayout()
            Me.gpbCustomer.ResumeLayout(False)
            Me.gpbCustomer.PerformLayout()
            Me.pnlEnd.ResumeLayout(False)
            Me.pnlEnd.PerformLayout()
            Me.TabPrint.ResumeLayout(False)
            Me.ResumeLayout(False)

        End Sub
#End Region
        Private Sub frmInvoiceUC_KeyDown(sender As Object, e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown
            Try
                If e.KeyData = System.Windows.Forms.Keys.Control + System.Windows.Forms.Keys.F Then
                    CreateInvoice()
                ElseIf e.KeyData = System.Windows.Forms.Keys.Control + System.Windows.Forms.Keys.E Then
                    CreateFile()
                ElseIf e.KeyData = System.Windows.Forms.Keys.Control + System.Windows.Forms.Keys.R Then
                    createReference()
                End If
            Catch ex As Exception

            End Try
        End Sub

        Private Sub frmCustomer_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Me.mFechaActual = DateAndTime.Now.Year & DateAndTime.Now.Month & DateAndTime.Now.Day
            Dim clsInvoice As New clsInvoice

            'If Integra_Base.GlobalVars.MblnhandledEB Then
            '    TimerToValidateResolution()
            'End If

            If Integra_Base.GlobalVars.MblnisService Then
                cboSalesType.Visible = False
                cbodestination.Visible = False
                cboGDS.Visible = False
                txtPNR.Visible = False
                lblSalesType.Visible = False
                lblDestination.Visible = False
                lblGDS.Visible = False
                Label2.Visible = False
                cmdDownloadPNR.Visible = False
                Label5.Text = "Asesor"
                'UscLabel2.Location = New Point(737, 20)
                'cboConditionOfSale.Location = New Point(737, 42)
            Else
                cboSalesType.Visible = True
                cbodestination.Visible = True
                cboGDS.Visible = True
                txtPNR.Visible = True
                lblSalesType.Visible = True
                lblDestination.Visible = True
                lblGDS.Visible = True
                Label2.Visible = True
                Label5.Text = "Tiqueteador"
                cmdDownloadPNR.Visible = True
                'UscLabel2.Location = New Point(955, 128)
                'cboConditionOfSale.Location = New Point(955, 148)
            End If





            ManualElement = 10000
            Me.Cursor = Cursors.WaitCursor
            'Call mLoadListInvoice(False, DateAdd(DateInterval.Day, -1, Now), Now) ' Cargar listado de factura
            ' // Bind activities to comboBoxActivities
            Try
                Call LoadProducts(gintTravelAgencyBranchID)
                Call LoadDestinationAndGDS()
                Call LoadEmployees()
                Call LoadCoins()
                Call LoadBUnit()
                'OJH 12/06/2007
                Call LoadParameters()

                dgtbcProduct.ComboBox.DataSource = dsProducts.Tables(PRODUCTS)
                dgtbcProduct.ComboBox.DisplayMember = "Description"
                dgtbcProduct.ComboBox.ValueMember = "ID"
                grdInvoiceDetails.PreferredRowHeight = dgtbcProduct.ComboBox.Height + 5
            Catch ex As Exception
                Dim exe As New IntegraExceptions.clsException
                exe.SaveException(ex.Message.ToString, ex.StackTrace.ToString, System.Reflection.MethodInfo.GetCurrentMethod.Name, "", ex.Source.ToString)
                MessageBox.Show("Imposible cargar formulario" & vbNewLine & ex.Message, "Carga de formulario", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try
            Me.Cursor = Cursors.Default

            gTlbActivatedEdition()
            gTlbActivateNavigation()
            gTlbSaveToolBarState(Me.Name)
            loadTRM(DOLARES)

            If IsNumeric(txtTMR.Text) Then
                TRM = CDec(txtTMR.Text)
            End If

            Dim oItem As Object

            For Each oItem In gcolPermission

                If oItem.code = AnularFac Then    'anulacion
                    blnDel = True
                End If
                If oItem.code = CobrarFee Then
                    bFee = True
                End If
                If oItem.code = ElaboraFacturaFechaFutura Then
                    bElaboraFacturaFechaFutura = True
                End If
            Next
            'epiraneque, control impresión original factura 13/09/2006
            Me.chkOriginal.Checked = True

            'Valida que solo se tenga activado una configuracion del Fee (Por Agencia o por Cliente)
            If bFee = True And gbolFee = True Then
                MsgBox("El sistema ha detectado que tiene activado la aplicacion del Fee por agencia y por cliente. " +
                       "Para poder continuar solo debe tener activo un tipo de aplicación de Fee y luego reinicie la aplicacion.", MsgBoxStyle.Exclamation, "Multiples Fee Configurados")
                'Me.BeginInvoke(New MethodInvoker(AddressOf Me.Dispose))
                RaiseEvent Desechar(Me.tagID)
                Exit Sub
            End If

            If gbolUEN = False Then
                UscLabel1.Visible = False
                cboUNegocio.Visible = False
            Else
                UscLabel1.Visible = True
                cboUNegocio.Visible = True

            End If

            'Carga la informacion de la agencia como proveedora del servicio FEE
            Call LoadAgencyFeeInfo()

            If ControlImp Then
                Me.chkOriginal.Visible = True

                ' Se incluye validacion que no permita crear,anular facturas desde este modulo 09/01/2007
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
                gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
                gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)

                Call gTlbSaveToolBarState(Me.Name)
            Else
                Me.chkOriginal.Visible = False
            End If

            timer = New Timer()
            timer.Interval = 1

            AddHandler timer.Tick, AddressOf timer_Click

            timer.Start()



        End Sub

        Private Sub TimerToValidateResolution()
            time_Res = New Timer()
            time_Res.Interval = 20000
            AddHandler time_Res.Tick, AddressOf validate_res_event
            time_Res.Start()
        End Sub

        Private Sub validate_res_event(sender As Object, e As EventArgs)

            Try
                time_Res.Stop()
                ValidateResolution()
                If Not IsNothing(MessageDay) AndAlso Not MessageDay.Equals("") Then
                    Me.ShowRed = True
                    Me.Tittle = "Facturación - " & MessageDay
                Else
                    Me.Tittle = "Facturación"
                    Me.ShowRed = False
                End If
                time_Res.Start()
            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
        End Sub

        Private Sub ValidateResolution()
            'Dim dsState As DataSet
            'Dim objDatabase As New DataBaseCompV2.clsDbOperation
            'Dim objparam1 As SqlClient.SqlParameter
            'Try
            '    objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
            '    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            '    objParameters = New Collection


            '    AddParameter("@intTravelAgencyBranchId", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)


            '    objDatabase.SPName = "FE_ValidateResolutionVen"

            '    If objDatabase.ExecuteSP(objParameters) Then
            '        ' objparam1 = objParameters.Item(objParameters.Count)
            '        dsState = objDatabase.Dataset
            '        If Not IsDBNull(dsState.Tables(0).Rows(0)("MensajeDias")) AndAlso Not dsState.Tables(0).Rows(0)("MensajeDias").ToString().Equals("") Then
            '            MessageDay = dsState.Tables(0).Rows(0)("MensajeDias").ToString()
            '        ElseIf Not IsDBNull(dsState.Tables(0).Rows(0)("MensajeNroFacturas")) AndAlso Not dsState.Tables(0).Rows(0)("MensajeNroFacturas").ToString().Equals("") Then
            '            MessageDay = dsState.Tables(0).Rows(0)("MensajeNroFacturas").ToString()
            '        End If
            '    Else
            '        Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            '    End If
            'Catch ex As Exception
            '    Throw New System.Exception(ex.Message)
            'End Try
            MessageDay = "OK"
        End Sub

        Private Sub timer_Click(s As Object, eventarg As EventArgs)

            DirectCast(s, Timer).Stop()

            If mblnEsDA Then
                LoadFilesFromDA()
            End If

        End Sub

        Public Sub LoadFilesFromDA()

            isTemporal = False
            isFromDA = True
            Call NewItem()
            Call LoadDestinationAndGDS()
            Const CONTADO As String = "Contado" 'constante para el manejo de la condición de venta
            Me.txtIdentification.Text = Me.mstrCustomerIDFromFile
            If Len(txtIdentification.Text) > 2 Then
                objCustomer = New Customer.clsCustomer
                Try

                    With objCustomer

                        .UdlFileName = gstrBackOfficeUDLName
                        .ThirdParty.TravelAgencyBranchID = gintTravelAgencyBranchID
                        ' .ThirdParty.ThirdPartyTypeID = 1
                        .ThirdParty.DocumentNumber = txtIdentification.Text
                        .ThirdParty.FirstName = "%"
                        .ThirdParty.LastName = "%"
                        .Load()
                        .SeriveOrder = ""


                        If Not objCustomer.Enabled Then
                            MessageBox.Show("Cliente no se encuentra habilitado", "Cliente inactivo", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                            ClearCustomerBoxes()
                            objCustomer = Nothing
                            Exit Sub
                        End If

                        'If objCustomer.CreditQuota <= 0 Then
                        '    Dim dlgRes As DialogResult
                        '    dlgRes = MessageBox.Show("El cliente no tiene cupo disponible, Desea continuar", _
                        '            "Cliente Sin Cupo Disponible", _
                        '            MessageBoxButtons.YesNo, _
                        '            MessageBoxIcon.Question)
                        '    If dlgRes = DialogResult.No Then
                        '        ClearCustomerBoxes()
                        '        objCustomer = Nothing
                        '        Exit Sub
                        '    End If
                        'End If
                        cboConditionOfSale.SelectedItem = objCustomer.ConditionOfSale
                        If objCustomer.ConditionOfSale <> CONTADO Then

                            CreditAvailableQuota = True
                            If (objCustomer.CreditQuota - objCustomer.CreditAvailableQuota) <= 0 Then

                                mintTipoMensajeEnum = TipoMensajeEnum.SinCupo

                                Dim dlgRes As DialogResult
                                dlgRes = MessageBox.Show("El cliente no tiene cupo disponible, Desea continuar",
                                        "Cliente Sin Cupo Disponible",
                                        MessageBoxButtons.YesNo,
                                        MessageBoxIcon.Question)
                                CreditAvailableQuota = False
                                If dlgRes = DialogResult.No Then
                                    ClearCustomerBoxes()
                                    objCustomer = Nothing
                                    Exit Sub
                                End If
                            Else
                                If (objCustomer.CreditQuota - objCustomer.CreditAvailableQuota) = 1 Then
                                    mintTipoMensajeEnum = TipoMensajeEnum.Cupo1
                                    MessageBox.Show("El cupo asignado del cliente es de: " & FormatCurrency((Math.Round(objCustomer.CreditQuota, 2)), 2) &
                                                                                    vbCrLf & "El cupo disponible del cliente es de 1 Peso" &
                                                                                    vbCrLf & "Total en Remisiones es de: " & FormatCurrency(objCustomer.TotalReference, 2),
                                                                                    "Cupo Disponible del Cliente",
                                                                                    MessageBoxButtons.OK,
                                                                                    MessageBoxIcon.Information)
                                Else
                                    mintTipoMensajeEnum = TipoMensajeEnum.Cupo2
                                    MessageBox.Show("El cupo asignado del cliente es de: " & FormatCurrency((Math.Round(objCustomer.CreditQuota, 2)), 2) &
                                                                                    vbCrLf & "El cupo disponible del cliente es de: " & FormatCurrency((Math.Round(objCustomer.CreditQuota - objCustomer.CreditAvailableQuota, 2)), 2) &
                                                                                    vbCrLf & "Total en Remisiones es de: " & FormatCurrency(objCustomer.TotalReference, 2),
                                                                                    "Cupo Disponible del Cliente",
                                                                                    MessageBoxButtons.OK,
                                                                                    MessageBoxIcon.Information)
                                End If
                            End If
                        End If

                        cmdDownloadPNR.Enabled = True
                        PopulateCustomer()
                        Dim oFile As New Billing.clsFile
                        Dim frmFileList As frmFilesfromCustomer
                        oFile.UdlFileName = gstrBackOfficeUDLName


                        If objCustomer Is Nothing Then
                            MessageBox.Show("Debe seleccionar un cliente", "Agregar Item", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                            Exit Sub
                        End If

                        Try

                            frmFileList = New frmFilesfromCustomer
                            frmFileList.CustomerName = txtCustomer.Text
                            frmFileList.dtTiqueteador = Me.cboAgent.DataSource
                            frmFileList.dtVendedor = Me.cboSalesMan.DataSource
                            frmFileList.CustomerId = txtCustomer.Tag
                            frmFileList.booCCost = objCustomer.HCostCenter
                            frmFileList.booIDE = objCustomer.HEmployees

                            frmFileList.DsFiles = oFile.List(txtCustomer.Tag, gintTravelAgencyBranchID)

                            frmFileList.AutomatedLoadFile(mFileIDs)


                            ' frmFileList.ShowDialog()
                            If frmFileList.OkResponse Then
                                dsPNR = frmFileList.File
                                'Se agrega un parametro 1 para reconocer que es una factura Existente o 
                                '2 si se necesita recargar el encabezado, 3 caso de Item para no recargar la TRM 12/04/2010
                                'PopulateDetails(2)
                                PopulateDetailsExped(1)
                                'Cuando viene mas de 1 exped. se reestablece el encabezado por defecto del cliente
                                If dsPNR.Tables(0).Rows.Count > 1 Then


                                    PopulateCustomer()


                                    Dim dsData As New DataSet
                                    dsData = gListAllDestinations()

                                    Me.cbodestination.DataSource = Nothing
                                    Me.cbodestination.Items.Clear()
                                    Me.cbodestination.DataSource = dsData.Tables(0)
                                    Me.cbodestination.DisplayMember = "Name"
                                    Me.cbodestination.ValueMember = "ID"
                                    Me.cbodestination.SelectedValue = 0

                                    Me.cboSalesType.DataSource = Nothing
                                    Me.cboSalesType.Items.Clear()
                                    Me.cboSalesType.DataSource = dsData.Tables(1)
                                    Me.cboSalesType.DisplayMember = "Name"
                                    Me.cboSalesType.ValueMember = "ID"
                                    Me.cboSalesType.SelectedValue = 0

                                End If

                                FromFile = True
                                'cmdFile.Enabled = False
                                cmdAddItem.Enabled = True

                            End If
                        Catch ex As Exception
                            FromFile = False
                            Dim exe As New IntegraExceptions.clsException
                            exe.SaveException(ex.Message.ToString, ex.StackTrace.ToString, System.Reflection.MethodInfo.GetCurrentMethod.Name, "", ex.Source.ToString)

                            MessageBox.Show("Imposible Traer listado. Debe seleccionar el encabezado del Expediente", "Expedientes", MessageBoxButtons.OK)
                        End Try


                    End With
                Catch ex As Exception
                    Dim exe As New IntegraExceptions.clsException
                    exe.SaveException(ex.Message.ToString, ex.StackTrace.ToString, System.Reflection.MethodInfo.GetCurrentMethod.Name, "", ex.Source.ToString)

                    MsgBox(ex.InnerException)
                    ClearCustomerBoxes()
                    objCustomer = Nothing
                    ShowCustomerSearchForm()
                End Try
            End If

            'isTemporal = True


        End Sub

        Private Sub LoadAgencyFeeInfo()
            Dim objFee As New clsFeeCliente
            Dim dsAgencyFee As DataSet
            objFee.UdlFileName = gstrBackOfficeUDLName
            Try
                dsAgencyFee = objFee.GetAgencyFeeInfo().DataSet

                If Not IsNothing(dsAgencyFee) Then
                    If dsAgencyFee.Tables.Count > 0 Then
                        If dsAgencyFee.Tables(0).Rows.Count > 0 Then
                            AgencyFeeSupplierId = dsAgencyFee.Tables(0).Rows(0).Item(0)
                            AgencyFeeSupplierName = dsAgencyFee.Tables(0).Rows(0).Item(1)
                        Else
                            MessageBox.Show("Imposible cargar la información de la agencia proveedora del FEE", "Información Agencia Fee", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        End If
                    Else
                        MessageBox.Show("Imposible cargar la información de la agencia proveedora del FEE", "Información Agencia Fee", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End If
                Else
                    MessageBox.Show("Imposible cargar la información de la agencia proveedora del FEE", "Información Agencia Fee", MessageBoxButtons.OK, MessageBoxIcon.Error)

                End If

            Catch ex As Exception
                MessageBox.Show("Imposible cargar la información de la agencia proveedora del FEE", "Información Agencia Fee", MessageBoxButtons.OK, MessageBoxIcon.Error)

            End Try
        End Sub

        Private Sub loadTRM(ByVal CoinIataCode As String)
            Dim dsState As DataSet
            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            Dim objparam1 As SqlClient.SqlParameter

            objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objParameters = New Collection

            AddParameter("@trmDate", DbType.DateTime, dtpInvoiceDate.Value.ToShortDateString, ParameterDirection.Input)
            AddParameter("@intTravelAgencyBranchId", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)
            AddParameter("@CoinIATACode", DbType.String, CoinIataCode, ParameterDirection.Input)
            AddParameter("@TRMVALUE", DbType.Double, 0, ParameterDirection.InputOutput)

            objDatabase.SPName = "sp_LOADTRMAdmin"

            If objDatabase.ExecuteSP(objParameters) Then
                ' objparam1 = objParameters.Item(objParameters.Count)
                txtTMR.Text = objParameters.Item(objParameters.Count).Value
                txtTMR.Text = Format(CDec(txtTMR.Text), "###,###.00")
            Else
                Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            End If
        End Sub

        Private Function LoadPaymentCharacteristics()
            If oTravelFile Is Nothing Then
                oTravelFile = New Billing.clsFile
            End If
            oTravelFile.UdlFileName = gstrBackOfficeUDLName
            oTravelFile.CustomerID = txtCustomer.Tag
            dsPaymentMethods = oTravelFile.LoadPaymentCharacteristics()

            '''''''''''''''''''   aqui adicionar la tabla de tarjetas propias
            Dim cusAgencia As Integer
            Dim objCustomer7 As New Customer.clsCustomer
            objCustomer7.UdlFileName = gstrBackOfficeUDLName
            objCustomer7.LoadCustomerAgency()
            cusAgencia = objCustomer7.SalesManID
            objCustomer7.LoadCustomerAgencyTC()
            Dim tcAgy As DataTable
            tcAgy = objCustomer7.CustomerData.Tables(0).Copy
            tcAgy.TableName = "TCpropia"      '' poner nombre revisar que lo mantiene
            dsPaymentMethods.Tables.Add(tcAgy)
            objCustomer7 = Nothing

        End Function

        Private Function PopulateSavedInvoice(ByVal InvoiceId As Integer) As Boolean
            Dim oInvoice As New Billing.clsInvoice
            Dim Parametros As String
            Parametros = InvoiceId.ToString
            oInvoice.Id = InvoiceId
            oInvoice.UdlFileName = gstrBackOfficeUDLName
            dsPNR = oInvoice.LoadComplete()

            If Not IsNothing(dsPNR) Then
                Try
                    dtpInvoiceExpiration.Value = oInvoice.ExpirationDate
                    mintLoading = 1
                    dtpInvoiceDate.Value = oInvoice.InvoiceDate
                    txtObservations.Text = oInvoice.Observations

                    cboAgent.SelectedValue = oInvoice.AgentID
                    cboCoin.Text = oInvoice.CoinIATACode
                    cboUNegocio.SelectedValue = oInvoice.BUID
                    ''''
                    objCustomer = New Customer.clsCustomer
                    With objCustomer
                        .UdlFileName = gstrBackOfficeUDLName
                        .ThirdParty.TravelAgencyBranchID = gintTravelAgencyBranchID
                        .ID = oInvoice.CustomerId
                        '.ThirdParty.ID = oInvoice.CustomerId
                        .ThirdPartyID = oInvoice.ThirdParyId
                        .ThirdParty.DocumentNumber = "%"
                        .ThirdParty.FirstName = "%"
                        .ThirdParty.LastName = "%"
                        .SeriveOrder = dsPNR.Tables("File").Rows(0).Item("ServiceOrder")

                        If .Load() Then
                            txtIdentification.Text = objCustomer.ThirdParty.DocumentNumber
                            txtCustomer.Text = IIf(objCustomer.TipoDocumento <> 4, IIf(objCustomer.ThirdParty.DocumentTypeID <> 4, objCustomer.ThirdParty.FirstName & " " & objCustomer.ThirdParty.LastName, objCustomer.ThirdParty.FirstName), objCustomer.ThirdParty.FirstName)
                            txtAddress.Text = objCustomer.ThirdParty.Address
                            txtPhone.Text = objCustomer.ThirdParty.PhoneNumber
                            bLoadCCenter = CBool(objCustomer.HCostCenter)
                            bLoadEmployeeId = CBool(objCustomer.HEmployees)
                            bLoadReasonCode = CBool(objCustomer.HReasonCode)
                        End If
                    End With
                    ''''
                    intS = oInvoice.SalesManID
                    intA = oInvoice.AgentID


                    Dim dvS As New DataView(mdsEm.Tables(1), "ID=" & intS, mdsEm.Tables(1).Columns(1).ToString, DataViewRowState.CurrentRows)
                    Dim dvA As New DataView(mdsEm.Tables(0), "ID=" & intA, mdsEm.Tables(0).Columns(1).ToString, DataViewRowState.CurrentRows)

                    cboAgent.DataSource = dvA

                    cboAgent.ValueMember = "ID"
                    cboAgent.DisplayMember = "NAME"



                    cboSalesMan.DataSource = dvS
                    cboSalesMan.ValueMember = "ID"
                    cboSalesMan.DisplayMember = "NAME"

                    cboSalesType.SelectedValue = oInvoice.SalesTypeId
                    cbodestination.SelectedValue = dsPNR.Tables(1).Rows(0).Item("DestinationId")
                    txtServiceOrder.Text = dsPNR.Tables("File").Rows(0).Item("ServiceOrder")

                Catch ex As Exception
                    Dim exe As New IntegraExceptions.clsException
                    exe.SaveException(ex.Message.ToString, ex.StackTrace.ToString, System.Reflection.MethodInfo.GetCurrentMethod.Name, Parametros, ex.Source.ToString)

                End Try
                'Se agrega un parametro 1 para reconocer que es una factura Existente o 
                '2 si se necesita recargar el encabezado, 3 caso de Item para no recargar la TRM 12/04/2010
                PopulateDetails(1)
                cmdAddItem.Enabled = False
                CmdBill.Enabled = False
                gpbCustomer.Enabled = False
                gpbInvoice.Enabled = False
                cmdAddItem.Enabled = False
                cmdDeleteItem.Enabled = False
                ViewFiles.Enabled = False
                cmdReference.Enabled = False
                cmdFile.Enabled = False
                cboUNegocio.Enabled = False
                Return True


            End If
            ''''''''''''
        End Function

        Private Sub LoadCoins()
            Dim objDb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
            Dim drCoin As SqlClient.SqlDataReader
            Dim i As Integer

            objDb.UDLFile = System.Environment.SystemDirectory & "/databasesConnections/" & gstrBackOfficeUDLName
            objDb.SPName = "sp_list_Coins"
            objDb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataReader
            Try
                If objDb.ExecuteSP() Then
                    drCoin = objDb.SqlDataReader
                    Do While drCoin.Read
                        cboCoin.Items.Add(drCoin("IATACODE"))
                        ReDim Preserve LocalCoin(i)
                        LocalCoin(i) = drCoin("islocal")
                        i += 1
                    Loop
                    objDb = Nothing

                    '        cboCoin.SelectedIndex = 0
                    For i = 0 To LocalCoin.GetUpperBound(0)
                        If LocalCoin(i) = True Then
                            cboCoin.SelectedIndex = i
                        End If
                    Next

                Else
                    MessageBox.Show("Imposible Traer listado de Monedas", "Listado Monedas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
            Catch ex As Exception
                Dim exe As New IntegraExceptions.clsException
                exe.SaveException(ex.Message.ToString, ex.StackTrace.ToString, System.Reflection.MethodInfo.GetCurrentMethod.Name, "", ex.Source.ToString)
                MessageBox.Show("Imposible Traer listado de Monedas", "Listado Monedas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try

        End Sub

        Private Sub LoadParameters()
            Dim objDb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
            Dim drParameter As SqlClient.SqlDataReader
            Const PREGUNTAR_CODIGO_COMISION As Integer = 11
            Dim i As Integer

            objDb.UDLFile = System.Environment.SystemDirectory & "/databasesConnections/" & gstrBackOfficeUDLName
            objDb.SPName = "sp_getparameterByTAB"

            oParams = New Collection
            AddParameter("@TRAVELAGENCYBRANCHID", gintTravelAgencyBranchID, DbType.Int64)
            AddParameter("@parameterID", PREGUNTAR_CODIGO_COMISION, DbType.Int64)

            objDb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataReader
            bMostrarCodigoComision = False

            Try
                If objDb.ExecuteSP(oParams) Then
                    drParameter = objDb.SqlDataReader
                    Do While drParameter.Read
                        bMostrarCodigoComision = drParameter("BooleanValue")
                        strRemarkComision = drParameter("StringValue")
                    Loop
                    objDb = Nothing
                End If
            Catch ex As Exception
                MessageBox.Show("Imposible Traer parametro de códigos de comisión", "Listado Monedas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try

        End Sub

        Private Sub LoadEmployees()
            Dim objDb As New DB_Component_V2.DataBaseCompV2.clsDbOperation


            objDb.UDLFile = System.Environment.SystemDirectory & "/databasesConnections/" & gstrBackOfficeUDLName
            objDb.SPName = "SP_LIST_SALES_AGENT_EMPLOYEES"
            objDb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            oParams = New Collection
            AddParameter("@TRAVELAGENCYBRANCHID", gintTravelAgencyBranchID, DbType.Int64)

            Try

                If objDb.ExecuteSP(oParams) Then

                    mdsEm = objDb.Dataset


                    cboAgent.DataSource = objDb.Dataset.Tables(0)
                    cboAgent.ValueMember = "ID"
                    cboAgent.DisplayMember = "NAME"

                    cboSalesMan.DataSource = objDb.Dataset.Tables(1)
                    cboSalesMan.ValueMember = "ID"
                    cboSalesMan.DisplayMember = "NAME"

                    objDb = Nothing
                Else
                    MessageBox.Show("Imposible Traer listado Empleados", "Listado Empleados", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
            Catch ex As Exception
                Dim exe As New IntegraExceptions.clsException
                exe.SaveException(ex.Message.ToString, ex.StackTrace.ToString, System.Reflection.MethodInfo.GetCurrentMethod.Name, "", ex.Source.ToString)

                MessageBox.Show("Imposible Traer listado de Empleados", "Listado Empleados", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try



            'Dim oEmployee As New Employees.clsEmployees
            'oEmployee.UdlFileName = gstrBackOfficeUDLName
            'oEmployee.ThirdParty.DocumentNumber = "%"
            'oEmployee.ThirdParty.FirstName = "%"
            'oEmployee.ThirdParty.LastName = "%"
            'oEmployee.ThirdParty.TravelAgencyBranchID = gintTravelAgencyBranchID
            'Try
            '  dsEmployees = oEmployee.List
            'Catch ex As Exception
            '  MessageBox.Show("Imposible Traer listado de Empleados", "Listado Empleados", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            'End Try
        End Sub

        Private Sub LoadBUnit()

            Dim objBusinessUnit As New BusinessUnit.BusinessUnit.clsBusinessUnit
            Dim dsBusinessUnit As New DataSet
            Dim foundRows As DataRow()
            Dim dtDataTable As DataTable
            Dim dcDataColumn As DataColumn
            dtDataTable = New DataTable("Table")
            dcDataColumn = New DataColumn("ID", System.Type.GetType("System.Int32"))
            dtDataTable.Columns.Add(dcDataColumn)
            dcDataColumn = New DataColumn("Name", System.Type.GetType("System.String"))
            dtDataTable.Columns.Add(dcDataColumn)

            Dim dr As DataRow

            Try
                objBusinessUnit.UdlFileName = gstrBackOfficeUDLName
                dsBusinessUnit = objBusinessUnit.List
                foundRows = dsBusinessUnit.Tables(0).Select("Tipo = 1 And TravelAgencyBranchesId = " & gintTravelAgencyBranchID)

                If foundRows.GetLength(0) > 0 Then
                    Dim i As New Integer

                    For i = 0 To foundRows.GetLength(0) - 1
                        dr = dtDataTable.NewRow
                        dr.Item("ID") = foundRows(i).Item("ID")
                        dr.Item("Name") = foundRows(i).Item("UnitName")
                        dtDataTable.Rows.Add(dr)
                    Next

                End If

                cboUNegocio.DataSource = dtDataTable
                cboUNegocio.ValueMember = "ID"
                cboUNegocio.DisplayMember = "Name"

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objBusinessUnit = Nothing
            End Try


        End Sub

        Private Sub LoadDestinationAndGDS()
            Dim objDb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
            Dim dsDestination As DataSet
            Dim dsFinal As DataSet

            objDb.UDLFile = System.Environment.SystemDirectory & "/databasesConnections/" & gstrBackOfficeUDLName
            objDb.SPName = "sp_list_DestinationsSalesType"
            objDb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            Try
                If objDb.ExecuteSP() Then
                    dsDestination = objDb.Dataset

                    'dsFinal = ReloadDestinationsAndSalesType(dsDestination)

                    'cbodestination.DataSource = dsFinal.Tables(0)

                    cbodestination.DataSource = ReloadDestinationsAndSalesType(dsDestination, 0)
                    cbodestination.DisplayMember = "Name"
                    cbodestination.ValueMember = "ID"



                    'cboSalesType.DataSource = dsFinal.Tables(1)

                    cboSalesType.DataSource = ReloadDestinationsAndSalesType(dsDestination, 1)
                    cboSalesType.DisplayMember = "Name"
                    cboSalesType.ValueMember = "ID"



                    cboGDS.DataSource = dsDestination.Tables(2)
                    cboGDS.DisplayMember = "Name"
                    cboGDS.ValueMember = "ID"

                    'Se asigna valor por defecto
                    'cboGDS.SelectedValue = 6


                    dsDestination = Nothing
                    objDb = Nothing
                Else
                    MessageBox.Show("Imposible Traer listado de Destinos", "Listado Destinos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
            Catch ex As Exception
                Dim exe As New IntegraExceptions.clsException
                exe.SaveException(ex.Message.ToString, ex.StackTrace.ToString, System.Reflection.MethodInfo.GetCurrentMethod.Name, "", ex.Source.ToString)

                MessageBox.Show("Imposible Traer listado de Destinos", "Listado Destinos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try

        End Sub

        Private Function ReloadDestinationsAndSalesType(ByVal dsTemp As DataSet, ByVal tableIndex As Integer) As DataTable

            Dim dtDataTable As DataTable
            Dim dcDataColumn As DataColumn
            Dim drRow As DataRow
            Dim intIndex As Integer
            'Dim intCont As Integer

            dtDataTable = New DataTable("Table")
            dcDataColumn = New DataColumn("ID", System.Type.GetType("System.Int32"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)
            dcDataColumn = New DataColumn("Name", System.Type.GetType("System.String"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)
            dcDataColumn = Nothing

            'For intCont = 0 To 1
            If dsTemp.Tables(tableIndex).Rows.Count > 1 Then
                drRow = dtDataTable.NewRow
                drRow("ID") = 0
                drRow("Name") = "Seleccione..."
                dtDataTable.Rows.Add(drRow)
            End If

            For intIndex = 0 To dsTemp.Tables(tableIndex).Rows.Count - 1
                drRow = dtDataTable.NewRow
                drRow("ID") = dsTemp.Tables(tableIndex).Rows(intIndex).Item("ID")
                drRow("Name") = dsTemp.Tables(tableIndex).Rows(intIndex).Item("Name")
                dtDataTable.Rows.Add(drRow)
            Next
            'Next
            Return dtDataTable

        End Function

        Private Sub dgrListInvoice_DoubleClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles grdListInvoice.DoubleClick
            Me.Cursor = Cursors.WaitCursor

            Call EditItem()

            Me.Cursor = Cursors.Default
        End Sub

#Region "ToolBar"
        Private Sub Firstitem()
            If Not IsNothing(Me.grdListInvoice.CurrentCell) And Me.grdListInvoice.VisibleRowCount > 0 Then
                Me.grdListInvoice.UnSelect(Me.grdListInvoice.CurrentCell.RowNumber)
                Me.grdListInvoice.CurrentRowIndex = 0
                Me.grdListInvoice.Select(Me.grdListInvoice.CurrentCell.RowNumber)
                Me.grdListInvoice.Refresh()
            End If

        End Sub
        Private Sub LastItem()
            If Not IsNothing(Me.grdListInvoice.CurrentCell) And Me.grdListInvoice.VisibleRowCount > 0 Then
                Me.grdListInvoice.UnSelect(Me.grdListInvoice.CurrentCell.RowNumber)
                Me.grdListInvoice.CurrentRowIndex = mintRowCount
                Me.grdListInvoice.Select(Me.grdListInvoice.CurrentCell.RowNumber)
                Me.grdListInvoice.Refresh()
            End If
        End Sub
        Private Sub PrevItem()
            If Not IsNothing(Me.grdListInvoice.CurrentCell) And Me.grdListInvoice.VisibleRowCount > 0 Then
                Me.grdListInvoice.UnSelect(Me.grdListInvoice.CurrentCell.RowNumber)
                If Me.grdListInvoice.CurrentCell.RowNumber - 1 >= 0 Then
                    Me.grdListInvoice.CurrentRowIndex = Me.grdListInvoice.CurrentCell.RowNumber - 1
                    Me.grdListInvoice.Select(Me.grdListInvoice.CurrentCell.RowNumber)
                    Me.grdListInvoice.Refresh()
                End If
            Else
                MessageBox.Show("Este es el Primer elemento de la lista", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            End If
        End Sub

        Private Sub NextItem()
            If Not IsNothing(Me.grdListInvoice.CurrentCell) And Me.grdListInvoice.VisibleRowCount > 0 Then
                Me.grdListInvoice.UnSelect(Me.grdListInvoice.CurrentCell.RowNumber)
                If Me.grdListInvoice.CurrentCell.RowNumber + 1 <= mintRowCount Then
                    Me.grdListInvoice.CurrentRowIndex = Me.grdListInvoice.CurrentCell.RowNumber + 1
                    Me.grdListInvoice.Select(Me.grdListInvoice.CurrentCell.RowNumber)
                    Me.grdListInvoice.Refresh()
                Else
                    MessageBox.Show("Este es el Ultimo elemento de la lista", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                End If
            End If
        End Sub




        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                    Call Firstitem()
                Case 1 'Anterior
                    Call PrevItem()
                Case 2 'Siguiente
                    Call NextItem()
                Case 3 'Ultimo
                    Call LastItem()
                Case 4 ' Buscar
                    Call Search()
                Case 5 'Nuevo
                    If ValidateContactInfo() Then

                        If (ConfigurationManager.AppSettings.AllKeys.Contains("alkosto")) Then
                            If ConfigurationManager.AppSettings("alkosto").ToString().Equals("1") Then
                                Dim oInvoice As New Billing.clsInvoice
                                Dim ResFE As String
                                oInvoice.UdlFileName = gstrBackOfficeUDLName
                                oInvoice.TravelAgencyBranchId = gintTravelAgencyBranchID
                                ResFE = oInvoice.LoadResFEContingency()
                                If ResFE.Length < 1 Then
                                    MessageBox.Show("No existe una Resolución de Factura Electrónica en Contigencia vigente.  Por favor valide la configuración.", "Facturación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                Else
                                    cmdCustomerSearch.Enabled = True
                                    tabInvoice.Enabled = True
                                    isTemporal = False
                                    Call NewItem()
                                    Call LoadDestinationAndGDS()
                                End If
                            Else
                                cmdCustomerSearch.Enabled = True
                                tabInvoice.Enabled = True
                                isTemporal = False
                                Call NewItem()
                                Call LoadDestinationAndGDS()
                            End If
                        Else
                            cmdCustomerSearch.Enabled = True
                            tabInvoice.Enabled = True
                            isTemporal = False
                            Call NewItem()
                            Call LoadDestinationAndGDS()

                        End If
                    Else
                        cmdCustomerSearch.Enabled = False
                    End If
                Case 6 'Editar
                    Call EditItem()
                Case 7 'Grabar
                    isTemporal = False
                    Call SaveItem()
                Case 8 'Deshacer

                Case 9 'Borrar
                    Call DeleteItem()
                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()

            End Select
        End Sub

        Private Sub NewItem()

            isTemporal = False
            ValidateContactInfo()
            Me.grdInvoiceDetails.DataSource = Nothing
            gpbCustomer.Enabled = True
            gpbInvoice.Enabled = True
            cmdAddItem.Enabled = True
            Me.tabListDetail.SelectedTab = Me.tabInvoice

            Me.dtpInvoiceDate.Value = Now
            Me.dtpInvoiceExpiration.Value = Now

            'Agrega palabra Seleccione a los combos de Destinos y tipo de viaje
            'Call ReloadDestinationsAndSalesType()

            txtIdentification.Focus()
            ClearForm()

            cboAgent.DataSource = mdsEm.Tables(0)
            cboAgent.ValueMember = "ID"
            cboAgent.DisplayMember = "NAME"

            cboSalesMan.DataSource = mdsEm.Tables(1)
            cboSalesMan.ValueMember = "ID"
            cboSalesMan.DisplayMember = "NAME"


        End Sub

        Function ValidateContactInfo() As Boolean
            Dim res As Boolean = True
            Dim travelagencies As New TravelAgencies.clsTravelAgencies With {
                .UdlFileName = gstrBackOfficeUDLName,
                .ID = gintTravelAgencyBranchID
            }
            If Not travelagencies.HaveContactInfo() Then
                MsgBox("Datos de contacto Emisor no creados.")
                res = False
            End If

            Return res
        End Function

        Private Sub EditItem()
            Dim Result As Windows.Forms.DialogResult
            If Me.tabListDetail.SelectedTab Is Me.tabList Then
                If Me.grdListInvoice.VisibleRowCount > 0 Then
                    Result = MessageBox.Show("Las Facturas almacenadas no pueden ser modificadas" & vbNewLine &
                    "La factura se presentara para Visualizacion, Desea Continuar?", "Facturacion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
                    If Result = DialogResult.Yes Then
                        ''  OJO AQUI PODRIA INICIAR UNA VARIABLE PARA EL POPULATE
                        isTemporal = True

                        Dim drInvoices() As DataRow
                        drInvoices = dsInvoice.Tables(0).Select("InvoiceNumber='" & Me.grdListInvoice.Item(Me.grdListInvoice.CurrentCell.RowNumber, 0) &
                                                                "' AND TravelAgyBranchId=" & Me.grdListInvoice.Item(Me.grdListInvoice.CurrentCell.RowNumber, 8))
                        If drInvoices.GetLength(0) > 0 Then
                            mintInvoiceID = drInvoices(0).Item("InvoiceId")
                        End If
                        ''
                        'mintInvoiceID = dsInvoice.Tables(0).Rows(Me.grdListInvoice.CurrentCell.RowNumber).Item("InvoiceId")
                        If PopulateSavedInvoice(mintInvoiceID) Then
                            Me.tabListDetail.SelectedTab = Me.tabInvoice
                            PopulateCustomer()
                        Else
                            MessageBox.Show("Imposible cargar Factura", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        End If
                    Else
                        isTemporal = False
                    End If
                Else
                    MessageBox.Show("No se encontraron items en la lista", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
            Else
                MessageBox.Show("Las Facturas almacenadas no pueden ser modificadas", "Facturacion", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
            '24/05/2006 ojh Propiedad manejo de modificacion de expediente
            'Indica que no viene de un expediente, luego no se puede modificar
            FromFile = False
        End Sub

        Private Sub SaveItem()
            If Me.tabListDetail.SelectedTab Is Me.tabInvoice Then
                If Not Bill(False) Then
                    'ClearForm()
                    Exit Sub
                End If
            Else
                MessageBox.Show("Debe ubicarse en la pestaña de la Factura", "Facturacion", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If

        End Sub

        Private Sub Search()
            If Me.tabListDetail.SelectedTab Is Me.tabList Then
                Dim frmSearchInvoice As New frmSearchInvoice
                frmSearchInvoice.ShowDialog()
                If frmSearchInvoice.SearchOk Then
                    If Not frmSearchInvoice.dsInvoice Is Nothing Then
                        dsInvoice = frmSearchInvoice.dsInvoice
                        mintRowCount = dsInvoice.Tables(0).Rows.Count - 1
                        frmSearchInvoice = Nothing
                        PopulateInvoiceList(dsInvoice.Tables(0))

                    Else
                        MessageBox.Show("No se encontraron facturas con los criterios seleccionados", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    End If
                End If
            End If
        End Sub

        Private Sub PopulateInvoiceList(ByVal dtInvoice As DataTable)
            Me.grdListInvoice.DataSource = dtInvoice
            With grdListInvoice.TableStyles(0)
                .MappingName = dsInvoice.Tables(0).TableName
                .GridColumnStyles(0).MappingName = "InvoiceNumber"
                .GridColumnStyles(1).MappingName = "Nombre"
                .GridColumnStyles(2).MappingName = "Invoicedate"
                .GridColumnStyles(3).MappingName = "ExpirationDate"
                .GridColumnStyles(4).MappingName = "CoinIATACode"
                .GridColumnStyles(5).MappingName = "InvoiceValue"
                .GridColumnStyles(6).MappingName = "Estado"
                .GridColumnStyles(7).MappingName = "TravelAgencyBranchName"
                .GridColumnStyles(8).MappingName = "TravelAgyBranchId"
                .GridColumnStyles(9).MappingName = "InvoiceId"
                .GridColumnStyles(10).MappingName = "Prefix"
                .GridColumnStyles(11).MappingName = "Tipo"
            End With
        End Sub

        Private Sub DeleteItem()
            Dim Result As Windows.Forms.DialogResult
            Dim State As Integer
            Dim drInvoices() As DataRow
            Dim oInvoice As New Billing.clsInvoice
            Dim datClosingDate As Date
            Dim objDateOfClosing As CountableMovement.clDateOfClosing


            If CInt(dsInvoice.Tables(0).Rows(Me.grdListInvoice.CurrentCell.RowNumber).Item("TravelAgyBranchID")) <> gintTravelAgencyBranchID Then
                MsgBox("No se puede Anular una Factura de otra Sucursal")
                Exit Sub
            End If
            oInvoice.UdlFileName = gstrBackOfficeUDLName
            oInvoice.Phase = gMPhase




            datClosingDate = oInvoice.LoadClosingDate()
            Dim DateInvoice As Date = CDate(dsInvoice.Tables(0).Rows(Me.grdListInvoice.CurrentCell.RowNumber).Item("InvoiceDate"))

            If DateDiff(DateInterval.Day, datClosingDate, dtpInvoiceDate.Value) <= 0 Then
                'If DateDiff(DateInterval.Day, datClosingDate, DateInvoice) <= 0 Then
                MessageBox.Show("Fecha de Factura menor a la fecha de Cierre de Facturacion", "Facturacion", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            'CJaramillo 11/06/2019 - En caso de que la factura este pendiente por EB no se permite la anulacion
            If dsInvoice.Tables(0).Rows(Me.grdListInvoice.CurrentCell.RowNumber).Item("StatusEB").ToString() = "2" Then
                MessageBox.Show("No se permite la anulación de facturas pendientes por facturacion electronica", "Facturacion", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            'ORojas 24/02/2020 - En caso de que la factura este en Contingencia pendiente por EB no se permite la anulacion
            If dsInvoice.Tables(0).Rows(Me.grdListInvoice.CurrentCell.RowNumber).Item("StatusEB").ToString() = "9" Then
                MessageBox.Show("No se permite la anulación de facturas en contingencia pendientes por facturacion electronica", "Facturacion", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            ''''
            objDateOfClosing = New CountableMovement.clDateOfClosing
            objDateOfClosing.udlFile = gstrBackOfficeUDLName
            objDateOfClosing.CompanyID = gintCompanyID

            Try
                objDateOfClosing.Load()
                datClosingDate = New Date(objDateOfClosing.Year, objDateOfClosing.Month, objDateOfClosing.Day)
                If DateDiff(DateInterval.Day, datClosingDate, dtpInvoiceDate.Value) <= 0 Then
                    'If DateDiff(DateInterval.Day, datClosingDate, DateInvoice) <= 0 Then
                    MessageBox.Show("Fecha de Factura menor a la fecha de Cierre Contable", "Facturacion", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If
            Catch ex As Exception
                Dim exe As New IntegraExceptions.clsException
                exe.SaveException(ex.Message.ToString, ex.StackTrace.ToString, System.Reflection.MethodInfo.GetCurrentMethod.Name, "", ex.Source.ToString)
                MessageBox.Show("Imposible traer fecha de Cierre", "Facturacion", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End Try


            objDateOfClosing = Nothing
            '''''

            If blnDel = False Then
                MessageBox.Show("No esta autorizado para realizar esta operación", "BackOffice", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Else
                If Not IsNothing(Me.grdListInvoice.CurrentCell) And Me.grdListInvoice.VisibleRowCount > 0 Then


                    '  State = dsInvoice.Tables(0).Rows(Me.grdListInvoice.CurrentCell.RowNumber).Item("DocStateId")


                    'drInvoices = Me.grdListInvoice.Item(Me.grdListInvoice.CurrentCell.RowNumber, 0)

                    mintInvoiceID = dsInvoice.Tables(0).Rows(Me.grdListInvoice.CurrentCell.RowNumber).Item("InvoiceId")
                    drInvoices = dsInvoice.Tables(0).Select("InvoiceId=" & mintInvoiceID)

                    'drInvoices = dsInvoice.Tables(0).Select("InvoiceNumber='" & Me.grdListInvoice.Item(Me.grdListInvoice.CurrentCell.RowNumber, 0) & "' AND TravelAgyBranchId=" & Me.grdListInvoice.Item(Me.grdListInvoice.CurrentCell.RowNumber, 8))

                    If drInvoices.GetLength(0) > 0 Then
                        'mintInvoiceID = drInvoices(0).Item("InvoiceId")
                        State = drInvoices(0).Item("DocStateId")
                    End If

                    ' [aarguelles 07/01/2008]
                    ' Validación de fecha de anulación
                    ' Si la fecha de anulación (Fecha del sistema) es menor a la fecha de la factura, en cuyo caso no se permite la anulación
                    If DateDiff(DateInterval.Day, drInvoices(0).Item("InvoiceDate"), Date.Now) < 0 Then
                        MessageBox.Show("La fecha de la anulación es anterior a la fecha de la factura. Imposible anular",
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        Exit Sub
                    End If
                    ' Fin [aarguelles 07/01/2008]

                    'mintInvoiceID = dsInvoice.Tables(0).Rows(Me.grdListInvoice.CurrentCell.RowNumber).Item("InvoiceId")

                    ' Dim oInvoice As New Billing.clsInvoice
                    'oInvoice.UdlFileName = gstrBackOfficeUDLName

                    If oInvoice.ExistMovement(mintInvoiceID) = 2 Then
                        MessageBox.Show("No puede anular una factura que esta afectada por un documento", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Exit Sub
                    ElseIf oInvoice.ExistMovement(mintInvoiceID) = 1 Then
                        If State = 1 Then
                            If MessageBox.Show("La factura seleccionada puede tener depositos aplicados." & Chr(13) & "Esta seguro que desea eliminarla?" &
                                    Chr(13) & "Esta operación no se puede reversar", "Advertencia", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) = MsgBoxResult.Ok Then

                                'drInvoices = dsInvoice.Tables(0).Select("InvoiceNumber='" & Me.grdListInvoice.Item(Me.grdListInvoice.CurrentCell.RowNumber, 0) & "'")
                                'If drInvoices.GetLength(0) > 0 Then
                                '  mintInvoiceID = drInvoices(0).Item("InvoiceId")
                                'End If
                                'mintInvoiceID = dsInvoice.Tables(0).Rows(Me.grdListInvoice.CurrentCell.RowNumber).Item("InvoiceId")
                                If CancelInvoice(mintInvoiceID) = True Then
                                    BackDeposits(mintInvoiceID)
                                End If
                            End If
                        Else
                            MessageBox.Show("No puede anular una factura que no se encuentre activa", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        End If

                    Else
                        If State = 1 Then
                            Result = MessageBox.Show("Se dispone a anular la factura Actual" & vbNewLine _
                            & "Este proceso no se puede deshacer, Desea Continuar?", "Ventas", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
                            If Result = DialogResult.Yes Then

                                'drInvoices = Me.grdListInvoice.Item(Me.grdListInvoice.CurrentCell.RowNumber, 0)
                                'drInvoices = dsInvoice.Tables(0).Select("InvoiceNumber='" & Me.grdListInvoice.Item(Me.grdListInvoice.CurrentCell.RowNumber, 0) & "'")
                                '              If drInvoices.GetLength(0) > 0 Then
                                '                  mintInvoiceID = drInvoices(0).Item("InvoiceId")
                                '              End If

                                'mintInvoiceID = dsInvoice.Tables(0).Rows(Me.grdListInvoice.CurrentCell.RowNumber).Item("InvoiceId")
                                CancelInvoice(mintInvoiceID)
                            End If
                        Else
                            MessageBox.Show("No puede anular una factura que no se encuentre activa", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        End If
                    End If
                End If
            End If

        End Sub

        Private Function VerifyIfClosed() As Boolean

            Dim objTreasury As New Treasury.clsClosing
            Try
                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.AgencyBranchID = gintTravelAgencyBranchID

                ''---Me.cboCashAccountNumber.SelectedValue

                Return objTreasury.VerifyIFClosed()

            Catch ex As Exception
                MsgBox(ex.ToString)
                Return True
            Finally
                objTreasury = Nothing
            End Try

        End Function
        'Private Sub DeleteItem()
        '    Dim Result As Windows.Forms.DialogResult
        '    Dim State As Integer
        '    Dim drInvoices() As DataRow

        '    'Miramos si tiene permisos para eliminar la factura
        '    If blnDel = False Then
        '        MessageBox.Show("No esta autorizado para realizar esta operación", "BackOffice", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
        '    Else
        '        If Not IsNothing(Me.grdListInvoice.CurrentCell) And Me.grdListInvoice.VisibleRowCount > 0 Then

        '            'Filtramos por numero de factura
        '            drInvoices = dsInvoice.Tables(0).Select("InvoiceNumber='" & Me.grdListInvoice.Item(Me.grdListInvoice.CurrentCell.RowNumber, 0) & "' AND TravelAgyBranchId=" & Me.grdListInvoice.Item(Me.grdListInvoice.CurrentCell.RowNumber, 8))
        '            If drInvoices.GetLength(0) > 0 Then
        '                mintInvoiceID = drInvoices(0).Item("InvoiceId")
        '                State = drInvoices(0).Item("DocStateId")
        '            End If

        '            'Verificamos que no esté anulada
        '            If State = 1 Then
        '                Result = MessageBox.Show("Se dispone a anular la factura Actual" & vbNewLine _
        '                                        & "Este proceso no se puede deshacer, Desea Continuar?", "Ventas", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
        '                If Result = DialogResult.Yes Then

        '                    Dim oInvoice As New Billing.clsInvoice
        '                    oInvoice.UdlFileName = gstrBackOfficeUDLName
        '                    'Verificamos que tenga o no movimiento    
        '                    If oInvoice.ExistMovement(mintInvoiceID) Then

        '                        If MessageBox.Show("La factura seleccionada puede tener depositos aplicados." & Chr(13) & "Esta seguro que desea eliminarla?" & _
        '                                Chr(13) & "Esta operación no se puede reversar", "Advertencia", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) = MsgBoxResult.OK Then

        '                            drInvoices = dsInvoice.Tables(0).Select("InvoiceNumber='" & Me.grdListInvoice.Item(Me.grdListInvoice.CurrentCell.RowNumber, 0) & "' AND TravelAgyBranchId=" & Me.grdListInvoice.Item(Me.grdListInvoice.CurrentCell.RowNumber, 8))
        '                            If drInvoices.GetLength(0) > 0 Then
        '                                mintInvoiceID = drInvoices(0).Item("InvoiceId")
        '                            End If
        '                            mintInvoiceID = dsInvoice.Tables(0).Rows(Me.grdListInvoice.CurrentCell.RowNumber).Item("InvoiceId")
        '                            If CancelInvoice(mintInvoiceID) = True Then
        '                                BackDeposits(Me.grdListInvoice.Item(Me.grdListInvoice.CurrentCell.RowNumber, 0))
        '                            End If
        '                        End If

        '                    Else
        '                        drInvoices = dsInvoice.Tables(0).Select("InvoiceNumber='" & Me.grdListInvoice.Item(Me.grdListInvoice.CurrentCell.RowNumber, 0) & "'AND TravelAgyBranchId=" & Me.grdListInvoice.Item(Me.grdListInvoice.CurrentCell.RowNumber, 8))
        '                        If drInvoices.GetLength(0) > 0 Then
        '                            mintInvoiceID = drInvoices(0).Item("InvoiceId")
        '                        End If

        '                        mintInvoiceID = dsInvoice.Tables(0).Rows(Me.grdListInvoice.CurrentCell.RowNumber).Item("InvoiceId")
        '                        CancelInvoice(mintInvoiceID)
        '                    End If
        '                End If
        '            Else
        '                MessageBox.Show("No puede anular una factura que no se encuentre activa", "Finance", MessageBoxButtons.OK, MessageBoxIcon.Warning)

        '            End If
        '        End If
        '    End If

        'End Sub

#End Region

        Private Sub BackDeposits(ByVal InvoiceNumber As Integer)
            Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation

            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.SPName = "SP_BackDeposit"
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
            objParameters = New Collection
            AddParameter("@InvoiceID", DbType.Int32, InvoiceNumber, ParameterDirection.Input)
            'AddParameter("@DateAnulation", DbType.DateTime, Now, ParameterDirection.Input)

            If objDatabase.ExecuteSP(objParameters) Then
                MsgBox("Depósitos reintegrados", MsgBoxStyle.OkOnly, "")
            End If
        End Sub

        Private Sub NumeracionManual(ByVal intDocumentId As Integer)
            ' por manuel
            Dim blnNumeroManual As Boolean
            Dim objAccountingDocuments As New AccountingDocuments.clsConsecutiveOfDocuments

            objAccountingDocuments.UdlFileName = gstrBackOfficeUDLName
            objAccountingDocuments.TravelAgencyBranchID = gintTravelAgencyBranchID
            ' objAccountingDocuments.AccountingDocumentID = 3 'nc
            objAccountingDocuments.AccountingDocumentID = intDocumentId

            Try

                objAccountingDocuments.Load()
                blnNumeroManual = objAccountingDocuments.Manual

            Catch ex As Exception
                Dim exe As New IntegraExceptions.clsException
                exe.SaveException(ex.Message.ToString, ex.StackTrace.ToString, System.Reflection.MethodInfo.GetCurrentMethod.Name, "", ex.Source.ToString)

                MessageBox.Show("Imposible validar el documento", "Factura", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub

            End Try

            If blnNumeroManual Then
                Me.Manual = 1
            Else
                Me.Manual = 0

            End If

            objAccountingDocuments = Nothing

        End Sub

        Private Function EstaEnContingencia() As TipoContingenciaEnum
            Dim TipoContingencia As TipoContingenciaEnum
            Dim objAccountingDocuments As New AccountingDocuments.clsConsecutiveOfDocuments

            objAccountingDocuments.UdlFileName = gstrBackOfficeUDLName

            Try
                TipoContingencia = CType(objAccountingDocuments.LoadContingenceType(), TipoContingenciaEnum)
            Catch ex As Exception
            End Try

            objAccountingDocuments = Nothing
            Return TipoContingencia
        End Function

        Private Function CancelInvoice(ByVal InvoiceId As Integer) As Boolean
            Dim oInvoice As New Billing.clsInvoice
            Dim Result As Windows.Forms.DialogResult
            Dim ResultTkt As Windows.Forms.DialogResult
            Dim ResultRef As Windows.Forms.DialogResult
            Dim ds As DataSet
            Dim bAnulTkt As Boolean
            Dim ProcessOK As Boolean


            'CJaramillo [EB] Se comentarea debido a que el test lo realiza antes de generar el UUID
            'testConnection(oInvoice)
            ProcessOK = True
            oInvoice.Id = InvoiceId
            oInvoice.UdlFileName = gstrBackOfficeUDLName
            oInvoice.Phase = gMPhase
            'Result = MessageBox.Show("Desea anular los Tiquetes contenidos en la factura?", "Ventas", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
            'If Result = DialogResult.Yes Then
            '    Result = MessageBox.Show("El proceso de anulacion de Tiquetes no se puede deshacer" & vbNewLine & "Desea anular los Tiquetes contenidos en la factura?", "Ventas", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
            '    If Result = DialogResult.Yes Then
            '        bAnulTkt = True
            '    Else
            '        bAnulTkt = False
            '    End If

            'End If

            Dim objDb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
            Dim objDb2 As New DB_Component_V2.DataBaseCompV2.clsDbOperation
            Dim referencias As DataSet
            Dim activateRef As Boolean


            objDb.UDLFile = System.Environment.SystemDirectory & "/databasesConnections/" & gstrBackOfficeUDLName
            objDb.SPName = "SP_GET_REFERENCES_BY_INVOICE"
            objDb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            oParams = New Collection
            AddParameter("@invoiceid", InvoiceId, DbType.Int64)

            Try

                If objDb.ExecuteSP(oParams) Then

                    referencias = objDb.Dataset
                    If referencias IsNot Nothing Then
                        If referencias.Tables.Count > 0 And referencias.Tables(0).Rows.Count > 0 Then

                            ResultRef = MessageBox.Show("La factura tiene Remisiones asociadas, desea activarlas?", "Ventas", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
                            If ResultRef = DialogResult.Yes Then
                                'If ResultRef = DialogResult.Yes Then
                                activateRef = True
                                bAnulTkt = False

                            Else
                                activateRef = False
                                Result = MessageBox.Show("Desea anular los Tiquetes contenidos en la factura?", "Ventas", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
                                If Result = DialogResult.Yes Then
                                    ResultTkt = MessageBox.Show("El proceso de anulacion de Tiquetes no se puede deshacer" & vbNewLine & "Desea anular los Tiquetes contenidos en la factura?", "Ventas", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
                                    If ResultTkt = DialogResult.Yes Then
                                        bAnulTkt = True
                                    Else
                                        bAnulTkt = False
                                    End If
                                Else
                                    bAnulTkt = False
                                End If

                            End If

                        Else
                            Result = MessageBox.Show("Desea anular los Tiquetes contenidos en la factura?", "Ventas", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
                            If Result = DialogResult.Yes Then
                                ResultTkt = MessageBox.Show("El proceso de anulacion de Tiquetes no se puede deshacer" & vbNewLine & "Desea anular los Tiquetes contenidos en la factura?", "Ventas", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
                                If ResultTkt = DialogResult.Yes Then
                                    bAnulTkt = True
                                Else
                                    bAnulTkt = False
                                End If
                            End If

                        End If

                    End If

                End If


            Catch
            End Try










            ''Result2 = MessageBox.Show("Desea anular los Tiquetes contenidos en la factura?", "Ventas", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
            Me.NumeracionManual(3)
            Dim electronicBilling As Boolean = True
            'CJaramillo 13/02/2019 Se valida si la factura elecctronica se encuentra habilitada
            If Integra_Base.GlobalVars.MblnhandledEB Then
                electronicBilling = True
            Else
                electronicBilling = False

            End If

            If electronicBilling Then
                oInvoice.Manual = 0
            Else
                oInvoice.Manual = Me.Manual
            End If


            '''''''''''''''   
            ' add manuel, pedimos el numero de la nota
            Dim strNumero As String = "               "

            If Me.Manual = 1 Then
                'If blnNumeroManual Then

                Dim message, title, defaultValue As String

                message = "Entre el número de la Nota"
                title = "Número"   ' Set title.
                defaultValue = ""   ' Set default value.

                ' Display message, title, and default value.
                strNumero = InputBox(message, title, defaultValue)
                If Len(strNumero) = 0 Then
                    MsgBox("Debe digitar el número de la nota")
                    Exit Function
                Else

                    Dim objDatabase As New DataBaseCompV2.clsDbOperation
                    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                    objDatabase.SPName = "sp_getNumero"
                    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
                    objParameters = New Collection

                    AddParameter("@intTravelAgencyBranchID", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)
                    AddParameter("@strNumero", DbType.String, strNumero, ParameterDirection.Input)
                    AddParameter("@intDocumento", DbType.Int32, 3, ParameterDirection.Input)
                    AddParameter("@blbEncontro", DbType.Byte, 0, ParameterDirection.InputOutput)

                    If objDatabase.ExecuteSP(objParameters) Then

                        Dim intEsta As Integer

                        intEsta = objParameters.Item(4).value()

                        If intEsta = 1 Then

                            MsgBox("El número ya existe")
                            Exit Function

                        End If

                    End If
                End If

            End If
            oInvoice.NoteNumber = strNumero
            ''''''''''''''  
            '  fin add manuel


            '''''''''''''''''''
            Try



                oInvoice.Estacion = SystemInformation.ComputerName

                If oInvoice.Cancel(bAnulTkt, gstrUsuario, activateRef) Then
                    Dim frmFacAnulada As New frmFacturaGenerada
                    frmFacAnulada.FacturaGenerada = "Factura Anulada" & vbNewLine &
                      "Numero de Nota Credito generada: " & oInvoice.NoteNumber
                    frmFacAnulada.StartPosition = FormStartPosition.CenterParent
                    frmFacAnulada.ShowDialog()


                    'MessageBox.Show("Factura Anulada" & vbNewLine &
                    '  "Numero de Nota Credito generada: " & oInvoice.NoteNumber, "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)

                    Dim drInvoices() As DataRow

                    'CJaramillo Se genera el UUID de la nota en el metodo Cancel
                    'generateUUID(oInvoice.getNoteId())

                    oInvoice.Number = Me.grdListInvoice.Item(Me.grdListInvoice.CurrentCell.RowNumber, 0)
                    drInvoices = dsInvoice.Tables(0).Select("InvoiceNumber='" & Me.grdListInvoice.Item(Me.grdListInvoice.CurrentCell.RowNumber, 0) & "'")
                    If drInvoices.GetLength(0) > 0 Then
                        oInvoice.Number = drInvoices(0).Item("InvoiceNumber")
                    End If
                    ''

                    oInvoice.Number = dsInvoice.Tables(0).Rows(Me.grdListInvoice.CurrentCell.RowNumber).Item("InvoiceNumber")
                    oInvoice.TravelAgencyBranchId = gintTravelAgencyBranchID
                    ds = oInvoice.LIST(False)
                    dsInvoice = ds
                    PopulateInvoiceList(ds.Tables(0))

                    'CJaramillo [EB] Se genera la representacion grafica
                    GenerateGraphicRepresentationNote(oInvoice.NoteCancel)

                Else
                    If (oInvoice.HaveConsecutive_ = 0) Then
                        MessageBox.Show("No existe un consecutivo o un prefijo asociado para nota crédito fiscal.", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Else
                        MessageBox.Show("Imposible Anular Factura", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    End If
                    ProcessOK = False
                End If
            Catch ex As Exception
                Dim exe As New IntegraExceptions.clsException
                exe.SaveException(ex.Message.ToString, ex.StackTrace.ToString, System.Reflection.MethodInfo.GetCurrentMethod.Name, "", ex.Source.ToString)
                MessageBox.Show("Imposible Anular Factura", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                MessageBox.Show(ex.Message.ToString)
                ProcessOK = False
            End Try
            Return ProcessOK
        End Function

        Private Sub GenerateGraphicRepresentationNote(noteCancel As clsNote)
            Try
                Dim otConcep As String
                'CJAramillo 03/09/2019
                Dim alkosto As Boolean = False
                If (ConfigurationManager.AppSettings.AllKeys.Contains("alkosto")) Then
                    If ConfigurationManager.AppSettings("alkosto").ToString().Equals("1") Then
                        alkosto = True
                    End If
                End If
                If noteCancel.NoteCause = Billing.clsNote.enNoteCause.OtherNotec Or noteCancel.NoteCause = Billing.clsNote.enNoteCause.OtherNoted Then
                    If noteCancel.NoteCause = Billing.clsNote.enNoteCause.OtherNotec Then
                        otConcep = "Otras notas crédito"
                    Else
                        otConcep = "Otras notas débito"
                    End If
                Else
                    otConcep = "Notas"
                End If

                If PrintNote(noteCancel.NumberNote, otConcep, "", True) Then
                    noteCancel.generateGraphicRepresentation(8, PDFFileNote, alkosto, True)
                Else

                    noteCancel.generateGraphicRepresentation(8, PDFFileNote, alkosto, False)
                End If
            Catch ex As Exception
                MessageBox.Show("No se logro enviar la representación grafica del documento: " & ex.Message, "Representación grafica", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                'Throw ex
            End Try
        End Sub

        Private Sub testConnection(oInvoice As clsInvoice)
            Try
                oInvoice.GeneraCUFETest(0)
            Catch ex As Exception
                MessageBox.Show("No es posible crear notas debido a problema de conexion: " + ex.Message, "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Throw New Exception(ex.Message, ex)
            End Try

        End Sub

        Private Sub generateUUID(idnote As Integer)
            Dim onotes As Billing.clsNote
            Dim uuid As String = ""
            Dim clear_uuid As String = ""
            Try

                onotes = New Billing.clsNote()
                onotes.UdlFileName = gstrBackOfficeUDLName
                uuid = onotes.GeneraCUFE(idnote)
                clear_uuid = onotes.GeneraClearUUID(idnote)
                onotes.GenerateQR(uuid, clear_uuid, idnote, "Crédito")
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Generación notas crédito", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End Try

        End Sub

        Private Sub DownloadSabre()
            Dim dsConfig As DataSet

            dsConfig = New DataSet
            Dim tblCompany As New DataTable("Sabreconfig")
            Dim objSab As FillSabreU.clsFillSabre

            tblCompany.Columns.Add("DirFil", System.Type.GetType("System.String"))
            tblCompany.Columns.Add("DirCopy", System.Type.GetType("System.String"))
            tblCompany.Columns.Add("Extension", System.Type.GetType("System.String"))

            dsConfig.Tables.Add(tblCompany)

            '''' antojo marcela
            Dim strPath As String
            Dim strPath1 As String
            strPath = Application.StartupPath
            Dim aSlach As New Collection
            Dim intLong As Integer
            Dim n As Integer
            Dim cont As Integer
            cont = 1
            intLong = Len(strPath)

            For n = 0 To intLong - 1
                If strPath.Substring(n, 1) = "\" Then
                    aSlach.Add(n)
                    cont = cont + 1
                End If
            Next

            strPath1 = strPath.Substring(0, aSlach(aSlach.Count()))
            dsConfig.ReadXml(strPath1 & "\Sabreconfig.xml")
            '''' fin antojo marcela

            ' asi era antes
            'dsConfig.ReadXml(Application.StartupPath & "\Sabreconfig.xml")

            objSab = New FillSabreU.clsFillSabre
            objSab.DirFill = dsConfig.Tables(0).Rows(0).Item("DirFil")
            objSab.DirCopyFill = dsConfig.Tables(0).Rows(0).Item("DirCopy")

            If IsDBNull(dsConfig.Tables(0).Rows(0).Item("Extension")) Then
                objSab.Extension = "FIL"
            Else
                objSab.Extension = dsConfig.Tables(0).Rows(0).Item("Extension")
            End If

            objSab.TravelAgencyBranchID = gintTravelAgencyBranchID
            objSab.udlFile = gstrBackOfficeUDLName
            objSab.User = gstrUsuario
            objSab.Client7 = True
            objSab.ContinueNext = True
            objSab.ThirID = objCustomer.ID
            objSab.Locator = txtPNR.Text
            objSab.dsReserva = Me.dsPNR
            objSab.DestinationID = Me.cbodestination.SelectedValue
            objSab.CoinIataCode = Me.cboCoin.Text
            objSab.TRM = CDec(txtTMR.Text)
            objSab.Observations = Me.txtObservations.Text
            objSab.SalesManID = Me.cboSalesMan.SelectedValue
            objSab.AgentID = Me.cboAgent.SelectedValue
            objSab.SalesTypeId = Me.cboSalesType.SelectedValue
            objSab.ServiceOrder = Me.txtServiceOrder.Text


            Try
                objSab.LoadFill()
                Me.dsPNR = objSab.dsReserva

                If Not dsPNR Is Nothing Then
                    'Se agrega un parametro 1 para reconocer que es una factura Existente o 
                    '2 si se necesita recargar el encabezado, 3 caso de Item para no recargar la TRM 12/04/2010
                    Call PopulateDetails(2)


                    If bFee Then
                        Dim drFileDetail As DataRow
                        Dim Rows() As DataRow
                        Dim ProductType As Integer
                        Dim dtFiles As DataTable = dsPNR.Tables("FileDetails").Copy()
                        For Each drFileDetail In dtFiles.Rows
                            Rows = dsProducts.Tables(PRODUCTS).Select("Id=" & drFileDetail.Item("ProductId"))
                            ProductType = Rows(0).Item("ProductTypeId")
                            Select Case ProductType
                                Case 1 'TKT nacionals
                                    AddFee(clsFee.FEEType.TKTNacional, CStr(drFileDetail("AmadeusValidationValue")))
                                Case 2 'TKT Internacional  
                                    AddFee(clsFee.FEEType.TKTInterNacional, CStr(drFileDetail("AmadeusValidationValue")))
                            End Select
                        Next
                    End If


                    MessageBox.Show("Descarga de Reserva Sabre Realizada", "Descargar", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
                'MessageBox.Show("Expediente Sabre Creado" & vbNewLine & "Haga click en ver expedientes", "Descarga", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Catch ex As Exception
                Dim exe As New IntegraExceptions.clsException
                exe.SaveException(ex.Message.ToString, ex.StackTrace.ToString, System.Reflection.MethodInfo.GetCurrentMethod.Name, "", ex.Source.ToString)
                MessageBox.Show("Imposible crear expediente Sabre" & vbNewLine & ex.Message _
                    , "Descarga", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            End Try
        End Sub

        Private Sub cmdDownloadPNR_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdDownloadPNR.Click


            'Se mantiene el texto ingresado en la observación para descargas26/05/2010
            Dim obs As String = txtObservations.Text
            ClearForm()
            'Se mantiene el texto ingresado en la observación para descargas26/05/2010
            txtObservations.Text = obs

            If CDec(Me.txtTMR.Text) <= 0 Then
                MessageBox.Show("Debe Digitar la Tasa de Cambio", "Descarga", MessageBoxButtons.OK, MessageBoxIcon.Error)

                Exit Sub
            End If

            Select Case cboGDS.SelectedValue
                Case 1 'AMADEUS
                    Dim oInvoice As New Billing.clsInvoice
                    Const TKTAUTOEMIT As Integer = 0
                    Const TTKTMANUAL As Integer = 1
                    Dim blnTYMode As Boolean
                    Dim result As DialogResult

                    If Len(txtPNR.Text) = 0 Then

                        result = MessageBox.Show("No digito Record Localizador" & vbNewLine &
                                              "La reserva actual debe estar en modo TY" & vbNewLine &
                                              "Desea continuar?", "Descarga", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

                        If result = DialogResult.Yes Then
                            blnTYMode = True
                        Else
                            Exit Sub
                        End If
                    End If


                    If Len(txtPNR.Text) = 6 Or blnTYMode Then

                        oTravelFile.PNRNumber = txtPNR.Text
                        oTravelFile.CustomerID = txtCustomer.Tag
                        oTravelFile.UserCode = gintUserCode
                        oTravelFile.AgencyBranchId = gintTravelAgencyBranchID
                        oTravelFile.UdlFileName = gstrBackOfficeUDLName
                        oTravelFile.TYMode = blnTYMode
                        oTravelFile.TMR = CDec(txtTMR.Text)
                        oTravelFile.CoinIATACode = Me.cboCoin.Text


                        Me.Cursor = Cursors.WaitCursor
                        If txtCustomer.Text <> "" Then
                            oTravelFile.Customer = objCustomer
                            oTravelFile.DestinationId = cbodestination.SelectedValue
                            oTravelFile.Observations = txtObservations.Text
                            oTravelFile.SalesManID = cboSalesMan.SelectedValue
                            oTravelFile.AgentID = cboAgent.SelectedValue
                            oTravelFile.SalesTypeId = cboSalesType.SelectedValue
                            oTravelFile.ServiceOrder = txtServiceOrder.Text
                            oTravelFile.ConditionOfSale = cboConditionOfSale.Text

                            Try
                                dsPNR = oTravelFile.DownloadPNR()
                                If oTravelFile.TMR <> 0 Then
                                    txtTMR.Text = oTravelFile.TMR
                                End If

                                If Not blnTYMode Then
                                    If oTravelFile.TicketState = AmadeusApi.clsAmadeusApi.PNRAmadeusState.NOTKT Then
                                        MessageBox.Show("El PNR solicitado no posee tiquetes", "Descarga PNR", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                                        Me.Cursor = Cursors.Default
                                        Exit Sub
                                    End If
                                End If

                                If Not blnTYMode Then
                                    'No lo Guardo
                                    'If Not dsPNR Is Nothing Then
                                    '  oTravelFile.FileStructure = dsPNR
                                    '  oTravelFile.Save(gstrUsuario)
                                    '  MessageBox.Show("Expediente Amadeus Creado" & vbNewLine & "Haga click en ver expedientes", "Descarga", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                                    'End If
                                Else
                                    MessageBox.Show("Reserva descargada en modo TY" & vbNewLine &
                                      "Actualice Numero de Tiquete, Proveedor y guarde Expediente", "Descarga", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                                End If

                            Catch ex As Exception
                                oTravelFile = New Billing.clsFile
                                dsPNR = New Billing.dsTravelFile
                                Dim exe As New IntegraExceptions.clsException
                                exe.SaveException(ex.Message.ToString, ex.StackTrace.ToString, System.Reflection.MethodInfo.GetCurrentMethod.Name, "", ex.Source.ToString)

                                MessageBox.Show("Imposible Almacenar Expediente " & vbNewLine & ex.Message, "Descarga PNR ", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                Me.Cursor = Cursors.Default
                                Exit Sub
                            End Try
                            'If Not dsPNR Is Nothing Then
                            '  'oTravelFile.Save(gstrUsuario)
                            '  cboCoin.Text = oTravelFile.CoinIATACode
                            '  txtTMR.Text = oTravelFile.TMR
                            '  'ReDim Preserve FileId(FileIdIndex)
                            '  'FileId(FileIdIndex) = oTravelFile.Id
                            '  'FileIdIndex += 1
                            If Not dsPNR Is Nothing Then
                                If dsPNR.Tables("FileDetails").Rows.Count > 0 Then
                                    If ((clsFee.ValidateConfiguration(gstrBackOfficeUDLName, gintTravelAgencyBranchID, clsFee.FEEType.TKTNacional) = False) Or (clsFee.ValidateConfiguration(gstrBackOfficeUDLName, gintTravelAgencyBranchID, clsFee.FEEType.TKTInterNacional) = False)) Then
                                        MsgBox("Verifique la configuracion del Fee", MsgBoxStyle.Exclamation, "Fee no configurado")
                                        'Se agrega un parametro 1 para reconocer que es una factura Existente o 
                                        '2 si se necesita recargar el encabezado, 3 caso de Item para no recargar la TRM 12/04/2010
                                        PopulateDetails(2)
                                        MessageBox.Show("Datos de Reserva en pantalla." & vbNewLine &
                                                      "Verifique datos y almacene expediente", "Descarga", MessageBoxButtons.OK, MessageBoxIcon.Information)
                                        Exit Sub
                                    End If

                                    If bFee Then
                                        Dim drFileDetail As DataRow
                                        Dim Rows() As DataRow
                                        Dim ProductType As Integer
                                        Dim dtFiles As DataTable = dsPNR.Tables("FileDetails").Copy()
                                        For Each drFileDetail In dtFiles.Rows
                                            Rows = dsProducts.Tables(PRODUCTS).Select("Id=" & drFileDetail.Item("ProductId"))
                                            ProductType = Rows(0).Item("ProductTypeId")
                                            Select Case ProductType
                                                Case 1 'TKT nacionals
                                                    AddFee(clsFee.FEEType.TKTNacional, CStr(drFileDetail("AmadeusValidationValue")))
                                                Case 2 'TKT Internacional  
                                                    AddFee(clsFee.FEEType.TKTInterNacional, CStr(drFileDetail("AmadeusValidationValue")))
                                            End Select
                                        Next
                                    End If
                                    'Se agrega un parametro 1 para reconocer que es una factura Existente o 
                                    '2 si se necesita recargar el encabezado, 3 caso de Item para no recargar la TRM 12/04/2010
                                    PopulateDetails(2)
                                    MessageBox.Show("Datos de Reserva en pantalla." & vbNewLine &
                                                  "Verifique datos y almacene expediente", "Descarga", MessageBoxButtons.OK, MessageBoxIcon.Information)
                                    '    cmdDownloadPNR.Enabled = False

                                End If

                            End If
                        Else
                            MessageBox.Show("Debe seleccionar un Cliente", "Asociar Cliente", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        End If
                    Else
                        MessageBox.Show("Longitud de Record Localizador no Valida", "PNR", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    End If
                    Me.Cursor = Cursors.Default
                Case 2 'SABRE
                    If txtPNR.Text.Length > 0 Then DownloadSabre()
                Case 3 'GALILEO
                    MessageBox.Show("Descarga no soportada", "Descargar", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Case 4 'WORLD SPAM
                    MessageBox.Show("Descarga no soportada", "Descargar", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Case 6 ' Amadeus WS
                    Dim blnContinua As Boolean = False
                    Dim result As DialogResult
                    If txtCustomer.Text <> "" Then
                        If Not grdInvoiceDetails.DataSource Is Nothing Then
                            result = MessageBox.Show("Se borraran los ítems que se encuentran en la grilla de facturación" & vbNewLine &
                                                    "Desea continuar?", "Descarga", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

                            If result = DialogResult.Yes Then
                                blnContinua = True
                                ClearForm()
                            Else
                                Me.Cursor = Cursors.Default
                                Exit Sub
                            End If
                        Else
                            blnContinua = True
                        End If

                        If blnContinua = True Then
                            oTravelFile = New Billing.clsFile
                            oTravelFile.PNRNumber = txtPNR.Text
                            dsPNR = New Billing.dsTravelFile
                            oTravelFile.Customer = objCustomer
                            oTravelFile.DestinationId = cbodestination.SelectedValue
                            Try
                                oTravelFile.PNRNumber = txtPNR.Text
                                oTravelFile.CustomerID = txtCustomer.Tag
                                oTravelFile.UserCode = gstrUsuario
                                oTravelFile.AgencyBranchId = gintTravelAgencyBranchID
                                oTravelFile.UdlFileName = gstrBackOfficeUDLName
                                oTravelFile.Customer = objCustomer
                                oTravelFile.DestinationId = cbodestination.SelectedValue
                                dsPNR = oTravelFile.DownloadPNRFromWS(dsPNR)
                                If Not dsPNR Is Nothing Then
                                    ' MsgBox(dsPNR.Tables("File").Rows(0)("CreationDate"))
                                    EsPorDescarga = False
                                    Me.intCount = dsPNR.Tables(4).Rows.Count
                                    'PopulateDetails()
                                    PopulateDetails(2)
                                End If
                                If Not oTravelFile.mBlnError Then
                                    MessageBox.Show("Datos de Reserva en pantalla." & vbNewLine & "Verifique datos y almacene expediente", "Descarga", MessageBoxButtons.OK, MessageBoxIcon.Information)
                                    txtPNR.Text = ""
                                End If
                                Me.Cursor = Cursors.Default
                            Catch ex As Exception
                                oTravelFile = New Billing.clsFile
                                oTravelFile.PNRNumber = txtPNR.Text
                                dsPNR = New Billing.dsTravelFile
                                MessageBox.Show("Imposible Almacenar Expediente " & vbNewLine & ex.Message, "Descarga PNR ", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                Me.Cursor = Cursors.Default
                                Exit Sub
                            End Try
                        End If
                    Else
                        MessageBox.Show("Debe seleccionar un Cliente", "Asociar Cliente", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Me.Cursor = Cursors.Default
                    End If

            End Select

        End Sub

        Private Function PopulateDetails()
            Dim dr As DataRow
            Dim decTotal As Decimal
            If dsPNR.Tables("FileDetails").Rows.Count > 0 Then

                '***********************************************************************************************************************************************
                '* Descripcion 		: [BOS EC] - Se valida la cantidad de expedientes, si es mayor a 1 se realiza la revision de que el TKT este en varios expedientes,
                '*                               En caso afirmativo se informa al usuario.
                '* Observaciones 	: 
                '* Realizado por 	: [ChavarroE] - 14/08/2008
                '***********************************************************************************************************************************************
                'If dsPNR.Tables("Ticket").Rows.Count > 1 Then
                '    For Each drExpediente As DataRow In dsPNR.Tables("Ticket").Rows
                '        If ExistTicketActualInvoice(drExpediente("SerieNumber"), drExpediente("TicketNumber")) Then
                '            MessageBox.Show("Por favor revise, existen boletos repetidos en los expedientes", "Facturacion", MessageBoxButtons.OK, MessageBoxIcon.Information)
                '            mBlnError= true 
                '            Exit Function
                '        End If
                '    Next
                'End If
                If EsPorDescarga Then
                    Try
                        Dim intIndex As Integer
                        If Me.intCount = dsPNR.Tables(4).Rows.Count Then
                            Dim customerRow() As Data.DataRow
                            customerRow = dsPNR.Tables("FileDetails").Select("Productid = 4")

                            For intIndex = 0 To customerRow.Length - 1
                                customerRow(intIndex)(1) = 3
                                '     dsPNR.Tables("FileDetails").AcceptChanges()
                            Next

                        End If
                    Catch ex As Exception

                    End Try
                End If


                grdInvoiceDetails.DataSource = dsPNR.Tables("FileDetails")

                With grdInvoiceDetails.TableStyles(0)
                    .MappingName = dsPNR.Tables("FileDetails").TableName
                    .GridColumnStyles(0).MappingName = "Facturar"
                    .GridColumnStyles(1).MappingName = "Productid"
                    .GridColumnStyles(2).MappingName = "PaxFirstName"
                    .GridColumnStyles(3).MappingName = "AmadeusValidationValue"
                    .GridColumnStyles(4).MappingName = "Fare"
                    .GridColumnStyles(5).MappingName = "FareWithTaxes"

                    .GridColumnStyles(6).MappingName = "CostCenterDesc"
                    .GridColumnStyles(7).MappingName = "EmployeeIdDesc"
                    .GridColumnStyles(8).MappingName = "ReasonCodeDesc"

                    .GridColumnStyles(9).MappingName = "SupplierName"

                    If Not bLoadCCenter Then .GridColumnStyles(6).Width = 0
                    If Not bLoadEmployeeId Then .GridColumnStyles(7).Width = 0
                    If Not bLoadReasonCode Then .GridColumnStyles(8).Width = 0


                    CmdBill.Enabled = True
                    cmdReference.Enabled = True
                    'cmdSalesNote.Enabled = True
                    cmdFile.Enabled = True

                End With

                If dsPNR.Tables("FileDetails").Rows.Count > 0 Then
                    txtTMR.Text = Format(CDec(dsPNR.Tables("FileDetails").Rows(0).Item("TMR")), "###,###,###.00")
                End If

                For Each dr In dsPNR.Tables("FileDetails").Rows
                    decTotal += dr.Item("Farewithtaxes")
                Next
                txtTotal.Text = Format(decTotal, "###,###,###.00")
            Else
                txtTotal.Text = 0
            End If
        End Function

        Private Sub DownloadAmadeus()

        End Sub

        'Se agrega un parametro 1 para reconocer que es una factura Existente o 
        '2 si se necesita recargar el encabezado, 3 caso de Item para no recargar la TRM 12/04/2010

        Private Function PopulateDetails(ByVal tipoCarga As Integer)
            '1 Factura o Item, 2 Expediente y Descarga, 3 Caso Especial de TRM por Item para no modificarlo
            Dim dr As DataRow
            Dim decTotal As Decimal

            Dim intProductType As Integer
            Dim intIndice As Integer
            Dim showgrid As Boolean
            showgrid = True

            If dsPNR.Tables("FileDetails").Rows.Count > 0 Then
                Me.grdInvoiceDetails.DataSource = dsPNR.Tables("FileDetails")

                If tipoCarga = 2 Then

                    Dim TypeProd As Integer
                    Dim strTemp1 As String
                    Dim strTemp2 As String

                    If gbolFee Then
                        Dim oRow() As DataRow
                        oRow = dsPNR.Tables("FileDetails").Select("ProductId = 3 OR ProductId= 4") 'tkt aereos
                        If oRow.Length > 0 Then
                            Dim dsProductFee As DataSet
                            Dim objFee As New FeeCliente.clsFeeCliente
                            objFee.UdlFileName = gstrBackOfficeUDLName
                            If objFee.GetProductFee(Me.txtCustomer.Tag, 1) = 0 Then
                                MessageBox.Show("El cliente no tiene configurado correctamente el FEE", "Configuración del Fee", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                                showgrid = False
                                Exit Function
                            Else
                                For intIndice = 0 To dsPNR.Tables("FileDetails").Rows.Count - 1
                                    strTemp1 = dsPNR.Tables("FileDetails").Rows(intIndice).Item("AmadeusValidationValue")
                                    intProductType = dsPNR.Tables("FileDetails").Rows(intIndice).Item("Productid")
                                    Dim strExp As String
                                    If (strTemp1.IndexOf("/") = -1) Then
                                        strTemp2 = strTemp1.Replace("-", "/")
                                        'oRow = dsPNR.Tables("FileDetails").Select("AmadeusValidationValue=" & strTemp2)
                                        ''strExp = "AmadeusValidationValue = " & strTemp2
                                        ''oRow = dsPNR.Tables("FileDetails").Select(strExp)
                                        oRow = dsPNR.Tables("FileDetails").Select("AmadeusValidationValue=" & "'" & strTemp2 & "'")
                                        If oRow.Length = 0 Then
                                            If intProductType = 3 Then
                                                TypeProd = 1
                                            ElseIf intProductType = 4 Then
                                                TypeProd = 2
                                            End If
                                            AddCustomerFee(TypeProd, strTemp2)
                                        End If
                                    End If
                                Next
                            End If
                        End If
                    End If
                End If

                With grdInvoiceDetails.TableStyles(0)
                    .MappingName = dsPNR.Tables("FileDetails").TableName
                    .GridColumnStyles(0).MappingName = "Facturar"
                    .GridColumnStyles(1).MappingName = "Productid"
                    .GridColumnStyles(2).MappingName = "PaxFirstName"
                    .GridColumnStyles(3).MappingName = "AmadeusValidationValue"
                    .GridColumnStyles(4).MappingName = "Fare"
                    .GridColumnStyles(5).MappingName = "FareWithTaxes"
                    If bLoadCCenter Then
                        .GridColumnStyles(6).MappingName = "CostCenterDesc"
                        .GridColumnStyles(6).Width = 75
                    Else
                        .GridColumnStyles(6).MappingName = "CostCenterDesc"
                        .GridColumnStyles(6).Width = 0
                    End If
                    If bLoadEmployeeId Then
                        .GridColumnStyles(7).MappingName = "EmployeeIdDesc"
                        .GridColumnStyles(7).Width = 75
                    Else
                        .GridColumnStyles(7).MappingName = "EmployeeIdDesc"
                        .GridColumnStyles(7).Width = 0
                    End If

                    If bLoadReasonCode Then
                        .GridColumnStyles(8).MappingName = "ReasonCodeDesc"
                        .GridColumnStyles(8).Width = 75
                    Else
                        .GridColumnStyles(8).MappingName = "ReasonCodeDesc"
                        .GridColumnStyles(8).Width = 0
                    End If

                    .GridColumnStyles(9).MappingName = "SupplierName"
                    .GridColumnStyles(10).MappingName = "ServiceSupplierName"


                    If isTemporal = False Then
                        CmdBill.Enabled = True
                        cmdReference.Enabled = True
                    End If

                End With

                'If dsPNR.Tables("FileDetails").Rows.Count > 0 Then
                '    txtTMR.Text = Format(CDec(dsPNR.Tables("FileDetails").Rows(0).Item("TMR")), "###,###,###.00")
                'End If

                For Each dr In dsPNR.Tables("FileDetails").Rows
                    decTotal += dr.Item("Farewithtaxes")
                Next
                Me.txtTotal.Text = Format(decTotal, "###,###,###.00")

                'Inicio Andres Gonzalez 21-04-2009 Billing Peru

                If tipoCarga <> 3 Then
                    If Not distinct(dsPNR.Tables("FileDetails"), "TMR").Rows.Count > 1 Then
                        If CDec(dsPNR.Tables("FileDetails").Rows(0).Item("TMR")) <> 0 Then
                            Me.txtTMR.Text = Format(CDec(dsPNR.Tables("FileDetails").Rows(0).Item("TMR")), "###,###,###.00")
                        End If
                    End If

                    If distinct(dsPNR.Tables("File"), "ServiceOrder").Rows.Count > 1 Then
                        Me.txtServiceOrder.Text = ""
                    Else
                        If Not IsDBNull(dsPNR.Tables("File").Rows(0).Item("ServiceOrder")) Then
                            Me.txtServiceOrder.Text = dsPNR.Tables("File").Rows(0).Item("ServiceOrder")
                        Else
                            Me.txtServiceOrder.Text = ""
                        End If
                    End If
                End If

                'Se agrega Validación para reconocer si se necesita recargar el encabezado 12/04/2010
                If tipoCarga = 2 Then

                    If Not distinct(dsPNR.Tables("File"), "Observation").Rows.Count > 1 Then
                        If IsDBNull(dsPNR.Tables("File").Rows(0).Item("Observation")) Then
                            Me.txtObservations.Text = ""
                        Else
                            Me.txtObservations.Text = dsPNR.Tables("File").Rows(0).Item("Observation")
                        End If
                    Else
                        Me.txtObservations.Text = ""
                    End If

                    If distinct(dsPNR.Tables("FileDetails"), "DestinationID").Rows.Count > 1 Then
                        Me.cbodestination.SelectedValue = -1
                        'Me.cbodestination.SelectedValue = -1
                    Else
                        Me.cbodestination.SelectedValue = dsPNR.Tables("FileDetails").Rows(0).Item("DestinationID")
                    End If

                    If distinct(dsPNR.Tables("File"), "EmpSalesmanId").Rows.Count > 1 Then
                        Me.cboSalesMan.SelectedIndex = -1
                        'Me.cboSalesMan.SelectedIndex = -1
                    Else
                        Me.cboSalesMan.SelectedValue = dsPNR.Tables("File").Rows(0).Item("EmpSalesmanId")
                    End If

                    If distinct(dsPNR.Tables("File"), "EmpAgentId").Rows.Count > 1 Then
                        Me.cboAgent.SelectedIndex = -1
                        'Me.cboAgent.SelectedIndex = -1
                    Else
                        cboAgent.SelectedValue = dsPNR.Tables("File").Rows(0).Item("EmpAgentId")
                    End If

                    If distinct(dsPNR.Tables("File"), "SalesTypeId").Rows.Count > 1 Then
                        Me.cboSalesType.SelectedIndex = -1
                        'Me.cboSalesType.SelectedIndex = -1
                    Else
                        Me.cboSalesType.SelectedValue = dsPNR.Tables("File").Rows(0).Item("SalesTypeId")
                    End If

                    If distinct(dsPNR.Tables("File"), "ServiceOrder").Rows.Count > 1 Then
                        Me.txtServiceOrder.Text = ""
                    Else
                        If Not IsDBNull(dsPNR.Tables("File").Rows(0).Item("ServiceOrder")) Then
                            Me.txtServiceOrder.Text = dsPNR.Tables("File").Rows(0).Item("ServiceOrder")
                        Else
                            Me.txtServiceOrder.Text = ""
                        End If
                    End If

                    If distinct(dsPNR.Tables("File"), "CoinIATACode").Rows.Count > 1 Then
                        MessageBox.Show("No se pueden agregar expedientes con monedas diferentes")
                        'ClearForm()
                    Else
                        Me.cboCoin.Text = dsPNR.Tables("File").Rows(0).Item("CoinIATACode")
                    End If
                End If
                'Fin Andres Gonzalez 21-04-2009 Billing Peru


            Else
                txtTotal.Text = 0
            End If
        End Function

        Private Function PopulateDetailsExped(ByVal tipoCarga As Integer)
            '1 Factura o Item, 2 Expediente y Descarga, 3 Caso Especial de TRM por Item para no modificarlo
            Dim dr As DataRow
            Dim decTotal As Decimal

            Dim intProductType As Integer
            Dim intIndice As Integer
            Dim showgrid As Boolean
            showgrid = True



            If dsPNR.Tables("FileDetails").Rows.Count > 0 Then
                Me.grdInvoiceDetails.DataSource = dsPNR.Tables("FileDetails")



                'If tipoCarga = 2 Then

                '    Dim TypeProd As Integer
                '    Dim strTemp1 As String
                '    Dim strTemp2 As String

                '    If gbolFee Then
                '        Dim oRow() As DataRow
                '        oRow = dsPNR.Tables("FileDetails").Select("ProductId = 3 OR ProductId= 4") 'tkt aereos
                '        If oRow.Length > 0 Then
                '            Dim dsProductFee As DataSet
                '            Dim objFee As New FeeCliente.clsFeeCliente
                '            objFee.UdlFileName = gstrBackOfficeUDLName
                '            If objFee.GetProductFee(Me.txtCustomer.Tag, 1) = 0 Then
                '                MessageBox.Show("El cliente no tiene configurado correctamente el FEE", "Configuración del Fee", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                '                showgrid = False
                '                Exit Function
                '            Else
                '                For intIndice = 0 To dsPNR.Tables("FileDetails").Rows.Count - 1
                '                    strTemp1 = dsPNR.Tables("FileDetails").Rows(intIndice).Item("AmadeusValidationValue")
                '                    intProductType = dsPNR.Tables("FileDetails").Rows(intIndice).Item("Productid")
                '                    Dim strExp As String
                '                    If (strTemp1.IndexOf("/") = -1) Then
                '                        strTemp2 = strTemp1.Replace("-", "/")
                '                        'oRow = dsPNR.Tables("FileDetails").Select("AmadeusValidationValue=" & strTemp2)
                '                        ''strExp = "AmadeusValidationValue = " & strTemp2
                '                        ''oRow = dsPNR.Tables("FileDetails").Select(strExp)
                '                        oRow = dsPNR.Tables("FileDetails").Select("AmadeusValidationValue=" & "'" & strTemp2 & "'")
                '                        If oRow.Length = 0 Then
                '                            If intProductType = 3 Then
                '                                TypeProd = 1
                '                            ElseIf intProductType = 4 Then
                '                                TypeProd = 2
                '                            End If
                '                            AddCustomerFee(TypeProd, strTemp2)
                '                        End If
                '                    End If
                '                Next
                '            End If
                '        End If
                '    End If
                'End If

                With grdInvoiceDetails.TableStyles(0)
                    .MappingName = dsPNR.Tables("FileDetails").TableName
                    .GridColumnStyles(0).MappingName = "Facturar"
                    .GridColumnStyles(1).MappingName = "Productid"
                    .GridColumnStyles(2).MappingName = "PaxFirstName"
                    .GridColumnStyles(3).MappingName = "AmadeusValidationValue"
                    .GridColumnStyles(4).MappingName = "Fare"
                    .GridColumnStyles(5).MappingName = "FareWithTaxes"
                    If bLoadCCenter Then
                        .GridColumnStyles(6).MappingName = "CostCenterDesc"
                        .GridColumnStyles(6).Width = 75
                    Else
                        .GridColumnStyles(6).MappingName = "CostCenterDesc"
                        .GridColumnStyles(6).Width = 0
                    End If
                    If bLoadEmployeeId Then
                        .GridColumnStyles(7).MappingName = "EmployeeIdDesc"
                        .GridColumnStyles(7).Width = 75
                    Else
                        .GridColumnStyles(7).MappingName = "EmployeeIdDesc"
                        .GridColumnStyles(7).Width = 0
                    End If

                    If bLoadReasonCode Then
                        .GridColumnStyles(8).MappingName = "ReasonCodeDesc"
                        .GridColumnStyles(8).Width = 75
                    Else
                        .GridColumnStyles(8).MappingName = "ReasonCodeDesc"
                        .GridColumnStyles(8).Width = 0
                    End If

                    .GridColumnStyles(9).MappingName = "SupplierName"
                    .GridColumnStyles(10).MappingName = "ServiceSupplierName"

                    If isTemporal = False Then
                        CmdBill.Enabled = True
                        cmdReference.Enabled = True
                    End If

                End With

                'If dsPNR.Tables("FileDetails").Rows.Count > 0 Then
                '    txtTMR.Text = Format(CDec(dsPNR.Tables("FileDetails").Rows(0).Item("TMR")), "###,###,###.00")
                'End If

                For Each dr In dsPNR.Tables("FileDetails").Rows
                    decTotal += dr.Item("Farewithtaxes")
                Next
                Me.txtTotal.Text = Format(decTotal, "###,###,###.00")

                'Inicio Andres Gonzalez 21-04-2009 Billing Peru

                If tipoCarga <> 3 Then
                    If Not distinct(dsPNR.Tables("FileDetails"), "TMR").Rows.Count > 1 Then
                        If CDec(dsPNR.Tables("FileDetails").Rows(0).Item("TMR")) <> 0 Then
                            Me.txtTMR.Text = Format(CDec(dsPNR.Tables("FileDetails").Rows(0).Item("TMR")), "###,###,###.00")
                        End If


                    End If

                    If distinct(dsPNR.Tables("File"), "ServiceOrder").Rows.Count > 1 Then
                        Me.txtServiceOrder.Text = ""
                    Else
                        If Not IsDBNull(dsPNR.Tables("File").Rows(0).Item("ServiceOrder")) Then
                            Me.txtServiceOrder.Text = dsPNR.Tables("File").Rows(0).Item("ServiceOrder")
                        Else
                            Me.txtServiceOrder.Text = ""
                        End If
                    End If
                End If

                'Se agrega Validación para reconocer si se necesita recargar el encabezado 12/04/2010
                'If tipoCarga = 2 Then

                If Not distinct(dsPNR.Tables("File"), "Observation").Rows.Count > 1 Then
                    If IsDBNull(dsPNR.Tables("File").Rows(0).Item("Observation")) Then
                        Me.txtObservations.Text = ""
                    Else
                        Me.txtObservations.Text = dsPNR.Tables("File").Rows(0).Item("Observation")
                    End If
                Else
                    Me.txtObservations.Text = ""
                End If

                If distinct(dsPNR.Tables("File"), "DestinationID").Rows.Count > 1 Then
                    Me.cbodestination.SelectedValue = -1
                    'Me.cbodestination.SelectedValue = -1
                Else
                    Me.cbodestination.SelectedValue = dsPNR.Tables("File").Rows(0).Item("DestinationID")
                End If


                'Vendedor
                If distinct(dsPNR.Tables("File"), "EmpSalesmanId").Rows.Count > 1 Then
                    If Not IsDBNull(objCustomer.SalesManID) Then
                        Me.cboSalesMan.SelectedValue = objCustomer.SalesManID
                    Else
                        Me.cboSalesMan.SelectedIndex = -1
                    End If
                Else
                    If Not IsDBNull(dsPNR.Tables("File").Rows(0).Item("EmpSalesmanId")) And dsPNR.Tables("File").Rows(0).Item("EmpSalesmanId") <> 0 Then
                        Me.cboSalesMan.SelectedValue = dsPNR.Tables("File").Rows(0).Item("EmpSalesmanId")
                    Else
                        If Not IsDBNull(objCustomer.SalesManID) Then
                            Me.cboSalesMan.SelectedValue = objCustomer.SalesManID
                        Else
                            Me.cboSalesMan.SelectedIndex = 0
                        End If
                    End If
                End If


                'Tiqueteador
                If distinct(dsPNR.Tables("File"), "EmpAgentId").Rows.Count > 1 Then
                    If Not IsDBNull(objCustomer.AgentID) Then
                        Me.cboAgent.SelectedValue = objCustomer.AgentID
                    Else
                        Me.cboAgent.SelectedIndex = -1
                    End If
                Else
                    If Not IsDBNull(dsPNR.Tables("File").Rows(0).Item("EmpAgentId")) And dsPNR.Tables("File").Rows(0).Item("EmpAgentId") <> 0 Then
                        Me.cboAgent.SelectedValue = dsPNR.Tables("File").Rows(0).Item("EmpAgentId")
                    Else
                        If Not IsDBNull(objCustomer.AgentID) Then
                            Me.cboAgent.SelectedValue = objCustomer.AgentID
                        Else
                            Me.cboAgent.SelectedIndex = 0
                        End If
                    End If
                End If



                If distinct(dsPNR.Tables("File"), "SalesTypeId").Rows.Count > 1 Then
                    Me.cboSalesType.SelectedIndex = -1
                    'Me.cboSalesType.SelectedIndex = -1
                Else
                    Me.cboSalesType.SelectedValue = dsPNR.Tables("File").Rows(0).Item("SalesTypeId")
                End If

                If distinct(dsPNR.Tables("File"), "ServiceOrder").Rows.Count > 1 Then
                    Me.txtServiceOrder.Text = ""
                Else
                    If Not IsDBNull(dsPNR.Tables("File").Rows(0).Item("ServiceOrder")) Then
                        Me.txtServiceOrder.Text = dsPNR.Tables("File").Rows(0).Item("ServiceOrder")
                    Else
                        Me.txtServiceOrder.Text = ""
                    End If
                End If

                If distinct(dsPNR.Tables("File"), "CoinIATACode").Rows.Count > 1 Then
                    MessageBox.Show("No se pueden agregar expedientes con monedas diferentes")
                    '  ' ClearForm()
                Else
                    Me.cboCoin.Text = dsPNR.Tables("File").Rows(0).Item("CoinIATACode")
                End If
                'End If
                'Fin Andres Gonzalez 21-04-2009 Billing Peru


            Else
                txtTotal.Text = 0
            End If
        End Function

        Private Sub AddCustomerTA(ByVal filedetailID As Integer)
            Dim drResult As DataRow
            Dim objTA As New TaFeeCalc.ClsTAFee
            Try
                objTA.FileDetailID = filedetailID
                objTA.UdlFileName = gstrBackOfficeUDLName
                'objTA.Ta = 1
                If objTA.Ta Then
                    Dim intFiledetailidTA As Integer = objTA.IDTa
                    'drResult = objTA.WorkRow
                End If
                If objTA.Fee Then
                    Dim intFiledetailidTA As Integer = objTA.IDFee
                End If

                Dim dr As DataRow
                Const PorFacturar As Integer = 2

                ManualElement += 1

                dr = dsPNR.Tables("FileDetails").NewRow
                dr = drResult

                dsPNR.Tables("FileDetails").Rows.Add(dr)





            Catch ex As Exception

            End Try













        End Sub

        Private Sub AddCustomerFee(ByVal Type As Integer, ByVal AmadeusValue As String)

            Dim objFee As New clsFeeCliente
            Dim dr As DataRow
            Const PorFacturar As Integer = 2
            objFee.UdlFileName = gstrBackOfficeUDLName
            Dim Product As Integer = objFee.GetProductFee(Me.txtCustomer.Tag, Type)
            Dim Fare As Decimal = objFee.GetProductCostFee(Me.txtCustomer.Tag, Type)
            Dim ValueOfTaxes As Decimal = 0

            ManualElement += 1

            dr = dsPNR.Tables("FileDetails").NewRow
            dr("Id") = ManualElement
            dr("ProductId") = Product
            dr("FareWithTaxes") = Fare
            dr("Fare") = Fare
            If AmadeusValue = String.Empty Then
                dr("AmadeusValidationValue") = CStr(dsPNR.Tables("FileDetails").Rows(dsPNR.Tables("FileDetails").Rows.Count - 1)("AmadeusValidationValue")).Replace("-", "/")
            Else
                dr("AmadeusValidationValue") = AmadeusValue.ToString
            End If
            dr("FileId") = 1
            dr("TMR") = CDec(txtTMR.Text) 'TRM
            dr("PaxFirstName") = dsPNR.Tables("FileDetails").Rows(dsPNR.Tables("FileDetails").Rows.Count - 1)("PaxFirstName")
            dr("PaxLastName") = dsPNR.Tables("FileDetails").Rows(dsPNR.Tables("FileDetails").Rows.Count - 1)("PaxLastName")
            If bLoadEmployeeId Then dr("CEmyId") = CInt(dsPNR.Tables("FileDetails").Rows(dsPNR.Tables("FileDetails").Rows.Count - 1)("CEmyId"))
            If bLoadCCenter Then dr("CCostCenterId") = CInt(dsPNR.Tables("FileDetails").Rows(dsPNR.Tables("FileDetails").Rows.Count - 1)("CCostCenterId"))
            'If bLoadReasonCode Then dr("CReasonCodeId") = 0
            If bLoadReasonCode Then dr("CReasonCodeId") = CInt(dsPNR.Tables("FileDetails").Rows(dsPNR.Tables("FileDetails").Rows.Count - 1)("CReasonCodeId"))
            dr("ProductStateId") = PorFacturar
            dr("DestinationId") = cbodestination.SelectedValue
            dr("Element") = ManualElement
            dr("SupplierId") = AgencyFeeSupplierId
            dr("Facturar") = True
            If bLoadCCenter Then dr("CostCenterDesc") = CStr(dsPNR.Tables("FileDetails").Rows(dsPNR.Tables("FileDetails").Rows.Count - 1)("CostCenterDesc"))
            If bLoadEmployeeId Then dr("EmployeeIDDesc") = CStr(dsPNR.Tables("FileDetails").Rows(dsPNR.Tables("FileDetails").Rows.Count - 1)("EmployeeIDDesc"))
            'If bLoadReasonCode Then dr("ReasonCodeDesc") = ""
            If bLoadReasonCode Then dr("ReasonCodeDesc") = CStr(dsPNR.Tables("FileDetails").Rows(dsPNR.Tables("FileDetails").Rows.Count - 1)("ReasonCodeDesc"))
            dr("PaymentModified") = False
            If Not String.IsNullOrEmpty(Me.txtTMR.Text) Then
                If CDec(Me.txtTMR.Text) <> 0 Then
                    dr("ForeignFare") = Fare / CDec(Me.txtTMR.Text)
                Else
                    dr("ForeignFare") = 0
                End If
            Else
                dr("ForeignFare") = 0
            End If
            'dr("ForeignFare") = Fare / CDec(Me.txtTMR.Text)
            dr("SupplierName") = AgencyFeeSupplierName
            dr("CommisionCodeId") = 1
            dr("ReferenceValue") = 0
            dr("ReferenceDate") = DateTime.Now
            dsPNR.Tables("FileDetails").Rows.Add(dr)

            Dim drForTaxes As DataRow
            For Each drForTaxes In objFee.GetCustomerFeeTaxesProducts(Me.txtCustomer.Tag, Type).Rows
                Dim drTax As DataRow = dsPNR.Tables("FileTaxes").NewRow()
                If dsPNR.Tables("FileTaxes").Compute("MAX(Id)", String.Empty) Is DBNull.Value Then
                    drTax("Id") = 1
                Else
                    drTax("Id") = CInt(dsPNR.Tables("FileTaxes").Compute("MAX(Id)", String.Empty)) + 1
                End If
                drTax("TaxCode") = drForTaxes("AmadeusCode")
                drTax("FileDetailsId") = ManualElement
                drTax("Element") = ManualElement
                drTax("TaxDesc") = drForTaxes("Name")
                drTax("Base") = Fare

                If CDec(drForTaxes("Net")) = 0 Then
                    Dim ValueToRetention As Decimal = (Fare * CDec(drForTaxes("Base"))) / 100
                    drTax("Value") = (ValueToRetention * CDec(drForTaxes("Percentage"))) / 100
                Else
                    drTax("Value") = CDec(drForTaxes("Net"))
                End If

                If drForTaxes("Sign") = "+" Then
                    drTax("Value") = Decimal.Round(drTax("Value"), 0)
                Else
                    drTax("Value") = Decimal.Round(drTax("Value") * (-1), 0)
                End If

                ValueOfTaxes += drTax("Value")
                dsPNR.Tables("FileTaxes").Rows.Add(drTax)
            Next

            dr = dsPNR.Tables("FileDetails").Rows(dsPNR.Tables("FileDetails").Rows.Count - 1)
            dr.BeginEdit()
            dr("FareWithTaxes") = Fare + ValueOfTaxes
            dr.EndEdit()

            dr = dsPNR.Tables("Payments").NewRow()
            If dsPNR.Tables("Payments").Compute("MAX(Id)", String.Empty) Is DBNull.Value Then
                dr("Id") = 1
            Else
                dr("Id") = CInt(dsPNR.Tables("Payments").Compute("MAX(Id)", String.Empty)) + 1
            End If

            dr("FileDetailId") = ManualElement
            dr("PaymentMethodId") = 2
            dr("Value") = Fare + ValueOfTaxes
            dr("Element") = ManualElement
            dr("PaymentMethodDesc") = "Efectivo"
            dsPNR.Tables("Payments").Rows.Add(dr)

        End Sub

        'Inicio Andres Gonzalez 22-04-2009 Billing Peru
        Public Function distinct(ByVal dt As DataTable,
           ByVal dist As String) As DataTable
            Dim dtclone As DataTable = dt.Clone
            Dim dv As New DataView(dt)
            dv.Sort = dist
            Dim myselold As String = ""
            For i As Integer = 0 To dv.Count - 1
                If myselold <> dv(i)(dist).ToString Then
                    Dim drn As DataRow = dtclone.NewRow
                    For y As Integer = 0 To drn.ItemArray.Length - 1
                        drn(y) = dv(i)(y)
                    Next
                    myselold = dv(i)(dist).ToString
                    dtclone.Rows.Add(drn)
                End If
            Next
            Return dtclone
        End Function

        Private Sub cmdCustomerSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdCustomerSearch.Click
            ShowCustomerSearchForm()
        End Sub

        Private Sub ShowCustomerSearchForm()
            Dim ofrmSearch As New frmCustomerSearch
            Dim bLoadReasonCode As Boolean
            Dim bLoadCCenter As Boolean
            Dim bLoadEmployeeId As Boolean
            Const CUSTOMER As Integer = 1
            Const CONTADO As String = "Contado" 'constante para el manejo de la condición de venta
            ofrmSearch.ThirdPartyTypeID = CUSTOMER
            ofrmSearch.ShowDialog()
            If ofrmSearch.OK Then
                objCustomer = ofrmSearch.Customer

                If objCustomer.ThirdParty.DocumentTypeID = 1 Or objCustomer.ThirdParty.DocumentTypeID = 4 Then
                    'VALIDACIÓN SÓLO NÚMEROS PARA NIT Y CÉDULA
                    If (Regex.IsMatch(objCustomer.ThirdParty.DocumentNumber, "[^0-9]")) Then
                        MessageBox.Show("El número de documento del cliente no es válido, por favor ingrese solo números.", "Facturación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        ClearCustomerBoxes()
                        objCustomer = Nothing
                        Exit Sub
                    End If

                    If objCustomer.ThirdParty.DocumentTypeID = 1 Then
                        ''VALIDACIONES PARA CÉDULA
                        If objCustomer.ThirdParty.DocumentNumber.Length < 5 Or objCustomer.ThirdParty.DocumentNumber.Length > 10 Then
                            MessageBox.Show("El número de documento del cliente no es válido, debe tener entre cinco (5) y diez (10) digitos.", "Facturación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                            ClearCustomerBoxes()
                            objCustomer = Nothing
                            Exit Sub
                        End If
                    ElseIf objCustomer.ThirdParty.DocumentTypeID = 4 Then
                        ''VALIDACIONES PARA EL NIT
                        If objCustomer.ThirdParty.Naturaleza = "Jurídica" Then

                            If objCustomer.ThirdParty.DocumentNumber.Length < 9 Then
                                MessageBox.Show("El número de documento del cliente no es válido, debe ser de nueve (9) digitos.", "Facturación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                ClearCustomerBoxes()
                                objCustomer = Nothing
                                Exit Sub
                            End If
                        End If
                    End If
                End If

                'If Not ValidateCustomerInvoice() Then
                '    MessageBox.Show("El tipo de documento del cliente no tiene configurado el codigo DIAN" & vbNewLine & "Verifique la configuracion de  los documentos", "Facturacion", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                '    ClearCustomerBoxes()
                '    objCustomer = Nothing
                '    Exit Sub
                'End If
                'CJaramillo [EB]
                Dim message As String = ""
                If Not objCustomer.ValidateCustomer(objCustomer.ThirdPartyID, message) Then
                    MessageBox.Show(message, "Facturacion", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    ClearCustomerBoxes()
                    objCustomer = Nothing
                    Exit Sub
                End If

                If Not objCustomer.Enabled Then
                    MessageBox.Show("Cliente no se encuentra habilitado", "Cliente inactivo", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    ClearCustomerBoxes()
                    objCustomer = Nothing
                    Exit Sub
                End If

                'If objCustomer.CreditQuota <= 0 Then
                '    Dim dlgRes As DialogResult
                '    dlgRes = MessageBox.Show("El cliente no tiene cupo disponible, Desea continuar", _
                '            "Cliente Sin Cupo Disponible", _
                '            MessageBoxButtons.YesNo, _
                '            MessageBoxIcon.Question)
                '    If dlgRes = DialogResult.No Then
                '        ClearCustomerBoxes()
                '        objCustomer = Nothing
                '        Exit Sub
                '    End If
                'End If


                Me.cboConditionOfSale.SelectedItem = objCustomer.ConditionOfSale
                If objCustomer.ConditionOfSale <> CONTADO Then

                    CreditAvailableQuota = True
                    If (objCustomer.CreditQuota - objCustomer.CreditAvailableQuota) <= 0 Then
                        Dim dlgRes As DialogResult
                        dlgRes = MessageBox.Show("El cliente no tiene cupo disponible, Desea continuar",
                                "Cliente Sin Cupo Disponible",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Question)
                        CreditAvailableQuota = False
                        If dlgRes = DialogResult.No Then
                            ClearCustomerBoxes()
                            objCustomer = Nothing
                            Exit Sub
                        End If
                    Else
                        If (objCustomer.CreditQuota - objCustomer.CreditAvailableQuota) = 1 Then
                            MessageBox.Show("El cupo asignado del cliente es de: " & FormatCurrency((Math.Round(objCustomer.CreditQuota, 2)), 2) &
                                                                            vbCrLf & "El cupo disponible del cliente es de 1 Peso" &
                                                                            vbCrLf & "Total en Remisiones es de: " & FormatCurrency(objCustomer.TotalReference, 2),
                                                                            "Cupo Disponible del Cliente",
                                                                            MessageBoxButtons.OK,
                                                                            MessageBoxIcon.Information)
                        Else
                            MessageBox.Show("El cupo asignado del cliente es de: " & FormatCurrency((Math.Round(objCustomer.CreditQuota, 2)), 2) &
                                                                            vbCrLf & "El cupo disponible del cliente es de: " & FormatCurrency((Math.Round(objCustomer.CreditQuota - objCustomer.CreditAvailableQuota, 2)), 2) &
                                                                            vbCrLf & "Total en Remisiones es de: " & FormatCurrency(objCustomer.TotalReference, 2),
                                                                            "Cupo Disponible del Cliente",
                                                                            MessageBoxButtons.OK,
                                                                            MessageBoxIcon.Information)
                        End If
                    End If
                End If

                PopulateCustomer()
            End If
            ofrmSearch = Nothing
        End Sub

        Private Overloads Function AddParameter(ByVal Name As String, ByVal Value As Object, ByVal Type As DbType)
            Dim oParam As New SqlClient.SqlParameter(Name, Value)
            oParam.DbType = Type
            oParams.Add(oParam)

        End Function

        Private Function LoadProducts(ByVal TABID As Integer)
            Dim oProducts As New Products.clsProducts
            oProducts.UdlFileName = gstrBackOfficeUDLName
            oProducts.TravelAgencyBranchID = gintTravelAgencyBranchID
            Try
                dsProducts = oProducts.List(True)
            Catch ex As Exception
                Dim exe As New IntegraExceptions.clsException
                exe.SaveException(ex.Message.ToString, ex.StackTrace.ToString, System.Reflection.MethodInfo.GetCurrentMethod.Name, "", ex.Source.ToString)

                MessageBox.Show("Imposible cargar Productos" & vbNewLine & ex.Message, "Listado Productos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try
        End Function

        Private Function PopulateCustomer()

            txtIdentification.Text = objCustomer.ThirdParty.DocumentNumber
            txtCustomer.Text = IIf(objCustomer.TipoDocumento <> 4, IIf(objCustomer.ThirdParty.DocumentTypeID <> 4, objCustomer.ThirdParty.FirstName & " " & objCustomer.ThirdParty.LastName, objCustomer.ThirdParty.FirstName), objCustomer.ThirdParty.FirstName)
            txtCustomer.Tag = objCustomer.ID
            txtAddress.Text = objCustomer.ThirdParty.Address

            If isTemporal = False Then

                cboSalesMan.SelectedValue = objCustomer.SalesManID
                cboAgent.SelectedValue = objCustomer.AgentID

            End If

            txtPhone.Text = objCustomer.ThirdParty.PhoneNumber
            If mintLoading = 0 Then
                dtpInvoiceExpiration.Value = DateAdd(DateInterval.Day, objCustomer.ExpirationDays, dtpInvoiceDate.Value)
            End If

            If objCustomer.CustomerTypeID = 3 Then 'Corporativo
                bLoadCCenter = CBool(objCustomer.HCostCenter)
                bLoadEmployeeId = CBool(objCustomer.HEmployees)
                bLoadReasonCode = CBool(objCustomer.HReasonCode)
                txtServiceOrder.Enabled = CBool(objCustomer.HOrderonwatch)
                txtServiceOrder.Text = objCustomer.SeriveOrder
            Else
                bLoadCCenter = False
                bLoadEmployeeId = False
                bLoadReasonCode = False
                txtServiceOrder.Enabled = False
                txtServiceOrder.Text = ""
            End If


            'Cargar caracteristicas de pago
            Call LoadPaymentCharacteristics()

            mintLoading = 0
        End Function

        Private Function PopulateCustomerFromFiles()

2012:       txtIdentification.Text = objCustomer.ThirdParty.DocumentNumber
            txtCustomer.Text = IIf(objCustomer.TipoDocumento <> 4, IIf(objCustomer.ThirdParty.DocumentTypeID <> 4, objCustomer.ThirdParty.FirstName & " " & objCustomer.ThirdParty.LastName, objCustomer.ThirdParty.FirstName), objCustomer.ThirdParty.FirstName)
            txtCustomer.Tag = objCustomer.ID
            txtAddress.Text = objCustomer.ThirdParty.Address

            If isTemporal = False Then

                cboSalesMan.SelectedValue = objCustomer.SalesManID
                cboAgent.SelectedValue = objCustomer.AgentID

            End If

            txtPhone.Text = objCustomer.ThirdParty.PhoneNumber
            dtpInvoiceExpiration.Value = DateAdd(DateInterval.Day, objCustomer.ExpirationDays, dtpInvoiceDate.Value)
            If isTemporal Then
                If objCustomer.CustomerTypeID = 3 Then 'Corporativo
                    bLoadCCenter = CBool(objCustomer.HCostCenter)
                    bLoadEmployeeId = CBool(objCustomer.HEmployees)
                    bLoadReasonCode = CBool(objCustomer.HReasonCode)
                    txtServiceOrder.Enabled = CBool(objCustomer.HOrderonwatch)
                    txtServiceOrder.Text = ""
                Else
                    bLoadCCenter = False
                    bLoadEmployeeId = False
                    bLoadReasonCode = False
                    txtServiceOrder.Enabled = False
                    txtServiceOrder.Text = ""
                End If
            End If

            'Cargar caracteristicas de pago
            Call LoadPaymentCharacteristics()
        End Function

        Private Function ClearCustomerBoxes()
            txtCustomer.Text = ""
            txtCustomer.Tag = ""
            txtIdentification.Text = ""
            txtAddress.Text = ""
            txtPhone.Text = ""
        End Function

        Private Sub txtIdentification_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtIdentification.Leave
            If Not EsDA Then
                Const CONTADO As String = "Contado" 'constante para el manejo de la condición de venta
                If Len(txtIdentification.Text) > 2 Then
                    objCustomer = New Customer.clsCustomer
                    Try
                        With objCustomer
                            .UdlFileName = gstrBackOfficeUDLName
                            .ThirdParty.TravelAgencyBranchID = gintTravelAgencyBranchID
                            ' .ThirdParty.ThirdPartyTypeID = 1
                            .ThirdParty.DocumentNumber = txtIdentification.Text
                            .ThirdParty.FirstName = "%"
                            .ThirdParty.LastName = "%"
                            .Load()
                            cboConditionOfSale.SelectedItem = objCustomer.ConditionOfSale
                            Dim message As String = ""
                            If Not objCustomer.ValidateCustomer(objCustomer.ThirdPartyID, message) Then
                                MessageBox.Show(message, "Facturacion", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                ClearCustomerBoxes()
                                objCustomer = Nothing
                                Exit Sub
                            End If

                            If Not objCustomer.Enabled Then
                                MessageBox.Show("Cliente no se encuentra habilitado", "Cliente inactivo", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                                ClearCustomerBoxes()
                                objCustomer = Nothing
                                Exit Sub
                            End If

                            'If objCustomer.CreditQuota <= 0 Then
                            '    Dim dlgRes As DialogResult
                            '    dlgRes = MessageBox.Show("El cliente no tiene cupo disponible, Desea continuar", _
                            '            "Cliente Sin Cupo Disponible", _
                            '            MessageBoxButtons.YesNo, _
                            '            MessageBoxIcon.Question)
                            '    If dlgRes = DialogResult.No Then
                            '        ClearCustomerBoxes()
                            '        objCustomer = Nothing
                            '        Exit Sub
                            '    End If
                            'End If

                            If objCustomer.ConditionOfSale <> CONTADO Then

                                CreditAvailableQuota = True
                                If (objCustomer.CreditQuota - objCustomer.CreditAvailableQuota) <= 0 Then
                                    Dim dlgRes As DialogResult
                                    dlgRes = MessageBox.Show("El cliente no tiene cupo disponible, Desea continuar",
                                            "Cliente Sin Cupo Disponible",
                                            MessageBoxButtons.YesNo,
                                            MessageBoxIcon.Question)
                                    CreditAvailableQuota = False
                                    If dlgRes = DialogResult.No Then
                                        ClearCustomerBoxes()
                                        objCustomer = Nothing
                                        Exit Sub
                                    End If
                                Else
                                    If (objCustomer.CreditQuota - objCustomer.CreditAvailableQuota) = 1 Then
                                        MessageBox.Show("El cupo asignado del cliente es de: " & FormatCurrency((Math.Round(objCustomer.CreditQuota, 2)), 2) &
                                                                                        vbCrLf & "El cupo disponible del cliente es de 1 Peso" &
                                                                                        vbCrLf & "Total en Remisiones es de: " & FormatCurrency(objCustomer.TotalReference, 2),
                                                                                        "Cupo Disponible del Cliente",
                                                                                        MessageBoxButtons.OK,
                                                                                        MessageBoxIcon.Information)
                                    Else
                                        MessageBox.Show("El cupo asignado del cliente es de: " & FormatCurrency((Math.Round(objCustomer.CreditQuota, 2)), 2) &
                                                                                        vbCrLf & "El cupo disponible del cliente es de: " & FormatCurrency((Math.Round(objCustomer.CreditQuota - objCustomer.CreditAvailableQuota, 2)), 2) &
                                                                                        vbCrLf & "Total en Remisiones es de: " & FormatCurrency(objCustomer.TotalReference, 2),
                                                                                        "Cupo Disponible del Cliente",
                                                                                        MessageBoxButtons.OK,
                                                                                        MessageBoxIcon.Information)
                                    End If
                                End If
                            End If

                            cmdDownloadPNR.Enabled = True
                            PopulateCustomer()
                        End With
                    Catch ex As Exception
                        Dim exe As New IntegraExceptions.clsException
                        exe.SaveException(ex.Message.ToString, ex.StackTrace.ToString, System.Reflection.MethodInfo.GetCurrentMethod.Name, "", ex.Source.ToString)
                        ClearCustomerBoxes()
                        objCustomer = Nothing
                        ShowCustomerSearchForm()
                    End Try
                End If
            End If

        End Sub

        Private Function ValidarSitktEstaFacturado(ByVal Serie As String, ByVal Ticket As String, ByVal ProductTypeId As Integer, ByVal SupplierId As Integer) As Boolean
            Dim blnResult As Boolean

            Dim oTicket As New clsTicket
            Const NATIONAL As Integer = 1
            Const FACTURADO As Integer = 1
            oTicket.UDLFileName = gstrBackOfficeUDLName
            oTicket.Serie = Trim(Serie)
            oTicket.Number = Trim(Ticket)
            Select Case ProductTypeId
                Case 3
                    oTicket.National = True
                Case 4
                    oTicket.National = False
                Case Else
                    oTicket.National = False
            End Select
            oTicket.StateId = FACTURADO
            oTicket.TravelAgencyBranchID = gintTravelAgencyBranchID
            oTicket.SupplierId = SupplierId
            blnResult = oTicket.ExistInStock

            Return blnResult
        End Function

        Private Sub CreateInvoice()
            Dim Sd As String = String.Empty
            Sd = System.Configuration.ConfigurationManager.AppSettings("SD")
            If (Sd <> "BACT") Then
                Dim NOREFERENCE As Boolean = False
                If ValidateAgentSalesMan() = True Then
                    If verifyMount1() = True Then
                        If Not Bill(NOREFERENCE) Then
                            '' ClearForm()
                            Exit Sub
                        End If
                        FromFile = False
                    Else
                        Exit Sub
                        FromFile = False
                    End If
                Else
                    Exit Sub
                End If
            Else
                MessageBox.Show("Error al generar el documento – Valide su configuración", "Expedientes", MessageBoxButtons.OK)
                RaiseEvent Desechar(Me.tagID)
                Me.Dispose()
            End If
        End Sub

        Private Sub CmdBill_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdBill.Click
            Dim Test As String
            Dim cantidadMaxItemsXFactura As Integer
            cantidadMaxItemsXFactura = Convert.ToInt32(ConfigurationManager.AppSettings("cantidadMaxItemsXFactura"))

            Try
                If dsPNR.Tables("FileDetails").Rows.Count <= cantidadMaxItemsXFactura Then
                    Dim oInvoice As New Billing.clsInvoice
                Else
                    MsgBox("De acuerdo a las últimas regulaciones de la DIAN no se puede generar facturas de mas de " & cantidadMaxItemsXFactura & " Items")
                End If


            Catch ex As Exception

                MessageBox.Show("Imposible generar factura en este momento, no se cuenta con acceso al microservicio para la generacion de CUFE", "Facturacion", MessageBoxButtons.OK)
                Exit Sub

            End Try

            CreateInvoice()




            'Dim Sd As String = String.Empty
            'Sd = System.Configuration.ConfigurationManager.AppSettings("SD")
            'If (Sd <> "BACT") Then
            '    Dim NOREFERENCE As Boolean = False
            '    If ValidateAgentSalesMan() = True Then
            '        If verifyMount1() = True Then
            '            Call Bill(NOREFERENCE)
            '            FromFile = False
            '        Else
            '            Exit Sub
            '            FromFile = False
            '        End If
            '    Else
            '        Exit Sub
            '    End If
            'Elsefqr
            '    MessageBox.Show("Error  al generar el documento – Valide su configuración", "Expedientes", MessageBoxButtons.OK)
            '    Me.Dispose()
            'End If
        End Sub

        Private Function ValidateAgentSalesMan() As Boolean
            If Integra_Base.GlobalVars.MblnisService Then
                Me.cbodestination.SelectedValue = 1
                Me.cboSalesType.SelectedValue = 1
            End If
            If Me.cboSalesMan.SelectedIndex = -1 Then
                MessageBox.Show("Por Favor Seleccione un Vendedor", "Finance", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                ' Return False
                Exit Function
            ElseIf Me.cboAgent.SelectedIndex = -1 Then
                If Integra_Base.GlobalVars.MblnisService Then
                    MessageBox.Show("Por Favor Seleccione un Asesor", "Finance", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    ' Return False
                    Exit Function
                Else
                    MessageBox.Show("Por Favor Seleccione un Tiqueteador", "Finance", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    ' Return False
                    Exit Function
                End If



            ElseIf Me.cbodestination.SelectedIndex = -1 Or Me.cbodestination.SelectedValue = 0 Then
                MessageBox.Show("Por Favor Seleccione un Destino", "Finance", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                'Return False
                Exit Function
            ElseIf Me.cboSalesType.SelectedIndex = -1 Or Me.cboSalesType.SelectedValue = 0 Then
                MessageBox.Show("Por Favor Seleccione un Tipo de Venta", "Finance", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                'Return False
                Exit Function

            ElseIf Me.cboUNegocio.SelectedIndex = -1 Or Me.cboUNegocio.SelectedValue = 0 Then
                MessageBox.Show("Por Favor Seleccione la Unidad de Negocio", "Finance", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                'Return False
                Exit Function

            ElseIf CDec(Me.txtTMR.Text) = 0 Then
                MsgBox("Por favor digite la TRM", MsgBoxStyle.Exclamation, "Error")
                'Return False
                Exit Function
            Else
                Return True
            End If
        End Function

        Private Sub SaveTransaction_log(ByVal Funcionality As String,
                                        ByVal ProcessName As String,
                                        ByVal StoreAssociated As String,
                                        ByVal DateProcess As String,
                                        ByVal TimeStarProcess As String,
                                        ByVal TimeStarStoreAssociated As String,
                                        ByVal TimeEndProcess As String,
                                        ByVal TimeEndStoreAssociated As String,
                                        ByVal UserName As String,
                                        ByVal Error1 As String,
                                        ByVal DocumentNumber As String, ByVal inserta As Boolean)
            oTravelFile.UdlFileName = gstrBackOfficeUDLName
            oTravelFile.SaveTransactionLog(Funcionality, ProcessName, StoreAssociated, DateProcess, TimeStarProcess, TimeStarStoreAssociated, TimeEndProcess, TimeEndStoreAssociated, UserName, Error1, DocumentNumber, inserta)
        End Sub

        Private Function verifyMount() As Boolean
            Dim drDetail As DataRow
            Dim j

            Const FILEDETAILS As Integer = 1
            Const FILETAXES As Integer = 2
            Const PAYMENTS As Integer = 5

            Dim drTaxes() As DataRow
            Dim drPayment() As DataRow
            Dim drFare() As DataRow
            Dim drFareWithTaxes() As DataRow

            Dim TotalImpuestos = 0
            Dim TotalPagos = 0
            Dim Fare = 0
            Dim FareWithTaxes = 0

            'total Impuestos
            For Each drDetail In dsPNR.Tables(FILEDETAILS).Rows
                drTaxes = dsPNR.Tables(FILETAXES).Select("Element=" & drDetail.Item("Element"))
            Next
            For j = 0 To drTaxes.GetLength(0) - 1
                TotalImpuestos = TotalImpuestos + drTaxes(j).Item("Value")
            Next

            'Total Pagos
            For Each drDetail In dsPNR.Tables(FILEDETAILS).Rows
                drPayment = dsPNR.Tables(PAYMENTS).Select("Element=" & drDetail.Item("Element"))
            Next
            For j = 0 To drPayment.GetLength(0) - 1
                TotalPagos = TotalPagos + drPayment(j).Item("Value")
            Next

            'Fare's
            drFare = dsPNR.Tables(FILEDETAILS).Select("Element=" & drDetail.Item("Element"))
            For j = 0 To drFare.GetLength(0) - 1
                Fare = Fare + drFare(j).Item("Fare")
            Next

            'FareWithTaxes
            drFareWithTaxes = dsPNR.Tables(FILEDETAILS).Select("Element=" & drDetail.Item("Element"))
            For j = 0 To drFareWithTaxes.GetLength(0) - 1
                FareWithTaxes = FareWithTaxes + drFareWithTaxes(j).Item("FareWithTaxes")
            Next

            'MsgBox("|" & TotalImpuestos & "|" & TotalPagos & "|" & Fare & "|" & FareWithTaxes & "|")
            Dim Total1 = TotalImpuestos + Fare
            If Total1 <> FareWithTaxes Then
                MsgBox("No coinciden los Totales, verifique el valor de los impuesto y/o producto ")
                Exit Function
            End If
            If Total1 <> TotalPagos Then
                MsgBox("No coinciden los totales de pagos")
                Exit Function
            End If
            Return True
        End Function

        Private Function verifyMount1() As Boolean
            Dim drDetail As DataRow
            Dim j

            Const FILEDETAILS As Integer = 1
            Const FILETAXES As Integer = 2
            Const PAYMENTS As Integer = 5

            Dim drTaxes() As DataRow
            Dim drPayment() As DataRow
            Dim drFare() As DataRow
            Dim drFareWithTaxes() As DataRow

            Dim TotalImpuestos = 0
            Dim TotalPagos = 0
            Dim Fare = 0
            Dim FareWithTaxes = 0
            Dim TotalCreditAgency = 0


            'total Impuestos
            For Each drDetail In dsPNR.Tables(FILEDETAILS).Rows
                TotalImpuestos = 0
                TotalPagos = 0

                drTaxes = dsPNR.Tables(FILETAXES).Select("Element=" & drDetail.Item("Element"))
                drPayment = dsPNR.Tables(PAYMENTS).Select("Element=" & drDetail.Item("Element"))

                For j = 0 To drTaxes.GetLength(0) - 1
                    TotalImpuestos = TotalImpuestos + drTaxes(j).Item("Value")
                Next
                'Total Pagos
                For j = 0 To drPayment.GetLength(0) - 1

                    If drPayment(j).Item("PaymentMethodid") = 1 Then
                        If Not IsDBNull(drPayment(j).Item("CreditCardNumber")) Then
                            If drPayment(j).Item("CreditCardNumber") = "9999999999999999" Then
                                MsgBox("La Forma de Pago TC DUMMY no es valida")
                                Exit Function
                            End If
                        End If

                    End If
                    TotalPagos = TotalPagos + drPayment(j).Item("Value")
                    ' Incluir la validacion del cupo de la agencia
                    If drPayment(j).Item(7) = "Credito Agencia" Then
                        TotalCreditAgency = TotalCreditAgency + drPayment(j).Item("Value")
                    End If
                    'end 
                Next
                ' validate credit cup
                If TotalcreditChecked(dsPNR.Tables(0).Rows(0).Item("CustomerId")) Then
                    If TotalCreditAgency > Totalcredit(dsPNR.Tables(0).Rows(0).Item("CustomerId")) Then
                        MsgBox("El total de pagos con credito agencia supera el cupo dado al cliente.")
                        Return False
                    End If
                End If
                'end validate credit cup
                If drDetail.Item("Fare") + TotalImpuestos <> drDetail.Item("Farewithtaxes") Then
                    MsgBox("No coinciden los Totales, verifique el valor de los impuestos")
                    Return False
                End If

                If drDetail.Item("Farewithtaxes") <> TotalPagos Then
                    MsgBox("No coinciden los pagos. Verifique formas de pago")
                    Return False
                End If

            Next
            Return True

        End Function

        Private Function Totalcredit(ByVal userid As Integer) As Decimal
            Dim odb As New DataBaseCompV2.clsDbOperation
            Dim Cup As Decimal
            Dim dscup As DataSet
            Dim row As DataRow



            odb.UDLFile = System.Environment.SystemDirectory & "/databasesconnections/" & gstrBackOfficeUDLName
            oParams = New Collection
            AddParameter("@CustomerID", userid, DbType.Int64)

            odb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            odb.SPName = "sp_GetCupforCustomer"
            If odb.ExecuteSP(oParams) Then
                dscup = odb.Dataset
                'drrows = dsFormts.Tables(0).Select("ReportName=rptFSubaTCamaraR.rpt")
                For Each row In dscup.Tables(0).Rows
                    Cup = row.Item("cup")

                Next

            End If
            Return Cup
        End Function

        Private Function TotalcreditChecked(ByVal userid As Integer) As Boolean
            Dim odb As New DataBaseCompV2.clsDbOperation
            Dim Check As Boolean
            Dim dscup As DataSet
            Dim row As DataRow



            odb.UDLFile = System.Environment.SystemDirectory & "/databasesconnections/" & gstrBackOfficeUDLName
            oParams = New Collection
            AddParameter("@CustomerID", userid, DbType.Int64)

            odb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            odb.SPName = "sp_GetCupCheckforCustomer"

            If odb.ExecuteSP(oParams) Then
                dscup = odb.Dataset
                'drrows = dsFormts.Tables(0).Select("ReportName=rptFSubaTCamaraR.rpt")
                For Each row In dscup.Tables(0).Rows
                    If Not IsDBNull(row.Item("Check")) Then
                        Check = row.Item("Check")
                    Else
                        Check = False
                    End If

                Next

            End If
            Return Check
        End Function

        Private Function Bill(ByVal reference As Boolean) As Boolean
            Dim blnresult As Boolean
            Dim intTotal As Int64
            Dim i As Integer
            Dim intFareTotal As Int64
            Dim drDetail As DataRow
            Dim bSaveFile As Boolean
            Dim bSaveInvoice As Boolean
            Dim mstrMessage As String
            Dim oInvoice As New Billing.clsInvoice
            Dim datClosingDate As Date
            Dim objDateOfClosing As CountableMovement.clDateOfClosing
            Dim ResFE As String
            oInvoice.UdlFileName = gstrBackOfficeUDLName
            oInvoice.TravelAgencyBranchId = gintTravelAgencyBranchID
            ' manuel
            oInvoice.DecimalPrecision = gintDecimalPrecision

            'CJaramillo 13/02/2019
            Dim electronicBilling As Boolean

            If Integra_Base.GlobalVars.MblnhandledEB Then
                electronicBilling = True
            Else
                electronicBilling = False
            End If

            If (objCustomer.TypeRegId = 0) Then
                MessageBox.Show("El cliente no tiene configurado tipo de régimen.", "Facturación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return False
            End If
            If electronicBilling Then

                ResFE = oInvoice.LoadResFE()


                If ResFE.Length < 1 Then
                    MessageBox.Show("No existe una Resolución de Factura Electrónica vigente.  Por favor valide la configuración.", "Facturación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return False
                End If
            End If
            'ResFE = oInvoice.LoadResFE()

            'If ResFE.Length < 1 Then
            '    MessageBox.Show("No existe una Resolución de Factura Electrónica vigente.  Por favor valide la configuración.", "Facturación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            '    Return False
            'End If

            'jfh
            'se valida que si es remision entonces no realice la validacion de la fecha de cierre de facturacion

            '2009-11-19
            If Not reference Then
                datClosingDate = oInvoice.LoadClosingDate
                'se implemento la validacion que si la fecha de facturacion es mayor a la fecha del sistema, no deja facturar
                Dim fechaNow As DateTime
                fechaNow = DateTime.ParseExact(DateTime.Now.ToString("dd/MM/yyyy"), "dd/MM/yyyy", Nothing)
                Dim fechaDataPicker As DateTime
                fechaDataPicker = DateTime.ParseExact(dtpInvoiceDate.Value.ToString("dd/MM/yyyy"), "dd/MM/yyyy", Nothing)
                If DateDiff(DateInterval.Day, datClosingDate, fechaDataPicker) <= 0 Then
                    MessageBox.Show("Fecha de Factura menor a la fecha de Cierre de Facturacion", "Facturacion", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return False
                End If
                If DateDiff(DateInterval.Day, fechaNow, dtpInvoiceDate.Value) > 0 And Not bElaboraFacturaFechaFutura Then
                    MessageBox.Show("Fecha de Factura mayor a la fecha actual", "Facturacion", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return False
                End If
            End If

            objDateOfClosing = New CountableMovement.clDateOfClosing
            objDateOfClosing.udlFile = gstrBackOfficeUDLName
            objDateOfClosing.CompanyID = gintCompanyID

            Try
                objDateOfClosing.Load()
                datClosingDate = New Date(objDateOfClosing.Year, objDateOfClosing.Month, objDateOfClosing.Day)
                If DateDiff(DateInterval.Day, datClosingDate, dtpInvoiceDate.Value) <= 0 Then
                    MessageBox.Show("Fecha de Factura menor a la fecha de Cierre Contable", "Facturacion", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return False
                End If
            Catch ex As Exception
                Dim exe As New IntegraExceptions.clsException
                exe.SaveException(ex.Message.ToString, ex.StackTrace.ToString, System.Reflection.MethodInfo.GetCurrentMethod.Name, "", ex.Source.ToString)

                MessageBox.Show("Imposible traer fecha de Cierre", "Facturacion", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return False
            End Try


            objDateOfClosing = Nothing
            '''''

            If Val(txtTotal.Text) < 0 Then '' Se valida que no gragen facturas Negativas. Ing. Elkin Ramirez
                MessageBox.Show("No se puede almacenar una factura con Valor Negativo", "Facturacion", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return False
            End If

            If dsPNR.Tables("FileDetails").Rows.Count = 0 Then
                MessageBox.Show("No se encontraron detalles para Facturar", "Facturacion", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return False
            End If

            'Inicio Validación Mensaje Cupo de Credito
            If Not reference Then
                Dim montoCredito As Decimal = 0

                For j1 As Integer = 0 To dsPNR.Tables("Payments").Rows.Count - 1
                    If dsPNR.Tables("Payments").Rows(j1).RowState <> DataRowState.Deleted Then
                        If dsPNR.Tables("Payments").Rows(j1).Item("PaymentMethodId") = 4 Then
                            montoCredito += dsPNR.Tables("Payments").Rows(j1).Item("Value")
                        End If
                    End If
                Next

                Dim montoMonedaFinal As Decimal

                If montoCredito > 0 Then
                    If cboCoin.Text = "USD" Then
                        montoMonedaFinal = montoCredito * CDec(txtTMR.Text)
                    Else
                        montoMonedaFinal = montoCredito
                    End If
                    'If montoCredito > Val(objCustomer.CreditQuota - objCustomer.CreditAvailableQuota) Then
                    If montoMonedaFinal > Val(objCustomer.CreditQuota - objCustomer.CreditAvailableQuota) Then
                        MessageBox.Show("El monto de la factura por credito agencia es mayor al cupo disponible del cliente", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Return False
                    End If
                Else
                    MessageBox.Show("La forma de pago de los items a facturar no afectan el cupo del crédito", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
            End If
            'Fin Validación Mensaje Cupo de Credito

            bSaveFile = True
            For Each drDetail In dsPNR.Tables("FileDetails").Rows
                If bLoadCCenter Then
                    If drDetail.Item("CostCenterDesc") = "-" Then
                        bSaveFile = False
                        mstrMessage = "Debe asignar el centro de Costo"
                    End If
                End If
                If bLoadEmployeeId Then
                    If drDetail.Item("EmployeeIdDesc") = "-" Then
                        bSaveFile = False
                        mstrMessage = "Debe asignar el Id del Empleado"
                    End If
                End If

                If (drDetail.Item("ProductId") = 3) Or (drDetail.Item("ProductId") = 4) Then
                    If bLoadReasonCode Then
                        If drDetail.Item("ReasonCodeDesc") = "-" Then
                            bSaveFile = False
                            mstrMessage = "Debe asignar el Reason Code"
                        End If
                    End If
                End If
            Next

            If txtServiceOrder.Enabled Then
                If Len(txtServiceOrder.Text) = 0 Then
                    bSaveFile = False
                    mstrMessage = "Debe digitar orden de servicio"
                End If

                If verifyServiceOrderExists() Then
                    MessageBox.Show("Orden de servicio existente.", "Error de Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return False
                End If
            End If

            'Valido que todos los tkts esten en el Stock

            If Not ValidateStockTikets() Then Exit Function

            'Valido que el numero de factura a generar no este ya en las ventas
            'En caso que devuelvan el consecutivo
            Const FACTURA As Integer = 1
            Const FACTURACONTINGENCIA As Integer = 82

            If gMPhase = 1 Then
                Me.NumeracionManual(FACTURA)
                gMContingency = 0
            Else
                Select Case EstaEnContingencia()
                    Case TipoContingenciaEnum.Parametro
                        Me.NumeracionManual(FACTURACONTINGENCIA)
                        gMContingency = CInt(TipoContingenciaEnum.Parametro)
                        MsgBox("El sistema Finance se encuentra en Contingencia", MsgBoxStyle.OkOnly, "Facturación")
                    Case TipoContingenciaEnum.Dian
                        Me.NumeracionManual(FACTURA)
                        gMContingency = CInt(TipoContingenciaEnum.Dian)
                        MsgBox("La DIAN se encuentra en Contingencia", MsgBoxStyle.OkOnly, "Facturación")
                    Case TipoContingenciaEnum.Ebill
                        Me.NumeracionManual(FACTURACONTINGENCIA)
                        gMContingency = CInt(TipoContingenciaEnum.Ebill)
                        MsgBox("El proveedor de Facturación Electrónica se encuentra en Contingencia", MsgBoxStyle.OkOnly, "Facturación")
                    Case TipoContingenciaEnum.Both
                        Me.NumeracionManual(FACTURACONTINGENCIA)
                        gMContingency = CInt(TipoContingenciaEnum.Both)
                        MsgBox("Tanto el proveedor de Facturación Electrónica como la DIAN se encuentran en Contingencia", MsgBoxStyle.OkOnly, "Facturación")
                    Case TipoContingenciaEnum.Neither
                        gMContingency = CInt(TipoContingenciaEnum.Neither)
                End Select
                If gMContingency = 2 Or gMContingency = 3 Or gMContingency = 4 Then
                    ResFE = oInvoice.LoadResFEContingency()
                    If ResFE.Length < 1 Then
                        MessageBox.Show("No existe una Resolución de Factura Electrónica en Contigencia vigente.  Por favor valide la configuración.", "Facturación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Return False
                    End If
                End If


            End If



            If Me.Manual = 0 Then
                If Not ValidateInvoiceNumber() Then
                    MessageBox.Show("Numero de factura a generar ya existe" & vbNewLine & "Verifique consecutivo de documento", "Facturacion", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return False
                End If

                If electronicBilling Then
                    Dim Val As Integer
                    Val = ValidateResFEInvoiceNumber()

                    If gMContingency = 2 Or gMContingency = 3 Or gMContingency = 4 Then
                        Val = ValidateResFEInvoiceNumberContigency()
                        If Val = 1 Then

                            MessageBox.Show("El prefijo y rango de facturacion configurados en la Resolución de Factura Electrónica por Contigencia no coincide con los asignados en Administrador - Consecutivos", "Facturación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                            Return False
                        End If

                        If Val = 3 Then

                            MessageBox.Show("Prefijo: El prefijo de facturacion configurado en la Resolución de Factura Electrónica por Contingencia no coincide con el asignado en Administrador - Consecutivos", "Facturación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                            Return False
                        End If

                        If Val = 2 Then

                            MessageBox.Show("Numero: El rango de facturacion configurado en la Resolución de Factura Electrónica por Contigencia no coincide con el asignado en Administrador - Consecutivos", "Facturación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                            Return False
                        End If
                    End If

                    If Val = 1 Then

                        MessageBox.Show("El prefijo y rango de facturacion configurados en la Resolución de Factura Electrónica por Contingencia no coincide con los asignados en Administrador - Consecutivos", "Facturación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Return False
                    End If

                    If Val = 3 Then

                        MessageBox.Show("Prefijo: El prefijo de facturacion configurado en la Resolución de Factura Electrónica no coincide con el asignado en Administrador - Consecutivos", "Facturación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Return False
                    End If

                    If Val = 2 Then

                        MessageBox.Show("Numero: El rango de facturacion configurado en la Resolución de Factura Electrónica no coincide con el asignado en Administrador - Consecutivos", "Facturación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Return False
                    End If
                    If Val = 4 AndAlso gMPhase = 2 Then
                        MessageBox.Show("Resolución de contingencia no creada ", "Facturación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Return False
                    End If
                End If

                'Dim Val As Integer
                'Val = ValidateResFEInvoiceNumber()

                'If Val = 1 Then

                '    MessageBox.Show("El prefijo y rango de facturacion configurados en la Resolución de Factura Electrónica no coincide con los asignados en Administrador - Consecutivos", "Facturación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                '    Return False
                'End If

                'If Val = 3 Then

                '    MessageBox.Show("Prefijo: El prefijo de facturacion configurado en la Resolución de Factura Electrónica no coincide con el asignado en Administrador - Consecutivos", "Facturación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                '    Return False
                'End If

                'If Val = 2 Then

                '    MessageBox.Show("Numero: El rango de facturacion configurado en la Resolución de Factura Electrónica no coincide con el asignado en Administrador - Consecutivos", "Facturación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                '    Return False
                'End If




            End If

            If dsPNR Is Nothing Then
                MessageBox.Show("No se encontraron Items para Facturar ", "Facturacion", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                bSaveInvoice = False
                blnresult = False
            Else
                If Not reference Then
                    If Not ValidateDeposits() Then
                        Dim result As Windows.Forms.DialogResult
                        result = MessageBox.Show("Desea continuar el Proceso de generacion de factura", "Facturacion", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                        If result = DialogResult.No Then
                            Exit Function
                            bSaveFile = False
                        End If
                    End If
                End If


                If bSaveFile Then
                    ReDim File(FileIdIndex)
                    oTravelFile.Customer = objCustomer
                    oTravelFile.UdlFileName = gstrBackOfficeUDLName

                    ' PERU. 
                    'Elizabeth Gonzalez Adicion de valores en la tabla File
                    'If (dsPNR.Tables("File").Rows(0).Item("SalesTypeId") = 0) Then
                    dsPNR.Tables("File").Rows(0).Item("CoinIATACode") = cboCoin.SelectedItem
                    dsPNR.Tables("File").Rows(0).Item("Observation") = txtObservations.Text
                    dsPNR.Tables("File").Rows(0).Item("EmpAgentId") = cboAgent.SelectedValue
                    dsPNR.Tables("File").Rows(0).Item("EmpSalesmanId") = cboSalesMan.SelectedValue
                    dsPNR.Tables("File").Rows(0).Item("SalesTypeId") = cboSalesType.SelectedValue
                    dsPNR.Tables("File").Rows(0).Item("DestinationID") = cbodestination.SelectedValue
                    dsPNR.Tables("File").Rows(0).Item("ConditionOfSale") = cboConditionOfSale.Text
                    'End If
                    'fin Adicion 

                    If txtServiceOrder.Enabled = True Then
                        dsPNR.Tables("File").Rows(0).Item("ServiceOrder") = txtServiceOrder.Text
                    End If

                    For cont As Integer = 0 To dsPNR.Tables("FileDetails").Rows.Count - 1
                        dsPNR.Tables("FileDetails").Rows(cont).Item("DestinationID") = cbodestination.SelectedValue
                        dsPNR.Tables("FileDetails").Rows(cont).Item("TMR") = CDec(Me.txtTMR.Text)
                    Next

                    dsPNR.Tables("FileDetails").Rows(0).Item("DestinationID") = cbodestination.SelectedValue

                    'dsPNR.AcceptChanges()

                    oTravelFile.FileStructure = dsPNR
                    Dim strHoraInicio As String = DateAndTime.Now.TimeOfDay.ToString
                    mFacturaaTrazar = "Factura_" & Me.mFechaActual & "_" & strHoraInicio
                    If gintActiveFuncionalityLog = 1 Then
                        strHoraInicio = DateAndTime.Now.TimeOfDay.ToString
                        Me.SaveTransaction_log(mFacturaaTrazar, "Guardar", "CmdBill_Click", Me.mFechaActual, strHoraInicio, "0", "0", "0", gstrUsuario, "", "", True)
                    End If

                    If File(FileIdIndex).State = FileState.InMemory Then
                        If oTravelFile.Save(gstrUsuario) Then
                            If oTravelFile.CoinIATACode Is Nothing Then
                                oTravelFile.CoinIATACode = cboCoin.Text
                            Else
                                cboCoin.Text = oTravelFile.CoinIATACode
                            End If
                            File(FileIdIndex).State = FileState.Saved
                            File(FileIdIndex).Id = oTravelFile.Id
                            File(FileIdIndex).BillComplete = Me.BillComplete
                            FileIdIndex += 1

                            SaveInvoice(reference)

                            FileIdIndex = 0
                            blnresult = True
                        Else
                            blnresult = False
                            MessageBox.Show("No se puede Almacenar la Factura ó Remision" & vbNewLine & oTravelFile.ErrorDescription, "Facturacion", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        End If
                    End If
                Else
                    blnresult = False
                    MessageBox.Show("No se puede Almacenar la Factura ó Remision" & vbNewLine & mstrMessage, "Facturacion", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
            End If
            Return blnresult

        End Function

        Private Function SaveInvoice(ByVal SaveReference As Boolean)
            Dim dr() As DataRow
            Dim decTotal As Decimal
            Dim decFareTotal As Decimal
            Dim oInvoice As New Billing.clsInvoice
            Dim Result As Windows.Forms.DialogResult
            Const CustomertYPE As Integer = 1
            Dim i As Integer
            Dim intEsta As Integer
            dr = dsPNR.Tables("FileDetails").Select("Facturar=" & True)

            Dim electronicBilling As Boolean = True
            'CJaramillo 13/02/2019 Se valida si la factura elecctronica se encuentra habilitada
            If Integra_Base.GlobalVars.MblnhandledEB Then
                electronicBilling = True
            Else
                electronicBilling = False

            End If

            If dr.GetLength(0) > 0 Then
                For i = 0 To dr.GetLength(0) - 1
                    decTotal = decTotal + Val(dr(i).Item("FareWithTaxes"))
                    decFareTotal = decFareTotal + Val(dr(i).Item("Fare"))
                    ReDim Preserve Details(FDetailIndex)
                    Details(FDetailIndex) = dr(i).Item("id")
                    FDetailIndex += 1
                Next

                FDetailIndex = 0
                oInvoice.BUID = Me.cboUNegocio.SelectedValue
                oInvoice.FileID = File(0).Id    ' Cambiar Propiedad a arreglo
                oInvoice.ThirdParyId = objCustomer.ThirdParty.ID
                oInvoice.ThirdParyTypeId = CustomertYPE
                oInvoice.TotalValue = decTotal
                oInvoice.File = File(0)
                oInvoice.AppliedDeposits = dtDepositsApplied
                oInvoice.ServiceOrder = txtServiceOrder.Text
                oInvoice.CoinIATACode = cboCoin.Text
                oInvoice.FileDetails = Details
                oInvoice.CustomerId = CInt(txtCustomer.Tag)
                oInvoice.AgentID = cboAgent.SelectedValue
                oInvoice.SalesManID = cboSalesMan.SelectedValue
                oInvoice.Observations = txtObservations.Text
                oInvoice.ExpirationDate = dtpInvoiceExpiration.Value
                oInvoice.InvoiceDate = dtpInvoiceDate.Value
                oInvoice.SalesTypeId = cboSalesType.SelectedValue
                oInvoice.Number = 0
                oInvoice.StateID = 1
                oInvoice.TravelAgencyBranchId = gintTravelAgencyBranchID
                oInvoice.UdlFileName = gstrBackOfficeUDLName
                MontoLetras = ValorLetras(decTotal, cboCoin.Text)

                If gMContingency = 2 Or gMContingency = 3 Or gMContingency = 4 Then
                    oInvoice.AccountDocumentId = 82
                Else
                    oInvoice.AccountDocumentId = 1
                End If
                oInvoice.ContingencyValue = gMContingency

                Try

                    If SaveReference Then

                        ' add manuel, pedimos el numero de la Remision
                        Me.NumeracionManual(9)
                        oInvoice.Manual = Me.Manual

                        Dim strNumeroRemi As String = "               "

                        If Me.Manual = 1 Then

                            Dim message, title, defaultValue As String
                            message = "Entre el número de la Remision"
                            title = "Número"
                            defaultValue = ""
                            strNumeroRemi = InputBox(message, title, defaultValue)

                            If Len(strNumeroRemi) = 0 Then
                                MsgBox("Debe digitar el número de la Remision")
                                Exit Function
                            Else

                                Dim objDatabase As New DataBaseCompV2.clsDbOperation
                                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                                objDatabase.SPName = "sp_getNumero"
                                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
                                objParameters = New Collection

                                AddParameter("@intTravelAgencyBranchID", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)
                                AddParameter("@strNumero", DbType.String, strNumeroRemi, ParameterDirection.Input)
                                AddParameter("@intDocumento", DbType.Int32, 9, ParameterDirection.Input)
                                AddParameter("@blbEncontro", DbType.Byte, 0, ParameterDirection.InputOutput)


                                If objDatabase.ExecuteSP(objParameters) Then
                                    intEsta = objParameters.Item(4).value()
                                    If intEsta = 1 Then
                                        MsgBox("El número ya existe", MsgBoxStyle.Exclamation, "Facturación")
                                        Exit Function
                                    End If
                                End If
                            End If

                        End If

                        oInvoice.Number = strNumeroRemi
                        ''''''''''''''  
                        '  fin add manuel

                        If oInvoice.SaveReference(gstrUsuario) Then
                            MessageBox.Show("Remision Almacenada" & vbNewLine & "Número de Remision: " & oInvoice.Number, "Remision", MessageBoxButtons.OK, MessageBoxIcon.Information)
                            Result = MessageBox.Show("Desea Imprimir la remision", "Remision", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                            If Result = DialogResult.Yes Then
                                PrintReference(oInvoice.Id, MontoLetras)
                            End If

                            ClearForm()
                            Details = Nothing

                        Else
                            MessageBox.Show("Imposible grabar remision")
                        End If
                    Else

                        '''''''''''''''   
                        ' add manuel, pedimos el numero de la factura
                        Me.NumeracionManual(1)
                        oInvoice.Manual = Me.Manual

                        Dim strNumero As String = "               "

                        If Me.Manual = 1 Then

                            Dim message, title, defaultValue As String
                            message = "Ingrese el número de la Factura"
                            title = "Número"
                            defaultValue = ""
                            strNumero = InputBox(message, title, defaultValue)

                            If Len(strNumero) = 0 Then
                                MsgBox("Debe digitar el número de la Factura")
                                Exit Function
                            Else

                                Dim objDatabase As New DataBaseCompV2.clsDbOperation
                                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                                objDatabase.SPName = "sp_getNumero"
                                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
                                objParameters = New Collection

                                AddParameter("@intTravelAgencyBranchID", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)
                                AddParameter("@strNumero", DbType.String, strNumero, ParameterDirection.Input)
                                AddParameter("@intDocumento", DbType.Int32, 1, ParameterDirection.Input)
                                AddParameter("@blbEncontro", DbType.Byte, 0, ParameterDirection.InputOutput)


                                If objDatabase.ExecuteSP(objParameters) Then
                                    intEsta = objParameters.Item(4).value()
                                    If intEsta = 1 Then
                                        MsgBox("El número ya existe", MsgBoxStyle.Exclamation, "Facturación")
                                        Exit Function
                                    End If
                                End If
                                objDatabase = Nothing

                            End If

                            If electronicBilling Then
                                Dim objDatabase_ As New DataBaseCompV2.clsDbOperation
                                objDatabase_.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                                objDatabase_.SPName = "FE_VerifyResFEInvoiceManual"
                                objDatabase_.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
                                objParameters = New Collection

                                AddParameter("@intTravelAgencyBranchID", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)
                                AddParameter("@InvoiceNumber", DbType.String, strNumero, ParameterDirection.Input)
                                AddParameter("@blbEncontro", DbType.Int16, 0, ParameterDirection.InputOutput)

                                Dim validacion As Integer
                                If objDatabase_.ExecuteSP(objParameters) Then

                                    validacion = objParameters.Item(3).value()
                                    If validacion = 1 Then

                                        MessageBox.Show("El prefijo y rango de facturacion configurados en la Resolución de Factura Electrónica no coincide con los asignados en Administrador - Consecutivos", "Facturación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                        Exit Function
                                    End If

                                    If validacion = 3 Then

                                        MessageBox.Show("Prefijo: El prefijo de facturacion configurado en la Resolución de Factura Electrónica no coincide con el asignado en Administrador - Consecutivos", "Facturación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                        Exit Function
                                    End If

                                    If validacion = 3 Then

                                        MessageBox.Show("Numero: El rango de facturacion configurado en la Resolución de Factura Electrónica no coincide con el asignado en Administrador - Consecutivos", "Facturación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                        Exit Function
                                    End If
                                End If
                                objDatabase_ = Nothing

                            End If

                            'Dim objDatabase_ As New DataBaseCompV2.clsDbOperation
                            'objDatabase_.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                            'objDatabase_.SPName = "FE_VerifyResFEInvoiceManual"
                            'objDatabase_.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
                            'objParameters = New Collection

                            'AddParameter("@intTravelAgencyBranchID", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)
                            'AddParameter("@InvoiceNumber", DbType.String, strNumero, ParameterDirection.Input)
                            'AddParameter("@blbEncontro", DbType.Int16, 0, ParameterDirection.InputOutput)

                            'Dim validacion As Integer
                            'If objDatabase_.ExecuteSP(objParameters) Then

                            '    validacion = objParameters.Item(3).value()
                            '    If validacion = 1 Then

                            '        MessageBox.Show("El prefijo y rango de facturacion configurados en la Resolución de Factura Electrónica no coincide con los asignados en Administrador - Consecutivos", "Facturación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                            '        Exit Function
                            '    End If

                            '    If validacion = 3 Then

                            '        MessageBox.Show("Prefijo: El prefijo de facturacion configurado en la Resolución de Factura Electrónica no coincide con el asignado en Administrador - Consecutivos", "Facturación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                            '        Exit Function
                            '    End If

                            '    If validacion = 3 Then

                            '        MessageBox.Show("Numero: El rango de facturacion configurado en la Resolución de Factura Electrónica no coincide con el asignado en Administrador - Consecutivos", "Facturación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                            '        Exit Function
                            '    End If
                            'End If
                            'objDatabase_ = Nothing



                        End If
                        If (ConfigurationManager.AppSettings.AllKeys.Contains("alkosto")) Then
                            If ConfigurationManager.AppSettings("alkosto").ToString().Equals("1") Then
                                If gMPhase = 2 Then
                                    MessageBox.Show("Se tiene configurado la Fase 2 para facturación electrónica.", "Facturacion", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                ElseIf gMPhase = 1 Then
                                    MessageBox.Show("Se tiene configurado la Fase 1 para facturación electrónica.", "Facturacion", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                End If
                            End If
                        End If



                        oInvoice.Number = strNumero
                        ''''''''''''''  
                        '  fin add manuel
                        oInvoice.ActiveFuncionalityLog = gintActiveFuncionalityLog
                        oInvoice.FacturaaTrazar = Me.mFacturaaTrazar
                        oInvoice.FechaActual = Me.mFechaActual
                        oInvoice.Phase = gMPhase
                        If oInvoice.Save(gstrUsuario) Then
                            strNumeroFacturaGenerada = oInvoice.Number
                            If gintActiveFuncionalityLog = 1 Then
                                Dim strHoraInicio = DateAndTime.Now.TimeOfDay.ToString
                                Me.SaveTransaction_log(strNumeroFacturaGenerada, "Guardar", "CmdBill_Click", Me.mFechaActual, "0", "0", strHoraInicio, "0", gstrUsuario, "", mFacturaaTrazar, False)
                            End If


                            Dim frmFacGenerada As New frmFacturaGenerada
                            frmFacGenerada.FacturaGenerada = "Factura almacenada" & vbNewLine & "Numero de Factura: " & strNumeroFacturaGenerada
                            frmFacGenerada.StartPosition = FormStartPosition.CenterParent
                            frmFacGenerada.ShowDialog()

                            'MessageBox.Show("Factura almacenada" & vbNewLine & "Numero de Factura: " & strNumeroFacturaGenerada, "Factura", MessageBoxButtons.OK, MessageBoxIcon.Information)

                            ' estacion que guardo la factura
                            Try

                                'Dim oEstacion As New FileDian.clsDian
                                'oEstacion.Codigo = oInvoice.Id
                                'oEstacion.Company = 1
                                'oEstacion.Valor1 = SystemInformation.ComputerName
                                'oEstacion.EstacionSave()

                                Dim objDatabase77 As New DataBaseCompV2.clsDbOperation

                                objDatabase77.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                                objDatabase77.SPName = "sp_EstacionSave"
                                objDatabase77.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
                                objParameters = New Collection

                                AddParameter("@intId", DbType.Int32, oInvoice.Id, ParameterDirection.Input)
                                AddParameter("@intAccountingDocumentId", DbType.Int32, 1, ParameterDirection.Input)
                                AddParameter("@strEstacion", DbType.String, SystemInformation.ComputerName, ParameterDirection.Input)

                                If objDatabase77.ExecuteSP(objParameters) Then
                                Else
                                End If
                                objDatabase77 = Nothing

                            Catch ex As Exception
                            End Try

                            ClearForm()
                            Details = Nothing


                            '''''''''''''''''''''

                            '  Dim wsIntegration As WebServiceSupplierEB.ClientWS

                            '  wsIntegration.

                            'Dim Prefix As String
                            'Prefix = setPrefix(gintTravelAgencyBranchID, gMContingency)
                            ''CJaramillo [EB] - Se modifica para que siempre ingresen siempre a la impresion de la factura
                            ''Result = MessageBox.Show("Desea Imprimir la Factura?", "Ventas", MessageBoxButtons.YesNo)
                            ''Result = MessageBox.Show("Se realizara la impresión de la factura", "Ventas", MessageBoxButtons.OK)
                            ''If Result = DialogResult.OK Then
                            'Dim ofrmPrintInvoice As frmPrintInvoiceRange

                            'Me.Numero = oInvoice.Number
                            ''PrintInvoice(oInvoice.Id, MontoLetras)
                            ''<--Mario-->
                            'ofrmPrintInvoice = New frmPrintInvoiceRange
                            'ofrmPrintInvoice.EjecutarAutomatico = True
                            'ofrmPrintInvoice.StartPosition = FormStartPosition.CenterParent
                            'Dim numeroFactura As String = oInvoice.Number
                            'If Not String.IsNullOrEmpty(Prefix) Then
                            '    Dim numeroultimo As String '= "FE4838"

                            '    numeroultimo = numeroFactura.Substring(Prefix.Length, numeroFactura.Length - Prefix.Length)
                            '    numeroFactura = numeroFactura.Substring(Prefix.Length, numeroFactura.Length - Prefix.Length)
                            'End If

                            'With ofrmPrintInvoice
                            '    '.InitialNumber = Replace(oInvoice.Number, Prefix, "")
                            '    .InitialNumber = numeroFactura
                            '    .txtFromNumber.ReadOnly = True
                            '    '.EndNumber = Replace(oInvoice.Number, Prefix, "")
                            '    .EndNumber = numeroFactura
                            '    .txttoNumber.ReadOnly = True
                            '    .Prefix = Prefix
                            '    'CJaramillo [EB] Se establece que la impresion sea obligatoria
                            '    .EnableCancel = False
                            'End With


                            'ofrmPrintInvoice.Refresh()
                            'ofrmPrintInvoice.ShowDialog()

                            'If ofrmPrintInvoice.Ok Then
                            '    'epiraneque Control de impresión factura original o copia

                            '    Dim exe As New IntegraExceptions.clsException
                            '    exe.SaveException(ofrmPrintInvoice.InitialNumber + " " + ofrmPrintInvoice.EndNumber + "" + ofrmPrintInvoice.Prefix, "frmInvoice", System.Reflection.MethodInfo.GetCurrentMethod.Name, "paso0", "frmInvoice")


                            '    If PrintInvoice(ofrmPrintInvoice.InitialNumber, ofrmPrintInvoice.EndNumber,
                            '       ofrmPrintInvoice.Report, ofrmPrintInvoice.cboInvoiceFormat.SelectedValue,
                            '    ofrmPrintInvoice.strSp, gintTravelAgencyBranchID, True, ofrmPrintInvoice.Prefix, True) Then

                            '        oInvoice.generateGraphicRepresentation(8, GetPDFFile(), gMContingency, strNombrePDF)

                            '    End If




                            'End If
                        Else
                            MessageBox.Show("Imposible Grabar Factura")
                        End If
                    End If



                Catch ex As Exception
                    MessageBox.Show(ex.Message, "Facturacion", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End Try
            Else
                MessageBox.Show("No se encontraron Items para Facturar ", "Facturacion", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If


        End Function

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


        Private Function ValidateCustomerInvoice() As Boolean
            Dim oinv As New Billing.clsInvoice
            oinv.UdlFileName = gstrBackOfficeUDLName
            If Not oinv.ValidateCustomerInvoice(objCustomer.ThirdPartyID) Then
                Return False
            Else
                Return True
            End If

            Return True
        End Function

        Private Function ValidateResFEInvoiceNumber() As Integer
            Dim oinv As New Billing.clsInvoice
            oinv.TravelAgencyBranchId = gintTravelAgencyBranchID
            oinv.UdlFileName = gstrBackOfficeUDLName
            Return oinv.ResFEInvoiceNumber

        End Function

        Private Function ValidateResFEInvoiceNumberContigency() As Integer
            Dim oinv As New Billing.clsInvoice
            oinv.TravelAgencyBranchId = gintTravelAgencyBranchID
            oinv.UdlFileName = gstrBackOfficeUDLName
            Return oinv.ResFEInvoiceNumberContigency

        End Function

        Private Function ValidateInvoiceNumber() As Boolean
            Dim oinv As New Billing.clsInvoice
            Dim AccountingDocID As Integer
            oinv.TravelAgencyBranchId = gintTravelAgencyBranchID
            oinv.UdlFileName = gstrBackOfficeUDLName

            If gMContingency = 2 Or gMContingency = 3 Or gMContingency = 4 Then
                AccountingDocID = 82
            Else
                AccountingDocID = 1
            End If
            If Not oinv.DuplicateInvoiceNumber(AccountingDocID) Then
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

        Private Function IsTicketInStock(ByVal SERIE As String,
                                         ByVal NUMERO As String,
                                         ByVal Supplier As Integer,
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

        Private Function IsTicketInStock(ByVal SERIE As String, ByVal NUMERO As String,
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

        Private Function ValidateDeposits() As Boolean
            Dim result As Windows.Forms.DialogResult
            Dim ofrmDeposits As frmBillDeposits
            Dim decTotalCashPayments As Decimal
            Dim dr As DataRow
            Const DepositToCustomer = 237
            Const CASH As Integer = 2
            Dim DocumentNumber As Array
            Dim DataCoin As New DataView(dsPaymentMethods.Tables(2), "COINIATACode='" & Me.cboCoin.Text & "'", dsPaymentMethods.Tables(2).Columns(2).ToString, DataViewRowState.CurrentRows)

            ' If dsPaymentMethods.Tables(2).Rows.Count > 0 And SaveReference = False Then
            If DataCoin.Count > 0 And SaveReference = False Then
                Dim oItem As Object
                Dim blnDeposits As Boolean

                For Each oItem In gcolPermission
                    If oItem.code = DepositToCustomer Then
                        blnDeposits = True
                    End If
                Next

                If blnDeposits = True Then

                    result = MessageBox.Show("El cliente posee depositos, desea aplicarlos a la factura Actual?", "Depositos", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

                    If (result = DialogResult.Yes) Then
                        'Se valida que los paramentros de recibos automaticos si estan activos, para no enviar los pagos que se hacen por tarjeta de credito
                        Dim rcAut3On = False
                        Dim objBranchParameter As New appAgyBranchParameter.AppAgyBranchParameter
                        objBranchParameter.ParameterId = 3
                        objBranchParameter.TravelAgencyBranchId = gintTravelAgencyBranchID
                        objBranchParameter.UdlFileName = gstrBackOfficeUDLName
                        objBranchParameter.GetParameterValue()
                        If objBranchParameter.booleanValue Then
                            rcAut3On = True
                        End If
                        'Parametro recibo caja solo TA
                        Dim rcAut16On = False
                        objBranchParameter.ParameterId = 16
                        objBranchParameter.GetParameterValue()
                        If objBranchParameter.booleanValue Then
                            rcAut16On = True
                        End If

                        If rcAut3On = False And rcAut16On = False Then
                            For Each dr In dsPNR.Tables("Payments").Rows
                                If dr.RowState <> DataRowState.Deleted Then
                                    decTotalCashPayments = decTotalCashPayments + dr.Item("Value")
                                End If
                            Next
                        End If
                        If rcAut3On Then
                            MessageBox.Show("Debido a que los recibos automaticos estan activos no se tendra en cuenta el valor de los tipos de pago en tarjeta de credito.", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                            For Each dr In dsPNR.Tables("Payments").Rows
                                If dr.RowState <> DataRowState.Deleted And dr("PaymentMethodId") <> "1" Then
                                    decTotalCashPayments = decTotalCashPayments + dr.Item("Value")
                                End If
                            Next
                        End If

                        If rcAut16On Then
                            MessageBox.Show("Debido a que los recibos automaticos para la tarifa administrativa estan activos no se tendra en cuenta el valor de los tipos de pago en tarjeta de credito.", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                            ' Saca el valor de la factura descontando los pagos con TC 
                            Dim PagosTC As Decimal = 0

                            If Not dsPNR.Relations.Contains("Payment") Then
                                Dim FK_FileDetail_Payments As New DataRelation("Payment", dsPNR.Tables("FileDetails").Columns("Id"), dsPNR.Tables("Payments").Columns("FileDetailId"))
                                dsPNR.Relations.Add(FK_FileDetail_Payments)
                            End If

                            For Each dr In dsPNR.Tables("FileDetails").Rows
                                'If (CInt(dr("ProductId")) = 5) Then

                                Dim objDatabase As New DataBaseCompV2.clsDbOperation
                                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                                objDatabase.SPName = "sp_GetSubProductByProduct"
                                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
                                objParameters = New Collection

                                AddParameter("@intProductID", DbType.Int32, CInt(dr("ProductId")), ParameterDirection.Input)

                                Dim typeSubProduct As String = ""
                                If objDatabase.ExecuteSP(objParameters) Then
                                    typeSubProduct = objDatabase.Dataset.Tables(0).Rows(0)("SubProductTypeID")
                                End If

                                If (typeSubProduct = "24") Then
                                    Dim RowsPaymets() As DataRow = dr.GetChildRows("Payment")
                                    Dim RowPayment As DataRow
                                    For Each RowPayment In RowsPaymets
                                        If dr.RowState <> DataRowState.Deleted And (CInt(RowPayment("PaymentMethodId"))) = 1 Then
                                            PagosTC += CDbl(RowPayment("Value"))
                                        End If
                                    Next
                                    'End If
                                End If
                            Next

                            For Each dr In dsPNR.Tables("Payments").Rows
                                If dr.RowState <> DataRowState.Deleted Then
                                    decTotalCashPayments = decTotalCashPayments + dr.Item("Value")
                                End If
                            Next
                            decTotalCashPayments = decTotalCashPayments - PagosTC
                        End If

                        '----Se pone como comentario debido a que pidieron que no se validara que para hacer depositos
                        '----la factura debería tener pagos en efectivo

                        'If decTotalCashPayments = 0 Then
                        '    MessageBox.Show("Para aplicar depositos la factura debe tener pagos en efectivo", "Depositos", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
                        '    Return False
                        'End If
                        If (decTotalCashPayments = 0) Then
                            MessageBox.Show("Despues de descontar los valores en tarjetas de credito para los recibos automaticos no quedo saldo para aplicar a los depositos.", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                            Return False
                        End If
                        ofrmDeposits = New frmBillDeposits
                        ofrmDeposits.TotalCashValue = decTotalCashPayments
                        ofrmDeposits.dsDeposits = dsPaymentMethods
                        ofrmDeposits.Tittle = "Aplicación de depósitos"
                        ofrmDeposits.CoinIataCode = Me.cboCoin.Text

                        ofrmDeposits.ShowDialog()

                        If ofrmDeposits.OK Then
                            dtDepositsApplied = ofrmDeposits.dtDepositsApplied
                            Dim drDeposits As DataRow
                            Dim strDeposit As String
                            For Each drDeposits In dtDepositsApplied.Rows
                                DocumentNumber = Split(drDeposits.Item("Document"), "-")
                                strDeposit += DocumentNumber(0) & ","
                            Next

                            If Len(strDeposit) > 0 Then
                                strDeposit = Mid(strDeposit, 1, Len(strDeposit) - 1)
                            End If
                            txtObservations.Text = txtObservations.Text & " Deposito Aplicado:" & strDeposit
                        End If
                        Return True
                    Else 'No aplicar
                        Return False
                    End If
                End If
            Else
                Return False
            End If

        End Function

        Private Overloads Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)

            ' manuel
            Dim oParam = New SqlClient.SqlParameter

            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)

        End Function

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
                            rptReport.Load(Directory.GetCurrentDirectory().ToString() & strReportPath & "rptInvoiceReportResumen.rpt")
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
                                rptReport.Load(Directory.GetCurrentDirectory().ToString() & strReportPath & strReportName)
                                rptReport.SetDatabaseLogon(gstrDBUser, gstrDBPassword, gstrDBServerName, gstrDBName)
                                'rptReport.Refresh()
                                rptReport.SetParameterValue("PicturePath", Directory.GetCurrentDirectory().ToString() & "\CodeQR\CodeQR")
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
                                          Directory.GetCurrentDirectory().ToString() & strReportPath & "\rptRemision.rpt")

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
                    Dim strReportPath As String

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
                            '  strReportPath = drrows(0).Item("ReportPath")
                            'strSP = drrows(0).Item("sp")
                        End If
                    End If

                    If IsADO = False Then
                        rptReport.Load(Directory.GetCurrentDirectory().ToString() & strReportName)
                        rptReport.SetDatabaseLogon(gstrDBUser, gstrDBPassword, gstrDBServerName, gstrDBName)
                        rptReport.Refresh()
                        rptReport.SetParameterValue("@InitialInvoiceNumber", GetInvoice(InvoiceID))
                        rptReport.SetParameterValue("@EndInvoiceNumber", GetInvoice(InvoiceID))
                        rptReport.SetParameterValue("@travelagencybranchId", gintTravelAgencyBranchID.ToString)
                        'epiraneque Control de impresión factura en original o copia, 13/09/2006
                        rptReport.SetParameterValue("PicturePath", Directory.GetCurrentDirectory().ToString() & "\CodeQR\CodeQR")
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
                        Dim ofrmPrintInvoice As frmPrintInvoiceRange
                        ofrmPrintInvoice = New frmPrintInvoiceRange

                        ' If Not IsNothing(grdListInvoice.CurrentCell) Then

                        ' oInvoice.Number
                        If Len(Me.Numero) > 0 Then

                            ofrmPrintInvoice.InitialNumber = Me.Numero
                            ofrmPrintInvoice.EndNumber = Me.Numero
                            Me.Numero = ""
                        Else

                            ofrmPrintInvoice.InitialNumber = grdListInvoice.Item(grdListInvoice.CurrentCell.RowNumber, 0)
                            ofrmPrintInvoice.EndNumber = grdListInvoice.Item(grdListInvoice.CurrentCell.RowNumber, 0)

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
                                ''QR.GetImageCodeQR(CodeQR)


                                rptReport1.Load(
                                     Directory.GetCurrentDirectory().ToString() & strReportPath & strReportName)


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

        '   
        ' Function PrintDocument (SOBRECARGA)
        ' Obj: Enviar a cola de impresion el reporte bajo un papel definido  
        ' report: Reporte a imprimir
        ' Paper: nombre papel a imprimir predefinido en la impresora
        '

        Private Function PrintDocument(ByVal report As Integra_Report.Integra_report.ReportDocument, ByVal Paper As Object)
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
                    If MsgBox("No existe el papel definido para impresión, o este no esta como defecto " &
                        Chr(13) & "Puede que la impresion no coincida con el formato, Realmente desea imprimir al factura?", MsgBoxStyle.YesNo, "Papel No definido") = MsgBoxResult.Yes Then
                        report.PrintOptions.PrinterName = Print.PrintDefault
                        report.PrintToPrinter(Print.copias.Value, Print.Coll.Checked, Print.Init.Value, Print.End_.Value)
                    End If
                End If
            End If
        End Function

        Private Sub Print_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Print.Click
            Me.PrintDocument(Me.PrintViewer.ReportSource, "Amadeus")
        End Sub

        ' Function PrintDocument
        ' Obj: Obtener la vista preliminar del reporte a imprimir 
        ' report: Reporte a imprimir

        'Private Function PrintDocument(ByVal Report As CrystalDecisions.CrystalReports.Engine.ReportDocument)
        'CJaramillo [EB] se envia si se debe o no generar el archivo PDF
        Private Function PrintDocument(ByVal Report As Integra_Report.Integra_report.ReportDocument, Optional ByVal PDF As Boolean = False)
            Dim PaperDefault As New System.Drawing.Printing.PrintDocument
            Dim NamePaper As String
            ''''
            'Dim objfrmReportView As frmReportView  'cambiar y abajo el report
            'objfrmReportView = New frmReportView
            'objfrmReportView.Tittle = me.tittle
            'objfrmReportView.Source = Report
            'objfrmReportView.Show()
            'objfrmReportView = Nothing


            '''''
            Try


                NamePaper = PaperDefault.PrinterSettings.DefaultPageSettings.PaperSize.PaperName
                If NamePaper = "Amadeus" Then
                    Me.PrintViewer.DisplayToolbar = True
                    PrintViewer.ReportSource = Report
                    PrintViewer.ParameterFieldInfo = Report.ParameterFields
                    tabListDetail.SelectedTab = TabPrint
                Else
                    'MsgBox("No existe el papel definido para impresión, o este no esta como defecto. Puede que la vista no coincida", MsgBoxStyle.Critical, "Papel No definido")
                    Me.PrintViewer.DisplayToolbar = True
                    PrintViewer.ReportSource = Report
                    PrintViewer.ParameterFieldInfo = Report.ParameterFields
                    tabListDetail.SelectedTab = TabPrint
                End If
                'CJaramillo [EB] revisamos si dse debe o no generar el PDF
                If PDF Then
                    Dim random As Random = New Random()
                    PrintViewer.Refresh()
                    Dim strNomDummy = IdPritingInvoice + "_" + random.Next(0, 1000000).ToString()
                    strNombrePDF = System.Configuration.ConfigurationManager.AppSettings("pdfpath").ToString & "\" & strNomDummy & ".pdf"

                    Dim exe As New IntegraExceptions.clsException
                    exe.SaveException(strNomDummy.ToString + "" + strNombrePDF, "PrintDocument", System.Reflection.MethodInfo.GetCurrentMethod.Name, "paso2", "PrintDocument")


                    GeneratePDF(strNomDummy, Report)
                End If
            Catch ex As Exception
                Throw ex
            End Try
            'Me.Refresh()
        End Function
        ''' <summary>
        ''' Genera el reporte en PDF [CJaramillo] [EB]
        ''' </summary>
        ''' <param name="nombreArchivo"></param>
        ''' <param name="report"></param>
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

                Dim exe As New IntegraExceptions.clsException
                exe.SaveException(rutaTemp.ToString + "" + rutaFile, "GeneratePDF", System.Reflection.MethodInfo.GetCurrentMethod.Name, "paso3", "GeneratePDF")

            Catch ex As Exception
                Dim exe As New IntegraExceptions.clsException
                exe.SaveException(ex.Message.ToString, ex.StackTrace.ToString, System.Reflection.MethodInfo.GetCurrentMethod.Name, nombreArchivo, ex.Source.ToString)

                Throw ex
            End Try
        End Sub

        ' Function GetPrint
        ' Obj: Obtener la impresora predeterminada en el SO 

        Private Function GetPrint() As String
            Dim pd As New PrintDocument
            Return pd.PrinterSettings.PrinterName
        End Function



        Private Function GeneraQR(InitialInvoiceNumber As String, EndInvoiceNumber As String, AgyBranchId As String)

            Dim oInvoice As New Billing.clsInvoice

            Dim QR As New Integra_Base.Integra_Base.QRCode
            Dim rptReport As New Integra_Report.Integra_report.ReportDocument
            Dim oCrParam As New CrystalDecisions.Shared.ParameterField
            Dim resDs As New DataSet
            Dim row As DataRow
            Dim QRcode As String = ""
            Dim cufe As String = ""
            Dim invNum As String
            Dim invId As Integer



            resDs = setQrPath(InitialInvoiceNumber, EndInvoiceNumber, AgyBranchId)
            For Each row In resDs.Tables(0).Rows
                QRcode = row.Item("CodeQR").ToString
                cufe = row.Item("Cufe").ToString
                invNum = row.Item("InvoiceNumber").ToString ' REVISAR INT
                If QRcode = "" And (Not cufe.Equals("")) Then
                    Dim ds As New DataSet

                    invId = Integer.Parse(row.Item("InvoiceId").ToString)
                    oInvoice.UdlFileName = "BackOffice.udl"
                    'CUFE = oInvoice.GeneraCUFE(row.Item("InvoiceId")) 'llamado 2 .
                    oInvoice.GeneraQR(invId, cufe, cufe) 'llamado 2
                    ds = setQrPath(invNum.ToString, invNum.ToString, AgyBranchId)
                    QRcode = ds.Tables(0).Rows(0)("CodeQR").ToString

                End If
                QR.GetImageCodeQR(QRcode, invNum, Directory.GetCurrentDirectory().ToString() & "\CodeQR\")
            Next

        End Function

        Private Function setQrPath(InitialInvoiceNumber As String, EndInvoiceNumber As String, AgyBranchId As String) As DataSet

            Dim dsQR As New DataSet
            Dim objDatabase_QR As New DataBaseCompV2.clsDbOperation

            objDatabase_QR.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase_QR.SPName = "sp_QRFacturaEstandar"
            objDatabase_QR.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            objParameters = New Collection

            AddParameter("@InvoiceIni", DbType.String, InitialInvoiceNumber, ParameterDirection.Input)
            AddParameter("@InvoiceFin", DbType.String, EndInvoiceNumber, ParameterDirection.Input)
            AddParameter("@TravelAgyBranchId", DbType.Int32, AgyBranchId, ParameterDirection.Input)

            If objDatabase_QR.ExecuteSP(objParameters) Then
                dsQR = objDatabase_QR.Dataset

                Dim strFac As String
                strFac = ""
                'If Directory.Exists(Directory.GetCurrentDirectory().ToString() & "\CodeQR\") Then
                '    System.IO.Directory.Delete(Directory.GetCurrentDirectory().ToString() & "\CodeQR\", vbYes)
                'End If
                'Directory.CreateDirectory(Directory.GetCurrentDirectory().ToString() & "\CodeQR\")
                If Directory.Exists(Directory.GetCurrentDirectory().ToString() & "\CodeQR\") Then
                    'System.IO.Directory.Delete(Directory.GetCurrentDirectory().ToString() & "\CodeQR\", vbYes)
                    For Each fichero As String In Directory.GetFiles(Directory.GetCurrentDirectory().ToString() & "\CodeQR\", "*.png")
                        System.IO.File.Delete(fichero)
                    Next
                Else
                    Directory.CreateDirectory(Directory.GetCurrentDirectory().ToString() & "\CodeQR\")
                End If



            End If
            Return dsQR
        End Function



        Private Function setPrefix(AgyBranchId As Integer, ByVal ContingencyValue As Integer) As String

            Dim dsFac As New DataSet
            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            Dim Prefix As String
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.SPName = "FE_LoadPrefix"
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            objParameters = New Collection
            AddParameter("@TravelAgyBranchId", DbType.Int32, AgyBranchId, ParameterDirection.Input)
            If ContingencyValue = 0 Or ContingencyValue = 1 Then
                AddParameter("@AccID", DbType.Int32, 1, ParameterDirection.Input)
            Else
                AddParameter("@AccID", DbType.Int32, 82, ParameterDirection.Input)

            End If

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

        'Function PrintInvoice
        'OBj: imprimir las facturas
        'InitialInvoiceNumber:Número de factura inicial a imprimir
        'EndInvoiceNumber:Número de factura final a imprimir
        'ReportName: Nombre del reporte a usar
        'Format: nombre del formato a usar
        'Sp Nombre del Store Procedure en el caso de ser ADO
        'CJaramillo 07/11/2018 [EB]
        Private Function PrintInvoice(ByVal InitialInvoiceNumber As String,
                                      ByVal EndInvoiceNumber As String, ByVal ReportName As String, ByVal Format As String, ByVal SP As String, ByVal AgyBranchId As String,
                                      ByVal vOriginal As Boolean, ByVal Prefix As String, Optional ByVal PDF As Boolean = False) As Boolean

            '' aqui nunca se imprimen facturas resumidas
            Dim rptReport As New Integra_Report.Integra_report.ReportDocument
            Dim oCrParam As New CrystalDecisions.Shared.ParameterField
            Dim MyTable As CrystalDecisions.CrystalReports.Engine.Table
            Dim myLogin As CrystalDecisions.Shared.TableLogOnInfo
            Dim crParamDefs As CrystalDecisions.Shared.ParameterFields
            Dim crParamDef As CrystalDecisions.Shared.ParameterFields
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
                        rptReport.SetDatabaseLogon(gstrDBUser, gstrDBPassword, gstrDBServerName, gstrDBName)
                        rptReport.SetParameterValue("@InitialInvoiceNumber", InitialInvoiceNumber)
                        rptReport.SetParameterValue("@EndInvoiceNumber", EndInvoiceNumber)
                        rptReport.SetParameterValue("@travelagencybranchId", AgyBranchId.ToString)
                        rptReport.SetParameterValue("@Prefix", Prefix.ToString)
                        rptReport.SetParameterValue("PicturePath", Directory.GetCurrentDirectory().ToString() & "\CodeQR\CodeQR")

                        ' Validacion de control de mensaje de copia en factura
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
                        PrintDocument(rptReport, PDF)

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
                        AddParameter("@Prefix", DbType.String, Prefix, ParameterDirection.Input)
                        'If ReportName = "rptFacturaPanturismo.rpt" Then
                        '    AddParameter("@Original", DbType.Boolean, vOriginal, ParameterDirection.Input)
                        '    AddParameter("@Manual", DbType.Boolean, Me.impManual, ParameterDirection.Input)
                        'End If
                        Dim exe As New IntegraExceptions.clsException
                        exe.SaveException(InitialInvoiceNumber + " " + EndInvoiceNumber + "" + Prefix, "PrintInvoice", System.Reflection.MethodInfo.GetCurrentMethod.Name, "paso1", "PrintInvoice")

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
                            '    QR.GetImageCodeQR(row.Item("CodeQR"), row.Item("InvoiceNumber"), Directory.GetCurrentDirectory().ToString() & "CodeQR\")
                            'rptReport1.SetParameterValue("PicturePath", Directory.GetCurrentDirectory().ToString() & "\CodeQR\CodeQR")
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
                            PrintDocument(rptReport1, PDF)
                        End If
                    End If
                Catch ex As Exception
                    Dim exe As New IntegraExceptions.clsException
                    exe.SaveException(ex.Message.ToString, ex.StackTrace.ToString, System.Reflection.MethodInfo.GetCurrentMethod.Name, Parametros, ex.Source.ToString)

                    MessageBox.Show("Imposible Generar Reporte ", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End Try
                Return True
            Else
                Return False
            End If
        End Function
        ''' <summary
        ''' Retorna el archivo PDF generado en bytes
        ''' </summary>
        ''' <returns></returns>
        Public Function GetPDFFile() As Byte()
            Return PDFFile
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

        Private Sub ClearForm()
            dsPNR = Nothing
            dsPNR = New Billing.dsTravelFile
            oTravelFile = New Billing.clsFile
            CmdBill.Enabled = False
            cmdReference.Enabled = False
            cmdDownloadPNR.Enabled = True
            grdInvoiceDetails.DataSource = Nothing
            grdInvoiceDetails.Refresh()
            cmdAddItem.Enabled = True
            txtObservations.Text = ""
            txtTotal.Text = ""
        End Sub

        Private Sub grdInvoiceDetails_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles grdInvoiceDetails.DoubleClick
            Dim SubProductType As Integer
            Dim dr As DataRow
            Dim drows() As DataRow

            Dim decTotal As Decimal

            For Each dr In dsPNR.Tables("FileDetails").Rows
                decTotal += dr.Item("Farewithtaxes")
            Next
            txtTotal.Text = Format(decTotal, "###,###,###.00")


            If dsPaymentMethods Is Nothing Then
                LoadPaymentCharacteristics()
            End If

            If grdInvoiceDetails.VisibleRowCount > 0 Then
                dr = dsPNR.Tables("FileDetails").Rows(grdInvoiceDetails.CurrentCell.RowNumber)
                drows = dsProducts.Tables(PRODUCTS).Select("Id=" & dr.Item("ProductId"))
                SubProductType = drows(0).Item("ProductTypeId")
                Select Case SubProductType
                    Case 1, 2 'TKT nacional,TKT Internacional  
                        ShowExistingAir()
                    Case 3  'Planes
                        ShowExistingPlan()
                    Case 4  'Porcion terrestre
                        ShowExistingTPortion()
                    Case Else  'Otros Productos
                        If objCustomer.CustomerTypeID = 2 Then '2 = Cliente Personal / 3 = corporativo
                            bLoadCCenter = False
                            bLoadEmployeeId = False
                            bLoadReasonCode = False
                        End If
                        ShowExistingOProduct()
                End Select

                'Se agrega un parametro 1 para reconocer que es una factura Existente o 
                '2 si se necesita recargar el encabezado, 3 caso de Item para no recargar la TRM 12/04/2010


                If isTemporal = False Then
                    PopulateDetails(1)
                Else
                    PopulateDetails(3)
                End If
                'PopulateDetails(3)


            End If



        End Sub

        Private Function ShowExistingOProduct()
            Dim frmOtherProduct As New frmOtherProduct
            Dim dr As DataRow
            Dim drows() As DataRow
            dr = dsPNR.Tables("FileDetails").Rows(grdInvoiceDetails.CurrentCell.RowNumber)

            If dr.RowState = DataRowState.Unchanged And Not Me.FromFile Then frmOtherProduct.ReadOnlyItem = True

            If isTemporal Then
                frmOtherProduct.ReadOnlyItem = True
            End If

            frmOtherProduct.FromFile = Me.FromFile

            frmOtherProduct.MapDataset(dsPNR)
            frmOtherProduct.ActualElement = dr.Item("Element")
            frmOtherProduct.ActualRow = grdInvoiceDetails.CurrentCell.RowNumber
            frmOtherProduct.Product = dsProducts
            frmOtherProduct.fromDA = isFromDA
            frmOtherProduct.PaymentCharacteristics = dsPaymentMethods
            frmOtherProduct.CustomerId = txtCustomer.Tag
            If frmOtherProduct.CustomerId = 0 Then
                frmOtherProduct.CustomerId = dsPNR.Tables("File").Rows(0).Item("CustomerId")
            End If
            frmOtherProduct.CostCenter = bLoadCCenter
            frmOtherProduct.EmployeeId = bLoadEmployeeId
            frmOtherProduct.ReasonCode = bLoadReasonCode
            frmOtherProduct.MostrarCampoComision = bMostrarCodigoComision
            If IsDBNull(dr.Item("ReferenceFareDIAN")) Then

                dr.Item("ReferenceFareDIAN") = 0
            End If
            If CDec(dr.Item("ReferenceFareDIAN")) = 0 Then
                frmOtherProduct.txtReferenceFareDIAN.ReadOnly = True
                frmOtherProduct.txtReferenceFareDIAN.Enabled = False
                frmOtherProduct.txtFare.ReadOnly = False
                frmOtherProduct.txtFare.Enabled = True
            Else
                frmOtherProduct.txtReferenceFareDIAN.Text = Format(Convert.ToDecimal(dr.Item("ReferenceFareDIAN").ToString()), "###,###,###.00")
                frmOtherProduct.txtReferenceFareDIAN.ReadOnly = False
                frmOtherProduct.txtReferenceFareDIAN.Enabled = True
                frmOtherProduct.txtFare.ReadOnly = True
                frmOtherProduct.txtFare.Enabled = False
            End If

            If Not String.IsNullOrEmpty(Me.txtTMR.Text) Then
                frmOtherProduct.TRMValue = (Me.txtTMR.Text)
            Else
                frmOtherProduct.TRMValue = 1
            End If
            frmOtherProduct.CoinIata = Me.cboCoin.Text

            drows = dsProducts.Tables(PRODUCTS).Select("Id=" & dr.Item("ProductId"))
            If drows.GetLength(0) > 0 Then
                frmOtherProduct.ProductTypeId = drows(0).Item("ProductTypeId")
            End If
            frmOtherProduct.ShowDialog()
        End Function

        Private Function ShowExistingTPortion()
            Dim frmTPortion As New frmterrestrialPortion
            Dim dr As DataRow
            Dim drows() As DataRow
            dr = dsPNR.Tables("FileDetails").Rows(grdInvoiceDetails.CurrentCell.RowNumber)
            If dr.RowState = DataRowState.Unchanged And Not Me.FromFile Then frmTPortion.ReadOnlyItem = True

            If isTemporal Then
                frmTPortion.ReadOnlyItem = True
            End If

            frmTPortion.FromFile = Me.FromFile

            frmTPortion.MapDataset(dsPNR)
            frmTPortion.ActualElement = dr.Item("Element")
            frmTPortion.ActualRow = grdInvoiceDetails.CurrentCell.RowNumber
            frmTPortion.Product = dsProducts
            frmTPortion.FromDA = isFromDA
            frmTPortion.PaymentCharacteristics = dsPaymentMethods
            frmTPortion.CustomerId = txtCustomer.Tag
            If frmTPortion.CustomerId = 0 Then
                frmTPortion.CustomerId = dsPNR.Tables("File").Rows(0).Item("CustomerId")
            End If
            frmTPortion.CostCenter = bLoadCCenter
            frmTPortion.EmployeeId = bLoadEmployeeId
            frmTPortion.ReasonCode = bLoadReasonCode
            frmTPortion.MostrarCampoComision = bMostrarCodigoComision
            If IsDBNull(dr.Item("ReferenceFareDIAN")) Then

                dr.Item("ReferenceFareDIAN") = 0
            End If
            If CDec(dr.Item("ReferenceFareDIAN")) = 0 Then
                frmTPortion.txtReferenceFareDIAN.ReadOnly = True
                frmTPortion.txtReferenceFareDIAN.Enabled = False
                frmTPortion.txtFare.ReadOnly = False
                frmTPortion.txtFare.Enabled = True
            Else
                frmTPortion.txtReferenceFareDIAN.Text = Format(Convert.ToDecimal(dr.Item("ReferenceFareDIAN").ToString()), "###,###,###.00")
                frmTPortion.txtReferenceFareDIAN.ReadOnly = False
                frmTPortion.txtReferenceFareDIAN.Enabled = True
                frmTPortion.txtFare.ReadOnly = True
                frmTPortion.txtFare.Enabled = False
            End If

            If Not String.IsNullOrEmpty(Me.txtTMR.Text) Then
                frmTPortion.TRMValue = (Me.txtTMR.Text)
            Else
                frmTPortion.TRMValue = "1"
            End If
            frmTPortion.CoinIataCode = Me.cboCoin.Text

            drows = dsProducts.Tables(PRODUCTS).Select("Id=" & dr.Item("ProductId"))
            If drows.GetLength(0) > 0 Then
                frmTPortion.ProductTypeId = drows(0).Item("ProductTypeId")
            End If
            frmTPortion.ShowDialog()
        End Function

        Private Function ShowExistingPlan()
            Dim frmPlan As New frmPlans
            Dim dr As DataRow
            Dim drows() As DataRow
            dr = dsPNR.Tables("FileDetails").Rows(grdInvoiceDetails.CurrentCell.RowNumber)
            If dr.RowState = DataRowState.Unchanged And Not Me.FromFile Then frmPlan.ReadOnlyItem = True

            If isTemporal Then
                frmPlan.ReadOnlyItem = True
            End If

            frmPlan.MapDataset(dsPNR)
            frmPlan.ActualElement = dr.Item("Element")
            frmPlan.ActualRow = grdInvoiceDetails.CurrentCell.RowNumber
            frmPlan.Product = dsProducts
            frmPlan.FromDA = isFromDA
            frmPlan.PaymentCharacteristics = dsPaymentMethods
            frmPlan.CustomerId = txtCustomer.Tag
            If frmPlan.CustomerId = 0 Then
                frmPlan.CustomerId = dsPNR.Tables("File").Rows(0).Item("CustomerId")
            End If
            frmPlan.CostCenter = bLoadCCenter
            frmPlan.EmployeeId = bLoadEmployeeId
            frmPlan.ReasonCode = bLoadReasonCode
            If IsDBNull(dr.Item("ReferenceFareDIAN")) Then

                dr.Item("ReferenceFareDIAN") = 0
            End If
            If CDec(dr.Item("ReferenceFareDIAN")) = 0 Then
                frmPlan.txtReferenceFareDIAN.ReadOnly = True
                frmPlan.txtReferenceFareDIAN.Enabled = False
                frmPlan.txtFare.ReadOnly = False
                frmPlan.txtFare.Enabled = True
            Else
                frmPlan.txtReferenceFareDIAN.Text = Format(Convert.ToDecimal(dr.Item("ReferenceFareDIAN").ToString()), "###,###,###.00")
                frmPlan.txtReferenceFareDIAN.ReadOnly = False
                frmPlan.txtReferenceFareDIAN.Enabled = True
                frmPlan.txtFare.ReadOnly = True
                frmPlan.txtFare.Enabled = False
            End If

            drows = dsProducts.Tables(PRODUCTS).Select("Id=" & dr.Item("ProductId"))
            If drows.GetLength(0) > 0 Then
                frmPlan.ProductTypeId = drows(0).Item("ProductTypeId")
            End If
            frmPlan.ShowDialog()
        End Function

        Private Function ShowExistingAir()
            Dim frmProducts As New frmAirSegment
            Dim dr As DataRow
            Dim drows() As DataRow
            dr = dsPNR.Tables("FileDetails").Rows(grdInvoiceDetails.CurrentCell.RowNumber)
            ''24/05/2006  ojh   modificacion de Expedientes
            'If dr.RowState = DataRowState.Unchanged Then frmProducts.ReadOnlyItem = True
            If dr.RowState = DataRowState.Unchanged And Not Me.FromFile Then frmProducts.ReadOnlyItem = True

            If isTemporal Then
                frmProducts.ReadOnlyItem = True
            End If

            frmProducts.FromFile = Me.FromFile
            frmProducts.FromDA = isFromDA
            frmProducts.MapDataset(dsPNR)
            frmProducts.ActualElement = dr.Item("Element")
            frmProducts.ActualRow = grdInvoiceDetails.CurrentCell.RowNumber
            frmProducts.Product = dsProducts
            frmProducts.PaymentCharacteristics = dsPaymentMethods
            frmProducts.CustomerId = txtCustomer.Tag
            If frmProducts.CustomerId = 0 Then
                frmProducts.CustomerId = dsPNR.Tables("File").Rows(0).Item("CustomerId")
            End If
            frmProducts.CostCenter = bLoadCCenter
            frmProducts.EmployeeId = bLoadEmployeeId
            frmProducts.ReasonCode = bLoadReasonCode
            frmProducts.MostrarCampoComision = bMostrarCodigoComision
            'ReferenceFareDIAN
            'dr.Item("ReferenceFareDIAN")
            If IsDBNull(dr.Item("ReferenceFareDIAN")) Then

                dr.Item("ReferenceFareDIAN") = 0
            End If
            If CDec(dr.Item("ReferenceFareDIAN")) = 0 Then
                frmProducts.txtReferenceFareDIAN.ReadOnly = True
                frmProducts.txtReferenceFareDIAN.Enabled = False
                frmProducts.txtFare.ReadOnly = False
                frmProducts.txtFare.Enabled = True

            Else
                frmProducts.txtReferenceFareDIAN.Text = Format(Convert.ToDecimal(dr.Item("ReferenceFareDIAN").ToString()), "###,###,###.00")
                frmProducts.txtReferenceFareDIAN.ReadOnly = False
                frmProducts.txtReferenceFareDIAN.Enabled = True
                frmProducts.txtFare.ReadOnly = True
                frmProducts.txtFare.Enabled = False
            End If

            If Not String.IsNullOrEmpty(Me.txtTMR.Text) Then
                frmProducts.TRMvalue = CDec(Me.txtTMR.Text)
            Else
                frmProducts.TRMvalue = 1
            End If
            frmProducts.CoinIata = Me.cboCoin.Text

            drows = dsProducts.Tables(PRODUCTS).Select("Id=" & dr.Item("ProductId"))
            If drows.GetLength(0) > 0 Then
                frmProducts.ProductTypeId = drows(0).Item("ProductTypeId")
            End If
            frmProducts.ShowDialog()
        End Function

        Private Sub cmdAddItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAddItem.Click
            Try
                Dim cantidadMaxItemsXFactura As Integer
                cantidadMaxItemsXFactura = Convert.ToInt32(ConfigurationManager.AppSettings("cantidadMaxItemsXFactura"))


                If dsPNR.Tables("FileDetails").Rows.Count < cantidadMaxItemsXFactura Then
                    If txtServiceOrder.Enabled Then
                        If Len(txtServiceOrder.Text) = 0 Then
                            MessageBox.Show("Debe digitar orden de servicio")
                            Exit Sub
                        End If

                        If verifyServiceOrderExists() Then
                            MessageBox.Show("Orden de servicio existente.", "Error de Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                            Exit Sub
                        End If
                    End If

                    If CDec(Me.txtTMR.Text) = 0 Then
                        MsgBox("Por favor digite la TRM", MsgBoxStyle.Exclamation, "Error")
                        Exit Sub
                    End If
                    Me.Cursor = Cursors.WaitCursor
                    If objCustomer Is Nothing Then
                        MessageBox.Show("Debe seleccionar un cliente", "Agregar Item", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Me.Cursor = Cursors.Default
                        Exit Sub
                    Else
                        'Cargar caracteristicas de pago
                        Call LoadPaymentCharacteristics()
                    End If

                    If txtServiceOrder.Enabled Then
                        If Len(txtServiceOrder.Text) = 0 Then
                            MessageBox.Show("Debe digitar orden de servicio")
                            Exit Sub
                        End If

                        If verifyServiceOrderExists() Then
                            MessageBox.Show("Orden de servicio existente.", "Error de Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                            Exit Sub
                        End If
                    End If

                    gTlbSaveToolBarState(Me.Name)

                    If Integra_Base.GlobalVars.MblnisService Then
                        Me.Cursor = Cursors.Default
                        If dsPNR.Tables("File").Rows.Count = 0 Then
                            AddFile()
                            oTravelFile.Customer = objCustomer
                            If oTravelFile Is Nothing Then
                                'oTravelFile.FileStructure = dsPNR
                            End If
                        End If
                        gTlbRestoreToolBarState(Me.Name)
                        ShowOtherProducts(5)
                    Else
                        Dim frmProductType As New frmProductType

                        If dsPNR.Tables("File").Rows.Count = 0 Then
                            AddFile()
                        End If

                        oTravelFile.Customer = objCustomer
                        If oTravelFile Is Nothing Then
                            'oTravelFile.FileStructure = dsPNR
                        End If
                        frmProductType.DtProductType = dsProducts.Tables(PRODUCTTYPES)
                        Me.Cursor = Cursors.Default
                        frmProductType.ShowDialog()

                        If frmProductType.OkResponse Then
                            Select Case frmProductType.cboProductypes.SelectedValue
                                Case 1, 2  'Aereo Nacional- Aerero Internacional
                                    If gbolFee Then
                                        Dim dsProductFee As DataSet
                                        Dim objFee As New FeeCliente.clsFeeCliente
                                        objFee.UdlFileName = gstrBackOfficeUDLName
                                        If objFee.GetProductFee(Me.txtCustomer.Tag, frmProductType.cboProductypes.SelectedValue) = 0 Then
                                            MessageBox.Show("El cliente no tiene configurado el FEE", "Configuración del Fee", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                                            Exit Sub
                                        End If
                                    End If

                                    ShowAirForm(frmProductType.cboProductypes.SelectedValue)
                                Case 3 'PLAN
                                    ShowPlanForm(frmProductType.cboProductypes.SelectedValue)
                                    Me.BillComplete = True
                                Case 4  'Show T Portion
                                    ShowTPortion(4)
                                Case 5  'Show Other Products
                                    ShowOtherProducts(5)
                            End Select
                        End If
                        gTlbRestoreToolBarState(Me.Name)
                        frmProductType = Nothing
                        'Se agrega un parametro 1 para reconocer que es una factura Existente o 
                        '2 si se necesita recargar el encabezado, 3 caso de Item para no recargar la TRM 12/04/2010
                        PopulateDetails(3)
                    End If




                    'Dim frmProductType As New frmProductType

                    'If dsPNR.Tables("File").Rows.Count = 0 Then
                    '    AddFile()
                    'End If

                    'oTravelFile.Customer = objCustomer
                    'If oTravelFile Is Nothing Then
                    '    'oTravelFile.FileStructure = dsPNR
                    'End If
                    'frmProductType.DtProductType = dsProducts.Tables(PRODUCTTYPES)
                    'Me.Cursor = Cursors.Default
                    'frmProductType.ShowDialog()

                    'If frmProductType.OkResponse Then
                    '    Select Case frmProductType.cboProductypes.SelectedValue
                    '        Case 1, 2  'Aereo Nacional- Aerero Internacional
                    '            If gbolFee Then
                    '                Dim dsProductFee As DataSet
                    '                Dim objFee As New FeeCliente.clsFeeCliente
                    '                objFee.UdlFileName = gstrBackOfficeUDLName
                    '                If objFee.GetProductFee(Me.txtCustomer.Tag, frmProductType.cboProductypes.SelectedValue) = 0 Then
                    '                    MessageBox.Show("El cliente no tiene configurado el FEE", "Configuración del Fee", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    '                    Exit Sub
                    '                End If
                    '            End If

                    '            ShowAirForm(frmProductType.cboProductypes.SelectedValue)
                    '        Case 3 'PLAN
                    '            ShowPlanForm(frmProductType.cboProductypes.SelectedValue)
                    '            Me.BillComplete = True
                    '        Case 4  'Show T Portion
                    '            ShowTPortion(4)
                    '        Case 5  'Show Other Products
                    '            ShowOtherProducts(5)
                    '    End Select
                    'End If
                    'gTlbRestoreToolBarState(Me.Name)
                    'frmProductType = Nothing
                    'Se agrega un parametro 1 para reconocer que es una factura Existente o 
                    '2 si se necesita recargar el encabezado, 3 caso de Item para no recargar la TRM 12/04/2010

                Else
                    MsgBox("De acuerdo a las últimas regulaciones de la DIAN no se puede generar facturas de mas de " & cantidadMaxItemsXFactura & " Items")
                End If


            Catch ex As Exception
                MsgBox(ex.Message)
            End Try

        End Sub

        Private Sub ShowTPortion(ByVal ProductType As Integer)
            Dim frmTPortion As New frmterrestrialPortion
            Dim dr As DataRow
            Const PORFACTURAR As Integer = 2
            ManualElement += 1

            'dsPNR.Tables("PasajerosAdicionales").Clear()

            dr = dsPNR.Tables("FileDetails").NewRow
            dr.Item("Element") = ManualElement
            dr.Item("Id") = ManualElement
            dr.Item("FareWithTaxes") = 0
            dr.Item("Fare") = 0
            dr.Item("FileId") = 1
            dr.Item("ProductStateId") = PORFACTURAR
            dr.Item("TMR") = CDec(Me.txtTMR.Text) 'TRM
            dr.Item("Facturar") = True
            dr.Item("PaymentModified") = False
            dr.Item("DestinationId") = cbodestination.SelectedValue
            dsPNR.Tables("FileDetails").Rows.Add(dr)


            dr = dsPNR.Tables("Ticket").NewRow
            dr.Item("Element") = ManualElement
            dr.Item("Id") = ManualElement
            dr.Item("FileDetailId") = ManualElement

            dsPNR.Tables("Ticket").Rows.Add(dr)



            dr = dsPNR.Tables("ThirdPartyPlans").NewRow
            dr.Item("Element") = ManualElement
            dr.Item("FileDetailId") = ManualElement

            dsPNR.Tables("ThirdPartyPlans").Rows.Add(dr)



            frmTPortion.NewItem = True
            frmTPortion.ProductTypeId = ProductType
            frmTPortion.PaymentCharacteristics = dsPaymentMethods
            frmTPortion.ActualElement = ManualElement
            frmTPortion.ActualRow = dsPNR.Tables("FileDetails").Rows.Count - 1
            frmTPortion.Product = dsProducts
            frmTPortion.MapDataset(dsPNR)

            frmTPortion.CustomerId = txtCustomer.Tag
            frmTPortion.CustomerName = txtCustomer.Text
            frmTPortion.CostCenter = bLoadCCenter
            frmTPortion.EmployeeId = bLoadEmployeeId
            frmTPortion.ReasonCode = bLoadReasonCode
            frmTPortion.TRMValue = Me.txtTMR.Text
            frmTPortion.CoinIataCode = Me.cboCoin.Text
            frmTPortion.MostrarCampoComision = bMostrarCodigoComision
            frmTPortion.ShowDialog()
            If Not frmTPortion.Save Then ManualElement -= 1
        End Sub

        Private Sub ShowOtherProducts(ByVal ProductType As Integer)
            Dim frmOtherProduct As New frmOtherProduct
            Dim dr As DataRow
            Const PORFACTURAR As Integer = 2
            ManualElement += 1


            dr = dsPNR.Tables("FileDetails").NewRow
            dr.Item("Element") = ManualElement
            dr.Item("Id") = ManualElement
            dr.Item("FareWithTaxes") = 0
            dr.Item("Fare") = 0
            dr.Item("FileId") = 1
            dr.Item("ProductStateId") = PORFACTURAR
            dr.Item("TMR") = CDec(Me.txtTMR.Text) 'TRM
            dr.Item("Facturar") = True
            dr.Item("PaymentModified") = False
            dr.Item("DestinationId") = cbodestination.SelectedValue
            dsPNR.Tables("FileDetails").Rows.Add(dr)

            frmOtherProduct.NewItem = True
            frmOtherProduct.ProductTypeId = ProductType
            frmOtherProduct.PaymentCharacteristics = dsPaymentMethods
            frmOtherProduct.ActualElement = ManualElement
            frmOtherProduct.ActualRow = dsPNR.Tables("FileDetails").Rows.Count - 1
            frmOtherProduct.Product = dsProducts
            frmOtherProduct.CustomerName = txtCustomer.Text
            frmOtherProduct.MapDataset(dsPNR)
            frmOtherProduct.CustomerId = txtCustomer.Tag
            frmOtherProduct.CostCenter = bLoadCCenter
            frmOtherProduct.EmployeeId = bLoadEmployeeId
            frmOtherProduct.ReasonCode = bLoadReasonCode
            frmOtherProduct.TRMValue = Me.txtTMR.Text
            frmOtherProduct.MostrarCampoComision = bMostrarCodigoComision
            frmOtherProduct.CoinIata = Me.cboCoin.SelectedItem
            frmOtherProduct.ShowDialog()
            If Not frmOtherProduct.Save Then ManualElement -= 1
        End Sub

        Private Sub ShowPlanForm(ByVal ProductType As Integer)
            Dim frmPlan As New frmPlans
            Dim dr As DataRow
            Const PORFACTURAR As Integer = 2
            ManualElement += 1

            dr = dsPNR.Tables("FileDetails").NewRow
            dr.Item("Element") = ManualElement
            dr.Item("Id") = ManualElement
            dr.Item("FareWithTaxes") = 0
            dr.Item("Fare") = 0
            dr.Item("FileId") = 1
            dr.Item("ProductStateId") = PORFACTURAR
            dr.Item("TMR") = Me.txtTMR.Text 'TRM
            dr.Item("Facturar") = True
            dr.Item("PaymentModified") = False
            dr.Item("DestinationId") = cbodestination.SelectedValue
            dsPNR.Tables("FileDetails").Rows.Add(dr)

            dr = dsPNR.Tables("ThirdPartyPlans").NewRow
            dr.Item("Element") = ManualElement
            dr.Item("FileDetailId") = ManualElement
            dsPNR.Tables("ThirdPartyPlans").Rows.Add(dr)

            frmPlan.NewItem = True
            frmPlan.ProductTypeId = ProductType
            frmPlan.PaymentCharacteristics = dsPaymentMethods
            frmPlan.ActualElement = ManualElement
            frmPlan.ActualRow = dsPNR.Tables("FileDetails").Rows.Count - 1
            frmPlan.Product = dsProducts
            frmPlan.MapDataset(dsPNR)

            frmPlan.CustomerId = txtCustomer.Tag

            frmPlan.CostCenter = bLoadCCenter
            frmPlan.EmployeeId = bLoadEmployeeId
            frmPlan.ReasonCode = bLoadReasonCode

            frmPlan.ShowDialog()
            If Not frmPlan.Save Then ManualElement -= 1
        End Sub

        Private Sub ShowAirForm(ByVal ProductType As Integer)
            Dim frmProducts As New frmAirSegment
            Dim dr As DataRow
            Const PORFACTURAR As Integer = 2

            ManualElement += 1
            dr = dsPNR.Tables("FileDetails").NewRow
            dr.Item("Element") = ManualElement
            dr.Item("Id") = ManualElement
            dr.Item("FareWithTaxes") = 0
            dr.Item("Fare") = 0
            dr.Item("FileId") = 1
            dr.Item("ProductStateId") = PORFACTURAR
            dr.Item("TMR") = TRM
            dr.Item("Facturar") = True
            dr.Item("DestinationId") = cbodestination.SelectedValue
            dr.Item("PaymentModified") = False

            dsPNR.Tables("FileDetails").Rows.Add(dr)

            dr = dsPNR.Tables("Ticket").NewRow
            dr.Item("Element") = ManualElement
            dr.Item("Id") = ManualElement
            dr.Item("FileDetailId") = ManualElement

            dsPNR.Tables("Ticket").Rows.Add(dr)


            frmProducts.NewItem = True
            frmProducts.ProductTypeId = ProductType
            frmProducts.PaymentCharacteristics = dsPaymentMethods
            frmProducts.ActualElement = ManualElement
            frmProducts.ActualRow = dsPNR.Tables("FileDetails").Rows.Count - 1
            frmProducts.Product = dsProducts
            frmProducts.MapDataset(dsPNR)
            frmProducts.ConditionOfSale = cboConditionOfSale.Text

            If Not String.IsNullOrEmpty(Me.txtTMR.Text) Then
                frmProducts.TRMvalue = CDec(Me.txtTMR.Text)
            Else
                frmProducts.TRMvalue = 1
            End If
            frmProducts.CustomerId = txtCustomer.Tag
            frmProducts.CustomerName = txtCustomer.Text
            frmProducts.CostCenter = bLoadCCenter
            frmProducts.EmployeeId = bLoadEmployeeId
            frmProducts.ReasonCode = bLoadReasonCode
            frmProducts.Coin = Me.cboCoin.SelectedItem
            frmProducts.MostrarCampoComision = bMostrarCodigoComision
            frmProducts.ShowDialog()

            If Not frmProducts.Save Then
                ManualElement -= 1
            Else

                'Fee por Cliente
                If (ProductType = 1 Or ProductType = 2) And (gbolFee = True) Then
                    AddCustomerFee(ProductType, String.Empty)
                End If

                'Inicio - Fee por Agencia
                If Not bFee Then
                    Exit Sub
                End If

                Select Case ProductType
                    Case 1
                        If Not clsFee.ValidateConfiguration(gstrBackOfficeUDLName, gintTravelAgencyBranchID, clsFee.FEEType.TKTNacional) Then
                            MsgBox("Verifique la configuración del Fee", MsgBoxStyle.Exclamation, "Fee no configurado")
                            Exit Sub
                        End If
                        AddFee(clsFee.FEEType.TKTNacional)
                    Case 2
                        If Not clsFee.ValidateConfiguration(gstrBackOfficeUDLName, gintTravelAgencyBranchID, clsFee.FEEType.TKTInterNacional) Then
                            MsgBox("Verifique la configuración del Fee", MsgBoxStyle.Exclamation, "Fee no configurado")
                            Exit Sub
                        End If
                        AddFee(clsFee.FEEType.TKTInterNacional)
                End Select
                'Fin - Fee por Agencia
            End If

        End Sub

        Private Sub AddFee(ByVal Type As clsFee.FEEType)

            Try
                Dim Fee As New clsFee(gstrBackOfficeUDLName)
                Dim dr As DataRow
                Const PorFacturar As Integer = 2
                Dim Product As Integer = Fee.GetProductFee(gintTravelAgencyBranchID, Type)
                Dim SupplierId As Integer = Fee.GetSupplierProductFee(gintTravelAgencyBranchID, Type)
                Dim Fare As Decimal = Fee.GetProductCostFee(gintTravelAgencyBranchID, Type)
                Dim ValueOfTaxes As Decimal = 0

                ManualElement += 1

                dr = dsPNR.Tables("FileDetails").NewRow
                dr("Id") = ManualElement
                dr("ProductId") = Product
                dr("FareWithTaxes") = Fare
                dr("Fare") = Fare
                dr("AmadeusValidationValue") = CStr(dsPNR.Tables("FileDetails").Rows(dsPNR.Tables("FileDetails").Rows.Count - 1)("AmadeusValidationValue")).Replace("-", "/")
                dr("FileId") = 1
                dr("PaxFirstName") = String.Empty
                dr("TMR") = Me.txtTMR.Text 'TRM
                dr("PaxLastName") = String.Empty
                If bLoadReasonCode Then dr("CReasonCodeId") = CInt(dsPNR.Tables("FileDetails").Rows(dsPNR.Tables("FileDetails").Rows.Count - 1)("CReasonCodeId"))
                If bLoadCCenter Then dr("CCostCenterId") = CInt(dsPNR.Tables("FileDetails").Rows(dsPNR.Tables("FileDetails").Rows.Count - 1)("CCostCenterId"))
                If bLoadEmployeeId Then dr("CEmyId") = CInt(dsPNR.Tables("FileDetails").Rows(dsPNR.Tables("FileDetails").Rows.Count - 1)("CEmyId"))
                dr("ProductStateId") = PorFacturar
                dr("DestinationId") = cbodestination.SelectedValue
                dr("Element") = ManualElement
                dr("SupplierId") = SupplierId
                dr("Facturar") = True
                If bLoadReasonCode Then dr("ReasonCodeDesc") = CStr(dsPNR.Tables("FileDetails").Rows(dsPNR.Tables("FileDetails").Rows.Count - 1)("ReasonCodeDesc"))
                If bLoadCCenter Then dr("CostCenterDesc") = CStr(dsPNR.Tables("FileDetails").Rows(dsPNR.Tables("FileDetails").Rows.Count - 1)("CostCenterDesc"))
                If bLoadEmployeeId Then dr("EmployeeIDDesc") = CStr(dsPNR.Tables("FileDetails").Rows(dsPNR.Tables("FileDetails").Rows.Count - 1)("EmployeeIDDesc"))
                dr("PaymentModified") = False
                dr("ForeignFare") = Fare / CDec(Me.txtTMR.Text)
                dr("SupplierName") = Fee.GetSupplierProductFeeName(gintTravelAgencyBranchID, Type).TrimEnd()
                dr("CommisionCodeId") = 1
                dr("ReferenceValue") = 0
                dr("ReferenceDate") = DateTime.Now
                dsPNR.Tables("FileDetails").Rows.Add(dr)

                Dim drForTaxes As DataRow
                For Each drForTaxes In Fee.GetTaxesProducts(Product, gintTravelAgencyBranchID).Rows
                    Dim drTax As DataRow = dsPNR.Tables("FileTaxes").NewRow()
                    If dsPNR.Tables("FileTaxes").Compute("MAX(Id)", String.Empty) Is DBNull.Value Then
                        drTax("Id") = 1
                    Else
                        drTax("Id") = CInt(dsPNR.Tables("FileTaxes").Compute("MAX(Id)", String.Empty)) + 1
                    End If
                    drTax("TaxCode") = drForTaxes("AmadeusCode")
                    drTax("FileDetailsId") = ManualElement
                    drTax("Element") = ManualElement
                    drTax("TaxDesc") = drForTaxes("Name")
                    drTax("Base") = Fare
                    If CDec(drForTaxes("Net")) = 0 Then
                        Dim ValueToRetention As Decimal = (Fare * CDec(drForTaxes("Base"))) / 100
                        drTax("Value") = (ValueToRetention * CDec(drForTaxes("Percentage"))) / 100
                        'ValueOfTaxes += (ValueToRetention * CDec(drForTaxes("Percentage"))) / 100
                    Else
                        drTax("Value") = CDec(drForTaxes("Net"))
                        'ValueOfTaxes += CDec(drForTaxes("Net"))
                    End If
                    drTax("Value") = Decimal.Round(drTax("Value"), 0)
                    ValueOfTaxes += drTax("Value")
                    dsPNR.Tables("FileTaxes").Rows.Add(drTax)
                Next

                dr = dsPNR.Tables("FileDetails").Rows(dsPNR.Tables("FileDetails").Rows.Count - 1)
                dr.BeginEdit()
                dr("FareWithTaxes") = Fare + ValueOfTaxes
                dr.EndEdit()

                dr = dsPNR.Tables("Payments").NewRow()
                If dsPNR.Tables("Payments").Compute("MAX(Id)", String.Empty) Is DBNull.Value Then
                    dr("Id") = 1
                Else
                    dr("Id") = CInt(dsPNR.Tables("Payments").Compute("MAX(Id)", String.Empty)) + 1
                End If

                dr("FileDetailId") = ManualElement
                dr("PaymentMethodId") = 2
                dr("Value") = Fare + ValueOfTaxes
                dr("Element") = ManualElement
                dr("PaymentMethodDesc") = "Efectivo"
                dsPNR.Tables("Payments").Rows.Add(dr)


            Catch ex As Exception
                FromFile = False
                Dim exe As New IntegraExceptions.clsException
                exe.SaveException(ex.Message.ToString, ex.StackTrace, System.Reflection.MethodInfo.GetCurrentMethod.Name, "", ex.Source.ToString)

                MessageBox.Show("Imposible Traer listado. Debe seleccionar el encabezado del Expediente", "Expedientes", MessageBoxButtons.OK)
            End Try

        End Sub

        Private Sub AddFee(ByVal Type As clsFee.FEEType, ByVal AmadeusValidationCode As String)

            Dim Fee As New clsFee(gstrBackOfficeUDLName)
            Dim dr As DataRow
            Const PorFacturar As Integer = 2
            Dim Product As Integer = Fee.GetProductFee(gintTravelAgencyBranchID, Type)
            Dim SupplierId As Integer = Fee.GetSupplierProductFee(gintTravelAgencyBranchID, Type)
            Dim Fare As Decimal = Fee.GetProductCostFee(gintTravelAgencyBranchID, Type)
            Dim ValueOfTaxes As Decimal = 0

            ManualElement += 1

            dr = dsPNR.Tables("FileDetails").NewRow
            dr("Id") = ManualElement
            dr("ProductId") = Product
            dr("FareWithTaxes") = Fare
            dr("Fare") = Fare
            dr("AmadeusValidationValue") = AmadeusValidationCode.Replace("-", "/")
            dr("FileId") = 1
            dr("PaxFirstName") = String.Empty
            dr("TMR") = Me.txtTMR.Text 'TRM
            dr("PaxLastName") = String.Empty
            If bLoadReasonCode Then dr("CReasonCodeId") = "0"
            If bLoadCCenter Then dr("CCostCenterId") = "0"
            If bLoadEmployeeId Then dr("CEmyId") = "0"
            dr("ProductStateId") = PorFacturar
            dr("DestinationId") = cbodestination.SelectedValue
            dr("Element") = ManualElement
            dr("SupplierId") = SupplierId
            dr("Facturar") = True
            If bLoadReasonCode Then dr("ReasonCodeDesc") = "-"
            If bLoadCCenter Then dr("CostCenterDesc") = "-"
            If bLoadEmployeeId Then dr("EmployeeIDDesc") = "-"
            dr("PaymentModified") = False
            dr("ForeignFare") = Fare / CDec(Me.txtTMR.Text)
            dr("SupplierName") = Fee.GetSupplierProductFeeName(gintTravelAgencyBranchID, Type).TrimEnd()
            dr("CommisionCodeId") = 1
            dr("ReferenceValue") = 0
            dr("ReferenceDate") = DateTime.Now
            dsPNR.Tables("FileDetails").Rows.Add(dr)

            Dim drForTaxes As DataRow
            For Each drForTaxes In Fee.GetTaxesProducts(Product, gintTravelAgencyBranchID).Rows
                Dim drTax As DataRow = dsPNR.Tables("FileTaxes").NewRow()
                If dsPNR.Tables("FileTaxes").Compute("MAX(Id)", String.Empty) Is DBNull.Value Then
                    drTax("Id") = 1
                Else
                    drTax("Id") = CInt(dsPNR.Tables("FileTaxes").Compute("MAX(Id)", String.Empty)) + 1
                End If
                drTax("TaxCode") = drForTaxes("AmadeusCode")
                drTax("FileDetailsId") = ManualElement
                drTax("Element") = ManualElement
                drTax("TaxDesc") = drForTaxes("Name")
                drTax("Base") = Fare
                If CDec(drForTaxes("Net")) = 0 Then
                    Dim ValueToRetention As Decimal = (Fare * CDec(drForTaxes("Base"))) / 100
                    drTax("Value") = (ValueToRetention * CDec(drForTaxes("Percentage"))) / 100
                    'ValueOfTaxes += (ValueToRetention * CDec(drForTaxes("Percentage"))) / 100
                Else
                    drTax("Value") = CDec(drForTaxes("Net"))
                    'ValueOfTaxes += CDec(drForTaxes("Net"))
                End If
                drTax("Value") = Decimal.Round(drTax("Value"), 0)
                ValueOfTaxes += drTax("Value")
                dsPNR.Tables("FileTaxes").Rows.Add(drTax)
            Next

            dr = dsPNR.Tables("FileDetails").Rows(dsPNR.Tables("FileDetails").Rows.Count - 1)
            dr.BeginEdit()
            dr("FareWithTaxes") = Fare + ValueOfTaxes
            dr.EndEdit()

            dr = dsPNR.Tables("Payments").NewRow()
            If dsPNR.Tables("Payments").Compute("MAX(Id)", String.Empty) Is DBNull.Value Then
                dr("Id") = 1
            Else
                dr("Id") = CInt(dsPNR.Tables("FileTaxes").Compute("MAX(Id)", String.Empty)) + 1
            End If

            dr("FileDetailId") = ManualElement
            dr("PaymentMethodId") = 2
            dr("Value") = Fare + ValueOfTaxes
            dr("Element") = ManualElement
            dr("PaymentMethodDesc") = "Efectivo"
            dsPNR.Tables("Payments").Rows.Add(dr)

        End Sub

        Private Function AddFile()
            Const INPROCESS As Integer = 1
            Dim arColum(15) As String
            'MOD. GONZALEZ 2009/10/07
            'Adicion de nuevos campos a la tabla File
            arColum(0) = 1  'FileId
            arColum(1) = String.Format("{0:u}", Now())  'FieDate
            arColum(2) = ""   'PNR
            arColum(3) = gintTravelAgencyBranchID
            arColum(4) = gstrUsuario
            arColum(5) = txtCustomer.Tag 'CustomerId
            arColum(6) = INPROCESS 'FileState
            arColum(7) = cboCoin.Text
            arColum(8) = ""
            arColum(9) = txtObservations.Text
            arColum(10) = cboSalesMan.SelectedValue
            arColum(11) = cboAgent.SelectedValue
            arColum(12) = cboSalesType.SelectedValue
            arColum(13) = txtServiceOrder.Text
            arColum(14) = cbodestination.SelectedValue
            arColum(15) = cboConditionOfSale.Text

            dsPNR.Tables("File").Rows.Add(arColum)

        End Function

        Private Sub cboCoin_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboCoin.SelectedIndexChanged
            If LocalCoin(cboCoin.SelectedIndex) Then
                'txtTMR.Enabled = False
            Else
                'txtTMR.Enabled = True
            End If
            'loadTRM(cboCoin.Text)
        End Sub

        Private Sub ViewFiles_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ViewFiles.Click
            Dim oFile As New Billing.clsFile
            Dim frmFileList As frmFilesfromCustomer
            oFile.UdlFileName = gstrBackOfficeUDLName

            If objCustomer Is Nothing Then
                MessageBox.Show("Debe seleccionar un cliente", "Agregar Item", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            Try
                frmFileList = New frmFilesfromCustomer
                frmFileList.CustomerName = txtCustomer.Text
                frmFileList.dtTiqueteador = Me.cboAgent.DataSource
                frmFileList.dtVendedor = Me.cboSalesMan.DataSource
                frmFileList.CustomerId = txtCustomer.Tag
                frmFileList.booCCost = objCustomer.HCostCenter
                frmFileList.booIDE = objCustomer.HEmployees

                frmFileList.DsFiles = oFile.List(txtCustomer.Tag, gintTravelAgencyBranchID)
                frmFileList.ShowDialog()
                If frmFileList.OkResponse Then
                    isFromDA = True
                    dsPNR = frmFileList.File
                    'Se agrega un parametro 1 para reconocer que es una factura Existente o 
                    '2 si se necesita recargar el encabezado, 3 caso de Item para no recargar la TRM 12/04/2010
                    'PopulateDetails(2)
                    PopulateDetailsExped(2)
                    'Cuando viene mas de 1 exped. se reestablece el encabezado por defecto del cliente
                    If dsPNR.Tables(0).Rows.Count > 1 Then

                        PopulateCustomer()

                        Dim dsData As New DataSet
                        dsData = gListAllDestinations()

                        Me.cbodestination.DataSource = Nothing
                        Me.cbodestination.Items.Clear()
                        Me.cbodestination.DataSource = dsData.Tables(0)
                        Me.cbodestination.DisplayMember = "Name"
                        Me.cbodestination.ValueMember = "ID"
                        Me.cbodestination.SelectedValue = 0

                        Me.cboSalesType.DataSource = Nothing
                        Me.cboSalesType.Items.Clear()
                        Me.cboSalesType.DataSource = dsData.Tables(1)
                        Me.cboSalesType.DisplayMember = "Name"
                        Me.cboSalesType.ValueMember = "ID"
                        Me.cboSalesType.SelectedValue = 0

                    End If

                    FromFile = True
                    'cmdFile.Enabled = False
                    cmdAddItem.Enabled = True

                End If


            Catch ex As Exception
                FromFile = False
                Dim exe As New IntegraExceptions.clsException
                exe.SaveException(ex.Message.ToString, ex.StackTrace, System.Reflection.MethodInfo.GetCurrentMethod.Name, "", ex.Source.ToString)

                MessageBox.Show("Imposible Traer listado. Debe seleccionar el encabezado del Expediente", "Expedientes", MessageBoxButtons.OK)
            End Try
        End Sub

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

        Private Sub cmdPrintInvoice_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdPrintInvoice.Click

            ''''' 1

            Dim enResult As Windows.Forms.DialogResult
            Dim ofrmPrintInvoice As frmPrintInvoiceRange
            Dim invoiceId As Integer
            Dim InvoiceNumber As String
            Dim dr() As DataRow
            Dim DocId As Integer
            Dim decMonto As Decimal
            Dim strIataCoin As String
            Dim AgyBranchId As String
            Dim ImpOrg As Boolean

            ImpOrg = Me.chkOriginal.CheckState
            If grdListInvoice.VisibleRowCount > 0 Then

                enResult = MessageBox.Show("Desea imprimir un rango de facturas?" & vbNewLine &
                   "En caso contrario se imprimira la factura actual", "Impresion Facturas", MessageBoxButtons.YesNo, MessageBoxIcon.Question)


                If enResult = DialogResult.Yes Then 'Rango de Datos

                    ofrmPrintInvoice = New frmPrintInvoiceRange
                    ofrmPrintInvoice.ShowDialog()

                    If ofrmPrintInvoice.Ok Then

                        '' con rango nunca se imprime factura resumida
                        PrintInvoice(ofrmPrintInvoice.InitialNumber, ofrmPrintInvoice.EndNumber,
                            ofrmPrintInvoice.Report, ofrmPrintInvoice.cboInvoiceFormat.SelectedValue, ofrmPrintInvoice.strSp, gintTravelAgencyBranchID, ImpOrg, ofrmPrintInvoice.Prefix)

                    End If

                Else 'Factura Especifica

                    '' solo aqui es posible imprimir la f. resumida
                    '' seleccionada por la grilla sin rango y no generada en el momento
                    '' de la facturación
                    If Not IsNothing(grdListInvoice.CurrentCell) Then
                        InvoiceNumber = grdListInvoice.Item(grdListInvoice.CurrentCell.RowNumber, 0)
                        decMonto = grdListInvoice.Item(grdListInvoice.CurrentCell.RowNumber, 5)
                        strIataCoin = grdListInvoice.Item(grdListInvoice.CurrentCell.RowNumber, 4)
                        dr = dsInvoice.Tables(0).Select("InvoiceNumber='" & InvoiceNumber & "'")
                        AgyBranchId = grdListInvoice.Item(grdListInvoice.CurrentCell.RowNumber, 8)
                        MontoLetras = ValorLetras(decMonto, strIataCoin)

                        If dr.GetLength(0) > 0 Then


                            ofrmPrintInvoice = New frmPrintInvoiceRange

                            With ofrmPrintInvoice
                                .InitialNumber = InvoiceNumber
                                .txtFromNumber.ReadOnly = True
                                .EndNumber = InvoiceNumber
                                .txttoNumber.ReadOnly = True
                            End With


                            ofrmPrintInvoice.Refresh()
                            ofrmPrintInvoice.ShowDialog()

                            If ofrmPrintInvoice.Ok Then
                                If GetTypeInvoice(dr(0).Item("InvoiceId")) = 1 Then
                                    Me.tipo = 1
                                    PrintInvoice(CInt(dr(0).Item("InvoiceId")), MontoLetras, ImpOrg)
                                Else
                                    Me.tipo = 0
                                    PrintInvoice(ofrmPrintInvoice.InitialNumber, ofrmPrintInvoice.EndNumber,
                                      ofrmPrintInvoice.Report, ofrmPrintInvoice.cboInvoiceFormat.SelectedValue, ofrmPrintInvoice.strSp, AgyBranchId, ImpOrg, ofrmPrintInvoice.Prefix)
                                End If

                            End If

                        End If

                    Else

                        MessageBox.Show("No se encontro una factura seleccionada", "Impresion Facturas", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)

                    End If

                End If

            End If



        End Sub

        Private Sub dtpInvoiceDate_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dtpInvoiceDate.ValueChanged
            If Not IsNothing(objCustomer) Then
                dtpInvoiceExpiration.Value = DateAdd(DateInterval.Day, objCustomer.FirstVigency, dtpInvoiceDate.Value)
            End If
            If cboCoin.Text = "USD" Then
                loadTRM(cboCoin.Text)
                TRM = txtTMR.Text
            Else
                loadTRM(DOLARES)
                TRM = txtTMR.Text
                'loadTRM(cboCoin.Text)
            End If

        End Sub

        Private Sub cmdDeleteItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdDeleteItem.Click
            Try
                If grdInvoiceDetails.VisibleRowCount > 0 Then
                    Dim dr As DataRow
                    Dim drows() As DataRow
                    Dim element As Int32

                    If Not IsNothing(grdInvoiceDetails.CurrentCell) Then
                        dr = dsPNR.Tables("FileDetails").Rows(grdInvoiceDetails.CurrentCell.RowNumber)
                        element = dr.Item("Element")


                        'Elimini SecondTicket Asociados
                        drows = dsPNR.Tables("SecondTicket").Select("Element=" & element)
                        'Elimino Ticket asociados
                        For Each dr In drows
                            dsPNR.Tables("SecondTicket").Rows.Remove(dr)
                        Next


                        drows = dsPNR.Tables("Ticket").Select("Element=" & element)
                        'Elimino Ticket asociados
                        For Each dr In drows
                            RealeaseAssociatedTicket(dr)
                            dsPNR.Tables("Ticket").Rows.Remove(dr)
                        Next

                        drows = dsPNR.Tables("FileDetails").Select("Element=" & element)
                        'Elimino File Detail asociado
                        For Each dr In drows
                            dsPNR.Tables("FileDetails").Rows.Remove(dr)
                        Next
                        drows = dsPNR.Tables("FileTaxes").Select("Element=" & element)
                        'Elimino Impuestos asociados
                        For Each dr In drows
                            dsPNR.Tables("FileTaxes").Rows.Remove(dr)
                        Next

                        drows = dsPNR.Tables("Payments").Select("Element=" & element)
                        'Elimino Pagos asociados
                        For Each dr In drows
                            dsPNR.Tables("Payments").Rows.Remove(dr)
                        Next


                        drows = dsPNR.Tables("Itinerary").Select("Element=" & element)
                        'Elimino Itinerary asociados
                        For Each dr In drows
                            dsPNR.Tables("Itinerary").Rows.Remove(dr)
                        Next
                    End If
                    'Se agrega un parametro 1 para reconocer que es una factura Existente o 
                    '2 si se necesita recargar el encabezado, 3 caso de Item para no recargar la TRM 12/04/2010
                    PopulateDetails(1)
                End If
            Catch ex As Exception
                MsgBox("Seleccione el Item a Eliminar", MsgBoxStyle.Information, "Ventas")
            End Try

        End Sub

        Private Function RealeaseAssociatedTicket(ByVal dr As DataRow)
            'libero Tiquete si existe
            Dim oTicket As New clsTicket
            Dim INPROCESS As Integer = 5
            Dim drowsTemp() As DataRow
            Dim drFDetails() As DataRow
            Dim SubProductType As Integer

            oTicket.SupplierId = dr.Item("SupplierId")
            oTicket.Serie = dr.Item("SerieNumber")
            oTicket.UDLFileName = gstrBackOfficeUDLName
            oTicket.Number = dr.Item("TicketNumber")

            drFDetails = dsPNR.Tables("FileDetails").Select("Element=" & dr.Item("Element"))
            If drFDetails.GetLength(0) > 0 Then
                drowsTemp = dsProducts.Tables(PRODUCTS).Select("Id=" & drFDetails(0).Item("ProductId"))
                SubProductType = drowsTemp(0).Item("ProductTypeId")
                If SubProductType = 1 Then
                    oTicket.National = True
                ElseIf SubProductType = 7 Then
                    oTicket.National = False
                Else
                    oTicket.Voucher = True
                End If


            End If

            oTicket.TravelAgencyBranchID = gintTravelAgencyBranchID
            If oTicket.LockTicket(INPROCESS) Then
                If oTicket.Id <> 0 Then ' obtengo el id
                    oTicket.ReleaseTicket()
                End If
            End If
            'fin liberacion tkt

        End Function

        Private Sub createReference()
            ''Log

            'Dim Sd As String = String.Empty
            'Sd = System.Configuration.ConfigurationManager.AppSettings("SD")
            'If (Sd <> "BACT") Then

            '    If ValidateAgentSalesMan() = True Then

            '        If verifyMount1() = True Then
            '            SaveReference = True
            '            Call Bill(SaveReference)
            '        Else
            '            Exit Sub
            '        End If

            '    Else
            '        Exit Sub
            '    End If

            '    FromFile = False
            'Else
            '    MessageBox.Show("Error  al generar el documento – Valide su configuración", "Expedientes", MessageBoxButtons.OK)
            '    RaiseEvent Desechar(Me.tagID)
            '    Me.Dispose()
            'End If
            createReference()
        End Sub

        Private Sub cmdReference_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdReference.Click
            'Log

            Dim cantidadMaxItemsXFactura As Integer
            cantidadMaxItemsXFactura = Convert.ToInt32(ConfigurationManager.AppSettings("cantidadMaxItemsXFactura"))


            If dsPNR.Tables("FileDetails").Rows.Count > cantidadMaxItemsXFactura Then

                MsgBox("De acuerdo a las últimas regulaciones de la DIAN no se puede generar facturas de mas de " & cantidadMaxItemsXFactura & " Items")
                Exit Sub
            End If



            Dim Sd As String = String.Empty
            Sd = System.Configuration.ConfigurationManager.AppSettings("SD")
            If (Sd <> "BACT") Then

                If ValidateAgentSalesMan() = True Then

                    If verifyMount1() = True Then
                        SaveReference = True
                        If Not Bill(SaveReference) Then
                            ' ' ClearForm()
                            Exit Sub
                        End If
                    Else
                        Exit Sub
                    End If

                Else
                    Exit Sub
                End If

                FromFile = False
            Else
                MessageBox.Show("Error  al generar el documento – Valide su configuración", "Expedientes", MessageBoxButtons.OK)
                Me.Dispose()

                RaiseEvent Desechar(Me.tagID)
                Me.Dispose()
            End If

        End Sub

        Private Sub CreateFile()
            'Log

            Dim Sd As String = String.Empty
            Sd = System.Configuration.ConfigurationManager.AppSettings("SD")
            If (Sd <> "BACT") Then

                If ValidateAgentSalesMan() = False Then
                    FromFile = False
                    Exit Sub
                End If


                If verifyMount1() = True Then
                    Dim intTotal As Int64
                    Dim i As Integer
                    Dim intFareTotal As Int64
                    Dim drDetail As DataRow
                    Dim bSaveFile As Boolean
                    Dim bSaveInvoice As Boolean
                    Dim mstrMessage As String
                    Dim oInvoice As New Billing.clsInvoice
                    Dim datClosingDate As Date
                    Dim result As DialogResult
                    result = MessageBox.Show("Se dispone a generar un Expediente. Desea continuar?", "Expediente", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                    If result = DialogResult.No Then Exit Sub

                    If cboAgent.Text = "" Then
                        MessageBox.Show("Debe seleccionar Tiqueteador", "Nota de Venta", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Exit Sub
                    End If
                    oInvoice.UdlFileName = gstrBackOfficeUDLName
                    oInvoice.TravelAgencyBranchId = gintTravelAgencyBranchID

                    'CAMBIO ANGELINA
                    'oInvoice.TravelAgencyBranchId = gintTravelAgencyID


                    If dsPNR.Tables("FileDetails").Rows.Count = 0 Then
                        MessageBox.Show("No se encontraron detalles para el Expediente", "Facturacion", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Exit Sub
                    End If

                    bSaveFile = True
                    For Each drDetail In dsPNR.Tables("FileDetails").Rows
                        If bLoadCCenter Then
                            If drDetail.Item("CostCenterDesc") = "-" Then
                                bSaveFile = False
                                mstrMessage = "Debe asignar el centro de Costo"
                            End If
                        End If
                        If bLoadEmployeeId Then
                            If drDetail.Item("EmployeeIdDesc") = "-" Then
                                bSaveFile = False
                                mstrMessage = "Debe asignar el Id del Empleado"
                            End If
                        End If
                        If (drDetail.Item("ProductId") = 3) Or (drDetail.Item("ProductId") = 4) Then
                            If bLoadReasonCode Then
                                If drDetail.Item("ReasonCodeDesc") = "-" Then
                                    bSaveFile = False
                                    mstrMessage = "Debe asignar el Reason Code"
                                End If
                            End If
                        End If
                    Next

                    'Valido que todos los tkts esten en el Stock
                    If Not ValidateStockTikets() Then Exit Sub

                    If dsPNR Is Nothing Then
                        MessageBox.Show("No se encontraron Items para el Expediente", "Facturacion", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        bSaveInvoice = False
                    Else

                        If bSaveFile Then
                            ReDim File(FileIdIndex)
                            'oTravelFile.Customer = objCustomer
                            'oTravelFile.FileStructure = dsPNR
                            'oTravelFile.UdlFileName = gstrBackOfficeUDLName

                            oTravelFile.Customer = objCustomer
                            oTravelFile.UdlFileName = gstrBackOfficeUDLName

                            dsPNR.Tables("File").Rows(0).Item("CoinIATACode") = cboCoin.SelectedItem
                            dsPNR.Tables("File").Rows(0).Item("Observation") = txtObservations.Text
                            dsPNR.Tables("File").Rows(0).Item("EmpAgentId") = cboAgent.SelectedValue
                            dsPNR.Tables("File").Rows(0).Item("EmpSalesmanId") = cboSalesMan.SelectedValue
                            dsPNR.Tables("File").Rows(0).Item("SalesTypeId") = cboSalesType.SelectedValue
                            dsPNR.Tables("File").Rows(0).Item("DestinationID") = cbodestination.SelectedValue
                            dsPNR.Tables("File").Rows(0).Item("ConditionOfSale") = cboConditionOfSale.Text
                            If txtServiceOrder.Enabled = True Then
                                dsPNR.Tables("File").Rows(0).Item("ServiceOrder") = txtServiceOrder.Text
                            End If

                            For cont As Integer = 0 To dsPNR.Tables("FileDetails").Rows.Count - 1
                                dsPNR.Tables("FileDetails").Rows(cont).Item("DestinationID") = cbodestination.SelectedValue
                                dsPNR.Tables("FileDetails").Rows(cont).Item("TMR") = txtTMR.Text
                            Next

                            dsPNR.Tables("FileDetails").Rows(0).Item("DestinationID") = cbodestination.SelectedValue

                            oTravelFile.FileStructure = dsPNR

                            If oTravelFile.Save(gstrUsuario) Then
                                MessageBox.Show("Expediente Creado", "Expediente", MessageBoxButtons.OK, MessageBoxIcon.Information)
                                ClearForm()
                                NewItem()
                            End If
                        Else
                            MessageBox.Show("No se puede Almacenar el Expediente" & vbNewLine & mstrMessage, "Expediente", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        End If
                    End If
                Else
                    Exit Sub
                End If
                FromFile = False
            Else
                MessageBox.Show("Error  al generar el documento – Valide su configuración", "Expedientes", MessageBoxButtons.OK)
                RaiseEvent Desechar(Me.tagID)
                Me.Dispose()
            End If
        End Sub

        Private Sub cmdFile_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdFile.Click
            ''Log

            'Dim Sd As String = String.Empty
            'Sd = System.Configuration.ConfigurationManager.AppSettings("SD")
            'If (Sd <> "BACT") Then
            '    If ValidateAgentSalesMan() = False Then
            '        FromFile = False
            '        Exit Sub
            '    End If
            '    If verifyMount1() = True Then
            '        Dim intTotal As Int64
            '        Dim i As Integer
            '        Dim intFareTotal As Int64
            '        Dim drDetail As DataRow
            '        Dim bSaveFile As Boolean
            '        Dim bSaveInvoice As Boolean
            '        Dim mstrMessage As String
            '        Dim oInvoice As New Billing.clsInvoice
            '        Dim datClosingDate As Date
            '        Dim result As DialogResult
            '        result = MessageBox.Show("Se dispone a generar un Expediente. Desea continuar?", "Expediente", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            '        If result = DialogResult.No Then Exit Sub
            '        If cboAgent.Text = "" Then
            '            MessageBox.Show("Debe seleccionar Tiqueteador", "Nota de Venta", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            '            Exit Sub
            '        End If
            '        oInvoice.UdlFileName = gstrBackOfficeUDLName
            '        oInvoice.TravelAgencyBranchId = gintTravelAgencyBranchID
            '        'CAMBIO ANGELINA
            '        'oInvoice.TravelAgencyBranchId = gintTravelAgencyID
            '        If dsPNR.Tables("FileDetails").Rows.Count = 0 Then
            '            MessageBox.Show("No se encontraron detalles para el Expediente", "Facturacion", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            '            Exit Sub
            '        End If

            '        bSaveFile = True
            '        For Each drDetail In dsPNR.Tables("FileDetails").Rows
            '            If bLoadCCenter Then
            '                If drDetail.Item("CostCenterDesc") = "-" Then
            '                    bSaveFile = False
            '                    mstrMessage = "Debe asignar el centro de Costo"
            '                End If
            '            End If
            '            If bLoadEmployeeId Then
            '                If drDetail.Item("EmployeeIdDesc") = "-" Then
            '                    bSaveFile = False
            '                    mstrMessage = "Debe asignar el Id del Empleado"
            '                End If
            '            End If
            '            If (drDetail.Item("ProductId") = 3) Or (drDetail.Item("ProductId") = 4) Then
            '                If bLoadReasonCode Then
            '                    If drDetail.Item("ReasonCodeDesc") = "-" Then
            '                        bSaveFile = False
            '                        mstrMessage = "Debe asignar el Reason Code"
            '                    End If
            '                End If
            '            End If
            '        Next

            '        'Valido que todos los tkts esten en el Stock
            '        If Not ValidateStockTikets() Then Exit Sub

            '        If dsPNR Is Nothing Then
            '            MessageBox.Show("No se encontraron Items para el Expediente", "Facturacion", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            '            bSaveInvoice = False
            '        Else

            '            If bSaveFile Then
            '                ReDim File(FileIdIndex)
            '                'oTravelFile.Customer = objCustomer
            '                'oTravelFile.FileStructure = dsPNR
            '                'oTravelFile.UdlFileName = gstrBackOfficeUDLName

            '                oTravelFile.Customer = objCustomer
            '                oTravelFile.UdlFileName = gstrBackOfficeUDLName

            '                dsPNR.Tables("File").Rows(0).Item("CoinIATACode") = cboCoin.SelectedItem
            '                dsPNR.Tables("File").Rows(0).Item("Observation") = txtObservations.Text
            '                dsPNR.Tables("File").Rows(0).Item("EmpAgentId") = cboAgent.SelectedValue
            '                dsPNR.Tables("File").Rows(0).Item("EmpSalesmanId") = cboSalesMan.SelectedValue
            '                dsPNR.Tables("File").Rows(0).Item("SalesTypeId") = cboSalesType.SelectedValue
            '                dsPNR.Tables("File").Rows(0).Item("DestinationID") = cbodestination.SelectedValue

            '                If txtServiceOrder.Enabled = True Then
            '                    dsPNR.Tables("File").Rows(0).Item("ServiceOrder") = txtServiceOrder.Text
            '                End If

            '                For cont As Integer = 0 To dsPNR.Tables("FileDetails").Rows.Count - 1
            '                    dsPNR.Tables("FileDetails").Rows(cont).Item("DestinationID") = cbodestination.SelectedValue
            '                    dsPNR.Tables("FileDetails").Rows(cont).Item("TMR") = txtTMR.Text
            '                Next

            '                dsPNR.Tables("FileDetails").Rows(0).Item("DestinationID") = cbodestination.SelectedValue

            '                oTravelFile.FileStructure = dsPNR

            '                If oTravelFile.Save(gstrUsuario) Then
            '                    MessageBox.Show("Expediente Creado", "Expediente", MessageBoxButtons.OK, MessageBoxIcon.Information)
            '                   ' ClearForm()
            '                    NewItem()
            '                End If
            '            Else
            '                MessageBox.Show("No se puede Almacenar el Expediente" & vbNewLine & mstrMessage, "Expediente", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            '            End If
            '        End If
            '    Else
            '        Exit Sub
            '    End If
            '    FromFile = False
            'Else
            '    MessageBox.Show("Error  al generar el documento – Valide su configuración", "Expedientes", MessageBoxButtons.OK)
            '    Me.Dispose()
            'End If
            CreateFile()

        End Sub

        'Private Sub frmInvoice_Closing(ByVal sender As Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles MyBase.Closing
        '    Dim dr As DataRow

        '    For Each dr In dsPNR.Tables("Ticket").Rows
        '        RealeaseAssociatedTicket(dr)
        '    Next
        'End Sub

        Private Sub btnOtraSuc_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
            Dim ImpFacOtraSuc As New frmPrintInvoiceTravelAgencyBranch
            ImpFacOtraSuc.Show()
        End Sub

        Private Sub txtTMR_KeyPress(sender As Object, e As System.Windows.Forms.KeyPressEventArgs) Handles txtTMR.KeyPress
            CharOnly(e)
            'If Not IsNumeric(e.KeyChar) Then
            '    e.Handled = True
            'End If
        End Sub

        Private Sub txtTMR_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtTMR.TextChanged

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

        Private Sub txtTMR_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtTMR.LostFocus
            If IsNumeric(txtTMR.Text) Then
                txtTMR.Text = Format(CDec(txtTMR.Text), "###,###,###.00")

            End If
        End Sub

        Private Sub dtpInvoiceExpiration_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles dtpInvoiceExpiration.Validated
            If Format(dtpInvoiceExpiration.Value, "yyyy/MM/dd") < Format(dtpInvoiceDate.Value, "yyyy/MM/dd") Then
                MsgBox("Fecha de vencimiento menor que fecha de factura verifique", MsgBoxStyle.Exclamation, "Facturas")
                dtpInvoiceExpiration.Focus()
            End If
        End Sub

        Private Sub grdListInvoice_Navigate(ByVal sender As System.Object, ByVal ne As System.Windows.Forms.NavigateEventArgs) Handles grdListInvoice.Navigate

        End Sub

        Private Sub grdInvoiceDetails_KeyDown(sender As Object, e As System.Windows.Forms.KeyEventArgs) Handles grdInvoiceDetails.KeyDown
            Try
                If e.KeyData = System.Windows.Forms.Keys.Control + System.Windows.Forms.Keys.C Then


                End If
            Catch ex As Exception

            End Try
        End Sub

        Private Sub grdInvoiceDetails_Navigate(ByVal sender As System.Object, ByVal ne As System.Windows.Forms.NavigateEventArgs) Handles grdInvoiceDetails.Navigate

        End Sub

        Private Sub tabList_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles tabList.Click

        End Sub

        Private Sub btnExportar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnExportar.Click
            Dim _enableOnlyPdf As Boolean = True
            Try
                If (_enableOnlyPdf) Then
                    Dim rptSource As CrystalDecisions.CrystalReports.Engine.ReportDocument
                    rptSource = PrintViewer.ReportSource
                    rptSource.ExportOptions.ExportFormatType = ExportFormatType.PortableDocFormat
                    PrintViewer.ReportSource = rptSource
                    Dim savePdfDialog As New SaveFileDialog
                    savePdfDialog.Filter = "Formato Pdf|*.pdf"
                    If (savePdfDialog.ShowDialog() = DialogResult.OK) And (savePdfDialog.FileName.Trim().Length <> 0) Then
                        Dim fileName As String = savePdfDialog.FileName
                        If (fileName.IndexOf("pdf") = -1) Then
                            fileName = fileName & ".pdf"
                        End If

                        rptSource.ExportToDisk(ExportFormatType.PortableDocFormat, fileName)
                        MessageBox.Show("Exportacion Completa", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)

                    End If
                Else
                    Me.PrintViewer.ExportReport()
                End If

            Catch ex As Exception
                Dim exe As New IntegraExceptions.clsException
                exe.SaveException(ex.Message.ToString, ex.StackTrace.ToString, System.Reflection.MethodInfo.GetCurrentMethod.Name, "", ex.Source.ToString)

                MessageBox.Show("Imposible Exportar Reporte", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try
        End Sub

        Public Function verifyServiceOrderExists() As Boolean
            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            Dim dsServiceOrder As DataSet

            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.SPName = "sp_VerifyServiceOrderExists"

            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            oParametro1 = New Collection
            AdiParameter("@intTABId", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)
            AdiParameter("@intcustomerId", DbType.Int32, txtCustomer.Tag, ParameterDirection.Input)
            AdiParameter("@strServiceOrder", DbType.String, txtServiceOrder.Text, ParameterDirection.Input)

            dsServiceOrder = New DataSet
            Try
                If objDatabase.ExecuteSP(oParametro1) Then
                    dsServiceOrder = objDatabase.Dataset
                    If dsServiceOrder.Tables(0).Rows.Count > 0 Then
                        Return True
                    Else
                        Return False
                    End If
                End If
            Catch ex As Exception
                MessageBox.Show("Imposible validar la existencia de la orden de servicio", "Error de Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Dim exe As New IntegraExceptions.clsException
                exe.SaveException(ex.Message.ToString, ex.StackTrace.ToString, System.Reflection.MethodInfo.GetCurrentMethod.Name, "", ex.Source.ToString)

                Return False
            End Try

            'Return BillTA

        End Function

        Private Sub Button1_Click(sender As System.Object, e As System.EventArgs) Handles Button1.Click
            ''''' 1

            Dim enResult As Windows.Forms.DialogResult
            Dim ofrmPrintInvoice As frmPrintInvoiceRange
            Dim invoiceId As Integer
            Dim InvoiceNumber As String
            Dim dr() As DataRow
            Dim DocId As Integer
            Dim decMonto As Decimal
            Dim strIataCoin As String
            Dim AgyBranchId As String
            Dim ImpOrg As Boolean
            Dim Prefix As String
            ImpOrg = Me.chkOriginal.CheckState

            If grdListInvoice.VisibleRowCount > 0 Then
                'Prefix = setPrefix(gintTravelAgencyBranchID)
                enResult = MessageBox.Show("Desea imprimir un rango de facturas?" & vbNewLine &
                   "En caso contrario se imprimira la factura actual", "Impresion Facturas", MessageBoxButtons.YesNo, MessageBoxIcon.Question)


                If enResult = DialogResult.Yes Then 'Rango de Datos
                    'CJAramillo 21/02/2019 - Se tiene en cuenta el prefijo de la sucursal para los rangos
                    Prefix = setPrefix(gintTravelAgencyBranchID, CInt(IIf(gMContingency = 0, 1, 82)))
                    ofrmPrintInvoice = New frmPrintInvoiceRange
                    ofrmPrintInvoice.EjecutarAutomatico = False
                    With ofrmPrintInvoice
                        .txtPefijo.Text = Prefix
                        .Prefix = Prefix
                    End With
                    ofrmPrintInvoice.ShowDialog()

                    If ofrmPrintInvoice.Ok Then

                        '' con rango nunca se imprime factura resumida
                        PrintInvoice(ofrmPrintInvoice.InitialNumber, ofrmPrintInvoice.EndNumber,
                            ofrmPrintInvoice.Report, ofrmPrintInvoice.cboInvoiceFormat.SelectedValue, ofrmPrintInvoice.strSp, gintTravelAgencyBranchID, ImpOrg, ofrmPrintInvoice.Prefix)

                    End If

                Else 'Factura Especifica
                    Prefix = grdListInvoice.Item(grdListInvoice.CurrentCell.RowNumber, 10).ToString()
                    '' solo aqui es posible imprimir la f. resumida
                    '' seleccionada por la grilla sin rango y no generada en el momento
                    '' de la facturación
                    If Not IsNothing(grdListInvoice.CurrentCell) Then
                        'InvoiceNumber = Replace(grdListInvoice.Item(grdListInvoice.CurrentCell.RowNumber, 0).ToString(), Prefix, "")
                        InvoiceNumber = grdListInvoice.Item(grdListInvoice.CurrentCell.RowNumber, 0).ToString().Substring(Prefix.Length)
                        decMonto = grdListInvoice.Item(grdListInvoice.CurrentCell.RowNumber, 5)
                        strIataCoin = grdListInvoice.Item(grdListInvoice.CurrentCell.RowNumber, 4)
                        dr = dsInvoice.Tables(0).Select("InvoiceNumber='" & grdListInvoice.Item(grdListInvoice.CurrentCell.RowNumber, 0) & "'")
                        AgyBranchId = grdListInvoice.Item(grdListInvoice.CurrentCell.RowNumber, 8)
                        MontoLetras = ValorLetras(decMonto, strIataCoin)

                        If dr.GetLength(0) > 0 Then


                            ofrmPrintInvoice = New frmPrintInvoiceRange

                            With ofrmPrintInvoice
                                .InitialNumber = InvoiceNumber
                                .txtFromNumber.ReadOnly = True
                                .EndNumber = InvoiceNumber
                                .txttoNumber.ReadOnly = True
                                .txtPefijo.Text = Prefix
                                .txtPefijo.ReadOnly = True
                                .Prefix = Prefix
                            End With


                            ofrmPrintInvoice.Refresh()
                            ofrmPrintInvoice.ShowDialog()

                            If ofrmPrintInvoice.Ok Then
                                If GetTypeInvoice(dr(0).Item("InvoiceId")) = 1 Then
                                    Me.tipo = 1
                                    PrintInvoice(CInt(dr(0).Item("InvoiceId")), MontoLetras, ImpOrg)
                                Else
                                    Me.tipo = 0
                                    PrintInvoice(ofrmPrintInvoice.InitialNumber, ofrmPrintInvoice.EndNumber,
                                    ofrmPrintInvoice.Report, ofrmPrintInvoice.cboInvoiceFormat.SelectedValue, ofrmPrintInvoice.strSp, AgyBranchId, ImpOrg, ofrmPrintInvoice.Prefix)
                                End If

                            End If

                        End If

                    Else

                        MessageBox.Show("No se encontro una factura seleccionada", "Impresion Facturas", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)

                    End If

                End If

            End If

        End Sub

        Private Function ValidateToPrint(ByVal initnumber As String, ByVal finalnumber As String, ByVal travelBranchid As String, ByVal pref As String) As Boolean
            Dim clsInv As New Billing.clsInvoice With {
                .UdlFileName = gstrBackOfficeUDLName
            }
            Dim res As Boolean = True
            Dim ds_error_states As DataSet
            Dim message As String = ""
            ds_error_states = clsInv.ValidateToPrint(initnumber, finalnumber, travelBranchid, pref)
            If ds_error_states.Tables(0).Rows.Count > 0 Then
                For Each dr As DataRow In ds_error_states.Tables(0).Rows
                    message += dr("InvoiceNumber").ToString() + ", "
                Next
                MsgBox("No es posible visualizar el(/los) documento(/s) " + message + " documento(/s) sin respuesta")
                res = False
            End If

            Return res
        End Function


#Region "Cjaramillo Se incluye la impresion"
        ''' <summary>
        ''' Genera la representacion grafica de la nota
        ''' </summary>
        ''' <param name="IdNote"></param>
        ''' <param name="otConcep"></param>
        ''' <param name="MontoLetras"></param>
        ''' <param name="PDF"></param>
        ''' <returns></returns>
        Private Function PrintNote(ByVal IdNote As String, ByVal otConcep As String, ByVal MontoLetras As String, Optional ByVal PDF As Boolean = False) As Boolean
            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            Dim rptReport As New Integra_Report.Integra_report.ReportDocument
            Dim oCrParam As New CrystalDecisions.Shared.ParameterField
            Dim MyTable As CrystalDecisions.CrystalReports.Engine.Table
            Dim myLogin As CrystalDecisions.Shared.TableLogOnInfo
            Dim oNotesToQR As New Billing.clsNote
            If ValidateToPrint(IdNote, gintTravelAgencyBranchID) Then


                oNotesToQR.UdlFileName = gstrBackOfficeUDLName
                oNotesToQR.createQRtoprint(IdNote, IdNote, gintTravelAgencyBranchID)

                'application.LocalUserAppDataPath
                'loadQRInfo(IdNote, gintTravelAgencyBranchID)
                Try
                    Select Case otConcep
                        Case "Otras notas crédito"
                            If System.IO.File.Exists(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Notes\OtherNotes.rpt") Then

                                rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Notes\OtherNotes.rpt")

                                rptReport.SetParameterValue("NotaInicial", IdNote)
                                rptReport.SetParameterValue("NotaFinal", IdNote)
                                rptReport.SetParameterValue("BranchID", gintTravelAgencyBranchID)
                                rptReport.SetParameterValue("Original", True)
                                rptReport.SetParameterValue("Manual", True)
                                rptReport.SetParameterValue("picturePath", Directory.GetCurrentDirectory().ToString() & "\CodeQR\CodeQR")
                                rptReport.SetParameterValue("prefix", "' '")
                            Else
                                Return False
                            End If


                        Case "Otras notas débito"
                            If System.IO.File.Exists(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\notes\OtherNotesD.rpt") Then
                                rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\notes\OtherNotesD.rpt")
                                rptReport.SetParameterValue("NotaInicial", IdNote)
                                rptReport.SetParameterValue("NotaFinal", IdNote)
                                rptReport.SetParameterValue("BranchID", gintTravelAgencyBranchID)
                                rptReport.SetParameterValue("Original", True)
                                rptReport.SetParameterValue("Manual", True)
                                rptReport.SetParameterValue("picturePath", Directory.GetCurrentDirectory().ToString() & "\CodeQR\CodeQR")
                                rptReport.SetParameterValue("prefix", "' '")
                            Else
                                Return False
                            End If

                        Case "Notas"
                            If System.IO.File.Exists(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\notes\NoteRefund.rpt") Then
                                rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\notes\NoteRefund.rpt")
                                rptReport.SetParameterValue("NotaInicial", IdNote)
                                rptReport.SetParameterValue("NotaFinal", IdNote)
                                rptReport.SetParameterValue("BranchID", gintTravelAgencyBranchID)
                                rptReport.SetParameterValue("Original", True)
                                rptReport.SetParameterValue("Manual", True)
                                rptReport.SetParameterValue("picturePath", Directory.GetCurrentDirectory().ToString() & "\CodeQR\CodeQR")
                                rptReport.SetParameterValue("prefix", "' '")
                            Else
                                Return False
                            End If
                    End Select
                    '''''If otConcep = "Otras notas crédito" Then
                    '''''rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\OtherNotes.rpt")
                    '''''Else
                    '''''rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\NoteRefund.rpt")
                    '''''End If
                    '''''rptReport.SetParameterValue("NoteId", IdNote)
                    '''''rptReport.SetParameterValue("NoteIdDetail", IdNote)
                    '''Anterior rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\NoteRefund.rpt")
                    '''Anterior rptReport.SetParameterValue("NoteId", IdNote)
                    '''Anterior rptReport.SetParameterValue("NoteIdDetail", IdNote)
                Catch ex As Exception
                    MessageBox.Show("Imposible Generar Reporte", "Notas Crédito", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End Try

                For Each MyTable In rptReport.Database.Tables
                    myLogin = MyTable.LogOnInfo
                    myLogin.ConnectionInfo.Password = gstrDBPassword
                    myLogin.ConnectionInfo.UserID = gstrDBUser
                    MyTable.ApplyLogOnInfo(myLogin)
                Next

                Dim random As Random = New Random()

                Dim objfrmReportView As frmReportView1
                objfrmReportView = New frmReportView1
                objfrmReportView.Source = rptReport
                objfrmReportView.EnableOnlyPdf = True
                objfrmReportView.GenerarPDF = PDF
                objfrmReportView.FileNameEB = IdNote.ToString() + "_" + random.Next(0, 1000000).ToString()
                'objfrmReportView.Parameters = rptReport.ParameterFields
                objfrmReportView.Show()
                PDFFileNote = objfrmReportView.GetPDFFile()

                objfrmReportView.Close()
                objfrmReportView.Dispose()


                objDatabase = New DataBaseCompV2.clsDbOperation
                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objDatabase.SPName = "SP_InsertPrintNC"
                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
                objParameters = New Collection

                AddParameter("@NoteIni", DbType.String, IdNote, ParameterDirection.Input)
                AddParameter("@NoteFin", DbType.String, IdNote, ParameterDirection.Input)

                If objDatabase.ExecuteSP(objParameters) Then
                    objDatabase = Nothing
                Else
                    MsgBox("Error " &
                           objDatabase.ErrorNumber.ToString &
                           objDatabase.ErrorDescription)
                End If
                Return True
            Else
                Return False
            End If
        End Function

        Private Function ValidateToPrint(idNote As String, gintTravelAgencyBranchID As Integer) As Boolean
            Dim ds As New DataSet
            Dim message As String = ""
            Dim Res As Boolean = True
            Dim clsnotes As New clsNote With {
            .UdlFileName = gstrBackOfficeUDLName
            }
            ds = clsnotes.ValidateNotesPrint(idNote, idNote, gintTravelAgencyBranchID, "")
            If ds.Tables(0).Rows.Count > 0 Then
                message = ds.Tables(0).Rows(0)("NoteNumber").ToString()
                MsgBox("No es posible visualizar el documento " + message + " documento sin respuesta")
                Res = False
            End If

            Return Res
        End Function

        Private Sub frmInvoiceUC_KeyUp(sender As Object, e As KeyEventArgs) Handles Me.KeyUp

        End Sub

        Private Sub gpbCustomer_Enter(sender As Object, e As EventArgs) Handles gpbCustomer.Enter

        End Sub
#End Region
    End Class

End Namespace


