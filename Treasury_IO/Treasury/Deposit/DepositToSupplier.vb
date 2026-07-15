Imports CrystalDecisions.CrystalReports.Engine
Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.IO

Namespace Treasury_IO
    Public Class frmDepositToSupplier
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
        Friend WithEvents tabList As System.Windows.Forms.TabPage
        Friend WithEvents tabDetail As System.Windows.Forms.TabPage
        Friend WithEvents lblCustomer As IntegraMenuUserC.uscLabel
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn4 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn5 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents cmdSearchCustomer As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents lblValue As IntegraMenuUserC.uscLabel
        Friend WithEvents grdGrilla As System.Windows.Forms.DataGrid
        Friend WithEvents DataGridTextBoxColumn6 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents tabListDetail As System.Windows.Forms.TabControl
        Friend WithEvents DataGridTextBoxColumn7 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn8 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn9 As System.Windows.Forms.DataGridTextBoxColumn
        Private WithEvents btnDevolutions As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents DataGridTextBoxColumn10 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn11 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn12 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn13 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn14 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn15 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents Deposits As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DepositMovements As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents Label1 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtSaldo As System.Windows.Forms.TextBox
        Friend WithEvents lblCheckNumber As IntegraMenuUserC.uscLabel
        Friend WithEvents cboListStockCheck As System.Windows.Forms.ComboBox
        Friend WithEvents cboListTreasuryAccounts As System.Windows.Forms.ComboBox
        Friend WithEvents Label2 As IntegraMenuUserC.uscLabel
        Friend WithEvents optCheck As System.Windows.Forms.RadioButton
        Friend WithEvents optChash As System.Windows.Forms.RadioButton
        Friend WithEvents txtTotalAmount As System.Windows.Forms.TextBox
        Friend WithEvents txtBeneficiary As System.Windows.Forms.TextBox
        Friend WithEvents lblBeneficiary As IntegraMenuUserC.uscLabel
        Friend WithEvents DataGridTextBoxColumn16 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn17 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents lblTRM As IntegraMenuUserC.uscLabel
        Friend WithEvents txtTRM As System.Windows.Forms.TextBox
        Friend WithEvents lblRCDate As IntegraMenuUserC.uscLabel
        Friend WithEvents dtmDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents btnPrintMOvements As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtIdentification As System.Windows.Forms.TextBox
        Friend WithEvents Label3 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtSupplier As System.Windows.Forms.TextBox
        Friend WithEvents DataGridTextBoxColumn18 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents lblObservaciones As IntegraMenuUserC.uscLabel
        Friend WithEvents txtObservaciones As System.Windows.Forms.TextBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmDepositToSupplier))
        Me.tabListDetail = New System.Windows.Forms.TabControl()
        Me.tabList = New System.Windows.Forms.TabPage()
        Me.btnDevolutions = New IntegraMenuUserC.uscIntegraBoton()
        Me.grdGrilla = New System.Windows.Forms.DataGrid()
        Me.Deposits = New System.Windows.Forms.DataGridTableStyle()
        Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn17 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn5 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn6 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn7 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn8 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn9 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn16 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DepositMovements = New System.Windows.Forms.DataGridTableStyle()
        Me.DataGridTextBoxColumn10 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn11 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn12 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn13 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn14 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn15 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn18 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.btnPrintMOvements = New IntegraMenuUserC.uscIntegraBoton()
        Me.tabDetail = New System.Windows.Forms.TabPage()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.lblObservaciones = New IntegraMenuUserC.uscLabel()
        Me.txtObservaciones = New System.Windows.Forms.TextBox()
        Me.Label3 = New IntegraMenuUserC.uscLabel()
        Me.txtSupplier = New System.Windows.Forms.TextBox()
        Me.lblRCDate = New IntegraMenuUserC.uscLabel()
        Me.dtmDate = New System.Windows.Forms.DateTimePicker()
        Me.lblTRM = New IntegraMenuUserC.uscLabel()
        Me.txtTRM = New System.Windows.Forms.TextBox()
        Me.txtBeneficiary = New System.Windows.Forms.TextBox()
        Me.lblBeneficiary = New IntegraMenuUserC.uscLabel()
        Me.optCheck = New System.Windows.Forms.RadioButton()
        Me.optChash = New System.Windows.Forms.RadioButton()
        Me.Label1 = New IntegraMenuUserC.uscLabel()
        Me.txtSaldo = New System.Windows.Forms.TextBox()
        Me.lblCheckNumber = New IntegraMenuUserC.uscLabel()
        Me.cboListStockCheck = New System.Windows.Forms.ComboBox()
        Me.cboListTreasuryAccounts = New System.Windows.Forms.ComboBox()
        Me.Label2 = New IntegraMenuUserC.uscLabel()
        Me.lblValue = New IntegraMenuUserC.uscLabel()
        Me.txtTotalAmount = New System.Windows.Forms.TextBox()
        Me.cmdSearchCustomer = New IntegraMenuUserC.uscIntegraBoton()
        Me.txtIdentification = New System.Windows.Forms.TextBox()
        Me.lblCustomer = New IntegraMenuUserC.uscLabel()
        Me.tabListDetail.SuspendLayout
        Me.tabList.SuspendLayout
        CType(Me.grdGrilla,System.ComponentModel.ISupportInitialize).BeginInit
        Me.tabDetail.SuspendLayout
        Me.GroupBox1.SuspendLayout
        Me.SuspendLayout
        '
        'imageList1
        '
        Me.imageList1.ImageStream = CType(resources.GetObject("imageList1.ImageStream"),System.Windows.Forms.ImageListStreamer)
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
        Me.tabListDetail.Controls.Add(Me.tabDetail)
            Me.tabListDetail.Dock = System.Windows.Forms.DockStyle.Fill
            Me.tabListDetail.Location = New System.Drawing.Point(0, 59)
            Me.tabListDetail.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.tabListDetail.Name = "tabListDetail"
            Me.tabListDetail.SelectedIndex = 0
            Me.tabListDetail.Size = New System.Drawing.Size(973, 649)
            Me.tabListDetail.TabIndex = 0
            '
            'tabList
            '
            Me.tabList.Controls.Add(Me.btnDevolutions)
            Me.tabList.Controls.Add(Me.grdGrilla)
            Me.tabList.Controls.Add(Me.btnPrintMOvements)
            Me.tabList.Location = New System.Drawing.Point(4, 26)
            Me.tabList.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.tabList.Name = "tabList"
            Me.tabList.Size = New System.Drawing.Size(965, 619)
            Me.tabList.TabIndex = 0
            Me.tabList.Text = "Lista"
            '
            'btnDevolutions
            '
            Me.btnDevolutions.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.btnDevolutions.Location = New System.Drawing.Point(776, 577)
            Me.btnDevolutions.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.btnDevolutions.Name = "btnDevolutions"
            Me.btnDevolutions.Size = New System.Drawing.Size(167, 27)
            Me.btnDevolutions.TabIndex = 1
            Me.btnDevolutions.Text = "Anular"
            '
            'grdGrilla
            '
            Me.grdGrilla.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.grdGrilla.CaptionText = "Depositos a Proveedores"
            Me.grdGrilla.DataMember = ""
            Me.grdGrilla.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdGrilla.Location = New System.Drawing.Point(4, 4)
            Me.grdGrilla.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.grdGrilla.Name = "grdGrilla"
            Me.grdGrilla.Size = New System.Drawing.Size(954, 566)
            Me.grdGrilla.TabIndex = 0
            Me.grdGrilla.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.Deposits, Me.DepositMovements})
            '
            'Deposits
            '
            Me.Deposits.DataGrid = Me.grdGrilla
            Me.Deposits.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3, Me.DataGridTextBoxColumn17, Me.DataGridTextBoxColumn4, Me.DataGridTextBoxColumn5, Me.DataGridTextBoxColumn6, Me.DataGridTextBoxColumn7, Me.DataGridTextBoxColumn8, Me.DataGridTextBoxColumn9, Me.DataGridTextBoxColumn16})
            Me.Deposits.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn1
            '
            Me.DataGridTextBoxColumn1.Format = ""
            Me.DataGridTextBoxColumn1.FormatInfo = Nothing
            Me.DataGridTextBoxColumn1.HeaderText = "ID"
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
            Me.DataGridTextBoxColumn3.HeaderText = "TerceroID"
            Me.DataGridTextBoxColumn3.Width = 0
            '
            'DataGridTextBoxColumn17
            '
            Me.DataGridTextBoxColumn17.Format = ""
            Me.DataGridTextBoxColumn17.FormatInfo = Nothing
            Me.DataGridTextBoxColumn17.HeaderText = "Nombre"
            Me.DataGridTextBoxColumn17.Width = 75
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
            Me.DataGridTextBoxColumn7.HeaderText = "Moneda  "
            Me.DataGridTextBoxColumn7.Width = 50
            '
            'DataGridTextBoxColumn8
            '
            Me.DataGridTextBoxColumn8.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn8.Format = ""
            Me.DataGridTextBoxColumn8.FormatInfo = Nothing
            Me.DataGridTextBoxColumn8.HeaderText = "Documento "
            Me.DataGridTextBoxColumn8.Width = 75
            '
            'DataGridTextBoxColumn9
            '
            Me.DataGridTextBoxColumn9.Format = ""
            Me.DataGridTextBoxColumn9.FormatInfo = Nothing
            Me.DataGridTextBoxColumn9.Width = 0
            '
            'DataGridTextBoxColumn16
            '
            Me.DataGridTextBoxColumn16.Format = ""
            Me.DataGridTextBoxColumn16.FormatInfo = Nothing
            Me.DataGridTextBoxColumn16.HeaderText = "Estado"
            Me.DataGridTextBoxColumn16.Width = 80
            '
            'DepositMovements
            '
            Me.DepositMovements.DataGrid = Me.grdGrilla
            Me.DepositMovements.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn10, Me.DataGridTextBoxColumn11, Me.DataGridTextBoxColumn12, Me.DataGridTextBoxColumn13, Me.DataGridTextBoxColumn14, Me.DataGridTextBoxColumn15, Me.DataGridTextBoxColumn18})
            Me.DepositMovements.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn10
            '
            Me.DataGridTextBoxColumn10.Format = ""
            Me.DataGridTextBoxColumn10.FormatInfo = Nothing
            Me.DataGridTextBoxColumn10.HeaderText = "ID"
            Me.DataGridTextBoxColumn10.Width = 0
            '
            'DataGridTextBoxColumn11
            '
            Me.DataGridTextBoxColumn11.Format = ""
            Me.DataGridTextBoxColumn11.FormatInfo = Nothing
            Me.DataGridTextBoxColumn11.HeaderText = "Fecha"
            Me.DataGridTextBoxColumn11.Width = 65
            '
            'DataGridTextBoxColumn12
            '
            Me.DataGridTextBoxColumn12.Format = ""
            Me.DataGridTextBoxColumn12.FormatInfo = Nothing
            Me.DataGridTextBoxColumn12.HeaderText = "Recibo"
            Me.DataGridTextBoxColumn12.Width = 75
            '
            'DataGridTextBoxColumn13
            '
            Me.DataGridTextBoxColumn13.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn13.Format = ""
            Me.DataGridTextBoxColumn13.FormatInfo = Nothing
            Me.DataGridTextBoxColumn13.Width = 0
            '
            'DataGridTextBoxColumn14
            '
            Me.DataGridTextBoxColumn14.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn14.Format = "###,###,###,###.00"
            Me.DataGridTextBoxColumn14.FormatInfo = Nothing
            Me.DataGridTextBoxColumn14.HeaderText = "Crédito"
            Me.DataGridTextBoxColumn14.Width = 75
            '
            'DataGridTextBoxColumn15
            '
            Me.DataGridTextBoxColumn15.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn15.Format = "###,###,###,###.00"
            Me.DataGridTextBoxColumn15.FormatInfo = Nothing
            Me.DataGridTextBoxColumn15.HeaderText = "Débito"
            Me.DataGridTextBoxColumn15.Width = 75
            '
            'DataGridTextBoxColumn18
            '
            Me.DataGridTextBoxColumn18.Format = ""
            Me.DataGridTextBoxColumn18.FormatInfo = Nothing
            Me.DataGridTextBoxColumn18.HeaderText = "Observaciones"
            Me.DataGridTextBoxColumn18.ReadOnly = True
            Me.DataGridTextBoxColumn18.Width = 120
            '
            'btnPrintMOvements
            '
            Me.btnPrintMOvements.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.btnPrintMOvements.Location = New System.Drawing.Point(601, 577)
            Me.btnPrintMOvements.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.btnPrintMOvements.Name = "btnPrintMOvements"
            Me.btnPrintMOvements.Size = New System.Drawing.Size(167, 27)
            Me.btnPrintMOvements.TabIndex = 4
            Me.btnPrintMOvements.Text = "Imprimir"
            '
            'tabDetail
            '
            Me.tabDetail.Controls.Add(Me.GroupBox1)
            Me.tabDetail.Location = New System.Drawing.Point(4, 26)
            Me.tabDetail.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.tabDetail.Name = "tabDetail"
            Me.tabDetail.Size = New System.Drawing.Size(965, 619)
            Me.tabDetail.TabIndex = 1
            Me.tabDetail.Text = "Detalle"
            '
            'GroupBox1
            '
            Me.GroupBox1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.GroupBox1.Controls.Add(Me.lblObservaciones)
            Me.GroupBox1.Controls.Add(Me.txtObservaciones)
            Me.GroupBox1.Controls.Add(Me.Label3)
            Me.GroupBox1.Controls.Add(Me.txtSupplier)
            Me.GroupBox1.Controls.Add(Me.lblRCDate)
            Me.GroupBox1.Controls.Add(Me.dtmDate)
            Me.GroupBox1.Controls.Add(Me.lblTRM)
            Me.GroupBox1.Controls.Add(Me.txtTRM)
            Me.GroupBox1.Controls.Add(Me.txtBeneficiary)
            Me.GroupBox1.Controls.Add(Me.lblBeneficiary)
            Me.GroupBox1.Controls.Add(Me.optCheck)
            Me.GroupBox1.Controls.Add(Me.optChash)
            Me.GroupBox1.Controls.Add(Me.Label1)
            Me.GroupBox1.Controls.Add(Me.txtSaldo)
            Me.GroupBox1.Controls.Add(Me.lblCheckNumber)
            Me.GroupBox1.Controls.Add(Me.cboListStockCheck)
            Me.GroupBox1.Controls.Add(Me.cboListTreasuryAccounts)
            Me.GroupBox1.Controls.Add(Me.Label2)
            Me.GroupBox1.Controls.Add(Me.lblValue)
            Me.GroupBox1.Controls.Add(Me.txtTotalAmount)
            Me.GroupBox1.Controls.Add(Me.cmdSearchCustomer)
            Me.GroupBox1.Controls.Add(Me.txtIdentification)
            Me.GroupBox1.Controls.Add(Me.lblCustomer)
            Me.GroupBox1.Location = New System.Drawing.Point(4, 3)
            Me.GroupBox1.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Padding = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.GroupBox1.Size = New System.Drawing.Size(954, 609)
            Me.GroupBox1.TabIndex = 10001
            Me.GroupBox1.TabStop = False
            '
            'lblObservaciones
            '
            Me.lblObservaciones.AutoSize = True
            Me.lblObservaciones.Location = New System.Drawing.Point(23, 377)
            Me.lblObservaciones.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblObservaciones.Name = "lblObservaciones"
            Me.lblObservaciones.Size = New System.Drawing.Size(107, 17)
            Me.lblObservaciones.TabIndex = 3033
            Me.lblObservaciones.Text = "Observaciones:"
            Me.lblObservaciones.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'txtObservaciones
            '
            Me.txtObservaciones.Location = New System.Drawing.Point(171, 374)
            Me.txtObservaciones.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtObservaciones.Name = "txtObservaciones"
            Me.txtObservaciones.Size = New System.Drawing.Size(329, 23)
            Me.txtObservaciones.TabIndex = 3032
            '
            'Label3
            '
            Me.Label3.AutoSize = True
            Me.Label3.Location = New System.Drawing.Point(23, 29)
            Me.Label3.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label3.Name = "Label3"
            Me.Label3.Size = New System.Drawing.Size(94, 17)
            Me.Label3.TabIndex = 3029
            Me.Label3.Text = "Identificación:"
            '
            'txtSupplier
            '
            Me.txtSupplier.Enabled = False
            Me.txtSupplier.Location = New System.Drawing.Point(172, 63)
            Me.txtSupplier.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtSupplier.Name = "txtSupplier"
            Me.txtSupplier.Size = New System.Drawing.Size(329, 23)
            Me.txtSupplier.TabIndex = 3028
            '
            'lblRCDate
            '
            Me.lblRCDate.AutoSize = True
            Me.lblRCDate.Location = New System.Drawing.Point(23, 139)
            Me.lblRCDate.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblRCDate.Name = "lblRCDate"
            Me.lblRCDate.Size = New System.Drawing.Size(51, 17)
            Me.lblRCDate.TabIndex = 3027
            Me.lblRCDate.Text = "Fecha:"
            '
            'dtmDate
            '
            Me.dtmDate.CustomFormat = "dd/MM/yyyy"
            Me.dtmDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtmDate.Location = New System.Drawing.Point(172, 131)
            Me.dtmDate.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.dtmDate.Name = "dtmDate"
            Me.dtmDate.Size = New System.Drawing.Size(181, 23)
            Me.dtmDate.TabIndex = 4
            '
            'lblTRM
            '
            Me.lblTRM.AutoSize = True
            Me.lblTRM.Location = New System.Drawing.Point(23, 344)
            Me.lblTRM.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblTRM.Name = "lblTRM"
            Me.lblTRM.Size = New System.Drawing.Size(42, 17)
            Me.lblTRM.TabIndex = 3023
            Me.lblTRM.Text = "TRM:"
            '
            'txtTRM
            '
            Me.txtTRM.Location = New System.Drawing.Point(172, 340)
            Me.txtTRM.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtTRM.MaxLength = 12
            Me.txtTRM.Name = "txtTRM"
            Me.txtTRM.Size = New System.Drawing.Size(180, 23)
            Me.txtTRM.TabIndex = 11
            '
            'txtBeneficiary
            '
            Me.txtBeneficiary.Enabled = False
            Me.txtBeneficiary.Location = New System.Drawing.Point(172, 97)
            Me.txtBeneficiary.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtBeneficiary.Name = "txtBeneficiary"
            Me.txtBeneficiary.Size = New System.Drawing.Size(329, 23)
            Me.txtBeneficiary.TabIndex = 3
            '
            'lblBeneficiary
            '
            Me.lblBeneficiary.AutoSize = True
            Me.lblBeneficiary.Location = New System.Drawing.Point(23, 103)
            Me.lblBeneficiary.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblBeneficiary.Name = "lblBeneficiary"
            Me.lblBeneficiary.Size = New System.Drawing.Size(86, 17)
            Me.lblBeneficiary.TabIndex = 3020
            Me.lblBeneficiary.Text = "Beneficiario:"
            '
            'optCheck
            '
            Me.optCheck.Location = New System.Drawing.Point(172, 165)
            Me.optCheck.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.optCheck.Name = "optCheck"
            Me.optCheck.Size = New System.Drawing.Size(139, 29)
            Me.optCheck.TabIndex = 5
            Me.optCheck.Text = "Cheque"
            '
            'optChash
            '
            Me.optChash.Location = New System.Drawing.Point(363, 165)
            Me.optChash.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.optChash.Name = "optChash"
            Me.optChash.Size = New System.Drawing.Size(139, 29)
            Me.optChash.TabIndex = 6
            Me.optChash.Text = "Efectivo"
            '
            'Label1
            '
            Me.Label1.AutoSize = True
            Me.Label1.Location = New System.Drawing.Point(23, 241)
            Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(48, 17)
            Me.Label1.TabIndex = 3017
            Me.Label1.Text = "Saldo:"
            '
            'txtSaldo
            '
            Me.txtSaldo.Enabled = False
            Me.txtSaldo.Location = New System.Drawing.Point(172, 237)
            Me.txtSaldo.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtSaldo.MaxLength = 20
            Me.txtSaldo.Name = "txtSaldo"
            Me.txtSaldo.Size = New System.Drawing.Size(181, 23)
            Me.txtSaldo.TabIndex = 8
            Me.txtSaldo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'lblCheckNumber
            '
            Me.lblCheckNumber.AutoSize = True
            Me.lblCheckNumber.Location = New System.Drawing.Point(23, 275)
            Me.lblCheckNumber.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblCheckNumber.Name = "lblCheckNumber"
            Me.lblCheckNumber.Size = New System.Drawing.Size(120, 17)
            Me.lblCheckNumber.TabIndex = 3015
            Me.lblCheckNumber.Text = "Stock de Cheque:"
            '
            'cboListStockCheck
            '
            Me.cboListStockCheck.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboListStockCheck.Enabled = False
            Me.cboListStockCheck.Location = New System.Drawing.Point(172, 271)
            Me.cboListStockCheck.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.cboListStockCheck.Name = "cboListStockCheck"
            Me.cboListStockCheck.Size = New System.Drawing.Size(328, 25)
            Me.cboListStockCheck.TabIndex = 9
            '
            'cboListTreasuryAccounts
            '
            Me.cboListTreasuryAccounts.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboListTreasuryAccounts.Location = New System.Drawing.Point(172, 201)
            Me.cboListTreasuryAccounts.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.cboListTreasuryAccounts.Name = "cboListTreasuryAccounts"
            Me.cboListTreasuryAccounts.Size = New System.Drawing.Size(329, 25)
            Me.cboListTreasuryAccounts.TabIndex = 7
            '
            'Label2
            '
            Me.Label2.AutoSize = True
            Me.Label2.Location = New System.Drawing.Point(23, 205)
            Me.Label2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(131, 17)
            Me.Label2.TabIndex = 3013
            Me.Label2.Text = "Número de Cuenta:"
            '
            'lblValue
            '
            Me.lblValue.AutoSize = True
            Me.lblValue.Location = New System.Drawing.Point(23, 310)
            Me.lblValue.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblValue.Name = "lblValue"
            Me.lblValue.Size = New System.Drawing.Size(45, 17)
            Me.lblValue.TabIndex = 23
            Me.lblValue.Text = "Valor:"
            '
            'txtTotalAmount
            '
            Me.txtTotalAmount.Location = New System.Drawing.Point(172, 306)
            Me.txtTotalAmount.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtTotalAmount.MaxLength = 12
            Me.txtTotalAmount.Name = "txtTotalAmount"
            Me.txtTotalAmount.Size = New System.Drawing.Size(180, 23)
            Me.txtTotalAmount.TabIndex = 10
            Me.txtTotalAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'cmdSearchCustomer
            '
            Me.cmdSearchCustomer.Location = New System.Drawing.Point(363, 27)
            Me.cmdSearchCustomer.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.cmdSearchCustomer.Name = "cmdSearchCustomer"
            Me.cmdSearchCustomer.Size = New System.Drawing.Size(32, 26)
            Me.cmdSearchCustomer.TabIndex = 2
            Me.cmdSearchCustomer.Text = "..."
            '
            'txtIdentification
            '
            Me.txtIdentification.Location = New System.Drawing.Point(172, 29)
            Me.txtIdentification.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtIdentification.Name = "txtIdentification"
            Me.txtIdentification.Size = New System.Drawing.Size(181, 23)
            Me.txtIdentification.TabIndex = 1
            '
            'lblCustomer
            '
            Me.lblCustomer.AutoSize = True
            Me.lblCustomer.Location = New System.Drawing.Point(23, 63)
            Me.lblCustomer.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblCustomer.Name = "lblCustomer"
            Me.lblCustomer.Size = New System.Drawing.Size(86, 17)
            Me.lblCustomer.TabIndex = 0
            Me.lblCustomer.Text = "Proveeedor:"
            '
            'frmDepositToSupplier
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 17.0!)
            Me.Controls.Add(Me.tabListDetail)
            Me.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.Name = "frmDepositToSupplier"
            Me.Size = New System.Drawing.Size(973, 708)
            Me.Controls.SetChildIndex(Me.tabListDetail, 0)
            Me.tabListDetail.ResumeLayout(false)
        Me.tabList.ResumeLayout(false)
        CType(Me.grdGrilla,System.ComponentModel.ISupportInitialize).EndInit
        Me.tabDetail.ResumeLayout(false)
        Me.GroupBox1.ResumeLayout(false)
        Me.GroupBox1.PerformLayout
        Me.ResumeLayout(false)

