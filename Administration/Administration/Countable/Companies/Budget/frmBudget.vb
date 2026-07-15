Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Administration
    Public Class frmBudget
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
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents tabBudget As System.Windows.Forms.TabControl
        Friend WithEvents tabListBudget As System.Windows.Forms.TabPage
        Friend WithEvents tabListBudgetAnual As System.Windows.Forms.TabPage
        Friend WithEvents TabDetailBudget As System.Windows.Forms.TabPage
        Friend WithEvents grdListBudgetYear As System.Windows.Forms.DataGrid
        Friend WithEvents grdListBudget As System.Windows.Forms.DataGrid
        Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents lblCode As IntegraMenuUserC.uscLabel
        Friend WithEvents Label2 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtAccountCode As System.Windows.Forms.TextBox
        Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
        Friend WithEvents optAnualBudget As System.Windows.Forms.RadioButton
        Friend WithEvents optMonthBudget As System.Windows.Forms.RadioButton
        Friend WithEvents Label3 As IntegraMenuUserC.uscLabel
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn4 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn5 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn6 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn7 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn8 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn9 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn10 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn11 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn12 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn13 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents grdListBudgetByMonth As System.Windows.Forms.DataGrid
        Friend WithEvents DataGridTableStyle2 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn14 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn15 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn16 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTableStyle3 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn17 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn18 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn19 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn20 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn21 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents txtTotalValue As System.Windows.Forms.TextBox
        Friend WithEvents stpMonth As System.Windows.Forms.NumericUpDown
        Friend WithEvents cmdAdd As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cboListCostCenter As System.Windows.Forms.ComboBox
        Friend WithEvents lblAccountName As IntegraMenuUserC.uscLabel
        Friend WithEvents cmdSearch As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents DataGridTextBoxColumn22 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn23 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn24 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn25 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn26 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn27 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn28 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn29 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn30 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn31 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn32 As System.Windows.Forms.DataGridTextBoxColumn
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmBudget))
        Me.tabBudget = New System.Windows.Forms.TabControl()
        Me.tabListBudget = New System.Windows.Forms.TabPage()
        Me.grdListBudgetYear = New System.Windows.Forms.DataGrid()
        Me.DataGridTableStyle2 = New System.Windows.Forms.DataGridTableStyle()
        Me.DataGridTextBoxColumn14 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn15 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn16 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.tabListBudgetAnual = New System.Windows.Forms.TabPage()
        Me.TabDetailBudget = New System.Windows.Forms.TabPage()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.stpMonth = New System.Windows.Forms.NumericUpDown()
        Me.cmdAdd = New IntegraMenuUserC.uscIntegraBoton()
        Me.grdListBudgetByMonth = New System.Windows.Forms.DataGrid()
        Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
        Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn5 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn6 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn7 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn8 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn9 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn10 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn11 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn12 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn13 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.Label3 = New IntegraMenuUserC.uscLabel()
        Me.txtTotalValue = New System.Windows.Forms.TextBox()
        Me.optMonthBudget = New System.Windows.Forms.RadioButton()
        Me.optAnualBudget = New System.Windows.Forms.RadioButton()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.cmdSearch = New IntegraMenuUserC.uscIntegraBoton()
        Me.lblAccountName = New IntegraMenuUserC.uscLabel()
        Me.cboListCostCenter = New System.Windows.Forms.ComboBox()
        Me.Label2 = New IntegraMenuUserC.uscLabel()
        Me.lblCode = New IntegraMenuUserC.uscLabel()
        Me.txtAccountCode = New System.Windows.Forms.TextBox()
        Me.grdListBudget = New System.Windows.Forms.DataGrid()
        Me.DataGridTableStyle3 = New System.Windows.Forms.DataGridTableStyle()
        Me.DataGridTextBoxColumn17 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn18 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn22 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn19 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn20 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn21 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn23 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn24 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn25 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn26 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn27 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn28 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn29 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn32 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn30 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn31 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.tabBudget.SuspendLayout
        Me.tabListBudget.SuspendLayout
        CType(Me.grdListBudgetYear,System.ComponentModel.ISupportInitialize).BeginInit
        Me.TabDetailBudget.SuspendLayout
        Me.GroupBox3.SuspendLayout
        CType(Me.stpMonth,System.ComponentModel.ISupportInitialize).BeginInit
        CType(Me.grdListBudgetByMonth,System.ComponentModel.ISupportInitialize).BeginInit
        Me.GroupBox2.SuspendLayout
        CType(Me.grdListBudget,System.ComponentModel.ISupportInitialize).BeginInit
        Me.GroupBox1.SuspendLayout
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
        'tabBudget
        '
        Me.tabBudget.Controls.Add(Me.tabListBudget)
        Me.tabBudget.Controls.Add(Me.tabListBudgetAnual)
        Me.tabBudget.Controls.Add(Me.TabDetailBudget)
        Me.tabBudget.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tabBudget.Location = New System.Drawing.Point(0, 59)
            Me.tabBudget.Name = "tabBudget"
            Me.tabBudget.SelectedIndex = 0
            Me.tabBudget.Size = New System.Drawing.Size(1891, 937)
            Me.tabBudget.TabIndex = 0
            '
            'tabListBudget
            '
            Me.tabListBudget.Controls.Add(Me.grdListBudgetYear)
            Me.tabListBudget.Location = New System.Drawing.Point(4, 22)
            Me.tabListBudget.Name = "tabListBudget"
            Me.tabListBudget.Size = New System.Drawing.Size(1883, 911)
            Me.tabListBudget.TabIndex = 0
            Me.tabListBudget.Text = "Presupuesto Anual"
            '
            'grdListBudgetYear
            '
            Me.grdListBudgetYear.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.grdListBudgetYear.DataMember = ""
            Me.grdListBudgetYear.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdListBudgetYear.Location = New System.Drawing.Point(3, 3)
            Me.grdListBudgetYear.Name = "grdListBudgetYear"
            Me.grdListBudgetYear.ReadOnly = True
            Me.grdListBudgetYear.Size = New System.Drawing.Size(1877, 905)
            Me.grdListBudgetYear.TabIndex = 0
            Me.grdListBudgetYear.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle2})
            '
            'DataGridTableStyle2
            '
            Me.DataGridTableStyle2.DataGrid = Me.grdListBudgetYear
            Me.DataGridTableStyle2.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn14, Me.DataGridTextBoxColumn15, Me.DataGridTextBoxColumn16})
            Me.DataGridTableStyle2.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.DataGridTableStyle2.ReadOnly = True
            '
            'DataGridTextBoxColumn14
            '
            Me.DataGridTextBoxColumn14.Format = ""
            Me.DataGridTextBoxColumn14.FormatInfo = Nothing
            Me.DataGridTextBoxColumn14.HeaderText = "ID"
            Me.DataGridTextBoxColumn14.Width = 0
            '
            'DataGridTextBoxColumn15
            '
            Me.DataGridTextBoxColumn15.Format = ""
            Me.DataGridTextBoxColumn15.FormatInfo = Nothing
            Me.DataGridTextBoxColumn15.HeaderText = "Año"
            Me.DataGridTextBoxColumn15.Width = 75
            '
            'DataGridTextBoxColumn16
            '
            Me.DataGridTextBoxColumn16.Format = "###,###,###.00"
            Me.DataGridTextBoxColumn16.FormatInfo = Nothing
            Me.DataGridTextBoxColumn16.HeaderText = "Valor"
            Me.DataGridTextBoxColumn16.Width = 75
            '
            'tabListBudgetAnual
            '
            Me.tabListBudgetAnual.Location = New System.Drawing.Point(4, 22)
            Me.tabListBudgetAnual.Name = "tabListBudgetAnual"
            Me.tabListBudgetAnual.Size = New System.Drawing.Size(1883, 911)
            Me.tabListBudgetAnual.TabIndex = 1
            Me.tabListBudgetAnual.Text = "Detalle Presupuesto Anual"
            '
            'TabDetailBudget
            '
            Me.TabDetailBudget.Controls.Add(Me.GroupBox3)
            Me.TabDetailBudget.Controls.Add(Me.GroupBox2)
            Me.TabDetailBudget.Location = New System.Drawing.Point(4, 22)
            Me.TabDetailBudget.Name = "TabDetailBudget"
            Me.TabDetailBudget.Size = New System.Drawing.Size(1883, 911)
            Me.TabDetailBudget.TabIndex = 2
            Me.TabDetailBudget.Text = "Presupuesto Por Cuenta"
            '
            'GroupBox3
            '
            Me.GroupBox3.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.GroupBox3.Controls.Add(Me.stpMonth)
            Me.GroupBox3.Controls.Add(Me.cmdAdd)
            Me.GroupBox3.Controls.Add(Me.grdListBudgetByMonth)
            Me.GroupBox3.Controls.Add(Me.Label3)
            Me.GroupBox3.Controls.Add(Me.txtTotalValue)
            Me.GroupBox3.Controls.Add(Me.optMonthBudget)
            Me.GroupBox3.Controls.Add(Me.optAnualBudget)
            Me.GroupBox3.Location = New System.Drawing.Point(3, 85)
            Me.GroupBox3.Name = "GroupBox3"
            Me.GroupBox3.Size = New System.Drawing.Size(956, 333)
            Me.GroupBox3.TabIndex = 1
            Me.GroupBox3.TabStop = False
            Me.GroupBox3.Text = "Manejo de Presupuesto"
            '
            'stpMonth
            '
            Me.stpMonth.Enabled = False
            Me.stpMonth.Location = New System.Drawing.Point(320, 19)
            Me.stpMonth.Maximum = New Decimal(New Integer() {12, 0, 0, 0})
            Me.stpMonth.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
            Me.stpMonth.Name = "stpMonth"
            Me.stpMonth.Size = New System.Drawing.Size(40, 20)
            Me.stpMonth.TabIndex = 6
            Me.stpMonth.Value = New Decimal(New Integer() {1, 0, 0, 0})
            '
            'cmdAdd
            '
            Me.cmdAdd.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.cmdAdd.Location = New System.Drawing.Point(285, 48)
            Me.cmdAdd.Name = "cmdAdd"
            Me.cmdAdd.Size = New System.Drawing.Size(75, 23)
            Me.cmdAdd.TabIndex = 5
            Me.cmdAdd.Text = "Adicionar"
            Me.cmdAdd.UseVisualStyleBackColor = False
            '
            'grdListBudgetByMonth
            '
            Me.grdListBudgetByMonth.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.grdListBudgetByMonth.DataMember = ""
            Me.grdListBudgetByMonth.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdListBudgetByMonth.Location = New System.Drawing.Point(6, 80)
            Me.grdListBudgetByMonth.Name = "grdListBudgetByMonth"
            Me.grdListBudgetByMonth.ReadOnly = True
            Me.grdListBudgetByMonth.Size = New System.Drawing.Size(950, 253)
            Me.grdListBudgetByMonth.TabIndex = 0
            Me.grdListBudgetByMonth.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
            '
            'DataGridTableStyle1
            '
            Me.DataGridTableStyle1.DataGrid = Me.grdListBudgetByMonth
            Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3, Me.DataGridTextBoxColumn4, Me.DataGridTextBoxColumn5, Me.DataGridTextBoxColumn6, Me.DataGridTextBoxColumn7, Me.DataGridTextBoxColumn8, Me.DataGridTextBoxColumn9, Me.DataGridTextBoxColumn10, Me.DataGridTextBoxColumn11, Me.DataGridTextBoxColumn12, Me.DataGridTextBoxColumn13})
            Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn1
            '
            Me.DataGridTextBoxColumn1.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn1.Format = ""
            Me.DataGridTextBoxColumn1.FormatInfo = Nothing
            Me.DataGridTextBoxColumn1.HeaderText = "ID"
            Me.DataGridTextBoxColumn1.Width = 0
            '
            'DataGridTextBoxColumn2
            '
            Me.DataGridTextBoxColumn2.Format = "0.00"
            Me.DataGridTextBoxColumn2.FormatInfo = Nothing
            Me.DataGridTextBoxColumn2.HeaderText = "ENERO"
            Me.DataGridTextBoxColumn2.Width = 75
            '
            'DataGridTextBoxColumn3
            '
            Me.DataGridTextBoxColumn3.Format = "0.00"
            Me.DataGridTextBoxColumn3.FormatInfo = Nothing
            Me.DataGridTextBoxColumn3.HeaderText = "FEBRERO"
            Me.DataGridTextBoxColumn3.Width = 75
            '
            'DataGridTextBoxColumn4
            '
            Me.DataGridTextBoxColumn4.Format = "0.00"
            Me.DataGridTextBoxColumn4.FormatInfo = Nothing
            Me.DataGridTextBoxColumn4.HeaderText = "MARZO"
            Me.DataGridTextBoxColumn4.Width = 75
            '
            'DataGridTextBoxColumn5
            '
            Me.DataGridTextBoxColumn5.Format = "0.00"
            Me.DataGridTextBoxColumn5.FormatInfo = Nothing
            Me.DataGridTextBoxColumn5.HeaderText = "ABRIL"
            Me.DataGridTextBoxColumn5.Width = 75
            '
            'DataGridTextBoxColumn6
            '
            Me.DataGridTextBoxColumn6.Format = "0.00"
            Me.DataGridTextBoxColumn6.FormatInfo = Nothing
            Me.DataGridTextBoxColumn6.HeaderText = "MAYO"
            Me.DataGridTextBoxColumn6.Width = 75
            '
            'DataGridTextBoxColumn7
            '
            Me.DataGridTextBoxColumn7.Format = "0.00"
            Me.DataGridTextBoxColumn7.FormatInfo = Nothing
            Me.DataGridTextBoxColumn7.HeaderText = "JUNIO"
            Me.DataGridTextBoxColumn7.Width = 75
            '
            'DataGridTextBoxColumn8
            '
            Me.DataGridTextBoxColumn8.Format = "0.00"
            Me.DataGridTextBoxColumn8.FormatInfo = Nothing
            Me.DataGridTextBoxColumn8.HeaderText = "JULIO"
            Me.DataGridTextBoxColumn8.Width = 75
            '
            'DataGridTextBoxColumn9
            '
            Me.DataGridTextBoxColumn9.Format = "0.00"
            Me.DataGridTextBoxColumn9.FormatInfo = Nothing
            Me.DataGridTextBoxColumn9.HeaderText = "AGOSTO"
            Me.DataGridTextBoxColumn9.Width = 75
            '
            'DataGridTextBoxColumn10
            '
            Me.DataGridTextBoxColumn10.Format = "0.00"
            Me.DataGridTextBoxColumn10.FormatInfo = Nothing
            Me.DataGridTextBoxColumn10.HeaderText = "SEPTIEMBRE"
            Me.DataGridTextBoxColumn10.Width = 75
            '
            'DataGridTextBoxColumn11
            '
            Me.DataGridTextBoxColumn11.Format = "0.00"
            Me.DataGridTextBoxColumn11.FormatInfo = Nothing
            Me.DataGridTextBoxColumn11.HeaderText = "OCTUBRE"
            Me.DataGridTextBoxColumn11.Width = 75
            '
            'DataGridTextBoxColumn12
            '
            Me.DataGridTextBoxColumn12.Format = "0.00"
            Me.DataGridTextBoxColumn12.FormatInfo = Nothing
            Me.DataGridTextBoxColumn12.HeaderText = "NOVIEMBRE"
            Me.DataGridTextBoxColumn12.Width = 75
            '
            'DataGridTextBoxColumn13
            '
            Me.DataGridTextBoxColumn13.Format = "0.00"
            Me.DataGridTextBoxColumn13.FormatInfo = Nothing
            Me.DataGridTextBoxColumn13.HeaderText = "DICIEMBRE"
            Me.DataGridTextBoxColumn13.Width = 75
            '
            'Label3
            '
            Me.Label3.AutoSize = True
            Me.Label3.Location = New System.Drawing.Point(18, 51)
            Me.Label3.Name = "Label3"
            Me.Label3.Size = New System.Drawing.Size(96, 13)
            Me.Label3.TabIndex = 2
            Me.Label3.Text = "Valor Presupuesto:"
            '
            'txtTotalValue
            '
            Me.txtTotalValue.Location = New System.Drawing.Point(120, 48)
            Me.txtTotalValue.Name = "txtTotalValue"
            Me.txtTotalValue.Size = New System.Drawing.Size(136, 20)
            Me.txtTotalValue.TabIndex = 3
            '
            'optMonthBudget
            '
            Me.optMonthBudget.Location = New System.Drawing.Point(154, 18)
            Me.optMonthBudget.Name = "optMonthBudget"
            Me.optMonthBudget.Size = New System.Drawing.Size(160, 24)
            Me.optMonthBudget.TabIndex = 1
            Me.optMonthBudget.Text = "Presupuesto Mensual"
            '
            'optAnualBudget
            '
            Me.optAnualBudget.Checked = True
            Me.optAnualBudget.Location = New System.Drawing.Point(15, 18)
            Me.optAnualBudget.Name = "optAnualBudget"
            Me.optAnualBudget.Size = New System.Drawing.Size(128, 24)
            Me.optAnualBudget.TabIndex = 0
            Me.optAnualBudget.TabStop = True
            Me.optAnualBudget.Text = "Presupuesto Anual"
            '
            'GroupBox2
            '
            Me.GroupBox2.Controls.Add(Me.cmdSearch)
            Me.GroupBox2.Controls.Add(Me.lblAccountName)
            Me.GroupBox2.Controls.Add(Me.cboListCostCenter)
            Me.GroupBox2.Controls.Add(Me.Label2)
            Me.GroupBox2.Controls.Add(Me.lblCode)
            Me.GroupBox2.Controls.Add(Me.txtAccountCode)
            Me.GroupBox2.Location = New System.Drawing.Point(3, 3)
            Me.GroupBox2.Name = "GroupBox2"
            Me.GroupBox2.Size = New System.Drawing.Size(956, 80)
            Me.GroupBox2.TabIndex = 0
            Me.GroupBox2.TabStop = False
            '
            'cmdSearch
            '
            Me.cmdSearch.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.cmdSearch.Location = New System.Drawing.Point(196, 15)
            Me.cmdSearch.Name = "cmdSearch"
            Me.cmdSearch.Size = New System.Drawing.Size(24, 23)
            Me.cmdSearch.TabIndex = 6
            Me.cmdSearch.Text = "..."
            Me.cmdSearch.UseVisualStyleBackColor = False
            '
            'lblAccountName
            '
            Me.lblAccountName.AutoSize = True
            Me.lblAccountName.Location = New System.Drawing.Point(240, 19)
            Me.lblAccountName.Name = "lblAccountName"
            Me.lblAccountName.Size = New System.Drawing.Size(0, 13)
            Me.lblAccountName.TabIndex = 5
            '
            'cboListCostCenter
            '
            Me.cboListCostCenter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboListCostCenter.Location = New System.Drawing.Point(120, 42)
            Me.cboListCostCenter.Name = "cboListCostCenter"
            Me.cboListCostCenter.Size = New System.Drawing.Size(280, 21)
            Me.cboListCostCenter.TabIndex = 4
            '
            'Label2
            '
            Me.Label2.AutoSize = True
            Me.Label2.Location = New System.Drawing.Point(12, 45)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(91, 13)
            Me.Label2.TabIndex = 2
            Me.Label2.Text = "Centro de Costos:"
            '
            'lblCode
            '
            Me.lblCode.AutoSize = True
            Me.lblCode.Location = New System.Drawing.Point(12, 19)
            Me.lblCode.Name = "lblCode"
            Me.lblCode.Size = New System.Drawing.Size(43, 13)
            Me.lblCode.TabIndex = 0
            Me.lblCode.Text = "Código:"
            '
            'txtAccountCode
            '
            Me.txtAccountCode.Location = New System.Drawing.Point(120, 16)
            Me.txtAccountCode.Name = "txtAccountCode"
            Me.txtAccountCode.Size = New System.Drawing.Size(80, 20)
            Me.txtAccountCode.TabIndex = 1
            '
            'grdListBudget
            '
            Me.grdListBudget.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.grdListBudget.DataMember = ""
            Me.grdListBudget.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdListBudget.Location = New System.Drawing.Point(3, 3)
            Me.grdListBudget.Name = "grdListBudget"
            Me.grdListBudget.ReadOnly = True
            Me.grdListBudget.Size = New System.Drawing.Size(956, 444)
            Me.grdListBudget.TabIndex = 1
            Me.grdListBudget.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle3})
            '
            'DataGridTableStyle3
            '
            Me.DataGridTableStyle3.DataGrid = Me.grdListBudget
            Me.DataGridTableStyle3.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn17, Me.DataGridTextBoxColumn18, Me.DataGridTextBoxColumn22, Me.DataGridTextBoxColumn19, Me.DataGridTextBoxColumn20, Me.DataGridTextBoxColumn21, Me.DataGridTextBoxColumn23, Me.DataGridTextBoxColumn24, Me.DataGridTextBoxColumn25, Me.DataGridTextBoxColumn26, Me.DataGridTextBoxColumn27, Me.DataGridTextBoxColumn28, Me.DataGridTextBoxColumn29, Me.DataGridTextBoxColumn32, Me.DataGridTextBoxColumn30, Me.DataGridTextBoxColumn31})
            Me.DataGridTableStyle3.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn17
            '
            Me.DataGridTextBoxColumn17.Format = ""
            Me.DataGridTextBoxColumn17.FormatInfo = Nothing
            Me.DataGridTextBoxColumn17.HeaderText = "AccountID"
            Me.DataGridTextBoxColumn17.Width = 0
            '
            'DataGridTextBoxColumn18
            '
            Me.DataGridTextBoxColumn18.Format = ""
            Me.DataGridTextBoxColumn18.FormatInfo = Nothing
            Me.DataGridTextBoxColumn18.HeaderText = "Cuenta"
            Me.DataGridTextBoxColumn18.Width = 125
            '
            'DataGridTextBoxColumn22
            '
            Me.DataGridTextBoxColumn22.Format = ""
            Me.DataGridTextBoxColumn22.FormatInfo = Nothing
            Me.DataGridTextBoxColumn22.HeaderText = "CostCenterID"
            Me.DataGridTextBoxColumn22.Width = 0
            '
            'DataGridTextBoxColumn19
            '
            Me.DataGridTextBoxColumn19.Format = ""
            Me.DataGridTextBoxColumn19.FormatInfo = Nothing
            Me.DataGridTextBoxColumn19.HeaderText = "Centro de Costo"
            Me.DataGridTextBoxColumn19.Width = 125
            '
            'DataGridTextBoxColumn20
            '
            Me.DataGridTextBoxColumn20.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn20.Format = "###,###,###.00"
            Me.DataGridTextBoxColumn20.FormatInfo = Nothing
            Me.DataGridTextBoxColumn20.HeaderText = "ENERO"
            Me.DataGridTextBoxColumn20.Width = 75
            '
            'DataGridTextBoxColumn21
            '
            Me.DataGridTextBoxColumn21.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn21.Format = "###,###,###.00"
            Me.DataGridTextBoxColumn21.FormatInfo = Nothing
            Me.DataGridTextBoxColumn21.HeaderText = "FEBRERO"
            Me.DataGridTextBoxColumn21.Width = 75
            '
            'DataGridTextBoxColumn23
            '
            Me.DataGridTextBoxColumn23.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn23.Format = "###,###,###.00"
            Me.DataGridTextBoxColumn23.FormatInfo = Nothing
            Me.DataGridTextBoxColumn23.HeaderText = "MARZO"
            Me.DataGridTextBoxColumn23.Width = 75
            '
            'DataGridTextBoxColumn24
            '
            Me.DataGridTextBoxColumn24.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn24.Format = "###,###,###.00"
            Me.DataGridTextBoxColumn24.FormatInfo = Nothing
            Me.DataGridTextBoxColumn24.HeaderText = "ABRIL"
            Me.DataGridTextBoxColumn24.Width = 75
            '
            'DataGridTextBoxColumn25
            '
            Me.DataGridTextBoxColumn25.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn25.Format = "###,###,###.00"
            Me.DataGridTextBoxColumn25.FormatInfo = Nothing
            Me.DataGridTextBoxColumn25.HeaderText = "MAYO"
            Me.DataGridTextBoxColumn25.Width = 75
            '
            'DataGridTextBoxColumn26
            '
            Me.DataGridTextBoxColumn26.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn26.Format = "###,###,###.00"
            Me.DataGridTextBoxColumn26.FormatInfo = Nothing
            Me.DataGridTextBoxColumn26.HeaderText = "JUNIO"
            Me.DataGridTextBoxColumn26.Width = 75
            '
            'DataGridTextBoxColumn27
            '
            Me.DataGridTextBoxColumn27.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn27.Format = "###,###,###.00"
            Me.DataGridTextBoxColumn27.FormatInfo = Nothing
            Me.DataGridTextBoxColumn27.HeaderText = "JULIO"
            Me.DataGridTextBoxColumn27.Width = 75
            '
            'DataGridTextBoxColumn28
            '
            Me.DataGridTextBoxColumn28.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn28.Format = "###,###,###.00"
            Me.DataGridTextBoxColumn28.FormatInfo = Nothing
            Me.DataGridTextBoxColumn28.HeaderText = "AGOSTO"
            Me.DataGridTextBoxColumn28.Width = 75
            '
            'DataGridTextBoxColumn29
            '
            Me.DataGridTextBoxColumn29.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn29.Format = "###,###,###.00"
            Me.DataGridTextBoxColumn29.FormatInfo = Nothing
            Me.DataGridTextBoxColumn29.HeaderText = "SEPTIEMBRE"
            Me.DataGridTextBoxColumn29.Width = 75
            '
            'DataGridTextBoxColumn32
            '
            Me.DataGridTextBoxColumn32.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn32.Format = "###,###,###.00"
            Me.DataGridTextBoxColumn32.FormatInfo = Nothing
            Me.DataGridTextBoxColumn32.HeaderText = "OCTUBRE"
            Me.DataGridTextBoxColumn32.Width = 75
            '
            'DataGridTextBoxColumn30
            '
            Me.DataGridTextBoxColumn30.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn30.Format = "###,###,###.00"
            Me.DataGridTextBoxColumn30.FormatInfo = Nothing
            Me.DataGridTextBoxColumn30.HeaderText = "NOVIEMBRE"
            Me.DataGridTextBoxColumn30.Width = 75
            '
            'DataGridTextBoxColumn31
            '
            Me.DataGridTextBoxColumn31.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn31.Format = "###,###,###.00"
            Me.DataGridTextBoxColumn31.FormatInfo = Nothing
            Me.DataGridTextBoxColumn31.HeaderText = "DICIEMBRE"
            Me.DataGridTextBoxColumn31.Width = 75
            '
            'GroupBox1
            '
            Me.GroupBox1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.GroupBox1.Controls.Add(Me.grdListBudget)
            Me.GroupBox1.Location = New System.Drawing.Point(8, 8)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(946, 414)
            Me.GroupBox1.TabIndex = 0
            Me.GroupBox1.TabStop = False
            '
            'frmBudget
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.tabBudget)
            Me.Name = "frmBudget"
            Me.Controls.SetChildIndex(Me.tabBudget, 0)
            Me.tabBudget.ResumeLayout(false)
        Me.tabListBudget.ResumeLayout(false)
        CType(Me.grdListBudgetYear,System.ComponentModel.ISupportInitialize).EndInit
        Me.TabDetailBudget.ResumeLayout(false)
        Me.GroupBox3.ResumeLayout(false)
        Me.GroupBox3.PerformLayout
        CType(Me.stpMonth,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.grdListBudgetByMonth,System.ComponentModel.ISupportInitialize).EndInit
        Me.GroupBox2.ResumeLayout(false)
        Me.GroupBox2.PerformLayout
        CType(Me.grdListBudget,System.ComponentModel.ISupportInitialize).EndInit
        Me.GroupBox1.ResumeLayout(false)
        Me.ResumeLayout(false)

