Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.Text.RegularExpressions

Namespace Billing_IO
    Public Class frmPlans
        Inherits IntegraMenuUserC.IntegraForm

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
        Friend WithEvents txtSerie As System.Windows.Forms.TextBox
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
        Friend WithEvents Label3 As IntegraMenuUserC.uscLabel
        Friend WithEvents cboCostCenter As System.Windows.Forms.ComboBox
        Friend WithEvents lblCCenter As IntegraMenuUserC.uscLabel
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents txtTktNumber As System.Windows.Forms.TextBox
        Friend WithEvents cboPaymentMethod As System.Windows.Forms.ComboBox
        Friend WithEvents cboCards As System.Windows.Forms.ComboBox
        Friend WithEvents lblValue As IntegraMenuUserC.uscLabel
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
        Friend WithEvents grdPayment As System.Windows.Forms.DataGrid
        Friend WithEvents txtPaxFname As System.Windows.Forms.TextBox
        Friend WithEvents lblPaxName As IntegraMenuUserC.uscLabel
        Friend WithEvents txtPaxLName As System.Windows.Forms.TextBox
        Friend WithEvents lblPaxLastName As IntegraMenuUserC.uscLabel
        Friend WithEvents dtpReasonDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents Label4 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtFare As System.Windows.Forms.TextBox
        Friend WithEvents lblFare As IntegraMenuUserC.uscLabel
        Friend WithEvents lblTotal As IntegraMenuUserC.uscLabel
        Friend WithEvents txtTotal As System.Windows.Forms.TextBox
        Friend WithEvents Label5 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtAuthorization As System.Windows.Forms.TextBox
        Friend WithEvents cboServiceSupplier As System.Windows.Forms.ComboBox
        Friend WithEvents Label16 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label7 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtObservations As System.Windows.Forms.TextBox
        Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
        Friend WithEvents Label17 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label15 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label14 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label13 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label12 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label11 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label10 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label9 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label6 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtacomadation As System.Windows.Forms.TextBox
        Friend WithEvents dtpInitialdate As System.Windows.Forms.DateTimePicker
        Friend WithEvents dtpFinalDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents txtFeeding As System.Windows.Forms.TextBox
        Friend WithEvents nudDays As System.Windows.Forms.NumericUpDown
        Friend WithEvents nudNights As System.Windows.Forms.NumericUpDown
        Friend WithEvents txtLocalizador As System.Windows.Forms.TextBox
        Friend WithEvents nudChildren As System.Windows.Forms.NumericUpDown
        Friend WithEvents nudAdults As System.Windows.Forms.NumericUpDown
        Friend WithEvents cmdNewCCard As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents ComboBoxPayMode As ComboBox
        Friend WithEvents UscLabel1 As IntegraMenuUserC.uscLabel
        Friend WithEvents lblReferenceFareDIAN As IntegraMenuUserC.uscLabel
        Friend WithEvents txtReferenceFareDIAN As TextBox
        Friend WithEvents imgListToolBar As System.Windows.Forms.ImageList
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.components = New System.ComponentModel.Container()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmPlans))
            Me.txtSerie = New System.Windows.Forms.TextBox()
            Me.txtTktNumber = New System.Windows.Forms.TextBox()
            Me.lblNumber = New IntegraMenuUserC.uscLabel()
            Me.lblSerie = New IntegraMenuUserC.uscLabel()
            Me.lblProducts = New IntegraMenuUserC.uscLabel()
            Me.lblSupplier = New IntegraMenuUserC.uscLabel()
            Me.cboProducts = New System.Windows.Forms.ComboBox()
            Me.cboSupplier = New System.Windows.Forms.ComboBox()
            Me.txtReferenceValue = New System.Windows.Forms.TextBox()
            Me.cboEmployeeId = New System.Windows.Forms.ComboBox()
            Me.cboReasonCode = New System.Windows.Forms.ComboBox()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.Label3 = New IntegraMenuUserC.uscLabel()
            Me.cboCostCenter = New System.Windows.Forms.ComboBox()
            Me.lblCCenter = New IntegraMenuUserC.uscLabel()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.txtReferenceFareDIAN = New System.Windows.Forms.TextBox()
            Me.lblReferenceFareDIAN = New IntegraMenuUserC.uscLabel()
            Me.Label16 = New IntegraMenuUserC.uscLabel()
            Me.cboServiceSupplier = New System.Windows.Forms.ComboBox()
            Me.txtFare = New System.Windows.Forms.TextBox()
            Me.lblFare = New IntegraMenuUserC.uscLabel()
            Me.lblTotal = New IntegraMenuUserC.uscLabel()
            Me.txtTotal = New System.Windows.Forms.TextBox()
            Me.GroupBox2 = New System.Windows.Forms.GroupBox()
            Me.GroupBox3 = New System.Windows.Forms.GroupBox()
            Me.Label17 = New IntegraMenuUserC.uscLabel()
            Me.Label15 = New IntegraMenuUserC.uscLabel()
            Me.Label14 = New IntegraMenuUserC.uscLabel()
            Me.Label13 = New IntegraMenuUserC.uscLabel()
            Me.Label12 = New IntegraMenuUserC.uscLabel()
            Me.Label11 = New IntegraMenuUserC.uscLabel()
            Me.Label10 = New IntegraMenuUserC.uscLabel()
            Me.Label9 = New IntegraMenuUserC.uscLabel()
            Me.Label6 = New IntegraMenuUserC.uscLabel()
            Me.txtacomadation = New System.Windows.Forms.TextBox()
            Me.dtpInitialdate = New System.Windows.Forms.DateTimePicker()
            Me.dtpFinalDate = New System.Windows.Forms.DateTimePicker()
            Me.txtFeeding = New System.Windows.Forms.TextBox()
            Me.nudDays = New System.Windows.Forms.NumericUpDown()
            Me.nudNights = New System.Windows.Forms.NumericUpDown()
            Me.txtLocalizador = New System.Windows.Forms.TextBox()
            Me.nudChildren = New System.Windows.Forms.NumericUpDown()
            Me.nudAdults = New System.Windows.Forms.NumericUpDown()
            Me.Label7 = New IntegraMenuUserC.uscLabel()
            Me.txtObservations = New System.Windows.Forms.TextBox()
            Me.Label4 = New IntegraMenuUserC.uscLabel()
            Me.dtpReasonDate = New System.Windows.Forms.DateTimePicker()
            Me.lblPaxLastName = New IntegraMenuUserC.uscLabel()
            Me.txtPaxLName = New System.Windows.Forms.TextBox()
            Me.txtPaxFname = New System.Windows.Forms.TextBox()
            Me.lblPaxName = New IntegraMenuUserC.uscLabel()
            Me.gbPayments = New System.Windows.Forms.GroupBox()
            Me.ComboBoxPayMode = New System.Windows.Forms.ComboBox()
            Me.UscLabel1 = New IntegraMenuUserC.uscLabel()
            Me.cmdNewCCard = New IntegraMenuUserC.uscIntegraBoton()
            Me.imgListToolBar = New System.Windows.Forms.ImageList(Me.components)
            Me.Label5 = New IntegraMenuUserC.uscLabel()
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
            Me.dgtcVoucher = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.cboPaymentMethod = New System.Windows.Forms.ComboBox()
            Me.cmdOk = New IntegraMenuUserC.uscIntegraBoton()
            Me.cmdCancel = New IntegraMenuUserC.uscIntegraBoton()
            Me.GroupBox1.SuspendLayout()
            Me.GroupBox2.SuspendLayout()
            Me.GroupBox3.SuspendLayout()
            CType(Me.nudDays, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.nudNights, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.nudChildren, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.nudAdults, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.gbPayments.SuspendLayout()
            CType(Me.grdPayment, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.SuspendLayout()
            '
            'txtSerie
            '
            Me.txtSerie.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
            Me.txtSerie.Location = New System.Drawing.Point(154, 29)
            Me.txtSerie.Margin = New System.Windows.Forms.Padding(2)
            Me.txtSerie.Name = "txtSerie"
            Me.txtSerie.Size = New System.Drawing.Size(42, 20)
            Me.txtSerie.TabIndex = 3
            '
            'txtTktNumber
            '
            Me.txtTktNumber.Location = New System.Drawing.Point(212, 29)
            Me.txtTktNumber.Margin = New System.Windows.Forms.Padding(2)
            Me.txtTktNumber.Name = "txtTktNumber"
            Me.txtTktNumber.Size = New System.Drawing.Size(66, 20)
            Me.txtTktNumber.TabIndex = 4
            '
            'lblNumber
            '
            Me.lblNumber.AutoSize = True
            Me.lblNumber.Location = New System.Drawing.Point(210, 14)
            Me.lblNumber.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lblNumber.Name = "lblNumber"
            Me.lblNumber.Size = New System.Drawing.Size(44, 13)
            Me.lblNumber.TabIndex = 6
            Me.lblNumber.Text = "Número"
            '
            'lblSerie
            '
            Me.lblSerie.AutoSize = True
            Me.lblSerie.Location = New System.Drawing.Point(154, 14)
            Me.lblSerie.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lblSerie.Name = "lblSerie"
            Me.lblSerie.Size = New System.Drawing.Size(31, 13)
            Me.lblSerie.TabIndex = 7
            Me.lblSerie.Text = "Serie"
            '
            'lblProducts
            '
            Me.lblProducts.AutoSize = True
            Me.lblProducts.Location = New System.Drawing.Point(7, 14)
            Me.lblProducts.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lblProducts.Name = "lblProducts"
            Me.lblProducts.Size = New System.Drawing.Size(50, 13)
            Me.lblProducts.TabIndex = 8
            Me.lblProducts.Text = "Producto"
            '
            'lblSupplier
            '
            Me.lblSupplier.AutoSize = True
            Me.lblSupplier.Location = New System.Drawing.Point(10, 12)
            Me.lblSupplier.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lblSupplier.Name = "lblSupplier"
            Me.lblSupplier.Size = New System.Drawing.Size(56, 13)
            Me.lblSupplier.TabIndex = 9
            Me.lblSupplier.Text = "Proveedor"
            '
            'cboProducts
            '
            Me.cboProducts.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboProducts.Location = New System.Drawing.Point(8, 33)
            Me.cboProducts.Margin = New System.Windows.Forms.Padding(2)
            Me.cboProducts.Name = "cboProducts"
            Me.cboProducts.Size = New System.Drawing.Size(176, 21)
            Me.cboProducts.TabIndex = 0
            '
            'cboSupplier
            '
            Me.cboSupplier.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboSupplier.Location = New System.Drawing.Point(9, 28)
            Me.cboSupplier.Margin = New System.Windows.Forms.Padding(2)
            Me.cboSupplier.Name = "cboSupplier"
            Me.cboSupplier.Size = New System.Drawing.Size(133, 21)
            Me.cboSupplier.TabIndex = 2
            '
            'txtReferenceValue
            '
            Me.txtReferenceValue.Location = New System.Drawing.Point(142, 67)
            Me.txtReferenceValue.Margin = New System.Windows.Forms.Padding(2)
            Me.txtReferenceValue.Name = "txtReferenceValue"
            Me.txtReferenceValue.Size = New System.Drawing.Size(121, 20)
            Me.txtReferenceValue.TabIndex = 8
            Me.txtReferenceValue.Text = "0"
            Me.txtReferenceValue.Visible = False
            '
            'cboEmployeeId
            '
            Me.cboEmployeeId.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboEmployeeId.DropDownWidth = 300
            Me.cboEmployeeId.Location = New System.Drawing.Point(8, 65)
            Me.cboEmployeeId.Margin = New System.Windows.Forms.Padding(2)
            Me.cboEmployeeId.Name = "cboEmployeeId"
            Me.cboEmployeeId.Size = New System.Drawing.Size(116, 21)
            Me.cboEmployeeId.TabIndex = 10
            '
            'cboReasonCode
            '
            Me.cboReasonCode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboReasonCode.DropDownWidth = 300
            Me.cboReasonCode.Location = New System.Drawing.Point(9, 65)
            Me.cboReasonCode.Margin = New System.Windows.Forms.Padding(2)
            Me.cboReasonCode.Name = "cboReasonCode"
            Me.cboReasonCode.Size = New System.Drawing.Size(95, 21)
            Me.cboReasonCode.TabIndex = 7
            Me.cboReasonCode.Visible = False
            '
            'Label1
            '
            Me.Label1.AutoSize = True
            Me.Label1.Location = New System.Drawing.Point(7, 49)
            Me.Label1.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(81, 13)
            Me.Label1.TabIndex = 17
            Me.Label1.Text = "Id de Empleado"
            '
            'Label2
            '
            Me.Label2.AutoSize = True
            Me.Label2.Location = New System.Drawing.Point(5, 49)
            Me.Label2.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(72, 13)
            Me.Label2.TabIndex = 18
            Me.Label2.Text = "Reason Code"
            Me.Label2.Visible = False
            '
            'Label3
            '
            Me.Label3.AutoSize = True
            Me.Label3.Location = New System.Drawing.Point(140, 49)
            Me.Label3.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label3.Name = "Label3"
            Me.Label3.Size = New System.Drawing.Size(104, 13)
            Me.Label3.TabIndex = 19
            Me.Label3.Text = "Tarifa de Referencia"
            Me.Label3.Visible = False
            '
            'cboCostCenter
            '
            Me.cboCostCenter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboCostCenter.DropDownWidth = 300
            Me.cboCostCenter.Location = New System.Drawing.Point(414, 67)
            Me.cboCostCenter.Margin = New System.Windows.Forms.Padding(2)
            Me.cboCostCenter.Name = "cboCostCenter"
            Me.cboCostCenter.Size = New System.Drawing.Size(146, 21)
            Me.cboCostCenter.TabIndex = 11
            '
            'lblCCenter
            '
            Me.lblCCenter.AutoSize = True
            Me.lblCCenter.Location = New System.Drawing.Point(412, 49)
            Me.lblCCenter.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lblCCenter.Name = "lblCCenter"
            Me.lblCCenter.Size = New System.Drawing.Size(83, 13)
            Me.lblCCenter.TabIndex = 21
            Me.lblCCenter.Text = "Centro de Costo"
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.txtReferenceFareDIAN)
            Me.GroupBox1.Controls.Add(Me.lblReferenceFareDIAN)
            Me.GroupBox1.Controls.Add(Me.Label16)
            Me.GroupBox1.Controls.Add(Me.cboServiceSupplier)
            Me.GroupBox1.Controls.Add(Me.txtFare)
            Me.GroupBox1.Controls.Add(Me.lblFare)
            Me.GroupBox1.Controls.Add(Me.lblTotal)
            Me.GroupBox1.Controls.Add(Me.txtTotal)
            Me.GroupBox1.Controls.Add(Me.cboProducts)
            Me.GroupBox1.Controls.Add(Me.lblProducts)
            Me.GroupBox1.Location = New System.Drawing.Point(6, 6)
            Me.GroupBox1.Margin = New System.Windows.Forms.Padding(2)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Padding = New System.Windows.Forms.Padding(2)
            Me.GroupBox1.Size = New System.Drawing.Size(562, 57)
            Me.GroupBox1.TabIndex = 22
            Me.GroupBox1.TabStop = False
            Me.GroupBox1.Text = "Producto"
            '
            'txtReferenceFareDIAN
            '
            Me.txtReferenceFareDIAN.Location = New System.Drawing.Point(258, 35)
            Me.txtReferenceFareDIAN.Margin = New System.Windows.Forms.Padding(1)
            Me.txtReferenceFareDIAN.MaxLength = 12
            Me.txtReferenceFareDIAN.Name = "txtReferenceFareDIAN"
            Me.txtReferenceFareDIAN.Size = New System.Drawing.Size(106, 20)
            Me.txtReferenceFareDIAN.TabIndex = 49
            Me.txtReferenceFareDIAN.Text = "0"
            Me.txtReferenceFareDIAN.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'lblReferenceFareDIAN
            '
            Me.lblReferenceFareDIAN.AutoSize = True
            Me.lblReferenceFareDIAN.Location = New System.Drawing.Point(256, 18)
            Me.lblReferenceFareDIAN.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lblReferenceFareDIAN.Name = "lblReferenceFareDIAN"
            Me.lblReferenceFareDIAN.Size = New System.Drawing.Size(107, 13)
            Me.lblReferenceFareDIAN.TabIndex = 36
            Me.lblReferenceFareDIAN.Text = "Precio de Referencia"
            '
            'Label16
            '
            Me.Label16.AutoSize = True
            Me.Label16.Location = New System.Drawing.Point(437, 19)
            Me.Label16.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label16.Name = "Label16"
            Me.Label16.Size = New System.Drawing.Size(112, 13)
            Me.Label16.TabIndex = 34
            Me.Label16.Text = "Proveedor del servicio"
            '
            'cboServiceSupplier
            '
            Me.cboServiceSupplier.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboServiceSupplier.Location = New System.Drawing.Point(440, 35)
            Me.cboServiceSupplier.Margin = New System.Windows.Forms.Padding(2)
            Me.cboServiceSupplier.Name = "cboServiceSupplier"
            Me.cboServiceSupplier.Size = New System.Drawing.Size(121, 21)
            Me.cboServiceSupplier.TabIndex = 1
            '
            'txtFare
            '
            Me.txtFare.Location = New System.Drawing.Point(187, 35)
            Me.txtFare.Margin = New System.Windows.Forms.Padding(2)
            Me.txtFare.MaxLength = 20
            Me.txtFare.Name = "txtFare"
            Me.txtFare.ReadOnly = True
            Me.txtFare.Size = New System.Drawing.Size(65, 20)
            Me.txtFare.TabIndex = 1
            '
            'lblFare
            '
            Me.lblFare.AutoSize = True
            Me.lblFare.Location = New System.Drawing.Point(189, 20)
            Me.lblFare.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lblFare.Name = "lblFare"
            Me.lblFare.Size = New System.Drawing.Size(34, 13)
            Me.lblFare.TabIndex = 31
            Me.lblFare.Text = "Tarifa"
            '
            'lblTotal
            '
            Me.lblTotal.AutoSize = True
            Me.lblTotal.Location = New System.Drawing.Point(369, 20)
            Me.lblTotal.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lblTotal.Name = "lblTotal"
            Me.lblTotal.Size = New System.Drawing.Size(31, 13)
            Me.lblTotal.TabIndex = 32
            Me.lblTotal.Text = "Total"
            '
            'txtTotal
            '
            Me.txtTotal.Location = New System.Drawing.Point(371, 35)
            Me.txtTotal.Margin = New System.Windows.Forms.Padding(2)
            Me.txtTotal.MaxLength = 20
            Me.txtTotal.Name = "txtTotal"
            Me.txtTotal.ReadOnly = True
            Me.txtTotal.Size = New System.Drawing.Size(65, 20)
            Me.txtTotal.TabIndex = 2
            '
            'GroupBox2
            '
            Me.GroupBox2.Controls.Add(Me.GroupBox3)
            Me.GroupBox2.Controls.Add(Me.Label4)
            Me.GroupBox2.Controls.Add(Me.dtpReasonDate)
            Me.GroupBox2.Controls.Add(Me.lblPaxLastName)
            Me.GroupBox2.Controls.Add(Me.txtPaxLName)
            Me.GroupBox2.Controls.Add(Me.txtPaxFname)
            Me.GroupBox2.Controls.Add(Me.lblPaxName)
            Me.GroupBox2.Controls.Add(Me.txtSerie)
            Me.GroupBox2.Controls.Add(Me.txtTktNumber)
            Me.GroupBox2.Controls.Add(Me.lblNumber)
            Me.GroupBox2.Controls.Add(Me.lblSerie)
            Me.GroupBox2.Controls.Add(Me.txtReferenceValue)
            Me.GroupBox2.Controls.Add(Me.cboEmployeeId)
            Me.GroupBox2.Controls.Add(Me.cboReasonCode)
            Me.GroupBox2.Controls.Add(Me.Label1)
            Me.GroupBox2.Controls.Add(Me.Label2)
            Me.GroupBox2.Controls.Add(Me.Label3)
            Me.GroupBox2.Controls.Add(Me.cboCostCenter)
            Me.GroupBox2.Controls.Add(Me.lblCCenter)
            Me.GroupBox2.Controls.Add(Me.cboSupplier)
            Me.GroupBox2.Controls.Add(Me.lblSupplier)
            Me.GroupBox2.Location = New System.Drawing.Point(6, 66)
            Me.GroupBox2.Margin = New System.Windows.Forms.Padding(2)
            Me.GroupBox2.Name = "GroupBox2"
            Me.GroupBox2.Padding = New System.Windows.Forms.Padding(2)
            Me.GroupBox2.Size = New System.Drawing.Size(562, 221)
            Me.GroupBox2.TabIndex = 23
            Me.GroupBox2.TabStop = False
            Me.GroupBox2.Text = "Plan"
            '
            'GroupBox3
            '
            Me.GroupBox3.Controls.Add(Me.Label17)
            Me.GroupBox3.Controls.Add(Me.Label15)
            Me.GroupBox3.Controls.Add(Me.Label14)
            Me.GroupBox3.Controls.Add(Me.Label13)
            Me.GroupBox3.Controls.Add(Me.Label12)
            Me.GroupBox3.Controls.Add(Me.Label11)
            Me.GroupBox3.Controls.Add(Me.Label10)
            Me.GroupBox3.Controls.Add(Me.Label9)
            Me.GroupBox3.Controls.Add(Me.Label6)
            Me.GroupBox3.Controls.Add(Me.txtacomadation)
            Me.GroupBox3.Controls.Add(Me.dtpInitialdate)
            Me.GroupBox3.Controls.Add(Me.dtpFinalDate)
            Me.GroupBox3.Controls.Add(Me.txtFeeding)
            Me.GroupBox3.Controls.Add(Me.nudDays)
            Me.GroupBox3.Controls.Add(Me.nudNights)
            Me.GroupBox3.Controls.Add(Me.txtLocalizador)
            Me.GroupBox3.Controls.Add(Me.nudChildren)
            Me.GroupBox3.Controls.Add(Me.nudAdults)
            Me.GroupBox3.Controls.Add(Me.Label7)
            Me.GroupBox3.Controls.Add(Me.txtObservations)
            Me.GroupBox3.Location = New System.Drawing.Point(3, 89)
            Me.GroupBox3.Margin = New System.Windows.Forms.Padding(2)
            Me.GroupBox3.Name = "GroupBox3"
            Me.GroupBox3.Padding = New System.Windows.Forms.Padding(2)
            Me.GroupBox3.Size = New System.Drawing.Size(556, 128)
            Me.GroupBox3.TabIndex = 66
            Me.GroupBox3.TabStop = False
            '
            'Label17
            '
            Me.Label17.AutoSize = True
            Me.Label17.Location = New System.Drawing.Point(392, 47)
            Me.Label17.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label17.Name = "Label17"
            Me.Label17.Size = New System.Drawing.Size(72, 13)
            Me.Label17.TabIndex = 83
            Me.Label17.Text = "Acomodación"
            '
            'Label15
            '
            Me.Label15.AutoSize = True
            Me.Label15.Location = New System.Drawing.Point(280, 47)
            Me.Label15.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label15.Name = "Label15"
            Me.Label15.Size = New System.Drawing.Size(36, 13)
            Me.Label15.TabIndex = 82
            Me.Label15.Text = "Salida"
            '
            'Label14
            '
            Me.Label14.AutoSize = True
            Me.Label14.Location = New System.Drawing.Point(151, 47)
            Me.Label14.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label14.Name = "Label14"
            Me.Label14.Size = New System.Drawing.Size(42, 13)
            Me.Label14.TabIndex = 81
            Me.Label14.Text = "Ingreso"
            '
            'Label13
            '
            Me.Label13.AutoSize = True
            Me.Label13.Location = New System.Drawing.Point(344, 11)
            Me.Label13.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label13.Name = "Label13"
            Me.Label13.Size = New System.Drawing.Size(67, 13)
            Me.Label13.TabIndex = 80
            Me.Label13.Text = "Alimentación"
            '
            'Label12
            '
            Me.Label12.AutoSize = True
            Me.Label12.Location = New System.Drawing.Point(84, 46)
            Me.Label12.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label12.Name = "Label12"
            Me.Label12.Size = New System.Drawing.Size(30, 13)
            Me.Label12.TabIndex = 79
            Me.Label12.Text = "Días"
            '
            'Label11
            '
            Me.Label11.AutoSize = True
            Me.Label11.Location = New System.Drawing.Point(7, 46)
            Me.Label11.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label11.Name = "Label11"
            Me.Label11.Size = New System.Drawing.Size(44, 13)
            Me.Label11.TabIndex = 78
            Me.Label11.Text = "Noches"
            '
            'Label10
            '
            Me.Label10.AutoSize = True
            Me.Label10.Location = New System.Drawing.Point(6, 11)
            Me.Label10.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label10.Name = "Label10"
            Me.Label10.Size = New System.Drawing.Size(61, 13)
            Me.Label10.TabIndex = 77
            Me.Label10.Text = "Localizador"
            '
            'Label9
            '
            Me.Label9.AutoSize = True
            Me.Label9.Location = New System.Drawing.Point(173, 11)
            Me.Label9.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label9.Name = "Label9"
            Me.Label9.Size = New System.Drawing.Size(42, 13)
            Me.Label9.TabIndex = 76
            Me.Label9.Text = "Adultos"
            '
            'Label6
            '
            Me.Label6.AutoSize = True
            Me.Label6.Location = New System.Drawing.Point(260, 11)
            Me.Label6.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label6.Name = "Label6"
            Me.Label6.Size = New System.Drawing.Size(34, 13)
            Me.Label6.TabIndex = 75
            Me.Label6.Text = "Niños"
            '
            'txtacomadation
            '
            Me.txtacomadation.Location = New System.Drawing.Point(394, 64)
            Me.txtacomadation.Margin = New System.Windows.Forms.Padding(2)
            Me.txtacomadation.Name = "txtacomadation"
            Me.txtacomadation.Size = New System.Drawing.Size(161, 20)
            Me.txtacomadation.TabIndex = 20
            '
            'dtpInitialdate
            '
            Me.dtpInitialdate.CustomFormat = "dd/MM/yyyy"
            Me.dtpInitialdate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpInitialdate.Location = New System.Drawing.Point(151, 63)
            Me.dtpInitialdate.Margin = New System.Windows.Forms.Padding(2)
            Me.dtpInitialdate.Name = "dtpInitialdate"
            Me.dtpInitialdate.Size = New System.Drawing.Size(109, 20)
            Me.dtpInitialdate.TabIndex = 18
            Me.dtpInitialdate.Value = New Date(2005, 6, 30, 18, 31, 13, 154)
            '
            'dtpFinalDate
            '
            Me.dtpFinalDate.CustomFormat = "dd/MM/yyyy"
            Me.dtpFinalDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpFinalDate.Location = New System.Drawing.Point(278, 63)
            Me.dtpFinalDate.Margin = New System.Windows.Forms.Padding(2)
            Me.dtpFinalDate.Name = "dtpFinalDate"
            Me.dtpFinalDate.Size = New System.Drawing.Size(102, 20)
            Me.dtpFinalDate.TabIndex = 19
            Me.dtpFinalDate.Value = New Date(2005, 6, 30, 18, 31, 13, 217)
            '
            'txtFeeding
            '
            Me.txtFeeding.Location = New System.Drawing.Point(346, 25)
            Me.txtFeeding.Margin = New System.Windows.Forms.Padding(2)
            Me.txtFeeding.MaxLength = 50
            Me.txtFeeding.Name = "txtFeeding"
            Me.txtFeeding.Size = New System.Drawing.Size(208, 20)
            Me.txtFeeding.TabIndex = 15
            '
            'nudDays
            '
            Me.nudDays.Location = New System.Drawing.Point(86, 62)
            Me.nudDays.Margin = New System.Windows.Forms.Padding(2)
            Me.nudDays.Name = "nudDays"
            Me.nudDays.Size = New System.Drawing.Size(43, 20)
            Me.nudDays.TabIndex = 17
            '
            'nudNights
            '
            Me.nudNights.Location = New System.Drawing.Point(6, 62)
            Me.nudNights.Margin = New System.Windows.Forms.Padding(2)
            Me.nudNights.Name = "nudNights"
            Me.nudNights.Size = New System.Drawing.Size(43, 20)
            Me.nudNights.TabIndex = 16
            '
            'txtLocalizador
            '
            Me.txtLocalizador.Location = New System.Drawing.Point(6, 27)
            Me.txtLocalizador.Margin = New System.Windows.Forms.Padding(2)
            Me.txtLocalizador.Name = "txtLocalizador"
            Me.txtLocalizador.Size = New System.Drawing.Size(158, 20)
            Me.txtLocalizador.TabIndex = 12
            '
            'nudChildren
            '
            Me.nudChildren.Location = New System.Drawing.Point(260, 27)
            Me.nudChildren.Margin = New System.Windows.Forms.Padding(2)
            Me.nudChildren.Name = "nudChildren"
            Me.nudChildren.Size = New System.Drawing.Size(64, 20)
            Me.nudChildren.TabIndex = 14
            '
            'nudAdults
            '
            Me.nudAdults.Location = New System.Drawing.Point(176, 28)
            Me.nudAdults.Margin = New System.Windows.Forms.Padding(2)
            Me.nudAdults.Name = "nudAdults"
            Me.nudAdults.Size = New System.Drawing.Size(50, 20)
            Me.nudAdults.TabIndex = 13
            '
            'Label7
            '
            Me.Label7.AutoSize = True
            Me.Label7.Location = New System.Drawing.Point(2, 90)
            Me.Label7.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label7.Name = "Label7"
            Me.Label7.Size = New System.Drawing.Size(78, 13)
            Me.Label7.TabIndex = 56
            Me.Label7.Text = "Observaciones"
            '
            'txtObservations
            '
            Me.txtObservations.Location = New System.Drawing.Point(3, 107)
            Me.txtObservations.Margin = New System.Windows.Forms.Padding(2)
            Me.txtObservations.MaxLength = 50
            Me.txtObservations.Name = "txtObservations"
            Me.txtObservations.Size = New System.Drawing.Size(548, 20)
            Me.txtObservations.TabIndex = 21
            '
            'Label4
            '
            Me.Label4.AutoSize = True
            Me.Label4.Location = New System.Drawing.Point(278, 49)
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
            Me.dtpReasonDate.Location = New System.Drawing.Point(280, 67)
            Me.dtpReasonDate.Margin = New System.Windows.Forms.Padding(2)
            Me.dtpReasonDate.Name = "dtpReasonDate"
            Me.dtpReasonDate.Size = New System.Drawing.Size(102, 20)
            Me.dtpReasonDate.TabIndex = 9
            Me.dtpReasonDate.Visible = False
            '
            'lblPaxLastName
            '
            Me.lblPaxLastName.AutoSize = True
            Me.lblPaxLastName.Location = New System.Drawing.Point(415, 14)
            Me.lblPaxLastName.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lblPaxLastName.Name = "lblPaxLastName"
            Me.lblPaxLastName.Size = New System.Drawing.Size(44, 13)
            Me.lblPaxLastName.TabIndex = 35
            Me.lblPaxLastName.Text = "Apellido"
            '
            'txtPaxLName
            '
            Me.txtPaxLName.Location = New System.Drawing.Point(415, 29)
            Me.txtPaxLName.Margin = New System.Windows.Forms.Padding(2)
            Me.txtPaxLName.Name = "txtPaxLName"
            Me.txtPaxLName.Size = New System.Drawing.Size(146, 20)
            Me.txtPaxLName.TabIndex = 6
            '
            'txtPaxFname
            '
            Me.txtPaxFname.Location = New System.Drawing.Point(298, 29)
            Me.txtPaxFname.Margin = New System.Windows.Forms.Padding(2)
            Me.txtPaxFname.Name = "txtPaxFname"
            Me.txtPaxFname.Size = New System.Drawing.Size(102, 20)
            Me.txtPaxFname.TabIndex = 5
            '
            'lblPaxName
            '
            Me.lblPaxName.AutoSize = True
            Me.lblPaxName.Location = New System.Drawing.Point(296, 11)
            Me.lblPaxName.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lblPaxName.Name = "lblPaxName"
            Me.lblPaxName.Size = New System.Drawing.Size(44, 13)
            Me.lblPaxName.TabIndex = 32
            Me.lblPaxName.Text = "Nombre"
            '
            'gbPayments
            '
            Me.gbPayments.Controls.Add(Me.ComboBoxPayMode)
            Me.gbPayments.Controls.Add(Me.UscLabel1)
            Me.gbPayments.Controls.Add(Me.cmdNewCCard)
            Me.gbPayments.Controls.Add(Me.Label5)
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
            Me.gbPayments.Location = New System.Drawing.Point(2, 290)
            Me.gbPayments.Margin = New System.Windows.Forms.Padding(2)
            Me.gbPayments.Name = "gbPayments"
            Me.gbPayments.Padding = New System.Windows.Forms.Padding(2)
            Me.gbPayments.Size = New System.Drawing.Size(569, 154)
            Me.gbPayments.TabIndex = 24
            Me.gbPayments.TabStop = False
            Me.gbPayments.Text = "Pagos"
            '
            'ComboBoxPayMode
            '
            Me.ComboBoxPayMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.ComboBoxPayMode.Location = New System.Drawing.Point(8, 124)
            Me.ComboBoxPayMode.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.ComboBoxPayMode.Name = "ComboBoxPayMode"
            Me.ComboBoxPayMode.Size = New System.Drawing.Size(131, 21)
            Me.ComboBoxPayMode.TabIndex = 49
            Me.ComboBoxPayMode.Visible = False
            '
            'UscLabel1
            '
            Me.UscLabel1.AutoSize = True
            Me.UscLabel1.Location = New System.Drawing.Point(10, 108)
            Me.UscLabel1.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.UscLabel1.Name = "UscLabel1"
            Me.UscLabel1.Size = New System.Drawing.Size(79, 13)
            Me.UscLabel1.TabIndex = 48
            Me.UscLabel1.Text = "Medio de Pago"
            Me.UscLabel1.Visible = False
            '
            'cmdNewCCard
            '
            Me.cmdNewCCard.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.cmdNewCCard.ImageIndex = 4
            Me.cmdNewCCard.ImageList = Me.imgListToolBar
            Me.cmdNewCCard.Location = New System.Drawing.Point(140, 88)
            Me.cmdNewCCard.Margin = New System.Windows.Forms.Padding(2)
            Me.cmdNewCCard.Name = "cmdNewCCard"
            Me.cmdNewCCard.Size = New System.Drawing.Size(19, 20)
            Me.cmdNewCCard.TabIndex = 47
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
            'Label5
            '
            Me.Label5.AutoSize = True
            Me.Label5.Location = New System.Drawing.Point(234, 50)
            Me.Label5.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label5.Name = "Label5"
            Me.Label5.Size = New System.Drawing.Size(65, 13)
            Me.Label5.TabIndex = 20
            Me.Label5.Text = "Autorización"
            '
            'txtAuthorization
            '
            Me.txtAuthorization.Enabled = False
            Me.txtAuthorization.Location = New System.Drawing.Point(225, 66)
            Me.txtAuthorization.Margin = New System.Windows.Forms.Padding(2)
            Me.txtAuthorization.Name = "txtAuthorization"
            Me.txtAuthorization.Size = New System.Drawing.Size(84, 20)
            Me.txtAuthorization.TabIndex = 27
            '
            'lblVoucher
            '
            Me.lblVoucher.AutoSize = True
            Me.lblVoucher.Location = New System.Drawing.Point(158, 50)
            Me.lblVoucher.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lblVoucher.Name = "lblVoucher"
            Me.lblVoucher.Size = New System.Drawing.Size(47, 13)
            Me.lblVoucher.TabIndex = 10
            Me.lblVoucher.Text = "Voucher"
            '
            'txtVoucher
            '
            Me.txtVoucher.Enabled = False
            Me.txtVoucher.Location = New System.Drawing.Point(146, 66)
            Me.txtVoucher.Margin = New System.Windows.Forms.Padding(2)
            Me.txtVoucher.Name = "txtVoucher"
            Me.txtVoucher.Size = New System.Drawing.Size(78, 20)
            Me.txtVoucher.TabIndex = 26
            '
            'txtCardType
            '
            Me.txtCardType.Enabled = False
            Me.txtCardType.Location = New System.Drawing.Point(7, 89)
            Me.txtCardType.Margin = New System.Windows.Forms.Padding(2)
            Me.txtCardType.Name = "txtCardType"
            Me.txtCardType.Size = New System.Drawing.Size(131, 20)
            Me.txtCardType.TabIndex = 24
            '
            'lblCards
            '
            Me.lblCards.AutoSize = True
            Me.lblCards.Location = New System.Drawing.Point(10, 50)
            Me.lblCards.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lblCards.Name = "lblCards"
            Me.lblCards.Size = New System.Drawing.Size(40, 13)
            Me.lblCards.TabIndex = 7
            Me.lblCards.Text = "Tarjeta"
            '
            'cmdAddPayment
            '
            Me.cmdAddPayment.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.cmdAddPayment.Location = New System.Drawing.Point(250, 23)
            Me.cmdAddPayment.Margin = New System.Windows.Forms.Padding(2)
            Me.cmdAddPayment.Name = "cmdAddPayment"
            Me.cmdAddPayment.Size = New System.Drawing.Size(50, 24)
            Me.cmdAddPayment.TabIndex = 29
            Me.cmdAddPayment.Text = "Agregar"
            Me.cmdAddPayment.UseVisualStyleBackColor = False
            '
            'lblValue
            '
            Me.lblValue.AutoSize = True
            Me.lblValue.Location = New System.Drawing.Point(181, 9)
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
            Me.cboCards.Location = New System.Drawing.Point(7, 66)
            Me.cboCards.Margin = New System.Windows.Forms.Padding(2)
            Me.cboCards.Name = "cboCards"
            Me.cboCards.Size = New System.Drawing.Size(131, 21)
            Me.cboCards.TabIndex = 25
            '
            'txtPaymentValue
            '
            Me.txtPaymentValue.Location = New System.Drawing.Point(146, 29)
            Me.txtPaymentValue.Margin = New System.Windows.Forms.Padding(2)
            Me.txtPaymentValue.Name = "txtPaymentValue"
            Me.txtPaymentValue.Size = New System.Drawing.Size(102, 20)
            Me.txtPaymentValue.TabIndex = 23
            '
            'lblPayment
            '
            Me.lblPayment.AutoSize = True
            Me.lblPayment.Location = New System.Drawing.Point(8, 14)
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
            Me.grdPayment.Location = New System.Drawing.Point(311, 15)
            Me.grdPayment.Margin = New System.Windows.Forms.Padding(2)
            Me.grdPayment.Name = "grdPayment"
            Me.grdPayment.Size = New System.Drawing.Size(255, 83)
            Me.grdPayment.TabIndex = 1
            Me.grdPayment.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
            Me.grdPayment.TabStop = False
            '
            'DataGridTableStyle1
            '
            Me.DataGridTableStyle1.DataGrid = Me.grdPayment
            Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.dgtcPaymentMethod, Me.dgtcValue, Me.dgtcVoucher})
            Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.DataGridTableStyle1.ReadOnly = True
            '
            'dgtcPaymentMethod
            '
            Me.dgtcPaymentMethod.Format = ""
            Me.dgtcPaymentMethod.FormatInfo = Nothing
            Me.dgtcPaymentMethod.HeaderText = "Forma de Pago"
            Me.dgtcPaymentMethod.Width = 90
            '
            'dgtcValue
            '
            Me.dgtcValue.Format = "###,###,###.00"
            Me.dgtcValue.FormatInfo = Nothing
            Me.dgtcValue.HeaderText = "Valor"
            Me.dgtcValue.Width = 60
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
            Me.cboPaymentMethod.Location = New System.Drawing.Point(7, 29)
            Me.cboPaymentMethod.Margin = New System.Windows.Forms.Padding(2)
            Me.cboPaymentMethod.Name = "cboPaymentMethod"
            Me.cboPaymentMethod.Size = New System.Drawing.Size(131, 21)
            Me.cboPaymentMethod.TabIndex = 22
            '
            'cmdOk
            '
            Me.cmdOk.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.cmdOk.Location = New System.Drawing.Point(434, 450)
            Me.cmdOk.Margin = New System.Windows.Forms.Padding(2)
            Me.cmdOk.Name = "cmdOk"
            Me.cmdOk.Size = New System.Drawing.Size(65, 23)
            Me.cmdOk.TabIndex = 30
            Me.cmdOk.Text = "Aceptar"
            Me.cmdOk.UseVisualStyleBackColor = False
            '
            'cmdCancel
            '
            Me.cmdCancel.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.cmdCancel.Location = New System.Drawing.Point(506, 450)
            Me.cmdCancel.Margin = New System.Windows.Forms.Padding(2)
            Me.cmdCancel.Name = "cmdCancel"
            Me.cmdCancel.Size = New System.Drawing.Size(64, 23)
            Me.cmdCancel.TabIndex = 28
            Me.cmdCancel.Text = "Cancelar"
            Me.cmdCancel.UseVisualStyleBackColor = False
            '
            'frmPlans
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.ClientSize = New System.Drawing.Size(577, 481)
            Me.Controls.Add(Me.cmdCancel)
            Me.Controls.Add(Me.cmdOk)
            Me.Controls.Add(Me.GroupBox2)
            Me.Controls.Add(Me.GroupBox1)
            Me.Controls.Add(Me.gbPayments)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.Margin = New System.Windows.Forms.Padding(2)
            Me.Name = "frmPlans"
            Me.Text = "Planes"
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            Me.GroupBox2.ResumeLayout(False)
            Me.GroupBox2.PerformLayout()
            Me.GroupBox3.ResumeLayout(False)
            Me.GroupBox3.PerformLayout()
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
#Region "Variables"
        'Variables Privadas
        Public fromDA As Boolean
        Private dsFile As DataSet
        Private mIntActualElement As Integer
        Private mIntActualRow As Integer
        Private mIntCustomerId As Integer
        Private oParams As Collection
        Private bLoadReasonCode As Boolean
        Private bLoadCCenter As Boolean
        Private bLoadEmployeeId As Boolean
        Private mdsProduct As DataSet
        Private mdsPaymentCharacteristics As DataSet
        Private mbNewItem As Boolean
        Private ActualTicketRow As Integer
        Private mintProductTypeId As Integer
        Private dssuppliers As DataSet
        Private dssupplierService As DataSet
        Private bCancel As Boolean
        Private dsTaxesAndAirports As DataSet
        Private decTotal As Decimal
        Private SubProductTiketID As Integer
        Private objParameters As Collection
        Private mstrCustomerName As String
        Private PushCancelButton As Boolean
        Private mblnBoleto As Boolean
        Private mblnTerrestre As Boolean

        'Constantes
        Const PRODUCTS As Integer = 0
        Const SUBPRODUCTS As Integer = 1
        Const PRODUCTTYPES As Integer = 2
        Const PATMENTCARDSTABLE As Integer = 0
        Const PATMENTMETHODTABLE As Integer = 1
        Const AIRPORTSTABLE As Integer = 1

        'Variables Publicas
        Public ReadOnlyItem As Boolean
