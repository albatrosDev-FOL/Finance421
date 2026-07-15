Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.IO
Imports System.Configuration

Namespace Billing_IO
    Public Class frmBillReference
        'Inherits System.Windows.Forms.Form
        Inherits IntegraMenuUserC.ucIntegraBase
        Private mdsPaymentCharacteristics As DataSet


        Public Event Desechar(ByVal TagID As Integer)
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
        Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents gpbCustomer As System.Windows.Forms.GroupBox
        Friend WithEvents Label1 As IntegraMenuUserC.uscLabel
        Friend WithEvents cmdCustomerSearch As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents lblCustomer As IntegraMenuUserC.uscLabel
        Friend WithEvents txtCustomer As System.Windows.Forms.TextBox
        Friend WithEvents txtIdentification As System.Windows.Forms.TextBox
        Friend WithEvents dtgReferences As System.Windows.Forms.DataGrid
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn4 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn5 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents cmdBill As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdDeleteItem As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents lblAddress As IntegraMenuUserC.uscLabel
        Friend WithEvents Panel1 As System.Windows.Forms.Panel
        Friend WithEvents tabListDetail As System.Windows.Forms.TabControl
        Friend WithEvents TabPage1 As System.Windows.Forms.TabPage
        Friend WithEvents TabPrint As System.Windows.Forms.TabPage
        Friend WithEvents btnExportar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents Print As IntegraMenuUserC.uscIntegraBoton
        Private WithEvents PrintViewer As CrystalDecisions.Windows.Forms.CrystalReportViewer
        Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
        Friend WithEvents lblRemision As IntegraMenuUserC.uscLabel
        Friend WithEvents txtreferenceNumber As System.Windows.Forms.TextBox
        Friend WithEvents dtpEndDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents dtpInitialDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents Label3 As IntegraMenuUserC.uscLabel
        Friend WithEvents lblinitialDate As IntegraMenuUserC.uscLabel
        Friend WithEvents cboCoin As System.Windows.Forms.ComboBox
        Friend WithEvents lblCoin As IntegraMenuUserC.uscLabel
        Friend WithEvents cmdLoadReferencesByCust As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents Label2 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label4 As IntegraMenuUserC.uscLabel
        Friend WithEvents cboCosto As System.Windows.Forms.ComboBox
        Friend WithEvents cboEmpleado As System.Windows.Forms.ComboBox
        Friend WithEvents Label8 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label9 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label10 As IntegraMenuUserC.uscLabel
        Friend WithEvents cboVendedor As System.Windows.Forms.ComboBox
        Friend WithEvents cboProveedor As System.Windows.Forms.ComboBox
        Friend WithEvents cboTiqueteador As System.Windows.Forms.ComboBox
        Friend WithEvents cmdAceptar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdCancelar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents grdRemisionh As System.Windows.Forms.DataGrid
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTableStyle2 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn6 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn7 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn8 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn9 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn10 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn11 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn12 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn13 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn14 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn20 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn15 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn16 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn17 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn18 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn19 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn21 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn22 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents Panel3 As System.Windows.Forms.Panel
        Friend WithEvents Panel2 As System.Windows.Forms.Panel
        Friend WithEvents DGTCTotal As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents dgtcFare As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents dgtcDocument As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents dgtcTitular As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents dgtcProduct As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents Panel4 As System.Windows.Forms.Panel
        Friend WithEvents Panel5 As System.Windows.Forms.Panel
        Friend WithEvents DataGridTextBoxColumn23 As DataGridTextBoxColumn
        Friend WithEvents lblTotalI As IntegraMenuUserC.uscLabel
        Friend WithEvents lblTotalItems As IntegraMenuUserC.uscLabel
        Friend WithEvents lblPayment As IntegraMenuUserC.uscLabel
        Friend WithEvents cboPaymentMethod As ComboBox
        Friend WithEvents txtAddress As System.Windows.Forms.TextBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmBillReference))
            Me.cmdBill = New IntegraMenuUserC.uscIntegraBoton()
            Me.GroupBox2 = New System.Windows.Forms.GroupBox()
            Me.Panel4 = New System.Windows.Forms.Panel()
            Me.Panel5 = New System.Windows.Forms.Panel()
            Me.grdRemisionh = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn6 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn7 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn8 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn9 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn10 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn11 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn12 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn13 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn14 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn20 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn21 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn22 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn23 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTableStyle2 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn15 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn16 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn17 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn18 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn19 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.dtgReferences = New System.Windows.Forms.DataGrid()
            Me.Panel2 = New System.Windows.Forms.Panel()
            Me.cmdDeleteItem = New IntegraMenuUserC.uscIntegraBoton()
            Me.Panel3 = New System.Windows.Forms.Panel()
            Me.gpbCustomer = New System.Windows.Forms.GroupBox()
            Me.lblAddress = New IntegraMenuUserC.uscLabel()
            Me.txtAddress = New System.Windows.Forms.TextBox()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.cmdCustomerSearch = New IntegraMenuUserC.uscIntegraBoton()
            Me.lblCustomer = New IntegraMenuUserC.uscLabel()
            Me.txtCustomer = New System.Windows.Forms.TextBox()
            Me.txtIdentification = New System.Windows.Forms.TextBox()
            Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn5 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.Panel1 = New System.Windows.Forms.Panel()
            Me.lblTotalI = New IntegraMenuUserC.uscLabel()
            Me.lblTotalItems = New IntegraMenuUserC.uscLabel()
            Me.cmdCancelar = New IntegraMenuUserC.uscIntegraBoton()
            Me.cmdAceptar = New IntegraMenuUserC.uscIntegraBoton()
            Me.GroupBox3 = New System.Windows.Forms.GroupBox()
            Me.lblPayment = New IntegraMenuUserC.uscLabel()
            Me.cboPaymentMethod = New System.Windows.Forms.ComboBox()
            Me.Label8 = New IntegraMenuUserC.uscLabel()
            Me.Label9 = New IntegraMenuUserC.uscLabel()
            Me.Label10 = New IntegraMenuUserC.uscLabel()
            Me.cboVendedor = New System.Windows.Forms.ComboBox()
            Me.cboProveedor = New System.Windows.Forms.ComboBox()
            Me.cboTiqueteador = New System.Windows.Forms.ComboBox()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.Label4 = New IntegraMenuUserC.uscLabel()
            Me.cboCosto = New System.Windows.Forms.ComboBox()
            Me.cboEmpleado = New System.Windows.Forms.ComboBox()
            Me.lblRemision = New IntegraMenuUserC.uscLabel()
            Me.txtreferenceNumber = New System.Windows.Forms.TextBox()
            Me.dtpEndDate = New System.Windows.Forms.DateTimePicker()
            Me.dtpInitialDate = New System.Windows.Forms.DateTimePicker()
            Me.Label3 = New IntegraMenuUserC.uscLabel()
            Me.lblinitialDate = New IntegraMenuUserC.uscLabel()
            Me.cboCoin = New System.Windows.Forms.ComboBox()
            Me.lblCoin = New IntegraMenuUserC.uscLabel()
            Me.cmdLoadReferencesByCust = New IntegraMenuUserC.uscIntegraBoton()
            Me.tabListDetail = New System.Windows.Forms.TabControl()
            Me.TabPage1 = New System.Windows.Forms.TabPage()
            Me.TabPrint = New System.Windows.Forms.TabPage()
            Me.btnExportar = New IntegraMenuUserC.uscIntegraBoton()
            Me.Print = New IntegraMenuUserC.uscIntegraBoton()
            Me.PrintViewer = New CrystalDecisions.Windows.Forms.CrystalReportViewer()
            Me.DGTCTotal = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.dgtcFare = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.dgtcDocument = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.dgtcTitular = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.dgtcProduct = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.GroupBox2.SuspendLayout()
            Me.Panel4.SuspendLayout()
            Me.Panel5.SuspendLayout()
            CType(Me.grdRemisionh, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.dtgReferences, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.Panel2.SuspendLayout()
            Me.gpbCustomer.SuspendLayout()
            Me.Panel1.SuspendLayout()
            Me.GroupBox3.SuspendLayout()
            Me.tabListDetail.SuspendLayout()
            Me.TabPage1.SuspendLayout()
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
            'cmdBill
            '
            Me.cmdBill.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.cmdBill.Location = New System.Drawing.Point(824, 489)
            Me.cmdBill.Name = "cmdBill"
            Me.cmdBill.Size = New System.Drawing.Size(72, 22)
            Me.cmdBill.TabIndex = 17
            Me.cmdBill.Text = "Facturar"
            Me.cmdBill.UseVisualStyleBackColor = False
            Me.cmdBill.Visible = False
            '
            'GroupBox2
            '
            Me.GroupBox2.Controls.Add(Me.Panel4)
            Me.GroupBox2.Location = New System.Drawing.Point(12, 198)
            Me.GroupBox2.Name = "GroupBox2"
            Me.GroupBox2.Size = New System.Drawing.Size(1049, 265)
            Me.GroupBox2.TabIndex = 32
            Me.GroupBox2.TabStop = False
            Me.GroupBox2.Text = "Listado de Remisiones a facturar"
            '
            'Panel4
            '
            Me.Panel4.Controls.Add(Me.Panel5)
            Me.Panel4.Controls.Add(Me.dtgReferences)
            Me.Panel4.Controls.Add(Me.Panel2)
            Me.Panel4.Dock = System.Windows.Forms.DockStyle.Fill
            Me.Panel4.Location = New System.Drawing.Point(3, 16)
            Me.Panel4.Name = "Panel4"
            Me.Panel4.Size = New System.Drawing.Size(1043, 246)
            Me.Panel4.TabIndex = 0
            '
            'Panel5
            '
            Me.Panel5.Controls.Add(Me.grdRemisionh)
            Me.Panel5.Dock = System.Windows.Forms.DockStyle.Fill
            Me.Panel5.Location = New System.Drawing.Point(0, 29)
            Me.Panel5.Name = "Panel5"
            Me.Panel5.Size = New System.Drawing.Size(1043, 217)
            Me.Panel5.TabIndex = 19
            '
            'grdRemisionh
            '
            Me.grdRemisionh.DataMember = ""
            Me.grdRemisionh.Dock = System.Windows.Forms.DockStyle.Fill
            Me.grdRemisionh.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdRemisionh.Location = New System.Drawing.Point(0, 0)
            Me.grdRemisionh.Name = "grdRemisionh"
            Me.grdRemisionh.Size = New System.Drawing.Size(1043, 217)
            Me.grdRemisionh.TabIndex = 17
            Me.grdRemisionh.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1, Me.DataGridTableStyle2})
            '
            'DataGridTableStyle1
            '
            Me.DataGridTableStyle1.DataGrid = Me.grdRemisionh
            Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn6, Me.DataGridTextBoxColumn7, Me.DataGridTextBoxColumn8, Me.DataGridTextBoxColumn9, Me.DataGridTextBoxColumn10, Me.DataGridTextBoxColumn11, Me.DataGridTextBoxColumn12, Me.DataGridTextBoxColumn13, Me.DataGridTextBoxColumn14, Me.DataGridTextBoxColumn20, Me.DataGridTextBoxColumn21, Me.DataGridTextBoxColumn22, Me.DataGridTextBoxColumn23})
            Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn6
            '
            Me.DataGridTextBoxColumn6.Format = ""
            Me.DataGridTextBoxColumn6.FormatInfo = Nothing
            Me.DataGridTextBoxColumn6.HeaderText = "Número Remisión"
            Me.DataGridTextBoxColumn6.Width = 75
            '
            'DataGridTextBoxColumn7
            '
            Me.DataGridTextBoxColumn7.Format = ""
            Me.DataGridTextBoxColumn7.FormatInfo = Nothing
            Me.DataGridTextBoxColumn7.HeaderText = "Fecha"
            Me.DataGridTextBoxColumn7.Width = 75
            '
            'DataGridTextBoxColumn8
            '
            Me.DataGridTextBoxColumn8.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn8.Format = "###,###,###.00"
            Me.DataGridTextBoxColumn8.FormatInfo = Nothing
            Me.DataGridTextBoxColumn8.HeaderText = "Valor Remisión"
            Me.DataGridTextBoxColumn8.Width = 75
            '
            'DataGridTextBoxColumn9
            '
            Me.DataGridTextBoxColumn9.Format = ""
            Me.DataGridTextBoxColumn9.FormatInfo = Nothing
            Me.DataGridTextBoxColumn9.HeaderText = "C.Costo"
            Me.DataGridTextBoxColumn9.Width = 75
            '
            'DataGridTextBoxColumn10
            '
            Me.DataGridTextBoxColumn10.Format = ""
            Me.DataGridTextBoxColumn10.FormatInfo = Nothing
            Me.DataGridTextBoxColumn10.HeaderText = "ID Empleado"
            Me.DataGridTextBoxColumn10.Width = 75
            '
            'DataGridTextBoxColumn11
            '
            Me.DataGridTextBoxColumn11.Format = ""
            Me.DataGridTextBoxColumn11.FormatInfo = Nothing
            Me.DataGridTextBoxColumn11.HeaderText = "Vendedor"
            Me.DataGridTextBoxColumn11.Width = 75
            '
            'DataGridTextBoxColumn12
            '
            Me.DataGridTextBoxColumn12.Format = ""
            Me.DataGridTextBoxColumn12.FormatInfo = Nothing
            Me.DataGridTextBoxColumn12.HeaderText = "Tiqueteador"
            Me.DataGridTextBoxColumn12.Width = 75
            '
            'DataGridTextBoxColumn13
            '
            Me.DataGridTextBoxColumn13.Format = ""
            Me.DataGridTextBoxColumn13.FormatInfo = Nothing
            Me.DataGridTextBoxColumn13.HeaderText = "Proveedor"
            Me.DataGridTextBoxColumn13.Width = 75
            '
            'DataGridTextBoxColumn14
            '
            Me.DataGridTextBoxColumn14.Format = ""
            Me.DataGridTextBoxColumn14.FormatInfo = Nothing
            Me.DataGridTextBoxColumn14.HeaderText = "Observaciones"
            Me.DataGridTextBoxColumn14.Width = 120
            '
            'DataGridTextBoxColumn20
            '
            Me.DataGridTextBoxColumn20.Format = ""
            Me.DataGridTextBoxColumn20.FormatInfo = Nothing
            Me.DataGridTextBoxColumn20.HeaderText = "Id"
            Me.DataGridTextBoxColumn20.Width = 0
            '
            'DataGridTextBoxColumn21
            '
            Me.DataGridTextBoxColumn21.Format = ""
            Me.DataGridTextBoxColumn21.FormatInfo = Nothing
            Me.DataGridTextBoxColumn21.HeaderText = "idVen"
            Me.DataGridTextBoxColumn21.Width = 0
            '
            'DataGridTextBoxColumn22
            '
            Me.DataGridTextBoxColumn22.Format = ""
            Me.DataGridTextBoxColumn22.FormatInfo = Nothing
            Me.DataGridTextBoxColumn22.HeaderText = "idTiq"
            Me.DataGridTextBoxColumn22.Width = 0
            '
            'DataGridTextBoxColumn23
            '
            Me.DataGridTextBoxColumn23.Format = ""
            Me.DataGridTextBoxColumn23.FormatInfo = Nothing
            Me.DataGridTextBoxColumn23.HeaderText = "Cantidad Items"
            Me.DataGridTextBoxColumn23.Width = 75
            '
            'DataGridTableStyle2
            '
            Me.DataGridTableStyle2.DataGrid = Me.grdRemisionh
            Me.DataGridTableStyle2.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn15, Me.DataGridTextBoxColumn16, Me.DataGridTextBoxColumn17, Me.DataGridTextBoxColumn18, Me.DataGridTextBoxColumn19})
            Me.DataGridTableStyle2.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn15
            '
            Me.DataGridTextBoxColumn15.Format = ""
            Me.DataGridTextBoxColumn15.FormatInfo = Nothing
            Me.DataGridTextBoxColumn15.HeaderText = "Titular"
            Me.DataGridTextBoxColumn15.Width = 150
            '
            'DataGridTextBoxColumn16
            '
            Me.DataGridTextBoxColumn16.Format = ""
            Me.DataGridTextBoxColumn16.FormatInfo = Nothing
            Me.DataGridTextBoxColumn16.HeaderText = "Documento"
            Me.DataGridTextBoxColumn16.Width = 75
            '
            'DataGridTextBoxColumn17
            '
            Me.DataGridTextBoxColumn17.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn17.Format = "###,###,###.00"
            Me.DataGridTextBoxColumn17.FormatInfo = Nothing
            Me.DataGridTextBoxColumn17.HeaderText = "Tarifa"
            Me.DataGridTextBoxColumn17.Width = 120
            '
            'DataGridTextBoxColumn18
            '
            Me.DataGridTextBoxColumn18.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn18.Format = "###,###,###.00"
            Me.DataGridTextBoxColumn18.FormatInfo = Nothing
            Me.DataGridTextBoxColumn18.HeaderText = "Valor Total"
            Me.DataGridTextBoxColumn18.Width = 120
            '
            'DataGridTextBoxColumn19
            '
            Me.DataGridTextBoxColumn19.Format = ""
            Me.DataGridTextBoxColumn19.FormatInfo = Nothing
            Me.DataGridTextBoxColumn19.HeaderText = "Id"
            Me.DataGridTextBoxColumn19.Width = 0
            '
            'dtgReferences
            '
            Me.dtgReferences.AllowSorting = False
            Me.dtgReferences.DataMember = ""
            Me.dtgReferences.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.dtgReferences.Location = New System.Drawing.Point(39, 35)
            Me.dtgReferences.Name = "dtgReferences"
            Me.dtgReferences.ReadOnly = True
            Me.dtgReferences.Size = New System.Drawing.Size(568, 61)
            Me.dtgReferences.TabIndex = 16
            Me.dtgReferences.Visible = False
            '
            'Panel2
            '
            Me.Panel2.Controls.Add(Me.cmdDeleteItem)
            Me.Panel2.Dock = System.Windows.Forms.DockStyle.Top
            Me.Panel2.Location = New System.Drawing.Point(0, 0)
            Me.Panel2.Name = "Panel2"
            Me.Panel2.Size = New System.Drawing.Size(1043, 29)
            Me.Panel2.TabIndex = 18
            '
            'cmdDeleteItem
            '
            Me.cmdDeleteItem.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.cmdDeleteItem.Dock = System.Windows.Forms.DockStyle.Right
            Me.cmdDeleteItem.Location = New System.Drawing.Point(942, 0)
            Me.cmdDeleteItem.Name = "cmdDeleteItem"
            Me.cmdDeleteItem.Size = New System.Drawing.Size(101, 29)
            Me.cmdDeleteItem.TabIndex = 15
            Me.cmdDeleteItem.Text = "Eliminar Item"
            Me.cmdDeleteItem.UseVisualStyleBackColor = False
            '
            'Panel3
            '
            Me.Panel3.Location = New System.Drawing.Point(0, 0)
            Me.Panel3.Name = "Panel3"
            Me.Panel3.Size = New System.Drawing.Size(200, 100)
            Me.Panel3.TabIndex = 0
            '
            'gpbCustomer
            '
            Me.gpbCustomer.Controls.Add(Me.lblAddress)
            Me.gpbCustomer.Controls.Add(Me.txtAddress)
            Me.gpbCustomer.Controls.Add(Me.Label1)
            Me.gpbCustomer.Controls.Add(Me.cmdCustomerSearch)
            Me.gpbCustomer.Controls.Add(Me.lblCustomer)
            Me.gpbCustomer.Controls.Add(Me.txtCustomer)
            Me.gpbCustomer.Controls.Add(Me.txtIdentification)
            Me.gpbCustomer.Location = New System.Drawing.Point(7, 4)
            Me.gpbCustomer.Name = "gpbCustomer"
            Me.gpbCustomer.Size = New System.Drawing.Size(1046, 59)
            Me.gpbCustomer.TabIndex = 30
            Me.gpbCustomer.TabStop = False
            Me.gpbCustomer.Text = "Datos del Cliente."
            '
            'lblAddress
            '
            Me.lblAddress.AutoSize = True
            Me.lblAddress.Location = New System.Drawing.Point(570, 8)
            Me.lblAddress.Name = "lblAddress"
            Me.lblAddress.Size = New System.Drawing.Size(55, 13)
            Me.lblAddress.TabIndex = 109
            Me.lblAddress.Text = "Dirección:"
            '
            'txtAddress
            '
            Me.txtAddress.Location = New System.Drawing.Point(570, 25)
            Me.txtAddress.Name = "txtAddress"
            Me.txtAddress.ReadOnly = True
            Me.txtAddress.Size = New System.Drawing.Size(470, 20)
            Me.txtAddress.TabIndex = 108
            '
            'Label1
            '
            Me.Label1.AutoSize = True
            Me.Label1.Location = New System.Drawing.Point(4, 23)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(73, 13)
            Me.Label1.TabIndex = 15
            Me.Label1.Text = "Identificación:"
            '
            'cmdCustomerSearch
            '
            Me.cmdCustomerSearch.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.cmdCustomerSearch.Location = New System.Drawing.Point(217, 22)
            Me.cmdCustomerSearch.Name = "cmdCustomerSearch"
            Me.cmdCustomerSearch.Size = New System.Drawing.Size(24, 19)
            Me.cmdCustomerSearch.TabIndex = 2
            Me.cmdCustomerSearch.Text = "..."
            Me.cmdCustomerSearch.UseVisualStyleBackColor = False
            '
            'lblCustomer
            '
            Me.lblCustomer.AutoSize = True
            Me.lblCustomer.Location = New System.Drawing.Point(242, 8)
            Me.lblCustomer.Name = "lblCustomer"
            Me.lblCustomer.Size = New System.Drawing.Size(82, 13)
            Me.lblCustomer.TabIndex = 7
            Me.lblCustomer.Text = "Nombre Cliente:"
            '
            'txtCustomer
            '
            Me.txtCustomer.Location = New System.Drawing.Point(245, 25)
            Me.txtCustomer.Name = "txtCustomer"
            Me.txtCustomer.ReadOnly = True
            Me.txtCustomer.Size = New System.Drawing.Size(316, 20)
            Me.txtCustomer.TabIndex = 99
            '
            'txtIdentification
            '
            Me.txtIdentification.Location = New System.Drawing.Point(101, 23)
            Me.txtIdentification.Name = "txtIdentification"
            Me.txtIdentification.Size = New System.Drawing.Size(114, 20)
            Me.txtIdentification.TabIndex = 1
            Me.txtIdentification.Tag = "0"
            '
            'DataGridTextBoxColumn2
            '
            Me.DataGridTextBoxColumn2.Format = ""
            Me.DataGridTextBoxColumn2.FormatInfo = Nothing
            Me.DataGridTextBoxColumn2.HeaderText = "Fecha"
            Me.DataGridTextBoxColumn2.Width = 75
            '
            'DataGridTextBoxColumn3
            '
            Me.DataGridTextBoxColumn3.Format = ""
            Me.DataGridTextBoxColumn3.FormatInfo = Nothing
            Me.DataGridTextBoxColumn3.HeaderText = "Valor Total"
            Me.DataGridTextBoxColumn3.Width = 75
            '
            'DataGridTextBoxColumn4
            '
            Me.DataGridTextBoxColumn4.Format = ""
            Me.DataGridTextBoxColumn4.FormatInfo = Nothing
            Me.DataGridTextBoxColumn4.HeaderText = "Vendedor"
            Me.DataGridTextBoxColumn4.Width = 75
            '
            'DataGridTextBoxColumn5
            '
            Me.DataGridTextBoxColumn5.Format = ""
            Me.DataGridTextBoxColumn5.FormatInfo = Nothing
            Me.DataGridTextBoxColumn5.HeaderText = "Tiqueteador"
            Me.DataGridTextBoxColumn5.Width = 75
            '
            'DataGridTextBoxColumn1
            '
            Me.DataGridTextBoxColumn1.Format = ""
            Me.DataGridTextBoxColumn1.FormatInfo = Nothing
            Me.DataGridTextBoxColumn1.Width = 75
            '
            'Panel1
            '
            Me.Panel1.AutoScroll = True
            Me.Panel1.BackColor = System.Drawing.SystemColors.Control
            Me.Panel1.Controls.Add(Me.lblTotalI)
            Me.Panel1.Controls.Add(Me.lblTotalItems)
            Me.Panel1.Controls.Add(Me.cmdCancelar)
            Me.Panel1.Controls.Add(Me.cmdAceptar)
            Me.Panel1.Controls.Add(Me.GroupBox3)
            Me.Panel1.Controls.Add(Me.gpbCustomer)
            Me.Panel1.Controls.Add(Me.cmdBill)
            Me.Panel1.Controls.Add(Me.GroupBox2)
            Me.Panel1.Dock = System.Windows.Forms.DockStyle.Fill
            Me.Panel1.Location = New System.Drawing.Point(0, 0)
            Me.Panel1.Name = "Panel1"
            Me.Panel1.Size = New System.Drawing.Size(1076, 529)
            Me.Panel1.TabIndex = 34
            '
            'lblTotalI
            '
            Me.lblTotalI.AutoSize = True
            Me.lblTotalI.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.5!, System.Drawing.FontStyle.Bold)
            Me.lblTotalI.Location = New System.Drawing.Point(934, 467)
            Me.lblTotalI.Name = "lblTotalI"
            Me.lblTotalI.Size = New System.Drawing.Size(0, 16)
            Me.lblTotalI.TabIndex = 118
            '
            'lblTotalItems
            '
            Me.lblTotalItems.AutoSize = True
            Me.lblTotalItems.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.5!, System.Drawing.FontStyle.Bold)
            Me.lblTotalItems.Location = New System.Drawing.Point(733, 467)
            Me.lblTotalItems.Name = "lblTotalItems"
            Me.lblTotalItems.Size = New System.Drawing.Size(163, 16)
            Me.lblTotalItems.TabIndex = 117
            Me.lblTotalItems.Text = "Total Items a Facturar:"
            '
            'cmdCancelar
            '
            Me.cmdCancelar.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.cmdCancelar.Location = New System.Drawing.Point(980, 489)
            Me.cmdCancelar.Name = "cmdCancelar"
            Me.cmdCancelar.Size = New System.Drawing.Size(72, 22)
            Me.cmdCancelar.TabIndex = 36
            Me.cmdCancelar.Text = "Cancelar"
            Me.cmdCancelar.UseVisualStyleBackColor = False
            '
            'cmdAceptar
            '
            Me.cmdAceptar.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.cmdAceptar.Location = New System.Drawing.Point(902, 489)
            Me.cmdAceptar.Name = "cmdAceptar"
            Me.cmdAceptar.Size = New System.Drawing.Size(72, 22)
            Me.cmdAceptar.TabIndex = 35
            Me.cmdAceptar.Text = "Aceptar"
            Me.cmdAceptar.UseVisualStyleBackColor = False
            '
            'GroupBox3
            '
            Me.GroupBox3.Controls.Add(Me.lblPayment)
            Me.GroupBox3.Controls.Add(Me.cboPaymentMethod)
            Me.GroupBox3.Controls.Add(Me.Label8)
            Me.GroupBox3.Controls.Add(Me.Label9)
            Me.GroupBox3.Controls.Add(Me.Label10)
            Me.GroupBox3.Controls.Add(Me.cboVendedor)
            Me.GroupBox3.Controls.Add(Me.cboProveedor)
            Me.GroupBox3.Controls.Add(Me.cboTiqueteador)
            Me.GroupBox3.Controls.Add(Me.Label2)
            Me.GroupBox3.Controls.Add(Me.Label4)
            Me.GroupBox3.Controls.Add(Me.cboCosto)
            Me.GroupBox3.Controls.Add(Me.cboEmpleado)
            Me.GroupBox3.Controls.Add(Me.lblRemision)
            Me.GroupBox3.Controls.Add(Me.txtreferenceNumber)
            Me.GroupBox3.Controls.Add(Me.dtpEndDate)
            Me.GroupBox3.Controls.Add(Me.dtpInitialDate)
            Me.GroupBox3.Controls.Add(Me.Label3)
            Me.GroupBox3.Controls.Add(Me.lblinitialDate)
            Me.GroupBox3.Controls.Add(Me.cboCoin)
            Me.GroupBox3.Controls.Add(Me.lblCoin)
            Me.GroupBox3.Controls.Add(Me.cmdLoadReferencesByCust)
            Me.GroupBox3.Location = New System.Drawing.Point(7, 55)
            Me.GroupBox3.Name = "GroupBox3"
            Me.GroupBox3.Size = New System.Drawing.Size(1046, 122)
            Me.GroupBox3.TabIndex = 34
            Me.GroupBox3.TabStop = False
            Me.GroupBox3.Text = "Criterios de Selección"
            '
            'lblPayment
            '
            Me.lblPayment.AutoSize = True
            Me.lblPayment.Enabled = False
            Me.lblPayment.Location = New System.Drawing.Point(694, 73)
            Me.lblPayment.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lblPayment.Name = "lblPayment"
            Me.lblPayment.Size = New System.Drawing.Size(79, 13)
            Me.lblPayment.TabIndex = 127
            Me.lblPayment.Text = "Forma de Pago"
            '
            'cboPaymentMethod
            '
            Me.cboPaymentMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboPaymentMethod.Enabled = True
            Me.cboPaymentMethod.Location = New System.Drawing.Point(692, 93)
            Me.cboPaymentMethod.Margin = New System.Windows.Forms.Padding(2)
            Me.cboPaymentMethod.Name = "cboPaymentMethod"
            Me.cboPaymentMethod.Size = New System.Drawing.Size(104, 21)
            Me.cboPaymentMethod.TabIndex = 128
            '
            'Label8
            '
            Me.Label8.AutoSize = True
            Me.Label8.Location = New System.Drawing.Point(224, 68)
            Me.Label8.Name = "Label8"
            Me.Label8.Size = New System.Drawing.Size(56, 13)
            Me.Label8.TabIndex = 126
            Me.Label8.Text = "Proveedor"
            '
            'Label9
            '
            Me.Label9.AutoSize = True
            Me.Label9.Location = New System.Drawing.Point(9, 68)
            Me.Label9.Name = "Label9"
            Me.Label9.Size = New System.Drawing.Size(64, 13)
            Me.Label9.TabIndex = 125
            Me.Label9.Text = "Tiqueteador"
            '
            'Label10
            '
            Me.Label10.AutoSize = True
            Me.Label10.Location = New System.Drawing.Point(790, 11)
            Me.Label10.Name = "Label10"
            Me.Label10.Size = New System.Drawing.Size(53, 13)
            Me.Label10.TabIndex = 124
            Me.Label10.Text = "Vendedor"
            '
            'cboVendedor
            '
            Me.cboVendedor.DropDownWidth = 300
            Me.cboVendedor.Enabled = False
            Me.cboVendedor.FormattingEnabled = True
            Me.cboVendedor.Location = New System.Drawing.Point(790, 42)
            Me.cboVendedor.Name = "cboVendedor"
            Me.cboVendedor.Size = New System.Drawing.Size(250, 21)
            Me.cboVendedor.TabIndex = 123
            '
            'cboProveedor
            '
            Me.cboProveedor.DropDownWidth = 300
            Me.cboProveedor.Enabled = False
            Me.cboProveedor.FormattingEnabled = True
            Me.cboProveedor.Location = New System.Drawing.Point(224, 90)
            Me.cboProveedor.Name = "cboProveedor"
            Me.cboProveedor.Size = New System.Drawing.Size(318, 21)
            Me.cboProveedor.TabIndex = 122
            '
            'cboTiqueteador
            '
            Me.cboTiqueteador.DropDownWidth = 300
            Me.cboTiqueteador.Enabled = False
            Me.cboTiqueteador.FormattingEnabled = True
            Me.cboTiqueteador.Location = New System.Drawing.Point(9, 90)
            Me.cboTiqueteador.Name = "cboTiqueteador"
            Me.cboTiqueteador.Size = New System.Drawing.Size(206, 21)
            Me.cboTiqueteador.TabIndex = 121
            '
            'Label2
            '
            Me.Label2.AutoSize = True
            Me.Label2.Location = New System.Drawing.Point(548, 12)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(73, 13)
            Me.Label2.TabIndex = 120
            Me.Label2.Text = "ID Empleados"
            '
            'Label4
            '
            Me.Label4.AutoSize = True
            Me.Label4.Location = New System.Drawing.Point(276, 13)
            Me.Label4.Name = "Label4"
            Me.Label4.Size = New System.Drawing.Size(87, 13)
            Me.Label4.TabIndex = 119
            Me.Label4.Text = "Centros de costo"
            '
            'cboCosto
            '
            Me.cboCosto.DropDownWidth = 300
            Me.cboCosto.Enabled = False
            Me.cboCosto.FormattingEnabled = True
            Me.cboCosto.Location = New System.Drawing.Point(276, 42)
            Me.cboCosto.Name = "cboCosto"
            Me.cboCosto.Size = New System.Drawing.Size(266, 21)
            Me.cboCosto.TabIndex = 118
            '
            'cboEmpleado
            '
            Me.cboEmpleado.DropDownWidth = 300
            Me.cboEmpleado.Enabled = False
            Me.cboEmpleado.FormattingEnabled = True
            Me.cboEmpleado.Location = New System.Drawing.Point(548, 42)
            Me.cboEmpleado.Name = "cboEmpleado"
            Me.cboEmpleado.Size = New System.Drawing.Size(236, 21)
            Me.cboEmpleado.TabIndex = 117
            '
            'lblRemision
            '
            Me.lblRemision.AutoSize = True
            Me.lblRemision.Location = New System.Drawing.Point(548, 73)
            Me.lblRemision.Name = "lblRemision"
            Me.lblRemision.Size = New System.Drawing.Size(104, 13)
            Me.lblRemision.TabIndex = 116
            Me.lblRemision.Text = "Remision (Opcional):"
            '
            'txtreferenceNumber
            '
            Me.txtreferenceNumber.Location = New System.Drawing.Point(550, 93)
            Me.txtreferenceNumber.Name = "txtreferenceNumber"
            Me.txtreferenceNumber.Size = New System.Drawing.Size(137, 20)
            Me.txtreferenceNumber.TabIndex = 115
            '
            'dtpEndDate
            '
            Me.dtpEndDate.CustomFormat = "dd/MM/yyyy"
            Me.dtpEndDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpEndDate.Location = New System.Drawing.Point(115, 41)
            Me.dtpEndDate.Name = "dtpEndDate"
            Me.dtpEndDate.Size = New System.Drawing.Size(88, 20)
            Me.dtpEndDate.TabIndex = 111
            '
            'dtpInitialDate
            '
            Me.dtpInitialDate.CustomFormat = "dd/MM/yyyy"
            Me.dtpInitialDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpInitialDate.Location = New System.Drawing.Point(9, 41)
            Me.dtpInitialDate.Name = "dtpInitialDate"
            Me.dtpInitialDate.Size = New System.Drawing.Size(96, 20)
            Me.dtpInitialDate.TabIndex = 110
            '
            'Label3
            '
            Me.Label3.AutoSize = True
            Me.Label3.Location = New System.Drawing.Point(115, 13)
            Me.Label3.Name = "Label3"
            Me.Label3.Size = New System.Drawing.Size(62, 13)
            Me.Label3.TabIndex = 114
            Me.Label3.Text = "Fecha Final"
            '
            'lblinitialDate
            '
            Me.lblinitialDate.AutoSize = True
            Me.lblinitialDate.Location = New System.Drawing.Point(9, 13)
            Me.lblinitialDate.Name = "lblinitialDate"
            Me.lblinitialDate.Size = New System.Drawing.Size(67, 13)
            Me.lblinitialDate.TabIndex = 113
            Me.lblinitialDate.Text = "Fecha Inicial"
            '
            'cboCoin
            '
            Me.cboCoin.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboCoin.Location = New System.Drawing.Point(211, 40)
            Me.cboCoin.Name = "cboCoin"
            Me.cboCoin.Size = New System.Drawing.Size(56, 21)
            Me.cboCoin.TabIndex = 109
            '
            'lblCoin
            '
            Me.lblCoin.AutoSize = True
            Me.lblCoin.Location = New System.Drawing.Point(210, 12)
            Me.lblCoin.Name = "lblCoin"
            Me.lblCoin.Size = New System.Drawing.Size(46, 13)
            Me.lblCoin.TabIndex = 112
            Me.lblCoin.Text = "Moneda"
            '
            'cmdLoadReferencesByCust
            '
            Me.cmdLoadReferencesByCust.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.cmdLoadReferencesByCust.Location = New System.Drawing.Point(968, 83)
            Me.cmdLoadReferencesByCust.Name = "cmdLoadReferencesByCust"
            Me.cmdLoadReferencesByCust.Size = New System.Drawing.Size(72, 25)
            Me.cmdLoadReferencesByCust.TabIndex = 108
            Me.cmdLoadReferencesByCust.Text = "Cargar"
            Me.cmdLoadReferencesByCust.UseVisualStyleBackColor = False
            '
            'tabListDetail
            '
            Me.tabListDetail.Controls.Add(Me.TabPage1)
            Me.tabListDetail.Controls.Add(Me.TabPrint)
            Me.tabListDetail.Dock = System.Windows.Forms.DockStyle.Fill
            Me.tabListDetail.Location = New System.Drawing.Point(0, 59)
            Me.tabListDetail.Name = "tabListDetail"
            Me.tabListDetail.SelectedIndex = 0
            Me.tabListDetail.Size = New System.Drawing.Size(1084, 555)
            Me.tabListDetail.TabIndex = 35
            '
            'TabPage1
            '
            Me.TabPage1.BackColor = System.Drawing.SystemColors.Control
            Me.TabPage1.Controls.Add(Me.Panel1)
            Me.TabPage1.Location = New System.Drawing.Point(4, 22)
            Me.TabPage1.Name = "TabPage1"
            Me.TabPage1.Size = New System.Drawing.Size(1076, 529)
            Me.TabPage1.TabIndex = 3
            Me.TabPage1.Text = "Detalles"
            '
            'TabPrint
            '
            Me.TabPrint.Controls.Add(Me.btnExportar)
            Me.TabPrint.Controls.Add(Me.Print)
            Me.TabPrint.Controls.Add(Me.PrintViewer)
            Me.TabPrint.Location = New System.Drawing.Point(4, 22)
            Me.TabPrint.Name = "TabPrint"
            Me.TabPrint.Size = New System.Drawing.Size(1076, 529)
            Me.TabPrint.TabIndex = 2
            Me.TabPrint.Text = "Vista Impresión"
            '
            'btnExportar
            '
            Me.btnExportar.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.btnExportar.FlatStyle = System.Windows.Forms.FlatStyle.Popup
            Me.btnExportar.Image = CType(resources.GetObject("btnExportar.Image"), System.Drawing.Image)
            Me.btnExportar.Location = New System.Drawing.Point(362, 3)
            Me.btnExportar.Name = "btnExportar"
            Me.btnExportar.Size = New System.Drawing.Size(32, 22)
            Me.btnExportar.TabIndex = 2
            Me.btnExportar.UseVisualStyleBackColor = False
            '
            'Print
            '
            Me.Print.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.Print.FlatStyle = System.Windows.Forms.FlatStyle.Popup
            Me.Print.ForeColor = System.Drawing.SystemColors.Control
            Me.Print.ImageIndex = 11
            Me.Print.Location = New System.Drawing.Point(402, 3)
            Me.Print.Name = "Print"
            Me.Print.RightToLeft = System.Windows.Forms.RightToLeft.No
            Me.Print.Size = New System.Drawing.Size(32, 22)
            Me.Print.TabIndex = 1
            Me.Print.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            Me.Print.UseVisualStyleBackColor = False
            '
            'PrintViewer
            '
            Me.PrintViewer.ActiveViewIndex = -1
            Me.PrintViewer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
            Me.PrintViewer.Cursor = System.Windows.Forms.Cursors.Default
            Me.PrintViewer.Dock = System.Windows.Forms.DockStyle.Fill
            Me.PrintViewer.Location = New System.Drawing.Point(0, 0)
            Me.PrintViewer.Name = "PrintViewer"
            Me.PrintViewer.ShowExportButton = False
            Me.PrintViewer.ShowGroupTreeButton = False
            Me.PrintViewer.ShowPrintButton = False
            Me.PrintViewer.ShowRefreshButton = False
            Me.PrintViewer.Size = New System.Drawing.Size(1076, 529)
            Me.PrintViewer.TabIndex = 0
            Me.PrintViewer.ToolPanelWidth = 433
            '
            'DGTCTotal
            '
            Me.DGTCTotal.Format = "###,###,###.00"
            Me.DGTCTotal.FormatInfo = Nothing
            Me.DGTCTotal.HeaderText = "Valor Total"
            Me.DGTCTotal.Width = 150
            '
            'dgtcFare
            '
            Me.dgtcFare.Format = "###,###,###.00"
            Me.dgtcFare.FormatInfo = Nothing
            Me.dgtcFare.HeaderText = "Tarifa"
            Me.dgtcFare.Width = 150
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
            Me.dgtcTitular.Width = 150
            '
            'dgtcProduct
            '
            Me.dgtcProduct.Format = ""
            Me.dgtcProduct.FormatInfo = Nothing
            Me.dgtcProduct.HeaderText = "Producto"
            Me.dgtcProduct.Width = 150
            '
            'frmBillReference
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.tabListDetail)
            Me.Name = "frmBillReference"
            Me.Size = New System.Drawing.Size(1084, 614)
            Me.Controls.SetChildIndex(Me.tabListDetail, 0)
            Me.GroupBox2.ResumeLayout(False)
            Me.Panel4.ResumeLayout(False)
            Me.Panel5.ResumeLayout(False)
            CType(Me.grdRemisionh, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.dtgReferences, System.ComponentModel.ISupportInitialize).EndInit()
            Me.Panel2.ResumeLayout(False)
            Me.gpbCustomer.ResumeLayout(False)
            Me.gpbCustomer.PerformLayout()
            Me.Panel1.ResumeLayout(False)
            Me.Panel1.PerformLayout()
            Me.GroupBox3.ResumeLayout(False)
            Me.GroupBox3.PerformLayout()
            Me.tabListDetail.ResumeLayout(False)
            Me.TabPage1.ResumeLayout(False)
            Me.TabPrint.ResumeLayout(False)
            Me.ResumeLayout(False)

        End Sub

