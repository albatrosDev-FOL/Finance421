Imports DB_Component_V2
Imports System.Windows.Forms
Imports BackOffice.Backoffice
Imports System.IO

Namespace Treasury_IO
    Public Class frmPayments
        'Inherits IntegraMenuUserC.IntegraForm
        Inherits IntegraMenuUserC.ContainerUF

        Private objParameters As Collection

        '************VARIABLES DE IMPRESION********
        Private mstrReportName As String
        Private mdsDocumentNumber As DataSet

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
        Friend WithEvents tabDetail As System.Windows.Forms.TabPage
        Friend WithEvents lblBeneficiary As System.Windows.Forms.Label
        Friend WithEvents txtBeneficiary As System.Windows.Forms.TextBox
        Friend WithEvents grbOutCome As System.Windows.Forms.GroupBox
        Friend WithEvents lblAccountNumber As System.Windows.Forms.Label
        Friend WithEvents grdList As System.Windows.Forms.DataGrid
        Friend WithEvents cboListTreasuryAccounts As System.Windows.Forms.ComboBox
        Friend WithEvents cboListStockCheck As System.Windows.Forms.ComboBox
        Friend WithEvents cmdSearchThridParty As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents lblCheckNumber As System.Windows.Forms.Label
        Friend WithEvents Label4 As System.Windows.Forms.Label
        Friend WithEvents txtIdentification As System.Windows.Forms.TextBox
        Friend WithEvents lblCustomer As System.Windows.Forms.Label
        Friend WithEvents txtFirstName As System.Windows.Forms.TextBox
        Friend WithEvents btnRemove As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents DataGridTableStyle3 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents optCheck As System.Windows.Forms.RadioButton
        Friend WithEvents optChash As System.Windows.Forms.RadioButton
        Friend WithEvents btnAnullate As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtSaldo As System.Windows.Forms.TextBox
        Friend WithEvents lblBalance As System.Windows.Forms.Label
        Friend WithEvents btnBills As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtTotalBills As System.Windows.Forms.TextBox
        Friend WithEvents txtPaymentValue As System.Windows.Forms.TextBox
        Friend WithEvents txtTotalAmount As System.Windows.Forms.TextBox
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents lblTotalBills As System.Windows.Forms.Label
        Friend WithEvents dtGridInvoice As System.Windows.Forms.DataGrid
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents gbrButtons As System.Windows.Forms.GroupBox
        Friend WithEvents grdMovDocument As System.Windows.Forms.DataGrid
        Friend WithEvents DataGridTableStyle2 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn4 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn5 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn6 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn7 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn8 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn9 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn10 As System.Windows.Forms.DataGridTextBoxColumn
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
        Friend WithEvents lblValue As System.Windows.Forms.Label
        Friend WithEvents DataGridTableStyle4 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents btnAnnul As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents DataGridTextBoxColumn31 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn32 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn33 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn34 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn35 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn36 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents lblTRM As System.Windows.Forms.Label
        Friend WithEvents txtTRM As System.Windows.Forms.TextBox
        Friend WithEvents txtObservation As System.Windows.Forms.TextBox
        Friend WithEvents lblObservation As System.Windows.Forms.Label
        Friend WithEvents lblRCDate As System.Windows.Forms.Label
        Friend WithEvents dtmDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents dtpCheckDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents cmdPrint As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents DataGridTextBoxColumn37 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn38 As System.Windows.Forms.DataGridTextBoxColumn
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmPayments))
            Me.tabListDetail = New System.Windows.Forms.TabControl()
            Me.tabList = New System.Windows.Forms.TabPage()
            Me.cmdPrint = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.btnAnullate = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.grdList = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle3 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn31 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn32 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn33 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn34 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn35 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn36 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn37 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn38 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.btnAnnul = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.tabDetail = New System.Windows.Forms.TabPage()
            Me.gbrButtons = New System.Windows.Forms.GroupBox()
            Me.txtTotalBills = New System.Windows.Forms.TextBox()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.txtTotalAmount = New System.Windows.Forms.TextBox()
            Me.btnBills = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.lblTotalBills = New IntegraMenuUserC.uscLabel()
            Me.btnRemove = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.grbOutCome = New System.Windows.Forms.GroupBox()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.dtpCheckDate = New System.Windows.Forms.DateTimePicker()
            Me.lblRCDate = New IntegraMenuUserC.uscLabel()
            Me.dtmDate = New System.Windows.Forms.DateTimePicker()
            Me.lblTRM = New IntegraMenuUserC.uscLabel()
            Me.txtTRM = New System.Windows.Forms.TextBox()
            Me.txtObservation = New System.Windows.Forms.TextBox()
            Me.lblObservation = New IntegraMenuUserC.uscLabel()
            Me.lblValue = New IntegraMenuUserC.uscLabel()
            Me.txtPaymentValue = New System.Windows.Forms.TextBox()
            Me.lblBalance = New IntegraMenuUserC.uscLabel()
            Me.txtSaldo = New System.Windows.Forms.TextBox()
            Me.optCheck = New System.Windows.Forms.RadioButton()
            Me.optChash = New System.Windows.Forms.RadioButton()
            Me.Label4 = New IntegraMenuUserC.uscLabel()
            Me.txtIdentification = New System.Windows.Forms.TextBox()
            Me.lblCustomer = New IntegraMenuUserC.uscLabel()
            Me.txtFirstName = New System.Windows.Forms.TextBox()
            Me.lblCheckNumber = New IntegraMenuUserC.uscLabel()
            Me.cmdSearchThridParty = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.cboListStockCheck = New System.Windows.Forms.ComboBox()
            Me.cboListTreasuryAccounts = New System.Windows.Forms.ComboBox()
            Me.lblAccountNumber = New IntegraMenuUserC.uscLabel()
            Me.txtBeneficiary = New System.Windows.Forms.TextBox()
            Me.lblBeneficiary = New IntegraMenuUserC.uscLabel()
            Me.dtGridInvoice = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn28 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn29 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn30 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.grdMovDocument = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle4 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTableStyle2 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn5 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn6 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn7 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn8 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn9 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn10 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn11 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn12 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn13 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn14 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn15 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn16 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn17 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn18 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn19 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn20 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn21 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn22 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn23 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn24 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn25 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn26 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn27 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.tabListDetail.SuspendLayout()
            Me.tabList.SuspendLayout()
            CType(Me.grdList, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.tabDetail.SuspendLayout()
            Me.gbrButtons.SuspendLayout()
            Me.grbOutCome.SuspendLayout()
            CType(Me.dtGridInvoice, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.grdMovDocument, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.SuspendLayout()
            '
            'imageList1
            '
            'Me.imageList1.ImageStream = CType(resources.GetObject("imageList1.ImageStream"), System.Windows.Forms.ImageListStreamer)
            'Me.imageList1.Images.SetKeyName(0, "add.png")
            'Me.imageList1.Images.SetKeyName(1, "back.png")
            'Me.imageList1.Images.SetKeyName(2, "cancel.png")
            'Me.imageList1.Images.SetKeyName(3, "delete.png")
            'Me.imageList1.Images.SetKeyName(4, "edit.png")
            'Me.imageList1.Images.SetKeyName(5, "i.png")
            'Me.imageList1.Images.SetKeyName(6, "next.png")
            'Me.imageList1.Images.SetKeyName(7, "play.png")
            'Me.imageList1.Images.SetKeyName(8, "save.png")
            'Me.imageList1.Images.SetKeyName(9, "search.png")
            'Me.imageList1.Images.SetKeyName(10, "settings.png")
            '
            'tabListDetail
            '
            Me.tabListDetail.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.tabListDetail.Controls.Add(Me.tabList)
            Me.tabListDetail.Controls.Add(Me.tabDetail)
            Me.tabListDetail.Location = New System.Drawing.Point(0, 55)
            Me.tabListDetail.Multiline = True
            Me.tabListDetail.Name = "tabListDetail"
            Me.tabListDetail.SelectedIndex = 0
            Me.tabListDetail.Size = New System.Drawing.Size(670, 501)
            Me.tabListDetail.TabIndex = 0
            '
            'tabList
            '
            Me.tabList.Controls.Add(Me.cmdPrint)
            Me.tabList.Controls.Add(Me.btnAnullate)
            Me.tabList.Controls.Add(Me.grdList)
            Me.tabList.Controls.Add(Me.btnAnnul)
            Me.tabList.Location = New System.Drawing.Point(4, 22)
            Me.tabList.Name = "tabList"
            Me.tabList.Size = New System.Drawing.Size(662, 475)
            Me.tabList.TabIndex = 0
            Me.tabList.Text = "Lista"
            '
            'cmdPrint
            '
            Me.cmdPrint.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.cmdPrint.Image = CType(resources.GetObject("cmdPrint.Image"), System.Drawing.Image)
            Me.cmdPrint.Location = New System.Drawing.Point(618, 409)
            Me.cmdPrint.Name = "cmdPrint"
            Me.cmdPrint.Size = New System.Drawing.Size(36, 30)
            Me.cmdPrint.TabIndex = 3
            '
            'btnAnullate
            '
            Me.btnAnullate.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.btnAnullate.Location = New System.Drawing.Point(208, 501)
            Me.btnAnullate.Name = "btnAnullate"
            Me.btnAnullate.Size = New System.Drawing.Size(112, 10)
            Me.btnAnullate.TabIndex = 1
            Me.btnAnullate.Text = "Anular Agreso"
            '
            'grdList
            '
            Me.grdList.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.grdList.DataMember = ""
            Me.grdList.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdList.Location = New System.Drawing.Point(3, 3)
            Me.grdList.Name = "grdList"
            Me.grdList.Size = New System.Drawing.Size(656, 400)
            Me.grdList.TabIndex = 0
            Me.grdList.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle3})
            '
            'DataGridTableStyle3
            '
            Me.DataGridTableStyle3.DataGrid = Me.grdList
            Me.DataGridTableStyle3.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn31, Me.DataGridTextBoxColumn32, Me.DataGridTextBoxColumn33, Me.DataGridTextBoxColumn34, Me.DataGridTextBoxColumn35, Me.DataGridTextBoxColumn36, Me.DataGridTextBoxColumn37, Me.DataGridTextBoxColumn38})
            Me.DataGridTableStyle3.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.DataGridTableStyle3.ReadOnly = True
            '
            'DataGridTextBoxColumn31
            '
            Me.DataGridTextBoxColumn31.Format = ""
            Me.DataGridTextBoxColumn31.FormatInfo = Nothing
            Me.DataGridTextBoxColumn31.HeaderText = "Fecha"
            Me.DataGridTextBoxColumn31.ReadOnly = True
            Me.DataGridTextBoxColumn31.Width = 65
            '
            'DataGridTextBoxColumn32
            '
            Me.DataGridTextBoxColumn32.Format = ""
            Me.DataGridTextBoxColumn32.FormatInfo = Nothing
            Me.DataGridTextBoxColumn32.HeaderText = "Documento"
            Me.DataGridTextBoxColumn32.ReadOnly = True
            Me.DataGridTextBoxColumn32.Width = 70
            '
            'DataGridTextBoxColumn33
            '
            Me.DataGridTextBoxColumn33.Format = ""
            Me.DataGridTextBoxColumn33.FormatInfo = Nothing
            Me.DataGridTextBoxColumn33.HeaderText = "Banco"
            Me.DataGridTextBoxColumn33.ReadOnly = True
            Me.DataGridTextBoxColumn33.Width = 110
            '
            'DataGridTextBoxColumn34
            '
            Me.DataGridTextBoxColumn34.Format = ""
            Me.DataGridTextBoxColumn34.FormatInfo = Nothing
            Me.DataGridTextBoxColumn34.HeaderText = "Cuenta"
            Me.DataGridTextBoxColumn34.ReadOnly = True
            Me.DataGridTextBoxColumn34.Width = 120
            '
            'DataGridTextBoxColumn35
            '
            Me.DataGridTextBoxColumn35.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn35.Format = "###,###,###,###.0000"
            Me.DataGridTextBoxColumn35.FormatInfo = Nothing
            Me.DataGridTextBoxColumn35.HeaderText = "Valor"
            Me.DataGridTextBoxColumn35.ReadOnly = True
            Me.DataGridTextBoxColumn35.Width = 110
            '
            'DataGridTextBoxColumn36
            '
            Me.DataGridTextBoxColumn36.Format = ""
            Me.DataGridTextBoxColumn36.FormatInfo = Nothing
            Me.DataGridTextBoxColumn36.HeaderText = "Estado"
            Me.DataGridTextBoxColumn36.ReadOnly = True
            Me.DataGridTextBoxColumn36.Width = 65
            '
            'DataGridTextBoxColumn37
            '
            Me.DataGridTextBoxColumn37.Format = ""
            Me.DataGridTextBoxColumn37.FormatInfo = Nothing
            Me.DataGridTextBoxColumn37.HeaderText = "BankID"
            Me.DataGridTextBoxColumn37.ReadOnly = True
            Me.DataGridTextBoxColumn37.Width = 0
            '
            'DataGridTextBoxColumn38
            '
            Me.DataGridTextBoxColumn38.Format = ""
            Me.DataGridTextBoxColumn38.FormatInfo = Nothing
            Me.DataGridTextBoxColumn38.HeaderText = "Observación"
            Me.DataGridTextBoxColumn38.ReadOnly = True
            Me.DataGridTextBoxColumn38.Width = 150
            '
            'btnAnnul
            '
            Me.btnAnnul.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.btnAnnul.Location = New System.Drawing.Point(542, 445)
            Me.btnAnnul.Name = "btnAnnul"
            Me.btnAnnul.Size = New System.Drawing.Size(112, 22)
            Me.btnAnnul.TabIndex = 2
            Me.btnAnnul.Text = "Anular"
            '
            'tabDetail
            '
            Me.tabDetail.Controls.Add(Me.gbrButtons)
            Me.tabDetail.Controls.Add(Me.grbOutCome)
            Me.tabDetail.Controls.Add(Me.dtGridInvoice)
            Me.tabDetail.Controls.Add(Me.grdMovDocument)
            Me.tabDetail.Location = New System.Drawing.Point(4, 22)
            Me.tabDetail.Name = "tabDetail"
            Me.tabDetail.Size = New System.Drawing.Size(662, 475)
            Me.tabDetail.TabIndex = 1
            Me.tabDetail.Text = "Detalle"
            '
            'gbrButtons
            '
            Me.gbrButtons.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.gbrButtons.Controls.Add(Me.txtTotalBills)
            Me.gbrButtons.Controls.Add(Me.Label1)
            Me.gbrButtons.Controls.Add(Me.txtTotalAmount)
            Me.gbrButtons.Controls.Add(Me.btnBills)
            Me.gbrButtons.Controls.Add(Me.lblTotalBills)
            Me.gbrButtons.Controls.Add(Me.btnRemove)
            Me.gbrButtons.Location = New System.Drawing.Point(3, 407)
            Me.gbrButtons.Name = "gbrButtons"
            Me.gbrButtons.Size = New System.Drawing.Size(656, 65)
            Me.gbrButtons.TabIndex = 10002
            Me.gbrButtons.TabStop = False
            '
            'txtTotalBills
            '
            Me.txtTotalBills.Enabled = False
            Me.txtTotalBills.Location = New System.Drawing.Point(518, 13)
            Me.txtTotalBills.Name = "txtTotalBills"
            Me.txtTotalBills.Size = New System.Drawing.Size(128, 20)
            Me.txtTotalBills.TabIndex = 100053
            Me.txtTotalBills.TabStop = False
            Me.txtTotalBills.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'Label1
            '
            Me.Label1.AutoSize = True
            Me.Label1.Location = New System.Drawing.Point(437, 42)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(34, 13)
            Me.Label1.TabIndex = 100056
            Me.Label1.Text = "Total:"
            '
            'txtTotalAmount
            '
            Me.txtTotalAmount.Enabled = False
            Me.txtTotalAmount.Location = New System.Drawing.Point(518, 39)
            Me.txtTotalAmount.Name = "txtTotalAmount"
            Me.txtTotalAmount.Size = New System.Drawing.Size(128, 20)
            Me.txtTotalAmount.TabIndex = 100055
            Me.txtTotalAmount.TabStop = False
            Me.txtTotalAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'btnBills
            '
            Me.btnBills.Location = New System.Drawing.Point(16, 19)
            Me.btnBills.Name = "btnBills"
            Me.btnBills.Size = New System.Drawing.Size(120, 26)
            Me.btnBills.TabIndex = 15
            Me.btnBills.Text = "Agregar Facturas"
            '
            'lblTotalBills
            '
            Me.lblTotalBills.AutoSize = True
            Me.lblTotalBills.Location = New System.Drawing.Point(437, 16)
            Me.lblTotalBills.Name = "lblTotalBills"
            Me.lblTotalBills.Size = New System.Drawing.Size(78, 13)
            Me.lblTotalBills.TabIndex = 100052
            Me.lblTotalBills.Text = "Total Facturas:"
            '
            'btnRemove
            '
            Me.btnRemove.Location = New System.Drawing.Point(152, 18)
            Me.btnRemove.Name = "btnRemove"
            Me.btnRemove.Size = New System.Drawing.Size(120, 29)
            Me.btnRemove.TabIndex = 16
            Me.btnRemove.Text = "Contabilización"
            '
            'grbOutCome
            '
            Me.grbOutCome.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.grbOutCome.Controls.Add(Me.Label2)
            Me.grbOutCome.Controls.Add(Me.dtpCheckDate)
            Me.grbOutCome.Controls.Add(Me.lblRCDate)
            Me.grbOutCome.Controls.Add(Me.dtmDate)
            Me.grbOutCome.Controls.Add(Me.lblTRM)
            Me.grbOutCome.Controls.Add(Me.txtTRM)
            Me.grbOutCome.Controls.Add(Me.txtObservation)
            Me.grbOutCome.Controls.Add(Me.lblObservation)
            Me.grbOutCome.Controls.Add(Me.lblValue)
            Me.grbOutCome.Controls.Add(Me.txtPaymentValue)
            Me.grbOutCome.Controls.Add(Me.lblBalance)
            Me.grbOutCome.Controls.Add(Me.txtSaldo)
            Me.grbOutCome.Controls.Add(Me.optCheck)
            Me.grbOutCome.Controls.Add(Me.optChash)
            Me.grbOutCome.Controls.Add(Me.Label4)
            Me.grbOutCome.Controls.Add(Me.txtIdentification)
            Me.grbOutCome.Controls.Add(Me.lblCustomer)
            Me.grbOutCome.Controls.Add(Me.txtFirstName)
            Me.grbOutCome.Controls.Add(Me.lblCheckNumber)
            Me.grbOutCome.Controls.Add(Me.cmdSearchThridParty)
            Me.grbOutCome.Controls.Add(Me.cboListStockCheck)
            Me.grbOutCome.Controls.Add(Me.cboListTreasuryAccounts)
            Me.grbOutCome.Controls.Add(Me.lblAccountNumber)
            Me.grbOutCome.Controls.Add(Me.txtBeneficiary)
            Me.grbOutCome.Controls.Add(Me.lblBeneficiary)
            Me.grbOutCome.Location = New System.Drawing.Point(3, 3)
            Me.grbOutCome.Name = "grbOutCome"
            Me.grbOutCome.Size = New System.Drawing.Size(656, 203)
            Me.grbOutCome.TabIndex = 10001
            Me.grbOutCome.TabStop = False
            '
            'Label2
            '
            Me.Label2.AutoSize = True
            Me.Label2.Location = New System.Drawing.Point(366, 153)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(80, 13)
            Me.Label2.TabIndex = 3021
            Me.Label2.Text = "Fecha Cheque:"
            '
            'dtpCheckDate
            '
            Me.dtpCheckDate.CustomFormat = "dd/MM/yyyy"
            Me.dtpCheckDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpCheckDate.Location = New System.Drawing.Point(451, 147)
            Me.dtpCheckDate.Name = "dtpCheckDate"
            Me.dtpCheckDate.Size = New System.Drawing.Size(201, 20)
            Me.dtpCheckDate.TabIndex = 13
            '
            'lblRCDate
            '
            Me.lblRCDate.AutoSize = True
            Me.lblRCDate.Location = New System.Drawing.Point(406, 20)
            Me.lblRCDate.Name = "lblRCDate"
            Me.lblRCDate.Size = New System.Drawing.Size(40, 13)
            Me.lblRCDate.TabIndex = 3019
            Me.lblRCDate.Text = "Fecha:"
            '
            'dtmDate
            '
            Me.dtmDate.CustomFormat = "dd/MM/yyyy"
            Me.dtmDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtmDate.Location = New System.Drawing.Point(452, 17)
            Me.dtmDate.Name = "dtmDate"
            Me.dtmDate.Size = New System.Drawing.Size(200, 20)
            Me.dtmDate.TabIndex = 4
            '
            'lblTRM
            '
            Me.lblTRM.AutoSize = True
            Me.lblTRM.Location = New System.Drawing.Point(406, 46)
            Me.lblTRM.Name = "lblTRM"
            Me.lblTRM.Size = New System.Drawing.Size(34, 13)
            Me.lblTRM.TabIndex = 3017
            Me.lblTRM.Text = "TRM:"
            '
            'txtTRM
            '
            Me.txtTRM.Location = New System.Drawing.Point(452, 43)
            Me.txtTRM.MaxLength = 12
            Me.txtTRM.Name = "txtTRM"
            Me.txtTRM.Size = New System.Drawing.Size(200, 20)
            Me.txtTRM.TabIndex = 7
            Me.txtTRM.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'txtObservation
            '
            Me.txtObservation.Location = New System.Drawing.Point(115, 121)
            Me.txtObservation.MaxLength = 500
            Me.txtObservation.Name = "txtObservation"
            Me.txtObservation.Size = New System.Drawing.Size(242, 20)
            Me.txtObservation.TabIndex = 10
            '
            'lblObservation
            '
            Me.lblObservation.AutoSize = True
            Me.lblObservation.Location = New System.Drawing.Point(13, 124)
            Me.lblObservation.Name = "lblObservation"
            Me.lblObservation.Size = New System.Drawing.Size(70, 13)
            Me.lblObservation.TabIndex = 3015
            Me.lblObservation.Text = "Observación:"
            '
            'lblValue
            '
            Me.lblValue.AutoSize = True
            Me.lblValue.Location = New System.Drawing.Point(406, 98)
            Me.lblValue.Name = "lblValue"
            Me.lblValue.Size = New System.Drawing.Size(34, 13)
            Me.lblValue.TabIndex = 3011
            Me.lblValue.Text = "Valor:"
            '
            'txtPaymentValue
            '
            Me.txtPaymentValue.Enabled = False
            Me.txtPaymentValue.Location = New System.Drawing.Point(452, 95)
            Me.txtPaymentValue.MaxLength = 20
            Me.txtPaymentValue.Name = "txtPaymentValue"
            Me.txtPaymentValue.Size = New System.Drawing.Size(200, 20)
            Me.txtPaymentValue.TabIndex = 11
            Me.txtPaymentValue.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'lblBalance
            '
            Me.lblBalance.AutoSize = True
            Me.lblBalance.Location = New System.Drawing.Point(406, 72)
            Me.lblBalance.Name = "lblBalance"
            Me.lblBalance.Size = New System.Drawing.Size(37, 13)
            Me.lblBalance.TabIndex = 3009
            Me.lblBalance.Text = "Saldo:"
            '
            'txtSaldo
            '
            Me.txtSaldo.Enabled = False
            Me.txtSaldo.Location = New System.Drawing.Point(452, 69)
            Me.txtSaldo.MaxLength = 20
            Me.txtSaldo.Name = "txtSaldo"
            Me.txtSaldo.Size = New System.Drawing.Size(200, 20)
            Me.txtSaldo.TabIndex = 9
            Me.txtSaldo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'optCheck
            '
            Me.optCheck.Location = New System.Drawing.Point(115, 68)
            Me.optCheck.Name = "optCheck"
            Me.optCheck.Size = New System.Drawing.Size(62, 20)
            Me.optCheck.TabIndex = 5
            Me.optCheck.Text = "Cheque"
            '
            'optChash
            '
            Me.optChash.Location = New System.Drawing.Point(183, 68)
            Me.optChash.Name = "optChash"
            Me.optChash.Size = New System.Drawing.Size(104, 20)
            Me.optChash.TabIndex = 5
            Me.optChash.Text = "Efectivo"
            '
            'Label4
            '
            Me.Label4.AutoSize = True
            Me.Label4.Location = New System.Drawing.Point(13, 20)
            Me.Label4.Name = "Label4"
            Me.Label4.Size = New System.Drawing.Size(73, 13)
            Me.Label4.TabIndex = 3005
            Me.Label4.Text = "Identificación:"
            '
            'txtIdentification
            '
            Me.txtIdentification.Location = New System.Drawing.Point(115, 16)
            Me.txtIdentification.MaxLength = 20
            Me.txtIdentification.Name = "txtIdentification"
            Me.txtIdentification.Size = New System.Drawing.Size(125, 20)
            Me.txtIdentification.TabIndex = 1
            '
            'lblCustomer
            '
            Me.lblCustomer.AutoSize = True
            Me.lblCustomer.Location = New System.Drawing.Point(13, 46)
            Me.lblCustomer.Name = "lblCustomer"
            Me.lblCustomer.Size = New System.Drawing.Size(47, 13)
            Me.lblCustomer.TabIndex = 3004
            Me.lblCustomer.Text = "Nombre:"
            '
            'txtFirstName
            '
            Me.txtFirstName.Enabled = False
            Me.txtFirstName.Location = New System.Drawing.Point(115, 42)
            Me.txtFirstName.MaxLength = 50
            Me.txtFirstName.Name = "txtFirstName"
            Me.txtFirstName.Size = New System.Drawing.Size(240, 20)
            Me.txtFirstName.TabIndex = 3
            '
            'lblCheckNumber
            '
            Me.lblCheckNumber.AutoSize = True
            Me.lblCheckNumber.Location = New System.Drawing.Point(13, 150)
            Me.lblCheckNumber.Name = "lblCheckNumber"
            Me.lblCheckNumber.Size = New System.Drawing.Size(64, 13)
            Me.lblCheckNumber.TabIndex = 17
            Me.lblCheckNumber.Text = "Cheque No:"
            '
            'cmdSearchThridParty
            '
            Me.cmdSearchThridParty.Location = New System.Drawing.Point(246, 16)
            Me.cmdSearchThridParty.Name = "cmdSearchThridParty"
            Me.cmdSearchThridParty.Size = New System.Drawing.Size(26, 20)
            Me.cmdSearchThridParty.TabIndex = 2
            Me.cmdSearchThridParty.Text = "..."
            '
            'cboListStockCheck
            '
            Me.cboListStockCheck.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboListStockCheck.Enabled = False
            Me.cboListStockCheck.Location = New System.Drawing.Point(115, 147)
            Me.cboListStockCheck.Name = "cboListStockCheck"
            Me.cboListStockCheck.Size = New System.Drawing.Size(244, 21)
            Me.cboListStockCheck.TabIndex = 12
            '
            'cboListTreasuryAccounts
            '
            Me.cboListTreasuryAccounts.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboListTreasuryAccounts.Location = New System.Drawing.Point(115, 94)
            Me.cboListTreasuryAccounts.Name = "cboListTreasuryAccounts"
            Me.cboListTreasuryAccounts.Size = New System.Drawing.Size(243, 21)
            Me.cboListTreasuryAccounts.TabIndex = 8
            '
            'lblAccountNumber
            '
            Me.lblAccountNumber.AutoSize = True
            Me.lblAccountNumber.Location = New System.Drawing.Point(13, 97)
            Me.lblAccountNumber.Name = "lblAccountNumber"
            Me.lblAccountNumber.Size = New System.Drawing.Size(99, 13)
            Me.lblAccountNumber.TabIndex = 10
            Me.lblAccountNumber.Text = "Número de Cuenta:"
            '
            'txtBeneficiary
            '
            Me.txtBeneficiary.Enabled = False
            Me.txtBeneficiary.Location = New System.Drawing.Point(115, 174)
            Me.txtBeneficiary.MaxLength = 250
            Me.txtBeneficiary.Name = "txtBeneficiary"
            Me.txtBeneficiary.Size = New System.Drawing.Size(537, 20)
            Me.txtBeneficiary.TabIndex = 14
            '
            'lblBeneficiary
            '
            Me.lblBeneficiary.AutoSize = True
            Me.lblBeneficiary.Location = New System.Drawing.Point(13, 177)
            Me.lblBeneficiary.Name = "lblBeneficiary"
            Me.lblBeneficiary.Size = New System.Drawing.Size(65, 13)
            Me.lblBeneficiary.TabIndex = 0
            Me.lblBeneficiary.Text = "Beneficiario:"
            '
            'dtGridInvoice
            '
            Me.dtGridInvoice.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.dtGridInvoice.CaptionText = "Factura Seleccionada"
            Me.dtGridInvoice.DataMember = ""
            Me.dtGridInvoice.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.dtGridInvoice.Location = New System.Drawing.Point(3, 212)
            Me.dtGridInvoice.Name = "dtGridInvoice"
            Me.dtGridInvoice.ReadOnly = True
            Me.dtGridInvoice.Size = New System.Drawing.Size(656, 195)
            Me.dtGridInvoice.TabIndex = 100054
            Me.dtGridInvoice.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
            Me.dtGridInvoice.TabStop = False
            '
            'DataGridTableStyle1
            '
            Me.DataGridTableStyle1.DataGrid = Me.dtGridInvoice
            Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn28, Me.DataGridTextBoxColumn29, Me.DataGridTextBoxColumn30})
            Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn28
            '
            Me.DataGridTextBoxColumn28.Format = ""
            Me.DataGridTextBoxColumn28.FormatInfo = Nothing
            Me.DataGridTextBoxColumn28.HeaderText = "Factura"
            Me.DataGridTextBoxColumn28.Width = 120
            '
            'DataGridTextBoxColumn29
            '
            Me.DataGridTextBoxColumn29.Format = "###,###,###,###.0000"
            Me.DataGridTextBoxColumn29.FormatInfo = Nothing
            Me.DataGridTextBoxColumn29.HeaderText = "Saldo"
            Me.DataGridTextBoxColumn29.Width = 220
            '
            'DataGridTextBoxColumn30
            '
            Me.DataGridTextBoxColumn30.Format = "###,###,###,###.0000"
            Me.DataGridTextBoxColumn30.FormatInfo = Nothing
            Me.DataGridTextBoxColumn30.HeaderText = "Valor a Pagar"
            Me.DataGridTextBoxColumn30.Width = 220
            '
            'grdMovDocument
            '
            Me.grdMovDocument.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.grdMovDocument.CaptionText = "Asientos"
            Me.grdMovDocument.DataMember = ""
            Me.grdMovDocument.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdMovDocument.Location = New System.Drawing.Point(3, 212)
            Me.grdMovDocument.Name = "grdMovDocument"
            Me.grdMovDocument.ReadOnly = True
            Me.grdMovDocument.Size = New System.Drawing.Size(656, 107)
            Me.grdMovDocument.TabIndex = 100055
            Me.grdMovDocument.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle4, Me.DataGridTableStyle2})
            Me.grdMovDocument.TabStop = False
            '
            'DataGridTableStyle4
            '
            Me.DataGridTableStyle4.DataGrid = Me.grdMovDocument
            Me.DataGridTableStyle4.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTableStyle2
            '
            Me.DataGridTableStyle2.DataGrid = Me.grdMovDocument
            Me.DataGridTableStyle2.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn4, Me.DataGridTextBoxColumn5, Me.DataGridTextBoxColumn6, Me.DataGridTextBoxColumn7, Me.DataGridTextBoxColumn8, Me.DataGridTextBoxColumn9, Me.DataGridTextBoxColumn10, Me.DataGridTextBoxColumn11, Me.DataGridTextBoxColumn12, Me.DataGridTextBoxColumn13, Me.DataGridTextBoxColumn14, Me.DataGridTextBoxColumn15, Me.DataGridTextBoxColumn16, Me.DataGridTextBoxColumn17, Me.DataGridTextBoxColumn18, Me.DataGridTextBoxColumn19, Me.DataGridTextBoxColumn20, Me.DataGridTextBoxColumn21, Me.DataGridTextBoxColumn22, Me.DataGridTextBoxColumn23, Me.DataGridTextBoxColumn24, Me.DataGridTextBoxColumn25, Me.DataGridTextBoxColumn26, Me.DataGridTextBoxColumn27})
            Me.DataGridTableStyle2.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn4
            '
            Me.DataGridTextBoxColumn4.Format = ""
            Me.DataGridTextBoxColumn4.FormatInfo = Nothing
            Me.DataGridTextBoxColumn4.Width = 0
            '
            'DataGridTextBoxColumn5
            '
            Me.DataGridTextBoxColumn5.Format = ""
            Me.DataGridTextBoxColumn5.FormatInfo = Nothing
            Me.DataGridTextBoxColumn5.Width = 0
            '
            'DataGridTextBoxColumn6
            '
            Me.DataGridTextBoxColumn6.Format = ""
            Me.DataGridTextBoxColumn6.FormatInfo = Nothing
            Me.DataGridTextBoxColumn6.Width = 0
            '
            'DataGridTextBoxColumn7
            '
            Me.DataGridTextBoxColumn7.Format = ""
            Me.DataGridTextBoxColumn7.FormatInfo = Nothing
            Me.DataGridTextBoxColumn7.Width = 0
            '
            'DataGridTextBoxColumn8
            '
            Me.DataGridTextBoxColumn8.Format = ""
            Me.DataGridTextBoxColumn8.FormatInfo = Nothing
            Me.DataGridTextBoxColumn8.Width = 0
            '
            'DataGridTextBoxColumn9
            '
            Me.DataGridTextBoxColumn9.Format = ""
            Me.DataGridTextBoxColumn9.FormatInfo = Nothing
            Me.DataGridTextBoxColumn9.Width = 0
            '
            'DataGridTextBoxColumn10
            '
            Me.DataGridTextBoxColumn10.Format = ""
            Me.DataGridTextBoxColumn10.FormatInfo = Nothing
            Me.DataGridTextBoxColumn10.Width = 0
            '
            'DataGridTextBoxColumn11
            '
            Me.DataGridTextBoxColumn11.Format = ""
            Me.DataGridTextBoxColumn11.FormatInfo = Nothing
            Me.DataGridTextBoxColumn11.Width = 0
            '
            'DataGridTextBoxColumn12
            '
            Me.DataGridTextBoxColumn12.Format = ""
            Me.DataGridTextBoxColumn12.FormatInfo = Nothing
            Me.DataGridTextBoxColumn12.Width = 0
            '
            'DataGridTextBoxColumn13
            '
            Me.DataGridTextBoxColumn13.Format = ""
            Me.DataGridTextBoxColumn13.FormatInfo = Nothing
            Me.DataGridTextBoxColumn13.HeaderText = "C"
            Me.DataGridTextBoxColumn13.Width = 30
            '
            'DataGridTextBoxColumn14
            '
            Me.DataGridTextBoxColumn14.Format = ""
            Me.DataGridTextBoxColumn14.FormatInfo = Nothing
            Me.DataGridTextBoxColumn14.HeaderText = "u"
            Me.DataGridTextBoxColumn14.Width = 30
            '
            'DataGridTextBoxColumn15
            '
            Me.DataGridTextBoxColumn15.Format = ""
            Me.DataGridTextBoxColumn15.FormatInfo = Nothing
            Me.DataGridTextBoxColumn15.HeaderText = "e"
            Me.DataGridTextBoxColumn15.Width = 30
            '
            'DataGridTextBoxColumn16
            '
            Me.DataGridTextBoxColumn16.Format = ""
            Me.DataGridTextBoxColumn16.FormatInfo = Nothing
            Me.DataGridTextBoxColumn16.HeaderText = "n"
            Me.DataGridTextBoxColumn16.Width = 30
            '
            'DataGridTextBoxColumn17
            '
            Me.DataGridTextBoxColumn17.Format = ""
            Me.DataGridTextBoxColumn17.FormatInfo = Nothing
            Me.DataGridTextBoxColumn17.HeaderText = "ta"
            Me.DataGridTextBoxColumn17.Width = 30
            '
            'DataGridTextBoxColumn18
            '
            Me.DataGridTextBoxColumn18.Format = ""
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
            'DataGridTextBoxColumn21
            '
            Me.DataGridTextBoxColumn21.Format = ""
            Me.DataGridTextBoxColumn21.FormatInfo = Nothing
            Me.DataGridTextBoxColumn21.HeaderText = "Valor"
            Me.DataGridTextBoxColumn21.Width = 0
            '
            'DataGridTextBoxColumn22
            '
            Me.DataGridTextBoxColumn22.Format = "###,###,###,###.0000"
            Me.DataGridTextBoxColumn22.FormatInfo = Nothing
            Me.DataGridTextBoxColumn22.HeaderText = "Crédito"
            Me.DataGridTextBoxColumn22.Width = 75
            '
            'DataGridTextBoxColumn23
            '
            Me.DataGridTextBoxColumn23.Format = "###,###,###,###.0000"
            Me.DataGridTextBoxColumn23.FormatInfo = Nothing
            Me.DataGridTextBoxColumn23.HeaderText = "Débito"
            Me.DataGridTextBoxColumn23.Width = 75
            '
            'DataGridTextBoxColumn24
            '
            Me.DataGridTextBoxColumn24.Format = "###,###,###,###.0000"
            Me.DataGridTextBoxColumn24.FormatInfo = Nothing
            Me.DataGridTextBoxColumn24.HeaderText = "Base"
            Me.DataGridTextBoxColumn24.Width = 75
            '
            'DataGridTextBoxColumn25
            '
            Me.DataGridTextBoxColumn25.Format = ""
            Me.DataGridTextBoxColumn25.FormatInfo = Nothing
            Me.DataGridTextBoxColumn25.HeaderText = "Detalle"
            Me.DataGridTextBoxColumn25.Width = 160
            '
            'DataGridTextBoxColumn26
            '
            Me.DataGridTextBoxColumn26.Format = ""
            Me.DataGridTextBoxColumn26.FormatInfo = Nothing
            Me.DataGridTextBoxColumn26.Width = 0
            '
            'DataGridTextBoxColumn27
            '
            Me.DataGridTextBoxColumn27.Format = ""
            Me.DataGridTextBoxColumn27.FormatInfo = Nothing
            Me.DataGridTextBoxColumn27.Width = 0
            '
            'DataGridTextBoxColumn1
            '
            Me.DataGridTextBoxColumn1.Format = ""
            Me.DataGridTextBoxColumn1.FormatInfo = Nothing
            Me.DataGridTextBoxColumn1.HeaderText = "Número"
            Me.DataGridTextBoxColumn1.Width = 80
            '
            'DataGridTextBoxColumn2
            '
            Me.DataGridTextBoxColumn2.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn2.Format = "###,###,###.0000"
            Me.DataGridTextBoxColumn2.FormatInfo = Nothing
            Me.DataGridTextBoxColumn2.HeaderText = "Saldo"
            Me.DataGridTextBoxColumn2.Width = 200
            '
            'DataGridTextBoxColumn3
            '
            Me.DataGridTextBoxColumn3.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn3.Format = "###,###,###.0000"
            Me.DataGridTextBoxColumn3.FormatInfo = Nothing
            Me.DataGridTextBoxColumn3.HeaderText = "Valor Aplicado"
            Me.DataGridTextBoxColumn3.Width = 200
            '
            'frmPayments
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.ClientSize = New System.Drawing.Size(670, 556)
            Me.Controls.Add(Me.tabListDetail)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.Name = "frmPayments"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.Manual
            Me.Text = "Egresos de Tesorería"
            Me.Controls.SetChildIndex(Me.tabListDetail, 0)
            Me.tabListDetail.ResumeLayout(False)
            Me.tabList.ResumeLayout(False)
            CType(Me.grdList, System.ComponentModel.ISupportInitialize).EndInit()
            Me.tabDetail.ResumeLayout(False)
            Me.gbrButtons.ResumeLayout(False)
            Me.gbrButtons.PerformLayout()
            Me.grbOutCome.ResumeLayout(False)
            Me.grbOutCome.PerformLayout()
            CType(Me.dtGridInvoice, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.grdMovDocument, System.ComponentModel.ISupportInitialize).EndInit()
            Me.ResumeLayout(False)

        End Sub

