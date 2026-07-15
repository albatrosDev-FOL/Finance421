Imports DB_Component_V2
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Imports System
Imports System.Drawing.Printing
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.IO

Namespace NewTreasury
    Public Class frmNotaTesoreria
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
        Private datInitial As Date
        Private datInitial1 As Date
        Private intDiferencia As Integer
        Public dsModMovement As CountableMovement.dsCountableMovement
        Public blnTesoreria As Boolean
        Private mdsDocumentNumber As DataSet    ' para la impresion vieja
        Private dsPago As DataSet
        Private AccountNumber As String
        Private strNumeroNotas As String
        Private mblnAsigno As Boolean
        Friend WithEvents cmdPrint As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents TabPrintView As System.Windows.Forms.TabPage
        Private WithEvents PrintViewer As CrystalDecisions.Windows.Forms.CrystalReportViewer
        Friend WithEvents btnExportar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents imgListToolBar As System.Windows.Forms.ImageList
        Friend WithEvents ButtonSendPrinter As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents DataGridTextBoxColumn4 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents CachedrptUniviajes1 As BackOffice.CachedrptUniviajes
        Friend WithEvents Panel2 As System.Windows.Forms.Panel
        Friend WithEvents Panel1 As System.Windows.Forms.Panel
        Private mblnEsTesoreria As Boolean

        Public Property EsTesoreria() As Boolean
            Get
                Return mblnEsTesoreria
            End Get
            Set(ByVal Value As Boolean)
                mblnEsTesoreria = Value
            End Set
        End Property

        Public Property Tesoreria() As Boolean
            Get
                Return blnTesoreria
            End Get
            Set(ByVal Value As Boolean)
                blnTesoreria = Value
            End Set
        End Property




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
        Friend WithEvents lblThird As IntegraMenuUserC.uscLabel
        Friend WithEvents cmdFindThird As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtThirdParty As System.Windows.Forms.TextBox
        Friend WithEvents Label11 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label9 As IntegraMenuUserC.uscLabel
        Friend WithEvents trm As IntegraMenuUserC.uscLabel
        Friend WithEvents txtTasa As System.Windows.Forms.TextBox
        Friend WithEvents cboCaja As System.Windows.Forms.ComboBox
        Friend WithEvents Label1 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label2 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtSaldo As System.Windows.Forms.TextBox
        Friend WithEvents Label3 As IntegraMenuUserC.uscLabel
        Friend WithEvents dtpFecha As System.Windows.Forms.DateTimePicker
        Friend WithEvents txtValor As System.Windows.Forms.TextBox
        Friend WithEvents Label6 As IntegraMenuUserC.uscLabel
        Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents cmdContabiliza As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents Label8 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtTotal As System.Windows.Forms.TextBox
        Friend WithEvents lblCoin As IntegraMenuUserC.uscLabel
        Friend WithEvents txtObservacion As System.Windows.Forms.TextBox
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
        Friend WithEvents Label4 As IntegraMenuUserC.uscLabel
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents cboFormaPago As System.Windows.Forms.ComboBox
        Friend WithEvents txtValorFP As System.Windows.Forms.TextBox
        Friend WithEvents Label5 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtCheque As System.Windows.Forms.TextBox
        Friend WithEvents txtVoucher As System.Windows.Forms.TextBox
        Friend WithEvents cmdQuitaPago As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdAddPago As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents grdForPago As System.Windows.Forms.DataGrid
        Friend WithEvents DataGridTableStyle2 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents lblNumero As IntegraMenuUserC.uscLabel
        Friend WithEvents lblVoucher As IntegraMenuUserC.uscLabel
        Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox

        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.components = New System.ComponentModel.Container()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmNotaTesoreria))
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
            Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn()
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
            Me.lblCoin = New IntegraMenuUserC.uscLabel()
            Me.txtTotal = New System.Windows.Forms.TextBox()
            Me.Label8 = New IntegraMenuUserC.uscLabel()
            Me.cmdContabiliza = New IntegraMenuUserC.uscIntegraBoton()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.txtObservacion = New System.Windows.Forms.TextBox()
            Me.Label6 = New IntegraMenuUserC.uscLabel()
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
            Me.GroupBox3 = New System.Windows.Forms.GroupBox()
            Me.grdForPago = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle2 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.cmdQuitaPago = New IntegraMenuUserC.uscIntegraBoton()
            Me.lblNumero = New IntegraMenuUserC.uscLabel()
            Me.txtCheque = New System.Windows.Forms.TextBox()
            Me.Label4 = New IntegraMenuUserC.uscLabel()
            Me.txtVoucher = New System.Windows.Forms.TextBox()
            Me.cboFormaPago = New System.Windows.Forms.ComboBox()
            Me.lblVoucher = New IntegraMenuUserC.uscLabel()
            Me.cmdAddPago = New IntegraMenuUserC.uscIntegraBoton()
            Me.Label5 = New IntegraMenuUserC.uscLabel()
            Me.txtValorFP = New System.Windows.Forms.TextBox()
            Me.TabPrintView = New System.Windows.Forms.TabPage()
            Me.ButtonSendPrinter = New IntegraMenuUserC.uscIntegraBoton()
            Me.imgListToolBar = New System.Windows.Forms.ImageList(Me.components)
            Me.btnExportar = New IntegraMenuUserC.uscIntegraBoton()
            Me.PrintViewer = New CrystalDecisions.Windows.Forms.CrystalReportViewer()
            Me.CachedrptUniviajes1 = New BackOffice.CachedrptUniviajes()
            Me.Panel1 = New System.Windows.Forms.Panel()
            Me.Panel2 = New System.Windows.Forms.Panel()
            Me.tabListDetail.SuspendLayout()
            Me.TabList.SuspendLayout()
            CType(Me.grdList, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.TabDetalle.SuspendLayout()
            CType(Me.grdMovDocument, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.GroupBox2.SuspendLayout()
            Me.GroupBox1.SuspendLayout()
            Me.GroupBox3.SuspendLayout()
            CType(Me.grdForPago, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.TabPrintView.SuspendLayout()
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
            Me.tabListDetail.Controls.Add(Me.TabPrintView)
            Me.tabListDetail.Dock = System.Windows.Forms.DockStyle.Fill
            Me.tabListDetail.Location = New System.Drawing.Point(0, 59)
            Me.tabListDetail.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.tabListDetail.Name = "tabListDetail"
            Me.tabListDetail.SelectedIndex = 0
            Me.tabListDetail.Size = New System.Drawing.Size(1516, 807)
            Me.tabListDetail.TabIndex = 0
            '
            'TabList
            '
            Me.TabList.Controls.Add(Me.grdList)
            Me.TabList.Controls.Add(Me.cmdPrint)
            Me.TabList.Location = New System.Drawing.Point(4, 26)
            Me.TabList.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.TabList.Name = "TabList"
            Me.TabList.Size = New System.Drawing.Size(1508, 777)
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
            Me.grdList.Location = New System.Drawing.Point(4, 4)
            Me.grdList.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.grdList.Name = "grdList"
            Me.grdList.Size = New System.Drawing.Size(1497, 726)
            Me.grdList.TabIndex = 5
            Me.grdList.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle3})
            '
            'DataGridTableStyle3
            '
            Me.DataGridTableStyle3.DataGrid = Me.grdList
            Me.DataGridTableStyle3.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn16, Me.DataGridTextBoxColumn17, Me.DataGridTextBoxColumn18, Me.DataGridTextBoxColumn19, Me.DataGridTextBoxColumn20, Me.DataGridTextBoxColumn21, Me.DataGridTextBoxColumn22, Me.DataGridTextBoxColumn23, Me.DataGridTextBoxColumn24, Me.DataGridTextBoxColumn4})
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
            'DataGridTextBoxColumn4
            '
            Me.DataGridTextBoxColumn4.Format = ""
            Me.DataGridTextBoxColumn4.FormatInfo = Nothing
            Me.DataGridTextBoxColumn4.HeaderText = "ThId"
            Me.DataGridTextBoxColumn4.Width = 0
            '
            'cmdPrint
            '
            Me.cmdPrint.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.cmdPrint.Image = CType(resources.GetObject("cmdPrint.Image"), System.Drawing.Image)
            Me.cmdPrint.Location = New System.Drawing.Point(1459, 739)
            Me.cmdPrint.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.cmdPrint.Name = "cmdPrint"
            Me.cmdPrint.Size = New System.Drawing.Size(43, 31)
            Me.cmdPrint.TabIndex = 6
            '
            'TabDetalle
            '
            Me.TabDetalle.Controls.Add(Me.grdMovDocument)
            Me.TabDetalle.Controls.Add(Me.GroupBox2)
            Me.TabDetalle.Controls.Add(Me.GroupBox1)
            Me.TabDetalle.Location = New System.Drawing.Point(4, 26)
            Me.TabDetalle.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.TabDetalle.Name = "TabDetalle"
            Me.TabDetalle.Size = New System.Drawing.Size(1508, 777)
            Me.TabDetalle.TabIndex = 1
            Me.TabDetalle.Text = "Detalle"
            '
            'grdMovDocument
            '
            Me.grdMovDocument.DataMember = ""
            Me.grdMovDocument.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdMovDocument.Location = New System.Drawing.Point(11, 303)
            Me.grdMovDocument.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.grdMovDocument.Name = "grdMovDocument"
            Me.grdMovDocument.Size = New System.Drawing.Size(1061, 126)
            Me.grdMovDocument.TabIndex = 20
            Me.grdMovDocument.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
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
            Me.DataGridTextBoxColumn13.Format = " ###,###,###.##"
            Me.DataGridTextBoxColumn13.FormatInfo = Nothing
            Me.DataGridTextBoxColumn13.HeaderText = "Valor"
            Me.DataGridTextBoxColumn13.Width = 75
            '
            'DataGridTextBoxColumn14
            '
            Me.DataGridTextBoxColumn14.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn14.Format = " ###,###,###.##"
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
            Me.GroupBox2.Controls.Add(Me.lblCoin)
            Me.GroupBox2.Controls.Add(Me.txtTotal)
            Me.GroupBox2.Controls.Add(Me.Label8)
            Me.GroupBox2.Controls.Add(Me.cmdContabiliza)
            Me.GroupBox2.Location = New System.Drawing.Point(11, 439)
            Me.GroupBox2.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.GroupBox2.Name = "GroupBox2"
            Me.GroupBox2.Padding = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.GroupBox2.Size = New System.Drawing.Size(1061, 63)
            Me.GroupBox2.TabIndex = 19
            Me.GroupBox2.TabStop = False
            '
            'lblCoin
            '
            Me.lblCoin.AutoSize = True
            Me.lblCoin.Location = New System.Drawing.Point(995, 29)
            Me.lblCoin.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblCoin.Name = "lblCoin"
            Me.lblCoin.Size = New System.Drawing.Size(0, 17)
            Me.lblCoin.TabIndex = 15
            '
            'txtTotal
            '
            Me.txtTotal.Enabled = False
            Me.txtTotal.Location = New System.Drawing.Point(823, 25)
            Me.txtTotal.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtTotal.Name = "txtTotal"
            Me.txtTotal.Size = New System.Drawing.Size(148, 23)
            Me.txtTotal.TabIndex = 5
            Me.txtTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'Label8
            '
            Me.Label8.AutoSize = True
            Me.Label8.Location = New System.Drawing.Point(759, 27)
            Me.Label8.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label8.Name = "Label8"
            Me.Label8.Size = New System.Drawing.Size(40, 17)
            Me.Label8.TabIndex = 3
            Me.Label8.Text = "Total"
            '
            'cmdContabiliza
            '
            Me.cmdContabiliza.Enabled = False
            Me.cmdContabiliza.Location = New System.Drawing.Point(416, 25)
            Me.cmdContabiliza.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.cmdContabiliza.Name = "cmdContabiliza"
            Me.cmdContabiliza.Size = New System.Drawing.Size(149, 30)
            Me.cmdContabiliza.TabIndex = 14
            Me.cmdContabiliza.Text = "Contabilización"
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.txtObservacion)
            Me.GroupBox1.Controls.Add(Me.Label6)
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
            Me.GroupBox1.Controls.Add(Me.GroupBox3)
            Me.GroupBox1.Location = New System.Drawing.Point(11, 10)
            Me.GroupBox1.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Padding = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.GroupBox1.Size = New System.Drawing.Size(1077, 292)
            Me.GroupBox1.TabIndex = 17
            Me.GroupBox1.TabStop = False
            '
            'txtObservacion
            '
            Me.txtObservacion.Enabled = False
            Me.txtObservacion.Location = New System.Drawing.Point(655, 105)
            Me.txtObservacion.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtObservacion.Name = "txtObservacion"
            Me.txtObservacion.Size = New System.Drawing.Size(399, 23)
            Me.txtObservacion.TabIndex = 12
            '
            'Label6
            '
            Me.Label6.AutoSize = True
            Me.Label6.Location = New System.Drawing.Point(500, 109)
            Me.Label6.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label6.Name = "Label6"
            Me.Label6.Size = New System.Drawing.Size(103, 17)
            Me.Label6.TabIndex = 38
            Me.Label6.Text = "Observaciones"
            '
            'txtValor
            '
            Me.txtValor.Enabled = False
            Me.txtValor.Location = New System.Drawing.Point(357, 107)
            Me.txtValor.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtValor.Name = "txtValor"
            Me.txtValor.Size = New System.Drawing.Size(132, 23)
            Me.txtValor.TabIndex = 6
            Me.txtValor.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'Label3
            '
            Me.Label3.AutoSize = True
            Me.Label3.Location = New System.Drawing.Point(277, 109)
            Me.Label3.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label3.Name = "Label3"
            Me.Label3.Size = New System.Drawing.Size(41, 17)
            Me.Label3.TabIndex = 29
            Me.Label3.Text = "Valor"
            '
            'txtSaldo
            '
            Me.txtSaldo.Enabled = False
            Me.txtSaldo.Location = New System.Drawing.Point(132, 109)
            Me.txtSaldo.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtSaldo.Name = "txtSaldo"
            Me.txtSaldo.Size = New System.Drawing.Size(132, 23)
            Me.txtSaldo.TabIndex = 28
            Me.txtSaldo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'Label2
            '
            Me.Label2.AutoSize = True
            Me.Label2.Location = New System.Drawing.Point(11, 110)
            Me.Label2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(44, 17)
            Me.Label2.TabIndex = 27
            Me.Label2.Text = "Saldo"
            '
            'cboCaja
            '
            Me.cboCaja.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboCaja.Enabled = False
            Me.cboCaja.Location = New System.Drawing.Point(615, 61)
            Me.cboCaja.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.cboCaja.Name = "cboCaja"
            Me.cboCaja.Size = New System.Drawing.Size(447, 25)
            Me.cboCaja.TabIndex = 5
            '
            'Label1
            '
            Me.Label1.AutoSize = True
            Me.Label1.Location = New System.Drawing.Point(499, 65)
            Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(53, 17)
            Me.Label1.TabIndex = 26
            Me.Label1.Text = "Cuenta"
            '
            'txtTasa
            '
            Me.txtTasa.Enabled = False
            Me.txtTasa.Location = New System.Drawing.Point(357, 65)
            Me.txtTasa.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtTasa.Name = "txtTasa"
            Me.txtTasa.Size = New System.Drawing.Size(132, 23)
            Me.txtTasa.TabIndex = 4
            Me.txtTasa.Text = "0.00"
            Me.txtTasa.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'trm
            '
            Me.trm.AutoSize = True
            Me.trm.Location = New System.Drawing.Point(277, 65)
            Me.trm.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.trm.Name = "trm"
            Me.trm.Size = New System.Drawing.Size(38, 17)
            Me.trm.TabIndex = 23
            Me.trm.Text = "TRM"
            '
            'dtpFecha
            '
            Me.dtpFecha.CustomFormat = "dd/MM/yyyy"
            Me.dtpFecha.Enabled = False
            Me.dtpFecha.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpFecha.Location = New System.Drawing.Point(132, 65)
            Me.dtpFecha.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.dtpFecha.Name = "dtpFecha"
            Me.dtpFecha.Size = New System.Drawing.Size(137, 23)
            Me.dtpFecha.TabIndex = 3
            '
            'Label9
            '
            Me.Label9.AutoSize = True
            Me.Label9.Location = New System.Drawing.Point(11, 65)
            Me.Label9.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label9.Name = "Label9"
            Me.Label9.Size = New System.Drawing.Size(47, 17)
            Me.Label9.TabIndex = 21
            Me.Label9.Text = "Fecha"
            '
            'lblThird
            '
            Me.lblThird.AutoSize = True
            Me.lblThird.Location = New System.Drawing.Point(324, 27)
            Me.lblThird.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblThird.Name = "lblThird"
            Me.lblThird.Size = New System.Drawing.Size(0, 17)
            Me.lblThird.TabIndex = 20
            '
            'cmdFindThird
            '
            Me.cmdFindThird.Enabled = False
            Me.cmdFindThird.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdFindThird.Location = New System.Drawing.Point(283, 24)
            Me.cmdFindThird.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.cmdFindThird.Name = "cmdFindThird"
            Me.cmdFindThird.Size = New System.Drawing.Size(32, 31)
            Me.cmdFindThird.TabIndex = 2
            Me.cmdFindThird.Text = "..."
            '
            'txtThirdParty
            '
            Me.txtThirdParty.Enabled = False
            Me.txtThirdParty.Location = New System.Drawing.Point(132, 24)
            Me.txtThirdParty.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtThirdParty.Name = "txtThirdParty"
            Me.txtThirdParty.Size = New System.Drawing.Size(132, 23)
            Me.txtThirdParty.TabIndex = 1
            '
            'Label11
            '
            Me.Label11.AutoSize = True
            Me.Label11.Location = New System.Drawing.Point(11, 24)
            Me.Label11.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label11.Name = "Label11"
            Me.Label11.Size = New System.Drawing.Size(58, 17)
            Me.Label11.TabIndex = 17
            Me.Label11.Text = "Tercero"
            '
            'GroupBox3
            '
            Me.GroupBox3.AutoSize = True
            Me.GroupBox3.Controls.Add(Me.grdForPago)
            Me.GroupBox3.Controls.Add(Me.cmdQuitaPago)
            Me.GroupBox3.Controls.Add(Me.lblNumero)
            Me.GroupBox3.Controls.Add(Me.txtCheque)
            Me.GroupBox3.Controls.Add(Me.Label4)
            Me.GroupBox3.Controls.Add(Me.txtVoucher)
            Me.GroupBox3.Controls.Add(Me.cboFormaPago)
            Me.GroupBox3.Controls.Add(Me.lblVoucher)
            Me.GroupBox3.Controls.Add(Me.cmdAddPago)
            Me.GroupBox3.Controls.Add(Me.Label5)
            Me.GroupBox3.Controls.Add(Me.txtValorFP)
            Me.GroupBox3.Location = New System.Drawing.Point(0, 136)
            Me.GroupBox3.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.GroupBox3.Name = "GroupBox3"
            Me.GroupBox3.Padding = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.GroupBox3.Size = New System.Drawing.Size(1063, 165)
            Me.GroupBox3.TabIndex = 50
            Me.GroupBox3.TabStop = False
            '
            'grdForPago
            '
            Me.grdForPago.DataMember = ""
            Me.grdForPago.Enabled = False
            Me.grdForPago.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdForPago.Location = New System.Drawing.Point(643, 12)
            Me.grdForPago.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.grdForPago.Name = "grdForPago"
            Me.grdForPago.Size = New System.Drawing.Size(412, 126)
            Me.grdForPago.TabIndex = 47
            Me.grdForPago.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle2})
            '
            'DataGridTableStyle2
            '
            Me.DataGridTableStyle2.DataGrid = Me.grdForPago
            Me.DataGridTableStyle2.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3})
            Me.DataGridTableStyle2.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn1
            '
            Me.DataGridTextBoxColumn1.Format = ""
            Me.DataGridTextBoxColumn1.FormatInfo = Nothing
            Me.DataGridTextBoxColumn1.HeaderText = "F.Pago"
            Me.DataGridTextBoxColumn1.Width = 75
            '
            'DataGridTextBoxColumn2
            '
            Me.DataGridTextBoxColumn2.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn2.Format = " ###,###,###.00"
            Me.DataGridTextBoxColumn2.FormatInfo = Nothing
            Me.DataGridTextBoxColumn2.HeaderText = "Valor"
            Me.DataGridTextBoxColumn2.Width = 75
            '
            'DataGridTextBoxColumn3
            '
            Me.DataGridTextBoxColumn3.Format = ""
            Me.DataGridTextBoxColumn3.FormatInfo = Nothing
            Me.DataGridTextBoxColumn3.HeaderText = "Número"
            Me.DataGridTextBoxColumn3.Width = 75
            '
            'cmdQuitaPago
            '
            Me.cmdQuitaPago.Enabled = False
            Me.cmdQuitaPago.Location = New System.Drawing.Point(119, 106)
            Me.cmdQuitaPago.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.cmdQuitaPago.Name = "cmdQuitaPago"
            Me.cmdQuitaPago.Size = New System.Drawing.Size(85, 30)
            Me.cmdQuitaPago.TabIndex = 49
            Me.cmdQuitaPago.Text = "Quitar"
            '
            'lblNumero
            '
            Me.lblNumero.AutoSize = True
            Me.lblNumero.Location = New System.Drawing.Point(21, 55)
            Me.lblNumero.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblNumero.Name = "lblNumero"
            Me.lblNumero.Size = New System.Drawing.Size(57, 17)
            Me.lblNumero.TabIndex = 43
            Me.lblNumero.Text = "Cheque"
            '
            'txtCheque
            '
            Me.txtCheque.Enabled = False
            Me.txtCheque.Location = New System.Drawing.Point(181, 48)
            Me.txtCheque.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtCheque.Name = "txtCheque"
            Me.txtCheque.Size = New System.Drawing.Size(137, 23)
            Me.txtCheque.TabIndex = 45
            '
            'Label4
            '
            Me.Label4.AutoSize = True
            Me.Label4.Location = New System.Drawing.Point(21, 21)
            Me.Label4.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label4.Name = "Label4"
            Me.Label4.Size = New System.Drawing.Size(105, 17)
            Me.Label4.TabIndex = 39
            Me.Label4.Text = "Forma de Pago"
            '
            'txtVoucher
            '
            Me.txtVoucher.Enabled = False
            Me.txtVoucher.Location = New System.Drawing.Point(440, 52)
            Me.txtVoucher.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtVoucher.Name = "txtVoucher"
            Me.txtVoucher.Size = New System.Drawing.Size(132, 23)
            Me.txtVoucher.TabIndex = 46
            '
            'cboFormaPago
            '
            Me.cboFormaPago.DropDownWidth = 200
            Me.cboFormaPago.Location = New System.Drawing.Point(181, 18)
            Me.cboFormaPago.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.cboFormaPago.Name = "cboFormaPago"
            Me.cboFormaPago.Size = New System.Drawing.Size(137, 25)
            Me.cboFormaPago.TabIndex = 40
            '
            'lblVoucher
            '
            Me.lblVoucher.AutoSize = True
            Me.lblVoucher.Location = New System.Drawing.Point(327, 52)
            Me.lblVoucher.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblVoucher.Name = "lblVoucher"
            Me.lblVoucher.Size = New System.Drawing.Size(61, 17)
            Me.lblVoucher.TabIndex = 44
            Me.lblVoucher.Text = "Voucher"
            '
            'cmdAddPago
            '
            Me.cmdAddPago.Enabled = False
            Me.cmdAddPago.Location = New System.Drawing.Point(25, 106)
            Me.cmdAddPago.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.cmdAddPago.Name = "cmdAddPago"
            Me.cmdAddPago.Size = New System.Drawing.Size(85, 30)
            Me.cmdAddPago.TabIndex = 48
            Me.cmdAddPago.Text = "Agregar"
            '
            'Label5
            '
            Me.Label5.AutoSize = True
            Me.Label5.Location = New System.Drawing.Point(327, 24)
            Me.Label5.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label5.Name = "Label5"
            Me.Label5.Size = New System.Drawing.Size(41, 17)
            Me.Label5.TabIndex = 42
            Me.Label5.Text = "Valor"
            '
            'txtValorFP
            '
            Me.txtValorFP.Enabled = False
            Me.txtValorFP.Location = New System.Drawing.Point(440, 21)
            Me.txtValorFP.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtValorFP.Name = "txtValorFP"
            Me.txtValorFP.Size = New System.Drawing.Size(132, 23)
            Me.txtValorFP.TabIndex = 41
            Me.txtValorFP.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'TabPrintView
            '
            Me.TabPrintView.Controls.Add(Me.ButtonSendPrinter)
            Me.TabPrintView.Controls.Add(Me.btnExportar)
            Me.TabPrintView.Controls.Add(Me.PrintViewer)
            Me.TabPrintView.Location = New System.Drawing.Point(4, 26)
            Me.TabPrintView.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.TabPrintView.Name = "TabPrintView"
            Me.TabPrintView.Padding = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.TabPrintView.Size = New System.Drawing.Size(1508, 762)
            Me.TabPrintView.TabIndex = 2
            Me.TabPrintView.Text = "Vista de Impresión"
            Me.TabPrintView.UseVisualStyleBackColor = True
            '
            'ButtonSendPrinter
            '
            Me.ButtonSendPrinter.FlatStyle = System.Windows.Forms.FlatStyle.Popup
            Me.ButtonSendPrinter.ImageIndex = 11
            Me.ButtonSendPrinter.ImageList = Me.imgListToolBar
            Me.ButtonSendPrinter.Location = New System.Drawing.Point(456, 8)
            Me.ButtonSendPrinter.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.ButtonSendPrinter.Name = "ButtonSendPrinter"
            Me.ButtonSendPrinter.Size = New System.Drawing.Size(43, 31)
            Me.ButtonSendPrinter.TabIndex = 9
            '
            'imgListToolBar
            '
            Me.imgListToolBar.ImageStream = CType(resources.GetObject("imgListToolBar.ImageStream"), System.Windows.Forms.ImageListStreamer)
            Me.imgListToolBar.TransparentColor = System.Drawing.Color.Transparent
            Me.imgListToolBar.Images.SetKeyName(0, "")
            Me.imgListToolBar.Images.SetKeyName(1, "")
            Me.imgListToolBar.Images.SetKeyName(2, "")
            Me.imgListToolBar.Images.SetKeyName(3, "")
            Me.imgListToolBar.Images.SetKeyName(4, "")
            Me.imgListToolBar.Images.SetKeyName(5, "")
            Me.imgListToolBar.Images.SetKeyName(6, "")
            Me.imgListToolBar.Images.SetKeyName(7, "")
            Me.imgListToolBar.Images.SetKeyName(8, "")
            Me.imgListToolBar.Images.SetKeyName(9, "")
            Me.imgListToolBar.Images.SetKeyName(10, "")
            Me.imgListToolBar.Images.SetKeyName(11, "")
            '
            'btnExportar
            '
            Me.btnExportar.FlatStyle = System.Windows.Forms.FlatStyle.Popup
            Me.btnExportar.Image = CType(resources.GetObject("btnExportar.Image"), System.Drawing.Image)
            Me.btnExportar.Location = New System.Drawing.Point(507, 8)
            Me.btnExportar.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.btnExportar.Name = "btnExportar"
            Me.btnExportar.Size = New System.Drawing.Size(43, 31)
            Me.btnExportar.TabIndex = 8
            '
            'PrintViewer
            '
            Me.PrintViewer.ActiveViewIndex = -1
            Me.PrintViewer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
            Me.PrintViewer.Cursor = System.Windows.Forms.Cursors.Default
            Me.PrintViewer.DisplayBackgroundEdge = False
            Me.PrintViewer.Dock = System.Windows.Forms.DockStyle.Fill
            Me.PrintViewer.Location = New System.Drawing.Point(4, 4)
            Me.PrintViewer.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.PrintViewer.Name = "PrintViewer"
            Me.PrintViewer.SelectionFormula = ""
            Me.PrintViewer.ShowCloseButton = False
            Me.PrintViewer.ShowExportButton = False
            Me.PrintViewer.ShowGroupTreeButton = False
            Me.PrintViewer.ShowPrintButton = False
            Me.PrintViewer.ShowRefreshButton = False
            Me.PrintViewer.Size = New System.Drawing.Size(1500, 754)
            Me.PrintViewer.TabIndex = 6
            Me.PrintViewer.ViewTimeSelectionFormula = ""
            '
            'Panel1
            '
            Me.Panel1.Location = New System.Drawing.Point(0, 0)
            Me.Panel1.Name = "Panel1"
            Me.Panel1.Size = New System.Drawing.Size(200, 100)
            Me.Panel1.TabIndex = 0
            '
            'Panel2
            '
            Me.Panel2.Location = New System.Drawing.Point(0, 0)
            Me.Panel2.Name = "Panel2"
            Me.Panel2.Size = New System.Drawing.Size(200, 100)
            Me.Panel2.TabIndex = 0
            '
            'frmNotaTesoreria
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 17.0!)
            Me.Controls.Add(Me.tabListDetail)
            Me.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.Name = "frmNotaTesoreria"
            Me.Size = New System.Drawing.Size(1516, 866)
            Me.Controls.SetChildIndex(Me.tabListDetail, 0)
            Me.tabListDetail.ResumeLayout(False)
            Me.TabList.ResumeLayout(False)
            CType(Me.grdList, System.ComponentModel.ISupportInitialize).EndInit()
            Me.TabDetalle.ResumeLayout(False)
            CType(Me.grdMovDocument, System.ComponentModel.ISupportInitialize).EndInit()
            Me.GroupBox2.ResumeLayout(False)
            Me.GroupBox2.PerformLayout()
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            Me.GroupBox3.ResumeLayout(False)
            Me.GroupBox3.PerformLayout()
            CType(Me.grdForPago, System.ComponentModel.ISupportInitialize).EndInit()
            Me.TabPrintView.ResumeLayout(False)
            Me.ResumeLayout(False)

        End Sub

