Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Administration
    Public Class frmSuppliers
        'Inherits System.Windows.Forms.Form
        Inherits IntegraMenuUserC.ucIntegraBase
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
        Friend WithEvents grbBasics As System.Windows.Forms.GroupBox
        Friend WithEvents grbStock As System.Windows.Forms.GroupBox
        Friend WithEvents tabSupplier As System.Windows.Forms.TabControl
        Friend WithEvents tabList As System.Windows.Forms.TabPage
        Friend WithEvents tabDetails As System.Windows.Forms.TabPage
        Friend WithEvents grdListSuppliers As System.Windows.Forms.DataGrid
        Friend WithEvents Label6 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label7 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtAmadeusIataCode As System.Windows.Forms.TextBox
        Friend WithEvents txtAcronym As System.Windows.Forms.TextBox
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn5 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn6 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents chkTicketStock As System.Windows.Forms.CheckBox
        Friend WithEvents chkVoucherStock As System.Windows.Forms.CheckBox
        Friend WithEvents chkReportsInternationalTicketsToBSP As System.Windows.Forms.CheckBox
        Friend WithEvents chkReportsNationalTicketsToBSP As System.Windows.Forms.CheckBox
        Friend WithEvents chkVouchersInToReport As System.Windows.Forms.CheckBox
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents cmdAllTravelAgencyBranches As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdDeleteTravelAgencyBranch As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdDeleteAllTravelAgencyBranches As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdAddTravelAgencyBranch As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents lstTravelAgencyBranches As System.Windows.Forms.ListBox
        Friend WithEvents lstSupplierTravelAgencyBranches As System.Windows.Forms.ListBox
        Friend WithEvents ThirdPartyBasicData1 As UserControlThirdPartyBasicDataCustomer
        Friend WithEvents GroupBox2 As GroupBox
        Friend WithEvents ComboBoxTypeConMan As ComboBox
        Friend WithEvents TextBoxIDConMan As TextBox
        Friend WithEvents DateTimeFechaMan As DateTimePicker
        Friend WithEvents Label3 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label2 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label1 As IntegraMenuUserC.uscLabel
        Friend WithEvents ContextMenuStrip1 As ContextMenuStrip
        Friend WithEvents ContextMenuStrip2 As ContextMenuStrip
        Friend WithEvents pnlData As Panel
        Friend WithEvents Panel1 As Panel
        Friend WithEvents cmdSubCliente As Button
        Friend WithEvents cboDocSoporte As ComboBox
        Friend WithEvents lblSupporDocHandled As IntegraMenuUserC.uscLabel
        Friend WithEvents cboResidente As ComboBox
        Friend WithEvents UscLabel1 As IntegraMenuUserC.uscLabel
        Friend WithEvents chkmanejaPNR As CheckBox
        Friend WithEvents DataGridTextBoxColumn7 As System.Windows.Forms.DataGridTextBoxColumn
        Private Sub InitializeComponent()
            Me.components = New System.ComponentModel.Container()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmSuppliers))
            Me.tabSupplier = New System.Windows.Forms.TabControl()
            Me.tabList = New System.Windows.Forms.TabPage()
            Me.grdListSuppliers = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn6 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn5 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn7 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.tabDetails = New System.Windows.Forms.TabPage()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.cmdAllTravelAgencyBranches = New IntegraMenuUserC.uscIntegraBoton()
            Me.cmdDeleteTravelAgencyBranch = New IntegraMenuUserC.uscIntegraBoton()
            Me.cmdDeleteAllTravelAgencyBranches = New IntegraMenuUserC.uscIntegraBoton()
            Me.lstTravelAgencyBranches = New System.Windows.Forms.ListBox()
            Me.cmdAddTravelAgencyBranch = New IntegraMenuUserC.uscIntegraBoton()
            Me.lstSupplierTravelAgencyBranches = New System.Windows.Forms.ListBox()
            Me.pnlData = New System.Windows.Forms.Panel()
            Me.Panel1 = New System.Windows.Forms.Panel()
            Me.grbStock = New System.Windows.Forms.GroupBox()
            Me.cboResidente = New System.Windows.Forms.ComboBox()
            Me.UscLabel1 = New IntegraMenuUserC.uscLabel()
            Me.cboDocSoporte = New System.Windows.Forms.ComboBox()
            Me.cmdSubCliente = New System.Windows.Forms.Button()
            Me.GroupBox2 = New System.Windows.Forms.GroupBox()
            Me.ComboBoxTypeConMan = New System.Windows.Forms.ComboBox()
            Me.TextBoxIDConMan = New System.Windows.Forms.TextBox()
            Me.DateTimeFechaMan = New System.Windows.Forms.DateTimePicker()
            Me.Label3 = New IntegraMenuUserC.uscLabel()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.chkVouchersInToReport = New System.Windows.Forms.CheckBox()
            Me.chkReportsNationalTicketsToBSP = New System.Windows.Forms.CheckBox()
            Me.chkReportsInternationalTicketsToBSP = New System.Windows.Forms.CheckBox()
            Me.chkVoucherStock = New System.Windows.Forms.CheckBox()
            Me.chkTicketStock = New System.Windows.Forms.CheckBox()
            Me.txtAcronym = New System.Windows.Forms.TextBox()
            Me.txtAmadeusIataCode = New System.Windows.Forms.TextBox()
            Me.lblSupporDocHandled = New IntegraMenuUserC.uscLabel()
            Me.Label7 = New IntegraMenuUserC.uscLabel()
            Me.Label6 = New IntegraMenuUserC.uscLabel()
            Me.grbBasics = New System.Windows.Forms.GroupBox()
            Me.ThirdPartyBasicData1 = New BackOffice.Backoffice.UserControlThirdPartyBasicDataCustomer()
            Me.ContextMenuStrip1 = New System.Windows.Forms.ContextMenuStrip(Me.components)
            Me.ContextMenuStrip2 = New System.Windows.Forms.ContextMenuStrip(Me.components)
            Me.chkmanejaPNR = New System.Windows.Forms.CheckBox()
            Me.tabSupplier.SuspendLayout()
            Me.tabList.SuspendLayout()
            CType(Me.grdListSuppliers, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.tabDetails.SuspendLayout()
            Me.GroupBox1.SuspendLayout()
            Me.pnlData.SuspendLayout()
            Me.Panel1.SuspendLayout()
            Me.grbStock.SuspendLayout()
            Me.GroupBox2.SuspendLayout()
            Me.grbBasics.SuspendLayout()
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
            'tabSupplier
            '
            Me.tabSupplier.Controls.Add(Me.tabList)
            Me.tabSupplier.Controls.Add(Me.tabDetails)
            Me.tabSupplier.Dock = System.Windows.Forms.DockStyle.Fill
            Me.tabSupplier.Location = New System.Drawing.Point(0, 59)
            Me.tabSupplier.Multiline = True
            Me.tabSupplier.Name = "tabSupplier"
            Me.tabSupplier.SelectedIndex = 0
            Me.tabSupplier.Size = New System.Drawing.Size(1229, 768)
            Me.tabSupplier.TabIndex = 0
            '
            'tabList
            '
            Me.tabList.AutoScroll = True
            Me.tabList.Controls.Add(Me.grdListSuppliers)
            Me.tabList.Location = New System.Drawing.Point(4, 22)
            Me.tabList.Name = "tabList"
            Me.tabList.Size = New System.Drawing.Size(1221, 742)
            Me.tabList.TabIndex = 0
            Me.tabList.Text = "Lista"
            '
            'grdListSuppliers
            '
            Me.grdListSuppliers.DataMember = ""
            Me.grdListSuppliers.Dock = System.Windows.Forms.DockStyle.Fill
            Me.grdListSuppliers.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdListSuppliers.Location = New System.Drawing.Point(0, 0)
            Me.grdListSuppliers.Name = "grdListSuppliers"
            Me.grdListSuppliers.ReadOnly = True
            Me.grdListSuppliers.Size = New System.Drawing.Size(1221, 742)
            Me.grdListSuppliers.TabIndex = 0
            Me.grdListSuppliers.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
            '
            'DataGridTableStyle1
            '
            Me.DataGridTableStyle1.DataGrid = Me.grdListSuppliers
            Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn6, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3, Me.DataGridTextBoxColumn5, Me.DataGridTextBoxColumn7})
            Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.DataGridTableStyle1.ReadOnly = True
            '
            'DataGridTextBoxColumn1
            '
            Me.DataGridTextBoxColumn1.Format = ""
            Me.DataGridTextBoxColumn1.FormatInfo = Nothing
            Me.DataGridTextBoxColumn1.Width = 0
            '
            'DataGridTextBoxColumn6
            '
            Me.DataGridTextBoxColumn6.Format = ""
            Me.DataGridTextBoxColumn6.FormatInfo = Nothing
            Me.DataGridTextBoxColumn6.Width = 0
            '
            'DataGridTextBoxColumn2
            '
            Me.DataGridTextBoxColumn2.Format = ""
            Me.DataGridTextBoxColumn2.FormatInfo = Nothing
            Me.DataGridTextBoxColumn2.HeaderText = "Nombre"
            Me.DataGridTextBoxColumn2.Width = 150
            '
            'DataGridTextBoxColumn3
            '
            Me.DataGridTextBoxColumn3.Format = ""
            Me.DataGridTextBoxColumn3.FormatInfo = Nothing
            Me.DataGridTextBoxColumn3.HeaderText = "Código Iata"
            Me.DataGridTextBoxColumn3.Width = 150
            '
            'DataGridTextBoxColumn5
            '
            Me.DataGridTextBoxColumn5.Format = ""
            Me.DataGridTextBoxColumn5.FormatInfo = Nothing
            Me.DataGridTextBoxColumn5.HeaderText = "Sigla"
            Me.DataGridTextBoxColumn5.Width = 75
            '
            'DataGridTextBoxColumn7
            '
            Me.DataGridTextBoxColumn7.Format = ""
            Me.DataGridTextBoxColumn7.FormatInfo = Nothing
            Me.DataGridTextBoxColumn7.HeaderText = "Documento"
            Me.DataGridTextBoxColumn7.Width = 75
            '
            'tabDetails
            '
            Me.tabDetails.AutoScroll = True
            Me.tabDetails.Controls.Add(Me.GroupBox1)
            Me.tabDetails.Controls.Add(Me.pnlData)
            Me.tabDetails.Location = New System.Drawing.Point(4, 22)
            Me.tabDetails.Name = "tabDetails"
            Me.tabDetails.Size = New System.Drawing.Size(1221, 742)
            Me.tabDetails.TabIndex = 1
            Me.tabDetails.Text = "Detalles"
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.cmdAllTravelAgencyBranches)
            Me.GroupBox1.Controls.Add(Me.cmdDeleteTravelAgencyBranch)
            Me.GroupBox1.Controls.Add(Me.cmdDeleteAllTravelAgencyBranches)
            Me.GroupBox1.Controls.Add(Me.lstTravelAgencyBranches)
            Me.GroupBox1.Controls.Add(Me.cmdAddTravelAgencyBranch)
            Me.GroupBox1.Controls.Add(Me.lstSupplierTravelAgencyBranches)
            Me.GroupBox1.Location = New System.Drawing.Point(6, 518)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(1058, 175)
            Me.GroupBox1.TabIndex = 30
            Me.GroupBox1.TabStop = False
            Me.GroupBox1.Text = "Sucursales"
            '
            'cmdAllTravelAgencyBranches
            '
            Me.cmdAllTravelAgencyBranches.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.cmdAllTravelAgencyBranches.Location = New System.Drawing.Point(433, 37)
            Me.cmdAllTravelAgencyBranches.Name = "cmdAllTravelAgencyBranches"
            Me.cmdAllTravelAgencyBranches.Size = New System.Drawing.Size(32, 21)
            Me.cmdAllTravelAgencyBranches.TabIndex = 31
            Me.cmdAllTravelAgencyBranches.Text = ">>"
            Me.cmdAllTravelAgencyBranches.UseVisualStyleBackColor = False
            '
            'cmdDeleteTravelAgencyBranch
            '
            Me.cmdDeleteTravelAgencyBranch.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.cmdDeleteTravelAgencyBranch.Location = New System.Drawing.Point(433, 61)
            Me.cmdDeleteTravelAgencyBranch.Name = "cmdDeleteTravelAgencyBranch"
            Me.cmdDeleteTravelAgencyBranch.Size = New System.Drawing.Size(32, 21)
            Me.cmdDeleteTravelAgencyBranch.TabIndex = 32
            Me.cmdDeleteTravelAgencyBranch.Text = "<"
            Me.cmdDeleteTravelAgencyBranch.UseVisualStyleBackColor = False
            '
            'cmdDeleteAllTravelAgencyBranches
            '
            Me.cmdDeleteAllTravelAgencyBranches.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.cmdDeleteAllTravelAgencyBranches.Location = New System.Drawing.Point(433, 85)
            Me.cmdDeleteAllTravelAgencyBranches.Name = "cmdDeleteAllTravelAgencyBranches"
            Me.cmdDeleteAllTravelAgencyBranches.Size = New System.Drawing.Size(32, 21)
            Me.cmdDeleteAllTravelAgencyBranches.TabIndex = 33
            Me.cmdDeleteAllTravelAgencyBranches.Text = "<<"
            Me.cmdDeleteAllTravelAgencyBranches.UseVisualStyleBackColor = False
            '
            'lstTravelAgencyBranches
            '
            Me.lstTravelAgencyBranches.Location = New System.Drawing.Point(26, 25)
            Me.lstTravelAgencyBranches.Name = "lstTravelAgencyBranches"
            Me.lstTravelAgencyBranches.ScrollAlwaysVisible = True
            Me.lstTravelAgencyBranches.Size = New System.Drawing.Size(384, 82)
            Me.lstTravelAgencyBranches.TabIndex = 33
            '
            'cmdAddTravelAgencyBranch
            '
            Me.cmdAddTravelAgencyBranch.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.cmdAddTravelAgencyBranch.Location = New System.Drawing.Point(433, 12)
            Me.cmdAddTravelAgencyBranch.Name = "cmdAddTravelAgencyBranch"
            Me.cmdAddTravelAgencyBranch.Size = New System.Drawing.Size(32, 21)
            Me.cmdAddTravelAgencyBranch.TabIndex = 30
            Me.cmdAddTravelAgencyBranch.Text = ">"
            Me.cmdAddTravelAgencyBranch.UseVisualStyleBackColor = False
            '
            'lstSupplierTravelAgencyBranches
            '
            Me.lstSupplierTravelAgencyBranches.Location = New System.Drawing.Point(489, 24)
            Me.lstSupplierTravelAgencyBranches.Name = "lstSupplierTravelAgencyBranches"
            Me.lstSupplierTravelAgencyBranches.ScrollAlwaysVisible = True
            Me.lstSupplierTravelAgencyBranches.Size = New System.Drawing.Size(384, 82)
            Me.lstSupplierTravelAgencyBranches.TabIndex = 31
            '
            'pnlData
            '
            Me.pnlData.Controls.Add(Me.Panel1)
            Me.pnlData.Dock = System.Windows.Forms.DockStyle.Top
            Me.pnlData.Location = New System.Drawing.Point(0, 0)
            Me.pnlData.Name = "pnlData"
            Me.pnlData.Size = New System.Drawing.Size(1221, 512)
            Me.pnlData.TabIndex = 31
            '
            'Panel1
            '
            Me.Panel1.Controls.Add(Me.grbStock)
            Me.Panel1.Controls.Add(Me.grbBasics)
            Me.Panel1.Dock = System.Windows.Forms.DockStyle.Fill
            Me.Panel1.Location = New System.Drawing.Point(0, 0)
            Me.Panel1.Name = "Panel1"
            Me.Panel1.Size = New System.Drawing.Size(1221, 512)
            Me.Panel1.TabIndex = 2
            '
            'grbStock
            '
            Me.grbStock.Controls.Add(Me.chkmanejaPNR)
            Me.grbStock.Controls.Add(Me.cboResidente)
            Me.grbStock.Controls.Add(Me.UscLabel1)
            Me.grbStock.Controls.Add(Me.cboDocSoporte)
            Me.grbStock.Controls.Add(Me.cmdSubCliente)
            Me.grbStock.Controls.Add(Me.GroupBox2)
            Me.grbStock.Controls.Add(Me.chkVouchersInToReport)
            Me.grbStock.Controls.Add(Me.chkReportsNationalTicketsToBSP)
            Me.grbStock.Controls.Add(Me.chkReportsInternationalTicketsToBSP)
            Me.grbStock.Controls.Add(Me.chkVoucherStock)
            Me.grbStock.Controls.Add(Me.chkTicketStock)
            Me.grbStock.Controls.Add(Me.txtAcronym)
            Me.grbStock.Controls.Add(Me.txtAmadeusIataCode)
            Me.grbStock.Controls.Add(Me.lblSupporDocHandled)
            Me.grbStock.Controls.Add(Me.Label7)
            Me.grbStock.Controls.Add(Me.Label6)
            Me.grbStock.FlatStyle = System.Windows.Forms.FlatStyle.Flat
            Me.grbStock.Location = New System.Drawing.Point(538, 0)
            Me.grbStock.Name = "grbStock"
            Me.grbStock.Size = New System.Drawing.Size(500, 512)
            Me.grbStock.TabIndex = 1
            Me.grbStock.TabStop = False
            Me.grbStock.Text = "Stock de Documentos"
            '
            'cboResidente
            '
            Me.cboResidente.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboResidente.FormattingEnabled = True
            Me.cboResidente.Items.AddRange(New Object() {"Seleccione", "Si", "No"})
            Me.cboResidente.Location = New System.Drawing.Point(384, 301)
            Me.cboResidente.Margin = New System.Windows.Forms.Padding(2)
            Me.cboResidente.Name = "cboResidente"
            Me.cboResidente.Size = New System.Drawing.Size(85, 21)
            Me.cboResidente.TabIndex = 30
            '
            'UscLabel1
            '
            Me.UscLabel1.AutoSize = True
            Me.UscLabel1.Location = New System.Drawing.Point(278, 305)
            Me.UscLabel1.Name = "UscLabel1"
            Me.UscLabel1.Size = New System.Drawing.Size(101, 13)
            Me.UscLabel1.TabIndex = 29
            Me.UscLabel1.Text = "Reside en Colombia"
            '
            'cboDocSoporte
            '
            Me.cboDocSoporte.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboDocSoporte.FormattingEnabled = True
            Me.cboDocSoporte.Items.AddRange(New Object() {"Seleccione", "Si", "No"})
            Me.cboDocSoporte.Location = New System.Drawing.Point(176, 301)
            Me.cboDocSoporte.Margin = New System.Windows.Forms.Padding(2)
            Me.cboDocSoporte.Name = "cboDocSoporte"
            Me.cboDocSoporte.Size = New System.Drawing.Size(85, 21)
            Me.cboDocSoporte.TabIndex = 28
            '
            'cmdSubCliente
            '
            Me.cmdSubCliente.Enabled = False
            Me.cmdSubCliente.Location = New System.Drawing.Point(35, 467)
            Me.cmdSubCliente.Name = "cmdSubCliente"
            Me.cmdSubCliente.Size = New System.Drawing.Size(124, 34)
            Me.cmdSubCliente.TabIndex = 27
            Me.cmdSubCliente.Text = "SubProveedores"
            Me.cmdSubCliente.UseVisualStyleBackColor = True
            '
            'GroupBox2
            '
            Me.GroupBox2.Controls.Add(Me.ComboBoxTypeConMan)
            Me.GroupBox2.Controls.Add(Me.TextBoxIDConMan)
            Me.GroupBox2.Controls.Add(Me.DateTimeFechaMan)
            Me.GroupBox2.Controls.Add(Me.Label3)
            Me.GroupBox2.Controls.Add(Me.Label2)
            Me.GroupBox2.Controls.Add(Me.Label1)
            Me.GroupBox2.Location = New System.Drawing.Point(35, 339)
            Me.GroupBox2.Margin = New System.Windows.Forms.Padding(2)
            Me.GroupBox2.Name = "GroupBox2"
            Me.GroupBox2.Padding = New System.Windows.Forms.Padding(2)
            Me.GroupBox2.Size = New System.Drawing.Size(387, 121)
            Me.GroupBox2.TabIndex = 18
            Me.GroupBox2.TabStop = False
            Me.GroupBox2.Text = "Información Contrato de Mandato"
            '
            'ComboBoxTypeConMan
            '
            Me.ComboBoxTypeConMan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.ComboBoxTypeConMan.FormattingEnabled = True
            Me.ComboBoxTypeConMan.Location = New System.Drawing.Point(53, 55)
            Me.ComboBoxTypeConMan.Margin = New System.Windows.Forms.Padding(2)
            Me.ComboBoxTypeConMan.Name = "ComboBoxTypeConMan"
            Me.ComboBoxTypeConMan.Size = New System.Drawing.Size(177, 21)
            Me.ComboBoxTypeConMan.TabIndex = 28
            '
            'TextBoxIDConMan
            '
            Me.TextBoxIDConMan.Location = New System.Drawing.Point(53, 33)
            Me.TextBoxIDConMan.Margin = New System.Windows.Forms.Padding(2)
            Me.TextBoxIDConMan.Name = "TextBoxIDConMan"
            Me.TextBoxIDConMan.Size = New System.Drawing.Size(177, 20)
            Me.TextBoxIDConMan.TabIndex = 27
            '
            'DateTimeFechaMan
            '
            Me.DateTimeFechaMan.Enabled = False
            Me.DateTimeFechaMan.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.DateTimeFechaMan.Location = New System.Drawing.Point(53, 79)
            Me.DateTimeFechaMan.Margin = New System.Windows.Forms.Padding(2)
            Me.DateTimeFechaMan.Name = "DateTimeFechaMan"
            Me.DateTimeFechaMan.Size = New System.Drawing.Size(117, 20)
            Me.DateTimeFechaMan.TabIndex = 29
            '
            'Label3
            '
            Me.Label3.AutoSize = True
            Me.Label3.Location = New System.Drawing.Point(10, 61)
            Me.Label3.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label3.Name = "Label3"
            Me.Label3.Size = New System.Drawing.Size(31, 13)
            Me.Label3.TabIndex = 2
            Me.Label3.Text = "Tipo:"
            '
            'Label2
            '
            Me.Label2.AutoSize = True
            Me.Label2.Location = New System.Drawing.Point(10, 37)
            Me.Label2.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(21, 13)
            Me.Label2.TabIndex = 1
            Me.Label2.Text = "ID:"
            '
            'Label1
            '
            Me.Label1.AutoSize = True
            Me.Label1.Location = New System.Drawing.Point(10, 83)
            Me.Label1.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(40, 13)
            Me.Label1.TabIndex = 0
            Me.Label1.Text = "Fecha:"
            '
            'chkVouchersInToReport
            '
            Me.chkVouchersInToReport.AutoSize = True
            Me.chkVouchersInToReport.CheckAlign = System.Drawing.ContentAlignment.MiddleRight
            Me.chkVouchersInToReport.Location = New System.Drawing.Point(35, 177)
            Me.chkVouchersInToReport.Name = "chkVouchersInToReport"
            Me.chkVouchersInToReport.Size = New System.Drawing.Size(175, 17)
            Me.chkVouchersInToReport.TabIndex = 24
            Me.chkVouchersInToReport.Text = "Incluye Vouchers en el Reporte"
            '
            'chkReportsNationalTicketsToBSP
            '
            Me.chkReportsNationalTicketsToBSP.AutoSize = True
            Me.chkReportsNationalTicketsToBSP.CheckAlign = System.Drawing.ContentAlignment.MiddleRight
            Me.chkReportsNationalTicketsToBSP.Location = New System.Drawing.Point(35, 142)
            Me.chkReportsNationalTicketsToBSP.Name = "chkReportsNationalTicketsToBSP"
            Me.chkReportsNationalTicketsToBSP.Size = New System.Drawing.Size(190, 17)
            Me.chkReportsNationalTicketsToBSP.TabIndex = 23
            Me.chkReportsNationalTicketsToBSP.Text = "Reporta ventas Nacionales al BSP"
            '
            'chkReportsInternationalTicketsToBSP
            '
            Me.chkReportsInternationalTicketsToBSP.AutoSize = True
            Me.chkReportsInternationalTicketsToBSP.CheckAlign = System.Drawing.ContentAlignment.MiddleRight
            Me.chkReportsInternationalTicketsToBSP.Location = New System.Drawing.Point(35, 108)
            Me.chkReportsInternationalTicketsToBSP.Name = "chkReportsInternationalTicketsToBSP"
            Me.chkReportsInternationalTicketsToBSP.Size = New System.Drawing.Size(209, 17)
            Me.chkReportsInternationalTicketsToBSP.TabIndex = 22
            Me.chkReportsInternationalTicketsToBSP.Text = "Reporta ventas Internacionales al BSP"
            '
            'chkVoucherStock
            '
            Me.chkVoucherStock.AutoSize = True
            Me.chkVoucherStock.CheckAlign = System.Drawing.ContentAlignment.MiddleRight
            Me.chkVoucherStock.Location = New System.Drawing.Point(35, 73)
            Me.chkVoucherStock.Name = "chkVoucherStock"
            Me.chkVoucherStock.Size = New System.Drawing.Size(154, 17)
            Me.chkVoucherStock.TabIndex = 21
            Me.chkVoucherStock.Text = "Controla Stock de Voucher"
            '
            'chkTicketStock
            '
            Me.chkTicketStock.AutoSize = True
            Me.chkTicketStock.CheckAlign = System.Drawing.ContentAlignment.MiddleRight
            Me.chkTicketStock.Location = New System.Drawing.Point(35, 39)
            Me.chkTicketStock.Name = "chkTicketStock"
            Me.chkTicketStock.Size = New System.Drawing.Size(155, 17)
            Me.chkTicketStock.TabIndex = 20
            Me.chkTicketStock.Text = "Controla Stock de Tiquetes"
            '
            'txtAcronym
            '
            Me.txtAcronym.Location = New System.Drawing.Point(176, 273)
            Me.txtAcronym.MaxLength = 3
            Me.txtAcronym.Name = "txtAcronym"
            Me.txtAcronym.Size = New System.Drawing.Size(40, 20)
            Me.txtAcronym.TabIndex = 26
            '
            'txtAmadeusIataCode
            '
            Me.txtAmadeusIataCode.Location = New System.Drawing.Point(176, 241)
            Me.txtAmadeusIataCode.Name = "txtAmadeusIataCode"
            Me.txtAmadeusIataCode.Size = New System.Drawing.Size(80, 20)
            Me.txtAmadeusIataCode.TabIndex = 25
            '
            'lblSupporDocHandled
            '
            Me.lblSupporDocHandled.AutoSize = True
            Me.lblSupporDocHandled.Location = New System.Drawing.Point(35, 306)
            Me.lblSupporDocHandled.Name = "lblSupporDocHandled"
            Me.lblSupporDocHandled.Size = New System.Drawing.Size(136, 13)
            Me.lblSupporDocHandled.TabIndex = 12
            Me.lblSupporDocHandled.Text = "Maneja documento soporte"
            '
            'Label7
            '
            Me.Label7.AutoSize = True
            Me.Label7.Location = New System.Drawing.Point(35, 273)
            Me.Label7.Name = "Label7"
            Me.Label7.Size = New System.Drawing.Size(30, 13)
            Me.Label7.TabIndex = 12
            Me.Label7.Text = "Sigla"
            '
            'Label6
            '
            Me.Label6.AutoSize = True
            Me.Label6.Location = New System.Drawing.Point(35, 241)
            Me.Label6.Name = "Label6"
            Me.Label6.Size = New System.Drawing.Size(107, 13)
            Me.Label6.TabIndex = 11
            Me.Label6.Text = "Código de Proveedor"
            '
            'grbBasics
            '
            Me.grbBasics.Controls.Add(Me.ThirdPartyBasicData1)
            Me.grbBasics.Dock = System.Windows.Forms.DockStyle.Left
            Me.grbBasics.Location = New System.Drawing.Point(0, 0)
            Me.grbBasics.Name = "grbBasics"
            Me.grbBasics.Size = New System.Drawing.Size(528, 512)
            Me.grbBasics.TabIndex = 0
            Me.grbBasics.TabStop = False
            Me.grbBasics.Text = "Básicas"
            '
            'ThirdPartyBasicData1
            '
            Me.ThirdPartyBasicData1.AutoScroll = True
            Me.ThirdPartyBasicData1.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.ThirdPartyBasicData1.IsCustomer1 = False
            Me.ThirdPartyBasicData1.IsSupplier1 = True
            Me.ThirdPartyBasicData1.Location = New System.Drawing.Point(6, 18)
            Me.ThirdPartyBasicData1.Name = "ThirdPartyBasicData1"
            Me.ThirdPartyBasicData1.Size = New System.Drawing.Size(509, 480)
            Me.ThirdPartyBasicData1.SupplierHidden1 = False
            Me.ThirdPartyBasicData1.TabIndex = 0
            '
            'ContextMenuStrip1
            '
            Me.ContextMenuStrip1.ImageScalingSize = New System.Drawing.Size(20, 20)
            Me.ContextMenuStrip1.Name = "ContextMenuStrip1"
            Me.ContextMenuStrip1.Size = New System.Drawing.Size(61, 4)
            '
            'ContextMenuStrip2
            '
            Me.ContextMenuStrip2.ImageScalingSize = New System.Drawing.Size(20, 20)
            Me.ContextMenuStrip2.Name = "ContextMenuStrip2"
            Me.ContextMenuStrip2.Size = New System.Drawing.Size(61, 4)
            '
            'chkmanejaPNR
            '
            Me.chkmanejaPNR.AutoSize = True
            Me.chkmanejaPNR.CheckAlign = System.Drawing.ContentAlignment.MiddleRight
            Me.chkmanejaPNR.Location = New System.Drawing.Point(38, 209)
            Me.chkmanejaPNR.Name = "chkmanejaPNR"
            Me.chkmanejaPNR.Size = New System.Drawing.Size(180, 17)
            Me.chkmanejaPNR.TabIndex = 31
            Me.chkmanejaPNR.Text = "Maneja Tiquetes por Localizador"
            '
            'frmSuppliers
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.tabSupplier)
            Me.Name = "frmSuppliers"
            Me.Size = New System.Drawing.Size(1229, 827)
            Me.Controls.SetChildIndex(Me.tabSupplier, 0)
            Me.tabSupplier.ResumeLayout(False)
            Me.tabList.ResumeLayout(False)
            CType(Me.grdListSuppliers, System.ComponentModel.ISupportInitialize).EndInit()
            Me.tabDetails.ResumeLayout(False)
            Me.GroupBox1.ResumeLayout(False)
            Me.pnlData.ResumeLayout(False)
            Me.Panel1.ResumeLayout(False)
            Me.grbStock.ResumeLayout(False)
            Me.grbStock.PerformLayout()
            Me.GroupBox2.ResumeLayout(False)
            Me.GroupBox2.PerformLayout()
            Me.grbBasics.ResumeLayout(False)
            Me.ResumeLayout(False)

        End Sub

