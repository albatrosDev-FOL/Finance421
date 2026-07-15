Imports DB_Component_V2
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Imports System
Imports System.Drawing.Printing
Imports System.Drawing
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.IO

Namespace Notes
    Public Class OtherNotesDPrint
        'Inherits System.Windows.Forms.Form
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
        Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents imgListToolBar As System.Windows.Forms.ImageList
        Friend WithEvents DataGridTableStyle2 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn5 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn4 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTableStyle3 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn16 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn15 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents cmbTypeConceptNc As System.Windows.Forms.ComboBox
        Friend WithEvents lblConcept As System.Windows.Forms.Label
        Friend WithEvents btnAddIemO As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents btnCancelO As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents GroupBox5 As System.Windows.Forms.GroupBox
        Friend WithEvents btnSaveOtherNoteC As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents dtgrOthernote As System.Windows.Forms.DataGrid
        Friend WithEvents txtValueNotaTo As System.Windows.Forms.TextBox
        Friend WithEvents lblValueNoteTo As System.Windows.Forms.Label
        Friend WithEvents btnCancelNote As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents txtValueRegis As System.Windows.Forms.TextBox
        Friend WithEvents txtSupplierDoc As System.Windows.Forms.TextBox
        Friend WithEvents cmdSearchSupplier As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtSupplierName As System.Windows.Forms.TextBox
        Friend WithEvents Label15 As System.Windows.Forms.Label
        Friend WithEvents lblBase As System.Windows.Forms.Label
        Friend WithEvents txtBase As System.Windows.Forms.TextBox
        Friend WithEvents lblCustomerCode As System.Windows.Forms.Label
        Friend WithEvents txtIdentification As System.Windows.Forms.TextBox
        Friend WithEvents btnCustomerSearch As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents dtpDateNote As System.Windows.Forms.DateTimePicker
        Friend WithEvents lblDateNoteB As System.Windows.Forms.Label
        Friend WithEvents lblCoin As System.Windows.Forms.Label
        Friend WithEvents lblNameCustomer As System.Windows.Forms.Label
        Friend WithEvents cboCoin As System.Windows.Forms.ComboBox
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents lblTasac As System.Windows.Forms.Label
        Friend WithEvents txtTasa As System.Windows.Forms.TextBox
        Friend WithEvents grdListNotes As System.Windows.Forms.DataGrid
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn13 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn12 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn17 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn14 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn11 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn10 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn9 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn8 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn7 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn6 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents btnPrintNoteDb As IntegraMenuUserC.uscIntegraBoton
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.components = New System.ComponentModel.Container()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(OtherNotesDPrint))
            Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
            Me.btnAddIemO = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.btnCancelO = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.btnSaveOtherNoteC = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.btnCancelNote = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.imgListToolBar = New System.Windows.Forms.ImageList(Me.components)
            Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTableStyle2 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn5 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTableStyle3 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn16 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn15 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.GroupBox2 = New System.Windows.Forms.GroupBox()
            Me.cmbTypeConceptNc = New System.Windows.Forms.ComboBox()
            Me.lblConcept = New IntegraMenuUserC.uscLabel()
            Me.GroupBox5 = New System.Windows.Forms.GroupBox()
            Me.dtgrOthernote = New System.Windows.Forms.DataGrid()
            Me.txtValueNotaTo = New System.Windows.Forms.TextBox()
            Me.lblValueNoteTo = New IntegraMenuUserC.uscLabel()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.txtValueRegis = New System.Windows.Forms.TextBox()
            Me.txtSupplierDoc = New System.Windows.Forms.TextBox()
            Me.cmdSearchSupplier = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.txtSupplierName = New System.Windows.Forms.TextBox()
            Me.Label15 = New IntegraMenuUserC.uscLabel()
            Me.lblBase = New IntegraMenuUserC.uscLabel()
            Me.txtBase = New System.Windows.Forms.TextBox()
            Me.lblCustomerCode = New IntegraMenuUserC.uscLabel()
            Me.txtIdentification = New System.Windows.Forms.TextBox()
            Me.btnCustomerSearch = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.dtpDateNote = New System.Windows.Forms.DateTimePicker()
            Me.lblDateNoteB = New IntegraMenuUserC.uscLabel()
            Me.lblCoin = New IntegraMenuUserC.uscLabel()
            Me.lblNameCustomer = New IntegraMenuUserC.uscLabel()
            Me.cboCoin = New System.Windows.Forms.ComboBox()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.lblTasac = New IntegraMenuUserC.uscLabel()
            Me.txtTasa = New System.Windows.Forms.TextBox()
            Me.grdListNotes = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn13 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn12 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn17 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn14 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn11 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn10 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn9 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn8 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn7 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn6 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.btnPrintNoteDb = New IntegraMenuUserC.uscIntegraBoton(True)
            CType(Me.dtgrOthernote, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.grdListNotes, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.SuspendLayout()
            '
            'lblTituloControl
            '
            'Me.lblTituloControl.Size = New System.Drawing.Size(897, 32)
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
            'btnAddIemO
            '
            Me.btnAddIemO.Location = New System.Drawing.Point(154, 178)
            Me.btnAddIemO.Name = "btnAddIemO"
            Me.btnAddIemO.Size = New System.Drawing.Size(64, 21)
            Me.btnAddIemO.TabIndex = 10
            Me.btnAddIemO.Text = "Adicionar"
            Me.ToolTip1.SetToolTip(Me.btnAddIemO, "Adiciona concepto a nota credito")
            '
            'btnCancelO
            '
            Me.btnCancelO.Location = New System.Drawing.Point(224, 178)
            Me.btnCancelO.Name = "btnCancelO"
            Me.btnCancelO.Size = New System.Drawing.Size(64, 21)
            Me.btnCancelO.TabIndex = 11
            Me.btnCancelO.Text = "Cancelar"
            Me.ToolTip1.SetToolTip(Me.btnCancelO, "Borra datos")
            '
            'btnSaveOtherNoteC
            '
            Me.btnSaveOtherNoteC.Location = New System.Drawing.Point(243, 163)
            Me.btnSaveOtherNoteC.Name = "btnSaveOtherNoteC"
            Me.btnSaveOtherNoteC.Size = New System.Drawing.Size(64, 21)
            Me.btnSaveOtherNoteC.TabIndex = 12
            Me.btnSaveOtherNoteC.Text = "Aceptar"
            Me.ToolTip1.SetToolTip(Me.btnSaveOtherNoteC, "Graba nota crédito")
            '
            'btnCancelNote
            '
            Me.btnCancelNote.Location = New System.Drawing.Point(313, 163)
            Me.btnCancelNote.Name = "btnCancelNote"
            Me.btnCancelNote.Size = New System.Drawing.Size(64, 21)
            Me.btnCancelNote.TabIndex = 13
            Me.btnCancelNote.Text = "Cancelar"
            Me.ToolTip1.SetToolTip(Me.btnCancelNote, "Cancela documento")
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
            'DataGridTextBoxColumn1
            '
            Me.DataGridTextBoxColumn1.Format = ""
            Me.DataGridTextBoxColumn1.FormatInfo = Nothing
            Me.DataGridTextBoxColumn1.HeaderText = "Concepto"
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
            'DataGridTableStyle2
            '
            Me.DataGridTableStyle2.DataGrid = Nothing
            Me.DataGridTableStyle2.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn5
            '
            Me.DataGridTextBoxColumn5.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn5.Format = "###,###,###.00"
            Me.DataGridTextBoxColumn5.FormatInfo = Nothing
            Me.DataGridTextBoxColumn5.HeaderText = "VALOR"
            Me.DataGridTextBoxColumn5.Width = 115
            '
            'DataGridTextBoxColumn4
            '
            Me.DataGridTextBoxColumn4.Format = "dd/MM/yyyy"
            Me.DataGridTextBoxColumn4.FormatInfo = Nothing
            Me.DataGridTextBoxColumn4.HeaderText = "FECHA"
            Me.DataGridTextBoxColumn4.Width = 75
            '
            'DataGridTextBoxColumn3
            '
            Me.DataGridTextBoxColumn3.Format = ""
            Me.DataGridTextBoxColumn3.FormatInfo = Nothing
            Me.DataGridTextBoxColumn3.HeaderText = "CONCEPTO"
            Me.DataGridTextBoxColumn3.Width = 115
            '
            'DataGridTableStyle3
            '
            Me.DataGridTableStyle3.DataGrid = Nothing
            Me.DataGridTableStyle3.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn16
            '
            Me.DataGridTextBoxColumn16.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn16.Format = "###,###,###.00"
            Me.DataGridTextBoxColumn16.FormatInfo = Nothing
            Me.DataGridTextBoxColumn16.HeaderText = "VALOR"
            Me.DataGridTextBoxColumn16.Width = 75
            '
            'DataGridTextBoxColumn15
            '
            Me.DataGridTextBoxColumn15.Format = ""
            Me.DataGridTextBoxColumn15.FormatInfo = Nothing
            Me.DataGridTextBoxColumn15.HeaderText = "FACTURA NUMERO"
            Me.DataGridTextBoxColumn15.Width = 115
            '
            'GroupBox2
            '
            Me.GroupBox2.Location = New System.Drawing.Point(8, 15)
            Me.GroupBox2.Name = "GroupBox2"
            Me.GroupBox2.Size = New System.Drawing.Size(704, 214)
            Me.GroupBox2.TabIndex = 90
            Me.GroupBox2.TabStop = False
            '
            'cmbTypeConceptNc
            '
            Me.cmbTypeConceptNc.Location = New System.Drawing.Point(96, 30)
            Me.cmbTypeConceptNc.Name = "cmbTypeConceptNc"
            Me.cmbTypeConceptNc.Size = New System.Drawing.Size(192, 21)
            Me.cmbTypeConceptNc.TabIndex = 6
            '
            'lblConcept
            '
            Me.lblConcept.Location = New System.Drawing.Point(24, 30)
            Me.lblConcept.Name = "lblConcept"
            Me.lblConcept.Size = New System.Drawing.Size(64, 21)
            Me.lblConcept.TabIndex = 87
            '
            'GroupBox5
            '
            Me.GroupBox5.Location = New System.Drawing.Point(307, 15)
            Me.GroupBox5.Name = "GroupBox5"
            Me.GroupBox5.Size = New System.Drawing.Size(389, 193)
            Me.GroupBox5.TabIndex = 74
            Me.GroupBox5.TabStop = False
            '
            'dtgrOthernote
            '
            Me.dtgrOthernote.CaptionText = "Items Ingresados"
            Me.dtgrOthernote.DataMember = ""
            Me.dtgrOthernote.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.dtgrOthernote.Location = New System.Drawing.Point(8, 15)
            Me.dtgrOthernote.Name = "dtgrOthernote"
            Me.dtgrOthernote.ReadOnly = True
            Me.dtgrOthernote.Size = New System.Drawing.Size(216, 171)
            Me.dtgrOthernote.TabIndex = 19
            '
            'txtValueNotaTo
            '
            Me.txtValueNotaTo.Location = New System.Drawing.Point(243, 137)
            Me.txtValueNotaTo.Name = "txtValueNotaTo"
            Me.txtValueNotaTo.ReadOnly = True
            Me.txtValueNotaTo.Size = New System.Drawing.Size(134, 20)
            Me.txtValueNotaTo.TabIndex = 97
            Me.txtValueNotaTo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            Me.txtValueNotaTo.Visible = False
            '
            'lblValueNoteTo
            '
            Me.lblValueNoteTo.ForeColor = System.Drawing.SystemColors.ControlText
            Me.lblValueNoteTo.Location = New System.Drawing.Point(240, 120)
            Me.lblValueNoteTo.Name = "lblValueNoteTo"
            Me.lblValueNoteTo.Size = New System.Drawing.Size(80, 15)
            Me.lblValueNoteTo.TabIndex = 96
            Me.lblValueNoteTo.Visible = False
            '
            'Label1
            '
            Me.Label1.Location = New System.Drawing.Point(24, 60)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(48, 21)
            Me.Label1.TabIndex = 98
            '
            'txtValueRegis
            '
            Me.txtValueRegis.Location = New System.Drawing.Point(96, 57)
            Me.txtValueRegis.Name = "txtValueRegis"
            Me.txtValueRegis.Size = New System.Drawing.Size(100, 20)
            Me.txtValueRegis.TabIndex = 7
            '
            'txtSupplierDoc
            '
            Me.txtSupplierDoc.Location = New System.Drawing.Point(96, 84)
            Me.txtSupplierDoc.Name = "txtSupplierDoc"
            Me.txtSupplierDoc.Size = New System.Drawing.Size(104, 20)
            Me.txtSupplierDoc.TabIndex = 8
            '
            'cmdSearchSupplier
            '
            Me.cmdSearchSupplier.Location = New System.Drawing.Point(208, 82)
            Me.cmdSearchSupplier.Name = "cmdSearchSupplier"
            Me.cmdSearchSupplier.Size = New System.Drawing.Size(24, 21)
            Me.cmdSearchSupplier.TabIndex = 9
            Me.cmdSearchSupplier.Text = "..."
            '
            'txtSupplierName
            '
            Me.txtSupplierName.Location = New System.Drawing.Point(96, 109)
            Me.txtSupplierName.Name = "txtSupplierName"
            Me.txtSupplierName.ReadOnly = True
            Me.txtSupplierName.Size = New System.Drawing.Size(192, 20)
            Me.txtSupplierName.TabIndex = 101
            '
            'Label15
            '
            Me.Label15.Location = New System.Drawing.Point(24, 87)
            Me.Label15.Name = "Label15"
            Me.Label15.Size = New System.Drawing.Size(56, 15)
            Me.Label15.TabIndex = 102
            '
            'lblBase
            '
            Me.lblBase.Location = New System.Drawing.Point(24, 140)
            Me.lblBase.Name = "lblBase"
            Me.lblBase.Size = New System.Drawing.Size(40, 15)
            Me.lblBase.TabIndex = 103
            Me.lblBase.Visible = False
            '
            'txtBase
            '
            Me.txtBase.Location = New System.Drawing.Point(96, 135)
            Me.txtBase.Name = "txtBase"
            Me.txtBase.Size = New System.Drawing.Size(104, 20)
            Me.txtBase.TabIndex = 104
            Me.txtBase.Visible = False
            '
            'lblCustomerCode
            '
            Me.lblCustomerCode.Location = New System.Drawing.Point(8, 22)
            Me.lblCustomerCode.Name = "lblCustomerCode"
            Me.lblCustomerCode.Size = New System.Drawing.Size(88, 15)
            Me.lblCustomerCode.TabIndex = 82
            '
            'txtIdentification
            '
            Me.txtIdentification.Location = New System.Drawing.Point(88, 15)
            Me.txtIdentification.Name = "txtIdentification"
            Me.txtIdentification.Size = New System.Drawing.Size(120, 20)
            Me.txtIdentification.TabIndex = 1
            '
            'btnCustomerSearch
            '
            Me.btnCustomerSearch.Location = New System.Drawing.Point(216, 15)
            Me.btnCustomerSearch.Name = "btnCustomerSearch"
            Me.btnCustomerSearch.Size = New System.Drawing.Size(24, 19)
            Me.btnCustomerSearch.TabIndex = 2
            Me.btnCustomerSearch.Text = "..."
            '
            'dtpDateNote
            '
            Me.dtpDateNote.CustomFormat = "dd/MM/yyyy"
            Me.dtpDateNote.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpDateNote.Location = New System.Drawing.Point(88, 37)
            Me.dtpDateNote.Name = "dtpDateNote"
            Me.dtpDateNote.Size = New System.Drawing.Size(96, 20)
            Me.dtpDateNote.TabIndex = 3
            '
            'lblDateNoteB
            '
            Me.lblDateNoteB.Location = New System.Drawing.Point(8, 45)
            Me.lblDateNoteB.Name = "lblDateNoteB"
            Me.lblDateNoteB.Size = New System.Drawing.Size(48, 15)
            Me.lblDateNoteB.TabIndex = 81
            '
            'lblCoin
            '
            Me.lblCoin.Location = New System.Drawing.Point(256, 37)
            Me.lblCoin.Name = "lblCoin"
            Me.lblCoin.Size = New System.Drawing.Size(56, 21)
            Me.lblCoin.TabIndex = 84
            '
            'lblNameCustomer
            '
            Me.lblNameCustomer.Location = New System.Drawing.Point(312, 15)
            Me.lblNameCustomer.Name = "lblNameCustomer"
            Me.lblNameCustomer.Size = New System.Drawing.Size(392, 15)
            Me.lblNameCustomer.TabIndex = 89
            '
            'cboCoin
            '
            Me.cboCoin.Location = New System.Drawing.Point(312, 37)
            Me.cboCoin.Name = "cboCoin"
            Me.cboCoin.Size = New System.Drawing.Size(56, 21)
            Me.cboCoin.TabIndex = 4
            '
            'Label2
            '
            Me.Label2.Location = New System.Drawing.Point(256, 15)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(56, 21)
            Me.Label2.TabIndex = 90
            '
            'lblTasac
            '
            Me.lblTasac.Location = New System.Drawing.Point(472, 37)
            Me.lblTasac.Name = "lblTasac"
            Me.lblTasac.Size = New System.Drawing.Size(96, 21)
            Me.lblTasac.TabIndex = 91
            '
            'txtTasa
            '
            Me.txtTasa.Location = New System.Drawing.Point(592, 37)
            Me.txtTasa.Name = "txtTasa"
            Me.txtTasa.Size = New System.Drawing.Size(100, 20)
            Me.txtTasa.TabIndex = 5
            '
            'grdListNotes
            '
            Me.grdListNotes.DataMember = ""
            Me.grdListNotes.Dock = System.Windows.Forms.DockStyle.Fill
            Me.grdListNotes.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdListNotes.Location = New System.Drawing.Point(0, 0)
            Me.grdListNotes.Name = "grdListNotes"
            Me.grdListNotes.ReadOnly = True
            Me.grdListNotes.Size = New System.Drawing.Size(754, 405)
            Me.grdListNotes.TabIndex = 1
            '
            'DataGridTableStyle1
            '
            Me.DataGridTableStyle1.DataGrid = Me.dtgrOthernote
            Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn13
            '
            Me.DataGridTextBoxColumn13.Format = ""
            Me.DataGridTextBoxColumn13.FormatInfo = Nothing
            Me.DataGridTextBoxColumn13.HeaderText = "ESTADO"
            Me.DataGridTextBoxColumn13.Width = 75
            '
            'DataGridTextBoxColumn12
            '
            Me.DataGridTextBoxColumn12.Format = ""
            Me.DataGridTextBoxColumn12.FormatInfo = Nothing
            Me.DataGridTextBoxColumn12.HeaderText = "IDSUC"
            Me.DataGridTextBoxColumn12.Width = 75
            '
            'DataGridTextBoxColumn17
            '
            Me.DataGridTextBoxColumn17.Format = ""
            Me.DataGridTextBoxColumn17.FormatInfo = Nothing
            Me.DataGridTextBoxColumn17.HeaderText = "SUCURSAL"
            Me.DataGridTextBoxColumn17.Width = 175
            '
            'DataGridTextBoxColumn14
            '
            Me.DataGridTextBoxColumn14.Alignment = System.Windows.Forms.HorizontalAlignment.Center
            Me.DataGridTextBoxColumn14.Format = ""
            Me.DataGridTextBoxColumn14.FormatInfo = Nothing
            Me.DataGridTextBoxColumn14.HeaderText = "MONEDA"
            Me.DataGridTextBoxColumn14.Width = 65
            '
            'DataGridTextBoxColumn11
            '
            Me.DataGridTextBoxColumn11.Alignment = System.Windows.Forms.HorizontalAlignment.Center
            Me.DataGridTextBoxColumn11.Format = ""
            Me.DataGridTextBoxColumn11.FormatInfo = Nothing
            Me.DataGridTextBoxColumn11.HeaderText = "NOMBRES"
            Me.DataGridTextBoxColumn11.Width = 175
            '
            'DataGridTextBoxColumn10
            '
            Me.DataGridTextBoxColumn10.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn10.Format = "###,###,###.00"
            Me.DataGridTextBoxColumn10.FormatInfo = Nothing
            Me.DataGridTextBoxColumn10.HeaderText = "VALOR"
            Me.DataGridTextBoxColumn10.Width = 70
            '
            'DataGridTextBoxColumn9
            '
            Me.DataGridTextBoxColumn9.Alignment = System.Windows.Forms.HorizontalAlignment.Center
            Me.DataGridTextBoxColumn9.Format = ""
            Me.DataGridTextBoxColumn9.FormatInfo = Nothing
            Me.DataGridTextBoxColumn9.HeaderText = "FECHA"
            Me.DataGridTextBoxColumn9.Width = 70
            '
            'DataGridTextBoxColumn8
            '
            Me.DataGridTextBoxColumn8.Alignment = System.Windows.Forms.HorizontalAlignment.Center
            Me.DataGridTextBoxColumn8.Format = ""
            Me.DataGridTextBoxColumn8.FormatInfo = Nothing
            Me.DataGridTextBoxColumn8.HeaderText = "CONCEPTO"
            Me.DataGridTextBoxColumn8.Width = 115
            '
            'DataGridTextBoxColumn7
            '
            Me.DataGridTextBoxColumn7.Alignment = System.Windows.Forms.HorizontalAlignment.Center
            Me.DataGridTextBoxColumn7.Format = "###,###,###.00"
            Me.DataGridTextBoxColumn7.FormatInfo = Nothing
            Me.DataGridTextBoxColumn7.HeaderText = "NUMERO"
            Me.DataGridTextBoxColumn7.Width = 62
            '
            'DataGridTextBoxColumn6
            '
            Me.DataGridTextBoxColumn6.Alignment = System.Windows.Forms.HorizontalAlignment.Center
            Me.DataGridTextBoxColumn6.Format = ""
            Me.DataGridTextBoxColumn6.FormatInfo = Nothing
            Me.DataGridTextBoxColumn6.HeaderText = "REGISTRO"
            Me.DataGridTextBoxColumn6.Width = 0
            '
            'btnPrintNoteDb
            '
            Me.btnPrintNoteDb.ImageAlign = System.Drawing.ContentAlignment.BottomCenter
            Me.btnPrintNoteDb.Location = New System.Drawing.Point(5, 59)
            Me.btnPrintNoteDb.Name = "btnPrintNoteDb"
            Me.btnPrintNoteDb.Size = New System.Drawing.Size(46, 28)
            Me.btnPrintNoteDb.TabIndex = 100
            Me.btnPrintNoteDb.Text = "Ver..."
            '
            'OtherNotesDPrint
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.btnPrintNoteDb)
            Me.Name = "OtherNotesDPrint"
            Me.Size = New System.Drawing.Size(897, 91)
            Me.Controls.SetChildIndex(Me.btnPrintNoteDb, 0)
            CType(Me.dtgrOthernote, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.grdListNotes, System.ComponentModel.ISupportInitialize).EndInit()
            Me.ResumeLayout(False)

        End Sub

