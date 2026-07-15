
Imports DB_Component_V2
Imports CrystalDecisions.CrystalReports.Engine
Imports System.IO ' for the StreamWriter
Imports System.Text ' for the UnicodeEncoding
Imports System.Drawing.Printing
Imports CrystalDecisions.Shared
Imports System.Runtime.InteropServices
Imports System
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports Integra_Report.Integra_report
Imports System.Drawing
Imports BusinessUnit
Imports System.Configuration
Imports System.Text.RegularExpressions

Namespace Accounting
    Public Class frmRegistroNomina
        Inherits IntegraMenuUserC.ucIntegraBase
#Region " Variables de Modulo"
        Private timer As Timer
        Private time_Res As Timer
        Private tipo As Integer = 0
        Private oParametro1 As Collection
        Private mintInvoiceID As Integer
        Private mintRowCount As Integer
        Private oParams As Collection

        Private dsEmployees As DataSet
        Private mobjThridParty As ThirdParties.clsThirdParties

        '' nuevas variables
        Private mdsDeducionesDetails As DataSet
        Private mdsDeduciones As DataSet

        Private mdsdatosEmpleados As DataSet

        Private mdsDevengados As DataSet
        Private mdsNominaEmpleados As DataSet
        Private mdsDevengadosDetails As DataSet


        Private totalDeduciones As Decimal
        Private totalDevengados As Decimal
        Private totalApagar As Decimal

        Private IdEmpleado As String

        Private mesIni As Integer
        Private mesFin As Integer
        Private mesPago As Integer

        Private yearIni As Integer
        Private yearFin As Integer
        Private yearPago As Integer

        Private dsvalidarEmpleado As DataSet
        Private validarEmpleado As Integer
        Dim idNomina As Integer
        Dim docEdicionEmpleado As String
        Dim estadoNomina As String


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
        Public mFileIDs As ArrayList
        Public mstrCustomerIDFromFile As String

        Public Event Desechar(ByVal TagID As Integer)
        Private blnCorrecto As Boolean = True
        Private mblnEsDA As Boolean


        Private mintLoading As Integer

        Private intS As Integer
        Private intA As Integer
        Private mdsEm As New DataSet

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
        Friend WithEvents dgtcType As DataGridTextBoxColumn
        Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
        Private IdPritingInvoice As String
        Friend WithEvents tabInvoice As TabPage
        Friend WithEvents grdDevengados As DataGrid
        Friend WithEvents DataGridTableStyle1 As DataGridTableStyle
        Friend WithEvents DataGridTableStyle3 As DataGridTableStyle
        Friend WithEvents cmdAgregarDevengados As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdEliminarDevengados As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents gpbCustomer As GroupBox
        Friend WithEvents lblAddress As IntegraMenuUserC.uscLabel
        Friend WithEvents Label1 As IntegraMenuUserC.uscLabel
        Friend WithEvents cmdCustomerSearch As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents lblCustomer As IntegraMenuUserC.uscLabel
        Friend WithEvents txtNombreEmpleado As TextBox
        Friend WithEvents txtIdentification As TextBox
        Friend WithEvents txtFechaRegistro As TextBox
        Friend WithEvents dgtcFareWithtaxes As DataGridTextBoxColumn
        Friend WithEvents dgtcFare As DataGridTextBoxColumn
        Friend WithEvents dgtcTitular As DataGridTextBoxColumn
        Friend WithEvents dgtcDocument As DataGridTextBoxColumn
        Friend WithEvents dgtcProduct As DataGridTextBoxColumn
        Friend WithEvents dgtcServiceSupplierName As DataGridTextBoxColumn
        Friend WithEvents dgtbcSupplier As DataGridTextBoxColumn
        Friend WithEvents dgtcReasonCode As DataGridTextBoxColumn
        Friend WithEvents dtgcEmployee As DataGridTextBoxColumn
        Friend WithEvents dgtcCostCenter As DataGridTextBoxColumn
        Friend WithEvents dgtbcTotal As DataGridTextBoxColumn
        Friend WithEvents dgtbcFare As DataGridTextBoxColumn
        Friend WithEvents dgtbcDocument As DataGridTextBoxColumn
        Friend WithEvents dgtcPax As DataGridTextBoxColumn
        Friend WithEvents dgbcBill As DataGridBoolColumn
        Friend WithEvents tabList As TabPage
        Friend WithEvents CheckBox1 As CheckBox
        Friend WithEvents Button1 As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents chkOriginal As CheckBox
        Friend WithEvents cmdPrintInvoice As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents grdListNominaEmpleados As DataGrid
        Friend WithEvents DataGridTableStyle2 As DataGridTableStyle
        Friend WithEvents dgtcTipo As DataGridTextBoxColumn
        Friend WithEvents dgtcPrefix As DataGridTextBoxColumn
        Friend WithEvents dgtcInvoiceId As DataGridTextBoxColumn
        Friend WithEvents dgtcAgyBranchId As DataGridTextBoxColumn
        Friend WithEvents dgtcBranch As DataGridTextBoxColumn
        Friend WithEvents dgtcState As DataGridTextBoxColumn
        Friend WithEvents dgtcValue As DataGridTextBoxColumn
        Friend WithEvents dgtcCoin As DataGridTextBoxColumn
        Friend WithEvents dgtcExpiration As DataGridTextBoxColumn
        Friend WithEvents dgtcDate As DataGridTextBoxColumn
        Friend WithEvents DgtcCustomer As DataGridTextBoxColumn
        Friend WithEvents DgtcNumber As DataGridTextBoxColumn
        Friend WithEvents tabListDetail As TabControl
        Friend WithEvents gpbInvoice As GroupBox
        Friend WithEvents UscLabel5 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtDiasLaborados As TextBox
        Friend WithEvents dtpFechaPago As DateTimePicker
        Friend WithEvents UscLabel4 As IntegraMenuUserC.uscLabel
        Friend WithEvents dtpFechaFin As DateTimePicker
        Friend WithEvents dtpFechaIni As DateTimePicker
        Friend WithEvents lblinvoicedate As IntegraMenuUserC.uscLabel
        Friend WithEvents lblInvoiceExpiration As IntegraMenuUserC.uscLabel
        Friend WithEvents UscLabel3 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtTipoContrato As TextBox
        Friend WithEvents UscLabel2 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtEntidadBancaria As TextBox
        Friend WithEvents UscLabel1 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtMetodoPago As TextBox
        Friend WithEvents grdDeduciones As DataGrid
        Friend WithEvents cmdAgregarDeduciones As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdEliminarDeduciones As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn4 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn5 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn6 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn7 As System.Windows.Forms.DataGridTextBoxColumn

        Friend WithEvents DataGridTextBoxColumn11 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn12 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn13 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn14 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn15 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn16 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn17 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn18 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn19 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn20 As System.Windows.Forms.DataGridTextBoxColumn

        Friend WithEvents DataGridTextBoxColumn21 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn22 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn23 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn24 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn25 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn26 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn27 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn28 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn29 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn30 As System.Windows.Forms.DataGridTextBoxColumn

        Friend WithEvents UscLabel6 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtTotal As TextBox
        Friend WithEvents UscLabel7 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtTotalDeduciones As TextBox
        Friend WithEvents UscLabel8 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtTotalDevengados As TextBox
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
        Friend WithEvents ttAdvanceSearch As System.Windows.Forms.ToolTip
        Friend WithEvents imgListToolBar As System.Windows.Forms.ImageList
        Private MessageDay As String


        '<System.Diagnostics.DebuggerStepThrough()>
        Private Sub InitializeComponent()
            Me.components = New System.ComponentModel.Container()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmRegistroNomina))
            Me.imgListToolBar = New System.Windows.Forms.ImageList(Me.components)
            Me.ttAdvanceSearch = New System.Windows.Forms.ToolTip(Me.components)
            Me.cmdCustomerSearch = New IntegraMenuUserC.uscIntegraBoton()
            Me.tabInvoice = New System.Windows.Forms.TabPage()
            Me.grdDevengados = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn12 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn13 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn14 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn15 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn16 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn17 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn18 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn19 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn20 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn11 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.UscLabel6 = New IntegraMenuUserC.uscLabel()
            Me.txtTotal = New System.Windows.Forms.TextBox()
            Me.UscLabel7 = New IntegraMenuUserC.uscLabel()
            Me.txtTotalDeduciones = New System.Windows.Forms.TextBox()
            Me.UscLabel8 = New IntegraMenuUserC.uscLabel()
            Me.txtTotalDevengados = New System.Windows.Forms.TextBox()
            Me.grdDeduciones = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle3 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn22 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn23 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn24 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn25 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn26 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn27 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn28 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn29 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn30 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn21 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.cmdAgregarDeduciones = New IntegraMenuUserC.uscIntegraBoton()
            Me.cmdEliminarDeduciones = New IntegraMenuUserC.uscIntegraBoton()
            Me.cmdAgregarDevengados = New IntegraMenuUserC.uscIntegraBoton()
            Me.cmdEliminarDevengados = New IntegraMenuUserC.uscIntegraBoton()
            Me.gpbInvoice = New System.Windows.Forms.GroupBox()
            Me.UscLabel5 = New IntegraMenuUserC.uscLabel()
            Me.txtDiasLaborados = New System.Windows.Forms.TextBox()
            Me.dtpFechaPago = New System.Windows.Forms.DateTimePicker()
            Me.UscLabel4 = New IntegraMenuUserC.uscLabel()
            Me.dtpFechaFin = New System.Windows.Forms.DateTimePicker()
            Me.dtpFechaIni = New System.Windows.Forms.DateTimePicker()
            Me.lblinvoicedate = New IntegraMenuUserC.uscLabel()
            Me.lblInvoiceExpiration = New IntegraMenuUserC.uscLabel()
            Me.gpbCustomer = New System.Windows.Forms.GroupBox()
            Me.UscLabel3 = New IntegraMenuUserC.uscLabel()
            Me.txtTipoContrato = New System.Windows.Forms.TextBox()
            Me.UscLabel2 = New IntegraMenuUserC.uscLabel()
            Me.txtEntidadBancaria = New System.Windows.Forms.TextBox()
            Me.UscLabel1 = New IntegraMenuUserC.uscLabel()
            Me.txtMetodoPago = New System.Windows.Forms.TextBox()
            Me.lblAddress = New IntegraMenuUserC.uscLabel()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.lblCustomer = New IntegraMenuUserC.uscLabel()
            Me.txtNombreEmpleado = New System.Windows.Forms.TextBox()
            Me.txtIdentification = New System.Windows.Forms.TextBox()
            Me.txtFechaRegistro = New System.Windows.Forms.TextBox()
            Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn5 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn6 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn7 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.dgtcFareWithtaxes = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.dgtcFare = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.dgtcTitular = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.dgtcDocument = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.dgtcProduct = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.dgtcServiceSupplierName = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.dgtbcSupplier = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.dgtcReasonCode = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.dtgcEmployee = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.dgtcCostCenter = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.dgtbcTotal = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.dgtbcFare = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.dgtbcDocument = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.dgtcPax = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.dgbcBill = New System.Windows.Forms.DataGridBoolColumn()
            Me.tabList = New System.Windows.Forms.TabPage()
            Me.CheckBox1 = New System.Windows.Forms.CheckBox()
            Me.Button1 = New IntegraMenuUserC.uscIntegraBoton()
            Me.chkOriginal = New System.Windows.Forms.CheckBox()
            Me.cmdPrintInvoice = New IntegraMenuUserC.uscIntegraBoton()
            Me.grdListNominaEmpleados = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle2 = New System.Windows.Forms.DataGridTableStyle()
            Me.dgtcTipo = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.dgtcPrefix = New System.Windows.Forms.DataGridTextBoxColumn()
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
            Me.tabListDetail = New System.Windows.Forms.TabControl()
            Me.tabInvoice.SuspendLayout()
            CType(Me.grdDevengados, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.grdDeduciones, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.gpbInvoice.SuspendLayout()
            Me.gpbCustomer.SuspendLayout()
            Me.tabList.SuspendLayout()
            CType(Me.grdListNominaEmpleados, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.tabListDetail.SuspendLayout()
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
            'cmdCustomerSearch
            '
            Me.cmdCustomerSearch.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.cmdCustomerSearch.Location = New System.Drawing.Point(221, 31)
            Me.cmdCustomerSearch.Margin = New System.Windows.Forms.Padding(4)
            Me.cmdCustomerSearch.Name = "cmdCustomerSearch"
            Me.cmdCustomerSearch.Size = New System.Drawing.Size(32, 23)
            Me.cmdCustomerSearch.TabIndex = 2
            Me.cmdCustomerSearch.Text = "..."
            Me.ttAdvanceSearch.SetToolTip(Me.cmdCustomerSearch, "Busqueda Avanzada")
            Me.cmdCustomerSearch.UseVisualStyleBackColor = False
            '
            'tabInvoice
            '
            Me.tabInvoice.Controls.Add(Me.grdDevengados)
            Me.tabInvoice.Controls.Add(Me.UscLabel6)
            Me.tabInvoice.Controls.Add(Me.txtTotal)
            Me.tabInvoice.Controls.Add(Me.UscLabel7)
            Me.tabInvoice.Controls.Add(Me.txtTotalDeduciones)
            Me.tabInvoice.Controls.Add(Me.UscLabel8)
            Me.tabInvoice.Controls.Add(Me.txtTotalDevengados)
            Me.tabInvoice.Controls.Add(Me.grdDeduciones)
            Me.tabInvoice.Controls.Add(Me.cmdAgregarDeduciones)
            Me.tabInvoice.Controls.Add(Me.cmdEliminarDeduciones)
            Me.tabInvoice.Controls.Add(Me.cmdAgregarDevengados)
            Me.tabInvoice.Controls.Add(Me.cmdEliminarDevengados)
            Me.tabInvoice.Controls.Add(Me.gpbInvoice)
            Me.tabInvoice.Controls.Add(Me.gpbCustomer)
            Me.tabInvoice.Location = New System.Drawing.Point(4, 22)
            Me.tabInvoice.Margin = New System.Windows.Forms.Padding(4)
            Me.tabInvoice.Name = "tabInvoice"
            Me.tabInvoice.Size = New System.Drawing.Size(1016, 559)
            Me.tabInvoice.TabIndex = 1
            Me.tabInvoice.Text = "Detalles"
            '
            'grdDevengados
            '
            Me.grdDevengados.DataMember = ""
            Me.grdDevengados.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdDevengados.Location = New System.Drawing.Point(7, 229)
            Me.grdDevengados.Margin = New System.Windows.Forms.Padding(4)
            Me.grdDevengados.Name = "grdDevengados"
            Me.grdDevengados.ReadOnly = True
            Me.grdDevengados.Size = New System.Drawing.Size(1003, 120)
            Me.grdDevengados.TabIndex = 100091
            Me.grdDevengados.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
            '
            'DataGridTableStyle1
            '
            Me.DataGridTableStyle1.AllowSorting = False
            Me.DataGridTableStyle1.DataGrid = Me.grdDevengados
            Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn12, Me.DataGridTextBoxColumn13, Me.DataGridTextBoxColumn14, Me.DataGridTextBoxColumn15, Me.DataGridTextBoxColumn16, Me.DataGridTextBoxColumn17, Me.DataGridTextBoxColumn18, Me.DataGridTextBoxColumn19, Me.DataGridTextBoxColumn20, Me.DataGridTextBoxColumn11})
            Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn12
            '
            Me.DataGridTextBoxColumn12.Format = ""
            Me.DataGridTextBoxColumn12.FormatInfo = Nothing
            Me.DataGridTextBoxColumn12.HeaderText = "Descripcion"
            Me.DataGridTextBoxColumn12.Width = 250
            '
            'DataGridTextBoxColumn13
            '
            Me.DataGridTextBoxColumn13.Format = "###,###,###,###.00"
            Me.DataGridTextBoxColumn13.FormatInfo = Nothing
            Me.DataGridTextBoxColumn13.HeaderText = "Valor"
            Me.DataGridTextBoxColumn13.Width = 85
            '
            'DataGridTextBoxColumn14
            '
            Me.DataGridTextBoxColumn14.Format = ""
            Me.DataGridTextBoxColumn14.FormatInfo = Nothing
            Me.DataGridTextBoxColumn14.HeaderText = "HoraInicial"
            Me.DataGridTextBoxColumn14.Width = 85
            '
            'DataGridTextBoxColumn15
            '
            Me.DataGridTextBoxColumn15.Format = ""
            Me.DataGridTextBoxColumn15.FormatInfo = Nothing
            Me.DataGridTextBoxColumn15.HeaderText = "HoraFinal"
            Me.DataGridTextBoxColumn15.Width = 80
            '
            'DataGridTextBoxColumn16
            '
            Me.DataGridTextBoxColumn16.Format = ""
            Me.DataGridTextBoxColumn16.FormatInfo = Nothing
            Me.DataGridTextBoxColumn16.HeaderText = "FechaInicial"
            Me.DataGridTextBoxColumn16.Width = 80
            '
            'DataGridTextBoxColumn17
            '
            Me.DataGridTextBoxColumn17.Format = ""
            Me.DataGridTextBoxColumn17.FormatInfo = Nothing
            Me.DataGridTextBoxColumn17.HeaderText = "FechaFinal"
            Me.DataGridTextBoxColumn17.Width = 80
            '
            'DataGridTextBoxColumn18
            '
            Me.DataGridTextBoxColumn18.Format = ""
            Me.DataGridTextBoxColumn18.FormatInfo = Nothing
            Me.DataGridTextBoxColumn18.HeaderText = "Cantidad"
            Me.DataGridTextBoxColumn18.Width = 80
            '
            'DataGridTextBoxColumn19
            '
            Me.DataGridTextBoxColumn19.Format = ""
            Me.DataGridTextBoxColumn19.FormatInfo = Nothing
            Me.DataGridTextBoxColumn19.HeaderText = "Porcentaje"
            Me.DataGridTextBoxColumn19.Width = 80
            '
            'DataGridTextBoxColumn20
            '
            Me.DataGridTextBoxColumn20.Format = ""
            Me.DataGridTextBoxColumn20.FormatInfo = Nothing
            Me.DataGridTextBoxColumn20.HeaderText = "Concepto"
            Me.DataGridTextBoxColumn20.Width = 80
            '
            'DataGridTextBoxColumn11
            '
            Me.DataGridTextBoxColumn11.Format = ""
            Me.DataGridTextBoxColumn11.FormatInfo = Nothing
            Me.DataGridTextBoxColumn11.HeaderText = "Id"
            Me.DataGridTextBoxColumn11.Width = 0
            '
            'UscLabel6
            '
            Me.UscLabel6.AutoSize = True
            Me.UscLabel6.Location = New System.Drawing.Point(855, 526)
            Me.UscLabel6.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.UscLabel6.Name = "UscLabel6"
            Me.UscLabel6.Size = New System.Drawing.Size(34, 13)
            Me.UscLabel6.TabIndex = 55
            Me.UscLabel6.Text = "Total:"
            '
            'txtTotal
            '
            Me.txtTotal.Location = New System.Drawing.Point(889, 523)
            Me.txtTotal.Margin = New System.Windows.Forms.Padding(4)
            Me.txtTotal.MaxLength = 20
            Me.txtTotal.Name = "txtTotal"
            Me.txtTotal.Size = New System.Drawing.Size(117, 20)
            Me.txtTotal.TabIndex = 54
            '
            'UscLabel7
            '
            Me.UscLabel7.AutoSize = True
            Me.UscLabel7.Location = New System.Drawing.Point(639, 526)
            Me.UscLabel7.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.UscLabel7.Name = "UscLabel7"
            Me.UscLabel7.Size = New System.Drawing.Size(94, 13)
            Me.UscLabel7.TabIndex = 53
            Me.UscLabel7.Text = "Total Deduciones:"
            '
            'txtTotalDeduciones
            '
            Me.txtTotalDeduciones.Location = New System.Drawing.Point(733, 523)
            Me.txtTotalDeduciones.Margin = New System.Windows.Forms.Padding(4)
            Me.txtTotalDeduciones.MaxLength = 20
            Me.txtTotalDeduciones.Name = "txtTotalDeduciones"
            Me.txtTotalDeduciones.Size = New System.Drawing.Size(114, 20)
            Me.txtTotalDeduciones.TabIndex = 52
            '
            'UscLabel8
            '
            Me.UscLabel8.AutoSize = True
            Me.UscLabel8.Location = New System.Drawing.Point(434, 526)
            Me.UscLabel8.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.UscLabel8.Name = "UscLabel8"
            Me.UscLabel8.Size = New System.Drawing.Size(77, 13)
            Me.UscLabel8.TabIndex = 51
            Me.UscLabel8.Text = "Total Ingresos:"
            '
            'txtTotalDevengados
            '
            Me.txtTotalDevengados.Location = New System.Drawing.Point(519, 523)
            Me.txtTotalDevengados.Margin = New System.Windows.Forms.Padding(4)
            Me.txtTotalDevengados.MaxLength = 20
            Me.txtTotalDevengados.Name = "txtTotalDevengados"
            Me.txtTotalDevengados.Size = New System.Drawing.Size(112, 20)
            Me.txtTotalDevengados.TabIndex = 50
            '
            'grdDeduciones
            '
            Me.grdDeduciones.AllowNavigation = False
            Me.grdDeduciones.AllowSorting = False
            Me.grdDeduciones.CaptionVisible = False
            Me.grdDeduciones.DataMember = ""
            Me.grdDeduciones.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdDeduciones.Location = New System.Drawing.Point(8, 394)
            Me.grdDeduciones.Name = "grdDeduciones"
            Me.grdDeduciones.ReadOnly = True
            Me.grdDeduciones.Size = New System.Drawing.Size(1003, 120)
            Me.grdDeduciones.TabIndex = 37
            Me.grdDeduciones.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle3})
            Me.grdDeduciones.TabStop = False
            '
            'DataGridTableStyle3
            '
            Me.DataGridTableStyle3.AllowSorting = False
            Me.DataGridTableStyle3.DataGrid = Me.grdDeduciones
            Me.DataGridTableStyle3.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn22, Me.DataGridTextBoxColumn23, Me.DataGridTextBoxColumn24, Me.DataGridTextBoxColumn25, Me.DataGridTextBoxColumn26, Me.DataGridTextBoxColumn27, Me.DataGridTextBoxColumn28, Me.DataGridTextBoxColumn29, Me.DataGridTextBoxColumn30, Me.DataGridTextBoxColumn21})
            Me.DataGridTableStyle3.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn22
            '
            Me.DataGridTextBoxColumn22.Format = ""
            Me.DataGridTextBoxColumn22.FormatInfo = Nothing
            Me.DataGridTextBoxColumn22.HeaderText = "Descripcion"
            Me.DataGridTextBoxColumn22.Width = 250
            '
            'DataGridTextBoxColumn23
            '
            Me.DataGridTextBoxColumn23.Format = "###,###,###,###.00"
            Me.DataGridTextBoxColumn23.FormatInfo = Nothing
            Me.DataGridTextBoxColumn23.HeaderText = "Valor"
            Me.DataGridTextBoxColumn23.Width = 85
            '
            'DataGridTextBoxColumn24
            '
            Me.DataGridTextBoxColumn24.Format = ""
            Me.DataGridTextBoxColumn24.FormatInfo = Nothing
            Me.DataGridTextBoxColumn24.HeaderText = "HoraInicial"
            Me.DataGridTextBoxColumn24.Width = 0
            '
            'DataGridTextBoxColumn25
            '
            Me.DataGridTextBoxColumn25.Format = ""
            Me.DataGridTextBoxColumn25.FormatInfo = Nothing
            Me.DataGridTextBoxColumn25.HeaderText = "HoraFinal"
            Me.DataGridTextBoxColumn25.Width = 0
            '
            'DataGridTextBoxColumn26
            '
            Me.DataGridTextBoxColumn26.Format = ""
            Me.DataGridTextBoxColumn26.FormatInfo = Nothing
            Me.DataGridTextBoxColumn26.HeaderText = "FechaInicial"
            Me.DataGridTextBoxColumn26.Width = 0
            '
            'DataGridTextBoxColumn27
            '
            Me.DataGridTextBoxColumn27.Format = ""
            Me.DataGridTextBoxColumn27.FormatInfo = Nothing
            Me.DataGridTextBoxColumn27.HeaderText = "FechaFinal"
            Me.DataGridTextBoxColumn27.Width = 0
            '
            'DataGridTextBoxColumn28
            '
            Me.DataGridTextBoxColumn28.Format = ""
            Me.DataGridTextBoxColumn28.FormatInfo = Nothing
            Me.DataGridTextBoxColumn28.HeaderText = "Cantidad"
            Me.DataGridTextBoxColumn28.Width = 0
            '
            'DataGridTextBoxColumn29
            '
            Me.DataGridTextBoxColumn29.Format = ""
            Me.DataGridTextBoxColumn29.FormatInfo = Nothing
            Me.DataGridTextBoxColumn29.HeaderText = "Porcentaje"
            Me.DataGridTextBoxColumn29.Width = 80
            '
            'DataGridTextBoxColumn30
            '
            Me.DataGridTextBoxColumn30.Format = ""
            Me.DataGridTextBoxColumn30.FormatInfo = Nothing
            Me.DataGridTextBoxColumn30.HeaderText = "Concepto"
            Me.DataGridTextBoxColumn30.Width = 80
            '
            'DataGridTextBoxColumn21
            '
            Me.DataGridTextBoxColumn21.Format = ""
            Me.DataGridTextBoxColumn21.FormatInfo = Nothing
            Me.DataGridTextBoxColumn21.HeaderText = "Id"
            Me.DataGridTextBoxColumn21.Width = 0
            '
            'cmdAgregarDeduciones
            '
            Me.cmdAgregarDeduciones.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.cmdAgregarDeduciones.Location = New System.Drawing.Point(758, 362)
            Me.cmdAgregarDeduciones.Margin = New System.Windows.Forms.Padding(4)
            Me.cmdAgregarDeduciones.Name = "cmdAgregarDeduciones"
            Me.cmdAgregarDeduciones.Size = New System.Drawing.Size(121, 29)
            Me.cmdAgregarDeduciones.TabIndex = 36
            Me.cmdAgregarDeduciones.Text = "Agregar Deduciones"
            Me.cmdAgregarDeduciones.UseVisualStyleBackColor = False
            '
            'cmdEliminarDeduciones
            '
            Me.cmdEliminarDeduciones.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.cmdEliminarDeduciones.Location = New System.Drawing.Point(887, 362)
            Me.cmdEliminarDeduciones.Margin = New System.Windows.Forms.Padding(4)
            Me.cmdEliminarDeduciones.Name = "cmdEliminarDeduciones"
            Me.cmdEliminarDeduciones.Size = New System.Drawing.Size(121, 29)
            Me.cmdEliminarDeduciones.TabIndex = 35
            Me.cmdEliminarDeduciones.Text = "Eliminar deduciones"
            Me.cmdEliminarDeduciones.UseVisualStyleBackColor = False
            '
            'cmdAgregarDevengados
            '
            Me.cmdAgregarDevengados.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.cmdAgregarDevengados.Location = New System.Drawing.Point(758, 197)
            Me.cmdAgregarDevengados.Margin = New System.Windows.Forms.Padding(4)
            Me.cmdAgregarDevengados.Name = "cmdAgregarDevengados"
            Me.cmdAgregarDevengados.Size = New System.Drawing.Size(121, 29)
            Me.cmdAgregarDevengados.TabIndex = 20
            Me.cmdAgregarDevengados.Text = "Agregar devengados"
            Me.cmdAgregarDevengados.UseVisualStyleBackColor = False
            '
            'cmdEliminarDevengados
            '
            Me.cmdEliminarDevengados.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.cmdEliminarDevengados.Location = New System.Drawing.Point(887, 197)
            Me.cmdEliminarDevengados.Margin = New System.Windows.Forms.Padding(4)
            Me.cmdEliminarDevengados.Name = "cmdEliminarDevengados"
            Me.cmdEliminarDevengados.Size = New System.Drawing.Size(121, 29)
            Me.cmdEliminarDevengados.TabIndex = 19
            Me.cmdEliminarDevengados.Text = "Eliminar devengados"
            Me.cmdEliminarDevengados.UseVisualStyleBackColor = False
            '
            'gpbInvoice
            '
            Me.gpbInvoice.Controls.Add(Me.UscLabel5)
            Me.gpbInvoice.Controls.Add(Me.txtDiasLaborados)
            Me.gpbInvoice.Controls.Add(Me.dtpFechaPago)
            Me.gpbInvoice.Controls.Add(Me.UscLabel4)
            Me.gpbInvoice.Controls.Add(Me.dtpFechaFin)
            Me.gpbInvoice.Controls.Add(Me.dtpFechaIni)
            Me.gpbInvoice.Controls.Add(Me.lblinvoicedate)
            Me.gpbInvoice.Controls.Add(Me.lblInvoiceExpiration)
            Me.gpbInvoice.Location = New System.Drawing.Point(7, 113)
            Me.gpbInvoice.Margin = New System.Windows.Forms.Padding(4)
            Me.gpbInvoice.Name = "gpbInvoice"
            Me.gpbInvoice.Padding = New System.Windows.Forms.Padding(4)
            Me.gpbInvoice.Size = New System.Drawing.Size(1004, 67)
            Me.gpbInvoice.TabIndex = 25
            Me.gpbInvoice.TabStop = False
            Me.gpbInvoice.Text = "Datos Nómina"
            '
            'UscLabel5
            '
            Me.UscLabel5.AutoSize = True
            Me.UscLabel5.Location = New System.Drawing.Point(488, 19)
            Me.UscLabel5.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.UscLabel5.Name = "UscLabel5"
            Me.UscLabel5.Size = New System.Drawing.Size(122, 13)
            Me.UscLabel5.TabIndex = 47
            Me.UscLabel5.Text = "Cantidad días laborados"
            '
            'txtDiasLaborados
            '
            Me.txtDiasLaborados.Location = New System.Drawing.Point(482, 41)
            Me.txtDiasLaborados.Margin = New System.Windows.Forms.Padding(4)
            Me.txtDiasLaborados.MaxLength = 20
            Me.txtDiasLaborados.Name = "txtDiasLaborados"
            Me.txtDiasLaborados.Size = New System.Drawing.Size(153, 20)
            Me.txtDiasLaborados.TabIndex = 46
            '
            'dtpFechaPago
            '
            Me.dtpFechaPago.CustomFormat = "dd/MM/yyyy"
            Me.dtpFechaPago.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpFechaPago.Location = New System.Drawing.Point(707, 42)
            Me.dtpFechaPago.Margin = New System.Windows.Forms.Padding(4)
            Me.dtpFechaPago.Name = "dtpFechaPago"
            Me.dtpFechaPago.Size = New System.Drawing.Size(153, 20)
            Me.dtpFechaPago.TabIndex = 44
            '
            'UscLabel4
            '
            Me.UscLabel4.AutoSize = True
            Me.UscLabel4.Location = New System.Drawing.Point(704, 20)
            Me.UscLabel4.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.UscLabel4.Name = "UscLabel4"
            Me.UscLabel4.Size = New System.Drawing.Size(101, 13)
            Me.UscLabel4.TabIndex = 45
            Me.UscLabel4.Text = "Fecha pago nómina"
            '
            'dtpFechaFin
            '
            Me.dtpFechaFin.CustomFormat = "dd/MM/yyyy"
            Me.dtpFechaFin.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpFechaFin.Location = New System.Drawing.Point(263, 42)
            Me.dtpFechaFin.Margin = New System.Windows.Forms.Padding(4)
            Me.dtpFechaFin.Name = "dtpFechaFin"
            Me.dtpFechaFin.Size = New System.Drawing.Size(153, 20)
            Me.dtpFechaFin.TabIndex = 7
            '
            'dtpFechaIni
            '
            Me.dtpFechaIni.CustomFormat = "dd/MM/yyyy"
            Me.dtpFechaIni.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpFechaIni.Location = New System.Drawing.Point(21, 41)
            Me.dtpFechaIni.Margin = New System.Windows.Forms.Padding(4)
            Me.dtpFechaIni.Name = "dtpFechaIni"
            Me.dtpFechaIni.Size = New System.Drawing.Size(186, 20)
            Me.dtpFechaIni.TabIndex = 6
            '
            'lblinvoicedate
            '
            Me.lblinvoicedate.AutoSize = True
            Me.lblinvoicedate.Location = New System.Drawing.Point(18, 20)
            Me.lblinvoicedate.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblinvoicedate.Name = "lblinvoicedate"
            Me.lblinvoicedate.Size = New System.Drawing.Size(117, 13)
            Me.lblinvoicedate.TabIndex = 10
            Me.lblinvoicedate.Text = "Fecha inicio liquidación"
            '
            'lblInvoiceExpiration
            '
            Me.lblInvoiceExpiration.AutoSize = True
            Me.lblInvoiceExpiration.Location = New System.Drawing.Point(260, 20)
            Me.lblInvoiceExpiration.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblInvoiceExpiration.Name = "lblInvoiceExpiration"
            Me.lblInvoiceExpiration.Size = New System.Drawing.Size(119, 13)
            Me.lblInvoiceExpiration.TabIndex = 12
            Me.lblInvoiceExpiration.Text = "Fecha fin de liquidación"
            '
            'gpbCustomer
            '
            Me.gpbCustomer.Controls.Add(Me.UscLabel3)
            Me.gpbCustomer.Controls.Add(Me.txtTipoContrato)
            Me.gpbCustomer.Controls.Add(Me.UscLabel2)
            Me.gpbCustomer.Controls.Add(Me.txtEntidadBancaria)
            Me.gpbCustomer.Controls.Add(Me.UscLabel1)
            Me.gpbCustomer.Controls.Add(Me.txtMetodoPago)
            Me.gpbCustomer.Controls.Add(Me.lblAddress)
            Me.gpbCustomer.Controls.Add(Me.Label1)
            Me.gpbCustomer.Controls.Add(Me.cmdCustomerSearch)
            Me.gpbCustomer.Controls.Add(Me.lblCustomer)
            Me.gpbCustomer.Controls.Add(Me.txtNombreEmpleado)
            Me.gpbCustomer.Controls.Add(Me.txtIdentification)
            Me.gpbCustomer.Controls.Add(Me.txtFechaRegistro)
            Me.gpbCustomer.Location = New System.Drawing.Point(7, 0)
            Me.gpbCustomer.Margin = New System.Windows.Forms.Padding(4)
            Me.gpbCustomer.Name = "gpbCustomer"
            Me.gpbCustomer.Padding = New System.Windows.Forms.Padding(4)
            Me.gpbCustomer.Size = New System.Drawing.Size(1003, 110)
            Me.gpbCustomer.TabIndex = 24
            Me.gpbCustomer.TabStop = False
            Me.gpbCustomer.Text = "Datos del Empleado"
            '
            'UscLabel3
            '
            Me.UscLabel3.AutoSize = True
            Me.UscLabel3.Location = New System.Drawing.Point(704, 63)
            Me.UscLabel3.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.UscLabel3.Name = "UscLabel3"
            Me.UscLabel3.Size = New System.Drawing.Size(86, 13)
            Me.UscLabel3.TabIndex = 49
            Me.UscLabel3.Text = "Tipo de Contrato"
            '
            'txtTipoContrato
            '
            Me.txtTipoContrato.Location = New System.Drawing.Point(707, 80)
            Me.txtTipoContrato.Margin = New System.Windows.Forms.Padding(4)
            Me.txtTipoContrato.MaxLength = 20
            Me.txtTipoContrato.Name = "txtTipoContrato"
            Me.txtTipoContrato.ReadOnly = True
            Me.txtTipoContrato.Size = New System.Drawing.Size(153, 20)
            Me.txtTipoContrato.TabIndex = 48
            '
            'UscLabel2
            '
            Me.UscLabel2.AutoSize = True
            Me.UscLabel2.Location = New System.Drawing.Point(479, 63)
            Me.UscLabel2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.UscLabel2.Name = "UscLabel2"
            Me.UscLabel2.Size = New System.Drawing.Size(88, 13)
            Me.UscLabel2.TabIndex = 47
            Me.UscLabel2.Text = "Entidad Bancaria"
            '
            'txtEntidadBancaria
            '
            Me.txtEntidadBancaria.Location = New System.Drawing.Point(482, 80)
            Me.txtEntidadBancaria.Margin = New System.Windows.Forms.Padding(4)
            Me.txtEntidadBancaria.MaxLength = 20
            Me.txtEntidadBancaria.Name = "txtEntidadBancaria"
            Me.txtEntidadBancaria.ReadOnly = True
            Me.txtEntidadBancaria.Size = New System.Drawing.Size(153, 20)
            Me.txtEntidadBancaria.TabIndex = 46
            '
            'UscLabel1
            '
            Me.UscLabel1.AutoSize = True
            Me.UscLabel1.Location = New System.Drawing.Point(260, 63)
            Me.UscLabel1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.UscLabel1.Name = "UscLabel1"
            Me.UscLabel1.Size = New System.Drawing.Size(85, 13)
            Me.UscLabel1.TabIndex = 45
            Me.UscLabel1.Text = "Metodo de pago"
            '
            'txtMetodoPago
            '
            Me.txtMetodoPago.Location = New System.Drawing.Point(261, 80)
            Me.txtMetodoPago.Margin = New System.Windows.Forms.Padding(4)
            Me.txtMetodoPago.MaxLength = 20
            Me.txtMetodoPago.Name = "txtMetodoPago"
            Me.txtMetodoPago.ReadOnly = True
            Me.txtMetodoPago.Size = New System.Drawing.Size(155, 20)
            Me.txtMetodoPago.TabIndex = 44
            '
            'lblAddress
            '
            Me.lblAddress.AutoSize = True
            Me.lblAddress.Location = New System.Drawing.Point(16, 63)
            Me.lblAddress.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblAddress.Name = "lblAddress"
            Me.lblAddress.Size = New System.Drawing.Size(76, 13)
            Me.lblAddress.TabIndex = 16
            Me.lblAddress.Text = "FechaRegistro"
            '
            'Label1
            '
            Me.Label1.AutoSize = True
            Me.Label1.Location = New System.Drawing.Point(15, 18)
            Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(73, 13)
            Me.Label1.TabIndex = 15
            Me.Label1.Text = "Identificación:"
            '
            'lblCustomer
            '
            Me.lblCustomer.AutoSize = True
            Me.lblCustomer.Location = New System.Drawing.Point(258, 16)
            Me.lblCustomer.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblCustomer.Name = "lblCustomer"
            Me.lblCustomer.Size = New System.Drawing.Size(97, 13)
            Me.lblCustomer.TabIndex = 7
            Me.lblCustomer.Text = "Nombre y Apellidos"
            '
            'txtNombreEmpleado
            '
            Me.txtNombreEmpleado.Location = New System.Drawing.Point(261, 33)
            Me.txtNombreEmpleado.Margin = New System.Windows.Forms.Padding(4)
            Me.txtNombreEmpleado.Name = "txtNombreEmpleado"
            Me.txtNombreEmpleado.ReadOnly = True
            Me.txtNombreEmpleado.Size = New System.Drawing.Size(599, 20)
            Me.txtNombreEmpleado.TabIndex = 3
            '
            'txtIdentification
            '
            Me.txtIdentification.Location = New System.Drawing.Point(18, 35)
            Me.txtIdentification.Margin = New System.Windows.Forms.Padding(4)
            Me.txtIdentification.Name = "txtIdentification"
            Me.txtIdentification.Size = New System.Drawing.Size(197, 20)
            Me.txtIdentification.TabIndex = 1
            '
            'txtFechaRegistro
            '
            Me.txtFechaRegistro.Location = New System.Drawing.Point(19, 81)
            Me.txtFechaRegistro.Margin = New System.Windows.Forms.Padding(4)
            Me.txtFechaRegistro.Name = "txtFechaRegistro"
            Me.txtFechaRegistro.ReadOnly = True
            Me.txtFechaRegistro.Size = New System.Drawing.Size(188, 20)
            Me.txtFechaRegistro.TabIndex = 4
            '
            'DataGridTextBoxColumn1
            '
            Me.DataGridTextBoxColumn1.Format = ""
            Me.DataGridTextBoxColumn1.FormatInfo = Nothing
            Me.DataGridTextBoxColumn1.HeaderText = "id"
            Me.DataGridTextBoxColumn1.Width = 0
            '
            'DataGridTextBoxColumn2
            '
            Me.DataGridTextBoxColumn2.Format = ""
            Me.DataGridTextBoxColumn2.FormatInfo = Nothing
            Me.DataGridTextBoxColumn2.HeaderText = "Nombre"
            Me.DataGridTextBoxColumn2.Width = 200
            '
            'DataGridTextBoxColumn3
            '
            Me.DataGridTextBoxColumn3.Format = "###,###,###,###.00"
            Me.DataGridTextBoxColumn3.FormatInfo = Nothing
            Me.DataGridTextBoxColumn3.HeaderText = "Identificación"
            Me.DataGridTextBoxColumn3.Width = 85
            '
            'DataGridTextBoxColumn4
            '
            Me.DataGridTextBoxColumn4.Format = ""
            Me.DataGridTextBoxColumn4.FormatInfo = Nothing
            Me.DataGridTextBoxColumn4.HeaderText = "Numero Nómina"
            Me.DataGridTextBoxColumn4.Width = 85
            '
            'DataGridTextBoxColumn5
            '
            Me.DataGridTextBoxColumn5.Format = ""
            Me.DataGridTextBoxColumn5.FormatInfo = Nothing
            Me.DataGridTextBoxColumn5.HeaderText = "Fecha"
            Me.DataGridTextBoxColumn5.Width = 80
            '
            'DataGridTextBoxColumn6
            '
            Me.DataGridTextBoxColumn6.Format = "###,###,###,###.00"
            Me.DataGridTextBoxColumn6.FormatInfo = Nothing
            Me.DataGridTextBoxColumn6.HeaderText = "Valor"
            Me.DataGridTextBoxColumn6.Width = 80
            '
            'DataGridTextBoxColumn7
            '
            Me.DataGridTextBoxColumn7.Format = ""
            Me.DataGridTextBoxColumn7.FormatInfo = Nothing
            Me.DataGridTextBoxColumn7.HeaderText = "Estado"
            Me.DataGridTextBoxColumn7.Width = 80
            '
            'dgtcFareWithtaxes
            '
            Me.dgtcFareWithtaxes.Format = ""
            Me.dgtcFareWithtaxes.FormatInfo = Nothing
            Me.dgtcFareWithtaxes.HeaderText = "Total"
            Me.dgtcFareWithtaxes.Width = 120
            '
            'dgtcFare
            '
            Me.dgtcFare.Format = "###,###,###.00"
            Me.dgtcFare.FormatInfo = Nothing
            Me.dgtcFare.HeaderText = "Tarifa"
            Me.dgtcFare.Width = 120
            '
            'dgtcTitular
            '
            Me.dgtcTitular.Format = ""
            Me.dgtcTitular.FormatInfo = Nothing
            Me.dgtcTitular.HeaderText = "Titular"
            Me.dgtcTitular.Width = 200
            '
            'dgtcDocument
            '
            Me.dgtcDocument.Format = ""
            Me.dgtcDocument.FormatInfo = Nothing
            Me.dgtcDocument.HeaderText = "Documento"
            Me.dgtcDocument.Width = 150
            '
            'dgtcProduct
            '
            Me.dgtcProduct.Format = ""
            Me.dgtcProduct.FormatInfo = Nothing
            Me.dgtcProduct.HeaderText = "Producto"
            Me.dgtcProduct.Width = 150
            '
            'dgtcServiceSupplierName
            '
            Me.dgtcServiceSupplierName.Format = ""
            Me.dgtcServiceSupplierName.FormatInfo = Nothing
            Me.dgtcServiceSupplierName.HeaderText = "Proveedor del Servicio"
            Me.dgtcServiceSupplierName.NullText = ""
            Me.dgtcServiceSupplierName.Width = 250
            '
            'dgtbcSupplier
            '
            Me.dgtbcSupplier.Format = ""
            Me.dgtbcSupplier.FormatInfo = Nothing
            Me.dgtbcSupplier.HeaderText = "Proveedor"
            Me.dgtbcSupplier.Width = 250
            '
            'dgtcReasonCode
            '
            Me.dgtcReasonCode.Format = ""
            Me.dgtcReasonCode.FormatInfo = Nothing
            Me.dgtcReasonCode.HeaderText = "Reason Code"
            Me.dgtcReasonCode.Width = 70
            '
            'dtgcEmployee
            '
            Me.dtgcEmployee.Format = ""
            Me.dtgcEmployee.FormatInfo = Nothing
            Me.dtgcEmployee.HeaderText = "Id Empleado"
            Me.dtgcEmployee.Width = 70
            '
            'dgtcCostCenter
            '
            Me.dgtcCostCenter.Format = ""
            Me.dgtcCostCenter.FormatInfo = Nothing
            Me.dgtcCostCenter.HeaderText = "Centro Costo"
            Me.dgtcCostCenter.Width = 70
            '
            'dgtbcTotal
            '
            Me.dgtbcTotal.Format = "###,###,###.00"
            Me.dgtbcTotal.FormatInfo = Nothing
            Me.dgtbcTotal.HeaderText = "Total"
            Me.dgtbcTotal.ReadOnly = True
            Me.dgtbcTotal.Width = 60
            '
            'dgtbcFare
            '
            Me.dgtbcFare.Format = "###,###,###.00"
            Me.dgtbcFare.FormatInfo = Nothing
            Me.dgtbcFare.HeaderText = "Tarifa"
            Me.dgtbcFare.ReadOnly = True
            Me.dgtbcFare.Width = 60
            '
            'dgtbcDocument
            '
            Me.dgtbcDocument.Format = ""
            Me.dgtbcDocument.FormatInfo = Nothing
            Me.dgtbcDocument.HeaderText = "Documento"
            Me.dgtbcDocument.ReadOnly = True
            Me.dgtbcDocument.Width = 75
            '
            'dgtcPax
            '
            Me.dgtcPax.Format = ""
            Me.dgtcPax.FormatInfo = Nothing
            Me.dgtcPax.HeaderText = "Titular"
            Me.dgtcPax.Width = 110
            '
            'dgbcBill
            '
            Me.dgbcBill.HeaderText = "Facturar"
            Me.dgbcBill.NullValue = "False"
            Me.dgbcBill.Width = 50
            '
            'tabList
            '
            Me.tabList.Controls.Add(Me.CheckBox1)
            Me.tabList.Controls.Add(Me.Button1)
            Me.tabList.Controls.Add(Me.chkOriginal)
            Me.tabList.Controls.Add(Me.cmdPrintInvoice)
            Me.tabList.Controls.Add(Me.grdListNominaEmpleados)
            Me.tabList.Location = New System.Drawing.Point(4, 22)
            Me.tabList.Margin = New System.Windows.Forms.Padding(4)
            Me.tabList.Name = "tabList"
            Me.tabList.Size = New System.Drawing.Size(1016, 559)
            Me.tabList.TabIndex = 0
            Me.tabList.Text = "Lista"
            '
            'CheckBox1
            '
            Me.CheckBox1.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.CheckBox1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.CheckBox1.Location = New System.Drawing.Point(1065, 732)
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
            Me.Button1.Location = New System.Drawing.Point(1330, 732)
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
            Me.chkOriginal.Location = New System.Drawing.Point(1588, 1168)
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
            Me.cmdPrintInvoice.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
            Me.cmdPrintInvoice.Location = New System.Drawing.Point(1895, 1159)
            Me.cmdPrintInvoice.Margin = New System.Windows.Forms.Padding(4)
            Me.cmdPrintInvoice.Name = "cmdPrintInvoice"
            Me.cmdPrintInvoice.Size = New System.Drawing.Size(73, 56)
            Me.cmdPrintInvoice.TabIndex = 1
            Me.cmdPrintInvoice.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            Me.cmdPrintInvoice.UseVisualStyleBackColor = False
            '
            'grdListNominaEmpleados
            '
            Me.grdListNominaEmpleados.DataMember = ""
            Me.grdListNominaEmpleados.Dock = System.Windows.Forms.DockStyle.Fill
            Me.grdListNominaEmpleados.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdListNominaEmpleados.Location = New System.Drawing.Point(0, 0)
            Me.grdListNominaEmpleados.Margin = New System.Windows.Forms.Padding(4)
            Me.grdListNominaEmpleados.Name = "grdListNominaEmpleados"
            Me.grdListNominaEmpleados.ReadOnly = True
            Me.grdListNominaEmpleados.Size = New System.Drawing.Size(1016, 559)
            Me.grdListNominaEmpleados.TabIndex = 0
            Me.grdListNominaEmpleados.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle2})
            '
            'DataGridTableStyle2
            '
            Me.DataGridTableStyle2.AllowSorting = False
            Me.DataGridTableStyle2.DataGrid = Me.grdListNominaEmpleados
            Me.DataGridTableStyle2.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3, Me.DataGridTextBoxColumn4, Me.DataGridTextBoxColumn5, Me.DataGridTextBoxColumn6, Me.DataGridTextBoxColumn7})
            Me.DataGridTableStyle2.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'dgtcTipo
            '
            Me.dgtcTipo.Format = ""
            Me.dgtcTipo.FormatInfo = Nothing
            Me.dgtcTipo.Width = -1
            '
            'dgtcPrefix
            '
            Me.dgtcPrefix.Format = ""
            Me.dgtcPrefix.FormatInfo = Nothing
            Me.dgtcPrefix.Width = -1
            '
            'dgtcInvoiceId
            '
            Me.dgtcInvoiceId.Format = ""
            Me.dgtcInvoiceId.FormatInfo = Nothing
            Me.dgtcInvoiceId.Width = -1
            '
            'dgtcAgyBranchId
            '
            Me.dgtcAgyBranchId.Format = ""
            Me.dgtcAgyBranchId.FormatInfo = Nothing
            Me.dgtcAgyBranchId.Width = -1
            '
            'dgtcBranch
            '
            Me.dgtcBranch.Format = ""
            Me.dgtcBranch.FormatInfo = Nothing
            Me.dgtcBranch.Width = -1
            '
            'dgtcState
            '
            Me.dgtcState.Format = ""
            Me.dgtcState.FormatInfo = Nothing
            Me.dgtcState.Width = -1
            '
            'dgtcValue
            '
            Me.dgtcValue.Format = ""
            Me.dgtcValue.FormatInfo = Nothing
            Me.dgtcValue.Width = -1
            '
            'dgtcCoin
            '
            Me.dgtcCoin.Format = ""
            Me.dgtcCoin.FormatInfo = Nothing
            Me.dgtcCoin.Width = -1
            '
            'dgtcExpiration
            '
            Me.dgtcExpiration.Format = ""
            Me.dgtcExpiration.FormatInfo = Nothing
            Me.dgtcExpiration.Width = -1
            '
            'dgtcDate
            '
            Me.dgtcDate.Format = ""
            Me.dgtcDate.FormatInfo = Nothing
            Me.dgtcDate.Width = -1
            '
            'DgtcCustomer
            '
            Me.DgtcCustomer.Format = ""
            Me.DgtcCustomer.FormatInfo = Nothing
            Me.DgtcCustomer.Width = -1
            '
            'DgtcNumber
            '
            Me.DgtcNumber.Format = ""
            Me.DgtcNumber.FormatInfo = Nothing
            Me.DgtcNumber.Width = -1
            '
            'tabListDetail
            '
            Me.tabListDetail.Controls.Add(Me.tabList)
            Me.tabListDetail.Controls.Add(Me.tabInvoice)
            Me.tabListDetail.Dock = System.Windows.Forms.DockStyle.Fill
            Me.tabListDetail.Location = New System.Drawing.Point(0, 59)
            Me.tabListDetail.Margin = New System.Windows.Forms.Padding(4)
            Me.tabListDetail.Name = "tabListDetail"
            Me.tabListDetail.SelectedIndex = 0
            Me.tabListDetail.Size = New System.Drawing.Size(1024, 585)
            Me.tabListDetail.TabIndex = 23
            '
            'frmRegistroNomina
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.AutoSize = False
            Me.Controls.Add(Me.tabListDetail)
            Me.Margin = New System.Windows.Forms.Padding(4)
            Me.Name = "frmRegistroNomina"
            Me.Size = New System.Drawing.Size(1024, 644)
            Me.Controls.SetChildIndex(Me.tabListDetail, 0)
            Me.tabInvoice.ResumeLayout(False)
            Me.tabInvoice.PerformLayout()
            CType(Me.grdDevengados, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.grdDeduciones, System.ComponentModel.ISupportInitialize).EndInit()
            Me.gpbInvoice.ResumeLayout(False)
            Me.gpbInvoice.PerformLayout()
            Me.gpbCustomer.ResumeLayout(False)
            Me.gpbCustomer.PerformLayout()
            Me.tabList.ResumeLayout(False)
            CType(Me.grdListNominaEmpleados, System.ComponentModel.ISupportInitialize).EndInit()
            Me.tabListDetail.ResumeLayout(False)
            Me.ResumeLayout(False)

        End Sub
