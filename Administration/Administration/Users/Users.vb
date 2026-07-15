Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Administration
    Public Class frmUsers
        'Inherits IntegraMenuUserC.IntegraForm
        Inherits IntegraMenuUserC.ucIntegraBase
#Region " Windows Form Designer generated code "

        Public Sub New()
            MyBase.New()
            InitializeComponent()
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
        Friend WithEvents tabSupplier As System.Windows.Forms.TabControl
        Friend WithEvents tabList As System.Windows.Forms.TabPage
        Friend WithEvents tabDetails As System.Windows.Forms.TabPage
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn6 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents lblFirstName As IntegraMenuUserC.uscLabel
        Friend WithEvents txtFirstName As System.Windows.Forms.TextBox
        Friend WithEvents txtLastName As System.Windows.Forms.TextBox
        Friend WithEvents lblLastName As IntegraMenuUserC.uscLabel
        Friend WithEvents lblIdentificationNumber As IntegraMenuUserC.uscLabel
        Friend WithEvents txtIdentificationNumber As System.Windows.Forms.TextBox
        Friend WithEvents txtLogin As System.Windows.Forms.TextBox
        Friend WithEvents lblLogin As IntegraMenuUserC.uscLabel
        Friend WithEvents lblPassword As IntegraMenuUserC.uscLabel
        Friend WithEvents txtPassword As System.Windows.Forms.TextBox
        Friend WithEvents lblDocumentType As IntegraMenuUserC.uscLabel
        Friend WithEvents cboListDocumentype As System.Windows.Forms.ComboBox
        Friend WithEvents lblRole As IntegraMenuUserC.uscLabel
        Friend WithEvents lstTravelAgencyBranches As System.Windows.Forms.ListBox
        Friend WithEvents lblTravelAgencyBranch As IntegraMenuUserC.uscLabel
        Friend WithEvents grdListUsers As System.Windows.Forms.DataGrid
        Friend WithEvents lstUserTravelAgencyBranches As System.Windows.Forms.ListBox
        Friend WithEvents cmdAllTravelAgencies As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdDeleteTravelAgency As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdDeleteAllTravelAgencies As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdAddTravelAgency As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdAddAllRoles As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdDeleteRole As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdDeleteAllRoles As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdAddRole As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents lstListRoles As System.Windows.Forms.ListBox
        Friend WithEvents lstListUserRolesID As System.Windows.Forms.ListBox
        Friend WithEvents chkActivo As System.Windows.Forms.CheckBox
        Friend WithEvents DataGridBoolColumn1 As System.Windows.Forms.DataGridBoolColumn
        Friend WithEvents DataGridBoolColumn2 As System.Windows.Forms.DataGridBoolColumn
        Friend WithEvents chkBloqueado As System.Windows.Forms.CheckBox
        Friend WithEvents DataGridTextBoxColumn4 As System.Windows.Forms.DataGridTextBoxColumn
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmUsers))
        Me.tabSupplier = New System.Windows.Forms.TabControl()
        Me.tabList = New System.Windows.Forms.TabPage()
        Me.grdListUsers = New System.Windows.Forms.DataGrid()
        Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
        Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn6 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridBoolColumn1 = New System.Windows.Forms.DataGridBoolColumn()
        Me.DataGridBoolColumn2 = New System.Windows.Forms.DataGridBoolColumn()
        Me.tabDetails = New System.Windows.Forms.TabPage()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.chkBloqueado = New System.Windows.Forms.CheckBox()
        Me.chkActivo = New System.Windows.Forms.CheckBox()
        Me.cmdAddAllRoles = New IntegraMenuUserC.uscIntegraBoton()
        Me.cmdDeleteRole = New IntegraMenuUserC.uscIntegraBoton()
        Me.cmdDeleteAllRoles = New IntegraMenuUserC.uscIntegraBoton()
        Me.cmdAddRole = New IntegraMenuUserC.uscIntegraBoton()
        Me.lstListUserRolesID = New System.Windows.Forms.ListBox()
        Me.lstListRoles = New System.Windows.Forms.ListBox()
        Me.cmdAllTravelAgencies = New IntegraMenuUserC.uscIntegraBoton()
        Me.cmdDeleteTravelAgency = New IntegraMenuUserC.uscIntegraBoton()
        Me.cmdDeleteAllTravelAgencies = New IntegraMenuUserC.uscIntegraBoton()
        Me.cmdAddTravelAgency = New IntegraMenuUserC.uscIntegraBoton()
        Me.lstUserTravelAgencyBranches = New System.Windows.Forms.ListBox()
        Me.lblTravelAgencyBranch = New IntegraMenuUserC.uscLabel()
        Me.lstTravelAgencyBranches = New System.Windows.Forms.ListBox()
        Me.lblRole = New IntegraMenuUserC.uscLabel()
        Me.cboListDocumentype = New System.Windows.Forms.ComboBox()
        Me.lblDocumentType = New IntegraMenuUserC.uscLabel()
        Me.txtPassword = New System.Windows.Forms.TextBox()
        Me.lblPassword = New IntegraMenuUserC.uscLabel()
        Me.txtLogin = New System.Windows.Forms.TextBox()
        Me.lblLogin = New IntegraMenuUserC.uscLabel()
        Me.txtIdentificationNumber = New System.Windows.Forms.TextBox()
        Me.lblIdentificationNumber = New IntegraMenuUserC.uscLabel()
        Me.txtLastName = New System.Windows.Forms.TextBox()
        Me.lblLastName = New IntegraMenuUserC.uscLabel()
        Me.txtFirstName = New System.Windows.Forms.TextBox()
        Me.lblFirstName = New IntegraMenuUserC.uscLabel()
        Me.tabSupplier.SuspendLayout
        Me.tabList.SuspendLayout
        CType(Me.grdListUsers,System.ComponentModel.ISupportInitialize).BeginInit
        Me.tabDetails.SuspendLayout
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
        'tabSupplier
        '
        Me.tabSupplier.Controls.Add(Me.tabList)
        Me.tabSupplier.Controls.Add(Me.tabDetails)
        Me.tabSupplier.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tabSupplier.Location = New System.Drawing.Point(0, 59)
        Me.tabSupplier.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.tabSupplier.Multiline = true
        Me.tabSupplier.Name = "tabSupplier"
        Me.tabSupplier.SelectedIndex = 0
        Me.tabSupplier.Size = New System.Drawing.Size(1840, 1211)
        Me.tabSupplier.TabIndex = 0
        '
        'tabList
        '
        Me.tabList.Controls.Add(Me.grdListUsers)
        Me.tabList.Location = New System.Drawing.Point(8, 40)
        Me.tabList.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.tabList.Name = "tabList"
        Me.tabList.Size = New System.Drawing.Size(1824, 1163)
        Me.tabList.TabIndex = 0
        Me.tabList.Text = "Lista"
        '
        'grdListUsers
        '
        Me.grdListUsers.DataMember = ""
        Me.grdListUsers.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grdListUsers.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.grdListUsers.Location = New System.Drawing.Point(0, 0)
        Me.grdListUsers.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.grdListUsers.Name = "grdListUsers"
        Me.grdListUsers.ReadOnly = true
        Me.grdListUsers.Size = New System.Drawing.Size(1824, 1163)
        Me.grdListUsers.TabIndex = 0
        Me.grdListUsers.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
        '
        'DataGridTableStyle1
        '
        Me.DataGridTableStyle1.DataGrid = Me.grdListUsers
        Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn6, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3, Me.DataGridTextBoxColumn4, Me.DataGridBoolColumn1, Me.DataGridBoolColumn2})
        Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.DataGridTableStyle1.ReadOnly = true
        '
        'DataGridTextBoxColumn1
        '
        Me.DataGridTextBoxColumn1.Format = ""
        Me.DataGridTextBoxColumn1.FormatInfo = Nothing
        Me.DataGridTextBoxColumn1.Width = 0
        '
        'DataGridTextBoxColumn6
        '
        Me.DataGridTextBoxColumn6.Format = ""
        Me.DataGridTextBoxColumn6.FormatInfo = Nothing
        Me.DataGridTextBoxColumn6.Width = 0
        '
        'DataGridTextBoxColumn2
        '
        Me.DataGridTextBoxColumn2.Format = ""
        Me.DataGridTextBoxColumn2.FormatInfo = Nothing
        Me.DataGridTextBoxColumn2.HeaderText = "Nombre"
        Me.DataGridTextBoxColumn2.Width = 150
        '
        'DataGridTextBoxColumn3
        '
        Me.DataGridTextBoxColumn3.Format = ""
        Me.DataGridTextBoxColumn3.FormatInfo = Nothing
        Me.DataGridTextBoxColumn3.HeaderText = "Apellido"
        Me.DataGridTextBoxColumn3.Width = 150
        '
        'DataGridTextBoxColumn4
        '
        Me.DataGridTextBoxColumn4.Format = ""
        Me.DataGridTextBoxColumn4.FormatInfo = Nothing
        Me.DataGridTextBoxColumn4.Width = 0
        '
        'DataGridBoolColumn1
        '
        Me.DataGridBoolColumn1.HeaderText = "Activo"
        Me.DataGridBoolColumn1.Width = 75
        '
        'DataGridBoolColumn2
        '
        Me.DataGridBoolColumn2.HeaderText = "Bloqueado"
        Me.DataGridBoolColumn2.Width = 75
        '
        'tabDetails
        '
        Me.tabDetails.Controls.Add(Me.GroupBox1)
        Me.tabDetails.Location = New System.Drawing.Point(8, 40)
        Me.tabDetails.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.tabDetails.Name = "tabDetails"
        Me.tabDetails.Size = New System.Drawing.Size(1824, 1163)
        Me.tabDetails.TabIndex = 1
        Me.tabDetails.Text = "Detalles"
        '
        'GroupBox1
        '
        Me.GroupBox1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom)  _
            Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.GroupBox1.Controls.Add(Me.chkBloqueado)
        Me.GroupBox1.Controls.Add(Me.chkActivo)
        Me.GroupBox1.Controls.Add(Me.cmdAddAllRoles)
        Me.GroupBox1.Controls.Add(Me.cmdDeleteRole)
        Me.GroupBox1.Controls.Add(Me.cmdDeleteAllRoles)
        Me.GroupBox1.Controls.Add(Me.cmdAddRole)
        Me.GroupBox1.Controls.Add(Me.lstListUserRolesID)
        Me.GroupBox1.Controls.Add(Me.lstListRoles)
        Me.GroupBox1.Controls.Add(Me.cmdAllTravelAgencies)
        Me.GroupBox1.Controls.Add(Me.cmdDeleteTravelAgency)
        Me.GroupBox1.Controls.Add(Me.cmdDeleteAllTravelAgencies)
        Me.GroupBox1.Controls.Add(Me.cmdAddTravelAgency)
        Me.GroupBox1.Controls.Add(Me.lstUserTravelAgencyBranches)
        Me.GroupBox1.Controls.Add(Me.lblTravelAgencyBranch)
        Me.GroupBox1.Controls.Add(Me.lstTravelAgencyBranches)
        Me.GroupBox1.Controls.Add(Me.lblRole)
        Me.GroupBox1.Controls.Add(Me.cboListDocumentype)
        Me.GroupBox1.Controls.Add(Me.lblDocumentType)
        Me.GroupBox1.Controls.Add(Me.txtPassword)
        Me.GroupBox1.Controls.Add(Me.lblPassword)
        Me.GroupBox1.Controls.Add(Me.txtLogin)
        Me.GroupBox1.Controls.Add(Me.lblLogin)
        Me.GroupBox1.Controls.Add(Me.txtIdentificationNumber)
        Me.GroupBox1.Controls.Add(Me.lblIdentificationNumber)
        Me.GroupBox1.Controls.Add(Me.txtLastName)
        Me.GroupBox1.Controls.Add(Me.lblLastName)
        Me.GroupBox1.Controls.Add(Me.txtFirstName)
        Me.GroupBox1.Controls.Add(Me.lblFirstName)
        Me.GroupBox1.Location = New System.Drawing.Point(7, 4)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.GroupBox1.Size = New System.Drawing.Size(1816, 1095)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = false
        '
        'chkBloqueado
        '
        Me.chkBloqueado.AutoSize = true
        Me.chkBloqueado.Location = New System.Drawing.Point(43, 698)
        Me.chkBloqueado.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.chkBloqueado.Name = "chkBloqueado"
        Me.chkBloqueado.Size = New System.Drawing.Size(148, 30)
        Me.chkBloqueado.TabIndex = 28
        Me.chkBloqueado.Text = "Bloqueado"
        Me.chkBloqueado.UseVisualStyleBackColor = true
        '
        'chkActivo
        '
        Me.chkActivo.AutoSize = true
        Me.chkActivo.Location = New System.Drawing.Point(43, 744)
        Me.chkActivo.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.chkActivo.Name = "chkActivo"
        Me.chkActivo.Size = New System.Drawing.Size(104, 30)
        Me.chkActivo.TabIndex = 27
        Me.chkActivo.Text = "Activo"
        Me.chkActivo.UseVisualStyleBackColor = true
        '
        'cmdAddAllRoles
        '
        Me.cmdAddAllRoles.Location = New System.Drawing.Point(780, 290)
        Me.cmdAddAllRoles.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.cmdAddAllRoles.Name = "cmdAddAllRoles"
        Me.cmdAddAllRoles.Size = New System.Drawing.Size(69, 42)
        Me.cmdAddAllRoles.TabIndex = 26
        Me.cmdAddAllRoles.Text = ">>"
        '
        'cmdDeleteRole
        '
        Me.cmdDeleteRole.Location = New System.Drawing.Point(780, 336)
        Me.cmdDeleteRole.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.cmdDeleteRole.Name = "cmdDeleteRole"
        Me.cmdDeleteRole.Size = New System.Drawing.Size(69, 42)
        Me.cmdDeleteRole.TabIndex = 25
        Me.cmdDeleteRole.Text = "<"
        '
        'cmdDeleteAllRoles
        '
        Me.cmdDeleteAllRoles.Location = New System.Drawing.Point(780, 380)
        Me.cmdDeleteAllRoles.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.cmdDeleteAllRoles.Name = "cmdDeleteAllRoles"
        Me.cmdDeleteAllRoles.Size = New System.Drawing.Size(69, 42)
        Me.cmdDeleteAllRoles.TabIndex = 24
        Me.cmdDeleteAllRoles.Text = "<<"
        '
        'cmdAddRole
        '
        Me.cmdAddRole.Location = New System.Drawing.Point(780, 246)
        Me.cmdAddRole.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.cmdAddRole.Name = "cmdAddRole"
        Me.cmdAddRole.Size = New System.Drawing.Size(69, 42)
        Me.cmdAddRole.TabIndex = 23
        Me.cmdAddRole.Text = ">"
        '
        'lstListUserRolesID
        '
        Me.lstListUserRolesID.ItemHeight = 26
        Me.lstListUserRolesID.Location = New System.Drawing.Point(901, 252)
        Me.lstListUserRolesID.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.lstListUserRolesID.Name = "lstListUserRolesID"
        Me.lstListUserRolesID.ScrollAlwaysVisible = true
        Me.lstListUserRolesID.Size = New System.Drawing.Size(411, 160)
        Me.lstListUserRolesID.TabIndex = 7
        '
        'lstListRoles
        '
        Me.lstListRoles.ItemHeight = 26
        Me.lstListRoles.Location = New System.Drawing.Point(312, 252)
        Me.lstListRoles.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.lstListRoles.Name = "lstListRoles"
        Me.lstListRoles.ScrollAlwaysVisible = true
        Me.lstListRoles.Size = New System.Drawing.Size(411, 160)
        Me.lstListRoles.TabIndex = 6
        '
        'cmdAllTravelAgencies
        '
        Me.cmdAllTravelAgencies.Location = New System.Drawing.Point(780, 490)
        Me.cmdAllTravelAgencies.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.cmdAllTravelAgencies.Name = "cmdAllTravelAgencies"
        Me.cmdAllTravelAgencies.Size = New System.Drawing.Size(69, 42)
        Me.cmdAllTravelAgencies.TabIndex = 20
        Me.cmdAllTravelAgencies.Text = ">>"
        '
        'cmdDeleteTravelAgency
        '
        Me.cmdDeleteTravelAgency.Location = New System.Drawing.Point(780, 534)
        Me.cmdDeleteTravelAgency.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.cmdDeleteTravelAgency.Name = "cmdDeleteTravelAgency"
        Me.cmdDeleteTravelAgency.Size = New System.Drawing.Size(69, 42)
        Me.cmdDeleteTravelAgency.TabIndex = 19
        Me.cmdDeleteTravelAgency.Text = "<"
        '
        'cmdDeleteAllTravelAgencies
        '
        Me.cmdDeleteAllTravelAgencies.Location = New System.Drawing.Point(780, 580)
        Me.cmdDeleteAllTravelAgencies.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.cmdDeleteAllTravelAgencies.Name = "cmdDeleteAllTravelAgencies"
        Me.cmdDeleteAllTravelAgencies.Size = New System.Drawing.Size(69, 42)
        Me.cmdDeleteAllTravelAgencies.TabIndex = 18
        Me.cmdDeleteAllTravelAgencies.Text = "<<"
        '
        'cmdAddTravelAgency
        '
        Me.cmdAddTravelAgency.Location = New System.Drawing.Point(780, 446)
        Me.cmdAddTravelAgency.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.cmdAddTravelAgency.Name = "cmdAddTravelAgency"
        Me.cmdAddTravelAgency.Size = New System.Drawing.Size(69, 42)
        Me.cmdAddTravelAgency.TabIndex = 17
        Me.cmdAddTravelAgency.Text = ">"
        '
        'lstUserTravelAgencyBranches
        '
        Me.lstUserTravelAgencyBranches.ItemHeight = 26
        Me.lstUserTravelAgencyBranches.Location = New System.Drawing.Point(901, 490)
        Me.lstUserTravelAgencyBranches.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.lstUserTravelAgencyBranches.Name = "lstUserTravelAgencyBranches"
        Me.lstUserTravelAgencyBranches.ScrollAlwaysVisible = true
        Me.lstUserTravelAgencyBranches.Size = New System.Drawing.Size(411, 160)
        Me.lstUserTravelAgencyBranches.TabIndex = 9
        '
        'lblTravelAgencyBranch
        '
        Me.lblTravelAgencyBranch.AutoSize = true
        Me.lblTravelAgencyBranch.Location = New System.Drawing.Point(306, 458)
        Me.lblTravelAgencyBranch.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.lblTravelAgencyBranch.Name = "lblTravelAgencyBranch"
        Me.lblTravelAgencyBranch.Size = New System.Drawing.Size(120, 26)
        Me.lblTravelAgencyBranch.TabIndex = 15
        Me.lblTravelAgencyBranch.Text = "Sucursales"
        '
        'lstTravelAgencyBranches
        '
        Me.lstTravelAgencyBranches.ItemHeight = 26
        Me.lstTravelAgencyBranches.Location = New System.Drawing.Point(312, 490)
        Me.lstTravelAgencyBranches.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.lstTravelAgencyBranches.Name = "lstTravelAgencyBranches"
        Me.lstTravelAgencyBranches.ScrollAlwaysVisible = true
        Me.lstTravelAgencyBranches.Size = New System.Drawing.Size(411, 160)
        Me.lstTravelAgencyBranches.TabIndex = 8
        '
        'lblRole
        '
        Me.lblRole.AutoSize = true
        Me.lblRole.Location = New System.Drawing.Point(306, 220)
        Me.lblRole.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.lblRole.Name = "lblRole"
        Me.lblRole.Size = New System.Drawing.Size(57, 26)
        Me.lblRole.TabIndex = 12
        Me.lblRole.Text = "Role"
        '
        'cboListDocumentype
        '
        Me.cboListDocumentype.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboListDocumentype.Location = New System.Drawing.Point(312, 96)
        Me.cboListDocumentype.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.cboListDocumentype.Name = "cboListDocumentype"
        Me.cboListDocumentype.Size = New System.Drawing.Size(411, 34)
        Me.cboListDocumentype.TabIndex = 1
        '
        'lblDocumentType
        '
        Me.lblDocumentType.AutoSize = true
        Me.lblDocumentType.Location = New System.Drawing.Point(37, 102)
        Me.lblDocumentType.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.lblDocumentType.Name = "lblDocumentType"
        Me.lblDocumentType.Size = New System.Drawing.Size(201, 26)
        Me.lblDocumentType.TabIndex = 10
        Me.lblDocumentType.Text = "Tipo de Documento"
        '
        'txtPassword
        '
        Me.txtPassword.Location = New System.Drawing.Point(936, 148)
        Me.txtPassword.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.txtPassword.MaxLength = 16
        Me.txtPassword.Name = "txtPassword"
        Me.txtPassword.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtPassword.Size = New System.Drawing.Size(377, 32)
        Me.txtPassword.TabIndex = 5
        '
        'lblPassword
        '
        Me.lblPassword.AutoSize = true
        Me.lblPassword.Location = New System.Drawing.Point(797, 154)
        Me.lblPassword.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.lblPassword.Name = "lblPassword"
        Me.lblPassword.Size = New System.Drawing.Size(124, 26)
        Me.lblPassword.TabIndex = 8
        Me.lblPassword.Text = "Contraseña"
        '
        'txtLogin
        '
        Me.txtLogin.Location = New System.Drawing.Point(936, 96)
        Me.txtLogin.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.txtLogin.Name = "txtLogin"
        Me.txtLogin.Size = New System.Drawing.Size(377, 32)
        Me.txtLogin.TabIndex = 4
        '
        'lblLogin
        '
        Me.lblLogin.AutoSize = true
        Me.lblLogin.Location = New System.Drawing.Point(797, 102)
        Me.lblLogin.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.lblLogin.Name = "lblLogin"
        Me.lblLogin.Size = New System.Drawing.Size(87, 26)
        Me.lblLogin.TabIndex = 6
        Me.lblLogin.Text = "Usuario"
        '
        'txtIdentificationNumber
        '
        Me.txtIdentificationNumber.Location = New System.Drawing.Point(312, 150)
        Me.txtIdentificationNumber.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.txtIdentificationNumber.Name = "txtIdentificationNumber"
        Me.txtIdentificationNumber.Size = New System.Drawing.Size(411, 32)
        Me.txtIdentificationNumber.TabIndex = 2
        '
        'lblIdentificationNumber
        '
        Me.lblIdentificationNumber.AutoSize = true
        Me.lblIdentificationNumber.Location = New System.Drawing.Point(37, 156)
        Me.lblIdentificationNumber.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.lblIdentificationNumber.Name = "lblIdentificationNumber"
        Me.lblIdentificationNumber.Size = New System.Drawing.Size(253, 26)
        Me.lblIdentificationNumber.TabIndex = 4
        Me.lblIdentificationNumber.Text = "Numero de Identificación"
        '
        'txtLastName
        '
        Me.txtLastName.Location = New System.Drawing.Point(936, 44)
        Me.txtLastName.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.txtLastName.Name = "txtLastName"
        Me.txtLastName.Size = New System.Drawing.Size(377, 32)
        Me.txtLastName.TabIndex = 3
        '
        'lblLastName
        '
        Me.lblLastName.AutoSize = true
        Me.lblLastName.Location = New System.Drawing.Point(797, 50)
        Me.lblLastName.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.lblLastName.Name = "lblLastName"
        Me.lblLastName.Size = New System.Drawing.Size(90, 26)
        Me.lblLastName.TabIndex = 2
        Me.lblLastName.Text = "Apellido"
        '
        'txtFirstName
        '
        Me.txtFirstName.Location = New System.Drawing.Point(312, 44)
        Me.txtFirstName.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.txtFirstName.Name = "txtFirstName"
        Me.txtFirstName.Size = New System.Drawing.Size(411, 32)
        Me.txtFirstName.TabIndex = 0
        '
        'lblFirstName
        '
        Me.lblFirstName.AutoSize = true
        Me.lblFirstName.Location = New System.Drawing.Point(37, 50)
        Me.lblFirstName.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.lblFirstName.Name = "lblFirstName"
        Me.lblFirstName.Size = New System.Drawing.Size(90, 26)
        Me.lblFirstName.TabIndex = 0
        Me.lblFirstName.Text = "Nombre"
        '
        'frmUsers
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(13!, 26!)
        Me.Controls.Add(Me.tabSupplier)
        Me.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.Name = "frmUsers"
        Me.Size = New System.Drawing.Size(1840, 1270)
        Me.Controls.SetChildIndex(Me.tabSupplier, 0)
        Me.tabSupplier.ResumeLayout(false)
        Me.tabList.ResumeLayout(false)
        CType(Me.grdListUsers,System.ComponentModel.ISupportInitialize).EndInit
        Me.tabDetails.ResumeLayout(false)
        Me.GroupBox1.ResumeLayout(false)
        Me.GroupBox1.PerformLayout
        Me.ResumeLayout(false)