#End Region

#Region "Properties"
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

        Public Property Save() As Boolean
            Get
                Return bCancel
            End Get
            Set(ByVal Value As Boolean)
                bCancel = Value
            End Set
        End Property
#End Region

        Private Sub frmAirSegment_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Call LoadCustomerCbo(bLoadReasonCode, bLoadCCenter, bLoadEmployeeId)
            Call LoadSuppliers()
            Call LoadProducts()
            Call LoadServiceSuppliers()
            Call LoadPayModes()
            'If Not ReadOnlyItem Then
            Call LoadCboPaymentMethods()
            Call PopulatePayments(0)
            'End If

            Call AssignExtendedProp()

            If Not Me.NewItem Then
                Call LoadPlanProduct()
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
        End Sub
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

        Private Sub LoadProducts()
            Dim dr As DataRow
            RemoveHandler cboProducts.SelectedIndexChanged, AddressOf cboProducts_SelectedIndexChanged
            Dim dv As New DataView(mdsProduct.Tables(PRODUCTS), "productTypeId=" & mintProductTypeId, "", DataViewRowState.CurrentRows)
            cboProducts.DataSource = dv
            cboProducts.DisplayMember = "Description"
            cboProducts.ValueMember = "ID"
            AddHandler cboProducts.SelectedIndexChanged, AddressOf cboProducts_SelectedIndexChanged

            Call RefreshSuppliers()
        End Sub

        Private Function ExistTicketInPlan() As Boolean
            Dim dr() As DataRow
            Const AEREO As Integer = 1

            dr = mdsProduct.Tables(SUBPRODUCTS).Select("SubProductTypeID=" & AEREO & " AND PRODUCTID=" & cboProducts.SelectedValue)

            If dr.GetLength(0) > 0 Then
                mblnBoleto = True
                Return True
            Else
                mblnBoleto = False
                Return False
            End If
        End Function

        Private Function ExistTerrestreInPlan() As Boolean
            Dim dr() As DataRow
            Const TERRESTRE As Integer = 2

            dr = mdsProduct.Tables(SUBPRODUCTS).Select("SubProductTypeID=" & TERRESTRE & " AND PRODUCTID=" & cboProducts.SelectedValue)

            If dr.GetLength(0) > 0 Then
                mblnTerrestre = True
                Return True
            Else
                mblnTerrestre = False
                Return False
            End If
        End Function

        Private Sub LoadPlanProduct()
            Call PopulateTicket()
            Call PopulateFileDetail()
            Call populateThirdPartyPlan()

            If ReadOnlyItem Then
                Call LockControls()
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
                    .GridColumnStyles(2).MappingName = "VoucherNumber"
                End With

                If (dvPayment.Count > 0 And dvPayment.Item(0).Item(2) <> 2) Then
                    cboPaymentMethod.SelectedValue = dvPayment.Item(0).Item(2)
                    cboCards.SelectedValue = dvPayment.Item(0).Item(4)
                    txtVoucher.Text = dvPayment.Item(0).Item(5).ToString()
                    txtAuthorization.Text = dvPayment.Item(0).Item(8).ToString()
                End If
            Catch ex As Exception

            End Try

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
            Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation

            odb.UDLFile = System.Environment.SystemDirectory & "/databasesconnections/" & gstrBackOfficeUDLName
            odb.SPName = "SP_LISTSUBPRODUCTSUPPLIER"
            odb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            oParams = New Collection

            AddParameter("@intTravelAgencyBranchID", gintTravelAgencyBranchID, DbType.Int64)

            If odb.ExecuteSP(oParams) Then
                dssuppliers = odb.Dataset
            End If

        End Function

        Public Function LoadServiceSuppliers()
            Const ALLSUPPLIERS As Integer = -1
            Dim oSupplier As New Suppliers.clsSuppliers
            oSupplier.UdlFileName = gstrBackOfficeUDLName
            oSupplier.ThirdParty.TravelAgencyBranchID = gintTravelAgencyBranchID
            dssupplierService = oSupplier.List(ALLSUPPLIERS)
            oSupplier = Nothing

            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.SPName = "sp_ListSuppliersFromProductT"

            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            objParameters = New Collection
            AddParameteron("@intProductId", DbType.Int32, -1, ParameterDirection.Input)
            AddParameteron("@intTravelAgencyBranchID", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)

            If objDatabase.ExecuteSP(objParameters) Then

                Dim dssupplierson As DataSet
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

        Public Function LockControls()
            cboCards.Enabled = False
            cboPaymentMethod.Enabled = False
            gbPayments.Enabled = False
            cboSupplier.Enabled = False
            cboProducts.Enabled = False
            txtFare.Enabled = False
            txtSerie.Enabled = False
            txtTktNumber.Enabled = False
            txtTotal.Enabled = False
            txtPaymentValue.Enabled = False
            txtPaxFname.Enabled = False
            txtPaxLName.Enabled = False
            txtReferenceFareDIAN.Enabled = False
        End Function

        Public Function MapDataset(ByRef File As DataSet)
            dsFile = File
        End Function

        Private Function PopulateTicket()
            Dim dv As DataView
            Dim drTicket() As DataRow
            drTicket = dsFile.Tables("Ticket").Select("Element=" & mIntActualElement)
            If drTicket.GetLength(0) > 0 Then
                txtSerie.Text = drTicket(0).Item("SerieNumber")
                txtTktNumber.Text = drTicket(0).Item("TicketNumber")
            End If
        End Function

        Private Function PopulateFileDetail()
            Dim dv As DataView
            Dim drFileDetail() As DataRow

            drFileDetail = dsFile.Tables("Filedetails").Select("Element=" & mIntActualElement)
            If drFileDetail.GetLength(0) > 0 Then
                txtFare.Text = Format(drFileDetail(0).Item("Fare"), "###,###,###.00")
                txtTotal.Text = drFileDetail(0).Item("FareWithTaxes")
                txtPaxFname.Text = drFileDetail(0).Item("PaxFirstName")
                txtPaxLName.Text = drFileDetail(0).Item("PaxLastName")
                cboProducts.SelectedValue = drFileDetail(0).Item("ProductID")
                If Not IsDBNull(drFileDetail(0).Item("ModesPayment")) Then
                    ComboBoxPayMode.SelectedValue = drFileDetail(0).Item("ModesPayment")
                Else
                    ComboBoxPayMode.SelectedValue = 0
                End If
            End If
        End Function

        Private Function populateThirdPartyPlan()
            Dim dv As DataView
            Dim drPlan() As DataRow

            drPlan = dsFile.Tables("ThirdPartyPlans").Select("Element=" & mIntActualElement)
            If drPlan.GetLength(0) > 0 Then
                nudAdults.Value = drPlan(0).Item("AdultsNumber")
                nudChildren.Value = drPlan(0).Item("ChildrenNumber")
                txtObservations.Text = drPlan(0).Item("Observations")
                txtLocalizador.Text = drPlan(0).Item("Localizador")
                txtacomadation.Text = drPlan(0).Item("Accomodation")
                txtFeeding.Text = drPlan(0).Item("Feeding")
                nudNights.Value = drPlan(0).Item("Nights")
                nudDays.Value = drPlan(0).Item("Days")
                dtpInitialdate.Value = drPlan(0).Item("InitialDate")
                dtpFinalDate.Value = drPlan(0).Item("FinalDate")
                cboServiceSupplier.SelectedValue = drPlan(0).Item("ServiceSupplier")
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
                                MessageBox.Show("Empleado no cargado, "", MessageBoxButtons.OK, MessageBoxIcon.Error")
                            End Try
                        End If

                    End If
                End If
            End If
        End Sub

        Private Sub cboProducts_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboProducts.SelectedIndexChanged
            Call VerifyPlan()
            Call RefreshSuppliers()
        End Sub

        Private Sub VerifyPlan()
            Dim dr() As DataRow
            Dim i As Integer
            Dim Fare As Decimal
            Dim Total As Decimal

            If Me.NewItem Then
                If ExistTicketInPlan() Then
                    txtSerie.Enabled = True
                    txtTktNumber.Enabled = True
                    cboSupplier.Enabled = True
                Else
                    txtSerie.Enabled = False
                    txtTktNumber.Enabled = False
                    cboSupplier.Enabled = False
                End If

                If ExistTerrestreInPlan() Then
                    txtLocalizador.Enabled = True
                    nudAdults.Enabled = True
                    nudChildren.Enabled = True
                    txtFeeding.Enabled = True
                    nudNights.Enabled = True
                    nudDays.Enabled = True
                    dtpInitialdate.Enabled = True
                    dtpFinalDate.Enabled = True
                    txtacomadation.Enabled = True
                    txtObservations.Enabled = True

                Else
                    txtLocalizador.Enabled = False
                    nudAdults.Enabled = False
                    nudChildren.Enabled = False
                    txtFeeding.Enabled = False
                    nudNights.Enabled = False
                    nudDays.Enabled = False
                    dtpInitialdate.Enabled = False
                    dtpFinalDate.Enabled = False
                    txtacomadation.Enabled = False
                    txtObservations.Enabled = False
                End If
            End If

            'Totalizar Plan
            dr = mdsProduct.Tables(SUBPRODUCTS).Select("ProductID=" & cboProducts.SelectedValue)

            For i = 0 To dr.GetLength(0) - 1
                Fare += dr(i).Item("Fare")
                'If Not IsDBNull(dr(i).Item("FareWithTaxes")) Then
                Total += dr(i).Item("FareWithTaxes")
                'Else
                '  Total += Fare
                'End If
                'tomo Id del Subproducto TKT
                If dr(i).Item("SubProductTypeID") = 1 Then
                    SubProductTiketID = dr(i).Item("ID")
                End If

            Next
            txtFare.Text = Format(Fare, "###,###,###.00")



            If Fare > 0 Then
                txtReferenceFareDIAN.Enabled = False
                txtReferenceFareDIAN.Text = "0"
            Else
                txtReferenceFareDIAN.Enabled = True
            End If


            txtTotal.Text = Format(Total, "###,###,###.00")
            '' Elkin Ramirez No llevaba el valor a la forma de pago
            txtPaymentValue.Text = Format(Total, "###,###,###.00")

        End Sub

        Private Function RefreshSuppliers()
            If Not cboProducts.SelectedValue Is Nothing Then
                Dim dv As New DataView(dssuppliers.Tables(0), "SubProductID=" & SubProductTiketID, "", DataViewRowState.CurrentRows)
                cboSupplier.DataSource = dv
                cboSupplier.DisplayMember = "AmadeusIataCode"
                cboSupplier.ValueMember = "SupplierID"
            End If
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
                Voucher = txtVoucher.Text
                CardId = cboCards.SelectedValue
            End If
            dr = dsFile.Tables("Payments").NewRow
            dr.Item("Id") = dsFile.Tables("Payments").Rows.Count + 1
            dr.Item("PaymentMethodId") = cboPaymentMethod.SelectedValue
            dr.Item("PaymentMethodDesc") = cboPaymentMethod.Text
            dr.Item("FileDetailId") = Me.ActualElement
            dr.Item("Element") = Me.ActualElement
            dr.Item("Authorization") = txtAuthorization.Text
            dr.Item("Value") = CDec(txtPaymentValue.Text)
            dr.Item("VoucherNumber") = Voucher
            If CardId <> 0 Then dr.Item("CardId") = CardId
            dsFile.Tables("Payments").Rows.Add(dr)

            PopulatePayments(dr.Item("Id"))

        End Sub

        Private Sub txtFare_LostFocus(ByVal sender As System.Object, ByVal e As System.EventArgs)
            If IsNumeric(txtFare.Text) Then
                decTotal = CDec(txtFare.Text) + TaxesTotal()
                txtTotal.Text = decTotal
            End If
        End Sub

        Private Function TaxesTotal() As Decimal
            Dim dr As DataRow
            Dim decTTotal As Decimal
            For Each dr In dsFile.Tables("Payments").Rows
                decTTotal += dr.Item("Value")
            Next
        End Function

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

            End If
            Me.Save = False
            Me.Hide()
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
        Private Function ValidatePayment() As Boolean
            Dim drPayment() As DataRow
            Dim dr As DataRow
            Dim TotalPayment As Long
            drPayment = dsFile.Tables("Payments").Select("Element=" & Me.ActualElement)
            For Each dr In drPayment
                TotalPayment += dr.Item("Value")
            Next
            If Len(Trim(txtTotal.Text)) = 0 Then
                Return False
            End If
            If TotalPayment <> CLng(txtTotal.Text) Then
                Return False
            Else
                Return True
            End If
        End Function

        Private Sub cmdOk_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdOk.Click
            If ValidateTicket() Then
                Dim dt As Date
                Dim intIndex As Integer

                If Me.NewItem Then
                    Dim dr As DataRow
                    Const DUMMY_VALUE As Integer = 0
                    If txtSerie.Enabled = True Then
                        dr = dsFile.Tables("Ticket").NewRow()
                        dr.Item("Element") = Me.ActualElement
                        dr.Item("Id") = Me.ActualElement
                        dr.Item("FileDetailId") = Me.ActualElement
                        dr.Item("IsChecked") = 0
                        dr.Item("IsConjunted") = 0
                        dr.Item("IsElectronic") = 0
                        dr.Item("SerieNumber") = txtSerie.Text
                        dr.Item("TicketNumber") = txtTktNumber.Text
                        If cboSupplier.Enabled Then
                            dr.Item("SupplierId") = cboSupplier.SelectedValue
                        Else
                            dr.Item("SupplierId") = 0
                        End If

                        dsFile.Tables("Ticket").Rows.Add(dr)
                    End If

                    If cboSupplier.Enabled Then
                        dsFile.Tables("FileDetails").Rows(Me.ActualRow).Item("SupplierId") = cboSupplier.SelectedValue
                    Else
                        dsFile.Tables("FileDetails").Rows(Me.ActualRow).Item("SupplierId") = 10
                    End If

                    'dsFile.Tables("FileDetails").Rows(Me.ActualRow).Item("SupplierId") = cboSupplier.SelectedValue
                    dsFile.Tables("FileDetails").Rows(Me.ActualRow).Item("SupplierName") = cboSupplier.Text
                    dsFile.Tables("FileDetails").Rows(Me.ActualRow).Item("Fare") = CDec(txtFare.Text)
                    dsFile.Tables("FileDetails").Rows(Me.ActualRow).Item("FarewithTaxes") = CDec(txtTotal.Text)
                    dsFile.Tables("FileDetails").Rows(Me.ActualRow).Item("ProductID") = cboProducts.SelectedValue
                    dsFile.Tables("FileDetails").Rows(Me.ActualRow).Item("AmadeusValidationValue") = txtSerie.Text & "-" & txtTktNumber.Text
                    dsFile.Tables("FileDetails").Rows(Me.ActualRow).Item("PaxLastName") = txtPaxLName.Text
                    dsFile.Tables("FileDetails").Rows(Me.ActualRow).Item("PaxFirstName") = txtPaxFname.Text

                    dsFile.Tables("FileDetails").Rows(Me.ActualRow).Item("ModesPayment") = ComboBoxPayMode.SelectedValue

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

                    If bLoadReasonCode Then
                        dsFile.Tables("Filedetails").Rows(Me.ActualRow).Item("CReasonCodeId") = cboReasonCode.SelectedValue
                        dsFile.Tables("Filedetails").Rows(Me.ActualRow).Item("ReasonCodeDesc") = cboReasonCode.Text
                    End If

                    If bLoadCCenter Then
                        dsFile.Tables("Filedetails").Rows(Me.ActualRow).Item("CCostCenterId") = cboCostCenter.SelectedValue
                        dsFile.Tables("Filedetails").Rows(Me.ActualRow).Item("CostCenterDesc") = cboCostCenter.Text
                    End If

                    If bLoadEmployeeId Then
                        dsFile.Tables("Filedetails").Rows(Me.ActualRow).Item("CEmyId") = cboEmployeeId.SelectedValue
                        dsFile.Tables("Filedetails").Rows(Me.ActualRow).Item("EmployeeIdDesc") = cboEmployeeId.Text
                    End If

                    dsFile.Tables("FileDetails").Rows(intIndex).Item("ReferenceFareDIAN") = txtReferenceFareDIAN.Text

                    Me.Save = True
                End If
                Me.Hide()
            End If
        End Sub

        Private Function ValidateTicket() As Boolean
            Dim bresult As Boolean
            Dim strMessage As String
            bresult = True

            If txtSerie.Enabled Then
                If Len(txtSerie.Text) = 0 Then
                    strMessage += "-Serie del Tiquete no Valida" & vbNewLine
                    bresult = False
                End If
                If Len(Trim(txtTktNumber.Text)) = 0 Then
                    strMessage += "-Numero de Tiquete no Valido" & vbNewLine
                    bresult = False
                End If
                If cboSupplier.SelectedValue Is Nothing Then
                    strMessage += "-Proveedor no Valido" & vbNewLine
                    bresult = False
                End If
                If bresult Then   ' todo esta Ok, entonces verifico stock
                    If Not IsTicketInStock() Then
                        strMessage += "Tiquete no se encontro en el Stock"
                        bresult = False
                    End If
                End If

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


            If Not ValidatePayment() Then
                strMessage += "-Total de pagos no coincide con el valor del Producto"
                bresult = False
            End If
            If Not ValidateTCDUMMY() Then
                strMessage += "La Forma de Pago TC DUMMY no es valida" & vbNewLine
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

        ''' <summary>
        ''' Valida la información del proveedor 
        ''' </summary>
        ''' <returns>Boolean</returns>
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



        Private Function IsTicketInStock() As Boolean
            Dim oTicket As New clsTicket
            Dim dr As DataRow

            Const NATIONAL As Integer = 1
            Const PORFACTURAR As Integer = 2
            oTicket.UDLFileName = gstrBackOfficeUDLName
            oTicket.Serie = Trim(txtSerie.Text)
            oTicket.Number = Trim(txtTktNumber.Text)


            Dim drRows() As DataRow
            drRows = mdsProduct.Tables(SUBPRODUCTS).Select("ProductId=" & cboProducts.SelectedValue)

            For Each dr In drRows
                If dr.Item("SubProductTypeID") = 1 Then oTicket.National = True
            Next


            oTicket.StateId = PORFACTURAR

            oTicket.SupplierId = cboSupplier.SelectedValue

            oTicket.TravelAgencyBranchID = gintTravelAgencyBranchID
            Return oTicket.ExistInStock

        End Function

        Private Sub frmPlans_Closing(ByVal sender As Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles MyBase.Closing
            If Not Me.Save And Not PushCancelButton Then
                Call Cancel()
            End If
        End Sub

        Private Sub cmdCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdCancel.Click
            Call Cancel()
            PushCancelButton = True
        End Sub

        Private Sub txtReferenceValue_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtReferenceValue.KeyPress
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

        Private Sub txtPaymentValue_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtPaymentValue.LostFocus
            If IsNumeric(txtPaymentValue.Text) Then
                txtPaymentValue.Text = Format(CDec(txtPaymentValue.Text), "###,###,###.00")
            End If
        End Sub

        Private Sub txtReferenceValue_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtReferenceValue.LostFocus
            If IsNumeric(txtReferenceValue.Text) Then
                txtReferenceValue.Text = Format(CDec(txtReferenceValue.Text), "###,###,###.00")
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

        Private Sub txtSerie_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSerie.TextChanged
            If Len(txtSerie.Text) = 4 Then txtTktNumber.Focus()
        End Sub

        Private Sub txtSerie_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSerie.LostFocus
            Dim oticket As clsTicket
            Dim dsTicket As DataSet
            Dim ENPROCESO As Integer = 5

            If txtSerie.Text.Length = 4 And Len(txtTktNumber.Text) = 0 Then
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

        Private Sub txtReferenceFareDIAN_TextChanged(sender As Object, e As EventArgs) Handles txtReferenceFareDIAN.TextChanged
            Try

                If String.IsNullOrEmpty(txtReferenceFareDIAN.Text) Or (Not String.IsNullOrEmpty(txtReferenceFareDIAN.Text) AndAlso IsNumeric(txtReferenceFareDIAN.Text) AndAlso Convert.ToDecimal(txtReferenceFareDIAN.Text) = 0) Then
                    txtFare.Enabled = True
                Else
                    txtFare.Enabled = False
                End If

            Catch ex As Exception
                MessageBox.Show(ex.Message)
            End Try
        End Sub
    End Class
End Namespace

