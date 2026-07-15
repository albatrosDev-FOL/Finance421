Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports Treasury_IO.Treasury_IO

Namespace NewTreasury
    Public Class frmPagoTercero
        Inherits IntegraMenuUserC.ucIntegraBase


        Public Event Desechar(ByVal TagID As Integer)

        Private objDatabase As DataBaseCompV2.clsDbOperation
        Private objParameters As Collection
        Private objDateOfClosing As CountableMovement.clDateOfClosing
        Private frmPrim As frmMain
        Private mintRowCount As Integer = 0
        Private dsList As DataSet
        Private dsCheques As DataSet
        Private dsCuenta As DataSet
        Private dsCartera As New DataSet
        Private dsCarteraXaplicar As New DataSet
        Private mobjThridParty As ThirdParties.clsThirdParties
        Private mintThirdID As Integer
        Private decTotalAplicado As Decimal
        Private decTotalAplicadoCruce As Decimal = 0
        Private datInitial As Date
        Private datInitial1 As Date
        Private intDiferencia As Integer
        Public dsModMovement As CountableMovement.dsCountableMovement
        Public blnTesoreria As Boolean
        Private mdsDocumentNumber As DataSet    ' para la impresion vieja
        Private dsCruce As DataSet
        Private m_bCodeEvent As Boolean         ' 20070104 AARENAS  Booleano usado para detectar si el evento txtValor_TextChanged se disparo por
        Private Accountnumber As String
        Friend WithEvents DataGridTextBoxColumn26 As System.Windows.Forms.DataGridTextBoxColumn
        Private blnEgresoAnula As Boolean '20070708 DTORRES Booleano usado para saber si el usuario tiene permiso de anular egresos o no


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
        Friend WithEvents cmdPrint As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents TabDetalle As System.Windows.Forms.TabPage
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents lblThird As System.Windows.Forms.Label
        Friend WithEvents cmdFindThird As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtThirdParty As System.Windows.Forms.TextBox
        Friend WithEvents Label11 As System.Windows.Forms.Label
        Friend WithEvents Label9 As System.Windows.Forms.Label
        Friend WithEvents trm As System.Windows.Forms.Label
        Friend WithEvents txtTasa As System.Windows.Forms.TextBox
        Friend WithEvents cboCaja As System.Windows.Forms.ComboBox
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents txtSaldo As System.Windows.Forms.TextBox
        Friend WithEvents Label3 As System.Windows.Forms.Label
        Friend WithEvents rbtCheque As System.Windows.Forms.RadioButton
        Friend WithEvents rbtEfectivo As System.Windows.Forms.RadioButton
        Friend WithEvents cboCheque As System.Windows.Forms.ComboBox
        Friend WithEvents dtpFecha As System.Windows.Forms.DateTimePicker
        Friend WithEvents txtValor As System.Windows.Forms.TextBox
        Friend WithEvents dtpFechaCheque As System.Windows.Forms.DateTimePicker
        Friend WithEvents Label4 As System.Windows.Forms.Label
        Friend WithEvents Label5 As System.Windows.Forms.Label
        Friend WithEvents txtBeneficiario As System.Windows.Forms.TextBox
        Friend WithEvents Label6 As System.Windows.Forms.Label
        Friend WithEvents grdFactura As System.Windows.Forms.DataGrid
        Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents cmdFactura As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdContabiliza As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents Label7 As System.Windows.Forms.Label
        Friend WithEvents Label8 As System.Windows.Forms.Label
        Friend WithEvents txtTotFactura As System.Windows.Forms.TextBox
        Friend WithEvents txtTotal As System.Windows.Forms.TextBox
        Friend WithEvents lblCoin As System.Windows.Forms.Label
        Friend WithEvents txtObservacion As System.Windows.Forms.TextBox
        Friend WithEvents DataGridTableStyle2 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn4 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn5 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents grdMovDocument As System.Windows.Forms.DataGrid
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn6 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn7 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn8 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn9 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn10 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn11 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn12 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn13 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn14 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn15 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTableStyle3 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn16 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn17 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn18 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn19 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn20 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn21 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn22 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn23 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn24 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents grdList As System.Windows.Forms.DataGrid
        Friend WithEvents cmdCruce As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtCheckNumber As System.Windows.Forms.TextBox
        Friend WithEvents DataGridTextBoxColumn25 As System.Windows.Forms.DataGridTextBoxColumn
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmPagoTercero))
            Me.tabListDetail = New System.Windows.Forms.TabControl()
            Me.TabList = New System.Windows.Forms.TabPage()
            Me.grdList = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle3 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn16 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn17 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn18 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn19 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn20 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn21 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn22 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn23 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn24 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn25 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn26 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.cmdPrint = New IntegraMenuUserC.uscIntegraBoton()
            Me.TabDetalle = New System.Windows.Forms.TabPage()
            Me.grdMovDocument = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn6 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn7 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn8 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn9 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn10 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn11 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn12 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn13 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn14 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn15 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.GroupBox2 = New System.Windows.Forms.GroupBox()
            Me.cmdCruce = New IntegraMenuUserC.uscIntegraBoton()
            Me.lblCoin = New IntegraMenuUserC.uscLabel()
            Me.txtTotal = New System.Windows.Forms.TextBox()
            Me.txtTotFactura = New System.Windows.Forms.TextBox()
            Me.Label8 = New IntegraMenuUserC.uscLabel()
            Me.Label7 = New IntegraMenuUserC.uscLabel()
            Me.cmdContabiliza = New IntegraMenuUserC.uscIntegraBoton()
            Me.cmdFactura = New IntegraMenuUserC.uscIntegraBoton()
            Me.grdFactura = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle2 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn5 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.txtCheckNumber = New System.Windows.Forms.TextBox()
            Me.txtObservacion = New System.Windows.Forms.TextBox()
            Me.Label6 = New IntegraMenuUserC.uscLabel()
            Me.txtBeneficiario = New System.Windows.Forms.TextBox()
            Me.Label5 = New IntegraMenuUserC.uscLabel()
            Me.dtpFechaCheque = New System.Windows.Forms.DateTimePicker()
            Me.Label4 = New IntegraMenuUserC.uscLabel()
            Me.cboCheque = New System.Windows.Forms.ComboBox()
            Me.rbtEfectivo = New System.Windows.Forms.RadioButton()
            Me.rbtCheque = New System.Windows.Forms.RadioButton()
            Me.txtValor = New System.Windows.Forms.TextBox()
            Me.Label3 = New IntegraMenuUserC.uscLabel()
            Me.txtSaldo = New System.Windows.Forms.TextBox()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.cboCaja = New System.Windows.Forms.ComboBox()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.txtTasa = New System.Windows.Forms.TextBox()
            Me.trm = New IntegraMenuUserC.uscLabel()
            Me.dtpFecha = New System.Windows.Forms.DateTimePicker()
            Me.Label9 = New IntegraMenuUserC.uscLabel()
            Me.lblThird = New IntegraMenuUserC.uscLabel()
            Me.cmdFindThird = New IntegraMenuUserC.uscIntegraBoton()
            Me.txtThirdParty = New System.Windows.Forms.TextBox()
            Me.Label11 = New IntegraMenuUserC.uscLabel()
            Me.tabListDetail.SuspendLayout()
            Me.TabList.SuspendLayout()
            CType(Me.grdList, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.TabDetalle.SuspendLayout()
            CType(Me.grdMovDocument, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.GroupBox2.SuspendLayout()
            CType(Me.grdFactura, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.GroupBox1.SuspendLayout()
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
            Me.tabListDetail.Controls.Add(Me.TabList)
            Me.tabListDetail.Controls.Add(Me.TabDetalle)
            Me.tabListDetail.Dock = System.Windows.Forms.DockStyle.Fill
            Me.tabListDetail.Location = New System.Drawing.Point(0, 56)
            Me.tabListDetail.Name = "tabListDetail"
            Me.tabListDetail.SelectedIndex = 0
            Me.tabListDetail.Size = New System.Drawing.Size(752, 401)
            Me.tabListDetail.TabIndex = 0
            '
            'TabList
            '
            Me.TabList.Controls.Add(Me.grdList)
            Me.TabList.Controls.Add(Me.cmdPrint)
            Me.TabList.Location = New System.Drawing.Point(4, 22)
            Me.TabList.Name = "TabList"
            Me.TabList.Size = New System.Drawing.Size(744, 375)
            Me.TabList.TabIndex = 0
            Me.TabList.Text = "Lista"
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
            Me.grdList.Size = New System.Drawing.Size(738, 338)
            Me.grdList.TabIndex = 5
            Me.grdList.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle3})
            '
            'DataGridTableStyle3
            '
            Me.DataGridTableStyle3.DataGrid = Me.grdList
            Me.DataGridTableStyle3.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn16, Me.DataGridTextBoxColumn17, Me.DataGridTextBoxColumn18, Me.DataGridTextBoxColumn19, Me.DataGridTextBoxColumn20, Me.DataGridTextBoxColumn21, Me.DataGridTextBoxColumn22, Me.DataGridTextBoxColumn23, Me.DataGridTextBoxColumn24, Me.DataGridTextBoxColumn25, Me.DataGridTextBoxColumn26})
            Me.DataGridTableStyle3.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn16
            '
            Me.DataGridTextBoxColumn16.Format = ""
            Me.DataGridTextBoxColumn16.FormatInfo = Nothing
            Me.DataGridTextBoxColumn16.HeaderText = "Fecha"
            Me.DataGridTextBoxColumn16.Width = 65
            '
            'DataGridTextBoxColumn17
            '
            Me.DataGridTextBoxColumn17.Format = ""
            Me.DataGridTextBoxColumn17.FormatInfo = Nothing
            Me.DataGridTextBoxColumn17.HeaderText = "Documento"
            Me.DataGridTextBoxColumn17.Width = 70
            '
            'DataGridTextBoxColumn18
            '
            Me.DataGridTextBoxColumn18.Format = ""
            Me.DataGridTextBoxColumn18.FormatInfo = Nothing
            Me.DataGridTextBoxColumn18.HeaderText = "Banco"
            Me.DataGridTextBoxColumn18.Width = 110
            '
            'DataGridTextBoxColumn19
            '
            Me.DataGridTextBoxColumn19.Format = ""
            Me.DataGridTextBoxColumn19.FormatInfo = Nothing
            Me.DataGridTextBoxColumn19.HeaderText = "Cuenta"
            Me.DataGridTextBoxColumn19.Width = 120
            '
            'DataGridTextBoxColumn20
            '
            Me.DataGridTextBoxColumn20.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn20.Format = " ###,###,###.00"
            Me.DataGridTextBoxColumn20.FormatInfo = Nothing
            Me.DataGridTextBoxColumn20.HeaderText = "Valor"
            Me.DataGridTextBoxColumn20.Width = 75
            '
            'DataGridTextBoxColumn21
            '
            Me.DataGridTextBoxColumn21.Format = ""
            Me.DataGridTextBoxColumn21.FormatInfo = Nothing
            Me.DataGridTextBoxColumn21.HeaderText = "Estado"
            Me.DataGridTextBoxColumn21.Width = 65
            '
            'DataGridTextBoxColumn22
            '
            Me.DataGridTextBoxColumn22.Format = ""
            Me.DataGridTextBoxColumn22.FormatInfo = Nothing
            Me.DataGridTextBoxColumn22.HeaderText = "Observación"
            Me.DataGridTextBoxColumn22.Width = 150
            '
            'DataGridTextBoxColumn23
            '
            Me.DataGridTextBoxColumn23.Format = ""
            Me.DataGridTextBoxColumn23.FormatInfo = Nothing
            Me.DataGridTextBoxColumn23.HeaderText = "BankId"
            Me.DataGridTextBoxColumn23.Width = 0
            '
            'DataGridTextBoxColumn24
            '
            Me.DataGridTextBoxColumn24.Format = ""
            Me.DataGridTextBoxColumn24.FormatInfo = Nothing
            Me.DataGridTextBoxColumn24.HeaderText = "Id"
            Me.DataGridTextBoxColumn24.Width = 0
            '
            'DataGridTextBoxColumn25
            '
            Me.DataGridTextBoxColumn25.Format = ""
            Me.DataGridTextBoxColumn25.FormatInfo = Nothing
            Me.DataGridTextBoxColumn25.HeaderText = "tipodecuenta"
            Me.DataGridTextBoxColumn25.Width = 0
            '
            'DataGridTextBoxColumn26
            '
            Me.DataGridTextBoxColumn26.Format = ""
            Me.DataGridTextBoxColumn26.FormatInfo = Nothing
            Me.DataGridTextBoxColumn26.HeaderText = "ID Cuenta"
            Me.DataGridTextBoxColumn26.Width = 0
            '
            'cmdPrint
            '
            Me.cmdPrint.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.cmdPrint.Image = CType(resources.GetObject("cmdPrint.Image"), System.Drawing.Image)
            Me.cmdPrint.Location = New System.Drawing.Point(704, 341)
            Me.cmdPrint.Name = "cmdPrint"
            Me.cmdPrint.Size = New System.Drawing.Size(37, 32)
            Me.cmdPrint.TabIndex = 4
            '
            'TabDetalle
            '
            Me.TabDetalle.Controls.Add(Me.grdMovDocument)
            Me.TabDetalle.Controls.Add(Me.GroupBox2)
            Me.TabDetalle.Controls.Add(Me.grdFactura)
            Me.TabDetalle.Controls.Add(Me.GroupBox1)
            Me.TabDetalle.Location = New System.Drawing.Point(4, 22)
            Me.TabDetalle.Name = "TabDetalle"
            Me.TabDetalle.Size = New System.Drawing.Size(744, 375)
            Me.TabDetalle.TabIndex = 1
            Me.TabDetalle.Text = "Detalle"
            '
            'grdMovDocument
            '
            Me.grdMovDocument.DataMember = ""
            Me.grdMovDocument.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdMovDocument.Location = New System.Drawing.Point(4, 170)
            Me.grdMovDocument.Name = "grdMovDocument"
            Me.grdMovDocument.Size = New System.Drawing.Size(716, 134)
            Me.grdMovDocument.TabIndex = 1
            Me.grdMovDocument.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
            Me.grdMovDocument.Visible = False
            '
            'DataGridTableStyle1
            '
            Me.DataGridTableStyle1.DataGrid = Me.grdMovDocument
            Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn6, Me.DataGridTextBoxColumn7, Me.DataGridTextBoxColumn8, Me.DataGridTextBoxColumn9, Me.DataGridTextBoxColumn10, Me.DataGridTextBoxColumn11, Me.DataGridTextBoxColumn12, Me.DataGridTextBoxColumn13, Me.DataGridTextBoxColumn14, Me.DataGridTextBoxColumn15})
            Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn6
            '
            Me.DataGridTextBoxColumn6.Format = "dd/MM/yyyy"
            Me.DataGridTextBoxColumn6.FormatInfo = Nothing
            Me.DataGridTextBoxColumn6.HeaderText = "Fecha"
            Me.DataGridTextBoxColumn6.Width = 75
            '
            'DataGridTextBoxColumn7
            '
            Me.DataGridTextBoxColumn7.Format = ""
            Me.DataGridTextBoxColumn7.FormatInfo = Nothing
            Me.DataGridTextBoxColumn7.HeaderText = "C"
            Me.DataGridTextBoxColumn7.Width = 20
            '
            'DataGridTextBoxColumn8
            '
            Me.DataGridTextBoxColumn8.Format = ""
            Me.DataGridTextBoxColumn8.FormatInfo = Nothing
            Me.DataGridTextBoxColumn8.HeaderText = "u"
            Me.DataGridTextBoxColumn8.Width = 20
            '
            'DataGridTextBoxColumn9
            '
            Me.DataGridTextBoxColumn9.Format = ""
            Me.DataGridTextBoxColumn9.FormatInfo = Nothing
            Me.DataGridTextBoxColumn9.HeaderText = "en"
            Me.DataGridTextBoxColumn9.Width = 25
            '
            'DataGridTextBoxColumn10
            '
            Me.DataGridTextBoxColumn10.Format = ""
            Me.DataGridTextBoxColumn10.FormatInfo = Nothing
            Me.DataGridTextBoxColumn10.HeaderText = "ta"
            Me.DataGridTextBoxColumn10.Width = 25
            '
            'DataGridTextBoxColumn11
            '
            Me.DataGridTextBoxColumn11.Format = ""
            Me.DataGridTextBoxColumn11.FormatInfo = Nothing
            Me.DataGridTextBoxColumn11.Width = 40
            '
            'DataGridTextBoxColumn12
            '
            Me.DataGridTextBoxColumn12.Format = ""
            Me.DataGridTextBoxColumn12.FormatInfo = Nothing
            Me.DataGridTextBoxColumn12.HeaderText = "Mov"
            Me.DataGridTextBoxColumn12.Width = 20
            '
            'DataGridTextBoxColumn13
            '
            Me.DataGridTextBoxColumn13.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn13.Format = " ###,###,###.00"
            Me.DataGridTextBoxColumn13.FormatInfo = Nothing
            Me.DataGridTextBoxColumn13.HeaderText = "Valor"
            Me.DataGridTextBoxColumn13.Width = 75
            '
            'DataGridTextBoxColumn14
            '
            Me.DataGridTextBoxColumn14.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn14.Format = " ###,###,###.00"
            Me.DataGridTextBoxColumn14.FormatInfo = Nothing
            Me.DataGridTextBoxColumn14.HeaderText = "Base"
            Me.DataGridTextBoxColumn14.Width = 75
            '
            'DataGridTextBoxColumn15
            '
            Me.DataGridTextBoxColumn15.Format = ""
            Me.DataGridTextBoxColumn15.FormatInfo = Nothing
            Me.DataGridTextBoxColumn15.HeaderText = "Detalle"
            Me.DataGridTextBoxColumn15.Width = 250
            '
            'GroupBox2
            '
            Me.GroupBox2.Controls.Add(Me.cmdCruce)
            Me.GroupBox2.Controls.Add(Me.lblCoin)
            Me.GroupBox2.Controls.Add(Me.txtTotal)
            Me.GroupBox2.Controls.Add(Me.txtTotFactura)
            Me.GroupBox2.Controls.Add(Me.Label8)
            Me.GroupBox2.Controls.Add(Me.Label7)
            Me.GroupBox2.Controls.Add(Me.cmdContabiliza)
            Me.GroupBox2.Controls.Add(Me.cmdFactura)
            Me.GroupBox2.Location = New System.Drawing.Point(4, 307)
            Me.GroupBox2.Name = "GroupBox2"
            Me.GroupBox2.Size = New System.Drawing.Size(720, 45)
            Me.GroupBox2.TabIndex = 2
            Me.GroupBox2.TabStop = False
            '
            'cmdCruce
            '
            Me.cmdCruce.Location = New System.Drawing.Point(268, 19)
            Me.cmdCruce.Name = "cmdCruce"
            Me.cmdCruce.Size = New System.Drawing.Size(88, 21)
            Me.cmdCruce.TabIndex = 16
            Me.cmdCruce.Text = "Cruce Cartera"
            Me.cmdCruce.Visible = False
            '
            'lblCoin
            '
            Me.lblCoin.AutoSize = True
            Me.lblCoin.Location = New System.Drawing.Point(684, 19)
            Me.lblCoin.Name = "lblCoin"
            Me.lblCoin.Size = New System.Drawing.Size(0, 13)
            Me.lblCoin.TabIndex = 15
            '
            'txtTotal
            '
            Me.txtTotal.Enabled = False
            Me.txtTotal.Location = New System.Drawing.Point(584, 16)
            Me.txtTotal.Name = "txtTotal"
            Me.txtTotal.Size = New System.Drawing.Size(88, 20)
            Me.txtTotal.TabIndex = 5
            Me.txtTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'txtTotFactura
            '
            Me.txtTotFactura.Enabled = False
            Me.txtTotFactura.Location = New System.Drawing.Point(445, 18)
            Me.txtTotFactura.Name = "txtTotFactura"
            Me.txtTotFactura.Size = New System.Drawing.Size(88, 20)
            Me.txtTotFactura.TabIndex = 4
            Me.txtTotFactura.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'Label8
            '
            Me.Label8.Location = New System.Drawing.Point(538, 20)
            Me.Label8.Name = "Label8"
            Me.Label8.Size = New System.Drawing.Size(40, 21)
            Me.Label8.TabIndex = 3
            Me.Label8.Text = "Total"
            '
            'Label7
            '
            Me.Label7.Location = New System.Drawing.Point(359, 21)
            Me.Label7.Name = "Label7"
            Me.Label7.Size = New System.Drawing.Size(80, 21)
            Me.Label7.TabIndex = 2
            Me.Label7.Text = "Total Facturas"
            '
            'cmdContabiliza
            '
            Me.cmdContabiliza.Enabled = False
            Me.cmdContabiliza.Location = New System.Drawing.Point(152, 19)
            Me.cmdContabiliza.Name = "cmdContabiliza"
            Me.cmdContabiliza.Size = New System.Drawing.Size(104, 21)
            Me.cmdContabiliza.TabIndex = 14
            Me.cmdContabiliza.Text = "Contabilización"
            '
            'cmdFactura
            '
            Me.cmdFactura.Enabled = False
            Me.cmdFactura.Location = New System.Drawing.Point(36, 18)
            Me.cmdFactura.Name = "cmdFactura"
            Me.cmdFactura.Size = New System.Drawing.Size(104, 21)
            Me.cmdFactura.TabIndex = 13
            Me.cmdFactura.Text = "Agregar Facturas"
            '
            'grdFactura
            '
            Me.grdFactura.DataMember = ""
            Me.grdFactura.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdFactura.Location = New System.Drawing.Point(3, 172)
            Me.grdFactura.Name = "grdFactura"
            Me.grdFactura.Size = New System.Drawing.Size(720, 134)
            Me.grdFactura.TabIndex = 18
            Me.grdFactura.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle2})
            '
            'DataGridTableStyle2
            '
            Me.DataGridTableStyle2.DataGrid = Me.grdFactura
            Me.DataGridTableStyle2.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3, Me.DataGridTextBoxColumn4, Me.DataGridTextBoxColumn5})
            Me.DataGridTableStyle2.HeaderForeColor = System.Drawing.SystemColors.ControlText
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
            Me.DataGridTextBoxColumn2.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn2.Format = "###,###,###.##"
            Me.DataGridTextBoxColumn2.FormatInfo = Nothing
            Me.DataGridTextBoxColumn2.HeaderText = "Saldo"
            Me.DataGridTextBoxColumn2.Width = 150
            '
            'DataGridTextBoxColumn3
            '
            Me.DataGridTextBoxColumn3.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn3.Format = "###,###,###.##"
            Me.DataGridTextBoxColumn3.FormatInfo = Nothing
            Me.DataGridTextBoxColumn3.HeaderText = "Valor a Pagar"
            Me.DataGridTextBoxColumn3.Width = 150
            '
            'DataGridTextBoxColumn4
            '
            Me.DataGridTextBoxColumn4.Format = ""
            Me.DataGridTextBoxColumn4.FormatInfo = Nothing
            Me.DataGridTextBoxColumn4.HeaderText = "BalanceId"
            Me.DataGridTextBoxColumn4.Width = 0
            '
            'DataGridTextBoxColumn5
            '
            Me.DataGridTextBoxColumn5.Format = ""
            Me.DataGridTextBoxColumn5.FormatInfo = Nothing
            Me.DataGridTextBoxColumn5.HeaderText = "InvoiceId"
            Me.DataGridTextBoxColumn5.Width = 0
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.txtCheckNumber)
            Me.GroupBox1.Controls.Add(Me.txtObservacion)
            Me.GroupBox1.Controls.Add(Me.Label6)
            Me.GroupBox1.Controls.Add(Me.txtBeneficiario)
            Me.GroupBox1.Controls.Add(Me.Label5)
            Me.GroupBox1.Controls.Add(Me.dtpFechaCheque)
            Me.GroupBox1.Controls.Add(Me.Label4)
            Me.GroupBox1.Controls.Add(Me.cboCheque)
            Me.GroupBox1.Controls.Add(Me.rbtEfectivo)
            Me.GroupBox1.Controls.Add(Me.rbtCheque)
            Me.GroupBox1.Controls.Add(Me.txtValor)
            Me.GroupBox1.Controls.Add(Me.Label3)
            Me.GroupBox1.Controls.Add(Me.txtSaldo)
            Me.GroupBox1.Controls.Add(Me.Label2)
            Me.GroupBox1.Controls.Add(Me.cboCaja)
            Me.GroupBox1.Controls.Add(Me.Label1)
            Me.GroupBox1.Controls.Add(Me.txtTasa)
            Me.GroupBox1.Controls.Add(Me.trm)
            Me.GroupBox1.Controls.Add(Me.dtpFecha)
            Me.GroupBox1.Controls.Add(Me.Label9)
            Me.GroupBox1.Controls.Add(Me.lblThird)
            Me.GroupBox1.Controls.Add(Me.cmdFindThird)
            Me.GroupBox1.Controls.Add(Me.txtThirdParty)
            Me.GroupBox1.Controls.Add(Me.Label11)
            Me.GroupBox1.Location = New System.Drawing.Point(4, 3)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(720, 163)
            Me.GroupBox1.TabIndex = 0
            Me.GroupBox1.TabStop = False
            '
            'txtCheckNumber
            '
            Me.txtCheckNumber.Enabled = False
            Me.txtCheckNumber.Location = New System.Drawing.Point(496, 74)
            Me.txtCheckNumber.Name = "txtCheckNumber"
            Me.txtCheckNumber.Size = New System.Drawing.Size(216, 20)
            Me.txtCheckNumber.TabIndex = 39
            '
            'txtObservacion
            '
            Me.txtObservacion.Enabled = False
            Me.txtObservacion.Location = New System.Drawing.Point(124, 131)
            Me.txtObservacion.Name = "txtObservacion"
            Me.txtObservacion.Size = New System.Drawing.Size(587, 20)
            Me.txtObservacion.TabIndex = 12
            '
            'Label6
            '
            Me.Label6.Location = New System.Drawing.Point(5, 133)
            Me.Label6.Name = "Label6"
            Me.Label6.Size = New System.Drawing.Size(113, 21)
            Me.Label6.TabIndex = 38
            Me.Label6.Text = "Observaciones"
            '
            'txtBeneficiario
            '
            Me.txtBeneficiario.Enabled = False
            Me.txtBeneficiario.Location = New System.Drawing.Point(296, 104)
            Me.txtBeneficiario.Name = "txtBeneficiario"
            Me.txtBeneficiario.Size = New System.Drawing.Size(416, 20)
            Me.txtBeneficiario.TabIndex = 11
            '
            'Label5
            '
            Me.Label5.Location = New System.Drawing.Point(204, 107)
            Me.Label5.Name = "Label5"
            Me.Label5.Size = New System.Drawing.Size(86, 21)
            Me.Label5.TabIndex = 36
            Me.Label5.Text = "Beneficiario"
            '
            'dtpFechaCheque
            '
            Me.dtpFechaCheque.CustomFormat = "dd/MM/yyyy"
            Me.dtpFechaCheque.Enabled = False
            Me.dtpFechaCheque.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpFechaCheque.Location = New System.Drawing.Point(96, 101)
            Me.dtpFechaCheque.Name = "dtpFechaCheque"
            Me.dtpFechaCheque.Size = New System.Drawing.Size(104, 20)
            Me.dtpFechaCheque.TabIndex = 10
            '
            'Label4
            '
            Me.Label4.Location = New System.Drawing.Point(5, 101)
            Me.Label4.Name = "Label4"
            Me.Label4.Size = New System.Drawing.Size(84, 21)
            Me.Label4.TabIndex = 34
            Me.Label4.Text = "Fecha cheque"
            '
            'cboCheque
            '
            Me.cboCheque.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboCheque.Enabled = False
            Me.cboCheque.Location = New System.Drawing.Point(496, 74)
            Me.cboCheque.Name = "cboCheque"
            Me.cboCheque.Size = New System.Drawing.Size(216, 21)
            Me.cboCheque.TabIndex = 9
            '
            'rbtEfectivo
            '
            Me.rbtEfectivo.Enabled = False
            Me.rbtEfectivo.Location = New System.Drawing.Point(333, 76)
            Me.rbtEfectivo.Name = "rbtEfectivo"
            Me.rbtEfectivo.Size = New System.Drawing.Size(68, 22)
            Me.rbtEfectivo.TabIndex = 7
            Me.rbtEfectivo.Text = "Efectivo"
            '
            'rbtCheque
            '
            Me.rbtCheque.Checked = True
            Me.rbtCheque.Enabled = False
            Me.rbtCheque.Location = New System.Drawing.Point(418, 72)
            Me.rbtCheque.Name = "rbtCheque"
            Me.rbtCheque.Size = New System.Drawing.Size(72, 30)
            Me.rbtCheque.TabIndex = 8
            Me.rbtCheque.TabStop = True
            Me.rbtCheque.Text = "Cheque o Cupón"
            '
            'txtValor
            '
            Me.txtValor.Enabled = False
            Me.txtValor.Location = New System.Drawing.Point(224, 71)
            Me.txtValor.Name = "txtValor"
            Me.txtValor.Size = New System.Drawing.Size(100, 20)
            Me.txtValor.TabIndex = 6
            Me.txtValor.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'Label3
            '
            Me.Label3.Location = New System.Drawing.Point(168, 74)
            Me.Label3.Name = "Label3"
            Me.Label3.Size = New System.Drawing.Size(48, 21)
            Me.Label3.TabIndex = 29
            Me.Label3.Text = "Valor"
            '
            'txtSaldo
            '
            Me.txtSaldo.Enabled = False
            Me.txtSaldo.Location = New System.Drawing.Point(64, 71)
            Me.txtSaldo.Name = "txtSaldo"
            Me.txtSaldo.Size = New System.Drawing.Size(100, 20)
            Me.txtSaldo.TabIndex = 28
            Me.txtSaldo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'Label2
            '
            Me.Label2.Location = New System.Drawing.Point(5, 74)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(53, 21)
            Me.Label2.TabIndex = 27
            Me.Label2.Text = "Saldo"
            '
            'cboCaja
            '
            Me.cboCaja.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboCaja.Enabled = False
            Me.cboCaja.Location = New System.Drawing.Point(399, 45)
            Me.cboCaja.Name = "cboCaja"
            Me.cboCaja.Size = New System.Drawing.Size(313, 21)
            Me.cboCaja.TabIndex = 5
            '
            'Label1
            '
            Me.Label1.Location = New System.Drawing.Point(330, 48)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(63, 15)
            Me.Label1.TabIndex = 26
            Me.Label1.Text = "Cuenta"
            '
            'txtTasa
            '
            Me.txtTasa.Enabled = False
            Me.txtTasa.Location = New System.Drawing.Point(224, 45)
            Me.txtTasa.Name = "txtTasa"
            Me.txtTasa.Size = New System.Drawing.Size(100, 20)
            Me.txtTasa.TabIndex = 4
            Me.txtTasa.Text = "0"
            Me.txtTasa.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'trm
            '
            Me.trm.Location = New System.Drawing.Point(172, 45)
            Me.trm.Name = "trm"
            Me.trm.Size = New System.Drawing.Size(46, 21)
            Me.trm.TabIndex = 23
            Me.trm.Text = "TRM"
            '
            'dtpFecha
            '
            Me.dtpFecha.CustomFormat = "dd/MM/yyyy"
            Me.dtpFecha.Enabled = False
            Me.dtpFecha.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpFecha.Location = New System.Drawing.Point(64, 45)
            Me.dtpFecha.Name = "dtpFecha"
            Me.dtpFecha.Size = New System.Drawing.Size(104, 20)
            Me.dtpFecha.TabIndex = 3
            '
            'Label9
            '
            Me.Label9.Location = New System.Drawing.Point(5, 48)
            Me.Label9.Name = "Label9"
            Me.Label9.Size = New System.Drawing.Size(53, 21)
            Me.Label9.TabIndex = 21
            Me.Label9.Text = "Fecha"
            '
            'lblThird
            '
            Me.lblThird.AutoSize = True
            Me.lblThird.Location = New System.Drawing.Point(321, 22)
            Me.lblThird.Name = "lblThird"
            Me.lblThird.Size = New System.Drawing.Size(0, 13)
            Me.lblThird.TabIndex = 20
            '
            'cmdFindThird
            '
            Me.cmdFindThird.Enabled = False
            Me.cmdFindThird.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdFindThird.Location = New System.Drawing.Point(290, 17)
            Me.cmdFindThird.Name = "cmdFindThird"
            Me.cmdFindThird.Size = New System.Drawing.Size(24, 22)
            Me.cmdFindThird.TabIndex = 2
            Me.cmdFindThird.Text = "..."
            '
            'txtThirdParty
            '
            Me.txtThirdParty.Enabled = False
            Me.txtThirdParty.Location = New System.Drawing.Point(64, 19)
            Me.txtThirdParty.Name = "txtThirdParty"
            Me.txtThirdParty.Size = New System.Drawing.Size(226, 20)
            Me.txtThirdParty.TabIndex = 1
            '
            'Label11
            '
            Me.Label11.Location = New System.Drawing.Point(5, 20)
            Me.Label11.Name = "Label11"
            Me.Label11.Size = New System.Drawing.Size(52, 21)
            Me.Label11.TabIndex = 17
            Me.Label11.Text = "Tercero"
            '
            'frmPagoTercero
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.tabListDetail)
            Me.Name = "frmPagoTercero"
            Me.Size = New System.Drawing.Size(752, 457)
            Me.Controls.SetChildIndex(Me.tabListDetail, 0)
            Me.tabListDetail.ResumeLayout(False)
            Me.TabList.ResumeLayout(False)
            CType(Me.grdList, System.ComponentModel.ISupportInitialize).EndInit()
            Me.TabDetalle.ResumeLayout(False)
            CType(Me.grdMovDocument, System.ComponentModel.ISupportInitialize).EndInit()
            Me.GroupBox2.ResumeLayout(False)
            Me.GroupBox2.PerformLayout()
            CType(Me.grdFactura, System.ComponentModel.ISupportInitialize).EndInit()
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

