Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.IO

Namespace CXP_IO
    Public Class frmBillsSuppliers
        Inherits IntegraMenuUserC.ContainerUF
        'Inherits IntegraMenuUserC.IntegraForm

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
        Friend WithEvents tabListDetail As System.Windows.Forms.TabControl
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents tabList As System.Windows.Forms.TabPage
        Friend WithEvents tabDetail As System.Windows.Forms.TabPage
        Friend WithEvents grdList As System.Windows.Forms.DataGrid
        Friend WithEvents DataGridTableStyle3 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn10 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn11 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn12 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn13 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn14 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents lblCoin As System.Windows.Forms.Label
        Friend WithEvents cboListCoin As System.Windows.Forms.ComboBox
        Friend WithEvents lblBillNumber As System.Windows.Forms.Label
        Friend WithEvents txtBill As System.Windows.Forms.TextBox
        Friend WithEvents cmdSearch As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents lblSupplier As System.Windows.Forms.Label
        Friend WithEvents Label3 As System.Windows.Forms.Label
        Friend WithEvents txtTotalFactura As System.Windows.Forms.TextBox
        Friend WithEvents txtSupplierCode As System.Windows.Forms.TextBox
        Friend WithEvents lblSupplierName As System.Windows.Forms.Label
        Friend WithEvents GroupBox5 As System.Windows.Forms.GroupBox
        Friend WithEvents Label6 As System.Windows.Forms.Label
        Friend WithEvents txtTotalItems As System.Windows.Forms.TextBox
        Friend WithEvents cmdItems As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents grbProducts As System.Windows.Forms.GroupBox
        Friend WithEvents btnProducts As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtTotalProducts As System.Windows.Forms.TextBox
        Friend WithEvents TabView As System.Windows.Forms.TabPage
        Friend WithEvents grdCxP As System.Windows.Forms.DataGrid
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn4 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents cmdPrintInvoice As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents DataGridTextBoxColumn5 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn6 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents Label7 As System.Windows.Forms.Label
        Friend WithEvents dtpCxPDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents DataGridTextBoxColumn7 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents txtTRM As System.Windows.Forms.TextBox
        Friend WithEvents lblTRM As System.Windows.Forms.Label
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmBillsSuppliers))
            Me.tabListDetail = New System.Windows.Forms.TabControl()
            Me.tabList = New System.Windows.Forms.TabPage()
            Me.cmdPrintInvoice = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.grdList = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle3 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn10 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn11 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn12 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn13 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn14 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn5 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn6 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn7 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.tabDetail = New System.Windows.Forms.TabPage()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.GroupBox5 = New System.Windows.Forms.GroupBox()
            Me.txtTotalItems = New System.Windows.Forms.TextBox()
            Me.cmdItems = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.Label6 = New IntegraMenuUserC.uscLabel()
            Me.Label3 = New IntegraMenuUserC.uscLabel()
            Me.txtTotalFactura = New System.Windows.Forms.TextBox()
            Me.GroupBox2 = New System.Windows.Forms.GroupBox()
            Me.lblTRM = New IntegraMenuUserC.uscLabel()
            Me.txtTRM = New System.Windows.Forms.TextBox()
            Me.Label7 = New IntegraMenuUserC.uscLabel()
            Me.dtpCxPDate = New System.Windows.Forms.DateTimePicker()
            Me.lblSupplierName = New IntegraMenuUserC.uscLabel()
            Me.lblCoin = New IntegraMenuUserC.uscLabel()
            Me.cboListCoin = New System.Windows.Forms.ComboBox()
            Me.lblBillNumber = New IntegraMenuUserC.uscLabel()
            Me.txtBill = New System.Windows.Forms.TextBox()
            Me.txtSupplierCode = New System.Windows.Forms.TextBox()
            Me.cmdSearch = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.lblSupplier = New IntegraMenuUserC.uscLabel()
            Me.grbProducts = New System.Windows.Forms.GroupBox()
            Me.btnProducts = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.txtTotalProducts = New System.Windows.Forms.TextBox()
            Me.TabView = New System.Windows.Forms.TabPage()
            Me.grdCxP = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.tabListDetail.SuspendLayout()
            Me.tabList.SuspendLayout()
            CType(Me.grdList, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.tabDetail.SuspendLayout()
            Me.GroupBox1.SuspendLayout()
            Me.GroupBox5.SuspendLayout()
            Me.GroupBox2.SuspendLayout()
            Me.grbProducts.SuspendLayout()
            Me.TabView.SuspendLayout()
            CType(Me.grdCxP, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.SuspendLayout()
            '
            'imageList1
            '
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
            'tabListDetail
            '
            Me.tabListDetail.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.tabListDetail.Controls.Add(Me.tabList)
            Me.tabListDetail.Controls.Add(Me.tabDetail)
            Me.tabListDetail.Controls.Add(Me.TabView)
            Me.tabListDetail.Location = New System.Drawing.Point(0, 55)
            Me.tabListDetail.Multiline = True
            Me.tabListDetail.Name = "tabListDetail"
            Me.tabListDetail.SelectedIndex = 0
            Me.tabListDetail.Size = New System.Drawing.Size(699, 378)
            Me.tabListDetail.TabIndex = 0
            '
            'tabList
            '
            Me.tabList.Controls.Add(Me.cmdPrintInvoice)
            Me.tabList.Controls.Add(Me.grdList)
            Me.tabList.Location = New System.Drawing.Point(4, 22)
            Me.tabList.Name = "tabList"
            Me.tabList.Size = New System.Drawing.Size(691, 352)
            Me.tabList.TabIndex = 0
            Me.tabList.Text = "Lista"
            '
            'cmdPrintInvoice
            '
            Me.cmdPrintInvoice.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.cmdPrintInvoice.Image = CType(resources.GetObject("cmdPrintInvoice.Image"), System.Drawing.Image)
            Me.cmdPrintInvoice.Location = New System.Drawing.Point(653, 324)
            Me.cmdPrintInvoice.Name = "cmdPrintInvoice"
            Me.cmdPrintInvoice.Size = New System.Drawing.Size(32, 24)
            Me.cmdPrintInvoice.TabIndex = 2
            '
            'grdList
            '
            Me.grdList.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.grdList.DataMember = ""
            Me.grdList.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdList.Location = New System.Drawing.Point(3, 3)
            Me.grdList.Name = "grdList"
            Me.grdList.Size = New System.Drawing.Size(688, 315)
            Me.grdList.TabIndex = 0
            Me.grdList.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle3})
            '
            'DataGridTableStyle3
            '
            Me.DataGridTableStyle3.DataGrid = Me.grdList
            Me.DataGridTableStyle3.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn10, Me.DataGridTextBoxColumn11, Me.DataGridTextBoxColumn12, Me.DataGridTextBoxColumn13, Me.DataGridTextBoxColumn14, Me.DataGridTextBoxColumn5, Me.DataGridTextBoxColumn6, Me.DataGridTextBoxColumn7})
            Me.DataGridTableStyle3.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn10
            '
            Me.DataGridTextBoxColumn10.Format = ""
            Me.DataGridTextBoxColumn10.FormatInfo = Nothing
            Me.DataGridTextBoxColumn10.HeaderText = "ID"
            Me.DataGridTextBoxColumn10.Width = 0
            '
            'DataGridTextBoxColumn11
            '
            Me.DataGridTextBoxColumn11.Format = ""
            Me.DataGridTextBoxColumn11.FormatInfo = Nothing
            Me.DataGridTextBoxColumn11.HeaderText = "Proveedor"
            Me.DataGridTextBoxColumn11.Width = 150
            '
            'DataGridTextBoxColumn12
            '
            Me.DataGridTextBoxColumn12.Format = ""
            Me.DataGridTextBoxColumn12.FormatInfo = Nothing
            Me.DataGridTextBoxColumn12.HeaderText = "Numero de Factura"
            Me.DataGridTextBoxColumn12.Width = 75
            '
            'DataGridTextBoxColumn13
            '
            Me.DataGridTextBoxColumn13.Format = "###,###,###.##"
            Me.DataGridTextBoxColumn13.FormatInfo = Nothing
            Me.DataGridTextBoxColumn13.HeaderText = "Valor"
            Me.DataGridTextBoxColumn13.Width = 75
            '
            'DataGridTextBoxColumn14
            '
            Me.DataGridTextBoxColumn14.Format = ""
            Me.DataGridTextBoxColumn14.FormatInfo = Nothing
            Me.DataGridTextBoxColumn14.HeaderText = "Fecha"
            Me.DataGridTextBoxColumn14.Width = 75
            '
            'DataGridTextBoxColumn5
            '
            Me.DataGridTextBoxColumn5.Format = ""
            Me.DataGridTextBoxColumn5.FormatInfo = Nothing
            Me.DataGridTextBoxColumn5.NullText = ""
            Me.DataGridTextBoxColumn5.Width = 0
            '
            'DataGridTextBoxColumn6
            '
            Me.DataGridTextBoxColumn6.Format = ""
            Me.DataGridTextBoxColumn6.FormatInfo = Nothing
            Me.DataGridTextBoxColumn6.HeaderText = "Estado"
            Me.DataGridTextBoxColumn6.Width = 75
            '
            'DataGridTextBoxColumn7
            '
            Me.DataGridTextBoxColumn7.Format = ""
            Me.DataGridTextBoxColumn7.FormatInfo = Nothing
            Me.DataGridTextBoxColumn7.Width = 0
            '
            'tabDetail
            '
            Me.tabDetail.Controls.Add(Me.GroupBox1)
            Me.tabDetail.Location = New System.Drawing.Point(4, 22)
            Me.tabDetail.Name = "tabDetail"
            Me.tabDetail.Size = New System.Drawing.Size(691, 352)
            Me.tabDetail.TabIndex = 1
            Me.tabDetail.Text = "Detalle"
            '
            'GroupBox1
            '
            Me.GroupBox1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.GroupBox1.Controls.Add(Me.GroupBox5)
            Me.GroupBox1.Controls.Add(Me.Label3)
            Me.GroupBox1.Controls.Add(Me.txtTotalFactura)
            Me.GroupBox1.Controls.Add(Me.GroupBox2)
            Me.GroupBox1.Controls.Add(Me.grbProducts)
            Me.GroupBox1.Location = New System.Drawing.Point(5, 4)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(683, 345)
            Me.GroupBox1.TabIndex = 0
            Me.GroupBox1.TabStop = False
            '
            'GroupBox5
            '
            Me.GroupBox5.Controls.Add(Me.txtTotalItems)
            Me.GroupBox5.Controls.Add(Me.cmdItems)
            Me.GroupBox5.Controls.Add(Me.Label6)
            Me.GroupBox5.Location = New System.Drawing.Point(8, 126)
            Me.GroupBox5.Name = "GroupBox5"
            Me.GroupBox5.Size = New System.Drawing.Size(448, 42)
            Me.GroupBox5.TabIndex = 1
            Me.GroupBox5.TabStop = False
            Me.GroupBox5.Text = "Items"
            '
            'txtTotalItems
            '
            Me.txtTotalItems.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.txtTotalItems.Enabled = False
            Me.txtTotalItems.Location = New System.Drawing.Point(273, 15)
            Me.txtTotalItems.Name = "txtTotalItems"
            Me.txtTotalItems.Size = New System.Drawing.Size(160, 20)
            Me.txtTotalItems.TabIndex = 6
            Me.txtTotalItems.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'cmdItems
            '
            Me.cmdItems.Location = New System.Drawing.Point(41, 13)
            Me.cmdItems.Name = "cmdItems"
            Me.cmdItems.Size = New System.Drawing.Size(119, 23)
            Me.cmdItems.TabIndex = 6
            Me.cmdItems.Text = "Ventas"
            '
            'Label6
            '
            Me.Label6.AutoSize = True
            Me.Label6.Location = New System.Drawing.Point(188, 18)
            Me.Label6.Name = "Label6"
            Me.Label6.Size = New System.Drawing.Size(62, 13)
            Me.Label6.TabIndex = 66
            Me.Label6.Text = "Total Items:"
            '
            'Label3
            '
            Me.Label3.AutoSize = True
            Me.Label3.Location = New System.Drawing.Point(196, 235)
            Me.Label3.Name = "Label3"
            Me.Label3.Size = New System.Drawing.Size(73, 13)
            Me.Label3.TabIndex = 75
            Me.Label3.Text = "Total Factura:"
            '
            'txtTotalFactura
            '
            Me.txtTotalFactura.Enabled = False
            Me.txtTotalFactura.Location = New System.Drawing.Point(281, 232)
            Me.txtTotalFactura.Name = "txtTotalFactura"
            Me.txtTotalFactura.Size = New System.Drawing.Size(160, 20)
            Me.txtTotalFactura.TabIndex = 3
            Me.txtTotalFactura.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'GroupBox2
            '
            Me.GroupBox2.Controls.Add(Me.lblTRM)
            Me.GroupBox2.Controls.Add(Me.txtTRM)
            Me.GroupBox2.Controls.Add(Me.Label7)
            Me.GroupBox2.Controls.Add(Me.dtpCxPDate)
            Me.GroupBox2.Controls.Add(Me.lblSupplierName)
            Me.GroupBox2.Controls.Add(Me.lblCoin)
            Me.GroupBox2.Controls.Add(Me.cboListCoin)
            Me.GroupBox2.Controls.Add(Me.lblBillNumber)
            Me.GroupBox2.Controls.Add(Me.txtBill)
            Me.GroupBox2.Controls.Add(Me.txtSupplierCode)
            Me.GroupBox2.Controls.Add(Me.cmdSearch)
            Me.GroupBox2.Controls.Add(Me.lblSupplier)
            Me.GroupBox2.Location = New System.Drawing.Point(8, 13)
            Me.GroupBox2.Name = "GroupBox2"
            Me.GroupBox2.Size = New System.Drawing.Size(448, 112)
            Me.GroupBox2.TabIndex = 0
            Me.GroupBox2.TabStop = False
            '
            'lblTRM
            '
            Me.lblTRM.Location = New System.Drawing.Point(272, 71)
            Me.lblTRM.Name = "lblTRM"
            Me.lblTRM.Size = New System.Drawing.Size(48, 16)
            Me.lblTRM.TabIndex = 95
            Me.lblTRM.Text = "TRM:"
            '
            'txtTRM
            '
            Me.txtTRM.Enabled = False
            Me.txtTRM.Location = New System.Drawing.Point(320, 68)
            Me.txtTRM.Name = "txtTRM"
            Me.txtTRM.Size = New System.Drawing.Size(96, 20)
            Me.txtTRM.TabIndex = 94
            Me.txtTRM.Text = "1"
            '
            'Label7
            '
            Me.Label7.AutoSize = True
            Me.Label7.ImeMode = System.Windows.Forms.ImeMode.NoControl
            Me.Label7.Location = New System.Drawing.Point(272, 20)
            Me.Label7.Name = "Label7"
            Me.Label7.Size = New System.Drawing.Size(40, 13)
            Me.Label7.TabIndex = 93
            Me.Label7.Text = "Fecha:"
            Me.Label7.TextAlign = System.Drawing.ContentAlignment.TopCenter
            '
            'dtpCxPDate
            '
            Me.dtpCxPDate.CustomFormat = "dd/MM/yyyy"
            Me.dtpCxPDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpCxPDate.Location = New System.Drawing.Point(320, 16)
            Me.dtpCxPDate.Name = "dtpCxPDate"
            Me.dtpCxPDate.Size = New System.Drawing.Size(96, 20)
            Me.dtpCxPDate.TabIndex = 2
            Me.dtpCxPDate.Value = New Date(2005, 3, 2, 0, 0, 0, 0)
            '
            'lblSupplierName
            '
            Me.lblSupplierName.AutoSize = True
            Me.lblSupplierName.Location = New System.Drawing.Point(160, 48)
            Me.lblSupplierName.Name = "lblSupplierName"
            Me.lblSupplierName.Size = New System.Drawing.Size(0, 13)
            Me.lblSupplierName.TabIndex = 22
            '
            'lblCoin
            '
            Me.lblCoin.AutoSize = True
            Me.lblCoin.Location = New System.Drawing.Point(8, 71)
            Me.lblCoin.Name = "lblCoin"
            Me.lblCoin.Size = New System.Drawing.Size(46, 13)
            Me.lblCoin.TabIndex = 20
            Me.lblCoin.Text = "Moneda"
            '
            'cboListCoin
            '
            Me.cboListCoin.Location = New System.Drawing.Point(72, 68)
            Me.cboListCoin.Name = "cboListCoin"
            Me.cboListCoin.Size = New System.Drawing.Size(64, 21)
            Me.cboListCoin.TabIndex = 5
            '
            'lblBillNumber
            '
            Me.lblBillNumber.AutoSize = True
            Me.lblBillNumber.Location = New System.Drawing.Point(8, 20)
            Me.lblBillNumber.Name = "lblBillNumber"
            Me.lblBillNumber.Size = New System.Drawing.Size(63, 13)
            Me.lblBillNumber.TabIndex = 19
            Me.lblBillNumber.Text = "No Factura:"
            '
            'txtBill
            '
            Me.txtBill.Location = New System.Drawing.Point(72, 16)
            Me.txtBill.Name = "txtBill"
            Me.txtBill.Size = New System.Drawing.Size(136, 20)
            Me.txtBill.TabIndex = 1
            '
            'txtSupplierCode
            '
            Me.txtSupplierCode.Location = New System.Drawing.Point(72, 42)
            Me.txtSupplierCode.Name = "txtSupplierCode"
            Me.txtSupplierCode.Size = New System.Drawing.Size(40, 20)
            Me.txtSupplierCode.TabIndex = 3
            '
            'cmdSearch
            '
            Me.cmdSearch.Location = New System.Drawing.Point(112, 41)
            Me.cmdSearch.Name = "cmdSearch"
            Me.cmdSearch.Size = New System.Drawing.Size(24, 23)
            Me.cmdSearch.TabIndex = 4
            Me.cmdSearch.Text = "..."
            '
            'lblSupplier
            '
            Me.lblSupplier.AutoSize = True
            Me.lblSupplier.Location = New System.Drawing.Point(8, 47)
            Me.lblSupplier.Name = "lblSupplier"
            Me.lblSupplier.Size = New System.Drawing.Size(59, 13)
            Me.lblSupplier.TabIndex = 14
            Me.lblSupplier.Text = "Proveedor:"
            '
            'grbProducts
            '
            Me.grbProducts.Controls.Add(Me.btnProducts)
            Me.grbProducts.Controls.Add(Me.Label2)
            Me.grbProducts.Controls.Add(Me.txtTotalProducts)
            Me.grbProducts.Location = New System.Drawing.Point(8, 174)
            Me.grbProducts.Name = "grbProducts"
            Me.grbProducts.Size = New System.Drawing.Size(448, 48)
            Me.grbProducts.TabIndex = 2
            Me.grbProducts.TabStop = False
            Me.grbProducts.Text = "Productos"
            '
            'btnProducts
            '
            Me.btnProducts.Location = New System.Drawing.Point(41, 16)
            Me.btnProducts.Name = "btnProducts"
            Me.btnProducts.Size = New System.Drawing.Size(119, 23)
            Me.btnProducts.TabIndex = 7
            Me.btnProducts.Text = "Otros Productos"
            '
            'Label2
            '
            Me.Label2.AutoSize = True
            Me.Label2.Location = New System.Drawing.Point(188, 21)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(85, 13)
            Me.Label2.TabIndex = 66
            Me.Label2.Text = "Total Productos:"
            '
            'txtTotalProducts
            '
            Me.txtTotalProducts.Enabled = False
            Me.txtTotalProducts.Location = New System.Drawing.Point(273, 18)
            Me.txtTotalProducts.Name = "txtTotalProducts"
            Me.txtTotalProducts.Size = New System.Drawing.Size(160, 20)
            Me.txtTotalProducts.TabIndex = 8
            Me.txtTotalProducts.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'TabView
            '
            Me.TabView.Controls.Add(Me.grdCxP)
            Me.TabView.Location = New System.Drawing.Point(4, 22)
            Me.TabView.Name = "TabView"
            Me.TabView.Size = New System.Drawing.Size(691, 352)
            Me.TabView.TabIndex = 2
            Me.TabView.Text = "Consulta"
            '
            'grdCxP
            '
            Me.grdCxP.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.grdCxP.DataMember = ""
            Me.grdCxP.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdCxP.Location = New System.Drawing.Point(3, 3)
            Me.grdCxP.Name = "grdCxP"
            Me.grdCxP.ReadOnly = True
            Me.grdCxP.Size = New System.Drawing.Size(685, 346)
            Me.grdCxP.TabIndex = 1
            Me.grdCxP.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
            '
            'DataGridTableStyle1
            '
            Me.DataGridTableStyle1.DataGrid = Me.grdCxP
            Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3, Me.DataGridTextBoxColumn4})
            Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn1
            '
            Me.DataGridTextBoxColumn1.Format = ""
            Me.DataGridTextBoxColumn1.FormatInfo = Nothing
            Me.DataGridTextBoxColumn1.HeaderText = "Cuenta"
            Me.DataGridTextBoxColumn1.Width = 75
            '
            'DataGridTextBoxColumn2
            '
            Me.DataGridTextBoxColumn2.Format = ""
            Me.DataGridTextBoxColumn2.FormatInfo = Nothing
            Me.DataGridTextBoxColumn2.HeaderText = "Detalle"
            Me.DataGridTextBoxColumn2.Width = 200
            '
            'DataGridTextBoxColumn3
            '
            Me.DataGridTextBoxColumn3.Format = ""
            Me.DataGridTextBoxColumn3.FormatInfo = Nothing
            Me.DataGridTextBoxColumn3.HeaderText = "Tipo"
            Me.DataGridTextBoxColumn3.Width = 30
            '
            'DataGridTextBoxColumn4
            '
            Me.DataGridTextBoxColumn4.Format = "###,###,###,###.00"
            Me.DataGridTextBoxColumn4.FormatInfo = Nothing
            Me.DataGridTextBoxColumn4.HeaderText = "Valor"
            Me.DataGridTextBoxColumn4.Width = 150
            '
            'frmBillsSuppliers
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.ClientSize = New System.Drawing.Size(699, 432)
            Me.Controls.Add(Me.tabListDetail)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.Name = "frmBillsSuppliers"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.Manual
            Me.Text = "Facturas de Proveedor"
            Me.Controls.SetChildIndex(Me.tabListDetail, 0)
            Me.tabListDetail.ResumeLayout(False)
            Me.tabList.ResumeLayout(False)
            CType(Me.grdList, System.ComponentModel.ISupportInitialize).EndInit()
            Me.tabDetail.ResumeLayout(False)
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            Me.GroupBox5.ResumeLayout(False)
            Me.GroupBox5.PerformLayout()
            Me.GroupBox2.ResumeLayout(False)
            Me.GroupBox2.PerformLayout()
            Me.grbProducts.ResumeLayout(False)
            Me.grbProducts.PerformLayout()
            Me.TabView.ResumeLayout(False)
            CType(Me.grdCxP, System.ComponentModel.ISupportInitialize).EndInit()
            Me.ResumeLayout(False)

        End Sub

