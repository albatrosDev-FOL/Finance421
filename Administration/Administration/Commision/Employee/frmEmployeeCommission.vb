Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Administration
    Public Class frmEmployeeCommission
        Inherits IntegraMenuUserC.ucIntegraBase
        Public Event Desechar(ByVal TagID As Integer)
#Region " Código generado por el Diseñador de Windows Forms "

        Public Sub New()
            MyBase.New()

            'El Diseñador de Windows Forms requiere esta llamada.
            InitializeComponent()

            'Agregar cualquier inicialización después de la llamada a InitializeComponent()

        End Sub

        'Form reemplaza a Dispose para limpiar la lista de componentes.
        Protected Overloads Overrides Sub Dispose(ByVal disposing As Boolean)
            If disposing Then
                If Not (components Is Nothing) Then
                    components.Dispose()
                End If
            End If
            MyBase.Dispose(disposing)
        End Sub

        'Requerido por el Diseñador de Windows Forms
        Private components As System.ComponentModel.IContainer

        'NOTA: el Diseñador de Windows Forms requiere el siguiente procedimiento
        'Puede modificarse utilizando el Diseñador de Windows Forms. 
        'No lo modifique con el editor de código.
        Friend WithEvents TabListStockSpecial As System.Windows.Forms.TabPage
        Friend WithEvents TabDetailStockSpecial As System.Windows.Forms.TabPage
        Friend WithEvents TabSpecialStock As System.Windows.Forms.TabControl
        Friend WithEvents grdListCommisionEmployee As System.Windows.Forms.DataGrid
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn7 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn8 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn9 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn10 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents rdbnTiqueteador As System.Windows.Forms.RadioButton
        Friend WithEvents rdbtnVendedor As System.Windows.Forms.RadioButton
        Friend WithEvents lblEmployed As IntegraMenuUserC.uscLabel
        Friend WithEvents txtEmployed As System.Windows.Forms.TextBox
        Friend WithEvents btnFindEmployed As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents grdProveedores As System.Windows.Forms.DataGrid
        Friend WithEvents grpSubProducto As System.Windows.Forms.GroupBox
        Friend WithEvents grpProveedores As System.Windows.Forms.GroupBox
        Friend WithEvents cmdAsignaProvIncentivo As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdQuitaProvIncentivo As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents lblIncentivo As IntegraMenuUserC.uscLabel
        Friend WithEvents txtIncentivo As System.Windows.Forms.TextBox
        Friend WithEvents ChkAsignarTodos As System.Windows.Forms.CheckBox
        Friend WithEvents DataGridTableStyle2 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn4 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn5 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents grdProveedoresAsociados As System.Windows.Forms.DataGrid
        Friend WithEvents grdSubProductosAsociados As System.Windows.Forms.DataGrid
        Friend WithEvents grdSubProductos As System.Windows.Forms.DataGrid
        Friend WithEvents DataGridTableStyle3 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn6 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn11 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn12 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTableStyle4 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn13 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn14 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn15 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn16 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn17 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTableStyle5 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn18 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn19 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents grpPrincipal As System.Windows.Forms.GroupBox
        Friend WithEvents grpEmpleado As System.Windows.Forms.GroupBox
        Friend WithEvents DataGridTextBoxColumn20 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents cmdQuitaSubProdIncentivo As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdAsignaSubProdIncentivo As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdAsignaTodoProvIncentivo As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdQuitaTodoProvIncentivo As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdQuitaTodoSubProdIncentivo As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdAsignaTodoSubProdIncentivo As IntegraMenuUserC.uscIntegraBoton
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmEmployeeCommission))
        Me.TabSpecialStock = New System.Windows.Forms.TabControl()
        Me.TabListStockSpecial = New System.Windows.Forms.TabPage()
        Me.grdListCommisionEmployee = New System.Windows.Forms.DataGrid()
        Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
        Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn10 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn7 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn8 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn9 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn20 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.TabDetailStockSpecial = New System.Windows.Forms.TabPage()
        Me.grpPrincipal = New System.Windows.Forms.GroupBox()
        Me.grpSubProducto = New System.Windows.Forms.GroupBox()
        Me.lblIncentivo = New IntegraMenuUserC.uscLabel()
        Me.txtIncentivo = New System.Windows.Forms.TextBox()
        Me.cmdQuitaTodoSubProdIncentivo = New IntegraMenuUserC.uscIntegraBoton()
        Me.cmdAsignaTodoSubProdIncentivo = New IntegraMenuUserC.uscIntegraBoton()
        Me.grdSubProductosAsociados = New System.Windows.Forms.DataGrid()
        Me.DataGridTableStyle4 = New System.Windows.Forms.DataGridTableStyle()
        Me.DataGridTextBoxColumn13 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn14 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn15 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn16 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.grdSubProductos = New System.Windows.Forms.DataGrid()
        Me.DataGridTableStyle3 = New System.Windows.Forms.DataGridTableStyle()
        Me.DataGridTextBoxColumn6 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn11 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn12 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn17 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.cmdQuitaSubProdIncentivo = New IntegraMenuUserC.uscIntegraBoton()
        Me.cmdAsignaSubProdIncentivo = New IntegraMenuUserC.uscIntegraBoton()
        Me.grpProveedores = New System.Windows.Forms.GroupBox()
        Me.cmdQuitaTodoProvIncentivo = New IntegraMenuUserC.uscIntegraBoton()
        Me.cmdAsignaTodoProvIncentivo = New IntegraMenuUserC.uscIntegraBoton()
        Me.grdProveedoresAsociados = New System.Windows.Forms.DataGrid()
        Me.DataGridTableStyle5 = New System.Windows.Forms.DataGridTableStyle()
        Me.DataGridTextBoxColumn18 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn19 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.grdProveedores = New System.Windows.Forms.DataGrid()
        Me.DataGridTableStyle2 = New System.Windows.Forms.DataGridTableStyle()
        Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn5 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.cmdQuitaProvIncentivo = New IntegraMenuUserC.uscIntegraBoton()
        Me.cmdAsignaProvIncentivo = New IntegraMenuUserC.uscIntegraBoton()
        Me.grpEmpleado = New System.Windows.Forms.GroupBox()
        Me.ChkAsignarTodos = New System.Windows.Forms.CheckBox()
        Me.rdbnTiqueteador = New System.Windows.Forms.RadioButton()
        Me.rdbtnVendedor = New System.Windows.Forms.RadioButton()
        Me.lblEmployed = New IntegraMenuUserC.uscLabel()
        Me.txtEmployed = New System.Windows.Forms.TextBox()
        Me.btnFindEmployed = New IntegraMenuUserC.uscIntegraBoton()
        Me.TabSpecialStock.SuspendLayout
        Me.TabListStockSpecial.SuspendLayout
        CType(Me.grdListCommisionEmployee,System.ComponentModel.ISupportInitialize).BeginInit
        Me.TabDetailStockSpecial.SuspendLayout
        Me.grpPrincipal.SuspendLayout
        Me.grpSubProducto.SuspendLayout
        CType(Me.grdSubProductosAsociados,System.ComponentModel.ISupportInitialize).BeginInit
        CType(Me.grdSubProductos,System.ComponentModel.ISupportInitialize).BeginInit
        Me.grpProveedores.SuspendLayout
        CType(Me.grdProveedoresAsociados,System.ComponentModel.ISupportInitialize).BeginInit
        CType(Me.grdProveedores,System.ComponentModel.ISupportInitialize).BeginInit
        Me.grpEmpleado.SuspendLayout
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
        'TabSpecialStock
        '
        Me.TabSpecialStock.Controls.Add(Me.TabListStockSpecial)
        Me.TabSpecialStock.Controls.Add(Me.TabDetailStockSpecial)
        Me.TabSpecialStock.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TabSpecialStock.Location = New System.Drawing.Point(0, 59)
        Me.TabSpecialStock.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.TabSpecialStock.Name = "TabSpecialStock"
        Me.TabSpecialStock.SelectedIndex = 0
        Me.TabSpecialStock.Size = New System.Drawing.Size(4097, 1933)
        Me.TabSpecialStock.TabIndex = 0
        '
        'TabListStockSpecial
        '
        Me.TabListStockSpecial.Controls.Add(Me.grdListCommisionEmployee)
        Me.TabListStockSpecial.Location = New System.Drawing.Point(8, 40)
        Me.TabListStockSpecial.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.TabListStockSpecial.Name = "TabListStockSpecial"
        Me.TabListStockSpecial.Size = New System.Drawing.Size(4081, 1885)
        Me.TabListStockSpecial.TabIndex = 0
        Me.TabListStockSpecial.Text = "Lista"
        '
        'grdListCommisionEmployee
        '
        Me.grdListCommisionEmployee.DataMember = ""
        Me.grdListCommisionEmployee.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grdListCommisionEmployee.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.grdListCommisionEmployee.Location = New System.Drawing.Point(0, 0)
        Me.grdListCommisionEmployee.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.grdListCommisionEmployee.Name = "grdListCommisionEmployee"
        Me.grdListCommisionEmployee.ReadOnly = true
        Me.grdListCommisionEmployee.Size = New System.Drawing.Size(4081, 1885)
        Me.grdListCommisionEmployee.TabIndex = 1
        Me.grdListCommisionEmployee.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
        '
        'DataGridTableStyle1
        '
        Me.DataGridTableStyle1.DataGrid = Me.grdListCommisionEmployee
        Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn10, Me.DataGridTextBoxColumn7, Me.DataGridTextBoxColumn8, Me.DataGridTextBoxColumn9, Me.DataGridTextBoxColumn3, Me.DataGridTextBoxColumn20})
        Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
        '
        'DataGridTextBoxColumn1
        '
        Me.DataGridTextBoxColumn1.Format = ""
        Me.DataGridTextBoxColumn1.FormatInfo = Nothing
        Me.DataGridTextBoxColumn1.HeaderText = "Id"
        Me.DataGridTextBoxColumn1.MappingName = "ID"
        Me.DataGridTextBoxColumn1.ReadOnly = true
        Me.DataGridTextBoxColumn1.Width = 150
        '
        'DataGridTextBoxColumn2
        '
        Me.DataGridTextBoxColumn2.Format = ""
        Me.DataGridTextBoxColumn2.FormatInfo = Nothing
        Me.DataGridTextBoxColumn2.HeaderText = "Nombre"
        Me.DataGridTextBoxColumn2.MappingName = "EmployeeName"
        Me.DataGridTextBoxColumn2.ReadOnly = true
        Me.DataGridTextBoxColumn2.Width = 250
        '
        'DataGridTextBoxColumn10
        '
        Me.DataGridTextBoxColumn10.Format = ""
        Me.DataGridTextBoxColumn10.FormatInfo = Nothing
        Me.DataGridTextBoxColumn10.HeaderText = "Tipo Empleado"
        Me.DataGridTextBoxColumn10.MappingName = "EmployeeTypeName"
        Me.DataGridTextBoxColumn10.ReadOnly = true
        Me.DataGridTextBoxColumn10.Width = 75
        '
        'DataGridTextBoxColumn7
        '
        Me.DataGridTextBoxColumn7.Format = ""
        Me.DataGridTextBoxColumn7.FormatInfo = Nothing
        Me.DataGridTextBoxColumn7.HeaderText = "Incentivos"
        Me.DataGridTextBoxColumn7.MappingName = "Percentage"
        Me.DataGridTextBoxColumn7.ReadOnly = true
        Me.DataGridTextBoxColumn7.Width = 150
        '
        'DataGridTextBoxColumn8
        '
        Me.DataGridTextBoxColumn8.Format = ""
        Me.DataGridTextBoxColumn8.FormatInfo = Nothing
        Me.DataGridTextBoxColumn8.HeaderText = "Sub-Producto"
        Me.DataGridTextBoxColumn8.MappingName = "SubProductName"
        Me.DataGridTextBoxColumn8.ReadOnly = true
        Me.DataGridTextBoxColumn8.Width = 150
        '
        'DataGridTextBoxColumn9
        '
        Me.DataGridTextBoxColumn9.Format = ""
        Me.DataGridTextBoxColumn9.FormatInfo = Nothing
        Me.DataGridTextBoxColumn9.HeaderText = "Proveedor"
        Me.DataGridTextBoxColumn9.MappingName = "SupplierName"
        Me.DataGridTextBoxColumn9.ReadOnly = true
        Me.DataGridTextBoxColumn9.Width = 75
        '
        'DataGridTextBoxColumn3
        '
        Me.DataGridTextBoxColumn3.Format = ""
        Me.DataGridTextBoxColumn3.FormatInfo = Nothing
        Me.DataGridTextBoxColumn3.HeaderText = "idEmpleado"
        Me.DataGridTextBoxColumn3.MappingName = "idEmpleado"
        Me.DataGridTextBoxColumn3.ReadOnly = true
        Me.DataGridTextBoxColumn3.Width = 0
        '
        'DataGridTextBoxColumn20
        '
        Me.DataGridTextBoxColumn20.Format = ""
        Me.DataGridTextBoxColumn20.FormatInfo = Nothing
        Me.DataGridTextBoxColumn20.HeaderText = "IdTipoEmpleado"
        Me.DataGridTextBoxColumn20.Width = 0
        '
        'TabDetailStockSpecial
        '
        Me.TabDetailStockSpecial.Controls.Add(Me.grpPrincipal)
        Me.TabDetailStockSpecial.Location = New System.Drawing.Point(8, 40)
        Me.TabDetailStockSpecial.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.TabDetailStockSpecial.Name = "TabDetailStockSpecial"
        Me.TabDetailStockSpecial.Size = New System.Drawing.Size(4081, 1885)
        Me.TabDetailStockSpecial.TabIndex = 1
        Me.TabDetailStockSpecial.Text = "Detalle"
        '
        'grpPrincipal
        '
        Me.grpPrincipal.Controls.Add(Me.grpSubProducto)
        Me.grpPrincipal.Controls.Add(Me.grpProveedores)
        Me.grpPrincipal.Controls.Add(Me.grpEmpleado)
        Me.grpPrincipal.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grpPrincipal.Location = New System.Drawing.Point(0, 0)
        Me.grpPrincipal.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.grpPrincipal.Name = "grpPrincipal"
        Me.grpPrincipal.Padding = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.grpPrincipal.Size = New System.Drawing.Size(4081, 1885)
        Me.grpPrincipal.TabIndex = 0
        Me.grpPrincipal.TabStop = false
        '
        'grpSubProducto
        '
        Me.grpSubProducto.Controls.Add(Me.lblIncentivo)
        Me.grpSubProducto.Controls.Add(Me.txtIncentivo)
        Me.grpSubProducto.Controls.Add(Me.cmdQuitaTodoSubProdIncentivo)
        Me.grpSubProducto.Controls.Add(Me.cmdAsignaTodoSubProdIncentivo)
        Me.grpSubProducto.Controls.Add(Me.grdSubProductosAsociados)
        Me.grpSubProducto.Controls.Add(Me.grdSubProductos)
        Me.grpSubProducto.Controls.Add(Me.cmdQuitaSubProdIncentivo)
        Me.grpSubProducto.Controls.Add(Me.cmdAsignaSubProdIncentivo)
        Me.grpSubProducto.Dock = System.Windows.Forms.DockStyle.Top
        Me.grpSubProducto.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.grpSubProducto.Location = New System.Drawing.Point(7, 623)
        Me.grpSubProducto.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.grpSubProducto.Name = "grpSubProducto"
        Me.grpSubProducto.Padding = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.grpSubProducto.Size = New System.Drawing.Size(4067, 492)
        Me.grpSubProducto.TabIndex = 1
        Me.grpSubProducto.TabStop = false
        Me.grpSubProducto.Text = "SubProductos"
        '
        'lblIncentivo
        '
        Me.lblIncentivo.AutoSize = true
        Me.lblIncentivo.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.lblIncentivo.Location = New System.Drawing.Point(869, 56)
        Me.lblIncentivo.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.lblIncentivo.Name = "lblIncentivo"
        Me.lblIncentivo.Size = New System.Drawing.Size(108, 26)
        Me.lblIncentivo.TabIndex = 0
        Me.lblIncentivo.Text = "Incentivo"
        '
        'txtIncentivo
        '
        Me.txtIncentivo.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.txtIncentivo.Location = New System.Drawing.Point(1018, 50)
        Me.txtIncentivo.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.txtIncentivo.Name = "txtIncentivo"
        Me.txtIncentivo.Size = New System.Drawing.Size(134, 32)
        Me.txtIncentivo.TabIndex = 1
        '
        'cmdQuitaTodoSubProdIncentivo
        '
        Me.cmdQuitaTodoSubProdIncentivo.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.cmdQuitaTodoSubProdIncentivo.Location = New System.Drawing.Point(793, 338)
        Me.cmdQuitaTodoSubProdIncentivo.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.cmdQuitaTodoSubProdIncentivo.Name = "cmdQuitaTodoSubProdIncentivo"
        Me.cmdQuitaTodoSubProdIncentivo.Size = New System.Drawing.Size(69, 46)
        Me.cmdQuitaTodoSubProdIncentivo.TabIndex = 48
        Me.cmdQuitaTodoSubProdIncentivo.Text = "<<"
        '
        'cmdAsignaTodoSubProdIncentivo
        '
        Me.cmdAsignaTodoSubProdIncentivo.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.cmdAsignaTodoSubProdIncentivo.Location = New System.Drawing.Point(793, 194)
        Me.cmdAsignaTodoSubProdIncentivo.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.cmdAsignaTodoSubProdIncentivo.Name = "cmdAsignaTodoSubProdIncentivo"
        Me.cmdAsignaTodoSubProdIncentivo.Size = New System.Drawing.Size(69, 46)
        Me.cmdAsignaTodoSubProdIncentivo.TabIndex = 47
        Me.cmdAsignaTodoSubProdIncentivo.Text = ">>"
        '
        'grdSubProductosAsociados
        '
        Me.grdSubProductosAsociados.CaptionText = "SubProductos asociados"
        Me.grdSubProductosAsociados.DataMember = ""
        Me.grdSubProductosAsociados.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.grdSubProductosAsociados.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.grdSubProductosAsociados.Location = New System.Drawing.Point(875, 100)
        Me.grdSubProductosAsociados.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.grdSubProductosAsociados.Name = "grdSubProductosAsociados"
        Me.grdSubProductosAsociados.Size = New System.Drawing.Size(745, 368)
        Me.grdSubProductosAsociados.TabIndex = 3
        Me.grdSubProductosAsociados.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle4})
        '
        'DataGridTableStyle4
        '
        Me.DataGridTableStyle4.DataGrid = Me.grdSubProductosAsociados
        Me.DataGridTableStyle4.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn13, Me.DataGridTextBoxColumn14, Me.DataGridTextBoxColumn15, Me.DataGridTextBoxColumn16})
        Me.DataGridTableStyle4.HeaderForeColor = System.Drawing.SystemColors.ControlText
        '
        'DataGridTextBoxColumn13
        '
        Me.DataGridTextBoxColumn13.Format = ""
        Me.DataGridTextBoxColumn13.FormatInfo = Nothing
        Me.DataGridTextBoxColumn13.HeaderText = "SupplierId"
        Me.DataGridTextBoxColumn13.ReadOnly = true
        Me.DataGridTextBoxColumn13.Width = 0
        '
        'DataGridTextBoxColumn14
        '
        Me.DataGridTextBoxColumn14.Format = ""
        Me.DataGridTextBoxColumn14.FormatInfo = Nothing
        Me.DataGridTextBoxColumn14.HeaderText = "SubProductID"
        Me.DataGridTextBoxColumn14.ReadOnly = true
        Me.DataGridTextBoxColumn14.Width = 0
        '
        'DataGridTextBoxColumn15
        '
        Me.DataGridTextBoxColumn15.Format = ""
        Me.DataGridTextBoxColumn15.FormatInfo = Nothing
        Me.DataGridTextBoxColumn15.HeaderText = "SubProducto y Proveedor"
        Me.DataGridTextBoxColumn15.ReadOnly = true
        Me.DataGridTextBoxColumn15.Width = 420
        '
        'DataGridTextBoxColumn16
        '
        Me.DataGridTextBoxColumn16.Alignment = System.Windows.Forms.HorizontalAlignment.Right
        Me.DataGridTextBoxColumn16.Format = ""
        Me.DataGridTextBoxColumn16.FormatInfo = Nothing
        Me.DataGridTextBoxColumn16.HeaderText = "%"
        Me.DataGridTextBoxColumn16.ReadOnly = true
        Me.DataGridTextBoxColumn16.Width = 50
        '
        'grdSubProductos
        '
        Me.grdSubProductos.CaptionText = "SubProductos"
        Me.grdSubProductos.DataMember = ""
        Me.grdSubProductos.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.grdSubProductos.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.grdSubProductos.Location = New System.Drawing.Point(35, 100)
        Me.grdSubProductos.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.grdSubProductos.Name = "grdSubProductos"
        Me.grdSubProductos.Size = New System.Drawing.Size(745, 368)
        Me.grdSubProductos.TabIndex = 2
        Me.grdSubProductos.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle3})
        '
        'DataGridTableStyle3
        '
        Me.DataGridTableStyle3.DataGrid = Me.grdSubProductos
        Me.DataGridTableStyle3.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn6, Me.DataGridTextBoxColumn11, Me.DataGridTextBoxColumn12, Me.DataGridTextBoxColumn17})
        Me.DataGridTableStyle3.HeaderForeColor = System.Drawing.SystemColors.ControlText
        '
        'DataGridTextBoxColumn6
        '
        Me.DataGridTextBoxColumn6.Format = ""
        Me.DataGridTextBoxColumn6.FormatInfo = Nothing
        Me.DataGridTextBoxColumn6.HeaderText = "SupplierId"
        Me.DataGridTextBoxColumn6.ReadOnly = true
        Me.DataGridTextBoxColumn6.Width = 0
        '
        'DataGridTextBoxColumn11
        '
        Me.DataGridTextBoxColumn11.Format = ""
        Me.DataGridTextBoxColumn11.FormatInfo = Nothing
        Me.DataGridTextBoxColumn11.HeaderText = "SubProductID"
        Me.DataGridTextBoxColumn11.ReadOnly = true
        Me.DataGridTextBoxColumn11.Width = 0
        '
        'DataGridTextBoxColumn12
        '
        Me.DataGridTextBoxColumn12.Format = ""
        Me.DataGridTextBoxColumn12.FormatInfo = Nothing
        Me.DataGridTextBoxColumn12.HeaderText = "SubProducto y Proveedor"
        Me.DataGridTextBoxColumn12.ReadOnly = true
        Me.DataGridTextBoxColumn12.Width = 500
        '
        'DataGridTextBoxColumn17
        '
        Me.DataGridTextBoxColumn17.Format = ""
        Me.DataGridTextBoxColumn17.FormatInfo = Nothing
        Me.DataGridTextBoxColumn17.HeaderText = "%"
        Me.DataGridTextBoxColumn17.ReadOnly = true
        Me.DataGridTextBoxColumn17.Width = 0
        '
        'cmdQuitaSubProdIncentivo
        '
        Me.cmdQuitaSubProdIncentivo.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.cmdQuitaSubProdIncentivo.Location = New System.Drawing.Point(793, 274)
        Me.cmdQuitaSubProdIncentivo.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.cmdQuitaSubProdIncentivo.Name = "cmdQuitaSubProdIncentivo"
        Me.cmdQuitaSubProdIncentivo.Size = New System.Drawing.Size(69, 46)
        Me.cmdQuitaSubProdIncentivo.TabIndex = 44
        Me.cmdQuitaSubProdIncentivo.Text = "<"
        '
        'cmdAsignaSubProdIncentivo
        '
        Me.cmdAsignaSubProdIncentivo.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.cmdAsignaSubProdIncentivo.Location = New System.Drawing.Point(793, 130)
        Me.cmdAsignaSubProdIncentivo.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.cmdAsignaSubProdIncentivo.Name = "cmdAsignaSubProdIncentivo"
        Me.cmdAsignaSubProdIncentivo.Size = New System.Drawing.Size(69, 46)
        Me.cmdAsignaSubProdIncentivo.TabIndex = 43
        Me.cmdAsignaSubProdIncentivo.Text = ">"
        '
        'grpProveedores
        '
        Me.grpProveedores.Controls.Add(Me.cmdQuitaTodoProvIncentivo)
        Me.grpProveedores.Controls.Add(Me.cmdAsignaTodoProvIncentivo)
        Me.grpProveedores.Controls.Add(Me.grdProveedoresAsociados)
        Me.grpProveedores.Controls.Add(Me.grdProveedores)
        Me.grpProveedores.Controls.Add(Me.cmdQuitaProvIncentivo)
        Me.grpProveedores.Controls.Add(Me.cmdAsignaProvIncentivo)
        Me.grpProveedores.Dock = System.Windows.Forms.DockStyle.Top
        Me.grpProveedores.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.grpProveedores.Location = New System.Drawing.Point(7, 191)
        Me.grpProveedores.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.grpProveedores.Name = "grpProveedores"
        Me.grpProveedores.Padding = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.grpProveedores.Size = New System.Drawing.Size(4067, 432)
        Me.grpProveedores.TabIndex = 0
        Me.grpProveedores.TabStop = false
        Me.grpProveedores.Text = "Proveedores"
        '
        'cmdQuitaTodoProvIncentivo
        '
        Me.cmdQuitaTodoProvIncentivo.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.cmdQuitaTodoProvIncentivo.Location = New System.Drawing.Point(793, 300)
        Me.cmdQuitaTodoProvIncentivo.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.cmdQuitaTodoProvIncentivo.Name = "cmdQuitaTodoProvIncentivo"
        Me.cmdQuitaTodoProvIncentivo.Size = New System.Drawing.Size(69, 46)
        Me.cmdQuitaTodoProvIncentivo.TabIndex = 48
        Me.cmdQuitaTodoProvIncentivo.Text = "<<"
        '
        'cmdAsignaTodoProvIncentivo
        '
        Me.cmdAsignaTodoProvIncentivo.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.cmdAsignaTodoProvIncentivo.Location = New System.Drawing.Point(793, 156)
        Me.cmdAsignaTodoProvIncentivo.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.cmdAsignaTodoProvIncentivo.Name = "cmdAsignaTodoProvIncentivo"
        Me.cmdAsignaTodoProvIncentivo.Size = New System.Drawing.Size(69, 46)
        Me.cmdAsignaTodoProvIncentivo.TabIndex = 47
        Me.cmdAsignaTodoProvIncentivo.Text = ">>"
        '
        'grdProveedoresAsociados
        '
        Me.grdProveedoresAsociados.CaptionText = "Proveedores asociados"
        Me.grdProveedoresAsociados.DataMember = ""
        Me.grdProveedoresAsociados.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.grdProveedoresAsociados.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.grdProveedoresAsociados.Location = New System.Drawing.Point(875, 38)
        Me.grdProveedoresAsociados.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.grdProveedoresAsociados.Name = "grdProveedoresAsociados"
        Me.grdProveedoresAsociados.Size = New System.Drawing.Size(745, 368)
        Me.grdProveedoresAsociados.TabIndex = 0
        Me.grdProveedoresAsociados.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle5})
        '
        'DataGridTableStyle5
        '
        Me.DataGridTableStyle5.DataGrid = Me.grdProveedoresAsociados
        Me.DataGridTableStyle5.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn18, Me.DataGridTextBoxColumn19})
        Me.DataGridTableStyle5.HeaderForeColor = System.Drawing.SystemColors.ControlText
        '
        'DataGridTextBoxColumn18
        '
        Me.DataGridTextBoxColumn18.Format = ""
        Me.DataGridTextBoxColumn18.FormatInfo = Nothing
        Me.DataGridTextBoxColumn18.HeaderText = "Código"
        Me.DataGridTextBoxColumn18.ReadOnly = true
        Me.DataGridTextBoxColumn18.Width = 0
        '
        'DataGridTextBoxColumn19
        '
        Me.DataGridTextBoxColumn19.Format = ""
        Me.DataGridTextBoxColumn19.FormatInfo = Nothing
        Me.DataGridTextBoxColumn19.HeaderText = "Nombre de Proveedor"
        Me.DataGridTextBoxColumn19.ReadOnly = true
        Me.DataGridTextBoxColumn19.Width = 500
        '
        'grdProveedores
        '
        Me.grdProveedores.CaptionText = "Proveedores"
        Me.grdProveedores.DataMember = ""
        Me.grdProveedores.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.grdProveedores.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.grdProveedores.Location = New System.Drawing.Point(35, 46)
        Me.grdProveedores.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.grdProveedores.Name = "grdProveedores"
        Me.grdProveedores.Size = New System.Drawing.Size(745, 368)
        Me.grdProveedores.TabIndex = 45
        Me.grdProveedores.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle2})
        '
        'DataGridTableStyle2
        '
        Me.DataGridTableStyle2.DataGrid = Me.grdProveedores
        Me.DataGridTableStyle2.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn4, Me.DataGridTextBoxColumn5})
        Me.DataGridTableStyle2.HeaderForeColor = System.Drawing.SystemColors.ControlText
        '
        'DataGridTextBoxColumn4
        '
        Me.DataGridTextBoxColumn4.Format = ""
        Me.DataGridTextBoxColumn4.FormatInfo = Nothing
        Me.DataGridTextBoxColumn4.HeaderText = "Código"
        Me.DataGridTextBoxColumn4.ReadOnly = true
        Me.DataGridTextBoxColumn4.Width = 0
        '
        'DataGridTextBoxColumn5
        '
        Me.DataGridTextBoxColumn5.Format = ""
        Me.DataGridTextBoxColumn5.FormatInfo = Nothing
        Me.DataGridTextBoxColumn5.HeaderText = "Nombre de Proveedor"
        Me.DataGridTextBoxColumn5.ReadOnly = true
        Me.DataGridTextBoxColumn5.Width = 500
        '
        'cmdQuitaProvIncentivo
        '
        Me.cmdQuitaProvIncentivo.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.cmdQuitaProvIncentivo.Location = New System.Drawing.Point(793, 236)
        Me.cmdQuitaProvIncentivo.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.cmdQuitaProvIncentivo.Name = "cmdQuitaProvIncentivo"
        Me.cmdQuitaProvIncentivo.Size = New System.Drawing.Size(69, 46)
        Me.cmdQuitaProvIncentivo.TabIndex = 44
        Me.cmdQuitaProvIncentivo.Text = "<"
        '
        'cmdAsignaProvIncentivo
        '
        Me.cmdAsignaProvIncentivo.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.cmdAsignaProvIncentivo.Location = New System.Drawing.Point(793, 92)
        Me.cmdAsignaProvIncentivo.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.cmdAsignaProvIncentivo.Name = "cmdAsignaProvIncentivo"
        Me.cmdAsignaProvIncentivo.Size = New System.Drawing.Size(69, 46)
        Me.cmdAsignaProvIncentivo.TabIndex = 43
        Me.cmdAsignaProvIncentivo.Text = ">"
        '
        'grpEmpleado
        '
        Me.grpEmpleado.Controls.Add(Me.ChkAsignarTodos)
        Me.grpEmpleado.Controls.Add(Me.rdbnTiqueteador)
        Me.grpEmpleado.Controls.Add(Me.rdbtnVendedor)
        Me.grpEmpleado.Controls.Add(Me.lblEmployed)
        Me.grpEmpleado.Controls.Add(Me.txtEmployed)
        Me.grpEmpleado.Controls.Add(Me.btnFindEmployed)
        Me.grpEmpleado.Dock = System.Windows.Forms.DockStyle.Top
        Me.grpEmpleado.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.grpEmpleado.Location = New System.Drawing.Point(7, 31)
        Me.grpEmpleado.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.grpEmpleado.Name = "grpEmpleado"
        Me.grpEmpleado.Padding = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.grpEmpleado.Size = New System.Drawing.Size(4067, 160)
        Me.grpEmpleado.TabIndex = 43
        Me.grpEmpleado.TabStop = false
        Me.grpEmpleado.Text = "Selección Empleado"
        '
        'ChkAsignarTodos
        '
        Me.ChkAsignarTodos.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.ChkAsignarTodos.Location = New System.Drawing.Point(680, 94)
        Me.ChkAsignarTodos.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.ChkAsignarTodos.Name = "ChkAsignarTodos"
        Me.ChkAsignarTodos.Size = New System.Drawing.Size(589, 48)
        Me.ChkAsignarTodos.TabIndex = 17
        Me.ChkAsignarTodos.Text = "Asignar comisión a todos los vendedores"
        '
        'rdbnTiqueteador
        '
        Me.rdbnTiqueteador.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.rdbnTiqueteador.Location = New System.Drawing.Point(269, 48)
        Me.rdbnTiqueteador.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.rdbnTiqueteador.Name = "rdbnTiqueteador"
        Me.rdbnTiqueteador.Size = New System.Drawing.Size(191, 32)
        Me.rdbnTiqueteador.TabIndex = 16
        Me.rdbnTiqueteador.Text = "Tiqueteador"
        '
        'rdbtnVendedor
        '
        Me.rdbtnVendedor.Checked = true
        Me.rdbtnVendedor.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.rdbtnVendedor.Location = New System.Drawing.Point(35, 48)
        Me.rdbtnVendedor.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.rdbtnVendedor.Name = "rdbtnVendedor"
        Me.rdbtnVendedor.Size = New System.Drawing.Size(173, 32)
        Me.rdbtnVendedor.TabIndex = 5
        Me.rdbtnVendedor.TabStop = true
        Me.rdbtnVendedor.Text = "Vendedor"
        '
        'lblEmployed
        '
        Me.lblEmployed.AutoSize = true
        Me.lblEmployed.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.lblEmployed.Location = New System.Drawing.Point(28, 104)
        Me.lblEmployed.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.lblEmployed.Name = "lblEmployed"
        Me.lblEmployed.Size = New System.Drawing.Size(117, 26)
        Me.lblEmployed.TabIndex = 12
        Me.lblEmployed.Text = "Empleado:"
        '
        'txtEmployed
        '
        Me.txtEmployed.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.txtEmployed.Location = New System.Drawing.Point(180, 96)
        Me.txtEmployed.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.txtEmployed.Name = "txtEmployed"
        Me.txtEmployed.ReadOnly = true
        Me.txtEmployed.Size = New System.Drawing.Size(377, 32)
        Me.txtEmployed.TabIndex = 6
        '
        'btnFindEmployed
        '
        Me.btnFindEmployed.Location = New System.Drawing.Point(574, 96)
        Me.btnFindEmployed.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.btnFindEmployed.Name = "btnFindEmployed"
        Me.btnFindEmployed.Size = New System.Drawing.Size(67, 40)
        Me.btnFindEmployed.TabIndex = 7
        Me.btnFindEmployed.Text = "..."
        '
        'frmEmployeeCommission
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(13!, 26!)
        Me.Controls.Add(Me.TabSpecialStock)
        Me.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.Name = "frmEmployeeCommission"
        Me.Size = New System.Drawing.Size(4097, 1992)
        Me.Controls.SetChildIndex(Me.TabSpecialStock, 0)
        Me.TabSpecialStock.ResumeLayout(false)
        Me.TabListStockSpecial.ResumeLayout(false)
        CType(Me.grdListCommisionEmployee,System.ComponentModel.ISupportInitialize).EndInit
        Me.TabDetailStockSpecial.ResumeLayout(false)
        Me.grpPrincipal.ResumeLayout(false)
        Me.grpSubProducto.ResumeLayout(false)
        Me.grpSubProducto.PerformLayout
        CType(Me.grdSubProductosAsociados,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.grdSubProductos,System.ComponentModel.ISupportInitialize).EndInit
        Me.grpProveedores.ResumeLayout(false)
        CType(Me.grdProveedoresAsociados,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.grdProveedores,System.ComponentModel.ISupportInitialize).EndInit
        Me.grpEmpleado.ResumeLayout(false)
        Me.grpEmpleado.PerformLayout
        Me.ResumeLayout(false)