End Sub

#End Region

#Region "Variables"
        Private objParameters As Collection
        Dim mblnNumeroManual As Boolean = False
        Private mintItemNumber As Integer
        Private mintRowCount As Integer
        Private mintCustomerID As Integer = 0
        Private mintThirdpartyID As Integer = 0
        Private mintThirdPartyTypeID As Integer
        Private mintConceptID As Integer
        Private mstrCoinIATACode As String = "COP"
        Private mstrRC As String
        Private mdsDSRC As DataSet
        Private mintSupplierID As Integer
        Private mintDocumentNumber As Integer
        Private mdsConcepts As DataSet
        Private mintID As Integer = 0
        Private mstrLocalCoin As String

        '*******ARRAY CHEQUES SELECCIONADOS*******
        Dim mArrCheckNumber(1) As Object
        Private mintInitialCheck As Integer = 0
        Private mintFinalCheck As Integer = 0
        Private blnDelDepositSupplier As Boolean
        Const AnularDepositoProveedor = 259
        Private Accountnumber As String
        Private dsCuenta As DataSet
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
                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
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
                Case 6 'Editar
                    Call EditItem()
                    Me.tabListDetail.SelectedTab = Me.tabDetail
                Case 7 'Grabar
                    If DateDiff(DateInterval.DayOfYear, Date.Today, Me.dtmDate.Value) < 0 Then
                        If VerifyIfDateClosed() = True Then
                            MsgBox("No se puede realizar el recibo de caja para el día" & "  " & Me.dtmDate.Text & "  " & ". ¡Ya existe cierre de caja o contable!", MsgBoxStyle.Exclamation)
                            'Me.dtmDate.Value = Now
                            SetNewDate()
                        Else
                            If MsgBox("¿Esta seguro que desea realizar el deposito?", MsgBoxStyle.OkCancel) = MsgBoxResult.Ok Then
                                Call SaveItem()
                            End If
                        End If
                    Else
                        If MsgBox("¿Esta seguro que desea realizar el deposito?", MsgBoxStyle.OkCancel) = MsgBoxResult.Ok Then
                            Call SaveItem()
                        End If
                    End If
                Case 8 'Deshacer
                    Call ResetControls()
                Case 9 'Delete
                    ' Call DeleteItem()
                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub
