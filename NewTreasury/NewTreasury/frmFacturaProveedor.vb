Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports CXP_IO.CXP_IO
Imports System.IO
Imports CrystalDecisions.CrystalReports.Engine
Imports System.Drawing.Printing
Imports CrystalDecisions.Shared

Namespace NewTreasury
    Public Class frmFacturaProveedor
        Inherits IntegraMenuUserC.ucIntegraBase
        Public Event Desechar(ByVal TagID As Integer)
        Private _enableOnlyPdf As Boolean = False
        Private objDatabase As DataBaseCompV2.clsDbOperation
        Private objParameters As Collection
        Private objDateOfClosing As CountableMovement.clDateOfClosing
         Private rptReportFac As  Integra_Report.Integra_report.ReportDocument
         Private rptReportSupp As Integra_Report.Integra_report.ReportDocument
        Private mintRowCount As Integer = 0
        Private dsList As DataSet
        Private dsCuenta As DataSet
        Private dsCartera As New DataSet
        Private dsCarteraXaplicar As New DataSet
        Private mobjThridParty As ThirdParties.clsThirdParties
        Private mintThirdID As Integer
        Private mintSupplierID As Integer
        Private mblnHandledSupportDoc As Integer
        Private datInitial As Date
        Private datInitial1 As Date
        Public dsModMovement As CountableMovement.dsCountableMovement
        Private dsComision As DataSet
        Private dsDeposito As DataSet
        Private decTotalAplicado As Decimal
        Private intDiferencia As Integer
        Private ResFE As String = ""
        Private blnFacturar As Boolean = True
        Private Val1 As Integer = 0
        Friend WithEvents pnlGrilla As Panel
        Friend WithEvents pnlCMDPrint As Panel
        Friend WithEvents TabPrinter As TabPage
        Private MontoLetras As String
        Private WithEvents PrintViewer As CrystalDecisions.Windows.Forms.CrystalReportViewer
        Friend WithEvents btnPrint As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents btnExportar As IntegraMenuUserC.uscIntegraBoton
        'Private mdsDocumentNumber As DataSet    ' para la impresion vieja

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
        Friend WithEvents Label11 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label9 As IntegraMenuUserC.uscLabel
        Friend WithEvents trm As IntegraMenuUserC.uscLabel
        Friend WithEvents txtTasa As System.Windows.Forms.TextBox
        Friend WithEvents Label2 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label3 As IntegraMenuUserC.uscLabel
        Friend WithEvents dtpFecha As System.Windows.Forms.DateTimePicker
        Friend WithEvents txtValor As System.Windows.Forms.TextBox
        Friend WithEvents Label4 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label6 As IntegraMenuUserC.uscLabel
        Friend WithEvents grdFactura As System.Windows.Forms.DataGrid
        Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents cmdFactura As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdContabiliza As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents Label7 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label8 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtTotFactura As System.Windows.Forms.TextBox
        Friend WithEvents txtTotal As System.Windows.Forms.TextBox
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
        Friend WithEvents DataGridTextBoxColumn24 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents grdList As System.Windows.Forms.DataGrid
        Friend WithEvents txtFactura As System.Windows.Forms.TextBox
        Friend WithEvents cboMon As System.Windows.Forms.ComboBox
        Friend WithEvents txtSupplierCode As System.Windows.Forms.TextBox
        Friend WithEvents lblSupplierName As IntegraMenuUserC.uscLabel
        Friend WithEvents cmdSearch As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents Label1 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label5 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label10 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtOtros As System.Windows.Forms.TextBox
        Friend WithEvents DataGridTextBoxColumn23 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn25 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents dptVence As System.Windows.Forms.DateTimePicker
        Friend WithEvents Label12 As IntegraMenuUserC.uscLabel

        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmFacturaProveedor))
        Me.tabListDetail = New System.Windows.Forms.TabControl()
        Me.TabList = New System.Windows.Forms.TabPage()
        Me.pnlGrilla = New System.Windows.Forms.Panel()
        Me.grdList = New System.Windows.Forms.DataGrid()
        Me.DataGridTableStyle3 = New System.Windows.Forms.DataGridTableStyle()
        Me.DataGridTextBoxColumn16 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn17 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn18 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn19 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn20 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn21 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn23 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn22 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn24 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.pnlCMDPrint = New System.Windows.Forms.Panel()
            Me.cmdPrint = New IntegraMenuUserC.uscIntegraBoton()
            Me.TabDetalle = New System.Windows.Forms.TabPage()
            Me.Label5 = New IntegraMenuUserC.uscLabel()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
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
            Me.txtOtros = New System.Windows.Forms.TextBox()
            Me.Label10 = New IntegraMenuUserC.uscLabel()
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
            Me.DataGridTextBoxColumn25 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn5 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.dptVence = New System.Windows.Forms.DateTimePicker()
            Me.Label12 = New IntegraMenuUserC.uscLabel()
            Me.cboMon = New System.Windows.Forms.ComboBox()
            Me.txtObservacion = New System.Windows.Forms.TextBox()
            Me.Label6 = New IntegraMenuUserC.uscLabel()
            Me.Label4 = New IntegraMenuUserC.uscLabel()
            Me.txtValor = New System.Windows.Forms.TextBox()
            Me.Label3 = New IntegraMenuUserC.uscLabel()
            Me.txtFactura = New System.Windows.Forms.TextBox()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.txtTasa = New System.Windows.Forms.TextBox()
            Me.trm = New IntegraMenuUserC.uscLabel()
            Me.dtpFecha = New System.Windows.Forms.DateTimePicker()
            Me.Label9 = New IntegraMenuUserC.uscLabel()
            Me.lblSupplierName = New IntegraMenuUserC.uscLabel()
            Me.cmdSearch = New IntegraMenuUserC.uscIntegraBoton()
            Me.txtSupplierCode = New System.Windows.Forms.TextBox()
            Me.Label11 = New IntegraMenuUserC.uscLabel()
            Me.TabPrinter = New System.Windows.Forms.TabPage()
            Me.btnPrint = New IntegraMenuUserC.uscIntegraBoton()
            Me.btnExportar = New IntegraMenuUserC.uscIntegraBoton()
            Me.PrintViewer = New CrystalDecisions.Windows.Forms.CrystalReportViewer()
            Me.tabListDetail.SuspendLayout()
            Me.TabList.SuspendLayout()
            Me.pnlGrilla.SuspendLayout()
            CType(Me.grdList, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.pnlCMDPrint.SuspendLayout()
            Me.TabDetalle.SuspendLayout()
            CType(Me.grdMovDocument, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.GroupBox2.SuspendLayout()
            CType(Me.grdFactura, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.GroupBox1.SuspendLayout()
            Me.TabPrinter.SuspendLayout()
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
            Me.tabListDetail.Controls.Add(Me.TabPrinter)
            Me.tabListDetail.Dock = System.Windows.Forms.DockStyle.Fill
            Me.tabListDetail.Location = New System.Drawing.Point(0, 59)
            Me.tabListDetail.Name = "tabListDetail"
            Me.tabListDetail.SelectedIndex = 0
            Me.tabListDetail.Size = New System.Drawing.Size(887, 407)
            Me.tabListDetail.TabIndex = 0
            '
            'TabList
            '
            Me.TabList.Controls.Add(Me.pnlGrilla)
            Me.TabList.Controls.Add(Me.pnlCMDPrint)
            Me.TabList.Location = New System.Drawing.Point(4, 22)
            Me.TabList.Name = "TabList"
            Me.TabList.Size = New System.Drawing.Size(879, 381)
            Me.TabList.TabIndex = 0
            Me.TabList.Text = "Lista"
            '
            'pnlGrilla
            '
            Me.pnlGrilla.Controls.Add(Me.grdList)
            Me.pnlGrilla.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pnlGrilla.Location = New System.Drawing.Point(0, 0)
            Me.pnlGrilla.Margin = New System.Windows.Forms.Padding(1, 2, 1, 2)
            Me.pnlGrilla.Name = "pnlGrilla"
            Me.pnlGrilla.Size = New System.Drawing.Size(879, 355)
            Me.pnlGrilla.TabIndex = 7
            '
            'grdList
            '
            Me.grdList.DataMember = ""
            Me.grdList.Dock = System.Windows.Forms.DockStyle.Fill
            Me.grdList.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdList.Location = New System.Drawing.Point(0, 0)
            Me.grdList.Name = "grdList"
            Me.grdList.Size = New System.Drawing.Size(879, 355)
            Me.grdList.TabIndex = 5
            Me.grdList.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle3})
            '
            'DataGridTableStyle3
            '
            Me.DataGridTableStyle3.DataGrid = Me.grdList
            Me.DataGridTableStyle3.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn16, Me.DataGridTextBoxColumn17, Me.DataGridTextBoxColumn18, Me.DataGridTextBoxColumn19, Me.DataGridTextBoxColumn20, Me.DataGridTextBoxColumn21, Me.DataGridTextBoxColumn23, Me.DataGridTextBoxColumn22, Me.DataGridTextBoxColumn24})
            Me.DataGridTableStyle3.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn16
            '
            Me.DataGridTextBoxColumn16.Format = ""
            Me.DataGridTextBoxColumn16.FormatInfo = Nothing
            Me.DataGridTextBoxColumn16.HeaderText = "Proveedor"
            Me.DataGridTextBoxColumn16.Width = 30
            '
            'DataGridTextBoxColumn17
            '
            Me.DataGridTextBoxColumn17.Format = ""
            Me.DataGridTextBoxColumn17.FormatInfo = Nothing
            Me.DataGridTextBoxColumn17.HeaderText = "Nombre"
            Me.DataGridTextBoxColumn17.Width = 75
            '
            'DataGridTextBoxColumn18
            '
            Me.DataGridTextBoxColumn18.Format = ""
            Me.DataGridTextBoxColumn18.FormatInfo = Nothing
            Me.DataGridTextBoxColumn18.HeaderText = "Factura"
            Me.DataGridTextBoxColumn18.Width = 70
            '
            'DataGridTextBoxColumn19
            '
            Me.DataGridTextBoxColumn19.Format = "dd/MM/yyyy"
            Me.DataGridTextBoxColumn19.FormatInfo = Nothing
            Me.DataGridTextBoxColumn19.HeaderText = "Fecha"
            Me.DataGridTextBoxColumn19.Width = 70
            '
            'DataGridTextBoxColumn20
            '
            Me.DataGridTextBoxColumn20.Format = ""
            Me.DataGridTextBoxColumn20.FormatInfo = Nothing
            Me.DataGridTextBoxColumn20.HeaderText = "Moneda"
            Me.DataGridTextBoxColumn20.Width = 75
            '
            'DataGridTextBoxColumn21
            '
            Me.DataGridTextBoxColumn21.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn21.Format = " ###,###,###.00"
            Me.DataGridTextBoxColumn21.FormatInfo = Nothing
            Me.DataGridTextBoxColumn21.HeaderText = "Valor"
            Me.DataGridTextBoxColumn21.Width = 75
            '
            'DataGridTextBoxColumn23
            '
            Me.DataGridTextBoxColumn23.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn23.Format = " ###,###,###.00"
            Me.DataGridTextBoxColumn23.FormatInfo = Nothing
            Me.DataGridTextBoxColumn23.HeaderText = "Por Pagar"
            Me.DataGridTextBoxColumn23.Width = 75
            '
            'DataGridTextBoxColumn22
            '
            Me.DataGridTextBoxColumn22.Format = ""
            Me.DataGridTextBoxColumn22.FormatInfo = Nothing
            Me.DataGridTextBoxColumn22.HeaderText = "Estado"
            Me.DataGridTextBoxColumn22.Width = 70
            '
            'DataGridTextBoxColumn24
            '
            Me.DataGridTextBoxColumn24.Format = ""
            Me.DataGridTextBoxColumn24.FormatInfo = Nothing
            Me.DataGridTextBoxColumn24.HeaderText = "Id"
            Me.DataGridTextBoxColumn24.Width = 0
            '
            'pnlCMDPrint
            '
            Me.pnlCMDPrint.Controls.Add(Me.cmdPrint)
            Me.pnlCMDPrint.Dock = System.Windows.Forms.DockStyle.Bottom
            Me.pnlCMDPrint.Location = New System.Drawing.Point(0, 355)
            Me.pnlCMDPrint.Margin = New System.Windows.Forms.Padding(1, 2, 1, 2)
            Me.pnlCMDPrint.Name = "pnlCMDPrint"
            Me.pnlCMDPrint.Size = New System.Drawing.Size(879, 26)
            Me.pnlCMDPrint.TabIndex = 6
            '
            'cmdPrint
            '
            Me.cmdPrint.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.cmdPrint.Dock = System.Windows.Forms.DockStyle.Right
            Me.cmdPrint.Image = CType(resources.GetObject("cmdPrint.Image"), System.Drawing.Image)
            Me.cmdPrint.Location = New System.Drawing.Point(845, 0)
            Me.cmdPrint.Name = "cmdPrint"
            Me.cmdPrint.Size = New System.Drawing.Size(34, 26)
            Me.cmdPrint.TabIndex = 4
            Me.cmdPrint.UseVisualStyleBackColor = False
            '
            'TabDetalle
            '
            Me.TabDetalle.Controls.Add(Me.Label5)
            Me.TabDetalle.Controls.Add(Me.Label1)
            Me.TabDetalle.Controls.Add(Me.grdMovDocument)
            Me.TabDetalle.Controls.Add(Me.GroupBox2)
            Me.TabDetalle.Controls.Add(Me.grdFactura)
            Me.TabDetalle.Controls.Add(Me.GroupBox1)
            Me.TabDetalle.Location = New System.Drawing.Point(4, 22)
            Me.TabDetalle.Name = "TabDetalle"
            Me.TabDetalle.Size = New System.Drawing.Size(879, 381)
            Me.TabDetalle.TabIndex = 1
            Me.TabDetalle.Text = "Detalle"
            '
            'Label5
            '
            Me.Label5.AutoSize = True
            Me.Label5.Location = New System.Drawing.Point(4, 264)
            Me.Label5.Name = "Label5"
            Me.Label5.Size = New System.Drawing.Size(60, 13)
            Me.Label5.TabIndex = 22
            Me.Label5.Text = "Otros Items"
            '
            'Label1
            '
            Me.Label1.AutoSize = True
            Me.Label1.Location = New System.Drawing.Point(4, 154)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(68, 13)
            Me.Label1.TabIndex = 21
            Me.Label1.Text = "Items Ventas"
            '
            'grdMovDocument
            '
            Me.grdMovDocument.DataMember = ""
            Me.grdMovDocument.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdMovDocument.Location = New System.Drawing.Point(7, 284)
            Me.grdMovDocument.Name = "grdMovDocument"
            Me.grdMovDocument.Size = New System.Drawing.Size(850, 72)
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
            Me.GroupBox2.Controls.Add(Me.txtOtros)
            Me.GroupBox2.Controls.Add(Me.Label10)
            Me.GroupBox2.Controls.Add(Me.txtTotal)
            Me.GroupBox2.Controls.Add(Me.txtTotFactura)
            Me.GroupBox2.Controls.Add(Me.Label8)
            Me.GroupBox2.Controls.Add(Me.Label7)
            Me.GroupBox2.Controls.Add(Me.cmdContabiliza)
            Me.GroupBox2.Controls.Add(Me.cmdFactura)
            Me.GroupBox2.Location = New System.Drawing.Point(7, 358)
            Me.GroupBox2.Name = "GroupBox2"
            Me.GroupBox2.Size = New System.Drawing.Size(850, 48)
            Me.GroupBox2.TabIndex = 19
            Me.GroupBox2.TabStop = False
            '
            'txtOtros
            '
            Me.txtOtros.Enabled = False
            Me.txtOtros.Location = New System.Drawing.Point(581, 17)
            Me.txtOtros.Name = "txtOtros"
            Me.txtOtros.Size = New System.Drawing.Size(80, 20)
            Me.txtOtros.TabIndex = 16
            Me.txtOtros.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'Label10
            '
            Me.Label10.AutoSize = True
            Me.Label10.Location = New System.Drawing.Point(485, 17)
            Me.Label10.Name = "Label10"
            Me.Label10.Size = New System.Drawing.Size(59, 13)
            Me.Label10.TabIndex = 15
            Me.Label10.Text = "Total Otros"
            '
            'txtTotal
            '
            Me.txtTotal.Enabled = False
            Me.txtTotal.Location = New System.Drawing.Point(747, 17)
            Me.txtTotal.Name = "txtTotal"
            Me.txtTotal.Size = New System.Drawing.Size(88, 20)
            Me.txtTotal.TabIndex = 5
            Me.txtTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'txtTotFactura
            '
            Me.txtTotFactura.Enabled = False
            Me.txtTotFactura.Location = New System.Drawing.Point(354, 17)
            Me.txtTotFactura.Name = "txtTotFactura"
            Me.txtTotFactura.Size = New System.Drawing.Size(94, 20)
            Me.txtTotFactura.TabIndex = 4
            Me.txtTotFactura.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'Label8
            '
            Me.Label8.AutoSize = True
            Me.Label8.Location = New System.Drawing.Point(683, 15)
            Me.Label8.Name = "Label8"
            Me.Label8.Size = New System.Drawing.Size(31, 13)
            Me.Label8.TabIndex = 3
            Me.Label8.Text = "Total"
            '
            'Label7
            '
            Me.Label7.AutoSize = True
            Me.Label7.Location = New System.Drawing.Point(254, 15)
            Me.Label7.Name = "Label7"
            Me.Label7.Size = New System.Drawing.Size(67, 13)
            Me.Label7.TabIndex = 2
            Me.Label7.Text = "Total Ventas"
            '
            'cmdContabiliza
            '
            Me.cmdContabiliza.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.cmdContabiliza.Enabled = False
            Me.cmdContabiliza.Location = New System.Drawing.Point(136, 18)
            Me.cmdContabiliza.Name = "cmdContabiliza"
            Me.cmdContabiliza.Size = New System.Drawing.Size(112, 23)
            Me.cmdContabiliza.TabIndex = 10
            Me.cmdContabiliza.Text = "Otros"
            Me.cmdContabiliza.UseVisualStyleBackColor = False
            '
            'cmdFactura
            '
            Me.cmdFactura.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.cmdFactura.Enabled = False
            Me.cmdFactura.Location = New System.Drawing.Point(18, 18)
            Me.cmdFactura.Name = "cmdFactura"
            Me.cmdFactura.Size = New System.Drawing.Size(112, 23)
            Me.cmdFactura.TabIndex = 9
            Me.cmdFactura.Text = "Ventas"
            Me.cmdFactura.UseVisualStyleBackColor = False
            '
            'grdFactura
            '
            Me.grdFactura.DataMember = ""
            Me.grdFactura.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdFactura.Location = New System.Drawing.Point(7, 174)
            Me.grdFactura.Name = "grdFactura"
            Me.grdFactura.Size = New System.Drawing.Size(850, 88)
            Me.grdFactura.TabIndex = 18
            Me.grdFactura.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle2})
            '
            'DataGridTableStyle2
            '
            Me.DataGridTableStyle2.DataGrid = Me.grdFactura
            Me.DataGridTableStyle2.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3, Me.DataGridTextBoxColumn4, Me.DataGridTextBoxColumn25, Me.DataGridTextBoxColumn5})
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
            Me.DataGridTextBoxColumn2.Format = ""
            Me.DataGridTextBoxColumn2.FormatInfo = Nothing
            Me.DataGridTextBoxColumn2.HeaderText = "Cliente"
            Me.DataGridTextBoxColumn2.Width = 150
            '
            'DataGridTextBoxColumn3
            '
            Me.DataGridTextBoxColumn3.Format = ""
            Me.DataGridTextBoxColumn3.FormatInfo = Nothing
            Me.DataGridTextBoxColumn3.HeaderText = "Producto"
            Me.DataGridTextBoxColumn3.Width = 150
            '
            'DataGridTextBoxColumn4
            '
            Me.DataGridTextBoxColumn4.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn4.Format = "###,###,###.00"
            Me.DataGridTextBoxColumn4.FormatInfo = Nothing
            Me.DataGridTextBoxColumn4.HeaderText = "Valor aplicado"
            Me.DataGridTextBoxColumn4.Width = 75
            '
            'DataGridTextBoxColumn25
            '
            Me.DataGridTextBoxColumn25.Format = "dd/MM/yyyy"
            Me.DataGridTextBoxColumn25.FormatInfo = Nothing
            Me.DataGridTextBoxColumn25.HeaderText = "Fecha"
            Me.DataGridTextBoxColumn25.Width = 75
            '
            'DataGridTextBoxColumn5
            '
            Me.DataGridTextBoxColumn5.Format = ""
            Me.DataGridTextBoxColumn5.FormatInfo = Nothing
            Me.DataGridTextBoxColumn5.HeaderText = "Id"
            Me.DataGridTextBoxColumn5.Width = 0
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.dptVence)
            Me.GroupBox1.Controls.Add(Me.Label12)
            Me.GroupBox1.Controls.Add(Me.cboMon)
            Me.GroupBox1.Controls.Add(Me.txtObservacion)
            Me.GroupBox1.Controls.Add(Me.Label6)
            Me.GroupBox1.Controls.Add(Me.Label4)
            Me.GroupBox1.Controls.Add(Me.txtValor)
            Me.GroupBox1.Controls.Add(Me.Label3)
            Me.GroupBox1.Controls.Add(Me.txtFactura)
            Me.GroupBox1.Controls.Add(Me.Label2)
            Me.GroupBox1.Controls.Add(Me.txtTasa)
            Me.GroupBox1.Controls.Add(Me.trm)
            Me.GroupBox1.Controls.Add(Me.dtpFecha)
            Me.GroupBox1.Controls.Add(Me.Label9)
            Me.GroupBox1.Controls.Add(Me.lblSupplierName)
            Me.GroupBox1.Controls.Add(Me.cmdSearch)
            Me.GroupBox1.Controls.Add(Me.txtSupplierCode)
            Me.GroupBox1.Controls.Add(Me.Label11)
            Me.GroupBox1.Location = New System.Drawing.Point(7, 4)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(850, 148)
            Me.GroupBox1.TabIndex = 17
            Me.GroupBox1.TabStop = False
            '
            'dptVence
            '
            Me.dptVence.CustomFormat = "dd/MM/yyyy"
            Me.dptVence.Enabled = False
            Me.dptVence.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dptVence.Location = New System.Drawing.Point(434, 17)
            Me.dptVence.Name = "dptVence"
            Me.dptVence.Size = New System.Drawing.Size(88, 20)
            Me.dptVence.TabIndex = 3
            '
            'Label12
            '
            Me.Label12.AutoSize = True
            Me.Label12.Location = New System.Drawing.Point(374, 18)
            Me.Label12.Name = "Label12"
            Me.Label12.Size = New System.Drawing.Size(38, 13)
            Me.Label12.TabIndex = 40
            Me.Label12.Text = "Vence"
            '
            'cboMon
            '
            Me.cboMon.Enabled = False
            Me.cboMon.Location = New System.Drawing.Point(605, 19)
            Me.cboMon.Name = "cboMon"
            Me.cboMon.Size = New System.Drawing.Size(56, 21)
            Me.cboMon.TabIndex = 4
            '
            'txtObservacion
            '
            Me.txtObservacion.Enabled = False
            Me.txtObservacion.Location = New System.Drawing.Point(124, 91)
            Me.txtObservacion.MaxLength = 4000
            Me.txtObservacion.Multiline = True
            Me.txtObservacion.Name = "txtObservacion"
            Me.txtObservacion.Size = New System.Drawing.Size(722, 52)
            Me.txtObservacion.TabIndex = 8
            '
            'Label6
            '
            Me.Label6.AutoSize = True
            Me.Label6.Location = New System.Drawing.Point(6, 98)
            Me.Label6.Name = "Label6"
            Me.Label6.Size = New System.Drawing.Size(78, 13)
            Me.Label6.TabIndex = 38
            Me.Label6.Text = "Observaciones"
            '
            'Label4
            '
            Me.Label4.AutoSize = True
            Me.Label4.Location = New System.Drawing.Point(527, 19)
            Me.Label4.Name = "Label4"
            Me.Label4.Size = New System.Drawing.Size(46, 13)
            Me.Label4.TabIndex = 34
            Me.Label4.Text = "Moneda"
            '
            'txtValor
            '
            Me.txtValor.Enabled = False
            Me.txtValor.Location = New System.Drawing.Point(124, 69)
            Me.txtValor.Name = "txtValor"
            Me.txtValor.Size = New System.Drawing.Size(100, 20)
            Me.txtValor.TabIndex = 99
            Me.txtValor.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'Label3
            '
            Me.Label3.AutoSize = True
            Me.Label3.Location = New System.Drawing.Point(6, 69)
            Me.Label3.Name = "Label3"
            Me.Label3.Size = New System.Drawing.Size(31, 13)
            Me.Label3.TabIndex = 29
            Me.Label3.Text = "Valor"
            '
            'txtFactura
            '
            Me.txtFactura.Enabled = False
            Me.txtFactura.Location = New System.Drawing.Point(124, 15)
            Me.txtFactura.MaxLength = 15
            Me.txtFactura.Name = "txtFactura"
            Me.txtFactura.Size = New System.Drawing.Size(94, 20)
            Me.txtFactura.TabIndex = 1
            '
            'Label2
            '
            Me.Label2.AutoSize = True
            Me.Label2.Location = New System.Drawing.Point(6, 15)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(43, 13)
            Me.Label2.TabIndex = 27
            Me.Label2.Text = "Factura"
            '
            'txtTasa
            '
            Me.txtTasa.Enabled = False
            Me.txtTasa.Location = New System.Drawing.Point(728, 19)
            Me.txtTasa.Name = "txtTasa"
            Me.txtTasa.Size = New System.Drawing.Size(100, 20)
            Me.txtTasa.TabIndex = 5
            Me.txtTasa.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'trm
            '
            Me.trm.AutoSize = True
            Me.trm.Location = New System.Drawing.Point(676, 19)
            Me.trm.Name = "trm"
            Me.trm.Size = New System.Drawing.Size(31, 13)
            Me.trm.TabIndex = 23
            Me.trm.Text = "TRM"
            '
            'dtpFecha
            '
            Me.dtpFecha.CustomFormat = "dd/MM/yyyy"
            Me.dtpFecha.Enabled = False
            Me.dtpFecha.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpFecha.Location = New System.Drawing.Point(280, 17)
            Me.dtpFecha.Name = "dtpFecha"
            Me.dtpFecha.Size = New System.Drawing.Size(88, 20)
            Me.dtpFecha.TabIndex = 2
            '
            'Label9
            '
            Me.Label9.AutoSize = True
            Me.Label9.Location = New System.Drawing.Point(224, 18)
            Me.Label9.Name = "Label9"
            Me.Label9.Size = New System.Drawing.Size(37, 13)
            Me.Label9.TabIndex = 21
            Me.Label9.Text = "Fecha"
            '
            'lblSupplierName
            '
            Me.lblSupplierName.AutoSize = True
            Me.lblSupplierName.Location = New System.Drawing.Point(367, 45)
            Me.lblSupplierName.Name = "lblSupplierName"
            Me.lblSupplierName.Size = New System.Drawing.Size(0, 13)
            Me.lblSupplierName.TabIndex = 20
            '
            'cmdSearch
            '
            Me.cmdSearch.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.cmdSearch.Enabled = False
            Me.cmdSearch.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdSearch.Location = New System.Drawing.Point(328, 39)
            Me.cmdSearch.Name = "cmdSearch"
            Me.cmdSearch.Size = New System.Drawing.Size(24, 24)
            Me.cmdSearch.TabIndex = 7
            Me.cmdSearch.Text = "..."
            Me.cmdSearch.UseVisualStyleBackColor = False
            '
            'txtSupplierCode
            '
            Me.txtSupplierCode.Enabled = False
            Me.txtSupplierCode.Location = New System.Drawing.Point(124, 41)
            Me.txtSupplierCode.Name = "txtSupplierCode"
            Me.txtSupplierCode.Size = New System.Drawing.Size(204, 20)
            Me.txtSupplierCode.TabIndex = 6
            '
            'Label11
            '
            Me.Label11.AutoSize = True
            Me.Label11.Location = New System.Drawing.Point(5, 40)
            Me.Label11.Name = "Label11"
            Me.Label11.Size = New System.Drawing.Size(56, 13)
            Me.Label11.TabIndex = 17
            Me.Label11.Text = "Proveedor"
            '
            'TabPrinter
            '
            Me.TabPrinter.Controls.Add(Me.btnPrint)
            Me.TabPrinter.Controls.Add(Me.btnExportar)
            Me.TabPrinter.Controls.Add(Me.PrintViewer)
            Me.TabPrinter.Location = New System.Drawing.Point(4, 22)
            Me.TabPrinter.Margin = New System.Windows.Forms.Padding(1, 2, 1, 2)
            Me.TabPrinter.Name = "TabPrinter"
            Me.TabPrinter.Size = New System.Drawing.Size(879, 381)
            Me.TabPrinter.TabIndex = 2
            Me.TabPrinter.Text = "Impresión"
            Me.TabPrinter.UseVisualStyleBackColor = True
            '
            'btnPrint
            '
            Me.btnPrint.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.btnPrint.Image = CType(resources.GetObject("btnPrint.Image"), System.Drawing.Image)
            Me.btnPrint.Location = New System.Drawing.Point(423, 0)
            Me.btnPrint.Name = "btnPrint"
            Me.btnPrint.Size = New System.Drawing.Size(18, 20)
            Me.btnPrint.TabIndex = 7
            Me.btnPrint.TextAlign = System.Drawing.ContentAlignment.TopLeft
            Me.btnPrint.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
            Me.btnPrint.UseVisualStyleBackColor = False
            '
            'btnExportar
            '
            Me.btnExportar.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.btnExportar.FlatStyle = System.Windows.Forms.FlatStyle.Popup
            Me.btnExportar.Image = CType(resources.GetObject("btnExportar.Image"), System.Drawing.Image)
            Me.btnExportar.Location = New System.Drawing.Point(402, 0)
            Me.btnExportar.Name = "btnExportar"
            Me.btnExportar.Size = New System.Drawing.Size(18, 20)
            Me.btnExportar.TabIndex = 6
            Me.btnExportar.UseVisualStyleBackColor = False
            '
            'PrintViewer
            '
            Me.PrintViewer.ActiveViewIndex = -1
            Me.PrintViewer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
            Me.PrintViewer.Cursor = System.Windows.Forms.Cursors.Default
            Me.PrintViewer.Dock = System.Windows.Forms.DockStyle.Fill
            Me.PrintViewer.Location = New System.Drawing.Point(0, 0)
            Me.PrintViewer.Margin = New System.Windows.Forms.Padding(4)
            Me.PrintViewer.Name = "PrintViewer"
            Me.PrintViewer.ShowExportButton = False
            Me.PrintViewer.ShowGroupTreeButton = False
            Me.PrintViewer.ShowPrintButton = False
            Me.PrintViewer.ShowRefreshButton = False
            Me.PrintViewer.Size = New System.Drawing.Size(879, 381)
            Me.PrintViewer.TabIndex = 0
            '
            'frmFacturaProveedor
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.tabListDetail)
            Me.Name = "frmFacturaProveedor"
            Me.Size = New System.Drawing.Size(887, 466)
            Me.Controls.SetChildIndex(Me.tabListDetail, 0)
            Me.tabListDetail.ResumeLayout(False)
            Me.TabList.ResumeLayout(False)
            Me.pnlGrilla.ResumeLayout(False)
            CType(Me.grdList, System.ComponentModel.ISupportInitialize).EndInit()
            Me.pnlCMDPrint.ResumeLayout(False)
            Me.TabDetalle.ResumeLayout(False)
            Me.TabDetalle.PerformLayout()
            CType(Me.grdMovDocument, System.ComponentModel.ISupportInitialize).EndInit()
            Me.GroupBox2.ResumeLayout(False)
            Me.GroupBox2.PerformLayout()
            CType(Me.grdFactura, System.ComponentModel.ISupportInitialize).EndInit()
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            Me.TabPrinter.ResumeLayout(False)
            Me.ResumeLayout(False)

        End Sub

