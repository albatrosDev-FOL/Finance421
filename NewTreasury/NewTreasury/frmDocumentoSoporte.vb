Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports CXP_IO.CXP_IO
Imports System.IO
Imports CrystalDecisions.CrystalReports.Engine
Imports System.Drawing.Printing
Imports CrystalDecisions.Shared
Imports Tesoreria.Tesoreria
Imports appAgyBranchParameter

Namespace NewTreasury
    Public Class frmDocumentoSoporte
        Inherits IntegraMenuUserC.ucIntegraBase
        Public Event Desechar(ByVal TagID As Integer)
        Private _enableOnlyPdf As Boolean = False
        Private objDatabase As DataBaseCompV2.clsDbOperation
        Private objParameters As Collection

        'Variable Documento Soporte
        Private oParams As Collection
        Private dsFile As DataSet
        Private mIntActualElement As Integer
        Private mdsTaxesDetail As DataSet
        Private mdsPaymentDetail As DataSet
        Private mdsProductsDocument As DataSet
        Private mintIdProduct As Integer
        Private ValorProducto As String
        Private ValorImpuesto As String
        Private ValorNetoproducto As String
        Private NameProduct As String
        Private Validation As Boolean
        Private TaxesByProduct As Decimal
        Private tipo As Integer = 0
        Private IdPritingInvoiceDocSup As String
        Private PDFFile As Byte()
        Private strNombrePDF As String




        Private objDateOfClosing As CountableMovement.clDateOfClosing
        Private rptReportFac As Integra_Report.Integra_report.ReportDocument
        Private rptReportSupp As Integra_Report.Integra_report.ReportDocument
        Private rptReportNoteDocSupp As Integra_Report.Integra_report.ReportDocument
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
        'Dim dsInvoice As DataSet
        Private mintInvoiceID As Integer
        Friend WithEvents pnlGrilla As Panel
        Friend WithEvents pnlCMDPrint As Panel
        Friend WithEvents TabPrinter As TabPage
        Private MontoLetras As String
        Private WithEvents PrintViewer As CrystalDecisions.Windows.Forms.CrystalReportViewer
        Friend WithEvents btnPrint As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents gbTaxes As GroupBox
        Friend WithEvents UscLabel3 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtValorPago As TextBox
        Friend WithEvents cmdRemovePayment As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents UscLabel4 As IntegraMenuUserC.uscLabel
        Friend WithEvents cboPayment As ComboBox
        Friend WithEvents grdPayments As DataGrid
        Friend WithEvents cmdAddPayment As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents DataGridTextBoxColumn9 As DataGridTextBoxColumn
        Friend WithEvents cbxAcumulado As CheckBox
        Friend WithEvents btnExportar As IntegraMenuUserC.uscIntegraBoton
        'Private mdsDocumentNumber As DataSet    ' para la impresion vieja
        Public Function GetPDFFile() As Byte()
            Return PDFFile
        End Function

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
        Friend WithEvents Label3 As IntegraMenuUserC.uscLabel
        Friend WithEvents dtpFecha As System.Windows.Forms.DateTimePicker
        Friend WithEvents txtValor As System.Windows.Forms.TextBox
        Friend WithEvents Label4 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label6 As IntegraMenuUserC.uscLabel
        Friend WithEvents grdFactura As System.Windows.Forms.DataGrid
        Friend WithEvents cmdAgregarItem As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdContabiliza As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtObservacion As System.Windows.Forms.TextBox
        Friend WithEvents DataGridTableStyle2 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn4 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn5 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTableStyle3 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTableStyle4 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn16 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn17 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn18 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn19 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn20 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn21 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn22 As System.Windows.Forms.DataGridTextBoxColumn


        Friend WithEvents DataGridTextBoxColumn6 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn7 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn8 As System.Windows.Forms.DataGridTextBoxColumn

        Friend WithEvents grdList As System.Windows.Forms.DataGrid
        Friend WithEvents cboMon As System.Windows.Forms.ComboBox
        Friend WithEvents txtSupplierCode As System.Windows.Forms.TextBox
        Friend WithEvents lblSupplierName As IntegraMenuUserC.uscLabel
        Friend WithEvents cmdSearch As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents DataGridTextBoxColumn23 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn25 As System.Windows.Forms.DataGridTextBoxColumn

        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmDocumentoSoporte))
            Me.tabListDetail = New System.Windows.Forms.TabControl()
            Me.TabList = New System.Windows.Forms.TabPage()
            Me.pnlGrilla = New System.Windows.Forms.Panel()
            Me.grdList = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle3 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn17 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn16 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn18 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn19 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn20 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn21 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn23 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn22 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn9 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.pnlCMDPrint = New System.Windows.Forms.Panel()
            Me.cmdPrint = New IntegraMenuUserC.uscIntegraBoton()
            Me.TabDetalle = New System.Windows.Forms.TabPage()
            Me.cbxAcumulado = New System.Windows.Forms.CheckBox()
            Me.gbTaxes = New System.Windows.Forms.GroupBox()
            Me.UscLabel3 = New IntegraMenuUserC.uscLabel()
            Me.txtValorPago = New System.Windows.Forms.TextBox()
            Me.cmdRemovePayment = New IntegraMenuUserC.uscIntegraBoton()
            Me.UscLabel4 = New IntegraMenuUserC.uscLabel()
            Me.cboPayment = New System.Windows.Forms.ComboBox()
            Me.grdPayments = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle2 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn6 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn7 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.cmdAddPayment = New IntegraMenuUserC.uscIntegraBoton()
            Me.grdFactura = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle4 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn25 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn5 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.cboMon = New System.Windows.Forms.ComboBox()
            Me.txtObservacion = New System.Windows.Forms.TextBox()
            Me.Label6 = New IntegraMenuUserC.uscLabel()
            Me.Label4 = New IntegraMenuUserC.uscLabel()
            Me.txtValor = New System.Windows.Forms.TextBox()
            Me.Label3 = New IntegraMenuUserC.uscLabel()
            Me.txtTasa = New System.Windows.Forms.TextBox()
            Me.trm = New IntegraMenuUserC.uscLabel()
            Me.dtpFecha = New System.Windows.Forms.DateTimePicker()
            Me.Label9 = New IntegraMenuUserC.uscLabel()
            Me.lblSupplierName = New IntegraMenuUserC.uscLabel()
            Me.cmdSearch = New IntegraMenuUserC.uscIntegraBoton()
            Me.txtSupplierCode = New System.Windows.Forms.TextBox()
            Me.Label11 = New IntegraMenuUserC.uscLabel()
            Me.cmdContabiliza = New IntegraMenuUserC.uscIntegraBoton()
            Me.cmdAgregarItem = New IntegraMenuUserC.uscIntegraBoton()
            Me.TabPrinter = New System.Windows.Forms.TabPage()
            Me.btnPrint = New IntegraMenuUserC.uscIntegraBoton()
            Me.btnExportar = New IntegraMenuUserC.uscIntegraBoton()
            Me.PrintViewer = New CrystalDecisions.Windows.Forms.CrystalReportViewer()
            Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn8 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.tabListDetail.SuspendLayout()
            Me.TabList.SuspendLayout()
            Me.pnlGrilla.SuspendLayout()
            CType(Me.grdList, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.pnlCMDPrint.SuspendLayout()
            Me.TabDetalle.SuspendLayout()
            Me.gbTaxes.SuspendLayout()
            CType(Me.grdPayments, System.ComponentModel.ISupportInitialize).BeginInit()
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
            Me.tabListDetail.Size = New System.Drawing.Size(887, 508)
            Me.tabListDetail.TabIndex = 0
            '
            'TabList
            '
            Me.TabList.Controls.Add(Me.pnlGrilla)
            Me.TabList.Controls.Add(Me.pnlCMDPrint)
            Me.TabList.Location = New System.Drawing.Point(4, 22)
            Me.TabList.Name = "TabList"
            Me.TabList.Size = New System.Drawing.Size(879, 482)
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
            Me.pnlGrilla.Size = New System.Drawing.Size(879, 456)
            Me.pnlGrilla.TabIndex = 7
            '
            'grdList
            '
            Me.grdList.DataMember = ""
            Me.grdList.Dock = System.Windows.Forms.DockStyle.Fill
            Me.grdList.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdList.Location = New System.Drawing.Point(0, 0)
            Me.grdList.Name = "grdList"
            Me.grdList.Size = New System.Drawing.Size(879, 456)
            Me.grdList.TabIndex = 5
            Me.grdList.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle3})
            '
            'DataGridTableStyle3
            '
            Me.DataGridTableStyle3.DataGrid = Me.grdList
            Me.DataGridTableStyle3.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn17, Me.DataGridTextBoxColumn16, Me.DataGridTextBoxColumn18, Me.DataGridTextBoxColumn19, Me.DataGridTextBoxColumn20, Me.DataGridTextBoxColumn21, Me.DataGridTextBoxColumn23, Me.DataGridTextBoxColumn22, Me.DataGridTextBoxColumn9})
            Me.DataGridTableStyle3.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn17
            '
            Me.DataGridTextBoxColumn17.Format = ""
            Me.DataGridTextBoxColumn17.FormatInfo = Nothing
            Me.DataGridTextBoxColumn17.HeaderText = "Identificador"
            Me.DataGridTextBoxColumn17.Width = 75
            '
            'DataGridTextBoxColumn16
            '
            Me.DataGridTextBoxColumn16.Format = ""
            Me.DataGridTextBoxColumn16.FormatInfo = Nothing
            Me.DataGridTextBoxColumn16.HeaderText = "Proveedor"
            Me.DataGridTextBoxColumn16.Width = 75
            '
            'DataGridTextBoxColumn18
            '
            Me.DataGridTextBoxColumn18.Format = ""
            Me.DataGridTextBoxColumn18.FormatInfo = Nothing
            Me.DataGridTextBoxColumn18.HeaderText = "Doc. Soporte"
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
            Me.DataGridTextBoxColumn21.Width = 80
            '
            'DataGridTextBoxColumn23
            '
            Me.DataGridTextBoxColumn23.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn23.Format = " ###,###,###.00"
            Me.DataGridTextBoxColumn23.FormatInfo = Nothing
            Me.DataGridTextBoxColumn23.HeaderText = "Por Pagar"
            Me.DataGridTextBoxColumn23.Width = 80
            '
            'DataGridTextBoxColumn22
            '
            Me.DataGridTextBoxColumn22.Format = ""
            Me.DataGridTextBoxColumn22.FormatInfo = Nothing
            Me.DataGridTextBoxColumn22.HeaderText = "Estado"
            Me.DataGridTextBoxColumn22.Width = 70
            '
            'DataGridTextBoxColumn9
            '
            Me.DataGridTextBoxColumn9.Format = ""
            Me.DataGridTextBoxColumn9.FormatInfo = Nothing
            Me.DataGridTextBoxColumn9.HeaderText = "Tipo"
            Me.DataGridTextBoxColumn9.Width = 75
            '
            'pnlCMDPrint
            '
            Me.pnlCMDPrint.Controls.Add(Me.cmdPrint)
            Me.pnlCMDPrint.Dock = System.Windows.Forms.DockStyle.Bottom
            Me.pnlCMDPrint.Location = New System.Drawing.Point(0, 456)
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
            Me.TabDetalle.Controls.Add(Me.cbxAcumulado)
            Me.TabDetalle.Controls.Add(Me.gbTaxes)
            Me.TabDetalle.Controls.Add(Me.grdFactura)
            Me.TabDetalle.Controls.Add(Me.GroupBox1)
            Me.TabDetalle.Controls.Add(Me.cmdContabiliza)
            Me.TabDetalle.Controls.Add(Me.cmdAgregarItem)
            Me.TabDetalle.Location = New System.Drawing.Point(4, 22)
            Me.TabDetalle.Name = "TabDetalle"
            Me.TabDetalle.Size = New System.Drawing.Size(879, 482)
            Me.TabDetalle.TabIndex = 1
            Me.TabDetalle.Text = "Detalle"
            '
            'cbxAcumulado
            '
            Me.cbxAcumulado.AutoSize = True
            Me.cbxAcumulado.Location = New System.Drawing.Point(9, 298)
            Me.cbxAcumulado.Name = "cbxAcumulado"
            Me.cbxAcumulado.Size = New System.Drawing.Size(121, 17)
            Me.cbxAcumulado.TabIndex = 34
            Me.cbxAcumulado.Text = "Acumulado semanal"
            Me.cbxAcumulado.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
            Me.cbxAcumulado.TextImageRelation = System.Windows.Forms.TextImageRelation.TextAboveImage
            Me.cbxAcumulado.UseVisualStyleBackColor = True
            '
            'gbTaxes
            '
            Me.gbTaxes.Controls.Add(Me.UscLabel3)
            Me.gbTaxes.Controls.Add(Me.txtValorPago)
            Me.gbTaxes.Controls.Add(Me.cmdRemovePayment)
            Me.gbTaxes.Controls.Add(Me.UscLabel4)
            Me.gbTaxes.Controls.Add(Me.cboPayment)
            Me.gbTaxes.Controls.Add(Me.grdPayments)
            Me.gbTaxes.Controls.Add(Me.cmdAddPayment)
            Me.gbTaxes.Location = New System.Drawing.Point(3, 326)
            Me.gbTaxes.Margin = New System.Windows.Forms.Padding(2)
            Me.gbTaxes.Name = "gbTaxes"
            Me.gbTaxes.Padding = New System.Windows.Forms.Padding(2)
            Me.gbTaxes.Size = New System.Drawing.Size(850, 98)
            Me.gbTaxes.TabIndex = 33
            Me.gbTaxes.TabStop = False
            '
            'UscLabel3
            '
            Me.UscLabel3.AutoSize = True
            Me.UscLabel3.Location = New System.Drawing.Point(184, 14)
            Me.UscLabel3.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.UscLabel3.Name = "UscLabel3"
            Me.UscLabel3.Size = New System.Drawing.Size(31, 13)
            Me.UscLabel3.TabIndex = 39
            Me.UscLabel3.Text = "Valor"
            '
            'txtValorPago
            '
            Me.txtValorPago.Enabled = False
            Me.txtValorPago.Location = New System.Drawing.Point(187, 38)
            Me.txtValorPago.Margin = New System.Windows.Forms.Padding(2)
            Me.txtValorPago.Name = "txtValorPago"
            Me.txtValorPago.Size = New System.Drawing.Size(127, 20)
            Me.txtValorPago.TabIndex = 38
            '
            'cmdRemovePayment
            '
            Me.cmdRemovePayment.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.cmdRemovePayment.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdRemovePayment.Location = New System.Drawing.Point(425, 38)
            Me.cmdRemovePayment.Margin = New System.Windows.Forms.Padding(2)
            Me.cmdRemovePayment.Name = "cmdRemovePayment"
            Me.cmdRemovePayment.Size = New System.Drawing.Size(62, 20)
            Me.cmdRemovePayment.TabIndex = 37
            Me.cmdRemovePayment.Text = "Eliminar"
            Me.cmdRemovePayment.UseVisualStyleBackColor = False
            '
            'UscLabel4
            '
            Me.UscLabel4.AutoSize = True
            Me.UscLabel4.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.UscLabel4.Location = New System.Drawing.Point(3, 14)
            Me.UscLabel4.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.UscLabel4.Name = "UscLabel4"
            Me.UscLabel4.Size = New System.Drawing.Size(78, 13)
            Me.UscLabel4.TabIndex = 32
            Me.UscLabel4.Text = "Forma de pago"
            '
            'cboPayment
            '
            Me.cboPayment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboPayment.Location = New System.Drawing.Point(4, 38)
            Me.cboPayment.Margin = New System.Windows.Forms.Padding(2)
            Me.cboPayment.Name = "cboPayment"
            Me.cboPayment.Size = New System.Drawing.Size(149, 21)
            Me.cboPayment.TabIndex = 31
            '
            'grdPayments
            '
            Me.grdPayments.AllowNavigation = False
            Me.grdPayments.AllowSorting = False
            Me.grdPayments.CaptionVisible = False
            Me.grdPayments.DataMember = ""
            Me.grdPayments.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdPayments.Location = New System.Drawing.Point(553, 14)
            Me.grdPayments.Name = "grdPayments"
            Me.grdPayments.Size = New System.Drawing.Size(286, 77)
            Me.grdPayments.TabIndex = 100090
            Me.grdPayments.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle2})
            Me.grdPayments.TabStop = False
            '
            'DataGridTableStyle2
            '
            Me.DataGridTableStyle2.AllowSorting = False
            Me.DataGridTableStyle2.DataGrid = Me.grdPayments
            Me.DataGridTableStyle2.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn6, Me.DataGridTextBoxColumn7})
            Me.DataGridTableStyle2.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn6
            '
            Me.DataGridTextBoxColumn6.Format = ""
            Me.DataGridTextBoxColumn6.FormatInfo = Nothing
            Me.DataGridTextBoxColumn6.HeaderText = "Tipo de Pago"
            Me.DataGridTextBoxColumn6.Width = 75
            '
            'DataGridTextBoxColumn7
            '
            Me.DataGridTextBoxColumn7.Format = "###,###,###,###.00"
            Me.DataGridTextBoxColumn7.FormatInfo = Nothing
            Me.DataGridTextBoxColumn7.HeaderText = "Valor"
            Me.DataGridTextBoxColumn7.Width = 85
            '
            'cmdAddPayment
            '
            Me.cmdAddPayment.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.cmdAddPayment.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdAddPayment.Location = New System.Drawing.Point(345, 38)
            Me.cmdAddPayment.Margin = New System.Windows.Forms.Padding(2)
            Me.cmdAddPayment.Name = "cmdAddPayment"
            Me.cmdAddPayment.Size = New System.Drawing.Size(61, 20)
            Me.cmdAddPayment.TabIndex = 36
            Me.cmdAddPayment.Text = "Agregar"
            Me.cmdAddPayment.UseVisualStyleBackColor = False
            '
            'grdFactura
            '
            Me.grdFactura.AllowNavigation = False
            Me.grdFactura.AllowSorting = False
            Me.grdFactura.CaptionVisible = False
            Me.grdFactura.DataMember = ""
            Me.grdFactura.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdFactura.Location = New System.Drawing.Point(3, 158)
            Me.grdFactura.Name = "grdFactura"
            Me.grdFactura.Size = New System.Drawing.Size(850, 134)
            Me.grdFactura.TabIndex = 18
            Me.grdFactura.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle4})
            '
            'DataGridTableStyle4
            '
            Me.DataGridTableStyle4.AllowSorting = False
            Me.DataGridTableStyle4.DataGrid = Me.grdFactura
            Me.DataGridTableStyle4.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn4, Me.DataGridTextBoxColumn25, Me.DataGridTextBoxColumn5})
            Me.DataGridTableStyle4.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn1
            '
            Me.DataGridTextBoxColumn1.Format = ""
            Me.DataGridTextBoxColumn1.FormatInfo = Nothing
            Me.DataGridTextBoxColumn1.HeaderText = "Id"
            Me.DataGridTextBoxColumn1.Width = 80
            '
            'DataGridTextBoxColumn2
            '
            Me.DataGridTextBoxColumn2.Format = ""
            Me.DataGridTextBoxColumn2.FormatInfo = Nothing
            Me.DataGridTextBoxColumn2.HeaderText = "Producto"
            Me.DataGridTextBoxColumn2.Width = 300
            '
            'DataGridTextBoxColumn4
            '
            Me.DataGridTextBoxColumn4.Format = "###,###,###.00"
            Me.DataGridTextBoxColumn4.FormatInfo = Nothing
            Me.DataGridTextBoxColumn4.HeaderText = "Valor"
            Me.DataGridTextBoxColumn4.Width = 80
            '
            'DataGridTextBoxColumn25
            '
            Me.DataGridTextBoxColumn25.Format = "###,###,###.00"
            Me.DataGridTextBoxColumn25.FormatInfo = Nothing
            Me.DataGridTextBoxColumn25.HeaderText = "Retenciones"
            Me.DataGridTextBoxColumn25.Width = 80
            '
            'DataGridTextBoxColumn5
            '
            Me.DataGridTextBoxColumn5.Format = "###,###,###.00"
            Me.DataGridTextBoxColumn5.FormatInfo = Nothing
            Me.DataGridTextBoxColumn5.HeaderText = "Total"
            Me.DataGridTextBoxColumn5.Width = 80
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.cboMon)
            Me.GroupBox1.Controls.Add(Me.txtObservacion)
            Me.GroupBox1.Controls.Add(Me.Label6)
            Me.GroupBox1.Controls.Add(Me.Label4)
            Me.GroupBox1.Controls.Add(Me.txtValor)
            Me.GroupBox1.Controls.Add(Me.Label3)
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
            'cboMon
            '
            Me.cboMon.Enabled = False
            Me.cboMon.Location = New System.Drawing.Point(470, 15)
            Me.cboMon.Name = "cboMon"
            Me.cboMon.Size = New System.Drawing.Size(127, 21)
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
            Me.Label4.Location = New System.Drawing.Point(385, 19)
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
            'txtTasa
            '
            Me.txtTasa.Enabled = False
            Me.txtTasa.Location = New System.Drawing.Point(735, 16)
            Me.txtTasa.Name = "txtTasa"
            Me.txtTasa.Size = New System.Drawing.Size(100, 20)
            Me.txtTasa.TabIndex = 5
            Me.txtTasa.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'trm
            '
            Me.trm.AutoSize = True
            Me.trm.Location = New System.Drawing.Point(662, 19)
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
            Me.dtpFecha.Location = New System.Drawing.Point(124, 16)
            Me.dtpFecha.Name = "dtpFecha"
            Me.dtpFecha.Size = New System.Drawing.Size(228, 20)
            Me.dtpFecha.TabIndex = 2
            '
            'Label9
            '
            Me.Label9.AutoSize = True
            Me.Label9.Location = New System.Drawing.Point(8, 18)
            Me.Label9.Name = "Label9"
            Me.Label9.Size = New System.Drawing.Size(96, 13)
            Me.Label9.TabIndex = 21
            Me.Label9.Text = "Fecha Elaboracion"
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
            'cmdContabiliza
            '
            Me.cmdContabiliza.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.cmdContabiliza.Enabled = False
            Me.cmdContabiliza.Location = New System.Drawing.Point(741, 298)
            Me.cmdContabiliza.Name = "cmdContabiliza"
            Me.cmdContabiliza.Size = New System.Drawing.Size(112, 23)
            Me.cmdContabiliza.TabIndex = 10
            Me.cmdContabiliza.Text = "Eliminar"
            Me.cmdContabiliza.UseVisualStyleBackColor = False
            '
            'cmdAgregarItem
            '
            Me.cmdAgregarItem.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.cmdAgregarItem.Enabled = False
            Me.cmdAgregarItem.Location = New System.Drawing.Point(623, 298)
            Me.cmdAgregarItem.Name = "cmdAgregarItem"
            Me.cmdAgregarItem.Size = New System.Drawing.Size(112, 23)
            Me.cmdAgregarItem.TabIndex = 9
            Me.cmdAgregarItem.Text = "Agregar Item"
            Me.cmdAgregarItem.UseVisualStyleBackColor = False
            '
            'TabPrinter
            '
            Me.TabPrinter.Controls.Add(Me.btnPrint)
            Me.TabPrinter.Controls.Add(Me.btnExportar)
            Me.TabPrinter.Controls.Add(Me.PrintViewer)
            Me.TabPrinter.Location = New System.Drawing.Point(4, 22)
            Me.TabPrinter.Margin = New System.Windows.Forms.Padding(1, 2, 1, 2)
            Me.TabPrinter.Name = "TabPrinter"
            Me.TabPrinter.Size = New System.Drawing.Size(879, 482)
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
            Me.PrintViewer.Size = New System.Drawing.Size(879, 482)
            Me.PrintViewer.TabIndex = 0
            '
            'DataGridTextBoxColumn3
            '
            Me.DataGridTextBoxColumn3.Format = ""
            Me.DataGridTextBoxColumn3.FormatInfo = Nothing
            Me.DataGridTextBoxColumn3.Width = -1
            '
            'DataGridTextBoxColumn8
            '
            Me.DataGridTextBoxColumn8.Format = ""
            Me.DataGridTextBoxColumn8.FormatInfo = Nothing
            Me.DataGridTextBoxColumn8.Width = -1
            '
            'frmDocumentoSoporte
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.tabListDetail)
            Me.Name = "frmDocumentoSoporte"
            Me.Size = New System.Drawing.Size(887, 567)
            Me.Controls.SetChildIndex(Me.tabListDetail, 0)
            Me.tabListDetail.ResumeLayout(False)
            Me.TabList.ResumeLayout(False)
            Me.pnlGrilla.ResumeLayout(False)
            CType(Me.grdList, System.ComponentModel.ISupportInitialize).EndInit()
            Me.pnlCMDPrint.ResumeLayout(False)
            Me.TabDetalle.ResumeLayout(False)
            Me.TabDetalle.PerformLayout()
            Me.gbTaxes.ResumeLayout(False)
            Me.gbTaxes.PerformLayout()
            CType(Me.grdPayments, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.grdFactura, System.ComponentModel.ISupportInitialize).EndInit()
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            Me.TabPrinter.ResumeLayout(False)
            Me.ResumeLayout(False)

        End Sub

