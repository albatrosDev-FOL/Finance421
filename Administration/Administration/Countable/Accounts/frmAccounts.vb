Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports Reports
Imports Integra_Report.Integra_report
Namespace Administration
    Public Class frmAccounts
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
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents grdList As System.Windows.Forms.DataGrid
        Friend WithEvents DataGridTextBoxColumn8 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn5 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents tabAccounts As System.Windows.Forms.TabControl
        Friend WithEvents tabDetailAccount As System.Windows.Forms.TabPage
        Friend WithEvents tabListAccounts As System.Windows.Forms.TabPage
        Friend WithEvents DataGridBoolColumn1 As System.Windows.Forms.DataGridBoolColumn
        Friend WithEvents DataGridBoolColumn2 As System.Windows.Forms.DataGridBoolColumn
        Friend WithEvents DataGridBoolColumn3 As System.Windows.Forms.DataGridBoolColumn
        Friend WithEvents GroupBox7 As System.Windows.Forms.GroupBox
        Friend WithEvents Label6 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label10 As IntegraMenuUserC.uscLabel
        Friend WithEvents CboListSubGroups As System.Windows.Forms.ComboBox
        Friend WithEvents cboListGroups As System.Windows.Forms.ComboBox
        Friend WithEvents CboListCharacteristics As System.Windows.Forms.ComboBox
        Friend WithEvents GrpAccountsInflation As System.Windows.Forms.GroupBox
        Friend WithEvents txtCreditAccount As System.Windows.Forms.TextBox
        Friend WithEvents txtDebitAccount As System.Windows.Forms.TextBox
        Friend WithEvents cmdCreditAccount As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdDebitAccount As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents Label8 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label7 As IntegraMenuUserC.uscLabel
        Friend WithEvents GrpInflationAdjustment As System.Windows.Forms.GroupBox
        Friend WithEvents optInflationAdjustmentNo As System.Windows.Forms.RadioButton
        Friend WithEvents optInflationAdjustmentSi As System.Windows.Forms.RadioButton
        Friend WithEvents cboListAlternatingCodes As System.Windows.Forms.ComboBox
        Friend WithEvents GrpCostCenter As System.Windows.Forms.GroupBox
        Friend WithEvents optCostCenterNo As System.Windows.Forms.RadioButton
        Friend WithEvents optCostCenterSi As System.Windows.Forms.RadioButton
        Friend WithEvents GrpThirdParty As System.Windows.Forms.GroupBox
        Friend WithEvents optThirdPartyNo As System.Windows.Forms.RadioButton
        Friend WithEvents optThirdPartySi As System.Windows.Forms.RadioButton
        Friend WithEvents GrpAfectable As System.Windows.Forms.GroupBox
        Friend WithEvents optAfectableNo As System.Windows.Forms.RadioButton
        Friend WithEvents optAfectableSi As System.Windows.Forms.RadioButton
        Friend WithEvents optCredit As System.Windows.Forms.RadioButton
        Friend WithEvents optDebit As System.Windows.Forms.RadioButton
        Friend WithEvents Label5 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label4 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label3 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label2 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label1 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtAuxiliarAccount As System.Windows.Forms.TextBox
        Friend WithEvents txtSubAccount As System.Windows.Forms.TextBox
        Friend WithEvents txtAccountGreater As System.Windows.Forms.TextBox
        Friend WithEvents txtAccountGroup As System.Windows.Forms.TextBox
        Friend WithEvents txtName As System.Windows.Forms.TextBox
        Friend WithEvents txtAccountClass As System.Windows.Forms.TextBox
        Friend WithEvents lblAddress As IntegraMenuUserC.uscLabel
        Friend WithEvents lblName As IntegraMenuUserC.uscLabel
        Friend WithEvents GrpCountableReports As System.Windows.Forms.GroupBox
        Friend WithEvents GrpAccountCharacteristics As System.Windows.Forms.GroupBox
        Friend WithEvents GrpAlternatingCodes As System.Windows.Forms.GroupBox
        Friend WithEvents GrpNature As System.Windows.Forms.GroupBox
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridBoolColumn5 As System.Windows.Forms.DataGridBoolColumn
        Friend WithEvents btImprimir As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents chkInactive As System.Windows.Forms.CheckBox
        Friend WithEvents DataGridBoolColumn4 As System.Windows.Forms.DataGridBoolColumn
        Friend WithEvents CachedrptUniviajes1 As BackOffice.CachedrptUniviajes
        Friend WithEvents ChkAccountGastos As System.Windows.Forms.CheckBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmAccounts))
        Me.tabAccounts = New System.Windows.Forms.TabControl()
        Me.tabListAccounts = New System.Windows.Forms.TabPage()
        Me.grdList = New System.Windows.Forms.DataGrid()
        Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
        Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn8 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn5 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridBoolColumn1 = New System.Windows.Forms.DataGridBoolColumn()
        Me.DataGridBoolColumn2 = New System.Windows.Forms.DataGridBoolColumn()
        Me.DataGridBoolColumn3 = New System.Windows.Forms.DataGridBoolColumn()
        Me.DataGridBoolColumn5 = New System.Windows.Forms.DataGridBoolColumn()
        Me.DataGridBoolColumn4 = New System.Windows.Forms.DataGridBoolColumn()
        Me.tabDetailAccount = New System.Windows.Forms.TabPage()
        Me.GroupBox7 = New System.Windows.Forms.GroupBox()
        Me.ChkAccountGastos = New System.Windows.Forms.CheckBox()
        Me.GrpCountableReports = New System.Windows.Forms.GroupBox()
        Me.Label6 = New IntegraMenuUserC.uscLabel()
        Me.Label10 = New IntegraMenuUserC.uscLabel()
        Me.CboListSubGroups = New System.Windows.Forms.ComboBox()
        Me.cboListGroups = New System.Windows.Forms.ComboBox()
        Me.GrpAccountCharacteristics = New System.Windows.Forms.GroupBox()
        Me.CboListCharacteristics = New System.Windows.Forms.ComboBox()
        Me.GrpAccountsInflation = New System.Windows.Forms.GroupBox()
        Me.txtCreditAccount = New System.Windows.Forms.TextBox()
        Me.txtDebitAccount = New System.Windows.Forms.TextBox()
        Me.cmdCreditAccount = New IntegraMenuUserC.uscIntegraBoton()
        Me.cmdDebitAccount = New IntegraMenuUserC.uscIntegraBoton()
        Me.Label8 = New IntegraMenuUserC.uscLabel()
        Me.Label7 = New IntegraMenuUserC.uscLabel()
        Me.GrpInflationAdjustment = New System.Windows.Forms.GroupBox()
        Me.optInflationAdjustmentNo = New System.Windows.Forms.RadioButton()
        Me.optInflationAdjustmentSi = New System.Windows.Forms.RadioButton()
        Me.GrpAlternatingCodes = New System.Windows.Forms.GroupBox()
        Me.cboListAlternatingCodes = New System.Windows.Forms.ComboBox()
        Me.GrpCostCenter = New System.Windows.Forms.GroupBox()
        Me.optCostCenterNo = New System.Windows.Forms.RadioButton()
        Me.optCostCenterSi = New System.Windows.Forms.RadioButton()
        Me.GrpThirdParty = New System.Windows.Forms.GroupBox()
        Me.optThirdPartyNo = New System.Windows.Forms.RadioButton()
        Me.optThirdPartySi = New System.Windows.Forms.RadioButton()
        Me.GrpAfectable = New System.Windows.Forms.GroupBox()
        Me.optAfectableNo = New System.Windows.Forms.RadioButton()
        Me.optAfectableSi = New System.Windows.Forms.RadioButton()
        Me.GrpNature = New System.Windows.Forms.GroupBox()
        Me.chkInactive = New System.Windows.Forms.CheckBox()
        Me.optCredit = New System.Windows.Forms.RadioButton()
        Me.optDebit = New System.Windows.Forms.RadioButton()
        Me.Label5 = New IntegraMenuUserC.uscLabel()
        Me.Label4 = New IntegraMenuUserC.uscLabel()
        Me.Label3 = New IntegraMenuUserC.uscLabel()
        Me.Label2 = New IntegraMenuUserC.uscLabel()
        Me.Label1 = New IntegraMenuUserC.uscLabel()
        Me.txtAuxiliarAccount = New System.Windows.Forms.TextBox()
        Me.txtSubAccount = New System.Windows.Forms.TextBox()
        Me.txtAccountGreater = New System.Windows.Forms.TextBox()
        Me.txtAccountGroup = New System.Windows.Forms.TextBox()
        Me.txtName = New System.Windows.Forms.TextBox()
        Me.txtAccountClass = New System.Windows.Forms.TextBox()
        Me.lblAddress = New IntegraMenuUserC.uscLabel()
        Me.lblName = New IntegraMenuUserC.uscLabel()
        Me.btImprimir = New IntegraMenuUserC.uscIntegraBoton()
        Me.CachedrptUniviajes1 = New BackOffice.CachedrptUniviajes()
        Me.tabAccounts.SuspendLayout
        Me.tabListAccounts.SuspendLayout
        CType(Me.grdList,System.ComponentModel.ISupportInitialize).BeginInit
        Me.tabDetailAccount.SuspendLayout
        Me.GroupBox7.SuspendLayout
        Me.GrpCountableReports.SuspendLayout
        Me.GrpAccountCharacteristics.SuspendLayout
        Me.GrpAccountsInflation.SuspendLayout
        Me.GrpInflationAdjustment.SuspendLayout
        Me.GrpAlternatingCodes.SuspendLayout
        Me.GrpCostCenter.SuspendLayout
        Me.GrpThirdParty.SuspendLayout
        Me.GrpAfectable.SuspendLayout
        Me.GrpNature.SuspendLayout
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
        'tabAccounts
        '
        Me.tabAccounts.Controls.Add(Me.tabListAccounts)
        Me.tabAccounts.Controls.Add(Me.tabDetailAccount)
        Me.tabAccounts.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tabAccounts.Location = New System.Drawing.Point(0, 59)
            Me.tabAccounts.Name = "tabAccounts"
            Me.tabAccounts.SelectedIndex = 0
            Me.tabAccounts.Size = New System.Drawing.Size(4097, 1933)
            Me.tabAccounts.TabIndex = 0
            '
            'tabListAccounts
            '
            Me.tabListAccounts.Controls.Add(Me.grdList)
            Me.tabListAccounts.Location = New System.Drawing.Point(4, 22)
            Me.tabListAccounts.Name = "tabListAccounts"
            Me.tabListAccounts.Size = New System.Drawing.Size(4089, 1907)
            Me.tabListAccounts.TabIndex = 0
            Me.tabListAccounts.Text = "Lista"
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
            Me.grdList.ReadOnly = True
            Me.grdList.Size = New System.Drawing.Size(4083, 1901)
            Me.grdList.TabIndex = 0
            Me.grdList.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
            '
            'DataGridTableStyle1
            '
            Me.DataGridTableStyle1.DataGrid = Me.grdList
            Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn8, Me.DataGridTextBoxColumn5, Me.DataGridTextBoxColumn2, Me.DataGridBoolColumn1, Me.DataGridBoolColumn2, Me.DataGridBoolColumn3, Me.DataGridBoolColumn5, Me.DataGridBoolColumn4})
            Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.DataGridTableStyle1.ReadOnly = True
            '
            'DataGridTextBoxColumn1
            '
            Me.DataGridTextBoxColumn1.Format = ""
            Me.DataGridTextBoxColumn1.FormatInfo = Nothing
            Me.DataGridTextBoxColumn1.HeaderText = "ID"
            Me.DataGridTextBoxColumn1.Width = 0
            '
            'DataGridTextBoxColumn8
            '
            Me.DataGridTextBoxColumn8.Format = ""
            Me.DataGridTextBoxColumn8.FormatInfo = Nothing
            Me.DataGridTextBoxColumn8.HeaderText = "Código"
            Me.DataGridTextBoxColumn8.Width = 75
            '
            'DataGridTextBoxColumn5
            '
            Me.DataGridTextBoxColumn5.Format = ""
            Me.DataGridTextBoxColumn5.FormatInfo = Nothing
            Me.DataGridTextBoxColumn5.HeaderText = "Nombre"
            Me.DataGridTextBoxColumn5.Width = 200
            '
            'DataGridTextBoxColumn2
            '
            Me.DataGridTextBoxColumn2.Format = ""
            Me.DataGridTextBoxColumn2.FormatInfo = Nothing
            Me.DataGridTextBoxColumn2.HeaderText = "Característica"
            Me.DataGridTextBoxColumn2.ReadOnly = True
            Me.DataGridTextBoxColumn2.Width = 120
            '
            'DataGridBoolColumn1
            '
            Me.DataGridBoolColumn1.HeaderText = "Afectable"
            Me.DataGridBoolColumn1.Width = 75
            '
            'DataGridBoolColumn2
            '
            Me.DataGridBoolColumn2.HeaderText = "Tercero"
            Me.DataGridBoolColumn2.Width = 65
            '
            'DataGridBoolColumn3
            '
            Me.DataGridBoolColumn3.HeaderText = "Centro de Costo"
            Me.DataGridBoolColumn3.Width = 125
            '
            'DataGridBoolColumn5
            '
            Me.DataGridBoolColumn5.HeaderText = "Ajuste"
            Me.DataGridBoolColumn5.Width = 75
            '
            'DataGridBoolColumn4
            '
            Me.DataGridBoolColumn4.HeaderText = "Inactiva"
            Me.DataGridBoolColumn4.Width = 75
            '
            'tabDetailAccount
            '
            Me.tabDetailAccount.Controls.Add(Me.GroupBox7)
            Me.tabDetailAccount.Location = New System.Drawing.Point(4, 22)
            Me.tabDetailAccount.Name = "tabDetailAccount"
            Me.tabDetailAccount.Size = New System.Drawing.Size(4089, 1907)
            Me.tabDetailAccount.TabIndex = 1
            Me.tabDetailAccount.Text = "Detalle"
            '
            'GroupBox7
            '
            Me.GroupBox7.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.GroupBox7.Controls.Add(Me.ChkAccountGastos)
            Me.GroupBox7.Controls.Add(Me.GrpCountableReports)
            Me.GroupBox7.Controls.Add(Me.GrpAccountCharacteristics)
            Me.GroupBox7.Controls.Add(Me.GrpAccountsInflation)
            Me.GroupBox7.Controls.Add(Me.GrpInflationAdjustment)
            Me.GroupBox7.Controls.Add(Me.GrpAlternatingCodes)
            Me.GroupBox7.Controls.Add(Me.GrpCostCenter)
            Me.GroupBox7.Controls.Add(Me.GrpThirdParty)
            Me.GroupBox7.Controls.Add(Me.GrpAfectable)
            Me.GroupBox7.Controls.Add(Me.GrpNature)
            Me.GroupBox7.Controls.Add(Me.Label5)
            Me.GroupBox7.Controls.Add(Me.Label4)
            Me.GroupBox7.Controls.Add(Me.Label3)
            Me.GroupBox7.Controls.Add(Me.Label2)
            Me.GroupBox7.Controls.Add(Me.Label1)
            Me.GroupBox7.Controls.Add(Me.txtAuxiliarAccount)
            Me.GroupBox7.Controls.Add(Me.txtSubAccount)
            Me.GroupBox7.Controls.Add(Me.txtAccountGreater)
            Me.GroupBox7.Controls.Add(Me.txtAccountGroup)
            Me.GroupBox7.Controls.Add(Me.txtName)
            Me.GroupBox7.Controls.Add(Me.txtAccountClass)
            Me.GroupBox7.Controls.Add(Me.lblAddress)
            Me.GroupBox7.Controls.Add(Me.lblName)
            Me.GroupBox7.Location = New System.Drawing.Point(4, 4)
            Me.GroupBox7.Name = "GroupBox7"
            Me.GroupBox7.Size = New System.Drawing.Size(3155, 1395)
            Me.GroupBox7.TabIndex = 0
            Me.GroupBox7.TabStop = False
            '
            'ChkAccountGastos
            '
            Me.ChkAccountGastos.Location = New System.Drawing.Point(16, 87)
            Me.ChkAccountGastos.Name = "ChkAccountGastos"
            Me.ChkAccountGastos.Size = New System.Drawing.Size(120, 22)
            Me.ChkAccountGastos.TabIndex = 87
            Me.ChkAccountGastos.Text = "Cuenta de Costos"
            '
            'GrpCountableReports
            '
            Me.GrpCountableReports.Controls.Add(Me.Label6)
            Me.GrpCountableReports.Controls.Add(Me.Label10)
            Me.GrpCountableReports.Controls.Add(Me.CboListSubGroups)
            Me.GrpCountableReports.Controls.Add(Me.cboListGroups)
            Me.GrpCountableReports.Location = New System.Drawing.Point(16, 300)
            Me.GrpCountableReports.Name = "GrpCountableReports"
            Me.GrpCountableReports.Size = New System.Drawing.Size(536, 52)
            Me.GrpCountableReports.TabIndex = 86
            Me.GrpCountableReports.TabStop = False
            Me.GrpCountableReports.Text = "Información Reportes Contables"
            Me.GrpCountableReports.Visible = False
            '
            'Label6
            '
            Me.Label6.Anchor = System.Windows.Forms.AnchorStyles.Bottom
            Me.Label6.AutoSize = True
            Me.Label6.ImeMode = System.Windows.Forms.ImeMode.NoControl
            Me.Label6.Location = New System.Drawing.Point(4, 22)
            Me.Label6.Name = "Label6"
            Me.Label6.Size = New System.Drawing.Size(47, 13)
            Me.Label6.TabIndex = 71
            Me.Label6.Text = "Grupos :"
            '
            'Label10
            '
            Me.Label10.Anchor = System.Windows.Forms.AnchorStyles.Bottom
            Me.Label10.AutoSize = True
            Me.Label10.ImeMode = System.Windows.Forms.ImeMode.NoControl
            Me.Label10.Location = New System.Drawing.Point(273, 25)
            Me.Label10.Name = "Label10"
            Me.Label10.Size = New System.Drawing.Size(66, 13)
            Me.Label10.TabIndex = 69
            Me.Label10.Text = "SubGrupos :"
            '
            'CboListSubGroups
            '
            Me.CboListSubGroups.Anchor = System.Windows.Forms.AnchorStyles.Bottom
            Me.CboListSubGroups.ItemHeight = 13
            Me.CboListSubGroups.Location = New System.Drawing.Point(345, 22)
            Me.CboListSubGroups.Name = "CboListSubGroups"
            Me.CboListSubGroups.Size = New System.Drawing.Size(168, 21)
            Me.CboListSubGroups.TabIndex = 24
            '
            'cboListGroups
            '
            Me.cboListGroups.Anchor = System.Windows.Forms.AnchorStyles.Bottom
            Me.cboListGroups.ItemHeight = 13
            Me.cboListGroups.Location = New System.Drawing.Point(76, 22)
            Me.cboListGroups.Name = "cboListGroups"
            Me.cboListGroups.Size = New System.Drawing.Size(168, 21)
            Me.cboListGroups.TabIndex = 23
            '
            'GrpAccountCharacteristics
            '
            Me.GrpAccountCharacteristics.Controls.Add(Me.CboListCharacteristics)
            Me.GrpAccountCharacteristics.Location = New System.Drawing.Point(296, 112)
            Me.GrpAccountCharacteristics.Name = "GrpAccountCharacteristics"
            Me.GrpAccountCharacteristics.Size = New System.Drawing.Size(256, 45)
            Me.GrpAccountCharacteristics.TabIndex = 85
            Me.GrpAccountCharacteristics.TabStop = False
            Me.GrpAccountCharacteristics.Text = "Característica"
            Me.GrpAccountCharacteristics.Visible = False
            '
            'CboListCharacteristics
            '
            Me.CboListCharacteristics.ItemHeight = 13
            Me.CboListCharacteristics.Location = New System.Drawing.Point(8, 15)
            Me.CboListCharacteristics.Name = "CboListCharacteristics"
            Me.CboListCharacteristics.Size = New System.Drawing.Size(240, 21)
            Me.CboListCharacteristics.TabIndex = 16
            '
            'GrpAccountsInflation
            '
            Me.GrpAccountsInflation.Controls.Add(Me.txtCreditAccount)
            Me.GrpAccountsInflation.Controls.Add(Me.txtDebitAccount)
            Me.GrpAccountsInflation.Controls.Add(Me.cmdCreditAccount)
            Me.GrpAccountsInflation.Controls.Add(Me.cmdDebitAccount)
            Me.GrpAccountsInflation.Controls.Add(Me.Label8)
            Me.GrpAccountsInflation.Controls.Add(Me.Label7)
            Me.GrpAccountsInflation.Location = New System.Drawing.Point(296, 206)
            Me.GrpAccountsInflation.Name = "GrpAccountsInflation"
            Me.GrpAccountsInflation.Size = New System.Drawing.Size(256, 88)
            Me.GrpAccountsInflation.TabIndex = 84
            Me.GrpAccountsInflation.TabStop = False
            Me.GrpAccountsInflation.Text = "Contabilización del Ajuste"
            Me.GrpAccountsInflation.Visible = False
            '
            'txtCreditAccount
            '
            Me.txtCreditAccount.Enabled = False
            Me.txtCreditAccount.Location = New System.Drawing.Point(54, 59)
            Me.txtCreditAccount.MaxLength = 50
            Me.txtCreditAccount.Name = "txtCreditAccount"
            Me.txtCreditAccount.Size = New System.Drawing.Size(162, 20)
            Me.txtCreditAccount.TabIndex = 21
            '
            'txtDebitAccount
            '
            Me.txtDebitAccount.Enabled = False
            Me.txtDebitAccount.Location = New System.Drawing.Point(54, 30)
            Me.txtDebitAccount.MaxLength = 50
            Me.txtDebitAccount.Name = "txtDebitAccount"
            Me.txtDebitAccount.Size = New System.Drawing.Size(162, 20)
            Me.txtDebitAccount.TabIndex = 19
            '
            'cmdCreditAccount
            '
            Me.cmdCreditAccount.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.cmdCreditAccount.Location = New System.Drawing.Point(224, 59)
            Me.cmdCreditAccount.Name = "cmdCreditAccount"
            Me.cmdCreditAccount.Size = New System.Drawing.Size(24, 21)
            Me.cmdCreditAccount.TabIndex = 22
            Me.cmdCreditAccount.Text = "..."
            Me.cmdCreditAccount.UseVisualStyleBackColor = False
            '
            'cmdDebitAccount
            '
            Me.cmdDebitAccount.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.cmdDebitAccount.Location = New System.Drawing.Point(224, 30)
            Me.cmdDebitAccount.Name = "cmdDebitAccount"
            Me.cmdDebitAccount.Size = New System.Drawing.Size(24, 21)
            Me.cmdDebitAccount.TabIndex = 20
            Me.cmdDebitAccount.Text = "..."
            Me.cmdDebitAccount.UseVisualStyleBackColor = False
            '
            'Label8
            '
            Me.Label8.AutoSize = True
            Me.Label8.Location = New System.Drawing.Point(8, 59)
            Me.Label8.Name = "Label8"
            Me.Label8.Size = New System.Drawing.Size(43, 13)
            Me.Label8.TabIndex = 1
            Me.Label8.Text = "Crédito:"
            '
            'Label7
            '
            Me.Label7.AutoSize = True
            Me.Label7.Location = New System.Drawing.Point(8, 30)
            Me.Label7.Name = "Label7"
            Me.Label7.Size = New System.Drawing.Size(41, 13)
            Me.Label7.TabIndex = 0
            Me.Label7.Text = "Débito:"
            '
            'GrpInflationAdjustment
            '
            Me.GrpInflationAdjustment.Controls.Add(Me.optInflationAdjustmentNo)
            Me.GrpInflationAdjustment.Controls.Add(Me.optInflationAdjustmentSi)
            Me.GrpInflationAdjustment.Location = New System.Drawing.Point(296, 163)
            Me.GrpInflationAdjustment.Name = "GrpInflationAdjustment"
            Me.GrpInflationAdjustment.Size = New System.Drawing.Size(256, 37)
            Me.GrpInflationAdjustment.TabIndex = 83
            Me.GrpInflationAdjustment.TabStop = False
            Me.GrpInflationAdjustment.Text = "Ajuste por Inflación"
            Me.GrpInflationAdjustment.Visible = False
            '
            'optInflationAdjustmentNo
            '
            Me.optInflationAdjustmentNo.Checked = True
            Me.optInflationAdjustmentNo.Location = New System.Drawing.Point(208, 9)
            Me.optInflationAdjustmentNo.Name = "optInflationAdjustmentNo"
            Me.optInflationAdjustmentNo.Size = New System.Drawing.Size(40, 22)
            Me.optInflationAdjustmentNo.TabIndex = 18
            Me.optInflationAdjustmentNo.TabStop = True
            Me.optInflationAdjustmentNo.Text = "No"
            '
            'optInflationAdjustmentSi
            '
            Me.optInflationAdjustmentSi.Location = New System.Drawing.Point(159, 9)
            Me.optInflationAdjustmentSi.Name = "optInflationAdjustmentSi"
            Me.optInflationAdjustmentSi.Size = New System.Drawing.Size(43, 22)
            Me.optInflationAdjustmentSi.TabIndex = 17
            Me.optInflationAdjustmentSi.Text = "Si"
            '
            'GrpAlternatingCodes
            '
            Me.GrpAlternatingCodes.Controls.Add(Me.cboListAlternatingCodes)
            Me.GrpAlternatingCodes.Location = New System.Drawing.Point(16, 249)
            Me.GrpAlternatingCodes.Name = "GrpAlternatingCodes"
            Me.GrpAlternatingCodes.Size = New System.Drawing.Size(256, 45)
            Me.GrpAlternatingCodes.TabIndex = 82
            Me.GrpAlternatingCodes.TabStop = False
            Me.GrpAlternatingCodes.Text = "Código Alterno"
            Me.GrpAlternatingCodes.Visible = False
            '
            'cboListAlternatingCodes
            '
            Me.cboListAlternatingCodes.ItemHeight = 13
            Me.cboListAlternatingCodes.Location = New System.Drawing.Point(8, 13)
            Me.cboListAlternatingCodes.Name = "cboListAlternatingCodes"
            Me.cboListAlternatingCodes.Size = New System.Drawing.Size(240, 21)
            Me.cboListAlternatingCodes.TabIndex = 15
            '
            'GrpCostCenter
            '
            Me.GrpCostCenter.Controls.Add(Me.optCostCenterNo)
            Me.GrpCostCenter.Controls.Add(Me.optCostCenterSi)
            Me.GrpCostCenter.Location = New System.Drawing.Point(16, 206)
            Me.GrpCostCenter.Name = "GrpCostCenter"
            Me.GrpCostCenter.Size = New System.Drawing.Size(256, 37)
            Me.GrpCostCenter.TabIndex = 81
            Me.GrpCostCenter.TabStop = False
            Me.GrpCostCenter.Text = "Centros de Costo"
            Me.GrpCostCenter.Visible = False
            '
            'optCostCenterNo
            '
            Me.optCostCenterNo.Checked = True
            Me.optCostCenterNo.Location = New System.Drawing.Point(208, 7)
            Me.optCostCenterNo.Name = "optCostCenterNo"
            Me.optCostCenterNo.Size = New System.Drawing.Size(40, 22)
            Me.optCostCenterNo.TabIndex = 14
            Me.optCostCenterNo.TabStop = True
            Me.optCostCenterNo.Text = "No"
            '
            'optCostCenterSi
            '
            Me.optCostCenterSi.Location = New System.Drawing.Point(164, 7)
            Me.optCostCenterSi.Name = "optCostCenterSi"
            Me.optCostCenterSi.Size = New System.Drawing.Size(38, 22)
            Me.optCostCenterSi.TabIndex = 13
            Me.optCostCenterSi.Text = "Si"
            '
            'GrpThirdParty
            '
            Me.GrpThirdParty.Controls.Add(Me.optThirdPartyNo)
            Me.GrpThirdParty.Controls.Add(Me.optThirdPartySi)
            Me.GrpThirdParty.Location = New System.Drawing.Point(16, 163)
            Me.GrpThirdParty.Name = "GrpThirdParty"
            Me.GrpThirdParty.Size = New System.Drawing.Size(256, 37)
            Me.GrpThirdParty.TabIndex = 80
            Me.GrpThirdParty.TabStop = False
            Me.GrpThirdParty.Text = "Terceros"
            Me.GrpThirdParty.Visible = False
            '
            'optThirdPartyNo
            '
            Me.optThirdPartyNo.Checked = True
            Me.optThirdPartyNo.Location = New System.Drawing.Point(208, 7)
            Me.optThirdPartyNo.Name = "optThirdPartyNo"
            Me.optThirdPartyNo.Size = New System.Drawing.Size(40, 22)
            Me.optThirdPartyNo.TabIndex = 12
            Me.optThirdPartyNo.TabStop = True
            Me.optThirdPartyNo.Text = "No"
            '
            'optThirdPartySi
            '
            Me.optThirdPartySi.Location = New System.Drawing.Point(164, 7)
            Me.optThirdPartySi.Name = "optThirdPartySi"
            Me.optThirdPartySi.Size = New System.Drawing.Size(38, 22)
            Me.optThirdPartySi.TabIndex = 11
            Me.optThirdPartySi.Text = "Si"
            '
            'GrpAfectable
            '
            Me.GrpAfectable.Controls.Add(Me.optAfectableNo)
            Me.GrpAfectable.Controls.Add(Me.optAfectableSi)
            Me.GrpAfectable.Location = New System.Drawing.Point(16, 112)
            Me.GrpAfectable.Name = "GrpAfectable"
            Me.GrpAfectable.Size = New System.Drawing.Size(256, 45)
            Me.GrpAfectable.TabIndex = 79
            Me.GrpAfectable.TabStop = False
            Me.GrpAfectable.Text = "Afectable"
            Me.GrpAfectable.Visible = False
            '
            'optAfectableNo
            '
            Me.optAfectableNo.Checked = True
            Me.optAfectableNo.Cursor = System.Windows.Forms.Cursors.Default
            Me.optAfectableNo.Location = New System.Drawing.Point(208, 15)
            Me.optAfectableNo.Name = "optAfectableNo"
            Me.optAfectableNo.Size = New System.Drawing.Size(40, 22)
            Me.optAfectableNo.TabIndex = 10
            Me.optAfectableNo.TabStop = True
            Me.optAfectableNo.Text = "No"
            '
            'optAfectableSi
            '
            Me.optAfectableSi.Location = New System.Drawing.Point(164, 15)
            Me.optAfectableSi.Name = "optAfectableSi"
            Me.optAfectableSi.Size = New System.Drawing.Size(38, 22)
            Me.optAfectableSi.TabIndex = 9
            Me.optAfectableSi.Text = "Si"
            '
            'GrpNature
            '
            Me.GrpNature.Controls.Add(Me.chkInactive)
            Me.GrpNature.Controls.Add(Me.optCredit)
            Me.GrpNature.Controls.Add(Me.optDebit)
            Me.GrpNature.Location = New System.Drawing.Point(296, 8)
            Me.GrpNature.Name = "GrpNature"
            Me.GrpNature.Size = New System.Drawing.Size(256, 42)
            Me.GrpNature.TabIndex = 63
            Me.GrpNature.TabStop = False
            Me.GrpNature.Text = "Naturaleza"
            '
            'chkInactive
            '
            Me.chkInactive.AutoSize = True
            Me.chkInactive.Location = New System.Drawing.Point(168, 19)
            Me.chkInactive.Name = "chkInactive"
            Me.chkInactive.Size = New System.Drawing.Size(64, 17)
            Me.chkInactive.TabIndex = 8
            Me.chkInactive.Text = "Inactiva"
            Me.chkInactive.UseVisualStyleBackColor = True
            '
            'optCredit
            '
            Me.optCredit.Checked = True
            Me.optCredit.Location = New System.Drawing.Point(89, 14)
            Me.optCredit.Name = "optCredit"
            Me.optCredit.Size = New System.Drawing.Size(64, 22)
            Me.optCredit.TabIndex = 7
            Me.optCredit.TabStop = True
            Me.optCredit.Text = "Crédito"
            '
            'optDebit
            '
            Me.optDebit.Location = New System.Drawing.Point(11, 14)
            Me.optDebit.Name = "optDebit"
            Me.optDebit.Size = New System.Drawing.Size(72, 22)
            Me.optDebit.TabIndex = 6
            Me.optDebit.Text = "Débito"
            '
            'Label5
            '
            Me.Label5.AutoSize = True
            Me.Label5.ImeMode = System.Windows.Forms.ImeMode.NoControl
            Me.Label5.Location = New System.Drawing.Point(212, 11)
            Me.Label5.Name = "Label5"
            Me.Label5.Size = New System.Drawing.Size(29, 13)
            Me.Label5.TabIndex = 62
            Me.Label5.Text = "AUX"
            '
            'Label4
            '
            Me.Label4.AutoSize = True
            Me.Label4.ImeMode = System.Windows.Forms.ImeMode.NoControl
            Me.Label4.Location = New System.Drawing.Point(180, 11)
            Me.Label4.Name = "Label4"
            Me.Label4.Size = New System.Drawing.Size(21, 13)
            Me.Label4.TabIndex = 61
            Me.Label4.Text = "SC"
            '
            'Label3
            '
            Me.Label3.AutoSize = True
            Me.Label3.ImeMode = System.Windows.Forms.ImeMode.NoControl
            Me.Label3.Location = New System.Drawing.Point(148, 11)
            Me.Label3.Name = "Label3"
            Me.Label3.Size = New System.Drawing.Size(21, 13)
            Me.Label3.TabIndex = 60
            Me.Label3.Text = "CT"
            '
            'Label2
            '
            Me.Label2.AutoSize = True
            Me.Label2.ImeMode = System.Windows.Forms.ImeMode.NoControl
            Me.Label2.Location = New System.Drawing.Point(124, 11)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(15, 13)
            Me.Label2.TabIndex = 59
            Me.Label2.Text = "G"
            '
            'Label1
            '
            Me.Label1.AutoSize = True
            Me.Label1.ImeMode = System.Windows.Forms.ImeMode.NoControl
            Me.Label1.Location = New System.Drawing.Point(100, 11)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(14, 13)
            Me.Label1.TabIndex = 58
            Me.Label1.Text = "C"
            '
            'txtAuxiliarAccount
            '
            Me.txtAuxiliarAccount.Location = New System.Drawing.Point(208, 30)
            Me.txtAuxiliarAccount.MaxLength = 44
            Me.txtAuxiliarAccount.Name = "txtAuxiliarAccount"
            Me.txtAuxiliarAccount.Size = New System.Drawing.Size(56, 20)
            Me.txtAuxiliarAccount.TabIndex = 5
            '
            'txtSubAccount
            '
            Me.txtSubAccount.Location = New System.Drawing.Point(176, 30)
            Me.txtSubAccount.MaxLength = 2
            Me.txtSubAccount.Name = "txtSubAccount"
            Me.txtSubAccount.Size = New System.Drawing.Size(32, 20)
            Me.txtSubAccount.TabIndex = 4
            '
            'txtAccountGreater
            '
            Me.txtAccountGreater.Location = New System.Drawing.Point(144, 30)
            Me.txtAccountGreater.MaxLength = 2
            Me.txtAccountGreater.Name = "txtAccountGreater"
            Me.txtAccountGreater.Size = New System.Drawing.Size(32, 20)
            Me.txtAccountGreater.TabIndex = 3
            '
            'txtAccountGroup
            '
            Me.txtAccountGroup.Location = New System.Drawing.Point(120, 30)
            Me.txtAccountGroup.MaxLength = 1
            Me.txtAccountGroup.Name = "txtAccountGroup"
            Me.txtAccountGroup.Size = New System.Drawing.Size(24, 20)
            Me.txtAccountGroup.TabIndex = 2
            '
            'txtName
            '
            Me.txtName.Location = New System.Drawing.Point(96, 61)
            Me.txtName.MaxLength = 50
            Me.txtName.Name = "txtName"
            Me.txtName.Size = New System.Drawing.Size(456, 20)
            Me.txtName.TabIndex = 8
            '
            'txtAccountClass
            '
            Me.txtAccountClass.AcceptsReturn = True
            Me.txtAccountClass.AcceptsTab = True
            Me.txtAccountClass.Location = New System.Drawing.Point(96, 30)
            Me.txtAccountClass.MaxLength = 1
            Me.txtAccountClass.Name = "txtAccountClass"
            Me.txtAccountClass.Size = New System.Drawing.Size(24, 20)
            Me.txtAccountClass.TabIndex = 1
            Me.txtAccountClass.TabStop = False
            '
            'lblAddress
            '
            Me.lblAddress.AutoSize = True
            Me.lblAddress.ImeMode = System.Windows.Forms.ImeMode.NoControl
            Me.lblAddress.Location = New System.Drawing.Point(13, 64)
            Me.lblAddress.Name = "lblAddress"
            Me.lblAddress.Size = New System.Drawing.Size(47, 13)
            Me.lblAddress.TabIndex = 51
            Me.lblAddress.Text = "Nombre:"
            Me.lblAddress.TextAlign = System.Drawing.ContentAlignment.TopCenter
            '
            'lblName
            '
            Me.lblName.AutoSize = True
            Me.lblName.ImeMode = System.Windows.Forms.ImeMode.NoControl
            Me.lblName.Location = New System.Drawing.Point(13, 33)
            Me.lblName.Name = "lblName"
            Me.lblName.Size = New System.Drawing.Size(80, 13)
            Me.lblName.TabIndex = 50
            Me.lblName.Text = "Código Cuenta:"
            '
            'btImprimir
            '
            Me.btImprimir.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.btImprimir.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.btImprimir.Image = CType(resources.GetObject("btImprimir.Image"), System.Drawing.Image)
            Me.btImprimir.Location = New System.Drawing.Point(920, 525)
            Me.btImprimir.Name = "btImprimir"
            Me.btImprimir.Size = New System.Drawing.Size(39, 30)
            Me.btImprimir.TabIndex = 1
            Me.btImprimir.UseVisualStyleBackColor = False
            '
            'frmAccounts
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.tabAccounts)
            Me.Controls.Add(Me.btImprimir)
            Me.Name = "frmAccounts"
            Me.Size = New System.Drawing.Size(4097, 1992)
        Me.Controls.SetChildIndex(Me.btImprimir, 0)
        Me.Controls.SetChildIndex(Me.tabAccounts, 0)
        Me.tabAccounts.ResumeLayout(false)
        Me.tabListAccounts.ResumeLayout(false)
        CType(Me.grdList,System.ComponentModel.ISupportInitialize).EndInit
        Me.tabDetailAccount.ResumeLayout(false)
        Me.GroupBox7.ResumeLayout(false)
        Me.GroupBox7.PerformLayout
        Me.GrpCountableReports.ResumeLayout(false)
        Me.GrpCountableReports.PerformLayout
        Me.GrpAccountCharacteristics.ResumeLayout(false)
        Me.GrpAccountsInflation.ResumeLayout(false)
        Me.GrpAccountsInflation.PerformLayout
        Me.GrpInflationAdjustment.ResumeLayout(false)
        Me.GrpAlternatingCodes.ResumeLayout(false)
        Me.GrpCostCenter.ResumeLayout(false)
        Me.GrpThirdParty.ResumeLayout(false)
        Me.GrpAfectable.ResumeLayout(false)
        Me.GrpNature.ResumeLayout(false)
        Me.GrpNature.PerformLayout
        Me.ResumeLayout(false)

