Imports System.IO
Imports System.Windows.Forms
Imports BackOffice.Backoffice

Namespace PortafolioManagement
    Public Class frmPortfolio
        'Inherits IntegraMenuUserC.IntegraForm

        Inherits IntegraMenuUserC.ucIntegraBase


        Public Event Desechar(ByVal TagID As Integer)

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
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents txtValue As System.Windows.Forms.TextBox
        Friend WithEvents cmdSearch As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents optInvoiceNumber As System.Windows.Forms.RadioButton
        Friend WithEvents grdInvoiceBalance As System.Windows.Forms.DataGrid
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
        Friend WithEvents DataGridTableStyle2 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn10 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn11 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn12 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn13 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn14 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn15 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn16 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents optFirstName As System.Windows.Forms.RadioButton
        Friend WithEvents optDocumentNumber As System.Windows.Forms.RadioButton
        Friend WithEvents optLastName As System.Windows.Forms.RadioButton
        Friend WithEvents optAll As System.Windows.Forms.RadioButton
        Friend WithEvents cboListTravelAgencyBranchs As System.Windows.Forms.ComboBox
        Friend WithEvents DataGridTableStyle3 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn17 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn18 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn19 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn20 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents grdSaldos As System.Windows.Forms.DataGrid
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents cboTipo As System.Windows.Forms.ComboBox
        Friend WithEvents btnImprimir2 As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
        Friend WithEvents DataGridTextBoxColumn21 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn22 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTableStyle4 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn23 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn24 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn25 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn26 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn27 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn28 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn29 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn30 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn31 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTableStyle5 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn32 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn33 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn34 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents Panel3 As System.Windows.Forms.Panel
        Friend WithEvents Panel2 As System.Windows.Forms.Panel
        Friend WithEvents Panel1 As System.Windows.Forms.Panel
        Friend WithEvents DataGridTextBoxColumn35 As System.Windows.Forms.DataGridTextBoxColumn
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.components = New System.ComponentModel.Container()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmPortfolio))
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.cboTipo = New System.Windows.Forms.ComboBox()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.cboListTravelAgencyBranchs = New System.Windows.Forms.ComboBox()
            Me.optAll = New System.Windows.Forms.RadioButton()
            Me.optLastName = New System.Windows.Forms.RadioButton()
            Me.optDocumentNumber = New System.Windows.Forms.RadioButton()
            Me.optInvoiceNumber = New System.Windows.Forms.RadioButton()
            Me.optFirstName = New System.Windows.Forms.RadioButton()
            Me.cmdSearch = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.txtValue = New System.Windows.Forms.TextBox()
            Me.GroupBox2 = New System.Windows.Forms.GroupBox()
            Me.grdInvoiceBalance = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn5 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn6 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn7 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn8 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn21 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn9 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTableStyle2 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn10 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn11 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn12 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn13 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn15 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn14 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn16 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTableStyle4 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn23 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn24 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn25 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn26 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn27 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn28 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn29 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn30 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn31 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.grdSaldos = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle3 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn17 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn18 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn19 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn22 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn20 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTableStyle5 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn32 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn33 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn34 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn35 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.btnImprimir2 = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.Panel3 = New System.Windows.Forms.Panel()
            Me.Panel2 = New System.Windows.Forms.Panel()
            Me.Panel1 = New System.Windows.Forms.Panel()
            Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
            Me.GroupBox1.SuspendLayout()
            Me.GroupBox2.SuspendLayout()
            CType(Me.grdInvoiceBalance, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.grdSaldos, System.ComponentModel.ISupportInitialize).BeginInit()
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
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.cboTipo)
            Me.GroupBox1.Controls.Add(Me.Label1)
            Me.GroupBox1.Controls.Add(Me.cboListTravelAgencyBranchs)
            Me.GroupBox1.Controls.Add(Me.optAll)
            Me.GroupBox1.Controls.Add(Me.optLastName)
            Me.GroupBox1.Controls.Add(Me.optDocumentNumber)
            Me.GroupBox1.Controls.Add(Me.optInvoiceNumber)
            Me.GroupBox1.Controls.Add(Me.optFirstName)
            Me.GroupBox1.Controls.Add(Me.cmdSearch)
            Me.GroupBox1.Controls.Add(Me.txtValue)
            Me.GroupBox1.Location = New System.Drawing.Point(3, 74)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(851, 84)
            Me.GroupBox1.TabIndex = 0
            Me.GroupBox1.TabStop = False
            '
            'cboTipo
            '
            Me.cboTipo.Location = New System.Drawing.Point(368, 59)
            Me.cboTipo.Name = "cboTipo"
            Me.cboTipo.Size = New System.Drawing.Size(121, 21)
            Me.cboTipo.TabIndex = 11
            Me.cboTipo.Visible = False
            '
            'Label1
            '
            Me.Label1.AutoSize = True
            Me.Label1.Location = New System.Drawing.Point(280, 59)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(78, 13)
            Me.Label1.TabIndex = 10
            Me.Label1.Text = "Tipo de Cliente"
            Me.Label1.Visible = False
            '
            'cboListTravelAgencyBranchs
            '
            Me.cboListTravelAgencyBranchs.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboListTravelAgencyBranchs.Enabled = False
            Me.cboListTravelAgencyBranchs.Location = New System.Drawing.Point(360, 32)
            Me.cboListTravelAgencyBranchs.Name = "cboListTravelAgencyBranchs"
            Me.cboListTravelAgencyBranchs.Size = New System.Drawing.Size(208, 21)
            Me.cboListTravelAgencyBranchs.TabIndex = 9
            '
            'optAll
            '
            Me.optAll.Checked = True
            Me.optAll.Location = New System.Drawing.Point(3, 32)
            Me.optAll.Name = "optAll"
            Me.optAll.Size = New System.Drawing.Size(157, 22)
            Me.optAll.TabIndex = 8
            Me.optAll.TabStop = True
            Me.optAll.Text = "Ver todas Las Facturas"
            '
            'optLastName
            '
            Me.optLastName.Location = New System.Drawing.Point(464, 10)
            Me.optLastName.Name = "optLastName"
            Me.optLastName.Size = New System.Drawing.Size(80, 19)
            Me.optLastName.TabIndex = 7
            Me.optLastName.Text = "Apellido"
            Me.optLastName.Visible = False
            '
            'optDocumentNumber
            '
            Me.optDocumentNumber.Location = New System.Drawing.Point(176, 10)
            Me.optDocumentNumber.Name = "optDocumentNumber"
            Me.optDocumentNumber.Size = New System.Drawing.Size(168, 19)
            Me.optDocumentNumber.TabIndex = 6
            Me.optDocumentNumber.Text = "Documento Identificación"
            '
            'optInvoiceNumber
            '
            Me.optInvoiceNumber.Location = New System.Drawing.Point(3, 10)
            Me.optInvoiceNumber.Name = "optInvoiceNumber"
            Me.optInvoiceNumber.Size = New System.Drawing.Size(167, 19)
            Me.optInvoiceNumber.TabIndex = 2
            Me.optInvoiceNumber.Text = "Número de Factura"
            '
            'optFirstName
            '
            Me.optFirstName.Location = New System.Drawing.Point(360, 10)
            Me.optFirstName.Name = "optFirstName"
            Me.optFirstName.Size = New System.Drawing.Size(80, 19)
            Me.optFirstName.TabIndex = 3
            Me.optFirstName.Text = "Nombre"
            '
            'cmdSearch
            '
            Me.cmdSearch.Location = New System.Drawing.Point(496, 59)
            Me.cmdSearch.Name = "cmdSearch"
            Me.cmdSearch.Size = New System.Drawing.Size(75, 21)
            Me.cmdSearch.TabIndex = 5
            Me.cmdSearch.Text = "Buscar"
            '
            'txtValue
            '
            Me.txtValue.Enabled = False
            Me.txtValue.Location = New System.Drawing.Point(184, 32)
            Me.txtValue.Name = "txtValue"
            Me.txtValue.Size = New System.Drawing.Size(160, 20)
            Me.txtValue.TabIndex = 1
            '
            'GroupBox2
            '
            Me.GroupBox2.Controls.Add(Me.grdInvoiceBalance)
            Me.GroupBox2.Controls.Add(Me.grdSaldos)
            Me.GroupBox2.Controls.Add(Me.btnImprimir2)
            Me.GroupBox2.Location = New System.Drawing.Point(0, 164)
            Me.GroupBox2.Name = "GroupBox2"
            Me.GroupBox2.Size = New System.Drawing.Size(851, 498)
            Me.GroupBox2.TabIndex = 1
            Me.GroupBox2.TabStop = False
            '
            'grdInvoiceBalance
            '
            Me.grdInvoiceBalance.DataMember = ""
            Me.grdInvoiceBalance.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdInvoiceBalance.Location = New System.Drawing.Point(16, 19)
            Me.grdInvoiceBalance.Name = "grdInvoiceBalance"
            Me.grdInvoiceBalance.ReadOnly = True
            Me.grdInvoiceBalance.Size = New System.Drawing.Size(829, 182)
            Me.grdInvoiceBalance.TabIndex = 0
            Me.grdInvoiceBalance.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1, Me.DataGridTableStyle2, Me.DataGridTableStyle4})
            '
            'DataGridTableStyle1
            '
            Me.DataGridTableStyle1.DataGrid = Me.grdInvoiceBalance
            Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3, Me.DataGridTextBoxColumn4, Me.DataGridTextBoxColumn5, Me.DataGridTextBoxColumn6, Me.DataGridTextBoxColumn7, Me.DataGridTextBoxColumn8, Me.DataGridTextBoxColumn21, Me.DataGridTextBoxColumn9})
            Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn1
            '
            Me.DataGridTextBoxColumn1.Format = ""
            Me.DataGridTextBoxColumn1.FormatInfo = Nothing
            Me.DataGridTextBoxColumn1.HeaderText = "ID"
            Me.DataGridTextBoxColumn1.Width = 0
            '
            'DataGridTextBoxColumn2
            '
            Me.DataGridTextBoxColumn2.Format = ""
            Me.DataGridTextBoxColumn2.FormatInfo = Nothing
            Me.DataGridTextBoxColumn2.HeaderText = "Factura"
            Me.DataGridTextBoxColumn2.Width = 75
            '
            'DataGridTextBoxColumn3
            '
            Me.DataGridTextBoxColumn3.Format = ""
            Me.DataGridTextBoxColumn3.FormatInfo = Nothing
            Me.DataGridTextBoxColumn3.HeaderText = "Cliente"
            Me.DataGridTextBoxColumn3.Width = 150
            '
            'DataGridTextBoxColumn4
            '
            Me.DataGridTextBoxColumn4.Format = ""
            Me.DataGridTextBoxColumn4.FormatInfo = Nothing
            Me.DataGridTextBoxColumn4.HeaderText = "Fecha Factura"
            Me.DataGridTextBoxColumn4.Width = 75
            '
            'DataGridTextBoxColumn5
            '
            Me.DataGridTextBoxColumn5.Format = ""
            Me.DataGridTextBoxColumn5.FormatInfo = Nothing
            Me.DataGridTextBoxColumn5.HeaderText = "Fecha Vencimiento"
            Me.DataGridTextBoxColumn5.Width = 75
            '
            'DataGridTextBoxColumn6
            '
            Me.DataGridTextBoxColumn6.Format = ""
            Me.DataGridTextBoxColumn6.FormatInfo = Nothing
            Me.DataGridTextBoxColumn6.HeaderText = "Moneda"
            Me.DataGridTextBoxColumn6.Width = 75
            '
            'DataGridTextBoxColumn7
            '
            Me.DataGridTextBoxColumn7.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn7.Format = "###,###,###.00"
            Me.DataGridTextBoxColumn7.FormatInfo = Nothing
            Me.DataGridTextBoxColumn7.HeaderText = "Valor"
            Me.DataGridTextBoxColumn7.Width = 75
            '
            'DataGridTextBoxColumn8
            '
            Me.DataGridTextBoxColumn8.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn8.Format = "###,###,###.00"
            Me.DataGridTextBoxColumn8.FormatInfo = Nothing
            Me.DataGridTextBoxColumn8.HeaderText = "Abonos"
            Me.DataGridTextBoxColumn8.Width = 75
            '
            'DataGridTextBoxColumn21
            '
            Me.DataGridTextBoxColumn21.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn21.Format = "###,###,###.00"
            Me.DataGridTextBoxColumn21.FormatInfo = Nothing
            Me.DataGridTextBoxColumn21.HeaderText = "Cargos"
            Me.DataGridTextBoxColumn21.Width = 75
            '
            'DataGridTextBoxColumn9
            '
            Me.DataGridTextBoxColumn9.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn9.Format = "###,###,###.00"
            Me.DataGridTextBoxColumn9.FormatInfo = Nothing
            Me.DataGridTextBoxColumn9.HeaderText = "Saldo"
            Me.DataGridTextBoxColumn9.Width = 75
            '
            'DataGridTableStyle2
            '
            Me.DataGridTableStyle2.DataGrid = Me.grdInvoiceBalance
            Me.DataGridTableStyle2.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn10, Me.DataGridTextBoxColumn11, Me.DataGridTextBoxColumn12, Me.DataGridTextBoxColumn13, Me.DataGridTextBoxColumn15, Me.DataGridTextBoxColumn14, Me.DataGridTextBoxColumn16})
            Me.DataGridTableStyle2.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn10
            '
            Me.DataGridTextBoxColumn10.Format = ""
            Me.DataGridTextBoxColumn10.FormatInfo = Nothing
            Me.DataGridTextBoxColumn10.HeaderText = "ID"
            Me.DataGridTextBoxColumn10.Width = 0
            '
            'DataGridTextBoxColumn11
            '
            Me.DataGridTextBoxColumn11.Format = ""
            Me.DataGridTextBoxColumn11.FormatInfo = Nothing
            Me.DataGridTextBoxColumn11.HeaderText = "Numero"
            Me.DataGridTextBoxColumn11.Width = 150
            '
            'DataGridTextBoxColumn12
            '
            Me.DataGridTextBoxColumn12.Format = ""
            Me.DataGridTextBoxColumn12.FormatInfo = Nothing
            Me.DataGridTextBoxColumn12.HeaderText = "Tipo de Documento"
            Me.DataGridTextBoxColumn12.Width = 150
            '
            'DataGridTextBoxColumn13
            '
            Me.DataGridTextBoxColumn13.Format = ""
            Me.DataGridTextBoxColumn13.FormatInfo = Nothing
            Me.DataGridTextBoxColumn13.HeaderText = "Operador"
            Me.DataGridTextBoxColumn13.Width = 75
            '
            'DataGridTextBoxColumn15
            '
            Me.DataGridTextBoxColumn15.Format = ""
            Me.DataGridTextBoxColumn15.FormatInfo = Nothing
            Me.DataGridTextBoxColumn15.HeaderText = "Moneda"
            Me.DataGridTextBoxColumn15.Width = 75
            '
            'DataGridTextBoxColumn14
            '
            Me.DataGridTextBoxColumn14.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn14.Format = "###,###,###.00"
            Me.DataGridTextBoxColumn14.FormatInfo = Nothing
            Me.DataGridTextBoxColumn14.HeaderText = "Valor"
            Me.DataGridTextBoxColumn14.Width = 75
            '
            'DataGridTextBoxColumn16
            '
            Me.DataGridTextBoxColumn16.Format = ""
            Me.DataGridTextBoxColumn16.FormatInfo = Nothing
            Me.DataGridTextBoxColumn16.HeaderText = "Fecha"
            Me.DataGridTextBoxColumn16.Width = 75
            '
            'DataGridTableStyle4
            '
            Me.DataGridTableStyle4.DataGrid = Me.grdInvoiceBalance
            Me.DataGridTableStyle4.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn23, Me.DataGridTextBoxColumn24, Me.DataGridTextBoxColumn25, Me.DataGridTextBoxColumn26, Me.DataGridTextBoxColumn27, Me.DataGridTextBoxColumn28, Me.DataGridTextBoxColumn29, Me.DataGridTextBoxColumn30, Me.DataGridTextBoxColumn31})
            Me.DataGridTableStyle4.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn23
            '
            Me.DataGridTextBoxColumn23.Format = ""
            Me.DataGridTextBoxColumn23.FormatInfo = Nothing
            Me.DataGridTextBoxColumn23.HeaderText = "ID"
            Me.DataGridTextBoxColumn23.Width = 0
            '
            'DataGridTextBoxColumn24
            '
            Me.DataGridTextBoxColumn24.Format = ""
            Me.DataGridTextBoxColumn24.FormatInfo = Nothing
            Me.DataGridTextBoxColumn24.HeaderText = "FActura"
            Me.DataGridTextBoxColumn24.Width = 75
            '
            'DataGridTextBoxColumn25
            '
            Me.DataGridTextBoxColumn25.Format = ""
            Me.DataGridTextBoxColumn25.FormatInfo = Nothing
            Me.DataGridTextBoxColumn25.HeaderText = "Cliente"
            Me.DataGridTextBoxColumn25.Width = 75
            '
            'DataGridTextBoxColumn26
            '
            Me.DataGridTextBoxColumn26.Format = ""
            Me.DataGridTextBoxColumn26.FormatInfo = Nothing
            Me.DataGridTextBoxColumn26.HeaderText = "Fecha Factura"
            Me.DataGridTextBoxColumn26.Width = 75
            '
            'DataGridTextBoxColumn27
            '
            Me.DataGridTextBoxColumn27.Format = ""
            Me.DataGridTextBoxColumn27.FormatInfo = Nothing
            Me.DataGridTextBoxColumn27.HeaderText = "Fecha Vencimniento"
            Me.DataGridTextBoxColumn27.Width = 75
            '
            'DataGridTextBoxColumn28
            '
            Me.DataGridTextBoxColumn28.Format = ""
            Me.DataGridTextBoxColumn28.FormatInfo = Nothing
            Me.DataGridTextBoxColumn28.HeaderText = "Moneda"
            Me.DataGridTextBoxColumn28.Width = 75
            '
            'DataGridTextBoxColumn29
            '
            Me.DataGridTextBoxColumn29.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn29.Format = "###,###,###,###.00"
            Me.DataGridTextBoxColumn29.FormatInfo = Nothing
            Me.DataGridTextBoxColumn29.HeaderText = "Valor"
            Me.DataGridTextBoxColumn29.Width = 75
            '
            'DataGridTextBoxColumn30
            '
            Me.DataGridTextBoxColumn30.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn30.Format = "###,###,###,###.00"
            Me.DataGridTextBoxColumn30.FormatInfo = Nothing
            Me.DataGridTextBoxColumn30.HeaderText = "Abonos"
            Me.DataGridTextBoxColumn30.Width = 75
            '
            'DataGridTextBoxColumn31
            '
            Me.DataGridTextBoxColumn31.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn31.Format = "###,###,###,###.00"
            Me.DataGridTextBoxColumn31.FormatInfo = Nothing
            Me.DataGridTextBoxColumn31.HeaderText = "Saldo"
            Me.DataGridTextBoxColumn31.Width = 75
            '
            'grdSaldos
            '
            Me.grdSaldos.CaptionText = "Saldos de Cartera"
            Me.grdSaldos.DataMember = ""
            Me.grdSaldos.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdSaldos.Location = New System.Drawing.Point(16, 241)
            Me.grdSaldos.Name = "grdSaldos"
            Me.grdSaldos.Size = New System.Drawing.Size(829, 262)
            Me.grdSaldos.TabIndex = 1
            Me.grdSaldos.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle3, Me.DataGridTableStyle5})
            '
            'DataGridTableStyle3
            '
            Me.DataGridTableStyle3.DataGrid = Me.grdSaldos
            Me.DataGridTableStyle3.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn17, Me.DataGridTextBoxColumn18, Me.DataGridTextBoxColumn19, Me.DataGridTextBoxColumn22, Me.DataGridTextBoxColumn20})
            Me.DataGridTableStyle3.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn17
            '
            Me.DataGridTextBoxColumn17.Format = ""
            Me.DataGridTextBoxColumn17.FormatInfo = Nothing
            Me.DataGridTextBoxColumn17.HeaderText = "Moneda"
            Me.DataGridTextBoxColumn17.Width = 75
            '
            'DataGridTextBoxColumn18
            '
            Me.DataGridTextBoxColumn18.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn18.Format = "###,###,###.00"
            Me.DataGridTextBoxColumn18.FormatInfo = Nothing
            Me.DataGridTextBoxColumn18.HeaderText = "Inicial"
            Me.DataGridTextBoxColumn18.Width = 150
            '
            'DataGridTextBoxColumn19
            '
            Me.DataGridTextBoxColumn19.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn19.Format = "###,###,###.00"
            Me.DataGridTextBoxColumn19.FormatInfo = Nothing
            Me.DataGridTextBoxColumn19.HeaderText = "Abonos"
            Me.DataGridTextBoxColumn19.Width = 150
            '
            'DataGridTextBoxColumn22
            '
            Me.DataGridTextBoxColumn22.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn22.Format = "###,###,###.00"
            Me.DataGridTextBoxColumn22.FormatInfo = Nothing
            Me.DataGridTextBoxColumn22.HeaderText = "Cargos"
            Me.DataGridTextBoxColumn22.Width = 150
            '
            'DataGridTextBoxColumn20
            '
            Me.DataGridTextBoxColumn20.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn20.Format = "###,###,###.00"
            Me.DataGridTextBoxColumn20.FormatInfo = Nothing
            Me.DataGridTextBoxColumn20.HeaderText = "Saldo"
            Me.DataGridTextBoxColumn20.Width = 150
            '
            'DataGridTableStyle5
            '
            Me.DataGridTableStyle5.DataGrid = Me.grdSaldos
            Me.DataGridTableStyle5.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn32, Me.DataGridTextBoxColumn33, Me.DataGridTextBoxColumn34, Me.DataGridTextBoxColumn35})
            Me.DataGridTableStyle5.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn32
            '
            Me.DataGridTextBoxColumn32.Format = ""
            Me.DataGridTextBoxColumn32.FormatInfo = Nothing
            Me.DataGridTextBoxColumn32.HeaderText = "Moneda"
            Me.DataGridTextBoxColumn32.Width = 75
            '
            'DataGridTextBoxColumn33
            '
            Me.DataGridTextBoxColumn33.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn33.Format = "###,###,###.00"
            Me.DataGridTextBoxColumn33.FormatInfo = Nothing
            Me.DataGridTextBoxColumn33.HeaderText = "Inicial"
            Me.DataGridTextBoxColumn33.Width = 150
            '
            'DataGridTextBoxColumn34
            '
            Me.DataGridTextBoxColumn34.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn34.Format = "###,###,###.00"
            Me.DataGridTextBoxColumn34.FormatInfo = Nothing
            Me.DataGridTextBoxColumn34.HeaderText = "Abonos"
            Me.DataGridTextBoxColumn34.Width = 150
            '
            'DataGridTextBoxColumn35
            '
            Me.DataGridTextBoxColumn35.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn35.Format = "###,###,###.00"
            Me.DataGridTextBoxColumn35.FormatInfo = Nothing
            Me.DataGridTextBoxColumn35.HeaderText = "Saldo"
            Me.DataGridTextBoxColumn35.Width = 150
            '
            'btnImprimir2
            '
            Me.btnImprimir2.Location = New System.Drawing.Point(707, 207)
            Me.btnImprimir2.Name = "btnImprimir2"
            Me.btnImprimir2.Size = New System.Drawing.Size(138, 23)
            Me.btnImprimir2.TabIndex = 4
            Me.btnImprimir2.Text = "Imprimir Movimiento"
            Me.ToolTip1.SetToolTip(Me.btnImprimir2, "Imprimir Movimiento de Cartera")
            '
            'Panel3
            '
            Me.Panel3.Location = New System.Drawing.Point(3, 287)
            Me.Panel3.Name = "Panel3"
            Me.Panel3.Size = New System.Drawing.Size(845, 697)
            Me.Panel3.TabIndex = 7
            '
            'Panel2
            '
            Me.Panel2.Location = New System.Drawing.Point(3, 264)
            Me.Panel2.Name = "Panel2"
            Me.Panel2.Size = New System.Drawing.Size(845, 23)
            Me.Panel2.TabIndex = 6
            '
            'Panel1
            '
            Me.Panel1.Location = New System.Drawing.Point(3, 18)
            Me.Panel1.Name = "Panel1"
            Me.Panel1.Size = New System.Drawing.Size(845, 246)
            Me.Panel1.TabIndex = 5
            '
            'frmPortfolio
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.GroupBox2)
            Me.Controls.Add(Me.GroupBox1)
            Me.Name = "frmPortfolio"
            Me.Size = New System.Drawing.Size(857, 665)
            Me.Controls.SetChildIndex(Me.GroupBox1, 0)
            Me.Controls.SetChildIndex(Me.GroupBox2, 0)
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            Me.GroupBox2.ResumeLayout(False)
            CType(Me.grdInvoiceBalance, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.grdSaldos, System.ComponentModel.ISupportInitialize).EndInit()
            Me.ResumeLayout(False)

        End Sub

