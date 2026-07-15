Imports DB_Component_V2
Imports CrystalDecisions.CrystalReports.Engine
Imports System.Windows.Forms
Imports BackOffice.Backoffice
Namespace Billing_IO
    Public Class frmVouTCredito
        'Inherits IntegraMenuUserC.IntegraForm
        Inherits IntegraMenuUserC.ContainerUF
        Private frmPrim As frmMain
        Private dsList As DataSet
        Private mintRowCount As Integer
        Private objParameters As Collection
        Private typeMov As String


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
        Friend WithEvents TabList As System.Windows.Forms.TabPage
        Friend WithEvents TabDetalle As System.Windows.Forms.TabPage
        Friend WithEvents grdList As System.Windows.Forms.DataGrid
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents grbRango As System.Windows.Forms.GroupBox
        Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents cboTarjeta As System.Windows.Forms.ComboBox
        Friend WithEvents txtTarjetaNo As System.Windows.Forms.TextBox
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents cmdImportar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents txtFactura As System.Windows.Forms.TextBox
        Friend WithEvents optFactura As System.Windows.Forms.RadioButton
        Friend WithEvents optRemision As System.Windows.Forms.RadioButton
        Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents txtVoucher As System.Windows.Forms.TextBox
        Friend WithEvents Label5 As System.Windows.Forms.Label
        Friend WithEvents Label3 As System.Windows.Forms.Label
        Friend WithEvents Label6 As System.Windows.Forms.Label
        Friend WithEvents txtReferencia As System.Windows.Forms.TextBox
        Friend WithEvents txtAutorizacion As System.Windows.Forms.TextBox
        Friend WithEvents Label8 As System.Windows.Forms.Label
        Friend WithEvents txtCiudad As System.Windows.Forms.TextBox
        Friend WithEvents GroupBox4 As System.Windows.Forms.GroupBox
        Friend WithEvents txtTarjetaHabiente As System.Windows.Forms.TextBox
        Friend WithEvents Label4 As System.Windows.Forms.Label
        Friend WithEvents Label11 As System.Windows.Forms.Label
        Friend WithEvents txtTelefonoHabiente As System.Windows.Forms.TextBox
        Friend WithEvents txtCiudadHabiente As System.Windows.Forms.TextBox
        Friend WithEvents GroupBox5 As System.Windows.Forms.GroupBox
        Friend WithEvents Label12 As System.Windows.Forms.Label
        Friend WithEvents Label13 As System.Windows.Forms.Label
        Friend WithEvents Label14 As System.Windows.Forms.Label
        Friend WithEvents Label15 As System.Windows.Forms.Label
        Friend WithEvents Label16 As System.Windows.Forms.Label
        Friend WithEvents Label17 As System.Windows.Forms.Label
        Friend WithEvents cboMoneda As System.Windows.Forms.ComboBox
        Friend WithEvents cmdAdicionar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdEliminar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtAereo As System.Windows.Forms.TextBox
        Friend WithEvents txtSerie As System.Windows.Forms.TextBox
        Friend WithEvents txtNumero As System.Windows.Forms.TextBox
        Friend WithEvents chkDomestico As System.Windows.Forms.CheckBox
        Friend WithEvents txtTarifa As System.Windows.Forms.TextBox
        Friend WithEvents txtOtros As System.Windows.Forms.TextBox
        Friend WithEvents txtTotal As System.Windows.Forms.TextBox
        Friend WithEvents txtIVA As System.Windows.Forms.TextBox
        Friend WithEvents txtDevolucion As System.Windows.Forms.TextBox
        Friend WithEvents grdTKT As System.Windows.Forms.DataGrid
        Friend WithEvents lblFactura As System.Windows.Forms.Label
        Friend WithEvents DataGridTextBoxColumn4 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn5 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn6 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn7 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTableStyle2 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn8 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn9 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn10 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents Label18 As System.Windows.Forms.Label
        Friend WithEvents txtPlazo As System.Windows.Forms.TextBox
        Friend WithEvents Label19 As System.Windows.Forms.Label
        Friend WithEvents lblProveedor As System.Windows.Forms.Label
        Friend WithEvents txtProveedor As System.Windows.Forms.TextBox
        Friend WithEvents chkFormato As System.Windows.Forms.CheckBox
        Friend WithEvents cmdImprimir As IntegraMenuUserC.uscIntegraBoton
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmVouTCredito))
            Me.tabListDetail = New System.Windows.Forms.TabControl()
            Me.TabList = New System.Windows.Forms.TabPage()
            Me.cmdImprimir = New IntegraMenuUserC.uscIntegraBoton()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.cmdImportar = New IntegraMenuUserC.uscIntegraBoton()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.txtFactura = New System.Windows.Forms.TextBox()
            Me.optFactura = New System.Windows.Forms.RadioButton()
            Me.optRemision = New System.Windows.Forms.RadioButton()
            Me.grdList = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn5 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn6 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn7 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.TabDetalle = New System.Windows.Forms.TabPage()
            Me.GroupBox3 = New System.Windows.Forms.GroupBox()
            Me.chkFormato = New System.Windows.Forms.CheckBox()
            Me.lblProveedor = New IntegraMenuUserC.uscLabel()
            Me.txtProveedor = New System.Windows.Forms.TextBox()
            Me.Label19 = New IntegraMenuUserC.uscLabel()
            Me.txtPlazo = New System.Windows.Forms.TextBox()
            Me.Label18 = New IntegraMenuUserC.uscLabel()
            Me.GroupBox5 = New System.Windows.Forms.GroupBox()
            Me.cboMoneda = New System.Windows.Forms.ComboBox()
            Me.Label17 = New IntegraMenuUserC.uscLabel()
            Me.txtDevolucion = New System.Windows.Forms.TextBox()
            Me.Label16 = New IntegraMenuUserC.uscLabel()
            Me.Label15 = New IntegraMenuUserC.uscLabel()
            Me.Label14 = New IntegraMenuUserC.uscLabel()
            Me.Label13 = New IntegraMenuUserC.uscLabel()
            Me.Label12 = New IntegraMenuUserC.uscLabel()
            Me.txtIVA = New System.Windows.Forms.TextBox()
            Me.txtTotal = New System.Windows.Forms.TextBox()
            Me.txtOtros = New System.Windows.Forms.TextBox()
            Me.txtTarifa = New System.Windows.Forms.TextBox()
            Me.GroupBox4 = New System.Windows.Forms.GroupBox()
            Me.txtCiudadHabiente = New System.Windows.Forms.TextBox()
            Me.txtTelefonoHabiente = New System.Windows.Forms.TextBox()
            Me.Label11 = New IntegraMenuUserC.uscLabel()
            Me.Label4 = New IntegraMenuUserC.uscLabel()
            Me.txtTarjetaHabiente = New System.Windows.Forms.TextBox()
            Me.txtCiudad = New System.Windows.Forms.TextBox()
            Me.Label8 = New IntegraMenuUserC.uscLabel()
            Me.txtAutorizacion = New System.Windows.Forms.TextBox()
            Me.txtReferencia = New System.Windows.Forms.TextBox()
            Me.Label6 = New IntegraMenuUserC.uscLabel()
            Me.Label3 = New IntegraMenuUserC.uscLabel()
            Me.GroupBox2 = New System.Windows.Forms.GroupBox()
            Me.lblFactura = New IntegraMenuUserC.uscLabel()
            Me.txtVoucher = New System.Windows.Forms.TextBox()
            Me.Label5 = New IntegraMenuUserC.uscLabel()
            Me.txtTarjetaNo = New System.Windows.Forms.TextBox()
            Me.cboTarjeta = New System.Windows.Forms.ComboBox()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.grbRango = New System.Windows.Forms.GroupBox()
            Me.grdTKT = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle2 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn8 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn9 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn10 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.chkDomestico = New System.Windows.Forms.CheckBox()
            Me.txtNumero = New System.Windows.Forms.TextBox()
            Me.txtSerie = New System.Windows.Forms.TextBox()
            Me.txtAereo = New System.Windows.Forms.TextBox()
            Me.cmdEliminar = New IntegraMenuUserC.uscIntegraBoton()
            Me.cmdAdicionar = New IntegraMenuUserC.uscIntegraBoton()
            Me.tabListDetail.SuspendLayout()
            Me.TabList.SuspendLayout()
            Me.GroupBox1.SuspendLayout()
            CType(Me.grdList, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.TabDetalle.SuspendLayout()
            Me.GroupBox3.SuspendLayout()
            Me.GroupBox5.SuspendLayout()
            Me.GroupBox4.SuspendLayout()
            Me.GroupBox2.SuspendLayout()
            Me.grbRango.SuspendLayout()
            CType(Me.grdTKT, System.ComponentModel.ISupportInitialize).BeginInit()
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
            Me.tabListDetail.Controls.Add(Me.TabList)
            Me.tabListDetail.Controls.Add(Me.TabDetalle)
            Me.tabListDetail.Location = New System.Drawing.Point(0, 73)
            Me.tabListDetail.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.tabListDetail.Name = "tabListDetail"
            Me.tabListDetail.SelectedIndex = 0
            Me.tabListDetail.Size = New System.Drawing.Size(992, 543)
            Me.tabListDetail.TabIndex = 0
            '
            'TabList
            '
            Me.TabList.Controls.Add(Me.cmdImprimir)
            Me.TabList.Controls.Add(Me.GroupBox1)
            Me.TabList.Controls.Add(Me.grdList)
            Me.TabList.Location = New System.Drawing.Point(4, 26)
            Me.TabList.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.TabList.Name = "TabList"
            Me.TabList.Size = New System.Drawing.Size(984, 513)
            Me.TabList.TabIndex = 0
            Me.TabList.Text = "Lista"
            '
            'cmdImprimir
            '
            Me.cmdImprimir.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdImprimir.Location = New System.Drawing.Point(885, 17)
            Me.cmdImprimir.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.cmdImprimir.Name = "cmdImprimir"
            Me.cmdImprimir.Size = New System.Drawing.Size(85, 31)
            Me.cmdImprimir.TabIndex = 53
            Me.cmdImprimir.Text = "Imprimir"
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.cmdImportar)
            Me.GroupBox1.Controls.Add(Me.Label1)
            Me.GroupBox1.Controls.Add(Me.txtFactura)
            Me.GroupBox1.Controls.Add(Me.optFactura)
            Me.GroupBox1.Controls.Add(Me.optRemision)
            Me.GroupBox1.Location = New System.Drawing.Point(11, 4)
            Me.GroupBox1.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Padding = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.GroupBox1.Size = New System.Drawing.Size(480, 52)
            Me.GroupBox1.TabIndex = 19
            Me.GroupBox1.TabStop = False
            '
            'cmdImportar
            '
            Me.cmdImportar.Location = New System.Drawing.Point(363, 13)
            Me.cmdImportar.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.cmdImportar.Name = "cmdImportar"
            Me.cmdImportar.Size = New System.Drawing.Size(100, 30)
            Me.cmdImportar.TabIndex = 22
            Me.cmdImportar.Text = "Importar"
            '
            'Label1
            '
            Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.Label1.Location = New System.Drawing.Point(203, 21)
            Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(32, 22)
            Me.Label1.TabIndex = 21
            Me.Label1.Text = "No."
            '
            'txtFactura
            '
            Me.txtFactura.Location = New System.Drawing.Point(243, 17)
            Me.txtFactura.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtFactura.Name = "txtFactura"
            Me.txtFactura.Size = New System.Drawing.Size(105, 23)
            Me.txtFactura.TabIndex = 20
            '
            'optFactura
            '
            Me.optFactura.Checked = True
            Me.optFactura.Location = New System.Drawing.Point(8, 13)
            Me.optFactura.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.optFactura.Name = "optFactura"
            Me.optFactura.Size = New System.Drawing.Size(85, 31)
            Me.optFactura.TabIndex = 19
            Me.optFactura.TabStop = True
            Me.optFactura.Text = "Factura"
            '
            'optRemision
            '
            Me.optRemision.Location = New System.Drawing.Point(99, 13)
            Me.optRemision.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.optRemision.Name = "optRemision"
            Me.optRemision.Size = New System.Drawing.Size(96, 31)
            Me.optRemision.TabIndex = 18
            Me.optRemision.Text = "Remisión"
            '
            'grdList
            '
            Me.grdList.DataMember = ""
            Me.grdList.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdList.Location = New System.Drawing.Point(11, 73)
            Me.grdList.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.grdList.Name = "grdList"
            Me.grdList.ReadOnly = True
            Me.grdList.Size = New System.Drawing.Size(960, 418)
            Me.grdList.TabIndex = 0
            Me.grdList.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
            '
            'DataGridTableStyle1
            '
            Me.DataGridTableStyle1.DataGrid = Me.grdList
            Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3, Me.DataGridTextBoxColumn4, Me.DataGridTextBoxColumn5, Me.DataGridTextBoxColumn6, Me.DataGridTextBoxColumn7})
            Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn1
            '
            Me.DataGridTextBoxColumn1.Format = ""
            Me.DataGridTextBoxColumn1.FormatInfo = Nothing
            Me.DataGridTextBoxColumn1.HeaderText = "Factura"
            Me.DataGridTextBoxColumn1.Width = 75
            '
            'DataGridTextBoxColumn2
            '
            Me.DataGridTextBoxColumn2.Format = ""
            Me.DataGridTextBoxColumn2.FormatInfo = Nothing
            Me.DataGridTextBoxColumn2.HeaderText = "Voucher No."
            Me.DataGridTextBoxColumn2.Width = 75
            '
            'DataGridTextBoxColumn3
            '
            Me.DataGridTextBoxColumn3.Format = ""
            Me.DataGridTextBoxColumn3.FormatInfo = Nothing
            Me.DataGridTextBoxColumn3.HeaderText = "Tarjeta"
            Me.DataGridTextBoxColumn3.Width = 75
            '
            'DataGridTextBoxColumn4
            '
            Me.DataGridTextBoxColumn4.Format = ""
            Me.DataGridTextBoxColumn4.FormatInfo = Nothing
            Me.DataGridTextBoxColumn4.HeaderText = "Número"
            Me.DataGridTextBoxColumn4.Width = 75
            '
            'DataGridTextBoxColumn5
            '
            Me.DataGridTextBoxColumn5.Format = ""
            Me.DataGridTextBoxColumn5.FormatInfo = Nothing
            Me.DataGridTextBoxColumn5.HeaderText = "Fecha"
            Me.DataGridTextBoxColumn5.Width = 75
            '
            'DataGridTextBoxColumn6
            '
            Me.DataGridTextBoxColumn6.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn6.Format = " ###,###,###.##"
            Me.DataGridTextBoxColumn6.FormatInfo = Nothing
            Me.DataGridTextBoxColumn6.HeaderText = "Valor"
            Me.DataGridTextBoxColumn6.Width = 75
            '
            'DataGridTextBoxColumn7
            '
            Me.DataGridTextBoxColumn7.Format = ""
            Me.DataGridTextBoxColumn7.FormatInfo = Nothing
            Me.DataGridTextBoxColumn7.HeaderText = "Id"
            Me.DataGridTextBoxColumn7.Width = 0
            '
            'TabDetalle
            '
            Me.TabDetalle.Controls.Add(Me.GroupBox3)
            Me.TabDetalle.Controls.Add(Me.grbRango)
            Me.TabDetalle.Location = New System.Drawing.Point(4, 26)
            Me.TabDetalle.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.TabDetalle.Name = "TabDetalle"
            Me.TabDetalle.Size = New System.Drawing.Size(984, 513)
            Me.TabDetalle.TabIndex = 1
            Me.TabDetalle.Text = "Detalle"
            '
            'GroupBox3
            '
            Me.GroupBox3.Controls.Add(Me.chkFormato)
            Me.GroupBox3.Controls.Add(Me.lblProveedor)
            Me.GroupBox3.Controls.Add(Me.txtProveedor)
            Me.GroupBox3.Controls.Add(Me.Label19)
            Me.GroupBox3.Controls.Add(Me.txtPlazo)
            Me.GroupBox3.Controls.Add(Me.Label18)
            Me.GroupBox3.Controls.Add(Me.GroupBox5)
            Me.GroupBox3.Controls.Add(Me.GroupBox4)
            Me.GroupBox3.Controls.Add(Me.txtCiudad)
            Me.GroupBox3.Controls.Add(Me.Label8)
            Me.GroupBox3.Controls.Add(Me.txtAutorizacion)
            Me.GroupBox3.Controls.Add(Me.txtReferencia)
            Me.GroupBox3.Controls.Add(Me.Label6)
            Me.GroupBox3.Controls.Add(Me.Label3)
            Me.GroupBox3.Controls.Add(Me.GroupBox2)
            Me.GroupBox3.Controls.Add(Me.txtTarjetaNo)
            Me.GroupBox3.Controls.Add(Me.cboTarjeta)
            Me.GroupBox3.Controls.Add(Me.Label2)
            Me.GroupBox3.Location = New System.Drawing.Point(11, 10)
            Me.GroupBox3.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.GroupBox3.Name = "GroupBox3"
            Me.GroupBox3.Padding = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.GroupBox3.Size = New System.Drawing.Size(960, 317)
            Me.GroupBox3.TabIndex = 2
            Me.GroupBox3.TabStop = False
            '
            'chkFormato
            '
            Me.chkFormato.Enabled = False
            Me.chkFormato.Location = New System.Drawing.Point(214, 157)
            Me.chkFormato.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.chkFormato.Name = "chkFormato"
            Me.chkFormato.Size = New System.Drawing.Size(139, 31)
            Me.chkFormato.TabIndex = 17
            Me.chkFormato.Text = "Formato IATA"
            '
            'lblProveedor
            '
            Me.lblProveedor.Location = New System.Drawing.Point(268, 126)
            Me.lblProveedor.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblProveedor.Name = "lblProveedor"
            Me.lblProveedor.Size = New System.Drawing.Size(267, 30)
            Me.lblProveedor.TabIndex = 23
            '
            'txtProveedor
            '
            Me.txtProveedor.Enabled = False
            Me.txtProveedor.Location = New System.Drawing.Point(214, 115)
            Me.txtProveedor.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtProveedor.Name = "txtProveedor"
            Me.txtProveedor.Size = New System.Drawing.Size(31, 23)
            Me.txtProveedor.TabIndex = 16
            '
            'Label19
            '
            Me.Label19.Location = New System.Drawing.Point(129, 126)
            Me.Label19.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label19.Name = "Label19"
            Me.Label19.Size = New System.Drawing.Size(75, 30)
            Me.Label19.TabIndex = 21
            Me.Label19.Text = "Proveedor"
            '
            'txtPlazo
            '
            Me.txtPlazo.Enabled = False
            Me.txtPlazo.Location = New System.Drawing.Point(76, 115)
            Me.txtPlazo.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtPlazo.Name = "txtPlazo"
            Me.txtPlazo.Size = New System.Drawing.Size(31, 23)
            Me.txtPlazo.TabIndex = 15
            '
            'Label18
            '
            Me.Label18.Location = New System.Drawing.Point(22, 126)
            Me.Label18.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label18.Name = "Label18"
            Me.Label18.Size = New System.Drawing.Size(53, 30)
            Me.Label18.TabIndex = 19
            Me.Label18.Text = "Plazo"
            '
            'GroupBox5
            '
            Me.GroupBox5.Controls.Add(Me.cboMoneda)
            Me.GroupBox5.Controls.Add(Me.Label17)
            Me.GroupBox5.Controls.Add(Me.txtDevolucion)
            Me.GroupBox5.Controls.Add(Me.Label16)
            Me.GroupBox5.Controls.Add(Me.Label15)
            Me.GroupBox5.Controls.Add(Me.Label14)
            Me.GroupBox5.Controls.Add(Me.Label13)
            Me.GroupBox5.Controls.Add(Me.Label12)
            Me.GroupBox5.Controls.Add(Me.txtIVA)
            Me.GroupBox5.Controls.Add(Me.txtTotal)
            Me.GroupBox5.Controls.Add(Me.txtOtros)
            Me.GroupBox5.Controls.Add(Me.txtTarifa)
            Me.GroupBox5.Location = New System.Drawing.Point(556, 104)
            Me.GroupBox5.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.GroupBox5.Name = "GroupBox5"
            Me.GroupBox5.Padding = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.GroupBox5.Size = New System.Drawing.Size(395, 190)
            Me.GroupBox5.TabIndex = 4
            Me.GroupBox5.TabStop = False
            '
            'cboMoneda
            '
            Me.cboMoneda.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboMoneda.Enabled = False
            Me.cboMoneda.Location = New System.Drawing.Point(312, 65)
            Me.cboMoneda.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.cboMoneda.Name = "cboMoneda"
            Me.cboMoneda.Size = New System.Drawing.Size(73, 25)
            Me.cboMoneda.TabIndex = 24
            '
            'Label17
            '
            Me.Label17.Location = New System.Drawing.Point(248, 69)
            Me.Label17.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label17.Name = "Label17"
            Me.Label17.Size = New System.Drawing.Size(64, 30)
            Me.Label17.TabIndex = 10
            Me.Label17.Text = "Moneda"
            '
            'txtDevolucion
            '
            Me.txtDevolucion.Enabled = False
            Me.txtDevolucion.Location = New System.Drawing.Point(248, 149)
            Me.txtDevolucion.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtDevolucion.Name = "txtDevolucion"
            Me.txtDevolucion.Size = New System.Drawing.Size(132, 23)
            Me.txtDevolucion.TabIndex = 25
            Me.txtDevolucion.Text = "0"
            Me.txtDevolucion.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'Label16
            '
            Me.Label16.Location = New System.Drawing.Point(248, 118)
            Me.Label16.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label16.Name = "Label16"
            Me.Label16.Size = New System.Drawing.Size(133, 21)
            Me.Label16.TabIndex = 8
            Me.Label16.Text = "Base Devolución"
            '
            'Label15
            '
            Me.Label15.Location = New System.Drawing.Point(13, 152)
            Me.Label15.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label15.Name = "Label15"
            Me.Label15.Size = New System.Drawing.Size(43, 30)
            Me.Label15.TabIndex = 7
            Me.Label15.Text = "Total"
            '
            'Label14
            '
            Me.Label14.Location = New System.Drawing.Point(13, 110)
            Me.Label14.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label14.Name = "Label14"
            Me.Label14.Size = New System.Drawing.Size(43, 30)
            Me.Label14.TabIndex = 6
            Me.Label14.Text = "Otros"
            '
            'Label13
            '
            Me.Label13.Location = New System.Drawing.Point(13, 73)
            Me.Label13.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label13.Name = "Label13"
            Me.Label13.Size = New System.Drawing.Size(32, 30)
            Me.Label13.TabIndex = 5
            Me.Label13.Text = "IVA"
            '
            'Label12
            '
            Me.Label12.Location = New System.Drawing.Point(13, 34)
            Me.Label12.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label12.Name = "Label12"
            Me.Label12.Size = New System.Drawing.Size(53, 30)
            Me.Label12.TabIndex = 4
            Me.Label12.Text = "Tarifa"
            '
            'txtIVA
            '
            Me.txtIVA.Enabled = False
            Me.txtIVA.Location = New System.Drawing.Point(88, 65)
            Me.txtIVA.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtIVA.Name = "txtIVA"
            Me.txtIVA.Size = New System.Drawing.Size(132, 23)
            Me.txtIVA.TabIndex = 22
            Me.txtIVA.Text = "0"
            Me.txtIVA.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'txtTotal
            '
            Me.txtTotal.Enabled = False
            Me.txtTotal.Location = New System.Drawing.Point(88, 149)
            Me.txtTotal.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtTotal.Name = "txtTotal"
            Me.txtTotal.Size = New System.Drawing.Size(132, 23)
            Me.txtTotal.TabIndex = 19
            Me.txtTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'txtOtros
            '
            Me.txtOtros.Enabled = False
            Me.txtOtros.Location = New System.Drawing.Point(88, 107)
            Me.txtOtros.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtOtros.Name = "txtOtros"
            Me.txtOtros.Size = New System.Drawing.Size(132, 23)
            Me.txtOtros.TabIndex = 23
            Me.txtOtros.Text = "0"
            Me.txtOtros.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'txtTarifa
            '
            Me.txtTarifa.Enabled = False
            Me.txtTarifa.Location = New System.Drawing.Point(88, 25)
            Me.txtTarifa.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtTarifa.Name = "txtTarifa"
            Me.txtTarifa.Size = New System.Drawing.Size(132, 23)
            Me.txtTarifa.TabIndex = 21
            Me.txtTarifa.Text = "0"
            Me.txtTarifa.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'GroupBox4
            '
            Me.GroupBox4.Controls.Add(Me.txtCiudadHabiente)
            Me.GroupBox4.Controls.Add(Me.txtTelefonoHabiente)
            Me.GroupBox4.Controls.Add(Me.Label11)
            Me.GroupBox4.Controls.Add(Me.Label4)
            Me.GroupBox4.Controls.Add(Me.txtTarjetaHabiente)
            Me.GroupBox4.Location = New System.Drawing.Point(12, 189)
            Me.GroupBox4.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.GroupBox4.Name = "GroupBox4"
            Me.GroupBox4.Padding = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.GroupBox4.Size = New System.Drawing.Size(491, 105)
            Me.GroupBox4.TabIndex = 3
            Me.GroupBox4.TabStop = False
            Me.GroupBox4.Text = "Tarheta Habiente"
            '
            'txtCiudadHabiente
            '
            Me.txtCiudadHabiente.Enabled = False
            Me.txtCiudadHabiente.Location = New System.Drawing.Point(299, 65)
            Me.txtCiudadHabiente.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtCiudadHabiente.Name = "txtCiudadHabiente"
            Me.txtCiudadHabiente.Size = New System.Drawing.Size(180, 23)
            Me.txtCiudadHabiente.TabIndex = 20
            '
            'txtTelefonoHabiente
            '
            Me.txtTelefonoHabiente.Enabled = False
            Me.txtTelefonoHabiente.Location = New System.Drawing.Point(85, 65)
            Me.txtTelefonoHabiente.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtTelefonoHabiente.Name = "txtTelefonoHabiente"
            Me.txtTelefonoHabiente.Size = New System.Drawing.Size(148, 23)
            Me.txtTelefonoHabiente.TabIndex = 19
            '
            'Label11
            '
            Me.Label11.Location = New System.Drawing.Point(11, 73)
            Me.Label11.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label11.Name = "Label11"
            Me.Label11.Size = New System.Drawing.Size(64, 21)
            Me.Label11.TabIndex = 4
            Me.Label11.Text = "Teléfono"
            '
            'Label4
            '
            Me.Label4.Location = New System.Drawing.Point(245, 73)
            Me.Label4.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label4.Name = "Label4"
            Me.Label4.Size = New System.Drawing.Size(64, 21)
            Me.Label4.TabIndex = 3
            Me.Label4.Text = "Ciudad"
            '
            'txtTarjetaHabiente
            '
            Me.txtTarjetaHabiente.Enabled = False
            Me.txtTarjetaHabiente.Location = New System.Drawing.Point(11, 31)
            Me.txtTarjetaHabiente.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtTarjetaHabiente.Name = "txtTarjetaHabiente"
            Me.txtTarjetaHabiente.Size = New System.Drawing.Size(468, 23)
            Me.txtTarjetaHabiente.TabIndex = 18
            '
            'txtCiudad
            '
            Me.txtCiudad.Enabled = False
            Me.txtCiudad.Location = New System.Drawing.Point(736, 73)
            Me.txtCiudad.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtCiudad.Name = "txtCiudad"
            Me.txtCiudad.Size = New System.Drawing.Size(212, 23)
            Me.txtCiudad.TabIndex = 11
            '
            'Label8
            '
            Me.Label8.Location = New System.Drawing.Point(672, 77)
            Me.Label8.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label8.Name = "Label8"
            Me.Label8.Size = New System.Drawing.Size(53, 30)
            Me.Label8.TabIndex = 14
            Me.Label8.Text = "Ciudad"
            '
            'txtAutorizacion
            '
            Me.txtAutorizacion.Enabled = False
            Me.txtAutorizacion.Location = New System.Drawing.Point(373, 73)
            Me.txtAutorizacion.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtAutorizacion.Name = "txtAutorizacion"
            Me.txtAutorizacion.Size = New System.Drawing.Size(276, 23)
            Me.txtAutorizacion.TabIndex = 10
            '
            'txtReferencia
            '
            Me.txtReferencia.Enabled = False
            Me.txtReferencia.Location = New System.Drawing.Point(128, 73)
            Me.txtReferencia.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtReferencia.Name = "txtReferencia"
            Me.txtReferencia.Size = New System.Drawing.Size(132, 23)
            Me.txtReferencia.TabIndex = 9
            '
            'Label6
            '
            Me.Label6.AutoSize = True
            Me.Label6.Location = New System.Drawing.Point(288, 77)
            Me.Label6.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label6.Name = "Label6"
            Me.Label6.Size = New System.Drawing.Size(86, 17)
            Me.Label6.TabIndex = 8
            Me.Label6.Text = "Autorización"
            '
            'Label3
            '
            Me.Label3.Location = New System.Drawing.Point(21, 77)
            Me.Label3.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label3.Name = "Label3"
            Me.Label3.Size = New System.Drawing.Size(85, 30)
            Me.Label3.TabIndex = 6
            Me.Label3.Text = "Referencia"
            '
            'GroupBox2
            '
            Me.GroupBox2.Controls.Add(Me.lblFactura)
            Me.GroupBox2.Controls.Add(Me.txtVoucher)
            Me.GroupBox2.Controls.Add(Me.Label5)
            Me.GroupBox2.Location = New System.Drawing.Point(11, 10)
            Me.GroupBox2.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.GroupBox2.Name = "GroupBox2"
            Me.GroupBox2.Padding = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.GroupBox2.Size = New System.Drawing.Size(320, 52)
            Me.GroupBox2.TabIndex = 1
            Me.GroupBox2.TabStop = False
            '
            'lblFactura
            '
            Me.lblFactura.Location = New System.Drawing.Point(11, 18)
            Me.lblFactura.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblFactura.Name = "lblFactura"
            Me.lblFactura.Size = New System.Drawing.Size(96, 21)
            Me.lblFactura.TabIndex = 9
            '
            'txtVoucher
            '
            Me.txtVoucher.Enabled = False
            Me.txtVoucher.Location = New System.Drawing.Point(203, 14)
            Me.txtVoucher.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtVoucher.Name = "txtVoucher"
            Me.txtVoucher.Size = New System.Drawing.Size(105, 23)
            Me.txtVoucher.TabIndex = 6
            Me.txtVoucher.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'Label5
            '
            Me.Label5.Location = New System.Drawing.Point(117, 17)
            Me.Label5.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label5.Name = "Label5"
            Me.Label5.Size = New System.Drawing.Size(89, 30)
            Me.Label5.TabIndex = 8
            Me.Label5.Text = "Voucher No."
            '
            'txtTarjetaNo
            '
            Me.txtTarjetaNo.Enabled = False
            Me.txtTarjetaNo.Location = New System.Drawing.Point(739, 21)
            Me.txtTarjetaNo.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtTarjetaNo.MaxLength = 4
            Me.txtTarjetaNo.Name = "txtTarjetaNo"
            Me.txtTarjetaNo.Size = New System.Drawing.Size(212, 23)
            Me.txtTarjetaNo.TabIndex = 8
            '
            'cboTarjeta
            '
            Me.cboTarjeta.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboTarjeta.Enabled = False
            Me.cboTarjeta.Location = New System.Drawing.Point(395, 21)
            Me.cboTarjeta.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.cboTarjeta.Name = "cboTarjeta"
            Me.cboTarjeta.Size = New System.Drawing.Size(340, 25)
            Me.cboTarjeta.TabIndex = 7
            '
            'Label2
            '
            Me.Label2.Location = New System.Drawing.Point(341, 27)
            Me.Label2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(53, 30)
            Me.Label2.TabIndex = 0
            Me.Label2.Text = "Tarjeta"
            '
            'grbRango
            '
            Me.grbRango.Controls.Add(Me.grdTKT)
            Me.grbRango.Controls.Add(Me.chkDomestico)
            Me.grbRango.Controls.Add(Me.txtNumero)
            Me.grbRango.Controls.Add(Me.txtSerie)
            Me.grbRango.Controls.Add(Me.txtAereo)
            Me.grbRango.Controls.Add(Me.cmdEliminar)
            Me.grbRango.Controls.Add(Me.cmdAdicionar)
            Me.grbRango.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.grbRango.Location = New System.Drawing.Point(11, 335)
            Me.grbRango.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.grbRango.Name = "grbRango"
            Me.grbRango.Padding = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.grbRango.Size = New System.Drawing.Size(960, 157)
            Me.grbRango.TabIndex = 5
            Me.grbRango.TabStop = False
            Me.grbRango.Text = "Tiquetes"
            '
            'grdTKT
            '
            Me.grdTKT.DataMember = ""
            Me.grdTKT.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdTKT.Location = New System.Drawing.Point(360, 12)
            Me.grdTKT.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.grdTKT.Name = "grdTKT"
            Me.grdTKT.ReadOnly = True
            Me.grdTKT.Size = New System.Drawing.Size(576, 136)
            Me.grdTKT.TabIndex = 51
            Me.grdTKT.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle2})
            '
            'DataGridTableStyle2
            '
            Me.DataGridTableStyle2.DataGrid = Me.grdTKT
            Me.DataGridTableStyle2.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn8, Me.DataGridTextBoxColumn9, Me.DataGridTextBoxColumn10})
            Me.DataGridTableStyle2.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn8
            '
            Me.DataGridTextBoxColumn8.Format = ""
            Me.DataGridTextBoxColumn8.FormatInfo = Nothing
            Me.DataGridTextBoxColumn8.HeaderText = "Aerolinea"
            Me.DataGridTextBoxColumn8.Width = 75
            '
            'DataGridTextBoxColumn9
            '
            Me.DataGridTextBoxColumn9.Format = ""
            Me.DataGridTextBoxColumn9.FormatInfo = Nothing
            Me.DataGridTextBoxColumn9.HeaderText = "Tiquete"
            Me.DataGridTextBoxColumn9.Width = 75
            '
            'DataGridTextBoxColumn10
            '
            Me.DataGridTextBoxColumn10.Format = ""
            Me.DataGridTextBoxColumn10.FormatInfo = Nothing
            Me.DataGridTextBoxColumn10.HeaderText = "Domestico"
            Me.DataGridTextBoxColumn10.Width = 75
            '
            'chkDomestico
            '
            Me.chkDomestico.Enabled = False
            Me.chkDomestico.Location = New System.Drawing.Point(11, 73)
            Me.chkDomestico.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.chkDomestico.Name = "chkDomestico"
            Me.chkDomestico.Size = New System.Drawing.Size(107, 31)
            Me.chkDomestico.TabIndex = 29
            Me.chkDomestico.Text = "Domestico"
            '
            'txtNumero
            '
            Me.txtNumero.Enabled = False
            Me.txtNumero.Location = New System.Drawing.Point(117, 31)
            Me.txtNumero.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtNumero.Name = "txtNumero"
            Me.txtNumero.Size = New System.Drawing.Size(132, 23)
            Me.txtNumero.TabIndex = 28
            '
            'txtSerie
            '
            Me.txtSerie.Enabled = False
            Me.txtSerie.Location = New System.Drawing.Point(53, 31)
            Me.txtSerie.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtSerie.MaxLength = 4
            Me.txtSerie.Name = "txtSerie"
            Me.txtSerie.Size = New System.Drawing.Size(63, 23)
            Me.txtSerie.TabIndex = 27
            '
            'txtAereo
            '
            Me.txtAereo.Enabled = False
            Me.txtAereo.Location = New System.Drawing.Point(11, 31)
            Me.txtAereo.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtAereo.MaxLength = 3
            Me.txtAereo.Name = "txtAereo"
            Me.txtAereo.Size = New System.Drawing.Size(41, 23)
            Me.txtAereo.TabIndex = 26
            '
            'cmdEliminar
            '
            Me.cmdEliminar.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdEliminar.Location = New System.Drawing.Point(256, 111)
            Me.cmdEliminar.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.cmdEliminar.Name = "cmdEliminar"
            Me.cmdEliminar.Size = New System.Drawing.Size(96, 30)
            Me.cmdEliminar.TabIndex = 50
            Me.cmdEliminar.Text = "Eliminar"
            '
            'cmdAdicionar
            '
            Me.cmdAdicionar.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdAdicionar.Location = New System.Drawing.Point(256, 73)
            Me.cmdAdicionar.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.cmdAdicionar.Name = "cmdAdicionar"
            Me.cmdAdicionar.Size = New System.Drawing.Size(96, 30)
            Me.cmdAdicionar.TabIndex = 30
            Me.cmdAdicionar.Text = "Adicionar"
            '
            'frmVouTCredito
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 17.0!)
            Me.ClientSize = New System.Drawing.Size(992, 616)
            Me.Controls.Add(Me.tabListDetail)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.Name = "frmVouTCredito"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.Manual
            Me.Text = "Vouchers de Tarjetas Crédito"
            Me.Controls.SetChildIndex(Me.tabListDetail, 0)
            Me.tabListDetail.ResumeLayout(False)
            Me.TabList.ResumeLayout(False)
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            CType(Me.grdList, System.ComponentModel.ISupportInitialize).EndInit()
            Me.TabDetalle.ResumeLayout(False)
            Me.GroupBox3.ResumeLayout(False)
            Me.GroupBox3.PerformLayout()
            Me.GroupBox5.ResumeLayout(False)
            Me.GroupBox5.PerformLayout()
            Me.GroupBox4.ResumeLayout(False)
            Me.GroupBox4.PerformLayout()
            Me.GroupBox2.ResumeLayout(False)
            Me.GroupBox2.PerformLayout()
            Me.grbRango.ResumeLayout(False)
            Me.grbRango.PerformLayout()
            CType(Me.grdTKT, System.ComponentModel.ISupportInitialize).EndInit()
            Me.ResumeLayout(False)

        End Sub