End Sub

#End Region
        Private mintRowCount As Integer
        Private mintAccountID As Integer
        Private mintDebitAccountID As Integer
        Private mintCreditAccountID As Integer
        Private mintValidate As Boolean
        Private mintValidateGastos As Boolean
        Private mintValidateInactive As Boolean
        Private blInactiveInitialState As Boolean
        Private blnValidaPasa As Boolean

#Region "Event Handling"
        Private Sub frmAccounts_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            mintValidate = False

            Me.txtAccountClass.Enabled = False
            Me.txtAccountGroup.Enabled = False
            Me.txtAccountGreater.Enabled = False
            Me.txtSubAccount.Enabled = False
            Me.txtAuxiliarAccount.Enabled = False

            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)

            gTlbSaveToolBarState(Me.Name)

            Call ListGrilla()

            Call ListAccountCharacteristics()

            Call ListAlternatingCodes()

            Call ListGroups()

            mintValidate = True
        End Sub

        Private Sub tabAccounts_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles tabListAccounts.Click
            Call ListGrilla()
        End Sub

        Private Sub tabListAccounts_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles tabAccounts.Click
            Call ListGrilla()
        End Sub

        Private Sub grdList_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles grdList.Click
            Call EditItem()
        End Sub

        Private Sub tabDetailAccount_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles tabDetailAccount.Click
            mintRowCount = CType(grdList.Item(grdList.CurrentCell.RowNumber, 0), Integer)
        End Sub

        Private Sub cboListGroups_SelectedValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
            If mintValidate = True Then
                Call ListSubGroups()
            End If
        End Sub

        Private Sub optInflationAdjustmentSi_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles optInflationAdjustmentSi.CheckedChanged
            Me.GrpAccountsInflation.Visible = True
        End Sub

        Private Sub optInflationAdjustmentNo_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles optInflationAdjustmentNo.CheckedChanged
            Me.GrpAccountsInflation.Visible = False
        End Sub

        Private Sub optThirdPartySi_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles optThirdPartySi.CheckedChanged
            Me.GrpAfectable.Visible = False
        End Sub

        Private Sub optAfectableSi_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles optAfectableSi.CheckedChanged
            Me.GrpThirdParty.Visible = False
        End Sub

        Private Sub optThirdPartyNo_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles optThirdPartyNo.CheckedChanged
            Me.GrpAfectable.Visible = True
        End Sub

        Private Sub optAfectableNo_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles optAfectableNo.CheckedChanged
            Me.GrpThirdParty.Visible = True
        End Sub

        Private Sub cmdDebitAccount_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdDebitAccount.Click
            Dim objAccountSearch As New frmAccountsSearch
            Dim objAccount As Accounts.clsAccounts

            gTlbSaveToolBarState(Me.Name)

            objAccountSearch.ShowDialog()


            If objAccountSearch.OK = True Then
                objAccount = objAccountSearch.Account

                mintDebitAccountID = objAccount.ID
                Me.txtDebitAccount.Text = objAccount.AccountCode
            End If

            objAccount = Nothing
            objAccountSearch = Nothing

            gTlbRestoreToolBarState(Me.Name)
        End Sub

        Private Sub cmdCreditAccount_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdCreditAccount.Click
            Dim objAccountSearch As New frmAccountsSearch
            Dim objAccount As Accounts.clsAccounts

            gTlbSaveToolBarState(Me.Name)

            objAccountSearch.ShowDialog()

            If objAccountSearch.OK = True Then
                objAccount = objAccountSearch.Account

                mintCreditAccountID = objAccount.ID
                Me.txtCreditAccount.Text = objAccount.AccountCode
            End If

            objAccount = Nothing
            objAccountSearch = Nothing

            gTlbRestoreToolBarState(Me.Name)
        End Sub