#End Region

        Private Sub frmFacturaProveedor_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

            ' = Me.ParentForm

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
            ' moneda
            Dim objDatabase1 As New DataBaseCompV2.clsDbOperation
            objDatabase1.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase1.SPName = "sp_GetCoin"
            objParameters = New Collection
            objDatabase1.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

            Dim dsMon As DataSet
            If objDatabase1.ExecuteSP() Then
                dsMon = objDatabase1.Dataset
            Else
                Throw New System.Exception(objDatabase1.ErrorNumber.ToString +
                    " " + objDatabase1.ErrorDescription)
            End If

            Me.cboMon.DataSource = dsMon.Tables(0)
            Me.cboMon.DisplayMember = "IATACode"
            Me.cboMon.ValueMember = "IATACode"

            Dim oo As Object
            Dim ii As System.EventArgs
            dtpFecha_ValueChanged(oo, ii)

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

            dsComision = New DataSet
            Dim tblReaded As New DataTable("Impuesto")
            tblReaded.Columns.Add("impuesto", System.Type.GetType("System.String"))
            tblReaded.Columns.Add("signo", System.Type.GetType("System.String"))
            tblReaded.Columns.Add("valor", System.Type.GetType("System.Decimal"))
            tblReaded.Columns.Add("TaxId", System.Type.GetType("System.Int32"))
            tblReaded.Columns.Add("Id", System.Type.GetType("System.Int32"))
            tblReaded.Columns.Add("usuario", System.Type.GetType("System.String"))
            dsComision.Tables.Add(tblReaded)

            Dim tblReaded1 As New DataTable("Comision")
            tblReaded1.Columns.Add("valor", System.Type.GetType("System.Decimal"))
            tblReaded1.Columns.Add("Id", System.Type.GetType("System.Int32"))
            tblReaded1.Columns.Add("usuario", System.Type.GetType("System.String"))
            dsComision.Tables.Add(tblReaded1)

            'dsDeposito = New DataSet
            'Dim tblReaded2 As New DataTable("Deposito")
            'tblReaded2.Columns.Add("documento", System.Type.GetType("System.String"))
            'tblReaded2.Columns.Add("saldo", System.Type.GetType("System.Decimal"))
            'tblReaded2.Columns.Add("aplicado", System.Type.GetType("System.Decimal"))
            'tblReaded2.Columns.Add("Id", System.Type.GetType("System.Int32"))
            'tblReaded2.Columns.Add("usuario", System.Type.GetType("System.String"))
            'dsDeposito.Tables.Add(tblReaded2)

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
                    Me.txtTasa.Text = Format(CDec(Me.txtTasa.Text), "###,###,###.00")

                Else

                    Throw New System.Exception(objDatabase1.ErrorNumber.ToString +
                        " " + objDatabase1.ErrorDescription)

                End If
            End If

        End Sub

        Private Function getSupplier() As Boolean

            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.SPName = "sp_GetSupplierCXP"
            objParameters = New Collection
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

            AddParameter("@intId", DbType.Int32, mintThirdID, ParameterDirection.Input)
            AddParameter("@intSupplier", DbType.Int32, 0, ParameterDirection.InputOutput)
            AddParameter("@HandledSupportDoc", DbType.Boolean, False, ParameterDirection.InputOutput)
            If objDatabase.ExecuteSP(objParameters) Then

                mintSupplierID = objParameters.Item(2).Value

                mblnHandledSupportDoc = CBool(objParameters.Item(3).Value)
                If mblnHandledSupportDoc Then
                    MessageBox.Show("El proveedor " + Me.lblSupplierName.Text + " Maneja documento soporte" & " Por favor dirijase al modulo Documento Soporte")

                    Dim oo As Object
                    Dim ii As System.EventArgs
                    frmFacturaProveedor_Load(oo, ii)

                    tabListDetail.TabPages(1).Enabled = False

                    Return False
                Else
                    tabListDetail.TabPages(1).Enabled = True

                    Dim objCxP7 As New Tesoreria.clsNewCxP1
                    objCxP7.udlFile = gstrBackOfficeUDLName
                    objCxP7.AgencyBranchID = gintTravelAgencyBranchID
                    ResFE = objCxP7.LoadResFE()


                    'If ResFE.Length < 1 Then
                    '    MessageBox.Show("No existe una Resolución del Documento Soporte vigente.  Por favor valide la configuración.", "Cuentas por Pagar", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    '    blnFacturar = False
                    'End If

                    'Val1 = ValidateResFEInvoiceNumber()
                    'If Val1 = 1 Then
                    '    MessageBox.Show("El prefijo y rango del documento soporte configurados en la Resolución de Documento Soporte no coincide con los asignados en Administrador - Consecutivos", "Cuentas por Pagar", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    '    blnFacturar = False
                    '    Return False
                    'End If

                    'If Val1 = 2 Then
                    '    MessageBox.Show("Prefijo: El prefijo del documento soporte configurado en la Resolución de Documento Soporte no coincide con el asignado en Administrador - Consecutivos", "Cuentas por Pagar", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    '    blnFacturar = False
                    '    Return False
                    'End If

                    'If Val1 = 3 Then
                    '    MessageBox.Show("Numero: El rango del documento soporte configurado en la Resolución de de Documento Soporte no coincide con el asignado en Administrador - Consecutivos", "Cuentas por Pagar", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    '    blnFacturar = False
                    '    Return False
                    'End If
                End If
            Else

                Return True

            End If

        End Function
        Private Function ValidateResFEInvoiceNumber() As Integer
            Dim objCxP7 As New Tesoreria.clsNewCxP1
            objCxP7.udlFile = gstrBackOfficeUDLName
            objCxP7.AgencyBranchID = gintTravelAgencyBranchID
            Return objCxP7.ResFEInvoiceNumber

        End Function

        Private Sub txtSupplierCode_Leave(sender As Object, e As System.EventArgs) Handles txtSupplierCode.Leave
            If Me.txtSupplierCode.Text.Length > 0 Then
                Dim dsclient As DataSet
                Dim objDatabase As New DataBaseCompV2.clsDbOperation
                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objDatabase.SPName = "sp_ListProveedor"
                objParameters = New Collection
                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
                Dim DocumentNumber As String
                DocumentNumber = Me.txtSupplierCode.Text
                AddParameter("@strDocumentNumber", DbType.String, DocumentNumber, ParameterDirection.Input)
                AddParameter("@strFirstName", DbType.String, "%%", ParameterDirection.Input)
                AddParameter("@strLastName", DbType.String, "%%", ParameterDirection.Input)

                If objDatabase.ExecuteSP(objParameters) Then
                    dsclient = objDatabase.Dataset
                    If dsclient.Tables(0).Rows.Count = 0 Then   ' no existe el nit
                        'Dim oo As Object
                        'Dim ii As System.EventArgs
                        'cmdSearch_Click(oo, ii)
                        Me.cmdSearch.Focus()
                        Me.cmdSearch.PerformClick()
                    Else
                        Me.lblSupplierName.Text = IIf(dsclient.Tables(0).Rows(0).Item("DocumentTypeId") <> 4, dsclient.Tables(0).Rows(0).Item("LastName") & " " &
                            dsclient.Tables(0).Rows(0).Item("FirstName"), dsclient.Tables(0).Rows(0).Item("FirstName"))
                        mintThirdID = dsclient.Tables(0).Rows(0).Item("ID")
                        getSupplier()
                    End If

                Else

                    Me.cmdSearch.Focus()
                    Me.cmdSearch.PerformClick()

                End If

                dsclient = Nothing
                mobjThridParty = Nothing
            Else
                Me.cmdSearch.Focus()
                Me.cmdSearch.PerformClick()
            End If
        End Sub

        Private Sub txtSupplierCode_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSupplierCode.LostFocus

            'Dim dsclient As DataSet
            'Dim objDatabase As New DataBaseCompV2.clsDbOperation
            'objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            'objDatabase.SPName = "sp_ListProveedor"
            'objParameters = New Collection
            'objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

            'Dim DocumentNumber As String
            'Dim FirstName As String
            'Dim LastName As String

            'DocumentNumber = Me.txtSupplierCode.Text

            'AddParameter("@strDocumentNumber", DbType.String, DocumentNumber, ParameterDirection.Input)
            'AddParameter("@strFirstName", DbType.String, "%%", ParameterDirection.Input)
            'AddParameter("@strLastName", DbType.String, "%%", ParameterDirection.Input)

            'If objDatabase.ExecuteSP(objParameters) Then

            '  dsclient = objDatabase.Dataset

            '  If dsclient.Tables(0).Rows.Count = 0 Then   ' no existe el nit

            '    Dim oo As Object
            '    Dim ii As System.EventArgs
            '    cmdSearch_Click(oo, ii)

            '  Else

            '    Me.lblSupplierName.Text = dsclient.Tables(0).Rows(0).Item("LastName") & " " & _
            '                dsclient.Tables(0).Rows(0).Item("FirstName")
            '    mintThirdID = dsclient.Tables(0).Rows(0).Item("ID")
            '    getSupplier()

            '  End If

            'Else

            '  Dim oo As Object
            '  Dim ii As System.EventArgs
            '  cmdSearch_Click(oo, ii)

            'End If

            'dsclient = Nothing
            'mobjThridParty = Nothing

        End Sub

        Private Sub cmdSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSearch.Click

            mobjThridParty = New ThirdParties.clsThirdParties

            Dim objfrmSearchT As frmBuscaSupp
            objfrmSearchT = New frmBuscaSupp
            objfrmSearchT.objThirdParty = mobjThridParty
            'objfrmSearchT.ThirdPartyTypeID = 2

            objfrmSearchT.ShowDialog()

            If mobjThridParty.DocumentNumber <> Nothing Then

                Me.txtSupplierCode.Text = mobjThridParty.DocumentNumber
                Me.lblSupplierName.Text = IIf(mobjThridParty.DocumentTypeID <> 4, mobjThridParty.LastName & " " &
                mobjThridParty.FirstName, mobjThridParty.FirstName)
                mintThirdID = mobjThridParty.ID
                getSupplier()

            Else
                MsgBox("Debe seleccionar un tercero")
                'Me.txtSupplierCode.Focus()
            End If

            mobjThridParty = Nothing
            objfrmSearchT = Nothing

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
                    Call SaveDocument()
                Case 8 'Deshacer
                    Call NoEdition()
                    Me.tabListDetail.SelectedTab = Me.TabList
                Case 9 'Eliminar
                    Call DeleteDocument()
                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub

        Private Sub Search()
            Dim objBusca As New frmBuscaFacturaProveedor
            Dim blnSearchOK As Boolean = False

            Me.tabListDetail.SelectedTab = Me.TabList
            objBusca.ShowDialog()

            dsList = objBusca.dsEgreso
            blnSearchOK = objBusca.SearchOk

            If blnSearchOK = True Then

                If dsList.Tables(0).Rows.Count > 0 Then

                    Me.grdList.DataSource = dsList.Tables(0)
                    Me.grdList.TableStyles(0).MappingName = dsList.Tables(0).TableName

                    Me.grdList.TableStyles(0).GridColumnStyles(0).MappingName = "proveedor"
                    Me.grdList.TableStyles(0).GridColumnStyles(1).MappingName = "nombre"
                    Me.grdList.TableStyles(0).GridColumnStyles(2).MappingName = "factura"
                    Me.grdList.TableStyles(0).GridColumnStyles(3).MappingName = "fecha"
                    Me.grdList.TableStyles(0).GridColumnStyles(4).MappingName = "moneda"
                    Me.grdList.TableStyles(0).GridColumnStyles(5).MappingName = "valor"
                    Me.grdList.TableStyles(0).GridColumnStyles(6).MappingName = "apagar"
                    Me.grdList.TableStyles(0).GridColumnStyles(7).MappingName = "estado"
                    Me.grdList.TableStyles(0).GridColumnStyles(8).MappingName = "Id"
                    'Me.grdList.TableStyles(0).GridColumnStyles(9).MappingName = "HandledSupportDoc"
                    mintRowCount = dsList.Tables(0).Rows.Count - 1

                End If

            End If
            objBusca = Nothing

            If Me.grdList.VisibleRowCount > 0 Then

                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)

            End If

        End Sub

        Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)

            Dim oParam = New SqlClient.SqlParameter
            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)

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

            Me.txtFactura.Enabled = True
            Me.dtpFecha.Enabled = True
            Me.dptVence.Enabled = True
            Me.cboMon.Enabled = True
            Me.txtTasa.Enabled = True
            Me.txtSupplierCode.Enabled = True
            ' Me.txtValor.Enabled = True
            Me.cmdSearch.Enabled = True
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

            Me.txtFactura.Enabled = False
            Me.dtpFecha.Enabled = False
            Me.dptVence.Enabled = False
            Me.cboMon.Enabled = False
            Me.txtTasa.Enabled = False
            Me.txtSupplierCode.Enabled = False
            Me.txtValor.Enabled = False
            Me.cmdSearch.Enabled = False
            Me.txtObservacion.Enabled = False
            Me.cmdFactura.Enabled = False
            Me.cmdContabiliza.Enabled = False

        End Sub

        Private Sub NewDocument()

            tabListDetail.TabPages(1).Enabled = True

            If Me.dsCartera.Tables.Count <> 0 Then
                Me.dsCartera.Tables(0).Rows.Clear()
            End If

            If Me.dsModMovement Is Nothing Then
            Else
                Me.dsModMovement.CountableMovement.Rows.Clear()
            End If

            Me.grdFactura.DataSource = Nothing
            Me.grdMovDocument.DataSource = Nothing

            dsCarteraXaplicar = Nothing

            Edition()
            Me.txtFactura.Text = ""
            Me.txtObservacion.Text = ""
            Me.txtSupplierCode.Text = ""
            Me.txtValor.Text = "0.00"
            Me.txtTotFactura.Text = "0.00"
            Me.txtOtros.Text = "0.00"
            Me.txtTotal.Text = "0.00"
            Me.lblSupplierName.Text = ""
            Me.tabListDetail.SelectedTab = Me.TabDetalle
            Me.txtFactura.Focus()

        End Sub

        Private Sub cmdContabiliza_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdContabiliza.Click

            Dim objfrmCon As frmContabCXP
            objfrmCon = New frmContabCXP
            objfrmCon.fecDoc = Me.dtpFecha.Value

            If dsModMovement Is Nothing Then
                dsModMovement = New CountableMovement.dsCountableMovement
            End If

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

            objfrmCon.strNit = Me.txtSupplierCode.Text
            objfrmCon.strTercero = Me.lblSupplierName.Text
            objfrmCon.mintThirdID = mintThirdID
            objfrmCon.dsModMovement = Me.dsModMovement
            objfrmCon.origen = 1
            objfrmCon.ShowDialog()

            Me.intDiferencia = objfrmCon.diferencia
            If objfrmCon.diferencia <> 0 Then

                MessageBox.Show("Contabilización descuadrada",
                   "CXP", MessageBoxButtons.OK, MessageBoxIcon.Error)

            End If

            Me.dsModMovement = objfrmCon.dsModMovement
            TotalContab()

        End Sub

        Private Sub cmdFactura_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdFactura.Click
            Dim objfrmPag As frmItemFactura
            objfrmPag = New frmItemFactura
            objfrmPag.dsComision = Me.dsComision


            Try

                If dsCarteraXaplicar Is Nothing Then
                    Dim objCxP As New Tesoreria.clsNewCxP1
                    objCxP.udlFile = gstrBackOfficeUDLName
                    objCxP.AgencyBranchID = gintTravelAgencyBranchID
                    objCxP.ThirdPartyID = mintThirdID   'mintSupplierID
                    objCxP.Moneda = Me.cboMon.SelectedValue
                    objCxP.VentaXAplicar()
                    dsCarteraXaplicar = objCxP.Pagos
                    objfrmPag.dsCartera = dsCarteraXaplicar
                Else

                    If grdFactura.CurrentCell.RowNumber = 0 And Me.grdFactura.VisibleRowCount = 1 Then
                        Dim objCxP As New Tesoreria.clsNewCxP1
                        objCxP.udlFile = gstrBackOfficeUDLName
                        objCxP.AgencyBranchID = gintTravelAgencyBranchID
                        objCxP.ThirdPartyID = mintThirdID
                        objCxP.Moneda = Me.cboMon.SelectedValue
                        objCxP.VentaXAplicar()
                        dsCarteraXaplicar = objCxP.Pagos
                        objfrmPag.dsCartera = dsCarteraXaplicar
                    End If
                    objfrmPag.dsCartera = dsCarteraXaplicar
                    objfrmPag.dsAplicado = dsCartera
                End If
                If objfrmPag.dsCartera.Tables(0).Rows.Count > 0 Then
                    objfrmPag.strProveedor = Me.lblSupplierName.Text
                    objfrmPag.strMoneda = Me.cboMon.SelectedValue
                    objfrmPag.ShowDialog()
                    dsCarteraXaplicar = objfrmPag.dsCartera
                    dsCartera = objfrmPag.dsAplicado
                    TotalAplicado()
                    Me.grdFactura.DataSource = dsCartera.Tables(0)
                    Me.grdFactura.TableStyles(0).MappingName = dsCartera.Tables(0).TableName
                    Me.grdFactura.TableStyles(0).GridColumnStyles(0).MappingName = "factura"
                    Me.grdFactura.TableStyles(0).GridColumnStyles(1).MappingName = "cliente"
                    Me.grdFactura.TableStyles(0).GridColumnStyles(2).MappingName = "producto"
                    Me.grdFactura.TableStyles(0).GridColumnStyles(3).MappingName = "ValorAplicado"
                    Me.grdFactura.TableStyles(0).GridColumnStyles(4).MappingName = "fecha"
                    Me.grdFactura.TableStyles(0).GridColumnStyles(5).MappingName = "Id"
                Else

                    MessageBox.Show("Este proveedor no tiene facturas pendiente de pagar", "CXP", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Me.txtSupplierCode.Focus()
                End If
            Catch ex As Exception
                MessageBox.Show("Error " & ex.Message, "CXP", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub TotalContab()
            Dim decTotalconCredito As Decimal = 0
            Dim decTotalconDebito As Decimal = 0
            Dim row As DataRow

            For Each row In Me.dsModMovement.CountableMovement.Rows
                If Not row.RowState = DataRowState.Deleted And
                  row.Item("TransactionID") = 2 Then

                    decTotalconCredito += CDec(row.Item("Value"))
                End If

                If Not row.RowState = DataRowState.Deleted And
                              row.Item("TransactionID") = 1 Then

                    decTotalconDebito -= CDec(row.Item("Value"))
                End If
            Next

            If decTotalconCredito = (decTotalconDebito * -1) Then
                Me.txtValor.Text = decTotalconCredito + Me.txtTotFactura.Text
            Else
                Me.txtValor.Text = decTotalconCredito + decTotalconDebito + Me.txtTotFactura.Text
            End If

            If Me.txtValor.Text < 0 Then
                MessageBox.Show("Error, las cuentas de costo débito son mayores al crédito",
                    "CXP", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If

            Me.txtValor.Text = Format(CDec(Me.txtValor.Text), "###,###,###.00")
            Me.txtOtros.Text = decTotalconCredito + decTotalconDebito
            Me.txtOtros.Text = Format(CDec(Me.txtOtros.Text), "###,###,###.00")
        End Sub

        Private Sub TotalAplicado()

            decTotalAplicado = 0
            Dim row As DataRow
            For Each row In dsCartera.Tables(0).Rows
                If Not row.RowState = DataRowState.Deleted Then
                    decTotalAplicado += CDec(row.Item("ValorAplicado"))
                End If
            Next

            Me.txtValor.Text = decTotalAplicado + Me.txtOtros.Text
            Me.txtValor.Text = Format(Val(Me.txtValor.Text), "###,###,###.00")
            Me.txtTotFactura.Text = decTotalAplicado
            Me.txtTotFactura.Text = Format(Val(Me.txtTotFactura.Text), "###,###,###.00")

        End Sub

        Private Sub tabListDetail_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles tabListDetail.Click

            ' solo visualización detalle, poner que la grilla tenga registro
            If Me.tabListDetail.SelectedTab.Name = "TabDetalle" And
                Me.grdList.VisibleRowCount > 0 Then

                gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
                gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
                gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
                gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)

                Dim objCxP As New Tesoreria.clsNewCxP1
                objCxP.udlFile = gstrBackOfficeUDLName

                ' Id, esto sustituir en pagos por workrow
                Dim workRow() As DataRow
                workRow = dsList.Tables(0).Select("Id='" &
                   Me.grdList.Item(Me.grdList.CurrentCell.RowNumber, 8) &
                   "'")
                objCxP.Busqueda = workRow(0).Item("Id")
                workRow = Nothing
                '

                Dim dsEdicion As New DataSet
                objCxP.LoadFacturaProveedor()
                dsEdicion = objCxP.Pagos

                If dsEdicion.Tables(0).Rows.Count > 0 Then

                    Me.txtFactura.Text = dsEdicion.Tables(0).Rows(0).Item("factura")
                    Me.dtpFecha.Value = dsEdicion.Tables(0).Rows(0).Item("fecha")
                    Me.dptVence.Value = dsEdicion.Tables(0).Rows(0).Item("Fechaven")
                    Me.cboMon.SelectedValue = dsEdicion.Tables(0).Rows(0).Item("moneda")

                    'Me.txtTasa.Enabled = dsEdicion.Tables(0).Rows(0).Item("")

                    Me.txtSupplierCode.Text = dsEdicion.Tables(0).Rows(0).Item("proveedor")
                    Me.lblSupplierName.Text = dsEdicion.Tables(0).Rows(0).Item("nombre")
                    Me.txtValor.Text = dsEdicion.Tables(0).Rows(0).Item("valor")
                    Me.txtValor.Text = Format(Val(Me.txtValor.Text), "###,###,###.00")
                    If IsDBNull(dsEdicion.Tables(0).Rows(0).Item("Observation")) Then
                        Me.txtObservacion.Text = ""
                    Else
                        Me.txtObservacion.Text = dsEdicion.Tables(0).Rows(0).Item("Observation")
                    End If

                    Me.grdFactura.DataSource = dsEdicion.Tables(1)
                    Me.grdFactura.TableStyles(0).MappingName = dsEdicion.Tables(1).TableName
                    Me.grdFactura.TableStyles(0).GridColumnStyles(0).MappingName = "factura"
                    Me.grdFactura.TableStyles(0).GridColumnStyles(1).MappingName = "cliente"
                    Me.grdFactura.TableStyles(0).GridColumnStyles(2).MappingName = "producto"
                    Me.grdFactura.TableStyles(0).GridColumnStyles(3).MappingName = "ValorAplicado"
                    Me.grdFactura.TableStyles(0).GridColumnStyles(4).MappingName = "fecha"
                    Me.grdFactura.TableStyles(0).GridColumnStyles(5).MappingName = "Id"


                    Me.grdMovDocument.DataSource = dsEdicion.Tables(2)
                    Me.grdMovDocument.TableStyles(0).MappingName = dsEdicion.Tables(2).TableName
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

            If Me.grdList.VisibleRowCount > 0 And
                Me.tabListDetail.SelectedTab.Name = "TabList" Then

                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)

            End If

        End Sub

        Private Sub valDeposito()

            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.SPName = "sp_GetDepositCXP"
            objParameters = New Collection
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

            AddParameter("@intId", DbType.Int32, mintThirdID, ParameterDirection.Input)
            AddParameter("@strMoneda", DbType.String, Me.cboMon.SelectedValue, ParameterDirection.Input)
            AddParameter("@usuario", DbType.String, gstrUsuario, ParameterDirection.Input)


            If objDatabase.ExecuteSP(objParameters) Then

                Me.dsDeposito = objDatabase.Dataset

                If dsDeposito.Tables(0).Rows.Count > 0 Then

                    Dim objfrmDep As frmAplicaDepositoCXP
                    objfrmDep = New frmAplicaDepositoCXP
                    objfrmDep.dsDeposito = Me.dsDeposito
                    objfrmDep.totalVal = Me.txtValor.Text
                    objfrmDep.ShowDialog()
                    Me.dsDeposito = objfrmDep.dsDeposito
                    objfrmDep = Nothing

                End If

            Else

                Throw New System.Exception(objDatabase.ErrorNumber.ToString +
                    " " + objDatabase.ErrorDescription)

            End If

        End Sub

        Private Sub SaveDocument()
            Dim strMessage As String
            Dim msgResult As MsgBoxResult
            If Not blnFacturar Then
                If ResFE.Length < 1 Then
                    MessageBox.Show("No existe una Resolución del Documento Soporte vigente.  Por favor valide la configuración.", "Cuentas por Pagar", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If
                Val1 = ValidateResFEInvoiceNumber()
                If Val1 = 1 Then
                    MessageBox.Show("El prefijo y rango del documento soporte configurados en la Resolución de Documento Soporte no coincide con los asignados en Administrador - Consecutivos", "Cuentas por Pagar", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If

                If Val1 = 2 Then
                    MessageBox.Show("Prefijo: El prefijo del documento soporte configurado en la Resolución de Documento Soporte no coincide con el asignado en Administrador - Consecutivos", "Cuentas por Pagar", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If

                If Val1 = 3 Then
                    MessageBox.Show("Numero: El rango del documento soporte configurado en la Resolución de de Documento Soporte no coincide con el asignado en Administrador - Consecutivos", "Cuentas por Pagar", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If
            End If
            If Me.txtFactura.Text = "" Then
                MessageBox.Show("Debe digitar el número de documento",
                    "CXP", MessageBoxButtons.OK, MessageBoxIcon.Warning)

                Me.txtFactura.Focus()
                Exit Sub
            End If

            ' validamos que el numero de factura no exista en el mismo dia
            Dim objCxP7 As New Tesoreria.clsNewCxP1
            objCxP7.udlFile = gstrBackOfficeUDLName
            objCxP7.InitialDate = Me.dtpFecha.Value
            objCxP7.DocumentNumber = Me.txtFactura.Text
            objCxP7.ThirdPartyID = mintThirdID

            Try
                strMessage = objCxP7.ValidaNumero
                Select Case strMessage
                    Case "El documento ya esta asociado a un proveedor"
                        msgResult = MsgBox("El documento ya esta asociado al proveedor. ¿Desea continuar con la operación?", MsgBoxStyle.YesNo, Me.Text)
                        If msgResult = MsgBoxResult.No Then
                            Exit Sub
                        End If
                    Case "SI"
                    Case Else
                        MessageBox.Show(strMessage, "CXP", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        Exit Sub
                End Select
            Catch ex As Exception
                MessageBox.Show("No se pudo validar el número del documento",
                    "CXP", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End Try

            If Me.dtpFecha.Value < datInitial1 Then
                MessageBox.Show("Fecha menor al cierre",
                    "CXP", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

            If Me.dsCartera.Tables.Count = 0 And Me.dsModMovement Is Nothing Then
                MessageBox.Show("Faltan datos",
                   "CXP", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

            '' adicionar validaciones de datos antes de guardar
            If mintThirdID = 0 Or Me.txtTasa.Text = 0 Or Me.txtValor.Text < 0 Or
                Me.txtValor.Text = 0 Or Me.txtSupplierCode.Text = "" Or
                Me.txtObservacion.Text = "" Or Me.intDiferencia <> 0 Then

                MessageBox.Show("Faltan datos",
                    "CXP", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub

            End If

            Try

                valDeposito()

            Catch ex As Exception

                MessageBox.Show("No se pudo validar los depósitos",
                    "CXP", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub

            End Try

            Dim objCxP As New Tesoreria.clsNewCxP1
            objCxP.udlFile = gstrBackOfficeUDLName
            objCxP.ThirdPartyID = mintThirdID
            objCxP.InitialDate = Me.dtpFecha.Value
            objCxP.Vence = Me.dptVence.Value
            objCxP.TRM = Me.txtTasa.Text
            objCxP.Moneda = Me.cboMon.SelectedValue

            objCxP.Valor = Me.txtValor.Text
            objCxP.Observacion = Me.txtObservacion.Text


            If Me.dsModMovement Is Nothing Then
                Me.dsModMovement = New CountableMovement.dsCountableMovement
            End If

            If Me.dsCartera.Tables.Count = 0 Then

                Dim tblReaded As New DataTable("Aplicado")
                tblReaded.Columns.Add("factura", System.Type.GetType("System.String"))
                tblReaded.Columns.Add("cliente", System.Type.GetType("System.String"))
                tblReaded.Columns.Add("producto", System.Type.GetType("System.String"))
                tblReaded.Columns.Add("tarifa", System.Type.GetType("System.Decimal"))
                tblReaded.Columns.Add("total", System.Type.GetType("System.Decimal"))
                tblReaded.Columns.Add("fecha", System.Type.GetType("System.DateTime"))
                tblReaded.Columns.Add("ValorAplicado", System.Type.GetType("System.Decimal"))
                tblReaded.Columns.Add("Id", System.Type.GetType("System.Int32"))
                tblReaded.Columns.Add("usuario", System.Type.GetType("System.String"))
                Me.dsCartera.Tables.Add(tblReaded)

            End If

            objCxP.Pagos = Me.dsCartera
            objCxP.Contab = Me.dsModMovement
            objCxP.Comision = Me.dsComision
            objCxP.AgencyBranchID = gintTravelAgencyBranchID
            objCxP.Usuario = gstrUsuario
            objCxP.Deposito = Me.dsDeposito
            objCxP.DocumentNumber = Me.txtFactura.Text  ' factura

            Dim strResul As String

            Try

                strResul = objCxP.SaveFacCXP(gstrUsuario)

                If strResul <> "ERROR" And strResul <> "ERROR Contabilización descuadrada" Then

                    MessageBox.Show("Factura generada ",
                        "CXP", MessageBoxButtons.OK, MessageBoxIcon.Information)




                Else
                    MessageBox.Show(strResul,
                        "CXP", MessageBoxButtons.OK, MessageBoxIcon.Error)

                End If

            Catch ex As Exception

                strResul = ex.Message
                MessageBox.Show("Error al guardar " & strResul,
                   "CXP", MessageBoxButtons.OK, MessageBoxIcon.Error)

            End Try


            NoEdition()
            Me.tabListDetail.SelectedTab = Me.TabList

            ' traer de la busqueda
            Dim objCxP1 As New Tesoreria.clsNewCxP1
            objCxP1.udlFile = gstrBackOfficeUDLName
            objCxP1.AgencyBranchID = gintTravelAgencyBranchID
            objCxP1.AnulaCheque = False
            objCxP1.Busqueda = 1


            Try

                objCxP1.SearchFProveedor()
                dsList = objCxP1.Pagos

                Me.grdList.DataSource = dsList.Tables(0)
                Me.grdList.TableStyles(0).MappingName = dsList.Tables(0).TableName
                Me.grdList.TableStyles(0).GridColumnStyles(0).MappingName = "proveedor"
                Me.grdList.TableStyles(0).GridColumnStyles(1).MappingName = "nombre"
                Me.grdList.TableStyles(0).GridColumnStyles(2).MappingName = "factura"
                Me.grdList.TableStyles(0).GridColumnStyles(3).MappingName = "fecha"
                Me.grdList.TableStyles(0).GridColumnStyles(4).MappingName = "moneda"
                Me.grdList.TableStyles(0).GridColumnStyles(5).MappingName = "valor"
                Me.grdList.TableStyles(0).GridColumnStyles(6).MappingName = "apagar"
                Me.grdList.TableStyles(0).GridColumnStyles(7).MappingName = "estado"
                Me.grdList.TableStyles(0).GridColumnStyles(8).MappingName = "Id"
                'Me.grdList.TableStyles(0).GridColumnStyles(9).MappingName = "HandledSupportDoc"
                mintRowCount = dsList.Tables(0).Rows.Count - 1

                Me.cmdPrint_Click(Nothing, Nothing)
            Catch ex As Exception

                MsgBox("Error al listar " & ex.Message)

            End Try

        End Sub

        Private Sub DeleteDocument()
            If Me.grdList.VisibleRowCount > 0 Then
                If Me.grdList.Item(Me.grdList.CurrentCell.RowNumber, 7) = "Anulado" Then
                    MessageBox.Show("Documento anulado",
                        "CXP", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If

                If MessageBox.Show("Desea anular la factura " &
                    Me.grdList.Item(Me.grdList.CurrentCell.RowNumber, 2),
                    "CXP", MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning) = DialogResult.No Then
                    Exit Sub
                End If

                If CDate(Me.grdList.Item(Me.grdList.CurrentCell.RowNumber, 3)) < datInitial1 Then
                    MessageBox.Show("No se puede anular la factura ya hay cierre contable",
                                "CXP", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If

                Dim objCxP As New Tesoreria.clsNewCxP1
                objCxP.udlFile = gstrBackOfficeUDLName
                objCxP.Egreso = Me.grdList.Item(Me.grdList.CurrentCell.RowNumber, 8)

                Dim strResul As String
                strResul = objCxP.AnulaFactura()

                If strResul = "" Then

                    MessageBox.Show("Factura anulada ",
                        "CXP", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Me.grdList.Item(Me.grdList.CurrentCell.RowNumber, 7) = "Anulado"
                Else
                    MessageBox.Show(strResul,
                        "CXP", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            End If

        End Sub

        Private Sub txtValor_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtValor.TextChanged

            If Me.txtValor.Text.Length > 0 Then

                Try
                    Format(CDec(Me.txtValor.Text), "###,###,###.00")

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
                    Format(CDec(Me.txtTasa.Text), "###,###.00")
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

        Private Sub cmdPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdPrint.Click

            Dim enResult As Windows.Forms.DialogResult
            Dim ofrmPrintInvoice As frmPrintSupllierInvoiceRange
            Dim invoiceId As Integer
            Dim InvoiceNumber As String
            Dim dr() As DataRow
            Dim DocId As Integer
            Dim decMonto As Decimal
            Dim strCoin As String
            Dim strSupplierName As String
            Dim strSupportDoc As String
            If grdList.VisibleRowCount > 0 Then

                If Not IsNothing(grdList.CurrentCell) Then
                    strSupplierName = grdList.Item(grdList.CurrentCell.RowNumber, 1)
                    InvoiceNumber = grdList.Item(grdList.CurrentCell.RowNumber, 2)
                    decMonto = grdList.Item(grdList.CurrentCell.RowNumber, 5)
                    strCoin = grdList.Item(grdList.CurrentCell.RowNumber, 4)
                    invoiceId = grdList.Item(grdList.CurrentCell.RowNumber, 8)
                    'strSupportDoc = grdList.Item(grdList.CurrentCell.RowNumber, 9)

                    ' ver que tiene este dataset, es el list de CXP.clsCXP
                    'dr = dsBillsSuppliers.Tables(0).Select("InvoiceNumber='" & InvoiceNumber & "'")

                    MontoLetras = ValorLetras(decMonto, strCoin)

                    'If dr.GetLength(0) > 0 Then
                    'invoiceId = dr(0).Item("Id")
                    PrintItemInvoice(invoiceId, InvoiceNumber, MontoLetras, strSupplierName)
                    If mblnHandledSupportDoc Then
                        PrintItemSupportDoc(invoiceId)
                    End If
                    If Not String.IsNullOrEmpty(strSupportDoc) Then
                        PrintItemSupportDoc(invoiceId)
                    End If
                Else
                    MessageBox.Show("No se encontro una factura seleccionada", "Impresion Facturas", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
                End If
                'End If


            End If

        End Sub

        Private Function PrintItemInvoice(ByVal Id As Integer, ByVal InvoiceID As String, ByVal Monto As String, ByVal SupplierName As String)
            rptReportFac = New Integra_Report.Integra_report.ReportDocument
            Dim oCrParam As New CrystalDecisions.Shared.ParameterField
            Dim MyTable As CrystalDecisions.CrystalReports.Engine.Table
            Dim myLogin As CrystalDecisions.Shared.TableLogOnInfo

            Try
                rptReportFac.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\CxP\rptSupplierInvoiceReport.rpt")
                rptReportFac.SetDatabaseLogon(gstrDBUser, gstrDBPassword, gstrDBServerName, gstrDBName)
                rptReportFac.Refresh()
                rptReportFac.SetParameterValue("InvoiceNumber", InvoiceID)
                rptReportFac.SetParameterValue("SupplierName", SupplierName)
                rptReportFac.SetParameterValue("MontoLetras", Monto)
                rptReportFac.SetParameterValue("Id", Id)
            Catch ex As Exception
                MessageBox.Show("Imposible Generar Reporte", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try

            For Each MyTable In rptReportFac.Database.Tables
                myLogin = MyTable.LogOnInfo
                myLogin.ConnectionInfo.Password = gstrDBPassword
                myLogin.ConnectionInfo.UserID = gstrDBUser
                MyTable.ApplyLogOnInfo(myLogin)
            Next

            Me.PrintViewer.DisplayToolbar = True
            PrintViewer.ReportSource = rptReportFac
            PrintViewer.ParameterFieldInfo = rptReportFac.ParameterFields
            tabListDetail.SelectedTab = TabPrinter


            'Dim objfrmReportView As frmReportView
            'objfrmReportView = New frmReportView
            'objfrmReportView.Tittle = Me.Tittle
            'objfrmReportView.Source = rptReport
            'objfrmReportView.EnableOnlyPdf = True
            ''objfrmReportView.crvReportView.RefreshReport()
            'objfrmReportView.Show()
        End Function
        Private Function PrintItemSupportDoc(ByVal InvoiceID As Integer)
            rptReportSupp = New Integra_Report.Integra_report.ReportDocument
            Dim oCrParam As New CrystalDecisions.Shared.ParameterField
            Dim MyTable As CrystalDecisions.CrystalReports.Engine.Table
            Dim myLogin As CrystalDecisions.Shared.TableLogOnInfo

            Try
                rptReportSupp.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\CxP\rptSupportDocument.rpt")
                rptReportSupp.SetDatabaseLogon(gstrDBUser, gstrDBPassword, gstrDBServerName, gstrDBName)
                rptReportSupp.Refresh()
                rptReportSupp.SetParameterValue("InvoiceID", InvoiceID)
                rptReportSupp.SetParameterValue("TravelAgyBranchId", gintTravelAgencyBranchID)
            Catch ex As Exception
                MessageBox.Show("Imposible Generar Reporte", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try

            For Each MyTable In rptReportSupp.Database.Tables
                myLogin = MyTable.LogOnInfo
                myLogin.ConnectionInfo.Password = gstrDBPassword
                myLogin.ConnectionInfo.UserID = gstrDBUser
                MyTable.ApplyLogOnInfo(myLogin)
            Next

            'Me.PrintViewerSupportDoc.DisplayToolbar = True
            'PrintViewerSupportDoc.ReportSource = rptReportSupp
            'PrintViewerSupportDoc.ParameterFieldInfo = rptReportSupp.ParameterFields
            'tabListDetail.SelectedTab = TabPrinterSupportDoc
        End Function
        Private Sub txtFactura_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtFactura.LostFocus
            'If Me.txtFactura.Text = "" Then
            '  MessageBox.Show("Debe digitar el número de documento", _
            '      "CXP", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            '  Me.txtFactura.Focus()
            '  Exit Sub
            'End If
        End Sub

        Private Sub dptVence_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles dptVence.Leave
            If dptVence.Value < Me.dtpFecha.Value Then
                MessageBox.Show("La Fecha de Vencimiento debe ser mayor a la fecha de la factura",
                         "CXP", MessageBoxButtons.OK, MessageBoxIcon.Warning)

                Me.dptVence.Focus()
            End If
        End Sub

        Private Sub txtSupplierCode_TextChanged(sender As System.Object, e As System.EventArgs) Handles txtSupplierCode.TextChanged

        End Sub

        Private Sub dptVence_ValueChanged(sender As System.Object, e As System.EventArgs) Handles dptVence.ValueChanged

        End Sub

        Private Sub btnExportar_Click(sender As Object, e As EventArgs) Handles btnExportar.Click
            Try
                _enableOnlyPdf = True
                If (_enableOnlyPdf) Then
                    rptReportFac.ExportOptions.ExportFormatType = ExportFormatType.PortableDocFormat
                    Dim savePdfDialog As New SaveFileDialog
                    savePdfDialog.Filter = "Formato Pdf|*.pdf"
                    If (savePdfDialog.ShowDialog() = DialogResult.OK) And (savePdfDialog.FileName.Trim().Length <> 0) Then
                        Dim fileName As String = savePdfDialog.FileName
                        If (fileName.IndexOf("pdf") = -1) Then
                            fileName = fileName & ".pdf"
                        End If
                        rptReportFac.ExportToDisk(ExportFormatType.PortableDocFormat, fileName)
                        MessageBox.Show("Exportacion Completa", "Reportes", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    End If
                Else

                    Me.PrintViewer.ExportReport()

                End If

            Catch ex As Exception
                MessageBox.Show("Imposible Exportar Reporte", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try

        End Sub

        Private Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click
            Me.PrintDocument(Me.PrintViewer.ReportSource, "Amadeus")
        End Sub

        Private Sub PrintDocument(ByVal report As ReportDocument, ByVal Paper As Object)
            Dim PaperDefault As New PrintDocument
            Dim NamePaper As String
            NamePaper = PaperDefault.PrinterSettings.DefaultPageSettings.PaperSize.PaperName

            Dim Print As New PrintToPrint
            'Print.End_.Value = report.FormatEngine.GetLastPageNumber(New CrystalDecisions.Shared.ReportPageRequestContext) - 1
            Print.End_.Value = 1
            Print.ShowDialog()

            If Print.Ok Then
                If NamePaper = Print.PaperDefault Then
                    report.PrintOptions.PrinterName = Print.PrintDefault
                    report.PrintToPrinter(Print.copias.Value, Print.Coll.Checked, Print.Init.Value, Print.End_.Value)
                Else
                    If MsgBox("No existe el papel definido para impresión, o este no esta como defecto " &
                        Chr(13) & "Puede que la impresion no coincida con el formato, Realmente desea imprimir?", MsgBoxStyle.YesNo, "Papel No definido") = MsgBoxResult.Yes Then
                        report.PrintOptions.PrinterName = Print.PrintDefault
                        report.PrintToPrinter(Print.copias.Value, Print.Coll.Checked, Print.Init.Value, Print.End_.Value)
                    End If

                End If


            End If

        End Sub

        Private Sub btnPrintSUpp_Click(sender As Object, e As EventArgs)
            'Me.PrintDocumentSupport(Me.PrintViewerSupportDoc.ReportSource, "Amadeus")
        End Sub
        Private Sub PrintDocumentSupport(ByVal report As ReportDocument, ByVal Paper As Object)
            Dim PaperDefault As New PrintDocument
            Dim NamePaper As String
            NamePaper = PaperDefault.PrinterSettings.DefaultPageSettings.PaperSize.PaperName

            Dim Print As New PrintToPrint
            'Print.End_.Value = report.FormatEngine.GetLastPageNumber(New CrystalDecisions.Shared.ReportPageRequestContext) - 1
            Print.End_.Value = 1
            Print.ShowDialog()

            If Print.Ok Then
                If NamePaper = Print.PaperDefault Then
                    report.PrintOptions.PrinterName = Print.PrintDefault
                    report.PrintToPrinter(Print.copias.Value, Print.Coll.Checked, Print.Init.Value, Print.End_.Value)
                Else
                    If MsgBox("No existe el papel definido para impresión, o este no esta como defecto " &
                        Chr(13) & "Puede que la impresion no coincida con el formato, Realmente desea imprimir?", MsgBoxStyle.YesNo, "Papel No definido") = MsgBoxResult.Yes Then
                        report.PrintOptions.PrinterName = Print.PrintDefault
                        report.PrintToPrinter(Print.copias.Value, Print.Coll.Checked, Print.Init.Value, Print.End_.Value)
                    End If

                End If


            End If

        End Sub

        Private Sub btnExportSUpp_Click(sender As Object, e As EventArgs)
            Try
                _enableOnlyPdf = True
                If (_enableOnlyPdf) Then
                    rptReportSupp.ExportOptions.ExportFormatType = ExportFormatType.PortableDocFormat
                    Dim savePdfDialog As New SaveFileDialog
                    savePdfDialog.Filter = "Formato Pdf|*.pdf"
                    If (savePdfDialog.ShowDialog() = DialogResult.OK) And (savePdfDialog.FileName.Trim().Length <> 0) Then
                        Dim fileName As String = savePdfDialog.FileName
                        If (fileName.IndexOf("pdf") = -1) Then
                            fileName = fileName & ".pdf"
                        End If
                        rptReportSupp.ExportToDisk(ExportFormatType.PortableDocFormat, fileName)
                        MessageBox.Show("Exportacion Completa", "Reportes", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    End If
                Else

                    'Me.PrintViewerSupportDoc.ExportReport()

                End If

            Catch ex As Exception
                MessageBox.Show("Imposible Exportar Reporte", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try
        End Sub
    End Class
End Namespace

