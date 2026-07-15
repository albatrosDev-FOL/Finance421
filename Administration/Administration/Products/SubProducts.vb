Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Administration
    Public Class frmSubProducts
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

        'NOTE: The following procedure is required by the Windows Form Designer
        'It can be modified using the Windows Form Designer.  
        'Do not modify it using the code editor.
        Friend WithEvents grbBasics As System.Windows.Forms.GroupBox
        Friend WithEvents lblProductType As IntegraMenuUserC.uscLabel
        Friend WithEvents txtDescription As System.Windows.Forms.TextBox
        Friend WithEvents lblDescription As IntegraMenuUserC.uscLabel
        Friend WithEvents tabList As System.Windows.Forms.TabPage
        Friend WithEvents tabDetail As System.Windows.Forms.TabPage
        Friend WithEvents lstProductType As System.Windows.Forms.ComboBox
        Friend WithEvents chkOwern As System.Windows.Forms.CheckBox
        Friend WithEvents lblComissionPercentage As IntegraMenuUserC.uscLabel
        Friend WithEvents txtComissionPercentage As System.Windows.Forms.TextBox
        Friend WithEvents lblPrice As IntegraMenuUserC.uscLabel
        Friend WithEvents txtPrice As System.Windows.Forms.TextBox
        Friend WithEvents lblTypeOfIva As IntegraMenuUserC.uscLabel
        Friend WithEvents cboListTypeOfIva As System.Windows.Forms.ComboBox
        Friend WithEvents txtNetComission As System.Windows.Forms.TextBox
        Friend WithEvents lblProductID As IntegraMenuUserC.uscLabel
        Friend WithEvents cboListProductID As System.Windows.Forms.ComboBox
        Friend WithEvents tabSubProducts As System.Windows.Forms.TabControl
        Friend WithEvents grdListSubProducts As System.Windows.Forms.DataGrid
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumnCod As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents cboListConcepts As System.Windows.Forms.ComboBox
        Friend WithEvents Label1 As IntegraMenuUserC.uscLabel
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents grdListTaxes As System.Windows.Forms.DataGrid
        Friend WithEvents DataGridTableStyle2 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn4 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn5 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn6 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTableStyle3 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn7 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn8 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn9 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents grdListTaxesSubProducts As System.Windows.Forms.DataGrid
        Friend WithEvents cmdAdd As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents TxtCod As TextBox
        Friend WithEvents Cod As IntegraMenuUserC.uscLabel
        Friend WithEvents chkDiscount As CheckBox
        Friend WithEvents UscLabel1 As IntegraMenuUserC.uscLabel
        Friend WithEvents IdDiscount As ComboBox
        Friend WithEvents UscLabel2 As IntegraMenuUserC.uscLabel
        Friend WithEvents IdUnitMeasure As ComboBox
        Friend WithEvents pnlImp2 As Panel
        Friend WithEvents pnlBotonesPasar As Panel
        Friend WithEvents pnlImp As Panel
        Friend WithEvents cmdDelete As IntegraMenuUserC.uscIntegraBoton
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmSubProducts))
        Me.tabSubProducts = New System.Windows.Forms.TabControl()
        Me.tabList = New System.Windows.Forms.TabPage()
        Me.grdListSubProducts = New System.Windows.Forms.DataGrid()
        Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
        Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumnCod = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.tabDetail = New System.Windows.Forms.TabPage()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.pnlImp2 = New System.Windows.Forms.Panel()
        Me.grdListTaxesSubProducts = New System.Windows.Forms.DataGrid()
        Me.DataGridTableStyle3 = New System.Windows.Forms.DataGridTableStyle()
        Me.DataGridTextBoxColumn7 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn8 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn9 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.pnlBotonesPasar = New System.Windows.Forms.Panel()
        Me.cmdAdd = New IntegraMenuUserC.uscIntegraBoton()
        Me.cmdDelete = New IntegraMenuUserC.uscIntegraBoton()
        Me.pnlImp = New System.Windows.Forms.Panel()
        Me.grdListTaxes = New System.Windows.Forms.DataGrid()
        Me.DataGridTableStyle2 = New System.Windows.Forms.DataGridTableStyle()
        Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn5 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn6 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.grbBasics = New System.Windows.Forms.GroupBox()
        Me.UscLabel2 = New IntegraMenuUserC.uscLabel()
        Me.IdUnitMeasure = New System.Windows.Forms.ComboBox()
        Me.UscLabel1 = New IntegraMenuUserC.uscLabel()
        Me.IdDiscount = New System.Windows.Forms.ComboBox()
        Me.chkDiscount = New System.Windows.Forms.CheckBox()
        Me.TxtCod = New System.Windows.Forms.TextBox()
        Me.Cod = New IntegraMenuUserC.uscLabel()
        Me.cboListConcepts = New System.Windows.Forms.ComboBox()
        Me.Label1 = New IntegraMenuUserC.uscLabel()
        Me.cboListProductID = New System.Windows.Forms.ComboBox()
        Me.lblProductID = New IntegraMenuUserC.uscLabel()
        Me.txtNetComission = New System.Windows.Forms.TextBox()
        Me.cboListTypeOfIva = New System.Windows.Forms.ComboBox()
        Me.lblTypeOfIva = New IntegraMenuUserC.uscLabel()
        Me.txtPrice = New System.Windows.Forms.TextBox()
        Me.lblPrice = New IntegraMenuUserC.uscLabel()
        Me.txtComissionPercentage = New System.Windows.Forms.TextBox()
        Me.lblComissionPercentage = New IntegraMenuUserC.uscLabel()
        Me.chkOwern = New System.Windows.Forms.CheckBox()
        Me.lblProductType = New IntegraMenuUserC.uscLabel()
        Me.lstProductType = New System.Windows.Forms.ComboBox()
        Me.txtDescription = New System.Windows.Forms.TextBox()
        Me.lblDescription = New IntegraMenuUserC.uscLabel()
        Me.tabSubProducts.SuspendLayout
        Me.tabList.SuspendLayout
        CType(Me.grdListSubProducts,System.ComponentModel.ISupportInitialize).BeginInit
        Me.tabDetail.SuspendLayout
        Me.GroupBox1.SuspendLayout
        Me.pnlImp2.SuspendLayout
        CType(Me.grdListTaxesSubProducts,System.ComponentModel.ISupportInitialize).BeginInit
        Me.pnlBotonesPasar.SuspendLayout
        Me.pnlImp.SuspendLayout
        CType(Me.grdListTaxes,System.ComponentModel.ISupportInitialize).BeginInit
        Me.grbBasics.SuspendLayout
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
        'tabSubProducts
        '
        Me.tabSubProducts.Controls.Add(Me.tabList)
        Me.tabSubProducts.Controls.Add(Me.tabDetail)
        Me.tabSubProducts.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tabSubProducts.Location = New System.Drawing.Point(0, 59)
        Me.tabSubProducts.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.tabSubProducts.Multiline = true
        Me.tabSubProducts.Name = "tabSubProducts"
        Me.tabSubProducts.SelectedIndex = 0
        Me.tabSubProducts.Size = New System.Drawing.Size(1331, 1287)
        Me.tabSubProducts.TabIndex = 0
        '
        'tabList
        '
        Me.tabList.Controls.Add(Me.grdListSubProducts)
        Me.tabList.Location = New System.Drawing.Point(8, 40)
        Me.tabList.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.tabList.Name = "tabList"
        Me.tabList.Size = New System.Drawing.Size(1315, 1239)
        Me.tabList.TabIndex = 0
        Me.tabList.Text = "Lista"
        '
        'grdListSubProducts
        '
        Me.grdListSubProducts.DataMember = ""
        Me.grdListSubProducts.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grdListSubProducts.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.grdListSubProducts.Location = New System.Drawing.Point(0, 0)
        Me.grdListSubProducts.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.grdListSubProducts.Name = "grdListSubProducts"
        Me.grdListSubProducts.ReadOnly = true
        Me.grdListSubProducts.Size = New System.Drawing.Size(1315, 1239)
        Me.grdListSubProducts.TabIndex = 0
        Me.grdListSubProducts.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
        '
        'DataGridTableStyle1
        '
        Me.DataGridTableStyle1.DataGrid = Me.grdListSubProducts
        Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3, Me.DataGridTextBoxColumnCod})
        Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.DataGridTableStyle1.ReadOnly = true
        '
        'DataGridTextBoxColumn1
        '
        Me.DataGridTextBoxColumn1.Format = ""
        Me.DataGridTextBoxColumn1.FormatInfo = Nothing
        Me.DataGridTextBoxColumn1.Width = 0
        '
        'DataGridTextBoxColumn2
        '
        Me.DataGridTextBoxColumn2.Format = ""
        Me.DataGridTextBoxColumn2.FormatInfo = Nothing
        Me.DataGridTextBoxColumn2.HeaderText = "Descripción"
        Me.DataGridTextBoxColumn2.Width = 200
        '
        'DataGridTextBoxColumn3
        '
        Me.DataGridTextBoxColumn3.Format = ""
        Me.DataGridTextBoxColumn3.FormatInfo = Nothing
        Me.DataGridTextBoxColumn3.HeaderText = "Producto"
        Me.DataGridTextBoxColumn3.Width = 200
        '
        'DataGridTextBoxColumnCod
        '
        Me.DataGridTextBoxColumnCod.Format = ""
        Me.DataGridTextBoxColumnCod.FormatInfo = Nothing
        Me.DataGridTextBoxColumnCod.HeaderText = "Código"
        Me.DataGridTextBoxColumnCod.Width = 200
        '
        'tabDetail
        '
        Me.tabDetail.Controls.Add(Me.GroupBox1)
        Me.tabDetail.Controls.Add(Me.grbBasics)
        Me.tabDetail.Location = New System.Drawing.Point(8, 40)
        Me.tabDetail.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.tabDetail.Name = "tabDetail"
        Me.tabDetail.Size = New System.Drawing.Size(1315, 1239)
        Me.tabDetail.TabIndex = 1
        Me.tabDetail.Text = "Detalles"
        '
        'GroupBox1
        '
        Me.GroupBox1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom)  _
            Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.GroupBox1.Controls.Add(Me.pnlImp2)
        Me.GroupBox1.Controls.Add(Me.pnlBotonesPasar)
        Me.GroupBox1.Controls.Add(Me.pnlImp)
        Me.GroupBox1.Location = New System.Drawing.Point(8, 586)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.GroupBox1.Size = New System.Drawing.Size(1298, 643)
        Me.GroupBox1.TabIndex = 3
        Me.GroupBox1.TabStop = false
        Me.GroupBox1.Text = "Impuestos"
        '
        'pnlImp2
        '
        Me.pnlImp2.Controls.Add(Me.grdListTaxesSubProducts)
        Me.pnlImp2.Dock = System.Windows.Forms.DockStyle.Left
        Me.pnlImp2.Location = New System.Drawing.Point(701, 31)
        Me.pnlImp2.Name = "pnlImp2"
        Me.pnlImp2.Size = New System.Drawing.Size(585, 606)
        Me.pnlImp2.TabIndex = 16
        '
        'grdListTaxesSubProducts
        '
        Me.grdListTaxesSubProducts.DataMember = ""
        Me.grdListTaxesSubProducts.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grdListTaxesSubProducts.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.grdListTaxesSubProducts.Location = New System.Drawing.Point(0, 0)
        Me.grdListTaxesSubProducts.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.grdListTaxesSubProducts.Name = "grdListTaxesSubProducts"
        Me.grdListTaxesSubProducts.Size = New System.Drawing.Size(585, 606)
        Me.grdListTaxesSubProducts.TabIndex = 11
        Me.grdListTaxesSubProducts.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle3})
        '
        'DataGridTableStyle3
        '
        Me.DataGridTableStyle3.DataGrid = Me.grdListTaxesSubProducts
        Me.DataGridTableStyle3.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn7, Me.DataGridTextBoxColumn8, Me.DataGridTextBoxColumn9})
        Me.DataGridTableStyle3.HeaderForeColor = System.Drawing.SystemColors.ControlText
        '
        'DataGridTextBoxColumn7
        '
        Me.DataGridTextBoxColumn7.Format = ""
        Me.DataGridTextBoxColumn7.FormatInfo = Nothing
        Me.DataGridTextBoxColumn7.Width = 0
        '
        'DataGridTextBoxColumn8
        '
        Me.DataGridTextBoxColumn8.Format = ""
        Me.DataGridTextBoxColumn8.FormatInfo = Nothing
        Me.DataGridTextBoxColumn8.HeaderText = "Nombre"
        Me.DataGridTextBoxColumn8.Width = 300
        '
        'DataGridTextBoxColumn9
        '
        Me.DataGridTextBoxColumn9.Format = ""
        Me.DataGridTextBoxColumn9.FormatInfo = Nothing
        Me.DataGridTextBoxColumn9.HeaderText = "Código"
        Me.DataGridTextBoxColumn9.Width = 75
        '
        'pnlBotonesPasar
        '
        Me.pnlBotonesPasar.Controls.Add(Me.cmdAdd)
        Me.pnlBotonesPasar.Controls.Add(Me.cmdDelete)
        Me.pnlBotonesPasar.Dock = System.Windows.Forms.DockStyle.Left
        Me.pnlBotonesPasar.Location = New System.Drawing.Point(617, 31)
        Me.pnlBotonesPasar.Name = "pnlBotonesPasar"
        Me.pnlBotonesPasar.Size = New System.Drawing.Size(84, 606)
        Me.pnlBotonesPasar.TabIndex = 15
        '
        'cmdAdd
        '
        Me.cmdAdd.Location = New System.Drawing.Point(13, 203)
        Me.cmdAdd.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.cmdAdd.Name = "cmdAdd"
        Me.cmdAdd.Size = New System.Drawing.Size(60, 41)
        Me.cmdAdd.TabIndex = 12
        Me.cmdAdd.Text = ">"
        '
        'cmdDelete
        '
        Me.cmdDelete.Location = New System.Drawing.Point(13, 257)
        Me.cmdDelete.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.cmdDelete.Name = "cmdDelete"
        Me.cmdDelete.Size = New System.Drawing.Size(60, 41)
        Me.cmdDelete.TabIndex = 13
        Me.cmdDelete.Text = "<"
        '
        'pnlImp
        '
        Me.pnlImp.Controls.Add(Me.grdListTaxes)
        Me.pnlImp.Dock = System.Windows.Forms.DockStyle.Left
        Me.pnlImp.Location = New System.Drawing.Point(6, 31)
        Me.pnlImp.Name = "pnlImp"
        Me.pnlImp.Size = New System.Drawing.Size(611, 606)
        Me.pnlImp.TabIndex = 14
        '
        'grdListTaxes
        '
        Me.grdListTaxes.DataMember = ""
        Me.grdListTaxes.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grdListTaxes.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.grdListTaxes.Location = New System.Drawing.Point(0, 0)
        Me.grdListTaxes.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.grdListTaxes.Name = "grdListTaxes"
        Me.grdListTaxes.Size = New System.Drawing.Size(611, 606)
        Me.grdListTaxes.TabIndex = 10
        Me.grdListTaxes.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle2})
        '
        'DataGridTableStyle2
        '
        Me.DataGridTableStyle2.DataGrid = Me.grdListTaxes
        Me.DataGridTableStyle2.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn4, Me.DataGridTextBoxColumn5, Me.DataGridTextBoxColumn6})
        Me.DataGridTableStyle2.HeaderForeColor = System.Drawing.SystemColors.ControlText
        '
        'DataGridTextBoxColumn4
        '
        Me.DataGridTextBoxColumn4.Format = ""
        Me.DataGridTextBoxColumn4.FormatInfo = Nothing
        Me.DataGridTextBoxColumn4.Width = 0
        '
        'DataGridTextBoxColumn5
        '
        Me.DataGridTextBoxColumn5.Format = ""
        Me.DataGridTextBoxColumn5.FormatInfo = Nothing
        Me.DataGridTextBoxColumn5.HeaderText = "Nombre"
        Me.DataGridTextBoxColumn5.Width = 300
        '
        'DataGridTextBoxColumn6
        '
        Me.DataGridTextBoxColumn6.Format = ""
        Me.DataGridTextBoxColumn6.FormatInfo = Nothing
        Me.DataGridTextBoxColumn6.HeaderText = "Código"
        Me.DataGridTextBoxColumn6.Width = 75
        '
        'grbBasics
        '
        Me.grbBasics.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.grbBasics.Controls.Add(Me.UscLabel2)
        Me.grbBasics.Controls.Add(Me.IdUnitMeasure)
        Me.grbBasics.Controls.Add(Me.UscLabel1)
        Me.grbBasics.Controls.Add(Me.IdDiscount)
        Me.grbBasics.Controls.Add(Me.chkDiscount)
        Me.grbBasics.Controls.Add(Me.TxtCod)
        Me.grbBasics.Controls.Add(Me.Cod)
        Me.grbBasics.Controls.Add(Me.cboListConcepts)
        Me.grbBasics.Controls.Add(Me.Label1)
        Me.grbBasics.Controls.Add(Me.cboListProductID)
        Me.grbBasics.Controls.Add(Me.lblProductID)
        Me.grbBasics.Controls.Add(Me.txtNetComission)
        Me.grbBasics.Controls.Add(Me.cboListTypeOfIva)
        Me.grbBasics.Controls.Add(Me.lblTypeOfIva)
        Me.grbBasics.Controls.Add(Me.txtPrice)
        Me.grbBasics.Controls.Add(Me.lblPrice)
        Me.grbBasics.Controls.Add(Me.txtComissionPercentage)
        Me.grbBasics.Controls.Add(Me.lblComissionPercentage)
        Me.grbBasics.Controls.Add(Me.chkOwern)
        Me.grbBasics.Controls.Add(Me.lblProductType)
        Me.grbBasics.Controls.Add(Me.lstProductType)
        Me.grbBasics.Controls.Add(Me.txtDescription)
        Me.grbBasics.Controls.Add(Me.lblDescription)
        Me.grbBasics.Location = New System.Drawing.Point(8, 6)
        Me.grbBasics.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.grbBasics.Name = "grbBasics"
        Me.grbBasics.Padding = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.grbBasics.Size = New System.Drawing.Size(1298, 567)
        Me.grbBasics.TabIndex = 0
        Me.grbBasics.TabStop = false
        Me.grbBasics.Text = "Básicos"
        '
        'UscLabel2
        '
        Me.UscLabel2.AutoSize = true
        Me.UscLabel2.Location = New System.Drawing.Point(52, 254)
        Me.UscLabel2.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.UscLabel2.Name = "UscLabel2"
        Me.UscLabel2.Size = New System.Drawing.Size(217, 26)
        Me.UscLabel2.TabIndex = 93
        Me.UscLabel2.Text = "Unidades de Medida:"
        Me.UscLabel2.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'IdUnitMeasure
        '
        Me.IdUnitMeasure.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.IdUnitMeasure.Location = New System.Drawing.Point(323, 242)
        Me.IdUnitMeasure.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.IdUnitMeasure.Name = "IdUnitMeasure"
        Me.IdUnitMeasure.Size = New System.Drawing.Size(498, 34)
        Me.IdUnitMeasure.TabIndex = 92
        '
        'UscLabel1
        '
        Me.UscLabel1.AutoSize = true
        Me.UscLabel1.Location = New System.Drawing.Point(52, 203)
        Me.UscLabel1.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.UscLabel1.Name = "UscLabel1"
        Me.UscLabel1.Size = New System.Drawing.Size(199, 26)
        Me.UscLabel1.TabIndex = 91
        Me.UscLabel1.Text = "Tipo de Descuento:"
        Me.UscLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'IdDiscount
        '
        Me.IdDiscount.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.IdDiscount.Enabled = false
        Me.IdDiscount.Location = New System.Drawing.Point(323, 191)
        Me.IdDiscount.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.IdDiscount.Name = "IdDiscount"
        Me.IdDiscount.Size = New System.Drawing.Size(498, 34)
        Me.IdDiscount.TabIndex = 90
        '
        'chkDiscount
        '
        Me.chkDiscount.Location = New System.Drawing.Point(1131, 141)
        Me.chkDiscount.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.chkDiscount.Name = "chkDiscount"
        Me.chkDiscount.Size = New System.Drawing.Size(167, 44)
        Me.chkDiscount.TabIndex = 89
        Me.chkDiscount.Text = "Descuento"
        '
        'TxtCod
        '
        Me.TxtCod.Location = New System.Drawing.Point(323, 92)
        Me.TxtCod.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.TxtCod.MaxLength = 10
        Me.TxtCod.Name = "TxtCod"
        Me.TxtCod.Size = New System.Drawing.Size(186, 32)
        Me.TxtCod.TabIndex = 1
        '
        'Cod
        '
        Me.Cod.AutoSize = true
        Me.Cod.Location = New System.Drawing.Point(52, 96)
        Me.Cod.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.Cod.Name = "Cod"
        Me.Cod.Size = New System.Drawing.Size(87, 26)
        Me.Cod.TabIndex = 88
        Me.Cod.Text = "Código:"
        Me.Cod.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'cboListConcepts
        '
        Me.cboListConcepts.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboListConcepts.Location = New System.Drawing.Point(323, 509)
        Me.cboListConcepts.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.cboListConcepts.Name = "cboListConcepts"
        Me.cboListConcepts.Size = New System.Drawing.Size(498, 34)
        Me.cboListConcepts.TabIndex = 8
        '
        'Label1
        '
        Me.Label1.AutoSize = true
        Me.Label1.Location = New System.Drawing.Point(52, 515)
        Me.Label1.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(111, 26)
        Me.Label1.TabIndex = 87
        Me.Label1.Text = "Concepto:"
        '
        'cboListProductID
        '
        Me.cboListProductID.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboListProductID.Location = New System.Drawing.Point(323, 454)
        Me.cboListProductID.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.cboListProductID.Name = "cboListProductID"
        Me.cboListProductID.Size = New System.Drawing.Size(498, 34)
        Me.cboListProductID.TabIndex = 7
        '
        'lblProductID
        '
        Me.lblProductID.AutoSize = true
        Me.lblProductID.Location = New System.Drawing.Point(52, 460)
        Me.lblProductID.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.lblProductID.Name = "lblProductID"
        Me.lblProductID.Size = New System.Drawing.Size(105, 26)
        Me.lblProductID.TabIndex = 85
        Me.lblProductID.Text = "Producto:"
        '
        'txtNetComission
        '
        Me.txtNetComission.Location = New System.Drawing.Point(323, 454)
        Me.txtNetComission.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.txtNetComission.Name = "txtNetComission"
        Me.txtNetComission.Size = New System.Drawing.Size(498, 32)
        Me.txtNetComission.TabIndex = 7
        Me.txtNetComission.Text = "0"
        Me.txtNetComission.Visible = false
        '
        'cboListTypeOfIva
        '
        Me.cboListTypeOfIva.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboListTypeOfIva.Location = New System.Drawing.Point(323, 395)
        Me.cboListTypeOfIva.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.cboListTypeOfIva.Name = "cboListTypeOfIva"
        Me.cboListTypeOfIva.Size = New System.Drawing.Size(498, 34)
        Me.cboListTypeOfIva.TabIndex = 6
        '
        'lblTypeOfIva
        '
        Me.lblTypeOfIva.AutoSize = true
        Me.lblTypeOfIva.Location = New System.Drawing.Point(52, 401)
        Me.lblTypeOfIva.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.lblTypeOfIva.Name = "lblTypeOfIva"
        Me.lblTypeOfIva.Size = New System.Drawing.Size(124, 26)
        Me.lblTypeOfIva.TabIndex = 81
        Me.lblTypeOfIva.Text = "Tipo de Iva:"
        '
        'txtPrice
        '
        Me.txtPrice.Location = New System.Drawing.Point(323, 347)
        Me.txtPrice.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.txtPrice.Name = "txtPrice"
        Me.txtPrice.Size = New System.Drawing.Size(498, 32)
        Me.txtPrice.TabIndex = 5
        Me.txtPrice.Text = "0"
        '
        'lblPrice
        '
        Me.lblPrice.AutoSize = true
        Me.lblPrice.Location = New System.Drawing.Point(52, 353)
        Me.lblPrice.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.lblPrice.Name = "lblPrice"
        Me.lblPrice.Size = New System.Drawing.Size(75, 26)
        Me.lblPrice.TabIndex = 79
        Me.lblPrice.Text = "Costo:"
        '
        'txtComissionPercentage
        '
        Me.txtComissionPercentage.Location = New System.Drawing.Point(323, 295)
        Me.txtComissionPercentage.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.txtComissionPercentage.Name = "txtComissionPercentage"
        Me.txtComissionPercentage.Size = New System.Drawing.Size(186, 32)
        Me.txtComissionPercentage.TabIndex = 4
        Me.txtComissionPercentage.Text = "0"
        '
        'lblComissionPercentage
        '
        Me.lblComissionPercentage.AutoSize = true
        Me.lblComissionPercentage.Location = New System.Drawing.Point(52, 301)
        Me.lblComissionPercentage.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.lblComissionPercentage.Name = "lblComissionPercentage"
        Me.lblComissionPercentage.Size = New System.Drawing.Size(250, 26)
        Me.lblComissionPercentage.TabIndex = 77
        Me.lblComissionPercentage.Text = "Porcentaje de Comisión:"
        '
        'chkOwern
        '
        Me.chkOwern.Location = New System.Drawing.Point(837, 141)
        Me.chkOwern.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.chkOwern.Name = "chkOwern"
        Me.chkOwern.Size = New System.Drawing.Size(218, 44)
        Me.chkOwern.TabIndex = 3
        Me.chkOwern.Text = "Producto Propio"
        '
        'lblProductType
        '
        Me.lblProductType.AutoSize = true
        Me.lblProductType.Location = New System.Drawing.Point(52, 153)
        Me.lblProductType.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.lblProductType.Name = "lblProductType"
        Me.lblProductType.Size = New System.Drawing.Size(221, 26)
        Me.lblProductType.TabIndex = 75
        Me.lblProductType.Text = "Tipo de SubProducto:"
        Me.lblProductType.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lstProductType
        '
        Me.lstProductType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.lstProductType.Location = New System.Drawing.Point(323, 141)
        Me.lstProductType.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.lstProductType.Name = "lstProductType"
        Me.lstProductType.Size = New System.Drawing.Size(498, 34)
        Me.lstProductType.TabIndex = 2
        '
        'txtDescription
        '
        Me.txtDescription.Location = New System.Drawing.Point(323, 41)
        Me.txtDescription.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.txtDescription.Name = "txtDescription"
        Me.txtDescription.Size = New System.Drawing.Size(498, 32)
        Me.txtDescription.TabIndex = 0
        '
        'lblDescription
        '
        Me.lblDescription.AutoSize = true
        Me.lblDescription.Location = New System.Drawing.Point(52, 47)
        Me.lblDescription.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.lblDescription.Name = "lblDescription"
        Me.lblDescription.Size = New System.Drawing.Size(132, 26)
        Me.lblDescription.TabIndex = 66
        Me.lblDescription.Text = "Descripción:"
        Me.lblDescription.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'frmSubProducts
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(13!, 26!)
        Me.Controls.Add(Me.tabSubProducts)
        Me.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.Name = "frmSubProducts"
        Me.Size = New System.Drawing.Size(1331, 1346)
        Me.Controls.SetChildIndex(Me.tabSubProducts, 0)
        Me.tabSubProducts.ResumeLayout(false)
        Me.tabList.ResumeLayout(false)
        CType(Me.grdListSubProducts,System.ComponentModel.ISupportInitialize).EndInit
        Me.tabDetail.ResumeLayout(false)
        Me.GroupBox1.ResumeLayout(false)
        Me.pnlImp2.ResumeLayout(false)
        CType(Me.grdListTaxesSubProducts,System.ComponentModel.ISupportInitialize).EndInit
        Me.pnlBotonesPasar.ResumeLayout(false)
        Me.pnlImp.ResumeLayout(false)
        CType(Me.grdListTaxes,System.ComponentModel.ISupportInitialize).EndInit
        Me.grbBasics.ResumeLayout(false)
        Me.grbBasics.PerformLayout
        Me.ResumeLayout(false)

