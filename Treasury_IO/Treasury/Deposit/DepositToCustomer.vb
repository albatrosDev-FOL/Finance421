Imports CrystalDecisions.CrystalReports.Engine
Imports System
Imports DB_Component_V2
Imports System.Drawing.Printing
Imports CrystalDecisions.Shared
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.IO

Namespace Treasury_IO
    Public Class frmDepositToCustomer
        'Inherits IntegraMenuUserC.IntegraForm
        Inherits IntegraMenuUserC.ucIntegraBase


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
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents lblCustomer As IntegraMenuUserC.uscLabel
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn4 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn5 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents cmdSearchCustomer As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents lblValue As IntegraMenuUserC.uscLabel
        Friend WithEvents txtValue As System.Windows.Forms.TextBox
        Friend WithEvents lblAccountNumber As IntegraMenuUserC.uscLabel
        Friend WithEvents grdGrilla As System.Windows.Forms.DataGrid
        Friend WithEvents DataGridTextBoxColumn6 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents tabListDetail As System.Windows.Forms.TabControl
        Friend WithEvents DataGridTextBoxColumn7 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn8 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn9 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents Deposits As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents btnApplyDeposit As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents TabDetail As System.Windows.Forms.TabPage
        Friend WithEvents TabApply As System.Windows.Forms.TabPage
        Friend WithEvents grbDetail As System.Windows.Forms.GroupBox
        Friend WithEvents dtGridInvoice As System.Windows.Forms.DataGrid
        Friend WithEvents btnBills As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents Label3 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtTotalBills As System.Windows.Forms.TextBox
        Friend WithEvents grbDepositDetail As System.Windows.Forms.GroupBox
        Friend WithEvents txtCustomerN As System.Windows.Forms.TextBox
        Friend WithEvents lblCustomerN As IntegraMenuUserC.uscLabel
        Friend WithEvents txtNumber As System.Windows.Forms.TextBox
        Friend WithEvents lblNumber As IntegraMenuUserC.uscLabel
        Friend WithEvents txtBalance As System.Windows.Forms.TextBox
        Friend WithEvents lblBalance As IntegraMenuUserC.uscLabel
        Friend WithEvents btnSearchAgain As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn16 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn17 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn18 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn19 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn20 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents txtRCNumber As System.Windows.Forms.TextBox
        Friend WithEvents lblRCNumber As IntegraMenuUserC.uscLabel
        Friend WithEvents btnCancel As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents btnSaveApplication As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents lblTRM As IntegraMenuUserC.uscLabel
        Friend WithEvents txtTRM As System.Windows.Forms.TextBox
        Friend WithEvents DataGridTextBoxColumn21 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn23 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents gbPayments As System.Windows.Forms.GroupBox
        Friend WithEvents btnDelete As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents lblVoucher As IntegraMenuUserC.uscLabel
        Friend WithEvents txtTotalPaymetMethods As System.Windows.Forms.TextBox
        Friend WithEvents lblTotalPaymentAmount As IntegraMenuUserC.uscLabel
        Friend WithEvents cmdAddPayment As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents Label1 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtValueToPay As System.Windows.Forms.TextBox
        Friend WithEvents lblPayment As IntegraMenuUserC.uscLabel
        Friend WithEvents cboPaymentMethodS As System.Windows.Forms.ComboBox
        Friend WithEvents Label2 As IntegraMenuUserC.uscLabel
        Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents txtVoucher As System.Windows.Forms.TextBox
        Friend WithEvents cboCashAccountNumber As System.Windows.Forms.ComboBox
        Friend WithEvents txtCheckNumber As System.Windows.Forms.TextBox
        Friend WithEvents lblCards As IntegraMenuUserC.uscLabel
        Friend WithEvents grdPayment As System.Windows.Forms.DataGrid
        Friend WithEvents StylePay As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn27 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn28 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn29 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn30 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn31 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn32 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn33 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn34 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn35 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn36 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents lblCustomerName As IntegraMenuUserC.uscLabel
        Friend WithEvents Label4 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtObservation As System.Windows.Forms.TextBox
        Friend WithEvents lblRCDate As IntegraMenuUserC.uscLabel
        Friend WithEvents dtmDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents txtIdentification As System.Windows.Forms.TextBox
        Friend WithEvents TabList As System.Windows.Forms.TabPage
        Friend WithEvents cmdPrint As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents Label5 As IntegraMenuUserC.uscLabel
        Friend WithEvents TxtTRMApply As System.Windows.Forms.TextBox
        Friend WithEvents TabView As System.Windows.Forms.TabPage
        Friend WithEvents DsRolOpcion1 As Rol.dsRolOpcion
        Private WithEvents PrintViewer As CrystalDecisions.Windows.Forms.CrystalReportViewer
        Friend WithEvents btnExportar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents imgListToolBar As System.Windows.Forms.ImageList
        Friend WithEvents Button1 As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents DsRolOpcion2 As Rol.dsRolOpcion
        Friend WithEvents Panel5 As System.Windows.Forms.Panel
        Friend WithEvents Panel4 As System.Windows.Forms.Panel
        Friend WithEvents DataGridTextBoxColumn10 As System.Windows.Forms.DataGridTextBoxColumn
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.components = New System.ComponentModel.Container()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmDepositToCustomer))
            Me.tabListDetail = New System.Windows.Forms.TabControl()
            Me.TabList = New System.Windows.Forms.TabPage()
            Me.cmdPrint = New IntegraMenuUserC.uscIntegraBoton()
            Me.btnApplyDeposit = New IntegraMenuUserC.uscIntegraBoton()
            Me.grdGrilla = New System.Windows.Forms.DataGrid()
            Me.Deposits = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn23 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn5 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn6 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn7 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn8 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn9 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn21 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn10 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.TabDetail = New System.Windows.Forms.TabPage()
            Me.GroupBox2 = New System.Windows.Forms.GroupBox()
            Me.lblRCDate = New IntegraMenuUserC.uscLabel()
            Me.dtmDate = New System.Windows.Forms.DateTimePicker()
            Me.lblCustomerName = New IntegraMenuUserC.uscLabel()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.cmdSearchCustomer = New IntegraMenuUserC.uscIntegraBoton()
            Me.txtIdentification = New System.Windows.Forms.TextBox()
            Me.lblCustomer = New IntegraMenuUserC.uscLabel()
            Me.gbPayments = New System.Windows.Forms.GroupBox()
            Me.grdPayment = New System.Windows.Forms.DataGrid()
            Me.StylePay = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn27 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn28 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn29 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn30 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn31 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn32 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn33 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn34 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn35 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn36 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.lblCards = New IntegraMenuUserC.uscLabel()
            Me.btnDelete = New IntegraMenuUserC.uscIntegraBoton()
            Me.txtCheckNumber = New System.Windows.Forms.TextBox()
            Me.lblVoucher = New IntegraMenuUserC.uscLabel()
            Me.txtVoucher = New System.Windows.Forms.TextBox()
            Me.cmdAddPayment = New IntegraMenuUserC.uscIntegraBoton()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.txtValueToPay = New System.Windows.Forms.TextBox()
            Me.lblPayment = New IntegraMenuUserC.uscLabel()
            Me.cboPaymentMethodS = New System.Windows.Forms.ComboBox()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.txtObservation = New System.Windows.Forms.TextBox()
            Me.Label4 = New IntegraMenuUserC.uscLabel()
            Me.cboCashAccountNumber = New System.Windows.Forms.ComboBox()
            Me.lblTRM = New IntegraMenuUserC.uscLabel()
            Me.txtTRM = New System.Windows.Forms.TextBox()
            Me.lblValue = New IntegraMenuUserC.uscLabel()
            Me.txtValue = New System.Windows.Forms.TextBox()
            Me.lblAccountNumber = New IntegraMenuUserC.uscLabel()
            Me.lblTotalPaymentAmount = New IntegraMenuUserC.uscLabel()
            Me.txtTotalPaymetMethods = New System.Windows.Forms.TextBox()
            Me.TabApply = New System.Windows.Forms.TabPage()
            Me.btnSaveApplication = New IntegraMenuUserC.uscIntegraBoton()
            Me.btnCancel = New IntegraMenuUserC.uscIntegraBoton()
            Me.dtGridInvoice = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn16 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn17 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn18 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn19 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn20 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.grbDepositDetail = New System.Windows.Forms.GroupBox()
            Me.txtRCNumber = New System.Windows.Forms.TextBox()
            Me.lblRCNumber = New IntegraMenuUserC.uscLabel()
            Me.txtBalance = New System.Windows.Forms.TextBox()
            Me.lblBalance = New IntegraMenuUserC.uscLabel()
            Me.txtNumber = New System.Windows.Forms.TextBox()
            Me.lblNumber = New IntegraMenuUserC.uscLabel()
            Me.txtCustomerN = New System.Windows.Forms.TextBox()
            Me.lblCustomerN = New IntegraMenuUserC.uscLabel()
            Me.btnSearchAgain = New IntegraMenuUserC.uscIntegraBoton()
            Me.grbDetail = New System.Windows.Forms.GroupBox()
            Me.TxtTRMApply = New System.Windows.Forms.TextBox()
            Me.Label5 = New IntegraMenuUserC.uscLabel()
            Me.btnBills = New IntegraMenuUserC.uscIntegraBoton()
            Me.Label3 = New IntegraMenuUserC.uscLabel()
            Me.txtTotalBills = New System.Windows.Forms.TextBox()
            Me.TabView = New System.Windows.Forms.TabPage()
            Me.Panel4 = New System.Windows.Forms.Panel()
            Me.PrintViewer = New CrystalDecisions.Windows.Forms.CrystalReportViewer()
            Me.Panel5 = New System.Windows.Forms.Panel()
            Me.btnExportar = New IntegraMenuUserC.uscIntegraBoton()
            Me.Button1 = New IntegraMenuUserC.uscIntegraBoton()
            Me.imgListToolBar = New System.Windows.Forms.ImageList(Me.components)
            Me.DsRolOpcion1 = New Rol.dsRolOpcion()
            Me.DsRolOpcion2 = New Rol.dsRolOpcion()
            Me.tabListDetail.SuspendLayout()
            Me.TabList.SuspendLayout()
            CType(Me.grdGrilla, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.TabDetail.SuspendLayout()
            Me.GroupBox2.SuspendLayout()
            Me.gbPayments.SuspendLayout()
            CType(Me.grdPayment, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.GroupBox1.SuspendLayout()
            Me.TabApply.SuspendLayout()
            CType(Me.dtGridInvoice, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.grbDepositDetail.SuspendLayout()
            Me.grbDetail.SuspendLayout()
            Me.TabView.SuspendLayout()
            Me.Panel4.SuspendLayout()
            Me.Panel5.SuspendLayout()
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
            'tabListDetail
            '
            Me.tabListDetail.Controls.Add(Me.TabList)
            Me.tabListDetail.Controls.Add(Me.TabDetail)
            Me.tabListDetail.Controls.Add(Me.TabApply)
            Me.tabListDetail.Controls.Add(Me.TabView)
            Me.tabListDetail.Dock = System.Windows.Forms.DockStyle.Fill
            Me.tabListDetail.Location = New System.Drawing.Point(0, 59)
            Me.tabListDetail.Name = "tabListDetail"
            Me.tabListDetail.SelectedIndex = 0
            Me.tabListDetail.Size = New System.Drawing.Size(977, 540)
            Me.tabListDetail.TabIndex = 0
            '
            'TabList
            '
            Me.TabList.Controls.Add(Me.cmdPrint)
            Me.TabList.Controls.Add(Me.btnApplyDeposit)
            Me.TabList.Controls.Add(Me.grdGrilla)
            Me.TabList.Location = New System.Drawing.Point(4, 22)
            Me.TabList.Name = "TabList"
            Me.TabList.Size = New System.Drawing.Size(969, 514)
            Me.TabList.TabIndex = 0
            Me.TabList.Text = "Lista"
            '
            'cmdPrint
            '
            Me.cmdPrint.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.cmdPrint.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.cmdPrint.Image = CType(resources.GetObject("cmdPrint.Image"), System.Drawing.Image)
            Me.cmdPrint.Location = New System.Drawing.Point(799, 330)
            Me.cmdPrint.Name = "cmdPrint"
            Me.cmdPrint.Size = New System.Drawing.Size(36, 32)
            Me.cmdPrint.TabIndex = 5
            Me.cmdPrint.UseVisualStyleBackColor = False
            '
            'btnApplyDeposit
            '
            Me.btnApplyDeposit.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.btnApplyDeposit.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.btnApplyDeposit.Location = New System.Drawing.Point(841, 330)
            Me.btnApplyDeposit.Name = "btnApplyDeposit"
            Me.btnApplyDeposit.Size = New System.Drawing.Size(120, 32)
            Me.btnApplyDeposit.TabIndex = 2
            Me.btnApplyDeposit.Text = "Aplicar Deposito"
            Me.btnApplyDeposit.UseVisualStyleBackColor = False
            '
            'grdGrilla
            '
            Me.grdGrilla.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.grdGrilla.CaptionText = "Depositos"
            Me.grdGrilla.DataMember = ""
            Me.grdGrilla.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdGrilla.Location = New System.Drawing.Point(8, 7)
            Me.grdGrilla.Name = "grdGrilla"
            Me.grdGrilla.ReadOnly = True
            Me.grdGrilla.Size = New System.Drawing.Size(953, 317)
            Me.grdGrilla.TabIndex = 0
            Me.grdGrilla.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.Deposits})
            '
            'Deposits
            '
            Me.Deposits.DataGrid = Me.grdGrilla
            Me.Deposits.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3, Me.DataGridTextBoxColumn23, Me.DataGridTextBoxColumn4, Me.DataGridTextBoxColumn5, Me.DataGridTextBoxColumn6, Me.DataGridTextBoxColumn7, Me.DataGridTextBoxColumn8, Me.DataGridTextBoxColumn9, Me.DataGridTextBoxColumn21, Me.DataGridTextBoxColumn10})
            Me.Deposits.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn1
            '
            Me.DataGridTextBoxColumn1.Format = ""
            Me.DataGridTextBoxColumn1.FormatInfo = Nothing
            Me.DataGridTextBoxColumn1.HeaderText = "Deposito"
            Me.DataGridTextBoxColumn1.Width = 0
            '
            'DataGridTextBoxColumn2
            '
            Me.DataGridTextBoxColumn2.Format = ""
            Me.DataGridTextBoxColumn2.FormatInfo = Nothing
            Me.DataGridTextBoxColumn2.HeaderText = "Fecha "
            Me.DataGridTextBoxColumn2.Width = 65
            '
            'DataGridTextBoxColumn3
            '
            Me.DataGridTextBoxColumn3.Format = ""
            Me.DataGridTextBoxColumn3.FormatInfo = Nothing
            Me.DataGridTextBoxColumn3.Width = 0
            '
            'DataGridTextBoxColumn23
            '
            Me.DataGridTextBoxColumn23.Format = ""
            Me.DataGridTextBoxColumn23.FormatInfo = Nothing
            Me.DataGridTextBoxColumn23.HeaderText = "Nombre"
            Me.DataGridTextBoxColumn23.Width = 120
            '
            'DataGridTextBoxColumn4
            '
            Me.DataGridTextBoxColumn4.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn4.Format = "###,###,###,###.00"
            Me.DataGridTextBoxColumn4.FormatInfo = Nothing
            Me.DataGridTextBoxColumn4.HeaderText = "Deposito "
            Me.DataGridTextBoxColumn4.Width = 120
            '
            'DataGridTextBoxColumn5
            '
            Me.DataGridTextBoxColumn5.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn5.Format = "###,###,###,###.00"
            Me.DataGridTextBoxColumn5.FormatInfo = Nothing
            Me.DataGridTextBoxColumn5.HeaderText = "Saldo "
            Me.DataGridTextBoxColumn5.Width = 120
            '
            'DataGridTextBoxColumn6
            '
            Me.DataGridTextBoxColumn6.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn6.Format = ""
            Me.DataGridTextBoxColumn6.FormatInfo = Nothing
            Me.DataGridTextBoxColumn6.Width = 0
            '
            'DataGridTextBoxColumn7
            '
            Me.DataGridTextBoxColumn7.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn7.Format = ""
            Me.DataGridTextBoxColumn7.FormatInfo = Nothing
            Me.DataGridTextBoxColumn7.HeaderText = "Moneda "
            Me.DataGridTextBoxColumn7.Width = 50
            '
            'DataGridTextBoxColumn8
            '
            Me.DataGridTextBoxColumn8.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn8.Format = ""
            Me.DataGridTextBoxColumn8.FormatInfo = Nothing
            Me.DataGridTextBoxColumn8.HeaderText = "Recibo"
            Me.DataGridTextBoxColumn8.Width = 75
            '
            'DataGridTextBoxColumn9
            '
            Me.DataGridTextBoxColumn9.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn9.Format = ""
            Me.DataGridTextBoxColumn9.FormatInfo = Nothing
            Me.DataGridTextBoxColumn9.Width = 0
            '
            'DataGridTextBoxColumn21
            '
            Me.DataGridTextBoxColumn21.Format = ""
            Me.DataGridTextBoxColumn21.FormatInfo = Nothing
            Me.DataGridTextBoxColumn21.HeaderText = "Stado"
            Me.DataGridTextBoxColumn21.Width = 75
            '
            'DataGridTextBoxColumn10
            '
            Me.DataGridTextBoxColumn10.Format = ""
            Me.DataGridTextBoxColumn10.FormatInfo = Nothing
            Me.DataGridTextBoxColumn10.HeaderText = "TRM"
            Me.DataGridTextBoxColumn10.Width = 75
            '
            'TabDetail
            '
            Me.TabDetail.Controls.Add(Me.GroupBox2)
            Me.TabDetail.Controls.Add(Me.gbPayments)
            Me.TabDetail.Controls.Add(Me.GroupBox1)
            Me.TabDetail.Controls.Add(Me.lblTotalPaymentAmount)
            Me.TabDetail.Controls.Add(Me.txtTotalPaymetMethods)
            Me.TabDetail.Location = New System.Drawing.Point(4, 22)
            Me.TabDetail.Name = "TabDetail"
            Me.TabDetail.Size = New System.Drawing.Size(969, 536)
            Me.TabDetail.TabIndex = 1
            Me.TabDetail.Text = "Deposito"
            '
            'GroupBox2
            '
            Me.GroupBox2.Controls.Add(Me.lblRCDate)
            Me.GroupBox2.Controls.Add(Me.dtmDate)
            Me.GroupBox2.Controls.Add(Me.lblCustomerName)
            Me.GroupBox2.Controls.Add(Me.Label2)
            Me.GroupBox2.Controls.Add(Me.cmdSearchCustomer)
            Me.GroupBox2.Controls.Add(Me.txtIdentification)
            Me.GroupBox2.Controls.Add(Me.lblCustomer)
            Me.GroupBox2.Location = New System.Drawing.Point(3, 1)
            Me.GroupBox2.Name = "GroupBox2"
            Me.GroupBox2.Size = New System.Drawing.Size(735, 68)
            Me.GroupBox2.TabIndex = 0
            Me.GroupBox2.TabStop = False
            '
            'lblRCDate
            '
            Me.lblRCDate.AutoSize = True
            Me.lblRCDate.Location = New System.Drawing.Point(325, 18)
            Me.lblRCDate.Name = "lblRCDate"
            Me.lblRCDate.Size = New System.Drawing.Size(40, 13)
            Me.lblRCDate.TabIndex = 5000003
            Me.lblRCDate.Text = "Fecha:"
            '
            'dtmDate
            '
            Me.dtmDate.Location = New System.Drawing.Point(373, 16)
            Me.dtmDate.Name = "dtmDate"
            Me.dtmDate.Size = New System.Drawing.Size(212, 20)
            Me.dtmDate.TabIndex = 5000002
            '
            'lblCustomerName
            '
            Me.lblCustomerName.AutoSize = True
            Me.lblCustomerName.Location = New System.Drawing.Point(64, 40)
            Me.lblCustomerName.Name = "lblCustomerName"
            Me.lblCustomerName.Size = New System.Drawing.Size(0, 13)
            Me.lblCustomerName.TabIndex = 5000001
            '
            'Label2
            '
            Me.Label2.Anchor = System.Windows.Forms.AnchorStyles.Left
            Me.Label2.AutoSize = True
            Me.Label2.Location = New System.Drawing.Point(15, 40)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(47, 13)
            Me.Label2.TabIndex = 5000000
            Me.Label2.Text = "Nombre:"
            '
            'cmdSearchCustomer
            '
            Me.cmdSearchCustomer.Anchor = System.Windows.Forms.AnchorStyles.Left
            Me.cmdSearchCustomer.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.cmdSearchCustomer.Location = New System.Drawing.Point(270, 14)
            Me.cmdSearchCustomer.Name = "cmdSearchCustomer"
            Me.cmdSearchCustomer.Size = New System.Drawing.Size(24, 22)
            Me.cmdSearchCustomer.TabIndex = 2
            Me.cmdSearchCustomer.Text = "..."
            Me.cmdSearchCustomer.UseVisualStyleBackColor = False
            '
            'txtIdentification
            '
            Me.txtIdentification.Anchor = System.Windows.Forms.AnchorStyles.Left
            Me.txtIdentification.Location = New System.Drawing.Point(64, 16)
            Me.txtIdentification.Name = "txtIdentification"
            Me.txtIdentification.Size = New System.Drawing.Size(200, 20)
            Me.txtIdentification.TabIndex = 1
            '
            'lblCustomer
            '
            Me.lblCustomer.Anchor = System.Windows.Forms.AnchorStyles.Left
            Me.lblCustomer.AutoSize = True
            Me.lblCustomer.Location = New System.Drawing.Point(15, 18)
            Me.lblCustomer.Name = "lblCustomer"
            Me.lblCustomer.Size = New System.Drawing.Size(42, 13)
            Me.lblCustomer.TabIndex = 0
            Me.lblCustomer.Text = "Cliente:"
            '
            'gbPayments
            '
            Me.gbPayments.Controls.Add(Me.grdPayment)
            Me.gbPayments.Controls.Add(Me.lblCards)
            Me.gbPayments.Controls.Add(Me.btnDelete)
            Me.gbPayments.Controls.Add(Me.txtCheckNumber)
            Me.gbPayments.Controls.Add(Me.lblVoucher)
            Me.gbPayments.Controls.Add(Me.txtVoucher)
            Me.gbPayments.Controls.Add(Me.cmdAddPayment)
            Me.gbPayments.Controls.Add(Me.Label1)
            Me.gbPayments.Controls.Add(Me.txtValueToPay)
            Me.gbPayments.Controls.Add(Me.lblPayment)
            Me.gbPayments.Controls.Add(Me.cboPaymentMethodS)
            Me.gbPayments.Location = New System.Drawing.Point(3, 142)
            Me.gbPayments.Name = "gbPayments"
            Me.gbPayments.Size = New System.Drawing.Size(735, 185)
            Me.gbPayments.TabIndex = 17
            Me.gbPayments.TabStop = False
            '
            'grdPayment
            '
            Me.grdPayment.DataMember = ""
            Me.grdPayment.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdPayment.Location = New System.Drawing.Point(329, 16)
            Me.grdPayment.Name = "grdPayment"
            Me.grdPayment.ReadOnly = True
            Me.grdPayment.Size = New System.Drawing.Size(382, 163)
            Me.grdPayment.TabIndex = 1000015
            Me.grdPayment.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.StylePay})
            '
            'StylePay
            '
            Me.StylePay.AllowSorting = False
            Me.StylePay.DataGrid = Me.grdPayment
            Me.StylePay.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn27, Me.DataGridTextBoxColumn28, Me.DataGridTextBoxColumn29, Me.DataGridTextBoxColumn30, Me.DataGridTextBoxColumn31, Me.DataGridTextBoxColumn32, Me.DataGridTextBoxColumn33, Me.DataGridTextBoxColumn34, Me.DataGridTextBoxColumn35, Me.DataGridTextBoxColumn36})
            Me.StylePay.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn27
            '
            Me.DataGridTextBoxColumn27.Format = ""
            Me.DataGridTextBoxColumn27.FormatInfo = Nothing
            Me.DataGridTextBoxColumn27.HeaderText = "PaymentMethodID"
            Me.DataGridTextBoxColumn27.Width = 0
            '
            'DataGridTextBoxColumn28
            '
            Me.DataGridTextBoxColumn28.Format = ""
            Me.DataGridTextBoxColumn28.FormatInfo = Nothing
            Me.DataGridTextBoxColumn28.HeaderText = "DocumentNumber"
            Me.DataGridTextBoxColumn28.Width = 0
            '
            'DataGridTextBoxColumn29
            '
            Me.DataGridTextBoxColumn29.Format = ""
            Me.DataGridTextBoxColumn29.FormatInfo = Nothing
            Me.DataGridTextBoxColumn29.HeaderText = "AccountingDocumentID"
            Me.DataGridTextBoxColumn29.Width = 0
            '
            'DataGridTextBoxColumn30
            '
            Me.DataGridTextBoxColumn30.Format = ""
            Me.DataGridTextBoxColumn30.FormatInfo = Nothing
            Me.DataGridTextBoxColumn30.HeaderText = "AgencyBranchID"
            Me.DataGridTextBoxColumn30.Width = 0
            '
            'DataGridTextBoxColumn31
            '
            Me.DataGridTextBoxColumn31.Format = ""
            Me.DataGridTextBoxColumn31.FormatInfo = Nothing
            Me.DataGridTextBoxColumn31.HeaderText = "Detail"
            Me.DataGridTextBoxColumn31.Width = 0
            '
            'DataGridTextBoxColumn32
            '
            Me.DataGridTextBoxColumn32.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn32.Format = "###,###,###,###.00"
            Me.DataGridTextBoxColumn32.FormatInfo = Nothing
            Me.DataGridTextBoxColumn32.HeaderText = "Valor"
            Me.DataGridTextBoxColumn32.Width = 75
            '
            'DataGridTextBoxColumn33
            '
            Me.DataGridTextBoxColumn33.Format = ""
            Me.DataGridTextBoxColumn33.FormatInfo = Nothing
            Me.DataGridTextBoxColumn33.HeaderText = "CustomerCardsID"
            Me.DataGridTextBoxColumn33.Width = 0
            '
            'DataGridTextBoxColumn34
            '
            Me.DataGridTextBoxColumn34.Format = ""
            Me.DataGridTextBoxColumn34.FormatInfo = Nothing
            Me.DataGridTextBoxColumn34.HeaderText = "Code"
            Me.DataGridTextBoxColumn34.Width = 0
            '
            'DataGridTextBoxColumn35
            '
            Me.DataGridTextBoxColumn35.Format = ""
            Me.DataGridTextBoxColumn35.FormatInfo = Nothing
            Me.DataGridTextBoxColumn35.HeaderText = "Tipo de Pago"
            Me.DataGridTextBoxColumn35.Width = 80
            '
            'DataGridTextBoxColumn36
            '
            Me.DataGridTextBoxColumn36.Format = ""
            Me.DataGridTextBoxColumn36.FormatInfo = Nothing
            Me.DataGridTextBoxColumn36.HeaderText = "Documento"
            Me.DataGridTextBoxColumn36.Width = 80
            '
            'lblCards
            '
            Me.lblCards.Anchor = System.Windows.Forms.AnchorStyles.Left
            Me.lblCards.AutoSize = True
            Me.lblCards.Location = New System.Drawing.Point(15, 77)
            Me.lblCards.Name = "lblCards"
            Me.lblCards.Size = New System.Drawing.Size(44, 13)
            Me.lblCards.TabIndex = 1000014
            Me.lblCards.Text = "Cheque"
            '
            'btnDelete
            '
            Me.btnDelete.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.btnDelete.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.btnDelete.Location = New System.Drawing.Point(18, 146)
            Me.btnDelete.Name = "btnDelete"
            Me.btnDelete.Size = New System.Drawing.Size(75, 21)
            Me.btnDelete.TabIndex = 11
            Me.btnDelete.TabStop = False
            Me.btnDelete.Text = "Quitar"
            Me.btnDelete.UseVisualStyleBackColor = False
            '
            'txtCheckNumber
            '
            Me.txtCheckNumber.Location = New System.Drawing.Point(18, 94)
            Me.txtCheckNumber.MaxLength = 16
            Me.txtCheckNumber.Name = "txtCheckNumber"
            Me.txtCheckNumber.Size = New System.Drawing.Size(176, 20)
            Me.txtCheckNumber.TabIndex = 100010
            Me.txtCheckNumber.TabStop = False
            '
            'lblVoucher
            '
            Me.lblVoucher.AutoSize = True
            Me.lblVoucher.Location = New System.Drawing.Point(209, 77)
            Me.lblVoucher.Name = "lblVoucher"
            Me.lblVoucher.Size = New System.Drawing.Size(47, 13)
            Me.lblVoucher.TabIndex = 6666666
            Me.lblVoucher.Text = "Voucher"
            '
            'txtVoucher
            '
            Me.txtVoucher.Location = New System.Drawing.Point(211, 94)
            Me.txtVoucher.Name = "txtVoucher"
            Me.txtVoucher.Size = New System.Drawing.Size(101, 20)
            Me.txtVoucher.TabIndex = 12
            Me.txtVoucher.TabStop = False
            '
            'cmdAddPayment
            '
            Me.cmdAddPayment.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.cmdAddPayment.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.cmdAddPayment.Location = New System.Drawing.Point(18, 120)
            Me.cmdAddPayment.Name = "cmdAddPayment"
            Me.cmdAddPayment.Size = New System.Drawing.Size(75, 21)
            Me.cmdAddPayment.TabIndex = 10
            Me.cmdAddPayment.TabStop = False
            Me.cmdAddPayment.Text = "Agregar "
            Me.cmdAddPayment.UseVisualStyleBackColor = False
            '
            'Label1
            '
            Me.Label1.AutoSize = True
            Me.Label1.Location = New System.Drawing.Point(209, 25)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(31, 13)
            Me.Label1.TabIndex = 8888888
            Me.Label1.Text = "Valor"
            '
            'txtValueToPay
            '
            Me.txtValueToPay.Location = New System.Drawing.Point(212, 42)
            Me.txtValueToPay.Name = "txtValueToPay"
            Me.txtValueToPay.Size = New System.Drawing.Size(100, 20)
            Me.txtValueToPay.TabIndex = 9
            Me.txtValueToPay.TabStop = False
            Me.txtValueToPay.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'lblPayment
            '
            Me.lblPayment.Anchor = System.Windows.Forms.AnchorStyles.Left
            Me.lblPayment.AutoSize = True
            Me.lblPayment.Location = New System.Drawing.Point(15, 25)
            Me.lblPayment.Name = "lblPayment"
            Me.lblPayment.Size = New System.Drawing.Size(79, 13)
            Me.lblPayment.TabIndex = 99999999
            Me.lblPayment.Text = "Forma de Pago"
            '
            'cboPaymentMethodS
            '
            Me.cboPaymentMethodS.Anchor = System.Windows.Forms.AnchorStyles.Left
            Me.cboPaymentMethodS.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboPaymentMethodS.Location = New System.Drawing.Point(18, 42)
            Me.cboPaymentMethodS.Name = "cboPaymentMethodS"
            Me.cboPaymentMethodS.Size = New System.Drawing.Size(178, 21)
            Me.cboPaymentMethodS.TabIndex = 8
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.txtObservation)
            Me.GroupBox1.Controls.Add(Me.Label4)
            Me.GroupBox1.Controls.Add(Me.cboCashAccountNumber)
            Me.GroupBox1.Controls.Add(Me.lblTRM)
            Me.GroupBox1.Controls.Add(Me.txtTRM)
            Me.GroupBox1.Controls.Add(Me.lblValue)
            Me.GroupBox1.Controls.Add(Me.txtValue)
            Me.GroupBox1.Controls.Add(Me.lblAccountNumber)
            Me.GroupBox1.Location = New System.Drawing.Point(3, 68)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(735, 73)
            Me.GroupBox1.TabIndex = 3
            Me.GroupBox1.TabStop = False
            '
            'txtObservation
            '
            Me.txtObservation.Location = New System.Drawing.Point(91, 43)
            Me.txtObservation.Name = "txtObservation"
            Me.txtObservation.Size = New System.Drawing.Size(294, 20)
            Me.txtObservation.TabIndex = 6
            '
            'Label4
            '
            Me.Label4.AutoSize = True
            Me.Label4.Location = New System.Drawing.Point(15, 46)
            Me.Label4.Name = "Label4"
            Me.Label4.Size = New System.Drawing.Size(70, 13)
            Me.Label4.TabIndex = 26
            Me.Label4.Text = "Observación:"
            '
            'cboCashAccountNumber
            '
            Me.cboCashAccountNumber.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboCashAccountNumber.Location = New System.Drawing.Point(92, 16)
            Me.cboCashAccountNumber.Name = "cboCashAccountNumber"
            Me.cboCashAccountNumber.Size = New System.Drawing.Size(293, 21)
            Me.cboCashAccountNumber.TabIndex = 4
            Me.cboCashAccountNumber.TabStop = False
            '
            'lblTRM
            '
            Me.lblTRM.Anchor = System.Windows.Forms.AnchorStyles.Left
            Me.lblTRM.AutoSize = True
            Me.lblTRM.Location = New System.Drawing.Point(394, 23)
            Me.lblTRM.Name = "lblTRM"
            Me.lblTRM.Size = New System.Drawing.Size(34, 13)
            Me.lblTRM.TabIndex = 25
            Me.lblTRM.Text = "TRM:"
            '
            'txtTRM
            '
            Me.txtTRM.Anchor = System.Windows.Forms.AnchorStyles.Left
            Me.txtTRM.Location = New System.Drawing.Point(441, 16)
            Me.txtTRM.MaxLength = 12
            Me.txtTRM.Name = "txtTRM"
            Me.txtTRM.Size = New System.Drawing.Size(145, 20)
            Me.txtTRM.TabIndex = 5
            Me.txtTRM.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'lblValue
            '
            Me.lblValue.Anchor = System.Windows.Forms.AnchorStyles.Left
            Me.lblValue.AutoSize = True
            Me.lblValue.Location = New System.Drawing.Point(392, 51)
            Me.lblValue.Name = "lblValue"
            Me.lblValue.Size = New System.Drawing.Size(34, 13)
            Me.lblValue.TabIndex = 23
            Me.lblValue.Text = "Valor:"
            '
            'txtValue
            '
            Me.txtValue.Anchor = System.Windows.Forms.AnchorStyles.Left
            Me.txtValue.Location = New System.Drawing.Point(441, 43)
            Me.txtValue.MaxLength = 12
            Me.txtValue.Name = "txtValue"
            Me.txtValue.Size = New System.Drawing.Size(144, 20)
            Me.txtValue.TabIndex = 7
            Me.txtValue.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'lblAccountNumber
            '
            Me.lblAccountNumber.Anchor = System.Windows.Forms.AnchorStyles.Left
            Me.lblAccountNumber.AutoSize = True
            Me.lblAccountNumber.Location = New System.Drawing.Point(15, 23)
            Me.lblAccountNumber.Name = "lblAccountNumber"
            Me.lblAccountNumber.Size = New System.Drawing.Size(31, 13)
            Me.lblAccountNumber.TabIndex = 20
            Me.lblAccountNumber.Text = "Caja:"
            '
            'lblTotalPaymentAmount
            '
            Me.lblTotalPaymentAmount.AutoSize = True
            Me.lblTotalPaymentAmount.Location = New System.Drawing.Point(581, 346)
            Me.lblTotalPaymentAmount.Name = "lblTotalPaymentAmount"
            Me.lblTotalPaymentAmount.Size = New System.Drawing.Size(34, 13)
            Me.lblTotalPaymentAmount.TabIndex = 33333333
            Me.lblTotalPaymentAmount.Text = "Total:"
            '
            'txtTotalPaymetMethods
            '
            Me.txtTotalPaymetMethods.Enabled = False
            Me.txtTotalPaymetMethods.Location = New System.Drawing.Point(621, 343)
            Me.txtTotalPaymetMethods.Name = "txtTotalPaymetMethods"
            Me.txtTotalPaymetMethods.Size = New System.Drawing.Size(120, 20)
            Me.txtTotalPaymetMethods.TabIndex = 1000012
            Me.txtTotalPaymetMethods.TabStop = False
            Me.txtTotalPaymetMethods.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'TabApply
            '
            Me.TabApply.Controls.Add(Me.btnSaveApplication)
            Me.TabApply.Controls.Add(Me.btnCancel)
            Me.TabApply.Controls.Add(Me.dtGridInvoice)
            Me.TabApply.Controls.Add(Me.grbDepositDetail)
            Me.TabApply.Controls.Add(Me.grbDetail)
            Me.TabApply.Location = New System.Drawing.Point(4, 22)
            Me.TabApply.Name = "TabApply"
            Me.TabApply.Size = New System.Drawing.Size(969, 514)
            Me.TabApply.TabIndex = 2
            Me.TabApply.Text = "Aplicación"
            '
            'btnSaveApplication
            '
            Me.btnSaveApplication.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.btnSaveApplication.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.btnSaveApplication.Location = New System.Drawing.Point(887, 361)
            Me.btnSaveApplication.Name = "btnSaveApplication"
            Me.btnSaveApplication.Size = New System.Drawing.Size(75, 21)
            Me.btnSaveApplication.TabIndex = 80
            Me.btnSaveApplication.Text = "Aceptar"
            Me.btnSaveApplication.UseVisualStyleBackColor = False
            '
            'btnCancel
            '
            Me.btnCancel.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.btnCancel.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.btnCancel.Location = New System.Drawing.Point(806, 361)
            Me.btnCancel.Name = "btnCancel"
            Me.btnCancel.Size = New System.Drawing.Size(75, 21)
            Me.btnCancel.TabIndex = 79
            Me.btnCancel.Text = "Cancelar"
            Me.btnCancel.UseVisualStyleBackColor = False
            '
            'dtGridInvoice
            '
            Me.dtGridInvoice.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.dtGridInvoice.CaptionText = "Factura Seleccionada"
            Me.dtGridInvoice.DataMember = ""
            Me.dtGridInvoice.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.dtGridInvoice.Location = New System.Drawing.Point(4, 84)
            Me.dtGridInvoice.Name = "dtGridInvoice"
            Me.dtGridInvoice.ReadOnly = True
            Me.dtGridInvoice.Size = New System.Drawing.Size(961, 205)
            Me.dtGridInvoice.TabIndex = 74
            Me.dtGridInvoice.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
            '
            'DataGridTableStyle1
            '
            Me.DataGridTableStyle1.DataGrid = Me.dtGridInvoice
            Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn16, Me.DataGridTextBoxColumn17, Me.DataGridTextBoxColumn18, Me.DataGridTextBoxColumn19, Me.DataGridTextBoxColumn20})
            Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.DataGridTableStyle1.ReadOnly = True
            '
            'DataGridTextBoxColumn16
            '
            Me.DataGridTextBoxColumn16.Format = ""
            Me.DataGridTextBoxColumn16.FormatInfo = Nothing
            Me.DataGridTextBoxColumn16.HeaderText = "Factura"
            Me.DataGridTextBoxColumn16.Width = 300
            '
            'DataGridTextBoxColumn17
            '
            Me.DataGridTextBoxColumn17.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn17.Format = "###,###,###,###.00"
            Me.DataGridTextBoxColumn17.FormatInfo = Nothing
            Me.DataGridTextBoxColumn17.HeaderText = "Valor aplicado"
            Me.DataGridTextBoxColumn17.Width = 300
            '
            'DataGridTextBoxColumn18
            '
            Me.DataGridTextBoxColumn18.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn18.Format = "###,###,###,###.00"
            Me.DataGridTextBoxColumn18.FormatInfo = Nothing
            Me.DataGridTextBoxColumn18.Width = 0
            '
            'DataGridTextBoxColumn19
            '
            Me.DataGridTextBoxColumn19.Format = ""
            Me.DataGridTextBoxColumn19.FormatInfo = Nothing
            Me.DataGridTextBoxColumn19.Width = 0
            '
            'DataGridTextBoxColumn20
            '
            Me.DataGridTextBoxColumn20.Format = ""
            Me.DataGridTextBoxColumn20.FormatInfo = Nothing
            Me.DataGridTextBoxColumn20.Width = 0
            '
            'grbDepositDetail
            '
            Me.grbDepositDetail.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.grbDepositDetail.Controls.Add(Me.txtRCNumber)
            Me.grbDepositDetail.Controls.Add(Me.lblRCNumber)
            Me.grbDepositDetail.Controls.Add(Me.txtBalance)
            Me.grbDepositDetail.Controls.Add(Me.lblBalance)
            Me.grbDepositDetail.Controls.Add(Me.txtNumber)
            Me.grbDepositDetail.Controls.Add(Me.lblNumber)
            Me.grbDepositDetail.Controls.Add(Me.txtCustomerN)
            Me.grbDepositDetail.Controls.Add(Me.lblCustomerN)
            Me.grbDepositDetail.Controls.Add(Me.btnSearchAgain)
            Me.grbDepositDetail.Location = New System.Drawing.Point(4, 7)
            Me.grbDepositDetail.Name = "grbDepositDetail"
            Me.grbDepositDetail.Size = New System.Drawing.Size(961, 71)
            Me.grbDepositDetail.TabIndex = 78
            Me.grbDepositDetail.TabStop = False
            '
            'txtRCNumber
            '
            Me.txtRCNumber.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.txtRCNumber.Enabled = False
            Me.txtRCNumber.Location = New System.Drawing.Point(130, 44)
            Me.txtRCNumber.Name = "txtRCNumber"
            Me.txtRCNumber.Size = New System.Drawing.Size(118, 20)
            Me.txtRCNumber.TabIndex = 81
            Me.txtRCNumber.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'lblRCNumber
            '
            Me.lblRCNumber.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.lblRCNumber.AutoSize = True
            Me.lblRCNumber.Location = New System.Drawing.Point(23, 47)
            Me.lblRCNumber.Name = "lblRCNumber"
            Me.lblRCNumber.Size = New System.Drawing.Size(101, 13)
            Me.lblRCNumber.TabIndex = 80
            Me.lblRCNumber.Text = "Número del Recibo:"
            '
            'txtBalance
            '
            Me.txtBalance.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.txtBalance.Enabled = False
            Me.txtBalance.Location = New System.Drawing.Point(430, 18)
            Me.txtBalance.Name = "txtBalance"
            Me.txtBalance.Size = New System.Drawing.Size(136, 20)
            Me.txtBalance.TabIndex = 17
            Me.txtBalance.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'lblBalance
            '
            Me.lblBalance.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.lblBalance.AutoSize = True
            Me.lblBalance.Location = New System.Drawing.Point(377, 19)
            Me.lblBalance.Name = "lblBalance"
            Me.lblBalance.Size = New System.Drawing.Size(37, 13)
            Me.lblBalance.TabIndex = 16
            Me.lblBalance.Text = "Saldo:"
            '
            'txtNumber
            '
            Me.txtNumber.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.txtNumber.Enabled = False
            Me.txtNumber.Location = New System.Drawing.Point(430, 44)
            Me.txtNumber.Name = "txtNumber"
            Me.txtNumber.Size = New System.Drawing.Size(136, 20)
            Me.txtNumber.TabIndex = 15
            Me.txtNumber.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'lblNumber
            '
            Me.lblNumber.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.lblNumber.AutoSize = True
            Me.lblNumber.Location = New System.Drawing.Point(377, 45)
            Me.lblNumber.Name = "lblNumber"
            Me.lblNumber.Size = New System.Drawing.Size(47, 13)
            Me.lblNumber.TabIndex = 14
            Me.lblNumber.Text = "Número:"
            '
            'txtCustomerN
            '
            Me.txtCustomerN.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.txtCustomerN.Enabled = False
            Me.txtCustomerN.Location = New System.Drawing.Point(130, 18)
            Me.txtCustomerN.Name = "txtCustomerN"
            Me.txtCustomerN.Size = New System.Drawing.Size(189, 20)
            Me.txtCustomerN.TabIndex = 13
            '
            'lblCustomerN
            '
            Me.lblCustomerN.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.lblCustomerN.AutoSize = True
            Me.lblCustomerN.Location = New System.Drawing.Point(23, 19)
            Me.lblCustomerN.Name = "lblCustomerN"
            Me.lblCustomerN.Size = New System.Drawing.Size(42, 13)
            Me.lblCustomerN.TabIndex = 12
            Me.lblCustomerN.Text = "Cliente:"
            '
            'btnSearchAgain
            '
            Me.btnSearchAgain.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.btnSearchAgain.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.btnSearchAgain.Location = New System.Drawing.Point(326, 17)
            Me.btnSearchAgain.Name = "btnSearchAgain"
            Me.btnSearchAgain.Size = New System.Drawing.Size(26, 21)
            Me.btnSearchAgain.TabIndex = 79
            Me.btnSearchAgain.Text = "..."
            Me.btnSearchAgain.UseVisualStyleBackColor = False
            '
            'grbDetail
            '
            Me.grbDetail.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.grbDetail.Controls.Add(Me.TxtTRMApply)
            Me.grbDetail.Controls.Add(Me.Label5)
            Me.grbDetail.Controls.Add(Me.btnBills)
            Me.grbDetail.Controls.Add(Me.Label3)
            Me.grbDetail.Controls.Add(Me.txtTotalBills)
            Me.grbDetail.Location = New System.Drawing.Point(4, 287)
            Me.grbDetail.Name = "grbDetail"
            Me.grbDetail.Size = New System.Drawing.Size(962, 57)
            Me.grbDetail.TabIndex = 77
            Me.grbDetail.TabStop = False
            '
            'TxtTRMApply
            '
            Me.TxtTRMApply.Enabled = False
            Me.TxtTRMApply.Location = New System.Drawing.Point(56, 22)
            Me.TxtTRMApply.Name = "TxtTRMApply"
            Me.TxtTRMApply.Size = New System.Drawing.Size(101, 20)
            Me.TxtTRMApply.TabIndex = 76
            '
            'Label5
            '
            Me.Label5.AutoSize = True
            Me.Label5.Location = New System.Drawing.Point(18, 23)
            Me.Label5.Name = "Label5"
            Me.Label5.Size = New System.Drawing.Size(31, 13)
            Me.Label5.TabIndex = 75
            Me.Label5.Text = "TRM"
            '
            'btnBills
            '
            Me.btnBills.Anchor = System.Windows.Forms.AnchorStyles.Right
            Me.btnBills.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.btnBills.Location = New System.Drawing.Point(563, 21)
            Me.btnBills.Name = "btnBills"
            Me.btnBills.Size = New System.Drawing.Size(164, 21)
            Me.btnBills.TabIndex = 73
            Me.btnBills.Text = "Agregar Facturas y Notas "
            Me.btnBills.UseVisualStyleBackColor = False
            '
            'Label3
            '
            Me.Label3.Anchor = System.Windows.Forms.AnchorStyles.Right
            Me.Label3.AutoSize = True
            Me.Label3.Location = New System.Drawing.Point(740, 23)
            Me.Label3.Name = "Label3"
            Me.Label3.Size = New System.Drawing.Size(78, 13)
            Me.Label3.TabIndex = 72
            Me.Label3.Text = "Total Facturas:"
            '
            'txtTotalBills
            '
            Me.txtTotalBills.Anchor = System.Windows.Forms.AnchorStyles.Right
            Me.txtTotalBills.Enabled = False
            Me.txtTotalBills.Location = New System.Drawing.Point(832, 22)
            Me.txtTotalBills.Name = "txtTotalBills"
            Me.txtTotalBills.Size = New System.Drawing.Size(120, 20)
            Me.txtTotalBills.TabIndex = 71
            Me.txtTotalBills.Text = "0"
            Me.txtTotalBills.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'TabView
            '
            Me.TabView.Controls.Add(Me.Panel4)
            Me.TabView.Controls.Add(Me.Panel5)
            Me.TabView.Location = New System.Drawing.Point(4, 22)
            Me.TabView.Name = "TabView"
            Me.TabView.Size = New System.Drawing.Size(969, 536)
            Me.TabView.TabIndex = 3
            Me.TabView.Text = "Vista de Impresión"
            Me.TabView.UseVisualStyleBackColor = True
            '
            'Panel4
            '
            Me.Panel4.Controls.Add(Me.PrintViewer)
            Me.Panel4.Dock = System.Windows.Forms.DockStyle.Fill
            Me.Panel4.Location = New System.Drawing.Point(0, 29)
            Me.Panel4.Name = "Panel4"
            Me.Panel4.Size = New System.Drawing.Size(969, 507)
            Me.Panel4.TabIndex = 14
            '
            'PrintViewer
            '
            Me.PrintViewer.ActiveViewIndex = -1
            Me.PrintViewer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
            Me.PrintViewer.Cursor = System.Windows.Forms.Cursors.Default
            Me.PrintViewer.DisplayBackgroundEdge = False
            Me.PrintViewer.DisplayToolbar = False
            Me.PrintViewer.Dock = System.Windows.Forms.DockStyle.Fill
            Me.PrintViewer.Location = New System.Drawing.Point(0, 0)
            Me.PrintViewer.Name = "PrintViewer"
            Me.PrintViewer.ShowCloseButton = False
            Me.PrintViewer.ShowExportButton = False
            Me.PrintViewer.ShowGroupTreeButton = False
            Me.PrintViewer.ShowPrintButton = False
            Me.PrintViewer.ShowRefreshButton = False
            Me.PrintViewer.Size = New System.Drawing.Size(969, 507)
            Me.PrintViewer.TabIndex = 1
            '
            'Panel5
            '
            Me.Panel5.Controls.Add(Me.btnExportar)
            Me.Panel5.Controls.Add(Me.Button1)
            Me.Panel5.Dock = System.Windows.Forms.DockStyle.Top
            Me.Panel5.Location = New System.Drawing.Point(0, 0)
            Me.Panel5.Name = "Panel5"
            Me.Panel5.Size = New System.Drawing.Size(969, 29)
            Me.Panel5.TabIndex = 13
            '
            'btnExportar
            '
            Me.btnExportar.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.btnExportar.FlatStyle = System.Windows.Forms.FlatStyle.Popup
            Me.btnExportar.Image = CType(resources.GetObject("btnExportar.Image"), System.Drawing.Image)
            Me.btnExportar.Location = New System.Drawing.Point(513, 3)
            Me.btnExportar.Name = "btnExportar"
            Me.btnExportar.Size = New System.Drawing.Size(32, 22)
            Me.btnExportar.TabIndex = 10
            Me.btnExportar.UseVisualStyleBackColor = False
            '
            'Button1
            '
            Me.Button1.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.Button1.FlatStyle = System.Windows.Forms.FlatStyle.Popup
            Me.Button1.ImageIndex = 11
            Me.Button1.ImageList = Me.imgListToolBar
            Me.Button1.Location = New System.Drawing.Point(475, 3)
            Me.Button1.Name = "Button1"
            Me.Button1.Size = New System.Drawing.Size(32, 22)
            Me.Button1.TabIndex = 11
            Me.Button1.UseVisualStyleBackColor = False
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
            'frmDepositToCustomer
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.tabListDetail)
            Me.Name = "frmDepositToCustomer"
            Me.Size = New System.Drawing.Size(977, 599)
            Me.Controls.SetChildIndex(Me.tabListDetail, 0)
            Me.tabListDetail.ResumeLayout(False)
            Me.TabList.ResumeLayout(False)
            CType(Me.grdGrilla, System.ComponentModel.ISupportInitialize).EndInit()
            Me.TabDetail.ResumeLayout(False)
            Me.TabDetail.PerformLayout()
            Me.GroupBox2.ResumeLayout(False)
            Me.GroupBox2.PerformLayout()
            Me.gbPayments.ResumeLayout(False)
            Me.gbPayments.PerformLayout()
            CType(Me.grdPayment, System.ComponentModel.ISupportInitialize).EndInit()
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            Me.TabApply.ResumeLayout(False)
            CType(Me.dtGridInvoice, System.ComponentModel.ISupportInitialize).EndInit()
            Me.grbDepositDetail.ResumeLayout(False)
            Me.grbDepositDetail.PerformLayout()
            Me.grbDetail.ResumeLayout(False)
            Me.grbDetail.PerformLayout()
            Me.TabView.ResumeLayout(False)
            Me.Panel4.ResumeLayout(False)
            Me.Panel5.ResumeLayout(False)
            CType(Me.DsRolOpcion1, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.DsRolOpcion2, System.ComponentModel.ISupportInitialize).EndInit()
            Me.ResumeLayout(False)

        End Sub

