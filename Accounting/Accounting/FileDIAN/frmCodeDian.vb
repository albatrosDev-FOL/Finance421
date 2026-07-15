Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms

Namespace Accounting
    Public Class frmCodeDian
        Inherits IntegraMenuUserC.ucIntegraBase
        Public Event Desechar(ByVal TagID As Integer)

        Private frmPrim As frmMain
        Private objDian As FileDian.clsDian
        Private dsCodDian As DataSet
        Private dsCodDianAccount As DataSet
        Private mintRowCount As Integer
        Private objParameters As Collection
        Private typeMov As String
        Private objAccount As Accounts.clsAccounts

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
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents cboCompany As System.Windows.Forms.ComboBox
        Friend WithEvents Label3 As System.Windows.Forms.Label
        Friend WithEvents Label4 As System.Windows.Forms.Label
        Friend WithEvents Label5 As System.Windows.Forms.Label
        Friend WithEvents grbRangeAccounts As System.Windows.Forms.GroupBox
        Friend WithEvents lblAccountName2 As System.Windows.Forms.Label
        Friend WithEvents lblAccountName1 As System.Windows.Forms.Label
        Friend WithEvents cmdFindAccount2 As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtAuxiliar2 As System.Windows.Forms.TextBox
        Friend WithEvents txtSub2 As System.Windows.Forms.TextBox
        Friend WithEvents txtGreater2 As System.Windows.Forms.TextBox
        Friend WithEvents txtGoup2 As System.Windows.Forms.TextBox
        Friend WithEvents txtClass2 As System.Windows.Forms.TextBox
        Friend WithEvents cmdFindAccount1 As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtAuxiliar1 As System.Windows.Forms.TextBox
        Friend WithEvents txtSub1 As System.Windows.Forms.TextBox
        Friend WithEvents txtGreater1 As System.Windows.Forms.TextBox
        Friend WithEvents txtGoup1 As System.Windows.Forms.TextBox
        Friend WithEvents txtClass1 As System.Windows.Forms.TextBox
        Friend WithEvents Label7 As System.Windows.Forms.Label
        Friend WithEvents Label8 As System.Windows.Forms.Label
        Friend WithEvents cmdAdicionar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
        Friend WithEvents grbRango As System.Windows.Forms.GroupBox
        Friend WithEvents cmdEliminar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents grdRango As System.Windows.Forms.DataGrid
        Friend WithEvents DataGridTableStyle2 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn4 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn5 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn6 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents gboValor1 As System.Windows.Forms.GroupBox
        Friend WithEvents optBase1 As System.Windows.Forms.RadioButton
        Friend WithEvents optCredito1 As System.Windows.Forms.RadioButton
        Friend WithEvents optDebito1 As System.Windows.Forms.RadioButton
        Friend WithEvents optSaldo1 As System.Windows.Forms.RadioButton
        Friend WithEvents txtFormato As System.Windows.Forms.TextBox
        Friend WithEvents txtConcepto As System.Windows.Forms.TextBox
        Friend WithEvents txtAno As System.Windows.Forms.TextBox
        Friend WithEvents txtAnexo As System.Windows.Forms.TextBox
        Friend WithEvents txtVersion As System.Windows.Forms.TextBox
        Friend WithEvents Label9 As System.Windows.Forms.Label
        Friend WithEvents txtNumEnvio As System.Windows.Forms.TextBox
        Friend WithEvents Label10 As System.Windows.Forms.Label
        Friend WithEvents Label11 As System.Windows.Forms.Label
        Friend WithEvents dtpEnvio As System.Windows.Forms.DateTimePicker
        Friend WithEvents dtpInicial As System.Windows.Forms.DateTimePicker
        Friend WithEvents Label12 As System.Windows.Forms.Label
        Friend WithEvents dtpFinal As System.Windows.Forms.DateTimePicker
        Friend WithEvents Label13 As System.Windows.Forms.Label
        Friend WithEvents Label14 As System.Windows.Forms.Label
        Friend WithEvents txtMaxRegistro As System.Windows.Forms.TextBox
        Friend WithEvents txtArchivo As System.Windows.Forms.TextBox
        Friend WithEvents Label15 As System.Windows.Forms.Label
        Friend WithEvents txtNitMenores As System.Windows.Forms.TextBox
        Friend WithEvents Label6 As System.Windows.Forms.Label
        Friend WithEvents Label16 As System.Windows.Forms.Label
        Friend WithEvents Label17 As System.Windows.Forms.Label
        Friend WithEvents Label18 As System.Windows.Forms.Label
        Friend WithEvents txtValMinimo As System.Windows.Forms.TextBox
        Friend WithEvents Label19 As System.Windows.Forms.Label
        Friend WithEvents Label20 As System.Windows.Forms.Label
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents txtNombreParagrafo As System.Windows.Forms.TextBox
        Friend WithEvents txtDocumento As System.Windows.Forms.TextBox
        Friend WithEvents txtRSocial As System.Windows.Forms.TextBox
        Friend WithEvents SaveFileDialog1 As System.Windows.Forms.SaveFileDialog
        Friend WithEvents cmdGenera As IntegraMenuUserC.uscIntegraBoton
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.components = New System.ComponentModel.Container()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmCodeDian))
            Me.tabListDetail = New System.Windows.Forms.TabControl()
            Me.TabList = New System.Windows.Forms.TabPage()
            Me.Label3 = New IntegraMenuUserC.uscLabel()
            Me.cboCompany = New System.Windows.Forms.ComboBox()
            Me.grdList = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.TabDetalle = New System.Windows.Forms.TabPage()
            Me.cmdGenera = New IntegraMenuUserC.uscIntegraBoton(true)
            Me.txtArchivo = New System.Windows.Forms.TextBox()
            Me.Label15 = New IntegraMenuUserC.uscLabel()
            Me.txtMaxRegistro = New System.Windows.Forms.TextBox()
            Me.Label14 = New IntegraMenuUserC.uscLabel()
            Me.dtpFinal = New System.Windows.Forms.DateTimePicker()
            Me.Label13 = New IntegraMenuUserC.uscLabel()
            Me.dtpInicial = New System.Windows.Forms.DateTimePicker()
            Me.Label12 = New IntegraMenuUserC.uscLabel()
            Me.dtpEnvio = New System.Windows.Forms.DateTimePicker()
            Me.Label11 = New IntegraMenuUserC.uscLabel()
            Me.txtNumEnvio = New System.Windows.Forms.TextBox()
            Me.Label10 = New IntegraMenuUserC.uscLabel()
            Me.txtVersion = New System.Windows.Forms.TextBox()
            Me.Label9 = New IntegraMenuUserC.uscLabel()
            Me.grbRango = New System.Windows.Forms.GroupBox()
            Me.cmdEliminar = New IntegraMenuUserC.uscIntegraBoton(true)
            Me.grdRango = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle2 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn5 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn6 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.grbRangeAccounts = New System.Windows.Forms.GroupBox()
            Me.txtDocumento = New System.Windows.Forms.TextBox()
            Me.Label20 = New IntegraMenuUserC.uscLabel()
            Me.txtRSocial = New System.Windows.Forms.TextBox()
            Me.Label19 = New IntegraMenuUserC.uscLabel()
            Me.txtValMinimo = New System.Windows.Forms.TextBox()
            Me.Label18 = New IntegraMenuUserC.uscLabel()
            Me.Label17 = New IntegraMenuUserC.uscLabel()
            Me.txtNombreParagrafo = New System.Windows.Forms.TextBox()
            Me.Label16 = New IntegraMenuUserC.uscLabel()
            Me.txtNitMenores = New System.Windows.Forms.TextBox()
            Me.Label6 = New IntegraMenuUserC.uscLabel()
            Me.gboValor1 = New System.Windows.Forms.GroupBox()
            Me.optBase1 = New System.Windows.Forms.RadioButton()
            Me.optCredito1 = New System.Windows.Forms.RadioButton()
            Me.optDebito1 = New System.Windows.Forms.RadioButton()
            Me.optSaldo1 = New System.Windows.Forms.RadioButton()
            Me.cmdAdicionar = New IntegraMenuUserC.uscIntegraBoton(true)
            Me.lblAccountName2 = New IntegraMenuUserC.uscLabel()
            Me.lblAccountName1 = New IntegraMenuUserC.uscLabel()
            Me.cmdFindAccount2 = New IntegraMenuUserC.uscIntegraBoton(true)
            Me.txtAuxiliar2 = New System.Windows.Forms.TextBox()
            Me.txtSub2 = New System.Windows.Forms.TextBox()
            Me.txtGreater2 = New System.Windows.Forms.TextBox()
            Me.txtGoup2 = New System.Windows.Forms.TextBox()
            Me.txtClass2 = New System.Windows.Forms.TextBox()
            Me.cmdFindAccount1 = New IntegraMenuUserC.uscIntegraBoton(true)
            Me.txtAuxiliar1 = New System.Windows.Forms.TextBox()
            Me.txtSub1 = New System.Windows.Forms.TextBox()
            Me.txtGreater1 = New System.Windows.Forms.TextBox()
            Me.txtGoup1 = New System.Windows.Forms.TextBox()
            Me.txtClass1 = New System.Windows.Forms.TextBox()
            Me.Label7 = New IntegraMenuUserC.uscLabel()
            Me.Label8 = New IntegraMenuUserC.uscLabel()
            Me.txtFormato = New System.Windows.Forms.TextBox()
            Me.txtConcepto = New System.Windows.Forms.TextBox()
            Me.Label5 = New IntegraMenuUserC.uscLabel()
            Me.Label4 = New IntegraMenuUserC.uscLabel()
            Me.txtAno = New System.Windows.Forms.TextBox()
            Me.txtAnexo = New System.Windows.Forms.TextBox()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
            Me.SaveFileDialog1 = New System.Windows.Forms.SaveFileDialog()
            Me.tabListDetail.SuspendLayout()
            Me.TabList.SuspendLayout()
            CType(Me.grdList, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.TabDetalle.SuspendLayout()
            Me.grbRango.SuspendLayout()
            CType(Me.grdRango, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.grbRangeAccounts.SuspendLayout()
            Me.gboValor1.SuspendLayout()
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
            'tabListDetail
            '
            Me.tabListDetail.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.tabListDetail.Controls.Add(Me.TabList)
            Me.tabListDetail.Controls.Add(Me.TabDetalle)
            Me.tabListDetail.Location = New System.Drawing.Point(0, 59)
            Me.tabListDetail.Name = "tabListDetail"
            Me.tabListDetail.SelectedIndex = 0
            Me.tabListDetail.Size = New System.Drawing.Size(895, 452)
            Me.tabListDetail.TabIndex = 0
            '
            'TabList
            '
            Me.TabList.Controls.Add(Me.Label3)
            Me.TabList.Controls.Add(Me.cboCompany)
            Me.TabList.Controls.Add(Me.grdList)
            Me.TabList.Location = New System.Drawing.Point(4, 22)
            Me.TabList.Name = "TabList"
            Me.TabList.Size = New System.Drawing.Size(887, 426)
            Me.TabList.TabIndex = 0
            Me.TabList.Text = "Lista"
            '
            'Label3
            '
            Me.Label3.Location = New System.Drawing.Point(5, 15)
            Me.Label3.Name = "Label3"
            Me.Label3.Size = New System.Drawing.Size(102, 16)
            Me.Label3.TabIndex = 2
            Me.Label3.Text = "Compañía Contable"
            '
            'cboCompany
            '
            Me.cboCompany.Location = New System.Drawing.Point(113, 12)
            Me.cboCompany.Name = "cboCompany"
            Me.cboCompany.Size = New System.Drawing.Size(378, 21)
            Me.cboCompany.TabIndex = 0
            '
            'grdList
            '
            Me.grdList.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.grdList.DataMember = ""
            Me.grdList.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdList.Location = New System.Drawing.Point(3, 40)
            Me.grdList.Name = "grdList"
            Me.grdList.ReadOnly = True
            Me.grdList.Size = New System.Drawing.Size(881, 383)
            Me.grdList.TabIndex = 1
            Me.grdList.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
            '
            'DataGridTableStyle1
            '
            Me.DataGridTableStyle1.DataGrid = Me.grdList
            Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2})
            Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn1
            '
            Me.DataGridTextBoxColumn1.Format = ""
            Me.DataGridTextBoxColumn1.FormatInfo = Nothing
            Me.DataGridTextBoxColumn1.HeaderText = "Nombre"
            Me.DataGridTextBoxColumn1.Width = 500
            '
            'DataGridTextBoxColumn2
            '
            Me.DataGridTextBoxColumn2.Format = ""
            Me.DataGridTextBoxColumn2.FormatInfo = Nothing
            Me.DataGridTextBoxColumn2.HeaderText = "Id"
            Me.DataGridTextBoxColumn2.Width = 0
            '
            'TabDetalle
            '
            Me.TabDetalle.Controls.Add(Me.cmdGenera)
            Me.TabDetalle.Controls.Add(Me.txtArchivo)
            Me.TabDetalle.Controls.Add(Me.Label15)
            Me.TabDetalle.Controls.Add(Me.txtMaxRegistro)
            Me.TabDetalle.Controls.Add(Me.Label14)
            Me.TabDetalle.Controls.Add(Me.dtpFinal)
            Me.TabDetalle.Controls.Add(Me.Label13)
            Me.TabDetalle.Controls.Add(Me.dtpInicial)
            Me.TabDetalle.Controls.Add(Me.Label12)
            Me.TabDetalle.Controls.Add(Me.dtpEnvio)
            Me.TabDetalle.Controls.Add(Me.Label11)
            Me.TabDetalle.Controls.Add(Me.txtNumEnvio)
            Me.TabDetalle.Controls.Add(Me.Label10)
            Me.TabDetalle.Controls.Add(Me.txtVersion)
            Me.TabDetalle.Controls.Add(Me.Label9)
            Me.TabDetalle.Controls.Add(Me.grbRango)
            Me.TabDetalle.Controls.Add(Me.grbRangeAccounts)
            Me.TabDetalle.Controls.Add(Me.txtFormato)
            Me.TabDetalle.Controls.Add(Me.txtConcepto)
            Me.TabDetalle.Controls.Add(Me.Label5)
            Me.TabDetalle.Controls.Add(Me.Label4)
            Me.TabDetalle.Controls.Add(Me.txtAno)
            Me.TabDetalle.Controls.Add(Me.txtAnexo)
            Me.TabDetalle.Controls.Add(Me.Label2)
            Me.TabDetalle.Controls.Add(Me.Label1)
            Me.TabDetalle.Location = New System.Drawing.Point(4, 22)
            Me.TabDetalle.Name = "TabDetalle"
            Me.TabDetalle.Size = New System.Drawing.Size(887, 426)
            Me.TabDetalle.TabIndex = 1
            Me.TabDetalle.Text = "Detalle"
            '
            'cmdGenera
            '
            Me.cmdGenera.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdGenera.Location = New System.Drawing.Point(520, 86)
            Me.cmdGenera.Name = "cmdGenera"
            Me.cmdGenera.Size = New System.Drawing.Size(123, 24)
            Me.cmdGenera.TabIndex = 11
            Me.cmdGenera.Text = "Generar Archivo"
            '
            'txtArchivo
            '
            Me.txtArchivo.Enabled = False
            Me.txtArchivo.Location = New System.Drawing.Point(319, 88)
            Me.txtArchivo.MaxLength = 50
            Me.txtArchivo.Name = "txtArchivo"
            Me.txtArchivo.Size = New System.Drawing.Size(178, 20)
            Me.txtArchivo.TabIndex = 10
            '
            'Label15
            '
            Me.Label15.Location = New System.Drawing.Point(224, 91)
            Me.Label15.Name = "Label15"
            Me.Label15.Size = New System.Drawing.Size(96, 23)
            Me.Label15.TabIndex = 29
            Me.Label15.Text = "Archivo de salida"
            '
            'txtMaxRegistro
            '
            Me.txtMaxRegistro.Enabled = False
            Me.txtMaxRegistro.Location = New System.Drawing.Point(168, 88)
            Me.txtMaxRegistro.Name = "txtMaxRegistro"
            Me.txtMaxRegistro.Size = New System.Drawing.Size(48, 20)
            Me.txtMaxRegistro.TabIndex = 9
            Me.txtMaxRegistro.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'Label14
            '
            Me.Label14.Location = New System.Drawing.Point(16, 92)
            Me.Label14.Name = "Label14"
            Me.Label14.Size = New System.Drawing.Size(160, 16)
            Me.Label14.TabIndex = 26
            Me.Label14.Text = "Máximo de registros X archivo"
            '
            'dtpFinal
            '
            Me.dtpFinal.CustomFormat = "dd/MM/yyyy"
            Me.dtpFinal.Enabled = False
            Me.dtpFinal.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpFinal.Location = New System.Drawing.Point(480, 59)
            Me.dtpFinal.Name = "dtpFinal"
            Me.dtpFinal.Size = New System.Drawing.Size(163, 20)
            Me.dtpFinal.TabIndex = 8
            '
            'Label13
            '
            Me.Label13.Location = New System.Drawing.Point(408, 63)
            Me.Label13.Name = "Label13"
            Me.Label13.Size = New System.Drawing.Size(72, 16)
            Me.Label13.TabIndex = 24
            Me.Label13.Text = "Fecha final"
            '
            'dtpInicial
            '
            Me.dtpInicial.CustomFormat = "dd/MM/yyyy"
            Me.dtpInicial.Enabled = False
            Me.dtpInicial.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpInicial.Location = New System.Drawing.Point(296, 59)
            Me.dtpInicial.Name = "dtpInicial"
            Me.dtpInicial.Size = New System.Drawing.Size(88, 20)
            Me.dtpInicial.TabIndex = 7
            '
            'Label12
            '
            Me.Label12.Location = New System.Drawing.Point(208, 63)
            Me.Label12.Name = "Label12"
            Me.Label12.Size = New System.Drawing.Size(72, 16)
            Me.Label12.TabIndex = 22
            Me.Label12.Text = "Fecha inicial"
            '
            'dtpEnvio
            '
            Me.dtpEnvio.CustomFormat = "dd/MM/yyyy"
            Me.dtpEnvio.Enabled = False
            Me.dtpEnvio.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpEnvio.Location = New System.Drawing.Point(96, 59)
            Me.dtpEnvio.Name = "dtpEnvio"
            Me.dtpEnvio.Size = New System.Drawing.Size(88, 20)
            Me.dtpEnvio.TabIndex = 6
            '
            'Label11
            '
            Me.Label11.Location = New System.Drawing.Point(16, 63)
            Me.Label11.Name = "Label11"
            Me.Label11.Size = New System.Drawing.Size(72, 16)
            Me.Label11.TabIndex = 20
            Me.Label11.Text = "Fecha envío"
            '
            'txtNumEnvio
            '
            Me.txtNumEnvio.Enabled = False
            Me.txtNumEnvio.Location = New System.Drawing.Point(536, 33)
            Me.txtNumEnvio.Name = "txtNumEnvio"
            Me.txtNumEnvio.Size = New System.Drawing.Size(107, 20)
            Me.txtNumEnvio.TabIndex = 5
            Me.txtNumEnvio.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'Label10
            '
            Me.Label10.Location = New System.Drawing.Point(450, 36)
            Me.Label10.Name = "Label10"
            Me.Label10.Size = New System.Drawing.Size(80, 17)
            Me.Label10.TabIndex = 19
            Me.Label10.Text = "Número envío"
            '
            'txtVersion
            '
            Me.txtVersion.Enabled = False
            Me.txtVersion.Location = New System.Drawing.Point(352, 33)
            Me.txtVersion.Name = "txtVersion"
            Me.txtVersion.Size = New System.Drawing.Size(72, 20)
            Me.txtVersion.TabIndex = 4
            '
            'Label9
            '
            Me.Label9.Location = New System.Drawing.Point(304, 37)
            Me.Label9.Name = "Label9"
            Me.Label9.Size = New System.Drawing.Size(48, 23)
            Me.Label9.TabIndex = 17
            Me.Label9.Text = "Versión"
            '
            'grbRango
            '
            Me.grbRango.Controls.Add(Me.cmdEliminar)
            Me.grbRango.Controls.Add(Me.grdRango)
            Me.grbRango.Location = New System.Drawing.Point(3, 247)
            Me.grbRango.Name = "grbRango"
            Me.grbRango.Size = New System.Drawing.Size(648, 175)
            Me.grbRango.TabIndex = 15
            Me.grbRango.TabStop = False
            '
            'cmdEliminar
            '
            Me.cmdEliminar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center
            Me.cmdEliminar.Enabled = False
            Me.cmdEliminar.Image = CType(resources.GetObject("cmdEliminar.Image"), System.Drawing.Image)
            Me.cmdEliminar.Location = New System.Drawing.Point(608, 59)
            Me.cmdEliminar.Name = "cmdEliminar"
            Me.cmdEliminar.Size = New System.Drawing.Size(32, 32)
            Me.cmdEliminar.TabIndex = 24
            Me.ToolTip1.SetToolTip(Me.cmdEliminar, "Eliminar Rango de Cuentas")
            '
            'grdRango
            '
            Me.grdRango.DataMember = ""
            Me.grdRango.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdRango.Location = New System.Drawing.Point(6, 16)
            Me.grdRango.Name = "grdRango"
            Me.grdRango.ReadOnly = True
            Me.grdRango.Size = New System.Drawing.Size(596, 153)
            Me.grdRango.TabIndex = 31
            Me.grdRango.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle2})
            '
            'DataGridTableStyle2
            '
            Me.DataGridTableStyle2.DataGrid = Me.grdRango
            Me.DataGridTableStyle2.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn3, Me.DataGridTextBoxColumn4, Me.DataGridTextBoxColumn5, Me.DataGridTextBoxColumn6})
            Me.DataGridTableStyle2.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn3
            '
            Me.DataGridTextBoxColumn3.Format = ""
            Me.DataGridTextBoxColumn3.FormatInfo = Nothing
            Me.DataGridTextBoxColumn3.HeaderText = "Nombre"
            Me.DataGridTextBoxColumn3.Width = 200
            '
            'DataGridTextBoxColumn4
            '
            Me.DataGridTextBoxColumn4.Format = ""
            Me.DataGridTextBoxColumn4.FormatInfo = Nothing
            Me.DataGridTextBoxColumn4.HeaderText = "Desde la Cuenta"
            Me.DataGridTextBoxColumn4.Width = 200
            '
            'DataGridTextBoxColumn5
            '
            Me.DataGridTextBoxColumn5.Format = ""
            Me.DataGridTextBoxColumn5.FormatInfo = Nothing
            Me.DataGridTextBoxColumn5.HeaderText = "Hasta la Cuenta"
            Me.DataGridTextBoxColumn5.Width = 200
            '
            'DataGridTextBoxColumn6
            '
            Me.DataGridTextBoxColumn6.Format = ""
            Me.DataGridTextBoxColumn6.FormatInfo = Nothing
            Me.DataGridTextBoxColumn6.HeaderText = "Id"
            Me.DataGridTextBoxColumn6.Width = 0
            '
            'grbRangeAccounts
            '
            Me.grbRangeAccounts.Controls.Add(Me.txtDocumento)
            Me.grbRangeAccounts.Controls.Add(Me.Label20)
            Me.grbRangeAccounts.Controls.Add(Me.txtRSocial)
            Me.grbRangeAccounts.Controls.Add(Me.Label19)
            Me.grbRangeAccounts.Controls.Add(Me.txtValMinimo)
            Me.grbRangeAccounts.Controls.Add(Me.Label18)
            Me.grbRangeAccounts.Controls.Add(Me.Label17)
            Me.grbRangeAccounts.Controls.Add(Me.txtNombreParagrafo)
            Me.grbRangeAccounts.Controls.Add(Me.Label16)
            Me.grbRangeAccounts.Controls.Add(Me.txtNitMenores)
            Me.grbRangeAccounts.Controls.Add(Me.Label6)
            Me.grbRangeAccounts.Controls.Add(Me.gboValor1)
            Me.grbRangeAccounts.Controls.Add(Me.cmdAdicionar)
            Me.grbRangeAccounts.Controls.Add(Me.lblAccountName2)
            Me.grbRangeAccounts.Controls.Add(Me.lblAccountName1)
            Me.grbRangeAccounts.Controls.Add(Me.cmdFindAccount2)
            Me.grbRangeAccounts.Controls.Add(Me.txtAuxiliar2)
            Me.grbRangeAccounts.Controls.Add(Me.txtSub2)
            Me.grbRangeAccounts.Controls.Add(Me.txtGreater2)
            Me.grbRangeAccounts.Controls.Add(Me.txtGoup2)
            Me.grbRangeAccounts.Controls.Add(Me.txtClass2)
            Me.grbRangeAccounts.Controls.Add(Me.cmdFindAccount1)
            Me.grbRangeAccounts.Controls.Add(Me.txtAuxiliar1)
            Me.grbRangeAccounts.Controls.Add(Me.txtSub1)
            Me.grbRangeAccounts.Controls.Add(Me.txtGreater1)
            Me.grbRangeAccounts.Controls.Add(Me.txtGoup1)
            Me.grbRangeAccounts.Controls.Add(Me.txtClass1)
            Me.grbRangeAccounts.Controls.Add(Me.Label7)
            Me.grbRangeAccounts.Controls.Add(Me.Label8)
            Me.grbRangeAccounts.Location = New System.Drawing.Point(3, 111)
            Me.grbRangeAccounts.Name = "grbRangeAccounts"
            Me.grbRangeAccounts.Size = New System.Drawing.Size(648, 136)
            Me.grbRangeAccounts.TabIndex = 12
            Me.grbRangeAccounts.TabStop = False
            Me.grbRangeAccounts.Text = "Información"
            '
            'txtDocumento
            '
            Me.txtDocumento.Enabled = False
            Me.txtDocumento.Location = New System.Drawing.Point(549, 77)
            Me.txtDocumento.MaxLength = 50
            Me.txtDocumento.Name = "txtDocumento"
            Me.txtDocumento.Size = New System.Drawing.Size(80, 20)
            Me.txtDocumento.TabIndex = 20
            '
            'Label20
            '
            Me.Label20.Location = New System.Drawing.Point(482, 81)
            Me.Label20.Name = "Label20"
            Me.Label20.Size = New System.Drawing.Size(64, 16)
            Me.Label20.TabIndex = 42
            Me.Label20.Text = "Documento"
            '
            'txtRSocial
            '
            Me.txtRSocial.Enabled = False
            Me.txtRSocial.Location = New System.Drawing.Point(299, 106)
            Me.txtRSocial.Name = "txtRSocial"
            Me.txtRSocial.Size = New System.Drawing.Size(303, 20)
            Me.txtRSocial.TabIndex = 22
            '
            'Label19
            '
            Me.Label19.Location = New System.Drawing.Point(245, 109)
            Me.Label19.Name = "Label19"
            Me.Label19.Size = New System.Drawing.Size(48, 16)
            Me.Label19.TabIndex = 39
            Me.Label19.Text = "R.social"
            '
            'txtValMinimo
            '
            Me.txtValMinimo.Enabled = False
            Me.txtValMinimo.Location = New System.Drawing.Point(381, 78)
            Me.txtValMinimo.Name = "txtValMinimo"
            Me.txtValMinimo.Size = New System.Drawing.Size(80, 20)
            Me.txtValMinimo.TabIndex = 19
            Me.txtValMinimo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'Label18
            '
            Me.Label18.Location = New System.Drawing.Point(303, 81)
            Me.Label18.Name = "Label18"
            Me.Label18.Size = New System.Drawing.Size(72, 16)
            Me.Label18.TabIndex = 38
            Me.Label18.Text = "Valor mínimo"
            '
            'Label17
            '
            Me.Label17.Location = New System.Drawing.Point(13, 80)
            Me.Label17.Name = "Label17"
            Me.Label17.Size = New System.Drawing.Size(40, 23)
            Me.Label17.TabIndex = 36
            Me.Label17.Text = "Valor"
            '
            'txtNombreParagrafo
            '
            Me.txtNombreParagrafo.Enabled = False
            Me.txtNombreParagrafo.Location = New System.Drawing.Point(85, 17)
            Me.txtNombreParagrafo.Name = "txtNombreParagrafo"
            Me.txtNombreParagrafo.Size = New System.Drawing.Size(555, 20)
            Me.txtNombreParagrafo.TabIndex = 0
            '
            'Label16
            '
            Me.Label16.Location = New System.Drawing.Point(13, 20)
            Me.Label16.Name = "Label16"
            Me.Label16.Size = New System.Drawing.Size(48, 23)
            Me.Label16.TabIndex = 34
            Me.Label16.Text = "Nombre"
            '
            'txtNitMenores
            '
            Me.txtNitMenores.Enabled = False
            Me.txtNitMenores.Location = New System.Drawing.Point(137, 106)
            Me.txtNitMenores.Name = "txtNitMenores"
            Me.txtNitMenores.Size = New System.Drawing.Size(100, 20)
            Me.txtNitMenores.TabIndex = 21
            '
            'Label6
            '
            Me.Label6.Location = New System.Drawing.Point(13, 109)
            Me.Label6.Name = "Label6"
            Me.Label6.Size = New System.Drawing.Size(128, 16)
            Me.Label6.TabIndex = 33
            Me.Label6.Text = "NIT de los menor valor"
            '
            'gboValor1
            '
            Me.gboValor1.Controls.Add(Me.optBase1)
            Me.gboValor1.Controls.Add(Me.optCredito1)
            Me.gboValor1.Controls.Add(Me.optDebito1)
            Me.gboValor1.Controls.Add(Me.optSaldo1)
            Me.gboValor1.Enabled = False
            Me.gboValor1.Location = New System.Drawing.Point(53, 71)
            Me.gboValor1.Name = "gboValor1"
            Me.gboValor1.Size = New System.Drawing.Size(232, 28)
            Me.gboValor1.TabIndex = 31
            Me.gboValor1.TabStop = False
            '
            'optBase1
            '
            Me.optBase1.Font = New System.Drawing.Font("Microsoft Sans Serif", 6.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.optBase1.Location = New System.Drawing.Point(173, 9)
            Me.optBase1.Name = "optBase1"
            Me.optBase1.Size = New System.Drawing.Size(48, 16)
            Me.optBase1.TabIndex = 18
            Me.optBase1.Text = "Base"
            '
            'optCredito1
            '
            Me.optCredito1.Font = New System.Drawing.Font("Microsoft Sans Serif", 6.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.optCredito1.Location = New System.Drawing.Point(120, 8)
            Me.optCredito1.Name = "optCredito1"
            Me.optCredito1.Size = New System.Drawing.Size(64, 16)
            Me.optCredito1.TabIndex = 17
            Me.optCredito1.Text = "Crédito"
            '
            'optDebito1
            '
            Me.optDebito1.Font = New System.Drawing.Font("Microsoft Sans Serif", 6.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.optDebito1.Location = New System.Drawing.Point(64, 8)
            Me.optDebito1.Name = "optDebito1"
            Me.optDebito1.Size = New System.Drawing.Size(64, 16)
            Me.optDebito1.TabIndex = 16
            Me.optDebito1.Text = "Débito"
            '
            'optSaldo1
            '
            Me.optSaldo1.Checked = True
            Me.optSaldo1.Font = New System.Drawing.Font("Microsoft Sans Serif", 6.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.optSaldo1.Location = New System.Drawing.Point(6, 8)
            Me.optSaldo1.Name = "optSaldo1"
            Me.optSaldo1.Size = New System.Drawing.Size(56, 16)
            Me.optSaldo1.TabIndex = 15
            Me.optSaldo1.TabStop = True
            Me.optSaldo1.Text = "Saldo"
            '
            'cmdAdicionar
            '
            Me.cmdAdicionar.Enabled = False
            Me.cmdAdicionar.Image = CType(resources.GetObject("cmdAdicionar.Image"), System.Drawing.Image)
            Me.cmdAdicionar.Location = New System.Drawing.Point(608, 104)
            Me.cmdAdicionar.Name = "cmdAdicionar"
            Me.cmdAdicionar.Size = New System.Drawing.Size(32, 23)
            Me.cmdAdicionar.TabIndex = 23
            Me.ToolTip1.SetToolTip(Me.cmdAdicionar, "Adicionar Rango de Cuentas")
            '
            'lblAccountName2
            '
            Me.lblAccountName2.AutoSize = True
            Me.lblAccountName2.Location = New System.Drawing.Point(373, 72)
            Me.lblAccountName2.Name = "lblAccountName2"
            Me.lblAccountName2.Size = New System.Drawing.Size(0, 13)
            Me.lblAccountName2.TabIndex = 21
            '
            'lblAccountName1
            '
            Me.lblAccountName1.AutoSize = True
            Me.lblAccountName1.Location = New System.Drawing.Point(32, 64)
            Me.lblAccountName1.Name = "lblAccountName1"
            Me.lblAccountName1.Size = New System.Drawing.Size(0, 13)
            Me.lblAccountName1.TabIndex = 20
            '
            'cmdFindAccount2
            '
            Me.cmdFindAccount2.Enabled = False
            Me.cmdFindAccount2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdFindAccount2.Location = New System.Drawing.Point(611, 48)
            Me.cmdFindAccount2.Name = "cmdFindAccount2"
            Me.cmdFindAccount2.Size = New System.Drawing.Size(29, 20)
            Me.cmdFindAccount2.TabIndex = 12
            Me.cmdFindAccount2.Text = "..."
            '
            'txtAuxiliar2
            '
            Me.txtAuxiliar2.Enabled = False
            Me.txtAuxiliar2.Location = New System.Drawing.Point(477, 49)
            Me.txtAuxiliar2.Name = "txtAuxiliar2"
            Me.txtAuxiliar2.Size = New System.Drawing.Size(128, 20)
            Me.txtAuxiliar2.TabIndex = 11
            '
            'txtSub2
            '
            Me.txtSub2.Enabled = False
            Me.txtSub2.Location = New System.Drawing.Point(453, 49)
            Me.txtSub2.Name = "txtSub2"
            Me.txtSub2.Size = New System.Drawing.Size(24, 20)
            Me.txtSub2.TabIndex = 10
            '
            'txtGreater2
            '
            Me.txtGreater2.Enabled = False
            Me.txtGreater2.Location = New System.Drawing.Point(429, 49)
            Me.txtGreater2.Name = "txtGreater2"
            Me.txtGreater2.Size = New System.Drawing.Size(24, 20)
            Me.txtGreater2.TabIndex = 9
            '
            'txtGoup2
            '
            Me.txtGoup2.Enabled = False
            Me.txtGoup2.Location = New System.Drawing.Point(413, 49)
            Me.txtGoup2.Name = "txtGoup2"
            Me.txtGoup2.Size = New System.Drawing.Size(16, 20)
            Me.txtGoup2.TabIndex = 8
            '
            'txtClass2
            '
            Me.txtClass2.Enabled = False
            Me.txtClass2.Location = New System.Drawing.Point(397, 49)
            Me.txtClass2.Name = "txtClass2"
            Me.txtClass2.Size = New System.Drawing.Size(16, 20)
            Me.txtClass2.TabIndex = 7
            '
            'cmdFindAccount1
            '
            Me.cmdFindAccount1.Enabled = False
            Me.cmdFindAccount1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdFindAccount1.Location = New System.Drawing.Point(293, 49)
            Me.cmdFindAccount1.Name = "cmdFindAccount1"
            Me.cmdFindAccount1.Size = New System.Drawing.Size(24, 23)
            Me.cmdFindAccount1.TabIndex = 6
            Me.cmdFindAccount1.Text = "..."
            '
            'txtAuxiliar1
            '
            Me.txtAuxiliar1.Enabled = False
            Me.txtAuxiliar1.Location = New System.Drawing.Point(165, 49)
            Me.txtAuxiliar1.Name = "txtAuxiliar1"
            Me.txtAuxiliar1.Size = New System.Drawing.Size(128, 20)
            Me.txtAuxiliar1.TabIndex = 5
            '
            'txtSub1
            '
            Me.txtSub1.Enabled = False
            Me.txtSub1.Location = New System.Drawing.Point(141, 49)
            Me.txtSub1.Name = "txtSub1"
            Me.txtSub1.Size = New System.Drawing.Size(24, 20)
            Me.txtSub1.TabIndex = 4
            '
            'txtGreater1
            '
            Me.txtGreater1.Enabled = False
            Me.txtGreater1.Location = New System.Drawing.Point(117, 49)
            Me.txtGreater1.Name = "txtGreater1"
            Me.txtGreater1.Size = New System.Drawing.Size(24, 20)
            Me.txtGreater1.TabIndex = 3
            '
            'txtGoup1
            '
            Me.txtGoup1.Enabled = False
            Me.txtGoup1.Location = New System.Drawing.Point(101, 49)
            Me.txtGoup1.Name = "txtGoup1"
            Me.txtGoup1.Size = New System.Drawing.Size(16, 20)
            Me.txtGoup1.TabIndex = 2
            '
            'txtClass1
            '
            Me.txtClass1.Enabled = False
            Me.txtClass1.Location = New System.Drawing.Point(85, 49)
            Me.txtClass1.Name = "txtClass1"
            Me.txtClass1.Size = New System.Drawing.Size(16, 20)
            Me.txtClass1.TabIndex = 1
            '
            'Label7
            '
            Me.Label7.Location = New System.Drawing.Point(333, 52)
            Me.Label7.Name = "Label7"
            Me.Label7.Size = New System.Drawing.Size(64, 23)
            Me.Label7.TabIndex = 1
            Me.Label7.Text = "Cta. Hasta"
            '
            'Label8
            '
            Me.Label8.Location = New System.Drawing.Point(13, 49)
            Me.Label8.Name = "Label8"
            Me.Label8.Size = New System.Drawing.Size(64, 23)
            Me.Label8.TabIndex = 0
            Me.Label8.Text = "Cta. Desde"
            '
            'txtFormato
            '
            Me.txtFormato.Enabled = False
            Me.txtFormato.Location = New System.Drawing.Point(208, 33)
            Me.txtFormato.Name = "txtFormato"
            Me.txtFormato.Size = New System.Drawing.Size(80, 20)
            Me.txtFormato.TabIndex = 3
            '
            'txtConcepto
            '
            Me.txtConcepto.Enabled = False
            Me.txtConcepto.Location = New System.Drawing.Point(96, 33)
            Me.txtConcepto.Name = "txtConcepto"
            Me.txtConcepto.Size = New System.Drawing.Size(48, 20)
            Me.txtConcepto.TabIndex = 2
            '
            'Label5
            '
            Me.Label5.Location = New System.Drawing.Point(160, 37)
            Me.Label5.Name = "Label5"
            Me.Label5.Size = New System.Drawing.Size(48, 23)
            Me.Label5.TabIndex = 6
            Me.Label5.Text = "Formato"
            '
            'Label4
            '
            Me.Label4.Location = New System.Drawing.Point(16, 37)
            Me.Label4.Name = "Label4"
            Me.Label4.Size = New System.Drawing.Size(56, 16)
            Me.Label4.TabIndex = 5
            Me.Label4.Text = "Concepto"
            '
            'txtAno
            '
            Me.txtAno.Enabled = False
            Me.txtAno.Location = New System.Drawing.Point(552, 9)
            Me.txtAno.MaxLength = 4
            Me.txtAno.Name = "txtAno"
            Me.txtAno.Size = New System.Drawing.Size(91, 20)
            Me.txtAno.TabIndex = 1
            '
            'txtAnexo
            '
            Me.txtAnexo.Enabled = False
            Me.txtAnexo.Location = New System.Drawing.Point(96, 8)
            Me.txtAnexo.MaxLength = 100
            Me.txtAnexo.Name = "txtAnexo"
            Me.txtAnexo.Size = New System.Drawing.Size(416, 20)
            Me.txtAnexo.TabIndex = 0
            '
            'Label2
            '
            Me.Label2.Location = New System.Drawing.Point(518, 12)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(32, 17)
            Me.Label2.TabIndex = 2
            Me.Label2.Text = "Año"
            '
            'Label1
            '
            Me.Label1.Location = New System.Drawing.Point(16, 12)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(40, 23)
            Me.Label1.TabIndex = 1
            Me.Label1.Text = "Anexo"
            '
            'ToolTip1
            '
            '
            'SaveFileDialog1
            '
            '
            'frmCodeDian
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.tabListDetail)
            Me.Name = "frmCodeDian"
            Me.Size = New System.Drawing.Size(895, 512)
            Me.Controls.SetChildIndex(Me.tabListDetail, 0)
            Me.tabListDetail.ResumeLayout(False)
            Me.TabList.ResumeLayout(False)
            CType(Me.grdList, System.ComponentModel.ISupportInitialize).EndInit()
            Me.TabDetalle.ResumeLayout(False)
            Me.TabDetalle.PerformLayout()
            Me.grbRango.ResumeLayout(False)
            CType(Me.grdRango, System.ComponentModel.ISupportInitialize).EndInit()
            Me.grbRangeAccounts.ResumeLayout(False)
            Me.grbRangeAccounts.PerformLayout()
            Me.gboValor1.ResumeLayout(False)
            Me.ResumeLayout(False)

        End Sub

#End Region

        Private Sub frmCodeDian_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

            'frmPrim = Me.ParentForm
            ' revisar despues la navegacion
            ''frmPrim.tlbPrincipal.Buttons.Item(0).Enabled = False    'primero
            ''frmPrim.tlbPrincipal.Buttons.Item(1).Enabled = False    'anterior
            ''frmPrim.tlbPrincipal.Buttons.Item(2).Enabled = False    'siguiente
            ''frmPrim.tlbPrincipal.Buttons.Item(3).Enabled = False    'ultimo
            ''frmPrim.tlbPrincipal.Buttons.Item(6).Enabled = False    'editar
            ''frmPrim.tlbPrincipal.Buttons.Item(7).Enabled = False    'salvar
            ''frmPrim.tlbPrincipal.Buttons.Item(8).Enabled = False    'deshacer
            ''frmPrim.tlbPrincipal.Buttons.Item(9).Enabled = False    'eliminar

            ''''''''''''''''''''''''''''''''''''''''''''
            Dim dsCompany As New DataSet
            Dim tblCompany As New DataTable("Company")
            tblCompany.Columns.Add("ID", System.Type.GetType("System.Int32"))
            tblCompany.Columns.Add("Name", System.Type.GetType("System.String"))
            tblCompany.Columns.Add("Nit", System.Type.GetType("System.String"))
            dsCompany.Tables.Add(tblCompany)

            Dim n As Integer
            Dim nitem As Integer
            For n = 1 To gcolTravelAgencyBranches.Count

                nitem = gcolTravelAgencyBranches.Item(n).ID
                Dim drNewRow As DataRow = dsCompany.Tables("Company").NewRow

                Dim objDatabase As New DataBaseCompV2.clsDbOperation
                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objDatabase.SPName = "sp_GetCompany"

                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
                objParameters = New Collection
                AddParameter("@intTravelagencyID", DbType.Int32, gintTravelAgencyID, ParameterDirection.Input)
                AddParameter("@intCompanyID", DbType.Int32, 0, ParameterDirection.InputOutput)
                AddParameter("@strCompanyName", DbType.String, "0", ParameterDirection.InputOutput)
                objParameters.Item(3).Size = 100
                AddParameter("@strCompanyNIT", DbType.String, "0", ParameterDirection.InputOutput)
                objParameters.Item(4).Size = 100
                AddParameter("@intTravelAgencyBranchID", DbType.Int32, nitem, ParameterDirection.Input)

                If objDatabase.ExecuteSP(objParameters) Then

                    '''''''''''''''''''''''''''''''''''''
                    'revisar que el id no este ya incluido
                    Dim workRow() As DataRow

                    workRow = dsCompany.Tables("Company").Select("ID='" & _
                        objParameters.Item(2).value & "'")


                    If workRow.GetLength(0) = 0 And objParameters.Item(2).value <> 99999 Then

                        drNewRow("ID") = objParameters.Item(2).value
                        drNewRow("Name") = objParameters.Item(3).value
                        drNewRow("Nit") = objParameters.Item(4).value
                        dsCompany.Tables("Company").Rows.Add(drNewRow)

                    End If
                    workRow = Nothing
                    ''''''''''''''''''''''''''''''''''''''''''''''''''

                Else

                    Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
                        " " + objDatabase.ErrorDescription)

                End If

                objDatabase = Nothing

            Next

            objDian = New FileDian.clsDian
            objDian.udlFile = gstrBackOfficeUDLName
            objDian.Company = gintCompanyID

            RemoveHandler cboCompany.SelectedValueChanged, AddressOf cboCompany_SelectedValueChanged

            Me.cboCompany.DataSource = dsCompany.Tables(0)
            Me.cboCompany.DisplayMember = "Name"
            Me.cboCompany.ValueMember = "ID"

            AddHandler cboCompany.SelectedValueChanged, AddressOf cboCompany_SelectedValueChanged

            dsCodDian = New DataSet
            dsCodDian = objDian.ListDian
            mintRowCount = dsCodDian.Tables(0).Rows.Count - 1

            Me.grdList.DataSource = dsCodDian.Tables(0)
            Me.grdList.TableStyles(0).MappingName = dsCodDian.Tables(0).TableName
            Me.grdList.TableStyles(0).GridColumnStyles(0).MappingName = "Nombre"
            Me.grdList.TableStyles(0).GridColumnStyles(1).MappingName = "Id"

            ''frmPrim.tlbPrincipal.Buttons.Item(0).Enabled = True    'primero
            ''frmPrim.tlbPrincipal.Buttons.Item(1).Enabled = True    'anterior
            ''frmPrim.tlbPrincipal.Buttons.Item(2).Enabled = True    'siguiente
            ''frmPrim.tlbPrincipal.Buttons.Item(3).Enabled = True    'ultimo
            ''frmPrim.tlbPrincipal.Buttons.Item(6).Enabled = True    'editar
            ''frmPrim.tlbPrincipal.Buttons.Item(9).Enabled = True   'eliminar

            dsCodDianAccount = New DataSet
            Dim tblAccount As New DataTable("DodAccount")
            tblAccount.Columns.Add("Id", System.Type.GetType("System.Int32"))
            tblAccount.Columns.Add("AnexoId", System.Type.GetType("System.Int32"))
            tblAccount.Columns.Add("NombreParagrafo", System.Type.GetType("System.String"))
            tblAccount.Columns.Add("ValorMinimo", System.Type.GetType("System.Decimal"))
            tblAccount.Columns.Add("NitMenores", System.Type.GetType("System.String"))
            tblAccount.Columns.Add("RazonSocialMenores", System.Type.GetType("System.String"))
            tblAccount.Columns.Add("Documento", System.Type.GetType("System.String"))
            tblAccount.Columns.Add("CuentaI", System.Type.GetType("System.Int32"))
            tblAccount.Columns.Add("CuentaF", System.Type.GetType("System.Int32"))
            tblAccount.Columns.Add("TipoValor", System.Type.GetType("System.Int32"))
            tblAccount.Columns.Add("AccountClass1", System.Type.GetType("System.String"))
            tblAccount.Columns.Add("AccountClass2", System.Type.GetType("System.String"))
            tblAccount.Columns.Add("AccountGroup1", System.Type.GetType("System.String"))
            tblAccount.Columns.Add("AccountGroup2", System.Type.GetType("System.String"))
            tblAccount.Columns.Add("AccountGreater1", System.Type.GetType("System.String"))
            tblAccount.Columns.Add("AccountGreater2", System.Type.GetType("System.String"))
            tblAccount.Columns.Add("SubAccount1", System.Type.GetType("System.String"))
            tblAccount.Columns.Add("SubAccount2", System.Type.GetType("System.String"))
            tblAccount.Columns.Add("AuxiliarAccount1", System.Type.GetType("System.String"))
            tblAccount.Columns.Add("AuxiliarAccount2", System.Type.GetType("System.String"))
            tblAccount.Columns.Add("NomCta1", System.Type.GetType("System.String"))
            tblAccount.Columns.Add("NomCta2", System.Type.GetType("System.String"))

            dsCodDianAccount.Tables.Add(tblAccount)

            Me.grdRango.DataSource = dsCodDianAccount.Tables(0)
            Me.grdRango.TableStyles(0).MappingName = dsCodDianAccount.Tables(0).TableName
            Me.grdRango.TableStyles(0).GridColumnStyles(0).MappingName = "NombreParagrafo"
            Me.grdRango.TableStyles(0).GridColumnStyles(1).MappingName = "NomCta1"
            Me.grdRango.TableStyles(0).GridColumnStyles(2).MappingName = "NomCta2"
            Me.grdRango.TableStyles(0).GridColumnStyles(3).MappingName = "Id"

            Me.tabListDetail.SelectedTab = Me.TabList

        End Sub

        Private Sub cboCompany_SelectedValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cboCompany.SelectedValueChanged

            objDian.Company = Me.cboCompany.SelectedValue
            dsCodDian = objDian.ListDian
            mintRowCount = dsCodDian.Tables(0).Rows.Count - 1

            Me.grdList.DataSource = dsCodDian.Tables(0)
            Me.grdList.TableStyles(0).MappingName = dsCodDian.Tables(0).TableName
            Me.grdList.TableStyles(0).GridColumnStyles(0).MappingName = "Nombre"
            Me.grdList.TableStyles(0).GridColumnStyles(1).MappingName = "Id"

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

            Me.txtAnexo.Enabled = True
            Me.txtAno.Enabled = True
            Me.txtConcepto.Enabled = True
            Me.txtFormato.Enabled = True
            Me.txtVersion.Enabled = True
            Me.txtNumEnvio.Enabled = True
            Me.dtpEnvio.Enabled = True
            Me.dtpInicial.Enabled = True
            Me.dtpFinal.Enabled = True
            Me.txtMaxRegistro.Enabled = True
            Me.txtArchivo.Enabled = True

            Me.txtNombreParagrafo.Enabled = True
            Me.gboValor1.Enabled = True
            Me.txtValMinimo.Enabled = True
            Me.txtDocumento.Enabled = True
            Me.txtNitMenores.Enabled = True
            Me.txtRSocial.Enabled = True

            Me.cmdFindAccount1.Enabled = True
            Me.cmdFindAccount2.Enabled = True
            Me.cmdAdicionar.Enabled = True
            Me.cmdEliminar.Enabled = True

            Me.tabListDetail.SelectedTab = Me.TabDetalle
            Me.txtAnexo.Focus()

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

            Me.txtAnexo.Enabled = False
            Me.txtAno.Enabled = False
            Me.txtConcepto.Enabled = False
            Me.txtFormato.Enabled = False
            Me.txtVersion.Enabled = False
            Me.txtNumEnvio.Enabled = False
            Me.dtpEnvio.Enabled = False
            Me.dtpInicial.Enabled = False
            Me.dtpFinal.Enabled = False
            Me.txtMaxRegistro.Enabled = False
            Me.txtArchivo.Enabled = False

            Me.txtNombreParagrafo.Enabled = False
            Me.gboValor1.Enabled = False
            Me.txtValMinimo.Enabled = False
            Me.txtDocumento.Enabled = False
            Me.txtNitMenores.Enabled = False
            Me.txtRSocial.Enabled = False
            'Me.txtClass1.Enabled = False
            'Me.txtClass2.Enabled = False
            'Me.txtGoup1.Enabled = False
            'Me.txtGoup2.Enabled = False
            'Me.txtGreater1.Enabled = False
            'Me.txtGreater2.Enabled = False
            'Me.txtSub1.Enabled = False
            'Me.txtSub2.Enabled = False
            'Me.txtAuxiliar1.Enabled = False
            'Me.txtAuxiliar2.Enabled = False
            Me.cmdFindAccount1.Enabled = False
            Me.cmdFindAccount2.Enabled = False
            Me.cmdAdicionar.Enabled = False
            Me.cmdEliminar.Enabled = False

        End Sub

        Private Sub Clear()

            Me.txtAnexo.Text = ""
            Me.txtAno.Text = Year(Now())

            Me.txtConcepto.Text = ""
            Me.txtFormato.Text = ""
            Me.txtVersion.Text = ""
            Me.txtNumEnvio.Text = ""
            Me.dtpEnvio.Value = Now
            Me.dtpInicial.Value = Now
            Me.dtpFinal.Value = Now
            Me.txtMaxRegistro.Text = 5000
            Me.txtArchivo.Text = ""

            Me.txtNombreParagrafo.Text = ""
            Me.txtValMinimo.Text = 0
            Me.txtDocumento.Text = ""
            Me.txtNitMenores.Text = ""
            Me.txtRSocial.Text = ""
            Me.txtClass1.Text = ""
            Me.txtClass2.Text = ""
            Me.txtGoup1.Text = ""
            Me.txtGoup2.Text = ""
            Me.txtGreater1.Text = ""
            Me.txtGreater2.Text = ""
            Me.txtSub1.Text = ""
            Me.txtSub2.Text = ""
            Me.txtAuxiliar1.Text = ""
            Me.txtAuxiliar2.Text = ""

            dsCodDianAccount.Tables(0).Rows.Clear()

        End Sub

        Private Sub tabListDetail_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles tabListDetail.Click

            If Me.tabListDetail.SelectedTab.Name = "TabDetalle" Then

                ''frmPrim.tlbPrincipal.Buttons.Item(0).Enabled = False    'primero
                ''frmPrim.tlbPrincipal.Buttons.Item(1).Enabled = False    'anterior
                ''frmPrim.tlbPrincipal.Buttons.Item(2).Enabled = False    'siguiente
                ''frmPrim.tlbPrincipal.Buttons.Item(3).Enabled = False    'ultimo

                If Me.grdList.VisibleRowCount > 0 Then

                    objDian.CodDianID = Me.grdList.Item(Me.grdList.CurrentCell.RowNumber, 1)

                    Dim workRow() As DataRow
                    workRow = dsCodDian.Tables(0).Select("Id='" & objDian.CodDianID & "'")


                    Me.txtAnexo.Text = workRow(0).Item("Nombre")
                    Me.txtAno.Text = workRow(0).Item("Ano")
                    Me.txtConcepto.Text = workRow(0).Item("CodCpt")
                    Me.txtFormato.Text = workRow(0).Item("Formato")
                    Me.txtVersion.Text = workRow(0).Item("Version")
                    Me.txtNumEnvio.Text = workRow(0).Item("NumEnvio")
                    Me.dtpEnvio.Value = workRow(0).Item("FecEnvio")
                    Me.dtpInicial.Value = workRow(0).Item("FecInicial")
                    Me.dtpFinal.Value = workRow(0).Item("FecFinal")
                    Me.txtMaxRegistro.Text = workRow(0).Item("MaximoRegistro")
                    Me.txtArchivo.Text = workRow(0).Item("Archivo")


                    ' traer el detalle
                    Dim dsTemp As DataSet
                    dsTemp = objDian.LoadDianAccount

                    dsCodDianAccount.Tables(0).Clear()

                    If dsTemp.Tables(0).Rows.Count > 0 Then

                        Dim row As DataRow

                        For Each row In dsTemp.Tables(0).Rows

                            Dim drNewRow As DataRow = dsCodDianAccount.Tables(0).NewRow
                            drNewRow("Id") = row.Item("Id")
                            drNewRow("AnexoId") = row.Item("AnexoId")
                            drNewRow("NombreParagrafo") = row.Item("NombreParagrafo")
                            drNewRow("ValorMinimo") = row.Item("ValorMinimo")
                            drNewRow("NitMenores") = row.Item("NitMenores")
                            drNewRow("RazonSocialMenores") = row.Item("RazonSocialMenores")
                            drNewRow("Documento") = row.Item("Documento")
                            drNewRow("CuentaI") = row.Item("CuentaI")
                            drNewRow("CuentaF") = row.Item("CuentaF")
                            drNewRow("TipoValor") = row.Item("TipoValor")
                            drNewRow("AccountClass1") = row.Item("AccountClass1")
                            drNewRow("AccountClass2") = row.Item("AccountClass2")
                            drNewRow("AccountGroup1") = row.Item("AccountGroup1")
                            drNewRow("AccountGroup2") = row.Item("AccountGroup2")
                            drNewRow("AccountGreater1") = row.Item("AccountGreater1")
                            drNewRow("AccountGreater2") = row.Item("AccountGreater2")
                            drNewRow("SubAccount1") = row.Item("SubAccount1")
                            drNewRow("SubAccount2") = row.Item("SubAccount2")
                            drNewRow("AuxiliarAccount1") = row.Item("AuxiliarAccount1")
                            drNewRow("AuxiliarAccount2") = row.Item("AuxiliarAccount2")
                            drNewRow("NomCta1") = row.Item("NomCta1")
                            drNewRow("NomCta2") = row.Item("NomCta2")
                            dsCodDianAccount.Tables(0).Rows.Add(drNewRow)

                        Next

                        Me.txtNombreParagrafo.Text = _
                            dsCodDianAccount.Tables(0).Rows(0).Item("NombreParagrafo")
                        Me.txtClass1.Text = _
                            dsCodDianAccount.Tables(0).Rows(0).Item("AccountClass1")
                        Me.txtClass2.Text = _
                            dsCodDianAccount.Tables(0).Rows(0).Item("AccountClass2")
                        Me.txtGoup1.Text = _
                            dsCodDianAccount.Tables(0).Rows(0).Item("AccountGroup1")
                        Me.txtGoup2.Text = _
                            dsCodDianAccount.Tables(0).Rows(0).Item("AccountGroup2")
                        Me.txtGreater1.Text = _
                            dsCodDianAccount.Tables(0).Rows(0).Item("AccountGreater1")
                        Me.txtGreater2.Text = _
                            dsCodDianAccount.Tables(0).Rows(0).Item("AccountGreater2")
                        Me.txtSub1.Text = _
                            dsCodDianAccount.Tables(0).Rows(0).Item("SubAccount1")
                        Me.txtSub2.Text = _
                            dsCodDianAccount.Tables(0).Rows(0).Item("SubAccount2")
                        Me.txtAuxiliar1.Text = _
                            dsCodDianAccount.Tables(0).Rows(0).Item("AuxiliarAccount1")
                        Me.txtAuxiliar2.Text = _
                            dsCodDianAccount.Tables(0).Rows(0).Item("AuxiliarAccount2")
                        Me.lblAccountName1.Text = _
                            dsCodDianAccount.Tables(0).Rows(0).Item("NomCta1")
                        Me.lblAccountName2.Text = _
                            dsCodDianAccount.Tables(0).Rows(0).Item("NomCta2")

                        Select Case dsCodDianAccount.Tables(0).Rows(0).Item("TipoValor")
                            Case 1
                                Me.optSaldo1.Checked = True
                            Case 2
                                Me.optDebito1.Checked = True
                            Case 3
                                Me.optCredito1.Checked = True
                            Case 4
                                Me.optBase1.Checked = True
                        End Select

                        Me.txtValMinimo.Text = _
                            dsCodDianAccount.Tables(0).Rows(0).Item("ValorMinimo")
                        Me.txtDocumento.Text = _
                            dsCodDianAccount.Tables(0).Rows(0).Item("Documento")
                        Me.txtNitMenores.Text = _
                            dsCodDianAccount.Tables(0).Rows(0).Item("NitMenores")
                        Me.txtRSocial.Text = _
                            dsCodDianAccount.Tables(0).Rows(0).Item("RazonSocialMenores")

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

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)

            Select Case intButtomIndex
                Case 0 'Primero
                    Call gFirstitem(Me.grdList)
                Case 1 'Anterior
                    Call gPrevItem(Me.grdList)
                Case 2 'Siguiente
                    mintRowCount = dsCodDian.Tables(0).Rows.Count - 1
                    Call gNextItem(Me.grdList, mintRowCount)
                Case 3 'Ultimo
                    mintRowCount = dsCodDian.Tables(0).Rows.Count - 1
                    Call gLastItem(Me.grdList, mintRowCount)
                Case 4 'Buscar

                Case 5 'Nuevo

                    Call NewCodeDian()

                Case 6 'Editar

                    typeMov = "2"    ' modificado
                    objDian.CodDianID = dsCodDian.Tables(0).Rows(Me.grdList.CurrentCell.RowNumber).Item("Id")
                    Me.tabListDetail.SelectedTab = Me.TabDetalle
                    Dim oo As Object
                    Dim ee As System.EventArgs
                    tabListDetail_Click(oo, ee)
                    Me.Edition()

                Case 7 'Grabar

                    Call SaveCodeDian()

                Case 8 'Deshacer

                    Me.NoEdition()
                    Me.tabListDetail.SelectedTab = Me.TabList

                Case 9 'Eliminar

                    Call DeleteDocument()

                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select

        End Sub

        Public Sub NewCodeDian()
            typeMov = "1"    ' nuevo
            objDian.CodDianID = 0
            Me.Clear()
            Me.Edition()

            Me.txtNombreParagrafo.Enabled = False
            Me.gboValor1.Enabled = False
            Me.txtValMinimo.Enabled = False
            Me.txtDocumento.Enabled = False
            Me.txtNitMenores.Enabled = False
            Me.txtRSocial.Enabled = False
            Me.cmdFindAccount1.Enabled = False
            Me.cmdFindAccount2.Enabled = False
            Me.cmdAdicionar.Enabled = False
            Me.cmdEliminar.Enabled = False
        End Sub

        Public Sub SaveCodeDian()
            ' salvamos primero el padre y los hijos uno a uno
            If Me.txtAnexo.Text <> "" And Me.txtAno.Text <> "" And _
                Me.txtConcepto.Text <> "" And Me.txtFormato.Text <> "" And _
                Me.txtVersion.Text <> "" And Me.txtNumEnvio.Text <> "" And _
                Me.txtMaxRegistro.Text <> "" And Me.txtArchivo.Text <> "" Then

                objDian.Company = Me.cboCompany.SelectedValue
                objDian.Nombre = Me.txtAnexo.Text
                objDian.Ano = Me.txtAno.Text
                objDian.CodCpt = Me.txtConcepto.Text
                objDian.Formato = Me.txtFormato.Text
                objDian.Version = Me.txtVersion.Text
                objDian.Envio = Me.txtNumEnvio.Text
                objDian.dEnvio = Me.dtpEnvio.Value
                objDian.dInicio = Me.dtpInicial.Value
                objDian.dFinal = Me.dtpFinal.Value
                objDian.MaxRegistro = Me.txtMaxRegistro.Text
                objDian.Archivo = Me.txtArchivo.Text
                'objDian.Detalle = dsCodDianAccount

                Try

                    objDian.Savedian()

                    If typeMov = "1" Then

                        Dim drNewRow As DataRow = dsCodDian.Tables(0).NewRow
                        drNewRow("Id") = objDian.CodDianID
                        drNewRow("Nombre") = objDian.Nombre
                        drNewRow("Ano") = objDian.Ano
                        drNewRow("CodCpt") = objDian.CodCpt
                        drNewRow("Formato") = objDian.Formato
                        drNewRow("Version") = objDian.Version
                        drNewRow("NumEnvio") = objDian.Envio
                        drNewRow("FecEnvio") = objDian.dEnvio
                        drNewRow("FecInicial") = objDian.dInicio
                        drNewRow("FecFinal") = objDian.dFinal
                        drNewRow("MaximoRegistro") = objDian.MaxRegistro
                        drNewRow("Archivo") = objDian.Archivo
                        drNewRow("Company") = objDian.Company
                        dsCodDian.Tables(0).Rows.Add(drNewRow)

                    End If

                    If typeMov = "2" Then

                        Dim workRow() As DataRow

                        workRow = dsCodDian.Tables(0).Select("Id='" & _
                           objDian.CodDianID & "'")

                        workRow(0).BeginEdit()
                        workRow(0).Item("Nombre") = objDian.Nombre
                        workRow(0).Item("Ano") = objDian.Ano
                        workRow(0).Item("CodCpt") = objDian.CodCpt
                        workRow(0).Item("Formato") = objDian.Formato
                        workRow(0).Item("Version") = objDian.Version
                        workRow(0).Item("NumEnvio") = objDian.Envio
                        workRow(0).Item("FecEnvio") = objDian.dEnvio
                        workRow(0).Item("FecInicial") = objDian.dInicio
                        workRow(0).Item("FecFinal") = objDian.dFinal
                        workRow(0).Item("MaximoRegistro") = objDian.MaxRegistro
                        workRow(0).Item("Archivo") = objDian.Archivo
                        workRow(0).Item("Company") = objDian.Company
                        workRow(0).EndEdit()
                        workRow(0).AcceptChanges()

                    End If

                    typeMov = ""
                    Me.NoEdition()
                    MsgBox("Anexo guardado, puede proceder a digitar los rangos de cuentas")

                    Me.txtNombreParagrafo.Enabled = True
                    Me.gboValor1.Enabled = True
                    Me.txtValMinimo.Enabled = True
                    Me.txtDocumento.Enabled = True
                    Me.txtNitMenores.Enabled = True
                    Me.txtRSocial.Enabled = True
                    Me.cmdFindAccount1.Enabled = True
                    Me.cmdFindAccount2.Enabled = True
                    Me.cmdAdicionar.Enabled = True
                    Me.cmdEliminar.Enabled = True


                    'Me.tabListDetail.SelectedTab = Me.TabList

                Catch ex As Exception
                    MsgBox("Error, no se pudo guardar")
                End Try

            Else
                MsgBox("Faltan datos")
            End If  ' del <> ""

        End Sub

        Public Sub DeleteDocument()
            If Me.grdList.VisibleRowCount > 0 Then
                objDian.CodDianID = Me.grdList.Item(Me.grdList.CurrentCell.RowNumber, 1)
                objDian.DeleteDian()

                Dim workRow() As DataRow
                workRow = dsCodDian.Tables(0).Select("Id='" & objDian.CodDianID & "'")
                workRow(0).Delete()
            End If
        End Sub

        Private Sub cmdAdicionar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAdicionar.Click
            If IsDBNull(Me.cmdFindAccount1.Tag) Or IsDBNull(Me.cmdFindAccount2.Tag) Or _
                Me.cmdFindAccount1.Tag Is Nothing Or Me.cmdFindAccount2.Tag Is Nothing Then
                MsgBox("Busque su rango de cuentas")
                Exit Sub
            End If

            If Me.grdList.VisibleRowCount > 0 Then
                objDian.CodDianID = _
                    dsCodDian.Tables(0).Rows(Me.grdList.CurrentCell.RowNumber).Item("Id")

                Dim drNewRow As DataRow = dsCodDianAccount.Tables(0).NewRow
                drNewRow("AnexoId") = objDian.CodDianID
                drNewRow("NombreParagrafo") = Me.txtNombreParagrafo.Text
                drNewRow("ValorMinimo") = Me.txtValMinimo.Text
                drNewRow("NitMenores") = Me.txtNitMenores.Text
                drNewRow("RazonSocialMenores") = Me.txtRSocial.Text
                drNewRow("Documento") = Me.txtDocumento.Text
                drNewRow("CuentaI") = Me.cmdFindAccount1.Tag
                drNewRow("CuentaF") = Me.cmdFindAccount2.Tag

                If Me.optSaldo1.Checked Then
                    drNewRow("TipoValor") = 1
                ElseIf Me.optDebito1.Checked Then
                    drNewRow("TipoValor") = 2

                ElseIf Me.optCredito1.Checked Then
                    drNewRow("TipoValor") = 3
                Else
                    drNewRow("TipoValor") = 4
                End If

                drNewRow("AccountClass1") = Me.txtClass1.Text
                drNewRow("AccountClass2") = Me.txtClass2.Text
                drNewRow("AccountGroup1") = Me.txtGoup1.Text
                drNewRow("AccountGroup2") = Me.txtGoup2.Text
                drNewRow("AccountGreater1") = Me.txtGreater1.Text
                drNewRow("AccountGreater2") = Me.txtGreater2.Text
                drNewRow("SubAccount1") = Me.txtSub1.Text
                drNewRow("SubAccount2") = Me.txtSub2.Text
                drNewRow("AuxiliarAccount1") = Me.txtAuxiliar1.Text
                drNewRow("AuxiliarAccount2") = Me.txtAuxiliar2.Text
                drNewRow("NomCta1") = Me.lblAccountName1.Text
                drNewRow("NomCta2") = Me.lblAccountName2.Text

                objDian.ValorMinimo = Me.txtValMinimo.Text
                objDian.NITMenores = Me.txtNitMenores.Text
                objDian.RazonSocialMenores = Me.txtRSocial.Text
                objDian.Documento = Me.txtDocumento.Text
                objDian.Cuenta1 = Me.cmdFindAccount1.Tag
                objDian.Cuenta2 = Me.cmdFindAccount2.Tag
                objDian.TipoValor = drNewRow("TipoValor")
                objDian.NombreParagrafo = Me.txtNombreParagrafo.Text

                objDian.SavedianItem()

                drNewRow("Id") = objDian.Id
                dsCodDianAccount.Tables(0).Rows.Add(drNewRow)
            End If
        End Sub

        Private Sub cmdEliminar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdEliminar.Click
            If Me.grdList.VisibleRowCount > 0 And Me.grdRango.VisibleRowCount > 0 Then
                objDian.Id = Me.grdRango.Item(Me.grdRango.CurrentCell.RowNumber, 3)
                objDian.DeleteItem()

                Dim workRow() As DataRow
                workRow = dsCodDianAccount.Tables(0).Select("Id='" & objDian.Id & "'")

                workRow(0).Delete()
                workRow = Nothing
            End If
        End Sub

        Private Sub txtClass1_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtClass1.TextChanged
            If txtClass1.Text.Length = 1 Then
                txtGoup1.Focus()
            End If
        End Sub

        Private Sub txtClass1_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtClass1.Leave
            objAccount = New Accounts.clsAccounts
            objAccount.UdlFileName = gstrBackOfficeUDLName
            objAccount.TravelAgencyID = gintTravelAgencyID
            objAccount.Name = "%"
            objAccount.AccountCode = Me.txtClass1.Text

            Dim dsAccounts As DataSet
            dsAccounts = objAccount.List

            If dsAccounts.Tables(0).Rows.Count <> 0 Then

                Me.lblAccountName1.Text = dsAccounts.Tables(0).Rows(0).Item("Name")

                If objAccount.ID > 0 Then
                    Me.cmdFindAccount1.Tag = objAccount.ID
                End If

            End If

            dsAccounts = Nothing
            Me.txtGoup1.Focus()
        End Sub

        Private Sub txtClass2_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtClass2.TextChanged
            If txtClass2.Text.Length = 1 Then
                txtGoup2.Focus()
            End If
        End Sub

        Private Sub txtClass2_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtClass2.Leave
            objAccount = New Accounts.clsAccounts
            objAccount.UdlFileName = gstrBackOfficeUDLName
            objAccount.TravelAgencyID = gintTravelAgencyID
            objAccount.Name = "%"
            objAccount.AccountCode = Me.txtClass2.Text

            Dim dsAccounts As DataSet
            dsAccounts = objAccount.List

            If dsAccounts.Tables(0).Rows.Count <> 0 Then

                Me.lblAccountName2.Text = dsAccounts.Tables(0).Rows(0).Item("Name")

                If objAccount.ID > 0 Then
                    Me.cmdFindAccount2.Tag = objAccount.ID
                End If

            End If

            dsAccounts = Nothing
            Me.txtGoup2.Focus()
        End Sub

        Private Sub txtGoup1_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtGoup1.TextChanged
            If txtGoup1.Text.Length = 1 Then
                txtGreater1.Focus()
            End If
        End Sub

        Private Sub txtGoup1_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtGoup1.Leave
            objAccount = New Accounts.clsAccounts
            objAccount.UdlFileName = gstrBackOfficeUDLName
            objAccount.TravelAgencyID = gintTravelAgencyID
            objAccount.Name = "%"
            objAccount.AccountCode = Me.txtClass1.Text & Me.txtGoup1.Text

            Dim dsAccounts As DataSet
            dsAccounts = objAccount.List

            If dsAccounts.Tables(0).Rows.Count <> 0 Then

                Me.lblAccountName1.Text = dsAccounts.Tables(0).Rows(0).Item("Name")

                If objAccount.ID > 0 Then
                    Me.cmdFindAccount1.Tag = objAccount.ID
                End If

            End If

            dsAccounts = Nothing
            Me.txtGreater1.Focus()
        End Sub

        Private Sub txtGoup2_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtGoup2.TextChanged
            If txtGoup2.Text.Length = 1 Then
                txtGreater2.Focus()
            End If
        End Sub

        Private Sub txtGoup2_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtGoup2.Leave
            objAccount = New Accounts.clsAccounts
            objAccount.UdlFileName = gstrBackOfficeUDLName
            objAccount.TravelAgencyID = gintTravelAgencyID
            objAccount.Name = "%"
            objAccount.AccountCode = Me.txtClass2.Text & Me.txtGoup2.Text

            Dim dsAccounts As DataSet
            dsAccounts = objAccount.List

            If dsAccounts.Tables(0).Rows.Count <> 0 Then

                Me.lblAccountName2.Text = dsAccounts.Tables(0).Rows(0).Item("Name")
                If objAccount.ID > 0 Then
                    Me.cmdFindAccount2.Tag = objAccount.ID
                End If
            End If

            dsAccounts = Nothing
            Me.txtGreater2.Focus()
        End Sub

        Private Sub txtGreater1_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtGreater1.TextChanged
            If txtGreater1.Text.Length = 2 Then
                txtSub1.Focus()
            End If
        End Sub

        Private Sub txtGreater1_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtGreater1.Leave
            objAccount = New Accounts.clsAccounts
            objAccount.UdlFileName = gstrBackOfficeUDLName
            objAccount.TravelAgencyID = gintTravelAgencyID
            objAccount.Name = "%"
            objAccount.AccountCode = Me.txtClass1.Text & Me.txtGoup1.Text & _
                                        Me.txtGreater1.Text

            Dim dsAccounts As DataSet
            dsAccounts = objAccount.List

            If dsAccounts.Tables(0).Rows.Count <> 0 Then

                Me.lblAccountName1.Text = dsAccounts.Tables(0).Rows(0).Item("Name")
                If objAccount.ID > 0 Then
                    Me.cmdFindAccount1.Tag = objAccount.ID
                End If
            End If

            dsAccounts = Nothing
            Me.txtSub1.Focus()
        End Sub

        Private Sub txtGreater2_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtGreater2.TextChanged
            If txtGreater2.Text.Length = 2 Then
                txtSub2.Focus()
            End If
        End Sub

        Private Sub txtGreater2_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtGreater2.Leave
            objAccount = New Accounts.clsAccounts
            objAccount.UdlFileName = gstrBackOfficeUDLName
            objAccount.TravelAgencyID = gintTravelAgencyID
            objAccount.Name = "%"
            objAccount.AccountCode = Me.txtClass2.Text & Me.txtGoup2.Text & _
                                        Me.txtGreater2.Text

            Dim dsAccounts As DataSet
            dsAccounts = objAccount.List

            If dsAccounts.Tables(0).Rows.Count <> 0 Then

                Me.lblAccountName2.Text = dsAccounts.Tables(0).Rows(0).Item("Name")
                If objAccount.ID > 0 Then
                    Me.cmdFindAccount2.Tag = objAccount.ID
                End If
            End If

            dsAccounts = Nothing
            Me.txtSub2.Focus()
        End Sub

        Private Sub txtSub1_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSub1.TextChanged
            If txtSub1.Text.Length = 2 Then
                txtAuxiliar1.Focus()
            End If
        End Sub

        Private Sub txtSub1_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSub1.Leave
            objAccount = New Accounts.clsAccounts
            objAccount.UdlFileName = gstrBackOfficeUDLName
            objAccount.TravelAgencyID = gintTravelAgencyID
            objAccount.Name = "%"
            objAccount.AccountCode = Me.txtClass1.Text & Me.txtGoup1.Text & _
                                        Me.txtGreater1.Text & Me.txtSub1.Text

            Dim dsAccounts As DataSet
            dsAccounts = objAccount.List

            If dsAccounts.Tables(0).Rows.Count <> 0 Then

                Me.lblAccountName1.Text = dsAccounts.Tables(0).Rows(0).Item("Name")
                If objAccount.ID > 0 Then
                    Me.cmdFindAccount1.Tag = objAccount.ID
                End If
            End If

            dsAccounts = Nothing
            Me.txtAuxiliar1.Focus()
        End Sub

        Private Sub txtSub2_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSub2.TextChanged
            If txtSub2.Text.Length = 2 Then
                txtAuxiliar2.Focus()
            End If
        End Sub

        Private Sub txtSub2_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSub2.Leave
            objAccount = New Accounts.clsAccounts
            objAccount.UdlFileName = gstrBackOfficeUDLName
            objAccount.TravelAgencyID = gintTravelAgencyID
            objAccount.Name = "%"
            objAccount.AccountCode = Me.txtClass2.Text & Me.txtGoup2.Text & _
                                        Me.txtGreater2.Text & Me.txtSub2.Text

            Dim dsAccounts As DataSet
            dsAccounts = objAccount.List

            If dsAccounts.Tables(0).Rows.Count <> 0 Then

                Me.lblAccountName2.Text = dsAccounts.Tables(0).Rows(0).Item("Name")
                If objAccount.ID > 0 Then
                    Me.cmdFindAccount2.Tag = objAccount.ID
                End If
            End If

            dsAccounts = Nothing
            Me.txtAuxiliar2.Focus()
        End Sub

        Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
            Dim oParam = New SqlClient.SqlParameter
            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)
        End Function

        Private Sub txtAuxiliar1_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtAuxiliar1.Leave
            objAccount = New Accounts.clsAccounts
            objAccount.UdlFileName = gstrBackOfficeUDLName
            objAccount.TravelAgencyID = gintTravelAgencyID
            objAccount.Name = "%"

            objAccount.AccountCode = Me.txtClass1.Text & Me.txtGoup1.Text & _
                                        Me.txtGreater1.Text & Me.txtSub1.Text & _
                                        Me.txtAuxiliar1.Text

            Dim dsAccounts As DataSet
            dsAccounts = objAccount.List

            If dsAccounts.Tables(0).Rows.Count <> 0 Then

                Me.lblAccountName1.Text = dsAccounts.Tables(0).Rows(0).Item("Name")
                If objAccount.ID > 0 Then
                    Me.cmdFindAccount1.Tag = objAccount.ID
                End If
            Else

                MsgBox("No existe la cuenta")
                Dim oo As Object
                Dim ii As System.EventArgs
                cmdFindAccount1_Click(oo, ii)

            End If

            dsAccounts = Nothing
            objAccount = Nothing
        End Sub

        Private Sub cmdFindAccount1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdFindAccount1.Click
            objAccount = New Accounts.clsAccounts
            Dim objfrmSearchA As frmAccountsSearchc

            objfrmSearchA = New frmAccountsSearchc
            objfrmSearchA.objAccount = objAccount
            objfrmSearchA.ShowDialog()

            Dim uno, dos, tres, cuatro, cinco, seis As String
            Dim siete As Integer

            uno = objAccount.AccountClass
            dos = objAccount.AccountGroup
            tres = objAccount.AccountGreater
            cuatro = objAccount.SubAccount
            cinco = objAccount.AuxiliarAccount
            seis = objAccount.Name
            If objAccount.ID > 0 Then
                siete = objAccount.ID
            End If
            'Me.txtClass1.Text = objAccount.AccountClass
            'Me.txtGoup1.Text = objAccount.AccountGroup
            'Me.txtGreater1.Text = objAccount.AccountGreater
            'Me.txtSub1.Text = objAccount.SubAccount
            'Me.txtAuxiliar1.Text = objAccount.AuxiliarAccount
            'Me.lblAccountName1.Text = objAccount.Name

            'Me.txtClass1.Tag = objAccount.ID


            Me.txtClass1.Text = uno
            Me.txtGoup1.Text = dos
            Me.txtGreater1.Text = tres
            Me.txtSub1.Text = cuatro
            Me.txtAuxiliar1.Text = cinco
            Me.lblAccountName1.Text = seis

            Me.cmdFindAccount1.Tag = siete

            objAccount = Nothing
            objfrmSearchA = Nothing
        End Sub

        Private Sub txtAuxiliar2_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtAuxiliar2.Leave
            objAccount = New Accounts.clsAccounts
            objAccount.UdlFileName = gstrBackOfficeUDLName
            objAccount.TravelAgencyID = gintTravelAgencyID
            objAccount.Name = "%"

            objAccount.AccountCode = Me.txtClass2.Text & Me.txtGoup2.Text & _
                                        Me.txtGreater2.Text & Me.txtSub2.Text & _
                                        Me.txtAuxiliar2.Text

            Dim dsAccounts As DataSet
            dsAccounts = objAccount.List

            If dsAccounts.Tables(0).Rows.Count <> 0 Then


                Me.lblAccountName2.Text = dsAccounts.Tables(0).Rows(0).Item("Name")
                If objAccount.ID > 0 Then
                    Me.cmdFindAccount2.Tag = objAccount.ID
                End If
            Else

                MsgBox("No existe la cuenta")
                Dim oo As Object
                Dim ii As System.EventArgs
                cmdFindAccount2_Click(oo, ii)

            End If

            dsAccounts = Nothing
            objAccount = Nothing
        End Sub

        Private Sub cmdFindAccount2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdFindAccount2.Click
            objAccount = New Accounts.clsAccounts
            Dim objfrmSearchA As frmAccountsSearchc

            objfrmSearchA = New frmAccountsSearchc
            objfrmSearchA.objAccount = objAccount
            objfrmSearchA.ShowDialog()

            Dim uno, dos, tres, cuatro, cinco, seis As String
            Dim siete As Integer

            uno = objAccount.AccountClass
            dos = objAccount.AccountGroup
            tres = objAccount.AccountGreater
            cuatro = objAccount.SubAccount
            cinco = objAccount.AuxiliarAccount
            seis = objAccount.Name
            If objAccount.ID > 0 Then
                siete = objAccount.ID
            End If
            Me.txtClass2.Text = uno
            Me.txtGoup2.Text = dos
            Me.txtGreater2.Text = tres
            Me.txtSub2.Text = cuatro
            Me.txtAuxiliar2.Text = cinco
            Me.lblAccountName2.Text = seis

            Me.cmdFindAccount2.Tag = siete

            'Me.txtClass2.Text = objAccount.AccountClass
            'Me.txtGoup2.Text = objAccount.AccountGroup
            'Me.txtGreater2.Text = objAccount.AccountGreater
            'Me.txtSub2.Text = objAccount.SubAccount
            'Me.txtAuxiliar2.Text = objAccount.AuxiliarAccount
            'Me.lblAccountName2.Text = objAccount.Name

            'Me.txtClass2.Tag = objAccount.ID

            objAccount = Nothing
            objfrmSearchA = Nothing
        End Sub

        Private Sub grdRango_CurrentCellChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles grdRango.CurrentCellChanged
            Try
                objDian.Id = Me.grdRango.Item(Me.grdRango.CurrentCell.RowNumber, 3)
                Dim workRow() As DataRow
                workRow = dsCodDianAccount.Tables(0).Select("Id='" & objDian.Id & "'")

                Me.txtNombreParagrafo.Text = workRow(0).Item("NombreParagrafo")
                Me.txtClass1.Text = workRow(0).Item("AccountClass1")
                Me.txtClass2.Text = workRow(0).Item("AccountClass2")
                Me.txtGoup1.Text = workRow(0).Item("AccountGroup1")
                Me.txtGoup2.Text = workRow(0).Item("AccountGroup2")
                Me.txtGreater1.Text = workRow(0).Item("AccountGreater1")
                Me.txtGreater2.Text = workRow(0).Item("AccountGreater2")
                Me.txtSub1.Text = workRow(0).Item("SubAccount1")
                Me.txtSub2.Text = workRow(0).Item("SubAccount2")
                Me.txtAuxiliar1.Text = workRow(0).Item("AuxiliarAccount1")
                Me.txtAuxiliar2.Text = workRow(0).Item("AuxiliarAccount2")
                Me.lblAccountName1.Text = workRow(0).Item("NomCta1")
                Me.lblAccountName2.Text = workRow(0).Item("NomCta2")

                Select Case workRow(0).Item("TipoValor")
                    Case 1
                        Me.optSaldo1.Checked = True
                    Case 2
                        Me.optDebito1.Checked = True
                    Case 3
                        Me.optCredito1.Checked = True
                    Case 4
                        Me.optBase1.Checked = True
                End Select

                Me.txtValMinimo.Text = workRow(0).Item("ValorMinimo")
                Me.txtDocumento.Text = workRow(0).Item("Documento")
                Me.txtNitMenores.Text = workRow(0).Item("NitMenores")
                Me.txtRSocial.Text = workRow(0).Item("RazonSocialMenores")
                Me.cmdFindAccount1.Tag = workRow(0).Item("CuentaI")
                Me.cmdFindAccount2.Tag = workRow(0).Item("CuentaF")
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Dian", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End Try
        End Sub

        Private Sub cmdGenera_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdGenera.Click
            If typeMov = "2" Then
                Dim strArchi As String

                Me.SaveFileDialog1.FileName = Me.txtArchivo.Text
                Me.SaveFileDialog1.ShowDialog()
                Me.SaveFileDialog1.DefaultExt = "xml"

                strArchi = Me.SaveFileDialog1.FileName()

                objDian.Archivo = strArchi
                objDian.Genera()
            End If
        End Sub

        Private Sub txtValorMinimo_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtFormato.TextChanged
            'If Me.txtValorMinimo.Text.Length > 0 Then

            '    ' txtValorMinimo.Text = 
            '    Format(Val(txtValorMinimo.Text), "###,###,###.00")

            'End If
        End Sub

        Private Sub txtValMinimo_LostFocus(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtFormato.LostFocus
            txtValMinimo.Text = Format(CDec(txtValMinimo.Text), "###,###,###.00")
        End Sub

        Private Sub tabListDetail_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) Handles tabListDetail.SelectedIndexChanged

        End Sub
    End Class

End Namespace
