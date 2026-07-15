Imports CrystalDecisions.CrystalReports.Engine
Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.IO

Namespace Reports


    Public Class frmInformationOfPortfolio
        Inherits IntegraMenuUserC.ucIntegraBase
        Public Event Desechar(ByVal TagID As Integer)
        Private frmPrim As frmMain
        Private objParameters As Collection
        Private mobjThridParty As ThirdParties.clsThirdParties
        Private iTipo As Integer
        Friend WithEvents DsRolOpcion1 As Rol.dsRolOpcion
        Friend WithEvents GroupBox7 As System.Windows.Forms.GroupBox
        Friend WithEvents cboMoneda As System.Windows.Forms.ComboBox
        Friend WithEvents GroupBox6 As System.Windows.Forms.GroupBox
        Friend WithEvents chkAllForPago As System.Windows.Forms.CheckBox
        Friend WithEvents cboForPago As System.Windows.Forms.ComboBox
        Friend WithEvents GroupBox8 As System.Windows.Forms.GroupBox
        Private strCityIataCode As String

        Public Property Tipo() As Integer
            Get
                Return iTipo
            End Get
            Set(ByVal Value As Integer)
                iTipo = Value
            End Set
        End Property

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
        Friend WithEvents grdCortDate As System.Windows.Forms.GroupBox
        Friend WithEvents dtDateCorte As System.Windows.Forms.DateTimePicker
        Friend WithEvents BttnOk As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents GroupBox4 As System.Windows.Forms.GroupBox
        Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
        Friend WithEvents OptDateExpiration As System.Windows.Forms.RadioButton
        Friend WithEvents OptInvoiceDate As System.Windows.Forms.RadioButton
        Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents OptResum As System.Windows.Forms.RadioButton
        Friend WithEvents OptDeteils As System.Windows.Forms.RadioButton
        Friend WithEvents grdCustomerType As System.Windows.Forms.GroupBox
        Friend WithEvents cboCustomerType As System.Windows.Forms.ComboBox
        Friend WithEvents grpTravelAgencyBranch As System.Windows.Forms.GroupBox
        Friend WithEvents cboListTravelAgencyBranch As System.Windows.Forms.ComboBox
        Friend WithEvents grpThirdParty As System.Windows.Forms.GroupBox
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents chkAllBranch As System.Windows.Forms.CheckBox
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents chkAllVendedor As System.Windows.Forms.CheckBox
        Friend WithEvents cboZona As System.Windows.Forms.ComboBox
        Friend WithEvents chkAllZona As System.Windows.Forms.CheckBox
        Friend WithEvents chkAllThird As System.Windows.Forms.CheckBox
        Friend WithEvents cmdFindThird2 As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtThirdParty2 As System.Windows.Forms.TextBox
        Friend WithEvents cmdFindThird1 As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtThirdParty1 As System.Windows.Forms.TextBox
        Friend WithEvents Label3 As System.Windows.Forms.Label
        Friend WithEvents Label4 As System.Windows.Forms.Label
        Friend WithEvents optAlfabetico As System.Windows.Forms.RadioButton
        Friend WithEvents optDocumento As System.Windows.Forms.RadioButton
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents lblThird1 As System.Windows.Forms.Label
        Friend WithEvents lblThird2 As System.Windows.Forms.Label
        Friend WithEvents cboVendedor As System.Windows.Forms.ComboBox
        Friend WithEvents chkAllTipoC As System.Windows.Forms.CheckBox
        Friend WithEvents GroupBox5 As System.Windows.Forms.GroupBox
        Friend WithEvents ChkAllCities As System.Windows.Forms.CheckBox
        Friend WithEvents CmbCities As System.Windows.Forms.ComboBox
        Friend WithEvents chkPorCliente As System.Windows.Forms.CheckBox
        Friend WithEvents chkAllTiqueteador As System.Windows.Forms.CheckBox
        Friend WithEvents cboTiqueteador As System.Windows.Forms.ComboBox
        Friend WithEvents grpTiqueteador As System.Windows.Forms.GroupBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmInformationOfPortfolio))
        Me.BttnOk = New IntegraMenuUserC.uscIntegraBoton()
        Me.grdCortDate = New System.Windows.Forms.GroupBox()
        Me.GroupBox7 = New System.Windows.Forms.GroupBox()
        Me.cboMoneda = New System.Windows.Forms.ComboBox()
        Me.GroupBox6 = New System.Windows.Forms.GroupBox()
        Me.chkAllForPago = New System.Windows.Forms.CheckBox()
        Me.cboForPago = New System.Windows.Forms.ComboBox()
        Me.GroupBox5 = New System.Windows.Forms.GroupBox()
        Me.ChkAllCities = New System.Windows.Forms.CheckBox()
        Me.CmbCities = New System.Windows.Forms.ComboBox()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.cboVendedor = New System.Windows.Forms.ComboBox()
        Me.chkAllVendedor = New System.Windows.Forms.CheckBox()
        Me.Label1 = New IntegraMenuUserC.uscLabel()
        Me.grpThirdParty = New System.Windows.Forms.GroupBox()
        Me.GroupBox8 = New System.Windows.Forms.GroupBox()
        Me.optAlfabetico = New System.Windows.Forms.RadioButton()
        Me.optDocumento = New System.Windows.Forms.RadioButton()
        Me.lblThird2 = New IntegraMenuUserC.uscLabel()
        Me.lblThird1 = New IntegraMenuUserC.uscLabel()
        Me.chkAllThird = New System.Windows.Forms.CheckBox()
        Me.cmdFindThird2 = New IntegraMenuUserC.uscIntegraBoton()
        Me.txtThirdParty2 = New System.Windows.Forms.TextBox()
        Me.cmdFindThird1 = New IntegraMenuUserC.uscIntegraBoton()
        Me.txtThirdParty1 = New System.Windows.Forms.TextBox()
        Me.Label3 = New IntegraMenuUserC.uscLabel()
        Me.Label4 = New IntegraMenuUserC.uscLabel()
        Me.grpTravelAgencyBranch = New System.Windows.Forms.GroupBox()
        Me.chkAllBranch = New System.Windows.Forms.CheckBox()
        Me.cboListTravelAgencyBranch = New System.Windows.Forms.ComboBox()
        Me.grdCustomerType = New System.Windows.Forms.GroupBox()
        Me.chkAllTipoC = New System.Windows.Forms.CheckBox()
        Me.cboCustomerType = New System.Windows.Forms.ComboBox()
        Me.GroupBox4 = New System.Windows.Forms.GroupBox()
        Me.chkAllZona = New System.Windows.Forms.CheckBox()
        Me.cboZona = New System.Windows.Forms.ComboBox()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.OptDateExpiration = New System.Windows.Forms.RadioButton()
        Me.OptInvoiceDate = New System.Windows.Forms.RadioButton()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.chkPorCliente = New System.Windows.Forms.CheckBox()
        Me.OptResum = New System.Windows.Forms.RadioButton()
        Me.OptDeteils = New System.Windows.Forms.RadioButton()
        Me.dtDateCorte = New System.Windows.Forms.DateTimePicker()
        Me.grpTiqueteador = New System.Windows.Forms.GroupBox()
        Me.chkAllTiqueteador = New System.Windows.Forms.CheckBox()
        Me.cboTiqueteador = New System.Windows.Forms.ComboBox()
        Me.Label2 = New IntegraMenuUserC.uscLabel()
        Me.DsRolOpcion1 = New Rol.dsRolOpcion()
        Me.grdCortDate.SuspendLayout
        Me.GroupBox7.SuspendLayout
        Me.GroupBox6.SuspendLayout
        Me.GroupBox5.SuspendLayout
        Me.GroupBox1.SuspendLayout
        Me.grpThirdParty.SuspendLayout
        Me.GroupBox8.SuspendLayout
        Me.grpTravelAgencyBranch.SuspendLayout
        Me.grdCustomerType.SuspendLayout
        Me.GroupBox4.SuspendLayout
        Me.GroupBox3.SuspendLayout
        Me.GroupBox2.SuspendLayout
        Me.grpTiqueteador.SuspendLayout
        CType(Me.DsRolOpcion1,System.ComponentModel.ISupportInitialize).BeginInit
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
        'BttnOk
        '
        Me.BttnOk.Location = New System.Drawing.Point(580, 519)
        Me.BttnOk.Name = "BttnOk"
        Me.BttnOk.Size = New System.Drawing.Size(75, 23)
        Me.BttnOk.TabIndex = 8
        Me.BttnOk.Text = "Aceptar"
        '
        'grdCortDate
        '
        Me.grdCortDate.Controls.Add(Me.GroupBox7)
        Me.grdCortDate.Controls.Add(Me.GroupBox6)
        Me.grdCortDate.Controls.Add(Me.GroupBox5)
        Me.grdCortDate.Controls.Add(Me.GroupBox1)
        Me.grdCortDate.Controls.Add(Me.Label1)
        Me.grdCortDate.Controls.Add(Me.grpThirdParty)
        Me.grdCortDate.Controls.Add(Me.grpTravelAgencyBranch)
        Me.grdCortDate.Controls.Add(Me.grdCustomerType)
        Me.grdCortDate.Controls.Add(Me.GroupBox4)
        Me.grdCortDate.Controls.Add(Me.GroupBox3)
        Me.grdCortDate.Controls.Add(Me.GroupBox2)
        Me.grdCortDate.Controls.Add(Me.dtDateCorte)
        Me.grdCortDate.Controls.Add(Me.grpTiqueteador)
        Me.grdCortDate.Location = New System.Drawing.Point(3, 57)
        Me.grdCortDate.Name = "grdCortDate"
        Me.grdCortDate.Size = New System.Drawing.Size(662, 456)
        Me.grdCortDate.TabIndex = 12
        Me.grdCortDate.TabStop = false
        '
        'GroupBox7
        '
        Me.GroupBox7.Controls.Add(Me.cboMoneda)
        Me.GroupBox7.Location = New System.Drawing.Point(356, 386)
        Me.GroupBox7.Name = "GroupBox7"
        Me.GroupBox7.Size = New System.Drawing.Size(156, 49)
        Me.GroupBox7.TabIndex = 17
        Me.GroupBox7.TabStop = false
        Me.GroupBox7.Text = "Moneda"
        '
        'cboMoneda
        '
        Me.cboMoneda.Items.AddRange(New Object() {"Pesos", "Dólares"})
        Me.cboMoneda.Location = New System.Drawing.Point(8, 17)
        Me.cboMoneda.Name = "cboMoneda"
        Me.cboMoneda.Size = New System.Drawing.Size(142, 21)
        Me.cboMoneda.TabIndex = 0
        '
        'GroupBox6
        '
        Me.GroupBox6.Controls.Add(Me.chkAllForPago)
        Me.GroupBox6.Controls.Add(Me.cboForPago)
        Me.GroupBox6.Location = New System.Drawing.Point(7, 386)
        Me.GroupBox6.Name = "GroupBox6"
        Me.GroupBox6.Size = New System.Drawing.Size(343, 48)
        Me.GroupBox6.TabIndex = 16
        Me.GroupBox6.TabStop = false
        Me.GroupBox6.Text = "Forma de Pago"
        '
        'chkAllForPago
        '
        Me.chkAllForPago.AutoSize = true
        Me.chkAllForPago.Checked = true
        Me.chkAllForPago.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkAllForPago.Location = New System.Drawing.Point(256, 14)
        Me.chkAllForPago.Name = "chkAllForPago"
        Me.chkAllForPago.Size = New System.Drawing.Size(56, 17)
        Me.chkAllForPago.TabIndex = 1
        Me.chkAllForPago.Text = "Todas"
        '
        'cboForPago
        '
        Me.cboForPago.Enabled = false
        Me.cboForPago.Items.AddRange(New Object() {"Tarjeta crédito", "Efectivo", "Cheque", "Crédito Agencia", "TC + Otra forma de Pago", "Combinado"})
        Me.cboForPago.Location = New System.Drawing.Point(8, 16)
        Me.cboForPago.Name = "cboForPago"
        Me.cboForPago.Size = New System.Drawing.Size(240, 21)
        Me.cboForPago.TabIndex = 0
        '
        'GroupBox5
        '
        Me.GroupBox5.Controls.Add(Me.ChkAllCities)
        Me.GroupBox5.Controls.Add(Me.CmbCities)
        Me.GroupBox5.Location = New System.Drawing.Point(7, 44)
        Me.GroupBox5.Name = "GroupBox5"
        Me.GroupBox5.Size = New System.Drawing.Size(342, 48)
        Me.GroupBox5.TabIndex = 3
        Me.GroupBox5.TabStop = false
        Me.GroupBox5.Text = "Ciudades"
        '
        'ChkAllCities
        '
        Me.ChkAllCities.AutoSize = true
        Me.ChkAllCities.Checked = true
        Me.ChkAllCities.CheckState = System.Windows.Forms.CheckState.Checked
        Me.ChkAllCities.Location = New System.Drawing.Point(256, 18)
        Me.ChkAllCities.Name = "ChkAllCities"
        Me.ChkAllCities.Size = New System.Drawing.Size(56, 17)
        Me.ChkAllCities.TabIndex = 1
        Me.ChkAllCities.Text = "Todas"
        '
        'CmbCities
        '
        Me.CmbCities.Location = New System.Drawing.Point(8, 16)
        Me.CmbCities.Name = "CmbCities"
        Me.CmbCities.Size = New System.Drawing.Size(240, 21)
        Me.CmbCities.TabIndex = 0
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.cboVendedor)
        Me.GroupBox1.Controls.Add(Me.chkAllVendedor)
        Me.GroupBox1.Location = New System.Drawing.Point(7, 92)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(342, 48)
        Me.GroupBox1.TabIndex = 5
        Me.GroupBox1.TabStop = false
        Me.GroupBox1.Text = "Vendedor"
        '
        'cboVendedor
        '
        Me.cboVendedor.Enabled = false
        Me.cboVendedor.Location = New System.Drawing.Point(8, 16)
        Me.cboVendedor.Name = "cboVendedor"
        Me.cboVendedor.Size = New System.Drawing.Size(240, 21)
        Me.cboVendedor.TabIndex = 2
        '
        'chkAllVendedor
        '
        Me.chkAllVendedor.AutoSize = true
        Me.chkAllVendedor.Checked = true
        Me.chkAllVendedor.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkAllVendedor.Location = New System.Drawing.Point(256, 14)
        Me.chkAllVendedor.Name = "chkAllVendedor"
        Me.chkAllVendedor.Size = New System.Drawing.Size(56, 17)
        Me.chkAllVendedor.TabIndex = 1
        Me.chkAllVendedor.Text = "Todos"
        '
        'Label1
        '
        Me.Label1.AutoSize = true
        Me.Label1.Location = New System.Drawing.Point(16, 20)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(83, 13)
        Me.Label1.TabIndex = 15
        Me.Label1.Text = "Fecha de Corte:"
        '
        'grpThirdParty
        '
        Me.grpThirdParty.Controls.Add(Me.GroupBox8)
        Me.grpThirdParty.Controls.Add(Me.lblThird2)
        Me.grpThirdParty.Controls.Add(Me.lblThird1)
        Me.grpThirdParty.Controls.Add(Me.chkAllThird)
        Me.grpThirdParty.Controls.Add(Me.cmdFindThird2)
        Me.grpThirdParty.Controls.Add(Me.txtThirdParty2)
        Me.grpThirdParty.Controls.Add(Me.cmdFindThird1)
        Me.grpThirdParty.Controls.Add(Me.txtThirdParty1)
        Me.grpThirdParty.Controls.Add(Me.Label3)
        Me.grpThirdParty.Controls.Add(Me.Label4)
        Me.grpThirdParty.Location = New System.Drawing.Point(7, 239)
        Me.grpThirdParty.Name = "grpThirdParty"
        Me.grpThirdParty.Size = New System.Drawing.Size(651, 141)
        Me.grpThirdParty.TabIndex = 10
        Me.grpThirdParty.TabStop = false
        Me.grpThirdParty.Text = "Clientes"
        '
        'GroupBox8
        '
        Me.GroupBox8.Controls.Add(Me.optAlfabetico)
        Me.GroupBox8.Controls.Add(Me.optDocumento)
        Me.GroupBox8.Location = New System.Drawing.Point(349, 16)
        Me.GroupBox8.Name = "GroupBox8"
        Me.GroupBox8.Size = New System.Drawing.Size(279, 58)
        Me.GroupBox8.TabIndex = 28
        Me.GroupBox8.TabStop = false
        Me.GroupBox8.Text = "Orden"
        '
        'optAlfabetico
        '
        Me.optAlfabetico.AutoSize = true
        Me.optAlfabetico.Checked = true
        Me.optAlfabetico.Location = New System.Drawing.Point(25, 19)
        Me.optAlfabetico.Name = "optAlfabetico"
        Me.optAlfabetico.Size = New System.Drawing.Size(72, 17)
        Me.optAlfabetico.TabIndex = 23
        Me.optAlfabetico.TabStop = true
        Me.optAlfabetico.Text = "Alfabetico"
        '
        'optDocumento
        '
        Me.optDocumento.AutoSize = true
        Me.optDocumento.Location = New System.Drawing.Point(143, 19)
        Me.optDocumento.Name = "optDocumento"
        Me.optDocumento.Size = New System.Drawing.Size(99, 17)
        Me.optDocumento.TabIndex = 24
        Me.optDocumento.Text = "Por Documento"
        '
        'lblThird2
        '
        Me.lblThird2.AutoSize = true
        Me.lblThird2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.lblThird2.Location = New System.Drawing.Point(24, 117)
        Me.lblThird2.Name = "lblThird2"
        Me.lblThird2.Size = New System.Drawing.Size(0, 13)
        Me.lblThird2.TabIndex = 27
        '
        'lblThird1
        '
        Me.lblThird1.AutoSize = true
        Me.lblThird1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.lblThird1.Location = New System.Drawing.Point(24, 61)
        Me.lblThird1.Name = "lblThird1"
        Me.lblThird1.Size = New System.Drawing.Size(0, 13)
        Me.lblThird1.TabIndex = 26
        '
        'chkAllThird
        '
        Me.chkAllThird.AutoSize = true
        Me.chkAllThird.Checked = true
        Me.chkAllThird.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkAllThird.Location = New System.Drawing.Point(278, 30)
        Me.chkAllThird.Name = "chkAllThird"
        Me.chkAllThird.Size = New System.Drawing.Size(56, 17)
        Me.chkAllThird.TabIndex = 22
        Me.chkAllThird.Text = "Todos"
        '
        'cmdFindThird2
        '
        Me.cmdFindThird2.Enabled = false
        Me.cmdFindThird2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.cmdFindThird2.Location = New System.Drawing.Point(247, 78)
        Me.cmdFindThird2.Name = "cmdFindThird2"
        Me.cmdFindThird2.Size = New System.Drawing.Size(24, 23)
        Me.cmdFindThird2.TabIndex = 21
        Me.cmdFindThird2.Text = "..."
        '
        'txtThirdParty2
        '
        Me.txtThirdParty2.Enabled = false
        Me.txtThirdParty2.Location = New System.Drawing.Point(49, 81)
        Me.txtThirdParty2.Name = "txtThirdParty2"
        Me.txtThirdParty2.Size = New System.Drawing.Size(192, 20)
        Me.txtThirdParty2.TabIndex = 20
        '
        'cmdFindThird1
        '
        Me.cmdFindThird1.Enabled = false
        Me.cmdFindThird1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.cmdFindThird1.Location = New System.Drawing.Point(247, 26)
        Me.cmdFindThird1.Name = "cmdFindThird1"
        Me.cmdFindThird1.Size = New System.Drawing.Size(24, 23)
        Me.cmdFindThird1.TabIndex = 19
        Me.cmdFindThird1.Text = "..."
        '
        'txtThirdParty1
        '
        Me.txtThirdParty1.Enabled = false
        Me.txtThirdParty1.Location = New System.Drawing.Point(49, 28)
        Me.txtThirdParty1.Name = "txtThirdParty1"
        Me.txtThirdParty1.Size = New System.Drawing.Size(192, 20)
        Me.txtThirdParty1.TabIndex = 18
        '
        'Label3
        '
        Me.Label3.AutoSize = true
        Me.Label3.Location = New System.Drawing.Point(9, 28)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(38, 13)
        Me.Label3.TabIndex = 16
        Me.Label3.Text = "Desde"
        '
        'Label4
        '
        Me.Label4.AutoSize = true
        Me.Label4.Location = New System.Drawing.Point(9, 83)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(35, 13)
        Me.Label4.TabIndex = 17
        Me.Label4.Text = "Hasta"
        '
        'grpTravelAgencyBranch
        '
        Me.grpTravelAgencyBranch.Controls.Add(Me.chkAllBranch)
        Me.grpTravelAgencyBranch.Controls.Add(Me.cboListTravelAgencyBranch)
        Me.grpTravelAgencyBranch.Location = New System.Drawing.Point(355, 64)
        Me.grpTravelAgencyBranch.Name = "grpTravelAgencyBranch"
        Me.grpTravelAgencyBranch.Size = New System.Drawing.Size(303, 48)
        Me.grpTravelAgencyBranch.TabIndex = 4
        Me.grpTravelAgencyBranch.TabStop = false
        Me.grpTravelAgencyBranch.Text = "Sucursales"
        '
        'chkAllBranch
        '
        Me.chkAllBranch.AutoSize = true
        Me.chkAllBranch.Checked = true
        Me.chkAllBranch.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkAllBranch.Location = New System.Drawing.Point(224, 18)
        Me.chkAllBranch.Name = "chkAllBranch"
        Me.chkAllBranch.Size = New System.Drawing.Size(56, 17)
        Me.chkAllBranch.TabIndex = 1
        Me.chkAllBranch.Text = "Todas"
        '
        'cboListTravelAgencyBranch
        '
        Me.cboListTravelAgencyBranch.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboListTravelAgencyBranch.Enabled = false
        Me.cboListTravelAgencyBranch.Location = New System.Drawing.Point(8, 16)
        Me.cboListTravelAgencyBranch.Name = "cboListTravelAgencyBranch"
        Me.cboListTravelAgencyBranch.Size = New System.Drawing.Size(210, 21)
        Me.cboListTravelAgencyBranch.TabIndex = 0
        '
        'grdCustomerType
        '
        Me.grdCustomerType.Controls.Add(Me.chkAllTipoC)
        Me.grdCustomerType.Controls.Add(Me.cboCustomerType)
        Me.grdCustomerType.Location = New System.Drawing.Point(356, 162)
        Me.grdCustomerType.Name = "grdCustomerType"
        Me.grdCustomerType.Size = New System.Drawing.Size(302, 48)
        Me.grdCustomerType.TabIndex = 9
        Me.grdCustomerType.TabStop = false
        Me.grdCustomerType.Text = "Tipo de Cliente"
        '
        'chkAllTipoC
        '
        Me.chkAllTipoC.AutoSize = true
        Me.chkAllTipoC.Checked = true
        Me.chkAllTipoC.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkAllTipoC.Location = New System.Drawing.Point(223, 14)
        Me.chkAllTipoC.Name = "chkAllTipoC"
        Me.chkAllTipoC.Size = New System.Drawing.Size(56, 17)
        Me.chkAllTipoC.TabIndex = 1
        Me.chkAllTipoC.Text = "Todos"
        '
        'cboCustomerType
        '
        Me.cboCustomerType.Enabled = false
        Me.cboCustomerType.Location = New System.Drawing.Point(8, 16)
        Me.cboCustomerType.Name = "cboCustomerType"
        Me.cboCustomerType.Size = New System.Drawing.Size(209, 21)
        Me.cboCustomerType.TabIndex = 0
        '
        'GroupBox4
        '
        Me.GroupBox4.Controls.Add(Me.chkAllZona)
        Me.GroupBox4.Controls.Add(Me.cboZona)
        Me.GroupBox4.Location = New System.Drawing.Point(7, 189)
        Me.GroupBox4.Name = "GroupBox4"
        Me.GroupBox4.Size = New System.Drawing.Size(342, 48)
        Me.GroupBox4.TabIndex = 8
        Me.GroupBox4.TabStop = false
        Me.GroupBox4.Text = "Zonas"
        '
        'chkAllZona
        '
        Me.chkAllZona.AutoSize = true
        Me.chkAllZona.Checked = true
        Me.chkAllZona.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkAllZona.Location = New System.Drawing.Point(256, 14)
        Me.chkAllZona.Name = "chkAllZona"
        Me.chkAllZona.Size = New System.Drawing.Size(56, 17)
        Me.chkAllZona.TabIndex = 1
        Me.chkAllZona.Text = "Todas"
        '
        'cboZona
        '
        Me.cboZona.Enabled = false
        Me.cboZona.Location = New System.Drawing.Point(8, 16)
        Me.cboZona.Name = "cboZona"
        Me.cboZona.Size = New System.Drawing.Size(240, 21)
        Me.cboZona.TabIndex = 0
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.OptDateExpiration)
        Me.GroupBox3.Controls.Add(Me.OptInvoiceDate)
        Me.GroupBox3.Location = New System.Drawing.Point(7, 140)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(342, 48)
        Me.GroupBox3.TabIndex = 7
        Me.GroupBox3.TabStop = false
        Me.GroupBox3.Text = "Analisis"
        '
        'OptDateExpiration
        '
        Me.OptDateExpiration.AutoSize = true
        Me.OptDateExpiration.Location = New System.Drawing.Point(144, 16)
        Me.OptDateExpiration.Name = "OptDateExpiration"
        Me.OptDateExpiration.Size = New System.Drawing.Size(131, 17)
        Me.OptDateExpiration.TabIndex = 1
        Me.OptDateExpiration.Text = "Fecha de Vencimiento"
        '
        'OptInvoiceDate
        '
        Me.OptInvoiceDate.AutoSize = true
        Me.OptInvoiceDate.Checked = true
        Me.OptInvoiceDate.Location = New System.Drawing.Point(12, 16)
        Me.OptInvoiceDate.Name = "OptInvoiceDate"
        Me.OptInvoiceDate.Size = New System.Drawing.Size(109, 17)
        Me.OptInvoiceDate.TabIndex = 0
        Me.OptInvoiceDate.TabStop = true
        Me.OptInvoiceDate.Text = "Fecha de Factura"
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.chkPorCliente)
        Me.GroupBox2.Controls.Add(Me.OptResum)
        Me.GroupBox2.Controls.Add(Me.OptDeteils)
        Me.GroupBox2.Location = New System.Drawing.Point(356, 13)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(302, 48)
        Me.GroupBox2.TabIndex = 2
        Me.GroupBox2.TabStop = false
        Me.GroupBox2.Text = "Tipo "
        '
        'chkPorCliente
        '
        Me.chkPorCliente.AutoSize = true
        Me.chkPorCliente.Location = New System.Drawing.Point(221, 24)
        Me.chkPorCliente.Name = "chkPorCliente"
        Me.chkPorCliente.Size = New System.Drawing.Size(77, 17)
        Me.chkPorCliente.TabIndex = 2
        Me.chkPorCliente.Text = "Por Cliente"
        '
        'OptResum
        '
        Me.OptResum.AutoSize = true
        Me.OptResum.Checked = true
        Me.OptResum.Location = New System.Drawing.Point(120, 24)
        Me.OptResum.Name = "OptResum"
        Me.OptResum.Size = New System.Drawing.Size(72, 17)
        Me.OptResum.TabIndex = 1
        Me.OptResum.TabStop = true
        Me.OptResum.Text = "Resumido"
        '
        'OptDeteils
        '
        Me.OptDeteils.AutoSize = true
        Me.OptDeteils.Location = New System.Drawing.Point(31, 19)
        Me.OptDeteils.Name = "OptDeteils"
        Me.OptDeteils.Size = New System.Drawing.Size(70, 17)
        Me.OptDeteils.TabIndex = 0
        Me.OptDeteils.Text = "Detallado"
        '
        'dtDateCorte
        '
        Me.dtDateCorte.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtDateCorte.Location = New System.Drawing.Point(110, 18)
        Me.dtDateCorte.Name = "dtDateCorte"
        Me.dtDateCorte.Size = New System.Drawing.Size(112, 20)
        Me.dtDateCorte.TabIndex = 1
        '
        'grpTiqueteador
        '
        Me.grpTiqueteador.Controls.Add(Me.chkAllTiqueteador)
        Me.grpTiqueteador.Controls.Add(Me.cboTiqueteador)
        Me.grpTiqueteador.Location = New System.Drawing.Point(355, 113)
        Me.grpTiqueteador.Name = "grpTiqueteador"
        Me.grpTiqueteador.Size = New System.Drawing.Size(303, 48)
        Me.grpTiqueteador.TabIndex = 6
        Me.grpTiqueteador.TabStop = false
        Me.grpTiqueteador.Text = "Tiqueteador"
        '
        'chkAllTiqueteador
        '
        Me.chkAllTiqueteador.AutoSize = true
        Me.chkAllTiqueteador.Checked = true
        Me.chkAllTiqueteador.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkAllTiqueteador.Location = New System.Drawing.Point(224, 13)
        Me.chkAllTiqueteador.Name = "chkAllTiqueteador"
        Me.chkAllTiqueteador.Size = New System.Drawing.Size(56, 17)
        Me.chkAllTiqueteador.TabIndex = 1
        Me.chkAllTiqueteador.Text = "Todos"
        '
        'cboTiqueteador
        '
        Me.cboTiqueteador.Enabled = false
        Me.cboTiqueteador.Location = New System.Drawing.Point(8, 16)
        Me.cboTiqueteador.Name = "cboTiqueteador"
        Me.cboTiqueteador.Size = New System.Drawing.Size(210, 21)
        Me.cboTiqueteador.TabIndex = 0
        '
        'Label2
        '
        Me.Label2.Location = New System.Drawing.Point(0, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(100, 23)
        Me.Label2.TabIndex = 0
        '
        'DsRolOpcion1
        '
        Me.DsRolOpcion1.DataSetName = "dsRolOpcion"
        Me.DsRolOpcion1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'frmInformationOfPortfolio
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.Controls.Add(Me.grdCortDate)
        Me.Controls.Add(Me.BttnOk)
        Me.Name = "frmInformationOfPortfolio"
        Me.Size = New System.Drawing.Size(668, 545)
        Me.Controls.SetChildIndex(Me.BttnOk, 0)
        Me.Controls.SetChildIndex(Me.grdCortDate, 0)
        Me.grdCortDate.ResumeLayout(false)
        Me.grdCortDate.PerformLayout
        Me.GroupBox7.ResumeLayout(false)
        Me.GroupBox6.ResumeLayout(false)
        Me.GroupBox6.PerformLayout
        Me.GroupBox5.ResumeLayout(false)
        Me.GroupBox5.PerformLayout
        Me.GroupBox1.ResumeLayout(false)
        Me.GroupBox1.PerformLayout
        Me.grpThirdParty.ResumeLayout(false)
        Me.grpThirdParty.PerformLayout
        Me.GroupBox8.ResumeLayout(false)
        Me.GroupBox8.PerformLayout
        Me.grpTravelAgencyBranch.ResumeLayout(false)
        Me.grpTravelAgencyBranch.PerformLayout
        Me.grdCustomerType.ResumeLayout(false)
        Me.grdCustomerType.PerformLayout
        Me.GroupBox4.ResumeLayout(false)
        Me.GroupBox4.PerformLayout
        Me.GroupBox3.ResumeLayout(false)
        Me.GroupBox3.PerformLayout
        Me.GroupBox2.ResumeLayout(false)
        Me.GroupBox2.PerformLayout
        Me.grpTiqueteador.ResumeLayout(false)
        Me.grpTiqueteador.PerformLayout
        CType(Me.DsRolOpcion1,System.ComponentModel.ISupportInitialize).EndInit
        Me.ResumeLayout(false)

End Sub

#End Region

        Private Sub frmInformationOfPortfolio_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

            'frmPrim = Me.ParentForm
            ''frmPrim.tlbPrincipal.Buttons.Item(0).Enabled = False    'primero
            ''frmPrim.tlbPrincipal.Buttons.Item(1).Enabled = False    'anterior
            ''frmPrim.tlbPrincipal.Buttons.Item(2).Enabled = False    'siguiente
            ''frmPrim.tlbPrincipal.Buttons.Item(3).Enabled = False    'ultimo
            ''frmPrim.tlbPrincipal.Buttons.Item(4).Enabled = False    'ultimo
            ''frmPrim.tlbPrincipal.Buttons.Item(5).Enabled = False    'ultimo
            ''frmPrim.tlbPrincipal.Buttons.Item(6).Enabled = False    'editar
            ''frmPrim.tlbPrincipal.Buttons.Item(7).Enabled = False    'salvar
            ''frmPrim.tlbPrincipal.Buttons.Item(8).Enabled = False    'deshacer
            ''frmPrim.tlbPrincipal.Buttons.Item(9).Enabled = False    'eliminar


            strCityIataCode = ""
            RemoveHandler CmbCities.SelectedIndexChanged, AddressOf CmbCities_SelectedIndexChanged
            Call ListCities()
            Call ListBranches()

            AddHandler CmbCities.SelectedIndexChanged, AddressOf CmbCities_SelectedIndexChanged

            'Dim dsTravelAgencyBranches As New DataSet
            'Dim tblBranches As New DataTable("Branches")
            'tblBranches.Columns.Add("ID", System.Type.GetType("System.Int32"))
            'tblBranches.Columns.Add("Name", System.Type.GetType("System.String"))
            'dsTravelAgencyBranches.Tables.Add(tblBranches)
            'Dim dsCopy As DataSet = dsTravelAgencyBranches.Clone()

            'Dim objOficce As Object

            'For Each objOficce In gcolTravelAgencyBranches

            '  Dim drNewRow As DataRow = _
            '      dsTravelAgencyBranches.Tables("Branches").NewRow

            '  drNewRow("ID") = objOficce.ID
            '  drNewRow("Name") = objOficce.Name
            '  dsTravelAgencyBranches.Tables("Branches").Rows.Add(drNewRow)

            '  Dim drNewRow1 As DataRow = _
            '                  dsCopy.Tables("Branches").NewRow

            '  drNewRow1("ID") = objOficce.ID
            '  drNewRow1("Name") = objOficce.Name
            '  dsCopy.Tables("Branches").Rows.Add(drNewRow1)

            'Next
            'objOficce = Nothing

            'Me.cboListTravelAgencyBranch.DataSource = dsTravelAgencyBranches.Tables(0)
            'Me.cboListTravelAgencyBranch.DisplayMember = "Name"
            'Me.cboListTravelAgencyBranch.ValueMember = "ID"

            ''''''''''''''''''''''''
            '''''
            Dim objBasicTable As New BasicTables.clsBasicTable
            Dim dsZona As New DataSet

            Try
                objBasicTable.UdlFileName = gstrBackOfficeUDLName
                objBasicTable.TableName = "Zones"
                objBasicTable.Name = ""

                dsZona = objBasicTable.List

                Me.cboZona.DataSource = dsZona.Tables(0)   '.Table    'dsDestiny.Tables(0)
                Me.cboZona.DisplayMember = "Name"
                Me.cboZona.ValueMember = "ID"

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objBasicTable = Nothing
            End Try

            ''''''''''''''''''''''''''''''''

            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.SPName = "sp_GetVendedor"

            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            objParameters = New Collection

            Dim intbranch As Integer

            If Me.chkAllBranch.Checked Then ' todos los vendedores
                intbranch = 0
            Else    ' los vendedores de una sucursal
                intbranch = Me.cboListTravelAgencyBranch.SelectedValue
            End If

            AddParameter("@intTravelAgencyID", DbType.Int32, gintTravelAgencyID, ParameterDirection.Input)
            AddParameter("@intTravelAgencyBranchID", DbType.Int32, intbranch, ParameterDirection.Input)

            If objDatabase.ExecuteSP(objParameters) Then
                Dim dsVendedor As New DataSet
                dsVendedor = objDatabase.Dataset
                Me.cboVendedor.DataSource = dsVendedor.Tables(0)
                Me.cboVendedor.DisplayMember = "name"
                Me.cboVendedor.ValueMember = "ID"
            Else
                Throw New System.Exception(objDatabase.ErrorNumber.ToString +
                    " " + objDatabase.ErrorDescription)
            End If

            objDatabase = Nothing

            ' [aarguelles 02/01/2009]
            ' Carga de los datos de tiqueteadores
            objDatabase = New DataBaseCompV2.clsDbOperation
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.SPName = "sp_GetTiqueteador"

            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            objParameters = New Collection

            'Dim intbranch As Integer

            If Me.chkAllBranch.Checked Then ' todos los tiqueteadores
                intbranch = 0
            Else    ' los tiqueteadores de una sucursal
                intbranch = Me.cboListTravelAgencyBranch.SelectedValue
            End If

            AddParameter("@intTravelAgencyID", DbType.Int32, gintTravelAgencyID, ParameterDirection.Input)
            AddParameter("@intTravelAgencyBranchID", DbType.Int32, intbranch, ParameterDirection.Input)

            If objDatabase.ExecuteSP(objParameters) Then

                Dim dsTiqueteador As New DataSet
                dsTiqueteador = objDatabase.Dataset

                Me.cboTiqueteador.DataSource = dsTiqueteador.Tables(0)
                Me.cboTiqueteador.DisplayMember = "name"
                Me.cboTiqueteador.ValueMember = "ID"


            Else

                Throw New System.Exception(objDatabase.ErrorNumber.ToString +
                    " " + objDatabase.ErrorDescription)

            End If

            objDatabase = Nothing
            ' Fin [aarguelles 02/01/2009]

            ''''''''''''''''''''''''''''''
            If Me.Tipo = 0 Then

                Me.chkAllTipoC.Checked = True
                Me.chkAllTipoC.Enabled = True
                Me.cboCustomerType.Enabled = False

                '''''
                Dim objBasicTable1 As New BasicTables.clsBasicTable
                Dim dsZona1 As New DataSet

                Try
                    objBasicTable1.UdlFileName = gstrBackOfficeUDLName
                    objBasicTable1.TableName = "CustomerType"
                    objBasicTable1.Name = ""

                    dsZona1 = objBasicTable1.List

                    Me.cboCustomerType.DataSource = dsZona1.Tables(0)
                    Me.cboCustomerType.DisplayMember = "Name"
                    Me.cboCustomerType.ValueMember = "ID"

                Catch ex As Exception
                    MessageBox.Show(ex.Message, Me.Text)
                Finally
                    objBasicTable1 = Nothing
                End Try

            Else

                'Me.chkAllTipoC.Enabled = False
                'Me.cboCustomerType.Enabled = False
                'Me.grdCustomerType.Text = "Tipo de Proveedor"

                Me.chkPorCliente.Checked = False
                Me.chkPorCliente.Hide()

                Me.chkAllTipoC.Checked = True
                Me.grdCustomerType.Hide()

                ' [arguellesa 02/01/2009]
                ' Se oculta el grupo de controles correspondiente a tiqueteador
                Me.grpTiqueteador.Hide()
                ' Fin [arguellesa 02/01/2009]

                Me.grpThirdParty.Text = "Proveedores "

            End If

            Me.cboForPago.SelectedIndex = 0
            Me.cboMoneda.SelectedIndex = 0

        End Sub

        Private Sub ListCities()
            Dim objCity As New Cities.clsCities
            Dim dsCities As New DataSet

            Try
                objCity.UdlFileName = gstrBackOfficeUDLName

                dsCities = objCity.ListByBranch

                Me.CmbCities.DataSource = Nothing
                Me.CmbCities.Items.Clear()
                Me.CmbCities.DataSource = dsCities.Tables(0)
                Me.CmbCities.DisplayMember = "Name"
                Me.CmbCities.ValueMember = "IATACode"

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objCity = Nothing
            End Try

        End Sub

        Private Sub ListBranches()
            Dim objBranch As New TravelAgencies.clsTravelAgencyBranches
            Dim dsBranch As New DataSet
            Dim intCant As Integer

            Try
                objBranch.UdlFileName = gstrBackOfficeUDLName
                objBranch.CityIataCode = strCityIataCode

                dsBranch = objBranch.ListBranchByIATACode

                Me.cboListTravelAgencyBranch.DataSource = Nothing
                Me.cboListTravelAgencyBranch.Items.Clear()
                Me.cboListTravelAgencyBranch.DataSource = dsBranch.Tables(0)
                Me.cboListTravelAgencyBranch.DisplayMember = "Name"
                Me.cboListTravelAgencyBranch.ValueMember = "ID"

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objBranch = Nothing
            End Try

        End Sub

        Private Sub BttnOk_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BttnOk.Click
            Dim FilterCityBranchAnalysis As String = String.Empty   ' Se usa una cadena en este múltiple parámetro para pasar ciudad, sucursal y tipo de análisis

            Dim intBranch As Integer
            If Me.chkAllBranch.Checked Then
                intBranch = 0
                FilterCityBranchAnalysis = "** **"
            Else
                intBranch = Me.cboListTravelAgencyBranch.SelectedValue
                FilterCityBranchAnalysis = "**" & Me.cboListTravelAgencyBranch.SelectedItem.row("Name") & "**"
            End If

            Dim intDetallado As Integer
            If Me.OptDeteils.Checked Then
                intDetallado = 1
            Else
                intDetallado = 0
            End If

            Dim intVendedor As Integer
            Dim strVendedor As String
            If Me.chkAllVendedor.Checked Then
                intVendedor = 0
                strVendedor = ""
            Else
                intVendedor = Me.cboVendedor.SelectedValue
                strVendedor = Me.cboVendedor.Text
            End If

            ' [aarguelles 02/01/2009]
            ' Implementación de filtro por tiqueteador        
            Dim intTiqueteador As Integer
            Dim strTiqueteador As String
            If Me.chkAllTiqueteador.Checked Then
                intTiqueteador = 0
                strTiqueteador = ""
            Else
                intTiqueteador = Me.cboTiqueteador.SelectedValue
                strTiqueteador = Me.cboTiqueteador.Text
            End If
            ' Fin [aarguelles 02/01/2009]

            Dim intFechaFactura As Integer
            If Me.OptInvoiceDate.Checked Then
                intFechaFactura = 1
                FilterCityBranchAnalysis += "1"
            Else
                intFechaFactura = 0
                FilterCityBranchAnalysis += "0"
            End If

            Dim intZona As Integer
            Dim strZona As String
            If Me.chkAllZona.Checked Then
                intZona = 0
                strZona = ""
            Else
                intZona = Me.cboZona.SelectedValue
                strZona = "Zona: " & Me.cboZona.Text
            End If

            '''''''''''''''''''''''''''''''''''''''''''''''
            Dim intCustomerType As Integer
            If Me.Tipo = 0 Then
                If Me.chkAllTipoC.Checked Then
                    intCustomerType = 0
                Else
                    intCustomerType = Me.cboCustomerType.SelectedValue
                End If
            Else
                intCustomerType = 0
            End If

            'If Me.cboCustomerType.Text = "Corporativo" Then
            '    intCustomerType = 1
            'ElseIf Me.cboCustomerType.Text = "Personal" Then
            '    intCustomerType = 0
            'Else ' Me.cboCustomerType.Text = "Ambos" Then
            '    intCustomerType = 2
            'End If

            '''''''''''''''''''''''''''''''''''''''''''''''''''''

            Dim intOrden As Integer
            If Me.optAlfabetico.Checked = True Then
                intOrden = 1 'Alfabetico
            Else
                intOrden = 0 'Por Cedula
            End If

            Dim strTercero1 As String
            Dim strTercero2 As String
            If Me.chkAllThird.Checked = True Then
                strTercero1 = ""
                strTercero2 = ""
            Else
                strTercero1 = Me.txtThirdParty1.Text
                strTercero2 = Me.txtThirdParty2.Text
            End If


            If Me.ChkAllCities.Checked Then
                strCityIataCode = ""
                FilterCityBranchAnalysis = " " & FilterCityBranchAnalysis
            Else
                strCityIataCode = Me.CmbCities.SelectedValue
                FilterCityBranchAnalysis = Me.CmbCities.SelectedItem.row("Name") & FilterCityBranchAnalysis
            End If

            'PENDIENTE DEFINIR
            Dim intVenta As Integer
            intVenta = Me.Tipo    ' 0 ventas, 1 es ctas por pagar

            Dim objDatabase As New DataBaseCompV2.clsDbOperation

            objDatabase.SPName = "sp_Cartera"
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            objParameters = New Collection

            AddParameter("@intTravelAgencyID", DbType.Int32, gintTravelAgencyID, ParameterDirection.Input)
            AddParameter("@intBranchID", DbType.Int32, intBranch, ParameterDirection.Input)
            AddParameter("@intDetallado", DbType.Int32, intDetallado, ParameterDirection.Input)
            AddParameter("@intVendedor", DbType.Int32, intVendedor, ParameterDirection.Input)
            ' [aarguelles 02/01/2009]
            ' Parámetros adicionales para el sp
            AddParameter("@intTiqueteador", DbType.Int32, intTiqueteador, ParameterDirection.Input)
            ' Fin [aarguelles 02/01/2009]
            AddParameter("@intFechaFactura", DbType.Int32, intFechaFactura, ParameterDirection.Input)
            AddParameter("@intZona", DbType.Int32, intZona, ParameterDirection.Input)
            AddParameter("@intCustomerType", DbType.Int32, intCustomerType, ParameterDirection.Input)
            AddParameter("@intOrden", DbType.Int32, intOrden, ParameterDirection.Input)
            AddParameter("@datCorte", DbType.DateTime, Me.dtDateCorte.Value, ParameterDirection.Input)
            AddParameter("@strThird1", DbType.String, strTercero1, ParameterDirection.Input)
            AddParameter("@strThird2", DbType.String, strTercero2, ParameterDirection.Input)
            AddParameter("@intNumDecimals", DbType.Int32, gintDecimalPrecision, ParameterDirection.Input)
            AddParameter("@intVenta", DbType.Int32, intVenta, ParameterDirection.Input)
            AddParameter("@strVendedor", DbType.String, strVendedor, ParameterDirection.Input)
            ' [aarguelles 02/01/2009]
            ' Parámetros adicionales para el sp
            AddParameter("@strTiqueteador", DbType.String, strTiqueteador, ParameterDirection.Input)
            ' Fin [aarguelles 02/01/2009]
            AddParameter("@strCityIataCode", DbType.String, strCityIataCode, ParameterDirection.Input)
            AddParameter("@strNomAgencia", DbType.String, gstrtravelAgencyName, ParameterDirection.InputOutput)
            '''''''''''''''''''''''''''''''''''''''''
            AddParameter("@booAllforPago", DbType.Boolean, Me.chkAllForPago.Checked, ParameterDirection.Input)
            AddParameter("@intForPago", DbType.Int32, Me.cboForPago.SelectedIndex, ParameterDirection.Input)
            AddParameter("@intMoneda", DbType.Int32, Me.cboMoneda.SelectedIndex, ParameterDirection.Input)


            If objDatabase.ExecuteSP(objParameters) Then

                Dim dsAuxiliar As DataSet
                dsAuxiliar = objDatabase.Dataset

                Dim rptReport As New Integra_Report.Integra_report.ReportDocument
                Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table
                Dim MyTable As CrystalDecisions.CrystalReports.Engine.Table
                Dim myLogin As CrystalDecisions.Shared.TableLogOnInfo

                If intDetallado = 1 Then
                    If chkPorCliente.Checked Then
                        rptReport.Load(Directory.GetCurrentDirectory().ToString() &
                                       "\Reports\AnalisisOfPortfolio\rptCarteraDetalladoPorCliente.rpt")
                    Else
                        rptReport.Load(Directory.GetCurrentDirectory().ToString() &
                                       "\Reports\AnalisisOfPortfolio\rptCarteraDetallado.rpt")
                    End If

                Else
                    If chkPorCliente.Checked Then

                        rptReport.Load(Directory.GetCurrentDirectory().ToString() &
                                      "\Reports\AnalisisOfPortfolio\rptCarteraResumidoPorCliente.rpt")
                    Else
                        rptReport.Load(Directory.GetCurrentDirectory().ToString() &
                                       "\Reports\AnalisisOfPortfolio\rptCarteraResumido.rpt")
                    End If

                End If

                tbCurrent = rptReport.Database.Tables(0)
                tbCurrent.SetDataSource(dsAuxiliar.Tables(0))
                Dim strAgencia As String = gstrtravelAgencyName
                'rptReport.SetParameterValue("Agencia", objParameters.Item(16).value())
                rptReport.SetParameterValue("Agencia", strAgencia)

                rptReport.SetParameterValue("sZona", strZona)
                rptReport.SetParameterValue("FilterCityBranchAnalysis", FilterCityBranchAnalysis)     ' Se agrega parámetro para ciudad, sucursal y tipo análisis

                Dim txtpagIn As String
                If Me.chkAllForPago.Checked Then
                    txtpagIn = "Todas"
                Else
                    txtpagIn = Me.cboForPago.SelectedItem
                End If
                rptReport.SetParameterValue("Moneda", Me.cboMoneda.SelectedItem)
                rptReport.SetParameterValue("forPago", txtpagIn)


                For Each MyTable In rptReport.Database.Tables
                    myLogin = MyTable.LogOnInfo
                    myLogin.ConnectionInfo.Password = gstrDBPassword
                    myLogin.ConnectionInfo.UserID = gstrDBUser
                    MyTable.ApplyLogOnInfo(myLogin)
                Next

                Dim objfrmReportView As frmReportView  'cambiar y abajo el report
                objfrmReportView = New frmReportView
                objfrmReportView.Tittle = Me.Tittle
                objfrmReportView.Source = rptReport

                objfrmReportView.Show()
                objfrmReportView = Nothing

                dsAuxiliar = Nothing

            Else

                MsgBox("Error al generar el reporte " &
                        objDatabase.ErrorNumber.ToString &
                        objDatabase.ErrorDescription)

            End If

            objDatabase = Nothing

        End Sub

        Private Sub txtThirdParty1_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtThirdParty1.Leave

            If Len(Me.txtThirdParty1.Text) > 0 Then
                Dim dsclient As DataSet
                mobjThridParty = New ThirdParties.clsThirdParties
                mobjThridParty.UdlFileName = gstrBackOfficeUDLName

                'mobjThridParty.ThirdPartyTypeID = 0
                mobjThridParty.DocumentNumber = Me.txtThirdParty1.Text
                mobjThridParty.FirstName = "%"
                mobjThridParty.LastName = "%"
                mobjThridParty.TravelAgencyBranchID = gintTravelAgencyBranchID

                dsclient = mobjThridParty.List()

                If dsclient.Tables(0).Rows.Count = 0 Then   ' no existe el nit

                    MsgBox("No existe el tercero")
                    Dim oo As Object
                    Dim ii As System.EventArgs
                    cmdFindThird1_Click(oo, ii)

                Else

                    Me.lblThird1.Text = IIf(dsclient.Tables(0).Rows(0).Item("DocumentTypeId") <> 4, dsclient.Tables(0).Rows(0).Item("LastName") & " " &
                            dsclient.Tables(0).Rows(0).Item("FirstName"), dsclient.Tables(0).Rows(0).Item("FirstName"))

                End If

                dsclient = Nothing
                mobjThridParty = Nothing
            End If
        End Sub

        Private Sub cmdFindThird1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdFindThird1.Click

            mobjThridParty = New ThirdParties.clsThirdParties

            Dim objfrmSearchT As frmCustomerSearchc
            objfrmSearchT = New frmCustomerSearchc

            objfrmSearchT.objThirdParty = mobjThridParty

            objfrmSearchT.ThirdPartyTypeID = 0

            objfrmSearchT.ShowDialog()

            Me.txtThirdParty1.Text = mobjThridParty.DocumentNumber
            Me.lblThird1.Text = IIf(mobjThridParty.DocumentTypeID <> 4, mobjThridParty.LastName & " " &
                mobjThridParty.FirstName, mobjThridParty.FirstName)

            mobjThridParty = Nothing
            objfrmSearchT = Nothing

        End Sub

        Private Sub txtThirdParty2_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtThirdParty2.Leave

            Dim dsclient As DataSet
            mobjThridParty = New ThirdParties.clsThirdParties
            mobjThridParty.UdlFileName = gstrBackOfficeUDLName

            'mobjThridParty.ThirdPartyTypeID = 0
            mobjThridParty.DocumentNumber = Me.txtThirdParty2.Text
            mobjThridParty.FirstName = "%"
            mobjThridParty.LastName = "%"
            mobjThridParty.TravelAgencyBranchID = gintTravelAgencyBranchID

            dsclient = mobjThridParty.List()

            If dsclient.Tables(0).Rows.Count = 0 Then   ' no existe el nit

                MsgBox("No existe el tercero")
                Dim oo As Object
                Dim ii As System.EventArgs
                cmdFindThird2_Click(oo, ii)

            Else

                Me.lblThird2.Text = IIf(dsclient.Tables(0).Rows(0).Item("DocumentTypeId") <> 4, dsclient.Tables(0).Rows(0).Item("LastName") & " " &
                            dsclient.Tables(0).Rows(0).Item("FirstName"), dsclient.Tables(0).Rows(0).Item("FirstName"))


            End If

            dsclient = Nothing
            mobjThridParty = Nothing


        End Sub

        Private Sub cmdFindThird2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdFindThird2.Click

            mobjThridParty = New ThirdParties.clsThirdParties

            Dim objfrmSearchT As frmCustomerSearchc
            objfrmSearchT = New frmCustomerSearchc

            objfrmSearchT.objThirdParty = mobjThridParty

            objfrmSearchT.ThirdPartyTypeID = 0

            objfrmSearchT.ShowDialog()

            Me.txtThirdParty2.Text = mobjThridParty.DocumentNumber
            Me.lblThird2.Text = IIf(mobjThridParty.DocumentTypeID <> 4, mobjThridParty.LastName & " " &
                mobjThridParty.FirstName, mobjThridParty.FirstName)

            mobjThridParty = Nothing
            objfrmSearchT = Nothing

        End Sub

        Private Sub chkAllThird_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAllThird.CheckedChanged

            If Me.chkAllThird.Checked Then

                Me.txtThirdParty1.Enabled = False
                Me.txtThirdParty2.Enabled = False
                Me.cmdFindThird1.Enabled = False
                Me.cmdFindThird2.Enabled = False

            Else

                Me.txtThirdParty1.Enabled = True
                Me.txtThirdParty2.Enabled = True
                Me.cmdFindThird1.Enabled = True
                Me.cmdFindThird2.Enabled = True
                Me.txtThirdParty1.Focus()

            End If

        End Sub

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)

            Select Case intButtomIndex

                Case 10 'Salir

                    ' despues quitar
                    ''frmPrim.tlbPrincipal.Buttons.Item(0).Enabled = True    'primero
                    ''frmPrim.tlbPrincipal.Buttons.Item(1).Enabled = True    'anterior
                    ''frmPrim.tlbPrincipal.Buttons.Item(2).Enabled = True    'siguiente
                    ''frmPrim.tlbPrincipal.Buttons.Item(3).Enabled = True    'ultimo
                    ''frmPrim.tlbPrincipal.Buttons.Item(4).Enabled = True    'ultimo
                    ''frmPrim.tlbPrincipal.Buttons.Item(5).Enabled = True    'ultimo
                    ''frmPrim.tlbPrincipal.Buttons.Item(6).Enabled = True    'editar
                    ''frmPrim.tlbPrincipal.Buttons.Item(7).Enabled = True    'salvar
                    ''frmPrim.tlbPrincipal.Buttons.Item(8).Enabled = True    'deshacer
                    ''frmPrim.tlbPrincipal.Buttons.Item(9).Enabled = True    'eliminar

                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()

            End Select
        End Sub

        Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
            Dim oParam = New SqlClient.SqlParameter

            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)

        End Function

        Private Sub chkAllBranch_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAllBranch.CheckedChanged

            If Me.chkAllBranch.Checked Then
                Me.cboListTravelAgencyBranch.Enabled = False
            Else
                Me.cboListTravelAgencyBranch.Enabled = True
            End If

        End Sub

        Private Sub chkAllZona_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAllZona.CheckedChanged

            If Me.chkAllZona.Checked Then
                Me.cboZona.Enabled = False
            Else
                Me.cboZona.Enabled = True
            End If

        End Sub
        Private Sub chkAllVendedor_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAllVendedor.CheckedChanged

            If Me.chkAllVendedor.Checked Then
                Me.cboVendedor.Enabled = False
            Else
                Me.cboVendedor.Enabled = True
            End If

        End Sub

        Private Sub chkAllTipoC_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAllTipoC.CheckedChanged

            If Me.chkAllTipoC.Checked Then
                Me.cboCustomerType.Enabled = False
            Else
                Me.cboCustomerType.Enabled = True
            End If

        End Sub

        Private Sub CheckBox1_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ChkAllCities.CheckedChanged
            If Me.ChkAllCities.Checked = True Then
                Me.CmbCities.Enabled = False
                strCityIataCode = ""
                Call ListBranches()

            Else
                Me.CmbCities.Enabled = True
            End If
        End Sub

        Private Sub CmbCities_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles CmbCities.SelectedIndexChanged
            If Not Me.CmbCities.SelectedValue Is Nothing Then
                strCityIataCode = Me.CmbCities.SelectedValue
                Call ListBranches()
            End If
        End Sub

        Private Sub txtThirdParty1_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtThirdParty1.TextChanged

        End Sub
        ' [aarguelles 02/01/2009]
        ' Manejo del evento de chequeo del checkbox de tiqueteadores
        Private Sub chkAllTiqueteador_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAllTiqueteador.CheckedChanged
            If Me.chkAllTiqueteador.Checked Then
                Me.cboTiqueteador.Enabled = False
            Else
                Me.cboTiqueteador.Enabled = True
            End If
        End Sub

        Private Sub chkAllForPago_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAllForPago.CheckedChanged

            If Me.chkAllForPago.Checked = True Then
                Me.cboForPago.Enabled = False
            Else
                Me.cboForPago.Enabled = True
            End If

        End Sub

        Private Sub txtThirdParty2_TextChanged(sender As Object, e As EventArgs) Handles txtThirdParty2.TextChanged

        End Sub
    End Class

End Namespace
