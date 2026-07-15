<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmCargueInicialTercerosSaldos
    Inherits IntegraMenuUserC.IntegraForm

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim TreeNode1 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Contables")
        Dim TreeNode2 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Cartera")
        Dim TreeNode3 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Depósitos")
        Dim TreeNode4 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Vendedores")
        Dim TreeNode5 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Tiqueteadores")
        Dim TreeNode6 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Clientes", New System.Windows.Forms.TreeNode() {TreeNode4, TreeNode5})
        Dim TreeNode7 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Proveedores")
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.SplitContainer1 = New System.Windows.Forms.SplitContainer()
        Me.Label1 = New IntegraMenuUserC.uscLabel()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.gbCriterio = New System.Windows.Forms.GroupBox()
        Me.rbSoloNuevos = New System.Windows.Forms.RadioButton()
        Me.rbIngresarYactualizar = New System.Windows.Forms.RadioButton()
        Me.Label2 = New IntegraMenuUserC.uscLabel()
        Me.btnCargarPlantilla = New IntegraMenuUserC.uscIntegraBoton()
        Me.txtXLS_Path = New System.Windows.Forms.TextBox()
        Me.btnCancelar = New IntegraMenuUserC.uscIntegraBoton()
        Me.btnAceptar = New IntegraMenuUserC.uscIntegraBoton()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.rbSaldos = New System.Windows.Forms.RadioButton()
        Me.rbTerceros = New System.Windows.Forms.RadioButton()
        Me.gbSaldos = New System.Windows.Forms.GroupBox()
        Me.LinkLabel2 = New System.Windows.Forms.LinkLabel()
        Me.tvSaldos = New System.Windows.Forms.TreeView()
        Me.gbTerceros = New System.Windows.Forms.GroupBox()
        Me.tvTerceros = New System.Windows.Forms.TreeView()
        Me.LinkLabel1 = New System.Windows.Forms.LinkLabel()
        Me.ofdXLS = New System.Windows.Forms.OpenFileDialog()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Label3 = New IntegraMenuUserC.uscLabel()
        Me.dgvResultado = New System.Windows.Forms.DataGridView()
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.ofdPlantillaNueva = New System.Windows.Forms.OpenFileDialog()
        CType(Me.SplitContainer1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer1.Panel1.SuspendLayout()
        Me.SplitContainer1.Panel2.SuspendLayout()
        Me.SplitContainer1.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gbCriterio.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.gbSaldos.SuspendLayout()
        Me.gbTerceros.SuspendLayout()
        Me.Panel1.SuspendLayout()
        CType(Me.dgvResultado, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'SplitContainer1
        '
        Me.SplitContainer1.Location = New System.Drawing.Point(1, 4)
        Me.SplitContainer1.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.SplitContainer1.Name = "SplitContainer1"
        Me.SplitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal
        '
        'SplitContainer1.Panel1
        '
        Me.SplitContainer1.Panel1.BackColor = System.Drawing.Color.White
        Me.SplitContainer1.Panel1.Controls.Add(Me.Label1)
        Me.SplitContainer1.Panel1.Controls.Add(Me.PictureBox1)
        '
        'SplitContainer1.Panel2
        '
        Me.SplitContainer1.Panel2.BackColor = System.Drawing.Color.White
        Me.SplitContainer1.Panel2.Controls.Add(Me.gbCriterio)
        Me.SplitContainer1.Panel2.Controls.Add(Me.Label2)
        Me.SplitContainer1.Panel2.Controls.Add(Me.btnCargarPlantilla)
        Me.SplitContainer1.Panel2.Controls.Add(Me.txtXLS_Path)
        Me.SplitContainer1.Panel2.Controls.Add(Me.btnCancelar)
        Me.SplitContainer1.Panel2.Controls.Add(Me.btnAceptar)
        Me.SplitContainer1.Panel2.Controls.Add(Me.GroupBox1)
        Me.SplitContainer1.Size = New System.Drawing.Size(677, 553)
        Me.SplitContainer1.SplitterDistance = 169
        Me.SplitContainer1.SplitterWidth = 5
        Me.SplitContainer1.TabIndex = 1
        '
        'Label1
        '
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(347, 43)
        Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(315, 80)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "Carga Automática de Terceros y Saldos Iniciales a ATIG - Finance" &
    "nt"
        '
        'PictureBox1
        '
        Me.PictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox1.Image = Global.BackOffice.My.Resources.Resources.CargueTercerosPequeño
        Me.PictureBox1.Location = New System.Drawing.Point(15, 11)
        Me.PictureBox1.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(289, 150)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 0
        Me.PictureBox1.TabStop = False
        '
        'gbCriterio
        '
        Me.gbCriterio.Controls.Add(Me.rbSoloNuevos)
        Me.gbCriterio.Controls.Add(Me.rbIngresarYactualizar)
        Me.gbCriterio.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gbCriterio.Location = New System.Drawing.Point(15, 276)
        Me.gbCriterio.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.gbCriterio.Name = "gbCriterio"
        Me.gbCriterio.Padding = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.gbCriterio.Size = New System.Drawing.Size(351, 92)
        Me.gbCriterio.TabIndex = 6
        Me.gbCriterio.TabStop = False
        Me.gbCriterio.Text = "Criterio de Cargue Terceros"
        '
        'rbSoloNuevos
        '
        Me.rbSoloNuevos.AutoSize = True
        Me.rbSoloNuevos.Checked = True
        Me.rbSoloNuevos.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rbSoloNuevos.Location = New System.Drawing.Point(16, 31)
        Me.rbSoloNuevos.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.rbSoloNuevos.Name = "rbSoloNuevos"
        Me.rbSoloNuevos.Size = New System.Drawing.Size(165, 21)
        Me.rbSoloNuevos.TabIndex = 4
        Me.rbSoloNuevos.TabStop = True
        Me.rbSoloNuevos.Text = "Solo Ingresar Nuevos"
        Me.rbSoloNuevos.UseVisualStyleBackColor = True
        '
        'rbIngresarYactualizar
        '
        Me.rbIngresarYactualizar.AutoSize = True
        Me.rbIngresarYactualizar.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rbIngresarYactualizar.Location = New System.Drawing.Point(16, 59)
        Me.rbIngresarYactualizar.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.rbIngresarYactualizar.Name = "rbIngresarYactualizar"
        Me.rbIngresarYactualizar.Size = New System.Drawing.Size(290, 21)
        Me.rbIngresarYactualizar.TabIndex = 3
        Me.rbIngresarYactualizar.Text = "Ingresar Nuevos y/o Actualizar Existentes"
        Me.rbIngresarYactualizar.UseVisualStyleBackColor = True
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(15, 222)
        Me.Label2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(304, 17)
        Me.Label2.TabIndex = 5
        Me.Label2.Text = "Ubicación de la plantilla diligenciada y validada"
        '
        'btnCargarPlantilla
        '
        Me.btnCargarPlantilla.BackColor = System.Drawing.SystemColors.Control
        Me.btnCargarPlantilla.BackgroundImage = Global.BackOffice.My.Resources.Resources.excel
        Me.btnCargarPlantilla.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnCargarPlantilla.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnCargarPlantilla.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCargarPlantilla.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.btnCargarPlantilla.Location = New System.Drawing.Point(620, 233)
        Me.btnCargarPlantilla.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.btnCargarPlantilla.Name = "btnCargarPlantilla"
        Me.btnCargarPlantilla.Size = New System.Drawing.Size(41, 37)
        Me.btnCargarPlantilla.TabIndex = 4
        Me.btnCargarPlantilla.UseVisualStyleBackColor = False
        '
        'txtXLS_Path
        '
        Me.txtXLS_Path.Location = New System.Drawing.Point(16, 241)
        Me.txtXLS_Path.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.txtXLS_Path.Name = "txtXLS_Path"
        Me.txtXLS_Path.ReadOnly = True
        Me.txtXLS_Path.Size = New System.Drawing.Size(595, 22)
        Me.txtXLS_Path.TabIndex = 3
        '
        'btnCancelar
        '
        Me.btnCancelar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnCancelar.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCancelar.Location = New System.Drawing.Point(533, 335)
        Me.btnCancelar.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.btnCancelar.Name = "btnCancelar"
        Me.btnCancelar.Size = New System.Drawing.Size(128, 33)
        Me.btnCancelar.TabIndex = 2
        Me.btnCancelar.Text = "Cancelar"
        Me.btnCancelar.UseVisualStyleBackColor = True
        '
        'btnAceptar
        '
        Me.btnAceptar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnAceptar.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAceptar.Location = New System.Drawing.Point(392, 335)
        Me.btnAceptar.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.btnAceptar.Name = "btnAceptar"
        Me.btnAceptar.Size = New System.Drawing.Size(133, 33)
        Me.btnAceptar.TabIndex = 1
        Me.btnAceptar.Text = "Procesar"
        Me.btnAceptar.UseVisualStyleBackColor = True
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.rbSaldos)
        Me.GroupBox1.Controls.Add(Me.rbTerceros)
        Me.GroupBox1.Controls.Add(Me.gbSaldos)
        Me.GroupBox1.Controls.Add(Me.gbTerceros)
        Me.GroupBox1.Location = New System.Drawing.Point(4, 4)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.GroupBox1.Size = New System.Drawing.Size(660, 194)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        '
        'rbSaldos
        '
        Me.rbSaldos.AutoSize = True
        Me.rbSaldos.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rbSaldos.Location = New System.Drawing.Point(340, 17)
        Me.rbSaldos.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.rbSaldos.Name = "rbSaldos"
        Me.rbSaldos.Size = New System.Drawing.Size(131, 22)
        Me.rbSaldos.TabIndex = 3
        Me.rbSaldos.Text = "Saldos Iniciales"
        Me.rbSaldos.UseVisualStyleBackColor = True
        '
        'rbTerceros
        '
        Me.rbTerceros.AutoSize = True
        Me.rbTerceros.Checked = True
        Me.rbTerceros.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rbTerceros.Location = New System.Drawing.Point(12, 17)
        Me.rbTerceros.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.rbTerceros.Name = "rbTerceros"
        Me.rbTerceros.Size = New System.Drawing.Size(89, 22)
        Me.rbTerceros.TabIndex = 2
        Me.rbTerceros.TabStop = True
        Me.rbTerceros.Text = "Terceros"
        Me.rbTerceros.UseVisualStyleBackColor = True
        '
        'gbSaldos
        '
        Me.gbSaldos.Controls.Add(Me.LinkLabel2)
        Me.gbSaldos.Controls.Add(Me.tvSaldos)
        Me.gbSaldos.Enabled = False
        Me.gbSaldos.Location = New System.Drawing.Point(343, 34)
        Me.gbSaldos.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.gbSaldos.Name = "gbSaldos"
        Me.gbSaldos.Padding = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.gbSaldos.Size = New System.Drawing.Size(304, 149)
        Me.gbSaldos.TabIndex = 1
        Me.gbSaldos.TabStop = False
        '
        'LinkLabel2
        '
        Me.LinkLabel2.AutoSize = True
        Me.LinkLabel2.Cursor = System.Windows.Forms.Cursors.Hand
        Me.LinkLabel2.LinkColor = System.Drawing.Color.DodgerBlue
        Me.LinkLabel2.Location = New System.Drawing.Point(128, 124)
        Me.LinkLabel2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.LinkLabel2.Name = "LinkLabel2"
        Me.LinkLabel2.Size = New System.Drawing.Size(160, 17)
        Me.LinkLabel2.TabIndex = 8
        Me.LinkLabel2.TabStop = True
        Me.LinkLabel2.Text = "Obtener Plantilla Saldos"
        '
        'tvSaldos
        '
        Me.tvSaldos.CheckBoxes = True
        Me.tvSaldos.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tvSaldos.Location = New System.Drawing.Point(21, 15)
        Me.tvSaldos.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.tvSaldos.Name = "tvSaldos"
        TreeNode1.Name = "ndContables"
        TreeNode1.Text = "Contables"
        TreeNode2.Name = "ndCartera"
        TreeNode2.Text = "Cartera"
        TreeNode3.Name = "ndDepositos"
        TreeNode3.Text = "Depósitos"
        Me.tvSaldos.Nodes.AddRange(New System.Windows.Forms.TreeNode() {TreeNode1, TreeNode2, TreeNode3})
        Me.tvSaldos.Size = New System.Drawing.Size(260, 104)
        Me.tvSaldos.TabIndex = 1
        '
        'gbTerceros
        '
        Me.gbTerceros.Controls.Add(Me.tvTerceros)
        Me.gbTerceros.Controls.Add(Me.LinkLabel1)
        Me.gbTerceros.Location = New System.Drawing.Point(12, 34)
        Me.gbTerceros.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.gbTerceros.Name = "gbTerceros"
        Me.gbTerceros.Padding = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.gbTerceros.Size = New System.Drawing.Size(308, 149)
        Me.gbTerceros.TabIndex = 0
        Me.gbTerceros.TabStop = False
        '
        'tvTerceros
        '
        Me.tvTerceros.CheckBoxes = True
        Me.tvTerceros.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tvTerceros.Location = New System.Drawing.Point(24, 15)
        Me.tvTerceros.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.tvTerceros.Name = "tvTerceros"
        TreeNode4.Name = "ndVendedores"
        TreeNode4.Text = "Vendedores"
        TreeNode5.Name = "ndTiqueteadores"
        TreeNode5.Text = "Tiqueteadores"
        TreeNode6.Name = "ndClientes"
        TreeNode6.Text = "Clientes"
        TreeNode7.Name = "ndProveedores"
        TreeNode7.Text = "Proveedores"
        Me.tvTerceros.Nodes.AddRange(New System.Windows.Forms.TreeNode() {TreeNode6, TreeNode7})
        Me.tvTerceros.Size = New System.Drawing.Size(260, 104)
        Me.tvTerceros.TabIndex = 0
        '
        'LinkLabel1
        '
        Me.LinkLabel1.AutoSize = True
        Me.LinkLabel1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.LinkLabel1.LinkColor = System.Drawing.Color.DodgerBlue
        Me.LinkLabel1.Location = New System.Drawing.Point(121, 124)
        Me.LinkLabel1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.LinkLabel1.Name = "LinkLabel1"
        Me.LinkLabel1.Size = New System.Drawing.Size(174, 17)
        Me.LinkLabel1.TabIndex = 7
        Me.LinkLabel1.TabStop = True
        Me.LinkLabel1.Text = "Obtener Plantilla Terceros"
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.White
        Me.Panel1.Controls.Add(Me.Label3)
        Me.Panel1.Controls.Add(Me.dgvResultado)
        Me.Panel1.Location = New System.Drawing.Point(1, 565)
        Me.Panel1.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(677, 129)
        Me.Panel1.TabIndex = 2
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(15, 17)
        Me.Label3.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(170, 17)
        Me.Label3.TabIndex = 1
        Me.Label3.Text = "Resultado de la Carga"
        '
        'dgvResultado
        '
        Me.dgvResultado.AllowUserToAddRows = False
        Me.dgvResultado.AllowUserToDeleteRows = False
        Me.dgvResultado.AllowUserToResizeColumns = False
        Me.dgvResultado.AllowUserToResizeRows = False
        Me.dgvResultado.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvResultado.BackgroundColor = System.Drawing.Color.White
        Me.dgvResultado.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Raised
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvResultado.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.dgvResultado.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvResultado.DefaultCellStyle = DataGridViewCellStyle2
        Me.dgvResultado.Enabled = False
        Me.dgvResultado.Location = New System.Drawing.Point(0, 48)
        Me.dgvResultado.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.dgvResultado.MultiSelect = False
        Me.dgvResultado.Name = "dgvResultado"
        Me.dgvResultado.ReadOnly = True
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvResultado.RowHeadersDefaultCellStyle = DataGridViewCellStyle3
        Me.dgvResultado.RowHeadersVisible = False
        Me.dgvResultado.Size = New System.Drawing.Size(677, 81)
        Me.dgvResultado.TabIndex = 0
        '
        'ToolTip1
        '
        Me.ToolTip1.BackColor = System.Drawing.SystemColors.Control
        Me.ToolTip1.IsBalloon = True
        Me.ToolTip1.ToolTipIcon = System.Windows.Forms.ToolTipIcon.Info
        Me.ToolTip1.ToolTipTitle = "Que es esto?"
        '
        'ofdPlantillaNueva
        '
        Me.ofdPlantillaNueva.FileName = "OpenFileDialog1"
        '
        'frmCargueInicialTercerosSaldos
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(681, 559)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.SplitContainer1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
        Me.Margin = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmCargueInicialTercerosSaldos"
        Me.Text = "Carga Automática de Terceros y Saldos Iniciales"
        Me.SplitContainer1.Panel1.ResumeLayout(False)
        Me.SplitContainer1.Panel2.ResumeLayout(False)
        Me.SplitContainer1.Panel2.PerformLayout()
        CType(Me.SplitContainer1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer1.ResumeLayout(False)
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gbCriterio.ResumeLayout(False)
        Me.gbCriterio.PerformLayout()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.gbSaldos.ResumeLayout(False)
        Me.gbSaldos.PerformLayout()
        Me.gbTerceros.ResumeLayout(False)
        Me.gbTerceros.PerformLayout()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.dgvResultado, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
    Friend WithEvents SplitContainer1 As System.Windows.Forms.SplitContainer
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents btnCancelar As IntegraMenuUserC.uscIntegraBoton
    Friend WithEvents btnAceptar As IntegraMenuUserC.uscIntegraBoton
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents rbSaldos As System.Windows.Forms.RadioButton
    Friend WithEvents rbTerceros As System.Windows.Forms.RadioButton
    Friend WithEvents gbSaldos As System.Windows.Forms.GroupBox
    Friend WithEvents tvSaldos As System.Windows.Forms.TreeView
    Friend WithEvents gbTerceros As System.Windows.Forms.GroupBox
    Friend WithEvents tvTerceros As System.Windows.Forms.TreeView
    Friend WithEvents btnCargarPlantilla As IntegraMenuUserC.uscIntegraBoton
    Friend WithEvents txtXLS_Path As System.Windows.Forms.TextBox
    Friend WithEvents ofdXLS As System.Windows.Forms.OpenFileDialog
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents gbCriterio As System.Windows.Forms.GroupBox
    Friend WithEvents rbSoloNuevos As System.Windows.Forms.RadioButton
    Friend WithEvents rbIngresarYactualizar As System.Windows.Forms.RadioButton
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents dgvResultado As System.Windows.Forms.DataGridView
    Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
    Friend WithEvents LinkLabel1 As System.Windows.Forms.LinkLabel
    Friend WithEvents ofdPlantillaNueva As System.Windows.Forms.OpenFileDialog
    Friend WithEvents LinkLabel2 As System.Windows.Forms.LinkLabel
End Class
