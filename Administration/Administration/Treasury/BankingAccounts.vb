Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Administration
    Public Class frmBankingAccounts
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
        Friend WithEvents tabDetail As System.Windows.Forms.TabPage
        Friend WithEvents lblIssueDate As IntegraMenuUserC.uscLabel
        Friend WithEvents lblNumber As IntegraMenuUserC.uscLabel
        Friend WithEvents txtNumber As System.Windows.Forms.TextBox
        Friend WithEvents dtpIssueDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents lblPUCCode As IntegraMenuUserC.uscLabel
        Friend WithEvents txtAddress As System.Windows.Forms.TextBox
        Friend WithEvents lblAddress As IntegraMenuUserC.uscLabel
        Friend WithEvents lblAccountType As IntegraMenuUserC.uscLabel
        Friend WithEvents lblBank As IntegraMenuUserC.uscLabel
        Friend WithEvents Label1 As IntegraMenuUserC.uscLabel
        Friend WithEvents chkClearingFile As System.Windows.Forms.CheckBox
        Friend WithEvents lblCityID As IntegraMenuUserC.uscLabel
        Friend WithEvents txtOpeningAmount As System.Windows.Forms.TextBox
        Friend WithEvents lblOpeningAmount As IntegraMenuUserC.uscLabel
        Friend WithEvents txtDescription As System.Windows.Forms.TextBox
        Friend WithEvents lblDescription As IntegraMenuUserC.uscLabel
        Friend WithEvents txtPhone As System.Windows.Forms.TextBox
        Friend WithEvents lblPhone As IntegraMenuUserC.uscLabel
        Friend WithEvents cboCity As System.Windows.Forms.ComboBox
        Friend WithEvents cboAccountType As System.Windows.Forms.ComboBox
        Friend WithEvents cboCoin As System.Windows.Forms.ComboBox
        Friend WithEvents cboBank As System.Windows.Forms.ComboBox
        Friend WithEvents tabBankingAccounts As System.Windows.Forms.TabControl
        Friend WithEvents tabList As System.Windows.Forms.TabPage
        Friend WithEvents grdListBankingAccounts As System.Windows.Forms.DataGrid
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn4 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn5 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn6 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents cmdSearchAccount As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtAccount As System.Windows.Forms.TextBox
        Friend WithEvents DataGridTextBoxColumn7 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents chkDefaultBox As System.Windows.Forms.CheckBox
        Friend WithEvents DataGridBoolColumn1 As System.Windows.Forms.DataGridBoolColumn
        Friend WithEvents DataGridTextBoxColumn8 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents lblBalance As IntegraMenuUserC.uscLabel
        Friend WithEvents txtBalance As System.Windows.Forms.TextBox
        Friend WithEvents cboBranch As System.Windows.Forms.ComboBox
        Friend WithEvents Label2 As IntegraMenuUserC.uscLabel
        Friend WithEvents DataGridTextBoxColumn9 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents ChkVisibleInTransfer As System.Windows.Forms.CheckBox
        Friend WithEvents chkInactive As System.Windows.Forms.CheckBox
        Friend WithEvents DataGridBoolColumn2 As System.Windows.Forms.DataGridBoolColumn
        Friend WithEvents chkConsecutivo As System.Windows.Forms.CheckBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmBankingAccounts))
        Me.tabBankingAccounts = New System.Windows.Forms.TabControl()
        Me.tabList = New System.Windows.Forms.TabPage()
        Me.grdListBankingAccounts = New System.Windows.Forms.DataGrid()
        Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
        Me.DataGridTextBoxColumn8 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn7 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn5 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn6 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridBoolColumn1 = New System.Windows.Forms.DataGridBoolColumn()
        Me.DataGridBoolColumn2 = New System.Windows.Forms.DataGridBoolColumn()
        Me.DataGridTextBoxColumn9 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.tabDetail = New System.Windows.Forms.TabPage()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.chkInactive = New System.Windows.Forms.CheckBox()
        Me.chkConsecutivo = New System.Windows.Forms.CheckBox()
        Me.ChkVisibleInTransfer = New System.Windows.Forms.CheckBox()
        Me.cboBranch = New System.Windows.Forms.ComboBox()
        Me.Label2 = New IntegraMenuUserC.uscLabel()
        Me.txtBalance = New System.Windows.Forms.TextBox()
        Me.lblBalance = New IntegraMenuUserC.uscLabel()
        Me.chkDefaultBox = New System.Windows.Forms.CheckBox()
        Me.txtAccount = New System.Windows.Forms.TextBox()
        Me.cmdSearchAccount = New IntegraMenuUserC.uscIntegraBoton()
        Me.txtPhone = New System.Windows.Forms.TextBox()
        Me.lblPhone = New IntegraMenuUserC.uscLabel()
        Me.txtDescription = New System.Windows.Forms.TextBox()
        Me.lblDescription = New IntegraMenuUserC.uscLabel()
        Me.cboCity = New System.Windows.Forms.ComboBox()
        Me.lblCityID = New IntegraMenuUserC.uscLabel()
        Me.chkClearingFile = New System.Windows.Forms.CheckBox()
        Me.cboCoin = New System.Windows.Forms.ComboBox()
        Me.Label1 = New IntegraMenuUserC.uscLabel()
        Me.txtAddress = New System.Windows.Forms.TextBox()
        Me.lblAddress = New IntegraMenuUserC.uscLabel()
        Me.lblPUCCode = New IntegraMenuUserC.uscLabel()
        Me.dtpIssueDate = New System.Windows.Forms.DateTimePicker()
        Me.cboAccountType = New System.Windows.Forms.ComboBox()
        Me.cboBank = New System.Windows.Forms.ComboBox()
        Me.txtOpeningAmount = New System.Windows.Forms.TextBox()
        Me.lblOpeningAmount = New IntegraMenuUserC.uscLabel()
        Me.txtNumber = New System.Windows.Forms.TextBox()
        Me.lblBank = New IntegraMenuUserC.uscLabel()
        Me.lblNumber = New IntegraMenuUserC.uscLabel()
        Me.lblIssueDate = New IntegraMenuUserC.uscLabel()
        Me.lblAccountType = New IntegraMenuUserC.uscLabel()
        Me.tabBankingAccounts.SuspendLayout
        Me.tabList.SuspendLayout
        CType(Me.grdListBankingAccounts,System.ComponentModel.ISupportInitialize).BeginInit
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
        'tabBankingAccounts
        '
        Me.tabBankingAccounts.Controls.Add(Me.tabList)
        Me.tabBankingAccounts.Controls.Add(Me.tabDetail)
        Me.tabBankingAccounts.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tabBankingAccounts.Location = New System.Drawing.Point(0, 59)
        Me.tabBankingAccounts.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.tabBankingAccounts.Multiline = true
        Me.tabBankingAccounts.Name = "tabBankingAccounts"
        Me.tabBankingAccounts.SelectedIndex = 0
        Me.tabBankingAccounts.Size = New System.Drawing.Size(1662, 1139)
        Me.tabBankingAccounts.TabIndex = 0
        '
        'tabList
        '
        Me.tabList.Controls.Add(Me.grdListBankingAccounts)
        Me.tabList.Location = New System.Drawing.Point(8, 40)
        Me.tabList.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.tabList.Name = "tabList"
        Me.tabList.Size = New System.Drawing.Size(1646, 1091)
        Me.tabList.TabIndex = 0
        Me.tabList.Text = "Lista"
        '
        'grdListBankingAccounts
        '
        Me.grdListBankingAccounts.CaptionText = "Cuentas"
        Me.grdListBankingAccounts.DataMember = ""
        Me.grdListBankingAccounts.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grdListBankingAccounts.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.grdListBankingAccounts.Location = New System.Drawing.Point(0, 0)
        Me.grdListBankingAccounts.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.grdListBankingAccounts.Name = "grdListBankingAccounts"
        Me.grdListBankingAccounts.PreferredColumnWidth = 200
        Me.grdListBankingAccounts.ReadOnly = true
        Me.grdListBankingAccounts.Size = New System.Drawing.Size(1646, 1091)
        Me.grdListBankingAccounts.TabIndex = 0
        Me.grdListBankingAccounts.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
        '
        'DataGridTableStyle1
        '
        Me.DataGridTableStyle1.DataGrid = Me.grdListBankingAccounts
        Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn8, Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn7, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3, Me.DataGridTextBoxColumn4, Me.DataGridTextBoxColumn5, Me.DataGridTextBoxColumn6, Me.DataGridBoolColumn1, Me.DataGridBoolColumn2, Me.DataGridTextBoxColumn9})
        Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.DataGridTableStyle1.ReadOnly = true
        '
        'DataGridTextBoxColumn8
        '
        Me.DataGridTextBoxColumn8.Format = ""
        Me.DataGridTextBoxColumn8.FormatInfo = Nothing
        Me.DataGridTextBoxColumn8.HeaderText = "Sucursal"
        Me.DataGridTextBoxColumn8.Width = 200
        '
        'DataGridTextBoxColumn1
        '
        Me.DataGridTextBoxColumn1.Format = ""
        Me.DataGridTextBoxColumn1.FormatInfo = Nothing
        Me.DataGridTextBoxColumn1.HeaderText = "Número"
        Me.DataGridTextBoxColumn1.Width = 75
        '
        'DataGridTextBoxColumn7
        '
        Me.DataGridTextBoxColumn7.Format = ""
        Me.DataGridTextBoxColumn7.FormatInfo = Nothing
        Me.DataGridTextBoxColumn7.HeaderText = "Banco"
        Me.DataGridTextBoxColumn7.Width = 125
        '
        'DataGridTextBoxColumn2
        '
        Me.DataGridTextBoxColumn2.Format = ""
        Me.DataGridTextBoxColumn2.FormatInfo = Nothing
        Me.DataGridTextBoxColumn2.Width = 0
        '
        'DataGridTextBoxColumn3
        '
        Me.DataGridTextBoxColumn3.Format = ""
        Me.DataGridTextBoxColumn3.FormatInfo = Nothing
        Me.DataGridTextBoxColumn3.HeaderText = "Descripción"
        Me.DataGridTextBoxColumn3.Width = 120
        '
        'DataGridTextBoxColumn4
        '
        Me.DataGridTextBoxColumn4.Format = ""
        Me.DataGridTextBoxColumn4.FormatInfo = Nothing
        Me.DataGridTextBoxColumn4.HeaderText = "Teléfono"
        Me.DataGridTextBoxColumn4.Width = 0
        '
        'DataGridTextBoxColumn5
        '
        Me.DataGridTextBoxColumn5.Format = ""
        Me.DataGridTextBoxColumn5.FormatInfo = Nothing
        Me.DataGridTextBoxColumn5.HeaderText = "Monto Apertura"
        Me.DataGridTextBoxColumn5.Width = 0
        '
        'DataGridTextBoxColumn6
        '
        Me.DataGridTextBoxColumn6.Format = ""
        Me.DataGridTextBoxColumn6.FormatInfo = Nothing
        Me.DataGridTextBoxColumn6.HeaderText = "Tipo"
        Me.DataGridTextBoxColumn6.Width = 75
        '
        'DataGridBoolColumn1
        '
        Me.DataGridBoolColumn1.Alignment = System.Windows.Forms.HorizontalAlignment.Center
        Me.DataGridBoolColumn1.HeaderText = "Cuenta por Defecto"
        Me.DataGridBoolColumn1.Width = 75
        '
        'DataGridBoolColumn2
        '
        Me.DataGridBoolColumn2.Alignment = System.Windows.Forms.HorizontalAlignment.Center
        Me.DataGridBoolColumn2.HeaderText = "Inactiva"
        Me.DataGridBoolColumn2.Width = 75
        '
        'DataGridTextBoxColumn9
        '
        Me.DataGridTextBoxColumn9.Format = ""
        Me.DataGridTextBoxColumn9.FormatInfo = Nothing
        Me.DataGridTextBoxColumn9.HeaderText = "AgencyBranchID"
        Me.DataGridTextBoxColumn9.Width = 0
        '
        'tabDetail
        '
        Me.tabDetail.Controls.Add(Me.GroupBox1)
        Me.tabDetail.Location = New System.Drawing.Point(8, 40)
        Me.tabDetail.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.tabDetail.Name = "tabDetail"
        Me.tabDetail.Size = New System.Drawing.Size(1646, 1091)
        Me.tabDetail.TabIndex = 1
        Me.tabDetail.Text = "Detalle"
        '
        'GroupBox1
        '
        Me.GroupBox1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom)  _
            Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.GroupBox1.Controls.Add(Me.chkInactive)
        Me.GroupBox1.Controls.Add(Me.chkConsecutivo)
        Me.GroupBox1.Controls.Add(Me.ChkVisibleInTransfer)
        Me.GroupBox1.Controls.Add(Me.cboBranch)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.txtBalance)
        Me.GroupBox1.Controls.Add(Me.lblBalance)
        Me.GroupBox1.Controls.Add(Me.chkDefaultBox)
        Me.GroupBox1.Controls.Add(Me.txtAccount)
        Me.GroupBox1.Controls.Add(Me.cmdSearchAccount)
        Me.GroupBox1.Controls.Add(Me.txtPhone)
        Me.GroupBox1.Controls.Add(Me.lblPhone)
        Me.GroupBox1.Controls.Add(Me.txtDescription)
        Me.GroupBox1.Controls.Add(Me.lblDescription)
        Me.GroupBox1.Controls.Add(Me.cboCity)
        Me.GroupBox1.Controls.Add(Me.lblCityID)
        Me.GroupBox1.Controls.Add(Me.chkClearingFile)
        Me.GroupBox1.Controls.Add(Me.cboCoin)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.txtAddress)
        Me.GroupBox1.Controls.Add(Me.lblAddress)
        Me.GroupBox1.Controls.Add(Me.lblPUCCode)
        Me.GroupBox1.Controls.Add(Me.dtpIssueDate)
        Me.GroupBox1.Controls.Add(Me.cboAccountType)
        Me.GroupBox1.Controls.Add(Me.cboBank)
        Me.GroupBox1.Controls.Add(Me.txtOpeningAmount)
        Me.GroupBox1.Controls.Add(Me.lblOpeningAmount)
        Me.GroupBox1.Controls.Add(Me.txtNumber)
        Me.GroupBox1.Controls.Add(Me.lblBank)
        Me.GroupBox1.Controls.Add(Me.lblNumber)
        Me.GroupBox1.Controls.Add(Me.lblIssueDate)
        Me.GroupBox1.Controls.Add(Me.lblAccountType)
        Me.GroupBox1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.GroupBox1.Location = New System.Drawing.Point(11, 6)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.GroupBox1.Size = New System.Drawing.Size(1441, 591)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = false
        '
        'chkInactive
        '
        Me.chkInactive.AutoSize = true
        Me.chkInactive.Location = New System.Drawing.Point(1159, 298)
        Me.chkInactive.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.chkInactive.Name = "chkInactive"
        Me.chkInactive.Size = New System.Drawing.Size(119, 30)
        Me.chkInactive.TabIndex = 10
        Me.chkInactive.Text = "Inactiva"
        Me.chkInactive.UseVisualStyleBackColor = true
        '
        'chkConsecutivo
        '
        Me.chkConsecutivo.Location = New System.Drawing.Point(960, 346)
        Me.chkConsecutivo.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.chkConsecutivo.Name = "chkConsecutivo"
        Me.chkConsecutivo.Size = New System.Drawing.Size(451, 60)
        Me.chkConsecutivo.TabIndex = 42
        Me.chkConsecutivo.Text = "Consecutivo de Egreso = No. cheque"
        Me.chkConsecutivo.Visible = false
        '
        'ChkVisibleInTransfer
        '
        Me.ChkVisibleInTransfer.Checked = true
        Me.ChkVisibleInTransfer.CheckState = System.Windows.Forms.CheckState.Checked
        Me.ChkVisibleInTransfer.Location = New System.Drawing.Point(33, 290)
        Me.ChkVisibleInTransfer.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.ChkVisibleInTransfer.Name = "ChkVisibleInTransfer"
        Me.ChkVisibleInTransfer.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.ChkVisibleInTransfer.Size = New System.Drawing.Size(306, 48)
        Me.ChkVisibleInTransfer.TabIndex = 10
        Me.ChkVisibleInTransfer.Text = "Visible en Transferencia"
        '
        'cboBranch
        '
        Me.cboBranch.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboBranch.Location = New System.Drawing.Point(264, 28)
        Me.cboBranch.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.cboBranch.Name = "cboBranch"
        Me.cboBranch.Size = New System.Drawing.Size(463, 34)
        Me.cboBranch.TabIndex = 0
        '
        'Label2
        '
        Me.Label2.AutoSize = true
        Me.Label2.Location = New System.Drawing.Point(26, 34)
        Me.Label2.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(86, 26)
        Me.Label2.TabIndex = 40
        Me.Label2.Text = "Oficina:"
        '
        'txtBalance
        '
        Me.txtBalance.Location = New System.Drawing.Point(1008, 186)
        Me.txtBalance.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.txtBalance.MaxLength = 20
        Me.txtBalance.Name = "txtBalance"
        Me.txtBalance.Size = New System.Drawing.Size(398, 32)
        Me.txtBalance.TabIndex = 7
        Me.txtBalance.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'lblBalance
        '
        Me.lblBalance.AutoSize = true
        Me.lblBalance.Location = New System.Drawing.Point(778, 192)
        Me.lblBalance.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.lblBalance.Name = "lblBalance"
        Me.lblBalance.Size = New System.Drawing.Size(74, 26)
        Me.lblBalance.TabIndex = 38
        Me.lblBalance.Text = "Saldo:"
        '
        'chkDefaultBox
        '
        Me.chkDefaultBox.Location = New System.Drawing.Point(501, 290)
        Me.chkDefaultBox.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.chkDefaultBox.Name = "chkDefaultBox"
        Me.chkDefaultBox.Size = New System.Drawing.Size(277, 48)
        Me.chkDefaultBox.TabIndex = 9
        Me.chkDefaultBox.Text = "Cuenta por defecto"
        '
        'txtAccount
        '
        Me.txtAccount.Enabled = false
        Me.txtAccount.Location = New System.Drawing.Point(342, 374)
        Me.txtAccount.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.txtAccount.Name = "txtAccount"
        Me.txtAccount.Size = New System.Drawing.Size(524, 32)
        Me.txtAccount.TabIndex = 11
        '
        'cmdSearchAccount
        '
        Me.cmdSearchAccount.Location = New System.Drawing.Point(884, 374)
        Me.cmdSearchAccount.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.cmdSearchAccount.Name = "cmdSearchAccount"
        Me.cmdSearchAccount.Size = New System.Drawing.Size(52, 40)
        Me.cmdSearchAccount.TabIndex = 14
        Me.cmdSearchAccount.Text = "..."
        '
        'txtPhone
        '
        Me.txtPhone.Location = New System.Drawing.Point(943, 82)
        Me.txtPhone.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.txtPhone.MaxLength = 50
        Me.txtPhone.Name = "txtPhone"
        Me.txtPhone.Size = New System.Drawing.Size(463, 32)
        Me.txtPhone.TabIndex = 3
        '
        'lblPhone
        '
        Me.lblPhone.AutoSize = true
        Me.lblPhone.Location = New System.Drawing.Point(778, 88)
        Me.lblPhone.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.lblPhone.Name = "lblPhone"
        Me.lblPhone.Size = New System.Drawing.Size(101, 26)
        Me.lblPhone.TabIndex = 30
        Me.lblPhone.Text = "Teléfono:"
        '
        'txtDescription
        '
        Me.txtDescription.Location = New System.Drawing.Point(264, 238)
        Me.txtDescription.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.txtDescription.MaxLength = 50
        Me.txtDescription.Name = "txtDescription"
        Me.txtDescription.Size = New System.Drawing.Size(1142, 32)
        Me.txtDescription.TabIndex = 8
        '
        'lblDescription
        '
        Me.lblDescription.AutoSize = true
        Me.lblDescription.Location = New System.Drawing.Point(26, 244)
        Me.lblDescription.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.lblDescription.Name = "lblDescription"
        Me.lblDescription.Size = New System.Drawing.Size(132, 26)
        Me.lblDescription.TabIndex = 28
        Me.lblDescription.Text = "Descripción:"
        '
        'cboCity
        '
        Me.cboCity.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboCity.Location = New System.Drawing.Point(984, 458)
        Me.cboCity.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.cboCity.Name = "cboCity"
        Me.cboCity.Size = New System.Drawing.Size(420, 34)
        Me.cboCity.TabIndex = 14
        '
        'lblCityID
        '
        Me.lblCityID.AutoSize = true
        Me.lblCityID.Location = New System.Drawing.Point(878, 464)
        Me.lblCityID.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.lblCityID.Name = "lblCityID"
        Me.lblCityID.Size = New System.Drawing.Size(87, 26)
        Me.lblCityID.TabIndex = 26
        Me.lblCityID.Text = "Ciudad:"
        '
        'chkClearingFile
        '
        Me.chkClearingFile.Location = New System.Drawing.Point(960, 398)
        Me.chkClearingFile.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.chkClearingFile.Name = "chkClearingFile"
        Me.chkClearingFile.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.chkClearingFile.Size = New System.Drawing.Size(306, 48)
        Me.chkClearingFile.TabIndex = 8
        Me.chkClearingFile.Text = "Archivo de Conciliación"
        Me.chkClearingFile.Visible = false
        '
        'cboCoin
        '
        Me.cboCoin.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboCoin.ItemHeight = 26
        Me.cboCoin.Location = New System.Drawing.Point(145, 458)
        Me.cboCoin.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.cboCoin.Name = "cboCoin"
        Me.cboCoin.Size = New System.Drawing.Size(266, 34)
        Me.cboCoin.TabIndex = 12
        '
        'Label1
        '
        Me.Label1.AutoSize = true
        Me.Label1.Location = New System.Drawing.Point(26, 464)
        Me.Label1.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(96, 26)
        Me.Label1.TabIndex = 23
        Me.Label1.Text = "Moneda:"
        '
        'txtAddress
        '
        Me.txtAddress.Location = New System.Drawing.Point(943, 30)
        Me.txtAddress.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.txtAddress.MaxLength = 50
        Me.txtAddress.Name = "txtAddress"
        Me.txtAddress.Size = New System.Drawing.Size(463, 32)
        Me.txtAddress.TabIndex = 1
        '
        'lblAddress
        '
        Me.lblAddress.AutoSize = true
        Me.lblAddress.Location = New System.Drawing.Point(778, 36)
        Me.lblAddress.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.lblAddress.Name = "lblAddress"
        Me.lblAddress.Size = New System.Drawing.Size(109, 26)
        Me.lblAddress.TabIndex = 21
        Me.lblAddress.Text = "Dirección:"
        '
        'lblPUCCode
        '
        Me.lblPUCCode.AutoSize = true
        Me.lblPUCCode.Location = New System.Drawing.Point(26, 380)
        Me.lblPUCCode.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.lblPUCCode.Name = "lblPUCCode"
        Me.lblPUCCode.Size = New System.Drawing.Size(286, 26)
        Me.lblPUCCode.TabIndex = 19
        Me.lblPUCCode.Text = "Código de Cuenta Contable:"
        '
        'dtpIssueDate
        '
        Me.dtpIssueDate.AllowDrop = true
        Me.dtpIssueDate.CustomFormat = ""
        Me.dtpIssueDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpIssueDate.Location = New System.Drawing.Point(264, 188)
        Me.dtpIssueDate.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.dtpIssueDate.Name = "dtpIssueDate"
        Me.dtpIssueDate.Size = New System.Drawing.Size(463, 32)
        Me.dtpIssueDate.TabIndex = 6
        Me.dtpIssueDate.Value = New Date(2007, 1, 10, 0, 0, 0, 0)
        '
        'cboAccountType
        '
        Me.cboAccountType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboAccountType.Location = New System.Drawing.Point(546, 458)
        Me.cboAccountType.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.cboAccountType.Name = "cboAccountType"
        Me.cboAccountType.Size = New System.Drawing.Size(266, 34)
        Me.cboAccountType.TabIndex = 13
        '
        'cboBank
        '
        Me.cboBank.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboBank.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.cboBank.Location = New System.Drawing.Point(264, 82)
        Me.cboBank.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.cboBank.Name = "cboBank"
        Me.cboBank.Size = New System.Drawing.Size(463, 34)
        Me.cboBank.TabIndex = 2
        '
        'txtOpeningAmount
        '
        Me.txtOpeningAmount.Location = New System.Drawing.Point(1008, 134)
        Me.txtOpeningAmount.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.txtOpeningAmount.MaxLength = 20
        Me.txtOpeningAmount.Name = "txtOpeningAmount"
        Me.txtOpeningAmount.Size = New System.Drawing.Size(398, 32)
        Me.txtOpeningAmount.TabIndex = 5
        Me.txtOpeningAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'lblOpeningAmount
        '
        Me.lblOpeningAmount.AutoSize = true
        Me.lblOpeningAmount.Location = New System.Drawing.Point(778, 142)
        Me.lblOpeningAmount.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.lblOpeningAmount.Name = "lblOpeningAmount"
        Me.lblOpeningAmount.Size = New System.Drawing.Size(136, 26)
        Me.lblOpeningAmount.TabIndex = 10
        Me.lblOpeningAmount.Text = "Saldo Inicial:"
        '
        'txtNumber
        '
        Me.txtNumber.Location = New System.Drawing.Point(264, 136)
        Me.txtNumber.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.txtNumber.MaxLength = 50
        Me.txtNumber.Name = "txtNumber"
        Me.txtNumber.Size = New System.Drawing.Size(463, 32)
        Me.txtNumber.TabIndex = 4
        '
        'lblBank
        '
        Me.lblBank.AutoSize = true
        Me.lblBank.Location = New System.Drawing.Point(26, 88)
        Me.lblBank.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.lblBank.Name = "lblBank"
        Me.lblBank.Size = New System.Drawing.Size(80, 26)
        Me.lblBank.TabIndex = 7
        Me.lblBank.Text = "Banco:"
        '
        'lblNumber
        '
        Me.lblNumber.AutoSize = true
        Me.lblNumber.Location = New System.Drawing.Point(26, 142)
        Me.lblNumber.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.lblNumber.Name = "lblNumber"
        Me.lblNumber.Size = New System.Drawing.Size(202, 26)
        Me.lblNumber.TabIndex = 6
        Me.lblNumber.Text = "Número de Cuenta:"
        '
        'lblIssueDate
        '
        Me.lblIssueDate.AutoSize = true
        Me.lblIssueDate.Location = New System.Drawing.Point(26, 200)
        Me.lblIssueDate.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.lblIssueDate.Name = "lblIssueDate"
        Me.lblIssueDate.Size = New System.Drawing.Size(221, 26)
        Me.lblIssueDate.TabIndex = 3
        Me.lblIssueDate.Text = "Fecha de Expedición:"
        '
        'lblAccountType
        '
        Me.lblAccountType.AutoSize = true
        Me.lblAccountType.Location = New System.Drawing.Point(466, 464)
        Me.lblAccountType.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.lblAccountType.Name = "lblAccountType"
        Me.lblAccountType.Size = New System.Drawing.Size(59, 26)
        Me.lblAccountType.TabIndex = 2
        Me.lblAccountType.Text = "Tipo:"
        '
        'frmBankingAccounts
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(13!, 26!)
        Me.Controls.Add(Me.tabBankingAccounts)
        Me.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.Name = "frmBankingAccounts"
        Me.Size = New System.Drawing.Size(1662, 1198)
        Me.Controls.SetChildIndex(Me.tabBankingAccounts, 0)
        Me.tabBankingAccounts.ResumeLayout(false)
        Me.tabList.ResumeLayout(false)
        CType(Me.grdListBankingAccounts,System.ComponentModel.ISupportInitialize).EndInit
        Me.tabDetail.ResumeLayout(false)
        Me.GroupBox1.ResumeLayout(false)
        Me.GroupBox1.PerformLayout
        Me.ResumeLayout(false)

