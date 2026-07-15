Imports System.Text.RegularExpressions
Imports System.Windows.Forms
Imports AmadeusApi
Imports BackOffice.Backoffice
Imports DB_Component_V2

Namespace Billing_IO
    Public Class frmterrestrialPortion
        Inherits IntegraMenuUserC.IntegraForm
        Private dssupplierson As DataSet
        Private dsFile As DataSet
        Private mIntActualElement As Integer
        Private mIntActualRow As Integer
        Private mIntCustomerId As Integer
        Private oParams As Collection
        Private bLoadReasonCode As Boolean
        Private bLoadCCenter As Boolean
        Private bLoadEmployeeId As Boolean
        Private mdsProduct As DataSet
        Private api As clsAmadeusApi = New clsAmadeusApi
        Const PRODUCTS As Integer = 0
        Const SUBPRODUCTS As Integer = 1
        Const PRODUCTTYPES As Integer = 2
        Const PATMENTCARDSTABLE As Integer = 0
        Const PATMENTMETHODTABLE As Integer = 1
        Const AIRPORTSTABLE As Integer = 1
        Const TAXESTABLE As Integer = 0
        Public fromDA As Boolean
        Private mdsPaymentCharacteristics As DataSet
        Private mbNewItem As Boolean
        Private ActualTicketRow As Integer
        Private mintProductTypeId As Integer
        Private dssuppliers As DataSet
        Private bCancel As Boolean
        Private dsTaxesAndAirports As DataSet
        Private decTotal As Decimal
        Public ReadOnlyItem As Boolean
        Private objParameters As Collection
        Public TRM As Decimal
        Private mstrCustomerName As String
        Private HistoryUsd As Decimal
        Public vCambio As Boolean
        Public intPlanI As String
        Public intLiqvrAdulto As Integer
        Public intLiqvrChild As Integer
        Public intLiqvrtotal As Integer
        Public FromFile As Boolean
        Public MostrarCampoComision As Boolean
        'Daniel Torres 09/01/2006 se agrego la moneda para modificar el label de la moneda en un campo
        Private strCoinIataCode As String
        Friend WithEvents UscLabel1 As IntegraMenuUserC.uscLabel
        Friend WithEvents ComboPriceRef As ComboBox
        Friend WithEvents ComboBoxPayMode As ComboBox
        Friend WithEvents UscLabel2 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtReferenceFareDIAN As TextBox
        Friend WithEvents lblReferenceFareDIAN As IntegraMenuUserC.uscLabel
        Friend WithEvents cboTipoIdentificacion As ComboBox
        Friend WithEvents UscLabel3 As IntegraMenuUserC.uscLabel
        Friend WithEvents UscLabel4 As IntegraMenuUserC.uscLabel
        Public WithEvents txtIdentificacion As TextBox
        Friend WithEvents UscLabel5 As IntegraMenuUserC.uscLabel
        Private intId As Integer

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
        Friend WithEvents txtReferenceValue As System.Windows.Forms.TextBox
        Friend WithEvents cboEmployeeId As System.Windows.Forms.ComboBox
        Friend WithEvents cboReasonCode As System.Windows.Forms.ComboBox
        Friend WithEvents Label1 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label2 As IntegraMenuUserC.uscLabel
        Friend WithEvents cboCostCenter As System.Windows.Forms.ComboBox
        Friend WithEvents lblCCenter As IntegraMenuUserC.uscLabel
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents grdTaxes As System.Windows.Forms.DataGrid
        Friend WithEvents txtTktNumber As System.Windows.Forms.TextBox
        Friend WithEvents dgtsTaxes As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents dgtcTaxCode As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents dgtcTaxValue As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents cboPaymentMethod As System.Windows.Forms.ComboBox
        Friend WithEvents cboCards As System.Windows.Forms.ComboBox
        Friend WithEvents lblValue As IntegraMenuUserC.uscLabel
        Friend WithEvents Label7 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label8 As IntegraMenuUserC.uscLabel
        Friend WithEvents gbPayments As System.Windows.Forms.GroupBox
        Friend WithEvents txtPaymentValue As System.Windows.Forms.TextBox
        Friend WithEvents lblPayment As IntegraMenuUserC.uscLabel
        Friend WithEvents lblCards As IntegraMenuUserC.uscLabel
        Friend WithEvents cmdAddPayment As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtCardType As System.Windows.Forms.TextBox
        Friend WithEvents txtVoucher As System.Windows.Forms.TextBox
        Friend WithEvents lblVoucher As IntegraMenuUserC.uscLabel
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
        Friend WithEvents txtPaxFname As System.Windows.Forms.TextBox
        Friend WithEvents lblPaxName As IntegraMenuUserC.uscLabel
        Friend WithEvents txtPaxLName As System.Windows.Forms.TextBox
        Friend WithEvents lblPaxLastName As IntegraMenuUserC.uscLabel
        Friend WithEvents dtpReasonDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents Label4 As IntegraMenuUserC.uscLabel
        Friend WithEvents lblReferenceValue As IntegraMenuUserC.uscLabel
        Friend WithEvents cmdremoveTax As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtAuthorization As System.Windows.Forms.TextBox
        Friend WithEvents Label3 As IntegraMenuUserC.uscLabel
        Friend WithEvents nudAdults As System.Windows.Forms.NumericUpDown
        Friend WithEvents nudChildren As System.Windows.Forms.NumericUpDown
        Friend WithEvents txtObservations As System.Windows.Forms.TextBox
        Friend WithEvents Label5 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label6 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label9 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtLocalizador As System.Windows.Forms.TextBox
        Friend WithEvents Label10 As IntegraMenuUserC.uscLabel
        Friend WithEvents nudNights As System.Windows.Forms.NumericUpDown
        Friend WithEvents nudDays As System.Windows.Forms.NumericUpDown
        Friend WithEvents Label11 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label12 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtFeeding As System.Windows.Forms.TextBox
        Friend WithEvents Label13 As IntegraMenuUserC.uscLabel
        Friend WithEvents dtpFinalDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents dtpInitialdate As System.Windows.Forms.DateTimePicker
        Friend WithEvents Label14 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label15 As IntegraMenuUserC.uscLabel
        Friend WithEvents cboServiceSupplier As System.Windows.Forms.ComboBox
        Friend WithEvents Label16 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label17 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtacomadation As System.Windows.Forms.TextBox
        Friend WithEvents cmdNewCCard As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents imgListToolBar As System.Windows.Forms.ImageList
        Friend WithEvents dgtcCreditCardNumber As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents Label18 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtForeignFare As System.Windows.Forms.TextBox
        Friend WithEvents lblPasajerosAdicionales As IntegraMenuUserC.uscLabel
        Friend WithEvents txtPAsajerosAdicionales As System.Windows.Forms.TextBox
        Friend WithEvents Label19 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label20 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtAdulto As System.Windows.Forms.TextBox
        Friend WithEvents txtChild As System.Windows.Forms.TextBox
        Friend WithEvents grpIndividual As System.Windows.Forms.GroupBox
        Friend WithEvents chkRevisados As System.Windows.Forms.CheckBox
        Friend WithEvents lblCodigoComision As IntegraMenuUserC.uscLabel
        Friend WithEvents cboCodigoComission As System.Windows.Forms.ComboBox
        Private loading As Boolean
        Private msgValidatetax As String = ""
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.components = New System.ComponentModel.Container()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmterrestrialPortion))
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
            Me.grdTaxes = New System.Windows.Forms.DataGrid()
            Me.dgtsTaxes = New System.Windows.Forms.DataGridTableStyle()
            Me.dgtcTaxCode = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.dgtcTaxValue = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.txtReferenceValue = New System.Windows.Forms.TextBox()
            Me.cboEmployeeId = New System.Windows.Forms.ComboBox()
            Me.cboReasonCode = New System.Windows.Forms.ComboBox()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.lblReferenceValue = New IntegraMenuUserC.uscLabel()
            Me.cboCostCenter = New System.Windows.Forms.ComboBox()
            Me.lblCCenter = New IntegraMenuUserC.uscLabel()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.chkRevisados = New System.Windows.Forms.CheckBox()
            Me.Label16 = New IntegraMenuUserC.uscLabel()
            Me.cboServiceSupplier = New System.Windows.Forms.ComboBox()
            Me.GroupBox2 = New System.Windows.Forms.GroupBox()
            Me.UscLabel5 = New IntegraMenuUserC.uscLabel()
            Me.cboTipoIdentificacion = New System.Windows.Forms.ComboBox()
            Me.UscLabel3 = New IntegraMenuUserC.uscLabel()
            Me.UscLabel4 = New IntegraMenuUserC.uscLabel()
            Me.txtIdentificacion = New System.Windows.Forms.TextBox()
            Me.txtReferenceFareDIAN = New System.Windows.Forms.TextBox()
            Me.lblReferenceFareDIAN = New IntegraMenuUserC.uscLabel()
            Me.Label4 = New IntegraMenuUserC.uscLabel()
            Me.UscLabel1 = New IntegraMenuUserC.uscLabel()
            Me.txtLocalizador = New System.Windows.Forms.TextBox()
            Me.ComboPriceRef = New System.Windows.Forms.ComboBox()
            Me.lblCodigoComision = New IntegraMenuUserC.uscLabel()
            Me.cboCodigoComission = New System.Windows.Forms.ComboBox()
            Me.grpIndividual = New System.Windows.Forms.GroupBox()
            Me.txtChild = New System.Windows.Forms.TextBox()
            Me.txtAdulto = New System.Windows.Forms.TextBox()
            Me.Label20 = New IntegraMenuUserC.uscLabel()
            Me.Label19 = New IntegraMenuUserC.uscLabel()
            Me.txtPAsajerosAdicionales = New System.Windows.Forms.TextBox()
            Me.lblPasajerosAdicionales = New IntegraMenuUserC.uscLabel()
            Me.txtForeignFare = New System.Windows.Forms.TextBox()
            Me.Label18 = New IntegraMenuUserC.uscLabel()
            Me.txtacomadation = New System.Windows.Forms.TextBox()
            Me.Label17 = New IntegraMenuUserC.uscLabel()
            Me.Label15 = New IntegraMenuUserC.uscLabel()
            Me.Label14 = New IntegraMenuUserC.uscLabel()
            Me.dtpInitialdate = New System.Windows.Forms.DateTimePicker()
            Me.dtpFinalDate = New System.Windows.Forms.DateTimePicker()
            Me.Label13 = New IntegraMenuUserC.uscLabel()
            Me.txtFeeding = New System.Windows.Forms.TextBox()
            Me.Label12 = New IntegraMenuUserC.uscLabel()
            Me.Label11 = New IntegraMenuUserC.uscLabel()
            Me.nudDays = New System.Windows.Forms.NumericUpDown()
            Me.nudNights = New System.Windows.Forms.NumericUpDown()
            Me.Label10 = New IntegraMenuUserC.uscLabel()
            Me.Label9 = New IntegraMenuUserC.uscLabel()
            Me.Label6 = New IntegraMenuUserC.uscLabel()
            Me.txtObservations = New System.Windows.Forms.TextBox()
            Me.nudChildren = New System.Windows.Forms.NumericUpDown()
            Me.nudAdults = New System.Windows.Forms.NumericUpDown()
            Me.dtpReasonDate = New System.Windows.Forms.DateTimePicker()
            Me.lblPaxLastName = New IntegraMenuUserC.uscLabel()
            Me.txtPaxLName = New System.Windows.Forms.TextBox()
            Me.txtPaxFname = New System.Windows.Forms.TextBox()
            Me.lblPaxName = New IntegraMenuUserC.uscLabel()
            Me.cboTaxes = New System.Windows.Forms.ComboBox()
            Me.txtTaxValue = New System.Windows.Forms.TextBox()
            Me.cmdAddTax = New IntegraMenuUserC.uscIntegraBoton()
            Me.cmdremoveTax = New IntegraMenuUserC.uscIntegraBoton()
            Me.Label7 = New IntegraMenuUserC.uscLabel()
            Me.Label8 = New IntegraMenuUserC.uscLabel()
            Me.Label5 = New IntegraMenuUserC.uscLabel()
            Me.gbPayments = New System.Windows.Forms.GroupBox()
            Me.cmdCancel = New IntegraMenuUserC.uscIntegraBoton()
            Me.cmdOk = New IntegraMenuUserC.uscIntegraBoton()
            Me.ComboBoxPayMode = New System.Windows.Forms.ComboBox()
            Me.UscLabel2 = New IntegraMenuUserC.uscLabel()
            Me.cmdNewCCard = New IntegraMenuUserC.uscIntegraBoton()
            Me.imgListToolBar = New System.Windows.Forms.ImageList(Me.components)
            Me.grdPayment = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
            Me.dgtcPaymentMethod = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.dgtcValue = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.dgtcCreditCardNumber = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.dgtcVoucher = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.Label3 = New IntegraMenuUserC.uscLabel()
            Me.txtAuthorization = New System.Windows.Forms.TextBox()
            Me.lblVoucher = New IntegraMenuUserC.uscLabel()
            Me.txtVoucher = New System.Windows.Forms.TextBox()
            Me.txtCardType = New System.Windows.Forms.TextBox()
            Me.lblCards = New IntegraMenuUserC.uscLabel()
            Me.cmdAddPayment = New IntegraMenuUserC.uscIntegraBoton()
            Me.lblValue = New IntegraMenuUserC.uscLabel()
            Me.cboCards = New System.Windows.Forms.ComboBox()
            Me.txtPaymentValue = New System.Windows.Forms.TextBox()
            Me.lblPayment = New IntegraMenuUserC.uscLabel()
            Me.cboPaymentMethod = New System.Windows.Forms.ComboBox()
            CType(Me.grdTaxes, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.GroupBox1.SuspendLayout()
            Me.GroupBox2.SuspendLayout()
            Me.grpIndividual.SuspendLayout()
            CType(Me.nudDays, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.nudNights, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.nudChildren, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.nudAdults, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.gbPayments.SuspendLayout()
            CType(Me.grdPayment, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.SuspendLayout()
            '
            'txtTotal
            '
            Me.txtTotal.Location = New System.Drawing.Point(292, 41)
            Me.txtTotal.Margin = New System.Windows.Forms.Padding(2)
            Me.txtTotal.Name = "txtTotal"
            Me.txtTotal.ReadOnly = True
            Me.txtTotal.Size = New System.Drawing.Size(68, 20)
            Me.txtTotal.TabIndex = 57
            Me.txtTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'txtFare
            '
            Me.txtFare.Location = New System.Drawing.Point(123, 41)
            Me.txtFare.Margin = New System.Windows.Forms.Padding(2)
            Me.txtFare.MaxLength = 20
            Me.txtFare.Name = "txtFare"
            Me.txtFare.Size = New System.Drawing.Size(68, 20)
            Me.txtFare.TabIndex = 5
            Me.txtFare.Text = "0"
            Me.txtFare.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'txtSerie
            '
            Me.txtSerie.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
            Me.txtSerie.Location = New System.Drawing.Point(9, 41)
            Me.txtSerie.Margin = New System.Windows.Forms.Padding(2)
            Me.txtSerie.Name = "txtSerie"
            Me.txtSerie.Size = New System.Drawing.Size(37, 20)
            Me.txtSerie.TabIndex = 3
            Me.txtSerie.Tag = "0"
            '
            'txtTktNumber
            '
            Me.txtTktNumber.Location = New System.Drawing.Point(50, 41)
            Me.txtTktNumber.Margin = New System.Windows.Forms.Padding(2)
            Me.txtTktNumber.Name = "txtTktNumber"
            Me.txtTktNumber.Size = New System.Drawing.Size(68, 20)
            Me.txtTktNumber.TabIndex = 4
            '
            'lblFare
            '
            Me.lblFare.AutoSize = True
            Me.lblFare.Location = New System.Drawing.Point(121, 21)
            Me.lblFare.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lblFare.Name = "lblFare"
            Me.lblFare.Size = New System.Drawing.Size(34, 13)
            Me.lblFare.TabIndex = 4
            Me.lblFare.Text = "Tarifa"
            '
            'lblTotal
            '
            Me.lblTotal.AutoSize = True
            Me.lblTotal.Location = New System.Drawing.Point(290, 21)
            Me.lblTotal.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lblTotal.Name = "lblTotal"
            Me.lblTotal.Size = New System.Drawing.Size(31, 13)
            Me.lblTotal.TabIndex = 5
            Me.lblTotal.Text = "Total"
            '
            'lblNumber
            '
            Me.lblNumber.AutoSize = True
            Me.lblNumber.Location = New System.Drawing.Point(54, 21)
            Me.lblNumber.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lblNumber.Name = "lblNumber"
            Me.lblNumber.Size = New System.Drawing.Size(44, 13)
            Me.lblNumber.TabIndex = 6
            Me.lblNumber.Text = "Número"
            '
            'lblSerie
            '
            Me.lblSerie.AutoSize = True
            Me.lblSerie.Location = New System.Drawing.Point(8, 21)
            Me.lblSerie.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lblSerie.Name = "lblSerie"
            Me.lblSerie.Size = New System.Drawing.Size(31, 13)
            Me.lblSerie.TabIndex = 7
            Me.lblSerie.Text = "Serie"
            '
            'lblProducts
            '
            Me.lblProducts.AutoSize = True
            Me.lblProducts.Location = New System.Drawing.Point(8, 20)
            Me.lblProducts.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lblProducts.Name = "lblProducts"
            Me.lblProducts.Size = New System.Drawing.Size(53, 13)
            Me.lblProducts.TabIndex = 8
            Me.lblProducts.Text = "Producto:"
            '
            'lblSupplier
            '
            Me.lblSupplier.AutoSize = True
            Me.lblSupplier.Location = New System.Drawing.Point(257, 20)
            Me.lblSupplier.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lblSupplier.Name = "lblSupplier"
            Me.lblSupplier.Size = New System.Drawing.Size(59, 13)
            Me.lblSupplier.TabIndex = 9
            Me.lblSupplier.Text = "Proveedor:"
            '
            'cboProducts
            '
            Me.cboProducts.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboProducts.Location = New System.Drawing.Point(58, 18)
            Me.cboProducts.Margin = New System.Windows.Forms.Padding(2)
            Me.cboProducts.Name = "cboProducts"
            Me.cboProducts.Size = New System.Drawing.Size(196, 21)
            Me.cboProducts.TabIndex = 0
            '
            'cboSupplier
            '
            Me.cboSupplier.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboSupplier.Location = New System.Drawing.Point(315, 18)
            Me.cboSupplier.Margin = New System.Windows.Forms.Padding(2)
            Me.cboSupplier.Name = "cboSupplier"
            Me.cboSupplier.Size = New System.Drawing.Size(253, 21)
            Me.cboSupplier.TabIndex = 1
            '
            'grdTaxes
            '
            Me.grdTaxes.CaptionText = "Impuestos"
            Me.grdTaxes.CaptionVisible = False
            Me.grdTaxes.DataMember = ""
            Me.grdTaxes.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdTaxes.Location = New System.Drawing.Point(326, 293)
            Me.grdTaxes.Margin = New System.Windows.Forms.Padding(2)
            Me.grdTaxes.Name = "grdTaxes"
            Me.grdTaxes.Size = New System.Drawing.Size(244, 67)
            Me.grdTaxes.TabIndex = 20
            Me.grdTaxes.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.dgtsTaxes})
            Me.grdTaxes.TabStop = False
            '
            'dgtsTaxes
            '
            Me.dgtsTaxes.DataGrid = Me.grdTaxes
            Me.dgtsTaxes.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.dgtcTaxCode, Me.dgtcTaxValue})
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
            'txtReferenceValue
            '
            Me.txtReferenceValue.Location = New System.Drawing.Point(117, 205)
            Me.txtReferenceValue.Margin = New System.Windows.Forms.Padding(2)
            Me.txtReferenceValue.Name = "txtReferenceValue"
            Me.txtReferenceValue.Size = New System.Drawing.Size(73, 20)
            Me.txtReferenceValue.TabIndex = 11
            Me.txtReferenceValue.Visible = False
            '
            'cboEmployeeId
            '
            Me.cboEmployeeId.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboEmployeeId.DropDownWidth = 300
            Me.cboEmployeeId.Location = New System.Drawing.Point(9, 205)
            Me.cboEmployeeId.Margin = New System.Windows.Forms.Padding(2)
            Me.cboEmployeeId.Name = "cboEmployeeId"
            Me.cboEmployeeId.Size = New System.Drawing.Size(95, 21)
            Me.cboEmployeeId.TabIndex = 13
            '
            'cboReasonCode
            '
            Me.cboReasonCode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboReasonCode.DropDownWidth = 300
            Me.cboReasonCode.Location = New System.Drawing.Point(115, 240)
            Me.cboReasonCode.Margin = New System.Windows.Forms.Padding(2)
            Me.cboReasonCode.Name = "cboReasonCode"
            Me.cboReasonCode.Size = New System.Drawing.Size(168, 21)
            Me.cboReasonCode.TabIndex = 10
            '
            'Label1
            '
            Me.Label1.AutoSize = True
            Me.Label1.Location = New System.Drawing.Point(8, 184)
            Me.Label1.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(81, 13)
            Me.Label1.TabIndex = 17
            Me.Label1.Text = "Id de Empleado"
            '
            'Label2
            '
            Me.Label2.AutoSize = True
            Me.Label2.Location = New System.Drawing.Point(8, 184)
            Me.Label2.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(72, 13)
            Me.Label2.TabIndex = 18
            Me.Label2.Text = "Reason Code"
            Me.Label2.Visible = False
            '
            'lblReferenceValue
            '
            Me.lblReferenceValue.AutoSize = True
            Me.lblReferenceValue.Location = New System.Drawing.Point(116, 184)
            Me.lblReferenceValue.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lblReferenceValue.Name = "lblReferenceValue"
            Me.lblReferenceValue.Size = New System.Drawing.Size(72, 13)
            Me.lblReferenceValue.TabIndex = 19
            Me.lblReferenceValue.Text = "T. Referencia"
            Me.lblReferenceValue.Visible = False
            '
            'cboCostCenter
            '
            Me.cboCostCenter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboCostCenter.DropDownWidth = 300
            Me.cboCostCenter.Location = New System.Drawing.Point(116, 205)
            Me.cboCostCenter.Margin = New System.Windows.Forms.Padding(2)
            Me.cboCostCenter.Name = "cboCostCenter"
            Me.cboCostCenter.Size = New System.Drawing.Size(92, 21)
            Me.cboCostCenter.TabIndex = 14
            '
            'lblCCenter
            '
            Me.lblCCenter.AutoSize = True
            Me.lblCCenter.Location = New System.Drawing.Point(116, 184)
            Me.lblCCenter.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lblCCenter.Name = "lblCCenter"
            Me.lblCCenter.Size = New System.Drawing.Size(83, 13)
            Me.lblCCenter.TabIndex = 21
            Me.lblCCenter.Text = "Centro de Costo"
            '
            'GroupBox1
            '
            Me.GroupBox1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.GroupBox1.Controls.Add(Me.chkRevisados)
            Me.GroupBox1.Controls.Add(Me.Label16)
            Me.GroupBox1.Controls.Add(Me.cboServiceSupplier)
            Me.GroupBox1.Controls.Add(Me.cboProducts)
            Me.GroupBox1.Controls.Add(Me.cboSupplier)
            Me.GroupBox1.Controls.Add(Me.lblProducts)
            Me.GroupBox1.Controls.Add(Me.lblSupplier)
            Me.GroupBox1.Location = New System.Drawing.Point(9, 6)
            Me.GroupBox1.Margin = New System.Windows.Forms.Padding(2)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Padding = New System.Windows.Forms.Padding(2)
            Me.GroupBox1.Size = New System.Drawing.Size(581, 69)
            Me.GroupBox1.TabIndex = 22
            Me.GroupBox1.TabStop = False
            Me.GroupBox1.Text = "Producto"
            '
            'chkRevisados
            '
            Me.chkRevisados.Location = New System.Drawing.Point(494, 47)
            Me.chkRevisados.Margin = New System.Windows.Forms.Padding(2)
            Me.chkRevisados.Name = "chkRevisados"
            Me.chkRevisados.Size = New System.Drawing.Size(72, 15)
            Me.chkRevisados.TabIndex = 12
            Me.chkRevisados.Text = "Revisado"
            '
            'Label16
            '
            Me.Label16.AutoSize = True
            Me.Label16.Location = New System.Drawing.Point(8, 46)
            Me.Label16.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label16.Name = "Label16"
            Me.Label16.Size = New System.Drawing.Size(115, 13)
            Me.Label16.TabIndex = 11
            Me.Label16.Text = "Proveedor del servicio:"
            '
            'cboServiceSupplier
            '
            Me.cboServiceSupplier.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboServiceSupplier.Location = New System.Drawing.Point(129, 45)
            Me.cboServiceSupplier.Margin = New System.Windows.Forms.Padding(2)
            Me.cboServiceSupplier.Name = "cboServiceSupplier"
            Me.cboServiceSupplier.Size = New System.Drawing.Size(361, 21)
            Me.cboServiceSupplier.TabIndex = 2
            '
            'GroupBox2
            '
            Me.GroupBox2.Controls.Add(Me.UscLabel5)
            Me.GroupBox2.Controls.Add(Me.cboTipoIdentificacion)
            Me.GroupBox2.Controls.Add(Me.UscLabel3)
            Me.GroupBox2.Controls.Add(Me.UscLabel4)
            Me.GroupBox2.Controls.Add(Me.txtIdentificacion)
            Me.GroupBox2.Controls.Add(Me.txtReferenceFareDIAN)
            Me.GroupBox2.Controls.Add(Me.lblReferenceFareDIAN)
            Me.GroupBox2.Controls.Add(Me.Label4)
            Me.GroupBox2.Controls.Add(Me.UscLabel1)
            Me.GroupBox2.Controls.Add(Me.txtLocalizador)
            Me.GroupBox2.Controls.Add(Me.cboCostCenter)
            Me.GroupBox2.Controls.Add(Me.ComboPriceRef)
            Me.GroupBox2.Controls.Add(Me.lblCodigoComision)
            Me.GroupBox2.Controls.Add(Me.cboCodigoComission)
            Me.GroupBox2.Controls.Add(Me.grpIndividual)
            Me.GroupBox2.Controls.Add(Me.txtPAsajerosAdicionales)
            Me.GroupBox2.Controls.Add(Me.lblPasajerosAdicionales)
            Me.GroupBox2.Controls.Add(Me.txtForeignFare)
            Me.GroupBox2.Controls.Add(Me.Label18)
            Me.GroupBox2.Controls.Add(Me.txtacomadation)
            Me.GroupBox2.Controls.Add(Me.Label17)
            Me.GroupBox2.Controls.Add(Me.Label15)
            Me.GroupBox2.Controls.Add(Me.Label14)
            Me.GroupBox2.Controls.Add(Me.dtpInitialdate)
            Me.GroupBox2.Controls.Add(Me.dtpFinalDate)
            Me.GroupBox2.Controls.Add(Me.Label13)
            Me.GroupBox2.Controls.Add(Me.txtFeeding)
            Me.GroupBox2.Controls.Add(Me.Label12)
            Me.GroupBox2.Controls.Add(Me.Label11)
            Me.GroupBox2.Controls.Add(Me.nudDays)
            Me.GroupBox2.Controls.Add(Me.nudNights)
            Me.GroupBox2.Controls.Add(Me.Label10)
            Me.GroupBox2.Controls.Add(Me.Label9)
            Me.GroupBox2.Controls.Add(Me.Label6)
            Me.GroupBox2.Controls.Add(Me.txtObservations)
            Me.GroupBox2.Controls.Add(Me.nudChildren)
            Me.GroupBox2.Controls.Add(Me.nudAdults)
            Me.GroupBox2.Controls.Add(Me.dtpReasonDate)
            Me.GroupBox2.Controls.Add(Me.lblPaxLastName)
            Me.GroupBox2.Controls.Add(Me.txtPaxLName)
            Me.GroupBox2.Controls.Add(Me.txtPaxFname)
            Me.GroupBox2.Controls.Add(Me.lblPaxName)
            Me.GroupBox2.Controls.Add(Me.txtFare)
            Me.GroupBox2.Controls.Add(Me.txtSerie)
            Me.GroupBox2.Controls.Add(Me.txtTktNumber)
            Me.GroupBox2.Controls.Add(Me.lblFare)
            Me.GroupBox2.Controls.Add(Me.lblTotal)
            Me.GroupBox2.Controls.Add(Me.lblNumber)
            Me.GroupBox2.Controls.Add(Me.lblSerie)
            Me.GroupBox2.Controls.Add(Me.txtTotal)
            Me.GroupBox2.Controls.Add(Me.cboEmployeeId)
            Me.GroupBox2.Controls.Add(Me.cboReasonCode)
            Me.GroupBox2.Controls.Add(Me.Label1)
            Me.GroupBox2.Controls.Add(Me.Label2)
            Me.GroupBox2.Controls.Add(Me.lblReferenceValue)
            Me.GroupBox2.Controls.Add(Me.lblCCenter)
            Me.GroupBox2.Controls.Add(Me.cboTaxes)
            Me.GroupBox2.Controls.Add(Me.txtTaxValue)
            Me.GroupBox2.Controls.Add(Me.cmdAddTax)
            Me.GroupBox2.Controls.Add(Me.cmdremoveTax)
            Me.GroupBox2.Controls.Add(Me.Label7)
            Me.GroupBox2.Controls.Add(Me.Label8)
            Me.GroupBox2.Controls.Add(Me.grdTaxes)
            Me.GroupBox2.Controls.Add(Me.Label5)
            Me.GroupBox2.Controls.Add(Me.txtReferenceValue)
            Me.GroupBox2.Location = New System.Drawing.Point(9, 75)
            Me.GroupBox2.Margin = New System.Windows.Forms.Padding(2)
            Me.GroupBox2.Name = "GroupBox2"
            Me.GroupBox2.Padding = New System.Windows.Forms.Padding(2)
            Me.GroupBox2.Size = New System.Drawing.Size(581, 448)
            Me.GroupBox2.TabIndex = 23
            Me.GroupBox2.TabStop = False
            Me.GroupBox2.Text = "Porción Terrestre"
            '
            'UscLabel5
            '
            Me.UscLabel5.AutoSize = True
            Me.UscLabel5.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.UscLabel5.Location = New System.Drawing.Point(9, 240)
            Me.UscLabel5.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.UscLabel5.Name = "UscLabel5"
            Me.UscLabel5.Size = New System.Drawing.Size(90, 13)
            Me.UscLabel5.TabIndex = 70
            Me.UscLabel5.Text = "Razones de Viaje"
            '
            'cboTipoIdentificacion
            '
            Me.cboTipoIdentificacion.DropDownWidth = 300
            Me.cboTipoIdentificacion.Items.AddRange(New Object() {"CC", "PA", "CE", "NIT", "TI", "TR", "NUIP", "RN", "TE", "TDE"})
            Me.cboTipoIdentificacion.Location = New System.Drawing.Point(100, 108)
            Me.cboTipoIdentificacion.Margin = New System.Windows.Forms.Padding(2)
            Me.cboTipoIdentificacion.Name = "cboTipoIdentificacion"
            Me.cboTipoIdentificacion.Size = New System.Drawing.Size(96, 21)
            Me.cboTipoIdentificacion.TabIndex = 69
            '
            'UscLabel3
            '
            Me.UscLabel3.AutoSize = True
            Me.UscLabel3.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.UscLabel3.Location = New System.Drawing.Point(9, 111)
            Me.UscLabel3.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.UscLabel3.Name = "UscLabel3"
            Me.UscLabel3.Size = New System.Drawing.Size(93, 13)
            Me.UscLabel3.TabIndex = 68
            Me.UscLabel3.Text = "Tipo identificación"
            '
            'UscLabel4
            '
            Me.UscLabel4.AutoSize = True
            Me.UscLabel4.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.UscLabel4.Location = New System.Drawing.Point(205, 111)
            Me.UscLabel4.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.UscLabel4.Name = "UscLabel4"
            Me.UscLabel4.Size = New System.Drawing.Size(114, 13)
            Me.UscLabel4.TabIndex = 67
            Me.UscLabel4.Text = "Identificación Pasajero"
            '
            'txtIdentificacion
            '
            Me.txtIdentificacion.Location = New System.Drawing.Point(323, 107)
            Me.txtIdentificacion.Margin = New System.Windows.Forms.Padding(2)
            Me.txtIdentificacion.MaxLength = 30
            Me.txtIdentificacion.Name = "txtIdentificacion"
            Me.txtIdentificacion.Size = New System.Drawing.Size(100, 20)
            Me.txtIdentificacion.TabIndex = 66
            '
            'txtReferenceFareDIAN
            '
            Me.txtReferenceFareDIAN.Location = New System.Drawing.Point(367, 41)
            Me.txtReferenceFareDIAN.Margin = New System.Windows.Forms.Padding(1)
            Me.txtReferenceFareDIAN.MaxLength = 12
            Me.txtReferenceFareDIAN.Name = "txtReferenceFareDIAN"
            Me.txtReferenceFareDIAN.Size = New System.Drawing.Size(105, 20)
            Me.txtReferenceFareDIAN.TabIndex = 65
            Me.txtReferenceFareDIAN.Text = "0"
            Me.txtReferenceFareDIAN.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'lblReferenceFareDIAN
            '
            Me.lblReferenceFareDIAN.AutoSize = True
            Me.lblReferenceFareDIAN.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblReferenceFareDIAN.Location = New System.Drawing.Point(364, 21)
            Me.lblReferenceFareDIAN.Margin = New System.Windows.Forms.Padding(1, 0, 1, 0)
            Me.lblReferenceFareDIAN.Name = "lblReferenceFareDIAN"
            Me.lblReferenceFareDIAN.Size = New System.Drawing.Size(107, 13)
            Me.lblReferenceFareDIAN.TabIndex = 64
            Me.lblReferenceFareDIAN.Text = "Precio de Referencia"
            '
            'Label4
            '
            Me.Label4.AutoSize = True
            Me.Label4.Location = New System.Drawing.Point(219, 184)
            Me.Label4.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label4.Name = "Label4"
            Me.Label4.Size = New System.Drawing.Size(95, 13)
            Me.Label4.TabIndex = 36
            Me.Label4.Text = "Fecha de Reserva"
            Me.Label4.Visible = False
            '
            'UscLabel1
            '
            Me.UscLabel1.AutoSize = True
            Me.UscLabel1.Location = New System.Drawing.Point(477, 20)
            Me.UscLabel1.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.UscLabel1.Name = "UscLabel1"
            Me.UscLabel1.Size = New System.Drawing.Size(92, 13)
            Me.UscLabel1.TabIndex = 63
            Me.UscLabel1.Text = "Precio Referencia"
            Me.UscLabel1.Visible = False
            '
            'txtLocalizador
            '
            Me.txtLocalizador.Location = New System.Drawing.Point(221, 204)
            Me.txtLocalizador.Margin = New System.Windows.Forms.Padding(2)
            Me.txtLocalizador.Name = "txtLocalizador"
            Me.txtLocalizador.Size = New System.Drawing.Size(80, 20)
            Me.txtLocalizador.TabIndex = 15
            '
            'ComboPriceRef
            '
            Me.ComboPriceRef.DropDownHeight = 104
            Me.ComboPriceRef.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.ComboPriceRef.IntegralHeight = False
            Me.ComboPriceRef.ItemHeight = 13
            Me.ComboPriceRef.Location = New System.Drawing.Point(479, 41)
            Me.ComboPriceRef.Margin = New System.Windows.Forms.Padding(2)
            Me.ComboPriceRef.Name = "ComboPriceRef"
            Me.ComboPriceRef.Size = New System.Drawing.Size(91, 21)
            Me.ComboPriceRef.TabIndex = 7
            Me.ComboPriceRef.Visible = False
            '
            'lblCodigoComision
            '
            Me.lblCodigoComision.AutoSize = True
            Me.lblCodigoComision.Location = New System.Drawing.Point(323, 367)
            Me.lblCodigoComision.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lblCodigoComision.Name = "lblCodigoComision"
            Me.lblCodigoComision.Size = New System.Drawing.Size(85, 13)
            Me.lblCodigoComision.TabIndex = 61
            Me.lblCodigoComision.Text = "Código Comisión"
            '
            'cboCodigoComission
            '
            Me.cboCodigoComission.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboCodigoComission.Location = New System.Drawing.Point(326, 389)
            Me.cboCodigoComission.Margin = New System.Windows.Forms.Padding(2)
            Me.cboCodigoComission.Name = "cboCodigoComission"
            Me.cboCodigoComission.Size = New System.Drawing.Size(80, 21)
            Me.cboCodigoComission.TabIndex = 60
            '
            'grpIndividual
            '
            Me.grpIndividual.Controls.Add(Me.txtChild)
            Me.grpIndividual.Controls.Add(Me.txtAdulto)
            Me.grpIndividual.Controls.Add(Me.Label20)
            Me.grpIndividual.Controls.Add(Me.Label19)
            Me.grpIndividual.Location = New System.Drawing.Point(116, 263)
            Me.grpIndividual.Margin = New System.Windows.Forms.Padding(2)
            Me.grpIndividual.Name = "grpIndividual"
            Me.grpIndividual.Padding = New System.Windows.Forms.Padding(2)
            Me.grpIndividual.Size = New System.Drawing.Size(184, 92)
            Me.grpIndividual.TabIndex = 59
            Me.grpIndividual.TabStop = False
            Me.grpIndividual.Text = "Valor plan individual"
            Me.grpIndividual.Visible = False
            '
            'txtChild
            '
            Me.txtChild.Enabled = False
            Me.txtChild.Location = New System.Drawing.Point(64, 53)
            Me.txtChild.Margin = New System.Windows.Forms.Padding(2)
            Me.txtChild.Name = "txtChild"
            Me.txtChild.Size = New System.Drawing.Size(108, 20)
            Me.txtChild.TabIndex = 19
            Me.txtChild.Text = "0.00"
            Me.txtChild.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'txtAdulto
            '
            Me.txtAdulto.Enabled = False
            Me.txtAdulto.Location = New System.Drawing.Point(62, 19)
            Me.txtAdulto.Margin = New System.Windows.Forms.Padding(2)
            Me.txtAdulto.Name = "txtAdulto"
            Me.txtAdulto.Size = New System.Drawing.Size(109, 20)
            Me.txtAdulto.TabIndex = 17
            Me.txtAdulto.Text = "0.00"
            Me.txtAdulto.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'Label20
            '
            Me.Label20.AutoSize = True
            Me.Label20.Location = New System.Drawing.Point(14, 53)
            Me.Label20.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label20.Name = "Label20"
            Me.Label20.Size = New System.Drawing.Size(32, 13)
            Me.Label20.TabIndex = 1
            Me.Label20.Text = "Niño:"
            '
            'Label19
            '
            Me.Label19.AutoSize = True
            Me.Label19.Location = New System.Drawing.Point(14, 20)
            Me.Label19.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label19.Name = "Label19"
            Me.Label19.Size = New System.Drawing.Size(40, 13)
            Me.Label19.TabIndex = 0
            Me.Label19.Text = "Adulto:"
            '
            'txtPAsajerosAdicionales
            '
            Me.txtPAsajerosAdicionales.Location = New System.Drawing.Point(9, 156)
            Me.txtPAsajerosAdicionales.Margin = New System.Windows.Forms.Padding(2)
            Me.txtPAsajerosAdicionales.MaxLength = 1000
            Me.txtPAsajerosAdicionales.Name = "txtPAsajerosAdicionales"
            Me.txtPAsajerosAdicionales.Size = New System.Drawing.Size(561, 20)
            Me.txtPAsajerosAdicionales.TabIndex = 9
            '
            'lblPasajerosAdicionales
            '
            Me.lblPasajerosAdicionales.AutoSize = True
            Me.lblPasajerosAdicionales.Location = New System.Drawing.Point(7, 140)
            Me.lblPasajerosAdicionales.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lblPasajerosAdicionales.Name = "lblPasajerosAdicionales"
            Me.lblPasajerosAdicionales.Size = New System.Drawing.Size(110, 13)
            Me.lblPasajerosAdicionales.TabIndex = 58
            Me.lblPasajerosAdicionales.Text = "Pasajeros Adicionales"
            '
            'txtForeignFare
            '
            Me.txtForeignFare.Enabled = False
            Me.txtForeignFare.Location = New System.Drawing.Point(196, 41)
            Me.txtForeignFare.Margin = New System.Windows.Forms.Padding(2)
            Me.txtForeignFare.Name = "txtForeignFare"
            Me.txtForeignFare.Size = New System.Drawing.Size(92, 20)
            Me.txtForeignFare.TabIndex = 6
            Me.txtForeignFare.Text = "0"
            Me.txtForeignFare.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'Label18
            '
            Me.Label18.AutoSize = True
            Me.Label18.Location = New System.Drawing.Point(194, 21)
            Me.Label18.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label18.Name = "Label18"
            Me.Label18.Size = New System.Drawing.Size(84, 13)
            Me.Label18.TabIndex = 56
            Me.Label18.Text = "Tarifa Extranjera"
            '
            'txtacomadation
            '
            Me.txtacomadation.Location = New System.Drawing.Point(10, 389)
            Me.txtacomadation.Margin = New System.Windows.Forms.Padding(2)
            Me.txtacomadation.Name = "txtacomadation"
            Me.txtacomadation.Size = New System.Drawing.Size(277, 20)
            Me.txtacomadation.TabIndex = 22
            '
            'Label17
            '
            Me.Label17.AutoSize = True
            Me.Label17.Location = New System.Drawing.Point(8, 367)
            Me.Label17.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label17.Name = "Label17"
            Me.Label17.Size = New System.Drawing.Size(72, 13)
            Me.Label17.TabIndex = 55
            Me.Label17.Text = "Acomodación"
            '
            'Label15
            '
            Me.Label15.AutoSize = True
            Me.Label15.Location = New System.Drawing.Point(201, 314)
            Me.Label15.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label15.Name = "Label15"
            Me.Label15.Size = New System.Drawing.Size(36, 13)
            Me.Label15.TabIndex = 54
            Me.Label15.Text = "Salida"
            '
            'Label14
            '
            Me.Label14.AutoSize = True
            Me.Label14.Location = New System.Drawing.Point(116, 314)
            Me.Label14.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label14.Name = "Label14"
            Me.Label14.Size = New System.Drawing.Size(42, 13)
            Me.Label14.TabIndex = 53
            Me.Label14.Text = "Ingreso"
            '
            'dtpInitialdate
            '
            Me.dtpInitialdate.CustomFormat = "dd/MM/yyyy"
            Me.dtpInitialdate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpInitialdate.Location = New System.Drawing.Point(118, 335)
            Me.dtpInitialdate.Margin = New System.Windows.Forms.Padding(2)
            Me.dtpInitialdate.Name = "dtpInitialdate"
            Me.dtpInitialdate.Size = New System.Drawing.Size(78, 20)
            Me.dtpInitialdate.TabIndex = 20
            '
            'dtpFinalDate
            '
            Me.dtpFinalDate.CustomFormat = "dd/MM/yyyy"
            Me.dtpFinalDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpFinalDate.Location = New System.Drawing.Point(203, 335)
            Me.dtpFinalDate.Margin = New System.Windows.Forms.Padding(2)
            Me.dtpFinalDate.Name = "dtpFinalDate"
            Me.dtpFinalDate.Size = New System.Drawing.Size(84, 20)
            Me.dtpFinalDate.TabIndex = 21
            '
            'Label13
            '
            Me.Label13.AutoSize = True
            Me.Label13.Location = New System.Drawing.Point(116, 263)
            Me.Label13.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label13.Name = "Label13"
            Me.Label13.Size = New System.Drawing.Size(67, 13)
            Me.Label13.TabIndex = 50
            Me.Label13.Text = "Alimentación"
            '
            'txtFeeding
            '
            Me.txtFeeding.Location = New System.Drawing.Point(118, 283)
            Me.txtFeeding.Margin = New System.Windows.Forms.Padding(2)
            Me.txtFeeding.MaxLength = 50
            Me.txtFeeding.Name = "txtFeeding"
            Me.txtFeeding.Size = New System.Drawing.Size(170, 20)
            Me.txtFeeding.TabIndex = 17
            '
            'Label12
            '
            Me.Label12.AutoSize = True
            Me.Label12.Location = New System.Drawing.Point(64, 314)
            Me.Label12.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label12.Name = "Label12"
            Me.Label12.Size = New System.Drawing.Size(30, 13)
            Me.Label12.TabIndex = 48
            Me.Label12.Text = "Días"
            '
            'Label11
            '
            Me.Label11.AutoSize = True
            Me.Label11.Location = New System.Drawing.Point(8, 314)
            Me.Label11.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label11.Name = "Label11"
            Me.Label11.Size = New System.Drawing.Size(44, 13)
            Me.Label11.TabIndex = 47
            Me.Label11.Text = "Noches"
            '
            'nudDays
            '
            Me.nudDays.Location = New System.Drawing.Point(67, 335)
            Me.nudDays.Margin = New System.Windows.Forms.Padding(2)
            Me.nudDays.Name = "nudDays"
            Me.nudDays.Size = New System.Drawing.Size(44, 20)
            Me.nudDays.TabIndex = 21
            '
            'nudNights
            '
            Me.nudNights.Location = New System.Drawing.Point(9, 335)
            Me.nudNights.Margin = New System.Windows.Forms.Padding(2)
            Me.nudNights.Name = "nudNights"
            Me.nudNights.Size = New System.Drawing.Size(44, 20)
            Me.nudNights.TabIndex = 20
            '
            'Label10
            '
            Me.Label10.AutoSize = True
            Me.Label10.Location = New System.Drawing.Point(219, 184)
            Me.Label10.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label10.Name = "Label10"
            Me.Label10.Size = New System.Drawing.Size(64, 13)
            Me.Label10.TabIndex = 44
            Me.Label10.Text = "Localizador:"
            '
            'Label9
            '
            Me.Label9.AutoSize = True
            Me.Label9.Location = New System.Drawing.Point(7, 263)
            Me.Label9.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label9.Name = "Label9"
            Me.Label9.Size = New System.Drawing.Size(42, 13)
            Me.Label9.TabIndex = 42
            Me.Label9.Text = "Adultos"
            '
            'Label6
            '
            Me.Label6.AutoSize = True
            Me.Label6.Location = New System.Drawing.Point(64, 263)
            Me.Label6.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label6.Name = "Label6"
            Me.Label6.Size = New System.Drawing.Size(34, 13)
            Me.Label6.TabIndex = 41
            Me.Label6.Text = "Niños"
            '
            'txtObservations
            '
            Me.txtObservations.Location = New System.Drawing.Point(94, 412)
            Me.txtObservations.Margin = New System.Windows.Forms.Padding(2)
            Me.txtObservations.MaxLength = 800
            Me.txtObservations.Name = "txtObservations"
            Me.txtObservations.Size = New System.Drawing.Size(477, 20)
            Me.txtObservations.TabIndex = 23
            '
            'nudChildren
            '
            Me.nudChildren.Location = New System.Drawing.Point(67, 283)
            Me.nudChildren.Margin = New System.Windows.Forms.Padding(2)
            Me.nudChildren.Name = "nudChildren"
            Me.nudChildren.Size = New System.Drawing.Size(44, 20)
            Me.nudChildren.TabIndex = 18
            '
            'nudAdults
            '
            Me.nudAdults.Location = New System.Drawing.Point(9, 283)
            Me.nudAdults.Margin = New System.Windows.Forms.Padding(2)
            Me.nudAdults.Name = "nudAdults"
            Me.nudAdults.Size = New System.Drawing.Size(44, 20)
            Me.nudAdults.TabIndex = 16
            '
            'dtpReasonDate
            '
            Me.dtpReasonDate.CustomFormat = "dd/MM/yyyy"
            Me.dtpReasonDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpReasonDate.Location = New System.Drawing.Point(221, 204)
            Me.dtpReasonDate.Margin = New System.Windows.Forms.Padding(2)
            Me.dtpReasonDate.Name = "dtpReasonDate"
            Me.dtpReasonDate.Size = New System.Drawing.Size(80, 20)
            Me.dtpReasonDate.TabIndex = 12
            Me.dtpReasonDate.Visible = False
            '
            'lblPaxLastName
            '
            Me.lblPaxLastName.AutoSize = True
            Me.lblPaxLastName.Location = New System.Drawing.Point(7, 67)
            Me.lblPaxLastName.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lblPaxLastName.Name = "lblPaxLastName"
            Me.lblPaxLastName.Size = New System.Drawing.Size(49, 13)
            Me.lblPaxLastName.TabIndex = 35
            Me.lblPaxLastName.Text = "Apellidos"
            '
            'txtPaxLName
            '
            Me.txtPaxLName.Location = New System.Drawing.Point(9, 84)
            Me.txtPaxLName.Margin = New System.Windows.Forms.Padding(2)
            Me.txtPaxLName.Name = "txtPaxLName"
            Me.txtPaxLName.Size = New System.Drawing.Size(255, 20)
            Me.txtPaxLName.TabIndex = 7
            '
            'txtPaxFname
            '
            Me.txtPaxFname.Location = New System.Drawing.Point(284, 84)
            Me.txtPaxFname.Margin = New System.Windows.Forms.Padding(2)
            Me.txtPaxFname.Name = "txtPaxFname"
            Me.txtPaxFname.Size = New System.Drawing.Size(286, 20)
            Me.txtPaxFname.TabIndex = 8
            '
            'lblPaxName
            '
            Me.lblPaxName.AutoSize = True
            Me.lblPaxName.Location = New System.Drawing.Point(282, 67)
            Me.lblPaxName.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lblPaxName.Name = "lblPaxName"
            Me.lblPaxName.Size = New System.Drawing.Size(49, 13)
            Me.lblPaxName.TabIndex = 32
            Me.lblPaxName.Text = "Nombres"
            '
            'cboTaxes
            '
            Me.cboTaxes.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboTaxes.Location = New System.Drawing.Point(326, 205)
            Me.cboTaxes.Margin = New System.Windows.Forms.Padding(2)
            Me.cboTaxes.Name = "cboTaxes"
            Me.cboTaxes.Size = New System.Drawing.Size(245, 21)
            Me.cboTaxes.TabIndex = 16
            '
            'txtTaxValue
            '
            Me.txtTaxValue.Location = New System.Drawing.Point(360, 268)
            Me.txtTaxValue.Margin = New System.Windows.Forms.Padding(2)
            Me.txtTaxValue.Name = "txtTaxValue"
            Me.txtTaxValue.Size = New System.Drawing.Size(73, 20)
            Me.txtTaxValue.TabIndex = 17
            Me.txtTaxValue.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'cmdAddTax
            '
            Me.cmdAddTax.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.cmdAddTax.Location = New System.Drawing.Point(441, 267)
            Me.cmdAddTax.Margin = New System.Windows.Forms.Padding(2)
            Me.cmdAddTax.Name = "cmdAddTax"
            Me.cmdAddTax.Size = New System.Drawing.Size(57, 20)
            Me.cmdAddTax.TabIndex = 18
            Me.cmdAddTax.Text = "Agregar"
            Me.cmdAddTax.UseVisualStyleBackColor = False
            '
            'cmdremoveTax
            '
            Me.cmdremoveTax.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.cmdremoveTax.Location = New System.Drawing.Point(503, 267)
            Me.cmdremoveTax.Margin = New System.Windows.Forms.Padding(2)
            Me.cmdremoveTax.Name = "cmdremoveTax"
            Me.cmdremoveTax.Size = New System.Drawing.Size(66, 20)
            Me.cmdremoveTax.TabIndex = 19
            Me.cmdremoveTax.Text = "Eliminar"
            Me.cmdremoveTax.UseVisualStyleBackColor = False
            '
            'Label7
            '
            Me.Label7.AutoSize = True
            Me.Label7.Location = New System.Drawing.Point(323, 184)
            Me.Label7.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label7.Name = "Label7"
            Me.Label7.Size = New System.Drawing.Size(50, 13)
            Me.Label7.TabIndex = 32
            Me.Label7.Text = "Impuesto"
            '
            'Label8
            '
            Me.Label8.AutoSize = True
            Me.Label8.Location = New System.Drawing.Point(323, 268)
            Me.Label8.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label8.Name = "Label8"
            Me.Label8.Size = New System.Drawing.Size(31, 13)
            Me.Label8.TabIndex = 33
            Me.Label8.Text = "Valor"
            '
            'Label5
            '
            Me.Label5.AutoSize = True
            Me.Label5.Location = New System.Drawing.Point(8, 415)
            Me.Label5.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label5.Name = "Label5"
            Me.Label5.Size = New System.Drawing.Size(78, 13)
            Me.Label5.TabIndex = 40
            Me.Label5.Text = "Observaciones"
            '
            'gbPayments
            '
            Me.gbPayments.Controls.Add(Me.cmdCancel)
            Me.gbPayments.Controls.Add(Me.cmdOk)
            Me.gbPayments.Controls.Add(Me.ComboBoxPayMode)
            Me.gbPayments.Controls.Add(Me.UscLabel2)
            Me.gbPayments.Controls.Add(Me.cmdNewCCard)
            Me.gbPayments.Controls.Add(Me.grdPayment)
            Me.gbPayments.Controls.Add(Me.Label3)
            Me.gbPayments.Controls.Add(Me.txtAuthorization)
            Me.gbPayments.Controls.Add(Me.lblVoucher)
            Me.gbPayments.Controls.Add(Me.txtVoucher)
            Me.gbPayments.Controls.Add(Me.txtCardType)
            Me.gbPayments.Controls.Add(Me.lblCards)
            Me.gbPayments.Controls.Add(Me.cmdAddPayment)
            Me.gbPayments.Controls.Add(Me.lblValue)
            Me.gbPayments.Controls.Add(Me.cboCards)
            Me.gbPayments.Controls.Add(Me.txtPaymentValue)
            Me.gbPayments.Controls.Add(Me.lblPayment)
            Me.gbPayments.Controls.Add(Me.cboPaymentMethod)
            Me.gbPayments.Location = New System.Drawing.Point(9, 527)
            Me.gbPayments.Margin = New System.Windows.Forms.Padding(2)
            Me.gbPayments.Name = "gbPayments"
            Me.gbPayments.Padding = New System.Windows.Forms.Padding(2)
            Me.gbPayments.Size = New System.Drawing.Size(581, 181)
            Me.gbPayments.TabIndex = 24
            Me.gbPayments.TabStop = False
            Me.gbPayments.Text = "Pagos"
            '
            'cmdCancel
            '
            Me.cmdCancel.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.cmdCancel.Location = New System.Drawing.Point(512, 151)
            Me.cmdCancel.Margin = New System.Windows.Forms.Padding(2)
            Me.cmdCancel.Name = "cmdCancel"
            Me.cmdCancel.Size = New System.Drawing.Size(58, 20)
            Me.cmdCancel.TabIndex = 33
            Me.cmdCancel.Text = "Cancelar"
            Me.cmdCancel.UseVisualStyleBackColor = False
            '
            'cmdOk
            '
            Me.cmdOk.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.cmdOk.Location = New System.Drawing.Point(450, 151)
            Me.cmdOk.Margin = New System.Windows.Forms.Padding(2)
            Me.cmdOk.Name = "cmdOk"
            Me.cmdOk.Size = New System.Drawing.Size(58, 20)
            Me.cmdOk.TabIndex = 32
            Me.cmdOk.Text = "Aceptar"
            Me.cmdOk.UseVisualStyleBackColor = False
            '
            'ComboBoxPayMode
            '
            Me.ComboBoxPayMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.ComboBoxPayMode.Location = New System.Drawing.Point(4, 146)
            Me.ComboBoxPayMode.Margin = New System.Windows.Forms.Padding(2)
            Me.ComboBoxPayMode.Name = "ComboBoxPayMode"
            Me.ComboBoxPayMode.Size = New System.Drawing.Size(131, 21)
            Me.ComboBoxPayMode.TabIndex = 51
            Me.ComboBoxPayMode.Visible = False
            '
            'UscLabel2
            '
            Me.UscLabel2.AutoSize = True
            Me.UscLabel2.Location = New System.Drawing.Point(1, 131)
            Me.UscLabel2.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.UscLabel2.Name = "UscLabel2"
            Me.UscLabel2.Size = New System.Drawing.Size(79, 13)
            Me.UscLabel2.TabIndex = 50
            Me.UscLabel2.Text = "Medio de Pago"
            Me.UscLabel2.Visible = False
            '
            'cmdNewCCard
            '
            Me.cmdNewCCard.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.cmdNewCCard.ImageIndex = 4
            Me.cmdNewCCard.ImageList = Me.imgListToolBar
            Me.cmdNewCCard.Location = New System.Drawing.Point(140, 105)
            Me.cmdNewCCard.Margin = New System.Windows.Forms.Padding(2)
            Me.cmdNewCCard.Name = "cmdNewCCard"
            Me.cmdNewCCard.Size = New System.Drawing.Size(19, 20)
            Me.cmdNewCCard.TabIndex = 34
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
            'grdPayment
            '
            Me.grdPayment.CaptionVisible = False
            Me.grdPayment.DataMember = ""
            Me.grdPayment.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.grdPayment.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdPayment.Location = New System.Drawing.Point(310, 21)
            Me.grdPayment.Margin = New System.Windows.Forms.Padding(2)
            Me.grdPayment.Name = "grdPayment"
            Me.grdPayment.RowHeaderWidth = 10
            Me.grdPayment.Size = New System.Drawing.Size(262, 126)
            Me.grdPayment.TabIndex = 27
            Me.grdPayment.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
            Me.grdPayment.TabStop = False
            '
            'DataGridTableStyle1
            '
            Me.DataGridTableStyle1.DataGrid = Me.grdPayment
            Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.dgtcPaymentMethod, Me.dgtcValue, Me.dgtcCreditCardNumber, Me.dgtcVoucher})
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
            Me.dgtcValue.Width = 70
            '
            'dgtcCreditCardNumber
            '
            Me.dgtcCreditCardNumber.Format = ""
            Me.dgtcCreditCardNumber.FormatInfo = Nothing
            Me.dgtcCreditCardNumber.HeaderText = "Documento"
            Me.dgtcCreditCardNumber.NullText = ""
            Me.dgtcCreditCardNumber.Width = 120
            '
            'dgtcVoucher
            '
            Me.dgtcVoucher.Format = ""
            Me.dgtcVoucher.FormatInfo = Nothing
            Me.dgtcVoucher.HeaderText = "Confirmacion"
            Me.dgtcVoucher.NullText = ""
            Me.dgtcVoucher.Width = 70
            '
            'Label3
            '
            Me.Label3.AutoSize = True
            Me.Label3.Location = New System.Drawing.Point(229, 80)
            Me.Label3.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label3.Name = "Label3"
            Me.Label3.Size = New System.Drawing.Size(65, 13)
            Me.Label3.TabIndex = 13
            Me.Label3.Text = "Autorización"
            '
            'txtAuthorization
            '
            Me.txtAuthorization.Enabled = False
            Me.txtAuthorization.Location = New System.Drawing.Point(228, 106)
            Me.txtAuthorization.Margin = New System.Windows.Forms.Padding(2)
            Me.txtAuthorization.Name = "txtAuthorization"
            Me.txtAuthorization.Size = New System.Drawing.Size(63, 20)
            Me.txtAuthorization.TabIndex = 31
            '
            'lblVoucher
            '
            Me.lblVoucher.AutoSize = True
            Me.lblVoucher.Location = New System.Drawing.Point(168, 80)
            Me.lblVoucher.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lblVoucher.Name = "lblVoucher"
            Me.lblVoucher.Size = New System.Drawing.Size(47, 13)
            Me.lblVoucher.TabIndex = 10
            Me.lblVoucher.Text = "Voucher"
            '
            'txtVoucher
            '
            Me.txtVoucher.Enabled = False
            Me.txtVoucher.Location = New System.Drawing.Point(165, 106)
            Me.txtVoucher.Margin = New System.Windows.Forms.Padding(2)
            Me.txtVoucher.Name = "txtVoucher"
            Me.txtVoucher.Size = New System.Drawing.Size(60, 20)
            Me.txtVoucher.TabIndex = 30
            '
            'txtCardType
            '
            Me.txtCardType.Enabled = False
            Me.txtCardType.Location = New System.Drawing.Point(4, 106)
            Me.txtCardType.Margin = New System.Windows.Forms.Padding(2)
            Me.txtCardType.Name = "txtCardType"
            Me.txtCardType.Size = New System.Drawing.Size(123, 20)
            Me.txtCardType.TabIndex = 28
            '
            'lblCards
            '
            Me.lblCards.AutoSize = True
            Me.lblCards.Location = New System.Drawing.Point(4, 62)
            Me.lblCards.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lblCards.Name = "lblCards"
            Me.lblCards.Size = New System.Drawing.Size(40, 13)
            Me.lblCards.TabIndex = 7
            Me.lblCards.Text = "Tarjeta"
            '
            'cmdAddPayment
            '
            Me.cmdAddPayment.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.cmdAddPayment.Location = New System.Drawing.Point(228, 39)
            Me.cmdAddPayment.Margin = New System.Windows.Forms.Padding(2)
            Me.cmdAddPayment.Name = "cmdAddPayment"
            Me.cmdAddPayment.Size = New System.Drawing.Size(72, 20)
            Me.cmdAddPayment.TabIndex = 26
            Me.cmdAddPayment.Text = "Agregar"
            Me.cmdAddPayment.UseVisualStyleBackColor = False
            '
            'lblValue
            '
            Me.lblValue.AutoSize = True
            Me.lblValue.Location = New System.Drawing.Point(138, 20)
            Me.lblValue.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lblValue.Name = "lblValue"
            Me.lblValue.Size = New System.Drawing.Size(31, 13)
            Me.lblValue.TabIndex = 5
            Me.lblValue.Text = "Valor"
            '
            'cboCards
            '
            Me.cboCards.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboCards.Enabled = False
            Me.cboCards.Location = New System.Drawing.Point(4, 77)
            Me.cboCards.Margin = New System.Windows.Forms.Padding(2)
            Me.cboCards.Name = "cboCards"
            Me.cboCards.Size = New System.Drawing.Size(123, 21)
            Me.cboCards.TabIndex = 29
            '
            'txtPaymentValue
            '
            Me.txtPaymentValue.Location = New System.Drawing.Point(140, 39)
            Me.txtPaymentValue.Margin = New System.Windows.Forms.Padding(2)
            Me.txtPaymentValue.Name = "txtPaymentValue"
            Me.txtPaymentValue.Size = New System.Drawing.Size(80, 20)
            Me.txtPaymentValue.TabIndex = 25
            '
            'lblPayment
            '
            Me.lblPayment.AutoSize = True
            Me.lblPayment.Location = New System.Drawing.Point(2, 20)
            Me.lblPayment.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lblPayment.Name = "lblPayment"
            Me.lblPayment.Size = New System.Drawing.Size(79, 13)
            Me.lblPayment.TabIndex = 2
            Me.lblPayment.Text = "Forma de Pago"
            '
            'cboPaymentMethod
            '
            Me.cboPaymentMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboPaymentMethod.Location = New System.Drawing.Point(4, 39)
            Me.cboPaymentMethod.Margin = New System.Windows.Forms.Padding(2)
            Me.cboPaymentMethod.Name = "cboPaymentMethod"
            Me.cboPaymentMethod.Size = New System.Drawing.Size(130, 21)
            Me.cboPaymentMethod.TabIndex = 24
            '
            'frmterrestrialPortion
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.ClientSize = New System.Drawing.Size(599, 711)
            Me.Controls.Add(Me.GroupBox2)
            Me.Controls.Add(Me.GroupBox1)
            Me.Controls.Add(Me.gbPayments)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.Margin = New System.Windows.Forms.Padding(2)
            Me.Name = "frmterrestrialPortion"
            Me.Text = "Porción Terrestre"
            CType(Me.grdTaxes, System.ComponentModel.ISupportInitialize).EndInit()
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            Me.GroupBox2.ResumeLayout(False)
            Me.GroupBox2.PerformLayout()
            Me.grpIndividual.ResumeLayout(False)
            Me.grpIndividual.PerformLayout()
            CType(Me.nudDays, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.nudNights, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.nudChildren, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.nudAdults, System.ComponentModel.ISupportInitialize).EndInit()
            Me.gbPayments.ResumeLayout(False)
            Me.gbPayments.PerformLayout()
            CType(Me.grdPayment, System.ComponentModel.ISupportInitialize).EndInit()
            Me.ResumeLayout(False)

        End Sub