#End Region

#Region "Methods"

        '************************NEW ITEM***********************************
        Private Sub NewItem()
            Me.tabAccounts.SelectedTab = Me.tabDetailAccount
            Me.tabDetailAccount.Enabled = True

            Call ListAccountCharacteristics()
            Call ListAlternatingCodes()
            Call ListGroups()

            mintAccountID = 0

            Me.txtAccountClass.Enabled = True
            Me.txtAccountGroup.Enabled = True
            Me.txtAccountGreater.Enabled = True
            Me.txtSubAccount.Enabled = True
            Me.txtAuxiliarAccount.Enabled = True

            Me.txtAccountClass.Text = ""
            Me.txtAccountGroup.Text = ""
            Me.txtAccountGreater.Text = ""
            Me.txtSubAccount.Text = ""
            Me.txtAuxiliarAccount.Text = ""
            Me.txtName.Text = ""
            Me.ChkAccountGastos.Checked = False
            Me.chkInactive.Checked = False

            Call HideGroups(True)

            mintValidate = False
            blInactiveInitialState = False

            Call gTlbDeActivateNavigation()

            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)

            Call gTlbSaveToolBarState(Me.Name)
        End Sub

        '**********************EDIT ITEM ***********************************
        Private Sub EditItem()
            Dim objAccounts As New Accounts.clsAccounts

            mintAccountID = CType(grdList.Item(grdList.CurrentCell.RowNumber, 0), Integer)
            Try
                objAccounts.UdlFileName = gstrBackOfficeUDLName
                objAccounts.ID = mintAccountID
                objAccounts.AccountCode = ""

                With objAccounts
                    .LoadInactive()

                    Me.txtAccountClass.Text = .AccountClass
                    Me.txtAccountGroup.Text = .AccountGroup
                    Me.txtAccountGreater.Text = .AccountGreater
                    Me.txtSubAccount.Text = .SubAccount
                    Me.txtAuxiliarAccount.Text = .AuxiliarAccount
                    Me.txtName.Text = .Name

                    Me.txtAccountClass.Enabled = False
                    Me.txtAccountGroup.Enabled = False
                    Me.txtAccountGreater.Enabled = False
                    Me.txtSubAccount.Enabled = False
                    Me.txtAuxiliarAccount.Enabled = False

                    Me.GrpNature.Visible = True

                    If .CountableNature = "D" Then
                        Me.optDebit.Checked = True

                    ElseIf .CountableNature = "C" Then
                        Me.optCredit.Checked = True
                    End If

                    Call HideGroups(True)

                    If Len(Trim(txtSubAccount.Text)) > 0 Then
                        If .Affectable = True Then
                            Me.GrpAfectable.Visible = True
                            Me.optAfectableSi.Checked = True
                            Me.GrpThirdParty.Visible = False

                        ElseIf .Affectable = False Then
                            Me.GrpThirdParty.Visible = True
                            Me.GrpAfectable.Visible = True
                            Me.optAfectableNo.Checked = True
                        End If

                        If .ThirdParty = True Then
                            Me.GrpAfectable.Visible = False
                            Me.GrpThirdParty.Visible = True
                            Me.optThirdPartySi.Checked = True

                        ElseIf .ThirdParty = False Then
                            Me.GrpAfectable.Visible = True
                            Me.GrpThirdParty.Visible = False
                            Me.optThirdPartyNo.Checked = True
                        End If

                        Me.GrpCostCenter.Visible = True

                        If .CostCenter = True Then
                            Me.optCostCenterSi.Checked = True

                        ElseIf .CostCenter = False Then
                            Me.optCostCenterNo.Checked = True
                        End If

                        Me.GrpInflationAdjustment.Visible = True

                        If .InflationAdjustment = True Then
                            Me.GrpAccountsInflation.Visible = True
                            Me.optInflationAdjustmentSi.Checked = True
                            Me.txtDebitAccount.Text = .AdjustmentDebitCountableCountCode
                            Me.txtCreditAccount.Text = .AdjustmentCreditCountableCountCode

                        ElseIf .InflationAdjustment = False Then
                            Me.GrpAccountsInflation.Visible = False
                        End If

                        Me.GrpAccountCharacteristics.Visible = True
                        Me.CboListCharacteristics.SelectedValue = .AccountCharacteristicID

                        Me.GrpAlternatingCodes.Visible = True
                        Me.cboListAlternatingCodes.SelectedValue = .AlternatingCodeID

                        Me.GrpCountableReports.Visible = True
                        Me.cboListGroups.SelectedValue = .AccountGroupsNameID
                        Me.CboListSubGroups.SelectedValue = .SubAccountGroupsNameID

                        If .AccountGastos = True Then
                            Me.ChkAccountGastos.Checked = True
                            mintValidateGastos = True
                        Else
                            Me.ChkAccountGastos.Checked = False
                            mintValidateGastos = False
                        End If

                        If .Inactive = True Then
                            Me.chkInactive.Checked = True
                            mintValidateInactive = True
                            blInactiveInitialState = True
                        Else
                            Me.chkInactive.Checked = False
                            mintValidateInactive = False
                            blInactiveInitialState = False
                        End If

                    End If

                End With

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objAccounts = Nothing
            End Try
        End Sub

        '******************SAVE ITEM*******************************************
        Private Sub SaveItem()

            Dim objAccounts As New Accounts.clsAccounts
            Dim dsListConceptsBankAccounts As New DataSet
            Dim strAccountCode As String
            Dim blnSaveOk As Boolean
            Dim blnConfirmOk As Boolean
            blnSaveOk = False
            If String.IsNullOrEmpty(txtAccountClass.Text) Then
                MsgBox("La cuenta clase esta vacía")
                Exit Sub
            End If

            If Len(txtName.Text) > 0 Then
                If ValidateExistAccountMovement(txtAccountClass.Text, txtAccountGroup.Text, txtAccountGreater.Text, txtSubAccount.Text, txtAuxiliarAccount.Text) = False Then
                    If ValidateExistAccountCode(txtAccountClass.Text, txtAccountGroup.Text, txtAccountGreater.Text, txtSubAccount.Text, txtAuxiliarAccount.Text) = False Or mintAccountID > 0 Then
                        If mintAccountID > 0 Then
                            blnSaveOk = MsgBox("La Cuenta ya existe, ¿desea modificarla?", MsgBoxStyle.YesNo, "Modificación de Cuenta")
                        End If
                        If blnSaveOk = True Or mintAccountID = 0 Then
                            If Len(txtAccountGroup.Text) > 0 Then
                                strAccountCode = ValidateExistBeforeAccountCode(txtAccountClass.Text, txtAccountGroup.Text, txtAccountGreater.Text, txtSubAccount.Text, txtAuxiliarAccount.Text)
                            Else
                                strAccountCode = txtAccountClass.Text
                            End If
                            If strAccountCode <> "" Then
                                Try
                                    objAccounts.UdlFileName = gstrBackOfficeUDLName
                                    objAccounts.AccountCode = txtAccountClass.Text & txtAccountGroup.Text & txtAccountGreater.Text & txtSubAccount.Text & txtAuxiliarAccount.Text
                                    objAccounts.ID = mintAccountID
                                    objAccounts.TravelAgencyID = gintTravelAgencyID
                                    objAccounts.AccountClass = Me.txtAccountClass.Text
                                    objAccounts.AccountGroup = Me.txtAccountGroup.Text
                                    objAccounts.AccountGreater = Me.txtAccountGreater.Text
                                    objAccounts.SubAccount = Me.txtSubAccount.Text
                                    objAccounts.AuxiliarAccount = Me.txtAuxiliarAccount.Text

                                    If Me.optDebit.Checked = True Then
                                        objAccounts.CountableNature = "D"
                                    ElseIf Me.optCredit.Checked = True Then
                                        objAccounts.CountableNature = "C"
                                    End If

                                    If Me.optAfectableSi.Checked = True Then
                                        objAccounts.Affectable = True
                                    ElseIf Me.optAfectableNo.Checked = True Then
                                        objAccounts.Affectable = False
                                    End If

                                    If Me.optThirdPartySi.Checked = True Then
                                        objAccounts.ThirdParty = True
                                    ElseIf Me.optThirdPartyNo.Checked = True Then
                                        objAccounts.ThirdParty = False
                                    End If

                                    If Me.optCostCenterSi.Checked = True Then
                                        objAccounts.CostCenter = True
                                    ElseIf Me.optCostCenterNo.Checked = True Then
                                        objAccounts.CostCenter = False
                                    End If

                                    objAccounts.Name = Me.txtName.Text

                                    objAccounts.AccountCharacteristicID = Me.CboListCharacteristics.SelectedValue
                                    objAccounts.AlternatingCodeID = Me.cboListAlternatingCodes.SelectedValue

                                    If Me.optInflationAdjustmentSi.Checked = True Then
                                        objAccounts.InflationAdjustment = True
                                        objAccounts.AdjustmentDebitCountableCount = mintDebitAccountID
                                        objAccounts.AdjustmentCreditCountableCount = mintCreditAccountID
                                    Else
                                        objAccounts.InflationAdjustment = False
                                    End If

                                    objAccounts.AccountGroupsNameID = cboListGroups.SelectedValue
                                    objAccounts.SubAccountGroupsNameID = CboListSubGroups.SelectedValue

                                    If Me.ChkAccountGastos.Checked = True Then
                                        objAccounts.AccountGastos = True
                                    Else
                                        objAccounts.AccountGastos = False
                                    End If

                                    If Me.ChkAccountGastos.Checked = True Or mintValidateGastos = True Then
                                        objAccounts.UpdateAccountGastos()
                                    End If

                                    If ((Me.chkInactive.Checked = True Or mintValidateInactive = True) And (blInactiveInitialState = False)) Then
                                        If blnSaveOk Then
                                            blnConfirmOk = MessageBox.Show("¿Esta seguro de desactivar esta cuenta?", "Cuentas Contables - Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                                        End If
                                        If blnConfirmOk Then
                                            dsListConceptsBankAccounts = objAccounts.ListConceptsBankAccounts()
                                        Else
                                            Exit Sub
                                        End If
                                        If dsListConceptsBankAccounts.Tables(0).Rows.Count > 0 Or dsListConceptsBankAccounts.Tables(1).Rows.Count > 0 Then
                                            Dim ListConceptsBankAccountsPerAccount As New frmListConceptsBankAccountsPerAccount
                                            ListConceptsBankAccountsPerAccount.dsListConceptsBankAccounts = dsListConceptsBankAccounts
                                            ListConceptsBankAccountsPerAccount.cargarGrillas()
                                            ListConceptsBankAccountsPerAccount.ShowDialog()
                                            Exit Sub
                                        End If
                                        objAccounts.Inactive = True
                                    Else
                                        objAccounts.Inactive = False
                                    End If


                                    'La cuenta queda como inactiva = false. Se tiene en cuenta el estado incial y final...
                                    If ((blInactiveInitialState = False And Me.chkInactive.Checked = False) Or (blInactiveInitialState = True And Me.chkInactive.Checked = False)) Then
                                        objAccounts.Inactive = False
                                    Else
                                        'La Cuenta queda como inactiva = true
                                        If (blInactiveInitialState = False And Me.chkInactive.Checked = True) Then
                                            blnConfirmOk = MessageBox.Show("¿Esta seguro de desactivar esta cuenta?", "Cuentas Contables - Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                                            If blnConfirmOk Then
                                                dsListConceptsBankAccounts = objAccounts.ListConceptsBankAccounts()
                                            Else
                                                Exit Sub
                                            End If
                                            If dsListConceptsBankAccounts.Tables(0).Rows.Count > 0 Or dsListConceptsBankAccounts.Tables(1).Rows.Count > 0 Then
                                                Dim ListConceptsBankAccountsPerAccount As New frmListConceptsBankAccountsPerAccount
                                                ListConceptsBankAccountsPerAccount.dsListConceptsBankAccounts = dsListConceptsBankAccounts
                                                ListConceptsBankAccountsPerAccount.cargarGrillas()
                                                ListConceptsBankAccountsPerAccount.ShowDialog()
                                                Exit Sub
                                            End If
                                        End If

                                        objAccounts.Inactive = True

                                    End If

                                    objAccounts.Save(gstrUsuario)
                                    MessageBox.Show("La operación ha sido exitosa", "Cuentas Contables", MessageBoxButtons.OK, MessageBoxIcon.Information)

                                    Call ListGrilla()
                                    Call gTlbActivateNavigation()
                                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                                    Call gTlbSaveToolBarState(Me.Name)
                                    Me.tabDetailAccount.Enabled = False
                                    Me.tabAccounts.SelectedTab = Me.tabListAccounts
                                    Call HideGroups(True)
                                    mintValidate = False
                                Catch ex As Exception
                                    MessageBox.Show(ex.Message, Me.Text)
                                Finally
                                    objAccounts = Nothing
                                End Try
                            Else
                                MsgBox("El Nivel anterior de la cuenta no existe")
                            End If
                        End If
                    Else
                        MsgBox("La cuenta " & Me.txtAccountClass.Text & Me.txtAccountGroup.Text & Me.txtAccountGreater.Text & Me.txtSubAccount.Text & Me.txtAuxiliarAccount.Text & " ya existe")
                    End If
                Else
                    If Me.chkInactive.Checked = True Or mintValidateInactive = True Then
                        Try
                            objAccounts.UdlFileName = gstrBackOfficeUDLName
                            objAccounts.ID = mintAccountID

                            'La cuenta queda como inactiva = false. Se tiene en cuenta el estado incial y final...
                            If ((blInactiveInitialState = False And Me.chkInactive.Checked = False) Or (blInactiveInitialState = True And Me.chkInactive.Checked = False)) Then
                                objAccounts.Inactive = False
                            Else
                                'La Cuenta queda como inactiva = true
                                If (blInactiveInitialState = False And Me.chkInactive.Checked = True) Then
                                    'blnConfirmOk = MessageBox.Show("¿Esta seguro de desactivar esta cuenta?", "Cuentas Contables - Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                                    'If blnConfirmOk Then
                                    If MessageBox.Show("¿Esta seguro de desactivar esta cuenta?", "Cuentas Contables - Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                                        dsListConceptsBankAccounts = objAccounts.ListConceptsBankAccounts()
                                    Else
                                        Exit Sub
                                    End If
                                    If dsListConceptsBankAccounts.Tables(0).Rows.Count > 0 Or dsListConceptsBankAccounts.Tables(1).Rows.Count > 0 Then
                                        Dim ListConceptsBankAccountsPerAccount As New frmListConceptsBankAccountsPerAccount
                                        ListConceptsBankAccountsPerAccount.dsListConceptsBankAccounts = dsListConceptsBankAccounts
                                        ListConceptsBankAccountsPerAccount.cargarGrillas()
                                        ListConceptsBankAccountsPerAccount.Show()
                                        Exit Sub
                                    End If
                                End If

                                objAccounts.Inactive = True

                            End If

                            objAccounts.UpdateInactiveAccountState()
                            MessageBox.Show("La operación ha sido exitosa", "Cuentas Contables", MessageBoxButtons.OK, MessageBoxIcon.Information)

                            Call ListGrilla()
                            Call gTlbActivateNavigation()
                            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                            Call gTlbSaveToolBarState(Me.Name)
                            Me.tabDetailAccount.Enabled = False
                            Me.tabAccounts.SelectedTab = Me.tabListAccounts
                            Call HideGroups(True)
                            mintValidate = False

                        Catch ex As Exception
                            MessageBox.Show(ex.Message, Me.Text)
                        End Try
                    Else
                        If Me.ChkAccountGastos.Checked = True Or mintValidateGastos = True Then
                            Try
                                objAccounts.UdlFileName = gstrBackOfficeUDLName
                                objAccounts.ID = mintAccountID
                                If Me.ChkAccountGastos.Checked = True Then
                                    objAccounts.AccountGastos = True
                                Else
                                    objAccounts.AccountGastos = False
                                End If
                                objAccounts.UpdateAccountGastos()
                                Call ListGrilla()
                                Call gTlbActivateNavigation()
                                Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                                Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                                Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                                Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                                Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                                Call gTlbSaveToolBarState(Me.Name)
                                Me.tabDetailAccount.Enabled = False
                                Me.tabAccounts.SelectedTab = Me.tabListAccounts
                                Call HideGroups(True)
                                mintValidate = False
                            Catch ex As Exception
                                MessageBox.Show(ex.Message, Me.Text)
                            Finally
                                objAccounts = Nothing
                            End Try
                        Else
                            MsgBox("La cuenta no puede ser modificada ó creada, La cuenta ya existe ó Existe Movimiento asociado a esta cuenta.")
                        End If
                    End If
                End If
            Else
                MsgBox("El nombre de la cuenta no ha sido ingresado", MsgBoxStyle.Critical, "Cuentas Contables")
            End If
        End Sub

        Private Sub HideGroups(ByVal blnHide As Boolean)
            If blnHide = True Then
                Me.optAfectableNo.Checked = True
                Me.optThirdPartyNo.Checked = True
                Me.optCostCenterNo.Checked = True
                Me.optInflationAdjustmentNo.Checked = True
                Me.txtDebitAccount.Text = ""
                Me.txtCreditAccount.Text = ""
                mintDebitAccountID = 0
                mintCreditAccountID = 0

                Me.GrpCountableReports.Visible = False
                Me.GrpInflationAdjustment.Visible = False
                Me.GrpThirdParty.Visible = False
                Me.GrpCostCenter.Visible = False
                Me.GrpAfectable.Visible = False
                Me.GrpAccountCharacteristics.Visible = False
                Me.GrpAlternatingCodes.Visible = False
                Me.GrpAccountsInflation.Visible = False
            ElseIf blnHide = False Then
                Me.GrpCountableReports.Visible = True
                Me.GrpInflationAdjustment.Visible = True
                Me.GrpThirdParty.Visible = True
                Me.GrpCostCenter.Visible = True
                Me.GrpAfectable.Visible = True
                Me.GrpAccountCharacteristics.Visible = True
                Me.GrpAlternatingCodes.Visible = True
                Me.GrpAccountsInflation.Visible = True
            End If
        End Sub

        '*ValidateExistAccountCode - Valida que el código de cuenta que se esta creando no exista** 
        Function ValidateExistAccountCode(ByVal strClass As String, ByVal strGroup As String, ByVal strGreater As String, ByVal strSubAccount As String, ByVal strAuxiliarAccount As String) As Boolean
            Dim objAccounts As New Accounts.clsAccounts
            Dim strAccountCode As String

            ValidateExistAccountCode = False

            objAccounts.UdlFileName = gstrBackOfficeUDLName
            objAccounts.ID = 0

            If strAuxiliarAccount <> "" Then
                strAccountCode = strClass & strGroup & strGreater & strSubAccount & strAuxiliarAccount
            ElseIf strSubAccount <> "" Then
                strAccountCode = strClass & strGroup & strGreater & strSubAccount
            ElseIf strGreater <> "" Then
                strAccountCode = strClass & strGroup & strGreater
            ElseIf strGroup <> "" Then
                strAccountCode = strClass & strGroup
            ElseIf strClass <> "" Then
                strAccountCode = strClass
            End If

            objAccounts.TravelAgencyID = gintTravelAgencyID
            objAccounts.AccountCode = strAccountCode
            objAccounts.AccountClass = Mid(strAccountCode, 1, 1)
            objAccounts.AccountGroup = Mid(strAccountCode, 2, 1)
            objAccounts.AccountGreater = Mid(strAccountCode, 3, 2)
            objAccounts.SubAccount = Mid(strAccountCode, 5, 2)
            objAccounts.AuxiliarAccount = Mid(strAccountCode, 7, 44)

            ValidateExistAccountCode = objAccounts.ValidateExistAccount()
            objAccounts = Nothing
        End Function

        '*ValidateExistBeforeAccountCode - Valida que el Nivel anterior de la cuenta que se esta creando exista *
        Function ValidateExistBeforeAccountCode(ByVal strClass As String, ByVal strGroup As String, ByVal strGreater As String, ByVal strSubAccount As String, ByVal strAuxiliarAccount As String) As String
            Dim objAccounts As New Accounts.clsAccounts
            Dim strAccountCode As String

            ValidateExistBeforeAccountCode = ""

            objAccounts.UdlFileName = gstrBackOfficeUDLName
            objAccounts.ID = 0

            If strAuxiliarAccount <> "" Then
                strAccountCode = strClass & strGroup & strGreater & strSubAccount
            ElseIf strSubAccount <> "" Then
                strAccountCode = strClass & strGroup & strGreater
            ElseIf strGreater <> "" Then
                strAccountCode = strClass & strGroup
            ElseIf strGroup <> "" Then
                strAccountCode = strClass
            End If

            objAccounts.TravelAgencyID = gintTravelAgencyID
            objAccounts.AccountCode = strAccountCode
            objAccounts.AccountClass = Mid(strAccountCode, 1, 1)
            objAccounts.AccountGroup = Mid(strAccountCode, 2, 1)
            objAccounts.AccountGreater = Mid(strAccountCode, 3, 2)
            objAccounts.SubAccount = Mid(strAccountCode, 5, 2)
            objAccounts.AuxiliarAccount = Mid(strAccountCode, 7, 44)

            If objAccounts.ValidateExistAccount = True Then
                ValidateExistBeforeAccountCode = objAccounts.AccountCode
            End If

            objAccounts = Nothing
        End Function

        '*ValidateExistPostAccountCode - Valida que no exista un Nivel Posterior de la cuenta a Borrar
        Function ValidateExistPostAccountCode(ByVal strClass As String, ByVal strGroup As String, ByVal strGreater As String, ByVal strSubAccount As String, ByVal strAuxiliarAccount As String) As String

            Dim objAccounts As New Accounts.clsAccounts
            Dim strAccountCode As String

            ValidateExistPostAccountCode = ""

            objAccounts.UdlFileName = gstrBackOfficeUDLName
            objAccounts.ID = 0

            If strAuxiliarAccount <> "" Then
                strAccountCode = strClass & strGroup & strGreater & strSubAccount
            ElseIf strSubAccount <> "" Then
                strAccountCode = strClass & strGroup & strGreater
            ElseIf strGreater <> "" Then
                strAccountCode = strClass & strGroup
            ElseIf strGroup <> "" Then
                strAccountCode = strClass
            End If

            objAccounts.TravelAgencyID = gintTravelAgencyID
            objAccounts.AccountCode = strAccountCode
            objAccounts.AccountClass = Mid(strAccountCode, 1, 1)
            objAccounts.AccountGroup = Mid(strAccountCode, 2, 1)
            objAccounts.AccountGreater = Mid(strAccountCode, 3, 2)
            objAccounts.SubAccount = Mid(strAccountCode, 5, 2)
            objAccounts.AuxiliarAccount = Mid(strAccountCode, 7, 44)

            If objAccounts.ValidateExistAccount = True Then
                ValidateExistPostAccountCode = objAccounts.AccountCode
            End If

            objAccounts = Nothing
        End Function

        '*******ValidateExistAccountMovement - Verifica que la cuenta no tenga movimiento ******
        Function ValidateExistAccountMovement(ByVal strClass As String, ByVal strGroup As String, ByVal strGreater As String, ByVal strSubAccount As String, ByVal strAuxiliarAccount As String) As Boolean

            Dim objAccounts As New Accounts.clsAccounts

            objAccounts.UdlFileName = gstrBackOfficeUDLName
            objAccounts.AccountClass = strClass
            objAccounts.AccountGroup = strGroup
            objAccounts.AccountGreater = strGreater
            objAccounts.SubAccount = strSubAccount
            objAccounts.AuxiliarAccount = strAuxiliarAccount
            objAccounts.AccountCode = strClass & strGroup & strGreater & strSubAccount & strAuxiliarAccount
            objAccounts.TravelAgencyID = gintTravelAgencyID

            ValidateExistAccountMovement = objAccounts.ValidateExistAccountMovement

            If ValidateExistAccountMovement = True Then
                ValidateExistAccountMovement = objAccounts.ValidateExistAccount
            End If

            objAccounts = Nothing
        End Function

        '********************LIST***************
        Function ListGrilla(Optional ByVal intCompanyID As Integer = 0, Optional ByVal strAccountCode As String = "", Optional ByVal strName As String = "")
            Dim objAccounts As New Accounts.clsAccounts
            Dim dsAccounts As New DataSet
            Dim dtDataTable As New DataTable
            Try
                objAccounts.UdlFileName = gstrBackOfficeUDLName
                objAccounts.TravelAgencyID = gintTravelAgencyID
                objAccounts.Name = ""
                dsAccounts = objAccounts.ListAll

                Me.grdList.DataSource = dsAccounts.Tables(0)

                mintRowCount = dsAccounts.Tables(0).Rows.Count - 1

                Me.grdList.TableStyles(0).MappingName = dsAccounts.Tables(0).TableName
                Me.grdList.TableStyles(0).GridColumnStyles(0).MappingName = "ID"
                Me.grdList.TableStyles(0).GridColumnStyles(1).MappingName = "AccountCode"
                Me.grdList.TableStyles(0).GridColumnStyles(2).MappingName = "Name"
                Me.grdList.TableStyles(0).GridColumnStyles(3).MappingName = "CharacteristicName"
                Me.grdList.TableStyles(0).GridColumnStyles(4).MappingName = "Affectable"
                Me.grdList.TableStyles(0).GridColumnStyles(5).MappingName = "ThirdParty"
                Me.grdList.TableStyles(0).GridColumnStyles(6).MappingName = "CostCenter"
                Me.grdList.TableStyles(0).GridColumnStyles(7).MappingName = "InflationAdjustment"
                Me.grdList.TableStyles(0).GridColumnStyles(8).MappingName = "Inactive"
            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objAccounts = Nothing
            End Try
        End Function

        Function ListAccountCharacteristics()
            Dim objBasicTable As New BasicTables.clsBasicTable
            Dim dsAccountCharacteristics As New DataSet
            Dim objRow As DataRow

            Try
                objBasicTable.UdlFileName = gstrBackOfficeUDLName
                objBasicTable.TableName = "AccountCharacteristics"
                objBasicTable.Name = ""

                dsAccountCharacteristics = objBasicTable.List

                objRow = dsAccountCharacteristics.Tables(0).NewRow
                objRow("ID") = "0"
                objRow("Name") = "NINGUNA"
                dsAccountCharacteristics.Tables(0).Rows.Add(objRow)

                Me.CboListCharacteristics.DataSource = Nothing
                Me.CboListCharacteristics.Items.Clear()
                Me.CboListCharacteristics.DataSource = dsAccountCharacteristics.Tables(0)
                Me.CboListCharacteristics.DisplayMember = "Name"
                Me.CboListCharacteristics.ValueMember = "ID"

                Me.CboListCharacteristics.SelectedValue = 0
            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objBasicTable = Nothing
            End Try
        End Function

        Function ListAlternatingCodes()
            Dim objAlternatingCodes As New AlternatingCodes.clsAlternatingCodes
            Dim dsAlternatingCodes As New DataSet
            Dim objRow As DataRow

            Try
                objAlternatingCodes.UdlFileName = gstrBackOfficeUDLName
                objAlternatingCodes.TravelAgencyID = gintTravelAgencyID
                objAlternatingCodes.Code = ""
                objAlternatingCodes.Name = ""

                dsAlternatingCodes = objAlternatingCodes.List

                objRow = dsAlternatingCodes.Tables(0).NewRow
                objRow("ID") = "0"
                objRow("Name") = "NINGUNO"
                dsAlternatingCodes.Tables(0).Rows.Add(objRow)

                Me.cboListAlternatingCodes.DataSource = Nothing

                Me.cboListAlternatingCodes.Items.Clear()
                Me.cboListAlternatingCodes.DataSource = dsAlternatingCodes.Tables(0)
                Me.cboListAlternatingCodes.DisplayMember = "Name"
                Me.cboListAlternatingCodes.ValueMember = "ID"

                Me.cboListAlternatingCodes.SelectedValue = 0

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objAlternatingCodes = Nothing
            End Try
        End Function

        Function ListGroups()
            Dim objGroupsName As New Accounts.clsAccountsGroupName
            Dim dsGroupsName As New DataSet
            Dim objRow As DataRow

            Try
                objGroupsName.UdlFileName = gstrBackOfficeUDLName
                objGroupsName.TravelAgencyID = gintTravelAgencyID

                dsGroupsName = objGroupsName.List

                objRow = dsGroupsName.Tables(0).NewRow
                objRow("ID") = "0"
                objRow("Name") = "NINGUNO"
                dsGroupsName.Tables(0).Rows.Add(objRow)

                Me.cboListGroups.DataSource = Nothing
                Me.cboListGroups.Items.Clear()
                Me.cboListGroups.DataSource = dsGroupsName.Tables(0)
                Me.cboListGroups.DisplayMember = "Name"
                Me.cboListGroups.ValueMember = "ID"

                Me.cboListAlternatingCodes.SelectedText = "NINGUNO"

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objGroupsName = Nothing
            End Try
        End Function

        Function ListSubGroups()
            Dim objSubGroups As New Accounts.clSubAccountsGroupsName
            Dim dsSubGroups As New DataSet
            Dim objRow As DataRow

            Try
                objSubGroups.UdlFileName = gstrBackOfficeUDLName

                If cboListGroups.Items.Count > 0 Then
                    objSubGroups.AccountGroupsNameID = cboListGroups.SelectedValue
                End If

                dsSubGroups = objSubGroups.List

                objRow = dsSubGroups.Tables(0).NewRow
                objRow("ID") = "0"
                objRow("Name") = "NINGUNO"
                dsSubGroups.Tables(0).Rows.Add(objRow)

                Me.CboListSubGroups.DataSource = dsSubGroups.Tables(0)
                Me.CboListSubGroups.DisplayMember = "Name"
                Me.CboListSubGroups.ValueMember = "Id"

                Me.cboListAlternatingCodes.SelectedValue = 0

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objSubGroups = Nothing
            End Try
        End Function

        Private Sub Search()
            Dim objForm As New frmSearchAccounts

            objForm.ShowDialog()

            If Not objForm.Accounts Is Nothing Then
                Me.grdList.DataSource = objForm.Accounts.Tables(0)

                mintRowCount = objForm.Accounts.Tables(0).Rows.Count - 1

                Me.grdList.TableStyles(0).MappingName = objForm.Accounts.Tables(0).TableName
                Me.grdList.TableStyles(0).GridColumnStyles(0).MappingName = "ID"
                Me.grdList.TableStyles(0).GridColumnStyles(1).MappingName = "AccountCode"
                Me.grdList.TableStyles(0).GridColumnStyles(2).MappingName = "Name"
                Me.grdList.TableStyles(0).GridColumnStyles(3).MappingName = "CharacteristicName"
                Me.grdList.TableStyles(0).GridColumnStyles(4).MappingName = "Affectable"
                Me.grdList.TableStyles(0).GridColumnStyles(5).MappingName = "ThirdParty"
                Me.grdList.TableStyles(0).GridColumnStyles(6).MappingName = "CostCenter"
                Me.grdList.TableStyles(0).GridColumnStyles(7).MappingName = "InflationAdjustment"
            End If
        End Sub

        Private Sub validaArbol()
            Try
                Dim objAccount As New Accounts.clsAccounts
                objAccount.UdlFileName = gstrBackOfficeUDLName
                objAccount.TravelAgencyID = gintTravelAgencyID
                objAccount.Name = "%"
                objAccount.AccountCode = Me.txtAccountClass.Text & Me.txtAccountGroup.Text & Me.txtAccountGreater.Text & Me.txtSubAccount.Text &
                    Me.txtAuxiliarAccount.Text

                Dim dsAccounts As DataSet
                dsAccounts = objAccount.List

                If dsAccounts.Tables(0).Rows.Count > 1 Then
                    blnValidaPasa = False
                End If

                objAccount = Nothing

            Catch ex As Exception
                blnValidaPasa = True
            End Try


        End Sub

        Private Sub DeleteItem()
            If Me.grdList.DataSource.Rows.Count > 0 Then
                Dim objAccounts As New Accounts.clsAccounts
                Try
                    If ValidateExistAccountMovement(Mid(grdList.Item(grdList.CurrentCell.RowNumber, 1), 1, 1), Mid(grdList.Item(grdList.CurrentCell.RowNumber, 1), 2, 1),
                                                    Mid(grdList.Item(grdList.CurrentCell.RowNumber, 1), 3, 2), Mid(grdList.Item(grdList.CurrentCell.RowNumber, 1), 5, 2),
                                                    Mid(grdList.Item(grdList.CurrentCell.RowNumber, 1), 7, 52)) = False Then
                        ' validamos que no existan cuentas pertenecientes arriba del arbol
                        blnValidaPasa = True
                        validaArbol()
                        If blnValidaPasa = False Then
                            MsgBox("Existen cuentas a nivel superior, no se puede eliminar")
                            Me.txtAuxiliarAccount.Text = ""
                            Exit Sub
                        End If

                        With objAccounts
                            .UdlFileName = gstrBackOfficeUDLName
                            .TravelAgencyID = gintTravelAgencyID
                            .ID = CType(grdList.Item(grdList.CurrentCell.RowNumber, 0), Integer)
                            .AccountCode = CType(grdList.Item(grdList.CurrentCell.RowNumber, 1), String)

                            If .Delete(gstrUsuario) > 0 Then
                                MessageBox.Show("No se puede Eliminar la cuenta", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                            Else
                                MsgBox("La cuenta fue eliminada")
                                Call ListGrilla()
                            End If
                        End With
                    Else
                        MessageBox.Show("Error al eliminar la cuenta, verifique que no tenga movimiento.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End If
                Catch ex As Exception
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End If
        End Sub

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                    Call gFirstitem(Me.grdList)
                    Call EditItem()
                Case 1 'Anterior
                    Call gPrevItem(Me.grdList)
                    Call EditItem()
                Case 2 'Siguiente
                    Call gNextItem(Me.grdList, mintRowCount)
                    Call EditItem()
                Case 3 'Ultimo
                    Call gLastItem(Me.grdList, mintRowCount)
                    Call EditItem()
                Case 4 ' Buscar
                    Call Search()
                Case 5 'Nuevo
                    Call NewItem()
                Case 6 'Editar
                    Call EditItem()
                    Call gTlbDeActivateNavigation()
                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                    Call gTlbSaveToolBarState(Me.Name)
                    Me.tabDetailAccount.Enabled = True
                    Me.tabAccounts.SelectedTab = Me.tabDetailAccount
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
                    Me.tabDetailAccount.Enabled = False
                    Me.tabAccounts.SelectedTab = Me.tabListAccounts
                Case 9 'Borrar
                    Call DeleteItem()
                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub

#End Region

        Private Sub ChkAccountGastos_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ChkAccountGastos.CheckedChanged
            If Me.ChkAccountGastos.Checked Then
                If Len(Trim(Me.txtSubAccount.Text)) = 0 Then
                    MsgBox("Las cuentas de costo deben ser subcuenta o auxiliar")
                    Me.ChkAccountGastos.Checked = False
                End If
            End If
        End Sub

        Private Sub txtAccountGreater_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtAccountGreater.Leave
            If txtAccountGroup.Text = "" Then
                MsgBox("No ha ingresado el grupo")
                txtAccountGreater.Text = ""
                txtAccountGroup.Focus()
                Call HideGroups(True)
            Else
                If ValidateExistBeforeAccountCode(txtAccountClass.Text, txtAccountGroup.Text, txtAccountGreater.Text, "", "") = "" Then
                    Call HideGroups(True)
                    MsgBox("El código de grupo de cuenta ingresado no existe")
                    txtAccountGroup.Focus()
                ElseIf txtAccountGreater.Text = "" Then
                    Call HideGroups(True)
                End If
            End If
        End Sub

        Private Sub txtSubAccount_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSubAccount.Leave
            If Trim(txtAccountGreater.Text) = "" Then
                MsgBox("No ha ingresado la cuenta Mayor")
                txtSubAccount.Text = ""
                Call HideGroups(True)
                txtAccountGreater.Focus()
            Else
                If ValidateExistBeforeAccountCode(txtAccountClass.Text, txtAccountGroup.Text, txtAccountGreater.Text, txtSubAccount.Text, "") = "" Then
                    Call HideGroups(True)
                    MsgBox("El Código de Cuenta Mayor ingresado no existe")
                    txtAccountGreater.Focus()

                ElseIf Trim(txtAccountGreater.Text) = "" Then
                    Call HideGroups(True)
                ElseIf Trim(txtSubAccount.Text) = "" Then
                    Call HideGroups(True)
                Else
                    Call HideGroups(False)
                End If
            End If
        End Sub

        Private Sub txtAuxiliarAccount_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtAuxiliarAccount.Leave
            If Trim(txtSubAccount.Text) = "" Then
                MsgBox("No ha ingresado SubCuenta")
                txtAuxiliarAccount.Text = ""
                txtSubAccount.Focus()
            Else

                If ValidateExistBeforeAccountCode(txtAccountClass.Text, txtAccountGroup.Text, txtAccountGreater.Text, txtSubAccount.Text, txtAuxiliarAccount.Text) = "" Then
                    txtSubAccount.Focus()
                    MsgBox("El código de Subcuenta ingresado no existe")
                ElseIf Trim(txtAccountGreater.Text) = "" Then
                    Call HideGroups(True)

                ElseIf Len(Trim(Me.txtAuxiliarAccount.Text)) > 0 Then
                    ' validamos que la cuenta no sea de movimiento
                    blnValidaPasa = True
                    validaCtaMov()
                    If blnValidaPasa = False Then
                        MsgBox("La subcuenta es de movimiento, no se pueden crear auxiliares")
                        Me.txtAuxiliarAccount.Text = ""
                        Exit Sub
                    End If

                End If

            End If
        End Sub

        Private Sub validaCtaMov()
            Try
                Dim objAccount As New Accounts.clsAccounts
                objAccount.UdlFileName = gstrBackOfficeUDLName
                objAccount.TravelAgencyID = gintTravelAgencyID
                objAccount.Name = "%"
                objAccount.AccountCode = Me.txtAccountClass.Text & Me.txtAccountGroup.Text & Me.txtAccountGreater.Text & Me.txtSubAccount.Text

                Dim dsAccounts As DataSet
                dsAccounts = objAccount.List

                If dsAccounts.Tables(0).Rows(0).Item("ThirdParty") = True Or dsAccounts.Tables(0).Rows(0).Item("AccountCharacteristicID") > 0 Or
                    dsAccounts.Tables(0).Rows(0).Item("Affectable") = True Then

                    blnValidaPasa = False
                End If
                objAccount = Nothing
            Catch ex As Exception
                blnValidaPasa = True
            End Try
        End Sub

        Private Sub txtAccountGroup_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtAccountGroup.Leave
            If txtAccountClass.Text = "" Then
                MsgBox("No ha ingresado clase de cuenta")
                txtAccountGroup.Text = ""
                txtAccountClass.Focus()
            Else
                If txtAccountGroup.Text <> "" Then
                    If ValidateExistBeforeAccountCode(txtAccountClass.Text, txtAccountGroup.Text, "", "", "") = "" Then
                        MsgBox("El código de Clase de cuenta ingresado no existe")
                        txtAccountClass.Focus()
                    End If
                End If
            End If
        End Sub

        Private Sub cboListGroups_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboListGroups.SelectedIndexChanged
            If mintValidate = True Then
                Call ListSubGroups()
            End If
        End Sub


        Private Sub txtAccountGreater_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtAccountGreater.KeyPress
            Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
            KeyAscii = CShort(gSingleNumbers(KeyAscii))
            If KeyAscii = 0 Then
                e.Handled = True
            End If
        End Sub

        Private Sub txtAccountGroup_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtAccountGroup.KeyPress
            Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
            KeyAscii = CShort(gSingleNumbers(KeyAscii))
            If KeyAscii = 0 Then
                e.Handled = True
            End If

        End Sub

        Private Sub txtAuxiliarAccount_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtAuxiliarAccount.KeyPress
            Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
            KeyAscii = CShort(gSingleNumbers(KeyAscii))
            If KeyAscii = 0 Then
                e.Handled = True
            End If
        End Sub

        Private Sub txtSubAccount_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtSubAccount.KeyPress
            Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
            KeyAscii = CShort(gSingleNumbers(KeyAscii))
            If KeyAscii = 0 Then
                e.Handled = True
            End If
        End Sub

        Private Sub txtAccountClass_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtAccountClass.KeyPress
            Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
            KeyAscii = CShort(gSingleNumbers(KeyAscii))
            If KeyAscii = 0 Then
                e.Handled = True
            End If
        End Sub

        Private Sub btImprimir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btImprimir.Click
            Dim objReports As New Accounts.clsAccounts
            Dim dsReports As DataSet
            Dim objfrmReportView As frmReportView

            Try
                With objReports
                    .UdlFileName = gstrBackOfficeUDLName

                    .AccountClass = ""
                    .AccountCode = ""
                    .AccountGroup = ""
                    .AccountGreater = ""
                    .SubAccount = ""
                    .AuxiliarAccount = ""
                    .Name = ""
                    .TravelAgencyID = gintTravelAgencyID

                    dsReports = .List
                End With

                Dim rptReport As New ListAccountsReport
                Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table

                If Not IsNothing(rptReport.Database) Then
                    If rptReport.Database.Tables.Count > 0 Then
                        tbCurrent = rptReport.Database.Tables(0)
                        tbCurrent.SetDataSource(dsReports.Tables(0))
                        objfrmReportView = New frmReportView
                        objfrmReportView.TipoReporte = frmReportView.TipoRep.ReportClass
                        objfrmReportView.SourceClass = rptReport
                        objfrmReportView.Show()
                        objfrmReportView = Nothing
                    End If
                End If
            Catch ex As Exception
                'MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                MessageBox.Show(ex.Message)
            Finally
                objReports = Nothing
            End Try
        End Sub

        Private Sub txtAccountClass_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtAccountClass.TextChanged
            If txtAccountClass.Text.Length = 1 Then
                txtAccountGroup.Focus()
            End If
        End Sub

        Private Sub txtAccountGroup_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtAccountGroup.TextChanged
            If txtAccountGroup.Text.Length = 1 Then
                txtAccountGreater.Focus()
            End If
        End Sub

        Private Sub txtAccountGreater_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtAccountGreater.TextChanged
            If txtAccountGreater.Text.Length = 2 Then
                txtSubAccount.Focus()
            End If
        End Sub

        Private Sub txtSubAccount_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSubAccount.TextChanged
            If txtSubAccount.Text.Length = 2 Then
                txtAuxiliarAccount.Focus()
            End If
        End Sub
    End Class
End Namespace

