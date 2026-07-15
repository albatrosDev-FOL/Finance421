Imports DB_Component_V2
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Imports System
Imports System.Drawing.Printing
Imports System.Drawing
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.IO
Imports WebServiceSupplierEB
Imports System.Configuration

Namespace Notes
    Public Class OtherNotesD
        'Inherits IntegraMenuUserC.IntegraForm
        Inherits IntegraMenuUserC.ucIntegraBase

        Public Event Desechar(ByVal TagID As Integer)
        Private mseguir As Boolean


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
        Friend WithEvents cmbTypeConceptNc As System.Windows.Forms.ComboBox
        Friend WithEvents lblConcept As IntegraMenuUserC.uscLabel
        Friend WithEvents lblCoin As IntegraMenuUserC.uscLabel
        Friend WithEvents lblCustomerCode As IntegraMenuUserC.uscLabel
        Friend WithEvents lblDateNoteB As IntegraMenuUserC.uscLabel
        Friend WithEvents txtIdentification As System.Windows.Forms.TextBox
        Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
        Friend WithEvents btnCustomerSearch As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents dtpDateNote As System.Windows.Forms.DateTimePicker
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents cboCoin As System.Windows.Forms.ComboBox
        Friend WithEvents lblNameCustomer As IntegraMenuUserC.uscLabel
        Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents GroupBox5 As System.Windows.Forms.GroupBox
        Friend WithEvents btnCancelNote As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents lblValueNoteTo As IntegraMenuUserC.uscLabel
        Friend WithEvents txtValueNotaTo As System.Windows.Forms.TextBox
        Friend WithEvents dtgrOthernote As System.Windows.Forms.DataGrid
        Friend WithEvents btnSaveOtherNoteC As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents btnCancelO As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents btnAddIemO As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents grpOtherNc As System.Windows.Forms.GroupBox
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTableStyle_1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents grdListNotes As System.Windows.Forms.DataGrid
        Friend WithEvents tabDebitNotes As System.Windows.Forms.TabControl
        Friend WithEvents tabDetailDebit As System.Windows.Forms.TabPage
        Friend WithEvents tabViewDetailDebit As System.Windows.Forms.TabPage
        Friend WithEvents grInvoice As System.Windows.Forms.DataGrid
        Friend WithEvents grItems As System.Windows.Forms.GroupBox
        Friend WithEvents txtNote As System.Windows.Forms.TextBox
        Friend WithEvents lblNote As IntegraMenuUserC.uscLabel
        Friend WithEvents lblIdenti As IntegraMenuUserC.uscLabel
        Friend WithEvents lblCustom As IntegraMenuUserC.uscLabel
        Friend WithEvents txtIdenti As System.Windows.Forms.TextBox
        Friend WithEvents txtName As System.Windows.Forms.TextBox
        Friend WithEvents grdDetailNote As System.Windows.Forms.DataGrid
        Friend WithEvents tabListDetail As System.Windows.Forms.TabPage
        Friend WithEvents DataGridTextBoxColumn6 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn7 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn8 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn9 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn10 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn11 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn14 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTableStyle2 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn4 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn5 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTableStyle3 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn15 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn16 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents Label1 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label2 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtValueRegis As System.Windows.Forms.TextBox
        Friend WithEvents lblTasac As IntegraMenuUserC.uscLabel
        Friend WithEvents txtTasa As System.Windows.Forms.TextBox
        Friend WithEvents btnPrintNoteDb As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents Label15 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtSupplierName As System.Windows.Forms.TextBox
        Friend WithEvents cmdSearchSupplier As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtSupplierDoc As System.Windows.Forms.TextBox
        Friend WithEvents DataGridTextBoxColumn17 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents TabPrint As System.Windows.Forms.TabPage
        Friend WithEvents imgListToolBar As System.Windows.Forms.ImageList
        Friend WithEvents lblBase As IntegraMenuUserC.uscLabel
        Friend WithEvents txtBase As System.Windows.Forms.TextBox
        Private WithEvents PrintViewer As CrystalDecisions.Windows.Forms.CrystalReportViewer
        Friend WithEvents Button1 As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents chkOriginal As System.Windows.Forms.CheckBox
        Friend WithEvents DataGridTextBoxColumn12 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn13 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn18 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn19 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn20 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn21 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents Panel5 As System.Windows.Forms.Panel
        Friend WithEvents Panel4 As System.Windows.Forms.Panel
        Friend WithEvents cboOtherTaxes As ComboBox
        Friend WithEvents Label3 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtValueOtherTaxes As TextBox
        Friend WithEvents Label4 As IntegraMenuUserC.uscLabel
        Friend WithEvents cboIVA As ComboBox
        Friend WithEvents Label19 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtValueIVA As TextBox
        Friend WithEvents Label18 As IntegraMenuUserC.uscLabel
        Friend WithEvents chkIVA As CheckBox
        Friend WithEvents chkOtherTaxes As CheckBox
        Friend WithEvents DataGridTextBoxColumn22 As DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn23 As DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn24 As DataGridTextBoxColumn
        Friend WithEvents chkSinReferencia As CheckBox
        Friend WithEvents btnExportar As IntegraMenuUserC.uscIntegraBoton
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.components = New System.ComponentModel.Container()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(OtherNotesD))
            Me.cmbTypeConceptNc = New System.Windows.Forms.ComboBox()
            Me.lblConcept = New IntegraMenuUserC.uscLabel()
            Me.dtpDateNote = New System.Windows.Forms.DateTimePicker()
            Me.lblCoin = New IntegraMenuUserC.uscLabel()
            Me.txtIdentification = New System.Windows.Forms.TextBox()
            Me.lblCustomerCode = New IntegraMenuUserC.uscLabel()
            Me.lblDateNoteB = New IntegraMenuUserC.uscLabel()
            Me.btnCustomerSearch = New IntegraMenuUserC.uscIntegraBoton()
            Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
            Me.btnCancelNote = New IntegraMenuUserC.uscIntegraBoton()
            Me.btnSaveOtherNoteC = New IntegraMenuUserC.uscIntegraBoton()
            Me.btnCancelO = New IntegraMenuUserC.uscIntegraBoton()
            Me.btnAddIemO = New IntegraMenuUserC.uscIntegraBoton()
            Me.tabDebitNotes = New System.Windows.Forms.TabControl()
            Me.tabListDetail = New System.Windows.Forms.TabPage()
            Me.Panel5 = New System.Windows.Forms.Panel()
            Me.grdListNotes = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn6 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn7 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn8 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn9 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn10 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn11 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn14 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn17 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn12 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn13 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn22 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn23 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn24 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.Panel4 = New System.Windows.Forms.Panel()
            Me.btnPrintNoteDb = New IntegraMenuUserC.uscIntegraBoton()
            Me.chkOriginal = New System.Windows.Forms.CheckBox()
            Me.tabDetailDebit = New System.Windows.Forms.TabPage()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.txtTasa = New System.Windows.Forms.TextBox()
            Me.lblTasac = New IntegraMenuUserC.uscLabel()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.cboCoin = New System.Windows.Forms.ComboBox()
            Me.lblNameCustomer = New IntegraMenuUserC.uscLabel()
            Me.grpOtherNc = New System.Windows.Forms.GroupBox()
            Me.GroupBox2 = New System.Windows.Forms.GroupBox()
            Me.chkOtherTaxes = New System.Windows.Forms.CheckBox()
            Me.chkIVA = New System.Windows.Forms.CheckBox()
            Me.cboOtherTaxes = New System.Windows.Forms.ComboBox()
            Me.Label3 = New IntegraMenuUserC.uscLabel()
            Me.txtValueOtherTaxes = New System.Windows.Forms.TextBox()
            Me.Label4 = New IntegraMenuUserC.uscLabel()
            Me.cboIVA = New System.Windows.Forms.ComboBox()
            Me.Label19 = New IntegraMenuUserC.uscLabel()
            Me.txtValueIVA = New System.Windows.Forms.TextBox()
            Me.Label18 = New IntegraMenuUserC.uscLabel()
            Me.txtBase = New System.Windows.Forms.TextBox()
            Me.lblBase = New IntegraMenuUserC.uscLabel()
            Me.Label15 = New IntegraMenuUserC.uscLabel()
            Me.txtSupplierName = New System.Windows.Forms.TextBox()
            Me.cmdSearchSupplier = New IntegraMenuUserC.uscIntegraBoton()
            Me.txtSupplierDoc = New System.Windows.Forms.TextBox()
            Me.txtValueRegis = New System.Windows.Forms.TextBox()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.GroupBox5 = New System.Windows.Forms.GroupBox()
            Me.lblValueNoteTo = New IntegraMenuUserC.uscLabel()
            Me.txtValueNotaTo = New System.Windows.Forms.TextBox()
            Me.dtgrOthernote = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle_1 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn18 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn19 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn20 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn21 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.tabViewDetailDebit = New System.Windows.Forms.TabPage()
            Me.grInvoice = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle3 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn15 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn16 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.grItems = New System.Windows.Forms.GroupBox()
            Me.txtNote = New System.Windows.Forms.TextBox()
            Me.lblNote = New IntegraMenuUserC.uscLabel()
            Me.lblIdenti = New IntegraMenuUserC.uscLabel()
            Me.lblCustom = New IntegraMenuUserC.uscLabel()
            Me.txtIdenti = New System.Windows.Forms.TextBox()
            Me.txtName = New System.Windows.Forms.TextBox()
            Me.grdDetailNote = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle2 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn5 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.TabPrint = New System.Windows.Forms.TabPage()
            Me.btnExportar = New IntegraMenuUserC.uscIntegraBoton()
            Me.Button1 = New IntegraMenuUserC.uscIntegraBoton()
            Me.imgListToolBar = New System.Windows.Forms.ImageList(Me.components)
            Me.PrintViewer = New CrystalDecisions.Windows.Forms.CrystalReportViewer()
            Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.chkSinReferencia = New System.Windows.Forms.CheckBox()
            Me.tabDebitNotes.SuspendLayout()
            Me.tabListDetail.SuspendLayout()
            Me.Panel5.SuspendLayout()
            CType(Me.grdListNotes, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.Panel4.SuspendLayout()
            Me.tabDetailDebit.SuspendLayout()
            Me.GroupBox1.SuspendLayout()
            Me.grpOtherNc.SuspendLayout()
            Me.GroupBox2.SuspendLayout()
            Me.GroupBox5.SuspendLayout()
            CType(Me.dtgrOthernote, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.tabViewDetailDebit.SuspendLayout()
            CType(Me.grInvoice, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.grdDetailNote, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.TabPrint.SuspendLayout()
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
            'cmbTypeConceptNc
            '
            Me.cmbTypeConceptNc.Location = New System.Drawing.Point(172, 21)
            Me.cmbTypeConceptNc.Name = "cmbTypeConceptNc"
            Me.cmbTypeConceptNc.Size = New System.Drawing.Size(192, 21)
            Me.cmbTypeConceptNc.TabIndex = 6
            '
            'lblConcept
            '
            Me.lblConcept.AutoSize = True
            Me.lblConcept.Location = New System.Drawing.Point(6, 21)
            Me.lblConcept.Name = "lblConcept"
            Me.lblConcept.Size = New System.Drawing.Size(59, 13)
            Me.lblConcept.TabIndex = 87
            Me.lblConcept.Text = "Concepto :"
            '
            'dtpDateNote
            '
            Me.dtpDateNote.CustomFormat = "dd/MM/yyyy"
            Me.dtpDateNote.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpDateNote.Location = New System.Drawing.Point(169, 47)
            Me.dtpDateNote.Name = "dtpDateNote"
            Me.dtpDateNote.Size = New System.Drawing.Size(96, 20)
            Me.dtpDateNote.TabIndex = 3
            '
            'lblCoin
            '
            Me.lblCoin.AutoSize = True
            Me.lblCoin.Location = New System.Drawing.Point(334, 50)
            Me.lblCoin.Name = "lblCoin"
            Me.lblCoin.Size = New System.Drawing.Size(52, 13)
            Me.lblCoin.TabIndex = 84
            Me.lblCoin.Text = "Moneda :"
            '
            'txtIdentification
            '
            Me.txtIdentification.Location = New System.Drawing.Point(169, 15)
            Me.txtIdentification.Name = "txtIdentification"
            Me.txtIdentification.Size = New System.Drawing.Size(120, 20)
            Me.txtIdentification.TabIndex = 1
            '
            'lblCustomerCode
            '
            Me.lblCustomerCode.AutoSize = True
            Me.lblCustomerCode.Location = New System.Drawing.Point(8, 18)
            Me.lblCustomerCode.Name = "lblCustomerCode"
            Me.lblCustomerCode.Size = New System.Drawing.Size(81, 13)
            Me.lblCustomerCode.TabIndex = 82
            Me.lblCustomerCode.Text = "Codigo Cliente :"
            '
            'lblDateNoteB
            '
            Me.lblDateNoteB.AutoSize = True
            Me.lblDateNoteB.Location = New System.Drawing.Point(7, 49)
            Me.lblDateNoteB.Name = "lblDateNoteB"
            Me.lblDateNoteB.Size = New System.Drawing.Size(43, 13)
            Me.lblDateNoteB.TabIndex = 81
            Me.lblDateNoteB.Text = "Fecha :"
            '
            'btnCustomerSearch
            '
            Me.btnCustomerSearch.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.btnCustomerSearch.Location = New System.Drawing.Point(297, 15)
            Me.btnCustomerSearch.Name = "btnCustomerSearch"
            Me.btnCustomerSearch.Size = New System.Drawing.Size(24, 19)
            Me.btnCustomerSearch.TabIndex = 2
            Me.btnCustomerSearch.Text = "..."
            Me.btnCustomerSearch.UseVisualStyleBackColor = False
            '
            'btnCancelNote
            '
            Me.btnCancelNote.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.btnCancelNote.Location = New System.Drawing.Point(284, 191)
            Me.btnCancelNote.Name = "btnCancelNote"
            Me.btnCancelNote.Size = New System.Drawing.Size(64, 21)
            Me.btnCancelNote.TabIndex = 13
            Me.btnCancelNote.Text = "Cancelar"
            Me.ToolTip1.SetToolTip(Me.btnCancelNote, "Cancela documento")
            Me.btnCancelNote.UseVisualStyleBackColor = False
            '
            'btnSaveOtherNoteC
            '
            Me.btnSaveOtherNoteC.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.btnSaveOtherNoteC.Location = New System.Drawing.Point(214, 191)
            Me.btnSaveOtherNoteC.Name = "btnSaveOtherNoteC"
            Me.btnSaveOtherNoteC.Size = New System.Drawing.Size(64, 21)
            Me.btnSaveOtherNoteC.TabIndex = 12
            Me.btnSaveOtherNoteC.Text = "Aceptar"
            Me.ToolTip1.SetToolTip(Me.btnSaveOtherNoteC, "Graba nota crédito")
            Me.btnSaveOtherNoteC.UseVisualStyleBackColor = False
            '
            'btnCancelO
            '
            Me.btnCancelO.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.btnCancelO.Location = New System.Drawing.Point(353, 226)
            Me.btnCancelO.Name = "btnCancelO"
            Me.btnCancelO.Size = New System.Drawing.Size(64, 21)
            Me.btnCancelO.TabIndex = 11
            Me.btnCancelO.Text = "Cancelar"
            Me.ToolTip1.SetToolTip(Me.btnCancelO, "Borra datos")
            Me.btnCancelO.UseVisualStyleBackColor = False
            '
            'btnAddIemO
            '
            Me.btnAddIemO.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.btnAddIemO.Location = New System.Drawing.Point(283, 226)
            Me.btnAddIemO.Name = "btnAddIemO"
            Me.btnAddIemO.Size = New System.Drawing.Size(64, 21)
            Me.btnAddIemO.TabIndex = 10
            Me.btnAddIemO.Text = "Adicionar"
            Me.ToolTip1.SetToolTip(Me.btnAddIemO, "Adiciona concepto a nota credito")
            Me.btnAddIemO.UseVisualStyleBackColor = False
            '
            'tabDebitNotes
            '
            Me.tabDebitNotes.Controls.Add(Me.tabListDetail)
            Me.tabDebitNotes.Controls.Add(Me.tabDetailDebit)
            Me.tabDebitNotes.Controls.Add(Me.tabViewDetailDebit)
            Me.tabDebitNotes.Controls.Add(Me.TabPrint)
            Me.tabDebitNotes.Dock = System.Windows.Forms.DockStyle.Fill
            Me.tabDebitNotes.Location = New System.Drawing.Point(0, 59)
            Me.tabDebitNotes.Name = "tabDebitNotes"
            Me.tabDebitNotes.SelectedIndex = 0
            Me.tabDebitNotes.Size = New System.Drawing.Size(838, 513)
            Me.tabDebitNotes.TabIndex = 98
            '
            'tabListDetail
            '
            Me.tabListDetail.Controls.Add(Me.Panel5)
            Me.tabListDetail.Controls.Add(Me.Panel4)
            Me.tabListDetail.Location = New System.Drawing.Point(4, 22)
            Me.tabListDetail.Name = "tabListDetail"
            Me.tabListDetail.Size = New System.Drawing.Size(828, 396)
            Me.tabListDetail.TabIndex = 0
            Me.tabListDetail.Tag = ""
            Me.tabListDetail.Text = "Lista"
            '
            'Panel5
            '
            Me.Panel5.Controls.Add(Me.grdListNotes)
            Me.Panel5.Dock = System.Windows.Forms.DockStyle.Fill
            Me.Panel5.Location = New System.Drawing.Point(0, 0)
            Me.Panel5.Name = "Panel5"
            Me.Panel5.Size = New System.Drawing.Size(828, 348)
            Me.Panel5.TabIndex = 102
            '
            'grdListNotes
            '
            Me.grdListNotes.DataMember = ""
            Me.grdListNotes.Dock = System.Windows.Forms.DockStyle.Fill
            Me.grdListNotes.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdListNotes.Location = New System.Drawing.Point(0, 0)
            Me.grdListNotes.Name = "grdListNotes"
            Me.grdListNotes.ReadOnly = True
            Me.grdListNotes.Size = New System.Drawing.Size(828, 348)
            Me.grdListNotes.TabIndex = 1
            Me.grdListNotes.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
            '
            'DataGridTableStyle1
            '
            Me.DataGridTableStyle1.DataGrid = Me.grdListNotes
            Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn6, Me.DataGridTextBoxColumn7, Me.DataGridTextBoxColumn8, Me.DataGridTextBoxColumn9, Me.DataGridTextBoxColumn10, Me.DataGridTextBoxColumn11, Me.DataGridTextBoxColumn14, Me.DataGridTextBoxColumn17, Me.DataGridTextBoxColumn12, Me.DataGridTextBoxColumn13, Me.DataGridTextBoxColumn22, Me.DataGridTextBoxColumn23, Me.DataGridTextBoxColumn24})
            Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn6
            '
            Me.DataGridTextBoxColumn6.Alignment = System.Windows.Forms.HorizontalAlignment.Center
            Me.DataGridTextBoxColumn6.Format = ""
            Me.DataGridTextBoxColumn6.FormatInfo = Nothing
            Me.DataGridTextBoxColumn6.HeaderText = "REGISTRO"
            Me.DataGridTextBoxColumn6.Width = 0
            '
            'DataGridTextBoxColumn7
            '
            Me.DataGridTextBoxColumn7.Alignment = System.Windows.Forms.HorizontalAlignment.Center
            Me.DataGridTextBoxColumn7.Format = "###,###,###.00"
            Me.DataGridTextBoxColumn7.FormatInfo = Nothing
            Me.DataGridTextBoxColumn7.HeaderText = "NUMERO"
            Me.DataGridTextBoxColumn7.Width = 62
            '
            'DataGridTextBoxColumn8
            '
            Me.DataGridTextBoxColumn8.Alignment = System.Windows.Forms.HorizontalAlignment.Center
            Me.DataGridTextBoxColumn8.Format = ""
            Me.DataGridTextBoxColumn8.FormatInfo = Nothing
            Me.DataGridTextBoxColumn8.HeaderText = "CONCEPTO"
            Me.DataGridTextBoxColumn8.Width = 115
            '
            'DataGridTextBoxColumn9
            '
            Me.DataGridTextBoxColumn9.Alignment = System.Windows.Forms.HorizontalAlignment.Center
            Me.DataGridTextBoxColumn9.Format = ""
            Me.DataGridTextBoxColumn9.FormatInfo = Nothing
            Me.DataGridTextBoxColumn9.HeaderText = "FECHA"
            Me.DataGridTextBoxColumn9.Width = 70
            '
            'DataGridTextBoxColumn10
            '
            Me.DataGridTextBoxColumn10.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn10.Format = "###,###,###.00"
            Me.DataGridTextBoxColumn10.FormatInfo = Nothing
            Me.DataGridTextBoxColumn10.HeaderText = "VALOR"
            Me.DataGridTextBoxColumn10.Width = 70
            '
            'DataGridTextBoxColumn11
            '
            Me.DataGridTextBoxColumn11.Alignment = System.Windows.Forms.HorizontalAlignment.Center
            Me.DataGridTextBoxColumn11.Format = ""
            Me.DataGridTextBoxColumn11.FormatInfo = Nothing
            Me.DataGridTextBoxColumn11.HeaderText = "NOMBRES"
            Me.DataGridTextBoxColumn11.Width = 175
            '
            'DataGridTextBoxColumn14
            '
            Me.DataGridTextBoxColumn14.Alignment = System.Windows.Forms.HorizontalAlignment.Center
            Me.DataGridTextBoxColumn14.Format = ""
            Me.DataGridTextBoxColumn14.FormatInfo = Nothing
            Me.DataGridTextBoxColumn14.HeaderText = "MONEDA"
            Me.DataGridTextBoxColumn14.Width = 65
            '
            'DataGridTextBoxColumn17
            '
            Me.DataGridTextBoxColumn17.Format = ""
            Me.DataGridTextBoxColumn17.FormatInfo = Nothing
            Me.DataGridTextBoxColumn17.HeaderText = "SUCURSAL"
            Me.DataGridTextBoxColumn17.Width = 175
            '
            'DataGridTextBoxColumn12
            '
            Me.DataGridTextBoxColumn12.Format = ""
            Me.DataGridTextBoxColumn12.FormatInfo = Nothing
            Me.DataGridTextBoxColumn12.HeaderText = "IDSUC"
            Me.DataGridTextBoxColumn12.Width = 75
            '
            'DataGridTextBoxColumn13
            '
            Me.DataGridTextBoxColumn13.Format = ""
            Me.DataGridTextBoxColumn13.FormatInfo = Nothing
            Me.DataGridTextBoxColumn13.HeaderText = "ESTADO"
            Me.DataGridTextBoxColumn13.Width = 75
            '
            'DataGridTextBoxColumn22
            '
            Me.DataGridTextBoxColumn22.Format = ""
            Me.DataGridTextBoxColumn22.FormatInfo = Nothing
            Me.DataGridTextBoxColumn22.HeaderText = "TIPO"
            Me.DataGridTextBoxColumn22.Width = 75
            '
            'DataGridTextBoxColumn23
            '
            Me.DataGridTextBoxColumn23.Format = ""
            Me.DataGridTextBoxColumn23.FormatInfo = Nothing
            Me.DataGridTextBoxColumn23.Width = 0
            '
            'DataGridTextBoxColumn24
            '
            Me.DataGridTextBoxColumn24.Format = ""
            Me.DataGridTextBoxColumn24.FormatInfo = Nothing
            Me.DataGridTextBoxColumn24.HeaderText = "Nota Electronica"
            Me.DataGridTextBoxColumn24.Width = 0
            '
            'Panel4
            '
            Me.Panel4.Controls.Add(Me.btnPrintNoteDb)
            Me.Panel4.Controls.Add(Me.chkOriginal)
            Me.Panel4.Dock = System.Windows.Forms.DockStyle.Bottom
            Me.Panel4.Location = New System.Drawing.Point(0, 348)
            Me.Panel4.Margin = New System.Windows.Forms.Padding(4)
            Me.Panel4.Name = "Panel4"
            Me.Panel4.Size = New System.Drawing.Size(828, 48)
            Me.Panel4.TabIndex = 101
            '
            'btnPrintNoteDb
            '
            Me.btnPrintNoteDb.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.btnPrintNoteDb.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.btnPrintNoteDb.Image = CType(resources.GetObject("btnPrintNoteDb.Image"), System.Drawing.Image)
            Me.btnPrintNoteDb.ImageAlign = System.Drawing.ContentAlignment.BottomCenter
            Me.btnPrintNoteDb.Location = New System.Drawing.Point(773, 8)
            Me.btnPrintNoteDb.Margin = New System.Windows.Forms.Padding(4)
            Me.btnPrintNoteDb.Name = "btnPrintNoteDb"
            Me.btnPrintNoteDb.Size = New System.Drawing.Size(48, 37)
            Me.btnPrintNoteDb.TabIndex = 99
            Me.btnPrintNoteDb.UseVisualStyleBackColor = False
            '
            'chkOriginal
            '
            Me.chkOriginal.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.chkOriginal.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.chkOriginal.Location = New System.Drawing.Point(467, 12)
            Me.chkOriginal.Margin = New System.Windows.Forms.Padding(4)
            Me.chkOriginal.Name = "chkOriginal"
            Me.chkOriginal.Size = New System.Drawing.Size(299, 29)
            Me.chkOriginal.TabIndex = 100
            Me.chkOriginal.Text = "Imprimir documento sin marca COPIA "
            '
            'tabDetailDebit
            '
            Me.tabDetailDebit.Controls.Add(Me.GroupBox1)
            Me.tabDetailDebit.Controls.Add(Me.grpOtherNc)
            Me.tabDetailDebit.Location = New System.Drawing.Point(4, 22)
            Me.tabDetailDebit.Margin = New System.Windows.Forms.Padding(4)
            Me.tabDetailDebit.Name = "tabDetailDebit"
            Me.tabDetailDebit.Size = New System.Drawing.Size(830, 487)
            Me.tabDetailDebit.TabIndex = 1
            Me.tabDetailDebit.Text = "Detalles"
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.txtTasa)
            Me.GroupBox1.Controls.Add(Me.lblTasac)
            Me.GroupBox1.Controls.Add(Me.Label2)
            Me.GroupBox1.Controls.Add(Me.cboCoin)
            Me.GroupBox1.Controls.Add(Me.lblNameCustomer)
            Me.GroupBox1.Controls.Add(Me.lblCoin)
            Me.GroupBox1.Controls.Add(Me.lblDateNoteB)
            Me.GroupBox1.Controls.Add(Me.dtpDateNote)
            Me.GroupBox1.Controls.Add(Me.btnCustomerSearch)
            Me.GroupBox1.Controls.Add(Me.txtIdentification)
            Me.GroupBox1.Controls.Add(Me.lblCustomerCode)
            Me.GroupBox1.Location = New System.Drawing.Point(11, 9)
            Me.GroupBox1.Margin = New System.Windows.Forms.Padding(4)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Padding = New System.Windows.Forms.Padding(4)
            Me.GroupBox1.Size = New System.Drawing.Size(805, 88)
            Me.GroupBox1.TabIndex = 0
            Me.GroupBox1.TabStop = False
            '
            'txtTasa
            '
            Me.txtTasa.Location = New System.Drawing.Point(572, 47)
            Me.txtTasa.Margin = New System.Windows.Forms.Padding(4)
            Me.txtTasa.Name = "txtTasa"
            Me.txtTasa.Size = New System.Drawing.Size(132, 20)
            Me.txtTasa.TabIndex = 5
            '
            'lblTasac
            '
            Me.lblTasac.AutoSize = True
            Me.lblTasac.Location = New System.Drawing.Point(474, 52)
            Me.lblTasac.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblTasac.Name = "lblTasac"
            Me.lblTasac.Size = New System.Drawing.Size(90, 13)
            Me.lblTasac.TabIndex = 91
            Me.lblTasac.Text = "Tasa de Cambio :"
            '
            'Label2
            '
            Me.Label2.AutoSize = True
            Me.Label2.Location = New System.Drawing.Point(334, 16)
            Me.Label2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(50, 13)
            Me.Label2.TabIndex = 90
            Me.Label2.Text = "Nombre :"
            '
            'cboCoin
            '
            Me.cboCoin.Location = New System.Drawing.Point(393, 49)
            Me.cboCoin.Margin = New System.Windows.Forms.Padding(4)
            Me.cboCoin.Name = "cboCoin"
            Me.cboCoin.Size = New System.Drawing.Size(73, 21)
            Me.cboCoin.TabIndex = 4
            '
            'lblNameCustomer
            '
            Me.lblNameCustomer.AutoSize = True
            Me.lblNameCustomer.Location = New System.Drawing.Point(436, 11)
            Me.lblNameCustomer.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblNameCustomer.Name = "lblNameCustomer"
            Me.lblNameCustomer.Size = New System.Drawing.Size(0, 13)
            Me.lblNameCustomer.TabIndex = 89
            '
            'grpOtherNc
            '
            Me.grpOtherNc.Controls.Add(Me.GroupBox2)
            Me.grpOtherNc.Location = New System.Drawing.Point(11, 105)
            Me.grpOtherNc.Margin = New System.Windows.Forms.Padding(4)
            Me.grpOtherNc.Name = "grpOtherNc"
            Me.grpOtherNc.Padding = New System.Windows.Forms.Padding(4)
            Me.grpOtherNc.Size = New System.Drawing.Size(805, 325)
            Me.grpOtherNc.TabIndex = 0
            Me.grpOtherNc.TabStop = False
            Me.grpOtherNc.Text = "Notas Débito"
            '
            'GroupBox2
            '
            Me.GroupBox2.Controls.Add(Me.chkSinReferencia)
            Me.GroupBox2.Controls.Add(Me.chkOtherTaxes)
            Me.GroupBox2.Controls.Add(Me.chkIVA)
            Me.GroupBox2.Controls.Add(Me.cboOtherTaxes)
            Me.GroupBox2.Controls.Add(Me.Label3)
            Me.GroupBox2.Controls.Add(Me.txtValueOtherTaxes)
            Me.GroupBox2.Controls.Add(Me.Label4)
            Me.GroupBox2.Controls.Add(Me.cboIVA)
            Me.GroupBox2.Controls.Add(Me.Label19)
            Me.GroupBox2.Controls.Add(Me.txtValueIVA)
            Me.GroupBox2.Controls.Add(Me.Label18)
            Me.GroupBox2.Controls.Add(Me.txtBase)
            Me.GroupBox2.Controls.Add(Me.lblBase)
            Me.GroupBox2.Controls.Add(Me.Label15)
            Me.GroupBox2.Controls.Add(Me.txtSupplierName)
            Me.GroupBox2.Controls.Add(Me.cmdSearchSupplier)
            Me.GroupBox2.Controls.Add(Me.txtSupplierDoc)
            Me.GroupBox2.Controls.Add(Me.txtValueRegis)
            Me.GroupBox2.Controls.Add(Me.Label1)
            Me.GroupBox2.Controls.Add(Me.GroupBox5)
            Me.GroupBox2.Controls.Add(Me.btnCancelO)
            Me.GroupBox2.Controls.Add(Me.btnAddIemO)
            Me.GroupBox2.Controls.Add(Me.lblConcept)
            Me.GroupBox2.Controls.Add(Me.cmbTypeConceptNc)
            Me.GroupBox2.Location = New System.Drawing.Point(8, 15)
            Me.GroupBox2.Name = "GroupBox2"
            Me.GroupBox2.Size = New System.Drawing.Size(785, 303)
            Me.GroupBox2.TabIndex = 90
            Me.GroupBox2.TabStop = False
            '
            'chkOtherTaxes
            '
            Me.chkOtherTaxes.AutoSize = True
            Me.chkOtherTaxes.Location = New System.Drawing.Point(370, 128)
            Me.chkOtherTaxes.Name = "chkOtherTaxes"
            Me.chkOtherTaxes.Size = New System.Drawing.Size(15, 14)
            Me.chkOtherTaxes.TabIndex = 113
            Me.chkOtherTaxes.UseVisualStyleBackColor = True
            '
            'chkIVA
            '
            Me.chkIVA.AutoSize = True
            Me.chkIVA.Location = New System.Drawing.Point(370, 77)
            Me.chkIVA.Name = "chkIVA"
            Me.chkIVA.Size = New System.Drawing.Size(15, 14)
            Me.chkIVA.TabIndex = 104
            Me.chkIVA.UseVisualStyleBackColor = True
            '
            'cboOtherTaxes
            '
            Me.cboOtherTaxes.ItemHeight = 13
            Me.cboOtherTaxes.Location = New System.Drawing.Point(172, 125)
            Me.cboOtherTaxes.Name = "cboOtherTaxes"
            Me.cboOtherTaxes.Size = New System.Drawing.Size(192, 21)
            Me.cboOtherTaxes.TabIndex = 112
            '
            'Label3
            '
            Me.Label3.AutoSize = True
            Me.Label3.Location = New System.Drawing.Point(4, 150)
            Me.Label3.Name = "Label3"
            Me.Label3.Size = New System.Drawing.Size(93, 13)
            Me.Label3.TabIndex = 111
            Me.Label3.Text = "Valor Otros Imptos"
            '
            'txtValueOtherTaxes
            '
            Me.txtValueOtherTaxes.Location = New System.Drawing.Point(173, 150)
            Me.txtValueOtherTaxes.Name = "txtValueOtherTaxes"
            Me.txtValueOtherTaxes.Size = New System.Drawing.Size(104, 20)
            Me.txtValueOtherTaxes.TabIndex = 110
            '
            'Label4
            '
            Me.Label4.AutoSize = True
            Me.Label4.Location = New System.Drawing.Point(6, 125)
            Me.Label4.Name = "Label4"
            Me.Label4.Size = New System.Drawing.Size(83, 13)
            Me.Label4.TabIndex = 109
            Me.Label4.Text = "Otros Impuestos"
            '
            'cboIVA
            '
            Me.cboIVA.ItemHeight = 13
            Me.cboIVA.Location = New System.Drawing.Point(172, 74)
            Me.cboIVA.Name = "cboIVA"
            Me.cboIVA.Size = New System.Drawing.Size(192, 21)
            Me.cboIVA.TabIndex = 108
            '
            'Label19
            '
            Me.Label19.AutoSize = True
            Me.Label19.Location = New System.Drawing.Point(4, 99)
            Me.Label19.Name = "Label19"
            Me.Label19.Size = New System.Drawing.Size(54, 13)
            Me.Label19.TabIndex = 107
            Me.Label19.Text = "Valor IVA:"
            '
            'txtValueIVA
            '
            Me.txtValueIVA.Location = New System.Drawing.Point(173, 99)
            Me.txtValueIVA.Name = "txtValueIVA"
            Me.txtValueIVA.Size = New System.Drawing.Size(104, 20)
            Me.txtValueIVA.TabIndex = 106
            '
            'Label18
            '
            Me.Label18.AutoSize = True
            Me.Label18.Location = New System.Drawing.Point(6, 74)
            Me.Label18.Name = "Label18"
            Me.Label18.Size = New System.Drawing.Size(27, 13)
            Me.Label18.TabIndex = 105
            Me.Label18.Text = "IVA:"
            '
            'txtBase
            '
            Me.txtBase.Location = New System.Drawing.Point(173, 226)
            Me.txtBase.Name = "txtBase"
            Me.txtBase.Size = New System.Drawing.Size(104, 20)
            Me.txtBase.TabIndex = 104
            Me.txtBase.Visible = False
            '
            'lblBase
            '
            Me.lblBase.AutoSize = True
            Me.lblBase.Location = New System.Drawing.Point(6, 230)
            Me.lblBase.Name = "lblBase"
            Me.lblBase.Size = New System.Drawing.Size(34, 13)
            Me.lblBase.TabIndex = 103
            Me.lblBase.Text = "Base:"
            Me.lblBase.Visible = False
            '
            'Label15
            '
            Me.Label15.AutoSize = True
            Me.Label15.Location = New System.Drawing.Point(6, 177)
            Me.Label15.Name = "Label15"
            Me.Label15.Size = New System.Drawing.Size(47, 13)
            Me.Label15.TabIndex = 102
            Me.Label15.Text = "Tercero:"
            '
            'txtSupplierName
            '
            Me.txtSupplierName.BorderStyle = System.Windows.Forms.BorderStyle.None
            Me.txtSupplierName.Location = New System.Drawing.Point(3, 201)
            Me.txtSupplierName.Name = "txtSupplierName"
            Me.txtSupplierName.ReadOnly = True
            Me.txtSupplierName.Size = New System.Drawing.Size(352, 13)
            Me.txtSupplierName.TabIndex = 101
            '
            'cmdSearchSupplier
            '
            Me.cmdSearchSupplier.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.cmdSearchSupplier.Location = New System.Drawing.Point(370, 173)
            Me.cmdSearchSupplier.Name = "cmdSearchSupplier"
            Me.cmdSearchSupplier.Size = New System.Drawing.Size(24, 21)
            Me.cmdSearchSupplier.TabIndex = 9
            Me.cmdSearchSupplier.Text = "..."
            Me.cmdSearchSupplier.UseVisualStyleBackColor = False
            '
            'txtSupplierDoc
            '
            Me.txtSupplierDoc.Location = New System.Drawing.Point(173, 175)
            Me.txtSupplierDoc.Name = "txtSupplierDoc"
            Me.txtSupplierDoc.Size = New System.Drawing.Size(191, 20)
            Me.txtSupplierDoc.TabIndex = 8
            '
            'txtValueRegis
            '
            Me.txtValueRegis.Location = New System.Drawing.Point(172, 48)
            Me.txtValueRegis.Name = "txtValueRegis"
            Me.txtValueRegis.Size = New System.Drawing.Size(105, 20)
            Me.txtValueRegis.TabIndex = 7
            '
            'Label1
            '
            Me.Label1.AutoSize = True
            Me.Label1.Location = New System.Drawing.Point(6, 50)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(37, 13)
            Me.Label1.TabIndex = 98
            Me.Label1.Text = "Valor :"
            '
            'GroupBox5
            '
            Me.GroupBox5.Controls.Add(Me.btnCancelNote)
            Me.GroupBox5.Controls.Add(Me.lblValueNoteTo)
            Me.GroupBox5.Controls.Add(Me.txtValueNotaTo)
            Me.GroupBox5.Controls.Add(Me.dtgrOthernote)
            Me.GroupBox5.Controls.Add(Me.btnSaveOtherNoteC)
            Me.GroupBox5.Location = New System.Drawing.Point(423, 9)
            Me.GroupBox5.Name = "GroupBox5"
            Me.GroupBox5.Size = New System.Drawing.Size(353, 238)
            Me.GroupBox5.TabIndex = 74
            Me.GroupBox5.TabStop = False
            '
            'lblValueNoteTo
            '
            Me.lblValueNoteTo.AutoSize = True
            Me.lblValueNoteTo.ForeColor = System.Drawing.SystemColors.ControlText
            Me.lblValueNoteTo.Location = New System.Drawing.Point(8, 197)
            Me.lblValueNoteTo.Name = "lblValueNoteTo"
            Me.lblValueNoteTo.Size = New System.Drawing.Size(60, 13)
            Me.lblValueNoteTo.TabIndex = 96
            Me.lblValueNoteTo.Text = "Valor Nota:"
            Me.lblValueNoteTo.Visible = False
            '
            'txtValueNotaTo
            '
            Me.txtValueNotaTo.Location = New System.Drawing.Point(74, 192)
            Me.txtValueNotaTo.Name = "txtValueNotaTo"
            Me.txtValueNotaTo.ReadOnly = True
            Me.txtValueNotaTo.Size = New System.Drawing.Size(134, 20)
            Me.txtValueNotaTo.TabIndex = 97
            Me.txtValueNotaTo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            Me.txtValueNotaTo.Visible = False
            '
            'dtgrOthernote
            '
            Me.dtgrOthernote.CaptionText = "Items Ingresados"
            Me.dtgrOthernote.DataMember = ""
            Me.dtgrOthernote.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.dtgrOthernote.Location = New System.Drawing.Point(11, 15)
            Me.dtgrOthernote.Margin = New System.Windows.Forms.Padding(4)
            Me.dtgrOthernote.Name = "dtgrOthernote"
            Me.dtgrOthernote.ReadOnly = True
            Me.dtgrOthernote.Size = New System.Drawing.Size(337, 171)
            Me.dtgrOthernote.TabIndex = 19
            Me.dtgrOthernote.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle_1, Me.DataGridTableStyle_1})
            '
            'DataGridTableStyle_1
            '
            Me.DataGridTableStyle_1.DataGrid = Me.dtgrOthernote
            Me.DataGridTableStyle_1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn3, Me.DataGridTextBoxColumn10, Me.DataGridTextBoxColumn18, Me.DataGridTextBoxColumn19, Me.DataGridTextBoxColumn20, Me.DataGridTextBoxColumn21})
            Me.DataGridTableStyle_1.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn3
            '
            Me.DataGridTextBoxColumn3.Format = ""
            Me.DataGridTextBoxColumn3.FormatInfo = Nothing
            Me.DataGridTextBoxColumn3.HeaderText = "CONCEPTO"
            Me.DataGridTextBoxColumn3.Width = 115
            '
            'DataGridTextBoxColumn18
            '
            Me.DataGridTextBoxColumn18.Alignment = System.Windows.Forms.HorizontalAlignment.Center
            Me.DataGridTextBoxColumn18.Format = ""
            Me.DataGridTextBoxColumn18.FormatInfo = Nothing
            Me.DataGridTextBoxColumn18.HeaderText = "IVA"
            Me.DataGridTextBoxColumn18.Width = 115
            '
            'DataGridTextBoxColumn19
            '
            Me.DataGridTextBoxColumn19.Alignment = System.Windows.Forms.HorizontalAlignment.Center
            Me.DataGridTextBoxColumn19.Format = ""
            Me.DataGridTextBoxColumn19.FormatInfo = Nothing
            Me.DataGridTextBoxColumn19.HeaderText = "Valor IVA"
            Me.DataGridTextBoxColumn19.Width = 70
            '
            'DataGridTextBoxColumn20
            '
            Me.DataGridTextBoxColumn20.Alignment = System.Windows.Forms.HorizontalAlignment.Center
            Me.DataGridTextBoxColumn20.Format = ""
            Me.DataGridTextBoxColumn20.FormatInfo = Nothing
            Me.DataGridTextBoxColumn20.HeaderText = "Otros Impuestos"
            Me.DataGridTextBoxColumn20.Width = 115
            '
            'DataGridTextBoxColumn21
            '
            Me.DataGridTextBoxColumn21.Alignment = System.Windows.Forms.HorizontalAlignment.Center
            Me.DataGridTextBoxColumn21.Format = ""
            Me.DataGridTextBoxColumn21.FormatInfo = Nothing
            Me.DataGridTextBoxColumn21.HeaderText = "Valor Otros Imptos"
            Me.DataGridTextBoxColumn21.Width = 120
            '
            'tabViewDetailDebit
            '
            Me.tabViewDetailDebit.Controls.Add(Me.grInvoice)
            Me.tabViewDetailDebit.Controls.Add(Me.grItems)
            Me.tabViewDetailDebit.Controls.Add(Me.txtNote)
            Me.tabViewDetailDebit.Controls.Add(Me.lblNote)
            Me.tabViewDetailDebit.Controls.Add(Me.lblIdenti)
            Me.tabViewDetailDebit.Controls.Add(Me.lblCustom)
            Me.tabViewDetailDebit.Controls.Add(Me.txtIdenti)
            Me.tabViewDetailDebit.Controls.Add(Me.txtName)
            Me.tabViewDetailDebit.Controls.Add(Me.grdDetailNote)
            Me.tabViewDetailDebit.Location = New System.Drawing.Point(4, 22)
            Me.tabViewDetailDebit.Name = "tabViewDetailDebit"
            Me.tabViewDetailDebit.Size = New System.Drawing.Size(828, 396)
            Me.tabViewDetailDebit.TabIndex = 2
            Me.tabViewDetailDebit.Text = "Consulta"
            '
            'grInvoice
            '
            Me.grInvoice.DataMember = ""
            Me.grInvoice.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grInvoice.Location = New System.Drawing.Point(416, 104)
            Me.grInvoice.Name = "grInvoice"
            Me.grInvoice.Size = New System.Drawing.Size(288, 186)
            Me.grInvoice.TabIndex = 18
            Me.grInvoice.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle3})
            '
            'DataGridTableStyle3
            '
            Me.DataGridTableStyle3.DataGrid = Me.grInvoice
            Me.DataGridTableStyle3.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn15, Me.DataGridTextBoxColumn16})
            Me.DataGridTableStyle3.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn15
            '
            Me.DataGridTextBoxColumn15.Format = ""
            Me.DataGridTextBoxColumn15.FormatInfo = Nothing
            Me.DataGridTextBoxColumn15.HeaderText = "FACTURA NUMERO"
            Me.DataGridTextBoxColumn15.Width = 115
            '
            'DataGridTextBoxColumn16
            '
            Me.DataGridTextBoxColumn16.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn16.Format = "###,###,###.00"
            Me.DataGridTextBoxColumn16.FormatInfo = Nothing
            Me.DataGridTextBoxColumn16.HeaderText = "VALOR"
            Me.DataGridTextBoxColumn16.Width = 75
            '
            'grItems
            '
            Me.grItems.Location = New System.Drawing.Point(8, 104)
            Me.grItems.Name = "grItems"
            Me.grItems.Size = New System.Drawing.Size(288, 186)
            Me.grItems.TabIndex = 17
            Me.grItems.TabStop = False
            '
            'txtNote
            '
            Me.txtNote.Location = New System.Drawing.Point(88, 15)
            Me.txtNote.Name = "txtNote"
            Me.txtNote.ReadOnly = True
            Me.txtNote.Size = New System.Drawing.Size(96, 20)
            Me.txtNote.TabIndex = 16
            Me.txtNote.Visible = False
            '
            'lblNote
            '
            Me.lblNote.AutoSize = True
            Me.lblNote.Location = New System.Drawing.Point(8, 15)
            Me.lblNote.Name = "lblNote"
            Me.lblNote.Size = New System.Drawing.Size(74, 13)
            Me.lblNote.TabIndex = 15
            Me.lblNote.Text = "Nota número :"
            Me.lblNote.Visible = False
            '
            'lblIdenti
            '
            Me.lblIdenti.AutoSize = True
            Me.lblIdenti.Location = New System.Drawing.Point(8, 74)
            Me.lblIdenti.Name = "lblIdenti"
            Me.lblIdenti.Size = New System.Drawing.Size(79, 13)
            Me.lblIdenti.TabIndex = 14
            Me.lblIdenti.Text = "Identificación: :"
            Me.lblIdenti.Visible = False
            '
            'lblCustom
            '
            Me.lblCustom.AutoSize = True
            Me.lblCustom.Location = New System.Drawing.Point(8, 37)
            Me.lblCustom.Name = "lblCustom"
            Me.lblCustom.Size = New System.Drawing.Size(45, 13)
            Me.lblCustom.TabIndex = 13
            Me.lblCustom.Text = "Cliente :"
            Me.lblCustom.Visible = False
            '
            'txtIdenti
            '
            Me.txtIdenti.Location = New System.Drawing.Point(88, 74)
            Me.txtIdenti.Name = "txtIdenti"
            Me.txtIdenti.ReadOnly = True
            Me.txtIdenti.Size = New System.Drawing.Size(112, 20)
            Me.txtIdenti.TabIndex = 12
            Me.txtIdenti.Visible = False
            '
            'txtName
            '
            Me.txtName.Location = New System.Drawing.Point(8, 52)
            Me.txtName.Name = "txtName"
            Me.txtName.ReadOnly = True
            Me.txtName.Size = New System.Drawing.Size(192, 20)
            Me.txtName.TabIndex = 11
            Me.txtName.Visible = False
            '
            'grdDetailNote
            '
            Me.grdDetailNote.CaptionText = "Items incluidos"
            Me.grdDetailNote.DataMember = ""
            Me.grdDetailNote.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdDetailNote.Location = New System.Drawing.Point(208, 7)
            Me.grdDetailNote.Name = "grdDetailNote"
            Me.grdDetailNote.ReadOnly = True
            Me.grdDetailNote.Size = New System.Drawing.Size(496, 89)
            Me.grdDetailNote.TabIndex = 10
            Me.grdDetailNote.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle2})
            '
            'DataGridTableStyle2
            '
            Me.DataGridTableStyle2.DataGrid = Me.grdDetailNote
            Me.DataGridTableStyle2.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn3, Me.DataGridTextBoxColumn4, Me.DataGridTextBoxColumn5})
            Me.DataGridTableStyle2.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn4
            '
            Me.DataGridTextBoxColumn4.Format = "dd/MM/yyyy"
            Me.DataGridTextBoxColumn4.FormatInfo = Nothing
            Me.DataGridTextBoxColumn4.HeaderText = "FECHA"
            Me.DataGridTextBoxColumn4.Width = 75
            '
            'DataGridTextBoxColumn5
            '
            Me.DataGridTextBoxColumn5.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn5.Format = "###,###,###.00"
            Me.DataGridTextBoxColumn5.FormatInfo = Nothing
            Me.DataGridTextBoxColumn5.HeaderText = "VALOR"
            Me.DataGridTextBoxColumn5.Width = 115
            '
            'TabPrint
            '
            Me.TabPrint.Controls.Add(Me.btnExportar)
            Me.TabPrint.Controls.Add(Me.Button1)
            Me.TabPrint.Controls.Add(Me.PrintViewer)
            Me.TabPrint.Location = New System.Drawing.Point(4, 22)
            Me.TabPrint.Name = "TabPrint"
            Me.TabPrint.Size = New System.Drawing.Size(828, 396)
            Me.TabPrint.TabIndex = 3
            Me.TabPrint.Text = "Vista de Impresión"
            '
            'btnExportar
            '
            Me.btnExportar.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.btnExportar.FlatStyle = System.Windows.Forms.FlatStyle.Popup
            Me.btnExportar.Image = CType(resources.GetObject("btnExportar.Image"), System.Drawing.Image)
            Me.btnExportar.Location = New System.Drawing.Point(192, 0)
            Me.btnExportar.Name = "btnExportar"
            Me.btnExportar.Size = New System.Drawing.Size(32, 22)
            Me.btnExportar.TabIndex = 8
            Me.btnExportar.UseVisualStyleBackColor = False
            '
            'Button1
            '
            Me.Button1.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.Button1.FlatStyle = System.Windows.Forms.FlatStyle.Popup
            Me.Button1.ImageIndex = 11
            Me.Button1.ImageList = Me.imgListToolBar
            Me.Button1.Location = New System.Drawing.Point(232, 0)
            Me.Button1.Name = "Button1"
            Me.Button1.Size = New System.Drawing.Size(32, 22)
            Me.Button1.TabIndex = 7
            Me.Button1.UseVisualStyleBackColor = False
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
            'PrintViewer
            '
            Me.PrintViewer.ActiveViewIndex = -1
            Me.PrintViewer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
            Me.PrintViewer.Cursor = System.Windows.Forms.Cursors.Default
            Me.PrintViewer.DisplayBackgroundEdge = False
            Me.PrintViewer.Dock = System.Windows.Forms.DockStyle.Fill
            Me.PrintViewer.Location = New System.Drawing.Point(0, 0)
            Me.PrintViewer.Name = "PrintViewer"
            Me.PrintViewer.ShowCloseButton = False
            Me.PrintViewer.ShowExportButton = False
            Me.PrintViewer.ShowGroupTreeButton = False
            Me.PrintViewer.ShowPrintButton = False
            Me.PrintViewer.ShowRefreshButton = False
            Me.PrintViewer.Size = New System.Drawing.Size(828, 396)
            Me.PrintViewer.TabIndex = 6
            '
            'DataGridTextBoxColumn1
            '
            Me.DataGridTextBoxColumn1.Format = ""
            Me.DataGridTextBoxColumn1.FormatInfo = Nothing
            Me.DataGridTextBoxColumn1.HeaderText = "Conceptro"
            Me.DataGridTextBoxColumn1.ReadOnly = True
            Me.DataGridTextBoxColumn1.Width = 90
            '
            'DataGridTextBoxColumn2
            '
            Me.DataGridTextBoxColumn2.Format = ""
            Me.DataGridTextBoxColumn2.FormatInfo = Nothing
            Me.DataGridTextBoxColumn2.HeaderText = "Valor"
            Me.DataGridTextBoxColumn2.ReadOnly = True
            Me.DataGridTextBoxColumn2.Width = 90
            '
            'chkSinReferencia
            '
            Me.chkSinReferencia.AutoSize = True
            Me.chkSinReferencia.Location = New System.Drawing.Point(308, 263)
            Me.chkSinReferencia.Name = "chkSinReferencia"
            Me.chkSinReferencia.Size = New System.Drawing.Size(96, 17)
            Me.chkSinReferencia.TabIndex = 114
            Me.chkSinReferencia.Text = "Sin Referencia"
            Me.chkSinReferencia.UseVisualStyleBackColor = True
            '
            'OtherNotesD
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.tabDebitNotes)
            Me.Name = "OtherNotesD"
            Me.Size = New System.Drawing.Size(838, 572)
            Me.Controls.SetChildIndex(Me.tabDebitNotes, 0)
            Me.tabDebitNotes.ResumeLayout(False)
            Me.tabListDetail.ResumeLayout(False)
            Me.Panel5.ResumeLayout(False)
            CType(Me.grdListNotes, System.ComponentModel.ISupportInitialize).EndInit()
            Me.Panel4.ResumeLayout(False)
            Me.tabDetailDebit.ResumeLayout(False)
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            Me.grpOtherNc.ResumeLayout(False)
            Me.GroupBox2.ResumeLayout(False)
            Me.GroupBox2.PerformLayout()
            Me.GroupBox5.ResumeLayout(False)
            Me.GroupBox5.PerformLayout()
            CType(Me.dtgrOthernote, System.ComponentModel.ISupportInitialize).EndInit()
            Me.tabViewDetailDebit.ResumeLayout(False)
            Me.tabViewDetailDebit.PerformLayout()
            CType(Me.grInvoice, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.grdDetailNote, System.ComponentModel.ISupportInitialize).EndInit()
            Me.TabPrint.ResumeLayout(False)
            Me.ResumeLayout(False)

        End Sub

