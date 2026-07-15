Imports AmadeusApi
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.Text.RegularExpressions
Imports System.Drawing
Imports System.Linq

Namespace Billing_IO
    Public Class frmAirSegment
        Inherits IntegraMenuUserC.IntegraForm
        Private dsFile As DataSet
        Private mIntActualElement As Integer
        Private mIntActualRow As Integer
        Private mIntCustomerId As Integer
        Private oParams As Collection
        Private bLoadReasonCode As Boolean
        Private bLoadCCenter As Boolean
        Private bLoadEmployeeId As Boolean
        Private mdsProduct As DataSet
        Const PRODUCTS As Integer = 0
        Const SUBPRODUCTS As Integer = 1
        Const PRODUCTTYPES As Integer = 2
        Const SUBPRODUCTSTAXES As Integer = 5
        Const PATMENTCARDSTABLE As Integer = 0
        Const PATMENTMETHODTABLE As Integer = 1
        Const AIRPORTSTABLE As Integer = 1
        Const TAXESTABLE As Integer = 0
        Private mdsPaymentCharacteristics As DataSet
        Private mbNewItem As Boolean
        Private ActualTicketRow As Integer
        Private mintProductTypeId As Integer
        Private dssuppliers As DataSet
        Private bCancel As Boolean
        Private dsTaxesAndAirports As DataSet
        Private decTotal As Decimal
        Public ReadOnlyItem As Boolean
        Private mTRM As Decimal
        Public CoinIata As String
        Private mstrCustomerName As String
        Private mdsSpecialStock As DataSet
        Private api As clsAmadeusApi = New clsAmadeusApi
        Public FromFile As Boolean
        Public FromDA As Boolean
        Friend WithEvents CachedrptUniviajes1 As BackOffice.CachedrptUniviajes
        Friend WithEvents cboServiceSupplier As ComboBox
        Friend WithEvents lblServiceSupplier As IntegraMenuUserC.uscLabel
        Friend WithEvents ComboPriceRef As ComboBox
        Friend WithEvents UscLabelPriceRef As IntegraMenuUserC.uscLabel
        Friend WithEvents ComboBoxPayMode As ComboBox
        Friend WithEvents UscLabel1 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtReferenceFareDIAN As TextBox
        Friend WithEvents lblReferenceFareDIAN As IntegraMenuUserC.uscLabel
        Friend WithEvents cboTipoIdentificacion As ComboBox
        Friend WithEvents UscLabel3 As IntegraMenuUserC.uscLabel
        Friend WithEvents UscLabel2 As IntegraMenuUserC.uscLabel
        Public WithEvents txtIdentificacion As TextBox
        Public MostrarCampoComision As Boolean
        Private mblnHandledPNR As Boolean
        Private mConditionOfSale As String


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
        Friend WithEvents txtTotal As System.Windows.Forms.TextBox
        Friend WithEvents txtFare As System.Windows.Forms.TextBox
        Friend WithEvents txtSerie As System.Windows.Forms.TextBox
        Friend WithEvents lblFare As IntegraMenuUserC.uscLabel
        Friend WithEvents lblTotal As IntegraMenuUserC.uscLabel
        Friend WithEvents lblNumber As IntegraMenuUserC.uscLabel
        Friend WithEvents lblSerie As IntegraMenuUserC.uscLabel
        Friend WithEvents lblProducts As IntegraMenuUserC.uscLabel
        Friend WithEvents lblSupplier As IntegraMenuUserC.uscLabel
        Friend WithEvents cboProducts As System.Windows.Forms.ComboBox
        Friend WithEvents cboSupplier As System.Windows.Forms.ComboBox
        Friend WithEvents grdItinerary As System.Windows.Forms.DataGrid
        Friend WithEvents txtReferenceValue As System.Windows.Forms.TextBox
        Friend WithEvents cboEmployeeId As System.Windows.Forms.ComboBox
        Friend WithEvents cboReasonCode As System.Windows.Forms.ComboBox
        Friend WithEvents Label1 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label2 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label3 As IntegraMenuUserC.uscLabel
        Friend WithEvents cboCostCenter As System.Windows.Forms.ComboBox
        Friend WithEvents lblCCenter As IntegraMenuUserC.uscLabel
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents grdTaxes As System.Windows.Forms.DataGrid
        Friend WithEvents txtTktNumber As System.Windows.Forms.TextBox
        Friend WithEvents dgtsTaxes As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents dgtcTaxCode As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents dgtcTaxValue As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DGTSItinerary As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents dgtcDeparture As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents dgtcArrival As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents dgtcDate As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents cboPaymentMethod As System.Windows.Forms.ComboBox
        Friend WithEvents cmdAddItinerary As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cboCards As System.Windows.Forms.ComboBox
        Friend WithEvents lblValue As IntegraMenuUserC.uscLabel
        Friend WithEvents Label5 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label6 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label7 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label8 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label9 As IntegraMenuUserC.uscLabel
        Friend WithEvents imgListToolBar As System.Windows.Forms.ImageList
        Friend WithEvents cmdPrevius As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdNext As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents gbTaxes As System.Windows.Forms.GroupBox
        Friend WithEvents gbItinerary As System.Windows.Forms.GroupBox
        Friend WithEvents gbPayments As System.Windows.Forms.GroupBox
        Friend WithEvents txtPaymentValue As System.Windows.Forms.TextBox
        Friend WithEvents lblPayment As IntegraMenuUserC.uscLabel
        Friend WithEvents cmdAddPayment As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtCardType As System.Windows.Forms.TextBox
        Friend WithEvents txtVoucher As System.Windows.Forms.TextBox
        Friend WithEvents lblVoucher As IntegraMenuUserC.uscLabel
        Friend WithEvents TxtArrivalAirport As System.Windows.Forms.TextBox
        Friend WithEvents txtDepartureAirport As System.Windows.Forms.TextBox
        Friend WithEvents dtpItinDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents txtFlightNumber As System.Windows.Forms.TextBox
        Friend WithEvents cboAirClasses As System.Windows.Forms.ComboBox
        Friend WithEvents txtAirClass As IntegraMenuUserC.uscLabel
        Friend WithEvents lblFlight As IntegraMenuUserC.uscLabel
        Friend WithEvents dgtcAirClass As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents cmdOk As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdCancel As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents dgtcPaymentMethod As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents dgtcValue As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents dgtcVoucher As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents cboTaxes As System.Windows.Forms.ComboBox
        Friend WithEvents grdPayment As System.Windows.Forms.DataGrid
        Friend WithEvents cmdAddTax As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtTaxValue As System.Windows.Forms.TextBox
        Friend WithEvents lblPaxLastName As IntegraMenuUserC.uscLabel
        Friend WithEvents dtpReasonDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents Label4 As IntegraMenuUserC.uscLabel
        Public WithEvents txtPaxLName As System.Windows.Forms.TextBox
        Friend WithEvents txtPerc As System.Windows.Forms.TextBox
        Friend WithEvents lblPerc As IntegraMenuUserC.uscLabel
        Friend WithEvents txtNet As System.Windows.Forms.TextBox
        Friend WithEvents Label10 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtSecondTkt As System.Windows.Forms.TextBox
        Friend WithEvents Label11 As IntegraMenuUserC.uscLabel
        Friend WithEvents cmdRemoveTax As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents dgtcId As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents dgtcPaymentId As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents txtAuthorization As System.Windows.Forms.TextBox
        Friend WithEvents Label13 As IntegraMenuUserC.uscLabel
        Friend WithEvents chkchecked As System.Windows.Forms.CheckBox
        Friend WithEvents chkIsconjuncted As System.Windows.Forms.CheckBox
        Friend WithEvents chkisElectronic As System.Windows.Forms.CheckBox
        Friend WithEvents cboSpecialStock As System.Windows.Forms.ComboBox
        Friend WithEvents Label14 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label15 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtForeignFare As System.Windows.Forms.TextBox
        Friend WithEvents Label16 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtTourCode As System.Windows.Forms.TextBox
        Friend WithEvents txtPaxFname As System.Windows.Forms.TextBox
        Friend WithEvents lblPaxName As IntegraMenuUserC.uscLabel
        Friend WithEvents cmdNewCCard As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents dgtcDocumento As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents cboCodigoComission As System.Windows.Forms.ComboBox
        Friend WithEvents lblCodigoComision As IntegraMenuUserC.uscLabel
        Private loading As Boolean
        Private msgValidateTax As String = ""
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.components = New System.ComponentModel.Container()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmAirSegment))
            Me.txtTotal = New System.Windows.Forms.TextBox()
            Me.txtFare = New System.Windows.Forms.TextBox()
            Me.txtSerie = New System.Windows.Forms.TextBox()
            Me.txtTktNumber = New System.Windows.Forms.TextBox()
            Me.lblFare = New IntegraMenuUserC.uscLabel()
            Me.lblTotal = New IntegraMenuUserC.uscLabel()
            Me.lblNumber = New IntegraMenuUserC.uscLabel()
            Me.lblSerie = New IntegraMenuUserC.uscLabel()
            Me.lblProducts = New IntegraMenuUserC.uscLabel()
            Me.lblSupplier = New IntegraMenuUserC.uscLabel()
            Me.cboProducts = New System.Windows.Forms.ComboBox()
            Me.cboSupplier = New System.Windows.Forms.ComboBox()
            Me.grdItinerary = New System.Windows.Forms.DataGrid()
            Me.DGTSItinerary = New System.Windows.Forms.DataGridTableStyle()
            Me.dgtcDeparture = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.dgtcArrival = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.dgtcDate = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.dgtcAirClass = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.grdTaxes = New System.Windows.Forms.DataGrid()
            Me.dgtsTaxes = New System.Windows.Forms.DataGridTableStyle()
            Me.dgtcTaxCode = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.dgtcTaxValue = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.dgtcId = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.txtReferenceValue = New System.Windows.Forms.TextBox()
            Me.cboEmployeeId = New System.Windows.Forms.ComboBox()
            Me.cboReasonCode = New System.Windows.Forms.ComboBox()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.Label3 = New IntegraMenuUserC.uscLabel()
            Me.cboCostCenter = New System.Windows.Forms.ComboBox()
            Me.lblCCenter = New IntegraMenuUserC.uscLabel()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.cboServiceSupplier = New System.Windows.Forms.ComboBox()
            Me.lblServiceSupplier = New IntegraMenuUserC.uscLabel()
            Me.chkisElectronic = New System.Windows.Forms.CheckBox()
            Me.chkIsconjuncted = New System.Windows.Forms.CheckBox()
            Me.chkchecked = New System.Windows.Forms.CheckBox()
            Me.Label11 = New IntegraMenuUserC.uscLabel()
            Me.txtSecondTkt = New System.Windows.Forms.TextBox()
            Me.cmdNext = New IntegraMenuUserC.uscIntegraBoton()
            Me.cmdPrevius = New IntegraMenuUserC.uscIntegraBoton()
            Me.GroupBox2 = New System.Windows.Forms.GroupBox()
            Me.cboTipoIdentificacion = New System.Windows.Forms.ComboBox()
            Me.UscLabel3 = New IntegraMenuUserC.uscLabel()
            Me.UscLabel2 = New IntegraMenuUserC.uscLabel()
            Me.txtReferenceFareDIAN = New System.Windows.Forms.TextBox()
            Me.lblReferenceFareDIAN = New IntegraMenuUserC.uscLabel()
            Me.ComboPriceRef = New System.Windows.Forms.ComboBox()
            Me.lblCodigoComision = New IntegraMenuUserC.uscLabel()
            Me.UscLabelPriceRef = New IntegraMenuUserC.uscLabel()
            Me.cboCodigoComission = New System.Windows.Forms.ComboBox()
            Me.txtPaxFname = New System.Windows.Forms.TextBox()
            Me.lblPaxName = New IntegraMenuUserC.uscLabel()
            Me.txtTourCode = New System.Windows.Forms.TextBox()
            Me.Label16 = New IntegraMenuUserC.uscLabel()
            Me.dtpReasonDate = New System.Windows.Forms.DateTimePicker()
            Me.txtIdentificacion = New System.Windows.Forms.TextBox()
            Me.txtPaxLName = New System.Windows.Forms.TextBox()
            Me.txtForeignFare = New System.Windows.Forms.TextBox()
            Me.Label15 = New IntegraMenuUserC.uscLabel()
            Me.Label14 = New IntegraMenuUserC.uscLabel()
            Me.cboSpecialStock = New System.Windows.Forms.ComboBox()
            Me.Label4 = New IntegraMenuUserC.uscLabel()
            Me.lblPaxLastName = New IntegraMenuUserC.uscLabel()
            Me.gbTaxes = New System.Windows.Forms.GroupBox()
            Me.cmdRemoveTax = New IntegraMenuUserC.uscIntegraBoton()
            Me.Label10 = New IntegraMenuUserC.uscLabel()
            Me.txtNet = New System.Windows.Forms.TextBox()
            Me.lblPerc = New IntegraMenuUserC.uscLabel()
            Me.txtPerc = New System.Windows.Forms.TextBox()
            Me.Label8 = New IntegraMenuUserC.uscLabel()
            Me.Label7 = New IntegraMenuUserC.uscLabel()
            Me.cboTaxes = New System.Windows.Forms.ComboBox()
            Me.cmdAddTax = New IntegraMenuUserC.uscIntegraBoton()
            Me.txtTaxValue = New System.Windows.Forms.TextBox()
            Me.gbItinerary = New System.Windows.Forms.GroupBox()
            Me.lblFlight = New IntegraMenuUserC.uscLabel()
            Me.txtAirClass = New IntegraMenuUserC.uscLabel()
            Me.cboAirClasses = New System.Windows.Forms.ComboBox()
            Me.txtFlightNumber = New System.Windows.Forms.TextBox()
            Me.Label9 = New IntegraMenuUserC.uscLabel()
            Me.Label6 = New IntegraMenuUserC.uscLabel()
            Me.Label5 = New IntegraMenuUserC.uscLabel()
            Me.cmdAddItinerary = New IntegraMenuUserC.uscIntegraBoton()
            Me.TxtArrivalAirport = New System.Windows.Forms.TextBox()
            Me.dtpItinDate = New System.Windows.Forms.DateTimePicker()
            Me.txtDepartureAirport = New System.Windows.Forms.TextBox()
            Me.gbPayments = New System.Windows.Forms.GroupBox()
            Me.cmdCancel = New IntegraMenuUserC.uscIntegraBoton()
            Me.ComboBoxPayMode = New System.Windows.Forms.ComboBox()
            Me.cmdOk = New IntegraMenuUserC.uscIntegraBoton()
            Me.UscLabel1 = New IntegraMenuUserC.uscLabel()
            Me.cmdNewCCard = New IntegraMenuUserC.uscIntegraBoton()
            Me.imgListToolBar = New System.Windows.Forms.ImageList(Me.components)
            Me.Label13 = New IntegraMenuUserC.uscLabel()
            Me.txtAuthorization = New System.Windows.Forms.TextBox()
            Me.lblVoucher = New IntegraMenuUserC.uscLabel()
            Me.txtVoucher = New System.Windows.Forms.TextBox()
            Me.cmdAddPayment = New IntegraMenuUserC.uscIntegraBoton()
            Me.lblValue = New IntegraMenuUserC.uscLabel()
            Me.cboCards = New System.Windows.Forms.ComboBox()
            Me.txtPaymentValue = New System.Windows.Forms.TextBox()
            Me.lblPayment = New IntegraMenuUserC.uscLabel()
            Me.grdPayment = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
            Me.dgtcPaymentMethod = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.dgtcValue = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.dgtcDocumento = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.dgtcVoucher = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.dgtcPaymentId = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.cboPaymentMethod = New System.Windows.Forms.ComboBox()
            Me.txtCardType = New System.Windows.Forms.TextBox()
            Me.CachedrptUniviajes1 = New BackOffice.CachedrptUniviajes()
            CType(Me.grdItinerary, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.grdTaxes, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.GroupBox1.SuspendLayout()
            Me.GroupBox2.SuspendLayout()
            Me.gbTaxes.SuspendLayout()
            Me.gbItinerary.SuspendLayout()
            Me.gbPayments.SuspendLayout()
            CType(Me.grdPayment, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.SuspendLayout()
            '
            'txtTotal
            '
            Me.txtTotal.Enabled = False
            Me.txtTotal.Location = New System.Drawing.Point(207, 42)
            Me.txtTotal.Margin = New System.Windows.Forms.Padding(1)
            Me.txtTotal.Name = "txtTotal"
            Me.txtTotal.ReadOnly = True
            Me.txtTotal.Size = New System.Drawing.Size(86, 20)
            Me.txtTotal.TabIndex = 16
            Me.txtTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'txtFare
            '
            Me.txtFare.Location = New System.Drawing.Point(119, 42)
            Me.txtFare.Margin = New System.Windows.Forms.Padding(1)
            Me.txtFare.MaxLength = 12
            Me.txtFare.Name = "txtFare"
            Me.txtFare.Size = New System.Drawing.Size(85, 20)
            Me.txtFare.TabIndex = 14
            Me.txtFare.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'txtSerie
            '
            Me.txtSerie.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
            Me.txtSerie.Location = New System.Drawing.Point(5, 42)
            Me.txtSerie.Margin = New System.Windows.Forms.Padding(1)
            Me.txtSerie.Name = "txtSerie"
            Me.txtSerie.Size = New System.Drawing.Size(55, 20)
            Me.txtSerie.TabIndex = 12
            Me.txtSerie.Tag = "0"
            '
            'txtTktNumber
            '
            Me.txtTktNumber.Location = New System.Drawing.Point(62, 42)
            Me.txtTktNumber.Margin = New System.Windows.Forms.Padding(1)
            Me.txtTktNumber.MaxLength = 6
            Me.txtTktNumber.Name = "txtTktNumber"
            Me.txtTktNumber.Size = New System.Drawing.Size(53, 20)
            Me.txtTktNumber.TabIndex = 13
            '
            'lblFare
            '
            Me.lblFare.AutoSize = True
            Me.lblFare.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblFare.Location = New System.Drawing.Point(116, 23)
            Me.lblFare.Margin = New System.Windows.Forms.Padding(1, 0, 1, 0)
            Me.lblFare.Name = "lblFare"
            Me.lblFare.Size = New System.Drawing.Size(34, 13)
            Me.lblFare.TabIndex = 4
            Me.lblFare.Text = "Tarifa"
            '
            'lblTotal
            '
            Me.lblTotal.AutoSize = True
            Me.lblTotal.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblTotal.Location = New System.Drawing.Point(205, 23)
            Me.lblTotal.Margin = New System.Windows.Forms.Padding(1, 0, 1, 0)
            Me.lblTotal.Name = "lblTotal"
            Me.lblTotal.Size = New System.Drawing.Size(31, 13)
            Me.lblTotal.TabIndex = 5
            Me.lblTotal.Text = "Total"
            '
            'lblNumber
            '
            Me.lblNumber.AutoSize = True
            Me.lblNumber.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblNumber.Location = New System.Drawing.Point(60, 23)
            Me.lblNumber.Margin = New System.Windows.Forms.Padding(1, 0, 1, 0)
            Me.lblNumber.Name = "lblNumber"
            Me.lblNumber.Size = New System.Drawing.Size(44, 13)
            Me.lblNumber.TabIndex = 6
            Me.lblNumber.Text = "Número"
            '
            'lblSerie
            '
            Me.lblSerie.AutoSize = True
            Me.lblSerie.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblSerie.Location = New System.Drawing.Point(5, 23)
            Me.lblSerie.Margin = New System.Windows.Forms.Padding(1, 0, 1, 0)
            Me.lblSerie.Name = "lblSerie"
            Me.lblSerie.Size = New System.Drawing.Size(31, 13)
            Me.lblSerie.TabIndex = 7
            Me.lblSerie.Text = "Serie"
            '
            'lblProducts
            '
            Me.lblProducts.AutoSize = True
            Me.lblProducts.Location = New System.Drawing.Point(3, 15)
            Me.lblProducts.Margin = New System.Windows.Forms.Padding(1, 0, 1, 0)
            Me.lblProducts.Name = "lblProducts"
            Me.lblProducts.Size = New System.Drawing.Size(53, 13)
            Me.lblProducts.TabIndex = 8
            Me.lblProducts.Text = "Producto:"
            '
            'lblSupplier
            '
            Me.lblSupplier.AutoSize = True
            Me.lblSupplier.Location = New System.Drawing.Point(3, 40)
            Me.lblSupplier.Margin = New System.Windows.Forms.Padding(1, 0, 1, 0)
            Me.lblSupplier.Name = "lblSupplier"
            Me.lblSupplier.Size = New System.Drawing.Size(59, 13)
            Me.lblSupplier.TabIndex = 9
            Me.lblSupplier.Text = "Proveedor:"
            '
            'cboProducts
            '
            Me.cboProducts.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboProducts.Location = New System.Drawing.Point(118, 12)
            Me.cboProducts.Margin = New System.Windows.Forms.Padding(1)
            Me.cboProducts.Name = "cboProducts"
            Me.cboProducts.Size = New System.Drawing.Size(210, 21)
            Me.cboProducts.TabIndex = 0
            '
            'cboSupplier
            '
            Me.cboSupplier.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboSupplier.ForeColor = System.Drawing.Color.Black
            Me.cboSupplier.Location = New System.Drawing.Point(118, 37)
            Me.cboSupplier.Margin = New System.Windows.Forms.Padding(1)
            Me.cboSupplier.Name = "cboSupplier"
            Me.cboSupplier.Size = New System.Drawing.Size(210, 21)
            Me.cboSupplier.TabIndex = 1
            '
            'grdItinerary
            '
            Me.grdItinerary.CaptionText = "Itinerario"
            Me.grdItinerary.CaptionVisible = False
            Me.grdItinerary.DataMember = ""
            Me.grdItinerary.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdItinerary.Location = New System.Drawing.Point(3, 96)
            Me.grdItinerary.Margin = New System.Windows.Forms.Padding(1)
            Me.grdItinerary.Name = "grdItinerary"
            Me.grdItinerary.Size = New System.Drawing.Size(262, 82)
            Me.grdItinerary.TabIndex = 12
            Me.grdItinerary.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DGTSItinerary})
            Me.grdItinerary.TabStop = False
            '
            'DGTSItinerary
            '
            Me.DGTSItinerary.DataGrid = Me.grdItinerary
            Me.DGTSItinerary.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.dgtcDeparture, Me.dgtcArrival, Me.dgtcDate, Me.dgtcAirClass})
            Me.DGTSItinerary.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.DGTSItinerary.ReadOnly = True
            '
            'dgtcDeparture
            '
            Me.dgtcDeparture.Alignment = System.Windows.Forms.HorizontalAlignment.Center
            Me.dgtcDeparture.Format = ""
            Me.dgtcDeparture.FormatInfo = Nothing
            Me.dgtcDeparture.HeaderText = "Origen"
            Me.dgtcDeparture.ReadOnly = True
            Me.dgtcDeparture.Width = 60
            '
            'dgtcArrival
            '
            Me.dgtcArrival.Alignment = System.Windows.Forms.HorizontalAlignment.Center
            Me.dgtcArrival.Format = ""
            Me.dgtcArrival.FormatInfo = Nothing
            Me.dgtcArrival.HeaderText = "Destino"
            Me.dgtcArrival.ReadOnly = True
            Me.dgtcArrival.Width = 60
            '
            'dgtcDate
            '
            Me.dgtcDate.Alignment = System.Windows.Forms.HorizontalAlignment.Center
            Me.dgtcDate.Format = ""
            Me.dgtcDate.FormatInfo = Nothing
            Me.dgtcDate.HeaderText = "Fecha"
            Me.dgtcDate.ReadOnly = True
            Me.dgtcDate.Width = 70
            '
            'dgtcAirClass
            '
            Me.dgtcAirClass.Format = ""
            Me.dgtcAirClass.FormatInfo = Nothing
            Me.dgtcAirClass.HeaderText = "Clase"
            Me.dgtcAirClass.Width = 75
            '
            'grdTaxes
            '
            Me.grdTaxes.AllowSorting = False
            Me.grdTaxes.CaptionText = "Impuestos"
            Me.grdTaxes.CaptionVisible = False
            Me.grdTaxes.DataMember = ""
            Me.grdTaxes.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdTaxes.Location = New System.Drawing.Point(7, 96)
            Me.grdTaxes.Margin = New System.Windows.Forms.Padding(2)
            Me.grdTaxes.Name = "grdTaxes"
            Me.grdTaxes.ReadOnly = True
            Me.grdTaxes.Size = New System.Drawing.Size(262, 82)
            Me.grdTaxes.TabIndex = 13
            Me.grdTaxes.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.dgtsTaxes})
            Me.grdTaxes.TabStop = False
            '
            'dgtsTaxes
            '
            Me.dgtsTaxes.DataGrid = Me.grdTaxes
            Me.dgtsTaxes.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.dgtcTaxCode, Me.dgtcTaxValue, Me.dgtcId})
            Me.dgtsTaxes.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.dgtsTaxes.ReadOnly = True
            '
            'dgtcTaxCode
            '
            Me.dgtcTaxCode.Alignment = System.Windows.Forms.HorizontalAlignment.Center
            Me.dgtcTaxCode.Format = ""
            Me.dgtcTaxCode.FormatInfo = Nothing
            Me.dgtcTaxCode.HeaderText = "Impuesto"
            Me.dgtcTaxCode.ReadOnly = True
            Me.dgtcTaxCode.Width = 120
            '
            'dgtcTaxValue
            '
            Me.dgtcTaxValue.Alignment = System.Windows.Forms.HorizontalAlignment.Center
            Me.dgtcTaxValue.Format = "###,###,###.00"
            Me.dgtcTaxValue.FormatInfo = Nothing
            Me.dgtcTaxValue.HeaderText = "Valor"
            Me.dgtcTaxValue.ReadOnly = True
            Me.dgtcTaxValue.Width = 75
            '
            'dgtcId
            '
            Me.dgtcId.Format = ""
            Me.dgtcId.FormatInfo = Nothing
            Me.dgtcId.Width = 0
            '
            'txtReferenceValue
            '
            Me.txtReferenceValue.Location = New System.Drawing.Point(379, 86)
            Me.txtReferenceValue.Margin = New System.Windows.Forms.Padding(2)
            Me.txtReferenceValue.Name = "txtReferenceValue"
            Me.txtReferenceValue.Size = New System.Drawing.Size(102, 20)
            Me.txtReferenceValue.TabIndex = 21
            Me.txtReferenceValue.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'cboEmployeeId
            '
            Me.cboEmployeeId.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboEmployeeId.DropDownWidth = 300
            Me.cboEmployeeId.Location = New System.Drawing.Point(103, 158)
            Me.cboEmployeeId.Margin = New System.Windows.Forms.Padding(2)
            Me.cboEmployeeId.Name = "cboEmployeeId"
            Me.cboEmployeeId.Size = New System.Drawing.Size(102, 21)
            Me.cboEmployeeId.TabIndex = 23
            '
            'cboReasonCode
            '
            Me.cboReasonCode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboReasonCode.DropDownWidth = 300
            Me.cboReasonCode.Location = New System.Drawing.Point(277, 86)
            Me.cboReasonCode.Margin = New System.Windows.Forms.Padding(2)
            Me.cboReasonCode.Name = "cboReasonCode"
            Me.cboReasonCode.Size = New System.Drawing.Size(93, 21)
            Me.cboReasonCode.TabIndex = 20
            '
            'Label1
            '
            Me.Label1.AutoSize = True
            Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.Label1.Location = New System.Drawing.Point(100, 138)
            Me.Label1.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(81, 13)
            Me.Label1.TabIndex = 17
            Me.Label1.Text = "Id de Empleado"
            '
            'Label2
            '
            Me.Label2.AutoSize = True
            Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.Label2.Location = New System.Drawing.Point(274, 66)
            Me.Label2.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(90, 13)
            Me.Label2.TabIndex = 18
            Me.Label2.Text = "Razones de Viaje"
            '
            'Label3
            '
            Me.Label3.AutoSize = True
            Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.Label3.Location = New System.Drawing.Point(376, 66)
            Me.Label3.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label3.Name = "Label3"
            Me.Label3.Size = New System.Drawing.Size(104, 13)
            Me.Label3.TabIndex = 19
            Me.Label3.Text = "Tarifa de Referencia"
            '
            'cboCostCenter
            '
            Me.cboCostCenter.DropDownWidth = 300
            Me.cboCostCenter.Location = New System.Drawing.Point(236, 158)
            Me.cboCostCenter.Margin = New System.Windows.Forms.Padding(2)
            Me.cboCostCenter.Name = "cboCostCenter"
            Me.cboCostCenter.Size = New System.Drawing.Size(144, 21)
            Me.cboCostCenter.TabIndex = 24
            '
            'lblCCenter
            '
            Me.lblCCenter.AutoSize = True
            Me.lblCCenter.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblCCenter.Location = New System.Drawing.Point(233, 138)
            Me.lblCCenter.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lblCCenter.Name = "lblCCenter"
            Me.lblCCenter.Size = New System.Drawing.Size(83, 13)
            Me.lblCCenter.TabIndex = 21
            Me.lblCCenter.Text = "Centro de Costo"
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.cboServiceSupplier)
            Me.GroupBox1.Controls.Add(Me.lblServiceSupplier)
            Me.GroupBox1.Controls.Add(Me.chkisElectronic)
            Me.GroupBox1.Controls.Add(Me.chkIsconjuncted)
            Me.GroupBox1.Controls.Add(Me.chkchecked)
            Me.GroupBox1.Controls.Add(Me.Label11)
            Me.GroupBox1.Controls.Add(Me.txtSecondTkt)
            Me.GroupBox1.Controls.Add(Me.cmdNext)
            Me.GroupBox1.Controls.Add(Me.cmdPrevius)
            Me.GroupBox1.Controls.Add(Me.cboProducts)
            Me.GroupBox1.Controls.Add(Me.cboSupplier)
            Me.GroupBox1.Controls.Add(Me.lblProducts)
            Me.GroupBox1.Controls.Add(Me.lblSupplier)
            Me.GroupBox1.Location = New System.Drawing.Point(6, 3)
            Me.GroupBox1.Margin = New System.Windows.Forms.Padding(2)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Padding = New System.Windows.Forms.Padding(2)
            Me.GroupBox1.Size = New System.Drawing.Size(595, 93)
            Me.GroupBox1.TabIndex = 22
            Me.GroupBox1.TabStop = False
            Me.GroupBox1.Text = "Producto"
            '
            'cboServiceSupplier
            '
            Me.cboServiceSupplier.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboServiceSupplier.Location = New System.Drawing.Point(118, 61)
            Me.cboServiceSupplier.Margin = New System.Windows.Forms.Padding(2)
            Me.cboServiceSupplier.Name = "cboServiceSupplier"
            Me.cboServiceSupplier.Size = New System.Drawing.Size(210, 21)
            Me.cboServiceSupplier.TabIndex = 20
            '
            'lblServiceSupplier
            '
            Me.lblServiceSupplier.AutoSize = True
            Me.lblServiceSupplier.Location = New System.Drawing.Point(3, 63)
            Me.lblServiceSupplier.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lblServiceSupplier.Name = "lblServiceSupplier"
            Me.lblServiceSupplier.Size = New System.Drawing.Size(115, 13)
            Me.lblServiceSupplier.TabIndex = 21
            Me.lblServiceSupplier.Text = "Proveedor del servicio:"
            '
            'chkisElectronic
            '
            Me.chkisElectronic.Location = New System.Drawing.Point(337, 66)
            Me.chkisElectronic.Margin = New System.Windows.Forms.Padding(2)
            Me.chkisElectronic.Name = "chkisElectronic"
            Me.chkisElectronic.Size = New System.Drawing.Size(91, 16)
            Me.chkisElectronic.TabIndex = 19
            Me.chkisElectronic.Text = "Electrónico"
            '
            'chkIsconjuncted
            '
            Me.chkIsconjuncted.Location = New System.Drawing.Point(337, 44)
            Me.chkIsconjuncted.Margin = New System.Windows.Forms.Padding(2)
            Me.chkIsconjuncted.Name = "chkIsconjuncted"
            Me.chkIsconjuncted.Size = New System.Drawing.Size(98, 19)
            Me.chkIsconjuncted.TabIndex = 18
            Me.chkIsconjuncted.Text = "Conjunción"
            '
            'chkchecked
            '
            Me.chkchecked.Location = New System.Drawing.Point(337, 22)
            Me.chkchecked.Margin = New System.Windows.Forms.Padding(2)
            Me.chkchecked.Name = "chkchecked"
            Me.chkchecked.Size = New System.Drawing.Size(78, 19)
            Me.chkchecked.TabIndex = 17
            Me.chkchecked.Text = "Revisado"
            '
            'Label11
            '
            Me.Label11.AutoSize = True
            Me.Label11.Location = New System.Drawing.Point(441, 12)
            Me.Label11.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label11.Name = "Label11"
            Me.Label11.Size = New System.Drawing.Size(99, 13)
            Me.Label11.TabIndex = 14
            Me.Label11.Text = "Tiquete Conjunción"
            '
            'txtSecondTkt
            '
            Me.txtSecondTkt.Enabled = False
            Me.txtSecondTkt.Location = New System.Drawing.Point(443, 29)
            Me.txtSecondTkt.Margin = New System.Windows.Forms.Padding(2)
            Me.txtSecondTkt.MaxLength = 20
            Me.txtSecondTkt.Name = "txtSecondTkt"
            Me.txtSecondTkt.Size = New System.Drawing.Size(119, 20)
            Me.txtSecondTkt.TabIndex = 13
            '
            'cmdNext
            '
            Me.cmdNext.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.cmdNext.Enabled = False
            Me.cmdNext.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdNext.Location = New System.Drawing.Point(477, 59)
            Me.cmdNext.Margin = New System.Windows.Forms.Padding(2)
            Me.cmdNext.Name = "cmdNext"
            Me.cmdNext.Size = New System.Drawing.Size(19, 20)
            Me.cmdNext.TabIndex = 3
            Me.cmdNext.Text = ">>"
            Me.cmdNext.UseVisualStyleBackColor = False
            Me.cmdNext.Visible = False
            '
            'cmdPrevius
            '
            Me.cmdPrevius.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.cmdPrevius.Enabled = False
            Me.cmdPrevius.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdPrevius.Location = New System.Drawing.Point(450, 59)
            Me.cmdPrevius.Margin = New System.Windows.Forms.Padding(2)
            Me.cmdPrevius.Name = "cmdPrevius"
            Me.cmdPrevius.Size = New System.Drawing.Size(19, 20)
            Me.cmdPrevius.TabIndex = 2
            Me.cmdPrevius.Text = "<<"
            Me.cmdPrevius.UseVisualStyleBackColor = False
            Me.cmdPrevius.Visible = False
            '
            'GroupBox2
            '
            Me.GroupBox2.Controls.Add(Me.cboTipoIdentificacion)
            Me.GroupBox2.Controls.Add(Me.UscLabel3)
            Me.GroupBox2.Controls.Add(Me.UscLabel2)
            Me.GroupBox2.Controls.Add(Me.txtReferenceFareDIAN)
            Me.GroupBox2.Controls.Add(Me.lblReferenceFareDIAN)
            Me.GroupBox2.Controls.Add(Me.ComboPriceRef)
            Me.GroupBox2.Controls.Add(Me.lblCodigoComision)
            Me.GroupBox2.Controls.Add(Me.UscLabelPriceRef)
            Me.GroupBox2.Controls.Add(Me.cboCodigoComission)
            Me.GroupBox2.Controls.Add(Me.txtPaxFname)
            Me.GroupBox2.Controls.Add(Me.lblPaxName)
            Me.GroupBox2.Controls.Add(Me.txtTourCode)
            Me.GroupBox2.Controls.Add(Me.Label16)
            Me.GroupBox2.Controls.Add(Me.cboCostCenter)
            Me.GroupBox2.Controls.Add(Me.dtpReasonDate)
            Me.GroupBox2.Controls.Add(Me.txtIdentificacion)
            Me.GroupBox2.Controls.Add(Me.txtPaxLName)
            Me.GroupBox2.Controls.Add(Me.txtForeignFare)
            Me.GroupBox2.Controls.Add(Me.Label15)
            Me.GroupBox2.Controls.Add(Me.Label14)
            Me.GroupBox2.Controls.Add(Me.cboSpecialStock)
            Me.GroupBox2.Controls.Add(Me.Label4)
            Me.GroupBox2.Controls.Add(Me.lblPaxLastName)
            Me.GroupBox2.Controls.Add(Me.gbTaxes)
            Me.GroupBox2.Controls.Add(Me.gbItinerary)
            Me.GroupBox2.Controls.Add(Me.txtFare)
            Me.GroupBox2.Controls.Add(Me.txtSerie)
            Me.GroupBox2.Controls.Add(Me.txtTktNumber)
            Me.GroupBox2.Controls.Add(Me.lblFare)
            Me.GroupBox2.Controls.Add(Me.lblTotal)
            Me.GroupBox2.Controls.Add(Me.lblNumber)
            Me.GroupBox2.Controls.Add(Me.lblSerie)
            Me.GroupBox2.Controls.Add(Me.txtTotal)
            Me.GroupBox2.Controls.Add(Me.txtReferenceValue)
            Me.GroupBox2.Controls.Add(Me.cboEmployeeId)
            Me.GroupBox2.Controls.Add(Me.cboReasonCode)
            Me.GroupBox2.Controls.Add(Me.Label1)
            Me.GroupBox2.Controls.Add(Me.Label2)
            Me.GroupBox2.Controls.Add(Me.lblCCenter)
            Me.GroupBox2.Controls.Add(Me.Label3)
            Me.GroupBox2.Location = New System.Drawing.Point(6, 97)
            Me.GroupBox2.Margin = New System.Windows.Forms.Padding(2)
            Me.GroupBox2.Name = "GroupBox2"
            Me.GroupBox2.Padding = New System.Windows.Forms.Padding(2)
            Me.GroupBox2.Size = New System.Drawing.Size(595, 370)
            Me.GroupBox2.TabIndex = 23
            Me.GroupBox2.TabStop = False
            Me.GroupBox2.Text = "Aéreo"
            '
            'cboTipoIdentificacion
            '
            Me.cboTipoIdentificacion.DropDownWidth = 300
            Me.cboTipoIdentificacion.Items.AddRange(New Object() {"CC", "PA", "CE", "NIT", "TI", "TR", "NUIP", "RN", "TE", "TDE"})
            Me.cboTipoIdentificacion.Location = New System.Drawing.Point(96, 111)
            Me.cboTipoIdentificacion.Margin = New System.Windows.Forms.Padding(2)
            Me.cboTipoIdentificacion.Name = "cboTipoIdentificacion"
            Me.cboTipoIdentificacion.Size = New System.Drawing.Size(96, 21)
            Me.cboTipoIdentificacion.TabIndex = 51
            '
            'UscLabel3
            '
            Me.UscLabel3.AutoSize = True
            Me.UscLabel3.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.UscLabel3.Location = New System.Drawing.Point(5, 114)
            Me.UscLabel3.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.UscLabel3.Name = "UscLabel3"
            Me.UscLabel3.Size = New System.Drawing.Size(93, 13)
            Me.UscLabel3.TabIndex = 50
            Me.UscLabel3.Text = "Tipo identificación"
            '
            'UscLabel2
            '
            Me.UscLabel2.AutoSize = True
            Me.UscLabel2.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.UscLabel2.Location = New System.Drawing.Point(201, 114)
            Me.UscLabel2.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.UscLabel2.Name = "UscLabel2"
            Me.UscLabel2.Size = New System.Drawing.Size(114, 13)
            Me.UscLabel2.TabIndex = 49
            Me.UscLabel2.Text = "Identificación Pasajero"
            '
            'txtReferenceFareDIAN
            '
            Me.txtReferenceFareDIAN.Location = New System.Drawing.Point(398, 42)
            Me.txtReferenceFareDIAN.Margin = New System.Windows.Forms.Padding(1)
            Me.txtReferenceFareDIAN.MaxLength = 12
            Me.txtReferenceFareDIAN.Name = "txtReferenceFareDIAN"
            Me.txtReferenceFareDIAN.Size = New System.Drawing.Size(90, 20)
            Me.txtReferenceFareDIAN.TabIndex = 48
            Me.txtReferenceFareDIAN.Text = "0"
            Me.txtReferenceFareDIAN.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'lblReferenceFareDIAN
            '
            Me.lblReferenceFareDIAN.AutoSize = True
            Me.lblReferenceFareDIAN.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblReferenceFareDIAN.Location = New System.Drawing.Point(396, 23)
            Me.lblReferenceFareDIAN.Margin = New System.Windows.Forms.Padding(1, 0, 1, 0)
            Me.lblReferenceFareDIAN.Name = "lblReferenceFareDIAN"
            Me.lblReferenceFareDIAN.Size = New System.Drawing.Size(92, 13)
            Me.lblReferenceFareDIAN.TabIndex = 47
            Me.lblReferenceFareDIAN.Text = "Precio Referencia"
            '
            'ComboPriceRef
            '
            Me.ComboPriceRef.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.ComboPriceRef.Location = New System.Drawing.Point(494, 86)
            Me.ComboPriceRef.Margin = New System.Windows.Forms.Padding(2)
            Me.ComboPriceRef.Name = "ComboPriceRef"
            Me.ComboPriceRef.Size = New System.Drawing.Size(86, 21)
            Me.ComboPriceRef.TabIndex = 18
            Me.ComboPriceRef.Visible = False
            '
            'lblCodigoComision
            '
            Me.lblCodigoComision.AutoSize = True
            Me.lblCodigoComision.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblCodigoComision.Location = New System.Drawing.Point(473, 138)
            Me.lblCodigoComision.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lblCodigoComision.Name = "lblCodigoComision"
            Me.lblCodigoComision.Size = New System.Drawing.Size(85, 13)
            Me.lblCodigoComision.TabIndex = 45
            Me.lblCodigoComision.Text = "Código Comisión"
            Me.lblCodigoComision.Visible = False
            '
            'UscLabelPriceRef
            '
            Me.UscLabelPriceRef.AutoSize = True
            Me.UscLabelPriceRef.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.UscLabelPriceRef.Location = New System.Drawing.Point(491, 66)
            Me.UscLabelPriceRef.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.UscLabelPriceRef.Name = "UscLabelPriceRef"
            Me.UscLabelPriceRef.Size = New System.Drawing.Size(92, 13)
            Me.UscLabelPriceRef.TabIndex = 46
            Me.UscLabelPriceRef.Text = "Precio Referencia"
            Me.UscLabelPriceRef.Visible = False
            '
            'cboCodigoComission
            '
            Me.cboCodigoComission.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboCodigoComission.Location = New System.Drawing.Point(476, 158)
            Me.cboCodigoComission.Margin = New System.Windows.Forms.Padding(2)
            Me.cboCodigoComission.Name = "cboCodigoComission"
            Me.cboCodigoComission.Size = New System.Drawing.Size(84, 21)
            Me.cboCodigoComission.TabIndex = 44
            Me.cboCodigoComission.Visible = False
            '
            'txtPaxFname
            '
            Me.txtPaxFname.Location = New System.Drawing.Point(154, 86)
            Me.txtPaxFname.Margin = New System.Windows.Forms.Padding(2)
            Me.txtPaxFname.MaxLength = 30
            Me.txtPaxFname.Name = "txtPaxFname"
            Me.txtPaxFname.Size = New System.Drawing.Size(119, 20)
            Me.txtPaxFname.TabIndex = 19
            '
            'lblPaxName
            '
            Me.lblPaxName.AutoSize = True
            Me.lblPaxName.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblPaxName.Location = New System.Drawing.Point(152, 66)
            Me.lblPaxName.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lblPaxName.Name = "lblPaxName"
            Me.lblPaxName.Size = New System.Drawing.Size(49, 13)
            Me.lblPaxName.TabIndex = 43
            Me.lblPaxName.Text = "Nombres"
            '
            'txtTourCode
            '
            Me.txtTourCode.Location = New System.Drawing.Point(398, 158)
            Me.txtTourCode.Margin = New System.Windows.Forms.Padding(2)
            Me.txtTourCode.Name = "txtTourCode"
            Me.txtTourCode.Size = New System.Drawing.Size(72, 20)
            Me.txtTourCode.TabIndex = 25
            '
            'Label16
            '
            Me.Label16.AutoSize = True
            Me.Label16.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.Label16.Location = New System.Drawing.Point(396, 138)
            Me.Label16.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label16.Name = "Label16"
            Me.Label16.Size = New System.Drawing.Size(52, 13)
            Me.Label16.TabIndex = 41
            Me.Label16.Text = "Convenio"
            '
            'dtpReasonDate
            '
            Me.dtpReasonDate.CustomFormat = "dd/MM/yyyy"
            Me.dtpReasonDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpReasonDate.Location = New System.Drawing.Point(6, 160)
            Me.dtpReasonDate.Margin = New System.Windows.Forms.Padding(2)
            Me.dtpReasonDate.Name = "dtpReasonDate"
            Me.dtpReasonDate.Size = New System.Drawing.Size(88, 20)
            Me.dtpReasonDate.TabIndex = 22
            '
            'txtIdentificacion
            '
            Me.txtIdentificacion.Location = New System.Drawing.Point(319, 110)
            Me.txtIdentificacion.Margin = New System.Windows.Forms.Padding(2)
            Me.txtIdentificacion.MaxLength = 30
            Me.txtIdentificacion.Name = "txtIdentificacion"
            Me.txtIdentificacion.Size = New System.Drawing.Size(100, 20)
            Me.txtIdentificacion.TabIndex = 18
            '
            'txtPaxLName
            '
            Me.txtPaxLName.Location = New System.Drawing.Point(6, 86)
            Me.txtPaxLName.Margin = New System.Windows.Forms.Padding(2)
            Me.txtPaxLName.MaxLength = 30
            Me.txtPaxLName.Name = "txtPaxLName"
            Me.txtPaxLName.Size = New System.Drawing.Size(138, 20)
            Me.txtPaxLName.TabIndex = 18
            '
            'txtForeignFare
            '
            Me.txtForeignFare.Location = New System.Drawing.Point(297, 42)
            Me.txtForeignFare.Margin = New System.Windows.Forms.Padding(1)
            Me.txtForeignFare.Name = "txtForeignFare"
            Me.txtForeignFare.Size = New System.Drawing.Size(94, 20)
            Me.txtForeignFare.TabIndex = 15
            Me.txtForeignFare.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'Label15
            '
            Me.Label15.AutoSize = True
            Me.Label15.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.Label15.Location = New System.Drawing.Point(295, 23)
            Me.Label15.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label15.Name = "Label15"
            Me.Label15.Size = New System.Drawing.Size(84, 13)
            Me.Label15.TabIndex = 39
            Me.Label15.Text = "Tarifa Extranjera"
            '
            'Label14
            '
            Me.Label14.AutoSize = True
            Me.Label14.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.Label14.Location = New System.Drawing.Point(491, 23)
            Me.Label14.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label14.Name = "Label14"
            Me.Label14.Size = New System.Drawing.Size(78, 13)
            Me.Label14.TabIndex = 38
            Me.Label14.Text = "Tiq. Promoción"
            '
            'cboSpecialStock
            '
            Me.cboSpecialStock.DropDownWidth = 300
            Me.cboSpecialStock.Location = New System.Drawing.Point(493, 42)
            Me.cboSpecialStock.Margin = New System.Windows.Forms.Padding(1)
            Me.cboSpecialStock.Name = "cboSpecialStock"
            Me.cboSpecialStock.Size = New System.Drawing.Size(85, 21)
            Me.cboSpecialStock.TabIndex = 17
            '
            'Label4
            '
            Me.Label4.AutoSize = True
            Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.Label4.Location = New System.Drawing.Point(8, 138)
            Me.Label4.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label4.Name = "Label4"
            Me.Label4.Size = New System.Drawing.Size(80, 13)
            Me.Label4.TabIndex = 36
            Me.Label4.Text = "Fecha Reserva"
            '
            'lblPaxLastName
            '
            Me.lblPaxLastName.AutoSize = True
            Me.lblPaxLastName.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblPaxLastName.Location = New System.Drawing.Point(5, 66)
            Me.lblPaxLastName.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lblPaxLastName.Name = "lblPaxLastName"
            Me.lblPaxLastName.Size = New System.Drawing.Size(49, 13)
            Me.lblPaxLastName.TabIndex = 35
            Me.lblPaxLastName.Text = "Apellidos"
            '
            'gbTaxes
            '
            Me.gbTaxes.Controls.Add(Me.cmdRemoveTax)
            Me.gbTaxes.Controls.Add(Me.Label10)
            Me.gbTaxes.Controls.Add(Me.txtNet)
            Me.gbTaxes.Controls.Add(Me.lblPerc)
            Me.gbTaxes.Controls.Add(Me.txtPerc)
            Me.gbTaxes.Controls.Add(Me.Label8)
            Me.gbTaxes.Controls.Add(Me.Label7)
            Me.gbTaxes.Controls.Add(Me.cboTaxes)
            Me.gbTaxes.Controls.Add(Me.grdTaxes)
            Me.gbTaxes.Controls.Add(Me.cmdAddTax)
            Me.gbTaxes.Controls.Add(Me.txtTaxValue)
            Me.gbTaxes.Location = New System.Drawing.Point(283, 179)
            Me.gbTaxes.Margin = New System.Windows.Forms.Padding(2)
            Me.gbTaxes.Name = "gbTaxes"
            Me.gbTaxes.Padding = New System.Windows.Forms.Padding(2)
            Me.gbTaxes.Size = New System.Drawing.Size(278, 186)
            Me.gbTaxes.TabIndex = 31
            Me.gbTaxes.TabStop = False
            '
            'cmdRemoveTax
            '
            Me.cmdRemoveTax.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.cmdRemoveTax.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdRemoveTax.Location = New System.Drawing.Point(207, 69)
            Me.cmdRemoveTax.Margin = New System.Windows.Forms.Padding(2)
            Me.cmdRemoveTax.Name = "cmdRemoveTax"
            Me.cmdRemoveTax.Size = New System.Drawing.Size(62, 20)
            Me.cmdRemoveTax.TabIndex = 37
            Me.cmdRemoveTax.Text = "Eliminar"
            Me.cmdRemoveTax.UseVisualStyleBackColor = False
            '
            'Label10
            '
            Me.Label10.AutoSize = True
            Me.Label10.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.Label10.Location = New System.Drawing.Point(4, 50)
            Me.Label10.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label10.Name = "Label10"
            Me.Label10.Size = New System.Drawing.Size(30, 13)
            Me.Label10.TabIndex = 37
            Me.Label10.Text = "Neto"
            '
            'txtNet
            '
            Me.txtNet.Location = New System.Drawing.Point(7, 72)
            Me.txtNet.Margin = New System.Windows.Forms.Padding(2)
            Me.txtNet.MaxLength = 10
            Me.txtNet.Name = "txtNet"
            Me.txtNet.Size = New System.Drawing.Size(38, 20)
            Me.txtNet.TabIndex = 33
            Me.txtNet.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'lblPerc
            '
            Me.lblPerc.AutoSize = True
            Me.lblPerc.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblPerc.Location = New System.Drawing.Point(52, 50)
            Me.lblPerc.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lblPerc.Name = "lblPerc"
            Me.lblPerc.Size = New System.Drawing.Size(15, 13)
            Me.lblPerc.TabIndex = 35
            Me.lblPerc.Text = "%"
            '
            'txtPerc
            '
            Me.txtPerc.Location = New System.Drawing.Point(48, 72)
            Me.txtPerc.Margin = New System.Windows.Forms.Padding(2)
            Me.txtPerc.MaxLength = 4
            Me.txtPerc.Name = "txtPerc"
            Me.txtPerc.Size = New System.Drawing.Size(24, 20)
            Me.txtPerc.TabIndex = 34
            Me.txtPerc.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'Label8
            '
            Me.Label8.AutoSize = True
            Me.Label8.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.Label8.Location = New System.Drawing.Point(76, 50)
            Me.Label8.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label8.Name = "Label8"
            Me.Label8.Size = New System.Drawing.Size(31, 13)
            Me.Label8.TabIndex = 33
            Me.Label8.Text = "Valor"
            '
            'Label7
            '
            Me.Label7.AutoSize = True
            Me.Label7.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.Label7.Location = New System.Drawing.Point(3, 26)
            Me.Label7.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label7.Name = "Label7"
            Me.Label7.Size = New System.Drawing.Size(50, 13)
            Me.Label7.TabIndex = 32
            Me.Label7.Text = "Impuesto"
            '
            'cboTaxes
            '
            Me.cboTaxes.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboTaxes.Location = New System.Drawing.Point(57, 23)
            Me.cboTaxes.Margin = New System.Windows.Forms.Padding(2)
            Me.cboTaxes.Name = "cboTaxes"
            Me.cboTaxes.Size = New System.Drawing.Size(213, 21)
            Me.cboTaxes.TabIndex = 31
            '
            'cmdAddTax
            '
            Me.cmdAddTax.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.cmdAddTax.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdAddTax.Location = New System.Drawing.Point(142, 70)
            Me.cmdAddTax.Margin = New System.Windows.Forms.Padding(2)
            Me.cmdAddTax.Name = "cmdAddTax"
            Me.cmdAddTax.Size = New System.Drawing.Size(61, 20)
            Me.cmdAddTax.TabIndex = 36
            Me.cmdAddTax.Text = "Agregar"
            Me.cmdAddTax.UseVisualStyleBackColor = False
            '
            'txtTaxValue
            '
            Me.txtTaxValue.Location = New System.Drawing.Point(76, 72)
            Me.txtTaxValue.Margin = New System.Windows.Forms.Padding(2)
            Me.txtTaxValue.MaxLength = 12
            Me.txtTaxValue.Name = "txtTaxValue"
            Me.txtTaxValue.Size = New System.Drawing.Size(63, 20)
            Me.txtTaxValue.TabIndex = 35
            Me.txtTaxValue.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'gbItinerary
            '
            Me.gbItinerary.Controls.Add(Me.lblFlight)
            Me.gbItinerary.Controls.Add(Me.txtAirClass)
            Me.gbItinerary.Controls.Add(Me.cboAirClasses)
            Me.gbItinerary.Controls.Add(Me.txtFlightNumber)
            Me.gbItinerary.Controls.Add(Me.Label9)
            Me.gbItinerary.Controls.Add(Me.Label6)
            Me.gbItinerary.Controls.Add(Me.Label5)
            Me.gbItinerary.Controls.Add(Me.cmdAddItinerary)
            Me.gbItinerary.Controls.Add(Me.grdItinerary)
            Me.gbItinerary.Controls.Add(Me.TxtArrivalAirport)
            Me.gbItinerary.Controls.Add(Me.dtpItinDate)
            Me.gbItinerary.Controls.Add(Me.txtDepartureAirport)
            Me.gbItinerary.Location = New System.Drawing.Point(5, 179)
            Me.gbItinerary.Margin = New System.Windows.Forms.Padding(2)
            Me.gbItinerary.Name = "gbItinerary"
            Me.gbItinerary.Padding = New System.Windows.Forms.Padding(2)
            Me.gbItinerary.Size = New System.Drawing.Size(270, 187)
            Me.gbItinerary.TabIndex = 30
            Me.gbItinerary.TabStop = False
            '
            'lblFlight
            '
            Me.lblFlight.AutoSize = True
            Me.lblFlight.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblFlight.Location = New System.Drawing.Point(9, 74)
            Me.lblFlight.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lblFlight.Name = "lblFlight"
            Me.lblFlight.Size = New System.Drawing.Size(92, 13)
            Me.lblFlight.TabIndex = 36
            Me.lblFlight.Text = "Número de Vuelo:"
            '
            'txtAirClass
            '
            Me.txtAirClass.AutoSize = True
            Me.txtAirClass.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.txtAirClass.Location = New System.Drawing.Point(190, 23)
            Me.txtAirClass.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.txtAirClass.Name = "txtAirClass"
            Me.txtAirClass.Size = New System.Drawing.Size(33, 13)
            Me.txtAirClass.TabIndex = 35
            Me.txtAirClass.Text = "Clase"
            '
            'cboAirClasses
            '
            Me.cboAirClasses.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboAirClasses.Location = New System.Drawing.Point(193, 42)
            Me.cboAirClasses.Margin = New System.Windows.Forms.Padding(2)
            Me.cboAirClasses.Name = "cboAirClasses"
            Me.cboAirClasses.Size = New System.Drawing.Size(39, 21)
            Me.cboAirClasses.TabIndex = 29
            '
            'txtFlightNumber
            '
            Me.txtFlightNumber.Location = New System.Drawing.Point(105, 74)
            Me.txtFlightNumber.Margin = New System.Windows.Forms.Padding(2)
            Me.txtFlightNumber.Name = "txtFlightNumber"
            Me.txtFlightNumber.Size = New System.Drawing.Size(71, 20)
            Me.txtFlightNumber.TabIndex = 30
            '
            'Label9
            '
            Me.Label9.AutoSize = True
            Me.Label9.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.Label9.Location = New System.Drawing.Point(107, 23)
            Me.Label9.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label9.Name = "Label9"
            Me.Label9.Size = New System.Drawing.Size(37, 13)
            Me.Label9.TabIndex = 32
            Me.Label9.Text = "Fecha"
            '
            'Label6
            '
            Me.Label6.AutoSize = True
            Me.Label6.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.Label6.Location = New System.Drawing.Point(5, 23)
            Me.Label6.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label6.Name = "Label6"
            Me.Label6.Size = New System.Drawing.Size(38, 13)
            Me.Label6.TabIndex = 31
            Me.Label6.Text = "Origen"
            '
            'Label5
            '
            Me.Label5.AutoSize = True
            Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.Label5.Location = New System.Drawing.Point(52, 23)
            Me.Label5.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label5.Name = "Label5"
            Me.Label5.Size = New System.Drawing.Size(43, 13)
            Me.Label5.TabIndex = 30
            Me.Label5.Text = "Destino"
            '
            'cmdAddItinerary
            '
            Me.cmdAddItinerary.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.cmdAddItinerary.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdAddItinerary.Location = New System.Drawing.Point(193, 72)
            Me.cmdAddItinerary.Margin = New System.Windows.Forms.Padding(2)
            Me.cmdAddItinerary.Name = "cmdAddItinerary"
            Me.cmdAddItinerary.Size = New System.Drawing.Size(64, 20)
            Me.cmdAddItinerary.TabIndex = 31
            Me.cmdAddItinerary.Text = "Agregar"
            Me.cmdAddItinerary.UseVisualStyleBackColor = False
            '
            'TxtArrivalAirport
            '
            Me.TxtArrivalAirport.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
            Me.TxtArrivalAirport.Location = New System.Drawing.Point(54, 42)
            Me.TxtArrivalAirport.Margin = New System.Windows.Forms.Padding(2)
            Me.TxtArrivalAirport.MaxLength = 3
            Me.TxtArrivalAirport.Name = "TxtArrivalAirport"
            Me.TxtArrivalAirport.Size = New System.Drawing.Size(37, 20)
            Me.TxtArrivalAirport.TabIndex = 27
            '
            'dtpItinDate
            '
            Me.dtpItinDate.CustomFormat = "dd/MM/yyyy"
            Me.dtpItinDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpItinDate.Location = New System.Drawing.Point(105, 42)
            Me.dtpItinDate.Margin = New System.Windows.Forms.Padding(2)
            Me.dtpItinDate.Name = "dtpItinDate"
            Me.dtpItinDate.Size = New System.Drawing.Size(83, 20)
            Me.dtpItinDate.TabIndex = 28
            '
            'txtDepartureAirport
            '
            Me.txtDepartureAirport.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
            Me.txtDepartureAirport.Location = New System.Drawing.Point(6, 42)
            Me.txtDepartureAirport.Margin = New System.Windows.Forms.Padding(2)
            Me.txtDepartureAirport.MaxLength = 3
            Me.txtDepartureAirport.Name = "txtDepartureAirport"
            Me.txtDepartureAirport.Size = New System.Drawing.Size(37, 20)
            Me.txtDepartureAirport.TabIndex = 26
            '
            'gbPayments
            '
            Me.gbPayments.Controls.Add(Me.cmdCancel)
            Me.gbPayments.Controls.Add(Me.ComboBoxPayMode)
            Me.gbPayments.Controls.Add(Me.cmdOk)
            Me.gbPayments.Controls.Add(Me.UscLabel1)
            Me.gbPayments.Controls.Add(Me.cmdNewCCard)
            Me.gbPayments.Controls.Add(Me.Label13)
            Me.gbPayments.Controls.Add(Me.txtAuthorization)
            Me.gbPayments.Controls.Add(Me.lblVoucher)
            Me.gbPayments.Controls.Add(Me.txtVoucher)
            Me.gbPayments.Controls.Add(Me.cmdAddPayment)
            Me.gbPayments.Controls.Add(Me.lblValue)
            Me.gbPayments.Controls.Add(Me.cboCards)
            Me.gbPayments.Controls.Add(Me.txtPaymentValue)
            Me.gbPayments.Controls.Add(Me.lblPayment)
            Me.gbPayments.Controls.Add(Me.grdPayment)
            Me.gbPayments.Controls.Add(Me.cboPaymentMethod)
            Me.gbPayments.Controls.Add(Me.txtCardType)
            Me.gbPayments.Location = New System.Drawing.Point(6, 494)
            Me.gbPayments.Margin = New System.Windows.Forms.Padding(2)
            Me.gbPayments.Name = "gbPayments"
            Me.gbPayments.Padding = New System.Windows.Forms.Padding(2)
            Me.gbPayments.Size = New System.Drawing.Size(569, 159)
            Me.gbPayments.TabIndex = 24
            Me.gbPayments.TabStop = False
            Me.gbPayments.Text = "Pagos"
            '
            'cmdCancel
            '
            Me.cmdCancel.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.cmdCancel.Location = New System.Drawing.Point(470, 131)
            Me.cmdCancel.Margin = New System.Windows.Forms.Padding(2)
            Me.cmdCancel.Name = "cmdCancel"
            Me.cmdCancel.Size = New System.Drawing.Size(70, 20)
            Me.cmdCancel.TabIndex = 46
            Me.cmdCancel.Text = "Cancelar"
            Me.cmdCancel.UseVisualStyleBackColor = False
            '
            'ComboBoxPayMode
            '
            Me.ComboBoxPayMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.ComboBoxPayMode.Location = New System.Drawing.Point(6, 131)
            Me.ComboBoxPayMode.Margin = New System.Windows.Forms.Padding(2)
            Me.ComboBoxPayMode.Name = "ComboBoxPayMode"
            Me.ComboBoxPayMode.Size = New System.Drawing.Size(138, 21)
            Me.ComboBoxPayMode.TabIndex = 47
            Me.ComboBoxPayMode.Visible = False
            '
            'cmdOk
            '
            Me.cmdOk.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.cmdOk.Location = New System.Drawing.Point(398, 130)
            Me.cmdOk.Margin = New System.Windows.Forms.Padding(2)
            Me.cmdOk.Name = "cmdOk"
            Me.cmdOk.Size = New System.Drawing.Size(68, 20)
            Me.cmdOk.TabIndex = 45
            Me.cmdOk.Text = "Aceptar"
            Me.cmdOk.UseVisualStyleBackColor = False
            '
            'UscLabel1
            '
            Me.UscLabel1.AutoSize = True
            Me.UscLabel1.Location = New System.Drawing.Point(5, 115)
            Me.UscLabel1.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.UscLabel1.Name = "UscLabel1"
            Me.UscLabel1.Size = New System.Drawing.Size(79, 13)
            Me.UscLabel1.TabIndex = 46
            Me.UscLabel1.Text = "Medio de Pago"
            Me.UscLabel1.Visible = False
            '
            'cmdNewCCard
            '
            Me.cmdNewCCard.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.cmdNewCCard.ImageIndex = 4
            Me.cmdNewCCard.ImageList = Me.imgListToolBar
            Me.cmdNewCCard.Location = New System.Drawing.Point(115, 88)
            Me.cmdNewCCard.Margin = New System.Windows.Forms.Padding(2)
            Me.cmdNewCCard.Name = "cmdNewCCard"
            Me.cmdNewCCard.Size = New System.Drawing.Size(16, 18)
            Me.cmdNewCCard.TabIndex = 45
            Me.cmdNewCCard.UseVisualStyleBackColor = False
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
            '
            'Label13
            '
            Me.Label13.AutoSize = True
            Me.Label13.Location = New System.Drawing.Point(204, 67)
            Me.Label13.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label13.Name = "Label13"
            Me.Label13.Size = New System.Drawing.Size(65, 13)
            Me.Label13.TabIndex = 41
            Me.Label13.Text = "Autorización"
            '
            'txtAuthorization
            '
            Me.txtAuthorization.Enabled = False
            Me.txtAuthorization.Location = New System.Drawing.Point(209, 88)
            Me.txtAuthorization.Margin = New System.Windows.Forms.Padding(2)
            Me.txtAuthorization.Name = "txtAuthorization"
            Me.txtAuthorization.Size = New System.Drawing.Size(63, 20)
            Me.txtAuthorization.TabIndex = 43
            '
            'lblVoucher
            '
            Me.lblVoucher.AutoSize = True
            Me.lblVoucher.Location = New System.Drawing.Point(146, 67)
            Me.lblVoucher.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lblVoucher.Name = "lblVoucher"
            Me.lblVoucher.Size = New System.Drawing.Size(47, 13)
            Me.lblVoucher.TabIndex = 10
            Me.lblVoucher.Text = "Voucher"
            '
            'txtVoucher
            '
            Me.txtVoucher.Enabled = False
            Me.txtVoucher.Location = New System.Drawing.Point(148, 88)
            Me.txtVoucher.Margin = New System.Windows.Forms.Padding(2)
            Me.txtVoucher.Name = "txtVoucher"
            Me.txtVoucher.Size = New System.Drawing.Size(44, 20)
            Me.txtVoucher.TabIndex = 42
            '
            'cmdAddPayment
            '
            Me.cmdAddPayment.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.cmdAddPayment.Location = New System.Drawing.Point(220, 35)
            Me.cmdAddPayment.Margin = New System.Windows.Forms.Padding(2)
            Me.cmdAddPayment.Name = "cmdAddPayment"
            Me.cmdAddPayment.Size = New System.Drawing.Size(66, 20)
            Me.cmdAddPayment.TabIndex = 44
            Me.cmdAddPayment.Text = "Agregar"
            Me.cmdAddPayment.UseVisualStyleBackColor = False
            '
            'lblValue
            '
            Me.lblValue.AutoSize = True
            Me.lblValue.Location = New System.Drawing.Point(112, 14)
            Me.lblValue.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lblValue.Name = "lblValue"
            Me.lblValue.Size = New System.Drawing.Size(31, 13)
            Me.lblValue.TabIndex = 5
            Me.lblValue.Text = "Valor"
            '
            'cboCards
            '
            Me.cboCards.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboCards.DropDownWidth = 200
            Me.cboCards.Enabled = False
            Me.cboCards.Location = New System.Drawing.Point(5, 61)
            Me.cboCards.Margin = New System.Windows.Forms.Padding(2)
            Me.cboCards.Name = "cboCards"
            Me.cboCards.Size = New System.Drawing.Size(104, 21)
            Me.cboCards.TabIndex = 41
            '
            'txtPaymentValue
            '
            Me.txtPaymentValue.Location = New System.Drawing.Point(115, 35)
            Me.txtPaymentValue.Margin = New System.Windows.Forms.Padding(2)
            Me.txtPaymentValue.Name = "txtPaymentValue"
            Me.txtPaymentValue.Size = New System.Drawing.Size(102, 20)
            Me.txtPaymentValue.TabIndex = 39
            Me.txtPaymentValue.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'lblPayment
            '
            Me.lblPayment.AutoSize = True
            Me.lblPayment.Location = New System.Drawing.Point(8, 15)
            Me.lblPayment.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lblPayment.Name = "lblPayment"
            Me.lblPayment.Size = New System.Drawing.Size(79, 13)
            Me.lblPayment.TabIndex = 2
            Me.lblPayment.Text = "Forma de Pago"
            '
            'grdPayment
            '
            Me.grdPayment.AllowSorting = False
            Me.grdPayment.CaptionVisible = False
            Me.grdPayment.DataMember = ""
            Me.grdPayment.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdPayment.Location = New System.Drawing.Point(290, 24)
            Me.grdPayment.Margin = New System.Windows.Forms.Padding(2)
            Me.grdPayment.Name = "grdPayment"
            Me.grdPayment.RowHeaderWidth = 10
            Me.grdPayment.Size = New System.Drawing.Size(262, 89)
            Me.grdPayment.TabIndex = 1
            Me.grdPayment.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
            Me.grdPayment.TabStop = False
            '
            'DataGridTableStyle1
            '
            Me.DataGridTableStyle1.DataGrid = Me.grdPayment
            Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.dgtcPaymentMethod, Me.dgtcValue, Me.dgtcDocumento, Me.dgtcVoucher, Me.dgtcPaymentId})
            Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.DataGridTableStyle1.ReadOnly = True
            Me.DataGridTableStyle1.RowHeaderWidth = 10
            '
            'dgtcPaymentMethod
            '
            Me.dgtcPaymentMethod.Format = ""
            Me.dgtcPaymentMethod.FormatInfo = Nothing
            Me.dgtcPaymentMethod.HeaderText = "Forma de Pago"
            Me.dgtcPaymentMethod.Width = 50
            '
            'dgtcValue
            '
            Me.dgtcValue.Format = "###,###,###.00"
            Me.dgtcValue.FormatInfo = Nothing
            Me.dgtcValue.HeaderText = "Valor"
            Me.dgtcValue.Width = 65
            '
            'dgtcDocumento
            '
            Me.dgtcDocumento.Format = ""
            Me.dgtcDocumento.FormatInfo = Nothing
            Me.dgtcDocumento.HeaderText = "Documento"
            Me.dgtcDocumento.NullText = ""
            Me.dgtcDocumento.Width = 130
            '
            'dgtcVoucher
            '
            Me.dgtcVoucher.Format = ""
            Me.dgtcVoucher.FormatInfo = Nothing
            Me.dgtcVoucher.HeaderText = "Confirmacion"
            Me.dgtcVoucher.NullText = ""
            Me.dgtcVoucher.Width = 30
            '
            'dgtcPaymentId
            '
            Me.dgtcPaymentId.Format = ""
            Me.dgtcPaymentId.FormatInfo = Nothing
            Me.dgtcPaymentId.Width = 0
            '
            'cboPaymentMethod
            '
            Me.cboPaymentMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboPaymentMethod.Location = New System.Drawing.Point(6, 35)
            Me.cboPaymentMethod.Margin = New System.Windows.Forms.Padding(2)
            Me.cboPaymentMethod.Name = "cboPaymentMethod"
            Me.cboPaymentMethod.Size = New System.Drawing.Size(104, 21)
            Me.cboPaymentMethod.TabIndex = 38
            '
            'txtCardType
            '
            Me.txtCardType.Enabled = False
            Me.txtCardType.Location = New System.Drawing.Point(5, 88)
            Me.txtCardType.Margin = New System.Windows.Forms.Padding(2)
            Me.txtCardType.Name = "txtCardType"
            Me.txtCardType.Size = New System.Drawing.Size(98, 20)
            Me.txtCardType.TabIndex = 40
            '
            'frmAirSegment
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.ClientSize = New System.Drawing.Size(602, 656)
            Me.Controls.Add(Me.GroupBox2)
            Me.Controls.Add(Me.GroupBox1)
            Me.Controls.Add(Me.gbPayments)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.Margin = New System.Windows.Forms.Padding(2)
            Me.Name = "frmAirSegment"
            Me.Text = "Productos Aéreos"
            Me.TopMost = True
            CType(Me.grdItinerary, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.grdTaxes, System.ComponentModel.ISupportInitialize).EndInit()
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            Me.GroupBox2.ResumeLayout(False)
            Me.GroupBox2.PerformLayout()
            Me.gbTaxes.ResumeLayout(False)
            Me.gbTaxes.PerformLayout()
            Me.gbItinerary.ResumeLayout(False)
            Me.gbItinerary.PerformLayout()
            Me.gbPayments.ResumeLayout(False)
            Me.gbPayments.PerformLayout()
            CType(Me.grdPayment, System.ComponentModel.ISupportInitialize).EndInit()
            Me.ResumeLayout(False)

        End Sub

