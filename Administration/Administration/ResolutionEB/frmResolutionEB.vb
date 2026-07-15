Imports System.Collections.Generic
Imports System.Configuration
Imports System.Globalization
Imports System.Text.RegularExpressions
Imports System.Windows.Forms
Imports AmadeusApi
Imports BackOffice.Backoffice
Imports WebServiceSupplierEB


Namespace Administration
    Public Class frmResolutionEB
        Inherits IntegraMenuUserC.ucIntegraBase

        Friend WithEvents TabListDetailEB As Windows.Forms.TabControl
        Friend WithEvents TabListEB As Windows.Forms.TabPage
        Friend WithEvents TabDetailEB As Windows.Forms.TabPage
        Private mintRowCount As Integer
        Private InvoiceMax As Integer
        Private mintTABID As Integer
        Private errorMessageWS As String = ""
        Private mresolutionIDfromText As Integer = 0
        Friend WithEvents CheckBoxContingencia As CheckBox
        Friend WithEvents TextBoxTecnic As TextBox
        Private resolutionPast As List(Of String)
        Private travidToText As Integer
        Private api As clsAmadeusApi = New clsAmadeusApi
        Public Event Desechar(ByVal TagID As Integer)

        Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmSupportDocument))
            Me.TabListDetailEB = New System.Windows.Forms.TabControl()
            Me.TabListEB = New System.Windows.Forms.TabPage()
            Me.grdListEB = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
            Me.TabDetailEB = New System.Windows.Forms.TabPage()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.GroupBox2 = New System.Windows.Forms.GroupBox()
            Me.TextBoxNoFac = New System.Windows.Forms.TextBox()
            Me.DateTimeNotify = New System.Windows.Forms.DateTimePicker()
            Me.RadioButton2 = New System.Windows.Forms.RadioButton()
            Me.RadioButton1 = New System.Windows.Forms.RadioButton()
            Me.CheckBoxContingencia = New System.Windows.Forms.CheckBox()
            Me.LabelTecnicPass = New IntegraMenuUserC.uscLabel()
            Me.TextBoxTecnic = New System.Windows.Forms.TextBox()
            Me.DateTimeResolution = New System.Windows.Forms.DateTimePicker()
            Me.Label9 = New IntegraMenuUserC.uscLabel()
            Me.DateTimeTo = New System.Windows.Forms.DateTimePicker()
            Me.DateTimeSince = New System.Windows.Forms.DateTimePicker()
            Me.TextBoxRanF = New System.Windows.Forms.TextBox()
            Me.TextBoxRanI = New System.Windows.Forms.TextBox()
            Me.TextBoxPref = New System.Windows.Forms.TextBox()
            Me.TextBoxNumberResolution = New System.Windows.Forms.TextBox()
            Me.Label7 = New IntegraMenuUserC.uscLabel()
            Me.Label6 = New IntegraMenuUserC.uscLabel()
            Me.Label5 = New IntegraMenuUserC.uscLabel()
            Me.Label4 = New IntegraMenuUserC.uscLabel()
            Me.Label3 = New IntegraMenuUserC.uscLabel()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.cboSucursal = New System.Windows.Forms.ComboBox()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.TabPage1 = New System.Windows.Forms.TabPage()
            Me.GroupBoxResolutinConfig = New System.Windows.Forms.GroupBox()
            Me.GroupBox3 = New System.Windows.Forms.GroupBox()
            Me.GroupBox4 = New System.Windows.Forms.GroupBox()
            Me.LabDateTo = New IntegraMenuUserC.uscLabel()
            Me.LabDateSince = New IntegraMenuUserC.uscLabel()
            Me.LabRanFin = New IntegraMenuUserC.uscLabel()
            Me.LabRanIn = New IntegraMenuUserC.uscLabel()
            Me.LabPrefix = New IntegraMenuUserC.uscLabel()
            Me.LabNumRes = New IntegraMenuUserC.uscLabel()
            Me.LabDateRes = New IntegraMenuUserC.uscLabel()
            Me.CheckBox7 = New System.Windows.Forms.CheckBox()
            Me.CheckBox6 = New System.Windows.Forms.CheckBox()
            Me.CheckBox5 = New System.Windows.Forms.CheckBox()
            Me.CheckBox4 = New System.Windows.Forms.CheckBox()
            Me.CheckBox3 = New System.Windows.Forms.CheckBox()
            Me.CheckBox2 = New System.Windows.Forms.CheckBox()
            Me.CheckBox1 = New System.Windows.Forms.CheckBox()
            Me.TextBoxFinalResolution = New System.Windows.Forms.TextBox()
            Me.TextBoxAgency = New System.Windows.Forms.TextBox()
            Me.Label8 = New IntegraMenuUserC.uscLabel()
            Me.TabListDetailEB.SuspendLayout()
            Me.TabListEB.SuspendLayout()
            CType(Me.grdListEB, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.TabDetailEB.SuspendLayout()
            Me.GroupBox1.SuspendLayout()
            Me.GroupBox2.SuspendLayout()
            Me.TabPage1.SuspendLayout()
            Me.GroupBoxResolutinConfig.SuspendLayout()
            Me.GroupBox3.SuspendLayout()
            Me.GroupBox4.SuspendLayout()
            Me.SuspendLayout()
            ''
            ''imageList1
            ''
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
            'TabListDetailEB
            '
            Me.TabListDetailEB.Controls.Add(Me.TabListEB)
            Me.TabListDetailEB.Controls.Add(Me.TabDetailEB)
            Me.TabListDetailEB.Controls.Add(Me.TabPage1)
            Me.TabListDetailEB.Dock = System.Windows.Forms.DockStyle.Fill
            Me.TabListDetailEB.Location = New System.Drawing.Point(0, 59)
            Me.TabListDetailEB.Name = "TabListDetailEB"
            Me.TabListDetailEB.SelectedIndex = 0
            Me.TabListDetailEB.Size = New System.Drawing.Size(895, 509)
            Me.TabListDetailEB.TabIndex = 10
            '
            'TabListEB
            '
            Me.TabListEB.BackColor = System.Drawing.Color.White
            Me.TabListEB.Controls.Add(Me.grdListEB)
            Me.TabListEB.Location = New System.Drawing.Point(4, 26)
            Me.TabListEB.Name = "TabListEB"
            Me.TabListEB.Padding = New System.Windows.Forms.Padding(3, 3, 3, 3)
            Me.TabListEB.Size = New System.Drawing.Size(887, 479)
            Me.TabListEB.TabIndex = 0
            Me.TabListEB.Text = "Lista"
            '
            'grdListEB
            '
            Me.grdListEB.DataMember = ""
            Me.grdListEB.Dock = System.Windows.Forms.DockStyle.Fill
            Me.grdListEB.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdListEB.ImeMode = System.Windows.Forms.ImeMode.NoControl
            Me.grdListEB.Location = New System.Drawing.Point(3, 3)
            Me.grdListEB.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.grdListEB.Name = "grdListEB"
            Me.grdListEB.ReadOnly = True
            Me.grdListEB.Size = New System.Drawing.Size(881, 473)
            Me.grdListEB.TabIndex = 1
            Me.grdListEB.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
            '
            'DataGridTableStyle1
            '
            Me.DataGridTableStyle1.DataGrid = Me.grdListEB
            Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'TabDetailEB
            '
            Me.TabDetailEB.Controls.Add(Me.GroupBox1)
            Me.TabDetailEB.Location = New System.Drawing.Point(4, 26)
            Me.TabDetailEB.Name = "TabDetailEB"
            Me.TabDetailEB.Padding = New System.Windows.Forms.Padding(3, 3, 3, 3)
            Me.TabDetailEB.Size = New System.Drawing.Size(887, 479)
            Me.TabDetailEB.TabIndex = 1
            Me.TabDetailEB.Text = "Detalle"
            Me.TabDetailEB.UseVisualStyleBackColor = True
            '
            'GroupBox1
            '
            Me.GroupBox1.BackColor = System.Drawing.Color.WhiteSmoke
            Me.GroupBox1.Controls.Add(Me.GroupBox2)
            Me.GroupBox1.Controls.Add(Me.CheckBoxContingencia)
            Me.GroupBox1.Controls.Add(Me.LabelTecnicPass)
            Me.GroupBox1.Controls.Add(Me.TextBoxTecnic)
            Me.GroupBox1.Controls.Add(Me.DateTimeResolution)
            Me.GroupBox1.Controls.Add(Me.Label9)
            Me.GroupBox1.Controls.Add(Me.DateTimeTo)
            Me.GroupBox1.Controls.Add(Me.DateTimeSince)
            Me.GroupBox1.Controls.Add(Me.TextBoxRanF)
            Me.GroupBox1.Controls.Add(Me.TextBoxRanI)
            Me.GroupBox1.Controls.Add(Me.TextBoxPref)
            Me.GroupBox1.Controls.Add(Me.TextBoxNumberResolution)
            Me.GroupBox1.Controls.Add(Me.Label7)
            Me.GroupBox1.Controls.Add(Me.Label6)
            Me.GroupBox1.Controls.Add(Me.Label5)
            Me.GroupBox1.Controls.Add(Me.Label4)
            Me.GroupBox1.Controls.Add(Me.Label3)
            Me.GroupBox1.Controls.Add(Me.Label2)
            Me.GroupBox1.Controls.Add(Me.cboSucursal)
            Me.GroupBox1.Controls.Add(Me.Label1)
            Me.GroupBox1.Dock = System.Windows.Forms.DockStyle.Fill
            Me.GroupBox1.Location = New System.Drawing.Point(3, 3)
            Me.GroupBox1.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Padding = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.GroupBox1.Size = New System.Drawing.Size(881, 473)
            Me.GroupBox1.TabIndex = 1
            Me.GroupBox1.TabStop = False
            '
            'GroupBox2
            '
            Me.GroupBox2.Controls.Add(Me.TextBoxNoFac)
            Me.GroupBox2.Controls.Add(Me.DateTimeNotify)
            Me.GroupBox2.Controls.Add(Me.RadioButton2)
            Me.GroupBox2.Controls.Add(Me.RadioButton1)
            Me.GroupBox2.Location = New System.Drawing.Point(56, 328)
            Me.GroupBox2.Name = "GroupBox2"
            Me.GroupBox2.Size = New System.Drawing.Size(736, 129)
            Me.GroupBox2.TabIndex = 21
            Me.GroupBox2.TabStop = False
            Me.GroupBox2.Text = "Notificación Vencimiento de Resolución"
            '
            'TextBoxNoFac
            '
            Me.TextBoxNoFac.Location = New System.Drawing.Point(333, 85)
            Me.TextBoxNoFac.MaxLength = 16
            Me.TextBoxNoFac.Name = "TextBoxNoFac"
            Me.TextBoxNoFac.Size = New System.Drawing.Size(217, 23)
            Me.TextBoxNoFac.TabIndex = 22
            Me.TextBoxNoFac.Visible = False
            '
            'DateTimeNotify
            '
            Me.DateTimeNotify.CustomFormat = "yyyy-MM-dd"
            Me.DateTimeNotify.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.DateTimeNotify.Location = New System.Drawing.Point(333, 37)
            Me.DateTimeNotify.Name = "DateTimeNotify"
            Me.DateTimeNotify.Size = New System.Drawing.Size(217, 23)
            Me.DateTimeNotify.TabIndex = 22
            Me.DateTimeNotify.Value = New Date(2018, 2, 26, 10, 57, 54, 0)
            Me.DateTimeNotify.Visible = False
            '
            'RadioButton2
            '
            Me.RadioButton2.AutoSize = True
            Me.RadioButton2.Location = New System.Drawing.Point(57, 88)
            Me.RadioButton2.Name = "RadioButton2"
            Me.RadioButton2.Size = New System.Drawing.Size(164, 21)
            Me.RadioButton2.TabIndex = 1
            Me.RadioButton2.TabStop = True
            Me.RadioButton2.Text = "Cantidad de Facturas"
            Me.RadioButton2.UseVisualStyleBackColor = True
            '
            'RadioButton1
            '
            Me.RadioButton1.AutoSize = True
            Me.RadioButton1.Location = New System.Drawing.Point(57, 39)
            Me.RadioButton1.Name = "RadioButton1"
            Me.RadioButton1.Size = New System.Drawing.Size(68, 21)
            Me.RadioButton1.TabIndex = 0
            Me.RadioButton1.TabStop = True
            Me.RadioButton1.Text = "Fecha"
            Me.RadioButton1.UseVisualStyleBackColor = True
            '
            'CheckBoxContingencia
            '
            Me.CheckBoxContingencia.AutoSize = True
            Me.CheckBoxContingencia.Location = New System.Drawing.Point(679, 116)
            Me.CheckBoxContingencia.Name = "CheckBoxContingencia"
            Me.CheckBoxContingencia.Size = New System.Drawing.Size(112, 21)
            Me.CheckBoxContingencia.TabIndex = 20
            Me.CheckBoxContingencia.Text = "Contingencia"
            Me.CheckBoxContingencia.UseVisualStyleBackColor = True
            '
            'LabelTecnicPass
            '
            Me.LabelTecnicPass.AutoSize = True
            Me.LabelTecnicPass.Location = New System.Drawing.Point(53, 292)
            Me.LabelTecnicPass.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.LabelTecnicPass.Name = "LabelTecnicPass"
            Me.LabelTecnicPass.Size = New System.Drawing.Size(101, 17)
            Me.LabelTecnicPass.TabIndex = 19
            Me.LabelTecnicPass.Text = "Clave Técnica:"
            '
            'TextBoxTecnic
            '
            Me.TextBoxTecnic.Location = New System.Drawing.Point(251, 288)
            Me.TextBoxTecnic.MaxLength = 64
            Me.TextBoxTecnic.Name = "TextBoxTecnic"
            Me.TextBoxTecnic.Size = New System.Drawing.Size(541, 23)
            Me.TextBoxTecnic.TabIndex = 18
            '
            'DateTimeResolution
            '
            Me.DateTimeResolution.CustomFormat = "yyyy-MM-dd"
            Me.DateTimeResolution.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.DateTimeResolution.Location = New System.Drawing.Point(251, 85)
            Me.DateTimeResolution.Name = "DateTimeResolution"
            Me.DateTimeResolution.Size = New System.Drawing.Size(217, 23)
            Me.DateTimeResolution.TabIndex = 11
            Me.DateTimeResolution.Value = New Date(2018, 3, 6, 0, 0, 0, 0)
            '
            'Label9
            '
            Me.Label9.AutoSize = True
            Me.Label9.Location = New System.Drawing.Point(53, 86)
            Me.Label9.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label9.Name = "Label9"
            Me.Label9.Size = New System.Drawing.Size(145, 17)
            Me.Label9.TabIndex = 18
            Me.Label9.Text = "Fecha de Resolución:"
            '
            'DateTimeTo
            '
            Me.DateTimeTo.CustomFormat = "yyyy-MM-dd"
            Me.DateTimeTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.DateTimeTo.Location = New System.Drawing.Point(251, 259)
            Me.DateTimeTo.Name = "DateTimeTo"
            Me.DateTimeTo.Size = New System.Drawing.Size(217, 23)
            Me.DateTimeTo.TabIndex = 17
            Me.DateTimeTo.Value = New Date(2018, 2, 26, 10, 57, 54, 0)
            '
            'DateTimeSince
            '
            Me.DateTimeSince.CustomFormat = "yyyy-MM-dd"
            Me.DateTimeSince.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.DateTimeSince.Location = New System.Drawing.Point(251, 230)
            Me.DateTimeSince.Name = "DateTimeSince"
            Me.DateTimeSince.Size = New System.Drawing.Size(217, 23)
            Me.DateTimeSince.TabIndex = 16
            Me.DateTimeSince.Value = New Date(2018, 2, 26, 10, 57, 54, 0)
            '
            'TextBoxRanF
            '
            Me.TextBoxRanF.Location = New System.Drawing.Point(251, 201)
            Me.TextBoxRanF.MaxLength = 16
            Me.TextBoxRanF.Name = "TextBoxRanF"
            Me.TextBoxRanF.Size = New System.Drawing.Size(217, 23)
            Me.TextBoxRanF.TabIndex = 15
            '
            'TextBoxRanI
            '
            Me.TextBoxRanI.Location = New System.Drawing.Point(251, 173)
            Me.TextBoxRanI.MaxLength = 16
            Me.TextBoxRanI.Name = "TextBoxRanI"
            Me.TextBoxRanI.Size = New System.Drawing.Size(217, 23)
            Me.TextBoxRanI.TabIndex = 14
            '
            'TextBoxPref
            '
            Me.TextBoxPref.Location = New System.Drawing.Point(251, 143)
            Me.TextBoxPref.MaxLength = 4
            Me.TextBoxPref.Name = "TextBoxPref"
            Me.TextBoxPref.Size = New System.Drawing.Size(111, 23)
            Me.TextBoxPref.TabIndex = 13
            '
            'TextBoxNumberResolution
            '
            Me.TextBoxNumberResolution.Location = New System.Drawing.Point(251, 114)
            Me.TextBoxNumberResolution.MaxLength = 16
            Me.TextBoxNumberResolution.Name = "TextBoxNumberResolution"
            Me.TextBoxNumberResolution.Size = New System.Drawing.Size(388, 23)
            Me.TextBoxNumberResolution.TabIndex = 12
            '
            'Label7
            '
            Me.Label7.AutoSize = True
            Me.Label7.Location = New System.Drawing.Point(53, 259)
            Me.Label7.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label7.Name = "Label7"
            Me.Label7.Size = New System.Drawing.Size(146, 17)
            Me.Label7.TabIndex = 9
            Me.Label7.Text = "Fecha vigencia hasta:"
            '
            'Label6
            '
            Me.Label6.AutoSize = True
            Me.Label6.Location = New System.Drawing.Point(53, 230)
            Me.Label6.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label6.Name = "Label6"
            Me.Label6.Size = New System.Drawing.Size(150, 17)
            Me.Label6.TabIndex = 8
            Me.Label6.Text = "Fecha vigencia desde:"
            '
            'Label5
            '
            Me.Label5.AutoSize = True
            Me.Label5.Location = New System.Drawing.Point(53, 201)
            Me.Label5.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label5.Name = "Label5"
            Me.Label5.Size = New System.Drawing.Size(88, 17)
            Me.Label5.TabIndex = 7
            Me.Label5.Text = "Rango Final:"
            '
            'Label4
            '
            Me.Label4.AutoSize = True
            Me.Label4.Location = New System.Drawing.Point(53, 173)
            Me.Label4.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label4.Name = "Label4"
            Me.Label4.Size = New System.Drawing.Size(93, 17)
            Me.Label4.TabIndex = 6
            Me.Label4.Text = "Rango Inicial:"
            '
            'Label3
            '
            Me.Label3.AutoSize = True
            Me.Label3.Location = New System.Drawing.Point(53, 143)
            Me.Label3.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label3.Name = "Label3"
            Me.Label3.Size = New System.Drawing.Size(52, 17)
            Me.Label3.TabIndex = 5
            Me.Label3.Text = "Prefijo:"
            '
            'Label2
            '
            Me.Label2.AutoSize = True
            Me.Label2.Location = New System.Drawing.Point(53, 116)
            Me.Label2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(156, 17)
            Me.Label2.TabIndex = 4
            Me.Label2.Text = "Número de Resolución:"
            '
            'cboSucursal
            '
            Me.cboSucursal.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboSucursal.Enabled = False
            Me.cboSucursal.FormattingEnabled = True
            Me.cboSucursal.Location = New System.Drawing.Point(251, 54)
            Me.cboSucursal.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.cboSucursal.Name = "cboSucursal"
            Me.cboSucursal.Size = New System.Drawing.Size(388, 25)
            Me.cboSucursal.TabIndex = 10
            '
            'Label1
            '
            Me.Label1.AutoSize = True
            Me.Label1.Location = New System.Drawing.Point(53, 56)
            Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(67, 17)
            Me.Label1.TabIndex = 0
            Me.Label1.Text = "Sucursal:"
            '
            'TabPage1
            '
            Me.TabPage1.Controls.Add(Me.GroupBoxResolutinConfig)
            Me.TabPage1.Location = New System.Drawing.Point(4, 26)
            Me.TabPage1.Name = "TabPage1"
            Me.TabPage1.Padding = New System.Windows.Forms.Padding(3, 3, 3, 3)
            Me.TabPage1.Size = New System.Drawing.Size(887, 479)
            Me.TabPage1.TabIndex = 2
            Me.TabPage1.Text = "Resolución Factura"
            Me.TabPage1.UseVisualStyleBackColor = True
            '
            'GroupBoxResolutinConfig
            '
            Me.GroupBoxResolutinConfig.Controls.Add(Me.GroupBox3)
            Me.GroupBoxResolutinConfig.Controls.Add(Me.TextBoxAgency)
            Me.GroupBoxResolutinConfig.Controls.Add(Me.Label8)
            Me.GroupBoxResolutinConfig.Location = New System.Drawing.Point(5, 7)
            Me.GroupBoxResolutinConfig.Name = "GroupBoxResolutinConfig"
            Me.GroupBoxResolutinConfig.Size = New System.Drawing.Size(875, 439)
            Me.GroupBoxResolutinConfig.TabIndex = 0
            Me.GroupBoxResolutinConfig.TabStop = False
            '
            'GroupBox3
            '
            Me.GroupBox3.Controls.Add(Me.GroupBox4)
            Me.GroupBox3.Controls.Add(Me.TextBoxFinalResolution)
            Me.GroupBox3.Location = New System.Drawing.Point(5, 67)
            Me.GroupBox3.Name = "GroupBox3"
            Me.GroupBox3.Size = New System.Drawing.Size(863, 366)
            Me.GroupBox3.TabIndex = 2
            Me.GroupBox3.TabStop = False
            Me.GroupBox3.Text = "Resolución DIAN para facturación electrónica "
            '
            'GroupBox4
            '
            Me.GroupBox4.Controls.Add(Me.LabDateTo)
            Me.GroupBox4.Controls.Add(Me.LabDateSince)
            Me.GroupBox4.Controls.Add(Me.LabRanFin)
            Me.GroupBox4.Controls.Add(Me.LabRanIn)
            Me.GroupBox4.Controls.Add(Me.LabPrefix)
            Me.GroupBox4.Controls.Add(Me.LabNumRes)
            Me.GroupBox4.Controls.Add(Me.LabDateRes)
            Me.GroupBox4.Controls.Add(Me.CheckBox7)
            Me.GroupBox4.Controls.Add(Me.CheckBox6)
            Me.GroupBox4.Controls.Add(Me.CheckBox5)
            Me.GroupBox4.Controls.Add(Me.CheckBox4)
            Me.GroupBox4.Controls.Add(Me.CheckBox3)
            Me.GroupBox4.Controls.Add(Me.CheckBox2)
            Me.GroupBox4.Controls.Add(Me.CheckBox1)
            Me.GroupBox4.Location = New System.Drawing.Point(487, 37)
            Me.GroupBox4.Name = "GroupBox4"
            Me.GroupBox4.Size = New System.Drawing.Size(371, 286)
            Me.GroupBox4.TabIndex = 1
            Me.GroupBox4.TabStop = False
            Me.GroupBox4.Text = "Campos resolución vigente"
            '
            'LabDateTo
            '
            Me.LabDateTo.AutoSize = True
            Me.LabDateTo.Location = New System.Drawing.Point(141, 213)
            Me.LabDateTo.Name = "LabDateTo"
            Me.LabDateTo.Size = New System.Drawing.Size(0, 17)
            Me.LabDateTo.TabIndex = 13
            '
            'LabDateSince
            '
            Me.LabDateSince.AutoSize = True
            Me.LabDateSince.Location = New System.Drawing.Point(141, 186)
            Me.LabDateSince.Name = "LabDateSince"
            Me.LabDateSince.Size = New System.Drawing.Size(0, 17)
            Me.LabDateSince.TabIndex = 12
            '
            'LabRanFin
            '
            Me.LabRanFin.AutoSize = True
            Me.LabRanFin.Location = New System.Drawing.Point(115, 160)
            Me.LabRanFin.Name = "LabRanFin"
            Me.LabRanFin.Size = New System.Drawing.Size(0, 17)
            Me.LabRanFin.TabIndex = 11
            '
            'LabRanIn
            '
            Me.LabRanIn.AutoSize = True
            Me.LabRanIn.Location = New System.Drawing.Point(125, 132)
            Me.LabRanIn.Name = "LabRanIn"
            Me.LabRanIn.Size = New System.Drawing.Size(0, 17)
            Me.LabRanIn.TabIndex = 10
            '
            'LabPrefix
            '
            Me.LabPrefix.AutoSize = True
            Me.LabPrefix.Location = New System.Drawing.Point(81, 105)
            Me.LabPrefix.Name = "LabPrefix"
            Me.LabPrefix.Size = New System.Drawing.Size(0, 17)
            Me.LabPrefix.TabIndex = 9
            '
            'LabNumRes
            '
            Me.LabNumRes.AutoSize = True
            Me.LabNumRes.Location = New System.Drawing.Point(189, 78)
            Me.LabNumRes.Name = "LabNumRes"
            Me.LabNumRes.Size = New System.Drawing.Size(0, 17)
            Me.LabNumRes.TabIndex = 8
            '
            'LabDateRes
            '
            Me.LabDateRes.AutoSize = True
            Me.LabDateRes.Location = New System.Drawing.Point(179, 51)
            Me.LabDateRes.Name = "LabDateRes"
            Me.LabDateRes.Size = New System.Drawing.Size(0, 17)
            Me.LabDateRes.TabIndex = 7
            '
            'CheckBox7
            '
            Me.CheckBox7.AutoSize = True
            Me.CheckBox7.Location = New System.Drawing.Point(5, 212)
            Me.CheckBox7.Name = "CheckBox7"
            Me.CheckBox7.Size = New System.Drawing.Size(142, 21)
            Me.CheckBox7.TabIndex = 6
            Me.CheckBox7.Text = "Fecha Vig Hasta :"
            Me.CheckBox7.UseVisualStyleBackColor = True
            '
            'CheckBox6
            '
            Me.CheckBox6.AutoSize = True
            Me.CheckBox6.Location = New System.Drawing.Point(5, 184)
            Me.CheckBox6.Name = "CheckBox6"
            Me.CheckBox6.Size = New System.Drawing.Size(146, 21)
            Me.CheckBox6.TabIndex = 5
            Me.CheckBox6.Text = "Fecha Vig Desde :"
            Me.CheckBox6.UseVisualStyleBackColor = True
            '
            'CheckBox5
            '
            Me.CheckBox5.AutoSize = True
            Me.CheckBox5.Location = New System.Drawing.Point(5, 158)
            Me.CheckBox5.Name = "CheckBox5"
            Me.CheckBox5.Size = New System.Drawing.Size(114, 21)
            Me.CheckBox5.TabIndex = 4
            Me.CheckBox5.Text = "Rango Final :"
            Me.CheckBox5.UseVisualStyleBackColor = True
            '
            'CheckBox4
            '
            Me.CheckBox4.AutoSize = True
            Me.CheckBox4.Location = New System.Drawing.Point(5, 131)
            Me.CheckBox4.Name = "CheckBox4"
            Me.CheckBox4.Size = New System.Drawing.Size(119, 21)
            Me.CheckBox4.TabIndex = 3
            Me.CheckBox4.Text = "Rango Inicial :"
            Me.CheckBox4.UseVisualStyleBackColor = True
            '
            'CheckBox3
            '
            Me.CheckBox3.AutoSize = True
            Me.CheckBox3.Location = New System.Drawing.Point(5, 105)
            Me.CheckBox3.Name = "CheckBox3"
            Me.CheckBox3.Size = New System.Drawing.Size(74, 21)
            Me.CheckBox3.TabIndex = 2
            Me.CheckBox3.Text = "Prefijo:"
            Me.CheckBox3.UseVisualStyleBackColor = True
            '
            'CheckBox2
            '
            Me.CheckBox2.AutoSize = True
            Me.CheckBox2.Location = New System.Drawing.Point(5, 77)
            Me.CheckBox2.Name = "CheckBox2"
            Me.CheckBox2.Size = New System.Drawing.Size(178, 21)
            Me.CheckBox2.TabIndex = 1
            Me.CheckBox2.Text = "Número de Resolución:"
            Me.CheckBox2.UseVisualStyleBackColor = True
            '
            'CheckBox1
            '
            Me.CheckBox1.AutoSize = True
            Me.CheckBox1.Location = New System.Drawing.Point(5, 50)
            Me.CheckBox1.Name = "CheckBox1"
            Me.CheckBox1.Size = New System.Drawing.Size(167, 21)
            Me.CheckBox1.TabIndex = 0
            Me.CheckBox1.Text = "Fecha de Resolución:"
            Me.CheckBox1.UseVisualStyleBackColor = True
            '
            'TextBoxFinalResolution
            '
            Me.TextBoxFinalResolution.Location = New System.Drawing.Point(23, 37)
            Me.TextBoxFinalResolution.Multiline = True
            Me.TextBoxFinalResolution.Name = "TextBoxFinalResolution"
            Me.TextBoxFinalResolution.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
            Me.TextBoxFinalResolution.Size = New System.Drawing.Size(457, 286)
            Me.TextBoxFinalResolution.TabIndex = 0
            '
            'TextBoxAgency
            '
            Me.TextBoxAgency.Location = New System.Drawing.Point(117, 22)
            Me.TextBoxAgency.Name = "TextBoxAgency"
            Me.TextBoxAgency.Size = New System.Drawing.Size(591, 23)
            Me.TextBoxAgency.TabIndex = 1
            '
            'Label8
            '
            Me.Label8.AutoSize = True
            Me.Label8.Location = New System.Drawing.Point(27, 27)
            Me.Label8.Name = "Label8"
            Me.Label8.Size = New System.Drawing.Size(67, 17)
            Me.Label8.TabIndex = 0
            Me.Label8.Text = "Agencia: "
            '
            'frmResolutionEB
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 17.0!)
            Me.Controls.Add(Me.TabListDetailEB)
            Me.Name = "frmResolutionEB"
            Me.Size = New System.Drawing.Size(895, 568)
            Me.Controls.SetChildIndex(Me.TabListDetailEB, 0)
            Me.TabListDetailEB.ResumeLayout(False)
            Me.TabListEB.ResumeLayout(False)
            CType(Me.grdListEB, System.ComponentModel.ISupportInitialize).EndInit()
            Me.TabDetailEB.ResumeLayout(False)
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            Me.GroupBox2.ResumeLayout(False)
            Me.GroupBox2.PerformLayout()
            Me.TabPage1.ResumeLayout(False)
            Me.GroupBoxResolutinConfig.ResumeLayout(False)
            Me.GroupBoxResolutinConfig.PerformLayout()
            Me.GroupBox3.ResumeLayout(False)
            Me.GroupBox3.PerformLayout()
            Me.GroupBox4.ResumeLayout(False)
            Me.GroupBox4.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

        Friend WithEvents grdListEB As Windows.Forms.DataGrid



        Friend WithEvents GroupBox1 As Windows.Forms.GroupBox
        Friend WithEvents cboSucursal As Windows.Forms.ComboBox
        Friend WithEvents TextBoxNumberResolution As Windows.Forms.TextBox
        Friend WithEvents TextBoxRanF As Windows.Forms.TextBox
        Friend WithEvents TextBoxRanI As Windows.Forms.TextBox
        Friend WithEvents TextBoxPref As Windows.Forms.TextBox
        Friend WithEvents DateTimeSince As Windows.Forms.DateTimePicker
        Friend WithEvents DateTimeTo As Windows.Forms.DateTimePicker

        Public Property MintRowCount1 As Integer
            Get
                Return mintRowCount
            End Get
            Set(value As Integer)
                mintRowCount = value
            End Set
        End Property

        Public Property ResolutionIDfromText As Integer
            Get
                Return mresolutionIDfromText
            End Get
            Set(value As Integer)
                mresolutionIDfromText = value
            End Set
        End Property

        Public Sub New()
            InitializeComponent()
        End Sub
        Private Sub frmResolutionEB_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            Try
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)

                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)

                gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
                gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)

                If Not api.ExistTag("alkosto", "1") Then
                    LabelTecnicPass.Visible = False
                    TextBoxTecnic.Visible = False
                    TextBoxTecnic.Enabled = False

                End If


                Call gTlbSaveToolBarState(Me.Name)

                Me.TabListDetailEB.Enabled = True

                Call ListTravelAgencyBranch()
                Call ListGrilla()
            Catch ex As Exception
                MsgBox(ex.InnerException)
            End Try

        End Sub

        Private Sub ListGrilla()
            Dim objAppParamByTAB As New TravelAgencies.ResolutionBE
            Dim dsResolution As New DataSet

            Try
                objAppParamByTAB.MstrUdlFileName1 = gstrBackOfficeUDLName
                dsResolution = objAppParamByTAB.List


                dsResolution.Tables(0).TableName = "ResolutionsFE"

                MintRowCount1 = dsResolution.Tables(0).Rows.Count - 1


                Me.grdListEB.DataSource = dsResolution.Tables(0)

                Me.grdListEB.TableStyles(0).MappingName = dsResolution.Tables(0).TableName
                Me.grdListEB.TableStyles(0).GridColumnStyles(0).MappingName = "ResolutionID"
                Me.grdListEB.TableStyles(0).GridColumnStyles(0).HeaderText = "Id"

                Me.grdListEB.TableStyles(0).GridColumnStyles(1).MappingName = "Name"
                Me.grdListEB.TableStyles(0).GridColumnStyles(1).HeaderText = "Sucursal"
                Me.grdListEB.TableStyles(0).GridColumnStyles(1).Width = 180

                Me.grdListEB.TableStyles(0).GridColumnStyles(2).MappingName = "Tipo"
                Me.grdListEB.TableStyles(0).GridColumnStyles(2).HeaderText = "Tipo"
                Me.grdListEB.TableStyles(0).GridColumnStyles(2).Width = 180

                Me.grdListEB.TableStyles(0).GridColumnStyles(3).MappingName = "Numero"
                Me.grdListEB.TableStyles(0).GridColumnStyles(3).HeaderText = "No Resolución"
                Me.grdListEB.TableStyles(0).GridColumnStyles(3).Width = 180



                Me.grdListEB.TableStyles(0).GridColumnStyles(4).MappingName = "FechaResolucion"
                Me.grdListEB.TableStyles(0).GridColumnStyles(4).HeaderText = "Fecha Resolución"
                Me.grdListEB.TableStyles(0).GridColumnStyles(4).Width = 180
                Me.grdListEB.TableStyles(0).GridColumnStyles(6).MappingName = "RangoInicial"
                Me.grdListEB.TableStyles(0).GridColumnStyles(6).HeaderText = "Rango Inicial"
                Me.grdListEB.TableStyles(0).GridColumnStyles(6).Width = 180
                Me.grdListEB.TableStyles(0).GridColumnStyles(7).MappingName = "RangoFinal"
                Me.grdListEB.TableStyles(0).GridColumnStyles(7).HeaderText = "Rango Final"
                Me.grdListEB.TableStyles(0).GridColumnStyles(7).Width = 180
                Me.grdListEB.TableStyles(0).GridColumnStyles(8).MappingName = "FecVigenciaDesde"
                Me.grdListEB.TableStyles(0).GridColumnStyles(8).HeaderText = "Fecha Vigencia Desde"
                Me.grdListEB.TableStyles(0).GridColumnStyles(8).Width = 180
                Me.grdListEB.TableStyles(0).GridColumnStyles(9).MappingName = "FecVigenciaHasta"
                Me.grdListEB.TableStyles(0).GridColumnStyles(9).HeaderText = "Fecha Vigencia Hasta"
                Me.grdListEB.TableStyles(0).GridColumnStyles(9).Width = 180

                Me.grdListEB.TableStyles(0).GridColumnStyles(10).MappingName = "ClaveTecnica"
                Me.grdListEB.TableStyles(0).GridColumnStyles(10).HeaderText = "Clave Técnica"
                Me.grdListEB.TableStyles(0).GridColumnStyles(10).Width = 0

                Me.grdListEB.TableStyles(0).GridColumnStyles(11).MappingName = "travelAgenId"
                Me.grdListEB.TableStyles(0).GridColumnStyles(11).HeaderText = "travel id"
                Me.grdListEB.TableStyles(0).GridColumnStyles(11).Width = 0

                Me.grdListEB.TableStyles(0).GridColumnStyles(12).MappingName = "DateValidation"
                Me.grdListEB.TableStyles(0).GridColumnStyles(12).Width = 0

                Me.grdListEB.TableStyles(0).GridColumnStyles(13).MappingName = "InvoiceNumValidation"
                Me.grdListEB.TableStyles(0).GridColumnStyles(13).Width = 0



            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objAppParamByTAB = Nothing
            End Try

        End Sub

        Private Sub ListTravelAgencyBranch()
            Dim objTAB As New TravelAgencies.clsTravelAgencyBranches
            Dim dsTAB As New DataSet

            Try
                objTAB.UdlFileName = gstrBackOfficeUDLName
                objTAB.AgencyID = 0
                objTAB.CompanyID = 0
                objTAB.Name = ""

                dsTAB = objTAB.List()

                Me.cboSucursal.DataSource = Nothing
                Me.cboSucursal.DataSource = dsTAB.Tables(0)
                Me.cboSucursal.DisplayMember = "Name"
                Me.cboSucursal.ValueMember = "ID"
                Me.cboSucursal.SelectedValue = gintTravelAgencyBranchID

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objTAB = Nothing
            End Try
        End Sub
        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                    Call gFirstitem(Me.grdListEB)
                    Call EditItem()
                Case 1 'Anterior
                    Call gPrevItem(Me.grdListEB)
                    Call EditItem()
                Case 2 'Siguiente
                    Call gNextItem(Me.grdListEB, mintRowCount)
                    Call EditItem()
                Case 3 'Ultimo
                    Call gLastItem(Me.grdListEB, mintRowCount)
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

                    Me.cboSucursal.Enabled = True
                    Me.TabDetailEB.Enabled = True
                    Me.TabListDetailEB.SelectedTab = Me.TabDetailEB

                Case 7 'Grabar
                    Call SaveItem()
                Case 8 'DesHacer
                    Call gTlbActivateNavigation()

                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

                    Call gTlbSaveToolBarState(Me.Name)


                    Me.TabDetailEB.Enabled = False
                    Me.TabListDetailEB.SelectedTab = Me.TabListEB

                Case 10 'Exit
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub
        Private Sub LimpiarCampos()
            For Each control As Windows.Forms.Control In Me.GroupBox1.Controls
                If TypeOf (control) Is System.Windows.Forms.TextBox Then
                    CType(control, TextBox).Text = ""
                End If

            Next
            CheckBoxContingencia.Enabled = True
            CheckBoxContingencia.Checked = False

        End Sub

        Private Sub setDateTab()
            DateTimeSince.Value = DateTime.Now()
            DateTimeTo.Value = DateTime.Now()
            DateTimeResolution.Value = DateTime.Now()
        End Sub

        Private Sub NewItem()
            mintTABID = 0
            resolutionPast = Nothing
            setDateTab()
            LimpiarCampos()

            Me.TabDetailEB.Enabled = True
            Me.TabListDetailEB.SelectedTab = Me.TabDetailEB

            Me.cboSucursal.Enabled = True
            Me.cboSucursal.SelectedIndex = -1


            Call gTlbDeActivateNavigation()

            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)

            Call gTlbSaveToolBarState(Me.Name)
        End Sub

        Private Sub SaveItem()
            Dim objAppParamByTAB As TravelAgencies.ResolutionBE
            Dim res As Boolean = True
            objAppParamByTAB = New TravelAgencies.ResolutionBE
            If (TabListDetailEB.SelectedTab.Name.Equals("TabPage1") AndAlso mresolutionIDfromText <> 0) Then
                With objAppParamByTAB
                    .MstrUdlFileName1 = gstrBackOfficeUDLName
                    .TextResolution = TextBoxFinalResolution.Text
                    .TravelAgencyID1 = travidToText

                    If (.SaveResolutionText(mresolutionIDfromText, gstrUsuario)) Then
                        MessageBox.Show("Texto de Resolución almacenado con éxito", "Resolución Dian FE", MessageBoxButtons.OK)
                        Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)

                    End If
                End With
            Else

                Try
                    If (mValidate() = True) Then
                        If (api.ExistTag("alkosto", "1")) Then
                            res = WSValidation()
                        End If

                        If (res) Then
                            With objAppParamByTAB
                                .MstrUdlFileName1 = gstrBackOfficeUDLName
                                .ResolutionNumber1 = Int64.Parse(TextBoxNumberResolution.Text)
                                .Prefix1 = TextBoxPref.Text
                                .RangIn1 = Int64.Parse(TextBoxRanI.Text)
                                .RanfFin1 = Int64.Parse(TextBoxRanF.Text)
                                .DateSince1 = DateTimeSince.Value
                                .DateTo1 = DateTimeTo.Value
                                .DateResol1 = DateTimeResolution.Value
                                .TravelAgencyID1 = cboSucursal.SelectedValue
                                .Id1 = mintTABID
                                .Contingency1 = CheckBoxContingencia.Checked
                                .TecnicPass1 = TextBoxTecnic.Text
                                .ValidationDate = DateTimeNotify.Value
                                If Not RadioButton1.Checked Then
                                    .Validationinvoice = Integer.Parse(TextBoxNoFac.Text)
                                Else
                                    .IsvalidationDate = RadioButton1.Checked
                                End If
                                .Save(gstrUsuario, resolutionPast)
                            End With
                            MessageBox.Show("Resolución almacenada con exito", "Resolución Dian FE", MessageBoxButtons.OK)
                            Call gTlbActivateNavigation()

                            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
                            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

                            Call gTlbSaveToolBarState(Me.Name)

                            Me.cboSucursal.Enabled = False

                            Me.TabDetailEB.Enabled = False
                            Me.TabListDetailEB.SelectedTab = Me.TabListEB
                        ElseIf Not errorMessageWS.Equals("") Then
                            Throw New Exception(errorMessageWS)
                        End If
                    End If


                    Call ListGrilla()
                Catch ex As Exception
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)

                Finally
                    objAppParamByTAB = Nothing
                End Try
            End If
        End Sub

        Private Function WSValidation() As Boolean
            Dim res As Boolean
            Dim clientResws As New ClientWS



            If mintTABID > 0 Then
                res = clientResws.CreateResolutionWS(TextBoxNumberResolution.Text, TextBoxPref.Text, TextBoxRanI.Text, TextBoxRanF.Text, DateTimeSince.Value.ToString("yyyy-MM-dd"), DateTimeTo.Value.ToString("yyyy-MM-dd"), TextBoxTecnic.Text, 5, gMPhase, CheckBoxContingencia.Checked)
            Else
                res = clientResws.CreateResolutionWS(TextBoxNumberResolution.Text, TextBoxPref.Text, TextBoxRanI.Text, TextBoxRanF.Text, DateTimeSince.Value.ToString("yyyy-MM-dd"), DateTimeTo.Value.ToString("yyyy-MM-dd"), TextBoxTecnic.Text, 1, gMPhase, CheckBoxContingencia.Checked)
            End If
            If res = False Then
                errorMessageWS = clientResws.ErrorDescriptionRes
            End If


            Return res
        End Function

        Private Function mValidate() As Boolean
            Dim objAppParamByTAB As TravelAgencies.ResolutionBE
            Dim resolutions As DataSet
            Dim validate As Boolean = True
            Dim contingency = ""
            If (CheckBoxContingencia.Checked) Then
                contingency = "Contingencia"
            Else
                contingency = "Factura Electrónica"
            End If

            If (Not valParamMand()) Then
                Return False
            End If

            objAppParamByTAB = New TravelAgencies.ResolutionBE
            With objAppParamByTAB
                .MstrUdlFileName1 = gstrBackOfficeUDLName
                resolutions = .List()
            End With

            Dim motivo As String = ""
            Dim cont As Integer = 0
            For Each r As DataRow In resolutions.Tables()(0).Rows()
                If (Not (r("ResolutionID").ToString().Equals(mintTABID.ToString()))) Then

                    If (TextBoxPref.Enabled AndAlso Trim(TextBoxPref.Text) <> "" And r("Prefijo").ToString() = TextBoxPref.Text And Not (r("Name").ToString().Equals(cboSucursal.Text))) Then
                        motivo = "Prefijo"
                        MsgBox(motivo & " ya esta asignado a otra sucursal.")
                        validate = False
                        Exit For
                    End If

                    'Se comentan validaciones de contingencia de acuerdo a HU001 Enero 2020
                    'If r("Tipo").ToString().Equals("Contingencia") And CheckBoxContingencia.Checked And (r("Numero").ToString().Equals(TextBoxNumberResolution.Text)) Then
                    '    MessageBox.Show("Solo se permite asignar una resolución para factura en contingencia por número de resolución de factura electrónica.")
                    '    validate = False
                    'End If

                    'If r("Tipo").ToString().Equals("Contingencia") And CheckBoxContingencia.Checked And (r("Name").ToString().Equals(cboSucursal.Text)) Then
                    '    MessageBox.Show("Solo debe existir una resolución de contingencia por sucursal.")
                    '    validate = False
                    '    Exit For
                    'End If

                    If Not (r("Tipo").ToString().Equals("Contingencia")) And CheckBoxContingencia.Checked And (r("Name").ToString().Equals(cboSucursal.Text)) And validateVigencyDates(r("FecVigenciaDesde"), r("FecVigenciaHasta")) Then
                        cont += 1
                    End If

                    If Not r("Tipo").ToString().Equals("Contingencia") And CheckBoxContingencia.Checked And (r("Name").ToString().Equals(cboSucursal.Text)) And r("Prefijo").ToString() = TextBoxPref.Text Then
                        MessageBox.Show("La resolución de contingencia no debe tener el mismo prefijo que el de facturación electrónica.")
                        validate = False
                        Exit For
                    End If

                End If


                'If (Not (r("ResolutionID").ToString().Equals(mintTABID.ToString())) And r("Name").ToString().Equals(cboSucursal.Text) And r("Tipo").ToString().Equals(contingency) And validateRange(r("RangoInicial"), r("RangoFinal"), r("FecVigenciaDesde"), r("FecVigenciaHasta"), motivo)) Then

                '    MsgBox(motivo & " no valido.")
                '    validate = False
                '    Exit For
                'End If
            Next

            'Se comentan validaciones de contingencia de acuerdo a HU001 Enero 2020
            'If cont = 0 And CheckBoxContingencia.Checked Then
            '    MsgBox("Para crear una resolución en contingencia, primero se debe crear una resolución de factura electrónica para el mismo periodo.")
            '    validate = False
            'End If

            Return validate
        End Function

        Private Function validateVigencyDates(dateSince As String, dateto As String) As Boolean
            Dim dates As DateTime
            Dim datet As DateTime

            Dim res As Boolean = False
            dates = DateTime.Parse(dateSince)
            datet = DateTime.Parse(dateto)
            If (dates.Date.Equals(DateTimeSince.Value.Date) And datet.Date.Equals(DateTimeTo.Value.Date)) Then
                res = True
            End If
            Return res
        End Function

        Private Function valParamMand() As Boolean

            Dim res As Boolean = True
            If Not RadioButton1.Checked And Not RadioButton2.Checked Then
                MsgBox("Se debe seleccionar una opción de notificación de vencimiento de resolución ")
                res = False
            Else
                If (TextBoxNoFac.Visible AndAlso TextBoxNoFac.Text = String.Empty) Then
                    MsgBox("Se debe colocar la cantidad de facturas")
                    res = False
                Else
                    If (TextBoxNoFac.Visible AndAlso InvoiceMax < Integer.Parse(TextBoxNoFac.Text)) Then
                        MsgBox("La cantidad de facturas no debe sobrepasar " & InvoiceMax & " Facturas.")
                        res = False
                    End If
                    If (DateTimeNotify.Visible = True AndAlso DateTime.Compare(DateTimeNotify.Value, DateTimeTo.Value) > 0) Then
                        MsgBox("La fecha no debe ser superior a: " & DateTimeTo.Value.ToShortDateString())
                        res = False
                    End If
                End If
            End If


            If (RTrim(LTrim(Trim(cboSucursal.Text))).Equals("") Or RTrim(LTrim(Trim(TextBoxNumberResolution.Text))).Equals("") Or RTrim(LTrim(Trim(TextBoxRanI.Text))).Equals("") Or RTrim(LTrim(Trim(TextBoxRanF.Text))).Equals("")) Then
                If CheckBoxContingencia.CheckState = CheckState.Unchecked Then
                    If (TextBoxTecnic.Enabled And TextBoxTecnic.Visible And RTrim(LTrim(Trim(TextBoxTecnic.Text))).Equals("")) Then
                        MsgBox("Todos los campos deben ser obligatorios.")
                        res = False
                    End If
                Else
                    MsgBox("Todos los campos deben ser obligatorios.")
                    res = False
                End If
            Else
                If CheckBoxContingencia.CheckState = CheckState.Unchecked Then
                    If (Not onlyAlphanumericsTecnic(TextBoxTecnic)) Then
                        MsgBox("Solo se pueden caracteres alfanuméricos para la clave técnica")
                        res = False
                    End If
                End If
                If (Int64.Parse(TextBoxRanI.Text) >= Int64.Parse(TextBoxRanF.Text)) Then
                    MsgBox("Rango final debe ser mayor a rango inicial")
                    res = False
                End If
                If (Not (valDates())) Then
                    MsgBox("'Fecha de vigencia desde' debe ser mayor a 'fecha vigencia hasta'")
                    res = False
                End If
            End If
            Return res
        End Function

        Private Function onlyAlphanumericsTecnic(textBoxTecnic As TextBox) As Boolean
            Dim res As Boolean = True
            Dim expr1 As String = "[^a-zA-Z0-9]"


            textBoxTecnic.Text = textBoxTecnic.Text.Replace(" ", "")
            If (System.Text.RegularExpressions.Regex.IsMatch(textBoxTecnic.Text, expr1)) Then
                res = False

            End If
            Return res
        End Function

        Private Function valDates() As Boolean
            Dim resdates As Boolean = True
            Dim datei As DateTime = New DateTime()
            Dim datef As DateTime = New DateTime()
            Dim diff As Long
            datei = DateTime.Parse(DateTimeSince.Text)
            datef = DateTime.Parse(DateTimeTo.Text)
            diff = DateDiff(DateInterval.Day, datei, datef)
            If (diff <= 0) Then
                resdates = False
            End If
            Return resdates
        End Function

        Private Function validateRange(rangeI As String, rangeF As String, dateSince As String, dateto As String, ByRef motivo As String) As Boolean
            Dim ri As Int64
            Dim rf As Int64
            Dim dates As DateTime
            Dim datet As DateTime

            Dim res As Boolean = False
            dates = DateTime.Parse(dateSince)
            datet = DateTime.Parse(dateto)
            ri = Int64.Parse(rangeI)
            rf = Int64.Parse(rangeF)

            If (((DateTimeSince.Value >= dates) And (DateTimeSince.Value <= datet)) Or ((DateTimeTo.Value >= dates) And (DateTimeTo.Value <= datet))) Then
                res = True
                motivo = "Rango de Fechas"
            Else
                Dim rangoI As Int64 = Int64.Parse(TextBoxRanI.Text)
                Dim rangoF As Int64 = Int64.Parse(TextBoxRanF.Text)

                If rangoI >= ri And rangoI <= rf Then
                    res = True
                    motivo = "Rango Numeración"
                End If
                If rangoF >= ri And rangoF <= rf Then
                    res = True
                    motivo = "Rango Numeración"
                End If



            End If





            Return res
        End Function

        Private Sub EditItem()


            mintTABID = Me.grdListEB.Item(Me.grdListEB.CurrentCell.RowNumber, 0)
            cboSucursal.Text = Me.grdListEB.Item(Me.grdListEB.CurrentCell.RowNumber, 1).ToString
            If (Me.grdListEB.Item(Me.grdListEB.CurrentCell.RowNumber, 2).Equals("Contingencia")) Then
                CheckBoxContingencia.Checked = True

            Else
                CheckBoxContingencia.Checked = False
            End If
            CheckBoxContingencia.Enabled = False
            TextBoxNumberResolution.Text = Me.grdListEB.Item(Me.grdListEB.CurrentCell.RowNumber, 3)
            TextBoxPref.Text = Me.grdListEB.Item(Me.grdListEB.CurrentCell.RowNumber, 5)
            TextBoxRanI.Text = Me.grdListEB.Item(Me.grdListEB.CurrentCell.RowNumber, 6)
            DateTimeResolution.Value = Me.grdListEB.Item(Me.grdListEB.CurrentCell.RowNumber, 4)
            TextBoxRanF.Text = Me.grdListEB.Item(Me.grdListEB.CurrentCell.RowNumber, 7)
            DateTimeSince.Value = Me.grdListEB.Item(Me.grdListEB.CurrentCell.RowNumber, 8)
            DateTimeTo.Value = Me.grdListEB.Item(Me.grdListEB.CurrentCell.RowNumber, 9)
            TextBoxTecnic.Text = Me.grdListEB.Item(Me.grdListEB.CurrentCell.RowNumber, 10)
            If Not IsNothing(Me.grdListEB.Item(Me.grdListEB.CurrentCell.RowNumber, 12)) AndAlso Not Me.grdListEB.Item(Me.grdListEB.CurrentCell.RowNumber, 12).ToString().Equals("") Then
                RadioButton1.Checked = True
                DateTimeNotify.Value = Me.grdListEB.Item(Me.grdListEB.CurrentCell.RowNumber, 12)
            ElseIf Not IsNothing(Me.grdListEB.Item(Me.grdListEB.CurrentCell.RowNumber, 13)) AndAlso Not Me.grdListEB.Item(Me.grdListEB.CurrentCell.RowNumber, 13).ToString().Equals("") Then
                RadioButton2.Checked = True
                TextBoxNoFac.Text = Me.grdListEB.Item(Me.grdListEB.CurrentCell.RowNumber, 13)
            End If


            createMemoryResolution()



        End Sub

        Private Sub createMemoryResolution()
            resolutionPast = New List(Of String)
            resolutionPast.Add(cboSucursal.SelectedValue.ToString)
            resolutionPast.Add(TextBoxNumberResolution.Text)
            resolutionPast.Add(TextBoxPref.Text)
            resolutionPast.Add(TextBoxRanI.Text)
            resolutionPast.Add(TextBoxRanF.Text)
            resolutionPast.Add(DateTimeSince.Value.ToString)
            resolutionPast.Add(DateTimeTo.Value.ToString)
            resolutionPast.Add(TextBoxTecnic.Text)
            resolutionPast.Add(CheckBoxContingencia.Checked)
        End Sub

        Friend WithEvents DataGridTableStyle1 As DataGridTableStyle

        Private Sub TextBoxNumberResolution_TextChanged(sender As Object, e As EventArgs) Handles TextBoxNumberResolution.TextChanged
            onlyNumbers(TextBoxNumberResolution)

        End Sub

        Private Sub onlyNumbers(textComponent As TextBox)
            If (System.Text.RegularExpressions.Regex.IsMatch(textComponent.Text, "[^0-9]")) Then
                MessageBox.Show("Por favor ingrese solo numeros.")
                textComponent.Text = textComponent.Text.Remove(textComponent.Text.Length - 1)
            End If
        End Sub

        Friend WithEvents DateTimeResolution As DateTimePicker

        Private Sub TextBoxRanI_TextChanged(sender As Object, e As EventArgs) Handles TextBoxRanI.TextChanged
            onlyNumbers(TextBoxRanI)
        End Sub

        Private Sub TextBoxRanF_TextChanged(sender As Object, e As EventArgs) Handles TextBoxRanF.TextChanged
            onlyNumbers(TextBoxRanF)
        End Sub

        Private Sub CheckBoxContingencia_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBoxContingencia.CheckedChanged

            'VALIDACIÓN COMENTADA HU001 ENERO 2020
            'TextBoxPref.Text = ""
            TextBoxPref.Enabled = True
            TextBoxTecnic.Enabled = True

        End Sub

        Protected Overrides Sub Finalize()
            MyBase.Finalize()
        End Sub

        Private Sub TextBoxTecnic_TextChanged(sender As Object, e As EventArgs) Handles TextBoxTecnic.TextChanged

            onlyAlphanumerics(TextBoxTecnic)


        End Sub

        Private Sub TextBoxPref_TextChanged(sender As Object, e As EventArgs) Handles TextBoxPref.TextChanged
            onlyAlphanumerics(TextBoxPref)

        End Sub

        Private Sub onlyAlphanumerics(txtbox As TextBox)
            Dim expr1 As String = "[^a-zA-Z0-9]"


            txtbox.Text = txtbox.Text.Replace(" ", "")
            If (System.Text.RegularExpressions.Regex.IsMatch(txtbox.Text, expr1)) Then
                'MessageBox.Show("Por favor ingrese solo caracteres alfanuméricos.")
                txtbox.Text = txtbox.Text.Remove(txtbox.Text.Length - 1)
            End If
        End Sub

        Friend WithEvents TabPage1 As TabPage
        Friend WithEvents GroupBoxResolutinConfig As GroupBox
        Friend WithEvents GroupBox3 As GroupBox
        Friend WithEvents GroupBox4 As GroupBox
        Friend WithEvents CheckBox6 As CheckBox
        Friend WithEvents CheckBox5 As CheckBox
        Friend WithEvents CheckBox4 As CheckBox
        Friend WithEvents CheckBox3 As CheckBox
        Friend WithEvents CheckBox2 As CheckBox
        Friend WithEvents CheckBox1 As CheckBox
        Friend WithEvents TextBoxFinalResolution As TextBox
        Friend WithEvents TextBoxAgency As TextBox
        Friend WithEvents CheckBox7 As CheckBox



        Private Sub TabListDetailEB_Selected(sender As Object, e As TabControlEventArgs) Handles TabListDetailEB.Selected
            Dim nametab As String
            nametab = e.TabPage.Name
            If (nametab.Equals("TabPage1")) Then
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)


                Dim res As New TravelAgencies.ResolutionBE
                Dim resolution As DataSet
                travidToText = Me.grdListEB.Item(Me.grdListEB.CurrentCell.RowNumber, 11)

                res.MstrUdlFileName1 = gstrBackOfficeUDLName
                resolution = res.LoadResUpdate(travidToText, Convert.ToInt32(Me.grdListEB.Item(Me.grdListEB.CurrentCell.RowNumber, 2).Equals("Contingencia")))
                TextBoxAgency.Text = Me.grdListEB.Item(Me.grdListEB.CurrentCell.RowNumber, 1)
                TextBoxAgency.ReadOnly = True
                ValidateTextRes(resolution.Tables(0).Rows)



            End If
        End Sub

        Private Sub ValidateTextRes(dr As DataRowCollection)
            If dr.Count > 0 Then
                loadInfoRes(dr(0))
            Else
                MessageBox.Show("No existe información de resolución para la sucursal.")
                gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                cleanTextRes()
            End If
        End Sub

        Private Sub cleanTextRes()
            LabDateRes.Text = ""
            LabNumRes.Text = ""
            LabPrefix.Text = ""
            LabRanIn.Text = ""
            LabRanFin.Text = ""
            LabDateSince.Text = ""
            LabDateTo.Text = ""
            TextBoxFinalResolution.Text = ""
        End Sub

        Private Sub loadInfoRes(dr As DataRow)

            mresolutionIDfromText = Integer.Parse(dr("ResolutionID").ToString())
            LabDateRes.Text = DateTime.Parse(dr("FechaResolucion").ToString()).ToString("MMMM dd, yyyy", New CultureInfo("es-ES", False).DateTimeFormat)
            LabNumRes.Text = dr("Numero").ToString()
            LabPrefix.Text = dr("Prefijo").ToString()
            LabRanIn.Text = dr("RangoInicial").ToString()
            LabRanFin.Text = dr("RangoFinal").ToString()
            LabDateSince.Text = DateTime.Parse(dr("FecVigenciaDesde").ToString()).ToString("MMMM dd, yyyy", New CultureInfo("es-ES", False).DateTimeFormat)
            LabDateTo.Text = DateTime.Parse(dr("FecVigenciaHasta").ToString()).ToString("MMMM dd, yyyy", New CultureInfo("es-ES", False).DateTimeFormat)
            TextBoxFinalResolution.Text = dr("textResol").ToString()
        End Sub



        Private Sub concatLine(text As String)
            TextBoxFinalResolution.Text = TextBoxFinalResolution.Text.Insert(TextBoxFinalResolution.SelectionStart, " " + text + " ")
            TextBoxFinalResolution.Focus()
            TextBoxFinalResolution.SelectionStart = TextBoxFinalResolution.Text.Length
        End Sub



        Private Sub CheckBox1_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox1.CheckedChanged, CheckBox7.CheckedChanged, CheckBox6.CheckedChanged, CheckBox5.CheckedChanged, CheckBox4.CheckedChanged, CheckBox3.CheckedChanged, CheckBox2.CheckedChanged
            Dim chbox As CheckBox
            Dim nombre As String
            chbox = CType(sender, CheckBox)
            nombre = chbox.Name
            If chbox.Checked Then

                Select Case nombre

                    Case "CheckBox1"
                        concatLine(LabDateRes.Text.ToUpper)
                    Case "CheckBox2"
                        concatLine(LabNumRes.Text)
                    Case "CheckBox3"
                        concatLine(LabPrefix.Text)
                    Case "CheckBox4"
                        concatLine(LabRanIn.Text)
                    Case "CheckBox5"
                        concatLine(LabRanFin.Text)
                    Case "CheckBox6"
                        concatLine(LabDateSince.Text.ToUpper)
                    Case "CheckBox7"
                        concatLine(LabDateTo.Text.ToUpper)
                End Select
            End If



        End Sub

        Friend WithEvents LabelTecnicPass As IntegraMenuUserC.uscLabel
        Friend WithEvents GroupBox2 As GroupBox
        Friend WithEvents TextBoxNoFac As TextBox
        Friend WithEvents DateTimeNotify As DateTimePicker
        Friend WithEvents RadioButton2 As RadioButton
        Friend WithEvents RadioButton1 As RadioButton
        Friend WithEvents Label1 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label7 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label6 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label5 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label4 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label3 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label2 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label9 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label8 As IntegraMenuUserC.uscLabel
        Friend WithEvents LabDateTo As IntegraMenuUserC.uscLabel
        Friend WithEvents LabDateSince As IntegraMenuUserC.uscLabel
        Friend WithEvents LabRanFin As IntegraMenuUserC.uscLabel
        Friend WithEvents LabRanIn As IntegraMenuUserC.uscLabel
        Friend WithEvents LabPrefix As IntegraMenuUserC.uscLabel
        Friend WithEvents LabNumRes As IntegraMenuUserC.uscLabel
        Friend WithEvents LabDateRes As IntegraMenuUserC.uscLabel

        Private Sub RadioButton1_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton1.CheckedChanged
            If RadioButton1.Checked Then
                DateTimeNotify.Visible = True
            Else
                DateTimeNotify.Visible = False
            End If
        End Sub

        Private Sub RadioButton2_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton2.CheckedChanged

            If RadioButton2.Checked Then
                If TextBoxRanI.Text = String.Empty Or TextBoxRanF.Text = String.Empty Then
                    MessageBox.Show("Se debe definir un rango primero", "Resolución", MessageBoxButtons.OK)

                Else
                    InvoiceMax = Integer.Parse(TextBoxRanF.Text) - Integer.Parse(TextBoxRanI.Text)
                    TextBoxNoFac.Visible = True
                End If

            Else
                TextBoxNoFac.Visible = False
            End If

        End Sub

        Private Sub TextBoxNoFac_TextChanged(sender As Object, e As EventArgs) Handles TextBoxNoFac.TextChanged
            onlyNumbers(TextBoxNoFac)
        End Sub

    End Class

End Namespace