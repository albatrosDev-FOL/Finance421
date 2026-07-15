Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Administration
    Public Class FrmTravelAgencyBranch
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
        Friend WithEvents Label1 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label2 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label3 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label4 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label5 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label6 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label7 As IntegraMenuUserC.uscLabel
        Friend WithEvents cboAgency As System.Windows.Forms.ComboBox
        Friend WithEvents Label8 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label9 As IntegraMenuUserC.uscLabel
        Friend WithEvents cboCostCenter As System.Windows.Forms.ComboBox
        Friend WithEvents Label10 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label11 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label12 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label13 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label14 As IntegraMenuUserC.uscLabel
        Friend WithEvents tabList As System.Windows.Forms.TabPage
        Friend WithEvents tabDetail As System.Windows.Forms.TabPage
        Friend WithEvents cboCompany As System.Windows.Forms.ComboBox
        Friend WithEvents CboCity As System.Windows.Forms.ComboBox
        Friend WithEvents Label15 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label16 As IntegraMenuUserC.uscLabel
        Friend WithEvents grdListBranches As System.Windows.Forms.DataGrid
        Friend WithEvents TxtPhone As System.Windows.Forms.TextBox
        Friend WithEvents TxtAddress As System.Windows.Forms.TextBox
        Friend WithEvents TxtName As System.Windows.Forms.TextBox
        Friend WithEvents TxtPOBox As System.Windows.Forms.TextBox
        Friend WithEvents TxtEmail As System.Windows.Forms.TextBox
        Friend WithEvents TxtIataCode As System.Windows.Forms.TextBox
        Friend WithEvents TxtFax As System.Windows.Forms.TextBox
        Friend WithEvents TxtAmadeusOfficeID As System.Windows.Forms.TextBox
        Friend WithEvents ChkIsPrincipal As System.Windows.Forms.CheckBox
        Friend WithEvents ChkCustomer As System.Windows.Forms.CheckBox
        Friend WithEvents ChkSupplier As System.Windows.Forms.CheckBox
        Friend WithEvents ChkEmployee As System.Windows.Forms.CheckBox
        Friend WithEvents TabBranch As System.Windows.Forms.TabControl
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn4 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn5 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn6 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridBoolColumn1 As System.Windows.Forms.DataGridBoolColumn
        Friend WithEvents TxtMovil As System.Windows.Forms.TextBox
        Friend WithEvents TxtWebpage As System.Windows.Forms.TextBox
        Friend WithEvents CmbBranches As System.Windows.Forms.ComboBox
        Friend WithEvents GrpBoxDatosBase As System.Windows.Forms.GroupBox
        Friend WithEvents ChkDocuments As System.Windows.Forms.CheckBox
        Friend WithEvents Label17 As IntegraMenuUserC.uscLabel
        Friend WithEvents GrpBox As System.Windows.Forms.GroupBox
        Friend WithEvents TxtCodeBranch As System.Windows.Forms.TextBox
        Friend WithEvents Label18 As IntegraMenuUserC.uscLabel

        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmTravelAgencyBranch))
        Me.GrpBox = New System.Windows.Forms.GroupBox()
        Me.TxtCodeBranch = New System.Windows.Forms.TextBox()
        Me.Label17 = New IntegraMenuUserC.uscLabel()
        Me.TxtWebpage = New System.Windows.Forms.TextBox()
        Me.TxtMovil = New System.Windows.Forms.TextBox()
        Me.Label15 = New IntegraMenuUserC.uscLabel()
        Me.GrpBoxDatosBase = New System.Windows.Forms.GroupBox()
        Me.Label18 = New IntegraMenuUserC.uscLabel()
        Me.ChkDocuments = New System.Windows.Forms.CheckBox()
        Me.Label16 = New IntegraMenuUserC.uscLabel()
        Me.ChkEmployee = New System.Windows.Forms.CheckBox()
        Me.ChkSupplier = New System.Windows.Forms.CheckBox()
        Me.ChkCustomer = New System.Windows.Forms.CheckBox()
        Me.CmbBranches = New System.Windows.Forms.ComboBox()
        Me.ChkIsPrincipal = New System.Windows.Forms.CheckBox()
        Me.TxtAmadeusOfficeID = New System.Windows.Forms.TextBox()
        Me.CboCity = New System.Windows.Forms.ComboBox()
        Me.Label14 = New IntegraMenuUserC.uscLabel()
        Me.Label13 = New IntegraMenuUserC.uscLabel()
        Me.Label12 = New IntegraMenuUserC.uscLabel()
        Me.TxtFax = New System.Windows.Forms.TextBox()
        Me.TxtIataCode = New System.Windows.Forms.TextBox()
        Me.Label11 = New IntegraMenuUserC.uscLabel()
        Me.Label10 = New IntegraMenuUserC.uscLabel()
        Me.cboCompany = New System.Windows.Forms.ComboBox()
        Me.cboCostCenter = New System.Windows.Forms.ComboBox()
        Me.Label9 = New IntegraMenuUserC.uscLabel()
        Me.Label8 = New IntegraMenuUserC.uscLabel()
        Me.cboAgency = New System.Windows.Forms.ComboBox()
        Me.Label7 = New IntegraMenuUserC.uscLabel()
        Me.Label6 = New IntegraMenuUserC.uscLabel()
        Me.TxtPhone = New System.Windows.Forms.TextBox()
        Me.TxtAddress = New System.Windows.Forms.TextBox()
        Me.TxtName = New System.Windows.Forms.TextBox()
        Me.TxtPOBox = New System.Windows.Forms.TextBox()
        Me.TxtEmail = New System.Windows.Forms.TextBox()
        Me.Label5 = New IntegraMenuUserC.uscLabel()
        Me.Label4 = New IntegraMenuUserC.uscLabel()
        Me.Label3 = New IntegraMenuUserC.uscLabel()
        Me.Label2 = New IntegraMenuUserC.uscLabel()
        Me.Label1 = New IntegraMenuUserC.uscLabel()
        Me.TabBranch = New System.Windows.Forms.TabControl()
        Me.tabList = New System.Windows.Forms.TabPage()
        Me.grdListBranches = New System.Windows.Forms.DataGrid()
        Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
        Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn5 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn6 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridBoolColumn1 = New System.Windows.Forms.DataGridBoolColumn()
        Me.tabDetail = New System.Windows.Forms.TabPage()
        Me.GrpBox.SuspendLayout
        Me.GrpBoxDatosBase.SuspendLayout
        Me.TabBranch.SuspendLayout
        Me.tabList.SuspendLayout
        CType(Me.grdListBranches,System.ComponentModel.ISupportInitialize).BeginInit
        Me.tabDetail.SuspendLayout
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
        'GrpBox
        '
        Me.GrpBox.Controls.Add(Me.TxtCodeBranch)
        Me.GrpBox.Controls.Add(Me.Label17)
        Me.GrpBox.Controls.Add(Me.TxtWebpage)
        Me.GrpBox.Controls.Add(Me.TxtMovil)
        Me.GrpBox.Controls.Add(Me.Label15)
        Me.GrpBox.Controls.Add(Me.GrpBoxDatosBase)
        Me.GrpBox.Controls.Add(Me.ChkIsPrincipal)
        Me.GrpBox.Controls.Add(Me.TxtAmadeusOfficeID)
        Me.GrpBox.Controls.Add(Me.CboCity)
        Me.GrpBox.Controls.Add(Me.Label14)
        Me.GrpBox.Controls.Add(Me.Label13)
        Me.GrpBox.Controls.Add(Me.Label12)
        Me.GrpBox.Controls.Add(Me.TxtFax)
        Me.GrpBox.Controls.Add(Me.TxtIataCode)
        Me.GrpBox.Controls.Add(Me.Label11)
        Me.GrpBox.Controls.Add(Me.Label10)
        Me.GrpBox.Controls.Add(Me.cboCompany)
        Me.GrpBox.Controls.Add(Me.cboCostCenter)
        Me.GrpBox.Controls.Add(Me.Label9)
        Me.GrpBox.Controls.Add(Me.Label8)
        Me.GrpBox.Controls.Add(Me.cboAgency)
        Me.GrpBox.Controls.Add(Me.Label7)
        Me.GrpBox.Controls.Add(Me.Label6)
        Me.GrpBox.Controls.Add(Me.TxtPhone)
        Me.GrpBox.Controls.Add(Me.TxtAddress)
        Me.GrpBox.Controls.Add(Me.TxtName)
        Me.GrpBox.Controls.Add(Me.TxtPOBox)
        Me.GrpBox.Controls.Add(Me.TxtEmail)
        Me.GrpBox.Controls.Add(Me.Label5)
        Me.GrpBox.Controls.Add(Me.Label4)
        Me.GrpBox.Controls.Add(Me.Label3)
        Me.GrpBox.Controls.Add(Me.Label2)
        Me.GrpBox.Controls.Add(Me.Label1)
        Me.GrpBox.Location = New System.Drawing.Point(11, 10)
        Me.GrpBox.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.GrpBox.Name = "GrpBox"
        Me.GrpBox.Padding = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.GrpBox.Size = New System.Drawing.Size(1465, 1048)
        Me.GrpBox.TabIndex = 0
        Me.GrpBox.TabStop = false
        Me.GrpBox.Text = "Datos  Sucursal"
        '
        'TxtCodeBranch
        '
        Me.TxtCodeBranch.Location = New System.Drawing.Point(277, 76)
        Me.TxtCodeBranch.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.TxtCodeBranch.Name = "TxtCodeBranch"
        Me.TxtCodeBranch.Size = New System.Drawing.Size(359, 32)
        Me.TxtCodeBranch.TabIndex = 0
        '
        'Label17
        '
        Me.Label17.AutoSize = true
        Me.Label17.Location = New System.Drawing.Point(69, 82)
        Me.Label17.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(87, 26)
        Me.Label17.TabIndex = 37
        Me.Label17.Text = "Código "
        '
        'TxtWebpage
        '
        Me.TxtWebpage.Location = New System.Drawing.Point(277, 440)
        Me.TxtWebpage.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.TxtWebpage.Name = "TxtWebpage"
        Me.TxtWebpage.Size = New System.Drawing.Size(359, 32)
        Me.TxtWebpage.TabIndex = 7
        '
        'TxtMovil
        '
        Me.TxtMovil.Location = New System.Drawing.Point(277, 284)
        Me.TxtMovil.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.TxtMovil.Name = "TxtMovil"
        Me.TxtMovil.Size = New System.Drawing.Size(359, 32)
        Me.TxtMovil.TabIndex = 4
        '
        'Label15
        '
        Me.Label15.AutoSize = true
        Me.Label15.Location = New System.Drawing.Point(69, 874)
        Me.Label15.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(193, 26)
        Me.Label15.TabIndex = 36
        Me.Label15.Text = "Sucursal Principal "
        '
        'GrpBoxDatosBase
        '
        Me.GrpBoxDatosBase.Controls.Add(Me.Label18)
        Me.GrpBoxDatosBase.Controls.Add(Me.ChkDocuments)
        Me.GrpBoxDatosBase.Controls.Add(Me.Label16)
        Me.GrpBoxDatosBase.Controls.Add(Me.ChkEmployee)
        Me.GrpBoxDatosBase.Controls.Add(Me.ChkSupplier)
        Me.GrpBoxDatosBase.Controls.Add(Me.ChkCustomer)
        Me.GrpBoxDatosBase.Controls.Add(Me.CmbBranches)
        Me.GrpBoxDatosBase.Location = New System.Drawing.Point(685, 548)
        Me.GrpBoxDatosBase.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.GrpBoxDatosBase.Name = "GrpBoxDatosBase"
        Me.GrpBoxDatosBase.Padding = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.GrpBoxDatosBase.Size = New System.Drawing.Size(589, 304)
        Me.GrpBoxDatosBase.TabIndex = 16
        Me.GrpBoxDatosBase.TabStop = false
        Me.GrpBoxDatosBase.Text = "Datos Base "
        '
        'Label18
        '
        Me.Label18.AutoSize = true
        Me.Label18.Location = New System.Drawing.Point(69, 240)
        Me.Label18.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(239, 26)
        Me.Label18.TabIndex = 40
        Me.Label18.Text = "Documentos Contables"
        '
        'ChkDocuments
        '
        Me.ChkDocuments.Checked = true
        Me.ChkDocuments.CheckState = System.Windows.Forms.CheckState.Checked
        Me.ChkDocuments.Enabled = false
        Me.ChkDocuments.Location = New System.Drawing.Point(35, 240)
        Me.ChkDocuments.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.ChkDocuments.Name = "ChkDocuments"
        Me.ChkDocuments.Size = New System.Drawing.Size(52, 32)
        Me.ChkDocuments.TabIndex = 20
        '
        'Label16
        '
        Me.Label16.AutoSize = true
        Me.Label16.Location = New System.Drawing.Point(28, 56)
        Me.Label16.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(436, 26)
        Me.Label16.TabIndex = 39
        Me.Label16.Text = "Podra incluir datos de sucursales existentes"
        '
        'ChkEmployee
        '
        Me.ChkEmployee.Location = New System.Drawing.Point(399, 176)
        Me.ChkEmployee.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.ChkEmployee.Name = "ChkEmployee"
        Me.ChkEmployee.Size = New System.Drawing.Size(173, 48)
        Me.ChkEmployee.TabIndex = 19
        Me.ChkEmployee.Text = "Empleados"
        '
        'ChkSupplier
        '
        Me.ChkSupplier.Location = New System.Drawing.Point(191, 176)
        Me.ChkSupplier.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.ChkSupplier.Name = "ChkSupplier"
        Me.ChkSupplier.Size = New System.Drawing.Size(191, 48)
        Me.ChkSupplier.TabIndex = 18
        Me.ChkSupplier.Text = "Proveedores"
        '
        'ChkCustomer
        '
        Me.ChkCustomer.Location = New System.Drawing.Point(35, 176)
        Me.ChkCustomer.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.ChkCustomer.Name = "ChkCustomer"
        Me.ChkCustomer.Size = New System.Drawing.Size(139, 48)
        Me.ChkCustomer.TabIndex = 17
        Me.ChkCustomer.Text = "Clientes"
        '
        'CmbBranches
        '
        Me.CmbBranches.Location = New System.Drawing.Point(35, 112)
        Me.CmbBranches.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.CmbBranches.Name = "CmbBranches"
        Me.CmbBranches.Size = New System.Drawing.Size(515, 34)
        Me.CmbBranches.TabIndex = 16
        '
        'ChkIsPrincipal
        '
        Me.ChkIsPrincipal.Location = New System.Drawing.Point(277, 864)
        Me.ChkIsPrincipal.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.ChkIsPrincipal.Name = "ChkIsPrincipal"
        Me.ChkIsPrincipal.Size = New System.Drawing.Size(35, 48)
        Me.ChkIsPrincipal.TabIndex = 15
        '
        'TxtAmadeusOfficeID
        '
        Me.TxtAmadeusOfficeID.Location = New System.Drawing.Point(277, 596)
        Me.TxtAmadeusOfficeID.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.TxtAmadeusOfficeID.Name = "TxtAmadeusOfficeID"
        Me.TxtAmadeusOfficeID.Size = New System.Drawing.Size(359, 32)
        Me.TxtAmadeusOfficeID.TabIndex = 10
        '
        'CboCity
        '
        Me.CboCity.Location = New System.Drawing.Point(277, 648)
        Me.CboCity.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.CboCity.Name = "CboCity"
        Me.CboCity.Size = New System.Drawing.Size(359, 34)
        Me.CboCity.TabIndex = 11
        '
        'Label14
        '
        Me.Label14.AutoSize = true
        Me.Label14.Location = New System.Drawing.Point(69, 598)
        Me.Label14.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(190, 26)
        Me.Label14.TabIndex = 28
        Me.Label14.Text = "AmadeusOfficeID "
        Me.Label14.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label13
        '
        Me.Label13.AutoSize = true
        Me.Label13.Location = New System.Drawing.Point(69, 650)
        Me.Label13.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(87, 26)
        Me.Label13.TabIndex = 27
        Me.Label13.Text = "Ciudad "
        Me.Label13.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label12
        '
        Me.Label12.AutoSize = true
        Me.Label12.Location = New System.Drawing.Point(69, 546)
        Me.Label12.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(129, 26)
        Me.Label12.TabIndex = 26
        Me.Label12.Text = "Código Iata "
        Me.Label12.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'TxtFax
        '
        Me.TxtFax.Location = New System.Drawing.Point(277, 492)
        Me.TxtFax.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.TxtFax.Name = "TxtFax"
        Me.TxtFax.Size = New System.Drawing.Size(359, 32)
        Me.TxtFax.TabIndex = 8
        '
        'TxtIataCode
        '
        Me.TxtIataCode.Location = New System.Drawing.Point(277, 544)
        Me.TxtIataCode.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.TxtIataCode.Name = "TxtIataCode"
        Me.TxtIataCode.Size = New System.Drawing.Size(359, 32)
        Me.TxtIataCode.TabIndex = 9
        '
        'Label11
        '
        Me.Label11.AutoSize = true
        Me.Label11.Location = New System.Drawing.Point(69, 338)
        Me.Label11.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(80, 26)
        Me.Label11.TabIndex = 22
        Me.Label11.Text = "E-Mail "
        Me.Label11.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label10
        '
        Me.Label10.AutoSize = true
        Me.Label10.Location = New System.Drawing.Point(69, 812)
        Me.Label10.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(176, 26)
        Me.Label10.TabIndex = 21
        Me.Label10.Text = "Centro de Costo "
        Me.Label10.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'cboCompany
        '
        Me.cboCompany.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboCompany.Location = New System.Drawing.Point(277, 756)
        Me.cboCompany.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.cboCompany.Name = "cboCompany"
        Me.cboCompany.Size = New System.Drawing.Size(359, 34)
        Me.cboCompany.TabIndex = 13
        '
        'cboCostCenter
        '
        Me.cboCostCenter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboCostCenter.Location = New System.Drawing.Point(277, 810)
        Me.cboCostCenter.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.cboCostCenter.Name = "cboCostCenter"
        Me.cboCostCenter.Size = New System.Drawing.Size(359, 34)
        Me.cboCostCenter.TabIndex = 14
        '
        'Label9
        '
        Me.Label9.AutoSize = true
        Me.Label9.Location = New System.Drawing.Point(69, 758)
        Me.Label9.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(118, 26)
        Me.Label9.TabIndex = 18
        Me.Label9.Text = "Compañía "
        Me.Label9.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label8
        '
        Me.Label8.AutoSize = true
        Me.Label8.Location = New System.Drawing.Point(69, 704)
        Me.Label8.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(97, 26)
        Me.Label8.TabIndex = 17
        Me.Label8.Text = "Agencia "
        Me.Label8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'cboAgency
        '
        Me.cboAgency.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboAgency.Location = New System.Drawing.Point(277, 702)
        Me.cboAgency.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.cboAgency.Name = "cboAgency"
        Me.cboAgency.Size = New System.Drawing.Size(359, 34)
        Me.cboAgency.TabIndex = 12
        '
        'Label7
        '
        Me.Label7.AutoSize = true
        Me.Label7.Location = New System.Drawing.Point(69, 442)
        Me.Label7.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(137, 26)
        Me.Label7.TabIndex = 14
        Me.Label7.Text = "Pagina Web "
        Me.Label7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label6
        '
        Me.Label6.AutoSize = true
        Me.Label6.Location = New System.Drawing.Point(69, 494)
        Me.Label6.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(54, 26)
        Me.Label6.TabIndex = 13
        Me.Label6.Text = "Fax "
        Me.Label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'TxtPhone
        '
        Me.TxtPhone.Location = New System.Drawing.Point(277, 232)
        Me.TxtPhone.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.TxtPhone.Name = "TxtPhone"
        Me.TxtPhone.Size = New System.Drawing.Size(359, 32)
        Me.TxtPhone.TabIndex = 3
        '
        'TxtAddress
        '
        Me.TxtAddress.Location = New System.Drawing.Point(277, 180)
        Me.TxtAddress.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.TxtAddress.Name = "TxtAddress"
        Me.TxtAddress.Size = New System.Drawing.Size(429, 32)
        Me.TxtAddress.TabIndex = 2
        '
        'TxtName
        '
        Me.TxtName.Location = New System.Drawing.Point(277, 128)
        Me.TxtName.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.TxtName.Name = "TxtName"
        Me.TxtName.Size = New System.Drawing.Size(429, 32)
        Me.TxtName.TabIndex = 1
        '
        'TxtPOBox
        '
        Me.TxtPOBox.Location = New System.Drawing.Point(277, 388)
        Me.TxtPOBox.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.TxtPOBox.Name = "TxtPOBox"
        Me.TxtPOBox.Size = New System.Drawing.Size(359, 32)
        Me.TxtPOBox.TabIndex = 6
        '
        'TxtEmail
        '
        Me.TxtEmail.Location = New System.Drawing.Point(277, 336)
        Me.TxtEmail.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.TxtEmail.Name = "TxtEmail"
        Me.TxtEmail.Size = New System.Drawing.Size(359, 32)
        Me.TxtEmail.TabIndex = 5
        '
        'Label5
        '
        Me.Label5.AutoSize = true
        Me.Label5.Location = New System.Drawing.Point(69, 390)
        Me.Label5.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(170, 26)
        Me.Label5.TabIndex = 4
        Me.Label5.Text = "Apartado Aereo "
        Me.Label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label4
        '
        Me.Label4.AutoSize = true
        Me.Label4.Location = New System.Drawing.Point(69, 286)
        Me.Label4.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(158, 26)
        Me.Label4.TabIndex = 3
        Me.Label4.Text = "Teléfono Móvil "
        Me.Label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label3
        '
        Me.Label3.AutoSize = true
        Me.Label3.Location = New System.Drawing.Point(69, 234)
        Me.Label3.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(101, 26)
        Me.Label3.TabIndex = 2
        Me.Label3.Text = "Teléfono "
        Me.Label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label2
        '
        Me.Label2.AutoSize = true
        Me.Label2.Location = New System.Drawing.Point(69, 182)
        Me.Label2.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(109, 26)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Dirección "
        Me.Label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label1
        '
        Me.Label1.AutoSize = true
        Me.Label1.Location = New System.Drawing.Point(69, 130)
        Me.Label1.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(96, 26)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Nombre "
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'TabBranch
        '
        Me.TabBranch.Controls.Add(Me.tabList)
        Me.TabBranch.Controls.Add(Me.tabDetail)
        Me.TabBranch.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TabBranch.Location = New System.Drawing.Point(0, 59)
        Me.TabBranch.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.TabBranch.Name = "TabBranch"
        Me.TabBranch.SelectedIndex = 0
        Me.TabBranch.Size = New System.Drawing.Size(1710, 1319)
        Me.TabBranch.TabIndex = 0
        '
        'tabList
        '
        Me.tabList.Controls.Add(Me.grdListBranches)
        Me.tabList.Location = New System.Drawing.Point(8, 40)
        Me.tabList.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.tabList.Name = "tabList"
        Me.tabList.Size = New System.Drawing.Size(1694, 1271)
        Me.tabList.TabIndex = 0
        Me.tabList.Text = "Lista"
        '
        'grdListBranches
        '
        Me.grdListBranches.DataMember = ""
        Me.grdListBranches.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grdListBranches.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.grdListBranches.Location = New System.Drawing.Point(0, 0)
        Me.grdListBranches.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.grdListBranches.Name = "grdListBranches"
        Me.grdListBranches.ReadOnly = true
        Me.grdListBranches.Size = New System.Drawing.Size(1694, 1271)
        Me.grdListBranches.TabIndex = 0
        Me.grdListBranches.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
        '
        'DataGridTableStyle1
        '
        Me.DataGridTableStyle1.DataGrid = Me.grdListBranches
        Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3, Me.DataGridTextBoxColumn4, Me.DataGridTextBoxColumn5, Me.DataGridTextBoxColumn6, Me.DataGridBoolColumn1})
        Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.DataGridTableStyle1.ReadOnly = true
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
        Me.DataGridTextBoxColumn2.HeaderText = "Nombre"
        Me.DataGridTextBoxColumn2.ReadOnly = true
        Me.DataGridTextBoxColumn2.Width = 200
        '
        'DataGridTextBoxColumn3
        '
        Me.DataGridTextBoxColumn3.Format = ""
        Me.DataGridTextBoxColumn3.FormatInfo = Nothing
        Me.DataGridTextBoxColumn3.HeaderText = "Dirección"
        Me.DataGridTextBoxColumn3.ReadOnly = true
        Me.DataGridTextBoxColumn3.Width = 170
        '
        'DataGridTextBoxColumn4
        '
        Me.DataGridTextBoxColumn4.Format = ""
        Me.DataGridTextBoxColumn4.FormatInfo = Nothing
        Me.DataGridTextBoxColumn4.HeaderText = "Teléfono"
        Me.DataGridTextBoxColumn4.ReadOnly = true
        Me.DataGridTextBoxColumn4.Width = 80
        '
        'DataGridTextBoxColumn5
        '
        Me.DataGridTextBoxColumn5.Format = ""
        Me.DataGridTextBoxColumn5.FormatInfo = Nothing
        Me.DataGridTextBoxColumn5.HeaderText = "E-Mail"
        Me.DataGridTextBoxColumn5.ReadOnly = true
        Me.DataGridTextBoxColumn5.Width = 150
        '
        'DataGridTextBoxColumn6
        '
        Me.DataGridTextBoxColumn6.Format = ""
        Me.DataGridTextBoxColumn6.FormatInfo = Nothing
        Me.DataGridTextBoxColumn6.HeaderText = "AgencyID"
        Me.DataGridTextBoxColumn6.ReadOnly = true
        Me.DataGridTextBoxColumn6.Width = 0
        '
        'DataGridBoolColumn1
        '
        Me.DataGridBoolColumn1.HeaderText = "Principal"
        Me.DataGridBoolColumn1.ReadOnly = true
        Me.DataGridBoolColumn1.Width = 65
        '
        'tabDetail
        '
        Me.tabDetail.Controls.Add(Me.GrpBox)
        Me.tabDetail.Location = New System.Drawing.Point(8, 40)
        Me.tabDetail.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.tabDetail.Name = "tabDetail"
        Me.tabDetail.Size = New System.Drawing.Size(1694, 1271)
        Me.tabDetail.TabIndex = 1
        Me.tabDetail.Text = "Detalle"
        '
        'FrmTravelAgencyBranch
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(13!, 26!)
        Me.Controls.Add(Me.TabBranch)
        Me.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.Name = "FrmTravelAgencyBranch"
        Me.Size = New System.Drawing.Size(1710, 1378)
        Me.Controls.SetChildIndex(Me.TabBranch, 0)
        Me.GrpBox.ResumeLayout(false)
        Me.GrpBox.PerformLayout
        Me.GrpBoxDatosBase.ResumeLayout(false)
        Me.GrpBoxDatosBase.PerformLayout
        Me.TabBranch.ResumeLayout(false)
        Me.tabList.ResumeLayout(false)
        CType(Me.grdListBranches,System.ComponentModel.ISupportInitialize).EndInit
        Me.tabDetail.ResumeLayout(false)
        Me.ResumeLayout(false)

