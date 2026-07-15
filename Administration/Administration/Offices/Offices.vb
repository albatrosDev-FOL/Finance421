Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Administration
    Public Class frmOffices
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
        Friend WithEvents grbItems As System.Windows.Forms.GroupBox
        Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents grbFactura As System.Windows.Forms.GroupBox
        Friend WithEvents grbCentroDeCosto As System.Windows.Forms.GroupBox
        Friend WithEvents grbBasics As System.Windows.Forms.GroupBox
        Friend WithEvents TextBox17 As System.Windows.Forms.TextBox
        Friend WithEvents TextBox18 As System.Windows.Forms.TextBox
        Friend WithEvents Label3 As System.Windows.Forms.Label
        Friend WithEvents ComboBox4 As System.Windows.Forms.ComboBox
        Friend WithEvents ComboBox5 As System.Windows.Forms.ComboBox
        Friend WithEvents Label4 As System.Windows.Forms.Label
        Friend WithEvents Label5 As System.Windows.Forms.Label
        Friend WithEvents Label13 As System.Windows.Forms.Label
        Friend WithEvents Label14 As System.Windows.Forms.Label
        Friend WithEvents TextBox12 As System.Windows.Forms.TextBox
        Friend WithEvents TextBox13 As System.Windows.Forms.TextBox
        Friend WithEvents TextBox15 As System.Windows.Forms.TextBox
        Friend WithEvents TextBox19 As System.Windows.Forms.TextBox
        Friend WithEvents grbGDS As System.Windows.Forms.GroupBox
        Friend WithEvents lblGDS As System.Windows.Forms.Label
        Friend WithEvents lblOfficeID As System.Windows.Forms.Label
        Friend WithEvents txtOfficeID As System.Windows.Forms.TextBox
        Friend WithEvents lstGDS As System.Windows.Forms.ComboBox
        Friend WithEvents DataGrid2 As System.Windows.Forms.DataGrid
        Friend WithEvents Agregar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents trvLeftTreeView As System.Windows.Forms.TreeView
        Friend WithEvents chkPrintPefix As System.Windows.Forms.CheckBox
        Friend WithEvents lstConsecutives As System.Windows.Forms.ComboBox
        Friend WithEvents lstRemisions As System.Windows.Forms.ComboBox
        Friend WithEvents lblRemisions As System.Windows.Forms.Label
        Friend WithEvents txtIATACode As System.Windows.Forms.TextBox
        Friend WithEvents lbIATACode As System.Windows.Forms.Label
        Friend WithEvents lblCity As System.Windows.Forms.Label
        Friend WithEvents txtAddress As System.Windows.Forms.TextBox
        Friend WithEvents txtPhone As System.Windows.Forms.TextBox
        Friend WithEvents txtName As System.Windows.Forms.TextBox
        Friend WithEvents txtEmail As System.Windows.Forms.TextBox
        Friend WithEvents lstCity As System.Windows.Forms.ComboBox
        Friend WithEvents lblFax As System.Windows.Forms.Label
        Friend WithEvents lblPhone As System.Windows.Forms.Label
        Friend WithEvents lblName As System.Windows.Forms.Label
        Friend WithEvents txtFax As System.Windows.Forms.TextBox
        Friend WithEvents lblAddress As System.Windows.Forms.Label
        Friend WithEvents txtMobil As System.Windows.Forms.TextBox
        Friend WithEvents lblMobile As System.Windows.Forms.Label
        Friend WithEvents lblEmail As System.Windows.Forms.Label
        Friend WithEvents lblPOBox As System.Windows.Forms.Label
        Friend WithEvents txtPObox As System.Windows.Forms.TextBox
        Friend WithEvents tabOffices As System.Windows.Forms.TabControl
        Friend WithEvents tabList As System.Windows.Forms.TabPage
        Friend WithEvents tabDetail As System.Windows.Forms.TabPage
        Friend WithEvents grdListTravelAgencyBranches As System.Windows.Forms.DataGrid
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn4 As System.Windows.Forms.DataGridTextBoxColumn
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmOffices))
            Dim TreeNode1 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Básicas")
            Dim TreeNode2 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Fáctura")
            Dim TreeNode3 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Centro de Costo")
            Dim TreeNode4 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("GDS")
            Dim TreeNode5 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Detalle", New System.Windows.Forms.TreeNode() {TreeNode1, TreeNode2, TreeNode3, TreeNode4})
            Me.tabOffices = New System.Windows.Forms.TabControl()
            Me.tabList = New System.Windows.Forms.TabPage()
            Me.grdListTravelAgencyBranches = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.tabDetail = New System.Windows.Forms.TabPage()
            Me.grbGDS = New System.Windows.Forms.GroupBox()
            Me.Agregar = New IntegraMenuUserC.uscIntegraBoton(true)
            Me.DataGrid2 = New System.Windows.Forms.DataGrid()
            Me.lstGDS = New System.Windows.Forms.ComboBox()
            Me.txtOfficeID = New System.Windows.Forms.TextBox()
            Me.lblOfficeID = New IntegraMenuUserC.uscLabel()
            Me.lblGDS = New IntegraMenuUserC.uscLabel()
            Me.grbFactura = New System.Windows.Forms.GroupBox()
            Me.chkPrintPefix = New System.Windows.Forms.CheckBox()
            Me.lstConsecutives = New System.Windows.Forms.ComboBox()
            Me.ComboBox5 = New System.Windows.Forms.ComboBox()
            Me.ComboBox4 = New System.Windows.Forms.ComboBox()
            Me.Label3 = New IntegraMenuUserC.uscLabel()
            Me.grbBasics = New System.Windows.Forms.GroupBox()
            Me.lblPOBox = New IntegraMenuUserC.uscLabel()
            Me.txtPObox = New System.Windows.Forms.TextBox()
            Me.lblEmail = New IntegraMenuUserC.uscLabel()
            Me.lstRemisions = New System.Windows.Forms.ComboBox()
            Me.lblRemisions = New IntegraMenuUserC.uscLabel()
            Me.txtIATACode = New System.Windows.Forms.TextBox()
            Me.lbIATACode = New IntegraMenuUserC.uscLabel()
            Me.lblCity = New IntegraMenuUserC.uscLabel()
            Me.txtAddress = New System.Windows.Forms.TextBox()
            Me.txtPhone = New System.Windows.Forms.TextBox()
            Me.txtMobil = New System.Windows.Forms.TextBox()
            Me.txtName = New System.Windows.Forms.TextBox()
            Me.txtEmail = New System.Windows.Forms.TextBox()
            Me.lstCity = New System.Windows.Forms.ComboBox()
            Me.lblFax = New IntegraMenuUserC.uscLabel()
            Me.lblMobile = New IntegraMenuUserC.uscLabel()
            Me.lblPhone = New IntegraMenuUserC.uscLabel()
            Me.lblName = New IntegraMenuUserC.uscLabel()
            Me.txtFax = New System.Windows.Forms.TextBox()
            Me.TextBox17 = New System.Windows.Forms.TextBox()
            Me.lblAddress = New IntegraMenuUserC.uscLabel()
            Me.TextBox18 = New System.Windows.Forms.TextBox()
            Me.grbItems = New System.Windows.Forms.GroupBox()
            Me.trvLeftTreeView = New System.Windows.Forms.TreeView()
            Me.grbCentroDeCosto = New System.Windows.Forms.GroupBox()
            Me.TextBox19 = New System.Windows.Forms.TextBox()
            Me.TextBox15 = New System.Windows.Forms.TextBox()
            Me.TextBox13 = New System.Windows.Forms.TextBox()
            Me.TextBox12 = New System.Windows.Forms.TextBox()
            Me.Label14 = New IntegraMenuUserC.uscLabel()
            Me.Label13 = New IntegraMenuUserC.uscLabel()
            Me.Label5 = New IntegraMenuUserC.uscLabel()
            Me.Label4 = New IntegraMenuUserC.uscLabel()
            Me.TextBox2 = New System.Windows.Forms.TextBox()
            Me.TextBox5 = New System.Windows.Forms.TextBox()
            Me.Label7 = New IntegraMenuUserC.uscLabel()
            Me.TextBox6 = New System.Windows.Forms.TextBox()
            Me.Label10 = New IntegraMenuUserC.uscLabel()
            Me.Label11 = New IntegraMenuUserC.uscLabel()
            Me.Label12 = New IntegraMenuUserC.uscLabel()
            Me.tabOffices.SuspendLayout()
            Me.tabList.SuspendLayout()
            CType(Me.grdListTravelAgencyBranches, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.tabDetail.SuspendLayout()
            Me.grbGDS.SuspendLayout()
            CType(Me.DataGrid2, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.grbFactura.SuspendLayout()
            Me.grbBasics.SuspendLayout()
            Me.grbItems.SuspendLayout()
            Me.grbCentroDeCosto.SuspendLayout()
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
            'tabOffices
            '
            Me.tabOffices.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.tabOffices.Controls.Add(Me.tabList)
            Me.tabOffices.Controls.Add(Me.tabDetail)
            Me.tabOffices.Location = New System.Drawing.Point(2, 54)
            Me.tabOffices.Name = "tabOffices"
            Me.tabOffices.SelectedIndex = 0
            Me.tabOffices.Size = New System.Drawing.Size(804, 651)
            Me.tabOffices.TabIndex = 0
            '
            'tabList
            '
            Me.tabList.Controls.Add(Me.grdListTravelAgencyBranches)
            Me.tabList.Location = New System.Drawing.Point(4, 22)
            Me.tabList.Name = "tabList"
            Me.tabList.Size = New System.Drawing.Size(796, 625)
            Me.tabList.TabIndex = 0
            Me.tabList.Text = "Lista"
            '
            'grdListTravelAgencyBranches
            '
            Me.grdListTravelAgencyBranches.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.grdListTravelAgencyBranches.DataMember = ""
            Me.grdListTravelAgencyBranches.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdListTravelAgencyBranches.Location = New System.Drawing.Point(3, 3)
            Me.grdListTravelAgencyBranches.Name = "grdListTravelAgencyBranches"
            Me.grdListTravelAgencyBranches.ReadOnly = True
            Me.grdListTravelAgencyBranches.Size = New System.Drawing.Size(790, 622)
            Me.grdListTravelAgencyBranches.TabIndex = 0
            Me.grdListTravelAgencyBranches.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
            '
            'DataGridTableStyle1
            '
            Me.DataGridTableStyle1.DataGrid = Me.grdListTravelAgencyBranches
            Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3, Me.DataGridTextBoxColumn4})
            Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.DataGridTableStyle1.ReadOnly = True
            '
            'DataGridTextBoxColumn1
            '
            Me.DataGridTextBoxColumn1.Format = ""
            Me.DataGridTextBoxColumn1.FormatInfo = Nothing
            Me.DataGridTextBoxColumn1.Width = 0
            '
            'DataGridTextBoxColumn2
            '
            Me.DataGridTextBoxColumn2.Format = ""
            Me.DataGridTextBoxColumn2.FormatInfo = Nothing
            Me.DataGridTextBoxColumn2.HeaderText = "Name"
            Me.DataGridTextBoxColumn2.Width = 200
            '
            'DataGridTextBoxColumn3
            '
            Me.DataGridTextBoxColumn3.Format = ""
            Me.DataGridTextBoxColumn3.FormatInfo = Nothing
            Me.DataGridTextBoxColumn3.HeaderText = "Compañia Contable"
            Me.DataGridTextBoxColumn3.Width = 200
            '
            'DataGridTextBoxColumn4
            '
            Me.DataGridTextBoxColumn4.Format = ""
            Me.DataGridTextBoxColumn4.FormatInfo = Nothing
            Me.DataGridTextBoxColumn4.HeaderText = "Agencia"
            Me.DataGridTextBoxColumn4.Width = 200
            '
            'tabDetail
            '
            Me.tabDetail.Controls.Add(Me.grbGDS)
            Me.tabDetail.Controls.Add(Me.grbFactura)
            Me.tabDetail.Controls.Add(Me.grbBasics)
            Me.tabDetail.Controls.Add(Me.grbItems)
            Me.tabDetail.Controls.Add(Me.grbCentroDeCosto)
            Me.tabDetail.Location = New System.Drawing.Point(4, 22)
            Me.tabDetail.Name = "tabDetail"
            Me.tabDetail.Size = New System.Drawing.Size(796, 625)
            Me.tabDetail.TabIndex = 1
            Me.tabDetail.Text = "Detalle"
            '
            'grbGDS
            '
            Me.grbGDS.Anchor = System.Windows.Forms.AnchorStyles.None
            Me.grbGDS.Controls.Add(Me.Agregar)
            Me.grbGDS.Controls.Add(Me.DataGrid2)
            Me.grbGDS.Controls.Add(Me.lstGDS)
            Me.grbGDS.Controls.Add(Me.txtOfficeID)
            Me.grbGDS.Controls.Add(Me.lblOfficeID)
            Me.grbGDS.Controls.Add(Me.lblGDS)
            Me.grbGDS.Location = New System.Drawing.Point(3, 313)
            Me.grbGDS.Name = "grbGDS"
            Me.grbGDS.Size = New System.Drawing.Size(401, 301)
            Me.grbGDS.TabIndex = 4
            Me.grbGDS.TabStop = False
            Me.grbGDS.Text = "GDS"
            '
            'Agregar
            '
            Me.Agregar.Location = New System.Drawing.Point(276, 56)
            Me.Agregar.Name = "Agregar"
            Me.Agregar.Size = New System.Drawing.Size(96, 23)
            Me.Agregar.TabIndex = 18
            Me.Agregar.Text = "btnAdd"
            '
            'DataGrid2
            '
            Me.DataGrid2.DataMember = ""
            Me.DataGrid2.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.DataGrid2.Location = New System.Drawing.Point(8, 96)
            Me.DataGrid2.Name = "DataGrid2"
            Me.DataGrid2.Size = New System.Drawing.Size(382, 199)
            Me.DataGrid2.TabIndex = 17
            '
            'lstGDS
            '
            Me.lstGDS.Location = New System.Drawing.Point(48, 30)
            Me.lstGDS.Name = "lstGDS"
            Me.lstGDS.Size = New System.Drawing.Size(104, 21)
            Me.lstGDS.TabIndex = 16
            '
            'txtOfficeID
            '
            Me.txtOfficeID.Location = New System.Drawing.Point(272, 30)
            Me.txtOfficeID.Name = "txtOfficeID"
            Me.txtOfficeID.Size = New System.Drawing.Size(100, 20)
            Me.txtOfficeID.TabIndex = 2
            '
            'lblOfficeID
            '
            Me.lblOfficeID.AutoSize = True
            Me.lblOfficeID.Location = New System.Drawing.Point(216, 32)
            Me.lblOfficeID.Name = "lblOfficeID"
            Me.lblOfficeID.Size = New System.Drawing.Size(46, 13)
            Me.lblOfficeID.TabIndex = 1
            Me.lblOfficeID.Text = "OfficeID"
            '
            'lblGDS
            '
            Me.lblGDS.AutoSize = True
            Me.lblGDS.Location = New System.Drawing.Point(8, 32)
            Me.lblGDS.Name = "lblGDS"
            Me.lblGDS.Size = New System.Drawing.Size(30, 13)
            Me.lblGDS.TabIndex = 0
            Me.lblGDS.Text = "GDS"
            '
            'grbFactura
            '
            Me.grbFactura.Anchor = System.Windows.Forms.AnchorStyles.None
            Me.grbFactura.Controls.Add(Me.chkPrintPefix)
            Me.grbFactura.Controls.Add(Me.lstConsecutives)
            Me.grbFactura.Controls.Add(Me.ComboBox5)
            Me.grbFactura.Controls.Add(Me.ComboBox4)
            Me.grbFactura.Controls.Add(Me.Label3)
            Me.grbFactura.Location = New System.Drawing.Point(410, 145)
            Me.grbFactura.Name = "grbFactura"
            Me.grbFactura.Size = New System.Drawing.Size(380, 162)
            Me.grbFactura.TabIndex = 2
            Me.grbFactura.TabStop = False
            Me.grbFactura.Text = "Fáctura"
            '
            'chkPrintPefix
            '
            Me.chkPrintPefix.Location = New System.Drawing.Point(96, 61)
            Me.chkPrintPefix.Name = "chkPrintPefix"
            Me.chkPrintPefix.RightToLeft = System.Windows.Forms.RightToLeft.Yes
            Me.chkPrintPefix.Size = New System.Drawing.Size(128, 24)
            Me.chkPrintPefix.TabIndex = 10
            Me.chkPrintPefix.Text = "Imprimir el prefijo"
            '
            'lstConsecutives
            '
            Me.lstConsecutives.Location = New System.Drawing.Point(208, 29)
            Me.lstConsecutives.Name = "lstConsecutives"
            Me.lstConsecutives.Size = New System.Drawing.Size(121, 21)
            Me.lstConsecutives.TabIndex = 9
            '
            'ComboBox5
            '
            Me.ComboBox5.Location = New System.Drawing.Point(153, 118)
            Me.ComboBox5.Name = "ComboBox5"
            Me.ComboBox5.Size = New System.Drawing.Size(176, 21)
            Me.ComboBox5.TabIndex = 5
            Me.ComboBox5.Text = "ComboBox5"
            '
            'ComboBox4
            '
            Me.ComboBox4.Location = New System.Drawing.Point(153, 91)
            Me.ComboBox4.Name = "ComboBox4"
            Me.ComboBox4.Size = New System.Drawing.Size(176, 21)
            Me.ComboBox4.TabIndex = 4
            Me.ComboBox4.Text = "ComboBox4"
            '
            'Label3
            '
            Me.Label3.AutoSize = True
            Me.Label3.Location = New System.Drawing.Point(24, 31)
            Me.Label3.Name = "Label3"
            Me.Label3.RightToLeft = System.Windows.Forms.RightToLeft.Yes
            Me.Label3.Size = New System.Drawing.Size(164, 13)
            Me.Label3.TabIndex = 2
            Me.Label3.Text = "Usar Consecutivos de la sucursal"
            '
            'grbBasics
            '
            Me.grbBasics.Anchor = System.Windows.Forms.AnchorStyles.None
            Me.grbBasics.Controls.Add(Me.lblPOBox)
            Me.grbBasics.Controls.Add(Me.txtPObox)
            Me.grbBasics.Controls.Add(Me.lblEmail)
            Me.grbBasics.Controls.Add(Me.lstRemisions)
            Me.grbBasics.Controls.Add(Me.lblRemisions)
            Me.grbBasics.Controls.Add(Me.txtIATACode)
            Me.grbBasics.Controls.Add(Me.lbIATACode)
            Me.grbBasics.Controls.Add(Me.lblCity)
            Me.grbBasics.Controls.Add(Me.txtAddress)
            Me.grbBasics.Controls.Add(Me.txtPhone)
            Me.grbBasics.Controls.Add(Me.txtMobil)
            Me.grbBasics.Controls.Add(Me.txtName)
            Me.grbBasics.Controls.Add(Me.txtEmail)
            Me.grbBasics.Controls.Add(Me.lstCity)
            Me.grbBasics.Controls.Add(Me.lblFax)
            Me.grbBasics.Controls.Add(Me.lblMobile)
            Me.grbBasics.Controls.Add(Me.lblPhone)
            Me.grbBasics.Controls.Add(Me.lblName)
            Me.grbBasics.Controls.Add(Me.txtFax)
            Me.grbBasics.Controls.Add(Me.TextBox17)
            Me.grbBasics.Controls.Add(Me.lblAddress)
            Me.grbBasics.Controls.Add(Me.TextBox18)
            Me.grbBasics.Location = New System.Drawing.Point(410, 313)
            Me.grbBasics.Name = "grbBasics"
            Me.grbBasics.Size = New System.Drawing.Size(380, 301)
            Me.grbBasics.TabIndex = 3
            Me.grbBasics.TabStop = False
            Me.grbBasics.Text = "Básicas"
            '
            'lblPOBox
            '
            Me.lblPOBox.AutoSize = True
            Me.lblPOBox.Location = New System.Drawing.Point(31, 168)
            Me.lblPOBox.Name = "lblPOBox"
            Me.lblPOBox.Size = New System.Drawing.Size(84, 13)
            Me.lblPOBox.TabIndex = 18
            Me.lblPOBox.Text = "Apartado Aéreo:"
            '
            'txtPObox
            '
            Me.txtPObox.Location = New System.Drawing.Point(152, 168)
            Me.txtPObox.Name = "txtPObox"
            Me.txtPObox.Size = New System.Drawing.Size(100, 20)
            Me.txtPObox.TabIndex = 17
            '
            'lblEmail
            '
            Me.lblEmail.AutoSize = True
            Me.lblEmail.Location = New System.Drawing.Point(31, 144)
            Me.lblEmail.Name = "lblEmail"
            Me.lblEmail.Size = New System.Drawing.Size(35, 13)
            Me.lblEmail.TabIndex = 16
            Me.lblEmail.Text = "Email:"
            '
            'lstRemisions
            '
            Me.lstRemisions.Items.AddRange(New Object() {"Si", "No"})
            Me.lstRemisions.Location = New System.Drawing.Point(152, 240)
            Me.lstRemisions.Name = "lstRemisions"
            Me.lstRemisions.Size = New System.Drawing.Size(104, 21)
            Me.lstRemisions.TabIndex = 14
            '
            'lblRemisions
            '
            Me.lblRemisions.AutoSize = True
            Me.lblRemisions.Location = New System.Drawing.Point(31, 240)
            Me.lblRemisions.Name = "lblRemisions"
            Me.lblRemisions.Size = New System.Drawing.Size(116, 13)
            Me.lblRemisions.TabIndex = 13
            Me.lblRemisions.Text = "Opcion de Remisiones:"
            '
            'txtIATACode
            '
            Me.txtIATACode.Location = New System.Drawing.Point(152, 216)
            Me.txtIATACode.Name = "txtIATACode"
            Me.txtIATACode.Size = New System.Drawing.Size(100, 20)
            Me.txtIATACode.TabIndex = 12
            '
            'lbIATACode
            '
            Me.lbIATACode.AutoSize = True
            Me.lbIATACode.Location = New System.Drawing.Point(31, 216)
            Me.lbIATACode.Name = "lbIATACode"
            Me.lbIATACode.Size = New System.Drawing.Size(70, 13)
            Me.lbIATACode.TabIndex = 6
            Me.lbIATACode.Text = "Código IATA:"
            '
            'lblCity
            '
            Me.lblCity.AutoSize = True
            Me.lblCity.Location = New System.Drawing.Point(31, 192)
            Me.lblCity.Name = "lblCity"
            Me.lblCity.Size = New System.Drawing.Size(43, 13)
            Me.lblCity.TabIndex = 5
            Me.lblCity.Text = "Ciudad:"
            '
            'txtAddress
            '
            Me.txtAddress.Location = New System.Drawing.Point(152, 48)
            Me.txtAddress.Name = "txtAddress"
            Me.txtAddress.Size = New System.Drawing.Size(216, 20)
            Me.txtAddress.TabIndex = 8
            '
            'txtPhone
            '
            Me.txtPhone.Location = New System.Drawing.Point(152, 72)
            Me.txtPhone.Name = "txtPhone"
            Me.txtPhone.Size = New System.Drawing.Size(100, 20)
            Me.txtPhone.TabIndex = 8
            '
            'txtMobil
            '
            Me.txtMobil.Location = New System.Drawing.Point(152, 96)
            Me.txtMobil.Name = "txtMobil"
            Me.txtMobil.Size = New System.Drawing.Size(100, 20)
            Me.txtMobil.TabIndex = 9
            '
            'txtName
            '
            Me.txtName.Location = New System.Drawing.Point(152, 24)
            Me.txtName.Name = "txtName"
            Me.txtName.Size = New System.Drawing.Size(216, 20)
            Me.txtName.TabIndex = 7
            '
            'txtEmail
            '
            Me.txtEmail.Location = New System.Drawing.Point(152, 144)
            Me.txtEmail.Name = "txtEmail"
            Me.txtEmail.Size = New System.Drawing.Size(100, 20)
            Me.txtEmail.TabIndex = 11
            '
            'lstCity
            '
            Me.lstCity.Location = New System.Drawing.Point(152, 192)
            Me.lstCity.Name = "lstCity"
            Me.lstCity.Size = New System.Drawing.Size(104, 21)
            Me.lstCity.TabIndex = 15
            '
            'lblFax
            '
            Me.lblFax.AutoSize = True
            Me.lblFax.Location = New System.Drawing.Point(31, 123)
            Me.lblFax.Name = "lblFax"
            Me.lblFax.Size = New System.Drawing.Size(27, 13)
            Me.lblFax.TabIndex = 4
            Me.lblFax.Text = "Fax:"
            '
            'lblMobile
            '
            Me.lblMobile.AutoSize = True
            Me.lblMobile.Location = New System.Drawing.Point(31, 96)
            Me.lblMobile.Name = "lblMobile"
            Me.lblMobile.Size = New System.Drawing.Size(35, 13)
            Me.lblMobile.TabIndex = 3
            Me.lblMobile.Text = "Mobil:"
            '
            'lblPhone
            '
            Me.lblPhone.AutoSize = True
            Me.lblPhone.Location = New System.Drawing.Point(31, 77)
            Me.lblPhone.Name = "lblPhone"
            Me.lblPhone.Size = New System.Drawing.Size(61, 13)
            Me.lblPhone.TabIndex = 2
            Me.lblPhone.Text = "Teléfono 1:"
            '
            'lblName
            '
            Me.lblName.AutoSize = True
            Me.lblName.Location = New System.Drawing.Point(31, 23)
            Me.lblName.Name = "lblName"
            Me.lblName.Size = New System.Drawing.Size(47, 13)
            Me.lblName.TabIndex = 0
            Me.lblName.Text = "Nombre:"
            '
            'txtFax
            '
            Me.txtFax.Location = New System.Drawing.Point(152, 120)
            Me.txtFax.Name = "txtFax"
            Me.txtFax.Size = New System.Drawing.Size(100, 20)
            Me.txtFax.TabIndex = 9
            '
            'TextBox17
            '
            Me.TextBox17.Location = New System.Drawing.Point(152, 72)
            Me.TextBox17.Name = "TextBox17"
            Me.TextBox17.Size = New System.Drawing.Size(100, 20)
            Me.TextBox17.TabIndex = 8
            '
            'lblAddress
            '
            Me.lblAddress.AutoSize = True
            Me.lblAddress.Location = New System.Drawing.Point(31, 50)
            Me.lblAddress.Name = "lblAddress"
            Me.lblAddress.Size = New System.Drawing.Size(55, 13)
            Me.lblAddress.TabIndex = 1
            Me.lblAddress.Text = "Dirección:"
            '
            'TextBox18
            '
            Me.TextBox18.Location = New System.Drawing.Point(152, 24)
            Me.TextBox18.Name = "TextBox18"
            Me.TextBox18.Size = New System.Drawing.Size(216, 20)
            Me.TextBox18.TabIndex = 7
            '
            'grbItems
            '
            Me.grbItems.Anchor = System.Windows.Forms.AnchorStyles.None
            Me.grbItems.Controls.Add(Me.trvLeftTreeView)
            Me.grbItems.Location = New System.Drawing.Point(3, 2)
            Me.grbItems.Name = "grbItems"
            Me.grbItems.Size = New System.Drawing.Size(401, 305)
            Me.grbItems.TabIndex = 0
            Me.grbItems.TabStop = False
            '
            'trvLeftTreeView
            '
            Me.trvLeftTreeView.Dock = System.Windows.Forms.DockStyle.Fill
            Me.trvLeftTreeView.Location = New System.Drawing.Point(3, 16)
            Me.trvLeftTreeView.Name = "trvLeftTreeView"
            TreeNode1.Name = ""
            TreeNode1.Text = "Básicas"
            TreeNode2.Name = ""
            TreeNode2.Text = "Fáctura"
            TreeNode3.Name = ""
            TreeNode3.Text = "Centro de Costo"
            TreeNode4.Name = ""
            TreeNode4.Text = "GDS"
            TreeNode5.Name = ""
            TreeNode5.Text = "Detalle"
            Me.trvLeftTreeView.Nodes.AddRange(New System.Windows.Forms.TreeNode() {TreeNode5})
            Me.trvLeftTreeView.Size = New System.Drawing.Size(395, 286)
            Me.trvLeftTreeView.TabIndex = 0
            '
            'grbCentroDeCosto
            '
            Me.grbCentroDeCosto.Anchor = System.Windows.Forms.AnchorStyles.None
            Me.grbCentroDeCosto.Controls.Add(Me.TextBox19)
            Me.grbCentroDeCosto.Controls.Add(Me.TextBox15)
            Me.grbCentroDeCosto.Controls.Add(Me.TextBox13)
            Me.grbCentroDeCosto.Controls.Add(Me.TextBox12)
            Me.grbCentroDeCosto.Controls.Add(Me.Label14)
            Me.grbCentroDeCosto.Controls.Add(Me.Label13)
            Me.grbCentroDeCosto.Controls.Add(Me.Label5)
            Me.grbCentroDeCosto.Controls.Add(Me.Label4)
            Me.grbCentroDeCosto.Location = New System.Drawing.Point(410, 2)
            Me.grbCentroDeCosto.Name = "grbCentroDeCosto"
            Me.grbCentroDeCosto.Size = New System.Drawing.Size(380, 137)
            Me.grbCentroDeCosto.TabIndex = 1
            Me.grbCentroDeCosto.TabStop = False
            Me.grbCentroDeCosto.Text = "Centro de Costo"
            '
            'TextBox19
            '
            Me.TextBox19.Location = New System.Drawing.Point(184, 96)
            Me.TextBox19.Name = "TextBox19"
            Me.TextBox19.Size = New System.Drawing.Size(160, 20)
            Me.TextBox19.TabIndex = 7
            '
            'TextBox15
            '
            Me.TextBox15.Location = New System.Drawing.Point(184, 72)
            Me.TextBox15.Name = "TextBox15"
            Me.TextBox15.Size = New System.Drawing.Size(160, 20)
            Me.TextBox15.TabIndex = 6
            '
            'TextBox13
            '
            Me.TextBox13.Location = New System.Drawing.Point(184, 48)
            Me.TextBox13.Name = "TextBox13"
            Me.TextBox13.Size = New System.Drawing.Size(160, 20)
            Me.TextBox13.TabIndex = 5
            '
            'TextBox12
            '
            Me.TextBox12.Location = New System.Drawing.Point(184, 24)
            Me.TextBox12.Name = "TextBox12"
            Me.TextBox12.Size = New System.Drawing.Size(160, 20)
            Me.TextBox12.TabIndex = 4
            '
            'Label14
            '
            Me.Label14.AutoSize = True
            Me.Label14.Location = New System.Drawing.Point(56, 72)
            Me.Label14.Name = "Label14"
            Me.Label14.Size = New System.Drawing.Size(110, 13)
            Me.Label14.TabIndex = 3
            Me.Label14.Text = "Tiquete Internacional:"
            '
            'Label13
            '
            Me.Label13.AutoSize = True
            Me.Label13.Location = New System.Drawing.Point(80, 96)
            Me.Label13.Name = "Label13"
            Me.Label13.Size = New System.Drawing.Size(91, 13)
            Me.Label13.TabIndex = 2
            Me.Label13.Text = "Porcion Terrestre:"
            '
            'Label5
            '
            Me.Label5.AutoSize = True
            Me.Label5.Location = New System.Drawing.Point(80, 48)
            Me.Label5.Name = "Label5"
            Me.Label5.Size = New System.Drawing.Size(91, 13)
            Me.Label5.TabIndex = 1
            Me.Label5.Text = "Tiquete Nacional:"
            '
            'Label4
            '
            Me.Label4.AutoSize = True
            Me.Label4.Location = New System.Drawing.Point(48, 24)
            Me.Label4.Name = "Label4"
            Me.Label4.Size = New System.Drawing.Size(122, 13)
            Me.Label4.TabIndex = 0
            Me.Label4.Text = "Asignado a esta Oficina:"
            '
            'TextBox2
            '
            Me.TextBox2.Location = New System.Drawing.Point(136, 24)
            Me.TextBox2.Name = "TextBox2"
            Me.TextBox2.Size = New System.Drawing.Size(232, 20)
            Me.TextBox2.TabIndex = 8
            '
            'TextBox5
            '
            Me.TextBox5.Location = New System.Drawing.Point(136, 80)
            Me.TextBox5.Name = "TextBox5"
            Me.TextBox5.Size = New System.Drawing.Size(232, 20)
            Me.TextBox5.TabIndex = 10
            '
            'Label7
            '
            Me.Label7.AutoSize = True
            Me.Label7.Location = New System.Drawing.Point(103, 149)
            Me.Label7.Name = "Label7"
            Me.Label7.Size = New System.Drawing.Size(26, 16)
            Me.Label7.TabIndex = 4
            Me.Label7.Text = "Fax:"
            '
            'TextBox6
            '
            Me.TextBox6.Location = New System.Drawing.Point(136, 50)
            Me.TextBox6.Name = "TextBox6"
            Me.TextBox6.Size = New System.Drawing.Size(232, 20)
            Me.TextBox6.TabIndex = 9
            '
            'Label10
            '
            Me.Label10.AutoSize = True
            Me.Label10.Location = New System.Drawing.Point(68, 82)
            Me.Label10.Name = "Label10"
            Me.Label10.Size = New System.Drawing.Size(61, 16)
            Me.Label10.TabIndex = 2
            Me.Label10.Text = "Teléfono 1:"
            '
            'Label11
            '
            Me.Label11.AutoSize = True
            Me.Label11.Location = New System.Drawing.Point(74, 52)
            Me.Label11.Name = "Label11"
            Me.Label11.Size = New System.Drawing.Size(55, 16)
            Me.Label11.TabIndex = 1
            Me.Label11.Text = "Dirección:"
            '
            'Label12
            '
            Me.Label12.AutoSize = True
            Me.Label12.Location = New System.Drawing.Point(81, 26)
            Me.Label12.Name = "Label12"
            Me.Label12.Size = New System.Drawing.Size(48, 16)
            Me.Label12.TabIndex = 0
            Me.Label12.Text = "Nombre:"
            '
            'frmOffices
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.ClientSize = New System.Drawing.Size(806, 706)
            Me.Controls.Add(Me.tabOffices)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.Name = "frmOffices"
            Me.Text = "Oficinas"
            Me.Controls.SetChildIndex(Me.tabOffices, 0)
            Me.tabOffices.ResumeLayout(False)
            Me.tabList.ResumeLayout(False)
            CType(Me.grdListTravelAgencyBranches, System.ComponentModel.ISupportInitialize).EndInit()
            Me.tabDetail.ResumeLayout(False)
            Me.grbGDS.ResumeLayout(False)
            Me.grbGDS.PerformLayout()
            CType(Me.DataGrid2, System.ComponentModel.ISupportInitialize).EndInit()
            Me.grbFactura.ResumeLayout(False)
            Me.grbFactura.PerformLayout()
            Me.grbBasics.ResumeLayout(False)
            Me.grbBasics.PerformLayout()
            Me.grbItems.ResumeLayout(False)
            Me.grbCentroDeCosto.ResumeLayout(False)
            Me.grbCentroDeCosto.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

