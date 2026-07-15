Imports CrystalDecisions.CrystalReports.Engine
Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports Billing_IO.Billing_IO
Namespace Reports
    Public Class frmChangeCommission
        Inherits IntegraMenuUserC.ucIntegraBase
        Private frmPrim As frmMain
        Private objParameters As Collection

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
        Friend WithEvents Label5 As IntegraMenuUserC.uscLabel
        Friend WithEvents grbtTransaction As System.Windows.Forms.GroupBox
        Friend WithEvents grbPeriod As System.Windows.Forms.GroupBox
        Friend WithEvents lblFinal As IntegraMenuUserC.uscLabel
        Friend WithEvents lblInitial As IntegraMenuUserC.uscLabel
        Friend WithEvents dtpInitialDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents dtpFinalDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents cmdAccept As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cboAereo As System.Windows.Forms.ComboBox
        Friend WithEvents grbOption As System.Windows.Forms.GroupBox
        Friend WithEvents Label4 As IntegraMenuUserC.uscLabel
        Friend WithEvents GroupBox4 As System.Windows.Forms.GroupBox
        Friend WithEvents cboStockSpecial As System.Windows.Forms.ComboBox
        Friend WithEvents Label3 As IntegraMenuUserC.uscLabel
        Friend WithEvents chkAllStock As System.Windows.Forms.CheckBox
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents CheckBox1 As System.Windows.Forms.CheckBox
        Friend WithEvents Label1 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtDepartureAirport As System.Windows.Forms.TextBox
        Friend WithEvents city1 As System.Windows.Forms.TextBox
        Friend WithEvents city2 As System.Windows.Forms.TextBox
        Friend WithEvents city3 As System.Windows.Forms.TextBox
        Friend WithEvents city4 As System.Windows.Forms.TextBox
        Friend WithEvents cboProducto As System.Windows.Forms.ComboBox
        Friend WithEvents txtPorcentaje As System.Windows.Forms.TextBox
        Friend WithEvents txtNeto As System.Windows.Forms.TextBox
        Friend WithEvents Label2 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label6 As IntegraMenuUserC.uscLabel
        Friend WithEvents chkCambiaAgencia As System.Windows.Forms.CheckBox
        Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents Label7 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label8 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtVendedor As System.Windows.Forms.TextBox
        Friend WithEvents txtTKTador As System.Windows.Forms.TextBox
        Friend WithEvents chkVendedor As System.Windows.Forms.CheckBox
        Friend WithEvents chkTKTAdor As System.Windows.Forms.CheckBox
        Friend WithEvents cboVendedor As System.Windows.Forms.ComboBox
        Friend WithEvents cboTktador As System.Windows.Forms.ComboBox
        Friend WithEvents chkFueraPais As System.Windows.Forms.CheckBox
        Friend WithEvents Label9 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label10 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label11 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label12 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label13 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label14 As IntegraMenuUserC.uscLabel
        Friend WithEvents GroupBox5 As System.Windows.Forms.GroupBox
        Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
        Friend WithEvents chkCambiaAgencia1 As System.Windows.Forms.CheckBox
        Friend WithEvents txtNeto1 As System.Windows.Forms.TextBox
        Friend WithEvents txtPorcentaje1 As System.Windows.Forms.TextBox
        Friend WithEvents chkCambiaAgencia2 As System.Windows.Forms.CheckBox
        Friend WithEvents txtNeto2 As System.Windows.Forms.TextBox
        Friend WithEvents txtPorcentaje2 As System.Windows.Forms.TextBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmChangeCommission))
        Me.grbtTransaction = New System.Windows.Forms.GroupBox()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.chkFueraPais = New System.Windows.Forms.CheckBox()
        Me.cboTktador = New System.Windows.Forms.ComboBox()
        Me.cboVendedor = New System.Windows.Forms.ComboBox()
        Me.chkVendedor = New System.Windows.Forms.CheckBox()
        Me.chkTKTAdor = New System.Windows.Forms.CheckBox()
        Me.txtTKTador = New System.Windows.Forms.TextBox()
        Me.txtVendedor = New System.Windows.Forms.TextBox()
        Me.Label8 = New IntegraMenuUserC.uscLabel()
        Me.Label7 = New IntegraMenuUserC.uscLabel()
        Me.grbPeriod = New System.Windows.Forms.GroupBox()
        Me.lblInitial = New IntegraMenuUserC.uscLabel()
        Me.lblFinal = New IntegraMenuUserC.uscLabel()
        Me.dtpFinalDate = New System.Windows.Forms.DateTimePicker()
        Me.dtpInitialDate = New System.Windows.Forms.DateTimePicker()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.city4 = New System.Windows.Forms.TextBox()
        Me.city3 = New System.Windows.Forms.TextBox()
        Me.city2 = New System.Windows.Forms.TextBox()
        Me.city1 = New System.Windows.Forms.TextBox()
        Me.txtDepartureAirport = New System.Windows.Forms.TextBox()
        Me.CheckBox1 = New System.Windows.Forms.CheckBox()
        Me.Label1 = New IntegraMenuUserC.uscLabel()
        Me.GroupBox4 = New System.Windows.Forms.GroupBox()
        Me.chkAllStock = New System.Windows.Forms.CheckBox()
        Me.cboStockSpecial = New System.Windows.Forms.ComboBox()
        Me.Label3 = New IntegraMenuUserC.uscLabel()
        Me.grbOption = New System.Windows.Forms.GroupBox()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.Label14 = New IntegraMenuUserC.uscLabel()
        Me.GroupBox5 = New System.Windows.Forms.GroupBox()
        Me.Label13 = New IntegraMenuUserC.uscLabel()
        Me.chkCambiaAgencia2 = New System.Windows.Forms.CheckBox()
        Me.Label11 = New IntegraMenuUserC.uscLabel()
        Me.Label12 = New IntegraMenuUserC.uscLabel()
        Me.txtNeto2 = New System.Windows.Forms.TextBox()
        Me.txtPorcentaje2 = New System.Windows.Forms.TextBox()
        Me.chkCambiaAgencia1 = New System.Windows.Forms.CheckBox()
        Me.Label9 = New IntegraMenuUserC.uscLabel()
        Me.Label10 = New IntegraMenuUserC.uscLabel()
        Me.txtNeto1 = New System.Windows.Forms.TextBox()
        Me.txtPorcentaje1 = New System.Windows.Forms.TextBox()
        Me.chkCambiaAgencia = New System.Windows.Forms.CheckBox()
        Me.Label6 = New IntegraMenuUserC.uscLabel()
        Me.Label2 = New IntegraMenuUserC.uscLabel()
        Me.txtNeto = New System.Windows.Forms.TextBox()
        Me.txtPorcentaje = New System.Windows.Forms.TextBox()
        Me.Label5 = New IntegraMenuUserC.uscLabel()
        Me.cboAereo = New System.Windows.Forms.ComboBox()
        Me.Label4 = New IntegraMenuUserC.uscLabel()
        Me.cboProducto = New System.Windows.Forms.ComboBox()
        Me.cmdAccept = New IntegraMenuUserC.uscIntegraBoton()
        Me.grbtTransaction.SuspendLayout
        Me.GroupBox2.SuspendLayout
        Me.grbPeriod.SuspendLayout
        Me.GroupBox1.SuspendLayout
        Me.GroupBox4.SuspendLayout
        Me.grbOption.SuspendLayout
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
        'grbtTransaction
        '
        Me.grbtTransaction.Controls.Add(Me.GroupBox2)
        Me.grbtTransaction.Controls.Add(Me.grbPeriod)
        Me.grbtTransaction.Controls.Add(Me.GroupBox1)
        Me.grbtTransaction.Controls.Add(Me.GroupBox4)
        Me.grbtTransaction.Controls.Add(Me.grbOption)
        Me.grbtTransaction.Controls.Add(Me.Label5)
        Me.grbtTransaction.Controls.Add(Me.cboAereo)
        Me.grbtTransaction.Controls.Add(Me.Label4)
        Me.grbtTransaction.Controls.Add(Me.cboProducto)
        Me.grbtTransaction.Location = New System.Drawing.Point(7, 146)
        Me.grbtTransaction.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.grbtTransaction.Name = "grbtTransaction"
        Me.grbtTransaction.Padding = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.grbtTransaction.Size = New System.Drawing.Size(1070, 836)
        Me.grbtTransaction.TabIndex = 1
        Me.grbtTransaction.TabStop = false
        Me.grbtTransaction.Text = "Selección de Criterios"
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.chkFueraPais)
        Me.GroupBox2.Controls.Add(Me.cboTktador)
        Me.GroupBox2.Controls.Add(Me.cboVendedor)
        Me.GroupBox2.Controls.Add(Me.chkVendedor)
        Me.GroupBox2.Controls.Add(Me.chkTKTAdor)
        Me.GroupBox2.Controls.Add(Me.txtTKTador)
        Me.GroupBox2.Controls.Add(Me.txtVendedor)
        Me.GroupBox2.Controls.Add(Me.Label8)
        Me.GroupBox2.Controls.Add(Me.Label7)
        Me.GroupBox2.Location = New System.Drawing.Point(26, 594)
        Me.GroupBox2.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Padding = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.GroupBox2.Size = New System.Drawing.Size(1023, 216)
        Me.GroupBox2.TabIndex = 16
        Me.GroupBox2.TabStop = false
        Me.GroupBox2.Text = "Empleados"
        '
        'chkFueraPais
        '
        Me.chkFueraPais.Location = New System.Drawing.Point(87, 134)
        Me.chkFueraPais.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.chkFueraPais.Name = "chkFueraPais"
        Me.chkFueraPais.Size = New System.Drawing.Size(867, 74)
        Me.chkFueraPais.TabIndex = 8
        Me.chkFueraPais.Text = "Cambio de Comisiones cuando el primer trayecto es fuera del país"
        '
        'cboTktador
        '
        Me.cboTktador.DropDownWidth = 200
        Me.cboTktador.Enabled = false
        Me.cboTktador.Location = New System.Drawing.Point(572, 86)
        Me.cboTktador.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.cboTktador.Name = "cboTktador"
        Me.cboTktador.Size = New System.Drawing.Size(420, 34)
        Me.cboTktador.TabIndex = 7
        '
        'cboVendedor
        '
        Me.cboVendedor.DropDownWidth = 200
        Me.cboVendedor.Enabled = false
        Me.cboVendedor.Location = New System.Drawing.Point(87, 86)
        Me.cboVendedor.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.cboVendedor.Name = "cboVendedor"
        Me.cboVendedor.Size = New System.Drawing.Size(359, 34)
        Me.cboVendedor.TabIndex = 6
        '
        'chkVendedor
        '
        Me.chkVendedor.Location = New System.Drawing.Point(316, 28)
        Me.chkVendedor.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.chkVendedor.Name = "chkVendedor"
        Me.chkVendedor.Size = New System.Drawing.Size(156, 44)
        Me.chkVendedor.TabIndex = 5
        Me.chkVendedor.Text = "Vendedor"
        '
        'chkTKTAdor
        '
        Me.chkTKTAdor.Location = New System.Drawing.Point(815, 28)
        Me.chkTKTAdor.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.chkTKTAdor.Name = "chkTKTAdor"
        Me.chkTKTAdor.Size = New System.Drawing.Size(139, 44)
        Me.chkTKTAdor.TabIndex = 4
        Me.chkTKTAdor.Text = "Tktador"
        '
        'txtTKTador
        '
        Me.txtTKTador.Enabled = false
        Me.txtTKTador.Location = New System.Drawing.Point(572, 30)
        Me.txtTKTador.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.txtTKTador.Name = "txtTKTador"
        Me.txtTKTador.Size = New System.Drawing.Size(212, 32)
        Me.txtTKTador.TabIndex = 3
        '
        'txtVendedor
        '
        Me.txtVendedor.Enabled = false
        Me.txtVendedor.Location = New System.Drawing.Point(87, 30)
        Me.txtVendedor.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.txtVendedor.Name = "txtVendedor"
        Me.txtVendedor.Size = New System.Drawing.Size(212, 32)
        Me.txtVendedor.TabIndex = 2
        '
        'Label8
        '
        Me.Label8.AutoSize = true
        Me.Label8.Location = New System.Drawing.Point(524, 36)
        Me.Label8.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(32, 26)
        Me.Label8.TabIndex = 1
        Me.Label8.Text = "%"
        '
        'Label7
        '
        Me.Label7.AutoSize = true
        Me.Label7.Location = New System.Drawing.Point(39, 36)
        Me.Label7.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(32, 26)
        Me.Label7.TabIndex = 0
        Me.Label7.Text = "%"
        '
        'grbPeriod
        '
        Me.grbPeriod.Controls.Add(Me.lblInitial)
        Me.grbPeriod.Controls.Add(Me.lblFinal)
        Me.grbPeriod.Controls.Add(Me.dtpFinalDate)
        Me.grbPeriod.Controls.Add(Me.dtpInitialDate)
        Me.grbPeriod.Location = New System.Drawing.Point(26, 156)
        Me.grbPeriod.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.grbPeriod.Name = "grbPeriod"
        Me.grbPeriod.Padding = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.grbPeriod.Size = New System.Drawing.Size(1023, 104)
        Me.grbPeriod.TabIndex = 3
        Me.grbPeriod.TabStop = false
        Me.grbPeriod.Text = "Período de Ventas"
        '
        'lblInitial
        '
        Me.lblInitial.AutoSize = true
        Me.lblInitial.Location = New System.Drawing.Point(35, 44)
        Me.lblInitial.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.lblInitial.Name = "lblInitial"
        Me.lblInitial.Size = New System.Drawing.Size(75, 26)
        Me.lblInitial.TabIndex = 4
        Me.lblInitial.Text = "Desde"
        '
        'lblFinal
        '
        Me.lblFinal.AutoSize = true
        Me.lblFinal.Location = New System.Drawing.Point(520, 48)
        Me.lblFinal.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.lblFinal.Name = "lblFinal"
        Me.lblFinal.Size = New System.Drawing.Size(69, 26)
        Me.lblFinal.TabIndex = 3
        Me.lblFinal.Text = "Hasta"
        '
        'dtpFinalDate
        '
        Me.dtpFinalDate.CustomFormat = "dd/MM/yyyy"
        Me.dtpFinalDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpFinalDate.Location = New System.Drawing.Point(641, 44)
        Me.dtpFinalDate.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.dtpFinalDate.Name = "dtpFinalDate"
        Me.dtpFinalDate.Size = New System.Drawing.Size(186, 32)
        Me.dtpFinalDate.TabIndex = 1
        '
        'dtpInitialDate
        '
        Me.dtpInitialDate.CustomFormat = "dd/MM/yyyy"
        Me.dtpInitialDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpInitialDate.Location = New System.Drawing.Point(191, 44)
        Me.dtpInitialDate.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.dtpInitialDate.Name = "dtpInitialDate"
        Me.dtpInitialDate.Size = New System.Drawing.Size(186, 32)
        Me.dtpInitialDate.TabIndex = 0
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.city4)
        Me.GroupBox1.Controls.Add(Me.city3)
        Me.GroupBox1.Controls.Add(Me.city2)
        Me.GroupBox1.Controls.Add(Me.city1)
        Me.GroupBox1.Controls.Add(Me.txtDepartureAirport)
        Me.GroupBox1.Controls.Add(Me.CheckBox1)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Location = New System.Drawing.Point(26, 330)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.GroupBox1.Size = New System.Drawing.Size(1023, 74)
        Me.GroupBox1.TabIndex = 15
        Me.GroupBox1.TabStop = false
        '
        'city4
        '
        Me.city4.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.city4.Enabled = false
        Me.city4.Location = New System.Drawing.Point(711, 18)
        Me.city4.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.city4.MaxLength = 3
        Me.city4.Name = "city4"
        Me.city4.Size = New System.Drawing.Size(82, 32)
        Me.city4.TabIndex = 31
        '
        'city3
        '
        Me.city3.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.city3.Enabled = false
        Me.city3.Location = New System.Drawing.Point(607, 18)
        Me.city3.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.city3.MaxLength = 3
        Me.city3.Name = "city3"
        Me.city3.Size = New System.Drawing.Size(82, 32)
        Me.city3.TabIndex = 30
        '
        'city2
        '
        Me.city2.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.city2.Enabled = false
        Me.city2.Location = New System.Drawing.Point(503, 18)
        Me.city2.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.city2.MaxLength = 3
        Me.city2.Name = "city2"
        Me.city2.Size = New System.Drawing.Size(82, 32)
        Me.city2.TabIndex = 29
        '
        'city1
        '
        Me.city1.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.city1.Enabled = false
        Me.city1.Location = New System.Drawing.Point(399, 18)
        Me.city1.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.city1.MaxLength = 3
        Me.city1.Name = "city1"
        Me.city1.Size = New System.Drawing.Size(82, 32)
        Me.city1.TabIndex = 28
        '
        'txtDepartureAirport
        '
        Me.txtDepartureAirport.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtDepartureAirport.Enabled = false
        Me.txtDepartureAirport.Location = New System.Drawing.Point(295, 18)
        Me.txtDepartureAirport.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.txtDepartureAirport.MaxLength = 3
        Me.txtDepartureAirport.Name = "txtDepartureAirport"
        Me.txtDepartureAirport.Size = New System.Drawing.Size(82, 32)
        Me.txtDepartureAirport.TabIndex = 27
        '
        'CheckBox1
        '
        Me.CheckBox1.Checked = true
        Me.CheckBox1.CheckState = System.Windows.Forms.CheckState.Checked
        Me.CheckBox1.Location = New System.Drawing.Point(832, 18)
        Me.CheckBox1.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.CheckBox1.Name = "CheckBox1"
        Me.CheckBox1.Size = New System.Drawing.Size(121, 44)
        Me.CheckBox1.TabIndex = 2
        Me.CheckBox1.Text = "Todas"
        '
        'Label1
        '
        Me.Label1.AutoSize = true
        Me.Label1.Location = New System.Drawing.Point(35, 30)
        Me.Label1.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(58, 26)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "Ruta"
        '
        'GroupBox4
        '
        Me.GroupBox4.Controls.Add(Me.chkAllStock)
        Me.GroupBox4.Controls.Add(Me.cboStockSpecial)
        Me.GroupBox4.Controls.Add(Me.Label3)
        Me.GroupBox4.Location = New System.Drawing.Point(26, 256)
        Me.GroupBox4.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.GroupBox4.Name = "GroupBox4"
        Me.GroupBox4.Padding = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.GroupBox4.Size = New System.Drawing.Size(1023, 74)
        Me.GroupBox4.TabIndex = 14
        Me.GroupBox4.TabStop = false
        '
        'chkAllStock
        '
        Me.chkAllStock.Checked = true
        Me.chkAllStock.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkAllStock.Location = New System.Drawing.Point(832, 18)
        Me.chkAllStock.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.chkAllStock.Name = "chkAllStock"
        Me.chkAllStock.Size = New System.Drawing.Size(121, 44)
        Me.chkAllStock.TabIndex = 2
        Me.chkAllStock.Text = "Todos"
        '
        'cboStockSpecial
        '
        Me.cboStockSpecial.Enabled = false
        Me.cboStockSpecial.Location = New System.Drawing.Point(295, 22)
        Me.cboStockSpecial.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.cboStockSpecial.Name = "cboStockSpecial"
        Me.cboStockSpecial.Size = New System.Drawing.Size(498, 34)
        Me.cboStockSpecial.TabIndex = 0
        '
        'Label3
        '
        Me.Label3.AutoSize = true
        Me.Label3.Location = New System.Drawing.Point(35, 30)
        Me.Label3.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(156, 26)
        Me.Label3.TabIndex = 1
        Me.Label3.Text = "Stock Especial"
        '
        'grbOption
        '
        Me.grbOption.Controls.Add(Me.GroupBox3)
        Me.grbOption.Controls.Add(Me.Label14)
        Me.grbOption.Controls.Add(Me.GroupBox5)
        Me.grbOption.Controls.Add(Me.Label13)
        Me.grbOption.Controls.Add(Me.chkCambiaAgencia2)
        Me.grbOption.Controls.Add(Me.Label11)
        Me.grbOption.Controls.Add(Me.Label12)
        Me.grbOption.Controls.Add(Me.txtNeto2)
        Me.grbOption.Controls.Add(Me.txtPorcentaje2)
        Me.grbOption.Controls.Add(Me.chkCambiaAgencia1)
        Me.grbOption.Controls.Add(Me.Label9)
        Me.grbOption.Controls.Add(Me.Label10)
        Me.grbOption.Controls.Add(Me.txtNeto1)
        Me.grbOption.Controls.Add(Me.txtPorcentaje1)
        Me.grbOption.Controls.Add(Me.chkCambiaAgencia)
        Me.grbOption.Controls.Add(Me.Label6)
        Me.grbOption.Controls.Add(Me.Label2)
        Me.grbOption.Controls.Add(Me.txtNeto)
        Me.grbOption.Controls.Add(Me.txtPorcentaje)
        Me.grbOption.Location = New System.Drawing.Point(26, 408)
        Me.grbOption.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.grbOption.Name = "grbOption"
        Me.grbOption.Padding = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.grbOption.Size = New System.Drawing.Size(1023, 178)
        Me.grbOption.TabIndex = 10
        Me.grbOption.TabStop = false
        Me.grbOption.Text = "Comisión Agencia"
        '
        'GroupBox3
        '
        Me.GroupBox3.Location = New System.Drawing.Point(687, 24)
        Me.GroupBox3.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Padding = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.GroupBox3.Size = New System.Drawing.Size(7, 140)
        Me.GroupBox3.TabIndex = 9
        Me.GroupBox3.TabStop = false
        '
        'Label14
        '
        Me.Label14.AutoSize = true
        Me.Label14.Location = New System.Drawing.Point(693, 0)
        Me.Label14.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(282, 26)
        Me.Label14.TabIndex = 16
        Me.Label14.Text = "Remuneración Combustible"
        '
        'GroupBox5
        '
        Me.GroupBox5.Location = New System.Drawing.Point(342, 24)
        Me.GroupBox5.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.GroupBox5.Name = "GroupBox5"
        Me.GroupBox5.Padding = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.GroupBox5.Size = New System.Drawing.Size(7, 140)
        Me.GroupBox5.TabIndex = 8
        Me.GroupBox5.TabStop = false
        '
        'Label13
        '
        Me.Label13.AutoSize = true
        Me.Label13.Location = New System.Drawing.Point(416, 0)
        Me.Label13.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(200, 26)
        Me.Label13.TabIndex = 15
        Me.Label13.Text = "Prestación Agencia"
        '
        'chkCambiaAgencia2
        '
        Me.chkCambiaAgencia2.Location = New System.Drawing.Point(780, 130)
        Me.chkCambiaAgencia2.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.chkCambiaAgencia2.Name = "chkCambiaAgencia2"
        Me.chkCambiaAgencia2.Size = New System.Drawing.Size(143, 44)
        Me.chkCambiaAgencia2.TabIndex = 14
        Me.chkCambiaAgencia2.Text = "Cambiar"
        '
        'Label11
        '
        Me.Label11.AutoSize = true
        Me.Label11.Location = New System.Drawing.Point(706, 50)
        Me.Label11.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(32, 26)
        Me.Label11.TabIndex = 13
        Me.Label11.Text = "%"
        '
        'Label12
        '
        Me.Label12.AutoSize = true
        Me.Label12.Location = New System.Drawing.Point(706, 96)
        Me.Label12.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(58, 26)
        Me.Label12.TabIndex = 12
        Me.Label12.Text = "Neto"
        '
        'txtNeto2
        '
        Me.txtNeto2.Enabled = false
        Me.txtNeto2.Location = New System.Drawing.Point(780, 90)
        Me.txtNeto2.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.txtNeto2.Name = "txtNeto2"
        Me.txtNeto2.Size = New System.Drawing.Size(212, 32)
        Me.txtNeto2.TabIndex = 11
        '
        'txtPorcentaje2
        '
        Me.txtPorcentaje2.Enabled = false
        Me.txtPorcentaje2.Location = New System.Drawing.Point(780, 44)
        Me.txtPorcentaje2.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.txtPorcentaje2.Name = "txtPorcentaje2"
        Me.txtPorcentaje2.Size = New System.Drawing.Size(212, 32)
        Me.txtPorcentaje2.TabIndex = 10
        '
        'chkCambiaAgencia1
        '
        Me.chkCambiaAgencia1.Location = New System.Drawing.Point(446, 130)
        Me.chkCambiaAgencia1.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.chkCambiaAgencia1.Name = "chkCambiaAgencia1"
        Me.chkCambiaAgencia1.Size = New System.Drawing.Size(143, 44)
        Me.chkCambiaAgencia1.TabIndex = 9
        Me.chkCambiaAgencia1.Text = "Cambiar"
        '
        'Label9
        '
        Me.Label9.AutoSize = true
        Me.Label9.Location = New System.Drawing.Point(381, 50)
        Me.Label9.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(32, 26)
        Me.Label9.TabIndex = 8
        Me.Label9.Text = "%"
        '
        'Label10
        '
        Me.Label10.AutoSize = true
        Me.Label10.Location = New System.Drawing.Point(381, 96)
        Me.Label10.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(58, 26)
        Me.Label10.TabIndex = 7
        Me.Label10.Text = "Neto"
        '
        'txtNeto1
        '
        Me.txtNeto1.Enabled = false
        Me.txtNeto1.Location = New System.Drawing.Point(451, 90)
        Me.txtNeto1.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.txtNeto1.Name = "txtNeto1"
        Me.txtNeto1.Size = New System.Drawing.Size(212, 32)
        Me.txtNeto1.TabIndex = 6
        '
        'txtPorcentaje1
        '
        Me.txtPorcentaje1.Enabled = false
        Me.txtPorcentaje1.Location = New System.Drawing.Point(451, 44)
        Me.txtPorcentaje1.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.txtPorcentaje1.Name = "txtPorcentaje1"
        Me.txtPorcentaje1.Size = New System.Drawing.Size(212, 32)
        Me.txtPorcentaje1.TabIndex = 5
        '
        'chkCambiaAgencia
        '
        Me.chkCambiaAgencia.Location = New System.Drawing.Point(104, 130)
        Me.chkCambiaAgencia.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.chkCambiaAgencia.Name = "chkCambiaAgencia"
        Me.chkCambiaAgencia.Size = New System.Drawing.Size(143, 44)
        Me.chkCambiaAgencia.TabIndex = 4
        Me.chkCambiaAgencia.Text = "Cambiar"
        '
        'Label6
        '
        Me.Label6.AutoSize = true
        Me.Label6.Location = New System.Drawing.Point(37, 50)
        Me.Label6.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(32, 26)
        Me.Label6.TabIndex = 3
        Me.Label6.Text = "%"
        '
        'Label2
        '
        Me.Label2.AutoSize = true
        Me.Label2.Location = New System.Drawing.Point(35, 96)
        Me.Label2.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(58, 26)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "Neto"
        '
        'txtNeto
        '
        Me.txtNeto.Enabled = false
        Me.txtNeto.Location = New System.Drawing.Point(104, 90)
        Me.txtNeto.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.txtNeto.Name = "txtNeto"
        Me.txtNeto.Size = New System.Drawing.Size(212, 32)
        Me.txtNeto.TabIndex = 1
        '
        'txtPorcentaje
        '
        Me.txtPorcentaje.Enabled = false
        Me.txtPorcentaje.Location = New System.Drawing.Point(104, 44)
        Me.txtPorcentaje.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.txtPorcentaje.Name = "txtPorcentaje"
        Me.txtPorcentaje.Size = New System.Drawing.Size(212, 32)
        Me.txtPorcentaje.TabIndex = 0
        '
        'Label5
        '
        Me.Label5.AutoSize = true
        Me.Label5.Location = New System.Drawing.Point(26, 48)
        Me.Label5.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(104, 26)
        Me.Label5.TabIndex = 2
        Me.Label5.Text = "Aerolinea"
        '
        'cboAereo
        '
        Me.cboAereo.DropDownWidth = 300
        Me.cboAereo.Location = New System.Drawing.Point(295, 48)
        Me.cboAereo.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.cboAereo.Name = "cboAereo"
        Me.cboAereo.Size = New System.Drawing.Size(749, 34)
        Me.cboAereo.TabIndex = 3
        '
        'Label4
        '
        Me.Label4.AutoSize = true
        Me.Label4.Location = New System.Drawing.Point(26, 108)
        Me.Label4.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(135, 26)
        Me.Label4.TabIndex = 0
        Me.Label4.Text = "Subproducto"
        '
        'cboProducto
        '
        Me.cboProducto.Location = New System.Drawing.Point(295, 102)
        Me.cboProducto.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.cboProducto.Name = "cboProducto"
        Me.cboProducto.Size = New System.Drawing.Size(749, 34)
        Me.cboProducto.TabIndex = 1
        '
        'cmdAccept
        '
        Me.cmdAccept.Location = New System.Drawing.Point(882, 994)
        Me.cmdAccept.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.cmdAccept.Name = "cmdAccept"
        Me.cmdAccept.Size = New System.Drawing.Size(173, 44)
        Me.cmdAccept.TabIndex = 6
        Me.cmdAccept.Text = "Aceptar"
        '
        'frmChangeCommission
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(13!, 26!)
        Me.Controls.Add(Me.cmdAccept)
        Me.Controls.Add(Me.grbtTransaction)
        Me.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.Name = "frmChangeCommission"
        Me.Size = New System.Drawing.Size(1172, 1099)
        Me.Controls.SetChildIndex(Me.grbtTransaction, 0)
        Me.Controls.SetChildIndex(Me.cmdAccept, 0)
        Me.grbtTransaction.ResumeLayout(false)
        Me.grbtTransaction.PerformLayout
        Me.GroupBox2.ResumeLayout(false)
        Me.GroupBox2.PerformLayout
        Me.grbPeriod.ResumeLayout(false)
        Me.grbPeriod.PerformLayout
        Me.GroupBox1.ResumeLayout(false)
        Me.GroupBox1.PerformLayout
        Me.GroupBox4.ResumeLayout(false)
        Me.GroupBox4.PerformLayout
        Me.grbOption.ResumeLayout(false)
        Me.grbOption.PerformLayout
        Me.ResumeLayout(false)