End Sub

#End Region

#Region "Variable"
        Private mintRowCount As Integer
        Private mintID As Integer
        Private mintIsPrincipal As Integer
        Private mblnNew As Boolean
#End Region

        Private Sub FrmTravelAgencyBranch_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load


            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)

            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)

            Call gTlbSaveToolBarState(Me.Name)

            Me.tabDetail.Enabled = False

            Call ListTravelAgencyBranches()

        End Sub

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                    Call gFirstitem(Me.grdListBranches)
                    Call EditItem()
                Case 1 'Anterior
                    Call gPrevItem(Me.grdListBranches)
                    Call EditItem()
                Case 2 'Siguiente
                    Call gNextItem(Me.grdListBranches, mintRowCount)
                    Call EditItem()
                Case 3 'Ultimo
                    Call gLastItem(Me.grdListBranches, mintRowCount)
                    Call EditItem()
                Case 4 'Buscar
                    'Call Search()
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
                    Me.TabBranch.SelectedTab = Me.tabDetail
                Case 7 'Grabar
                    Call Save()
                Case 8 'Deshacer
                    Call gTlbActivateNavigation()

                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)

                    Call gTlbSaveToolBarState(Me.Name)

                    Me.tabDetail.Enabled = False
                    Me.TabBranch.SelectedTab = Me.tabList

                Case 9 'Borrar
                    'Call DeleteItem()
                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub

        Private Sub ListTravelAgencyBranches()

            Dim objTravelAgencyBranches As New TravelAgencies.clsTravelAgencyBranches
            Dim dsTravelAgencyBranches As DataSet
            Dim intIndex As Integer

            Try
                objTravelAgencyBranches.UdlFileName = gstrBackOfficeUDLName
                objTravelAgencyBranches.AgencyID = gintTravelAgencyID
                objTravelAgencyBranches.CompanyID = 0
                objTravelAgencyBranches.Name = ""
                dsTravelAgencyBranches = objTravelAgencyBranches.List

                mintRowCount = dsTravelAgencyBranches.Tables(0).Rows.Count - 1

                Me.grdListBranches.DataSource = dsTravelAgencyBranches.Tables(0)
                Me.grdListBranches.TableStyles(0).MappingName = dsTravelAgencyBranches.Tables(0).TableName
                Me.grdListBranches.TableStyles(0).GridColumnStyles(0).MappingName = "ID"
                Me.grdListBranches.TableStyles(0).GridColumnStyles(1).MappingName = "Name"
                Me.grdListBranches.TableStyles(0).GridColumnStyles(2).MappingName = "Address"
                Me.grdListBranches.TableStyles(0).GridColumnStyles(3).MappingName = "Phone"
                Me.grdListBranches.TableStyles(0).GridColumnStyles(4).MappingName = "Email"
                Me.grdListBranches.TableStyles(0).GridColumnStyles(5).MappingName = "AgencyID"
                Me.grdListBranches.TableStyles(0).GridColumnStyles(6).MappingName = "IsPrincipal"

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objTravelAgencyBranches = Nothing
            End Try
        End Sub

        Function ListCities()
            Dim objCities As New Cities.clsCities
            Dim dsCities As New DataSet

            Try
                objCities.UdlFileName = gstrBackOfficeUDLName
                objCities.CountryIataCode = ""
                objCities.Name = ""
                objCities.IataCode = ""
                dsCities = objCities.List

                Me.CboCity.DataSource = dsCities.Tables(0)
                Me.CboCity.DisplayMember = "Name"
                Me.CboCity.ValueMember = "IATACode"

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objCities = Nothing
            End Try
        End Function

        Function ListCostCenters()
            Dim objCostCenters As CostCenters.clsCostCenters
            Dim dsCostCenter As DataSet
            Dim objRow As DataRow

            If cboCostCenter.Items.Count = 0 Then
                Try
                    objCostCenters = New CostCenters.clsCostCenters
                    dsCostCenter = New DataSet

                    objCostCenters.UdlFileName = gstrBackOfficeUDLName
                    objCostCenters.TravelAgencyID = gintTravelAgencyID
                    objCostCenters.Name = ""
                    objCostCenters.Code = ""

                    dsCostCenter = objCostCenters.List

                    objRow = dsCostCenter.Tables(0).NewRow
                    objRow("ID") = "0"
                    objRow("Code") = "Ninguno"
                    dsCostCenter.Tables(0).Rows.Add(objRow)

                    Me.cboCostCenter.DataSource = Nothing

                    Me.cboCostCenter.Items.Clear()
                    Me.cboCostCenter.DataSource = dsCostCenter.Tables(0)
                    Me.cboCostCenter.DisplayMember = "Code"
                    Me.cboCostCenter.ValueMember = "ID"

                    Me.cboCostCenter.SelectedValue = 0

                Catch ex As Exception
                    MessageBox.Show(ex.Message, Me.Text)
                Finally
                    objCostCenters = Nothing
                End Try
            End If

        End Function

        Function ListAgencies()
            Dim objTravelAgencies As New TravelAgencies.clsTravelAgencies
            Dim dsTravelAgencies As New DataSet

            Try
                objTravelAgencies.UdlFileName = gstrBackOfficeUDLName
                objTravelAgencies.GroupID = "0"
                objTravelAgencies.Name = ""
                dsTravelAgencies = objTravelAgencies.List

                Me.cboAgency.DataSource = dsTravelAgencies.Tables(0)
                Me.cboAgency.DisplayMember = "Name"
                Me.cboAgency.ValueMember = "ID"

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objTravelAgencies = Nothing
            End Try
        End Function

        Function ListCompanies(Optional ByVal strName As String = "", Optional ByVal strNit As String = "")
            Dim objCompanies As New CountableCompanies.clsCountableCompanies
            Dim dsCompanies As New DataSet

            Try
                objCompanies.UdlFileName = gstrBackOfficeUDLName
                objCompanies.TravelAgencyID = gintTravelAgencyID
                objCompanies.Name = strName
                objCompanies.NIT = strNit

                dsCompanies = objCompanies.List

                mintRowCount = dsCompanies.Tables(0).Rows.Count - 1

                Me.cboCompany.DataSource = dsCompanies.Tables(0)
                Me.cboCompany.DisplayMember = "Name"
                Me.cboCompany.ValueMember = "ID"

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objCompanies = Nothing
            End Try
        End Function

        Private Sub mListBranches()
            Dim objTravelAgencyBranches As New TravelAgencies.clsTravelAgencyBranches
            Dim dsTravelAgencyBranches As DataSet
            Dim intIndex As Integer

            Try
                objTravelAgencyBranches.UdlFileName = gstrBackOfficeUDLName
                objTravelAgencyBranches.AgencyID = gintTravelAgencyID
                objTravelAgencyBranches.Name = "%"

                dsTravelAgencyBranches = objTravelAgencyBranches.List


                Me.CmbBranches.DataSource = Nothing
                Me.CmbBranches.Items.Clear()

                Me.CmbBranches.DataSource = dsTravelAgencyBranches.Tables(0)
                Me.CmbBranches.DisplayMember = "Name"
                Me.CmbBranches.ValueMember = "ID"

            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                objTravelAgencyBranches = Nothing
                dsTravelAgencyBranches = Nothing
            End Try

        End Sub

        Private Sub NewItem()

            Me.tabDetail.Enabled = True
            Me.TabBranch.SelectedTab = Me.tabDetail
            Me.GrpBoxDatosBase.Visible = True
            ' Me.CmbBranches.Enabled = False
            Me.TxtCodeBranch.Enabled = True

            Call ListCities()
            Call ListCostCenters()
            Call ListAgencies()
            Call ListCompanies()
            Call mListBranches()

            mblnNew = True

            Me.TxtCodeBranch.Text = ""
            Me.TxtName.Text = ""
            Me.TxtAddress.Text = ""
            Me.TxtPhone.Text = ""
            Me.TxtMovil.Text = ""
            Me.TxtEmail.Text = ""
            Me.TxtPOBox.Text = ""
            Me.TxtWebpage.Text = ""
            Me.TxtFax.Text = ""
            Me.TxtAmadeusOfficeID.Text = ""
            Me.TxtIataCode.Text = ""
            Me.cboCostCenter.SelectedIndex = 0
            Me.CboCity.SelectedIndex = 0
            Me.cboAgency.SelectedIndex = 0
            Me.cboCompany.SelectedIndex = 0
            Me.CmbBranches.SelectedIndex = 0
            Me.ChkIsPrincipal.Checked = False
            Me.ChkCustomer.Checked = False
            Me.ChkSupplier.Checked = False
            Me.ChkEmployee.Checked = False
            'Me.ChkDocuments.Checked = False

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

            Dim objTravelAgenciesBranches As New TravelAgencies.clsTravelAgencyBranches

            Me.GrpBoxDatosBase.Visible = False
            Me.TxtCodeBranch.Enabled = False

            Call ListCities()
            Call ListCostCenters()
            Call ListAgencies()
            Call ListCompanies()
            mblnNew = False

            Try

                mintID = Me.grdListBranches.Item(Me.grdListBranches.CurrentCell.RowNumber, 0)

                With objTravelAgenciesBranches

                    .UdlFileName = gstrBackOfficeUDLName
                    .ID = mintID
                    .Load()

                    Me.TxtCodeBranch.Text = objTravelAgenciesBranches.ID
                    Me.TxtName.Text = objTravelAgenciesBranches.Name
                    Me.TxtAddress.Text = objTravelAgenciesBranches.Address
                    Me.TxtPhone.Text = objTravelAgenciesBranches.Phone
                    Me.TxtMovil.Text = objTravelAgenciesBranches.Mobile
                    Me.TxtEmail.Text = objTravelAgenciesBranches.Email
                    Me.TxtPOBox.Text = objTravelAgenciesBranches.POBox
                    Me.TxtWebpage.Text = objTravelAgenciesBranches.WebPage
                    Me.TxtFax.Text = objTravelAgenciesBranches.Fax
                    Me.TxtAmadeusOfficeID.Text = objTravelAgenciesBranches.AmadeusOfficeID
                    Me.TxtIataCode.Text = objTravelAgenciesBranches.IataCode
                    Me.ChkIsPrincipal.Checked = CType(objTravelAgenciesBranches.IsPrincipal, Boolean)
                    Me.CboCity.SelectedValue = objTravelAgenciesBranches.CityIataCode
                    Me.cboCostCenter.SelectedValue = objTravelAgenciesBranches.CostCenter
                    Me.cboAgency.SelectedValue = objTravelAgenciesBranches.AgencyID
                    Me.cboCompany.SelectedValue = objTravelAgenciesBranches.CompanyID

                End With
            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objTravelAgenciesBranches = Nothing
            End Try
        End Sub

        Private Sub Save()
            Dim intprincipal As Integer
            Dim objTravelAgencyBranch As TravelAgencies.clsTravelAgencyBranches


            If mValidate() = True Then
                Try
                    objTravelAgencyBranch = New TravelAgencies.clsTravelAgencyBranches
                    With objTravelAgencyBranch

                        .UdlFileName = gstrBackOfficeUDLName
                        .UdlFileNameAut = gstrAutheticationUDLName
                        .ID = Me.TxtCodeBranch.Text
                        .Name = Me.TxtName.Text
                        .Address = Me.TxtAddress.Text
                        .Phone = Me.TxtPhone.Text
                        .Mobile = Me.TxtMovil.Text
                        .Email = Me.TxtEmail.Text
                        .POBox = Me.TxtPOBox.Text
                        .WebPage = Me.TxtWebpage.Text
                        .Fax = Me.TxtFax.Text
                        .AgencyID = Me.cboAgency.SelectedValue
                        .CompanyID = Me.cboCompany.SelectedValue
                        .CityIataCode = Me.CboCity.SelectedValue
                        .IataCode = Me.TxtIataCode.Text
                        .AmadeusOfficeID = Me.TxtAmadeusOfficeID.Text
                        .CostCenter = Me.cboCostCenter.SelectedValue

                        If Me.ChkIsPrincipal.Checked = True Then
                            .IsPrincipal = True
                        Else
                            .IsPrincipal = False
                        End If

                        If Me.ChkCustomer.Checked = True Then
                            .MapCustomers = True
                        End If

                        If Me.ChkSupplier.Checked = True Then
                            .MapSuppliers = True
                        End If

                        If Me.ChkEmployee.Checked = True Then
                            .MapEmployees = True
                        End If

                        If Me.ChkDocuments.Checked = True Then
                            .MapDocuments = True
                        End If

                        .ReferenceBranchID = Me.CmbBranches.SelectedValue

                        .IsNew = mblnNew

                        .Save()

                    End With

                    Call gTlbActivateNavigation()

                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

                    Call gTlbSaveToolBarState(Me.Name)

                    Call ListTravelAgencyBranches()

                    Me.tabDetail.Enabled = False
                    Me.TabBranch.SelectedTab = Me.tabList

                Catch ex As Exception
                    MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Finally
                    objTravelAgencyBranch = Nothing

                    Me.TabBranch.SelectedTab = Me.tabList
                End Try
            End If
        End Sub

        Private Function mValidate() As Boolean

            Dim objTravelAgencyBranch As TravelAgencies.clsTravelAgencyBranches
            Dim intPrincipal As Integer
            Dim intExist As Integer

            mValidate = True

            If Len(Me.TxtCodeBranch.Text) = 0 Then
                MessageBox.Show("Por favor digite el Código de la sucursal", "Código!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                mValidate = False
                Exit Function
            End If

            If Not IsNumeric(Me.TxtCodeBranch.Text) Then
                MessageBox.Show("Código no válido", "Código!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                mValidate = False
                Exit Function
            End If

            objTravelAgencyBranch = New TravelAgencies.clsTravelAgencyBranches

            Try
                With objTravelAgencyBranch

                    .UdlFileName = gstrBackOfficeUDLName
                    .ID = Me.TxtCodeBranch.Text

                    intPrincipal = .Principal(intExist)

                End With

                If intExist > 0 And mblnNew = True Then
                    MessageBox.Show("Ya existe este una sucursal con ese código", "Código!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                    mValidate = False
                    Exit Function
                End If

                If Len(Me.TxtName.Text) = 0 Then
                    MessageBox.Show("Falta el Nombre de la sucursal", "Nombre!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                    mValidate = False
                    Exit Function
                End If

                If Len(Me.TxtAddress.Text) = 0 Then
                    MessageBox.Show("Falta la Dirección de la sucursal", "Dirrección!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                    mValidate = False
                    Exit Function
                End If

                If Len(Me.TxtPhone.Text) = 0 Then
                    MessageBox.Show("Falta el Número de Teléfono de la sucursal", "Teléfono!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                    mValidate = False
                    Exit Function
                End If

                If Len(Me.TxtFax.Text) = 0 Then
                    MessageBox.Show("Falta el Número del Fax de la sucursal", "Fax!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                    mValidate = False
                    Exit Function
                End If

                If Len(Me.TxtAmadeusOfficeID.Text) = 0 Then
                    MessageBox.Show("Falta el AmadeusOfficeID de la sucursal", "AmadeusOfficeID!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                    mValidate = False
                    Exit Function
                End If

                If Len(Me.TxtIataCode.Text) = 0 Then
                    MessageBox.Show("Falta el Código IATA de la sucursal", "Código IATA!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                    mValidate = False
                    Exit Function
                End If

                If intPrincipal > 0 Then
                    If intPrincipal <> mintID Then
                        If Me.ChkIsPrincipal.Checked = True Then
                            MessageBox.Show("Ya existe una sucursal como Principal", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                            mValidate = False
                            Exit Function
                        End If
                    End If
                End If

                If mblnNew = True Then
                    If MsgBox("La sucursal de referencia seleccionada es : " & Me.CmbBranches.Text & " ¿ Está seguro ?", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then

                    Else
                        mValidate = False
                        Exit Function
                    End If
                End If

            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

            Finally
                objTravelAgencyBranch = Nothing
            End Try

        End Function
        Private Sub TabBranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles TabBranch.SelectedIndexChanged
            If Me.TabBranch.SelectedTab Is Me.tabDetail Then
                If Me.grdListBranches.DataSource.Rows.Count > 0 Then
                    Call EditItem()
                End If
            End If
        End Sub

        Private Sub ChkCustomer_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles ChkCustomer.Click
            Me.CmbBranches.Enabled = True
        End Sub

        Private Sub ChkDocuments_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles ChkDocuments.Click
            Me.CmbBranches.Enabled = True
        End Sub

        Private Sub ChkEmployee_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles ChkEmployee.Click
            Me.CmbBranches.Enabled = True
        End Sub

        Private Sub ChkSupplier_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles ChkSupplier.Click
            Me.CmbBranches.Enabled = True
        End Sub

    End Class

End Namespace
