Imports CrystalDecisions.CrystalReports.Engine
Imports System
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Treasury_IO
    Public Class frmOutcome
        ' Inherits IntegraMenuUserC.IntegraForm
        Inherits IntegraMenuUserC.ContainerUF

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
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents tabList As System.Windows.Forms.TabPage
        Friend WithEvents tabDetail As System.Windows.Forms.TabPage
        Friend WithEvents lblBeneficiary As IntegraMenuUserC.uscLabel
        Friend WithEvents txtBeneficiary As System.Windows.Forms.TextBox
        Friend WithEvents lblValue As IntegraMenuUserC.uscLabel
        Friend WithEvents txtObservation As System.Windows.Forms.TextBox
        Friend WithEvents lblObservation As IntegraMenuUserC.uscLabel
        Friend WithEvents grbOutCome As System.Windows.Forms.GroupBox
        Friend WithEvents lblAccountNumber As IntegraMenuUserC.uscLabel
        Friend WithEvents grdList As System.Windows.Forms.DataGrid
        Friend WithEvents cboListTreasuryAccounts As System.Windows.Forms.ComboBox
        Friend WithEvents cboListStockCheck As System.Windows.Forms.ComboBox
        Friend WithEvents cmdSearchThridParty As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents dgrConcepts As System.Windows.Forms.DataGrid
        Friend WithEvents DataGridTableStyle2 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn4 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn5 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn6 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents lblCheckNumber As IntegraMenuUserC.uscLabel
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn7 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn8 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn9 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents Label4 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtIdentification As System.Windows.Forms.TextBox
        Friend WithEvents lblCustomer As IntegraMenuUserC.uscLabel
        Friend WithEvents txtFirstName As System.Windows.Forms.TextBox
        Friend WithEvents btnRemove As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents DataGridTableStyle3 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents optCheck As System.Windows.Forms.RadioButton
        Friend WithEvents optChash As System.Windows.Forms.RadioButton
        Friend WithEvents btnAnullate As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtSaldo As System.Windows.Forms.TextBox
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents lblBalance As IntegraMenuUserC.uscLabel
        Friend WithEvents lblOutComeNumber As IntegraMenuUserC.uscLabel
        Friend WithEvents txtOutComeNumber As System.Windows.Forms.TextBox
        Friend WithEvents Panel2 As System.Windows.Forms.Panel
        Friend WithEvents Panel1 As System.Windows.Forms.Panel
        Friend WithEvents txtTotalAmount As System.Windows.Forms.TextBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.tabListDetail = New System.Windows.Forms.TabControl()
        Me.tabList = New System.Windows.Forms.TabPage()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.btnAnullate = New IntegraMenuUserC.uscIntegraBoton()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.grdList = New System.Windows.Forms.DataGrid()
        Me.DataGridTableStyle3 = New System.Windows.Forms.DataGridTableStyle()
        Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
        Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn7 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn8 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn9 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.tabDetail = New System.Windows.Forms.TabPage()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.txtTotalAmount = New System.Windows.Forms.TextBox()
        Me.dgrConcepts = New System.Windows.Forms.DataGrid()
        Me.DataGridTableStyle2 = New System.Windows.Forms.DataGridTableStyle()
        Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn5 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn6 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.grbOutCome = New System.Windows.Forms.GroupBox()
        Me.lblOutComeNumber = New IntegraMenuUserC.uscLabel()
        Me.txtOutComeNumber = New System.Windows.Forms.TextBox()
        Me.lblBalance = New IntegraMenuUserC.uscLabel()
        Me.txtSaldo = New System.Windows.Forms.TextBox()
        Me.optCheck = New System.Windows.Forms.RadioButton()
        Me.optChash = New System.Windows.Forms.RadioButton()
        Me.Label4 = New IntegraMenuUserC.uscLabel()
        Me.txtIdentification = New System.Windows.Forms.TextBox()
        Me.lblCustomer = New IntegraMenuUserC.uscLabel()
        Me.txtFirstName = New System.Windows.Forms.TextBox()
        Me.lblCheckNumber = New IntegraMenuUserC.uscLabel()
        Me.cmdSearchThridParty = New IntegraMenuUserC.uscIntegraBoton()
        Me.cboListStockCheck = New System.Windows.Forms.ComboBox()
        Me.cboListTreasuryAccounts = New System.Windows.Forms.ComboBox()
        Me.lblAccountNumber = New IntegraMenuUserC.uscLabel()
        Me.txtObservation = New System.Windows.Forms.TextBox()
        Me.lblObservation = New IntegraMenuUserC.uscLabel()
        Me.txtBeneficiary = New System.Windows.Forms.TextBox()
        Me.lblBeneficiary = New IntegraMenuUserC.uscLabel()
        Me.lblValue = New IntegraMenuUserC.uscLabel()
        Me.btnRemove = New IntegraMenuUserC.uscIntegraBoton()
        Me.tabListDetail.SuspendLayout
        Me.tabList.SuspendLayout
        Me.Panel2.SuspendLayout
        Me.Panel1.SuspendLayout
        CType(Me.grdList,System.ComponentModel.ISupportInitialize).BeginInit
        Me.tabDetail.SuspendLayout
        Me.GroupBox1.SuspendLayout
        CType(Me.dgrConcepts,System.ComponentModel.ISupportInitialize).BeginInit
        Me.grbOutCome.SuspendLayout
        Me.SuspendLayout
        '
        'tabListDetail
        '
        Me.tabListDetail.Controls.Add(Me.tabList)
        Me.tabListDetail.Controls.Add(Me.tabDetail)
        Me.tabListDetail.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tabListDetail.Location = New System.Drawing.Point(0, 75)
        Me.tabListDetail.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.tabListDetail.Multiline = true
        Me.tabListDetail.Name = "tabListDetail"
        Me.tabListDetail.SelectedIndex = 0
        Me.tabListDetail.Size = New System.Drawing.Size(1337, 944)
        Me.tabListDetail.TabIndex = 0
        '
        'tabList
        '
        Me.tabList.Controls.Add(Me.Panel2)
        Me.tabList.Controls.Add(Me.Panel1)
        Me.tabList.Location = New System.Drawing.Point(8, 40)
        Me.tabList.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.tabList.Name = "tabList"
        Me.tabList.Size = New System.Drawing.Size(1321, 896)
        Me.tabList.TabIndex = 0
        Me.tabList.Text = "Lista"
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.btnAnullate)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Panel2.Location = New System.Drawing.Point(0, 838)
        Me.Panel2.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(1321, 58)
        Me.Panel2.TabIndex = 3
        '
        'btnAnullate
        '
        Me.btnAnullate.Dock = System.Windows.Forms.DockStyle.Right
        Me.btnAnullate.Location = New System.Drawing.Point(1079, 0)
        Me.btnAnullate.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.btnAnullate.Name = "btnAnullate"
        Me.btnAnullate.Size = New System.Drawing.Size(242, 58)
        Me.btnAnullate.TabIndex = 1
        Me.btnAnullate.Text = "Anular Agreso"
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.grdList)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1321, 896)
        Me.Panel1.TabIndex = 2
        '
        'grdList
        '
        Me.grdList.DataMember = ""
        Me.grdList.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grdList.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.grdList.Location = New System.Drawing.Point(0, 0)
        Me.grdList.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.grdList.Name = "grdList"
        Me.grdList.Size = New System.Drawing.Size(1321, 896)
        Me.grdList.TabIndex = 0
        Me.grdList.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle3, Me.DataGridTableStyle1})
        '
        'DataGridTableStyle3
        '
        Me.DataGridTableStyle3.DataGrid = Me.grdList
        Me.DataGridTableStyle3.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.DataGridTableStyle3.ReadOnly = true
        '
        'DataGridTableStyle1
        '
        Me.DataGridTableStyle1.DataGrid = Me.grdList
        Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3, Me.DataGridTextBoxColumn7, Me.DataGridTextBoxColumn8, Me.DataGridTextBoxColumn9})
        Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.DataGridTableStyle1.ReadOnly = true
        '
        'DataGridTextBoxColumn1
        '
        Me.DataGridTextBoxColumn1.Format = ""
        Me.DataGridTextBoxColumn1.FormatInfo = Nothing
        Me.DataGridTextBoxColumn1.HeaderText = "Fecha"
        Me.DataGridTextBoxColumn1.Width = 65
        '
        'DataGridTextBoxColumn2
        '
        Me.DataGridTextBoxColumn2.Alignment = System.Windows.Forms.HorizontalAlignment.Right
        Me.DataGridTextBoxColumn2.Format = ""
        Me.DataGridTextBoxColumn2.FormatInfo = Nothing
        Me.DataGridTextBoxColumn2.HeaderText = "Número"
        Me.DataGridTextBoxColumn2.Width = 75
        '
        'DataGridTextBoxColumn3
        '
        Me.DataGridTextBoxColumn3.Format = ""
        Me.DataGridTextBoxColumn3.FormatInfo = Nothing
        Me.DataGridTextBoxColumn3.HeaderText = "Banco"
        Me.DataGridTextBoxColumn3.Width = 120
        '
        'DataGridTextBoxColumn7
        '
        Me.DataGridTextBoxColumn7.Format = ""
        Me.DataGridTextBoxColumn7.FormatInfo = Nothing
        Me.DataGridTextBoxColumn7.HeaderText = "Cuenta"
        Me.DataGridTextBoxColumn7.Width = 140
        '
        'DataGridTextBoxColumn8
        '
        Me.DataGridTextBoxColumn8.Alignment = System.Windows.Forms.HorizontalAlignment.Right
        Me.DataGridTextBoxColumn8.Format = "###,###,###,###.00"
        Me.DataGridTextBoxColumn8.FormatInfo = Nothing
        Me.DataGridTextBoxColumn8.HeaderText = "Valor"
        Me.DataGridTextBoxColumn8.Width = 80
        '
        'DataGridTextBoxColumn9
        '
        Me.DataGridTextBoxColumn9.Format = ""
        Me.DataGridTextBoxColumn9.FormatInfo = Nothing
        Me.DataGridTextBoxColumn9.HeaderText = "Estado"
        Me.DataGridTextBoxColumn9.Width = 80
        '
        'tabDetail
        '
        Me.tabDetail.Controls.Add(Me.GroupBox1)
        Me.tabDetail.Location = New System.Drawing.Point(8, 40)
        Me.tabDetail.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.tabDetail.Name = "tabDetail"
        Me.tabDetail.Size = New System.Drawing.Size(1321, 896)
        Me.tabDetail.TabIndex = 1
        Me.tabDetail.Text = "Detalle"
        '
        'GroupBox1
        '
        Me.GroupBox1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom)  _
            Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.GroupBox1.Controls.Add(Me.txtTotalAmount)
        Me.GroupBox1.Controls.Add(Me.dgrConcepts)
        Me.GroupBox1.Controls.Add(Me.grbOutCome)
        Me.GroupBox1.Controls.Add(Me.lblValue)
        Me.GroupBox1.Controls.Add(Me.btnRemove)
        Me.GroupBox1.Location = New System.Drawing.Point(8, 5)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.GroupBox1.Size = New System.Drawing.Size(1305, 881)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = false
        '
        'txtTotalAmount
        '
        Me.txtTotalAmount.Location = New System.Drawing.Point(954, 800)
        Me.txtTotalAmount.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.txtTotalAmount.Name = "txtTotalAmount"
        Me.txtTotalAmount.Size = New System.Drawing.Size(334, 32)
        Me.txtTotalAmount.TabIndex = 13
        Me.txtTotalAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'dgrConcepts
        '
        Me.dgrConcepts.DataMember = ""
        Me.dgrConcepts.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.dgrConcepts.Location = New System.Drawing.Point(11, 398)
        Me.dgrConcepts.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.dgrConcepts.Name = "dgrConcepts"
        Me.dgrConcepts.Size = New System.Drawing.Size(1280, 385)
        Me.dgrConcepts.TabIndex = 9
        Me.dgrConcepts.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle2})
        '
        'DataGridTableStyle2
        '
        Me.DataGridTableStyle2.DataGrid = Me.dgrConcepts
        Me.DataGridTableStyle2.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn4, Me.DataGridTextBoxColumn5, Me.DataGridTextBoxColumn6})
        Me.DataGridTableStyle2.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.DataGridTableStyle2.ReadOnly = true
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
        Me.DataGridTextBoxColumn5.HeaderText = "Descripción"
        Me.DataGridTextBoxColumn5.Width = 350
        '
        'DataGridTextBoxColumn6
        '
        Me.DataGridTextBoxColumn6.Format = "###,###,###,###.00"
        Me.DataGridTextBoxColumn6.FormatInfo = Nothing
        Me.DataGridTextBoxColumn6.HeaderText = "Valor"
        Me.DataGridTextBoxColumn6.Width = 155
        '
        'grbOutCome
        '
        Me.grbOutCome.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom)  _
            Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.grbOutCome.Controls.Add(Me.lblOutComeNumber)
        Me.grbOutCome.Controls.Add(Me.txtOutComeNumber)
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
        Me.grbOutCome.Controls.Add(Me.txtObservation)
        Me.grbOutCome.Controls.Add(Me.lblObservation)
        Me.grbOutCome.Controls.Add(Me.txtBeneficiary)
        Me.grbOutCome.Controls.Add(Me.lblBeneficiary)
        Me.grbOutCome.Location = New System.Drawing.Point(11, 18)
        Me.grbOutCome.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.grbOutCome.Name = "grbOutCome"
        Me.grbOutCome.Padding = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.grbOutCome.Size = New System.Drawing.Size(1282, 398)
        Me.grbOutCome.TabIndex = 1
        Me.grbOutCome.TabStop = false
        '
        'lblOutComeNumber
        '
        Me.lblOutComeNumber.AutoSize = true
        Me.lblOutComeNumber.Location = New System.Drawing.Point(795, 200)
        Me.lblOutComeNumber.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.lblOutComeNumber.Name = "lblOutComeNumber"
        Me.lblOutComeNumber.Size = New System.Drawing.Size(87, 26)
        Me.lblOutComeNumber.TabIndex = 3011
        Me.lblOutComeNumber.Text = "Egreso:"
        '
        'txtOutComeNumber
        '
        Me.txtOutComeNumber.Enabled = false
        Me.txtOutComeNumber.Location = New System.Drawing.Point(897, 194)
        Me.txtOutComeNumber.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.txtOutComeNumber.MaxLength = 20
        Me.txtOutComeNumber.Name = "txtOutComeNumber"
        Me.txtOutComeNumber.Size = New System.Drawing.Size(368, 32)
        Me.txtOutComeNumber.TabIndex = 3010
        Me.txtOutComeNumber.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'lblBalance
        '
        Me.lblBalance.AutoSize = true
        Me.lblBalance.Location = New System.Drawing.Point(795, 148)
        Me.lblBalance.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.lblBalance.Name = "lblBalance"
        Me.lblBalance.Size = New System.Drawing.Size(74, 26)
        Me.lblBalance.TabIndex = 3009
        Me.lblBalance.Text = "Saldo:"
        '
        'txtSaldo
        '
        Me.txtSaldo.Enabled = false
        Me.txtSaldo.Location = New System.Drawing.Point(897, 142)
        Me.txtSaldo.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.txtSaldo.MaxLength = 20
        Me.txtSaldo.Name = "txtSaldo"
        Me.txtSaldo.Size = New System.Drawing.Size(368, 32)
        Me.txtSaldo.TabIndex = 3008
        Me.txtSaldo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'optCheck
        '
        Me.optCheck.Location = New System.Drawing.Point(245, 84)
        Me.optCheck.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.optCheck.Name = "optCheck"
        Me.optCheck.Size = New System.Drawing.Size(208, 47)
        Me.optCheck.TabIndex = 3006
        Me.optCheck.Text = "Cheque"
        '
        'optChash
        '
        Me.optChash.Location = New System.Drawing.Point(526, 84)
        Me.optChash.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.optChash.Name = "optChash"
        Me.optChash.Size = New System.Drawing.Size(226, 47)
        Me.optChash.TabIndex = 3007
        Me.optChash.Text = "Efectivo"
        '
        'Label4
        '
        Me.Label4.AutoSize = true
        Me.Label4.Location = New System.Drawing.Point(18, 32)
        Me.Label4.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(145, 26)
        Me.Label4.TabIndex = 3005
        Me.Label4.Text = "Identificación:"
        '
        'txtIdentification
        '
        Me.txtIdentification.Location = New System.Drawing.Point(240, 28)
        Me.txtIdentification.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.txtIdentification.MaxLength = 20
        Me.txtIdentification.Name = "txtIdentification"
        Me.txtIdentification.Size = New System.Drawing.Size(337, 32)
        Me.txtIdentification.TabIndex = 3001
        '
        'lblCustomer
        '
        Me.lblCustomer.AutoSize = true
        Me.lblCustomer.Location = New System.Drawing.Point(655, 32)
        Me.lblCustomer.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.lblCustomer.Name = "lblCustomer"
        Me.lblCustomer.Size = New System.Drawing.Size(96, 26)
        Me.lblCustomer.TabIndex = 3004
        Me.lblCustomer.Text = "Nombre:"
        '
        'txtFirstName
        '
        Me.txtFirstName.Enabled = false
        Me.txtFirstName.Location = New System.Drawing.Point(769, 26)
        Me.txtFirstName.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.txtFirstName.MaxLength = 50
        Me.txtFirstName.Name = "txtFirstName"
        Me.txtFirstName.Size = New System.Drawing.Size(496, 32)
        Me.txtFirstName.TabIndex = 3002
        '
        'lblCheckNumber
        '
        Me.lblCheckNumber.AutoSize = true
        Me.lblCheckNumber.Location = New System.Drawing.Point(18, 200)
        Me.lblCheckNumber.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.lblCheckNumber.Name = "lblCheckNumber"
        Me.lblCheckNumber.Size = New System.Drawing.Size(128, 26)
        Me.lblCheckNumber.TabIndex = 17
        Me.lblCheckNumber.Text = "Cheque No:"
        '
        'cmdSearchThridParty
        '
        Me.cmdSearchThridParty.Location = New System.Drawing.Point(585, 26)
        Me.cmdSearchThridParty.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.cmdSearchThridParty.Name = "cmdSearchThridParty"
        Me.cmdSearchThridParty.Size = New System.Drawing.Size(52, 46)
        Me.cmdSearchThridParty.TabIndex = 16
        Me.cmdSearchThridParty.Text = "..."
        '
        'cboListStockCheck
        '
        Me.cboListStockCheck.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboListStockCheck.Enabled = false
        Me.cboListStockCheck.Location = New System.Drawing.Point(245, 196)
        Me.cboListStockCheck.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.cboListStockCheck.Name = "cboListStockCheck"
        Me.cboListStockCheck.Size = New System.Drawing.Size(344, 34)
        Me.cboListStockCheck.TabIndex = 15
        '
        'cboListTreasuryAccounts
        '
        Me.cboListTreasuryAccounts.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboListTreasuryAccounts.Location = New System.Drawing.Point(245, 142)
        Me.cboListTreasuryAccounts.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.cboListTreasuryAccounts.Name = "cboListTreasuryAccounts"
        Me.cboListTreasuryAccounts.Size = New System.Drawing.Size(519, 34)
        Me.cboListTreasuryAccounts.TabIndex = 2
        '
        'lblAccountNumber
        '
        Me.lblAccountNumber.AutoSize = true
        Me.lblAccountNumber.Location = New System.Drawing.Point(18, 148)
        Me.lblAccountNumber.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.lblAccountNumber.Name = "lblAccountNumber"
        Me.lblAccountNumber.Size = New System.Drawing.Size(202, 26)
        Me.lblAccountNumber.TabIndex = 10
        Me.lblAccountNumber.Text = "Número de Cuenta:"
        '
        'txtObservation
        '
        Me.txtObservation.Location = New System.Drawing.Point(240, 301)
        Me.txtObservation.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.txtObservation.Name = "txtObservation"
        Me.txtObservation.Size = New System.Drawing.Size(1024, 32)
        Me.txtObservation.TabIndex = 4
        '
        'lblObservation
        '
        Me.lblObservation.AutoSize = true
        Me.lblObservation.Location = New System.Drawing.Point(18, 307)
        Me.lblObservation.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.lblObservation.Name = "lblObservation"
        Me.lblObservation.Size = New System.Drawing.Size(140, 26)
        Me.lblObservation.TabIndex = 8
        Me.lblObservation.Text = "Observación:"
        '
        'txtBeneficiary
        '
        Me.txtBeneficiary.Enabled = false
        Me.txtBeneficiary.Location = New System.Drawing.Point(240, 249)
        Me.txtBeneficiary.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.txtBeneficiary.Name = "txtBeneficiary"
        Me.txtBeneficiary.Size = New System.Drawing.Size(1024, 32)
        Me.txtBeneficiary.TabIndex = 3
        '
        'lblBeneficiary
        '
        Me.lblBeneficiary.AutoSize = true
        Me.lblBeneficiary.Location = New System.Drawing.Point(18, 255)
        Me.lblBeneficiary.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.lblBeneficiary.Name = "lblBeneficiary"
        Me.lblBeneficiary.Size = New System.Drawing.Size(132, 26)
        Me.lblBeneficiary.TabIndex = 0
        Me.lblBeneficiary.Text = "Beneficiario:"
        '
        'lblValue
        '
        Me.lblValue.AutoSize = true
        Me.lblValue.Location = New System.Drawing.Point(808, 806)
        Me.lblValue.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.lblValue.Name = "lblValue"
        Me.lblValue.Size = New System.Drawing.Size(122, 26)
        Me.lblValue.TabIndex = 4
        Me.lblValue.Text = "Valor Total:"
        '
        'btnRemove
        '
        Me.btnRemove.Location = New System.Drawing.Point(8, 795)
        Me.btnRemove.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.btnRemove.Name = "btnRemove"
        Me.btnRemove.Size = New System.Drawing.Size(408, 46)
        Me.btnRemove.TabIndex = 12
        Me.btnRemove.Text = "Agregar o Quitar Conceptos"
        '
        'frmOutcome
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(13!, 26!)
        Me.ClientSize = New System.Drawing.Size(1337, 1019)
        Me.Controls.Add(Me.tabListDetail)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
        Me.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.Name = "frmOutcome"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.Manual
        Me.Text = "Egresos de Tesorería"
        Me.Controls.SetChildIndex(Me.tabListDetail, 0)
        Me.tabListDetail.ResumeLayout(false)
        Me.tabList.ResumeLayout(false)
        Me.Panel2.ResumeLayout(false)
        Me.Panel1.ResumeLayout(false)
        CType(Me.grdList,System.ComponentModel.ISupportInitialize).EndInit
        Me.tabDetail.ResumeLayout(false)
        Me.GroupBox1.ResumeLayout(false)
        Me.GroupBox1.PerformLayout
        CType(Me.dgrConcepts,System.ComponentModel.ISupportInitialize).EndInit
        Me.grbOutCome.ResumeLayout(false)
        Me.grbOutCome.PerformLayout
        Me.ResumeLayout(false)