#End Region

        Private Sub frmFacturaProveedor_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            ' = Me.ParentForm

            ' documentos soporte
            LoadPayments()
            Call CreatePaymentMethods()
            Call CreateTaxestMethods()
            Call CreateProductsDocument()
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

        'BUSCAR PROVEEDOR AL MOMENTO DE HACER UN DOCUMENTO SOPORTE
        Private Function getSupplier() As Boolean

            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.SPName = "sp_GetSupplierCXPDocumentSupport"
            objParameters = New Collection
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

            AddParameter("@intId", DbType.Int32, mintThirdID, ParameterDirection.Input)
            AddParameter("@intSupplier", DbType.Int32, 0, ParameterDirection.InputOutput)
            AddParameter("@HandledSupportDoc", DbType.Boolean, False, ParameterDirection.InputOutput)
            If objDatabase.ExecuteSP(objParameters) Then

                mintSupplierID = objParameters.Item(2).Value

                mblnHandledSupportDoc = CBool(objParameters.Item(3).Value)
                If Not mblnHandledSupportDoc Then
                    MessageBox.Show("El proveedor " + Me.lblSupplierName.Text + " No maneja documento soporte")
                    Dim oo As Object
                    Dim ii As System.EventArgs
                    frmFacturaProveedor_Load(oo, ii)

                    tabListDetail.TabPages(1).Enabled = False

                    Return False
                Else
                    tabListDetail.TabPages(1).Enabled = True

                    Dim ObjDocumentSupport As New NewDocumentSupport
                    ObjDocumentSupport.udlFile = gstrBackOfficeUDLName
                    ObjDocumentSupport.AgencyBranchID = gintTravelAgencyBranchID
                    ResFE = ObjDocumentSupport.LoadResFE()


                    If ResFE.Length < 1 Then
                        MessageBox.Show("No existe una Resolución del Documento Soporte vigente.  Por favor valide la configuración.", "Cuentas por Pagar", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        blnFacturar = False
                    End If

                    Val1 = ValidateResFEInvoiceNumber()
                    If Val1 = 1 Then
                        MessageBox.Show("El prefijo y rango del documento soporte configurados en la Resolución de Documento Soporte no coincide con los asignados en Administrador - Consecutivos", "Cuentas por Pagar", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        blnFacturar = False
                        Return False
                    End If

                    If Val1 = 2 Then
                        MessageBox.Show("Prefijo: El prefijo del documento soporte configurado en la Resolución de Documento Soporte no coincide con el asignado en Administrador - Consecutivos", "Cuentas por Pagar", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        blnFacturar = False
                        Return False
                    End If

                    If Val1 = 3 Then
                        MessageBox.Show("Numero: El rango del documento soporte configurado en la Resolución de de Documento Soporte no coincide con el asignado en Administrador - Consecutivos", "Cuentas por Pagar", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        blnFacturar = False
                        Return False
                    End If
                End If
            Else

                Return False

            End If

        End Function
        Private Function ValidateResFEInvoiceNumber() As Integer
            Dim objDOcumentoSoporte As New NewDocumentSupport
            objDOcumentoSoporte.udlFile = gstrBackOfficeUDLName
            objDOcumentoSoporte.AgencyBranchID = gintTravelAgencyBranchID
            Return objDOcumentoSoporte.ResFEInvoiceNumber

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
            objfrmSearchT.ManejaDocSoporte = True
            objfrmSearchT.objThirdParty = mobjThridParty
            'objfrmSearchT.ThirdPartyTypeID = 2

            objfrmSearchT.ShowDialog()

            If mobjThridParty.DocumentNumber <> Nothing Then

                'Me.txtSupplierCode.Text = mobjThridParty.DocumentNumber
                'Me.lblSupplierName.Text = IIf(mobjThridParty.DocumentTypeID <> 4, mobjThridParty.LastName & " " & mobjThridParty.FirstName, mobjThridParty.FirstName)
                'mintThirdID = mobjThridParty.ID
                'getSupplier()

                '-- If mobjThridParty.DocumentTypeID = 4 Then
                Me.txtSupplierCode.Text = mobjThridParty.DocumentNumber
                Me.lblSupplierName.Text = IIf(mobjThridParty.DocumentTypeID = 4, mobjThridParty.LastName & " " & mobjThridParty.FirstName, mobjThridParty.FirstName)
                mintThirdID = mobjThridParty.ID
                getSupplier()
                'Else
                'MsgBox("El tipo documento del proveedor no es tipo documento NIT")
                'End If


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

                    If MessageBox.Show("¿Esta seguro de guardar el documento Soporte?",
                        "DOCUMENTO SOPORTE", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                        Call SaveDocument()
                    End If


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
            Dim objBusca As New frmBuscaDocumentoSoporte
            Dim blnSearchOK As Boolean = False

            Me.tabListDetail.SelectedTab = Me.TabList
            objBusca.ShowDialog()

            dsList = objBusca.dsEgreso
            blnSearchOK = objBusca.SearchOk

            If blnSearchOK = True Then

                If dsList.Tables(0).Rows.Count > 0 Then

                    Me.grdList.DataSource = dsList.Tables(0)
                    Me.grdList.TableStyles(0).MappingName = dsList.Tables(0).TableName

                    'Me.grdList.TableStyles(0).GridColumnStyles(0).MappingName = "proveedor"
                    Me.grdList.TableStyles(0).GridColumnStyles(0).MappingName = "Id"
                    Me.grdList.TableStyles(0).GridColumnStyles(1).MappingName = "nombre"
                    Me.grdList.TableStyles(0).GridColumnStyles(2).MappingName = "HandledSupportDoc"
                    Me.grdList.TableStyles(0).GridColumnStyles(3).MappingName = "fecha"
                    Me.grdList.TableStyles(0).GridColumnStyles(4).MappingName = "moneda"
                    Me.grdList.TableStyles(0).GridColumnStyles(5).MappingName = "valor"
                    Me.grdList.TableStyles(0).GridColumnStyles(6).MappingName = "apagar"
                    Me.grdList.TableStyles(0).GridColumnStyles(7).MappingName = "estado"
                    Me.grdList.TableStyles(0).GridColumnStyles(8).MappingName = "Tipo"

                    'Me.grdList.TableStyles(0).GridColumnStyles(9).MappingName = "TravelAgyBranchId"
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

            ' Me.txtFactura.Enabled = True
            Me.dtpFecha.Enabled = True
            Me.cboMon.Enabled = True
            Me.txtTasa.Enabled = True
            Me.txtValorPago.Enabled = True
            Me.txtSupplierCode.Enabled = True
            ' Me.txtValor.Enabled = True
            Me.cmdSearch.Enabled = True
            Me.txtObservacion.Enabled = True
            Me.cmdAgregarItem.Enabled = True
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

            'Me.txtFactura.Enabled = False
            Me.dtpFecha.Enabled = False
            'Me.dptVence.Enabled = False
            Me.cboMon.Enabled = False
            Me.txtTasa.Enabled = False
            Me.txtValorPago.Enabled = False

            Me.txtSupplierCode.Enabled = False
            Me.txtValor.Enabled = False
            Me.cmdSearch.Enabled = False
            Me.txtObservacion.Enabled = False
            Me.cmdAgregarItem.Enabled = False
            Me.cmdContabiliza.Enabled = False

        End Sub

        Private Sub NewDocument()

            tabListDetail.TabPages(1).Enabled = True

            If Me.dsCartera.Tables.Count <> 0 Then
                Me.dsCartera.Tables(0).Rows.Clear()
            End If

            'If Me.cboPayment.DataSource IsNot Nothing Then
            '= Nothing
            'End If


            'Me.txtTasa.Text = Format(CDec(0), "###,###.00")

            Dim objfrmPag = New frmItemDocumentoSoporte


            Me.mdsTaxesDetail.Tables(0).Rows.Clear()

            Me.mdsPaymentDetail.Tables(0).Rows.Clear()

            Me.grdPayments.DataSource = Me.mdsPaymentDetail

            Me.mdsProductsDocument.Tables(0).Rows.Clear()

            objfrmPag.Taxes = mdsTaxesDetail

            mintIdProduct = objfrmPag.Product1

            If Me.dsModMovement Is Nothing Then
            Else
                Me.dsModMovement.CountableMovement.Rows.Clear()
            End If

            Dim objNewDocSupppor As New NewDocumentSupport
            If objNewDocSupppor.Pagos IsNot Nothing Then
                objNewDocSupppor.Pagos.Tables(0).Rows.Clear()
            End If


            Me.grdFactura.DataSource = Nothing
            'Me.grdMovDocument.DataSource = Nothing

            dsCarteraXaplicar = Nothing

            Edition()
            '' Me.txtFactura.Text = ""
            Me.txtObservacion.Text = ""
            Me.txtSupplierCode.Text = ""
            Me.txtValor.Text = "0.00"

            Me.lblSupplierName.Text = ""
            Me.tabListDetail.SelectedTab = Me.TabDetalle
            'Me.txtFactura.Focus()

        End Sub

        Private Sub cmdContabiliza_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdContabiliza.Click

            If mdsProductsDocument.Tables("ProductsDocument").Rows.Count = 0 Then
                MessageBox.Show("No hay mas información en la lista", "Productos", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Else

                Dim actRow1 As Integer
                Dim taxes As Decimal = 0
                actRow1 = Me.grdFactura.CurrentCell.RowNumber
                Dim row As DataRow = mdsProductsDocument.Tables("ProductsDocument").Rows.Item(actRow1)
                Dim rowTaxesProduct = mdsTaxesDetail.Tables(0).Select(String.Format("ProductID={0}", CType(row.Item("IdProduct"), Integer)))

                For Each item In rowTaxesProduct
                    mdsTaxesDetail.Tables(0).Rows.Remove(item)
                Next

                mdsProductsDocument.Tables("ProductsDocument").Rows.RemoveAt(actRow1)

                'dtGridInvoice.Refresh()
                If mdsProductsDocument.Tables("ProductsDocument").Rows.Count > 0 Then
                    Dim totalvalor As Decimal = Convert.ToDecimal(mdsProductsDocument.Tables("ProductsDocument").Compute("SUM(Total)", ""))
                    txtValor.Text = totalvalor
                    txtValorPago.Text = totalvalor
                Else
                    txtValor.Text = "0.00"
                    txtValorPago.Text = "0.00"
                End If

            End If



        End Sub

        Private Sub cmdFactura_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAgregarItem.Click
            Dim objfrmPag As frmItemDocumentoSoporte
            objfrmPag = New frmItemDocumentoSoporte

            If mintThirdID > 0 Then
                objfrmPag.ThirdPartyID = mintThirdID

                objfrmPag.Taxes = mdsTaxesDetail

                'objfrmPag.mdsProductsDocumentItem = mdsProductsDocument

                objfrmPag.ShowDialog()


                mdsTaxesDetail = objfrmPag.Taxes

                'Agrega solo uno
                'mintIdProduct = objfrmPag.cboProducts.SelectedValue
                'ValorProducto = objfrmPag.txtValorProducto.Text
                'ValorNetoproducto = objfrmPag.txtValorNetoProducto.Text
                'ValorImpuesto = objfrmPag.txtTaxValue.Text
                'NameProduct = objfrmPag.cboProducts.Text
                Validation = objfrmPag.Save

                TaxesByProduct = objfrmPag.TaxesByProduct

                Dim result As Decimal

                result = mdsTaxesDetail.Tables("TaxesDetail").Rows.Count

                'result = Convert.ToDecimal(mdsTaxesDetail.Tables("TaxesDetail").Compute("SUM(Amount)", ""))

                'Dim result As Decimal
                'result = Convert.ToDecimal(mdsTaxesDetail.Tables(0)("SUM(Amount)"))


                If (Validation) Then
                    Call AddProductsToGrid(objfrmPag)
                    objfrmPag = Nothing
                End If
            Else
                MessageBox.Show("Debe seleccionar un proveedor", "Documento Soporte", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If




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
                ' Me.txtValor.Text = decTotalconCredito + Me.txtTotFactura.Text
            Else
                ' Me.txtValor.Text = decTotalconCredito + decTotalconDebito + Me.txtTotFactura.Text
            End If

            If Me.txtValor.Text < 0 Then
                MessageBox.Show("Error, las cuentas de costo débito son mayores al crédito",
                    "CXP", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If

            Me.txtValor.Text = Format(CDec(Me.txtValor.Text), "###,###,###.00")
            'Me.txtOtros.Text = decTotalconCredito + decTotalconDebito
            'Me.txtOtros.Text = Format(CDec(Me.txtOtros.Text), "###,###,###.00")
        End Sub

        Private Sub TotalAplicado()

            decTotalAplicado = 0
            Dim row As DataRow
            For Each row In dsCartera.Tables(0).Rows
                If Not row.RowState = DataRowState.Deleted Then
                    decTotalAplicado += CDec(row.Item("ValorAplicado"))
                End If
            Next

            'Me.txtValor.Text = decTotalAplicado + Me.txtOtros.Text
            Me.txtValor.Text = Format(Val(Me.txtValor.Text), "###,###,###.00")
            ' Me.txtTotFactura.Text = decTotalAplicado
            ' Me.txtTotFactura.Text = Format(Val(Me.txtTotFactura.Text), "###,###,###.00")

        End Sub

        Private Sub tabListDetail_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles tabListDetail.Click

            ' solo visualización detalle, poner que la grilla tenga registro
            If Me.tabListDetail.SelectedTab.Name = "TabDetalle" And
                Me.grdList.VisibleRowCount > 0 Then

                gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
                gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
                gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
                gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)

                Dim objNewDocSupppor As New NewDocumentSupport
                objNewDocSupppor.udlFile = gstrBackOfficeUDLName

                ' Id, esto sustituir en pagos por workrow
                Dim workRow() As DataRow
                If Me.grdList.CurrentCell.RowNumber > 0 Then
                    workRow = dsList.Tables(0).Select("Id='" &
                  Me.grdList.Item(Me.grdList.CurrentCell.RowNumber, 0) &
                  "'")
                    objNewDocSupppor.Busqueda = workRow(0).Item("Id")
                    workRow = Nothing
                End If

                '

                Dim dsEdicion As New DataSet
                objNewDocSupppor.LoadFacturaProveedor()
                dsEdicion = objNewDocSupppor.Pagos

                If dsEdicion.Tables(0).Rows.Count > 0 Then

                    'Me.txtFactura.Text = dsEdicion.Tables(0).Rows(0).Item("factura")
                    Me.dtpFecha.Value = dsEdicion.Tables(0).Rows(0).Item("fecha")
                    ' Me.dptVence.Value = dsEdicion.Tables(0).Rows(0).Item("Fechaven")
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

                    If dsEdicion.Tables(1).Rows.Count > 0 Then

                        Me.grdFactura.DataSource = dsEdicion.Tables(1)
                        Me.grdFactura.TableStyles(0).MappingName = dsEdicion.Tables(1).TableName
                        Me.grdFactura.TableStyles(0).GridColumnStyles(0).MappingName = "factura"
                        Me.grdFactura.TableStyles(0).GridColumnStyles(1).MappingName = "cliente"
                        Me.grdFactura.TableStyles(0).GridColumnStyles(2).MappingName = "producto"
                        Me.grdFactura.TableStyles(0).GridColumnStyles(3).MappingName = "ValorAplicado"
                        Me.grdFactura.TableStyles(0).GridColumnStyles(4).MappingName = "fecha"
                        Me.grdFactura.TableStyles(0).GridColumnStyles(5).MappingName = "Id"

                    End If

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



        Private Sub FirstValidation()


        End Sub


        ''' Validar Deposito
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
            Dim valorTotalPagado As Decimal
            Dim ValorTotalDocumento As Decimal


            If Me.txtTasa.Text = 0 Then
                MessageBox.Show("Debe el valor de la TMR actual", "Documento Soporte", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            If mdsProductsDocument.Tables("ProductsDocument").Rows.Count > 0 Then
            Else
                MessageBox.Show("No se ha seleccionado un item para el documento soporte", "Documento Soporte", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            If mdsPaymentDetail.Tables("PaymentMethod").Rows.Count > 0 Then
            Else
                MessageBox.Show("Debe agregar un metodo de pago", "Documento Soporte", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            If Me.txtObservacion.Text = "" Then
                MessageBox.Show("Debe llenar el campo Observaciones", "Documento Soporte", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            ValorTotalDocumento = Convert.ToDecimal(mdsProductsDocument.Tables("ProductsDocument").Compute("SUM(Total)", ""))
            valorTotalPagado = Convert.ToDecimal(mdsPaymentDetail.Tables("PaymentMethod").Compute("SUM(Amount)", ""))

            If ValorTotalDocumento <> valorTotalPagado Then
                MessageBox.Show("El valor total del documento es diferente al valor a pagar", "Documento Soporte", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If



            ''' Validar Deposito
            Try

                valDeposito()

            Catch ex As Exception

                MessageBox.Show("No se pudo validar los depósitos",
                    "CXP", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub

            End Try

            Dim objDocumentSupport As New NewDocumentSupport
            objDocumentSupport.udlFile = gstrBackOfficeUDLName
            objDocumentSupport.ThirdPartyID = mintThirdID
            objDocumentSupport.InitialDate = Me.dtpFecha.Value
            objDocumentSupport.TRM = Me.txtTasa.Text
            objDocumentSupport.Moneda = Me.cboMon.SelectedValue

            objDocumentSupport.AgencyBranchID = gintTravelAgencyBranchID
            objDocumentSupport.Usuario = gstrUsuario

            objDocumentSupport.ValorNeto = Me.txtValor.Text
            objDocumentSupport.Observacion = Me.txtObservacion.Text
            objDocumentSupport.PaymentDetail = mdsPaymentDetail
            objDocumentSupport.TaxesDetail = mdsTaxesDetail
            objDocumentSupport.ProductsDocument = mdsProductsDocument
            objDocumentSupport.Deposito = Me.dsDeposito
            objDocumentSupport.Acumulado = Me.cbxAcumulado.Checked


            If Me.dsModMovement Is Nothing Then
                Me.dsModMovement = New CountableMovement.dsCountableMovement
            End If


            Dim strResul As String

            Try

                strResul = objDocumentSupport.SaveDocumentSupport(gstrUsuario)

                If strResul <> "ERROR" And strResul <> "ERROR Contabilización descuadrada" Then

                    MessageBox.Show("Documento generado ",
                        "Documento Soporte", MessageBoxButtons.OK, MessageBoxIcon.Information)




                Else
                    MessageBox.Show(strResul,
                        "Documento Soporte", MessageBoxButtons.OK, MessageBoxIcon.Error)

                End If

            Catch ex As Exception

                strResul = ex.Message
                MessageBox.Show("Error al guardar " & strResul,
                   "Documento Soporte", MessageBoxButtons.OK, MessageBoxIcon.Error)

            End Try


            ' NoEdition()
            Me.tabListDetail.SelectedTab = Me.TabList

            ' traer de la busqueda
            Dim objNewDocumentSupport As New NewDocumentSupport
            objNewDocumentSupport.udlFile = gstrBackOfficeUDLName
            objNewDocumentSupport.AgencyBranchID = gintTravelAgencyBranchID
            'objCxP1.AnulaCheque = False
            objNewDocumentSupport.Busqueda = 1


            Try

                objNewDocumentSupport.SearchDocumentSupport()
                dsList = objNewDocumentSupport.Pagos

                Me.grdList.DataSource = dsList.Tables(0)
                Me.grdList.TableStyles(0).MappingName = dsList.Tables(0).TableName
                Me.grdList.TableStyles(0).GridColumnStyles(0).MappingName = "Id"
                Me.grdList.TableStyles(0).GridColumnStyles(1).MappingName = "nombre"
                Me.grdList.TableStyles(0).GridColumnStyles(2).MappingName = "HandledSupportDoc"
                Me.grdList.TableStyles(0).GridColumnStyles(3).MappingName = "fecha"
                Me.grdList.TableStyles(0).GridColumnStyles(4).MappingName = "moneda"
                Me.grdList.TableStyles(0).GridColumnStyles(5).MappingName = "valor"
                Me.grdList.TableStyles(0).GridColumnStyles(6).MappingName = "apagar"
                Me.grdList.TableStyles(0).GridColumnStyles(7).MappingName = "estado"
                Me.grdList.TableStyles(0).GridColumnStyles(8).MappingName = "Tipo"
                'Me.grdList.TableStyles(0).GridColumnStyles(9).MappingName = "HandledSupportDoc"
                mintRowCount = dsList.Tables(0).Rows.Count - 1


                Dim Prefix As String
                Prefix = setPrefix(gintTravelAgencyBranchID, gMContingency)
                'CJaramillo [EB] - Se modifica para que siempre ingresen siempre a la impresion de la factura
                'Result = MessageBox.Show("Desea Imprimir la Factura?", "Ventas", MessageBoxButtons.YesNo)
                'Result = MessageBox.Show("Se realizara la impresión de la factura", "Ventas", MessageBoxButtons.OK)
                'If Result = DialogResult.OK Then
                '''Me.Numero = oInvoice.Number
                '''PrintInvoice(oInvoice.Id, MontoLetras)
                '''<--Mario-->
                ''ofrmPrintInvoice = New frmPrintInvoiceRange
                ''ofrmPrintInvoice.EjecutarAutomatico = True
                ''ofrmPrintInvoice.StartPosition = FormStartPosition.CenterParent
                Dim invoiceID = objDocumentSupport.idInvoice
                Dim docSup = objDocumentSupport
                'Dim numeroDocSoporte As String = GetInvoice(invoiceID)
                'If Not String.IsNullOrEmpty(Prefix) Then
                '    Dim numeroultimo As String '= "FE4838"

                '    numeroultimo = numeroDocSoporte.Substring(Prefix.Length, numeroDocSoporte.Length - Prefix.Length)
                '    numeroDocSoporte = numeroDocSoporte.Substring(Prefix.Length, numeroDocSoporte.Length - Prefix.Length)
                'End If

                rptReportSupp = PrintItemSupportDoc(invoiceID)

                PrintDocument(rptReportSupp, True)

                docSup.generateGraphicRepresentation(8, GetPDFFile(), gMContingency, strNombrePDF)



                'Me.cmdPrint_Click(Nothing, Nothing)
            Catch ex As Exception

                MsgBox("Error al listar " & ex.Message)

            End Try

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

        Public Property ActualElement() As Integer
            Get
                Return mIntActualElement
            End Get
            Set(ByVal Value As Integer)
                mIntActualElement = Value
            End Set
        End Property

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

            Dim invoiceId As Integer = grdList.Item(grdList.CurrentCell.RowNumber, 0).ToString()
            'Dim invoiceId As Integer = dsList.Tables(0).Rows(grdList.CurrentCell.RowNumber).ItemArray(8)

            Call PrintItemSupportDoc(invoiceId)

        End Sub

        Private Function GeneraQR(InvoiceNumber As String, AgyBranchId As String)

            Dim oInvoiceDocSup As New NewDocumentSupport

            Dim QR As New Integra_Base.Integra_Base.QRCode
            Dim rptReport As New Integra_Report.Integra_report.ReportDocument
            Dim oCrParam As New CrystalDecisions.Shared.ParameterField
            Dim resDs As New DataSet
            Dim row As DataRow
            Dim QRcode As String = ""
            Dim cufe As String = ""
            Dim invNum As String
            Dim invId As Integer



            resDs = setQrPath(InvoiceNumber, AgyBranchId)
            For Each row In resDs.Tables(0).Rows
                QRcode = row.Item("CodeQR").ToString
                cufe = row.Item("Cufe").ToString
                invNum = row.Item("InvoiceNumber").ToString ' REVISAR INT
                If QRcode = "" And (Not cufe.Equals("")) Then
                    Dim ds As New DataSet

                    invId = Integer.Parse(row.Item("InvoiceId").ToString)
                    oInvoiceDocSup.udlFile = "BackOffice.udl"
                    'CUFE = oInvoice.GeneraCUFE(row.Item("InvoiceId")) 'llamado 2 .
                    oInvoiceDocSup.GeneraQR(invId, cufe, cufe) 'llamado 2
                    ds = setQrPath(invNum.ToString, AgyBranchId)
                    QRcode = ds.Tables(0).Rows(0)("CodeQR").ToString

                End If
                QR.GetImageCodeQR(QRcode, invNum, Directory.GetCurrentDirectory().ToString() & "\CodeQR\")
            Next

        End Function

        Private Function setQrPath(InvoiceNumber As String, AgyBranchId As String) As DataSet

            Dim dsQR As New DataSet
            Dim objDatabase_QR As New DataBaseCompV2.clsDbOperation

            objDatabase_QR.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase_QR.SPName = "sp_QRDocSoporte"
            objDatabase_QR.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            objParameters = New Collection

            AddParameter("@InvoiceNumber", DbType.String, InvoiceNumber, ParameterDirection.Input)
            AddParameter("@TravelAgyBranchId", DbType.Int32, AgyBranchId, ParameterDirection.Input)

            If objDatabase_QR.ExecuteSP(objParameters) Then
                dsQR = objDatabase_QR.Dataset

                Dim strFac As String
                strFac = ""
                If Directory.Exists(Directory.GetCurrentDirectory().ToString() & "\CodeQR\") Then
                    'System.IO.Directory.Delete(Directory.GetCurrentDirectory().ToString() & "\CodeQR\", vbYes)
                    For Each fichero As String In Directory.GetFiles(Directory.GetCurrentDirectory().ToString() & "\CodeQR\", "*.png")
                        File.Delete(fichero)
                    Next
                Else
                    Directory.CreateDirectory(Directory.GetCurrentDirectory().ToString() & "\CodeQR\")
                End If




            End If
            Return dsQR
        End Function

        Private Function PrintItemSupportDoc(ByVal InvoiceID As Integer)
            rptReportSupp = New Integra_Report.Integra_report.ReportDocument
            Dim oCrParam As New CrystalDecisions.Shared.ParameterField
            Dim MyTable As CrystalDecisions.CrystalReports.Engine.Table
            Dim myLogin As CrystalDecisions.Shared.TableLogOnInfo

            Dim decMonto As Decimal = grdList.Item(grdList.CurrentCell.RowNumber, 5)
            Dim strIataCoin As String = grdList.Item(grdList.CurrentCell.RowNumber, 4)
            MontoLetras = ValorLetras(decMonto, strIataCoin)

            GeneraQR(GetInvoice(InvoiceID), gintTravelAgencyBranchID.ToString)

            Try
                rptReportSupp.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\CxP\rptSupportDocument.rpt")
                rptReportSupp.SetDatabaseLogon(gstrDBUser, gstrDBPassword, gstrDBServerName, gstrDBName)
                rptReportSupp.Refresh()
                rptReportSupp.SetParameterValue("InvoiceID", InvoiceID)
                rptReportSupp.SetParameterValue("TravelAgyBranchId", gintTravelAgencyBranchID)
                rptReportSupp.SetParameterValue("PicturePath", Directory.GetCurrentDirectory().ToString() & "\CodeQR\CodeQR")


            Catch ex As Exception
                MessageBox.Show("Imposible Generar Reporte", "Documento soporte", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try

            For Each MyTable In rptReportSupp.Database.Tables
                myLogin = MyTable.LogOnInfo
                myLogin.ConnectionInfo.Password = gstrDBPassword
                myLogin.ConnectionInfo.UserID = gstrDBUser
                MyTable.ApplyLogOnInfo(myLogin)
            Next

            Me.PrintViewer.DisplayToolbar = True
            PrintViewer.ReportSource = rptReportSupp
            PrintViewer.ParameterFieldInfo = rptReportSupp.ParameterFields
            tabListDetail.SelectedTab = TabPrinter
            '' Agregue esta parte para generar el PDF

            Return rptReportSupp

        End Function

        Private Function GetInvoice(ByVal InvoiceID As String) As String
            Dim objDatabase1 As New DataBaseCompV2.clsDbOperation
            Dim dsFac As New DataSet
            Dim row As DataRow
            Dim InvoiceNumber As String

            objDatabase1.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objParameters = New Collection
            AddParameter("@Invoice", DbType.String, InvoiceID, ParameterDirection.Input)

            objDatabase1.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            objDatabase1.SPName = "SP_GetInvoiceID"


            If objDatabase1.ExecuteSP(objParameters) Then
                dsFac = objDatabase1.Dataset
                For Each row In dsFac.Tables(0).Rows
                    InvoiceNumber = row.Item("InvoiceNumber")
                Next
            End If
            Return InvoiceNumber
        End Function

        Private Sub GeneratePDF(nombreArchivo As String, report As Integra_Report.Integra_report.ReportDocument)
            Try
                Dim bytes As Byte() = New Byte(-1) {}
                Dim rutaTemp As String = System.Configuration.ConfigurationManager.AppSettings("pdfpath").ToString()
                Dim rutaFile As String = System.Configuration.ConfigurationManager.AppSettings("pdfpath").ToString & "\" & nombreArchivo & ".pdf"
                If (Not Directory.Exists(rutaTemp)) Then
                    Directory.CreateDirectory(rutaTemp)
                End If
                report.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, rutaFile)
                bytes = System.IO.File.ReadAllBytes(rutaFile)
                PDFFile = bytes

                Dim exe As New IntegraExceptions.clsException
                exe.SaveException(rutaTemp.ToString + "" + rutaFile, "GeneratePDF", System.Reflection.MethodInfo.GetCurrentMethod.Name, "paso3", "GeneratePDF")

            Catch ex As Exception
                Dim exe As New IntegraExceptions.clsException
                exe.SaveException(ex.Message.ToString, ex.StackTrace.ToString, System.Reflection.MethodInfo.GetCurrentMethod.Name, nombreArchivo, ex.Source.ToString)

                Throw ex
            End Try
        End Sub

#Region "ANULACION DOC SUPPORT"

        Private Sub DeleteDocument()
            Dim Result As Windows.Forms.DialogResult
            Dim State As Integer
            Dim drInvoices() As DataRow
            Dim objDocSupport As New NewDocumentSupport
            Dim datClosingDate As Date
            Dim objDateOfClosing As CountableMovement.clDateOfClosing
            Dim estado As String = Nothing


            If CInt(dsList.Tables(0).Rows(Me.grdList.CurrentCell.RowNumber).Item("TravelAgyBranchId")) <> gintTravelAgencyBranchID Then
                MsgBox("No se puede Anular una Documento Soporte de otra Sucursal")
                Exit Sub
            End If
            objDocSupport.udlFile = gstrBackOfficeUDLName

            'CJaramillo 11/06/2019 - En caso de que la factura este pendiente por EB no se permite la anulacion
            If dsList.Tables(0).Rows(Me.grdList.CurrentCell.RowNumber).Item("estado").ToString() = "2" Then
                MessageBox.Show("No se permite la anulación de Documento Soporte pendientes por facturacion electronica", "Facturacion", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            'ORojas 24/02/2020 - En caso de que la factura este en Contingencia pendiente por EB no se permite la anulacion
            If dsList.Tables(0).Rows(Me.grdList.CurrentCell.RowNumber).Item("estado").ToString() = "9" Then
                MessageBox.Show("No se permite la anulación de Documento Soporte en contingencia pendientes por facturacion electronica", "Facturacion", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If


            If Not IsNothing(Me.grdList.CurrentCell) And Me.grdList.VisibleRowCount > 0 Then


                'mintInvoiceID = dsList.Tables(0).Rows(Me.grdList.CurrentCell.RowNumber).Item("Id")
                mintInvoiceID = grdList.Item(grdList.CurrentCell.RowNumber, 0).ToString()
                drInvoices = dsList.Tables(0).Select("Id=" & mintInvoiceID)

                'drInvoices = dsList.Tables(0).Select("HandledSupportDoc='" & Me.grdList.Item(Me.grdList.CurrentCell.RowNumber, 2) & "' AND TravelAgyBranchId=" & Me.grdList.Item(Me.grdList.CurrentCell.RowNumber, 9))

                If drInvoices.GetLength(0) > 0 Then
                    'mintInvoiceID = drInvoices(0).Item("InvoiceId")
                    If drInvoices(0).Item("estado").ToString().ToUpper() = "ACTIVO" Then
                        State = 1
                        estado = "ACTIVO"
                    ElseIf drInvoices(0).Item("estado").ToString().ToUpper() = "ANULADO" Then
                        State = 2
                        estado = "ANULADO"
                    ElseIf drInvoices(0).Item("estado").ToString().ToUpper() = "FACTURADO" Then
                        State = 3
                        estado = "FACTURADO"
                    End If
                End If

                '        ' Validación de fecha de anulación
                '        ' Si la fecha de anulación (Fecha del sistema) es menor a la fecha de la factura, en cuyo caso no se permite la anulación
                If DateDiff(DateInterval.Day, drInvoices(0).Item("fecha"), Date.Now) < 0 Then
                    MessageBox.Show("La fecha de la anulación es anterior a la fecha del documento soporte. Imposible anular",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Exit Sub
                End If

                Dim exist As Integer = objDocSupport.ExistMovement(mintInvoiceID)

                If exist = 2 Then
                    MessageBox.Show("No puede anular un Documento Soporte que esta afectada por un documento o un egreso", "Documento Soporte", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                ElseIf exist = 1 Then
                    If State = 1 Then
                        If MessageBox.Show("El Documento Soporte seleccionado puede tener depositos aplicados." & Chr(13) & "Esta seguro que desea eliminarlo?" &
                                Chr(13) & "Esta operación no se puede reversar", "Advertencia", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) = MsgBoxResult.Ok Then

                            If CancelInvoice(mintInvoiceID, exist) = False Then
                                MessageBox.Show("No puede anular un Documento Soporte", "Documento Soporte", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                            Else
                                MessageBox.Show("Documento Soporte Anulado", "Documento Soporte", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                            End If
                        End If

                    Else
                        MessageBox.Show("No puede anular un Documento Soporte que no se encuentre " & estado, "Documento Soporte", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    End If

                ElseIf exist = 3 Then
                    If State = 1 Then
                        If MessageBox.Show("Esta seguro que desea eliminar El Documento Soporte seleccionado ?" &
                                Chr(13) & "Esta operación no se puede reversar", "Advertencia", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) = MsgBoxResult.Ok Then

                            If CancelInvoice(mintInvoiceID, exist) = False Then
                                MessageBox.Show("No puede anular un Documento Soporte", "Documento Soporte", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                            Else

                                MessageBox.Show("Documento Soporte Anulado", "Documento Soporte", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                            End If

                        End If
                    Else
                        MessageBox.Show("No puede anular un Documento Soporte que no se encuentre " & estado, "Documento Soporte", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    End If
                ElseIf exist = 0 Then
                    If State = 1 Then
                        If MessageBox.Show("Esta seguro que desea eliminar El Documento Soporte seleccionado ?" &
                                Chr(13) & "Esta operación no se puede reversar", "Advertencia", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) = MsgBoxResult.Ok Then

                            If CancelInvoice(mintInvoiceID, exist) = False Then
                                MessageBox.Show("No puede anular un Documento Soporte", "Documento Soporte", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                            Else

                                MessageBox.Show("Documento Soporte Anulado", "Documento Soporte", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                            End If

                        End If

                    Else
                        MessageBox.Show("No puede anular un Documento Soporte que no se encuentre " & estado, "Documento Soporte", MessageBoxButtons.OK, MessageBoxIcon.Warning)

                    End If

                    'Else
                    '    If State = 1 Then
                    '        Result = MessageBox.Show("Se dispone a anular el documento soporte Actual" & vbNewLine _
                    '        & "Este proceso no se puede deshacer, Desea Continuar?", "Documento Soporte", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
                    '        If Result = DialogResult.Yes Then
                    '            CancelInvoice(mintInvoiceID)
                    '        End If
                    '    Else
                    '        MessageBox.Show("No puede anular un Documento Soporte que no se encuentre activa", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    '    End If
                End If

            End If




        End Sub

        Private Function CancelInvoice(ByVal InvoiceId As Integer, ByVal exist As Integer) As Boolean
            Dim objDocSupport As New NewDocumentSupport
            Dim ds As DataSet
            Dim ProcessOK As Boolean

            ProcessOK = True
            objDocSupport.Id = InvoiceId
            objDocSupport.udlFile = gstrBackOfficeUDLName

            '''''''''''''''   
            'objDocSupport.NoteNumber = strNumero

            Try

                objDocSupport.Existe = exist

                If objDocSupport.Cancel(gstrUsuario) Then
                    Dim frmDocAnulado As New frmAnulacionDocumento
                    frmDocAnulado.AnulacionDocumento = "Documento Soporte Anulado" & vbNewLine &
                      "Numero de Nota Credito generada: " & objDocSupport.NoteNumber
                    frmDocAnulado.StartPosition = FormStartPosition.CenterParent
                    frmDocAnulado.ShowDialog()

                    Dim drInvoices() As DataRow

                    objDocSupport.DocumentNumber = Me.grdList.Item(Me.grdList.CurrentCell.RowNumber, 2)
                    drInvoices = dsList.Tables(0).Select("factura='" & Me.grdList.Item(Me.grdList.CurrentCell.RowNumber, 2) & "'")
                    If drInvoices.GetLength(0) > 0 Then
                        objDocSupport.DocumentNumber = drInvoices(0).Item("factura")
                    End If
                    '    ''

                    objDocSupport.DocumentNumber = dsList.Tables(0).Rows(Me.grdList.CurrentCell.RowNumber).Item("factura")
                    objDocSupport.AgencyBranchID = gintTravelAgencyBranchID
                    ds = objDocSupport.LIST(False)
                    dsList = ds
                    PopulateInvoiceList(ds.Tables(0))

                    ''Se genera la representacion grafica

                    Dim docSup = objDocSupport

                    GenerateGraphicRepresentationNote(docSup)


                Else
                    MessageBox.Show("Imposible Anular Documento Soporte", "Documento Soporte", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
            Catch ex As Exception
                Dim exe As New IntegraExceptions.clsException
                exe.SaveException(ex.Message.ToString, ex.StackTrace.ToString, System.Reflection.MethodInfo.GetCurrentMethod.Name, "", ex.Source.ToString)
                MessageBox.Show("Imposible Anular Documento Soporte", "Documento Soporte", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                MessageBox.Show(ex.Message.ToString)
                ProcessOK = False
            End Try

            GeneraQRNoteDocSupport(objDocSupport.NoteId, gintTravelAgencyBranchID.ToString)
            Return ProcessOK
        End Function


        Private Sub PopulateInvoiceList(ByVal dtInvoice As DataTable)
            Me.grdList.DataSource = dtInvoice
            With grdList.TableStyles(0)
                .MappingName = dsList.Tables(0).TableName
                .GridColumnStyles(0).MappingName = "Nombre"
                .GridColumnStyles(1).MappingName = "InvoiceId"
                .GridColumnStyles(2).MappingName = "InvoiceNumber"
                .GridColumnStyles(3).MappingName = "ExpirationDate"
                .GridColumnStyles(4).MappingName = "CoinIATACode"
                .GridColumnStyles(5).MappingName = "InvoiceValue"
                .GridColumnStyles(6).MappingName = ""
                .GridColumnStyles(7).MappingName = "Estado"
                .GridColumnStyles(8).MappingName = ""

            End With
        End Sub


        Private Sub GenerateGraphicRepresentationNote(noteCancel As NewDocumentSupport)
            Try
                'Dim otConcep As String

                '    otConcep = "Notas"
                Dim idNota = noteCancel.NoteId
                Dim noteNumber = noteCancel.NoteNumber
                rptReportNoteDocSupp = PrintNote(noteNumber, idNota)


                If rptReportNoteDocSupp IsNot Nothing Then
                    PrintDocumentNote(rptReportNoteDocSupp, True)
                    noteCancel.generateGraphicRepresentationNote(8, PDFFile, True, strNombrePDF)

                Else
                    noteCancel.generateGraphicRepresentationNote(8, PDFFile, True, strNombrePDF)

                End If
            Catch ex As Exception
                MessageBox.Show("No se logro enviar la representación grafica del documento: " & ex.Message, "Representación grafica", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                'Throw ex
            End Try
        End Sub


        Private Function PrintNote(ByVal noteNumber As String, ByVal idNota As Integer)
            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            rptReportNoteDocSupp = New Integra_Report.Integra_report.ReportDocument
            Dim oCrParam As New CrystalDecisions.Shared.ParameterField
            Dim MyTable As CrystalDecisions.CrystalReports.Engine.Table
            Dim myLogin As CrystalDecisions.Shared.TableLogOnInfo
            Dim oNotesToQR As New NewDocumentSupport


            oNotesToQR.udlFile = gstrBackOfficeUDLName
            'oNotesToQR.createQRtoprint(IdNote, IdNote, gintTravelAgencyBranchID)

            GeneraQRNoteDocSupport(idNota, gintTravelAgencyBranchID.ToString)
            Try
                rptReportNoteDocSupp.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\CxP\NotesSupplierDocSup.rpt")
                rptReportNoteDocSupp.SetDatabaseLogon(gstrDBUser, gstrDBPassword, gstrDBServerName, gstrDBName)
                rptReportNoteDocSupp.Refresh()
                rptReportNoteDocSupp.SetParameterValue("@InitialNoteNumber", noteNumber)
                rptReportNoteDocSupp.SetParameterValue("@FinalNoteNumber", noteNumber)
                rptReportNoteDocSupp.SetParameterValue("@TravelAgyBranchId", gintTravelAgencyBranchID)
                rptReportNoteDocSupp.SetParameterValue("picturePath", Directory.GetCurrentDirectory().ToString() & "\CodeQR\CodeQR")


            Catch ex As Exception
                MessageBox.Show("Imposible Generar Reporte", "Documento soporte", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try

            For Each MyTable In rptReportNoteDocSupp.Database.Tables
                myLogin = MyTable.LogOnInfo
                myLogin.ConnectionInfo.Password = gstrDBPassword
                myLogin.ConnectionInfo.UserID = gstrDBUser
                MyTable.ApplyLogOnInfo(myLogin)
            Next

            Me.PrintViewer.DisplayToolbar = True
            PrintViewer.ReportSource = rptReportNoteDocSupp
            PrintViewer.ParameterFieldInfo = rptReportNoteDocSupp.ParameterFields
            tabListDetail.SelectedTab = TabPrinter
            '' Agregue esta parte para generar el PDF

            Return rptReportNoteDocSupp


        End Function

        Private Function PrintDocumentNote(ByVal Report As Integra_Report.Integra_report.ReportDocument, Optional ByVal PDF As Boolean = False)
            Dim PaperDefault As New System.Drawing.Printing.PrintDocument
            Dim NamePaper As String

            Try


                NamePaper = PaperDefault.PrinterSettings.DefaultPageSettings.PaperSize.PaperName
                If NamePaper = "Amadeus" Then
                    Me.PrintViewer.DisplayToolbar = True
                    PrintViewer.ReportSource = Report
                    PrintViewer.ParameterFieldInfo = Report.ParameterFields
                    tabListDetail.SelectedTab = TabPrinter
                Else
                    'MsgBox("No existe el papel definido para impresión, o este no esta como defecto. Puede que la vista no coincida", MsgBoxStyle.Critical, "Papel No definido")
                    Me.PrintViewer.DisplayToolbar = True
                    PrintViewer.ReportSource = Report
                    PrintViewer.ParameterFieldInfo = Report.ParameterFields
                    tabListDetail.SelectedTab = TabPrinter
                End If
                'CJaramillo [EB] revisamos si dse debe o no generar el PDF
                If PDF Then
                    Dim random As Random = New Random()
                    PrintViewer.Refresh()
                    Dim strNomDummy = IdPritingInvoiceDocSup + "_" + random.Next(0, 1000000).ToString()
                    strNombrePDF = System.Configuration.ConfigurationManager.AppSettings("pdfpath").ToString & "\" & strNomDummy & ".pdf"

                    Dim exe As New IntegraExceptions.clsException
                    exe.SaveException(strNomDummy.ToString + "" + strNombrePDF, "PrintDocument", System.Reflection.MethodInfo.GetCurrentMethod.Name, "paso2", "PrintDocument")


                    GeneratePDF(strNomDummy, Report)
                End If
            Catch ex As Exception
                Throw ex
            End Try
            'Me.Refresh()
        End Function

        Private Function GeneraQRNoteDocSupport(IdNote As Integer, AgyBranchId As String)

            Dim objNoteDocSup As New NewDocumentSupport

            Dim QR As New Integra_Base.Integra_Base.QRCode
            Dim rptReport As New Integra_Report.Integra_report.ReportDocument
            Dim oCrParam As New CrystalDecisions.Shared.ParameterField
            Dim resDs As New DataSet
            Dim row As DataRow
            Dim QRcode As String = ""
            Dim cufeUUID As String = ""
            Dim noteNum As String
            Dim noteId As Integer
            Dim clearUUID As String
            Dim tipo As String


            resDs = setQrPathNoteDocSoporte(IdNote, AgyBranchId)
            For Each row In resDs.Tables(0).Rows
                QRcode = row.Item("CodeQRNote").ToString
                cufeUUID = row.Item("UUID").ToString
                noteNum = row.Item("NoteNumber").ToString ' REVISAR INT
                clearUUID = row.Item("ClearUuid").ToString ' 
                tipo = row.Item("Tipo").ToString ' 
                If QRcode = "" And (Not cufeUUID.Equals("")) Then
                    Dim ds As New DataSet

                    noteId = Integer.Parse(row.Item("ID").ToString)
                    objNoteDocSup.udlFile = "BackOffice.udl"
                    'CUFE = oInvoice.GeneraCUFE(row.Item("InvoiceId")) 'llamado 2 .
                    objNoteDocSup.GenerateNoteQR(cufeUUID, clearUUID, IdNote, tipo) 'llamado 2
                    ds = setQrPathNoteDocSoporte(IdNote, AgyBranchId)
                    QRcode = ds.Tables(0).Rows(0)("CodeQRNote").ToString

                End If
                QR.GetImageCodeQR(QRcode, noteNum, Directory.GetCurrentDirectory().ToString() & "\CodeQR\")
            Next

        End Function

        Private Function setQrPathNoteDocSoporte(IdNote As Integer, AgyBranchId As String) As DataSet

            Dim dsQR As New DataSet
            Dim objDatabase_QR As New DataBaseCompV2.clsDbOperation

            objDatabase_QR.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase_QR.SPName = "sp_QRNoteDocSoporte"
            objDatabase_QR.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            objParameters = New Collection

            AddParameter("@NoteID", DbType.String, IdNote, ParameterDirection.Input)
            AddParameter("@TravelAgyBranchId", DbType.Int32, AgyBranchId, ParameterDirection.Input)

            If objDatabase_QR.ExecuteSP(objParameters) Then
                dsQR = objDatabase_QR.Dataset

                Dim strFac As String
                strFac = ""
                If Directory.Exists(Directory.GetCurrentDirectory().ToString() & "\CodeQR\") Then
                    'System.IO.Directory.Delete(Directory.GetCurrentDirectory().ToString() & "\CodeQR\", vbYes)
                    For Each fichero As String In Directory.GetFiles(Directory.GetCurrentDirectory().ToString() & "\CodeQR\", "*.png")
                        File.Delete(fichero)
                    Next
                Else
                    Directory.CreateDirectory(Directory.GetCurrentDirectory().ToString() & "\CodeQR\")
                End If




            End If
            Return dsQR
        End Function

#End Region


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
            ''Me.PrintDocumentSupport(Me.PrintViewerSupportDoc.ReportSource, "Amadeus")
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

        Private Function PrintDocument(ByVal Report As Integra_Report.Integra_report.ReportDocument, Optional ByVal PDF As Boolean = False)
            Dim PaperDefault As New System.Drawing.Printing.PrintDocument
            Dim NamePaper As String

            Try


                NamePaper = PaperDefault.PrinterSettings.DefaultPageSettings.PaperSize.PaperName
                If NamePaper = "Amadeus" Then
                    Me.PrintViewer.DisplayToolbar = True
                    PrintViewer.ReportSource = Report
                    PrintViewer.ParameterFieldInfo = Report.ParameterFields
                    tabListDetail.SelectedTab = TabPrinter
                Else
                    'MsgBox("No existe el papel definido para impresión, o este no esta como defecto. Puede que la vista no coincida", MsgBoxStyle.Critical, "Papel No definido")
                    Me.PrintViewer.DisplayToolbar = True
                    PrintViewer.ReportSource = Report
                    PrintViewer.ParameterFieldInfo = Report.ParameterFields
                    tabListDetail.SelectedTab = TabPrinter
                End If
                'CJaramillo [EB] revisamos si dse debe o no generar el PDF
                If PDF Then
                    Dim random As Random = New Random()
                    PrintViewer.Refresh()
                    Dim strNomDummy = IdPritingInvoiceDocSup + "_" + random.Next(0, 1000000).ToString()
                    strNombrePDF = System.Configuration.ConfigurationManager.AppSettings("pdfpath").ToString & "\" & strNomDummy & ".pdf"

                    Dim exe As New IntegraExceptions.clsException
                    exe.SaveException(strNomDummy.ToString + "" + strNombrePDF, "PrintDocument", System.Reflection.MethodInfo.GetCurrentMethod.Name, "paso2", "PrintDocument")


                    GeneratePDF(strNomDummy, Report)
                End If
            Catch ex As Exception
                Throw ex
            End Try
            'Me.Refresh()
        End Function


        Private Function setPrefix(AgyBranchId As Integer, ByVal ContingencyValue As Integer) As String

            Dim dsFac As New DataSet
            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            Dim Prefix As String
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.SPName = "FE_LoadPrefix"
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            objParameters = New Collection
            AddParameter("@TravelAgyBranchId", DbType.Int32, AgyBranchId, ParameterDirection.Input)
            If ContingencyValue = 0 Or ContingencyValue = 1 Then
                AddParameter("@AccID", DbType.Int32, 1, ParameterDirection.Input)
            Else
                AddParameter("@AccID", DbType.Int32, 83, ParameterDirection.Input)

            End If

            Prefix = ""
            If objDatabase.ExecuteSP(objParameters) Then

                dsFac = objDatabase.Dataset

                Dim row As DataRow
                Dim strFac As String
                Dim strMoneda As String
                Prefix = ""

                For Each row In dsFac.Tables(0).Rows
                    Prefix = row.Item("Prefix")
                Next
            End If
            Return Prefix
        End Function


        Private Sub LoadPayments()

            Dim objDb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
            Dim dsCExtendedProperties As DataSet
            'Dim intTables As Integer
            oParams = New Collection
            objDb.UDLFile = System.Environment.SystemDirectory & "/databasesConnections/" & gstrBackOfficeUDLName
            objDb.SPName = "sp_listPaymentMethods"
            objDb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset



            'AddParameter("@bEmployeeId", True, DbType.Boolean)
            'AddParameter("@CUSTOMERID", Me.CustomerId, DbType.Int64)

            If objDb.ExecuteSP(oParams) Then
                dsCExtendedProperties = objDb.Dataset
                objDb = Nothing
                RemoveHandler cboPayment.SelectedIndexChanged, AddressOf cboPayment_SelectedIndexChanged
                'If dsCExtendedProperties.Tables.Count > 0 Then
                'cboCostCenter.DataSource = dsCExtendedProperties.Tables(intTables)
                cboPayment.DataSource = dsCExtendedProperties.Tables(0)
                cboPayment.ValueMember = "ID"
                cboPayment.DisplayMember = "Name"
                cboPayment.Refresh()
                'intTables += 1
                AddHandler cboPayment.SelectedIndexChanged, AddressOf cboPayment_SelectedIndexChanged
            End If


        End Sub

        Private Sub cboPayment_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboPayment.SelectedIndexChanged

        End Sub

        Private Sub txtValorPago_TextChanged(sender As Object, e As EventArgs) Handles txtValorPago.TextChanged

            If Me.txtValor.Text.Length > 0 Then

                Try
                    Format(CDec(Me.txtValorPago.Text), "###,###,###.00")

                Catch ex As Exception
                    Me.txtValorPago.Text = "0.00"
                    Me.txtValorPago.Focus()
                End Try
            End If
        End Sub

        Private Sub cmdAddPayment_Click(sender As Object, e As EventArgs) Handles cmdAddPayment.Click
            Call AddPaymentToGrid()
        End Sub

        Private Function AddPaymentToGrid()
            Dim intIndex As Integer
            Dim drRow As DataRow

            drRow = mdsPaymentDetail.Tables(0).NewRow
            drRow.Item(0) = Me.cboPayment.SelectedValue  'PaymentMethodID
            drRow.Item(5) = CType(Me.txtValorPago.Text, Decimal) 'Amount    
            drRow.Item(8) = CType(Me.cboPayment.Text, String)  'PaymentMethodName

            mdsPaymentDetail.Tables(0).Rows.Add(drRow)

            If mdsPaymentDetail.Tables(0).Rows.Count > 0 Then
                StylePayments()
            End If
        End Function



        Private Sub StylePayments()
            Me.grdPayments.DataSource = mdsPaymentDetail.Tables("PaymentMethod")
            Me.grdPayments.TableStyles(0).MappingName = mdsPaymentDetail.Tables("PaymentMethod").TableName
            Me.grdPayments.TableStyles(0).GridColumnStyles(0).MappingName = "PaymentMethodName"
            Me.grdPayments.TableStyles(0).GridColumnStyles(1).MappingName = "Amount"

            Call TotalizarValorPagado()

        End Sub


        Private Sub TotalizarValorPagado()

            Dim valorPagado As Decimal
            Dim valorDocument As Decimal

            If (mdsPaymentDetail.Tables("PaymentMethod").Rows.Count > 0) Then
                valorPagado = Convert.ToDecimal(mdsPaymentDetail.Tables("PaymentMethod").Compute("SUM(Amount)", ""))
            End If
            If mdsProductsDocument.Tables("ProductsDocument").Rows.Count > 0 Then
                valorDocument = Convert.ToDecimal(mdsProductsDocument.Tables("ProductsDocument").Compute("SUM(Total)", ""))
            End If

            txtValorPago.Text = valorDocument - valorPagado

        End Sub



        Private Function AddProductsToGrid(objfrmPag As frmItemDocumentoSoporte)
            Dim drRow As DataRow
            Dim totalvalor As Decimal


            'ValorNetoproducto = objfrmPag.txtValorNetoProducto.Text
            If IsNothing(mdsProductsDocument) = False Then

                For Each row As DataRow In mdsTaxesDetail.Tables(0).Rows

                    If mdsProductsDocument.Tables("ProductsDocument").Select(String.Format("IdProduct={0}", CType(row.Item("ProductID"), Integer))).Count() = 0 Then

                        Dim totalTax As Decimal = 0
                        Dim products As DataRow() = mdsTaxesDetail.Tables(0).Select(String.Format("ProductID={0}", CType(row.Item("ProductID"), Integer)))

                        For Each product In products
                            totalTax += CDec(product.Item("Amount"))
                        Next

                        drRow = mdsProductsDocument.Tables("ProductsDocument").NewRow
                        drRow.Item(0) = CType(row.Item("ProductID"), Integer)  'ProductID
                        drRow.Item(1) = CType(row.Item("Product"), String) ' Nombre producto
                        drRow.Item(2) = CType(row.Item(8), Decimal)  'Valor producto
                        drRow.Item(3) = CType(totalTax, Decimal)  'Suma de taxes por producto
                        drRow.Item(4) = CType(CDec(row.Item(8)) + totalTax, Decimal)  'Total por producto

                        mdsProductsDocument.Tables("ProductsDocument").Rows.Add(drRow)

                    End If

                Next

                If mdsTaxesDetail.Tables(0).Rows.Count = 0 Then

                    'Agrega solo uno

                    mintIdProduct = objfrmPag.Product1
                    NameProduct = objfrmPag.ProductName
                    ValorProducto = objfrmPag.txtValorProducto.Text
                    ValorNetoproducto = objfrmPag.txtValorNetoProducto.Text
                    ValorImpuesto = "0.00"
                    NameProduct = objfrmPag.cboProducts.Text

                    drRow = mdsProductsDocument.Tables("ProductsDocument").NewRow
                    drRow.Item(0) = CType(mintIdProduct, Integer)  'ProductID
                    drRow.Item(1) = CType(NameProduct, String) ' Nombre producto
                    drRow.Item(2) = CType(CDec(ValorProducto), Decimal)  'Valor producto
                    drRow.Item(3) = CType(CDec(ValorImpuesto), Decimal)  'Suma de taxes por producto
                    drRow.Item(4) = CType(CDec(ValorNetoproducto), Decimal)  'Total por producto
                    Validation = objfrmPag.Save
                    mdsProductsDocument.Tables("ProductsDocument").Rows.Add(drRow)

                    totalvalor = Convert.ToDecimal(mdsProductsDocument.Tables("ProductsDocument").Compute("SUM(Total)", ""))
                    txtValor.Text = totalvalor
                    txtValorPago.Text = totalvalor
                    StyleProducts()
                Else
                    totalvalor = Convert.ToDecimal(mdsProductsDocument.Tables("ProductsDocument").Compute("SUM(Total)", ""))
                    txtValor.Text = totalvalor
                    txtValorPago.Text = totalvalor
                    'Dim result As Decimal
                    'result = Convert.ToDecimal(mdsProductsDocument.Tables(0)("SUM(Amount)"))

                    If mdsProductsDocument.Tables(0).Rows.Count > 0 Then
                        StyleProducts()
                    End If
                End If








            End If
        End Function



        Private Sub StyleProducts()
            Me.grdFactura.DataSource = mdsProductsDocument.Tables("ProductsDocument")
            Me.grdFactura.TableStyles(0).MappingName = mdsProductsDocument.Tables("ProductsDocument").TableName
            Me.grdFactura.TableStyles(0).GridColumnStyles(0).MappingName = "IdProduct"
            Me.grdFactura.TableStyles(0).GridColumnStyles(1).MappingName = "NombreProducto"
            Me.grdFactura.TableStyles(0).GridColumnStyles(2).MappingName = "Valor"
            Me.grdFactura.TableStyles(0).GridColumnStyles(3).MappingName = "Retenciones"
            Me.grdFactura.TableStyles(0).GridColumnStyles(4).MappingName = "Total"

        End Sub

        Private Sub grdPayments_Navigate(sender As Object, ne As NavigateEventArgs) Handles grdPayments.Navigate

        End Sub


#Region "DATASETS"
        Private Sub CreatePaymentMethods()
            Dim objPaymentMethods As New Treasury.clsCreateTreassuryDatasets
            mdsPaymentDetail = objPaymentMethods.CreatePaymentMethods
            objPaymentMethods = Nothing
        End Sub

        Private Sub CreateProductsDocument()
            Dim objProductsDocument As New Treasury.clsCreateTreassuryDatasets
            mdsProductsDocument = objProductsDocument.CreateProductsDocument
            objProductsDocument = Nothing
        End Sub

        Private Sub CreateTaxestMethods()
            Dim objTaxesMethods As New Treasury.clsCreateTreassuryDatasets
            mdsTaxesDetail = objTaxesMethods.CreateTaxesDataset
            objTaxesMethods = Nothing
        End Sub

        Private Sub cmdRemovePayment_Click(sender As Object, e As EventArgs) Handles cmdRemovePayment.Click
            If mdsPaymentDetail.Tables("PaymentMethod").Rows.Count = 0 Then
                MessageBox.Show("No hay mas información en la lista", "Métodos de Pago", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Else
                Dim actRow1 As Integer
                actRow1 = Me.grdPayments.CurrentCell.RowNumber
                mdsPaymentDetail.Tables("PaymentMethod").Rows.RemoveAt(actRow1)
                'dtGridInvoice.Refresh()
                Call TotalizarValorPagado()
            End If
        End Sub

        Private Sub btnExportar_Click(sender As Object, e As EventArgs) Handles btnExportar.Click
            Dim Print As New PrintToPrint()
            Dim report As ReportDocument = Me.PrintViewer.ReportSource
            report.PrintToPrinter(Print.copias.Value, Print.Coll.Checked, Print.Init.Value, Print.End_.Value)

        End Sub


#End Region

    End Class
End Namespace

