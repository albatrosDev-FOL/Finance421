Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Administration
    Public Class frmInitialCountableBalances
        Inherits IntegraMenuUserC.ucIntegraBase


        Public Event Desechar(ByVal TagID As Integer)
        Private objDatabase As DataBaseCompV2.clsDbOperation
        Private objParameters As Collection
        Private objParameters1 As Collection
        Private objAccount As Accounts.clsAccounts
        Private frmPrim As frmMain
        Private mobjThridParty As ThirdParties.clsThirdParties
        Private mintThirdID As Integer
        Private mintAccId As Integer
        Private mblnActiva As Boolean
        Private intOficina As Integer
        Private datFecCierre As Date
        Private dsLista As DataSet
        Private dsCuenta As DataSet
        Private datClosed As Date
        Private objDateOfClosing As CountableMovement.clDateOfClosing
        Private blnGuardaSaldo As Integer = 0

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
        Friend WithEvents TabList As System.Windows.Forms.TabPage
        Friend WithEvents tabDetail As System.Windows.Forms.TabPage
        Friend WithEvents grbDetalle As System.Windows.Forms.GroupBox
        Friend WithEvents lblSucursal As IntegraMenuUserC.uscLabel
        Friend WithEvents cboCostCenter As System.Windows.Forms.ComboBox
        Friend WithEvents lblAccountName As IntegraMenuUserC.uscLabel
        Friend WithEvents lblThird As IntegraMenuUserC.uscLabel
        Friend WithEvents cmdFindThird As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents Label12 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtThirdParty As System.Windows.Forms.TextBox
        Friend WithEvents Label11 As IntegraMenuUserC.uscLabel
        Friend WithEvents cmdFindAccount As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtAuxiliar As System.Windows.Forms.TextBox
        Friend WithEvents txtSub As System.Windows.Forms.TextBox
        Friend WithEvents txtGreater As System.Windows.Forms.TextBox
        Friend WithEvents txtGoup As System.Windows.Forms.TextBox
        Friend WithEvents txtClass As System.Windows.Forms.TextBox
        Friend WithEvents Label8 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtValue As System.Windows.Forms.TextBox
        Friend WithEvents Label13 As IntegraMenuUserC.uscLabel
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents cmdBorrar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents grdCuenta As System.Windows.Forms.DataGrid
        Friend WithEvents grdList As System.Windows.Forms.DataGrid
        Friend WithEvents Label4 As IntegraMenuUserC.uscLabel
        Friend WithEvents cboCompany As System.Windows.Forms.ComboBox
        Friend WithEvents lblNaturaleza As IntegraMenuUserC.uscLabel
        Friend WithEvents dtpFecCierre As System.Windows.Forms.DateTimePicker
        Friend WithEvents Label1 As IntegraMenuUserC.uscLabel
        Friend WithEvents cmdMayoriza As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn4 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTableStyle2 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn5 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn6 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn7 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn8 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn9 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn10 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn11 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents cmdAdicionar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents DataGridTextBoxColumn12 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents Label2 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtControl As System.Windows.Forms.TextBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmInitialCountableBalances))
        Me.tabListDetail = New System.Windows.Forms.TabControl()
        Me.TabList = New System.Windows.Forms.TabPage()
        Me.txtControl = New System.Windows.Forms.TextBox()
        Me.Label2 = New IntegraMenuUserC.uscLabel()
        Me.cboCompany = New System.Windows.Forms.ComboBox()
        Me.Label4 = New IntegraMenuUserC.uscLabel()
        Me.grdList = New System.Windows.Forms.DataGrid()
        Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
        Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn12 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.tabDetail = New System.Windows.Forms.TabPage()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.grdCuenta = New System.Windows.Forms.DataGrid()
        Me.DataGridTableStyle2 = New System.Windows.Forms.DataGridTableStyle()
        Me.DataGridTextBoxColumn5 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn6 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn7 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn8 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn9 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn10 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn11 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.cmdBorrar = New IntegraMenuUserC.uscIntegraBoton()
        Me.grbDetalle = New System.Windows.Forms.GroupBox()
        Me.cmdMayoriza = New IntegraMenuUserC.uscIntegraBoton()
        Me.Label1 = New IntegraMenuUserC.uscLabel()
        Me.dtpFecCierre = New System.Windows.Forms.DateTimePicker()
        Me.cmdAdicionar = New IntegraMenuUserC.uscIntegraBoton()
        Me.lblNaturaleza = New IntegraMenuUserC.uscLabel()
        Me.txtValue = New System.Windows.Forms.TextBox()
        Me.Label13 = New IntegraMenuUserC.uscLabel()
        Me.lblSucursal = New IntegraMenuUserC.uscLabel()
        Me.cboCostCenter = New System.Windows.Forms.ComboBox()
        Me.lblAccountName = New IntegraMenuUserC.uscLabel()
        Me.lblThird = New IntegraMenuUserC.uscLabel()
        Me.cmdFindThird = New IntegraMenuUserC.uscIntegraBoton()
        Me.Label12 = New IntegraMenuUserC.uscLabel()
        Me.txtThirdParty = New System.Windows.Forms.TextBox()
        Me.Label11 = New IntegraMenuUserC.uscLabel()
        Me.cmdFindAccount = New IntegraMenuUserC.uscIntegraBoton()
        Me.txtAuxiliar = New System.Windows.Forms.TextBox()
        Me.txtSub = New System.Windows.Forms.TextBox()
        Me.txtGreater = New System.Windows.Forms.TextBox()
        Me.txtGoup = New System.Windows.Forms.TextBox()
        Me.txtClass = New System.Windows.Forms.TextBox()
        Me.Label8 = New IntegraMenuUserC.uscLabel()
        Me.tabListDetail.SuspendLayout
        Me.TabList.SuspendLayout
        CType(Me.grdList,System.ComponentModel.ISupportInitialize).BeginInit
        Me.tabDetail.SuspendLayout
        Me.GroupBox1.SuspendLayout
        CType(Me.grdCuenta,System.ComponentModel.ISupportInitialize).BeginInit
        Me.grbDetalle.SuspendLayout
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
        Me.tabListDetail.Controls.Add(Me.TabList)
        Me.tabListDetail.Controls.Add(Me.tabDetail)
        Me.tabListDetail.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tabListDetail.Location = New System.Drawing.Point(0, 59)
        Me.tabListDetail.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.tabListDetail.Name = "tabListDetail"
        Me.tabListDetail.SelectedIndex = 0
        Me.tabListDetail.Size = New System.Drawing.Size(1774, 1110)
        Me.tabListDetail.TabIndex = 0
        '
        'TabList
        '
        Me.TabList.Controls.Add(Me.txtControl)
        Me.TabList.Controls.Add(Me.Label2)
        Me.TabList.Controls.Add(Me.cboCompany)
        Me.TabList.Controls.Add(Me.Label4)
        Me.TabList.Controls.Add(Me.grdList)
        Me.TabList.Location = New System.Drawing.Point(8, 40)
        Me.TabList.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.TabList.Name = "TabList"
        Me.TabList.Size = New System.Drawing.Size(1758, 1062)
        Me.TabList.TabIndex = 0
        Me.TabList.Text = "Lista"
        '
        'txtControl
        '
        Me.txtControl.Location = New System.Drawing.Point(1152, 901)
        Me.txtControl.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.txtControl.Name = "txtControl"
        Me.txtControl.Size = New System.Drawing.Size(246, 32)
        Me.txtControl.TabIndex = 6
        Me.txtControl.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label2
        '
        Me.Label2.AutoSize = true
        Me.Label2.Location = New System.Drawing.Point(809, 905)
        Me.Label2.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(176, 26)
        Me.Label2.TabIndex = 5
        Me.Label2.Text = "Suma de Control"
        '
        'cboCompany
        '
        Me.cboCompany.Location = New System.Drawing.Point(265, 20)
        Me.cboCompany.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.cboCompany.Name = "cboCompany"
        Me.cboCompany.Size = New System.Drawing.Size(771, 34)
        Me.cboCompany.TabIndex = 4
        '
        'Label4
        '
        Me.Label4.AutoSize = true
        Me.Label4.Location = New System.Drawing.Point(26, 26)
        Me.Label4.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(205, 26)
        Me.Label4.TabIndex = 3
        Me.Label4.Text = "Compañía Contable"
        '
        'grdList
        '
        Me.grdList.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.grdList.DataMember = ""
        Me.grdList.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.grdList.Location = New System.Drawing.Point(6, 80)
        Me.grdList.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.grdList.Name = "grdList"
        Me.grdList.ReadOnly = true
        Me.grdList.Size = New System.Drawing.Size(1746, 809)
        Me.grdList.TabIndex = 0
        Me.grdList.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
        '
        'DataGridTableStyle1
        '
        Me.DataGridTableStyle1.DataGrid = Me.grdList
        Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3, Me.DataGridTextBoxColumn4, Me.DataGridTextBoxColumn12})
        Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
        '
        'DataGridTextBoxColumn1
        '
        Me.DataGridTextBoxColumn1.Format = ""
        Me.DataGridTextBoxColumn1.FormatInfo = Nothing
        Me.DataGridTextBoxColumn1.HeaderText = "Código"
        Me.DataGridTextBoxColumn1.Width = 85
        '
        'DataGridTextBoxColumn2
        '
        Me.DataGridTextBoxColumn2.Format = ""
        Me.DataGridTextBoxColumn2.FormatInfo = Nothing
        Me.DataGridTextBoxColumn2.HeaderText = "Nombre"
        Me.DataGridTextBoxColumn2.Width = 300
        '
        'DataGridTextBoxColumn3
        '
        Me.DataGridTextBoxColumn3.Alignment = System.Windows.Forms.HorizontalAlignment.Right
        Me.DataGridTextBoxColumn3.Format = "###,###,###.00"
        Me.DataGridTextBoxColumn3.FormatInfo = Nothing
        Me.DataGridTextBoxColumn3.HeaderText = "Saldo Inicial"
        Me.DataGridTextBoxColumn3.Width = 150
        '
        'DataGridTextBoxColumn4
        '
        Me.DataGridTextBoxColumn4.Format = ""
        Me.DataGridTextBoxColumn4.FormatInfo = Nothing
        Me.DataGridTextBoxColumn4.HeaderText = "Id"
        Me.DataGridTextBoxColumn4.Width = 0
        '
        'DataGridTextBoxColumn12
        '
        Me.DataGridTextBoxColumn12.Format = ""
        Me.DataGridTextBoxColumn12.FormatInfo = Nothing
        Me.DataGridTextBoxColumn12.HeaderText = "suma"
        Me.DataGridTextBoxColumn12.Width = 0
        '
        'tabDetail
        '
        Me.tabDetail.Controls.Add(Me.GroupBox1)
        Me.tabDetail.Controls.Add(Me.grbDetalle)
        Me.tabDetail.Location = New System.Drawing.Point(8, 40)
        Me.tabDetail.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.tabDetail.Name = "tabDetail"
        Me.tabDetail.Size = New System.Drawing.Size(1442, 997)
        Me.tabDetail.TabIndex = 1
        Me.tabDetail.Text = "Detalle"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.grdCuenta)
        Me.GroupBox1.Controls.Add(Me.cmdBorrar)
        Me.GroupBox1.Location = New System.Drawing.Point(6, 338)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.GroupBox1.Size = New System.Drawing.Size(1409, 648)
        Me.GroupBox1.TabIndex = 1
        Me.GroupBox1.TabStop = false
        '
        'grdCuenta
        '
        Me.grdCuenta.DataMember = ""
        Me.grdCuenta.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.grdCuenta.Location = New System.Drawing.Point(18, 32)
        Me.grdCuenta.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.grdCuenta.Name = "grdCuenta"
        Me.grdCuenta.ReadOnly = true
        Me.grdCuenta.Size = New System.Drawing.Size(1378, 416)
        Me.grdCuenta.TabIndex = 0
        Me.grdCuenta.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle2})
        '
        'DataGridTableStyle2
        '
        Me.DataGridTableStyle2.DataGrid = Me.grdCuenta
        Me.DataGridTableStyle2.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn5, Me.DataGridTextBoxColumn6, Me.DataGridTextBoxColumn7, Me.DataGridTextBoxColumn8, Me.DataGridTextBoxColumn9, Me.DataGridTextBoxColumn10, Me.DataGridTextBoxColumn11})
        Me.DataGridTableStyle2.HeaderForeColor = System.Drawing.SystemColors.ControlText
        '
        'DataGridTextBoxColumn5
        '
        Me.DataGridTextBoxColumn5.Format = ""
        Me.DataGridTextBoxColumn5.FormatInfo = Nothing
        Me.DataGridTextBoxColumn5.HeaderText = "NIT"
        Me.DataGridTextBoxColumn5.Width = 75
        '
        'DataGridTextBoxColumn6
        '
        Me.DataGridTextBoxColumn6.Format = ""
        Me.DataGridTextBoxColumn6.FormatInfo = Nothing
        Me.DataGridTextBoxColumn6.HeaderText = "Nombre Tercero"
        Me.DataGridTextBoxColumn6.Width = 75
        '
        'DataGridTextBoxColumn7
        '
        Me.DataGridTextBoxColumn7.Format = ""
        Me.DataGridTextBoxColumn7.FormatInfo = Nothing
        Me.DataGridTextBoxColumn7.HeaderText = "Centro Costo"
        Me.DataGridTextBoxColumn7.Width = 75
        '
        'DataGridTextBoxColumn8
        '
        Me.DataGridTextBoxColumn8.Format = "###,###,###.00"
        Me.DataGridTextBoxColumn8.FormatInfo = Nothing
        Me.DataGridTextBoxColumn8.HeaderText = "Saldo Inicial"
        Me.DataGridTextBoxColumn8.Width = 75
        '
        'DataGridTextBoxColumn9
        '
        Me.DataGridTextBoxColumn9.Format = ""
        Me.DataGridTextBoxColumn9.FormatInfo = Nothing
        Me.DataGridTextBoxColumn9.HeaderText = "id"
        Me.DataGridTextBoxColumn9.Width = 0
        '
        'DataGridTextBoxColumn10
        '
        Me.DataGridTextBoxColumn10.Format = ""
        Me.DataGridTextBoxColumn10.FormatInfo = Nothing
        Me.DataGridTextBoxColumn10.HeaderText = "idcc"
        Me.DataGridTextBoxColumn10.Width = 0
        '
        'DataGridTextBoxColumn11
        '
        Me.DataGridTextBoxColumn11.Format = ""
        Me.DataGridTextBoxColumn11.FormatInfo = Nothing
        Me.DataGridTextBoxColumn11.HeaderText = "idTer"
        Me.DataGridTextBoxColumn11.Width = 0
        '
        'cmdBorrar
        '
        Me.cmdBorrar.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.cmdBorrar.Location = New System.Drawing.Point(1204, 460)
        Me.cmdBorrar.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.cmdBorrar.Name = "cmdBorrar"
        Me.cmdBorrar.Size = New System.Drawing.Size(190, 40)
        Me.cmdBorrar.TabIndex = 1
        Me.cmdBorrar.Text = "Borrar"
        '
        'grbDetalle
        '
        Me.grbDetalle.Controls.Add(Me.cmdMayoriza)
        Me.grbDetalle.Controls.Add(Me.Label1)
        Me.grbDetalle.Controls.Add(Me.dtpFecCierre)
        Me.grbDetalle.Controls.Add(Me.cmdAdicionar)
        Me.grbDetalle.Controls.Add(Me.lblNaturaleza)
        Me.grbDetalle.Controls.Add(Me.txtValue)
        Me.grbDetalle.Controls.Add(Me.Label13)
        Me.grbDetalle.Controls.Add(Me.lblSucursal)
        Me.grbDetalle.Controls.Add(Me.cboCostCenter)
        Me.grbDetalle.Controls.Add(Me.lblAccountName)
        Me.grbDetalle.Controls.Add(Me.lblThird)
        Me.grbDetalle.Controls.Add(Me.cmdFindThird)
        Me.grbDetalle.Controls.Add(Me.Label12)
        Me.grbDetalle.Controls.Add(Me.txtThirdParty)
        Me.grbDetalle.Controls.Add(Me.Label11)
        Me.grbDetalle.Controls.Add(Me.cmdFindAccount)
        Me.grbDetalle.Controls.Add(Me.txtAuxiliar)
        Me.grbDetalle.Controls.Add(Me.txtSub)
        Me.grbDetalle.Controls.Add(Me.txtGreater)
        Me.grbDetalle.Controls.Add(Me.txtGoup)
        Me.grbDetalle.Controls.Add(Me.txtClass)
        Me.grbDetalle.Controls.Add(Me.Label8)
        Me.grbDetalle.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.grbDetalle.Location = New System.Drawing.Point(6, 14)
        Me.grbDetalle.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.grbDetalle.Name = "grbDetalle"
        Me.grbDetalle.Padding = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.grbDetalle.Size = New System.Drawing.Size(1409, 312)
        Me.grbDetalle.TabIndex = 0
        Me.grbDetalle.TabStop = false
        Me.grbDetalle.Text = "Detalle"
        '
        'cmdMayoriza
        '
        Me.cmdMayoriza.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.cmdMayoriza.Location = New System.Drawing.Point(1222, 240)
        Me.cmdMayoriza.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.cmdMayoriza.Name = "cmdMayoriza"
        Me.cmdMayoriza.Size = New System.Drawing.Size(174, 46)
        Me.cmdMayoriza.TabIndex = 13
        Me.cmdMayoriza.Text = "Mayorizar"
        '
        'Label1
        '
        Me.Label1.AutoSize = true
        Me.Label1.Location = New System.Drawing.Point(1040, 58)
        Me.Label1.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(72, 26)
        Me.Label1.TabIndex = 35
        Me.Label1.Text = "Fecha"
        '
        'dtpFecCierre
        '
        Me.dtpFecCierre.CustomFormat = "dd/MM/yyyy"
        Me.dtpFecCierre.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpFecCierre.Location = New System.Drawing.Point(1126, 54)
        Me.dtpFecCierre.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.dtpFecCierre.Name = "dtpFecCierre"
        Me.dtpFecCierre.Size = New System.Drawing.Size(264, 32)
        Me.dtpFecCierre.TabIndex = 7
        '
        'cmdAdicionar
        '
        Me.cmdAdicionar.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.cmdAdicionar.Location = New System.Drawing.Point(1035, 240)
        Me.cmdAdicionar.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.cmdAdicionar.Name = "cmdAdicionar"
        Me.cmdAdicionar.Size = New System.Drawing.Size(174, 46)
        Me.cmdAdicionar.TabIndex = 12
        Me.cmdAdicionar.Text = "Adicionar"
        '
        'lblNaturaleza
        '
        Me.lblNaturaleza.AutoSize = true
        Me.lblNaturaleza.Location = New System.Drawing.Point(741, 58)
        Me.lblNaturaleza.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.lblNaturaleza.Name = "lblNaturaleza"
        Me.lblNaturaleza.Size = New System.Drawing.Size(117, 26)
        Me.lblNaturaleza.TabIndex = 32
        Me.lblNaturaleza.Text = "Naturaleza"
        '
        'txtValue
        '
        Me.txtValue.Location = New System.Drawing.Point(590, 219)
        Me.txtValue.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.txtValue.Name = "txtValue"
        Me.txtValue.Size = New System.Drawing.Size(272, 32)
        Me.txtValue.TabIndex = 11
        Me.txtValue.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label13
        '
        Me.Label13.AutoSize = true
        Me.Label13.Location = New System.Drawing.Point(507, 223)
        Me.Label13.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(63, 26)
        Me.Label13.TabIndex = 31
        Me.Label13.Text = "Valor"
        '
        'lblSucursal
        '
        Me.lblSucursal.AutoSize = true
        Me.lblSucursal.Location = New System.Drawing.Point(606, 240)
        Me.lblSucursal.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.lblSucursal.Name = "lblSucursal"
        Me.lblSucursal.Size = New System.Drawing.Size(0, 26)
        Me.lblSucursal.TabIndex = 29
        '
        'cboCostCenter
        '
        Me.cboCostCenter.DropDownWidth = 300
        Me.cboCostCenter.Location = New System.Drawing.Point(190, 219)
        Me.cboCostCenter.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.cboCostCenter.Name = "cboCostCenter"
        Me.cboCostCenter.Size = New System.Drawing.Size(272, 34)
        Me.cboCostCenter.TabIndex = 10
        '
        'lblAccountName
        '
        Me.lblAccountName.AutoSize = true
        Me.lblAccountName.Font = New System.Drawing.Font("Microsoft Sans Serif", 7!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.lblAccountName.Location = New System.Drawing.Point(184, 106)
        Me.lblAccountName.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.lblAccountName.Name = "lblAccountName"
        Me.lblAccountName.Size = New System.Drawing.Size(0, 24)
        Me.lblAccountName.TabIndex = 26
        '
        'lblThird
        '
        Me.lblThird.AutoSize = true
        Me.lblThird.Location = New System.Drawing.Point(502, 164)
        Me.lblThird.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.lblThird.Name = "lblThird"
        Me.lblThird.Size = New System.Drawing.Size(0, 26)
        Me.lblThird.TabIndex = 15
        '
        'cmdFindThird
        '
        Me.cmdFindThird.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.cmdFindThird.Location = New System.Drawing.Point(416, 148)
        Me.cmdFindThird.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.cmdFindThird.Name = "cmdFindThird"
        Me.cmdFindThird.Size = New System.Drawing.Size(73, 40)
        Me.cmdFindThird.TabIndex = 9
        Me.cmdFindThird.Text = "..."
        '
        'Label12
        '
        Me.Label12.AutoSize = true
        Me.Label12.Location = New System.Drawing.Point(37, 223)
        Me.Label12.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(140, 26)
        Me.Label12.TabIndex = 11
        Me.Label12.Text = "Centro Costo"
        '
        'txtThirdParty
        '
        Me.txtThirdParty.Location = New System.Drawing.Point(190, 148)
        Me.txtThirdParty.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.txtThirdParty.Name = "txtThirdParty"
        Me.txtThirdParty.Size = New System.Drawing.Size(212, 32)
        Me.txtThirdParty.TabIndex = 8
        '
        'Label11
        '
        Me.Label11.AutoSize = true
        Me.Label11.Location = New System.Drawing.Point(37, 156)
        Me.Label11.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(85, 26)
        Me.Label11.TabIndex = 9
        Me.Label11.Text = "Tercero"
        '
        'cmdFindAccount
        '
        Me.cmdFindAccount.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.cmdFindAccount.Location = New System.Drawing.Point(655, 47)
        Me.cmdFindAccount.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.cmdFindAccount.Name = "cmdFindAccount"
        Me.cmdFindAccount.Size = New System.Drawing.Size(73, 41)
        Me.cmdFindAccount.TabIndex = 6
        Me.cmdFindAccount.Text = "..."
        '
        'txtAuxiliar
        '
        Me.txtAuxiliar.Location = New System.Drawing.Point(364, 50)
        Me.txtAuxiliar.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.txtAuxiliar.Name = "txtAuxiliar"
        Me.txtAuxiliar.Size = New System.Drawing.Size(272, 32)
        Me.txtAuxiliar.TabIndex = 5
        '
        'txtSub
        '
        Me.txtSub.Location = New System.Drawing.Point(312, 50)
        Me.txtSub.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.txtSub.Name = "txtSub"
        Me.txtSub.Size = New System.Drawing.Size(48, 32)
        Me.txtSub.TabIndex = 4
        '
        'txtGreater
        '
        Me.txtGreater.Location = New System.Drawing.Point(260, 50)
        Me.txtGreater.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.txtGreater.Name = "txtGreater"
        Me.txtGreater.Size = New System.Drawing.Size(48, 32)
        Me.txtGreater.TabIndex = 3
        '
        'txtGoup
        '
        Me.txtGoup.Location = New System.Drawing.Point(226, 50)
        Me.txtGoup.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.txtGoup.Name = "txtGoup"
        Me.txtGoup.Size = New System.Drawing.Size(30, 32)
        Me.txtGoup.TabIndex = 2
        '
        'txtClass
        '
        Me.txtClass.Location = New System.Drawing.Point(190, 50)
        Me.txtClass.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.txtClass.Name = "txtClass"
        Me.txtClass.Size = New System.Drawing.Size(30, 32)
        Me.txtClass.TabIndex = 1
        '
        'Label8
        '
        Me.Label8.AutoSize = true
        Me.Label8.Location = New System.Drawing.Point(37, 57)
        Me.Label8.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(82, 26)
        Me.Label8.TabIndex = 0
        Me.Label8.Text = "Cuenta"
        '
        'frmInitialCountableBalances
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(13!, 26!)
        Me.Controls.Add(Me.tabListDetail)
        Me.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.Name = "frmInitialCountableBalances"
        Me.Size = New System.Drawing.Size(1774, 1169)
        Me.Controls.SetChildIndex(Me.tabListDetail, 0)
        Me.tabListDetail.ResumeLayout(false)
        Me.TabList.ResumeLayout(false)
        Me.TabList.PerformLayout
        CType(Me.grdList,System.ComponentModel.ISupportInitialize).EndInit
        Me.tabDetail.ResumeLayout(false)
        Me.GroupBox1.ResumeLayout(false)
        CType(Me.grdCuenta,System.ComponentModel.ISupportInitialize).EndInit
        Me.grbDetalle.ResumeLayout(false)
        Me.grbDetalle.PerformLayout
        Me.ResumeLayout(false)

End Sub

#End Region

        Private Sub frmInitialCountableBalances_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            ''frmPrim = Me.ParentForm
            ''frmPrim.tlbPrincipal.Buttons.Item(0).Enabled = False    'primero
            ''frmPrim.tlbPrincipal.Buttons.Item(1).Enabled = False    'anterior
            ''frmPrim.tlbPrincipal.Buttons.Item(2).Enabled = False    'siguiente
            ''frmPrim.tlbPrincipal.Buttons.Item(3).Enabled = False    'ultimo
            ''frmPrim.tlbPrincipal.Buttons.Item(4).Enabled = False    'ultimo
            ''frmPrim.tlbPrincipal.Buttons.Item(5).Enabled = True    'ultimo
            ''frmPrim.tlbPrincipal.Buttons.Item(6).Enabled = False    'editar
            ''frmPrim.tlbPrincipal.Buttons.Item(7).Enabled = False    'salvar
            ''frmPrim.tlbPrincipal.Buttons.Item(8).Enabled = False    'deshacer
            ''frmPrim.tlbPrincipal.Buttons.Item(9).Enabled = False    'eliminar

            Dim dsCompany As New DataSet
            Dim tblCompany As New DataTable("Company")
            tblCompany.Columns.Add("ID", System.Type.GetType("System.Int32"))
            tblCompany.Columns.Add("Name", System.Type.GetType("System.String"))
            tblCompany.Columns.Add("Nit", System.Type.GetType("System.String"))
            dsCompany.Tables.Add(tblCompany)

            Dim n As Integer
            Dim nitem As Integer
            For n = 1 To gcolTravelAgencyBranches.Count

                nitem = gcolTravelAgencyBranches.Item(n).ID
                Dim drNewRow As DataRow = dsCompany.Tables("Company").NewRow
                Dim objDatabase As New DataBaseCompV2.clsDbOperation
                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objDatabase.SPName = "sp_GetCompany"
                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
                objParameters = New Collection
                AddParameter("@intTravelagencyID", DbType.Int32, gintTravelAgencyID, ParameterDirection.Input)
                AddParameter("@intCompanyID", DbType.Int32, 0, ParameterDirection.InputOutput)
                AddParameter("@strCompanyName", DbType.String, "0", ParameterDirection.InputOutput)
                objParameters.Item(3).Size = 100
                AddParameter("@strCompanyNIT", DbType.String, "0", ParameterDirection.InputOutput)
                objParameters.Item(4).Size = 100
                AddParameter("@intTravelAgencyBranchID", DbType.Int32, nitem, ParameterDirection.Input)

                If objDatabase.ExecuteSP(objParameters) Then

                    Dim workRow() As DataRow
                    workRow = dsCompany.Tables("Company").Select("ID='" &
                        objParameters.Item(2).value & "'")

                    If workRow.GetLength(0) = 0 And objParameters.Item(2).value <> 99999 Then

                        drNewRow("ID") = objParameters.Item(2).value
                        drNewRow("Name") = objParameters.Item(3).value
                        drNewRow("Nit") = objParameters.Item(4).value
                        dsCompany.Tables("Company").Rows.Add(drNewRow)

                    End If
                    workRow = Nothing

                Else

                    Throw New System.Exception(objDatabase.ErrorNumber.ToString +
                        " " + objDatabase.ErrorDescription)

                End If

                objDatabase = Nothing

            Next

            RemoveHandler cboCompany.SelectedValueChanged, AddressOf cboCompany_SelectedValueChanged

            Me.cboCompany.DataSource = dsCompany.Tables(0)
            Me.cboCompany.DisplayMember = "Name"
            Me.cboCompany.ValueMember = "ID"

            AddHandler cboCompany.SelectedValueChanged, AddressOf cboCompany_SelectedValueChanged

            'combo de cencosto
            Dim dsCencos As New DataSet
            Dim objCos As New CostCenters.clsCostCenters
            objCos.UdlFileName = gstrBackOfficeUDLName
            objCos.TravelAgencyID = gintTravelAgencyID
            objCos.Name = ""
            objCos.Code = ""
            dsCencos = objCos.List
            Me.cboCostCenter.DataSource = dsCencos.Tables(0)
            Me.cboCostCenter.DisplayMember = "Name"
            Me.cboCostCenter.ValueMember = "ID"
            dsCencos = Nothing
            objCos = Nothing

            Me.cboCompany_SelectedValueChanged(sender, e)

        End Sub

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 5 'Nuevo
                    Call NewCode()
                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub

        Private Sub grdCuenta_CurrentCellChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles grdCuenta.CurrentCellChanged
            If Me.grdCuenta.VisibleRowCount > 0 Then

                Me.txtThirdParty.Text = Me.grdCuenta.Item(Me.grdCuenta.CurrentCell.RowNumber, 0)
                Me.lblThird.Text = Me.grdCuenta.Item(Me.grdCuenta.CurrentCell.RowNumber, 1)
                Me.cboCostCenter.Text = Me.grdCuenta.Item(Me.grdCuenta.CurrentCell.RowNumber, 2)
                Me.txtValue.Text = Me.grdCuenta.Item(Me.grdCuenta.CurrentCell.RowNumber, 3)

                Try
                    Me.txtValue_LostFocus(sender, e)
                Catch ex As Exception
                End Try

            End If

        End Sub

        Private Sub cboCompany_SelectedValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cboCompany.SelectedValueChanged

            Me.tabListDetail.SelectedTab.Name = "TabList"

            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.SPName = "sp_ListInitialBalance"
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            objParameters = New Collection

            AddParameter("@intCompanyID", DbType.Int32, Me.cboCompany.SelectedValue, ParameterDirection.Input)
            AddParameter("@intOfiSaldo", DbType.Int32, 0, ParameterDirection.InputOutput)
            AddParameter("@datFechaCierre", DbType.DateTime, Now, ParameterDirection.InputOutput)

            If objDatabase.ExecuteSP(objParameters) Then

                dsLista = objDatabase.Dataset
                intOficina = objParameters.Item(2).Value

                If IsDBNull(objParameters.Item(3).Value) Then

                    Me.dtpFecCierre.Value = Now
                    Me.dtpFecCierre.Enabled = True
                    blnGuardaSaldo = 1

                Else
                    datFecCierre = objParameters.Item(3).Value

                    If Year(datFecCierre) = 2000 Then   'no hay cierre
                        Me.dtpFecCierre.Value = Now
                        Me.dtpFecCierre.Enabled = True
                    Else
                        Me.dtpFecCierre.Value = datFecCierre
                        Me.dtpFecCierre.Enabled = False
                    End If

                End If

                Me.grdList.DataSource = dsLista.Tables(0)
                Me.grdList.TableStyles(0).MappingName = dsLista.Tables(0).TableName
                Me.grdList.TableStyles(0).GridColumnStyles(0).MappingName = "codigo"
                Me.grdList.TableStyles(0).GridColumnStyles(1).MappingName = "nombre"
                Me.grdList.TableStyles(0).GridColumnStyles(2).MappingName = "InitialBalance"
                Me.grdList.TableStyles(0).GridColumnStyles(3).MappingName = "AccountId"
                Me.grdList.TableStyles(0).GridColumnStyles(4).MappingName = "suma"

                Try
                    Me.txtControl.Text = dsLista.Tables(1).Rows(0).Item("cuadre")
                    Me.txtControl_LostFocus(sender, e)

                    If dsLista.Tables(1).Rows(0).Item("cuadre") <> 0 Then

                        MessageBox.Show("El balance de saldos iniciales está descuadrado",
                            "Contabilidad", MessageBoxButtons.OK, MessageBoxIcon.Warning)

                    End If

                Catch ex As Exception
                End Try

            Else

                Throw New System.Exception(objDatabase.ErrorNumber.ToString +
                    " " + objDatabase.ErrorDescription)

            End If

            objDatabase = New DataBaseCompV2.clsDbOperation
            objDatabase.UDLFile = gstrBackOfficeUDLName

            objDateOfClosing = New CountableMovement.clDateOfClosing
            objDateOfClosing.udlFile = gstrBackOfficeUDLName
            objDateOfClosing.CompanyID = Me.cboCompany.SelectedValue

            Dim intDay As Integer
            Dim intMonth As Integer
            Dim intYear As Integer

            objDateOfClosing.Load()
            intDay = objDateOfClosing.Day
            intMonth = objDateOfClosing.Month
            intYear = objDateOfClosing.Year
            objDateOfClosing = Nothing

            Dim datInitial As New Date(intYear, intMonth, intDay)
            'datInitial = DateAdd(DateInterval.Day, 1, datInitial)
            datClosed = datInitial

        End Sub

        Private Sub LoadSaldoCuenta()

            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.SPName = "sp_LoadSaldoCta"
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            objParameters = New Collection

            AddParameter("@intID", DbType.Int32, mintAccId, ParameterDirection.Input)
            AddParameter("@intOfiSaldo", DbType.Int32, intOficina, ParameterDirection.Input)


            If objDatabase.ExecuteSP(objParameters) Then

                dsCuenta = objDatabase.Dataset

                If dsCuenta.Tables(0).Rows.Count > 0 Then

                    Me.txtClass.Text = dsCuenta.Tables(0).Rows(0).Item("AccountClass")
                    Me.txtGoup.Text = dsCuenta.Tables(0).Rows(0).Item("AccountGroup")
                    Me.txtGreater.Text = dsCuenta.Tables(0).Rows(0).Item("AccountGreater")
                    Me.txtSub.Text = dsCuenta.Tables(0).Rows(0).Item("SubAccount")
                    Me.txtAuxiliar.Text = dsCuenta.Tables(0).Rows(0).Item("AuxiliarAccount")
                    Me.lblAccountName.Text = dsCuenta.Tables(0).Rows(0).Item("Name")

                    If dsCuenta.Tables(0).Rows(0).Item("CountableNature") = "D" Then
                        Me.lblNaturaleza.Text = "Naturaleza Débito"
                    Else
                        Me.lblNaturaleza.Text = "Naturaleza Crédito"
                    End If

                    'Me.txtAuxiliar_Leave(sender, e)

                    Me.grdCuenta.DataSource = dsCuenta.Tables(1)
                    Me.grdCuenta.TableStyles(0).MappingName = dsCuenta.Tables(1).TableName
                    Me.grdCuenta.TableStyles(0).GridColumnStyles(0).MappingName = "nit"
                    Me.grdCuenta.TableStyles(0).GridColumnStyles(1).MappingName = "tercero"
                    Me.grdCuenta.TableStyles(0).GridColumnStyles(2).MappingName = "ccosto"
                    Me.grdCuenta.TableStyles(0).GridColumnStyles(3).MappingName = "valor"
                    Me.grdCuenta.TableStyles(0).GridColumnStyles(4).MappingName = "id"
                    Me.grdCuenta.TableStyles(0).GridColumnStyles(5).MappingName = "CostCentersID"
                    Me.grdCuenta.TableStyles(0).GridColumnStyles(6).MappingName = "ThirdPartyID"

                    Dim oo As Object
                    Dim ee As System.EventArgs
                    Me.grdCuenta_CurrentCellChanged(oo, ee)

                End If

            Else

                Throw New System.Exception(objDatabase.ErrorNumber.ToString +
                    " " + objDatabase.ErrorDescription)

            End If

        End Sub

        Private Sub tabListDetail_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles tabListDetail.Click

            ' solo visualización detalle
            If Me.tabListDetail.SelectedTab.Name = "tabDetail" And
                Me.grdList.VisibleRowCount > 0 Then


                If Me.grdList.Item(Me.grdList.CurrentCell.RowNumber, 4) <> 9 Then

                    MessageBox.Show("Cuenta no afectable",
                        "Contabilidad", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Me.tabListDetail.SelectedTab = Me.TabList

                    Exit Sub
                End If


                'frmPrim.tlbPrincipal.Buttons.Item(0).Enabled = False    'primero
                'frmPrim.tlbPrincipal.Buttons.Item(1).Enabled = False    'anterior
                'frmPrim.tlbPrincipal.Buttons.Item(2).Enabled = False    'siguiente
                'frmPrim.tlbPrincipal.Buttons.Item(3).Enabled = False    'ultimo

                Dim objDatabase As New DataBaseCompV2.clsDbOperation
                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objDatabase.SPName = "sp_LoadSaldoCta"
                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
                objParameters = New Collection

                AddParameter("@intID", DbType.Int32,
                    Me.grdList.Item(Me.grdList.CurrentCell.RowNumber, 3), ParameterDirection.Input)
                AddParameter("@intOfiSaldo", DbType.Int32, intOficina, ParameterDirection.Input)


                If objDatabase.ExecuteSP(objParameters) Then

                    dsCuenta = objDatabase.Dataset

                    If dsCuenta.Tables(0).Rows.Count > 0 Then

                        Me.txtClass.Text = dsCuenta.Tables(0).Rows(0).Item("AccountClass")
                        Me.txtGoup.Text = dsCuenta.Tables(0).Rows(0).Item("AccountGroup")
                        Me.txtGreater.Text = dsCuenta.Tables(0).Rows(0).Item("AccountGreater")
                        Me.txtSub.Text = dsCuenta.Tables(0).Rows(0).Item("SubAccount")
                        Me.txtAuxiliar.Text = dsCuenta.Tables(0).Rows(0).Item("AuxiliarAccount")
                        Me.lblAccountName.Text = dsCuenta.Tables(0).Rows(0).Item("Name")

                        If dsCuenta.Tables(0).Rows(0).Item("CountableNature") = "D" Then
                            Me.lblNaturaleza.Text = "Naturaleza Débito"
                        Else
                            Me.lblNaturaleza.Text = "Naturaleza Crédito"
                        End If

                        Me.txtAuxiliar_Leave(sender, e)

                        Me.grdCuenta.DataSource = dsCuenta.Tables(1)
                        Me.grdCuenta.TableStyles(0).MappingName = dsCuenta.Tables(1).TableName
                        Me.grdCuenta.TableStyles(0).GridColumnStyles(0).MappingName = "nit"
                        Me.grdCuenta.TableStyles(0).GridColumnStyles(1).MappingName = "tercero"
                        Me.grdCuenta.TableStyles(0).GridColumnStyles(2).MappingName = "ccosto"
                        Me.grdCuenta.TableStyles(0).GridColumnStyles(3).MappingName = "valor"
                        Me.grdCuenta.TableStyles(0).GridColumnStyles(4).MappingName = "id"
                        Me.grdCuenta.TableStyles(0).GridColumnStyles(5).MappingName = "CostCentersID"
                        Me.grdCuenta.TableStyles(0).GridColumnStyles(6).MappingName = "ThirdPartyID"

                        Me.grdCuenta_CurrentCellChanged(sender, e)

                    End If

                Else

                    Throw New System.Exception(objDatabase.ErrorNumber.ToString +
                        " " + objDatabase.ErrorDescription)

                End If

            End If

            ' lista
            If Me.tabListDetail.SelectedTab.Name = "TabList" Then
                'frmPrim.tlbPrincipal.Buttons.Item(0).Enabled = True    'primero
                'frmPrim.tlbPrincipal.Buttons.Item(1).Enabled = True    'anterior
                'frmPrim.tlbPrincipal.Buttons.Item(2).Enabled = True    'siguiente
                'frmPrim.tlbPrincipal.Buttons.Item(3).Enabled = True    'ultimo
            End If

        End Sub

        Public Sub NewCode()

            Me.txtClass.Text = ""
            Me.txtGoup.Text = ""
            Me.txtGreater.Text = ""
            Me.txtSub.Text = ""
            Me.txtAuxiliar.Text = ""
            Me.lblAccountName.Text = ""
            mintAccId = 0
            Me.txtThirdParty.Text = ""
            Me.cboCostCenter.SelectedValue = 0
            Me.lblNaturaleza.Text = ""
            Me.txtValue.Text = 0

            If dsCuenta Is Nothing Then

                Dim objDatabase As New DataBaseCompV2.clsDbOperation
                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objDatabase.SPName = "sp_LoadSaldoCta"
                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
                objParameters = New Collection

                AddParameter("@intID", DbType.Int32, 0, ParameterDirection.Input)
                AddParameter("@intOfiSaldo", DbType.Int32, intOficina, ParameterDirection.Input)

                If objDatabase.ExecuteSP(objParameters) Then

                    dsCuenta = objDatabase.Dataset

                    Me.grdCuenta.DataSource = dsCuenta.Tables(1)
                    Me.grdCuenta.TableStyles(0).MappingName = dsCuenta.Tables(1).TableName
                    Me.grdCuenta.TableStyles(0).GridColumnStyles(0).MappingName = "nit"
                    Me.grdCuenta.TableStyles(0).GridColumnStyles(1).MappingName = "tercero"
                    Me.grdCuenta.TableStyles(0).GridColumnStyles(2).MappingName = "ccosto"
                    Me.grdCuenta.TableStyles(0).GridColumnStyles(3).MappingName = "valor"
                    Me.grdCuenta.TableStyles(0).GridColumnStyles(4).MappingName = "id"
                    Me.grdCuenta.TableStyles(0).GridColumnStyles(5).MappingName = "CostCentersID"
                    Me.grdCuenta.TableStyles(0).GridColumnStyles(6).MappingName = "ThirdPartyID"


                Else

                    Throw New System.Exception(objDatabase.ErrorNumber.ToString +
                        " " + objDatabase.ErrorDescription)

                End If

            Else
                dsCuenta.Tables(1).Rows.Clear()

            End If

            Me.tabListDetail.SelectedTab = Me.tabDetail
            Me.txtClass.Focus()

        End Sub

        Private Sub cmdAdicionar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAdicionar.Click
            Dim objAuditoria As LogAuditoria.clsLog
            objAccount = New Accounts.clsAccounts
            objAccount.UdlFileName = gstrBackOfficeUDLName
            objAccount.TravelAgencyID = gintTravelAgencyID
            objAccount.Name = "%"
            objAccount.AccountCode = Me.txtClass.Text & Me.txtGoup.Text &
                                        Me.txtGreater.Text & Me.txtSub.Text &
                                        Me.txtAuxiliar.Text

            If Me.txtThirdParty.Enabled And Len(Trim(Me.txtThirdParty.Text)) = 0 Then

                MessageBox.Show("Debe seleccionar el tercero",
                    "Contabilidad", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Me.txtThirdParty.Focus()
                Exit Sub

            End If

            If Me.cboCostCenter.Enabled And Me.cboCostCenter.SelectedValue = Nothing Then

                MessageBox.Show("Debe seleccionar el centro de costo",
                    "Contabilidad", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Me.cboCostCenter.Focus()
                Exit Sub

            End If

            Dim dsAccounts As DataSet
            dsAccounts = objAccount.List

            If Me.dtpFecCierre.Value < datClosed Then

                MessageBox.Show("Ya existe cierre posterior a los saldos iniciales" + vbNewLine +
                                "Debe reversar todos los cierres" + vbNewLine +
                                "Para poder realizar ingreso de saldos Iniciales",
                    "Contabilidad", MessageBoxButtons.OK, MessageBoxIcon.Information)
                'Me.txtClass.Focus()
                Exit Sub
            End If

            If dsAccounts.Tables(0).Rows.Count = 0 Then

                MessageBox.Show("Error en la cuenta",
                    "Contabilidad", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Me.txtClass.Focus()
                Exit Sub

            Else
                mintAccId = dsAccounts.Tables(0).Rows(0).Item("ID")
            End If

            objAccount = Nothing
            dsAccounts = Nothing


            If IsDBNull(mintThirdID) Then
                mintThirdID = 0
            End If

            Dim intCC As Integer
            If Me.cboCostCenter.SelectedValue = Nothing Then
                intCC = 0
            Else
                intCC = Me.cboCostCenter.SelectedValue
            End If

            Dim objDatabase1 As New DataBaseCompV2.clsDbOperation
            objDatabase1.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase1.SPName = "sp_SaveSaldoIni"
            objDatabase1.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
            objParameters1 = New Collection

            AddParameter1("@intID", DbType.Int32, 0, ParameterDirection.InputOutput)
            AddParameter1("@intOfiSaldo", DbType.Int32, intOficina, ParameterDirection.Input)
            AddParameter1("@datFechaCierre", DbType.DateTime, Me.dtpFecCierre.Value, ParameterDirection.Input)
            AddParameter1("@intAccountID", DbType.Int32, mintAccId, ParameterDirection.Input)
            AddParameter1("@intTercero", DbType.Int32, mintThirdID, ParameterDirection.Input)
            AddParameter1("@InitialBalance", DbType.Decimal, Me.txtValue.Text, ParameterDirection.Input)
            objParameters1.Item(6).Precision = 18
            objParameters1.Item(6).Scale = 2
            AddParameter1("@intCCID", DbType.Int32, intCC, ParameterDirection.Input)
            AddParameter1("@blnGuardaSaldo", DbType.Int32, blnGuardaSaldo, ParameterDirection.Input)


            If objDatabase1.ExecuteSP(objParameters1) Then
                objAuditoria = New LogAuditoria.clsLog


                objAuditoria.DocumentValue = Me.lblAccountName.Text + " Saldo:" + Me.txtValue.Text
                objAuditoria.TypeCode = 191
                objAuditoria.User = gstrUsuario

                objAuditoria.UdlFileName = gstrBackOfficeUDLName
                objAuditoria.Save()

                Dim drNewRow As DataRow = dsCuenta.Tables(1).NewRow
                drNewRow("nit") = Me.txtThirdParty.Text
                drNewRow("tercero") = Me.lblThird.Text
                drNewRow("ccosto") = Me.cboCostCenter.Text
                drNewRow("valor") = Me.txtValue.Text
                drNewRow("id") = objParameters1.Item(1).Value
                drNewRow("CostCentersID") = intCC
                drNewRow("ThirdPartyID") = mintThirdID
                dsCuenta.Tables(1).Rows.Add(drNewRow)

                Me.dtpFecCierre.Enabled = False
                blnGuardaSaldo = 0

            Else

                Throw New System.Exception(objDatabase1.ErrorNumber.ToString +
                    " " + objDatabase1.ErrorDescription)
            End If

        End Sub

        Private Function AddParameter1(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
            Dim oParam = New SqlClient.SqlParameter
            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters1.Add(oParam)
        End Function

        Private Sub cmdBorrar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdBorrar.Click
            Dim objAuditoria As LogAuditoria.clsLog
            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            Dim strNombreCuenta As String
            Dim StrSaldo As String

            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.SPName = "sp_DeleteSaldoCta"
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
            objParameters = New Collection

            AddParameter("@intID", DbType.Int32,
                Me.grdCuenta.Item(Me.grdCuenta.CurrentCell.RowNumber, 4), ParameterDirection.Input)
            AddParameter("@intIDCC", DbType.Int32,
                Me.grdCuenta.Item(Me.grdCuenta.CurrentCell.RowNumber, 5), ParameterDirection.Input)

            If objDatabase.ExecuteSP(objParameters) Then

                Dim workRow() As DataRow
                workRow = dsCuenta.Tables(1).Select("Id='" &
                   Me.grdCuenta.Item(Me.grdCuenta.CurrentCell.RowNumber, 4) &
                   "' And CostCentersID='" &
                   Me.grdCuenta.Item(Me.grdCuenta.CurrentCell.RowNumber, 5) & "'")

                Try
                    workRow(0).Delete()
                    LoadSaldoCuenta()
                Catch ex As Exception
                End Try
                workRow = Nothing

                objAuditoria = New LogAuditoria.clsLog


                objAuditoria.DocumentValue = Me.lblAccountName.Text + " Saldo:" + Me.txtValue.Text
                objAuditoria.TypeCode = 192
                objAuditoria.User = gstrUsuario

                objAuditoria.UdlFileName = gstrBackOfficeUDLName
                objAuditoria.Save()
            Else
                Throw New System.Exception(objDatabase.ErrorNumber.ToString +
                    " " + objDatabase.ErrorDescription)
            End If

        End Sub

        Private Sub cmdMayoriza_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdMayoriza.Click

            Me.tabListDetail.SelectedTab = Me.TabList

            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.SPName = "sp_ListInitialBalance"
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            objParameters = New Collection

            AddParameter("@intCompanyID", DbType.Int32, Me.cboCompany.SelectedValue, ParameterDirection.Input)
            AddParameter("@intOfiSaldo", DbType.Int32, 0, ParameterDirection.InputOutput)
            AddParameter("@datFechaCierre", DbType.DateTime, Me.dtpFecCierre.Value, ParameterDirection.InputOutput)

            If objDatabase.ExecuteSP(objParameters) Then

                dsLista = objDatabase.Dataset
                intOficina = objParameters.Item(2).Value
                datFecCierre = objParameters.Item(3).Value


                If IsDBNull(objParameters.Item(3).Value) Then

                    Me.dtpFecCierre.Value = Now
                    Me.dtpFecCierre.Enabled = True

                Else
                    datFecCierre = objParameters.Item(3).Value

                    If Year(datFecCierre) = 2000 Then   'no hay cierre
                        Me.dtpFecCierre.Value = Now
                        Me.dtpFecCierre.Enabled = True
                    Else
                        Me.dtpFecCierre.Value = datFecCierre
                        Me.dtpFecCierre.Enabled = False
                    End If

                End If


                Me.grdList.DataSource = dsLista.Tables(0)
                Me.grdList.TableStyles(0).MappingName = dsLista.Tables(0).TableName
                Me.grdList.TableStyles(0).GridColumnStyles(0).MappingName = "codigo"
                Me.grdList.TableStyles(0).GridColumnStyles(1).MappingName = "nombre"
                Me.grdList.TableStyles(0).GridColumnStyles(2).MappingName = "InitialBalance"
                Me.grdList.TableStyles(0).GridColumnStyles(3).MappingName = "AccountId"
                Me.grdList.TableStyles(0).GridColumnStyles(4).MappingName = "suma"

                Try
                    Me.txtControl.Text = dsLista.Tables(1).Rows(0).Item("cuadre")
                    Me.txtControl_LostFocus(sender, e)

                    If dsLista.Tables(1).Rows(0).Item("cuadre") <> 0 Then

                        MessageBox.Show("El balance de saldos iniciales está descuadrado",
                            "Contabilidad", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    End If
                Catch ex As Exception
                End Try
            Else
                Throw New System.Exception(objDatabase.ErrorNumber.ToString +
                    " " + objDatabase.ErrorDescription)
            End If

        End Sub

        Private Sub txtAuxiliar_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtAuxiliar.Leave
            objAccount = New Accounts.clsAccounts
            objAccount.UdlFileName = gstrBackOfficeUDLName
            objAccount.TravelAgencyID = gintTravelAgencyID
            objAccount.Name = "%"
            objAccount.AccountCode = Me.txtClass.Text & Me.txtGoup.Text &
                                        Me.txtGreater.Text & Me.txtSub.Text &
                                        Me.txtAuxiliar.Text

            Dim dsAccounts As DataSet
            dsAccounts = objAccount.List

            If dsAccounts.Tables(0).Rows.Count <> 0 Then

                If dsAccounts.Tables(0).Rows(0).Item("Affectable") = False And
                    dsAccounts.Tables(0).Rows(0).Item("AccountCharacteristicID") = 0 _
                    And dsAccounts.Tables(0).Rows(0).Item("ThirdParty") = False Then

                    MsgBox("Cuenta no afectable")
                    Dim oo As Object
                    Dim ii As System.EventArgs
                    cmdFindAccount_Click(oo, ii)

                Else

                    Me.lblAccountName.Text = dsAccounts.Tables(0).Rows(0).Item("Name")
                    mintAccId = dsAccounts.Tables(0).Rows(0).Item("ID")

                    If dsAccounts.Tables(0).Rows(0).Item("ThirdParty") = False And
                        dsAccounts.Tables(0).Rows(0).Item("AccountCharacteristicID") = 0 Then
                        Me.txtThirdParty.Text = ""
                        Me.txtThirdParty.Enabled = False
                        Me.cmdFindThird.Enabled = False
                        Me.lblThird.Text = ""
                        mintThirdID = 0
                    Else
                        Me.txtThirdParty.Enabled = True
                        Me.cmdFindThird.Enabled = True
                    End If

                    If dsAccounts.Tables(0).Rows(0).Item("CostCenter") = False Then
                        Me.cboCostCenter.SelectedValue = 0
                        Me.cboCostCenter.Enabled = False
                    Else
                        Me.cboCostCenter.Enabled = True
                    End If

                    If dsAccounts.Tables(0).Rows(0).Item("AccountCharacteristicID") <> 0 Then
                        Me.txtThirdParty.Enabled = True
                        Me.cmdFindThird.Enabled = True
                    Else
                        If dsAccounts.Tables(0).Rows(0).Item("ThirdParty") = False Then
                            Me.txtThirdParty.Text = ""
                            Me.txtThirdParty.Enabled = False
                            Me.cmdFindThird.Enabled = False
                        End If
                    End If

                    If dsAccounts.Tables(0).Rows(0).Item("CountableNature") = "D" Then
                        Me.lblNaturaleza.Text = "Naturaleza Débito"
                    Else
                        Me.lblNaturaleza.Text = "Naturaleza Crédito"
                    End If

                    ''''''''''''''''''''''''''
                    Dim workRow() As DataRow
                    workRow = dsLista.Tables(0).Select("AccountId='" &
                       mintAccId & "'")

                    Try
                        If workRow.Length > 0 Then
                            LoadSaldoCuenta()
                        End If
                    Catch ex As Exception
                    End Try
                    workRow = Nothing
                    ''''''''''''''''''
                End If
            Else
                MessageBox.Show("No existe la cuenta",
                    "Contabilidad", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Dim oo As Object
                Dim ii As System.EventArgs
                cmdFindAccount_Click(oo, ii)
            End If

            dsAccounts = Nothing
            mobjThridParty = Nothing
            objAccount = Nothing
        End Sub

        Private Sub cmdFindAccount_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdFindAccount.Click
            objAccount = New Accounts.clsAccounts
            Dim objfrmSearchA As frmAccountsSearchc

            objfrmSearchA = New frmAccountsSearchc
            objfrmSearchA.objAccount = objAccount
            objfrmSearchA.ShowDialog()

            If objAccount.AccountClass <> Nothing Then

                If objAccount.Affectable = False And objAccount.AccountCharacteristicID = 0 _
                   And objAccount.ThirdParty = False Then

                    MsgBox("Cuenta no afectable")
                    Dim oo As Object
                    Dim ii As System.EventArgs
                    cmdFindAccount_Click(oo, ii)
                Else

                    mblnActiva = False

                    Me.txtClass.Text = objAccount.AccountClass
                    Me.txtGoup.Text = objAccount.AccountGroup
                    Me.txtGreater.Text = objAccount.AccountGreater
                    Me.txtSub.Text = objAccount.SubAccount
                    Me.txtAuxiliar.Text = objAccount.AuxiliarAccount
                    Me.lblAccountName.Text = objAccount.Name
                    mintAccId = objAccount.ID

                    If objAccount.ThirdParty = False And
                        objAccount.AccountCharacteristicID = 0 Then
                        Me.txtThirdParty.Text = ""
                        Me.txtThirdParty.Enabled = False
                        Me.cmdFindThird.Enabled = False
                    Else
                        Me.txtThirdParty.Enabled = True
                        Me.cmdFindThird.Enabled = True
                    End If

                    If objAccount.CostCenter = False Then
                        Me.cboCostCenter.SelectedValue = 0
                        Me.cboCostCenter.Enabled = False
                    Else
                        Me.cboCostCenter.Enabled = True
                    End If

                    If objAccount.AccountCharacteristicID <> 0 Then
                        Me.txtThirdParty.Enabled = True
                        Me.cmdFindThird.Enabled = True
                    Else
                        If objAccount.ThirdParty = False Then
                            Me.txtThirdParty.Text = ""
                            Me.txtThirdParty.Enabled = False
                            Me.cmdFindThird.Enabled = False
                        End If
                    End If

                    If objAccount.CountableNature = "D" Then
                        Me.lblNaturaleza.Text = "Naturaleza Débito"
                    Else
                        Me.lblNaturaleza.Text = "Naturaleza Crédito"
                    End If

                    mblnActiva = True
                End If
            Else
                MsgBox("Debe seleccionar una cuenta")
                Me.txtClass.Focus()
            End If

            objAccount = Nothing
            objfrmSearchA = Nothing
        End Sub

        Private Sub txtThirdParty_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtThirdParty.Leave
            Dim dsclient As DataSet

            mobjThridParty = New ThirdParties.clsThirdParties
            mobjThridParty.UdlFileName = gstrBackOfficeUDLName
            mobjThridParty.DocumentNumber = Me.txtThirdParty.Text
            mobjThridParty.FirstName = "%"
            mobjThridParty.LastName = "%"
            mobjThridParty.TravelAgencyBranchID = gintTravelAgencyBranchID

            dsclient = mobjThridParty.List()

            If dsclient.Tables(0).Rows.Count = 0 Then   ' no existe el nit
                Dim oo As Object
                Dim ii As System.EventArgs
                cmdFindThird_Click(oo, ii)
            Else
                Me.lblThird.Text = IIf(dsclient.Tables(0).Rows(0).Item("DocumentTypeId") <> 4, dsclient.Tables(0).Rows(0).Item("LastName") & " " &
                            dsclient.Tables(0).Rows(0).Item("FirstName"), dsclient.Tables(0).Rows(0).Item("FirstName"))
                mintThirdID = dsclient.Tables(0).Rows(0).Item("ID")
            End If

            dsclient = Nothing
            mobjThridParty = Nothing
        End Sub

        Private Sub cmdFindThird_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdFindThird.Click
            mobjThridParty = New ThirdParties.clsThirdParties

            Dim objfrmSearchT As frmCustomerSearchc
            objfrmSearchT = New frmCustomerSearchc
            objfrmSearchT.objThirdParty = mobjThridParty
            objfrmSearchT.ThirdPartyTypeID = 0
            objfrmSearchT.ShowDialog()

            If mobjThridParty.DocumentNumber <> Nothing Then
                Me.txtThirdParty.Text = mobjThridParty.DocumentNumber
                Me.lblThird.Text = IIf(mobjThridParty.DocumentTypeID <> 4, mobjThridParty.LastName & " " &
                mobjThridParty.FirstName, mobjThridParty.FirstName)
                mintThirdID = mobjThridParty.ID
            Else
                MessageBox.Show("Debe seleccionar un tercero",
                    "Contabilidad", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Me.txtThirdParty.Focus()
            End If

            mobjThridParty = Nothing
            objfrmSearchT = Nothing
        End Sub

        Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
            Dim oParam = New SqlClient.SqlParameter
            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)
        End Function

        Private Sub txtClass_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtClass.TextChanged
            If txtClass.Text.Length = 1 Then
                txtGoup.Focus()
            End If
        End Sub

        Private Sub txtGoup_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtGoup.TextChanged
            If txtGoup.Text.Length = 1 Then
                txtGreater.Focus()
            End If
        End Sub

        Private Sub txtGreater_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtGreater.TextChanged
            If txtGreater.Text.Length = 2 Then
                txtSub.Focus()
            End If
        End Sub

        Private Sub txtSub_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSub.TextChanged
            If txtSub.Text.Length = 2 Then
                txtAuxiliar.Focus()
            End If
        End Sub

        Private Sub txtSub_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSub.Leave
            Me.txtAuxiliar.Focus()
        End Sub

        Private Sub txtValue_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtValue.TextChanged
            If Me.txtValue.Text.Length > 0 Then
                Try
                    Format(CDec(txtValue.Text), "###,###,###.00")
                Catch ex As Exception
                    Me.txtValue.Text = 0
                    Me.txtValue.Focus()
                End Try
            End If
        End Sub

        Private Sub txtValue_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtValue.LostFocus
            txtValue.Text = Format(CDec(txtValue.Text), "###,###,###.00") 'Modificacion rfa
        End Sub

        Private Sub txtControl_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtControl.TextChanged
            If Me.txtControl.Text.Length > 0 Then
                Try
                    Format(CDec(txtControl.Text), "#,###,###,###.00")
                Catch ex As Exception
                    Me.txtControl.Text = 0
                    Me.txtControl.Focus()
                End Try
            End If
        End Sub

        Private Sub txtControl_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtControl.LostFocus
            txtControl.Text = Format(CDec(txtControl.Text), "###,###,###.00") 'Modificacion rfa
        End Sub


        Private Sub Label8_Click(sender As System.Object, e As System.EventArgs) Handles Label8.Click

        End Sub
        Private Sub txtAuxiliar_TextChanged(sender As System.Object, e As System.EventArgs) Handles txtAuxiliar.TextChanged

        End Sub
        Private Sub Label11_Click(sender As System.Object, e As System.EventArgs) Handles Label11.Click

        End Sub
        Private Sub txtThirdParty_TextChanged(sender As System.Object, e As System.EventArgs) Handles txtThirdParty.TextChanged

        End Sub
        Private Sub Label12_Click(sender As System.Object, e As System.EventArgs) Handles Label12.Click

        End Sub
        Private Sub lblThird_Click(sender As System.Object, e As System.EventArgs) Handles lblThird.Click

        End Sub
        Private Sub lblAccountName_Click(sender As System.Object, e As System.EventArgs) Handles lblAccountName.Click

        End Sub
        Private Sub cboCostCenter_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) Handles cboCostCenter.SelectedIndexChanged

        End Sub
        Private Sub lblSucursal_Click(sender As System.Object, e As System.EventArgs) Handles lblSucursal.Click

        End Sub
        Private Sub Label13_Click(sender As System.Object, e As System.EventArgs) Handles Label13.Click

        End Sub
        Private Sub lblNaturaleza_Click(sender As System.Object, e As System.EventArgs) Handles lblNaturaleza.Click

        End Sub
        Private Sub dtpFecCierre_ValueChanged(sender As System.Object, e As System.EventArgs) Handles dtpFecCierre.ValueChanged

        End Sub
        Private Sub Label1_Click(sender As System.Object, e As System.EventArgs) Handles Label1.Click

        End Sub
        Private Sub grbDetalle_Enter(sender As System.Object, e As System.EventArgs) Handles grbDetalle.Enter

        End Sub
        Private Sub grdCuenta_Navigate(sender As System.Object, ne As System.Windows.Forms.NavigateEventArgs) Handles grdCuenta.Navigate

        End Sub
        Private Sub GroupBox1_Enter(sender As System.Object, e As System.EventArgs) Handles GroupBox1.Enter

        End Sub
        Private Sub tabDetail_Click(sender As System.Object, e As System.EventArgs) Handles tabDetail.Click

        End Sub
        Private Sub grdList_Navigate(sender As System.Object, ne As System.Windows.Forms.NavigateEventArgs) Handles grdList.Navigate

        End Sub
        Private Sub Label4_Click(sender As System.Object, e As System.EventArgs) Handles Label4.Click

        End Sub
        Private Sub cboCompany_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) Handles cboCompany.SelectedIndexChanged

        End Sub
        Private Sub Label2_Click(sender As System.Object, e As System.EventArgs) Handles Label2.Click

        End Sub
        Private Sub TabList_Click(sender As System.Object, e As System.EventArgs) Handles TabList.Click

        End Sub
        Private Sub pnlIntegraPrincipal_Paint(sender As System.Object, e As System.Windows.Forms.PaintEventArgs)

        End Sub
        Private Sub pnlIntegraTittle_Paint(sender As System.Object, e As System.Windows.Forms.PaintEventArgs)

        End Sub
        Private Sub pnlIntegraTitulo_Paint(sender As System.Object, e As System.Windows.Forms.PaintEventArgs)

        End Sub
        Private Sub tlbPrincipal_ItemClicked(sender As System.Object, e As System.Windows.Forms.ToolStripItemClickedEventArgs)

        End Sub
        Private Sub lblTituloControl_Click(sender As System.Object, e As System.EventArgs)

        End Sub
        Private Sub tabListDetail_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) Handles tabListDetail.SelectedIndexChanged

        End Sub
    End Class
End Namespace