End Sub

#End Region

#Region "Variable"
        Private mintRowCount As Integer
        Private mstrAccountNumber As String
        Private mintAccountDocument As Integer
        Private mintThirdPartyID As Integer
        Private mintID As Integer
        Private mstrAccountDocumentName As String
        Private mintDocumentNumber As Integer
        Private mintTransactionTypeID As Integer

        Private mdsDSRC As DataSet
        Private mdsSettlements As DataSet
        Private mdsConcepts As New DataSet

        '*******ARRAY CHEQUES SELECCIONADOS*******
        Dim mArrCheckNumber(1) As Object
        Private mintInitialCheck As Integer = 0
        Private mintFinalCheck As Integer = 0

        ''''****************
        Private mdecValue As Integer

        Const AnularOutCome = 257
        Private blnDelOutCome As Boolean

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

        Private Sub frmTransactions_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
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

            Dim oItem As Object

            For Each oItem In gcolPermission

                If oItem.code = AnularOutCome Then    'anulacion
                    blnDelOutCome = True
                End If

            Next
        End Sub

        Private Sub ResetForm()
            txtTotalAmount.Text = "0.0"
            Me.txtBeneficiary.Text = ""
            Me.txtFirstName.Text = ""
            Me.txtIdentification.Text = ""
            Me.txtObservation.Text = ""
            Me.txtTotalAmount.Text = ""
        End Sub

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
                    Call CancelItem()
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

        Private Sub NewItem()
            Me.lblOutComeNumber.Text = ""
            Me.lblOutComeNumber.Visible = False
            Me.lblOutComeNumber.Enabled = False
            Me.txtOutComeNumber.Visible = False
            Me.txtOutComeNumber.Enabled = False
            Me.lblBalance.Text = "Saldo:"
            Me.optChash.Checked = True
            Me.txtIdentification.Enabled = False
            Me.txtFirstName.Enabled = False
            Me.cboListStockCheck.Enabled = False
            Me.txtBeneficiary.Enabled = True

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
            Call SearchCustomer()
            ListIssuedChecks(mintThirdPartyID)
        End Sub

        Private Sub CancelItem()

            Dim cCheckID As Integer
            Dim cCheckNumber As Integer

            cCheckID = Me.cboListStockCheck.SelectedValue
            cCheckNumber = CType(Me.cboListStockCheck.Text, Integer)

        End Sub

        Private Sub SaveItem()
            If mintDocumentNumber > 0 Then
                SaveEditedItem()
            Else
                SaveNewItem()
            End If
        End Sub

        Private Sub SaveEditedItem()

        End Sub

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
                Dim objWithdrawals As New Treasury.TreasuryWithdrawal

                Try
                    If mValidate() = True Then
                        With objWithdrawals
                            .UdlFileName = gstrBackOfficeUDLName
                            .ID = mintID
                            .TravelAgencyBranchID = gintTravelAgencyBranchID
                            .AccountNumber = ReturnAccountNumber(Me.cboListTreasuryAccounts.Text)
                            .BankID = ReturnBankID(Me.cboListTreasuryAccounts.SelectedValue)
                            .Beneficiary = Me.txtBeneficiary.Text
                            .Observation = Me.txtObservation.Text

                            If Me.cboListStockCheck.Enabled = True Then
                                .CheckID = Me.cboListStockCheck.SelectedValue
                                .CheckNumber = CType(Me.cboListStockCheck.Text, Integer)
                            Else
                                .CheckID = 0
                                .CheckNumber = 0
                            End If

                            .ThirdPartyID = mintThirdPartyID
                            .AccountingDocumentID = 5
                            .Value = CType(Me.txtTotalAmount.Text, Decimal)
                            .TreasuryTransactionTypeID = 1 '**Egreso Cheque
                            .ConceptDataset = mdsConcepts  'Datasets

                            If Me.optCheck.Checked = True Then
                                If objWithdrawals.VerifyIfCheckInStock() > 0 Then
                                    If objWithdrawals.VerifyIfTreasuryBalance <= CType(Me.txtTotalAmount.Text, Decimal) Then
                                        .SaveChecks(gstrUsuario)
                                        mintDocumentNumber = .DocumentNumber
                                        If MsgBox("¡El egreso número:" & " " & mintDocumentNumber.ToString & " " & "ha sido Guardado!, ¿desea imprimirlo?", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
                                            OpenPrintOutcome(.Value)
                                        End If
                                        Endtransaction()
                                    Else
                                        .SaveChecks(gstrUsuario)
                                        mintDocumentNumber = .DocumentNumber
                                        If MsgBox("¡El egreso número:" & " " & mintDocumentNumber.ToString & " " & "ha sido Guardado!, ¿desea imprimirlo?", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
                                            OpenPrintOutcome(.Value)
                                        End If
                                        Endtransaction()
                                    End If

                                Else
                                    MsgBox("!Ese stock no contiene más cheques¡")
                                    Exit Sub
                                End If
                            End If

                            If Me.optChash.Checked = True Then
                                If VerifyBankAccountType(objWithdrawals.AccountNumber, objWithdrawals.BankID) <> 2 Then
                                    If objWithdrawals.VerifyIfTreasuryBalance <= CType(Me.txtTotalAmount.Text, Decimal) Then
                                        MsgBox("¡En este tipo de Cuenta no se puede hacer sobre giros!")
                                        Exit Sub
                                    Else
                                        .SaveChecks(gstrUsuario)
                                        mintDocumentNumber = .DocumentNumber
                                        If MsgBox("¡El egreso número:" & " " & mintDocumentNumber.ToString & " " & "ha sido Guardado!, ¿desea imprimirlo?", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
                                            OpenPrintOutcome(.Value)
                                        End If
                                        Endtransaction()
                                    End If
                                Else
                                    .SaveChecks(gstrUsuario)
                                    mintDocumentNumber = .DocumentNumber
                                    If MsgBox("¡El egreso número:" & " " & mintDocumentNumber.ToString & " " & "ha sido Guardado!, ¿desea imprimirlo?", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
                                        OpenPrintOutcome(.Value)
                                    End If
                                    Endtransaction()
                                End If
                            End If
                        End With
                    End If
                    objWithdrawals = Nothing
                Catch ex As Exception
                    MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            Else
            End If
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

        Private Sub OpenPrintOutcome(ByVal decValue As Decimal)
            Dim objForm As New frmPrintOutcome
            objForm.DocumentNumber = mintDocumentNumber
            objForm.Value = decValue
            objForm.AccountNumber = ReturnAccountNumber(Me.cboListTreasuryAccounts.Text)
            objForm.BankID = ReturnBankID(Me.cboListTreasuryAccounts.SelectedValue)

            If Me.optCheck.Checked = True Then
                objForm.ReportType = 1
            Else
                objForm.ReportType = 2
            End If
            objForm.StartPosition = FormStartPosition.CenterScreen
            objForm.ShowDialog()
            objForm = Nothing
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
            If Not IsNothing(mdsConcepts) Then
                mintRowCount = mdsConcepts.Tables(0).Rows.Count - 1
                Me.dgrConcepts.DataSource = mdsConcepts.Tables(0)
                Me.dgrConcepts.Refresh()
                Me.dgrConcepts.TableStyles(0).MappingName = mdsConcepts.Tables(0).TableName
                Me.dgrConcepts.TableStyles(0).GridColumnStyles(0).MappingName = "ConceptID"
                Me.dgrConcepts.TableStyles(0).GridColumnStyles(1).MappingName = "Description"
                Me.dgrConcepts.TableStyles(0).GridColumnStyles(2).MappingName = "Amount"
            End If
        End Sub

        Private Sub TotalAmount()
            Dim intIndex As Integer
            Dim decTotalAmount As Decimal

            decTotalAmount = 0.0

            For intIndex = 0 To mdsConcepts.Tables(0).Rows.Count - 1
                decTotalAmount = decTotalAmount + mdsConcepts.Tables(0).Rows(intIndex).Item("Amount")
            Next

            Me.txtTotalAmount.Text = decTotalAmount.ToString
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
            SearchCustomer()
        End Sub

        Private Sub SearchCustomer()
            Dim objSearch As New frmCustomerSearch
            Try
                objSearch.ThirdPartyTypeID = 0
                objSearch.SearchName = "Buscar un Tercero"
                objSearch.ShowDialog()

                If objSearch.OK = True Then
                    mintThirdPartyID = objSearch.ThridParty.ID
                    Me.txtFirstName.Text = objSearch.ThridParty.FirstName
                    Me.txtBeneficiary.Text = Me.txtFirstName.Text
                    Me.txtIdentification.Text = objSearch.ThridParty.DocumentNumber

                Else
                    Me.txtFirstName.Text = ""
                    Me.txtIdentification.Text = ""
                    mintThirdPartyID = 0
                    Exit Sub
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

            If mintThirdPartyID = 0 Then
                MsgBox("¡Debe seleccionar un tercero!")
                mValidate = False
                Exit Function
            End If

            If Len(Me.txtTotalAmount.Text) = 0 Then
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
                MsgBox("¡Debe seleccionar un cliente!")
            End If
        End Function

        Private Function Styles(ByVal dsDataset As DataSet)
            Me.grdList.DataSource = dsDataset.Tables(0)
            Me.grdList.Refresh()
            mintRowCount = dsDataset.Tables(0).Rows.Count - 1
            Me.grdList.TableStyles(1).MappingName = dsDataset.Tables(0).TableName
            Me.grdList.TableStyles(1).GridColumnStyles(0).MappingName = "IssueDate"
            Me.grdList.TableStyles(1).GridColumnStyles(1).MappingName = "DocumentNumber"
            Me.grdList.TableStyles(1).GridColumnStyles(2).MappingName = "Banco"
            Me.grdList.TableStyles(1).GridColumnStyles(3).MappingName = "AccountNumber"
            Me.grdList.TableStyles(1).GridColumnStyles(4).MappingName = "Amount"
            Me.grdList.TableStyles(1).GridColumnStyles(5).MappingName = "State"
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
            Catch ex As Exception
            End Try
            Me.txtSaldo.Text = Format(VerifyAccountBalance(ReturnBankID(Me.cboListTreasuryAccounts.SelectedValue), ReturnAccountNumber(Me.cboListTreasuryAccounts.Text)), "###,###,###.00")
        End Sub

        Private Sub btnRemove_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnRemove.Click
            Call TreasuryConcepts()
            Call FillConceptsGrid()
            Call TotalAmount()
        End Sub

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
                Dim objTreasuryConcepts As New frmTreasuryConcepts
                objTreasuryConcepts.AccountingDocumentID = 5
                objTreasuryConcepts.Concepts = mdsConcepts
                objTreasuryConcepts.ShowDialog()
                mdsConcepts = objTreasuryConcepts.Concepts
                objTreasuryConcepts = Nothing
            Else
                MsgBox("¡Debe seleccionar un cliente!")
            End If
        End Sub

        Private Sub frmTransactions_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
            Call gTlbRestoreToolBarState(Me.Name)
        End Sub

        Private Sub frmTransactions_Deactivate(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Deactivate
            Call gTlbActivateNavigation()
            Call gTlbActivatedEdition()
        End Sub

        Private Sub btnAnullate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAnullate.Click
            If blnDelOutCome = False Then
                MessageBox.Show("No está autorizado para realizar esta operación", "Finance", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Exit Sub
            Else
                Devolution()
            End If
        End Sub

        Private Sub Devolution()
            Try
                If VerifyDocumentState(CType(grdList.Item(grdList.CurrentCell.RowNumber, 1), Integer)) = 2 Then
                    MsgBox("¡El recibo ya se encuentra anulado!")
                    Exit Sub
                Else
                    Dim objFrame As New frmAnularOutCome
                    objFrame.DocumentNumber = CType(grdList.Item(grdList.CurrentCell.RowNumber, 1), Integer)
                    objFrame.ShowDialog()
                End If
            Catch ex As Exception
                MsgBox("!Error al cargar los dados del egreso¡")
            End Try
        End Sub

        Private Function VerifyDocumentState(ByVal intDocumentNumber) As Integer
            Dim objObject As New Treasury.TreasuryWithdrawal
            Dim dsDataSet As DataSet

            Try
                objObject.UdlFileName = gstrBackOfficeUDLName
                objObject.AccountingDocumentID = 5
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

                    Me.lblOutComeNumber.Visible = True
                    Me.lblOutComeNumber.Enabled = True
                    Me.txtOutComeNumber.Visible = True
                    Me.txtOutComeNumber.Enabled = False
                    Me.txtOutComeNumber.Text = intOutCome.ToString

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
    End Class
End Namespace