End Sub

#End Region

#Region "Variables"
        Private mintRowCount As Integer
        Private mintSubProductID As Integer
        Private mdsSubProductsTaxes As DataSet
        Private mdsTaxes As DataSet
        Private ds_discounts As New DataSet()
#End Region

        Private Sub frmSubProducts_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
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
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)


            Call gTlbSaveToolBarState(Me.Name)

            Me.tabDetail.Enabled = False

            Call ListGrilla()
        End Sub

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                    Call gFirstitem(Me.grdListSubProducts)
                    Call EditItem()
                Case 1 'Anterior
                    Call gPrevItem(Me.grdListSubProducts)
                    Call EditItem()
                Case 2 'Siguiente
                    Call gNextItem(Me.grdListSubProducts, mintRowCount)
                    Call EditItem()
                Case 3 'Ultimo
                    Call gLastItem(Me.grdListSubProducts, mintRowCount)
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

                    Me.tabDetail.Enabled = True
                    Me.tabSubProducts.SelectedTab = Me.tabDetail
                Case 7 'Grabar
                    Call SaveItem()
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
                    Me.tabSubProducts.SelectedTab = Me.tabList
                Case 9 'Borrar
                    Call DeleteItem()
                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub

        Private Sub ListGrilla()
            Dim objSubProducts As Products.clsSubProducts
            Dim dsSubProducts As DataSet

            Try
                objSubProducts = New Products.clsSubProducts

                With objSubProducts
                    .UdlFileName = gstrBackOfficeUDLName
                    .ProductTypeID = 0
                    .ProductID = 0

                    dsSubProducts = .List
                End With

                mintRowCount = dsSubProducts.Tables(0).Rows.Count - 1

                Me.grdListSubProducts.DataSource = dsSubProducts.Tables(0)
                Me.grdListSubProducts.TableStyles(0).MappingName = dsSubProducts.Tables(0).TableName
                Me.grdListSubProducts.TableStyles(0).GridColumnStyles(0).MappingName = "ID"
                Me.grdListSubProducts.TableStyles(0).GridColumnStyles(1).MappingName = "Description"
                Me.grdListSubProducts.TableStyles(0).GridColumnStyles(2).MappingName = "ProductName"
                Me.grdListSubProducts.TableStyles(0).GridColumnStyles(3).MappingName = "Code"
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                objSubProducts = Nothing
                dsSubProducts = Nothing
            End Try
        End Sub

        Private Sub LoadBasicTables()
            Call gLoadComboBoxWithBasicTables("SubProductTypes", Me.lstProductType)
            Call gLoadComboBoxWithBasicTables("IVA", Me.cboListTypeOfIva)

            Dim objListProducts As Products.clsProducts
            Dim dsListProducts As DataSet

            Try
                objListProducts = New Products.clsProducts
                With objListProducts
                    .UdlFileName = gstrBackOfficeUDLName
                    .Description = "%"
                    .TravelAgencyBranchID = gintTravelAgencyBranchID
                    dsListProducts = .List
                End With

                Me.cboListProductID.DataSource = Nothing
                Me.cboListProductID.Items.Clear()

                Me.cboListProductID.DataSource = dsListProducts.Tables(0)
                Me.cboListProductID.DisplayMember = "Description"
                Me.cboListProductID.ValueMember = "ID"

            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

            Finally
                objListProducts = Nothing
                dsListProducts = Nothing
            End Try
        End Sub

        Private Sub NewItem()
            Me.tabSubProducts.SelectedTab = Me.tabDetail
            Me.tabDetail.Enabled = True

            Me.grdListTaxesSubProducts.DataSource = Nothing

            Call LoadBasicTables()
            Call mListConcepts()
            Call mLoadListTaxes()
            Call mCreateDataSet()
            Call LoadUnitMeasure()

            mintSubProductID = 0
            Me.txtDescription.Text = ""
            Me.txtNetComission.Text = "0.00"
            Me.txtPrice.Text = "0.00"
            Me.txtComissionPercentage.Text = "0.0000"
            Me.cboListProductID.SelectedIndex = 0
            Me.cboListTypeOfIva.SelectedIndex = 0
            Me.lstProductType.SelectedIndex = 0
            Me.txtDescription.Enabled = True

            Call gTlbDeActivateNavigation()

            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)

            Call gTlbSaveToolBarState(Me.Name)
        End Sub

        Private Sub LoadUnitMeasure()
            Dim drRow As DataRow
            Dim dt As DataTable
            dt = LoadUnit().Tables(0)
            drRow = dt.NewRow
            drRow("id") = 0
            drRow("nombre") = "Seleccione..."
            dt.Rows.Add(drRow)
            IdUnitMeasure.DataSource = dt
            IdUnitMeasure.DisplayMember = "nombre"
            IdUnitMeasure.ValueMember = "id"
            IdUnitMeasure.SelectedValue = 0
        End Sub

        Private Function LoadUnit() As DataSet
            Dim subproduct As New Products.clsSubProducts()
            Dim ds_unit As New DataSet()
            Try


                subproduct.UdlFileName = gstrBackOfficeUDLName
                ds_unit = subproduct.LoadUnitMeasure()



            Catch ex As Exception
                Throw New Exception(ex.Message)

            End Try

            Return ds_unit
        End Function

        Private Sub EditItem()
            Dim objSubProduct As Products.clsSubProducts

            Call LoadBasicTables()
            Call mListConcepts()
            Call mLoadListTaxes()
            Call mCreateDataSet()
            Call LoadUnitMeasure()




            Try
                objSubProduct = New Products.clsSubProducts
                mintSubProductID = Me.grdListSubProducts.Item(Me.grdListSubProducts.CurrentCell.RowNumber, 0)

                With objSubProduct
                    .UdlFileName = gstrBackOfficeUDLName
                    .ID = mintSubProductID
                    .Load()

                    Me.txtDescription.Text = .Description
                    Me.TxtCod.Text = .Code
                    If mintSubProductID = 38 Or mintSubProductID = 50 Then  'Bloque la edición de la descripción del
                        Me.txtDescription.Enabled = False                   'Subproducto Factura Proveedor y COMISION FACTURA PROVEEDOR  
                    Else
                        Me.txtDescription.Enabled = True
                    End If

                    If .ComissionPercentage = 0 Then
                        Me.txtComissionPercentage.Text = "0.0000"
                    Else
                        Me.txtComissionPercentage.Text = Format(.ComissionPercentage, "###,###,###.0000")
                    End If

                    If .NetComission = 0 Then
                        Me.txtNetComission.Text = "0.00"
                    Else
                        Me.txtNetComission.Text = Format(.NetComission, "###,###,###.####")
                    End If

                    If .Price = 0 Then
                        Me.txtPrice.Text = "0.00"
                    Else
                        Me.txtPrice.Text = Format(.Price, "###,###,###.####")
                    End If

                    Me.cboListProductID.SelectedValue = .ProductID
                    Me.lstProductType.SelectedValue = .ProductTypeID
                    Me.cboListTypeOfIva.SelectedValue = .TypeOfIva
                    Me.chkOwern.Checked = .Owner
                    Me.cboListConcepts.SelectedValue = .ConceptID
                    mdsSubProductsTaxes = .ListTaxes
                    If .DiscountId > 0 Then
                        chkDiscount.Checked = True
                        IdDiscount.Enabled = True
                        Call LoadTypesDiscount()
                        IdDiscount.SelectedValue = .DiscountId
                    Else
                        chkDiscount.Checked = False
                        IdDiscount.Enabled = False

                    End If
                    IdUnitMeasure.SelectedValue = .UnitTypeId
                End With

                mdsSubProductsTaxes.Tables(0).TableName = "Taxes"

                grdListTaxesSubProducts.DataSource = mdsSubProductsTaxes.Tables("Taxes")
                grdListTaxesSubProducts.TableStyles(0).MappingName = mdsSubProductsTaxes.Tables(0).TableName
                grdListTaxesSubProducts.TableStyles(0).GridColumnStyles(0).MappingName = "ID"
                grdListTaxesSubProducts.TableStyles(0).GridColumnStyles(1).MappingName = "Name"
                grdListTaxesSubProducts.TableStyles(0).GridColumnStyles(2).MappingName = "AmadeusCode"

            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

            Finally
                objSubProduct = Nothing
            End Try
        End Sub

        Private Sub LoadTypesDiscount()
            If (IdDiscount.Enabled) Then
                IdDiscount.DataSource = LoadTypeDiscounts().Tables(0)
                IdDiscount.DisplayMember = "nombre"
                IdDiscount.ValueMember = "id"
            End If

        End Sub

        Private Sub SaveItem()
            Dim objSubProduct As Products.clsSubProducts
            Dim dsTemp As DataSet
            Dim intIndex As Integer
            Dim objRow As DataRow

            If mValidate() = True Then
                dsTemp = mdsSubProductsTaxes
                mdsSubProductsTaxes = Nothing

                Call mCreateDataSet()

                For intIndex = 0 To dsTemp.Tables(0).Rows.Count - 1
                    If mintSubProductID > 0 Then
                        Select Case dsTemp.Tables(0).Rows(intIndex).RowState
                            Case DataRowState.Added
                                objRow = mdsSubProductsTaxes.Tables("Taxes").NewRow
                                objRow("SubProductID") = dsTemp.Tables(0).Rows(intIndex).Item(0)
                                objRow("ID") = dsTemp.Tables(0).Rows(intIndex).Item(1)
                                objRow("Name") = dsTemp.Tables(0).Rows(intIndex).Item(2)
                                objRow("AmadeusCode") = dsTemp.Tables(0).Rows(intIndex).Item(3)


                                mdsSubProductsTaxes.Tables("Taxes").Rows.Add(objRow)

                                objRow = Nothing
                            Case DataRowState.Modified
                                objRow = mdsSubProductsTaxes.Tables("Taxes").NewRow
                                objRow("ID") = dsTemp.Tables(0).Rows(intIndex).Item(1)
                                objRow("Name") = dsTemp.Tables(0).Rows(intIndex).Item(2)
                                objRow("AmadeusCode") = dsTemp.Tables(0).Rows(intIndex).Item(3)
                                objRow("SubProductID") = dsTemp.Tables(0).Rows(intIndex).Item(0)

                                mdsSubProductsTaxes.Tables("Taxes").Rows.Add(objRow)

                                objRow = Nothing
                            Case DataRowState.Unchanged
                                objRow = mdsSubProductsTaxes.Tables("Taxes").NewRow
                                objRow("ID") = dsTemp.Tables(0).Rows(intIndex).Item(1)
                                objRow("Name") = dsTemp.Tables(0).Rows(intIndex).Item(2)
                                objRow("AmadeusCode") = dsTemp.Tables(0).Rows(intIndex).Item(3)
                                objRow("SubProductID") = dsTemp.Tables(0).Rows(intIndex).Item(0)

                                mdsSubProductsTaxes.Tables("Taxes").Rows.Add(objRow)

                                objRow = Nothing
                        End Select
                    Else
                        Select Case dsTemp.Tables(0).Rows(intIndex).RowState
                            Case DataRowState.Added
                                objRow = mdsSubProductsTaxes.Tables("Taxes").NewRow
                                objRow("SubProductID") = dsTemp.Tables(0).Rows(intIndex).Item(3)
                                objRow("ID") = dsTemp.Tables(0).Rows(intIndex).Item(0)
                                objRow("Name") = dsTemp.Tables(0).Rows(intIndex).Item(1)
                                objRow("AmadeusCode") = dsTemp.Tables(0).Rows(intIndex).Item(2)


                                mdsSubProductsTaxes.Tables("Taxes").Rows.Add(objRow)

                                objRow = Nothing
                            Case DataRowState.Modified
                                objRow = mdsSubProductsTaxes.Tables("Taxes").NewRow
                                objRow("ID") = dsTemp.Tables(0).Rows(intIndex).Item(0)
                                objRow("Name") = dsTemp.Tables(0).Rows(intIndex).Item(1)
                                objRow("AmadeusCode") = dsTemp.Tables(0).Rows(intIndex).Item(2)
                                objRow("SubProductID") = dsTemp.Tables(0).Rows(intIndex).Item(3)

                                mdsSubProductsTaxes.Tables("Taxes").Rows.Add(objRow)

                                objRow = Nothing
                            Case DataRowState.Unchanged
                                objRow = mdsSubProductsTaxes.Tables("Taxes").NewRow
                                objRow("ID") = dsTemp.Tables(0).Rows(intIndex).Item(0)
                                objRow("Name") = dsTemp.Tables(0).Rows(intIndex).Item(1)
                                objRow("AmadeusCode") = dsTemp.Tables(0).Rows(intIndex).Item(2)
                                objRow("SubProductID") = dsTemp.Tables(0).Rows(intIndex).Item(3)

                                mdsSubProductsTaxes.Tables("Taxes").Rows.Add(objRow)

                                objRow = Nothing
                        End Select
                    End If
                Next

                Try
                    objSubProduct = New Products.clsSubProducts

                    With objSubProduct
                        .UdlFileName = gstrBackOfficeUDLName
                        .ID = mintSubProductID
                        .Description = Me.txtDescription.Text
                        .ComissionPercentage = CType(Me.txtComissionPercentage.Text, Decimal)
                        .NetComission = CType(Me.txtNetComission.Text, Decimal)
                        .Owner = Me.chkOwern.Checked
                        .Price = CType(Me.txtPrice.Text, Decimal)
                        .ProductID = Me.cboListProductID.SelectedValue
                        .ProductTypeID = Me.lstProductType.SelectedValue
                        .TypeOfIva = Me.cboListTypeOfIva.SelectedValue
                        .ConceptID = Me.cboListConcepts.SelectedValue
                        .ListTaxes = mdsSubProductsTaxes
                        .Code = Me.TxtCod.Text
                        .DiscountId = IIf(IdDiscount.Enabled, Me.IdDiscount.SelectedValue, 0)
                        .UnitTypeId = Integer.Parse(IdUnitMeasure.SelectedValue.ToString())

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

                    Call ListGrilla()

                    Me.tabDetail.Enabled = False
                    Me.tabSubProducts.SelectedTab = Me.tabList

                Catch ex As Exception
                    MessageBox.Show(ex.Message, "Error!!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Finally
                    objSubProduct = Nothing
                End Try
            End If
        End Sub

        Private Sub Search()

        End Sub

        Private Sub DeleteItem()

        End Sub

        Private Sub mListConcepts()
            Dim objConcepts As New Concepts.clsConcepts
            Dim dsConcepts As New DataSet

            Try
                objConcepts.UdlFileName = gstrBackOfficeUDLName
                objConcepts.AccountDocumentID = 0
                objConcepts.Description = ""
                dsConcepts = objConcepts.List

                Me.cboListConcepts.DataSource = Nothing
                Me.cboListConcepts.Items.Clear()

                Me.cboListConcepts.DataSource = dsConcepts.Tables(0)
                Me.cboListConcepts.DisplayMember = "Description"
                Me.cboListConcepts.ValueMember = "ID"

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objConcepts = Nothing
            End Try
        End Sub

        Private Sub mLoadListTaxes()
            Dim objListTaxes As Taxes.clsTaxes

            Try
                objListTaxes = New Taxes.clsTaxes

                With objListTaxes
                    .UdlFileName = gstrBackOfficeUDLName
                    .Name = ""
                    .TypeID = 0

                    mdsTaxes = .List()
                End With

                Me.grdListTaxes.DataSource = mdsTaxes.Tables(0)
                Me.grdListTaxes.TableStyles(0).MappingName = mdsTaxes.Tables(0).TableName
                Me.grdListTaxes.TableStyles(0).GridColumnStyles(0).MappingName = "ID"
                Me.grdListTaxes.TableStyles(0).GridColumnStyles(1).MappingName = "Name"
                Me.grdListTaxes.TableStyles(0).GridColumnStyles(2).MappingName = "AmadeusCode"

            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                objListTaxes = Nothing
            End Try
        End Sub

        Private Sub mCreateDataSet()
            Dim dtDataTable As DataTable
            Dim dcDataColumn As DataColumn

            mdsSubProductsTaxes = New DataSet

            dtDataTable = New DataTable("Taxes")

            dcDataColumn = New DataColumn("ID", System.Type.GetType("System.Int32"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("Name", System.Type.GetType("System.String"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("AmadeusCode", System.Type.GetType("System.String"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("SubProductID", System.Type.GetType("System.Int32"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            mdsSubProductsTaxes.Tables.Add(dtDataTable)
            dtDataTable = Nothing
            dcDataColumn = Nothing
        End Sub

        Private Sub cmdAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAdd.Click
            Dim drTax As DataRow
            Dim actRow As Integer

            actRow = Me.grdListTaxes.CurrentCell.RowNumber

            drTax = mdsSubProductsTaxes.Tables(0).NewRow

            If grdListTaxes.CurrentRowIndex >= 0 Then

                drTax.Item("ID") = Me.grdListTaxes.Item(Me.grdListTaxes.CurrentCell.RowNumber, 0)

                drTax.Item("Name") = Me.grdListTaxes.Item(Me.grdListTaxes.CurrentCell.RowNumber, 1)

                drTax.Item("AmadeusCode") = Me.grdListTaxes.Item(Me.grdListTaxes.CurrentCell.RowNumber, 2)

                drTax.Item("SubProductID") = mintSubProductID

                mdsSubProductsTaxes.Tables("Taxes").Rows.Add(drTax)

                mdsTaxes.Tables(0).Rows.RemoveAt(actRow)

                Me.grdListTaxesSubProducts.DataSource = mdsSubProductsTaxes.Tables(0)

                grdListTaxesSubProducts.TableStyles(0).MappingName = mdsSubProductsTaxes.Tables(0).TableName

                grdListTaxesSubProducts.TableStyles(0).GridColumnStyles(0).MappingName = "ID"

                grdListTaxesSubProducts.TableStyles(0).GridColumnStyles(1).MappingName = "Name"

                grdListTaxesSubProducts.TableStyles(0).GridColumnStyles(2).MappingName = "AmadeusCode"

            Else
                MsgBox("Este es el último registro de la grilla", MsgBoxStyle.Exclamation, "Impuestos")
            End If
        End Sub

        Private Sub cmdDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdDelete.Click
            Dim drTax As DataRow
            Dim actRow As Integer

            actRow = Me.grdListTaxesSubProducts.CurrentCell.RowNumber

            drTax = mdsTaxes.Tables(0).NewRow

            If grdListTaxesSubProducts.CurrentRowIndex >= 0 Then

                drTax.Item("ID") = Me.grdListTaxesSubProducts.Item(Me.grdListTaxesSubProducts.CurrentCell.RowNumber, 0)

                drTax.Item("Name") = Me.grdListTaxesSubProducts.Item(Me.grdListTaxesSubProducts.CurrentCell.RowNumber, 1)

                drTax.Item("AmadeusCode") = Me.grdListTaxesSubProducts.Item(Me.grdListTaxesSubProducts.CurrentCell.RowNumber, 2)

                mdsTaxes.Tables(0).Rows.Add(drTax)

                mdsSubProductsTaxes.Tables(0).Rows.RemoveAt(actRow)

                Me.grdListTaxes.DataSource = mdsTaxes.Tables(0)

                grdListTaxes.TableStyles(0).MappingName = mdsTaxes.Tables(0).TableName

                grdListTaxes.TableStyles(0).GridColumnStyles(0).MappingName = "ID"

                grdListTaxes.TableStyles(0).GridColumnStyles(1).MappingName = "Name"

                grdListTaxes.TableStyles(0).GridColumnStyles(2).MappingName = "AmadeusCode"
            Else
                MsgBox("Este es el último registro de la grilla", MsgBoxStyle.Exclamation, "Impuestos")
            End If
        End Sub

        Private Function mValidate() As Boolean
            mValidate = True

            If Not IsNothing(IdUnitMeasure.SelectedValue) AndAlso IdUnitMeasure.SelectedValue = 0 Then
                MessageBox.Show("Debe escoger una unidad de medida ", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If
            If validateSubproductCode() Then
                MessageBox.Show("El codigo del subproducto debe ser unico, ya existe un subproducto con el mismo codigo", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                mValidate = False
                Exit Function

            End If

            If Len(Me.txtDescription.Text) = 0 Then
                MessageBox.Show("Falta digitar la descripción del subProducto", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                mValidate = False
                Exit Function
            End If

            If IsNothing(Me.cboListConcepts.DataSource) Then
                MessageBox.Show("No hay conceptos creados ", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                mValidate = False
                Exit Function
            End If

            If Len(Me.cboListConcepts.Text) = 0 Then
                MessageBox.Show("No hay conceptos creados ", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                mValidate = False
                Exit Function
            End If
        End Function

        Private Function validateSubproductCode() As Boolean
            Dim codigo As String
            Dim objSubProducts As Products.clsSubProducts
            Dim dsSubProducts As DataSet
            Dim res As Boolean = False
            codigo = Me.TxtCod.Text
            objSubProducts = New Products.clsSubProducts

            With objSubProducts
                .UdlFileName = gstrBackOfficeUDLName
                .ProductTypeID = 0
                .ProductID = 0

                dsSubProducts = .List
            End With
            For Each subproduct As DataRow In dsSubProducts.Tables(0).Rows
                If subproduct("code").ToString() = Trim(codigo) And subproduct("id").ToString() <> mintSubProductID And subproduct("code").ToString().Equals("") = False Then
                    res = True
                    Exit For

                End If

            Next
            Return res
        End Function

        'Private Sub frmSubProducts_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        '    Call gTlbRestoreToolBarState(Me.Name)
        'End Sub

        'Private Sub frmSubProducts_Deactivate(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Deactivate
        '    Call gTlbActivateNavigation()
        '    Call gTlbActivatedEdition()
        'End Sub

        Private Sub tabSubProducts_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles tabSubProducts.SelectedIndexChanged
            If Me.tabSubProducts.SelectedTab Is Me.tabDetail Then
                If Me.grdListSubProducts.DataSource.Rows.Count > 0 Then
                    Call EditItem()
                End If
            End If
        End Sub

        Private Sub txtComissionPercentage_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtComissionPercentage.KeyPress
            Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
            KeyAscii = CShort(gSingleNumbers(KeyAscii))
            If KeyAscii = 0 Then
                e.Handled = True
            End If
        End Sub

        Private Sub txtComissionPercentage_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtComissionPercentage.Leave
            If CType(Me.txtComissionPercentage.Text, Decimal) = 0 Then
                Me.txtComissionPercentage.Text = "0.0000"
            Else
                Me.txtComissionPercentage.Text = Format(CType(Me.txtComissionPercentage.Text, Decimal), "###,###,###.0000")
            End If

        End Sub

        Private Sub txtNetComission_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtNetComission.KeyPress
            Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
            KeyAscii = CShort(gSingleNumbers(KeyAscii))
            If KeyAscii = 0 Then
                e.Handled = True
            End If
        End Sub

        Private Sub txtNetComission_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtNetComission.Leave
            If CType(Me.txtNetComission.Text, Decimal) = 0 Then
                Me.txtNetComission.Text = "0.00"
            Else
                Me.txtNetComission.Text = Format(CType(Me.txtNetComission.Text, Decimal), "###,###,###.####")
            End If
        End Sub

        Private Sub txtPrice_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtPrice.KeyPress
            Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
            KeyAscii = CShort(gSingleNumbers(KeyAscii))
            If KeyAscii = 0 Then
                e.Handled = True
            End If
        End Sub

        Private Sub txtPrice_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtPrice.Leave
            If CType(Me.txtPrice.Text, Decimal) = 0 Then
                Me.txtPrice.Text = "0.00"
            Else
                Me.txtPrice.Text = Format(CType(Me.txtPrice.Text, Decimal), "###,###,###.00")
            End If
        End Sub

        Private Sub txtComissionPercentage_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtComissionPercentage.TextChanged

        End Sub

        Private Sub txtComissionPercentage_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtComissionPercentage.LostFocus
            txtComissionPercentage.Text = Format(CDec(txtComissionPercentage.Text), "###,###.0000")
        End Sub

        Private Sub txtPrice_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtPrice.TextChanged

        End Sub

        Private Sub txtPrice_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtPrice.LostFocus

        End Sub

        Private Sub lstProductType_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lstProductType.SelectedIndexChanged

        End Sub

        Private Sub chkDiscount_CheckedChanged(sender As Object, e As EventArgs) Handles chkDiscount.CheckedChanged
            If (chkDiscount.Checked) Then

                IdDiscount.Enabled = True
                IdDiscount.DataSource = LoadTypeDiscounts().Tables(0)
                IdDiscount.DisplayMember = "nombre"
                IdDiscount.ValueMember = "id"

            Else
                IdDiscount.Enabled = False
            End If
        End Sub

        Private Function LoadTypeDiscounts() As DataSet

            Dim subproduct As New Products.clsSubProducts()

            Try
                If (ds_discounts.Tables.Count = 0) Then

                    subproduct.UdlFileName = gstrBackOfficeUDLName
                    ds_discounts = subproduct.LoadTypesDiscount()


                End If
            Catch ex As Exception
                Throw New Exception(ex.Message)

            End Try

            Return ds_discounts

        End Function
    End Class
End Namespace