#End Region

        Private Sub frmNotaTesoreria_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            'frmPrim = Me.ParentForm

            fill_cboCaja(7, True)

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

            ' usarlo para debitos o creditos
            If Me.blnTesoreria Then
                Me.Text = "Notas Débito de Tesorería"
            Else
                Me.Text = "Notas Crédito de Tesorería"
            End If

            ' formas de pago
            RemoveHandler cboFormaPago.SelectedIndexChanged, AddressOf cboFormaPago_SelectedIndexChanged

            Me.cboFormaPago.Items.Add("Seleccione una forma de pago")
            Me.cboFormaPago.Items.Add("Tarjeta de Credito")            '1  Tarjeta de Credito(CA)
            Me.cboFormaPago.Items.Add("Efectivo")                      '2  Efectivo(CA)
            Me.cboFormaPago.Items.Add("Cheque")                        '3  Cheque(CH)
            Me.cboFormaPago.SelectedIndex = 2

            AddHandler cboFormaPago.SelectedIndexChanged, AddressOf cboFormaPago_SelectedIndexChanged

            dsPago = New DataSet
            Dim tblCompany As New DataTable("Pago")
            tblCompany.Columns.Add("Nombre", System.Type.GetType("System.String"))
            tblCompany.Columns.Add("Valor", System.Type.GetType("System.Decimal"))
            tblCompany.Columns.Add("Numero", System.Type.GetType("System.String"))
            tblCompany.Columns.Add("Voucher", System.Type.GetType("System.String"))
            tblCompany.Columns.Add("Usuario", System.Type.GetType("System.String"))
            dsPago.Tables.Add(tblCompany)

            Me.grdForPago.DataSource = dsPago.Tables(0)
            Me.grdForPago.TableStyles(0).MappingName = dsPago.Tables(0).TableName
            Me.grdForPago.TableStyles(0).GridColumnStyles(0).MappingName = "Nombre"
            Me.grdForPago.TableStyles(0).GridColumnStyles(1).MappingName = "Valor"
            Me.grdForPago.TableStyles(0).GridColumnStyles(2).MappingName = "Numero"
            ' Me.grdForPago.TableStyles(0).GridColumnStyles(3).MappingName = "Voucher"



            Me.dtpFecha.Value = Date.Now
            Me.dtpFecha.MaxDate = New Date(Now.Year, Now.Month, Now.Day, 23, 59, 59, 999)
            Me.dtpFecha.ShowUpDown = True
        End Sub

        Private Sub fill_cboCaja(ByVal intTipo As Integer, ByVal onlyActive As Boolean)
            ' traer cuentas
            Dim objTreasury As New TreasuryAccounts.clsTreasuryAccounts
            dsCuenta = New DataSet

            Try
                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.AgencyBranchID = gintTravelAgencyBranchID

                ' con el 7 tomo todas, El segundo campo corresponde a traer solo cuentas activas
                dsCuenta = objTreasury.GetCuentaXt(intTipo, onlyActive)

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
        End Sub

        Private Sub cboFormaPago_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboFormaPago.SelectedIndexChanged
            txtCheque.Text = ""
            txtVoucher.Text = ""
            If Me.cboFormaPago.SelectedIndex = 1 Then
                Me.txtVoucher.Enabled = True
                Me.txtCheque.Enabled = True
                Me.lblVoucher.Text = "Tarjeta"
                Me.lblNumero.Text = "Voucher"
            ElseIf Me.cboFormaPago.SelectedIndex = 3 Then
                Me.txtVoucher.Enabled = True
                Me.txtCheque.Enabled = True
                Me.lblVoucher.Text = "Cheque"
                Me.lblNumero.Text = "Código"
            Else
                Me.txtVoucher.Enabled = False
                Me.txtCheque.Enabled = False
            End If
        End Sub

        Private Sub cmdAddPago_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAddPago.Click
            If Len(Me.txtValorFP.Text) = 0 Then
                Exit Sub
            End If

            If Me.cboFormaPago.SelectedIndex = 1 And Me.txtVoucher.TextLength <> 4 Then
                MessageBox.Show("El número de la tarjeta debe tener 4 digitos!", "Nota de Tesorería", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

            If Me.txtValorFP.Text < 0 Then
                MessageBox.Show("El valor de la nota no puede ser Negativo. Por favor verifique !", "Nota de Tesorería", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Else
                If IsNumeric(Me.txtValorFP.Text) Then
                    If Me.cboFormaPago.Text <> "Seleccione una forma de pago" Then
                        Dim drNewRow As DataRow = dsPago.Tables(0).NewRow
                        drNewRow("Nombre") = Me.cboFormaPago.Text
                        drNewRow("Valor") = Me.txtValorFP.Text
                        drNewRow("Numero") = Me.txtCheque.Text
                        drNewRow("Voucher") = Me.txtVoucher.Text
                        drNewRow("Usuario") = gstrUsuario
                        dsPago.Tables(0).Rows.Add(drNewRow)
                        TotalFP()
                    Else
                        MessageBox.Show("Debe seleccionar una forma de pago", "Tesorería", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End If
                End If
            End If
        End Sub

        Private Sub cmdQuitaPago_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdQuitaPago.Click
            Try
                If Me.grdForPago.VisibleRowCount > 0 Then
                    Dim mintDelID As New Integer
                    mintDelID = Me.grdForPago.CurrentCell.RowNumber

                    If dsPago.Tables(0).Rows(mintDelID).Item("Nombre") <> "" Then
                        dsPago.Tables(0).Rows.RemoveAt(mintDelID)
                    End If
                    TotalFP()
                End If
            Catch ex As Exception
            End Try
        End Sub

        Private Sub TotalFP()
            decTotalAplicado = 0
            Dim row As DataRow
            For Each row In dsPago.Tables(0).Rows
                If Not row.RowState = DataRowState.Deleted Then
                    decTotalAplicado += CDec(row.Item("Valor"))
                End If
            Next

            Me.txtValor.Text = decTotalAplicado
            Me.txtValor.Text = Format(CDec(Me.txtValor.Text), "###,###,###.00")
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

        Private Sub DeleteDocument()
            Try
                If Me.grdList.VisibleRowCount > 0 Then
                    Dim au As Date
                    au = Me.grdList.Item(Me.grdList.CurrentCell.RowNumber, 0)
                End If
            Catch ex As Exception
                Exit Sub
            End Try

            ' aqui tambien ver el caso de anulacion de egreso
            If Me.grdList.VisibleRowCount > 0 Then
                Dim datFecha As Date
                Dim datFechaHoy As New Date(Now.Year, Now.Month, Now.Day)

                datFecha = Me.grdList.Item(Me.grdList.CurrentCell.RowNumber, 0)

                If DateDiff(DateInterval.Day, datFecha, datFechaHoy) > 0 Then
                    MessageBox.Show("No se puede anular nota de fecha anterior", "Tesorería", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If

                If ClosingContable(datFecha) = False Then
                    MessageBox.Show("No se puede anular la nota hay cierre Contable", "Tesorería", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If

                If Me.grdList.Item(Me.grdList.CurrentCell.RowNumber, 5) = "Anulado" Then
                    MessageBox.Show("Documento anulado", "Tesorería", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If

                '24/01/2007 Validación si la nota ya esta conciliada
                If VerifyConciliation(Me.grdList.Item(Me.grdList.CurrentCell.RowNumber, 8)) = True Then
                    MessageBox.Show("Documento Conciliado, No se puede Anular", "Tesorería", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If

                '04/07/2007 Validacion cierre contable para la anulacion
                If VerifyIfClosed(datFecha) = False Then
                    MessageBox.Show("Ya existe cierre contable y no se puede anular la nota", "Tesorería", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If

                '31/07/2007 Validacion cierre de tesoreria para la anulacion
                If Not VerifyIfDateClosed1(Me.grdList.Item(Me.grdList.CurrentCell.RowNumber, 3), 0, Me.grdList.Item(Me.grdList.CurrentCell.RowNumber, 1), Me.grdList.Item(Me.grdList.CurrentCell.RowNumber, 9)) Then
                    MessageBox.Show("Ya existe cierre de tesoreria y no se puede anular la nota", "Tesorería", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If

                If MessageBox.Show("Desea anular la nota " & Me.grdList.Item(Me.grdList.CurrentCell.RowNumber, 1),
                    "Tesorería", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.No Then
                    Exit Sub
                End If

                ''''''''''''''
                ' en SaveAnulation (formulario de anulacion esta el codigo
                Dim objCxP1 As New Tesoreria.clsNewCxP1
                objCxP1.udlFile = gstrBackOfficeUDLName
                objCxP1.Egreso = Me.grdList.Item(Me.grdList.CurrentCell.RowNumber, 8)
                objCxP1.NumeroEgreso = Me.grdList.Item(Me.grdList.CurrentCell.RowNumber, 1)
                objCxP1.Usuario = gstrUsuario

                If Me.blnTesoreria Then
                    objCxP1.AccountingDocumentID = 13
                Else
                    objCxP1.AccountingDocumentID = 14
                End If

                objCxP1.AnulaNotaT()
                Me.grdList.Item(Me.grdList.CurrentCell.RowNumber, 5) = "Anulado"
            End If
        End Sub

        Private Function VerifyConciliation(ByVal NotaTesoreriaID As Integer)
            Dim objCxP1 As New Tesoreria.clsNewCxP1
            objCxP1.udlFile = gstrBackOfficeUDLName
            objCxP1.Egreso = NotaTesoreriaID
            Return objCxP1.VerifyConciliation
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

            Me.cmdQuitaPago.Enabled = True
            Me.cmdAddPago.Enabled = True
            Me.txtValorFP.Enabled = True
            'Me.cboFormaPago.Enabled = True
            Me.grdForPago.Enabled = True

            Me.txtObservacion.Enabled = True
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
            Me.txtObservacion.Enabled = False
            Me.cmdContabiliza.Enabled = False
            Me.grdMovDocument.Enabled = False

            Me.cmdQuitaPago.Enabled = False
            Me.cmdAddPago.Enabled = False
            Me.txtValorFP.Enabled = False
            Me.cboFormaPago.Enabled = False
            Me.grdForPago.Enabled = False

        End Sub
        Private Sub AsignoNumero(ByVal NumeroNota As String)
            strNumeroNotas = NumeroNota
            mblnAsigno = True
        End Sub
        Private Sub CanceloNumero()
            mblnAsigno = False
        End Sub
        Private Function NumeraciónManual() As String
            ' siempre es manual
            Dim strNumero As String = ""
            strNumero = "0"
            'Dim message, title, defaultValue As String

            'message = "Entre el número de la Nota"
            'title = "Número"
            'defaultValue = ""
            Dim frmNroNota As New frmNumeroNota
            'frmNroNota.Owner = 
            AddHandler frmNroNota.AsignoNumero, AddressOf AsignoNumero
            AddHandler frmNroNota.CanceloNumero, AddressOf CanceloNumero
            frmNroNota.ShowDialog()

            'strNumero = InputBox(message, title, defaultValue)

            'If Not IsNumeric(strNumero) Then  'que sea numerico
            '    MsgBox("El número de la nota no puede contener caracteres")
            '    strNumero = "NO"
            '    strNumero = NumeraciónManual()
            '    Exit Function
            'End If
            'If strNumero = "" Then
            '    Exit Function
            'ElseIf Len(strNumero) = 0 Or Len(strNumero) > 10 Then
            '    MsgBox("Número de la Nota no válido" & Chr(13) & "Mín 1 caracter, Máx 10")
            '    strNumero = "NO"
            '    strNumero = NumeraciónManual()
            '    Exit Function
            'End If
            If mblnAsigno Then
                strNumero = Me.strNumeroNotas
                Dim intAccDoc As Integer
                If Me.blnTesoreria Then
                    intAccDoc = 13
                Else
                    intAccDoc = 14
                End If

                Dim objDatabase As New DataBaseCompV2.clsDbOperation
                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objDatabase.SPName = "sp_GetNumeroNotaT"
                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
                objParameters = New Collection

                AddParameter("@intTravelAgencyBranchID", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)
                AddParameter("@strNumero", DbType.String, strNumero, ParameterDirection.Input)
                AddParameter("@intDocumento", DbType.Int32, intAccDoc, ParameterDirection.Input)
                AddParameter("@blbEncontro", DbType.Byte, 0, ParameterDirection.InputOutput)

                If objDatabase.ExecuteSP(objParameters) Then

                    Dim intEsta As Integer

                    intEsta = objParameters.Item(4).value()

                    If intEsta = 1 Then

                        MessageBox.Show("El número de la nota ya existe",
                            "Tesorería", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        strNumero = "NO"
                        strNumero = NumeraciónManual()
                        Exit Function

                    End If

                End If
                Return strNumero
            Else
                Exit Function
            End If


        End Function

        Private Sub SaveDocument()
            Me.AccountNumber = ReturnAccountNumber(Me.cboCaja.Text)

            If VerifyIfClosed1() = False Then
                MsgBox("¡Ya se realizó el cierre contable!")
            ElseIf Not VerifyIfDateClosed1(ReturnAccountNumber(Me.cboCaja.Text), 1) Then
                MsgBox("¡Ya se realizó el cierre de caja para esta cuenta!")
            Else


                If Not String.IsNullOrEmpty(txtTasa.Text) Then
                    Dim decTRM As Decimal
                    If Decimal.TryParse(txtTasa.Text, decTRM) Then
                        If decTRM <= 0 Then
                            MessageBox.Show("El valor de la TRM debe ser mayor a cero (0).", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                            Exit Sub
                        End If
                    Else
                        MessageBox.Show("El valor de la TRM sólo puede ser numérico.", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        Exit Sub
                    End If
                Else
                    MessageBox.Show("Por favor ingrese el valor de la TRM.", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Exit Sub
                End If


                If Me.dtpFecha.Value < datInitial1 Then
                    MessageBox.Show("La fecha debe ser mayor al cierre", "CXP", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If

                If Me.dsPago.Tables(0).Rows.Count = 0 Then
                    MessageBox.Show("Falta Forma de Pago", "Tesorería", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Exit Sub
                End If

                If decTotalAplicado <> Me.txtTotal.Text Then
                    MessageBox.Show("Usted modificó el valor después de contabilizar, cuadre la contabilización",
                       "Tesorería", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Exit Sub
                End If

                If Me.dsModMovement Is Nothing Then
                    MessageBox.Show("Faltan datos", "Tesorería", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Exit Sub
                End If




                If mintThirdID = 0 Or Me.txtTasa.Text = 0 Or Me.txtValor.Text = 0 Or Me.txtObservacion.Text = "" Or
                              Me.dsModMovement.CountableMovement.Rows.Count = 0 Or Me.intDiferencia <> 0 Then
                    MessageBox.Show("Faltan datos", "Tesorería", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Exit Sub
                End If

                Dim strNumeroMan As String
                strNumeroMan = NumeraciónManual()

                If strNumeroMan = "" Then
                    Exit Sub
                    strNumeroMan = NumeraciónManual()
                End If

                If strNumeroMan = "NO" Then
                    MessageBox.Show("Problemas con su consecutivo manual", "Tesorería", MessageBoxButtons.OK, MessageBoxIcon.Error)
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
                objCxP.Observacion = Me.txtObservacion.Text
                objCxP.Pagos = Me.dsPago
                objCxP.Contab = Me.dsModMovement
                objCxP.AgencyBranchID = gintTravelAgencyBranchID
                objCxP.Usuario = gstrUsuario

                Dim strResul As String
                If Me.blnTesoreria Then
                    strResul = objCxP.SaveNotaTesoreriaD()
                    If strResul <> "ERROR" Then
                        MessageBox.Show("Nota Débito de Tesorería generada No." & Trim(strResul), "Tesorería", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    End If
                Else
                    strResul = objCxP.SaveNotaTesoreriaC()
                    If strResul <> "ERROR" Then
                        MessageBox.Show("Nota Crédito de Tesorería generada No." & Trim(strResul), "Tesorería", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    End If
                End If

                NoEdition()
                Me.tabListDetail.SelectedTab = Me.TabList

                Dim intAccDoc As Integer
                If Me.blnTesoreria Then
                    intAccDoc = 13
                Else
                    intAccDoc = 14
                End If

                Dim objCxP1 As New Tesoreria.clsNewCxP1
                objCxP1.udlFile = gstrBackOfficeUDLName
                objCxP1.AgencyBranchID = gintTravelAgencyBranchID
                objCxP1.AccountingDocumentID = intAccDoc
                objCxP1.Busqueda = 1

                Try
                    objCxP1.SearchNotaT()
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
                    Me.grdList.TableStyles(0).GridColumnStyles(9).MappingName = "ThId"

                    mintRowCount = dsList.Tables(0).Rows.Count - 1
                Catch ex As Exception
                    MsgBox("Error " & ex.Message)
                End Try
                objCxP1 = Nothing
            End If
        End Sub

        Private Sub tabListDetail_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles tabListDetail.Click
            ' solo visualización detalle, poner que la grilla tenga registro
            If Me.tabListDetail.SelectedTab.Name = "TabDetalle" And Me.grdList.VisibleRowCount > 0 Then
                gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
                gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
                gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
                gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)

                fill_cboCaja(7, False)

                Dim objCxP As New Tesoreria.clsNewCxP1
                objCxP.udlFile = gstrBackOfficeUDLName

                Dim workRow() As DataRow
                workRow = dsList.Tables(0).Select("Id='" & Me.grdList.Item(Me.grdList.CurrentCell.RowNumber, 8) & "'")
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
                    Me.txtTasa.Text = Format(CDec(Me.txtTasa.Text), "###,###,###.00")
                    Me.cboCaja.SelectedValue = dsEdicion.Tables(0).Rows(0).Item("llave")
                    Me.txtValor.Text = dsEdicion.Tables(0).Rows(0).Item("Amount")
                    Me.txtValor.Text = Format(CDec(Me.txtValor.Text), "###,###,###.00")
                    Me.txtObservacion.Text = dsEdicion.Tables(0).Rows(0).Item("Observation")
                End If
            End If

            'If blnTesoreria Then
            If Me.dsModMovement Is Nothing Then
            Else
                Me.dsModMovement.CountableMovement.Rows.Clear()
            End If
            'End If

            Me.dsPago.Tables(0).Rows.Clear()

            If Me.grdList.VisibleRowCount > 0 And Me.tabListDetail.SelectedTab.Name = "TabList" Then
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
            End If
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
            Me.txtValor.Text = Format(Val(Me.txtValor.Text), "###,###,###.00")
            ' ver si este va así
            ' Me.txtTotal.Text = decTotalAplicado
        End Sub

        Private Sub NewDocument()
            If Me.dsCartera.Tables.Count <> 0 Then
                Me.dsCartera.Tables(0).Rows.Clear()
            End If

            fill_cboCaja(7, True)

            If Me.dsModMovement Is Nothing Then
            Else
                Me.dsModMovement.CountableMovement.Rows.Clear()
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
                MessageBox.Show("No existen cuentas ni cajas en la sucursal", "CXP", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End Try

            Me.txtValor.Text = "0.00"
            Me.txtObservacion.Text = ""

            Me.tabListDetail.SelectedTab = Me.TabDetalle
            Me.txtThirdParty.Focus()
        End Sub

        Private Sub cboCaja_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboCaja.SelectedIndexChanged
            ' moneda de la cuenta
            Me.lblCoin.Text = dsCuenta.Tables(0).Rows(cboCaja.SelectedIndex).Item("CoinIATACode")
            ' saldo de la cuenta
            Me.txtSaldo.Text = dsCuenta.Tables(0).Rows(cboCaja.SelectedIndex).Item("Balance")
        End Sub

        Private Function VerifyIfClosed1() As Boolean
            Dim objDateOfClosing As CountableMovement.clDateOfClosing
            Dim datClosingDate As DateTime

            objDateOfClosing = New CountableMovement.clDateOfClosing
            objDateOfClosing.udlFile = gstrBackOfficeUDLName
            objDateOfClosing.CompanyID = gintCompanyID

            Try
                objDateOfClosing.Load()
                datClosingDate = New Date(objDateOfClosing.Year, objDateOfClosing.Month, objDateOfClosing.Day)
                If DateDiff(DateInterval.Day, datClosingDate, Me.dtpFecha.Value) <= 0 Then
                    Return False
                Else
                    Return True
                End If
            Catch ex As Exception
                MessageBox.Show("Imposible traer fecha de Cierre", "Tesoreria", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Finally
                objDateOfClosing = Nothing
            End Try
        End Function

        Private Function VerifyIfClosed(ByVal fecha As DateTime) As Boolean
            Dim objDateOfClosing As CountableMovement.clDateOfClosing
            Dim datClosingDate As DateTime

            objDateOfClosing = New CountableMovement.clDateOfClosing
            objDateOfClosing.udlFile = gstrBackOfficeUDLName
            objDateOfClosing.CompanyID = gintCompanyID

            Try
                objDateOfClosing.Load()
                datClosingDate = New Date(objDateOfClosing.Year, objDateOfClosing.Month, objDateOfClosing.Day)
                If DateDiff(DateInterval.Day, datClosingDate, fecha) <= 0 Then
                    Return False
                Else
                    Return True
                End If
            Catch ex As Exception
                MessageBox.Show("Imposible traer fecha de Cierre", "Tesoreria", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Finally
                objDateOfClosing = Nothing
            End Try
        End Function

        Private Function VerifyIfDateClosed() As Boolean
            Dim objTreasury As New Treasury.clsClosing

            Try
                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.AgencyBranchID = gintTravelAgencyBranchID
                objTreasury.InitialDate = Me.dtpFecha.Value()
                objTreasury.AccountNumber = Me.ReturnAccountNumber(Me.cboCaja.Text)

                Return objTreasury.VerifyIFClosedByTime
            Catch ex As Exception
                MsgBox(ex.ToString)
            Finally
                objTreasury = Nothing
            End Try
        End Function

        Private Function VerifyIfDateClosed1(ByVal strCuenta As String, Optional ByVal TreasuryAccountID As Integer = 0, Optional ByVal Document As String = "", Optional ByVal ThirdParties As Integer = 0) As Boolean
            Dim objTreasury As New Treasury.clsClosing
            Try
                Dim intID As Integer
                Dim intIdexfOfSelectedItem As DataRowView = Me.cboCaja.SelectedItem
                With objTreasury
                    .UdlFileName = gstrBackOfficeUDLName
                    .AgencyBranchID = gintTravelAgencyBranchID
                    .AccountNumber = strCuenta
                    .DateIssue = dtpFecha.Value
                    If TreasuryAccountID <> 0 Then
                        intID = CInt(intIdexfOfSelectedItem.Item("TreasuryAccountsID"))
                        .TreasuryAccountsID = intID
                    Else
                        .TreasuryAccountsID = Me.ObtainAccountbyIDNew(Document, ThirdParties, IIf(Me.blnTesoreria, 13, 14))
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
        Private Function ObtainAccountbyIDNew(ByVal Document As String, ByVal ThirdParties As Integer, TipoNota As Integer) As Integer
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
                TreasuryAccountID = objTreasury.ObtainAccountbyIDNewNotesCred(strCuenta, TipoNota)
                Me.AccountNumber = strCuenta
            Catch ex As Exception

            End Try
            Return TreasuryAccountID
        End Function
        Private Sub dtpFecha_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dtpFecha.ValueChanged
            If Me.dtpFecha.Value < datInitial Then
                MessageBox.Show("La fecha debe ser mayor al cierre", "CXP", MessageBoxButtons.OK, MessageBoxIcon.Warning)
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
                    Me.txtTasa.Text = Format(CDec(Me.txtTasa.Text), "###,###,###.00")
                Else
                    Throw New System.Exception(objDatabase1.ErrorNumber.ToString + " " + objDatabase1.ErrorDescription)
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
            Dim objBusca As New frmBuscaNotaT
            Dim blnSearchOK As Boolean = False

            Me.tabListDetail.SelectedTab = Me.TabList

            If Me.blnTesoreria Then
                objBusca.AccountingDocumentID = 13  ' esto indica 19 y 5
            Else
                objBusca.AccountingDocumentID = 14
            End If

            objBusca.ShowDialog()

            dsList = objBusca.dsEgreso
            blnSearchOK = objBusca.SearchOk

            If blnSearchOK = True Then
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
                Me.grdList.TableStyles(0).GridColumnStyles(9).MappingName = "ThId"

                mintRowCount = dsList.Tables(0).Rows.Count - 1
            End If
            objBusca = Nothing

            If Me.grdList.VisibleRowCount > 0 Then
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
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
            End If
            dsclient = Nothing
            mobjThridParty = Nothing
        End Sub

        Private Sub AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
            Dim oParam = New SqlClient.SqlParameter
            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)
        End Sub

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
                    Format(CDec(Me.txtValor.Text), "###,###,###.##")

                    decTotalAplicado = Me.txtValor.Text
                    Me.txtTotal.Text = decTotalAplicado
                    Me.txtTotal.Text = Format(Val(Me.txtTotal.Text), "###,###,###.##")
                Catch ex As Exception
                    Me.txtValor.Text = "0.00"
                    Me.txtValor.Focus()
                End Try
            End If
        End Sub

        Private Sub txtValor_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtValor.GotFocus
            Me.txtValor.SelectAll()
        End Sub

        Private Sub txtTasa_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtTasa.TextChanged
            If Me.txtTasa.Text.Length > 0 Then
                Try
                    Format(CDec(Me.txtTasa.Text), "###,###,###.##")
                Catch ex As Exception
                    Me.txtTasa.Text = "0.00"
                    Me.txtTasa.Focus()
                End Try
            End If
        End Sub

        Private Sub txtTasa_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtTasa.GotFocus
            Me.txtTasa.SelectAll()
        End Sub

        Private Sub txtValor_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtValor.LostFocus
            Me.txtValor.Text = Format(CDec(Me.txtValor.Text), "###,###,###.##")
        End Sub

        Private Sub txtTasa_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtTasa.LostFocus
            Try
                Dim decTRM As Decimal
                If Not String.IsNullOrEmpty(txtTasa.Text) Then
                    If Decimal.TryParse(txtTasa.Text, decTRM) Then
                        If decTRM > 0 Then
                            txtTasa.Text = Format(CDec(txtTasa.Text), "###,###,###.00") 'Modificacion rfa
                        Else
                            Throw New Exception("El valor de la TRM debe ser mayor a cero (0).")
                        End If
                    Else
                        Throw New Exception("El valor de la TRM sólo puede ser numérico.")
                    End If
                Else
                    Throw New Exception("Por favor ingrese el valor de la TRM.")
                End If
            Catch ex As Exception
                MessageBox.Show(ex.Message)
            End Try
        End Sub

        Private Sub cmdContabiliza_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdContabiliza.Click
            Dim objfrmCon As frmContabNotaTesoreria
            objfrmCon = New frmContabNotaTesoreria
            objfrmCon.fecDoc = Me.dtpFecha.Value

            If Me.blnTesoreria Then
                objfrmCon.origen = 0

                If decTotalAplicado = 0 Or Me.txtValor.Text = 0 Then
                    MessageBox.Show("Digite el valor del documento", "CXP", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Me.txtValor.Focus()
                    Exit Sub
                Else
                    Me.txtValor.Enabled = False
                End If
            Else
                objfrmCon.origen = 1
            End If

            If dsModMovement Is Nothing Then
                dsModMovement = New CountableMovement.dsCountableMovement

                If Me.EsTesoreria Then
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
            objfrmCon.decPago = decTotalAplicado
            objfrmCon.dsModMovement = Me.dsModMovement
            objfrmCon.ShowDialog()

            Me.intDiferencia = objfrmCon.diferencia
            If Me.intDiferencia <> 0 Then
                MessageBox.Show("contabilización descuadrada", "CXP", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If

            Me.dsModMovement = objfrmCon.dsModMovement
        End Sub

        Private Sub txtValorFP_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtValorFP.TextChanged
        End Sub

        Private Sub txtValorFP_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtValorFP.LostFocus
            txtValorFP.Text = Format(Val(txtValorFP.Text), "###,###,###.00")
        End Sub

        Private Sub cmdPrint_Click(sender As System.Object, e As System.EventArgs) Handles cmdPrint.Click
            Dim enResult As Windows.Forms.DialogResult
            Dim ofrmPrintNT As FrmPrintNTRange
            Dim NTId As Integer
            Dim NTNumber As String
            Dim dr() As DataRow
            Dim DocId As Integer
            Dim decMonto As Decimal
            Dim strIataCoin As String
            Dim dsNT As DataSet

            If grdList.VisibleRowCount > 0 Then
                enResult = MessageBox.Show("Desea imprimir un rango de Notas?" & vbNewLine & "En caso contrario se imprimirá la Nota actual", "Impresión Notas", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

                If enResult = DialogResult.Yes Then 'Rango de Datos
                    ofrmPrintNT = New FrmPrintNTRange
                    ofrmPrintNT.ShowDialog()

                    If ofrmPrintNT.OK Then
                        PrintReport(ofrmPrintNT.initialNumber, ofrmPrintNT.endNumber)
                    End If
                Else 'Recibo Especifico
                    If Not IsNothing(grdList.CurrentCell) Then
                        NTNumber = grdList.Item(grdList.CurrentCell.RowNumber, 1)
                        ofrmPrintNT = New FrmPrintNTRange

                        With ofrmPrintNT
                            .initialNumber = NTNumber
                            .txtFromNumber.ReadOnly = True
                            .endNumber = NTNumber
                            .txttoNumber.ReadOnly = True
                        End With

                        ofrmPrintNT.Refresh()
                        ofrmPrintNT.ShowDialog()

                        If ofrmPrintNT.OK Then
                            PrintReport(NTNumber, NTNumber)
                        End If
                    Else
                        MessageBox.Show("No se encontró la Nota seleccionado", "Impresión de Notas", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
                    End If
                End If
            End If
        End Sub

        Private Sub PrintReport(ByVal initialNumber As String, ByVal finalNumber As String)
            Dim oCrParam As New CrystalDecisions.Shared.ParameterField 'SR
            Dim objfrmReportView As frmReportView 'SR
            Dim MyTable As CrystalDecisions.CrystalReports.Engine.Table ' SR
            Dim myLogin As CrystalDecisions.Shared.TableLogOnInfo ' SR
            Dim objDatabase2 As New DataBaseCompV2.clsDbOperation
            Dim strReportPath As String = "/reports/Treasury/"
            Dim strReportName As String
            Dim intDefaultReport As Integer
            Try
                If Me.Text = "Notas Débito de Tesorería" Then
                    strReportName = "DeditTreasuryNoteReport.rpt"
                Else
                    strReportName = "CreditTreasuryNoteReport.rpt"
                End If

                Dim rptReport As New Integra_Report.Integra_report.ReportDocument

                rptReport.Load(Directory.GetCurrentDirectory().ToString() & strReportPath & strReportName)

                rptReport.SetParameterValue("@initialDocumentNumber", initialNumber)
                rptReport.SetParameterValue("@finalDocumentNumber", finalNumber)

                For Each MyTable In rptReport.Database.Tables
                    myLogin = MyTable.LogOnInfo
                    myLogin.ConnectionInfo.Password = gstrDBPassword
                    myLogin.ConnectionInfo.UserID = gstrDBUser
                    MyTable.ApplyLogOnInfo(myLogin)
                Next

                PrintDocument(rptReport)
            Catch ex As Exception
                MessageBox.Show("Se presento un error al momento de la impresión: " + ex.Message, "Atención", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Function PrintDocument(ByVal Report As Integra_Report.Integra_report.ReportDocument)
            Dim PaperDefault As New PrintDocument
            Dim NamePaper As String

            Me.PrintViewer.ReportSource = Report
            Me.PrintViewer.ParameterFieldInfo = Report.ParameterFields
            Me.PrintViewer.DisplayToolbar = True
            Me.tabListDetail.SelectedTab = Me.TabPrintView
            Me.Refresh()
        End Function

        ' Function PrintDocument (SOBRECARGA)
        ' Obj: Enviar a cola de impresion el reporte bajo un papel definido  
        ' report: Reporte a imprimir
        ' Paper: nombre papel a imprimir predefinido en la impresora
        '
        Private Function PrintDocument(ByVal report As ReportDocument, ByVal Paper As Object)
            Dim PaperDefault As New PrintDocument
            Dim NamePaper As String
            NamePaper = PaperDefault.PrinterSettings.DefaultPageSettings.PaperSize.PaperName

            Dim Print As New PrintToPrint
            Print.End_.Value = 1
            Print.ShowDialog()

            If Print.Ok Then
                If NamePaper = Print.PaperDefault Then
                    report.PrintOptions.PrinterName = Print.PrintDefault
                    report.PrintToPrinter(Print.copias.Value, Print.Coll.Checked, Print.Init.Value, Print.End_.Value)
                Else
                    If MsgBox("No existe el papel definido para impresión, o este no esta como defecto " & Chr(13) & "Puede que la impresion no coincida con el formato, Realmente desea imprimir al factura?", MsgBoxStyle.YesNo, "Papel No definido") = MsgBoxResult.Yes Then
                        report.PrintOptions.PrinterName = Print.PrintDefault
                        report.PrintToPrinter(Print.copias.Value, Print.Coll.Checked, Print.Init.Value, Print.End_.Value)
                    End If
                End If
            End If
        End Function

        Private Sub btnExportar_Click(sender As System.Object, e As System.EventArgs) Handles btnExportar.Click
            Dim _enableOnlyPdf As Boolean = True
            Try
                If (_enableOnlyPdf) Then
                    Dim rptSource As CrystalDecisions.CrystalReports.Engine.ReportDocument
                    rptSource = PrintViewer.ReportSource
                    rptSource.ExportOptions.ExportFormatType = ExportFormatType.PortableDocFormat
                    PrintViewer.ReportSource = rptSource
                    Dim savePdfDialog As New SaveFileDialog
                    savePdfDialog.Filter = "Formato Pdf|*.pdf"
                    If (savePdfDialog.ShowDialog() = DialogResult.OK) And (savePdfDialog.FileName.Trim().Length <> 0) Then
                        Dim fileName As String = savePdfDialog.FileName
                        If (fileName.IndexOf("pdf") = -1) Then
                            fileName = fileName & ".pdf"
                        End If

                        rptSource.ExportToDisk(ExportFormatType.PortableDocFormat, fileName)
                        MessageBox.Show("Exportacion Completa", "Reportes", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    End If
                Else
                    Me.PrintViewer.ExportReport()
                End If

            Catch ex As Exception
                MessageBox.Show("Imposible Exportar Reporte", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try
        End Sub

        Private Sub ButtonSendPrinter_Click(sender As System.Object, e As System.EventArgs) Handles ButtonSendPrinter.Click
            Dim PaperDefault As New PrintDocument
            Dim NamePaper As String
            Me.PrintDocument(Me.PrintViewer.ReportSource, PaperDefault.PrinterSettings.DefaultPageSettings.PaperSize.PaperName)
        End Sub

        Private Sub GroupBox1_Enter(sender As System.Object, e As System.EventArgs) Handles GroupBox1.Enter

        End Sub



        Private Sub txtCheque_TextChanged(sender As Object, e As EventArgs) Handles txtCheque.TextChanged

        End Sub

        Private Sub txtTasa_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtTasa.KeyPress

        End Sub

    End Class

End Namespace