#End Region

        Public Property TRMvalue() As Decimal
            Get
                Return mTRM
            End Get
            Set(ByVal Value As Decimal)
                mTRM = Value
            End Set
        End Property

        Public Property CustomerId() As Integer
            Get
                Return mIntCustomerId
            End Get
            Set(ByVal Value As Integer)
                mIntCustomerId = Value
            End Set
        End Property

        Public Property CustomerName() As String
            Get
                Return mstrCustomerName
            End Get
            Set(ByVal Value As String)
                mstrCustomerName = Value
            End Set
        End Property

        Public Property ProductTypeId() As Integer
            Get
                Return mintProductTypeId
            End Get
            Set(ByVal Value As Integer)
                mintProductTypeId = Value
            End Set
        End Property

        Private Function LoadCustomerCbo(ByVal bReasonCode As Boolean, ByVal bCCenter As Boolean, ByVal bEmployeeId As Boolean)
            Dim objDb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
            Dim dsCExtendedProperties As DataSet
            'Dim intTables As Integer
            oParams = New Collection
            objDb.UDLFile = System.Environment.SystemDirectory & "/databasesConnections/" & gstrBackOfficeUDLName
            objDb.SPName = "sp_list_Cust_ExtendedProperties"
            objDb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

            If Me.ReadOnlyItem Then
                cboReasonCode.Enabled = False
                txtReferenceValue.Enabled = False
                dtpReasonDate.Enabled = False
                cboCostCenter.Enabled = False
                cboEmployeeId.Enabled = False

            Else
                cboReasonCode.Enabled = bReasonCode
                txtReferenceValue.Enabled = bReasonCode
                dtpReasonDate.Enabled = bReasonCode
                cboCostCenter.Enabled = bCCenter
                cboEmployeeId.Enabled = bEmployeeId
            End If


            AddParameter("@bReasonCode", bReasonCode, DbType.Boolean)
            AddParameter("@bCCenter", bCCenter, DbType.Boolean)
            AddParameter("@bEmployeeId", bEmployeeId, DbType.Boolean)
            'AddParameter("@bReasonCode", True, DbType.Boolean)
            'AddParameter("@bCCenter", True, DbType.Boolean)
            'AddParameter("@bEmployeeId", True, DbType.Boolean)
            AddParameter("@CUSTOMERID", Me.CustomerId, DbType.Int64)

            If objDb.ExecuteSP(oParams) Then
                dsCExtendedProperties = objDb.Dataset
                objDb = Nothing
                If bCCenter Then
                    RemoveHandler cboCostCenter.SelectedIndexChanged, AddressOf cboCostCenter_SelectedIndexChanged
                    'If dsCExtendedProperties.Tables.Count > 0 Then
                    'cboCostCenter.DataSource = dsCExtendedProperties.Tables(intTables)
                    cboCostCenter.DataSource = dsCExtendedProperties.Tables(0)
                    cboCostCenter.ValueMember = "ID"
                    cboCostCenter.DisplayMember = "CCName"
                    cboCostCenter.Refresh()
                    'intTables += 1
                    AddHandler cboCostCenter.SelectedIndexChanged, AddressOf cboCostCenter_SelectedIndexChanged
                End If

                'End If
                If bEmployeeId Then
                    RemoveHandler cboEmployeeId.SelectedIndexChanged, AddressOf cboEmployeeId_SelectedIndexChanged
                    'If dsCExtendedProperties.Tables.Count > intTables Then
                    'cboEmployeeId.DataSource = dsCExtendedProperties.Tables(intTables)
                    cboEmployeeId.DataSource = dsCExtendedProperties.Tables(1)
                    cboEmployeeId.DisplayMember = "EmpId"
                    cboEmployeeId.ValueMember = "ID"
                    cboEmployeeId.Refresh()
                    'intTables += 1
                    AddHandler cboEmployeeId.SelectedIndexChanged, AddressOf cboEmployeeId_SelectedIndexChanged
                End If

                'End If
                If bReasonCode Then
                    RemoveHandler cboReasonCode.SelectedIndexChanged, AddressOf cboReasonCode_SelectedIndexChanged
                    'If dsCExtendedProperties.Tables.Count > intTables Then
                    cboReasonCode.DataSource = dsCExtendedProperties.Tables(2)
                    cboReasonCode.DisplayMember = "Description"
                    cboReasonCode.ValueMember = "ID"
                    cboReasonCode.Refresh()
                    AddHandler cboReasonCode.SelectedIndexChanged, AddressOf cboReasonCode_SelectedIndexChanged
                End If

                'End If
            End If
        End Function


        Private Function LoadSupplierHandledTQTByPNR(ByVal intSupplierID As Integer) As Boolean
            Dim objDb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
            Dim ds As New DataSet
            Dim blnResult As Boolean
            oParams = New Collection
            objDb.UDLFile = System.Environment.SystemDirectory & "/databasesConnections/" & gstrBackOfficeUDLName
            objDb.SPName = "SP_LOAD_HandledTQTByPNR"
            objDb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            AddParameter("@intSupplierID", intSupplierID, DbType.Int32)

            If objDb.ExecuteSP(oParams) Then
                If objDb.Dataset.Tables.Count >= 1 Then
                    If objDb.Dataset.Tables(0).Rows.Count = 1 Then
                        If Convert.ToInt32(objDb.Dataset.Tables(0).Rows(0)("HandledTQTByPNR")) = 1 Then
                            blnResult = True
                        End If
                    End If
                End If
            Else
                objDb = Nothing
            End If
            Return blnResult
        End Function
        Private Overloads Function AddParameter(ByVal Name As String, ByVal Value As Object, ByVal Type As DbType)
            Dim oParam As New SqlClient.SqlParameter(Name, Value)
            oParam.DbType = Type
            oParams.Add(oParam)
        End Function

        Public Property ReasonCode() As Boolean
            Get
                Return bLoadReasonCode
            End Get
            Set(ByVal Value As Boolean)
                bLoadReasonCode = Value
            End Set
        End Property

        Public Property CostCenter() As Boolean
            Get
                Return bLoadCCenter
            End Get
            Set(ByVal Value As Boolean)
                bLoadCCenter = Value
            End Set
        End Property

        Public Property EmployeeId() As Boolean
            Get
                Return bLoadEmployeeId
            End Get
            Set(ByVal Value As Boolean)
                bLoadEmployeeId = Value
            End Set
        End Property

        Public Property Coin() As String
            Get
                Return CoinIata
            End Get
            Set(ByVal value As String)
                CoinIata = value
            End Set
        End Property

        Private Sub LoadProducts()
            Try
                RemoveHandler cboProducts.SelectedIndexChanged, AddressOf cboProducts_SelectedIndexChanged
                Dim dv As New DataView(mdsProduct.Tables(PRODUCTS), "productTypeId=" & mintProductTypeId, "", DataViewRowState.CurrentRows)
                cboProducts.DataSource = dv
                cboProducts.DisplayMember = "Description"
                cboProducts.ValueMember = "ID"
                AddHandler cboProducts.SelectedIndexChanged, AddressOf cboProducts_SelectedIndexChanged
                cboProducts.SelectedIndex = 0
            Catch ex As Exception

            End Try
            Call RefreshSuppliers()
        End Sub

        Private Sub LoadAirClasses()
            gLoadComboBoxWithBasicTables("AirClasses", cboAirClasses)
        End Sub

        Private Sub LoadAirProduct()
            PopulateFileDetail()
            PopulateTicket()


            If ReadOnlyItem Then
                LockControls()
            ElseIf Me.FromFile Then '
                GroupBox1.Enabled = False
                cboSupplier.Enabled = False
                cboServiceSupplier.Enabled = False
                cboProducts.Enabled = False
                txtSerie.Enabled = False
                txtTktNumber.Enabled = False
                txtTotal.ReadOnly = True
            End If

        End Sub

        Private Function PopulatePayments(ByRef ID As Integer)
            Try
                Dim dvPayment As DataView
                dvPayment = New DataView(dsFile.Tables("Payments"), "Element=" & mIntActualElement, "", DataViewRowState.CurrentRows)

                grdPayment.DataSource = dvPayment

                If (ID <> 0) Then
                    dvPayment = New DataView(dsFile.Tables("Payments"), "Element=" & mIntActualElement & "AND Id =" & ID, "", DataViewRowState.CurrentRows)
                End If

                With grdPayment.TableStyles(0)
                    .MappingName = dvPayment.Table.TableName
                    .GridColumnStyles(0).MappingName = "PaymentMethodDesc"
                    .GridColumnStyles(1).MappingName = "Value"
                    .GridColumnStyles(2).MappingName = "CreditCardNumber"
                    .GridColumnStyles(3).MappingName = "VoucherNumber"
                    .GridColumnStyles(4).MappingName = "Id"
                End With

                If (dvPayment.Count > 0 AndAlso dvPayment.Item(0).Item(2) <> 2) Then
                    cboPaymentMethod.SelectedValue = dvPayment.Item(0).Item(2)
                    cboCards.SelectedValue = dvPayment.Item(0).Item(4)
                    txtVoucher.Text = dvPayment.Item(0).Item(5).ToString()
                    txtAuthorization.Text = dvPayment.Item(0).Item(8).ToString()
                End If
            Catch ex As Exception

            End Try
        End Function

        Public Property Product() As DataSet
            Get
                Return mdsProduct
            End Get
            Set(ByVal Value As DataSet)
                mdsProduct = Value
            End Set
        End Property

        Public Property NewItem() As Boolean
            Get
                Return mbNewItem
            End Get
            Set(ByVal Value As Boolean)
                mbNewItem = Value
            End Set
        End Property

        Public Property PaymentCharacteristics() As DataSet
            Get
                Return mdsPaymentCharacteristics
            End Get
            Set(ByVal Value As DataSet)
                mdsPaymentCharacteristics = Value
            End Set
        End Property

        Private Sub frmAirSegment_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            'If mintProductTypeId = 1 Then
            '    HelpLink.VideoStart("FacturaTktNacional")
            'Else
            '    If mintProductTypeId = 2 Then
            '        HelpLink.VideoStart("FacturaTktInternacional")
            '    End If
            'End If

            If Not api.ExistTag("alkosto", "1") Then
                ComboPriceRef.Enabled = False
            Else
                ComboPriceRef.Enabled = True
            End If
            Const NACIONAL As Integer = 1
            Dim dummy As Object

            RemoveHandler chkchecked.CheckedChanged, AddressOf chkchecked_CheckedChanged


            LoadCustomerCbo(bLoadReasonCode, bLoadCCenter, bLoadEmployeeId)
            LoadSuppliers()
            LoadProducts()
            LoadSpecialStock()
            LoadPriceRef()
            LoadPayModes()
            cboSupplier_SelectedIndexChanged(dummy, e)

            If Me.ProductTypeId = NACIONAL Then
                txtForeignFare.Enabled = False
                txtForeignFare.Text = 0
            Else
                'txtForeignFare.Enabled = True
                txtForeignFare.Enabled = False
            End If

            'If Not ReadOnlyItem Then

            LoadCboPaymentMethods()
            LoadAirClasses()
            LoadTaxesAndAirports(True)
            loading = False
            Call RefreshTaxes()
            'End If

            PopulatePayments(0)
            POPULATETAXES()
            PopulateItinerary()
            AssignExtendedProp()
            gTlbDeActivateNavigation()
            'LoadIataCodes()


            ValidateComissionCode()

            If Not Me.NewItem Then
                LoadAirProduct()
            End If

            AddHandler chkchecked.CheckedChanged, AddressOf chkchecked_CheckedChanged

        End Sub

        Private Sub LoadPayModes()

            Dim ds_paymentmode As New DataSet()

            Dim clsbasictable As New BasicTables.clsBasicTable With {
                .UdlFileName = gstrBackOfficeUDLName
            }
            ds_paymentmode = clsbasictable.LoadPaymentMode()

            ComboBoxPayMode.DataSource = ds_paymentmode.Tables(0)
            ComboBoxPayMode.ValueMember = "id"
            ComboBoxPayMode.DisplayMember = "nombre"




            'If Not api.ExistTag("alkosto", "1") Then
            ComboBoxPayMode.Visible = True
            UscLabel1.Visible = True
            'End If
        End Sub

        Private Sub LoadPriceRef()
            Dim da_price As New DataSet()
            Dim basict As New BasicTables.clsBasicTable With {
                .UdlFileName = gstrBackOfficeUDLName
            }
            da_price = basict.LoadPriceRef()
            ComboPriceRef.DataSource = da_price.Tables(0)
            ComboPriceRef.ValueMember = "id"
            ComboPriceRef.DisplayMember = "Name"



        End Sub

        Private Sub ValidateComissionCode()
            'OJH 12/06/2007
            If Me.MostrarCampoComision Then
                cboEmployeeId.Width = 88
                cboCodigoComission.Visible = True
                lblCodigoComision.Visible = True
                gLoadComboBoxWithBasicTables("CommisionCodes", cboCodigoComission)
            Else
                cboEmployeeId.Width = 160
                cboCodigoComission.Visible = False
                lblCodigoComision.Visible = False
            End If

        End Sub

        Private Function LoadSpecialStock()
            Dim oSpecialStock As New StockSpecial.clsStockSpecial
            oSpecialStock.UdlFileName = gstrBackOfficeUDLName
            oSpecialStock.SupplierID = 0
            oSpecialStock.TravelAgencyID = gintTravelAgencyID
            mdsSpecialStock = oSpecialStock.List

            If Not IsNothing(mdsSpecialStock) Then
                Dim dvSpecialStock As DataView
                If Not cboSupplier.SelectedValue Is Nothing Then
                    dvSpecialStock = New DataView(mdsSpecialStock.Tables(0), "SupplierID=" & cboSupplier.SelectedValue, "", DataViewRowState.CurrentRows)
                    RemoveHandler cboSpecialStock.SelectedIndexChanged, AddressOf cboSpecialStock_SelectedIndexChanged
                    cboSpecialStock.DataSource = dvSpecialStock
                    cboSpecialStock.DisplayMember = "Name"
                    cboSpecialStock.ValueMember = "ID"

                    AddHandler cboSpecialStock.SelectedIndexChanged, AddressOf cboSpecialStock_SelectedIndexChanged
                End If
            End If
        End Function

        'Private Function LoadIataCodes()
        '    Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        '    Dim dsIatas As DataSet
        '    odb.UDLFile = System.Environment.SystemDirectory & "/databasesconnections/" & gstrBackOfficeUDLName
        '    odb.SPName = "sp_list_IATAS_FROM_AGENCY"
        '    odb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        '    oParams = New Collection

        '    AddParameter("@TRAVELAGENCY_ID", gintTravelAgencyID, DbType.Int64)

        '    If odb.ExecuteSP(oParams) Then
        '        dsIatas = odb.Dataset
        '        RemoveHandler cboIataCode.SelectedIndexChanged, AddressOf cboIataCode_SelectedIndexChanged
        '        cboIataCode.DataSource = dsIatas.Tables(0)
        '        cboIataCode.ValueMember = "TRAVELAGENCYBRANCHID"
        '        cboIataCode.DisplayMember = "IataCode"
        '        cboIataCode.SelectedValue = gintTravelAgencyBranchID
        '        AddHandler cboIataCode.SelectedIndexChanged, AddressOf cboIataCode_SelectedIndexChanged
        '    Else
        '        Return Nothing
        '    End If

        'End Function

        Private Function LoadTaxesAndAirports(ByVal bUpdateTaxes As Boolean)
            Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation

            odb.UDLFile = System.Environment.SystemDirectory & "/databasesconnections/" & gstrBackOfficeUDLName
            odb.SPName = "SP_LIST_TAXESANDAIRPORTS"
            odb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            oParams = New Collection

            AddParameter("@intTypeID", 0, DbType.Int64)
            AddParameter("@strName", "", DbType.String)
            loading = True
            If odb.ExecuteSP(oParams) Then
                If bUpdateTaxes Then
                    dsTaxesAndAirports = odb.Dataset
                    cboTaxes.DataSource = dsTaxesAndAirports.Tables(0)
                    cboTaxes.ValueMember = "AmadeusCode"
                    cboTaxes.DisplayMember = "Name"
                End If
            Else
                Return Nothing
            End If

        End Function

        Private Sub LoadCboPaymentMethods()
            RemoveHandler cboPaymentMethod.SelectedIndexChanged, AddressOf cboPaymentMethod_SelectedIndexChanged
            cboPaymentMethod.DataSource = mdsPaymentCharacteristics.Tables(PATMENTMETHODTABLE)
            cboPaymentMethod.DisplayMember = "Name"
            cboPaymentMethod.ValueMember = "Id"
            cboCards.DataSource = mdsPaymentCharacteristics.Tables(PATMENTCARDSTABLE)
            cboCards.DisplayMember = "Number"
            cboCards.ValueMember = "ID"




            AddHandler cboPaymentMethod.SelectedIndexChanged, AddressOf cboPaymentMethod_SelectedIndexChanged
        End Sub

        Public Function LoadSuppliers()
            Const ALLSUPPLIERS As Integer = -1
            Dim oSupplier As New Suppliers.clsSuppliers
            oSupplier.UdlFileName = gstrBackOfficeUDLName
            oSupplier.ThirdParty.TravelAgencyBranchID = gintTravelAgencyBranchID
            dssuppliers = oSupplier.List(ALLSUPPLIERS)
            oSupplier = Nothing
        End Function

        Public Function LockControls()
            cboCards.Enabled = False
            GroupBox1.Enabled = False
            cboPaymentMethod.Enabled = False
            TxtArrivalAirport.Enabled = False
            gbPayments.Enabled = False
            cboSupplier.Enabled = False
            cboServiceSupplier.Enabled = False
            cboProducts.Enabled = False
            txtFare.ReadOnly = True
            txtSerie.ReadOnly = True
            txtTktNumber.ReadOnly = True
            txtTotal.ReadOnly = True
            txtPaymentValue.ReadOnly = True
            txtPaxFname.ReadOnly = True
            txtPaxLName.ReadOnly = True
            gbItinerary.Enabled = False
            gbTaxes.Enabled = False
            txtTourCode.Enabled = False
            cboSpecialStock.Enabled = False
            'GroupBox2.Enabled = False
            cmdOk.Enabled = False
            cboCodigoComission.Enabled = False
            ComboPriceRef.Enabled = False
            txtReferenceFareDIAN.Enabled = False
        End Function

        Public Function MapDataset(ByRef File As DataSet)
            dsFile = File
        End Function

        Public Property ActualRow() As Integer
            Get
                Return mIntActualRow
            End Get
            Set(ByVal Value As Integer)
                mIntActualRow = Value
            End Set
        End Property

        Public Property ActualElement() As Integer
            Get
                Return mIntActualElement
            End Get
            Set(ByVal Value As Integer)
                mIntActualElement = Value
            End Set
        End Property

        Private Function PopulateItinerary()
            Dim dvItinerary As DataView
            dvItinerary = New DataView(dsFile.Tables("Itinerary"), "Element=" & mIntActualElement, "", DataViewRowState.CurrentRows)
            grdItinerary.DataSource = dvItinerary

            With grdItinerary.TableStyles(0)
                .MappingName = dvItinerary.Table.TableName
                .GridColumnStyles(0).MappingName = "DepartureAirportIATACode"
                .GridColumnStyles(1).MappingName = "ArrivalAirportIATACode"
                .GridColumnStyles(2).MappingName = "DepartureDate"
            End With
        End Function

        Private Function POPULATETAXES()
            Dim dv As DataView
            dv = New DataView(dsFile.Tables("FileTaxes"), "Element=" & mIntActualElement, "", DataViewRowState.CurrentRows)

            With grdTaxes.TableStyles(0)
                .MappingName = dv.Table.TableName
                .GridColumnStyles(0).MappingName = "TaxDesc"
                .GridColumnStyles(1).MappingName = "Value"
                .GridColumnStyles(2).MappingName = "Id"
            End With
            grdTaxes.DataSource = dv
        End Function

        Private Function PopulateTicket()
            Dim dv As DataView
            Dim drTicket() As DataRow



            drTicket = dsFile.Tables("Ticket").Select("Element=" & mIntActualElement)
            txtSerie.Text = drTicket(0).Item("SerieNumber")

            txtTktNumber.Text = drTicket(0).Item("TicketNumber")
            If Not IsDBNull(drTicket(0).Item("SecondTicket")) Then txtSecondTkt.Text = drTicket(0).Item("SecondTicket")
            'If Not IsDBNull(drTicket(0).Item("Secondvalue")) Then txtSecondValue.Text = drTicket(0).Item("SecondValue")
            'If Not IsDBNull(drTicket(0).Item("CouponNumber")) Then txtCouponNumber.Text = drTicket(0).Item("CouponNumber")
            'cboIataCode.Text = drTicket(0).Item("Iatacode")
            Try
                cboSpecialStock.SelectedValue = drTicket(0).Item("StockSpecialId")
            Catch ex As Exception

            End Try

            chkisElectronic.Checked = drTicket(0).Item("IsElectronic")
            chkchecked.Checked = drTicket(0).Item("IsChecked")
            chkIsconjuncted.Checked = drTicket(0).Item("IsConjunted")
        End Function

        Private Function PopulateFileDetail()
            Dim dv As DataView
            Dim drFileDetail() As DataRow
            Dim drPaymentInfo() As DataRow

            If dsFile.Tables("Payments").Select("Element=" & mIntActualElement).Length > 0 Then
                drPaymentInfo = dsFile.Tables("Payments").Select("Element=" & mIntActualElement)
                If Not IsDBNull(drPaymentInfo(0).Item("VoucherNumber")) Then
                    Me.txtVoucher.Text = drPaymentInfo(0).Item("VoucherNumber")
                End If
                If Not IsDBNull(drPaymentInfo(0).Item("Authorization")) Then
                    Me.txtAuthorization.Text = drPaymentInfo(0).Item("Authorization")
                End If
            End If

            drFileDetail = dsFile.Tables("Filedetails").Select("Element=" & mIntActualElement)
            txtFare.Text = Format(drFileDetail(0).Item("Fare"), "###,###,###.00")
            If Not IsDBNull(drFileDetail(0).Item("ReferenceFareDIAN")) Then
                txtReferenceFareDIAN.Text = Format(drFileDetail(0).Item("ReferenceFareDIAN"), "###,###,###")
            Else
                txtReferenceFareDIAN.Text = Format(0, "###,###,###")
            End If

            If Not IsDBNull(drFileDetail(0).Item("ForeignFare")) Then
                txtForeignFare.Text = Format(drFileDetail(0).Item("ForeignFare"), "###,###,###.00")
            End If

            If Not IsDBNull(drFileDetail(0).Item("TourCode")) Then
                txtTourCode.Text = drFileDetail(0).Item("TourCode")
            End If

            txtTotal.Text = Format(drFileDetail(0).Item("FareWithTaxes"), "###,###,###.00")
            decTotal = txtTotal.Text

            txtPaxFname.Text = drFileDetail(0).Item("PaxFirstName")


            txtPaxLName.Text = drFileDetail(0).Item("PaxLastName")

            If Not IsDBNull(drFileDetail(0).Item("TipoIDentPax")) Then
                cboTipoIdentificacion.Text = drFileDetail(0).Item("TipoIDentPax")
            End If
            If Not IsDBNull(drFileDetail(0).Item("NumIdentPAX")) Then
                txtIdentificacion.Text = drFileDetail(0).Item("NumIdentPAX")
            End If




            If Not IsDBNull(drFileDetail(0).Item("PriceRefID")) Then
                ComboPriceRef.SelectedValue = drFileDetail(0).Item("PriceRefID")
            Else
                ComboPriceRef.SelectedValue = 0
            End If

            If Not IsDBNull(drFileDetail(0).Item("ModesPayment")) Then
                ComboBoxPayMode.SelectedValue = drFileDetail(0).Item("ModesPayment")
            Else
                ComboBoxPayMode.SelectedValue = 0
            End If

            If Me.MostrarCampoComision Then
                If Not IsDBNull(drFileDetail(0).Item("CommisionCodeId")) Then
                    If drFileDetail(0).Item("CommisionCodeId") <> 0 Then
                        Me.cboCodigoComission.SelectedValue = drFileDetail(0).Item("CommisionCodeId")
                    End If
                End If
            End If

            If Not IsDBNull(drFileDetail(0).Item("TourCode")) Then txtTourCode.Text = drFileDetail(0).Item("TourCode")
            Try
                Dim oDummy As Object
                cboProducts.SelectedValue = drFileDetail(0).Item("ProductID")
                cboSupplier.SelectedValue = drFileDetail(0).Item("SupplierId")
                cboServiceSupplier.SelectedValue = drFileDetail(0).Item("ServiceSupplierId")
                cboSupplier_SelectedIndexChanged(oDummy, oDummy)
            Catch EX As Exception

            End Try

            If Not IsDBNull(drFileDetail(0).Item("ReferenceValue")) Then
                txtReferenceValue.Text = drFileDetail(0).Item("ReferenceValue")
            Else

                txtReferenceValue.Text = 0
            End If


            If txtReferenceValue.Enabled Then
                dtpReasonDate.Value = drFileDetail(0).Item("ReferenceDate")
            End If
            If cboReasonCode.Enabled Then
                If Not IsDBNull(drFileDetail(0).Item("CReasonCodeId")) And drFileDetail(0).Item("CReasonCodeId") > 0 Then
                    cboReasonCode.SelectedValue = drFileDetail(0).Item("CReasonCodeId")
                End If
            End If

            If cboEmployeeId.Enabled Then
                If Not IsDBNull(drFileDetail(0).Item("CEmyId")) And drFileDetail(0).Item("CEmyId") > 0 Then
                    cboEmployeeId.SelectedValue = drFileDetail(0).Item("CEmyId")
                End If
            End If

            If cboCostCenter.Enabled Then
                If Not IsDBNull(drFileDetail(0).Item("CCostCenterId")) And drFileDetail(0).Item("CCostCenterId") > 0 Then
                    cboCostCenter.SelectedValue = drFileDetail(0).Item("CCostCenterId")
                End If
            End If
        End Function

        Private Sub cboReasonCode_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboReasonCode.SelectedIndexChanged
            If Not ReadOnlyItem Then
                dsFile.Tables("Filedetails").Rows(Me.ActualRow).Item("CReasonCodeId") = cboReasonCode.SelectedValue
                dsFile.Tables("Filedetails").Rows(Me.ActualRow).Item("ReasonCodeDesc") = cboReasonCode.Text
            End If
        End Sub

        Private Sub cboCostCenter_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboCostCenter.SelectedIndexChanged
            If Not ReadOnlyItem And dsFile.Tables("Filedetails").Rows(Me.ActualRow).Item("CCostCenterId") > 0 Then
                dsFile.Tables("Filedetails").Rows(Me.ActualRow).Item("CCostCenterId") = cboCostCenter.SelectedValue
                dsFile.Tables("Filedetails").Rows(Me.ActualRow).Item("CostCenterDesc") = cboCostCenter.Text
            End If
        End Sub

        Private Sub cboEmployeeId_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboEmployeeId.SelectedIndexChanged
            If Not ReadOnlyItem Then
                dsFile.Tables("Filedetails").Rows(Me.ActualRow).Item("CEmyId") = cboEmployeeId.SelectedValue
                dsFile.Tables("Filedetails").Rows(Me.ActualRow).Item("EmployeeIdDesc") = cboEmployeeId.Text
            End If
        End Sub

        Private Sub cmdPrevius_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdPrevius.Click
            Dim dr As DataRow
            If Me.ActualRow > 0 Then
                Me.ActualRow -= 1
                dr = dsFile.Tables("FileDetails").Rows(Me.ActualRow)
                Me.ActualElement = dr.Item("Element")
                LoadAirProduct()
            End If
        End Sub

        Private Sub AssignExtendedProp()

            ' If Not ReadOnlyItem Then

            If Me.ReasonCode Then
                If cboReasonCode.SelectedValue Is Nothing Then
                    dsFile.Tables("Filedetails").Rows(Me.ActualRow).Item("CReasonCodeId") = 0
                    dsFile.Tables("Filedetails").Rows(Me.ActualRow).Item("ReasonCodeDesc") = "-"

                Else
                    If IsDBNull(dsFile.Tables("Filedetails").Rows(Me.ActualRow).Item("CReasonCodeId")) Then
                        dsFile.Tables("Filedetails").Rows(Me.ActualRow).Item("CReasonCodeId") = cboReasonCode.SelectedValue
                        dsFile.Tables("Filedetails").Rows(Me.ActualRow).Item("ReasonCodeDesc") = cboReasonCode.Text
                    Else
                        If dsFile.Tables("Filedetails").Rows(Me.ActualRow).Item("CReasonCodeId") = 0 Then
                            dsFile.Tables("Filedetails").Rows(Me.ActualRow).Item("CReasonCodeId") = cboReasonCode.SelectedValue
                            dsFile.Tables("Filedetails").Rows(Me.ActualRow).Item("ReasonCodeDesc") = cboReasonCode.Text
                        Else
                            Try
                                Me.cboReasonCode.SelectedValue = dsFile.Tables("Filedetails").Rows(Me.ActualRow).Item("CReasonCodeId")
                            Catch
                                MessageBox.Show("Razón no cargada", "", MessageBoxButtons.OK, MessageBoxIcon.Error)
                            End Try
                        End If
                    End If
                End If
            Else
                RemoveHandler cboReasonCode.SelectedIndexChanged, AddressOf cboReasonCode_SelectedIndexChanged
                Me.cboReasonCode.SelectedIndex = -1
                AddHandler cboReasonCode.SelectedIndexChanged, AddressOf cboReasonCode_SelectedIndexChanged
            End If

            If Me.CostCenter Then
                If cboCostCenter.SelectedValue Is Nothing Then
                    dsFile.Tables("Filedetails").Rows(Me.ActualRow).Item("CCostCenterId") = 0
                    dsFile.Tables("Filedetails").Rows(Me.ActualRow).Item("CostCenterDesc") = "-"
                Else
                    If IsDBNull(dsFile.Tables("Filedetails").Rows(Me.ActualRow).Item("CCostCenterId")) Then

                        If Not ReadOnlyItem Then
                            dsFile.Tables("Filedetails").Rows(Me.ActualRow).Item("CCostCenterId") = cboCostCenter.SelectedValue
                            dsFile.Tables("Filedetails").Rows(Me.ActualRow).Item("CostCenterDesc") = cboCostCenter.Text
                        End If
                    Else
                        If dsFile.Tables("Filedetails").Rows(Me.ActualRow).Item("CCostCenterId") = 0 Then

                            If Not ReadOnlyItem Then
                                dsFile.Tables("Filedetails").Rows(Me.ActualRow).Item("CCostCenterId") = cboCostCenter.SelectedValue
                                dsFile.Tables("Filedetails").Rows(Me.ActualRow).Item("CostCenterDesc") = cboCostCenter.Text
                            End If
                        Else
                            Try
                                Me.cboCostCenter.SelectedValue = dsFile.Tables("Filedetails").Rows(Me.ActualRow).Item("CCostCenterId")
                            Catch
                                MessageBox.Show("Centro de costo no cargado", "", MessageBoxButtons.OK, MessageBoxIcon.Error)
                            End Try
                        End If
                    End If
                End If
            Else
                RemoveHandler cboCostCenter.SelectedIndexChanged, AddressOf cboCostCenter_SelectedIndexChanged
                Me.cboCostCenter.SelectedIndex = -1
                AddHandler cboCostCenter.SelectedIndexChanged, AddressOf cboCostCenter_SelectedIndexChanged
            End If

            If Me.EmployeeId Then
                If cboEmployeeId.SelectedValue Is Nothing Then
                    dsFile.Tables("Filedetails").Rows(Me.ActualRow).Item("CEmyId") = 0
                    dsFile.Tables("Filedetails").Rows(Me.ActualRow).Item("EmployeeIdDesc") = "-"
                Else
                    If IsDBNull(dsFile.Tables("Filedetails").Rows(Me.ActualRow).Item("CEmyId")) Then
                        dsFile.Tables("Filedetails").Rows(Me.ActualRow).Item("CEmyId") = cboEmployeeId.SelectedValue
                        dsFile.Tables("Filedetails").Rows(Me.ActualRow).Item("EmployeeIdDesc") = cboEmployeeId.Text
                    Else
                        If dsFile.Tables("Filedetails").Rows(Me.ActualRow).Item("CEmyId") = 0 Then
                            dsFile.Tables("Filedetails").Rows(Me.ActualRow).Item("CEmyId") = cboEmployeeId.SelectedValue
                            dsFile.Tables("Filedetails").Rows(Me.ActualRow).Item("EmployeeIdDesc") = cboEmployeeId.Text
                        Else
                            Try
                                Me.cboEmployeeId.SelectedValue = dsFile.Tables("Filedetails").Rows(Me.ActualRow).Item("CEmyId")
                            Catch ex As Exception
                                MessageBox.Show("Empleado no cargado, "", MessageBoxButtons.OK, MessageBoxIcon.Error")
                            End Try
                        End If
                    End If
                End If
            Else
                RemoveHandler cboEmployeeId.SelectedIndexChanged, AddressOf cboEmployeeId_SelectedIndexChanged
                Me.cboEmployeeId.SelectedIndex = -1
                AddHandler cboEmployeeId.SelectedIndexChanged, AddressOf cboEmployeeId_SelectedIndexChanged
            End If
        End Sub

        Private Sub cmdNext_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdNext.Click
            Dim dr As DataRow
            If Me.ActualRow < dsFile.Tables("Filedetails").Rows.Count - 1 Then
                Me.ActualRow += 1
                dr = dsFile.Tables("FileDetails").Rows(Me.ActualRow)
                Me.ActualElement = dr.Item("Element")
                LoadAirProduct()
            End If
        End Sub

        Private Sub txtSerie_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSerie.LostFocus
            Dim oticket As clsTicket
            Dim dsTicket As DataSet
            Dim ENPROCESO As Integer = 5
            If Not HandledPNR Then

                If txtSerie.Text.Length = 4 And Len(txtTktNumber.Text) = 0 And Me.chkisElectronic.Checked = False And ReadOnlyItem = False Then

                    'If Not ReadOnlyItem Then

                    oticket = New clsTicket
                    oticket.UDLFileName = gstrBackOfficeUDLName
                    oticket.Serie = txtSerie.Text
                    If Me.ProductTypeId = 1 Then oticket.National = True
                    oticket.SupplierId = cboSupplier.SelectedValue
                    oticket.TravelAgencyBranchID = gintTravelAgencyBranchID
                    dsTicket = oticket.ListFromSerie()
                    If Not IsNothing(dsTicket) Then
                        If dsTicket.Tables(0).Rows.Count > 0 Then
                            oticket.Number = dsTicket.Tables(0).Rows(0).Item("TicketNumber")
                            txtTktNumber.Text = dsTicket.Tables(0).Rows(0).Item("TicketNumber")
                            txtSerie.Tag = dsTicket.Tables(0).Rows(0).Item("Id")
                            txtTktNumber.Tag = dsTicket.Tables(0).Rows(0).Item("TicketNumber")
                            oticket.LockTicket(ENPROCESO)
                        Else
                            txtSerie.Tag = 0
                        End If
                    End If
                End If
            Else
                If txtSerie.Text.Length = 6 And Len(txtTktNumber.Text) = 0 And Me.chkisElectronic.Checked = True And ReadOnlyItem = False Then
                    Dim oTicketA As New clsTicket
                    Dim PORFACTURAR As Integer = 2

                    If ReadOnlyItem = False Then

                        txtTktNumber.Text = ObtenerTicketSiguienteporPNR(txtSerie.Text)

                        If txtTktNumber.Tag <> txtTktNumber.Text And Len(txtTktNumber.Text) > 0 Then
                            oTicketA.UDLFileName = gstrBackOfficeUDLName
                            oTicketA.Id = txtSerie.Tag
                            'Libero anterior
                            oTicketA.ReleaseTicket()

                            If ExistTicketActualInvoice(txtSerie.Text, txtTktNumber.Text) Then
                                txtSerie.Tag = "-1"
                                txtTktNumber.Text = ""
                                txtTktNumber.Tag = " "
                                txtTktNumber.Focus()
                                MessageBox.Show("Tiquete ya se encuentra en la factura actual", "Facturacion", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                                Exit Sub
                            End If
                        Else
                            txtTktNumber.Text = "000001"
                            Me.LostFocustxtTktNumber()
                        End If

                    End If


                End If

            End If

        End Sub

        Private Sub cboProducts_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboProducts.SelectedIndexChanged
            Call RefreshSuppliers()
            Call RefreshTaxes()
        End Sub

        Private Function RefreshSuppliers()
            RemoveHandler cboSupplier.SelectedIndexChanged, AddressOf cboSupplier_SelectedIndexChanged
            If Not cboProducts.SelectedValue Is Nothing Then
                Dim dv As New DataView(dssuppliers.Tables(0), "ProductId=" & cboProducts.SelectedValue, "", DataViewRowState.CurrentRows)
                Dim dvServiceSupplier As New DataView(dssuppliers.Tables(0), "ProductId=" & cboProducts.SelectedValue, "", DataViewRowState.CurrentRows)
                cboSupplier.DataSource = dv
                cboSupplier.DisplayMember = "Name"
                cboSupplier.ValueMember = "SupplierID"

                '' --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

                'como se puede validar el dígito de verificación??

                'cboSupplier.DrawMode = DrawMode.OwnerDrawFixed

                'Dim objAllSuppliers As New Suppliers.clsSuppliers
                'Dim dsAllSuppliers As DataSet

                'With objAllSuppliers
                '    .UdlFileName = gstrBackOfficeUDLName
                '    .ThirdParty.TravelAgencyBranchID = gintTravelAgencyBranchID
                '    .ThirdParty.DocumentNumber = "%"
                '    .ThirdParty.FirstName = "%"
                '    .ThirdParty.LastName = "%"

                '    dsAllSuppliers = .List
                'End With

                'Dim dtInfoCustomers As New DataTable()
                'dtInfoCustomers = dsAllSuppliers.Tables(0)
                'cboSupplier.DrawMode = DrawMode.OwnerDrawFixed

                'Dim lstInvalidSuppliers As New List(Of String)

                'For Each item As DataRow In dtInfoCustomers.AsEnumerable().Where(Function(f) (f.Field(Of Integer)("DocumentTypeID") = 1 Or f.Field(Of Integer)("DocumentTypeID") = 4))

                '    If (Regex.IsMatch(item("DocumentNumber").ToString(), "[^0-9]")) Then
                '        lstInvalidSuppliers.Add(item("FirstName").ToString())
                '    End If

                '    If item("DocumentTypeID").ToString() = "1" Then
                '        ''VALIDACIONES PARA CÉDULA
                '        If item("DocumentNumber").ToString().Length < 5 Or item("DocumentNumber").ToString().Length > 10 Then
                '            lstInvalidSuppliers.Add(item("FirstName").ToString())
                '        End If
                '    ElseIf item("DocumentTypeID").ToString() = "4" Then
                '        ''VALIDACIONES PARA EL NIT
                '        If item("DocumentNumber").ToString().Length < 9 Then
                '            lstInvalidSuppliers.Add(item("FirstName").ToString())
                '        End If
                '        'como se puede validar el dígito de verificación??
                '        'If .ThirdParty.MstrDigitVerification1 < 0 Then
                '        '    lstInvalidSuppliers.Add(item("FirstName").ToString())
                '        'End If
                '    End If

                'Next

                '' --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------





                cboServiceSupplier.DataSource = dvServiceSupplier
                cboServiceSupplier.DisplayMember = "Name"
                cboServiceSupplier.ValueMember = "SupplierID"
            End If
            AddHandler cboSupplier.SelectedIndexChanged, AddressOf cboSupplier_SelectedIndexChanged
        End Function

        Dim dvTax As DataView
        Private Function RefreshTaxes()
            Dim drRows() As DataRow
            loading = True
            If Not cboProducts.SelectedValue Is Nothing Then
                drRows = mdsProduct.Tables(SUBPRODUCTS).Select("ProductID=" & cboProducts.SelectedValue)

                If drRows.GetLength(0) > 0 Then

                    If dsTaxesAndAirports Is Nothing Then
                        LoadTaxesAndAirports(True)

                    End If

                    dvTax = New DataView(dsTaxesAndAirports.Tables(0), "Subproductid=" & drRows(0).Item("Id"), "", DataViewRowState.CurrentRows)
                    cboTaxes.DataSource = dvTax
                    cboTaxes.ValueMember = "AmadeusCode"
                    cboTaxes.DisplayMember = "Name"
                    loading = False
                End If
            End If
        End Function

        Private Function RefreshPaymentCards()
            Const CREDITCARD As Integer = 1
            If cboPaymentMethod.SelectedValue = CREDITCARD And cboPaymentMethod.Focused Then    'And NewItem

                Dim result As Integer = MessageBox.Show("¿La tarjeta a utilizar es una tarjeta crédito propia de la agencia?", "Facturación", MessageBoxButtons.YesNo)
                If result = DialogResult.Yes Then
                    cboCards.DataSource = mdsPaymentCharacteristics.Tables("TCpropia")
                    cboCards.DisplayMember = "Number"
                    cboCards.ValueMember = "ID"
                    cmdNewCCard.Enabled = False
                Else
                    cboCards.DataSource = mdsPaymentCharacteristics.Tables(PATMENTCARDSTABLE)
                    cboCards.DisplayMember = "Number"
                    cboCards.ValueMember = "ID"
                    cmdNewCCard.Enabled = True
                End If


                If mdsPaymentCharacteristics.Tables(PATMENTCARDSTABLE).Rows.Count = 0 And cboCards.DataSource.ToString <> "TCpropia" Then
                    cboCards.Enabled = False
                    txtCardType.Text = ""
                    MessageBox.Show("El Cliente no posee tarjetas de Credito", "Pago", MessageBoxButtons.OK)
                Else
                    cboCards.Enabled = True
                    txtVoucher.Text = ""
                    txtVoucher.Enabled = True
                    txtAuthorization.Enabled = True
                End If
            Else
                cboCards.Enabled = False
                txtCardType.Text = ""
                txtVoucher.Text = ""
                txtVoucher.Enabled = False
                txtAuthorization.Enabled = False
            End If
        End Function

        Private Sub cboPaymentMethod_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboPaymentMethod.SelectedIndexChanged
            RefreshPaymentCards()
        End Sub

        Private Sub cboCards_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboCards.SelectedIndexChanged
            Try
                txtCardType.Text = mdsPaymentCharacteristics.Tables(PATMENTCARDSTABLE).Rows(cboCards.SelectedIndex).Item("Name")
            Catch ex As Exception

            End Try
        End Sub

        Private Sub cmdAddPayment_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAddPayment.Click
            Dim dr As DataRow
            Dim drPayment() As DataRow
            Dim TotalPayments As Decimal
            Dim PaymentRest As Long
            Dim Voucher As String
            Dim CardId As Integer

            If Trim(txtPaymentValue.Text) = "" Or Not IsNumeric(txtPaymentValue.Text) Then
                MessageBox.Show("Valor de Pago no Valido", "Pagos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If
            If cboPaymentMethod.SelectedValue = 1 Then 'Tarjeta
                If Trim(txtVoucher.Text) = "" Then
                    MessageBox.Show("Codigo de Confimacion no Valido", "Pagos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If
                If Trim(Me.cboCards.Text) = "" Then
                    MessageBox.Show("Por favor seleccione el número de tarjeta de crédito", "Pagos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If
                Voucher = txtVoucher.Text
                CardId = cboCards.SelectedValue
            End If

            drPayment = dsFile.Tables("Payments").Select("Element=" & Me.ActualElement)
            For Each dr In drPayment
                TotalPayments += dr.Item("Value")
            Next

            TotalPayments = TotalPayments + CDec(txtPaymentValue.Text)
            If IsNumeric(txtTotal.Text) Then
                If CDec(txtTotal.Text) < TotalPayments Then
                    MessageBox.Show("Valor de total de pago supera el total del producto", "Pagos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If
            Else
                MessageBox.Show("Valor de tarifa no valido", "Pagos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            dr = dsFile.Tables("Payments").NewRow
            If dsFile.Tables("Payments").Rows.Count > 0 Then
                'Valido que el registro no este borrrado
                If Not dsFile.Tables("Payments").Rows(dsFile.Tables("Payments").Rows.Count - 1).RowState = DataRowState.Deleted Then
                    dr.Item("Id") = dsFile.Tables("Payments").Rows(dsFile.Tables("Payments").Rows.Count - 1).Item("Id") + 1
                Else
                    'Hay un nuevo registo en la modificacion de expediente
                    dr.Item("Id") = 1
                End If
            Else
                dr.Item("Id") = 1
            End If

            dr.Item("PaymentMethodId") = cboPaymentMethod.SelectedValue
            dr.Item("PaymentMethodDesc") = cboPaymentMethod.Text
            dr.Item("FileDetailId") = Me.ActualElement
            dr.Item("Element") = Me.ActualElement
            dr.Item("Value") = CDec(txtPaymentValue.Text)
            dr.Item("Authorization") = txtAuthorization.Text
            dr.Item("VoucherNumber") = Voucher

            If CardId <> 0 Then
                dr.Item("CardId") = CardId
                dr.Item("CreditCardNumber") = cboCards.Text
            End If
            dsFile.Tables("Payments").Rows.Add(dr)
            txtPaymentValue.Text = ""
            PopulatePayments(dr.Item("Id"))

            If CDec(txtTotal.Text) - TotalPayments > 0 Then
                txtPaymentValue.Text = Format(CDec(txtTotal.Text) - TotalPayments, "###,###,###.00")
            End If


        End Sub

        Private Sub txtFare_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtFare.LostFocus
            If IsNumeric(txtFare.Text) Then
                decTotal = CDec(txtFare.Text) + TaxesTotal()
                txtTotal.Text = Format(decTotal, "###,###,###.00")
                txtFare.Text = Format(CDec(txtFare.Text), "###,###,###.00")
                CalculateActualTax(True)
            End If
        End Sub

        Private Function TaxesTotal() As Decimal
            Dim drs() As DataRow
            Dim dr As DataRow
            Dim decTTotal As Decimal
            drs = dsFile.Tables("FileTaxes").Select("Element=" & Me.ActualElement)
            For Each dr In drs
                decTTotal += dr.Item("Value")
            Next
            Return decTTotal
        End Function

        Private Sub cmdAddItinerary_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAddItinerary.Click
            Const NOTREFUND As Integer = 0
            Dim dr As DataRow
            If Not grdItinerary.DataSource Is Nothing Then
                If grdItinerary.DataSource.count > 3 Then
                    MessageBox.Show("Maximo 4 trayectos", "Itinerario", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If
            End If

            If txtDepartureAirport.Text.Length = 3 And TxtArrivalAirport.Text.Length = 3 Then
                dr = dsFile.Tables("Itinerary").NewRow()
                dr.Item("DepartureAirportIATACode") = txtDepartureAirport.Text
                dr.Item("ArrivalAirportIATACode") = TxtArrivalAirport.Text
                dr.Item("DepartureDate") = dtpItinDate.Value
                dr.Item("ArrivalDate") = dtpItinDate.Value
                dr.Item("FileDetailId") = Me.ActualElement
                dr.Item("Element") = Me.ActualElement
                dr.Item("Refund") = NOTREFUND
                dr.Item("FlightNumber") = txtFlightNumber.Text
                dr.Item("AirClassId") = cboAirClasses.SelectedValue
                dr.Item("Id") = Int(Rnd() * 1000) 'dsFile.Tables("Itinerary").Rows.Count + 1
                dsFile.Tables("Itinerary").Rows.Add(dr)
                PopulateItinerary()
                txtDepartureAirport.SelectAll()
                txtDepartureAirport.Focus()
            End If
        End Sub

        Private Sub txtDepartureAirport_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtDepartureAirport.TextChanged
            Dim dr() As DataRow
            Dim ofrmAirports As frmSearchAirports

            If Len(txtDepartureAirport.Text) = 3 Then
                dr = dsTaxesAndAirports.Tables(AIRPORTSTABLE).Select("IATACODE='" & txtDepartureAirport.Text & "'")
                If dr.GetLength(0) = 0 Then
                    txtDepartureAirport.SelectAll()
                    ofrmAirports = New frmSearchAirports
                    ofrmAirports.txtValue.Text = txtDepartureAirport.Text
                    ofrmAirports.ShowDialog()
                    If ofrmAirports.ok Then
                        txtDepartureAirport.Text = ofrmAirports.AirportIATACode
                    Else
                        txtDepartureAirport.Text = ""
                    End If
                Else
                    TxtArrivalAirport.Focus()
                    TxtArrivalAirport.SelectAll()
                End If
            End If
        End Sub

        Private Sub cmdCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdCancel.Click
            Call Cancel()
        End Sub

        Private PushCancelButton As Boolean

        Private Function Cancel()

            Dim drRows() As DataRow
            Dim i As Integer
            If Me.NewItem Then

                If Me.NewItem Then
                    Dim oTicket As New clsTicket
                    oTicket.UDLFileName = gstrBackOfficeUDLName
                    oTicket.Id = txtSerie.Tag
                    oTicket.ReleaseTicket()
                End If

                'Borrar SecondTicket Asociado
                drRows = dsFile.Tables("SecondTicket").Select("Element=" & mIntActualElement)
                For i = 0 To drRows.GetLength(0) - 1
                    dsFile.Tables("SecondTicket").Rows.Remove(drRows(i))
                Next


                'Borrar Pagos Asociados
                drRows = dsFile.Tables("Payments").Select("Element=" & mIntActualElement)
                For i = 0 To drRows.GetLength(0) - 1
                    dsFile.Tables("Payments").Rows.Remove(drRows(i))
                Next

                'Borrar Trayectos Asociados  
                drRows = dsFile.Tables("Itinerary").Select("Element=" & mIntActualElement)
                For i = 0 To drRows.GetLength(0) - 1
                    dsFile.Tables("Itinerary").Rows.Remove(drRows(i))
                Next

                'Borrar Impuestos Asociados
                drRows = dsFile.Tables("FileTaxes").Select("Element=" & mIntActualElement)
                For i = 0 To drRows.GetLength(0) - 1
                    dsFile.Tables("FileTaxes").Rows.Remove(drRows(i))
                Next

                drRows = dsFile.Tables("Ticket").Select("Element=" & mIntActualElement)

                dsFile.Tables("Ticket").Rows.Remove(drRows(0))
                dsFile.Tables("FileDetails").Rows.RemoveAt(Me.ActualRow)
                PushCancelButton = True
            End If
            Me.Save = False
            Me.Hide()
        End Function

        Public Property Save() As Boolean
            Get
                Return bCancel
            End Get
            Set(ByVal Value As Boolean)
                bCancel = Value
            End Set
        End Property

        Public Property HandledPNR As Boolean
            Get
                Return mblnHandledPNR
            End Get
            Set(value As Boolean)
                mblnHandledPNR = value
            End Set
        End Property

        Public Property ConditionOfSale As String
            Get
                Return mConditionOfSale
            End Get
            Set(value As String)
                mConditionOfSale = value
                'Contado
                'Credito

                If mConditionOfSale = "Contado" Then

                Else

                End If
            End Set
        End Property

        Private Sub cmdOk_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdOk.Click

            Call SaveDetail()
        End Sub

        Private Function SaveDetail()
            If ValidateTicket() Then
                Dim dt As Date
                Dim intIndex As Integer

                If Not Me.ReadOnlyItem Then
                    If Me.cboSpecialStock.SelectedIndex = -1 Then
                        MessageBox.Show("Selecione la promocion correcta", "Facturacion", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Exit Function
                    End If

                    For intIndex = 0 To dsFile.Tables("Ticket").Rows.Count - 1
                        If dsFile.Tables("Ticket").Rows(intIndex).Item("Element") = dsFile.Tables("FileDetails").Rows(Me.ActualRow).Item("Element") Then
                            Exit For
                        End If
                    Next
                    dsFile.Tables("Ticket").Rows(intIndex).Item("IsChecked") = chkchecked.Checked
                    dsFile.Tables("Ticket").Rows(intIndex).Item("IsConjunted") = chkIsconjuncted.Checked
                    dsFile.Tables("Ticket").Rows(intIndex).Item("IsElectronic") = chkisElectronic.Checked
                    dsFile.Tables("Ticket").Rows(intIndex).Item("SerieNumber") = txtSerie.Text
                    dsFile.Tables("Ticket").Rows(intIndex).Item("TicketNumber") = txtTktNumber.Text
                    dsFile.Tables("Ticket").Rows(intIndex).Item("SupplierId") = cboSupplier.SelectedValue
                    'dsFile.Tables("Ticket").Columns.Add("PriceRefID", GetType(Int32))


                    If Not IsNothing(cboSpecialStock.SelectedValue) Then dsFile.Tables("Ticket").Rows(intIndex).Item("StockSpecialId") = cboSpecialStock.SelectedValue

                    If chkchecked.Checked Then
                        dsFile.Tables("Ticket").Rows(intIndex).Item("SecondTicket") = Trim(txtSecondTkt.Text)
                        If dsFile.Tables("Ticket").Rows.Count < 1 Then
                            MessageBox.Show("Esta activo el check de Revisado, No hay datos de Tiquetes Revisados", "Facturacion", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                            Exit Function
                        End If
                        'If Len(txtSecondValue.Text) > 0 And IsNumeric(txtSecondValue.Text) Then
                        '  dsFile.Tables("Ticket").Rows(intIndex).Item("SecondValue") = CDec(Trim(txtSecondValue.Text))
                        'End If
                        'If IsNumeric(txtCouponNumber.Text) Then
                        '  dsFile.Tables("Ticket").Rows(intIndex).Item("CouponNumber") = txtCouponNumber.Text
                        'End If

                    End If
                    If chkIsconjuncted.Checked Then
                        dsFile.Tables("Ticket").Rows(intIndex).Item("SecondTicket") = Trim(txtSecondTkt.Text)
                    End If


                    dsFile.Tables("FileDetails").Rows(Me.ActualRow).Item("ModesPayment") = IIf(IsNothing(ComboBoxPayMode.SelectedValue), 10, CInt(ComboBoxPayMode.SelectedValue))

                    dsFile.Tables("FileDetails").Rows(Me.ActualRow).Item("SupplierId") = cboSupplier.SelectedValue
                    dsFile.Tables("FileDetails").Rows(Me.ActualRow).Item("SupplierName") = cboSupplier.Text
                    dsFile.Tables("FileDetails").Rows(Me.ActualRow).Item("Fare") = CDec(txtFare.Text)
                    dsFile.Tables("FileDetails").Rows(Me.ActualRow).Item("FarewithTaxes") = CDec(txtTotal.Text)
                    dsFile.Tables("FileDetails").Rows(Me.ActualRow).Item("ProductID") = cboProducts.SelectedValue
                    dsFile.Tables("FileDetails").Rows(Me.ActualRow).Item("AmadeusValidationValue") = txtSerie.Text & "-" & txtTktNumber.Text
                    dsFile.Tables("FileDetails").Rows(Me.ActualRow).Item("PaxLastName") = txtPaxLName.Text
                    dsFile.Tables("FileDetails").Rows(Me.ActualRow).Item("PaxFirstName") = txtPaxFname.Text
                    dsFile.Tables("FileDetails").Rows(Me.ActualRow).Item("TourCode") = txtTourCode.Text
                    dsFile.Tables("FileDetails").Rows(Me.ActualRow).Item("TipoIDentPax") = cboTipoIdentificacion.Text
                    dsFile.Tables("FileDetails").Rows(Me.ActualRow).Item("NumIdentPAX") = txtIdentificacion.Text

                    If MostrarCampoComision Then
                        dsFile.Tables("FileDetails").Rows(Me.ActualRow).Item("CommisionCodeId") = cboCodigoComission.SelectedValue
                    End If

                    If (String.IsNullOrEmpty(txtForeignFare.Text)) Then
                        txtForeignFare.Text = "0"
                    End If
                    If IsNumeric(txtForeignFare.Text) Then
                        dsFile.Tables("FileDetails").Rows(Me.ActualRow).Item("ForeignFare") = CDec(txtForeignFare.Text)
                    Else
                        dsFile.Tables("FileDetails").Rows(Me.ActualRow).Item("ForeignFare") = 0
                    End If

                    If txtReferenceValue.Enabled Then
                        dsFile.Tables("FileDetails").Rows(Me.ActualRow).Item("ReferenceValue") = CDec(txtReferenceValue.Text)
                        dsFile.Tables("FileDetails").Rows(Me.ActualRow).Item("ReferenceDate") = dtpReasonDate.Value
                    End If
                    dsFile.Tables("FileDetails").Rows(Me.ActualRow).Item("ServiceSupplierId") = cboServiceSupplier.SelectedValue
                    dsFile.Tables("FileDetails").Rows(Me.ActualRow).Item("ServiceSupplierName") = cboServiceSupplier.Text

                    If Not api.ExistTag("alkosto", "1") Then
                        dsFile.Tables("FileDetails").Rows(intIndex).Item("PriceRefID") = 1
                    Else
                        dsFile.Tables("FileDetails").Rows(intIndex).Item("PriceRefID") = ComboPriceRef.SelectedValue
                    End If

                    dsFile.Tables("FileDetails").Rows(Me.ActualRow).Item("ReferenceFareDIAN") =
                        IIf(String.IsNullOrEmpty(txtReferenceFareDIAN.Text), 0, CDec(txtReferenceFareDIAN.Text))

                    'IIf(String.IsNullOrEmpty(txtReferenceFareDIAN.Text), 0, Convert.ToInt32(txtReferenceFareDIAN.Text))


                    Me.Save = True
                End If
                Me.Hide()
            End If
        End Function
        Private Function ObtenerTicketSiguienteporPNR(ByVal strSerie As String) As String
            Dim intindex As Integer
            Dim dr As DataRow
            Dim numeroSiguiente As String

            For intindex = 0 To dsFile.Tables("Ticket").Rows.Count - 1
                If dsFile.Tables("Ticket").Rows(intindex).Item("Element") = dsFile.Tables("FileDetails").Rows(Me.ActualRow).Item("Element") Then
                    Exit For
                End If

            Next

            For Each dr In dsFile.Tables("Ticket").Rows
                'valido que no se el actual
                If Not IsDBNull(dr.Item("SerieNumber")) And dr.Item("Element") <> Me.ActualElement Then
                    If dr.Item("SerieNumber") = strSerie Then

                        numeroSiguiente = "00000" & Convert.ToInt32(dr.Item("TicketNumber")) + 1
                        Me.LostFocustxtTktNumber()
                    End If
                End If
            Next
            Return numeroSiguiente

        End Function
        Private Function ExistTicketActualInvoice(ByVal strSerie As String, ByVal strNumber As String) As Boolean
            Dim intindex As Integer
            Dim dr As DataRow

            For intindex = 0 To dsFile.Tables("Ticket").Rows.Count - 1
                If dsFile.Tables("Ticket").Rows(intindex).Item("Element") = dsFile.Tables("FileDetails").Rows(Me.ActualRow).Item("Element") Then
                    Exit For
                End If
            Next

            For Each dr In dsFile.Tables("Ticket").Rows
                'valido que no se el actual
                If Not IsDBNull(dr.Item("SerieNumber")) And dr.Item("Element") <> Me.ActualElement Then
                    If dr.Item("SerieNumber") = strSerie And dr.Item("TicketNumber") = strNumber Then
                        Return True
                    End If
                End If
            Next
            Return False

        End Function

        Private Function ValidateTicket() As Boolean
            Dim bresult As Boolean
            Dim strMessage As String = ""
            bresult = True

            If Not IsNumeric(txtFare.Text) Or Val(txtFare.Text) < 0 Then
                strMessage += "-Valor de Tarifa no Valida" & vbNewLine
                bresult = False
            End If
            If Len(txtSerie.Text) = 0 Then
                strMessage += "-Serie del Tiquete no Valida" & vbNewLine
                bresult = False
            End If
            If Len(Trim(txtTktNumber.Text)) = 0 Then
                strMessage += "-Numero de Tiquete no Valido" & vbNewLine
                bresult = False
            End If
            If Len(txtTotal.Text) = 0 Or Not IsNumeric(txtTotal.Text) Then
                strMessage += "-Valor del Total de Tiquete no Valido" & vbNewLine
                bresult = False
            End If
            If txtForeignFare.Enabled Then
                If Not IsNumeric(txtForeignFare.Text) Then
                    strMessage += "-Valor de la tarifa extranjera no valido" & vbNewLine
                    bresult = False
                End If
            End If
            If txtReferenceValue.Enabled Then
                If Len(txtReferenceValue.Text) = 0 Then
                    strMessage += "-Valor de Referencia no Valido" & vbNewLine
                    bresult = False
                End If
            End If
            'AISLAR
            If Not ValidatePayment() Then
                strMessage += "-Total de pagos no coincide con el valor del Producto" & vbNewLine
                bresult = False
            End If


            If Not ValidateTCDUMMY() Then
                strMessage += "La Forma de Pago TC DUMMY no es valida" & vbNewLine
                bresult = False
            End If
            If String.IsNullOrEmpty(txtReferenceFareDIAN.Text) Then
                txtReferenceFareDIAN.Text = "0"
            End If
            If String.IsNullOrEmpty(txtFare.Text) AndAlso String.IsNullOrEmpty(txtReferenceFareDIAN.Text) Or
                ((Not String.IsNullOrEmpty(txtFare.Text) AndAlso Not String.IsNullOrEmpty(txtReferenceFareDIAN.Text)) AndAlso
                (IsNumeric(txtFare.Text) And IsNumeric(txtReferenceFareDIAN.Text)) AndAlso
                (Convert.ToDecimal(txtFare.Text) = 0 And Convert.ToDecimal(txtReferenceFareDIAN.Text) = 0)) Then

                strMessage += "-Sí la tarifa es cero (0) se debe ingresar el precio de referencia " & vbNewLine
                bresult = False
            End If

            If Not (String.IsNullOrEmpty(txtFare.Text)) AndAlso Not (String.IsNullOrEmpty(txtReferenceFareDIAN.Text)) Then
                If CDec(txtReferenceFareDIAN.Text) < 0 Then
                    strMessage += "-El precio de referencia debe ser mayor a cero (0) " & vbNewLine
                    bresult = False
                End If
            End If


            If Not ValidateItinerary() Then
                strMessage += "-Debe incluirse minimo 1 trayecto" & vbNewLine
                bresult = False
            End If

            Dim dr() As DataRow

            dr = dsFile.Tables("FileDetails").Select("AmadeusValidationValue='" & txtSerie.Text & "-" & txtTktNumber.Text & "' and id<>" & Me.ActualElement)
            If dr.GetLength(0) > 0 Then
                strMessage += "-El codigo del producto ya existe en el documento actual"
                bresult = False
            End If


            If bresult Then ' todo esta Ok, entonces verifico stock
                If Not chkisElectronic.Checked Then

                    If ReadOnlyItem = False Then

                        If IsSoldTicketinStock() Then
                            strMessage += "Tiquete se encuentra facturado" & vbNewLine
                            bresult = False
                        Else
                            Dim PORFACTURAR As Integer
                            Dim ENPROCESO As Integer
                            PORFACTURAR = 2
                            ENPROCESO = 5
                            If Not IsTicketInStock(PORFACTURAR) And Not IsTicketInStock(ENPROCESO) Then
                                strMessage += "Tiquete no se encontro en el Stock" & vbNewLine
                                bresult = False
                            End If
                        End If

                    End If

                End If
            End If

            If Not ValidateSupplier() Then
                bresult = False
            End If

            'If chkchecked.Checked Then
            '  If Len(txtSecondTkt.Text) <= 0 Then
            '    bresult = False
            '    strMessage += "-Debe digitar el numero del tiquete que a revisar" & vbNewLine
            '  End If
            '  If Not IsNumeric(txtSecondTkt.Text) Then
            '    bresult = False
            '    strMessage += "-Debe digitar valores numericos del tiquete que a revisar" & vbNewLine
            '  End If
            'End If

            If chkIsconjuncted.Checked Then
                If Len(txtSecondTkt.Text) <= 0 Then
                    bresult = False
                    strMessage += "-Debe digitar el numero del tiquete con valor" & vbNewLine
                End If
            End If
            If bresult Then
                Return True
            Else
                If Not String.IsNullOrEmpty(strMessage) Then
                    MessageBox.Show(strMessage, "Aereo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
            End If

        End Function


        Private Function ValidateSupplier() As Boolean
            Try

                Dim booSupplierValid As Boolean = True
                Dim intIdSupplier As Integer
                intIdSupplier = CInt(cboSupplier.SelectedValue.ToString())
                Dim strError As String = ""
                Dim objSupplier As New Suppliers.clsSuppliers

                Try
                    With objSupplier
                        .UdlFileName = gstrBackOfficeUDLName
                        .ID = intIdSupplier
                        .Load()

                        Dim intTypeDocument As Integer = .ThirdParty.DocumentTypeID
                        Dim strDocument As String = .ThirdParty.DocumentNumber
                        Dim naturaleza As String = .Naturaleza

                        'SE AGREGA VALDIACION SI NATURALEZA ES JURIDICA'
                        If (intTypeDocument = 1 Or intTypeDocument = 4) And naturaleza = "Jurídica" Then
                            'VALIDACIÓN SÓLO NÚMEROS PARA NIT Y CÉDULA
                            If (Regex.IsMatch(strDocument, "[^0-9]")) Then
                                strError += "-Para el número de documento por favor ingrese solo números." & vbNewLine
                                booSupplierValid = False
                            End If

                            If intTypeDocument = 1 Then
                                ''VALIDACIONES PARA CÉDULA
                                If strDocument.Length < 5 Or strDocument.Length > 10 Then
                                    strError += "-El número de identificación debe tener entre cinco (5) y diez (10) digitos." & vbNewLine
                                    booSupplierValid = False
                                End If

                            ElseIf intTypeDocument = 4 Then
                                'VALIDACIONES PARA EL NIT
                                If strDocument.Length < 5 Or strDocument.Length > 10 Then
                                    ''SE MODIFICA IF YA QUE PUEDEN HABER PERSONAS NATURALES CON NIT QUE ES EL NUMERO DE CEDULA
                                    strError += "-El número de identificación debe tener entre cinco (5) y diez (10) digitos." & vbNewLine
                                    booSupplierValid = False
                                End If
                            End If

                            If .ThirdParty.MstrDigitVerification1 < 0 Then
                                strError += "-No se ha ingresado el dígito de verificación" & vbNewLine
                                booSupplierValid = False
                            End If
                        End If


                        'SE COMENTAREA VALIDACIONES YA QUE ESTAN PIDIENDO QUE SI UN CLIENTE ES NATURAL TIPO NIT NO DEBE VALIDAR NI NUMEROS NI CANTIDAD DE DIGITOS

                        'If intTypeDocument = 1 Or intTypeDocument = 4 Then
                        '    'VALIDACIÓN SÓLO NÚMEROS PARA NIT Y CÉDULA
                        '    If (Regex.IsMatch(strDocument, "[^0-9]")) Then
                        '        strError += "-Para el número de documento por favor ingrese solo números." & vbNewLine
                        '        booSupplierValid = False
                        '    End If
                        'End If


                        'If intTypeDocument = 1 Then
                        '    ''VALIDACIONES PARA CÉDULA
                        '    If strDocument.Length < 5 Or strDocument.Length > 10 Then
                        '        strError += "-El número de identificación debe tener entre cinco (5) y diez (10) digitos." & vbNewLine
                        '        booSupplierValid = False
                        '    End If
                        If intTypeDocument = 4 Then
                            ''VALIDACIONES PARA EL NIT
                            'If strDocument.Length < 5 Or strDocument.Length > 10 Then
                            '    ''SE MODIFICA IF YA QUE PUEDEN HABER PERSONAS NATURALES CON NIT QUE ES EL NUMERO DE CEDULA
                            '    strError += "-El número de identificación debe tener entre cinco (5) y diez (10) digitos." & vbNewLine
                            '    booSupplierValid = False
                            'End If

                            If .ThirdParty.MstrDigitVerification1 < 0 Then
                                strError += "-No se ha ingresado el dígito de verificación" & vbNewLine
                                booSupplierValid = False
                            End If
                        End If
                    End With

                    If Not String.IsNullOrEmpty(strError) Then
                        MessageBox.Show("Datos de proveedor no válidos:" & vbNewLine & strError, "Error en proveedor", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End If

                Catch ex As Exception
                    MessageBox.Show(ex.Message, "Rttor!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Finally
                    objSupplier = Nothing
                End Try

                Return booSupplierValid

            Catch ex As Exception
                Throw ex
            End Try
        End Function


        Private Function ValidateItinerary() As Boolean
            Dim drItin() As DataRow
            Dim dr As DataRow
            Dim TotalPayment As Decimal
            drItin = dsFile.Tables("Itinerary").Select("Element=" & Me.ActualElement)
            If drItin.GetLength(0) = 0 Then
                Return False
            Else
                Return True
            End If


        End Function

        Private Function ValidatePayment() As Boolean
            Dim drPayment() As DataRow
            Dim dr As DataRow
            Dim TotalPayment As Decimal
            drPayment = dsFile.Tables("Payments").Select("Element=" & Me.ActualElement)
            For Each dr In drPayment
                TotalPayment += dr.Item("Value")
            Next
            If Len(txtTotal.Text) = 0 Then
                Return False
            End If
            If TotalPayment <> CDec(txtTotal.Text) Then
                Return False
            Else
                Return True
            End If
        End Function

        Private Function ValidateTCDUMMY() As Boolean
            Dim drPayment() As DataRow
            Dim dr As DataRow
            Dim TotalPayment As Decimal
            Dim blnresult As Boolean = True
            drPayment = dsFile.Tables("Payments").Select("Element=" & Me.ActualElement)
            For Each dr In drPayment
                If dr.Item("PaymentMethodid") = 1 Then
                    If Not IsDBNull(dr.Item("CreditCardNumber")) Then
                        If dr.Item("CreditCardNumber") = "9999999999999999" Then
                            blnresult = False
                        End If
                    End If
                End If
            Next
            Return blnresult
        End Function

        Private Function IsTicketInStock(ByVal STATE As Integer) As Boolean
            Dim oTicket As New clsTicket
            Const NATIONAL As Integer = 1

            oTicket.UDLFileName = gstrBackOfficeUDLName
            oTicket.Serie = Trim(txtSerie.Text)
            oTicket.Number = Trim(txtTktNumber.Text)

            If Me.ProductTypeId = NATIONAL Then
                oTicket.National = True
            Else
                oTicket.National = False
            End If
            oTicket.StateId = STATE
            oTicket.TravelAgencyBranchID = gintTravelAgencyBranchID
            oTicket.SupplierId = cboSupplier.SelectedValue
            Return oTicket.ExistInStock

        End Function

        Private Function IsSoldTicketinStock() As Boolean
            Dim oTicket As New clsTicket
            Const NATIONAL As Integer = 1
            Const FACTURADO As Integer = 1
            oTicket.UDLFileName = gstrBackOfficeUDLName
            oTicket.Serie = Trim(txtSerie.Text)
            oTicket.Number = Trim(txtTktNumber.Text)

            If Me.ProductTypeId = NATIONAL Then
                oTicket.National = True
            Else
                oTicket.National = False
            End If
            oTicket.StateId = FACTURADO
            oTicket.TravelAgencyBranchID = gintTravelAgencyBranchID
            oTicket.SupplierId = cboSupplier.SelectedValue
            Return oTicket.ExistInStock

        End Function
        'Private Function IsSoldTicketinStock() As Boolean
        '    Dim oTicket As New clsTicket
        '    Const NATIONAL As Integer = 1
        '    Const FACTURADO As Integer = 1
        '    oTicket.UDLFileName = gstrBackOfficeUDLName
        '    oTicket.Serie = Trim(txtSerie.Text)
        '    oTicket.Number = Trim(txtTktNumber.Text)

        '    If Me.ProductTypeId = NATIONAL Then
        '        oTicket.National = True
        '    Else
        '        oTicket.National = False
        '    End If
        '    oTicket.StateId = FACTURADO
        '    oTicket.TravelAgencyBranchID = gintTravelAgencyBranchID
        '    oTicket.SupplierId = cboSupplier.SelectedValue
        '    Return oTicket.ExistInStock

        'End Function

        Private Sub txtTotal_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtTotal.LostFocus
            If Not IsNumeric(txtTotal.Text) Then
                MessageBox.Show("Debe digitar un valor numerico", "Total", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If

        End Sub

        Private Sub cmdAddTax_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAddTax.Click
            Dim dr As DataRow

            'If Not FromDA Then

            '    For Each drFiletaxes As DataRow In dsFile.Tables("FileTaxes").Rows
            '        If drFiletaxes("Element") = Me.ActualElement AndAlso drFiletaxes("Element") = drFiletaxes("FiledetailsID") Then

            '            If drFiletaxes("Element") = Me.ActualElement Then
            '                If drFiletaxes("TaxCode") = cboTaxes.SelectedValue Then
            '                    MsgBox("El impuesto " & drFiletaxes("TaxDesc") & " ya esta agregado")
            '                    Exit Sub
            '                End If
            '            End If
            '        End If
            '    Next

            'End If


            If IsNumeric(txtFare.Text) Then
                If IsNumeric(txtTaxValue.Text) Then
                    If Not IsNothing(cboTaxes.SelectedValue) Then
                        'CalculateActualTax(False)
                        If msgValidateTax.Length = 0 Then
                            dr = dsFile.Tables("FileTaxes").NewRow()
                            dr.Item("TaxCode") = cboTaxes.SelectedValue
                            dr.Item("TaxDesc") = cboTaxes.Text
                            dr.Item("Value") = CDec(txtTaxValue.Text)
                            decTotal = CDec(txtTaxValue.Text) + CDec(txtTotal.Text)
                            'txtTotal.Text = decTotal
                            txtTotal.Text = Format(decTotal, "###,###,###.00") 'Modificacion rfa
                            dr.Item("FileDetailsId") = Me.ActualElement
                            dr.Item("Element") = Me.ActualElement
                            dr.Item("Base") = (txtFare.Text * dvTax.Item(cboTaxes.SelectedIndex).Item("Base")) / 100

                            If dsFile.Tables("FileTaxes").Rows.Count > 0 Then

                                Dim intCuantos As Integer
                                intCuantos = dsFile.Tables("FileTaxes").Rows.Count - 1
                                If dsFile.Tables("FileTaxes").Rows(intCuantos).RowState <> DataRowState.Deleted Then

                                    dr.Item("Id") = dsFile.Tables("FileTaxes").Rows(intCuantos).Item("Id") + 1
                                Else
                                    dr.Item("Id") = dsFile.Tables("FileTaxes").Rows(intCuantos).Item("Id", DataRowVersion.Original) + 1
                                End If

                                'dr.Item("Id") = dsFile.Tables("FileTaxes").Rows(dsFile.Tables("FileTaxes").Rows.Count - 1).Item("Id") + 1
                            Else
                                dr.Item("Id") = 1
                            End If

                            ''''''''''''''''''''''''

                            dsFile.Tables("FileTaxes").Rows.Add(dr)
                            txtTaxValue.Text = ""
                            POPULATETAXES()
                        End If
                    End If
                Else
                    MessageBox.Show("Valor de Impuesto no Valido", "Impuestos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
            Else
                MessageBox.Show("Valor de tarifa no valido", "Impuestos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        End Sub

        Private Sub TxtArrivalAirport_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TxtArrivalAirport.TextChanged
            Call ValidateAirports()
        End Sub

        Private Sub ValidateAirports()
            Dim dr() As DataRow
            Dim ofrmAirports As frmSearchAirports

            If Len(TxtArrivalAirport.Text) = 3 Then
                dr = dsTaxesAndAirports.Tables(AIRPORTSTABLE).Select("IATACODE='" & TxtArrivalAirport.Text & "'")
                If dr.GetLength(0) = 0 Then
                    TxtArrivalAirport.SelectAll()
                    ofrmAirports = New frmSearchAirports
                    ofrmAirports.txtValue.Text = TxtArrivalAirport.Text
                    ofrmAirports.ShowDialog()
                    If ofrmAirports.ok Then
                        TxtArrivalAirport.Text = ofrmAirports.AirportIATACode
                    Else
                        TxtArrivalAirport.Text = ""
                    End If

                Else
                    TxtArrivalAirport.SelectNextControl(TxtArrivalAirport, True, True, False, False)
                End If
            End If
        End Sub

        Private Sub cboTaxes_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboTaxes.SelectedIndexChanged
            Call CalculateActualTax(False)
        End Sub

        Private Sub CalculateActualTax(ByVal farelostfocus As Boolean)
            Dim Base As Decimal
            Dim Perc As Decimal
            Dim Net As Decimal
            Dim vstype As Int32
            Dim percentdian As Int32


            If Not IsNothing(cboTaxes.SelectedIndex) And cboTaxes.SelectedIndex <> -1 Then
                If Not IsNothing(dvTax) Then
                    Base = dvTax.Item(cboTaxes.SelectedIndex).Item("Base")
                    Perc = dvTax.Item(cboTaxes.SelectedIndex).Item("Percentage")
                    Net = dvTax.Item(cboTaxes.SelectedIndex).Item("net")
                    vstype = dvTax.Item(cboTaxes.SelectedIndex).Item("VisualizationTypeId")
                    percentdian = IIf(IsDBNull(dvTax.Item(cboTaxes.SelectedIndex).Item("percentdianid")), 0, dvTax.Item(cboTaxes.SelectedIndex).Item("percentdianid"))
                Else
                    Base = dsTaxesAndAirports.Tables(TAXESTABLE).Rows(cboTaxes.SelectedIndex).Item("Base")
                    Perc = dsTaxesAndAirports.Tables(TAXESTABLE).Rows(cboTaxes.SelectedIndex).Item("Percentage")
                    Net = dsTaxesAndAirports.Tables(TAXESTABLE).Rows(cboTaxes.SelectedIndex).Item("net")
                    vstype = Integer.Parse(dsTaxesAndAirports.Tables(TAXESTABLE).Rows(cboTaxes.SelectedIndex).Item("VisualizationTypeId").ToString())
                    percentdian = IIf(IsDBNull(dsTaxesAndAirports.Tables(TAXESTABLE).Rows(cboTaxes.SelectedIndex).Item("percentdianid")), 0, dsTaxesAndAirports.Tables(TAXESTABLE).Rows(cboTaxes.SelectedIndex).Item("percentdianid"))
                End If

                txtPerc.Text = Format(Perc, "###.0000")
                txtNet.Text = Format(Net, "###,###,###.00")
                If vstype = 1 Then
                    'txtPerc.Enabled = True
                    'txtNet.Enabled = True
                    'txtTaxValue.Enabled = False
                    If Not farelostfocus And Not ReadOnlyItem Then
                        ValidateVstype(percentdian)
                    End If

                    'Els
                    '    msgValidateTax = ""
                    '    txtPerc.Enabled = True
                    '    txtNet.Enabled = True
                    '    txtTaxValue.Enabled = True
                End If
                If IsNumeric(txtFare.Text) Then
                    'txtTaxValue.Text = Format(Math.Round((Base * Perc * CDec(txtFare.Text) / 10000) + Net, gintDecimalPrecision, MidpointRounding.AwayFromZero), "###,###,###.00")
                    txtTaxValue.Text = Format(CDec((Base * Perc * CDec(txtFare.Text) / 10000) + Net), "###,###,###.00")
                End If
            End If
        End Sub

        Private Sub ValidateVstype(ByVal percentid As Int32)

            If percentid <= 0 Then
                msgValidateTax = " El porcentaje confgurado en este impuesto no es válido para la DIAN. "
                If loading Then
                    MessageBox.Show(" Para el proveedor seleccionado no existe un impuesto valido para la Dian. Favor hacer la configuración del impuesto. ")
                Else
                    MessageBox.Show(msgValidateTax)

                End If
            Else
                msgValidateTax = ""
            End If
        End Sub

        Private Sub frmAirSegment_Closing(ByVal sender As Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles MyBase.Closing
            If Not Me.Save And Not PushCancelButton Then
                Call Cancel()
            End If
        End Sub

        Private Sub txtTotal_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtTotal.TextChanged
            txtPaymentValue.Text = txtTotal.Text
        End Sub

        Private Sub optIsConjunted_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
            Dim result As Windows.Forms.DialogResult
            Dim dr As DataRow
            Dim drs() As DataRow
            Dim drsPayment() As DataRow
            Dim bShowmessage As Boolean
            dsFile.Tables("Ticket").Rows(Me.ActualRow).Item("IsConjunted") = chkIsconjuncted.Checked
            If chkIsconjuncted.Checked Then
                txtSecondTkt.Enabled = True
                drs = dsFile.Tables("FileTaxes").Select("Element=" & Me.ActualElement)
                If drs.GetLength(0) > 0 Then bShowmessage = True
                drsPayment = dsFile.Tables("Payments").Select("Element=" & Me.ActualElement)
                If drs.GetLength(0) > 0 Then bShowmessage = True
                If bShowmessage Then
                    'result = MessageBox.Show("A los Tiquetes en conjuncion no se asocian impuestos o pagos" & vbNewLine & _
                    '        "Se suprimiran los impuestos o pagos asociados a este tiquete, Desea Continuar?", "Conjuncion", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                    'If result = DialogResult.Yes Then
                    '    txtFare.Text = 0
                    '    txtTotal.Text = 0
                    '    txtFare.Enabled = False
                    '    grdPayment.Enabled = False
                    '    grdTaxes.Enabled = False
                    '    For Each dr In drs
                    '        dsFile.Tables("FileTaxes").Rows.Remove(dr)
                    '    Next
                    '    For Each dr In drsPayment
                    '        dsFile.Tables("Payments").Rows.Remove(dr)
                    '    Next

                    'End If
                End If
            Else
                txtFare.Enabled = True
                grdPayment.Enabled = True
                grdTaxes.Enabled = True
            End If
        End Sub

        Private Sub txtPerc_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtPerc.TextChanged
            If IsNumeric(txtFare.Text) Then
                If IsNumeric(txtPerc.Text) Then
                    If Val(txtPerc.Text) > 100 Then
                        MessageBox.Show("El porcentaje no debe superar el 100%", "Impuestos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        txtPerc.Text = "0.000"
                    Else

                        If CDec(txtFare.Text) > 0 Then
                            txtTaxValue.Text = Format((CDec(txtFare.Text) * CDec(txtPerc.Text) / 100) + CDec(txtNet.Text), "###,###,###.00")
                        End If
                    End If
                Else
                    MessageBox.Show("Debe digitar valores numericos", "Impuestos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
            End If
        End Sub

        Private Sub txtNet_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtNet.TextChanged
            If IsNumeric(txtFare.Text) Then
                If IsNumeric(txtNet.Text) Then
                    'txtTaxValue.Text = Format((CDec(txtFare.Text) * CDec(txtPerc.Text) / 100) + CDec(txtNet.Text), "###,###,###.00")
                    txtTaxValue.Text = Format((CDec(txtFare.Text) * CDec(txtPerc.Text) / 100) + CDec(txtNet.Text), "###,###,###.00")
                End If
            End If
        End Sub

        Private Sub txtSerie_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSerie.TextChanged
            If Not HandledPNR Then
                If Len(txtSerie.Text) = 4 Then
                    txtTktNumber.Focus()
                End If
            End If


        End Sub

        Private Sub txtReferenceValue_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtReferenceValue.Leave
            If Not IsNumeric(txtReferenceValue.Text) Then
                MessageBox.Show("Debe digitar valores numericos", "Valor de Referencia", MessageBoxButtons.OK)
                txtReferenceValue.Text = 0
            End If
        End Sub

        Private Sub cmdRemoveTax_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdRemoveTax.Click
            Dim dr As DataRow
            Dim drs() As DataRow
            Dim TaxItem As Integer

            If grdTaxes.VisibleRowCount > 0 Then

                TaxItem = grdTaxes.Item(grdTaxes.CurrentCell.RowNumber, 2)

                drs = dsFile.Tables("FileTaxes").Select("Id=" & TaxItem)
                decTotal -= drs(0).Item("Value")
                txtTotal.Text = decTotal
                If Not Me.FromFile Then
                    dsFile.Tables("FileTaxes").Rows.Remove(drs(0))
                Else
                    drs(0).Delete()
                    'dsFile.Tables("FileTaxes").Rows
                End If
            End If
        End Sub
        Private Sub LostFocustxtTktNumber()
            Dim oTicket As New clsTicket
            Dim PORFACTURAR As Integer = 2

            If ReadOnlyItem = False Then

                If txtTktNumber.Tag <> txtTktNumber.Text And Len(txtTktNumber.Text) > 0 Then
                    oTicket.UDLFileName = gstrBackOfficeUDLName
                    oTicket.Id = txtSerie.Tag
                    'Libero anterior
                    oTicket.ReleaseTicket()

                    If ExistTicketActualInvoice(txtSerie.Text, txtTktNumber.Text) Then
                        txtSerie.Tag = "-1"
                        txtTktNumber.Text = ""
                        txtTktNumber.Tag = " "
                        txtTktNumber.Focus()
                        MessageBox.Show("Tiquete ya se encuentra en la factura actual", "Facturacion", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        Exit Sub
                    End If

                    ''valido que exista
                    If IsSoldTicketinStock() Then
                        MessageBox.Show("Tiquete se encuentra facturado o Remisionado", "Facturacion", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        txtSerie.Tag = "-1"
                        txtTktNumber.Text = ""
                        txtTktNumber.Tag = " "
                        txtTktNumber.Focus()

                    Else
                        If Not chkisElectronic.Checked Then
                            If Not IsTicketInStock(PORFACTURAR) Then
                                MessageBox.Show("Tiquete no se encontro en el Stock", "Facturacion", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                                txtSerie.Tag = "-1"
                                txtTktNumber.Text = ""
                                txtTktNumber.Tag = " "
                                txtTktNumber.Focus()

                            Else  '' existe el tkt
                                ''Bloqueo actual

                                oTicket.SupplierId = cboSupplier.SelectedValue
                                oTicket.Serie = txtSerie.Text
                                oTicket.Number = txtTktNumber.Text
                                If Me.ProductTypeId = 1 Then oTicket.National = True
                                oTicket.TravelAgencyBranchID = gintTravelAgencyBranchID

                                If oTicket.LockTicket(PORFACTURAR) Then
                                    If oTicket.Id <> 0 Then
                                        txtSerie.Tag = oTicket.Id
                                        txtTktNumber.Tag = oTicket.Number
                                    Else
                                        txtSerie.Tag = "-1"
                                    End If

                                    txtTktNumber.Tag = txtTktNumber.Text
                                End If
                            End If
                        End If
                    End If
                End If

            End If
        End Sub
        Private Sub txtTktNumber_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtTktNumber.LostFocus
            Me.LostFocustxtTktNumber()

        End Sub

        Private Sub chkchecked_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkchecked.CheckedChanged
            Dim intindex As Integer

            'Si ya esta grabado y le asigna un valor 
            'cambia el estado del row
            If Not ReadOnlyItem Then
                For intindex = 0 To dsFile.Tables("Ticket").Rows.Count - 1
                    If dsFile.Tables("Ticket").Rows(intindex).Item("Element") = dsFile.Tables("FileDetails").Rows(Me.ActualRow).Item("Element") Then
                        Exit For
                    End If
                Next
                dsFile.Tables("Ticket").Rows(intindex).Item("IsChecked") = chkchecked.Checked
            End If

            If chkchecked.Checked Then
                'HelpLink.VideoStart("FacturaNacRevisado")
                If chkIsconjuncted.Checked Then
                    MessageBox.Show("El boleto no puede ser revisado y en conjuncion a la vez ", "Facturacion", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    chkchecked.Checked = False
                    Exit Sub
                End If

                Dim ofrmSecondT As New frmSecondTicket
                ofrmSecondT.bConjunction = False
                ofrmSecondT.MapDataTable(dsFile.Tables("SecondTicket"))
                ofrmSecondT.FileDetailId = dsFile.Tables("Ticket").Rows(intindex).Item("FileDetailId")
                ofrmSecondT.ShowDialog()
                txtSecondTkt.Enabled = False
            Else
                If MessageBox.Show("Desea Eliminar el tiquete Revisado!", "Tiquete", MessageBoxButtons.YesNo, MessageBoxIcon.None) = DialogResult.Yes Then
                    Dim drs() As DataRow
                    Dim i As Integer

                    drs = dsFile.Tables("SecondTicket").Select("FileDetailId=" & dsFile.Tables("Ticket").Rows(intindex).Item("FileDetailId"))

                    If drs.GetLength(0) > 0 Then
                        For i = 0 To drs.GetLength(0) - 1
                            dsFile.Tables("SecondTicket").Rows.Remove(drs(i))
                        Next
                    End If
                Else
                    Me.chkchecked.Checked = True
                End If
            End If
        End Sub

        Private Sub chkIsconjuncted_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkIsconjuncted.CheckedChanged
            Dim result As Windows.Forms.DialogResult
            Dim dr As DataRow
            Dim drs() As DataRow
            Dim drsPayment() As DataRow
            Dim bShowmessage As Boolean
            Dim intindex As Integer

            'Si ya esta grabado y le asigna un valor 
            'cambia el estado del row
            If Not ReadOnlyItem Then

                For intindex = 0 To dsFile.Tables("Ticket").Rows.Count - 1
                    If dsFile.Tables("Ticket").Rows(intindex).Item("Element") = dsFile.Tables("FileDetails").Rows(Me.ActualRow).Item("Element") Then
                        Exit For
                    End If
                Next

                dsFile.Tables("Ticket").Rows(intindex).Item("IsConjunted") = chkIsconjuncted.Checked

                If chkIsconjuncted.Checked Then

                    If chkchecked.Checked Then
                        MessageBox.Show("El boleto no puede ser revisado y en conjuncion a la vez ", "Facturacion", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        chkIsconjuncted.Checked = False
                        Exit Sub
                    End If

                    txtSecondTkt.Enabled = True
                    drs = dsFile.Tables("FileTaxes").Select("Element=" & Me.ActualElement)
                    If drs.GetLength(0) > 0 Then bShowmessage = True
                    drsPayment = dsFile.Tables("Payments").Select("Element=" & Me.ActualElement)
                    If drs.GetLength(0) > 0 Then bShowmessage = True
                    If bShowmessage Then
                        result = MessageBox.Show("A los Tiquetes en conjuncion no se asocian impuestos o pagos" & vbNewLine &
                                "Se suprimiran los impuestos o pagos asociados a este tiquete, Desea Continuar?", "Conjuncion", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

                        If result = DialogResult.Yes Then
                            txtFare.Text = 0
                            txtTotal.Text = 0
                            txtFare.Enabled = False
                            grdPayment.Enabled = False
                            grdTaxes.Enabled = False
                            For Each dr In drs
                                dsFile.Tables("FileTaxes").Rows.Remove(dr)
                            Next
                            For Each dr In drsPayment
                                dsFile.Tables("Payments").Rows.Remove(dr)
                            Next

                        End If
                    End If
                Else
                    txtFare.Enabled = True
                    grdPayment.Enabled = True
                    grdTaxes.Enabled = True
                End If

            End If
        End Sub

        Private Sub chkisElectronic_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkisElectronic.CheckedChanged
            Dim intindex As Integer

            'Si ya esta grabado no le asigna un valor 
            'para que no cambie el estado del row 
            If Not ReadOnlyItem Then
                For intindex = 0 To dsFile.Tables("Ticket").Rows.Count - 1
                    If dsFile.Tables("Ticket").Rows(intindex).Item("Element") = dsFile.Tables("FileDetails").Rows(Me.ActualRow).Item("Element") Then
                        Exit For
                    End If
                Next

                dsFile.Tables("Ticket").Rows(intindex).Item("IsElectronic") = chkisElectronic.Checked
            End If
        End Sub

        Private Sub txtReferenceValue_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtReferenceValue.LostFocus
            'If IsNumeric(txtReferenceValue.Text) Then
            '    txtReferenceValue.Text = Format(CDec(txtReferenceValue.Text), "###,###,###")
            'End If
        End Sub

        Private Sub cboSupplier_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboSupplier.SelectedIndexChanged
            Dim dvSpecialStock As DataView
            Dim drSStock As DataRow
            Dim DR() As DataRow
            Dim intSupplierID As Integer
            If Not cboSupplier.SelectedValue Is Nothing Then

                intSupplierID = Convert.ToInt32(cboSupplier.SelectedValue)
                If LoadSupplierHandledTQTByPNR(intSupplierID) Then
                    lblSerie.Text = "PNR"
                    txtTktNumber.Enabled = False
                    HandledPNR = True
                    chkisElectronic.Checked = True
                    RemoveHandler txtSerie.KeyPress, AddressOf txtSerie_KeyPress
                Else
                    lblSerie.Text = "Serie"
                    txtTktNumber.Text = ""
                    txtTktNumber.Enabled = True
                    HandledPNR = False
                    chkisElectronic.Checked = False
                    AddHandler txtTktNumber.KeyPress, AddressOf txtSerie_KeyPress
                End If

                DR = mdsSpecialStock.Tables(0).Select("Supplierid=" & cboSupplier.SelectedValue & " AND ID=-1")
                If DR.GetLength(0) = 0 Then 'Verifico que el Item No aplica no este incluido
                    drSStock = mdsSpecialStock.Tables(0).NewRow()
                    drSStock.Item("ID") = -1
                    drSStock.Item("Name") = "No Aplica"
                    drSStock.Item("SupplierId") = cboSupplier.SelectedValue.ToString()
                    drSStock.Item("SupplierName") = cboSupplier.SelectedText

                    mdsSpecialStock.Tables(0).Rows.Add(drSStock)
                End If

                dvSpecialStock = New DataView(mdsSpecialStock.Tables(0), "SupplierID=" & cboSupplier.SelectedValue, "", DataViewRowState.CurrentRows)

                RemoveHandler cboSpecialStock.SelectedIndexChanged, AddressOf cboSpecialStock_SelectedIndexChanged
                cboSpecialStock.DataSource = dvSpecialStock
                cboSpecialStock.ValueMember = "ID"
                cboSpecialStock.DisplayMember = "Name"
                cboSpecialStock.SelectedValue = -1
                AddHandler cboSpecialStock.SelectedIndexChanged, AddressOf cboSpecialStock_SelectedIndexChanged
            End If
        End Sub

        Private Sub txtFare_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtFare.KeyPress
            Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
            KeyAscii = CShort(gSingleNumbers(KeyAscii))
            If KeyAscii = 0 Then
                e.Handled = True
            End If
        End Sub

        Private Sub cboSpecialStock_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboSpecialStock.SelectedIndexChanged
            Dim intindex As Integer

            For intindex = 0 To dsFile.Tables("Ticket").Rows.Count - 1
                If dsFile.Tables("Ticket").Rows(intindex).Item("Element") = dsFile.Tables("FileDetails").Rows(Me.ActualRow).Item("Element") Then
                    Exit For
                End If
            Next
            dsFile.Tables("Ticket").Rows(intindex).Item("StockSpecialId") = cboSpecialStock.SelectedValue
        End Sub

        Private Sub txtForeignFare_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtForeignFare.TextChanged

        End Sub

        Private Sub txtForeignFare_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtForeignFare.KeyPress
            Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
            KeyAscii = CShort(gSingleNumbers(KeyAscii))
            If KeyAscii = 0 Then
                e.Handled = True
            End If
        End Sub

        Private Sub txtForeignFare_SizeChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtForeignFare.SizeChanged

        End Sub

        Private Sub txtForeignFare_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtForeignFare.LostFocus
            If IsNumeric(txtForeignFare.Text) Then
                txtForeignFare.Text = Format(CDec(txtForeignFare.Text), "###,###,###.00")
            End If
        End Sub

        Private Sub txtCouponNumber_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)

        End Sub

        Private Sub txtCouponNumber_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs)
            Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
            KeyAscii = CShort(gSingleNumbers(KeyAscii))
            If KeyAscii = 0 Then
                e.Handled = True
            End If
        End Sub

        Private Sub txtPaymentValue_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtPaymentValue.LostFocus
            If IsNumeric(txtPaymentValue.Text) Then
                txtPaymentValue.Text = Format(CDec(txtPaymentValue.Text), "###,###,###.00")
            End If
        End Sub

        Private Sub txtPaymentValue_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtPaymentValue.KeyPress
            Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
            KeyAscii = CShort(gSingleNumbers(KeyAscii))
            If KeyAscii = 0 Then
                e.Handled = True
            End If
        End Sub

        Private Sub txtReferenceValue_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtReferenceValue.KeyPress
            Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
            KeyAscii = CShort(gSingleNumbers(KeyAscii))
            If KeyAscii = 0 Then
                e.Handled = True
            End If
        End Sub

        Private Sub txtSecondTkt_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSecondTkt.LostFocus
            Dim drRows() As DataRow
            Dim dr As DataRow
            Dim i As Integer
            drRows = dsFile.Tables("SecondTicket").Select("Element=" & mIntActualElement)

            If drRows.GetLength(0) > 0 Then
                drRows(0).Item("TicketNumber") = txtSecondTkt.Text
            Else
                dr = dsFile.Tables("SecondTicket").NewRow
                dr.Item("FileDetailId") = mIntActualElement
                dr.Item("Element") = mIntActualElement
                dr.Item("TicketNumber") = txtSecondTkt.Text
                dr.Item("TicketValue") = 0
                dr.Item("Couponnumber") = 0
                dsFile.Tables("SecondTicket").Rows.Add(dr)
            End If

        End Sub

        Private Sub txtSecondTkt_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSecondTkt.TextChanged

        End Sub

        Private Sub cmdNewCCard_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdNewCCard.Click
            Dim ofrmCCard As New frmNewCustomerCCard
            Dim dr As DataRow

            ofrmCCard.txtowner.Text = Me.CustomerName
            ofrmCCard.CustomerID = Me.CustomerId
            ofrmCCard.ShowDialog()
            If Not ofrmCCard.bCancel Then
                dr = mdsPaymentCharacteristics.Tables(PATMENTCARDSTABLE).NewRow()
                dr("Id") = ofrmCCard.CCardId
                dr("Number") = ofrmCCard.txtCCardNumber.Text
                dr("Name") = ofrmCCard.CardClass
                mdsPaymentCharacteristics.Tables(PATMENTCARDSTABLE).Rows.Add(dr)
                cboCards.Refresh()
                cboCards.SelectedValue = ofrmCCard.CCardId
                RefreshPaymentCards()
            End If

        End Sub

        Private Sub txtFare_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtFare.TextChanged

            If String.IsNullOrEmpty(txtFare.Text) Or (Not String.IsNullOrEmpty(txtFare.Text) AndAlso IsNumeric(txtFare.Text) AndAlso Convert.ToDecimal(txtFare.Text) = 0) Then
                txtReferenceFareDIAN.ReadOnly = False
                txtReferenceFareDIAN.Enabled = True
                txtFare.ReadOnly = True
                txtFare.Enabled = False
            Else
                txtReferenceFareDIAN.ReadOnly = True
                txtReferenceFareDIAN.Enabled = False
                txtFare.ReadOnly = False
                txtFare.Enabled = True
            End If

            If IsNumeric(txtFare.Text) Then
                'If txtForeignFare.Enabled Then
                'validar que sea una factura en dolares
                If Me.CoinIata = "COP" And Me.mTRM <> 0 Then
                    txtForeignFare.Text = Format(CDec(txtFare.Text) / mTRM, "###,###,###.00")
                Else
                    txtForeignFare.Text = Format(CDec(txtFare.Text), "###,###,###.00")
                End If
                ' End If
            End If
        End Sub

        Private Sub grdPayment_Navigate(ByVal sender As System.Object, ByVal ne As System.Windows.Forms.NavigateEventArgs) Handles grdPayment.Navigate

        End Sub


        Private Sub frmAirSegment_Closed(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Closed
            If Not Me.Save And Not PushCancelButton Then
                Call Cancel()
            End If
        End Sub

        Private Sub txtSerie_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtSerie.KeyPress
            If ((Asc(e.KeyChar) < Asc("0")) Or (Asc(e.KeyChar) > Asc("9"))) And (Asc(e.KeyChar) <> Keys.Back) Then
                e.Handled = True
            End If
        End Sub

        Private Sub txtTktNumber_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtTktNumber.KeyPress
            If ((Asc(e.KeyChar) < Asc("0")) Or (Asc(e.KeyChar) > Asc("9"))) And (Asc(e.KeyChar) <> Keys.Back) Then
                e.Handled = True
            End If
        End Sub



        Private Sub txtReferenceFareDIAN_TextChanged(sender As Object, e As EventArgs) Handles txtReferenceFareDIAN.TextChanged
            Try
                If String.IsNullOrEmpty(txtReferenceFareDIAN.Text) Then
                    txtReferenceFareDIAN.Text = "0"
                End If
                If String.IsNullOrEmpty(txtReferenceFareDIAN.Text) Or (Not String.IsNullOrEmpty(txtReferenceFareDIAN.Text) AndAlso IsNumeric(txtReferenceFareDIAN.Text) AndAlso Convert.ToDecimal(txtReferenceFareDIAN.Text) = 0) Then
                    txtFare.Enabled = True
                    txtFare.ReadOnly = False

                    txtReferenceFareDIAN.Enabled = False
                    txtReferenceFareDIAN.ReadOnly = True
                Else
                    txtFare.Enabled = False
                    txtFare.ReadOnly = True

                    txtReferenceFareDIAN.Enabled = True
                    txtReferenceFareDIAN.ReadOnly = False
                End If

            Catch ex As Exception
                MessageBox.Show(ex.Message)
            End Try
        End Sub

        Private Sub cboSupplier_DrawItem(sender As Object, e As DrawItemEventArgs)

            'Dim cb As ComboBox
            'cb = CType(sender, ComboBox)
            'Dim k = cb.Items(e.Index)
            'If (e.Index Mod 2) = 0 Then

            '    If Not e.ForeColor = Color.Red Then
            '        e.Graphics.DrawString(k.Row.ItemArray(1).ToString(), e.Font, New SolidBrush(Color.Red), e.Bounds)
            '    End If

            'Else
            '    If Not e.ForeColor = Color.Black Then
            '        e.Graphics.DrawString(k.Row.ItemArray(1).ToString(), e.Font, New SolidBrush(Color.Black), e.Bounds)
            '    End If


            'End If

        End Sub

        Private Sub lblNumber_Click(sender As Object, e As EventArgs) Handles lblNumber.Click

        End Sub

        Private Sub lblFlight_Click(sender As Object, e As EventArgs) Handles lblFlight.Click

        End Sub

        Private Sub Label9_Click(sender As Object, e As EventArgs) Handles Label9.Click

        End Sub

        Private Sub GroupBox1_Enter(sender As Object, e As EventArgs) Handles GroupBox1.Enter

        End Sub

        Private Sub grdItinerary_Navigate(sender As Object, ne As NavigateEventArgs) Handles grdItinerary.Navigate

        End Sub

        Private Sub Label14_Click(sender As Object, e As EventArgs) Handles Label14.Click

        End Sub
    End Class

End Namespace