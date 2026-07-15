Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Billing_IO
    Public Class frmChangePayment
        'Inherits IntegraMenuUserC.IntegraForm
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
        Friend WithEvents gbPayments As System.Windows.Forms.GroupBox
        Friend WithEvents lblVoucher As IntegraMenuUserC.uscLabel
        Friend WithEvents txtVoucher As System.Windows.Forms.TextBox
        Friend WithEvents txtCardType As System.Windows.Forms.TextBox
        Friend WithEvents lblCards As IntegraMenuUserC.uscLabel
        Friend WithEvents cmdAddPayment As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents lblValue As IntegraMenuUserC.uscLabel
        Friend WithEvents cboCards As System.Windows.Forms.ComboBox
        Friend WithEvents txtPaymentValue As System.Windows.Forms.TextBox
        Friend WithEvents lblPayment As IntegraMenuUserC.uscLabel
        Friend WithEvents cboPaymentMethod As System.Windows.Forms.ComboBox
        Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents dgtcProductName As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents dgtcDocument As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents dgtcPax As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents dgtcTotalValue As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTableStyle2 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents dgtcPaymentMethod As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents dgtcValue As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents dgtcVoucher As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents dgtcFiledetailId As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents lblmessage As IntegraMenuUserC.uscLabel
        Friend WithEvents cmdOk As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents Label4 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtAuthorization As System.Windows.Forms.TextBox
        Friend WithEvents imgListToolBar As System.Windows.Forms.ImageList
        Friend WithEvents cmdNewCCard As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents btnCancelar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents gpbCustomer As System.Windows.Forms.GroupBox
        Friend WithEvents dtpFinaldate As System.Windows.Forms.DateTimePicker
        Friend WithEvents dtpInitialDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents Label3 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label2 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label1 As IntegraMenuUserC.uscLabel
        Friend WithEvents cmdCustomerSearch As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents lblCustomer As IntegraMenuUserC.uscLabel
        Friend WithEvents txtCustomer As System.Windows.Forms.TextBox
        Friend WithEvents txtIdentification As System.Windows.Forms.TextBox
        Friend WithEvents cmdLoadSoldItems As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents OptTicket As System.Windows.Forms.RadioButton
        Friend WithEvents Label5 As IntegraMenuUserC.uscLabel
        Friend WithEvents TxtSerie As System.Windows.Forms.TextBox
        Friend WithEvents TxtNumero As System.Windows.Forms.TextBox
        Friend WithEvents Label6 As IntegraMenuUserC.uscLabel
        Friend WithEvents dtgItems As System.Windows.Forms.DataGrid
        Friend WithEvents grdPayment As System.Windows.Forms.DataGrid
        Friend WithEvents OptCustomer As System.Windows.Forms.RadioButton
        Friend WithEvents Propia As DataGridTextBoxColumn
        Friend WithEvents cmdEliminar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents gpbTicket As System.Windows.Forms.GroupBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmChangePayment))
        Me.gbPayments = New System.Windows.Forms.GroupBox()
            Me.cmdEliminar = New IntegraMenuUserC.uscIntegraBoton()
            Me.btnCancelar = New IntegraMenuUserC.uscIntegraBoton()
            Me.cmdNewCCard = New IntegraMenuUserC.uscIntegraBoton()
            Me.imgListToolBar = New System.Windows.Forms.ImageList(Me.components)
            Me.Label4 = New IntegraMenuUserC.uscLabel()
            Me.txtAuthorization = New System.Windows.Forms.TextBox()
            Me.cmdOk = New IntegraMenuUserC.uscIntegraBoton()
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
            Me.DataGridTableStyle2 = New System.Windows.Forms.DataGridTableStyle()
            Me.dgtcPaymentMethod = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.dgtcValue = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.dgtcVoucher = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.Propia = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.cboPaymentMethod = New System.Windows.Forms.ComboBox()
            Me.dtgItems = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
            Me.dgtcProductName = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.dgtcDocument = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.dgtcPax = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.dgtcTotalValue = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.dgtcFiledetailId = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.GroupBox2 = New System.Windows.Forms.GroupBox()
            Me.lblmessage = New IntegraMenuUserC.uscLabel()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.gpbTicket = New System.Windows.Forms.GroupBox()
            Me.Label6 = New IntegraMenuUserC.uscLabel()
            Me.TxtNumero = New System.Windows.Forms.TextBox()
            Me.TxtSerie = New System.Windows.Forms.TextBox()
            Me.Label5 = New IntegraMenuUserC.uscLabel()
            Me.OptTicket = New System.Windows.Forms.RadioButton()
            Me.OptCustomer = New System.Windows.Forms.RadioButton()
            Me.cmdLoadSoldItems = New IntegraMenuUserC.uscIntegraBoton()
            Me.gpbCustomer = New System.Windows.Forms.GroupBox()
            Me.dtpFinaldate = New System.Windows.Forms.DateTimePicker()
            Me.dtpInitialDate = New System.Windows.Forms.DateTimePicker()
            Me.Label3 = New IntegraMenuUserC.uscLabel()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.cmdCustomerSearch = New IntegraMenuUserC.uscIntegraBoton()
            Me.lblCustomer = New IntegraMenuUserC.uscLabel()
            Me.txtCustomer = New System.Windows.Forms.TextBox()
            Me.txtIdentification = New System.Windows.Forms.TextBox()
            Me.gbPayments.SuspendLayout()
            CType(Me.grdPayment, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.dtgItems, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.GroupBox2.SuspendLayout()
            Me.GroupBox1.SuspendLayout()
            Me.gpbTicket.SuspendLayout()
            Me.gpbCustomer.SuspendLayout()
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
            'gbPayments
            '
            Me.gbPayments.Controls.Add(Me.cmdEliminar)
            Me.gbPayments.Controls.Add(Me.btnCancelar)
            Me.gbPayments.Controls.Add(Me.cmdNewCCard)
            Me.gbPayments.Controls.Add(Me.Label4)
            Me.gbPayments.Controls.Add(Me.txtAuthorization)
            Me.gbPayments.Controls.Add(Me.cmdOk)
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
            Me.gbPayments.Location = New System.Drawing.Point(3, 381)
            Me.gbPayments.Name = "gbPayments"
            Me.gbPayments.Size = New System.Drawing.Size(638, 126)
            Me.gbPayments.TabIndex = 25
            Me.gbPayments.TabStop = False
            Me.gbPayments.Text = "Nueva forma de pago"
            '
            'cmdEliminar
            '
            Me.cmdEliminar.Location = New System.Drawing.Point(276, 40)
            Me.cmdEliminar.Name = "cmdEliminar"
            Me.cmdEliminar.Size = New System.Drawing.Size(64, 21)
            Me.cmdEliminar.TabIndex = 45
            Me.cmdEliminar.Text = "Eliminar"
            Me.cmdEliminar.Visible = False
            '
            'btnCancelar
            '
            Me.btnCancelar.Location = New System.Drawing.Point(520, 97)
            Me.btnCancelar.Name = "btnCancelar"
            Me.btnCancelar.Size = New System.Drawing.Size(72, 23)
            Me.btnCancelar.TabIndex = 44
            Me.btnCancelar.Text = "Cancelar"
            '
            'cmdNewCCard
            '
            Me.cmdNewCCard.ImageIndex = 4
            Me.cmdNewCCard.ImageList = Me.imgListToolBar
            Me.cmdNewCCard.Location = New System.Drawing.Point(168, 85)
            Me.cmdNewCCard.Name = "cmdNewCCard"
            Me.cmdNewCCard.Size = New System.Drawing.Size(21, 19)
            Me.cmdNewCCard.TabIndex = 43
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
            '
            'Label4
            '
            Me.Label4.AutoSize = True
            Me.Label4.Location = New System.Drawing.Point(270, 63)
            Me.Label4.Name = "Label4"
            Me.Label4.Size = New System.Drawing.Size(65, 13)
            Me.Label4.TabIndex = 42
            Me.Label4.Text = "Autorizacion"
            '
            'txtAuthorization
            '
            Me.txtAuthorization.Location = New System.Drawing.Point(272, 85)
            Me.txtAuthorization.Name = "txtAuthorization"
            Me.txtAuthorization.Size = New System.Drawing.Size(64, 20)
            Me.txtAuthorization.TabIndex = 39
            '
            'cmdOk
            '
            Me.cmdOk.Location = New System.Drawing.Point(442, 97)
            Me.cmdOk.Name = "cmdOk"
            Me.cmdOk.Size = New System.Drawing.Size(72, 23)
            Me.cmdOk.TabIndex = 41
            Me.cmdOk.Text = "Aceptar"
            '
            'lblVoucher
            '
            Me.lblVoucher.AutoSize = True
            Me.lblVoucher.Location = New System.Drawing.Point(188, 63)
            Me.lblVoucher.Name = "lblVoucher"
            Me.lblVoucher.Size = New System.Drawing.Size(47, 13)
            Me.lblVoucher.TabIndex = 10
            Me.lblVoucher.Text = "Voucher"
            '
            'txtVoucher
            '
            Me.txtVoucher.Location = New System.Drawing.Point(192, 85)
            Me.txtVoucher.Name = "txtVoucher"
            Me.txtVoucher.Size = New System.Drawing.Size(64, 20)
            Me.txtVoucher.TabIndex = 38
            '
            'txtCardType
            '
            Me.txtCardType.Enabled = False
            Me.txtCardType.Location = New System.Drawing.Point(16, 85)
            Me.txtCardType.Name = "txtCardType"
            Me.txtCardType.Size = New System.Drawing.Size(40, 20)
            Me.txtCardType.TabIndex = 36
            '
            'lblCards
            '
            Me.lblCards.AutoSize = True
            Me.lblCards.Location = New System.Drawing.Point(16, 63)
            Me.lblCards.Name = "lblCards"
            Me.lblCards.Size = New System.Drawing.Size(40, 13)
            Me.lblCards.TabIndex = 7
            Me.lblCards.Text = "Tarjeta"
            '
            'cmdAddPayment
            '
            Me.cmdAddPayment.Location = New System.Drawing.Point(275, 22)
            Me.cmdAddPayment.Name = "cmdAddPayment"
            Me.cmdAddPayment.Size = New System.Drawing.Size(64, 21)
            Me.cmdAddPayment.TabIndex = 40
            Me.cmdAddPayment.Text = "Agregar"
            '
            'lblValue
            '
            Me.lblValue.AutoSize = True
            Me.lblValue.Location = New System.Drawing.Point(192, 15)
            Me.lblValue.Name = "lblValue"
            Me.lblValue.Size = New System.Drawing.Size(31, 13)
            Me.lblValue.TabIndex = 5
            Me.lblValue.Text = "Valor"
            '
            'cboCards
            '
            Me.cboCards.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboCards.Location = New System.Drawing.Point(56, 85)
            Me.cboCards.Name = "cboCards"
            Me.cboCards.Size = New System.Drawing.Size(112, 21)
            Me.cboCards.TabIndex = 37
            '
            'txtPaymentValue
            '
            Me.txtPaymentValue.Location = New System.Drawing.Point(192, 33)
            Me.txtPaymentValue.Name = "txtPaymentValue"
            Me.txtPaymentValue.Size = New System.Drawing.Size(64, 20)
            Me.txtPaymentValue.TabIndex = 35
            '
            'lblPayment
            '
            Me.lblPayment.AutoSize = True
            Me.lblPayment.Location = New System.Drawing.Point(16, 15)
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
            Me.grdPayment.Location = New System.Drawing.Point(375, 18)
            Me.grdPayment.Name = "grdPayment"
            Me.grdPayment.Size = New System.Drawing.Size(256, 74)
            Me.grdPayment.TabIndex = 1
            Me.grdPayment.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle2})
            Me.grdPayment.TabStop = False
            '
            'DataGridTableStyle2
            '
            Me.DataGridTableStyle2.DataGrid = Me.grdPayment
            Me.DataGridTableStyle2.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.dgtcPaymentMethod, Me.dgtcValue, Me.dgtcVoucher, Me.Propia})
            Me.DataGridTableStyle2.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'dgtcPaymentMethod
            '
            Me.dgtcPaymentMethod.Format = ""
            Me.dgtcPaymentMethod.FormatInfo = Nothing
            Me.dgtcPaymentMethod.HeaderText = "Forma de Pago"
            Me.dgtcPaymentMethod.Width = 75
            '
            'dgtcValue
            '
            Me.dgtcValue.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.dgtcValue.Format = "###,###,###.00"
            Me.dgtcValue.FormatInfo = Nothing
            Me.dgtcValue.HeaderText = "Valor"
            Me.dgtcValue.Width = 75
            '
            'dgtcVoucher
            '
            Me.dgtcVoucher.Format = ""
            Me.dgtcVoucher.FormatInfo = Nothing
            Me.dgtcVoucher.HeaderText = "Voucher"
            Me.dgtcVoucher.Width = 75
            '
            'Propia
            '
            Me.Propia.Format = ""
            Me.Propia.FormatInfo = Nothing
            Me.Propia.Width = 0
            '
            'cboPaymentMethod
            '
            Me.cboPaymentMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboPaymentMethod.Location = New System.Drawing.Point(16, 33)
            Me.cboPaymentMethod.Name = "cboPaymentMethod"
            Me.cboPaymentMethod.Size = New System.Drawing.Size(152, 21)
            Me.cboPaymentMethod.TabIndex = 34
            '
            'dtgItems
            '
            Me.dtgItems.DataMember = ""
            Me.dtgItems.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.dtgItems.Location = New System.Drawing.Point(16, 30)
            Me.dtgItems.Name = "dtgItems"
            Me.dtgItems.ReadOnly = True
            Me.dtgItems.Size = New System.Drawing.Size(616, 104)
            Me.dtgItems.TabIndex = 28
            Me.dtgItems.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
            '
            'DataGridTableStyle1
            '
            Me.DataGridTableStyle1.DataGrid = Me.dtgItems
            Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.dgtcProductName, Me.dgtcDocument, Me.dgtcPax, Me.dgtcTotalValue, Me.dgtcFiledetailId})
            Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'dgtcProductName
            '
            Me.dgtcProductName.Format = ""
            Me.dgtcProductName.FormatInfo = Nothing
            Me.dgtcProductName.HeaderText = "Producto"
            Me.dgtcProductName.Width = 150
            '
            'dgtcDocument
            '
            Me.dgtcDocument.Format = ""
            Me.dgtcDocument.FormatInfo = Nothing
            Me.dgtcDocument.HeaderText = "No. Documento"
            Me.dgtcDocument.Width = 150
            '
            'dgtcPax
            '
            Me.dgtcPax.Format = ""
            Me.dgtcPax.FormatInfo = Nothing
            Me.dgtcPax.HeaderText = "Titular"
            Me.dgtcPax.Width = 200
            '
            'dgtcTotalValue
            '
            Me.dgtcTotalValue.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.dgtcTotalValue.Format = "###,###,###.00"
            Me.dgtcTotalValue.FormatInfo = Nothing
            Me.dgtcTotalValue.HeaderText = "Valor Total"
            Me.dgtcTotalValue.Width = 75
            '
            'dgtcFiledetailId
            '
            Me.dgtcFiledetailId.Format = ""
            Me.dgtcFiledetailId.FormatInfo = Nothing
            Me.dgtcFiledetailId.Width = 0
            '
            'GroupBox2
            '
            Me.GroupBox2.Controls.Add(Me.lblmessage)
            Me.GroupBox2.Controls.Add(Me.dtgItems)
            Me.GroupBox2.Location = New System.Drawing.Point(3, 231)
            Me.GroupBox2.Name = "GroupBox2"
            Me.GroupBox2.Size = New System.Drawing.Size(638, 149)
            Me.GroupBox2.TabIndex = 29
            Me.GroupBox2.TabStop = False
            Me.GroupBox2.Text = "Listado de Productos"
            '
            'lblmessage
            '
            Me.lblmessage.AutoSize = True
            Me.lblmessage.Location = New System.Drawing.Point(16, 15)
            Me.lblmessage.Name = "lblmessage"
            Me.lblmessage.Size = New System.Drawing.Size(408, 13)
            Me.lblmessage.TabIndex = 29
            Me.lblmessage.Text = "Haga doble click sobre el item que desee para conocer la forma de pago relacionad" &
    "a"
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.gpbTicket)
            Me.GroupBox1.Controls.Add(Me.OptTicket)
            Me.GroupBox1.Controls.Add(Me.OptCustomer)
            Me.GroupBox1.Controls.Add(Me.cmdLoadSoldItems)
            Me.GroupBox1.Controls.Add(Me.gpbCustomer)
            Me.GroupBox1.Location = New System.Drawing.Point(3, 57)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(638, 168)
            Me.GroupBox1.TabIndex = 33
            Me.GroupBox1.TabStop = False
            Me.GroupBox1.Text = "Criterios de Búsqueda"
            '
            'gpbTicket
            '
            Me.gpbTicket.Controls.Add(Me.Label6)
            Me.gpbTicket.Controls.Add(Me.TxtNumero)
            Me.gpbTicket.Controls.Add(Me.TxtSerie)
            Me.gpbTicket.Controls.Add(Me.Label5)
            Me.gpbTicket.Location = New System.Drawing.Point(40, 104)
            Me.gpbTicket.Name = "gpbTicket"
            Me.gpbTicket.Size = New System.Drawing.Size(345, 52)
            Me.gpbTicket.TabIndex = 34
            Me.gpbTicket.TabStop = False
            Me.gpbTicket.Text = "Nro. Tickete"
            '
            'Label6
            '
            Me.Label6.AutoSize = True
            Me.Label6.Location = New System.Drawing.Point(139, 20)
            Me.Label6.Name = "Label6"
            Me.Label6.Size = New System.Drawing.Size(50, 13)
            Me.Label6.TabIndex = 3
            Me.Label6.Text = "Número :"
            '
            'TxtNumero
            '
            Me.TxtNumero.Location = New System.Drawing.Point(240, 19)
            Me.TxtNumero.Name = "TxtNumero"
            Me.TxtNumero.Size = New System.Drawing.Size(80, 20)
            Me.TxtNumero.TabIndex = 2
            '
            'TxtSerie
            '
            Me.TxtSerie.Location = New System.Drawing.Point(73, 18)
            Me.TxtSerie.Name = "TxtSerie"
            Me.TxtSerie.Size = New System.Drawing.Size(56, 20)
            Me.TxtSerie.TabIndex = 1
            '
            'Label5
            '
            Me.Label5.AutoSize = True
            Me.Label5.Location = New System.Drawing.Point(8, 19)
            Me.Label5.Name = "Label5"
            Me.Label5.Size = New System.Drawing.Size(37, 13)
            Me.Label5.TabIndex = 0
            Me.Label5.Text = "Serie :"
            '
            'OptTicket
            '
            Me.OptTicket.Location = New System.Drawing.Point(16, 126)
            Me.OptTicket.Name = "OptTicket"
            Me.OptTicket.Size = New System.Drawing.Size(16, 22)
            Me.OptTicket.TabIndex = 33
            '
            'OptCustomer
            '
            Me.OptCustomer.Checked = True
            Me.OptCustomer.Location = New System.Drawing.Point(16, 45)
            Me.OptCustomer.Name = "OptCustomer"
            Me.OptCustomer.Size = New System.Drawing.Size(16, 22)
            Me.OptCustomer.TabIndex = 32
            Me.OptCustomer.TabStop = True
            '
            'cmdLoadSoldItems
            '
            Me.cmdLoadSoldItems.Location = New System.Drawing.Point(402, 134)
            Me.cmdLoadSoldItems.Name = "cmdLoadSoldItems"
            Me.cmdLoadSoldItems.Size = New System.Drawing.Size(80, 22)
            Me.cmdLoadSoldItems.TabIndex = 31
            Me.cmdLoadSoldItems.Text = "Cargar"
            '
            'gpbCustomer
            '
            Me.gpbCustomer.Controls.Add(Me.dtpFinaldate)
            Me.gpbCustomer.Controls.Add(Me.dtpInitialDate)
            Me.gpbCustomer.Controls.Add(Me.Label3)
            Me.gpbCustomer.Controls.Add(Me.Label2)
            Me.gpbCustomer.Controls.Add(Me.Label1)
            Me.gpbCustomer.Controls.Add(Me.cmdCustomerSearch)
            Me.gpbCustomer.Controls.Add(Me.lblCustomer)
            Me.gpbCustomer.Controls.Add(Me.txtCustomer)
            Me.gpbCustomer.Controls.Add(Me.txtIdentification)
            Me.gpbCustomer.Location = New System.Drawing.Point(40, 22)
            Me.gpbCustomer.Name = "gpbCustomer"
            Me.gpbCustomer.Size = New System.Drawing.Size(566, 83)
            Me.gpbCustomer.TabIndex = 27
            Me.gpbCustomer.TabStop = False
            Me.gpbCustomer.Text = "Datos del Cliente."
            '
            'dtpFinaldate
            '
            Me.dtpFinaldate.CustomFormat = "dd/MM/yyyy"
            Me.dtpFinaldate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpFinaldate.Location = New System.Drawing.Point(453, 43)
            Me.dtpFinaldate.Name = "dtpFinaldate"
            Me.dtpFinaldate.Size = New System.Drawing.Size(88, 20)
            Me.dtpFinaldate.TabIndex = 19
            '
            'dtpInitialDate
            '
            Me.dtpInitialDate.CustomFormat = "dd/MM/yyyy"
            Me.dtpInitialDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpInitialDate.Location = New System.Drawing.Point(344, 43)
            Me.dtpInitialDate.Name = "dtpInitialDate"
            Me.dtpInitialDate.Size = New System.Drawing.Size(88, 20)
            Me.dtpInitialDate.TabIndex = 18
            '
            'Label3
            '
            Me.Label3.AutoSize = True
            Me.Label3.Location = New System.Drawing.Point(453, 15)
            Me.Label3.Name = "Label3"
            Me.Label3.Size = New System.Drawing.Size(62, 13)
            Me.Label3.TabIndex = 17
            Me.Label3.Text = "Fecha Final"
            '
            'Label2
            '
            Me.Label2.AutoSize = True
            Me.Label2.Location = New System.Drawing.Point(342, 15)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(67, 13)
            Me.Label2.TabIndex = 16
            Me.Label2.Text = "Fecha Inicial"
            '
            'Label1
            '
            Me.Label1.AutoSize = True
            Me.Label1.Location = New System.Drawing.Point(16, 15)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(73, 13)
            Me.Label1.TabIndex = 15
            Me.Label1.Text = "Identificación:"
            '
            'cmdCustomerSearch
            '
            Me.cmdCustomerSearch.Location = New System.Drawing.Point(128, 43)
            Me.cmdCustomerSearch.Name = "cmdCustomerSearch"
            Me.cmdCustomerSearch.Size = New System.Drawing.Size(24, 19)
            Me.cmdCustomerSearch.TabIndex = 1
            Me.cmdCustomerSearch.Text = "..."
            '
            'lblCustomer
            '
            Me.lblCustomer.AutoSize = True
            Me.lblCustomer.Location = New System.Drawing.Point(168, 15)
            Me.lblCustomer.Name = "lblCustomer"
            Me.lblCustomer.Size = New System.Drawing.Size(82, 13)
            Me.lblCustomer.TabIndex = 7
            Me.lblCustomer.Text = "Nombre Cliente:"
            '
            'txtCustomer
            '
            Me.txtCustomer.Location = New System.Drawing.Point(168, 43)
            Me.txtCustomer.Name = "txtCustomer"
            Me.txtCustomer.ReadOnly = True
            Me.txtCustomer.Size = New System.Drawing.Size(152, 20)
            Me.txtCustomer.TabIndex = 2
            '
            'txtIdentification
            '
            Me.txtIdentification.Location = New System.Drawing.Point(16, 43)
            Me.txtIdentification.Name = "txtIdentification"
            Me.txtIdentification.Size = New System.Drawing.Size(104, 20)
            Me.txtIdentification.TabIndex = 0
            Me.txtIdentification.Tag = "0"
            '
            'frmChangePayment
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.GroupBox1)
            Me.Controls.Add(Me.GroupBox2)
            Me.Controls.Add(Me.gbPayments)
            Me.Name = "frmChangePayment"
            Me.Size = New System.Drawing.Size(652, 513)
            Me.Controls.SetChildIndex(Me.gbPayments, 0)
            Me.Controls.SetChildIndex(Me.GroupBox2, 0)
            Me.Controls.SetChildIndex(Me.GroupBox1, 0)
            Me.gbPayments.ResumeLayout(False)
            Me.gbPayments.PerformLayout()
            CType(Me.grdPayment, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.dtgItems, System.ComponentModel.ISupportInitialize).EndInit()
            Me.GroupBox2.ResumeLayout(False)
            Me.GroupBox2.PerformLayout()
            Me.GroupBox1.ResumeLayout(False)
            Me.gpbTicket.ResumeLayout(False)
            Me.gpbTicket.PerformLayout()
            Me.gpbCustomer.ResumeLayout(False)
            Me.gpbCustomer.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