#End Region

#Region "Variable"
        Dim mblnNumeroManual As Boolean = False
        Private mdtTime As Date
        Private mintSupplierID As Integer
        Private mintRowCount As Integer
        Private mstrAccountNumber As String
        Private mintAccountDocument As Integer
        Private mintThirdPartyID As Integer
        Private mintID As Integer
        Private mstrAccountDocumentName As String
        Private mintDocumentNumber As String
        Private mintTransactionTypeID As Integer

        Private mdsDSRC As DataSet
        Private mdsSettlements As DataSet
        Private mdsConcepts As New DataSet
        Private mdsContab As New DataSet

        '*******VARIABLES FACTURACIÓN*******
        Private mdsInvoice As DataSet
        Private mdsInvoicewithBalance As DataSet
        Private mdecTotalBilling As Decimal
        Private mdecTotalBills As Decimal

        '*******ARRAY CHEQUES SELECCIONADOS*******
        Dim mArrCheckNumber(1) As Object
        Private mintInitialCheck As Integer = 0
        Private mintFinalCheck As Integer = 0

        ''''****************
        Private mdecValue As Integer
        Private mintTypePayment As Integer
        Private mstrLocalCoin As String
#End Region

#Region "Properties"
        Public Property Value() As Integer
            Get
                Return mdecValue
            End Get
            Set(ByVal Value As Integer)
                mdecValue = Value
            End Set
        End Property
        Public Property ThirdPartyID() As Integer
            Get
                Return mintThirdPartyID
            End Get
            Set(ByVal Value As Integer)
                mintThirdPartyID = Value
            End Set
        End Property
        Public Property AccountDocument() As Integer
            Get
                Return mintAccountDocument
            End Get
            Set(ByVal Value As Integer)
                mintAccountDocument = Value
            End Set
        End Property

        Public Property TransactionTypeID() As Integer
            Get
                Return mintTransactionTypeID
            End Get
            Set(ByVal Value As Integer)
                mintTransactionTypeID = Value
            End Set
        End Property

        Public Property AccountDocumentName() As String
            Get
                Return mstrAccountDocumentName
            End Get
            Set(ByVal Value As String)
                mstrAccountDocumentName = Value
            End Set
        End Property

        Public Property TypePayment() As Integer
            Get
                Return mintTypePayment
            End Get
            Set(ByVal Value As Integer)
                mintTypePayment = Value
            End Set
        End Property
#End Region

#Region "EVENTS"
        Private Sub optChash_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles optChash.CheckedChanged
            If optChash.Checked = True Then
                Call UpDateCheckState(Me.cboListStockCheck.SelectedValue, 1)
                Me.cboListStockCheck.Enabled = False
            End If
        End Sub

        Private Sub optCheck_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles optCheck.CheckedChanged
            If optCheck.Checked = True Then
                Call mLoadStock(ReturnAccountNumber(Me.cboListTreasuryAccounts.Text), ReturnBankID(Me.cboListTreasuryAccounts.SelectedValue))
                If Me.cboListStockCheck.Enabled = True Then
                    Me.cboListStockCheck.SelectedIndex = 0
                    Call CheckStates()
                End If
            Else
                Me.cboListStockCheck.Enabled = False
            End If
        End Sub
#End Region

#Region "TOOLBAR"
        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                    Call gFirstitem(Me.grdList)
                Case 1 'Anterior
                    Call gPrevItem(Me.grdList)
                Case 2 'Siguiente
                    Call gNextItem(Me.grdList, mintRowCount)
                Case 3 'Ultimo
                    Call gLastItem(Me.grdList, mintRowCount)
                Case 4 'Buscar 
                    Call Search()
                Case 5 'Nuevo
                    Call NewItem()
                Case 6 'Editar

                Case 7 'Grabar
                    Call SaveItem()
                Case 8 'Deshacer
                    Call gTlbActivateNavigation()
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                    Call gTlbSaveToolBarState(Me.Name)

                    Me.tabListDetail.SelectedTab = Me.tabList
                Case 9 'Delete
                    Call DeleteItem()
                Case 10 'Salir
                    Me.Close()
            End Select
        End Sub
#End Region

        Private Sub frmTransactions_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Me.dtmDate.Value = Date.Now
            'Me.dtmDate.MinDate = Date.Now.AddYears(-1)
            'Me.dtmDate.MaxDate = Date.Now
            'Me.dtmDate.ShowUpDown = True
            mdtTime = Me.dtmDate.Value

            Me.dtpCheckDate.Value = Date.Now
            'Me.dtpCheckDate.MinDate = Date.Now.AddYears(-1)
            'Me.dtpCheckDate.MaxDate = Date.Now.AddYears(1)
            'Me.dtpCheckDate.ShowUpDown = True

            'txtObservation.Visible = False
            'lblObservation.Visible = False
            'txtObservation.Text = ""
            'lblObservation.Text = ""

            If Me.Text = "Egresos de Tesorería" Then
                Me.btnBills.Visible = False
                Me.dtGridInvoice.Visible = False
                Me.txtTotalBills.Visible = False
                Me.lblTotalBills.Visible = False
                Me.dtGridInvoice.Visible = False
                Me.dtGridInvoice.Enabled = False

                Me.grdMovDocument.Visible = True
                Me.grdMovDocument.Enabled = True
            Else
                Me.dtGridInvoice.Visible = True
                Me.dtGridInvoice.Enabled = True
                Me.grdMovDocument.Visible = False
                Me.grdMovDocument.Enabled = False
            End If

            txtTotalBills.Text = 0.0
            Me.txtPaymentValue.Text = 0.0
            Me.txtPaymentValue.Enabled = True
            Me.txtPaymentValue.Visible = True
            Call CreateInvoiceDataset()
            Call CreateSettlementsDS()
            mArrCheckNumber(0) = 0
            mArrCheckNumber(1) = 1
            Me.btnAnullate.Visible = True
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

        End Sub

        Private Sub CreateSettlementsDS()
            Dim objPaymentMethods As New Treasury.clsCreateTreassuryDatasets
            mdsContab = objPaymentMethods.SettlementsDataset
            objPaymentMethods = Nothing
        End Sub

        Private Sub ResetForm()
            Call CreateSettlementsDS()
            Call FillConceptsGrid()
            Call CreateInvoiceDataset()
            Call ListBillsToPay()
            Me.txtPaymentValue.Text = 0.0
            txtTotalAmount.Text = "0.0"
            Me.txtBeneficiary.Text = ""
            Me.txtFirstName.Text = ""
            Me.txtIdentification.Text = ""
            Me.txtObservation.Text = ""
            Me.txtTotalAmount.Text = ""
            txtTotalBills.Text = "0.0"
        End Sub

        Private Sub NewItem()
            Call CreateInvoiceDataset()
            Me.lblValue.Visible = True
            Me.txtPaymentValue.Text = "0.0"
            Me.txtTotalAmount.Text = "0.0"

            Me.txtPaymentValue.Visible = True
            Me.txtPaymentValue.Enabled = True
            Me.lblBalance.Text = "Saldo:"
            Me.optChash.Checked = True
            Me.txtIdentification.Enabled = True
            Me.txtFirstName.Enabled = False
            Me.cboListStockCheck.Enabled = False
            Me.txtBeneficiary.Enabled = True
            Me.txtTRM.Text = "0.00"
            mstrLocalCoin = LoadLocalCoin()

            mintDocumentNumber = 0
            'Call ResetForm()
            'Call DisableEnableControls(True)
            Me.tabDetail.Enabled = True
            Me.tabListDetail.SelectedTab = Me.tabDetail

            Me.txtSaldo.Text = Format(VerifyAccountBalance(ReturnBankID(Me.cboListTreasuryAccounts.SelectedValue), ReturnAccountNumber(Me.cboListTreasuryAccounts.Text)), "###,###,###.00")

            Call CreateConceptDataset()
            Call FillConceptsGrid()

            Call gTlbDeActivateNavigation()
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            Call gTlbSaveToolBarState(Me.Name)

            Me.optChash.Checked = True
            Call CreateConceptDataset()
            Call ListAccountNumber(True)
            Call LoadTRM()
        End Sub

        Private Function LoadLocalCoin() As String
            Dim objTreasury As New TreasuryAccounts.clsTreasuryAccounts

            Try
                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.AgencyBranchID = gintTravelAgencyBranchID
                objTreasury.LoadLocalCoin()

                Return objTreasury.CoinIATACode
            Catch ex As Exception
                MsgBox(ex.Message) '"¡No se pudo cargar la moneda local!"
            Finally
                objTreasury = Nothing
            End Try
        End Function

        Private Sub SaveItem()
            If ValidatePayment() = True Then
                If VerifyIfDateClosed() = True Then
                    MsgBox("No se puede realizar el Egreso de caja para el día" & "  " & Me.dtmDate.Text & "  " & ". ¡Ya existe cierre de caja o contable!", MsgBoxStyle.Exclamation)
                    SetNewDate()
                Else
                    Call SaveNewItem()
                End If
            End If
        End Sub

        Private Function NumeraciónManual() As String
            'verificamos si la numeración es manual

            Dim objAccountingDocuments As New AccountingDocuments.clsConsecutiveOfDocuments

            objAccountingDocuments.UdlFileName = gstrBackOfficeUDLName
            objAccountingDocuments.TravelAgencyBranchID = gintTravelAgencyBranchID
            objAccountingDocuments.AccountingDocumentID = 5   '(Egreso)
            objAccountingDocuments.TravelAgencyBranchID = gintTravelAgencyBranchID

            Try
                objAccountingDocuments.Load()
                mblnNumeroManual = objAccountingDocuments.Manual
            Catch ex As Exception
                MessageBox.Show("Imposible validar el documento", "Egreso", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Function
            End Try

            If mblnNumeroManual Then
                ' objTreasury.Manual = 1
            Else
                'objTreasury.Manual = 0
            End If

            Dim strNumero As String = "0"
            If mblnNumeroManual Then

                'Dim message, title, defaultValue As String

                'message = "Entre el número del Egreso"
                'title = "Número"
                'defaultValue = ""

                'strNumero = InputBox(message, title, defaultValue)

                'If Not IsNumeric(strNumero) Then  'que sea numerico
                '    MsgBox("El número del egreso no puede contener caracteres")
                '    NumeraciónManual()
                '    Exit Function
                'End If

                'If Len(strNumero) = 0 Or Len(strNumero) > 10 Then
                '    MsgBox("Debe digitar un número de Egreso válido" & Chr(13) & "Mín 1 caracter, Máx 10")
                '    NumeraciónManual()
                '    Exit Function

                'Else
                Dim DocumentNumberForm As New FrmGetDocumentNumber
                DocumentNumberForm.ShowDialog()
                strNumero = DocumentNumberForm.DocumentNumber


                Dim objDatabase As New DataBaseCompV2.clsDbOperation
                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objDatabase.SPName = "sp_getNumero"
                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
                objParameters = New Collection

                AddParameter("@intTravelAgencyBranchID", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)
                AddParameter("@strNumero", DbType.String, strNumero, ParameterDirection.Input)
                AddParameter("@intDocumento", DbType.Int32, 5, ParameterDirection.Input)
                AddParameter("@blbEncontro", DbType.Byte, 0, ParameterDirection.InputOutput)

                If objDatabase.ExecuteSP(objParameters) Then

                    Dim intEsta As Integer

                    intEsta = objParameters.Item(4).value()

                    If intEsta = 1 Then

                        MsgBox("El número del egreso ya existe")
                        Exit Function

                    End If

                End If

                'objTreasury.DocumentNumber = Val(strNumero)
            End If
            'End If
            ''''''''''''''  
            'Dim intDN As Integer = 0
            'If Len(strNumero) > 0 Then
            'intDN = CInt(strNumero)
            'Else
            'intDN = 0
            'End If
            ''''''''''''''''''''''''''''''''''''''''''
            Return strNumero
        End Function

        Private Function ValidatePayment() As Boolean

            ''  manuel
            'mdsContab()

            Dim decCredit As New Decimal
            Dim decDebit As New Decimal
            Dim decPaymentValue As New Decimal

            decCredit = 0
            decDebit = 0

            Dim row As DataRow
            For Each row In mdsContab.Tables(0).Rows

                If Not row.RowState = DataRowState.Deleted Then

                    If row.Item("MovementType") = "D" Then
                        decDebit += CDec(row.Item("Value"))
                    Else
                        decCredit += CDec(row.Item("Value"))
                    End If

                End If

            Next

            If Me.txtTRM.Text > 0 Then
                decPaymentValue = CDec(Me.txtPaymentValue.Text) * Me.txtTRM.Text
            Else
                decPaymentValue = CDec(Me.txtPaymentValue.Text)
            End If

            If CDec(decPaymentValue) + (decCredit - decDebit) <> 0 Then

                MsgBox("!Movimiento descuadrado¡")
                Return False
                Exit Function

            End If

            ''  fin manuel

            If optCheck.Checked = True Then
                If DateDiff(DateInterval.DayOfYear, Me.dtmDate.Value, Me.dtpCheckDate.Value) < 0 Then
                    MsgBox("!La fecha del cheque no puede ser anterior a la fecha del egreso¡")
                    Return False
                    Exit Function
                End If
            End If

            Return True
        End Function

        Private Function VerifyBankAccountType(ByVal strAccount As String, ByVal IntBankID As Integer) As Integer
            Dim objTreasury As New TreasuryAccounts.clsTreasuryAccounts
            Dim dsDataSet As New DataSet

            Try

                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.AgencyBranchID = gintTravelAgencyBranchID

                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.Number = strAccount
                objTreasury.BankID = IntBankID
                objTreasury.AgencyBranchID = gintTravelAgencyBranchID
                objTreasury.VerifyBankAccountType()
                Return objTreasury.ID()

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objTreasury = Nothing
            End Try
        End Function

        Private Sub SaveNewItem()
            If mintThirdPartyID > 0 Then

                Dim objWithdrawals As New Treasury.Treasury.clsPayments
                Dim strCoinIataCode As String

                Try
                    If mValidate() = True Then
                        If ClosingCOntable(Now) = True Then
                            With objWithdrawals
                                .UdlFileName = gstrBackOfficeUDLName
                                .ID = mintID
                                .TravelAgencyBranchID = gintTravelAgencyBranchID
                                .AccountNumber = ReturnAccountNumber(Me.cboListTreasuryAccounts.Text)
                                .BankID = ReturnBankID(Me.cboListTreasuryAccounts.SelectedValue)
                                .Beneficiary = Me.txtBeneficiary.Text
                                .Observation = Me.txtObservation.Text
                                .TRM = CDec(Me.txtTRM.Text)

                                If Me.cboListStockCheck.Enabled = True Then
                                    .CheckID = Me.cboListStockCheck.SelectedValue
                                    .CheckNumber = CType(Me.cboListStockCheck.Text, Integer)
                                Else
                                    .CheckID = 0
                                    .CheckNumber = 0
                                End If


                                .ThirdPartyID = mintThirdPartyID
                                .AccountingDocumentID = 5
                                .Value = CType(Me.txtPaymentValue.Text, Decimal)
                                .TreasuryTransactionTypeID = 1 '**Egreso Cheque
                                .Contabilization = mdsContab
                                .Invoices = mdsInvoice

                                .PaymentDate = Me.dtmDate.Value
                                .CheckDate = Me.dtpCheckDate.Value

                                strCoinIataCode = LoadAccountCoin()

                                .DocumentNumber = NumeraciónManual()

                                If Len(strCoinIataCode) > 0 Then
                                    .CoinIATACode = strCoinIataCode

                                    If Me.optCheck.Checked = True Then
                                        'If objWithdrawals.VerifyIfCheckInStock() > 0 Then  SR 12012006
                                        If objWithdrawals.VerifyIfTreasuryBalance <= CType(Me.txtTotalAmount.Text, Decimal) Then
                                            .SavePayment(gstrUsuario)
                                            mintDocumentNumber = .DocumentNumber
                                            Endtransaction()
                                            If MsgBox("¡El egreso número:" & " " & mintDocumentNumber.ToString & " " & "ha sido Guardado!, ¿desea imprimirlo?", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
                                                Call OpenPrintOutcome(.BankID, .AccountNumber, .Value)
                                            End If
                                        Else
                                            .SavePayment(gstrUsuario)
                                            mintDocumentNumber = .DocumentNumber
                                            Endtransaction()
                                            If MsgBox("¡El egreso número:" & " " & mintDocumentNumber.ToString & " " & "ha sido Guardado!, ¿desea imprimirlo?", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
                                                Call OpenPrintOutcome(.BankID, .AccountNumber, .Value)
                                            End If
                                        End If
                                        '  Else
                                        '     MsgBox("!Ese stock no contiene más cheques¡")
                                        '    Exit Sub
                                        'End If
                                    End If

                                    If Me.optChash.Checked = True Then
                                        If VerifyBankAccountType(objWithdrawals.AccountNumber, objWithdrawals.BankID) <> 2 Then
                                            If objWithdrawals.VerifyIfTreasuryBalance <= CType(Me.txtTotalAmount.Text, Decimal) Then
                                                MsgBox("¡En este tipo de Cuenta no se puede hacer sobre giros!")
                                                Exit Sub
                                            Else
                                                .SavePayment(gstrUsuario)
                                                mintDocumentNumber = .DocumentNumber
                                                Endtransaction()
                                                If MsgBox("¡El egreso número:" & " " & mintDocumentNumber.ToString & " " & "ha sido Guardado!, ¿desea imprimirlo?", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
                                                    Call OpenPrintOutcome(.BankID, .AccountNumber, .Value)
                                                End If

                                            End If
                                        Else
                                            .SavePayment(gstrUsuario)
                                            mintDocumentNumber = .DocumentNumber
                                            Endtransaction()
                                            If MsgBox("¡El egreso número:" & " " & mintDocumentNumber.ToString & " " & "ha sido Guardado!, ¿desea imprimirlo?", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
                                                Call OpenPrintOutcome(.BankID, .AccountNumber, .Value)
                                            End If
                                        End If
                                    End If
                                Else
                                    MessageBox.Show("La Cuenta no tiene una Moneda Selecionada" + Chr(13) +
                                                    "Verifique la Cuenta Por Favor", "Error",
                                                    MessageBoxButtons.OK, MessageBoxIcon.Information)
                                End If
                            End With
                        Else
                            MessageBox.Show("Fecha del Pago menor a la fecha de Cierre Contable", "Pagos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        End If
                    End If
                Catch ex As Exception
                    MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Finally
                    objWithdrawals = Nothing
                End Try
            Else
                MessageBox.Show("Falta Selecionar Beneficiario", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        End Sub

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

        Private Function VerifyAccountBalance(ByVal IntBankID As Integer, ByVal strAccount As String) As Decimal
            Dim objListTreasuryAccounts As TreasuryAccounts.clsTreasuryAccounts

            Try
                objListTreasuryAccounts = New TreasuryAccounts.clsTreasuryAccounts

                With objListTreasuryAccounts
                    .UdlFileName = gstrBackOfficeUDLName
                    .Number = strAccount
                    .BankID = IntBankID
                    .AgencyBranchID = gintTravelAgencyBranchID
                    .Load()
                End With

                Return objListTreasuryAccounts.Balance

            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                objListTreasuryAccounts = Nothing
            End Try
        End Function

        Private Sub Endtransaction()
            Call ResetForm()
            'Call NewItem()
            ListIssuedChecks(mintThirdPartyID)

            Call gTlbActivateNavigation()
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
            Call gTlbSaveToolBarState(Me.Name)
            Me.tabListDetail.SelectedTab = Me.tabList
        End Sub

        Private Sub OpenPrintOutcome(ByVal intBankID As Integer,
                                     ByVal strAccountNumber As String,
                                     ByVal decValue As Decimal)
            Dim objForm As New frmPrintOutcome
            objForm.DocumentNumber = mintDocumentNumber
            objForm.AccountNumber = strAccountNumber
            objForm.Value = decValue
            objForm.BankID = intBankID
            'objForm.MdiParent = Me.MdiParent
            If Me.optCheck.Checked = True Then
                objForm.ReportType = 1
            Else
                objForm.ReportType = 2
            End If
            objForm.ShowDialog()
            'objForm = Nothing
        End Sub

        Private Sub DeleteItem()

        End Sub

        Private Sub Search()
            Dim objNewForm As New frmSearchOutComes
            Dim blnSearchOK As Boolean = False
            Dim dsOutComes As New DataSet

            Me.tabListDetail.SelectedTab = Me.tabList
            Me.tabList.Enabled = True
            Me.tabDetail.Enabled = False

            objNewForm.AccountingDocumentID = 5
            objNewForm.IssuedRC = dsOutComes
            objNewForm.ShowDialog()

            dsOutComes = objNewForm.IssuedRC
            blnSearchOK = objNewForm.SearchOk

            If blnSearchOK = True Then
                Try
                    Styles(dsOutComes)

                Catch ex As Exception
                    MsgBox(ex.ToString)
                End Try
            End If
            objNewForm = Nothing
        End Sub

        Private Function ListAccountNumber(ByVal onlyActive As Boolean)
            Dim objTreasury As New TreasuryAccounts.clsTreasuryAccounts
            Dim dsDataSet As New DataSet

            Try

                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.AgencyBranchID = gintTravelAgencyBranchID
                RemoveHandler cboListTreasuryAccounts.SelectedValueChanged, AddressOf cboListTreasuryAccounts_SelectedValueChanged

                dsDataSet = objTreasury.ListNumberAndBank(onlyActive)
                Me.cboListTreasuryAccounts.DataSource = dsDataSet.Tables(0)
                Me.cboListTreasuryAccounts.DisplayMember = "BankAndNumber"
                Me.cboListTreasuryAccounts.ValueMember = "BankIDAndNumber"

                AddHandler cboListTreasuryAccounts.SelectedValueChanged, AddressOf cboListTreasuryAccounts_SelectedValueChanged

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objTreasury = Nothing
            End Try
        End Function

        Private Sub btnAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
            Call FillConceptsGrid()
            Call TotalAmount()
        End Sub

        Private Sub FillConceptsGrid()
            If Not IsNothing(mdsContab) Then
                mintRowCount = mdsContab.Tables(0).Rows.Count - 1
                Me.grdMovDocument.DataSource = mdsContab.Tables(0)
                Me.grdMovDocument.Refresh()
                Me.grdMovDocument.TableStyles(1).MappingName = mdsContab.Tables(0).TableName
                Me.grdMovDocument.TableStyles(1).GridColumnStyles(0).MappingName = "ID"
                Me.grdMovDocument.TableStyles(1).GridColumnStyles(1).MappingName = "CompanyID"
                Me.grdMovDocument.TableStyles(1).GridColumnStyles(2).MappingName = "AgencyBranchID"
                Me.grdMovDocument.TableStyles(1).GridColumnStyles(3).MappingName = "DocumentID"
                Me.grdMovDocument.TableStyles(1).GridColumnStyles(4).MappingName = "DocumentNumber"
                Me.grdMovDocument.TableStyles(1).GridColumnStyles(5).MappingName = "Date"
                Me.grdMovDocument.TableStyles(1).GridColumnStyles(6).MappingName = "Month"
                Me.grdMovDocument.TableStyles(1).GridColumnStyles(7).MappingName = "Year"
                Me.grdMovDocument.TableStyles(1).GridColumnStyles(8).MappingName = "AccountID"
                Me.grdMovDocument.TableStyles(1).GridColumnStyles(9).MappingName = "AccountClass"
                Me.grdMovDocument.TableStyles(1).GridColumnStyles(10).MappingName = "AccountGroup"
                Me.grdMovDocument.TableStyles(1).GridColumnStyles(11).MappingName = "AccountGreater"
                Me.grdMovDocument.TableStyles(1).GridColumnStyles(12).MappingName = "SubAccount"
                Me.grdMovDocument.TableStyles(1).GridColumnStyles(13).MappingName = "AuxiliarAccount"
                Me.grdMovDocument.TableStyles(1).GridColumnStyles(14).MappingName = "ThirdPartyID"
                Me.grdMovDocument.TableStyles(1).GridColumnStyles(15).MappingName = "CenterCostID"
                Me.grdMovDocument.TableStyles(1).GridColumnStyles(16).MappingName = "MovementType"
                Me.grdMovDocument.TableStyles(1).GridColumnStyles(17).MappingName = "Value"
                Me.grdMovDocument.TableStyles(1).GridColumnStyles(18).MappingName = "Credit"
                Me.grdMovDocument.TableStyles(1).GridColumnStyles(19).MappingName = "Debit"
                Me.grdMovDocument.TableStyles(1).GridColumnStyles(20).MappingName = "Base"
                Me.grdMovDocument.TableStyles(1).GridColumnStyles(21).MappingName = "Detail"
                Me.grdMovDocument.TableStyles(1).GridColumnStyles(22).MappingName = "Closed"
                Me.grdMovDocument.TableStyles(1).GridColumnStyles(23).MappingName = "TransactionID"
            End If
        End Sub

        Private Sub TotalAmount()
            'Dim intIndex As Integer
            'Dim decTotalAmount As Decimal

            'decTotalAmount = 0.0

            'For intIndex = 0 To mdsConcepts.Tables(0).Rows.Count - 1
            '  decTotalAmount = decTotalAmount + mdsConcepts.Tables(0).Rows(intIndex).Item("Amount")
            'Next

            'Me.txtTotalAmount.Text = decTotalAmount.ToString
        End Sub

        Private Function ReturnAccountNumber(ByVal strString As String) As String
            Dim intPos As Integer
            Dim intLen As Integer
            Dim strBankID As String
            intLen = Len(strString)
            intPos = InStr(strString, "-")
            strBankID = Mid(strString, intPos + 1, intLen - intPos)
            Return strBankID
        End Function

        Private Sub cmdSearchThridParty_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSearchThridParty.Click
            Call SearchCustomer()
        End Sub

        Private Sub SearchCustomer()
            Dim objSearch As New frmCustomerSearch

            If Me.TypePayment = 1 Then
                objSearch.SearchName = "Buscar Terceros"
                objSearch.ThirdPartyTypeID = 0
            Else
                objSearch.SearchName = "Buscar Proveedores"
                objSearch.ThirdPartyTypeID = 2
            End If
            'objSearch.MdiParent = Me.MdiParent

            objSearch.frmMdiParent = Me.MdiParent
            objSearch.ShowDialog()


            Try
                If objSearch.OK = True Then
                    If Me.TypePayment = 1 Then
                        objSearch.ThridParty.Load()
                        mintThirdPartyID = objSearch.ThridParty.ID

                        If mintThirdPartyID > 0 Then
                            Me.txtFirstName.Text = objSearch.ThirdPartyName
                            Me.txtBeneficiary.Text = Me.txtFirstName.Text
                            Me.txtIdentification.Text = objSearch.ThridParty.DocumentNumber
                        Else
                            Me.txtFirstName.Text = ""
                            Me.txtBeneficiary.Text = ""
                            MsgBox("¡Debe seleccionar un Tercero!")
                        End If
                    Else
                        objSearch.Supplier.Load()
                        mintThirdPartyID = objSearch.Supplier.ThirdPartyID

                        If mintThirdPartyID > 0 Then
                            Me.txtFirstName.Text = objSearch.ThirdPartyName
                            Me.txtBeneficiary.Text = Me.txtFirstName.Text
                            Me.txtIdentification.Text = objSearch.Supplier.ThirdParty.DocumentNumber
                        Else
                            Me.txtFirstName.Text = ""
                            Me.txtBeneficiary.Text = ""
                            MsgBox("¡Debe seleccionar un Proveedor!")
                        End If
                    End If
                Else
                    Me.txtFirstName.Text = ""
                    Me.txtBeneficiary.Text = ""
                    Me.txtIdentification.Text = ""
                    MsgBox("¡Debe seleccionar un tercero!")
                End If
            Catch ex As Exception
                MsgBox(ex.ToString)
            Finally
                objSearch = Nothing
            End Try

        End Sub

        Private Sub SearchCustomerP()
            Dim objSearch As New frmCustomerSearch
            Try
                objSearch.ThirdPartyTypeID = 0
                objSearch.ShowDialog()

                If objSearch.OK = True Then
                    mintSupplierID = objSearch.SupplierID

                    objSearch.Supplier.ID = mintSupplierID
                    objSearch.Supplier.ThirdParty.DocumentNumber = ""
                    objSearch.Supplier.Load()
                    mintThirdPartyID = objSearch.Supplier.ThirdPartyID
                    If mintThirdPartyID > 0 Then
                        Me.txtFirstName.Text = objSearch.ThirdPartyName
                        Me.txtBeneficiary.Text = Me.txtFirstName.Text
                    Else
                        Me.txtFirstName.Text = ""
                        Me.txtBeneficiary.Text = ""
                        MsgBox("¡Debe seleccionar un proveedor!")
                    End If
                End If
            Catch ex As Exception
                MsgBox(ex.ToString)
            Finally
                objSearch = Nothing
            End Try
        End Sub

        Private Sub SearchCustomerA()
            Dim objSearch As New frmCustomerForDepositsSearch
            Try
                objSearch.ThirdPartyTypeID = 0
                objSearch.ShowDialog()

                If objSearch.OK = True Then
                    mintSupplierID = objSearch.SupplierID

                    objSearch.Supplier.ID = mintSupplierID
                    objSearch.Supplier.ThirdParty.DocumentNumber = ""
                    objSearch.Supplier.Load()
                    mintThirdPartyID = objSearch.Supplier.ThirdPartyID

                    If mintThirdPartyID > 0 Then
                        Me.txtFirstName.Text = objSearch.ThirdPartyName
                        Me.txtBeneficiary.Text = Me.txtFirstName.Text
                    Else
                        Me.txtFirstName.Text = ""
                        Me.txtBeneficiary.Text = ""
                        MsgBox("¡Debe seleccionar un proveedor!")
                    End If
                Else
                End If
            Catch ex As Exception
                MsgBox(ex.ToString)
            Finally
                objSearch = Nothing
            End Try
        End Sub

        Private Sub txtDocumentNumber_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs)
            Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
            KeyAscii = CShort(gSingleNumbers(KeyAscii))
            If KeyAscii = 0 Then
                e.Handled = True
            End If
        End Sub

        Private Sub txtConceptAmount_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs)
            Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
            KeyAscii = CShort(gSingleNumbers(KeyAscii))
            If KeyAscii = 0 Then
                e.Handled = True
            End If
        End Sub

        Private Sub tabListDetail_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles tabListDetail.SelectedIndexChanged
            If Me.tabListDetail.SelectedTab Is Me.tabDetail Then
                'Call ResetForm()
                'Call EditItem()
            End If
            If Me.tabListDetail.SelectedTab Is Me.tabList Then
                If mintThirdPartyID > 0 Then
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                    Call gTlbSaveToolBarState(Me.Name)
                    ListIssuedChecks(mintThirdPartyID)
                End If
            End If
        End Sub

        Private Function mValidate() As Boolean
            mValidate = True

            If IsNothing(mdsContab) = False Then
                If mdsContab.Tables(0).Rows.Count = 0 Then
                    MsgBox("¡No ha seleccionado la contrapartida!")
                    mValidate = False
                    Exit Function
                End If
            End If

            If mintThirdPartyID = 0 Then
                MsgBox("¡Debe seleccionar un tercero!")
                mValidate = False
                Exit Function
            End If

            If Len(Me.txtTotalAmount.Text) = 0 Then
                MsgBox("¡No ha seleccionado la contrapartida!")
                mValidate = False
                Exit Function
            End If

            If Len(Me.txtTotalAmount.Text) > 0 Then
                If CDec(Me.txtTotalAmount.Text) = 0 Then
                    MsgBox("¡No ha seleccionado la contrapartida!")
                    mValidate = False
                    Exit Function
                End If
            End If

            If Me.optCheck.Checked = True Then
                If Len(Me.cboListStockCheck.SelectedValue) = 0 Then
                    MessageBox.Show("¡Selecciones un número de cheque!", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    mValidate = False
                    Exit Function
                End If
            End If

            If Me.optCheck.Checked = True And Me.cboListStockCheck.Enabled = False Then
                MessageBox.Show("¡La cuenta no tiene Stock de Cheques!", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If

            If Len(Me.txtBeneficiary.Text) = 0 Then
                MessageBox.Show("Falta digitar el beneficiario ", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If

            If CType(Me.txtTotalAmount.Text, Decimal) < 0 Then
                MessageBox.Show("¡No puede realizar un pago negativo, revise los conceptos!", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If

            If Me.cboListStockCheck.Items.Count <= 0 And Me.AccountDocument = 1 Then
                MessageBox.Show("Falta selecionar el stock a utilizar ", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If

            If Trim(Me.Text) <> "Egresos de Tesorería" Then
                If mdsInvoice Is Nothing Then
                    MessageBox.Show("Falta selecionar las facturas a pagar ", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    mValidate = False
                    Exit Function
                ElseIf mdsInvoice.Tables(0).Rows.Count = 0 Then
                    MessageBox.Show("Falta selecionar las facturas a pagar ", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    mValidate = False
                    Exit Function
                End If
            End If
        End Function

        Private Sub CreateConceptDataset()
            Dim objConcepts As New Treasury.clsCreateTreassuryDatasets
            mdsConcepts = objConcepts.ConceptsDataset
            objConcepts = Nothing
        End Sub

        Private Function ListIssuedChecks(ByVal intThridPartyID As Integer)
            If mintThirdPartyID > 0 Then
                Dim objIssuedChecks As New Treasury.TreasuryWithdrawal
                Dim dsDataSet As DataSet

                Try
                    objIssuedChecks.UdlFileName = gstrBackOfficeUDLName
                    objIssuedChecks.ThirdPartyID = intThridPartyID
                    objIssuedChecks.TravelAgencyBranchID = gintTravelAgencyBranchID

                    dsDataSet = objIssuedChecks.ListIssuedChecks
                    Styles(dsDataSet)

                Catch ex As Exception
                    MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Finally
                    objIssuedChecks = Nothing
                End Try
            Else
                MsgBox("¡Debe seleccionar un tercero!")
            End If
        End Function

        Private Function Styles(ByVal dsDataset As DataSet)
            Me.grdList.DataSource = dsDataset.Tables(0)
            Me.grdList.Refresh()
            mintRowCount = dsDataset.Tables(0).Rows.Count - 1
            Me.grdList.TableStyles(0).MappingName = dsDataset.Tables(0).TableName
            Me.grdList.TableStyles(0).GridColumnStyles(0).MappingName = "IssueDate"
            Me.grdList.TableStyles(0).GridColumnStyles(1).MappingName = "DocumentNumber"
            Me.grdList.TableStyles(0).GridColumnStyles(2).MappingName = "Banco"
            Me.grdList.TableStyles(0).GridColumnStyles(3).MappingName = "AccountNumber"
            Me.grdList.TableStyles(0).GridColumnStyles(4).MappingName = "Amount"
            Me.grdList.TableStyles(0).GridColumnStyles(5).MappingName = "State"
            Me.grdList.TableStyles(0).GridColumnStyles(6).MappingName = "BankID"
            Me.grdList.TableStyles(0).GridColumnStyles(7).MappingName = "Observation"
        End Function

        Private Sub cboListTreasuryAccounts_SelectedValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cboListTreasuryAccounts.SelectedValueChanged
            Try
                If Me.optCheck.Checked = True Then
                    Me.cboListStockCheck.Enabled = True
                    'Me.cboListStockCheck.SelectedIndex = 0
                    Call mLoadStock(ReturnAccountNumber(Me.cboListTreasuryAccounts.Text), ReturnBankID(Me.cboListTreasuryAccounts.SelectedValue))
                Else
                    Me.cboListStockCheck.Enabled = False
                End If

                Call LoadTRM()
            Catch ex As Exception
            End Try
            Me.txtSaldo.Text = Format(VerifyAccountBalance(ReturnBankID(Me.cboListTreasuryAccounts.SelectedValue), ReturnAccountNumber(Me.cboListTreasuryAccounts.Text)), "###,###,###.00")
        End Sub

        Private Sub btnRemove_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnRemove.Click
            If Me.txtTRM.Enabled = True And Me.txtTRM.Text = 0 Then
                MsgBox("¡Debe ingresar el valor del TRM!")
                Exit Sub
            End If

            If Me.mintThirdPartyID > 0 Then
                If CType(Me.txtPaymentValue.Text, Decimal) > 0 Then
                    Call TreasuryConcepts()
                    Call FillConceptsGrid()
                    Call TotalAmount()
                Else
                    MsgBox("¡Debe digitar el valor del Egreso!")
                End If
            Else
                MsgBox("¡Debe seleccionar un tercero!")
            End If

        End Sub

        Function LoadAccountCoin() As String
            Dim objTreasury As New TreasuryAccounts.clsTreasuryAccounts
            Dim strCoin As String

            Try
                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.AgencyBranchID = gintTravelAgencyBranchID

                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.Number = ReturnAccountNumber(Me.cboListTreasuryAccounts.Text)
                objTreasury.BankID = ReturnBankID(Me.cboListTreasuryAccounts.SelectedValue)
                objTreasury.AgencyBranchID = gintTravelAgencyBranchID
                objTreasury.LoadAccountCoin()
                Return objTreasury.CoinIATACode

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objTreasury = Nothing
            End Try
            Return strCoin
        End Function

        Function ReturnBankID(ByVal strString As String) As String
            Dim intPos As Integer
            Dim intLen As Integer
            Dim strBankID As String
            intPos = InStr(strString, "-")
            strBankID = Mid(strString, 1, intPos - 1)
            Return strBankID
        End Function

        Private Sub TreasuryConcepts()
            If mintThirdPartyID > 0 Then
                Dim strName As String
                Dim objTreasuryConcepts As New frmEditSettlement
                objTreasuryConcepts.AccountingDocumentID = 5
                objTreasuryConcepts.ThirdPartyName = Me.txtFirstName.Text
                objTreasuryConcepts.ThirdPartyDocument = Me.txtIdentification.Text
                objTreasuryConcepts.ThirdPartyID = mintThirdPartyID
                objTreasuryConcepts.ContabDataset = mdsContab
                objTreasuryConcepts.PaymentValue = CType(Me.txtPaymentValue.Text, Decimal)
                objTreasuryConcepts.TRM = CDec(Me.txtTRM.Text)
                'objTreasuryConcepts.MdiParent = Me.MdiParent
                objTreasuryConcepts.ShowDialog()
                mdsContab = objTreasuryConcepts.ContabDataset
                Me.txtTotalAmount.Text = Format(objTreasuryConcepts.ContabValue, "###,###,###.0000")

                objTreasuryConcepts = Nothing
            Else
                MsgBox("¡Debe seleccionar un tercero!")
            End If
        End Sub

        Private Sub frmTransactions_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
            Call gTlbRestoreToolBarState(Me.Name)
        End Sub

        Private Sub frmTransactions_Deactivate(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Deactivate
            Call gTlbActivateNavigation()
            Call gTlbActivatedEdition()
        End Sub

        Private Sub Devolution()
            Dim intDocToAnnul As Integer

            Try
                If VerifyDocumentState(grdList.Item(grdList.CurrentCell.RowNumber, 1)) = 2 Then
                    MsgBox("¡El egreso ya se encuentra anulado!")
                    Exit Sub
                ElseIf VerifyDocumentState(grdList.Item(grdList.CurrentCell.RowNumber, 1)) = -1 Then
                    MsgBox("¡El egreso se encuentra afectando una cuenta por pagar!")
                    Exit Sub
                Else
                    Dim objFrame As New frmAnnulPayments


                    If grdList.Item(grdList.CurrentCell.RowNumber, 7).length > 24 Then

                        If grdList.Item(grdList.CurrentCell.RowNumber, 7).Substring(0, 24) _
                                                       = "Egreso automatico RT No." Then

                            objFrame.DocumId = 19

                        Else

                            objFrame.DocumId = 5

                        End If
                    Else

                        objFrame.DocumId = 5

                    End If


                    'intDocToAnnul = grdList.Item(grdList.CurrentCell.RowNumber, 1)
                    objFrame.DocumentNumber = grdList.Item(grdList.CurrentCell.RowNumber, 1)
                    objFrame.ShowDialog()

                    If objFrame.Ok = True Then
                        Styles(LoadAnnulated(intDocToAnnul))
                    End If

                End If
            Catch ex As Exception
                MsgBox("!Error al cargar los dados del egreso¡")
            End Try
        End Sub

        Private Sub btnAnnul_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAnnul.Click
            Dim dtRCDate As DateTime
            dtRCDate = CType(grdList.Item(grdList.CurrentCell.RowNumber, 0), Date)

            Dim DateRC As New Date(Year(dtRCDate), Month(dtRCDate), DateAndTime.Day(dtRCDate))
            Dim DateToDay As New Date(Year(Today), Month(Today), DateAndTime.Day(Today))

            If DateDiff(DateInterval.Day, DateRC, DateToDay) > 0 Then
                MsgBox("!No puede anular un egreso anterior a la fecha¡")
                Exit Sub
            End If

            Call Devolution()
        End Sub

        Private Function LoadAnnulated(ByVal intDocumentNumber As Integer) As DataSet
            Dim objSearch As New Treasury.TreasuryWithdrawal
            Try
                objSearch.UdlFileName = gstrBackOfficeUDLName

                objSearch.ID = 3
                objSearch.TravelAgencyBranchID = gintTravelAgencyBranchID
                objSearch.AccountingDocumentID = 5
                objSearch.DocumentNumber = intDocumentNumber

                objSearch.InitialDate = "01/01/2000"
                objSearch.FinalDate = Date.Now

                Return objSearch.Search()

            Catch ex As Exception
                MsgBox(ex.ToString)
            Finally
                objSearch = Nothing
            End Try
        End Function

        Private Function VerifyDocumentState(ByVal intDocumentNumber) As Integer
            Dim objObject As New Treasury.TreasuryWithdrawal
            Dim dsDataSet As DataSet

            Try
                objObject.UdlFileName = gstrBackOfficeUDLName

                ''''

                If grdList.Item(grdList.CurrentCell.RowNumber, 7).length > 24 Then

                    If grdList.Item(grdList.CurrentCell.RowNumber, 7).Substring(0, 24) _
                                                   = "Egreso automatico RT No." Then

                        objObject.AccountingDocumentID = 19

                    Else

                        objObject.AccountingDocumentID = 5

                    End If
                Else

                    objObject.DocumId = 5

                End If


                'If grdList.Item(grdList.CurrentCell.RowNumber, 7).Substring(0, 24) _
                '    = "Egreso automatico RT No." Then

                '    objObject.AccountingDocumentID = 19

                'Else

                '    objObject.AccountingDocumentID = 5

                'End If

                'objObject.AccountingDocumentID = 5
                objObject.TravelAgencyBranchID = gintTravelAgencyBranchID
                objObject.DocumentNumber = intDocumentNumber

                Return objObject.VerifyDocumentState

            Catch ex As Exception
                MessageBox.Show(ex.Message)

                '("!No se pudo cargar el estado del egreso¡")
            Finally
                objObject = Nothing
            End Try
        End Function