#End Region

#Region "Variables"
        Private mintThirdPartyID As Integer
        Private mintSupplierID As Integer
        Private mintRowCount As Integer
        Private mintAccountDocument As Integer = 6
        Private mdsSettlement As New DataSet
        Private mdsSupplierPayment As DataSet
        Private mdsTaxesItems As DataSet
        Private mdsManualTaxesItems As DataSet
        Private dsPaymentMethods As DataSet
        Private mdecTotalProducts As Decimal
        Private mdecTotalItems As Decimal
        Private mdecValueToPay As Decimal
        Private mdecRemainningPayment As Decimal
        Private mdecTotalImpuestos As Decimal
        Private dtDepositsApplied As DataTable
        Private LocalCoin() As Boolean

        Private mintInvoiceSupplierID As Integer
        Dim dsInvoiceSupplier As DataSet
        Dim dsBillsSuppliers As DataSet
        Dim MontoLetras As String
        Dim dsInvoice As DataSet
        Dim objParameters As Collection
#End Region

        Private Sub frmBillsSuppliers_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)

            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            Call mListCoins()

            dtpCxPDate.Value = Now

            Call gTlbSaveToolBarState(Me.Name)

            Me.tabDetail.Enabled = False
            Me.TabView.Enabled = False

            Call mListCXP()

            Call CreateSettlements()
        End Sub

        Private Sub CreateSettlements()
            Dim objCxPSettlement As New CXP.clsCreateDataset
            mdsSettlement = objCxPSettlement.SettlementsDataset
            objCxPSettlement = Nothing
        End Sub

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                    Call gFirstitem(Me.grdList)
                    Call EditItem()
                Case 1 'Anterior
                    Call gPrevItem(Me.grdList)
                    Call EditItem()
                Case 2 'Siguiente
                    Call gNextItem(Me.grdList, mintRowCount)
                    Call EditItem()
                Case 3 'Ultimo
                    Call gLastItem(Me.grdList, mintRowCount)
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
                    Me.tabListDetail.SelectedTab = Me.TabView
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

                    Me.txtSupplierCode.Enabled = False

                    Me.tabDetail.Enabled = False
                    Me.TabView.Enabled = False
                    Me.tabList.Enabled = True
                    Me.tabListDetail.SelectedTab = Me.tabList
                Case 9 'Delete
                    Call DeleteItem()
                Case 10 'Salir
                    Me.Close()
            End Select
        End Sub

        Private Sub mListCXP()
            Dim objBillsSuppliers As CXP.clsCXP
            Try
                objBillsSuppliers = New CXP.clsCXP

                With objBillsSuppliers
                    .UdlFileName = gstrBackOfficeUDLName
                    .ThirdPartyID = 0
                    .InvoiceNumber = ""
                    .TravelAgencyBranchID = gintTravelAgencyBranchID

                    dsBillsSuppliers = .List
                End With

                mintRowCount = dsBillsSuppliers.Tables(0).Rows.Count - 1

                Me.grdList.DataSource = dsBillsSuppliers.Tables(0)
                Me.grdList.TableStyles(0).MappingName = dsBillsSuppliers.Tables(0).TableName
                Me.grdList.TableStyles(0).GridColumnStyles(0).MappingName = "Id"
                Me.grdList.TableStyles(0).GridColumnStyles(1).MappingName = "SupplierName"
                Me.grdList.TableStyles(0).GridColumnStyles(2).MappingName = "InvoiceNumber"
                Me.grdList.TableStyles(0).GridColumnStyles(3).MappingName = "InvoiceValue"
                Me.grdList.TableStyles(0).GridColumnStyles(4).MappingName = "InvoiceDate"
                Me.grdList.TableStyles(0).GridColumnStyles(5).MappingName = "DocStateID"
                Me.grdList.TableStyles(0).GridColumnStyles(6).MappingName = "StateName"
                Me.grdList.TableStyles(0).GridColumnStyles(7).MappingName = "CoinIATACode"

            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                objBillsSuppliers = Nothing
            End Try
        End Sub

        Private Sub Search()
            If Me.tabListDetail.SelectedTab Is Me.tabList Then
                Dim frmSearchInvoice As New frmSearchSupplierInvoice
                frmSearchInvoice.ShowDialog()
                If frmSearchInvoice.SearchOk Then
                    If Not frmSearchInvoice.dsInvoice Is Nothing Then
                        dsInvoice = frmSearchInvoice.dsInvoice
                        mintRowCount = dsInvoice.Tables(0).Rows.Count - 1
                        frmSearchInvoice = Nothing
                        PopulateInvoiceList(dsInvoice.Tables(0))

                    Else
                        MessageBox.Show("No se encontraron facturas con los criterios seleccionados", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    End If
                End If
            End If
        End Sub

        Private Sub PopulateInvoiceList(ByVal dtInvoice As DataTable)
            Me.grdList.DataSource = dtInvoice
            With grdList.TableStyles(0)
                .MappingName = dsInvoice.Tables(0).TableName
                .GridColumnStyles(0).MappingName = "Id"
                .GridColumnStyles(1).MappingName = "SupplierName"
                .GridColumnStyles(2).MappingName = "InvoiceNumber"
                .GridColumnStyles(3).MappingName = "InvoiceValue"
                .GridColumnStyles(4).MappingName = "InvoiceDate"
                .GridColumnStyles(5).MappingName = "DocStateID"
                .GridColumnStyles(6).MappingName = "StateName"
                .GridColumnStyles(7).MappingName = "CoinIATACode"
            End With
        End Sub

        Private Sub NewItem()
            Me.tabListDetail.SelectedTab = Me.tabDetail
            Me.tabDetail.Enabled = True


            Call CreateDataSetSupplierPayment()
            Call CreateDataSetTaxesItems()
            Call CreateDataSetManualTaxesItems()

            Me.txtSupplierCode.Text = ""
            Me.txtTotalItems.Text = "0.0000"
            Me.txtTotalProducts.Text = "0.0000"
            Me.txtTotalFactura.Text = "0.0000"
            Me.txtBill.Text = ""
            mintSupplierID = 0
            mdecTotalProducts = 0
            mdecTotalItems = 0
            Me.lblSupplierName.Text = ""
            Me.txtSupplierCode.Enabled = True

            Call Totalice()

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
            Dim objBillsSuppliers As CXP.clsCXP
            Dim dsBillsSuppliers As DataSet

            Me.tabDetail.Enabled = False
            Me.tabList.Enabled = False
            Me.TabView.Enabled = True
            Me.tabListDetail.SelectedTab = Me.TabView

            Try
                objBillsSuppliers = New CXP.clsCXP

                With objBillsSuppliers
                    .UdlFileName = gstrBackOfficeUDLName
                    .InvoiceNumber = grdList.Item(grdList.CurrentCell.RowNumber, 2)
                    .TravelAgencyBranchID = gintTravelAgencyBranchID

                    dsBillsSuppliers = .Load
                End With

                mintRowCount = dsBillsSuppliers.Tables(0).Rows.Count - 1


                If dsBillsSuppliers.Tables.Count > 0 Then
                    If dsBillsSuppliers.Tables(0).Rows.Count > 0 Then
                        Me.grdCxP.DataSource = dsBillsSuppliers.Tables(0)
                        Me.grdCxP.TableStyles(0).MappingName = dsBillsSuppliers.Tables(0).TableName
                        Me.grdCxP.TableStyles(0).GridColumnStyles(0).MappingName = "AccountCode"
                        Me.grdCxP.TableStyles(0).GridColumnStyles(1).MappingName = "Detail"
                        Me.grdCxP.TableStyles(0).GridColumnStyles(2).MappingName = "MovementType"
                        Me.grdCxP.TableStyles(0).GridColumnStyles(3).MappingName = "Value"
                    End If
                End If

            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                objBillsSuppliers = Nothing
            End Try
        End Sub

        Private Sub SaveItem()
            Dim objCXP As New CXP.clsCXP
            Dim intIndex As Integer
            Dim dsTemp As DataSet
            Dim objRow As DataRow


            Try
                If mValidate() = True Then
                    Call LoadDeposits()

                    If Not ValidateDeposits() Then
                        Dim result As Windows.Forms.DialogResult
                        result = MessageBox.Show("Desea continuar el Proceso de generacion de factura", "Cuentas Por Pagar", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                        If result = DialogResult.No Then Exit Sub
                    End If

                    With objCXP
                        .UdlFileName = gstrBackOfficeUDLName
                        .CoinIATACode = Me.cboListCoin.Text
                        .InvoiceNumber = Me.txtBill.Text
                        .ThirdPartyID = mintThirdPartyID
                        .CompanyID = gintCompanyID
                        .SupplierPayment = mdsSupplierPayment
                        .Date = dtpCxPDate.Value
                        .TotalAmount = CType(Me.txtTotalFactura.Text, Decimal)
                        .TravelAgencyBranchID = gintTravelAgencyBranchID
                        .TravelAgencyID = gintTravelAgencyID
                        .Taxes = mdsTaxesItems
                        .Settlements = mdsSettlement
                        .AppliedDeposits = dtDepositsApplied
                        .ManualTaxes = mdsManualTaxesItems
                        .TRM = Me.txtTRM.Text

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

                    Call mListCXP()

                    Me.tabDetail.Enabled = False
                    Me.tabListDetail.SelectedTab = Me.tabList

                    objCXP = Nothing
                End If
            Catch ex As Exception
                MessageBox.Show("No puede utilizar ese numero de factura, ya existe ese numero", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub mUpdateDataSetManualTaxes(ByVal intInvoiceID As Integer)
            Dim intindex As Integer

            For intindex = 0 To mdsManualTaxesItems.Tables(0).Rows.Count - 1
                mdsManualTaxesItems.Tables(0).Rows(intindex).Item("TotalValue") = Me.txtTotalFactura
            Next
        End Sub

        Public Function LoadDeposits() As DataSet
            Dim objCxP As New CXP.clsPaymentForSupplier

            objCxP.UdlFileName = gstrBackOfficeUDLName
            objCxP.ThirdPartyID = mintThirdPartyID
            dsPaymentMethods = objCxP.LoadPaymentCharacteristics

            objCxP = Nothing
        End Function

        Private Function ValidateDeposits() As Boolean
            Dim result As Windows.Forms.DialogResult
            Dim ofrmDeposits As frmCxPDeposits
            Const CASH As Integer = 2

            If dsPaymentMethods.Tables(0).Rows.Count > 0 Then
                result = MessageBox.Show("El proveedor posee depósitos, desea aplicarlos a la factura Actual?", "Depósitos", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                If (result = DialogResult.Yes) Then
                    ofrmDeposits = New frmCxPDeposits
                    ofrmDeposits.TotalCashValue = Me.txtTotalFactura.Text
                    ofrmDeposits.dsDeposits = dsPaymentMethods
                    ofrmDeposits.ShowDialog()
                    If ofrmDeposits.OK Then
                        dtDepositsApplied = ofrmDeposits.dtDepositsApplied
                    End If
                    Return True
                Else 'No aplicar
                    Return True
                End If
            Else
                Return True
            End If

        End Function

        Private Sub CreateDataSetSupplierPayment()
            Dim dtDataTable As DataTable
            Dim dcDataColumn As DataColumn

            mdsSupplierPayment = Nothing
            mdsSupplierPayment = New DataSet

            dtDataTable = New DataTable("SupplierPayment")

            dcDataColumn = New DataColumn("Id", System.Type.GetType("System.Int32"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("InvoiceId", System.Type.GetType("System.Int32"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("InvoiceDetailID", System.Type.GetType("System.Int32"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("SupplierID", System.Type.GetType("System.Int32"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("SubProductID", System.Type.GetType("System.Int32"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("FareWithTaxes", System.Type.GetType("System.Decimal"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("Fare", System.Type.GetType("System.Decimal"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("Description", System.Type.GetType("System.String"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            'Sandra R. 02032005
            dcDataColumn = New DataColumn("InvoiceNumber", System.Type.GetType("System.String"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("CustomerName", System.Type.GetType("System.String"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            'Sandra R. 02032005

            mdsSupplierPayment.Tables.Add(dtDataTable)
            dtDataTable = Nothing
            dcDataColumn = Nothing
        End Sub

        Private Sub CreateDataSetTaxesItems()
            Dim dtDataTable As DataTable
            Dim dcDataColumn As DataColumn

            mdsTaxesItems = Nothing
            mdsTaxesItems = New DataSet

            dtDataTable = New DataTable("TaxesItems")

            dcDataColumn = New DataColumn("TaxID", System.Type.GetType("System.Int32"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("Valor", System.Type.GetType("System.Decimal"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("SignTax", System.Type.GetType("System.String"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("NameTax", System.Type.GetType("System.String"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("SubProductID", System.Type.GetType("System.Int32"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("FileDetailsId", System.Type.GetType("System.Int32"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("InvoiceId", System.Type.GetType("System.Int32"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            mdsTaxesItems.Tables.Add(dtDataTable)
            dtDataTable = Nothing
            dcDataColumn = Nothing
        End Sub

        Private Sub CreateDataSetManualTaxesItems()
            Dim dtDataTable As DataTable
            Dim dcDataColumn As DataColumn

            mdsManualTaxesItems = Nothing
            mdsManualTaxesItems = New DataSet

            dtDataTable = New DataTable("TaxesItems")

            dcDataColumn = New DataColumn("TotalValue", System.Type.GetType("System.Decimal"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("Base", System.Type.GetType("System.Decimal"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("Percentage", System.Type.GetType("System.Decimal"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("TaxValue", System.Type.GetType("System.Decimal"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("InvoiceID", System.Type.GetType("System.Int32"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            mdsManualTaxesItems.Tables.Add(dtDataTable)
            dtDataTable = Nothing
            dcDataColumn = Nothing
        End Sub

        Private Function mValidate() As Boolean
            mValidate = True

            If Me.cboListCoin.SelectedIndex = 1 Then
                If Me.txtTRM.Text = "" Then
                    MessageBox.Show("Por Favor Digite la TRM!", "Cuentas Por Pagar", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    Me.txtTRM.Focus()
                    mValidate = False
                    Exit Function
                End If
            End If
            If Me.cboListCoin.SelectedIndex = 1 Then
                If Me.txtTRM.Text = 0 Then
                    MessageBox.Show("La TRM no puede ser cero!", "Cuentas Por Pagar", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Me.txtTRM.Focus()
                    mValidate = False
                    Exit Function
                End If
            End If

            If Len(Me.txtBill.Text) = 0 Then
                MessageBox.Show("Por Favor digite el numero de la factura!", "Cuentas por Pagar", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                mValidate = False
                Exit Function
            End If

            If Me.cboListCoin.SelectedText Is Nothing Then
                MessageBox.Show("Por Favor seleccione la moneda de la factura!", "Cuentas por Pagar", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                mValidate = False
                Exit Function
            End If

            If Len(Me.txtSupplierCode.Text) = 0 Then
                MessageBox.Show("Por Favor selecione el proveedor!", "Cuentas por Pagar", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                mValidate = False
                Exit Function
            End If

            If mintSupplierID = 0 Then
                MessageBox.Show("Por Favor selecione el proveedor!", "Cuentas por Pagar", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                mValidate = False
                Exit Function
            End If

            If Len(txtTotalFactura.Text) = 0 Then
                MessageBox.Show("Por Favor Ingrese los items o productos de la factura!", "Cuentas por Pagar", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                mValidate = False
                Exit Function
            ElseIf CType(txtTotalFactura.Text, Decimal) <= 0 Then
                MessageBox.Show("El Total de la Factura debe ser diferente de 0!", "Cuentas por Pagar", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                mValidate = False
                Exit Function
            End If

            If Len(Me.txtBill.Text) > 0 Then
                Dim objBillsSuppliers As CXP.clsCXP
                Dim dsBillsSuppliers As DataSet

                Try
                    objBillsSuppliers = New CXP.clsCXP

                    With objBillsSuppliers
                        .UdlFileName = gstrBackOfficeUDLName
                        .ThirdPartyID = 0
                        .InvoiceNumber = Trim(Me.txtBill.Text)
                        .TravelAgencyBranchID = gintTravelAgencyBranchID

                        dsBillsSuppliers = .List
                    End With

                    If Not IsNothing(dsBillsSuppliers) Then
                        If dsBillsSuppliers.Tables.Count > 0 Then
                            If dsBillsSuppliers.Tables(0).Rows.Count > 0 Then
                                MessageBox.Show("Numero de factura ya ingresado en el sistema!", "Cuentas por Pagar", MessageBoxButtons.OK, MessageBoxIcon.Error)
                                mValidate = False
                                Exit Function
                            End If
                        End If
                    End If
                Catch ex As Exception
                    MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Finally
                    objBillsSuppliers = Nothing
                End Try
            End If

        End Function

        Private Sub DeleteItem()
            Dim Result As Windows.Forms.DialogResult
            Dim State As Integer
            Dim mstrInvoiceNumber As String


            If Not IsNothing(Me.grdList.CurrentCell) And Me.grdList.VisibleRowCount > 0 Then
                State = grdList.Item(grdList.CurrentCell.RowNumber, 5)

                ''If State = 1 And NotMovements(grdList.Item(grdList.CurrentCell.RowNumber, 2)) = True Then
                If State = 1 Then
                    Result = MessageBox.Show("Se dispone a anular la Cuenta por Pagar Actual" & vbNewLine _
                    & "Este proceso no se puede deshacer, Desea Continuar?", "Cuentas Por Pagar", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
                    If Result = DialogResult.Yes Then
                        mintInvoiceSupplierID = grdList.Item(grdList.CurrentCell.RowNumber, 0)
                        mstrInvoiceNumber = grdList.Item(grdList.CurrentCell.RowNumber, 2)
                        CancelInvoice(mintInvoiceSupplierID, mstrInvoiceNumber)
                    End If
                    'Else
                    '   MessageBox.Show("No puede anular una Cuenta por Pagar que no se encuentre activa" & Chr(13) & _
                    '                  "O bien esta ya se encuentra cancelada, o se le han efectuado abonos", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
            End If

        End Sub

        Private Function NotMovements(ByVal InvoiceNumber As String) As Boolean
            Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation

            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.SPName = "sp_ListInvoiceBalance"
            objParameters = New Collection
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

            AddParameter("@intTravelAgyBranchID", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)
            AddParameter("@intThridPartyTypeID", DbType.Int32, 2, ParameterDirection.Input)
            AddParameter("@strInvoiceNumber", DbType.String, InvoiceNumber, ParameterDirection.Input)
            AddParameter("@intCustomerType", DbType.Int32, 2, ParameterDirection.Input)

            If objDatabase.ExecuteSP(objParameters) Then
                If objDatabase.Dataset.Tables(2).Rows(0).ItemArray(2) = 0 Or objDatabase.Dataset.Tables(2).Rows(0).ItemArray(3) > 0 Then
                    Return False
                Else
                    Return True
                End If

            End If
        End Function

        Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
            Dim oParam = New SqlClient.SqlParameter

            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)
        End Function

        Private Sub CancelInvoice(ByVal InvoiceId As Integer, _
                                  ByVal InvoiceNumber As String)
            Dim oInvoiceSupplier As New CXP.clsCXP
            Dim Result As Windows.Forms.DialogResult
            Dim ds As DataSet

            oInvoiceSupplier.InvoiceNumber = InvoiceNumber
            oInvoiceSupplier.ID = InvoiceId
            oInvoiceSupplier.UdlFileName = gstrBackOfficeUDLName

            Try
                If oInvoiceSupplier.Cancel() Then
                    MessageBox.Show("Cuenta por Pagar Anulada", "Cuentas Por Pagar", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    oInvoiceSupplier.InvoiceNumber = grdList.Item(grdList.CurrentCell.RowNumber, 2)
                    oInvoiceSupplier.TravelAgencyBranchID = gintTravelAgencyBranchID
                    ds = oInvoiceSupplier.List
                    PopulateInvoiceList(ds.Tables(0), ds)
                Else
                    MessageBox.Show("Imposible Anular Cuenta por Pagar, ya tiene pagos realizados ", "Cuentas por Pagar", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
            Catch ex As Exception
                MessageBox.Show("Imposible Anular Cuenta por Pagar", "Cuentas Por Pagar", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try
        End Sub

        Private Sub PopulateInvoiceList(ByVal dtInvoice As DataTable, _
                                        ByVal dsInvoice As DataSet)

            Me.grdList.DataSource = dtInvoice
            With grdList.TableStyles(0)
                .MappingName = dsInvoice.Tables(0).TableName
                .GridColumnStyles(0).MappingName = "Id"
                .GridColumnStyles(1).MappingName = "SupplierName"
                .GridColumnStyles(2).MappingName = "InvoiceNumber"
                .GridColumnStyles(3).MappingName = "InvoiceValue"
                .GridColumnStyles(4).MappingName = "InvoiceDate"
            End With
        End Sub

        Private Sub mListCoins()
            Dim objDb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
            Dim drCoin As SqlClient.SqlDataReader
            Dim i As Integer

            objDb.UDLFile = System.Environment.SystemDirectory & "/databasesConnections/" & gstrBackOfficeUDLName
            objDb.SPName = "sp_list_Coins"
            objDb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataReader
            Try
                If objDb.ExecuteSP() Then
                    drCoin = objDb.SqlDataReader
                    Do While drCoin.Read
                        cboListCoin.Items.Add(drCoin("IATACODE"))
                        ReDim Preserve LocalCoin(i)
                        LocalCoin(i) = drCoin("islocal")
                        i += 1
                    Loop
                    objDb = Nothing

                    For i = 0 To LocalCoin.GetUpperBound(0)
                        If LocalCoin(i) = True Then
                            cboListCoin.SelectedIndex = i
                        End If
                    Next

                Else
                    MessageBox.Show("Imposible Traer listado de Monedas", "Listado Monedas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
            Catch ex As Exception
                MessageBox.Show("Imposible Traer listado de Monedas", "Listado Monedas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try
        End Sub

        Private Sub btnConcepts_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnProducts.Click
            Call AddProducts()
            Call TotalToPay()

            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)

            Call gTlbSaveToolBarState(Me.Name)
        End Sub

        Private Sub AddProducts()
            If mintThirdPartyID > 0 Then
                Dim objNewForm As New frmCxPSettlementProducts

                mdsSettlement.Tables(0).Clear()

                objNewForm.ThirdPartyDocument = Me.txtBill.Text
                objNewForm.ThirdPartyID = mintThirdPartyID
                objNewForm.AccountingDocumentID = mintAccountDocument
                objNewForm.Items = mdsSupplierPayment
                objNewForm.TaxesItems = mdsTaxesItems
                objNewForm.ContabDataset = mdsSettlement
                objNewForm.ManualTaxesItems = mdsManualTaxesItems

                objNewForm.ShowDialog()

                If objNewForm.OK = True Then
                    mdsSupplierPayment = objNewForm.Items
                    mdsSettlement = objNewForm.ContabDataset
                    mdsTaxesItems = objNewForm.TaxesItems
                    mdsManualTaxesItems = objNewForm.ManualTaxesItems

                    If objNewForm.txtDebitos.Text > 0 Then
                        mdecTotalProducts = objNewForm.TotalCxP
                    End If

                    Me.txtTotalProducts.Text = Format(CType(objNewForm.txtTotal.Text, String), "###,###,###.00")
                    objNewForm = Nothing
                End If
            Else
                MsgBox("¡Debe seleccionar un Proveedor!")
            End If
            Totalice()
        End Sub

        Private Sub Totalice()
            mdecValueToPay = mdecTotalItems + mdecTotalProducts

            Me.txtTotalProducts.Text = Format(mdecTotalProducts, "###,###,###.0000")
            Me.txtTotalItems.Text = Format(mdecTotalItems, "###,###,###.0000")
            Me.txtTotalFactura.Text = Format(mdecValueToPay, "###,###,###.0000")
        End Sub

        Private Sub TotalToPay()
            mdecValueToPay = mdecTotalItems + mdecTotalProducts
            mdecRemainningPayment = mdecValueToPay - mdecTotalItems
        End Sub

        Private Sub txtSupplierCode_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSupplierCode.LostFocus
            Dim objSupplier As New Suppliers.clsSuppliers

            Try
                If Len(Me.txtSupplierCode.Text) > 0 Then
                    With objSupplier
                        .UdlFileName = gstrBackOfficeUDLName
                        .AmadeusIataCode = Me.txtSupplierCode.Text
                        .LoadIataCode()

                        If .ID > 0 Then
                            Me.lblSupplierName.Text = .ThirdParty.FirstName
                            mintSupplierID = .ID
                            mintThirdPartyID = .ThirdPartyID
                        Else
                            Call cmdSearch_Click(sender, e)
                        End If
                    End With
                Else
                    Call cmdSearch_Click(sender, e)
                End If
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub cmdSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSearch.Click
            Dim objfrmSearchCustomer As New frmCustomerSearch
            objfrmSearchCustomer.SearchName = "Proveedores"
            objfrmSearchCustomer.ThirdPartyTypeID = 2
            objfrmSearchCustomer.LastName = False
            objfrmSearchCustomer.ShowDialog()

            If objfrmSearchCustomer.OK = True Then
                mintSupplierID = objfrmSearchCustomer.SupplierID
                mintThirdPartyID = objfrmSearchCustomer.Supplier.ThirdPartyID
                Me.lblSupplierName.Text = objfrmSearchCustomer.ThirdPartyName
                Me.txtSupplierCode.Text = objfrmSearchCustomer.Supplier.AmadeusIataCode

                objfrmSearchCustomer = Nothing
            End If
        End Sub

        Private Sub cmdItems_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdItems.Click
            Call AddItems()
            Call TotalToPay()
        End Sub

        Private Sub AddItems()
            If mintThirdPartyID > 0 Then
                Dim objNewForm As New frmCXPItems

                mdsSupplierPayment.Tables(0).Clear()
                mdsTaxesItems.Tables(0).Clear()

                objNewForm.SupplierID = mintSupplierID
                objNewForm.Items = mdsSupplierPayment
                objNewForm.TaxesItems = mdsTaxesItems
                objNewForm.ShowDialog()

                If objNewForm.OK = True Then
                    mdsSupplierPayment = objNewForm.Items
                    mdecTotalItems = objNewForm.Total
                    mdsTaxesItems = objNewForm.TaxesItems
                    objNewForm = Nothing
                    Me.txtTotalItems.Text = Format(mdecTotalItems, "###,###,##0.0000")
                End If
            Else
                MsgBox("¡Debe seleccionar un Proveedor!")
            End If
            Totalice()
        End Sub

        Private Sub cmdPrintInvoice_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdPrintInvoice.Click
            Dim enResult As Windows.Forms.DialogResult
            Dim ofrmPrintInvoice As frmPrintSupllierInvoiceRange
            Dim invoiceId As Integer
            Dim InvoiceNumber As String
            Dim dr() As DataRow
            Dim DocId As Integer
            Dim decMonto As Decimal
            Dim strCoin As String
            Dim strSupplierName As String

            If grdList.VisibleRowCount > 0 Then
                ' enResult = MessageBox.Show("Desea imprimir un rango de facturas de Proveedor?" & vbNewLine & _
                '  "En caso contrario se imprimira la factura actual", "Impresion Facturas de Proveedor", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

                ' If enResult = DialogResult.Yes Then 'Rango de Facturas
                '      ofrmPrintInvoice = New frmPrintSupllierInvoiceRange
                '     ofrmPrintInvoice.ShowDialog()
                '    If ofrmPrintInvoice.Ok Then
                '   PrintInvoice(ofrmPrintInvoice.InitialNumber, ofrmPrintInvoice.EndNumber)
                'End If
                'Else  'Factura Especifica
                If Not IsNothing(grdList.CurrentCell) Then
                    strSupplierName = grdList.Item(grdList.CurrentCell.RowNumber, 1)
                    InvoiceNumber = grdList.Item(grdList.CurrentCell.RowNumber, 2)
                    decMonto = grdList.Item(grdList.CurrentCell.RowNumber, 3)
                    strCoin = grdList.Item(grdList.CurrentCell.RowNumber, 7)
                    dr = dsBillsSuppliers.Tables(0).Select("InvoiceNumber='" & InvoiceNumber & "'")
                    MontoLetras = ValorLetras(decMonto, strCoin)

                    If dr.GetLength(0) > 0 Then
                        invoiceId = dr(0).Item("Id")
                        PrintItemInvoice(InvoiceNumber, MontoLetras, strSupplierName)
                    End If
                Else
                    MessageBox.Show("No se encontro una factura seleccionada", "Impresion Facturas", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
                End If
                'End If
            End If
        End Sub

        Private Function PrintItemInvoice(ByVal InvoiceID As String, ByVal Monto As String, ByVal SupplierName As String)
            Dim rptReport As New Integra_Report.Integra_report.ReportDocument
            Dim oCrParam As New CrystalDecisions.Shared.ParameterField

            'application.LocalUserAppDataPath
            Try
                rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\CxP\rptSupplierInvoiceReport.rpt")
                rptReport.SetDatabaseLogon(gstrDBUser, gstrDBPassword, gstrDBServerName, gstrDBName)

                rptReport.Refresh()
                rptReport.SetParameterValue("InvoiceNumber", InvoiceID)
                rptReport.SetParameterValue("SupplierName", SupplierName)
                rptReport.SetParameterValue("MontoLetras", Monto)
            Catch ex As Exception
                MessageBox.Show("Imposible Generar Reporte", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try

            Dim objfrmReportView As frmReportView
            objfrmReportView = New frmReportView
            objfrmReportView.MdiParent = Me.MdiParent
            objfrmReportView.Source = rptReport
            'objfrmReportView.crvReportView.RefreshReport()
            objfrmReportView.Show()
        End Function

        Private Function PrintInvoice(ByVal InitialInvoiceNumber As String, ByVal EndInvoiceNumber As String)

            Dim rptReport As New Integra_Report.Integra_report.ReportDocument
            Dim oCrParam As New CrystalDecisions.Shared.ParameterField

            Try
                rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\CxP\rptSupplierInvoiceGroupReport.rpt")
                rptReport.SetDatabaseLogon(gstrDBUser, gstrDBPassword, gstrDBServerName, gstrDBName)
                rptReport.SetParameterValue("InitialInvoiceNumber", InitialInvoiceNumber)
                rptReport.SetParameterValue("EndInvoiceNumber", EndInvoiceNumber)
                rptReport.SetParameterValue("TravelAgencyBranchID", gintTravelAgencyBranchID)
            Catch ex As Exception
                MessageBox.Show("Imposible Generar Reporte", "Factura de Proveedor", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try


            Dim objfrmReportView As frmReportView
            objfrmReportView = New frmReportView
            objfrmReportView.MdiParent = Me.MdiParent
            objfrmReportView.Source = rptReport

            'objfrmReportView.crvReportView.RefreshReport()
            objfrmReportView.Show()
            'objfrmReportView.crvReportView.RefreshReport()
        End Function

        Private Sub GroupBox1_Enter(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GroupBox1.Enter

        End Sub

        Private Sub cboListCoin_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboListCoin.SelectedIndexChanged
            If Me.cboListCoin.SelectedIndex = 1 Then
                Me.txtTRM.Enabled = True
                Me.txtTRM.Text = ""
                Me.txtTRM.Focus()
            Else
                Me.txtTRM.Enabled = False
                Me.txtTRM.Text = "1"
            End If

        End Sub
    End Class
End Namespace