#End Region
        Private ConceptElectronic As Integer
        Private mblnmostrar As Boolean
        Private mintIsConceptElectronic As Integer
        Private mintConceptElectronic As Integer
        Private mintTotalConcepts As Integer
        Private isCancelNC As Boolean = False
        Private ncValue As String
        Private createND As Boolean = False
        Private idCreditNote As Integer
        Dim AccountinDocId As Integer
        Private mintRowCount As Integer
        Private m_LocationR As New Point(5, 20)
        Dim dsLoadTypeNote As DataSet
        Dim dsOtherNotec As New DataSet
        Dim dsLoadTaxesNote As DataSet
        Dim TotalNoteO As Decimal
        Dim dsNoteDetail As New DataSet
        Dim mintNotesID As Integer
        Dim mstrNoteN As String
        Dim mDate As Date
        Dim mstrNameF As String
        Dim mstrNameL As String
        Dim mstrDocum As String
        Dim mConcept As String
        Dim dsNoteCause As DataSet
        Dim dsNote As DataSet
        Dim objToolbar As Collection
        Dim intSigno As Integer
        Dim Montoletras As String
        Dim SIGNO As String
        Private LocalCoin() As Boolean
        Dim strTexto As String
        Dim INTDATO As Integer
        Private objParameters As Collection
        Dim intConceptId As Integer
        Dim ValueBase As Decimal
        Private bManual As Boolean 'Propiedad indica impresión opción administrador
        Private bControlImp As Boolean 'Propiedad control impresión factura
        'CJaramillo 29/11/2018 - [EB]
        Private alkosto As Boolean = False

        Public Property impManual() As Boolean  ' add epiraneque
            Get
                Return bManual
            End Get
            Set(ByVal Value As Boolean)
                bManual = Value
            End Set
        End Property

        Public Property ControlImp() As Boolean  ' add epiraneque 13/09/2006
            Get
                Return bControlImp
            End Get
            Set(ByVal Value As Boolean)
                bControlImp = Value
            End Set
        End Property

        Public Property IsCancelNC1 As Boolean
            Get
                Return isCancelNC
            End Get
            Set(value As Boolean)
                isCancelNC = value
            End Set
        End Property

        Public Property CreateND1 As Boolean
            Get
                Return createND
            End Get
            Set(value As Boolean)
                createND = value
            End Set
        End Property

        Public Property IdCreditNote1 As Integer
            Get
                Return idCreditNote
            End Get
            Set(value As Integer)
                idCreditNote = value
            End Set
        End Property

        Public Property Seguir As Boolean
            Get
                Return mseguir
            End Get
            Set(value As Boolean)
                mseguir = value
            End Set
        End Property

        Public Property Mostrar As Boolean
            Get
                Return mblnmostrar
            End Get
            Set(value As Boolean)
                mblnmostrar = value

            End Set
        End Property

        Public Property valNC As String
            Get
                Return ncValue
            End Get
            Set(value As String)
                ncValue = value
            End Set
        End Property



        Private Sub Form2_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

            gTlbDeActivateNavigation()
            gTlbDeActivatedEdition()
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
            gTlbSaveToolBarState(Me.Name)
            AccountinDocId = 2

            'epiraneque, control impresión original factura 13/09/2006
            Me.chkOriginal.Checked = True
            If ControlImp Then
                Me.chkOriginal.Visible = True
                ' Se incluye validacion que no permita crear,anular facturas desde este modulo 09/01/2007
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
                gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)

                Call gTlbSaveToolBarState(Me.Name)
            Else
                Me.chkOriginal.Visible = False
            End If

            txtIdentification.Focus()
            CreateDs()
            LoadTypesNote()
            LoadCoins()
            LoadTRM()
            LoadTaxesNote()
            LoadOtherTaxesNote()
            txtIdentification.Focus()

            If Not mblnmostrar Then
                tabDebitNotes.TabPages.Remove(tabListDetail)
                tabDebitNotes.TabPages.Remove(tabViewDetailDebit)
                tabDebitNotes.TabPages.Remove(TabPrint)
                cboOtherTaxes.Enabled = False
                cboIVA.Enabled = False
                txtValueIVA.Enabled = False
                txtValueOtherTaxes.Enabled = False
                cmdSearchSupplier.Enabled = True
                btnSaveOtherNoteC.Enabled = False

            End If

            'CJaramillo [EB] 30/11/2018
            If (ConfigurationManager.AppSettings.AllKeys.Contains("alkosto")) Then
                If ConfigurationManager.AppSettings("alkosto").ToString().Equals("1") Then
                    alkosto = True
                Else
                    alkosto = False
                End If
            Else
                alkosto = False
            End If

        End Sub



        Private Sub LoadTRM()
            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objParameters = New Collection

            AddParameter("@trmDate", DbType.DateTime, dtpDateNote.Value.ToShortDateString, ParameterDirection.Input)
            AddParameter("@intTravelAgencyBranchId", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)
            AddParameter("@CoinIATACode", DbType.String, "USD", ParameterDirection.Input)
            AddParameter("@TRMVALUE", DbType.Double, 0, ParameterDirection.InputOutput)

            objDatabase.SPName = "sp_LOADTRMAdmin"

            If objDatabase.ExecuteSP(objParameters) Then
                txtTasa.Text = objParameters.Item(objParameters.Count).Value
                txtTasa.Text = Format(CDec(txtTasa.Text), "###,###,###.00")
            Else
                Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            End If
        End Sub

        Private Overloads Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
            Dim oParam = New SqlClient.SqlParameter
            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)
        End Function

        Private Sub mLoadListNotes()
            Dim objListNotes As New Billing.clsNote
            Dim objDataSet As DataSet
            objListNotes.UdlFileName = gstrBackOfficeUDLName
            objListNotes.NoteType = Billing.clsNote.enNoteType.Credit
            objListNotes.TravelAgencyBranchId = gintTravelAgencyBranchID
            objDataSet = objListNotes.ListDeb(True)
            mintRowCount = objDataSet.Tables(0).Rows.Count - 1
            Me.grdListNotes.DataSource = objDataSet.Tables(0)
            objDataSet = Nothing
            objListNotes = Nothing
        End Sub 'Carga lista de Notas

        Private Sub dgrListNotes_DoubleClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles grdListNotes.DoubleClick
            tabDebitNotes.Visible = True
            mintNotesID = Me.grdListNotes.Item(Me.grdListNotes.CurrentCell.RowNumber, 0)
            mstrNoteN = Me.grdListNotes.Item(Me.grdListNotes.CurrentCell.RowNumber, 1)
            mDate = Me.grdListNotes.Item(Me.grdListNotes.CurrentCell.RowNumber, 3)
            mstrNameF = Me.grdListNotes.Item(Me.grdListNotes.CurrentCell.RowNumber, 5)
            mstrNameL = Me.grdListNotes.Item(Me.grdListNotes.CurrentCell.RowNumber, 6)
            mstrDocum = Me.grdListNotes.Item(Me.grdListNotes.CurrentCell.RowNumber, 7)
            mConcept = dsNoteCause.Tables(0).Rows(Me.grdListNotes.CurrentCell.RowNumber).Item("NoteCauseId")
            Me.tabDebitNotes.SelectedTab = Me.tabViewDetailDebit
            Call ClearDetailsNote()
            Call mLoadNotes()
        End Sub

        Private Sub ClearDetailsNote()
            txtNote.Text = ""
            txtName.Text = ""
            txtIdenti.Text = ""
            grdDetailNote.DataSource = Nothing
            grItems.Controls.Clear()
            grInvoice.DataSource = Nothing
        End Sub

        Private Sub mLoadNotes()
            Dim objNote As New Billing.clsNote
            objNote.UdlFileName = gstrBackOfficeUDLName
            objNote.NoteCause = mConcept
            objNote.Id = mintNotesID
            dsNote = objNote.LoadNoteNoDeposits
            grdDetailNote.DataSource = dsNote.Tables(0)
            grdDetailNote.TableStyles(0).MappingName = dsNote.Tables(0).TableName
            grdDetailNote.CaptionText = "Items Ingresados"
            grdDetailNote.TableStyles(0).GridColumnStyles(0).MappingName = "Concepto"
            '  grdDetailNote.TableStyles(0).GridColumnStyles().MappingName = "NoteDate"
            grdDetailNote.TableStyles(0).GridColumnStyles(1).MappingName = "NoteDate"
            grdDetailNote.TableStyles(0).GridColumnStyles(2).MappingName = "Valor"
            'grdDetailNote.TableStyles(0).GridColumnStyles(3).MappingName = "ValorIVA"
            'grdDetailNote.TableStyles(0).GridColumnStyles(4).MappingName = "Otros Impuestos"
            'grdDetailNote.TableStyles(0).GridColumnStyles(5).MappingName = "Valor Otros Imptos"
            lblNote.Visible = True
            lblCustom.Visible = True
            lblIdenti.Visible = True
            txtNote.Visible = True
            txtName.Visible = True
            txtIdenti.Visible = True
            txtNote.Text = mstrNoteN
            txtName.Text = mstrNameF & " " & mstrNameL
            txtIdenti.Text = mstrDocum
        End Sub

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                    Call gFirstitem(Me.grdListNotes)
                    Call EditItem()
                Case 1 'Anterior
                    Call gPrevItem(Me.grdListNotes)
                    Call EditItem()
                Case 2 'Siguiente
                    Call gNextItem(Me.grdListNotes, mintRowCount)
                    Call EditItem()
                Case 3 'Ultimo
                    Call gLastItem(Me.grdListNotes, mintRowCount)
                    Call EditItem()
                Case 4 ' Buscar
                    Call Search()
                Case 5 'Nuevo
                    Call NewItem()
                Case 6 'Editar
                    Call EditItem()
                    Me.tabDebitNotes.SelectedTab = Me.tabDetailDebit
                Case 7 'Grabar
                    Call SaveItem()
                Case 8 'Deshacer
                    Me.tabDebitNotes.SelectedTab = Me.tabListDetail
                    ''Me.tabListDetail.SelectedTab = Me.tabList
                Case 9 'Borrar
                    Call DeleteItem()
                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub

        Private Sub NewItem()

            'Me.tabListDetail.SelectedTab = Me.tabNotesCredit
            mintTotalConcepts = 0
            ConceptElectronic = 0
            cboOtherTaxes.Enabled = False
            cboIVA.Enabled = False
            txtValueIVA.Enabled = False
            txtValueOtherTaxes.Enabled = False
            Call ClearOtherNote()
            Me.tabDebitNotes.SelectedTab = Me.tabDetailDebit
        End Sub

        Private Sub EditItem()
            MessageBox.Show("Editaron")
            'Dim objfrmNoteDetail As M
            'objfrmNoteDetail = New frmSearchNote
            'grdDetailNote.DataSource = objfrmNoteDetail
            'grdDetailNote.TableStyles(0).MappingName = objfrmNoteDetail.dsDetailNote.Tables(0).TableName
            'grdDetailNote.TableStyles(0).GridColumnStyles(0).MappingName = "Concept"
            grdDetailNote.TableStyles(0).GridColumnStyles(0).MappingName = "Value"
        End Sub


        Private Sub Search()
            Dim objfrmLoadNote As frmSearchNoteDebit
            objfrmLoadNote = New frmSearchNoteDebit
            objfrmLoadNote.ShowDialog()
            If objfrmLoadNote.SearchOk = True Then
                grdListNotes.DataSource = objfrmLoadNote.dsNotes.Tables(0)
                grdListNotes.TableStyles(0).MappingName = objfrmLoadNote.dsNotes.Tables(0).TableName
                'grdListNotes.TableStyles(0).GridColumnStyles(0).MappingName = "Id"
                'grdListNotes.TableStyles(0).GridColumnStyles(1).MappingName = "NoteNumber"
                'grdListNotes.TableStyles(0).GridColumnStyles(2).MappingName = "Tipo"
                'grdListNotes.TableStyles(0).GridColumnStyles(3).MappingName = "NoteDate"
                'grdListNotes.TableStyles(0).GridColumnStyles(4).MappingName = "Value"
                'grdListNotes.TableStyles(0).GridColumnStyles(5).MappingName = "FirstName"
                'grdListNotes.TableStyles(0).GridColumnStyles(6).MappingName = "LastName"
                'grdListNotes.TableStyles(0).GridColumnStyles(7).MappingName = "DocumentNumber"
                'grdListNotes.TableStyles(0).GridColumnStyles(8).MappingName = "Name"
                'grdListNotes.TableStyles(0).GridColumnStyles(9).MappingName = "Coin"

                grdListNotes.TableStyles(0).GridColumnStyles(0).MappingName = "Id"
                grdListNotes.TableStyles(0).GridColumnStyles(1).MappingName = "NoteNumber"
                grdListNotes.TableStyles(0).GridColumnStyles(2).MappingName = "Tipo"
                grdListNotes.TableStyles(0).GridColumnStyles(3).MappingName = "NoteDate"
                grdListNotes.TableStyles(0).GridColumnStyles(4).MappingName = "Value"
                grdListNotes.TableStyles(0).GridColumnStyles(5).MappingName = "Nombres"
                grdListNotes.TableStyles(0).GridColumnStyles(6).MappingName = "Coin"
                grdListNotes.TableStyles(0).GridColumnStyles(7).MappingName = "Sucursal"
                grdListNotes.TableStyles(0).GridColumnStyles(8).MappingName = "IdSucursal"
                grdListNotes.TableStyles(0).GridColumnStyles(9).MappingName = "Name"
                grdListNotes.TableStyles(0).GridColumnStyles(10).MappingName = "IsElectronicBilling"
                grdListNotes.TableStyles(0).GridColumnStyles(11).MappingName = "prefix"
                'CJaramillo - Se indica si la nota es electronica
                grdListNotes.TableStyles(0).GridColumnStyles(12).MappingName = "NotaElectronica"
                dsNoteCause = objfrmLoadNote.dsNotes
                ''btnPrintNoteDb.Visible = True
            End If
            objfrmLoadNote = Nothing
        End Sub
        Private Sub SaveItem() 'Grabar nota en la base de datos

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

        Private Sub DeleteItem()
            Dim vResult As MsgBoxResult
            Dim electronicNote As Boolean = False
            If Me.grdListNotes.CurrentRowIndex = -1 Then
                MsgBox("No existe notas a anular", MsgBoxStyle.Critical, Me.Text)
                Exit Sub
            End If

            If ClosingContable(Me.grdListNotes.Item(Me.grdListNotes.CurrentRowIndex, 3)) = False Then
                MessageBox.Show("No se puede anular la nota hay cierre Contable",
                          "Tesorería", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            'CJAramillo - Se identifica se es o no una nota electronica para anular la nota
            electronicNote = Convert.ToBoolean(Me.grdListNotes.Item(Me.grdListNotes.CurrentCell.RowNumber, 12))
            If electronicNote Then
                MessageBox.Show("No es posible anular una nota fiscal", "Anulacion Notas Debito", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Exit Sub
            End If

            vResult = MsgBox("¿Desea confirmar la anulación de la nota débito?", MsgBoxStyle.YesNo, Me.Text)
            If vResult = MsgBoxResult.Yes Then

                Dim oNotes As Billing.clsNote
                oNotes = New Billing.clsNote
                oNotes.UdlFileName = gstrBackOfficeUDLName
                oNotes.Id = Me.grdListNotes.Item(Me.grdListNotes.CurrentRowIndex, 0)

                If oNotes.CancelDebitNote(gstrUsuario) Then

                    MsgBox("Nota debito anulada exitosamente")
                    oNotes.UdlFileName = gstrBackOfficeUDLName
                    oNotes.TravelAgencyBranchId = gintTravelAgencyBranchID
                    oNotes.NoteType = Billing.clsNote.enNoteType.Debit
                    oNotes.NumberNote = Me.grdListNotes.Item(Me.grdListNotes.CurrentRowIndex, 1)
                    dsNoteCause = oNotes.ListDeb(False)

                    grdListNotes.DataSource = dsNoteCause.Tables(0)
                    grdListNotes.TableStyles(0).MappingName = dsNoteCause.Tables(0).TableName

                    grdListNotes.TableStyles(0).GridColumnStyles(0).MappingName = "Id"
                    grdListNotes.TableStyles(0).GridColumnStyles(1).MappingName = "NoteNumber"
                    grdListNotes.TableStyles(0).GridColumnStyles(2).MappingName = "Tipo"
                    grdListNotes.TableStyles(0).GridColumnStyles(3).MappingName = "NoteDate"
                    grdListNotes.TableStyles(0).GridColumnStyles(4).MappingName = "Value"
                    grdListNotes.TableStyles(0).GridColumnStyles(5).MappingName = "Nombres"
                    grdListNotes.TableStyles(0).GridColumnStyles(6).MappingName = "Coin"
                    grdListNotes.TableStyles(0).GridColumnStyles(7).MappingName = "Sucursal"
                    grdListNotes.TableStyles(0).GridColumnStyles(8).MappingName = "IdSucursal"
                    grdListNotes.TableStyles(0).GridColumnStyles(9).MappingName = "Name"
                    'CJaramillo - Se indica si la nota es electronica
                    grdListNotes.TableStyles(0).GridColumnStyles(10).MappingName = "IsElectronicBilling"
                    grdListNotes.TableStyles(0).GridColumnStyles(11).MappingName = "prefix"
                    grdListNotes.TableStyles(0).GridColumnStyles(12).MappingName = "NotaElectronica"

                Else
                    MsgBox(oNotes.ErrorDescription)
                End If


            End If
        End Sub

        Private Function CreateDs() As DataSet
            Dim dtLoaditem As New DataTable
            dtLoaditem = dsNoteDetail.Tables.Add("Items")
            dtLoaditem.Columns.Add("Aerolinea", System.Type.GetType("System.String"))
            dtLoaditem.Columns.Add("Serie", System.Type.GetType("System.String"))
            dtLoaditem.Columns.Add("Numero", System.Type.GetType("System.String"))
            dtLoaditem.Columns.Add("Valor", System.Type.GetType("System.Decimal")) 'averiguar como dejarlo decimal
            'dtLoaditem.Columns.Add("Valor", System.Type.GetType("System.Int32"))
            dtLoaditem.Columns.Add("InvoiceDetailId", System.Type.GetType("System.Int32"))
            dtLoaditem.Columns.Add("FileDetailId", System.Type.GetType("System.Int32"))
            dtLoaditem.Columns.Add("CustomerId", System.Type.GetType("System.Int32"))
            dtLoaditem.Columns.Add("ConceptId", System.Type.GetType("System.Int32"))
            dtLoaditem.Columns.Add("SettlementId", System.Type.GetType("System.Int32"))
            dtLoaditem.Columns.Add("DebitCreditNoteId", System.Type.GetType("System.Int32"))
            dtLoaditem.Columns.Add("NoteCauseId", System.Type.GetType("System.Int32"))
            dtLoaditem.Columns.Add("ThirdpartyId", System.Type.GetType("System.Int32"))
            dtLoaditem.Columns.Add("Base", System.Type.GetType("System.Int32"))
            dtLoaditem.Columns.Add("TRM", System.Type.GetType("System.Int32"))
            dtLoaditem.Columns.Add("TaxId", System.Type.GetType("System.Int32"))
            dtLoaditem.Columns.Add("TaxValue", System.Type.GetType("System.Decimal"))
            dtLoaditem.Columns.Add("OtherTaxId", System.Type.GetType("System.Int32"))
            dtLoaditem.Columns.Add("OtherTaxValue", System.Type.GetType("System.Decimal"))
        End Function

        Private Sub LoadConceptsNote()
            Dim objConcepsNotes As New Billing.clsNote
            Dim objDataSet As DataSet
            objConcepsNotes.UdlFileName = gstrBackOfficeUDLName
            'objConcepsNotes.IsElectronic_EB = Integra_Base.GlobalVars.MblnhandledEB
            objConcepsNotes.NoteType = Billing.clsNote.enNoteType.Credit
            objConcepsNotes.TravelAgencyBranchId = gintTravelAgencyBranchID
            objDataSet = objConcepsNotes.LoadConcepsNdNc(AccountinDocId)
            mintRowCount = objDataSet.Tables(0).Rows.Count - 1
        End Sub 'Carga lista de Notas

        Private Function LoadTypesNote()
            Dim objNotes As New Billing.clsNote
            objNotes.UdlFileName = gstrBackOfficeUDLName
            'objNotes.IsElectronic_EB = Integra_Base.GlobalVars.MblnhandledEB
            dsOtherNotec = New DataSet
            dsOtherNotec.Tables.Add("OtherNotes")
            dsOtherNotec.Tables(0).Columns.Add("Tipo")
            dsOtherNotec.Tables(0).Columns.Add("Valor", System.Type.GetType("System.Decimal"))
            dsOtherNotec.Tables(0).Columns.Add("IVA")
            dsOtherNotec.Tables(0).Columns.Add("ValorIVA")
            dsOtherNotec.Tables(0).Columns.Add("Otros Impuestos")
            dsOtherNotec.Tables(0).Columns.Add("Valor Otros Imptos")


            Try
                dsLoadTypeNote = objNotes.LoadConcepsNdNc(AccountinDocId)
                RemoveHandler cmbTypeConceptNc.SelectedIndexChanged, AddressOf cmbTypeConceptNc_SelectedIndexChanged
                If dsLoadTypeNote.Tables(0).Rows.Count > 0 Then
                    cmbTypeConceptNc.DataSource = dsLoadTypeNote.Tables(0)
                    cmbTypeConceptNc.DisplayMember = "Description"
                    cmbTypeConceptNc.ValueMember = "ConceptId"
                End If
                AddHandler cmbTypeConceptNc.SelectedIndexChanged, AddressOf cmbTypeConceptNc_SelectedIndexChanged
            Catch ex As Exception
            End Try
            'Para que se dispare el evento
            Dim ev As Object

            If dsLoadTypeNote.Tables(0).Rows.Count > 0 Then
                cmbTypeConceptNc_SelectedIndexChanged(cmbTypeConceptNc, ev)
            End If

        End Function

        Private Function LoadConceptsNotes()
            Dim objNotes As New Billing.clsNote
            Dim drConcepts() As DataRow
            Dim drConcept As DataRow
            objNotes.UdlFileName = gstrBackOfficeUDLName
            Try
                drConcepts = dsLoadTypeNote.Tables(1).Select("ConceptID=" & cmbTypeConceptNc.SelectedValue)

                For Each drConcept In drConcepts
                    Dim lblConcepNote As New Label
                    lblConcepNote.Text = drConcept.Item("DescripSettlements") & ":"
                    lblConcepNote.Name = "lblConcepNote" & drConcept.Item("Id")
                    lblConcepNote.Location = New Point(m_LocationR.X, m_LocationR.Y)
                    lblConcepNote.Size = New Size(100, lblConcepNote.Height)
                    'picConceptNote.Controls.Add(lblConcepNote)
                    Dim txtConcepNote As New TextBox

                    txtConcepNote.Text = ""
                    txtConcepNote.Name = "txtValor"
                    'txtConcepNote.Tag = dsLoadTypeNote.Tables(1).Columns(5)
                    'txtConcepNote.Text = dsLoadTypeNote.Tables(1).Rows.Item("Sign")
                    txtConcepNote.Location = New Point(m_LocationR.X + 105, m_LocationR.Y)
                    txtConcepNote.Size = New Size(100, txtConcepNote.Height)
                    txtConcepNote.Tag = drConcept.Item("Id")
                    txtConcepNote.TextAlign = HorizontalAlignment.Right
                    'picConceptNote.Controls.Add(txtConcepNote)
                    'AddHandler txtConcepNote.Leave, AddressOf SumValues
                    m_LocationR.Y += lblConcepNote.Height + 5
                Next
                'txtValueRegis.Visible = True
                'txtValueRegis.Text = totalregistro
                btnAddIemO.Focus()
            Catch ex As Exception
                MessageBox.Show("Algo pasa No se pudo cargar datos del Tiquete " & ex.Message, "Reembolso tiquetes", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Function

        'Private Sub SumValues(ByVal sender As Object, ByVal e As System.EventArgs)
        '    Dim ValuesSum As Integer
        '    Dim valTxt As Object

        '    For Each valTxt In picConceptNote.Controls
        '        If TypeOf valTxt Is TextBox Then
        '            ValuesSum = ValuesSum + Val(valTxt.Text)
        '        End If

        '    Next
        '    txtValueRegis.Text = ValuesSum
        '    lblValuenote.Visible = True
        'End Sub

        Private Sub cmbTypeConceptNc_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmbTypeConceptNc.SelectedIndexChanged
            'picConceptNote.Controls.Clear()
            Me.txtValueRegis.Text = ""
            Me.txtValueIVA.Text = ""
            m_LocationR = New Point(5, 20)
            LoadConceptsNotes()

            'Adicion Oscar
            Dim signo As String
            Const SUPPLIERCONCEPTS_TABLE As Int16 = 2
            Dim drRows As DataRow()
            Dim drRowsSig As DataRow()
            intConceptId = cmbTypeConceptNc.SelectedValue
            drRows = dsLoadTypeNote.Tables(SUPPLIERCONCEPTS_TABLE).Select("ConceptId=" & intConceptId)
            drRowsSig = dsLoadTypeNote.Tables(0).Select("ConceptId=" & intConceptId)

            If drRowsSig.GetLength(0) > 0 Then
                signo = drRowsSig(0).Item("Sign")
                intSigno = signo & "1"
                mintIsConceptElectronic = IIf(Convert.ToBoolean(drRowsSig(0).Item("IsElectronic")), 1, 0)
                mintConceptElectronic = drRowsSig(0).Item("ConceptElectronic")
            End If


            If mintTotalConcepts > 0 Then

                If mintIsConceptElectronic = 0 And ConceptElectronic = 0 Then
                    txtValueRegis.Enabled = True
                Else
                    If mintConceptElectronic = ConceptElectronic Then
                        txtValueRegis.Enabled = True
                    Else
                        txtValueRegis.Enabled = False
                        MessageBox.Show("Todos los conceptos de la nota deben tener el mismo concepto electronico.  Por favor verifique su configuracion", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End If
                End If
            End If
            If drRows.GetLength(0) > 0 Then

                Select Case drRows(0).Item("ThirdPartyTypeID")
                    Case 1
                        txtSupplierDoc.Text = ""
                        txtSupplierName.Text = ""
                        txtSupplierDoc.Enabled = False
                        txtSupplierName.Enabled = False
                        cmdSearchSupplier.Enabled = False
                        'strTexto = "Clientes"
                        INTDATO = 1
                    Case 2
                        strTexto = "Proveedores"
                        INTDATO = 2
                    Case 3
                        strTexto = "Tiqueteadores"
                        INTDATO = 3
                    Case 4
                        strTexto = "Vendedores"
                        INTDATO = 4
                    Case 5
                        strTexto = "Empleados Administrativos"
                        INTDATO = 5
                End Select
                If INTDATO <> 1 Then
                    txtSupplierDoc.Text = ""
                    txtSupplierName.Text = ""
                    txtSupplierDoc.Enabled = True
                    txtSupplierName.Enabled = True
                    cmdSearchSupplier.Enabled = True
                End If
            Else
                txtSupplierDoc.Text = ""
                txtSupplierName.Text = ""
                txtSupplierDoc.Enabled = False
                txtSupplierName.Enabled = False
                cmdSearchSupplier.Enabled = False
            End If
            ''''

            'If drRows.GetLength(0) > 0 Then
            '  txtSupplierDoc.Text = ""
            '  txtSupplierName.Text = ""
            '  txtSupplierDoc.Enabled = True
            '  txtSupplierName.Enabled = True
            '  cmdSearchSupplier.Enabled = True
            'Else
            '  txtSupplierDoc.Text = ""
            '  txtSupplierName.Text = ""
            '  txtSupplierDoc.Enabled = False
            '  txtSupplierName.Enabled = False
            '  cmdSearchSupplier.Enabled = False
            'End If


            ''dsNote.Tables(0).Rows(grdDetailNote.CurrentCell.RowNumber).Item("ConceptId")

            'Fin Oscar
            LoadBaseAccounts()
        End Sub

        Private Sub LoadBaseAccounts()
            Dim dsState As DataSet
            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            Dim objparam1 As SqlClient.SqlParameter

            Dim Consultadb As Int16

            Consultadb = 0
            objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
            objParameters = New Collection

            AddParameter("@ConceptId", DbType.Int16, intConceptId, ParameterDirection.Input)
            AddParameter("@Consultadb", DbType.Int16, Consultadb, ParameterDirection.InputOutput)

            objDatabase.SPName = "SP_LOAD_ACCOUNT_BASE_DB"


            If objDatabase.ExecuteSP(objParameters) Then
                Consultadb = objParameters.Item(2).Value

                If Consultadb > 0 Then  ''Pide Base
                    lblBase.Visible = True
                    txtBase.Visible = True
                Else '' No Pide Base
                    lblBase.Visible = False
                    txtBase.Visible = False
                End If
            Else
                Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            End If
        End Sub

        Private Sub LoadCoins()
            Dim objDb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
            Dim drCoin As SqlClient.SqlDataReader
            Dim i As Integer

            objDb.UDLFile = System.Environment.SystemDirectory & "/databasesConnections/" & gstrBackOfficeUDLName
            objDb.SPName = "sp_list_Coins"
            objDb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataReader
            Try
                If objDb.ExecuteSP() Then
                    drCoin = objDb.SqlDataReader
                    Do While drCoin.Read
                        cboCoin.Items.Add(drCoin("IATACODE"))
                        ReDim Preserve LocalCoin(i)
                        LocalCoin(i) = drCoin("islocal")
                        i += 1
                    Loop
                    objDb = Nothing

                    '        cboCoin.SelectedIndex = 0
                    For i = 0 To LocalCoin.GetUpperBound(0)
                        If LocalCoin(i) = True Then
                            cboCoin.SelectedIndex = i
                        End If
                    Next
                Else
                    MessageBox.Show("Imposible Traer listado de Monedas", "Listado Monedas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
            Catch ex As Exception
                MessageBox.Show("Imposible Traer listado de Monedas", "Listado Monedas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try
        End Sub

        Private Sub txtIdentification_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtIdentification.Leave
            Dim objCustomer As Customer.clsCustomer
            objCustomer = New Customer.clsCustomer
            If Len(txtIdentification.Text) > 2 Then
                Try
                    With objCustomer
                        .UdlFileName = gstrBackOfficeUDLName
                        .ThirdParty.TravelAgencyBranchID = gintTravelAgencyBranchID
                        .ThirdParty.DocumentNumber = txtIdentification.Text
                        .ThirdParty.FirstName = "%"
                        .ThirdParty.LastName = "%"
                        .Load()
                        lblNameCustomer.Text = .ThirdParty.FirstName + " " + .ThirdParty.LastName
                        lblNameCustomer.Tag = objCustomer.ID()
                    End With
                Catch ex As Exception
                    'ClearCustomerBoxes()
                    MessageBox.Show("Cliente no encontrado", "Otras Notas Crédito", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                End Try
            End If
        End Sub
        Private Sub btnCustomerSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCustomerSearch.Click

            Dim objCustomer As New Customer.clsCustomer
            Dim ofrmSearch As New frmCustomerSearch
            ofrmSearch.ThirdPartyTypeID = 1
            ofrmSearch.ShowDialog()
            If ofrmSearch.OK Then
                objCustomer = ofrmSearch.Customer
                'lblNameCustomer.Text = ofrmSearch.ThirdPartyName
                'txtIdentification.Text = objCustomer.ThirdParty.DocumentNumber
                'lblNameCustomer.Tag = ofrmSearch.CustomerID
                'CJaramillo [EB]
                Dim message As String = ""
                If Not objCustomer.ValidateCustomer(objCustomer.ThirdPartyID, message) Then
                    MessageBox.Show(message, "Notas Debito", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    ClearOtherNote()
                    clearCustomer()
                    objCustomer = Nothing
                Else
                    lblNameCustomer.Text = ofrmSearch.ThirdPartyName
                    txtIdentification.Text = objCustomer.ThirdParty.DocumentNumber
                    lblNameCustomer.Tag = ofrmSearch.CustomerID
                End If
            End If
            ofrmSearch = Nothing
        End Sub

        Public Function clearCustomer()
            lblNameCustomer.Text = ""
            txtIdentification.Text = ""
            lblNameCustomer.Tag = 0
        End Function

        Private Sub btnAddIemO_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        End Sub

        Private Function LoadOtherNote()
            Dim ds As New DataSet
            dtgrOthernote.DataSource = dsOtherNotec.Tables(0)
            dtgrOthernote.TableStyles(0).MappingName = dsOtherNotec.Tables(0).TableName
            dtgrOthernote.TableStyles(0).GridColumnStyles(0).MappingName = "Tipo"
            dtgrOthernote.TableStyles(0).GridColumnStyles(1).MappingName = "Valor"
            dtgrOthernote.TableStyles(0).GridColumnStyles(2).MappingName = "IVA"
            dtgrOthernote.TableStyles(0).GridColumnStyles(3).MappingName = "ValorIVA"
            dtgrOthernote.TableStyles(0).GridColumnStyles(4).MappingName = "Otros Impuestos"
            dtgrOthernote.TableStyles(0).GridColumnStyles(5).MappingName = "Valor Otros Imptos"
        End Function

        Private Function ClearOtherNote()
            'lblValuenote.Visible = False
            'txtValueRegis.Visible = False
            'picConceptNote.Controls.Clear()
            cmbTypeConceptNc.Text = ""
            txtValueRegis.Text = ""
            txtSupplierDoc.Text = ""
            txtSupplierDoc.Tag = 0
            txtSupplierName.Text = ""
            m_LocationR = New Point(5, 20)
            chkSinReferencia.Enabled = False
        End Function

        Private Sub btnCancelO_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancelO.Click
            Dim frm As Form
            If (isCancelNC) Then
                frm = Me.FindForm()
                frm.DialogResult = DialogResult.Cancel
                frm.Close()
                frm.Dispose()
            End If
        End Sub

        Private Sub btnAddIemO_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAddIemO.Click
            Dim ValueRegis As Decimal



            If CDec(txtValueRegis.Text) < 0 Then
                MessageBox.Show("El valor no pueder ser Negativo. Por favor Verifique" & vbNewLine &
                " ", "Otras Notas Débito", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Exit Sub
            End If

            If txtSupplierDoc.Enabled Then
                If txtSupplierDoc.Tag = 0 Then
                    MessageBox.Show("Debe seleccionar un proveedor" & vbNewLine &
                    "El concepto seleccionado requiere datos del proveedor para su contabilizacion", "Otras Notas Crédito", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    Exit Sub
                End If
            End If


            If txtValueRegis.Text = "" Then
                MessageBox.Show("No hay datos para agregar", "Otras Notas Crédito", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Else
                If txtIdentification.Text = "" Or cboCoin.Text = "" Then
                    MessageBox.Show("Falta incluir dato de Moneda o Código de Cliente", "Otras Notas Crédito", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Else
                    If txtValueRegis.Text = 0 Then
                        MessageBox.Show("Falta incluir Valores", "Otras Notas Crédito", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    Else

                        Dim drNoteC As DataRow
                        drNoteC = dsOtherNotec.Tables("OtherNotes").NewRow
                        drNoteC.Item("Tipo") = cmbTypeConceptNc.Text
                        drNoteC.Item("Valor") = Format(CDec(txtValueRegis.Text * intSigno), "###,###,###.00")
                        If chkIVA.Checked Then
                            drNoteC.Item("IVA") = cboIVA.Text
                            drNoteC.Item("ValorIVA") = Format(CDec(txtValueIVA.Text * intSigno), "###,###,###.00")
                        Else
                            drNoteC.Item("IVA") = ""
                            drNoteC.Item("ValorIVA") = ""

                        End If

                        If chkOtherTaxes.Checked Then
                            drNoteC.Item("Otros Impuestos") = cboOtherTaxes.Text
                            drNoteC.Item("Valor Otros Imptos") = Format(CDec(txtValueOtherTaxes.Text * intSigno), "###,###,###.00")
                        Else
                            drNoteC.Item("Otros Impuestos") = ""
                            drNoteC.Item("Valor Otros Imptos") = ""

                        End If

                        dsOtherNotec.Tables("OtherNotes").Rows.Add(drNoteC)
                        lblValueNoteTo.Visible = True
                        txtValueNotaTo.Visible = True
                        If chkIVA.Checked Then
                            ValueRegis = (txtValueRegis.Text * intSigno) + (txtValueIVA.Text * intSigno)
                        Else
                            ValueRegis = (txtValueRegis.Text * intSigno)
                        End If

                        If chkOtherTaxes.Checked Then
                            ValueRegis = ValueRegis + (txtValueOtherTaxes.Text * intSigno)
                        Else
                            ValueRegis = ValueRegis
                        End If

                        TotalNoteO = TotalNoteO + ValueRegis
                        'txtValueNotaTo.Text = TotalNoteO
                        txtValueNotaTo.Text = Format(TotalNoteO, "###,###,###.00") 'Modificacion rfa

                        ' Se deshabilita encabezado de nota
                        txtIdentification.Enabled = False
                        btnCustomerSearch.Enabled = False
                        cboCoin.Enabled = False
                        dtpDateNote.Enabled = False
                        '
                        btnSaveOtherNoteC.Enabled = True
                        btnCancelNote.Enabled = True

                        If Len(Trim(txtBase.Text)) <> 0 Then
                            ValueBase = txtBase.Text * intSigno
                        Else
                            ValueBase = 0
                        End If
                        If ValueBase > 0 Then
                            txtBase.Text = Format(ValueBase, "###,###,###.00")
                        End If

                        'Me.cmbDestinoO.SelectedIndex = "0"
                        'Me.cmbDestinoO.DisplayMember = "0"
                        Call SaveNoteDetail()
                        Call LoadOtherNote()
                        Call ClearOtherNote()
                        ConceptElectronic = mintConceptElectronic
                        mintTotalConcepts = mintTotalConcepts + 1

                        If mintIsConceptElectronic = 1 Then
                            chkSinReferencia.Enabled = True
                        End If
                    End If

                End If
            End If
        End Sub

        Private Function SaveNoteDetail()
            Dim drSettlements() As DataRow
            Dim drSettlement As DataRow
            Dim valTar As Object
            drSettlements = dsLoadTypeNote.Tables(1).Select("ConceptID=" & cmbTypeConceptNc.SelectedValue)

            Dim drNote As DataRow
            drNote = dsNoteDetail.Tables(0).NewRow
            drNote.Item("Valor") = CDec(txtValueRegis.Text) * intSigno
            drNote.Item("DebitCreditNoteId") = 0
            drNote.Item("NoteCauseId") = 5
            drNote.Item("ConceptId") = cmbTypeConceptNc.SelectedValue
            drNote.Item("SettlementId") = 0
            If chkIVA.Checked = False Then
                drNote.Item("TaxId") = 0
                drNote.Item("TaxValue") = 0
            Else
                drNote.Item("TaxId") = cboIVA.SelectedValue
                drNote.Item("TaxValue") = Convert.ToDecimal(txtValueIVA.Text)
            End If

            If chkOtherTaxes.Checked = False Then
                drNote.Item("OtherTaxId") = 0
                drNote.Item("OtherTaxValue") = 0
            Else
                drNote.Item("OtherTaxId") = cboOtherTaxes.SelectedValue
                drNote.Item("OtherTaxValue") = Convert.ToDecimal(txtValueOtherTaxes.Text)
            End If

            If txtSupplierDoc.Enabled Then
                drNote.Item("ThirdPartyId") = txtSupplierDoc.Tag
            End If
            drNote.Item("Base") = ValueBase

            dsNoteDetail.Tables("Items").Rows.Add(drNote)
            'End If

            'Next
        End Function

        Private Sub btnCancelNote_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancelNote.Click
            Dim frm As Form

            If (isCancelNC) Then
                frm = Me.FindForm()
                frm.DialogResult = DialogResult.Cancel
                frm.Close()
                frm.Dispose()
            Else
                Me.Finalize()
            End If

        End Sub

        Private Sub btnSaveOtherNoteC_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSaveOtherNoteC.Click
            Dim frmDoc As frmAfectaFacturas2
            Dim frm As Form
            Dim frmDebitInfo As frmDebitInfo

            'CJaramillo [EB] 18/01/2019 Se incluye validacion para la tasa de cambio
            If CDec(Me.txtTasa.Text) = 0.0 Then
                MessageBox.Show("Debe digitar la TRM.", "Notas Debito", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                If (isCancelNC) Then

                    'CJAramillo [EB] Se remueve el test de conexion debido a que se realiza al momento de guardar la nota
                    'If (testConnectionWS() AndAlso ValidateValuesNotes(ncValue, txtValueNotaTo.Text)) Then
                    If (ValidateValuesNotes(ncValue, txtValueNotaTo.Text)) Then


                        frmDebitInfo = New frmDebitInfo
                        frmDebitInfo.NameCustom1 = lblNameCustomer.Text
                        frmDebitInfo.ValNote1 = txtValueNotaTo.Text
                        frmDebitInfo.IdnoteCredit = idCreditNote
                        frmDebitInfo.IdTypeEB = mintConceptElectronic

                        frmDebitInfo.IsElectronic = IIf(ConceptElectronic = 0, 0, 1)
                        frmDebitInfo.NoteValue = CDec(TotalNoteO)
                        frmDebitInfo.Customerid = lblNameCustomer.Tag
                        frmDebitInfo.DateNote = dtpDateNote.Value
                        frmDebitInfo.CoinIata = cboCoin.Text
                        frmDebitInfo.Base = ValueBase
                        frmDebitInfo.TRM = txtTasa.Text
                        frmDebitInfo.Ticket = dsNoteDetail.Tables("Items")



                        If chkSinReferencia.Checked And frmDebitInfo.IsElectronic = 1 Then

                            If (frmDebitInfo.CountTableInvoice() >= 0 And ConceptElectronic <> 0 And frmDebitInfo.IsElectronic = 1) Then
                                frmDebitInfo.Show()
                                RaiseEvent Desechar(Me.tagID)
                                Me.Dispose()
                                frmDebitInfo.SinReferencia = True
                            End If
                            'frmDoc.IsElectronic = 1



                        ElseIf (frmDebitInfo.CountTableInvoice() > 0 And ConceptElectronic <> 0) Or alkosto Or ConceptElectronic = 0 Then
                            frmDebitInfo.Show()
                            RaiseEvent Desechar(Me.tagID)
                            Me.Dispose()
                        Else
                            frmDebitInfo.Hide()
                            frmDebitInfo.Dispose()
                            MessageBox.Show("El usuario no posee facturas fiscales para generar la nota.", "Notas Credito", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        End If



                        'frmDebitInfo.ShowDialog()
                        If (frmDebitInfo.DialogResult = DialogResult.OK) Then
                            MsgBox("Nota débito generada con éxito. Nro: " + frmDebitInfo.NumbernoteDB, MsgBoxStyle.Information)
                            frm = Me.FindForm()
                            frm.DialogResult = DialogResult.OK
                            frm.Close()
                            frm.Dispose()
                        ElseIf (frmDebitInfo.DialogResult = DialogResult.Cancel) Then
                            Exit Sub
                        End If
                    Else
                        Exit Sub
                    End If

                Else

                    frmDoc = New frmAfectaFacturas2
                    frmDoc.blnFactura = True


                    'frmDoc.Destino = Me.cmbDestinoO.SelectedIndex
                    frmDoc.NoteValue = CDec(TotalNoteO) ' Estaba Val(TotalNoteO) 
                    frmDoc.NoteCause = 5
                    frmDoc.IdTypeEB = mintConceptElectronic
                    frmDoc.Customerid = lblNameCustomer.Tag
                    frmDoc.NameCustomer = lblNameCustomer.Text
                    frmDoc.DateNote = dtpDateNote.Value
                    frmDoc.CoinIata = cboCoin.Text
                    frmDoc.ConceptId = 0
                    frmDoc.SettlementId = 0
                    frmDoc.IsElectronic = IIf(ConceptElectronic = 0, 0, 1)

                    frmDoc.Ticket = dsNoteDetail.Tables("Items")
                    frmDoc.Base = ValueBase
                    frmDoc.TRM = txtTasa.Text
                    frmDoc.EnableOnlyPdf = True
                    '[-Pendiente] revision de si solo aparecen facturas electronicas, solucionado
                    'frmDoc.LoadDoc()
                    frmDoc.LoadDoc(IIf((ConceptElectronic = 0), False, IIf((alkosto), False, True)))
                    'frmDoc.MdiParent = Me.MdiParent
                    'frmDoc.Show()
                    'CJAramillo [EB] 18/01/2018 
                    frmDoc.OneBilling = IIf((ConceptElectronic = 0), False, IIf((alkosto), False, True))

                    If (frmDoc.CountTableInvoice() > 0 And ConceptElectronic <> 0) Or alkosto Or ConceptElectronic = 0 Then
                        frmDoc.SinReferencia = True
                        frmDoc.Show()
                        RaiseEvent Desechar(Me.tagID)
                        Me.Dispose()
                    Else
                        frmDoc.Hide()
                        frmDoc.Dispose()
                        MessageBox.Show("El usuario no posee facturas fiscales para generar la nota.", "Notas Debito", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    End If


                End If
            End If
            'RaiseEvent Desechar(Me.tagID)
            'Me.Dispose()

            ''Me.Hide()
        End Sub

        Private Function testConnectionWS() As Boolean
            Dim testCon As Boolean = True
            Dim GetCufe As New ClientWS
            Dim urlCufe As String
            Try
                urlCufe = GetCufe.getUrlWS(2, True)
                GetCufe.testConnection(urlCufe, 2)
                Return testCon
            Catch ex As Exception
                testCon = False
                Return testCon
            End Try
        End Function

        Private Function ValidateValuesNotes(ncValue As String, ndValue As String) As Boolean
            Dim valNC As Decimal
            Dim valND As Decimal
            Dim res As Boolean
            If (Not (Decimal.TryParse(ncValue, valNC) And Decimal.TryParse(ndValue, valND)) OrElse valNC <> valND) Then
                MessageBox.Show("El valor total de la nota débito no coincide con el valor de la nota crédito a anular.")
                res = False
            Else
                res = True
            End If
            Return res
        End Function

        Private Sub grdDetailNote_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles grdDetailNote.Click
            Dim drItem As DataRow
            Dim drRows() As DataRow
            Dim idConcep As Integer
            Dim strAereo As String
            Dim strSerie As String
            Dim strNumbe As String
            Dim intFare As Decimal
            Dim txtTotal As Decimal

            grItems.Text = "CONCEPTOS INGRESADOS"
            grInvoice.CaptionText = " Documento(s)"
            idConcep = dsNote.Tables(0).Rows(grdDetailNote.CurrentCell.RowNumber).Item("ConceptId")
            drRows = dsNote.Tables(1).Select("ConceptId=" & idConcep)
            grItems.Controls.Clear()
            grInvoice.CaptionText = " Valor aplicado a Documento(s)"
            grInvoice.DataSource = dsNote.Tables(2)
            grInvoice.TableStyles(0).MappingName = dsNote.Tables(2).TableName
            grInvoice.TableStyles(0).GridColumnStyles(0).MappingName = "InvoiceNumber"
            grInvoice.TableStyles(0).GridColumnStyles(1).MappingName = "Value"
            Dim m_Location = New Point(15, 50)
            For Each drItem In drRows
                Dim lblItem As New Label
                lblItem.Text = drItem.Item("Description") & ":"
                lblItem.Name = "lblTax" & drItem.Item("Description")
                lblItem.Location = New Point(m_Location.X, m_Location.Y)
                lblItem.Size = New Size(105, lblItem.Height)
                grItems.Controls.Add(lblItem)

                Dim txtItem As New TextBox
                txtItem.Text = drItem.Item("Valor")
                txtItem.Text = Format(CDec(txtItem.Text), "###,###,###.00")

                txtItem.Name = "txtTax" & drItem.Item("Valor")
                txtItem.Location = New Point(m_Location.X + 105, m_Location.Y)
                txtItem.Size = New Size(100, txtItem.Height)
                txtItem.ReadOnly = True
                txtItem.TextAlign = HorizontalAlignment.Right
                grItems.Controls.Add(txtItem)
                m_Location.Y += txtItem.Height + 5

            Next
        End Sub


        Private Sub grdListNotes_Navigate(ByVal sender As System.Object, ByVal ne As System.Windows.Forms.NavigateEventArgs) Handles grdListNotes.Navigate

        End Sub

        Private Sub grdDetailNote_Navigate(ByVal sender As System.Object, ByVal ne As System.Windows.Forms.NavigateEventArgs) Handles grdDetailNote.Navigate

        End Sub

        Private Sub txtIdentification_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtIdentification.TextChanged

        End Sub

        Private Sub btImprimir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
            Dim IdNote As Integer
            If (Me.grdListNotes.CurrentCell.RowNumber) = Nothing Then
                MessageBox.Show("No se ha seleccionado ningun elemento de la Lista", "Impresión Notas Crédito", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Else
                IdNote = dsNoteCause.Tables(0).Rows(Me.grdListNotes.CurrentCell.RowNumber).Item("Id")
                PrintNote(IdNote, Montoletras)
            End If
        End Sub
        Private Function PrintNote(ByVal IdNote As Integer, ByVal MontoLetras As String)

            Dim rptReport As New Integra_Report.Integra_report.ReportDocument
            Dim oCrParam As New CrystalDecisions.Shared.ParameterField
            'application.LocalUserAppDataPath

            Try
                rptReport.Load((Directory.GetCurrentDirectory().ToString() & "\Reports") & "\Notes\NotesDebit.rpt")
                rptReport.Load((Directory.GetCurrentDirectory().ToString() & "\Reports") & "\Notes\NotesDebit.rpt")
                rptReport.SetParameterValue("NoteId", IdNote)
            Catch ex As Exception
                MessageBox.Show("Imposible Generar Reporte", "Impresión de Notas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try

            Dim objfrmReportView As frmReportView
            objfrmReportView = New frmReportView
            'objfrmReportView.MdiParent = Me.MdiParent
            objfrmReportView.Source = rptReport
            ''objfrmReportView.crvReportView.RefreshReport()
            objfrmReportView.EnableOnlyPdf = True
            objfrmReportView.Show()
            ' 'objfrmReportView.crvReportView.RefreshReport()
            'objfrmReportView = Nothing
        End Function


        'Private Sub OtherNotesD_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        '    gTlbRestoreToolBarState(Me.Name)
        'End Sub

        Private Sub OtherNotesD_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Leave
            gTlbSaveToolBarState(Me.Name)
        End Sub

        Private Sub cboCoin_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboCoin.SelectedIndexChanged

        End Sub

        Private Sub btnPrintNoteDb_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPrintNoteDb.Click
            'Dim IdNote As Integer
            'Dim otConcep As String
            'Dim Montol As Decimal
            'Dim strCoin As String

            'If IsNothing(Me.grdListNotes.CurrentCell.RowNumber) Then
            '    MessageBox.Show("No se ha seleccionado ningun elemento de la Lista", "Impresión Notas Crédito", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            'Else
            '    IdNote = dsNoteCause.Tables(0).Rows(Me.grdListNotes.CurrentCell.RowNumber).Item("Id")
            '    otConcep = dsNoteCause.Tables(0).Rows(Me.grdListNotes.CurrentCell.RowNumber).Item("Tipo")
            '    Montol = dsNoteCause.Tables(0).Rows(Me.grdListNotes.CurrentCell.RowNumber).Item("Value")
            '    strCoin = dsNoteCause.Tables(0).Rows(Me.grdListNotes.CurrentCell.RowNumber).Item("Coin")

            '    'Montoletras = WrittenAmount(Montol)

            '    Montoletras = ValorLetras(Montol, strCoin)
            '    PrintNote(IdNote, otConcep, Montoletras)


            'End If

            Dim enResult As Windows.Forms.DialogResult
            Dim ofrmPrintRC As FrmPrintNotes
            Dim RCId As Integer
            Dim RCNumber As String
            Dim dr() As DataRow
            Dim DocId As Integer
            Dim decMonto As Decimal
            Dim strIataCoin As String
            Dim dsRC As DataSet
            Dim InitNote As String
            Dim FinalNote As String
            Dim otConcep As String
            Dim IdNote As Integer
            Dim ImpOrg As Boolean
            Dim intNroNoteI As String
            Dim IdSucu As Integer
            Dim prefix As String

            ImpOrg = Me.chkOriginal.CheckState

            If grdListNotes.VisibleRowCount > 0 Then

                enResult = MessageBox.Show("Desea imprimir un rango de Notas dédito?" & vbNewLine &
                   "En caso contrario se imprimira la nota débito actual", "Impresión Notas débito", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

                IdNote = dsNoteCause.Tables(0).Rows(Me.grdListNotes.CurrentCell.RowNumber).Item("Id")
                prefix = dsNoteCause.Tables(0).Rows(Me.grdListNotes.CurrentCell.RowNumber).Item("prefix")
                If enResult = DialogResult.Yes Then 'Rango de Datos
                    ofrmPrintRC = New FrmPrintNotes
                    ofrmPrintRC.RangoAg = True
                    ofrmPrintRC.ShowDialog()
                    If ofrmPrintRC.Ok Then
                        PrintNote(ofrmPrintRC.InitialNumber, ofrmPrintRC.EndNumber, otConcep, ImpOrg, ofrmPrintRC.intTravelAgencyBranchID, Trim(ofrmPrintRC.Prefix))
                        'PrintReport(ofrmPrintRC.InitialNumber, ofrmPrintRC.EndNumber)
                        'PrintInvoice(ofrmPrintInvoice.InitialNumber, ofrmPrintInvoice.EndNumber, _
                        'ofrmPrintInvoice.Report, ofrmPrintInvoice.cboInvoiceFormat.SelectedValue, ofrmPrintInvoice.strSp)

                    End If

                Else 'Recibo Especifico

                    If Not IsNothing(grdListNotes.CurrentCell) Then
                        RCNumber = grdListNotes.Item(grdListNotes.CurrentCell.RowNumber, 0)
                        intNroNoteI = grdListNotes.Item(grdListNotes.CurrentCell.RowNumber, 1)
                        ofrmPrintRC = New FrmPrintNotes
                        ofrmPrintRC.RangoAg = False

                        With ofrmPrintRC
                            .InitialNumber = intNroNoteI
                            .txtFromNumber.ReadOnly = True
                            .EndNumber = intNroNoteI
                            .txttoNumber.ReadOnly = True
                            .Prefix = dsNoteCause.Tables(0).Rows(Me.grdListNotes.CurrentCell.RowNumber).Item("prefix")
                            .TextPrefix.Text = dsNoteCause.Tables(0).Rows(Me.grdListNotes.CurrentCell.RowNumber).Item("prefix")
                            .TextPrefix.ReadOnly = True
                            .CheckWithoutPrefix.Enabled = False
                        End With


                        ofrmPrintRC.Refresh()
                        ofrmPrintRC.ShowDialog()

                        If ofrmPrintRC.Ok Then
                            IdSucu = grdListNotes.Item(grdListNotes.CurrentCell.RowNumber, 8)
                            InitNote = ofrmPrintRC.InitialNumber
                            FinalNote = ofrmPrintRC.EndNumber
                            otConcep = dsNoteCause.Tables(0).Rows(Me.grdListNotes.CurrentCell.RowNumber).Item("Tipo")
                            PrintNote(InitNote, FinalNote, otConcep, ImpOrg, IdSucu, "' '")

                        End If

                    Else

                        MessageBox.Show("No se encontro la nota seleccionada", "Impresion de notas", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)

                    End If

                End If

            End If



        End Sub

        Private Function PrintNote(ByVal InitNote As String, ByVal FinalNote As String, ByVal otConcep As String, ByVal bOriginal As Boolean, ByVal IdAgency As Integer, ByVal prefix As String)
            '' es la misma  
            Dim rptReport As New Integra_Report.Integra_report.ReportDocument
            Dim oCrParam As New CrystalDecisions.Shared.ParameterField
            Dim MyTable As CrystalDecisions.CrystalReports.Engine.Table
            Dim myLogin As CrystalDecisions.Shared.TableLogOnInfo
            Dim objDatabase2 As New DataBaseCompV2.clsDbOperation
            Dim oNotesToQR As New Billing.clsNote
            oNotesToQR.UdlFileName = gstrBackOfficeUDLName
            oNotesToQR.createQRtoprint(IIf(Not prefix.Equals("' '"), prefix, "") + InitNote, IIf(Not prefix.Equals("' '"), prefix, "") + FinalNote, IdAgency)
            'application.LocalUserAppDataPath

            Try
                rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Notes\OtherNotesD.rpt")
                rptReport.SetParameterValue("NotaInicial", InitNote)
                rptReport.SetParameterValue("NotaFinal", FinalNote)
                rptReport.SetParameterValue("BranchID", IdAgency)
                'epiraneque Control impresión nota débito original o copia 14/09/2006
                rptReport.SetParameterValue("Original", bOriginal)
                rptReport.SetParameterValue("Manual", Me.impManual)
                rptReport.SetParameterValue("picturePath", Directory.GetCurrentDirectory().ToString() & "\CodeQR\CodeQR")
                rptReport.SetParameterValue("prefix", prefix)

                For Each MyTable In rptReport.Database.Tables
                    myLogin = MyTable.LogOnInfo
                    myLogin.ConnectionInfo.Password = gstrDBPassword
                    myLogin.ConnectionInfo.UserID = gstrDBUser
                    MyTable.ApplyLogOnInfo(myLogin)
                Next

            Catch ex As Exception
                MessageBox.Show("Imposible Generar Reporte", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try

            PrintDocument(rptReport)
            objDatabase2 = New DataBaseCompV2.clsDbOperation
            objDatabase2.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase2.SPName = "SP_InsertPrintND"
            objDatabase2.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
            objParameters = New Collection

            AddParameter("@NoteIni", DbType.String, InitNote, ParameterDirection.Input)
            AddParameter("@NoteFin", DbType.String, FinalNote, ParameterDirection.Input)

            If objDatabase2.ExecuteSP(objParameters) Then
                objDatabase2 = Nothing
            Else
                MsgBox("Error " &
                       objDatabase2.ErrorNumber.ToString &
                       objDatabase2.ErrorDescription)
            End If
        End Function
        '   
        ' Function PrintDocument
        ' Obj: Obtener la vista preliminar del reporte a imprimir 
        ' report: Reporte a imprimir
        '
        Private Function PrintDocument(ByVal Report As Integra_Report.Integra_report.ReportDocument)
            Dim PaperDefault As New PrintDocument
            Dim NamePaper As String
            Me.PrintViewer.ParameterFieldInfo = Report.ParameterFields
            Me.PrintViewer.ReportSource = Report
            Me.PrintViewer.DisplayToolbar = True
            Me.PrintViewer.DisplayToolbar = True
            Me.tabDebitNotes.SelectedTab = Me.TabPrint
            'Me.Refresh()


        End Function

        Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
            Dim PaperDefault As New PrintDocument
            Dim NamePaper As String
            Me.PrintDocument(Me.PrintViewer.ReportSource, PaperDefault.PrinterSettings.DefaultPageSettings.PaperSize.PaperName)
        End Sub
        '   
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
            'Print.End_.Value = report.FormatEngine.GetLastPageNumber(New CrystalDecisions.Shared.ReportPageRequestContext) - 1
            Print.End_.Value = 1
            Print.ShowDialog()

            If Print.Ok Then
                If NamePaper = Print.PaperDefault Then
                    report.PrintOptions.PrinterName = Print.PrintDefault
                    report.PrintToPrinter(Print.copias.Value, Print.Coll.Checked, Print.Init.Value, Print.End_.Value)
                Else
                    If MsgBox("No existe el papel definido para impresión, o este no esta como defecto " &
                        Chr(13) & "Puede que la impresion no coincida con el formato, Realmente desea imprimir al factura?", MsgBoxStyle.YesNo, "Papel No definido") = MsgBoxResult.Yes Then
                        report.PrintOptions.PrinterName = Print.PrintDefault
                        report.PrintToPrinter(Print.copias.Value, Print.Coll.Checked, Print.Init.Value, Print.End_.Value)
                    End If

                End If


            End If

        End Function
        '   
        ' Function GetPrint
        ' Obj: Obtener la impresora predeterminada en el SO 
        '

        Private Function GetPrint() As String
            Dim pd As New PrintDocument
            Return pd.PrinterSettings.PrinterName
        End Function


        Private Sub grdListNotes_ParentChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles grdListNotes.ParentChanged

        End Sub

        Private Sub txtValueRegis_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtValueRegis.TextChanged

        End Sub

        Private Sub txtValueRegis_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtValueRegis.LostFocus
            txtValueRegis.Text = Format(Val(txtValueRegis.Text), "###,###,###.00") 'Modificacion rfa
        End Sub

        Private Sub txtValueNotaTo_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtValueNotaTo.TextChanged

        End Sub

        Private Sub txtValueRegis_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtValueRegis.KeyPress
            Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
            KeyAscii = CShort(gSingleNumbers(KeyAscii))
            If KeyAscii = 0 Then
                e.Handled = True
            End If
        End Sub

        Private Sub txtSupplierDoc_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSupplierDoc.TextChanged

        End Sub

        Private Sub txtSupplierDoc_Invalidated(ByVal sender As Object, ByVal e As System.Windows.Forms.InvalidateEventArgs) Handles txtSupplierDoc.Invalidated

        End Sub

        Private Sub txtSupplierDoc_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSupplierDoc.LostFocus
            Dim objSupplier As New Suppliers.clsSuppliers
            Dim ds As DataSet
            Dim dr As DataRow
            Try
                With objSupplier
                    .UdlFileName = gstrBackOfficeUDLName
                    .ThirdParty.DocumentNumber = txtSupplierDoc.Text
                    .ThirdParty.TravelAgencyBranchID = gintTravelAgencyBranchID
                    .ThirdParty.FirstName = "%"
                    .ThirdParty.LastName = "%"

                    ds = .List
                    If ds.Tables(0).Rows.Count > 0 Then
                        dr = ds.Tables(0).Rows(0)
                        txtSupplierDoc.Tag = dr.Item("ThirdPartyID")
                        txtSupplierName.Text = dr.Item("FirstName") & " " & dr.Item("LastName")
                    Else
                        txtSupplierDoc.Tag = 0
                        txtSupplierName.Text = ""
                    End If

                End With

            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)

            Finally
                objSupplier = Nothing
            End Try

        End Sub

        Private Sub cmdSearchSupplier_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSearchSupplier.Click
            Dim objFormSerachCustomer As New frmCustomerSearch

            'objFormSerachCustomer.SearchName = "Proveedores"
            objFormSerachCustomer.ThirdPartyTypeID = 1
            'objFormSerachCustomer.LastName = False

            objFormSerachCustomer.ShowDialog()

            If objFormSerachCustomer.OK = True Then
                'txtSupplierDoc.Tag = objFormSerachCustomer.Supplier.ThirdPartyID
                'txtSupplierDoc.Text = objFormSerachCustomer.Supplier.ThirdParty.DocumentNumber
                'Me.txtSupplierName.Text = objFormSerachCustomer.ThirdPartyName

                txtSupplierDoc.Tag = objFormSerachCustomer.Customer.ThirdPartyID
                txtSupplierDoc.Text = objFormSerachCustomer.Customer.ThirdParty.DocumentNumber
                Me.txtSupplierName.Text = objFormSerachCustomer.ThirdPartyName

            Else
                txtSupplierDoc.Tag = 0
                txtSupplierDoc.Text = ""
                Me.txtSupplierName.Text = ""
            End If

            objFormSerachCustomer = Nothing
        End Sub

        Private Sub txtBase_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtBase.LostFocus
            txtBase.Text = Format(Val(txtBase.Text), "###,###,###.00")
        End Sub

        Private Sub Button1_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
            Dim PaperDefault As New PrintDocument
            Dim NamePaper As String
            Me.PrintDocument(Me.PrintViewer.ReportSource, PaperDefault.PrinterSettings.DefaultPageSettings.PaperSize.PaperName)
        End Sub

        Private Sub txtTasa_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtTasa.TextChanged

        End Sub

        Private Sub txtBase_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtBase.TextChanged

        End Sub

        Private Sub btnExportar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnExportar.Click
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
                MessageBox.Show("Imposible Exportar Reporte", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try

        End Sub
        Private Function LoadTaxesNote()
            Dim objNotes As New Billing.clsNote
            objNotes.UdlFileName = gstrBackOfficeUDLName
            Try
                dsLoadTaxesNote = objNotes.LoadTaxesNc()
                If dsLoadTaxesNote.Tables(0).Rows.Count > 0 Then
                    cboIVA.DataSource = dsLoadTaxesNote.Tables(0)
                    cboIVA.DisplayMember = "Name"
                    cboIVA.ValueMember = "Id"
                End If
            Catch ex As Exception
            End Try
        End Function
        Private Function LoadOtherTaxesNote()
            Dim objNotes As New Billing.clsNote
            objNotes.UdlFileName = gstrBackOfficeUDLName
            Try
                dsLoadTaxesNote = objNotes.LoadOtherTaxesNc()
                If dsLoadTaxesNote.Tables(0).Rows.Count > 0 Then
                    cboOtherTaxes.DataSource = dsLoadTaxesNote.Tables(0)
                    cboOtherTaxes.DisplayMember = "Name"
                    cboOtherTaxes.ValueMember = "Id"
                End If
            Catch ex As Exception
            End Try
        End Function

        Private Sub chkIVA_CheckedChanged(sender As Object, e As EventArgs) Handles chkIVA.CheckedChanged
            If chkIVA.Checked = True Then
                If cboIVA.Items.Count <= 0 Then
                    MessageBox.Show("No se cuenta con impuestos tpo IVA asociados a otros productos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    chkIVA.Checked = False
                    cboIVA.Enabled = False
                    txtValueIVA.Enabled = False

                Else
                    chkIVA.Checked = True
                    cboIVA.Enabled = True
                    txtValueIVA.Enabled = True
                End If
            Else

                chkIVA.Checked = False
                cboIVA.Enabled = False
                txtValueIVA.Enabled = False
            End If
        End Sub

        Private Sub chkOtherTaxes_CheckedChanged(sender As Object, e As EventArgs) Handles chkOtherTaxes.CheckedChanged
            If chkOtherTaxes.Checked = True Then
                If cboOtherTaxes.Items.Count <= 0 Then
                    MessageBox.Show("No se cuenta con impuestos tipo otros asociados a otros productos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    chkOtherTaxes.Checked = False
                    cboOtherTaxes.Enabled = False
                    txtValueOtherTaxes.Enabled = False

                Else
                    chkOtherTaxes.Checked = True
                    cboOtherTaxes.Enabled = True
                    txtValueOtherTaxes.Enabled = True
                End If
            Else

                chkOtherTaxes.Checked = False
                cboOtherTaxes.Enabled = False
                txtValueOtherTaxes.Enabled = False
            End If
        End Sub

        Private Sub txtValueIVA_lostfocus(sender As Object, e As EventArgs) Handles txtValueIVA.LostFocus
            txtValueIVA.Text = Format(CDec(txtValueIVA.Text), "###,###,###.00")
        End Sub

        Private Sub txtValueOtherTaxes_lostfocus(sender As Object, e As EventArgs) Handles txtValueOtherTaxes.LostFocus
            txtValueOtherTaxes.Text = Format(CDec(txtValueOtherTaxes.Text), "###,###,###.00")
        End Sub

        Private Sub txtTasa_lostfocus(sender As Object, e As EventArgs) Handles txtTasa.LostFocus
            txtTasa.Text = Format(CDec(txtTasa.Text), "###,###,###.00")
        End Sub

    End Class
End Namespace