#Region "EDIT ITEM"
        Private Sub DisableEnableControls(ByVal blnEnable As Boolean)
            Me.cboListTreasuryAccounts.Enabled = blnEnable
            Me.txtBeneficiary.Enabled = blnEnable
            Me.cboListStockCheck.Enabled = blnEnable
            Me.txtFirstName.Enabled = blnEnable
            Me.txtObservation.Enabled = blnEnable
            Me.txtSaldo.Enabled = blnEnable
            Me.txtTotalAmount.Enabled = blnEnable
            Me.txtIdentification.Enabled = blnEnable
            Me.txtObservation.Enabled = blnEnable
            Me.optChash.Enabled = blnEnable
            Me.optCheck.Enabled = blnEnable
        End Sub
        Private Function ConceptsToEdit(ByVal intDocumentNumber As Integer) As DataSet
            Dim objConcepts As New Treasury.TreasuryWithdrawal

            objConcepts.UdlFileName = gstrBackOfficeUDLName
            objConcepts.DocumentNumber = intDocumentNumber
            objConcepts.AccountingDocumentID = 5
            objConcepts.TravelAgencyBranchID = gintTravelAgencyBranchID

            Return objConcepts.ListConceptsToEdit
            objConcepts = Nothing
        End Function

        Private Sub EditItem()
            Dim mintDocumentNumber As Integer
            DisableEnableControls(False)
            If mintThirdPartyID > 0 Then
                If Not (Me.grdList.DataSource Is Nothing) Then
                    mintDocumentNumber = CType(grdList.Item(grdList.CurrentCell.RowNumber, 1), Integer)

                    If CType(grdList.Item(grdList.CurrentCell.RowNumber, 5), String) = "Anulado" Then
                        MsgBox("¡El Egreso se encuentra en estado anulado!")
                        Exit Sub
                    Else
                        '*********Crea el dataset de conceptos***************
                        Call CreateConceptDataset()
                        '*********Llena  el dataset de conceptos con los conceptos del egreso**********
                        mdsConcepts = ConceptsToEdit(mintDocumentNumber)
                        FillConceptsGrid()
                        Call TotalAmount()
                        LoadOutCome(mintDocumentNumber)
                    End If
                End If
            Else
                MsgBox("¡Debe seleccionar un cliente!")
                Exit Sub
            End If
        End Sub

        Private Sub LoadOutCome(ByVal intOutCome As Integer)
            Dim objTreasury As New Treasury.TreasuryWithdrawal

            Try
                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.TravelAgencyBranchID = gintTravelAgencyBranchID
                objTreasury.DocumentNumber = intOutCome
                objTreasury.LoadOutCome()
                Dim mstrSelectedAccount As String
                With objTreasury

                    mstrSelectedAccount = .BankName.ToString & "-" & .AccountNumber.ToString
                    Me.cboListTreasuryAccounts.Text = mstrSelectedAccount

                    Me.lblValue.Visible = True
                    Me.lblValue.Enabled = True
                    Me.txtPaymentValue.Visible = True
                    Me.txtPaymentValue.Enabled = True
                    Me.txtPaymentValue.Text = intOutCome.ToString

                    Me.lblBalance.Text = "Valor:"
                    Me.txtSaldo.Text = .Value

                    Me.txtBeneficiary.Text = .Beneficiary
                    Me.txtFirstName.Text = .Beneficiary

                    If .CheckStockID > 0 Then
                        Me.lblCheckNumber.Text = "Cheque"
                        Me.cboListStockCheck.Text = .CheckStockID.ToString
                        Me.optCheck.Checked = True
                    Else
                        Me.optChash.Checked = True
                    End If

                End With
            Catch ex As Exception
                MsgBox("No se pudo cargar el egreso a anular" & ex.ToString)
            Finally
                objTreasury = Nothing
            End Try
        End Sub


