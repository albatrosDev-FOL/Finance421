Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.IO


Namespace Treasury_IO
    Public Class frmTransferTC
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
        Friend WithEvents dtgridList As System.Windows.Forms.DataGrid
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents dtmDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents txtTRM As System.Windows.Forms.TextBox
        Friend WithEvents txtObservation As System.Windows.Forms.TextBox
        Friend WithEvents txtDocumentNumber As System.Windows.Forms.TextBox
        Friend WithEvents txtDestinyBalance As System.Windows.Forms.TextBox
        Friend WithEvents txtSourceBalance As System.Windows.Forms.TextBox
        Friend WithEvents txtValue As System.Windows.Forms.TextBox
        Friend WithEvents cboDestinationAccount As System.Windows.Forms.ComboBox
        Friend WithEvents cboSourceAccount As System.Windows.Forms.ComboBox
        Friend WithEvents gbPayments As System.Windows.Forms.GroupBox
        Friend WithEvents DataGridTableStyle3 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTableStyle2 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents tabListDetail As System.Windows.Forms.TabControl
        Friend WithEvents tabList As System.Windows.Forms.TabPage
        Friend WithEvents tabDetail As System.Windows.Forms.TabPage

        Friend WithEvents lblRCDate As IntegraMenuUserC.uscLabel
        Friend WithEvents lblTRM As IntegraMenuUserC.uscLabel
        Friend WithEvents Label2 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label1 As IntegraMenuUserC.uscLabel
        Friend WithEvents lblBAlanceOfDestination As IntegraMenuUserC.uscLabel
        Friend WithEvents lblBalanceOfSource As IntegraMenuUserC.uscLabel
        Friend WithEvents lblValue As IntegraMenuUserC.uscLabel
        Friend WithEvents lblDestinationAccount As IntegraMenuUserC.uscLabel
        Friend WithEvents lblSourceAccount As IntegraMenuUserC.uscLabel

        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.tabListDetail = New System.Windows.Forms.TabControl()
        Me.tabList = New System.Windows.Forms.TabPage()
        Me.dtgridList = New System.Windows.Forms.DataGrid()
        Me.DataGridTableStyle3 = New System.Windows.Forms.DataGridTableStyle()
        Me.TreasuryDocumentID1 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DocumentNumber1 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.Fecha1 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.Amount1 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.Detail1 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.Estado1 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.tabDetail = New System.Windows.Forms.TabPage()
        Me.gbPayments = New System.Windows.Forms.GroupBox()
        Me.dgRC1 = New System.Windows.Forms.DataGrid()
        Me.DataGridTableStyle2 = New System.Windows.Forms.DataGridTableStyle()
        Me.TreasuryDocumentID2 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DocumentNumber2 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.Amount2 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.Detail2 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.dgRC = New System.Windows.Forms.DataGrid()
        Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
        Me.TreasuryDocumentID = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DocumentNumber = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.Amount = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.Detail = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.cmdAllCC = New IntegraMenuUserC.uscIntegraBoton()
        Me.cmdDeleteCC = New IntegraMenuUserC.uscIntegraBoton()
        Me.cmdDeleteAllCC = New IntegraMenuUserC.uscIntegraBoton()
        Me.cmdAddCC = New IntegraMenuUserC.uscIntegraBoton()
        Me.UscLabel2 = New IntegraMenuUserC.uscLabel()
        Me.UscLabel1 = New IntegraMenuUserC.uscLabel()
        Me.dtHasta = New System.Windows.Forms.DateTimePicker()
        Me.dtDesde = New System.Windows.Forms.DateTimePicker()
        Me.cmdAgregar = New IntegraMenuUserC.uscIntegraBoton()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.chkAgrupa = New System.Windows.Forms.CheckBox()
        Me.lblTRM = New IntegraMenuUserC.uscLabel()
        Me.txtTRM = New System.Windows.Forms.TextBox()
        Me.Label2 = New IntegraMenuUserC.uscLabel()
        Me.txtObservation = New System.Windows.Forms.TextBox()
        Me.Label1 = New IntegraMenuUserC.uscLabel()
        Me.txtDocumentNumber = New System.Windows.Forms.TextBox()
        Me.lblBAlanceOfDestination = New IntegraMenuUserC.uscLabel()
        Me.lblBalanceOfSource = New IntegraMenuUserC.uscLabel()
        Me.txtDestinyBalance = New System.Windows.Forms.TextBox()
        Me.txtSourceBalance = New System.Windows.Forms.TextBox()
        Me.lblValue = New IntegraMenuUserC.uscLabel()
        Me.txtValue = New System.Windows.Forms.TextBox()
        Me.lblDestinationAccount = New IntegraMenuUserC.uscLabel()
        Me.lblSourceAccount = New IntegraMenuUserC.uscLabel()
        Me.cboDestinationAccount = New System.Windows.Forms.ComboBox()
        Me.cboSourceAccount = New System.Windows.Forms.ComboBox()
        Me.dtmDate = New System.Windows.Forms.DateTimePicker()
        Me.lblRCDate = New IntegraMenuUserC.uscLabel()
        Me.tabListDetail.SuspendLayout
        Me.tabList.SuspendLayout
        CType(Me.dtgridList,System.ComponentModel.ISupportInitialize).BeginInit
        Me.tabDetail.SuspendLayout
        Me.gbPayments.SuspendLayout
        CType(Me.dgRC1,System.ComponentModel.ISupportInitialize).BeginInit
        CType(Me.dgRC,System.ComponentModel.ISupportInitialize).BeginInit
        Me.GroupBox1.SuspendLayout
        Me.SuspendLayout
        '
        'imageList1
        '
        Me.imageList1.ColorDepth = System.Windows.Forms.ColorDepth.Depth16Bit
        Me.imageList1.ImageSize = New System.Drawing.Size(25, 25)
        Me.imageList1.ImageStream = Nothing
        '
        'tabListDetail
        '
        Me.tabListDetail.Controls.Add(Me.tabList)
        Me.tabListDetail.Controls.Add(Me.tabDetail)
        Me.tabListDetail.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tabListDetail.Location = New System.Drawing.Point(0, 59)
        Me.tabListDetail.Name = "tabListDetail"
        Me.tabListDetail.SelectedIndex = 0
        Me.tabListDetail.Size = New System.Drawing.Size(646, 379)
        Me.tabListDetail.TabIndex = 0
        '
        'tabList
        '
        Me.tabList.Controls.Add(Me.dtgridList)
        Me.tabList.Location = New System.Drawing.Point(4, 22)
        Me.tabList.Name = "tabList"
        Me.tabList.Size = New System.Drawing.Size(638, 353)
        Me.tabList.TabIndex = 0
        Me.tabList.Text = "Lista"
        '
        'dtgridList
        '
        Me.dtgridList.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom)  _
            Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.dtgridList.DataMember = ""
        Me.dtgridList.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.dtgridList.Location = New System.Drawing.Point(3, 3)
        Me.dtgridList.Name = "dtgridList"
        Me.dtgridList.Size = New System.Drawing.Size(598, 337)
        Me.dtgridList.TabIndex = 0
        Me.dtgridList.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle3})
        '
        'DataGridTableStyle3
        '
        Me.DataGridTableStyle3.DataGrid = Me.dtgridList
        Me.DataGridTableStyle3.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.TreasuryDocumentID1, Me.DocumentNumber1, Me.Fecha1, Me.Amount1, Me.Detail1, Me.Estado1})
        Me.DataGridTableStyle3.HeaderForeColor = System.Drawing.SystemColors.ControlText
        '
        'TreasuryDocumentID1
        '
        Me.TreasuryDocumentID1.Format = ""
        Me.TreasuryDocumentID1.FormatInfo = Nothing
        Me.TreasuryDocumentID1.HeaderText = "ID"
        Me.TreasuryDocumentID1.Width = 0
        '
        'DocumentNumber1
        '
        Me.DocumentNumber1.Format = ""
        Me.DocumentNumber1.FormatInfo = Nothing
        Me.DocumentNumber1.HeaderText = "No Transferencia"
        Me.DocumentNumber1.Width = 200
        '
        'Fecha1
        '
        Me.Fecha1.Format = ""
        Me.Fecha1.FormatInfo = Nothing
        Me.Fecha1.HeaderText = "Fecha"
        Me.Fecha1.Width = 120
        '
        'Amount1
        '
        Me.Amount1.Alignment = System.Windows.Forms.HorizontalAlignment.Right
        Me.Amount1.Format = "###,###,###.00"
        Me.Amount1.FormatInfo = Nothing
        Me.Amount1.HeaderText = "Valor"
        Me.Amount1.Width = 150
        '
        'Detail1
        '
        Me.Detail1.Format = ""
        Me.Detail1.FormatInfo = Nothing
        Me.Detail1.HeaderText = "Detalle"
        Me.Detail1.Width = 200
        '
        'Estado1
        '
        Me.Estado1.Format = ""
        Me.Estado1.FormatInfo = Nothing
        Me.Estado1.HeaderText = "Estado"
        Me.Estado1.Width = 75
        '
        'tabDetail
        '
        Me.tabDetail.Controls.Add(Me.gbPayments)
        Me.tabDetail.Controls.Add(Me.GroupBox1)
        Me.tabDetail.Location = New System.Drawing.Point(4, 22)
        Me.tabDetail.Name = "tabDetail"
        Me.tabDetail.Size = New System.Drawing.Size(638, 356)
        Me.tabDetail.TabIndex = 1
        Me.tabDetail.Text = "Detalle"
        '
        'gbPayments
        '
        Me.gbPayments.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.gbPayments.Controls.Add(Me.dgRC1)
        Me.gbPayments.Controls.Add(Me.dgRC)
        Me.gbPayments.Controls.Add(Me.cmdAllCC)
        Me.gbPayments.Controls.Add(Me.cmdDeleteCC)
        Me.gbPayments.Controls.Add(Me.cmdDeleteAllCC)
        Me.gbPayments.Controls.Add(Me.cmdAddCC)
        Me.gbPayments.Controls.Add(Me.UscLabel2)
        Me.gbPayments.Controls.Add(Me.UscLabel1)
        Me.gbPayments.Controls.Add(Me.dtHasta)
        Me.gbPayments.Controls.Add(Me.dtDesde)
        Me.gbPayments.Controls.Add(Me.cmdAgregar)
        Me.gbPayments.Location = New System.Drawing.Point(4, 160)
        Me.gbPayments.Name = "gbPayments"
        Me.gbPayments.Size = New System.Drawing.Size(631, 193)
        Me.gbPayments.TabIndex = 10002
        Me.gbPayments.TabStop = false
        '
        'dgRC1
        '
        Me.dgRC1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom)  _
            Or System.Windows.Forms.AnchorStyles.Left),System.Windows.Forms.AnchorStyles)
        Me.dgRC1.DataMember = ""
        Me.dgRC1.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.dgRC1.Location = New System.Drawing.Point(330, 41)
        Me.dgRC1.Name = "dgRC1"
        Me.dgRC1.ReadOnly = true
        Me.dgRC1.Size = New System.Drawing.Size(297, 139)
        Me.dgRC1.TabIndex = 33333349
        Me.dgRC1.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle2})
        '
        'DataGridTableStyle2
        '
        Me.DataGridTableStyle2.DataGrid = Me.dgRC1
        Me.DataGridTableStyle2.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.TreasuryDocumentID2, Me.DocumentNumber2, Me.Amount2, Me.Detail2})
        Me.DataGridTableStyle2.HeaderForeColor = System.Drawing.SystemColors.ControlText
        '
        'TreasuryDocumentID2
        '
        Me.TreasuryDocumentID2.Format = ""
        Me.TreasuryDocumentID2.FormatInfo = Nothing
        Me.TreasuryDocumentID2.HeaderText = "ID"
        Me.TreasuryDocumentID2.Width = 0
        '
        'DocumentNumber2
        '
        Me.DocumentNumber2.Format = ""
        Me.DocumentNumber2.FormatInfo = Nothing
        Me.DocumentNumber2.HeaderText = "Recibo de Caja"
        Me.DocumentNumber2.Width = 75
        '
        'Amount2
        '
        Me.Amount2.Alignment = System.Windows.Forms.HorizontalAlignment.Right
        Me.Amount2.Format = "###,###,###.00"
        Me.Amount2.FormatInfo = Nothing
        Me.Amount2.HeaderText = "Valor"
        Me.Amount2.Width = 75
        '
        'Detail2
        '
        Me.Detail2.Format = ""
        Me.Detail2.FormatInfo = Nothing
        Me.Detail2.HeaderText = "Detalle"
        Me.Detail2.Width = 150
        '
        'dgRC
        '
        Me.dgRC.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom)  _
            Or System.Windows.Forms.AnchorStyles.Left),System.Windows.Forms.AnchorStyles)
        Me.dgRC.DataMember = ""
        Me.dgRC.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.dgRC.Location = New System.Drawing.Point(4, 41)
        Me.dgRC.Name = "dgRC"
        Me.dgRC.ReadOnly = true
        Me.dgRC.Size = New System.Drawing.Size(282, 139)
        Me.dgRC.TabIndex = 33333348
        Me.dgRC.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
        '
        'DataGridTableStyle1
        '
        Me.DataGridTableStyle1.DataGrid = Me.dgRC
        Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.TreasuryDocumentID, Me.DocumentNumber, Me.Amount, Me.Detail})
        Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
        '
        'TreasuryDocumentID
        '
        Me.TreasuryDocumentID.Format = ""
        Me.TreasuryDocumentID.FormatInfo = Nothing
        Me.TreasuryDocumentID.HeaderText = "ID"
        Me.TreasuryDocumentID.Width = 0
        '
        'DocumentNumber
        '
        Me.DocumentNumber.Format = ""
        Me.DocumentNumber.FormatInfo = Nothing
        Me.DocumentNumber.HeaderText = "Recibo de Caja"
        Me.DocumentNumber.Width = 75
        '
        'Amount
        '
        Me.Amount.Alignment = System.Windows.Forms.HorizontalAlignment.Right
        Me.Amount.Format = "###,###,###.00"
        Me.Amount.FormatInfo = Nothing
        Me.Amount.HeaderText = "Valor"
        Me.Amount.Width = 75
        '
        'Detail
        '
        Me.Detail.Format = ""
        Me.Detail.FormatInfo = Nothing
        Me.Detail.HeaderText = "Detalle"
        Me.Detail.Width = 150
        '
        'cmdAllCC
        '
        Me.cmdAllCC.Location = New System.Drawing.Point(292, 84)
        Me.cmdAllCC.Name = "cmdAllCC"
        Me.cmdAllCC.Size = New System.Drawing.Size(32, 21)
        Me.cmdAllCC.TabIndex = 33333345
        Me.cmdAllCC.Text = ">>"
        '
        'cmdDeleteCC
        '
        Me.cmdDeleteCC.Location = New System.Drawing.Point(292, 108)
        Me.cmdDeleteCC.Name = "cmdDeleteCC"
        Me.cmdDeleteCC.Size = New System.Drawing.Size(32, 21)
        Me.cmdDeleteCC.TabIndex = 33333346
        Me.cmdDeleteCC.Text = "<"
        '
        'cmdDeleteAllCC
        '
        Me.cmdDeleteAllCC.Location = New System.Drawing.Point(292, 132)
        Me.cmdDeleteAllCC.Name = "cmdDeleteAllCC"
        Me.cmdDeleteAllCC.Size = New System.Drawing.Size(32, 21)
        Me.cmdDeleteAllCC.TabIndex = 33333347
        Me.cmdDeleteAllCC.Text = "<<"
        '
        'cmdAddCC
        '
        Me.cmdAddCC.Location = New System.Drawing.Point(292, 59)
        Me.cmdAddCC.Name = "cmdAddCC"
        Me.cmdAddCC.Size = New System.Drawing.Size(32, 21)
        Me.cmdAddCC.TabIndex = 33333344
        Me.cmdAddCC.Text = ">"
        '
        'UscLabel2
        '
        Me.UscLabel2.AutoSize = true
        Me.UscLabel2.Location = New System.Drawing.Point(8, 16)
        Me.UscLabel2.Name = "UscLabel2"
        Me.UscLabel2.Size = New System.Drawing.Size(41, 13)
        Me.UscLabel2.TabIndex = 33333341
        Me.UscLabel2.Text = "Desde:"
        '
        'UscLabel1
        '
        Me.UscLabel1.AutoSize = true
        Me.UscLabel1.Location = New System.Drawing.Point(147, 16)
        Me.UscLabel1.Name = "UscLabel1"
        Me.UscLabel1.Size = New System.Drawing.Size(38, 13)
        Me.UscLabel1.TabIndex = 33333340
        Me.UscLabel1.Text = "Hasta:"
        '
        'dtHasta
        '
        Me.dtHasta.CustomFormat = "dd/MM/yyyy"
        Me.dtHasta.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtHasta.Location = New System.Drawing.Point(187, 9)
        Me.dtHasta.Name = "dtHasta"
        Me.dtHasta.Size = New System.Drawing.Size(83, 20)
        Me.dtHasta.TabIndex = 33333339
        '
        'dtDesde
        '
        Me.dtDesde.CustomFormat = "dd/MM/yyyy"
        Me.dtDesde.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtDesde.Location = New System.Drawing.Point(55, 10)
        Me.dtDesde.Name = "dtDesde"
        Me.dtDesde.Size = New System.Drawing.Size(86, 20)
        Me.dtDesde.TabIndex = 33333338
        '
        'cmdAgregar
        '
        Me.cmdAgregar.Enabled = false
        Me.cmdAgregar.Location = New System.Drawing.Point(281, 10)
        Me.cmdAgregar.Name = "cmdAgregar"
        Me.cmdAgregar.Size = New System.Drawing.Size(151, 21)
        Me.cmdAgregar.TabIndex = 12
        Me.cmdAgregar.Text = "Agregar Recibos de Caja"
        '
        'GroupBox1
        '
        Me.GroupBox1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.GroupBox1.Controls.Add(Me.chkAgrupa)
        Me.GroupBox1.Controls.Add(Me.lblTRM)
        Me.GroupBox1.Controls.Add(Me.txtTRM)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.txtObservation)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.txtDocumentNumber)
        Me.GroupBox1.Controls.Add(Me.lblBAlanceOfDestination)
        Me.GroupBox1.Controls.Add(Me.lblBalanceOfSource)
        Me.GroupBox1.Controls.Add(Me.txtDestinyBalance)
        Me.GroupBox1.Controls.Add(Me.txtSourceBalance)
        Me.GroupBox1.Controls.Add(Me.lblValue)
        Me.GroupBox1.Controls.Add(Me.txtValue)
        Me.GroupBox1.Controls.Add(Me.lblDestinationAccount)
        Me.GroupBox1.Controls.Add(Me.lblSourceAccount)
        Me.GroupBox1.Controls.Add(Me.cboDestinationAccount)
        Me.GroupBox1.Controls.Add(Me.cboSourceAccount)
        Me.GroupBox1.Controls.Add(Me.dtmDate)
        Me.GroupBox1.Controls.Add(Me.lblRCDate)
        Me.GroupBox1.Location = New System.Drawing.Point(4, 2)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(631, 156)
        Me.GroupBox1.TabIndex = 10001
        Me.GroupBox1.TabStop = false
        '
        'chkAgrupa
        '
        Me.chkAgrupa.AutoSize = true
        Me.chkAgrupa.Location = New System.Drawing.Point(242, 125)
        Me.chkAgrupa.Name = "chkAgrupa"
        Me.chkAgrupa.Size = New System.Drawing.Size(132, 17)
        Me.chkAgrupa.TabIndex = 100007
        Me.chkAgrupa.Text = "Una sola transferencia"
        Me.chkAgrupa.UseVisualStyleBackColor = true
        '
        'lblTRM
        '
        Me.lblTRM.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.lblTRM.AutoSize = true
        Me.lblTRM.Location = New System.Drawing.Point(408, 95)
        Me.lblTRM.Name = "lblTRM"
        Me.lblTRM.Size = New System.Drawing.Size(34, 13)
        Me.lblTRM.TabIndex = 100002
        Me.lblTRM.Text = "TRM:"
        '
        'txtTRM
        '
        Me.txtTRM.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.txtTRM.Location = New System.Drawing.Point(448, 90)
        Me.txtTRM.MaxLength = 12
        Me.txtTRM.Name = "txtTRM"
        Me.txtTRM.Size = New System.Drawing.Size(172, 20)
        Me.txtTRM.TabIndex = 4
        Me.txtTRM.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label2
        '
        Me.Label2.AutoSize = true
        Me.Label2.Location = New System.Drawing.Point(8, 100)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(70, 13)
        Me.Label2.TabIndex = 44
        Me.Label2.Text = "Observación:"
        '
        'txtObservation
        '
        Me.txtObservation.Location = New System.Drawing.Point(115, 95)
        Me.txtObservation.MaxLength = 90
        Me.txtObservation.Name = "txtObservation"
        Me.txtObservation.Size = New System.Drawing.Size(264, 20)
        Me.txtObservation.TabIndex = 3
        '
        'Label1
        '
        Me.Label1.AutoSize = true
        Me.Label1.Location = New System.Drawing.Point(7, 126)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(105, 13)
        Me.Label1.TabIndex = 42
        Me.Label1.Text = "Número Documento:"
        '
        'txtDocumentNumber
        '
        Me.txtDocumentNumber.Enabled = false
        Me.txtDocumentNumber.Location = New System.Drawing.Point(116, 121)
        Me.txtDocumentNumber.MaxLength = 14
        Me.txtDocumentNumber.Name = "txtDocumentNumber"
        Me.txtDocumentNumber.Size = New System.Drawing.Size(112, 20)
        Me.txtDocumentNumber.TabIndex = 5
        '
        'lblBAlanceOfDestination
        '
        Me.lblBAlanceOfDestination.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.lblBAlanceOfDestination.AutoSize = true
        Me.lblBAlanceOfDestination.Location = New System.Drawing.Point(405, 71)
        Me.lblBAlanceOfDestination.Name = "lblBAlanceOfDestination"
        Me.lblBAlanceOfDestination.Size = New System.Drawing.Size(37, 13)
        Me.lblBAlanceOfDestination.TabIndex = 40
        Me.lblBAlanceOfDestination.Text = "Saldo:"
        '
        'lblBalanceOfSource
        '
        Me.lblBalanceOfSource.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.lblBalanceOfSource.AutoSize = true
        Me.lblBalanceOfSource.Location = New System.Drawing.Point(405, 41)
        Me.lblBalanceOfSource.Name = "lblBalanceOfSource"
        Me.lblBalanceOfSource.Size = New System.Drawing.Size(37, 13)
        Me.lblBalanceOfSource.TabIndex = 39
        Me.lblBalanceOfSource.Text = "Saldo:"
        '
        'txtDestinyBalance
        '
        Me.txtDestinyBalance.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.txtDestinyBalance.Location = New System.Drawing.Point(448, 64)
        Me.txtDestinyBalance.Name = "txtDestinyBalance"
        Me.txtDestinyBalance.ReadOnly = true
        Me.txtDestinyBalance.Size = New System.Drawing.Size(172, 20)
        Me.txtDestinyBalance.TabIndex = 10004
        Me.txtDestinyBalance.TabStop = false
        Me.txtDestinyBalance.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtSourceBalance
        '
        Me.txtSourceBalance.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.txtSourceBalance.Location = New System.Drawing.Point(448, 38)
        Me.txtSourceBalance.Name = "txtSourceBalance"
        Me.txtSourceBalance.ReadOnly = true
        Me.txtSourceBalance.Size = New System.Drawing.Size(172, 20)
        Me.txtSourceBalance.TabIndex = 10003
        Me.txtSourceBalance.TabStop = false
        Me.txtSourceBalance.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'lblValue
        '
        Me.lblValue.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.lblValue.AutoSize = true
        Me.lblValue.Location = New System.Drawing.Point(408, 121)
        Me.lblValue.Name = "lblValue"
        Me.lblValue.Size = New System.Drawing.Size(34, 13)
        Me.lblValue.TabIndex = 31
        Me.lblValue.Text = "Valor:"
        '
        'txtValue
        '
        Me.txtValue.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.txtValue.Enabled = false
        Me.txtValue.Location = New System.Drawing.Point(448, 116)
        Me.txtValue.MaxLength = 20
        Me.txtValue.Name = "txtValue"
        Me.txtValue.Size = New System.Drawing.Size(172, 20)
        Me.txtValue.TabIndex = 6
        Me.txtValue.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'lblDestinationAccount
        '
        Me.lblDestinationAccount.AutoSize = true
        Me.lblDestinationAccount.Location = New System.Drawing.Point(8, 74)
        Me.lblDestinationAccount.Name = "lblDestinationAccount"
        Me.lblDestinationAccount.Size = New System.Drawing.Size(98, 13)
        Me.lblDestinationAccount.TabIndex = 28
        Me.lblDestinationAccount.Text = "Cuenta de Destino:"
        '
        'lblSourceAccount
        '
        Me.lblSourceAccount.AutoSize = true
        Me.lblSourceAccount.Location = New System.Drawing.Point(8, 44)
        Me.lblSourceAccount.Name = "lblSourceAccount"
        Me.lblSourceAccount.Size = New System.Drawing.Size(93, 13)
        Me.lblSourceAccount.TabIndex = 27
        Me.lblSourceAccount.Text = "Cuenta de Origen:"
        '
        'cboDestinationAccount
        '
        Me.cboDestinationAccount.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboDestinationAccount.Location = New System.Drawing.Point(115, 68)
        Me.cboDestinationAccount.Name = "cboDestinationAccount"
        Me.cboDestinationAccount.Size = New System.Drawing.Size(264, 21)
        Me.cboDestinationAccount.TabIndex = 2
        '
        'cboSourceAccount
        '
        Me.cboSourceAccount.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboSourceAccount.Location = New System.Drawing.Point(115, 41)
        Me.cboSourceAccount.Name = "cboSourceAccount"
        Me.cboSourceAccount.Size = New System.Drawing.Size(264, 21)
        Me.cboSourceAccount.TabIndex = 1
        '
        'dtmDate
        '
        Me.dtmDate.CustomFormat = "dd/MM/yyyy"
        Me.dtmDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtmDate.Location = New System.Drawing.Point(115, 15)
        Me.dtmDate.Name = "dtmDate"
        Me.dtmDate.Size = New System.Drawing.Size(264, 20)
        Me.dtmDate.TabIndex = 0
        '
        'lblRCDate
        '
        Me.lblRCDate.AutoSize = true
        Me.lblRCDate.Location = New System.Drawing.Point(8, 17)
        Me.lblRCDate.Name = "lblRCDate"
        Me.lblRCDate.Size = New System.Drawing.Size(40, 13)
        Me.lblRCDate.TabIndex = 100006
        Me.lblRCDate.Text = "Fecha:"
        '
        'frmTransferTC
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.Controls.Add(Me.tabListDetail)
        Me.Name = "frmTransferTC"
        Me.Size = New System.Drawing.Size(646, 438)
        Me.Controls.SetChildIndex(Me.tabListDetail, 0)
        Me.tabListDetail.ResumeLayout(false)
        Me.tabList.ResumeLayout(false)
        CType(Me.dtgridList,System.ComponentModel.ISupportInitialize).EndInit
        Me.tabDetail.ResumeLayout(false)
        Me.gbPayments.ResumeLayout(false)
        Me.gbPayments.PerformLayout
        CType(Me.dgRC1,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.dgRC,System.ComponentModel.ISupportInitialize).EndInit
        Me.GroupBox1.ResumeLayout(false)
        Me.GroupBox1.PerformLayout
        Me.ResumeLayout(false)

