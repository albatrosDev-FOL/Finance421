
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports DB_Component_V2
Imports SalesOnline.clsOnline
Imports RCOnline
Imports System.Configuration
'Imports AmadeusLATAM.MBO.AutomatedDocuments.TreasuryRCOnline

Namespace Administration
    Public Class frmOnline
        'Inherits System.Windows.Forms.Form
        Inherits IntegraMenuUserC.ucIntegraBase
        Public Event Desechar(ByVal TagID As Integer)
        Private objParameters As Collection
        Dim Check As Integer
        Dim VendedorValue As Integer
        Dim TiqueteadorValue As Integer
        Dim ActivityDianValue As Integer
        Dim strLogOrg As String
        Friend WithEvents RadButTodo As RadioButton
        Friend WithEvents RadButTarjCr As RadioButton
        Friend WithEvents RadButEfec As RadioButton
        Friend WithEvents UscLabel2 As IntegraMenuUserC.uscLabel
        Friend WithEvents UscLabel1 As IntegraMenuUserC.uscLabel
        Friend WithEvents cboReferencia As ComboBox
        Friend WithEvents cboRegimen As ComboBox
        Dim strLogNew As String

#Region " Windows Form Designer generated code "

        Public Sub New()
            MyBase.New()
            'This call is required by the Windows Form Designer.
            InitializeComponent()
            'Add any initialization after the InitializeComponent() call
        End Sub


#Region "Variable"
        Private mintCustomerID As Integer
        Private Vendedor As Integer
        Private Tiqueteador As Integer
        Private mintRowCount As Integer
        Private mintThirdPartyID As Integer
        Private mdsTravelAgencyBranches As DataSet
        Private blnEdit As Boolean
        Private suser As String
        Private Edita As Boolean = True
        Private checkRadio As RadioButton
        Friend WithEvents btnEliminar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents errObligatorios As System.Windows.Forms.ErrorProvider
        Friend WithEvents tvOfficeID As System.Windows.Forms.TreeView
        Friend WithEvents chkReciboCaja As System.Windows.Forms.CheckBox
        Friend WithEvents chkFactura As System.Windows.Forms.CheckBox
        Friend WithEvents chkClientes As System.Windows.Forms.CheckBox
        Friend WithEvents lblSubProductTA As IntegraMenuUserC.uscLabel
        Public WithEvents cboTA As System.Windows.Forms.ComboBox
        Friend WithEvents chkIvaTA As System.Windows.Forms.CheckBox
        Friend WithEvents chkTA As System.Windows.Forms.CheckBox
        Public WithEvents cboFEE As System.Windows.Forms.ComboBox
        Friend WithEvents chkIvaFEE As System.Windows.Forms.CheckBox
        Friend WithEvents chkFEE As System.Windows.Forms.CheckBox
        Friend WithEvents lblSubProductFEE As IntegraMenuUserC.uscLabel
        Public WithEvents cboDestino As System.Windows.Forms.ComboBox
        Public WithEvents cboTipoViaje As System.Windows.Forms.ComboBox
        Friend WithEvents lblDestino As IntegraMenuUserC.uscLabel
        Friend WithEvents lblTipoVenta As IntegraMenuUserC.uscLabel
        Const CambiaFechaCreacionCliente = 294
