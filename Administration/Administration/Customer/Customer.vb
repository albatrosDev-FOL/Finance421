Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports BackOffice
Imports ThirdParties
Imports AmadeusApi
Imports System.Configuration
Imports DianApiClient.Models
Imports DianApiClient.Services

Namespace Administration
    Public Class frmCustomer
        'Inherits IntegraMenuUserC.IntegraForm
        Inherits IntegraMenuUserC.ucIntegraBase


#Region " Windows Form Designer generated code "
        Private intCustomerTypeID As Integer
        Private stablishment As StablismentCommercial
        Private tributary_info As TributaryInfo
        Private camera_info As CameraInfo
        Private thirdpartyid As Integer
        Friend WithEvents btnObligaciones As Button
        Private mdsCustomerData As DataSet
        Friend WithEvents cmdSubCliente As Button
        Private editCustomer As Customer.clsCustomer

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
        Friend WithEvents grbBasics As System.Windows.Forms.GroupBox

        Friend WithEvents grbCredit As System.Windows.Forms.GroupBox
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents cboListEconomicActivities As System.Windows.Forms.ComboBox
        Friend WithEvents txtCreditQuota As System.Windows.Forms.TextBox
        Friend WithEvents Label7 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label4 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label3 As IntegraMenuUserC.uscLabel
        Friend WithEvents grdListCustomer As System.Windows.Forms.DataGrid
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn4 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents tabCustomer As System.Windows.Forms.TabControl
        Friend WithEvents tabListCustomer As System.Windows.Forms.TabPage
        Friend WithEvents tabDetailCustomer As System.Windows.Forms.TabPage
        Friend WithEvents DataGridTextBoxColumn5 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents cmdAllTravelAgencyBranches As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdDeleteTravelAgencyBranch As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdDeleteAllTravelAgencyBranches As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdAddTravelAgencyBranch As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents lstCustomerTravelAgencyBranches As System.Windows.Forms.ListBox
        Friend WithEvents lstTravelAgencyBranches As System.Windows.Forms.ListBox
        Friend WithEvents ThirdPartyBasicData1 As BackOffice.Backoffice.UserControlThirdPartyBasicDataCustomer
        Friend WithEvents chkOrderonwatch As System.Windows.Forms.CheckBox
        Friend WithEvents chkEmployeeID As System.Windows.Forms.CheckBox
        Friend WithEvents chkReasonCode As System.Windows.Forms.CheckBox
        Friend WithEvents chkHCenterCost As System.Windows.Forms.CheckBox
        Friend WithEvents txtThirdVigency As System.Windows.Forms.TextBox
        Friend WithEvents txtSecondVigency As System.Windows.Forms.TextBox
        Friend WithEvents txtFirstVigency As System.Windows.Forms.TextBox
        Friend WithEvents lblThirdVigency As IntegraMenuUserC.uscLabel
        Friend WithEvents lblSecondVigency As IntegraMenuUserC.uscLabel
        Friend WithEvents lblFirstVigency As IntegraMenuUserC.uscLabel
        Friend WithEvents Label9 As IntegraMenuUserC.uscLabel
        Friend WithEvents cmdSearchAgent As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdSearchSalesMan As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtAgent As System.Windows.Forms.TextBox
        Friend WithEvents txtSalesMan As System.Windows.Forms.TextBox
        Friend WithEvents lblAgent As IntegraMenuUserC.uscLabel
        Friend WithEvents lblSalesMan As IntegraMenuUserC.uscLabel
        Friend WithEvents Label1 As IntegraMenuUserC.uscLabel
        Friend WithEvents grdCompanies As System.Windows.Forms.GroupBox
        Friend WithEvents cboCustomerType As System.Windows.Forms.ComboBox
        Friend WithEvents Label2 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtNit As System.Windows.Forms.TextBox
        Friend WithEvents Label5 As IntegraMenuUserC.uscLabel
        Friend WithEvents TxtExpirationDays As System.Windows.Forms.TextBox
        Friend WithEvents cboListZones As System.Windows.Forms.ComboBox
        Friend WithEvents Label6 As IntegraMenuUserC.uscLabel
        Friend WithEvents chkEnabled As System.Windows.Forms.CheckBox
        Friend WithEvents chkTransactionFee As System.Windows.Forms.CheckBox
        Friend WithEvents Label8 As IntegraMenuUserC.uscLabel
        Friend WithEvents chkAddressOfCostCenter As System.Windows.Forms.CheckBox
        Friend WithEvents VerCreditCup As System.Windows.Forms.CheckBox
        Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
        Friend WithEvents dtpDate As IntegraMenuUserC.uscLabel
        Friend WithEvents dtpDatecustomer As System.Windows.Forms.DateTimePicker
        Friend WithEvents btnCC As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents btnRazonViaje As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents btnCredito As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cboConditionOfSale As System.Windows.Forms.ComboBox
        Friend WithEvents cboTipDocument As System.Windows.Forms.ComboBox
        Friend WithEvents Label11 As IntegraMenuUserC.uscLabel
        Friend WithEvents cboCustomerGroup As System.Windows.Forms.ComboBox
        Friend WithEvents btnIdEmpleados As IntegraMenuUserC.uscIntegraBoton

        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.components = New System.ComponentModel.Container()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmCustomer))
            Me.tabCustomer = New System.Windows.Forms.TabControl()
            Me.tabListCustomer = New System.Windows.Forms.TabPage()
            Me.grdListCustomer = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn5 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.tabDetailCustomer = New System.Windows.Forms.TabPage()
            Me.grbBasics = New System.Windows.Forms.GroupBox()
            Me.cmdSubCliente = New System.Windows.Forms.Button()
            Me.ThirdPartyBasicData1 = New BackOffice.Backoffice.UserControlThirdPartyBasicDataCustomer()
            Me.grdCompanies = New System.Windows.Forms.GroupBox()
            Me.VerCreditCup = New System.Windows.Forms.CheckBox()
            Me.txtNit = New System.Windows.Forms.TextBox()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.chkOrderonwatch = New System.Windows.Forms.CheckBox()
            Me.chkEmployeeID = New System.Windows.Forms.CheckBox()
            Me.chkReasonCode = New System.Windows.Forms.CheckBox()
            Me.chkHCenterCost = New System.Windows.Forms.CheckBox()
            Me.txtThirdVigency = New System.Windows.Forms.TextBox()
            Me.txtSecondVigency = New System.Windows.Forms.TextBox()
            Me.txtFirstVigency = New System.Windows.Forms.TextBox()
            Me.lblThirdVigency = New IntegraMenuUserC.uscLabel()
            Me.lblSecondVigency = New IntegraMenuUserC.uscLabel()
            Me.lblFirstVigency = New IntegraMenuUserC.uscLabel()
            Me.Label9 = New IntegraMenuUserC.uscLabel()
            Me.btnObligaciones = New System.Windows.Forms.Button()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.cmdAllTravelAgencyBranches = New IntegraMenuUserC.uscIntegraBoton()
            Me.cmdDeleteTravelAgencyBranch = New IntegraMenuUserC.uscIntegraBoton()
            Me.cmdDeleteAllTravelAgencyBranches = New IntegraMenuUserC.uscIntegraBoton()
            Me.cmdAddTravelAgencyBranch = New IntegraMenuUserC.uscIntegraBoton()
            Me.lstCustomerTravelAgencyBranches = New System.Windows.Forms.ListBox()
            Me.lstTravelAgencyBranches = New System.Windows.Forms.ListBox()
            Me.btnIdEmpleados = New IntegraMenuUserC.uscIntegraBoton()
            Me.grbCredit = New System.Windows.Forms.GroupBox()
            Me.cboTipDocument = New System.Windows.Forms.ComboBox()
            Me.Label11 = New IntegraMenuUserC.uscLabel()
            Me.cboConditionOfSale = New System.Windows.Forms.ComboBox()
            Me.dtpDatecustomer = New System.Windows.Forms.DateTimePicker()
            Me.dtpDate = New IntegraMenuUserC.uscLabel()
            Me.chkAddressOfCostCenter = New System.Windows.Forms.CheckBox()
            Me.cboCustomerGroup = New System.Windows.Forms.ComboBox()
            Me.Label8 = New IntegraMenuUserC.uscLabel()
            Me.chkTransactionFee = New System.Windows.Forms.CheckBox()
            Me.chkEnabled = New System.Windows.Forms.CheckBox()
            Me.cboListZones = New System.Windows.Forms.ComboBox()
            Me.Label6 = New IntegraMenuUserC.uscLabel()
            Me.TxtExpirationDays = New System.Windows.Forms.TextBox()
            Me.Label5 = New IntegraMenuUserC.uscLabel()
            Me.cboCustomerType = New System.Windows.Forms.ComboBox()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.cmdSearchAgent = New IntegraMenuUserC.uscIntegraBoton()
            Me.cmdSearchSalesMan = New IntegraMenuUserC.uscIntegraBoton()
            Me.txtAgent = New System.Windows.Forms.TextBox()
            Me.txtSalesMan = New System.Windows.Forms.TextBox()
            Me.lblAgent = New IntegraMenuUserC.uscLabel()
            Me.lblSalesMan = New IntegraMenuUserC.uscLabel()
            Me.cboListEconomicActivities = New System.Windows.Forms.ComboBox()
            Me.txtCreditQuota = New System.Windows.Forms.TextBox()
            Me.Label7 = New IntegraMenuUserC.uscLabel()
            Me.Label4 = New IntegraMenuUserC.uscLabel()
            Me.Label3 = New IntegraMenuUserC.uscLabel()
            Me.btnCredito = New IntegraMenuUserC.uscIntegraBoton()
            Me.btnRazonViaje = New IntegraMenuUserC.uscIntegraBoton()
            Me.btnCC = New IntegraMenuUserC.uscIntegraBoton()
            Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
            Me.tabCustomer.SuspendLayout()
            Me.tabListCustomer.SuspendLayout()
            CType(Me.grdListCustomer, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.tabDetailCustomer.SuspendLayout()
            Me.grbBasics.SuspendLayout()
            Me.grdCompanies.SuspendLayout()
            Me.GroupBox1.SuspendLayout()
            Me.grbCredit.SuspendLayout()
            Me.SuspendLayout()
            '
            'imageList1
            '
            Me.imageList1.ImageStream = CType(resources.GetObject("imageList1.ImageStream"), System.Windows.Forms.ImageListStreamer)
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
            'tabCustomer
            '
            Me.tabCustomer.Controls.Add(Me.tabListCustomer)
            Me.tabCustomer.Controls.Add(Me.tabDetailCustomer)
            Me.tabCustomer.Dock = System.Windows.Forms.DockStyle.Fill
            Me.tabCustomer.Location = New System.Drawing.Point(0, 59)
            Me.tabCustomer.Multiline = True
            Me.tabCustomer.Name = "tabCustomer"
            Me.tabCustomer.SelectedIndex = 0
            Me.tabCustomer.Size = New System.Drawing.Size(1229, 768)
            Me.tabCustomer.TabIndex = 0
            '
            'tabListCustomer
            '
            Me.tabListCustomer.Controls.Add(Me.grdListCustomer)
            Me.tabListCustomer.Location = New System.Drawing.Point(4, 22)
            Me.tabListCustomer.Name = "tabListCustomer"
            Me.tabListCustomer.Size = New System.Drawing.Size(1221, 742)
            Me.tabListCustomer.TabIndex = 0
            Me.tabListCustomer.Text = "Lista"
            '
            'grdListCustomer
            '
            Me.grdListCustomer.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.grdListCustomer.DataMember = ""
            Me.grdListCustomer.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdListCustomer.Location = New System.Drawing.Point(3, 3)
            Me.grdListCustomer.Name = "grdListCustomer"
            Me.grdListCustomer.ReadOnly = True
            Me.grdListCustomer.Size = New System.Drawing.Size(1125, 738)
            Me.grdListCustomer.TabIndex = 0
            Me.grdListCustomer.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
            '
            'DataGridTableStyle1
            '
            Me.DataGridTableStyle1.DataGrid = Me.grdListCustomer
            Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3, Me.DataGridTextBoxColumn4, Me.DataGridTextBoxColumn5})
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
            'DataGridTextBoxColumn2
            '
            Me.DataGridTextBoxColumn2.Format = ""
            Me.DataGridTextBoxColumn2.FormatInfo = Nothing
            Me.DataGridTextBoxColumn2.HeaderText = "ThirdPartiID"
            Me.DataGridTextBoxColumn2.Width = 0
            '
            'DataGridTextBoxColumn3
            '
            Me.DataGridTextBoxColumn3.Format = ""
            Me.DataGridTextBoxColumn3.FormatInfo = Nothing
            Me.DataGridTextBoxColumn3.HeaderText = "Nombre"
            Me.DataGridTextBoxColumn3.Width = 150
            '
            'DataGridTextBoxColumn4
            '
            Me.DataGridTextBoxColumn4.Format = ""
            Me.DataGridTextBoxColumn4.FormatInfo = Nothing
            Me.DataGridTextBoxColumn4.HeaderText = "Apellido"
            Me.DataGridTextBoxColumn4.Width = 150
            '
            'DataGridTextBoxColumn5
            '
            Me.DataGridTextBoxColumn5.Format = ""
            Me.DataGridTextBoxColumn5.FormatInfo = Nothing
            Me.DataGridTextBoxColumn5.HeaderText = "Documento"
            Me.DataGridTextBoxColumn5.Width = 150
            '
            'tabDetailCustomer
            '
            Me.tabDetailCustomer.AutoScroll = True
            Me.tabDetailCustomer.Controls.Add(Me.grbBasics)
            Me.tabDetailCustomer.Location = New System.Drawing.Point(4, 22)
            Me.tabDetailCustomer.Name = "tabDetailCustomer"
            Me.tabDetailCustomer.Size = New System.Drawing.Size(1221, 742)
            Me.tabDetailCustomer.TabIndex = 1
            Me.tabDetailCustomer.Text = "Detalles"
            '
            'grbBasics
            '
            Me.grbBasics.Controls.Add(Me.cmdSubCliente)
            Me.grbBasics.Controls.Add(Me.ThirdPartyBasicData1)
            Me.grbBasics.Controls.Add(Me.grdCompanies)
            Me.grbBasics.Controls.Add(Me.btnObligaciones)
            Me.grbBasics.Controls.Add(Me.GroupBox1)
            Me.grbBasics.Controls.Add(Me.btnIdEmpleados)
            Me.grbBasics.Controls.Add(Me.grbCredit)
            Me.grbBasics.Controls.Add(Me.btnCredito)
            Me.grbBasics.Controls.Add(Me.btnRazonViaje)
            Me.grbBasics.Controls.Add(Me.btnCC)
            Me.grbBasics.Location = New System.Drawing.Point(2, 2)
            Me.grbBasics.Name = "grbBasics"
            Me.grbBasics.Padding = New System.Windows.Forms.Padding(2)
            Me.grbBasics.Size = New System.Drawing.Size(1058, 731)
            Me.grbBasics.TabIndex = 0
            Me.grbBasics.TabStop = False
            Me.grbBasics.Text = "Básicas"
            '
            'cmdSubCliente
            '
            Me.cmdSubCliente.Enabled = False
            Me.cmdSubCliente.Location = New System.Drawing.Point(450, 582)
            Me.cmdSubCliente.Name = "cmdSubCliente"
            Me.cmdSubCliente.Size = New System.Drawing.Size(84, 43)
            Me.cmdSubCliente.TabIndex = 6
            Me.cmdSubCliente.Text = "SubClientes"
            Me.cmdSubCliente.UseVisualStyleBackColor = True
            '
            'ThirdPartyBasicData1
            '
            Me.ThirdPartyBasicData1.AutoScroll = True
            Me.ThirdPartyBasicData1.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.ThirdPartyBasicData1.IsCustomer1 = False
            Me.ThirdPartyBasicData1.IsSupplier1 = False
            Me.ThirdPartyBasicData1.Location = New System.Drawing.Point(5, 18)
            Me.ThirdPartyBasicData1.Name = "ThirdPartyBasicData1"
            Me.ThirdPartyBasicData1.Size = New System.Drawing.Size(502, 530)
            Me.ThirdPartyBasicData1.SupplierHidden1 = False
            Me.ThirdPartyBasicData1.TabIndex = 2
            '
            'grdCompanies
            '
            Me.grdCompanies.Controls.Add(Me.VerCreditCup)
            Me.grdCompanies.Controls.Add(Me.txtNit)
            Me.grdCompanies.Controls.Add(Me.Label2)
            Me.grdCompanies.Controls.Add(Me.chkOrderonwatch)
            Me.grdCompanies.Controls.Add(Me.chkEmployeeID)
            Me.grdCompanies.Controls.Add(Me.chkReasonCode)
            Me.grdCompanies.Controls.Add(Me.chkHCenterCost)
            Me.grdCompanies.Controls.Add(Me.txtThirdVigency)
            Me.grdCompanies.Controls.Add(Me.txtSecondVigency)
            Me.grdCompanies.Controls.Add(Me.txtFirstVigency)
            Me.grdCompanies.Controls.Add(Me.lblThirdVigency)
            Me.grdCompanies.Controls.Add(Me.lblSecondVigency)
            Me.grdCompanies.Controls.Add(Me.lblFirstVigency)
            Me.grdCompanies.Controls.Add(Me.Label9)
            Me.grdCompanies.Enabled = False
            Me.grdCompanies.Location = New System.Drawing.Point(519, 427)
            Me.grdCompanies.Name = "grdCompanies"
            Me.grdCompanies.Padding = New System.Windows.Forms.Padding(2)
            Me.grdCompanies.Size = New System.Drawing.Size(511, 121)
            Me.grdCompanies.TabIndex = 2
            Me.grdCompanies.TabStop = False
            Me.grdCompanies.Text = "Corporaciones"
            '
            'VerCreditCup
            '
            Me.VerCreditCup.Location = New System.Drawing.Point(14, 38)
            Me.VerCreditCup.Name = "VerCreditCup"
            Me.VerCreditCup.Size = New System.Drawing.Size(147, 15)
            Me.VerCreditCup.TabIndex = 79
            Me.VerCreditCup.Text = "Verificar cupo de crédito"
            '
            'txtNit
            '
            Me.txtNit.Location = New System.Drawing.Point(462, 14)
            Me.txtNit.Name = "txtNit"
            Me.txtNit.Size = New System.Drawing.Size(24, 20)
            Me.txtNit.TabIndex = 7
            Me.txtNit.Text = "0"
            Me.txtNit.Visible = False
            '
            'Label2
            '
            Me.Label2.AutoSize = True
            Me.Label2.Location = New System.Drawing.Point(430, 17)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(20, 13)
            Me.Label2.TabIndex = 78
            Me.Label2.Text = "Nit"
            Me.Label2.Visible = False
            '
            'chkOrderonwatch
            '
            Me.chkOrderonwatch.Location = New System.Drawing.Point(290, 38)
            Me.chkOrderonwatch.Name = "chkOrderonwatch"
            Me.chkOrderonwatch.Size = New System.Drawing.Size(165, 15)
            Me.chkOrderonwatch.TabIndex = 11
            Me.chkOrderonwatch.Text = "Solicita Orden de Servicio"
            Me.chkOrderonwatch.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
            '
            'chkEmployeeID
            '
            Me.chkEmployeeID.Location = New System.Drawing.Point(290, 17)
            Me.chkEmployeeID.Name = "chkEmployeeID"
            Me.chkEmployeeID.Size = New System.Drawing.Size(122, 15)
            Me.chkEmployeeID.TabIndex = 9
            Me.chkEmployeeID.Text = "ID de Empleados"
            Me.chkEmployeeID.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
            '
            'chkReasonCode
            '
            Me.chkReasonCode.Location = New System.Drawing.Point(140, 17)
            Me.chkReasonCode.Name = "chkReasonCode"
            Me.chkReasonCode.Size = New System.Drawing.Size(128, 15)
            Me.chkReasonCode.TabIndex = 10
            Me.chkReasonCode.Text = "Razones de Viaje"
            Me.chkReasonCode.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
            '
            'chkHCenterCost
            '
            Me.chkHCenterCost.Location = New System.Drawing.Point(14, 17)
            Me.chkHCenterCost.Name = "chkHCenterCost"
            Me.chkHCenterCost.Size = New System.Drawing.Size(120, 15)
            Me.chkHCenterCost.TabIndex = 8
            Me.chkHCenterCost.Text = "Centro de Costo"
            Me.chkHCenterCost.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
            '
            'txtThirdVigency
            '
            Me.txtThirdVigency.Enabled = False
            Me.txtThirdVigency.Location = New System.Drawing.Point(352, 82)
            Me.txtThirdVigency.MaxLength = 2
            Me.txtThirdVigency.Name = "txtThirdVigency"
            Me.txtThirdVigency.Size = New System.Drawing.Size(24, 20)
            Me.txtThirdVigency.TabIndex = 14
            '
            'txtSecondVigency
            '
            Me.txtSecondVigency.Enabled = False
            Me.txtSecondVigency.Location = New System.Drawing.Point(219, 82)
            Me.txtSecondVigency.MaxLength = 2
            Me.txtSecondVigency.Name = "txtSecondVigency"
            Me.txtSecondVigency.Size = New System.Drawing.Size(24, 20)
            Me.txtSecondVigency.TabIndex = 13
            '
            'txtFirstVigency
            '
            Me.txtFirstVigency.Enabled = False
            Me.txtFirstVigency.Location = New System.Drawing.Point(79, 82)
            Me.txtFirstVigency.MaxLength = 2
            Me.txtFirstVigency.Name = "txtFirstVigency"
            Me.txtFirstVigency.Size = New System.Drawing.Size(24, 20)
            Me.txtFirstVigency.TabIndex = 12
            '
            'lblThirdVigency
            '
            Me.lblThirdVigency.AutoSize = True
            Me.lblThirdVigency.Location = New System.Drawing.Point(277, 85)
            Me.lblThirdVigency.Name = "lblThirdVigency"
            Me.lblThirdVigency.Size = New System.Drawing.Size(69, 13)
            Me.lblThirdVigency.TabIndex = 77
            Me.lblThirdVigency.Text = "Tercer plazo:"
            '
            'lblSecondVigency
            '
            Me.lblSecondVigency.AutoSize = True
            Me.lblSecondVigency.Location = New System.Drawing.Point(132, 85)
            Me.lblSecondVigency.Name = "lblSecondVigency"
            Me.lblSecondVigency.Size = New System.Drawing.Size(81, 13)
            Me.lblSecondVigency.TabIndex = 76
            Me.lblSecondVigency.Text = "Segundo plazo:"
            '
            'lblFirstVigency
            '
            Me.lblFirstVigency.AutoSize = True
            Me.lblFirstVigency.Location = New System.Drawing.Point(11, 85)
            Me.lblFirstVigency.Name = "lblFirstVigency"
            Me.lblFirstVigency.Size = New System.Drawing.Size(67, 13)
            Me.lblFirstVigency.TabIndex = 75
            Me.lblFirstVigency.Text = "Primer plazo:"
            '
            'Label9
            '
            Me.Label9.AutoSize = True
            Me.Label9.Location = New System.Drawing.Point(11, 64)
            Me.Label9.Name = "Label9"
            Me.Label9.Size = New System.Drawing.Size(133, 13)
            Me.Label9.TabIndex = 74
            Me.Label9.Text = "Días de Reserva Por Viaje"
            '
            'btnObligaciones
            '
            Me.btnObligaciones.Font = New System.Drawing.Font("Microsoft Sans Serif", 6.9!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.btnObligaciones.Location = New System.Drawing.Point(334, 582)
            Me.btnObligaciones.Margin = New System.Windows.Forms.Padding(2)
            Me.btnObligaciones.Name = "btnObligaciones"
            Me.btnObligaciones.Size = New System.Drawing.Size(111, 43)
            Me.btnObligaciones.TabIndex = 5
            Me.btnObligaciones.Text = "Obligaciones y Responsabilidades"
            Me.btnObligaciones.UseVisualStyleBackColor = True
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.cmdAllTravelAgencyBranches)
            Me.GroupBox1.Controls.Add(Me.cmdDeleteTravelAgencyBranch)
            Me.GroupBox1.Controls.Add(Me.cmdDeleteAllTravelAgencyBranches)
            Me.GroupBox1.Controls.Add(Me.cmdAddTravelAgencyBranch)
            Me.GroupBox1.Controls.Add(Me.lstCustomerTravelAgencyBranches)
            Me.GroupBox1.Controls.Add(Me.lstTravelAgencyBranches)
            Me.GroupBox1.Location = New System.Drawing.Point(13, 627)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Padding = New System.Windows.Forms.Padding(2)
            Me.GroupBox1.Size = New System.Drawing.Size(977, 94)
            Me.GroupBox1.TabIndex = 3
            Me.GroupBox1.TabStop = False
            Me.GroupBox1.Text = "Sucursales"
            '
            'cmdAllTravelAgencyBranches
            '
            Me.cmdAllTravelAgencyBranches.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.cmdAllTravelAgencyBranches.Location = New System.Drawing.Point(439, 52)
            Me.cmdAllTravelAgencyBranches.Name = "cmdAllTravelAgencyBranches"
            Me.cmdAllTravelAgencyBranches.Size = New System.Drawing.Size(32, 22)
            Me.cmdAllTravelAgencyBranches.TabIndex = 16
            Me.cmdAllTravelAgencyBranches.Text = ">>"
            Me.cmdAllTravelAgencyBranches.UseVisualStyleBackColor = False
            '
            'cmdDeleteTravelAgencyBranch
            '
            Me.cmdDeleteTravelAgencyBranch.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.cmdDeleteTravelAgencyBranch.Location = New System.Drawing.Point(477, 26)
            Me.cmdDeleteTravelAgencyBranch.Name = "cmdDeleteTravelAgencyBranch"
            Me.cmdDeleteTravelAgencyBranch.Size = New System.Drawing.Size(32, 22)
            Me.cmdDeleteTravelAgencyBranch.TabIndex = 17
            Me.cmdDeleteTravelAgencyBranch.Text = "<"
            Me.cmdDeleteTravelAgencyBranch.UseVisualStyleBackColor = False
            '
            'cmdDeleteAllTravelAgencyBranches
            '
            Me.cmdDeleteAllTravelAgencyBranches.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.cmdDeleteAllTravelAgencyBranches.Location = New System.Drawing.Point(477, 52)
            Me.cmdDeleteAllTravelAgencyBranches.Name = "cmdDeleteAllTravelAgencyBranches"
            Me.cmdDeleteAllTravelAgencyBranches.Size = New System.Drawing.Size(32, 22)
            Me.cmdDeleteAllTravelAgencyBranches.TabIndex = 18
            Me.cmdDeleteAllTravelAgencyBranches.Text = "<<"
            Me.cmdDeleteAllTravelAgencyBranches.UseVisualStyleBackColor = False
            '
            'cmdAddTravelAgencyBranch
            '
            Me.cmdAddTravelAgencyBranch.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.cmdAddTravelAgencyBranch.Location = New System.Drawing.Point(439, 26)
            Me.cmdAddTravelAgencyBranch.Name = "cmdAddTravelAgencyBranch"
            Me.cmdAddTravelAgencyBranch.Size = New System.Drawing.Size(32, 22)
            Me.cmdAddTravelAgencyBranch.TabIndex = 15
            Me.cmdAddTravelAgencyBranch.Text = ">"
            Me.cmdAddTravelAgencyBranch.UseVisualStyleBackColor = False
            '
            'lstCustomerTravelAgencyBranches
            '
            Me.lstCustomerTravelAgencyBranches.Location = New System.Drawing.Point(512, 14)
            Me.lstCustomerTravelAgencyBranches.Name = "lstCustomerTravelAgencyBranches"
            Me.lstCustomerTravelAgencyBranches.ScrollAlwaysVisible = True
            Me.lstCustomerTravelAgencyBranches.Size = New System.Drawing.Size(400, 69)
            Me.lstCustomerTravelAgencyBranches.TabIndex = 79
            '
            'lstTravelAgencyBranches
            '
            Me.lstTravelAgencyBranches.Location = New System.Drawing.Point(8, 14)
            Me.lstTravelAgencyBranches.Name = "lstTravelAgencyBranches"
            Me.lstTravelAgencyBranches.ScrollAlwaysVisible = True
            Me.lstTravelAgencyBranches.Size = New System.Drawing.Size(424, 69)
            Me.lstTravelAgencyBranches.TabIndex = 78
            '
            'btnIdEmpleados
            '
            Me.btnIdEmpleados.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.btnIdEmpleados.Enabled = False
            Me.btnIdEmpleados.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.btnIdEmpleados.Location = New System.Drawing.Point(256, 582)
            Me.btnIdEmpleados.Name = "btnIdEmpleados"
            Me.btnIdEmpleados.Size = New System.Drawing.Size(71, 43)
            Me.btnIdEmpleados.TabIndex = 4
            Me.btnIdEmpleados.Text = "Id Empleados"
            Me.btnIdEmpleados.UseVisualStyleBackColor = False
            '
            'grbCredit
            '
            Me.grbCredit.Controls.Add(Me.cboTipDocument)
            Me.grbCredit.Controls.Add(Me.Label11)
            Me.grbCredit.Controls.Add(Me.cboConditionOfSale)
            Me.grbCredit.Controls.Add(Me.dtpDatecustomer)
            Me.grbCredit.Controls.Add(Me.dtpDate)
            Me.grbCredit.Controls.Add(Me.chkAddressOfCostCenter)
            Me.grbCredit.Controls.Add(Me.cboCustomerGroup)
            Me.grbCredit.Controls.Add(Me.Label8)
            Me.grbCredit.Controls.Add(Me.chkTransactionFee)
            Me.grbCredit.Controls.Add(Me.chkEnabled)
            Me.grbCredit.Controls.Add(Me.cboListZones)
            Me.grbCredit.Controls.Add(Me.Label6)
            Me.grbCredit.Controls.Add(Me.TxtExpirationDays)
            Me.grbCredit.Controls.Add(Me.Label5)
            Me.grbCredit.Controls.Add(Me.cboCustomerType)
            Me.grbCredit.Controls.Add(Me.Label1)
            Me.grbCredit.Controls.Add(Me.cmdSearchAgent)
            Me.grbCredit.Controls.Add(Me.cmdSearchSalesMan)
            Me.grbCredit.Controls.Add(Me.txtAgent)
            Me.grbCredit.Controls.Add(Me.txtSalesMan)
            Me.grbCredit.Controls.Add(Me.lblAgent)
            Me.grbCredit.Controls.Add(Me.lblSalesMan)
            Me.grbCredit.Controls.Add(Me.cboListEconomicActivities)
            Me.grbCredit.Controls.Add(Me.txtCreditQuota)
            Me.grbCredit.Controls.Add(Me.Label7)
            Me.grbCredit.Controls.Add(Me.Label4)
            Me.grbCredit.Controls.Add(Me.Label3)
            Me.grbCredit.Location = New System.Drawing.Point(516, 18)
            Me.grbCredit.Name = "grbCredit"
            Me.grbCredit.Padding = New System.Windows.Forms.Padding(2)
            Me.grbCredit.Size = New System.Drawing.Size(513, 381)
            Me.grbCredit.TabIndex = 1
            Me.grbCredit.TabStop = False
            Me.grbCredit.Text = "Información Adicional"
            '
            'cboTipDocument
            '
            Me.cboTipDocument.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboTipDocument.Items.AddRange(New Object() {"Expediente", "Remisión", "----------", "Factura"})
            Me.cboTipDocument.Location = New System.Drawing.Point(280, 192)
            Me.cboTipDocument.Name = "cboTipDocument"
            Me.cboTipDocument.Size = New System.Drawing.Size(216, 21)
            Me.cboTipDocument.TabIndex = 23
            '
            'Label11
            '
            Me.Label11.AutoSize = True
            Me.Label11.Location = New System.Drawing.Point(25, 195)
            Me.Label11.Name = "Label11"
            Me.Label11.Size = New System.Drawing.Size(136, 13)
            Me.Label11.TabIndex = 102
            Me.Label11.Text = "Tipo Documento a Generar"
            '
            'cboConditionOfSale
            '
            Me.cboConditionOfSale.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboConditionOfSale.FormattingEnabled = True
            Me.cboConditionOfSale.Items.AddRange(New Object() {"Contado", "Credito"})
            Me.cboConditionOfSale.Location = New System.Drawing.Point(280, 111)
            Me.cboConditionOfSale.Name = "cboConditionOfSale"
            Me.cboConditionOfSale.Size = New System.Drawing.Size(216, 21)
            Me.cboConditionOfSale.TabIndex = 20
            '
            'dtpDatecustomer
            '
            Me.dtpDatecustomer.CustomFormat = "dd/MM/yyyy"
            Me.dtpDatecustomer.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpDatecustomer.Location = New System.Drawing.Point(279, 33)
            Me.dtpDatecustomer.Name = "dtpDatecustomer"
            Me.dtpDatecustomer.Size = New System.Drawing.Size(88, 20)
            Me.dtpDatecustomer.TabIndex = 17
            '
            'dtpDate
            '
            Me.dtpDate.AutoSize = True
            Me.dtpDate.Location = New System.Drawing.Point(25, 39)
            Me.dtpDate.Name = "dtpDate"
            Me.dtpDate.Size = New System.Drawing.Size(85, 13)
            Me.dtpDate.TabIndex = 99
            Me.dtpDate.Text = "Fecha Creación:"
            '
            'chkAddressOfCostCenter
            '
            Me.chkAddressOfCostCenter.Location = New System.Drawing.Point(28, 323)
            Me.chkAddressOfCostCenter.Name = "chkAddressOfCostCenter"
            Me.chkAddressOfCostCenter.Size = New System.Drawing.Size(226, 22)
            Me.chkAddressOfCostCenter.TabIndex = 98
            Me.chkAddressOfCostCenter.Text = "Maneja dirección de Centros de Costos"
            '
            'cboCustomerGroup
            '
            Me.cboCustomerGroup.Location = New System.Drawing.Point(279, 138)
            Me.cboCustomerGroup.Name = "cboCustomerGroup"
            Me.cboCustomerGroup.Size = New System.Drawing.Size(216, 21)
            Me.cboCustomerGroup.TabIndex = 21
            '
            'Label8
            '
            Me.Label8.AutoSize = True
            Me.Label8.Location = New System.Drawing.Point(25, 141)
            Me.Label8.Name = "Label8"
            Me.Label8.Size = New System.Drawing.Size(92, 13)
            Me.Label8.TabIndex = 97
            Me.Label8.Text = "Grupo Económico"
            '
            'chkTransactionFee
            '
            Me.chkTransactionFee.Location = New System.Drawing.Point(280, 323)
            Me.chkTransactionFee.Name = "chkTransactionFee"
            Me.chkTransactionFee.Size = New System.Drawing.Size(123, 22)
            Me.chkTransactionFee.TabIndex = 95
            Me.chkTransactionFee.Text = "Transaction Fee"
            Me.chkTransactionFee.Visible = False
            '
            'chkEnabled
            '
            Me.chkEnabled.Location = New System.Drawing.Point(280, 323)
            Me.chkEnabled.Name = "chkEnabled"
            Me.chkEnabled.Size = New System.Drawing.Size(72, 22)
            Me.chkEnabled.TabIndex = 94
            Me.chkEnabled.Text = "Activo"
            '
            'cboListZones
            '
            Me.cboListZones.Items.AddRange(New Object() {"Personal", "Corporativo"})
            Me.cboListZones.Location = New System.Drawing.Point(280, 296)
            Me.cboListZones.Name = "cboListZones"
            Me.cboListZones.Size = New System.Drawing.Size(216, 21)
            Me.cboListZones.TabIndex = 27
            '
            'Label6
            '
            Me.Label6.AutoSize = True
            Me.Label6.Location = New System.Drawing.Point(25, 304)
            Me.Label6.Name = "Label6"
            Me.Label6.Size = New System.Drawing.Size(32, 13)
            Me.Label6.TabIndex = 93
            Me.Label6.Text = "Zona"
            '
            'TxtExpirationDays
            '
            Me.TxtExpirationDays.Location = New System.Drawing.Point(279, 271)
            Me.TxtExpirationDays.MaxLength = 3
            Me.TxtExpirationDays.Name = "TxtExpirationDays"
            Me.TxtExpirationDays.Size = New System.Drawing.Size(131, 20)
            Me.TxtExpirationDays.TabIndex = 26
            '
            'Label5
            '
            Me.Label5.AutoSize = True
            Me.Label5.Location = New System.Drawing.Point(25, 274)
            Me.Label5.Name = "Label5"
            Me.Label5.Size = New System.Drawing.Size(177, 13)
            Me.Label5.TabIndex = 90
            Me.Label5.Text = "Días de Vencimiento de la Factura :"
            '
            'cboCustomerType
            '
            Me.cboCustomerType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboCustomerType.Location = New System.Drawing.Point(280, 165)
            Me.cboCustomerType.Name = "cboCustomerType"
            Me.cboCustomerType.Size = New System.Drawing.Size(216, 21)
            Me.cboCustomerType.TabIndex = 22
            '
            'Label1
            '
            Me.Label1.AutoSize = True
            Me.Label1.Location = New System.Drawing.Point(25, 168)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(78, 13)
            Me.Label1.TabIndex = 89
            Me.Label1.Text = "Tipo de Cliente"
            '
            'cmdSearchAgent
            '
            Me.cmdSearchAgent.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.cmdSearchAgent.Location = New System.Drawing.Point(472, 245)
            Me.cmdSearchAgent.Name = "cmdSearchAgent"
            Me.cmdSearchAgent.Size = New System.Drawing.Size(24, 21)
            Me.cmdSearchAgent.TabIndex = 25
            Me.cmdSearchAgent.Text = "..."
            Me.ToolTip1.SetToolTip(Me.cmdSearchAgent, "Busca Tiqueteadores")
            Me.cmdSearchAgent.UseVisualStyleBackColor = False
            '
            'cmdSearchSalesMan
            '
            Me.cmdSearchSalesMan.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.cmdSearchSalesMan.Location = New System.Drawing.Point(470, 218)
            Me.cmdSearchSalesMan.Name = "cmdSearchSalesMan"
            Me.cmdSearchSalesMan.Size = New System.Drawing.Size(26, 21)
            Me.cmdSearchSalesMan.TabIndex = 24
            Me.cmdSearchSalesMan.Text = "..."
            Me.ToolTip1.SetToolTip(Me.cmdSearchSalesMan, "Busca Vendedores")
            Me.cmdSearchSalesMan.UseVisualStyleBackColor = False
            '
            'txtAgent
            '
            Me.txtAgent.Enabled = False
            Me.txtAgent.Location = New System.Drawing.Point(279, 245)
            Me.txtAgent.Name = "txtAgent"
            Me.txtAgent.Size = New System.Drawing.Size(184, 20)
            Me.txtAgent.TabIndex = 87
            '
            'txtSalesMan
            '
            Me.txtSalesMan.Enabled = False
            Me.txtSalesMan.Location = New System.Drawing.Point(279, 219)
            Me.txtSalesMan.Name = "txtSalesMan"
            Me.txtSalesMan.Size = New System.Drawing.Size(184, 20)
            Me.txtSalesMan.TabIndex = 86
            '
            'lblAgent
            '
            Me.lblAgent.AutoSize = True
            Me.lblAgent.Location = New System.Drawing.Point(25, 249)
            Me.lblAgent.Name = "lblAgent"
            Me.lblAgent.Size = New System.Drawing.Size(64, 13)
            Me.lblAgent.TabIndex = 85
            Me.lblAgent.Text = "Tiqueteador"
            '
            'lblSalesMan
            '
            Me.lblSalesMan.AutoSize = True
            Me.lblSalesMan.Location = New System.Drawing.Point(25, 222)
            Me.lblSalesMan.Name = "lblSalesMan"
            Me.lblSalesMan.Size = New System.Drawing.Size(53, 13)
            Me.lblSalesMan.TabIndex = 84
            Me.lblSalesMan.Text = "Vendedor"
            '
            'cboListEconomicActivities
            '
            Me.cboListEconomicActivities.Location = New System.Drawing.Point(279, 58)
            Me.cboListEconomicActivities.Name = "cboListEconomicActivities"
            Me.cboListEconomicActivities.Size = New System.Drawing.Size(216, 21)
            Me.cboListEconomicActivities.TabIndex = 18
            '
            'txtCreditQuota
            '
            Me.txtCreditQuota.Location = New System.Drawing.Point(280, 85)
            Me.txtCreditQuota.Name = "txtCreditQuota"
            Me.txtCreditQuota.Size = New System.Drawing.Size(216, 20)
            Me.txtCreditQuota.TabIndex = 19
            '
            'Label7
            '
            Me.Label7.AutoSize = True
            Me.Label7.Location = New System.Drawing.Point(25, 114)
            Me.Label7.Name = "Label7"
            Me.Label7.Size = New System.Drawing.Size(100, 13)
            Me.Label7.TabIndex = 52
            Me.Label7.Text = "Condición de Venta"
            '
            'Label4
            '
            Me.Label4.AutoSize = True
            Me.Label4.Location = New System.Drawing.Point(25, 61)
            Me.Label4.Name = "Label4"
            Me.Label4.Size = New System.Drawing.Size(62, 13)
            Me.Label4.TabIndex = 51
            Me.Label4.Text = "Ocupación:"
            '
            'Label3
            '
            Me.Label3.AutoSize = True
            Me.Label3.Location = New System.Drawing.Point(25, 85)
            Me.Label3.Name = "Label3"
            Me.Label3.Size = New System.Drawing.Size(85, 13)
            Me.Label3.TabIndex = 50
            Me.Label3.Text = "Cupo de crédito:"
            '
            'btnCredito
            '
            Me.btnCredito.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.btnCredito.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.btnCredito.Location = New System.Drawing.Point(178, 582)
            Me.btnCredito.Name = "btnCredito"
            Me.btnCredito.Size = New System.Drawing.Size(71, 43)
            Me.btnCredito.TabIndex = 3
            Me.btnCredito.Text = "Tarjetas de Crédito"
            Me.btnCredito.UseVisualStyleBackColor = False
            '
            'btnRazonViaje
            '
            Me.btnRazonViaje.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.btnRazonViaje.Enabled = False
            Me.btnRazonViaje.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.btnRazonViaje.Location = New System.Drawing.Point(99, 582)
            Me.btnRazonViaje.Name = "btnRazonViaje"
            Me.btnRazonViaje.Size = New System.Drawing.Size(71, 43)
            Me.btnRazonViaje.TabIndex = 2
            Me.btnRazonViaje.Text = "Razones de Viaje"
            Me.btnRazonViaje.UseVisualStyleBackColor = False
            '
            'btnCC
            '
            Me.btnCC.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.btnCC.Enabled = False
            Me.btnCC.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.btnCC.Location = New System.Drawing.Point(21, 582)
            Me.btnCC.Name = "btnCC"
            Me.btnCC.Size = New System.Drawing.Size(71, 43)
            Me.btnCC.TabIndex = 1
            Me.btnCC.Text = "Centros de Costo"
            Me.btnCC.UseVisualStyleBackColor = False
            '
            'frmCustomer
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.tabCustomer)
            Me.Name = "frmCustomer"
            Me.Size = New System.Drawing.Size(1229, 827)
            Me.Controls.SetChildIndex(Me.tabCustomer, 0)
            Me.tabCustomer.ResumeLayout(False)
            Me.tabListCustomer.ResumeLayout(False)
            CType(Me.grdListCustomer, System.ComponentModel.ISupportInitialize).EndInit()
            Me.tabDetailCustomer.ResumeLayout(False)
            Me.grbBasics.ResumeLayout(False)
            Me.grdCompanies.ResumeLayout(False)
            Me.grdCompanies.PerformLayout()
            Me.GroupBox1.ResumeLayout(False)
            Me.grbCredit.ResumeLayout(False)
            Me.grbCredit.PerformLayout()
            Me.ResumeLayout(False)

        End Sub