End Sub

#End Region

#Region "Variables"

        Private mintID As Integer
        Private mintRowCount As Integer
        Private mblnEdit As Boolean
        Private dtRC As DataTable
        Private dtRC1 As DataTable
        Private dtLista As DataTable
        Private dtCuenta1 As DataTable
        Private dtCuenta2 As DataTable
        Private strCOIN As String
        Private dValortotal As Double = 0


#End Region

#Region "Event Handling"

        Private Sub frmTransferTC_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)

            gTlbSaveToolBarState(Me.Name)

            Me.CreaDatasets()
            Me.CargaCombo1()
            Me.NoEdition()

        End Sub

        Private Sub cboSourceAccount_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboSourceAccount.SelectedIndexChanged

            If cboSourceAccount.SelectedIndex > -1 Then

                Dim workRow() As DataRow
                workRow = dtCuenta1.Select("ID='" & cboSourceAccount.SelectedValue & "'")
                If workRow.GetLength(0) > 0 Then
                    strCOIN = workRow(0).Item("CoinIATACode")
                    txtSourceBalance.Text = workRow(0).Item("Balance")
                    txtSourceBalance.Text = Format(CDec(txtSourceBalance.Text), "###,###,###.00")

                End If
                Call CargaCombo2()

            End If

        End Sub

        Private Sub cboDestinationAccount_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboDestinationAccount.SelectedIndexChanged

            If cboDestinationAccount.SelectedIndex > -1 Then

                Dim workRow() As DataRow
                workRow = dtCuenta2.Select("ID='" & cboDestinationAccount.SelectedValue & "'")
                If workRow.GetLength(0) > 0 Then
                    txtDestinyBalance.Text = workRow(0).Item("Balance")
                    txtDestinyBalance.Text = Format(CDec(txtDestinyBalance.Text), "###,###,###.00")
                End If

            End If
            txtObservation.Text = cboDestinationAccount.Text

        End Sub

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                    Call gFirstitem(Me.dtgridList)
                Case 1 'Anterior
                    Call gPrevItem(Me.dtgridList)
                Case 2 'Siguiente
                    Call gNextItem(Me.dtgridList, mintRowCount)
                Case 3 'Ultimo
                    Call gLastItem(Me.dtgridList, mintRowCount)
                Case 4 ' Buscar
                    Call Search()
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)

                    gTlbSaveToolBarState(Me.Name)
                Case 5 'Nuevo
                    Call NewItem()
                Case 6 'Editar

                    mblnEdit = True
                    Call EditItem()
                    'Call gTlbDeActivateNavigation()
                    'gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    'gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    'gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    'gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                    'Call gTlbSaveToolBarState(Me.Name)
                    'Me.tabDetail.Enabled = True
                    Me.tabListDetail.SelectedTab = Me.tabDetail

                Case 7 'Grabar
                    Call SaveItem()
                Case 8 'Deshacer
                    Call gTlbActivateNavigation()
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                    Call gTlbSaveToolBarState(Me.Name)
                    Me.tabDetail.Enabled = False
                    Me.tabListDetail.SelectedTab = Me.tabList
                Case 9 'Borrar
                    Call DeleteItem()
                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub

        Private Sub cmdAgregar_Click(sender As Object, e As EventArgs) Handles cmdAgregar.Click

            Dim objTransferTC As New Treasury.Treasury.TransferTC

            Try
                objTransferTC.udlFile = gstrBackOfficeUDLName
                objTransferTC.FechaDesde = Me.dtDesde.Value
                objTransferTC.FechaHasta = Me.dtHasta.Value
                objTransferTC.ID = Me.cboSourceAccount.SelectedValue
                objTransferTC.ListRCTC()

                Dim workRow() As DataRow, row As DataRow
                workRow = objTransferTC.dsData.Tables(0).Select()
                For Each row In workRow
                    dtRC.ImportRow(row)
                Next
                CalcValor()
                cmdAgregar.Enabled = False

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objTransferTC = Nothing
            End Try


        End Sub

        Private Sub cmdAddCC_Click(sender As Object, e As EventArgs) Handles cmdAddCC.Click

            If Me.dgRC.VisibleRowCount > 0 Then

                Dim workRow() As DataRow
                workRow = dtRC.Select("TreasuryDocumentID='" &
                          Me.dgRC.Item(Me.dgRC.CurrentCell.RowNumber, 0) & "'")
                dtRC1.ImportRow(workRow(0))
                dtRC.Rows.Remove(workRow(0))

            End If
            CalcValor()

        End Sub

        Private Sub cmdAllCC_Click(sender As Object, e As EventArgs) Handles cmdAllCC.Click

            If Me.dgRC.VisibleRowCount > 0 Then

                Dim workRow() As DataRow, row As DataRow
                workRow = dtRC.Select()
                For Each row In workRow
                    dtRC1.ImportRow(row)
                Next
                dtRC.Rows.Clear()

            End If

            CalcValor()

        End Sub

        Private Sub cmdDeleteCC_Click(sender As Object, e As EventArgs) Handles cmdDeleteCC.Click

            If Me.dgRC1.VisibleRowCount > 0 Then

                Dim workRow() As DataRow
                workRow = dtRC1.Select("TreasuryDocumentID='" &
                          Me.dgRC1.Item(Me.dgRC1.CurrentCell.RowNumber, 0) & "'")
                dtRC.ImportRow(workRow(0))
                dtRC1.Rows.Remove(workRow(0))

            End If

            CalcValor()

        End Sub

        Private Sub cmdDeleteAllCC_Click(sender As Object, e As EventArgs) Handles cmdDeleteAllCC.Click

            If Me.dgRC1.VisibleRowCount > 0 Then

                Dim workRow() As DataRow, row As DataRow
                workRow = dtRC1.Select()
                For Each row In workRow
                    dtRC.ImportRow(row)
                Next
                dtRC1.Rows.Clear()

            End If
            CalcValor()

        End Sub

        Private Sub chkAgrupa_CheckedChanged(sender As Object, e As EventArgs) Handles chkAgrupa.CheckedChanged

            If chkAgrupa.Checked Then
                Me.txtDocumentNumber.Enabled = True
            Else
                Me.txtDocumentNumber.Enabled = False
            End If

        End Sub

        Private Sub tabListDetail_Click(sender As Object, e As EventArgs) Handles tabListDetail.Click

            If Me.tabListDetail.SelectedTab.Name = "tabDetail" Then
                If dtgridList.VisibleRowCount > 0 Then
                    EditItem()
                End If
            End If

        End Sub