#End Region

#Region "Variables"
        Private mblnNumeroManual As Boolean
        Private mdtTime As Date
        Private mintItemNumber As Integer
        Private mintRowCount As Integer
        Private mintCustomerID As Integer = 0
        Private mintThirdpartyID As Integer = 0
        Private mintThirdPartyTypeID As Integer
        Private mdsSettlements As DataSet
        Private mintConceptID As Integer = 3
        Private mstrCoinIATACode As String = "COP"
        Private mstrCoin As String = "USD"
        Private mstrRC As String
        Private mdsDSRC As DataSet
        Private mintDocumentNumber As String
        Private mstrLocalCoin As String

        '*********PAYMENTS VARIABLES**********
        Private mstrDefaultAccount As String
        Private mdsPaymentDetail As DataSet
        Private mdecTotalPayment As Decimal
        Private mdecValueToPay As Decimal
        Private mdecRemainningPayment As Decimal

        '****Apply****
        Private mdsInvoice As DataSet
        Private mdsBalance As DataSet
        Private mdsInvoicewithBalance As DataSet
        Private mdecTotalBilling As Decimal
        Private mintRCDepositNumber As String
        Private mintDepositID As Integer

        '*** Que va a ser ***
        Private mblnAplica As Boolean
        Private objParameters As Collection

        Private blnDelDeposit As Boolean
        Const AnularDeposito = 258
        Public AccountNumber As String
        Private mintIsAnulled As Integer
        Private mintDocChooseID As Integer