#End Region

#Region "EVENTS"
        Private Sub frmCustomerCards_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Me.btnDevolutions.Visible = True
            Me.tabListDetail.SelectedTab = Me.tabList
            Me.tabList.Enabled = True
            Me.tabDetail.Enabled = False
            mstrLocalCoin = LoadLocalCoin()




            Me.dtmDate.Value = Date.Now
            Me.dtmDate.MaxDate = New Date(Now.Year, Now.Month, Now.Day, 23, 59, 59, 999)
            Me.dtmDate.ShowUpDown = True

            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
            Call gTlbSaveToolBarState(Me.Name)

            Dim oItem As Object

            For Each oItem In gcolPermission
                If oItem.code = AnularDepositoProveedor Then    'anulacion
                    blnDelDepositSupplier = True
                End If
            Next
        End Sub

        Private Sub cmdSearchCustomer_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSearchCustomer.Click
            SearchCustomer()
        End Sub
#End Region

#Region "Methods"

        Private Sub Search()
            Dim dsDeposits As New DataSet
            Dim objNewForm As New frmSearchDeposit
            Dim blnSearchOK As Boolean = False

            Me.tabListDetail.SelectedTab = Me.tabList
            Me.tabList.Enabled = True
            Me.tabDetail.Enabled = False
            objNewForm.AccountingDocumentID = 5
            objNewForm.IssuedRC = dsDeposits
            objNewForm.TipoDeposito = frmSearchDeposit.TipoDepositoEnum.Proveedor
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
            'Dim objDeposits As New Treasury.clsDeposits
            'Dim dsDataSet As New DataSet
            'If mintThirdpartyID > 0 Then
            '  Try
            '    objDeposits.UdlFileName = gstrBackOfficeUDLName
            '    objDeposits.ThirdPartyID = mintThirdpartyID
            '    objDeposits.TravelAgencyBranchID = gintTravelAgencyBranchID
            '    dsDataSet = objDeposits.ListRCDepositBalance

            '    mintRowCount = dsDataSet.Tables(0).Rows.Count

            '    StylesDeposits(dsDataSet)

            '  Catch ex As Exception
            '    MessageBox.Show(ex.Message, Me.Text)
            '  Finally
            '    objDeposits = Nothing
            '  End Try
            'End If
            Dim objSearch As New Treasury.Treasury.clsDeposits

            objSearch.UdlFileName = gstrBackOfficeUDLName

            objSearch.ID = 3
            objSearch.TravelAgencyBranchID = gintTravelAgencyBranchID
            objSearch.AccountingDocumentID = 5
            objSearch.DocumentNumber = 0


            objSearch.InitialDate = DateAdd(DateInterval.Day, -1, Date.Now)
            objSearch.FinalDate = DateAdd(DateInterval.Day, 1, Date.Now)

            If objSearch.Search.Tables.Count > 0 Then
                StylesDeposits(objSearch.Search)
            End If

            objSearch = Nothing
        End Function

        Private Function StylesDeposits(ByVal dsDataSetDeposits As DataSet)
            Me.grdGrilla.Refresh()

            Dim RelSubProductsSupplier As New DataRelation("Movimientos", dsDataSetDeposits.Tables(0).Columns("ID"), dsDataSetDeposits.Tables(1).Columns("ID"))

            mintRowCount = dsDataSetDeposits.Tables(0).Rows.Count - 1
            dsDataSetDeposits.Relations.Add(RelSubProductsSupplier)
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
            ' Me.grdGrilla.TableStyles(0).GridColumnStyles(11).MappingName = "Cuenta"

            Me.grdGrilla.TableStyles(1).MappingName = dsDataSetDeposits.Tables(1).TableName
            Me.grdGrilla.TableStyles(1).GridColumnStyles(0).MappingName = "ID"
            Me.grdGrilla.TableStyles(1).GridColumnStyles(1).MappingName = "Date"
            Me.grdGrilla.TableStyles(1).GridColumnStyles(2).MappingName = "DocumentNumber"
            Me.grdGrilla.TableStyles(1).GridColumnStyles(3).MappingName = "AfectedDocumentNumber"
            Me.grdGrilla.TableStyles(1).GridColumnStyles(4).MappingName = "Credit"
            Me.grdGrilla.TableStyles(1).GridColumnStyles(5).MappingName = "Debit"
            Me.grdGrilla.TableStyles(1).GridColumnStyles(6).MappingName = "Observation"
        End Function

        Private Sub NewItem()
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
            Call gTlbSaveToolBarState(Me.Name)

            'solo cuentas activas
            Call ListAccountNumber(True)
            Me.txtSaldo.Text = Format(VerifyAccountBalance(ReturnBankID(Me.cboListTreasuryAccounts.SelectedValue), ReturnAccountNumber(Me.cboListTreasuryAccounts.Text)), "###,###,###.00")
            Me.txtTotalAmount.Text = Format(0, "###,###,##0.00")
            Me.txtBeneficiary.Enabled = True
            Me.optChash.Checked = True
            Me.txtTRM.Text = "0.00"

            Me.tabListDetail.SelectedTab = Me.tabDetail
            Me.tabDetail.Enabled = True
        End Sub

        Private Sub EditItem()
            'If MsgBox("No puede editar un deposito, desea hacer una devolución?", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
            'Call Devolution()
            'End If
        End Sub

        Function ValidateItems() As Boolean
            Dim blnValidate As Boolean = True

            If mintThirdpartyID = 0 Then
                MsgBox("No ha seleccionado un cliente")
                blnValidate = False
            End If

            If Me.txtTotalAmount.Text = "" Then
                MsgBox("Digite el valor del deposito")
                blnValidate = False
            End If

            Return blnValidate
        End Function

        Private Function SP_VerifyBankAccountType(ByVal strAccount As String, ByVal IntBankID As Integer) As Integer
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

        Private Function NumeracionManual() As Integer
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

            Dim strNumero As String = ""
            If mblnNumeroManual Then

                Dim message, title, defaultValue As String

                message = "Entre el número del Egreso"
                title = "Número"
                defaultValue = ""

                strNumero = InputBox(message, title, defaultValue)

                If Not IsNumeric(strNumero) Then  'que sea numerico
                    MsgBox("El número del egreso no puede contener caracteres")
                    Exit Function
                End If

                If Len(strNumero) = 0 Then
                    MsgBox("Debe digitar el número del Egreso")
                    Exit Function
                Else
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
            End If

            Dim intDN As Integer = 0
            If Len(strNumero) > 0 Then
                intDN = CInt(strNumero)
            Else
                intDN = 0
            End If

            ''''''''''''''''''''''''''''''''''''''''''
            Return intDN
        End Function

        Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
            Dim oParam = New SqlClient.SqlParameter

            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)
        End Function

        Private Sub SaveItem()
            Me.Accountnumber = ReturnAccountNumber(Me.cboListTreasuryAccounts.Text)

            If Not VerifyIfClosedNew(1) Then
                MsgBox("¡Ya se realizó el cierre de caja de esta cuenta!")
            Else
                If mintThirdpartyID > 0 Then
                    Dim objWithdrawals As New Treasury.TreasuryWithdrawal
                    DepositConcept()

                    Try
                        If mValidate() = True Then
                            If ClosingCOntable(Now) = True Then
                                Dim strNumeroMan As String
                                strNumeroMan = NumeraciónManual()

                                While strNumeroMan Is Nothing
                                    strNumeroMan = NumeraciónManual()
                                End While

                                If strNumeroMan = "NO" Then
                                    MessageBox.Show("Problemas con su consecutivo manual", _
                                        "Depositos", MessageBoxButtons.OK, MessageBoxIcon.Error)
                                    Exit Sub
                                End If

                                If strNumeroMan = "NO1" Then
                                    MessageBox.Show("No puede realizar egresos en efectivo con esta cuenta", "Egreso", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                    Exit Sub
                                End If

                                If Len(strNumeroMan) = 0 Then
                                    strNumeroMan = "0"
                                End If

                                With objWithdrawals
                                    .UdlFileName = gstrBackOfficeUDLName
                                    .ID = mintID
                                    .TravelAgencyBranchID = gintTravelAgencyBranchID
                                    .AccountNumber = ReturnAccountNumber(Me.cboListTreasuryAccounts.Text)
                                    .BankID = ReturnBankID(Me.cboListTreasuryAccounts.SelectedValue)
                                    .Beneficiary = Me.txtBeneficiary.Text
                                    .Observation = Me.txtObservaciones.Text
                                    .TRM = CDec(Me.txtTRM.Text)
                                    .PaymentDate = Me.dtmDate.Value
                                    .CompanyID = gintCompanyID
                                    .ConceptID = 4

                                    If Me.cboListStockCheck.Enabled = True Then
                                        .CheckID = Me.cboListStockCheck.SelectedValue
                                        .CheckNumber = CType(Me.cboListStockCheck.Text, Integer)
                                    Else
                                        .CheckID = 0
                                        .CheckNumber = 0
                                    End If

                                    .ThirdPartyID = mintThirdpartyID
                                    .AccountingDocumentID = 5 '**Egreso
                                    .Value = CType(Me.txtTotalAmount.Text, Decimal)
                                    .TreasuryTransactionTypeID = 6 '**Deposito a Proveedoeres 
                                    .ConceptDataset = mdsConcepts  'Datasets

                                    ''Consecutivo Manual
                                    .DocumentNumber = strNumeroMan

                                    If Me.optCheck.Checked = True Then
                                        If objWithdrawals.VerifyIfCheckInStock() > 0 Then
                                            If objWithdrawals.VerifyIfTreasuryBalance <= CType(Me.txtTotalAmount.Text, Decimal) Then
                                                .SaveChecks(gstrUsuario)
                                                mintDocumentNumber = .DocumentNumber
                                                Me.ConceptID = .ConceptID
                                                If MsgBox("¡El egreso número:" & " " & mintDocumentNumber.ToString & " " & "ha sido Guardado!, ¿desea imprimirlo?", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
                                                    OpenPrintOutcome(.BankID, .AccountNumber, .Value)
                                                End If
                                                Endtransaction()
                                            Else
                                                .SaveChecks(gstrUsuario)
                                                mintDocumentNumber = .DocumentNumber
                                                Me.ConceptID = .ConceptID
                                                If MsgBox("¡El egreso número:" & " " & mintDocumentNumber.ToString & " " & "ha sido Guardado!, ¿desea imprimirlo?", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
                                                    OpenPrintOutcome(.BankID, .AccountNumber, .Value)
                                                End If
                                                Endtransaction()
                                            End If
                                        Else
                                            MsgBox("!Ese stock no contiene más cheques¡")
                                            Exit Sub
                                        End If
                                    End If

                                    If Me.optChash.Checked = True Then
                                        If SP_VerifyBankAccountType(objWithdrawals.AccountNumber, objWithdrawals.BankID) <> 2 Then
                                            If objWithdrawals.VerifyIfTreasuryBalance < CType(Me.txtTotalAmount.Text, Decimal) Then
                                                MsgBox("¡En este tipo de Cuenta no se puede hacer sobre giros!")
                                                Exit Sub
                                            Else
                                                .SaveChecks(gstrUsuario)
                                                mintDocumentNumber = .DocumentNumber
                                                Me.ConceptID = .ConceptID
                                                If MsgBox("¡El egreso número:" & " " & mintDocumentNumber.ToString & " " & "ha sido Guardado!, ¿desea imprimirlo?", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
                                                    OpenPrintOutcome(.BankID, .AccountNumber, .Value)
                                                End If
                                                Endtransaction()
                                            End If
                                        Else
                                            .SaveChecks(gstrUsuario)
                                            mintDocumentNumber = .DocumentNumber
                                            Me.ConceptID = .ConceptID
                                            If MsgBox("¡El egreso número:" & " " & mintDocumentNumber.ToString & " " & "ha sido Guardado!, ¿desea imprimirlo?", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
                                                OpenPrintOutcome(.BankID, .AccountNumber, .Value)
                                            End If
                                            Endtransaction()
                                        End If
                                    End If
                                End With
                            Else
                                MessageBox.Show("Fecha de Depósito menor a la fecha de Cierre Contable", "Depósitos Proveedor", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                            End If
                        End If
                        objWithdrawals = Nothing
                    Catch ex As Exception
                        MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End Try
                Else
                    MsgBox("¡Debe seleccionar un proveedor!")
                    Exit Sub
                End If
            End If
        End Sub

        Private Function NumeraciónManual() As String
            Dim strNumero As String = ""
            'verificamos si la numeración es manual
            Dim blnNumeroManual As Boolean

            'cboListTreasuryAccounts
            ' validamos si el consecutivo es el número del cheque
            If dsCuenta.Tables(0).Rows(cboListTreasuryAccounts.SelectedIndex).Item("bitConseCheque") = True _
                And Me.optCheck.Checked Then

                strNumero = Me.cboListStockCheck.Text
            ElseIf dsCuenta.Tables(0).Rows(cboListTreasuryAccounts.SelectedIndex).Item("bitConseCheque") = True _
              And Me.optCheck.Checked = False Then

                strNumero = "NO1"
                Return strNumero
            Else

                Dim objAccountingDocuments As New AccountingDocuments.clsConsecutiveOfDocuments

                objAccountingDocuments.UdlFileName = gstrBackOfficeUDLName
                objAccountingDocuments.TravelAgencyBranchID = gintTravelAgencyBranchID
                objAccountingDocuments.AccountingDocumentID = 5   '(Egreso)
                objAccountingDocuments.TravelAgencyBranchID = gintTravelAgencyBranchID

                Try
                    objAccountingDocuments.Load()
                    blnNumeroManual = objAccountingDocuments.Manual

                    If blnNumeroManual Then
                        strNumero = "0"

                        Dim message, title, defaultValue As String

                        message = "Entre el número del Egreso"
                        title = "Número"
                        defaultValue = ""
                        strNumero = InputBox(message, title, defaultValue)
                    End If
                Catch ex As Exception
                    MessageBox.Show("Imposible validar el documento", "Egreso", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Function
                End Try
            End If      ' fin del consecutivo del cheque

            ' es del cheque
            If blnNumeroManual = False And strNumero <> "" Then
                If Len(strNumero) = 0 Or Len(strNumero) > 10 Then
                    MsgBox("Número de Egreso no válido" & Chr(13) & "Mín 1 caracter, Máx 10")
                    strNumero = "NO"
                    Exit Function
                End If

                Dim objDatabase As New DataBaseCompV2.clsDbOperation
                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objDatabase.SPName = "sp_getNumeroCta"
                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
                objParameters = New Collection

                AddParameter("@intTravelAgencyBranchID", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)
                AddParameter("@strNumero", DbType.String, strNumero, ParameterDirection.Input)
                AddParameter("@intDocumento", DbType.Int32, 5, ParameterDirection.Input)
                AddParameter("@blbEncontro", DbType.Byte, 0, ParameterDirection.InputOutput)
                AddParameter("@BankID", DbType.Int32, ReturnBankID(Me.cboListTreasuryAccounts.SelectedValue), ParameterDirection.Input)
                AddParameter("@AccountNumber", DbType.String, ReturnAccountNumber(Me.cboListTreasuryAccounts.Text), ParameterDirection.Input)

                If objDatabase.ExecuteSP(objParameters) Then
                    Dim intEsta As Integer
                    intEsta = objParameters.Item(4).value()
                    If intEsta = 1 Then
                        MessageBox.Show("El número del egreso ya existe", _
                            "CXP", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        strNumero = "NO"
                        Return strNumero
                        Exit Function
                    End If
                End If
            End If

            ' validaciones
            If blnNumeroManual Then
                If Not IsNumeric(strNumero) Then  'que sea numerico
                    MsgBox("El número del egreso no puede contener caracteres")
                    strNumero = "NO"
                    strNumero = NumeraciónManual()
                    Exit Function
                End If

                If Len(strNumero) = 0 Or Len(strNumero) > 10 Then
                    MsgBox("Número de Egreso no válido" & Chr(13) & "Mín 1 caracter, Máx 10")
                    strNumero = "NO"
                    strNumero = NumeraciónManual()
                    Exit Function
                End If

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
                        MessageBox.Show("El número del egreso ya existe", _
                            "Depositos", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        strNumero = "NO"
                        strNumero = NumeraciónManual()
                        Exit Function
                    End If
                End If
                'objTreasury.DocumentNumber = Val(strNumero)
            End If
            ''''''''''''''''''''''''''''''''''''''''''
            Return strNumero
        End Function

        Private Function ObtainAccountbyID(ByVal Document As String, ByVal ThirdParties As Integer) As String
            Dim strCuenta As String
            Dim objTreasury As New Treasury.clsClosing
            Try
                With objTreasury
                    .UdlFileName = gstrBackOfficeUDLName
                    .AgencyBranchID = gintTravelAgencyBranchID
                    .ThirdParty = ThirdParties
                    .DocumentNumber = Document
                End With
                Return objTreasury.ObtainAccountbyID()
            Catch ex As Exception

            End Try
            Return strCuenta
        End Function
        Private Function ObtainAccountbyIDNew(ByVal Document As String, ByVal ThirdParties As Integer) As Integer
            Dim TreasuryAccountID As Integer
            Dim objTreasury As New Treasury.clsClosing
            Try
                With objTreasury
                    .UdlFileName = gstrBackOfficeUDLName
                    .AgencyBranchID = gintTravelAgencyBranchID
                    .ThirdParty = ThirdParties
                    .DocumentNumber = Document
                End With
                Dim strCuenta As String = ""
                TreasuryAccountID = objTreasury.ObtainAccountbyIDNew(strCuenta)
                Me.Accountnumber = strCuenta
            Catch ex As Exception

            End Try
            Return TreasuryAccountID
        End Function
        Private Function VerifyIfClosed() As Boolean
            Dim objTreasury As New Treasury.clsClosing
            Try
                With objTreasury
                    .UdlFileName = gstrBackOfficeUDLName
                    .AgencyBranchID = gintTravelAgencyBranchID
                    .AccountNumber = Me.Accountnumber
                    .DateIssue = Me.dtmDate.Value
                End With
                Return objTreasury.VerifyIFClosed()

            Catch ex As Exception
                MsgBox(ex.ToString)
                Return True
            Finally
                objTreasury = Nothing
            End Try
        End Function

        Private Function VerifyIfClosedAnul(ByVal Account As String, ByVal DateDEv As DateTime) As Boolean
            Dim objTreasury As New Treasury.clsClosing
            Try
                With objTreasury
                    .UdlFileName = gstrBackOfficeUDLName
                    .AgencyBranchID = gintTravelAgencyBranchID
                    .AccountNumber = Account
                    .DateIssue = DateDEv
                End With
                Return objTreasury.VerifyIFClosed()
            Catch ex As Exception
                MsgBox(ex.ToString)
                Return True
            Finally
                objTreasury = Nothing
            End Try
        End Function

        Private Function mValidate() As Boolean
            mValidate = True

            If mintThirdpartyID = 0 Then
                MsgBox("¡Debe seleccionar un tercero!")
                mValidate = False
                Exit Function
            End If

            If CType(Me.txtTotalAmount.Text, Decimal) = 0 Or Len(Me.txtTotalAmount.Text) = 0 Then
                MsgBox("¡No ha colocado ningún concepto para grabar!")
                mValidate = False
                Exit Function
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
            End If

            If mintThirdpartyID = 0 Then
                MessageBox.Show("Falta Selecionar el tercero ", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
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

            If Me.txtTRM.Enabled = True Then
                If Len(Me.txtTRM.Text) = 0 Then
                    MessageBox.Show("Falta digitar la tasa de cambio", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    mValidate = False
                    Exit Function
                ElseIf Not IsNumeric(Me.txtTRM.Text) Then
                    MessageBox.Show("Falta digitar la tasa de cambio", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    mValidate = False
                    Exit Function
                ElseIf CDec(Me.txtTRM.Text) = 0 Then
                    MessageBox.Show("Falta digitar la tasa de cambio ", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    mValidate = False
                    Exit Function
                End If
            End If
        End Function

        Private Sub Endtransaction()
            Call gTlbActivateNavigation()
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
            Call gTlbSaveToolBarState(Me.Name)
            Call ListGrilla()
            Call ResetControls()
        End Sub

        Public Function LoadAccountByOutCome(ByVal mintDepositID As Integer) As String
            Dim objTreasury As New Treasury.Treasury.clsDeposits
            Try
                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.ID = mintDepositID
                objTreasury.TravelAgencyBranchID = gintTravelAgencyBranchID

                With objTreasury

                    Accountnumber = .LoadAccountByOutCome(mintDepositID).Tables(0).Rows(0).Item(0)

                End With

                Return Accountnumber
            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objTreasury = Nothing
            End Try
        End Function

        Private Sub OpenPrintOutcome(ByVal intBankID As Integer, ByVal strAccountNumber As String, ByVal decValue As Decimal)
            Dim objForm As New frmPrintOutcome
            objForm.DocumentNumber = mintDocumentNumber
            objForm.AccountNumber = strAccountNumber
            objForm.DocumentId = Me.ConceptID
            objForm.Value = decValue
            objForm.BankID = intBankID
            objForm.EnableOnlyPdf = True
            If Me.optCheck.Checked = True Then
                objForm.ReportType = 1
            Else
                objForm.ReportType = 2
            End If
            objForm.StartPosition = FormStartPosition.CenterScreen
            objForm.ShowDialog()
            objForm = Nothing
        End Sub

        Private Function ResetControls()
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            Call gTlbSaveToolBarState(Me.Name)

            Me.txtTotalAmount.Text = ""
            Me.txtBeneficiary.Text = ""
            Me.txtSaldo.Text = ""
            Me.txtIdentification.Text = ""
            mintDocumentNumber = 0
            mintSupplierID = 0
            mintThirdpartyID = 0
            Me.tabDetail.Enabled = False
            Me.tabListDetail.SelectedTab = Me.tabList
        End Function

        Private Sub SearchCustomer()
            Dim objSearch As New frmCustomerForDepositsSearch
            Try
                objSearch.ThirdPartyTypeID = 2
                objSearch.ShowDialog()

                If objSearch.OK = True Then
                    mintSupplierID = objSearch.SupplierID

                    objSearch.Supplier.ID = mintSupplierID
                    objSearch.Supplier.ThirdParty.DocumentNumber = ""
                    objSearch.Supplier.Load()
                    mintThirdpartyID = objSearch.Supplier.ThirdPartyID
                    Me.txtSupplier.Text = objSearch.ThirdPartyName

                    Me.txtIdentification.Text = objSearch.Supplier.ThirdParty.DocumentNumber
                    Me.txtBeneficiary.Text = objSearch.ThirdPartyName
                    If mintThirdpartyID > 0 Then
                        'Call ListGrilla()
                        Me.tabListDetail.SelectedTab = Me.tabDetail
                    Else
                        MsgBox("¡Debe seleccionar un proveedor!")
                    End If
                Else
                    mintCustomerID = 0
                    Me.txtIdentification.Text = ""
                End If
            Catch ex As Exception
                MsgBox(ex.ToString)
            Finally
                objSearch = Nothing
            End Try
        End Sub

        Private Function ListAccountNumber(ByVal onlyActive As Boolean) As Boolean
            Dim objTreasury As New TreasuryAccounts.clsTreasuryAccounts

            Try
                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.AgencyBranchID = gintTravelAgencyBranchID

                ' con el 7 tomo todas
                dsCuenta = objTreasury.GetCuentaXt(7, onlyActive)


                If IsNothing(dsCuenta) = False Then
                    If dsCuenta.Tables(0).Rows.Count > 0 Then
                        ' cboAccountNumber.Items.Clear()
                        RemoveHandler cboListTreasuryAccounts.SelectedIndexChanged, AddressOf cboListTreasuryAccounts_SelectedIndexChanged

                        Me.cboListTreasuryAccounts.DataSource = dsCuenta.Tables(0)
                        Me.cboListTreasuryAccounts.DisplayMember = "cuenta"
                        Me.cboListTreasuryAccounts.ValueMember = "llave"

                        AddHandler cboListTreasuryAccounts.SelectedIndexChanged, AddressOf cboListTreasuryAccounts_SelectedIndexChanged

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

            Dim oo As Object
            Dim ii As System.EventArgs

            cboListTreasuryAccounts_SelectedIndexChanged(oo, ii)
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
#End Region

        Private Sub btnDevolutions_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDevolutions.Click
            If blnDelDepositSupplier = False Then
                MessageBox.Show("No está autorizado para realizar esta operación", "Finance", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Exit Sub
            Else
                Call Devolution()
                Call SearchTopTen()
            End If
        End Sub

        Private Sub SearchTopTen()
            Dim objSearch As New Treasury.Treasury.clsDeposits
            Try
                objSearch.UdlFileName = gstrBackOfficeUDLName

                objSearch.ID = 3
                objSearch.TravelAgencyBranchID = gintTravelAgencyBranchID
                objSearch.AccountingDocumentID = 5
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

        Private Sub Devolution()
            Dim mintDepositID As Integer
            If IsNothing(grdGrilla.DataSource) = False Then
                If ClosingCOntable(grdGrilla.Item(grdGrilla.CurrentCell.RowNumber, 1)) = False Then
                    MessageBox.Show("No se puede anular la nota hay cierre Contable", _
                              "Tesorería", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If

                If CType(grdGrilla.Item(grdGrilla.CurrentCell.RowNumber, 0), Integer) > 0 Then
                    mintDepositID = CType(grdGrilla.Item(grdGrilla.CurrentCell.RowNumber, 0), Integer)
                    Dim mdate As DateTime = CType(grdGrilla.Item(grdGrilla.CurrentCell.RowNumber, 1), DateTime)
                    Dim strCuenta As String
                    strCuenta = Me.ObtainAccountbyID(CType(grdGrilla.Item(grdGrilla.CurrentCell.RowNumber, 8), String), CType(grdGrilla.Item(grdGrilla.CurrentCell.RowNumber, 2), Integer))

                    If Not Me.VerifyIfClosedNew(0, CType(grdGrilla.Item(grdGrilla.CurrentCell.RowNumber, 8), String), CType(grdGrilla.Item(grdGrilla.CurrentCell.RowNumber, 2), Integer)) Then
                        'If Not Me.VerifyIfClosedAnul(strCuenta, mdate) Then
                        MessageBox.Show("No se puede anular el Depósito, hay cierre de Tesorería para esa Cuenta", _
                      "Tesorería", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Exit Sub
                    End If

                    Call LoadThirdPartyDeposit(mintDepositID)
                Else
                    MsgBox("¡Seleccione un registro!")
                End If
            End If
        End Sub

        Private Sub LoadThirdPartyDeposit(ByVal mintDepositID As Integer)
            Dim objTreasury As New Treasury.Treasury.clsDeposits

            Try
                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.ID = mintDepositID
                objTreasury.TravelAgencyBranchID = gintTravelAgencyBranchID

                With objTreasury
                    .LoadDeposit()
                    Me.txtIdentification.Text = .ThirdPartyName
                    mintThirdpartyID = .ThirdPartyID

                    If .DocumentStateID = 2 Then
                        MsgBox("!El egreso se encuentra anulado!")
                        Exit Sub
                    End If


                    If CType(grdGrilla.Item(grdGrilla.CurrentCell.RowNumber, 5), Decimal) < CType(grdGrilla.Item(grdGrilla.CurrentCell.RowNumber, 4), Decimal) Then
                        MsgBox("¡El deposito ya tiene movimientos!")
                        Exit Sub
                    End If


                    If .DocumentStateID = 1 Then

                        Dim objFrame As New frmAnularOutCome
                        Try
                            .LoadDeposit()
                            objFrame.CustomerName = .ThirdPartyName
                            objFrame.DocumentNumber = .DocumentNumber
                            objFrame.IssueDate = grdGrilla.Item(grdGrilla.CurrentCell.RowNumber, 1)
                            objFrame.AccountNumber = Me.Accountnumber ' LoadAccountByOutCome(.DocumentNumber)
                            objFrame.Bank = .BankID
                            objFrame.Value = grdGrilla.Item(grdGrilla.CurrentCell.RowNumber, 4)
                            objFrame.DocumentNumber = .DocumentNumber
                            objFrame.ShowDialog()
                        Catch ex As Exception
                            MsgBox("!No se pudo cargar el egreso¡")
                        Finally
                            objFrame = Nothing
                        End Try
                    End If
                End With
            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objTreasury = Nothing
            End Try
        End Sub



        Private Sub LoadThirdPartyDepositToPrint(ByVal mintDepositID As Integer)
            Dim objTreasury As New Treasury.Treasury.clsDeposits

            Try
                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.ID = mintDepositID
                objTreasury.TravelAgencyBranchID = gintTravelAgencyBranchID

                With objTreasury
                    .LoadDeposit()
                    Me.txtIdentification.Text = .ThirdPartyName
                    mintThirdpartyID = .ThirdPartyID
                End With

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objTreasury = Nothing
            End Try
        End Sub

        'Private Sub frmDepositToSupplier_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        '    Call gTlbRestoreToolBarState(Me.Name)
        'End Sub

        'Private Sub frmDepositToSupplier_Deactivate(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Deactivate
        '    Call gTlbActivateNavigation()
        '    Call gTlbActivatedEdition()
        'End Sub

        Private Sub cboListTreasuryAccounts_SelectedValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cboListTreasuryAccounts.SelectedValueChanged
        End Sub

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

        Private Sub DepositConcept()
            Dim drConcept As DataRow
            Dim actRow As Integer
            Dim objConcepts As New Treasury.clsCreateTreassuryDatasets
            mdsConcepts = objConcepts.ConceptsDataset
            objConcepts = Nothing

            drConcept = mdsConcepts.Tables(0).NewRow
            drConcept.Item(0) = 4
            drConcept.Item(1) = "Deposito A Proveedores"
            drConcept.Item(2) = Me.txtTotalAmount.Text
            mdsConcepts.Tables(0).Rows.Add(drConcept)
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
            Me.txtSaldo.Text = Format(VerifyAccountBalance(ReturnBankID(Me.cboListTreasuryAccounts.SelectedValue), ReturnAccountNumber(Me.cboListTreasuryAccounts.Text)), "###,###,###.00")
        End Sub

#Region "MANEJO DE CHEQUES"
        Private Sub mLoadStock(ByVal strTreasuryAccounts As String, _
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
                    Me.cboListStockCheck.SelectedIndex = 1
                    Me.cboListStockCheck.SelectedIndex = 0
                End If
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                objStockCheck = Nothing
                dsStockCheck = Nothing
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
#End Region

        Private Sub optChash_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles optChash.CheckedChanged
            If optChash.Checked = True Then
                Call UpDateCheckState(Me.cboListStockCheck.SelectedValue, 1)
                Me.cboListStockCheck.Enabled = False
            End If
        End Sub

        Private Sub txtTotalAmount_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtTotalAmount.LostFocus
            txtTotalAmount.Text = Format(Val(txtTotalAmount.Text), "###,###,###.00") 'Modificacion rfa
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
                        Me.txtTRM.Text = Format(objTreasury.TRM, "###,###,###.00")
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

        Private Sub txtTRM_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtTRM.KeyPress
            Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
            KeyAscii = CShort(gSingleNumbers(KeyAscii))
            If KeyAscii = 0 Then
                e.Handled = True
            End If
        End Sub

        Private Sub txtTRM_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtTRM.LostFocus
            txtTRM.Text = Format(CDec(txtTRM.Text), "###,###,###.00") 'Modificacion rfa
        End Sub

        Private Sub dtmDate_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles dtmDate.Leave
            If DateDiff(DateInterval.DayOfYear, Date.Today, Me.dtmDate.Value) < 0 Then
                If VerifyIfDateClosed() = True Then
                    MsgBox("No se puede realizar el recibo de caja para el día" & "  " & Me.dtmDate.Text & "  " & ". ¡Ya existe cierre de caja o contable!", MsgBoxStyle.Exclamation)
                    'Me.dtmDate.Value = Now
                    SetNewDate()
                End If
            End If
        End Sub
        Private Function VerifyIfClosedNew(Optional ByVal TreasuryAccountID As Integer = 0, Optional ByVal Document As String = "", Optional ByVal ThirdParties As Integer = 0) As Boolean
            Dim objTreasury As New Treasury.clsClosing
            Try
                Dim intID As Integer
                Dim intIdexfOfSelectedItem As DataRowView = Me.cboListTreasuryAccounts.SelectedItem
                With objTreasury
                    .UdlFileName = gstrBackOfficeUDLName
                    .AgencyBranchID = gintTravelAgencyBranchID
                    .AccountNumber = Me.Accountnumber
                    .DateIssue = Me.dtmDate.Value
                    If TreasuryAccountID <> 0 Then
                        intID = CInt(intIdexfOfSelectedItem.Item("TreasuryAccountsID"))
                        .TreasuryAccountsID = intID
                    Else
                        .TreasuryAccountsID = Me.ObtainAccountbyIDNew(Document, ThirdParties)
                    End If


                End With

                Return objTreasury.VerifyIFClosedNew()
            Catch ex As Exception
                MsgBox(ex.ToString)
                Return True
            Finally
                objTreasury = Nothing
            End Try
        End Function

        Private Function VerifyIfDateClosed() As Boolean
            Dim objTreasury As New Treasury.clsClosing

            Try
                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.AgencyBranchID = gintTravelAgencyBranchID
                objTreasury.InitialDate = Me.dtmDate.Value
                objTreasury.AccountNumber = Me.ReturnAccountNumber(Me.cboListTreasuryAccounts.Text)

                Return objTreasury.VerifyIFClosedByTime
            Catch ex As Exception
                MsgBox(ex.ToString)
            Finally
                objTreasury = Nothing
            End Try
        End Function

        Private Function SetNewDate()
            'RemoveHandler dtmDate.ValueChanged, AddressOf dtmDate_ValueChanged

            Me.dtmDate.Value = New DateTime(Year(Date.Today), Month(Date.Today), Microsoft.VisualBasic.DateAndTime.Day(Date.Today))
            Me.dtmDate.Refresh()

            If DateDiff(DateInterval.DayOfYear, Date.Today, Me.dtmDate.Value) < 0 Then
                SetNewDate()
            End If
            'AddHandler dtmDate.ValueChanged, AddressOf dtmDate_ValueChanged
        End Function

        Private Sub btnPrintMOvements_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPrintMOvements.Click
            Dim mintDepositID As Integer
            If IsNothing(grdGrilla.DataSource) = False Then
                mintDepositID = CType(grdGrilla.Item(grdGrilla.CurrentCell.RowNumber, 0), Integer)
                Call LoadThirdPartyDepositToPrint(mintDepositID)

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

        Private Sub PrintMovements(ByVal intDepositID As Integer)
            Dim rptReport As New Integra_Report.Integra_report.ReportDocument
            Dim oCrParam As New CrystalDecisions.Shared.ParameterField
            Dim oStringBuilder As New System.Text.StringBuilder
            Dim MyTable As CrystalDecisions.CrystalReports.Engine.Table
            Dim myLogin As CrystalDecisions.Shared.TableLogOnInfo
            Dim objfrmReportView As frmReportView

            Try
                rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Treasury\MovementsOfCustomerDeposits.rpt")
                rptReport.SetParameterValue("intDepositID", intDepositID)

                For Each MyTable In rptReport.Database.Tables
                    myLogin = MyTable.LogOnInfo
                    myLogin.ConnectionInfo.Password = Trim(gstrDBPassword)
                    myLogin.ConnectionInfo.UserID = Trim(gstrDBUser)
                    MyTable.ApplyLogOnInfo(myLogin)
                Next

                objfrmReportView = New frmReportView
                'objfrmReportView.MdiParent = Me.MdiParent
                objfrmReportView.Source = rptReport
                objfrmReportView.EnableOnlyPdf = True
                ''objfrmReportView.crvReportView.RefreshReport()
                objfrmReportView.Show()
            Catch ex As Exception
                MessageBox.Show("Imposible Generar Reporte", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try
        End Sub

        Private Sub txtIdentification_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtIdentification.Leave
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
                        Me.txtBeneficiary.Text = .FirstName & " " & .LastName
                        Me.txtSupplier.Text = .FirstName & " " & .LastName
                        Me.txtIdentification.Text = .DocumentNumber

                        If mintThirdpartyID > 0 Then
                            'Me.mdsInvoice = Nothing
                            'If intoldTP <> mintThirdpartyID Then
                            '  Call RefrehsForm()
                            '  Call CustomerPayedRC()
                            '  Call ListBillsToPay()
                            'End If

                        Else
                            MsgBox("No se encontro el proveedor con documento: " & Me.txtIdentification.Text)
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

        Private Sub cboListTreasuryAccounts_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboListTreasuryAccounts.SelectedIndexChanged
            Try
                If dsCuenta.Tables(0).Rows(cboListTreasuryAccounts.SelectedIndex).Item("BankAccountTypeId") = 2 Then
                    Me.optChash.Enabled = False
                    Me.optCheck.Enabled = True
                    Me.optCheck.Checked = True
                ElseIf dsCuenta.Tables(0).Rows(cboListTreasuryAccounts.SelectedIndex).Item("BankAccountTypeId") = 3 Or dsCuenta.Tables(0).Rows(cboListTreasuryAccounts.SelectedIndex).Item("BankAccountTypeId") = 4 Or dsCuenta.Tables(0).Rows(cboListTreasuryAccounts.SelectedIndex).Item("BankAccountTypeId") = 6 Then
                    Me.optChash.Enabled = True
                    Me.optChash.Checked = True
                    Me.optCheck.Checked = False
                    Me.optCheck.Enabled = False
                Else
                    Me.optChash.Enabled = True
                    Me.optChash.Checked = True
                    Me.optCheck.Checked = False
                    Me.optCheck.Enabled = False
                End If

                If Me.optCheck.Checked = True Then
                    Me.cboListStockCheck.Enabled = True
                    Call mLoadStock(ReturnAccountNumber(Me.cboListTreasuryAccounts.Text), ReturnBankID(Me.cboListTreasuryAccounts.SelectedValue))
                Else
                    Me.cboListStockCheck.Enabled = False
                End If
                Call LoadTRM()
            Catch ex As Exception
            End Try
            Me.txtSaldo.Text = Format(VerifyAccountBalance(ReturnBankID(Me.cboListTreasuryAccounts.SelectedValue), ReturnAccountNumber(Me.cboListTreasuryAccounts.Text)), "###,###,###.00")
        End Sub

        Private Sub grdGrilla_Navigate(ByVal sender As System.Object, ByVal ne As System.Windows.Forms.NavigateEventArgs) Handles grdGrilla.Navigate
        End Sub
    End Class

End Namespace