#End Region


        Private mintSupplierID As Integer
        Private mintThirdPartyID As Integer
        Private mintRowCount As Integer
        Private mdsTravelAgencyBranches As DataSet
        Private oParams As Collection
        Public Event Desechar(ByVal TagID As Integer)




        Private Sub frmSuppliers_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            ThirdPartyBasicData1.IsSupplier1 = True
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)

            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)


            Call gTlbSaveToolBarState(Me.Name)

            ThirdPartyBasicData1.txtCodigoSubCliente.Visible = False
            ThirdPartyBasicData1.lblSubCliente.Visible = False
            Me.tabDetails.Enabled = False

            'Me.ThirdPartyBasicData1.txtLastName.Visible = False
            'Me.ThirdPartyBasicData1.Label1.Visible = False

            Call mLoadListSuppliers()
        End Sub

        Private Sub mLoadListSuppliers()
            Dim objSuppliers As Suppliers.clsSuppliers
            Dim dsListSuppliers As DataSet

            Try
                objSuppliers = New Suppliers.clsSuppliers

                With objSuppliers
                    .UdlFileName = gstrBackOfficeUDLName
                    .ThirdPartyID = 0
                    .ThirdParty.DocumentNumber = "%"
                    .ThirdParty.FirstName = "%"
                    .ThirdParty.LastName = "%"
                    .ThirdParty.TravelAgencyBranchID = gintTravelAgencyBranchID

                    dsListSuppliers = .List
                End With

                mintRowCount = dsListSuppliers.Tables(0).Rows.Count - 1

                Me.grdListSuppliers.DataSource = dsListSuppliers.Tables(0)
                Me.grdListSuppliers.TableStyles(0).MappingName = dsListSuppliers.Tables(0).TableName
                Me.grdListSuppliers.TableStyles(0).GridColumnStyles(0).MappingName = "ID"
                Me.grdListSuppliers.TableStyles(0).GridColumnStyles(1).MappingName = "ThirdPartyID"
                Me.grdListSuppliers.TableStyles(0).GridColumnStyles(2).MappingName = "FirstName"
                Me.grdListSuppliers.TableStyles(0).GridColumnStyles(3).MappingName = "AmadeusIataCode"
                Me.grdListSuppliers.TableStyles(0).GridColumnStyles(4).MappingName = "Acronym"
                Me.grdListSuppliers.TableStyles(0).GridColumnStyles(5).MappingName = "DocumentNumber"

            Catch ex As Exception
                Dim exe As New IntegraExceptions.clsException
                exe.SaveException(ex.Message.ToString, ex.StackTrace.ToString, System.Reflection.MethodInfo.GetCurrentMethod.Name, "", ex.Source.ToString)
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

            Finally
                objSuppliers = Nothing
            End Try
        End Sub

        Private Sub mLoadBasciTable()
            Dim objCountries As Countries.clsCountries
            Dim objDataSet As DataSet
            Dim objCities As Cities.clsCities


            Try
                loadTypesSup()

                loadTypeCM()
                loadHandledSupportDoc()
                loadHandledResidente()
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

                Call gLoadComboBoxWithBasicTables("IdentificationDocuments", Me.ThirdPartyBasicData1.lstDocumentType)
                Call gLoadComboBoxWithBasicTables("TaxPayerType", Me.ThirdPartyBasicData1.lstTaxPayerType)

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

        Private Sub loadTypeCM()
            Dim objSupplier As Suppliers.clsSuppliers
            Dim dataset_Types As New DataSet
            Dim dr As DataRow


            objSupplier = New Suppliers.clsSuppliers()
            objSupplier.UdlFileName = gstrBackOfficeUDLName
            dataset_Types = objSupplier.loadTypesCM()
            If dataset_Types.Tables(0).Rows().Count > 0 Then
                dr = dataset_Types.Tables(0).NewRow()
                dr("name") = "Seleccione..."
                dr("id") = 0
                dataset_Types.Tables(0).Rows.Add(dr)
                ComboBoxTypeConMan.DataSource = dataset_Types.Tables(0)
                ComboBoxTypeConMan.DisplayMember = "name"
                ComboBoxTypeConMan.ValueMember = "id"
                ComboBoxTypeConMan.SelectedValue = 0
            End If

        End Sub
        Private Sub loadHandledSupportDoc()
            Dim objSupplier As Suppliers.clsSuppliers
            Dim dataset_Types As New DataSet
            objSupplier = New Suppliers.clsSuppliers()
            objSupplier.UdlFileName = gstrBackOfficeUDLName
            dataset_Types = objSupplier.loadHandledSupportDoc()
            If dataset_Types.Tables(0).Rows().Count > 0 Then
                cboDocSoporte.DataSource = dataset_Types.Tables(0)
                cboDocSoporte.DisplayMember = "description"
                cboDocSoporte.ValueMember = "id"
                cboDocSoporte.SelectedValue = 0
            End If
            cboDocSoporte.SelectedIndex = 0

        End Sub

        Private Sub loadHandledResidente()
            Dim objSupplier As Suppliers.clsSuppliers
            Dim dataset_Types As New DataSet
            objSupplier = New Suppliers.clsSuppliers()
            objSupplier.UdlFileName = gstrBackOfficeUDLName
            dataset_Types = objSupplier.loadHandledResidente()
            If dataset_Types.Tables(0).Rows().Count > 0 Then
                cboResidente.DataSource = dataset_Types.Tables(0)
                cboResidente.DisplayMember = "description"
                cboResidente.ValueMember = "id"
                cboResidente.SelectedValue = 0
            End If
            cboResidente.SelectedIndex = 0

        End Sub

        Private Sub loadTypesSup()
            Dim objSupplier As Suppliers.clsSuppliers
            Dim dataset_Types As New DataSet
            objSupplier = New Suppliers.clsSuppliers()
            objSupplier.UdlFileName = gstrBackOfficeUDLName
            dataset_Types = objSupplier.loadTypes()
            Me.ThirdPartyBasicData1.loadSupplierTypes(dataset_Types)

        End Sub

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                    Call gFirstitem(Me.grdListSuppliers)
                    Call EditItem()
                Case 1 'Anterior
                    Call gPrevItem(Me.grdListSuppliers)
                    Call EditItem()
                Case 2 'Siguiente
                    Call gNextItem(Me.grdListSuppliers, mintRowCount)
                    Call EditItem()
                Case 3 'Ultimo
                    Call gLastItem(Me.grdListSuppliers, mintRowCount)
                    Call EditItem()
                Case 4 'Buscar
                    Call Search()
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

                    Me.tabDetails.Enabled = True

                    Me.tabSupplier.SelectedTab = Me.tabDetails
                Case 7 'Grabar
                    Call SaveItem()
                Case 8 'Deshacer
                    Call gTlbActivateNavigation()

                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

                    Call gTlbSaveToolBarState(Me.Name)

                    Me.tabDetails.Enabled = False
                    Me.tabSupplier.SelectedTab = Me.tabList
                Case 9 'Borrar
                    Call DeleteItem()
                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub

        Private Sub NewItem()
            Me.tabDetails.Enabled = True
            Me.tabSupplier.SelectedTab = Me.tabDetails

            Call mLoadBasciTable()

            Call mListTravelAgencyBranches()

            mintSupplierID = 0
            mintThirdPartyID = 0
            Me.ThirdPartyBasicData1.TextBoxDV.Text = ""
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
            'Me.ThirdPartyBasicData1.lstCity.SelectedIndex = 0
            Me.ThirdPartyBasicData1.lstDocumentType.SelectedIndex = 0
            Me.ThirdPartyBasicData1.lstTaxPayerType.SelectedIndex = 0
            Me.ThirdPartyBasicData1.txtCodeDANE.Text = ""
            Me.chkReportsInternationalTicketsToBSP.Checked = False
            Me.chkReportsNationalTicketsToBSP.Checked = False
            Me.chkTicketStock.Checked = False
            Me.chkVouchersInToReport.Checked = False
            Me.chkmanejaPNR.Checked = False
            Me.chkVoucherStock.Checked = False
            Me.txtAcronym.Text = ""
            Me.txtAmadeusIataCode.Text = ""
            Me.lstSupplierTravelAgencyBranches.Items.Clear()
            Me.TextBoxIDConMan.Text = ""
            Me.ThirdPartyBasicData1.lsNaturaleza.SelectedIndex = 0
            Me.ThirdPartyBasicData1.txtActividad.Text = ""
            cmdSubCliente.Enabled = False

            Call gTlbDeActivateNavigation()

            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)

            Call gTlbSaveToolBarState(Me.Name)
        End Sub

        Private Sub EditItem()
            Dim objSupplier As Suppliers.clsSuppliers
            Dim intIndex As Integer
            Dim intIndex1 As Integer

            mintSupplierID = Me.grdListSuppliers.Item(Me.grdListSuppliers.CurrentCell.RowNumber, 0)
            mintThirdPartyID = Me.grdListSuppliers.Item(Me.grdListSuppliers.CurrentCell.RowNumber, 1)

            Try
                Call mLoadBasciTable()

                Call mListTravelAgencyBranches()

                objSupplier = New Suppliers.clsSuppliers
                objSupplier.UdlFileName = gstrBackOfficeUDLName
                objSupplier.ID = mintSupplierID
                objSupplier.Load()
                Me.ThirdPartyBasicData1.ComboBoxTypeSupplier.SelectedValue = objSupplier.Suptype
                Me.ThirdPartyBasicData1.txtFirstName.Text = objSupplier.ThirdParty.FirstName
                Me.ThirdPartyBasicData1.txtLastName.Text = objSupplier.ThirdParty.LastName

                Me.ThirdPartyBasicData1.txtMobile.Text = objSupplier.ThirdParty.MobilePhoneNumber
                Me.ThirdPartyBasicData1.txtPhone.Text = objSupplier.ThirdParty.PhoneNumber
                Me.ThirdPartyBasicData1.txtPOBox.Text = objSupplier.ThirdParty.POBox
                Me.ThirdPartyBasicData1.txtFax.Text = objSupplier.ThirdParty.FaxNumber
                Me.ThirdPartyBasicData1.txtEmail.Text = objSupplier.ThirdParty.Email
                Me.ThirdPartyBasicData1.txtDocumentNumber.Text = objSupplier.ThirdParty.DocumentNumber
                Me.ThirdPartyBasicData1.txtDocumentNumber.Enabled = False
                Me.ThirdPartyBasicData1.txtAddress.Text = objSupplier.ThirdParty.Address

                Me.ThirdPartyBasicData1.txtActividad.Text = objSupplier.sActividad
                Me.ThirdPartyBasicData1.txtActividad.Tag = objSupplier.Actividad
                Me.ThirdPartyBasicData1.lsNaturaleza.SelectedItem = objSupplier.Naturaleza

                If (Not objSupplier.TypeCM = 0) Then
                    Me.TextBoxIDConMan.Text = objSupplier.IdCM
                    Me.ComboBoxTypeConMan.SelectedValue = objSupplier.TypeCM
                    Me.DateTimeFechaMan.Value = objSupplier.DateCM
                End If



                RemoveHandler Me.ThirdPartyBasicData1.lstCountry.SelectedIndexChanged, AddressOf Me.ThirdPartyBasicData1.lstCountry_SelectedIndexChanged
                Me.ThirdPartyBasicData1.lstCountry.SelectedValue = objSupplier.ThirdParty.CountryID
                AddHandler Me.ThirdPartyBasicData1.lstCountry.SelectedIndexChanged, AddressOf Me.ThirdPartyBasicData1.lstCountry_SelectedIndexChanged

                Call mLoadCityByCountry()

                RemoveHandler Me.ThirdPartyBasicData1.lstCity.SelectedIndexChanged, AddressOf Me.ThirdPartyBasicData1.lstCity_SelectedIndexChanged
                Me.ThirdPartyBasicData1.lstCity.SelectedValue = objSupplier.ThirdParty.CityIataCode
                AddHandler Me.ThirdPartyBasicData1.lstCity.SelectedIndexChanged, AddressOf Me.ThirdPartyBasicData1.lstCity_SelectedIndexChanged

                Me.ThirdPartyBasicData1.lstDocumentType.SelectedValue = objSupplier.ThirdParty.DocumentTypeID
                Me.ThirdPartyBasicData1.TextBoxDV.Text = IIf(objSupplier.ThirdParty.MstrDigitVerification1.ToString().Equals("-1"), "", objSupplier.ThirdParty.MstrDigitVerification1.ToString())
                Me.ThirdPartyBasicData1.lstTaxPayerType.SelectedValue = objSupplier.ThirdParty.TaxPayerTypeID
                Me.ThirdPartyBasicData1.txtCodeDANE.Text = objSupplier.ThirdParty.CodeDANE
                Me.txtAmadeusIataCode.Text = objSupplier.AmadeusIataCode
                Me.txtAcronym.Text = objSupplier.Acronym
                Me.chkVoucherStock.Checked = objSupplier.VoucherStock
                Me.chkVouchersInToReport.Checked = objSupplier.VouchersInToReport
                chkmanejaPNR.Checked = objSupplier.handledTqtbyPNR
                Me.chkTicketStock.Checked = objSupplier.TicketStock
                Me.chkReportsNationalTicketsToBSP.Checked = objSupplier.ReportsNationalTicketsToBSP
                Me.chkReportsInternationalTicketsToBSP.Checked = objSupplier.ReportsInternationalTicketsToBSP
                If objSupplier.HandledSupportDoc Then
                    Me.cboDocSoporte.SelectedValue = 2
                ElseIf Not objSupplier.HandledSupportDoc Then
                    Me.cboDocSoporte.SelectedValue = 3
                Else
                    Me.cboDocSoporte.SelectedValue = 1
                End If

                If objSupplier.HandledResidente Then
                    Me.cboResidente.SelectedValue = 2
                ElseIf Not objSupplier.HandledResidente Then
                    Me.cboResidente.SelectedValue = 3
                Else
                    Me.cboResidente.SelectedValue = 1
                End If

                Me.lstSupplierTravelAgencyBranches.Items.Clear()

                If objSupplier.TravelAgencyBranches.Tables.Count > 0 Then
                    For intIndex = 0 To objSupplier.TravelAgencyBranches.Tables(0).Rows.Count - 1
                        Me.lstSupplierTravelAgencyBranches.Items.Add(CType(objSupplier.TravelAgencyBranches.Tables(0).Rows(intIndex).Item("TravelAgencyBranchId"), String) & Space(3) & objSupplier.TravelAgencyBranches.Tables(0).Rows(intIndex).Item("Name"))
                    Next

                    'Adición 01032006
                    For intIndex = 0 To Me.lstSupplierTravelAgencyBranches.Items.Count - 1
                        For intIndex1 = 0 To Me.lstTravelAgencyBranches.Items.Count - 1
                            If Me.lstTravelAgencyBranches.Items.Item(intIndex1) = Me.lstSupplierTravelAgencyBranches.Items.Item(intIndex) Then
                                Me.lstTravelAgencyBranches.Items.RemoveAt(intIndex1)

                                Exit For
                            End If
                        Next
                    Next
                End If

                HabilitaBotonSub()
                'cmdSubCliente.Enabled = True

            Catch ex As Exception
                Dim exe As New IntegraExceptions.clsException
                exe.SaveException(ex.Message.ToString, ex.StackTrace.ToString, System.Reflection.MethodInfo.GetCurrentMethod.Name, "", ex.Source.ToString)
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objSupplier = Nothing
            End Try
        End Sub

        Private Sub HabilitaBotonSub()      '//////////////////////// SUBCLIENTE

            mintThirdPartyID = Me.grdListSuppliers.Item(Me.grdListSuppliers.CurrentCell.RowNumber, 1)

            Dim obj As New Customer.SubCustomer, siHab As Boolean

            Try
                obj.UdlFileName = gstrBackOfficeUDLName
                If obj.IsSub(mintThirdPartyID, False) = False Then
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

        Private Sub SaveItem()
            Dim objSupplier As Suppliers.clsSuppliers
            Dim intindex As Integer
            Dim objrow As DataRow

            objSupplier = New Suppliers.clsSuppliers

            Call CreateDataset()

            For intindex = 0 To Me.lstSupplierTravelAgencyBranches.Items.Count - 1
                objrow = mdsTravelAgencyBranches.Tables("TravelAgencyBranches").NewRow
                objrow("SupplierID") = mintSupplierID
                objrow("TravelAgencyBranchID") = CType(Mid(Me.lstSupplierTravelAgencyBranches.Items.Item(intindex), 1, InStr(Me.lstSupplierTravelAgencyBranches.Items.Item(intindex), "   ", CompareMethod.Text)), Integer)

                mdsTravelAgencyBranches.Tables("TravelAgencyBranches").Rows.Add(objrow)
            Next

            Try
                If mValidate() = True Then
                    With objSupplier
                        .UdlFileName = gstrBackOfficeUDLName
                        .ID = mintSupplierID
                        If mintSupplierID > 0 Then
                            .ThirdPartyID = Me.grdListSuppliers.Item(Me.grdListSuppliers.CurrentCell.RowNumber, 1)
                        Else
                            .ThirdPartyID = mintThirdPartyID
                        End If
                        .Acronym = Me.txtAcronym.Text
                        .AmadeusIataCode = Me.txtAmadeusIataCode.Text
                        .ReportsInternationalTicketsToBSP = Me.chkReportsInternationalTicketsToBSP.Checked
                        .ReportsNationalTicketsToBSP = Me.chkReportsNationalTicketsToBSP.Checked
                        .handledTqtbyPNR = Me.chkmanejaPNR.Checked
                        .TicketStock = Me.chkTicketStock.Checked
                        .VouchersInToReport = Me.chkVouchersInToReport.Checked
                        .VoucherStock = Me.chkVoucherStock.Checked
                        .ThirdParty.FirstName = Me.ThirdPartyBasicData1.txtFirstName.Text
                        .ThirdParty.LastName = Me.ThirdPartyBasicData1.txtLastName.Text
                        .ThirdParty.Address = Me.ThirdPartyBasicData1.txtAddress.Text
                        .ThirdParty.CountryID = Me.ThirdPartyBasicData1.lstCountry.SelectedValue
                        .ThirdParty.CityIataCode = Me.ThirdPartyBasicData1.lstCity.SelectedValue
                        .ThirdParty.DocumentNumber = Me.ThirdPartyBasicData1.txtDocumentNumber.Text
                        .ThirdParty.DocumentTypeID = Me.ThirdPartyBasicData1.lstDocumentType.SelectedValue
                        .ThirdParty.Email = Me.ThirdPartyBasicData1.txtEmail.Text
                        .ThirdParty.FaxNumber = Me.ThirdPartyBasicData1.txtFax.Text
                        .ThirdParty.MobilePhoneNumber = Me.ThirdPartyBasicData1.txtMobile.Text
                        .ThirdParty.PhoneNumber = Me.ThirdPartyBasicData1.txtPhone.Text
                        .ThirdParty.POBox = Me.ThirdPartyBasicData1.txtPOBox.Text
                        .ThirdParty.CodeDANE = Me.ThirdPartyBasicData1.txtCodeDANE.Text
                        If Not (Me.ThirdPartyBasicData1.TextBoxDV.Text = "") Then
                            .ThirdParty.MstrDigitVerification1 = Integer.Parse(Me.ThirdPartyBasicData1.TextBoxDV.Text)
                        End If
                        .ThirdParty.TaxPayerTypeID = Me.ThirdPartyBasicData1.lstTaxPayerType.SelectedValue
                        .TravelAgencyBranches = mdsTravelAgencyBranches
                        If Integer.Parse(cboDocSoporte.SelectedValue) = 2 Then
                            .HandledSupportDoc = True
                        Else
                            .HandledSupportDoc = False
                        End If

                        If Integer.Parse(cboResidente.SelectedValue) = 2 Then
                            .HandledResidente = True
                        Else
                            .HandledResidente = False
                        End If

                        .sActividad = Me.ThirdPartyBasicData1.txtActividad.Text
                        .Actividad = Me.ThirdPartyBasicData1.txtActividad.Tag
                        .Naturaleza = Me.ThirdPartyBasicData1.lsNaturaleza.SelectedItem
                        .Suptype = Me.ThirdPartyBasicData1.ComboBoxTypeSupplier.SelectedValue
                        If (Not ComboBoxTypeConMan.SelectedValue Is Nothing OrElse Not ComboBoxTypeConMan.SelectedValue = 0) Then
                            .IdCM = TextBoxIDConMan.Text
                            .TypeCM = Integer.Parse(ComboBoxTypeConMan.SelectedValue.ToString)
                            .DateCM = DateTimeFechaMan.Value
                        Else
                            .IdCM = Nothing
                            .TypeCM = Nothing
                            .DateCM = Nothing
                        End If

                        .Save(gstrUsuario)
                    End With

                    Call gTlbActivateNavigation()

                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

                    Call gTlbSaveToolBarState(Me.Name)

                    Call mLoadListSuppliers()

                    Me.tabDetails.Enabled = False
                    Me.tabSupplier.SelectedTab = Me.tabList
                End If

            Catch ex As Exception
                Dim exe As New IntegraExceptions.clsException
                exe.SaveException(ex.Message.ToString, ex.StackTrace.ToString, System.Reflection.MethodInfo.GetCurrentMethod.Name, "", ex.Source.ToString)
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                objSupplier = Nothing
            End Try
        End Sub

        Private Sub Search()
            Dim objForm1 As New frmSupplierSearch

            objForm1.ShowDialog()

            If Not IsNothing(objForm1.dsCustomer) Then
                mintRowCount = objForm1.dsCustomer.Tables(0).Rows.Count - 1

                Me.grdListSuppliers.DataSource = objForm1.dsCustomer.Tables(0)
                Me.grdListSuppliers.TableStyles(0).MappingName = objForm1.dsCustomer.Tables(0).TableName
                Me.grdListSuppliers.TableStyles(0).GridColumnStyles(0).MappingName = "ID"
                Me.grdListSuppliers.TableStyles(0).GridColumnStyles(1).MappingName = "ThirdPartyID"
                Me.grdListSuppliers.TableStyles(0).GridColumnStyles(2).MappingName = "FirstName"
                Me.grdListSuppliers.TableStyles(0).GridColumnStyles(3).MappingName = "AmadeusIataCode"
                Me.grdListSuppliers.TableStyles(0).GridColumnStyles(4).MappingName = "Acronym"
                Me.grdListSuppliers.TableStyles(0).GridColumnStyles(5).MappingName = "DocumentNumber"

                objForm1 = Nothing
            Else
                MessageBox.Show("No se encontro ningun registro que cumpla con la condición solicitada", "BackOffice", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        End Sub

        Private Sub DeleteItem()
            Dim intSupplierID As Integer
            Dim intID As Integer
            Dim intError As Integer
            Dim strDocumentNumber As String
            Dim objSupplier As Suppliers.clsSuppliers

            If Me.grdListSuppliers.DataSource.Rows.Count > 0 Then
                intSupplierID = Me.grdListSuppliers.Item(Me.grdListSuppliers.CurrentCell.RowNumber, 0)
                intID = Me.grdListSuppliers.Item(Me.grdListSuppliers.CurrentCell.RowNumber, 1)
                strDocumentNumber = Me.grdListSuppliers.Item(Me.grdListSuppliers.CurrentCell.RowNumber, 5)

                objSupplier = New Suppliers.clsSuppliers

                With objSupplier
                    .UdlFileName = gstrBackOfficeUDLName
                    .ID = intSupplierID
                    .ThirdPartyID = intID
                    intError = .DeleteSupplier(gstrUsuario, strDocumentNumber)

                    If intError > 0 Then
                        MessageBox.Show("No se puede eliminar el proveedor", "BackOffice", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Else
                        Call mLoadListSuppliers()
                    End If
                End With

                objSupplier = Nothing
            Else
                MessageBox.Show("No hay ningun Proveedor para borrar", "BackOffice", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        End Sub

        Private Function mValidate() As Boolean
            mValidate = True

            If (Not IsNothing(Me.ThirdPartyBasicData1.lsNaturaleza.SelectedItem) AndAlso Not IsNothing(Me.ThirdPartyBasicData1.lstDocumentType.SelectedValue) AndAlso Me.ThirdPartyBasicData1.lsNaturaleza.SelectedItem.ToString().Equals("Jurídica") AndAlso Not ThirdPartyBasicData1.lstDocumentType.SelectedValue.ToString().Equals("4")) Then
                MessageBox.Show("Para persona con naturaleza jurídica solo se permite Nit como tipo de documento. ", "Persona Jurídica", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                mValidate = False
                Exit Function
            End If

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

            If Len(Me.ThirdPartyBasicData1.txtFirstName.Text) = 0 Then
                MessageBox.Show("Falta Digitar el Nombre del Proveedor", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                mValidate = False
                Exit Function
            End If

            'If Len(Me.ThirdPartyBasicData1.txtAddress.Text) = 0 Then
            '    MessageBox.Show("Falta Digitar la Dirección del Proveedor", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

            '    mValidate = False
            '    Exit Function
            'End If

            If Len(Me.ThirdPartyBasicData1.txtAddress.Text) < 8 Then
                MessageBox.Show("La dirección de contacto debe tener al menos 8 dígitos", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If

            If Len(Me.ThirdPartyBasicData1.txtDocumentNumber.Text) = 0 Then
                MessageBox.Show("Falta Digitar el Documento de Identificación", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                mValidate = False
                Exit Function
            End If

            If Len(Me.ThirdPartyBasicData1.txtPhone.Text) = 0 Then
                MessageBox.Show("Falta digitar el numero de teléfono", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If

            If Me.lstSupplierTravelAgencyBranches.Items.Count <= 0 Then
                MessageBox.Show("Falta seleccionar la(s) Sucursal(es) ", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If

            If Len(Me.txtAmadeusIataCode.Text) = 0 Then
                MessageBox.Show("Falta digitar el Codigo del Proveedor", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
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
            If (Not Me.ThirdPartyBasicData1.validateDocumentNumber()) Then
                mValidate = False
                Exit Function
            End If

            If ThirdPartyBasicData1.ComboBoxTypeSupplier.SelectedValue = Nothing Then

                MessageBox.Show("Falta seleccionar el tipo de proveedor", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If

            If ThirdPartyBasicData1.ComboBoxTypeSupplier.Text = "Seleccione..." Then
                MessageBox.Show("Falta seleccionar el tipo de proveedor", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If

            If Integer.Parse(cboDocSoporte.SelectedValue) = 1 Then
                MessageBox.Show("Debe seleccionar si maneja o no Documento Soporte", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If


            If (Not validateConManItems()) Then
                MessageBox.Show("Debe ingresar información completa de contrato de mandato", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If
            If Len(Me.ThirdPartyBasicData1.txtDocumentNumber.Text) > 0 And mintSupplierID = 0 Then
                Dim objListSupplier As Suppliers.clsSuppliers
                Dim objDataSet As DataSet

                objListSupplier = New Suppliers.clsSuppliers

                objListSupplier.UdlFileName = gstrBackOfficeUDLName
                objListSupplier.ThirdPartyID = 2 'Proveedores
                objListSupplier.ThirdParty.LastName = "%"
                objListSupplier.ThirdParty.FirstName = "%"
                objListSupplier.ThirdParty.DocumentNumber = Me.ThirdPartyBasicData1.txtDocumentNumber.Text
                objListSupplier.ThirdParty.TravelAgencyBranchID = gintTravelAgencyBranchID
                objDataSet = objListSupplier.List()

                If Not IsDBNull(objDataSet) Then
                    If objDataSet.Tables.Count > 0 Then
                        If objDataSet.Tables(0).Rows.Count > 0 Then
                            MessageBox.Show(" El Proveedor ya Existe", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                            mValidate = False
                            Exit Function
                        End If
                    End If
                End If
                objListSupplier = Nothing
            End If
            If Len(Me.txtAcronym.Text) > 0 Then
                Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
                Dim dssuppliers As DataSet

                odb.UDLFile = System.Environment.SystemDirectory & "/databasesconnections/" & gstrBackOfficeUDLName
                odb.SPName = "sp_ExistAcronym"
                odb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

                oParams = New Collection

                AddParameter("@strAcronym", Me.txtAcronym.Text, DbType.String)

                If odb.ExecuteSP(oParams) Then
                    dssuppliers = odb.Dataset
                    If dssuppliers.Tables.Count > 0 Then
                        If dssuppliers.Tables(0).Rows.Count > 0 Then
                            If dssuppliers.Tables(0).Rows(0).Item("ID") <> mintSupplierID Then
                                MessageBox.Show("La Sigla ya se encuentra asignada a un Proveedor", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                                mValidate = False
                                Exit Function
                            End If
                        End If
                    End If
                End If
            Else
                MessageBox.Show("Falta Digitar la Sigla del Proveedor", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If

            'If Len(Me.txtAmadeusIataCode.Text) > 0 Then
            'Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
            'Dim dssuppliers As DataSet

            'odb.UDLFile = System.Environment.SystemDirectory & "/databasesconnections/" & gstrBackOfficeUDLName
            'odb.SPName = "sp_ExistSing"
            'odb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

            'oParams = New Collection

            'AddParameter("@strAcronym", Me.txtAmadeusIataCode.Text, DbType.String)

            'If odb.ExecuteSP(oParams) Then
            'dssuppliers = odb.Dataset
            'If dssuppliers.Tables.Count > 0 Then
            'If dssuppliers.Tables(0).Rows.Count > 0 Then
            'If dssuppliers.Tables(0).Rows(0).Item("ID") <> mintSupplierID Then
            'MessageBox.Show("El código del proveedor ya se encuentra asignado a otro Proveedor", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            'mValidate = False
            'Exit Function
            'End If
            'End If
            'End If
            'End If
            'Else
            'MessageBox.Show("Falta Digitar el código del Proveedor", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            'mValidate = False
            'Exit Function
            ' End If

            'If Len(Me.txtAcronym.Text) > 0 Then

            '    Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
            '    Dim dssuppliers As DataSet

            '    odb.UDLFile = System.Environment.SystemDirectory & "/databasesconnections/" & gstrBackOfficeUDLName
            '    odb.SPName = "sp_ExistAcronym"
            '    odb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

            '    oParams = New Collection

            '    AddParameter("@strAcronym", Me.txtAcronym.Text, DbType.String)

            '    If odb.ExecuteSP(oParams) Then
            '        dssuppliers = odb.Dataset
            '        If dssuppliers.Tables.Count > 0 Then
            '            If dssuppliers.Tables(0).Rows.Count > 0 Then
            '                MessageBox.Show("La Sigla ya se encuentra asignada a un Proveedor", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

            '                mValidate = False
            '                Exit Function
            '            End If
            '        End If
            '    End If
            'Else
            '    MessageBox.Show("Falta Digitar la Sigla del Proveedor", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            '    mValidate = False
            '    Exit Function
            'End If
        End Function

        Private Function validateConManItems() As Boolean
            Dim val As Boolean = True
            If (Not String.IsNullOrEmpty(LTrim(RTrim(Trim(TextBoxIDConMan.Text))))) Then
                If (IsNothing(ComboBoxTypeConMan.SelectedValue) OrElse ComboBoxTypeConMan.SelectedValue = 0) Then
                    val = False
                End If
            End If
            If (Not IsNothing(ComboBoxTypeConMan.SelectedValue) AndAlso Not ComboBoxTypeConMan.SelectedValue = 0) Then
                If (String.IsNullOrEmpty(LTrim(RTrim(Trim(TextBoxIDConMan.Text))))) Then
                    val = False
                End If
            End If
            Return val
        End Function

        Private Sub tabSupplier_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles tabSupplier.SelectedIndexChanged
            If Me.tabSupplier.SelectedTab Is Me.tabDetails Then
                If Me.grdListSuppliers.DataSource.Rows.Count > 0 Then
                    Call EditItem()
                End If
            End If
        End Sub

        'Private Sub frmSuppliers_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        '    Call gTlbRestoreToolBarState(Me.Name)
        'End Sub

        'Private Sub frmSuppliers_Deactivate(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Deactivate
        '    Call gTlbActivateNavigation()
        '    Call gTlbActivatedEdition()
        'End Sub

        Private Sub cmdAddTravelAgencyBranch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAddTravelAgencyBranch.Click
            If Me.lstTravelAgencyBranches.Items.Count > 0 And Me.lstTravelAgencyBranches.SelectedItem <> Nothing Then
                Me.lstSupplierTravelAgencyBranches.Items.Add(Me.lstTravelAgencyBranches.SelectedItem)

                Me.lstTravelAgencyBranches.Items.RemoveAt(Me.lstTravelAgencyBranches.SelectedIndex)
            End If
        End Sub

        Private Sub cmdAllTravelAgencyBranches_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAllTravelAgencyBranches.Click
            Dim intIndex As Integer

            If Me.lstTravelAgencyBranches.Items.Count > 0 Then
                For intIndex = 0 To Me.lstTravelAgencyBranches.Items.Count - 1
                    Me.lstSupplierTravelAgencyBranches.Items.Add(Me.lstTravelAgencyBranches.Items.Item(intIndex))
                Next

                Me.lstTravelAgencyBranches.Items.Clear()
            End If
        End Sub

        Private Sub cmdDeleteTravelAgencyBranch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdDeleteTravelAgencyBranch.Click
            If Me.lstSupplierTravelAgencyBranches.Items.Count > 0 And Me.lstTravelAgencyBranches.SelectedItem <> Nothing Then
                Me.lstTravelAgencyBranches.Items.Add(Me.lstSupplierTravelAgencyBranches.SelectedItem)

                Me.lstSupplierTravelAgencyBranches.Items.RemoveAt(Me.lstSupplierTravelAgencyBranches.SelectedIndex)
            End If
        End Sub

        Private Sub cmdDeleteAllTravelAgencyBranches_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdDeleteAllTravelAgencyBranches.Click
            Dim intIndex As Integer

            If Me.lstSupplierTravelAgencyBranches.Items.Count > 0 Then
                For intIndex = 0 To Me.lstSupplierTravelAgencyBranches.Items.Count - 1
                    Me.lstTravelAgencyBranches.Items.Add(Me.lstSupplierTravelAgencyBranches.Items.Item(intIndex))
                Next

                Me.lstSupplierTravelAgencyBranches.Items.Clear()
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
                Dim exe As New IntegraExceptions.clsException
                exe.SaveException(ex.Message.ToString, ex.StackTrace.ToString, System.Reflection.MethodInfo.GetCurrentMethod.Name, "", ex.Source.ToString)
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

            dcDataColumn = New DataColumn("SupplierID", System.Type.GetType("System.Int32"))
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

        Private Sub ThirdPartyBasicData1_txtDocumentNumberLeave(ByVal sender As Object, ByVal e As System.EventArgs) Handles ThirdPartyBasicData1.txtDocumentNumberLeave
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
                    Me.ThirdPartyBasicData1.txtCodeDANE.Text = .CodeDANE
                    Me.ThirdPartyBasicData1.lstTaxPayerType.SelectedValue = .TaxPayerTypeID

                    'Else
                    '    mintThirdPartyID = 0
                    '    Me.ThirdPartyBasicData1.txtFirstName.Text = ""
                    '    Me.ThirdPartyBasicData1.txtLastName.Text = ""
                    '    Me.ThirdPartyBasicData1.txtAddress.Text = ""

                    '    RemoveHandler Me.ThirdPartyBasicData1.lstCountry.SelectedIndexChanged, AddressOf Me.ThirdPartyBasicData1.lstCountry_SelectedIndexChanged
                    '    Me.ThirdPartyBasicData1.lstCountry.SelectedIndex = 0
                    '    AddHandler Me.ThirdPartyBasicData1.lstCountry.SelectedIndexChanged, AddressOf Me.ThirdPartyBasicData1.lstCountry_SelectedIndexChanged

                    '    RemoveHandler Me.ThirdPartyBasicData1.lstCity.SelectedIndexChanged, AddressOf Me.ThirdPartyBasicData1.lstCity_SelectedIndexChanged
                    '    Me.ThirdPartyBasicData1.lstCity.DataSource = Nothing
                    '    AddHandler Me.ThirdPartyBasicData1.lstCity.SelectedIndexChanged, AddressOf Me.ThirdPartyBasicData1.lstCity_SelectedIndexChanged

                    '    Me.ThirdPartyBasicData1.txtEmail.Text = ""
                    '    Me.ThirdPartyBasicData1.txtFax.Text = ""
                    '    Me.ThirdPartyBasicData1.txtMobile.Text = ""
                    '    Me.ThirdPartyBasicData1.txtPhone.Text = ""
                    '    Me.ThirdPartyBasicData1.txtPOBox.Text = ""
                    '    Me.ThirdPartyBasicData1.txtCodeDANE.Text = ""
                    '    Me.ThirdPartyBasicData1.lstTaxPayerType.SelectedIndex = 0
                End If
            End With

            objThirdParty = Nothing
        End Sub

        Private Function AddParameter(ByVal Name As String, ByVal Value As Object, ByVal Type As DbType)
            Dim oParam As New SqlClient.SqlParameter(Name, Value)
            oParam.DbType = Type
            oParams.Add(oParam)
        End Function

        Private Sub grdListSuppliers_Navigate(ByVal sender As System.Object, ByVal ne As System.Windows.Forms.NavigateEventArgs) Handles grdListSuppliers.Navigate

        End Sub

        Private Sub tabDetails_Click(sender As Object, e As EventArgs) Handles tabDetails.Click

        End Sub

        Private Sub TextBoxIDConMan_Leave(sender As Object, e As EventArgs) Handles TextBoxIDConMan.Leave
            If (Not String.IsNullOrEmpty(LTrim(RTrim(Trim(TextBoxIDConMan.Text))))) Then
                DateTimeFechaMan.Enabled = True
            End If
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

            For intindex = 0 To Me.lstSupplierTravelAgencyBranches.Items.Count - 1
                objrow = ds.Tables("TravelAgencyBranches").NewRow
                objrow("CustomerID") = mintThirdPartyID
                objrow("TravelAgencyBranchID") = CType(Mid(Me.lstSupplierTravelAgencyBranches.Items.Item(intindex), 1, InStr(Me.lstSupplierTravelAgencyBranches.Items.Item(intindex), "   ", CompareMethod.Text)), Integer)
                ds.Tables("TravelAgencyBranches").Rows.Add(objrow)
            Next

            cmdSubCliente.Enabled = False

            Dim objSub As New SubCustomer
            objSub.Cliente = False
            objSub.Tercero = mintThirdPartyID
            objSub.Customer = mintSupplierID
            objSub.Nit = ThirdPartyBasicData1.txtDocumentNumber.Text
            objSub.dsTravelAgencyBranches = ds
            objSub.StartPosition = FormStartPosition.CenterParent
            objSub.ShowDialog()
            objSub = Nothing
            ToolBarClick(8)

        End Sub

     
    End Class
End Namespace