#End Region

#Region "Properties"
        Public Property ConceptID() As Integer
            Get
                Return mintConceptID
            End Get
            Set(ByVal Value As Integer)
                mintConceptID = Value
            End Set
        End Property

        Public Property ThirdPartyTypeID() As Integer
            Get
                Return mintThirdPartyTypeID
            End Get
            Set(ByVal Value As Integer)
                mintThirdPartyTypeID = Value
            End Set
        End Property
#End Region

#Region "TOOLBAR"
        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                    Call gFirstitem(Me.grdGrilla)

                Case 1 'Anterior
                    Call gPrevItem(Me.grdGrilla)

                Case 2 'Siguiente
                    Call gNextItem(Me.grdGrilla, mintRowCount)

                Case 3 'Ultimo
                    Call gLastItem(Me.grdGrilla, mintRowCount)

                Case 4 'Buscar 
                    Call Search()
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)

                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)

                    gTlbSaveToolBarState(Me.Name)
                Case 5 'Nuevo
                    Call NewItem()
                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)

                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)

                    gTlbSaveToolBarState(Me.Name)

                    mblnAplica = False
                Case 6 'Editar
                    Call EditItem()

                Case 7 'Grabar
                    If Me.TabApply.Enabled = True Then
                        Exit Sub
                    End If
                    Call SaveItem()

                Case 8 'Deshacer
                    Me.tabListDetail.SelectedTab = Me.TabList
                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)

                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)

                    gTlbSaveToolBarState(Me.Name)


                    ' mblnValidate = False
                Case 9 'Delete
                    Me.tabListDetail.SelectedTab = Me.TabList
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)

                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)

                    gTlbSaveToolBarState(Me.Name)
                    '28/06/2019 - Una devolucion no es una anulacion, se comentarea variable debido a que se estaban anulando los depositos -CJarammillo
                    'Me.mintIsAnulled = 1
                    Call DepositDevolution()
                Case 10 'Salir
                    CloseForm()
            End Select
        End Sub
