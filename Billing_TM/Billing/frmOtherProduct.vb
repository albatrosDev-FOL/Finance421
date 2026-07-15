Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.Configuration
Imports AmadeusApi
Imports System.Text.RegularExpressions

Namespace Billing_IO
    Public Class frmOtherProduct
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
        Private mstrCustomerName As String
        Private api As clsAmadeusApi = New clsAmadeusApi
        Dim dvTax As DataView
        Dim BaseValue As Decimal
        Public ReadOnlyItem As Boolean
        Private HistoryUsd As Decimal = 0
        Public TRM As Decimal ' Se agrega esta variable para incluir moneda extranjera en este frm
        Public FromFile As Boolean
        Friend WithEvents DsRolOpcion1 As Rol.dsRolOpcion
        Public MostrarCampoComision As Boolean
        Friend WithEvents ComboBoxPriceRef As ComboBox
        Friend WithEvents UscLabelPriceRef As IntegraMenuUserC.uscLabel
        Friend WithEvents ComboBoxPayMode As ComboBox
        Friend WithEvents UscLabel1 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtReferenceFareDIAN As TextBox
        Friend WithEvents lblReferenceFareDIAN As IntegraMenuUserC.uscLabel
        Friend WithEvents cboTipoIdentificacion As ComboBox
        Friend WithEvents UscLabel3 As IntegraMenuUserC.uscLabel
        Friend WithEvents UscLabel2 As IntegraMenuUserC.uscLabel
        Public WithEvents txtIdentificacion As TextBox
        Public CoinIata As String
        Public fromDA As Boolean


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
        Friend WithEvents lblFare As IntegraMenuUserC.uscLabel
        Friend WithEvents lblTotal As IntegraMenuUserC.uscLabel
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
        Friend WithEvents dgtsTaxes As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents dgtcTaxCode As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents dgtcTaxValue As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents cboPaymentMethod As System.Windows.Forms.ComboBox
        Friend WithEvents cboCards As System.Windows.Forms.ComboBox
        Friend WithEvents lblValue As IntegraMenuUserC.uscLabel
        Friend WithEvents Label7 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label8 As IntegraMenuUserC.uscLabel
        Friend WithEvents gbTaxes As System.Windows.Forms.GroupBox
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
        Friend WithEvents txtProductCode As System.Windows.Forms.TextBox
        Friend WithEvents lblNumber As IntegraMenuUserC.uscLabel
        Friend WithEvents cmdRemoveTax As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtAuthorization As System.Windows.Forms.TextBox
        Friend WithEvents lblautorizacion As IntegraMenuUserC.uscLabel
        Friend WithEvents Label3 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtnet As System.Windows.Forms.TextBox
        Friend WithEvents txtperc As System.Windows.Forms.TextBox
        Friend WithEvents Label5 As IntegraMenuUserC.uscLabel
        Friend WithEvents cmdNewCCard As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents imgListToolBar As System.Windows.Forms.ImageList
        Friend WithEvents dgtcCreditCardNumber As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents txtForeignFare As System.Windows.Forms.TextBox
        Friend WithEvents lblForeignFare As IntegraMenuUserC.uscLabel
        Friend WithEvents dgtcId As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents lblCodigoComision As IntegraMenuUserC.uscLabel
        Friend WithEvents cboCodigoComission As System.Windows.Forms.ComboBox
        Private loading As Boolean
        Private msgValidatetax As String = ""
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.components = New System.ComponentModel.Container()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmOtherProduct))
            Me.txtTotal = New System.Windows.Forms.TextBox()
            Me.txtFare = New System.Windows.Forms.TextBox()
            Me.lblFare = New IntegraMenuUserC.uscLabel()
            Me.lblTotal = New IntegraMenuUserC.uscLabel()
            Me.lblProducts = New IntegraMenuUserC.uscLabel()
            Me.lblSupplier = New IntegraMenuUserC.uscLabel()
            Me.cboProducts = New System.Windows.Forms.ComboBox()
            Me.cboSupplier = New System.Windows.Forms.ComboBox()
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
            Me.lblReferenceValue = New IntegraMenuUserC.uscLabel()
            Me.cboCostCenter = New System.Windows.Forms.ComboBox()
            Me.lblCCenter = New IntegraMenuUserC.uscLabel()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.GroupBox2 = New System.Windows.Forms.GroupBox()
            Me.cboTipoIdentificacion = New System.Windows.Forms.ComboBox()
            Me.UscLabel3 = New IntegraMenuUserC.uscLabel()
            Me.UscLabel2 = New IntegraMenuUserC.uscLabel()
            Me.txtIdentificacion = New System.Windows.Forms.TextBox()
            Me.txtReferenceFareDIAN = New System.Windows.Forms.TextBox()
            Me.lblReferenceFareDIAN = New IntegraMenuUserC.uscLabel()
            Me.ComboBoxPriceRef = New System.Windows.Forms.ComboBox()
            Me.UscLabelPriceRef = New IntegraMenuUserC.uscLabel()
            Me.lblForeignFare = New IntegraMenuUserC.uscLabel()
            Me.txtForeignFare = New System.Windows.Forms.TextBox()
            Me.txtProductCode = New System.Windows.Forms.TextBox()
            Me.lblPaxLastName = New IntegraMenuUserC.uscLabel()
            Me.txtPaxLName = New System.Windows.Forms.TextBox()
            Me.txtPaxFname = New System.Windows.Forms.TextBox()
            Me.lblPaxName = New IntegraMenuUserC.uscLabel()
            Me.gbTaxes = New System.Windows.Forms.GroupBox()
            Me.Label5 = New IntegraMenuUserC.uscLabel()
            Me.txtperc = New System.Windows.Forms.TextBox()
            Me.Label3 = New IntegraMenuUserC.uscLabel()
            Me.txtnet = New System.Windows.Forms.TextBox()
            Me.cmdRemoveTax = New IntegraMenuUserC.uscIntegraBoton()
            Me.Label8 = New IntegraMenuUserC.uscLabel()
            Me.Label7 = New IntegraMenuUserC.uscLabel()
            Me.cboTaxes = New System.Windows.Forms.ComboBox()
            Me.cmdAddTax = New IntegraMenuUserC.uscIntegraBoton()
            Me.txtTaxValue = New System.Windows.Forms.TextBox()
            Me.lblNumber = New IntegraMenuUserC.uscLabel()
            Me.Label4 = New IntegraMenuUserC.uscLabel()
            Me.dtpReasonDate = New System.Windows.Forms.DateTimePicker()
            Me.lblCodigoComision = New IntegraMenuUserC.uscLabel()
            Me.cboCodigoComission = New System.Windows.Forms.ComboBox()
            Me.gbPayments = New System.Windows.Forms.GroupBox()
            Me.ComboBoxPayMode = New System.Windows.Forms.ComboBox()
            Me.UscLabel1 = New IntegraMenuUserC.uscLabel()
            Me.lblautorizacion = New IntegraMenuUserC.uscLabel()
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
            Me.grdPayment = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
            Me.dgtcPaymentMethod = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.dgtcValue = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.dgtcCreditCardNumber = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.dgtcVoucher = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.cboPaymentMethod = New System.Windows.Forms.ComboBox()
            Me.cmdNewCCard = New IntegraMenuUserC.uscIntegraBoton()
            Me.imgListToolBar = New System.Windows.Forms.ImageList(Me.components)
            Me.cmdOk = New IntegraMenuUserC.uscIntegraBoton()
            Me.cmdCancel = New IntegraMenuUserC.uscIntegraBoton()
            Me.DsRolOpcion1 = New Rol.dsRolOpcion()
            CType(Me.grdTaxes, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.GroupBox1.SuspendLayout()
            Me.GroupBox2.SuspendLayout()
            Me.gbTaxes.SuspendLayout()
            Me.gbPayments.SuspendLayout()
            CType(Me.grdPayment, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.DsRolOpcion1, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.SuspendLayout()
            '
            'txtTotal
            '
            Me.txtTotal.Location = New System.Drawing.Point(365, 30)
            Me.txtTotal.Margin = New System.Windows.Forms.Padding(2)
            Me.txtTotal.Name = "txtTotal"
            Me.txtTotal.ReadOnly = True
            Me.txtTotal.Size = New System.Drawing.Size(76, 20)
            Me.txtTotal.TabIndex = 37
            Me.txtTotal.Text = "0"
            Me.txtTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'txtFare
            '
            Me.txtFare.Location = New System.Drawing.Point(86, 30)
            Me.txtFare.Margin = New System.Windows.Forms.Padding(2)
            Me.txtFare.Name = "txtFare"
            Me.txtFare.Size = New System.Drawing.Size(68, 20)
            Me.txtFare.TabIndex = 4
            Me.txtFare.Text = "0"
            Me.txtFare.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'lblFare
            '
            Me.lblFare.AutoSize = True
            Me.lblFare.Location = New System.Drawing.Point(88, 11)
            Me.lblFare.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lblFare.Name = "lblFare"
            Me.lblFare.Size = New System.Drawing.Size(34, 13)
            Me.lblFare.TabIndex = 4
            Me.lblFare.Text = "Tarifa"
            '
            'lblTotal
            '
            Me.lblTotal.AutoSize = True
            Me.lblTotal.Location = New System.Drawing.Point(363, 11)
            Me.lblTotal.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lblTotal.Name = "lblTotal"
            Me.lblTotal.Size = New System.Drawing.Size(31, 13)
            Me.lblTotal.TabIndex = 5
            Me.lblTotal.Text = "Total"
            '
            'lblProducts
            '
            Me.lblProducts.AutoSize = True
            Me.lblProducts.Location = New System.Drawing.Point(6, 23)
            Me.lblProducts.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lblProducts.Name = "lblProducts"
            Me.lblProducts.Size = New System.Drawing.Size(53, 13)
            Me.lblProducts.TabIndex = 8
            Me.lblProducts.Text = "Producto:"
            '
            'lblSupplier
            '
            Me.lblSupplier.AutoSize = True
            Me.lblSupplier.Location = New System.Drawing.Point(260, 23)
            Me.lblSupplier.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lblSupplier.Name = "lblSupplier"
            Me.lblSupplier.Size = New System.Drawing.Size(59, 13)
            Me.lblSupplier.TabIndex = 9
            Me.lblSupplier.Text = "Proveedor:"
            '
            'cboProducts
            '
            Me.cboProducts.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboProducts.DropDownWidth = 300
            Me.cboProducts.Location = New System.Drawing.Point(62, 20)
            Me.cboProducts.Margin = New System.Windows.Forms.Padding(2)
            Me.cboProducts.Name = "cboProducts"
            Me.cboProducts.Size = New System.Drawing.Size(188, 21)
            Me.cboProducts.TabIndex = 1
            '
            'cboSupplier
            '
            Me.cboSupplier.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboSupplier.DropDownWidth = 230
            Me.cboSupplier.Location = New System.Drawing.Point(332, 20)
            Me.cboSupplier.Margin = New System.Windows.Forms.Padding(2)
            Me.cboSupplier.Name = "cboSupplier"
            Me.cboSupplier.Size = New System.Drawing.Size(188, 21)
            Me.cboSupplier.TabIndex = 2
            '
            'grdTaxes
            '
            Me.grdTaxes.AllowSorting = False
            Me.grdTaxes.CaptionText = "Impuestos"
            Me.grdTaxes.CaptionVisible = False
            Me.grdTaxes.DataMember = ""
            Me.grdTaxes.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdTaxes.Location = New System.Drawing.Point(290, 15)
            Me.grdTaxes.Margin = New System.Windows.Forms.Padding(2)
            Me.grdTaxes.Name = "grdTaxes"
            Me.grdTaxes.ReadOnly = True
            Me.grdTaxes.Size = New System.Drawing.Size(232, 106)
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
            Me.txtReferenceValue.Location = New System.Drawing.Point(94, 210)
            Me.txtReferenceValue.Margin = New System.Windows.Forms.Padding(2)
            Me.txtReferenceValue.Name = "txtReferenceValue"
            Me.txtReferenceValue.Size = New System.Drawing.Size(145, 20)
            Me.txtReferenceValue.TabIndex = 11
            Me.txtReferenceValue.Text = "0"
            Me.txtReferenceValue.Visible = False
            '
            'cboEmployeeId
            '
            Me.cboEmployeeId.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboEmployeeId.DropDownWidth = 300
            Me.cboEmployeeId.Location = New System.Drawing.Point(6, 153)
            Me.cboEmployeeId.Margin = New System.Windows.Forms.Padding(2)
            Me.cboEmployeeId.Name = "cboEmployeeId"
            Me.cboEmployeeId.Size = New System.Drawing.Size(116, 21)
            Me.cboEmployeeId.TabIndex = 9
            '
            'cboReasonCode
            '
            Me.cboReasonCode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboReasonCode.DropDownWidth = 300
            Me.cboReasonCode.Location = New System.Drawing.Point(273, 153)
            Me.cboReasonCode.Margin = New System.Windows.Forms.Padding(2)
            Me.cboReasonCode.Name = "cboReasonCode"
            Me.cboReasonCode.Size = New System.Drawing.Size(121, 21)
            Me.cboReasonCode.TabIndex = 8
            'Me.cboReasonCode.Visible = False
            '
            'Label1
            '
            Me.Label1.AutoSize = True
            Me.Label1.Location = New System.Drawing.Point(4, 131)
            Me.Label1.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(81, 13)
            Me.Label1.TabIndex = 17
            Me.Label1.Text = "Id de Empleado"
            '
            'Label2
            '
            Me.Label2.AutoSize = True
            Me.Label2.Location = New System.Drawing.Point(280, 131)
            Me.Label2.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(79, 13)
            Me.Label2.TabIndex = 18
            Me.Label2.Text = "Razón de Viaje"
            '
            'lblReferenceValue
            '
            Me.lblReferenceValue.AutoSize = True
            Me.lblReferenceValue.Location = New System.Drawing.Point(75, 192)
            Me.lblReferenceValue.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lblReferenceValue.Name = "lblReferenceValue"
            Me.lblReferenceValue.Size = New System.Drawing.Size(104, 13)
            Me.lblReferenceValue.TabIndex = 19
            Me.lblReferenceValue.Text = "Tarifa de Referencia"
            Me.lblReferenceValue.Visible = False
            '
            'cboCostCenter
            '
            Me.cboCostCenter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboCostCenter.DropDownWidth = 300
            Me.cboCostCenter.Location = New System.Drawing.Point(131, 153)
            Me.cboCostCenter.Margin = New System.Windows.Forms.Padding(2)
            Me.cboCostCenter.Name = "cboCostCenter"
            Me.cboCostCenter.Size = New System.Drawing.Size(138, 21)
            Me.cboCostCenter.TabIndex = 10
            '
            'lblCCenter
            '
            Me.lblCCenter.AutoSize = True
            Me.lblCCenter.Location = New System.Drawing.Point(129, 131)
            Me.lblCCenter.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lblCCenter.Name = "lblCCenter"
            Me.lblCCenter.Size = New System.Drawing.Size(62, 13)
            Me.lblCCenter.TabIndex = 21
            Me.lblCCenter.Text = "C. de Costo"
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.cboProducts)
            Me.GroupBox1.Controls.Add(Me.cboSupplier)
            Me.GroupBox1.Controls.Add(Me.lblProducts)
            Me.GroupBox1.Controls.Add(Me.lblSupplier)
            Me.GroupBox1.Location = New System.Drawing.Point(3, 2)
            Me.GroupBox1.Margin = New System.Windows.Forms.Padding(2)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Padding = New System.Windows.Forms.Padding(2)
            Me.GroupBox1.Size = New System.Drawing.Size(535, 54)
            Me.GroupBox1.TabIndex = 22
            Me.GroupBox1.TabStop = False
            Me.GroupBox1.Text = "Producto"
            '
            'GroupBox2
            '
            Me.GroupBox2.Controls.Add(Me.cboTipoIdentificacion)
            Me.GroupBox2.Controls.Add(Me.UscLabel3)
            Me.GroupBox2.Controls.Add(Me.UscLabel2)
            Me.GroupBox2.Controls.Add(Me.txtIdentificacion)
            Me.GroupBox2.Controls.Add(Me.txtReferenceFareDIAN)
            Me.GroupBox2.Controls.Add(Me.lblReferenceFareDIAN)
            Me.GroupBox2.Controls.Add(Me.ComboBoxPriceRef)
            Me.GroupBox2.Controls.Add(Me.UscLabelPriceRef)
            Me.GroupBox2.Controls.Add(Me.lblForeignFare)
            Me.GroupBox2.Controls.Add(Me.txtForeignFare)
            Me.GroupBox2.Controls.Add(Me.txtProductCode)
            Me.GroupBox2.Controls.Add(Me.lblPaxLastName)
            Me.GroupBox2.Controls.Add(Me.txtPaxLName)
            Me.GroupBox2.Controls.Add(Me.txtPaxFname)
            Me.GroupBox2.Controls.Add(Me.lblPaxName)
            Me.GroupBox2.Controls.Add(Me.gbTaxes)
            Me.GroupBox2.Controls.Add(Me.txtFare)
            Me.GroupBox2.Controls.Add(Me.lblFare)
            Me.GroupBox2.Controls.Add(Me.lblTotal)
            Me.GroupBox2.Controls.Add(Me.lblNumber)
            Me.GroupBox2.Controls.Add(Me.txtTotal)
            Me.GroupBox2.Controls.Add(Me.txtReferenceValue)
            Me.GroupBox2.Controls.Add(Me.cboEmployeeId)
            Me.GroupBox2.Controls.Add(Me.cboReasonCode)
            Me.GroupBox2.Controls.Add(Me.Label1)
            Me.GroupBox2.Controls.Add(Me.Label2)
            Me.GroupBox2.Controls.Add(Me.lblReferenceValue)
            Me.GroupBox2.Controls.Add(Me.cboCostCenter)
            Me.GroupBox2.Controls.Add(Me.lblCCenter)
            Me.GroupBox2.Controls.Add(Me.Label4)
            Me.GroupBox2.Controls.Add(Me.dtpReasonDate)
            Me.GroupBox2.Controls.Add(Me.lblCodigoComision)
            Me.GroupBox2.Controls.Add(Me.cboCodigoComission)
            Me.GroupBox2.Location = New System.Drawing.Point(3, 58)
            Me.GroupBox2.Margin = New System.Windows.Forms.Padding(2)
            Me.GroupBox2.Name = "GroupBox2"
            Me.GroupBox2.Padding = New System.Windows.Forms.Padding(2)
            Me.GroupBox2.Size = New System.Drawing.Size(535, 280)
            Me.GroupBox2.TabIndex = 23
            Me.GroupBox2.TabStop = False
            '
            'cboTipoIdentificacion
            '
            Me.cboTipoIdentificacion.DropDownWidth = 300
            Me.cboTipoIdentificacion.Items.AddRange(New Object() {"CC", "PA", "CE", "NIT", "TI", "TR", "NUIP", "RN", "TE", "TDE"})
            Me.cboTipoIdentificacion.Location = New System.Drawing.Point(101, 100)
            Me.cboTipoIdentificacion.Margin = New System.Windows.Forms.Padding(2)
            Me.cboTipoIdentificacion.Name = "cboTipoIdentificacion"
            Me.cboTipoIdentificacion.Size = New System.Drawing.Size(96, 21)
            Me.cboTipoIdentificacion.TabIndex = 71
            '
            'UscLabel3
            '
            Me.UscLabel3.AutoSize = True
            Me.UscLabel3.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.UscLabel3.Location = New System.Drawing.Point(10, 103)
            Me.UscLabel3.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.UscLabel3.Name = "UscLabel3"
            Me.UscLabel3.Size = New System.Drawing.Size(93, 13)
            Me.UscLabel3.TabIndex = 70
            Me.UscLabel3.Text = "Tipo identificación"
            '
            'UscLabel2
            '
            Me.UscLabel2.AutoSize = True
            Me.UscLabel2.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.UscLabel2.Location = New System.Drawing.Point(206, 103)
            Me.UscLabel2.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.UscLabel2.Name = "UscLabel2"
            Me.UscLabel2.Size = New System.Drawing.Size(114, 13)
            Me.UscLabel2.TabIndex = 69
            Me.UscLabel2.Text = "Identificación Pasajero"
            '
            'txtIdentificacion
            '
            Me.txtIdentificacion.Location = New System.Drawing.Point(324, 99)
            Me.txtIdentificacion.Margin = New System.Windows.Forms.Padding(2)
            Me.txtIdentificacion.MaxLength = 30
            Me.txtIdentificacion.Name = "txtIdentificacion"
            Me.txtIdentificacion.Size = New System.Drawing.Size(100, 20)
            Me.txtIdentificacion.TabIndex = 68
            '
            'txtReferenceFareDIAN
            '
            Me.txtReferenceFareDIAN.Location = New System.Drawing.Point(262, 30)
            Me.txtReferenceFareDIAN.Margin = New System.Windows.Forms.Padding(1)
            Me.txtReferenceFareDIAN.MaxLength = 12
            Me.txtReferenceFareDIAN.Name = "txtReferenceFareDIAN"
            Me.txtReferenceFareDIAN.Size = New System.Drawing.Size(96, 20)
            Me.txtReferenceFareDIAN.TabIndex = 67
            Me.txtReferenceFareDIAN.Text = "0"
            Me.txtReferenceFareDIAN.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'lblReferenceFareDIAN
            '
            Me.lblReferenceFareDIAN.AutoSize = True
            Me.lblReferenceFareDIAN.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblReferenceFareDIAN.Location = New System.Drawing.Point(260, 11)
            Me.lblReferenceFareDIAN.Margin = New System.Windows.Forms.Padding(1, 0, 1, 0)
            Me.lblReferenceFareDIAN.Name = "lblReferenceFareDIAN"
            Me.lblReferenceFareDIAN.Size = New System.Drawing.Size(92, 13)
            Me.lblReferenceFareDIAN.TabIndex = 66
            Me.lblReferenceFareDIAN.Text = "Precio Referencia"
            '
            'ComboBoxPriceRef
            '
            Me.ComboBoxPriceRef.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.ComboBoxPriceRef.DropDownWidth = 300
            Me.ComboBoxPriceRef.Location = New System.Drawing.Point(446, 30)
            Me.ComboBoxPriceRef.Margin = New System.Windows.Forms.Padding(2)
            Me.ComboBoxPriceRef.Name = "ComboBoxPriceRef"
            Me.ComboBoxPriceRef.Size = New System.Drawing.Size(84, 21)
            Me.ComboBoxPriceRef.TabIndex = 6
            Me.ComboBoxPriceRef.Visible = False
            '
            'UscLabelPriceRef
            '
            Me.UscLabelPriceRef.AutoSize = True
            Me.UscLabelPriceRef.Location = New System.Drawing.Point(446, 11)
            Me.UscLabelPriceRef.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.UscLabelPriceRef.Name = "UscLabelPriceRef"
            Me.UscLabelPriceRef.Size = New System.Drawing.Size(84, 13)
            Me.UscLabelPriceRef.TabIndex = 65
            Me.UscLabelPriceRef.Text = "Tipo Precio Ref."
            Me.UscLabelPriceRef.Visible = False
            '
            'lblForeignFare
            '
            Me.lblForeignFare.AutoSize = True
            Me.lblForeignFare.Location = New System.Drawing.Point(160, 11)
            Me.lblForeignFare.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lblForeignFare.Name = "lblForeignFare"
            Me.lblForeignFare.Size = New System.Drawing.Size(96, 13)
            Me.lblForeignFare.TabIndex = 38
            Me.lblForeignFare.Text = "Moneda Extranjera"
            '
            'txtForeignFare
            '
            Me.txtForeignFare.Enabled = False
            Me.txtForeignFare.Location = New System.Drawing.Point(162, 30)
            Me.txtForeignFare.Margin = New System.Windows.Forms.Padding(2)
            Me.txtForeignFare.Name = "txtForeignFare"
            Me.txtForeignFare.Size = New System.Drawing.Size(96, 20)
            Me.txtForeignFare.TabIndex = 5
            Me.txtForeignFare.Text = "0"
            Me.txtForeignFare.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'txtProductCode
            '
            Me.txtProductCode.Location = New System.Drawing.Point(6, 30)
            Me.txtProductCode.Margin = New System.Windows.Forms.Padding(2)
            Me.txtProductCode.MaxLength = 60
            Me.txtProductCode.Name = "txtProductCode"
            Me.txtProductCode.Size = New System.Drawing.Size(76, 20)
            Me.txtProductCode.TabIndex = 3
            '
            'lblPaxLastName
            '
            Me.lblPaxLastName.AutoSize = True
            Me.lblPaxLastName.Location = New System.Drawing.Point(7, 52)
            Me.lblPaxLastName.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lblPaxLastName.Name = "lblPaxLastName"
            Me.lblPaxLastName.Size = New System.Drawing.Size(49, 13)
            Me.lblPaxLastName.TabIndex = 35
            Me.lblPaxLastName.Text = "Apellidos"
            '
            'txtPaxLName
            '
            Me.txtPaxLName.Location = New System.Drawing.Point(6, 70)
            Me.txtPaxLName.Margin = New System.Windows.Forms.Padding(2)
            Me.txtPaxLName.Name = "txtPaxLName"
            Me.txtPaxLName.Size = New System.Drawing.Size(211, 20)
            Me.txtPaxLName.TabIndex = 6
            '
            'txtPaxFname
            '
            Me.txtPaxFname.Location = New System.Drawing.Point(241, 70)
            Me.txtPaxFname.Margin = New System.Windows.Forms.Padding(2)
            Me.txtPaxFname.Name = "txtPaxFname"
            Me.txtPaxFname.Size = New System.Drawing.Size(211, 20)
            Me.txtPaxFname.TabIndex = 7
            '
            'lblPaxName
            '
            Me.lblPaxName.AutoSize = True
            Me.lblPaxName.Location = New System.Drawing.Point(238, 52)
            Me.lblPaxName.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lblPaxName.Name = "lblPaxName"
            Me.lblPaxName.Size = New System.Drawing.Size(49, 13)
            Me.lblPaxName.TabIndex = 32
            Me.lblPaxName.Text = "Nombres"
            '
            'gbTaxes
            '
            Me.gbTaxes.Controls.Add(Me.Label5)
            Me.gbTaxes.Controls.Add(Me.txtperc)
            Me.gbTaxes.Controls.Add(Me.Label3)
            Me.gbTaxes.Controls.Add(Me.txtnet)
            Me.gbTaxes.Controls.Add(Me.cmdRemoveTax)
            Me.gbTaxes.Controls.Add(Me.Label8)
            Me.gbTaxes.Controls.Add(Me.Label7)
            Me.gbTaxes.Controls.Add(Me.cboTaxes)
            Me.gbTaxes.Controls.Add(Me.grdTaxes)
            Me.gbTaxes.Controls.Add(Me.cmdAddTax)
            Me.gbTaxes.Controls.Add(Me.txtTaxValue)
            Me.gbTaxes.Location = New System.Drawing.Point(4, 176)
            Me.gbTaxes.Margin = New System.Windows.Forms.Padding(2)
            Me.gbTaxes.Name = "gbTaxes"
            Me.gbTaxes.Padding = New System.Windows.Forms.Padding(2)
            Me.gbTaxes.Size = New System.Drawing.Size(526, 126)
            Me.gbTaxes.TabIndex = 31
            Me.gbTaxes.TabStop = False
            '
            'Label5
            '
            Me.Label5.AutoSize = True
            Me.Label5.Location = New System.Drawing.Point(1, 39)
            Me.Label5.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label5.Name = "Label5"
            Me.Label5.Size = New System.Drawing.Size(30, 13)
            Me.Label5.TabIndex = 37
            Me.Label5.Text = "Neto"
            '
            'txtperc
            '
            Me.txtperc.Location = New System.Drawing.Point(119, 59)
            Me.txtperc.Margin = New System.Windows.Forms.Padding(2)
            Me.txtperc.MaxLength = 20
            Me.txtperc.Name = "txtperc"
            Me.txtperc.Size = New System.Drawing.Size(56, 20)
            Me.txtperc.TabIndex = 15
            Me.txtperc.Text = "0"
            Me.txtperc.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'Label3
            '
            Me.Label3.AutoSize = True
            Me.Label3.Location = New System.Drawing.Point(117, 39)
            Me.Label3.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label3.Name = "Label3"
            Me.Label3.Size = New System.Drawing.Size(15, 13)
            Me.Label3.TabIndex = 35
            Me.Label3.Text = "%"
            '
            'txtnet
            '
            Me.txtnet.Location = New System.Drawing.Point(2, 59)
            Me.txtnet.Margin = New System.Windows.Forms.Padding(2)
            Me.txtnet.MaxLength = 12
            Me.txtnet.Name = "txtnet"
            Me.txtnet.Size = New System.Drawing.Size(97, 20)
            Me.txtnet.TabIndex = 14
            Me.txtnet.Text = "0"
            Me.txtnet.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'cmdRemoveTax
            '
            Me.cmdRemoveTax.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.cmdRemoveTax.Location = New System.Drawing.Point(205, 84)
            Me.cmdRemoveTax.Margin = New System.Windows.Forms.Padding(2)
            Me.cmdRemoveTax.Name = "cmdRemoveTax"
            Me.cmdRemoveTax.Size = New System.Drawing.Size(75, 20)
            Me.cmdRemoveTax.TabIndex = 18
            Me.cmdRemoveTax.Text = "Eliminar"
            Me.cmdRemoveTax.UseVisualStyleBackColor = False
            '
            'Label8
            '
            Me.Label8.AutoSize = True
            Me.Label8.Location = New System.Drawing.Point(1, 89)
            Me.Label8.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label8.Name = "Label8"
            Me.Label8.Size = New System.Drawing.Size(31, 13)
            Me.Label8.TabIndex = 33
            Me.Label8.Text = "Valor"
            '
            'Label7
            '
            Me.Label7.AutoSize = True
            Me.Label7.Location = New System.Drawing.Point(1, 14)
            Me.Label7.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label7.Name = "Label7"
            Me.Label7.Size = New System.Drawing.Size(50, 13)
            Me.Label7.TabIndex = 32
            Me.Label7.Text = "Impuesto"
            '
            'cboTaxes
            '
            Me.cboTaxes.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboTaxes.Location = New System.Drawing.Point(74, 12)
            Me.cboTaxes.Margin = New System.Windows.Forms.Padding(2)
            Me.cboTaxes.Name = "cboTaxes"
            Me.cboTaxes.Size = New System.Drawing.Size(207, 21)
            Me.cboTaxes.TabIndex = 13
            '
            'cmdAddTax
            '
            Me.cmdAddTax.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.cmdAddTax.Location = New System.Drawing.Point(205, 57)
            Me.cmdAddTax.Margin = New System.Windows.Forms.Padding(2)
            Me.cmdAddTax.Name = "cmdAddTax"
            Me.cmdAddTax.Size = New System.Drawing.Size(75, 20)
            Me.cmdAddTax.TabIndex = 17
            Me.cmdAddTax.Text = "Agregar"
            Me.cmdAddTax.UseVisualStyleBackColor = False
            '
            'txtTaxValue
            '
            Me.txtTaxValue.Location = New System.Drawing.Point(50, 86)
            Me.txtTaxValue.Margin = New System.Windows.Forms.Padding(2)
            Me.txtTaxValue.MaxLength = 20
            Me.txtTaxValue.Name = "txtTaxValue"
            Me.txtTaxValue.Size = New System.Drawing.Size(126, 20)
            Me.txtTaxValue.TabIndex = 16
            Me.txtTaxValue.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'lblNumber
            '
            Me.lblNumber.AutoSize = True
            Me.lblNumber.Location = New System.Drawing.Point(4, 11)
            Me.lblNumber.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lblNumber.Name = "lblNumber"
            Me.lblNumber.Size = New System.Drawing.Size(63, 13)
            Me.lblNumber.TabIndex = 6
            Me.lblNumber.Text = "Descripción"
            '
            'Label4
            '
            Me.Label4.AutoSize = True
            Me.Label4.Location = New System.Drawing.Point(6, 194)
            Me.Label4.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label4.Name = "Label4"
            Me.Label4.Size = New System.Drawing.Size(95, 13)
            Me.Label4.TabIndex = 36
            Me.Label4.Text = "Fecha de Reserva"
            Me.Label4.Visible = False
            '
            'dtpReasonDate
            '
            Me.dtpReasonDate.CustomFormat = "dd/MM/yyyy"
            Me.dtpReasonDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpReasonDate.Location = New System.Drawing.Point(8, 210)
            Me.dtpReasonDate.Margin = New System.Windows.Forms.Padding(2)
            Me.dtpReasonDate.Name = "dtpReasonDate"
            Me.dtpReasonDate.Size = New System.Drawing.Size(80, 20)
            Me.dtpReasonDate.TabIndex = 12
            Me.dtpReasonDate.Visible = False
            '
            'lblCodigoComision
            '
            Me.lblCodigoComision.AutoSize = True
            Me.lblCodigoComision.Location = New System.Drawing.Point(401, 131)
            Me.lblCodigoComision.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lblCodigoComision.Name = "lblCodigoComision"
            Me.lblCodigoComision.Size = New System.Drawing.Size(85, 13)
            Me.lblCodigoComision.TabIndex = 63
            Me.lblCodigoComision.Text = "Código Comisión"
            '
            'cboCodigoComission
            '
            Me.cboCodigoComission.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboCodigoComission.Location = New System.Drawing.Point(401, 153)
            Me.cboCodigoComission.Margin = New System.Windows.Forms.Padding(2)
            Me.cboCodigoComission.Name = "cboCodigoComission"
            Me.cboCodigoComission.Size = New System.Drawing.Size(102, 21)
            Me.cboCodigoComission.TabIndex = 62
            '
            'gbPayments
            '
            Me.gbPayments.Controls.Add(Me.ComboBoxPayMode)
            Me.gbPayments.Controls.Add(Me.UscLabel1)
            Me.gbPayments.Controls.Add(Me.lblautorizacion)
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
            Me.gbPayments.Controls.Add(Me.grdPayment)
            Me.gbPayments.Controls.Add(Me.cboPaymentMethod)
            Me.gbPayments.Controls.Add(Me.cmdNewCCard)
            Me.gbPayments.Location = New System.Drawing.Point(3, 369)
            Me.gbPayments.Margin = New System.Windows.Forms.Padding(2)
            Me.gbPayments.Name = "gbPayments"
            Me.gbPayments.Padding = New System.Windows.Forms.Padding(2)
            Me.gbPayments.Size = New System.Drawing.Size(535, 195)
            Me.gbPayments.TabIndex = 24
            Me.gbPayments.TabStop = False
            Me.gbPayments.Text = "Pagos"
            '
            'ComboBoxPayMode
            '
            Me.ComboBoxPayMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.ComboBoxPayMode.Location = New System.Drawing.Point(6, 167)
            Me.ComboBoxPayMode.Margin = New System.Windows.Forms.Padding(2)
            Me.ComboBoxPayMode.Name = "ComboBoxPayMode"
            Me.ComboBoxPayMode.Size = New System.Drawing.Size(138, 21)
            Me.ComboBoxPayMode.TabIndex = 49
            Me.ComboBoxPayMode.Visible = False
            '
            'UscLabel1
            '
            Me.UscLabel1.AutoSize = True
            Me.UscLabel1.Location = New System.Drawing.Point(4, 144)
            Me.UscLabel1.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.UscLabel1.Name = "UscLabel1"
            Me.UscLabel1.Size = New System.Drawing.Size(79, 13)
            Me.UscLabel1.TabIndex = 48
            Me.UscLabel1.Text = "Medio de Pago"
            Me.UscLabel1.Visible = False
            '
            'lblautorizacion
            '
            Me.lblautorizacion.AutoSize = True
            Me.lblautorizacion.Location = New System.Drawing.Point(214, 93)
            Me.lblautorizacion.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lblautorizacion.Name = "lblautorizacion"
            Me.lblautorizacion.Size = New System.Drawing.Size(65, 13)
            Me.lblautorizacion.TabIndex = 13
            Me.lblautorizacion.Text = "Autorización"
            '
            'txtAuthorization
            '
            Me.txtAuthorization.Enabled = False
            Me.txtAuthorization.Location = New System.Drawing.Point(214, 115)
            Me.txtAuthorization.Margin = New System.Windows.Forms.Padding(2)
            Me.txtAuthorization.Name = "txtAuthorization"
            Me.txtAuthorization.Size = New System.Drawing.Size(66, 20)
            Me.txtAuthorization.TabIndex = 24
            '
            'lblVoucher
            '
            Me.lblVoucher.AutoSize = True
            Me.lblVoucher.Location = New System.Drawing.Point(160, 93)
            Me.lblVoucher.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lblVoucher.Name = "lblVoucher"
            Me.lblVoucher.Size = New System.Drawing.Size(47, 13)
            Me.lblVoucher.TabIndex = 10
            Me.lblVoucher.Text = "Voucher"
            '
            'txtVoucher
            '
            Me.txtVoucher.Enabled = False
            Me.txtVoucher.Location = New System.Drawing.Point(162, 115)
            Me.txtVoucher.Margin = New System.Windows.Forms.Padding(2)
            Me.txtVoucher.Name = "txtVoucher"
            Me.txtVoucher.Size = New System.Drawing.Size(44, 20)
            Me.txtVoucher.TabIndex = 23
            '
            'txtCardType
            '
            Me.txtCardType.Enabled = False
            Me.txtCardType.Location = New System.Drawing.Point(6, 115)
            Me.txtCardType.Margin = New System.Windows.Forms.Padding(2)
            Me.txtCardType.Name = "txtCardType"
            Me.txtCardType.Size = New System.Drawing.Size(121, 20)
            Me.txtCardType.TabIndex = 21
            '
            'lblCards
            '
            Me.lblCards.AutoSize = True
            Me.lblCards.Location = New System.Drawing.Point(4, 67)
            Me.lblCards.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lblCards.Name = "lblCards"
            Me.lblCards.Size = New System.Drawing.Size(40, 13)
            Me.lblCards.TabIndex = 7
            Me.lblCards.Text = "Tarjeta"
            '
            'cmdAddPayment
            '
            Me.cmdAddPayment.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.cmdAddPayment.Location = New System.Drawing.Point(208, 39)
            Me.cmdAddPayment.Margin = New System.Windows.Forms.Padding(2)
            Me.cmdAddPayment.Name = "cmdAddPayment"
            Me.cmdAddPayment.Size = New System.Drawing.Size(75, 20)
            Me.cmdAddPayment.TabIndex = 25
            Me.cmdAddPayment.Text = "Agregar"
            Me.cmdAddPayment.UseVisualStyleBackColor = False
            '
            'lblValue
            '
            Me.lblValue.AutoSize = True
            Me.lblValue.Location = New System.Drawing.Point(144, 18)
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
            Me.cboCards.Location = New System.Drawing.Point(7, 88)
            Me.cboCards.Margin = New System.Windows.Forms.Padding(2)
            Me.cboCards.Name = "cboCards"
            Me.cboCards.Size = New System.Drawing.Size(131, 21)
            Me.cboCards.TabIndex = 22
            '
            'txtPaymentValue
            '
            Me.txtPaymentValue.Location = New System.Drawing.Point(146, 39)
            Me.txtPaymentValue.Margin = New System.Windows.Forms.Padding(2)
            Me.txtPaymentValue.Name = "txtPaymentValue"
            Me.txtPaymentValue.Size = New System.Drawing.Size(59, 20)
            Me.txtPaymentValue.TabIndex = 20
            Me.txtPaymentValue.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'lblPayment
            '
            Me.lblPayment.AutoSize = True
            Me.lblPayment.Location = New System.Drawing.Point(6, 19)
            Me.lblPayment.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lblPayment.Name = "lblPayment"
            Me.lblPayment.Size = New System.Drawing.Size(79, 13)
            Me.lblPayment.TabIndex = 2
            Me.lblPayment.Text = "Forma de Pago"
            '
            'grdPayment
            '
            Me.grdPayment.CaptionVisible = False
            Me.grdPayment.DataMember = ""
            Me.grdPayment.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdPayment.Location = New System.Drawing.Point(296, 19)
            Me.grdPayment.Margin = New System.Windows.Forms.Padding(2)
            Me.grdPayment.Name = "grdPayment"
            Me.grdPayment.Size = New System.Drawing.Size(232, 106)
            Me.grdPayment.TabIndex = 1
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
            Me.dgtcCreditCardNumber.Width = 75
            '
            'dgtcVoucher
            '
            Me.dgtcVoucher.Format = ""
            Me.dgtcVoucher.FormatInfo = Nothing
            Me.dgtcVoucher.HeaderText = "Confirmacion"
            Me.dgtcVoucher.NullText = ""
            Me.dgtcVoucher.Width = 70
            '
            'cboPaymentMethod
            '
            Me.cboPaymentMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboPaymentMethod.Location = New System.Drawing.Point(7, 39)
            Me.cboPaymentMethod.Margin = New System.Windows.Forms.Padding(2)
            Me.cboPaymentMethod.Name = "cboPaymentMethod"
            Me.cboPaymentMethod.Size = New System.Drawing.Size(131, 21)
            Me.cboPaymentMethod.TabIndex = 19
            '
            'cmdNewCCard
            '
            Me.cmdNewCCard.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.cmdNewCCard.ImageIndex = 4
            Me.cmdNewCCard.ImageList = Me.imgListToolBar
            Me.cmdNewCCard.Location = New System.Drawing.Point(131, 115)
            Me.cmdNewCCard.Margin = New System.Windows.Forms.Padding(2)
            Me.cmdNewCCard.Name = "cmdNewCCard"
            Me.cmdNewCCard.Size = New System.Drawing.Size(22, 24)
            Me.cmdNewCCard.TabIndex = 46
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
            'cmdOk
            '
            Me.cmdOk.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.cmdOk.Location = New System.Drawing.Point(360, 572)
            Me.cmdOk.Margin = New System.Windows.Forms.Padding(2)
            Me.cmdOk.Name = "cmdOk"
            Me.cmdOk.Size = New System.Drawing.Size(83, 20)
            Me.cmdOk.TabIndex = 26
            Me.cmdOk.Text = "Aceptar"
            Me.cmdOk.UseVisualStyleBackColor = False
            '
            'cmdCancel
            '
            Me.cmdCancel.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.cmdCancel.Location = New System.Drawing.Point(448, 572)
            Me.cmdCancel.Margin = New System.Windows.Forms.Padding(2)
            Me.cmdCancel.Name = "cmdCancel"
            Me.cmdCancel.Size = New System.Drawing.Size(83, 20)
            Me.cmdCancel.TabIndex = 27
            Me.cmdCancel.Text = "Cancelar"
            Me.cmdCancel.UseVisualStyleBackColor = False
            '
            'DsRolOpcion1
            '
            Me.DsRolOpcion1.DataSetName = "dsRolOpcion"
            Me.DsRolOpcion1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
            '
            'frmOtherProduct
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.ClientSize = New System.Drawing.Size(542, 596)
            Me.Controls.Add(Me.cmdCancel)
            Me.Controls.Add(Me.cmdOk)
            Me.Controls.Add(Me.GroupBox2)
            Me.Controls.Add(Me.GroupBox1)
            Me.Controls.Add(Me.gbPayments)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.Margin = New System.Windows.Forms.Padding(2)
            Me.Name = "frmOtherProduct"
            Me.Text = "Otros Productos"
            CType(Me.grdTaxes, System.ComponentModel.ISupportInitialize).EndInit()
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            Me.GroupBox2.ResumeLayout(False)
            Me.GroupBox2.PerformLayout()
            Me.gbTaxes.ResumeLayout(False)
            Me.gbTaxes.PerformLayout()
            Me.gbPayments.ResumeLayout(False)
            Me.gbPayments.PerformLayout()
            CType(Me.grdPayment, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.DsRolOpcion1, System.ComponentModel.ISupportInitialize).EndInit()
            Me.ResumeLayout(False)

        End Sub

#End Region
        Public Property TRMValue() As String
            Get
                Return Me.TRM
            End Get
            Set(ByVal Value As String)
                Me.TRM = Value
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

            'AddParameter("@bReasonCode", False, DbType.Boolean)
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
                    'cboCostCenter.DataSource = dsCExtendedProperties.Tables(intTables)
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
                    '    cboEmployeeId.DataSource = dsCExtendedProperties.Tables(intTables)
                    cboEmployeeId.DataSource = dsCExtendedProperties.Tables(1)
                    cboEmployeeId.DisplayMember = "EmpId"
                    cboEmployeeId.ValueMember = "ID"
                    cboEmployeeId.Refresh()
                    '    intTables += 1
                    'End If
                    AddHandler cboEmployeeId.SelectedIndexChanged, AddressOf cboEmployeeId_SelectedIndexChanged
                End If
                If bReasonCode Then
                    RemoveHandler cboReasonCode.SelectedIndexChanged, AddressOf cboReasonCode_SelectedIndexChanged
                    'If dsCExtendedProperties.Tables.Count > intTables Then
                    '    cboReasonCode.DataSource = dsCExtendedProperties.Tables(intTables)
                    cboReasonCode.DataSource = dsCExtendedProperties.Tables(2)
                    cboReasonCode.DisplayMember = "Description"
                    cboReasonCode.ValueMember = "ID"
                    cboReasonCode.Refresh()
                    cboReasonCode.Visible = True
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
        Private Sub LoadTPortionAirProduct()
            Call PopulateFileDetail()
            ' Call RefreshTaxes()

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
            gbTaxes.Enabled = False
            GroupBox2.Enabled = False
            cmdOk.Enabled = False
            ComboBoxPriceRef.Enabled = False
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
            If Integra_Base.GlobalVars.MblnisService Then
                UscLabel2.Text = "Número identificacion"
                Label2.Visible = False
                cboReasonCode.Visible = False
            Else
                UscLabel2.Text = "Identificación Pasajero"
                Label2.Visible = True
                cboReasonCode.Visible = True
            End If



            LoadCustomerCbo(bLoadReasonCode, bLoadCCenter, bLoadEmployeeId)

            If Not api.ExistTag("alkosto", "1") Then
                ComboBoxPriceRef.Enabled = False
            Else
                ComboBoxPriceRef.Enabled = True
            End If
            LoadSuppliers()
            LoadProducts()
            LoadPriceRef()
            LoadPayModes()
            If Me.FromFile Then
                Me.cboSupplier.Enabled = False
                Me.cboProducts.Enabled = False
            End If

            'If Not ReadOnlyItem Then
            LoadCboPaymentMethods()
            LoadTaxesAndAirports()
            loading = False
            RefreshTaxes()
            'End If

            PopulatePayments(0)
            POPULATETAXES()
            AssignExtendedProp()
            ValidateComissionCode()
            If Not Me.NewItem Then
                LoadTPortionAirProduct()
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
            '    UscLabel1.Visible = False
            'End If
        End Sub
        Private Sub LoadPriceRef()
            Dim da_price As New DataSet()
            Dim basict As New BasicTables.clsBasicTable With {
                .UdlFileName = gstrBackOfficeUDLName
            }
            da_price = basict.LoadPriceRef()
            ComboBoxPriceRef.DataSource = da_price.Tables(0)
            ComboBoxPriceRef.ValueMember = "id"
            ComboBoxPriceRef.DisplayMember = "Name"



        End Sub

        Private Function LoadTaxesAndAirports()
            Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
            odb.UDLFile = System.Environment.SystemDirectory & "/databasesconnections/" & gstrBackOfficeUDLName
            odb.SPName = "SP_LIST_TAXESANDAIRPORTS"
            odb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            oParams = New Collection
            AddParameter("@intTypeID", 0, DbType.Int64)
            AddParameter("@strName ", "", DbType.String)
            loading = True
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
                .GridColumnStyles(2).MappingName = "Id"
            End With
        End Function

        Private Function PopulateFileDetail()
            Dim drFileDetail() As DataRow
            drFileDetail = dsFile.Tables("Filedetails").Select("Element=" & mIntActualElement)
            txtFare.Text = drFileDetail(0).Item("Fare")
            txtFare.Text = Format(CDec(txtFare.Text), "###,###,###.00")
            txtTotal.Text = drFileDetail(0).Item("FareWithTaxes")
            txtTotal.Text = Format(CDec(txtTotal.Text), "###,###,###.00")


            txtPaxFname.Text = drFileDetail(0).Item("PaxFirstName")



            txtPaxLName.Text = drFileDetail(0).Item("PaxLastName")
            If Not IsDBNull(drFileDetail(0).Item("TipoIDentPax")) Then
                cboTipoIdentificacion.Text = drFileDetail(0).Item("TipoIDentPax")
            End If
            If Not IsDBNull(drFileDetail(0).Item("NumIdentPAX")) Then
                txtIdentificacion.Text = drFileDetail(0).Item("NumIdentPAX")
            End If


            txtProductCode.Text = drFileDetail(0).Item("AmadeusValidationValue")
            'incluyo el try porque puede que el producto vendido 
            'ya no exista
            Try
                cboSupplier.SelectedValue = drFileDetail(0).Item("SupplierId")
                cboProducts.SelectedValue = drFileDetail(0).Item("ProductID")
                'Vuelvo a asignar el proveedor porque al cambiar el producto se actualiza
                cboSupplier.SelectedValue = drFileDetail(0).Item("SupplierId")
                '     RemoveHandler cboProducts.SelectedIndexChanged, AddressOf cboProducts_SelectedIndexChanged
                ' AddHandler cboProducts.SelectedIndexChanged, AddressOf cboProducts_SelectedIndexChanged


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
                ComboBoxPriceRef.SelectedValue = drFileDetail(0).Item("PriceRefID")
            Else
                ComboBoxPriceRef.SelectedValue = 0
            End If

            If Not IsDBNull(drFileDetail(0).Item("ModesPayment")) Then
                ComboBoxPayMode.SelectedValue = drFileDetail(0).Item("ModesPayment")
            Else
                ComboBoxPayMode.SelectedValue = 0
            End If

            If txtReferenceValue.Enabled Then
                txtReferenceValue.Text = drFileDetail(0).Item("ReferenceValue")
                dtpReasonDate.Value = drFileDetail(0).Item("ReferenceDate")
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
                        dsFile.Tables("Filedetails").Rows(Me.ActualRow).Item("ReasonCodeDesc") = ""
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
                        'Se agrega validación de consulta del item 
                        If Not ReadOnlyItem Then
                            dsFile.Tables("Filedetails").Rows(Me.ActualRow).Item("CCostCenterId") = cboCostCenter.SelectedValue
                            dsFile.Tables("Filedetails").Rows(Me.ActualRow).Item("CostCenterDesc") = cboCostCenter.Text
                        End If
                    Else
                        If dsFile.Tables("Filedetails").Rows(Me.ActualRow).Item("CCostCenterId") = 0 Then
                            'Se agrega validación de consulta del item 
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
                        'Se agrega validación de consulta del item 
                        If Not ReadOnlyItem Then
                            dsFile.Tables("Filedetails").Rows(Me.ActualRow).Item("CEmyId") = cboEmployeeId.SelectedValue
                            dsFile.Tables("Filedetails").Rows(Me.ActualRow).Item("EmployeeIdDesc") = cboEmployeeId.Text
                        End If
                    Else
                        If dsFile.Tables("Filedetails").Rows(Me.ActualRow).Item("CEmyId") = 0 Then
                            'Se agrega validación de consulta del item 
                            If Not ReadOnlyItem Then
                                dsFile.Tables("Filedetails").Rows(Me.ActualRow).Item("CEmyId") = cboEmployeeId.SelectedValue
                                dsFile.Tables("Filedetails").Rows(Me.ActualRow).Item("EmployeeIdDesc") = cboEmployeeId.Text
                            End If
                        Else
                            Try
                                Me.cboEmployeeId.SelectedValue = dsFile.Tables("Filedetails").Rows(Me.ActualRow).Item("CEmyId")
                            Catch ex As Exception
                                MessageBox.Show("Empleado no cargado", "", MessageBoxButtons.OK, MessageBoxIcon.Error)
                            End Try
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
            If Not cboProducts.SelectedValue Is Nothing Then
                Dim dv As New DataView(dssuppliers.Tables(0), "ProductId=" & cboProducts.SelectedValue, "", DataViewRowState.CurrentRows)
                cboSupplier.DataSource = dv
                cboSupplier.DisplayMember = "Name"
                cboSupplier.ValueMember = "SupplierID"
            End If
        End Function

        Private Function RefreshTaxes()
            Dim drRows() As DataRow
            loading = True
            'If Me.NewItem Then
            If Not cboProducts.SelectedValue Is Nothing Then
                drRows = mdsProduct.Tables(SUBPRODUCTS).Select("ProductID=" & cboProducts.SelectedValue)

                If drRows.GetLength(0) > 0 Then
                    RemoveHandler cboTaxes.SelectedIndexChanged, AddressOf cboTaxes_SelectedIndexChanged
                    dvTax = New DataView(dsTaxesAndAirports.Tables(0), "Subproductid=" & drRows(0).Item("Id"), "", DataViewRowState.CurrentRows)
                    cboTaxes.DataSource = dvTax
                    cboTaxes.ValueMember = "AmadeusCode"
                    cboTaxes.DisplayMember = "Name"
                    AddHandler cboTaxes.SelectedIndexChanged, AddressOf cboTaxes_SelectedIndexChanged
                End If
            End If
            loading = False
            'End If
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
            Dim drPayment() As DataRow
            Dim TotalPayments As Decimal
            Try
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

                drPayment = dsFile.Tables("Payments").Select("Element=" & Me.ActualElement)
                For Each dr In drPayment
                    TotalPayments += dr.Item("Value")
                Next

                TotalPayments = TotalPayments + CDec(txtPaymentValue.Text)
                If CDec(txtTotal.Text) < TotalPayments Then
                    MessageBox.Show("Valor de total de pago supera el total del producto", "Pagos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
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

                'dr = dsFile.Tables("Payments").NewRow
                'dr.Item("Id") = dsFile.Tables("Payments").Rows.Count + 1
                dr.Item("PaymentMethodId") = cboPaymentMethod.SelectedValue
                dr.Item("PaymentMethodDesc") = cboPaymentMethod.Text
                dr.Item("FileDetailId") = Me.ActualElement
                dr.Item("Authorization") = txtAuthorization.Text
                dr.Item("Element") = Me.ActualElement
                dr.Item("Value") = CDec(txtPaymentValue.Text)
                dr.Item("VoucherNumber") = Voucher
                If CardId <> 0 Then dr.Item("CardId") = CardId
                dsFile.Tables("Payments").Rows.Add(dr)
                PopulatePayments(dr.Item("Id"))
            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
        End Sub

        Private Sub txtFare_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtFare.LostFocus
            If IsNumeric(txtFare.Text) Then
                decTotal = CDec(txtFare.Text) + TaxesTotal()
                txtTotal.Text = Format(decTotal, "###,###,###.00")
                txtFare.Text = Format(CDec(txtFare.Text), "###,###,###.00")

                If Me.CoinIata = "COP" And Me.TRM <> 0 Then
                    txtForeignFare.Text = Format(CDec(txtFare.Text) / TRM, "###,###,###.00")
                Else
                    txtForeignFare.Text = Format(CDec(txtFare.Text), "###,###,###.00")
                End If

                'If txtForeignFare.Enabled Then
                '    If txtFare.Tag <> 0 Or TRM <> 0 Then
                '        If txtFare.Tag <> 0 Then
                '            txtForeignFare.Text = Format(CDec(txtFare.Text) / CDec(txtFare.Tag), "###,###,###.00")
                '        Else
                '            txtForeignFare.Text = Format(CDec(txtFare.Text) / CDec(TRM), "###,###,###.00")
                '        End If
                '        '' ValueUsd = Format(CDec(txtFare.Text) / TRM, "###,###,###.00")
                '    End If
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
        Private Sub cmdCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdCancel.Click
            Call Cancel()
        End Sub
        Private PushCancelButton As Boolean

        Private Function Cancel()
            Dim drRows() As DataRow
            Dim i As Integer
            If Me.NewItem Then


                drRows = dsFile.Tables("Payments").Select("Element=" & mIntActualElement)
                For i = 0 To drRows.GetLength(0) - 1
                    dsFile.Tables("Payments").Rows.Remove(drRows(i))
                Next

                drRows = dsFile.Tables("FileTaxes").Select("Element=" & mIntActualElement)
                For i = 0 To drRows.GetLength(0) - 1
                    dsFile.Tables("FileTaxes").Rows.Remove(drRows(i))
                Next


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

        Private Sub cmdOk_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdOk.Click
            Call saveDetail()
        End Sub
        Private Function saveDetail()
            If ValidateTicket() Then
                Dim dr As DataRow()
                '	If dsFile.Tables("FileDetails").Rows(Me.ActualRow).Item("Element") > 99 Then
                dsFile.Tables("FileDetails").Rows(Me.ActualRow).Item("SupplierId") = cboSupplier.SelectedValue
                dsFile.Tables("FileDetails").Rows(Me.ActualRow).Item("SupplierName") = cboSupplier.Text
                dsFile.Tables("FileDetails").Rows(Me.ActualRow).Item("Fare") = CDec(txtFare.Text)
                dsFile.Tables("FileDetails").Rows(Me.ActualRow).Item("FarewithTaxes") = CDec(txtTotal.Text)
                dsFile.Tables("FileDetails").Rows(Me.ActualRow).Item("ProductID") = cboProducts.SelectedValue
                dsFile.Tables("FileDetails").Rows(Me.ActualRow).Item("AmadeusValidationValue") = txtProductCode.Text
                dsFile.Tables("FileDetails").Rows(Me.ActualRow).Item("PaxLastName") = txtPaxLName.Text
                dsFile.Tables("FileDetails").Rows(Me.ActualRow).Item("PaxFirstName") = txtPaxFname.Text

                If Not api.ExistTag("alkosto", "1") Then
                    dsFile.Tables("FileDetails").Rows(Me.ActualRow).Item("PriceRefID") = 1
                Else
                    dsFile.Tables("FileDetails").Rows(Me.ActualRow).Item("PriceRefID") = ComboBoxPriceRef.SelectedValue
                End If


                dsFile.Tables("FileDetails").Rows(Me.ActualRow).Item("ModesPayment") = IIf(IsNothing(ComboBoxPayMode.SelectedValue), 10, CInt(ComboBoxPayMode.SelectedValue))

                If (CDec(txtFare.Text) < 0) Then
                    dr = mdsProduct.Tables(SUBPRODUCTS).Select("ProductID=" & cboProducts.SelectedValue)
                    dsFile.Tables("FileDetails").Rows(Me.ActualRow).Item("DiscountID") = dr(0).Item("DiscountID")
                End If

                If MostrarCampoComision Then
                    dsFile.Tables("FileDetails").Rows(Me.ActualRow).Item("CommisionCodeId") = cboCodigoComission.SelectedValue
                End If

                If txtReferenceValue.Enabled Then
                    dsFile.Tables("FileDetails").Rows(Me.ActualRow).Item("ReferenceValue") = CDec(txtReferenceValue.Text)
                    dsFile.Tables("FileDetails").Rows(Me.ActualRow).Item("ReferenceDate") = dtpReasonDate.Value
                End If
                'se incluye la moneda extranjera 14/09/2006 Omar Mesa
                If IsNumeric(txtForeignFare.Text) Then
                    dsFile.Tables("FileDetails").Rows(Me.ActualRow).Item("ForeignFare") = CDec(txtForeignFare.Text)
                Else
                    dsFile.Tables("FileDetails").Rows(Me.ActualRow).Item("ForeignFare") = 0
                End If

                 If String.IsNullOrEmpty(txtReferenceFareDIAN.Text) 
txtReferenceFareDIAN.Text="0"
            End If
                  If txtReferenceFareDIAN.Text=".00"
                        txtReferenceFareDIAN.Text="0"
                    End If
                dsFile.Tables("FileDetails").Rows(Me.ActualRow).Item("ReferenceFareDIAN") = CDec(txtReferenceFareDIAN.Text)
                dsFile.Tables("FileDetails").Rows(Me.ActualRow).Item("TipoIDentPax") = cboTipoIdentificacion.Text
                dsFile.Tables("FileDetails").Rows(Me.ActualRow).Item("NumIdentPAX") = txtIdentificacion.Text

                '--------------------------
                Me.Save = True
                'End If
                Me.Close()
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
            If TotalPayment <> CDec(txtTotal.Text) Then
                Return False
            Else
                Return True
            End If
        End Function

        Private Function ValidateTCDUMMY() As Boolean
            Dim drPayment() As DataRow
            Dim dr As DataRow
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
        Private Function ValidateTicket() As Boolean
            Dim bresult As Boolean
            Dim strMessage As String
            bresult = True

            If Not IsNumeric(txtFare.Text) Then
                strMessage += "-Valor de Tarifa no Valida" & vbNewLine
                bresult = False
            End If

            If Len(txtTotal.Text) = 0 Or Not IsNumeric(txtTotal.Text) Then
                strMessage += "-Valor del Total de Tiquete no Valido" & vbNewLine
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

            If (CDec(txtFare.Text) < 0 AndAlso Not validateDiscount()) Then
                strMessage += "El producto no tiene asociado un descuento" & vbNewLine
                bresult = False

            End If

             If String.IsNullOrEmpty(txtReferenceFareDIAN.Text) 
txtReferenceFareDIAN.Text="0"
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

            Dim dr() As DataRow

            dr = dsFile.Tables("FileDetails").Select("AmadeusValidationValue='" & txtProductCode.Text & "' and id<>" & Me.ActualElement)
            If dr.GetLength(0) > 0 Then
                strMessage += "-El codigo del producto ya existe en el documento actual"
                bresult = False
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

        Private Function validateDiscount() As Boolean
            Dim res As Boolean
            Dim dr As DataRow()
            res = False
            dr = mdsProduct.Tables(SUBPRODUCTS).Select("ProductID=" & cboProducts.SelectedValue)
            If Not IsDBNull(dr(0).Item("DiscountID")) AndAlso dr(0).Item("DiscountID") > 0 Then
                res = True
            End If
            Return res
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
                        decTotal = CDec(txtTaxValue.Text) + CDec(txtTotal.Text)
                        'txtTotal.Text = decTotal
                        txtTotal.Text = Format(decTotal, "###,###,###.00") 'Modificacion rfa
                        dr.Item("FileDetailsId") = Me.ActualElement
                        dr.Item("Element") = Me.ActualElement
                        If BaseValue = 0 Then
                            dr.Item("Base") = txtFare.Text
                        Else
                            dr.Item("Base") = BaseValue
                        End If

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

                        'dr.Item("Id") = dsFile.Tables("FileTaxes").Rows.Count + 1
                        dsFile.Tables("FileTaxes").Rows.Add(dr)
                        POPULATETAXES()
                    End If

                End If
            Else
                MessageBox.Show("Valor de Impuesto no Valido", "Impuestos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        End Sub
        Private Function RemoveTax()

        End Function

        Private Sub cboTaxes_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboTaxes.SelectedIndexChanged
            Dim Base As Decimal
            Dim Perc As Decimal
            Dim Net As Decimal
            Dim drows() As DataRow
            Dim sign As Integer
            Dim vstype As Int32
            Dim percentdian As Int32


            If Not TypeOf cboTaxes.SelectedValue Is DataRowView Then
                drows = dsTaxesAndAirports.Tables(0).Select("Name='" & cboTaxes.Text & "' AND AmadeusCode='" & cboTaxes.SelectedValue & "'")
                If drows.GetLength(0) > 0 Then
                    If drows(0).Item("TypeID") = 5 Or drows(0).Item("TypeID") = 11 Or drows(0).Item("TypeID") = 12 Then
                        Dim ofrmbase As New frmBaseValue
                        ofrmbase.ShowDialog()
                        If Not ofrmbase.Cancel Then
                            If IsNumeric(ofrmbase.txtBase.Text) Then
                                BaseValue = ofrmbase.txtBase.Text
                            Else
                                BaseValue = 0
                            End If
                        Else
                            BaseValue = 0
                        End If
                    Else
                        BaseValue = 0
                    End If
                End If
                Base = dsTaxesAndAirports.Tables(TAXESTABLE).Rows(cboTaxes.SelectedIndex).Item("Base")
                Perc = dsTaxesAndAirports.Tables(TAXESTABLE).Rows(cboTaxes.SelectedIndex).Item("Percentage")
                Net = dsTaxesAndAirports.Tables(TAXESTABLE).Rows(cboTaxes.SelectedIndex).Item("net")
                If Not IsNothing(cboTaxes.SelectedIndex) And cboTaxes.SelectedIndex <> -1 Then
                    If Not IsNothing(dvTax) Then
                        Base = dvTax.Item(cboTaxes.SelectedIndex).Item("Base")
                        Perc = dvTax.Item(cboTaxes.SelectedIndex).Item("Percentage")
                        Net = dvTax.Item(cboTaxes.SelectedIndex).Item("net")
                        sign = dvTax.Item(cboTaxes.SelectedIndex).Item("Sign") & "1"
                        vstype = dvTax.Item(cboTaxes.SelectedIndex).Item("VisualizationTypeId")
                        percentdian = IIf(IsDBNull(dvTax.Item(cboTaxes.SelectedIndex).Item("percentdianid")), 0, dvTax.Item(cboTaxes.SelectedIndex).Item("percentdianid"))
                    Else
                        Base = dsTaxesAndAirports.Tables(TAXESTABLE).Rows(cboTaxes.SelectedIndex).Item("Base")
                        Perc = dsTaxesAndAirports.Tables(TAXESTABLE).Rows(cboTaxes.SelectedIndex).Item("Percentage")
                        Net = dsTaxesAndAirports.Tables(TAXESTABLE).Rows(cboTaxes.SelectedIndex).Item("net")
                        sign = dsTaxesAndAirports.Tables(TAXESTABLE).Rows(cboTaxes.SelectedIndex).Item("Sign") & "1"
                        vstype = Integer.Parse(dsTaxesAndAirports.Tables(TAXESTABLE).Rows(cboTaxes.SelectedIndex).Item("VisualizationTypeId").ToString())
                        percentdian = IIf(IsDBNull(dsTaxesAndAirports.Tables(TAXESTABLE).Rows(cboTaxes.SelectedIndex).Item("percentdianid")), 0, dsTaxesAndAirports.Tables(TAXESTABLE).Rows(cboTaxes.SelectedIndex).Item("percentdianid"))
                    End If
                End If
                txtnet.Text = Format(Net, "###,###,###.00")
                txtperc.Text = Format(Perc, "###.0000")
                If vstype = 1 Then
                    'txtperc.Enabled = False
                    'txtnet.Enabled = False
                    'txtTaxValue.Enabled = False
                    If Not ReadOnlyItem Then
                        ValidateVstype(percentdian)
                    End If
                'Else
                '    msgValidatetax = ""
                '    txtperc.Enabled = True
                '    txtnet.Enabled = True
                '    txtTaxValue.Enabled = True
                End If
                If BaseValue = 0 Then
                    'txtTaxValue.Text = Format(Math.Round((sign * Base * Perc * CDec(txtFare.Text) / 10000) + Net, gintDecimalPrecision, MidpointRounding.AwayFromZero), "###,###,###.00")
                    txtTaxValue.Text = Format((sign * Base * Perc * CDec(txtFare.Text) / 10000) + Net, "###,###,###.00")
                Else
                    'txtTaxValue.Text = Format(Math.Round((sign * Base * Perc * CDec(BaseValue) / 10000) + Net, gintDecimalPrecision, MidpointRounding.AwayFromZero), "###,###,###.00")
                    txtTaxValue.Text = Format((sign * Base * Perc * CDec(BaseValue) / 10000) + Net, "###,###,###.00")
                End If
            End If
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

            'If vstype = 1 Then
            '    txtperc.Enabled = False
            '    txtnet.Enabled = False
            '    txtTaxValue.Enabled = False
            '    If Not ReadOnlyItem Then
            '        ValidateVstype(percentdian)
            '    End If

            'Else
            '    msgValidatetax = ""
            '    txtperc.Enabled = True
            '    txtnet.Enabled = True
            '    txtTaxValue.Enabled = True
            'End If
            If msgValidatetax.Length = 0 Then
                res = True
            End If
            Return res
        End Function
        Private Sub ValidateVstype(ByVal percentid As Int32)


            If percentid <= 0 Then
                msgValidatetax = " El porcentaje confgurado en este impuesto no es válido para la DIAN. "
                If loading Then
                    MessageBox.Show(" Para el proveedor seleccionado no existe un impuesto valido para la Dian. Favor hacer la configuración del impuesto. ")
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

        Private Sub cmdRemoveTax_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdRemoveTax.Click
            Dim dr() As DataRow
            Dim TaxItem As Integer

            If grdTaxes.VisibleRowCount > 0 Then
                If dsFile.Tables("FileTaxes").Rows.Count > 0 Then
                    '  dr = dsFile.Tables("FileTaxes").Rows(grdTaxes.CurrentCell.RowNumber)
                    TaxItem = grdTaxes.Item(grdTaxes.CurrentCell.RowNumber, 2)

                    dr = dsFile.Tables("FileTaxes").Select("Id=" & TaxItem)

                    decTotal = CDec(txtTotal.Text) - dr(0).Item("Value")
                    txtTotal.Text = decTotal
                    txtTotal.Text = Format(CDec(txtTotal.Text), "###,###,###.00")

                    If Not Me.FromFile Then
                        dsFile.Tables("FileTaxes").Rows.Remove(dr(0))
                    Else
                        dr(0).Delete()
                    End If
                    'dsFile.Tables("FileTaxes").Rows.Remove(dr(0))
                End If
            End If

        End Sub

        Private Sub txtperc_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtperc.TextChanged
            If IsNumeric(txtFare.Text) Then
                If IsNumeric(txtnet.Text) Then
                    txtTaxValue.Text = Format((CDec(txtFare.Text) * CDec(txtperc.Text) / 100) + CDec(txtnet.Text), "###,###,###.00")
                End If
            End If
        End Sub

        Private Sub txtnet_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtnet.TextChanged
            If IsNumeric(txtFare.Text) Then
                If IsNumeric(txtperc.Text) Then
                    If IsNumeric(txtnet.Text) Then
                        If Val(txtperc.Text) > 100 Then
                            MessageBox.Show("El porcentaje no debe superar el 100%", "Impuestos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                            txtperc.Text = 0.0
                        Else
                            txtTaxValue.Text = Format((CDec(txtFare.Text) * CDec(txtperc.Text) / 100) + CDec(txtnet.Text), "###,###,###.00")
                        End If
                    End If
                Else
                    MessageBox.Show("Debe digitar valores numericos", "Impuestos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
            End If
        End Sub

        Private Sub txtReferenceValue_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtReferenceValue.LostFocus
            txtReferenceValue.Text = Format(Val(txtReferenceValue.Text), "###,###,###.00") 'Modificacion rfa
        End Sub

        Private Sub txtReferenceValue_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtReferenceValue.KeyPress
            Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
            KeyAscii = CShort(gSingleNumbers(KeyAscii))
            If KeyAscii = 0 Then
                e.Handled = True
            End If
        End Sub

        Private Sub txtFare_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtFare.KeyPress
            Dim KeyAscii As Short = CShort(Asc(e.KeyChar))

            KeyAscii = CShort(gSingleNumbers(KeyAscii))
            If KeyAscii = 0 Then
                e.Handled = True
            End If
        End Sub

        Private Sub txtReferenceValue_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtReferenceValue.TextChanged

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
        End Sub

        Private Sub txtPaymentValue_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtPaymentValue.TextChanged

        End Sub

        Private Sub txtPaymentValue_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtPaymentValue.KeyPress
            Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
            KeyAscii = CShort(gSingleNumbers(KeyAscii))
            If KeyAscii = 0 Then
                e.Handled = True
            End If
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
            End If

        End Sub

        Private Sub Label1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Label1.Click

        End Sub

        Private Sub txtForeignFare_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtForeignFare.LostFocus
            '  If (IsNumeric(txtForeignFare.Text) And IsNumeric(Me.TRM)) Then
            '  Me.txtForeignFare.Text = Format(CDec(txtForeignFare.Text), "###,###,###.0000")
            '  Me.txtFare.Text = Format(CDec(txtForeignFare.Text) * CDec(Me.TRM), "###,###,###.0000")
            '  decTotal = CDec(txtFare.Text) + TaxesTotal()
            '  txtTotal.Text = decTotal
            '  End If
        End Sub

        Private Sub txtForeignFare_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtForeignFare.GotFocus
            RemoveHandler txtForeignFare.LostFocus, AddressOf txtForeignFare_LostFocus
            If IsNumeric(txtForeignFare.Text) Then
                HistoryUsd = txtForeignFare.Text
            Else
                HistoryUsd = 0
            End If
            AddHandler txtForeignFare.LostFocus, AddressOf txtForeignFare_LostFocus
        End Sub

        Private Sub txtForeignFare_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtForeignFare.TextChanged

        End Sub

        Private Sub txtTaxValue_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtTaxValue.LostFocus
            txtTaxValue.Text = Format(CDec(txtTaxValue.Text), "###,###,###.00")
        End Sub

        Private Sub txtnet_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtnet.LostFocus
            txtnet.Text = Format(CDec(txtnet.Text), "###,###,###.00")
        End Sub

        Private Sub txtperc_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtperc.LostFocus
            txtperc.Text = Format(CDec(txtperc.Text), "###,###.0000")
        End Sub

        Private Sub txtTaxValue_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtTaxValue.TextChanged

        End Sub

        Private Sub grdPayment_Navigate(ByVal sender As System.Object, ByVal ne As System.Windows.Forms.NavigateEventArgs) Handles grdPayment.Navigate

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

        Private Sub cboSupplier_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboSupplier.SelectedIndexChanged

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
    End Class

End Namespace