#End Region
#Region " variables de modulo"
        Private AccountinDocId As Integer
        Private mintRowCount As Integer
        Private m_LocationR As New Point(5, 20)
        Private dsLoadTypeNote As DataSet
        Private dsOtherNotec As New DataSet
        Private TotalNoteO As Decimal
        Private dsNoteDetail As New DataSet
        Private mintNotesID As Integer
        Private mstrNoteN As String
        Private mDate As Date
        Private mstrNameF As String
        Private mstrNameL As String
        Private mstrDocum As String
        Private mConcept As String
        Private dsNoteCause As DataSet
        Private dsNote As DataSet
        Private objToolbar As Collection
        Private intSigno As Integer
        Private Montoletras As String
        Private SIGNO As String
        Private LocalCoin() As Boolean
        Private strTexto As String
        Private INTDATO As Integer
        Private objParameters As Collection
        Private intConceptId As Integer
        Private ValueBase As Decimal
        Private bManual As Boolean 'Propiedad indica impresión opción administrador
        Private bControlImp As Boolean 'Propiedad control impresión factura
        Private Report As String
        Private strSp As String

        Private InitialNumber As String
        Private EndNumber As String
        Private intTravelAgencyBranchID As Integer
        Private Ok As Boolean
        Private bPorRango As Boolean
        Private dsFormts As DataSet
        Private oparams As Collection
        Private mstrNoteNumber As String


        Private oNotes As New Billing.clsNote
        Private dsDetaNote As DataSet
        Private dsTaxesNote As DataSet
        Private bosearch As Boolean

        Public Event CargarReporte(ByVal Report As Integra_Report.Integra_report.ReportDocument)