#End Region

#Region "Methods"

        Private Sub CalcValor()

            dValortotal = 0
            Dim row As DataRow

            For Each row In dtRC1.Rows
                dValortotal += CDec(row.Item("Amount"))
            Next
            txtValue.Text = dValortotal
            txtValue.Text = Format(CDec(txtValue.Text), "###,###,###.00")

        End Sub

        Private Sub CargaCombo1()

            Dim objTransferTC As New Treasury.Treasury.TransferTC

            Try
                objTransferTC.udlFile = gstrBackOfficeUDLName
                objTransferTC.Coin = ""
                objTransferTC.Tipo = 2     '6 cajas tc  ahora es ENTRE 3 Y 6 DIRECTAMENTE EN EL SP
                objTransferTC.GetCuentasTC()
                dtCuenta1 = objTransferTC.dsData.Tables(0)

                RemoveHandler cboSourceAccount.SelectedIndexChanged, AddressOf cboSourceAccount_SelectedIndexChanged

                Me.cboSourceAccount.DataSource = dtCuenta1
                Me.cboSourceAccount.DisplayMember = "Cuenta"
                Me.cboSourceAccount.ValueMember = "ID"

                AddHandler cboSourceAccount.SelectedIndexChanged, AddressOf cboSourceAccount_SelectedIndexChanged

                Dim oo As Object
                Dim ii As System.EventArgs
                cboSourceAccount_SelectedIndexChanged(oo, ii)
                cboDestinationAccount_SelectedIndexChanged(oo, ii)


            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objTransferTC = Nothing
            End Try

        End Sub

        Private Sub CargaCombo2()

            Dim objTransferTC As New Treasury.Treasury.TransferTC

            Try
                objTransferTC.udlFile = gstrBackOfficeUDLName
                objTransferTC.Coin = strCOIN
                objTransferTC.Tipo = 7     ' TODAS 
                objTransferTC.GetCuentasTC()
                dtCuenta2 = objTransferTC.dsData.Tables(0)

                RemoveHandler cboDestinationAccount.SelectedIndexChanged, AddressOf cboDestinationAccount_SelectedIndexChanged

                Me.cboDestinationAccount.DataSource = dtCuenta2
                Me.cboDestinationAccount.DisplayMember = "Cuenta"
                Me.cboDestinationAccount.ValueMember = "ID"

                AddHandler cboDestinationAccount.SelectedIndexChanged, AddressOf cboDestinationAccount_SelectedIndexChanged


            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objTransferTC = Nothing
            End Try

        End Sub


        Private Function VerifyIfClosed() As Boolean

            Dim objTransferTC As New Treasury.Treasury.TransferTC

            Try
                objTransferTC.udlFile = gstrBackOfficeUDLName
                objTransferTC.TreasuryAccountsID1 = cboSourceAccount.SelectedValue
                objTransferTC.TreasuryAccountsID2 = cboDestinationAccount.SelectedValue
                objTransferTC.FechaDesde = dtmDate.Value

                Return objTransferTC.VerificaCierre

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objTransferTC = Nothing
            End Try

        End Function


        Private Sub SaveItem()


            Dim val1 As Double, val2 As Double, val3 As Double, si As Boolean = True

            val1 = txtSourceBalance.Text
            val2 = txtValue.Text
            val3 = txtTRM.Text


            If txtDocumentNumber.Text.Length = 0 And chkAgrupa.Checked Then
                MessageBox.Show("Debe digitar el número de transferencia", "Tesorería", MessageBoxButtons.OK, MessageBoxIcon.Error)
                si = False
            End If

            If val1 - val2 < 0 Then
                MessageBox.Show("Saldo en caja origen menor al valor de transferencia", "Tesorería", MessageBoxButtons.OK, MessageBoxIcon.Error)
                si = False
            End If

            If val2 <= 0 And si Then
                MessageBox.Show("No existe valor a transferir", "Tesorería", MessageBoxButtons.OK, MessageBoxIcon.Error)
                si = False
            End If

            If val3 <= 0 And si Then
                MessageBox.Show("Debe digitar la TRM", "Tesorería", MessageBoxButtons.OK, MessageBoxIcon.Error)
                si = False
            End If


            If dtRC1.Rows.Count = 0 And si Then
                MessageBox.Show("No existe valor a transferir", "Tesorería", MessageBoxButtons.OK, MessageBoxIcon.Error)
                si = False
            End If

            If VerifyIfClosed() = False And si Then
                MessageBox.Show("Existe cierre de tesorería o contable ", "Tesorería", MessageBoxButtons.OK, MessageBoxIcon.Error)
                si = False
            End If


            If si Then

                Dim objTransferTC As New Treasury.Treasury.TransferTC

                Try

                    objTransferTC.udlFile = gstrBackOfficeUDLName
                    objTransferTC.RC1 = dtRC1
                    objTransferTC.AgyBranch = gintTravelAgencyBranchID
                    objTransferTC.Observation = txtObservation.Text
                    objTransferTC.Usuario = gstrUsuario
                    objTransferTC.Document = txtDocumentNumber.Text
                    objTransferTC.Trm = txtTRM.Text
                    objTransferTC.FechaDesde = dtmDate.Value   'dtDesde.Value
                    objTransferTC.TreasuryAccountsID1 = cboSourceAccount.SelectedValue
                    objTransferTC.TreasuryAccountsID2 = cboDestinationAccount.SelectedValue
                    objTransferTC.SaveTransfer()
                    MessageBox.Show("Transferencia guardada exitosamente", "Tesorería", MessageBoxButtons.OK, MessageBoxIcon.Information)

                Catch ex As Exception
                    MessageBox.Show(ex.Message, "Tesorería", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Finally
                    objTransferTC = Nothing
                End Try

                NoEdition()
                'Me.ListGrilla()
                Call gTlbActivateNavigation()
                Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                Call gTlbSaveToolBarState(Me.Name)
                Me.tabDetail.Enabled = False
                Me.tabListDetail.SelectedTab = Me.tabList
                Search1()

            End If


        End Sub

        Private Sub NewItem()

            Me.dtmDate.Value = Date.Now
            Me.tabDetail.Enabled = True
            cmdAgregar.Enabled = True

            txtObservation.Text = ""
            txtTRM.Text = 0
            txtTRM.Text = Format(CDec(Me.txtTRM.Text), "###,###,###.00")
            txtValue.Text = 0
            txtValue.Text = Format(CDec(Me.txtValue.Text), "###,###,###.00")
            dtRC.Clear()
            dtRC1.Clear()

            Call LoadDetail(0)
            Me.mintID = 0
            Me.tabListDetail.SelectedTab = Me.tabDetail
            Me.Edition()
            Me.dtmDate.Focus()

            Call gTlbDeActivateNavigation()
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            Call gTlbSaveToolBarState(Me.Name)

        End Sub

        Function DeleteItem()

        End Function


        Private Sub Search1()

            dtLista.Clear()

            Dim dsDataset As New DataSet
            Dim objNewForm As New frmSearchTransfer
            objNewForm.Origen = 1
            Dim blnSearchOK As Boolean = False

            Me.tabListDetail.SelectedTab = Me.tabList
            Me.tabList.Enabled = True
            Me.tabDetail.Enabled = False

            'objNewForm.ShowDialog()
            objNewForm.rdTenNotes.Checked = True
            Dim oo As Object
            Dim ii As System.EventArgs
            cboSourceAccount_SelectedIndexChanged(oo, ii)
            objNewForm.btnConfirmar_Click(oo, ii)

            If objNewForm.SearchOk Then
                Dim workRow() As DataRow, row As DataRow
                workRow = objNewForm.dsTransfer.Tables(0).Select()
                For Each row In workRow
                    dtLista.ImportRow(row)
                Next
            End If
            objNewForm = Nothing

        End Sub

        Private Sub Search()

            dtLista.Clear()

            Dim dsDataset As New DataSet
            Dim objNewForm As New frmSearchTransfer
            objNewForm.Origen = 1
            Dim blnSearchOK As Boolean = False

            Me.tabListDetail.SelectedTab = Me.tabList
            Me.tabList.Enabled = True
            Me.tabDetail.Enabled = False

            objNewForm.ShowDialog()

            If objNewForm.SearchOk Then
                Dim workRow() As DataRow, row As DataRow
                workRow = objNewForm.dsTransfer.Tables(0).Select()
                For Each row In workRow
                    dtLista.ImportRow(row)
                Next
            End If
            objNewForm = Nothing

        End Sub

        Private Sub LoadDetail(intIDb As Integer)

            Dim workRow() As DataRow, row As DataRow
            workRow = dtLista.Select("TreasuryDocumentID='" & intIDb & "'")
            If workRow.Count > 0 Then

                dtmDate.Value = workRow(0).Item("Fecha")
                txtObservation.Text = workRow(0).Item("Detail")
                txtDocumentNumber.Text = workRow(0).Item("DocumentNumber")
                txtValue.Text = workRow(0).Item("Amount")
                txtValue.Text = Format(CDec(Me.txtValue.Text), "###,###,###.00")

                Dim objTransferTC As New Treasury.Treasury.TransferTC
                objTransferTC.udlFile = gstrBackOfficeUDLName
                objTransferTC.ID = intIDb
                objTransferTC.loadTRC()
                Dim dsDD As New DataSet
                dsDD = objTransferTC.dsData

                dtRC1.Clear()

                Dim workRow1() As DataRow, row1 As DataRow
                workRow1 = dsDD.Tables(0).Select()
                For Each row1 In workRow1
                    dtRC1.ImportRow(row1)
                Next

                txtTRM.Text = dsDD.Tables(1).Rows(0).Item("TRM")
                txtTRM.Text = Format(CDec(Me.txtTRM.Text), "###,###,###.00")
                cboSourceAccount.SelectedValue = dsDD.Tables(1).Rows(0).Item("ACCID1")
                cboDestinationAccount.SelectedValue = dsDD.Tables(1).Rows(0).Item("ACCID2")

            End If

        End Sub

        Private Function EditItem()
            If dtgridList.VisibleRowCount > 0 And dtLista.Rows.Count > 0 Then
                LoadDetail(dtgridList.Item(Me.dtgridList.CurrentCell.RowNumber, 0))
            End If
            NoEdition()
        End Function

        Private Sub NoEdition()

            Me.dtmDate.Enabled = False
            Me.cboSourceAccount.Enabled = False
            Me.cboDestinationAccount.Enabled = False
            Me.txtObservation.Enabled = False
            ' Me.txtDocumentNumber.Enabled = False
            Me.dtDesde.Enabled = False
            Me.dtHasta.Enabled = False
            Me.cmdAddCC.Enabled = False
            Me.cmdAllCC.Enabled = False
            Me.cmdDeleteCC.Enabled = False
            Me.cmdDeleteAllCC.Enabled = False
            Me.chkAgrupa.Enabled = False
            txtTRM.Enabled = False

        End Sub

        Private Sub CreaDatasets()

            dtRC = New DataTable("dtRC")
            dtRC1 = New DataTable("dtRC1")
            dtLista = New DataTable("dtLista")

            dtRC.Columns.Add("TreasuryDocumentID", System.Type.GetType("System.Int32"))
            dtRC.Columns.Add("DocumentNumber", System.Type.GetType("System.String"))
            dtRC.Columns.Add("Amount", System.Type.GetType("System.Double"))
            dtRC.Columns.Add("Detail", System.Type.GetType("System.String"))

            ' dtRC1 = dtRC.Clone()

            dtRC1.Columns.Add("TreasuryDocumentID", System.Type.GetType("System.Int32"))
            dtRC1.Columns.Add("DocumentNumber", System.Type.GetType("System.String"))
            dtRC1.Columns.Add("Amount", System.Type.GetType("System.Double"))
            dtRC1.Columns.Add("Detail", System.Type.GetType("System.String"))

            dtLista.Columns.Add("TreasuryDocumentID", System.Type.GetType("System.Int32"))
            dtLista.Columns.Add("DocumentNumber", System.Type.GetType("System.String"))
            dtLista.Columns.Add("Fecha", System.Type.GetType("System.DateTime"))
            dtLista.Columns.Add("Amount", System.Type.GetType("System.Double"))
            dtLista.Columns.Add("Detail", System.Type.GetType("System.String"))
            dtLista.Columns.Add("Estado", System.Type.GetType("System.String"))

            Me.dgRC.DataSource = dtRC
            Me.dgRC.TableStyles(0).MappingName = dtRC.TableName
            Me.dgRC.TableStyles(0).GridColumnStyles(0).MappingName = "TreasuryDocumentID"
            Me.dgRC.TableStyles(0).GridColumnStyles(1).MappingName = "DocumentNumber"
            Me.dgRC.TableStyles(0).GridColumnStyles(2).MappingName = "Amount"
            Me.dgRC.TableStyles(0).GridColumnStyles(3).MappingName = "Detail"

            Me.dgRC1.DataSource = dtRC1
            Me.dgRC1.TableStyles(0).MappingName = dtRC1.TableName
            Me.dgRC1.TableStyles(0).GridColumnStyles(0).MappingName = "TreasuryDocumentID"
            Me.dgRC1.TableStyles(0).GridColumnStyles(1).MappingName = "DocumentNumber"
            Me.dgRC1.TableStyles(0).GridColumnStyles(2).MappingName = "Amount"
            Me.dgRC1.TableStyles(0).GridColumnStyles(3).MappingName = "Detail"

            dtgridList.DataSource = dtLista
            dtgridList.TableStyles(0).MappingName = dtLista.TableName
            dtgridList.TableStyles(0).GridColumnStyles(0).MappingName = "TreasuryDocumentID"
            dtgridList.TableStyles(0).GridColumnStyles(1).MappingName = "DocumentNumber"
            dtgridList.TableStyles(0).GridColumnStyles(2).MappingName = "Fecha"
            dtgridList.TableStyles(0).GridColumnStyles(3).MappingName = "Amount"
            dtgridList.TableStyles(0).GridColumnStyles(4).MappingName = "Detail"
            dtgridList.TableStyles(0).GridColumnStyles(5).MappingName = "Estado"

        End Sub

        Private Sub Edition()

            Me.dtmDate.Enabled = True
            Me.cboSourceAccount.Enabled = True
            Me.cboDestinationAccount.Enabled = True
            Me.txtObservation.Enabled = True
            'Me.txtDocumentNumber.Enabled = True
            Me.dtDesde.Enabled = True
            Me.dtHasta.Enabled = True
            Me.cmdAddCC.Enabled = True
            Me.cmdAllCC.Enabled = True
            Me.cmdDeleteCC.Enabled = True
            Me.cmdDeleteAllCC.Enabled = True
            Me.chkAgrupa.Enabled = True
            txtTRM.Enabled = True

        End Sub

        Private Sub txtTRM_TextChanged(sender As Object, e As EventArgs) Handles txtTRM.TextChanged

            If txtTRM.Text.Length > 0 Then

                Try
                    Format(CDec(txtTRM.Text), "###,###,###.00")
                Catch ex As Exception
                    Me.txtTRM.Text = 0.0
                    Me.txtTRM.Focus()
                End Try

            End If
        End Sub

        Private Sub txtTRM_GotFocus(sender As Object, e As EventArgs) Handles txtTRM.GotFocus
            txtTRM.SelectAll()
        End Sub

        Private Sub txtTRM_LostFocus(sender As Object, e As EventArgs) Handles txtTRM.LostFocus
            txtTRM.Text = Format(CDec(Me.txtTRM.Text), "###,###,###.00")
        End Sub


#End Region

        Friend WithEvents UscLabel2 As IntegraMenuUserC.uscLabel
        Friend WithEvents UscLabel1 As IntegraMenuUserC.uscLabel
        Friend WithEvents dtHasta As DateTimePicker
        Friend WithEvents dtDesde As DateTimePicker
        Friend WithEvents cmdAgregar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdAllCC As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdDeleteCC As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdDeleteAllCC As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdAddCC As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents chkAgrupa As CheckBox
        Friend WithEvents dgRC1 As DataGrid
        Friend WithEvents dgRC As DataGrid
        Friend WithEvents DataGridTableStyle1 As DataGridTableStyle
        Friend WithEvents TreasuryDocumentID As DataGridTextBoxColumn
        Friend WithEvents DocumentNumber As DataGridTextBoxColumn
        Friend WithEvents Amount As DataGridTextBoxColumn
        Friend WithEvents TreasuryDocumentID2 As DataGridTextBoxColumn
        Friend WithEvents DocumentNumber2 As DataGridTextBoxColumn
        Friend WithEvents Amount2 As DataGridTextBoxColumn
        Friend WithEvents Detail2 As DataGridTextBoxColumn
        Friend WithEvents TreasuryDocumentID1 As DataGridTextBoxColumn
        Friend WithEvents DocumentNumber1 As DataGridTextBoxColumn
        Friend WithEvents Amount1 As DataGridTextBoxColumn
        Friend WithEvents Detail1 As DataGridTextBoxColumn
        Friend WithEvents Detail As DataGridTextBoxColumn
        Friend WithEvents Fecha1 As DataGridTextBoxColumn
        Friend WithEvents Estado1 As DataGridTextBoxColumn

    End Class

End Namespace