#End Region

        Protected Overloads Overrides Sub Dispose(ByVal disposing As Boolean)
            If disposing Then
                If Not (components Is Nothing) Then
                    components.Dispose()
                End If
            End If
            MyBase.Dispose(disposing)
        End Sub
        Friend WithEvents grpTransacciones As System.Windows.Forms.GroupBox
        Friend WithEvents grpTA As System.Windows.Forms.GroupBox
        Friend WithEvents grpFEE As System.Windows.Forms.GroupBox
        Friend WithEvents grpTipoVenta As System.Windows.Forms.GroupBox
        Friend WithEvents grpOfficeID As System.Windows.Forms.GroupBox
        Friend WithEvents btnAgregarOfficeID As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cboSucursal As System.Windows.Forms.ComboBox
        Friend WithEvents lblSucursal As IntegraMenuUserC.uscLabel
        Friend WithEvents btnFirma As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents grpCliente As System.Windows.Forms.GroupBox
        Friend WithEvents cboOcupacion As System.Windows.Forms.ComboBox
        Friend WithEvents cboGrupoEconomico As System.Windows.Forms.ComboBox
        Friend WithEvents cboZona As System.Windows.Forms.ComboBox
        Friend WithEvents cboTipoCliente As System.Windows.Forms.ComboBox
        Friend WithEvents cmdSearchTiqueteador As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdSearchVendedor As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtTiqueteador As System.Windows.Forms.TextBox
        Friend WithEvents txtVendedor As System.Windows.Forms.TextBox
        Public WithEvents cboPais As System.Windows.Forms.ComboBox
        Friend WithEvents cmdSearchActividad As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtActividad As System.Windows.Forms.TextBox
        Friend WithEvents lblZoza As IntegraMenuUserC.uscLabel
        Friend WithEvents lblTiqueteador As IntegraMenuUserC.uscLabel
        Friend WithEvents lblVendedor As IntegraMenuUserC.uscLabel
        Friend WithEvents lblTipoCliente As IntegraMenuUserC.uscLabel
        Friend WithEvents lblgEconomico As IntegraMenuUserC.uscLabel
        Friend WithEvents lblOcupacion As IntegraMenuUserC.uscLabel
        Friend WithEvents lblDIAN As IntegraMenuUserC.uscLabel
        Friend WithEvents lblPais As IntegraMenuUserC.uscLabel

        'Required by the Windows Form Designer
        Private components As System.ComponentModel.IContainer

        'NOTE: The following procedure is required by the Windows Form Designer
        'It can be modified using the Windows Form Designer.  
        'Do not modify it using the code editor.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmOnline))
        Dim grpSucursal As System.Windows.Forms.GroupBox
        Me.grpOfficeID = New System.Windows.Forms.GroupBox()
        Me.btnEliminar = New IntegraMenuUserC.uscIntegraBoton()
        Me.tvOfficeID = New System.Windows.Forms.TreeView()
        Me.btnFirma = New IntegraMenuUserC.uscIntegraBoton()
        Me.btnAgregarOfficeID = New IntegraMenuUserC.uscIntegraBoton()
        Me.cboSucursal = New System.Windows.Forms.ComboBox()
        Me.lblSucursal = New IntegraMenuUserC.uscLabel()
        Me.grpTransacciones = New System.Windows.Forms.GroupBox()
        Me.RadButTodo = New System.Windows.Forms.RadioButton()
        Me.RadButTarjCr = New System.Windows.Forms.RadioButton()
        Me.RadButEfec = New System.Windows.Forms.RadioButton()
        Me.chkReciboCaja = New System.Windows.Forms.CheckBox()
        Me.chkFactura = New System.Windows.Forms.CheckBox()
        Me.chkClientes = New System.Windows.Forms.CheckBox()
        Me.checkRadio = New System.Windows.Forms.RadioButton()
        Me.grpTA = New System.Windows.Forms.GroupBox()
        Me.lblSubProductTA = New IntegraMenuUserC.uscLabel()
        Me.cboTA = New System.Windows.Forms.ComboBox()
        Me.chkIvaTA = New System.Windows.Forms.CheckBox()
        Me.chkTA = New System.Windows.Forms.CheckBox()
        Me.grpFEE = New System.Windows.Forms.GroupBox()
        Me.lblSubProductFEE = New IntegraMenuUserC.uscLabel()
        Me.cboFEE = New System.Windows.Forms.ComboBox()
        Me.chkIvaFEE = New System.Windows.Forms.CheckBox()
        Me.chkFEE = New System.Windows.Forms.CheckBox()
        Me.grpTipoVenta = New System.Windows.Forms.GroupBox()
        Me.cboDestino = New System.Windows.Forms.ComboBox()
        Me.cboTipoViaje = New System.Windows.Forms.ComboBox()
        Me.lblDestino = New IntegraMenuUserC.uscLabel()
        Me.lblTipoVenta = New IntegraMenuUserC.uscLabel()
        Me.grpCliente = New System.Windows.Forms.GroupBox()
        Me.UscLabel2 = New IntegraMenuUserC.uscLabel()
        Me.UscLabel1 = New IntegraMenuUserC.uscLabel()
        Me.cboReferencia = New System.Windows.Forms.ComboBox()
        Me.cboRegimen = New System.Windows.Forms.ComboBox()
        Me.cboOcupacion = New System.Windows.Forms.ComboBox()
        Me.cboGrupoEconomico = New System.Windows.Forms.ComboBox()
        Me.cboZona = New System.Windows.Forms.ComboBox()
        Me.cboTipoCliente = New System.Windows.Forms.ComboBox()
        Me.cmdSearchTiqueteador = New IntegraMenuUserC.uscIntegraBoton()
        Me.cmdSearchVendedor = New IntegraMenuUserC.uscIntegraBoton()
        Me.txtTiqueteador = New System.Windows.Forms.TextBox()
        Me.txtVendedor = New System.Windows.Forms.TextBox()
        Me.cboPais = New System.Windows.Forms.ComboBox()
        Me.cmdSearchActividad = New IntegraMenuUserC.uscIntegraBoton()
        Me.txtActividad = New System.Windows.Forms.TextBox()
        Me.lblZoza = New IntegraMenuUserC.uscLabel()
        Me.lblTiqueteador = New IntegraMenuUserC.uscLabel()
        Me.lblVendedor = New IntegraMenuUserC.uscLabel()
        Me.lblTipoCliente = New IntegraMenuUserC.uscLabel()
        Me.lblgEconomico = New IntegraMenuUserC.uscLabel()
        Me.lblOcupacion = New IntegraMenuUserC.uscLabel()
        Me.lblDIAN = New IntegraMenuUserC.uscLabel()
        Me.lblPais = New IntegraMenuUserC.uscLabel()
        Me.errObligatorios = New System.Windows.Forms.ErrorProvider(Me.components)
        grpSucursal = New System.Windows.Forms.GroupBox()
        grpSucursal.SuspendLayout
        Me.grpOfficeID.SuspendLayout
        Me.grpTransacciones.SuspendLayout
        Me.grpTA.SuspendLayout
        Me.grpFEE.SuspendLayout
        Me.grpTipoVenta.SuspendLayout
        Me.grpCliente.SuspendLayout
        CType(Me.errObligatorios,System.ComponentModel.ISupportInitialize).BeginInit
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
        'grpSucursal
        '
        grpSucursal.Controls.Add(Me.grpOfficeID)
        grpSucursal.Controls.Add(Me.cboSucursal)
        grpSucursal.Controls.Add(Me.lblSucursal)
        grpSucursal.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        grpSucursal.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!)
        grpSucursal.Location = New System.Drawing.Point(13, 71)
        grpSucursal.Name = "grpSucursal"
        grpSucursal.Size = New System.Drawing.Size(439, 277)
        grpSucursal.TabIndex = 10
        grpSucursal.TabStop = false
        grpSucursal.Tag = ""
        grpSucursal.Text = "Sucursal"
        AddHandler grpSucursal.Enter, AddressOf Me.grpSucursal_Enter
        '
        'grpOfficeID
        '
        Me.grpOfficeID.Controls.Add(Me.btnEliminar)
        Me.grpOfficeID.Controls.Add(Me.tvOfficeID)
        Me.grpOfficeID.Controls.Add(Me.btnFirma)
        Me.grpOfficeID.Controls.Add(Me.btnAgregarOfficeID)
        Me.grpOfficeID.Location = New System.Drawing.Point(6, 52)
        Me.grpOfficeID.Name = "grpOfficeID"
        Me.grpOfficeID.Size = New System.Drawing.Size(420, 208)
        Me.grpOfficeID.TabIndex = 3
        Me.grpOfficeID.TabStop = false
        Me.grpOfficeID.Text = "Office ID - Firma"
        Me.grpOfficeID.UseCompatibleTextRendering = true
        '
        'btnEliminar
        '
        Me.btnEliminar.Location = New System.Drawing.Point(42, 171)
        Me.btnEliminar.Name = "btnEliminar"
        Me.btnEliminar.Size = New System.Drawing.Size(75, 23)
        Me.btnEliminar.TabIndex = 7
        Me.btnEliminar.Text = "Eliminar"
        Me.btnEliminar.UseVisualStyleBackColor = true
        '
        'tvOfficeID
        '
        Me.tvOfficeID.AccessibleRole = System.Windows.Forms.AccessibleRole.Window
        Me.tvOfficeID.AllowDrop = true
        Me.tvOfficeID.CheckBoxes = true
        Me.tvOfficeID.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!)
        Me.tvOfficeID.HideSelection = false
        Me.errObligatorios.SetIconAlignment(Me.tvOfficeID, System.Windows.Forms.ErrorIconAlignment.TopRight)
        Me.tvOfficeID.ImeMode = System.Windows.Forms.ImeMode.Katakana
        Me.tvOfficeID.LabelEdit = true
        Me.tvOfficeID.Location = New System.Drawing.Point(17, 25)
        Me.tvOfficeID.Name = "tvOfficeID"
        Me.tvOfficeID.ShowNodeToolTips = true
        Me.tvOfficeID.Size = New System.Drawing.Size(386, 132)
        Me.tvOfficeID.TabIndex = 6
        '
        'btnFirma
        '
        Me.btnFirma.Location = New System.Drawing.Point(301, 171)
        Me.btnFirma.Name = "btnFirma"
        Me.btnFirma.Size = New System.Drawing.Size(102, 23)
        Me.btnFirma.TabIndex = 5
        Me.btnFirma.Text = "Agregar Firma"
        Me.btnFirma.UseVisualStyleBackColor = true
        '
        'btnAgregarOfficeID
        '
        Me.btnAgregarOfficeID.Location = New System.Drawing.Point(192, 171)
        Me.btnAgregarOfficeID.Name = "btnAgregarOfficeID"
        Me.btnAgregarOfficeID.Size = New System.Drawing.Size(103, 23)
        Me.btnAgregarOfficeID.TabIndex = 2
        Me.btnAgregarOfficeID.Text = "Agregar Office ID"
        Me.btnAgregarOfficeID.UseVisualStyleBackColor = true
        '
        'cboSucursal
        '
        Me.cboSucursal.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboSucursal.FormattingEnabled = true
        Me.cboSucursal.Location = New System.Drawing.Point(107, 25)
        Me.cboSucursal.Name = "cboSucursal"
        Me.cboSucursal.Size = New System.Drawing.Size(319, 21)
        Me.cboSucursal.TabIndex = 1
        '
        'lblSucursal
        '
        Me.lblSucursal.AutoSize = true
        Me.lblSucursal.Location = New System.Drawing.Point(20, 28)
        Me.lblSucursal.Name = "lblSucursal"
        Me.lblSucursal.Size = New System.Drawing.Size(81, 13)
        Me.lblSucursal.TabIndex = 0
        Me.lblSucursal.Text = "Sucursal Online"
        '
        'grpTransacciones
        '
        Me.grpTransacciones.Controls.Add(Me.RadButTodo)
        Me.grpTransacciones.Controls.Add(Me.RadButTarjCr)
        Me.grpTransacciones.Controls.Add(Me.RadButEfec)
        Me.grpTransacciones.Controls.Add(Me.chkReciboCaja)
        Me.grpTransacciones.Controls.Add(Me.chkFactura)
        Me.grpTransacciones.Controls.Add(Me.chkClientes)
        Me.grpTransacciones.Location = New System.Drawing.Point(458, 71)
        Me.grpTransacciones.Name = "grpTransacciones"
        Me.grpTransacciones.Size = New System.Drawing.Size(380, 154)
        Me.grpTransacciones.TabIndex = 11
        Me.grpTransacciones.TabStop = false
        Me.grpTransacciones.Tag = ""
        Me.grpTransacciones.Text = "Transacciones Automáticas  a generar"
        '
        'RadButTodo
        '
        Me.RadButTodo.AutoSize = true
        Me.RadButTodo.Location = New System.Drawing.Point(74, 132)
        Me.RadButTodo.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.RadButTodo.Name = "RadButTodo"
        Me.RadButTodo.Size = New System.Drawing.Size(147, 17)
        Me.RadButTodo.TabIndex = 5
        Me.RadButTodo.TabStop = true
        Me.RadButTodo.Tag = "3"
        Me.RadButTodo.Text = "Todas las formas de pago"
        Me.RadButTodo.UseVisualStyleBackColor = true
        '
        'RadButTarjCr
        '
        Me.RadButTarjCr.AutoSize = true
        Me.RadButTarjCr.Location = New System.Drawing.Point(74, 109)
        Me.RadButTarjCr.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.RadButTarjCr.Name = "RadButTarjCr"
        Me.RadButTarjCr.Size = New System.Drawing.Size(94, 17)
        Me.RadButTarjCr.TabIndex = 4
        Me.RadButTarjCr.TabStop = true
        Me.RadButTarjCr.Tag = "1"
        Me.RadButTarjCr.Text = "Tarjeta Crédito"
        Me.RadButTarjCr.UseVisualStyleBackColor = true
        '
        'RadButEfec
        '
        Me.RadButEfec.AutoSize = true
        Me.RadButEfec.Location = New System.Drawing.Point(74, 89)
        Me.RadButEfec.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.RadButEfec.Name = "RadButEfec"
        Me.RadButEfec.Size = New System.Drawing.Size(64, 17)
        Me.RadButEfec.TabIndex = 3
        Me.RadButEfec.TabStop = true
        Me.RadButEfec.Tag = "2"
        Me.RadButEfec.Text = "Efectivo"
        Me.RadButEfec.UseVisualStyleBackColor = true
        '
        'chkReciboCaja
        '
        Me.chkReciboCaja.AutoSize = true
        Me.chkReciboCaja.Location = New System.Drawing.Point(40, 67)
        Me.chkReciboCaja.Name = "chkReciboCaja"
        Me.chkReciboCaja.Size = New System.Drawing.Size(99, 17)
        Me.chkReciboCaja.TabIndex = 2
        Me.chkReciboCaja.Text = "Recibo de Caja"
        Me.chkReciboCaja.UseVisualStyleBackColor = true
        '
        'chkFactura
        '
        Me.chkFactura.AutoSize = true
        Me.chkFactura.Location = New System.Drawing.Point(40, 44)
        Me.chkFactura.Name = "chkFactura"
        Me.chkFactura.Size = New System.Drawing.Size(62, 17)
        Me.chkFactura.TabIndex = 1
        Me.chkFactura.Text = "Factura"
        Me.chkFactura.UseVisualStyleBackColor = true
        '
        'chkClientes
        '
        Me.chkClientes.AutoSize = true
        Me.chkClientes.Location = New System.Drawing.Point(40, 20)
        Me.chkClientes.Name = "chkClientes"
        Me.chkClientes.Size = New System.Drawing.Size(123, 17)
        Me.chkClientes.TabIndex = 0
        Me.chkClientes.Text = "Creación de Clientes"
        Me.chkClientes.UseVisualStyleBackColor = true
        '
        'checkRadio
        '
        Me.checkRadio.Location = New System.Drawing.Point(0, 0)
        Me.checkRadio.Name = "checkRadio"
        Me.checkRadio.Size = New System.Drawing.Size(104, 24)
        Me.checkRadio.TabIndex = 0
        '
        'grpTA
        '
        Me.grpTA.Controls.Add(Me.lblSubProductTA)
        Me.grpTA.Controls.Add(Me.cboTA)
        Me.grpTA.Controls.Add(Me.chkIvaTA)
        Me.grpTA.Controls.Add(Me.chkTA)
        Me.grpTA.Location = New System.Drawing.Point(458, 252)
        Me.grpTA.Name = "grpTA"
        Me.grpTA.Size = New System.Drawing.Size(380, 96)
        Me.grpTA.TabIndex = 12
        Me.grpTA.TabStop = false
        Me.grpTA.Text = "Tarifa Administrativa Online"
        '
        'lblSubProductTA
        '
        Me.lblSubProductTA.AutoSize = true
        Me.lblSubProductTA.Location = New System.Drawing.Point(11, 61)
        Me.lblSubProductTA.Name = "lblSubProductTA"
        Me.lblSubProductTA.Size = New System.Drawing.Size(68, 13)
        Me.lblSubProductTA.TabIndex = 132
        Me.lblSubProductTA.Text = "Subproducto"
        '
        'cboTA
        '
        Me.cboTA.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboTA.FormattingEnabled = true
        Me.cboTA.ItemHeight = 13
        Me.cboTA.Location = New System.Drawing.Point(91, 58)
        Me.cboTA.Name = "cboTA"
        Me.cboTA.Size = New System.Drawing.Size(270, 21)
        Me.cboTA.TabIndex = 119
        '
        'chkIvaTA
        '
        Me.chkIvaTA.AutoSize = true
        Me.chkIvaTA.Enabled = false
        Me.chkIvaTA.Location = New System.Drawing.Point(225, 28)
        Me.chkIvaTA.Name = "chkIvaTA"
        Me.chkIvaTA.Size = New System.Drawing.Size(136, 17)
        Me.chkIvaTA.TabIndex = 2
        Me.chkIvaTA.Text = "Incluir impuesto del IVA"
        Me.chkIvaTA.UseVisualStyleBackColor = true
        '
        'chkTA
        '
        Me.chkTA.AutoSize = true
        Me.chkTA.Location = New System.Drawing.Point(35, 28)
        Me.chkTA.Name = "chkTA"
        Me.chkTA.Size = New System.Drawing.Size(167, 17)
        Me.chkTA.TabIndex = 1
        Me.chkTA.Text = "Habilita cobro de la TA Online"
        Me.chkTA.UseVisualStyleBackColor = true
        '
        'grpFEE
        '
        Me.grpFEE.Controls.Add(Me.lblSubProductFEE)
        Me.grpFEE.Controls.Add(Me.cboFEE)
        Me.grpFEE.Controls.Add(Me.chkIvaFEE)
        Me.grpFEE.Controls.Add(Me.chkFEE)
        Me.grpFEE.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.grpFEE.Location = New System.Drawing.Point(458, 354)
        Me.grpFEE.Name = "grpFEE"
        Me.grpFEE.Size = New System.Drawing.Size(380, 97)
        Me.grpFEE.TabIndex = 13
        Me.grpFEE.TabStop = false
        Me.grpFEE.Text = "FEE Online"
        '
        'lblSubProductFEE
        '
        Me.lblSubProductFEE.AutoSize = true
        Me.lblSubProductFEE.Location = New System.Drawing.Point(6, 58)
        Me.lblSubProductFEE.Name = "lblSubProductFEE"
        Me.lblSubProductFEE.Size = New System.Drawing.Size(68, 13)
        Me.lblSubProductFEE.TabIndex = 134
        Me.lblSubProductFEE.Text = "Subproducto"
        '
        'cboFEE
        '
        Me.cboFEE.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboFEE.FormattingEnabled = true
        Me.cboFEE.ItemHeight = 13
        Me.cboFEE.Location = New System.Drawing.Point(86, 55)
        Me.cboFEE.Name = "cboFEE"
        Me.cboFEE.Size = New System.Drawing.Size(275, 21)
        Me.cboFEE.TabIndex = 123
        '
        'chkIvaFEE
        '
        Me.chkIvaFEE.AutoSize = true
        Me.chkIvaFEE.Enabled = false
        Me.chkIvaFEE.Location = New System.Drawing.Point(225, 23)
        Me.chkIvaFEE.Name = "chkIvaFEE"
        Me.chkIvaFEE.Size = New System.Drawing.Size(136, 17)
        Me.chkIvaFEE.TabIndex = 121
        Me.chkIvaFEE.Text = "Incluir impuesto del IVA"
        Me.chkIvaFEE.UseVisualStyleBackColor = true
        '
        'chkFEE
        '
        Me.chkFEE.AutoSize = true
        Me.chkFEE.Location = New System.Drawing.Point(35, 23)
        Me.chkFEE.Name = "chkFEE"
        Me.chkFEE.Size = New System.Drawing.Size(173, 17)
        Me.chkFEE.TabIndex = 120
        Me.chkFEE.Text = "Habilita cobro de la FEE Online"
        Me.chkFEE.UseVisualStyleBackColor = true
        '
        'grpTipoVenta
        '
        Me.grpTipoVenta.Controls.Add(Me.cboDestino)
        Me.grpTipoVenta.Controls.Add(Me.cboTipoViaje)
        Me.grpTipoVenta.Controls.Add(Me.lblDestino)
        Me.grpTipoVenta.Controls.Add(Me.lblTipoVenta)
        Me.grpTipoVenta.Location = New System.Drawing.Point(461, 457)
        Me.grpTipoVenta.Name = "grpTipoVenta"
        Me.grpTipoVenta.Size = New System.Drawing.Size(380, 97)
        Me.grpTipoVenta.TabIndex = 14
        Me.grpTipoVenta.TabStop = false
        '
        'cboDestino
        '
        Me.cboDestino.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboDestino.FormattingEnabled = true
        Me.cboDestino.ItemHeight = 13
        Me.cboDestino.Location = New System.Drawing.Point(86, 48)
        Me.cboDestino.Name = "cboDestino"
        Me.cboDestino.Size = New System.Drawing.Size(275, 21)
        Me.cboDestino.TabIndex = 136
        '
        'cboTipoViaje
        '
        Me.cboTipoViaje.AllowDrop = true
        Me.cboTipoViaje.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom)  _
            Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.cboTipoViaje.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboTipoViaje.FormattingEnabled = true
        Me.cboTipoViaje.ItemHeight = 13
        Me.cboTipoViaje.Location = New System.Drawing.Point(86, 15)
        Me.cboTipoViaje.Name = "cboTipoViaje"
        Me.cboTipoViaje.Size = New System.Drawing.Size(275, 21)
        Me.cboTipoViaje.TabIndex = 135
        '
        'lblDestino
        '
        Me.lblDestino.AutoSize = true
        Me.lblDestino.Location = New System.Drawing.Point(6, 51)
        Me.lblDestino.Name = "lblDestino"
        Me.lblDestino.Size = New System.Drawing.Size(43, 13)
        Me.lblDestino.TabIndex = 16
        Me.lblDestino.Text = "Destino"
        '
        'lblTipoVenta
        '
        Me.lblTipoVenta.AutoSize = true
        Me.lblTipoVenta.Location = New System.Drawing.Point(6, 24)
        Me.lblTipoVenta.Name = "lblTipoVenta"
        Me.lblTipoVenta.Size = New System.Drawing.Size(74, 13)
        Me.lblTipoVenta.TabIndex = 15
        Me.lblTipoVenta.Text = "Tipo de Venta"
        '
        'grpCliente
        '
        Me.grpCliente.Controls.Add(Me.UscLabel2)
        Me.grpCliente.Controls.Add(Me.UscLabel1)
        Me.grpCliente.Controls.Add(Me.cboReferencia)
        Me.grpCliente.Controls.Add(Me.cboRegimen)
        Me.grpCliente.Controls.Add(Me.cboOcupacion)
        Me.grpCliente.Controls.Add(Me.cboGrupoEconomico)
        Me.grpCliente.Controls.Add(Me.cboZona)
        Me.grpCliente.Controls.Add(Me.cboTipoCliente)
        Me.grpCliente.Controls.Add(Me.cmdSearchTiqueteador)
        Me.grpCliente.Controls.Add(Me.cmdSearchVendedor)
        Me.grpCliente.Controls.Add(Me.txtTiqueteador)
        Me.grpCliente.Controls.Add(Me.txtVendedor)
        Me.grpCliente.Controls.Add(Me.cboPais)
        Me.grpCliente.Controls.Add(Me.cmdSearchActividad)
        Me.grpCliente.Controls.Add(Me.txtActividad)
        Me.grpCliente.Controls.Add(Me.lblZoza)
        Me.grpCliente.Controls.Add(Me.lblTiqueteador)
        Me.grpCliente.Controls.Add(Me.lblVendedor)
        Me.grpCliente.Controls.Add(Me.lblTipoCliente)
        Me.grpCliente.Controls.Add(Me.lblgEconomico)
        Me.grpCliente.Controls.Add(Me.lblOcupacion)
        Me.grpCliente.Controls.Add(Me.lblDIAN)
        Me.grpCliente.Controls.Add(Me.lblPais)
        Me.grpCliente.Location = New System.Drawing.Point(13, 361)
        Me.grpCliente.Name = "grpCliente"
        Me.grpCliente.Size = New System.Drawing.Size(439, 317)
        Me.grpCliente.TabIndex = 11
        Me.grpCliente.TabStop = false
        Me.grpCliente.Text = "Información del Cliente"
        '
        'UscLabel2
        '
        Me.UscLabel2.AutoSize = true
        Me.UscLabel2.Location = New System.Drawing.Point(4, 284)
        Me.UscLabel2.Name = "UscLabel2"
        Me.UscLabel2.Size = New System.Drawing.Size(128, 13)
        Me.UscLabel2.TabIndex = 133
        Me.UscLabel2.Text = "Código Precio Referencia"
        '
        'UscLabel1
        '
        Me.UscLabel1.AutoSize = true
        Me.UscLabel1.Location = New System.Drawing.Point(3, 256)
        Me.UscLabel1.Name = "UscLabel1"
        Me.UscLabel1.Size = New System.Drawing.Size(88, 13)
        Me.UscLabel1.TabIndex = 132
        Me.UscLabel1.Text = "Tipo de Régimen"
        '
        'cboReferencia
        '
        Me.cboReferencia.FormattingEnabled = true
        Me.cboReferencia.Location = New System.Drawing.Point(157, 281)
        Me.cboReferencia.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.cboReferencia.Name = "cboReferencia"
        Me.cboReferencia.Size = New System.Drawing.Size(252, 21)
        Me.cboReferencia.TabIndex = 131
        '
        'cboRegimen
        '
        Me.cboRegimen.FormattingEnabled = true
        Me.cboRegimen.Location = New System.Drawing.Point(157, 252)
        Me.cboRegimen.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.cboRegimen.Name = "cboRegimen"
        Me.cboRegimen.Size = New System.Drawing.Size(252, 21)
        Me.cboRegimen.TabIndex = 130
        '
        'cboOcupacion
        '
        Me.cboOcupacion.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboOcupacion.Location = New System.Drawing.Point(157, 75)
        Me.cboOcupacion.Name = "cboOcupacion"
        Me.cboOcupacion.Size = New System.Drawing.Size(253, 21)
        Me.cboOcupacion.TabIndex = 129
        '
        'cboGrupoEconomico
        '
        Me.cboGrupoEconomico.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboGrupoEconomico.Location = New System.Drawing.Point(157, 101)
        Me.cboGrupoEconomico.Name = "cboGrupoEconomico"
        Me.cboGrupoEconomico.Size = New System.Drawing.Size(253, 21)
        Me.cboGrupoEconomico.TabIndex = 22
        '
        'cboZona
        '
        Me.cboZona.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboZona.Items.AddRange(New Object() {"Personal", "Corporativo"})
        Me.cboZona.Location = New System.Drawing.Point(157, 222)
        Me.cboZona.Name = "cboZona"
        Me.cboZona.Size = New System.Drawing.Size(253, 21)
        Me.cboZona.TabIndex = 128
        '
        'cboTipoCliente
        '
        Me.cboTipoCliente.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboTipoCliente.Location = New System.Drawing.Point(157, 131)
        Me.cboTipoCliente.Name = "cboTipoCliente"
        Me.cboTipoCliente.Size = New System.Drawing.Size(253, 21)
        Me.cboTipoCliente.TabIndex = 123
        '
        'cmdSearchTiqueteador
        '
        Me.cmdSearchTiqueteador.Font = New System.Drawing.Font("Microsoft Sans Serif", 6!)
        Me.cmdSearchTiqueteador.Location = New System.Drawing.Point(410, 197)
        Me.cmdSearchTiqueteador.Name = "cmdSearchTiqueteador"
        Me.cmdSearchTiqueteador.Size = New System.Drawing.Size(21, 16)
        Me.cmdSearchTiqueteador.TabIndex = 125
        Me.cmdSearchTiqueteador.Text = "..."
        '
        'cmdSearchVendedor
        '
        Me.cmdSearchVendedor.Font = New System.Drawing.Font("Microsoft Sans Serif", 6!)
        Me.cmdSearchVendedor.Location = New System.Drawing.Point(410, 162)
        Me.cmdSearchVendedor.Name = "cmdSearchVendedor"
        Me.cmdSearchVendedor.Size = New System.Drawing.Size(21, 16)
        Me.cmdSearchVendedor.TabIndex = 124
        Me.cmdSearchVendedor.Text = "..."
        '
        'txtTiqueteador
        '
        Me.txtTiqueteador.Enabled = false
        Me.txtTiqueteador.Location = New System.Drawing.Point(157, 193)
        Me.txtTiqueteador.Name = "txtTiqueteador"
        Me.txtTiqueteador.Size = New System.Drawing.Size(253, 20)
        Me.txtTiqueteador.TabIndex = 127
        '
        'txtVendedor
        '
        Me.txtVendedor.Enabled = false
        Me.txtVendedor.Location = New System.Drawing.Point(157, 159)
        Me.txtVendedor.Name = "txtVendedor"
        Me.txtVendedor.Size = New System.Drawing.Size(253, 20)
        Me.txtVendedor.TabIndex = 126
        '
        'cboPais
        '
        Me.cboPais.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboPais.FormattingEnabled = true
        Me.cboPais.ItemHeight = 13
        Me.cboPais.Location = New System.Drawing.Point(157, 18)
        Me.cboPais.Name = "cboPais"
        Me.cboPais.Size = New System.Drawing.Size(253, 21)
        Me.cboPais.TabIndex = 117
        '
        'cmdSearchActividad
        '
        Me.cmdSearchActividad.Font = New System.Drawing.Font("Microsoft Sans Serif", 6!)
        Me.cmdSearchActividad.Location = New System.Drawing.Point(410, 51)
        Me.cmdSearchActividad.Name = "cmdSearchActividad"
        Me.cmdSearchActividad.Size = New System.Drawing.Size(21, 17)
        Me.cmdSearchActividad.TabIndex = 122
        Me.cmdSearchActividad.Text = "..."
        '
        'txtActividad
        '
        Me.txtActividad.Enabled = false
        Me.txtActividad.Location = New System.Drawing.Point(157, 49)
        Me.txtActividad.Name = "txtActividad"
        Me.txtActividad.Size = New System.Drawing.Size(253, 20)
        Me.txtActividad.TabIndex = 121
        '
        'lblZoza
        '
        Me.lblZoza.AutoSize = true
        Me.lblZoza.Location = New System.Drawing.Point(3, 225)
        Me.lblZoza.Name = "lblZoza"
        Me.lblZoza.Size = New System.Drawing.Size(32, 13)
        Me.lblZoza.TabIndex = 7
        Me.lblZoza.Text = "Zona"
        '
        'lblTiqueteador
        '
        Me.lblTiqueteador.AutoSize = true
        Me.lblTiqueteador.Location = New System.Drawing.Point(3, 195)
        Me.lblTiqueteador.Name = "lblTiqueteador"
        Me.lblTiqueteador.Size = New System.Drawing.Size(64, 13)
        Me.lblTiqueteador.TabIndex = 6
        Me.lblTiqueteador.Text = "Tiqueteador"
        '
        'lblVendedor
        '
        Me.lblVendedor.AutoSize = true
        Me.lblVendedor.Location = New System.Drawing.Point(3, 163)
        Me.lblVendedor.Name = "lblVendedor"
        Me.lblVendedor.Size = New System.Drawing.Size(53, 13)
        Me.lblVendedor.TabIndex = 5
        Me.lblVendedor.Text = "Vendedor"
        '
        'lblTipoCliente
        '
        Me.lblTipoCliente.AutoSize = true
        Me.lblTipoCliente.Location = New System.Drawing.Point(3, 134)
        Me.lblTipoCliente.Name = "lblTipoCliente"
        Me.lblTipoCliente.Size = New System.Drawing.Size(63, 13)
        Me.lblTipoCliente.TabIndex = 4
        Me.lblTipoCliente.Text = "Tipo Cliente"
        '
        'lblgEconomico
        '
        Me.lblgEconomico.AutoSize = true
        Me.lblgEconomico.Location = New System.Drawing.Point(3, 104)
        Me.lblgEconomico.Name = "lblgEconomico"
        Me.lblgEconomico.Size = New System.Drawing.Size(92, 13)
        Me.lblgEconomico.TabIndex = 3
        Me.lblgEconomico.Text = "Grupo Económico"
        '
        'lblOcupacion
        '
        Me.lblOcupacion.AutoSize = true
        Me.lblOcupacion.Location = New System.Drawing.Point(3, 78)
        Me.lblOcupacion.Name = "lblOcupacion"
        Me.lblOcupacion.Size = New System.Drawing.Size(59, 13)
        Me.lblOcupacion.TabIndex = 2
        Me.lblOcupacion.Text = "Ocupación"
        '
        'lblDIAN
        '
        Me.lblDIAN.AutoSize = true
        Me.lblDIAN.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.5!)
        Me.lblDIAN.Location = New System.Drawing.Point(3, 47)
        Me.lblDIAN.Name = "lblDIAN"
        Me.lblDIAN.Size = New System.Drawing.Size(132, 13)
        Me.lblDIAN.TabIndex = 1
        Me.lblDIAN.Text = "Actividad Económica DIAN"
        '
        'lblPais
        '
        Me.lblPais.AutoSize = true
        Me.lblPais.Location = New System.Drawing.Point(3, 22)
        Me.lblPais.Name = "lblPais"
        Me.lblPais.Size = New System.Drawing.Size(27, 13)
        Me.lblPais.TabIndex = 0
        Me.lblPais.Text = "Pais"
        '
        'errObligatorios
        '
        Me.errObligatorios.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink
        Me.errObligatorios.ContainerControl = Me
        Me.errObligatorios.RightToLeft = true
        '
        'frmOnline
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.Controls.Add(grpSucursal)
        Me.Controls.Add(Me.grpCliente)
        Me.Controls.Add(Me.grpTipoVenta)
        Me.Controls.Add(Me.grpFEE)
        Me.Controls.Add(Me.grpTA)
        Me.Controls.Add(Me.grpTransacciones)
        Me.errObligatorios.SetIconAlignment(Me, System.Windows.Forms.ErrorIconAlignment.TopRight)
        Me.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.Name = "frmOnline"
        Me.Size = New System.Drawing.Size(848, 688)
        Me.Controls.SetChildIndex(Me.grpTransacciones, 0)
        Me.Controls.SetChildIndex(Me.grpTA, 0)
        Me.Controls.SetChildIndex(Me.grpFEE, 0)
        Me.Controls.SetChildIndex(Me.grpTipoVenta, 0)
        Me.Controls.SetChildIndex(Me.grpCliente, 0)
        Me.Controls.SetChildIndex(grpSucursal, 0)
        grpSucursal.ResumeLayout(false)
        grpSucursal.PerformLayout
        Me.grpOfficeID.ResumeLayout(false)
        Me.grpTransacciones.ResumeLayout(false)
        Me.grpTransacciones.PerformLayout
        Me.grpTA.ResumeLayout(false)
        Me.grpTA.PerformLayout
        Me.grpFEE.ResumeLayout(false)
        Me.grpFEE.PerformLayout
        Me.grpTipoVenta.ResumeLayout(false)
        Me.grpTipoVenta.PerformLayout
        Me.grpCliente.ResumeLayout(false)
        Me.grpCliente.PerformLayout
        CType(Me.errObligatorios,System.ComponentModel.ISupportInitialize).EndInit
        Me.ResumeLayout(false)

