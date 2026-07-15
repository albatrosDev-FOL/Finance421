Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.Xml.Linq
Imports System.Linq
Imports System.Collections
Imports System.Windows.Forms.DataVisualization.Charting
Imports System.Drawing

Namespace Billing_IO
	Public Class frmFAManagement
		Inherits IntegraMenuUserC.ucIntegraBase


		Private oParams As Collection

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

		Friend WithEvents grdListReference As System.Windows.Forms.DataGridView
		Friend WithEvents tbcFATrace As System.Windows.Forms.TabControl
		Friend WithEvents TabPage3 As System.Windows.Forms.TabPage
		Friend WithEvents grdTrazaLog As System.Windows.Forms.DataGridView
		Friend WithEvents TabPage4 As System.Windows.Forms.TabPage
		Friend WithEvents grdTrazaLectura As System.Windows.Forms.DataGridView
		Friend WithEvents btnActualizar As IntegraMenuUserC.uscIntegraBoton
		Friend WithEvents CachedrptUniviajes1 As BackOffice.CachedrptUniviajes
		Friend WithEvents Label2 As IntegraMenuUserC.uscLabel
		Friend WithEvents Label3 As IntegraMenuUserC.uscLabel
		Friend WithEvents dteFechaIni As System.Windows.Forms.DateTimePicker
		Friend WithEvents dteFechaFin As System.Windows.Forms.DateTimePicker
		Friend WithEvents btnLimpiar As IntegraMenuUserC.uscIntegraBoton
		Friend WithEvents cboGDS As System.Windows.Forms.ComboBox
		Friend WithEvents pnlInicial As System.Windows.Forms.GroupBox
		Friend WithEvents grdTrazaExpedientesCom As System.Windows.Forms.DataGridView
		Friend WithEvents grbCriterios As System.Windows.Forms.GroupBox
		Friend WithEvents Button1 As IntegraMenuUserC.uscIntegraBoton
		Friend WithEvents btnAceptar As IntegraMenuUserC.uscIntegraBoton
		Friend WithEvents cboGDS1 As System.Windows.Forms.ComboBox
		Friend WithEvents Label4 As IntegraMenuUserC.uscLabel
		Friend WithEvents cboTipoDoc As System.Windows.Forms.ComboBox
		Friend WithEvents Label1 As IntegraMenuUserC.uscLabel
		Friend WithEvents cboAgent As System.Windows.Forms.ComboBox
		Friend WithEvents Label7 As IntegraMenuUserC.uscLabel
		Friend WithEvents lblHasta As IntegraMenuUserC.uscLabel
		Friend WithEvents lblDesde As IntegraMenuUserC.uscLabel
		Friend WithEvents dpRangeInitial As System.Windows.Forms.DateTimePicker
		Friend WithEvents dpRangeFinally As System.Windows.Forms.DateTimePicker
		Friend WithEvents RadioButton1 As System.Windows.Forms.RadioButton
		Friend WithEvents rdbTodo As System.Windows.Forms.RadioButton
		Friend WithEvents CachedrptUniviajes2 As BackOffice.CachedrptUniviajes
		Friend WithEvents lblPNR As IntegraMenuUserC.uscLabel
		Friend WithEvents TextBox1 As System.Windows.Forms.TextBox
		Friend WithEvents txtPNR As System.Windows.Forms.TextBox
		Friend WithEvents Label6 As IntegraMenuUserC.uscLabel
		Friend WithEvents cboDesgin As System.Windows.Forms.ComboBox
		Friend WithEvents CachedrptUniviajes3 As BackOffice.CachedrptUniviajes
		Friend WithEvents tlpMessages As System.Windows.Forms.ToolTip
		Friend WithEvents lblOID As IntegraMenuUserC.uscLabel
		Friend WithEvents cboOID As System.Windows.Forms.ComboBox
		Friend WithEvents Label5 As IntegraMenuUserC.uscLabel

		<System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmFAManagement))
        Me.grdListReference = New System.Windows.Forms.DataGridView()
        Me.grbCriterios = New System.Windows.Forms.GroupBox()
        Me.cboOID = New System.Windows.Forms.ComboBox()
        Me.lblOID = New IntegraMenuUserC.uscLabel()
        Me.TextBox1 = New System.Windows.Forms.TextBox()
        Me.Button1 = New IntegraMenuUserC.uscIntegraBoton()
        Me.btnAceptar = New IntegraMenuUserC.uscIntegraBoton()
        Me.cboGDS1 = New System.Windows.Forms.ComboBox()
        Me.lblPNR = New IntegraMenuUserC.uscLabel()
        Me.Label4 = New IntegraMenuUserC.uscLabel()
        Me.cboTipoDoc = New System.Windows.Forms.ComboBox()
        Me.Label1 = New IntegraMenuUserC.uscLabel()
        Me.cboAgent = New System.Windows.Forms.ComboBox()
        Me.Label7 = New IntegraMenuUserC.uscLabel()
        Me.lblHasta = New IntegraMenuUserC.uscLabel()
        Me.lblDesde = New IntegraMenuUserC.uscLabel()
        Me.dpRangeInitial = New System.Windows.Forms.DateTimePicker()
        Me.dpRangeFinally = New System.Windows.Forms.DateTimePicker()
        Me.RadioButton1 = New System.Windows.Forms.RadioButton()
        Me.rdbTodo = New System.Windows.Forms.RadioButton()
        Me.grdTrazaExpedientesCom = New System.Windows.Forms.DataGridView()
        Me.tbcFATrace = New System.Windows.Forms.TabControl()
        Me.TabPage3 = New System.Windows.Forms.TabPage()
        Me.grdTrazaLog = New System.Windows.Forms.DataGridView()
        Me.grdTrazaLectura = New System.Windows.Forms.DataGridView()
        Me.pnlInicial = New System.Windows.Forms.GroupBox()
        Me.txtPNR = New System.Windows.Forms.TextBox()
        Me.Label6 = New IntegraMenuUserC.uscLabel()
        Me.btnLimpiar = New IntegraMenuUserC.uscIntegraBoton()
        Me.btnActualizar = New IntegraMenuUserC.uscIntegraBoton()
        Me.Label2 = New IntegraMenuUserC.uscLabel()
        Me.Label3 = New IntegraMenuUserC.uscLabel()
        Me.dteFechaIni = New System.Windows.Forms.DateTimePicker()
        Me.dteFechaFin = New System.Windows.Forms.DateTimePicker()
        Me.cboGDS = New System.Windows.Forms.ComboBox()
        Me.Label5 = New IntegraMenuUserC.uscLabel()
        Me.TabPage4 = New System.Windows.Forms.TabPage()
        Me.CachedrptUniviajes1 = New BackOffice.CachedrptUniviajes()
        Me.CachedrptUniviajes2 = New BackOffice.CachedrptUniviajes()
        Me.cboDesgin = New System.Windows.Forms.ComboBox()
        Me.CachedrptUniviajes3 = New BackOffice.CachedrptUniviajes()
        Me.tlpMessages = New System.Windows.Forms.ToolTip(Me.components)
        CType(Me.grdListReference,System.ComponentModel.ISupportInitialize).BeginInit
        Me.grbCriterios.SuspendLayout
        CType(Me.grdTrazaExpedientesCom,System.ComponentModel.ISupportInitialize).BeginInit
        Me.tbcFATrace.SuspendLayout
        Me.TabPage3.SuspendLayout
        CType(Me.grdTrazaLog,System.ComponentModel.ISupportInitialize).BeginInit
        CType(Me.grdTrazaLectura,System.ComponentModel.ISupportInitialize).BeginInit
        Me.pnlInicial.SuspendLayout
        Me.TabPage4.SuspendLayout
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
        'grdListReference
        '
        Me.grdListReference.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom)  _
            Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.grdListReference.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.DisplayedCells
        Me.grdListReference.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.grdListReference.Location = New System.Drawing.Point(3, 185)
        Me.grdListReference.Name = "grdListReference"
        Me.grdListReference.ReadOnly = true
        Me.grdListReference.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.grdListReference.Size = New System.Drawing.Size(1054, 382)
        Me.grdListReference.TabIndex = 0
        '
        'grbCriterios
        '
        Me.grbCriterios.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.grbCriterios.Controls.Add(Me.cboOID)
        Me.grbCriterios.Controls.Add(Me.lblOID)
        Me.grbCriterios.Controls.Add(Me.TextBox1)
        Me.grbCriterios.Controls.Add(Me.Button1)
        Me.grbCriterios.Controls.Add(Me.btnAceptar)
        Me.grbCriterios.Controls.Add(Me.cboGDS1)
        Me.grbCriterios.Controls.Add(Me.lblPNR)
        Me.grbCriterios.Controls.Add(Me.Label4)
        Me.grbCriterios.Controls.Add(Me.cboTipoDoc)
        Me.grbCriterios.Controls.Add(Me.Label1)
        Me.grbCriterios.Controls.Add(Me.cboAgent)
        Me.grbCriterios.Controls.Add(Me.Label7)
        Me.grbCriterios.Controls.Add(Me.lblHasta)
        Me.grbCriterios.Controls.Add(Me.lblDesde)
        Me.grbCriterios.Controls.Add(Me.dpRangeInitial)
        Me.grbCriterios.Controls.Add(Me.dpRangeFinally)
        Me.grbCriterios.Controls.Add(Me.RadioButton1)
        Me.grbCriterios.Controls.Add(Me.rdbTodo)
        Me.grbCriterios.Location = New System.Drawing.Point(6, 68)
        Me.grbCriterios.Name = "grbCriterios"
        Me.grbCriterios.Size = New System.Drawing.Size(1054, 111)
        Me.grbCriterios.TabIndex = 3
        Me.grbCriterios.TabStop = false
        Me.grbCriterios.Text = "Criterios de Selección"
        '
        'cboOID
        '
        Me.cboOID.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboOID.FormattingEnabled = true
        Me.cboOID.Location = New System.Drawing.Point(489, 83)
        Me.cboOID.Name = "cboOID"
        Me.cboOID.Size = New System.Drawing.Size(150, 21)
        Me.cboOID.TabIndex = 24
        '
        'lblOID
        '
        Me.lblOID.AutoSize = true
        Me.lblOID.Location = New System.Drawing.Point(456, 86)
        Me.lblOID.Name = "lblOID"
        Me.lblOID.Size = New System.Drawing.Size(26, 13)
        Me.lblOID.TabIndex = 23
        Me.lblOID.Text = "OID"
        '
        'TextBox1
        '
        Me.TextBox1.Location = New System.Drawing.Point(325, 83)
        Me.TextBox1.MaxLength = 6
        Me.TextBox1.Name = "TextBox1"
        Me.TextBox1.Size = New System.Drawing.Size(100, 20)
        Me.TextBox1.TabIndex = 22
        '
        'Button1
        '
        Me.Button1.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left),System.Windows.Forms.AnchorStyles)
        Me.Button1.Location = New System.Drawing.Point(572, 44)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(78, 21)
        Me.Button1.TabIndex = 18
        Me.Button1.Text = "Limpiar"
        Me.Button1.UseVisualStyleBackColor = true
        '
        'btnAceptar
        '
        Me.btnAceptar.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left),System.Windows.Forms.AnchorStyles)
        Me.btnAceptar.Location = New System.Drawing.Point(572, 17)
        Me.btnAceptar.Name = "btnAceptar"
        Me.btnAceptar.Size = New System.Drawing.Size(78, 21)
        Me.btnAceptar.TabIndex = 11
        Me.btnAceptar.Text = "Aceptar"
        Me.btnAceptar.UseVisualStyleBackColor = true
        '
        'cboGDS1
        '
        Me.cboGDS1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboGDS1.FormattingEnabled = true
        Me.cboGDS1.Location = New System.Drawing.Point(166, 37)
        Me.cboGDS1.Name = "cboGDS1"
        Me.cboGDS1.Size = New System.Drawing.Size(93, 21)
        Me.cboGDS1.TabIndex = 21
        '
        'lblPNR
        '
        Me.lblPNR.AutoSize = true
        Me.lblPNR.Location = New System.Drawing.Point(289, 87)
        Me.lblPNR.Name = "lblPNR"
        Me.lblPNR.Size = New System.Drawing.Size(30, 13)
        Me.lblPNR.TabIndex = 20
        Me.lblPNR.Text = "PNR"
        '
        'Label4
        '
        Me.Label4.AutoSize = true
        Me.Label4.Location = New System.Drawing.Point(167, 20)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(30, 13)
        Me.Label4.TabIndex = 20
        Me.Label4.Text = "GDS"
        '
        'cboTipoDoc
        '
        Me.cboTipoDoc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboTipoDoc.FormattingEnabled = true
        Me.cboTipoDoc.Location = New System.Drawing.Point(14, 37)
        Me.cboTipoDoc.Name = "cboTipoDoc"
        Me.cboTipoDoc.Size = New System.Drawing.Size(146, 21)
        Me.cboTipoDoc.TabIndex = 1
        '
        'Label1
        '
        Me.Label1.AutoSize = true
        Me.Label1.Location = New System.Drawing.Point(11, 20)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(99, 13)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Tipo de documento"
        '
        'cboAgent
        '
        Me.cboAgent.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboAgent.Location = New System.Drawing.Point(13, 83)
        Me.cboAgent.Name = "cboAgent"
        Me.cboAgent.Size = New System.Drawing.Size(245, 21)
        Me.cboAgent.TabIndex = 19
        '
        'Label7
        '
        Me.Label7.AutoSize = true
        Me.Label7.Location = New System.Drawing.Point(10, 66)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(64, 13)
        Me.Label7.TabIndex = 18
        Me.Label7.Text = "Tiqueteador"
        '
        'lblHasta
        '
        Me.lblHasta.AutoSize = true
        Me.lblHasta.Location = New System.Drawing.Point(420, 43)
        Me.lblHasta.Name = "lblHasta"
        Me.lblHasta.Size = New System.Drawing.Size(38, 13)
        Me.lblHasta.TabIndex = 9
        Me.lblHasta.Text = "Hasta:"
        Me.lblHasta.Visible = false
        '
        'lblDesde
        '
        Me.lblDesde.AutoSize = true
        Me.lblDesde.Location = New System.Drawing.Point(420, 20)
        Me.lblDesde.Name = "lblDesde"
        Me.lblDesde.Size = New System.Drawing.Size(41, 13)
        Me.lblDesde.TabIndex = 10
        Me.lblDesde.Text = "Desde:"
        Me.lblDesde.Visible = false
        '
        'dpRangeInitial
        '
        Me.dpRangeInitial.CustomFormat = "dd/MM/yyyy"
        Me.dpRangeInitial.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dpRangeInitial.Location = New System.Drawing.Point(478, 20)
        Me.dpRangeInitial.Name = "dpRangeInitial"
        Me.dpRangeInitial.Size = New System.Drawing.Size(88, 20)
        Me.dpRangeInitial.TabIndex = 7
        Me.dpRangeInitial.Visible = false
        '
        'dpRangeFinally
        '
        Me.dpRangeFinally.CustomFormat = "dd/MM/yyyy"
        Me.dpRangeFinally.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dpRangeFinally.Location = New System.Drawing.Point(478, 43)
        Me.dpRangeFinally.Name = "dpRangeFinally"
        Me.dpRangeFinally.Size = New System.Drawing.Size(88, 20)
        Me.dpRangeFinally.TabIndex = 8
        Me.dpRangeFinally.Visible = false
        '
        'RadioButton1
        '
        Me.RadioButton1.AutoSize = true
        Me.RadioButton1.Location = New System.Drawing.Point(292, 41)
        Me.RadioButton1.Name = "RadioButton1"
        Me.RadioButton1.Size = New System.Drawing.Size(105, 17)
        Me.RadioButton1.TabIndex = 0
        Me.RadioButton1.Text = "Rango de Fecha"
        Me.RadioButton1.UseVisualStyleBackColor = true
        '
        'rdbTodo
        '
        Me.rdbTodo.AutoSize = true
        Me.rdbTodo.Checked = true
        Me.rdbTodo.Location = New System.Drawing.Point(292, 20)
        Me.rdbTodo.Name = "rdbTodo"
        Me.rdbTodo.Size = New System.Drawing.Size(55, 17)
        Me.rdbTodo.TabIndex = 0
        Me.rdbTodo.TabStop = true
        Me.rdbTodo.Text = "Todos"
        Me.rdbTodo.UseVisualStyleBackColor = true
        '
        'grdTrazaExpedientesCom
        '
        Me.grdTrazaExpedientesCom.AllowUserToAddRows = false
        Me.grdTrazaExpedientesCom.AllowUserToDeleteRows = false
        Me.grdTrazaExpedientesCom.AllowUserToResizeColumns = false
        Me.grdTrazaExpedientesCom.AllowUserToResizeRows = false
        Me.grdTrazaExpedientesCom.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.grdTrazaExpedientesCom.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.grdTrazaExpedientesCom.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.grdTrazaExpedientesCom.Enabled = false
        Me.grdTrazaExpedientesCom.Location = New System.Drawing.Point(6, 6)
        Me.grdTrazaExpedientesCom.Name = "grdTrazaExpedientesCom"
        Me.grdTrazaExpedientesCom.Size = New System.Drawing.Size(1054, 57)
        Me.grdTrazaExpedientesCom.TabIndex = 1
        '
        'tbcFATrace
        '
        Me.tbcFATrace.Controls.Add(Me.TabPage3)
        Me.tbcFATrace.Controls.Add(Me.TabPage4)
        Me.tbcFATrace.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tbcFATrace.Location = New System.Drawing.Point(0, 59)
        Me.tbcFATrace.Name = "tbcFATrace"
        Me.tbcFATrace.SelectedIndex = 0
        Me.tbcFATrace.Size = New System.Drawing.Size(1074, 593)
        Me.tbcFATrace.TabIndex = 2
        '
        'TabPage3
        '
        Me.TabPage3.Controls.Add(Me.grdTrazaLog)
        Me.TabPage3.Controls.Add(Me.grdTrazaLectura)
        Me.TabPage3.Controls.Add(Me.pnlInicial)
        Me.TabPage3.Location = New System.Drawing.Point(4, 22)
        Me.TabPage3.Name = "TabPage3"
        Me.TabPage3.Padding = New System.Windows.Forms.Padding(3, 3, 3, 3)
        Me.TabPage3.Size = New System.Drawing.Size(1066, 567)
        Me.TabPage3.TabIndex = 0
        Me.TabPage3.Text = "Traza de Lectura de Airs"
        Me.TabPage3.UseVisualStyleBackColor = true
        '
        'grdTrazaLog
        '
        Me.grdTrazaLog.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom)  _
            Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.grdTrazaLog.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.DisplayedCells
        Me.grdTrazaLog.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.grdTrazaLog.Location = New System.Drawing.Point(6, 166)
        Me.grdTrazaLog.Name = "grdTrazaLog"
        Me.grdTrazaLog.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.grdTrazaLog.Size = New System.Drawing.Size(1052, 392)
        Me.grdTrazaLog.TabIndex = 0
        '
        'grdTrazaLectura
        '
        Me.grdTrazaLectura.AllowUserToAddRows = false
        Me.grdTrazaLectura.AllowUserToDeleteRows = false
        Me.grdTrazaLectura.AllowUserToResizeColumns = false
        Me.grdTrazaLectura.AllowUserToResizeRows = false
        Me.grdTrazaLectura.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.grdTrazaLectura.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.grdTrazaLectura.Enabled = false
        Me.grdTrazaLectura.Location = New System.Drawing.Point(6, 6)
        Me.grdTrazaLectura.Name = "grdTrazaLectura"
        Me.grdTrazaLectura.Size = New System.Drawing.Size(1052, 57)
        Me.grdTrazaLectura.TabIndex = 0
        '
        'pnlInicial
        '
        Me.pnlInicial.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.pnlInicial.Controls.Add(Me.txtPNR)
        Me.pnlInicial.Controls.Add(Me.Label6)
        Me.pnlInicial.Controls.Add(Me.btnLimpiar)
        Me.pnlInicial.Controls.Add(Me.btnActualizar)
        Me.pnlInicial.Controls.Add(Me.Label2)
        Me.pnlInicial.Controls.Add(Me.Label3)
        Me.pnlInicial.Controls.Add(Me.dteFechaIni)
        Me.pnlInicial.Controls.Add(Me.dteFechaFin)
        Me.pnlInicial.Controls.Add(Me.cboGDS)
        Me.pnlInicial.Controls.Add(Me.Label5)
        Me.pnlInicial.Location = New System.Drawing.Point(6, 69)
        Me.pnlInicial.Name = "pnlInicial"
        Me.pnlInicial.Size = New System.Drawing.Size(1052, 91)
        Me.pnlInicial.TabIndex = 1
        Me.pnlInicial.TabStop = false
        Me.pnlInicial.Text = "Criterios de Selección"
        '
        'txtPNR
        '
        Me.txtPNR.Location = New System.Drawing.Point(327, 54)
        Me.txtPNR.MaxLength = 6
        Me.txtPNR.Name = "txtPNR"
        Me.txtPNR.Size = New System.Drawing.Size(100, 20)
        Me.txtPNR.TabIndex = 24
        '
        'Label6
        '
        Me.Label6.AutoSize = true
        Me.Label6.Location = New System.Drawing.Point(324, 25)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(30, 13)
        Me.Label6.TabIndex = 23
        Me.Label6.Text = "PNR"
        '
        'btnLimpiar
        '
        Me.btnLimpiar.Location = New System.Drawing.Point(433, 56)
        Me.btnLimpiar.Name = "btnLimpiar"
        Me.btnLimpiar.Size = New System.Drawing.Size(83, 21)
        Me.btnLimpiar.TabIndex = 17
        Me.btnLimpiar.Text = "Limpiar"
        Me.btnLimpiar.UseVisualStyleBackColor = true
        '
        'btnActualizar
        '
        Me.btnActualizar.Location = New System.Drawing.Point(433, 25)
        Me.btnActualizar.Name = "btnActualizar"
        Me.btnActualizar.Size = New System.Drawing.Size(83, 21)
        Me.btnActualizar.TabIndex = 0
        Me.btnActualizar.Text = "Actualizar"
        Me.btnActualizar.UseVisualStyleBackColor = true
        '
        'Label2
        '
        Me.Label2.AutoSize = true
        Me.Label2.Location = New System.Drawing.Point(120, 25)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(59, 13)
        Me.Label2.TabIndex = 13
        Me.Label2.Text = "Fecha final"
        '
        'Label3
        '
        Me.Label3.AutoSize = true
        Me.Label3.Location = New System.Drawing.Point(8, 25)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(67, 13)
        Me.Label3.TabIndex = 14
        Me.Label3.Text = "Fecha Inicial"
        '
        'dteFechaIni
        '
        Me.dteFechaIni.CustomFormat = "dd/MM/yyyy"
        Me.dteFechaIni.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dteFechaIni.Location = New System.Drawing.Point(11, 54)
        Me.dteFechaIni.Name = "dteFechaIni"
        Me.dteFechaIni.Size = New System.Drawing.Size(88, 20)
        Me.dteFechaIni.TabIndex = 11
        '
        'dteFechaFin
        '
        Me.dteFechaFin.CustomFormat = "dd/MM/yyyy"
        Me.dteFechaFin.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dteFechaFin.Location = New System.Drawing.Point(125, 54)
        Me.dteFechaFin.Name = "dteFechaFin"
        Me.dteFechaFin.RightToLeftLayout = true
        Me.dteFechaFin.Size = New System.Drawing.Size(88, 20)
        Me.dteFechaFin.TabIndex = 12
        '
        'cboGDS
        '
        Me.cboGDS.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboGDS.FormattingEnabled = true
        Me.cboGDS.Location = New System.Drawing.Point(235, 54)
        Me.cboGDS.Name = "cboGDS"
        Me.cboGDS.Size = New System.Drawing.Size(88, 21)
        Me.cboGDS.TabIndex = 16
        '
        'Label5
        '
        Me.Label5.AutoSize = true
        Me.Label5.Location = New System.Drawing.Point(232, 25)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(30, 13)
        Me.Label5.TabIndex = 13
        Me.Label5.Text = "GDS"
        '
        'TabPage4
        '
        Me.TabPage4.Controls.Add(Me.grdListReference)
        Me.TabPage4.Controls.Add(Me.grbCriterios)
        Me.TabPage4.Controls.Add(Me.grdTrazaExpedientesCom)
        Me.TabPage4.Location = New System.Drawing.Point(4, 22)
        Me.TabPage4.Name = "TabPage4"
        Me.TabPage4.Padding = New System.Windows.Forms.Padding(3, 3, 3, 3)
        Me.TabPage4.Size = New System.Drawing.Size(1066, 567)
        Me.TabPage4.TabIndex = 1
        Me.TabPage4.Text = "Traza Documentos Automáticos"
        Me.TabPage4.UseVisualStyleBackColor = true
        '
        'cboDesgin
        '
        Me.cboDesgin.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboDesgin.Location = New System.Drawing.Point(490, 29)
        Me.cboDesgin.Name = "cboDesgin"
        Me.cboDesgin.Size = New System.Drawing.Size(144, 21)
        Me.cboDesgin.TabIndex = 27
        '
        'tlpMessages
        '
        Me.tlpMessages.AutoPopDelay = 5000
        Me.tlpMessages.BackColor = System.Drawing.SystemColors.ControlLight
        Me.tlpMessages.InitialDelay = 200
        Me.tlpMessages.IsBalloon = true
        Me.tlpMessages.ReshowDelay = 100
        Me.tlpMessages.ToolTipIcon = System.Windows.Forms.ToolTipIcon.Info
        Me.tlpMessages.ToolTipTitle = "Recuerde que..."
        '
        'frmFAManagement
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.AutoSize = false
        Me.Controls.Add(Me.tbcFATrace)
        Me.Name = "frmFAManagement"
        Me.Size = New System.Drawing.Size(1074, 652)
        Me.Controls.SetChildIndex(Me.tbcFATrace, 0)
        CType(Me.grdListReference,System.ComponentModel.ISupportInitialize).EndInit
        Me.grbCriterios.ResumeLayout(false)
        Me.grbCriterios.PerformLayout
        CType(Me.grdTrazaExpedientesCom,System.ComponentModel.ISupportInitialize).EndInit
        Me.tbcFATrace.ResumeLayout(false)
        Me.TabPage3.ResumeLayout(false)
        CType(Me.grdTrazaLog,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.grdTrazaLectura,System.ComponentModel.ISupportInitialize).EndInit
        Me.pnlInicial.ResumeLayout(false)
        Me.pnlInicial.PerformLayout
        Me.TabPage4.ResumeLayout(false)
        Me.ResumeLayout(false)

