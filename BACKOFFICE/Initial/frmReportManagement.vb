Imports CrystalDecisions.CrystalReports.Engine
Imports DB_Component_V2
Namespace Backoffice
    Public Class frmReportManagement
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
        Friend WithEvents lblProducts As System.Windows.Forms.Label
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents Label3 As System.Windows.Forms.Label
        Friend WithEvents txtTiquetesVendidos As System.Windows.Forms.TextBox
        Friend WithEvents txtValorPromedioTiquetes As System.Windows.Forms.TextBox
        Friend WithEvents txtRotacionCartera As System.Windows.Forms.TextBox
        Friend WithEvents grdList As System.Windows.Forms.DataGrid
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn4 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents tabInforme As System.Windows.Forms.TabControl
        Friend WithEvents tabTreasuryBalances As System.Windows.Forms.TabPage
        Friend WithEvents tabMonthBudget As System.Windows.Forms.TabPage
        Friend WithEvents dtgTreasuryBalances As System.Windows.Forms.DataGrid
        Friend WithEvents DataGridTableStyle2 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn5 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn6 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn7 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn8 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn9 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn10 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents btnRefresh As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents tabVentas As System.Windows.Forms.TabPage
        Friend WithEvents grdVentas As System.Windows.Forms.DataGrid
        Friend WithEvents Label4 As System.Windows.Forms.Label
        Friend WithEvents Label5 As System.Windows.Forms.Label
        Friend WithEvents DataGridTextBoxColumn12 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn13 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn14 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn15 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTableStyle3 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn11 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn16 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn17 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn18 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn19 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents grdReembolso As System.Windows.Forms.DataGrid
        Friend WithEvents DataGridTableStyle4 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn20 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn21 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn22 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn23 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn24 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents TabPago As System.Windows.Forms.TabPage
        Friend WithEvents TabComision As System.Windows.Forms.TabPage
        Friend WithEvents TabDocumento As System.Windows.Forms.TabPage
        Friend WithEvents grdForPago As System.Windows.Forms.DataGrid
        Friend WithEvents DataGridTableStyle5 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn25 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn26 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn27 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn28 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn29 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents grdComision As System.Windows.Forms.DataGrid
        Friend WithEvents DataGridTableStyle6 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn30 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn31 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn32 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn33 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn34 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents grdDocumento As System.Windows.Forms.DataGrid
        Friend WithEvents DataGridTableStyle7 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn35 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn36 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn37 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn38 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn39 As System.Windows.Forms.DataGridTextBoxColumn
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmReportManagement))
            Me.lblProducts = New IntegraMenuUserC.uscLabel()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.Label3 = New IntegraMenuUserC.uscLabel()
            Me.txtTiquetesVendidos = New System.Windows.Forms.TextBox()
            Me.txtValorPromedioTiquetes = New System.Windows.Forms.TextBox()
            Me.txtRotacionCartera = New System.Windows.Forms.TextBox()
            Me.grdList = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.tabInforme = New System.Windows.Forms.TabControl()
            Me.tabTreasuryBalances = New System.Windows.Forms.TabPage()
            Me.btnRefresh = New IntegraMenuUserC.uscIntegraBoton(true)
            Me.dtgTreasuryBalances = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle2 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn5 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn6 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn7 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn8 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn9 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn10 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.tabVentas = New System.Windows.Forms.TabPage()
            Me.grdReembolso = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle4 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn20 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn21 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn22 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn23 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn24 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.Label5 = New IntegraMenuUserC.uscLabel()
            Me.Label4 = New IntegraMenuUserC.uscLabel()
            Me.grdVentas = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle3 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn11 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn16 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn17 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn18 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn19 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.tabMonthBudget = New System.Windows.Forms.TabPage()
            Me.TabPago = New System.Windows.Forms.TabPage()
            Me.grdForPago = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle5 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn25 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn26 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn27 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn28 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn29 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.TabComision = New System.Windows.Forms.TabPage()
            Me.grdComision = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle6 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn30 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn31 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn32 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn33 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn34 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.TabDocumento = New System.Windows.Forms.TabPage()
            Me.grdDocumento = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle7 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn35 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn36 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn37 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn38 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn39 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn12 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn13 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn14 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn15 = New System.Windows.Forms.DataGridTextBoxColumn()
            CType(Me.grdList, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.tabInforme.SuspendLayout()
            Me.tabTreasuryBalances.SuspendLayout()
            CType(Me.dtgTreasuryBalances, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.tabVentas.SuspendLayout()
            CType(Me.grdReembolso, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.grdVentas, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.tabMonthBudget.SuspendLayout()
            Me.TabPago.SuspendLayout()
            CType(Me.grdForPago, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.TabComision.SuspendLayout()
            CType(Me.grdComision, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.TabDocumento.SuspendLayout()
            CType(Me.grdDocumento, System.ComponentModel.ISupportInitialize).BeginInit()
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
            'lblProducts
            '
            Me.lblProducts.Location = New System.Drawing.Point(8, 8)
            Me.lblProducts.Name = "lblProducts"
            Me.lblProducts.Size = New System.Drawing.Size(224, 18)
            Me.lblProducts.TabIndex = 9
            Me.lblProducts.Text = "Presupuesto de gastos del Mes en Curso"
            '
            'Label1
            '
            Me.Label1.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
            Me.Label1.Location = New System.Drawing.Point(16, 264)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(200, 17)
            Me.Label1.TabIndex = 10
            Me.Label1.Text = "Tiquetes vendidos del mes en Curso"
            '
            'Label2
            '
            Me.Label2.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
            Me.Label2.Location = New System.Drawing.Point(16, 298)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(272, 17)
            Me.Label2.TabIndex = 11
            Me.Label2.Text = "Promedio Valor tiquetes vendidos del mes en curso"
            '
            'Label3
            '
            Me.Label3.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
            Me.Label3.Location = New System.Drawing.Point(16, 331)
            Me.Label3.Name = "Label3"
            Me.Label3.Size = New System.Drawing.Size(272, 18)
            Me.Label3.TabIndex = 12
            Me.Label3.Text = "Rotación Cartera"
            '
            'txtTiquetesVendidos
            '
            Me.txtTiquetesVendidos.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
            Me.txtTiquetesVendidos.Location = New System.Drawing.Point(368, 264)
            Me.txtTiquetesVendidos.Name = "txtTiquetesVendidos"
            Me.txtTiquetesVendidos.Size = New System.Drawing.Size(144, 20)
            Me.txtTiquetesVendidos.TabIndex = 13
            '
            'txtValorPromedioTiquetes
            '
            Me.txtValorPromedioTiquetes.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
            Me.txtValorPromedioTiquetes.Location = New System.Drawing.Point(368, 298)
            Me.txtValorPromedioTiquetes.Name = "txtValorPromedioTiquetes"
            Me.txtValorPromedioTiquetes.Size = New System.Drawing.Size(144, 20)
            Me.txtValorPromedioTiquetes.TabIndex = 14
            '
            'txtRotacionCartera
            '
            Me.txtRotacionCartera.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
            Me.txtRotacionCartera.Location = New System.Drawing.Point(368, 331)
            Me.txtRotacionCartera.Name = "txtRotacionCartera"
            Me.txtRotacionCartera.Size = New System.Drawing.Size(144, 20)
            Me.txtRotacionCartera.TabIndex = 15
            '
            'grdList
            '
            Me.grdList.AlternatingBackColor = System.Drawing.Color.GhostWhite
            Me.grdList.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.grdList.BackColor = System.Drawing.Color.GhostWhite
            Me.grdList.BackgroundColor = System.Drawing.Color.Lavender
            Me.grdList.BorderStyle = System.Windows.Forms.BorderStyle.None
            Me.grdList.CaptionBackColor = System.Drawing.Color.RoyalBlue
            Me.grdList.CaptionForeColor = System.Drawing.Color.White
            Me.grdList.DataMember = ""
            Me.grdList.FlatMode = True
            Me.grdList.Font = New System.Drawing.Font("Tahoma", 8.0!)
            Me.grdList.ForeColor = System.Drawing.Color.MidnightBlue
            Me.grdList.GridLineColor = System.Drawing.Color.RoyalBlue
            Me.grdList.HeaderBackColor = System.Drawing.Color.MidnightBlue
            Me.grdList.HeaderFont = New System.Drawing.Font("Tahoma", 8.0!, System.Drawing.FontStyle.Bold)
            Me.grdList.HeaderForeColor = System.Drawing.Color.Lavender
            Me.grdList.LinkColor = System.Drawing.Color.Teal
            Me.grdList.Location = New System.Drawing.Point(8, 26)
            Me.grdList.Name = "grdList"
            Me.grdList.ParentRowsBackColor = System.Drawing.Color.Lavender
            Me.grdList.ParentRowsForeColor = System.Drawing.Color.MidnightBlue
            Me.grdList.SelectionBackColor = System.Drawing.Color.Teal
            Me.grdList.SelectionForeColor = System.Drawing.Color.PaleGreen
            Me.grdList.Size = New System.Drawing.Size(737, 228)
            Me.grdList.TabIndex = 1
            Me.grdList.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
            '
            'DataGridTableStyle1
            '
            Me.DataGridTableStyle1.DataGrid = Me.grdList
            Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn1
            '
            Me.DataGridTextBoxColumn1.Format = ""
            Me.DataGridTextBoxColumn1.FormatInfo = Nothing
            Me.DataGridTextBoxColumn1.HeaderText = "Código"
            Me.DataGridTextBoxColumn1.ReadOnly = True
            Me.DataGridTextBoxColumn1.Width = 120
            '
            'DataGridTextBoxColumn2
            '
            Me.DataGridTextBoxColumn2.Format = ""
            Me.DataGridTextBoxColumn2.FormatInfo = Nothing
            Me.DataGridTextBoxColumn2.HeaderText = "Cuenta"
            Me.DataGridTextBoxColumn2.ReadOnly = True
            Me.DataGridTextBoxColumn2.Width = 150
            '
            'DataGridTextBoxColumn3
            '
            Me.DataGridTextBoxColumn3.Format = ""
            Me.DataGridTextBoxColumn3.FormatInfo = Nothing
            Me.DataGridTextBoxColumn3.HeaderText = "Presupuestado"
            Me.DataGridTextBoxColumn3.ReadOnly = True
            Me.DataGridTextBoxColumn3.Width = 120
            '
            'DataGridTextBoxColumn4
            '
            Me.DataGridTextBoxColumn4.Format = ""
            Me.DataGridTextBoxColumn4.FormatInfo = Nothing
            Me.DataGridTextBoxColumn4.HeaderText = "Ejecutado"
            Me.DataGridTextBoxColumn4.ReadOnly = True
            Me.DataGridTextBoxColumn4.Width = 120
            '
            'tabInforme
            '
            Me.tabInforme.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.tabInforme.Controls.Add(Me.tabTreasuryBalances)
            Me.tabInforme.Controls.Add(Me.tabVentas)
            Me.tabInforme.Controls.Add(Me.tabMonthBudget)
            Me.tabInforme.Controls.Add(Me.TabPago)
            Me.tabInforme.Controls.Add(Me.TabComision)
            Me.tabInforme.Controls.Add(Me.TabDocumento)
            Me.tabInforme.Location = New System.Drawing.Point(4, 63)
            Me.tabInforme.Name = "tabInforme"
            Me.tabInforme.SelectedIndex = 0
            Me.tabInforme.Size = New System.Drawing.Size(891, 410)
            Me.tabInforme.TabIndex = 16
            '
            'tabTreasuryBalances
            '
            Me.tabTreasuryBalances.Controls.Add(Me.btnRefresh)
            Me.tabTreasuryBalances.Controls.Add(Me.dtgTreasuryBalances)
            Me.tabTreasuryBalances.Location = New System.Drawing.Point(4, 22)
            Me.tabTreasuryBalances.Name = "tabTreasuryBalances"
            Me.tabTreasuryBalances.Size = New System.Drawing.Size(883, 384)
            Me.tabTreasuryBalances.TabIndex = 0
            Me.tabTreasuryBalances.Text = "Saldos de Tesorería"
            '
            'btnRefresh
            '
            Me.btnRefresh.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.btnRefresh.Location = New System.Drawing.Point(766, 349)
            Me.btnRefresh.Name = "btnRefresh"
            Me.btnRefresh.Size = New System.Drawing.Size(109, 30)
            Me.btnRefresh.TabIndex = 1
            Me.btnRefresh.Text = "Refrescar Lista"
            '
            'dtgTreasuryBalances
            '
            Me.dtgTreasuryBalances.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.dtgTreasuryBalances.CaptionText = "Saldos de Tesorería"
            Me.dtgTreasuryBalances.DataMember = ""
            Me.dtgTreasuryBalances.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.dtgTreasuryBalances.Location = New System.Drawing.Point(8, 8)
            Me.dtgTreasuryBalances.Name = "dtgTreasuryBalances"
            Me.dtgTreasuryBalances.Size = New System.Drawing.Size(867, 332)
            Me.dtgTreasuryBalances.TabIndex = 0
            Me.dtgTreasuryBalances.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle2})
            '
            'DataGridTableStyle2
            '
            Me.DataGridTableStyle2.DataGrid = Me.dtgTreasuryBalances
            Me.DataGridTableStyle2.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn5, Me.DataGridTextBoxColumn6, Me.DataGridTextBoxColumn7, Me.DataGridTextBoxColumn8, Me.DataGridTextBoxColumn9, Me.DataGridTextBoxColumn10})
            Me.DataGridTableStyle2.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn5
            '
            Me.DataGridTextBoxColumn5.Format = ""
            Me.DataGridTextBoxColumn5.FormatInfo = Nothing
            Me.DataGridTextBoxColumn5.HeaderText = "Banco"
            Me.DataGridTextBoxColumn5.Width = 75
            '
            'DataGridTextBoxColumn6
            '
            Me.DataGridTextBoxColumn6.Format = ""
            Me.DataGridTextBoxColumn6.FormatInfo = Nothing
            Me.DataGridTextBoxColumn6.HeaderText = "Cuenta"
            Me.DataGridTextBoxColumn6.Width = 120
            '
            'DataGridTextBoxColumn7
            '
            Me.DataGridTextBoxColumn7.Format = ""
            Me.DataGridTextBoxColumn7.FormatInfo = Nothing
            Me.DataGridTextBoxColumn7.HeaderText = "Moneda"
            Me.DataGridTextBoxColumn7.Width = 50
            '
            'DataGridTextBoxColumn8
            '
            Me.DataGridTextBoxColumn8.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn8.Format = "###,###,###,###.00"
            Me.DataGridTextBoxColumn8.FormatInfo = Nothing
            Me.DataGridTextBoxColumn8.HeaderText = "Apertura"
            Me.DataGridTextBoxColumn8.Width = 70
            '
            'DataGridTextBoxColumn9
            '
            Me.DataGridTextBoxColumn9.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn9.Format = "###,###,###,###.00"
            Me.DataGridTextBoxColumn9.FormatInfo = Nothing
            Me.DataGridTextBoxColumn9.HeaderText = "Saldo"
            Me.DataGridTextBoxColumn9.Width = 70
            '
            'DataGridTextBoxColumn10
            '
            Me.DataGridTextBoxColumn10.Format = ""
            Me.DataGridTextBoxColumn10.FormatInfo = Nothing
            Me.DataGridTextBoxColumn10.HeaderText = "Tipo "
            Me.DataGridTextBoxColumn10.Width = 70
            '
            'tabVentas
            '
            Me.tabVentas.Controls.Add(Me.grdReembolso)
            Me.tabVentas.Controls.Add(Me.Label5)
            Me.tabVentas.Controls.Add(Me.Label4)
            Me.tabVentas.Controls.Add(Me.grdVentas)
            Me.tabVentas.Location = New System.Drawing.Point(4, 22)
            Me.tabVentas.Name = "tabVentas"
            Me.tabVentas.Size = New System.Drawing.Size(883, 384)
            Me.tabVentas.TabIndex = 2
            Me.tabVentas.Text = "Ventas"
            '
            'grdReembolso
            '
            Me.grdReembolso.DataMember = ""
            Me.grdReembolso.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdReembolso.Location = New System.Drawing.Point(24, 172)
            Me.grdReembolso.Name = "grdReembolso"
            Me.grdReembolso.Size = New System.Drawing.Size(643, 128)
            Me.grdReembolso.TabIndex = 4
            Me.grdReembolso.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle4})
            '
            'DataGridTableStyle4
            '
            Me.DataGridTableStyle4.DataGrid = Me.grdReembolso
            Me.DataGridTableStyle4.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn20, Me.DataGridTextBoxColumn21, Me.DataGridTextBoxColumn22, Me.DataGridTextBoxColumn23, Me.DataGridTextBoxColumn24})
            Me.DataGridTableStyle4.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn20
            '
            Me.DataGridTextBoxColumn20.Format = ""
            Me.DataGridTextBoxColumn20.FormatInfo = Nothing
            Me.DataGridTextBoxColumn20.HeaderText = "Reembolso por Tipo"
            Me.DataGridTextBoxColumn20.Width = 110
            '
            'DataGridTextBoxColumn21
            '
            Me.DataGridTextBoxColumn21.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn21.Format = "###,###,###.##"
            Me.DataGridTextBoxColumn21.FormatInfo = Nothing
            Me.DataGridTextBoxColumn21.HeaderText = "Dia"
            Me.DataGridTextBoxColumn21.NullText = "0"
            Me.DataGridTextBoxColumn21.Width = 75
            '
            'DataGridTextBoxColumn22
            '
            Me.DataGridTextBoxColumn22.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn22.Format = "###,###,###.##"
            Me.DataGridTextBoxColumn22.FormatInfo = Nothing
            Me.DataGridTextBoxColumn22.HeaderText = "Quincena"
            Me.DataGridTextBoxColumn22.NullText = "0"
            Me.DataGridTextBoxColumn22.Width = 75
            '
            'DataGridTextBoxColumn23
            '
            Me.DataGridTextBoxColumn23.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn23.Format = "###,###,###.##"
            Me.DataGridTextBoxColumn23.FormatInfo = Nothing
            Me.DataGridTextBoxColumn23.HeaderText = "Mes"
            Me.DataGridTextBoxColumn23.NullText = "0"
            Me.DataGridTextBoxColumn23.Width = 75
            '
            'DataGridTextBoxColumn24
            '
            Me.DataGridTextBoxColumn24.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn24.Format = "###,###,###.##"
            Me.DataGridTextBoxColumn24.FormatInfo = Nothing
            Me.DataGridTextBoxColumn24.HeaderText = "Año"
            Me.DataGridTextBoxColumn24.NullText = "0"
            Me.DataGridTextBoxColumn24.Width = 75
            '
            'Label5
            '
            Me.Label5.Location = New System.Drawing.Point(36, 154)
            Me.Label5.Name = "Label5"
            Me.Label5.Size = New System.Drawing.Size(236, 18)
            Me.Label5.TabIndex = 3
            Me.Label5.Text = "Reembolsos por tipos (sin impuestos)"
            '
            'Label4
            '
            Me.Label4.Location = New System.Drawing.Point(32, 8)
            Me.Label4.Name = "Label4"
            Me.Label4.Size = New System.Drawing.Size(168, 18)
            Me.Label4.TabIndex = 1
            Me.Label4.Text = "Ventas por tipos (sin impuestos)"
            '
            'grdVentas
            '
            Me.grdVentas.DataMember = ""
            Me.grdVentas.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdVentas.Location = New System.Drawing.Point(24, 26)
            Me.grdVentas.Name = "grdVentas"
            Me.grdVentas.Size = New System.Drawing.Size(643, 120)
            Me.grdVentas.TabIndex = 0
            Me.grdVentas.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle3})
            '
            'DataGridTableStyle3
            '
            Me.DataGridTableStyle3.DataGrid = Me.grdVentas
            Me.DataGridTableStyle3.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn11, Me.DataGridTextBoxColumn16, Me.DataGridTextBoxColumn17, Me.DataGridTextBoxColumn18, Me.DataGridTextBoxColumn19})
            Me.DataGridTableStyle3.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn11
            '
            Me.DataGridTextBoxColumn11.Format = ""
            Me.DataGridTextBoxColumn11.FormatInfo = Nothing
            Me.DataGridTextBoxColumn11.HeaderText = "Tipo de Venta"
            Me.DataGridTextBoxColumn11.Width = 110
            '
            'DataGridTextBoxColumn16
            '
            Me.DataGridTextBoxColumn16.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn16.Format = "###,###,###.##"
            Me.DataGridTextBoxColumn16.FormatInfo = Nothing
            Me.DataGridTextBoxColumn16.HeaderText = "Dia"
            Me.DataGridTextBoxColumn16.NullText = "0"
            Me.DataGridTextBoxColumn16.Width = 80
            '
            'DataGridTextBoxColumn17
            '
            Me.DataGridTextBoxColumn17.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn17.Format = "###,###,###.##"
            Me.DataGridTextBoxColumn17.FormatInfo = Nothing
            Me.DataGridTextBoxColumn17.HeaderText = "Quincena"
            Me.DataGridTextBoxColumn17.NullText = "0"
            Me.DataGridTextBoxColumn17.Width = 80
            '
            'DataGridTextBoxColumn18
            '
            Me.DataGridTextBoxColumn18.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn18.Format = "###,###,###.##"
            Me.DataGridTextBoxColumn18.FormatInfo = Nothing
            Me.DataGridTextBoxColumn18.HeaderText = "Mes"
            Me.DataGridTextBoxColumn18.NullText = "0"
            Me.DataGridTextBoxColumn18.Width = 80
            '
            'DataGridTextBoxColumn19
            '
            Me.DataGridTextBoxColumn19.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn19.Format = "###,###,###.##"
            Me.DataGridTextBoxColumn19.FormatInfo = Nothing
            Me.DataGridTextBoxColumn19.HeaderText = "Año"
            Me.DataGridTextBoxColumn19.NullText = "0"
            Me.DataGridTextBoxColumn19.Width = 80
            '
            'tabMonthBudget
            '
            Me.tabMonthBudget.Controls.Add(Me.lblProducts)
            Me.tabMonthBudget.Controls.Add(Me.grdList)
            Me.tabMonthBudget.Controls.Add(Me.txtTiquetesVendidos)
            Me.tabMonthBudget.Controls.Add(Me.txtValorPromedioTiquetes)
            Me.tabMonthBudget.Controls.Add(Me.txtRotacionCartera)
            Me.tabMonthBudget.Controls.Add(Me.Label1)
            Me.tabMonthBudget.Controls.Add(Me.Label2)
            Me.tabMonthBudget.Controls.Add(Me.Label3)
            Me.tabMonthBudget.Location = New System.Drawing.Point(4, 22)
            Me.tabMonthBudget.Name = "tabMonthBudget"
            Me.tabMonthBudget.Size = New System.Drawing.Size(883, 384)
            Me.tabMonthBudget.TabIndex = 1
            Me.tabMonthBudget.Text = "Presupuesto de gastos del Mes en Curso"
            '
            'TabPago
            '
            Me.TabPago.Controls.Add(Me.grdForPago)
            Me.TabPago.Location = New System.Drawing.Point(4, 22)
            Me.TabPago.Name = "TabPago"
            Me.TabPago.Size = New System.Drawing.Size(883, 384)
            Me.TabPago.TabIndex = 3
            Me.TabPago.Text = "Formas de Pago"
            '
            'grdForPago
            '
            Me.grdForPago.DataMember = ""
            Me.grdForPago.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdForPago.Location = New System.Drawing.Point(16, 51)
            Me.grdForPago.Name = "grdForPago"
            Me.grdForPago.Size = New System.Drawing.Size(520, 146)
            Me.grdForPago.TabIndex = 0
            Me.grdForPago.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle5})
            '
            'DataGridTableStyle5
            '
            Me.DataGridTableStyle5.DataGrid = Me.grdForPago
            Me.DataGridTableStyle5.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn25, Me.DataGridTextBoxColumn26, Me.DataGridTextBoxColumn27, Me.DataGridTextBoxColumn28, Me.DataGridTextBoxColumn29})
            Me.DataGridTableStyle5.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn25
            '
            Me.DataGridTextBoxColumn25.Format = ""
            Me.DataGridTextBoxColumn25.FormatInfo = Nothing
            Me.DataGridTextBoxColumn25.HeaderText = "Forma de Pago"
            Me.DataGridTextBoxColumn25.Width = 110
            '
            'DataGridTextBoxColumn26
            '
            Me.DataGridTextBoxColumn26.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn26.Format = "###,###,###.##"
            Me.DataGridTextBoxColumn26.FormatInfo = Nothing
            Me.DataGridTextBoxColumn26.HeaderText = "Dia"
            Me.DataGridTextBoxColumn26.NullText = "0"
            Me.DataGridTextBoxColumn26.Width = 80
            '
            'DataGridTextBoxColumn27
            '
            Me.DataGridTextBoxColumn27.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn27.Format = "###,###,###.##"
            Me.DataGridTextBoxColumn27.FormatInfo = Nothing
            Me.DataGridTextBoxColumn27.HeaderText = "Quincena"
            Me.DataGridTextBoxColumn27.NullText = "0"
            Me.DataGridTextBoxColumn27.Width = 80
            '
            'DataGridTextBoxColumn28
            '
            Me.DataGridTextBoxColumn28.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn28.Format = "###,###,###.##"
            Me.DataGridTextBoxColumn28.FormatInfo = Nothing
            Me.DataGridTextBoxColumn28.HeaderText = "Mes"
            Me.DataGridTextBoxColumn28.NullText = "0"
            Me.DataGridTextBoxColumn28.Width = 80
            '
            'DataGridTextBoxColumn29
            '
            Me.DataGridTextBoxColumn29.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn29.Format = "###,###,###.##"
            Me.DataGridTextBoxColumn29.FormatInfo = Nothing
            Me.DataGridTextBoxColumn29.HeaderText = "Año"
            Me.DataGridTextBoxColumn29.NullText = "0"
            Me.DataGridTextBoxColumn29.Width = 80
            '
            'TabComision
            '
            Me.TabComision.Controls.Add(Me.grdComision)
            Me.TabComision.Location = New System.Drawing.Point(4, 22)
            Me.TabComision.Name = "TabComision"
            Me.TabComision.Size = New System.Drawing.Size(883, 384)
            Me.TabComision.TabIndex = 4
            Me.TabComision.Text = "Comisiones"
            '
            'grdComision
            '
            Me.grdComision.DataMember = ""
            Me.grdComision.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdComision.Location = New System.Drawing.Point(16, 51)
            Me.grdComision.Name = "grdComision"
            Me.grdComision.Size = New System.Drawing.Size(520, 146)
            Me.grdComision.TabIndex = 0
            Me.grdComision.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle6})
            '
            'DataGridTableStyle6
            '
            Me.DataGridTableStyle6.DataGrid = Me.grdComision
            Me.DataGridTableStyle6.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn30, Me.DataGridTextBoxColumn31, Me.DataGridTextBoxColumn32, Me.DataGridTextBoxColumn33, Me.DataGridTextBoxColumn34})
            Me.DataGridTableStyle6.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn30
            '
            Me.DataGridTextBoxColumn30.Format = ""
            Me.DataGridTextBoxColumn30.FormatInfo = Nothing
            Me.DataGridTextBoxColumn30.HeaderText = "Comisiones"
            Me.DataGridTextBoxColumn30.Width = 110
            '
            'DataGridTextBoxColumn31
            '
            Me.DataGridTextBoxColumn31.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn31.Format = "###,###,###.##"
            Me.DataGridTextBoxColumn31.FormatInfo = Nothing
            Me.DataGridTextBoxColumn31.HeaderText = "Dia"
            Me.DataGridTextBoxColumn31.NullText = "0"
            Me.DataGridTextBoxColumn31.Width = 80
            '
            'DataGridTextBoxColumn32
            '
            Me.DataGridTextBoxColumn32.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn32.Format = "###,###,###.##"
            Me.DataGridTextBoxColumn32.FormatInfo = Nothing
            Me.DataGridTextBoxColumn32.HeaderText = "Quincena"
            Me.DataGridTextBoxColumn32.NullText = "0"
            Me.DataGridTextBoxColumn32.Width = 80
            '
            'DataGridTextBoxColumn33
            '
            Me.DataGridTextBoxColumn33.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn33.Format = "###,###,###.##"
            Me.DataGridTextBoxColumn33.FormatInfo = Nothing
            Me.DataGridTextBoxColumn33.HeaderText = "Mes"
            Me.DataGridTextBoxColumn33.NullText = "0"
            Me.DataGridTextBoxColumn33.Width = 80
            '
            'DataGridTextBoxColumn34
            '
            Me.DataGridTextBoxColumn34.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn34.Format = "###,###,###.##"
            Me.DataGridTextBoxColumn34.FormatInfo = Nothing
            Me.DataGridTextBoxColumn34.HeaderText = "Año"
            Me.DataGridTextBoxColumn34.NullText = "0"
            Me.DataGridTextBoxColumn34.Width = 80
            '
            'TabDocumento
            '
            Me.TabDocumento.Controls.Add(Me.grdDocumento)
            Me.TabDocumento.Location = New System.Drawing.Point(4, 22)
            Me.TabDocumento.Name = "TabDocumento"
            Me.TabDocumento.Size = New System.Drawing.Size(883, 384)
            Me.TabDocumento.TabIndex = 5
            Me.TabDocumento.Text = "Documentos Emitidos"
            '
            'grdDocumento
            '
            Me.grdDocumento.DataMember = ""
            Me.grdDocumento.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdDocumento.Location = New System.Drawing.Point(16, 47)
            Me.grdDocumento.Name = "grdDocumento"
            Me.grdDocumento.Size = New System.Drawing.Size(520, 154)
            Me.grdDocumento.TabIndex = 0
            Me.grdDocumento.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle7})
            '
            'DataGridTableStyle7
            '
            Me.DataGridTableStyle7.DataGrid = Me.grdDocumento
            Me.DataGridTableStyle7.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn35, Me.DataGridTextBoxColumn36, Me.DataGridTextBoxColumn37, Me.DataGridTextBoxColumn38, Me.DataGridTextBoxColumn39})
            Me.DataGridTableStyle7.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn35
            '
            Me.DataGridTextBoxColumn35.Format = ""
            Me.DataGridTextBoxColumn35.FormatInfo = Nothing
            Me.DataGridTextBoxColumn35.HeaderText = "Documentos"
            Me.DataGridTextBoxColumn35.Width = 75
            '
            'DataGridTextBoxColumn36
            '
            Me.DataGridTextBoxColumn36.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn36.Format = "###,###,###.##"
            Me.DataGridTextBoxColumn36.FormatInfo = Nothing
            Me.DataGridTextBoxColumn36.HeaderText = "Dia"
            Me.DataGridTextBoxColumn36.NullText = "0"
            Me.DataGridTextBoxColumn36.Width = 80
            '
            'DataGridTextBoxColumn37
            '
            Me.DataGridTextBoxColumn37.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn37.Format = "###,###,###.##"
            Me.DataGridTextBoxColumn37.FormatInfo = Nothing
            Me.DataGridTextBoxColumn37.HeaderText = "Quincena"
            Me.DataGridTextBoxColumn37.NullText = "0"
            Me.DataGridTextBoxColumn37.Width = 80
            '
            'DataGridTextBoxColumn38
            '
            Me.DataGridTextBoxColumn38.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn38.Format = "###,###,###.##"
            Me.DataGridTextBoxColumn38.FormatInfo = Nothing
            Me.DataGridTextBoxColumn38.HeaderText = "Mes"
            Me.DataGridTextBoxColumn38.NullText = "0"
            Me.DataGridTextBoxColumn38.Width = 80
            '
            'DataGridTextBoxColumn39
            '
            Me.DataGridTextBoxColumn39.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn39.Format = "###,###,###.##"
            Me.DataGridTextBoxColumn39.FormatInfo = Nothing
            Me.DataGridTextBoxColumn39.HeaderText = "Año"
            Me.DataGridTextBoxColumn39.NullText = "0"
            Me.DataGridTextBoxColumn39.Width = 80
            '
            'DataGridTextBoxColumn12
            '
            Me.DataGridTextBoxColumn12.Format = ""
            Me.DataGridTextBoxColumn12.FormatInfo = Nothing
            Me.DataGridTextBoxColumn12.Width = 75
            '
            'DataGridTextBoxColumn13
            '
            Me.DataGridTextBoxColumn13.Format = ""
            Me.DataGridTextBoxColumn13.FormatInfo = Nothing
            Me.DataGridTextBoxColumn13.Width = 75
            '
            'DataGridTextBoxColumn14
            '
            Me.DataGridTextBoxColumn14.Format = ""
            Me.DataGridTextBoxColumn14.FormatInfo = Nothing
            Me.DataGridTextBoxColumn14.Width = 75
            '
            'DataGridTextBoxColumn15
            '
            Me.DataGridTextBoxColumn15.Format = ""
            Me.DataGridTextBoxColumn15.FormatInfo = Nothing
            Me.DataGridTextBoxColumn15.Width = 75
            '
            'frmReportManagement
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.tabInforme)
            Me.Name = "frmReportManagement"
            Me.Size = New System.Drawing.Size(895, 474)
            Me.Controls.SetChildIndex(Me.tabInforme, 0)
            CType(Me.grdList, System.ComponentModel.ISupportInitialize).EndInit()
            Me.tabInforme.ResumeLayout(False)
            Me.tabTreasuryBalances.ResumeLayout(False)
            CType(Me.dtgTreasuryBalances, System.ComponentModel.ISupportInitialize).EndInit()
            Me.tabVentas.ResumeLayout(False)
            CType(Me.grdReembolso, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.grdVentas, System.ComponentModel.ISupportInitialize).EndInit()
            Me.tabMonthBudget.ResumeLayout(False)
            Me.tabMonthBudget.PerformLayout()
            Me.TabPago.ResumeLayout(False)
            CType(Me.grdForPago, System.ComponentModel.ISupportInitialize).EndInit()
            Me.TabComision.ResumeLayout(False)
            CType(Me.grdComision, System.ComponentModel.ISupportInitialize).EndInit()
            Me.TabDocumento.ResumeLayout(False)
            CType(Me.grdDocumento, System.ComponentModel.ISupportInitialize).EndInit()
            Me.ResumeLayout(False)

        End Sub