#End Region
        Public Event Desechar(ByVal TagID As Integer)
        Dim dsPayments As DataSet
        Dim dsLoadPayments As DataSet
        Dim dsPaymentMethods As DataSet
        Const PATMENTCARDSTABLE As Integer = 0
        Const PATMENTMETHODTABLE As Integer = 1
        Dim objCustomer As Customer.clsCustomer
        Private fileDetailId As Integer
        Private ItemValue As Decimal
        Private intCustomerID As Integer

        Private Sub dtgItems_DoubleClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dtgItems.DoubleClick

            Dim oFileDetailPayments As New Billing.clsFileDetail
            dsLoadPayments = New DataSet

            If dtgItems.VisibleRowCount > 0 Then
                ItemValue = CDec(dtgItems.Item(dtgItems.CurrentCell.RowNumber, 3))
                fileDetailId = dtgItems.Item(dtgItems.CurrentCell.RowNumber, 4)
                oFileDetailPayments.Id = fileDetailId
                oFileDetailPayments.UdlFileName = gstrBackOfficeUDLName
                'LoadPayments(oFileDetailPayments.LoadPayments())
                dsLoadPayments = oFileDetailPayments.LoadPayments()
                LoadPayments(dsLoadPayments)
                'dsLoadPayments = Nothing

                Dim workRow() As DataRow

                ' ESTE ES EL REAL
                workRow = dsPayments.Tables(0).Select("Propia= 1")
                If workRow.GetLength(0) > 0 Then

                    MessageBox.Show("No es posible modificar la forma de pago tarjeta de crédito agencia",
                       "Pagos", MessageBoxButtons.OK, MessageBoxIcon.Error)

                    Me.grdPayment.ReadOnly = True
                    cmdAddPayment.Enabled = False
                    cmdOk.Enabled = False

                Else

                    Me.grdPayment.ReadOnly = False
                    cmdAddPayment.Enabled = True
                    cmdOk.Enabled = True

                End If





            End If

        End Sub
        Private Function LoadPayments(ByVal ds As DataSet)
            'Adiciono pagos al ds para que estado de los registros que de como adicionado
            Dim dr As DataRow
            Dim drNew As DataRow
            dsPayments = New DataSet
            dsPayments.Tables.Clear()
            dsPayments.Tables.Add(ds.Tables(0).Clone)
            For Each dr In ds.Tables(0).Rows
                drNew = dsPayments.Tables(0).NewRow
                drNew.Item(0) = dr.Item(0)
                drNew.Item(1) = dr.Item(1)
                drNew.Item(2) = dr.Item(2)
                drNew.Item(3) = dr.Item(3)
                drNew.Item(4) = dr.Item(4)
                drNew.Item(5) = dr.Item(5)
                drNew.Item(6) = dr.Item(6)
                drNew.Item(7) = dr.Item(7)
                drNew.Item(8) = dr.Item(8)
                dsPayments.Tables(0).Rows.Add(drNew)
            Next

            PopulatePayments()

        End Function

        Private Function PopulatePayments()
            With grdPayment.TableStyles(0)
                .MappingName = dsPayments.Tables(0).TableName
                .GridColumnStyles(0).MappingName = "NAME"
                .GridColumnStyles(1).MappingName = "Value"
                .GridColumnStyles(2).MappingName = "VoucherNumber"
                .GridColumnStyles(3).MappingName = "Propia"
            End With
            grdPayment.DataSource = dsPayments.Tables(0)

        End Function

        Private Function LoadPaymentCharacteristics()
            Dim oTravelFile = New Billing.clsFile

            oTravelFile.UdlFileName = gstrBackOfficeUDLName
            If Me.OptCustomer.Checked = True Then
                oTravelFile.CustomerID = txtIdentification.Tag
            ElseIf Me.OptTicket.Checked = True Then
                oTravelFile.CustomerID = intCustomerID
            End If

            dsPaymentMethods = oTravelFile.LoadPaymentCharacteristics()
            LoadCboPaymentMethods()
        End Function

        Private Sub LoadCboPaymentMethods()
            RemoveHandler cboPaymentMethod.SelectedIndexChanged, AddressOf cboPaymentMethod_SelectedIndexChanged
            cboPaymentMethod.DataSource = dsPaymentMethods.Tables(PATMENTMETHODTABLE)
            cboPaymentMethod.DisplayMember = "Name"
            cboPaymentMethod.ValueMember = "Id"
            AddHandler cboPaymentMethod.SelectedIndexChanged, AddressOf cboPaymentMethod_SelectedIndexChanged

            cboCards.DataSource = dsPaymentMethods.Tables(PATMENTCARDSTABLE)
            cboCards.DisplayMember = "Number"
            cboCards.ValueMember = "ID"

        End Sub

        Private Sub ShowCustomerSearchForm()
            Dim ofrmSearch As New frmCustomerSearch
            Dim bLoadReasonCode As Boolean
            Dim bLoadCCenter As Boolean
            Dim bLoadEmployeeId As Boolean
            Const CUSTOMER As Integer = 1

            ofrmSearch.ThirdPartyTypeID = CUSTOMER
            ofrmSearch.ShowDialog()
            If ofrmSearch.OK Then
                objCustomer = ofrmSearch.Customer
                PopulateCustomer()
            End If
            ofrmSearch = Nothing
        End Sub

        Private Sub PopulateCustomer()

            txtIdentification.Tag = objCustomer.ThirdParty.ID
            txtCustomer.Text = IIf(objCustomer.ThirdParty.DocumentTypeID <> 4, objCustomer.ThirdParty.FirstName & " " & objCustomer.ThirdParty.LastName, objCustomer.ThirdParty.FirstName)
            txtIdentification.Text = objCustomer.ThirdParty.DocumentNumber
            txtIdentification.Tag = objCustomer.ID
            ItemValue = 0
            fileDetailId = 0
            dtgItems.DataSource = Nothing
            dsPayments = Nothing
            LoadPaymentCharacteristics()
        End Sub

        Private Sub cmdOk_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdOk.Click

            If txtIdentification.Tag = 0 And Me.OptCustomer.Checked = True Then
                MessageBox.Show("Debe seleccionar un Cliente", "Cliente", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            ElseIf intCustomerID = 0 And Me.OptTicket.Checked = True Then
                MessageBox.Show("Debe digitar un numero de tickete que Exista", "Tickete", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Else
                If Not IsNothing(dsPayments) Then
                    If dsPayments.Tables.Count > 0 Then
                        If dsPayments.Tables(0).Rows.Count > 0 Then
                            Dim oNewPayments As New Billing.clsFileDetail
                            oNewPayments.UdlFileName = gstrBackOfficeUDLName
                            If oNewPayments.UpdatePayments(dsPayments, fileDetailId, gstrUsuario) Then
                                MessageBox.Show("Forma de Pago actualizada" & vbNewLine & "Nueva forma de pago solo aplica para reportes", "Forma de pago", MessageBoxButtons.OK, MessageBoxIcon.Information)
                                'Me.Finalize()
                                RaiseEvent Desechar(Me.tagID)
                                Me.Dispose()
                            Else
                                MessageBox.Show("Imposible actualizar formas de pago", "Cliente", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                            End If
                        Else
                            MessageBox.Show("No se encontraron pagos para actualizar", "Cliente", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        End If
                    Else
                        MessageBox.Show("No se encontraron pagos para actualizar", "Cliente", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    End If
                Else
                    MessageBox.Show("No se encontraron pagos para actualizar", "Cliente", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
            End If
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

            If grdPayment.VisibleRowCount > 0 Then

                For Each dr In dsPayments.Tables(0).Rows
                    TotalPayments += dr.Item("Value")
                Next

                TotalPayments = TotalPayments + CDec(txtPaymentValue.Text)


                If ItemValue < TotalPayments Then
                    MessageBox.Show("Valor de total de pago supera el total del producto", "Pagos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If

                dr = dsPayments.Tables(0).NewRow
                If dsPayments.Tables(0).Rows.Count > 0 Then
                    dr.Item("Id") = dsPayments.Tables(0).Rows(dsPayments.Tables(0).Rows.Count - 1).Item("Id") + 1
                Else
                    dr.Item("Id") = 1
                End If


                dr.Item("PaymentMethodId") = cboPaymentMethod.SelectedValue
                dr.Item("Name") = cboPaymentMethod.Text

                dr.Item("FileDetailId") = fileDetailId
                dr.Item("Value") = CDec(txtPaymentValue.Text)
                dr.Item("VoucherNumber") = Voucher
                dr.Item("AUTHORIZATION") = Trim(txtAuthorization.Text)
                If CardId <> 0 Then dr.Item("PaymentCardId") = CardId
                dsPayments.Tables(0).Rows.Add(dr)
                txtPaymentValue.Text = ""
                txtVoucher.Text = ""
                PopulatePayments()
            Else : MessageBox.Show("Por favor haga doble click sobre el registro que desea modificar", "Pagos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If

        End Sub

        Private Sub cboPaymentMethod_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboPaymentMethod.SelectedIndexChanged
            Const CREDITCARD As Integer = 1
            If cboPaymentMethod.SelectedValue = CREDITCARD Then
                If dsPaymentMethods.Tables(PATMENTMETHODTABLE).Rows.Count = 0 Then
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
        End Sub

        Private Sub frmChangePayment_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            gTlbDeActivatedEdition()
            gTlbDeActivateNavigation()
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
            gTlbSaveToolBarState(Me.Name)
        End Sub

        'Private Sub frmChangePayment_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        '    gTlbRestoreToolBarState(Me.Name)
        'End Sub
        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                Case 1 'Anterior
                Case 2 'Siguiente
                Case 3 'Ultimo
                Case 4 ' Buscar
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

        Private Sub txtPaymentValue_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtPaymentValue.LostFocus
            txtPaymentValue.Text = Format(Val(txtPaymentValue.Text), "###,###,###.00") 'Modificacion rfa
        End Sub

        Private Sub cmdNewCCard_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdNewCCard.Click
            Dim ofrmCCard As New frmNewCustomerCCard
            Dim dr As DataRow

            ofrmCCard.txtowner.Text = txtCustomer.Text
            ofrmCCard.CustomerID = txtIdentification.Tag
            ofrmCCard.ShowDialog()
            If Not ofrmCCard.bCancel Then

                dr = dsPaymentMethods.Tables(PATMENTCARDSTABLE).NewRow()
                dr("Id") = ofrmCCard.CCardId
                dr("Number") = ofrmCCard.txtCCardNumber.Text
                dr("Name") = ofrmCCard.CardClass
                dsPaymentMethods.Tables(PATMENTCARDSTABLE).Rows.Add(dr)
                cboCards.Refresh()
                cboCards.SelectedValue = ofrmCCard.CCardId
            End If

        End Sub

        Private Sub btnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancelar.Click
            Me.Finalize()
        End Sub

        Private Sub cmdCustomerSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdCustomerSearch.Click
            ShowCustomerSearchForm()
        End Sub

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

        Private Sub cmdLoadSoldItems_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmdLoadSoldItems.Click
            Dim oCustomer As New Customer.clsCustomer
            Dim dsSoldItem As DataSet

            oCustomer.UdlFileName = gstrBackOfficeUDLName
            intCustomerID = 0

            If Me.OptCustomer.Checked = True Then
                oCustomer.ID = txtIdentification.Tag
                dsSoldItem = oCustomer.ListSoldItems(dtpInitialDate.Value.ToShortDateString, DateAdd(DateInterval.Day, 1, CDate(dtpFinaldate.Value.ToShortDateString)))
            End If

            If Me.OptTicket.Checked = True Then

                oCustomer.Serie = Trim(TxtSerie.Text)
                oCustomer.Numero = Trim(TxtNumero.Text)

                If Len(Trim(TxtSerie.Text)) = 0 And Len(Trim(TxtNumero.Text)) = 0 Then
                    MessageBox.Show("Debe digitar serie y numero de tiquete", "Busqueda", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If

                dsSoldItem = oCustomer.ListSoldItemsByTicket

                If dsSoldItem.Tables(0).Rows.Count > 0 Then
                    dsPayments = Nothing
                    intCustomerID = dsSoldItem.Tables(0).Rows(0).Item(6)
                    LoadPaymentCharacteristics()
                End If

            End If

            If Not IsNothing(dsSoldItem) Then

                With dtgItems.TableStyles(0)
                    .MappingName = dsSoldItem.Tables(0).TableName
                    .GridColumnStyles(0).MappingName = "Description"
                    .GridColumnStyles(1).MappingName = "AmadeusValidationValue"
                    .GridColumnStyles(2).MappingName = "Pax"
                    .GridColumnStyles(3).MappingName = "FareWithTaxes"
                    .GridColumnStyles(4).MappingName = "id"
                End With
                dtgItems.DataSource = dsSoldItem.Tables(0)
            End If
        End Sub

        Private Sub OptTicket_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OptTicket.CheckedChanged
            If Me.OptTicket.Checked = True Then
                gpbCustomer.Enabled = False
            ElseIf Me.OptTicket.Checked = False Then
                gpbCustomer.Enabled = True
            End If
        End Sub

        Private Sub OptCustomer_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OptCustomer.CheckedChanged
            If Me.OptCustomer.Checked = True Then
                gpbTicket.Enabled = False
            ElseIf Me.OptCustomer.Checked = False Then
                gpbTicket.Enabled = True
            End If
        End Sub

        Private Sub TxtSerie_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TxtSerie.TextChanged
            If Len(TxtSerie.Text) = 4 Then TxtNumero.Focus()
        End Sub

        'Protected Overrides Function ProcessCmdKey(ByRef msg As Message, ByVal keyData As Keys) As Boolean

        '    ' Control activo
        '    Dim ctrl As Control = Me.ActiveControl

        '    'se pregunta de esta manera dado que algunas veces el ActiveControl devuelve Datagrid o DatagridTextBox
        '    If (ctrl.Name = "grdPayment") Or (ctrl.Parent.Name = "grdPayment") Then
        '        Dim key As Keys = keyData
        '        'Si es Delete se deschequea Tarjeta Debito

        '        If (key = 46 And Me.grdPayment.Item(Me.grdPayment.CurrentCell.RowNumber, 3) > 0) Then

        '            MessageBox.Show("No es posible modificar la forma de pago tarjeta de crédito agencia",
        '                "Pagos", MessageBoxButtons.OK, MessageBoxIcon.Error)
        '            Return False
        '        Else
        '            Return MyBase.ProcessCmdKey(msg, keyData)
        '        End If
        '    Else
        '        Return MyBase.ProcessCmdKey(msg, keyData)
        '    End If

        'End Function

        Private Sub cmdEliminar_Click(sender As Object, e As EventArgs) Handles cmdEliminar.Click

            If Me.grdPayment.VisibleRowCount > 0 Then

                Dim mintDelID As New Integer
                mintDelID = Me.grdPayment.CurrentCell.RowNumber

                If dsPayments.Tables(0).Rows(mintDelID).Item("Propia") > 0 Then

                    MessageBox.Show("No es posible modificar la forma de pago tarjeta de crédito agencia",
                        "Pagos", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Else

                    dsPayments.Tables(0).Rows.RemoveAt(mintDelID)

                End If

            End If
        End Sub


    End Class
End Namespace