#End Region

        Public Property CoinIataCode() As String
            Get
                Return strCoinIataCode
            End Get
            Set(ByVal Value As String)
                strCoinIataCode = Value
            End Set
        End Property

        Public Property TRMValue() As String
            Get
                Return Me.TRM
            End Get
            Set(ByVal Value As String)
                Me.TRM = Value
            End Set
        End Property

        Public Property PlanIndAdulto() As Integer
            Get
                Return intLiqvrAdulto
            End Get
            Set(ByVal Value As Integer)
                intLiqvrAdulto = Value
            End Set
        End Property

        Public Property PlanIndChild() As Integer
            Get
                Return intLiqvrChild
            End Get
            Set(ByVal Value As Integer)
                intLiqvrChild = Value
            End Set
        End Property

        Public Property ValorLiquidado() As Integer
            Get
                Return intLiqvrtotal
            End Get
            Set(ByVal Value As Integer)
                intLiqvrtotal = Value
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
        Public Property ProductTypeId() As Integer
            Get
                Return mintProductTypeId
            End Get
            Set(ByVal Value As Integer)
                mintProductTypeId = Value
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

        Private Function LoadCustomerCbo(ByVal bReasonCode As Boolean, ByVal bCCenter As Boolean, ByVal bEmployeeId As Boolean)
            Dim objDb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
            Dim dsCExtendedProperties As DataSet
            'Dim intTables As Integer
            oParams = New Collection
            objDb.UDLFile = System.Environment.SystemDirectory & "/databasesConnections/" & gstrBackOfficeUDLName
            objDb.SPName = "sp_list_Cust_ExtendedProperties"
            objDb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

            cboReasonCode.Enabled = bReasonCode
            txtReferenceValue.Enabled = bReasonCode
            cboCostCenter.Enabled = bCCenter
            cboEmployeeId.Enabled = bEmployeeId

            AddParameter("@bReasonCode", bReasonCode, DbType.Boolean)
            AddParameter("@bCCenter", bCCenter, DbType.Boolean)
            AddParameter("@bEmployeeId", bEmployeeId, DbType.Boolean)
            AddParameter("@CUSTOMERID", Me.CustomerId, DbType.Int64)

            If objDb.ExecuteSP(oParams) Then
                dsCExtendedProperties = objDb.Dataset
                objDb = Nothing
                If bCCenter Then
                    RemoveHandler cboCostCenter.SelectedIndexChanged, AddressOf cboCostCenter_SelectedIndexChanged
                    'If dsCExtendedProperties.Tables.Count > 0 Then
                    cboCostCenter.DataSource = dsCExtendedProperties.Tables(0)
                    cboCostCenter.ValueMember = "ID"
                    cboCostCenter.DisplayMember = "CCName"
                    cboCostCenter.Refresh()
                    'intTables += 1
                    'End If
                    AddHandler cboCostCenter.SelectedIndexChanged, AddressOf cboCostCenter_SelectedIndexChanged
                End If
                If bEmployeeId Then
                    RemoveHandler cboEmployeeId.SelectedIndexChanged, AddressOf cboEmployeeId_SelectedIndexChanged
                    'If dsCExtendedProperties.Tables.Count > intTables Then
                    cboEmployeeId.DataSource = dsCExtendedProperties.Tables(1)
                    cboEmployeeId.DisplayMember = "EmpId"
                    cboEmployeeId.ValueMember = "ID"
                    cboEmployeeId.Refresh()
                    'intTables += 1
                    'End If
                    AddHandler cboEmployeeId.SelectedIndexChanged, AddressOf cboEmployeeId_SelectedIndexChanged
                End If
                If bReasonCode Then
                    RemoveHandler cboReasonCode.SelectedIndexChanged, AddressOf cboReasonCode_SelectedIndexChanged
                    'If dsCExtendedProperties.Tables.Count > intTables Then
                    cboReasonCode.DataSource = dsCExtendedProperties.Tables(2)
                    cboReasonCode.DisplayMember = "Description"
                    cboReasonCode.ValueMember = "ID"
                    cboReasonCode.Refresh()
                    'End If
                    AddHandler cboReasonCode.SelectedIndexChanged, AddressOf cboReasonCode_SelectedIndexChanged
                End If
            End If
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

        Private Sub LoadProducts()
            RemoveHandler cboProducts.SelectedIndexChanged, AddressOf cboProducts_SelectedIndexChanged
            Dim dv As New DataView(mdsProduct.Tables(PRODUCTS), "productTypeId=" & mintProductTypeId, "", DataViewRowState.CurrentRows)
            cboProducts.DataSource = dv
            cboProducts.DisplayMember = "Description"
            cboProducts.ValueMember = "ID"
            AddHandler cboProducts.SelectedIndexChanged, AddressOf cboProducts_SelectedIndexChanged
            Call RefreshSuppliers()
        End Sub

        Private Sub LoadTportionProduct(sender As Object, e As System.EventArgs)
            PopulateTicket()
            PopulateFileDetail()
            populateThirdPartyPlan()
            'Call cboProducts_SelectedIndexChanged(sender, e)
            If ReadOnlyItem Then
                lockcontrols()
            End If
        End Sub

        Private Function lockcontrols()
            cboCards.Enabled = False
            GroupBox1.Enabled = False
            cboPaymentMethod.Enabled = False
            gbPayments.Enabled = False
            cboSupplier.Enabled = False
            cboProducts.Enabled = False
            txtFare.ReadOnly = True
            txtTotal.ReadOnly = True
            txtPaymentValue.ReadOnly = True
            txtPaxFname.ReadOnly = True
            txtPaxLName.ReadOnly = True
            GroupBox2.Enabled = False
            cmdOk.Enabled = False
            cboCodigoComission.Enabled = False
            ComboPriceRef.Enabled = False
            txtReferenceFareDIAN.Enabled = False
        End Function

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
            MyBase.IntegraForm_Load(sender, e)
            loading = True
            If Not api.ExistTag("alkosto", "1") Then
                ComboPriceRef.Enabled = False
            Else
                ComboPriceRef.Enabled = True
            End If
            LoadCustomerCbo(bLoadReasonCode, bLoadCCenter, bLoadEmployeeId)
            LoadSuppliers()
            LoadProducts()
            LoadPayModes()
            If Me.FromFile Then
                Me.cboSupplier.Enabled = False
                Me.cboProducts.Enabled = False
                Me.txtSerie.Enabled = False
                Me.txtTktNumber.Enabled = False
            End If


            'If Not ReadOnlyItem Then
            LoadCboPaymentMethods()
            'End If
            ' Se extrae del IF porque dentro de la lógica, se exige cargar el combo de taxes independiente si es nuevo item o es le llamado
            ' para mostrar items de una factura cerrada 2013Oct07 :  "LoadTaxesAndAirports()"
            LoadTaxesAndAirports()
            loading = False
            LoadPriceRef()
            PopulatePayments(0)
            POPULATETAXES()
            AssignExtendedProp()
            ValidateComissionCode()
            'Se agrega validacion moneda para titulo del label de la tarifa extranjera
            If Me.CoinIataCode = "COP" Then
                Me.Label18.Text = "Moneda Extranjera"
            Else
                Me.Label18.Text = "Moneda Local"
            End If

            If Not Me.NewItem Then
                LoadTportionProduct(sender, e)
                'Call RefreshSuppliers()
                Call RefreshTaxes()
            Else
                Call cboProducts_SelectedIndexChanged(sender, e)
            End If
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
            '    ComboBoxPayMode.Visible = False
            '    UscLabel2.Visible = False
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
        Private Function LoadTaxesAndAirports()
            Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
            odb.UDLFile = System.Environment.SystemDirectory & "/databasesconnections/" & gstrBackOfficeUDLName
            odb.SPName = "SP_LIST_TAXESANDAIRPORTS"
            odb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            oParams = New Collection
            AddParameter("@intTypeID", 0, DbType.Int64)
            AddParameter("@strName ", "", DbType.String)
            If odb.ExecuteSP(oParams) Then
                dsTaxesAndAirports = odb.Dataset
                cboTaxes.DataSource = dsTaxesAndAirports.Tables(0)
                cboTaxes.DisplayMember = "Name"
                cboTaxes.ValueMember = "AmadeusCode"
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

            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.SPName = "sp_ListSuppliersFromProductT"

            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            objParameters = New Collection
            AddParameteron("@intProductId", DbType.Int32, -1, ParameterDirection.Input)
            AddParameteron("@intTravelAgencyBranchID", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)

            If objDatabase.ExecuteSP(objParameters) Then

                'Dim dssupplierson As DataSet
                dssupplierson = objDatabase.Dataset

                cboServiceSupplier.DataSource = dssupplierson.Tables(0)
                cboServiceSupplier.DisplayMember = "Name"
                cboServiceSupplier.ValueMember = "SupplierID"

            Else

                MsgBox("Error  " &
                        objDatabase.ErrorNumber.ToString &
                        objDatabase.ErrorDescription)

            End If
        End Function

        Private Function AddParameteron(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
            Dim oParam = New SqlClient.SqlParameter

            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)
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

        Private Function POPULATETAXES()
            Dim dv As DataView
            dv = New DataView(dsFile.Tables("FileTaxes"), "Element=" & mIntActualElement, "", DataViewRowState.CurrentRows)
            grdTaxes.DataSource = dv
            With grdTaxes.TableStyles(0)
                .MappingName = dv.Table.TableName
                .GridColumnStyles(0).MappingName = "TaxDesc"
                .GridColumnStyles(1).MappingName = "Value"
            End With
        End Function

        Private Function PopulateTicket()
            Dim dv As DataView
            Dim drTicket() As DataRow


            drTicket = dsFile.Tables("Ticket").Select("Element=" & mIntActualElement)
            txtSerie.Text = drTicket(0).Item("SerieNumber")
            txtTktNumber.Text = drTicket(0).Item("TicketNumber")

            RemoveHandler Me.chkRevisados.CheckedChanged, AddressOf chkRevisados_CheckedChanged
            Me.chkRevisados.Checked = drTicket(0).Item("IsChecked")
            AddHandler Me.chkRevisados.CheckedChanged, AddressOf chkRevisados_CheckedChanged
        End Function

        Private Function populateThirdPartyPlan()
            Dim dv As DataView
            Dim drPlan() As DataRow

            drPlan = dsFile.Tables("ThirdPartyPlans").Select("Element=" & mIntActualElement)

            nudAdults.Value = drPlan(0).Item("AdultsNumber")
            nudChildren.Value = drPlan(0).Item("ChildrenNumber")
            txtObservations.Text = drPlan(0).Item("Observations")
            txtLocalizador.Text = drPlan(0).Item("Localizador")
            txtacomadation.Text = drPlan(0).Item("Accomodation")
            Try
                txtPAsajerosAdicionales.Text = drPlan(0).Item("AditionalPax")
            Catch

            End Try

            txtFeeding.Text = IIf(Not IsDBNull(drPlan(0).Item("Feeding")), drPlan(0).Item("Feeding"), "")
            nudNights.Value = drPlan(0).Item("Nights")
            nudDays.Value = drPlan(0).Item("Days")
            dtpInitialdate.Value = IIf(Not IsDBNull(drPlan(0).Item("InitialDate")), drPlan(0).Item("InitialDate"), "01/01/1900")
            dtpFinalDate.Value = IIf(Not IsDBNull(drPlan(0).Item("FinalDate")), drPlan(0).Item("FinalDate"), "01/01/1900")
            cboServiceSupplier.SelectedValue = drPlan(0).Item("ServiceSupplier")
            intId = drPlan(0).Item("ServiceSupplier")
            cboServiceSupplier.SelectedValue = drPlan(0).Item("ServiceSupplier")

        End Function

        Private Function PopulateFileDetail()

            Dim dv As DataView
            Dim drFileDetail() As DataRow
            Dim sender As Object
            Dim e As Object

            Dim Fare As Decimal

            drFileDetail = dsFile.Tables("Filedetails").Select("Element=" & mIntActualElement)
            txtFare.Text = drFileDetail(0).Item("Fare")

            txtFare.Text = Format(Val(txtFare.Text), "###,###,###.00")

            txtTotal.Text = drFileDetail(0).Item("FareWithTaxes")
            txtTotal.Text = Format(Val(txtTotal.Text), "###,###,###.00")


            txtPaxFname.Text = drFileDetail(0).Item("PaxFirstName")



            If Not IsDBNull(drFileDetail(0).Item("TipoIDentPax")) Then
                cboTipoIdentificacion.Text = drFileDetail(0).Item("TipoIDentPax")
            End If
            If Not IsDBNull(drFileDetail(0).Item("NumIdentPAX")) Then
                txtIdentificacion.Text = drFileDetail(0).Item("NumIdentPAX")
            End If



            txtPaxLName.Text = drFileDetail(0).Item("PaxLastName")
            txtForeignFare.Text = drFileDetail(0).Item("ForeignFare")
            txtForeignFare.Text = Format(Val(txtForeignFare.Text), "###,###,###.00")
            ''txtForeignFare.Text = Me.txtFare.Tag
            Fare = txtFare.Text
            If Not IsDBNull(drFileDetail(0).Item("ModesPayment")) Then
                ComboBoxPayMode.SelectedValue = drFileDetail(0).Item("ModesPayment")
            Else
                ComboBoxPayMode.SelectedValue = 0
            End If

            Try
                cboSupplier.SelectedValue = drFileDetail(0).Item("SupplierId")
                RemoveHandler cboProducts.SelectedIndexChanged, AddressOf cboProducts_SelectedIndexChanged
                cboProducts.SelectedValue = drFileDetail(0).Item("ProductID")
                Call RefreshSuppliers()
                cboSupplier.SelectedValue = drFileDetail(0).Item("SupplierId")

                AddHandler cboProducts.SelectedIndexChanged, AddressOf cboProducts_SelectedIndexChanged

            Catch ex As Exception

            End Try
            If Me.MostrarCampoComision Then
                If Not IsDBNull(drFileDetail(0).Item("CommisionCodeId")) Then
                    If drFileDetail(0).Item("CommisionCodeId") <> 0 Then
                        Me.cboCodigoComission.SelectedValue = drFileDetail(0).Item("CommisionCodeId")
                    End If
                End If
            End If
            If Not IsDBNull(drFileDetail(0).Item("PriceRefID")) Then
                ComboPriceRef.SelectedValue = drFileDetail(0).Item("PriceRefID")
            Else
                ComboPriceRef.SelectedValue = 0
            End If
            If txtReferenceValue.Enabled Then
                If Not IsDBNull(drFileDetail(0).Item("ReferenceValue")) Then txtReferenceValue.Text = drFileDetail(0).Item("ReferenceValue")
                If Not IsDBNull(drFileDetail(0).Item("ReferenceDate")) Then dtpReasonDate.Value = drFileDetail(0).Item("ReferenceDate")
            End If

            If cboReasonCode.Enabled Then
                cboReasonCode.SelectedValue = drFileDetail(0).Item("CReasonCodeId")
            End If
            If cboEmployeeId.Enabled Then
                cboEmployeeId.SelectedValue = drFileDetail(0).Item("CEmyId")
            End If
            If cboCostCenter.Enabled Then
                cboCostCenter.SelectedValue = drFileDetail(0).Item("CCostCenterId")
            End If

        End Function

        Private Sub cboReasonCode_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboReasonCode.SelectedIndexChanged
            If Not ReadOnlyItem Then
                dsFile.Tables("Filedetails").Rows(Me.ActualRow).Item("CReasonCodeId") = cboReasonCode.SelectedValue
                dsFile.Tables("Filedetails").Rows(Me.ActualRow).Item("ReasonCodeDesc") = cboReasonCode.Text
            End If
        End Sub

        Private Sub cboCostCenter_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboCostCenter.SelectedIndexChanged
            If Not ReadOnlyItem Then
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

        Private Sub AssignExtendedProp()

            If Me.ReasonCode Then
                If cboReasonCode.SelectedValue Is Nothing Then
                    'Se agrega validación de consulta del item 
                    If Not ReadOnlyItem Then
                        dsFile.Tables("Filedetails").Rows(Me.ActualRow).Item("CReasonCodeId") = 0
                        dsFile.Tables("Filedetails").Rows(Me.ActualRow).Item("ReasonCodeDesc") = "-"
                    End If
                Else
                    If IsDBNull(dsFile.Tables("Filedetails").Rows(Me.ActualRow).Item("CReasonCodeId")) Then
                        If Not ReadOnlyItem Then
                            dsFile.Tables("Filedetails").Rows(Me.ActualRow).Item("CReasonCodeId") = cboReasonCode.SelectedValue
                            dsFile.Tables("Filedetails").Rows(Me.ActualRow).Item("ReasonCodeDesc") = cboReasonCode.Text
                        End If
                    Else
                        If dsFile.Tables("Filedetails").Rows(Me.ActualRow).Item("CReasonCodeId") = 0 Then
                            If Not ReadOnlyItem Then
                                dsFile.Tables("Filedetails").Rows(Me.ActualRow).Item("CReasonCodeId") = cboReasonCode.SelectedValue
                                dsFile.Tables("Filedetails").Rows(Me.ActualRow).Item("ReasonCodeDesc") = cboReasonCode.Text
                            End If
                        Else
                            Try
                                Me.cboReasonCode.SelectedValue = dsFile.Tables("Filedetails").Rows(Me.ActualRow).Item("CReasonCodeId")
                            Catch
                                MessageBox.Show("Razón no cargada", "", MessageBoxButtons.OK, MessageBoxIcon.Error)
                            End Try
                        End If

                    End If
                End If

            End If



            If Me.CostCenter Then
                If cboCostCenter.SelectedValue Is Nothing Then
                    'Se agrega validación de consulta del item 
                    If Not ReadOnlyItem Then
                        dsFile.Tables("Filedetails").Rows(Me.ActualRow).Item("CCostCenterId") = 0
                        dsFile.Tables("Filedetails").Rows(Me.ActualRow).Item("CostCenterDesc") = "-"
                    End If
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

            End If


            If Me.EmployeeId Then
                If cboEmployeeId.SelectedValue Is Nothing Then
                    'Se agrega validación de consulta del item 
                    If Not ReadOnlyItem Then
                        dsFile.Tables("Filedetails").Rows(Me.ActualRow).Item("CEmyId") = 0
                        dsFile.Tables("Filedetails").Rows(Me.ActualRow).Item("EmployeeIdDesc") = "-"
                    End If
                Else
                    If IsDBNull(dsFile.Tables("Filedetails").Rows(Me.ActualRow).Item("CEmyId")) Then
                        If Not ReadOnlyItem Then
                            dsFile.Tables("Filedetails").Rows(Me.ActualRow).Item("CEmyId") = cboEmployeeId.SelectedValue
                            dsFile.Tables("Filedetails").Rows(Me.ActualRow).Item("EmployeeIdDesc") = cboEmployeeId.Text
                        End If
                    Else
                        If dsFile.Tables("Filedetails").Rows(Me.ActualRow).Item("CEmyId") = 0 Then
                            If Not ReadOnlyItem Then
                                dsFile.Tables("Filedetails").Rows(Me.ActualRow).Item("CEmyId") = cboEmployeeId.SelectedValue
                                dsFile.Tables("Filedetails").Rows(Me.ActualRow).Item("EmployeeIdDesc") = cboEmployeeId.Text
                            End If
                        Else
                            Try
                                Me.cboEmployeeId.SelectedValue = dsFile.Tables("Filedetails").Rows(Me.ActualRow).Item("CEmyId")
                            Catch ex As Exception
                                MessageBox.Show("Empleado no cargado, "", MessageBoxButtons.OK, MessageBoxIcon.Error")
                            End Try
                        End If

                    End If
                End If
            End If
        End Sub

        Private Sub cboProducts_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboProducts.SelectedIndexChanged
            Call RefreshSuppliers()
            'If intId <> 0 Then
            '    cboSupplier.SelectedValue = intId
            'End If
            Call RefreshTaxes()
        End Sub

        Private Function RefreshSuppliers()

            If Not cboProducts.SelectedValue Is Nothing Then
                Dim dv As New DataView(dssuppliers.Tables(0), "ProductId=" & cboProducts.SelectedValue, "", DataViewRowState.CurrentRows)

                RemoveHandler cboSupplier.SelectedIndexChanged, AddressOf cboSupplier_SelectedIndexChanged

                cboSupplier.DataSource = dv
                cboSupplier.DisplayMember = "Name"
                cboSupplier.ValueMember = "SupplierID"

                AddHandler cboSupplier.SelectedIndexChanged, AddressOf cboSupplier_SelectedIndexChanged

                If intId <> 0 Then
                    cboSupplier.SelectedValue = intId
                End If

                Dim oo As Object
                Dim ii As System.EventArgs
                cboSupplier_SelectedIndexChanged(oo, ii)

            End If
        End Function

        Dim dvTax As DataView
        Private PushCancelButton As Boolean

        Private Function RefreshTaxes()
            Dim drRows() As DataRow
            loading = True
            dvTax = New DataView
            ' Se agrega la restricción  And Not IsNothing(dsTaxesAndAirports) para validar que el dataset tenga datos cargados
            ' 2013Oct07 para resolver BUG. Esto ocurre cuando se selecciona el detalle de una factura de porción terrestre cerrada
            If Not cboProducts.SelectedValue Is Nothing And Not IsNothing(dsTaxesAndAirports) Then
                drRows = mdsProduct.Tables(SUBPRODUCTS).Select("ProductID=" & cboProducts.SelectedValue)

                If drRows.GetLength(0) > 0 Then
                    dvTax = New DataView(dsTaxesAndAirports.Tables(0), "Subproductid=" & drRows(0).Item("Id"), "", DataViewRowState.CurrentRows)
                    cboTaxes.DataSource = dvTax
                    cboTaxes.ValueMember = "AmadeusCode"
                    cboTaxes.DisplayMember = "Name"
                End If
            End If
            loading = False
        End Function

        Private Function RefreshPaymentCards()

            Const CREDITCARD As Integer = 1
            If cboPaymentMethod.SelectedValue = CREDITCARD And cboPaymentMethod.Focused Then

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
            Dim Voucher As String
            Dim CardId As Integer

            If Trim(txtPaymentValue.Text) = "" Or Not IsNumeric(txtPaymentValue.Text) Then
                MessageBox.Show("Valor de Pago no Valido", "Pagos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If
            If cboPaymentMethod.SelectedValue = 1 Then 'Tarjeta
                If Trim(txtVoucher.Text) = "" Then
                    MessageBox.Show("Valor de Pago no Valido", "Pagos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If
                If Trim(Me.cboCards.Text) = "" Then
                    MessageBox.Show("Por favor seleccione el número de tarjeta de crédito", "Pagos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If
                Voucher = txtVoucher.Text
                CardId = cboCards.SelectedValue
            End If
            dr = dsFile.Tables("Payments").NewRow


            If dsFile.Tables("Payments").Rows.Count > 0 Then

                Dim intCuantos As Integer
                intCuantos = dsFile.Tables("Payments").Rows.Count - 1
                If dsFile.Tables("Payments").Rows(intCuantos).RowState <> DataRowState.Deleted Then
                    dr.Item("Id") = dsFile.Tables("Payments").Rows(intCuantos).Item("Id") + 1
                Else
                    dr.Item("Id") = dsFile.Tables("Payments").Rows(intCuantos).Item("Id", DataRowVersion.Original) + 1
                End If
                'dr.Item("Id") = dsFile.Tables("Payments").Rows(dsFile.Tables("Payments").Rows.Count - 1).Item("Id") + 1
            Else
                dr.Item("Id") = 1
            End If

            dr.Item("PaymentMethodId") = cboPaymentMethod.SelectedValue
            dr.Item("PaymentMethodDesc") = cboPaymentMethod.Text
            dr.Item("FileDetailId") = Me.ActualElement
            dr.Item("Element") = Me.ActualElement
            dr.Item("Authorization") = txtAuthorization.Text
            dr.Item("Value") = CDec(txtPaymentValue.Text)
            dr.Item("VoucherNumber") = Voucher
            If CardId <> 0 Then
                dr.Item("CardId") = CardId
                dr.Item("CreditCardNumber") = cboCards.Text
            End If

            dsFile.Tables("Payments").Rows.Add(dr)
            PopulatePayments(dr.Item("Id"))
















        End Sub

        Private Sub cmdCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdCancel.Click
            Try
                Call Cancel()
            Catch ex As Exception

            End Try

        End Sub

        Private Function Cancel()
            Dim drRows() As DataRow
            Dim i As Integer

            If Me.NewItem Then

                'If Me.NewItem Then
                Dim oTicket As New clsTicket
                oTicket.UDLFileName = gstrBackOfficeUDLName
                oTicket.Id = txtSerie.Tag
                If oTicket.Id > 0 Then
                    oTicket.ReleaseTicket()
                End If
                'End If

                drRows = dsFile.Tables("Payments").Select("Element=" & mIntActualElement)
                For i = 0 To drRows.GetLength(0) - 1
                    dsFile.Tables("Payments").Rows.Remove(drRows(i))
                Next

                drRows = dsFile.Tables("FileTaxes").Select("Element=" & mIntActualElement)
                For i = 0 To drRows.GetLength(0) - 1
                    dsFile.Tables("FileTaxes").Rows.Remove(drRows(i))
                Next


                drRows = dsFile.Tables("Ticket").Select("Element=" & mIntActualElement)
                For i = 0 To drRows.GetLength(0) - 1
                    dsFile.Tables("Ticket").Rows.Remove(drRows(i))
                Next

                drRows = dsFile.Tables("FileDetails").Select("Element=" & mIntActualElement)
                For i = 0 To drRows.GetLength(0) - 1
                    dsFile.Tables("FileDetails").Rows.Remove(drRows(i))
                Next


                'If Not IsNothing(dsFile.Tables("Ticket").Rows(Me.ActualRow)) Then
                '    dsFile.Tables("Ticket").Rows.RemoveAt(Me.ActualRow)
                'End If

                'If Not IsNothing(dsFile.Tables("FileDetails").Rows(Me.ActualRow)) Then
                '    dsFile.Tables("FileDetails").Rows.RemoveAt(Me.ActualRow)
                'End If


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

        Private Sub cmdOk_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdOk.Click
            Call saveDetail()
        End Sub

        Private Function saveDetail()
            If ValidateTicket() Then
                Dim dt As Date
                Dim intIndex As Integer

                If Me.NewItem Or dsFile.Tables("FileDetails").Rows(Me.ActualRow).Item("Element") > 99 Then

                    For intIndex = 0 To dsFile.Tables("Ticket").Rows.Count - 1
                        If dsFile.Tables("Ticket").Rows(intIndex).Item("Element") = dsFile.Tables("FileDetails").Rows(Me.ActualRow).Item("Element") Then
                            Exit For
                        End If
                    Next


                    dsFile.Tables("Ticket").Rows(intIndex).Item("IsChecked") = Me.chkRevisados.Checked
                    dsFile.Tables("Ticket").Rows(intIndex).Item("IsConjunted") = 0
                    dsFile.Tables("Ticket").Rows(intIndex).Item("IsElectronic") = 0
                    dsFile.Tables("Ticket").Rows(intIndex).Item("SerieNumber") = txtSerie.Text
                    dsFile.Tables("Ticket").Rows(intIndex).Item("TicketNumber") = txtTktNumber.Text
                    dsFile.Tables("Ticket").Rows(intIndex).Item("SupplierId") = cboSupplier.SelectedValue

                    For intIndex = 0 To dsFile.Tables("ThirdpartyPlans").Rows.Count - 1
                        If dsFile.Tables("ThirdpartyPlans").Rows(intIndex).Item("Element") = dsFile.Tables("FileDetails").Rows(Me.ActualRow).Item("Element") Then
                            Exit For
                        End If
                    Next

                    dsFile.Tables("ThirdpartyPlans").Rows(intIndex).Item("AdultsNumber") = nudAdults.Value
                    dsFile.Tables("ThirdpartyPlans").Rows(intIndex).Item("ChildrenNumber") = nudChildren.Value
                    dsFile.Tables("ThirdpartyPlans").Rows(intIndex).Item("Observations") = txtObservations.Text
                    dsFile.Tables("ThirdpartyPlans").Rows(intIndex).Item("Localizador") = txtLocalizador.Text
                    dsFile.Tables("ThirdpartyPlans").Rows(intIndex).Item("Accomodation") = txtacomadation.Text
                    dsFile.Tables("ThirdpartyPlans").Rows(intIndex).Item("Feeding") = txtFeeding.Text
                    dsFile.Tables("ThirdpartyPlans").Rows(intIndex).Item("Nights") = nudNights.Value
                    dsFile.Tables("ThirdpartyPlans").Rows(intIndex).Item("Days") = nudDays.Value
                    dsFile.Tables("ThirdpartyPlans").Rows(intIndex).Item("InitialDate") = dtpInitialdate.Value
                    dsFile.Tables("ThirdpartyPlans").Rows(intIndex).Item("FinalDate") = dtpFinalDate.Value
                    dsFile.Tables("ThirdpartyPlans").Rows(intIndex).Item("ServiceSupplier") = cboServiceSupplier.SelectedValue
                    dsFile.Tables("ThirdpartyPlans").Rows(intIndex).Item("AditionalPax") = txtPAsajerosAdicionales.Text


                    If IsNumeric(txtForeignFare.Text) Then
                        dsFile.Tables("FileDetails").Rows(Me.ActualRow).Item("ForeignFare") = CDec(txtForeignFare.Text)
                    Else
                        dsFile.Tables("FileDetails").Rows(Me.ActualRow).Item("ForeignFare") = 0
                    End If
                    If MostrarCampoComision Then
                        dsFile.Tables("FileDetails").Rows(Me.ActualRow).Item("CommisionCodeId") = cboCodigoComission.SelectedValue
                    End If

                    dsFile.Tables("FileDetails").Rows(Me.ActualRow).Item("SupplierId") = cboSupplier.SelectedValue
                    dsFile.Tables("FileDetails").Rows(Me.ActualRow).Item("SupplierName") = cboSupplier.Text
                    dsFile.Tables("FileDetails").Rows(Me.ActualRow).Item("Fare") = CDec(txtFare.Text)
                    dsFile.Tables("FileDetails").Rows(Me.ActualRow).Item("FarewithTaxes") = CDec(txtTotal.Text)
                    dsFile.Tables("FileDetails").Rows(Me.ActualRow).Item("ProductID") = cboProducts.SelectedValue
                    dsFile.Tables("FileDetails").Rows(Me.ActualRow).Item("AmadeusValidationValue") = txtSerie.Text & "-" & txtTktNumber.Text
                    dsFile.Tables("FileDetails").Rows(Me.ActualRow).Item("PaxLastName") = txtPaxLName.Text
                    dsFile.Tables("FileDetails").Rows(Me.ActualRow).Item("PaxFirstName") = txtPaxFname.Text
                    dsFile.Tables("FileDetails").Rows(Me.ActualRow).Item("TipoIDentPax") = cboTipoIdentificacion.Text
                    dsFile.Tables("FileDetails").Rows(Me.ActualRow).Item("NumIdentPAX") = txtIdentificacion.Text





                    If Not api.ExistTag("alkosto", "1") Then
                        dsFile.Tables("FileDetails").Rows(Me.ActualRow).Item("PriceRefID") = 1
                    Else
                        dsFile.Tables("FileDetails").Rows(Me.ActualRow).Item("PriceRefID") = ComboPriceRef.SelectedValue
                    End If


                    dsFile.Tables("FileDetails").Rows(Me.ActualRow).Item("ModesPayment") = IIf(IsNothing(ComboBoxPayMode.SelectedValue), 10, CInt(ComboBoxPayMode.SelectedValue))
                    dsFile.Tables("FileDetails").Rows(Me.ActualRow).Item("ServiceSupplierId") = cboServiceSupplier.SelectedValue
                    dsFile.Tables("FileDetails").Rows(Me.ActualRow).Item("ServiceSupplierName") = cboServiceSupplier.Text

                      If txtReferenceFareDIAN.Text=".00"
                        txtReferenceFareDIAN.Text="0"
                    End If

                    If String.IsNullOrEmpty(txtReferenceFareDIAN.Text) Then
                        txtReferenceFareDIAN.Text = "0"
                    End If
                    dsFile.Tables("FileDetails").Rows(Me.ActualRow).Item("ReferenceFareDIAN") = Cdec(txtReferenceFareDIAN.Text)

                    Me.Save = True
                End If
                Me.Hide()
            End If
        End Function

        Private Function ValidateTicket() As Boolean
            Dim bresult As Boolean
            Dim strMessage As String = ""
            bresult = True
            If msgValidatetax.Length > 0 Then
                strMessage += "-" + msgValidatetax & vbNewLine
                bresult = False
            End If
            If Not IsNumeric(txtFare.Text) Then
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

            If Len(txtSerie.Text) = 0 Then
                strMessage += "-Valor de Tarifa no Valida" & vbNewLine
                bresult = False
            End If

            If cboSupplier.SelectedValue Is Nothing Then
                strMessage += "-Proveedor no Valido"
                bresult = False
            End If

            If Not ValidatePayment() Then
                strMessage += "-Total de pagos no coincide con el valor del Producto"
                bresult = False
            End If
            If Not ValidateTCDUMMY() Then
                strMessage += "La Forma de Pago TC DUMMY no es valida" & vbNewLine
                bresult = False
            End If
            If Len(txtLocalizador.Text) = 0 Then
                strMessage += "Falta digitar el campo Localizador"
                bresult = False
            End If
            If String.IsNullOrEmpty(txtReferenceFareDIAN.Text) Then
                txtReferenceFareDIAN.Text = "0"
            End If

            If String.IsNullOrEmpty(txtFare.Text) AndAlso String.IsNullOrEmpty(txtReferenceFareDIAN.Text) Or
                ((Not String.IsNullOrEmpty(txtFare.Text) AndAlso Not String.IsNullOrEmpty(txtReferenceFareDIAN.Text)) AndAlso (IsNumeric(txtFare.Text) And IsNumeric(txtReferenceFareDIAN.Text)) AndAlso (Convert.ToDecimal(txtFare.Text) = 0 And Convert.ToDecimal(txtReferenceFareDIAN.Text) = 0)) Then
                strMessage += "-Sí la tarifa es cero (0) se debe ingresar el precio de referencia " & vbNewLine
                bresult = False
            End If

            If Not (String.IsNullOrEmpty(txtFare.Text)) AndAlso Not (String.IsNullOrEmpty(txtReferenceFareDIAN.Text)) Then
                If CDec(txtReferenceFareDIAN.Text) < 0 Then
                    strMessage += "-El precio de referencia debe ser mayor a cero (0) " & vbNewLine
                    bresult = False
                End If
            End If

            If bresult Then ' todo esta Ok, entonces verifico stock
                Dim InProcess As Integer
                Dim PorFacturar As Integer
                PorFacturar = 2
                InProcess = 5
                If Not IsVoucherInStock(InProcess) And Not IsVoucherInStock(PorFacturar) Then
                    strMessage += "Tiquete no se encontró en el Stock"
                    bresult = False
                End If
            End If

            If Not ValidateSupplier() Then
                bresult = False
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

        Private Function ValidatePayment() As Boolean
            Dim drPayment() As DataRow
            Dim dr As DataRow
            Dim TotalPayment As Decimal
            drPayment = dsFile.Tables("Payments").Select("Element=" & Me.ActualElement)
            For Each dr In drPayment
                TotalPayment += dr.Item("Value")
            Next
            If TotalPayment <> CDec(txtTotal.Text) Then

                If String.IsNullOrEmpty(txtFare.Text) AndAlso String.IsNullOrEmpty(txtReferenceFareDIAN.Text) Or
                ((Not String.IsNullOrEmpty(txtFare.Text) AndAlso Not String.IsNullOrEmpty(txtReferenceFareDIAN.Text)) AndAlso (IsNumeric(txtFare.Text) And IsNumeric(txtReferenceFareDIAN.Text)) AndAlso (Convert.ToDecimal(txtFare.Text) = 0 And Convert.ToDecimal(txtReferenceFareDIAN.Text) = 0)) Then
                    Return False
                Else
                    Return True
                End If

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
        Private Function IsVoucherInStock(ByVal STATE As Integer) As Boolean
            Dim oTicket As New clsTicket
            Const NATIONAL As Integer = 1

            oTicket.UDLFileName = gstrBackOfficeUDLName
            oTicket.Serie = Trim(txtSerie.Text)
            oTicket.Number = Trim(txtTktNumber.Text)

            oTicket.Voucher = True
            oTicket.StateId = STATE
            oTicket.TravelAgencyBranchID = gintTravelAgencyBranchID
            oTicket.SupplierId = cboSupplier.SelectedValue
            Return oTicket.ExistInStock
        End Function

        Private Sub txtTotal_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtTotal.LostFocus
            If Not IsNumeric(txtTotal.Text) Then
                MessageBox.Show("Debe digitar un valor numerico", "Total", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        End Sub

        Private Sub cmdAddTax_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAddTax.Click
            Dim dr As DataRow

            If IsNumeric(txtTaxValue.Text) Then
                If Not IsNothing(cboTaxes.SelectedValue) Then
                    If ValidatePercentDian() Then


                        dr = dsFile.Tables("FileTaxes").NewRow()
                        dr.Item("TaxCode") = cboTaxes.SelectedValue
                        dr.Item("TaxDesc") = cboTaxes.Text
                        dr.Item("Value") = CDec(txtTaxValue.Text)
                        decTotal += CDec(txtTaxValue.Text)
                        txtTotal.Text = decTotal
                        txtTotal.Text = Format(CDec(txtTotal.Text), "###,###,###.00")

                        dr.Item("FileDetailsId") = Me.ActualElement
                        dr.Item("Element") = Me.ActualElement
                        dr.Item("Base") = txtFare.Text


                        If dsFile.Tables("FileTaxes").Rows.Count > 0 Then

                            Dim intCuantos As Integer
                            intCuantos = dsFile.Tables("FileTaxes").Rows.Count - 1
                            If dsFile.Tables("FileTaxes").Rows(intCuantos).RowState <> DataRowState.Deleted Then

                                dr.Item("Id") = dsFile.Tables("FileTaxes").Rows(intCuantos).Item("Id") + 1
                            Else
                                dr.Item("Id") = dsFile.Tables("FileTaxes").Rows(intCuantos).Item("Id", DataRowVersion.Original) + 1
                            End If
                            'dr.Item("Id") = dsFile.Tables("FileTaxes").Rows.Count + 1
                        Else
                            dr.Item("Id") = 1
                        End If


                        dsFile.Tables("FileTaxes").Rows.Add(dr)
                        POPULATETAXES()
                    End If


                End If
            Else
                MessageBox.Show("Valor de Impuesto no Valido", "Impuestos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        End Sub

        Private Sub cboTaxes_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboTaxes.SelectedIndexChanged
            Dim Base As Decimal
            Dim Perc As Decimal
            Dim Net As Decimal
            Dim vstype As Int32
            Dim percentdian As Int32
            txtTaxValue.Enabled = True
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

                If vstype = 1 Then
                    'txtTaxValue.Enabled = False
                    If Not ReadOnlyItem Then
                        ValidateVstype(percentdian)
                    End If
                    'Else
                    '    msgValidatetax = ""
                    '    txtTaxValue.Enabled = True

                End If

                If IsNumeric(txtFare.Text) Then
                    'txtTaxValue.Text = Format(Math.Round((Base * Perc * CDec(txtFare.Text) / 10000) + Net, gintDecimalPrecision, MidpointRounding.AwayFromZero), "###,###,###.00")
                    txtTaxValue.Text = Format((Base * Perc * CDec(txtFare.Text) / 10000) + Net, "###,###,###.00")
                End If

            End If

            ' Base = dsTaxesAndAirports.Tables(TAXESTABLE).Rows(cboTaxes.SelectedIndex).Item("Base")
            ' Perc = dsTaxesAndAirports.Tables(TAXESTABLE).Rows(cboTaxes.SelectedIndex).Item("Percentage")
            ' Net = dsTaxesAndAirports.Tables(TAXESTABLE).Rows(cboTaxes.SelectedIndex).Item("net")
            ' If IsNumeric(txtFare.Text) Then
            '     txtTaxValue.Text = Format(Math.Round((Base * Perc * CDec(txtFare.Text) / 10000) + Net, gintDecimalPrecision), "###,###,###.00")
            ' End If
        End Sub
        Private Function ValidatePercentDian() As Boolean
            Dim vstype As Int32
            Dim percentdian As Int32
            Dim res As Boolean = False
            If Not IsNothing(cboTaxes.SelectedIndex) And cboTaxes.SelectedIndex <> -1 Then
                If Not IsNothing(dvTax) Then
                    vstype = dvTax.Item(cboTaxes.SelectedIndex).Item("VisualizationTypeId")
                    percentdian = IIf(IsDBNull(dvTax.Item(cboTaxes.SelectedIndex).Item("percentdianid")), 0, dvTax.Item(cboTaxes.SelectedIndex).Item("percentdianid"))
                Else
                    vstype = Integer.Parse(dsTaxesAndAirports.Tables(TAXESTABLE).Rows(cboTaxes.SelectedIndex).Item("VisualizationTypeId").ToString())
                    percentdian = IIf(IsDBNull(dsTaxesAndAirports.Tables(TAXESTABLE).Rows(cboTaxes.SelectedIndex).Item("percentdianid")), 0, dsTaxesAndAirports.Tables(TAXESTABLE).Rows(cboTaxes.SelectedIndex).Item("percentdianid"))
                End If
            End If

            If vstype = 1 Then
                txtTaxValue.Enabled = False
                If Not ReadOnlyItem Then
                    ValidateVstype(percentdian)
                End If

            Else
                msgValidatetax = ""
                txtTaxValue.Enabled = True
            End If
            If msgValidatetax.Length = 0 Then
                res = True
            End If
            Return res
        End Function
        Private Sub ValidateVstype(ByVal percentid As Int32)

            If percentid <= 0 Then
                msgValidatetax = "El porcentaje confgurado en este impuesto no es válido para la DIAN."
                If loading Then
                    MessageBox.Show(" El impuesto configurado para el proveedor no es valido para la DIAN. Se debe configurar el impuesto para ese proveedor. ")
                Else
                    MessageBox.Show(msgValidatetax)
                End If
            Else
                msgValidatetax = ""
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

        Private Sub txtSerie_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSerie.LostFocus
            Dim oticket As clsTicket
            Dim dsTicket As DataSet
            Dim vControl As Integer
            Dim ENPROCESO As Integer = 5

            If txtSerie.Text.Length >= 4 Then
                oticket = New clsTicket
                oticket.UDLFileName = gstrBackOfficeUDLName
                oticket.Serie = txtSerie.Text
                oticket.SupplierId = cboSupplier.SelectedValue
                oticket.TravelAgencyBranchID = gintTravelAgencyBranchID
                oticket.Voucher = True
                vControl = oticket.conControlVaucherStock()
                If vControl = 1 Then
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
            End If
        End Sub

        Private Sub cmdremoveTax_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdremoveTax.Click
            Dim dr As DataRow

            If decTotal = 0 Then
                If Not String.IsNullOrEmpty(txtTotal.Text) Then
                    decTotal = CDec(txtTotal.Text)
                End If
            End If

            If grdTaxes.VisibleRowCount > 0 Then
                If dsFile.Tables("FileTaxes").Rows.Count > 0 Then
                    dr = dsFile.Tables("FileTaxes").Rows(grdTaxes.CurrentCell.RowNumber)
                    decTotal -= dr.Item("Value")
                    txtTotal.Text = decTotal
                    txtTotal.Text = Format(CDec(txtTotal.Text), "###,###,###.00")
                    dsFile.Tables("FileTaxes").Rows.Remove(dr)
                    grdTaxes.Refresh()
                End If
            End If
        End Sub

        Private Sub txtFare_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtFare.KeyPress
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

        Private Sub txtTaxValue_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtTaxValue.KeyPress
            Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
            KeyAscii = CShort(gSingleNumbers(KeyAscii))
            If KeyAscii = 0 Then
                e.Handled = True
            End If
        End Sub

        Private Sub txtPaymentValue_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtPaymentValue.KeyPress
            Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
            KeyAscii = CShort(gSingleNumbers(KeyAscii))
            If KeyAscii = 0 Then
                e.Handled = True
            End If
        End Sub

        Private Sub txtReferenceValue_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtReferenceValue.LostFocus
            If IsNumeric(txtReferenceValue.Text) Then
                txtReferenceValue.Text = Format(CDec(txtReferenceValue.Text), "###,###,###.00")
            End If
        End Sub

        Private Sub txtTktNumber_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtTktNumber.LostFocus
            Dim oTicket As New clsTicket
            Dim PORFACTURAR As Integer = 2
            Dim vFact As Byte

            oTicket.UDLFileName = gstrBackOfficeUDLName
            If txtSerie.Tag <> 0 Then
                If txtTktNumber.Tag <> txtTktNumber.Text And Len(txtTktNumber.Text) > 0 Then
                    oTicket.Id = txtSerie.Tag
                    'Libero anterior
                    oTicket.ReleaseTicket()
                    vCambio = True
                    If ExistTicketActualInvoice(txtSerie.Text, txtTktNumber.Text) Then
                        txtSerie.Tag = "-1"
                        txtTktNumber.Text = ""
                        txtTktNumber.Tag = " "
                        txtTktNumber.Focus()
                        MessageBox.Show("Voucher ya se encuentra en la factura actual", "Facturacion", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        Exit Sub
                    End If

                    ''valido que exista
                    If IsSoldVoucherinStock() Then
                        MessageBox.Show("Voucher se encuentra facturado", "Facturacion", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        txtSerie.Tag = "-1"
                        txtTktNumber.Text = ""
                        txtTktNumber.Tag = " "
                        txtTktNumber.Focus()
                    Else

                        If Not IsVoucherInStock(PORFACTURAR) Then
                            MessageBox.Show("Voucher no se encontro en el Stock", "Facturacion", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                            txtSerie.Tag = "-1"
                            txtTktNumber.Text = ""
                            txtTktNumber.Tag = " "
                            txtTktNumber.Focus()

                        Else  '' existe el tkt
                            ''Bloqueo actual
                            oTicket.SupplierId = cboSupplier.SelectedValue
                            oTicket.Serie = txtSerie.Text
                            oTicket.Number = txtTktNumber.Text
                            oTicket.Voucher = True
                            oTicket.TravelAgencyBranchID = gintTravelAgencyBranchID

                            'If oTicket.LockTicket(PORFACTURAR) Then
                            '  If oTicket.Id <> 0 Then
                            '    txtSerie.Tag = oTicket.Id
                            '    txtTktNumber.Tag = oTicket.Number
                            '  Else
                            '    txtSerie.Tag = "-1"
                            '  End If

                            '  txtTktNumber.Tag = txtTktNumber.Text
                            'End If
                        End If
                    End If
                End If
            Else
                'Edgar Piraneque, ago. 28/06
                '*****************************
                'Sin control de stock Voucher 
                '*****************************
                vCambio = False
                oTicket.Serie = txtSerie.Text
                oTicket.Number = txtTktNumber.Text
                vFact = oTicket.VerifyVoucher()
                If vFact = 1 Then
                    txtSerie.Tag = "-1"
                    txtSerie.Text = ""
                    txtTktNumber.Text = ""
                    txtTktNumber.Tag = " "
                    txtSerie.Focus()
                    MessageBox.Show("Voucher ya está facturado", "Facturación", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    Exit Sub
                End If

                'Valida que el voucher no se encuentre en la factura activa
                If ExistTicketActualInvoice(txtSerie.Text, txtTktNumber.Text) Then
                    txtSerie.Tag = "-1"
                    txtTktNumber.Text = ""
                    txtTktNumber.Tag = " "
                    txtTktNumber.Focus()
                    MessageBox.Show("Voucher ya se encuentra en la factura actual", "Facturacion", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    Exit Sub
                End If

            End If
        End Sub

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

        Private Function IsSoldVoucherinStock() As Boolean
            Dim oTicket As New clsTicket
            Const NATIONAL As Integer = 1
            Const FACTURADO As Integer = 1
            oTicket.UDLFileName = gstrBackOfficeUDLName
            oTicket.Serie = Trim(txtSerie.Text)
            oTicket.Number = Trim(txtTktNumber.Text)

            oTicket.Voucher = True
            oTicket.StateId = FACTURADO
            oTicket.TravelAgencyBranchID = gintTravelAgencyBranchID
            oTicket.SupplierId = cboSupplier.SelectedValue
            Return oTicket.ExistInStock

        End Function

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
            End If
        End Sub

        Private Sub txtForeignFare_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtForeignFare.LostFocus
            'If (IsNumeric(txtForeignFare.Text) And IsNumeric(Me.TRM) And txtForeignFare.Text = "") Or _
            '   (IsNumeric(txtForeignFare.Text) And IsNumeric(Me.TRM) And HistoryUsd <> txtForeignFare.Text) Then
            'Me.txtFare.Text = Format(CDec(txtForeignFare.Text) * CDec(Me.TRM), "###,###,###.0000")
            'decTotal = CDec(txtFare.Text) + TaxesTotal()
            'txtTotal.Text = decTotal
            'End If
        End Sub

        Private Sub txtForeignFare_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtForeignFare.GotFocus
            'RemoveHandler txtForeignFare.LostFocus, AddressOf txtForeignFare_LostFocus
            'HistoryUsd = txtForeignFare.Text
            'AddHandler txtForeignFare.LostFocus, AddressOf txtForeignFare_LostFocus
        End Sub

        Private Sub txtFare_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtFare.LostFocus
            If IsNumeric(txtFare.Text) Then
                decTotal = CDec(txtFare.Text) + TaxesTotal()
                txtTotal.Text = decTotal
                txtTotal.Text = Format(CDec(txtTotal.Text), "###,###,###.00")
                txtFare.Text = Format(CDec(txtFare.Text), "###,###,###.00")
                'If txtForeignFare.Enabled Then
                If txtFare.Tag <> 0 Or TRM <> 0 Then
                    If Me.CoinIataCode = "COP" Then
                        txtForeignFare.Text = Format(CDec(txtFare.Text) / CDec(TRM), "###,###,###.00")
                    Else
                        txtForeignFare.Text = Format(CDec(txtFare.Text) * CDec(TRM), "###,###,###.00")
                    End If
                End If
                'End If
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

        Protected Overrides Sub Finalize()
            MyBase.Finalize()
        End Sub

        Private Sub nudChildren_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles nudChildren.Click
            If grpIndividual.Visible = False Then
                grpIndividual.Visible = True
            End If
            Me.txtChild.Enabled = True
            Me.txtChild.Text = Format(CDec(Me.txtChild.Text), "###,###,###.00")
            Me.txtAdulto.Enabled = False
        End Sub

        Private Sub nudAdults_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles nudAdults.Click
            If grpIndividual.Visible = False Then
                grpIndividual.Visible = True
            End If
            Me.txtAdulto.Enabled = True
            Me.txtAdulto.Text = Format(CDec(Me.txtAdulto.Text), "###,###,###.00")
            Me.txtChild.Enabled = False
        End Sub

        Private Sub txtAdulto_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtAdulto.LostFocus
            If nudAdults.Value <> 0 And txtAdulto.Text > 0 Then
                PlanIndAdulto = txtAdulto.Text * nudAdults.Value
                PlanIndAdulto = Format(Val(PlanIndAdulto), "###,###,###.00")
                txtFare.Text = Val(PlanIndAdulto) + Val(PlanIndChild)
                If IsNumeric(txtFare.Text) Then
                    decTotal = CDec(txtFare.Text) + TaxesTotal()
                    txtTotal.Text = decTotal
                    txtTotal.Text = Format(CDec(txtTotal.Text), "###,###,###.00")
                    txtFare.Text = Format(CDec(txtFare.Text), "###,###,###.00")
                    If txtForeignFare.Enabled Then
                        If txtFare.Tag <> 0 Or TRM <> 0 Then
                            If Me.CoinIataCode = "COP" Then
                                txtForeignFare.Text = Format(CDec(txtFare.Text) / CDec(TRM), "###,###,###.00")
                            Else
                                txtForeignFare.Text = Format(CDec(txtFare.Text) * CDec(TRM), "###,###,###.00")
                            End If
                            '' ValueUsd = Format(CDec(txtFare.Text) / TRM, "###,###,###.00")
                        End If
                    End If
                End If
            End If
            Dim Base As Long
            Dim Perc As Long
            Dim Net As Long

            Base = 0
            Perc = 0
            Net = 0

            If Not IsNothing(cboTaxes.SelectedIndex) And cboTaxes.SelectedIndex <> -1 Then
                If Not IsNothing(dvTax) Then
                    Base = dvTax.Item(cboTaxes.SelectedIndex).Item("Base")
                    Perc = dvTax.Item(cboTaxes.SelectedIndex).Item("Percentage")
                    Net = dvTax.Item(cboTaxes.SelectedIndex).Item("net")
                Else
                    Base = dsTaxesAndAirports.Tables(TAXESTABLE).Rows(cboTaxes.SelectedIndex).Item("Base")
                    Perc = dsTaxesAndAirports.Tables(TAXESTABLE).Rows(cboTaxes.SelectedIndex).Item("Percentage")
                    Net = dsTaxesAndAirports.Tables(TAXESTABLE).Rows(cboTaxes.SelectedIndex).Item("net")
                End If

                If IsNumeric(txtFare.Text) Then
                    'txtTaxValue.Text = Format(Math.Round((Base * Perc * CDec(txtFare.Text) / 10000) + Net, gintDecimalPrecision), "###,###,###.00")
                    txtTaxValue.Text = Format((Base * Perc * CDec(txtFare.Text) / 10000) + Net, "###,###,###.00")
                End If
            End If

            'Base = dsTaxesAndAirports.Tables(TAXESTABLE).Rows(cboTaxes.SelectedIndex).Item("Base")
            'Perc = dsTaxesAndAirports.Tables(TAXESTABLE).Rows(cboTaxes.SelectedIndex).Item("Percentage")
            'Net = dsTaxesAndAirports.Tables(TAXESTABLE).Rows(cboTaxes.SelectedIndex).Item("net")
            If IsNumeric(txtFare.Text) Then
                'txtTaxValue.Text = Format(Math.Round((Base * Perc * CDec(txtFare.Text) / 10000) + Net, gintDecimalPrecision, MidpointRounding.AwayFromZero), "###,###,###.00")
                txtTaxValue.Text = Format((Base * Perc * CDec(txtFare.Text) / 10000) + Net, "###,###,###.00")
            End If
            txtAdulto.Text = Format(CDec(txtAdulto.Text), "###,###,###.00")
            txtPaymentValue.Text = txtTotal.Text
            grpIndividual.Visible = False
        End Sub

        Private Sub txtChild_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtChild.LostFocus
            If nudChildren.Value <> 0 And txtChild.Text > 0 Then
                PlanIndChild = txtChild.Text * nudChildren.Value
                PlanIndChild = Format(Val(PlanIndChild), "###,###,###.00")
                txtFare.Text = Val(PlanIndAdulto) + Val(PlanIndChild)
                If IsNumeric(txtFare.Text) Then
                    decTotal = CDec(txtFare.Text) + TaxesTotal()
                    txtTotal.Text = decTotal
                    txtTotal.Text = Format(CDec(txtTotal.Text), "###,###,###.00")

                    txtFare.Text = Format(CDec(txtFare.Text), "###,###,###.00")
                    If txtForeignFare.Enabled Then
                        If txtFare.Tag <> 0 Or TRM <> 0 Then
                            If Me.CoinIataCode = "COP" Then
                                txtForeignFare.Text = Format(CDec(txtFare.Text) / CDec(TRM), "###,###,###.00")
                            Else
                                txtForeignFare.Text = Format(CDec(txtFare.Text) * CDec(TRM), "###,###,###.00")
                            End If
                            '' ValueUsd = Format(CDec(txtFare.Text) / TRM, "###,###,###.00")
                        End If
                    End If
                End If
            End If
            Dim Base As Long
            Dim Perc As Long
            Dim Net As Long

            Base = 0
            Perc = 0
            Net = 0

            If Not IsNothing(cboTaxes.SelectedIndex) And cboTaxes.SelectedIndex <> -1 Then
                If Not IsNothing(dvTax) Then
                    Base = dvTax.Item(cboTaxes.SelectedIndex).Item("Base")
                    Perc = dvTax.Item(cboTaxes.SelectedIndex).Item("Percentage")
                    Net = dvTax.Item(cboTaxes.SelectedIndex).Item("net")
                Else
                    Base = dsTaxesAndAirports.Tables(TAXESTABLE).Rows(cboTaxes.SelectedIndex).Item("Base")
                    Perc = dsTaxesAndAirports.Tables(TAXESTABLE).Rows(cboTaxes.SelectedIndex).Item("Percentage")
                    Net = dsTaxesAndAirports.Tables(TAXESTABLE).Rows(cboTaxes.SelectedIndex).Item("net")
                End If

                If IsNumeric(txtFare.Text) Then
                    'txtTaxValue.Text = Format(Math.Round((Base * Perc * CDec(txtFare.Text) / 10000) + Net, gintDecimalPrecision, MidpointRounding.AwayFromZero), "###,###,###.00")
                    txtTaxValue.Text = Format((Base * Perc * CDec(txtFare.Text) / 10000) + Net, "###,###,###.00")
                End If
            End If

            'Base = dsTaxesAndAirports.Tables(TAXESTABLE).Rows(cboTaxes.SelectedIndex).Item("Base")
            'Perc = dsTaxesAndAirports.Tables(TAXESTABLE).Rows(cboTaxes.SelectedIndex).Item("Percentage")
            'Net = dsTaxesAndAirports.Tables(TAXESTABLE).Rows(cboTaxes.SelectedIndex).Item("net")
            If IsNumeric(txtFare.Text) Then
                'txtTaxValue.Text = Format(Math.Round((Base * Perc * CDec(txtFare.Text) / 10000) + Net, gintDecimalPrecision, MidpointRounding.AwayFromZero), "###,###,###.00")
                txtTaxValue.Text = Format((Base * Perc * CDec(txtFare.Text) / 10000) + Net, "###,###,###.00")
            End If
            txtChild.Text = Format(CDec(txtChild.Text), "###,###,###.00")
            txtPaymentValue.Text = txtTotal.Text
            grpIndividual.Visible = False
        End Sub

        Private Sub nudAdults_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles nudAdults.LostFocus
            '''txtAdulto.Text = Format(CDec(txtAdulto.Text), "###,###,###.00")
            txtAdulto.Focus()
        End Sub

        Private Sub nudChildren_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles nudChildren.LostFocus
            ''' txtChild.Text = Format(CDec(txtChild.Text), "###,###,###.00")
            txtChild.Focus()
        End Sub

        Private Sub txtTaxValue_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtTaxValue.LostFocus
            txtTaxValue.Text = Format(Val(txtTaxValue.Text), "###,###,###.00")
        End Sub

        Private Sub chkRevisados_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkRevisados.CheckedChanged
            Dim intindex As Integer
            'Si ya esta grabado y le asigna un valor cambia el estado del row

            If Not ReadOnlyItem Then
                For intindex = 0 To dsFile.Tables("Ticket").Rows.Count - 1
                    If dsFile.Tables("Ticket").Rows(intindex).Item("Element") = dsFile.Tables("FileDetails").Rows(Me.ActualRow).Item("Element") Then
                        Exit For
                    End If
                Next
                dsFile.Tables("Ticket").Rows(intindex).Item("IsChecked") = chkRevisados.Checked
            End If

            If chkRevisados.Checked Then
                Dim ofrmSecondT As New frmSecondTicket
                ofrmSecondT.bConjunction = False
                ofrmSecondT.MapDataTable(dsFile.Tables("SecondTicket"))
                ofrmSecondT.FileDetailId = dsFile.Tables("Ticket").Rows(intindex).Item("FileDetailId")
                ofrmSecondT.ShowDialog()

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
                    Me.chkRevisados.Checked = True
                End If
            End If
        End Sub

        Private Sub ValidateComissionCode()
            'OJH 12/06/2007
            If Me.MostrarCampoComision Then
                'cboEmployeeId.Width = 88
                cboCodigoComission.Visible = True
                lblCodigoComision.Visible = True
                gLoadComboBoxWithBasicTables("CommisionCodes", cboCodigoComission)
            Else
                'cboEmployeeId.Width = 160
                cboCodigoComission.Visible = False
                lblCodigoComision.Visible = False
            End If

        End Sub

        Private Sub txtSerie_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSerie.TextChanged

        End Sub

        Private Sub txtSerie_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtSerie.KeyPress
            If ((Asc(e.KeyChar) < Asc("0")) Or (Asc(e.KeyChar) > Asc("9"))) And (Asc(e.KeyChar) <> Keys.Back) Then
                e.Handled = True
            End If

        End Sub

        Private Sub txtTktNumber_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtTktNumber.TextChanged

        End Sub

        Private Sub txtTktNumber_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtTktNumber.KeyPress
            If ((Asc(e.KeyChar) < Asc("0")) Or (Asc(e.KeyChar) > Asc("9"))) And (Asc(e.KeyChar) <> Keys.Back) Then
                e.Handled = True
            End If

        End Sub

        Private Sub btnHelp_Click(sender As System.Object, e As System.EventArgs)

        End Sub

        Private Sub Label7_Click(sender As Object, e As EventArgs) Handles Label7.Click

        End Sub


        Private Sub cboSupplier_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboSupplier.SelectedIndexChanged

            Dim oSupplieru As New Suppliers.clsSuppliers, dsu As DataSet
            oSupplieru.UdlFileName = gstrBackOfficeUDLName
            Try
                oSupplieru.ID = cboSupplier.SelectedValue
            Catch
            End Try
            dsu = oSupplieru.ListSubSupplier

            If dsu.Tables(0).Rows.Count > 0 Then

                cboServiceSupplier.DataSource = dsu.Tables(0)
                cboServiceSupplier.DisplayMember = "Name"
                cboServiceSupplier.ValueMember = "SupplierID"

            Else

                'Dim dssupplierson As DataSet
                cboServiceSupplier.DataSource = dssupplierson.Tables(0)
                cboServiceSupplier.DisplayMember = "Name"
                cboServiceSupplier.ValueMember = "SupplierID"

            End If

        End Sub

        Private Sub txtFare_TextChanged(sender As Object, e As EventArgs) Handles txtFare.TextChanged
            Try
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
            Catch ex As Exception
                MessageBox.Show(ex.Message)
            End Try
        End Sub

        Private Sub txtReferenceFareDIAN_TextChanged(sender As Object, e As EventArgs) Handles txtReferenceFareDIAN.TextChanged
            Try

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

        Private Sub GroupBox2_Enter(sender As Object, e As EventArgs) Handles GroupBox2.Enter

        End Sub

        Private Sub gbPayments_Enter(sender As Object, e As EventArgs) Handles gbPayments.Enter

        End Sub
    End Class
End Namespace