#End Region

#Region "EVENTS"

        Private Sub frmDepositToCustomer_ImeModeChanged(sender As Object, e As System.EventArgs) Handles Me.ImeModeChanged

        End Sub
        Private Sub frmCustomerCards_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Me.dtmDate.Value = Date.Now
            Me.dtmDate.MinDate = Date.Now.AddYears(-1)
            Me.dtmDate.MaxDate = Date.Now
            'Me.dtmDate.ShowCheckBox = True
            Me.dtmDate.ShowUpDown = True
            mdtTime = Me.dtmDate.Value

            'Me.txtTRM.Enabled = False
            mstrLocalCoin = LoadLocalCoin()
            mstrDefaultAccount = DefaultAccount()
            Call LoadPaymentMethods()
            Me.grdGrilla.Enabled = True
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
            Call gTlbSaveToolBarState(Me.Name)
            Me.txtValue.Text = Format(0, "###,###,##0.00")
            Me.txtValueToPay.Text = 0.0
            DisableCD()
            Me.PrintViewer.DisplayToolbar = True
            Dim oItem As Object

            For Each oItem In gcolPermission

                If oItem.code = AnularDeposito Then    'anulacion
                    blnDelDeposit = True
                End If

            Next
        End Sub

        Private Sub DisableCD()
            Me.lblCards.Visible = False
            Me.lblCards.Text = ""
            Me.txtVoucher.Visible = False
            Me.txtVoucher.Text = ""
            Me.txtCheckNumber.Visible = False
            lblVoucher.Visible = False
            lblVoucher.Text = ""
            Me.txtValueToPay.Visible = True
            Me.cmdAddPayment.Enabled = True
        End Sub

        Private Sub tabListDetail_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles tabListDetail.SelectedIndexChanged
            Me.dtGridInvoice.Refresh()
            Me.grdGrilla.Refresh()
            If Me.tabListDetail.SelectedTab Is Me.TabList Then
                Call ListGrilla()
                Me.tabListDetail.SelectedTab = Me.TabList
                Me.TabDetail.Enabled = False
                Me.grdPayment.DataSource = Nothing
                Me.grdPayment.Refresh()
            End If
            If Me.tabListDetail.SelectedTab Is Me.TabDetail Then
                'Call NewItem()
            End If
        End Sub

        Private Function DefaultAccount() As String
            Dim intBankID As Integer
            Dim strAccount As String

            Dim objTreasuryAccounts As New TreasuryAccounts.clsTreasuryAccounts

            Try
                objTreasuryAccounts.UdlFileName = gstrBackOfficeUDLName
                objTreasuryAccounts.AgencyBranchID = gintTravelAgencyBranchID
                With objTreasuryAccounts
                    .LoadDefault()
                    objTreasuryAccounts.UdlFileName = gstrBackOfficeUDLName

                    Return objTreasuryAccounts.BankID & "-" & objTreasuryAccounts.Number

                End With
            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objTreasuryAccounts = Nothing
            End Try
        End Function

        Private Sub cmdSearchCustomer_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSearchCustomer.Click
            SearchCustomer()
        End Sub
#End Region

        Private Sub CloseForm()
            gTlbActivateNavigation()
            Call gTlbSaveToolBarState(Me.Name)
            RaiseEvent Desechar(Me.tagID)
            Me.Dispose()
        End Sub