#End Region
        Private mintTravelAgencyBranchID As Integer
        Private mintRowCount As Integer

        Friend WithEvents Label12 As System.Windows.Forms.Label
        Friend WithEvents Label11 As System.Windows.Forms.Label
        Friend WithEvents Label10 As System.Windows.Forms.Label
        Friend WithEvents TextBox6 As System.Windows.Forms.TextBox
        Friend WithEvents Label7 As System.Windows.Forms.Label
        Friend WithEvents TextBox5 As System.Windows.Forms.TextBox
        Friend WithEvents TextBox2 As System.Windows.Forms.TextBox

        Private Sub Offices_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Call ResizeForm(600, 440, 8)

            Me.grdListTravelAgencyBranches.Visible = True
            Me.grbItems.Visible = True

            Call ListOffices()
        End Sub

        Private Sub trvLeftTreeView_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles trvLeftTreeView.DoubleClick
            Select Case Me.trvLeftTreeView.SelectedNode.Index + 1

                Case 1
                    Me.grbBasics.Visible = True
                    Me.grbFactura.Visible = False
                    Me.grbCentroDeCosto.Visible = False
                    Me.grbGDS.Visible = False

                    Me.grbBasics.Location = New System.Drawing.Point(192, 8)
                    Me.grbBasics.Size = New System.Drawing.Size(376, 376)

                Case 2
                    Me.grbBasics.Visible = False
                    Me.grbFactura.Visible = True
                    Me.grbCentroDeCosto.Visible = False
                    Me.grbGDS.Visible = False

                    Me.grbFactura.Location = New System.Drawing.Point(192, 8)
                    Me.grbFactura.Size = New System.Drawing.Size(376, 376)

                Case 3
                    Me.grbBasics.Visible = False
                    Me.grbFactura.Visible = False
                    Me.grbCentroDeCosto.Visible = True
                    Me.grbGDS.Visible = False

                    Me.grbCentroDeCosto.Location = New System.Drawing.Point(192, 8)
                    Me.grbCentroDeCosto.Size = New System.Drawing.Size(376, 376)

                Case 4
                    Me.grbBasics.Visible = False
                    Me.grbFactura.Visible = False
                    Me.grbCentroDeCosto.Visible = False
                    Me.grbGDS.Visible = True

                    Me.grbGDS.Location = New System.Drawing.Point(192, 8)
                    Me.grbGDS.Size = New System.Drawing.Size(376, 376)
            End Select
        End Sub

        Public Function ResizeForm(ByVal intFormHeigth As Integer, ByVal IntFormWidth As Integer, ByVal intAbsolutePosition As Integer)
            'Sets Width and Heigth properties of the form
            Me.AutoScaleBaseSize = New System.Drawing.Size(8, 8)
            Me.ClientSize = New System.Drawing.Size(intFormHeigth, IntFormWidth)

            'Sets Width and Heigth properties of the Tab
            Me.tabOffices.Location = New System.Drawing.Point(8, 8)
            Me.tabOffices.Size = New System.Drawing.Size(intFormHeigth - 16, IntFormWidth - 20)

            'Sets Width and Heigth properties of the Grid
            Me.grdListTravelAgencyBranches.Location = New System.Drawing.Point(15, 8)
            Me.grdListTravelAgencyBranches.Size = New System.Drawing.Size(544, 373)
        End Function

        Private Sub trvLeftTreeView_AfterCollapse(ByVal sender As Object, ByVal e As System.Windows.Forms.TreeViewEventArgs) Handles trvLeftTreeView.AfterCollapse
            If Me.trvLeftTreeView.SelectedNode.Index = 0 Then
                Me.grbBasics.Visible = True
                Me.grbFactura.Visible = False
                Me.grbCentroDeCosto.Visible = False
                Me.grbGDS.Visible = False

                Me.grbBasics.Location = New System.Drawing.Point(192, 8)
                Me.grbBasics.Size = New System.Drawing.Size(376, 376)
            End If
        End Sub

        Private Sub ListOffices()
            Dim objTravelAgencyBranch As New TravelAgencies.clsTravelAgencyBranches
            Dim dsTravelAgencyBranch As DataSet

            Try
                With objTravelAgencyBranch
                    .UdlFileName = gstrBackOfficeUDLName
                    .ID = 0
                    .AgencyID = gintTravelAgencyID
                    .CompanyID = 0
                    .Name = ""

                    dsTravelAgencyBranch = .List
                End With

                mintRowCount = dsTravelAgencyBranch.Tables(0).Rows.Count

                Me.grdListTravelAgencyBranches.DataSource = dsTravelAgencyBranch.Tables(0)
                Me.grdListTravelAgencyBranches.TableStyles(0).MappingName = dsTravelAgencyBranch.Tables(0).TableName
                Me.grdListTravelAgencyBranches.TableStyles(0).GridColumnStyles(0).MappingName = "ID"
                Me.grdListTravelAgencyBranches.TableStyles(0).GridColumnStyles(1).MappingName = "Name"
                Me.grdListTravelAgencyBranches.TableStyles(0).GridColumnStyles(2).MappingName = "CountableCompany"
                Me.grdListTravelAgencyBranches.TableStyles(0).GridColumnStyles(3).MappingName = "AgencyName"

            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

            Finally
                objTravelAgencyBranch = Nothing
                dsTravelAgencyBranch = Nothing
            End Try
        End Sub

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                    Call gFirstitem(Me.grdListTravelAgencyBranches)
                Case 1 'Anterior
                    Call gPrevItem(Me.grdListTravelAgencyBranches)
                Case 2 'Siguiente
                    Call gNextItem(Me.grdListTravelAgencyBranches, mintRowCount)
                Case 3 'Ultimo
                    Call gLastItem(Me.grdListTravelAgencyBranches, mintRowCount)
                Case 4 'Buscar

                Case 5 'Nuevo
                    Call NewItem()
                Case 6 'Editar
                    Call EditItem()
                Case 7 'Grabar
                    Call SaveItem()
                Case 8 'Salir
                    Me.Close()
            End Select
        End Sub

        Public Sub NewItem()
            mintTravelAgencyBranchID = 0

            'Sets Width and Heigth properties of the TreeView
            Me.grbItems.Location = New System.Drawing.Point(15, 8)
            Me.grbItems.Size = New System.Drawing.Size(176, 381)
            Me.grbItems.Visible = True

            Me.tabOffices.SelectedTab = Me.tabDetail
            Me.tabDetail.Refresh()
        End Sub

        Public Sub EditItem()
            mintTravelAgencyBranchID = Me.grdListTravelAgencyBranches.Item(Me.grdListTravelAgencyBranches.CurrentCell.RowNumber, 0)
        End Sub

        Public Sub SaveItem()

        End Sub

        Private Sub tabDetail_RightToLeftChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles tabDetail.RightToLeftChanged
            Me.grbItems.Visible = True
        End Sub
    End Class

End Namespace