End Sub

#End Region

#Region "Variable"
		Private mintRowCount As Integer
		Private mintReferenceID As Integer
		Private dsInvoice As DataSet
		Private dsInvoiceC As DataSet
		Private MontoLetras As String
		Private oReference As Billing.clsReference
		Public Event MostrarFacturas(ByVal FileIds As ArrayList, ByVal strCustomerDoc As String)
		Private mstrUser As String
		Public Property User As String
			Get
				Return mstrUser
			End Get
			Set(value As String)
				mstrUser = value
			End Set
		End Property

#End Region

		Private Sub frmFAManagement_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load


			gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
			gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
			gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
			gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
			gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
			gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
			gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
			gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)

			gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
			gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
			gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)

			Call gTlbSaveToolBarState(Me.Name)
			oReference = New Billing.clsReference
			oReference.UdlFileName = gstrBackOfficeUDLName
			oReference.TravelAgencyBranchId = gintTravelAgencyBranchID
			Me.cboTipoDoc.DataSource = oReference.ListTipoDoc().Tables(0)
			Me.cboTipoDoc.DisplayMember = "Descripcion"
			Me.cboTipoDoc.ValueMember = "ID"

			Dim objDb As New DB_Component_V2.DataBaseCompV2.clsDbOperation

			objDb.UDLFile = System.Environment.SystemDirectory & "/databasesConnections/" & gstrBackOfficeUDLName
			objDb.SPName = "SP_LIST_SALES_AGENT_EMPLOYEES_forDoc"
			objDb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
			oParams = New Collection

			If objDb.ExecuteSP(oParams) Then
				cboAgent.DataSource = objDb.Dataset.Tables(0)
				cboAgent.ValueMember = "ID"
				cboAgent.DisplayMember = "NAME"
			End If

			oReference = New Billing.clsReference
			oReference.UdlFileName = "BackOffice.udl"
			oReference.TravelAgencyBranchId = gintTravelAgencyBranchID
			Me.cboGDS.DataSource = oReference.LoadGDS().Tables(0)
			Me.cboGDS.DisplayMember = "GDS"
			Me.cboGDS.ValueMember = "ID"



			Me.cboGDS1.DataSource = oReference.LoadGDS().Tables(0)
			Me.cboGDS1.DisplayMember = "GDS"
			Me.cboGDS1.ValueMember = "ID"
			CompleteFiles()

		End Sub
		Private Sub CompleteFiles()
			oReference = New Billing.clsReference
			oReference.UdlFileName = gstrBackOfficeUDLName
			oReference.TravelAgencyBranchId = gintTravelAgencyBranchID
			oReference.CompleteFiles()
		End Sub
		Private Overloads Function AddParameter(ByVal Name As String, ByVal Value As Object, ByVal Type As DbType)
			Dim oParam As New SqlClient.SqlParameter(Name, Value)
			oParam.DbType = Type
			oParams.Add(oParam)

		End Function
		Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
			Select Case intButtomIndex
				Case 0 'Primero
					'Call gFirstitem(Me.grdListReference)
					'Call EditItem()
				Case 1 'Anterior
					' Call gPrevItem(Me.grdListReference)
					' Call EditItem()
				Case 2 'Siguiente
					'  Call gNextItem(Me.grdListReference, mintRowCount)
					' Call EditItem()
				Case 3 'Ultimo
					'    Call gLastItem(Me.grdListReference, mintRowCount)
					' Call EditItem()
				Case 4 ' Buscar
					' Call Search()
				Case 5 'Nuevo
					Call NewItem()
				Case 6 'Editar
					'  Call EditItem()


				Case 7 'Grabar
					' Call SaveItem()
				Case 8 'Deshacer
					Call gTlbActivateNavigation()

					'Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
					'Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
					'Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
					'Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)

					'Call gTlbSaveToolBarState(Me.Name)

					'Me.TabPage2.Enabled = False

					'Me.tabReferebce.SelectedTab = Me.TabPage1
				Case 9 'Borrar
					' Call Delete()
				Case 10 'Salir
					'Me.Close()
			End Select
		End Sub

		Private Sub NewItem()

		End Sub



		'Public Function PopulateSaveReference(ByVal intReferenceID As Integer) As Boolean
		'    Dim oReference As New Billing.clsReference

		'    oReference.ID = intReferenceID
		'    oReference.UdlFileName = gstrBackOfficeUDLName
		'    If oReference.Load Then
		'        Me.lblExpirationDate.Text = "Fecha Expiración: " & Format(oReference.ExpirationDate, "dd/MM/yyyy")
		'        Me.lblReferenceDate.Text = "Fecha Pre-Factura: " & Format(oReference.ReferenceDate, "dd/MM/yyy")
		'        Me.lblSalesManName.Text = "Vendedor: " & oReference.SalesManName
		'        Me.lblObservation.Text = "Observación: " & oReference.Observations
		'        Me.lblAgentName.Text = "Tiqueteador: " & oReference.AgentName
		'        Me.lblCoin.Text = "Moneda Pre-Factura: " & oReference.CoinIATACode
		'        Me.lblDocumentNumber.Text = "Identificación: " & oReference.DocumentNumber
		'        Me.lblCustomerName.Text = "Cliente: " & oReference.CustomerName

		'        Me.grdFilesDetails.DataSource = oReference.dsDetails
		'        With grdFilesDetails.TableStyles(0)
		'            .MappingName = oReference.dsDetails.TableName
		'            .GridColumnStyles(0).MappingName = "ProductName"
		'            .GridColumnStyles(1).MappingName = "AmadeusValidationValue"
		'            .GridColumnStyles(2).MappingName = "Pasajero"
		'            .GridColumnStyles(3).MappingName = "Fare"
		'            .GridColumnStyles(4).MappingName = "FareWithTaxes"
		'            .GridColumnStyles(5).MappingName = "ReasonCode"
		'            .GridColumnStyles(6).MappingName = "CostCenter"
		'            .GridColumnStyles(7).MappingName = "EmployeeName"
		'        End With
		'        Return True
		'    Else
		'        Return False
		'    End If
		'End Function

		Private Sub SaveItem()

		End Sub

		'Private Sub Search()
		'    If Me.tabReferebce.SelectedTab Is Me.TabPage1 Then
		'        Dim objForm As New frmSearchReference
		'        objForm.ShowDialog()
		'        If objForm.SearchOk Then
		'            If Not objForm.dsInvoice Is Nothing Then
		'                dsInvoice = objForm.dsInvoice
		'                mintRowCount = dsInvoice.Tables(0).Rows.Count - 1
		'                objForm = Nothing
		'                PopulateReferenceList(dsInvoice.Tables(0))
		'            Else
		'                MessageBox.Show("No se encontraron pre-facturas con los criterios seleccionados", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
		'            End If
		'        End If
		'    End If
		'End Sub

		'Private Sub PopulateReferenceList(ByVal dtReference As DataTable)
		'    Me.grdListReference.DataSource = dtReference
		'    With grdListReference.TableStyles(0)
		'        .MappingName = dtReference.TableName
		'        .GridColumnStyles(0).MappingName = "ReferenceNumber"
		'        .GridColumnStyles(1).MappingName = "Nombre"
		'        .GridColumnStyles(2).MappingName = "ReferenceDate"
		'        .GridColumnStyles(3).MappingName = "ExpirationDate"
		'        .GridColumnStyles(4).MappingName = "CoinIATACode"
		'        .GridColumnStyles(5).MappingName = "ReferenceValue"
		'        .GridColumnStyles(6).MappingName = "Estado"
		'    End With
		'End Sub

		'Private Sub Delete()
		'    Dim Result As Windows.Forms.DialogResult
		'    Dim State As String

		'    If Not IsNothing(Me.grdListReference.CurrentCell) And Me.grdListReference.VisibleRowCount > 0 Then
		'        State = dsInvoice.Tables(0).Rows(Me.grdListReference.CurrentCell.RowNumber).Item("Estado")
		'        If State = "ACTIVO" Then
		'            Result = MessageBox.Show("Se dispone a anular la Pre-Factura Actual" & vbNewLine _
		'            & "Este proceso no se puede deshacer, Desea Continuar?", "Ventas", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
		'            If Result = DialogResult.Yes Then
		'                mintReferenceID = dsInvoice.Tables(0).Rows(Me.grdListReference.CurrentCell.RowNumber).Item("ReferenceId")
		'                CancelReference(mintReferenceID)
		'            End If
		'        Else
		'            MessageBox.Show("No puede anular una pre-factura que no se encuentre activa", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
		'        End If
		'    End If
		'End Sub

		'Private Sub CancelReference(ByVal intReferenceID As Integer)
		'    Dim oReference As New Billing.clsReference
		'    Dim Result As Windows.Forms.DialogResult
		'    Dim ds As DataSet
		'    Dim bAnulTkt As Boolean
		'    oReference.ID = intReferenceID
		'    oReference.UdlFileName = gstrBackOfficeUDLName

		'    Result = MessageBox.Show("Desea anular los Tiquetes contenidos en la pre-factura?", "Ventas", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
		'    If Result = DialogResult.Yes Then bAnulTkt = True
		'    Try
		'        If oReference.Cancel(bAnulTkt) Then
		'            MessageBox.Show("Pre-Factura Anulada", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
		'            oReference.Number = dsInvoice.Tables(0).Rows(Me.grdListReference.CurrentCell.RowNumber).Item("ReferenceNumber")
		'            oReference.TravelAgencyBranchId = gintTravelAgencyBranchID
		'            ds = oReference.ListReference(False)
		'            PopulateReferenceList(ds.Tables(0))
		'        Else
		'            MessageBox.Show("Imposible Anular Pre-Factura", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
		'        End If
		'    Catch ex As Exception
		'        MessageBox.Show("Imposible Anular Pre-Factura", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
		'    End Try
		'End Sub

		Private Sub grdListReference_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs)
			' Call EditItem()
		End Sub

		Private Sub btnAceptar_Click(sender As System.Object, e As System.EventArgs) Handles btnAceptar.Click
			Dim intGDSID As Integer
			intGDSID = CInt(Me.cboGDS1.SelectedValue)
			oReference = New Billing.clsReference
			oReference.UdlFileName = gstrBackOfficeUDLName
			oReference.TravelAgencyBranchId = gintTravelAgencyBranchID
			Dim dsdatos As New DataSet
			If rdbTodo.Checked = True Then
				dsdatos = oReference.LoadPercentFiles("01/01/1900", "01/01/1900", intGDSID, 0, gintTravelAgencyBranchID)

			Else
				dsdatos = oReference.LoadPercentFiles(Me.dpRangeInitial.Value.Date, dpRangeFinally.Value.Date, intGDSID, 1, gintTravelAgencyBranchID)
				'grdTrazaExpedientesCom.DataSource = dsdatos
			End If
			grdTrazaExpedientesCom.DataSource = dsdatos.Tables(0)
			grdTrazaExpedientesCom.Columns(0).HeaderText = "Total Procesados"
			grdTrazaExpedientesCom.Columns(1).HeaderText = "Total Expedientes Completos"
			grdTrazaExpedientesCom.Columns(2).HeaderText = "Total Expedientes Incompletos"
			grdTrazaExpedientesCom.Columns(3).HeaderText = "Total Remisiones"

			Me.grdListReference.Refresh()
			Me.grdListReference.DataSource = Nothing
			Me.grdListReference.Columns.Clear()

			Dim intTipoDoc As Integer = Convert.ToInt32(Me.cboTipoDoc.SelectedValue)
			Dim intTipoGDS As Integer = Convert.ToInt32(Me.cboGDS1.SelectedValue)
			Dim intEmpAgentID As Integer = Convert.ToInt32(Me.cboAgent.SelectedValue)

			If rdbTodo.Checked = True Then
				Me.dsInvoice = oReference.ListFATrace(intTipoDoc, intTipoGDS, intEmpAgentID, Billing.clsReference.TipoQueryEnum.Todo, "01/01/1900", "01/01/1900", Billing.clsReference.ShowAllIssuesEnum.WithI, gintTravelAgencyBranchID)
			Else
				'Me.dsInvoice = oReference.ListFATrace(intTipoDoc, intTipoGDS, intEmpAgentID, Billing.clsReference.TipoQueryEnum.Todo, "01/01/1900", "01/01/1900", Billing.clsReference.ShowAllIssuesEnum.WithI, gintTravelAgencyBranchID)
				Me.dsInvoice = oReference.ListFATrace(intTipoDoc, intTipoGDS, intEmpAgentID, Billing.clsReference.TipoQueryEnum.Fechas, Me.dpRangeInitial.Value, Me.dpRangeFinally.Value, Billing.clsReference.ShowAllIssuesEnum.WithI, gintTravelAgencyBranchID)
			End If

			If IsNothing(dsInvoice) Then
				MessageBox.Show("No existen datos para la fecha seleccionada", "Documentador")
				Exit Sub
				'If dsInvoice.Tables.Count = 0 Then
				'    If dsInvoice.Tables(0).Rows.Count = 0 Then
				'        MessageBox.Show("No existen datos para la fecha seleccionada", "Documentador")
				'        Exit Sub
				'    End If
				'End If
			End If

			Me.grdListReference.DataSource = Me.dsInvoice.Tables(0)

			Dim objCellStyle As New System.Windows.Forms.DataGridViewCellStyle
			objCellStyle.BackColor = Drawing.Color.WhiteSmoke
			objCellStyle.SelectionForeColor = Drawing.Color.Black

			Me.grdListReference.Columns(9).DefaultCellStyle = objCellStyle
			Me.grdListReference.Columns(9).AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells
			Me.grdListReference.Columns(9).ToolTipText = "Doble clic para ver mas Información"
			Me.grdListReference.Columns(11).Visible = False
			Me.grdListReference.Columns(12).Visible = False

			If intGDSID = 1 Then
				Dim objCellStyledgc As New System.Windows.Forms.DataGridViewCellStyle
				objCellStyledgc.ForeColor = Drawing.Color.Blue
				objCellStyledgc.Font = New Font("Arial Narrow", 10, FontStyle.Underline)
				objCellStyledgc.Alignment = DataGridViewContentAlignment.MiddleCenter

				Me.grdListReference.Columns(13).DefaultCellStyle = objCellStyledgc
				Me.grdListReference.Columns(13).AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader
			Else
				Me.grdListReference.Columns(13).Visible = False
			End If
			Me.grdListReference.CancelEdit()

			Dim intIndice As Integer
			For intIndice = 0 To grdTrazaExpedientesCom.Columns.Count - 1
				grdTrazaExpedientesCom.Columns(intIndice).Width = 250
			Next

			If IsNothing(dsInvoice) Then
				cboOID.Visible = False
				lblOID.Visible = False
			Else
				Dim OID_Lst As New List(Of String)
				Dim OID_LstFinal As IEnumerable(Of String)

				For Each drRow As DataRow In Me.dsInvoice.Tables(0).Rows
					OID_Lst.Add(drRow.Item("OID").ToString())
				Next
				OID_LstFinal = OID_Lst.Distinct()
				cboOID.Items.Clear()

				For Each item As String In OID_LstFinal
					If String.IsNullOrEmpty(item) Then
						item = "Sin OID Definido"
					End If
					cboOID.Items.Add(item)
				Next
			End If

			'    If dsOIDTA.Tables.Count > 0 Then
			'        If dsOIDTA.Tables(0).Rows.Count > 0 Then
			'            cboOID.Visible = True
			'            lblOID.Visible = True
			'            cboOID.DataSource = dsOIDTA.Tables(0)
			'            Me.cboOID.DisplayMember = "OfficeID"
			'            Me.cboOID.ValueMember = "OfficeID"
			'        Else
			'            cboOID.Visible = False
			'            lblOID.Visible = False
			'        End If
			'        cboOID.Visible = True
			'        lblOID.Visible = True
			'        cboOID.DataSource = dsOIDTA.Tables(0)
			'        Me.cboOID.DisplayMember = "OfficeID"
			'        Me.cboOID.ValueMember = "OfficeID"
			'    Else
			'        cboOID.Visible = False
			'        lblOID.Visible = False
			'    End If


		End Sub

		Private Sub btnCustomerChange_Click(sender As System.Object, e As System.EventArgs)
			Dim cambiocliente = From Grilla In CType(grdListReference.DataSource, DataTable)
								Where Grilla.Item("Dummy") = True
								Select Grilla.Item("NumeroDocumento")

			Dim arrSel As New ArrayList

			For Each drRow As Integer In cambiocliente
				arrSel.Add(drRow)
			Next
			Dim frmChange As New frmChangeCustomer
			frmChange.FileIDs = arrSel
			frmChange.Parent = Me.ParentForm
			AddHandler frmChange.Salir, AddressOf Salir
			AddHandler frmChange.MostrarFacturas, AddressOf MostrarFactura

			frmChange.ShowDialog()
		End Sub
		Public Sub MostrarFactura(ByVal Fileids As ArrayList, ByVal strCustomerDoc As String)
			RaiseEvent MostrarFacturas(Fileids, strCustomerDoc)
		End Sub
		Public Sub Salir()
			Me.grdListReference.Refresh()
			Me.grdListReference.DataSource = Nothing
			Me.grdListReference.Columns.Clear()
			'Dim intGDSID As Integer
			'intGDSID = CInt(Me.cboGDS1.SelectedValue)
			'oReference = New Billing.clsReference
			'oReference.UdlFileName = gstrBackOfficeUDLName
			'oReference.TravelAgencyBranchId = gintTravelAgencyBranchID
			'Dim dsdatos As New DataSet
			'If rdbTodo.Checked = True Then
			'    dsdatos = oReference.LoadPercentFiles("01/01/1900", "01/01/1900", intGDSID, 0, gintTravelAgencyBranchID)

			'Else
			'    dsdatos = oReference.LoadPercentFiles(Me.dpRangeInitial.Value.Date, dpRangeFinally.Value.Date, intGDSID, 1, gintTravelAgencyBranchID)
			'    'grdTrazaExpedientesCom.DataSource = dsdatos
			'End If
			'grdTrazaExpedientesCom.DataSource = dsdatos.Tables(0)
			'grdTrazaExpedientesCom.Columns(0).HeaderText = "Total Procesados"
			'grdTrazaExpedientesCom.Columns(1).HeaderText = "Total Expedientes Completos"
			'grdTrazaExpedientesCom.Columns(2).HeaderText = "Total Expedientes Incompletos"
			'grdTrazaExpedientesCom.Columns(3).HeaderText = "Total Remisiones"

			'Dim intTipoDoc As Integer = Convert.ToInt32(Me.cboTipoDoc.SelectedValue)
			'Dim intTipoGDS As Integer = Convert.ToInt32(Me.cboGDS1.SelectedValue)
			'Dim intEmpAgentID As Integer = Convert.ToInt32(Me.cboAgent.SelectedValue)

			'If rdbTodo.Checked = True Then
			'    Me.dsInvoice = oReference.ListFATrace(intTipoDoc, intTipoGDS, intEmpAgentID, Billing.clsReference.TipoQueryEnum.Todo, "01/01/1900", "01/01/1900", Billing.clsReference.ShowAllIssuesEnum.WithI, gintTravelAgencyBranchID)
			'Else
			'    'Me.dsInvoice = oReference.ListFATrace(intTipoDoc, intTipoGDS, intEmpAgentID, Billing.clsReference.TipoQueryEnum.Todo, "01/01/1900", "01/01/1900", Billing.clsReference.ShowAllIssuesEnum.WithI, gintTravelAgencyBranchID)
			'    Me.dsInvoice = oReference.ListFATrace(intTipoDoc, intTipoGDS, intEmpAgentID, Billing.clsReference.TipoQueryEnum.Fechas, Me.dpRangeInitial.Value, Me.dpRangeFinally.Value, Billing.clsReference.ShowAllIssuesEnum.WithI, gintTravelAgencyBranchID)
			'End If

			'If dsInvoice.Tables.Count = 0 Then
			'    MessageBox.Show("No existen datos para la fecha seleccionada", "Documentador")
			'End If

			'Me.grdListReference.DataSource = Me.dsInvoice.Tables(0)

			'Dim objCellStyle As New System.Windows.Forms.DataGridViewCellStyle
			'objCellStyle.BackColor = Drawing.Color.WhiteSmoke

			'Me.grdListReference.Columns(9).DefaultCellStyle = objCellStyle
			'Me.grdListReference.Columns(9).Width = 300
			'Me.grdListReference.Columns(9).ToolTipText = "Doble clic para ver mas Información"
			'Me.grdListReference.Columns(10).Visible = False
			'Me.grdListReference.Columns(11).Visible = False

			'If intGDSID = 1 Then
			'    Dim objCellStyledgc As New System.Windows.Forms.DataGridViewCellStyle
			'    objCellStyledgc.ForeColor = Drawing.Color.Blue
			'    objCellStyledgc.Font = New Font("Arial Narrow", 10, FontStyle.Underline)
			'    objCellStyledgc.Alignment = DataGridViewContentAlignment.MiddleCenter

			'    Me.grdListReference.Columns(12).DefaultCellStyle = objCellStyledgc
			'    Me.grdListReference.Columns(12).AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader
			'Else
			'    Me.grdListReference.Columns(12).Visible = False
			'End If

			'Me.grdListReference.CancelEdit()
			'Dim intCols As Integer
			'Dim intIndice As Integer
			'For intIndice = 0 To grdTrazaExpedientesCom.Columns.Count - 1
			'    grdTrazaExpedientesCom.Columns(intIndice).Width = 250
			'Next

			Dim intGDSID As Integer
			intGDSID = CInt(Me.cboGDS1.SelectedValue)
			oReference = New Billing.clsReference
			oReference.UdlFileName = gstrBackOfficeUDLName
			oReference.TravelAgencyBranchId = gintTravelAgencyBranchID
			Dim dsdatos As New DataSet
			If rdbTodo.Checked = True Then
				dsdatos = oReference.LoadPercentFiles("01/01/1900", "01/01/1900", intGDSID, 0, gintTravelAgencyBranchID)

			Else
				dsdatos = oReference.LoadPercentFiles(Me.dpRangeInitial.Value.Date, dpRangeFinally.Value.Date, intGDSID, 1, gintTravelAgencyBranchID)
				'grdTrazaExpedientesCom.DataSource = dsdatos
			End If
			grdTrazaExpedientesCom.DataSource = dsdatos.Tables(0)
			grdTrazaExpedientesCom.Columns(0).HeaderText = "Total Procesados"
			grdTrazaExpedientesCom.Columns(1).HeaderText = "Total Expedientes Completos"
			grdTrazaExpedientesCom.Columns(2).HeaderText = "Total Expedientes Incompletos"
			grdTrazaExpedientesCom.Columns(3).HeaderText = "Total Remisiones"

			Me.grdListReference.Refresh()
			Me.grdListReference.DataSource = Nothing
			Me.grdListReference.Columns.Clear()

			Dim intTipoDoc As Integer = Convert.ToInt32(Me.cboTipoDoc.SelectedValue)
			Dim intTipoGDS As Integer = Convert.ToInt32(Me.cboGDS1.SelectedValue)
			Dim intEmpAgentID As Integer = Convert.ToInt32(Me.cboAgent.SelectedValue)

			If rdbTodo.Checked = True Then
				Me.dsInvoice = oReference.ListFATrace(intTipoDoc, intTipoGDS, intEmpAgentID, Billing.clsReference.TipoQueryEnum.Todo, "01/01/1900", "01/01/1900", Billing.clsReference.ShowAllIssuesEnum.WithI, gintTravelAgencyBranchID)
			Else
				'Me.dsInvoice = oReference.ListFATrace(intTipoDoc, intTipoGDS, intEmpAgentID, Billing.clsReference.TipoQueryEnum.Todo, "01/01/1900", "01/01/1900", Billing.clsReference.ShowAllIssuesEnum.WithI, gintTravelAgencyBranchID)
				Me.dsInvoice = oReference.ListFATrace(intTipoDoc, intTipoGDS, intEmpAgentID, Billing.clsReference.TipoQueryEnum.Fechas, Me.dpRangeInitial.Value, Me.dpRangeFinally.Value, Billing.clsReference.ShowAllIssuesEnum.WithI, gintTravelAgencyBranchID)
			End If

			If IsNothing(dsInvoice) Then
				MessageBox.Show("No existen datos para la fecha seleccionada", "Documentador")
				Exit Sub
				'If dsInvoice.Tables.Count = 0 Then
				'    If dsInvoice.Tables(0).Rows.Count = 0 Then
				'        MessageBox.Show("No existen datos para la fecha seleccionada", "Documentador")
				'        Exit Sub
				'    End If
				'End If
			End If

			Me.grdListReference.DataSource = Me.dsInvoice.Tables(0)

			Dim objCellStyle As New System.Windows.Forms.DataGridViewCellStyle
			objCellStyle.BackColor = Drawing.Color.WhiteSmoke
			objCellStyle.SelectionForeColor = Drawing.Color.Black

			Me.grdListReference.Columns(9).DefaultCellStyle = objCellStyle
			Me.grdListReference.Columns(9).AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells
			Me.grdListReference.Columns(9).ToolTipText = "Doble clic para ver mas Información"
			Me.grdListReference.Columns(11).Visible = False
			Me.grdListReference.Columns(12).Visible = False

			If intGDSID = 1 Then
				Dim objCellStyledgc As New System.Windows.Forms.DataGridViewCellStyle
				objCellStyledgc.ForeColor = Drawing.Color.Blue
				objCellStyledgc.Font = New Font("Arial Narrow", 10, FontStyle.Underline)
				objCellStyledgc.Alignment = DataGridViewContentAlignment.MiddleCenter

				Me.grdListReference.Columns(13).DefaultCellStyle = objCellStyledgc
				Me.grdListReference.Columns(13).AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader
			Else
				Me.grdListReference.Columns(13).Visible = False
			End If
			Me.grdListReference.CancelEdit()

			Dim intIndice As Integer
			For intIndice = 0 To grdTrazaExpedientesCom.Columns.Count - 1
				grdTrazaExpedientesCom.Columns(intIndice).Width = 250
			Next

			If IsNothing(dsInvoice) Then
				cboOID.Visible = False
				lblOID.Visible = False
			Else
				Dim OID_Lst As New List(Of String)
				Dim OID_LstFinal As IEnumerable(Of String)

				For Each drRow As DataRow In Me.dsInvoice.Tables(0).Rows
					OID_Lst.Add(drRow.Item("OID").ToString())
				Next
				OID_LstFinal = OID_Lst.Distinct()
				cboOID.Items.Clear()

				For Each item As String In OID_LstFinal
					If String.IsNullOrEmpty(item) Then
						item = "Sin OID Definido"
					End If
					cboOID.Items.Add(item)
				Next
			End If

			'    If dsOIDTA.Tables.Count > 0 Then
			'        If dsOIDTA.Tables(0).Rows.Count > 0 Then
			'            cboOID.Visible = True
			'            lblOID.Visible = True
			'            cboOID.DataSource = dsOIDTA.Tables(0)
			'            Me.cboOID.DisplayMember = "OfficeID"
			'            Me.cboOID.ValueMember = "OfficeID"
			'        Else
			'            cboOID.Visible = False
			'            lblOID.Visible = False
			'        End If
			'        cboOID.Visible = True
			'        lblOID.Visible = True
			'        cboOID.DataSource = dsOIDTA.Tables(0)
			'        Me.cboOID.DisplayMember = "OfficeID"
			'        Me.cboOID.ValueMember = "OfficeID"
			'    Else
			'        cboOID.Visible = False
			'        lblOID.Visible = False
			'    End If
		End Sub
		Private Sub RadioButton1_CheckedChanged(sender As System.Object, e As System.EventArgs) Handles RadioButton1.CheckedChanged
			Me.dpRangeFinally.Visible = True
			Me.dpRangeInitial.Visible = True
			Me.lblDesde.Visible = True
			Me.lblHasta.Visible = True
		End Sub

		Private Sub rdbTodo_CheckedChanged(sender As System.Object, e As System.EventArgs) Handles rdbTodo.CheckedChanged
			Me.dpRangeFinally.Visible = False
			Me.dpRangeInitial.Visible = False
			Me.lblDesde.Visible = False
			Me.lblHasta.Visible = False
		End Sub

		Private Sub Button1_Click(sender As System.Object, e As System.EventArgs) Handles btnActualizar.Click
			Dim intGDSID As Integer
			Try
				intGDSID = CInt(Me.cboGDS.SelectedValue)
				oReference = New Billing.clsReference
				oReference.UdlFileName = "BackOffice.udl"
				oReference.TravelAgencyBranchId = gintTravelAgencyBranchID

				Dim dsdatos As New DataSet
				dsdatos = oReference.ListAirLog(Me.dteFechaIni.Value.Date, dteFechaFin.Value.Date, intGDSID, gintTravelAgencyBranchID)
				If Not IsNothing(dsdatos) Then
					If dsdatos.Tables.Count > 0 Then
						If dsdatos.Tables(0).Rows.Count = 0 Then
							MessageBox.Show("No existen datos para la fecha seleccionada", "Documentador")
						End If
					End If
				End If

				Me.grdTrazaLog.DataSource = dsdatos.Tables(0)
				dsdatos = New DataSet
				dsdatos = oReference.LoadPercent(Me.dteFechaIni.Value.Date, dteFechaFin.Value.Date, intGDSID, gintTravelAgencyBranchID)
				grdTrazaLectura.DataSource = dsdatos.Tables(0)

				grdTrazaLectura.Columns(0).HeaderText = "Total Leídos"
				grdTrazaLectura.Columns(1).HeaderText = "Documentos Generados (Exp. Completos, Incompletos y Remisiones)"
				grdTrazaLectura.Columns(1).Width = 400
				grdTrazaLectura.Columns(3).HeaderText = "Porcentaje Procesados"
				grdTrazaLectura.Columns(3).Width = 250
				grdTrazaLectura.Columns(4).HeaderText = "Porcentaje Fallídos"
				grdTrazaLectura.Columns(4).Width = 250

				grdTrazaLog.Columns(7).Width = 500
			Catch ex As Exception

			End Try


		End Sub

		Private Sub grdListReference_CellContentClick(sender As Object, e As System.Windows.Forms.DataGridViewCellEventArgs) Handles grdListReference.CellContentClick
			Dim senderGrid = DirectCast(sender, DataGridView)
			If e.ColumnIndex > 0 Then
				If CType(senderGrid.Columns(e.ColumnIndex), DataGridViewColumn).Index = 13 Then
					Dim frmAirView As New frmelAir

					Dim strFilename As String
					strFilename = Me.grdListReference.Item(1, Me.grdListReference.CurrentCell.RowIndex).Value.ToString()
					Dim strFileText As String
					strFileText = Me.grdListReference.Item(12, Me.grdListReference.CurrentCell.RowIndex).Value.ToString()
					frmAirView.FileName = strFilename
					frmAirView.Filetext = strFileText
					frmAirView.ShowDialog()
				End If
			End If


		End Sub
		Private Sub grdListReference_DoubleClick1(sender As Object, e As System.EventArgs) Handles grdListReference.DoubleClick
			Dim intIndice As Integer
			Dim arrSel As ArrayList
			Dim arrSelIssues As ArrayList

			If IsNothing(grdListReference.DataSource) Then
				Exit Sub
			Else
				Try
					If (CType(grdListReference.DataSource, DataTable).Rows.Count = 0) Then
						Exit Sub
					End If
				Catch ex As Exception
					If (CType(grdListReference.DataSource, DataView).ToTable.Rows.Count = 0) Then
						Exit Sub
					End If
				End Try

			End If

			Dim intTipoDoc As Integer
			intTipoDoc = CInt(cboTipoDoc.SelectedValue)
			If intTipoDoc = 2 Or intTipoDoc = 3 Then
				Exit Sub
			End If

			Dim intFileID As Integer
			intFileID = CInt(Me.grdListReference.Item(8, Me.grdListReference.CurrentCell.RowIndex).Value)

			oReference = New Billing.clsReference
			oReference.UdlFileName = "BackOffice.udl"
			oReference.TravelAgencyBranchId = gintTravelAgencyBranchID
			oReference.UpdateFileIssues(intFileID)

			Dim strFile() As String = CStr(Me.grdListReference.Item(11, Me.grdListReference.CurrentCell.RowIndex).Value).Split(",")
			arrSelIssues = New ArrayList
			For intIndice = 0 To strFile.Length - 1
				If Not String.IsNullOrEmpty(strFile(intIndice)) Then
					arrSelIssues.Add(strFile(intIndice))
				End If
			Next

			arrSel = New ArrayList
			arrSel.Add(intFileID)

			Dim frmChange As New frmChangeCustomer
			frmChange.FileIDs = arrSel
			frmChange.FileID = intFileID
			AddHandler frmChange.Salir, AddressOf Salir

			oReference = New Billing.clsReference
			oReference.UdlFileName = "BackOffice.udl"
			oReference.TravelAgencyBranchId = gintTravelAgencyBranchID

			frmChange.CustomerID = oReference.LoadCustomerIDFromFileID(intFileID)
			frmChange.User = mstrUser
			frmChange.IssuesIDs = arrSelIssues
			frmChange.Parent = Me.ParentForm
			'AddHandler frmChange.Salir, AddressOf Salir
			AddHandler frmChange.MostrarFacturas, AddressOf MostrarFactura

			frmChange.ShowDialog()
		End Sub

		Private Sub btnLimpiar_Click(sender As System.Object, e As System.EventArgs) Handles btnLimpiar.Click
			Me.grdTrazaLog.DataSource = Nothing
			Me.grdTrazaLectura.DataSource = Nothing
		End Sub





		Private Sub RadioButton2_CheckedChanged(sender As System.Object, e As System.EventArgs)
			Me.dpRangeFinally.Visible = True
			Me.dpRangeInitial.Visible = True
			Me.lblDesde.Visible = True
			Me.lblHasta.Visible = True
		End Sub



		Private Sub Button1_Click_1(sender As System.Object, e As System.EventArgs) Handles Button1.Click
			Me.grdTrazaExpedientesCom.DataSource = Nothing
			Me.grdListReference.DataSource = Nothing
		End Sub
		Private Sub TextBox1_TextChanged(sender As Object, e As System.EventArgs) Handles TextBox1.TextChanged
			'Dim workRow() As DataRow
			'workRow = CType(grdListReference.DataSource, DataTable).Select("PNR like '" & TextBox1.Text & "%'")

			'Dim dtDatos As New DataTable
			'For Each dtRow As DataRow In workRow
			'    Dim a As DataRow
			'    a = dtRow
			'    dtDatos.Rows.Add(a)
			'Next

			'Me.grdListReference.DataSource = workRow
			'dtDatos = Nothing



			Dim dv As DataView
			Try
				dv = New DataView(CType(grdListReference.DataSource, DataTable), "PNR like '" & TextBox1.Text & "%'", "Fecha Desc", DataViewRowState.CurrentRows)
				grdListReference.DataSource = dv
			Catch ex As Exception
				dv = New DataView(CType(grdListReference.DataSource, DataView).ToTable, "PNR like '" & TextBox1.Text & "%'", "Fecha Desc", DataViewRowState.CurrentRows)
				grdListReference.DataSource = dv
			End Try




			'Dim dv As DataView
			'dv = New DataView(ds.Tables(0), "type = 'business' ", "type Desc", DataViewRowState.CurrentRows)
			'DataGridView1.DataSource = dv



		End Sub

		Private Sub txtPNR_TextChanged(sender As System.Object, e As System.EventArgs) Handles txtPNR.TextChanged
			Dim dv As DataView
			Try
				dv = New DataView(CType(grdTrazaLog.DataSource, DataTable), "PNR like '" & txtPNR.Text & "%'", "FechaLectura Desc", DataViewRowState.CurrentRows)
				grdTrazaLog.DataSource = dv
			Catch ex As Exception
				dv = New DataView(CType(grdTrazaLog.DataSource, DataView).ToTable, "PNR like '" & txtPNR.Text & "%'", "FechaLectura Desc", DataViewRowState.CurrentRows)
				grdTrazaLog.DataSource = dv
			End Try
		End Sub




		Private Sub cboDiseño_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) Handles cboDesgin.SelectedIndexChanged


		End Sub

		Private Sub rdbFecHaG_CheckedChanged(sender As System.Object, e As System.EventArgs)


		End Sub

		Private Sub rdbTodosG_CheckedChanged(sender As System.Object, e As System.EventArgs)

		End Sub

		Private Sub grdListReference_CellPainting(sender As System.Object, e As System.Windows.Forms.DataGridViewCellPaintingEventArgs) Handles grdListReference.CellPainting
			If (e.ColumnIndex = -1 Or e.RowIndex = -1) Then
				Exit Sub
			End If

			If (grdListReference.Columns(e.ColumnIndex).Name = "Button") Then
				Dim ico As Image = Image.FromFile(Application.StartupPath & "\Images\airplane94.png", True)
				'e.Paint(e.CellBounds, DataGridViewPaintParts.All)
				'e.Graphics.FillRectangle(Brushes.Magenta, e.CellBounds.Left + 10, e.CellBounds.Top + 5, 10, 10)
				e.Graphics.DrawImage(ico, e.CellBounds.Left + 2, e.CellBounds.Top + 2, 18, 18)
				e.Handled = True

			End If
		End Sub

		Private Sub grdTrazaLog_MouseClick(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles grdTrazaLog.MouseClick
			Dim intGDSID As Integer
			intGDSID = CInt(Me.cboGDS.SelectedValue)
			If intGDSID = 1 Then
				Me.tlpMessages.SetToolTip(Me.grdTrazaLog, "Procesado(Expediente Completo o Remisión):" & vbCrLf &
									  "Archivo AIR/Sabre que cumple con todos los Remarks" & vbCrLf &
									  "            " & vbCrLf &
									  "Procesado(Expediente Incompleto):" & vbCrLf &
									  "Archivo AIR/Sabre que no cumple con los Remarks Obligatorios" & vbCrLf &
									  "            " & vbCrLf &
									  "Remarks(Obligatorios)" & vbCrLf &
									  "RM*TIPODOC --Tipo Documento" & vbCrLf &
									  "RM*NUM -- Número Documento" & vbCrLf &
									  "RM*CC -- Centro de Costo(Corporativo)" & vbCrLf &
									  "RM*ID -- ID Empleado(Corporativo)" & vbCrLf &
									  "RM*RV -- Razon de Viaje(Corporativo)" & vbCrLf &
									  "RM*OS -- Orden de Servicio(Corporativo)" & vbCrLf &
									  "            " & vbCrLf &
									  "Remarks(Opcionales)" & vbCrLf &
									  "RM*DT -- Destino" & vbCrLf &
									  "RM*TV -- Tipo Viaje" & vbCrLf &
									  "RM*SUCURSAL --Sucursal")
			End If

		End Sub




		Private Sub grdListReference_CellMouseEnter(sender As System.Object, e As System.Windows.Forms.DataGridViewCellEventArgs) Handles grdListReference.CellMouseEnter

			Dim senderGrid = DirectCast(sender, DataGridView)

			If e.ColumnIndex > 0 Then
				If CType(senderGrid.Columns(e.ColumnIndex), DataGridViewColumn).Index = 13 Then
					grdListReference.Cursor = Cursors.Hand
				Else
					grdListReference.Cursor = Cursors.Default
				End If
			End If


		End Sub

		'Private Sub txtOID_TextChanged(sender As System.Object, e As System.EventArgs)
		'    Dim dv As DataView
		'    Try
		'        dv = New DataView(CType(grdListReference.DataSource, DataTable), "OID like '" & txtOID.Text & "%'", "Fecha Desc", DataViewRowState.CurrentRows)
		'        grdListReference.DataSource = dv
		'    Catch ex As Exception
		'        dv = New DataView(CType(grdListReference.DataSource, DataView).ToTable, "OID like '" & txtOID.Text & "%'", "Fecha Desc", DataViewRowState.CurrentRows)
		'        grdListReference.DataSource = dv
		'    End Try
		'End Sub

		Private Sub cboOID_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) Handles cboOID.SelectedIndexChanged
			Dim dv As DataView
			Dim OID As String
			If cboOID.SelectedItem Is Nothing Then
				OID = ""
			Else
				If cboOID.SelectedItem.ToString() = "Sin OID Definido" Then
					OID = ""
				Else
					OID = cboOID.SelectedItem.ToString()
				End If
			End If

			Try
				dv = New DataView(CType(grdListReference.DataSource, DataTable), "OID = '" & OID & "'", "Fecha Desc", DataViewRowState.CurrentRows)
				grdListReference.DataSource = dv
			Catch ex As Exception
				dv = New DataView(CType(grdListReference.DataSource, DataView).ToTable, "OID = '" & OID & "'", "Fecha Desc", DataViewRowState.CurrentRows)
				grdListReference.DataSource = dv
			End Try
		End Sub
	End Class

End Namespace