End Sub

#End Region

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 7 'Grabar
                    Save()
                Case 10 'Salir
                    gTlbActivatedEdition()
                    gTlbActivateNavigation()
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub

        Private Function PriceRegimen()

            Dim dsReg, dsPrice As DataSet
            Dim oon As New clsOnline
            oon.UdlFileName = gstrBackOfficeUDLName
            dsReg = oon.ListPriceRegimen(1)
            dsPrice = oon.ListPriceRegimen(2)
            cboRegimen.DataSource = dsReg.Tables(0)
            cboRegimen.DisplayMember = "Nombre"
            cboRegimen.ValueMember = "ID"

            cboReferencia.DataSource = dsPrice.Tables(0)
            cboReferencia.DisplayMember = "Nombre"
            cboReferencia.ValueMember = "ID"

            'Regimen, PriceReference
            If dsPrice.Tables(1).Rows(0).Item("Regimen") > 0 Then
                cboRegimen.SelectedValue = dsPrice.Tables(1).Rows(0).Item("Regimen")
            Else
                cboRegimen.SelectedValue = 1
            End If

            If dsPrice.Tables(1).Rows(0).Item("PriceReference") > 0 Then
                cboReferencia.SelectedValue = dsPrice.Tables(1).Rows(0).Item("PriceReference")
            Else
                cboReferencia.SelectedValue = 1
            End If

        End Function


        Private Function Save()

            If (validarCampos() = False) Then

                Exit Function
            End If

            Dim dsMenu1 As New DataSet
            Dim oOfficeID As New clsOnline
            Dim Validacion As Boolean
            Dim dsConfig As New DataSet
            Dim oConfig As New clsOnline
            Dim radioButsel As New Integer
            If (checkRadio.Tag IsNot Nothing And checkRadio.Checked = True) Then
                radioButsel = Integer.Parse(checkRadio.Tag.ToString)
            End If

            With oConfig
                .UdlFileName = gstrBackOfficeUDLName
                dsConfig = .ListParametersOnline
            End With

            If dsConfig.Tables(0).Rows.Count > 0 Then

                With oOfficeID
                    .UdlFileName = gstrBackOfficeUDLName
                    strLogNew = cboOcupacion.SelectedValue & "/" & cboTipoCliente.SelectedValue & "/" & cboZona.SelectedValue &
                         "/" & TiqueteadorValue & "/" & VendedorValue & "/" & cboGrupoEconomico.SelectedValue &
                         "/" & cboPais.SelectedValue & "/" & ActivityDianValue & "/" & cboSucursal.SelectedValue &
                         "/" & Convert.ToInt32(chkReciboCaja.Checked) & "/" & Convert.ToInt32(chkFactura.Checked) & "/" & Convert.ToInt32(chkClientes.Checked) &
                         "/" & Convert.ToInt32(chkTA.Checked) & "/" & Convert.ToInt32(chkFEE.Checked) & "/" & Convert.ToInt32(chkIvaTA.Checked) &
                         "/" & Convert.ToInt32(chkIvaFEE.Checked) & "/" & cboTA.SelectedValue & "/" & cboFEE.SelectedValue &
                         "/" & cboDestino.SelectedValue & "/" & cboTipoViaje.SelectedValue & "/" & radioButsel
                    Validacion = .UpdateConfiguration(cboOcupacion.SelectedValue, cboTipoCliente.SelectedValue, cboZona.SelectedValue,
                       TiqueteadorValue, VendedorValue, cboGrupoEconomico.SelectedValue, cboPais.SelectedValue, ActivityDianValue,
                       cboSucursal.SelectedValue, Convert.ToInt32(chkReciboCaja.Checked), Convert.ToInt32(chkFactura.Checked), Convert.ToInt32(chkClientes.Checked), Convert.ToInt32(chkTA.Checked),
                      Convert.ToInt32(chkFEE.Checked), Convert.ToInt32(chkIvaTA.Checked), Convert.ToInt32(chkIvaFEE.Checked),
                      cboTA.SelectedValue, cboFEE.SelectedValue, cboDestino.SelectedValue, cboTipoViaje.SelectedValue, radioButsel,
                      cboRegimen.SelectedValue, cboReferencia.SelectedValue)
                End With
                strLogNew = "Anterior:" & strLogNew & "---Nueva:" & strLogOrg
            Else
                With oOfficeID
                    .UdlFileName = gstrBackOfficeUDLName
                    strLogNew = cboOcupacion.SelectedValue & "/" & cboTipoCliente.SelectedValue & "/" & cboZona.SelectedValue &
                        "/" & TiqueteadorValue & "/" & VendedorValue & "/" & cboGrupoEconomico.SelectedValue &
                        "/" & cboPais.SelectedValue & "/" & ActivityDianValue & "/" & cboSucursal.SelectedValue &
                        "/" & Convert.ToInt32(chkReciboCaja.Checked) & "/" & Convert.ToInt32(chkFactura.Checked) & "/" & Convert.ToInt32(chkClientes.Checked) &
                        "/" & Convert.ToInt32(chkTA.Checked) & "/" & Convert.ToInt32(chkFEE.Checked) & "/" & Convert.ToInt32(chkIvaTA.Checked) &
                        "/" & Convert.ToInt32(chkIvaFEE.Checked) & "/" & cboTA.SelectedValue & "/" & cboFEE.SelectedValue &
                        "/" & cboDestino.SelectedValue & "/" & cboTipoViaje.SelectedValue & "/" & radioButsel
                    Validacion = .SaveConfiguration(cboOcupacion.SelectedValue, cboTipoCliente.SelectedValue, cboZona.SelectedValue,
                       TiqueteadorValue, VendedorValue, cboGrupoEconomico.SelectedValue, cboPais.SelectedValue, ActivityDianValue,
                       cboSucursal.SelectedValue, Convert.ToInt32(chkReciboCaja.Checked), Convert.ToInt32(chkFactura.Checked), Convert.ToInt32(chkClientes.Checked), Convert.ToInt32(chkTA.Checked),
                       Convert.ToInt32(chkFEE.Checked), Convert.ToInt32(chkIvaTA.Checked), Convert.ToInt32(chkIvaFEE.Checked),
                        cboTA.SelectedValue, cboFEE.SelectedValue, cboDestino.SelectedValue, cboTipoViaje.SelectedValue, radioButsel,
                        cboRegimen.SelectedValue, cboReferencia.SelectedValue)
                End With
                strLogNew = "Nuevo" & "---" & strLogNew
            End If
            Dim objAuditoria As LogAuditoria.clsLog
            objAuditoria = New LogAuditoria.clsLog
            objAuditoria.DocumentValue = strLogNew
            objAuditoria.TypeCode = 251
            objAuditoria.User = gstrUsuario
            objAuditoria.UdlFileName = gstrBackOfficeUDLName
            objAuditoria.Save()
            MessageBox.Show("Configuración almacenada correctamente", "Configuración Ventas Online", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End Function

        Private Function validarCampos() As Boolean
            Me.errObligatorios.Clear()
            Dim errorCount As Integer
            Dim resp As Boolean
            resp = True
            errorCount = 0



            If (ConfigurationManager.AppSettings.AllKeys.Contains("alkosto")) Then
                If ConfigurationManager.AppSettings("alkosto").ToString().Equals("1") Then


                    If Me.cboRegimen.SelectedValue = 0 Then
                        Me.errObligatorios.SetError(Me.cboRegimen, "Debe seleccionar el tipo de régimen")
                        errorCount = errorCount + 1
                    End If

                    If Me.cboReferencia.SelectedValue = 0 Then
                        Me.errObligatorios.SetError(Me.cboReferencia, "Debe seleccionar el código precio referencia")
                        errorCount = errorCount + 1
                    End If

                End If
            Else
                If Me.cboRegimen.SelectedValue = 0 Then
                    Me.errObligatorios.SetError(Me.cboRegimen, "Debe seleccionar el tipo de régimen")
                    errorCount = errorCount + 1
                End If

                If Me.cboReferencia.SelectedValue = 0 Then
                    Me.errObligatorios.SetError(Me.cboReferencia, "Debe seleccionar el código precio referencia")
                    errorCount = errorCount + 1
                End If

            End If

            If Me.txtActividad.Text = "" Then
                Me.errObligatorios.SetError(Me.txtActividad, "Debe digitar una Actividad Economica")
                errorCount = errorCount + 1
            End If

            If Me.txtTiqueteador.Text = "" Then
                Me.errObligatorios.SetError(Me.txtTiqueteador, "Debe ingresar un Tiqueteador")
                errorCount = errorCount + 1
            End If

            If Me.txtVendedor.Text = "" Then
                Me.errObligatorios.SetError(Me.txtVendedor, "Debe ingresar un Vendedor")
                errorCount = errorCount + 1
            End If

            If Me.chkClientes.Checked = False And Me.chkFactura.Checked = False And Me.chkReciboCaja.Checked = False Then
                Me.errObligatorios.SetError(Me.chkReciboCaja, "Debe seleccionar como mínimo una opcion")
                errorCount = errorCount + 1
            End If

            If Me.tvOfficeID.Nodes.Count <= 0 Then
                Me.errObligatorios.SetError(Me.tvOfficeID, "Debe agregar como mínimo un OfficeID")
                errorCount = errorCount + 1
            End If

            If Me.chkTA.Checked = True Then
                If Me.cboTA.SelectedIndex < 0 Then
                    Me.errObligatorios.SetError(Me.cboTA, "Debe seleccionar un subproducto para la Tarifa Administrativa Online")
                    errorCount = errorCount + 1
                End If
            End If

            If Me.chkFEE.Checked = True Then
                If Me.cboFEE.SelectedIndex < 0 Then
                    Me.errObligatorios.SetError(Me.cboFEE, "Debe seleccionar un subproducto para el FEE Online")
                    errorCount = errorCount + 1
                End If

            End If
            If Me.chkReciboCaja.Checked = True Then

                If Me.RadButEfec.Checked = False And Me.RadButTarjCr.Checked = False And Me.RadButTodo.Checked = False Then
                    Me.errObligatorios.SetError(Me.chkReciboCaja, "Debe seleccionar una forma de pago.")
                    errorCount = errorCount + 1
                End If
            End If
            If Me.cboSucursal.SelectedIndex < 0 Or Me.cboSucursal.SelectedValue = 0 Then
                Me.errObligatorios.SetError(Me.cboSucursal, "Debe seleccionar una Sucursal")
                errorCount = errorCount + 1
            End If

            If Me.cboPais.SelectedIndex < 0 Or Me.cboPais.SelectedValue = 0 Then
                Me.errObligatorios.SetError(Me.cboPais, "Debe seleccionar un Pais")
                errorCount = errorCount + 1
            End If

            If Me.cboGrupoEconomico.SelectedIndex < 0 Or Me.cboGrupoEconomico.SelectedValue = 0 Then
                Me.errObligatorios.SetError(Me.cboGrupoEconomico, "Debe seleccionar un Grupo Economico")
                errorCount = errorCount + 1
            End If

            If Me.cboOcupacion.SelectedIndex < 0 Or Me.cboOcupacion.SelectedValue = 0 Then
                Me.errObligatorios.SetError(Me.cboOcupacion, "Debe seleccionar una Ocupación")
                errorCount = errorCount + 1
            End If

            If Me.cboTipoCliente.SelectedIndex < 0 Or Me.cboTipoCliente.SelectedValue = 0 Then
                Me.errObligatorios.SetError(Me.cboTipoCliente, "Debe seleccionar un Tipo de Cliente")
                errorCount = errorCount + 1
            End If

            If Me.cboZona.SelectedIndex < 0 Or Me.cboZona.SelectedValue = 0 Then
                Me.errObligatorios.SetError(Me.cboZona, "Debe seleccionar una Zona")
                errorCount = errorCount + 1
            End If

            If Me.cboTipoViaje.SelectedIndex < 0 Or Me.cboTipoViaje.SelectedValue = 0 Then
                Me.errObligatorios.SetError(Me.cboTipoViaje, "Debe seleccionar un Tipo de Viaje")
                errorCount = errorCount + 1
            End If

            If Me.cboDestino.SelectedIndex < 0 Or Me.cboDestino.SelectedValue = 0 Then
                Me.errObligatorios.SetError(Me.cboDestino, "Debe seleccionar un Destino")
                errorCount = errorCount + 1

            End If

            If errorCount > 0 Then
                MessageBox.Show("Existen campos no diligenciados, por favor verifique", "Campos obligatorios", MessageBoxButtons.OK, MessageBoxIcon.Error)
                resp = False
            End If
            Return resp
        End Function

        Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
            Dim oParam = New SqlClient.SqlParameter
            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)

        End Function

        Private Sub btnAgregarOfficeID_Click(sender As System.Object, e As System.EventArgs) Handles btnAgregarOfficeID.Click
            Dim objForm As New frmOfficeID
            objForm.ShowDialog()
            objForm = Nothing
            LoadOfficeIdSign()
        End Sub

        Private Sub cmdSearchAgent_Click(sender As System.Object, e As System.EventArgs) Handles cmdSearchTiqueteador.Click
            Dim objFormSerachCustomer As New frmCustomerSearch
            objFormSerachCustomer.ThirdPartyTypeID = 3
            objFormSerachCustomer.LastName = True
            objFormSerachCustomer.ShowDialog()
            If objFormSerachCustomer.OK = True Then
                TiqueteadorValue = objFormSerachCustomer.EmployeeID
                Me.txtTiqueteador.Text = objFormSerachCustomer.ThirdPartyName
            Else
                TiqueteadorValue = 0
                Me.txtTiqueteador.Text = ""
            End If

            objFormSerachCustomer = Nothing
        End Sub

        Private Sub cmdSearchActividad_Click(sender As System.Object, e As System.EventArgs) Handles cmdSearchActividad.Click
            Dim objForm As New BackOffice.ActivitySearch
            objForm.ShowDialog()
            If objForm.OK = True Then
                Me.txtActividad.Text = objForm.strCodigo
                Me.txtActividad.Tag = objForm.intIdAc
                ActivityDianValue = objForm.intIdAc
            Else
                Me.txtActividad.Text = ""
                Me.txtActividad.Tag = 0
                ActivityDianValue = 0
            End If
            objForm = Nothing
        End Sub

        Private Sub LoadOfficeIdSign()

            tvOfficeID.Nodes.Clear()
            Dim dsMenu1 As New DataSet
            Dim oOfficeID As New clsOnline
            With oOfficeID
                .UdlFileName = gstrBackOfficeUDLName
                dsMenu1 = .ListMenu
            End With

            Dim NodeMenu As TreeNode
            Dim row As DataRow
            For Each row In dsMenu1.Tables(0).Rows

                NodeMenu = New TreeNode
                NodeMenu.Text = "OfficeID: " & row.Item("OfficeID").ToString
                NodeMenu.Tag = row.Item("OfficeID")
                NodeMenu.Checked = False
                tvOfficeID.Nodes.Add(NodeMenu)
                Dim dsSubMenu As New DataSet
                Dim oOfficeID1 As New clsOnline

                With oOfficeID1
                    .UdlFileName = gstrBackOfficeUDLName
                    dsSubMenu = .ListSubMenu(row.Item("OfficeID").ToString)
                End With

                Dim rowS As DataRow
                Dim NodeSubMenu As TreeNode
                If dsSubMenu.Tables(0).Rows.Count > 0 Then
                    For Each rowS In dsSubMenu.Tables(0).Rows
                        NodeSubMenu = New TreeNode
                        NodeSubMenu.Text = "Firma: " & rowS.Item("Sign").ToString
                        NodeSubMenu.Tag = rowS.Item("Sign")
                        NodeSubMenu.Checked = False
                        NodeMenu.Nodes.Add(NodeSubMenu)
                    Next
                End If
            Next
        End Sub

        Private Sub LoadDestinationAndSalesType()
            Dim objDb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
            Dim dsDestination As DataSet

            objDb.UDLFile = System.Environment.SystemDirectory & "/databasesConnections/" & gstrBackOfficeUDLName
            objDb.SPName = "sp_list_DestinationsSalesType"
            objDb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            Try

                If objDb.ExecuteSP() Then
                    dsDestination = objDb.Dataset
                    cboDestino.DataSource = dsDestination.Tables(0)
                    cboDestino.DisplayMember = "Name"
                    cboDestino.ValueMember = "ID"
                    cboDestino.SelectedIndex = -1

                    cboTipoViaje.DataSource = dsDestination.Tables(1)
                    cboTipoViaje.DisplayMember = "Name"
                    cboTipoViaje.ValueMember = "ID"
                    cboTipoViaje.SelectedIndex = -1

                    dsDestination = Nothing
                    objDb = Nothing
                End If
            Catch ex As Exception
            End Try

        End Sub

        Private Sub frmOnline_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load

            gTlbDeActivateNavigation()
            gTlbDeActivateButton(enButtons.DeleteButton)
            gTlbDeActivateButton(enButtons.EditButton)
            gTlbDeActivateButton(enButtons.SearchButton)
            gTlbDeActivateButton(enButtons.UndoButton)
            gTlbDeActivateButton(enButtons.NewButton)

            LoadOfficeIdSign()
            LoadDestinationAndSalesType()
            ListAgencies()
            ListSubProductsFEE()
            ListSubProductsTA()
            ConfigCliente()
            LoadParametersDefault()
            LoadParametersOnline()
            PriceRegimen()

            UscLabel1.Visible = False
            UscLabel2.Visible = False
            cboRegimen.Visible = False
            cboReferencia.Visible = False



            If (ConfigurationManager.AppSettings.AllKeys.Contains("alkosto")) Then
                If ConfigurationManager.AppSettings("alkosto").ToString().Equals("1") Then
                    UscLabel1.Visible = True
                    UscLabel2.Visible = True
                    cboRegimen.Visible = True
                    cboReferencia.Visible = True

                End If
            End If



        End Sub

        Private Sub cmdSearchVendedor_Click(sender As System.Object, e As System.EventArgs) Handles cmdSearchVendedor.Click
            Dim objFormSerachCustomer As New frmCustomerSearch

            objFormSerachCustomer.ThirdPartyTypeID = 4
            objFormSerachCustomer.LastName = True

            objFormSerachCustomer.ShowDialog()

            If objFormSerachCustomer.OK = True Then
                VendedorValue = objFormSerachCustomer.EmployeeID
                Me.txtVendedor.Text = objFormSerachCustomer.ThirdPartyName
            Else
                VendedorValue = 0
                Me.txtVendedor.Text = ""
            End If

            objFormSerachCustomer = Nothing
        End Sub

        Private Sub ListSubProductsFEE()
            Dim objListSubProducts As New Products.clsSubProducts
            Dim dsSubProducts As DataSet

            Try
                With objListSubProducts
                    .UdlFileName = gstrBackOfficeUDLName
                    .ProductID = 0
                    .ProductTypeID = 100
                    dsSubProducts = .ListSubProductOnline
                End With

                Me.cboFEE.DataSource = Nothing
                Me.cboFEE.Items.Clear()
                Me.cboFEE.DataSource = dsSubProducts.Tables(0)
                Me.cboFEE.DisplayMember = "Description"
                Me.cboFEE.ValueMember = "ID"

            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                objListSubProducts = Nothing
            End Try
        End Sub

        Private Sub ListSubProductsTA()
            Dim objListSubProducts As New Products.clsSubProducts
            Dim dsSubProducts As DataSet

            Try
                With objListSubProducts
                    .UdlFileName = gstrBackOfficeUDLName
                    .ProductID = 0
                    .ProductTypeID = 101
                    dsSubProducts = .ListSubProductOnline
                End With

                Me.cboTA.DataSource = Nothing
                Me.cboTA.Items.Clear()
                Me.cboTA.DataSource = dsSubProducts.Tables(0)
                Me.cboTA.DisplayMember = "Description"
                Me.cboTA.ValueMember = "ID"

            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                objListSubProducts = Nothing
            End Try
        End Sub

        Function ListAgencies()
            Dim objTravelAgencies As New TravelAgencies.clsTravelAgencyBranches
            Dim dsTravelAgencies As New DataSet

            Try
                objTravelAgencies.UdlFileName = gstrBackOfficeUDLName
                objTravelAgencies.Name = ""
                dsTravelAgencies = objTravelAgencies.List

                Me.cboSucursal.DataSource = dsTravelAgencies.Tables(0)
                Me.cboSucursal.DisplayMember = "Name"
                Me.cboSucursal.ValueMember = "ID"

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objTravelAgencies = Nothing
            End Try
        End Function

        Function ListCountries()
            Dim objCountries As New Countries.clsCountries
            Dim dsCountries As New DataSet

            Try
                objCountries.UdlFileName = gstrBackOfficeUDLName
                objCountries.Name = ""
                dsCountries = objCountries.ListByID

                Me.cboPais.DataSource = dsCountries.Tables(0)
                Me.cboPais.DisplayMember = "Name"
                Me.cboPais.ValueMember = "ID"

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objCountries = Nothing
            End Try
        End Function

        Function ListCustomerType()
            Dim objCustomerType As New clsOnline
            Dim dsCountries As New DataSet
            Dim parametro As New Integer



            Try
                If (ConfigurationManager.AppSettings.AllKeys.Contains("alkosto")) Then
                    parametro = Integer.Parse(ConfigurationManager.AppSettings("alkosto"))

                End If
                objCustomerType.UdlFileName = gstrBackOfficeUDLName
                dsCountries = objCustomerType.ListCustomerType(parametro)

                Me.cboTipoCliente.DataSource = dsCountries.Tables(0)
                Me.cboTipoCliente.DisplayMember = "Name"
                Me.cboTipoCliente.ValueMember = "ID"

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objCustomerType = Nothing
            End Try
        End Function

        Private Sub chkTA_CheckedChanged(sender As System.Object, e As System.EventArgs) Handles chkTA.CheckedChanged
            If chkTA.Checked Then
                If cboTA.Items.Count > 0 Then
                    chkIvaTA.Enabled = True
                    cboTA.Enabled = True
                Else
                    MessageBox.Show("Esta opción no puede ser habilitada porque no existen subproductos para TA Online", "Error Configuración TA", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button2)
                    chkIvaTA.Enabled = False
                    cboTA.Enabled = False
                    chkTA.Checked = False
                End If

            Else
                chkIvaTA.Enabled = False
                cboTA.Enabled = False
                chkIvaTA.Checked = False

            End If
        End Sub

        Private Sub chkFEE_CheckedChanged(sender As System.Object, e As System.EventArgs) Handles chkFEE.CheckedChanged
            If chkFEE.Checked Then
                If cboFEE.Items.Count > 0 Then
                    chkIvaFEE.Enabled = True
                    cboFEE.Enabled = True
                Else
                    'MessageBox.Show("Esta opción no puede ser habilitada porque no existen subproductos para FEE Online", "Error Configuración FEE", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    chkIvaFEE.Enabled = False
                    cboFEE.Enabled = False
                    chkFEE.Checked = False
                End If
            Else
                chkIvaFEE.Enabled = False
                cboFEE.Enabled = False
                chkIvaFEE.Checked = False
            End If
        End Sub

        Private Sub chkFactura_CheckedChanged(sender As System.Object, e As System.EventArgs) Handles chkFactura.CheckedChanged
            If chkFactura.Checked Then
                chkReciboCaja.Enabled = True

            Else
                chkReciboCaja.Enabled = False
                chkReciboCaja.Checked = False


            End If
        End Sub

        Private Sub btnFirma_Click(sender As System.Object, e As System.EventArgs) Handles btnFirma.Click
            Dim objForm As New frmSign
            objForm.ShowDialog()
            objForm = Nothing
            LoadOfficeIdSign()
        End Sub

        Private Sub Button1_Click(sender As System.Object, e As System.EventArgs) Handles btnEliminar.Click
            Dim nodes As TreeNodeCollection = tvOfficeID.Nodes

            Check = 0
            For Each n As TreeNode In nodes
                If n.Checked = True Then
                    Check = Check + 1
                    If MessageBox.Show("Tiene seleccionado el OfficeID: " & n.Tag & " si lo elimina se eliminara las asociaciones que este tiene con las firmas.  Desea Continuar", " Eliminar OfficeID ", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.Yes Then

                        Dim oOfficeID As New clsOnline
                        oOfficeID.UdlFileName = gstrBackOfficeUDLName
                        oOfficeID.TravelAgencyBranchId = gintTravelAgencyBranchID
                        oOfficeID.DeleteOfficeID(n.Tag)
                        Dim objAuditoria As LogAuditoria.clsLog
                        objAuditoria = New LogAuditoria.clsLog
                        objAuditoria.DocumentValue = "Eliminado OfficeID: " & n.Tag
                        objAuditoria.TypeCode = 251
                        objAuditoria.User = gstrUsuario
                        objAuditoria.UdlFileName = gstrBackOfficeUDLName
                        objAuditoria.Save()
                    Else
                        MessageBox.Show("Proceso Finalizado", "Configuración OfficeID - Firmas", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        LoadOfficeIdSign()
                        Exit Sub
                    End If
                Else
                    DeleteRecursive(n, n.Tag)

                End If
            Next
            If Check > 0 Then
                MessageBox.Show("Proceso Finalizado", "Congiguración OfficeID - Firmas", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                MessageBox.Show("No hay elementos para eliminar", "Congiguración OfficeID - Firmas", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If

            LoadOfficeIdSign()
        End Sub

        Private Sub PrintRecursive(treeNode As TreeNode)
            Try
                For Each tn As TreeNode In treeNode.Nodes
                    If tn.Checked = True Then
                        MessageBox.Show(tn.Text)
                    End If
                Next
            Catch ex As Exception
                MessageBox.Show(ex.ToString())
            End Try
        End Sub

        Private Sub DeleteRecursive(treeNode As TreeNode, Office As String)
            Try
                For Each tn As TreeNode In treeNode.Nodes
                    If tn.Checked = True Then

                        Dim objAuditoria As LogAuditoria.clsLog
                        objAuditoria = New LogAuditoria.clsLog
                        objAuditoria.DocumentValue = "Eliminada Asociación OfficeID: " & treeNode.Tag & " --- Firma: " & tn.Tag
                        objAuditoria.TypeCode = 251
                        objAuditoria.User = gstrUsuario
                        objAuditoria.UdlFileName = gstrBackOfficeUDLName
                        objAuditoria.Save()

                        Dim oOfficeID As New clsOnline
                        oOfficeID.UdlFileName = gstrBackOfficeUDLName
                        oOfficeID.TravelAgencyBranchId = gintTravelAgencyBranchID
                        oOfficeID.DeleteSign(treeNode.Tag, tn.Tag)
                        Check = Check + 1
                    End If
                Next
            Catch ex As Exception
                MessageBox.Show(ex.ToString())
            End Try
        End Sub

        Private Sub ConfigCliente()
            Call gLoadComboBoxWithBasicTables("EconomicActivities", cboOcupacion)
            Call gLoadComboBoxWithBasicTables("Zones", cboZona)
            Call gLoadComboBoxWithBasicTables("CustomerGroup", cboGrupoEconomico)
            ListCustomerType()
            ListCountries()
            Me.cboZona.SelectedValue = 0
            cboGrupoEconomico.SelectedValue = 0
            cboOcupacion.SelectedValue = 0
        End Sub

        Private Function LoadParametersDefault()
            chkIvaFEE.Enabled = False
            cboFEE.Enabled = False
            chkIvaTA.Enabled = False
            cboTA.Enabled = False
            chkReciboCaja.Enabled = False
            cboTipoViaje.SelectedValue = 0
            cboDestino.SelectedValue = 0

            Dim dsConfigCustomer As New DataSet
            Dim oConfigCustomer As New clsOnline
            With oConfigCustomer
                .UdlFileName = gstrBackOfficeUDLName
                dsConfigCustomer = .ListParametersDefault
            End With
            Dim row As DataRow
            If dsConfigCustomer.Tables(0).Rows.Count > 0 Then
                For Each row In dsConfigCustomer.Tables(0).Rows
                    cboPais.SelectedValue = row.Item("CountriesID").ToString
                    cboTipoCliente.SelectedValue = row.Item("CustomerTypeId").ToString
                    ActivityDianValue = row.Item("ActividadEconomicaID").ToString
                    txtActividad.Text = row.Item("ActividadEconomicaName").ToString
                Next

            End If
        End Function

        Private Function LoadParametersOnline()
            Dim dsConfig As New DataSet
            Dim oConfig As New clsOnline
            With oConfig
                .UdlFileName = gstrBackOfficeUDLName
                dsConfig = .ListParametersOnline
            End With
            Dim rowS As DataRow
            Dim NodeSubMenu As TreeNode
            If dsConfig.Tables(0).Rows.Count > 0 Then
                For Each rowS In dsConfig.Tables(0).Rows
                    chkClientes.Checked = System.Convert.ToBoolean(rowS.Item("H_Customer").ToString)
                    chkFactura.Checked = System.Convert.ToBoolean(rowS.Item("H_Invoice").ToString)
                    chkReciboCaja.Checked = System.Convert.ToBoolean(rowS.Item("H_RC").ToString)
                    chkIvaTA.Checked = System.Convert.ToBoolean(rowS.Item("H_IVA_TA").ToString)
                    chkTA.Checked = System.Convert.ToBoolean(rowS.Item("H_TA").ToString)
                    chkFEE.Checked = System.Convert.ToBoolean(rowS.Item("H_FEE").ToString)
                    chkIvaFEE.Checked = System.Convert.ToBoolean(rowS.Item("H_IVA_FEE").ToString)
                    cboTA.SelectedValue = rowS.Item("SubproductTA").ToString
                    cboFEE.SelectedValue = rowS.Item("SubProductFEE").ToString
                    cboTipoViaje.SelectedValue = rowS.Item("SalesType").ToString
                    cboDestino.SelectedValue = rowS.Item("Destination").ToString
                    cboSucursal.SelectedValue = rowS.Item("TravelAgencyBranchId").ToString
                    loadRadButPayments(rowS.Item("PaymentRC").ToString)

                Next
            End If
            Dim dsConfigCustomer As New DataSet
            Dim oConfigCustomer As New clsOnline
            With oConfigCustomer
                .UdlFileName = gstrBackOfficeUDLName
                dsConfigCustomer = .ListCustomerParametersOnline
            End With

            Dim row As DataRow
            If dsConfigCustomer.Tables(0).Rows.Count > 0 Then
                For Each row In dsConfigCustomer.Tables(0).Rows
                    cboPais.SelectedValue = row.Item("CountryID").ToString
                    cboOcupacion.SelectedValue = row.Item("EconomicActivitiID").ToString
                    cboTipoCliente.SelectedValue = row.Item("CustomerTypeId").ToString
                    cboGrupoEconomico.SelectedValue = row.Item("CustomerGroupID").ToString
                    cboZona.SelectedValue = row.Item("ZoneId").ToString
                    ActivityDianValue = row.Item("CodeDIAN").ToString
                    TiqueteadorValue = row.Item("AgentID").ToString
                    VendedorValue = row.Item("SalesManID").ToString
                    txtTiqueteador.Text = row.Item("AgentName").ToString
                    txtVendedor.Text = row.Item("SalesManName").ToString
                    txtActividad.Text = row.Item("CodDIAN").ToString

                Next

                strLogOrg = cboOcupacion.SelectedValue & "/" & cboTipoCliente.SelectedValue & "/" & cboZona.SelectedValue &
                "/" & TiqueteadorValue & "/" & VendedorValue & "/" & cboGrupoEconomico.SelectedValue &
                "/" & cboPais.SelectedValue & "/" & ActivityDianValue & "/" & cboSucursal.SelectedValue &
                "/" & Convert.ToInt32(chkReciboCaja.Checked) & "/" & Convert.ToInt32(chkFactura.Checked) & "/" & Convert.ToInt32(chkClientes.Checked) &
                "/" & Convert.ToInt32(chkTA.Checked) & "/" & Convert.ToInt32(chkFEE.Checked) & "/" & Convert.ToInt32(chkIvaTA.Checked) &
                "/" & Convert.ToInt32(chkIvaFEE.Checked) & "/" & cboTA.SelectedValue & "/" & cboFEE.SelectedValue &
                "/" & cboDestino.SelectedValue & "/" & cboTipoViaje.SelectedValue

            End If

        End Function

        Private Sub loadRadButPayments(ByVal payment As String)
            Select Case payment
                Case "2"
                    RadButEfec.Checked = True
                Case "1"
                    RadButTarjCr.Checked = True
                Case "3"
                    RadButTodo.Checked = True
            End Select

        End Sub

        Private Sub grpFEE_Enter(sender As System.Object, e As System.EventArgs) Handles grpFEE.Enter

        End Sub

        Private Sub Button1_Click_1(sender As System.Object, e As System.EventArgs)
            Dim RC As New clsRCOnline
            Dim DS As DataSet = New DataSet("Invoice")
            Dim mdsConcepts As DataSet = New DataSet("mdsConcepts")
            Dim mdsPaymentDetail As DataSet = New DataSet("mdsPaymentDetail")
            Dim Tabla As DataTable = DS.Tables.Add("Invoice")
            Dim objConcepts As New clsCreateDatasetsOnline
            mdsConcepts = objConcepts.ConceptsDatasetAndTP
            mdsPaymentDetail = objConcepts.CreatePaymentMethods


            'DATASET INVOICE
            Tabla.Columns.Add("InvoiceNumber")
            Tabla.Columns.Add("InvoiceId", System.Type.GetType("System.Int32"))
            Tabla.Columns.Add("Pesos", System.Type.GetType("System.Decimal"))
            Tabla.Columns.Add("Dolares", System.Type.GetType("System.Decimal"))
            Tabla.Columns.Add("CoinIATACode")
            Tabla.Columns.Add("ValorAplicadoCOP", System.Type.GetType("System.Decimal"))
            Tabla.Columns.Add("ValorAplicadoUSD", System.Type.GetType("System.Decimal"))
            Tabla.Columns.Add("CustomerID", System.Type.GetType("System.Int32"))
            Tabla.Columns.Add("TravelAgencyBranchId", System.Type.GetType("System.Int32"))
            Tabla.Columns.Add("TravelAgencyBranchName")
            Tabla.Columns.Add("TRMINVOICE")


            Dim drRow As DataRow
            drRow = DS.Tables(0).NewRow
            drRow.Item("InvoiceNumber") = "191679"                               ''Corresponde InvoiceNumber de la tabla Invoice del numero de la factura creado
            drRow.Item("InvoiceId") = "107230"                                   ''Corresponde ID de la tabla Invoice del numero de la factura creado
            drRow.Item("Pesos") = 317908                                         ''Valor en Pesos
            drRow.Item("Dolares") = 100.76                                       ''Valor en Dolares
            drRow.Item("CoinIATACode") = "COP"                                   ''Hace referencia a la moneda de la factura
            drRow.Item("ValorAplicadoCOP") = 317908                              ''Valor a aplicar en Pesos
            drRow.Item("ValorAplicadoUSD") = 100.76                              ''Valor a aplicar en Dolares
            drRow.Item("TravelAgencyBranchId") = 1                               ''Corresponde al ID de la tabla TravelAgencyBranches de la sucursal seleccionada en la pantalla de configuración ventas online.
            'drRow.Item("TravelAgencyBranchName") = "AGENCIA DE VIAJES AZ S.A"    ''Corresponde al Name de la tabla TravelAgencyBranches de la sucursal seleccionada en la pantalla de configuración ventas online.
            drRow.Item("TRMINVOICE") = 3155.22                                   ''TRM de la factura
            DS.Tables(0).Rows.Add(drRow)

            'DATASET PAYMENTDETAIL

            drRow = mdsPaymentDetail.Tables(0).NewRow
            drRow.Item("PaymentMethodID") = 1                                        ''Por defecto debe ser 1 (Tarjeta de Credito)
            drRow.Item("DocumentNumber") = 0                                         ''Por defecto debe ser 0 (Automatico)
            drRow.Item("AccountingDocumentID") = 4                                   ''Corresponde al ID de la tabla AccountingDocuments Valor por defecto 4 (Recibo de Caja)
            drRow.Item("AgencyBranchID") = gintTravelAgencyBranchID                  ''Corresponde al ID de la tabla TravelAgencyBranches de la sucursal seleccionada en la pantalla de configuración ventas online.
            drRow.Item("Detail") = "Recibo de caja Automático Ventas Online"         ''Valor por defecto Recibo de caja Automático Ventas Online 
            drRow.Item("Amount") = CType(317908, Decimal)                            ''Corresponde al valor total pagado en tarjeta de crédito de las facturas   
            drRow.Item("CustomerCardsID") = 2                                        ''Corresponde al ID de la tabla: PaymentCards de la tarjeta de crédito del cliente.    
            drRow.Item("AuthorizationCode") = "278976"                               ''Corresponde al número de autorización de pago de la tarjeta de crédito
            drRow.Item("Fecha") = Date.Now                                           ''Fecha creacion de recibo de caja
            mdsPaymentDetail.Tables(0).Rows.Add(drRow)

            With RC
                .UdlFileName = gstrBackOfficeUDLName
                .TravelAgencyBranchID = "1"                                         ''Corresponde al ID de la tabla TravelAgencyBranches de la sucursal seleccionada en la pantalla de configuración ventas online.
                .ThirdPartyID = "15752"                                             ''Corresponde al ID de la tabla ThirdParties del cliente identificado con la lectura de los remarks.
                .RCDate = Date.Now                                                  ''Fecha creacion de recibo de caja
                .CoinIATACode = "COP"                                               ''Hace referencia a la moneda de creación del documento, el valor por defecto es COP
                .TRM = "3100"                                                       ''Corresponde al valor de la tasa de cambio utilizada en la creación del RC
                .Observation = "RC automático ventas Online"                        ''Observacionnes: Por defecto debe ser RC automático ventas Online
                .Value = CType(317908, Decimal)                                     ''Corresponde al valor total pagado en tarjeta de crédito de las facturas
                .mdecTotalInvoices = CType(317908, Decimal)                         ''Corresponde al valor total de las facturas
                .Invoices = DS
                .PaymentDetail = mdsPaymentDetail
            End With

            Dim Result As Boolean
            Dim ErrorDes As String
            Result = RC.Save("ROBOT")
            If Not Result Then
                ErrorDes = RC.ErrorDes
            End If
        End Sub


        Private Sub Button1_Click_2(sender As System.Object, e As System.EventArgs)
            Dim RC As New clsRCOnline
            Dim Result As Boolean
            Dim ErrorDes As String
            Dim Documento As String
            With RC
                .UdlFileName = gstrBackOfficeUDLName
            End With
            Result = RC.Save(107395)
            If Not Result Then
                ErrorDes = RC.ErrorDes
            Else
                Documento = RC.DocumentNumber
            End If
        End Sub

        Private Sub grpSucursal_Enter(sender As System.Object, e As System.EventArgs)

        End Sub

        Private Sub RadButEfec_CheckedChanged(sender As Object, e As EventArgs) Handles RadButEfec.CheckedChanged

            If (RadButEfec.Checked = True) Then
                checkRadio = RadButEfec
            End If


        End Sub

        Private Sub RadButTarjCr_CheckedChanged(sender As Object, e As EventArgs) Handles RadButTarjCr.CheckedChanged
            If (RadButTarjCr.Checked = True) Then
                checkRadio = RadButTarjCr
            End If
        End Sub

        Private Sub RadButTodo_CheckedChanged(sender As Object, e As EventArgs) Handles RadButTodo.CheckedChanged
            If (RadButTodo.Checked = True) Then
                checkRadio = RadButTodo
            End If
        End Sub

        Private Sub chkReciboCaja_CheckedChanged(sender As Object, e As EventArgs) Handles chkReciboCaja.CheckedChanged
            If chkReciboCaja.Checked Then

                RadButEfec.Enabled = True
                RadButTarjCr.Enabled = True
                RadButTodo.Enabled = True
            Else

                RadButEfec.Enabled = False
                RadButTarjCr.Enabled = False
                RadButTodo.Enabled = False
                RadButEfec.Checked = False
                RadButTarjCr.Checked = False
                RadButTodo.Checked = False

            End If
        End Sub
    End Class
End Namespace