#End Region

        Private Sub tabListDetail_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles tabListDetail.Click
            If Me.tabListDetail.SelectedTab Is Me.tabDetail Then
                Me.tabDetail.Enabled = False
            End If
        End Sub

#Region "MANEJO DE CHEQUES"
        Private Sub mLoadStock(ByVal strTreasuryAccounts As String,
                                 ByVal intBanckID As Integer)
            Dim objStockCheck As New Checks.clsCheckStock
            Dim dsStockCheck As DataSet

            Try
                With objStockCheck
                    .UdlFileName = gstrBackOfficeUDLName
                    .AccountNumber = strTreasuryAccounts
                    .BankID = intBanckID
                    .AgencyBranchID = gintTravelAgencyBranchID
                    dsStockCheck = .ListChecksToIssue()
                End With

                If dsStockCheck.Tables(0).Rows.Count = 0 Then
                    Me.cboListStockCheck.Enabled = False
                    Exit Sub
                Else

                    RemoveHandler cboListStockCheck.SelectedIndexChanged, AddressOf cboListStockCheck_SelectedIndexChanged

                    Me.cboListStockCheck.DataSource = Nothing
                    Me.cboListStockCheck.Items.Clear()
                    Me.cboListStockCheck.DataSource = dsStockCheck.Tables(0)
                    Me.cboListStockCheck.Refresh()
                    Me.cboListStockCheck.DisplayMember = "CheckNumber"
                    Me.cboListStockCheck.ValueMember = "ID"

                    AddHandler cboListStockCheck.SelectedIndexChanged, AddressOf cboListStockCheck_SelectedIndexChanged

                    Me.cboListStockCheck.Enabled = True
                    Me.cboListStockCheck.SelectedIndex = -1
                    Me.cboListStockCheck.SelectedIndex = 0

                End If
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                objStockCheck = Nothing
                dsStockCheck = Nothing
            End Try
        End Sub

        Private Sub UpDateCheckState(ByVal intID As Integer, ByVal intStateID As Integer)
            Dim objStockCheck As New Checks.clsCheckStock
            Dim dsStockCheck As DataSet

            Try
                With objStockCheck
                    .UdlFileName = gstrBackOfficeUDLName
                    .ID = intID
                    .StateID = intStateID
                    .AgencyBranchID = gintTravelAgencyBranchID
                    .UpDateCheckState()
                End With
            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
        End Sub

        Private Sub cboListStockCheck_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cboListStockCheck.SelectedIndexChanged
            If Me.cboListStockCheck.Enabled = True Then
                If Me.cboListStockCheck.SelectedValue > 0 Then
                    Call CheckStates()
                End If
            End If
        End Sub

        Private Sub CheckStates()
            mArrCheckNumber(0) = mArrCheckNumber(1)
            mArrCheckNumber(1) = Me.cboListStockCheck.SelectedValue

            If mArrCheckNumber(0) > 0 Then
                Call UpDateCheckState(mArrCheckNumber(0), 1)
            End If

            Call UpDateCheckState(Me.cboListStockCheck.SelectedValue, 4)
        End Sub