#End Region
        Private mblnOK As Boolean
        Private mintRowCount As Integer
        Private blnPresupuesto As Boolean
        Private objParameters As Collection


        Public Property OK() As Boolean
            Get
                Return mblnOK
            End Get
            Set(ByVal Value As Boolean)
                mblnOK = Value
            End Set
        End Property


        Private Sub frmReportManagement_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)

            gTlbSaveToolBarState(Me.Name)

            ' esta es de presupuesto, poner en el tab
            'Call ListGrilla()

            'pone los tres campos de la pestaña presupuesto
            'Call OtherStatistics()

            'este es el de tesoreria
            If Me.tabInforme.SelectedTab Is Me.tabTreasuryBalances Then
                AccountBalance()
            End If

            Me.OK = False
        End Sub

        Private Sub AccountBalance()
            Dim objListBalance As TreasuryAccounts.clsTreasuryAccounts
            Dim dsDataset As New DataSet

            Try
                objListBalance = New TreasuryAccounts.clsTreasuryAccounts
                objListBalance.UdlFileName = gstrBackOfficeUDLName
                objListBalance.AgencyBranchID = gintTravelAgencyID
                dsDataset = objListBalance.ListAccountsBalance

                mintRowCount = dsDataset.Tables(0).Rows.Count - 1
                Me.dtgTreasuryBalances.Refresh()
                Me.dtgTreasuryBalances.DataSource = dsDataset.Tables(0)
                Me.dtgTreasuryBalances.Refresh()
                Me.dtgTreasuryBalances.TableStyles(0).MappingName = dsDataset.Tables(0).TableName
                Me.dtgTreasuryBalances.TableStyles(0).GridColumnStyles(0).MappingName = "BankName"
                Me.dtgTreasuryBalances.TableStyles(0).GridColumnStyles(1).MappingName = "Number"
                Me.dtgTreasuryBalances.TableStyles(0).GridColumnStyles(2).MappingName = "CoinIATACode"
                Me.dtgTreasuryBalances.TableStyles(0).GridColumnStyles(3).MappingName = "InitialAmount"
                Me.dtgTreasuryBalances.TableStyles(0).GridColumnStyles(4).MappingName = "Balance"
                Me.dtgTreasuryBalances.TableStyles(0).GridColumnStyles(5).MappingName = "BankAccountType"

            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                objListBalance = Nothing
            End Try
        End Sub

        Private Function ListGrilla()

            Dim objStatistics As New clsStatistics.clsStatistics
            Dim dsStatistics As New DataSet
            Dim dtDataTable As New DataTable

            Try
                objStatistics.UdlFileName = gstrBackOfficeUDLName
                objStatistics.TravelAgencyID = gintTravelAgencyID
                objStatistics.Month = Month(Now)
                objStatistics.Year = Year(Now)

                dsStatistics = objStatistics.ExpensesBudget

                If dsStatistics.Tables(0).Rows.Count > 0 Then
                    Me.grdList.DataSource = dsStatistics.Tables(0)

                    Me.grdList.TableStyles(0).MappingName = dsStatistics.Tables(0).TableName
                    Me.grdList.TableStyles(0).GridColumnStyles(0).MappingName = "AccountCode"
                    Me.grdList.TableStyles(0).GridColumnStyles(1).MappingName = "AccountName"
                    Me.grdList.TableStyles(0).GridColumnStyles(2).MappingName = "TotalBudget"
                    Me.grdList.TableStyles(0).GridColumnStyles(3).MappingName = "TotalEjecutado"
                End If

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objStatistics = Nothing
            End Try
        End Function

        Private Function OtherStatistics()
            Dim objStatistics As New clsStatistics.clsStatistics

            Try
                objStatistics.UdlFileName = gstrBackOfficeUDLName
                objStatistics.TravelAgencyID = gintTravelAgencyID
                objStatistics.Month = Month(Now)
                objStatistics.Year = Year(Now)

                With objStatistics
                    Me.txtTiquetesVendidos.Text = .SoldTickets()
                    Me.txtValorPromedioTiquetes.Text = Format(.AverageTicketValue(), "$#,##0")
                    Me.txtRotacionCartera.Text = Format(.PortfolioRotationValue, "#,##0")
                End With

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objStatistics = Nothing
            End Try
        End Function

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                Case 1 'Anterior
                Case 2 'Siguiente
                Case 3 'Ultimo
                Case 4 'Buscar
                Case 5 'Nuevo
                Case 6 'Editar
                Case 7 'Grabar
                Case 8 'Deshacer
                Case 9 'Borrar
                Case 10 'Salir
                    Me.OK = True
                    'RaiseEvent Desechar(Me.tagID)
                    'Me.Dispose()
            End Select
        End Sub

        'Private Sub frmReportManagement_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        '    gTlbRestoreToolBarState(Me.Name)
        'End Sub

        Private Sub frmReportManagement_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Leave
            gTlbSaveToolBarState(Me.Name)
        End Sub

        'Private Sub frmReportManagement_Deactivate(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Deactivate
        '    gTlbActivateNavigation()
        '    gTlbActivatedEdition()
        'End Sub

        Private Sub btnRefresh_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnRefresh.Click
            AccountBalance()
        End Sub

        Private Sub tabInforme_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles tabInforme.Click


            If Me.tabInforme.SelectedTab.Name = "tabTreasuryBalances" Then

                ' no hace falta, carga al inicio

            ElseIf Me.tabInforme.SelectedTab.Name = "tabMonthBudget" Then

                If blnPresupuesto = False Then

                    Call ListGrilla()
                    Call OtherStatistics()
                    blnPresupuesto = True

                End If

            Else    'If Me.tabInforme.SelectedTab.Name = "tabVentas" Then

                If Me.grdVentas.VisibleRowCount = 0 Then

                    Call CalcVenta()

                End If


            End If


        End Sub



        Private Sub CalcVenta()


            Dim intPrimero As Integer
            Dim intUltimo As Integer

            Dim dsTravelAgencyBranches As New DataSet
            Dim tblBranches As New DataTable("Branches")
            tblBranches.Columns.Add("ID", System.Type.GetType("System.Int32"))
            dsTravelAgencyBranches.Tables.Add(tblBranches)

            Dim objOficce As Object

            For Each objOficce In gcolTravelAgencyBranches

                Dim drNewRow As DataRow = _
                    dsTravelAgencyBranches.Tables("Branches").NewRow

                drNewRow("ID") = objOficce.ID
                dsTravelAgencyBranches.Tables("Branches").Rows.Add(drNewRow)

            Next
            objOficce = Nothing


            ' el primero
            intPrimero = dsTravelAgencyBranches.Tables(0).Rows(0).Item("id")

            ' el ultimo

            Dim reg As Integer
            reg = dsTravelAgencyBranches.Tables(0).Rows.Count() - 1
            intUltimo = dsTravelAgencyBranches.Tables(0).Rows(reg).Item("id")


            '''''''''''''''''''''''''''''''''''

            Dim objDatabase As New DataBaseCompV2.clsDbOperation

            objDatabase.SPName = "sp_DiaryOperation"

            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            objParameters = New Collection

            AddParameter("@intTravelAgyBranchID1", DbType.Int32, _
                intPrimero, ParameterDirection.Input)
            AddParameter("@intTravelAgyBranchID2", DbType.Int32, _
                intUltimo, ParameterDirection.Input)
            AddParameter("@datInitialDate", DbType.DateTime, Now, _
                ParameterDirection.Input)
            AddParameter("@gintTravelAgencyID", DbType.Int32, gintTravelAgencyID, ParameterDirection.Input)
            AddParameter("@intNumDecimals", DbType.Int32, gintDecimalPrecision, ParameterDirection.Input)
            AddParameter("@strCityIataCode", DbType.String, "", ParameterDirection.Input)

            If objDatabase.ExecuteSP(objParameters) Then

                Dim dsOperation As DataSet
                dsOperation = objDatabase.Dataset

                Dim dvTipo As New DataView(dsOperation.Tables(0), _
                    "Grupo='VENTAS POR TIPO (sin impuestos)'", "", _
                    DataViewRowState.CurrentRows)

                Me.grdVentas.DataSource = dvTipo
                Me.grdVentas.TableStyles(0).MappingName = dvTipo.Table.TableName
                Me.grdVentas.TableStyles(0).GridColumnStyles(0).MappingName = "item"
                Me.grdVentas.TableStyles(0).GridColumnStyles(1).MappingName = "dia"
                Me.grdVentas.TableStyles(0).GridColumnStyles(2).MappingName = "quincena"
                Me.grdVentas.TableStyles(0).GridColumnStyles(3).MappingName = "mes"
                Me.grdVentas.TableStyles(0).GridColumnStyles(4).MappingName = "ano"


                Dim dvReembolso As New DataView(dsOperation.Tables(0), _
                   "Grupo='REEMBOLSOS'", "", _
                   DataViewRowState.CurrentRows)

                Me.grdReembolso.DataSource = dvReembolso
                Me.grdReembolso.TableStyles(0).MappingName = dvReembolso.Table.TableName
                Me.grdReembolso.TableStyles(0).GridColumnStyles(0).MappingName = "item"
                Me.grdReembolso.TableStyles(0).GridColumnStyles(1).MappingName = "dia"
                Me.grdReembolso.TableStyles(0).GridColumnStyles(2).MappingName = "quincena"
                Me.grdReembolso.TableStyles(0).GridColumnStyles(3).MappingName = "mes"
                Me.grdReembolso.TableStyles(0).GridColumnStyles(4).MappingName = "ano"


                Dim dvPago As New DataView(dsOperation.Tables(0), _
                    "Grupo='VENTAS POR FORMA DE PAGO (con impuestos)'", "", _
                    DataViewRowState.CurrentRows)

                Me.grdForPago.DataSource = dvPago
                Me.grdForPago.TableStyles(0).MappingName = dvPago.Table.TableName
                Me.grdForPago.TableStyles(0).GridColumnStyles(0).MappingName = "item"
                Me.grdForPago.TableStyles(0).GridColumnStyles(1).MappingName = "dia"
                Me.grdForPago.TableStyles(0).GridColumnStyles(2).MappingName = "quincena"
                Me.grdForPago.TableStyles(0).GridColumnStyles(3).MappingName = "mes"
                Me.grdForPago.TableStyles(0).GridColumnStyles(4).MappingName = "ano"


                Dim dvComision As New DataView(dsOperation.Tables(0), _
                    "Grupo='COMISIONES'", "", _
                    DataViewRowState.CurrentRows)

                Me.grdComision.DataSource = dvComision
                Me.grdComision.TableStyles(0).MappingName = dvComision.Table.TableName
                Me.grdComision.TableStyles(0).GridColumnStyles(0).MappingName = "item"
                Me.grdComision.TableStyles(0).GridColumnStyles(1).MappingName = "dia"
                Me.grdComision.TableStyles(0).GridColumnStyles(2).MappingName = "quincena"
                Me.grdComision.TableStyles(0).GridColumnStyles(3).MappingName = "mes"
                Me.grdComision.TableStyles(0).GridColumnStyles(4).MappingName = "ano"


                Dim dvDocumento As New DataView(dsOperation.Tables(0), _
                    "Grupo='DOCUMENTOS'", "", _
                    DataViewRowState.CurrentRows)

                Me.grdDocumento.DataSource = dvDocumento
                Me.grdDocumento.TableStyles(0).MappingName = dvDocumento.Table.TableName
                Me.grdDocumento.TableStyles(0).GridColumnStyles(0).MappingName = "item"
                Me.grdDocumento.TableStyles(0).GridColumnStyles(1).MappingName = "dia"
                Me.grdDocumento.TableStyles(0).GridColumnStyles(2).MappingName = "quincena"
                Me.grdDocumento.TableStyles(0).GridColumnStyles(3).MappingName = "mes"
                Me.grdDocumento.TableStyles(0).GridColumnStyles(4).MappingName = "ano"



            Else

                MsgBox("Error " & _
                        objDatabase.ErrorNumber.ToString & _
                        objDatabase.ErrorDescription)

            End If

            objDatabase = Nothing

        End Sub

        Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
            Dim oParam = New SqlClient.SqlParameter

            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)

        End Function



        Private Sub tabInforme_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles tabInforme.SelectedIndexChanged

        End Sub
    End Class

End Namespace