End Sub

#End Region
        Private mintRowCount As Integer
        Private mintAccountID As Integer

        Private Sub frmBT_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Me.cboBranch.Enabled = False
            Call ListTravelAgencyBranches()

            Me.txtBalance.Text = 0.0
            Me.txtBalance.Enabled = False

            ' Requerimiento para el Facturador Amadeus Finance Billin Manager
            If gblnApplication = 1 Then
                chkClearingFile.Visible = False
            End If

            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)

            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)

            Call gTlbSaveToolBarState(Me.Name)
            Me.tabDetail.Enabled = False
            Call ListGrilla()
        End Sub
        Private Sub ListTravelAgencyBranches()
            Dim mTravelAgencyBranches As New Collection
            Dim dt As New DataTable
            Dim dr As DataRow
            Dim item As Object

            mTravelAgencyBranches = gcolTravelAgencyBranches

            dt.Columns.Add("Id")
            dt.Columns.Add("Name")

            For Each item In mTravelAgencyBranches
                dr = dt.NewRow
                dr.Item("Id") = item.Id
                dr.Item("Name") = item.Name
                dt.Rows.Add(dr)
            Next

            Me.cboBranch.DataSource = dt
            Me.cboBranch.ValueMember = "Id"
            Me.cboBranch.DisplayMember = "Name"
        End Sub

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                    Call gFirstitem(Me.grdListBankingAccounts)
                    Call EditItem()
                Case 1 'Anterior
                    Call gPrevItem(Me.grdListBankingAccounts)
                    Call EditItem()
                Case 2 'Siguiente
                    Call gNextItem(Me.grdListBankingAccounts, mintRowCount)
                    Call EditItem()
                Case 3 'Ultimo
                    Call gLastItem(Me.grdListBankingAccounts, mintRowCount)
                    Call EditItem()
                Case 4 'Buscar
                    Call Search()
                Case 5 'Nuevo
                    Call NewItem()
                Case 6 'Editar
                    Call EditItem()
                    Call gTlbDeActivateNavigation()

                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)

                    Call gTlbSaveToolBarState(Me.Name)

                    Me.tabDetail.Enabled = True
                    Me.tabBankingAccounts.SelectedTab = Me.tabDetail
                Case 7 'Grabar
                    Call SaveItem()
                Case 8 'Deshacer
                    Call gTlbActivateNavigation()

                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
                    'Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

                    Call gTlbSaveToolBarState(Me.Name)

                    Me.tabDetail.Enabled = False
                    Me.tabBankingAccounts.SelectedTab = Me.tabList
                Case 9 'Borrar
                    Call Delete()
                    Call ListGrilla()
                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub

        Private Sub NewItem()
            Me.cboBranch.SelectedValue = gintTravelAgencyBranchID
            Me.txtOpeningAmount.Text = 0.0
            RemoveHandler Me.tabBankingAccounts.SelectedIndexChanged, AddressOf tabBankingAccounts_SelectedIndexChanged
            Me.tabBankingAccounts.SelectedTab = Me.tabDetail
            AddHandler Me.tabBankingAccounts.SelectedIndexChanged, AddressOf tabBankingAccounts_SelectedIndexChanged

            Me.tabDetail.Enabled = True
            Me.txtOpeningAmount.Enabled = True

            gLoadComboBoxWithBasicTables("Banks", Me.cboBank)
            gLoadComboBoxWithBasicTables("BankAccountsTypes", Me.cboAccountType)

            Call ListCities()

            Call ListCoins()

            Me.txtAccount.Text = ""
            Me.txtAddress.Text = ""
            Me.txtDescription.Text = ""
            Me.txtNumber.Text = ""
            Me.txtOpeningAmount.Text = ""
            Me.txtPhone.Text = ""
            Me.cboAccountType.SelectedIndex = 0
            Me.cboBank.SelectedIndex = 0
            Me.cboCity.SelectedIndex = 0
            Me.cboCoin.SelectedIndex = 0
            Me.chkConsecutivo.Checked = False
            'Me.cboBank.Enabled = False
            'Me.txtNumber.Enabled = False

            Call gTlbDeActivateNavigation()

            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)

            Call gTlbSaveToolBarState(Me.Name)
            Me.txtBalance.Text = 0.0
        End Sub

        Private Sub Delete()
            Dim objTreasuryAccounts As New TreasuryAccounts.clsTreasuryAccounts

            Try
                objTreasuryAccounts.UdlFileName = gstrBackOfficeUDLName
                objTreasuryAccounts.BankID = Me.grdListBankingAccounts.Item(Me.grdListBankingAccounts.CurrentCell.RowNumber, 3)
                objTreasuryAccounts.Number = Me.grdListBankingAccounts.Item(Me.grdListBankingAccounts.CurrentCell.RowNumber, 1)
                objTreasuryAccounts.UdlFileName = gstrBackOfficeUDLName
                objTreasuryAccounts.Delete(gstrUsuario)
            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objTreasuryAccounts = Nothing
            End Try
        End Sub

        Private Sub EditItem()

            Me.txtOpeningAmount.Enabled = False
            gLoadComboBoxWithBasicTables("Banks", Me.cboBank)
            gLoadComboBoxWithBasicTables("BankAccountsTypes", Me.cboAccountType)

            Call ListCities()
            Call ListCoins()

            Dim objTreasuryAccounts As New TreasuryAccounts.clsTreasuryAccounts
            Try
                objTreasuryAccounts.UdlFileName = gstrBackOfficeUDLName
                objTreasuryAccounts.BankID = Me.grdListBankingAccounts.Item(Me.grdListBankingAccounts.CurrentCell.RowNumber, 3)
                objTreasuryAccounts.Number = Me.grdListBankingAccounts.Item(Me.grdListBankingAccounts.CurrentCell.RowNumber, 1)

                With objTreasuryAccounts
                    .Load()
                    objTreasuryAccounts.UdlFileName = gstrBackOfficeUDLName

                    Me.txtNumber.Text = objTreasuryAccounts.Number
                    Me.dtpIssueDate.Text = objTreasuryAccounts.OpeningDate
                    mintAccountID = objTreasuryAccounts.Account
                    Call Account()
                    Me.txtAddress.Text = objTreasuryAccounts.Address
                    Me.txtDescription.Text = objTreasuryAccounts.Description
                    Me.txtPhone.Text = objTreasuryAccounts.PhoneNumber
                    Me.chkClearingFile.Checked = CType(objTreasuryAccounts.ClearingFile, Boolean)
                    Me.txtOpeningAmount.Text = Format(objTreasuryAccounts.InitialAmount, "###,###,###,###.00")
                    Me.txtBalance.Text = Format(objTreasuryAccounts.Balance, "###,###,###,###.00")
                    Me.cboBank.SelectedValue = objTreasuryAccounts.BankID
                    Me.cboAccountType.SelectedValue = objTreasuryAccounts.BankAccountTypeID
                    Me.cboCity.SelectedValue = objTreasuryAccounts.CityIATACode
                    Me.ChkVisibleInTransfer.Checked = objTreasuryAccounts.VisibleInTransfer
                    Me.cboCoin.SelectedValue = objTreasuryAccounts.CoinIATACode
                    Me.chkDefaultBox.Checked = CType(objTreasuryAccounts.DefaultAccount, Boolean)
                    Me.cboBranch.SelectedValue = CInt(RTrim(LTrim(Me.grdListBankingAccounts.Item(Me.grdListBankingAccounts.CurrentCell.RowNumber, 10))))

                    If IsDBNull(objTreasuryAccounts.Consecutivo) Then
                        objTreasuryAccounts.Consecutivo = False
                    End If
                    Me.chkConsecutivo.Checked = objTreasuryAccounts.Consecutivo

                    If objTreasuryAccounts.BankAccountTypeID = 1 Or objTreasuryAccounts.BankAccountTypeID = 2 Then
                        Me.chkDefaultBox.Enabled = False
                    Else
                        Me.chkDefaultBox.Enabled = True
                    End If

                    If objTreasuryAccounts.Inactive Then
                        Me.chkInactive.Checked = True
                    Else
                        Me.chkInactive.Checked = False
                    End If


                    Me.cboBank.Enabled = False
                    Me.txtNumber.Enabled = False

                    If .HasMovements Then
                        dtpIssueDate.Enabled = False
                        cboCoin.Enabled = False
                        cboAccountType.Enabled = False
                    Else
                        dtpIssueDate.Enabled = True
                        cboCoin.Enabled = True
                        cboAccountType.Enabled = True
                    End If
                End With

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objTreasuryAccounts = Nothing
            End Try
        End Sub

        Private Function ValidateForm() As Boolean
            Dim blnVar As Boolean = True

            If Len(Me.txtNumber.Text) = 0 Then
                blnVar = False
                MsgBox("¡Digite el número de Cuenta!")
            End If

            If Len(Me.txtAccount.Text) = 0 Then
                blnVar = False
                MsgBox("¡Seleccione una cuenta!")
            End If

            If Len(Me.txtOpeningAmount.Text) = 0 Then
                blnVar = False
                MsgBox("¡Debe digital un valor inicial!")
            End If

            'If Me.cboAccountType.SelectedValue <> 3 And Me.chkDefaultBox.Checked = True Then
            '  blnVar = False
            '  MsgBox("¡No es un tipo de cuenta válido para ser cuenta de caja por defecto!")
            'End If
            Return blnVar
        End Function

        Private Sub SaveItem()
            Dim blnConfirmOk As Boolean
            blnConfirmOk = False

            If ValidateForm() = True Then
                Dim objTreasuryAccounts As New TreasuryAccounts.clsTreasuryAccounts
                Try
                    objTreasuryAccounts.UdlFileName = gstrBackOfficeUDLName
                    objTreasuryAccounts.Number = Me.txtNumber.Text
                    objTreasuryAccounts.OpeningDate = CType(Format(Me.dtpIssueDate.Value, "MM/dd/yyyy"), String)
                    objTreasuryAccounts.Account = mintAccountID
                    objTreasuryAccounts.Address = Me.txtAddress.Text
                    objTreasuryAccounts.Description = Me.txtDescription.Text
                    objTreasuryAccounts.PhoneNumber = Me.txtPhone.Text
                    objTreasuryAccounts.ClearingFile = Me.chkClearingFile.Checked
                    objTreasuryAccounts.InitialAmount = CType(Me.txtOpeningAmount.Text, Decimal)
                    objTreasuryAccounts.BankID = CType(Me.cboBank.SelectedValue, Integer)
                    objTreasuryAccounts.BankAccountTypeID = CType(Me.cboAccountType.SelectedValue, Integer)
                    objTreasuryAccounts.CityIATACode = Me.cboCity.SelectedValue
                    objTreasuryAccounts.CoinIATACode = Me.cboCoin.SelectedValue
                    objTreasuryAccounts.Balance = CDec(Me.txtBalance.Text)
                    objTreasuryAccounts.AgencyBranchID = gintTravelAgencyBranchID
                    objTreasuryAccounts.AgencyID = gintTravelAgencyID
                    objTreasuryAccounts.VisibleInTransfer = Me.ChkVisibleInTransfer.Checked
                    objTreasuryAccounts.ObservationID = 1
                    objTreasuryAccounts.Consecutivo = Me.chkConsecutivo.Checked

                    objTreasuryAccounts.DefaultAccount = Me.chkDefaultBox.CheckState

                    If Me.chkInactive.Checked Then
                        blnConfirmOk = MessageBox.Show("¿Esta seguro de desactivar esta cuenta?", "Cuentas Bancarias - Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                    End If

                    If blnConfirmOk = False And Me.chkInactive.Checked = True Then
                        Exit Sub
                    End If

                    If chkDefaultBox.Checked And Me.chkInactive.Checked Then
                        MessageBox.Show("La cuenta que intenta inactivar se encuentra configurada como 'Por Defecto'", "Cuentas Bancarias", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Exit Sub
                    End If

                    objTreasuryAccounts.Inactive = Me.chkInactive.Checked

                    If chkDefaultBox.Checked Then
                        If objTreasuryAccounts.ExistDefaultBankAccountType() Then
                            MessageBox.Show("Ya existe una cuenta configurada como 'Por Defecto' de este tipo y moenda para esta sucursal", "Cuentas Bancarias", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                            Exit Sub
                        End If
                    End If

                    objTreasuryAccounts.Save(gstrUsuario)
                    Call gTlbActivateNavigation()

                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

                    Call gTlbSaveToolBarState(Me.Name)

                    Call ListGrilla()

                    Me.tabDetail.Enabled = False
                    Me.tabBankingAccounts.SelectedTab = Me.tabList

                Catch ex As Exception
                    MessageBox.Show(ex.Message, Me.Text)
                Finally
                    objTreasuryAccounts = Nothing
                End Try
            End If
        End Sub

        Private Function ListGrilla()
            Dim objTreasuryAccounts As New TreasuryAccounts.clsTreasuryAccounts
            Dim dsDataSet As New DataSet

            Try
                objTreasuryAccounts.UdlFileName = gstrBackOfficeUDLName
                objTreasuryAccounts.ID = 0
                objTreasuryAccounts.AgencyBranchID = gintTravelAgencyBranchID

                dsDataSet = objTreasuryAccounts.ListADMIN

                mintRowCount = dsDataSet.Tables(0).Rows.Count - 1

                Me.grdListBankingAccounts.DataSource = dsDataSet.Tables(0)
                Me.grdListBankingAccounts.TableStyles(0).MappingName = dsDataSet.Tables(0).TableName
                Me.grdListBankingAccounts.TableStyles(0).GridColumnStyles(0).MappingName = "BranchName"
                Me.grdListBankingAccounts.TableStyles(0).GridColumnStyles(1).MappingName = "Number"
                Me.grdListBankingAccounts.TableStyles(0).GridColumnStyles(2).MappingName = "BankName"
                Me.grdListBankingAccounts.TableStyles(0).GridColumnStyles(3).MappingName = "BankID"
                Me.grdListBankingAccounts.TableStyles(0).GridColumnStyles(4).MappingName = "Description"
                Me.grdListBankingAccounts.TableStyles(0).GridColumnStyles(5).MappingName = "PhoneNumber"
                Me.grdListBankingAccounts.TableStyles(0).GridColumnStyles(6).MappingName = "InitialAmount"
                Me.grdListBankingAccounts.TableStyles(0).GridColumnStyles(7).MappingName = "Name"
                Me.grdListBankingAccounts.TableStyles(0).GridColumnStyles(8).MappingName = "DefaultAccount"
                Me.grdListBankingAccounts.TableStyles(0).GridColumnStyles(9).MappingName = "Inactive"
                Me.grdListBankingAccounts.TableStyles(0).GridColumnStyles(10).MappingName = "AgencyBranchID"

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objTreasuryAccounts = Nothing
            End Try
        End Function

        Function ListCoins()
            Dim objIATATable As New IATATables.clsIATATables
            Dim dsCities As New DataSet

            Try
                objIATATable.UdlFileName = gstrBackOfficeUDLName
                objIATATable.CountryIataCode = ""
                objIATATable.TableName = "Coin"
                objIATATable.Name = ""
                objIATATable.IataCode = ""
                objIATATable.CountryName = ""
                dsCities = objIATATable.List

                Me.cboCoin.DataSource = dsCities.Tables(0)
                Me.cboCoin.DisplayMember = "Name"
                Me.cboCoin.ValueMember = "IATACode"

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objIATATable = Nothing
            End Try
        End Function

        Function ListCities()
            Dim objCities As New Cities.clsCities
            Dim dsCities As New DataSet

            Try
                objCities.UdlFileName = gstrBackOfficeUDLName
                objCities.CountryIataCode = ""
                objCities.Name = ""
                objCities.IataCode = ""
                dsCities = objCities.List

                Me.cboCity.DataSource = dsCities.Tables(0)
                Me.cboCity.DisplayMember = "Name"
                Me.cboCity.ValueMember = "IATACode"

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objCities = Nothing
            End Try
        End Function

        Private Sub Search()
        End Sub

        Private Sub cmdSearchAccount_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSearchAccount.Click
            Dim objAccountSearch As New frmAccountsSearch
            Dim objAccount As Accounts.clsAccounts

            objAccountSearch.ShowDialog()

            If objAccountSearch.OK = True Then
                objAccount = objAccountSearch.Account

                mintAccountID = objAccount.ID
                Me.txtAccount.Text = objAccount.AccountCode
            End If

            objAccount = Nothing
            objAccountSearch = Nothing
        End Sub

        Private Sub Account()
            Dim objAccounts As New Accounts.clsAccounts
            Try
                With objAccounts
                    .UdlFileName = gstrBackOfficeUDLName
                    .ID = mintAccountID
                    .AccountCode = ""
                    .Load()

                    Me.txtAccount.Text = .AccountCode
                End With

            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

            Finally
                objAccounts = Nothing
            End Try
        End Sub

        Private Sub tabBankingAccounts_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles tabBankingAccounts.SelectedIndexChanged
            If tabBankingAccounts.SelectedTab Is Me.tabDetail Then
                If Me.grdListBankingAccounts.DataSource.Rows.Count > 0 Then
                    Call EditItem()
                End If
            End If
        End Sub

        Private Sub txtOpeningAmount_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtOpeningAmount.KeyPress
            'Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
            'KeyAscii = CShort(gSingleNumbers(KeyAscii))
            'If KeyAscii = 0 Then
            '  e.Handled = True
            'Else
            '  If Len(Me.txtOpeningAmount.Text) > 0 Then
            '    Me.txtOpeningAmount.Text = Format(CDec(Me.txtOpeningAmount.Text), "###,###,##0.00")
            '  End If
            'End If
        End Sub

        Private Sub txtOpeningAmount_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtOpeningAmount.TextChanged
        End Sub

        Private Sub txtOpeningAmount_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtOpeningAmount.LostFocus
            Dim Inicial As Integer
            Inicial = txtOpeningAmount.Text
            txtOpeningAmount.Text = Format(Inicial, "###,###,###.00")
        End Sub

    End Class
End Namespace