#End Region

        Private Sub frmOutcome_Closing(ByVal sender As Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles MyBase.Closing
            If Me.cboListStockCheck.Enabled = True Then
                Call UpDateCheckState(Me.cboListStockCheck.SelectedValue, 1)
            End If
        End Sub

#Region "FACTURAS A PAGAR"
        Private Sub btnBills_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnBills.Click
            AddBill()
            TotalBills()
        End Sub

        Private Sub CreateInvoiceDataset()
            Dim objInvoice As New Treasury.clsCreateTreassuryDatasets
            mdsInvoice = objInvoice.CreateInvoiceDataset
            mdsInvoicewithBalance = objInvoice.CreateInvoiceDataset
            objInvoice = Nothing
        End Sub

        Private Sub AddBill()
            If mintThirdPartyID > 0 Then
                If VerifyIfSupplierWihtBills(mintThirdPartyID) = True Then
                    MsgBox("¡El cliente seleccionado no tiene facturas pendientes de pago!")
                Else
                    Dim objNewForm As New frmSupplierBills

                    objNewForm.mdatDate = Me.dtmDate.Value
                    objNewForm.Invoice = mdsInvoice 'mdsInvoicewithBalance
                    objNewForm.InvoicewithBalance = mdsInvoicewithBalance
                    objNewForm.CustomerName = Me.txtFirstName.Text '& " " & Me.txtLastname.Text
                    objNewForm.ThirdPartyID = mintThirdPartyID
                    objNewForm.ShowDialog()
                    mdsInvoice = objNewForm.Invoice
                    mdsInvoicewithBalance = objNewForm.InvoicewithBalance
                    Call ListBillsToPay()
                    Call TotalBills()
                    mdecTotalBilling = objNewForm.TotalBilling
                    objNewForm = Nothing
                End If

            Else
                MsgBox("¡Debe seleccionar un cliente!")
            End If
        End Sub
        Public Function VerifyInvoiceCoin()

        End Function
        Public Function VerifyIfSupplierWihtBills(ByVal intThirdPartyID As Integer) As Boolean
            Dim blnVerify As Boolean = False
            Dim objListSupplierBalance As CXP.clsPaymentForSupplier

            Try
                objListSupplierBalance = New CXP.clsPaymentForSupplier
                objListSupplierBalance.UdlFileName = gstrBackOfficeUDLName
                objListSupplierBalance.TravelAgencyBranchID = gintTravelAgencyBranchID
                objListSupplierBalance.ThirdPartyID = mintThirdPartyID

                If objListSupplierBalance.ListBalanceSupplier.Tables(0).Rows.Count = 0 Then
                    blnVerify = True
                End If

            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                objListSupplierBalance = Nothing
            End Try
            Return blnVerify
        End Function

        Private Sub TotalBills()
            Dim intIndex As Integer
            Dim decSumValueToPay As Decimal = 0.0
            For intIndex = 0 To mdsInvoice.Tables(0).Rows.Count - 1
                decSumValueToPay = decSumValueToPay + CType(mdsInvoice.Tables(0).Rows(intIndex).Item("ValorAplicado"), Decimal)
            Next
            Me.txtTotalBills.Text = Format(decSumValueToPay, "###,###,###.00")
            mdecTotalBills = decSumValueToPay
            If mdecTotalBills > 0 Then
                txtPaymentValue.Text = Format(mdecTotalBills, "###,###,###.00")
            End If
        End Sub

        Private Function ListBillsToPay(Optional ByVal strName As String = "")
            Dim dsDataSet As New DataSet
            Dim intIndex As Integer
            Dim drRow As DataRow

            If mintThirdPartyID > 0 Then
                If IsNothing(mdsInvoice) = False Then
                    dtGridInvoice.DataSource = mdsInvoice.Tables(0)
                    dtGridInvoice.TableStyles(0).MappingName = mdsInvoice.Tables(0).TableName
                    dtGridInvoice.TableStyles(0).GridColumnStyles(0).MappingName = "InvoiceNumber"
                    dtGridInvoice.TableStyles(0).GridColumnStyles(1).MappingName = "BalanceValue"
                    dtGridInvoice.TableStyles(0).GridColumnStyles(2).MappingName = "ValorAplicado"
                End If
            End If
        End Function
#End Region

        Private Sub txtPaymentValue_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtPaymentValue.KeyPress
            Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
            KeyAscii = CShort(gSingleNumbers(KeyAscii))
            If KeyAscii = 0 Then
                e.Handled = True
            End If
        End Sub

        Private Sub txtPaymentValue_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtPaymentValue.LostFocus
            txtPaymentValue.Text = Format(Val(txtPaymentValue.Text), "###,###,###.0000") 'Modificacion rfa
        End Sub

        Private Sub LoadTRM()
            Dim objTreasury As New TreasuryAccounts.clsTreasuryAccounts
            Dim strCoinIATACode As String
            Me.txtTRM.Enabled = False
            Try
                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.AgencyBranchID = gintTravelAgencyBranchID
                objTreasury.BankID = ReturnBankID(Me.cboListTreasuryAccounts.SelectedValue)
                objTreasury.Number = ReturnAccountNumber(Me.cboListTreasuryAccounts.SelectedValue)
                objTreasury.LoadAccountCoin()
                strCoinIATACode = objTreasury.CoinIATACode

            Catch ex As Exception
                MsgBox("!No se pudo cargar la moneda de la cuenta¡")
            End Try

            If mstrLocalCoin = strCoinIATACode Then
                Me.txtTRM.Enabled = False
                Me.txtTRM.Text = 0.0
            Else
                Try
                    Me.txtTRM.Enabled = True
                    objTreasury.UdlFileName = gstrBackOfficeUDLName
                    objTreasury.AgencyBranchID = gintTravelAgencyBranchID
                    objTreasury.CoinIATACode = strCoinIATACode
                    objTreasury.LoadTRM()

                    If (objTreasury.TRM) > 0 Then
                        Me.txtTRM.Text = Format(objTreasury.TRM, "###,###,###.0000")
                    Else
                        Me.txtTRM.Text = 0.0
                    End If

                Catch ex As Exception
                    MsgBox(ex.Message) '"!No se pudo cargar el TRM para hoy¡"
                Finally
                    objTreasury = Nothing
                End Try
            End If
        End Sub

        Private Sub txtTRM_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtTRM.KeyPress
            Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
            KeyAscii = CShort(gSingleNumbers(KeyAscii))
            If KeyAscii = 0 Then
                e.Handled = True
            End If
        End Sub

        Private Sub txtTRM_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtTRM.LostFocus
            txtTRM.Text = Format(CDec(txtTRM.Text), "###,###,###.0000") 'Modificacion rfa
        End Sub

        Private Function VerifyIfDateClosed() As Boolean
            Dim objTreasury As New Treasury.clsClosing

            Try
                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.AgencyBranchID = gintTravelAgencyBranchID
                objTreasury.InitialDate = Me.dtmDate.Value
                objTreasury.AccountNumber = Me.ReturnAccountNumber(cboListTreasuryAccounts.Text)

                Return objTreasury.VerifyIFClosedByTime

            Catch ex As Exception
                MsgBox(ex.ToString)
            Finally
                objTreasury = Nothing
            End Try
        End Function

        Private Sub dtmDate_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dtmDate.ValueChanged
            If DateDiff(DateInterval.DayOfYear, Date.Today, Me.dtmDate.Value) < 0 Then
                'If VerifyIfDateClosed() = True Then
                '  MsgBox("No se puede realizar el Egreso de caja para el día" & "  " & Me.dtmDate.Text & "  " & ". ¡Ya existe cierre de caja o contable!", MsgBoxStyle.Exclamation)
                '  SetNewDate()
                'End If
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
                    If MsgBox("¡Si cambia la fecha, debe seleccionar de nuevo las facturas y la contabilización!", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
                        Call CreateSettlementsDS()
                        Call CreateInvoiceDataset()
                        Call ListBillsToPay()

                        AddBill()
                    End If
                End If
            End If
        End Function

        Private Sub cmdPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdPrint.Click
            If Not IsNothing(grdList.CurrentCell) Then
                Call FillFinalDN()

                Try
                    mintDocumentNumber = grdList.Item(grdList.CurrentCell.RowNumber, 1)
                    Dim intBankID As Integer = CInt(grdList.Item(grdList.CurrentCell.RowNumber, 6))
                    Dim strBankAccount As String = CStr(grdList.Item(grdList.CurrentCell.RowNumber, 3))
                    Dim decValue As Decimal = CDec(grdList.Item(grdList.CurrentCell.RowNumber, 4))

                    Dim objForm As New frmPrintOutcome
                    objForm.DocumentNumber = mintDocumentNumber
                    objForm.AccountNumber = strBankAccount
                    objForm.Value = decValue
                    objForm.BankID = intBankID
                    'objForm.MdiParent = Me.MdiParent

                    objForm.ReportType = 1

                    objForm.ShowDialog()
                    'objForm = Nothing

                Catch ex As Exception
                    MsgBox("Error al imprimir el documento" & ex.ToString)
                End Try

            End If
        End Sub

        Private Function PrintReportOutCome(ByVal intInitial As Integer, ByVal intFinal As Integer)
            Dim rptReport As New Integra_Report.Integra_report.ReportDocument
            Dim oCrParam As New CrystalDecisions.Shared.ParameterField
            Dim oStringBuilder As New System.Text.StringBuilder
            Dim strReportPath As String = "\Reports\Treasury\"
            Dim dsState As DataSet
            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            Dim objparameter As SqlClient.SqlParameter
            Dim amount As Decimal
            Dim namecoin As String
            Dim objfrmReportView As frmReportView
            Dim checkFile As String
            Dim strMontoLetras As String

            Try
                If Not IsNothing(grdList.CurrentCell) Then
                    objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
                    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                    objParameters = New Collection

                    AddParameter("@DocumentNumber", DbType.String, grdList.Item(grdList.CurrentCell.RowNumber, 1), ParameterDirection.Input)
                    AddParameter("@Amount", DbType.Decimal, 0, ParameterDirection.Output)
                    AddParameter("@NameCoin", DbType.String, "xxxxxxxxxxxxxxxxxxxx", ParameterDirection.InputOutput)

                    objDatabase.SPName = "sp_AmountforEgresos"

                    If objDatabase.ExecuteSP(objParameters) Then
                        objparameter = objParameters.Item(2)
                        amount = objparameter.Value
                        objparameter = objParameters.Item(3)
                        namecoin = objparameter.Value
                    Else
                        Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
                        Return False
                    End If

                    namecoin = namecoin.ToUpper()

                    strMontoLetras = ValorLetras(amount, namecoin)

                    If LoadReportToPrint() = True Then
                        checkFile = Dir$(Application.StartupPath & strReportPath & mstrReportName)

                        If checkFile.ToUpper = mstrReportName.ToUpper Then
                            rptReport.Load(Directory.GetCurrentDirectory().ToString() & strReportPath & "rptEgreso.rpt")
                            rptReport.SetParameterValue("InitialDN", intInitial)
                            rptReport.SetParameterValue("FinalDN", intFinal)
                            rptReport.SetParameterValue("AgencyBranchID", gintTravelAgencyBranchID)
                            rptReport.SetParameterValue("MontoLetras", strMontoLetras)

                            objfrmReportView = New frmReportView
                            objfrmReportView.MdiParent = Me.MdiParent
                            objfrmReportView.Source = rptReport
                            'objfrmReportView.crvReportView.RefreshReport()
                            objfrmReportView.Show()
                        Else
                            MessageBox.Show("El Archivo de Impresión " & mstrReportName & " No Se encuentra Instalado", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        End If
                    Else
                        MessageBox.Show("No se pudo cargar El Archivo de Impresión ", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    End If
                Else
                    MessageBox.Show("Falta Selecionar el Numero del Egreso a Imprimir", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
            Catch ex As Exception
                MessageBox.Show(ex.Message)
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

        Private Function LoadReportToPrint() As Boolean
            Dim strReportPath As String
            Dim strReportName As String
            Dim blnOk As Boolean = True
            Dim objReportFormats As New Checks.clsChecksPrinting
            Dim strAccountNumber As String
            Dim intBankID As Integer
            Dim drDocumentNumber() As DataRow

            Try
                drDocumentNumber = mdsDocumentNumber.Tables(0).Select("DocumentNumber=" & grdList.Item(grdList.CurrentCell.RowNumber, 1))

                strAccountNumber = drDocumentNumber(0).Item("AccountNumber")
                intBankID = drDocumentNumber(0).Item("BankID")
                objReportFormats.UdlFileName = gstrBackOfficeUDLName
                objReportFormats.AgencyID = gintTravelAgencyID
                objReportFormats.ReportTypeID = 1
                objReportFormats.AccountNumber = strAccountNumber
                objReportFormats.BankID = intBankID
                objReportFormats.LoadReportToPrint()

                With objReportFormats
                    mstrReportName = .ReportName
                End With

                If Len(mstrReportName) > 0 Then
                    Return True
                Else
                    Throw New System.Exception("La cuenta Selecionada no tiene Formato de Cheque, revise la configuración en Impresión de Cheques y Egresos")
                    Return False
                End If

            Catch ex As Exception
                MessageBox.Show("La cuenta Selecionada no tiene Formato de Cheque, revise la configuración en Impresión de Cheques y Egresos", "", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Finally
                objReportFormats = Nothing
            End Try
        End Function

        Private Sub FillFinalDN()
            Dim objTreasury As New Treasury.clsRC

            Try
                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.TravelAgencyBranchID = gintTravelAgencyBranchID
                objTreasury.AccountingDocumentID = 5 'Egreso
                mdsDocumentNumber = objTreasury.ListTreasuryDocumentsNumbers

            Catch ex As Exception
                MsgBox("No se pudo cargar el Egreso de caja:" & ex.ToString)
            End Try
        End Sub

        Private Sub txtIdentification_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtIdentification.Leave
            LoadCustomer()
        End Sub
        Private Sub txtIdentification_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtIdentification.KeyPress
            If e.KeyChar = Microsoft.VisualBasic.ChrW(13) Then
                LoadCustomer()
            End If
        End Sub

        Private Sub LoadCustomer()
            Dim objThridParty As New ThirdParties.clsThirdParties

            If Len(txtIdentification.Text) > 0 Then
                Try
                    With objThridParty
                        .UdlFileName = gstrBackOfficeUDLName
                        .DocumentNumber = txtIdentification.Text
                        .DocumentTypeID = 0
                        .LoadByDocumentNumber()

                        mintThirdPartyID = .ID
                        Me.txtFirstName.Text = .FirstName & " " & .LastName
                        Me.txtIdentification.Text = .DocumentNumber
                        Me.txtBeneficiary.Text = Me.txtFirstName.Text

                        If mintThirdPartyID > 0 Then
                            'Me.mdsInvoice = Nothing
                            Call ListBillsToPay()
                            Call ListIssuedChecks(mintThirdPartyID)
                        Else
                            MsgBox("No se encontro el tercero con documento: " & Me.txtIdentification.Text)
                        End If

                    End With

                Catch ex As Exception
                    Call NewItem()
                    MessageBox.Show("Tercero no encontrado")
                Finally
                    objThridParty = Nothing
                End Try
            End If
        End Sub



    End Class

End Namespace