#End Region
#Region " Propiedades"
        Public Property impManual() As Boolean  ' add epiraneque
            Get
                Return bManual
            End Get
            Set(ByVal Value As Boolean)
                bManual = Value
            End Set
        End Property


        Public Property NoteNumber() As String
            Get
                Return mstrNoteNumber
            End Get
            Set(ByVal Value As String)
                mstrNoteNumber = Value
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
#End Region
#Region " Metodos"
        Private Overloads Function AddParameter(ByVal Name As String, ByVal Value As Object, ByVal Type As DbType)
            Dim oParam As New SqlClient.SqlParameter(Name, Value)
            oParam.DbType = Type
            oparams.Add(oParam)
        End Function

        Private Sub Form2_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            'Me.lblTituloControl.Visible = False
            'Me.tlbPrincipal.Visible = False
            Me.btnPrintNoteDb.Location = New System.Drawing.Point(8, 2)
            Me.btnPrintNoteDb.Visible = True

            AccountinDocId = 2
            'llamado de la Nota
            oNotes = New Billing.clsNote
            oNotes.UdlFileName = gstrBackOfficeUDLName
            oNotes.TravelAgencyBranchId = gintTravelAgencyBranchID
            oNotes.NoteType = Billing.clsNote.enNoteType.Debit

            oNotes.NumberNote = Me.mstrNoteNumber
            Me.dsNote = oNotes.ListDeb(False)
            dsNoteCause = Me.dsNote

            Dim odb As DB_Component_V2.DataBaseCompV2.clsDbOperation
            Const INVOICEFORMAT As Integer = 1
            'Dim dsFormts As DataSet
            odb = New DB_Component_V2.DataBaseCompV2.clsDbOperation
            odb.UDLFile = System.Environment.SystemDirectory & "/databasesconnections/" & gstrBackOfficeUDLName
            oparams = New Collection
            AddParameter("@travelagencybranchId", gintTravelAgencyBranchID, DbType.Int64)

            odb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            odb.SPName = "sp_ListRCFormats"
            If odb.ExecuteSP(oparams) Then
                dsFormts = odb.Dataset
            End If

            InitialNumber = Me.mstrNoteNumber
            EndNumber = Me.mstrNoteNumber

        End Sub

        Private Overloads Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
            Dim oParam = New SqlClient.SqlParameter
            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)
        End Function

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
        Private Function PrintNote(ByVal InitNote As String, ByVal FinalNote As String, ByVal otConcep As String, ByVal bOriginal As Boolean, ByVal IdAgency As Integer)
            Dim rptReport As New Integra_Report.Integra_report.ReportDocument
            Dim oCrParam As New CrystalDecisions.Shared.ParameterField
            Dim MyTable As CrystalDecisions.CrystalReports.Engine.Table
            Dim myLogin As CrystalDecisions.Shared.TableLogOnInfo
            Dim objDatabase2 As New DataBaseCompV2.clsDbOperation

            Try
                rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Notes\OtherNotesD.rpt")
                rptReport.SetParameterValue("NoteIdInitial", InitNote)
                rptReport.SetParameterValue("NoteIdFinal", FinalNote)
                rptReport.SetParameterValue("BranchID", IdAgency)
                'epiraneque Control impresión nota débito original o copia 14/09/2006
                rptReport.SetParameterValue("Original", bOriginal)
                rptReport.SetParameterValue("Manual", Me.impManual)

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
            RaiseEvent CargarReporte(Report)
        End Function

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
        Private Sub btnPrintNoteDb_Click_1(sender As System.Object, e As System.EventArgs) Handles btnPrintNoteDb.Click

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

            ImpOrg = False
            If Not IsNothing(dsNoteCause) Then
                If dsNoteCause.Tables.Count > 0 Then
                    If dsNoteCause.Tables(0).Rows.Count > 0 Then
                        IdNote = Convert.ToInt32(dsNoteCause.Tables(0).Rows(0)("Id"))
                        RCNumber = dsNoteCause.Tables(0).Rows(0)("Id").ToString()
                        intNroNoteI = dsNoteCause.Tables(0).Rows(0)("NoteNumber").ToString()
                        IdSucu = Convert.ToInt32(dsNoteCause.Tables(0).Rows(0)("IdSucursal"))
                        InitNote = Me.mstrNoteNumber
                        FinalNote = Me.mstrNoteNumber
                        otConcep = dsNoteCause.Tables(0).Rows(0)("Tipo").ToString()
                        PrintNote(InitNote, FinalNote, otConcep, ImpOrg, IdSucu)
                        PrintNote(InitNote, FinalNote, otConcep, ImpOrg, IdSucu)
                    End If
                End If
            End If

        End Sub
#End Region


    End Class
End Namespace