End Sub
#End Region

        Private mintRowCount As Integer
        Private mintBudgetID As Integer
        Private mintCostCenterID As Integer
        Private mintAccountID As Integer
        Private mintValidate As Boolean
        Private mdsBudget As DataSet
        Private mintActiveRow As Integer

#Region "Event Handling"
        Private Sub Budget_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            mintValidate = False

            Call ListGrilla()

            mintValidate = True

            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)

            gTlbSaveToolBarState(Me.Name)

        End Sub

        Private Sub tabBudget_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles tabListBudget.Click
            Call ListGrilla()
        End Sub

        Private Sub tabDetailBudget_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TabDetailBudget.Click
            mintRowCount = CType(grdListBudget.Item(grdListBudget.CurrentCell.RowNumber, 0), Integer)
        End Sub

        Private Sub tabListBudgetAnual_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles tabListBudgetAnual.Click
            Call ListBudgetYearGrilla()
        End Sub
#End Region

#Region "Methods"

        '************************NEW ITEM***********************************
        Private Sub NewItem()
            Dim drDataRow As DataRow
            Dim mintMonth As Integer

            mintBudgetID = 0

            Me.txtAccountCode.Text = ""
            Me.optAnualBudget.Visible = True
            Me.optMonthBudget.Visible = True
            Me.txtTotalValue.Text = "0.00"

            Call mListCosCenter()

            Call CreateDataSet()

            'adicionar registros al dataset 
            drDataRow = mdsBudget.Tables(0).NewRow
            drDataRow.Item("JanuaryValue") = 0
            drDataRow.Item("FebruaryValue") = 0
            drDataRow.Item("MarchValue") = 0
            drDataRow.Item("AprilValue") = 0
            drDataRow.Item("MayValue") = 0
            drDataRow.Item("JuneValue") = 0
            drDataRow.Item("JulyValue") = 0
            drDataRow.Item("AugustValue") = 0
            drDataRow.Item("SeptemberValue") = 0
            drDataRow.Item("OctoberValue") = 0
            drDataRow.Item("NovemberValue") = 0
            drDataRow.Item("DecemberValue") = 0

            mdsBudget.Tables(0).Rows.Add(drDataRow)

            Me.cboListCostCenter.SelectedValue = 0
            Me.cboListCostCenter.Enabled = True
            Me.lblAccountName.Text = ""

            Me.grdListBudgetByMonth.Refresh()
            Me.grdListBudgetByMonth.DataSource = mdsBudget.Tables(0)
            Me.grdListBudgetByMonth.TableStyles(0).MappingName = mdsBudget.Tables(0).TableName
            Me.grdListBudgetByMonth.TableStyles(0).GridColumnStyles(0).MappingName = 1
            Me.grdListBudgetByMonth.TableStyles(0).GridColumnStyles(1).MappingName = "JanuaryValue"
            Me.grdListBudgetByMonth.TableStyles(0).GridColumnStyles(2).MappingName = "FebruaryValue"
            Me.grdListBudgetByMonth.TableStyles(0).GridColumnStyles(3).MappingName = "MarchValue"
            Me.grdListBudgetByMonth.TableStyles(0).GridColumnStyles(4).MappingName = "AprilValue"
            Me.grdListBudgetByMonth.TableStyles(0).GridColumnStyles(5).MappingName = "MayValue"
            Me.grdListBudgetByMonth.TableStyles(0).GridColumnStyles(6).MappingName = "JuneValue"
            Me.grdListBudgetByMonth.TableStyles(0).GridColumnStyles(7).MappingName = "JulyValue"
            Me.grdListBudgetByMonth.TableStyles(0).GridColumnStyles(8).MappingName = "AugustValue"
            Me.grdListBudgetByMonth.TableStyles(0).GridColumnStyles(9).MappingName = "SeptemberValue"
            Me.grdListBudgetByMonth.TableStyles(0).GridColumnStyles(10).MappingName = "OctoberValue"
            Me.grdListBudgetByMonth.TableStyles(0).GridColumnStyles(11).MappingName = "NovemberValue"
            Me.grdListBudgetByMonth.TableStyles(0).GridColumnStyles(12).MappingName = "DecemberValue"

            Me.tabBudget.SelectedTab = Me.TabDetailBudget
        End Sub

        '**********************EDIT ITEM ***********************************
        Private Sub EditItem()
            Dim objBudget As New CountableBudget.clsCountableBudget
            Dim dsBudget As New DataSet

            Call mListCosCenter()

            mintAccountID = CType(Me.grdListBudget.Item(grdListBudget.CurrentCell.RowNumber, 0), Integer)
            mintCostCenterID = CType(Me.grdListBudget.Item(grdListBudget.CurrentCell.RowNumber, 2), Integer)

            Try
                objBudget.UdlFileName = gstrBackOfficeUDLName
                objBudget.TravelAgencyID = gintTravelAgencyID
                'objBudget.Year = Year(Now)
                objBudget.Year = Me.grdListBudgetYear.Item(Me.grdListBudgetYear.CurrentCell.RowNumber, 1)

                objBudget.AccountID = mintAccountID
                objBudget.CostCenterID = mintCostCenterID

                dsBudget = objBudget.LoadDetailBudgetByAccountAndCostCenter()

                Me.cboListCostCenter.SelectedValue = dsBudget.Tables(0).Rows(0).Item(3)
                Me.cboListCostCenter.Enabled = True

                If dsBudget.Tables.Count > 0 Then
                    If dsBudget.Tables(0).Rows.Count > 0 Then
                        Me.txtAccountCode.Text = dsBudget.Tables(0).Rows(0).Item(2)


                        Me.txtTotalValue.Text = dsBudget.Tables(0).Rows(0).Item(17)
                        Me.txtTotalValue.Text = Format(Val(Me.txtTotalValue.Text), "###,###,###.00")


                        Me.grdListBudgetByMonth.Refresh()
                        Me.grdListBudgetByMonth.DataSource = dsBudget.Tables(0)
                        Me.grdListBudgetByMonth.TableStyles(0).MappingName = dsBudget.Tables(0).TableName
                        Me.grdListBudgetByMonth.TableStyles(0).GridColumnStyles(0).MappingName = 1
                        Me.grdListBudgetByMonth.TableStyles(0).GridColumnStyles(1).MappingName = "ENERO"
                        Me.grdListBudgetByMonth.TableStyles(0).GridColumnStyles(2).MappingName = "FEBRERO"
                        Me.grdListBudgetByMonth.TableStyles(0).GridColumnStyles(3).MappingName = "MARZO"
                        Me.grdListBudgetByMonth.TableStyles(0).GridColumnStyles(4).MappingName = "ABRIL"
                        Me.grdListBudgetByMonth.TableStyles(0).GridColumnStyles(5).MappingName = "MAYO"
                        Me.grdListBudgetByMonth.TableStyles(0).GridColumnStyles(6).MappingName = "JUNIO"
                        Me.grdListBudgetByMonth.TableStyles(0).GridColumnStyles(7).MappingName = "JULIO"
                        Me.grdListBudgetByMonth.TableStyles(0).GridColumnStyles(8).MappingName = "AGOSTO"
                        Me.grdListBudgetByMonth.TableStyles(0).GridColumnStyles(9).MappingName = "SEPTIEMBRE"
                        Me.grdListBudgetByMonth.TableStyles(0).GridColumnStyles(10).MappingName = "OCTUBRE"
                        Me.grdListBudgetByMonth.TableStyles(0).GridColumnStyles(11).MappingName = "NOVIEMBRE"
                        Me.grdListBudgetByMonth.TableStyles(0).GridColumnStyles(12).MappingName = "DICIEMBRE"
                    End If
                End If

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objBudget = Nothing
            End Try
        End Sub

        Private Sub LoadYearBudgetByAccount()
            Dim drDataRow As DataRow
            Dim mintMonth As Integer
            Dim objBudget As New CountableBudget.clsCountableBudget
            Dim dsBudget As DataSet
            Dim intRows As Integer

            Call CreateDataSet()

            Try
                objBudget.UdlFileName = gstrBackOfficeUDLName

                objBudget.TravelAgencyID = gintTravelAgencyID
                objBudget.AccountID = mintAccountID
                objBudget.CostCenterID = 0
                objBudget.Year = Year(Now)
                objBudget.Month = 0

                With objBudget
                    dsBudget = .List()
                End With

                If dsBudget.Tables(0).Rows.Count > 0 Then
                    drDataRow = mdsBudget.Tables(0).NewRow

                    For mintMonth = 1 To 12
                        For intRows = 0 To dsBudget.Tables(0).Rows.Count - 1
                            Select Case mintMonth
                                Case 1
                                    drDataRow.Item("JanuaryValue") = dsBudget.Tables(0).Rows(intRows).Item(11)
                                Case 2
                                    drDataRow.Item("FebruaryValue") = dsBudget.Tables(0).Rows(intRows).Item(11)
                                Case 3
                                    drDataRow.Item("MarchValue") = dsBudget.Tables(0).Rows(intRows).Item(11)
                                Case 4
                                    drDataRow.Item("AprilValue") = dsBudget.Tables(0).Rows(intRows).Item(11)
                                Case 5
                                    drDataRow.Item("MayValue") = dsBudget.Tables(0).Rows(intRows).Item(11)
                                Case 6
                                    drDataRow.Item("JuneValue") = dsBudget.Tables(0).Rows(intRows).Item(11)
                                Case 7
                                    drDataRow.Item("JulyValue") = dsBudget.Tables(0).Rows(intRows).Item(11)
                                Case 8
                                    drDataRow.Item("AugustValue") = dsBudget.Tables(0).Rows(intRows).Item(11)
                                Case 9
                                    drDataRow.Item("SeptemberValue") = dsBudget.Tables(0).Rows(intRows).Item(11)
                                Case 10
                                    drDataRow.Item("OctoberValue") = dsBudget.Tables(0).Rows(intRows).Item(11)
                                Case 11
                                    drDataRow.Item("NovemberValue") = dsBudget.Tables(0).Rows(intRows).Item(11)
                                Case 12
                                    drDataRow.Item("DecemberValue") = dsBudget.Tables(0).Rows(intRows).Item(11)
                            End Select
                        Next
                    Next
                    mdsBudget.Tables(0).Rows.Add(drDataRow)
                End If
            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objBudget = Nothing
            End Try

            Me.grdListBudgetByMonth.Refresh()
            Me.grdListBudgetByMonth.DataSource = mdsBudget.Tables(0)
            Me.grdListBudgetByMonth.TableStyles(0).MappingName = mdsBudget.Tables(0).TableName
            Me.grdListBudgetByMonth.TableStyles(0).GridColumnStyles(0).MappingName = 1
            Me.grdListBudgetByMonth.TableStyles(0).GridColumnStyles(1).MappingName = "JanuaryValue"
            Me.grdListBudgetByMonth.TableStyles(0).GridColumnStyles(2).MappingName = "FebruaryValue"
            Me.grdListBudgetByMonth.TableStyles(0).GridColumnStyles(3).MappingName = "MarchValue"
            Me.grdListBudgetByMonth.TableStyles(0).GridColumnStyles(4).MappingName = "AprilValue"
            Me.grdListBudgetByMonth.TableStyles(0).GridColumnStyles(5).MappingName = "MayValue"
            Me.grdListBudgetByMonth.TableStyles(0).GridColumnStyles(6).MappingName = "JuneValue"
            Me.grdListBudgetByMonth.TableStyles(0).GridColumnStyles(7).MappingName = "JulyValue"
            Me.grdListBudgetByMonth.TableStyles(0).GridColumnStyles(8).MappingName = "AugustValue"
            Me.grdListBudgetByMonth.TableStyles(0).GridColumnStyles(9).MappingName = "SeptemberValue"
            Me.grdListBudgetByMonth.TableStyles(0).GridColumnStyles(10).MappingName = "OctoberValue"
            Me.grdListBudgetByMonth.TableStyles(0).GridColumnStyles(11).MappingName = "NovemberValue"
            Me.grdListBudgetByMonth.TableStyles(0).GridColumnStyles(12).MappingName = "DecemberValue"
        End Sub

        Private Function TotalBudget() As Decimal
            Dim objBudget As New CountableBudget.clsCountableBudget
            Dim dsBudget As DataSet

            Try
                objBudget.UdlFileName = gstrBackOfficeUDLName

                objBudget.TravelAgencyID = gintTravelAgencyID
                objBudget.AccountID = 0
                objBudget.CostCenterID = 0
                objBudget.Year = Year(Now)
                objBudget.Month = 0

                With objBudget
                    dsBudget = .List()

                    If dsBudget.Tables.Count > 0 Then
                        TotalBudget = dsBudget.Tables(0).Rows(0).Item("Value")
                    End If

                End With

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objBudget = Nothing
            End Try

        End Function

        Private Sub BudgetByMonth()
            Dim objBudget As New CountableBudget.clsCountableBudget
            Dim dsBudget As DataSet
            Dim mintMonth As Integer

            For mintMonth = 0 To 12
                Try
                    objBudget.UdlFileName = gstrBackOfficeUDLName

                    objBudget.TravelAgencyID = gintTravelAgencyID
                    objBudget.AccountID = 0
                    objBudget.CostCenterID = 0
                    objBudget.Year = Year(Now)
                    objBudget.Month = mintMonth

                    With objBudget
                        dsBudget = .List()

                        Me.grdListBudgetByMonth.DataSource = dsBudget

                        Me.grdListBudgetByMonth.TableStyles(0).MappingName = dsBudget.Tables(0).TableName
                        Me.grdListBudgetByMonth.TableStyles(0).GridColumnStyles(0).MappingName = "ID"
                        Me.grdListBudgetByMonth.TableStyles(0).GridColumnStyles(1).MappingName = "Year"
                        Me.grdListBudgetByMonth.TableStyles(0).GridColumnStyles(2).MappingName = "Value"
                    End With

                Catch ex As Exception
                    MessageBox.Show(ex.Message, Me.Text)
                Finally
                    objBudget = Nothing
                End Try

            Next
        End Sub

        '******************SAVE ITEM*******************************************
        Private Sub SaveItem()
            Dim objBudget As New CountableBudget.clsCountableBudget
            Dim IntMonth As Integer


            If String.IsNullOrEmpty(txtAccountCode.Text) Then
                MsgBox("La Cuenta es requerida")
                Exit Sub
            End If


            If String.IsNullOrEmpty(txtTotalValue.Text) Then
                MsgBox("El valor del presupuesto es requerido")
                Exit Sub
            End If


            Try
                objBudget.UdlFileName = gstrBackOfficeUDLName

                objBudget.ID = mintBudgetID
                objBudget.TravelAgencyID = gintTravelAgencyID
                objBudget.CostCenterID = cboListCostCenter.SelectedValue
                objBudget.AccountID = mintAccountID


                If Me.grdListBudgetYear.VisibleRowCount = 0 Then

                    objBudget.Year = Year(Now)
                Else

                    objBudget.Year = Me.grdListBudgetYear.Item(Me.grdListBudgetYear.CurrentCell.RowNumber, 1) 'Year(Now)

                End If

                'objBudget.Year = Me.grdListBudgetYear.Item(Me.grdListBudgetYear.CurrentCell.RowNumber, 1) 'Year(Now)


                objBudget.AccountCode = txtAccountCode.Text

                objBudget.DeleteBugdetByYear()

                For IntMonth = 1 To 12

                    Select Case IntMonth
                        Case 1
                            objBudget.Month = 1
                            objBudget.Value = Me.grdListBudgetByMonth.Item(grdListBudgetByMonth.CurrentCell.RowNumber, 1)
                        Case 2
                            objBudget.Month = 2
                            objBudget.Value = Me.grdListBudgetByMonth.Item(grdListBudgetByMonth.CurrentCell.RowNumber, 2)
                        Case 3
                            objBudget.Month = 3
                            objBudget.Value = Me.grdListBudgetByMonth.Item(grdListBudgetByMonth.CurrentCell.RowNumber, 3)
                        Case 4
                            objBudget.Month = 4
                            objBudget.Value = Me.grdListBudgetByMonth.Item(grdListBudgetByMonth.CurrentCell.RowNumber, 4)
                        Case 5
                            objBudget.Month = 5
                            objBudget.Value = Me.grdListBudgetByMonth.Item(grdListBudgetByMonth.CurrentCell.RowNumber, 5)
                        Case 6
                            objBudget.Month = 6
                            objBudget.Value = Me.grdListBudgetByMonth.Item(grdListBudgetByMonth.CurrentCell.RowNumber, 6)
                        Case 7
                            objBudget.Month = 7
                            objBudget.Value = Me.grdListBudgetByMonth.Item(grdListBudgetByMonth.CurrentCell.RowNumber, 7)
                        Case 8
                            objBudget.Month = 8
                            objBudget.Value = Me.grdListBudgetByMonth.Item(grdListBudgetByMonth.CurrentCell.RowNumber, 8)
                        Case 9
                            objBudget.Month = 9
                            objBudget.Value = Me.grdListBudgetByMonth.Item(grdListBudgetByMonth.CurrentCell.RowNumber, 9)
                        Case 10
                            objBudget.Month = 10
                            objBudget.Value = Me.grdListBudgetByMonth.Item(grdListBudgetByMonth.CurrentCell.RowNumber, 10)
                        Case 11
                            objBudget.Month = 11
                            objBudget.Value = Me.grdListBudgetByMonth.Item(grdListBudgetByMonth.CurrentCell.RowNumber, 11)
                        Case 12
                            objBudget.Month = 12
                            objBudget.Value = Me.grdListBudgetByMonth.Item(grdListBudgetByMonth.CurrentCell.RowNumber, 12)
                    End Select

                    objBudget.Save(gstrUsuario)

                Next

                Call ListGrilla()

                Me.tabBudget.SelectedTab = Me.tabListBudget

                mintValidate = False

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objBudget = Nothing
            End Try

        End Sub

        '********************LIST***************
        Function ListGrilla()
            Dim objBudget As New CountableBudget.clsCountableBudget
            Dim dsBudget As New DataSet
            Dim dtDataTable As New DataTable

            Try
                objBudget.UdlFileName = gstrBackOfficeUDLName
                objBudget.TravelAgencyID = gintTravelAgencyID
                objBudget.AccountID = 0
                objBudget.CostCenterID = 0
                objBudget.Year = 0
                objBudget.Month = 0

                dsBudget = objBudget.ListYearBudget

                Me.grdListBudgetYear.DataSource = dsBudget.Tables(0)

                mintRowCount = dsBudget.Tables(0).Rows.Count - 1

                Me.grdListBudgetYear.TableStyles(0).MappingName = dsBudget.Tables(0).TableName
                Me.grdListBudgetYear.TableStyles(0).GridColumnStyles(0).MappingName = "ID"
                Me.grdListBudgetYear.TableStyles(0).GridColumnStyles(1).MappingName = "Year"
                Me.grdListBudgetYear.TableStyles(0).GridColumnStyles(2).MappingName = "TotalValue"

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objBudget = Nothing
            End Try
        End Function

        Function ListBudgetYearGrilla()


            'gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            Dim drDataRow As DataRow
            Dim mintMonth As Integer
            Dim objBudget As New CountableBudget.clsCountableBudget
            Dim dsBudget As DataSet
            Dim intRows As Integer

            Try
                objBudget.UdlFileName = gstrBackOfficeUDLName

                objBudget.TravelAgencyID = gintTravelAgencyID
                objBudget.AccountID = 0
                objBudget.CostCenterID = 0

                'objBudget.Year = Year(Now)        
                objBudget.Year = Me.grdListBudgetYear.Item(Me.grdListBudgetYear.CurrentCell.RowNumber, 1)

                ' Me.grdListMovement.Item(Me.grdListMovement.CurrentCell.RowNumber, 3)


                objBudget.Month = 0

                With objBudget
                    dsBudget = .ListDetailBudgetByYear
                End With

                If dsBudget.Tables(0).Rows.Count > 0 Then
                    Me.grdListBudget.Refresh()
                    Me.grdListBudget.DataSource = dsBudget.Tables(0)
                    Me.grdListBudget.TableStyles(0).MappingName = dsBudget.Tables(0).TableName
                    Me.grdListBudget.TableStyles(0).GridColumnStyles(0).MappingName = "AccountID"
                    Me.grdListBudget.TableStyles(0).GridColumnStyles(1).MappingName = "AccountCode"
                    Me.grdListBudget.TableStyles(0).GridColumnStyles(2).MappingName = "CostCenterID"
                    Me.grdListBudget.TableStyles(0).GridColumnStyles(3).MappingName = "CostCenterName"
                    Me.grdListBudget.TableStyles(0).GridColumnStyles(4).MappingName = "ENERO"
                    Me.grdListBudget.TableStyles(0).GridColumnStyles(5).MappingName = "FEBRERO"
                    Me.grdListBudget.TableStyles(0).GridColumnStyles(6).MappingName = "MARZO"
                    Me.grdListBudget.TableStyles(0).GridColumnStyles(7).MappingName = "ABRIL"
                    Me.grdListBudget.TableStyles(0).GridColumnStyles(8).MappingName = "MAYO"
                    Me.grdListBudget.TableStyles(0).GridColumnStyles(9).MappingName = "JUNIO"
                    Me.grdListBudget.TableStyles(0).GridColumnStyles(10).MappingName = "JULIO"
                    Me.grdListBudget.TableStyles(0).GridColumnStyles(11).MappingName = "AGOSTO"
                    Me.grdListBudget.TableStyles(0).GridColumnStyles(12).MappingName = "SEPTIEMBRE"
                    Me.grdListBudget.TableStyles(0).GridColumnStyles(13).MappingName = "OCTUBRE"
                    Me.grdListBudget.TableStyles(0).GridColumnStyles(14).MappingName = "NOVIEMBRE"
                    Me.grdListBudget.TableStyles(0).GridColumnStyles(15).MappingName = "DICIEMBRE"
                End If

                Me.tabBudget.SelectedTab = Me.tabListBudgetAnual
            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objBudget = Nothing
            End Try
        End Function

        Private Sub mListCosCenter()
            Dim objCostCenters As New CostCenters.clsCostCenters
            Dim dsCostCenters As New DataSet
            Dim drRow As DataRow

            Try
                objCostCenters.UdlFileName = gstrBackOfficeUDLName
                objCostCenters.TravelAgencyID = gintTravelAgencyID
                objCostCenters.Code = ""
                objCostCenters.Name = ""

                dsCostCenters = objCostCenters.List

                drRow = dsCostCenters.Tables(0).NewRow
                drRow("ID") = 0
                drRow("Name") = "Ninguno"
                dsCostCenters.Tables(0).Rows.Add(drRow)

                With Me.cboListCostCenter
                    .DataSource = dsCostCenters.Tables(0)
                    .DisplayMember = "Name"
                    .ValueMember = "ID"
                End With

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objCostCenters = Nothing
            End Try
        End Sub

        Private Sub Search()

        End Sub

        Private Sub DeleteItem()

        End Sub

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                    Call gFirstitem(Me.grdListBudget)
                    Call EditItem()
                Case 1 'Anterior
                    Call gPrevItem(Me.grdListBudget)
                    Call EditItem()
                Case 2 'Siguiente
                    Call gNextItem(Me.grdListBudget, mintRowCount)
                    Call EditItem()
                Case 3 'Ultimo
                    Call gLastItem(Me.grdListBudget, mintRowCount)
                    Call EditItem()
                Case 4 ' Buscar
                    Call Search()
                Case 5 'Nuevo
                    Call NewItem()

                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                Case 6 'Editar
                    Call EditItem()

                    Me.TabDetailBudget.Enabled = True
                    Me.tabBudget.SelectedTab = Me.TabDetailBudget

                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                Case 7 'Grabar
                    Call SaveItem()

                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                Case 8 'Deshacer
                    Me.tabBudget.SelectedTab = Me.tabListBudget

                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                Case 9 'Borrar
                    Call DeleteItem()
                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub

#End Region

        Private Sub grdListBudgetYear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles grdListBudgetYear.Click
            Call ListBudgetYearGrilla()

            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)

            gTlbSaveToolBarState(Me.Name)
        End Sub



        Private Sub txtTotalValue_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtTotalValue.KeyPress
            Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
            KeyAscii = CShort(gSingleNumbers(KeyAscii))
            If KeyAscii = 0 Then
                e.Handled = True
            End If
        End Sub

        Private Sub optAnualBudget_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles optAnualBudget.CheckedChanged
            If Me.optAnualBudget.Checked = True Then
                Me.stpMonth.Enabled = False
            Else
                Me.stpMonth.Enabled = True
            End If
        End Sub

        Private Sub optMonthBudget_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles optMonthBudget.CheckedChanged
            If Me.optMonthBudget.Checked = True Then
                Me.stpMonth.Enabled = True
            Else
                Me.stpMonth.Enabled = False
            End If
        End Sub

        Private Sub txtTotalValue_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtTotalValue.LostFocus
            If IsNumeric(txtTotalValue.Text) Then
                txtTotalValue.Text = Format(CDec(txtTotalValue.Text), "###,###,###.00")
            End If
        End Sub

        Private Sub cmdAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAdd.Click
            Dim mdecMonthBudget As Decimal

            If Me.optAnualBudget.Checked = True Then
                If Len(txtTotalValue.Text) > 0 Then
                    mdecMonthBudget = txtTotalValue.Text / 12

                    Call LoadBudgetInToDataSet(mdecMonthBudget)
                Else
                    MsgBox("Debe ingresar el total Anual del Presupuesto")
                End If
            Else
                Me.grdListBudgetByMonth.Item(0, stpMonth.Value) = txtTotalValue.Text
            End If
        End Sub

        Private Sub txtAccountCode_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtAccountCode.LostFocus
            Dim objAccounts As New Accounts.clsAccounts

            Try
                With objAccounts
                    .UdlFileName = gstrBackOfficeUDLName
                    .TravelAgencyID = gintTravelAgencyID
                    .ID = 0
                    .AccountCode = Me.txtAccountCode.Text
                    .Name = ""
                    .Load()

                    If Not IsNothing(.Name) Then
                        mintAccountID = .ID

                        Me.lblAccountName.Text = .Name

                        If .CostCenter = False Then
                            Me.cboListCostCenter.SelectedValue = 0
                            Me.cboListCostCenter.Enabled = False
                        Else
                            Me.cboListCostCenter.SelectedValue = 0
                            Me.cboListCostCenter.Enabled = True
                        End If
                    Else
                        Call cmdSearch_Click(sender, e)
                    End If
                End With
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                objAccounts = Nothing
            End Try
        End Sub

        Private Sub cmdSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSearch.Click
            Dim objAccountSearch As New frmAccountsSearchCxP
            Dim objAccount As Accounts.clsAccounts

            objAccountSearch.ShowDialog()

            If objAccountSearch.OK = True Then
                objAccount = objAccountSearch.Account

                mintAccountID = objAccount.ID

                Me.txtAccountCode.Text = objAccount.AccountCode
                Me.lblAccountName.Text = objAccount.Name

                If objAccount.CostCenter = False Then
                    Me.cboListCostCenter.SelectedValue = 0
                    Me.cboListCostCenter.Enabled = False
                Else
                    Me.cboListCostCenter.SelectedValue = 0
                    Me.cboListCostCenter.Enabled = True
                End If
            End If

            objAccount = Nothing
            objAccountSearch = Nothing
        End Sub

        Private Sub LoadBudgetInToDataSet(ByVal decMonthBudgetValue As Decimal)
            Dim drDataRow As DataRow
            Dim mintMonth As Integer

            Call CreateDataSet()

            'adicionar registros al dataset 
            drDataRow = mdsBudget.Tables(0).NewRow
            drDataRow.Item("JanuaryValue") = decMonthBudgetValue
            drDataRow.Item("FebruaryValue") = decMonthBudgetValue
            drDataRow.Item("MarchValue") = decMonthBudgetValue
            drDataRow.Item("AprilValue") = decMonthBudgetValue
            drDataRow.Item("MayValue") = decMonthBudgetValue
            drDataRow.Item("JuneValue") = decMonthBudgetValue
            drDataRow.Item("JulyValue") = decMonthBudgetValue
            drDataRow.Item("AugustValue") = decMonthBudgetValue
            drDataRow.Item("SeptemberValue") = decMonthBudgetValue
            drDataRow.Item("OctoberValue") = decMonthBudgetValue
            drDataRow.Item("NovemberValue") = decMonthBudgetValue
            drDataRow.Item("DecemberValue") = decMonthBudgetValue

            mdsBudget.Tables(0).Rows.Add(drDataRow)

            Me.grdListBudgetByMonth.Refresh()
            Me.grdListBudgetByMonth.DataSource = mdsBudget.Tables(0)
            Me.grdListBudgetByMonth.TableStyles(0).MappingName = mdsBudget.Tables(0).TableName
            Me.grdListBudgetByMonth.TableStyles(0).GridColumnStyles(0).MappingName = 1
            Me.grdListBudgetByMonth.TableStyles(0).GridColumnStyles(1).MappingName = "JanuaryValue"
            Me.grdListBudgetByMonth.TableStyles(0).GridColumnStyles(2).MappingName = "FebruaryValue"
            Me.grdListBudgetByMonth.TableStyles(0).GridColumnStyles(3).MappingName = "MarchValue"
            Me.grdListBudgetByMonth.TableStyles(0).GridColumnStyles(4).MappingName = "AprilValue"
            Me.grdListBudgetByMonth.TableStyles(0).GridColumnStyles(5).MappingName = "MayValue"
            Me.grdListBudgetByMonth.TableStyles(0).GridColumnStyles(6).MappingName = "JuneValue"
            Me.grdListBudgetByMonth.TableStyles(0).GridColumnStyles(7).MappingName = "JulyValue"
            Me.grdListBudgetByMonth.TableStyles(0).GridColumnStyles(8).MappingName = "AugustValue"
            Me.grdListBudgetByMonth.TableStyles(0).GridColumnStyles(9).MappingName = "SeptemberValue"
            Me.grdListBudgetByMonth.TableStyles(0).GridColumnStyles(10).MappingName = "OctoberValue"
            Me.grdListBudgetByMonth.TableStyles(0).GridColumnStyles(11).MappingName = "NovemberValue"
            Me.grdListBudgetByMonth.TableStyles(0).GridColumnStyles(12).MappingName = "DecemberValue"

        End Sub

        Private Sub CreateDataSet()
            Dim dtDataTable As DataTable
            Dim dcDataColumn As DataColumn

            mdsBudget = Nothing
            mdsBudget = New DataSet

            dtDataTable = New DataTable("BudgetByMonth")

            dcDataColumn = New DataColumn("JanuaryValue", System.Type.GetType("System.Decimal"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("FebruaryValue", System.Type.GetType("System.Decimal"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("MarchValue", System.Type.GetType("System.Decimal"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("AprilValue", System.Type.GetType("System.Decimal"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("MayValue", System.Type.GetType("System.Decimal"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("JuneValue", System.Type.GetType("System.Decimal"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("JulyValue", System.Type.GetType("System.Decimal"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("AugustValue", System.Type.GetType("System.Decimal"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("SeptemberValue", System.Type.GetType("System.Decimal"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("OctoberValue", System.Type.GetType("System.Decimal"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("NovemberValue", System.Type.GetType("System.Decimal"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("DecemberValue", System.Type.GetType("System.Decimal"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            mdsBudget.Tables.Add(dtDataTable)
            dtDataTable = Nothing
            dcDataColumn = Nothing
        End Sub

        Private Sub grdListBudgetByMonth_CurrentCellChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles grdListBudgetByMonth.CurrentCellChanged
            If IsDBNull(Me.grdListBudgetByMonth.Item(grdListBudgetByMonth.CurrentCell.RowNumber, grdListBudgetByMonth.CurrentCell.ColumnNumber)) = False Then
                Me.txtTotalValue.Text = Me.grdListBudgetByMonth.Item(grdListBudgetByMonth.CurrentCell.RowNumber, grdListBudgetByMonth.CurrentCell.ColumnNumber)
                Me.txtTotalValue.Text = Format(Val(Me.txtTotalValue.Text), "###,###,###.00")
                stpMonth.Value = grdListBudgetByMonth.CurrentCell.ColumnNumber

            End If
        End Sub

        Private Sub cmdModify_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
            '''Me.grdListBudgetByMonth.Item(0, stpMonth.Value) = txtTotalValue.Text
        End Sub

        Private Sub grdListBudget_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles grdListBudget.DoubleClick
            Call EditItem()

            tabBudget.SelectedTab = Me.TabDetailBudget

            TabDetailBudget.Enabled = False

            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)

            gTlbSaveToolBarState(Me.Name)
        End Sub

        Private Sub txtAccountCode_KeyPress(sender As System.Object, e As System.Windows.Forms.KeyPressEventArgs) Handles txtAccountCode.KeyPress
            Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
            KeyAscii = CShort(gSingleNumbers(KeyAscii))
            If KeyAscii = 0 Then
                e.Handled = True
            End If



        End Sub
    End Class

End Namespace