#End Region
        Private mintRowCount As Integer
        Public Report As String
        Dim InvoiceId As Integer
        Dim InvoiceNumber As String
        Dim dsInvoice As DataSet

#Region "Variables"
        Private mintThirdPartyTypeID
#End Region

#Region "Properties"
        Public Property ThirdPartyTypeID() As Integer
            Get
                Return mintThirdPartyTypeID
            End Get
            Set(ByVal Value As Integer)
                mintThirdPartyTypeID = Value
            End Set
        End Property
#End Region

        Private Sub frmPortfolio_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Call mLoadTravelAgencyBranches()

            'Adición 28022006
            Call mLoadComboBoxCustomerType("CustomerType", cboTipo)

            cboTipo.SelectedIndex = 0

            If Me.ThirdPartyTypeID = 1 Then
                Me.Text = "Cartera Clientes"
                Me.optLastName.Visible = True
                Me.grdInvoiceBalance.TableStyles(0).GridColumnStyles(2).HeaderText = "Cliente"
                Me.Label1.Visible = True
                Me.cboTipo.Visible = True
            Else
                Me.Text = "Cartera Proveedores"
                Me.optLastName.Visible = False
                Me.Label1.Visible = False
                Me.cboTipo.Visible = False
                Me.grdInvoiceBalance.TableStyles(0).GridColumnStyles(2).HeaderText = "Proveedor"
            End If

            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
            gTlbActivatedEdition()
            gTlbActivateNavigation()

            Call gTlbSaveToolBarState(Me.Name)
        End Sub

        Private Sub cmdSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSearch.Click
            Dim objInvoice As Billing.clsInvoice

            If Me.optInvoiceNumber.Checked = False And _
               Me.optFirstName.Checked = False And _
               Me.optDocumentNumber.Checked = False And _
               Me.optLastName.Checked = False And _
               Me.optAll.Checked = False Then

                MessageBox.Show("Debe Selecionar un Criterio de Busqueda", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Else
                objInvoice = New Billing.clsInvoice

                Try
                    With objInvoice
                        .UdlFileName = gstrBackOfficeUDLName
                        .TravelAgencyBranchId = Me.cboListTravelAgencyBranchs.SelectedValue


                        If mintThirdPartyTypeID = 2 Then
                            If Me.optFirstName.Checked = True Then
                                dsInvoice = .ListInvoiceBalance(Me.ThirdPartyTypeID, _
                                                                Me.txtValue.Text, _
                                                                "", _
                                                                "", _
                                                                "", _
                                                                0)
                            End If

                            If Me.optLastName.Checked = True Then
                                dsInvoice = .ListInvoiceBalance(Me.ThirdPartyTypeID, _
                                                                "", _
                                                                Me.txtValue.Text, _
                                                                "", _
                                                                "", _
                                                                0)
                            End If

                            If Me.optDocumentNumber.Checked = True Then
                                dsInvoice = .ListInvoiceBalance(Me.ThirdPartyTypeID, _
                                                                "", _
                                                                "", _
                                                                Me.txtValue.Text, _
                                                                "", _
                                                                0)
                            End If

                            If Me.optInvoiceNumber.Checked = True Then
                                dsInvoice = .ListInvoiceBalance(Me.ThirdPartyTypeID, _
                                                                "", _
                                                                "", _
                                                                "", _
                                                                Me.txtValue.Text, _
                                                                 0)
                            End If

                            If Me.optAll.Checked = True Then
                                dsInvoice = .ListInvoiceBalance(Me.ThirdPartyTypeID, _
                                                                "", _
                                                                "", _
                                                                "", _
                                                                "", _
                                                                0)
                            End If
                        Else
                            If Me.optFirstName.Checked = True Then
                                dsInvoice = .ListInvoiceBalance(Me.ThirdPartyTypeID, _
                                                                Me.txtValue.Text, _
                                                                "", _
                                                                "", _
                                                                "", _
                                                                Me.cboTipo.SelectedValue)
                            End If

                            If Me.optLastName.Checked = True Then
                                dsInvoice = .ListInvoiceBalance(Me.ThirdPartyTypeID, _
                                                                "", _
                                                                Me.txtValue.Text, _
                                                                "", _
                                                                "", _
                                                                Me.cboTipo.SelectedValue)
                            End If

                            If Me.optDocumentNumber.Checked = True Then
                                dsInvoice = .ListInvoiceBalance(Me.ThirdPartyTypeID, _
                                                                "", _
                                                                "", _
                                                                Me.txtValue.Text, _
                                                                "", _
                                                                Me.cboTipo.SelectedValue)
                            End If

                            If Me.optInvoiceNumber.Checked = True Then
                                dsInvoice = .ListInvoiceBalance(Me.ThirdPartyTypeID, _
                                                                "", _
                                                                "", _
                                                                "", _
                                                                Me.txtValue.Text, _
                                                                Me.cboTipo.SelectedValue)
                            End If

                            If Me.optAll.Checked = True Then
                                dsInvoice = .ListInvoiceBalance(Me.ThirdPartyTypeID, _
                                                                "", _
                                                                "", _
                                                                "", _
                                                                "", _
                                                                Me.cboTipo.SelectedValue)
                            End If
                        End If

                    End With

                    Me.grdInvoiceBalance.DataSource = Nothing
                    Me.grdSaldos.DataSource = Nothing

                    Dim RelPortofolio As New DataRelation("Movimiento Cartera", dsInvoice.Tables(0).Columns("InvoiceId"), _
                    dsInvoice.Tables(1).Columns("InvoiceId"))

                    dsInvoice.Relations.Add(RelPortofolio)

                    mintRowCount = dsInvoice.Tables(0).Rows.Count - 1

                    If Me.ThirdPartyTypeID = 1 Then
                        Me.grdInvoiceBalance.DataSource = dsInvoice.Tables(0)
                        Me.grdInvoiceBalance.TableStyles(0).MappingName = dsInvoice.Tables(0).TableName
                        Me.grdInvoiceBalance.TableStyles(0).GridColumnStyles(0).MappingName = "Id"
                        Me.grdInvoiceBalance.TableStyles(0).GridColumnStyles(1).MappingName = "InvoiceNumber"
                        Me.grdInvoiceBalance.TableStyles(0).GridColumnStyles(2).MappingName = "SupplierName"
                        Me.grdInvoiceBalance.TableStyles(0).GridColumnStyles(3).MappingName = "InvoiceDate"
                        Me.grdInvoiceBalance.TableStyles(0).GridColumnStyles(4).MappingName = "ExpirationDate"
                        Me.grdInvoiceBalance.TableStyles(0).GridColumnStyles(5).MappingName = "CoinIATACode"
                        Me.grdInvoiceBalance.TableStyles(0).GridColumnStyles(6).MappingName = "InvoiceValue"
                        Me.grdInvoiceBalance.TableStyles(0).GridColumnStyles(7).MappingName = "Abonos"
                        Me.grdInvoiceBalance.TableStyles(0).GridColumnStyles(8).MappingName = "Cargos"
                        Me.grdInvoiceBalance.TableStyles(0).GridColumnStyles(9).MappingName = "BalanceValue"

                        Me.grdInvoiceBalance.TableStyles(1).MappingName = dsInvoice.Tables(1).TableName
                        Me.grdInvoiceBalance.TableStyles(1).GridColumnStyles(0).MappingName = "Id"
                        Me.grdInvoiceBalance.TableStyles(1).GridColumnStyles(1).MappingName = "DocumentNumber"
                        Me.grdInvoiceBalance.TableStyles(1).GridColumnStyles(2).MappingName = "AccountingDocumentName"
                        Me.grdInvoiceBalance.TableStyles(1).GridColumnStyles(3).MappingName = "Operator"
                        Me.grdInvoiceBalance.TableStyles(1).GridColumnStyles(4).MappingName = "CoinIATACode"
                        Me.grdInvoiceBalance.TableStyles(1).GridColumnStyles(5).MappingName = "Value"
                        Me.grdInvoiceBalance.TableStyles(1).GridColumnStyles(6).MappingName = "DateMovement"

                        Me.grdSaldos.DataSource = dsInvoice.Tables(2)
                        Me.grdSaldos.TableStyles(0).MappingName = dsInvoice.Tables(2).TableName
                        Me.grdSaldos.TableStyles(0).GridColumnStyles(0).MappingName = "CoinIATACode"
                        Me.grdSaldos.TableStyles(0).GridColumnStyles(1).MappingName = "Inicial"
                        Me.grdSaldos.TableStyles(0).GridColumnStyles(2).MappingName = "Abonos"
                        Me.grdSaldos.TableStyles(0).GridColumnStyles(3).MappingName = "Cargos"
                        Me.grdSaldos.TableStyles(0).GridColumnStyles(4).MappingName = "Saldo"
                        Me.grdSaldos.Refresh()
                    Else
                        Me.grdInvoiceBalance.DataSource = dsInvoice.Tables(0)
                        Me.grdInvoiceBalance.TableStyles(2).MappingName = dsInvoice.Tables(0).TableName
                        Me.grdInvoiceBalance.TableStyles(2).GridColumnStyles(0).MappingName = "Id"
                        Me.grdInvoiceBalance.TableStyles(2).GridColumnStyles(1).MappingName = "InvoiceNumber"
                        Me.grdInvoiceBalance.TableStyles(2).GridColumnStyles(2).MappingName = "SupplierName"
                        Me.grdInvoiceBalance.TableStyles(2).GridColumnStyles(3).MappingName = "InvoiceDate"
                        Me.grdInvoiceBalance.TableStyles(2).GridColumnStyles(4).MappingName = "ExpirationDate"
                        Me.grdInvoiceBalance.TableStyles(2).GridColumnStyles(5).MappingName = "CoinIATACode"
                        Me.grdInvoiceBalance.TableStyles(2).GridColumnStyles(6).MappingName = "InvoiceValue"
                        Me.grdInvoiceBalance.TableStyles(2).GridColumnStyles(7).MappingName = "Abonos"
                        Me.grdInvoiceBalance.TableStyles(2).GridColumnStyles(8).MappingName = "BalanceValue"

                        Me.grdInvoiceBalance.TableStyles(1).MappingName = dsInvoice.Tables(1).TableName
                        Me.grdInvoiceBalance.TableStyles(1).GridColumnStyles(0).MappingName = "Id"
                        Me.grdInvoiceBalance.TableStyles(1).GridColumnStyles(1).MappingName = "DocumentNumber"
                        Me.grdInvoiceBalance.TableStyles(1).GridColumnStyles(2).MappingName = "AccountingDocumentName"
                        Me.grdInvoiceBalance.TableStyles(1).GridColumnStyles(3).MappingName = "Operator"
                        Me.grdInvoiceBalance.TableStyles(1).GridColumnStyles(4).MappingName = "CoinIATACode"
                        Me.grdInvoiceBalance.TableStyles(1).GridColumnStyles(5).MappingName = "Value"
                        Me.grdInvoiceBalance.TableStyles(1).GridColumnStyles(6).MappingName = "DateMovement"

                        Me.grdSaldos.DataSource = dsInvoice.Tables(2)
                        Me.grdSaldos.TableStyles(1).MappingName = dsInvoice.Tables(2).TableName
                        Me.grdSaldos.TableStyles(1).GridColumnStyles(0).MappingName = "CoinIATACode"
                        Me.grdSaldos.TableStyles(1).GridColumnStyles(1).MappingName = "Inicial"
                        Me.grdSaldos.TableStyles(1).GridColumnStyles(2).MappingName = "Abonos"
                        Me.grdSaldos.TableStyles(1).GridColumnStyles(3).MappingName = "Saldo"
                        Me.grdSaldos.Refresh()
                    End If
                Catch ex As Exception
                    MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Finally
                    objInvoice = Nothing
                End Try
            End If
        End Sub

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                    Call gFirstitem(Me.grdInvoiceBalance)
                Case 1 'Anterior
                    Call gPrevItem(Me.grdInvoiceBalance)
                Case 2 'Siguiente
                    Call gNextItem(Me.grdInvoiceBalance, mintRowCount)
                Case 3 'Ultimo
                    Call gLastItem(Me.grdInvoiceBalance, mintRowCount)
                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub

        'Private Sub frmPortfolio_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        '    Call gTlbRestoreToolBarState(Me.Name)
        'End Sub

        'Private Sub frmPortfolio_Deactivate(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Deactivate
        '    Call gTlbActivateNavigation()
        '    Call gTlbActivatedEdition()
        'End Sub

        Private Sub optInvoiceNumber_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles optInvoiceNumber.CheckedChanged
            Me.txtValue.Enabled = True
            Me.txtValue.Text = ""
        End Sub

        Private Sub optDocumentNumber_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles optDocumentNumber.CheckedChanged
            Me.txtValue.Enabled = True
            Me.txtValue.Text = ""
        End Sub

        Private Sub optFirstName_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles optFirstName.CheckedChanged
            Me.txtValue.Enabled = True
            Me.txtValue.Text = ""
        End Sub

        Private Sub optLastName_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles optLastName.CheckedChanged
            Me.txtValue.Enabled = True
            Me.txtValue.Text = ""
        End Sub

        Private Sub optAll_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles optAll.CheckedChanged
            Me.txtValue.Enabled = False
            Me.txtValue.Text = ""
        End Sub

        Private Sub mLoadTravelAgencyBranches()
            Dim dtDataTable As DataTable
            Dim dcDataColumn As DataColumn
            Dim drRow As DataRow
            Dim intIndex As Integer

            dtDataTable = New DataTable("TravelAgencyBranches")
            dcDataColumn = New DataColumn("ID", System.Type.GetType("System.Int32"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("Name", System.Type.GetType("System.String"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = Nothing

            If gcolTravelAgencyBranches.Count > 1 Then
                drRow = dtDataTable.NewRow
                drRow("ID") = 0
                drRow("Name") = "Todas"
                dtDataTable.Rows.Add(drRow)

                Me.cboListTravelAgencyBranchs.Enabled = True
            End If

            For intIndex = 1 To gcolTravelAgencyBranches.Count
                drRow = dtDataTable.NewRow
                drRow("ID") = gcolTravelAgencyBranches.Item(intIndex).ID
                drRow("Name") = gcolTravelAgencyBranches.Item(intIndex).Name
                dtDataTable.Rows.Add(drRow)
            Next

            Me.cboListTravelAgencyBranchs.DataSource = dtDataTable
            Me.cboListTravelAgencyBranchs.DisplayMember = "Name"
            Me.cboListTravelAgencyBranchs.ValueMember = "ID"
        End Sub

        Public Sub mLoadComboBoxCustomerType(ByVal strTableName As String, ByRef objComboBox As ComboBox)
            objComboBox.DataSource = Nothing
            objComboBox.Items.Clear()
            objComboBox.DataSource = gListCustomerType(strTableName).Tables(0)
            objComboBox.DisplayMember = "Name"
            objComboBox.ValueMember = "ID"
        End Sub

        Private Function gListCustomerType(ByVal strTableName As String) As DataSet
            Dim objBasicTables As New BasicTables.clsBasicTable
            Dim dsThirdParty As New DataSet
            Dim dtRow As DataRow

            objBasicTables.UdlFileName = gstrBackOfficeUDLName
            objBasicTables.TableName = strTableName
            objBasicTables.Name = ""

            dsThirdParty = objBasicTables.List

            objBasicTables = Nothing

            dtRow = dsThirdParty.Tables(0).NewRow
            dtRow.Item("ID") = 0
            dtRow.Item("Name") = "Todos"
            dsThirdParty.Tables(0).Rows.Add(dtRow)

            Return dsThirdParty
        End Function

        Private Sub btnImprimir2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnImprimir2.Click
            'If Me.grdInvoiceBalance.VisibleRowCount > 0 Then
            '  Dim Movimiento As String
            '  Movimiento = dsInvoice.Tables(1).Rows(Me.grdInvoiceBalance.CurrentCell.RowNumber).Item("DocumentNumber")
            '  Try
            '    If grdInvoiceBalance.VisibleRowCount > 0 Then

            '      InvoiceId = dsInvoice.Tables(0).Rows(Me.grdInvoiceBalance.CurrentCell.RowNumber).Item("Id")
            '      'InvoiceId = dsInvoice.Tables(1).Rows(Me.grdInvoiceBalance.CurrentCell.RowNumber).Item("Id")
            '      InvoiceNumber = dsInvoice.Tables(0).Rows(Me.grdInvoiceBalance.CurrentCell.RowNumber).Item("InvoiceNumber")
            '      PrintReport(InvoiceId, InvoiceNumber)
            '    Else
            '      MessageBox.Show("No hay ningun elemento en la lista para imprimir", "Reporte movimiento por Cartera", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)

            '    End If
            '  Catch ex As Exception
            '    MessageBox.Show("No hay ningun elemento en la lista para imprimir", "Finance", MessageBoxButtons.OK, MessageBoxIcon.Information)
            '  Finally
            '  End Try
            'End If
            If Me.grdInvoiceBalance.VisibleRowCount > 0 Then
                Dim Movimiento As String
                'Movimiento = dsInvoice.Tables(1).Rows(Me.grdInvoiceBalance.CurrentCell.RowNumber).Item("DocumentNumber")
                Try
                    If grdInvoiceBalance.VisibleRowCount > 0 Then
                        InvoiceId = Me.grdInvoiceBalance.Item(Me.grdInvoiceBalance.CurrentCell.RowNumber, 0)
                        'InvoiceId = dsInvoice.Tables(0).Rows(Me.grdInvoiceBalance.CurrentCell.RowNumber).Item("Id")
                        ''InvoiceId = dsInvoice.Tables(1).Rows(Me.grdInvoiceBalance.CurrentCell.RowNumber).Item("Id")
                        'InvoiceNumber = dsInvoice.Tables(0).Rows(Me.grdInvoiceBalance.CurrentCell.RowNumber).Item("InvoiceNumber")
                        InvoiceNumber = Me.grdInvoiceBalance.Item(Me.grdInvoiceBalance.CurrentCell.RowNumber, 1)
                        PrintReport(InvoiceId, InvoiceNumber)
                    Else
                        MessageBox.Show("No hay ningún elemento en la lista para imprimir", "Reporte movimiento por Cartera", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    End If
                Catch ex As Exception
                    MsgBox("No hay ningún elemento en la lista para imprimir", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Finally
                End Try
            End If
        End Sub

        Private Function PrintReport(ByVal InvoiceId As Integer, ByVal InvoiceNumber As String)
            Dim MyTable As CrystalDecisions.CrystalReports.Engine.Table
            Dim myLogin As CrystalDecisions.Shared.TableLogOnInfo

            If grdInvoiceBalance.VisibleColumnCount > 0 Then
                Dim rptReport As New Integra_Report.Integra_report.ReportDocument
                Dim oCrParam As New CrystalDecisions.Shared.ParameterField

                Try
                    rptReport.Load((Directory.GetCurrentDirectory().ToString() & "\Reports") & "\Cartera\rptMovementInovice.rpt")
                    rptReport.SetDatabaseLogon(gstrDBUser, gstrDBPassword, gstrDBServerName, gstrDBName)
                    rptReport.Refresh()
                    rptReport.SetParameterValue("@InvoiceId", InvoiceId)
                    rptReport.SetParameterValue("@InvoiceNumber", InvoiceNumber)
                Catch ex As Exception
                    MessageBox.Show("Imposible Generar Reporte Movimiento de Cartera", "Cartera", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End Try


                For Each MyTable In rptReport.Database.Tables
                    myLogin = MyTable.LogOnInfo
                    myLogin.ConnectionInfo.Password = gstrDBPassword
                    myLogin.ConnectionInfo.UserID = gstrDBUser
                    MyTable.ApplyLogOnInfo(myLogin)
                Next

                Dim objfrmReportView As frmReportView
                objfrmReportView = New frmReportView
                'objfrmReportView.MdiParent = Me.MdiParent
                objfrmReportView.Source = rptReport
                objfrmReportView.Show()

                'Dim objfrmReportView As frmReportView
                'objfrmReportView = New frmReportView
                'objfrmReportView.MdiParent = Me.MdiParent
                'objfrmReportView.Source = rptReport
                ''objfrmReportView.crvReportView.RefreshReport()
                'objfrmReportView.Show()
                ''objfrmReportView.crvReportView.RefreshReport()
            Else
                MessageBox.Show("No se ha seleccionado ninguna Factura", "Impresión Movimiento de Cartera ", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)

            End If
        End Function

        Private Sub frmPortfolio_Resize(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Resize
            btnImprimir2.Top = grdInvoiceBalance.Top + grdInvoiceBalance.Height

        End Sub

        Private Sub grdInvoiceBalance_Navigate(ByVal sender As System.Object, ByVal ne As System.Windows.Forms.NavigateEventArgs) Handles grdInvoiceBalance.Navigate

        End Sub

        Private Sub GroupBox1_Enter(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GroupBox1.Enter

        End Sub

        Private Sub frmPortfolio_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Leave
            gTlbSaveToolBarState(Me.Name)
        End Sub

        Private Sub grdInvoiceBalance_ParentChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles grdInvoiceBalance.ParentChanged

        End Sub

        Private Sub grdInvoiceBalance_ShowParentDetailsButtonClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles grdInvoiceBalance.ShowParentDetailsButtonClick

        End Sub

        Private Sub grdInvoiceBalance_BindingContextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles grdInvoiceBalance.BindingContextChanged

        End Sub

        Private Sub grdInvoiceBalance_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles grdInvoiceBalance.Click

        End Sub

        Private Sub grdInvoiceBalance_ParentRowsVisibleChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles grdInvoiceBalance.ParentRowsVisibleChanged

        End Sub

        Private Sub grdInvoiceBalance_BackButtonClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles grdInvoiceBalance.BackButtonClick
        End Sub

        Private Sub grdInvoiceBalance_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles grdInvoiceBalance.LostFocus
            'If Me.grdInvoiceBalance.VisibleColumnCount = 6 Then
            '    Me.btnImprimir2.Visible = True
            'Else
            '    Me.btnImprimir2.Visible = False
            'End If
        End Sub

        Private Sub grdInvoiceBalance_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles grdInvoiceBalance.GotFocus
            'If Me.grdInvoiceBalance.VisibleColumnCount = 6 Then
            '    Me.btnImprimir2.Visible = True
            'Else
            '    Me.btnImprimir2.Visible = False
            'End If
        End Sub
    End Class
End Namespace