#End Region

        Private Sub frmVouTCredito_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

            'frmPrim = Me.ParentForm
            ''frmPrim.tlbPrincipal.Buttons.Item(0).Enabled = False    'primero
            ''frmPrim.tlbPrincipal.Buttons.Item(1).Enabled = False    'anterior
            ''frmPrim.tlbPrincipal.Buttons.Item(2).Enabled = False    'siguiente
            ''frmPrim.tlbPrincipal.Buttons.Item(3).Enabled = False    'ultimo
            ''frmPrim.tlbPrincipal.Buttons.Item(4).Enabled = True
            ''frmPrim.tlbPrincipal.Buttons.Item(6).Enabled = False    'editar
            ''frmPrim.tlbPrincipal.Buttons.Item(7).Enabled = False    'salvar
            ''frmPrim.tlbPrincipal.Buttons.Item(8).Enabled = False    'deshacer
            ''frmPrim.tlbPrincipal.Buttons.Item(9).Enabled = False    'eliminar

            ' moneda
            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.SPName = "sp_GetCoin"
            objParameters = New Collection
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

            Dim dsMon As DataSet
            If objDatabase.ExecuteSP() Then
                dsMon = objDatabase.Dataset
            Else
                MessageBox.Show("No se pudo cargar la moneda",
                    "Vouchers TC", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If

            Me.cboMoneda.DataSource = dsMon.Tables(0)
            Me.cboMoneda.DisplayMember = "IATACode"
            Me.cboMoneda.ValueMember = "IATACode"

            dsMon = Nothing
            objDatabase = Nothing

            Dim objDatabase1 As New DataBaseCompV2.clsDbOperation
            objDatabase1.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase1.SPName = "sp_GetTC"
            objParameters = New Collection
            objDatabase1.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

            Dim dsTarjeta As DataSet
            If objDatabase1.ExecuteSP() Then
                dsTarjeta = objDatabase1.Dataset
            Else
                MessageBox.Show("No se pudo cargar la lista de tarjetas",
                    "Vouchers TC", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If

            Me.cboTarjeta.DataSource = dsTarjeta.Tables(0)
            Me.cboTarjeta.DisplayMember = "Name"
            Me.cboTarjeta.ValueMember = "Id"

            objDatabase1 = Nothing

            mintRowCount = 0


            ''frmPrim.tlbPrincipal.Buttons.Item(0).Enabled = True    'primero
            ''frmPrim.tlbPrincipal.Buttons.Item(1).Enabled = True    'anterior
            ''frmPrim.tlbPrincipal.Buttons.Item(2).Enabled = True    'siguiente
            ''frmPrim.tlbPrincipal.Buttons.Item(3).Enabled = True    'ultimo
            ''frmPrim.tlbPrincipal.Buttons.Item(6).Enabled = True    'editar
            ''frmPrim.tlbPrincipal.Buttons.Item(9).Enabled = True   'eliminar


            dsList = New DataSet
            Dim tblAccount As New DataTable("VouTCredito")
            tblAccount.Columns.Add("Id", System.Type.GetType("System.Int32"))
            tblAccount.Columns.Add("InvoiceId", System.Type.GetType("System.Int32"))
            tblAccount.Columns.Add("Factura", System.Type.GetType("System.String"))
            tblAccount.Columns.Add("VoucherNo", System.Type.GetType("System.String"))
            tblAccount.Columns.Add("Proveedor", System.Type.GetType("System.String"))
            tblAccount.Columns.Add("Sigla", System.Type.GetType("System.String"))
            tblAccount.Columns.Add("Tipo", System.Type.GetType("System.Boolean"))
            tblAccount.Columns.Add("PaymentCardsId", System.Type.GetType("System.Int32"))
            tblAccount.Columns.Add("TarjetaHabiente", System.Type.GetType("System.String"))
            tblAccount.Columns.Add("Telefono", System.Type.GetType("System.String"))
            tblAccount.Columns.Add("CiudadTelefono", System.Type.GetType("System.String"))
            tblAccount.Columns.Add("PaymentCardClassesId", System.Type.GetType("System.Int32"))
            tblAccount.Columns.Add("Tarjeta", System.Type.GetType("System.String"))
            tblAccount.Columns.Add("TarjetaNumero", System.Type.GetType("System.String"))
            tblAccount.Columns.Add("VenceMes", System.Type.GetType("System.Int32"))
            tblAccount.Columns.Add("VenceAno", System.Type.GetType("System.Int32"))
            tblAccount.Columns.Add("Referencia", System.Type.GetType("System.String"))
            tblAccount.Columns.Add("Autorizacion", System.Type.GetType("System.String"))
            tblAccount.Columns.Add("Ciudad", System.Type.GetType("System.String"))
            tblAccount.Columns.Add("Fecha", System.Type.GetType("System.DateTime"))
            tblAccount.Columns.Add("Plazo", System.Type.GetType("System.Int32"))
            tblAccount.Columns.Add("Moneda", System.Type.GetType("System.String"))
            tblAccount.Columns.Add("Tarifa", System.Type.GetType("System.Decimal"))
            tblAccount.Columns.Add("Iva", System.Type.GetType("System.Decimal"))
            tblAccount.Columns.Add("Otros", System.Type.GetType("System.Decimal"))
            tblAccount.Columns.Add("BaseDevolucion", System.Type.GetType("System.Decimal"))
            tblAccount.Columns.Add("Valor", System.Type.GetType("System.Decimal"))
            dsList.Tables.Add(tblAccount)

            Me.grdList.DataSource = dsList.Tables(0)
            Me.grdList.TableStyles(0).MappingName = dsList.Tables(0).TableName
            Me.grdList.TableStyles(0).GridColumnStyles(0).MappingName = "Factura"
            Me.grdList.TableStyles(0).GridColumnStyles(1).MappingName = "VoucherNo"
            Me.grdList.TableStyles(0).GridColumnStyles(2).MappingName = "Tarjeta"
            Me.grdList.TableStyles(0).GridColumnStyles(3).MappingName = "TarjetaNumero"
            Me.grdList.TableStyles(0).GridColumnStyles(4).MappingName = "Fecha"
            Me.grdList.TableStyles(0).GridColumnStyles(5).MappingName = "Valor"
            Me.grdList.TableStyles(0).GridColumnStyles(6).MappingName = "Id"

            'dsTKT = New DataSet
            Dim tblT As New DataTable("VouTCreditoTKT")
            tblT.Columns.Add("Id", System.Type.GetType("System.Int32"))
            tblT.Columns.Add("VouId", System.Type.GetType("System.Int32"))
            tblT.Columns.Add("Aerolinea", System.Type.GetType("System.String"))
            tblT.Columns.Add("TKT", System.Type.GetType("System.String"))
            tblT.Columns.Add("Domestico", System.Type.GetType("System.Boolean"))
            dsList.Tables.Add(tblT)

            Me.grdTKT.DataSource = dsList.Tables(1)
            Me.grdTKT.TableStyles(0).MappingName = dsList.Tables(1).TableName
            Me.grdTKT.TableStyles(0).GridColumnStyles(0).MappingName = "Aerolinea"
            Me.grdTKT.TableStyles(0).GridColumnStyles(1).MappingName = "TKT"
            Me.grdTKT.TableStyles(0).GridColumnStyles(2).MappingName = "Domestico"

            Me.tabListDetail.SelectedTab = Me.TabList

        End Sub

        Private Sub Edition()   'habilitacion de botones y campos en edicion

            ''frmPrim.tlbPrincipal.Buttons.Item(0).Enabled = False    'primero
            ''frmPrim.tlbPrincipal.Buttons.Item(1).Enabled = False    'anterior
            ''frmPrim.tlbPrincipal.Buttons.Item(2).Enabled = False    'siguiente
            ''frmPrim.tlbPrincipal.Buttons.Item(3).Enabled = False    'ultimo
            ''frmPrim.tlbPrincipal.Buttons.Item(4).Enabled = False    'buscar
            ''frmPrim.tlbPrincipal.Buttons.Item(5).Enabled = False   'new
            ''frmPrim.tlbPrincipal.Buttons.Item(6).Enabled = False    'editar
            ''frmPrim.tlbPrincipal.Buttons.Item(7).Enabled = True    'salvar
            ''frmPrim.tlbPrincipal.Buttons.Item(8).Enabled = True    'deshacer
            ''frmPrim.tlbPrincipal.Buttons.Item(9).Enabled = False    'eliminar

            Me.TabList.Enabled = False
            Me.lblFactura.Text = Me.txtFactura.Text
            Me.txtVoucher.Enabled = True
            Me.cboTarjeta.Enabled = True
            Me.txtTarjetaNo.Enabled = True
            Me.txtReferencia.Enabled = True
            Me.txtAutorizacion.Enabled = True
            Me.txtCiudad.Enabled = True
            Me.txtTarjetaHabiente.Enabled = True
            Me.txtTelefonoHabiente.Enabled = True
            Me.txtCiudadHabiente.Enabled = True
            Me.txtTarifa.Enabled = True
            Me.txtIVA.Enabled = True
            Me.txtOtros.Enabled = True
            'Me.txtTotal.Enabled = True
            Me.cboMoneda.Enabled = True
            Me.txtDevolucion.Enabled = True
            Me.txtAereo.Enabled = True
            Me.txtSerie.Enabled = True
            Me.txtNumero.Enabled = True
            Me.chkDomestico.Enabled = True
            Me.cmdAdicionar.Enabled = True
            Me.cmdEliminar.Enabled = True
            Me.txtPlazo.Enabled = True
            Me.txtProveedor.Enabled = True
            Me.chkFormato.Enabled = True
            Me.tabListDetail.SelectedTab = Me.TabDetalle
            Me.txtVoucher.Focus()

        End Sub

        Private Sub grdList_CurrentCellChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles grdList.CurrentCellChanged

            If Me.grdList.VisibleRowCount > 0 Then

                Me.txtFactura.Text = Me.grdList.Item(Me.grdList.CurrentCell.RowNumber, 0)

            End If

        End Sub

        Private Sub NoEdition()

            ''frmPrim.tlbPrincipal.Buttons.Item(0).Enabled = True    'primero
            ''frmPrim.tlbPrincipal.Buttons.Item(1).Enabled = True    'anterior
            ''frmPrim.tlbPrincipal.Buttons.Item(2).Enabled = True    'siguiente
            ''frmPrim.tlbPrincipal.Buttons.Item(3).Enabled = True    'ultimo
            ''frmPrim.tlbPrincipal.Buttons.Item(4).Enabled = True    'buscar
            ''frmPrim.tlbPrincipal.Buttons.Item(5).Enabled = True   'new
            ''frmPrim.tlbPrincipal.Buttons.Item(6).Enabled = True    'editar
            ''frmPrim.tlbPrincipal.Buttons.Item(7).Enabled = False    'salvar
            ''frmPrim.tlbPrincipal.Buttons.Item(8).Enabled = False    'deshacer
            ''frmPrim.tlbPrincipal.Buttons.Item(9).Enabled = True    'eliminar

            Me.TabList.Enabled = True
            Me.txtVoucher.Enabled = False
            Me.cboTarjeta.Enabled = False
            Me.txtTarjetaNo.Enabled = False
            Me.txtReferencia.Enabled = False
            Me.txtAutorizacion.Enabled = False
            Me.txtCiudad.Enabled = False
            Me.txtTarjetaHabiente.Enabled = False
            Me.txtTelefonoHabiente.Enabled = False
            Me.txtCiudadHabiente.Enabled = False
            Me.txtTarifa.Enabled = False
            Me.txtIVA.Enabled = False
            Me.txtOtros.Enabled = False
            'Me.txtTotal.Enabled = True
            Me.cboMoneda.Enabled = False
            Me.txtDevolucion.Enabled = False
            Me.txtAereo.Enabled = False
            Me.txtSerie.Enabled = False
            Me.txtNumero.Enabled = False
            Me.chkDomestico.Enabled = False
            Me.cmdAdicionar.Enabled = False
            Me.cmdEliminar.Enabled = False
            Me.txtPlazo.Enabled = False
            Me.txtProveedor.Enabled = False
            Me.chkFormato.Enabled = False
            Me.tabListDetail.SelectedTab = Me.TabList

        End Sub

        Private Sub Clear()

            Me.lblFactura.Text = ""
            Me.txtVoucher.Text = ""
            Me.cboTarjeta.SelectedIndex = 0
            Me.txtTarjetaNo.Text = ""
            Me.txtReferencia.Text = ""
            Me.txtAutorizacion.Text = ""
            Me.txtCiudad.Text = ""
            Me.txtTarjetaHabiente.Text = ""
            Me.txtTelefonoHabiente.Text = ""
            Me.txtCiudadHabiente.Text = ""
            Me.txtTarifa.Text = 0
            Me.txtIVA.Text = 0
            Me.txtOtros.Text = 0
            Me.txtTotal.Text = 0
            Me.cboMoneda.SelectedIndex = 0
            Me.txtDevolucion.Text = 0
            Me.txtAereo.Text = ""
            Me.txtSerie.Text = ""
            Me.txtNumero.Text = ""
            Me.chkDomestico.Checked = False
            Me.lblProveedor.Text = ""

            Me.txtPlazo.Text = 0
            Me.txtProveedor.Text = ""
            Me.chkFormato.Checked = True

            Try
                dsList.Tables(1).Rows.Clear()

            Catch ex As Exception

            End Try

        End Sub

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)

            Dim intSel As Integer

            Select Case intButtomIndex
                Case 0 'Primero

                    Try
                        Call gFirstitem(Me.grdList)
                    Catch ex As Exception
                    End Try

                Case 1 'Anterior

                    Try
                        Call gPrevItem(Me.grdList)
                    Catch ex As Exception
                    End Try

                Case 2 'Siguiente

                    Try
                        Call gNextItem(Me.grdList, mintRowCount)
                    Catch ex As Exception
                    End Try

                Case 3 'Ultimo
                    Try
                        mintRowCount = dsList.Tables(0).Rows.Count - 1
                        Call gLastItem(Me.grdList, mintRowCount)
                    Catch ex As Exception
                    End Try

                Case 4 'Buscar
                    Search()
                Case 5 'Nuevo

                    Call NewV()

                Case 6 'Editar

                    typeMov = "2"    ' modificado
                    Me.tabListDetail.SelectedTab = Me.TabDetalle
                    Dim oo As Object
                    Dim ee As System.EventArgs
                    tabListDetail_Click(oo, ee)
                    Me.Edition()

                Case 7 'Grabar

                    Call Save()

                Case 8 'Deshacer

                    Me.NoEdition()
                    Me.tabListDetail.SelectedTab = Me.TabList

                Case 9 'Eliminar

                    Call DeleteDocument()

                Case 10 'Salir
                    Me.Close()
            End Select

        End Sub

        Private Sub Search()

            Dim objBusca As New frmBuscaVoucher
            Dim blnSearchOK As Boolean = False

            Me.tabListDetail.SelectedTab = Me.TabList

            objBusca.ShowDialog()

            blnSearchOK = objBusca.SearchOk

            If blnSearchOK = True Then

                dsList = objBusca.dsVoucher

                Me.grdList.DataSource = dsList.Tables(0)
                Me.grdList.TableStyles(0).MappingName = dsList.Tables(0).TableName
                Me.grdList.TableStyles(0).GridColumnStyles(0).MappingName = "Factura"
                Me.grdList.TableStyles(0).GridColumnStyles(1).MappingName = "VoucherNo"
                Me.grdList.TableStyles(0).GridColumnStyles(2).MappingName = "Tarjeta"
                Me.grdList.TableStyles(0).GridColumnStyles(3).MappingName = "TarjetaNumero"
                Me.grdList.TableStyles(0).GridColumnStyles(4).MappingName = "Fecha"
                Me.grdList.TableStyles(0).GridColumnStyles(5).MappingName = "Valor"
                Me.grdList.TableStyles(0).GridColumnStyles(6).MappingName = "Id"

                mintRowCount = dsList.Tables(0).Rows.Count - 1

                Try
                    Me.txtFactura.Text = dsList.Tables(0).Rows(Me.grdList.CurrentCell.RowNumber).Item("Factura")

                Catch ex As Exception

                End Try

            End If
            objBusca = Nothing

            If Me.grdList.VisibleRowCount > 0 Then

                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)

            End If


        End Sub

        Private Sub tabListDetail_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles tabListDetail.Click

            If Me.tabListDetail.SelectedTab.Name = "TabDetalle" Then

                ''frmPrim.tlbPrincipal.Buttons.Item(0).Enabled = False    'primero
                ''frmPrim.tlbPrincipal.Buttons.Item(1).Enabled = False    'anterior
                ''frmPrim.tlbPrincipal.Buttons.Item(2).Enabled = False    'siguiente
                ''frmPrim.tlbPrincipal.Buttons.Item(3).Enabled = False    'ultimo

                'If IsDBNull(Me.grdList.Item(Me.grdList.CurrentCell.RowNumber, 6)) Then
                '    Exit Sub
                'End If

                If Me.grdList.VisibleRowCount > 0 Then

                    Dim objDatabase As New DataBaseCompV2.clsDbOperation
                    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                    objDatabase.SPName = "sp_LoadVoucherTC"
                    objParameters = New Collection
                    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

                    AddParameter("@intId", DbType.Int32,
                        Me.grdList.Item(Me.grdList.CurrentCell.RowNumber, 6),
                        ParameterDirection.Input)


                    If objDatabase.ExecuteSP(objParameters) Then

                        dsList = objDatabase.Dataset

                        If dsList.Tables(0).Rows.Count > 0 Then

                            Me.txtVoucher.Text = dsList.Tables(0).Rows(0).Item("VoucherNo")
                            Me.lblFactura.Text = dsList.Tables(0).Rows(0).Item("Factura")
                            Me.cboTarjeta.Text = dsList.Tables(0).Rows(0).Item("Tarjeta")
                            Me.txtTarjetaNo.Text = dsList.Tables(0).Rows(0).Item("TarjetaNumero")
                            Me.txtReferencia.Text = dsList.Tables(0).Rows(0).Item("Referencia")
                            Me.txtAutorizacion.Text = dsList.Tables(0).Rows(0).Item("Autorizacion")
                            Me.txtCiudad.Text = dsList.Tables(0).Rows(0).Item("Ciudad")
                            Me.txtTarjetaHabiente.Text = dsList.Tables(0).Rows(0).Item("TarjetaHabiente")
                            Me.txtTelefonoHabiente.Text = dsList.Tables(0).Rows(0).Item("Telefono")
                            Me.txtCiudadHabiente.Text = dsList.Tables(0).Rows(0).Item("CiudadTelefono")
                            Me.txtTarifa.Text = dsList.Tables(0).Rows(0).Item("Tarifa")
                            Me.txtIVA.Text = dsList.Tables(0).Rows(0).Item("Iva")
                            Me.txtOtros.Text = dsList.Tables(0).Rows(0).Item("Otros")
                            Me.txtDevolucion.Text = dsList.Tables(0).Rows(0).Item("BaseDevolucion")
                            Me.cboMoneda.Text = dsList.Tables(0).Rows(0).Item("Moneda")
                            Me.txtTotal.Text = dsList.Tables(0).Rows(0).Item("Valor")
                            Me.txtPlazo.Text = dsList.Tables(0).Rows(0).Item("Plazo")
                            Me.txtProveedor.Text = dsList.Tables(0).Rows(0).Item("Sigla")
                            Me.chkFormato.Checked = dsList.Tables(0).Rows(0).Item("Tipo")
                            Me.lblProveedor.Text = dsList.Tables(0).Rows(0).Item("Proveedor")

                            Me.grdTKT.DataSource = dsList.Tables(1)
                            Me.grdTKT.TableStyles(0).MappingName = dsList.Tables(1).TableName
                            Me.grdTKT.TableStyles(0).GridColumnStyles(0).MappingName = "Aerolinea"
                            Me.grdTKT.TableStyles(0).GridColumnStyles(1).MappingName = "TKT"
                            Me.grdTKT.TableStyles(0).GridColumnStyles(2).MappingName = "Domestico"

                        End If

                    Else
                        MessageBox.Show("Error al traer el voucher",
                            "Vouchers TC", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End If

                Else

                    Me.Clear()

                End If  ' existen registros en la grilla

            Else    ' lista

                ''frmPrim.tlbPrincipal.Buttons.Item(0).Enabled = True    'primero
                ''frmPrim.tlbPrincipal.Buttons.Item(1).Enabled = True    'anterior
                ''frmPrim.tlbPrincipal.Buttons.Item(2).Enabled = True    'siguiente
                ''frmPrim.tlbPrincipal.Buttons.Item(3).Enabled = True    'ultimo
                Me.NoEdition()

            End If

        End Sub

        Public Sub NewV()

            If Len(Me.txtFactura.Text) = 0 Then

                MessageBox.Show("Debe digitar el número de factura",
                    "Vouchers TC", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Me.txtFactura.Focus()
                Exit Sub

            End If

            typeMov = "1"    ' nuevo

            Try
                dsList.Tables(1).Rows.Clear()

            Catch ex As Exception

            End Try

            Me.Clear()
            Me.Edition()

        End Sub

        Private Sub cmdImportar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdImportar.Click

            Dim intFaRe As Integer

            If Me.optFactura.Checked Then
                intFaRe = 1
            Else
                intFaRe = 2
            End If

            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.SPName = "sp_VoucherTCImport"
            objParameters = New Collection
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

            AddParameter("@strDocumento", DbType.String, Me.txtFactura.Text, ParameterDirection.Input)
            AddParameter("@intFaRe", DbType.Int32, intFaRe, ParameterDirection.Input)

            If objDatabase.ExecuteSP(objParameters) Then

            Else
                MessageBox.Show("Error al imnportar el documento",
                    "Vouchers TC", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If

            ' refrescar PUEDE QUE ESTO SOBRE
            Dim objDatabase2 As New DataBaseCompV2.clsDbOperation
            objDatabase2.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase2.SPName = "sp_ListVoucherTC"
            objParameters = New Collection
            objDatabase2.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

            AddParameter("@intBusca", DbType.Int32, 4, ParameterDirection.Input)
            AddParameter("@strDocumento", DbType.String, Me.txtFactura.Text, ParameterDirection.Input)

            If objDatabase2.ExecuteSP(objParameters) Then

                dsList = objDatabase2.Dataset

                Me.grdList.DataSource = dsList.Tables(0)
                Me.grdList.TableStyles(0).MappingName = dsList.Tables(0).TableName
                Me.grdList.TableStyles(0).GridColumnStyles(0).MappingName = "Factura"
                Me.grdList.TableStyles(0).GridColumnStyles(1).MappingName = "VoucherNo"
                Me.grdList.TableStyles(0).GridColumnStyles(2).MappingName = "Tarjeta"
                Me.grdList.TableStyles(0).GridColumnStyles(3).MappingName = "TarjetaNumero"
                Me.grdList.TableStyles(0).GridColumnStyles(4).MappingName = "Fecha"
                Me.grdList.TableStyles(0).GridColumnStyles(5).MappingName = "Valor"
                Me.grdList.TableStyles(0).GridColumnStyles(6).MappingName = "Id"

                mintRowCount = dsList.Tables(0).Rows.Count - 1

            End If

        End Sub

        Private Sub cmdImprimir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdImprimir.Click


            If Me.grdList.VisibleRowCount > 0 Then

                Dim objDatabase As New DataBaseCompV2.clsDbOperation
                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objDatabase.SPName = "sp_LoadVoucherTCI"
                objParameters = New Collection
                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

                AddParameter("@intId", DbType.Int32,
                    Me.grdList.Item(Me.grdList.CurrentCell.RowNumber, 6),
                    ParameterDirection.Input)


                If objDatabase.ExecuteSP(objParameters) Then

                    dsList = objDatabase.Dataset

                    Dim rptReport As New Integra_Report.Integra_report.ReportDocument
                    Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table

                    Dim strReporte As String
                    ' invertido por error de interpretacion
                    If dsList.Tables(0).Rows(0).Item("Tipo") = True Then
                        strReporte = "\Reports\Billing\rptVouTCNac.rpt"
                    Else
                        strReporte = "\Reports\Billing\rptVouTCBSP.rpt"
                    End If

                    rptReport.Load(
                               Application.StartupPath & strReporte)

                    tbCurrent = rptReport.Database.Tables(0)
                    tbCurrent.SetDataSource(dsList.Tables(0))


                    Dim objfrmReportView As frmReportView
                    objfrmReportView = New frmReportView
                    objfrmReportView.MdiParent = frmPrim
                    objfrmReportView.Source = rptReport
                    objfrmReportView.Show()
                    objfrmReportView = Nothing



                Else
                    MessageBox.Show("Error al traer el voucher",
                        "Vouchers TC", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If

            End If  ' existen registros en la grilla



        End Sub

        Public Sub Save()

            If typeMov = "1" Then   ' nuevo

                Dim objDatabase As New DataBaseCompV2.clsDbOperation
                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objDatabase.SPName = "sp_VoucherTCSave"
                objParameters = New Collection
                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

                AddParameter("@intId", DbType.Int32, 0, ParameterDirection.InputOutput)
                AddParameter("@VoucherNo", DbType.String, Me.txtVoucher.Text, ParameterDirection.Input)
                AddParameter("@Factura", DbType.String, Me.lblFactura.Text, ParameterDirection.Input)
                AddParameter("@Tarjeta", DbType.String, Me.cboTarjeta.Text, ParameterDirection.Input)
                AddParameter("@TarjetaNumero", DbType.String, Me.txtTarjetaNo.Text, ParameterDirection.Input)
                AddParameter("@Referencia", DbType.String, Me.txtReferencia.Text, ParameterDirection.Input)
                AddParameter("@Autorizacion", DbType.String, Me.txtAutorizacion.Text, ParameterDirection.Input)
                AddParameter("@Ciudad", DbType.String, Me.txtCiudad.Text, ParameterDirection.Input)
                AddParameter("@TarjetaHabiente", DbType.String, Me.txtTarjetaHabiente.Text, ParameterDirection.Input)
                AddParameter("@Telefono", DbType.String, Me.txtTelefonoHabiente.Text, ParameterDirection.Input)
                AddParameter("@CiudadTelefono", DbType.String, Me.txtCiudadHabiente.Text, ParameterDirection.Input)

                AddParameter("@Tarifa", DbType.Decimal, Me.txtTarifa.Text, ParameterDirection.Input)
                objParameters(15).Precision = 18
                objParameters(15).Scale = 2

                AddParameter("@Iva", DbType.Decimal, Me.txtIVA.Text, ParameterDirection.Input)
                objParameters(16).Precision = 18
                objParameters(16).Scale = 2

                AddParameter("@Otros", DbType.Decimal, Me.txtOtros.Text, ParameterDirection.Input)
                objParameters(17).Precision = 18
                objParameters(17).Scale = 2

                AddParameter("@BaseDevolucion", DbType.Decimal, Me.txtDevolucion.Text, ParameterDirection.Input)
                objParameters(18).Precision = 18
                objParameters(18).Scale = 2

                AddParameter("@Valor", DbType.Decimal, Me.txtTotal.Text, ParameterDirection.Input)
                objParameters(19).Precision = 18
                objParameters(19).Scale = 2

                AddParameter("@Moneda", DbType.String, Me.cboMoneda.Text, ParameterDirection.Input)
                AddParameter("@Proveedor", DbType.String, Me.lblProveedor.Text, ParameterDirection.Input)
                AddParameter("@InvoiceId", DbType.Int32, 0, ParameterDirection.Input)
                AddParameter("@Sigla", DbType.String, Me.txtProveedor.Text, ParameterDirection.Input)
                AddParameter("@Tipo", DbType.Boolean, Me.chkFormato.Checked, ParameterDirection.Input)
                AddParameter("@PaymentCardsId", DbType.Int32, 0, ParameterDirection.Input)
                AddParameter("@PaymentCardClassesId", DbType.Int32, Me.cboTarjeta.SelectedValue, ParameterDirection.Input)
                AddParameter("@Plazo", DbType.Int32, Me.txtPlazo.Text, ParameterDirection.Input)

                If objDatabase.ExecuteSP(objParameters) Then

                    Dim elId As Integer

                    elId = objParameters(1).Value()

                    Dim row As DataRow

                    For Each row In dsList.Tables(1).Rows

                        If Not row.RowState = DataRowState.Deleted Then

                            Dim objDatabase1 As New DataBaseCompV2.clsDbOperation
                            objDatabase1.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                            objDatabase1.SPName = "sp_VouTKTSave"
                            objParameters = New Collection
                            objDatabase1.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

                            AddParameter("@VouId", DbType.Int32, elId, ParameterDirection.Input)
                            AddParameter("@Aerolinea", DbType.String, row.Item("Aerolinea"), ParameterDirection.Input)
                            AddParameter("@TKT", DbType.String, row.Item("TKT"), ParameterDirection.Input)
                            AddParameter("@Domestico", DbType.Boolean, row.Item("Domestico"), ParameterDirection.Input)

                            If objDatabase1.ExecuteSP(objParameters) Then

                            Else
                                MessageBox.Show("Error al guardar el voucher",
                                "Vouchers TC", MessageBoxButtons.OK, MessageBoxIcon.Error)
                            End If

                        End If

                    Next

                Else

                    MessageBox.Show("Error al guardar el voucher",
                        "Vouchers TC", MessageBoxButtons.OK, MessageBoxIcon.Error)

                End If

            Else    ' modificacion

                Dim objDatabase As New DataBaseCompV2.clsDbOperation
                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objDatabase.SPName = "sp_VoucherTCUpdate"
                objParameters = New Collection
                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

                AddParameter("@intId", DbType.Int32,
                    Me.grdList.Item(Me.grdList.CurrentCell.RowNumber, 6), ParameterDirection.Input)

                AddParameter("@VoucherNo", DbType.String, Me.txtVoucher.Text, ParameterDirection.Input)
                AddParameter("@Factura", DbType.String, Me.lblFactura.Text, ParameterDirection.Input)
                AddParameter("@Tarjeta", DbType.String, Me.cboTarjeta.Text, ParameterDirection.Input)
                AddParameter("@TarjetaNumero", DbType.String, Me.txtTarjetaNo.Text, ParameterDirection.Input)
                AddParameter("@Referencia", DbType.String, Me.txtReferencia.Text, ParameterDirection.Input)
                AddParameter("@Autorizacion", DbType.String, Me.txtAutorizacion.Text, ParameterDirection.Input)
                AddParameter("@Ciudad", DbType.String, Me.txtCiudad.Text, ParameterDirection.Input)
                AddParameter("@TarjetaHabiente", DbType.String, Me.txtTarjetaHabiente.Text, ParameterDirection.Input)
                AddParameter("@Telefono", DbType.String, Me.txtTelefonoHabiente.Text, ParameterDirection.Input)
                AddParameter("@CiudadTelefono", DbType.String, Me.txtCiudadHabiente.Text, ParameterDirection.Input)

                AddParameter("@Tarifa", DbType.Decimal, Me.txtTarifa.Text, ParameterDirection.Input)
                objParameters(15).Precision = 18
                objParameters(15).Scale = 2

                AddParameter("@Iva", DbType.Decimal, Me.txtIVA.Text, ParameterDirection.Input)
                objParameters(16).Precision = 18
                objParameters(16).Scale = 2

                AddParameter("@Otros", DbType.Decimal, Me.txtOtros.Text, ParameterDirection.Input)
                objParameters(17).Precision = 18
                objParameters(17).Scale = 2

                AddParameter("@BaseDevolucion", DbType.Decimal, Me.txtDevolucion.Text, ParameterDirection.Input)
                objParameters(18).Precision = 18
                objParameters(18).Scale = 2

                AddParameter("@Valor", DbType.Decimal, Me.txtTotal.Text, ParameterDirection.Input)
                objParameters(19).Precision = 18
                objParameters(19).Scale = 2

                AddParameter("@Moneda", DbType.String, Me.cboMoneda.Text, ParameterDirection.Input)
                AddParameter("@Proveedor", DbType.String, Me.lblProveedor.Text, ParameterDirection.Input)
                AddParameter("@InvoiceId", DbType.Int32, 0, ParameterDirection.Input)
                AddParameter("@Sigla", DbType.String, Me.txtProveedor.Text, ParameterDirection.Input)
                AddParameter("@Tipo", DbType.Boolean, Me.chkFormato.Checked, ParameterDirection.Input)
                AddParameter("@PaymentCardsId", DbType.Int32, 0, ParameterDirection.Input)
                AddParameter("@PaymentCardClassesId", DbType.Int32, Me.cboTarjeta.SelectedValue, ParameterDirection.Input)
                AddParameter("@Plazo", DbType.Int32, Me.txtPlazo.Text, ParameterDirection.Input)

                If objDatabase.ExecuteSP(objParameters) Then

                    Dim elId As Integer

                    elId = objParameters(1).Value()

                    Dim row As DataRow

                    For Each row In dsList.Tables(1).Rows

                        If Not row.RowState = DataRowState.Deleted Then

                            Dim objDatabase1 As New DataBaseCompV2.clsDbOperation
                            objDatabase1.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                            objDatabase1.SPName = "sp_VouTKTSave"
                            objParameters = New Collection
                            objDatabase1.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

                            AddParameter("@VouId", DbType.Int32, elId, ParameterDirection.Input)
                            AddParameter("@Aerolinea", DbType.String, row.Item("Aerolinea"), ParameterDirection.Input)
                            AddParameter("@TKT", DbType.String, row.Item("TKT"), ParameterDirection.Input)
                            AddParameter("@Domestico", DbType.Boolean, row.Item("Domestico"), ParameterDirection.Input)

                            If objDatabase1.ExecuteSP(objParameters) Then

                            Else
                                MessageBox.Show("Error al guardar el voucher",
                                "Vouchers TC", MessageBoxButtons.OK, MessageBoxIcon.Error)

                            End If

                        End If

                    Next

                Else
                    MessageBox.Show("Error al guardar el voucher",
                        "Vouchers TC", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            End If

            ' refrescar
            Dim objDatabase2 As New DataBaseCompV2.clsDbOperation
            objDatabase2.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase2.SPName = "sp_ListVoucherTC"
            objParameters = New Collection
            objDatabase2.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

            AddParameter("@intBusca", DbType.Int32, 4, ParameterDirection.Input)
            AddParameter("@strDocumento", DbType.String, Me.lblFactura.Text, ParameterDirection.Input)

            If objDatabase2.ExecuteSP(objParameters) Then

                dsList = objDatabase2.Dataset

                Me.grdList.DataSource = dsList.Tables(0)
                Me.grdList.TableStyles(0).MappingName = dsList.Tables(0).TableName
                Me.grdList.TableStyles(0).GridColumnStyles(0).MappingName = "Factura"
                Me.grdList.TableStyles(0).GridColumnStyles(1).MappingName = "VoucherNo"
                Me.grdList.TableStyles(0).GridColumnStyles(2).MappingName = "Tarjeta"
                Me.grdList.TableStyles(0).GridColumnStyles(3).MappingName = "TarjetaNumero"
                Me.grdList.TableStyles(0).GridColumnStyles(4).MappingName = "Fecha"
                Me.grdList.TableStyles(0).GridColumnStyles(5).MappingName = "Valor"
                Me.grdList.TableStyles(0).GridColumnStyles(6).MappingName = "Id"

                mintRowCount = dsList.Tables(0).Rows.Count - 1

            End If

            Me.NoEdition()

        End Sub

        Public Sub DeleteDocument()

            Try

                If MessageBox.Show("Desea borrar el voucher " &
                    Me.grdList.Item(Me.grdList.CurrentCell.RowNumber, 0),
                    "Vouchers TC", MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning) = DialogResult.No Then

                    Exit Sub

                End If

            Catch ex As Exception
                Exit Sub
            End Try

            If Me.grdList.VisibleRowCount > 0 Then


                Dim workRow() As DataRow

                workRow = dsList.Tables(0).Select("Id='" &
                   Me.grdList.Item(Me.grdList.CurrentCell.RowNumber, 6) &
                   "'")

                'Dim mintDelID As New Integer
                'mintDelID = Me.grdList.CurrentCell.RowNumber

                Dim objDatabase1 As New DataBaseCompV2.clsDbOperation
                objDatabase1.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objDatabase1.SPName = "sp_VoucherTCDelete"
                objParameters = New Collection
                objDatabase1.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

                AddParameter("@intId", DbType.Int32,
                    Me.grdList.Item(Me.grdList.CurrentCell.RowNumber, 6), ParameterDirection.Input)


                If objDatabase1.ExecuteSP(objParameters) Then

                    workRow(0).Delete()
                    'dsList.Tables(0).Rows.RemoveAt(mintDelID)
                    mintRowCount = mintRowCount - 1

                    grdList.Refresh()

                End If

            End If

        End Sub

        Private Sub cmdAdicionar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAdicionar.Click

            Dim drNewRow As DataRow = dsList.Tables(1).NewRow

            drNewRow("Aerolinea") = Me.txtAereo.Text
            drNewRow("TKT") = Me.txtSerie.Text & Me.txtNumero.Text
            drNewRow("Domestico") = Me.chkDomestico.Checked
            dsList.Tables(1).Rows.Add(drNewRow)

            drNewRow = Nothing

        End Sub

        Private Sub cmdEliminar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdEliminar.Click

            Try
                If Me.grdTKT.VisibleRowCount > 1 Then

                    dsList.Tables(1).Rows.RemoveAt(Me.grdTKT.CurrentCell.RowNumber)

                End If

            Catch ex As Exception
            End Try

        End Sub

        Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)

            Dim oParam = New SqlClient.SqlParameter
            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)

        End Function

        Private Sub txtTarifa_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtTarifa.TextChanged

            If Me.txtTarifa.Text.Length > 0 Then
                Try
                    Format(CDec(txtTarifa.Text), "#,###,###,###.00")
                Catch ex As Exception
                    Me.txtTarifa.Text = 0
                    Me.txtTarifa.Focus()
                End Try
            End If

        End Sub

        Private Sub txtTarifa_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtTarifa.GotFocus

            Me.txtTarifa.SelectAll()

        End Sub

        Private Sub txtTarifa_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtTarifa.LostFocus

            txtTarifa.Text = Format(CDec(txtTarifa.Text), "#,###,###,###.00")
            CalcTotal()

        End Sub

        Private Sub txtIVA_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtIVA.TextChanged

            If Me.txtIVA.Text.Length > 0 Then
                Try
                    Format(CDec(txtIVA.Text), "#,###,###,###.00")
                Catch ex As Exception
                    Me.txtIVA.Text = 0
                    Me.txtIVA.Focus()
                End Try
            End If

        End Sub

        Private Sub txtIVA_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtIVA.LostFocus

            txtIVA.Text = Format(CDec(txtIVA.Text), "#,###,###,###.00")
            CalcTotal()

        End Sub

        Private Sub txtIVA_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtIVA.GotFocus

            Me.txtIVA.SelectAll()

        End Sub

        Private Sub txtOtros_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtOtros.LostFocus

            txtOtros.Text = Format(CDec(txtOtros.Text), "#,###,###,###.00")
            CalcTotal()

        End Sub

        Private Sub CalcTotal()

            Try

                Me.txtTotal.Text = CDec(Me.txtTarifa.Text) + CDec(Me.txtIVA.Text) + CDec(Me.txtOtros.Text)
                'Format(CDec(txtTotal.Text), "#,###,###,###.00")

                Me.txtTotal.Text = Format(CDec(txtTotal.Text), "#,###,###,###.00")

            Catch ex As Exception

                Me.txtTotal.Text = 0

            End Try

        End Sub

        Private Sub txtProveedor_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtProveedor.LostFocus

            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.SPName = "sp_GetSigla"
            objParameters = New Collection
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

            AddParameter("@strAcronym", DbType.String, Me.txtProveedor.Text, ParameterDirection.Input)
            AddParameter("@intSupplierID", DbType.Int32, 0, ParameterDirection.InputOutput)
            AddParameter("@strNombre", DbType.String,
                "                                                    ", ParameterDirection.InputOutput)

            If objDatabase.ExecuteSP(objParameters) Then

                Me.lblProveedor.Text = objParameters(3).value

            Else
                MessageBox.Show("Error al traer el proveedor",
                    "Vouchers TC", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If

            Me.txtTarjetaHabiente.Focus()

        End Sub

        Private Sub txtOtros_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtOtros.GotFocus
            Me.txtOtros.SelectAll()
        End Sub

        Private Sub txtDevolucion_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtDevolucion.TextChanged

            If Me.txtDevolucion.Text.Length > 0 Then
                Try
                    Format(CDec(txtDevolucion.Text), "#,###,###,###.00")
                Catch ex As Exception
                    Me.txtDevolucion.Text = 0
                    Me.txtDevolucion.Focus()
                End Try
            End If

        End Sub

        Private Sub txtDevolucion_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtDevolucion.LostFocus

            txtDevolucion.Text = Format(CDec(txtDevolucion.Text), "#,###,###,###.00")
            Me.txtAereo.Focus()

        End Sub

        Private Sub txtDevolucion_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtDevolucion.GotFocus

            Me.txtDevolucion.SelectAll()

        End Sub

        Private Sub txtPlazo_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtPlazo.TextChanged

            If Me.txtDevolucion.Text.Length > 0 Then
                Try
                    Format(CDec(txtDevolucion.Text), "##")
                Catch ex As Exception
                    Me.txtPlazo.Text = 0
                    Me.txtPlazo.Focus()
                End Try
            End If
        End Sub

        Private Sub txtPlazo_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtPlazo.GotFocus
            Me.txtPlazo.SelectAll()
        End Sub

        Private Sub txtAereo_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtAereo.LostFocus
            Me.txtSerie.Focus()
        End Sub

        Private Sub txtSerie_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSerie.LostFocus
            Me.txtNumero.Focus()
        End Sub

        Private Sub txtVoucher_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtVoucher.LostFocus
            Me.cboTarjeta.Focus()
        End Sub

        Private Sub txtCiudadHabiente_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtCiudadHabiente.LostFocus
            Me.txtTarifa.Focus()
        End Sub

        Private Sub txtOtros_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtOtros.TextChanged
            If Me.txtOtros.Text.Length > 0 Then
                Try
                    Format(CDec(txtOtros.Text), "#,###,###,###.00")
                Catch ex As Exception
                    Me.txtOtros.Text = 0
                    Me.txtOtros.Focus()
                End Try
            End If
        End Sub


    End Class
End Namespace

