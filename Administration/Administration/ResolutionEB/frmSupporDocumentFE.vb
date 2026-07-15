Imports System.Collections.Generic
Imports System.Configuration
Imports System.Globalization
Imports System.Text.RegularExpressions
Imports System.Windows.Forms
Imports AmadeusApi
Imports BackOffice.Backoffice
Imports WebServiceSupplierEB


Namespace Administration
    Public Class frmSupporDocumentFE
        Inherits IntegraMenuUserC.ucIntegraBase

        Friend WithEvents TabListDetailEB As Windows.Forms.TabControl
        Friend WithEvents TabListEB As Windows.Forms.TabPage
        Friend WithEvents TabDetailEB As Windows.Forms.TabPage
        Private mintRowCount As Integer
        Private InvoiceMax As Integer
        Private mintTABID As Integer
        Private errorMessageWS As String = ""
        Private mresolutionIDfromText As Integer = 0
        Private resolutionPast As List(Of String)
        Private travidToText As Integer
        Private api As clsAmadeusApi = New clsAmadeusApi
        Public Event Desechar(ByVal TagID As Integer)

        Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmSupporDocumentFE))
            Me.TabListDetailEB = New System.Windows.Forms.TabControl()
            Me.TabListEB = New System.Windows.Forms.TabPage()
            Me.grdListEB = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
            Me.TabDetailEB = New System.Windows.Forms.TabPage()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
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
            Me.TabPage1.SuspendLayout()
            Me.GroupBoxResolutinConfig.SuspendLayout()
            Me.GroupBox3.SuspendLayout()
            Me.GroupBox4.SuspendLayout()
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
            'TabListDetailEB
            '
            Me.TabListDetailEB.Controls.Add(Me.TabListEB)
            Me.TabListDetailEB.Controls.Add(Me.TabDetailEB)
            Me.TabListDetailEB.Controls.Add(Me.TabPage1)
            Me.TabListDetailEB.Dock = System.Windows.Forms.DockStyle.Fill
            Me.TabListDetailEB.Location = New System.Drawing.Point(0, 59)
            Me.TabListDetailEB.Margin = New System.Windows.Forms.Padding(5)
            Me.TabListDetailEB.Name = "TabListDetailEB"
            Me.TabListDetailEB.SelectedIndex = 0
            Me.TabListDetailEB.Size = New System.Drawing.Size(1454, 810)
            Me.TabListDetailEB.TabIndex = 10
            '
            'TabListEB
            '
            Me.TabListEB.BackColor = System.Drawing.Color.White
            Me.TabListEB.Controls.Add(Me.grdListEB)
            Me.TabListEB.Location = New System.Drawing.Point(8, 40)
            Me.TabListEB.Margin = New System.Windows.Forms.Padding(5)
            Me.TabListEB.Name = "TabListEB"
            Me.TabListEB.Padding = New System.Windows.Forms.Padding(5)
            Me.TabListEB.Size = New System.Drawing.Size(1438, 762)
            Me.TabListEB.TabIndex = 0
            Me.TabListEB.Text = "Lista"
            '
            'grdListEB
            '
            Me.grdListEB.DataMember = ""
            Me.grdListEB.Dock = System.Windows.Forms.DockStyle.Fill
            Me.grdListEB.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdListEB.ImeMode = System.Windows.Forms.ImeMode.NoControl
            Me.grdListEB.Location = New System.Drawing.Point(5, 5)
            Me.grdListEB.Margin = New System.Windows.Forms.Padding(6)
            Me.grdListEB.Name = "grdListEB"
            Me.grdListEB.ReadOnly = True
            Me.grdListEB.Size = New System.Drawing.Size(1428, 752)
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
            Me.TabDetailEB.Location = New System.Drawing.Point(8, 40)
            Me.TabDetailEB.Margin = New System.Windows.Forms.Padding(5)
            Me.TabDetailEB.Name = "TabDetailEB"
            Me.TabDetailEB.Padding = New System.Windows.Forms.Padding(5)
            Me.TabDetailEB.Size = New System.Drawing.Size(1438, 762)
            Me.TabDetailEB.TabIndex = 1
            Me.TabDetailEB.Text = "Detalle"
            Me.TabDetailEB.UseVisualStyleBackColor = True
            '
            'GroupBox1
            '
            Me.GroupBox1.BackColor = System.Drawing.Color.WhiteSmoke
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
            Me.GroupBox1.Location = New System.Drawing.Point(5, 5)
            Me.GroupBox1.Margin = New System.Windows.Forms.Padding(6)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Padding = New System.Windows.Forms.Padding(6)
            Me.GroupBox1.Size = New System.Drawing.Size(1428, 752)
            Me.GroupBox1.TabIndex = 1
            Me.GroupBox1.TabStop = False
            '
            'DateTimeResolution
            '
            Me.DateTimeResolution.CustomFormat = "yyyy-MM-dd"
            Me.DateTimeResolution.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.DateTimeResolution.Location = New System.Drawing.Point(408, 130)
            Me.DateTimeResolution.Margin = New System.Windows.Forms.Padding(5)
            Me.DateTimeResolution.Name = "DateTimeResolution"
            Me.DateTimeResolution.Size = New System.Drawing.Size(350, 32)
            Me.DateTimeResolution.TabIndex = 11
            Me.DateTimeResolution.Value = New Date(2018, 3, 6, 0, 0, 0, 0)
            '
            'Label9
            '
            Me.Label9.AutoSize = True
            Me.Label9.Location = New System.Drawing.Point(86, 132)
            Me.Label9.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
            Me.Label9.Name = "Label9"
            Me.Label9.Size = New System.Drawing.Size(222, 26)
            Me.Label9.TabIndex = 18
            Me.Label9.Text = "Fecha de Resolución:"
            '
            'DateTimeTo
            '
            Me.DateTimeTo.CustomFormat = "yyyy-MM-dd"
            Me.DateTimeTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.DateTimeTo.Location = New System.Drawing.Point(408, 396)
            Me.DateTimeTo.Margin = New System.Windows.Forms.Padding(5)
            Me.DateTimeTo.Name = "DateTimeTo"
            Me.DateTimeTo.Size = New System.Drawing.Size(350, 32)
            Me.DateTimeTo.TabIndex = 17
            Me.DateTimeTo.Value = New Date(2018, 2, 26, 10, 57, 54, 0)
            '
            'DateTimeSince
            '
            Me.DateTimeSince.CustomFormat = "yyyy-MM-dd"
            Me.DateTimeSince.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.DateTimeSince.Location = New System.Drawing.Point(408, 352)
            Me.DateTimeSince.Margin = New System.Windows.Forms.Padding(5)
            Me.DateTimeSince.Name = "DateTimeSince"
            Me.DateTimeSince.Size = New System.Drawing.Size(350, 32)
            Me.DateTimeSince.TabIndex = 16
            Me.DateTimeSince.Value = New Date(2018, 2, 26, 10, 57, 54, 0)
            '
            'TextBoxRanF
            '
            Me.TextBoxRanF.Location = New System.Drawing.Point(408, 307)
            Me.TextBoxRanF.Margin = New System.Windows.Forms.Padding(5)
            Me.TextBoxRanF.MaxLength = 16
            Me.TextBoxRanF.Name = "TextBoxRanF"
            Me.TextBoxRanF.Size = New System.Drawing.Size(350, 32)
            Me.TextBoxRanF.TabIndex = 15
            '
            'TextBoxRanI
            '
            Me.TextBoxRanI.Location = New System.Drawing.Point(408, 265)
            Me.TextBoxRanI.Margin = New System.Windows.Forms.Padding(5)
            Me.TextBoxRanI.MaxLength = 16
            Me.TextBoxRanI.Name = "TextBoxRanI"
            Me.TextBoxRanI.Size = New System.Drawing.Size(350, 32)
            Me.TextBoxRanI.TabIndex = 14
            '
            'TextBoxPref
            '
            Me.TextBoxPref.Location = New System.Drawing.Point(408, 219)
            Me.TextBoxPref.Margin = New System.Windows.Forms.Padding(5)
            Me.TextBoxPref.MaxLength = 4
            Me.TextBoxPref.Name = "TextBoxPref"
            Me.TextBoxPref.Size = New System.Drawing.Size(178, 32)
            Me.TextBoxPref.TabIndex = 13
            '
            'TextBoxNumberResolution
            '
            Me.TextBoxNumberResolution.Location = New System.Drawing.Point(408, 174)
            Me.TextBoxNumberResolution.Margin = New System.Windows.Forms.Padding(5)
            Me.TextBoxNumberResolution.MaxLength = 16
            Me.TextBoxNumberResolution.Name = "TextBoxNumberResolution"
            Me.TextBoxNumberResolution.Size = New System.Drawing.Size(628, 32)
            Me.TextBoxNumberResolution.TabIndex = 12
            '
            'Label7
            '
            Me.Label7.AutoSize = True
            Me.Label7.Location = New System.Drawing.Point(86, 396)
            Me.Label7.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
            Me.Label7.Name = "Label7"
            Me.Label7.Size = New System.Drawing.Size(223, 26)
            Me.Label7.TabIndex = 9
            Me.Label7.Text = "Fecha vigencia hasta:"
            '
            'Label6
            '
            Me.Label6.AutoSize = True
            Me.Label6.Location = New System.Drawing.Point(86, 352)
            Me.Label6.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
            Me.Label6.Name = "Label6"
            Me.Label6.Size = New System.Drawing.Size(229, 26)
            Me.Label6.TabIndex = 8
            Me.Label6.Text = "Fecha vigencia desde:"
            '
            'Label5
            '
            Me.Label5.AutoSize = True
            Me.Label5.Location = New System.Drawing.Point(86, 307)
            Me.Label5.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
            Me.Label5.Name = "Label5"
            Me.Label5.Size = New System.Drawing.Size(135, 26)
            Me.Label5.TabIndex = 7
            Me.Label5.Text = "Rango Final:"
            '
            'Label4
            '
            Me.Label4.AutoSize = True
            Me.Label4.Location = New System.Drawing.Point(86, 265)
            Me.Label4.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
            Me.Label4.Name = "Label4"
            Me.Label4.Size = New System.Drawing.Size(144, 26)
            Me.Label4.TabIndex = 6
            Me.Label4.Text = "Rango Inicial:"
            '
            'Label3
            '
            Me.Label3.AutoSize = True
            Me.Label3.Location = New System.Drawing.Point(86, 219)
            Me.Label3.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
            Me.Label3.Name = "Label3"
            Me.Label3.Size = New System.Drawing.Size(80, 26)
            Me.Label3.TabIndex = 5
            Me.Label3.Text = "Prefijo:"
            '
            'Label2
            '
            Me.Label2.AutoSize = True
            Me.Label2.Location = New System.Drawing.Point(86, 177)
            Me.Label2.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(240, 26)
            Me.Label2.TabIndex = 4
            Me.Label2.Text = "Número de Resolución:"
            '
            'cboSucursal
            '
            Me.cboSucursal.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboSucursal.Enabled = False
            Me.cboSucursal.FormattingEnabled = True
            Me.cboSucursal.Location = New System.Drawing.Point(408, 83)
            Me.cboSucursal.Margin = New System.Windows.Forms.Padding(6)
            Me.cboSucursal.Name = "cboSucursal"
            Me.cboSucursal.Size = New System.Drawing.Size(628, 34)
            Me.cboSucursal.TabIndex = 10
            '
            'Label1
            '
            Me.Label1.AutoSize = True
            Me.Label1.Location = New System.Drawing.Point(86, 86)
            Me.Label1.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(103, 26)
            Me.Label1.TabIndex = 0
            Me.Label1.Text = "Sucursal:"
            '
            'TabPage1
            '
            Me.TabPage1.Controls.Add(Me.GroupBoxResolutinConfig)
            Me.TabPage1.Location = New System.Drawing.Point(8, 40)
            Me.TabPage1.Margin = New System.Windows.Forms.Padding(5)
            Me.TabPage1.Name = "TabPage1"
            Me.TabPage1.Padding = New System.Windows.Forms.Padding(5)
            Me.TabPage1.Size = New System.Drawing.Size(1438, 762)
            Me.TabPage1.TabIndex = 2
            Me.TabPage1.Text = "Documento soporte"
            Me.TabPage1.UseVisualStyleBackColor = True
            '
            'GroupBoxResolutinConfig
            '
            Me.GroupBoxResolutinConfig.Controls.Add(Me.GroupBox3)
            Me.GroupBoxResolutinConfig.Controls.Add(Me.TextBoxAgency)
            Me.GroupBoxResolutinConfig.Controls.Add(Me.Label8)
            Me.GroupBoxResolutinConfig.Location = New System.Drawing.Point(8, 11)
            Me.GroupBoxResolutinConfig.Margin = New System.Windows.Forms.Padding(5)
            Me.GroupBoxResolutinConfig.Name = "GroupBoxResolutinConfig"
            Me.GroupBoxResolutinConfig.Padding = New System.Windows.Forms.Padding(5)
            Me.GroupBoxResolutinConfig.Size = New System.Drawing.Size(1422, 671)
            Me.GroupBoxResolutinConfig.TabIndex = 0
            Me.GroupBoxResolutinConfig.TabStop = False
            '
            'GroupBox3
            '
            Me.GroupBox3.Controls.Add(Me.GroupBox4)
            Me.GroupBox3.Controls.Add(Me.TextBoxFinalResolution)
            Me.GroupBox3.Location = New System.Drawing.Point(8, 102)
            Me.GroupBox3.Margin = New System.Windows.Forms.Padding(5)
            Me.GroupBox3.Name = "GroupBox3"
            Me.GroupBox3.Padding = New System.Windows.Forms.Padding(5)
            Me.GroupBox3.Size = New System.Drawing.Size(1402, 560)
            Me.GroupBox3.TabIndex = 2
            Me.GroupBox3.TabStop = False
            Me.GroupBox3.Text = "Texto para documento soporte"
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
            Me.GroupBox4.Location = New System.Drawing.Point(791, 57)
            Me.GroupBox4.Margin = New System.Windows.Forms.Padding(5)
            Me.GroupBox4.Name = "GroupBox4"
            Me.GroupBox4.Padding = New System.Windows.Forms.Padding(5)
            Me.GroupBox4.Size = New System.Drawing.Size(603, 437)
            Me.GroupBox4.TabIndex = 1
            Me.GroupBox4.TabStop = False
            Me.GroupBox4.Text = "Campos resolución vigente"
            '
            'LabDateTo
            '
            Me.LabDateTo.AutoSize = True
            Me.LabDateTo.Location = New System.Drawing.Point(229, 326)
            Me.LabDateTo.Margin = New System.Windows.Forms.Padding(5, 0, 5, 0)
            Me.LabDateTo.Name = "LabDateTo"
            Me.LabDateTo.Size = New System.Drawing.Size(0, 26)
            Me.LabDateTo.TabIndex = 13
            '
            'LabDateSince
            '
            Me.LabDateSince.AutoSize = True
            Me.LabDateSince.Location = New System.Drawing.Point(229, 284)
            Me.LabDateSince.Margin = New System.Windows.Forms.Padding(5, 0, 5, 0)
            Me.LabDateSince.Name = "LabDateSince"
            Me.LabDateSince.Size = New System.Drawing.Size(0, 26)
            Me.LabDateSince.TabIndex = 12
            '
            'LabRanFin
            '
            Me.LabRanFin.AutoSize = True
            Me.LabRanFin.Location = New System.Drawing.Point(187, 245)
            Me.LabRanFin.Margin = New System.Windows.Forms.Padding(5, 0, 5, 0)
            Me.LabRanFin.Name = "LabRanFin"
            Me.LabRanFin.Size = New System.Drawing.Size(0, 26)
            Me.LabRanFin.TabIndex = 11
            '
            'LabRanIn
            '
            Me.LabRanIn.AutoSize = True
            Me.LabRanIn.Location = New System.Drawing.Point(203, 202)
            Me.LabRanIn.Margin = New System.Windows.Forms.Padding(5, 0, 5, 0)
            Me.LabRanIn.Name = "LabRanIn"
            Me.LabRanIn.Size = New System.Drawing.Size(0, 26)
            Me.LabRanIn.TabIndex = 10
            '
            'LabPrefix
            '
            Me.LabPrefix.AutoSize = True
            Me.LabPrefix.Location = New System.Drawing.Point(132, 161)
            Me.LabPrefix.Margin = New System.Windows.Forms.Padding(5, 0, 5, 0)
            Me.LabPrefix.Name = "LabPrefix"
            Me.LabPrefix.Size = New System.Drawing.Size(0, 26)
            Me.LabPrefix.TabIndex = 9
            '
            'LabNumRes
            '
            Me.LabNumRes.AutoSize = True
            Me.LabNumRes.Location = New System.Drawing.Point(307, 119)
            Me.LabNumRes.Margin = New System.Windows.Forms.Padding(5, 0, 5, 0)
            Me.LabNumRes.Name = "LabNumRes"
            Me.LabNumRes.Size = New System.Drawing.Size(0, 26)
            Me.LabNumRes.TabIndex = 8
            '
            'LabDateRes
            '
            Me.LabDateRes.AutoSize = True
            Me.LabDateRes.Location = New System.Drawing.Point(291, 78)
            Me.LabDateRes.Margin = New System.Windows.Forms.Padding(5, 0, 5, 0)
            Me.LabDateRes.Name = "LabDateRes"
            Me.LabDateRes.Size = New System.Drawing.Size(0, 26)
            Me.LabDateRes.TabIndex = 7
            '
            'CheckBox7
            '
            Me.CheckBox7.AutoSize = True
            Me.CheckBox7.Location = New System.Drawing.Point(8, 324)
            Me.CheckBox7.Margin = New System.Windows.Forms.Padding(5)
            Me.CheckBox7.Name = "CheckBox7"
            Me.CheckBox7.Size = New System.Drawing.Size(217, 30)
            Me.CheckBox7.TabIndex = 6
            Me.CheckBox7.Text = "Fecha Vig Hasta :"
            Me.CheckBox7.UseVisualStyleBackColor = True
            '
            'CheckBox6
            '
            Me.CheckBox6.AutoSize = True
            Me.CheckBox6.Location = New System.Drawing.Point(8, 281)
            Me.CheckBox6.Margin = New System.Windows.Forms.Padding(5)
            Me.CheckBox6.Name = "CheckBox6"
            Me.CheckBox6.Size = New System.Drawing.Size(223, 30)
            Me.CheckBox6.TabIndex = 5
            Me.CheckBox6.Text = "Fecha Vig Desde :"
            Me.CheckBox6.UseVisualStyleBackColor = True
            '
            'CheckBox5
            '
            Me.CheckBox5.AutoSize = True
            Me.CheckBox5.Location = New System.Drawing.Point(8, 242)
            Me.CheckBox5.Margin = New System.Windows.Forms.Padding(5)
            Me.CheckBox5.Name = "CheckBox5"
            Me.CheckBox5.Size = New System.Drawing.Size(173, 30)
            Me.CheckBox5.TabIndex = 4
            Me.CheckBox5.Text = "Rango Final :"
            Me.CheckBox5.UseVisualStyleBackColor = True
            '
            'CheckBox4
            '
            Me.CheckBox4.AutoSize = True
            Me.CheckBox4.Location = New System.Drawing.Point(8, 200)
            Me.CheckBox4.Margin = New System.Windows.Forms.Padding(5)
            Me.CheckBox4.Name = "CheckBox4"
            Me.CheckBox4.Size = New System.Drawing.Size(182, 30)
            Me.CheckBox4.TabIndex = 3
            Me.CheckBox4.Text = "Rango Inicial :"
            Me.CheckBox4.UseVisualStyleBackColor = True
            '
            'CheckBox3
            '
            Me.CheckBox3.AutoSize = True
            Me.CheckBox3.Location = New System.Drawing.Point(8, 161)
            Me.CheckBox3.Margin = New System.Windows.Forms.Padding(5)
            Me.CheckBox3.Name = "CheckBox3"
            Me.CheckBox3.Size = New System.Drawing.Size(112, 30)
            Me.CheckBox3.TabIndex = 2
            Me.CheckBox3.Text = "Prefijo:"
            Me.CheckBox3.UseVisualStyleBackColor = True
            '
            'CheckBox2
            '
            Me.CheckBox2.AutoSize = True
            Me.CheckBox2.Location = New System.Drawing.Point(8, 118)
            Me.CheckBox2.Margin = New System.Windows.Forms.Padding(5)
            Me.CheckBox2.Name = "CheckBox2"
            Me.CheckBox2.Size = New System.Drawing.Size(272, 30)
            Me.CheckBox2.TabIndex = 1
            Me.CheckBox2.Text = "Número de Resolución:"
            Me.CheckBox2.UseVisualStyleBackColor = True
            '
            'CheckBox1
            '
            Me.CheckBox1.AutoSize = True
            Me.CheckBox1.Location = New System.Drawing.Point(8, 76)
            Me.CheckBox1.Margin = New System.Windows.Forms.Padding(5)
            Me.CheckBox1.Name = "CheckBox1"
            Me.CheckBox1.Size = New System.Drawing.Size(254, 30)
            Me.CheckBox1.TabIndex = 0
            Me.CheckBox1.Text = "Fecha de Resolución:"
            Me.CheckBox1.UseVisualStyleBackColor = True
            '
            'TextBoxFinalResolution
            '
            Me.TextBoxFinalResolution.Location = New System.Drawing.Point(37, 57)
            Me.TextBoxFinalResolution.Margin = New System.Windows.Forms.Padding(5)
            Me.TextBoxFinalResolution.Multiline = True
            Me.TextBoxFinalResolution.Name = "TextBoxFinalResolution"
            Me.TextBoxFinalResolution.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
            Me.TextBoxFinalResolution.Size = New System.Drawing.Size(740, 435)
            Me.TextBoxFinalResolution.TabIndex = 0
            '
            'TextBoxAgency
            '
            Me.TextBoxAgency.Location = New System.Drawing.Point(190, 34)
            Me.TextBoxAgency.Margin = New System.Windows.Forms.Padding(5)
            Me.TextBoxAgency.Name = "TextBoxAgency"
            Me.TextBoxAgency.Size = New System.Drawing.Size(958, 32)
            Me.TextBoxAgency.TabIndex = 1
            '
            'Label8
            '
            Me.Label8.AutoSize = True
            Me.Label8.Location = New System.Drawing.Point(44, 41)
            Me.Label8.Margin = New System.Windows.Forms.Padding(5, 0, 5, 0)
            Me.Label8.Name = "Label8"
            Me.Label8.Size = New System.Drawing.Size(103, 26)
            Me.Label8.TabIndex = 0
            Me.Label8.Text = "Agencia: "
            '
            'frmSupporDocumentFE
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(13.0!, 26.0!)
            Me.Controls.Add(Me.TabListDetailEB)
            Me.Margin = New System.Windows.Forms.Padding(5)
            Me.Name = "frmSupporDocumentFE"
            Me.Size = New System.Drawing.Size(1454, 869)
            Me.Controls.SetChildIndex(Me.TabListDetailEB, 0)
            Me.TabListDetailEB.ResumeLayout(False)
            Me.TabListEB.ResumeLayout(False)
            CType(Me.grdListEB, System.ComponentModel.ISupportInitialize).EndInit()
            Me.TabDetailEB.ResumeLayout(False)
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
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
                Call gTlbSaveToolBarState(Me.Name)

                Me.TabListDetailEB.Enabled = True
                Me.TabDetailEB.Enabled = False

                Me.setDateTab()
                Me.TabPage1.Enabled = False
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
                dsResolution = objAppParamByTAB.ListSupportDoc


                dsResolution.Tables(0).TableName = "ResolutionsFESupportDoc"

                MintRowCount1 = dsResolution.Tables(0).Rows.Count - 1


                Me.grdListEB.DataSource = dsResolution.Tables(0)

                Me.grdListEB.TableStyles(0).MappingName = dsResolution.Tables(0).TableName
                Me.grdListEB.TableStyles(0).GridColumnStyles(0).MappingName = "ResolutionsSupportDocID"
                Me.grdListEB.TableStyles(0).GridColumnStyles(0).HeaderText = "Id"

                Me.grdListEB.TableStyles(0).GridColumnStyles(1).MappingName = "Name"
                Me.grdListEB.TableStyles(0).GridColumnStyles(1).HeaderText = "Sucursal"
                Me.grdListEB.TableStyles(0).GridColumnStyles(1).Width = 180

                Me.grdListEB.TableStyles(0).GridColumnStyles(2).MappingName = "Numero"
                Me.grdListEB.TableStyles(0).GridColumnStyles(2).HeaderText = "No Resolución"
                Me.grdListEB.TableStyles(0).GridColumnStyles(2).Width = 180



                Me.grdListEB.TableStyles(0).GridColumnStyles(3).MappingName = "FechaResolucion"
                Me.grdListEB.TableStyles(0).GridColumnStyles(3).HeaderText = "Fecha Resolución"
                Me.grdListEB.TableStyles(0).GridColumnStyles(3).Width = 180

                Me.grdListEB.TableStyles(0).GridColumnStyles(4).MappingName = "Prefijo"
                Me.grdListEB.TableStyles(0).GridColumnStyles(4).HeaderText = "Prefijo"
                Me.grdListEB.TableStyles(0).GridColumnStyles(4).Width = 80

                Me.grdListEB.TableStyles(0).GridColumnStyles(5).MappingName = "RangoInicial"
                Me.grdListEB.TableStyles(0).GridColumnStyles(5).HeaderText = "Rango Inicial"
                Me.grdListEB.TableStyles(0).GridColumnStyles(5).Width = 180

                Me.grdListEB.TableStyles(0).GridColumnStyles(6).MappingName = "RangoFinal"
                Me.grdListEB.TableStyles(0).GridColumnStyles(6).HeaderText = "Rango Final"
                Me.grdListEB.TableStyles(0).GridColumnStyles(6).Width = 180

                Me.grdListEB.TableStyles(0).GridColumnStyles(7).MappingName = "FecVigenciaDesde"
                Me.grdListEB.TableStyles(0).GridColumnStyles(7).HeaderText = "Fecha Vigencia Desde"
                Me.grdListEB.TableStyles(0).GridColumnStyles(7).Width = 180

                Me.grdListEB.TableStyles(0).GridColumnStyles(8).MappingName = "FecVigenciaHasta"
                Me.grdListEB.TableStyles(0).GridColumnStyles(8).HeaderText = "Fecha Vigencia Hasta"
                Me.grdListEB.TableStyles(0).GridColumnStyles(8).Width = 180

                Me.grdListEB.TableStyles(0).GridColumnStyles(9).MappingName = "travelAgenId"
                Me.grdListEB.TableStyles(0).GridColumnStyles(9).HeaderText = "travel id"
                Me.grdListEB.TableStyles(0).GridColumnStyles(9).Width = 0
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
                    Me.TabPage1.Enabled = True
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
                    Me.TabPage1.Enabled = False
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
            Me.TabPage1.Enabled = True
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

                    If (.SaveResolutionTextSupportDoc(mresolutionIDfromText, gstrUsuario)) Then
                        MessageBox.Show("Texto de Resolución almacenado con éxito", "Resolución Documento Soporte", MessageBoxButtons.OK)
                        Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)

                    End If
                End With
            Else

                Try
                    If (mValidate() = True) Then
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
                                .SaveSupportDoc(gstrUsuario, resolutionPast)
                            End With
                            MessageBox.Show("Resolución almacenada con exito", "Resolución Documento Soporte", MessageBoxButtons.OK)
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
                            Me.TabPage1.Enabled = False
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




        Private Function mValidate() As Boolean
            Dim objAppParamByTAB As TravelAgencies.ResolutionBE
            Dim resolutions As DataSet
            Dim validate As Boolean = True
            If (Not valParamMand()) Then
                Return False
            End If

            objAppParamByTAB = New TravelAgencies.ResolutionBE
            With objAppParamByTAB
                .MstrUdlFileName1 = gstrBackOfficeUDLName
                resolutions = .ListSupportDoc()
            End With

            Dim motivo As String = ""
            Dim cont As Integer = 0
            For Each r As DataRow In resolutions.Tables()(0).Rows()
                If (Not (r("ResolutionsSupportDocID").ToString().Equals(mintTABID.ToString()))) Then

                    If (TextBoxPref.Enabled AndAlso Trim(TextBoxPref.Text) <> "" And r("Prefijo").ToString() = TextBoxPref.Text And Not (r("Name").ToString().Equals(cboSucursal.Text))) Then
                        motivo = "Prefijo"
                        MsgBox(motivo & " ya esta asignado a otra sucursal.")
                        validate = False
                        Exit For
                    End If

                    If (TextBoxPref.Enabled AndAlso Trim(TextBoxPref.Text) <> "" And r("Prefijo").ToString() = TextBoxPref.Text And (r("Name").ToString().Equals(cboSucursal.Text))) Then
                        motivo = "Prefijo"
                        MsgBox(motivo & " ya esta asignado en esta sucursal.")
                        validate = False
                        Exit For
                    End If


                    If (r("Name").ToString().Equals(cboSucursal.Text)) And validateVigencyDates(r("FecVigenciaDesde"), r("FecVigenciaHasta")) Then
                        MsgBox("Ya existe una resolucion con esas fechas de Vigencia en esta sucursal.")
                        validate = False
                        Exit For
                    End If


                    If (r("Name").ToString().Equals(cboSucursal.Text)) And r("Numero").ToString() = TextBoxNumberResolution.Text Then
                        MsgBox("Ya existe una resolucion con ese Número en esta sucursal.")
                        validate = False
                        Exit For
                    End If


                    If (r("Name").ToString().Equals(cboSucursal.Text)) And r("Numero").ToString() = TextBoxNumberResolution.Text Then
                        MsgBox("Ya existe una resolucion con ese Número en esta sucursal.")
                        validate = False
                        Exit For
                    End If

                    If (r("Name").ToString().Equals(cboSucursal.Text)) And r("RangoInicial").ToString() = TextBoxRanI.Text And r("RangoFinal").ToString() = TextBoxRanF.Text Then
                        MsgBox("Ya existe una resolucion con ese rango de números en esta sucursal.")
                        validate = False
                        Exit For
                    End If

                End If
            Next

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




            If (RTrim(LTrim(Trim(cboSucursal.Text))).Equals("") Or RTrim(LTrim(Trim(TextBoxNumberResolution.Text))).Equals("") Or RTrim(LTrim(Trim(TextBoxRanI.Text))).Equals("") Or RTrim(LTrim(Trim(TextBoxRanF.Text))).Equals("")) Then
                MsgBox("Todos los campos deben ser obligatorios.")
                res = False
            Else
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
            TextBoxNumberResolution.Text = Me.grdListEB.Item(Me.grdListEB.CurrentCell.RowNumber, 2)
            TextBoxPref.Text = Me.grdListEB.Item(Me.grdListEB.CurrentCell.RowNumber, 4)
            TextBoxRanI.Text = Me.grdListEB.Item(Me.grdListEB.CurrentCell.RowNumber, 5)
            DateTimeResolution.Value = Me.grdListEB.Item(Me.grdListEB.CurrentCell.RowNumber, 3)
            TextBoxRanF.Text = Me.grdListEB.Item(Me.grdListEB.CurrentCell.RowNumber, 6)
            DateTimeSince.Value = Me.grdListEB.Item(Me.grdListEB.CurrentCell.RowNumber, 7)
            DateTimeTo.Value = Me.grdListEB.Item(Me.grdListEB.CurrentCell.RowNumber, 8)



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



        Protected Overrides Sub Finalize()
            MyBase.Finalize()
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
            If CType(grdListEB.DataSource, DataTable).Rows.Count < 1 Then
                Exit Sub
            End If
            If (nametab.Equals("TabPage1")) Then
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)


                Dim res As New TravelAgencies.ResolutionBE
                Dim resolution As DataSet

                travidToText = Me.grdListEB.Item(Me.grdListEB.CurrentCell.RowNumber, 9)

                res.MstrUdlFileName1 = gstrBackOfficeUDLName
                resolution = res.LoadResUpdateSupportDoc(travidToText)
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

            mresolutionIDfromText = Integer.Parse(dr("ResolutionsSupportDocID").ToString())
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
    End Class



End Namespace