#End Region

        Dim objCustomer As Customer.clsCustomer
        Dim oParams As Collection
        Dim oParoms As Collection
        Dim dsEmployees As DataSet
        Dim localcoin() As Boolean
        Dim objParameters As Collection
        Dim objParametros As Collection
        Private dsReferences As DataSet
        Private datInitial As Date
        Private numfoc As String = ""
        Private intManual As Integer
        Private diasVence As Integer
        Private dtVendedor As DataTable
        Private dtTiqueteador As DataTable
        'Private dtCC As DataTable
        'Private dtID As DataTable
        Private booCCost As Integer
        Private booIDE As Integer
        Private dsRem As DataSet
        Private booOrden As Boolean
        Private dsDestination As DataSet
        Private IDCustomerSI As Int64
        Private PDFFile As Byte()
        Private strNombrePDF As String

        Public Property Manual() As Integer
            Get
                Return intManual
            End Get
            Set(ByVal Value As Integer)
                intManual = Value
            End Set
        End Property

        Public Structure stFile
            Dim Id As Integer
            Dim BillComplete As Boolean
            Dim Details As Object
        End Structure

        Private Sub txtIdentification_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtIdentification.Leave
            If Len(txtIdentification.Text) > 2 Then
                objCustomer = New Customer.clsCustomer
                Try
                    With objCustomer
                        .UdlFileName = gstrBackOfficeUDLName
                        .ThirdParty.TravelAgencyBranchID = gintTravelAgencyBranchID
                        '.ThirdParty.ThirdPartyTypeID = 1
                        .ThirdParty.DocumentNumber = txtIdentification.Text
                        .ThirdParty.FirstName = "%"
                        .ThirdParty.LastName = "%"
                        If .Load() Then
                            IDCustomerSI = .ID
                            PopulateCustomer()

                        End If
                    End With
                Catch ex As Exception
                    objCustomer = Nothing
                End Try
            Else
                txtIdentification.Tag = ""
            End If
        End Sub

        Private Sub cmdCustomerSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdCustomerSearch.Click
            ShowCustomerSearchForm()
        End Sub

        Private Sub ShowCustomerSearchForm()

            If ValidateContactInfo() Then


                Dim ofrmSearch As New frmCustomerSearch
                Dim bLoadReasonCode As Boolean
                Dim bLoadCCenter As Boolean
                Dim bLoadEmployeeId As Boolean
                Const CUSTOMER As Integer = 1

                ofrmSearch.ThirdPartyTypeID = CUSTOMER
                ofrmSearch.ShowDialog()
                If ofrmSearch.OK Then
                    objCustomer = ofrmSearch.Customer
                    IDCustomerSI = objCustomer.ID
                    PopulateCustomer()
                End If
                ofrmSearch = Nothing
                txtIdentification.ReadOnly = False
            Else
                txtIdentification.ReadOnly = True
            End If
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

        Private Sub PopulateCustomer()

            txtIdentification.Tag = objCustomer.ThirdParty.ID
            txtCustomer.Text = IIf(objCustomer.ThirdParty.DocumentTypeID <> 4, objCustomer.ThirdParty.FirstName & " " & objCustomer.ThirdParty.LastName, objCustomer.ThirdParty.FirstName)
            txtIdentification.Text = objCustomer.ThirdParty.DocumentNumber
            'Me.cboVendedor.SelectedValue = objCustomer.SalesManID      ' eli, no
            'Me.cboTiqueteador.SelectedValue = objCustomer.AgentID
            'Me.txtAddress.Text = 
            'txtServiceOrder.Enabled = objCustomer.HOrderonwatch
            booOrden = objCustomer.HOrderonwatch
            booCCost = objCustomer.HCostCenter
            booIDE = objCustomer.HEmployees
            diasVence = objCustomer.ExpirationDays


            If booCCost = 1 Then
                Me.cboCosto.Enabled = True
            End If

            If booIDE = 1 Then
                Me.cboEmpleado.Enabled = True
            End If

            Me.cboTiqueteador.Enabled = True
            Me.cboVendedor.Enabled = True
            Me.cboProveedor.Enabled = True

            'dtpInvoiceExpiration.Value = DateAdd(DateInterval.Day, objCustomer.ExpirationDays, dtpInvoiceDate.Value)
            dtgReferences.DataSource = Nothing

            LoadCustomerCbo()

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

                    dtVendedor = objDb.Dataset.Tables(1)
                    dtTiqueteador = objDb.Dataset.Tables(0)

                    'cboAgent.DataSource = objDb.Dataset.Tables(0)
                    'cboAgent.ValueMember = "ID"
                    'cboAgent.DisplayMember = "NAME"
                    'cboSalesMan.DataSource = objDb.Dataset.Tables(1)
                    'cboSalesMan.ValueMember = "ID"
                    'cboSalesMan.DisplayMember = "NAME"
                    objDb = Nothing
                Else
                    MessageBox.Show("Imposible Traer listado Empleados", "Listado Empleados", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
            Catch ex As Exception
                MessageBox.Show("Imposible Traer listado de Empleados", "Listado Empleados", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try

            Dim oEmployee As New Employees.clsEmployees
            oEmployee.UdlFileName = gstrBackOfficeUDLName
            oEmployee.ThirdParty.DocumentNumber = "%"
            oEmployee.ThirdParty.FirstName = "%"
            oEmployee.ThirdParty.LastName = "%"
            oEmployee.ThirdParty.TravelAgencyBranchID = gintTravelAgencyBranchID
            Try
                dsEmployees = oEmployee.List
            Catch ex As Exception
                MessageBox.Show("Imposible Traer listado de Empleados", "Listado Empleados", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try
        End Sub
        Private Sub LoadCboPaymentMethods()
            Dim oTravelFile As New Billing.clsFile
            oTravelFile.UdlFileName = gstrBackOfficeUDLName
            oTravelFile.CustomerID = 1
            Dim dsPaymentMethods As DataSet
            dsPaymentMethods = oTravelFile.LoadPaymentCharacteristicsRef()

            cboPaymentMethod.DataSource = dsPaymentMethods.Tables(1)
            cboPaymentMethod.DisplayMember = "Name"
            cboPaymentMethod.ValueMember = "Id"

        End Sub
        Private Sub frmBillReference_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

            Try
                LoadCoins()
                LoadEmployees()
                LoadDestinationAndGDS()
                gTlbDeActivatedEdition()
                LoadCboPaymentMethods()
                gTlbDeActivateNavigation()
                gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
                gTlbSaveToolBarState(Me.Name)
                lblTotalI.Text = "0"
                Dim objDatabase As DataBaseCompV2.clsDbOperation
                Dim objDateOfClosing As CountableMovement.clDateOfClosing
                ' fecha de cierre
                objDatabase = New DataBaseCompV2.clsDbOperation
                objDatabase.UDLFile = gstrBackOfficeUDLName
                objDateOfClosing = New CountableMovement.clDateOfClosing
                objDateOfClosing.udlFile = gstrBackOfficeUDLName
                objDateOfClosing.CompanyID = gintCompanyID
                Dim intDay As Integer
                Dim intMonth As Integer
                Dim intYear As Integer
                objDateOfClosing.Load()
                intDay = objDateOfClosing.Day
                intMonth = objDateOfClosing.Month
                intYear = objDateOfClosing.Year
                objDateOfClosing = Nothing
                datInitial = New Date(intYear, intMonth, intDay)
                datInitial = DateAdd(DateInterval.Day, 1, datInitial)
            Catch ex As Exception
                MessageBox.Show(String.Format("Error al ejecutar la acción.{0}{1}", vbNewLine, ex.Message), "Facturación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try

            ''''''''''''''''''''''''''''''''''''
            Dim dtVendedor1 As New DataTable()
            Dim newRow1 As DataRow = dtVendedor1.NewRow()
            dtVendedor1.Columns.Add("ID", System.Type.GetType("System.Int32"))
            dtVendedor1.Columns.Add("NAME", System.Type.GetType("System.String"))
            newRow1("ID") = "0"
            newRow1("NAME") = "Todos"
            dtVendedor1.Rows.Add(newRow1)

            Dim workRow() As DataRow
            workRow = dtVendedor.Select()
            Dim i As New Integer
            For i = 0 To workRow.GetLength(0) - 1
                dtVendedor1.ImportRow(workRow(i))
            Next
            Me.cboVendedor.DataSource = dtVendedor1
            cboVendedor.ValueMember = "ID"
            cboVendedor.DisplayMember = "NAME"


            Dim dtTiqueteador1 As New DataTable()
            Dim newRow2 As DataRow = dtTiqueteador1.NewRow()
            dtTiqueteador1.Columns.Add("ID", System.Type.GetType("System.Int32"))
            dtTiqueteador1.Columns.Add("NAME", System.Type.GetType("System.String"))
            newRow2("ID") = "0"
            newRow2("NAME") = "Todos"
            dtTiqueteador1.Rows.Add(newRow2)

            Dim workRow1() As DataRow
            workRow1 = dtTiqueteador.Select()
            For i = 0 To workRow1.GetLength(0) - 1
                dtTiqueteador1.ImportRow(workRow1(i))
            Next
            Me.cboTiqueteador.DataSource = dtTiqueteador1
            cboTiqueteador.ValueMember = "ID"
            cboTiqueteador.DisplayMember = "NAME"

            'LoadCustomerCbo()

            'If Me.booCCost = 0 Then
            '    Me.cboCosto.Enabled = False
            'End If
            'If Me.booIDE = 0 Then
            '    Me.cboEmpleado.Enabled = False
            'End If

        End Sub

        Private Function LoadCustomerCbo()

            Dim objDb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
            Dim dsCExtendedProperties As DataSet
            'Dim intTables As Integer
            oParams = New Collection
            objDb.UDLFile = System.Environment.SystemDirectory & "/databasesConnections/" & gstrBackOfficeUDLName
            objDb.SPName = "sp_list_Cust_ExtendedProperties"
            objDb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

            AddParameter("@bReasonCode", 0, DbType.Boolean)
            AddParameter("@bCCenter", 1, DbType.Boolean)
            AddParameter("@bEmployeeId", 1, DbType.Boolean)
            AddParameter("@CUSTOMERID", IDCustomerSI, DbType.Int64)
            'AddParameter("@CUSTOMERID", Me.txtIdentification.Tag, DbType.Int64)

            If objDb.ExecuteSP(oParams) Then

                dsCExtendedProperties = objDb.Dataset

                Dim dtCC As New DataTable()
                dtCC.Columns.Add("ID", System.Type.GetType("System.Int32"))
                dtCC.Columns.Add("NAME", System.Type.GetType("System.String"))
                Dim newRow1 As DataRow = dtCC.NewRow()
                newRow1("ID") = "0"
                newRow1("NAME") = "Todos"
                dtCC.Rows.Add(newRow1)
                Dim workRow() As DataRow
                workRow = dsCExtendedProperties.Tables(0).Select()
                Dim i As New Integer
                For i = 0 To workRow.GetLength(0) - 1
                    newRow1 = dtCC.NewRow()
                    newRow1("ID") = workRow(i)("ID")
                    newRow1("NAME") = workRow(i)("CCName")
                    dtCC.Rows.Add(newRow1)
                Next
                Me.cboCosto.DataSource = dtCC
                cboCosto.ValueMember = "ID"
                cboCosto.DisplayMember = "NAME"

                Dim dtID As New DataTable()
                dtID.Columns.Add("ID", System.Type.GetType("System.Int32"))
                dtID.Columns.Add("NAME", System.Type.GetType("System.String"))
                Dim newRow2 As DataRow = dtID.NewRow()
                newRow2("ID") = "0"
                newRow2("NAME") = "Todos"
                dtID.Rows.Add(newRow2)

                Dim workRow1() As DataRow
                workRow1 = dsCExtendedProperties.Tables(1).Select()
                For i = 0 To workRow1.GetLength(0) - 1
                    newRow2 = dtID.NewRow()
                    newRow2("ID") = workRow1(i)("ID")
                    newRow2("NAME") = workRow1(i)("EmpId")
                    dtID.Rows.Add(newRow2)
                Next
                Me.cboEmpleado.DataSource = dtID
                cboEmpleado.ValueMember = "ID"
                cboEmpleado.DisplayMember = "NAME"

                ''''
                Dim oSupplier As New Suppliers.clsSuppliers
                oSupplier.UdlFileName = gstrBackOfficeUDLName
                oSupplier.ThirdParty.TravelAgencyBranchID = gintTravelAgencyBranchID
                Dim dssuppliers As DataSet = oSupplier.ListtoFilesFromCustomer(-1)
                oSupplier = Nothing

                Dim dtProv As New DataTable()
                dtProv.Columns.Add("ID", System.Type.GetType("System.Int32"))
                dtProv.Columns.Add("NAME", System.Type.GetType("System.String"))
                Dim newRow3 As DataRow = dtProv.NewRow()
                newRow3("ID") = "0"
                newRow3("NAME") = "Todos"
                dtProv.Rows.Add(newRow3)

                Dim workRow3() As DataRow
                workRow3 = dssuppliers.Tables(0).Select()
                For i = 0 To workRow3.GetLength(0) - 1
                    newRow3 = dtProv.NewRow()
                    newRow3("ID") = workRow3(i)("SupplierID")
                    newRow3("NAME") = workRow3(i)("Name")
                    dtProv.Rows.Add(newRow3)
                Next
                Me.cboProveedor.DataSource = dtProv
                cboProveedor.ValueMember = "ID"
                cboProveedor.DisplayMember = "NAME"

            End If

        End Function

        Private Sub LoadDestinationAndGDS()
            Dim objDb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
            'Dim dsDestination As DataSet

            objDb.UDLFile = System.Environment.SystemDirectory & "/databasesConnections/" & gstrBackOfficeUDLName
            objDb.SPName = "sp_list_DestinationsSalesType"
            objDb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            Try

                If objDb.ExecuteSP() Then
                    dsDestination = objDb.Dataset
                    'cbodestination.DataSource = dsDestination.Tables(0)
                    'cbodestination.DisplayMember = "Name"
                    'cbodestination.ValueMember = "ID"

                    'cboSalesType.DataSource = dsDestination.Tables(1)
                    'cboSalesType.DisplayMember = "Name"
                    'cboSalesType.ValueMember = "ID"

                    'dsDestination = Nothing
                    objDb = Nothing

                Else
                    MessageBox.Show("Imposible Traer listado de Destinos", "Listado Destinos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
            Catch ex As Exception
                MessageBox.Show("Imposible Traer listado de Destinos", "Listado Destinos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try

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

        Private Overloads Function AddParametro(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)

            Dim oP = New SqlClient.SqlParameter
            oP.ParameterName = Name
            oP.DbType = Type
            oP.Value = Value
            oP.Direction = Direction
            oParoms.Add(oP)

        End Function

        Private Overloads Function AddParameter(ByVal Name As String, ByVal Value As Object, ByVal Type As DbType)
            Dim oParam As New SqlClient.SqlParameter(Name, Value)
            oParam.DbType = Type
            oParams.Add(oParam)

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
                        ReDim Preserve localcoin(i)
                        localcoin(i) = drCoin("islocal")
                        i += 1
                    Loop
                    objDb = Nothing

                    '''''''
                    For i = 0 To localcoin.GetUpperBound(0)
                        If localcoin(i) = True Then
                            cboCoin.SelectedIndex = i
                        End If
                    Next
                    '''''''

                Else
                    MessageBox.Show("Imposible Traer listado de Monedas", "Listado Monedas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
            Catch ex As Exception
                MessageBox.Show("Imposible Traer listado de Monedas", "Listado Monedas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try

        End Sub
        Private Sub LoadReferences(Optional blnShowMessage As Boolean = True)
            ' hacer aqui todo sin llamado, crear nueva grilla
            Dim totalItems As Integer
            Dim objDb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
            'Dim dsGrid As DataSet
            'Dim intTables As Integer
            oParams = New Collection
            objDb.UDLFile = System.Environment.SystemDirectory & "/databasesConnections/" & gstrBackOfficeUDLName
            objDb.SPName = "sp_ListRemiFacFP"
            'Else
            '    objDb.SPName = "sp_ListRemiFac"
            'End If
            ''''''   SP_LIST_REFERENCES_BYCUSTOMER
            objDb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

            AddParameter("@CustomerId", Me.txtIdentification.Tag, DbType.Int64)
            AddParameter("@CCostCenterId", Me.cboCosto.SelectedValue, DbType.Int32)
            AddParameter("@CEmyId", Me.cboEmpleado.SelectedValue, DbType.Int32)
            AddParameter("@Vendedor", Me.cboVendedor.SelectedValue, DbType.Int32)
            AddParameter("@Tktador", Me.cboTiqueteador.SelectedValue, DbType.Int32)
            AddParameter("@Prov", Me.cboProveedor.SelectedValue, DbType.Int32)
            AddParameter("@Coin", Me.cboCoin.Text, DbType.String)
            AddParameter("@dateIni", Me.dtpInitialDate.Value, DbType.Date)
            AddParameter("@dateFin", Me.dtpEndDate.Value, DbType.Date)
            AddParameter("@Remi", Me.txtreferenceNumber.Text, DbType.String)
            AddParameter("@PaymentMethod", Convert.ToInt32(Me.cboPaymentMethod.SelectedValue), DbType.String)





            If objDb.ExecuteSP(oParams) Then

                dsRem = objDb.Dataset
                Dim Rel As New DataRelation("Detalle", dsRem.Tables(0).Columns("Id"), dsRem.Tables(1).Columns("Id"))
                dsRem.Relations.Add(Rel)

                If dsRem.Tables(0).Rows.Count = 0 Then

                    If Not blnShowMessage Then
                        Me.grdRemisionh.DataSource = dsRem.Tables(0)

                        With grdRemisionh.TableStyles(0)
                            .MappingName = dsRem.Tables(0).TableName
                            .GridColumnStyles(0).MappingName = "ReferenceNumber"
                            .GridColumnStyles(1).MappingName = "Fecha"
                            .GridColumnStyles(2).MappingName = "ValorTotal"
                            .GridColumnStyles(3).MappingName = "CentroCosto"
                            .GridColumnStyles(4).MappingName = "IDEmpleados"
                            .GridColumnStyles(5).MappingName = "Vendedor"
                            .GridColumnStyles(6).MappingName = "Tiqueteador"
                            .GridColumnStyles(7).MappingName = "Proveedor"
                            .GridColumnStyles(8).MappingName = "Observation"
                            .GridColumnStyles(9).MappingName = "Id"
                            .GridColumnStyles(10).MappingName = "VenId"
                            .GridColumnStyles(11).MappingName = "TktId"
                            .GridColumnStyles(12).MappingName = "CantidadItems"

                        End With

                        With grdRemisionh.TableStyles(1)
                            .MappingName = dsRem.Tables(1).TableName
                            .GridColumnStyles(0).MappingName = "Titular"
                            .GridColumnStyles(1).MappingName = "Documento"
                            .GridColumnStyles(2).MappingName = "Tarifa"
                            .GridColumnStyles(3).MappingName = "ValorTotal"
                            .GridColumnStyles(4).MappingName = "Id"
                        End With

                        Exit Sub
                    Else
                        MessageBox.Show("No existen datos para los criterios ingresados", "Facturación de Remisiones")
                        Me.grdRemisionh.DataSource = dsRem.Tables(0)
                        With grdRemisionh.TableStyles(0)
                            .MappingName = dsRem.Tables(0).TableName
                            .GridColumnStyles(0).MappingName = "ReferenceNumber"
                            .GridColumnStyles(1).MappingName = "Fecha"
                            .GridColumnStyles(2).MappingName = "ValorTotal"
                            .GridColumnStyles(3).MappingName = "CentroCosto"
                            .GridColumnStyles(4).MappingName = "IDEmpleados"
                            .GridColumnStyles(5).MappingName = "Vendedor"
                            .GridColumnStyles(6).MappingName = "Tiqueteador"
                            .GridColumnStyles(7).MappingName = "Proveedor"
                            .GridColumnStyles(8).MappingName = "Observation"
                            .GridColumnStyles(9).MappingName = "Id"
                            .GridColumnStyles(10).MappingName = "VenId"
                            .GridColumnStyles(11).MappingName = "TktId"
                            .GridColumnStyles(12).MappingName = "CantidadItems"
                        End With

                        With grdRemisionh.TableStyles(1)
                            .MappingName = dsRem.Tables(1).TableName
                            .GridColumnStyles(0).MappingName = "Titular"
                            .GridColumnStyles(1).MappingName = "Documento"
                            .GridColumnStyles(2).MappingName = "Tarifa"
                            .GridColumnStyles(3).MappingName = "ValorTotal"
                            .GridColumnStyles(4).MappingName = "Id"
                        End With
                    End If
                Else
                    Me.grdRemisionh.DataSource = dsRem.Tables(0)
                    With grdRemisionh.TableStyles(0)
                        .MappingName = dsRem.Tables(0).TableName
                        .GridColumnStyles(0).MappingName = "ReferenceNumber"
                        .GridColumnStyles(1).MappingName = "Fecha"
                        .GridColumnStyles(2).MappingName = "ValorTotal"
                        .GridColumnStyles(3).MappingName = "CentroCosto"
                        .GridColumnStyles(4).MappingName = "IDEmpleados"
                        .GridColumnStyles(5).MappingName = "Vendedor"
                        .GridColumnStyles(6).MappingName = "Tiqueteador"
                        .GridColumnStyles(7).MappingName = "Proveedor"
                        .GridColumnStyles(8).MappingName = "Observation"
                        .GridColumnStyles(9).MappingName = "Id"
                        .GridColumnStyles(10).MappingName = "VenId"
                        .GridColumnStyles(11).MappingName = "TktId"
                        .GridColumnStyles(12).MappingName = "CantidadItems"
                    End With

                    With grdRemisionh.TableStyles(1)
                        .MappingName = dsRem.Tables(1).TableName
                        .GridColumnStyles(0).MappingName = "Titular"
                        .GridColumnStyles(1).MappingName = "Documento"
                        .GridColumnStyles(2).MappingName = "Tarifa"
                        .GridColumnStyles(3).MappingName = "ValorTotal"
                        .GridColumnStyles(4).MappingName = "Id"
                    End With



                End If

                For Each dr As DataRow In dsRem.Tables(0).Rows
                    totalItems = totalItems + Convert.ToInt32(dr("CantidadItems"))
                Next

            End If
            lblTotalI.Text = totalItems
            Dim cantidadMaxItemsXFactura As Integer
            cantidadMaxItemsXFactura = Convert.ToInt32(ConfigurationManager.AppSettings("cantidadMaxItemsXFactura"))
            If (totalItems >= cantidadMaxItemsXFactura) Then
                MsgBox("De acuerdo a las últimas regulaciones de la DIAN no se puede generar facturas de mas de " & cantidadMaxItemsXFactura & " Items")
                cmdAceptar.Enabled = False
            Else
                cmdAceptar.Enabled = True
            End If
        End Sub
        Private Sub cmdLoadReferencesByCust_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdLoadReferencesByCust.Click
            LoadReferences()
        End Sub


        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                Case 1 'Anterior
                Case 2 'Siguiente
                Case 3 'Ultimo
                Case 4 'Buscar
                Case 5 'Nuevo
                Case 6 'Editar
                Case 7 'Grabar
                Case 8 'Deshacer
                Case 9 'Borrar
                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub

        Private Sub cmdcancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
            RaiseEvent Desechar(Me.tagID)
            Me.Dispose()
        End Sub

        Private Sub cmdBill_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdBill.Click
            Throw New NotImplementedException
            'Try
            '    Dim Test As String
            '    Try
            '        Dim oInvoice As New Billing.clsInvoice
            '        'Test = oInvoice.GeneraCUFE(0) 'llamado 2  TestConexion()
            '        'CJaramillo Se realiza la prueba con el dummy
            '        If Not oInvoice.generateDummyCufe() Then
            '            MessageBox.Show("Imposible generar factura en este momento, no se cuenta con acceso al microservicio para la generacion de CUFE", "Facturacion", MessageBoxButtons.OK)
            '            Exit Sub
            '        End If

            '    Catch ex As Exception
            '        If ex.Message.Contains("Unable to connect to the remote server") Then
            '            MessageBox.Show("Imposible generar factura en este momento, no se cuenta con acceso al microservicio para la generacion de CUFE", "Facturacion", MessageBoxButtons.OK)
            '            Exit Sub
            '        End If
            '    End Try

            '    Dim Sd As String = String.Empty
            '    Sd = System.Configuration.ConfigurationManager.AppSettings("SD")
            '    If (Sd <> "BACT") Then


            '        'If Me.dtpInvoiceDate.Value < datInitial Then

            '        '    MessageBox.Show("La fecha debe ser mayor al cierre", _
            '        '             "Finance", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            '        '    Me.dtpInvoiceDate.Focus()
            '        '    Exit Sub

            '        'End If


            '        If Not IsNothing(dsReferences) Then
            '            If dsReferences.Tables(0).Rows.Count > 0 Then
            '                Dim dru As DataRow
            '                For Each dru In dsReferences.Tables(0).Rows
            '                    'If Me.dtpInvoiceDate.Value < dru.Item("ReferenceDate") Then
            '                    '    'If dteFechaFactura < dteFechaRemision Then

            '                    '    MessageBox.Show("La fecha de factura debe ser mayor a las fechas de remisión", _
            '                    '        "Finance", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            '                    '    Me.dtpInvoiceDate.Focus()
            '                    '    Exit Sub

            '                    'End If
            '                Next

            '            End If
            '        End If



            '        Dim oinvoice As New Billing.clsInvoice
            '        Dim decTotal As Decimal
            '        Dim datClosingDate As Date
            '        Dim dr As DataRow
            '        Dim drNew As DataRow
            '        Dim datTmp As Date
            '        Dim file As stFile
            '        Dim dtReferenceHeader As DataTable
            '        Dim dtReferenceDetails As DataTable
            '        Dim Result As Windows.Forms.DialogResult
            '        Dim MontoLetras As String
            '        Const CUSTOMER As Integer = 1

            '        If IsNothing(objCustomer) Then
            '            MessageBox.Show("Debe seleccionar un cliente", "Facturacion", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            '            Exit Sub
            '        End If

            '        'If Me.cboAgent.SelectedValue = 0 Then
            '        '    MessageBox.Show("Debe seleccionar un Tiqueteador", "Facturacion", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            '        '    Exit Sub
            '        'End If

            '        'If Me.cboSalesMan.SelectedValue = 0 Then
            '        '    MessageBox.Show("Debe seleccionar un Vendedor", "Facturacion", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            '        '    Exit Sub
            '        'End If


            '        oinvoice.UdlFileName = gstrBackOfficeUDLName
            '        oinvoice.TravelAgencyBranchId = gintTravelAgencyBranchID

            '        datClosingDate = oinvoice.LoadClosingDate()
            '        'datTmp = dtpInvoiceDate.Value.ToShortDateString
            '        If DateDiff(DateInterval.Day, datClosingDate, datTmp) <= 0 Then
            '            MessageBox.Show("Fecha de Factura menor a la fecha de Cierre de Facturacion", "Facturacion", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            '            Exit Sub
            '        End If
            '        If IsNothing(dsReferences) Then
            '            MessageBox.Show("No se encontraron detalles para Facturar", "Facturacion", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            '            Exit Sub
            '        Else
            '            If dsReferences.Tables(0).Rows.Count = 0 Then
            '                MessageBox.Show("No se encontraron detalles para Facturar", "Facturacion", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            '                Exit Sub
            '            End If
            '        End If

            '        If Not IsNothing(dsReferences) Then
            '            If dsReferences.Tables(0).Rows.Count > 0 Then

            '                'Calculate Total Value
            '                For Each dr In dsReferences.Tables(0).Rows
            '                    decTotal += dr.Item("Total")
            '                Next

            '                ' manuel
            '                'If Me.chkResumen.Checked Then
            '                '    oinvoice.Summarized = 1
            '                'End If

            '                oinvoice.UdlFileName = gstrBackOfficeUDLName
            '                'oinvoice.FileID = File(0).Id    ' Cambiar Propiedad a arreglo
            '                oinvoice.ThirdParyId = objCustomer.ThirdParty.ID
            '                oinvoice.ThirdParyTypeId = CUSTOMER
            '                oinvoice.TotalValue = decTotal
            '                'oinvoice.File = File(0)
            '                oinvoice.AppliedDeposits = Nothing
            '                oinvoice.CoinIATACode = cboCoin.Text
            '                'oinvoice.FileDetails = dsReferences
            '                'oinvoice.CustomerId = CInt(txtCustomer.Tag)
            '                oinvoice.ThirdParyId = objCustomer.ThirdParty.ID
            '                file.BillComplete = False
            '                'oinvoice.AgentID = cboAgent.SelectedValue
            '                'oinvoice.SalesManID = cboSalesMan.SelectedValue
            '                'oinvoice.Observations = txtObservations.Text
            '                'oinvoice.ExpirationDate = dtpInvoiceExpiration.Value
            '                'oinvoice.InvoiceDate = dtpInvoiceDate.Value
            '                'oinvoice.SalesTypeId = cboSalesType.SelectedValue
            '                oinvoice.Number = 0
            '                oinvoice.StateID = 1
            '                oinvoice.TravelAgencyBranchId = gintTravelAgencyBranchID
            '                oinvoice.UdlFileName = gstrBackOfficeUDLName
            '                oinvoice.File = file
            '                'oinvoice.ServiceOrder = txtServiceOrder.Text

            '                dtReferenceHeader = dsReferences.Tables(0).Clone
            '                For Each dr In dsReferences.Tables(0).Rows
            '                    drNew = dtReferenceHeader.NewRow
            '                    drNew.Item("InvoiceId") = 0 ' el de la remision para que no se repita no importa
            '                    drNew.Item("Id") = dr.Item("Id")
            '                    dtReferenceHeader.Rows.Add(drNew)
            '                Next

            '                dtReferenceDetails = dsReferences.Tables(1).Clone
            '                For Each dr In dsReferences.Tables(1).Rows
            '                    drNew = dtReferenceDetails.NewRow
            '                    drNew.Item("InvoiceId") = dr.Item("FileDetailId") ' solo para que no se repita
            '                    drNew.Item("FileDetailId") = dr.Item("FileDetailId")

            '                    dtReferenceDetails.Rows.Add(drNew)
            '                Next

            '                ' add manuel, pedimos el numero de la Factura
            '                Me.NumeracionManual(1)
            '                oinvoice.Manual = Me.Manual

            '                Dim strNumeroFac As String = "               "

            '                If Me.Manual = 1 Then

            '                    Dim message, title, defaultValue As String
            '                    message = "Entre el número de la Factura"
            '                    title = "Número"
            '                    defaultValue = ""
            '                    strNumeroFac = InputBox(message, title, defaultValue)

            '                    If Len(strNumeroFac) = 0 Then
            '                        MsgBox("Debe digitar el número de la Factura")
            '                        Exit Sub
            '                    Else

            '                        Dim objDatabase As New DataBaseCompV2.clsDbOperation
            '                        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            '                        objDatabase.SPName = "sp_getNumero"
            '                        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
            '                        objParameters = New Collection

            '                        AddParameter("@intTravelAgencyBranchID", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)
            '                        AddParameter("@strNumero", DbType.String, strNumeroFac, ParameterDirection.Input)
            '                        AddParameter("@intDocumento", DbType.Int32, 1, ParameterDirection.Input)
            '                        AddParameter("@blbEncontro", DbType.Byte, 0, ParameterDirection.InputOutput)


            '                        If objDatabase.ExecuteSP(objParameters) Then
            '                            Dim intEsta As Integer
            '                            intEsta = objParameters.Item(4).value()
            '                            If intEsta = 1 Then
            '                                MsgBox("El número ya existe", MsgBoxStyle.Exclamation, "Facturación")
            '                                Exit Sub
            '                            End If
            '                        End If
            '                    End If

            '                End If

            '                oinvoice.Number = strNumeroFac
            '                ''''''''''''''  
            '                '  fin add manuel

            '                If oinvoice.BillReferences(gstrUsuario, dtReferenceDetails, dtReferenceHeader) Then

            '                    'Andres Herrera: Catch the posible exception in order to always delete the data grid, becouse the exception has already been created  
            '                    Try
            '                        numfoc = oinvoice.Number
            '                        MessageBox.Show("Factura Generada Numero " & oinvoice.Number, "", MessageBoxButtons.OK, MessageBoxIcon.Information)
            '                        Dim CUFE As String
            '                        Dim ClearCUFE As String
            '                        ClearCUFE = oinvoice.GeneraClearCUFE(oinvoice.Id)
            '                        CUFE = oinvoice.GeneraCUFE(oinvoice.Id) 'llamado 2
            '                        oinvoice.GeneraQR(oinvoice.Id, CUFE, ClearCUFE) 'llamado 2
            '                        Result = MessageBox.Show("Desea Imprimir la Factura?", "Ventas", MessageBoxButtons.YesNo)
            '                        MontoLetras = ValorLetras(decTotal, cboCoin.Text)
            '                        If Result = DialogResult.Yes Then
            '                            PrintInvoice(oinvoice.Id, MontoLetras)
            '                        End If

            '                    Catch ex As Exception
            '                        MessageBox.Show("Error imprimiendo la factura.")
            '                    Finally
            '                        dsReferences = Nothing
            '                        dtgReferences.DataSource = Nothing
            '                        dtgReferences.Refresh()
            '                        'txtObservations.Text = ""
            '                    End Try

            '                Else
            '                    MessageBox.Show("Imposible generar Factura", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            '                End If
            '            End If
            '        End If
            '    Else
            '        MessageBox.Show("Error  al generar el documento – Valide su configuración", "Expedientes", MessageBoxButtons.OK)
            '        RaiseEvent Desechar(Me.tagID)
            '        Me.Dispose()
            '    End If


            'Catch ex As Exception
            '    MessageBox.Show(String.Format("Ocurrio un error al facturar.{0}{1}", vbNewLine, ex.Message), "Facturación", MessageBoxButtons.OK, MessageBoxIcon.Error)
            'End Try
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

        Private Sub cmdDeleteItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdDeleteItem.Click
            Dim totalItemsaBorrar As Integer

            Dim drows() As DataRow, dr As DataRow, ReferenceId As Integer, dr1 As DataRow

            If Me.grdRemisionh.VisibleRowCount > 0 Then

                Dim mintDelID As New Integer
                mintDelID = Me.grdRemisionh.CurrentCell.RowNumber

                If dsRem.Tables(0).Rows(mintDelID).Item("id") <> 0 Then

                    dr = dsRem.Tables(0).Rows(mintDelID)
                    ReferenceId = dr.Item("Id")
                    drows = dsRem.Tables(1).Select("Id=" & ReferenceId)
                    totalItemsaBorrar = dr.Item("CantidadItems")


                    For Each dr1 In drows
                        dr1.Delete()
                        dr1.AcceptChanges()
                        'dsReferences.Tables(1).Rows.Remove(dr)
                    Next

                    dsRem.Tables(0).Rows.RemoveAt(mintDelID)
                    lblTotalI.Text = Convert.ToInt32(lblTotalI.Text) - totalItemsaBorrar

                    Dim cantidadMaxItemsXFactura As Integer
                    cantidadMaxItemsXFactura = Convert.ToInt32(ConfigurationManager.AppSettings("cantidadMaxItemsXFactura"))


                    If (Convert.ToInt32(lblTotalI.Text) <= cantidadMaxItemsXFactura) Then
                        cmdAceptar.Enabled = True
                    Else
                        cmdAceptar.Enabled = False


                    End If
                End If
            End If

        End Sub



        Private Sub GeneraQR(InitialInvoiceNumber As String, EndInvoiceNumber As String, AgyBranchId As String)
            Dim oInvoice As New Billing.clsInvoice
            Dim retorno As Boolean = True
            Dim rptReport As New Integra_Report.Integra_report.ReportDocument
            Dim oCrParam As New CrystalDecisions.Shared.ParameterField
            Dim MyTable As CrystalDecisions.CrystalReports.Engine.Table
            Dim myLogin As CrystalDecisions.Shared.TableLogOnInfo
            Dim crParamDefs As CrystalDecisions.Shared.ParameterFields
            Dim crParamDef As CrystalDecisions.Shared.ParameterFields
            Dim Parametros As String

            Dim dsQR As New DataSet
            Dim objDatabase_QR As New DataBaseCompV2.clsDbOperation

            Dim Prefix As String
            Prefix = setPrefix(gintTravelAgencyBranchID, CInt(IIf(gMContingency = 0, 1, 82)))
            objDatabase_QR.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase_QR.SPName = "sp_QRFacturaEstandar"
            objDatabase_QR.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            objParameters = New Collection

            AddParameter("@InvoiceIni", DbType.String, Replace(InitialInvoiceNumber, Prefix, ""), ParameterDirection.Input)
            AddParameter("@InvoiceFin", DbType.String, Replace(EndInvoiceNumber, Prefix, ""), ParameterDirection.Input)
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
                    If Not String.IsNullOrEmpty(row.Item("CodeQR") = "") Then
                        'Dim CUFE As String
                        'Dim ClearCUFE As String
                        'ClearCUFE = oInvoice.GeneraClearCUFE(row.Item("InvoiceId"))
                        'CUFE = oInvoice.GeneraCUFE(row.Item("InvoiceId")) 'llamado 2
                        'oInvoice.GeneraQR(row.Item("InvoiceId"), CUFE, ClearCUFE) 'llamado 2
                        QR.GetImageCodeQR(row.Item("CodeQR"), row.Item("InvoiceNumber"), Directory.GetCurrentDirectory().ToString() & "\CodeQR\")
                    End If
                Next
            End If
        End Sub
        'CJaramillo [EB] - Se recibe si se debe o no generar PDF
        Private Function PrintInvoice(ByVal InvoiceID As Integer, ByVal Monto As String, Optional ByVal PDF As Boolean = False)
            Try
                Dim Prefix As String
                Prefix = setPrefix(gintTravelAgencyBranchID, CInt(IIf(gMContingency = 0, 1, 82)))
                'CRISTHIAN - CUANDO NO HAY PREFIJO NO SE TINE EN CUENTA LA VALIDACION
                If Not String.IsNullOrEmpty(Prefix) Then
                    'Prefix = Prefix.Substring(0, 4)
                    Prefix = Prefix.Trim()
                End If

                Dim random As Random = New Random()
                Dim IsADO As Boolean = False
                Dim strSP As String = "                                    "
                Dim strReportName As String = "                                       "
                Dim strReportPath As String = "                                        "
                strNombrePDF = ""

                GeneraQR(GetInvoice(InvoiceID), GetInvoice(InvoiceID), gintTravelAgencyBranchID.ToString)
                Dim rptReport As New Integra_Report.Integra_report.ReportDocument
                Dim MyTable As CrystalDecisions.CrystalReports.Engine.Table
                Dim myLogin As CrystalDecisions.Shared.TableLogOnInfo

                ' manuel -> las facturas resumidas solo se imprimen en esta opcion
                ' revisamos si la factura es resumida
                Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation

                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objDatabase.SPName = "sp_GetTypeInvoice"

                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
                oParoms = New Collection

                AddParametro("@intBillID", DbType.Int32, InvoiceID, ParameterDirection.Input)
                AddParametro("@intType", DbType.Byte, 0, ParameterDirection.InputOutput)

                Dim blnResumen As Boolean
                blnResumen = False

                If objDatabase.ExecuteSP(oParoms) Then

                    If oParoms.Item(2).value() = 1 Then   ' es resumida

                        '''''''''''''''''''''''''''''''''''''''''''''''''

                        Dim objDatabase9 As New DB_Component_V2.DataBaseCompV2.clsDbOperation
                        objDatabase9.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                        objDatabase9.SPName = "sp_GetDocumentFormat"
                        objDatabase9.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
                        oParoms = New Collection

                        AddParametro("@intTravelAgencyBranchId", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)
                        AddParametro("@intFormatTypeId", DbType.Int32, 12, ParameterDirection.Input)
                        AddParametro("@strReportPath", DbType.String, strReportPath, ParameterDirection.InputOutput)
                        AddParametro("@strSP", DbType.String, strSP, ParameterDirection.InputOutput)
                        AddParametro("@strReportName", DbType.String, strReportName, ParameterDirection.InputOutput)
                        AddParametro("@bitIsADO", DbType.Boolean, IsADO, ParameterDirection.InputOutput)

                        If objDatabase9.ExecuteSP(oParoms) Then

                            strReportPath = oParoms.Item(3).value()
                            strSP = oParoms.Item(4).value()
                            strReportName = oParoms.Item(5).value()
                            IsADO = oParoms.Item(6).value()

                            If strReportName = "NO" Then   ' no existe

                                Dim oCrParam As New CrystalDecisions.Shared.ParameterField
                                'application.LocalUserAppDataPath
                                Try

                                    rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Billing\rptInvoiceReportResumen.rpt")
                                    rptReport.SetDatabaseLogon(gstrDBUser, gstrDBPassword, gstrDBServerName, gstrDBName)
                                    rptReport.Refresh()

                                    rptReport.SetParameterValue("@InvoiceId", InvoiceID)
                                    rptReport.SetParameterValue("@TravelAgyBranchId", gintTravelAgencyBranchID)
                                    rptReport.SetParameterValue("@MontoLetras", Monto)
                                    rptReport.SetParameterValue("@Prefix", Prefix)
                                    rptReport.SetParameterValue("PicturePath", Directory.GetCurrentDirectory().ToString() & "\CodeQR\CodeQR")
                                    For Each MyTable In rptReport.Database.Tables
                                        myLogin = MyTable.LogOnInfo
                                        myLogin.ConnectionInfo.Password = gstrDBPassword
                                        myLogin.ConnectionInfo.UserID = gstrDBUser
                                        MyTable.ApplyLogOnInfo(myLogin)
                                    Next

                                Catch ex As Exception
                                    MessageBox.Show("Imposible Generar Reporte", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                End Try

                            Else
                                If IsADO Then
                                    Dim objDatabase8 As New DB_Component_V2.DataBaseCompV2.clsDbOperation
                                    objDatabase8.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                                    objDatabase8.SPName = strSP
                                    objDatabase8.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
                                    oParoms = New Collection
                                    AddParametro("@intInvoiceId", DbType.Int32, InvoiceID, ParameterDirection.Input)
                                    Dim dsFac As DataSet

                                    If objDatabase8.ExecuteSP(oParoms) Then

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

                                    End If

                                Else

                                    Dim oCrParam As New CrystalDecisions.Shared.ParameterField
                                    'application.LocalUserAppDataPath
                                    Try

                                        rptReport.Load(Directory.GetCurrentDirectory().ToString() & strReportPath & strReportName)
                                        rptReport.SetDatabaseLogon(gstrDBUser, gstrDBPassword, gstrDBServerName, gstrDBName)
                                        rptReport.Refresh()
                                        rptReport.SetParameterValue("@InvoiceId", InvoiceID)
                                        rptReport.SetParameterValue("@TravelAgyBranchId", gintTravelAgencyBranchID)
                                        rptReport.SetParameterValue("@MontoLetras", Monto)
                                        rptReport.SetParameterValue("@Prefix", Prefix)
                                        rptReport.SetParameterValue("PicturePath", Directory.GetCurrentDirectory().ToString() & "\CodeQR\CodeQR")
                                        For Each MyTable In rptReport.Database.Tables
                                            myLogin = MyTable.LogOnInfo
                                            myLogin.ConnectionInfo.Password = gstrDBPassword
                                            myLogin.ConnectionInfo.UserID = gstrDBUser
                                            MyTable.ApplyLogOnInfo(myLogin)
                                        Next
                                    Catch ex As Exception
                                        MessageBox.Show("Imposible Generar Reporte", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                    End Try
                                End If
                            End If
                        End If
                        ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
                        blnResumen = True

                        Dim objfrmReportView As frmReportView
                        objfrmReportView = New frmReportView
                        'objfrmReportView.MdiParent = Me.MdiParent
                        objfrmReportView.Source = rptReport
                        objfrmReportView.EnableOnlyPdf = True
                        objfrmReportView.GenerarPDF = PDF

                        Dim strNomDummy As String
                        strNomDummy = InvoiceID.ToString() + "_" + random.Next(0, 1000000).ToString()
                        strNombrePDF = System.Configuration.ConfigurationManager.AppSettings("pdfpath").ToString & "\" & strNomDummy & ".pdf"
                        objfrmReportView.FileNameEB = strNomDummy
                        'objfrmReportView.FileNameEB = InvoiceID.ToString() + "_" + random.Next(0, 1000000).ToString()

                        objfrmReportView.Show()
                        PDFFile = objfrmReportView.GetPDFFile()
                        objfrmReportView = Nothing
                        ' lista de detalle en factura resumida
                        ' sp_InvoiceSummarized
                        objDatabase = Nothing

                        ''''''''''''''''''''''''''''''''''''''''''
                        Dim objDatabase1 As New DB_Component_V2.DataBaseCompV2.clsDbOperation
                        Dim dsRemision As New DataSet

                        objDatabase1.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                        objDatabase1.SPName = "sp_InvoiceSummarized"

                        objDatabase1.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
                        objParameters = New Collection

                        AddParameter("@intBillID", DbType.Int32, InvoiceID, ParameterDirection.Input)

                        If objDatabase1.ExecuteSP(objParameters) Then

                            dsRemision = objDatabase1.Dataset

                            'Dim rptReport1 As New CrystalDecisions.CrystalReports.Engine.ReportDocument
                            Dim rptReport1 As New Integra_Report.Integra_report.ReportDocument()
                            Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table

                            rptReport1.Load(
                                System.Configuration.ConfigurationManager.AppSettings("PathReports").ToString() & "\Billing\rptRemision.rpt")

                            tbCurrent = rptReport1.Database.Tables(0)
                            tbCurrent.SetDataSource(dsRemision.Tables(0))

                            Dim objfrmReportView1 As frmReportView
                            objfrmReportView1 = New frmReportView

                            'objfrmReportView1.MdiParent = Me.MdiParent
                            objfrmReportView1.Source = rptReport1
                            objfrmReportView1.EnableOnlyPdf = True
                            objfrmReportView1.Show()
                            objfrmReportView1 = Nothing

                        End If

                        objDatabase1 = Nothing
                        '''''''''''''''''''''''''''''''''''''''

                    End If
                End If

                '''''''''''''''''''''''''   fin  manuel
                If blnResumen = False Then  ' manuel
                    Dim oCrParam As New CrystalDecisions.Shared.ParameterField
                    'application.LocalUserAppDataPath
                    Try
                        Dim odb As DB_Component_V2.DataBaseCompV2.clsDbOperation
                        Dim drrows() As DataRow
                        Dim sp As String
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
                                IsADO = drrows(0).Item("IsADO")

                                If IsDBNull(drrows(0).Item("sp")) Then
                                    sp = "sp_FacturaEstandar"
                                Else
                                    sp = drrows(0).Item("sp")
                                End If

                            End If
                        End If

                        If IsADO Then
                            Dim dsFac As New DataSet
                            Dim objDatabase9 As New DataBaseCompV2.clsDbOperation
                            Dim MontoLetras As String

                            objDatabase9.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                            objDatabase9.SPName = sp
                            objDatabase9.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
                            oParoms = New Collection

                            'numfoc = numfoc.Substring(Prefix.Length, numfoc.Length - Prefix.Length)
                            'Cristhianjr - Solo se hace el substring en caso de teenr un prefijo
                            Dim numeroFactura As String = GetInvoice(InvoiceID)
                            If Not String.IsNullOrEmpty(Prefix) Then
                                numeroFactura = numeroFactura.Substring(Prefix.Length, numeroFactura.Length - Prefix.Length)
                            End If


                            Prefix = setPrefix(gintTravelAgencyBranchID, CInt(IIf(gMContingency = 0, 1, 82)))

                            AddParametro("@InvoiceIni", DbType.String, numeroFactura, ParameterDirection.Input)
                            AddParametro("@InvoiceFin", DbType.String, numeroFactura, ParameterDirection.Input)
                            AddParametro("@TravelAgyBranchId", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)
                            AddParametro("@Prefix", DbType.String, Prefix, ParameterDirection.Input)
                            If objDatabase9.ExecuteSP(oParoms) Then
                                dsFac = objDatabase9.Dataset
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
                                'Dim rptReport As New Integra_Report.Integra_report.ReportDocument
                                Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table

                                rptReport.Load(Directory.GetCurrentDirectory().ToString() & strReportName)
                                rptReport.SetParameterValue("PicturePath", Directory.GetCurrentDirectory().ToString() & "\CodeQR\CodeQR")
                                rptReport.SetParameterValue("@Prefix", Prefix)


                                '06/06/2007 se agregan los campos para la impresion de la palabra copia en la factura cuando se realiza la facturación de las remisiones
                                ' Validacion de control de mensaje de copia en factura
                                Dim objBranchParameter As New appAgyBranchParameter.AppAgyBranchParameter
                                objBranchParameter.ParameterId = 10
                                objBranchParameter.TravelAgencyBranchId = CInt(gintTravelAgencyBranchID)
                                objBranchParameter.UdlFileName = gstrBackOfficeUDLName
                                objBranchParameter.GetParameterValue()

                                If objBranchParameter.booleanValue Then
                                    rptReport.SetParameterValue("@Original", True)
                                    rptReport.SetParameterValue("@Manual", False)
                                End If
                                objBranchParameter = Nothing

                                tbCurrent = rptReport.Database.Tables(0)
                                tbCurrent.SetDataSource(dsFac.Tables(0))
                                'PrintDocument(rptReport1)
                            Else
                                MessageBox.Show(objDatabase9.ErrorDescription, "Impresion factura de Remisiones", MessageBoxButtons.OK)

                                Exit Function
                            End If
                        Else

                            rptReport.Load(Application.StartupPath & strReportName)
                            rptReport.SetDatabaseLogon(gstrDBUser, gstrDBPassword, gstrDBServerName, gstrDBName)
                            rptReport.Refresh()
                            Dim numeroFactura As String = GetInvoice(InvoiceID)
                            If Not String.IsNullOrEmpty(Prefix) Then
                                numeroFactura = numeroFactura.Substring(Prefix.Length, numeroFactura.Length - Prefix.Length)
                            End If
                            rptReport.SetParameterValue("@InitialInvoiceNumber", numeroFactura)
                            rptReport.SetParameterValue("@EndInvoiceNumber", numeroFactura)
                            'rptReport.SetParameterValue("@InitialInvoiceNumber", GetInvoice(InvoiceID).Replace(Prefix, ""))
                            'rptReport.SetParameterValue("@EndInvoiceNumber", GetInvoice(InvoiceID).Replace(Prefix, ""))
                            rptReport.SetParameterValue("@travelagencybranchId", gintTravelAgencyBranchID.ToString)
                            rptReport.SetParameterValue("PicturePath", Directory.GetCurrentDirectory().ToString() & "\CodeQR\CodeQR")
                            rptReport.SetParameterValue("@Prefix", Prefix)
                            '06/06/2007 se agregan los campos para la impresion de la palabra copia en la factura cuando se realiza la facturación de las remisiones
                            ' Validacion de control de mensaje de copia en factura
                            Dim objBranchParameter As New appAgyBranchParameter.AppAgyBranchParameter
                            objBranchParameter.ParameterId = 10
                            objBranchParameter.TravelAgencyBranchId = CInt(gintTravelAgencyBranchID)
                            objBranchParameter.UdlFileName = gstrBackOfficeUDLName
                            objBranchParameter.GetParameterValue()

                            If objBranchParameter.booleanValue Then
                                rptReport.SetParameterValue("@Original", True)
                                rptReport.SetParameterValue("@Manual", False)
                            End If
                            objBranchParameter = Nothing

                        End If

                        For Each MyTable In rptReport.Database.Tables
                            myLogin = MyTable.LogOnInfo
                            myLogin.ConnectionInfo.Password = gstrDBPassword
                            myLogin.ConnectionInfo.UserID = gstrDBUser
                            MyTable.ApplyLogOnInfo(myLogin)
                        Next


                        Dim objfrmReportView As frmReportView
                        objfrmReportView = New frmReportView
                        'objfrmReportView.MdiParent = Me.MdiParent
                        objfrmReportView.EnableOnlyPdf = True
                        objfrmReportView.Source = rptReport
                        'CJaramillo [EB]
                        objfrmReportView.GenerarPDF = PDF

                        Dim strNomDummy1 As String
                        strNomDummy1 = InvoiceID.ToString() + "_" + random.Next(0, 1000000).ToString()
                        strNombrePDF = System.Configuration.ConfigurationManager.AppSettings("pdfpath").ToString & "\" & strNomDummy1 & ".pdf"
                        objfrmReportView.FileNameEB = strNomDummy1


                        'objfrmReportView.FileNameEB = InvoiceID.ToString() + "_" + random.Next(0, 1000000).ToString()
                        ' 'objfrmReportView.crvReportView.RefreshReport()
                        objfrmReportView.Show()
                        PDFFile = objfrmReportView.GetPDFFile()

                    Catch ex As Exception
                        MessageBox.Show("Imposible Generar Reporte", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    End Try
                End If
            Catch ex As Exception
                Dim exe As New IntegraExceptions.clsException
                exe.SaveException(ex.Message.ToString, ex.StackTrace.ToString, System.Reflection.MethodInfo.GetCurrentMethod.Name, "", ex.Source.ToString)

                MessageBox.Show("Imposible Generar Reporte", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Warning)


            End Try
        End Function
        '
        'Function GetInvoice
        'Obj: Obtener el Numero de la Factura a partir de su ID
        'InvoiceID: ID de la factura
        '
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

        Private Function GetInvoice(ByVal InvoiceID As String) As String
            Dim objDatabase1 As New DB_Component_V2.DataBaseCompV2.clsDbOperation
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


        Private Sub cmdAceptar_Click(sender As System.Object, e As System.EventArgs) Handles cmdAceptar.Click
            Dim cantidadMaxItemsXFactura As Integer
            cantidadMaxItemsXFactura = Convert.ToInt32(ConfigurationManager.AppSettings("cantidadMaxItemsXFactura"))

            If Not IsNothing(dsRem) Then
                If dsRem.Tables(0).Rows.Count > 0 Then
                    If (dsRem.Tables(0).Rows.Count >= cantidadMaxItemsXFactura) Then
                        MsgBox("De acuerdo a las últimas regulaciones de la DIAN no se puede generar facturas de mas de " & cantidadMaxItemsXFactura & " Items")
                        Exit Sub
                    End If

                    Dim frmData As New frmInvoiceData
                        frmData.datInitial = datInitial
                        frmData.diasVence = diasVence
                        frmData.dtTiqueteador = dtTiqueteador
                        frmData.dtVendedor = dtVendedor
                        frmData.booOrden = booOrden
                        frmData.dsDestination = dsDestination
                        frmData.dsRem = dsRem
                        frmData.Coin = cboCoin.Text
                        frmData.ThirdPartyId = txtIdentification.Tag



                        '''''''''''''''''''''''''''''''''''''''''''''''''''''''
                        Dim workRow() As DataRow
                        workRow = dsRem.Tables(0).Select()

                        Dim strv As String
                        strv = dsRem.Tables(0).Rows(0).Item("Vendedor")
                        If strv.Length > 0 Then
                            frmData.llevaVen = dsRem.Tables(0).Rows(0).Item("VenId")
                            Dim i As New Integer
                            For i = 0 To workRow.GetLength(0) - 1

                                If workRow(i).Item("Vendedor") <> strv Then
                                    frmData.llevaVen = 0
                                    Exit For
                                End If

                            Next
                            'workRow = Nothing
                        Else
                            frmData.llevaVen = 0
                        End If

                        Dim strt As String
                        strt = dsRem.Tables(0).Rows(0).Item("Tiqueteador")
                        If strt.Length > 0 Then
                            frmData.llevaTiq = dsRem.Tables(0).Rows(0).Item("TktId")
                            Dim i As New Integer
                            For i = 0 To workRow.GetLength(0) - 1
                                If workRow(i).Item("Tiqueteador") <> strt Then
                                    frmData.llevaTiq = 0
                                    Exit For
                                End If
                            Next
                            workRow = Nothing
                        Else
                            frmData.llevaTiq = 0
                        End If


                        ''''''''''''''''''''''''''''''''''''''''''''''''''''''''
                        'Dim strv As String
                        'strv = dsRem.Tables(0).Rows(0).Item("Vendedor")
                        'If strv.Length > 0 Then
                        '    frmData.llevaVen = dsRem.Tables(0).Rows(0).Item("VenId")
                        'Else
                        '    frmData.llevaVen = 0
                        'End If

                        'Dim strt As String
                        'strt = dsRem.Tables(0).Rows(0).Item("Tiqueteador")
                        'If strt.Length > 0 Then
                        '    frmData.llevaTiq = dsRem.Tables(0).Rows(0).Item("TktId")
                        'Else
                        '    frmData.llevaTiq = 0
                        'End If

                        '''''''''''''''''''''''''''''''''''''''''''''''''''

                        frmData.ShowDialog()

                        If frmData.Resultado Then
                            If frmData.Imprime > 0 Then
                                numfoc = frmData.numfoc
                                'CJaramillo - [EB]
                                'PrintInvoice(frmData.Imprime, frmData.Monto, True)
                                'frmData.generateGraphicRepresentation(8, PDFFile, strNombrePDF)
                            End If
                            LoadReferences(False)
                            'RaiseEvent Desechar(Me.tagID)
                            'Me.Dispose()
                        Else

                            If frmData.ResulCancela Then
                                RaiseEvent Desechar(Me.tagID)
                                Me.Dispose()
                            Else
                                RaiseEvent Desechar(Me.tagID)
                                Me.Dispose()
                            End If

                        End If



                        'OJO aqui cerrar si se facturo
                    Else

                        MessageBox.Show("No existe información para facturar", "", MessageBoxButtons.OK, MessageBoxIcon.Information)

                    End If
                Else

                    MessageBox.Show("No existe información para facturar", "", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If

        End Sub

        Private Sub cmdCancelar_Click(sender As System.Object, e As System.EventArgs) Handles cmdCancelar.Click
            RaiseEvent Desechar(Me.tagID)
            Me.Dispose()
        End Sub

        Private Sub cboCoin_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) Handles cboCoin.SelectedIndexChanged
            Me.grdRemisionh.DataSource = Nothing
            Me.grdRemisionh.Update()
            Me.dsRem = Nothing
        End Sub


    End Class
End Namespace