#Region "Methods"
        Private Sub ObtainsDocChoose(ByVal intDocID As Integer)
            mintDocChooseID = intDocID
        End Sub
        Private Sub Search()
            Dim objNewForm As New frmSearchDeposit
            AddHandler objNewForm.ObtainsDocumentChoose, AddressOf ObtainsDocChoose
            Dim blnSearchOK As Boolean = False
            Dim dsDeposits As New DataSet

            Me.tabListDetail.SelectedTab = Me.TabList
            Me.TabList.Enabled = True
            Me.TabDetail.Enabled = False

            objNewForm.AccountingDocumentID = 4
            objNewForm.IssuedRC = dsDeposits
            objNewForm.TipoDeposito = frmSearchDeposit.TipoDepositoEnum.Cliente
            objNewForm.ShowDialog()

            dsDeposits = objNewForm.IssuedRC
            blnSearchOK = objNewForm.SearchOk

            If blnSearchOK = True Then
                Try
                    StylesDeposits(dsDeposits)
                Catch ex As Exception
                    MsgBox(ex.ToString)
                End Try
            End If
            objNewForm = Nothing
        End Sub

        Private Function ListGrilla()
            Dim objDeposits As New Treasury.Treasury.clsDeposits
            Dim dsDataSet As New DataSet
            If mintThirdpartyID > 0 Then
                Try
                    objDeposits.UdlFileName = gstrBackOfficeUDLName
                    objDeposits.ThirdPartyID = mintThirdpartyID
                    objDeposits.TravelAgencyBranchID = gintTravelAgencyBranchID
                    dsDataSet = objDeposits.ListRCDepositBalance

                    mintRowCount = dsDataSet.Tables(0).Rows.Count

                    StylesDeposits(dsDataSet)

                Catch ex As Exception
                    MessageBox.Show(ex.Message, Me.Text)
                Finally
                    objDeposits = Nothing
                End Try
            End If
        End Function

        Private Function StylesDeposits(ByVal dsDataSetDeposits As DataSet)
            Me.grdGrilla.Refresh()
            Me.grdGrilla.DataSource = Nothing

            mintRowCount = dsDataSetDeposits.Tables(0).Rows.Count - 1

            Me.grdGrilla.DataSource = dsDataSetDeposits.Tables(0)
            Me.grdGrilla.TableStyles(0).MappingName = dsDataSetDeposits.Tables(0).TableName
            Me.grdGrilla.TableStyles(0).GridColumnStyles(0).MappingName = "ID"
            Me.grdGrilla.TableStyles(0).GridColumnStyles(1).MappingName = "Date"
            Me.grdGrilla.TableStyles(0).GridColumnStyles(2).MappingName = "ThirdPartyID"
            Me.grdGrilla.TableStyles(0).GridColumnStyles(3).MappingName = "ThirdPartyName"
            Me.grdGrilla.TableStyles(0).GridColumnStyles(4).MappingName = "Amount"
            Me.grdGrilla.TableStyles(0).GridColumnStyles(5).MappingName = "Saldo"
            Me.grdGrilla.TableStyles(0).GridColumnStyles(6).MappingName = "DocumentTypeID"
            Me.grdGrilla.TableStyles(0).GridColumnStyles(7).MappingName = "CoinIATACode"
            Me.grdGrilla.TableStyles(0).GridColumnStyles(8).MappingName = "DocumentNumber"
            Me.grdGrilla.TableStyles(0).GridColumnStyles(9).MappingName = "TravelAgencyBranchID"
            Me.grdGrilla.TableStyles(0).GridColumnStyles(10).MappingName = "State"
            Me.grdGrilla.TableStyles(0).GridColumnStyles(11).MappingName = "TRM"
        End Function

        Private Sub NewItem()
            Call ListAccountNumber(True)
            Call CreatePaymentMethods()
            Me.tabListDetail.SelectedTab = Me.TabDetail
            Me.TabDetail.Enabled = True
            Me.TabApply.Enabled = False
            Me.txtTRM.Text = "0.00"
            Call LoadTRM()
            Me.lblCustomerName.Text = ""

            Call ListGrilla()
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            Me.txtValue.Text = 0.0
            Me.grdGrilla.Enabled = True
            Me.grdPayment.DataSource = Nothing
            Me.grdPayment.Refresh()
            Me.grdPayment.Enabled = True
        End Sub

        Private Function DepositDevolution() As Boolean
            If blnDelDeposit = False Then
                MessageBox.Show("No está autorizado para realizar esta operación", "Finance", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Exit Function
            Else
                If IsNothing(grdGrilla.DataSource) = False Then
                    mintDepositID = CType(grdGrilla.Item(grdGrilla.CurrentCell.RowNumber, 0), Integer)

                    If LoadThirdPartyDeposit(mintDepositID) = True Then
                        If mintThirdpartyID > 0 Then
                            Dim objFrame As New frmDepositDevolution
                            Try
                                objFrame.ThirdPartyID = mintThirdpartyID
                                objFrame.AccountingDocumentID = 5
                                objFrame.DateIssue = CType(grdGrilla.Item(grdGrilla.CurrentCell.RowNumber, 1), DateTime)
                                'objFrame.MdiParent = Me.ParentForm
                                objFrame.DepositID = mintDepositID
                                objFrame.IsAnulled = mintIsAnulled
                                objFrame.ShowDialog()
                            Catch ex As Exception
                            End Try
                            Call ListGrilla()
                        End If
                    End If
                Else
                    MsgBox("¡Seleccione un registro!")
                End If
            End If
        End Function

        Function ValidateItems() As Boolean
            Dim blnValidate As Boolean = True

            If Me.txtTRM.Enabled = True Then
                If CType(Me.txtTRM.Text, Decimal) = 0.0 Then
                    MsgBox("Digite el valor del TRM")
                    blnValidate = False
                    Exit Function
                End If
            End If

            If mintThirdpartyID = 0 Then
                MsgBox("No ha seleccionado un cliente")
                blnValidate = False
                Exit Function
            End If

            If Me.txtValue.Text = "" Then
                MsgBox("Digite el valor del deposito")
                blnValidate = False
                Exit Function
            End If

            If Me.txtValue.Text = 0.0 Then
                MsgBox("¡El valor del deposito no puede ser cero!")
                blnValidate = False
                Exit Function
            End If

            If Not Me.grdPayment.DataSource Is Nothing Then
                If Me.grdPayment.DataSource.Rows.count <= 0 Then
                    MsgBox("¡Falta Ingresar la forma de Pago!")
                    blnValidate = False
                    Exit Function
                End If
            Else
                MsgBox("¡Falta Ingresar la forma de Pago!")
                blnValidate = False
                Exit Function
            End If


            Return blnValidate
        End Function

        Private Sub SaveItem()

            Me.AccountNumber = ReturnAccountNumber(Me.cboCashAccountNumber.SelectedValue)
            If Not VerifyIfClosed() Then
                MsgBox("¡Ya se realizó el cierre de caja para esta cuenta!")
            Else
                If mblnAplica = False Then
                    If Me.tabListDetail.SelectedTab Is Me.TabDetail Then
                        Call SaveNewDeposito()
                    Else
                        MsgBox("¡Debe hacer clic en el boton nuevo de la barra, para ingresar un nuevo deposito!")
                    End If
                Else
                    Call SaveDepositApplication()
                End If
            End If
        End Sub

        Private Function ResetControls()
            Me.txtValue.Text = 0.0
        End Function

        Private Function VerifyIfClosed() As Boolean
            Dim objTreasury As New Treasury.clsClosing
            Try
                Dim intID As Integer
                Dim intIdexfOfSelectedItem As DataRowView = Me.cboCashAccountNumber.SelectedItem
                intID = CInt(intIdexfOfSelectedItem.Item("TreasuryAccountsID"))
                With objTreasury
                    .UdlFileName = gstrBackOfficeUDLName
                    .AgencyBranchID = gintTravelAgencyBranchID
                    .AccountNumber = Me.AccountNumber
                    .DateIssue = Me.dtmDate.Value
                    .TreasuryAccountsID = intID

                End With

                Return objTreasury.VerifyIFClosedNew()
            Catch ex As Exception
                MsgBox(ex.ToString)
                Return True
            Finally
                objTreasury = Nothing
            End Try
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
#End Region

#Region "PRINT RC"
        Private Function PrintReport(ByVal strInitialRC As String, ByVal strFinalRC As String)
            Dim rptReport As New Integra_Report.Integra_report.ReportDocument
            Dim oCrParam As New CrystalDecisions.Shared.ParameterField
            Dim strReportPath As String
            Dim strReportName As String
            Dim objReportFormats As New ReportFormats.clsFormats
            Dim objfrmReportView As frmReportView
            Dim strMontoLetras As String
            Dim decAmount As Decimal
            Dim decTRM As Decimal
            Dim strCoin As String
            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            Dim objparameter As SqlClient.SqlParameter
            Dim MyTable As CrystalDecisions.CrystalReports.Engine.Table
            Dim myLogin As CrystalDecisions.Shared.TableLogOnInfo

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
                MessageBox.Show("No se pudo cargar los datos del reporte" & ex.ToString, "RC", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Function
            Finally
                objReportFormats = Nothing
            End Try
            If strReportName = "rcEstandar.rpt" Then

                Dim poneCopia As Integer
                poneCopia = 0
                'If Me.chkOriginal.Checked Then
                '    poneCopia = 1
                'End If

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
                    rReport.SetParameterValue("copin", poneCopia)

                    tbCurrent = rReport.Database.Tables(0)
                    tbCurrent.SetDataSource(dsRC.Tables(0))

                    rReport1 = rReport.OpenSubreport("Concepto")
                    tbCurrent1 = rReport1.Database.Tables(0)
                    tbCurrent1.SetDataSource(dsRC.Tables(1))

                    rReport2 = rReport.OpenSubreport("Pagos")
                    tbCurrent2 = rReport2.Database.Tables(0)
                    tbCurrent2.SetDataSource(dsRC.Tables(2))


                    objfrmReportView = New frmReportView
                    'objfrmReportView.MdiParent = Me.MdiParent
                    objfrmReportView.Source = rReport
                    objfrmReportView.EnableOnlyPdf = True
                    objfrmReportView.Show()
                    objfrmReportView = Nothing
                    Me.Refresh()
                End If

                ' copiar el printdocument aquí
                Exit Function
            End If

            'application.LocalUserAppDataPath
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
                rptReport.SetParameterValue("@InitialRC", strInitialRC)
                rptReport.SetParameterValue("@FinalRC", strFinalRC)
                rptReport.SetParameterValue("@BranchID", gintTravelAgencyBranchID)

                'epiraneque Control de impresión recibo original o copia


                rptReport.SetParameterValue("@Original", True)
                rptReport.SetParameterValue("@Manual", True)

                '*******************************************************************************

                If strReportName.ToLower = "rc.rpt" Then
                    rptReport.SetParameterValue("@TRM", decTRM)
                End If

                'rptReport.SetParameterValue("MontoLetras", strMontoLetras)
                'enviar el usuario y la contraseña para imprimir el reporte


                'gstrDBPassword, gstrDBUser, gstrDBName, gstrDBServerName  estas variables se cargan al inicio del sistema.
                For Each MyTable In rptReport.Database.Tables
                    myLogin = MyTable.LogOnInfo
                    myLogin.ConnectionInfo.Password = Trim(gstrDBPassword)
                    myLogin.ConnectionInfo.UserID = Trim(gstrDBUser)
                    'myLogin.ConnectionInfo.DatabaseName = Trim(gstrDBName) 'Si se quiere colocar el nombre de la base de datos
                    'myLogin.ConnectionInfo.ServerName = Trim(gstrDBServerName)  'Si se quiere colocar el nombre del servidor 
                    MyTable.ApplyLogOnInfo(myLogin)
                Next


                objfrmReportView = New frmReportView
                'objfrmReportView.MdiParent = Me.MdiParent
                objfrmReportView.Source = rptReport
                objfrmReportView.EnableOnlyPdf = True
                objfrmReportView.Show()
                objfrmReportView = Nothing
                Me.Refresh()
            Catch ex As Exception
                MessageBox.Show("Imposible Generar Reporte", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try
        End Function

        Function LoadDataSetToFillReport()
            Dim objReport As New Treasury.clsRC

            objReport.UdlFileName = gstrBackOfficeUDLName
            objReport.DocumentNumber = mintItemNumber
            objReport.TravelAgencyBranchID = gintTravelAgencyBranchID
            mdsDSRC = objReport.ListRCToPrint

            objReport = Nothing
        End Function

        Private Function LoadReport()
            Dim objReport As New Treasury.clsTreasuryReports
            Dim rptReport As New Integra_Report.Integra_report.ReportDocument

            Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table

            rptReport.Load("..\Treasury\TreasuryReports\RC.rpt")

            tbCurrent = rptReport.Database.Tables(0)
            tbCurrent.SetDataSource(mdsDSRC.Tables(0))

            Dim objfrmReportView As frmReportView
            objfrmReportView = New frmReportView
            objfrmReportView.Source = rptReport
            objfrmReportView.EnableOnlyPdf = True
            objfrmReportView.Show()
            objfrmReportView = Nothing

            objReport = Nothing
        End Function

#End Region

#Region "PAYMENT METHOD"
        Private Sub cboCashAccountNumber_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cboCashAccountNumber.SelectedIndexChanged
            Call LoadTRM()
        End Sub

        Private Sub cmdAddPayment_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAddPayment.Click
            If ValidatePayments() = True Then
                Call AddPaymentToGrid()
                Call PaymentTotalAmount()
                Call Totalice()
            End If
        End Sub

        Private Sub btnDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDelete.Click
            DeletepaymentFromGrid()
            Call PaymentTotalAmount()
            Call Totalice()
            Me.grdPayment.Refresh()
        End Sub

        Private Sub DeletepaymentFromGrid()
            If mdsPaymentDetail.Tables(0).Rows.Count = 0 Then
                MessageBox.Show("No hay mas información en la lista", "Métodos de Pago", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Else
                Dim actRow1 As Integer
                Dim drInvoice As DataRow
                actRow1 = Me.dtGridInvoice.CurrentCell.RowNumber
                mdsPaymentDetail.Tables(0).Rows.RemoveAt(actRow1)
                dtGridInvoice.Refresh()
            End If
        End Sub

        Private Function AddToCash() As Decimal
            Dim drRow() As DataRow
            Dim decVal As Decimal = 0
            Dim intIndex As Integer

            If mdsPaymentDetail.Tables(0).Rows.Count > 0 Then
                drRow = mdsPaymentDetail.Tables(0).Select("PaymentMethodID='" & Me.grdPayment.Item(Me.grdPayment.CurrentCell.RowNumber, 0) & "'")

                For intIndex = 0 To mdsPaymentDetail.Tables(0).Rows.Count - 1
                    If drRow(intIndex).Item(0) = 2 Then
                        decVal = drRow(intIndex).Item(5)
                        mdsPaymentDetail.Tables(0).Rows.Remove(drRow(intIndex))
                        dtGridInvoice.Refresh()
                    End If
                Next
            End If

            Return decVal
        End Function

        Private Function AddPaymentToGrid()
            Dim intIndex As Integer
            Dim drRow As DataRow
            Dim decChashVal As Decimal = 0   'AddToCash()
            Try
                drRow = mdsPaymentDetail.Tables(0).NewRow
                drRow.Item(0) = Me.cboPaymentMethodS.SelectedIndex  'PaymentMethodID
                drRow.Item(1) = 0  'DocumentNumber()
                drRow.Item(2) = 4   'AccountingDocumentID()
                drRow.Item(3) = gintTravelAgencyBranchID 'AgencyBranchID()

                drRow.Item(5) = decChashVal + CType(Me.txtValueToPay.Text, Decimal) 'Amount    
                drRow.Item(6) = 0

                Select Case cboPaymentMethodS.SelectedIndex
                    Case 1  'Credit Card  -- Se activa para guardar dato del numero de tarjeta en DEPOSITOS. ELKIN RAMIREZ
                        drRow.Item(4) = txtCheckNumber.Text
                        ''Me.txtCardNumber.Text 'Number
                        drRow.Item(7) = Me.txtVoucher.Text  'AuthorizationCode()
                        drRow.Item(9) = Me.txtCheckNumber.Text 'Number
                    Case 2  'Cash
                        drRow.Item(4) = "Deposito de Cliente En Efectivo"  'Detail
                        drRow.Item(7) = "Efectivo"   'AuthorizationCode()
                        drRow.Item(9) = "Efectivo"  'Number
                    Case 3  'Check  
                        drRow.Item(4) = Me.txtCheckNumber.Text 'Number
                        drRow.Item(7) = Me.txtVoucher.Text  'AuthorizationCode()
                        drRow.Item(9) = Me.txtCheckNumber.Text 'Number
                    Case Else
                End Select

                drRow.Item(8) = CType(Me.cboPaymentMethodS.SelectedItem, String)  'PaymentMethodName
                mdsPaymentDetail.Tables(0).Rows.Add(drRow)

                If mdsPaymentDetail.Tables(0).Rows.Count > 0 Then
                    StylePayments()
                End If
            Catch ex As Exception
                MessageBox.Show("Datos Inconsistentes. Por favor Revise!", "Notas Crédito ", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Dim exe As New IntegraExceptions.clsException
                exe.SaveException(ex.Message.ToString, ex.StackTrace.ToString, System.Reflection.MethodInfo.GetCurrentMethod.Name, "", ex.Source.ToString)
            End Try
        End Function

        Private Sub StylePayments()
            Me.grdPayment.DataSource = mdsPaymentDetail.Tables("PaymentMethod")
            Me.grdPayment.TableStyles(0).MappingName = mdsPaymentDetail.Tables("PaymentMethod").TableName
            'PaymentMethodID 
            'DocumentNumber
            'AccountingDocumentID
            'AgencyBranchID
            'Detail
            'Amount
            'CustomerCardsID
            'AuthorizationCode
            'PaymentMethodName
            'Number

            Me.grdPayment.TableStyles(0).GridColumnStyles(0).MappingName = "PaymentMethodID"
            Me.grdPayment.TableStyles(0).GridColumnStyles(1).MappingName = "DocumentNumber"
            Me.grdPayment.TableStyles(0).GridColumnStyles(2).MappingName = "AccountingDocumentID"
            Me.grdPayment.TableStyles(0).GridColumnStyles(3).MappingName = "AgencyBranchID"
            Me.grdPayment.TableStyles(0).GridColumnStyles(4).MappingName = "Detail"
            Me.grdPayment.TableStyles(0).GridColumnStyles(5).MappingName = "Amount"
            Me.grdPayment.TableStyles(0).GridColumnStyles(6).MappingName = "CustomerCardsID"
            Me.grdPayment.TableStyles(0).GridColumnStyles(7).MappingName = "AuthorizationCode"
            Me.grdPayment.TableStyles(0).GridColumnStyles(8).MappingName = "PaymentMethodName"
            Me.grdPayment.TableStyles(0).GridColumnStyles(9).MappingName = "Number"
        End Sub

        Private Sub PaymentTotalAmount()
            Dim intIndex As Integer
            Dim decTotalAmount As Decimal

            decTotalAmount = 0.0
            If mdsPaymentDetail.Tables(0).Rows.Count > 0 Then
                For intIndex = 0 To mdsPaymentDetail.Tables(0).Rows.Count - 1
                    decTotalAmount = decTotalAmount + mdsPaymentDetail.Tables(0).Rows(intIndex).Item("Amount")
                Next
            End If

            mdecTotalPayment = Math.Round(decTotalAmount, 2)
            Me.txtTotalPaymetMethods.Text = Format(decTotalAmount, "###,###,##0.00")
        End Sub

        Private Sub Totalice()
            mdecValueToPay = CDec(Me.txtValue.Text)
            mdecRemainningPayment = Math.Round(mdecValueToPay, gintDecimalPrecision) - Math.Round(mdecTotalPayment, gintDecimalPrecision)
            '***Este es el total a pagar*********************
            Me.txtValueToPay.Text = Format(mdecRemainningPayment, "###,###,##0.00")
        End Sub

        Private Function ValidatePayments() As Boolean
            Dim blnValidate As Boolean = True

            If mintThirdpartyID > 0 Then

                If Len(Trim(Me.txtValueToPay.Text)) > 0 Then
                    If CType(Me.txtValueToPay.Text, Decimal) <= 0 Then
                        If ComparePaymentsToTotal() = True Then
                            blnValidate = False
                            MsgBox("¡Verifique las formas de pago!")
                            Exit Function
                        End If
                    End If
                Else
                    blnValidate = False
                    MsgBox("¡Verifique las formas de pago!")
                    Exit Function
                End If

                If Len(Me.txtValue.Text) > 0 Then
                    If CDec(Me.txtValue.Text) <= 0 Then
                        blnValidate = False
                        MsgBox("¡Debe digitar una cantidad!")
                        Exit Function
                    End If
                End If

                If CType(Me.txtValueToPay.Text, Decimal) > mdecRemainningPayment Then
                    MsgBox("¡El valor digitado supera el saldo!")
                    blnValidate = False
                    Exit Function
                End If

                If Me.txtCheckNumber.Visible = True Then
                    If Me.txtCheckNumber.Text = "" Then
                        blnValidate = False
                        MsgBox("¡Digite el número del cheque!")
                        Exit Function
                    End If
                End If
                If Me.txtCheckNumber.Visible = True And cboPaymentMethodS.SelectedIndex = 1 Then
                    If Me.txtCheckNumber.TextLength <> 4 Then
                        blnValidate = False
                        MsgBox("¡El número de la tarjeta debe tener 4 digitos!")
                        Exit Function
                    End If
                End If

                If Me.cboPaymentMethodS.SelectedIndex = 0 Then
                    blnValidate = False
                    MsgBox("Seleccione una Forma de pago")
                    Exit Function
                End If
            Else
                blnValidate = False
                MsgBox("¡Seleccione un cliente!")
                Exit Function
            End If
            Return blnValidate
        End Function

        Private Function ComparePaymentsToTotal() As Boolean
            Dim decCompare As Decimal
            Dim blnCompare As Boolean = True

            decCompare = Math.Round(mdecValueToPay, 2) - Math.Round(mdecTotalPayment, 2)

            Select Case decCompare
                Case Is > 0
                    MsgBox("Verifique el pago")
                    'Me.lblValidate.Text = "¡El total de medios de pago es menor que el total a pagar!"
                    blnCompare = False

                Case Is < 0
                    MsgBox("Verifique el pago")
                    'Me.lblValidate.Text = "¡El total de pagos es mayor al total a pagar!"
                    blnCompare = False

                Case Is = 0
                    blnCompare = True
            End Select

            Return blnCompare
        End Function

        Private Sub LoadPaymentMethods()
            Me.cboPaymentMethodS.Refresh()
            Me.cboPaymentMethodS.Items.Add("Seleccione una forma de pago")
            Me.cboPaymentMethodS.Items.Add("Tarjeta de Credito")            '1	Tarjeta de Credito(CC)
            Me.cboPaymentMethodS.Items.Add("Efectivo")                      '2  Efectivo(CA)
            Me.cboPaymentMethodS.Items.Add("Cheque")                        '3  Cheque(CH)
            Me.cboPaymentMethodS.SelectedIndex = 0
        End Sub

        Private Sub cboPaymentMethodS_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cboPaymentMethodS.SelectedIndexChanged
            txtCheckNumber.Text = ""
            If mintThirdpartyID > 0 Then
                Select Case cboPaymentMethodS.SelectedIndex
                    Case 1  'Credit Card
                        Me.lblCards.Visible = True
                        Me.lblCards.Text = "Tarjeta Numero (4 últimos digitos):"
                        Me.lblVoucher.Visible = True
                        Me.lblVoucher.Text = "Voucher"
                        'Call ListCustomerCreditCards()
                        Me.txtVoucher.Visible = True
                        Me.txtVoucher.Text = ""
                        Me.txtCheckNumber.Visible = True
                        'Me.txtCardNumber.Visible = True
                        'Me.cboCreditCardClass.Visible = True
                        'lblVoucher.Visible = True
                        'lblVoucher.Text = ""
                        Me.txtValueToPay.Visible = True
                        Me.txtValueToPay.Enabled = True
                        Me.cmdAddPayment.Enabled = True

                    Case 2  'Cash
                        Me.lblCards.Visible = False
                        Me.txtVoucher.Visible = False
                        Me.txtCheckNumber.Visible = False
                        'Me.txtCardNumber.Visible = False
                        lblVoucher.Visible = False
                        'Me.cboCreditCardClass.Visible = False
                        Me.txtValueToPay.Enabled = True
                        Me.txtValueToPay.Visible = True
                        Me.cmdAddPayment.Enabled = True

                    Case 3  'Check
                        Me.lblCards.Visible = True
                        Me.lblCards.Text = "Número de Cheque:"
                        Me.txtVoucher.Visible = True
                        Me.txtVoucher.Text = ""
                        lblVoucher.Visible = True
                        lblVoucher.Text = "Código:"
                        Me.txtCheckNumber.Visible = True
                        'Me.txtCardNumber.Visible = False
                        'Me.cboCreditCardClass.Visible = False
                        Me.txtValueToPay.Enabled = True
                        Me.txtValueToPay.Visible = True
                        Me.cmdAddPayment.Enabled = True
                    Case Else
                        Me.lblCards.Visible = False
                        Me.txtVoucher.Visible = False
                        lblVoucher.Visible = False
                        Me.lblCards.Visible = False
                        Me.txtCheckNumber.Visible = False
                        Me.txtValueToPay.Enabled = True
                        Me.cmdAddPayment.Enabled = True
                        'Me.txtCardNumber.Visible = False
                        'Me.cboCreditCardClass.Visible = False
                End Select
            End If
        End Sub


        Private Function ListAccountNumber(ByVal onlyActive As Boolean) As Boolean
            Dim objTreasury As New TreasuryAccounts.clsTreasuryAccounts
            Dim dsDataSet As New DataSet

            Try
                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.AgencyBranchID = gintTravelAgencyBranchID

                dsDataSet = objTreasury.ListCashBox(onlyActive)

                If IsNothing(dsDataSet) = False Then
                    If dsDataSet.Tables(0).Rows.Count > 0 Then
                        ' cboAccountNumber.Items.Clear()
                        RemoveHandler cboCashAccountNumber.SelectedIndexChanged, AddressOf cboCashAccountNumber_SelectedIndexChanged

                        Me.cboCashAccountNumber.DataSource = dsDataSet.Tables(0)
                        Me.cboCashAccountNumber.DisplayMember = "BankAndNumber"
                        Me.cboCashAccountNumber.ValueMember = "BankIDAndNumber"
                        Me.cboCashAccountNumber.SelectedValue = mstrDefaultAccount

                        AddHandler cboCashAccountNumber.SelectedIndexChanged, AddressOf cboCashAccountNumber_SelectedIndexChanged

                        Me.cboCashAccountNumber.SelectedIndex = 0
                        Me.cboCashAccountNumber.SelectedIndex = 0

                        'dsDataSet = objTreasury.ListNumberAndBank(onlyActive)
                        Return True
                    Else
                        MessageBox.Show("¡No hay cuentas de caja  creadas!")
                        Return False
                    End If
                End If
            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
                Return False
            Finally
                objTreasury = Nothing
            End Try
        End Function
#End Region

        Private Sub btnDevolutions_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
            'DepositDevolution()
            'SearchTopTen()
            'Call ListGrilla()
        End Sub

        Private Sub SearchTopTen()
            Dim objSearch As New Treasury.Treasury.clsDeposits
            Try
                objSearch.UdlFileName = gstrBackOfficeUDLName

                objSearch.ID = 3
                objSearch.TravelAgencyBranchID = gintTravelAgencyBranchID
                objSearch.AccountingDocumentID = 4
                objSearch.DocumentNumber = 0

                objSearch.InitialDate = DateAdd(DateInterval.Day, -1, Date.Now)
                objSearch.FinalDate = DateAdd(DateInterval.Day, 1, Date.Now)

                If objSearch.Search.Tables.Count > 0 Then
                    StylesDeposits(objSearch.Search)
                End If
            Catch ex As Exception
                MsgBox(ex.ToString)
            Finally
                objSearch = Nothing
            End Try
        End Sub

        'Private Sub frmDepositToCustomer_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        '    Call gTlbRestoreToolBarState(Me.Name)
        'End Sub

        'Private Sub frmDepositToCustomer_Deactivate(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Deactivate
        '    Call gTlbActivateNavigation()
        '    Call gTlbActivatedEdition()
        'End Sub

#Region "DEPOSIT APPLICATION"
        Private Sub btnApplyDeposit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnApplyDeposit.Click
            If IsNothing(grdGrilla.DataSource) = False Then

                mblnAplica = True

                mintDepositID = CType(grdGrilla.Item(grdGrilla.CurrentCell.RowNumber, 0), Integer)

                If LoadThirdPartyDeposit(mintDepositID) = False Then
                    Exit Sub
                End If

                If VerifyIfCustomerWihtBills(mintCustomerID) = True Then
                    MsgBox("¡El cliente no tiene facturas pendientes de pago!")
                Else
                    ResetDepositApplication()
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                    Call gTlbSaveToolBarState(Me.Name)
                    CreateInvoiceDataset()

                    Me.txtCustomerN.Text = Me.txtIdentification.Text
                    Me.txtNumber.Text = mintDepositID.ToString

                    Try
                        mintRCDepositNumber = LoadDeposit(mintDepositID)

                    Catch ex As Exception
                        MsgBox("¡Imposible cargar el deposito!")
                    End Try

                    If Not String.IsNullOrEmpty(mintRCDepositNumber.ToString) Then
                        Me.tabListDetail.SelectedTab = Me.TabApply
                        Me.TabDetail.Enabled = False
                        Me.TabApply.Enabled = True
                        Me.txtRCNumber.Text = mintRCDepositNumber.ToString

                    End If
                End If
            End If
        End Sub

        Private Function LoadThirdPartyDeposit(ByVal mintDepositID As Integer) As Boolean
            Dim objTreasury As New Treasury.Treasury.clsDeposits

            Try
                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.ID = mintDepositID
                objTreasury.TravelAgencyBranchID = gintTravelAgencyBranchID

                With objTreasury
                    .LoadDeposit()
                    'Me.txtIdentification.Text 
                    Me.lblCustomerName.Text = .ThirdPartyName
                    mintThirdpartyID = .ThirdPartyID

                    Me.txtBalance.Text = .DepositSaldo.ToString
                    Me.txtRCNumber.Text = .DocumentNumber
                    Me.TxtTRMApply.Text = .TRM


                    If .DocumentStateID = 2 Then
                        MsgBox("¡El documento ya se encuentra anulado!")
                        Return False
                        Exit Function
                    End If

                    If .DepositSaldo <= 0 Then
                        MsgBox("¡El documento no tiene saldo para devolver!")
                        Return False
                        Exit Function
                    End If

                    mstrRC = .DocumentNumber
                End With

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objTreasury = Nothing
            End Try

            Return True
        End Function


        Private Function LoadDeposit(ByVal intDepositID As Integer) As String
            Dim objTreasury As New Treasury.Treasury.clsDeposits
            Dim intRC As String

            Try
                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.ID = intDepositID
                objTreasury.TravelAgencyBranchID = gintTravelAgencyBranchID

                With objTreasury
                    .LoadDeposit()
                    Me.txtCustomerN.Text = .ThirdPartyName

                    mstrCoinIATACode = .DepositCoinIATACode

                    If .DepositSaldo = 0 Then
                        MsgBox("¡El deposito no tiene saldo!")
                        Exit Function
                    Else
                        Me.txtBalance.Text = .DepositSaldo.ToString
                    End If

                    Me.txtRCNumber.Text = .DocumentNumber
                    Me.TxtTRMApply.Text = .TRM

                    If .DocumentStateID = 2 Then
                        MsgBox("¡El Deposito se encuentra anulado!")
                        Exit Function
                    End If

                    'intRC = CType(.DocumentNumber, Integer)
                    intRC = .DocumentNumber
                End With

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objTreasury = Nothing
            End Try
            Return intRC
        End Function

        Private Sub btnBills_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnBills.Click
            If Me.TxtTRMApply.Text = "" Then
                MsgBox("Por favor Ingrese la tasa de cambio")
                Exit Sub
            Else
                AddBill()
            End If

        End Sub

        Private Sub AddBill()
            If mintThirdpartyID > 0 Then
                Dim ValueDeposit As Decimal
                ValueDeposit = txtBalance.Text
                Dim objNewForm As New frmDepositBills
                objNewForm.Invoice = mdsInvoice 'mdsInvoicewithBalance
                objNewForm.InvoicewithBalance = mdsInvoicewithBalance
                objNewForm.CustomerName = Me.txtCustomerN.Text '& " " & Me.txtLastname.Text
                objNewForm.ThirdPartyID = mintThirdpartyID
                objNewForm.TRM = Me.TxtTRMApply.Text


                'objNewForm.mdatRCDate = CDate(grdGrilla.Item(grdGrilla.CurrentCell.RowNumber, 1))
                objNewForm.mdatRCDate = Now() ' permite seleccionar facturas sin importar la fecha del deposito
                objNewForm.mstrCoinIata = CStr(grdGrilla.Item(grdGrilla.CurrentCell.RowNumber, 7))

                objNewForm.mdecDepositValue = txtBalance.Text
                objNewForm.Customerid = mintCustomerID

                objNewForm.ShowDialog()
                mdsInvoice = objNewForm.Invoice
                mdsInvoicewithBalance = objNewForm.InvoicewithBalance
                Call ListBillsToPay()
                mdecTotalBilling = objNewForm.TotalBilling

                If mdecTotalBilling > 0 Then
                    txtTotalBills.Text = mdecTotalBilling.ToString
                Else
                    txtTotalBills.Text = 0
                End If

                TotalBills()

                If CType(txtBalance.Text, Decimal) < CType(txtTotalBills.Text, Decimal) Then
                    MsgBox("¡El saldo es inferior al valor aplicado!")
                    'CreateInvoiceDataset()
                    'TotalBills()
                    Exit Sub
                End If
                objNewForm = Nothing
            Else
                MsgBox("¡Debe seleccionar un cliente!")
            End If
        End Sub

        'Private Sub AddBill1()
        '  If mintThirdpartyID > 0 Then
        '    If VerifyIfCustomerWihtBills(mintThirdpartyID) = True Then
        '      MsgBox("¡El Cliente seleccionado no tiene facturas pendientes de pago con la moneda seleccionada!")
        '    Else
        '      Dim objNewForm As New frmCustomerBills
        '      objNewForm.Invoice = mdsInvoice 'mdsInvoicewithBalance
        '      objNewForm.InvoicewithBalance = mdsInvoicewithBalance
        '      objNewForm.CustomerName = Me.txtFirstName.Text & " " & Me.txtLastname.Text
        '      objNewForm.ThirdPartyID = mintThirdpartyID
        '      objNewForm.mdatRCDate = Me.dtmDate.Value
        '      objNewForm.mstrCoinIata = Me.cboListCoins.SelectedValue
        '      objNewForm.Customerid = mintCustomerID
        '      objNewForm.ShowDialog()
        '      mdsInvoice = objNewForm.Invoice
        '      mdsInvoicewithBalance = objNewForm.InvoicewithBalance
        '      Call ListBillsToPay()
        '      Call TotalBills()
        '      mdecTotalBilling = objNewForm.TotalBilling
        '      txtTotalBills.Text = mdecTotalBilling.ToString
        '      objNewForm = Nothing
        '    End If
        '  Else
        '    MsgBox("¡Debe seleccionar un cliente!")
        '  End If
        'End Sub



        Private Sub CreateInvoiceDataset()
            Dim objInvoice As New Treasury.clsCreateTreassuryDatasets
            mdsInvoice = objInvoice.CreateInvoiceDatasetRC
            mdsInvoicewithBalance = objInvoice.CreateInvoiceDataset
            objInvoice = Nothing
        End Sub

        Private Function ListBillsToPay(Optional ByVal strName As String = "")
            Dim dsDataSet As New DataSet
            Dim intIndex As Integer
            Dim drRow As DataRow

            If mintThirdpartyID > 0 Then
                If IsNothing(mdsInvoice) = False Then
                    Me.dtGridInvoice.DataSource = mdsInvoice.Tables(0)
                    Me.dtGridInvoice.Refresh()
                    StyleInvoices()
                End If
            End If
        End Function

        Private Sub StyleInvoices()
            dtGridInvoice.DataSource = mdsInvoice.Tables(0)
            dtGridInvoice.Refresh()
            dtGridInvoice.TableStyles(0).MappingName = mdsInvoice.Tables(0).TableName

            dtGridInvoice.TableStyles(0).GridColumnStyles(0).MappingName = "InvoiceNumber"
            If CStr(grdGrilla.Item(grdGrilla.CurrentCell.RowNumber, 7)) = "COP" Then
                dtGridInvoice.TableStyles(0).GridColumnStyles(1).MappingName = "ValorAplicadoCOP"
            Else
                dtGridInvoice.TableStyles(0).GridColumnStyles(1).MappingName = "ValorAplicadoUSD"
            End If
            'dtGridInvoice.TableStyles(0).GridColumnStyles(1).MappingName = "ValorAplicado"
            dtGridInvoice.TableStyles(0).GridColumnStyles(2).MappingName = "Pesos"
            'dtGridInvoice.TableStyles(0).GridColumnStyles(3).MappingName = "coinIATACode"
            'dtGridInvoice.TableStyles(0).GridColumnStyles(4).MappingName = "TravelAgencyBranchName"


            'dtGridInvoice.TableStyles(0).GridColumnStyles(0).MappingName = "InvoiceNumber"
            'dtGridInvoice.TableStyles(0).GridColumnStyles(1).MappingName = "BalanceValue"
            'dtGridInvoice.TableStyles(0).GridColumnStyles(2).MappingName = "ValorAplicado"

        End Sub

        Private Sub TotalBills()
            Dim intIndex As Integer
            Dim decSumValueToPay As Decimal = 0.0
            For intIndex = 0 To mdsInvoice.Tables(0).Rows.Count - 1
                If CStr(grdGrilla.Item(grdGrilla.CurrentCell.RowNumber, 7)) = "COP" Then
                    decSumValueToPay = decSumValueToPay + CType(mdsInvoice.Tables(0).Rows(intIndex).Item("ValorAplicadoCOP"), Decimal)
                Else
                    decSumValueToPay = decSumValueToPay + CType(mdsInvoice.Tables(0).Rows(intIndex).Item("ValorAplicadoUSD"), Decimal)
                End If
            Next

            Me.txtTotalBills.Text = decSumValueToPay.ToString
            'mdecTotalBills = decSumValueToPay.ToString

        End Sub
        'Private Sub TotalBills()
        '    Dim intIndex As Integer
        '    Dim decSumValueToPay As Decimal = 0.0
        '    For intIndex = 0 To mdsInvoice.Tables(0).Rows.Count - 1
        '        decSumValueToPay = decSumValueToPay + CType(mdsInvoice.Tables(0).Rows(intIndex).Item("ValorAplicado"), Decimal)
        '    Next
        '    Me.txtTotalBills.Text = Format(decSumValueToPay, "###,###,##0.00")
        '    'mdecTotalBills = decSumValueToPay.ToString
        'End Sub

        Public Function VerifyIfCustomerWihtBills1(ByVal intCustomerID As Integer) As Boolean
            Dim blnVerify As Boolean = False
            Dim objCustomerRC As New Treasury.clsRC
            objCustomerRC.ThirdPartyID = mintThirdpartyID
            objCustomerRC.TravelAgencyBranchID = gintTravelAgencyBranchID
            objCustomerRC.UdlFileName = gstrBackOfficeUDLName

            objCustomerRC.LoadInvoicesWithBalance()

            If objCustomerRC.LoadInvoicesWithBalance.Tables(0).Rows.Count = 0 Then
                blnVerify = True
            End If

            Return blnVerify
        End Function

        Public Function VerifyIfCustomerWihtBills(ByVal intThirdPartyID As Integer) As Boolean
            Dim blnVerify As Boolean = False
            Dim objCustomerRC As New Treasury.clsRC
            objCustomerRC.ThirdPartyID = mintThirdpartyID
            objCustomerRC.TravelAgencyBranchID = gintTravelAgencyBranchID
            'objCustomerRC.RCDate = CDate(grdGrilla.Item(grdGrilla.CurrentCell.RowNumber, 1))
            objCustomerRC.RCDate = Now() ' permite seleccionar facturas sin importar la fecha del deposito
            objCustomerRC.CoinIATACode = CStr(grdGrilla.Item(grdGrilla.CurrentCell.RowNumber, 7))
            objCustomerRC.UdlFileName = gstrBackOfficeUDLName
            If Me.mintDocChooseID = 4 Then
                objCustomerRC.TRM = CDec(grdGrilla.Item(grdGrilla.CurrentCell.RowNumber, 11))
            ElseIf Me.mintDocChooseID = 3 Then
                objCustomerRC.TRM = objCustomerRC.LoadTRMfromDCN(mintThirdpartyID, grdGrilla.Item(grdGrilla.CurrentCell.RowNumber, 8), 3, gintTravelAgencyBranchID)
            End If




            mdsInvoicewithBalance = objCustomerRC.LoadInvoicesWithBalancePerDate

            If IsNothing(mdsInvoicewithBalance) = False Then
                If mdsInvoicewithBalance.Tables(0).Rows.Count = 0 Then
                    blnVerify = True
                End If
            End If

            Return blnVerify
        End Function

        Private Sub SaveDepositApplication()
            Dim objTreasury As New Treasury.Treasury.clsDeposits
            If mintThirdpartyID > 0 Then
                If ValidateApplication() = True Then
                    If ClosingCOntable(Now) = True Then
                        Try
                            objTreasury.UdlFileName = gstrBackOfficeUDLName
                            'objTreasury.DocumentNumber = mintRCDepositNumber
                            'objTreasury.DocumentNumber = CType(dtGridInvoice.Item(dtGridInvoice.CurrentCell.RowNumber, 0), Integer)
                            'DT 16/02/2006 Se modifico para que tomara el numero del recibo
                            objTreasury.DocumentNumber = Me.txtRCNumber.Text
                            objTreasury.TravelAgencyBranchID = gintTravelAgencyBranchID
                            objTreasury.ThirdPartyDepositID = mintDepositID
                            objTreasury.Value = CType(Me.txtTotalBills.Text, Decimal)
                            objTreasury.ThirdPartyID = mintThirdpartyID
                            objTreasury.ConceptID = 33
                            objTreasury.DepositCoinIATACode = mstrCoinIATACode
                            objTreasury.Invoices = mdsInvoice
                            objTreasury.TRMAForApply = CType(Me.TxtTRMApply.Text, Decimal)
                            objTreasury.SaveDepositApplication(gstrUsuario)
                            mintDocumentNumber = objTreasury.DocumentNumber

                            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
                            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
                            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
                            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
                            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)

                            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)

                            gTlbSaveToolBarState(Me.Name)
                            Me.tabListDetail.SelectedTab = Me.TabList
                            Me.TabDetail.Enabled = False
                            Me.TabApply.Enabled = False

                            If MsgBox("La aplicación del deposito, con recibo de caja número: " & mintRCDepositNumber.ToString & ", ha sido guardada!, ¿desea imprimir los movimientos?", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
                                PrintMovements(mintDepositID)
                            End If

                            Call ResetDepositApplication()

                        Catch ex As Exception
                            MessageBox.Show(ex.Message, Me.Text)
                        Finally
                            objTreasury = Nothing
                        End Try
                    Else
                        MessageBox.Show("Fecha de Aplicación Depósito menor a la fecha de Cierre Contable", "Depósitos Cliente", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    End If
                End If
            Else
                MsgBox("Debe seleccionar un cliente")
                Exit Sub
            End If
        End Sub



        Private Function ValidateApplication() As Boolean
            Dim blnValidate As Boolean = True

            If mintThirdpartyID > 0 Then
                If mdsInvoice.Tables(0).Rows.Count = 0 Then
                    MsgBox("¡Debe seleccionar facturas a cancelar!")
                    blnValidate = False
                    Exit Function
                End If

                If CType(txtTotalBills.Text, Decimal) = 0 Then
                    MsgBox("¡Debe seleccionar facturas a cancelar!")
                    blnValidate = False
                    Exit Function
                End If

                If CType(Me.txtTotalBills.Text, Decimal) > CType(Me.txtBalance.Text, Decimal) Then
                    MsgBox("¡Saldo inferior al pago!")
                    blnValidate = False
                    Exit Function
                End If

                If Me.TxtTRMApply.Text = "" Then
                    MsgBox("¡Por favor ingrese el valor de la TRM!")
                    blnValidate = False
                    Exit Function
                End If
            End If
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)

            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            Return blnValidate
        End Function
        Private Sub btnSearchAgain_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSearchAgain.Click
            SearchCustomer()
        End Sub

        Private Sub ResetDepositApplication()
            Me.txtCustomerN.Text = ""
            Me.txtRCNumber.Text = ""
            Me.txtNumber.Text = ""
            Me.TxtTRMApply.Text = ""
            Me.txtBalance.Text = 0.0
            Me.txtTotalBills.Text = 0.0
            CreateInvoiceDataset()

            ListBillsToPay()
            Me.dtGridInvoice.Refresh()
            Me.grdGrilla.Refresh()
        End Sub

        Private Sub PrintMovements(ByVal intDepositID As Integer)
            Dim rptReport As New Integra_Report.Integra_report.ReportDocument
            Dim oCrParam As New CrystalDecisions.Shared.ParameterField
            Dim oStringBuilder As New System.Text.StringBuilder
            Dim MyTable As CrystalDecisions.CrystalReports.Engine.Table
            Dim myLogin As CrystalDecisions.Shared.TableLogOnInfo

            Try
                rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Treasury\MovementsOfCustomerDeposits.rpt")
                rptReport.SetParameterValue("intDepositID", intDepositID)


                'gstrDBPassword, gstrDBUser, gstrDBName, gstrDBServerName  estas variables se cargan al inicio del sistema.
                For Each MyTable In rptReport.Database.Tables
                    myLogin = MyTable.LogOnInfo
                    myLogin.ConnectionInfo.Password = Trim(gstrDBPassword)
                    myLogin.ConnectionInfo.UserID = Trim(gstrDBUser)
                    ' myLogin.ConnectionInfo.DatabaseName = Trim(gstrDBName) 'Si se quiere colocar el nombre de la base de datos
                    ' myLogin.ConnectionInfo.ServerName = Trim(gstrDBServerName)  'Si se quiere colocar el nombre del servidor 
                    MyTable.ApplyLogOnInfo(myLogin)
                Next

            Catch ex As Exception
                MessageBox.Show("Imposible Generar Reporte", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try

            Dim objfrmReportView As frmReportView
            objfrmReportView = New frmReportView
            'objfrmReportView.MdiParent = Me.MdiParent
            objfrmReportView.Source = rptReport
            objfrmReportView.EnableOnlyPdf = True
            ' 'objfrmReportView.crvReportView.RefreshReport()
            objfrmReportView.Show()
        End Sub
        Private Sub btnSaveApplication_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSaveApplication.Click

            Dim objTreasury As New Treasury.Treasury.clsDeposits
            objTreasury.UdlFileName = gstrBackOfficeUDLName
            objTreasury.ID = mintDepositID
            objTreasury.TravelAgencyBranchID = gintTravelAgencyBranchID

            With objTreasury
                .LoadDeposit()
                mstrRC = CType(.DepositSaldo, Integer)
                If CType(txtTotalBills.Text, Integer) > mstrRC Then
                    MsgBox("!El valor del abono es mayor al saldo del Depósito!" & vbNewLine &
                          "!El saldo cambio despues de aplicar las facturas de esta pantalla!")
                    Exit Sub
                End If
                mstrRC = CType(.DepositSaldo, Integer)
            End With


            Call SaveDepositApplication()
        End Sub

        Private Sub btnCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancel.Click
            ResetDepositApplication()
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)

            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)

            gTlbSaveToolBarState(Me.Name)
            Call ListGrilla()
            Me.tabListDetail.SelectedTab = Me.TabList
            Me.TabDetail.Enabled = False
            Me.TabApply.Enabled = False
        End Sub
#End Region

        Private Sub txtValue_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtValue.KeyPress
            Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
            KeyAscii = CShort(gSingleNumbers(KeyAscii))
            If KeyAscii = 0 Then
                e.Handled = True
            End If
        End Sub

        Private Sub btnPrintMOvements_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        End Sub

#Region "TRM"
        Private Sub txtTRM_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtTRM.KeyPress
            Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
            KeyAscii = CShort(gSingleNumbers(KeyAscii))
            If KeyAscii = 0 Then
                e.Handled = True
            End If
        End Sub


        Private Function LoadLocalCoin() As String
            Dim objTreasury As New TreasuryAccounts.clsTreasuryAccounts

            Try
                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.AgencyBranchID = gintTravelAgencyBranchID
                objTreasury.LoadLocalCoin()

                Return objTreasury.CoinIATACode

            Catch ex As Exception
                MsgBox(ex.Message) '"!No se pudo cargar la moneda local¡"
            Finally
                objTreasury = Nothing
            End Try
        End Function

        Private Sub LoadTRM()
            Dim objTreasury As New TreasuryAccounts.clsTreasuryAccounts

            '  Try
            'objTreasury.UdlFileName = gstrBackOfficeUDLName
            'objTreasury.AgencyBranchID = gintTravelAgencyBranchID
            'objTreasury.BankID = ReturnBankID(Me.cboCashAccountNumber.SelectedValue)
            'objTreasury.Number = ReturnAccountNumber(Me.cboCashAccountNumber.SelectedValue)
            'objTreasury.LoadAccountCoin()
            'strCoinIATACode = objTreasury.CoinIATACode

            'Catch ex As Exception
            '    MsgBox("!No se pudo cargar la moneda de la cuenta¡")
            'End Try

            'If mstrLocalCoin <> strCoinIATACode Then
            'Me.txtTRM.Enabled = False
            ' Me.txtTRM.Text = 0.0
            '    Else

            Try
                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.AgencyBranchID = gintTravelAgencyBranchID
                objTreasury.CoinIATACode = mstrCoin
                objTreasury.LoadTRM()

                If (objTreasury.TRM) > 0 Then
                    Me.txtTRM.Text = Format(objTreasury.TRM, "###,###,###.00")
                Else
                    Me.txtTRM.Text = 0.0
                End If

            Catch ex As Exception
                MsgBox(ex.Message) '"!No se pudo cargar el TRM para hoy¡"
            Finally
                objTreasury = Nothing
            End Try

            'End If
        End Sub

#End Region

        Private Sub cboAccountNumber_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
            Call LoadTRM()
        End Sub

        Private Sub tabListDetail_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles tabListDetail.Click
            If Me.tabListDetail.SelectedTab Is Me.TabApply Then
                Me.TabApply.Enabled = False
            End If
            If Me.tabListDetail.SelectedTab Is Me.TabDetail Then
                Me.grdPayment.DataSource = Nothing
                Me.grdPayment.Refresh()
                Me.grdPayment.Enabled = True
            End If
        End Sub
#Region "DATASETS"
        Private Sub CreatePaymentMethods()
            Dim objPaymentMethods As New Treasury.clsCreateTreassuryDatasets
            mdsPaymentDetail = objPaymentMethods.CreatePaymentMethods
            objPaymentMethods = Nothing
        End Sub
#End Region

        Private Sub txtValueToPay_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtValueToPay.KeyPress
            Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
            KeyAscii = CShort(gSingleNumbers(KeyAscii))
            If KeyAscii = 0 Then
                e.Handled = True
            End If
        End Sub

        Private Sub SaveNewDeposito()
            Dim objTreasury As New Treasury.Treasury.clsDeposits

            If mintThirdpartyID > 0 Then
                If ValidateItems() = True And ComparePaymentsToTotal() = True Then
                    If ClosingCOntable(Now) = True Then
                        Try
                            objTreasury.UdlFileName = gstrBackOfficeUDLName
                            objTreasury.AccountingDocumentID = 4
                            objTreasury.TravelAgencyBranchID = gintTravelAgencyBranchID
                            objTreasury.Value = Me.txtValue.Text
                            objTreasury.ThirdPartyID = mintThirdpartyID
                            objTreasury.TreasuryTransactionTypeID = 5 'Deposito a Clientes
                            objTreasury.ConceptID = mintConceptID
                            objTreasury.PaymentMethodID = 2
                            'objTreasury.AuthorizationCode = ""
                            objTreasury.AuthorizationCode = Me.txtVoucher.Text
                            objTreasury.DocumentTypeID = 4
                            objTreasury.DepositCoinIATACode = ReturnCoinIATACode(Me.cboCashAccountNumber.Text)
                            objTreasury.BankID = ReturnBankID(Me.cboCashAccountNumber.SelectedValue)
                            objTreasury.AccountNumber = ReturnAccountNumber(cboCashAccountNumber.SelectedValue)
                            objTreasury.CompanyID = gintCompanyID
                            objTreasury.TRM = CType(txtTRM.Text, Decimal)
                            objTreasury.PaymentDetail = mdsPaymentDetail
                            objTreasury.Observation = Me.txtObservation.Text
                            objTreasury.InitialDate = Me.dtmDate.Value

                            ''Consecutivo Manual
                            objTreasury.DocumentNumber = NumeracionManual()

                            objTreasury.Save(gstrUsuario)
                            mintDocumentNumber = objTreasury.DocumentNumber
                            Call ResetControls()
                            Call ListGrilla()

                            Me.tabListDetail.SelectedTab = Me.TabList
                            Me.TabDetail.Enabled = False

                            If MsgBox("El deposito ha sido guardado desea imprimir el recibo número: " & mintDocumentNumber.ToString, MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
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
                                RCNumber = mintDocumentNumber.ToString
                                ofrmPrintRC = New FrmPrintRCRange

                                With ofrmPrintRC
                                    .InitialNumber = RCNumber
                                    .txtFromNumber.ReadOnly = True
                                    .EndNumber = RCNumber
                                    .txttoNumber.ReadOnly = True
                                End With

                                ofrmPrintRC.Refresh()
                                ofrmPrintRC.ShowDialog()

                                If ofrmPrintRC.Ok Then
                                    Dim Report = ofrmPrintRC.Report
                                    PrintReport(RCNumber, RCNumber, ImpOrg, Report)
                                End If



                                'aca(fue)
                            End If

                            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
                            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
                            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
                            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
                            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)

                            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)

                            gTlbSaveToolBarState(Me.Name)
                        Catch ex As Exception
                            MessageBox.Show(ex.Message, Me.Text)
                        Finally
                            objTreasury = Nothing
                        End Try
                    Else
                        MessageBox.Show("Fecha de Depósito menor a la fecha de Cierre Contable", "Depósitos Cliente", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    End If
                End If
            Else
                MsgBox("Debe seleccionar un cliente")
            End If
        End Sub

        Private Function NumeracionManual() As String
            'verificamos si la numeración es manual

            Dim objAccountingDocuments As New AccountingDocuments.clsConsecutiveOfDocuments

            objAccountingDocuments.UdlFileName = gstrBackOfficeUDLName
            objAccountingDocuments.TravelAgencyBranchID = gintTravelAgencyBranchID
            objAccountingDocuments.AccountingDocumentID = 4   '(Recibo de Caja)
            objAccountingDocuments.TravelAgencyBranchID = gintTravelAgencyBranchID

            Try
                objAccountingDocuments.Load()
                mblnNumeroManual = objAccountingDocuments.Manual
            Catch ex As Exception

                MessageBox.Show("Imposible validar el documento", "Recibo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Function
            End Try

            Dim strNumero As String = ""
            If mblnNumeroManual Then

                Dim message, title, defaultValue As String

                message = "Entre el número del Recibo"
                title = "Número"
                defaultValue = ""

                strNumero = InputBox(message, title, defaultValue)

                If Not IsNumeric(strNumero) Then  'que sea numerico
                    MsgBox("El número del egreso no puede contener caracteres")
                    Exit Function
                End If

                If Len(strNumero) = 0 Then
                    MsgBox("Debe digitar el número del Recibo")
                    Exit Function
                Else
                    Dim objDatabase As New DataBaseCompV2.clsDbOperation
                    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                    objDatabase.SPName = "sp_getNumero"
                    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
                    objParameters = New Collection

                    AddParameter("@intTravelAgencyBranchID", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)
                    AddParameter("@strNumero", DbType.String, strNumero, ParameterDirection.Input)
                    AddParameter("@intDocumento", DbType.Int32, 4, ParameterDirection.Input)
                    AddParameter("@blbEncontro", DbType.Byte, 0, ParameterDirection.InputOutput)

                    If objDatabase.ExecuteSP(objParameters) Then
                        Dim intEsta As Integer
                        intEsta = objParameters.Item(4).value()
                        If intEsta = 1 Then
                            MsgBox("El número del Recibo ya existe")
                            Exit Function
                        End If
                    End If
                End If
            End If
            ''''''''''''''  
            Dim intDN As Integer = 0
            If Len(strNumero) > 0 Then
                intDN = strNumero
            Else
                intDN = 0
            End If

            Return intDN
        End Function

        Private Function ClosingCOntable(ByVal dtDate As DateTime) As Boolean
            Dim objDateOfClosing As CountableMovement.clDateOfClosing
            Dim datClosingDate As DateTime

            objDateOfClosing = New CountableMovement.clDateOfClosing
            objDateOfClosing.udlFile = gstrBackOfficeUDLName
            objDateOfClosing.CompanyID = gintCompanyID

            Try
                objDateOfClosing.Load()
                datClosingDate = New Date(objDateOfClosing.Year, objDateOfClosing.Month, objDateOfClosing.Day)
                If DateDiff(DateInterval.Day, datClosingDate, dtDate) <= 0 Then
                    Return False
                Else
                    Return True
                End If
            Catch ex As Exception
                MessageBox.Show("Imposible traer fecha de Cierre", "Facturacion", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Finally
                objDateOfClosing = Nothing
            End Try
        End Function

        Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
            Dim oParam = New SqlClient.SqlParameter

            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)
        End Function

        Private Function VerifyIfDateClosed() As Boolean
            Dim objTreasury As New Treasury.clsClosing

            Try
                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.AgencyBranchID = gintTravelAgencyBranchID
                objTreasury.InitialDate = Me.dtmDate.Value
                objTreasury.AccountNumber = ReturnAccountNumber(Me.cboCashAccountNumber.Text)
                Return objTreasury.VerifyIFClosedByTime
            Catch ex As Exception
                MsgBox(ex.ToString)
            Finally
                objTreasury = Nothing
            End Try
        End Function

        Private Sub dtmDate_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dtmDate.ValueChanged
            If DateDiff(DateInterval.DayOfYear, Date.Today, Me.dtmDate.Value) < 0 Then
                If VerifyIfDateClosed() = True Then
                    MsgBox("No se puede realizar el recibo de caja para el día" & "  " & Me.dtmDate.Text & "  " & ". ¡Ya existe cierre de caja o contable!", MsgBoxStyle.Exclamation)
                    SetNewDate()
                End If
            End If
            VerifyBillsDate()
        End Sub

        Private Function SetNewDate()
            RemoveHandler dtmDate.ValueChanged, AddressOf dtmDate_ValueChanged

            Me.dtmDate.Value = New DateTime(Year(Date.Today), Month(Date.Today), Microsoft.VisualBasic.DateAndTime.Day(Date.Today))
            Me.dtmDate.Refresh()

            If DateDiff(DateInterval.DayOfYear, Date.Today, Me.dtmDate.Value) < 0 Then
                SetNewDate()
            End If
            AddHandler dtmDate.ValueChanged, AddressOf dtmDate_ValueChanged
        End Function

        Private Sub dtmDate_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles dtmDate.TextChanged
            mdtTime = Me.dtmDate.Value
        End Sub

        Private Function VerifyBillsDate()
            If Not IsNothing(mdsInvoice) = True Then
                If mdsInvoice.Tables(0).Rows.Count > 0 Then
                    If MsgBox("¡Si cambia la fecha del recibo debe seleccionar de nuevo las facturas!", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
                        Call CreateInvoiceDataset()
                        Call ListBillsToPay()

                        AddBill()
                    End If
                End If
            End If
        End Function

        Private Function AddTxParameterDec(ByVal Name As String, ByVal Type As System.Data.SqlDbType, ByVal size As Integer, ByVal Direction As Data.ParameterDirection,
                ByVal Pres As Byte, ByVal Scale As Byte)

            Dim oParam As New SqlClient.SqlParameter(Name, Type, size)
            oParam.Precision = Pres
            oParam.Scale = Scale
            oParam.Direction = Direction
            objParameters.Add(oParam)
        End Function

        Private Sub txtCustomer_Leave(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtIdentification.Leave
            LoadCustomer()
        End Sub

        Private Sub LoadCustomer()
            Dim intoldTP As Integer = 0
            intoldTP = mintThirdpartyID

            Dim objThridParty As New ThirdParties.clsThirdParties

            If Len(txtIdentification.Text) > 0 Then
                Try
                    With objThridParty
                        .UdlFileName = gstrBackOfficeUDLName
                        .DocumentNumber = txtIdentification.Text
                        .DocumentTypeID = 0
                        .LoadByDocumentNumber()

                        mintThirdpartyID = .ID
                        Me.lblCustomerName.Text = .FirstName & " " & .LastName
                        Me.txtIdentification.Text = .DocumentNumber

                        If mintThirdpartyID > 0 Then
                            'Me.mdsInvoice = Nothing
                            'If intoldTP <> mintThirdpartyID Then
                            '  Call RefrehsForm()
                            '  Call CustomerPayedRC()
                            '  Call ListBillsToPay()
                            'End If
                        Else
                            MsgBox("No se encontro el cliente con documento: " & Me.txtIdentification.Text)
                        End If

                    End With

                Catch ex As Exception
                    'Call RefrehsForm()
                    Call NewItem()
                    MessageBox.Show("Tercero no encontrado")
                Finally
                    objThridParty = Nothing
                End Try
            End If
        End Sub

        Private Sub SearchCustomer()
            Dim objSearch As New frmCustomerForDepositsSearch
            Try
                objSearch.ThirdPartyTypeID = 1
                objSearch.ShowDialog()

                If objSearch.OK = True Then
                    mintCustomerID = objSearch.CustomerID
                    objSearch.Customer.ID = mintCustomerID
                    objSearch.Customer.ThirdParty.DocumentNumber = ""
                    objSearch.Customer.Load()
                    mintThirdpartyID = objSearch.Customer.ThirdPartyID
                    Me.txtIdentification.Text = objSearch.Customer.ThirdParty.DocumentNumber
                    'Me.txtCustomer.Text = objSearch.ThirdPartyName
                    Me.lblCustomerName.Text = objSearch.Customer.ThirdParty.FirstName + Space(2) + objSearch.Customer.ThirdParty.LastName
                    Me.lblCustomerName.Visible = True
                    Me.txtCustomerN.Text = Me.txtIdentification.Text
                Else
                    mintCustomerID = 0
                    Me.txtIdentification.Text = ""
                    Exit Sub
                End If
            Catch ex As Exception
                MsgBox(ex.ToString)
            Finally
                objSearch = Nothing
            End Try
        End Sub

        Private Sub btnAnularAplicacion_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
            Call EditItem()
        End Sub

        Private Function EditItem() As Boolean
            If IsNothing(grdGrilla.DataSource) Then
                MessageBox.Show("No hay deposito seleccionado", "Depósitos de Clientes", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Function
            End If
            Dim dtRCDate As DateTime
            Call ListAccountNumber(False)
            mintDepositID = CType(grdGrilla.Item(grdGrilla.CurrentCell.RowNumber, 0), Integer)

            Dim objFrame As New frmViewDetail
            objFrame.DocumentNumber = CType(grdGrilla.Item(grdGrilla.CurrentCell.RowNumber, 8), Integer)
            objFrame.DepositID = mintDepositID
            objFrame.ShowDialog()
            Return True
        End Function


        Private Sub cmdPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdPrint.Click
            If IsNothing(grdGrilla.DataSource) = False Then
                mintDepositID = CType(grdGrilla.Item(grdGrilla.CurrentCell.RowNumber, 0), Integer)
                LoadThirdPartyDeposit(mintDepositID)
            End If

            If mintThirdpartyID > 0 Then
                Try
                    PrintMovements(CType(grdGrilla.Item(grdGrilla.CurrentCell.RowNumber, 0), Integer))
                Catch ex As Exception
                    MsgBox("¡Imposible cargar el deposito!")
                End Try
            Else
                MsgBox("¡Debe seleccionar un cliente!")
            End If
        End Sub

        Private Sub txtTRM_Enter(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtTRM.Enter
            If txtTRM.Text.Trim().Equals("0") Or txtTRM.Text.Trim().Equals(".00") Or txtTRM.Text.Trim().Equals("0.00") Then
                txtTRM.Text = ""
            End If
        End Sub
        Private Sub txtTRM_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtTRM.LostFocus
            If txtTRM.Text.Trim().Equals("") Then
                txtTRM.Text = "0.00"
            Else
                txtTRM.Text = Format(CDec(txtTRM.Text), "###,###,###.00") 'Modificacion rfa
            End If
        End Sub


        Private Sub txtValue_Enter(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtValue.Enter
            If txtValue.Text.Trim().Equals("0") Or txtValue.Text.Trim().Equals(".00") Or txtValue.Text.Trim().Equals("0.00") Then
                txtValue.Text = ""
            End If
        End Sub
        Private Sub txtValue_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtValue.LostFocus
            If txtValue.Text.Trim().Equals("") Then
                txtValue.Text = "0.00"
            End If
            txtValue.Text = Format(Val(txtValue.Text), "###,###,###.00") 'Modificacion rfa
            If Len(Me.txtValue.Text) > 0 Then
                Me.txtValueToPay.Text = Me.txtValue.Text
                mdecRemainningPayment = CDec(Me.txtValue.Text)
            End If

        End Sub
        Private Sub txtValueToPay_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtValueToPay.LostFocus
            If txtValueToPay.Text.Trim().Equals("") Then
                txtValueToPay.Text = "0.00"
            Else
                txtValueToPay.Text = Format(CDec(txtValueToPay.Text), "###,###,###.00") 'Modificacion rfa
            End If
        End Sub

        Private Sub txtValueToPay_Enter(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtValueToPay.Enter
            If txtValueToPay.Text.Trim().Equals("0") Or txtValueToPay.Text.Trim().Equals(".00") Or txtValueToPay.Text.Trim().Equals("0.00") Then
                txtValueToPay.Text = ""
            End If
        End Sub

        Private Sub btnExportar_Click(sender As System.Object, e As System.EventArgs) Handles btnExportar.Click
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
                        MessageBox.Show("Exportacion Completa", "Reportes", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    End If
                Else
                    Me.PrintViewer.ExportReport()
                End If
            Catch ex As Exception
                MessageBox.Show("Imposible Exportar Reporte", "Tesorería", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try
        End Sub

        Private Sub Button1_Click(sender As System.Object, e As System.EventArgs) Handles Button1.Click
            Dim PaperDefault As New PrintDocument
            Dim NamePaper As String
            Me.PrintDocument(Me.PrintViewer.ReportSource, PaperDefault.PrinterSettings.DefaultPageSettings.PaperSize.PaperName)
        End Sub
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
                    If MsgBox("No existe el papel definido para impresión, o este no esta como defecto " &
                        Chr(13) & "Puede que la impresion no coincida con el formato, Realmente desea imprimir al factura?", MsgBoxStyle.YesNo, "Papel No definido") = MsgBoxResult.Yes Then
                        report.PrintOptions.PrinterName = Print.PrintDefault
                        report.PrintToPrinter(Print.copias.Value, Print.Coll.Checked, Print.Init.Value, Print.End_.Value)
                    End If
                End If
            End If
        End Function
        Private Function PrintDocument(ByVal Report As ReportDocument)
            Dim MyTable As CrystalDecisions.CrystalReports.Engine.Table
            Dim myLogin As CrystalDecisions.Shared.TableLogOnInfo
            Dim PaperDefault As New PrintDocument
            Dim NamePaper As String
            Me.mintThirdpartyID = 0

            Me.PrintViewer.ReportSource = Report
            Me.PrintViewer.ParameterFieldInfo = Report.ParameterFields
            RemoveHandler tabListDetail.SelectedIndexChanged, AddressOf tabListDetail_SelectedIndexChanged
            Me.PrintViewer.DisplayToolbar = True
            Me.tabListDetail.SelectedTab = Me.TabView
            'AddHandler tabListDetail.SelectedIndexChanged, AddressOf tabListDetail_SelectedIndexChanged
            'Me.Refresh()
        End Function
        Private Function PrintReport(ByVal strInitialRC As String, ByVal strFinalRC As String, ByVal bOriginal As Boolean, Optional ByVal Report As String = "")
            Dim rptReport As New Integra_Report.Integra_report.ReportDocument
            Dim oCrParam As New CrystalDecisions.Shared.ParameterField
            Dim strReportPath As String
            Dim strReportName As String
            Dim objReportFormats As New ReportFormats.clsFormats
            Dim objfrmReportView As frmReportView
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
                poneCopia = 1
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
                    Me.PrintViewer.ParameterFieldInfo = rReport.ParameterFields
                    Me.PrintViewer.ReportSource = rReport


                    Me.PrintViewer.DisplayToolbar = True
                    Me.tabListDetail.SelectedTab = Me.TabView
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
                rptReport.SetParameterValue("@Manual", False)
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


    End Class
End Namespace

