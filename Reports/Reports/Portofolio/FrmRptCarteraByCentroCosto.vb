Imports CrystalDecisions.CrystalReports.Engine
Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.IO

Namespace Reports
    Public Class FrmRptCarteraByCentroCosto
        Inherits IntegraMenuUserC.ucIntegraBase
        Public Event Desechar(ByVal TagID As Integer)
        Private frmPrim As frmMain
        Private objParameters As Collection
        Private mobjThridParty As ThirdParties.clsThirdParties
        Private iTipo As Integer
        Private objCustomer As Customer.clsCustomer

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
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents cboVendedor As System.Windows.Forms.ComboBox
        Friend WithEvents chkAllVendedor As System.Windows.Forms.CheckBox
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents grpThirdParty As System.Windows.Forms.GroupBox
        Friend WithEvents optDocumento As System.Windows.Forms.RadioButton
        Friend WithEvents optAlfabetico As System.Windows.Forms.RadioButton
        Friend WithEvents grpTravelAgencyBranch As System.Windows.Forms.GroupBox
        Friend WithEvents chkAllBranch As System.Windows.Forms.CheckBox
        Friend WithEvents cboListTravelAgencyBranch As System.Windows.Forms.ComboBox
        Friend WithEvents GroupBox4 As System.Windows.Forms.GroupBox
        Friend WithEvents chkAllZona As System.Windows.Forms.CheckBox
        Friend WithEvents cboZona As System.Windows.Forms.ComboBox
        Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
        Friend WithEvents OptDateExpiration As System.Windows.Forms.RadioButton
        Friend WithEvents OptInvoiceDate As System.Windows.Forms.RadioButton
        Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents OptResum As System.Windows.Forms.RadioButton
        Friend WithEvents OptDeteils As System.Windows.Forms.RadioButton
        Friend WithEvents dtDateCorte As System.Windows.Forms.DateTimePicker
        Friend WithEvents BttnAceptar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents grbClientes As System.Windows.Forms.GroupBox
        Friend WithEvents grbCentroCosto As System.Windows.Forms.GroupBox
        Friend WithEvents cmbCentroCosto As System.Windows.Forms.ComboBox
        Friend WithEvents chkTodosCentroCosto As System.Windows.Forms.CheckBox
        Friend WithEvents cmdCustomerSearch As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtCustomer As System.Windows.Forms.TextBox
        Friend WithEvents lblCustomer As System.Windows.Forms.Label
        Friend WithEvents chkTodosClientes As System.Windows.Forms.CheckBox
        Friend WithEvents dtpInit As System.Windows.Forms.DateTimePicker
        Friend WithEvents dtpEnd As System.Windows.Forms.DateTimePicker
        Friend WithEvents gbPeriodo As System.Windows.Forms.GroupBox
        Friend WithEvents lblDesde As System.Windows.Forms.Label
        Friend WithEvents lblHasta As System.Windows.Forms.Label
        Friend WithEvents rbFechaCorte As System.Windows.Forms.RadioButton
        Friend WithEvents rbDesde As System.Windows.Forms.RadioButton
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmRptCarteraByCentroCosto))
            Me.grdCortDate = New System.Windows.Forms.GroupBox()
            Me.gbPeriodo = New System.Windows.Forms.GroupBox()
            Me.dtDateCorte = New System.Windows.Forms.DateTimePicker()
            Me.dtpInit = New System.Windows.Forms.DateTimePicker()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.dtpEnd = New System.Windows.Forms.DateTimePicker()
            Me.lblDesde = New IntegraMenuUserC.uscLabel()
            Me.lblHasta = New IntegraMenuUserC.uscLabel()
            Me.rbFechaCorte = New System.Windows.Forms.RadioButton()
            Me.rbDesde = New System.Windows.Forms.RadioButton()
            Me.grbCentroCosto = New System.Windows.Forms.GroupBox()
            Me.chkTodosCentroCosto = New System.Windows.Forms.CheckBox()
            Me.cmbCentroCosto = New System.Windows.Forms.ComboBox()
            Me.grbClientes = New System.Windows.Forms.GroupBox()
            Me.chkTodosClientes = New System.Windows.Forms.CheckBox()
            Me.lblCustomer = New IntegraMenuUserC.uscLabel()
            Me.txtCustomer = New System.Windows.Forms.TextBox()
            Me.cmdCustomerSearch = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.cboVendedor = New System.Windows.Forms.ComboBox()
            Me.chkAllVendedor = New System.Windows.Forms.CheckBox()
            Me.grpThirdParty = New System.Windows.Forms.GroupBox()
            Me.optDocumento = New System.Windows.Forms.RadioButton()
            Me.optAlfabetico = New System.Windows.Forms.RadioButton()
            Me.GroupBox4 = New System.Windows.Forms.GroupBox()
            Me.chkAllZona = New System.Windows.Forms.CheckBox()
            Me.cboZona = New System.Windows.Forms.ComboBox()
            Me.GroupBox3 = New System.Windows.Forms.GroupBox()
            Me.OptDateExpiration = New System.Windows.Forms.RadioButton()
            Me.OptInvoiceDate = New System.Windows.Forms.RadioButton()
            Me.GroupBox2 = New System.Windows.Forms.GroupBox()
            Me.OptResum = New System.Windows.Forms.RadioButton()
            Me.OptDeteils = New System.Windows.Forms.RadioButton()
            Me.grpTravelAgencyBranch = New System.Windows.Forms.GroupBox()
            Me.chkAllBranch = New System.Windows.Forms.CheckBox()
            Me.cboListTravelAgencyBranch = New System.Windows.Forms.ComboBox()
            Me.BttnAceptar = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.grdCortDate.SuspendLayout()
            Me.gbPeriodo.SuspendLayout()
            Me.grbCentroCosto.SuspendLayout()
            Me.grbClientes.SuspendLayout()
            Me.GroupBox1.SuspendLayout()
            Me.grpThirdParty.SuspendLayout()
            Me.GroupBox4.SuspendLayout()
            Me.GroupBox3.SuspendLayout()
            Me.GroupBox2.SuspendLayout()
            Me.grpTravelAgencyBranch.SuspendLayout()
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
            'grdCortDate
            '
            Me.grdCortDate.Controls.Add(Me.gbPeriodo)
            Me.grdCortDate.Controls.Add(Me.grbCentroCosto)
            Me.grdCortDate.Controls.Add(Me.grbClientes)
            Me.grdCortDate.Controls.Add(Me.GroupBox1)
            Me.grdCortDate.Controls.Add(Me.grpThirdParty)
            Me.grdCortDate.Controls.Add(Me.GroupBox4)
            Me.grdCortDate.Controls.Add(Me.GroupBox3)
            Me.grdCortDate.Controls.Add(Me.GroupBox2)
            Me.grdCortDate.Controls.Add(Me.grpTravelAgencyBranch)
            Me.grdCortDate.Location = New System.Drawing.Point(3, 57)
            Me.grdCortDate.Name = "grdCortDate"
            Me.grdCortDate.Size = New System.Drawing.Size(508, 342)
            Me.grdCortDate.TabIndex = 13
            Me.grdCortDate.TabStop = False
            '
            'gbPeriodo
            '
            Me.gbPeriodo.Controls.Add(Me.dtDateCorte)
            Me.gbPeriodo.Controls.Add(Me.dtpInit)
            Me.gbPeriodo.Controls.Add(Me.Label1)
            Me.gbPeriodo.Controls.Add(Me.dtpEnd)
            Me.gbPeriodo.Controls.Add(Me.lblDesde)
            Me.gbPeriodo.Controls.Add(Me.lblHasta)
            Me.gbPeriodo.Controls.Add(Me.rbFechaCorte)
            Me.gbPeriodo.Controls.Add(Me.rbDesde)
            Me.gbPeriodo.Location = New System.Drawing.Point(8, 7)
            Me.gbPeriodo.Name = "gbPeriodo"
            Me.gbPeriodo.Size = New System.Drawing.Size(264, 97)
            Me.gbPeriodo.TabIndex = 21
            Me.gbPeriodo.TabStop = False
            Me.gbPeriodo.Text = "Período"
            '
            'dtDateCorte
            '
            Me.dtDateCorte.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
            Me.dtDateCorte.Location = New System.Drawing.Point(128, 15)
            Me.dtDateCorte.Name = "dtDateCorte"
            Me.dtDateCorte.Size = New System.Drawing.Size(128, 20)
            Me.dtDateCorte.TabIndex = 1
            '
            'dtpInit
            '
            Me.dtpInit.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
            Me.dtpInit.Location = New System.Drawing.Point(128, 41)
            Me.dtpInit.Name = "dtpInit"
            Me.dtpInit.Size = New System.Drawing.Size(128, 20)
            Me.dtpInit.TabIndex = 19
            '
            'Label1
            '
            Me.Label1.Location = New System.Drawing.Point(32, 19)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(104, 15)
            Me.Label1.TabIndex = 15
            Me.Label1.Text = "Fecha de Corte:"
            '
            'dtpEnd
            '
            Me.dtpEnd.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
            Me.dtpEnd.Location = New System.Drawing.Point(128, 67)
            Me.dtpEnd.Name = "dtpEnd"
            Me.dtpEnd.Size = New System.Drawing.Size(128, 20)
            Me.dtpEnd.TabIndex = 20
            '
            'lblDesde
            '
            Me.lblDesde.Location = New System.Drawing.Point(32, 45)
            Me.lblDesde.Name = "lblDesde"
            Me.lblDesde.Size = New System.Drawing.Size(88, 15)
            Me.lblDesde.TabIndex = 22
            Me.lblDesde.Text = "Desde:"
            '
            'lblHasta
            '
            Me.lblHasta.Location = New System.Drawing.Point(32, 72)
            Me.lblHasta.Name = "lblHasta"
            Me.lblHasta.Size = New System.Drawing.Size(88, 15)
            Me.lblHasta.TabIndex = 22
            Me.lblHasta.Text = "Hasta:"
            '
            'rbFechaCorte
            '
            Me.rbFechaCorte.Checked = True
            Me.rbFechaCorte.Location = New System.Drawing.Point(8, 19)
            Me.rbFechaCorte.Name = "rbFechaCorte"
            Me.rbFechaCorte.Size = New System.Drawing.Size(16, 15)
            Me.rbFechaCorte.TabIndex = 22
            Me.rbFechaCorte.TabStop = True
            '
            'rbDesde
            '
            Me.rbDesde.Location = New System.Drawing.Point(8, 45)
            Me.rbDesde.Name = "rbDesde"
            Me.rbDesde.Size = New System.Drawing.Size(16, 15)
            Me.rbDesde.TabIndex = 22
            '
            'grbCentroCosto
            '
            Me.grbCentroCosto.Controls.Add(Me.chkTodosCentroCosto)
            Me.grbCentroCosto.Controls.Add(Me.cmbCentroCosto)
            Me.grbCentroCosto.Location = New System.Drawing.Point(8, 291)
            Me.grbCentroCosto.Name = "grbCentroCosto"
            Me.grbCentroCosto.Size = New System.Drawing.Size(494, 45)
            Me.grbCentroCosto.TabIndex = 18
            Me.grbCentroCosto.TabStop = False
            Me.grbCentroCosto.Text = "Centro de Costo"
            '
            'chkTodosCentroCosto
            '
            Me.chkTodosCentroCosto.Checked = True
            Me.chkTodosCentroCosto.CheckState = System.Windows.Forms.CheckState.Checked
            Me.chkTodosCentroCosto.Location = New System.Drawing.Point(424, 19)
            Me.chkTodosCentroCosto.Name = "chkTodosCentroCosto"
            Me.chkTodosCentroCosto.Size = New System.Drawing.Size(62, 15)
            Me.chkTodosCentroCosto.TabIndex = 1
            Me.chkTodosCentroCosto.Text = "Todos"
            '
            'cmbCentroCosto
            '
            Me.cmbCentroCosto.Enabled = False
            Me.cmbCentroCosto.Location = New System.Drawing.Point(8, 15)
            Me.cmbCentroCosto.Name = "cmbCentroCosto"
            Me.cmbCentroCosto.Size = New System.Drawing.Size(408, 21)
            Me.cmbCentroCosto.TabIndex = 0
            '
            'grbClientes
            '
            Me.grbClientes.Controls.Add(Me.chkTodosClientes)
            Me.grbClientes.Controls.Add(Me.lblCustomer)
            Me.grbClientes.Controls.Add(Me.txtCustomer)
            Me.grbClientes.Controls.Add(Me.cmdCustomerSearch)
            Me.grbClientes.Location = New System.Drawing.Point(8, 197)
            Me.grbClientes.Name = "grbClientes"
            Me.grbClientes.Size = New System.Drawing.Size(494, 45)
            Me.grbClientes.TabIndex = 17
            Me.grbClientes.TabStop = False
            Me.grbClientes.Text = "Cliente"
            '
            'chkTodosClientes
            '
            Me.chkTodosClientes.Location = New System.Drawing.Point(422, 19)
            Me.chkTodosClientes.Name = "chkTodosClientes"
            Me.chkTodosClientes.Size = New System.Drawing.Size(66, 15)
            Me.chkTodosClientes.TabIndex = 22
            Me.chkTodosClientes.Text = "Todos"
            '
            'lblCustomer
            '
            Me.lblCustomer.Location = New System.Drawing.Point(184, 17)
            Me.lblCustomer.Name = "lblCustomer"
            Me.lblCustomer.Size = New System.Drawing.Size(232, 15)
            Me.lblCustomer.TabIndex = 21
            '
            'txtCustomer
            '
            Me.txtCustomer.Location = New System.Drawing.Point(8, 15)
            Me.txtCustomer.Name = "txtCustomer"
            Me.txtCustomer.Size = New System.Drawing.Size(128, 20)
            Me.txtCustomer.TabIndex = 20
            '
            'cmdCustomerSearch
            '
            Me.cmdCustomerSearch.Location = New System.Drawing.Point(144, 13)
            Me.cmdCustomerSearch.Name = "cmdCustomerSearch"
            Me.cmdCustomerSearch.Size = New System.Drawing.Size(32, 22)
            Me.cmdCustomerSearch.TabIndex = 19
            Me.cmdCustomerSearch.Text = "..."
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.cboVendedor)
            Me.GroupBox1.Controls.Add(Me.chkAllVendedor)
            Me.GroupBox1.Location = New System.Drawing.Point(8, 151)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(264, 45)
            Me.GroupBox1.TabIndex = 16
            Me.GroupBox1.TabStop = False
            Me.GroupBox1.Text = "Vendedor"
            '
            'cboVendedor
            '
            Me.cboVendedor.Enabled = False
            Me.cboVendedor.Location = New System.Drawing.Point(8, 15)
            Me.cboVendedor.Name = "cboVendedor"
            Me.cboVendedor.Size = New System.Drawing.Size(176, 21)
            Me.cboVendedor.TabIndex = 2
            '
            'chkAllVendedor
            '
            Me.chkAllVendedor.Checked = True
            Me.chkAllVendedor.CheckState = System.Windows.Forms.CheckState.Checked
            Me.chkAllVendedor.Location = New System.Drawing.Point(192, 15)
            Me.chkAllVendedor.Name = "chkAllVendedor"
            Me.chkAllVendedor.Size = New System.Drawing.Size(64, 22)
            Me.chkAllVendedor.TabIndex = 1
            Me.chkAllVendedor.Text = "Todos"
            '
            'grpThirdParty
            '
            Me.grpThirdParty.Controls.Add(Me.optDocumento)
            Me.grpThirdParty.Controls.Add(Me.optAlfabetico)
            Me.grpThirdParty.Location = New System.Drawing.Point(278, 151)
            Me.grpThirdParty.Name = "grpThirdParty"
            Me.grpThirdParty.Size = New System.Drawing.Size(224, 45)
            Me.grpThirdParty.TabIndex = 14
            Me.grpThirdParty.TabStop = False
            Me.grpThirdParty.Text = "Orden"
            '
            'optDocumento
            '
            Me.optDocumento.Location = New System.Drawing.Point(105, 18)
            Me.optDocumento.Name = "optDocumento"
            Me.optDocumento.Size = New System.Drawing.Size(113, 15)
            Me.optDocumento.TabIndex = 24
            Me.optDocumento.Text = "Por Documento"
            '
            'optAlfabetico
            '
            Me.optAlfabetico.Checked = True
            Me.optAlfabetico.Location = New System.Drawing.Point(8, 17)
            Me.optAlfabetico.Name = "optAlfabetico"
            Me.optAlfabetico.Size = New System.Drawing.Size(80, 15)
            Me.optAlfabetico.TabIndex = 23
            Me.optAlfabetico.TabStop = True
            Me.optAlfabetico.Text = "Alfabetico"
            '
            'GroupBox4
            '
            Me.GroupBox4.Controls.Add(Me.chkAllZona)
            Me.GroupBox4.Controls.Add(Me.cboZona)
            Me.GroupBox4.Location = New System.Drawing.Point(278, 105)
            Me.GroupBox4.Name = "GroupBox4"
            Me.GroupBox4.Size = New System.Drawing.Size(224, 45)
            Me.GroupBox4.TabIndex = 9
            Me.GroupBox4.TabStop = False
            Me.GroupBox4.Text = "Zonas"
            '
            'chkAllZona
            '
            Me.chkAllZona.Checked = True
            Me.chkAllZona.CheckState = System.Windows.Forms.CheckState.Checked
            Me.chkAllZona.Location = New System.Drawing.Point(152, 15)
            Me.chkAllZona.Name = "chkAllZona"
            Me.chkAllZona.Size = New System.Drawing.Size(64, 22)
            Me.chkAllZona.TabIndex = 1
            Me.chkAllZona.Text = "Todas"
            '
            'cboZona
            '
            Me.cboZona.Enabled = False
            Me.cboZona.Location = New System.Drawing.Point(8, 15)
            Me.cboZona.Name = "cboZona"
            Me.cboZona.Size = New System.Drawing.Size(136, 21)
            Me.cboZona.TabIndex = 0
            '
            'GroupBox3
            '
            Me.GroupBox3.Controls.Add(Me.OptDateExpiration)
            Me.GroupBox3.Controls.Add(Me.OptInvoiceDate)
            Me.GroupBox3.Location = New System.Drawing.Point(8, 105)
            Me.GroupBox3.Name = "GroupBox3"
            Me.GroupBox3.Size = New System.Drawing.Size(264, 45)
            Me.GroupBox3.TabIndex = 8
            Me.GroupBox3.TabStop = False
            Me.GroupBox3.Text = "Analisis"
            '
            'OptDateExpiration
            '
            Me.OptDateExpiration.Location = New System.Drawing.Point(120, 15)
            Me.OptDateExpiration.Name = "OptDateExpiration"
            Me.OptDateExpiration.Size = New System.Drawing.Size(136, 22)
            Me.OptDateExpiration.TabIndex = 1
            Me.OptDateExpiration.Text = "Fecha de Vencimiento"
            '
            'OptInvoiceDate
            '
            Me.OptInvoiceDate.Checked = True
            Me.OptInvoiceDate.Location = New System.Drawing.Point(8, 15)
            Me.OptInvoiceDate.Name = "OptInvoiceDate"
            Me.OptInvoiceDate.Size = New System.Drawing.Size(128, 22)
            Me.OptInvoiceDate.TabIndex = 0
            Me.OptInvoiceDate.TabStop = True
            Me.OptInvoiceDate.Text = "Fecha de Factura"
            '
            'GroupBox2
            '
            Me.GroupBox2.Controls.Add(Me.OptResum)
            Me.GroupBox2.Controls.Add(Me.OptDeteils)
            Me.GroupBox2.Location = New System.Drawing.Point(278, 7)
            Me.GroupBox2.Name = "GroupBox2"
            Me.GroupBox2.Size = New System.Drawing.Size(224, 97)
            Me.GroupBox2.TabIndex = 6
            Me.GroupBox2.TabStop = False
            Me.GroupBox2.Text = "Tipo "
            '
            'OptResum
            '
            Me.OptResum.Checked = True
            Me.OptResum.Location = New System.Drawing.Point(32, 37)
            Me.OptResum.Name = "OptResum"
            Me.OptResum.Size = New System.Drawing.Size(80, 15)
            Me.OptResum.TabIndex = 1
            Me.OptResum.TabStop = True
            Me.OptResum.Text = "Resumido"
            '
            'OptDeteils
            '
            Me.OptDeteils.Location = New System.Drawing.Point(128, 37)
            Me.OptDeteils.Name = "OptDeteils"
            Me.OptDeteils.Size = New System.Drawing.Size(90, 15)
            Me.OptDeteils.TabIndex = 0
            Me.OptDeteils.Text = "Detallado"
            '
            'grpTravelAgencyBranch
            '
            Me.grpTravelAgencyBranch.Controls.Add(Me.chkAllBranch)
            Me.grpTravelAgencyBranch.Controls.Add(Me.cboListTravelAgencyBranch)
            Me.grpTravelAgencyBranch.Location = New System.Drawing.Point(8, 244)
            Me.grpTravelAgencyBranch.Name = "grpTravelAgencyBranch"
            Me.grpTravelAgencyBranch.Size = New System.Drawing.Size(494, 45)
            Me.grpTravelAgencyBranch.TabIndex = 13
            Me.grpTravelAgencyBranch.TabStop = False
            Me.grpTravelAgencyBranch.Text = "Sucursales"
            '
            'chkAllBranch
            '
            Me.chkAllBranch.Checked = True
            Me.chkAllBranch.CheckState = System.Windows.Forms.CheckState.Checked
            Me.chkAllBranch.Location = New System.Drawing.Point(424, 17)
            Me.chkAllBranch.Name = "chkAllBranch"
            Me.chkAllBranch.Size = New System.Drawing.Size(64, 20)
            Me.chkAllBranch.TabIndex = 1
            Me.chkAllBranch.Text = "Todas"
            '
            'cboListTravelAgencyBranch
            '
            Me.cboListTravelAgencyBranch.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboListTravelAgencyBranch.Enabled = False
            Me.cboListTravelAgencyBranch.Location = New System.Drawing.Point(8, 15)
            Me.cboListTravelAgencyBranch.Name = "cboListTravelAgencyBranch"
            Me.cboListTravelAgencyBranch.Size = New System.Drawing.Size(408, 21)
            Me.cboListTravelAgencyBranch.TabIndex = 0
            '
            'BttnAceptar
            '
            Me.BttnAceptar.Location = New System.Drawing.Point(422, 408)
            Me.BttnAceptar.Name = "BttnAceptar"
            Me.BttnAceptar.Size = New System.Drawing.Size(75, 21)
            Me.BttnAceptar.TabIndex = 14
            Me.BttnAceptar.Text = "Aceptar"
            '
            'FrmRptCarteraByCentroCosto
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.BttnAceptar)
            Me.Controls.Add(Me.grdCortDate)
            Me.Name = "FrmRptCarteraByCentroCosto"
            Me.Size = New System.Drawing.Size(514, 433)
            Me.Controls.SetChildIndex(Me.grdCortDate, 0)
            Me.Controls.SetChildIndex(Me.BttnAceptar, 0)
            Me.grdCortDate.ResumeLayout(False)
            Me.gbPeriodo.ResumeLayout(False)
            Me.grbCentroCosto.ResumeLayout(False)
            Me.grbClientes.ResumeLayout(False)
            Me.grbClientes.PerformLayout()
            Me.GroupBox1.ResumeLayout(False)
            Me.grpThirdParty.ResumeLayout(False)
            Me.GroupBox4.ResumeLayout(False)
            Me.GroupBox3.ResumeLayout(False)
            Me.GroupBox2.ResumeLayout(False)
            Me.grpTravelAgencyBranch.ResumeLayout(False)
            Me.ResumeLayout(False)

        End Sub