End Sub

#End Region

#Region "Variables"
        Private mintUserID As Integer
        Private mintRowCount As Integer
        Private EditUser As Integer
        Private mdsTravelAgencyBranches As DataSet
        Private mdsRoles As DataSet
        Public Event Desechar(ByVal TagID As Integer)
#End Region

        Private Sub frmSuppliers_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)

            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)


            Call gTlbSaveToolBarState(Me.Name)

            Me.tabDetails.Enabled = False

            Call mLoadListUser()
        End Sub

        Private Sub mLoadListUser()
            Dim objUser As Users.clsUsers
            Dim dsListUsers As DataSet

            Try
                objUser = New Users.clsUsers

                With objUser
                    .UdlFileName = gstrAutheticationUDLName
                    .RoleID = 0
                    .TravelAgencyBranchID = gintTravelAgencyBranchID
                    dsListUsers = .List
                End With

                mintRowCount = dsListUsers.Tables(0).Rows.Count - 1

                Me.grdListUsers.DataSource = dsListUsers.Tables(0)
                Me.grdListUsers.TableStyles(0).MappingName = dsListUsers.Tables(0).TableName
                Me.grdListUsers.TableStyles(0).GridColumnStyles(0).MappingName = "CodeUser"
                Me.grdListUsers.TableStyles(0).GridColumnStyles(1).MappingName = "IdNumber"
                Me.grdListUsers.TableStyles(0).GridColumnStyles(2).MappingName = "FirstName"
                Me.grdListUsers.TableStyles(0).GridColumnStyles(3).MappingName = "LastName"
                Me.grdListUsers.TableStyles(0).GridColumnStyles(4).MappingName = "Login"
                Me.grdListUsers.TableStyles(0).GridColumnStyles(5).MappingName = "Activo"
                Me.grdListUsers.TableStyles(0).GridColumnStyles(6).MappingName = "Bloqueado"

            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

            Finally
                objUser = Nothing
            End Try
        End Sub

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                    Call gFirstitem(Me.grdListUsers)
                    Call EditItem()
                Case 1 'Anterior
                    Call gPrevItem(Me.grdListUsers)
                    Call EditItem()
                Case 2 'Siguiente
                    Call gNextItem(Me.grdListUsers, mintRowCount)
                    Call EditItem()
                Case 3 'Ultimo
                    Call gLastItem(Me.grdListUsers, mintRowCount)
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
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)

                    Call gTlbSaveToolBarState(Me.Name)

                    Me.tabDetails.Enabled = True

                    Me.tabSupplier.SelectedTab = Me.tabDetails
                Case 7 'Grabar
                    Call SaveItem()
                Case 8 'Deshacer
                    Call gTlbActivateNavigation()

                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

                    Call gTlbSaveToolBarState(Me.Name)

                    Me.tabDetails.Enabled = False
                    Me.tabSupplier.SelectedTab = Me.tabList
                Case 9 'Borrar
                    Call DeleteItem()
                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub

        Private Sub NewItem()
            Me.tabDetails.Enabled = True
            Me.tabSupplier.SelectedTab = Me.tabDetails

            Call mListRoles()
            Call mListIDType()
            Call mListTravelAgencyBranches()
            EditUser = 0
            mintUserID = 0
            Me.lblPassword.Visible = True
            Me.txtPassword.Visible = True
            Me.txtFirstName.Text = ""
            Me.txtLastName.Text = ""
            Me.txtIdentificationNumber.Text = ""
            Me.txtLogin.Text = ""
            Me.txtPassword.Text = ""
            Me.chkActivo.Checked = True
            Me.cboListDocumentype.SelectedIndex = 0
            Me.lstListRoles.SelectedIndex = 0
            Me.lstListUserRolesID.Items.Clear()
            Me.lstUserTravelAgencyBranches.Items.Clear()

            Call gTlbDeActivateNavigation()

            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)

            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)

            Call gTlbSaveToolBarState(Me.Name)
        End Sub

        Private Sub EditItem()
            Dim objUser As New Users.clsUsers
            Dim intIndex As Integer
            Dim intIndex1 As Integer
            Dim strPassawordEncry As String
            Dim objpUser As New PUser.clsUser
            Dim objRow As System.Data.DataRowView

            mintUserID = Me.grdListUsers.Item(Me.grdListUsers.CurrentCell.RowNumber, 0)

            Try
                Call mListRoles()
                Call mListIDType()
                Call mListTravelAgencyBranches()

                objUser.UdlFileName = gstrAutheticationUDLName
                objUser.CodeUser = mintUserID
                objUser.Load()

                Me.txtFirstName.Text = objUser.FirstName
                Me.txtIdentificationNumber.Text = objUser.DocumentNumber
                Me.txtLastName.Text = objUser.LastName
                Me.txtLogin.Text = objUser.Login
                strPassawordEncry = objUser.Password
                Me.cboListDocumentype.SelectedValue = objUser.DocumentTypeID
                Me.chkActivo.Checked = objUser.Activo
                Me.chkBloqueado.Checked = objUser.Bloqueado
                Me.lblPassword.Visible = False
                Me.txtPassword.Visible = False
                EditUser = 1
                If chkBloqueado.Checked Then
                    chkBloqueado.Enabled = True
                Else
                    chkBloqueado.Enabled = False
                End If


                Me.lstUserTravelAgencyBranches.Items.Clear()
                Me.lstListUserRolesID.Items.Clear()

                For intIndex = 0 To objUser.TravelAgencyBranches.Tables(0).Rows.Count - 1
                    Me.lstUserTravelAgencyBranches.Items.Add(CType(objUser.TravelAgencyBranches.Tables(0).Rows(intIndex).Item("TravelAgencyBranchId"), String) & Space(3) & objUser.TravelAgencyBranches.Tables(0).Rows(intIndex).Item("Name"))
                Next

                For intIndex = 0 To objUser.Roles.Tables(1).Rows.Count - 1
                    Me.lstListUserRolesID.Items.Add(CType(objUser.Roles.Tables(1).Rows(intIndex).Item("CodeRole"), String) & Space(7) & objUser.Roles.Tables(1).Rows(intIndex).Item("RoleName"))
                Next

                For intIndex = 0 To Me.lstUserTravelAgencyBranches.Items.Count - 1
                    For intIndex1 = 0 To Me.lstTravelAgencyBranches.Items.Count - 1
                        If Me.lstTravelAgencyBranches.Items.Item(intIndex1) = Me.lstUserTravelAgencyBranches.Items.Item(intIndex) Then
                            Me.lstTravelAgencyBranches.Items.RemoveAt(intIndex1)

                            Exit For
                        End If
                    Next
                Next

                For intIndex = 0 To Me.lstListUserRolesID.Items.Count - 1
                    For intIndex1 = 0 To Me.lstListRoles.Items.Count - 1
                        If Me.lstListRoles.Items.Item(intIndex1) = Me.lstListUserRolesID.Items.Item(intIndex) Then
                            Me.lstListRoles.Items.RemoveAt(intIndex1)

                            Exit For
                        End If
                    Next
                Next

                Me.txtPassword.Text = strPassawordEncry 'DESFUNCION
            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objUser = Nothing
            End Try
        End Sub

        Private Sub SaveItem()
            Dim objUsers As Users.clsUsers
            Dim intindex As Integer
            Dim strPassawordEncry As String
            Dim objpUser As New PUser.clsUser
            Dim objRow As DataRow
            objUsers = New Users.clsUsers

            Call CreateDataset()

            For intindex = 0 To Me.lstUserTravelAgencyBranches.Items.Count - 1
                objRow = mdsTravelAgencyBranches.Tables("TravelAgencyBranches").NewRow
                objRow("CodeUser") = mintUserID
                objRow("TravelAgencyBranchID") = CType(Mid(Me.lstUserTravelAgencyBranches.Items.Item(intindex), 1, InStr(Me.lstUserTravelAgencyBranches.Items.Item(intindex), "   ", CompareMethod.Text)), Integer)

                mdsTravelAgencyBranches.Tables("TravelAgencyBranches").Rows.Add(objRow)
            Next

            For intindex = 0 To Me.lstListUserRolesID.Items.Count - 1
                objRow = mdsRoles.Tables("Roles").NewRow
                objRow("CodeUser") = mintUserID
                objRow("RoleID") = CType(Mid(Me.lstListUserRolesID.Items.Item(intindex), 1, 7), Integer)

                mdsRoles.Tables("Roles").Rows.Add(objRow)
            Next


            Try
                Dim Encripta As New Integra_Base.Integra_Base.Encriptar
                If mValidate() = True Then
                    If (EditUser = 1) Then
                        strPassawordEncry = Me.txtPassword.Text
                    Else
                        strPassawordEncry = Encripta.EncriptarSHA512(LTrim(Me.txtPassword.Text))
                    End If


                    With objUsers
                        .UdlFileNameBackOffice = gstrBackOfficeUDLName
                        .UdlFileName = gstrAutheticationUDLName
                        .CodeUser = mintUserID
                        .FirstName = Me.txtFirstName.Text
                        .LastName = Me.txtLastName.Text
                        .Login = Me.txtLogin.Text
                        .Activo = Me.chkActivo.Checked

                        If Me.chkActivo.Checked = False Then
                            Dim result As DialogResult = MessageBox.Show("Seguro desea inactivar el usuario ?", "Usuarios", MessageBoxButtons.OKCancel, MessageBoxIcon.Question)
                            If result = Windows.Forms.DialogResult.Cancel Then
                                .Activo = True
                            End If
                        End If

                        .Password = LTrim(strPassawordEncry)
                        .DocumentNumber = Me.txtIdentificationNumber.Text
                        .Roles = mdsRoles
                        .DocumentTypeID = Me.cboListDocumentype.SelectedValue
                        .TravelAgencyBranches = mdsTravelAgencyBranches
                        .Save(gstrUsuario)
                    End With
                    Call gTlbActivateNavigation()

                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

                    Call gTlbSaveToolBarState(Me.Name)

                    Call mLoadListUser()

                    Me.tabDetails.Enabled = False
                    Me.tabSupplier.SelectedTab = Me.tabList
                End If
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)

            Finally
                objUsers = Nothing
            End Try
        End Sub

        Private Sub Search()

        End Sub

        Private Sub DeleteItem()
            Dim objUser As New Users.clsUsers

            Try
                objUser.UdlFileName = gstrAutheticationUDLName
                objUser.UdlFileNameBackOffice = gstrBackOfficeUDLName
                objUser.CodeUser = Me.grdListUsers.Item(Me.grdListUsers.CurrentCell.RowNumber, 0)
                objUser.Login = Me.grdListUsers.Item(Me.grdListUsers.CurrentCell.RowNumber, 4)

                objUser.Delete(gstrUsuario)

                Call mLoadListUser()
            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objUser = Nothing
            End Try
        End Sub

        Private Sub mListRoles()
            Dim objUser As New Users.clsUsers
            Dim dsRoles As DataSet
            Dim intIndex As Integer

            Try
                objUser.UdlFileName = gstrAutheticationUDLName
                dsRoles = objUser.ListRoles

                Me.lstListRoles.DataSource = Nothing
                Me.lstListRoles.Items.Clear()

                For intIndex = 0 To dsRoles.Tables(0).Rows.Count - 1
                    Me.lstListRoles.Items.Add(CType(dsRoles.Tables(0).Rows(intIndex).Item(0), String) & Space(7) & dsRoles.Tables(0).Rows(intIndex).Item(1))
                Next

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objUser = Nothing
            End Try
        End Sub

        Private Sub mListIDType()
            Dim objUser As New Users.clsUsers
            Dim dsIDTYpes As DataSet

            Try
                objUser.UdlFileName = gstrAutheticationUDLName
                dsIDTYpes = objUser.ListIDTypes

                Me.cboListDocumentype.DataSource = Nothing
                Me.cboListDocumentype.Items.Clear()

                Me.cboListDocumentype.DataSource = dsIDTYpes.Tables(0)
                Me.cboListDocumentype.DisplayMember = "Description"
                Me.cboListDocumentype.ValueMember = "Code"

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objUser = Nothing
            End Try
        End Sub

        Private Sub mListTravelAgencyBranches()
            Dim objUser As New Users.clsUsers
            Dim dsTravelAgencyBranches As DataSet
            Dim intIndex As Integer

            Try
                objUser.UdlFileName = gstrAutheticationUDLName
                objUser.TravelAgencyID = gintTravelAgencyID
                dsTravelAgencyBranches = objUser.ListTravelAgencyBranches

                Me.lstTravelAgencyBranches.DataSource = Nothing
                Me.lstTravelAgencyBranches.Items.Clear()

                For intIndex = 0 To dsTravelAgencyBranches.Tables(0).Rows.Count - 1
                    Me.lstTravelAgencyBranches.Items.Add(CType(dsTravelAgencyBranches.Tables(0).Rows(intIndex).Item("CodeTAB"), String) & Space(3) & dsTravelAgencyBranches.Tables(0).Rows(intIndex).Item("Name"))
                Next

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objUser = Nothing
            End Try
        End Sub

        Private Sub CreateDataset()
            Dim dtDataTable As DataTable
            Dim dcDataColumn As DataColumn

            mdsTravelAgencyBranches = New DataSet

            dtDataTable = New DataTable("TravelAgencyBranches")

            dcDataColumn = New DataColumn("CodeUser", System.Type.GetType("System.Int32"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("TravelAgencyBranchID", System.Type.GetType("System.Int32"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("Name", System.Type.GetType("System.String"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            mdsTravelAgencyBranches.Tables.Add(dtDataTable)
            dtDataTable = Nothing
            dcDataColumn = Nothing

            mdsRoles = New DataSet

            dtDataTable = New DataTable("Roles")

            dcDataColumn = New DataColumn("CodeUser", System.Type.GetType("System.Int32"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("RoleID", System.Type.GetType("System.Int32"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            mdsRoles.Tables.Add(dtDataTable)
            dtDataTable = Nothing
            dcDataColumn = Nothing
        End Sub

        Private Sub cmdUno_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAddTravelAgency.Click
            If Me.lstTravelAgencyBranches.SelectedIndex <> -1 Then
                Me.lstUserTravelAgencyBranches.Items.Add(Me.lstTravelAgencyBranches.SelectedItem)
                Me.lstTravelAgencyBranches.Items.RemoveAt(Me.lstTravelAgencyBranches.SelectedIndex)
            End If

        End Sub

        Private Sub cmdAll_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAllTravelAgencies.Click
            Dim intIndex As Integer

            For intIndex = 0 To Me.lstTravelAgencyBranches.Items.Count - 1
                Me.lstUserTravelAgencyBranches.Items.Add(Me.lstTravelAgencyBranches.Items.Item(intIndex))
            Next

            Me.lstTravelAgencyBranches.Items.Clear()
        End Sub

        Private Sub cmdQUno_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdDeleteTravelAgency.Click

            If Me.lstUserTravelAgencyBranches.SelectedIndex <> -1 Then
                Me.lstTravelAgencyBranches.Items.Add(Me.lstUserTravelAgencyBranches.SelectedItem)
                Me.lstUserTravelAgencyBranches.Items.RemoveAt(Me.lstUserTravelAgencyBranches.SelectedIndex)
            End If

        End Sub

        Private Sub cmdQAll_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdDeleteAllTravelAgencies.Click
            Dim intIndex As Integer

            For intIndex = 0 To Me.lstUserTravelAgencyBranches.Items.Count - 1
                Me.lstTravelAgencyBranches.Items.Add(Me.lstUserTravelAgencyBranches.Items.Item(intIndex))
            Next

            Me.lstUserTravelAgencyBranches.Items.Clear()
        End Sub

        Private Sub tabSupplier_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles tabSupplier.SelectedIndexChanged
            If Me.tabSupplier.SelectedTab Is Me.tabDetails Then
                If Me.grdListUsers.DataSource.Rows.Count > 0 Then
                    Call EditItem()
                End If
            End If
        End Sub

        Private Function mValidate() As Boolean

            Dim objUsers As Users.clsUsers
            objUsers = New Users.clsUsers
            mValidate = True
            objUsers.UdlFileNameBackOffice = gstrBackOfficeUDLName
            objUsers.UdlFileName = gstrAutheticationUDLName

            If Len(Me.txtLogin.Text) > 0 And mintUserID = 0 Then

                If objUsers.VerifyUser(Me.txtLogin.Text) Then
                    mValidate = True
                Else
                    MessageBox.Show("Este nombre de usuario ya existe", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    mValidate = False
                    Exit Function
                End If
            End If

            If Len(Me.txtFirstName.Text) = 0 Then
                MessageBox.Show("Falta digitar el nombre del usuario", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If

            If Len(Me.txtLastName.Text) = 0 Then
                MessageBox.Show("Falta digitar el apellido del usuario", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If

            If Len(Me.txtIdentificationNumber.Text) = 0 Then
                MessageBox.Show("Falta digitar el documento de identificación del usuario", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If

            If Len(Me.txtLogin.Text) = 0 Then
                MessageBox.Show("Falta digitar el login ", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                mValidate = False

                Exit Function
            End If

            If Len(Me.txtPassword.Text) = 0 Then
                MessageBox.Show("Falta digitar la contraseña del usuario", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                mValidate = False

                Exit Function
            Else
                Dim Expression As New System.Text.RegularExpressions.Regex("^(?=.*\d)(?=.*[a-zA-Z]).{8,200}$")
                If Expression.IsMatch(txtPassword.Text) = False Then

                    MessageBox.Show("La contraseña debe ser alfanumerica y de minimo 8 caracteres", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                    mValidate = False

                    Exit Function
                End If
            End If


            If Me.lstUserTravelAgencyBranches.Items.Count < 1 Then
                MessageBox.Show("Falta selecionar las sucursales a las que tiene acceso el usuario", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If

            If Len(Me.txtIdentificationNumber.Text) > 0 And mintUserID = 0 Then
                Dim intIndex As Integer

                For intIndex = 0 To mintRowCount
                    If Me.grdListUsers.Item(intIndex, 1) = Me.txtIdentificationNumber.Text Then
                        MessageBox.Show("Usuario ya creado", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        mValidate = False
                        Exit Function
                    End If
                Next
            End If
        End Function

        Private Sub cmdAddRole_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAddRole.Click
            If Me.lstListRoles.SelectedIndex <> -1 Then
                Me.lstListUserRolesID.Items.Add(Me.lstListRoles.SelectedItem)
                Me.lstListRoles.Items.RemoveAt(Me.lstListRoles.SelectedIndex)
            End If

        End Sub

        Private Sub cmdAddAllRoles_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAddAllRoles.Click
            Dim intIndex As Integer

            For intIndex = 0 To Me.lstListRoles.Items.Count - 1
                Me.lstListUserRolesID.Items.Add(Me.lstListRoles.Items.Item(intIndex))
            Next

            Me.lstListRoles.Items.Clear()
        End Sub

        Private Sub cmdDeleteRole_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdDeleteRole.Click

            If Me.lstListUserRolesID.SelectedIndex <> -1 Then
                Me.lstListRoles.Items.Add(Me.lstListUserRolesID.SelectedItem)
                Me.lstListUserRolesID.Items.RemoveAt(Me.lstListUserRolesID.SelectedIndex)
            End If

        End Sub

        Private Sub cmdDeleteAllRoles_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdDeleteAllRoles.Click
            Dim intIndex As Integer

            For intIndex = 0 To Me.lstListUserRolesID.Items.Count - 1
                Me.lstListRoles.Items.Add(Me.lstListUserRolesID.Items.Item(intIndex))
            Next

            Me.lstListUserRolesID.Items.Clear()
        End Sub

    End Class
End Namespace