#End Region

#Region "Variable"
        Private mintCustomerID As Integer
        Private mintSalesManID As Integer
        Private mintAgentID As Integer
        Private mintRowCount As Integer
        Private mintThirdPartyID As Integer
        Private mdsTravelAgencyBranches As DataSet
        Private blnEdit As Boolean
        Private suser As String
        Private Edita As Boolean = True

        Const EditarCliente = 261
        Const CambiaFechaCreacionCliente = 294
        Public Event Desechar(ByVal TagID As Integer)
        Private ZipCode As String
        Private mCurrentAddress As String
        Private mCurrentCity As String
        Private Estado As Integer
        Private EditC As Integer = 0

#End Region

#Region "Properties"

        Public Property User() As String
            Get
                Return suser
            End Get
            Set(ByVal Value As String)
                suser = Value
            End Set
        End Property

#End Region


        Private Sub frmCustomer_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            ThirdPartyBasicData1.IsCustomer1 = True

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

            Me.tabDetailCustomer.Enabled = False
            ThirdPartyBasicData1.LabelLastName.Visible = True
            ThirdPartyBasicData1.txtCodigoSubCliente.Visible = False
            ThirdPartyBasicData1.lblSubCliente.Visible = False
            Dim oItem As Object

            For Each oItem In gcolPermission

                If oItem.code = EditarCliente Then    'edicion cliente
                    blnEdit = True
                End If

                If oItem.code = 766 Then    'CONSULTA Cliente

                    '//////////////////////// SUBCLIENTE
                    'Edita = False

                End If

            Next

            Call gTlbSaveToolBarState(Me.Name)

            'Modificacion 19052005 Call mLoadListCustomer()
            cboTipDocument.SelectedIndex = 0
        End Sub

        Private Sub mLoadListCustomer()
            Dim objListCustomer As Customer.clsCustomer
            Dim objDataSet As DataSet

            objListCustomer = New Customer.clsCustomer

            objListCustomer.UdlFileName = gstrBackOfficeUDLName
            objListCustomer.ThirdParty.LastName = "%"
            objListCustomer.ThirdParty.FirstName = "%"
            objListCustomer.ThirdParty.DocumentNumber = "%"
            objListCustomer.ThirdParty.TravelAgencyBranchID = gintTravelAgencyBranchID
            objDataSet = objListCustomer.List()

            mintRowCount = objDataSet.Tables(0).Rows.Count - 1

            Me.grdListCustomer.DataSource = objDataSet.Tables(0)
            Me.grdListCustomer.TableStyles(0).MappingName = objDataSet.Tables(0).TableName
            Me.grdListCustomer.TableStyles(0).GridColumnStyles(0).MappingName = "ID"
            Me.grdListCustomer.TableStyles(0).GridColumnStyles(1).MappingName = "ThirdPartyId"
            Me.grdListCustomer.TableStyles(0).GridColumnStyles(2).MappingName = "FirstName"
            Me.grdListCustomer.TableStyles(0).GridColumnStyles(3).MappingName = "LastName"
            Me.grdListCustomer.TableStyles(0).GridColumnStyles(4).MappingName = "DocumentNumber"


            objDataSet = Nothing
            objListCustomer = Nothing
        End Sub 'Carga lista de Clientes

        Private Sub mLoadBasciTable()

            Dim objCountries As Countries.clsCountries
            Dim objDataSet As DataSet
            Dim objCities As Cities.clsCities
            'Dim objDataSet2 As DataSet

            Try
                objCountries = New Countries.clsCountries
                objCountries.UdlFileName = gstrBackOfficeUDLName
                objDataSet = objCountries.ListByID

                Dim dtDataTable As DataTable
                Dim dcDataColumn As DataColumn
                Dim drRow As DataRow
                Dim intIndex As Integer

                dtDataTable = New DataTable("Countries")
                dcDataColumn = New DataColumn("ID", System.Type.GetType("System.Int32"))
                dcDataColumn.ReadOnly = False
                dtDataTable.Columns.Add(dcDataColumn)
                dcDataColumn = New DataColumn("Name", System.Type.GetType("System.String"))
                dcDataColumn.ReadOnly = False
                dtDataTable.Columns.Add(dcDataColumn)
                dcDataColumn = Nothing

                If objDataSet.Tables(0).Rows.Count > 1 Then
                    drRow = dtDataTable.NewRow
                    drRow("ID") = 0
                    drRow("Name") = "Seleccione..."
                    dtDataTable.Rows.Add(drRow)
                End If

                For intIndex = 0 To objDataSet.Tables(0).Rows.Count - 1
                    drRow = dtDataTable.NewRow
                    drRow("ID") = objDataSet.Tables(0).Rows(intIndex).Item("ID")
                    drRow("Name") = objDataSet.Tables(0).Rows(intIndex).Item("Name")
                    dtDataTable.Rows.Add(drRow)
                Next

                RemoveHandler Me.ThirdPartyBasicData1.lstCountry.SelectedIndexChanged, AddressOf Me.ThirdPartyBasicData1.lstCountry_SelectedIndexChanged
                Me.ThirdPartyBasicData1.lstCountry.DataSource = dtDataTable
                Me.ThirdPartyBasicData1.lstCountry.DisplayMember = "Name"
                Me.ThirdPartyBasicData1.lstCountry.ValueMember = "ID"
                AddHandler Me.ThirdPartyBasicData1.lstCountry.SelectedIndexChanged, AddressOf Me.ThirdPartyBasicData1.lstCountry_SelectedIndexChanged

                objCities = New Cities.clsCities
                objCities.UdlFileName = gstrBackOfficeUDLName
                objCities.CountryIataCode = ""
                objDataSet = objCities.List

                RemoveHandler Me.ThirdPartyBasicData1.lstCity.SelectedIndexChanged, AddressOf Me.ThirdPartyBasicData1.lstCity_SelectedIndexChanged
                Me.ThirdPartyBasicData1.lstCity.DataSource = objDataSet.Tables(0)
                Me.ThirdPartyBasicData1.lstCity.DisplayMember = "Name"
                Me.ThirdPartyBasicData1.lstCity.ValueMember = "IATACode"
                Me.ThirdPartyBasicData1.lstCity.SelectedIndex = -1
                AddHandler Me.ThirdPartyBasicData1.lstCity.SelectedIndexChanged, AddressOf Me.ThirdPartyBasicData1.lstCity_SelectedIndexChanged

                RemoveHandler Me.ThirdPartyBasicData1.lstDocumentType.SelectedIndexChanged, AddressOf Me.ThirdPartyBasicData1.lstDocumentType_SelectedIndexChanged
                Call gLoadComboBoxWithBasicTables("IdentificationDocuments", Me.ThirdPartyBasicData1.lstDocumentType)
                AddHandler Me.ThirdPartyBasicData1.lstDocumentType.SelectedIndexChanged, AddressOf Me.ThirdPartyBasicData1.lstDocumentType_SelectedIndexChanged
                Call gLoadComboBoxWithBasicTables("FE_ElectronicBilling", Me.ThirdPartyBasicData1.ComboBoxElectronicBill)
                Call gLoadComboBoxWithBasicTables("TaxPayerType", Me.ThirdPartyBasicData1.lstTaxPayerType)
                Call gLoadComboBoxWithBasicTables("EconomicActivities", Me.cboListEconomicActivities)
                Call gLoadComboBoxWithBasicTables("Zones", Me.cboListZones) 'SR 14032005

            Catch ex As Exception
                Dim exe As New IntegraExceptions.clsException
                exe.SaveException(ex.Message.ToString, ex.StackTrace.ToString, System.Reflection.MethodInfo.GetCurrentMethod.Name, "", ex.Source.ToString)
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objDataSet = Nothing
                objCountries = Nothing
                objCities = Nothing
            End Try
        End Sub

        Private Sub mLoadCityByCountry()

            Dim objCities As Cities.clsCities
            Dim objDataSet2 As DataSet

            Try
                objCities = New Cities.clsCities
                objCities.UdlFileName = gstrBackOfficeUDLName
                objCities.CountryID = Me.ThirdPartyBasicData1.lstCountry.SelectedValue
                objDataSet2 = objCities.ListByCountry

                RemoveHandler Me.ThirdPartyBasicData1.lstCity.SelectedIndexChanged, AddressOf Me.ThirdPartyBasicData1.lstCity_SelectedIndexChanged
                Me.ThirdPartyBasicData1.lstCity.DataSource = objDataSet2.Tables(0)
                Me.ThirdPartyBasicData1.lstCity.DisplayMember = "Name"
                Me.ThirdPartyBasicData1.lstCity.ValueMember = "IATACode"
                Me.ThirdPartyBasicData1.lstCity.SelectedIndex = -1
                AddHandler Me.ThirdPartyBasicData1.lstCity.SelectedIndexChanged, AddressOf Me.ThirdPartyBasicData1.lstCity_SelectedIndexChanged
            Catch ex As Exception
                Dim exe As New IntegraExceptions.clsException
                exe.SaveException(ex.Message.ToString, ex.StackTrace.ToString, System.Reflection.MethodInfo.GetCurrentMethod.Name, "", ex.Source.ToString)
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objCities = Nothing
                objDataSet2 = Nothing
            End Try

        End Sub


        Private Sub HabilitaBotonSub()      '//////////////////////// SUBCLIENTE

            mintThirdPartyID = Me.grdListCustomer.Item(Me.grdListCustomer.CurrentCell.RowNumber, 1)

            Dim obj As New Customer.SubCustomer, siHab As Boolean

            Try
                obj.UdlFileName = gstrBackOfficeUDLName
                If obj.IsSub(mintThirdPartyID, True) = False Then
                    cmdSubCliente.Enabled = True
                Else
                    cmdSubCliente.Enabled = False
                End If

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                obj = Nothing
            End Try


        End Sub

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                    Call gFirstitem(Me.grdListCustomer)
                    Call EditItem()
                Case 1 'Anterior
                    Call gPrevItem(Me.grdListCustomer)
                    Call EditItem()
                Case 2 'Siguiente
                    Call gNextItem(Me.grdListCustomer, mintRowCount)
                    Call EditItem()
                Case 3 'Ultimo
                    Call gLastItem(Me.grdListCustomer, mintRowCount)
                    Call EditItem()
                Case 4 'Buscar
                    Call Search()
                Case 5 'Nuevo
                    If Edita Then
                        blnEdit = True
                        Call NewItem()
                    Else
                        MessageBox.Show("No tiene suficientes permisos para realizar esta operación", "Finance", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    End If
                Case 6 'Editar

                    If Edita Then
                        If Me.grdListCustomer.CurrentRowIndex = -1 Then
                            MessageBox.Show("No existe un cliente seleccionado para ser editado", Me.Text)
                            Exit Sub
                        End If

                        Call EditItem()

                        HabilitaBotonSub()      '//////////////////////// SUBCLIENTE

                        Call gTlbDeActivateNavigation()

                        Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                        Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                        Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                        Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
                        Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                        Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)

                        Call gTlbSaveToolBarState(Me.Name)

                        Me.tabDetailCustomer.Enabled = True

                        Me.tabCustomer.SelectedTab = Me.tabDetailCustomer
                    Else
                        MessageBox.Show("No tiene suficientes permisos para realizar esta operación", "Finance", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    End If

                    'If blnEdit = True Then

                    'Else
                    'MessageBox.Show("No tiene suficientes permisos para realizar esta operación", "Finance", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    'End If
                Case 7 'Grabar

                    If Edita Then
                        If blnEdit = True Then
                            Call SaveItem()
                        Else
                            MessageBox.Show("No tiene suficientes permisos para realizar esta operación", "Finance", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        End If
                    Else
                        MessageBox.Show("No tiene suficientes permisos para realizar esta operación", "Finance", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    End If

                Case 8 'DesHacer
                    If Edita Then
                        Call gTlbActivateNavigation()

                        Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                        Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                        Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                        Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                        Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                        Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)

                        Call gTlbSaveToolBarState(Me.Name)

                        stablishment = Nothing
                        tributary_info = Nothing
                        camera_info = Nothing
                        Me.tabDetailCustomer.Enabled = False
                        RemoveHandler Me.tabCustomer.SelectedIndexChanged, AddressOf Me.tabCustomer_SelectedIndexChanged
                        Me.tabCustomer.SelectedTab = Me.tabListCustomer
                        AddHandler Me.tabCustomer.SelectedIndexChanged, AddressOf Me.tabCustomer_SelectedIndexChanged
                    Else
                        MessageBox.Show("No tiene suficientes permisos para realizar esta operación", "Finance", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    End If

                Case 9 'Borrar
                    If Edita Then
                        Call DeleteItem()
                    Else
                        MessageBox.Show("No tiene suficientes permisos para realizar esta operación", "Finance", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    End If


                Case 10 'Salir
                    stablishment = Nothing
                    tributary_info = Nothing
                    camera_info = Nothing
                    RaiseEvent Desechar(Me.tagID)

                    Me.Dispose()
            End Select
        End Sub

        Public Sub NewItem()
            Me.tabDetailCustomer.Enabled = True
            Me.tabCustomer.SelectedTab = Me.tabDetailCustomer
            EditC = 0
            Call mLoadBasciTable()

            Call mListTravelAgencyBranches()
            RemoveHandler Me.cboCustomerType.SelectedIndexChanged, AddressOf Me.cboCustomerType_SelectedIndexChanged
            'Adicion para llenar el combo de tipo de Clientes
            Call gLoadComboBoxWithBasicTables("CustomerType", cboCustomerType)

            cboCustomerType.SelectedIndex = -1
            AddHandler Me.cboCustomerType.SelectedIndexChanged, AddressOf Me.cboCustomerType_SelectedIndexChanged
            'Adicion para llenar el combo de Grupos de Clientes
            Call gLoadComboBoxWithBasicTables("CustomerGroup", cboCustomerGroup)

            mintCustomerID = 0
            mintThirdPartyID = 0

            Me.ThirdPartyBasicData1.txtFirstName.Text = ""
            Me.ThirdPartyBasicData1.txtLastName.Text = ""
            Me.ThirdPartyBasicData1.txtMobile.Text = ""
            Me.ThirdPartyBasicData1.txtPhone.Text = ""
            Me.ThirdPartyBasicData1.txtPOBox.Text = ""
            Me.ThirdPartyBasicData1.txtFax.Text = ""
            Me.ThirdPartyBasicData1.txtEmail.Text = ""
            Me.ThirdPartyBasicData1.txtDocumentNumber.Text = ""
            Me.ThirdPartyBasicData1.txtDocumentNumber.Enabled = True
            Me.ThirdPartyBasicData1.txtAddress.Text = ""
            Me.ThirdPartyBasicData1.lstCountry.SelectedValue = 0
            'Me.ThirdPartyBasicData1.lstCity.SelectedValue = 0
            'Me.ThirdPartyBasicData1.lstCity.SelectedIndex = 0
            RemoveHandler Me.ThirdPartyBasicData1.lstDocumentType.SelectedIndexChanged, AddressOf Me.ThirdPartyBasicData1.lstDocumentType_SelectedIndexChanged
            Me.ThirdPartyBasicData1.lstDocumentType.SelectedIndex = 0
            AddHandler Me.ThirdPartyBasicData1.lstDocumentType.SelectedIndexChanged, AddressOf Me.ThirdPartyBasicData1.lstDocumentType_SelectedIndexChanged
            Me.ThirdPartyBasicData1.lstDocumentType.Enabled = True
            Me.ThirdPartyBasicData1.lstTaxPayerType.SelectedIndex = 0
            Me.ThirdPartyBasicData1.txtCodeDANE.Text = ""
            Me.ThirdPartyBasicData1.TextBoxEmailAlt.Text = ""
            Me.ThirdPartyBasicData1.TextBoxDV.Text = ""
            stablishment = Nothing
            tributary_info = Nothing
            camera_info = Nothing
            mdsCustomerData = Nothing
            Me.ThirdPartyBasicData1.txtActividad.Text = ""
            RemoveHandler Me.ThirdPartyBasicData1.lsNaturaleza.SelectedIndexChanged, AddressOf Me.ThirdPartyBasicData1.lsNaturaleza_SelectedIndexChanged
            Me.ThirdPartyBasicData1.lsNaturaleza.SelectedIndex = 0
            AddHandler Me.ThirdPartyBasicData1.lsNaturaleza.SelectedIndexChanged, AddressOf Me.ThirdPartyBasicData1.lsNaturaleza_SelectedIndexChanged
            'Me.cboListEconomicActivities.SelectedIndex = 1

            Me.txtCreditQuota.Text = 0
            Me.txtFirstVigency.Text = ""
            Me.txtSecondVigency.Text = ""
            Me.txtThirdVigency.Text = ""
            Me.txtCreditQuota.Text = 0
            'Me.txtConditionOfSale.Text = ""
            Me.cboConditionOfSale.SelectedIndex = 0
            Me.TxtExpirationDays.Text = 0
            Me.chkHCenterCost.Checked = False
            Me.chkEmployeeID.Checked = False
            Me.chkReasonCode.Checked = False
            Me.chkOrderonwatch.Checked = False
            Me.lstCustomerTravelAgencyBranches.Items.Clear()
            ' Me.cboCustomerType.SelectedIndex = 0
            Me.dtpDatecustomer.Enabled = True
            Me.dtpDatecustomer.Value = Now
            Me.chkEnabled.Checked = True 'SR 14032005
            Me.chkTransactionFee.Checked = False ' SR 26102005
            Me.chkAddressOfCostCenter.Checked = False ' Adición 24022006
            Me.txtAgent.Text = ""
            Me.txtSalesMan.Text = ""

            'No se pueden usar los botones por que no esta creado el cliente
            Me.btnCC.Enabled = False
            Me.btnCredito.Enabled = False
            Me.btnIdEmpleados.Enabled = False
            Me.btnRazonViaje.Enabled = False

            Call gTlbDeActivateNavigation()

            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)

            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)

            Call gTlbSaveToolBarState(Me.Name)
        End Sub

        Private Sub cleanComponent()

        End Sub

        Private Sub EditItem()
            Dim objCustomer As Customer.clsCustomer
            Dim intIndex As Integer
            Dim intIndex1 As Integer

            EditC = 1
            mintCustomerID = Me.grdListCustomer.Item(Me.grdListCustomer.CurrentCell.RowNumber, 0)
            mintThirdPartyID = Me.grdListCustomer.Item(Me.grdListCustomer.CurrentCell.RowNumber, 1)

            Try
                Call mLoadBasciTable()

                Call mListTravelAgencyBranches()

                'Adicion para llenar el combo de tipo de Clientes
                RemoveHandler Me.cboCustomerType.SelectedIndexChanged, AddressOf Me.cboCustomerType_SelectedIndexChanged
                Call gLoadComboBoxWithBasicTables("CustomerType", cboCustomerType)
                AddHandler Me.cboCustomerType.SelectedIndexChanged, AddressOf Me.cboCustomerType_SelectedIndexChanged

                'Adicion para llenar el combo de Grupos de Clientes
                Call gLoadComboBoxWithBasicTables("CustomerGroup", cboCustomerGroup)

                objCustomer = New Customer.clsCustomer
                objCustomer.UdlFileName = gstrBackOfficeUDLName
                objCustomer.ID = mintCustomerID
                objCustomer.ThirdParty.DocumentNumber = Me.grdListCustomer.Item(Me.grdListCustomer.CurrentCell.RowNumber, 4)
                objCustomer.ThirdParty.TravelAgencyBranchID = gintTravelAgencyBranchID

                objCustomer.Load()
                editCustomer = objCustomer

                mdsCustomerData = objCustomer.CustomerData

                mCurrentAddress = objCustomer.ThirdParty.Address
                mCurrentCity = objCustomer.ThirdParty.CityIataCode

                Me.cboTipDocument.SelectedIndex = objCustomer.DocumentToGenerate

                Me.ThirdPartyBasicData1.txtFirstName.Text = objCustomer.ThirdParty.FirstName
                Me.ThirdPartyBasicData1.txtLastName.Text = objCustomer.ThirdParty.LastName
                Me.ThirdPartyBasicData1.txtMobile.Text = objCustomer.ThirdParty.MobilePhoneNumber
                Me.ThirdPartyBasicData1.txtPhone.Text = objCustomer.ThirdParty.PhoneNumber
                Me.ThirdPartyBasicData1.txtPOBox.Text = objCustomer.ThirdParty.POBox
                Me.ThirdPartyBasicData1.txtFax.Text = objCustomer.ThirdParty.FaxNumber
                Me.ThirdPartyBasicData1.txtEmail.Text = objCustomer.ThirdParty.Email
                Me.ThirdPartyBasicData1.txtDocumentNumber.Text = objCustomer.ThirdParty.DocumentNumber
                Me.ThirdPartyBasicData1.txtDocumentNumber.Enabled = False
                Me.ThirdPartyBasicData1.txtAddress.Text = objCustomer.ThirdParty.Address
                Me.ThirdPartyBasicData1.ComboBoxTypeReg.SelectedValue = objCustomer.TypeRegId
                Me.ThirdPartyBasicData1.txtActividad.Text = objCustomer.sActividad
                Me.ThirdPartyBasicData1.txtActividad.Tag = objCustomer.Actividad
                RemoveHandler Me.ThirdPartyBasicData1.lsNaturaleza.SelectedIndexChanged, AddressOf Me.ThirdPartyBasicData1.lsNaturaleza_SelectedIndexChanged
                Me.ThirdPartyBasicData1.lsNaturaleza.SelectedItem = objCustomer.Naturaleza
                AddHandler Me.ThirdPartyBasicData1.lsNaturaleza.SelectedIndexChanged, AddressOf Me.ThirdPartyBasicData1.lsNaturaleza_SelectedIndexChanged
                'facturacion electronica
                Me.ThirdPartyBasicData1.TextBoxEmailAlt.Text = objCustomer.ThirdParty.MstrEmailAlternative1
                Me.ThirdPartyBasicData1.ComboBoxElectronicBill.SelectedValue = IIf(objCustomer.ThirdParty.MstrElectronicBill1 = 0, 1, objCustomer.ThirdParty.MstrElectronicBill1)
                ' Me.ThirdPartyBasicData1.lsNaturaleza.SelectedValue = objCustomer.Naturaleza
                Me.ThirdPartyBasicData1.TextBoxContact.Text = objCustomer.ContactName

                RemoveHandler Me.ThirdPartyBasicData1.lstCountry.SelectedIndexChanged, AddressOf Me.ThirdPartyBasicData1.lstCountry_SelectedIndexChanged
                Me.ThirdPartyBasicData1.lstCountry.SelectedValue = objCustomer.ThirdParty.CountryID
                AddHandler Me.ThirdPartyBasicData1.lstCountry.SelectedIndexChanged, AddressOf Me.ThirdPartyBasicData1.lstCountry_SelectedIndexChanged

                Call mLoadCityByCountry()

                RemoveHandler Me.ThirdPartyBasicData1.lstCity.SelectedIndexChanged, AddressOf Me.ThirdPartyBasicData1.lstCity_SelectedIndexChanged
                Me.ThirdPartyBasicData1.lstCity.SelectedValue = objCustomer.ThirdParty.CityIataCode
                AddHandler Me.ThirdPartyBasicData1.lstCity.SelectedIndexChanged, AddressOf Me.ThirdPartyBasicData1.lstCity_SelectedIndexChanged

                RemoveHandler Me.ThirdPartyBasicData1.lstDocumentType.SelectedIndexChanged, AddressOf Me.ThirdPartyBasicData1.lstDocumentType_SelectedIndexChanged
                Me.ThirdPartyBasicData1.lstDocumentType.SelectedValue = objCustomer.ThirdParty.DocumentTypeID
                Me.ThirdPartyBasicData1.lstDocumentType.Enabled = False
                AddHandler Me.ThirdPartyBasicData1.lstDocumentType.SelectedIndexChanged, AddressOf Me.ThirdPartyBasicData1.lstDocumentType_SelectedIndexChanged
                Me.ThirdPartyBasicData1.TextBoxDV.Text = IIf(objCustomer.ThirdParty.MstrDigitVerification1.Equals(-1) Or (objCustomer.ThirdParty.DocumentTypeID <> 4), "", objCustomer.ThirdParty.MstrDigitVerification1)
                Me.ThirdPartyBasicData1.lstTaxPayerType.SelectedValue = objCustomer.ThirdParty.TaxPayerTypeID
                Me.ThirdPartyBasicData1.txtCodeDANE.Text = objCustomer.ThirdParty.CodeDANE

                Me.cboListEconomicActivities.SelectedValue = objCustomer.EconomicActivitiID
                Me.txtFirstVigency.Text = objCustomer.FirstVigency
                Me.txtSecondVigency.Text = objCustomer.SecondVigency
                Me.txtThirdVigency.Text = objCustomer.ThirdVigency
                Me.txtCreditQuota.Text = Format(CDec(objCustomer.CreditQuota), "###,###,###,###.00")
                'Me.txtConditionOfSale.Text = objCustomer.ConditionOfSale
                Me.cboConditionOfSale.SelectedItem = objCustomer.ConditionOfSale
                mintSalesManID = objCustomer.SalesManID
                mintAgentID = objCustomer.AgentID
                Me.txtSalesMan.Text = objCustomer.SalesManName
                Me.txtAgent.Text = objCustomer.AgentName
                Me.chkHCenterCost.Checked = objCustomer.HCostCenter
                If Me.chkHCenterCost.Checked = True Then
                    Me.btnCC.Enabled = True
                End If

                Me.btnCredito.Enabled = True

                Me.chkEmployeeID.Checked = objCustomer.HEmployees
                If Me.chkEmployeeID.Checked = True Then
                    Me.btnIdEmpleados.Enabled = True
                End If

                Me.VerCreditCup.Checked = objCustomer.ValidateCReditCup

                Me.chkReasonCode.Checked = objCustomer.HReasonCode
                If Me.chkReasonCode.Checked = True Then
                    Me.btnRazonViaje.Enabled = True
                End If
                Me.chkOrderonwatch.Checked = objCustomer.HOrderonwatch
                Me.cboCustomerType.SelectedValue = objCustomer.CustomerTypeID
                Me.txtNit.Text = objCustomer.NIT
                Me.TxtExpirationDays.Text = objCustomer.ExpirationDays

                Me.btnCredito.Enabled = True
                'Adición SR 14032005
                Me.cboListZones.SelectedValue = objCustomer.ZoneID
                Me.chkEnabled.Checked = objCustomer.Enabled
                'SR 14032005

                'Adición 24022006
                Me.cboCustomerGroup.SelectedValue = objCustomer.CustomerGroupID
                Me.chkAddressOfCostCenter.Checked = objCustomer.AddressOfCostCenter
                Me.chkTransactionFee.Checked = objCustomer.TransactionFee
                'Fin Adición 24022006



                If intCustomerTypeID = 3 And txtCreditQuota.Text = 0 Then
                    Me.btnCredito.Enabled = False
                Else
                    Me.btnCredito.Enabled = True
                End If

                If IsDBNull(objCustomer.FechaCreacion) Then
                    Me.dtpDatecustomer.Value = Now
                Else
                    Me.dtpDatecustomer.Value = objCustomer.FechaCreacion
                End If

                Dim oItem As Object

                For Each oItem In gcolPermission

                    If oItem.code = CambiaFechaCreacionCliente Then
                        Me.dtpDatecustomer.Enabled = True
                    Else
                        Me.dtpDatecustomer.Enabled = False
                    End If
                Next

                Me.lstCustomerTravelAgencyBranches.Items.Clear()

                If objCustomer.TravelAgencyBranches.Tables.Count > 0 Then
                    For intIndex = 0 To objCustomer.TravelAgencyBranches.Tables(0).Rows.Count - 1
                        Me.lstCustomerTravelAgencyBranches.Items.Add(CType(objCustomer.TravelAgencyBranches.Tables(0).Rows(intIndex).Item("TravelAgencyBranchId"), String) & Space(3) & objCustomer.TravelAgencyBranches.Tables(0).Rows(intIndex).Item("Name"))
                    Next

                    'Adición 01032006
                    For intIndex = 0 To Me.lstCustomerTravelAgencyBranches.Items.Count - 1
                        For intIndex1 = 0 To Me.lstTravelAgencyBranches.Items.Count - 1
                            If Me.lstTravelAgencyBranches.Items.Item(intIndex1) = Me.lstCustomerTravelAgencyBranches.Items.Item(intIndex) Then
                                Me.lstTravelAgencyBranches.Items.RemoveAt(intIndex1)

                                Exit For
                            End If
                        Next
                    Next
                End If


            Catch ex As Exception
                Dim exe As New IntegraExceptions.clsException
                exe.SaveException(ex.Message.ToString, ex.StackTrace.ToString, System.Reflection.MethodInfo.GetCurrentMethod.Name, "", ex.Source.ToString)
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objCustomer = Nothing
            End Try
        End Sub

        Private Sub SaveItem()


            Dim objCustomer As Customer.clsCustomer
            Dim intindex As Integer
            Dim objrow As DataRow
            If MsgBox("¡Esta seguro de crear el cliente, por favor revise los datos ingresados?", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
                Call CreateDataset()

                objCustomer = New Customer.clsCustomer

                For intindex = 0 To Me.lstCustomerTravelAgencyBranches.Items.Count - 1
                    objrow = mdsTravelAgencyBranches.Tables("TravelAgencyBranches").NewRow
                    objrow("CustomerID") = mintThirdPartyID
                    objrow("TravelAgencyBranchID") = CType(Mid(Me.lstCustomerTravelAgencyBranches.Items.Item(intindex), 1, InStr(Me.lstCustomerTravelAgencyBranches.Items.Item(intindex), "   ", CompareMethod.Text)), Integer)
                    mdsTravelAgencyBranches.Tables("TravelAgencyBranches").Rows.Add(objrow)
                Next

                Try
                    If mdsTravelAgencyBranches.Tables(0).Rows.Count > 0 Then 'SR Valida que se asigne el cliente a por lo menos 1 sucursal. 24022006
                        If mValidate() = True Then
                            If (ConfigurationManager.AppSettings.AllKeys.Contains("alkosto")) Then
                                If ConfigurationManager.AppSettings("alkosto").ToString().Equals("1") Then
                                    ValidateZipCode()
                                Else
                                    Dim ZipCodeMun As String = ""
                                    Dim BasicT As New BasicTables.clsBasicTable()
                                    BasicT.UdlFileName = "BackOffice.udl"
                                    Dim dsdatos As New DataSet()
                                    dsdatos = BasicT.GetDaneCode(Me.ThirdPartyBasicData1.lstCity.Text.ToString())
                                    If (Not IsNothing(dsdatos)) Then
                                        If (dsdatos.Tables.Count > 0) Then

                                            If (dsdatos.Tables(0).Rows.Count > 0) Then
                                                ZipCode = dsdatos.Tables(0).Rows(0)("ZipCode").ToString()
                                            End If
                                        End If
                                    End If
                                End If
                            End If

                            With objCustomer
                                .UdlFileName = gstrBackOfficeUDLName
                                .ID = mintCustomerID
                                If mintCustomerID > 0 Then
                                    .ThirdPartyID = Me.grdListCustomer.Item(Me.grdListCustomer.CurrentCell.RowNumber, 1)
                                    thirdpartyid = Me.grdListCustomer.Item(Me.grdListCustomer.CurrentCell.RowNumber, 1)
                                Else
                                    .ThirdPartyID = mintThirdPartyID
                                    thirdpartyid = mintThirdPartyID
                                End If
                                '.ConditionOfSale = Me.txtConditionOfSale.Text
                                .ConditionOfSale = Me.cboConditionOfSale.SelectedItem

                                .DocumentToGenerate = cboTipDocument.SelectedIndex

                                If Me.cboConditionOfSale.SelectedValue > 0 Then
                                    .CreditQuota = CDec(Me.txtCreditQuota.Text)
                                Else
                                    .CreditQuota = Me.txtCreditQuota.Text
                                End If


                                '' Se adiciona la fecha de creacion del cliente. Ing. Elkin Ramirez
                                .EconomicActivitiID = Me.cboListEconomicActivities.SelectedValue
                                .ContactName = ThirdPartyBasicData1.TextBoxContact.Text
                                .SalesManID = mintSalesManID
                                .AgentID = mintAgentID
                                If (ConfigurationManager.AppSettings.AllKeys.Contains("alkosto")) Then
                                    If ConfigurationManager.AppSettings("alkosto").ToString().Equals("1") Then
                                        .TypeRegId = ThirdPartyBasicData1.ComboBoxTypeReg.SelectedValue
                                    Else
                                        .TypeRegId = 48
                                    End If
                                Else
                                    .TypeRegId = 48
                                End If

                                If Me.chkHCenterCost.Checked = True Then
                                    .HCostCenter = 1
                                Else
                                    .HCostCenter = 0
                                End If

                                If Me.chkReasonCode.Checked = True Then
                                    .HReasonCode = 1
                                    .FirstVigency = CInt(Me.txtFirstVigency.Text)
                                    .SecondVigency = CInt(Me.txtSecondVigency.Text)
                                    .ThirdVigency = CInt(Me.txtThirdVigency.Text)
                                Else
                                    .HReasonCode = 0
                                    .FirstVigency = 0
                                    .SecondVigency = 0
                                    .ThirdVigency = 0
                                End If

                                'Agregar la posibilidad de validar el cupo de credito del cliente

                                If Me.VerCreditCup.Checked = True Then
                                    .ValidateCReditCup = 1
                                Else
                                    .ValidateCReditCup = 0
                                End If

                                If Me.chkEmployeeID.Checked = True Then
                                    .HEmployees = 1
                                Else
                                    .HEmployees = 0
                                End If

                                If Me.chkOrderonwatch.Checked = True Then
                                    .HOrderonwatch = 1
                                Else
                                    .HOrderonwatch = 0
                                End If
                                If Me.chkTransactionFee.Checked = True Then
                                    .TransactionFee = True
                                End If


                                .ThirdParty.FirstName = Me.ThirdPartyBasicData1.txtFirstName.Text
                                .ThirdParty.LastName = Me.ThirdPartyBasicData1.txtLastName.Text




                                .ThirdParty.Address = Me.ThirdPartyBasicData1.txtAddress.Text
                                .ThirdParty.CountryID = Me.ThirdPartyBasicData1.lstCountry.SelectedValue
                                .ThirdParty.CityIataCode = Me.ThirdPartyBasicData1.lstCity.SelectedValue
                                .ThirdParty.DocumentNumber = Me.ThirdPartyBasicData1.txtDocumentNumber.Text
                                .ThirdParty.DocumentTypeID = Me.ThirdPartyBasicData1.lstDocumentType.SelectedValue
                                .ThirdParty.Email = Me.ThirdPartyBasicData1.txtEmail.Text
                                .ThirdParty.MstrEmailAlternative1 = Me.ThirdPartyBasicData1.TextBoxEmailAlt.Text
                                .ThirdParty.MstrElectronicBill1 = Integer.Parse(Me.ThirdPartyBasicData1.ComboBoxElectronicBill.SelectedValue.ToString)
                                .ThirdParty.FaxNumber = Me.ThirdPartyBasicData1.txtFax.Text
                                .ThirdParty.MobilePhoneNumber = Me.ThirdPartyBasicData1.txtMobile.Text
                                .ThirdParty.PhoneNumber = Me.ThirdPartyBasicData1.txtPhone.Text
                                '.ThirdParty.POBox = Me.ThirdPartyBasicData1.txtPOBox.Text
                                .ThirdParty.POBox = CType(IIf(String.IsNullOrEmpty(ZipCode), Me.ThirdPartyBasicData1.txtPOBox.Text, ZipCode), String)
                                .ThirdParty.TaxPayerTypeID = Me.ThirdPartyBasicData1.lstTaxPayerType.SelectedValue
                                .ThirdParty.CodeDANE = Me.ThirdPartyBasicData1.txtCodeDANE.Text
                                If Not (Me.ThirdPartyBasicData1.TextBoxDV.Text = "") Then
                                    .ThirdParty.MstrDigitVerification1 = Integer.Parse(Me.ThirdPartyBasicData1.TextBoxDV.Text)
                                End If
                                .FechaCreacion = Me.dtpDatecustomer.Value

                                .sActividad = Me.ThirdPartyBasicData1.txtActividad.Text
                                .Actividad = Me.ThirdPartyBasicData1.txtActividad.Tag
                                '.sActividad = Me.ThirdPartyBasicData1.txtActividad.Tag
                                '.Actividad = Me.ThirdPartyBasicData1.txtActividad.Text
                                .Naturaleza = Me.ThirdPartyBasicData1.lsNaturaleza.SelectedItem

                                .TravelAgencyBranches = mdsTravelAgencyBranches
                                .NIT = Me.txtNit.Text
                                '.CustomerTypeID = Me.cboCustomerType.SelectedIndex
                                'SR 24022006
                                .CustomerTypeID = Me.cboCustomerType.SelectedValue
                                .ExpirationDays = CType(Me.TxtExpirationDays.Text, Integer)

                                'SR 14032005
                                .ZoneID = Me.cboListZones.SelectedValue
                                .Enabled = Me.chkEnabled.Checked
                                'SR 14032005

                                'Adición 14022006
                                .CustomerGroupID = Me.cboCustomerGroup.SelectedValue
                                .AddressOfCostCenter = Me.chkAddressOfCostCenter.Checked
                                'Fin Adición 14022006

                                If .Save(gstrUsuario) Then

                                    'guarda info Dian FE.

                                    If (stablishment IsNot Nothing AndAlso stablishment.validateAttributes) Then
                                        stablishment.MstrUdlFileName1 = .UdlFileName
                                        stablishment.IsNew1 = .Ismodification1.ToString()
                                        stablishment.MstrDocumentNumber1 = mintThirdPartyID.ToString()
                                        stablishment.Save()
                                    End If

                                    If (IsNothing(tributary_info)) Then
                                        tributary_info = New TributaryInfo()
                                    End If
                                    tributary_info.MstrUdlFileName1 = .UdlFileName
                                    tributary_info.IsNew1 = .Ismodification1.ToString()
                                    tributary_info.MstrThirdPartyID1 = mintThirdPartyID.ToString()
                                    tributary_info.Save()


                                    If (camera_info IsNot Nothing AndAlso camera_info.validateAttributes) Then
                                        camera_info.MstrUdlFileName1 = .UdlFileName
                                        camera_info.IsNew1 = .Ismodification1.ToString()
                                        camera_info.MstrThirdPartyID1 = mintThirdPartyID.ToString()
                                        camera_info.Save()
                                    End If
                                    If Estado = 2 Then

                                        .PSConnectServiceZipCode()
                                    End If
                                    MessageBox.Show("Cliente Creado", "Clientes", MessageBoxButtons.OK, MessageBoxIcon.Information)
                                    stablishment = Nothing
                                    tributary_info = Nothing
                                    camera_info = Nothing
                                    mdsCustomerData = Nothing
                                Else
                                    MessageBox.Show("Imposible crear Cliente", "Clientes", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                End If
                            End With

                            Call gTlbActivateNavigation()

                            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)

                            Call gTlbSaveToolBarState(Me.Name)
                            'No listar todos lo s clientes
                            'Call mLoadListCustomer()

                            Me.tabDetailCustomer.Enabled = False
                            Me.tabCustomer.SelectedTab = Me.tabListCustomer
                            LoadSelfCustomer()
                        End If
                    Else
                        MsgBox("Debe ingresar la sucursal o sucursales a las que pertenece el cliente", MsgBoxStyle.Critical, "Creación de Clientes")
                    End If

                Catch ex As Exception
                    Dim exe As New IntegraExceptions.clsException
                    exe.SaveException(ex.Message.ToString, ex.StackTrace.ToString, System.Reflection.MethodInfo.GetCurrentMethod.Name, "", ex.Source.ToString)
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)

                Finally
                    objCustomer = Nothing
                End Try
            Else
                Exit Sub
            End If

        End Sub

        Private Function ValidateZipCode() As String

            Dim Cust = New Customer.clsCustomer
            Dim LoadZipCode As Integer = 0
            If EditC = 1 Then

                If mCurrentAddress <> Me.ThirdPartyBasicData1.txtAddress.Text Then
                    LoadZipCode += 1
                End If
                If mCurrentCity <> Me.ThirdPartyBasicData1.lstCity.SelectedValue().ToString() Then
                    LoadZipCode += 1
                End If
            End If


            If EditC = 1 And LoadZipCode > 0 Then
                Cust.ThirdParty.DocumentNumber = Me.ThirdPartyBasicData1.txtDocumentNumber.Text
                Cust.ThirdParty.Address = Me.ThirdPartyBasicData1.txtAddress.Text
                Cust.ThirdParty.CityIataCode = Me.ThirdPartyBasicData1.lstCity.Text.ToString()
                Cust.UdlFileName = gstrBackOfficeUDLName
                ZipCode = Cust.ConnectServiceZipCode()
                Estado = Cust.MStateID
            ElseIf EditC = 0 Then
                Cust.ThirdParty.DocumentNumber = Me.ThirdPartyBasicData1.txtDocumentNumber.Text
                Cust.ThirdParty.Address = Me.ThirdPartyBasicData1.txtAddress.Text
                Cust.ThirdParty.CityIataCode = Me.ThirdPartyBasicData1.lstCity.Text.ToString()
                Cust.UdlFileName = gstrBackOfficeUDLName
                ZipCode = Cust.ConnectServiceZipCode()
                Estado = Cust.MStateID
            End If

        End Function

        Private Sub Search()
            Dim objForm As New frmSearchCustomer

            objForm.ShowDialog()

            If Not IsNothing(objForm.dsCustomer) Then
                mintRowCount = objForm.dsCustomer.Tables(0).Rows.Count - 1

                Me.grdListCustomer.DataSource = objForm.dsCustomer.Tables(0)
                Me.grdListCustomer.TableStyles(0).MappingName = objForm.dsCustomer.Tables(0).TableName
                Me.grdListCustomer.TableStyles(0).GridColumnStyles(0).MappingName = "ID"
                Me.grdListCustomer.TableStyles(0).GridColumnStyles(1).MappingName = "ThirdPartyId"
                Me.grdListCustomer.TableStyles(0).GridColumnStyles(2).MappingName = "FirstName"
                Me.grdListCustomer.TableStyles(0).GridColumnStyles(3).MappingName = "LastName"
                Me.grdListCustomer.TableStyles(0).GridColumnStyles(4).MappingName = "DocumentNumber"

                objForm = Nothing
            Else
                MessageBox.Show("No se encontro ningun registro que cumpla con la condición solicitada", "BackOffice", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        End Sub

        Private Sub DeleteItem()
            Dim intCustomerID As Integer
            Dim intID As Integer
            Dim strDocumentNumber As String
            Dim intError As Integer
            Dim objCustomer As Customer.clsCustomer
            Try
                If Me.grdListCustomer.DataSource.Rows.Count > 0 Then
                    intCustomerID = Me.grdListCustomer.Item(Me.grdListCustomer.CurrentCell.RowNumber, 0)
                    intID = Me.grdListCustomer.Item(Me.grdListCustomer.CurrentCell.RowNumber, 1)
                    strDocumentNumber = Me.grdListCustomer.Item(Me.grdListCustomer.CurrentCell.RowNumber, 4)

                    objCustomer = New Customer.clsCustomer

                    With objCustomer
                        .UdlFileName = gstrBackOfficeUDLName
                        .ID = intCustomerID
                        .ThirdPartyID = intID
                        intError = .DeleteCustomer(gstrUsuario, strDocumentNumber)

                        If intError > 0 Then
                            MessageBox.Show("No se puede eliminar el cliente", "BackOffice", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        Else
                            Call mLoadListCustomer()
                        End If
                    End With

                    objCustomer = Nothing
                Else
                    MessageBox.Show("No hay ningun Cliente para borrar", "BackOffice", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
            Catch ex As Exception
                Dim exe As New IntegraExceptions.clsException
                exe.SaveException(ex.Message.ToString, ex.StackTrace.ToString, System.Reflection.MethodInfo.GetCurrentMethod.Name, "", ex.Source.ToString)
                MessageBox.Show("Error: " & ex.Message, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub cmdSearchSalesMan_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
            Dim objFormSerachCustomer As New frmCustomerSearch

            objFormSerachCustomer.ThirdPartyTypeID = 4
            objFormSerachCustomer.LastName = True

            objFormSerachCustomer.ShowDialog()

            If objFormSerachCustomer.OK = True Then
                mintSalesManID = objFormSerachCustomer.EmployeeID
                Me.txtSalesMan.Text = objFormSerachCustomer.ThirdPartyName
            Else
                mintSalesManID = 0
                Me.txtSalesMan.Text = ""
            End If

            objFormSerachCustomer = Nothing
        End Sub

        Private Sub cmdSearchAgent_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
            Dim objFormSerachCustomer As New frmCustomerSearch

            objFormSerachCustomer.ThirdPartyTypeID = 3
            objFormSerachCustomer.LastName = True

            objFormSerachCustomer.ShowDialog()

            If objFormSerachCustomer.OK = True Then
                mintAgentID = objFormSerachCustomer.EmployeeID
                Me.txtAgent.Text = objFormSerachCustomer.ThirdPartyName
            Else
                mintAgentID = 0
                Me.txtSalesMan.Text = ""
            End If

            objFormSerachCustomer = Nothing
        End Sub

        Private Function mValidate() As Boolean
            mValidate = True


            If Not chkEnabled.Checked Then
                Return True
            End If


            Dim api As clsAmadeusApi = New clsAmadeusApi
            If api.ExistTag("alkosto", "1") Then
                If (Me.ThirdPartyBasicData1.lsNaturaleza.SelectedItem.ToString().Equals("Jurídica") And ThirdPartyBasicData1.TextBoxContact.Text.Trim(" ").Length = 0) Then
                    MessageBox.Show("Es obligatorio campo de contacto para persona juridica. ", "Persona Jurídica", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    mValidate = False
                    Exit Function
                ElseIf ((Me.ThirdPartyBasicData1.lsNaturaleza.SelectedItem.ToString().Equals("Jurídica") And (ThirdPartyBasicData1.TextBoxContact.Text.ToUpper().Equals(ThirdPartyBasicData1.txtFirstName.Text.ToUpper()) Or ThirdPartyBasicData1.TextBoxContact.Text.ToUpper().Equals(ThirdPartyBasicData1.txtLastName.Text.ToUpper()) Or ThirdPartyBasicData1.TextBoxContact.Text.ToUpper().Equals(ThirdPartyBasicData1.txtFirstName.Text.ToUpper() & " " & ThirdPartyBasicData1.txtLastName.Text.ToUpper())))) Then
                    MessageBox.Show("No se puede ingresar los mismos datos de nombre comercial y/o razón social. ", "Persona Jurídica", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    mValidate = False
                    Exit Function
                End If
            End If



            If ((EditC = 0 And ThirdPartyBasicData1.lstDocumentType.SelectedValue.ToString().Equals("4") AndAlso IsNothing(tributary_info)) OrElse (ThirdPartyBasicData1.lstDocumentType.SelectedValue.ToString().Equals("4") AndAlso Not IsNothing(tributary_info) AndAlso String.IsNullOrEmpty(tributary_info.Responsabilities) AndAlso String.IsNullOrEmpty(tributary_info.Obligations1))) Then
                If EditC = 0 And ThirdPartyBasicData1.lsNaturaleza.SelectedItem.ToString().Equals("Jurídica") Then
                    MessageBox.Show("Es obligatorio configurar responsabilidades y obligaciones para tipo documento NIT. ", "Persona Jurídica", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    mValidate = False
                    Exit Function
                End If

            End If

            If (Not IsNothing(Me.ThirdPartyBasicData1.lsNaturaleza.SelectedItem) AndAlso Not IsNothing(Me.ThirdPartyBasicData1.lstDocumentType.SelectedValue) AndAlso Me.ThirdPartyBasicData1.lsNaturaleza.SelectedItem.ToString().Equals("Jurídica") AndAlso Not ThirdPartyBasicData1.lstDocumentType.SelectedValue.ToString().Equals("4")) Then
                MessageBox.Show("Para persona con naturaleza jurídica solo se permite Nit como tipo de documento. ", "Persona Jurídica", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                mValidate = False
                Exit Function
            End If
            'If (System.Text.RegularExpressions.Regex.IsMatch(ThirdPartyBasicData1.txtDocumentNumber.Text, "[^0-9]")) Then
            'If (System.Text.RegularExpressions.Regex.IsMatch(ThirdPartyBasicData1.txtDocumentNumber.Text, "[^0-9]")) Then
            '    MessageBox.Show("Para el número de documento por favor ingrese solo números.")
            '    ThirdPartyBasicData1.txtDocumentNumber.Text = ""
            '    mValidate = False
            '    Exit Function
            'End If
            If Len(Me.ThirdPartyBasicData1.txtActividad.Text) = 0 Then
                MessageBox.Show("Falta digitar la actividad económica", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If

            If Len(Me.ThirdPartyBasicData1.lsNaturaleza.SelectedItem) = 0 Then
                MessageBox.Show("Falta digitar la Naturaleza Jurídica", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If

            '''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''

            If (Trim(ThirdPartyBasicData1.txtFirstName.Text) = "") Then
                MessageBox.Show("Debe ingresar " + ThirdPartyBasicData1.lblName.Text, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If
            If (ThirdPartyBasicData1.txtLastName.Visible = True AndAlso Trim(ThirdPartyBasicData1.txtLastName.Text) = "") Then
                MessageBox.Show("Debe ingresar " + ThirdPartyBasicData1.LabelLastName.Text, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If
            If (Not ThirdPartyBasicData1.IsValidEmail(ThirdPartyBasicData1.txtEmail.Text)) Then
                MessageBox.Show("El valor ingresado en " + ThirdPartyBasicData1.lblEmail.Text + " no corresponde con un correo electrónico", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If
            'If (Not ThirdPartyBasicData1.IsValidEmail(ThirdPartyBasicData1.TextBoxEmailAlt.Text)) Then
            '    MessageBox.Show("El valor ingresado en " + ThirdPartyBasicData1.LblMailAlt.Text + " no corresponde con un correo electrónico", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            '    mValidate = False
            '    Exit Function
            'End If

            If mintSalesManID = 0 Then
                MessageBox.Show("Falta seleccionar el vendedor", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If

            If mintAgentID = 0 Then
                MessageBox.Show("Falta seleccionar el tiqueteador", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If

            If Len(Me.ThirdPartyBasicData1.txtFirstName.Text) = 0 Then
                MessageBox.Show("Falta digitar el nombre del cliente", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If

            'If Len(Me.ThirdPartyBasicData1.txtAddress.Text) < 8 Then
            '    MessageBox.Show("La dirección del cliente debe tener al menos 8 dígitos", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            '    mValidate = False
            '    Exit Function
            'End If

            If Len(Me.ThirdPartyBasicData1.txtDocumentNumber.Text) = 0 Then
                MessageBox.Show("Falta digitar el documento de identificación", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If


            If (ConfigurationManager.AppSettings.AllKeys.Contains("alkosto")) Then
                If ConfigurationManager.AppSettings("alkosto").ToString().Equals("1") Then
                    If (Me.ThirdPartyBasicData1.ComboBoxTypeReg.SelectedValue.ToString() = "0") Then
                        MessageBox.Show("Falta escoger tipo de regimen", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        mValidate = False
                        Exit Function
                    End If
                End If
            End If

            'If Len(Me.ThirdPartyBasicData1.txtPhone.Text) = 0 Then
            '    MessageBox.Show("Falta digitar el número de teléfono", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            '    mValidate = False
            '    Exit Function
            'End If

            'If Len(Me.txtConditionOfSale.Text) = 0 Then
            '    MessageBox.Show("Falta digitar la condición de venta", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            '    mValidate = False
            '    Exit Function
            'End If

            'If Len(Me.txtCreditQuota.Text) = 0 Then
            '    MessageBox.Show("Falta digitar el cupo de crédito", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            '    mValidate = False
            '    Exit Function
            'ElseIf Not IsNumeric(Me.txtCreditQuota.Text) Then
            '    MessageBox.Show("Cupo de crédito debe ser numerico", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            '    mValidate = False
            '    Exit Function
            'End If

            If cboConditionOfSale.SelectedIndex <> 0 Then
                If Len(Me.txtCreditQuota.Text) = 0 Then
                    MessageBox.Show("Falta digitar el cupo de crédito", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    mValidate = False
                    Exit Function
                End If
                If (Me.txtCreditQuota.Text) <= 0 Then
                    MessageBox.Show("El Cupo de crédito debe ser mayor que cero", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    mValidate = False
                    Exit Function
                End If
            End If

            If Me.ThirdPartyBasicData1.lstCountry.SelectedValue = Nothing Then
                MessageBox.Show("Falta seleccionar el pais", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If

            If Me.ThirdPartyBasicData1.lstCity.SelectedValue = Nothing Then
                MessageBox.Show("Falta seleccionar la ciudad", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If


            '35 = Colombia
            If Len(Me.ThirdPartyBasicData1.txtCodeDANE.Text) < 5 And Me.ThirdPartyBasicData1.lstCountry.SelectedValue = 35 Then
                MessageBox.Show("Ingrese el código DANE de 5 dígitos del municipio", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            ElseIf Not IsNumeric(Me.ThirdPartyBasicData1.txtCodeDANE.Text) And Me.ThirdPartyBasicData1.lstCountry.SelectedValue = 35 Then
                MessageBox.Show("El código ingresado debe ser numérico", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If



            If Len(Me.TxtExpirationDays.Text) = 0 Then
                MessageBox.Show("Falta digitar el número de días de vencimiento del crédito", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            ElseIf Not IsNumeric(Me.TxtExpirationDays.Text) Then
                MessageBox.Show("Los días de vencimiento deben ser un valor numerico", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If

            If Me.lstCustomerTravelAgencyBranches.Items.Count <= 0 Then
                MessageBox.Show("Falta seleccionar la(s) Sucursal(es) ", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If
            If Me.cboCustomerType.SelectedIndex = -1 Then
                MessageBox.Show("Falta seleccionar el tipo de cliente ", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If
            If (Not Me.ThirdPartyBasicData1.validateDocumentNumber()) Then
                mValidate = False
                Exit Function
            End If

            If Len(Me.ThirdPartyBasicData1.txtDocumentNumber.Text) > 0 And mintCustomerID = 0 Then
                Dim objListCustomer As Customer.clsCustomer
                Dim objDataSet As DataSet

                objListCustomer = New Customer.clsCustomer

                objListCustomer.UdlFileName = gstrBackOfficeUDLName
                objListCustomer.ThirdPartyID = 1 'Clientes
                objListCustomer.ThirdParty.LastName = "%"
                objListCustomer.ThirdParty.FirstName = "%"

                objListCustomer.ThirdParty.DocumentNumber = Me.ThirdPartyBasicData1.txtDocumentNumber.Text
                objListCustomer.ThirdParty.TravelAgencyBranchID = gintTravelAgencyBranchID
                objDataSet = objListCustomer.List()

                If Not IsDBNull(objDataSet) Then
                    If objDataSet.Tables.Count > 0 Then
                        If objDataSet.Tables(0).Rows.Count > 0 Then
                            MessageBox.Show("Cliente ya Existe", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                            mValidate = False
                            Exit Function
                        End If
                    End If
                End If
                objListCustomer = Nothing
            End If
        End Function

        Private Sub tabCustomer_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles tabCustomer.SelectedIndexChanged
            If Me.tabCustomer.SelectedTab Is Me.tabDetailCustomer Then
                If Not Me.grdListCustomer.DataSource Is Nothing Then
                    If Me.grdListCustomer.DataSource.Rows.Count > 0 Then
                        Call EditItem()
                    End If
                End If
            End If
        End Sub

        'Private Sub frmCustomer_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        '    Call gTlbRestoreToolBarState(Me.Name)
        'End Sub

        'Private Sub frmCustomer_Deactivate(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Deactivate
        '    Call gTlbActivateNavigation()
        '    Call gTlbActivatedEdition()
        'End Sub

        Private Sub cmdAddTravelAgencyBranch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAddTravelAgencyBranch.Click
            If lstTravelAgencyBranches.Items.Count > 0 And lstTravelAgencyBranches.SelectedItem <> Nothing Then
                Me.lstCustomerTravelAgencyBranches.Items.Add(Me.lstTravelAgencyBranches.SelectedItem)

                Me.lstTravelAgencyBranches.Items.RemoveAt(Me.lstTravelAgencyBranches.SelectedIndex)
            End If
        End Sub

        Private Sub cmdAllTravelAgencyBranches_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAllTravelAgencyBranches.Click
            Dim intIndex As Integer

            If lstTravelAgencyBranches.Items.Count > 0 Then
                For intIndex = 0 To Me.lstTravelAgencyBranches.Items.Count - 1
                    Me.lstCustomerTravelAgencyBranches.Items.Add(Me.lstTravelAgencyBranches.Items.Item(intIndex))
                Next

                Me.lstTravelAgencyBranches.Items.Clear()
            End If
        End Sub

        Private Sub cmdDeleteTravelAgencyBranch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdDeleteTravelAgencyBranch.Click
            If Me.lstCustomerTravelAgencyBranches.Items.Count > 0 And lstCustomerTravelAgencyBranches.SelectedItem <> Nothing Then
                Me.lstTravelAgencyBranches.Items.Add(Me.lstCustomerTravelAgencyBranches.SelectedItem)

                Me.lstCustomerTravelAgencyBranches.Items.RemoveAt(Me.lstCustomerTravelAgencyBranches.SelectedIndex)
            End If
        End Sub

        Private Sub cmdDeleteAllTravelAgencyBranches_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdDeleteAllTravelAgencyBranches.Click
            Dim intIndex As Integer

            If Me.lstCustomerTravelAgencyBranches.Items.Count > 0 Then
                For intIndex = 0 To Me.lstCustomerTravelAgencyBranches.Items.Count - 1
                    Me.lstTravelAgencyBranches.Items.Add(Me.lstCustomerTravelAgencyBranches.Items.Item(intIndex))
                Next

                Me.lstCustomerTravelAgencyBranches.Items.Clear()
            End If
        End Sub

        Private Sub mListTravelAgencyBranches()
            Dim objTravelAgencyBranches As New TravelAgencies.clsTravelAgencyBranches
            Dim dsTravelAgencyBranches As DataSet
            Dim intIndex As Integer

            Try
                objTravelAgencyBranches.UdlFileName = gstrBackOfficeUDLName
                objTravelAgencyBranches.AgencyID = gintTravelAgencyID
                objTravelAgencyBranches.CompanyID = 0
                objTravelAgencyBranches.Name = ""
                dsTravelAgencyBranches = objTravelAgencyBranches.List

                Me.lstTravelAgencyBranches.DataSource = Nothing
                Me.lstTravelAgencyBranches.Items.Clear()

                For intIndex = 0 To dsTravelAgencyBranches.Tables(0).Rows.Count - 1
                    Me.lstTravelAgencyBranches.Items.Add(CType(dsTravelAgencyBranches.Tables(0).Rows(intIndex).Item("ID"), String) & Space(3) & dsTravelAgencyBranches.Tables(0).Rows(intIndex).Item("Name"))
                Next

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objTravelAgencyBranches = Nothing
            End Try
        End Sub

        Private Sub CreateDataset()
            Dim dtDataTable As DataTable
            Dim dcDataColumn As DataColumn

            mdsTravelAgencyBranches = New DataSet

            dtDataTable = New DataTable("TravelAgencyBranches")

            dcDataColumn = New DataColumn("CustomerID", System.Type.GetType("System.Int32"))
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
        End Sub

        Private Sub ThirdPartyBasicData1_txtDocumentNumberLeave(sender As Object, e As System.EventArgs) Handles ThirdPartyBasicData1.txtDocumentNumberLeave
            Dim objThirdParty As New ThirdParties.clsThirdParties
            If (ThirdPartyBasicData1.validateDocumentNumber() AndAlso (ThirdPartyBasicData1.lstDocumentType.SelectedValue.ToString = "4")) Then
                ThirdPartyBasicData1.TextBoxDV.Text = ThirdPartyBasicData1.calculateVD(Me.ThirdPartyBasicData1.txtDocumentNumber.Text)
            End If

            With objThirdParty
                .UdlFileName = gstrBackOfficeUDLName
                .DocumentNumber = Me.ThirdPartyBasicData1.txtDocumentNumber.Text
                .DocumentTypeID = Me.ThirdPartyBasicData1.lstDocumentType.SelectedValue
                If .LoadByDocumentNumber() = True Then
                    mintThirdPartyID = .ID
                    Me.ThirdPartyBasicData1.txtFirstName.Text = .FirstName
                    Me.ThirdPartyBasicData1.txtLastName.Text = .LastName
                    Me.ThirdPartyBasicData1.txtAddress.Text = .Address

                    RemoveHandler Me.ThirdPartyBasicData1.lstCountry.SelectedIndexChanged, AddressOf Me.ThirdPartyBasicData1.lstCountry_SelectedIndexChanged
                    Me.ThirdPartyBasicData1.lstCountry.SelectedValue = .CountryID
                    AddHandler Me.ThirdPartyBasicData1.lstCountry.SelectedIndexChanged, AddressOf Me.ThirdPartyBasicData1.lstCountry_SelectedIndexChanged

                    RemoveHandler Me.ThirdPartyBasicData1.lstCity.SelectedIndexChanged, AddressOf Me.ThirdPartyBasicData1.lstCity_SelectedIndexChanged
                    Me.ThirdPartyBasicData1.lstCity.SelectedValue = .CityIataCode
                    AddHandler Me.ThirdPartyBasicData1.lstCity.SelectedIndexChanged, AddressOf Me.ThirdPartyBasicData1.lstCity_SelectedIndexChanged

                    Me.ThirdPartyBasicData1.txtEmail.Text = .Email
                    Me.ThirdPartyBasicData1.txtFax.Text = .FaxNumber
                    Me.ThirdPartyBasicData1.txtMobile.Text = .MobilePhoneNumber
                    Me.ThirdPartyBasicData1.txtPhone.Text = .PhoneNumber
                    Me.ThirdPartyBasicData1.txtPOBox.Text = .POBox
                    Me.ThirdPartyBasicData1.lstTaxPayerType.SelectedValue = .TaxPayerTypeID
                    Me.ThirdPartyBasicData1.txtCodeDANE.Text = .CodeDANE



                Else

                    Dim dianService As New DianApiService()
                    Dim tipoDoc As String

                    If Me.ThirdPartyBasicData1.lstDocumentType.SelectedValue.ToString() = "1" Then
                        tipoDoc = "13"
                    ElseIf Me.ThirdPartyBasicData1.lstDocumentType.SelectedValue.ToString() = "4" Then
                        tipoDoc = "31"
                    ElseIf Me.ThirdPartyBasicData1.lstDocumentType.SelectedValue.ToString() = "3" Then
                        tipoDoc = "22"
                    ElseIf Me.ThirdPartyBasicData1.lstDocumentType.SelectedValue.ToString() = "2" Then
                        tipoDoc = "41"
                    ElseIf Me.ThirdPartyBasicData1.lstDocumentType.SelectedValue.ToString() = "5" Then
                        tipoDoc = "12"
                    ElseIf Me.ThirdPartyBasicData1.lstDocumentType.SelectedValue.ToString() = "8" Then
                        tipoDoc = "11"
                    ElseIf Me.ThirdPartyBasicData1.lstDocumentType.SelectedValue.ToString() = "10" Then
                        tipoDoc = "42"
                    ElseIf Me.ThirdPartyBasicData1.lstDocumentType.SelectedValue.ToString() = "11" Then
                        tipoDoc = "43"
                    ElseIf Me.ThirdPartyBasicData1.lstDocumentType.SelectedValue.ToString() = "9" Then
                        tipoDoc = "21"
                    ElseIf Me.ThirdPartyBasicData1.lstDocumentType.SelectedValue.ToString() = "7" Then
                        tipoDoc = "91"

                    End If




                    Dim identificacion As String = Me.ThirdPartyBasicData1.txtDocumentNumber.Text
                    'Dim response As AdquirenteResponse
                    response = dianService.ObtenerDatosAdquirente(tipoDoc, identificacion)

                    If Not IsNothing(CType(response, AdquirenteResponse).ReasonCode) Then
                        If (CType(response, AdquirenteResponse).Succeeded) Then
                            Me.ThirdPartyBasicData1.txtEmail.Text = CType(response, AdquirenteResponse).Email.ToString()
                            Me.ThirdPartyBasicData1.txtFirstName.Text = CType(response, AdquirenteResponse).RazonSocial.ToString()
                        End If
                    End If

                    Dim dsDatos As New DataSet
                    dsDatos = .LoadCompanyValues()

                    RemoveHandler Me.ThirdPartyBasicData1.lstCountry.SelectedIndexChanged, AddressOf Me.ThirdPartyBasicData1.lstCountry_SelectedIndexChanged
                    Me.ThirdPartyBasicData1.lstCountry.SelectedValue = dsDatos.Tables(0).Rows(0)("CountryID")
                    AddHandler Me.ThirdPartyBasicData1.lstCountry.SelectedIndexChanged, AddressOf Me.ThirdPartyBasicData1.lstCountry_SelectedIndexChanged

                    RemoveHandler Me.ThirdPartyBasicData1.lstCity.SelectedIndexChanged, AddressOf Me.ThirdPartyBasicData1.lstCity_SelectedIndexChanged
                    Me.ThirdPartyBasicData1.lstCity.SelectedValue = dsDatos.Tables(0).Rows(0)("CityIataCode")
                    AddHandler Me.ThirdPartyBasicData1.lstCity.SelectedIndexChanged, AddressOf Me.ThirdPartyBasicData1.lstCity_SelectedIndexChanged

                    Me.ThirdPartyBasicData1.txtCodeDANE.Text = dsDatos.Tables(0).Rows(0)("CodeDANE").ToString()

                    RemoveHandler Me.ThirdPartyBasicData1.lstTaxPayerType.SelectedIndexChanged, AddressOf Me.ThirdPartyBasicData1.lstCity_SelectedIndexChanged
                    Me.ThirdPartyBasicData1.lstTaxPayerType.SelectedValue = 3
                    AddHandler Me.ThirdPartyBasicData1.lstTaxPayerType.SelectedIndexChanged, AddressOf Me.ThirdPartyBasicData1.lstCity_SelectedIndexChanged

                    Me.ThirdPartyBasicData1.txtActividad.Text = "0010"
                    Me.cboListEconomicActivities.SelectedValue = 7
                    Me.cboCustomerType.SelectedValue = 1



                End If
            End With

            objThirdParty = Nothing
        End Sub




        Private Sub txtEmail_TextChange(sender As Object, e As System.EventArgs) Handles ThirdPartyBasicData1.txtEmail_TextChange
            If (ThirdPartyBasicData1.TextBoxEmailAlt.Text.Equals("")) Then
                ThirdPartyBasicData1.TextBoxEmailAlt.Text = ThirdPartyBasicData1.txtEmail.Text
            End If
        End Sub
        Private Sub ThirdPartyBasicData1_CheckBoxObligationsCheckedChanged(sender As Object, e As System.EventArgs) Handles ThirdPartyBasicData1.CheckBoxObligationsCheckedChanged






        End Sub

        Private Sub CameraLoad(mdsCustomerData As DataSet)
            If (mdsCustomerData.Tables.Count > 2 AndAlso mdsCustomerData.Tables(3).Rows.Count > 0) Then
                camera_info.Name1 = IIf(IsDBNull(mdsCustomerData.Tables(3).Rows(0)("name_business")), "", mdsCustomerData.Tables(3).Rows(0)("name_business"))
                camera_info.Merchant1 = IIf(IsDBNull(mdsCustomerData.Tables(3).Rows(0)("merchantno")), "", mdsCustomerData.Tables(3).Rows(0)("merchantno"))
            End If
        End Sub

        Private Sub TributaryLoad(mdsCustomerData As DataSet)
            If (mdsCustomerData.Tables(2).Rows.Count > 0) Then

                tributary_info.Name1 = IIf(IsDBNull(mdsCustomerData.Tables(2).Rows(0)("name")), "", mdsCustomerData.Tables(2).Rows(0)("name")).ToString()
                tributary_info.Obligations1 = IIf(IsDBNull(mdsCustomerData.Tables(2).Rows(0)("obligationsres")), "", mdsCustomerData.Tables(2).Rows(0)("obligationsres")).ToString()
                tributary_info.Responsabilities = IIf(IsDBNull(mdsCustomerData.Tables(2).Rows(0)("Responsabilities")), "", mdsCustomerData.Tables(2).Rows(0)("Responsabilities")).ToString()
                tributary_info.Nit1 = IIf(IsDBNull(mdsCustomerData.Tables(2).Rows(0)("nit")), "", mdsCustomerData.Tables(2).Rows(0)("nit")).ToString()
            End If
        End Sub

        Private Sub StablishmentLoad(mdsCustomerData As DataSet)
            If (mdsCustomerData.Tables(1).Rows.Count > 0) Then



                stablishment.Address1 = IIf(IsDBNull(mdsCustomerData.Tables(1).Rows(0)("Address")), "", mdsCustomerData.Tables(1).Rows(0)("Address"))
                stablishment.City1 = IIf(IsDBNull(mdsCustomerData.Tables(1).Rows(0)("CityIATACode")), "", mdsCustomerData.Tables(1).Rows(0)("CityIATACode"))
                stablishment.Name1 = IIf(IsDBNull(mdsCustomerData.Tables(1).Rows(0)("name")), "", mdsCustomerData.Tables(1).Rows(0)("name"))
                stablishment.MerchantNo1 = IIf(IsDBNull(mdsCustomerData.Tables(1).Rows(0)("merchantNo")), "", mdsCustomerData.Tables(1).Rows(0)("merchantNo"))
                stablishment.Zone1 = IIf(IsDBNull(mdsCustomerData.Tables(1).Rows(0)("zone")), "", mdsCustomerData.Tables(1).Rows(0)("zone"))
                stablishment.Country1 = IIf(IsDBNull(mdsCustomerData.Tables(1).Rows(0)("countryid")), "", mdsCustomerData.Tables(1).Rows(0)("countryid"))
                stablishment.Type1 = IIf(IsDBNull(mdsCustomerData.Tables(1).Rows(0)("typeID")), 0, mdsCustomerData.Tables(1).Rows(0)("typeID"))
                stablishment.Neighborhood = IIf(IsDBNull(mdsCustomerData.Tables(1).Rows(0)("Neighborhood")), 0, mdsCustomerData.Tables(1).Rows(0)("Neighborhood"))
            End If
        End Sub






        '        stablishment.Address1 = IIf(IsDBNull(mdsCustomerData.Tables(1).Rows(0)("Address")), "", mdsCustomerData.Tables(1).Rows(0)("Address"))
        '        stablishment.City1 = IIf(IsDBNull(mdsCustomerData.Tables(1).Rows(0)("CityIATACode")), "", mdsCustomerData.Tables(1).Rows(0)("CityIATACode"))
        '        stablishment.Name1 = IIf(IsDBNull(mdsCustomerData.Tables(1).Rows(0)("name")), "", mdsCustomerData.Tables(1).Rows(0)("name"))
        '        stablishment.MerchantNo1 = IIf(IsDBNull(mdsCustomerData.Tables(1).Rows(0)("merchantNo")), "", mdsCustomerData.Tables(1).Rows(0)("merchantNo"))
        '        stablishment.Zone1 = IIf(IsDBNull(mdsCustomerData.Tables(1).Rows(0)("zone")), "", mdsCustomerData.Tables(1).Rows(0)("zone"))
        '        stablishment.Country1 = IIf(IsDBNull(mdsCustomerData.Tables(1).Rows(0)("countryid")), "", mdsCustomerData.Tables(1).Rows(0)("countryid"))
        '        stablishment.Type1 = IIf(IsDBNull(mdsCustomerData.Tables(1).Rows(0)("typeID")), 0, mdsCustomerData.Tables(1).Rows(0)("typeID"))
        '    End If
        'End Sub

        Public Function calculateVD(ByVal Nit As String) As String
            Dim Temp As String
            Dim Contador As Integer
            Dim Residuo As Integer
            Dim Acumulador As Integer
            Dim Vector As Integer() = New Integer(14) {}
            Vector(0) = 3
            Vector(1) = 7
            Vector(2) = 13
            Vector(3) = 17
            Vector(4) = 19
            Vector(5) = 23
            Vector(6) = 29
            Vector(7) = 37
            Vector(8) = 41
            Vector(9) = 43
            Vector(10) = 47
            Vector(11) = 53
            Vector(12) = 59
            Vector(13) = 67
            Vector(14) = 71
            Acumulador = 0
            Residuo = 0
            For Contador = 0 To Nit.Length - 1
                Temp = Nit((Nit.Length - 1) - Contador).ToString()
                Acumulador = Acumulador + (Convert.ToInt32(Temp) * Vector(Contador))
            Next

            Residuo = Acumulador Mod 11
            If Residuo > 1 Then Return Convert.ToString(11 - Residuo)
            Return Residuo.ToString()
        End Function

        Private Function validateDocumentNumber() As Boolean
            Dim res As Boolean = True
            If (ThirdPartyBasicData1.lstDocumentType.SelectedValue.ToString = "4" And ThirdPartyBasicData1.lsNaturaleza.SelectedItem.ToString = "Jurídica" AndAlso Me.ThirdPartyBasicData1.txtDocumentNumber.Text.Length < 9) Then
                MessageBox.Show("El número de identificacion debe ser de nueve (9) digitos.", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                res = False
            End If
            If (ThirdPartyBasicData1.lstDocumentType.SelectedValue.ToString = "4" And ThirdPartyBasicData1.lsNaturaleza.SelectedItem.ToString = "Natural" AndAlso Me.ThirdPartyBasicData1.txtDocumentNumber.Text.Length < 6) Then
                MessageBox.Show("El número de identificacion debe ser mayor o igual a seis (6)", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                res = False
            End If
            If (ThirdPartyBasicData1.lstDocumentType.SelectedValue.ToString = "1" AndAlso Me.ThirdPartyBasicData1.txtDocumentNumber.Text.Length < 6) Then
                MessageBox.Show("El número de identificacion debe ser mayor o igual a seis (6)", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                res = False
            End If
            If (ThirdPartyBasicData1.lstDocumentType.SelectedValue.ToString = "1" Or ThirdPartyBasicData1.lstDocumentType.SelectedValue.ToString = "4") Then


                If (System.Text.RegularExpressions.Regex.IsMatch(ThirdPartyBasicData1.txtDocumentNumber.Text, "[^0-9]")) Then
                    MessageBox.Show("Para el número de documento por favor ingrese solo números.", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    ThirdPartyBasicData1.txtDocumentNumber.Text = ""
                    res = False
                    Exit Function
                End If
            End If

            Return res
        End Function

        Private Sub cboCustomerType_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboCustomerType.SelectedIndexChanged
            Try
                If (Not IsNothing(Me.cboCustomerType.SelectedValue)) Then


                    intCustomerTypeID = CInt(Me.cboCustomerType.SelectedValue)

                    If intCustomerTypeID = 3 Then
                        'If Me.cboCustomerType.SelectedIndex = 0 Then
                        Me.grdCompanies.Enabled = True
                        If Me.chkEmployeeID.Checked = True And mintCustomerID > 0 Then
                            Me.btnIdEmpleados.Enabled = True
                        End If

                        If Me.chkHCenterCost.Checked = True And mintCustomerID > 0 Then
                            Me.btnCC.Enabled = True
                        End If

                        If Me.chkReasonCode.Checked = True And mintCustomerID > 0 Then
                            Me.btnRazonViaje.Enabled = True
                        End If
                    Else
                        Me.grdCompanies.Enabled = False
                        Me.btnCC.Enabled = False
                        Me.btnIdEmpleados.Enabled = False
                        Me.btnRazonViaje.Enabled = False
                    End If

                    If intCustomerTypeID = 3 And txtCreditQuota.Text = 0 Then
                        Me.btnCredito.Enabled = False
                    Else
                        Me.btnCredito.Enabled = True
                    End If
                End If


            Catch ex As Exception

            End Try

        End Sub

        Private Sub chkReasonCode_CheckedChanged_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkReasonCode.CheckedChanged
            If Me.chkReasonCode.Checked = True Then  'And  Then
                Me.txtFirstVigency.Enabled = True
                Me.txtFirstVigency.Text = "1"
                Me.txtSecondVigency.Enabled = True
                Me.txtSecondVigency.Text = "3"
                Me.txtThirdVigency.Enabled = True
                Me.txtThirdVigency.Text = "7"
                If mintCustomerID > 0 Then
                    Me.btnRazonViaje.Enabled = True
                End If
            Else
                Me.txtFirstVigency.Enabled = False
                Me.txtFirstVigency.Text = "0"
                Me.txtSecondVigency.Enabled = False
                Me.txtSecondVigency.Text = "0"
                Me.txtThirdVigency.Enabled = False
                Me.txtThirdVigency.Text = "0"
                Me.btnRazonViaje.Enabled = False
            End If
        End Sub

        Private Sub cmdSearchSalesMan_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSearchSalesMan.Click
            Dim objFormSerachCustomer As New frmCustomerSearch

            objFormSerachCustomer.ThirdPartyTypeID = 4
            objFormSerachCustomer.LastName = True

            objFormSerachCustomer.ShowDialog()

            If objFormSerachCustomer.OK = True Then
                mintSalesManID = objFormSerachCustomer.EmployeeID
                Me.txtSalesMan.Text = objFormSerachCustomer.ThirdPartyName
            Else
                mintSalesManID = 0
                Me.txtSalesMan.Text = ""
            End If

            objFormSerachCustomer = Nothing
        End Sub

        Private Sub cmdSearchAgent_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSearchAgent.Click
            Dim objFormSerachCustomer As New frmCustomerSearch

            objFormSerachCustomer.ThirdPartyTypeID = 3
            objFormSerachCustomer.LastName = True

            objFormSerachCustomer.ShowDialog()

            If objFormSerachCustomer.OK = True Then
                mintAgentID = objFormSerachCustomer.EmployeeID
                Me.txtAgent.Text = objFormSerachCustomer.ThirdPartyName
            Else
                mintAgentID = 0
                Me.txtSalesMan.Text = ""
            End If

            objFormSerachCustomer = Nothing
        End Sub

        Private Sub btnCC_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCC.Click
            Dim objCustomerCC As New frmCustomerCenterCost
            Dim corner As New Drawing.Point(0, 0)

            objCustomerCC.CustomerId = Me.mintCustomerID
            objCustomerCC.CustomerName = Me.ThirdPartyBasicData1.txtFirstName.Text + Space(2) + Me.ThirdPartyBasicData1.txtLastName.Text
            ' objCustomerCC.MdiParent = Me.MdiParent
            objCustomerCC.StartPosition = FormStartPosition.CenterParent
            objCustomerCC.ShowDialog()

            'objCustomerCC = Nothing

        End Sub

        Private Sub btnRazonViaje_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnRazonViaje.Click
            Dim objTravelReason As New frmCustomerReasonCode
            objTravelReason.CustomerId = Me.mintCustomerID
            objTravelReason.CustomerName = Me.ThirdPartyBasicData1.txtFirstName.Text + Space(2) + Me.ThirdPartyBasicData1.txtLastName.Text
            '  objTravelReason.MdiParent = Me.MdiParent
            objTravelReason.StartPosition = FormStartPosition.CenterParent
            objTravelReason.ShowDialog()
        End Sub

        Private Sub btnCredito_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCredito.Click
            Dim objCustomerCard As New frmCustomerCards
            objCustomerCard.CustomerId = mintCustomerID
            objCustomerCard.CustomerName = Me.ThirdPartyBasicData1.txtFirstName.Text + Space(2) + Me.ThirdPartyBasicData1.txtLastName.Text
            ' objCustomerCard.MdiParent = Me.MdiParent
            objCustomerCard.StartPosition = FormStartPosition.CenterParent
            objCustomerCard.ShowDialog()

            objCustomerCard = Nothing
        End Sub

        Private Sub btnIdEmpleados_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnIdEmpleados.Click
            Dim objCustomerEmployeeID As New frmCustomerEmployeeID


            objCustomerEmployeeID.CustomerId = mintCustomerID
            objCustomerEmployeeID.CustomerName = Me.ThirdPartyBasicData1.txtFirstName.Text + Space(2) + Me.ThirdPartyBasicData1.txtLastName.Text
            objCustomerEmployeeID.StartPosition = FormStartPosition.CenterParent
            objCustomerEmployeeID.ShowDialog()

            objCustomerEmployeeID = Nothing
        End Sub

        Private Sub chkHCenterCost_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkHCenterCost.CheckedChanged
            If Me.chkHCenterCost.Checked = True And mintCustomerID > 0 Then
                Me.btnCC.Enabled = True
            Else
                Me.btnCC.Enabled = False
            End If
        End Sub

        Private Sub chkEmployeeID_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkEmployeeID.CheckedChanged
            If Me.chkEmployeeID.Checked = True And mintCustomerID > 0 Then
                Me.btnIdEmpleados.Enabled = True
            Else
                Me.btnIdEmpleados.Enabled = False
            End If
        End Sub

        Private Sub txtCreditQuota_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtCreditQuota.Leave
            If Len(Me.txtCreditQuota.Text) > 0 Then
                Me.txtCreditQuota.Text = Format(CDec(Me.txtCreditQuota.Text), "###,###,###,###.00")
            End If

            If intCustomerTypeID = 3 And txtCreditQuota.Text = 0 Then
                Me.btnCredito.Enabled = False
            Else
                Me.btnCredito.Enabled = True
            End If

        End Sub

        Private Sub LoadSelfCustomer()
            Dim objListCustomer As Customer.clsCustomer
            Dim objDataSet As DataSet

            objListCustomer = New Customer.clsCustomer

            With objListCustomer
                .UdlFileName = gstrBackOfficeUDLName
                .ThirdPartyID = 1
                .ThirdParty.FirstName = "%"
                .ThirdParty.LastName = "%"
                .ThirdParty.DocumentNumber = "%"
                .ThirdParty.TravelAgencyBranchID = gintTravelAgencyBranchID


                .ThirdParty.DocumentNumber = "%" & Trim(Me.ThirdPartyBasicData1.txtDocumentNumber.Text) & "%"

                objDataSet = .List

                Me.grdListCustomer.DataSource = objDataSet.Tables(0)
                Me.grdListCustomer.TableStyles(0).MappingName = objDataSet.Tables(0).TableName
                Me.grdListCustomer.TableStyles(0).GridColumnStyles(0).MappingName = "ID"
                Me.grdListCustomer.TableStyles(0).GridColumnStyles(1).MappingName = "ThirdPartyId"
                Me.grdListCustomer.TableStyles(0).GridColumnStyles(2).MappingName = "FirstName"
                Me.grdListCustomer.TableStyles(0).GridColumnStyles(3).MappingName = "LastName"
                Me.grdListCustomer.TableStyles(0).GridColumnStyles(4).MappingName = "DocumentNumber"

            End With

        End Sub

        Private Sub cboConditionOfSale_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cboConditionOfSale.SelectedIndexChanged
            If cboConditionOfSale.SelectedIndex = 0 Then
                txtCreditQuota.Enabled = False
                txtCreditQuota.Text = 0
                TxtExpirationDays.Text = 0
                TxtExpirationDays.Enabled = False
            Else
                txtCreditQuota.Enabled = True
                TxtExpirationDays.Enabled = True
            End If
        End Sub

        Private Sub cboTipDocument_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles cboTipDocument.SelectedIndexChanged

            'If cboTipDocument.SelectedIndex = 2 Then
            'End If

        End Sub

        Private Sub tabDetailCustomer_Click(sender As System.Object, e As System.EventArgs) Handles tabDetailCustomer.Click

        End Sub

        Private Sub GroupBox1_Enter(sender As System.Object, e As System.EventArgs) Handles GroupBox1.Enter

        End Sub

        Private Sub btnObligaciones_Click(sender As Object, e As EventArgs) Handles btnObligaciones.Click
            Dim frminfolegal As PersonLegalInfo
            Dim frminfonatural As PersonNaturalInfo = New PersonNaturalInfo()


            If mintCustomerID > 0 Then
                thirdpartyid = Me.grdListCustomer.Item(Me.grdListCustomer.CurrentCell.RowNumber, 1)
            Else
                thirdpartyid = mintThirdPartyID
            End If
            frminfolegal = New PersonLegalInfo(thirdpartyid)
            frminfonatural.Documentnumber1 = thirdpartyid


            If (Not IsNothing(mdsCustomerData)) AndAlso (mdsCustomerData.Tables().Count > 1) Then



                If (stablishment Is Nothing) Then
                    stablishment = New StablismentCommercial
                    StablishmentLoad(mdsCustomerData)
                End If
                If (tributary_info Is Nothing) Then
                    tributary_info = New TributaryInfo
                    TributaryLoad(mdsCustomerData)
                End If
                If (camera_info Is Nothing) Then
                    camera_info = New CameraInfo
                    CameraLoad(mdsCustomerData)
                End If
                frminfolegal.Stb1 = stablishment
                frminfonatural.Stb1 = stablishment

                frminfolegal.Trb1 = tributary_info
                frminfonatural.Trb1 = tributary_info


                frminfolegal.Cam1 = camera_info
            Else
                If (Not (stablishment Is Nothing)) Then
                    frminfolegal.Stb1 = stablishment
                    frminfonatural.Stb1 = stablishment
                End If
                If (Not (tributary_info Is Nothing)) Then
                    frminfolegal.Trb1 = tributary_info
                    frminfonatural.Trb1 = tributary_info
                End If
                If (Not (camera_info Is Nothing)) Then
                    frminfolegal.Cam1 = camera_info

                End If
            End If



            If (ThirdPartyBasicData1.lsNaturaleza.SelectedItem.ToString = "Jurídica") Then

                frminfolegal.ShowDialog()
                stablishment = frminfolegal.Stb1
                tributary_info = frminfolegal.Trb1
                camera_info = frminfolegal.Cam1
            Else

                frminfonatural.ShowDialog()
                stablishment = frminfonatural.Stb1
                tributary_info = frminfonatural.Trb1
                camera_info = New CameraInfo

            End If

        End Sub

        Private Sub ThirdPartyBasicData1_Load(sender As Object, e As EventArgs) Handles ThirdPartyBasicData1.Load

        End Sub

        Private Sub cmdSubCliente_Click(sender As Object, e As EventArgs) Handles cmdSubCliente.Click

            Dim dtDataTable As DataTable
            Dim dcDataColumn As DataColumn
            Dim ds = New DataSet

            dtDataTable = New DataTable("TravelAgencyBranches")

            dcDataColumn = New DataColumn("CustomerID", System.Type.GetType("System.Int32"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("TravelAgencyBranchID", System.Type.GetType("System.Int32"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("Name", System.Type.GetType("System.String"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            ds.Tables.Add(dtDataTable)
            dtDataTable = Nothing
            dcDataColumn = Nothing
            Dim objrow As DataRow

            For intindex = 0 To Me.lstCustomerTravelAgencyBranches.Items.Count - 1
                objrow = ds.Tables("TravelAgencyBranches").NewRow
                objrow("CustomerID") = mintThirdPartyID
                objrow("TravelAgencyBranchID") = CType(Mid(Me.lstCustomerTravelAgencyBranches.Items.Item(intindex), 1, InStr(Me.lstCustomerTravelAgencyBranches.Items.Item(intindex), "   ", CompareMethod.Text)), Integer)
                ds.Tables("TravelAgencyBranches").Rows.Add(objrow)
            Next

            ToolBarClick(8)

            Dim objSub As New SubCustomer
            objSub.Cliente = True
            objSub.Tercero = mintThirdPartyID
            objSub.Customer = mintCustomerID
            objSub.Nit = ThirdPartyBasicData1.txtDocumentNumber.Text
            objSub.dsTravelAgencyBranches = ds
            objSub.StartPosition = FormStartPosition.CenterParent
            objSub.ShowDialog()
            objSub = Nothing

        End Sub

    End Class
End Namespace