End Sub

#End Region



        Private frmPrim As frmMain
        Private objParameters As Collection
        Private mintRowCount As Integer
        Private dsPlan As DataSet
        Private dsPlanDetail As DataSet
        Private mintID As Integer
        Private blnNuevo As Boolean
        Private dsCommisions As DataSet
        Private dsCommisionsOriginal As DataSet
        Private EmployeeID As Integer
        Dim TypeEmployee As Integer




        Private Sub frmEmployeeCommission_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Try
                'frmPrim = Me.ParentForm
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
                'gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
                'gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

                Call gTlbSaveToolBarState(Me.Name)
                Me.TabDetailStockSpecial.Enabled = False
                Call ListGrilla()


            Catch ex As Exception
                MessageBox.Show(ex.Message, "Finance", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try

        End Sub



        Private Sub TabSpecialStock_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles TabSpecialStock.SelectedIndexChanged
            Try
                Me.CargarDatosPestañaDetalle()
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Finance", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try

        End Sub

        'Private Sub frmEmployeeCommission_Deactivate(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Deactivate
        '    Call gTlbActivateNavigation()
        '    Call gTlbActivatedEdition()
        'End Sub


        'Private Sub frmStockSpecial_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        '    Call gTlbRestoreToolBarState(Me.Name)
        'End Sub

        Private Sub rdbtnVendedor_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdbtnVendedor.CheckedChanged
            TypeEmployee = 1
            txtEmployed.Tag = 0
            txtEmployed.Text = ""
            ChkAsignarTodos.Text = "Asignar comisión a todos los vendedores"
        End Sub

        Private Sub rdbnTiqueteador_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdbnTiqueteador.CheckedChanged
            TypeEmployee = 2
            txtEmployed.Tag = 0
            txtEmployed.Text = ""
            ChkAsignarTodos.Text = "Asignar comisión a todos los tiqueteadores"
        End Sub

        Private Sub btnFindEmployed_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFindEmployed.Click
            Dim objCustomer As New Customer.clsCustomer
            Dim objFormSerachCustomer As New frmCustomerSearch
            Dim intTravelAgencyBranchID As Integer

            Try
                intTravelAgencyBranchID = gintTravelAgencyBranchID
                gintTravelAgencyBranchID = 0

                If rdbnTiqueteador.Checked = True Then
                    objFormSerachCustomer.ThirdPartyTypeID = 3

                End If
                If rdbtnVendedor.Checked = True Then
                    objFormSerachCustomer.ThirdPartyTypeID = 4
                End If

                objFormSerachCustomer.LastName = True
                objFormSerachCustomer.SearchName = "Buscar Empleado"
                objFormSerachCustomer.ShowDialog()

                gintTravelAgencyBranchID = intTravelAgencyBranchID

                If objFormSerachCustomer.OK Then
                    objCustomer = objFormSerachCustomer.Customer
                    txtEmployed.Tag = objFormSerachCustomer.EmployeeID
                    Me.txtEmployed.Text = objFormSerachCustomer.ThirdPartyName
                    Me.EmployeeID = objFormSerachCustomer.EmployeeID
                    CargarDatosPestañaDetalle()

                End If


            Catch ex As Exception
                MessageBox.Show(ex.Message, "Finance", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                objFormSerachCustomer = Nothing
            End Try

        End Sub

        Private Sub grdListCommisionEmployee_MouseDown(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles grdListCommisionEmployee.MouseDown
            Dim hi As System.Windows.Forms.DataGrid.HitTestInfo
            Dim i As Integer
            Try
                hi = grdListCommisionEmployee.HitTest(e.X, e.Y)
                If hi.Row > -1 Then
                    Me.EmployeeID = Convert.ToInt32(Me.grdListCommisionEmployee.Item(hi.Row, 6))
                    If Convert.ToInt32(Me.grdListCommisionEmployee.Item(hi.Row, 7)) = 1 Then
                        Me.rdbtnVendedor.Checked = True
                    ElseIf Convert.ToInt32(Me.grdListCommisionEmployee.Item(hi.Row, 7) = 2) Then
                        Me.rdbnTiqueteador.Checked = True
                    End If
                    Me.txtEmployed.Text = Convert.ToString(Me.grdListCommisionEmployee.Item(hi.Row, 1))
                    Me.txtEmployed.Tag = Me.EmployeeID.ToString()
                Else
                    Me.EmployeeID = 0
                    Me.txtEmployed.Text = ""
                    Me.txtEmployed.Tag = ""

                End If
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Finance", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try

        End Sub

        Private Sub txt_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtIncentivo.KeyPress
            Try
                If Not e.KeyChar.IsNumber(e.KeyChar) Then
                    If Not e.KeyChar.IsPunctuation(e.KeyChar) And Not e.KeyChar.IsControl(e.KeyChar) Then
                        e.Handled = True
                    End If

                End If
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Finance", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub cmdAsignaProvIncentivo_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAsignaProvIncentivo.Click

            If Me.txtEmployed.Text.Trim().Length < 1 And Not ChkAsignarTodos.Checked Then
                MessageBox.Show("Es necesario seleccionar un empleado realizar esta operación", _
                "Finance", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            If dsCommisions.Tables(0).Rows.Count = 0 Then
                MessageBox.Show("No existen proveedores para asignar", _
                    "Finance", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Else

                Try
                    Dim i As Integer
                    Dim workRow() As DataRow
                    Dim Filtro As String
                    Dim oSubProduct As New Products.clsSubProductsBySupplier

                    Filtro = ObtieneFiltroConsulta(grdProveedores, "SupplierID")
                    If Filtro.Trim().Length > 0 Then
                        workRow = dsCommisions.Tables(0).Select(Filtro)
                        oSubProduct.UdlFileName = gstrBackOfficeUDLName
                        oSubProduct.TravelAgencyBranchID = gintTravelAgencyBranchID
                        oSubProduct.QueryType = oSubProduct.QueryTypes.CommissionManagement
                        For i = 0 To workRow.Length - 1
                            oSubProduct.SupplierID = Convert.ToInt32(workRow(i).Item("SupplierId"))
                            MoverFilas(dsCommisions.Tables(2), oSubProduct.List().Tables(2))
                        Next
                        MoverFilas(workRow, dsCommisions.Tables(1))
                        Me.grdProveedoresAsociados.DataSource.Sort = "NombreProveedor ASC"
                        Me.grdSubProductos.DataSource.Sort = "NombreProveedorSubProducto ASC"
                    Else
                        MessageBox.Show("Debe seleccionar algun item de la lista de proveedores", "Finance", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    End If

                Catch ex As Exception
                    MessageBox.Show(ex.Message, "Finance", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try

            End If

        End Sub

        Private Sub cmdQuitaProvIncentivo_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdQuitaProvIncentivo.Click

            If Me.txtEmployed.Text.Trim().Length < 1 And Not ChkAsignarTodos.Checked Then
                MessageBox.Show("Es necesario seleccionar un empleado realizar esta operación", _
                "Finance", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            If dsCommisions.Tables(1).Rows.Count = 0 Then
                MessageBox.Show("No existe ningun proveedor asignado para quitar", _
                    "Finance", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Else
                Try
                    Dim i As Integer
                    Dim workRow() As DataRow
                    Dim Filtro As String
                    Filtro = ObtieneFiltroConsulta(grdProveedoresAsociados, "SupplierID")
                    If Filtro.Trim().Length > 0 Then
                        workRow = dsCommisions.Tables(1).Select(Filtro)
                        For Each dr As DataRow In workRow
                            QuitarFilasADataTable(dsCommisions.Tables(2).Select("SupplierId =" + Convert.ToInt32(dr.Item("SupplierId")).ToString()))
                            QuitarFilasADataTable(dsCommisions.Tables(3).Select("SupplierId =" + Convert.ToInt32(dr.Item("SupplierId")).ToString()))
                        Next
                        MoverFilas(workRow, dsCommisions.Tables(0))
                        Me.grdProveedores.DataSource.Sort = "NombreProveedor ASC"
                        Me.grdProveedoresAsociados.DataSource.Sort = "NombreProveedor ASC"
                    Else
                        MessageBox.Show("Debe seleccionar algun item de la lista de proveedores asociados", "Finance", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    End If

                Catch ex As Exception
                    MessageBox.Show(ex.Message, "Finance", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End If

        End Sub

        Private Sub cmdAsignaSubProdIncentivo_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAsignaSubProdIncentivo.Click

            If Me.txtEmployed.Text.Trim().Length < 1 And Not ChkAsignarTodos.Checked Then
                MessageBox.Show("Es necesario seleccionar un empleado realizar esta operación", _
                "Finance", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            If Me.txtIncentivo.Text.Trim().Length = 0 Then
                MessageBox.Show("Debe ingresar el incentivo antes de asignar la comisión a un subproducto", "Finance", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Exit Sub
            End If

            If dsCommisions.Tables(2).Rows.Count = 0 Then
                MessageBox.Show("No existen Subproductos para asignar", _
                    "Finance", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Else

                Try
                    Dim i As Integer
                    Dim workRow() As DataRow
                    Dim Filtro As String
                    Filtro = ObtieneFiltroConsulta(grdSubProductos, "SupplierID", "SubProductID")
                    If Filtro.Trim().Length > 0 Then
                        workRow = dsCommisions.Tables(2).Select(Filtro)
                        For i = 0 To workRow.Length - 1
                            workRow(i)("Comision") = Convert.ToDecimal(Me.txtIncentivo.Text)
                        Next
                        MoverFilas(workRow, dsCommisions.Tables(3))
                        Me.grdSubProductosAsociados.DataSource.Sort = "NombreProveedorSubProducto ASC"

                    Else
                        MessageBox.Show("Debe seleccionar algun item de la lista de subProductos", "Finance", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    End If

                Catch ex As Exception
                    MessageBox.Show(ex.Message, "Finance", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try

            End If

        End Sub

        Private Sub cmdQuitaSubProdIncentivo_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdQuitaSubProdIncentivo.Click
            If Me.txtEmployed.Text.Trim().Length < 1 And Not ChkAsignarTodos.Checked Then
                MessageBox.Show("Es necesario seleccionar un empleado realizar esta operación", _
                "Finance", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            If dsCommisions.Tables(3).Rows.Count = 0 Then

                MessageBox.Show("No existe ningun SubProducto asignado para quitar", _
                    "Finance", MessageBoxButtons.OK, MessageBoxIcon.Warning)

            Else

                Try
                    Dim i As Integer
                    Dim workRow() As DataRow
                    Dim Filtro As String
                    Filtro = ObtieneFiltroConsulta(grdSubProductosAsociados, "SupplierID", "SubProductID")
                    If Filtro.Trim().Length > 0 Then
                        workRow = dsCommisions.Tables(3).Select(Filtro)
                        For i = 0 To workRow.Length - 1
                            workRow(i)("Comision") = 0
                        Next
                        MoverFilas(workRow, dsCommisions.Tables(2))
                        Me.grdSubProductos.DataSource.Sort = "NombreProveedorSubProducto ASC"
                        Me.grdSubProductosAsociados.DataSource.Sort = "NombreProveedorSubProducto ASC"
                    Else
                        MessageBox.Show("Debe seleccionar algun item de la lista de subProductos asociados", "Finance", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    End If

                Catch ex As Exception
                    MessageBox.Show(ex.Message, "Finance", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try

            End If

        End Sub

        Private Sub cmdAsignaTodoProvIncentivo_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAsignaTodoProvIncentivo.Click
            If Me.txtEmployed.Text.Trim().Length < 1 And Not ChkAsignarTodos.Checked Then
                MessageBox.Show("Es necesario seleccionar un empleado realizar esta operación", _
                "Finance", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            If dsCommisions.Tables(0).Rows.Count = 0 Then
                MessageBox.Show("No existen proveedores para asignar", _
                    "Finance", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Else

                Try
                    Dim workRow() As DataRow
                    Dim workRowSubPrd() As DataRow
                    Dim oSubProduct As New Products.clsSubProductsBySupplier
                    Dim Filtro As String
                    Dim i As Integer
                    Filtro = ""


                    workRowSubPrd = dsCommisions.Tables(1).Select()
                    oSubProduct.UdlFileName = gstrBackOfficeUDLName
                    oSubProduct.TravelAgencyBranchID = gintTravelAgencyBranchID
                    oSubProduct.QueryType = oSubProduct.QueryTypes.CommissionManagement
                    oSubProduct.SupplierID = 0

                    If Filtro.Length.ToString() > 0 Then
                        For i = 0 To workRowSubPrd.Length - 1
                            Filtro = Filtro & Convert.ToString(workRowSubPrd(i).Item("SupplierId")) & ","
                        Next
                        Filtro = Filtro.Substring(0, Filtro.Length - 1)
                    End If

                    MoverFilas(dsCommisions.Tables(2), oSubProduct.List(Filtro).Tables(2))
                    MoverFilas(dsCommisions.Tables(1), dsCommisions.Tables(0))
                    dsCommisions.Tables(0).Clear()
                    Me.grdProveedoresAsociados.DataSource.Sort = "NombreProveedor ASC"
                    Me.grdSubProductos.DataSource.Sort = "NombreProveedorSubProducto ASC"

                Catch ex As Exception
                    MessageBox.Show(ex.Message, "Finance", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try

            End If

        End Sub

        Private Sub cmdQuitaTodoProvIncentivo_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdQuitaTodoProvIncentivo.Click
            Try
                If Me.txtEmployed.Text.Trim().Length < 1 And Not ChkAsignarTodos.Checked Then
                    MessageBox.Show("Es necesario seleccionar un empleado realizar esta operación", _
                    "Finance", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If

                Me.EmployeeID = 0
                CargarDatosPestañaDetalle()
                Me.EmployeeID = Convert.ToInt32(Me.txtEmployed.Tag)

            Catch ex As Exception
                MessageBox.Show(ex.Message, "Finance", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try


        End Sub

        Private Sub cmdAsignaTodoSubProdIncentivo_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAsignaTodoSubProdIncentivo.Click
            If Me.txtEmployed.Text.Trim().Length < 1 And Not ChkAsignarTodos.Checked Then
                MessageBox.Show("Es necesario seleccionar un empleado realizar esta operación", _
                "Finance", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            If Me.txtIncentivo.Text.Trim().Length = 0 Then
                MessageBox.Show("Debe ingresar el incentivo antes de asignar la comisión a un subproducto", "Finance", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Exit Sub
            End If

            If dsCommisions.Tables(2).Rows.Count = 0 Then
                MessageBox.Show("No existen Subproductos para asignar", _
                    "Finance", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Else
                Try
                    Dim workRow() As DataRow
                    Dim i As Integer
                    workRow = dsCommisions.Tables(2).Select()
                    For i = 0 To workRow.Length - 1
                        workRow(i)("Comision") = Convert.ToDecimal(Me.txtIncentivo.Text)
                    Next

                    MoverFilas(dsCommisions.Tables(3), dsCommisions.Tables(2))
                    dsCommisions.Tables(2).Clear()
                    Me.grdSubProductosAsociados.DataSource.Sort = "NombreProveedorSubProducto ASC"

                Catch ex As Exception
                    MessageBox.Show(ex.Message, "Finance", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End If
        End Sub

        Private Sub cmdQuitaTodoSubProdIncentivo_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdQuitaTodoSubProdIncentivo.Click
            If Me.txtEmployed.Text.Trim().Length < 1 And Not ChkAsignarTodos.Checked Then
                MessageBox.Show("Es necesario seleccionar un empleado realizar esta operación", _
                "Finance", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            If dsCommisions.Tables(3).Rows.Count = 0 Then
                MessageBox.Show("No existen Subproductos asignados para quitar", _
                    "Finance", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Else
                Try
                    MoverFilas(dsCommisions.Tables(2), dsCommisions.Tables(3))
                    dsCommisions.Tables(3).Clear()
                    Me.grdSubProductos.DataSource.Sort = "NombreProveedorSubProducto ASC"

                Catch ex As Exception
                    MessageBox.Show(ex.Message, "Finance", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End If
        End Sub


        Private Sub CargarDatosPestañaDetalle()

            Try
                'If Me.blnNuevo = False Then ' no se ejecuta cuando es nuevo

                If Me.TabSpecialStock.SelectedTab.Name = "TabDetailStockSpecial" Then

                    Dim intID As Integer
                    Dim oCommsision As New Commissions.clsCommisionEmployee
                    oCommsision.EmployeeID = Me.EmployeeID
                    oCommsision.UdlFileName = gstrBackOfficeUDLName
                    dsCommisions = Nothing
                    dsCommisions = oCommsision.ListCommissionBySubProductSupplier()
                    dsCommisionsOriginal = dsCommisions.Copy
                    oCommsision = Nothing

                    Me.grdProveedores.DataSource = dsCommisions.Tables(0).DefaultView
                    Me.grdProveedores.TableStyles(0).MappingName = dsCommisions.Tables(0).TableName
                    Me.grdProveedores.TableStyles(0).GridColumnStyles(0).MappingName = "SupplierId"
                    Me.grdProveedores.TableStyles(0).GridColumnStyles(1).MappingName = "NombreProveedor"

                    Me.grdProveedoresAsociados.DataSource = dsCommisions.Tables(1).DefaultView
                    Me.grdProveedoresAsociados.TableStyles(0).MappingName = dsCommisions.Tables(1).TableName
                    Me.grdProveedoresAsociados.TableStyles(0).GridColumnStyles(0).MappingName = "SupplierId"
                    Me.grdProveedoresAsociados.TableStyles(0).GridColumnStyles(1).MappingName = "NombreProveedor"

                    Me.grdSubProductos.DataSource = dsCommisions.Tables(2).DefaultView
                    Me.grdSubProductos.TableStyles(0).MappingName = dsCommisions.Tables(2).TableName
                    Me.grdSubProductos.TableStyles(0).GridColumnStyles(0).MappingName = "SupplierId"
                    Me.grdSubProductos.TableStyles(0).GridColumnStyles(1).MappingName = "SubProductID"
                    Me.grdSubProductos.TableStyles(0).GridColumnStyles(2).MappingName = "NombreProveedorSubProducto"
                    Me.grdSubProductos.TableStyles(0).GridColumnStyles(3).MappingName = "Comision"


                    Me.grdSubProductosAsociados.DataSource = dsCommisions.Tables(3).DefaultView
                    Me.grdSubProductosAsociados.TableStyles(0).MappingName = dsCommisions.Tables(3).TableName
                    Me.grdSubProductosAsociados.TableStyles(0).GridColumnStyles(0).MappingName = "SupplierId"
                    Me.grdSubProductosAsociados.TableStyles(0).GridColumnStyles(1).MappingName = "SubProductID"
                    Me.grdSubProductosAsociados.TableStyles(0).GridColumnStyles(2).MappingName = "NombreProveedorSubProducto"
                    Me.grdSubProductosAsociados.TableStyles(0).GridColumnStyles(3).MappingName = "Comision"

                    Me.btnFindEmployed.Enabled = True


                End If
            Catch ex As Exception
                Throw New Exception(ex.Message)
            End Try

        End Sub

        Private Sub ListGrilla()

            Dim objCommisionEmployee As New Commissions.clsCommisionEmployee
            Dim dsCommisionEmployee As DataSet

            Try
                objCommisionEmployee.UdlFileName = gstrBackOfficeUDLName
                objCommisionEmployee.SubProductID = 0
                objCommisionEmployee.SupplierID = 0
                objCommisionEmployee.EmployeeID = 0
                objCommisionEmployee.OnlyEmployees = 1

                dsCommisionEmployee = objCommisionEmployee.List.Copy()

                mintRowCount = dsCommisionEmployee.Tables(0).Rows.Count - 1

                Me.grdListCommisionEmployee.DataSource = dsCommisionEmployee.Tables(0)
                Me.grdListCommisionEmployee.TableStyles(0).MappingName = dsCommisionEmployee.Tables(0).TableName
                Me.grdListCommisionEmployee.TableStyles(0).GridColumnStyles(1).MappingName = "EmployeeName"
                Me.grdListCommisionEmployee.TableStyles(0).GridColumnStyles(2).MappingName = "EmployeeTypeName"
                Me.grdListCommisionEmployee.TableStyles(0).GridColumnStyles(0).Width = 0
                Me.grdListCommisionEmployee.TableStyles(0).GridColumnStyles(3).Width = 0
                Me.grdListCommisionEmployee.TableStyles(0).GridColumnStyles(4).Width = 0
                Me.grdListCommisionEmployee.TableStyles(0).GridColumnStyles(5).Width = 0
                Me.grdListCommisionEmployee.TableStyles(0).GridColumnStyles(6).MappingName = "EmployeeID"
                Me.grdListCommisionEmployee.TableStyles(0).GridColumnStyles(7).MappingName = "EmployeeTypeId"

            Catch ex As Exception
                Throw New Exception(ex.Message)
            Finally
                objCommisionEmployee = Nothing
            End Try

        End Sub
        Private Function ObtieneFiltroConsulta(ByVal grdFiltrar As DataGrid, ByVal ParamArray CamposFiltro() As String) As String
            Dim i As Integer
            Dim j As Integer
            Dim Expresionfiltro As String
            Dim intSelecciones As Integer

            Expresionfiltro = "("
            Try '
                For i = 0 To grdFiltrar.DataSource.Count - 1
                    If grdFiltrar.IsSelected(i) Then
                        intSelecciones = intSelecciones + 1
                    End If
                Next

                If intSelecciones > 350 Then
                    MessageBox.Show("No puede Agregar mas de 350 items por selección. Por favor seleccione  350 , agreguelos y repita el proceso ", "Finance", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If

                For i = 0 To grdFiltrar.DataSource.Count - 1

                    If grdFiltrar.IsSelected(i) Then
                        For j = 0 To CamposFiltro.Length - 1

                            Expresionfiltro = Expresionfiltro + CamposFiltro(j) & "=" & Convert.ToString(grdFiltrar.DataSource.Item(i)(CamposFiltro(j)))

                            If CamposFiltro.Length > 1 Then
                                If j + 1 < CamposFiltro.Length Then
                                    Expresionfiltro = Expresionfiltro & " AND "
                                Else
                                    Expresionfiltro = Expresionfiltro & ") OR ("
                                End If
                            Else
                                Expresionfiltro = Expresionfiltro & ") OR ("
                            End If

                        Next
                        If j + 1 < CamposFiltro.Length Then
                            Expresionfiltro = Expresionfiltro & " OR "
                        End If
                    End If
                Next

                If Expresionfiltro.Length > 4 Then
                    Expresionfiltro = Expresionfiltro.Trim().Substring(0, Expresionfiltro.Length - 4)
                Else
                    Expresionfiltro = ""
                End If

                Return Expresionfiltro

            Catch ex As Exception
                Throw New Exception(ex.Message)
            End Try

        End Function

        Private Sub MoverFilas(ByRef dtDestino As DataTable, ByVal dtOrigen As DataTable)

            Dim drDestino As DataRow
            Dim dsOrigen As New DataSet
            Dim dsDestino As New DataSet
            Dim dtOrigenTemp As New DataTable
            Dim dtDestinoTemp As New DataTable

            Try

                dtOrigenTemp = dtOrigen.Copy()
                dtDestinoTemp = dtDestino.Copy()

                dsOrigen.Tables.Add(dtOrigenTemp)

                dsDestino.Tables.Add(dtDestinoTemp)

                dsDestino.Tables(0).TableName = dsOrigen.Tables(0).TableName
                dsDestino.Merge(dsOrigen)
                dtDestino.Clear()
                dsDestino.Tables(0).TableName = dtDestino.TableName
                dsCommisions.Merge(dsDestino)

                'For Each dr As DataRow In dtOrigen.Rows
                '    dtDestino.ImportRow(dr)

                'Next

            Catch ex As Exception
                Throw New Exception(ex.Message)
            Finally
                dsOrigen.Dispose()
                dsDestino.Dispose()
                dtOrigenTemp.Dispose()
                dtDestinoTemp.Dispose()
            End Try

        End Sub

        Private Sub MoverFilas(ByVal drOrigen() As DataRow, ByVal dtDestino As DataTable)
            Try



                Dim i As Integer
                Dim j As Integer
                Dim drAplicado As DataRow

                For Each dr As DataRow In drOrigen
                    dtDestino.ImportRow(dr)
                    dr.Delete()
                Next


                'For i = 0 To drOrigen.Length - 1
                '    drAplicado = dtDestino.NewRow()
                '    For j = 0 To drOrigen(i).ItemArray.Length - 1
                '        drAplicado.Item(j) = drOrigen(i).Item(j)
                '    Next
                '    dtDestino.Rows.Add(drAplicado)
                '    drOrigen(i).Delete()

                'Next

            Catch ex As Exception
                Throw New Exception(ex.Message)
            End Try

        End Sub
        Private Sub QuitarFilasADataTable(ByVal drDeleted() As DataRow)
            For Each dr As DataRow In drDeleted
                dr.Delete()
            Next
        End Sub
        Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
            Try
                Dim oParam = New SqlClient.SqlParameter

                oParam.ParameterName = Name
                oParam.DbType = Type
                oParam.Value = Value
                oParam.Direction = Direction
                objParameters.Add(oParam)
            Catch ex As Exception
                Throw New Exception(ex.Message)
            End Try
        End Function
        Private Sub SaveItem()

            Dim objCommissionEmploye As New Commissions.clsCommisionEmployee
            Dim workRows() As DataRow

            Try

                If Me.EmployeeID = 0 And Not Me.ChkAsignarTodos.Checked Then
                    MessageBox.Show("Debe seleccionar un empleado o aplicar para todos marcando la opcion " & Me.ChkAsignarTodos.Text, "Finance", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Exit Sub
                Else
                    If Me.ChkAsignarTodos.Checked Then
                        If MessageBox.Show("Va a realizar un cambio que afecta a varios empleados, desea continuar ?", "Finance", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.No Then
                            Exit Sub
                        End If
                    End If
                End If

                With objCommissionEmploye
                    .UdlFileName = gstrBackOfficeUDLName
                    If Me.ChkAsignarTodos.Checked Then
                        .EmployeeID = 0
                        .DocumentoLog = "Todos"
                    Else
                        .EmployeeID = Me.EmployeeID
                        .DocumentoLog = Me.txtEmployed.Text
                    End If
                    .EmployeeTypeID = TypeEmployee

                    .Save(dsCommisions.Tables(3), gstrUsuario, dsCommisionsOriginal.Tables(3))
                End With



                Me.cmdAsignaProvIncentivo.Enabled = False
                Me.cmdQuitaProvIncentivo.Enabled = False
                Me.cmdAsignaTodoProvIncentivo.Enabled = False
                Me.cmdQuitaTodoProvIncentivo.Enabled = False
                Me.cmdAsignaSubProdIncentivo.Enabled = False
                Me.cmdAsignaTodoProvIncentivo.Enabled = False
                Me.cmdQuitaSubProdIncentivo.Enabled = False
                Me.cmdQuitaTodoProvIncentivo.Enabled = False
                Call gTlbDeActivateNavigation()
                Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                Call gTlbSaveToolBarState(Me.Name)



                'NewItem()
                MessageBox.Show("Se han guardado los porcentajes de liquidacion con éxito", "Finance", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Me.ListGrilla()
                Me.TabDetailStockSpecial.Enabled = False
                Me.TabSpecialStock.SelectedTab = Me.TabListStockSpecial

            Catch ex As Exception
                MessageBox.Show(ex.Message, "Finance", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                objCommissionEmploye = Nothing
            End Try



        End Sub

        Private Sub EditItem()
            Try
                If Me.grdListCommisionEmployee.VisibleRowCount > 0 Then

                    Me.TabDetailStockSpecial.Enabled = True
                    Me.TabSpecialStock.SelectedTab = Me.TabDetailStockSpecial


                    Call gTlbDeActivateNavigation()
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
                    Call gTlbSaveToolBarState(Me.Name)

                    Me.cmdAsignaProvIncentivo.Enabled = True
                    Me.cmdQuitaProvIncentivo.Enabled = True
                    Me.grdProveedores.Focus()

                End If

            Catch ex As Exception
                MessageBox.Show(ex.Message, "Finance", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try

        End Sub

        Private Sub NewItem()

            Me.blnNuevo = True

            Call gTlbDeActivateNavigation()
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            Call gTlbSaveToolBarState(Me.Name)


            Try
                Me.EmployeeID = 0
                CargarDatosPestañaDetalle()
                Me.txtEmployed.Text = ""
                Me.txtEmployed.Tag = ""

                Me.cmdAsignaProvIncentivo.Enabled = True
                Me.cmdQuitaProvIncentivo.Enabled = True
                Me.cmdAsignaTodoProvIncentivo.Enabled = True
                Me.cmdQuitaTodoProvIncentivo.Enabled = True
                Me.cmdAsignaSubProdIncentivo.Enabled = True
                Me.cmdAsignaTodoProvIncentivo.Enabled = True
                Me.cmdQuitaSubProdIncentivo.Enabled = True
                Me.cmdQuitaTodoProvIncentivo.Enabled = True
                Me.ChkAsignarTodos.Checked = False

                Me.btnFindEmployed.Focus()

            Catch ex As Exception
                MessageBox.Show(ex.Message, "Finance", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try

            Me.TabDetailStockSpecial.Enabled = True
            Me.TabSpecialStock.SelectedTab = Me.TabDetailStockSpecial
            Me.blnNuevo = False

        End Sub

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                    Call gFirstitem(Me.grdListCommisionEmployee)
                Case 1 'Anterior
                    Call gPrevItem(Me.grdListCommisionEmployee)
                Case 2 'Siguiente
                    Call gNextItem(Me.grdListCommisionEmployee, mintRowCount)
                Case 3 'Ultimo
                    Call gLastItem(Me.grdListCommisionEmployee, mintRowCount)

                Case 4 ' Buscar

                Case 5 'Nuevo
                    Call NewItem()
                Case 6 'Editar
                    Call EditItem()
                    Call gTlbDeActivateNavigation()
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    'Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                    'Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
                    Call gTlbSaveToolBarState(Me.Name)
                    'Me.TabDetailStockSpecial.Enabled = True
                    'Me.TabSpecialStock.SelectedTab = Me.TabDetailStockSpecial

                Case 7 'Grabar
                    Call SaveItem()
                Case 8 'Deshacer
                    Call gTlbActivateNavigation()

                    'Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
                    'Call gTlbSaveToolBarState(Me.Name)
                    Me.TabDetailStockSpecial.Enabled = False
                    Me.TabSpecialStock.SelectedTab = Me.TabListStockSpecial

                Case 9 'Borrar
                    'Call DeleteItem()
                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub

        Private Sub ChkAsignarTodos_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ChkAsignarTodos.CheckedChanged
            If Me.ChkAsignarTodos.Checked Then
                Me.EmployeeID = 0
                Me.txtEmployed.Text = ""
                Me.txtEmployed.Tag = ""
                Me.btnFindEmployed.Enabled = False
            Else
                Me.btnFindEmployed.Enabled = True
            End If


        End Sub

    End Class
End Namespace

