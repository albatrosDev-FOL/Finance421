Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Billing_IO
    Public Class frmFilesfromCustomer
        Inherits IntegraMenuUserC.IntegraForm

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
        Friend WithEvents dgFilesFromCustomer As System.Windows.Forms.DataGrid
        Friend WithEvents CmdCancel As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdOk As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtCustomer As System.Windows.Forms.TextBox
        Friend WithEvents lblCustomer As System.Windows.Forms.Label
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents Label6 As System.Windows.Forms.Label
        Friend WithEvents Label5 As System.Windows.Forms.Label
        Friend WithEvents Label4 As System.Windows.Forms.Label
        Friend WithEvents Label3 As System.Windows.Forms.Label
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents cmdFiltrar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cboVendedor As System.Windows.Forms.ComboBox
        Friend WithEvents cboCosto As System.Windows.Forms.ComboBox
        Friend WithEvents cboProveedor As System.Windows.Forms.ComboBox
        Friend WithEvents cboTiqueteador As System.Windows.Forms.ComboBox
        Friend WithEvents cboEmpleado As System.Windows.Forms.ComboBox
        Friend WithEvents dgExpediente As System.Windows.Forms.DataGrid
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
        Friend WithEvents DataGridBoolColumn1 As System.Windows.Forms.DataGridBoolColumn
        Friend WithEvents DataGridTextBoxColumn13 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents ErrP As System.Windows.Forms.ErrorProvider
        Friend WithEvents btnNothing As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents Panel1 As System.Windows.Forms.Panel
        Friend WithEvents Panel2 As System.Windows.Forms.Panel
        Friend WithEvents btnDesmarcar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents btnMarcar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdEliminar As IntegraMenuUserC.uscIntegraBoton
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.components = New System.ComponentModel.Container()
            Me.dgFilesFromCustomer = New System.Windows.Forms.DataGrid()
            Me.CmdCancel = New IntegraMenuUserC.uscIntegraBoton()
            Me.cmdOk = New IntegraMenuUserC.uscIntegraBoton()
            Me.txtCustomer = New System.Windows.Forms.TextBox()
            Me.lblCustomer = New IntegraMenuUserC.uscLabel()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.Panel2 = New System.Windows.Forms.Panel()
            Me.dgExpediente = New System.Windows.Forms.DataGrid()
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
            Me.DataGridBoolColumn1 = New System.Windows.Forms.DataGridBoolColumn()
            Me.DataGridTextBoxColumn13 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.Panel1 = New System.Windows.Forms.Panel()
            Me.btnMarcar = New IntegraMenuUserC.uscIntegraBoton()
            Me.btnDesmarcar = New IntegraMenuUserC.uscIntegraBoton()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.cmdEliminar = New IntegraMenuUserC.uscIntegraBoton()
            Me.GroupBox2 = New System.Windows.Forms.GroupBox()
            Me.Label6 = New IntegraMenuUserC.uscLabel()
            Me.Label5 = New IntegraMenuUserC.uscLabel()
            Me.Label4 = New IntegraMenuUserC.uscLabel()
            Me.Label3 = New IntegraMenuUserC.uscLabel()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.cmdFiltrar = New IntegraMenuUserC.uscIntegraBoton()
            Me.cboVendedor = New System.Windows.Forms.ComboBox()
            Me.cboCosto = New System.Windows.Forms.ComboBox()
            Me.cboProveedor = New System.Windows.Forms.ComboBox()
            Me.cboTiqueteador = New System.Windows.Forms.ComboBox()
            Me.cboEmpleado = New System.Windows.Forms.ComboBox()
            Me.ErrP = New System.Windows.Forms.ErrorProvider(Me.components)
            Me.btnNothing = New IntegraMenuUserC.uscIntegraBoton()
            CType(Me.dgFilesFromCustomer, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.GroupBox1.SuspendLayout()
            Me.Panel2.SuspendLayout()
            CType(Me.dgExpediente, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.Panel1.SuspendLayout()
            Me.GroupBox2.SuspendLayout()
            CType(Me.ErrP, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.SuspendLayout()
            '
            'dgFilesFromCustomer
            '
            Me.dgFilesFromCustomer.DataMember = ""
            Me.dgFilesFromCustomer.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.dgFilesFromCustomer.Location = New System.Drawing.Point(674, 306)
            Me.dgFilesFromCustomer.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.dgFilesFromCustomer.Name = "dgFilesFromCustomer"
            Me.dgFilesFromCustomer.Size = New System.Drawing.Size(46, 15)
            Me.dgFilesFromCustomer.TabIndex = 0
            Me.dgFilesFromCustomer.Visible = False
            '
            'CmdCancel
            '
            Me.CmdCancel.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.CmdCancel.Location = New System.Drawing.Point(865, 370)
            Me.CmdCancel.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.CmdCancel.Name = "CmdCancel"
            Me.CmdCancel.Size = New System.Drawing.Size(68, 21)
            Me.CmdCancel.TabIndex = 2
            Me.CmdCancel.Text = "Cancelar"
            '
            'cmdOk
            '
            Me.cmdOk.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.cmdOk.Location = New System.Drawing.Point(792, 370)
            Me.cmdOk.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.cmdOk.Name = "cmdOk"
            Me.cmdOk.Size = New System.Drawing.Size(68, 21)
            Me.cmdOk.TabIndex = 3
            Me.cmdOk.Text = "Aceptar"
            '
            'txtCustomer
            '
            Me.txtCustomer.Location = New System.Drawing.Point(108, 15)
            Me.txtCustomer.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.txtCustomer.Name = "txtCustomer"
            Me.txtCustomer.ReadOnly = True
            Me.txtCustomer.Size = New System.Drawing.Size(394, 20)
            Me.txtCustomer.TabIndex = 4
            '
            'lblCustomer
            '
            Me.lblCustomer.Location = New System.Drawing.Point(14, 15)
            Me.lblCustomer.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lblCustomer.Name = "lblCustomer"
            Me.lblCustomer.Size = New System.Drawing.Size(90, 15)
            Me.lblCustomer.TabIndex = 5
            Me.lblCustomer.Text = "Nomber Cliente:"
            '
            'GroupBox1
            '
            Me.GroupBox1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.GroupBox1.Controls.Add(Me.Panel2)
            Me.GroupBox1.Controls.Add(Me.Panel1)
            Me.GroupBox1.Controls.Add(Me.dgFilesFromCustomer)
            Me.GroupBox1.Location = New System.Drawing.Point(8, 105)
            Me.GroupBox1.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Padding = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.GroupBox1.Size = New System.Drawing.Size(928, 259)
            Me.GroupBox1.TabIndex = 6
            Me.GroupBox1.TabStop = False
            Me.GroupBox1.Text = "Listado de expedientes por Facturar:"
            '
            'Panel2
            '
            Me.Panel2.Controls.Add(Me.dgExpediente)
            Me.Panel2.Dock = System.Windows.Forms.DockStyle.Fill
            Me.Panel2.Location = New System.Drawing.Point(2, 49)
            Me.Panel2.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.Panel2.Name = "Panel2"
            Me.Panel2.Size = New System.Drawing.Size(924, 208)
            Me.Panel2.TabIndex = 5
            '
            'dgExpediente
            '
            Me.dgExpediente.DataMember = ""
            Me.dgExpediente.Dock = System.Windows.Forms.DockStyle.Fill
            Me.dgExpediente.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.dgExpediente.Location = New System.Drawing.Point(0, 0)
            Me.dgExpediente.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.dgExpediente.Name = "dgExpediente"
            Me.dgExpediente.Size = New System.Drawing.Size(924, 208)
            Me.dgExpediente.TabIndex = 3
            Me.dgExpediente.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
            '
            'DataGridTableStyle1
            '
            Me.DataGridTableStyle1.DataGrid = Me.dgExpediente
            Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3, Me.DataGridTextBoxColumn4, Me.DataGridTextBoxColumn5, Me.DataGridTextBoxColumn6, Me.DataGridTextBoxColumn7, Me.DataGridTextBoxColumn8, Me.DataGridTextBoxColumn9, Me.DataGridTextBoxColumn10, Me.DataGridTextBoxColumn11, Me.DataGridTextBoxColumn12, Me.DataGridBoolColumn1, Me.DataGridTextBoxColumn13})
            Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn1
            '
            Me.DataGridTextBoxColumn1.Format = ""
            Me.DataGridTextBoxColumn1.FormatInfo = Nothing
            Me.DataGridTextBoxColumn1.HeaderText = "Fecha"
            Me.DataGridTextBoxColumn1.ReadOnly = True
            Me.DataGridTextBoxColumn1.Width = 75
            '
            'DataGridTextBoxColumn2
            '
            Me.DataGridTextBoxColumn2.Format = ""
            Me.DataGridTextBoxColumn2.FormatInfo = Nothing
            Me.DataGridTextBoxColumn2.HeaderText = "PNR"
            Me.DataGridTextBoxColumn2.ReadOnly = True
            Me.DataGridTextBoxColumn2.Width = 75
            '
            'DataGridTextBoxColumn3
            '
            Me.DataGridTextBoxColumn3.Format = ""
            Me.DataGridTextBoxColumn3.FormatInfo = Nothing
            Me.DataGridTextBoxColumn3.HeaderText = "Consecutivo"
            Me.DataGridTextBoxColumn3.ReadOnly = True
            Me.DataGridTextBoxColumn3.Width = 75
            '
            'DataGridTextBoxColumn4
            '
            Me.DataGridTextBoxColumn4.Format = ""
            Me.DataGridTextBoxColumn4.FormatInfo = Nothing
            Me.DataGridTextBoxColumn4.HeaderText = "Producto"
            Me.DataGridTextBoxColumn4.ReadOnly = True
            Me.DataGridTextBoxColumn4.Width = 75
            '
            'DataGridTextBoxColumn5
            '
            Me.DataGridTextBoxColumn5.Format = ""
            Me.DataGridTextBoxColumn5.FormatInfo = Nothing
            Me.DataGridTextBoxColumn5.HeaderText = "Titular"
            Me.DataGridTextBoxColumn5.ReadOnly = True
            Me.DataGridTextBoxColumn5.Width = 75
            '
            'DataGridTextBoxColumn6
            '
            Me.DataGridTextBoxColumn6.Format = ""
            Me.DataGridTextBoxColumn6.FormatInfo = Nothing
            Me.DataGridTextBoxColumn6.HeaderText = "Tiquete"
            Me.DataGridTextBoxColumn6.ReadOnly = True
            Me.DataGridTextBoxColumn6.Width = 75
            '
            'DataGridTextBoxColumn7
            '
            Me.DataGridTextBoxColumn7.Format = ""
            Me.DataGridTextBoxColumn7.FormatInfo = Nothing
            Me.DataGridTextBoxColumn7.HeaderText = "Centro Costo"
            Me.DataGridTextBoxColumn7.ReadOnly = True
            Me.DataGridTextBoxColumn7.Width = 75
            '
            'DataGridTextBoxColumn8
            '
            Me.DataGridTextBoxColumn8.Format = ""
            Me.DataGridTextBoxColumn8.FormatInfo = Nothing
            Me.DataGridTextBoxColumn8.HeaderText = "ID Empleado"
            Me.DataGridTextBoxColumn8.ReadOnly = True
            Me.DataGridTextBoxColumn8.Width = 75
            '
            'DataGridTextBoxColumn9
            '
            Me.DataGridTextBoxColumn9.Format = ""
            Me.DataGridTextBoxColumn9.FormatInfo = Nothing
            Me.DataGridTextBoxColumn9.HeaderText = "Vendedor"
            Me.DataGridTextBoxColumn9.ReadOnly = True
            Me.DataGridTextBoxColumn9.Width = 75
            '
            'DataGridTextBoxColumn10
            '
            Me.DataGridTextBoxColumn10.Format = ""
            Me.DataGridTextBoxColumn10.FormatInfo = Nothing
            Me.DataGridTextBoxColumn10.HeaderText = "Tiqueteador"
            Me.DataGridTextBoxColumn10.ReadOnly = True
            Me.DataGridTextBoxColumn10.Width = 75
            '
            'DataGridTextBoxColumn11
            '
            Me.DataGridTextBoxColumn11.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn11.Format = "###,###,###.00"
            Me.DataGridTextBoxColumn11.FormatInfo = Nothing
            Me.DataGridTextBoxColumn11.HeaderText = "Tarifa"
            Me.DataGridTextBoxColumn11.ReadOnly = True
            Me.DataGridTextBoxColumn11.Width = 75
            '
            'DataGridTextBoxColumn12
            '
            Me.DataGridTextBoxColumn12.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn12.Format = "###,###,###.00"
            Me.DataGridTextBoxColumn12.FormatInfo = Nothing
            Me.DataGridTextBoxColumn12.HeaderText = "Total"
            Me.DataGridTextBoxColumn12.ReadOnly = True
            Me.DataGridTextBoxColumn12.Width = 75
            '
            'DataGridBoolColumn1
            '
            Me.DataGridBoolColumn1.HeaderText = "Facturar"
            Me.DataGridBoolColumn1.Width = 75
            '
            'DataGridTextBoxColumn13
            '
            Me.DataGridTextBoxColumn13.Format = ""
            Me.DataGridTextBoxColumn13.FormatInfo = Nothing
            Me.DataGridTextBoxColumn13.HeaderText = "ID"
            Me.DataGridTextBoxColumn13.ReadOnly = True
            Me.DataGridTextBoxColumn13.Width = 0
            '
            'Panel1
            '
            Me.Panel1.Controls.Add(Me.btnMarcar)
            Me.Panel1.Controls.Add(Me.btnDesmarcar)
            Me.Panel1.Controls.Add(Me.Label1)
            Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
            Me.Panel1.Location = New System.Drawing.Point(2, 15)
            Me.Panel1.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.Panel1.Name = "Panel1"
            Me.Panel1.Size = New System.Drawing.Size(924, 34)
            Me.Panel1.TabIndex = 4
            '
            'btnMarcar
            '
            Me.btnMarcar.Location = New System.Drawing.Point(790, 7)
            Me.btnMarcar.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.btnMarcar.Name = "btnMarcar"
            Me.btnMarcar.Size = New System.Drawing.Size(96, 22)
            Me.btnMarcar.TabIndex = 28
            Me.btnMarcar.Text = "Marcar Todos"
            Me.btnMarcar.UseVisualStyleBackColor = True
            Me.btnMarcar.Visible = False
            '
            'btnDesmarcar
            '
            Me.btnDesmarcar.Location = New System.Drawing.Point(790, 7)
            Me.btnDesmarcar.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.btnDesmarcar.Name = "btnDesmarcar"
            Me.btnDesmarcar.Size = New System.Drawing.Size(96, 22)
            Me.btnDesmarcar.TabIndex = 27
            Me.btnDesmarcar.Text = "Desmarcar Todos"
            Me.btnDesmarcar.UseVisualStyleBackColor = True
            '
            'Label1
            '
            Me.Label1.Location = New System.Drawing.Point(4, 10)
            Me.Label1.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(396, 15)
            Me.Label1.TabIndex = 1
            Me.Label1.Text = "Desmarque los items que NO desea facturar y pulse aceptar."
            '
            'cmdEliminar
            '
            Me.cmdEliminar.Enabled = False
            Me.cmdEliminar.Location = New System.Drawing.Point(22, 432)
            Me.cmdEliminar.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.cmdEliminar.Name = "cmdEliminar"
            Me.cmdEliminar.Size = New System.Drawing.Size(115, 21)
            Me.cmdEliminar.TabIndex = 7
            Me.cmdEliminar.Text = "Eliminar expediente"
            Me.cmdEliminar.Visible = False
            '
            'GroupBox2
            '
            Me.GroupBox2.Controls.Add(Me.Label6)
            Me.GroupBox2.Controls.Add(Me.Label5)
            Me.GroupBox2.Controls.Add(Me.Label4)
            Me.GroupBox2.Controls.Add(Me.Label3)
            Me.GroupBox2.Controls.Add(Me.Label2)
            Me.GroupBox2.Controls.Add(Me.cmdFiltrar)
            Me.GroupBox2.Controls.Add(Me.cboVendedor)
            Me.GroupBox2.Controls.Add(Me.cboCosto)
            Me.GroupBox2.Controls.Add(Me.cboProveedor)
            Me.GroupBox2.Controls.Add(Me.cboTiqueteador)
            Me.GroupBox2.Controls.Add(Me.cboEmpleado)
            Me.GroupBox2.Location = New System.Drawing.Point(9, 45)
            Me.GroupBox2.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.GroupBox2.Name = "GroupBox2"
            Me.GroupBox2.Padding = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.GroupBox2.Size = New System.Drawing.Size(895, 53)
            Me.GroupBox2.TabIndex = 8
            Me.GroupBox2.TabStop = False
            '
            'Label6
            '
            Me.Label6.Location = New System.Drawing.Point(670, 11)
            Me.Label6.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label6.Name = "Label6"
            Me.Label6.Size = New System.Drawing.Size(90, 15)
            Me.Label6.TabIndex = 10
            Me.Label6.Text = "Proveedor"
            '
            'Label5
            '
            Me.Label5.Location = New System.Drawing.Point(504, 11)
            Me.Label5.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label5.Name = "Label5"
            Me.Label5.Size = New System.Drawing.Size(90, 15)
            Me.Label5.TabIndex = 9
            Me.Label5.Text = "Tiqueteador"
            '
            'Label4
            '
            Me.Label4.Location = New System.Drawing.Point(284, 11)
            Me.Label4.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label4.Name = "Label4"
            Me.Label4.Size = New System.Drawing.Size(90, 15)
            Me.Label4.TabIndex = 8
            Me.Label4.Text = "Vendedor"
            '
            'Label3
            '
            Me.Label3.Location = New System.Drawing.Point(152, 11)
            Me.Label3.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label3.Name = "Label3"
            Me.Label3.Size = New System.Drawing.Size(90, 15)
            Me.Label3.TabIndex = 7
            Me.Label3.Text = "ID Empleados"
            '
            'Label2
            '
            Me.Label2.Location = New System.Drawing.Point(10, 10)
            Me.Label2.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(90, 15)
            Me.Label2.TabIndex = 6
            Me.Label2.Text = "Centros de costo"
            '
            'cmdFiltrar
            '
            Me.cmdFiltrar.Location = New System.Drawing.Point(832, 25)
            Me.cmdFiltrar.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.cmdFiltrar.Name = "cmdFiltrar"
            Me.cmdFiltrar.Size = New System.Drawing.Size(55, 22)
            Me.cmdFiltrar.TabIndex = 5
            Me.cmdFiltrar.Text = "Filtrar"
            Me.cmdFiltrar.UseVisualStyleBackColor = True
            '
            'cboVendedor
            '
            Me.cboVendedor.DropDownWidth = 300
            Me.cboVendedor.FormattingEnabled = True
            Me.cboVendedor.Location = New System.Drawing.Point(284, 26)
            Me.cboVendedor.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.cboVendedor.Name = "cboVendedor"
            Me.cboVendedor.Size = New System.Drawing.Size(210, 21)
            Me.cboVendedor.TabIndex = 4
            '
            'cboCosto
            '
            Me.cboCosto.DropDownWidth = 300
            Me.cboCosto.FormattingEnabled = True
            Me.cboCosto.Location = New System.Drawing.Point(10, 25)
            Me.cboCosto.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.cboCosto.Name = "cboCosto"
            Me.cboCosto.Size = New System.Drawing.Size(134, 21)
            Me.cboCosto.TabIndex = 3
            '
            'cboProveedor
            '
            Me.cboProveedor.DropDownWidth = 300
            Me.cboProveedor.FormattingEnabled = True
            Me.cboProveedor.Location = New System.Drawing.Point(670, 27)
            Me.cboProveedor.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.cboProveedor.Name = "cboProveedor"
            Me.cboProveedor.Size = New System.Drawing.Size(158, 21)
            Me.cboProveedor.TabIndex = 2
            '
            'cboTiqueteador
            '
            Me.cboTiqueteador.DropDownWidth = 300
            Me.cboTiqueteador.FormattingEnabled = True
            Me.cboTiqueteador.Location = New System.Drawing.Point(504, 27)
            Me.cboTiqueteador.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.cboTiqueteador.Name = "cboTiqueteador"
            Me.cboTiqueteador.Size = New System.Drawing.Size(162, 21)
            Me.cboTiqueteador.TabIndex = 1
            '
            'cboEmpleado
            '
            Me.cboEmpleado.DropDownWidth = 300
            Me.cboEmpleado.FormattingEnabled = True
            Me.cboEmpleado.Location = New System.Drawing.Point(152, 26)
            Me.cboEmpleado.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.cboEmpleado.Name = "cboEmpleado"
            Me.cboEmpleado.Size = New System.Drawing.Size(128, 21)
            Me.cboEmpleado.TabIndex = 0
            '
            'ErrP
            '
            Me.ErrP.ContainerControl = Me
            '
            'btnNothing
            '
            Me.btnNothing.Location = New System.Drawing.Point(445, 434)
            Me.btnNothing.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.btnNothing.Name = "btnNothing"
            Me.btnNothing.Size = New System.Drawing.Size(1, 1)
            Me.btnNothing.TabIndex = 9
            Me.btnNothing.Text = "Button1"
            Me.btnNothing.UseVisualStyleBackColor = True
            '
            'frmFilesfromCustomer
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.ClientSize = New System.Drawing.Size(939, 401)
            Me.Controls.Add(Me.btnNothing)
            Me.Controls.Add(Me.GroupBox2)
            Me.Controls.Add(Me.cmdEliminar)
            Me.Controls.Add(Me.GroupBox1)
            Me.Controls.Add(Me.lblCustomer)
            Me.Controls.Add(Me.txtCustomer)
            Me.Controls.Add(Me.cmdOk)
            Me.Controls.Add(Me.CmdCancel)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
            Me.Name = "frmFilesfromCustomer"
            Me.Text = "Expedientes de Cliente"
            CType(Me.dgFilesFromCustomer, System.ComponentModel.ISupportInitialize).EndInit()
            Me.GroupBox1.ResumeLayout(False)
            Me.Panel2.ResumeLayout(False)
            CType(Me.dgExpediente, System.ComponentModel.ISupportInitialize).EndInit()
            Me.Panel1.ResumeLayout(False)
            Me.GroupBox2.ResumeLayout(False)
            CType(Me.ErrP, System.ComponentModel.ISupportInitialize).EndInit()
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

#End Region
        Public File As Object
        Public DsFiles As DataSet
        Public OkResponse As Boolean
        Public CustomerName As String
        Public dtVendedor As DataTable
        Public dtTiqueteador As DataTable
        Public CustomerId As Int64
        Public booCCost As Integer
        Public booIDE As Integer
        Private dsGrid As DataSet
        Private oParams As Collection




        Private Sub frmFilesfromCustomer_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            txtCustomer.Text = CustomerName

            ''''''''''''''''''''''''''''''''''''''''
            Dim dtVendedor1 As New DataTable()
            Dim newRow1 As DataRow = dtVendedor1.NewRow()
            dtVendedor1.Columns.Add("ID", System.Type.GetType("System.Int32"))
            dtVendedor1.Columns.Add("NAME", System.Type.GetType("System.String"))
            newRow1("ID") = "0"
            newRow1("NAME") = "Todos"
            dtVendedor1.Rows.Add(newRow1)

            Dim workRow() As DataRow
            workRow = dtVendedor.Select()
            Dim i As New Integer
            For i = 0 To workRow.GetLength(0) - 1
                dtVendedor1.ImportRow(workRow(i))
            Next
            Me.cboVendedor.DataSource = dtVendedor1
            cboVendedor.ValueMember = "ID"
            cboVendedor.DisplayMember = "NAME"


            Dim dtTiqueteador1 As New DataTable()
            Dim newRow2 As DataRow = dtTiqueteador1.NewRow()
            dtTiqueteador1.Columns.Add("ID", System.Type.GetType("System.Int32"))
            dtTiqueteador1.Columns.Add("NAME", System.Type.GetType("System.String"))
            newRow2("ID") = "0"
            newRow2("NAME") = "Todos"
            dtTiqueteador1.Rows.Add(newRow2)

            Dim workRow1() As DataRow
            workRow1 = dtTiqueteador.Select()
            For i = 0 To workRow1.GetLength(0) - 1
                dtTiqueteador1.ImportRow(workRow1(i))
            Next
            Me.cboTiqueteador.DataSource = dtTiqueteador1
            cboTiqueteador.ValueMember = "ID"
            cboTiqueteador.DisplayMember = "NAME"

            LoadCustomerCbo()
            If Me.booCCost = 0 Then
                Me.cboCosto.Enabled = False
            End If
            If Me.booIDE = 0 Then
                Me.cboEmpleado.Enabled = False
            End If


            ''''''''''''''''''''''''''''''''''''''''


            'DsFiles.Tables(1).TableName = "Detalles"
            'dgFilesFromCustomer.DataSource = DsFiles.Tables(0)
            'With dgFilesFromCustomer.TableStyles(0)
            '    .MappingName = DsFiles.Tables(0).TableName
            '    .GridColumnStyles(0).MappingName = "ID"
            '    .GridColumnStyles(1).MappingName = "Record"
            '    .GridColumnStyles(2).MappingName = "CreationDate"
            '    .GridColumnStyles(3).MappingName = "Customer"
            '    .GridColumnStyles(4).MappingName = "Name"
            'End With

            'With dgFilesFromCustomer.TableStyles(1)
            '    .MappingName = DsFiles.Tables(1).TableName
            '    .GridColumnStyles(0).MappingName = "Description"
            '    .GridColumnStyles(1).MappingName = "Titular"
            '    .GridColumnStyles(2).MappingName = "AmadeusValidationValue"
            '    .GridColumnStyles(3).MappingName = "Fare"
            '    .GridColumnStyles(4).MappingName = "FarewithTaxes"
            'End With


        End Sub


        Private Function LoadCustomerCbo()

            Dim objDb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
            Dim dsCExtendedProperties As DataSet
            'Dim intTables As Integer
            oParams = New Collection
            objDb.UDLFile = System.Environment.SystemDirectory & "/databasesConnections/" & gstrBackOfficeUDLName
            objDb.SPName = "sp_list_Cust_ExtendedProperties"
            objDb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

            AddParameter("@bReasonCode", 0, DbType.Boolean)
            AddParameter("@bCCenter", 1, DbType.Boolean)
            AddParameter("@bEmployeeId", 1, DbType.Boolean)
            AddParameter("@CUSTOMERID", Me.CustomerId, DbType.Int64)

            If objDb.ExecuteSP(oParams) Then

                dsCExtendedProperties = objDb.Dataset

                Dim dtCC As New DataTable()
                dtCC.Columns.Add("ID", System.Type.GetType("System.Int32"))
                dtCC.Columns.Add("NAME", System.Type.GetType("System.String"))
                Dim newRow1 As DataRow = dtCC.NewRow()
                newRow1("ID") = "0"
                newRow1("NAME") = "Todos"
                dtCC.Rows.Add(newRow1)
                Dim workRow() As DataRow
                workRow = dsCExtendedProperties.Tables(0).Select()
                Dim i As New Integer
                For i = 0 To workRow.GetLength(0) - 1
                    newRow1 = dtCC.NewRow()
                    newRow1("ID") = workRow(i)("ID")
                    newRow1("NAME") = workRow(i)("CCName")
                    dtCC.Rows.Add(newRow1)
                Next
                Me.cboCosto.DataSource = dtCC
                cboCosto.ValueMember = "ID"
                cboCosto.DisplayMember = "NAME"

                Dim dtID As New DataTable()
                dtID.Columns.Add("ID", System.Type.GetType("System.Int32"))
                dtID.Columns.Add("NAME", System.Type.GetType("System.String"))
                Dim newRow2 As DataRow = dtID.NewRow()
                newRow2("ID") = "0"
                newRow2("NAME") = "Todos"
                dtID.Rows.Add(newRow2)

                Dim workRow1() As DataRow
                workRow1 = dsCExtendedProperties.Tables(1).Select()
                For i = 0 To workRow1.GetLength(0) - 1
                    newRow2 = dtID.NewRow()
                    newRow2("ID") = workRow1(i)("ID")
                    newRow2("NAME") = workRow1(i)("EmpId")
                    dtID.Rows.Add(newRow2)
                Next
                Me.cboEmpleado.DataSource = dtID
                cboEmpleado.ValueMember = "ID"
                cboEmpleado.DisplayMember = "NAME"

                ''''
                Dim oSupplier As New Suppliers.clsSuppliers
                oSupplier.UdlFileName = gstrBackOfficeUDLName
                oSupplier.ThirdParty.TravelAgencyBranchID = gintTravelAgencyBranchID
                Dim dssuppliers As DataSet = oSupplier.ListtoFilesFromCustomer(-1)
                oSupplier = Nothing

                Dim dtProv As New DataTable()
                dtProv.Columns.Add("ID", System.Type.GetType("System.Int32"))
                dtProv.Columns.Add("NAME", System.Type.GetType("System.String"))
                Dim newRow3 As DataRow = dtProv.NewRow()
                newRow3("ID") = "0"
                newRow3("NAME") = "Todos"
                dtProv.Rows.Add(newRow3)

                Dim workRow3() As DataRow
                workRow3 = dssuppliers.Tables(0).Select()
                For i = 0 To workRow3.GetLength(0) - 1
                    newRow3 = dtProv.NewRow()
                    newRow3("ID") = workRow3(i)("SupplierID")
                    newRow3("NAME") = workRow3(i)("Name")
                    dtProv.Rows.Add(newRow3)
                Next
                Me.cboProveedor.DataSource = dtProv
                cboProveedor.ValueMember = "ID"
                cboProveedor.DisplayMember = "NAME"

            End If

        End Function

        Private Overloads Function AddParameter(ByVal Name As String, ByVal Value As Object, ByVal Type As DbType)
            Dim oParam As New SqlClient.SqlParameter(Name, Value)
            oParam.DbType = Type
            oParams.Add(oParam)
        End Function

        Private Sub dgFilesFromCustomer_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles dgFilesFromCustomer.DoubleClick
            LoadFile()
        End Sub

        Private Sub cmdOk_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdOk.Click

            Dim oFile As Billing.clsFile, i As Integer
            Dim Ids As String = ""
            Dim workRow() As DataRow
            Dim strLastId As String = ""
            Dim arrFileIds As New ArrayList
            workRow = dsGrid.Tables(0).Select("Facturar = True")

            'Dim i As New Integer
            For i = 0 To workRow.GetLength(0) - 1



            Next
            oFile = New Billing.clsFile
            oFile.UdlFileName = gstrBackOfficeUDLName
            For i = 0 To workRow.GetLength(0) - 1
                Ids += Format(Convert.ToInt32(workRow(i)("ID").ToString().Trim()), "00000000")
                Dim intIdTa As Integer
                Dim intIDFee As Integer
                If oFile.ValidateIftktExistsTA(workRow(i)("Documento"), CInt(workRow(i)("Consecutivo")), intIdTa) Then
                    Ids += AddCustomerT(CInt(workRow(i)("ID")))
                Else
                    If intIdTa > 0 Then
                        Ids += Format(intIdTa, "00000000")
                    End If
                End If
                If oFile.ValidateIftktExistsFEE(workRow(i)("Documento"), CInt(workRow(i)("Consecutivo")), intIDFee) Then
                    Ids += AddCustomerFeea(CInt(workRow(i)("ID")))
                Else
                    If intIDFee > 0 Then
                        Ids += Format(intIDFee, "00000000")
                    End If
                End If





            Next



            'If Ids.Length <= 260 Then
            'If val(Ids)>0
            If Not String.IsNullOrEmpty(Ids) Then

                oFile.STRFILEIDS = Ids



                Try
                    oFile.LoadFromExp()
                    File = oFile.FileStructure
                    OkResponse = True
                    Me.Hide()
                Catch ex As Exception
                    MessageBox.Show("Imposible Cargar Expediente", "Expedientes", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    OkResponse = False
                End Try

            End If
            'Else
            '    ErrP.SetError(Me.cmdOk, "Ha sobrepasado la cantidad de Items posibles, solo se cargo hasta el Expediente No. " & strLastId & vbCrLf & "Por favor seleccione menos Expedientes"
            '                   )
            '    Exit Sub

            'End If


        End Sub
        Private Function AddCustomerT(ByVal intFileDetailID As Integer) As String
            Dim dsDatos As New DataSet
            ' Dim oReference As New Billing.clsReference
            Dim intIndice As Integer
            Dim strResult As String
            ' oReference.UdlFileName = gstrBackOfficeUDLName
            '   oReference.TravelAgencyBranchId = gintTravelAgencyBranchID

            '  dsDatos = oReference.ObtenerFileDetailsID(intFileID)

            '   Dim drResult As DataRow
            Dim objTA As TaFeeCalc.ClsTAFee
            '  Dim intFileDetailID As Integer
            '   Dim strAmadeusValidationValue As String

            'For Each drResult In dsDatos.Tables(0).Rows
            objTA = New TaFeeCalc.ClsTAFee
            objTA.IsDA = False
            ' intFileDetailID = drResult.Item("ID")
            'strAmadeusValidationValue = drResult.Item("AmadeusValidationValue")
            'If Not strAmadeusValidationValue.Contains("/") Then
            '    If Not strAmadeusValidationValue.Contains("*") Then
            objTA.FileDetailID = intFileDetailID

            objTA.UdlFileName = gstrBackOfficeUDLName
            objTA.Ta = 1
            If objTA.Ta Then
                objTA.Process()
                If objTA.IDTa <> 0 Then
                    strResult += Format(Convert.ToInt32(objTA.IDTa.ToString().Trim()), "00000000")
                End If

            End If
            '    End If
            'End If

            'Next

            Return strResult

        End Function
        Private Function AddCustomerFeea(ByVal intFileDetailID As Integer) As String
            Dim dsDatos As New DataSet
            ' Dim oReference As New Billing.clsReference
            Dim intIndice As Integer
            Dim strResult As String
            ' oReference.UdlFileName = gstrBackOfficeUDLName
            '   oReference.TravelAgencyBranchId = gintTravelAgencyBranchID

            '  dsDatos = oReference.ObtenerFileDetailsID(intFileID)

            '   Dim drResult As DataRow
            Dim objTA As TaFeeCalc.ClsTAFee
            '  Dim intFileDetailID As Integer
            '   Dim strAmadeusValidationValue As String

            'For Each drResult In dsDatos.Tables(0).Rows
            objTA = New TaFeeCalc.ClsTAFee
            objTA.IsDA = False
            ' intFileDetailID = drResult.Item("ID")
            'strAmadeusValidationValue = drResult.Item("AmadeusValidationValue")
            'If Not strAmadeusValidationValue.Contains("/") Then
            '    If Not strAmadeusValidationValue.Contains("*") Then
            objTA.FileDetailID = intFileDetailID
            objTA.UdlFileName = gstrBackOfficeUDLName
            objTA.Ta = 1
            If objTA.Ta Then
                objTA.ProcessFEE()
                If objTA.IDFee <> 0 Then
                    strResult += Format(Convert.ToInt32(objTA.IDFee.ToString().Trim()), "00000000")
                End If

            End If
            '    End If
            'End If

            'Next

            Return strResult

        End Function
        Private Sub LoadFile()
            Dim oFile As Billing.clsFile
            Dim Ids As String
            Dim i As Integer
            Try

                If Not IsNothing(dgFilesFromCustomer.CurrentCell.RowNumber) Then
                    For i = 0 To DsFiles.Tables(0).Rows.Count - 1
                        If dgFilesFromCustomer.IsSelected(i) Then
                            If dgFilesFromCustomer.Item(i, 0) <> 0 Then _
                                      'Ids += Format(dgFilesFromCustomer.Item(i, 0), "00000")
                                Ids += Format(dgFilesFromCustomer.Item(i, 0), "000000000000")
                            End If
                        End If
                    Next
                    If Val(Ids) <> 0 Then
                        oFile = New Billing.clsFile
                        oFile.Id = CInt(Mid(Ids, 1, 12))
                        'oFile.Id = CInt(Ids)
                        oFile.STRFILEIDS = Ids
                        oFile.UdlFileName = gstrBackOfficeUDLName
                        Try
                            oFile.Load()
                            File = oFile.FileStructure
                            OkResponse = True
                            Me.Hide()
                        Catch ex As Exception
                            MessageBox.Show("Imposible Cargar Expediente", "Expedientes", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                            OkResponse = False
                        End Try
                    End If
                Else
                    MessageBox.Show("No se ha seleccionado ningun Expediente", "Expedientes", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    OkResponse = False
                End If
            Catch ex As Exception
                MessageBox.Show("Debe seleccionar el o los encabezados de Expediente", "Expedientes", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                OkResponse = False
            End Try

        End Sub
        Public Sub AutomatedLoadFile(ByVal mFileIDs As ArrayList)
            Dim oFile As Billing.clsFile
            Dim Ids As String
            Dim i As Integer
            Try
                For i = 0 To mFileIDs.Count - 1
                    If Convert.ToInt32(mFileIDs(i)) <> 0 Then
                        Ids += Format(Convert.ToInt32(mFileIDs(i)), "00000000")
                    End If

                Next

                If Not String.IsNullOrEmpty(Ids) Then
                    oFile = New Billing.clsFile
                    oFile.Id = CInt(Mid(Ids, 1, 8))
                    'oFile.Id = CInt(Ids)
                    oFile.STRFILEIDS = Ids
                    oFile.UdlFileName = gstrBackOfficeUDLName
                    Try
                        oFile.Load()
                        File = oFile.FileStructure
                        OkResponse = True
                        Me.Hide()
                    Catch ex As Exception
                        MessageBox.Show("Imposible Cargar Expediente", "Expedientes", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        OkResponse = False
                    End Try
                End If


            Catch ex As Exception
                MessageBox.Show("Debe seleccionar el o los encabezados de Expediente", "Expedientes", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                OkResponse = False
            End Try

        End Sub


        Private Sub CmdCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdCancel.Click
            OkResponse = False
            Me.Hide()
        End Sub


        Private Sub dgFilesFromCustomer_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles dgFilesFromCustomer.Click
            Me.cmdEliminar.Enabled = True
        End Sub

        Private Sub cmdEliminar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmdEliminar.Click
            Dim oFile As Billing.clsFile
            Dim iRow As Integer
            Dim Ids As String
            iRow = dgFilesFromCustomer.CurrentCell.RowNumber
            Ids = Format(dgFilesFromCustomer.Item(iRow, 0), "00000")
            'MsgBox("Expediente seleccionado: " & Ids)
            oFile = New Billing.clsFile
            oFile.UdlFileName = gstrBackOfficeUDLName
            oFile.Id = Ids
            If oFile.DeleteFile(Ids) Then
                MsgBox("Expediente no fué eliminado")
            Else
                MsgBox("Expediente eliminado satisfactoriamente")
            End If
            Me.Hide()
        End Sub

        Private Sub dgFilesFromCustomer_Navigate(ByVal sender As System.Object, ByVal ne As System.Windows.Forms.NavigateEventArgs) Handles dgFilesFromCustomer.Navigate

        End Sub

        Private Sub cmdFiltrar_Click(sender As System.Object, e As System.EventArgs) Handles cmdFiltrar.Click

            Dim objDb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
            'Dim dsGrid As DataSet
            'Dim intTables As Integer
            oParams = New Collection
            objDb.UDLFile = System.Environment.SystemDirectory & "/databasesConnections/" & gstrBackOfficeUDLName
            objDb.SPName = "sp_ListFileFac"
            objDb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

            AddParameter("@CustomerId", Me.CustomerId, DbType.Int64)
            AddParameter("@CCostCenterId", Me.cboCosto.SelectedValue, DbType.Int32)
            AddParameter("@CEmyId", Me.cboEmpleado.SelectedValue, DbType.Int32)
            AddParameter("@Vendedor", Me.cboVendedor.SelectedValue, DbType.Int32)
            AddParameter("@Tktador", Me.cboTiqueteador.SelectedValue, DbType.Int32)
            AddParameter("@Prov", Me.cboProveedor.SelectedValue, DbType.Int32)

            If objDb.ExecuteSP(oParams) Then
                dsGrid = objDb.Dataset
                'Dim dtRow As DataRow
                'For Each dtRow In dsGrid.Tables(0).Rows
                '    AddCustomerTAFeea(CInt(dtRow.Item("Consecutivo")))
                'Next



                'oParams = New Collection
                'objDb.UDLFile = System.Environment.SystemDirectory & "/databasesConnections/" & gstrBackOfficeUDLName
                'objDb.SPName = "sp_ListFileFac"
                'objDb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

                ''AddParameter("@CustomerId", Me.CustomerId, DbType.Int64)
                ''AddParameter("@CCostCenterId", Me.cboCosto.SelectedValue, DbType.Int32)
                ''AddParameter("@CEmyId", Me.cboEmpleado.SelectedValue, DbType.Int32)
                ''AddParameter("@Vendedor", Me.cboVendedor.SelectedValue, DbType.Int32)
                ''AddParameter("@Tktador", Me.cboTiqueteador.SelectedValue, DbType.Int32)
                ''AddParameter("@Prov", Me.cboProveedor.SelectedValue, DbType.Int32)

                'If objDb.ExecuteSP(oParams) Then
                '    dsGrid = objDb.Dataset







                Me.dgExpediente.DataSource = dsGrid.Tables(0)
                Me.dgExpediente.TableStyles(0).MappingName = dsGrid.Tables(0).TableName
                Me.dgExpediente.TableStyles(0).GridColumnStyles(0).MappingName = "Fecha"
                Me.dgExpediente.TableStyles(0).GridColumnStyles(1).MappingName = "PNR"
                Me.dgExpediente.TableStyles(0).GridColumnStyles(2).MappingName = "Consecutivo"
                Me.dgExpediente.TableStyles(0).GridColumnStyles(3).MappingName = "Producto"
                Me.dgExpediente.TableStyles(0).GridColumnStyles(4).MappingName = "Titular"
                Me.dgExpediente.TableStyles(0).GridColumnStyles(5).MappingName = "Documento"
                Me.dgExpediente.TableStyles(0).GridColumnStyles(6).MappingName = "CentroCosto"
                Me.dgExpediente.TableStyles(0).GridColumnStyles(7).MappingName = "IDEmpleados"
                Me.dgExpediente.TableStyles(0).GridColumnStyles(8).MappingName = "Vendedor"
                Me.dgExpediente.TableStyles(0).GridColumnStyles(9).MappingName = "Tiqueteador"
                Me.dgExpediente.TableStyles(0).GridColumnStyles(10).MappingName = "Tarifa"
                Me.dgExpediente.TableStyles(0).GridColumnStyles(11).MappingName = "Total"
                Me.dgExpediente.TableStyles(0).GridColumnStyles(12).MappingName = "Facturar"
                Me.dgExpediente.TableStyles(0).GridColumnStyles(13).MappingName = "Id"

                'End If
            End If


        End Sub
        Private Sub btnDesmarcar_Click(sender As System.Object, e As System.EventArgs) Handles btnDesmarcar.Click
            Dim row As DataRow

            For Each row In dsGrid.Tables(0).Rows
                row.Item("Facturar") = False
            Next
            dgExpediente.Refresh()
            Me.btnMarcar.Visible = True
            Me.btnDesmarcar.Visible = False
        End Sub

        Private Sub btnMarcar_Click(sender As System.Object, e As System.EventArgs) Handles btnMarcar.Click
            Dim row As DataRow
            For Each row In dsGrid.Tables(0).Rows
                row.Item("Facturar") = True
            Next
            dgExpediente.Refresh()
            Me.btnMarcar.Visible = False
            Me.btnDesmarcar.Visible = True
        End Sub

       

    End Class
End Namespace