#End Region

        Private Sub FrmRptCarteraByCentroCosto_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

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

            Dim dsTravelAgencyBranches As New DataSet
            Dim tblBranches As New DataTable("Branches")
            tblBranches.Columns.Add("ID", System.Type.GetType("System.Int32"))
            tblBranches.Columns.Add("Name", System.Type.GetType("System.String"))
            dsTravelAgencyBranches.Tables.Add(tblBranches)
            Dim dsCopy As DataSet = dsTravelAgencyBranches.Clone()

            Dim objOficce As Object

            For Each objOficce In gcolTravelAgencyBranches

                Dim drNewRow As DataRow =
                    dsTravelAgencyBranches.Tables("Branches").NewRow

                drNewRow("ID") = objOficce.ID
                drNewRow("Name") = objOficce.Name
                dsTravelAgencyBranches.Tables("Branches").Rows.Add(drNewRow)

                Dim drNewRow1 As DataRow =
                                dsCopy.Tables("Branches").NewRow

                drNewRow1("ID") = objOficce.ID
                drNewRow1("Name") = objOficce.Name
                dsCopy.Tables("Branches").Rows.Add(drNewRow1)

            Next
            objOficce = Nothing

            Me.cboListTravelAgencyBranch.DataSource = dsTravelAgencyBranches.Tables(0)
            Me.cboListTravelAgencyBranch.DisplayMember = "Name"
            Me.cboListTravelAgencyBranch.ValueMember = "ID"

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

            ''''''''''''''''''''''''''''''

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
        Private Sub CargarCentrosCostoClientes()
            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.SPName = "sp_ListCustomersCenterCost"

            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            objParameters = New Collection

            Dim strCustomer As String

            If Me.chkTodosCentroCosto.Checked Then ' todos los centros de costo
                strCustomer = 0
            Else    ' los clientes de una sucursal
                strCustomer = Me.txtCustomer.Text
            End If

            AddParameter("@strCustomerID", DbType.String, strCustomer, ParameterDirection.Input)


            If objDatabase.ExecuteSP(objParameters) Then

                Dim dsCenCosCliente As New DataSet
                dsCenCosCliente = objDatabase.Dataset

                Me.cmbCentroCosto.DataSource = dsCenCosCliente.Tables(0)
                Me.cmbCentroCosto.DisplayMember = "Name"
                Me.cmbCentroCosto.ValueMember = "ID"


            Else

                Throw New System.Exception(objDatabase.ErrorNumber.ToString +
                    " " + objDatabase.ErrorDescription)

            End If

            objDatabase = Nothing
        End Sub

        Private Sub BttnAceptar_Click1(ByVal sender As Object, ByVal e As System.EventArgs) Handles BttnAceptar.Click

            Dim intBranch As Integer
            Dim intDetallado As Integer
            Dim intVendedor As Integer
            Dim strVendedor As String
            Dim intFechaFactura As Integer
            Dim intZona As Integer
            Dim strZona As String
            Dim intOrden As Integer
            Dim strCliente As String
            Dim intCliente As Integer
            Dim strCenCos As String
            Dim intCenCos As Integer

            If Me.rbFechaCorte.Checked Then

                If Me.chkAllBranch.Checked Then
                    intBranch = 0
                Else
                    intBranch = Me.cboListTravelAgencyBranch.SelectedValue
                End If

                If Me.OptDeteils.Checked Then
                    intDetallado = 1
                Else
                    intDetallado = 0
                End If

                If Me.chkAllVendedor.Checked Then
                    intVendedor = 0
                    strVendedor = ""
                Else
                    intVendedor = Me.cboVendedor.SelectedValue
                    strVendedor = Me.cboVendedor.Text
                End If

                If Me.chkTodosCentroCosto.Checked Then
                    intCenCos = 0
                    strCenCos = ""
                Else
                    intCenCos = Me.cmbCentroCosto.SelectedValue
                    strCenCos = Me.cmbCentroCosto.Text
                End If

                If Me.OptInvoiceDate.Checked Then
                    intFechaFactura = 1
                Else
                    intFechaFactura = 0
                End If

                If Me.chkAllZona.Checked Then
                    intZona = 0
                    strZona = ""
                Else
                    intZona = Me.cboZona.SelectedValue
                    strZona = "Zona: " & Me.cboZona.Text
                End If

                If Me.optAlfabetico.Checked = True Then
                    intOrden = 1 'Alfabetico
                Else
                    intOrden = 0 'Por Cedula
                End If

                If Me.chkTodosClientes.Checked Then
                    strCliente = ""
                Else
                    strCliente = Me.txtCustomer.Text
                End If


                'PENDIENTE DEFINIR
                Dim intVenta As Integer
                intVenta = Me.Tipo    ' 0 ventas, 1 es ctas por pagar

                Dim objDatabase As New DataBaseCompV2.clsDbOperation

                objDatabase.SPName = "sp_CarteraCentrosCosto"
                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
                objParameters = New Collection

                AddParameter("@intTravelAgencyID", DbType.Int32, gintTravelAgencyID, ParameterDirection.Input)
                AddParameter("@intBranchID", DbType.Int32, intBranch, ParameterDirection.Input)
                AddParameter("@intDetallado", DbType.Int32, intDetallado, ParameterDirection.Input)
                AddParameter("@intVendedor", DbType.Int32, intVendedor, ParameterDirection.Input)
                AddParameter("@intFechaFactura", DbType.Int32, intFechaFactura, ParameterDirection.Input)
                AddParameter("@intZona", DbType.Int32, intZona, ParameterDirection.Input)
                AddParameter("@intCustomerType", DbType.Int32, 1, ParameterDirection.Input)
                AddParameter("@intOrden", DbType.Int32, intOrden, ParameterDirection.Input)
                AddParameter("@datCorte", DbType.DateTime, Me.dtDateCorte.Value, ParameterDirection.Input)
                AddParameter("@intNumDecimals", DbType.Int32, gintDecimalPrecision, ParameterDirection.Input)
                AddParameter("@intVenta", DbType.Int32, intVenta, ParameterDirection.Input)
                AddParameter("@strVendedor", DbType.String, strVendedor, ParameterDirection.Input)
                AddParameter("@strNomAgencia", DbType.String,
                "                                                           ", ParameterDirection.InputOutput)
                AddParameter("@strCustomer", DbType.String, strCliente, ParameterDirection.Input)
                AddParameter("@intCostCenter", DbType.String, intCenCos, ParameterDirection.Input)

                If objDatabase.ExecuteSP(objParameters) Then

                    Dim dsAuxiliar As DataSet
                    dsAuxiliar = objDatabase.Dataset

                    Dim rptReport As New Integra_Report.Integra_report.ReportDocument
                    Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table
                    Dim MyTable As CrystalDecisions.CrystalReports.Engine.Table

                    Dim myLogin As CrystalDecisions.Shared.TableLogOnInfo


                    If intDetallado = 1 Then

                        rptReport.Load(
                            Directory.GetCurrentDirectory().ToString() & "\Reports" & "\AnalisisOfPortfolio\rptCarteraCentroCostoDetallado.rpt")

                    Else
                        rptReport.Load(
                            Directory.GetCurrentDirectory().ToString() & "\Reports" & "\AnalisisOfPortfolio\rptCarteraCentroCostoResumido.rpt")
                    End If

                    tbCurrent = rptReport.Database.Tables(0)
                    tbCurrent.SetDataSource(dsAuxiliar.Tables(0))

                    For Each MyTable In rptReport.Database.Tables

                        myLogin = MyTable.LogOnInfo
                        myLogin.ConnectionInfo.Password = gstrDBPassword
                        myLogin.ConnectionInfo.UserID = gstrDBUser
                        myLogin.ConnectionInfo.DatabaseName = gstrDBName 'Si se quiere colocar el nombre de la base de datos
                        myLogin.ConnectionInfo.ServerName = gstrDBServerName  'Si se quiere colocar el nombre del servidor 
                        MyTable.ApplyLogOnInfo(myLogin)
                    Next


                    rptReport.SetParameterValue("Agencia", objParameters.Item(13).value())
                    rptReport.SetParameterValue("sZona", strZona)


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
            Else
                ReportByInitEnd()
            End If

        End Sub

        Private Sub chkAllBranch_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAllBranch.CheckedChanged

            If Me.chkAllBranch.Checked Then
                Me.cboListTravelAgencyBranch.Enabled = False
            Else
                Me.cboListTravelAgencyBranch.Enabled = True
                Me.cboListTravelAgencyBranch.Refresh()
                'Call CargarClientes()
                Call CargarCentrosCostoClientes()
            End If

        End Sub
        Private Sub chkTodosClientes_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)

        End Sub
        Private Sub cmdCustomerSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdCustomerSearch.Click
            ShowCustomerSearchForm()
            If Me.chkTodosClientes.Checked Then
                Me.chkTodosClientes.Checked = False
            End If
        End Sub
        Private Sub ShowCustomerSearchForm()
            mobjThridParty = New ThirdParties.clsThirdParties

            Dim objfrmSearchT As frmCustomerSearchc
            objfrmSearchT = New frmCustomerSearchc

            objfrmSearchT.objThirdParty = mobjThridParty

            objfrmSearchT.ThirdPartyTypeID = 0

            objfrmSearchT.ShowDialog()

            Me.txtCustomer.Text = mobjThridParty.DocumentNumber
            Me.lblCustomer.Text = IIf(mobjThridParty.DocumentTypeID <> 4, mobjThridParty.LastName & " " &
                mobjThridParty.FirstName, mobjThridParty.FirstName)

            mobjThridParty = Nothing
            objfrmSearchT = Nothing
        End Sub

        Private Sub chkTodosCentroCosto_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkTodosCentroCosto.CheckedChanged
            If Me.chkTodosCentroCosto.Checked Then
                Me.cmbCentroCosto.Enabled = False
                Me.cmbCentroCosto.Text = ""
            Else
                Me.cmbCentroCosto.Enabled = True
                Call CargarCentrosCostoClientes()
            End If
        End Sub

        Private Sub txtCustomer_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtCustomer.TextChanged
            Call CargarCentrosCostoClientes()
        End Sub

        Private Sub chkTodosClientes_CheckedChanged_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkTodosClientes.CheckedChanged
            If Me.chkTodosClientes.Checked Then
                Me.lblCustomer.Text = ""
                Me.txtCustomer.Text = ""
                Me.txtCustomer.Enabled = False
                Me.txtCustomer.Text = ""
            Else
                Me.txtCustomer.Enabled = True
                Me.txtCustomer.Focus()

            End If

        End Sub

        Private Sub txtCustomer_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtCustomer.Leave
            If Len(txtCustomer.Text) > 2 Then
                objCustomer = New Customer.clsCustomer
                Try


                    With objCustomer

                        .UdlFileName = gstrBackOfficeUDLName
                        .ThirdParty.TravelAgencyBranchID = gintTravelAgencyBranchID
                        ' .ThirdParty.ThirdPartyTypeID = 1
                        .ThirdParty.DocumentNumber = txtCustomer.Text
                        .ThirdParty.FirstName = "%"
                        .ThirdParty.LastName = "%"
                        .Load()

                        If Not objCustomer.Enabled Then
                            MessageBox.Show("Cliente no se encuentra habilitado", "Cliente inactivo", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                            objCustomer = Nothing
                            Exit Sub
                        End If
                        PopulateCustomer()
                    End With
                Catch ex As Exception
                    objCustomer = Nothing
                    ShowCustomerSearchForm()
                End Try
            End If
        End Sub
        Private Function PopulateCustomer()
            Me.lblCustomer.Text = objCustomer.ThirdParty.FirstName
        End Function
        Private Sub ReportByInitEnd()

            Dim intBranch As Integer
            Dim intDetallado As Integer
            Dim intVendedor As Integer
            Dim strVendedor As String
            Dim intFechaFactura As Integer
            Dim intZona As Integer
            Dim strZona As String
            Dim intOrden As Integer
            Dim strCliente As String
            Dim intCliente As Integer
            Dim strCenCos As String
            Dim intCenCos As Integer

            If Me.chkAllBranch.Checked Then
                intBranch = 0
            Else
                intBranch = Me.cboListTravelAgencyBranch.SelectedValue
            End If

            If Me.OptDeteils.Checked Then
                intDetallado = 1
            Else
                intDetallado = 0
            End If

            If Me.chkAllVendedor.Checked Then
                intVendedor = 0
                strVendedor = ""
            Else
                intVendedor = Me.cboVendedor.SelectedValue
                strVendedor = Me.cboVendedor.Text
            End If

            If Me.chkTodosCentroCosto.Checked Then
                intCenCos = 0
                strCenCos = ""
            Else
                intCenCos = Me.cmbCentroCosto.SelectedValue
                strCenCos = Me.cmbCentroCosto.Text
            End If

            If Me.OptInvoiceDate.Checked Then
                intFechaFactura = 1
            Else
                intFechaFactura = 0
            End If

            If Me.chkAllZona.Checked Then
                intZona = 0
                strZona = ""
            Else
                intZona = Me.cboZona.SelectedValue
                strZona = "Zona: " & Me.cboZona.Text
            End If

            If Me.optAlfabetico.Checked = True Then
                intOrden = 1 'Alfabetico
            Else
                intOrden = 0 'Por Cedula
            End If

            If Me.chkTodosClientes.Checked Then
                strCliente = ""
            Else
                strCliente = Me.txtCustomer.Text
            End If


            'PENDIENTE DEFINIR
            Dim intVenta As Integer
            intVenta = Me.Tipo    ' 0 ventas, 1 es ctas por pagar

            Dim objDatabase As New DataBaseCompV2.clsDbOperation

            objDatabase.SPName = "sp_CarteraCentrosCostoInitEnd"
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            objParameters = New Collection

            AddParameter("@intTravelAgencyID", DbType.Int32, gintTravelAgencyID, ParameterDirection.Input)
            AddParameter("@intBranchID", DbType.Int32, intBranch, ParameterDirection.Input)
            AddParameter("@intDetallado", DbType.Int32, intDetallado, ParameterDirection.Input)
            AddParameter("@intVendedor", DbType.Int32, intVendedor, ParameterDirection.Input)
            AddParameter("@intFechaFactura", DbType.Int32, intFechaFactura, ParameterDirection.Input)
            AddParameter("@intZona", DbType.Int32, intZona, ParameterDirection.Input)
            AddParameter("@intCustomerType", DbType.Int32, 1, ParameterDirection.Input)
            AddParameter("@intOrden", DbType.Int32, intOrden, ParameterDirection.Input)
            AddParameter("@initDate", DbType.DateTime, Me.dtpInit.Value, ParameterDirection.Input)
            AddParameter("@endDate", DbType.DateTime, Me.dtpEnd.Value, ParameterDirection.Input)
            AddParameter("@intNumDecimals", DbType.Int32, gintDecimalPrecision, ParameterDirection.Input)
            AddParameter("@intVenta", DbType.Int32, intVenta, ParameterDirection.Input)
            AddParameter("@strVendedor", DbType.String, strVendedor, ParameterDirection.Input)
            AddParameter("@strNomAgencia", DbType.String,
            "                                                           ", ParameterDirection.InputOutput)
            AddParameter("@strCustomer", DbType.String, strCliente, ParameterDirection.Input)
            AddParameter("@intCostCenter", DbType.String, intCenCos, ParameterDirection.Input)

            If objDatabase.ExecuteSP(objParameters) Then

                Dim dsAuxiliar As DataSet
                dsAuxiliar = objDatabase.Dataset

                Dim rptReport As New Integra_Report.Integra_report.ReportDocument
                Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table
                Dim MyTable As CrystalDecisions.CrystalReports.Engine.Table

                Dim myLogin As CrystalDecisions.Shared.TableLogOnInfo


                If intDetallado = 1 Then

                    rptReport.Load(
                        Directory.GetCurrentDirectory().ToString() & "\Reports" & "\AnalisisOfPortfolio\rptCarteraCentroCostoDetalladoIE.rpt")

                Else
                    rptReport.Load(
                        Directory.GetCurrentDirectory().ToString() & "\Reports" & "\AnalisisOfPortfolio\rptCarteraCentroCostoResumidoIE.rpt")
                End If

                tbCurrent = rptReport.Database.Tables(0)
                tbCurrent.SetDataSource(dsAuxiliar.Tables(0))

                For Each MyTable In rptReport.Database.Tables

                    myLogin = MyTable.LogOnInfo
                    myLogin.ConnectionInfo.Password = gstrDBPassword
                    myLogin.ConnectionInfo.UserID = gstrDBUser
                    myLogin.ConnectionInfo.DatabaseName = gstrDBName 'Si se quiere colocar el nombre de la base de datos
                    myLogin.ConnectionInfo.ServerName = gstrDBServerName  'Si se quiere colocar el nombre del servidor 
                    MyTable.ApplyLogOnInfo(myLogin)
                Next


                rptReport.SetParameterValue("Agencia", objParameters.Item(13).value())
                rptReport.SetParameterValue("sZona", strZona)
                rptReport.SetParameterValue("FechaInicial", Me.dtpInit.Value)
                rptReport.SetParameterValue("FechaFinal", Me.dtpEnd.Value)

                Dim objfrmReportView As frmReportView  'cambiar y abajo el report
                objfrmReportView = New frmReportView
                objfrmReportView.Tittle = Me.Tittle
                objfrmReportView.Source = rptReport

                objfrmReportView.Show()
                objfrmReportView = Nothing

                dsAuxiliar = Nothing

            Else

                MsgBox("Error al generar el reporte " & _
                        objDatabase.ErrorNumber.ToString & _
                        objDatabase.ErrorDescription)

            End If

            objDatabase = Nothing
        End Sub

        Private Sub rbFechaCorte_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rbFechaCorte.CheckedChanged
            If Me.rbFechaCorte.Checked Then
                Me.dtpInit.Enabled = False
                Me.dtpEnd.Enabled = False
                Me.dtDateCorte.Enabled = True
            Else
                Me.dtDateCorte.Enabled = False
                Me.dtpInit.Enabled = True
                Me.dtpEnd.Enabled = True
            End If
        End Sub
    End Class
End Namespace