#End Region
        Private Sub frmInvoiceUC_KeyDown(sender As Object, e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown
            Try
                If e.KeyData = System.Windows.Forms.Keys.Control + System.Windows.Forms.Keys.F Then
                    'CreateInvoice()
                ElseIf e.KeyData = System.Windows.Forms.Keys.Control + System.Windows.Forms.Keys.E Then
                    'CreateFile()
                ElseIf e.KeyData = System.Windows.Forms.Keys.Control + System.Windows.Forms.Keys.R Then

                End If
            Catch ex As Exception

            End Try
        End Sub

        Private Sub frmCustomer_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Me.mFechaActual = DateAndTime.Now.Year & DateAndTime.Now.Month & DateAndTime.Now.Day
            ''Dim clsInvoice As New clsInvoice

            'If Integra_Base.GlobalVars.MblnhandledEB Then
            '    TimerToValidateResolution()
            'End If


            Call CreateDeduciones()
            Call CreateDevengados()

            Me.Cursor = Cursors.WaitCursor
            'Call mLoadListInvoice(False, DateAdd(DateInterval.Day, -1, Now), Now) ' Cargar listado de factura
            ' // Bind activities to comboBoxActivities

            Me.Cursor = Cursors.Default

            gTlbActivatedEdition()
            gTlbActivateNavigation()
            gTlbSaveToolBarState(Me.Name)

            'Carga la informacion de la agencia como proveedora del servicio FEE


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

            timer.Start()



        End Sub

        Private Sub dgrListInvoice_DoubleClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles grdListNominaEmpleados.DoubleClick
            Me.Cursor = Cursors.WaitCursor

            Call EditItem()

            Me.Cursor = Cursors.Default
        End Sub

#Region "ToolBar"
        Private Sub EditItem()
            Dim Result As Windows.Forms.DialogResult
            If Me.tabListDetail.SelectedTab Is Me.tabList Then
                If Me.grdListNominaEmpleados.VisibleRowCount > 0 Then
                    Result = MessageBox.Show("Los registro de Nómina en estado ENVIADO no pueden ser modificadaos" & vbNewLine &
                    "El rergistro de Nómina se presentara para Visualización, Desea Continuar?", "Facturacion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
                    If Result = DialogResult.Yes Then
                        isTemporal = True

                        Dim drInvoices() As DataRow
                        drInvoices = dsEmployees.Tables(0).Select("InvoiceNumber='" & Me.grdListNominaEmpleados.Item(Me.grdListNominaEmpleados.CurrentCell.RowNumber, 0) &
                                                                "' AND TravelAgyBranchId=" & Me.grdListNominaEmpleados.Item(Me.grdListNominaEmpleados.CurrentCell.RowNumber, 8))
                        If drInvoices.GetLength(0) > 0 Then
                            mintInvoiceID = CInt(drInvoices(0).Item("InvoiceId"))
                        End If
                        ''
                        'mintInvoiceID = dsInvoice.Tables(0).Rows(Me.grdListInvoice.CurrentCell.RowNumber).Item("InvoiceId")
                        'If PopulateSavedInvoice(mintInvoiceID) Then
                        '    Me.tabListDetail.SelectedTab = Me.tabInvoice
                        '    PopulateCustomer()
                        'Else
                        '    MessageBox.Show("Imposible cargar Factura", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        'End If
                    Else
                        isTemporal = False
                    End If
                Else
                    MessageBox.Show("No se encontraron items en la lista", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
            Else
                MessageBox.Show("Los registro de Nómina en estado ENVIADO no pueden ser modificadaos", "Nómina", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
            '24/05/2006 ojh Propiedad manejo de modificacion de expediente
            'Indica que no viene de un expediente, luego no se puede modificar
            FromFile = False
        End Sub
        Private Sub Firstitem()
            If Not IsNothing(Me.grdListNominaEmpleados.CurrentCell) And Me.grdListNominaEmpleados.VisibleRowCount > 0 Then
                Me.grdListNominaEmpleados.UnSelect(Me.grdListNominaEmpleados.CurrentCell.RowNumber)
                Me.grdListNominaEmpleados.CurrentRowIndex = 0
                Me.grdListNominaEmpleados.Select(Me.grdListNominaEmpleados.CurrentCell.RowNumber)
                Me.grdListNominaEmpleados.Refresh()
            End If

        End Sub
        Private Sub LastItem()
            If Not IsNothing(Me.grdListNominaEmpleados.CurrentCell) And Me.grdListNominaEmpleados.VisibleRowCount > 0 Then
                Me.grdListNominaEmpleados.UnSelect(Me.grdListNominaEmpleados.CurrentCell.RowNumber)
                Me.grdListNominaEmpleados.CurrentRowIndex = mintRowCount
                Me.grdListNominaEmpleados.Select(Me.grdListNominaEmpleados.CurrentCell.RowNumber)
                Me.grdListNominaEmpleados.Refresh()
            End If
        End Sub
        Private Sub PrevItem()
            If Not IsNothing(Me.grdListNominaEmpleados.CurrentCell) And Me.grdListNominaEmpleados.VisibleRowCount > 0 Then
                Me.grdListNominaEmpleados.UnSelect(Me.grdListNominaEmpleados.CurrentCell.RowNumber)
                If Me.grdListNominaEmpleados.CurrentCell.RowNumber - 1 >= 0 Then
                    Me.grdListNominaEmpleados.CurrentRowIndex = Me.grdListNominaEmpleados.CurrentCell.RowNumber - 1
                    Me.grdListNominaEmpleados.Select(Me.grdListNominaEmpleados.CurrentCell.RowNumber)
                    Me.grdListNominaEmpleados.Refresh()
                End If
            Else
                MessageBox.Show("Este es el Primer elemento de la lista", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            End If
        End Sub

        Private Sub NextItem()
            If Not IsNothing(Me.grdListNominaEmpleados.CurrentCell) And Me.grdListNominaEmpleados.VisibleRowCount > 0 Then
                Me.grdListNominaEmpleados.UnSelect(Me.grdListNominaEmpleados.CurrentCell.RowNumber)
                If Me.grdListNominaEmpleados.CurrentCell.RowNumber + 1 <= mintRowCount Then
                    Me.grdListNominaEmpleados.CurrentRowIndex = Me.grdListNominaEmpleados.CurrentCell.RowNumber + 1
                    Me.grdListNominaEmpleados.Select(Me.grdListNominaEmpleados.CurrentCell.RowNumber)
                    Me.grdListNominaEmpleados.Refresh()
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
                    Call NewItem()
                Case 6 'Editar
                    'Call EditItem()
                    Dim oo As Object
                    Dim ii As System.EventArgs
                    tabSelectListDetail_Click(oo, ii)
                Case 7 'Grabar
                    Call SaveItem()
                Case 8 'Deshacer
                Case 9 'Borrar
                    'Call DeleteItem()
                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()

            End Select
        End Sub


        Private Sub limpiarDatos()

            Me.txtDiasLaborados.Text = ""
            Me.txtEntidadBancaria.Text = ""
            Me.txtIdentification.Text = ""
            Me.txtMetodoPago.Text = ""
            Me.txtNombreEmpleado.Text = ""
            Me.txtTipoContrato.Text = ""
            Me.txtTotalDeduciones.Text = ""
            Me.txtTotalDevengados.Text = ""
            Me.txtTotal.Text = ""
            mdsDeduciones.Clear()
            mdsDevengados.Clear()
            Me.idNomina = 0
            Me.cmdCustomerSearch.Enabled = True
            cmdAgregarDeduciones.Enabled = True
            cmdAgregarDevengados.Enabled = True
            cmdEliminarDeduciones.Enabled = True
            cmdEliminarDevengados.Enabled = True
            estadoNomina = ""
            dtpFechaIni.Enabled = True
            dtpFechaFin.Enabled = True
            dtpFechaPago.Enabled = True
            txtDiasLaborados.Enabled = True


        End Sub



        Private Sub NewItem()
            isTemporal = False
            Me.grdDevengados.DataSource = Nothing
            gpbCustomer.Enabled = True
            gpbInvoice.Enabled = True
            cmdAgregarDevengados.Enabled = True
            Me.tabListDetail.SelectedTab = Me.tabInvoice
            limpiarDatos()

        End Sub

        Private Sub tabSelectListDetail_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles tabListDetail.Click

            ' solo visualización detalle, poner que la grilla tenga registro
            If Me.tabListDetail.SelectedTab.Name = "tabList" And
                Me.grdListNominaEmpleados.VisibleRowCount > 0 Then

                gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
                gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
                gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
                gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)



                Dim objEmployee As New Transactions.clsTransactionPayroll
                objEmployee.UdlFileName = gstrBackOfficeUDLName

                ' Id, esto sustituir en pagos por workrow
                Dim workRow() As DataRow
                Dim workRow1() As DataRow
                Dim workRow2() As DataRow
                Dim workRow4() As DataRow

                workRow = mdsNominaEmpleados.Tables(0).Select("Documento='" &
                 Me.grdListNominaEmpleados.Item(Me.grdListNominaEmpleados.CurrentCell.RowNumber, 2) &
                   "'")

                workRow1 = mdsNominaEmpleados.Tables(0).Select("Estado='" &
                 Me.grdListNominaEmpleados.Item(Me.grdListNominaEmpleados.CurrentCell.RowNumber, 6) &
                   "'")
                workRow2 = mdsNominaEmpleados.Tables(0).Select("id='" &
                 Me.grdListNominaEmpleados.Item(Me.grdListNominaEmpleados.CurrentCell.RowNumber, 0) &
                   "'")

                workRow4 = mdsNominaEmpleados.Tables(0).Select("NumeroNomina='" &
                 Me.grdListNominaEmpleados.Item(Me.grdListNominaEmpleados.CurrentCell.RowNumber, 3) &
                   "'")


                idNomina = workRow2(0).Item("id")
                estadoNomina = workRow1(0).Item("Estado")

                Me.docEdicionEmpleado = workRow(0).Item("Documento")

                Me.IdEmpleado = workRow(0).Item("Documento")

                objEmployee.DocumentoEmpleado = workRow(0).Item("Documento")
                objEmployee.idNomina = workRow2(0).Item("id")
                objEmployee.stridNomina = workRow4(0).Item("NumeroNomina")
                objEmployee.Busqueda = 1
                workRow = Nothing
                '


                If (estadoNomina = "Enviado") Then
                    cmdAgregarDeduciones.Enabled = False
                    cmdAgregarDevengados.Enabled = False
                    cmdEliminarDeduciones.Enabled = False
                    cmdEliminarDevengados.Enabled = False
                    dtpFechaIni.Enabled = False
                    dtpFechaFin.Enabled = False
                    dtpFechaPago.Enabled = False
                    txtDiasLaborados.Enabled = False

                    MessageBox.Show("La nomina ya fue enviada, no se puede modificar ", "Registro Nómina", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If



                Dim dsEdicionEncabezadoNomina As New DataSet
                    objEmployee.DataNominaEmpleado()
                    dsEdicionEncabezadoNomina = objEmployee.EncabezadoNomina

                    If dsEdicionEncabezadoNomina.Tables(0).Rows.Count > 0 Then
                        Me.txtIdentification.Text = dsEdicionEncabezadoNomina.Tables(0).Rows(0).Item("Cedula").ToString()
                        Me.txtNombreEmpleado.Text = dsEdicionEncabezadoNomina.Tables(0).Rows(0).Item("nombre").ToString()
                        Me.txtFechaRegistro.Text = dsEdicionEncabezadoNomina.Tables(0).Rows(0).Item("fechaRegistro").ToString()
                        Me.txtMetodoPago.Text = dsEdicionEncabezadoNomina.Tables(0).Rows(0).Item("metodopago").ToString()
                        Me.txtEntidadBancaria.Text = dsEdicionEncabezadoNomina.Tables(0).Rows(0).Item("banco").ToString()
                        Me.txtTipoContrato.Text = dsEdicionEncabezadoNomina.Tables(0).Rows(0).Item("tipocontrato").ToString()
                        Me.txtTotalDevengados.Text = dsEdicionEncabezadoNomina.Tables(0).Rows(0).Item("totalDevengados").ToString()
                        Me.txtTotalDeduciones.Text = dsEdicionEncabezadoNomina.Tables(0).Rows(0).Item("totalDeduciones").ToString()
                        Me.txtTotal.Text = dsEdicionEncabezadoNomina.Tables(0).Rows(0).Item("TotalApagar").ToString()
                        Me.dtpFechaIni.Value = dsEdicionEncabezadoNomina.Tables(0).Rows(0).Item("fechaIni")
                        Me.dtpFechaFin.Value = dsEdicionEncabezadoNomina.Tables(0).Rows(0).Item("fechaFin").ToString()
                        Me.txtDiasLaborados.Text = dsEdicionEncabezadoNomina.Tables(0).Rows(0).Item("cantidadDias").ToString()
                        Me.dtpFechaPago.Value = dsEdicionEncabezadoNomina.Tables(0).Rows(0).Item("fechaPago").ToString()



                        'Me.cmbtipoidentificacion.Enabled = False
                        'Me.txtnumeroidentificacion.Enabled = False

                    End If

                    objEmployee.Busqueda = 2
                    objEmployee.DataNominaDevengados()
                    mdsDevengadosDetails = objEmployee.DetalleNominaDev



                    Call AddDevengadosToGrid()

                    objEmployee.Busqueda = 3
                    objEmployee.DataNominaDeduciones()
                    mdsDeducionesDetails = objEmployee.DetalleNominaDed


                    Call AddDeducionesToGrid()

                    Me.cmdCustomerSearch.Enabled = False

                    Me.tabListDetail.SelectedTab = Me.tabInvoice
                End If




        End Sub

        Private Sub Search()
            Dim objBusca As New FrmBuscaEmployee
            Dim blnSearchOK As Boolean = False

            Me.tabListDetail.SelectedTab = Me.tabList
            objBusca.tipobusqueda = 2

            objBusca.ShowDialog()
            mdsNominaEmpleados = objBusca.dsEmployees
            blnSearchOK = objBusca.SearchOk

            If blnSearchOK = True Then

                If mdsNominaEmpleados.Tables(0).Rows.Count > 0 Then

                    Me.grdListNominaEmpleados.DataSource = mdsNominaEmpleados.Tables(0)
                    Me.grdListNominaEmpleados.TableStyles(0).MappingName = mdsNominaEmpleados.Tables(0).TableName
                    Me.grdListNominaEmpleados.TableStyles(0).GridColumnStyles(0).MappingName = "id"
                    Me.grdListNominaEmpleados.TableStyles(0).GridColumnStyles(1).MappingName = "nombre"
                    Me.grdListNominaEmpleados.TableStyles(0).GridColumnStyles(2).MappingName = "Documento"
                    Me.grdListNominaEmpleados.TableStyles(0).GridColumnStyles(3).MappingName = "NumeroNomina"
                    Me.grdListNominaEmpleados.TableStyles(0).GridColumnStyles(4).MappingName = "fecha"
                    Me.grdListNominaEmpleados.TableStyles(0).GridColumnStyles(5).MappingName = "total"
                    Me.grdListNominaEmpleados.TableStyles(0).GridColumnStyles(6).MappingName = "Estado"

                End If

            End If
            objBusca = Nothing

            If Me.grdListNominaEmpleados.VisibleRowCount > 0 Then

                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)

            End If

        End Sub

        Private Sub ValEmpleado()

            Dim objvalEmpleado As New Transactions.clsTransactionPayroll
            objvalEmpleado.UdlFileName = gstrBackOfficeUDLName

            objvalEmpleado.Busqueda = 6
            objvalEmpleado.DocumentNumber = txtIdentification.Text
            objvalEmpleado.valEmployees()
            dsvalidarEmpleado = objvalEmpleado.ValEmpleado

            If dsvalidarEmpleado.Tables(0).Rows.Count > 0 Then
                MessageBox.Show("El empleado ya tiene una nomina ingresada para este periodo", "Registro Nómina", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

        End Sub


        Private Sub SaveItem()
            If Me.tabListDetail.SelectedTab Is Me.tabInvoice Then
                If (estadoNomina = "Enviado") Then
                    MessageBox.Show("No se puede guardar la nomina ya que esta fue enviada", "Registro Nómina", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Else

                    If (idNomina = 0) Then
                        Call ValEmpleado()
                    End If

                    Me.mesIni = Month(dtpFechaIni.Value)
                    Me.mesFin = Month(dtpFechaFin.Value)
                    Me.mesPago = Month(dtpFechaPago.Value)

                    Me.yearIni = Year(dtpFechaIni.Value)
                    Me.yearFin = Year(dtpFechaFin.Value)
                    Me.yearPago = Year(dtpFechaPago.Value)

                    If (String.IsNullOrWhiteSpace(Me.txtIdentification.Text)) = True Then
                        MessageBox.Show("Debe selecionar un empleado", "Registro Nómina", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Exit Sub
                    End If

                    If (String.IsNullOrWhiteSpace(Me.txtDiasLaborados.Text)) = True Then
                        MessageBox.Show("Debe ingresar los días laborados", "Registro Nómina", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Exit Sub
                    End If

                    If (String.IsNullOrWhiteSpace(Me.txtDiasLaborados.Text)) = True Then
                        MessageBox.Show("Debe ingresar los días laborados", "Registro Nómina", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Exit Sub
                    End If

                    If (mdsDeduciones.Tables("Deduciones").Rows.Count > 0) = True Then
                    Else
                        MessageBox.Show("Debe ingresar al menos in item para las deduciones", "Registro Nómina", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Exit Sub
                    End If

                    If (mdsDevengados.Tables("Devengados").Rows.Count > 0) = True Then
                    Else
                        MessageBox.Show("Debe ingresar al menos in item para los devengados", "Registro Nómina", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Exit Sub
                    End If


                    If (Me.mesIni <> mesFin) Or (mesIni <> mesPago) Then
                        MessageBox.Show("el mes de las fecha debe ser el mismo", "Registro Nómina", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Exit Sub
                    End If

                    If (Me.yearIni <> yearFin) Or (yearFin <> yearPago) Then
                        MessageBox.Show("el año de las fecha debe ser el mismo", "Registro Nómina", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Exit Sub
                    End If



                    Dim objNomina As New Transactions.clsTransactionPayroll
                    objNomina.UdlFileName = gstrBackOfficeUDLName
                    objNomina.idEmpleado = Me.IdEmpleado
                    objNomina.fechaIni = Me.dtpFechaIni.Value
                    objNomina.fechaFin = Me.dtpFechaFin.Value
                    objNomina.cantidadDias = Me.txtDiasLaborados.Text
                    objNomina.fechaPagoNomina = Me.dtpFechaPago.Value
                    objNomina.idNomina = Me.idNomina
                    objNomina.docEdicionEmpleado = Me.docEdicionEmpleado




                    objNomina.mes = Me.mesIni
                    objNomina.anio = Me.yearIni


                    objNomina.totaDevengados = Me.txtTotalDevengados.Text
                    objNomina.totalDeduciones = Me.txtTotalDeduciones.Text
                    objNomina.totalApagar = Me.txtTotal.Text

                    objNomina.Devengados = mdsDevengados
                    objNomina.Deduciones = mdsDeduciones


                    Dim strResul As String

                    Try

                        If (idNomina > 0) Then
                            strResul = objNomina.UpdateNomina(gstrUsuario)
                        Else
                            strResul = objNomina.SaveNomina(gstrUsuario)
                        End If



                        If strResul <> "ERROR" Then

                            MessageBox.Show("Nómina generada correctamente ", "Registro Nomina", MessageBoxButtons.OK, MessageBoxIcon.Information)

                        Else
                            MessageBox.Show(strResul, "Registro Nomina", MessageBoxButtons.OK, MessageBoxIcon.Error)

                        End If

                    Catch ex As Exception

                        strResul = ex.Message
                        MessageBox.Show("Error al guardar " & strResul, "Registro Nomina", MessageBoxButtons.OK, MessageBoxIcon.Error)

                    End Try


                    Call limpiarDatos()

                    Me.tabListDetail.SelectedTab = Me.tabList

                    ' traer de la busqueda
                    Dim NominaEmpleados As New Transactions.clsTransactionPayroll
                    NominaEmpleados.UdlFileName = gstrBackOfficeUDLName
                    NominaEmpleados.Busqueda = 1
                    Try
                        NominaEmpleados.SearchNominaEmpleados()
                        mdsNominaEmpleados = NominaEmpleados.NominaEmpleados

                        Me.grdListNominaEmpleados.DataSource = mdsNominaEmpleados.Tables(0)
                        Me.grdListNominaEmpleados.TableStyles(0).MappingName = mdsNominaEmpleados.Tables(0).TableName
                        Me.grdListNominaEmpleados.TableStyles(0).GridColumnStyles(0).MappingName = "id"
                        Me.grdListNominaEmpleados.TableStyles(0).GridColumnStyles(1).MappingName = "nombre"
                        Me.grdListNominaEmpleados.TableStyles(0).GridColumnStyles(2).MappingName = "Documento"
                        Me.grdListNominaEmpleados.TableStyles(0).GridColumnStyles(3).MappingName = "NumeroNomina"
                        Me.grdListNominaEmpleados.TableStyles(0).GridColumnStyles(4).MappingName = "fecha"
                        Me.grdListNominaEmpleados.TableStyles(0).GridColumnStyles(5).MappingName = "total"
                        Me.grdListNominaEmpleados.TableStyles(0).GridColumnStyles(6).MappingName = "Estado"
                        'mintRowCount = grdListNominaEmpleados.Tables(0).Rows.Count - 1

                    Catch ex As Exception

                        MsgBox("Error al listar " & ex.Message)

                    End Try

                End If
                    Else
                MessageBox.Show("Debe ubicarse en la pestaña de la Factura", "Registro Nómina", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If

        End Sub

#End Region

        Private Overloads Function AddParameter(ByVal Name As String, ByVal Value As Object, ByVal Type As DbType)
            Dim oParam As New SqlClient.SqlParameter(Name, Value)
            oParam.DbType = Type
            oParams.Add(oParam)

        End Function

        Private Sub CmdBill_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
            Dim Test As String

        End Sub

        Private Overloads Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)

            ' manuel
            Dim oParam = New SqlClient.SqlParameter

            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)

        End Function


        'Function GetInvoice
        'Obj: Obtener el Numero de la Factura a partir de su ID
        'InvoiceID: ID de la factura
        Private Function AdiParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)

            ' manuel
            Dim oPu = New SqlClient.SqlParameter

            oPu.ParameterName = Name
            oPu.DbType = Type
            oPu.Value = Value
            oPu.Direction = Direction
            oParametro1.Add(oPu)

        End Function



        Private Sub cmdAgregarDevengados_Click(sender As Object, e As EventArgs) Handles cmdAgregarDevengados.Click
            Dim objfrDevengados As frmAgregarDevengados
            objfrDevengados = New frmAgregarDevengados
            If Me.IdEmpleado > 0 Then

                objfrDevengados.ShowDialog()
                mdsDevengadosDetails = objfrDevengados.Devengados

                AddDevengadosToGrid()
            Else
                MessageBox.Show("Debe seleccionar un empleado", "Registro Nómina Electrónica", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        End Sub


        Private Sub Totalizar()
            If mdsDevengados.Tables(0).Rows.Count > 0 Then
                totalDevengados = Convert.ToDecimal(mdsDevengados.Tables("Devengados").Compute("SUM(Valor)", ""))
                txtTotalDevengados.Text = Format(CDec(totalDevengados), "###,###,###.00")

            Else
                Me.txtTotalDevengados.Text = 0
                Me.totalDevengados = 0
            End If

            If mdsDeduciones.Tables(0).Rows.Count > 0 Then
                Me.totalDeduciones = Convert.ToDecimal(mdsDeduciones.Tables("Deduciones").Compute("SUM(Valor)", ""))
                Me.txtTotalDeduciones.Text = Format(CDec(totalDeduciones), "###,###,###.00")

            Else
                Me.txtTotalDeduciones.Text = 0
                Me.totalDeduciones = 0
            End If

            If (totalDevengados > 0) Then
                Me.totalApagar = Convert.ToDecimal(totalDevengados - totalDeduciones)
                Me.txtTotal.Text = Format(CDec(totalApagar), "###,###,###.00")

            End If


        End Sub

        Private Function AddDevengadosToGrid()
            Dim drRow As DataRow
            If mdsDevengadosDetails.Tables(0).Rows.Count > 0 Then

                For Each row As DataRow In mdsDevengadosDetails.Tables(0).Rows
                    drRow = mdsDevengados.Tables("Devengados").NewRow
                    drRow.Item(0) = row("Descripcion")
                    drRow.Item(1) = row("Valor")
                    drRow.Item(2) = row("HoraIni")
                    drRow.Item(3) = row("HoraFin")
                    drRow.Item(4) = row("FechaIni")
                    drRow.Item(5) = row("FehaFin")
                    drRow.Item(6) = row("Dias")
                    drRow.Item(7) = row("Porcentaje")
                    drRow.Item(8) = row("Concepto")
                    drRow.Item(9) = row("Id")

                    mdsDevengados.Tables("Devengados").Rows.Add(drRow)
                Next row
            End If

            If mdsDevengados.Tables("Devengados").Rows.Count > 0 Then
                StyleProductsDevengados()
                Totalizar()
            End If
        End Function

        Private Sub StyleProductsDevengados()
            Me.grdDevengados.DataSource = mdsDevengados.Tables("Devengados")
            Me.grdDevengados.TableStyles(0).MappingName = mdsDevengados.Tables("Devengados").TableName
            Me.grdDevengados.TableStyles(0).GridColumnStyles(0).MappingName = "Descripcion"
            Me.grdDevengados.TableStyles(0).GridColumnStyles(1).MappingName = "Valor"
            Me.grdDevengados.TableStyles(0).GridColumnStyles(2).MappingName = "HoraIni"
            Me.grdDevengados.TableStyles(0).GridColumnStyles(3).MappingName = "HoraFin"
            Me.grdDevengados.TableStyles(0).GridColumnStyles(4).MappingName = "FechaIni"
            Me.grdDevengados.TableStyles(0).GridColumnStyles(5).MappingName = "FehaFin"
            Me.grdDevengados.TableStyles(0).GridColumnStyles(6).MappingName = "Cantidad"
            Me.grdDevengados.TableStyles(0).GridColumnStyles(7).MappingName = "Porcentaje"
            Me.grdDevengados.TableStyles(0).GridColumnStyles(8).MappingName = "Concepto"
            Me.grdDevengados.TableStyles(0).GridColumnStyles(9).MappingName = "Id"

        End Sub


        Private Sub cmdAgregarDeduciones_Click(sender As Object, e As EventArgs) Handles cmdAgregarDeduciones.Click
            Dim objfrmDeduciones As frmAgregarDeduciones
            objfrmDeduciones = New frmAgregarDeduciones

            If Me.IdEmpleado > 0 Then
                'objfrmDeduciones.Deduciones = mdsDeducionesDetails
                objfrmDeduciones.ShowDialog()
                mdsDeducionesDetails = objfrmDeduciones.Deduciones

                'Validation = objfrmDeduciones.Save

                'If (Validation) Then
                Call AddDeducionesToGrid()
                'objfrmPag = Nothing
                'End If
            Else
                MessageBox.Show("Debe seleccionar un empleado", "Registro Nómina Electrónica", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If
        End Sub
        Private Function AddDeducionesToGrid()
            Dim drRow As DataRow

            If mdsDeducionesDetails.Tables(0).Rows.Count > 0 Then

                For Each row As DataRow In mdsDeducionesDetails.Tables(0).Rows
                    drRow = mdsDeduciones.Tables("Deduciones").NewRow
                    drRow.Item(0) = row("Descripcion")
                    drRow.Item(1) = row("Valor")
                    drRow.Item(2) = row("HoraIni")
                    drRow.Item(3) = row("HoraFin")
                    drRow.Item(4) = row("FechaIni")
                    drRow.Item(5) = row("FehaFin")
                    drRow.Item(6) = row("Dias")
                    drRow.Item(7) = row("Porcentaje")
                    drRow.Item(8) = row("Concepto")
                    drRow.Item(9) = row("Id")
                    mdsDeduciones.Tables("Deduciones").Rows.Add(drRow)
                Next row
            End If
            'Dim result As Decimal
            'result = Convert.ToDecimal(mdsProductsDocument.Tables(0)("SUM(Amount)"))

            If mdsDeduciones.Tables("Deduciones").Rows.Count > 0 Then
                StyleProducts()
                Totalizar()
            End If
            'End If
        End Function

        Private Sub StyleProducts()
            Me.grdDeduciones.DataSource = mdsDeduciones.Tables("Deduciones")
            Me.grdDeduciones.TableStyles(0).MappingName = mdsDeduciones.Tables("Deduciones").TableName
            Me.grdDeduciones.TableStyles(0).GridColumnStyles(0).MappingName = "Descripcion"
            Me.grdDeduciones.TableStyles(0).GridColumnStyles(1).MappingName = "Valor"
            Me.grdDeduciones.TableStyles(0).GridColumnStyles(2).MappingName = "HoraIni"
            Me.grdDeduciones.TableStyles(0).GridColumnStyles(3).MappingName = "HoraFin"
            Me.grdDeduciones.TableStyles(0).GridColumnStyles(4).MappingName = "FechaIni"
            Me.grdDeduciones.TableStyles(0).GridColumnStyles(5).MappingName = "FehaFin"
            Me.grdDeduciones.TableStyles(0).GridColumnStyles(6).MappingName = "Cantidad"
            Me.grdDeduciones.TableStyles(0).GridColumnStyles(7).MappingName = "Porcentaje"
            Me.grdDeduciones.TableStyles(0).GridColumnStyles(8).MappingName = "Concepto"
            Me.grdDeduciones.TableStyles(0).GridColumnStyles(9).MappingName = "Id"

        End Sub

        Private Sub CreateDeduciones()
            Dim objDeduciones As New Transactions.clsTransactionPayroll
            mdsDeduciones = objDeduciones.CreateDeduciones
            objDeduciones = Nothing
        End Sub


        Private Sub CreateDevengados()
            Dim objDeduciones As New Transactions.clsTransactionPayroll
            mdsDevengados = objDeduciones.CreateDevengados
            objDeduciones = Nothing
        End Sub

        Private Sub cmdEliminarDevengados_Click(sender As Object, e As EventArgs) Handles cmdEliminarDevengados.Click
            If mdsDevengados.Tables("Devengados").Rows.Count = 0 Then
                MessageBox.Show("No hay mas información en la lista", "Deduciones", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Else
                Dim actRow1 As Integer
                actRow1 = Me.grdDevengados.CurrentCell.RowNumber
                mdsDevengados.Tables("Devengados").Rows.RemoveAt(actRow1)
                Totalizar()
                grdDevengados.Refresh()
            End If
        End Sub

        Private Sub cmdEliminarDeduciones_Click(sender As Object, e As EventArgs) Handles cmdEliminarDeduciones.Click
            If mdsDeduciones.Tables("Deduciones").Rows.Count = 0 Then
                MessageBox.Show("No hay mas información en la lista", "Deduciones", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Else
                Dim actRow1 As Integer
                actRow1 = Me.grdDeduciones.CurrentCell.RowNumber
                mdsDeduciones.Tables("Deduciones").Rows.RemoveAt(actRow1)
                Totalizar()
                grdDeduciones.Refresh()

            End If
        End Sub

        Private Sub cmdCustomerSearch_Click(sender As Object, e As EventArgs) Handles cmdCustomerSearch.Click
            mobjThridParty = New ThirdParties.clsThirdParties

            Dim objfrmSearchT As frmBuscaSupp
            objfrmSearchT = New frmBuscaSupp
            objfrmSearchT.objThirdParty = mobjThridParty

            objfrmSearchT.ShowDialog()

            If mobjThridParty.ID <> Nothing Then

                Me.IdEmpleado = mobjThridParty.ID
                getEmpleado()

            Else
                MsgBox("Debe seleccionar un tercero")
                'Me.txtSupplierCode.Focus()
            End If

            mobjThridParty = Nothing
            objfrmSearchT = Nothing
        End Sub

        Private Sub getEmpleado()

            Dim objEmployee As New Transactions.clsTransactionPayroll
            objEmployee.UdlFileName = gstrBackOfficeUDLName

            objEmployee.DocumentNumber = Me.IdEmpleado.ToString()
            objEmployee.Busqueda = 2

            Dim dSearchEmployees As New DataSet
            objEmployee.SearchOldEmployees()
            dSearchEmployees = objEmployee.OldSearchEmployees

            If dSearchEmployees.Tables(0).Rows.Count > 0 Then

                Me.txtIdentification.Text = dSearchEmployees.Tables(0).Rows(0).Item("Cedula").ToString()
                Me.txtNombreEmpleado.Text = dSearchEmployees.Tables(0).Rows(0).Item("nombre").ToString()
                Me.txtFechaRegistro.Text = dSearchEmployees.Tables(0).Rows(0).Item("fecha").ToString()
                Me.txtMetodoPago.Text = dSearchEmployees.Tables(0).Rows(0).Item("metodopago").ToString()
                Me.txtTipoContrato.Text = dSearchEmployees.Tables(0).Rows(0).Item("tipocontrato").ToString()
                Me.txtEntidadBancaria.Text = dSearchEmployees.Tables(0).Rows(0).Item("banco").ToString()
            End If

        End Sub

        Private Sub tabInvoice_Click(sender As Object, e As EventArgs) Handles tabInvoice.Click

        End Sub
    End Class

End Namespace