End Sub

#End Region

        Private Sub frmChangeCommission_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

            'frmPrim = Me.ParentForm
            'frmPrim.tlbPrincipal.Buttons.Item(0).Enabled = False    'primero
            'frmPrim.tlbPrincipal.Buttons.Item(1).Enabled = False    'anterior
            'frmPrim.tlbPrincipal.Buttons.Item(2).Enabled = False    'siguiente
            'frmPrim.tlbPrincipal.Buttons.Item(3).Enabled = False    'ultimo
            'frmPrim.tlbPrincipal.Buttons.Item(4).Enabled = False    'ultimo
            'frmPrim.tlbPrincipal.Buttons.Item(5).Enabled = False    'ultimo
            'frmPrim.tlbPrincipal.Buttons.Item(6).Enabled = False    'editar
            'frmPrim.tlbPrincipal.Buttons.Item(7).Enabled = False    'salvar
            'frmPrim.tlbPrincipal.Buttons.Item(8).Enabled = False    'deshacer
            'frmPrim.tlbPrincipal.Buttons.Item(9).Enabled = False    'eliminar

            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.SPName = "sp_GetSupplier"

            objParameters = New Collection
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

            AddParameter("@intTravelAgencyBranchID", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)
            AddParameter("@intTravelagencyID", DbType.Int32, gintTravelAgencyID, ParameterDirection.Input)
            AddParameter("@strIataCode", DbType.String, "", ParameterDirection.Input)
            AddParameter("@intDesicion", DbType.Int32, 0, ParameterDirection.Input)

            Dim dsSupplier As DataSet

            If objDatabase.ExecuteSP(objParameters) Then

                dsSupplier = objDatabase.Dataset

            Else

                Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
                    " " + objDatabase.ErrorDescription)

            End If

            RemoveHandler cboAereo.SelectedIndexChanged, AddressOf cboAereo_SelectedIndexChanged

            Me.cboAereo.DataSource = dsSupplier.Tables(0)
            Me.cboAereo.DisplayMember = "FirstName"
            Me.cboAereo.ValueMember = "ThirdPartyID"

            AddHandler cboAereo.SelectedIndexChanged, AddressOf cboAereo_SelectedIndexChanged

            objDatabase = Nothing
            dsSupplier = Nothing

            Dim objDatabase1 As New DataBaseCompV2.clsDbOperation
            objDatabase1.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase1.SPName = "sp_GetEmployee"

            objParameters = New Collection
            objDatabase1.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

            AddParameter("@intAgency", DbType.Int32, gintTravelAgencyID, ParameterDirection.Input)
            AddParameter("@EmployeeTypeId", DbType.Int32, 1, ParameterDirection.Input)

            Dim dsV As DataSet

            If objDatabase1.ExecuteSP(objParameters) Then

                dsV = objDatabase1.Dataset
                Me.cboVendedor.DataSource = dsV.Tables(0)
                Me.cboVendedor.DisplayMember = "nombre"
                Me.cboVendedor.ValueMember = "Id"

            Else

                Throw New System.Exception(objDatabase1.ErrorNumber.ToString + _
                    " " + objDatabase1.ErrorDescription)

            End If

            '''''''''''''''''''''''

            Dim objDatabase2 As New DataBaseCompV2.clsDbOperation
            objDatabase2.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase2.SPName = "sp_GetEmployee"

            objParameters = New Collection
            objDatabase2.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

            AddParameter("@intAgency", DbType.Int32, gintTravelAgencyID, ParameterDirection.Input)
            AddParameter("@EmployeeTypeId", DbType.Int32, 2, ParameterDirection.Input)

            Dim dsT As DataSet

            If objDatabase2.ExecuteSP(objParameters) Then

                dsT = objDatabase2.Dataset
                Me.cboTktador.DataSource = dsT.Tables(0)
                Me.cboTktador.DisplayMember = "nombre"
                Me.cboTktador.ValueMember = "Id"

            Else

                Throw New System.Exception(objDatabase2.ErrorNumber.ToString + _
                    " " + objDatabase2.ErrorDescription)

            End If



        End Sub

        Private Sub cmdAccept_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAccept.Click


            If Me.cboProducto.Text = "" Then
                MsgBox("Falta digitar el subproducto")
                Exit Sub
            End If


            Dim objDatabase As New DataBaseCompV2.clsDbOperation

            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.SPName = "sp_UpdateCommission"

            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
            objParameters = New Collection

            AddParameter("@intThirdPartyID", DbType.Int32, Me.cboAereo.SelectedValue, ParameterDirection.Input)
            AddParameter("@intSubProduct", DbType.Int32, Me.cboProducto.SelectedValue, ParameterDirection.Input)
            AddParameter("@datInitialDate", DbType.DateTime, Me.dtpInitialDate.Value, ParameterDirection.Input)
            AddParameter("@datFinalDate", DbType.DateTime, Me.dtpFinalDate.Value, ParameterDirection.Input)

            Dim intStock As Integer
            If Me.chkAllStock.Checked Then
                intStock = 0    ' no tiene en cuenta el @intStock
            Else
                intStock = Me.cboStockSpecial.SelectedValue
            End If

            AddParameter("@intStock", DbType.Int32, intStock, ParameterDirection.Input)

            Dim strTrayecto1 As String
            Dim strTrayecto2 As String
            Dim strTrayecto3 As String
            Dim strTrayecto4 As String
            Dim strTrayecto5 As String

            If Me.CheckBox1.Checked Then
                strTrayecto1 = ""    ' no tiene en cuenta el itinerario
                strTrayecto2 = ""
                strTrayecto3 = ""
                strTrayecto4 = ""
                strTrayecto5 = ""
            Else
                strTrayecto1 = Me.txtDepartureAirport.Text
                strTrayecto2 = Me.city1.Text
                strTrayecto3 = Me.city2.Text
                strTrayecto4 = Me.city3.Text
                strTrayecto5 = Me.city4.Text
            End If

            AddParameter("@strCity1", DbType.String, strTrayecto1, ParameterDirection.Input)
            AddParameter("@strCity2", DbType.String, strTrayecto2, ParameterDirection.Input)
            AddParameter("@strCity3", DbType.String, strTrayecto3, ParameterDirection.Input)
            AddParameter("@strCity4", DbType.String, strTrayecto4, ParameterDirection.Input)
            AddParameter("@strCity5", DbType.String, strTrayecto5, ParameterDirection.Input)

            Dim decPor As Decimal
            Dim decNeto As Decimal
            Dim booAgencia As Boolean

            If Me.chkCambiaAgencia.Checked Then
                decPor = Me.txtPorcentaje.Text
                decNeto = Me.txtNeto.Text
                booAgencia = True
            Else
                decPor = 0
                decNeto = 0
                booAgencia = False
            End If

            AddParameter("@decPor", DbType.Decimal, decPor, ParameterDirection.Input)
            objParameters.Item(11).Precision = 18
            objParameters.Item(11).Scale = 4

            AddParameter("@decNeto", DbType.Decimal, decNeto, ParameterDirection.Input)
            objParameters.Item(12).Precision = 18
            objParameters.Item(12).Scale = 2


            Dim decPorV As Decimal
            Dim intCodVendedor As Integer
            Dim booVendedor As Boolean

            If Me.chkVendedor.Checked Then
                decPorV = Me.txtVendedor.Text
                booVendedor = True
                If Me.chkFueraPais.Checked = False Then
                    intCodVendedor = Me.cboVendedor.SelectedValue
                Else
                    intCodVendedor = 0
                End If
            Else
                decPorV = 0
                intCodVendedor = 0
            End If
            AddParameter("@decPorV", DbType.Decimal, decPorV, ParameterDirection.Input)
            objParameters.Item(13).Precision = 18
            objParameters.Item(13).Scale = 4

            Dim decPorT As Decimal
            Dim intCodTkt As Integer
            Dim booTiqueteador As Boolean

            If Me.chkTKTAdor.Checked Then
                decPorT = Me.txtTKTador.Text
                booTiqueteador = True
                If Me.chkFueraPais.Checked = False Then
                    intCodTkt = Me.cboTktador.SelectedValue
                Else
                    intCodTkt = 0
                End If
            Else
                decPorT = 0
                intCodTkt = 0
            End If
            AddParameter("@decPorT", DbType.Decimal, decPorT, ParameterDirection.Input)
            objParameters.Item(14).Precision = 18
            objParameters.Item(14).Scale = 4

            AddParameter("@intAgency", DbType.Int32, gintTravelAgencyID, ParameterDirection.Input)
            AddParameter("@intVendedor", DbType.Int32, intCodVendedor, ParameterDirection.Input)
            AddParameter("@intTKTador", DbType.Int32, intCodTkt, ParameterDirection.Input)
            AddParameter("@intNumDecimals", DbType.Int32, gintDecimalPrecision, ParameterDirection.Input)

            Dim intExtra As Integer
            intExtra = 0
            If Me.chkFueraPais.Checked Then
                intExtra = 1
            End If
            AddParameter("@intExtra", DbType.Int32, intExtra, ParameterDirection.Input)

            ''
            Dim intTKT As Integer
            intTKT = 0
            If Me.chkTKTAdor.Checked Then
                intTKT = 1
            End If
            AddParameter("@intTKT", DbType.Int32, intTKT, ParameterDirection.Input)

            Dim intVende As Integer
            intVende = 0
            If Me.chkVendedor.Checked Then
                intVende = 1
            End If
            AddParameter("@intVende", DbType.Int32, intVende, ParameterDirection.Input)
            ''

            '//////////////////////

            Dim decPor1 As Decimal
            Dim decNeto1 As Decimal
            Dim booAgencia1 As Boolean

            If Me.chkCambiaAgencia1.Checked Then
                decPor1 = Me.txtPorcentaje1.Text
                decNeto1 = Me.txtNeto1.Text
                booAgencia1 = True
            Else
                decPor1 = 0
                decNeto1 = 0
                booAgencia1 = False
            End If

            AddParameter("@decPor1", DbType.Decimal, decPor1, ParameterDirection.Input)
            objParameters.Item(22).Precision = 18
            objParameters.Item(22).Scale = 4

            AddParameter("@decNeto1", DbType.Decimal, decNeto1, ParameterDirection.Input)
            objParameters.Item(23).Precision = 18
            objParameters.Item(23).Scale = 2


            Dim decPor2 As Decimal
            Dim decNeto2 As Decimal
            Dim booAgencia2 As Boolean

            If Me.chkCambiaAgencia2.Checked Then
                decPor2 = Me.txtPorcentaje2.Text
                decNeto2 = Me.txtNeto2.Text
                booAgencia2 = True
            Else
                decPor2 = 0
                decNeto2 = 0
                booAgencia2 = False
            End If

            AddParameter("@decPor2", DbType.Decimal, decPor2, ParameterDirection.Input)
            objParameters.Item(24).Precision = 18
            objParameters.Item(24).Scale = 4

            AddParameter("@decNeto2", DbType.Decimal, decNeto2, ParameterDirection.Input)
            objParameters.Item(25).Precision = 18
            objParameters.Item(25).Scale = 2

            AddParameter("@booAgencia", DbType.Boolean, booAgencia, ParameterDirection.Input)
            AddParameter("@booAgencia1", DbType.Boolean, booAgencia1, ParameterDirection.Input)
            AddParameter("@booAgencia2", DbType.Boolean, booAgencia2, ParameterDirection.Input)

            '//////////////////////////////

            If objDatabase.ExecuteSP(objParameters) Then

                Dim objAuditoria As New LogAuditoria.clsLog
                objAuditoria.UdlFileName = gstrBackOfficeUDLName

                Dim audValue As String
                Dim audType As Integer

                If booAgencia Then
                    If decPor = 0 Then
                        audValue = decNeto
                    Else
                        audValue = decPor
                    End If
                    audType = 122

                    objAuditoria.DocumentValue = cboAereo.Text & " " & cboProducto.Text & " " & CStr(audValue)
                    objAuditoria.TypeCode = audType
                    objAuditoria.User = gstrUsuario
                    objAuditoria.Save()
                End If

                If booVendedor Then
                    audValue = decPorV
                    audType = 207

                    objAuditoria.DocumentValue = cboAereo.Text & " " & cboProducto.Text & " " & CStr(audValue)
                    objAuditoria.TypeCode = audType
                    objAuditoria.User = gstrUsuario
                    objAuditoria.Save()
                End If

                If booTiqueteador Then
                    audValue = decPorT
                    audType = 208

                    objAuditoria.DocumentValue = cboAereo.Text & " " & cboProducto.Text & " " & CStr(audValue)
                    objAuditoria.TypeCode = audType
                    objAuditoria.User = gstrUsuario
                    objAuditoria.Save()
                End If

                MsgBox("Proceso terminado ")
                RaiseEvent Desechar(Me.tagID)
                Me.Dispose()

            Else

                MsgBox("Error " + objDatabase.ErrorNumber.ToString + _
                   objDatabase.ErrorDescription)

            End If

            objDatabase = Nothing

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
                    ''frmPrim.tlbPrincipal.Buttons.Item(9).Enabled = True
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

        Private Sub chkAllStock_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAllStock.CheckedChanged

            If Me.chkAllStock.Checked Then
                Me.cboStockSpecial.Enabled = False

            Else

                '''''
                Dim objDatabase As New DataBaseCompV2.clsDbOperation
                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objDatabase.SPName = "sp_GetStockSpecial"

                objParameters = New Collection
                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

                AddParameter("@intSupplierID", DbType.Int32, Me.cboAereo.SelectedValue, ParameterDirection.Input)
                AddParameter("@intTravelAgenciesID", DbType.Int32, gintTravelAgencyID, ParameterDirection.Input)

                Dim dsStockSpecial As DataSet

                If objDatabase.ExecuteSP(objParameters) Then

                    dsStockSpecial = objDatabase.Dataset

                Else

                    Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
                        " " + objDatabase.ErrorDescription)

                End If

                Me.cboStockSpecial.DataSource = dsStockSpecial.Tables(0)
                Me.cboStockSpecial.DisplayMember = "Name"
                Me.cboStockSpecial.ValueMember = "ID"

                objDatabase = Nothing
                dsStockSpecial = Nothing

                '''''

                Me.cboStockSpecial.Enabled = True
                Me.cboStockSpecial.Focus()



            End If


        End Sub

        Private Sub txtDepartureAirport_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtDepartureAirport.TextChanged

            If Len(txtDepartureAirport.Text) = 3 Then

                Dim ofrmAirports As frmSearchAirports
                Dim objciudad As New AirPorts.clsAirports
                objciudad.UdlFileName = gstrBackOfficeUDLName
                objciudad.CountryIataCode = ""


                objciudad.IataCode = txtDepartureAirport.Text

                Try
                    objciudad.Load()
                    Me.city1.Focus()

                Catch ex As Exception

                    txtDepartureAirport.SelectAll()
                    ofrmAirports = New frmSearchAirports
                    ofrmAirports.txtValue.Text = txtDepartureAirport.Text
                    ofrmAirports.ShowDialog()
                    If ofrmAirports.ok Then
                        txtDepartureAirport.Text = ofrmAirports.AirportIATACode
                    Else
                        txtDepartureAirport.Text = ""
                        txtDepartureAirport.Focus()
                    End If

                End Try

                ofrmAirports = Nothing
                objciudad = Nothing

            End If

        End Sub

        Private Sub city1_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles city1.TextChanged

            If Len(city1.Text) = 3 Then

                Dim ofrmAirports As frmSearchAirports
                Dim objciudad As New AirPorts.clsAirports
                objciudad.UdlFileName = gstrBackOfficeUDLName
                objciudad.CountryIataCode = ""


                objciudad.IataCode = city1.Text

                Try
                    objciudad.Load()
                    Me.city2.Focus()

                Catch ex As Exception

                    txtDepartureAirport.SelectAll()
                    ofrmAirports = New frmSearchAirports
                    ofrmAirports.txtValue.Text = city1.Text
                    ofrmAirports.ShowDialog()
                    If ofrmAirports.ok Then
                        city1.Text = ofrmAirports.AirportIATACode
                    Else
                        city1.Text = ""
                        city1.Focus()
                    End If

                End Try

                ofrmAirports = Nothing
                objciudad = Nothing

            End If

        End Sub

        Private Sub city2_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles city2.TextChanged

            If Len(city2.Text) = 3 Then

                Dim ofrmAirports As frmSearchAirports
                Dim objciudad As New AirPorts.clsAirports
                objciudad.UdlFileName = gstrBackOfficeUDLName
                objciudad.CountryIataCode = ""


                objciudad.IataCode = city2.Text

                Try
                    objciudad.Load()
                    Me.city3.Focus()

                Catch ex As Exception

                    txtDepartureAirport.SelectAll()
                    ofrmAirports = New frmSearchAirports
                    ofrmAirports.txtValue.Text = city2.Text
                    ofrmAirports.ShowDialog()
                    If ofrmAirports.ok Then
                        city2.Text = ofrmAirports.AirportIATACode
                    Else
                        city2.Text = ""
                        city2.Focus()
                    End If

                End Try

                ofrmAirports = Nothing
                objciudad = Nothing

            End If
        End Sub

        Private Sub city3_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles city3.TextChanged

            If Len(city3.Text) = 3 Then

                Dim ofrmAirports As frmSearchAirports
                Dim objciudad As New AirPorts.clsAirports
                objciudad.UdlFileName = gstrBackOfficeUDLName
                objciudad.CountryIataCode = ""


                objciudad.IataCode = city3.Text

                Try
                    objciudad.Load()
                    Me.city4.Focus()

                Catch ex As Exception

                    txtDepartureAirport.SelectAll()
                    ofrmAirports = New frmSearchAirports
                    ofrmAirports.txtValue.Text = city3.Text
                    ofrmAirports.ShowDialog()
                    If ofrmAirports.ok Then
                        city3.Text = ofrmAirports.AirportIATACode
                    Else
                        city3.Text = ""
                        city3.Focus()
                    End If

                End Try
                ofrmAirports = Nothing
                objciudad = Nothing
            End If
        End Sub

        Private Sub city4_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles city4.TextChanged

            If Len(city4.Text) = 3 Then

                Dim ofrmAirports As frmSearchAirports
                Dim objciudad As New AirPorts.clsAirports
                objciudad.UdlFileName = gstrBackOfficeUDLName
                objciudad.CountryIataCode = ""


                objciudad.IataCode = city4.Text

                Try
                    objciudad.Load()

                Catch ex As Exception

                    txtDepartureAirport.SelectAll()
                    ofrmAirports = New frmSearchAirports
                    ofrmAirports.txtValue.Text = city4.Text
                    ofrmAirports.ShowDialog()
                    If ofrmAirports.ok Then
                        city4.Text = ofrmAirports.AirportIATACode
                    Else
                        city4.Text = ""
                        city4.Focus()
                    End If

                End Try
                ofrmAirports = Nothing
                objciudad = Nothing

            End If
        End Sub

        Private Sub cboAereo_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboAereo.SelectedIndexChanged

            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.SPName = "sp_GetSubproductSupplier"

            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            objParameters = New Collection
            AddParameter("@ThirdPartyID", DbType.Int32, Me.cboAereo.SelectedValue, ParameterDirection.Input)

            If objDatabase.ExecuteSP(objParameters) Then

                Dim dsAuxiliar As DataSet
                dsAuxiliar = objDatabase.Dataset

                Me.cboProducto.DataSource = dsAuxiliar.Tables(0)
                Me.cboProducto.DisplayMember = "Description"
                Me.cboProducto.ValueMember = "Id"

            Else

                Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
                    " " + objDatabase.ErrorDescription)

            End If


        End Sub

        Private Sub CheckBox1_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckBox1.CheckedChanged

            If Me.CheckBox1.Checked Then

                Me.txtDepartureAirport.Enabled = False
                Me.city1.Enabled = False
                Me.city2.Enabled = False
                Me.city3.Enabled = False
                Me.city4.Enabled = False

            Else

                Me.txtDepartureAirport.Enabled = True
                Me.city1.Enabled = True
                Me.city2.Enabled = True
                Me.city3.Enabled = True
                Me.city4.Enabled = True

            End If

        End Sub

        Private Sub chkCambiaAgencia_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkCambiaAgencia.CheckedChanged
            If Me.chkCambiaAgencia.Checked Then
                Me.txtPorcentaje.Enabled = True
                Me.txtNeto.Enabled = True
                Me.txtNeto.Text = "0"
                Me.txtPorcentaje.Text = "0"
            Else
                Me.txtPorcentaje.Enabled = False
                Me.txtNeto.Enabled = False
            End If

        End Sub

        Private Sub chkVendedor_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkVendedor.CheckedChanged

            If Me.chkVendedor.Checked Then
                Me.txtVendedor.Enabled = True
                Me.cboVendedor.Enabled = True
            Else
                Me.txtVendedor.Enabled = False
                Me.cboVendedor.Enabled = False
            End If

        End Sub

        Private Sub chkTKTAdor_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkTKTAdor.CheckedChanged

            If Me.chkTKTAdor.Checked Then
                Me.txtTKTador.Enabled = True
                Me.cboTktador.Enabled = True
            Else
                Me.txtTKTador.Enabled = False
                Me.cboTktador.Enabled = False
            End If

        End Sub

        Private Sub txtPorcentaje_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtPorcentaje.TextChanged

            If Val(Me.txtPorcentaje.Text) > 0 Then
                Me.txtNeto.Text = "0.0000"
                Me.txtNeto.Enabled = False
            Else
                Me.txtNeto.Enabled = True
            End If

        End Sub

        Private Sub txtNeto_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtNeto.TextChanged

            If Val(Me.txtNeto.Text) > 0 Then
                Me.txtPorcentaje.Text = "0.00"
                Me.txtPorcentaje.Enabled = False
            Else
                Me.txtPorcentaje.Enabled = True
            End If

        End Sub

        Private Sub chkFueraPais_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkFueraPais.CheckedChanged

            If Me.chkFueraPais.Checked And Me.chkVendedor.Checked Then
                Me.cboVendedor.Enabled = False
            ElseIf Me.chkFueraPais.Checked = False And Me.chkVendedor.Checked Then
                Me.cboVendedor.Enabled = True
            End If

            If Me.chkFueraPais.Checked And Me.chkTKTAdor.Checked Then
                Me.cboTktador.Enabled = False
            ElseIf Me.chkFueraPais.Checked = False And Me.chkTKTAdor.Checked Then
                Me.cboTktador.Enabled = True
            End If

        End Sub

        Private Sub txtPorcentaje_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtPorcentaje.LostFocus
            txtPorcentaje.Text = Format(CDec(txtPorcentaje.Text), "###.0000")
        End Sub

        Private Sub txtNeto_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtNeto.LostFocus
            txtNeto.Text = Format(CDec(txtNeto.Text), "###,###,###.00")
        End Sub

        Private Sub txtVendedor_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtVendedor.TextChanged

        End Sub

        Private Sub txtVendedor_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtVendedor.LostFocus
            txtVendedor.Text = Format(CDec(txtVendedor.Text), "###.0000")
        End Sub

        Private Sub txtTKTador_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtTKTador.TextChanged

        End Sub

        Private Sub txtTKTador_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtTKTador.LostFocus
            txtTKTador.Text = Format(CDec(txtTKTador.Text), "###.0000")
        End Sub

        Private Sub chkCambiaAgencia1_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkCambiaAgencia1.CheckedChanged

            If Me.chkCambiaAgencia1.Checked Then
                Me.txtPorcentaje1.Enabled = True
                Me.txtNeto1.Enabled = True
                Me.txtNeto1.Text = "0"
                Me.txtPorcentaje1.Text = "0"

            Else
                Me.txtPorcentaje1.Enabled = False
                Me.txtNeto1.Enabled = False
            End If

        End Sub

        Private Sub chkCambiaAgencia2_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkCambiaAgencia2.CheckedChanged

            If Me.chkCambiaAgencia2.Checked Then
                Me.txtPorcentaje2.Enabled = True
                Me.txtNeto2.Enabled = True
                Me.txtNeto2.Text = "0"
                Me.txtPorcentaje2.Text = "0"
            Else
                Me.txtPorcentaje2.Enabled = False
                Me.txtNeto2.Enabled = False
            End If

        End Sub
    End Class
End Namespace