#End Region

        Public Property EsTesoreria As Boolean
            Get
                Return blnTesoreria
            End Get
            Set(value As Boolean)
                blnTesoreria = value
            End Set
        End Property

        Private Sub frmPagoTercero_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            'frmPrim = Me.ParentForm
            m_bCodeEvent = False

            ' traer cuentas
            Dim objTreasury As New TreasuryAccounts.clsTreasuryAccounts

            Try
                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.AgencyBranchID = gintTravelAgencyBranchID

                ' con el 7 tomo todas
                dsCuenta = objTreasury.GetCuentaXt(7, True)

                If IsNothing(dsCuenta) = False Then
                    If dsCuenta.Tables(0).Rows.Count > 0 Then
                        ' cboAccountNumber.Items.Clear()
                        RemoveHandler cboCaja.SelectedIndexChanged, AddressOf cboCaja_SelectedIndexChanged

                        Me.cboCaja.DataSource = dsCuenta.Tables(0)
                        Me.cboCaja.DisplayMember = "cuenta"
                        Me.cboCaja.ValueMember = "llave"

                        AddHandler cboCaja.SelectedIndexChanged, AddressOf cboCaja_SelectedIndexChanged
                    Else
                        MessageBox.Show("¡No hay cuentas bancarias creadas!")
                    End If
                End If
            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objTreasury = Nothing
            End Try

            Dim oo As Object
            Dim ii As System.EventArgs
            dtpFecha_ValueChanged(oo, ii)

            cboCaja_SelectedIndexChanged(oo, ii)

            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)

            Call gTlbSaveToolBarState(Me.Name)

            ' fecha de cierre
            objDatabase = New DataBaseCompV2.clsDbOperation
            objDatabase.UDLFile = gstrBackOfficeUDLName
            objDateOfClosing = New CountableMovement.clDateOfClosing
            objDateOfClosing.udlFile = gstrBackOfficeUDLName
            objDateOfClosing.CompanyID = gintCompanyID

            Dim intDay As Integer
            Dim intMonth As Integer
            Dim intYear As Integer
            objDateOfClosing.Load()
            intDay = objDateOfClosing.Day
            intMonth = objDateOfClosing.Month
            intYear = objDateOfClosing.Year
            objDateOfClosing = Nothing

            Dim datInitial As New Date(intYear, intMonth, intDay)
            datInitial = DateAdd(DateInterval.Day, 1, datInitial)
            datInitial1 = datInitial

            If Me.blnTesoreria Then
                Me.grdFactura.Visible = False
                Me.grdMovDocument.Visible = True
                Me.cmdFactura.Visible = False
                Me.Text = "Egresos de Tesorería"
                Me.Label7.Visible = False
                Me.txtTotFactura.Visible = False
            Else
                Me.grdFactura.Visible = True
                Me.grdMovDocument.Visible = False
                Me.cmdFactura.Visible = True
                Me.txtValor.Enabled = False
                Me.Text = "Pagos a Terceros"
            End If

            Me.txtCheckNumber.Top = Me.cboCheque.Top

            'Se agrega validación permiso de anulación egreso
            Dim oMnuItem As MenuItem
            Dim oItem As Object ' o    Dim oItem As clsUser.stPermission

            For Each oItem In gcolPermission
                If oItem.code = 257 Then
                    blnEgresoAnula = True
                    Exit For
                End If
            Next

            Me.dtpFecha.Value = Date.Now
            Me.dtpFecha.MaxDate = New Date(Now.Year, Now.Month, Now.Day, 23, 59, 59, 999)
            Me.dtpFecha.ShowUpDown = True
        End Sub

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                    Call gFirstitem(Me.grdList)
                Case 1 'Anterior
                    Call gPrevItem(Me.grdList)
                Case 2 'Siguiente
                    Call gNextItem(Me.grdList, mintRowCount)
                Case 3 'Ultimo
                    Call gLastItem(Me.grdList, mintRowCount)
                Case 4 'Buscar
                    Call Search()
                Case 5 'Nuevo
                    Call NewDocument()
                Case 6 'Editar
                    Dim oo As Object
                    Dim ii As System.EventArgs
                    tabListDetail_Click(oo, ii)
                Case 7 'Grabar
                    SaveDocument()
                Case 8 'Deshacer
                    NoEdition()
                    Me.tabListDetail.SelectedTab = Me.TabList
                Case 9 'Eliminar
                    DeleteDocument()
                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub

        Private Sub DeleteDocument()
            Try
                If blnEgresoAnula = False Then
                    MessageBox.Show("No tiene permiso para anular egresos",
                               "Egresos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If

                If Me.grdList.VisibleRowCount > 0 Then
                    Dim au As Date
                    au = Me.grdList.Item(Me.grdList.CurrentCell.RowNumber, 0)
                End If
            Catch ex As Exception
                Exit Sub
            End Try
            Dim datFecha As Date
            datFecha = Me.grdList.Item(Me.grdList.CurrentCell.RowNumber, 0)

            ' aqui tambien ver el caso de anulacion de egreso
            If Me.grdList.VisibleRowCount > 0 Then 'And _
                If Me.grdList.Item(Me.grdList.CurrentCell.RowNumber, 9) > 2 Then

                    Dim datFechaHoy As New Date(Now.Year, Now.Month, Now.Day)

                    datFecha = Me.grdList.Item(Me.grdList.CurrentCell.RowNumber, 0)

                    If DateDiff(DateInterval.Day, datFecha, datFechaHoy) > 0 Then
                        If blnTesoreria = False Then
                            MessageBox.Show("No se puede anular egreso de fecha anterior",
                                "CXP", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Else
                            MessageBox.Show("No se puede anular egreso de fecha anterior",
                                          "Egresos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        End If
                        Exit Sub
                    End If
                End If

                If Me.grdList.Item(Me.grdList.CurrentCell.RowNumber, 5) = "Anulado" Then
                    MessageBox.Show("Documento anulado",
                        "Egresos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If

                If datFecha < datInitial1 Then
                    MsgBox("¡Ya se realizó el cierre Contable no se puede anular el egreso!")
                    Exit Sub
                End If
                If Not Me.VerifyIfClosedCancellation(Me.grdList.Item(Me.grdList.CurrentCell.RowNumber, 10)) Then
                    MsgBox("¡Ya se realizó el cierre de caja para esta cuenta!")
                    Exit Sub
                End If
                If MessageBox.Show("Desea anular el egreso " &
                    Me.grdList.Item(Me.grdList.CurrentCell.RowNumber, 1),
                    "Egresos", MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning) = DialogResult.No Then
                    Exit Sub
                End If

                If mDepositSupplier() = True Then
                    MessageBox.Show("Egreso aplicado en factura de proveedor ",
                                    "Egresos", MessageBoxButtons.OK,
                                     MessageBoxIcon.Warning)
                    Exit Sub
                End If

                ''''''''''''''
                Dim blnAnulaCheque As Boolean
                Dim dsEdicion1 As DataSet
                Dim objCxP As New Tesoreria.clsNewCxP1
                objCxP.udlFile = gstrBackOfficeUDLName
                objCxP.Busqueda = Me.grdList.Item(Me.grdList.CurrentCell.RowNumber, 8)
                Dim dsEdicion As New DataSet
                objCxP.LoadPago()
                dsEdicion1 = objCxP.Pagos

                If dsEdicion1.Tables(0).Rows.Count > 0 Then

                    If dsEdicion1.Tables(0).Rows(0).Item("CheckNumber") <> 0 Then

                        If MessageBox.Show("Desea anular el cheque " &
                            dsEdicion1.Tables(0).Rows(0).Item("CheckNumber"),
                            "Egresos", MessageBoxButtons.YesNo,
                            MessageBoxIcon.Warning) = DialogResult.Yes Then

                            blnAnulaCheque = True
                        End If
                    End If
                End If

                objCxP = Nothing

                ' en SaveAnulation (formulario de anulacion esta el codigo
                Dim objCxP1 As New Tesoreria.clsNewCxP1

                objCxP1.udlFile = gstrBackOfficeUDLName
                objCxP1.AnulaCheque = blnAnulaCheque
                objCxP1.Egreso = Me.grdList.Item(Me.grdList.CurrentCell.RowNumber, 8)
                objCxP1.AnulaPago(gstrUsuario, CStr(Me.grdList.Item(Me.grdList.CurrentCell.RowNumber, 1)))
                Me.grdList.Item(Me.grdList.CurrentCell.RowNumber, 5) = "Anulado"
            End If
        End Sub

        Private Function ClosingContable(ByVal dtDate As DateTime) As Boolean
            Dim objDateOfClosing As CountableMovement.clDateOfClosing
            Dim datClosingDate As DateTime

            objDateOfClosing = New CountableMovement.clDateOfClosing
            objDateOfClosing.udlFile = gstrBackOfficeUDLName
            objDateOfClosing.CompanyID = gintCompanyID

            Try
                objDateOfClosing.Load()
                datClosingDate = New Date(objDateOfClosing.Year, objDateOfClosing.Month, objDateOfClosing.Day)
                If DateDiff(DateInterval.Day, datClosingDate, dtDate) <= 0 Then
                    Return False
                Else
                    Return True
                End If
            Catch ex As Exception
                MessageBox.Show("Imposible traer fecha de Cierre", "Facturacion", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Finally
                objDateOfClosing = Nothing
            End Try
        End Function

        Private Function mDepositSupplier() As Boolean
            Dim objDatabase1 As New DataBaseCompV2.clsDbOperation
            Dim objParameter As SqlClient.SqlParameter

            objDatabase1.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase1.SPName = "sp_IsDeposit"

            objParameters = New Collection
            objDatabase1.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
            AddParameter("@intEgreso", DbType.Int32, Me.grdList.Item(Me.grdList.CurrentCell.RowNumber, 8), ParameterDirection.Input)
            AddParameter("@isDeposit", DbType.Int32, 0, ParameterDirection.Output)

            If objDatabase1.ExecuteSP(objParameters) Then
                objParameter = objParameters.Item(objParameters.Count)
                If objParameter.Value = 0 Then
                    Return False
                Else
                    Return True
                End If
            Else
                Throw New System.Exception(objDatabase1.ErrorNumber.ToString +
                    " " + objDatabase1.ErrorDescription)
            End If
        End Function

        Private Sub Edition()
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
            Call gTlbSaveToolBarState(Me.Name)

            Me.txtThirdParty.Enabled = True
            Me.cmdFindThird.Enabled = True
            Me.dtpFecha.Enabled = True
            Me.txtTasa.Enabled = True
            Me.cboCaja.Enabled = True

            If Me.blnTesoreria Then
                Me.txtValor.Enabled = True
            Else
                Me.txtValor.Enabled = False
            End If

            'Me.rbtEfectivo.Enabled = True
            'Me.rbtCheque.Enabled = True
            'Me.cboCheque.Enabled = True
            Me.dtpFechaCheque.Enabled = True
            Me.txtBeneficiario.Enabled = True
            Me.txtObservacion.Enabled = True
            Me.cmdFactura.Enabled = True
            Me.cmdContabiliza.Enabled = True


        End Sub

        Private Sub NoEdition()
            If mintRowCount > 0 Then

                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            Else
                gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
                gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
                gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
                gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
                gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            End If

            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

            Call gTlbSaveToolBarState(Me.Name)

            Me.txtThirdParty.Enabled = False
            Me.cmdFindThird.Enabled = False
            Me.dtpFecha.Enabled = False
            Me.txtTasa.Enabled = False
            Me.cboCaja.Enabled = False
            Me.txtValor.Enabled = False
            Me.rbtEfectivo.Enabled = False
            Me.rbtCheque.Enabled = False
            Me.cboCheque.Enabled = False
            Me.dtpFechaCheque.Enabled = False
            Me.txtBeneficiario.Enabled = False
            Me.txtObservacion.Enabled = False
            Me.cmdFactura.Enabled = False
            Me.cmdContabiliza.Enabled = False
            Me.grdMovDocument.Enabled = False
        End Sub

        Private Sub NumeraciónManual(ByRef bolCancel As Boolean, ByRef strNumero As String)
            strNumero = "Error"
            bolCancel = False
            'verificamos si la numeración es manual
            Dim blnNumeroManual As Boolean

            ' validamos si el consecutivo es el número del cheque
            If dsCuenta.Tables(0).Rows(cboCaja.SelectedIndex).Item("bitConseCheque") = True _
                And Me.rbtCheque.Checked Then

                strNumero = Me.cboCheque.Text

            ElseIf dsCuenta.Tables(0).Rows(cboCaja.SelectedIndex).Item("bitConseCheque") = True _
                And Me.rbtCheque.Checked = False Then
                MessageBox.Show("No se puede generar un egreso en efectivo, por que la cuenta tiene que el cheque es el mismo numero del egreso", "Egreso", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                bolCancel = True
                Exit Sub
            Else

                Dim objAccountingDocuments As New AccountingDocuments.clsConsecutiveOfDocuments

                objAccountingDocuments.UdlFileName = gstrBackOfficeUDLName
                objAccountingDocuments.TravelAgencyBranchID = gintTravelAgencyBranchID
                objAccountingDocuments.AccountingDocumentID = 5   '(Egreso)
                objAccountingDocuments.TravelAgencyBranchID = gintTravelAgencyBranchID

                Try

                    objAccountingDocuments.Load()
                    blnNumeroManual = objAccountingDocuments.Manual

                    If blnNumeroManual Then



                        Dim message, title, defaultValue As String

                        message = "Ingrese el número del Egreso"
                        title = "Número"
                        defaultValue = ""
                        strNumero = InputBox(message, title, defaultValue)
                        If strNumero = "" Then
                            bolCancel = True
                            Exit Sub
                        End If

                    End If

                Catch ex As Exception

                    MessageBox.Show("Imposible validar el documento", "Egreso", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub

                End Try

            End If      ' fin del consecutivo del cheque


            ' es del cheque
            If blnNumeroManual = False And strNumero <> "" Then

                If Len(strNumero) = 0 Or Len(strNumero) > 10 Then
                    MsgBox("Número de Egreso no válido" & Chr(13) & "Mín 1 caracter, Máx 10")
                    strNumero = "Error"
                    Exit Sub
                End If


                Dim objDatabase As New DataBaseCompV2.clsDbOperation
                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objDatabase.SPName = "sp_getNumeroCta"
                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
                objParameters = New Collection

                AddParameter("@intTravelAgencyBranchID", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)
                AddParameter("@strNumero", DbType.String, strNumero, ParameterDirection.Input)
                AddParameter("@intDocumento", DbType.Int32, 5, ParameterDirection.Input)
                AddParameter("@blbEncontro", DbType.Byte, 0, ParameterDirection.InputOutput)
                AddParameter("@BankID", DbType.Int32, ReturnBankID(Me.cboCaja.SelectedValue), ParameterDirection.Input)
                AddParameter("@AccountNumber", DbType.String, ReturnAccountNumber(Me.cboCaja.Text), ParameterDirection.Input)

                If objDatabase.ExecuteSP(objParameters) Then

                    Dim intEsta As Integer

                    intEsta = objParameters.Item(4).value()

                    If intEsta = 1 Then

                        MessageBox.Show("El número del egreso ya existe",
                            "CXP", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        strNumero = "Error"

                        Exit Sub
                    End If
                End If
            End If

            ' validaciones
            If blnNumeroManual Then

                If Not IsNumeric(strNumero) Then  'que sea numerico
                    MsgBox("El número del egreso no puede contener caracteres")
                    strNumero = "Error"
                    Exit Sub
                End If

                If Len(strNumero) = 0 Or Len(strNumero) > 10 Then
                    MsgBox("Número de Egreso no válido" & Chr(13) & "Mín 1 caracter, Máx 10")
                    strNumero = "Error"

                    Exit Sub
                End If

                Dim objDatabase As New DataBaseCompV2.clsDbOperation
                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objDatabase.SPName = "sp_getNumero"
                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
                objParameters = New Collection

                AddParameter("@intTravelAgencyBranchID", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)
                AddParameter("@strNumero", DbType.String, strNumero, ParameterDirection.Input)
                AddParameter("@intDocumento", DbType.Int32, 5, ParameterDirection.Input)
                AddParameter("@blbEncontro", DbType.Byte, 0, ParameterDirection.InputOutput)

                If objDatabase.ExecuteSP(objParameters) Then

                    Dim intEsta As Integer

                    intEsta = objParameters.Item(4).value()

                    If intEsta = 1 Then

                        MessageBox.Show("El número del egreso ya existe",
                            "CXP", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        strNumero = "Error"

                        Exit Sub

                    End If

                End If

                'objTreasury.DocumentNumber = Val(strNumero)

            ElseIf dsCuenta.Tables(0).Rows(cboCaja.SelectedIndex).Item("bitConseCheque") = True _
                And Me.rbtCheque.Checked Then
                strNumero = Me.cboCheque.Text
            Else
                strNumero = ""
            End If
        End Sub

        Private Sub SaveDocument()
            If rbtCheque.Checked And Me.cboCheque.SelectedIndex = -1 Then
                MsgBox("Seleccione un número de cheque o cupón", MsgBoxStyle.Critical, Me.Text)
                Exit Sub
            End If

            Me.Accountnumber = ReturnAccountNumber(Me.cboCaja.Text)
            If Not VerifyIfClosed() Then
                MsgBox("¡Ya se realizó el cierre de caja para esta cuenta!")
                'MsgBox("Esta intentando emitir un Egreso en la fecha: " & Me.dtpFecha.Text & " pero ya se realizó el cierre de caja para esta cuenta en la fecha: " & Me.ObtainDateofClosed)
            Else

                If Me.dtpFecha.Value < datInitial1 Then
                    MsgBox("¡Ya se realizó el cierre Contable no se puede hacer el pago con esa fecha!")
                    Exit Sub
                End If

                If Me.lblCoin.Text <> dsCuenta.Tables(0).Rows(cboCaja.SelectedIndex).Item("CoinIATACode") Then
                    MessageBox.Show("Debe Selecionar una Cuenta en Moneda " + Me.lblCoin.Text, "Pago Facturas Proveedor", MessageBoxButtons.OK)
                    Exit Sub
                End If

                If Me.blnTesoreria = False Then
                    If Me.dsCartera.Tables.Count = 0 Then
                        MessageBox.Show("Faltan datos",
                           "CXP", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        Exit Sub
                    End If

                Else

                    If decTotalAplicado <> Me.txtTotal.Text Then

                        MessageBox.Show("Usted modificó el valor después de contabilizar, cuadre la contabilización",
                           "CXP", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        Exit Sub

                    End If

                End If


                ' aqui no hay contabilidad manual
                If Me.blnTesoreria = False And decTotalAplicadoCruce = decTotalAplicado Then
                Else

                    If Me.dsModMovement Is Nothing Then
                        MessageBox.Show("Faltan datos",
                           "CXP", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        Exit Sub

                    End If


                    ''''''''''''''''''''''''''''''''''''''''''''''''''''''''
                    Try

                        Dim decActu As Decimal
                        Dim decActu1 As Decimal
                        decActu1 = 0
                        Dim decActu2 As Decimal
                        decActu2 = 0

                        Dim row As DataRow
                        For Each row In dsModMovement.CountableMovement.Rows
                            If Not row.RowState = DataRowState.Deleted Then
                                If row.Item("MovementType") = "D" Then
                                    decActu1 += CDec(row.Item("Value"))
                                End If
                                If row.Item("MovementType") = "C" Then
                                    decActu2 += CDec(row.Item("Value"))
                                End If

                            End If
                        Next

                        decActu = decActu1 - decActu2

                        If decTotalAplicadoCruce + decActu <> decTotalAplicado Then

                            MessageBox.Show("Documento descuadrado",
                                "CXP", MessageBoxButtons.OK, MessageBoxIcon.Error)
                            Exit Sub

                        End If

                    Catch ex As Exception
                    End Try

                    ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
                End If


                ' adicionar validaciones de datos antes de guardar
                If Me.blnTesoreria Then

                    If mintThirdID = 0 Or Me.txtTasa.Text = 0 Or
                                  Me.txtValor.Text = 0 Or Me.txtBeneficiario.Text = "" Or
                                  Me.txtObservacion.Text = "" Or
                                  Me.dsModMovement.CountableMovement.Rows.Count = 0 Or
                                  Me.intDiferencia <> 0 Then

                        MessageBox.Show("Faltan datos",
                                        "CXP", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        Exit Sub

                    End If

                Else

                    If decTotalAplicadoCruce = decTotalAplicado Then

                        If mintThirdID = 0 Or Me.txtTasa.Text = 0 Or
                            Me.txtBeneficiario.Text = "" Or
                            Me.txtObservacion.Text = "" Or
                            Me.dsCartera.Tables(0).Rows.Count = 0 Or
                            Me.intDiferencia <> 0 Then
                            'Me.dsModMovement.CountableMovement.Rows.Count = 0 Or _


                            MessageBox.Show("Faltan datos",
                                "CXP", MessageBoxButtons.OK, MessageBoxIcon.Error)
                            Exit Sub

                        End If


                    Else

                        If mintThirdID = 0 Or Me.txtTasa.Text = 0 Or
                            Me.txtValor.Text = 0 Or Me.txtBeneficiario.Text = "" Or
                            Me.txtObservacion.Text = "" Or
                            Me.dsCartera.Tables(0).Rows.Count = 0 Or
                            Me.dsModMovement.CountableMovement.Rows.Count = 0 Or
                            Me.intDiferencia <> 0 Then

                            MessageBox.Show("Faltan datos",
                                            "CXP", MessageBoxButtons.OK, MessageBoxIcon.Error)
                            Exit Sub

                        End If

                    End If



                End If


                Dim strNumeroMan As String
                Dim bolCancelMan As Boolean
                NumeraciónManual(bolCancelMan, strNumeroMan)
                If bolCancelMan Then
                    Exit Sub
                End If
                While strNumeroMan = "Error" And bolCancelMan = False
                    NumeraciónManual(bolCancelMan, strNumeroMan)
                    If bolCancelMan Then
                        Exit Sub
                    End If
                End While

                If strNumeroMan = "Error" Then

                    MessageBox.Show("Problemas con su consecutivo manual",
                        "CXP", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Exit Sub

                End If

                Dim objCxP As New Tesoreria.clsNewCxP1
                objCxP.udlFile = gstrBackOfficeUDLName

                objCxP.NumeroEgreso = strNumeroMan
                objCxP.ThirdPartyID = mintThirdID
                objCxP.InitialDate = Me.dtpFecha.Value
                objCxP.TRM = Me.txtTasa.Text
                objCxP.Cuenta = ReturnAccountNumber(Me.cboCaja.Text)
                objCxP.BankId = ReturnBankID(Me.cboCaja.SelectedValue)
                objCxP.Valor = Me.txtValor.Text

                If Me.rbtEfectivo.Checked Then
                    objCxP.Efectivo = 1
                Else
                    objCxP.Efectivo = 0
                End If

                objCxP.ChequeId = Me.cboCheque.SelectedValue
                objCxP.FinalDate = Me.dtpFechaCheque.Value
                objCxP.Beneficiario = Me.txtBeneficiario.Text
                objCxP.Observacion = Me.txtObservacion.Text
                objCxP.Pagos = Me.dsCartera
                objCxP.Contab = Me.dsModMovement
                objCxP.AgencyBranchID = gintTravelAgencyBranchID
                objCxP.Usuario = gstrUsuario

                Dim strResul As String
                If Me.blnTesoreria Then

                    '''''
                    If CType(txtSaldo.Text, Decimal) - CType(txtValor.Text, Decimal) < 0 Then   ' AARENAS 20070105 Se valida que no sea una cuenta de ahorros
                        ' TODO: Esta validación puede ser necesaria para otros tipos de cuenta
                        If (Integer.Parse(dsCuenta.Tables(0).Rows(cboCaja.SelectedIndex).Item("BankAccountTypeID")) = 1) Then
                            MessageBox.Show("No puede generar un egreso mayor al saldo actual ya que es una cuenta de ahorros.", "CXP", MessageBoxButtons.OK, MessageBoxIcon.Error)
                            Exit Sub
                        ElseIf (Integer.Parse(dsCuenta.Tables(0).Rows(cboCaja.SelectedIndex).Item("BankAccountTypeID")) <> 2) And (Integer.Parse(dsCuenta.Tables(0).Rows(cboCaja.SelectedIndex).Item("BankAccountTypeID")) <> 6) Then
                            MessageBox.Show("No puede generar un egreso mayor al saldo en este tipo de cuenta.", "CXP", MessageBoxButtons.OK, MessageBoxIcon.Error)
                            Exit Sub
                        End If
                    End If

                    '''''

                    Try
                        strResul = objCxP.SaveEgreso()
                    Catch ex As Exception
                        Dim Value() As String = ex.Message.Split(vbNewLine)
                        strResul = "ERROR"
                        MessageBox.Show(Value(0))
                    End Try

                    If strResul <> "ERROR" Then
                        '' Se adiciona para que grabe en el Log de auditoria

                        Dim objAuditoria As New LogAuditoria.clsLog
                        objAuditoria.UdlFileName = gstrBackOfficeUDLName
                        objAuditoria.DocumentValue = Trim(strResul)
                        objAuditoria.TypeCode = 106
                        objAuditoria.User = gstrUsuario
                        objAuditoria.Save()
                        MessageBox.Show("Egreso generado No." & Trim(strResul),
                            "Tesorería", MessageBoxButtons.OK, MessageBoxIcon.Information)


                    End If

                Else

                    Me.cmdCruce.Visible = False
                    objCxP.Cruce = Me.dsCruce
                    strResul = objCxP.Save()
                    If strResul <> "ERROR" Then

                        '' Se adiciona para que grabe en el Log de auditoria
                        Dim objAuditoria As New LogAuditoria.clsLog
                        objAuditoria.UdlFileName = gstrBackOfficeUDLName
                        objAuditoria.DocumentValue = Trim(strResul)
                        objAuditoria.TypeCode = 106
                        objAuditoria.User = gstrUsuario
                        objAuditoria.Save()

                        MessageBox.Show("Egreso generado No." & Trim(strResul),
                            "CXP", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    End If


                End If

                NoEdition()
                Me.tabListDetail.SelectedTab = Me.TabList

                Dim objCxP1 As New Tesoreria.clsNewCxP1
                objCxP1.udlFile = gstrBackOfficeUDLName
                objCxP1.AgencyBranchID = gintTravelAgencyBranchID
                objCxP1.AccountingDocumentID = 5
                objCxP1.Busqueda = 1

                Try

                    objCxP1.Search()
                    dsList = objCxP1.Pagos

                    Me.grdList.DataSource = dsList.Tables(0)
                    Me.grdList.TableStyles(0).MappingName = dsList.Tables(0).TableName
                    Me.grdList.TableStyles(0).GridColumnStyles(0).MappingName = "Fecha"
                    Me.grdList.TableStyles(0).GridColumnStyles(1).MappingName = "DocumentNumber"
                    Me.grdList.TableStyles(0).GridColumnStyles(2).MappingName = "Banco"
                    Me.grdList.TableStyles(0).GridColumnStyles(3).MappingName = "AccountNumber"
                    Me.grdList.TableStyles(0).GridColumnStyles(4).MappingName = "Amount"
                    Me.grdList.TableStyles(0).GridColumnStyles(5).MappingName = "State"
                    Me.grdList.TableStyles(0).GridColumnStyles(6).MappingName = "Observation"
                    Me.grdList.TableStyles(0).GridColumnStyles(7).MappingName = "BankId"
                    Me.grdList.TableStyles(0).GridColumnStyles(8).MappingName = "Id"
                    Me.grdList.TableStyles(0).GridColumnStyles(9).MappingName = "BankAccountTypeID"
                    Me.grdList.TableStyles(0).GridColumnStyles(10).MappingName = "TreasuryAccountsID"
                    mintRowCount = dsList.Tables(0).Rows.Count - 1
                Catch ex As Exception

                    MsgBox("Error " & ex.Message)

                End Try
                objCxP1 = Nothing
            End If
        End Sub

        Private Sub tabListDetail_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles tabListDetail.Click
            If Me.txtThirdParty.Enabled Then
                Exit Sub
            End If

            ' solo visualización detalle, poner que la grilla tenga registro
            If Me.tabListDetail.SelectedTab.Name = "TabDetalle" And
                Me.grdList.VisibleRowCount > 0 Then


                gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
                gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
                gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
                gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)

                Dim objCxP As New Tesoreria.clsNewCxP1
                objCxP.udlFile = gstrBackOfficeUDLName

                Dim workRow() As DataRow
                workRow = dsList.Tables(0).Select("Id='" &
                   Me.grdList.Item(Me.grdList.CurrentCell.RowNumber, 8) &
                   "'")
                objCxP.Busqueda = workRow(0).Item("Id")
                workRow = Nothing
                'objCxP.Busqueda = Me.grdList.Item(Me.grdList.CurrentCell.RowNumber, 8)

                Dim dsEdicion As New DataSet
                objCxP.LoadPago()
                dsEdicion = objCxP.Pagos

                If dsEdicion.Tables(0).Rows.Count > 0 Then

                    Me.txtThirdParty.Text = dsEdicion.Tables(0).Rows(0).Item("nit")
                    Me.lblThird.Text = dsEdicion.Tables(0).Rows(0).Item("tercero")
                    Me.dtpFecha.Value = dsEdicion.Tables(0).Rows(0).Item("IssueDate")
                    Me.txtTasa.Text = dsEdicion.Tables(0).Rows(0).Item("TRM")
                    Me.txtTasa.Text = Format(Val(Me.txtTasa.Text), "###,###,###.00")
                    '''Me.cboCaja.SelectedValue = dsEdicion.Tables(0).Rows(0).Item("llave")
                    '''Me.cboCaja.SelectedValue = dsEdicion.Tables(0).Rows(0).Item("llave")
                    Me.txtValor.Text = dsEdicion.Tables(0).Rows(0).Item("Amount")
                    Me.txtValor.Text = Format(Val(Me.txtValor.Text), "###,###,###.00")
                    Me.txtCheckNumber.Text = dsEdicion.Tables(0).Rows(0).Item("CheckNumber")
                    If Me.txtCheckNumber.Text = 0 Then Me.txtCheckNumber.Text = ""
                    Me.txtCheckNumber.Visible = Not Me.txtThirdParty.Enabled
                    'Me.cboCheque.SelectedText = dsEdicion.Tables(0).Rows(0).Item("CheckNumber")
                    Me.txtBeneficiario.Text = dsEdicion.Tables(0).Rows(0).Item("Beneficiary")
                    Me.txtObservacion.Text = dsEdicion.Tables(0).Rows(0).Item("Observation")
                    Me.cboCheque.Enabled = False

                End If

            End If

            If blnTesoreria Then
                If Me.dsModMovement Is Nothing Then
                Else
                    Me.dsModMovement.CountableMovement.Rows.Clear()
                End If

            Else
                If Me.dsCartera Is Nothing Then
                Else
                    Try
                        Me.dsCartera.Tables(0).Rows.Clear()
                    Catch ex As Exception
                    End Try
                End If

            End If

            If Me.grdList.VisibleRowCount > 0 And
            Me.tabListDetail.SelectedTab.Name = "TabList" Then

                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)

            End If

        End Sub

        Private Sub cmdCruce_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdCruce.Click
            Dim objfrmCru As frmCruce
            objfrmCru = New frmCruce
            objfrmCru.decPago = decTotalAplicado
            objfrmCru.dsCruce = Me.dsCruce
            objfrmCru.ShowDialog()
            Me.dsCruce = objfrmCru.dsCruce
            TotalAplicado1()
        End Sub

        Private Sub TotalAplicado1()
            TotalAplicado()

            decTotalAplicadoCruce = 0
            Dim row As DataRow
            For Each row In Me.dsCruce.Tables(0).Rows
                If Not row.RowState = DataRowState.Deleted Then
                    decTotalAplicadoCruce += CDec(row.Item("Aplicado"))
                End If
            Next

            'decTotalAplicado = decTotalAplicado - decTotalAplicadoCruce

            Me.txtValor.Text = decTotalAplicado - decTotalAplicadoCruce
            Me.txtTotFactura.Text = decTotalAplicado - decTotalAplicadoCruce
            Me.txtTotFactura.Text = Format(Val(Me.txtTotFactura.Text), "###,###,###.00")

        End Sub

        Private Sub cmdFactura_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdFactura.Click
            Dim objfrmPag As frmPagFactura
            objfrmPag = New frmPagFactura

            Try

                If dsCarteraXaplicar Is Nothing Then
                    'If dsCartera.Tables.Count = 0 Then

                    Dim objCxP As New Tesoreria.clsNewCxP1
                    objCxP.udlFile = gstrBackOfficeUDLName
                    objCxP.AgencyBranchID = gintTravelAgencyBranchID
                    objCxP.ThirdPartyID = mintThirdID
                    objCxP.Moneda = Me.lblCoin.Text
                    objCxP.CarteraProveedor()
                    dsCarteraXaplicar = objCxP.Pagos
                    objfrmPag.dsCartera = dsCarteraXaplicar

                Else

                    If grdFactura.CurrentCell.RowNumber = 0 And
                        Me.grdFactura.VisibleRowCount = 1 Then

                        Dim objCxP As New Tesoreria.clsNewCxP1
                        objCxP.udlFile = gstrBackOfficeUDLName
                        objCxP.AgencyBranchID = gintTravelAgencyBranchID
                        objCxP.ThirdPartyID = mintThirdID
                        objCxP.Moneda = Me.lblCoin.Text
                        objCxP.CarteraProveedor()
                        dsCarteraXaplicar = objCxP.Pagos
                        objfrmPag.dsCartera = dsCarteraXaplicar

                    End If

                    objfrmPag.dsCartera = dsCarteraXaplicar
                    objfrmPag.dsAplicado = dsCartera

                End If


                If objfrmPag.dsCartera.Tables(0).Rows.Count > 0 Then

                    objfrmPag.strProveedor = Me.lblThird.Text
                    objfrmPag.strMoneda = Me.lblCoin.Text
                    objfrmPag.ShowDialog()

                    dsCarteraXaplicar = objfrmPag.dsCartera
                    dsCartera = objfrmPag.dsAplicado

                    TotalAplicado()

                    Me.grdFactura.DataSource = dsCartera.Tables(0)
                    Me.grdFactura.TableStyles(0).MappingName = dsCartera.Tables(0).TableName
                    Me.grdFactura.TableStyles(0).GridColumnStyles(0).MappingName = "InvoiceNumber"
                    Me.grdFactura.TableStyles(0).GridColumnStyles(1).MappingName = "BalanceValue"
                    Me.grdFactura.TableStyles(0).GridColumnStyles(2).MappingName = "ValorAplicado"
                    Me.grdFactura.TableStyles(0).GridColumnStyles(3).MappingName = "BalanceId"
                    Me.grdFactura.TableStyles(0).GridColumnStyles(4).MappingName = "InvoiceId"

                    '''''''''''''''''''''''''''''''''''''''
                    Dim objCxP1 As New Tesoreria.clsNewCxP1
                    objCxP1.udlFile = gstrBackOfficeUDLName
                    objCxP1.ThirdPartyID = mintThirdID
                    objCxP1.Moneda = Me.lblCoin.Text
                    If objCxP1.BuscaCruce() Then

                        If MessageBox.Show("El proveedor tiene cartera por pagar, desea cruzarla ?",
                             "CXP", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then

                            dsCruce = objCxP1.Cruce
                            Me.cmdCruce.Visible = True
                            cmdCruce_Click(sender, e)

                        End If

                    End If
                    '''''''''''''''''''''''''''''''''

                Else

                    MessageBox.Show("Este proveedor no tiene facturas pendiente de pago",
                        "CXP", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Me.txtThirdParty.Focus()

                End If

            Catch ex As Exception

                MessageBox.Show("Error " & ex.Message,
                    "CXP", MessageBoxButtons.OK, MessageBoxIcon.Error)

            End Try

        End Sub

        Private Sub TotalAplicado()
            decTotalAplicado = 0
            Dim row As DataRow
            For Each row In dsCartera.Tables(0).Rows
                If Not row.RowState = DataRowState.Deleted Then
                    decTotalAplicado += CDec(row.Item("ValorAplicado"))
                End If
            Next

            Me.txtValor.Text = decTotalAplicado
            ' ver si este va así
            Me.txtTotFactura.Text = decTotalAplicado
            Me.txtTotFactura.Text = Format(Val(Me.txtTotFactura.Text), "###,###,###.00")

        End Sub

        Private Sub NewDocument()
            If Me.dsCartera.Tables.Count <> 0 Then
                Me.dsCartera.Tables(0).Rows.Clear()
            End If

            If Me.dsModMovement Is Nothing Then
            Else
                Me.dsModMovement.CountableMovement.Rows.Clear()
            End If

            If Me.dsCruce Is Nothing Then
            Else
                Me.dsCruce.Tables(0).Rows.Clear()
            End If


            dsCarteraXaplicar = Nothing

            Dim oo As Object
            Dim ii As System.EventArgs
            cboCaja_SelectedIndexChanged(oo, ii)

            Edition()
            Me.txtThirdParty.Text = ""
            Me.cmdFindThird.Text = ""

            Try
                Me.cboCaja.SelectedIndex = 0
            Catch ex As Exception

                MessageBox.Show("No existen cuentas ni cajas en la sucursal",
                    "CXP", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub

            End Try


            decTotalAplicado = 0
            decTotalAplicadoCruce = 0
            intDiferencia = 0
            Me.dtpFecha.Value = Now
            Me.txtTotFactura.Text = "0.00"
            Me.txtValor.Text = "0.00"
            'Me.rbtCheque.Checked = True
            'Me.cboCheque.SelectedIndex = 0
            Me.txtBeneficiario.Text = ""
            Me.txtObservacion.Text = ""

            Me.tabListDetail.SelectedTab = Me.TabDetalle
            Me.txtThirdParty.Focus()
            Me.txtCheckNumber.Visible = False

        End Sub

        Private Sub LoadCheque()
            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            objParameters = New Collection

            AddParameter("@intAgencyBranchID", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)

            AddParameter("@strAccountNumber", DbType.String,
                ReturnAccountNumber(Me.cboCaja.Text), ParameterDirection.Input)

            AddParameter("@intBankID", DbType.Int32, ReturnBankID(Me.cboCaja.SelectedValue), ParameterDirection.Input)
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.SPName = "SP_ListChecksToIssue"

            If objDatabase.ExecuteSP(objParameters) Then

                dsCheques = objDatabase.Dataset

                RemoveHandler cboCheque.SelectedIndexChanged, AddressOf cboCheque_SelectedIndexChanged
                Me.cboCheque.DataSource = dsCheques.Tables(0)
                Me.cboCheque.DisplayMember = "CheckNumber"
                Me.cboCheque.ValueMember = "ID"
                AddHandler cboCheque.SelectedIndexChanged, AddressOf cboCheque_SelectedIndexChanged

            Else

                MsgBox("Error " &
                       objDatabase.ErrorNumber.ToString &
                       objDatabase.ErrorDescription)

            End If

            objDatabase = Nothing

        End Sub

        Private Sub cboCaja_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboCaja.SelectedIndexChanged

            If dsCuenta.Tables(0).Rows(cboCaja.SelectedIndex).Item("BankAccountTypeId") = 2 Then

                Me.rbtEfectivo.Enabled = False
                Me.rbtCheque.Enabled = True
                Me.rbtCheque.Checked = True
            ElseIf dsCuenta.Tables(0).Rows(cboCaja.SelectedIndex).Item("BankAccountTypeId") = 3 Or dsCuenta.Tables(0).Rows(cboCaja.SelectedIndex).Item("BankAccountTypeId") = 4 Or dsCuenta.Tables(0).Rows(cboCaja.SelectedIndex).Item("BankAccountTypeId") = 6 Then
                Me.rbtEfectivo.Enabled = True
                Me.rbtEfectivo.Checked = True
                Me.rbtCheque.Checked = False
                Me.rbtCheque.Enabled = False
            Else
                Me.rbtEfectivo.Enabled = True
                Me.rbtEfectivo.Checked = True
                Me.rbtCheque.Checked = False
                Me.rbtCheque.Enabled = False
            End If

            If Me.rbtCheque.Checked Then
                Me.cboCheque.Enabled = True
                Me.LoadCheque()
            Else
                Me.cboCheque.Enabled = False
            End If

            If Len(Me.lblCoin.Text) = 0 Then
                ' moneda de la cuenta
                Me.lblCoin.Text = dsCuenta.Tables(0).Rows(cboCaja.SelectedIndex).Item("CoinIATACode")
            ElseIf Me.lblCoin.Text <> dsCuenta.Tables(0).Rows(cboCaja.SelectedIndex).Item("CoinIATACode") And
                   Me.blnTesoreria = False And
                   Not IsNothing(Me.grdFactura.DataSource) Then
                If Me.grdFactura.DataSource.Rows.Count > 0 Then
                    MessageBox.Show("Debe Selecionar una Cuenta en Moneda " + Me.lblCoin.Text, "Pago Facturas Proveedor", MessageBoxButtons.OK)
                Else
                    Me.lblCoin.Text = dsCuenta.Tables(0).Rows(cboCaja.SelectedIndex).Item("CoinIATACode")
                End If
            ElseIf Me.lblCoin.Text <> dsCuenta.Tables(0).Rows(cboCaja.SelectedIndex).Item("CoinIATACode") And
                 Me.blnTesoreria = True And
                 Not IsNothing(Me.grdMovDocument.DataSource) Then
                If Me.grdMovDocument.DataSource.Rows.Count > 0 Then
                    MessageBox.Show("Debe Selecionar una Cuenta en Moneda " + Me.lblCoin.Text, "Egresos", MessageBoxButtons.OK)
                Else
                    Me.lblCoin.Text = dsCuenta.Tables(0).Rows(cboCaja.SelectedIndex).Item("CoinIATACode")
                End If
            Else
                Me.lblCoin.Text = dsCuenta.Tables(0).Rows(cboCaja.SelectedIndex).Item("CoinIATACode")
            End If
            ' saldo de la cuenta
            Me.txtSaldo.Text = dsCuenta.Tables(0).Rows(cboCaja.SelectedIndex).Item("Balance")
        End Sub

        Private Sub dtpFecha_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dtpFecha.ValueChanged
            If Me.dtpFecha.Value < datInitial Then
                MessageBox.Show("La fecha debe ser mayor al cierre",
                    "CXP", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Me.dtpFecha.Focus()
            Else
                'tasa
                Dim decTasa As Decimal = 0
                Dim objDatabase1 As New DataBaseCompV2.clsDbOperation
                objDatabase1.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objDatabase1.SPName = "sp_GetSDailyTRM"
                objParameters = New Collection
                objDatabase1.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
                AddParameter("@intTravelAgencyBranchId", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)
                AddParameter("@strCoinIATACode", DbType.String, "USD", ParameterDirection.Input)
                AddParameter("@datFecha", DbType.Date, Me.dtpFecha.Value, ParameterDirection.Input)
                AddParameter("@decVal", DbType.Decimal, decTasa, ParameterDirection.InputOutput)
                objParameters.Item(4).Precision = 18
                objParameters.Item(4).Scale = 3

                If objDatabase1.ExecuteSP(objParameters) Then

                    Me.txtTasa.Text = objParameters.Item(4).Value
                    Me.txtTasa.Text = Format(CDec(Me.txtTasa.Text), "###,###.00")

                Else

                    Throw New System.Exception(objDatabase1.ErrorNumber.ToString +
                        " " + objDatabase1.ErrorDescription)

                End If
            End If
        End Sub

        Function ReturnBankID(ByVal strString As String) As String
            Dim intPos As Integer
            Dim intLen As Integer
            Dim strBankID As String
            intPos = InStr(strString, "-")
            strBankID = Mid(strString, 1, intPos - 1)
            Return strBankID
        End Function

        Function ReturnAccountNumber(ByVal strString As String) As String
            Dim intPos As Integer
            Dim intLen As Integer
            Dim strBankID As String
            intLen = Len(strString)
            intPos = InStr(strString, "-")
            strBankID = Mid(strString, intPos + 1, intLen - intPos)
            Return strBankID
        End Function

        Private Sub Search()
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)


            Dim objBusca As New frmBuscaPagoTercero
            Dim blnSearchOK As Boolean = False

            Me.tabListDetail.SelectedTab = Me.TabList

            If Me.blnTesoreria Then
                objBusca.AccountingDocumentID = 19  ' esto indica 19 y 5
            Else
                objBusca.AccountingDocumentID = 5
            End If

            objBusca.ShowDialog()

            dsList = objBusca.dsEgreso
            blnSearchOK = objBusca.SearchOk

            If dsList.Tables(0).Rows.Count > 0 Then

                Me.grdList.DataSource = dsList.Tables(0)
                Me.grdList.TableStyles(0).MappingName = dsList.Tables(0).TableName

                Me.grdList.TableStyles(0).GridColumnStyles(0).MappingName = "Fecha"
                Me.grdList.TableStyles(0).GridColumnStyles(1).MappingName = "DocumentNumber"
                Me.grdList.TableStyles(0).GridColumnStyles(2).MappingName = "Banco"
                Me.grdList.TableStyles(0).GridColumnStyles(3).MappingName = "AccountNumber"
                Me.grdList.TableStyles(0).GridColumnStyles(4).MappingName = "Amount"
                Me.grdList.TableStyles(0).GridColumnStyles(5).MappingName = "State"
                Me.grdList.TableStyles(0).GridColumnStyles(6).MappingName = "Observation"
                Me.grdList.TableStyles(0).GridColumnStyles(7).MappingName = "BankId"
                Me.grdList.TableStyles(0).GridColumnStyles(8).MappingName = "Id"
                Me.grdList.TableStyles(0).GridColumnStyles(9).MappingName = "BankAccountTypeID"
                Me.grdList.TableStyles(0).GridColumnStyles(10).MappingName = "TreasuryAccountsID"


                mintRowCount = dsList.Tables(0).Rows.Count - 1

            End If
            objBusca = Nothing

            If dsList.Tables(0).Rows.Count > 0 Then

                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)

            End If

        End Sub

        Private Sub cmdFindThird_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdFindThird.Click
            mobjThridParty = New ThirdParties.clsThirdParties

            Dim objfrmSearchT As frmCustomerSearchc
            objfrmSearchT = New frmCustomerSearchc
            objfrmSearchT.objThirdParty = mobjThridParty
            objfrmSearchT.ThirdPartyTypeID = 0
            objfrmSearchT.ShowDialog()

            If mobjThridParty.DocumentNumber <> Nothing Then

                Me.txtThirdParty.Text = mobjThridParty.DocumentNumber
                Me.lblThird.Text = IIf(mobjThridParty.DocumentTypeID <> 4, mobjThridParty.LastName & " " &
                mobjThridParty.FirstName, mobjThridParty.FirstName)
                mintThirdID = mobjThridParty.ID
                Me.txtBeneficiario.Text = IIf(mobjThridParty.DocumentTypeID <> 4, mobjThridParty.LastName & " " &
                mobjThridParty.FirstName, mobjThridParty.FirstName)

            Else

                MsgBox("Debe seleccionar un tercero")
                Me.txtThirdParty.Focus()

            End If

            mobjThridParty = Nothing
            objfrmSearchT = Nothing

        End Sub

        Private Sub txtThirdParty_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtThirdParty.Leave
            Dim dsclient As DataSet
            mobjThridParty = New ThirdParties.clsThirdParties
            mobjThridParty.UdlFileName = gstrBackOfficeUDLName
            mobjThridParty.DocumentNumber = Me.txtThirdParty.Text
            mobjThridParty.FirstName = "%"
            mobjThridParty.LastName = "%"
            mobjThridParty.TravelAgencyBranchID = gintTravelAgencyBranchID

            dsclient = mobjThridParty.List()

            If dsclient.Tables(0).Rows.Count = 0 Then   ' no existe el nit

                Dim oo As Object
                Dim ii As System.EventArgs
                cmdFindThird_Click(oo, ii)

            Else

                Me.lblThird.Text = IIf(dsclient.Tables(0).Rows(0).Item("DocumentTypeId") <> 4, dsclient.Tables(0).Rows(0).Item("LastName") & " " &
                            dsclient.Tables(0).Rows(0).Item("FirstName"), dsclient.Tables(0).Rows(0).Item("FirstName"))
                mintThirdID = dsclient.Tables(0).Rows(0).Item("ID")

                Me.txtBeneficiario.Text = IIf(dsclient.Tables(0).Rows(0).Item("DocumentTypeId") <> 4, dsclient.Tables(0).Rows(0).Item("LastName") & " " &
                            dsclient.Tables(0).Rows(0).Item("FirstName"), dsclient.Tables(0).Rows(0).Item("FirstName"))

            End If

            dsclient = Nothing
            mobjThridParty = Nothing

        End Sub

        Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
            Dim oParam = New SqlClient.SqlParameter
            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)
        End Function

        Private Sub txtSaldo_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSaldo.TextChanged
            If Me.txtSaldo.Text.Length > 0 Then
                Try
                    Me.txtSaldo.Text = Format(CDec(txtSaldo.Text), "###,###,###.00")
                Catch ex As Exception
                    Me.txtSaldo.Text = 0
                    Me.txtSaldo.Focus()
                End Try
            End If
        End Sub

        Private Sub txtValor_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtValor.TextChanged
            If Me.txtValor.Text.Length > 0 Then

                Try
                    Format(CDec(Me.txtValor.Text), "###,###,###.00")

                    If Me.blnTesoreria Then
                        decTotalAplicado = Me.txtValor.Text
                        Me.txtTotal.Text = decTotalAplicado

                    End If

                Catch ex As Exception
                    Me.txtValor.Text = 0
                    Me.txtValor.Focus()
                End Try
            End If
        End Sub

        Private Sub txtValor_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtValor.GotFocus
            Me.txtValor.SelectAll()
        End Sub

        Private Sub rbtEfectivo_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rbtEfectivo.CheckedChanged
            If Me.rbtEfectivo.Checked Then
                Me.cboCheque.Enabled = False
            Else
                Me.cboCheque.Enabled = True
            End If
        End Sub

        Private Sub txtTasa_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtTasa.TextChanged
            If Me.txtTasa.Text.Length > 0 Then

                Try
                    Format(CDec(Me.txtTasa.Text), " ###,###.00")
                Catch ex As Exception
                    Me.txtTasa.Text = 0
                    Me.txtTasa.Focus()
                End Try
            End If
        End Sub

        Private Sub txtTasa_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtTasa.GotFocus
            Me.txtTasa.SelectAll()
        End Sub

        Private Sub txtValor_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtValor.LostFocus
            Me.txtValor.Text = Format(CDec(Me.txtValor.Text), "###,###,###.00")
        End Sub

        Private Sub txtTasa_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtTasa.LostFocus
            Me.txtTasa.Text = Format(CDec(Me.txtTasa.Text), "###,###.00")
        End Sub

        Private Sub cmdContabiliza_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdContabiliza.Click
            Dim objfrmCon As frmContabCXP
            objfrmCon = New frmContabCXP
            objfrmCon.fecDoc = Me.dtpFecha.Value

            If Me.blnTesoreria Then
                'objfrmCon.origen = 2

                If decTotalAplicado = 0 Or Me.txtValor.Text = 0 Then
                    MessageBox.Show("Digite el valor del documento",
                        "CXP", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Me.txtValor.Focus()
                    Exit Sub
                Else
                    Me.txtValor.Enabled = False
                End If
            End If

            If dsModMovement Is Nothing Then
                dsModMovement = New CountableMovement.dsCountableMovement

                If Me.blnTesoreria Then
                    Me.grdMovDocument.DataSource = dsModMovement.CountableMovement
                    Me.grdMovDocument.TableStyles(0).MappingName = dsModMovement.CountableMovement.TableName
                    Me.grdMovDocument.TableStyles(0).GridColumnStyles(0).MappingName = "Date"
                    Me.grdMovDocument.TableStyles(0).GridColumnStyles(1).MappingName = "AccountClass"
                    Me.grdMovDocument.TableStyles(0).GridColumnStyles(2).MappingName = "AccountGroup"
                    Me.grdMovDocument.TableStyles(0).GridColumnStyles(3).MappingName = "AccountGreater"
                    Me.grdMovDocument.TableStyles(0).GridColumnStyles(4).MappingName = "SubAccount"
                    Me.grdMovDocument.TableStyles(0).GridColumnStyles(5).MappingName = "AuxiliarAccount"
                    Me.grdMovDocument.TableStyles(0).GridColumnStyles(6).MappingName = "MovementType"
                    Me.grdMovDocument.TableStyles(0).GridColumnStyles(7).MappingName = "Value"
                    Me.grdMovDocument.TableStyles(0).GridColumnStyles(8).MappingName = "Base"
                    Me.grdMovDocument.TableStyles(0).GridColumnStyles(9).MappingName = "Detail"
                End If
            End If

            objfrmCon.strNit = Me.txtThirdParty.Text
            objfrmCon.strTercero = Me.lblThird.Text
            objfrmCon.mintThirdID = mintThirdID
            objfrmCon.decPago = decTotalAplicado - decTotalAplicadoCruce
            objfrmCon.dsModMovement = Me.dsModMovement
            objfrmCon.blnObligarDebito = True
            objfrmCon.ShowDialog()

            Me.intDiferencia = objfrmCon.diferencia
            If Me.intDiferencia <> 0 Then
                If Me.blnTesoreria And Me.intDiferencia <> 0 Then
                    If MessageBox.Show("El valor total del egreso difiere de la contabilización" & Chr(13) &
                                       "Desea se ajuste el valor del egreso de acuerdo a los movimientos contables", "Egresos", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                        decTotalAplicado = decTotalAplicado - Me.intDiferencia
                        Me.txtValor.Text = decTotalAplicado
                        Me.intDiferencia = 0
                    End If
                Else
                    MessageBox.Show("Contabilización descuadrada",
                        "CXP", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If

                If Me.blnTesoreria = False Then
                    MessageBox.Show("Contabilización descuadrada",
                        "CXP", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            End If

            Me.dsModMovement = objfrmCon.dsModMovement
        End Sub

        Private Sub cmdPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdPrint.Click
            Dim DocumentId As String
            Try

                DocumentId = CStr(grdList.Item(grdList.CurrentCell.RowNumber, 8))
            Catch ex As Exception
                Exit Sub
            End Try

            Dim mintDocumentNumber As String

            If Not IsNothing(grdList.CurrentCell) Then
                Call FillFinalDN()

                Try
                    mintDocumentNumber = grdList.Item(grdList.CurrentCell.RowNumber, 1)

                    Dim intBankID As Integer
                    intBankID = grdList.Item(grdList.CurrentCell.RowNumber, 7)

                    Dim strBankAccount As String = CStr(grdList.Item(grdList.CurrentCell.RowNumber, 3))
                    Dim decValue As Decimal = CDec(grdList.Item(grdList.CurrentCell.RowNumber, 4))

                    Dim objForm As New frmPrintOutcome
                    objForm.DocumentId = DocumentId
                    objForm.DocumentNumber = mintDocumentNumber
                    objForm.AccountNumber = strBankAccount
                    objForm.Value = decValue
                    objForm.BankID = intBankID
                    objForm.EnableOnlyPdf = True
                    objForm.ReportType = 1
                    objForm.StartPosition = FormStartPosition.CenterParent
                    objForm.ShowDialog()

                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)

                    Call gTlbSaveToolBarState(Me.Name)


                Catch ex As Exception
                    MsgBox("Error al imprimir el documento" & ex.ToString)
                End Try
            End If
        End Sub

        Private Function VerifyIfClosed() As Boolean
            Dim objTreasury As New Treasury.clsClosing
            Try
                Dim intID As Integer
                Dim intIdexfOfSelectedItem As DataRowView = Me.cboCaja.SelectedItem
                With objTreasury
                    .UdlFileName = gstrBackOfficeUDLName
                    .AgencyBranchID = gintTravelAgencyBranchID
                    .AccountNumber = Me.Accountnumber
                    .DateIssue = Me.dtpFecha.Value
                    intID = CInt(intIdexfOfSelectedItem.Item("TreasuryAccountsID"))
                    .TreasuryAccountsID = intID
                End With
                Return objTreasury.VerifyIFClosedNew()
            Catch ex As Exception
                MsgBox(ex.ToString)
                Return True
            Finally
                objTreasury = Nothing
            End Try
        End Function

        Private Function VerifyIfClosedCancellation(Optional ByVal TreasuryAccountID As Integer = 0, Optional ByVal Document As String = "", Optional ByVal ThirdParties As Integer = 0) As Boolean
            Dim objTreasury As New Treasury.clsClosing
            Try
                Dim intID As Integer
                Dim intIdexfOfSelectedItem As DataRowView = Me.cboCaja.SelectedItem
                With objTreasury
                    .UdlFileName = gstrBackOfficeUDLName
                    .AgencyBranchID = gintTravelAgencyBranchID
                    .AccountNumber = Me.grdList.Item(Me.grdList.CurrentCell.RowNumber, 3)
                    .DateIssue = Me.grdList.Item(Me.grdList.CurrentCell.RowNumber, 0)
                    If TreasuryAccountID <> 0 Then
                        .TreasuryAccountsID = TreasuryAccountID
                    Else
                        .TreasuryAccountsID = Me.ObtainAccountbyIDNew(Document, ThirdParties)
                    End If

                End With
                Return objTreasury.VerifyIFClosedNew()
            Catch ex As Exception
                MsgBox(ex.ToString)
                Return True
            Finally
                objTreasury = Nothing
            End Try
        End Function

        Private Function ObtainAccountbyIDNew(ByVal Document As String, ByVal ThirdParties As Integer) As Integer
            Dim TreasuryAccountID As Integer
            Dim objTreasury As New Treasury.clsClosing
            Try
                With objTreasury
                    .UdlFileName = gstrBackOfficeUDLName
                    .AgencyBranchID = gintTravelAgencyBranchID
                    .ThirdParty = ThirdParties
                    .DocumentNumber = Document
                End With
                Dim strCuenta As String = ""
                TreasuryAccountID = objTreasury.ObtainAccountbyIDNew(strCuenta)
                Me.Accountnumber = strCuenta
            Catch ex As Exception

            End Try
            Return TreasuryAccountID
        End Function

        Private Function ObtainDateofClosed() As DateTime
            Dim objTreasury As New Treasury.clsClosing
            Try
                With objTreasury
                    .UdlFileName = gstrBackOfficeUDLName
                    .AgencyBranchID = gintTravelAgencyBranchID
                    .AccountNumber = Me.Accountnumber
                    .DateIssue = Me.dtpFecha.Value
                End With
                Return objTreasury.ObtainDateClosed
            Catch ex As Exception
                MsgBox(ex.ToString)
                Return New Date(1900, 1, 1)
            Finally
                objTreasury = Nothing
            End Try
        End Function

        Private Sub FillFinalDN()
            Dim objTreasury As New Treasury.clsRC

            Try
                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.TravelAgencyBranchID = gintTravelAgencyBranchID
                objTreasury.AccountingDocumentID = 5 'Egreso

                mdsDocumentNumber = objTreasury.ListTreasuryDocumentsNumbers

            Catch ex As Exception
                MsgBox("No se pudo cargar el Egreso de caja:" & ex.ToString)
            End Try
        End Sub

        Private Sub cboCheque_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboCheque.SelectedIndexChanged

        End Sub

        Private Sub grdList_Navigate(sender As System.Object, ne As System.Windows.Forms.NavigateEventArgs) Handles grdList.Navigate

        End Sub

        Private Sub GroupBox1_Enter(sender As Object, e As EventArgs) Handles GroupBox1.Enter

        End Sub
    End Class
End Namespace

