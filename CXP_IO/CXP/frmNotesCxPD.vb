Imports CrystalDecisions.CrystalReports.Engine
Imports System
Imports DB_Component_V2
Imports System.Drawing.Printing
Imports CrystalDecisions.Shared
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.IO
Namespace CXP_IO
    Public Class frmNotesCxpD
        Inherits IntegraMenuUserC.ucIntegraBase
        Public Event Desechar(ByVal TagID As Integer)
        Private objParameters As Collection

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
        Friend WithEvents grOtherIt As System.Windows.Forms.GroupBox
        Friend WithEvents btnCancelNote As IntegraMenuUserC.uscIntegraBoton
		Friend WithEvents lblValueNoteTo As IntegraMenuUserC.uscLabel
		Friend WithEvents txtValueNotaTo As System.Windows.Forms.TextBox
		Friend WithEvents dtgrOthernote As System.Windows.Forms.DataGrid
		Friend WithEvents btnSaveOtherNoteC As IntegraMenuUserC.uscIntegraBoton
		Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
		Friend WithEvents tbListNotes As System.Windows.Forms.TabControl
		Friend WithEvents TabPage2 As System.Windows.Forms.TabPage
		Friend WithEvents GroupBox6 As System.Windows.Forms.GroupBox
		Friend WithEvents GroupBox7 As System.Windows.Forms.GroupBox
		Friend WithEvents GroupBox8 As System.Windows.Forms.GroupBox
		Friend WithEvents GroupBox9 As System.Windows.Forms.GroupBox
		Friend WithEvents Label14 As IntegraMenuUserC.uscLabel
		Friend WithEvents Label15 As IntegraMenuUserC.uscLabel
		Friend WithEvents Label17 As IntegraMenuUserC.uscLabel
		Friend WithEvents GroupBox10 As System.Windows.Forms.GroupBox
		Friend WithEvents Label18 As IntegraMenuUserC.uscLabel
		Friend WithEvents Label21 As IntegraMenuUserC.uscLabel
		Friend WithEvents Label22 As IntegraMenuUserC.uscLabel
		Friend WithEvents Label23 As IntegraMenuUserC.uscLabel
		Friend WithEvents TabPage1 As System.Windows.Forms.TabPage
		Friend WithEvents grdListNotes As System.Windows.Forms.DataGrid
		Friend WithEvents btnAccept As IntegraMenuUserC.uscIntegraBoton
		Friend WithEvents btnSupplier As IntegraMenuUserC.uscIntegraBoton
		Friend WithEvents NameSupplier As IntegraMenuUserC.uscLabel
		Friend WithEvents txtIdentificacion As System.Windows.Forms.TextBox
		Friend WithEvents cboMoneda As System.Windows.Forms.ComboBox
		Friend WithEvents lblTasas As IntegraMenuUserC.uscLabel
		Friend WithEvents VlrTasas As System.Windows.Forms.TextBox
		Friend WithEvents cmbConceptNotes As System.Windows.Forms.ComboBox
		Friend WithEvents btnbuscaTercero As IntegraMenuUserC.uscIntegraBoton
		Friend WithEvents txtDocSupplier As System.Windows.Forms.TextBox
		Friend WithEvents lblNombre As IntegraMenuUserC.uscLabel
		Friend WithEvents txtValorReg As System.Windows.Forms.TextBox
		Friend WithEvents btnSaveNote As IntegraMenuUserC.uscIntegraBoton
		Friend WithEvents btnNoteCancel As IntegraMenuUserC.uscIntegraBoton
		Friend WithEvents txtValueNote As System.Windows.Forms.TextBox
		Friend WithEvents lblValueNote As IntegraMenuUserC.uscLabel
		Friend WithEvents dtgrNote As System.Windows.Forms.DataGrid
		Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents ImageListControl As System.Windows.Forms.ImageList
        Friend WithEvents btnImprimir As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents DataGridTableStyle2 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn4 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn5 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn6 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn7 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn8 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn9 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn10 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn11 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn12 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents Tabprint As System.Windows.Forms.TabPage
        Private WithEvents PrintViewer As CrystalDecisions.Windows.Forms.CrystalReportViewer
        Friend WithEvents Button1 As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents imgListToolBar As System.Windows.Forms.ImageList
        Friend WithEvents dtpDateNote As System.Windows.Forms.DateTimePicker
        Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents btnExportar As IntegraMenuUserC.uscIntegraBoton
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
			Me.components = New System.ComponentModel.Container()
			Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmNotesCxpD))
			Me.grOtherIt = New System.Windows.Forms.GroupBox()
			Me.GroupBox2 = New System.Windows.Forms.GroupBox()
			Me.btnCancelNote = New IntegraMenuUserC.uscIntegraBoton()
			Me.lblValueNoteTo = New IntegraMenuUserC.uscLabel()
			Me.txtValueNotaTo = New System.Windows.Forms.TextBox()
			Me.dtgrOthernote = New System.Windows.Forms.DataGrid()
			Me.btnSaveOtherNoteC = New IntegraMenuUserC.uscIntegraBoton()
			Me.dtgrNote = New System.Windows.Forms.DataGrid()
			Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
			Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
			Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
			Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
			Me.btnbuscaTercero = New IntegraMenuUserC.uscIntegraBoton()
			Me.btnAccept = New IntegraMenuUserC.uscIntegraBoton()
			Me.btnImprimir = New IntegraMenuUserC.uscIntegraBoton()
			Me.tbListNotes = New System.Windows.Forms.TabControl()
			Me.TabPage1 = New System.Windows.Forms.TabPage()
			Me.grdListNotes = New System.Windows.Forms.DataGrid()
			Me.DataGridTableStyle2 = New System.Windows.Forms.DataGridTableStyle()
			Me.DataGridTextBoxColumn12 = New System.Windows.Forms.DataGridTextBoxColumn()
			Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
			Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn()
			Me.DataGridTextBoxColumn5 = New System.Windows.Forms.DataGridTextBoxColumn()
			Me.DataGridTextBoxColumn6 = New System.Windows.Forms.DataGridTextBoxColumn()
			Me.DataGridTextBoxColumn7 = New System.Windows.Forms.DataGridTextBoxColumn()
			Me.DataGridTextBoxColumn8 = New System.Windows.Forms.DataGridTextBoxColumn()
			Me.DataGridTextBoxColumn9 = New System.Windows.Forms.DataGridTextBoxColumn()
			Me.DataGridTextBoxColumn10 = New System.Windows.Forms.DataGridTextBoxColumn()
			Me.DataGridTextBoxColumn11 = New System.Windows.Forms.DataGridTextBoxColumn()
			Me.TabPage2 = New System.Windows.Forms.TabPage()
			Me.GroupBox7 = New System.Windows.Forms.GroupBox()
			Me.GroupBox8 = New System.Windows.Forms.GroupBox()
			Me.GroupBox6 = New System.Windows.Forms.GroupBox()
			Me.btnNoteCancel = New IntegraMenuUserC.uscIntegraBoton()
			Me.lblValueNote = New IntegraMenuUserC.uscLabel()
			Me.txtValueNote = New System.Windows.Forms.TextBox()
			Me.btnSaveNote = New IntegraMenuUserC.uscIntegraBoton()
			Me.GroupBox9 = New System.Windows.Forms.GroupBox()
			Me.lblNombre = New IntegraMenuUserC.uscLabel()
			Me.txtValorReg = New System.Windows.Forms.TextBox()
			Me.txtDocSupplier = New System.Windows.Forms.TextBox()
			Me.cmbConceptNotes = New System.Windows.Forms.ComboBox()
			Me.Label14 = New IntegraMenuUserC.uscLabel()
			Me.Label15 = New IntegraMenuUserC.uscLabel()
			Me.Label17 = New IntegraMenuUserC.uscLabel()
			Me.GroupBox10 = New System.Windows.Forms.GroupBox()
			Me.dtpDateNote = New System.Windows.Forms.DateTimePicker()
			Me.Label18 = New IntegraMenuUserC.uscLabel()
			Me.VlrTasas = New System.Windows.Forms.TextBox()
			Me.lblTasas = New IntegraMenuUserC.uscLabel()
			Me.cboMoneda = New System.Windows.Forms.ComboBox()
			Me.NameSupplier = New IntegraMenuUserC.uscLabel()
			Me.Label21 = New IntegraMenuUserC.uscLabel()
			Me.Label22 = New IntegraMenuUserC.uscLabel()
			Me.btnSupplier = New IntegraMenuUserC.uscIntegraBoton()
			Me.Label23 = New IntegraMenuUserC.uscLabel()
			Me.txtIdentificacion = New System.Windows.Forms.TextBox()
			Me.Tabprint = New System.Windows.Forms.TabPage()
			Me.btnExportar = New IntegraMenuUserC.uscIntegraBoton()
			Me.Button1 = New IntegraMenuUserC.uscIntegraBoton()
			Me.imgListToolBar = New System.Windows.Forms.ImageList(Me.components)
			Me.PrintViewer = New CrystalDecisions.Windows.Forms.CrystalReportViewer()
			Me.ImageListControl = New System.Windows.Forms.ImageList(Me.components)
			Me.grOtherIt.SuspendLayout()
			CType(Me.dtgrOthernote, System.ComponentModel.ISupportInitialize).BeginInit()
			CType(Me.dtgrNote, System.ComponentModel.ISupportInitialize).BeginInit()
			Me.tbListNotes.SuspendLayout()
			Me.TabPage1.SuspendLayout()
			CType(Me.grdListNotes, System.ComponentModel.ISupportInitialize).BeginInit()
			Me.TabPage2.SuspendLayout()
			Me.GroupBox7.SuspendLayout()
			Me.GroupBox8.SuspendLayout()
			Me.GroupBox6.SuspendLayout()
			Me.GroupBox9.SuspendLayout()
			Me.GroupBox10.SuspendLayout()
			Me.Tabprint.SuspendLayout()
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
			'grOtherIt
			'
			Me.grOtherIt.Controls.Add(Me.GroupBox2)
			Me.grOtherIt.Controls.Add(Me.btnCancelNote)
			Me.grOtherIt.Controls.Add(Me.lblValueNoteTo)
			Me.grOtherIt.Controls.Add(Me.txtValueNotaTo)
			Me.grOtherIt.Controls.Add(Me.dtgrOthernote)
			Me.grOtherIt.Controls.Add(Me.btnSaveOtherNoteC)
			Me.grOtherIt.Location = New System.Drawing.Point(488, 448)
			Me.grOtherIt.Name = "grOtherIt"
			Me.grOtherIt.Size = New System.Drawing.Size(344, 128)
			Me.grOtherIt.TabIndex = 75
			Me.grOtherIt.TabStop = False
			Me.grOtherIt.Tag = "14"
			'
			'GroupBox2
			'
			Me.GroupBox2.Location = New System.Drawing.Point(-180, -56)
			Me.GroupBox2.Name = "GroupBox2"
			Me.GroupBox2.Size = New System.Drawing.Size(704, 240)
			Me.GroupBox2.TabIndex = 98
			Me.GroupBox2.TabStop = False
			'
			'btnCancelNote
			'
			Me.btnCancelNote.Enabled = False
			Me.btnCancelNote.Location = New System.Drawing.Point(280, 88)
			Me.btnCancelNote.Name = "btnCancelNote"
			Me.btnCancelNote.Size = New System.Drawing.Size(56, 23)
			Me.btnCancelNote.TabIndex = 13
			Me.btnCancelNote.Tag = "16"
			Me.btnCancelNote.Text = "Cancelar"
			'
			'lblValueNoteTo
			'
			Me.lblValueNoteTo.AutoSize = True
			Me.lblValueNoteTo.ForeColor = System.Drawing.SystemColors.ControlText
			Me.lblValueNoteTo.Location = New System.Drawing.Point(256, 40)
			Me.lblValueNoteTo.Name = "lblValueNoteTo"
			Me.lblValueNoteTo.Size = New System.Drawing.Size(60, 13)
			Me.lblValueNoteTo.TabIndex = 96
			Me.lblValueNoteTo.Text = "Valor Nota:"
			Me.lblValueNoteTo.Visible = False
			'
			'txtValueNotaTo
			'
			Me.txtValueNotaTo.Location = New System.Drawing.Point(224, 56)
			Me.txtValueNotaTo.Name = "txtValueNotaTo"
			Me.txtValueNotaTo.ReadOnly = True
			Me.txtValueNotaTo.Size = New System.Drawing.Size(96, 20)
			Me.txtValueNotaTo.TabIndex = 97
			Me.txtValueNotaTo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
			Me.txtValueNotaTo.Visible = False
			'
			'dtgrOthernote
			'
			Me.dtgrOthernote.CaptionText = "Items Ingresados"
			Me.dtgrOthernote.DataMember = ""
			Me.dtgrOthernote.HeaderForeColor = System.Drawing.SystemColors.ControlText
			Me.dtgrOthernote.Location = New System.Drawing.Point(8, 16)
			Me.dtgrOthernote.Name = "dtgrOthernote"
			Me.dtgrOthernote.ReadOnly = True
			Me.dtgrOthernote.Size = New System.Drawing.Size(208, 104)
			Me.dtgrOthernote.TabIndex = 19
			'
			'btnSaveOtherNoteC
			'
			Me.btnSaveOtherNoteC.Enabled = False
			Me.btnSaveOtherNoteC.Location = New System.Drawing.Point(216, 88)
			Me.btnSaveOtherNoteC.Name = "btnSaveOtherNoteC"
			Me.btnSaveOtherNoteC.Size = New System.Drawing.Size(56, 23)
			Me.btnSaveOtherNoteC.TabIndex = 12
			Me.btnSaveOtherNoteC.Tag = "15"
			Me.btnSaveOtherNoteC.Text = "Aceptar"
			'
			'dtgrNote
			'
			Me.dtgrNote.CaptionText = "Items Ingresados"
			Me.dtgrNote.DataMember = ""
			Me.dtgrNote.HeaderForeColor = System.Drawing.SystemColors.ControlText
			Me.dtgrNote.Location = New System.Drawing.Point(29, 14)
			Me.dtgrNote.Name = "dtgrNote"
			Me.dtgrNote.ReadOnly = True
			Me.dtgrNote.Size = New System.Drawing.Size(208, 104)
			Me.dtgrNote.TabIndex = 19
			Me.dtgrNote.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
			'
			'DataGridTableStyle1
			'
			Me.DataGridTableStyle1.DataGrid = Me.dtgrNote
			Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2})
			Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
			'
			'DataGridTextBoxColumn1
			'
			Me.DataGridTextBoxColumn1.Format = ""
			Me.DataGridTextBoxColumn1.FormatInfo = Nothing
			Me.DataGridTextBoxColumn1.HeaderText = "Tipo"
			Me.DataGridTextBoxColumn1.Width = 150
			'
			'DataGridTextBoxColumn2
			'
			Me.DataGridTextBoxColumn2.Format = "###,###,###.##"
			Me.DataGridTextBoxColumn2.FormatInfo = Nothing
			Me.DataGridTextBoxColumn2.HeaderText = "Valor"
			Me.DataGridTextBoxColumn2.Width = 75
			'
			'btnbuscaTercero
			'
			Me.btnbuscaTercero.Location = New System.Drawing.Point(212, 69)
			Me.btnbuscaTercero.Name = "btnbuscaTercero"
			Me.btnbuscaTercero.Size = New System.Drawing.Size(22, 20)
			Me.btnbuscaTercero.TabIndex = 99
			Me.btnbuscaTercero.Tag = "12"
			Me.btnbuscaTercero.Text = "..."
			Me.ToolTip1.SetToolTip(Me.btnbuscaTercero, "Hacer Busqueda de Terceros")
			'
			'btnAccept
			'
			Me.btnAccept.Location = New System.Drawing.Point(224, 97)
			Me.btnAccept.Name = "btnAccept"
			Me.btnAccept.Size = New System.Drawing.Size(112, 23)
			Me.btnAccept.TabIndex = 100
			Me.btnAccept.Tag = "13"
			Me.btnAccept.Text = "Adicionar Concepto"
			Me.ToolTip1.SetToolTip(Me.btnAccept, "Selecciona el concepto y lo lleva a la grilla")
			'
			'btnImprimir
			'
			Me.btnImprimir.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
			Me.btnImprimir.Image = CType(resources.GetObject("btnImprimir.Image"), System.Drawing.Image)
			Me.btnImprimir.Location = New System.Drawing.Point(797, 620)
			Me.btnImprimir.Name = "btnImprimir"
			Me.btnImprimir.Size = New System.Drawing.Size(31, 31)
			Me.btnImprimir.TabIndex = 1
			Me.ToolTip1.SetToolTip(Me.btnImprimir, "Impresion de Documento Seleccionado")
			'
			'tbListNotes
			'
			Me.tbListNotes.Controls.Add(Me.TabPage1)
			Me.tbListNotes.Controls.Add(Me.TabPage2)
			Me.tbListNotes.Controls.Add(Me.Tabprint)
			Me.tbListNotes.Dock = System.Windows.Forms.DockStyle.Fill
			Me.tbListNotes.Location = New System.Drawing.Point(0, 56)
			Me.tbListNotes.Name = "tbListNotes"
			Me.tbListNotes.SelectedIndex = 0
			Me.tbListNotes.Size = New System.Drawing.Size(842, 680)
			Me.tbListNotes.TabIndex = 76
			'
			'TabPage1
			'
			Me.TabPage1.Controls.Add(Me.btnImprimir)
			Me.TabPage1.Controls.Add(Me.grdListNotes)
			Me.TabPage1.Location = New System.Drawing.Point(4, 22)
			Me.TabPage1.Name = "TabPage1"
			Me.TabPage1.Size = New System.Drawing.Size(834, 654)
			Me.TabPage1.TabIndex = 0
			Me.TabPage1.Text = "Lista"
			'
			'grdListNotes
			'
			Me.grdListNotes.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
			Or System.Windows.Forms.AnchorStyles.Left) _
			Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
			Me.grdListNotes.DataMember = ""
			Me.grdListNotes.HeaderForeColor = System.Drawing.SystemColors.ControlText
			Me.grdListNotes.Location = New System.Drawing.Point(3, 3)
			Me.grdListNotes.Name = "grdListNotes"
			Me.grdListNotes.ReadOnly = True
			Me.grdListNotes.Size = New System.Drawing.Size(825, 611)
			Me.grdListNotes.TabIndex = 0
			Me.grdListNotes.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle2})
			'
			'DataGridTableStyle2
			'
			Me.DataGridTableStyle2.DataGrid = Me.grdListNotes
			Me.DataGridTableStyle2.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn12, Me.DataGridTextBoxColumn3, Me.DataGridTextBoxColumn4, Me.DataGridTextBoxColumn5, Me.DataGridTextBoxColumn6, Me.DataGridTextBoxColumn7, Me.DataGridTextBoxColumn8, Me.DataGridTextBoxColumn9, Me.DataGridTextBoxColumn10, Me.DataGridTextBoxColumn11})
			Me.DataGridTableStyle2.HeaderForeColor = System.Drawing.SystemColors.ControlText
			'
			'DataGridTextBoxColumn12
			'
			Me.DataGridTextBoxColumn12.Format = ""
			Me.DataGridTextBoxColumn12.FormatInfo = Nothing
			Me.DataGridTextBoxColumn12.HeaderText = "ID"
			Me.DataGridTextBoxColumn12.Width = 1
			'
			'DataGridTextBoxColumn3
			'
			Me.DataGridTextBoxColumn3.Format = ""
			Me.DataGridTextBoxColumn3.FormatInfo = Nothing
			Me.DataGridTextBoxColumn3.HeaderText = "NOTA NUMERO"
			Me.DataGridTextBoxColumn3.Width = 90
			'
			'DataGridTextBoxColumn4
			'
			Me.DataGridTextBoxColumn4.Format = ""
			Me.DataGridTextBoxColumn4.FormatInfo = Nothing
			Me.DataGridTextBoxColumn4.HeaderText = "TIPO"
			Me.DataGridTextBoxColumn4.Width = 75
			'
			'DataGridTextBoxColumn5
			'
			Me.DataGridTextBoxColumn5.Format = "dd/MM/yyyy"
			Me.DataGridTextBoxColumn5.FormatInfo = Nothing
			Me.DataGridTextBoxColumn5.HeaderText = "FECHA"
			Me.DataGridTextBoxColumn5.Width = 75
			'
			'DataGridTextBoxColumn6
			'
			Me.DataGridTextBoxColumn6.Format = "###,###,###,###.00"
			Me.DataGridTextBoxColumn6.FormatInfo = Nothing
			Me.DataGridTextBoxColumn6.HeaderText = "VALOR"
			Me.DataGridTextBoxColumn6.Width = 75
			'
			'DataGridTextBoxColumn7
			'
			Me.DataGridTextBoxColumn7.Format = ""
			Me.DataGridTextBoxColumn7.FormatInfo = Nothing
			Me.DataGridTextBoxColumn7.HeaderText = "NOMBRES"
			Me.DataGridTextBoxColumn7.Width = 75
			'
			'DataGridTextBoxColumn8
			'
			Me.DataGridTextBoxColumn8.Format = ""
			Me.DataGridTextBoxColumn8.FormatInfo = Nothing
			Me.DataGridTextBoxColumn8.HeaderText = "APELLIDOS"
			Me.DataGridTextBoxColumn8.Width = 75
			'
			'DataGridTextBoxColumn9
			'
			Me.DataGridTextBoxColumn9.Format = ""
			Me.DataGridTextBoxColumn9.FormatInfo = Nothing
			Me.DataGridTextBoxColumn9.HeaderText = "IDENTIFICACION"
			Me.DataGridTextBoxColumn9.Width = 75
			'
			'DataGridTextBoxColumn10
			'
			Me.DataGridTextBoxColumn10.Format = ""
			Me.DataGridTextBoxColumn10.FormatInfo = Nothing
			Me.DataGridTextBoxColumn10.HeaderText = "ESTADO"
			Me.DataGridTextBoxColumn10.Width = 75
			'
			'DataGridTextBoxColumn11
			'
			Me.DataGridTextBoxColumn11.Format = ""
			Me.DataGridTextBoxColumn11.FormatInfo = Nothing
			Me.DataGridTextBoxColumn11.HeaderText = "MONEDA"
			Me.DataGridTextBoxColumn11.Width = 75
			'
			'TabPage2
			'
			Me.TabPage2.Controls.Add(Me.GroupBox7)
			Me.TabPage2.Location = New System.Drawing.Point(4, 22)
			Me.TabPage2.Name = "TabPage2"
			Me.TabPage2.Size = New System.Drawing.Size(834, 654)
			Me.TabPage2.TabIndex = 1
			Me.TabPage2.Text = "Detalles"
			'
			'GroupBox7
			'
			Me.GroupBox7.Controls.Add(Me.GroupBox8)
			Me.GroupBox7.Controls.Add(Me.GroupBox10)
			Me.GroupBox7.Location = New System.Drawing.Point(3, 4)
			Me.GroupBox7.Name = "GroupBox7"
			Me.GroupBox7.Size = New System.Drawing.Size(821, 240)
			Me.GroupBox7.TabIndex = 76
			Me.GroupBox7.TabStop = False
			'
			'GroupBox8
			'
			Me.GroupBox8.Controls.Add(Me.GroupBox6)
			Me.GroupBox8.Controls.Add(Me.GroupBox9)
			Me.GroupBox8.Location = New System.Drawing.Point(8, 80)
			Me.GroupBox8.Name = "GroupBox8"
			Me.GroupBox8.Size = New System.Drawing.Size(807, 152)
			Me.GroupBox8.TabIndex = 1
			Me.GroupBox8.TabStop = False
			Me.GroupBox8.Text = "Seleecion Conceptos"
			'
			'GroupBox6
			'
			Me.GroupBox6.Controls.Add(Me.btnNoteCancel)
			Me.GroupBox6.Controls.Add(Me.lblValueNote)
			Me.GroupBox6.Controls.Add(Me.txtValueNote)
			Me.GroupBox6.Controls.Add(Me.dtgrNote)
			Me.GroupBox6.Controls.Add(Me.btnSaveNote)
			Me.GroupBox6.Location = New System.Drawing.Point(356, 18)
			Me.GroupBox6.Name = "GroupBox6"
			Me.GroupBox6.Size = New System.Drawing.Size(445, 128)
			Me.GroupBox6.TabIndex = 0
			Me.GroupBox6.TabStop = False
			Me.GroupBox6.Tag = "14"
			'
			'btnNoteCancel
			'
			Me.btnNoteCancel.Enabled = False
			Me.btnNoteCancel.Location = New System.Drawing.Point(307, 93)
			Me.btnNoteCancel.Name = "btnNoteCancel"
			Me.btnNoteCancel.Size = New System.Drawing.Size(67, 23)
			Me.btnNoteCancel.TabIndex = 13
			Me.btnNoteCancel.Tag = "16"
			Me.btnNoteCancel.Text = "Cancelar"
			'
			'lblValueNote
			'
			Me.lblValueNote.AutoSize = True
			Me.lblValueNote.ForeColor = System.Drawing.SystemColors.ControlText
			Me.lblValueNote.Location = New System.Drawing.Point(243, 38)
			Me.lblValueNote.Name = "lblValueNote"
			Me.lblValueNote.Size = New System.Drawing.Size(60, 13)
			Me.lblValueNote.TabIndex = 96
			Me.lblValueNote.Text = "Valor Nota:"
			Me.lblValueNote.Visible = False
			'
			'txtValueNote
			'
			Me.txtValueNote.Location = New System.Drawing.Point(245, 57)
			Me.txtValueNote.Name = "txtValueNote"
			Me.txtValueNote.ReadOnly = True
			Me.txtValueNote.Size = New System.Drawing.Size(118, 20)
			Me.txtValueNote.TabIndex = 97
			Me.txtValueNote.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
			Me.txtValueNote.Visible = False
			'
			'btnSaveNote
			'
			Me.btnSaveNote.Enabled = False
			Me.btnSaveNote.Location = New System.Drawing.Point(245, 93)
			Me.btnSaveNote.Name = "btnSaveNote"
			Me.btnSaveNote.Size = New System.Drawing.Size(56, 23)
			Me.btnSaveNote.TabIndex = 12
			Me.btnSaveNote.Tag = "15"
			Me.btnSaveNote.Text = "Aceptar"
			'
			'GroupBox9
			'
			Me.GroupBox9.Controls.Add(Me.lblNombre)
			Me.GroupBox9.Controls.Add(Me.txtValorReg)
			Me.GroupBox9.Controls.Add(Me.txtDocSupplier)
			Me.GroupBox9.Controls.Add(Me.cmbConceptNotes)
			Me.GroupBox9.Controls.Add(Me.Label14)
			Me.GroupBox9.Controls.Add(Me.btnbuscaTercero)
			Me.GroupBox9.Controls.Add(Me.Label15)
			Me.GroupBox9.Controls.Add(Me.Label17)
			Me.GroupBox9.Controls.Add(Me.btnAccept)
			Me.GroupBox9.Location = New System.Drawing.Point(8, 16)
			Me.GroupBox9.Name = "GroupBox9"
			Me.GroupBox9.Size = New System.Drawing.Size(342, 128)
			Me.GroupBox9.TabIndex = 106
			Me.GroupBox9.TabStop = False
			Me.GroupBox9.Tag = "8"
			'
			'lblNombre
			'
			Me.lblNombre.AutoSize = True
			Me.lblNombre.Location = New System.Drawing.Point(11, 93)
			Me.lblNombre.Name = "lblNombre"
			Me.lblNombre.Size = New System.Drawing.Size(0, 13)
			Me.lblNombre.TabIndex = 106
			'
			'txtValorReg
			'
			Me.txtValorReg.Location = New System.Drawing.Point(102, 43)
			Me.txtValorReg.Name = "txtValorReg"
			Me.txtValorReg.Size = New System.Drawing.Size(104, 20)
			Me.txtValorReg.TabIndex = 97
			Me.txtValorReg.Tag = "10"
			'
			'txtDocSupplier
			'
			Me.txtDocSupplier.Location = New System.Drawing.Point(102, 69)
			Me.txtDocSupplier.Name = "txtDocSupplier"
			Me.txtDocSupplier.Size = New System.Drawing.Size(104, 20)
			Me.txtDocSupplier.TabIndex = 98
			Me.txtDocSupplier.Tag = "11"
			'
			'cmbConceptNotes
			'
			Me.cmbConceptNotes.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
			Me.cmbConceptNotes.ItemHeight = 13
			Me.cmbConceptNotes.Location = New System.Drawing.Point(102, 16)
			Me.cmbConceptNotes.Name = "cmbConceptNotes"
			Me.cmbConceptNotes.Size = New System.Drawing.Size(234, 21)
			Me.cmbConceptNotes.TabIndex = 96
			Me.cmbConceptNotes.Tag = "9"
			'
			'Label14
			'
			Me.Label14.AutoSize = True
			Me.Label14.Location = New System.Drawing.Point(8, 72)
			Me.Label14.Name = "Label14"
			Me.Label14.Size = New System.Drawing.Size(47, 13)
			Me.Label14.TabIndex = 105
			Me.Label14.Text = "Tercero:"
			'
			'Label15
			'
			Me.Label15.AutoSize = True
			Me.Label15.Location = New System.Drawing.Point(8, 19)
			Me.Label15.Name = "Label15"
			Me.Label15.Size = New System.Drawing.Size(59, 13)
			Me.Label15.TabIndex = 102
			Me.Label15.Text = "Concepto :"
			'
			'Label17
			'
			Me.Label17.AutoSize = True
			Me.Label17.Location = New System.Drawing.Point(8, 46)
			Me.Label17.Name = "Label17"
			Me.Label17.Size = New System.Drawing.Size(37, 13)
			Me.Label17.TabIndex = 103
			Me.Label17.Text = "Valor :"
			'
			'GroupBox10
			'
			Me.GroupBox10.Controls.Add(Me.dtpDateNote)
			Me.GroupBox10.Controls.Add(Me.Label18)
			Me.GroupBox10.Controls.Add(Me.VlrTasas)
			Me.GroupBox10.Controls.Add(Me.lblTasas)
			Me.GroupBox10.Controls.Add(Me.cboMoneda)
			Me.GroupBox10.Controls.Add(Me.NameSupplier)
			Me.GroupBox10.Controls.Add(Me.Label21)
			Me.GroupBox10.Controls.Add(Me.Label22)
			Me.GroupBox10.Controls.Add(Me.btnSupplier)
			Me.GroupBox10.Controls.Add(Me.Label23)
			Me.GroupBox10.Controls.Add(Me.txtIdentificacion)
			Me.GroupBox10.Location = New System.Drawing.Point(8, 8)
			Me.GroupBox10.Name = "GroupBox10"
			Me.GroupBox10.Size = New System.Drawing.Size(807, 72)
			Me.GroupBox10.TabIndex = 0
			Me.GroupBox10.TabStop = False
			'
			'dtpDateNote
			'
			Me.dtpDateNote.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
			Me.dtpDateNote.Location = New System.Drawing.Point(163, 40)
			Me.dtpDateNote.Name = "dtpDateNote"
			Me.dtpDateNote.Size = New System.Drawing.Size(120, 20)
			Me.dtpDateNote.TabIndex = 93
			'
			'Label18
			'
			Me.Label18.AutoSize = True
			Me.Label18.Location = New System.Drawing.Point(318, 16)
			Me.Label18.Name = "Label18"
			Me.Label18.Size = New System.Drawing.Size(50, 13)
			Me.Label18.TabIndex = 92
			Me.Label18.Text = "Nombre :"
			'
			'VlrTasas
			'
			Me.VlrTasas.Location = New System.Drawing.Point(684, 37)
			Me.VlrTasas.Name = "VlrTasas"
			Me.VlrTasas.Size = New System.Drawing.Size(72, 20)
			Me.VlrTasas.TabIndex = 5
			'
			'lblTasas
			'
			Me.lblTasas.AutoSize = True
			Me.lblTasas.Location = New System.Drawing.Point(518, 40)
			Me.lblTasas.Name = "lblTasas"
			Me.lblTasas.Size = New System.Drawing.Size(90, 13)
			Me.lblTasas.TabIndex = 90
			Me.lblTasas.Text = "Tasa de Cambio :"
			'
			'cboMoneda
			'
			Me.cboMoneda.ItemHeight = 13
			Me.cboMoneda.Location = New System.Drawing.Point(452, 40)
			Me.cboMoneda.Name = "cboMoneda"
			Me.cboMoneda.Size = New System.Drawing.Size(56, 21)
			Me.cboMoneda.TabIndex = 6
			'
			'NameSupplier
			'
			Me.NameSupplier.AutoSize = True
			Me.NameSupplier.Location = New System.Drawing.Point(444, 16)
			Me.NameSupplier.Name = "NameSupplier"
			Me.NameSupplier.Size = New System.Drawing.Size(0, 13)
			Me.NameSupplier.TabIndex = 89
			'
			'Label21
			'
			Me.Label21.AutoSize = True
			Me.Label21.Location = New System.Drawing.Point(16, 16)
			Me.Label21.Name = "Label21"
			Me.Label21.Size = New System.Drawing.Size(98, 13)
			Me.Label21.TabIndex = 82
			Me.Label21.Text = "Codigo Proveedor :"
			'
			'Label22
			'
			Me.Label22.AutoSize = True
			Me.Label22.Location = New System.Drawing.Point(16, 40)
			Me.Label22.Name = "Label22"
			Me.Label22.Size = New System.Drawing.Size(43, 13)
			Me.Label22.TabIndex = 81
			Me.Label22.Text = "Fecha :"
			'
			'btnSupplier
			'
			Me.btnSupplier.Location = New System.Drawing.Point(289, 16)
			Me.btnSupplier.Name = "btnSupplier"
			Me.btnSupplier.Size = New System.Drawing.Size(24, 21)
			Me.btnSupplier.TabIndex = 3
			Me.btnSupplier.Text = "..."
			'
			'Label23
			'
			Me.Label23.AutoSize = True
			Me.Label23.Location = New System.Drawing.Point(318, 40)
			Me.Label23.Name = "Label23"
			Me.Label23.Size = New System.Drawing.Size(52, 13)
			Me.Label23.TabIndex = 84
			Me.Label23.Text = "Moneda :"
			'
			'txtIdentificacion
			'
			Me.txtIdentificacion.Location = New System.Drawing.Point(163, 16)
			Me.txtIdentificacion.Name = "txtIdentificacion"
			Me.txtIdentificacion.Size = New System.Drawing.Size(120, 20)
			Me.txtIdentificacion.TabIndex = 2
			'
			'Tabprint
			'
			Me.Tabprint.Controls.Add(Me.btnExportar)
			Me.Tabprint.Controls.Add(Me.Button1)
			Me.Tabprint.Controls.Add(Me.PrintViewer)
			Me.Tabprint.Location = New System.Drawing.Point(4, 22)
			Me.Tabprint.Name = "Tabprint"
			Me.Tabprint.Size = New System.Drawing.Size(834, 654)
			Me.Tabprint.TabIndex = 2
			Me.Tabprint.Text = "Vista de Impresión"
			'
			'btnExportar
			'
			Me.btnExportar.FlatStyle = System.Windows.Forms.FlatStyle.Popup
			Me.btnExportar.Image = CType(resources.GetObject("btnExportar.Image"), System.Drawing.Image)
			Me.btnExportar.Location = New System.Drawing.Point(192, 8)
			Me.btnExportar.Name = "btnExportar"
			Me.btnExportar.Size = New System.Drawing.Size(32, 24)
			Me.btnExportar.TabIndex = 5
			'
			'Button1
			'
			Me.Button1.FlatStyle = System.Windows.Forms.FlatStyle.Popup
			Me.Button1.ImageIndex = 11
			Me.Button1.ImageList = Me.imgListToolBar
			Me.Button1.Location = New System.Drawing.Point(232, 8)
			Me.Button1.Name = "Button1"
			Me.Button1.Size = New System.Drawing.Size(32, 24)
			Me.Button1.TabIndex = 4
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
			Me.PrintViewer.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
			Or System.Windows.Forms.AnchorStyles.Left) _
			Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
			Me.PrintViewer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
			Me.PrintViewer.Cursor = System.Windows.Forms.Cursors.Default
			Me.PrintViewer.DisplayBackgroundEdge = False
			Me.PrintViewer.Location = New System.Drawing.Point(8, 7)
			Me.PrintViewer.Name = "PrintViewer"
			Me.PrintViewer.SelectionFormula = ""
			Me.PrintViewer.ShowCloseButton = False
			Me.PrintViewer.ShowExportButton = False
			Me.PrintViewer.ShowGroupTreeButton = False
			Me.PrintViewer.ShowPrintButton = False
			Me.PrintViewer.ShowRefreshButton = False
			Me.PrintViewer.Size = New System.Drawing.Size(818, 641)
			Me.PrintViewer.TabIndex = 3
			Me.PrintViewer.ViewTimeSelectionFormula = ""
			'
			'ImageListControl
			'
			Me.ImageListControl.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit
			Me.ImageListControl.ImageSize = New System.Drawing.Size(16, 16)
			Me.ImageListControl.TransparentColor = System.Drawing.Color.Transparent
			'
			'frmNotesCxpD
			'
			Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
			Me.Controls.Add(Me.tbListNotes)
			Me.Controls.Add(Me.grOtherIt)
			Me.Name = "frmNotesCxpD"
			Me.Size = New System.Drawing.Size(835, 736)
			Me.Controls.SetChildIndex(Me.grOtherIt, 0)
			Me.Controls.SetChildIndex(Me.tbListNotes, 0)
			Me.grOtherIt.ResumeLayout(False)
			Me.grOtherIt.PerformLayout()
			CType(Me.dtgrOthernote, System.ComponentModel.ISupportInitialize).EndInit()
			CType(Me.dtgrNote, System.ComponentModel.ISupportInitialize).EndInit()
			Me.tbListNotes.ResumeLayout(False)
			Me.TabPage1.ResumeLayout(False)
			CType(Me.grdListNotes, System.ComponentModel.ISupportInitialize).EndInit()
			Me.TabPage2.ResumeLayout(False)
			Me.GroupBox7.ResumeLayout(False)
			Me.GroupBox8.ResumeLayout(False)
			Me.GroupBox6.ResumeLayout(False)
			Me.GroupBox6.PerformLayout()
			Me.GroupBox9.ResumeLayout(False)
			Me.GroupBox9.PerformLayout()
			Me.GroupBox10.ResumeLayout(False)
			Me.GroupBox10.PerformLayout()
			Me.Tabprint.ResumeLayout(False)
			Me.ResumeLayout(False)

		End Sub

#End Region

        Dim intThirdPartyID As Integer
        Dim dsLoadTypeNote As DataSet
        Dim NoteSuppliers As New DataSet
        Private LocalCoin() As Boolean
        Private intSigno As Integer
        Private intDato As Integer
        Private strTexto As String
        Private dsListSuppliers As DataSet
        Dim TotalNoteO As Decimal
        Dim dsNoteDetail As New DataSet
        Private mintRowCount As Integer
        Dim dsNoteCause As DataSet
        Private mintNotesID As Integer
        Private mstrNameF As String
        Private mstrNameL As String
        Private mstrDocum As String
        Private mstrNoteN As String
        Private mDate As Date
        Private mConcept As String
        Dim dsNote As DataSet
        'Dim mValor As Integer
        Dim mValor As Decimal
        Dim mMoneda As String
        Private mintThirdID As Integer
        Private mintSupplierID As Integer
        Private datInitial As Date
        Private datInitial1 As Date
        Private objDatabase As DataBaseCompV2.clsDbOperation
        Private objDateOfClosing As CountableMovement.clDateOfClosing

        Dim rptReport As New Integra_Report.Integra_report.ReportDocument

        Private Sub frmNotesCxP_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            gTlbDeActivateNavigation()
            gTlbDeActivatedEdition()
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
            gTlbSaveToolBarState(Me.Name)
            Call loadTRM()
            Call mLoadSupplier()
            Call CreateDs()
            Call LoadCoins()
            Call LoadTypesNote()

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
        End Sub
        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                    Call gFirstitem(Me.grdListNotes)
                Case 1 'Anterior
                    Call gPrevItem(Me.grdListNotes)
                Case 2 'Siguiente
                    Call gNextItem(Me.grdListNotes, mintRowCount)
                Case 3 'Ultimo
                    Call gLastItem(Me.grdListNotes, mintRowCount)
                Case 4 ' Buscar
                    Call Search()
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
                Case 5 'Nuevo
                    Call NewItem()
                Case 6 'Editar
                    'Call EditItem()
                    'Me.tabListDetail.SelectedTab = Me.tabNotesCredit
                Case 7 'Grabar
                    'Call SaveItem()
                Case 8 'Deshacer
                    'Me.tabListDetail.SelectedTab = Me.tabList
                    'Call UnddoItem()
                Case 9 'Borrar
                    Call DeleteItem()
                Case 10 'Salir
                    ''frmPrin = Me.MdiParent
                    '' frmPrin.tlbPrincipal.Buttons(0).Enabled = True
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub
        Private Sub loadTRM()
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

                VlrTasas.Text = objParameters.Item(objParameters.Count).Value
                VlrTasas.Text = Format(CDec(VlrTasas.Text), "###,###,###.00")
                'txtTRMA.Text = objParameters.Item(objParameters.Count).Value
                'vlrTasa.Text = objParameters.Item(objParameters.Count).Value
            Else
                Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            End If
        End Sub
        Private Sub mLoadSupplier()
            Dim objSuppliers As Suppliers.clsSuppliers

            Try
                objSuppliers = New Suppliers.clsSuppliers

                With objSuppliers
                    .UdlFileName = gstrBackOfficeUDLName
                    .ThirdPartyID = 0
                    .ThirdParty.DocumentNumber = "%"
                    .ThirdParty.FirstName = "%"
                    .ThirdParty.LastName = "%"
                    .ThirdParty.TravelAgencyBranchID = gintTravelAgencyBranchID
                    dsListSuppliers = .List
                End With
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                objSuppliers = Nothing
            End Try
        End Sub 'Carga lista de Proveedores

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
                        cboMoneda.Items.Add(drCoin("IATACODE"))
                        ReDim Preserve LocalCoin(i)
                        LocalCoin(i) = drCoin("islocal")
                        i += 1
                    Loop
                    objDb = Nothing

                    '        cboCoin.SelectedIndex = 0
                    For i = 0 To LocalCoin.GetUpperBound(0)
                        If LocalCoin(i) = True Then
                            cboMoneda.SelectedIndex = i
                        End If
                    Next
                Else
                    MessageBox.Show("Imposible Traer listado de Monedas", "Listado Monedas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
            Catch ex As Exception
                MessageBox.Show("Imposible Traer listado de Monedas", "Listado Monedas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try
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
            dtLoaditem.Columns.Add("ValuePenality", System.Type.GetType("System.Int32"))
            dtLoaditem.Columns.Add("ValueDescuentos", System.Type.GetType("System.Int32"))
            dtLoaditem.Columns.Add("SubProductId", System.Type.GetType("System.Int32"))
            dtLoaditem.Columns.Add("NameSub", System.Type.GetType("System.String"))
        End Function

        Private Function LoadTypesNote()
            Dim objNotes As New CXP.clsCXP
            objNotes.UdlFileName = gstrBackOfficeUDLName
            NoteSuppliers = New DataSet
            NoteSuppliers.Tables.Add("OtherNotes")
            NoteSuppliers.Tables(0).Columns.Add("Tipo")
            NoteSuppliers.Tables(0).Columns.Add("Valor")

            Try
                dsLoadTypeNote = objNotes.LoadConcepsNd()
                RemoveHandler cmbConceptNotes.SelectedIndexChanged, AddressOf cmbConceptNotes_SelectedIndexChanged
                If dsLoadTypeNote.Tables(0).Rows.Count > 0 Then
                    cmbConceptNotes.DataSource = dsLoadTypeNote.Tables(0)
                    cmbConceptNotes.DisplayMember = "Description"
                    cmbConceptNotes.ValueMember = "ConceptId"
                End If
                AddHandler cmbConceptNotes.SelectedIndexChanged, AddressOf cmbConceptNotes_SelectedIndexChanged
            Catch ex As Exception
            End Try
            'Para que se dispare el evento
            Dim ev As Object
            cmbConceptNotes_SelectedIndexChanged(cmbConceptNotes, ev)
        End Function

        Private Function LoadOtherNote()
            dtgrNote.DataSource = NoteSuppliers.Tables(0)
            dtgrNote.TableStyles(0).MappingName = NoteSuppliers.Tables(0).TableName
            dtgrNote.TableStyles(0).GridColumnStyles(0).MappingName = "Tipo"
            dtgrNote.TableStyles(0).GridColumnStyles(1).MappingName = "Valor"
        End Function
        Private Function ClearOtherNote()
            cmbConceptNotes.Text = ""
            txtValorReg.Text = ""
            txtDocSupplier.Text = ""
            txtDocSupplier.Tag = 0
            lblNombre.Text = ""
        End Function

        Private Function SaveNoteDetail()

            Dim drSettlements() As DataRow
            drSettlements = dsLoadTypeNote.Tables(1).Select("ConceptID=" & cmbConceptNotes.SelectedValue)

            Dim drNote As DataRow
            drNote = dsNoteDetail.Tables(0).NewRow

            drNote.Item("Valor") = CDec(txtValorReg.Text) * intSigno
            drNote.Item("DebitCreditNoteId") = 0
            drNote.Item("NoteCauseId") = 7
            drNote.Item("ConceptId") = cmbConceptNotes.SelectedValue
            drNote.Item("SettlementId") = 0

            'Tomo proveedor para la contabilizacion
            If txtDocSupplier.Enabled Then
                drNote.Item("ThirdPartyId") = txtDocSupplier.Tag
            End If
            dsNoteDetail.Tables("Items").Rows.Add(drNote)
        End Function

        Private Function NewItem()
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
            Me.tbListNotes.SelectedTab = Me.TabPage2
            LoadTypesNote()
            'LoadCoins()
            ''ClearFormsNotes()
        End Function

        Private Sub Search()
            Dim objfrmLoadNote As frmSearchSupplierNotesDeb
            objfrmLoadNote = New frmSearchSupplierNotesDeb
            objfrmLoadNote.ShowDialog()
            If objfrmLoadNote.SearchOk = True Then
                grdListNotes.DataSource = objfrmLoadNote.dsNotes.Tables(0)
                grdListNotes.TableStyles(0).MappingName = objfrmLoadNote.dsNotes.Tables(0).TableName
                grdListNotes.TableStyles(0).GridColumnStyles(0).MappingName = "Id"
                grdListNotes.TableStyles(0).GridColumnStyles(1).MappingName = "NoteNumber"
                grdListNotes.TableStyles(0).GridColumnStyles(2).MappingName = "Tipo"
                grdListNotes.TableStyles(0).GridColumnStyles(3).MappingName = "NoteDate"
                grdListNotes.TableStyles(0).GridColumnStyles(4).MappingName = "Value"
                grdListNotes.TableStyles(0).GridColumnStyles(5).MappingName = "FirstName"
                grdListNotes.TableStyles(0).GridColumnStyles(6).MappingName = "LastName"
                grdListNotes.TableStyles(0).GridColumnStyles(7).MappingName = "DocumentNumber"
                grdListNotes.TableStyles(0).GridColumnStyles(8).MappingName = "Name"
                grdListNotes.TableStyles(0).GridColumnStyles(9).MappingName = "Coin"
                dsNoteCause = objfrmLoadNote.dsNotes
                btnImprimir.Visible = True
            End If
            objfrmLoadNote = Nothing
        End Sub


        Private Sub btnAccept_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAccept.Click
            Dim ValueRegis As Decimal
            If txtValorReg.Text < 0 Then
                MessageBox.Show("El valor de la nota no pueder ser Negativo. Por favor Revise!", "Notas Débito ", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Else

                If txtDocSupplier.Enabled Then
                    If txtDocSupplier.Tag = 0 Then
                        MessageBox.Show("Debe seleccionar un Tercero" & vbNewLine & _
                        "El concepto seleccionado requiere datos de un Tercero para su contabilizacion", "Otras Notas Crédito", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        Exit Sub
                    End If
                End If

                If cmbConceptNotes.SelectedValue = 0 Then
                    MessageBox.Show("Debe seleccionar un Concepto" & vbNewLine & _
                                    "Por favor revise la configuracion de los conceptos, No hay creados para Notas Débito de Proveedores", "Otras Notas Débito", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    Exit Sub
                End If

                Dim decTRM As Decimal
                If Not String.IsNullOrEmpty(VlrTasas.Text) Then
                    If Decimal.TryParse(VlrTasas.Text, decTRM) Then
                        If decTRM = 0 Then
                            MessageBox.Show("El valor de la TRM debe ser mayor a cero (0).")
                            Exit Sub
                        End If
                    Else
                        MessageBox.Show("El valor de la TRM sólo puede ser numérico.")
                        Exit Sub
                    End If
                Else
                    MessageBox.Show("Por favor ingrese el valor de la TRM.")
                    Exit Sub
                End If


                If txtValorReg.Text = "" Then
                    MessageBox.Show("No hay datos para agregar", "Notas Crédito Proveedores", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Else
                    If txtIdentificacion.Text = "" Or cboMoneda.Text = "" Then
                        MessageBox.Show("Falta incluir dato de Moneda o Código de Proveedor", "Notas Crédito Proveedores", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    Else
                        If txtValorReg.Text = 0 Then
                            MessageBox.Show("Falta incluir Valores", "Notas Crédito Proveedores", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        Else

                            Dim drNoteC As DataRow
                            drNoteC = NoteSuppliers.Tables("OtherNotes").NewRow
                            drNoteC.Item("Tipo") = cmbConceptNotes.Text
                            'drNoteC.Item("Valor") = txtValorReg.Text * intSigno
                            'drNoteC.Item("Valor") = Format(Val(drNoteC.Item("Valor")), "###,###,###.00")
                            drNoteC.Item("Valor") = Format(CDec(txtValorReg.Text * intSigno), "###,###,###.00")
                            NoteSuppliers.Tables("OtherNotes").Rows.Add(drNoteC)
                            lblValueNote.Visible = True
                            txtValueNote.Visible = True

                            ValueRegis = txtValorReg.Text * intSigno
                            TotalNoteO = TotalNoteO + ValueRegis
                            txtValueNote.Text = Format(TotalNoteO, "###,###,###.00")
                            ''txtValueNotaTo.Text = Format(TotalNoteO, "###,###,###.00")

                            ' Se deshabilita encabezado de nota
                            txtIdentificacion.Enabled = False
                            btnbuscaTercero.Enabled = False
                            cboMoneda.Enabled = False
                            dtpDateNote.Enabled = False

                            ' Se habilita botones de Grabar y Cancelar
                            btnSaveNote.Enabled = True
                            btnNoteCancel.Enabled = True
                            Call SaveNoteDetail()
                            Call LoadOtherNote()
                            Call ClearOtherNote()
                        End If
                    End If
                End If
            End If
        End Sub

        Private Sub btnSupplier_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSupplier.Click
            Dim objSuppliers As New Suppliers.clsSuppliers
            Dim ofrmSearch As New frmCustomerSearch
            ofrmSearch.ThirdPartyTypeID = 2
            ofrmSearch.ShowDialog()
            If ofrmSearch.OK Then
                objSuppliers = ofrmSearch.Supplier
                NameSupplier.Text = ofrmSearch.ThirdPartyName
                txtIdentificacion.Text = objSuppliers.ThirdParty.DocumentNumber
                NameSupplier.Tag = ofrmSearch.SupplierID
                intThirdPartyID = objSuppliers.ThirdPartyID
            End If
            ofrmSearch = Nothing
        End Sub

        Private Sub cmbConceptNotes_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmbConceptNotes.SelectedIndexChanged
            Dim intConceptId As Integer
            Dim signo As String
            Const SUPPLIERCONCEPTS_TABLE As Int16 = 2
            Dim drRows As DataRow()
            Dim drRowsSig As DataRow()
            txtDocSupplier.Tag = 0
            intConceptId = cmbConceptNotes.SelectedValue
            drRows = dsLoadTypeNote.Tables(SUPPLIERCONCEPTS_TABLE).Select("ConceptId=" & intConceptId)
            drRowsSig = dsLoadTypeNote.Tables(0).Select("ConceptId=" & intConceptId)

            If drRowsSig.GetLength(0) > 0 Then
                signo = drRowsSig(0).Item("Sign")
                intSigno = signo & "1"
            End If

            If drRows.GetLength(0) > 0 Then

                Select Case drRows(0).Item("ThirdPartyTypeID")
                    Case 1
                        strTexto = "Clientes"
                        intDato = 1
                    Case 2
                        strTexto = "Proveedores"
                        intDato = 2
                    Case 3
                        strTexto = "Tiqueteadores"
                        intDato = 3
                    Case 4
                        strTexto = "Vendedores"
                        intDato = 4
                    Case 5
                        strTexto = "Empleados Administrativos"
                        intDato = 5
                End Select
                txtDocSupplier.Text = ""
                lblNombre.Text = ""
                txtDocSupplier.Enabled = True
                btnbuscaTercero.Enabled = True
            Else
                txtDocSupplier.Text = ""
                lblNombre.Text = ""
                ''txtSupplierName.Text = ""
                txtDocSupplier.Enabled = False
                btnbuscaTercero.Enabled = False
            End If
        End Sub

        Private Sub btnbuscaTercero_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnbuscaTercero.Click
            Dim objFormSerachCustomer As New frmCustomerSearch
            objFormSerachCustomer.SearchName = strTexto
            objFormSerachCustomer.ThirdPartyTypeID = intDato
            objFormSerachCustomer.LastName = False
            objFormSerachCustomer.ShowDialog()
            If objFormSerachCustomer.OK = True Then
                Select Case intDato

                    Case 1
                        txtDocSupplier.Tag = objFormSerachCustomer.Customer.ThirdPartyID
                        txtDocSupplier.Text = objFormSerachCustomer.Customer.ThirdParty.DocumentNumber
                        lblNombre.Text = objFormSerachCustomer.ThirdPartyName
                    Case 2
                        txtDocSupplier.Tag = objFormSerachCustomer.Supplier.ThirdPartyID
                        txtDocSupplier.Text = objFormSerachCustomer.Supplier.ThirdParty.DocumentNumber
                        lblNombre.Text = objFormSerachCustomer.ThirdPartyName
                    Case 3
                        txtDocSupplier.Tag = objFormSerachCustomer.Employee.ThirdPartyID
                        txtDocSupplier.Text = objFormSerachCustomer.Employee.ThirdParty.DocumentNumber
                        lblNombre.Text = objFormSerachCustomer.ThirdPartyName
                    Case 4
                        txtDocSupplier.Tag = objFormSerachCustomer.Employee.ThirdPartyID
                        txtDocSupplier.Text = objFormSerachCustomer.Employee.ThirdParty.DocumentNumber
                        lblNombre.Text = objFormSerachCustomer.ThirdPartyName
                    Case 5
                        txtDocSupplier.Tag = objFormSerachCustomer.ThridPartyID
                        txtDocSupplier.Text = objFormSerachCustomer.ThridParty.DocumentNumber
                        lblNombre.Text = objFormSerachCustomer.ThirdPartyName
                End Select
            Else
                txtDocSupplier.Tag = 0
                txtDocSupplier.Text = ""
                lblNombre.Text = ""
            End If
            objFormSerachCustomer = Nothing
        End Sub

        Private Sub txtIdentificacion_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtIdentificacion.Leave
            '''Dim objCustomer As Customer.clsCustomer
            '''objCustomer = New Customer.clsCustomer
            '''If Len(txtIdentificacion.Text) > 2 Then
            '''    Try
            '''        With objCustomer
            '''            .UdlFileName = gstrBackOfficeUDLName
            '''            .ThirdParty.TravelAgencyBranchID = gintTravelAgencyBranchID
            '''            ''aqui
            '''            .ThirdParty.DocumentNumber = txtIdentificacion.Text
            '''            .ThirdParty.FirstName = "%"
            '''            .ThirdParty.LastName = "%"
            '''            .Load()
            '''            NameSupplier.Text = .ThirdParty.FirstName + " " + .ThirdParty.LastName
            '''            NameSupplier.Tag = objCustomer.ID
            '''            intThirdPartyID = objCustomer.ThirdPartyID
            '''        End With
            '''    Catch ex As Exception
            '''        'ClearCustomerBoxes()
            '''        MessageBox.Show("Cliente no encontrado", "Otras Notas Crédito", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            '''    End Try
            '''End If
        End Sub

        Private Sub btnSaveNote_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSaveNote.Click
            If Me.dtpDateNote.Value < datInitial1 Then
                MsgBox("¡Ya se realizó el cierre Contable no se puede hacer la nota debito esa fecha!")
                Exit Sub
            End If

            Dim frmDoc As frmAfectaD
            frmDoc = New frmAfectaD
            frmDoc.blnFactura = True
            frmDoc.NoteValue = CDec(TotalNoteO)
            frmDoc.NoteCause = 4
            frmDoc.Customerid = NameSupplier.Tag
            ''frmDoc.Customerid = lblNameCustomer.Tag
            frmDoc.NameCustomer = NameSupplier.Text
            ''frmDoc.NameCustomer = lblNameCustomer.Text
            ''frmDoc.DateNote = dtpDateNoteO.Value
            frmDoc.DateNote = dtpDateNote.Value
            ''frmDoc.IdThirparty = intThirdPartyID
            frmDoc.IdThirparty = intThirdPartyID
            ''frmDoc.CoinIata = cboCoin.Text
            frmDoc.CoinIata = cboMoneda.Text
            ''frmDoc.Ticket = dsNoteDetail.Tables("Items")
            frmDoc.Ticket = dsNoteDetail.Tables("Items")
            ''frmDocs.Ticket = dsNoteDetail.Tables(0)
            'frmDoc.MdiParent = Me.MdiParent

            If Len(Trim(VlrTasas.Text)) <> 0 Then
                frmDoc.TRM = CDec(VlrTasas.Text)
            Else
                frmDoc.TRM = 1

            End If
            frmDoc.Show()
            Me.Hide()

        End Sub


        Private Sub grdListNotes_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles grdListNotes.DoubleClick
            TabPage2.Visible = True
            ''tabListDetail.Visible = True
            If Not IsNothing(Me.grdListNotes.CurrentCell) Then
                mintNotesID = Me.grdListNotes.Item(Me.grdListNotes.CurrentCell.RowNumber, 0)
                mstrNoteN = Me.grdListNotes.Item(Me.grdListNotes.CurrentCell.RowNumber, 1)
                mDate = Me.grdListNotes.Item(Me.grdListNotes.CurrentCell.RowNumber, 3)
                mValor = Me.grdListNotes.Item(Me.grdListNotes.CurrentCell.RowNumber, 4)
                mstrNameF = Me.grdListNotes.Item(Me.grdListNotes.CurrentCell.RowNumber, 5)
                mstrNameL = Me.grdListNotes.Item(Me.grdListNotes.CurrentCell.RowNumber, 6)
                mstrDocum = Me.grdListNotes.Item(Me.grdListNotes.CurrentCell.RowNumber, 7)
                mMoneda = Me.grdListNotes.Item(Me.grdListNotes.CurrentCell.RowNumber, 9)
                mConcept = dsNoteCause.Tables(0).Rows(Me.grdListNotes.CurrentCell.RowNumber).Item("NoteCauseId")

                'Call mLoadBasciTable()
                Me.tbListNotes.SelectedTab = Me.TabPage2
                ''Me.tabListDetail.SelectedTab = Me.tbViewDetailNote
                ''Call ClearDetailsNote()
                Call mLoadNotes()
            End If
        End Sub

        Private Sub grdListNotes_Navigate(ByVal sender As System.Object, ByVal ne As System.Windows.Forms.NavigateEventArgs) Handles grdListNotes.Navigate

        End Sub
        Private Sub ClearDetailsNote()
            'txtNote.Text = ""
            'txtName.Text = ""
            'txtIdenti.Text = ""
            'grdDetailNote.DataSource = Nothing
            'grItems.Controls.Clear()
            'grInvoice.DataSource = Nothing
        End Sub

        Private Sub mLoadNotes()
            '' Elkin
            Dim objNote As New CXP.clsCXP
            objNote.UdlFileName = gstrBackOfficeUDLName
            objNote.NoteCause = mConcept
            objNote.ID = mintNotesID
            dsNote = objNote.LoadNoteD()
            cmbConceptNotes.Enabled = False
            cboMoneda.Enabled = False
            txtValorReg.Enabled = False
            txtIdentificacion.Enabled = False
            txtDocSupplier.Enabled = False
            btnbuscaTercero.Enabled = False
            cmbConceptNotes.SelectedValue = mConcept
            cboMoneda.Text = mMoneda
            txtValorReg.Text = mValor
            txtValorReg.Text = Format(Val(txtValorReg.Text), "###,###,###.00")
            txtIdentificacion.Text = mstrDocum
            NameSupplier.Text = mstrNameF
            dtgrNote.DataSource = dsNote.Tables(0)
            dtgrNote.CaptionText = "Items Ingresados"
            dtgrNote.TableStyles(0).MappingName = dsNote.Tables(0).TableName
            dtgrNote.TableStyles(0).GridColumnStyles(0).MappingName = "Concepto"
            dtgrNote.TableStyles(0).GridColumnStyles(1).MappingName = "Valor"
        End Sub

        Private Sub txtValorReg_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtValorReg.LostFocus

            If Len(txtValorReg.Text) = 0 Then
                MessageBox.Show("Por favor digite el valor", "Notas Débito ", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Else
                txtValorReg.Text = Format(Val(txtValorReg.Text), "###,###,###.00")
            End If

        End Sub

        Private Sub btnImprimir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnImprimir.Click
            'Dim IdNote As Integer
            'Dim otConcep As String
            'Dim MontoLetras As String
            'Dim Montol As Decimal
            'Dim strCoin As String

            'If IsNothing(Me.grdListNotes.CurrentCell.RowNumber) Then
            '    MessageBox.Show("No se ha seleccionado ningun elemento de la Lista", "Impresión Notas Crédito", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            'Else
            '    IdNote = dsNoteCause.Tables(0).Rows(Me.grdListNotes.CurrentCell.RowNumber).Item("Id")
            '    otConcep = dsNoteCause.Tables(0).Rows(Me.grdListNotes.CurrentCell.RowNumber).Item("Tipo")
            '    Montol = dsNoteCause.Tables(0).Rows(Me.grdListNotes.CurrentCell.RowNumber).Item("Value")
            '    strCoin = dsNoteCause.Tables(0).Rows(Me.grdListNotes.CurrentCell.RowNumber).Item("Coin")

            '    MontoLetras = ValorLetras(Montol, strCoin)
            '    PrintNote(IdNote, otConcep, MontoLetras)
            'End If
            '<--MArio-->
            Dim enResult As Windows.Forms.DialogResult
            Dim ofrmPrintRC As FrmPrintNotesRange
            Dim RCNumber As String
            Dim InitNote As String
            Dim FinalNote As String

            Dim otConcep As String


            If grdListNotes.VisibleRowCount > 0 Then

                enResult = MessageBox.Show("Desea imprimir un rango de Notas Débito?" & vbNewLine & _
                   "En caso contrario se imprimira la nota Débito actual", "Impresion Notas Débito", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

                If enResult = DialogResult.Yes Then 'Rango de Datos

                    ofrmPrintRC = New FrmPrintNotesRange
                    ofrmPrintRC.ShowDialog()

                    If ofrmPrintRC.Ok Then
                        PrintNote(ofrmPrintRC.InitialNumber, ofrmPrintRC.EndNumber, otConcep)

                    End If

                Else 'Recibo Especifico

                    If Not IsNothing(grdListNotes.CurrentCell) Then
                        RCNumber = grdListNotes.Item(grdListNotes.CurrentCell.RowNumber, 1)
                        ofrmPrintRC = New FrmPrintNotesRange

                        With ofrmPrintRC
                            .InitialNumber = RCNumber
                            .txtFromNumber.ReadOnly = True
                            .EndNumber = RCNumber
                            .txttoNumber.ReadOnly = True
                        End With


                        ofrmPrintRC.Refresh()
                        ofrmPrintRC.ShowDialog()

                        If ofrmPrintRC.Ok Then
                            InitNote = ofrmPrintRC.InitialNumber
                            FinalNote = ofrmPrintRC.EndNumber
                            otConcep = dsNoteCause.Tables(0).Rows(Me.grdListNotes.CurrentCell.RowNumber).Item("Tipo")
                            PrintNote(InitNote, FinalNote, otConcep)


                        End If

                    Else

                        MessageBox.Show("No se encontro el recibo seleccionado", "Impresion de recibos", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)

                    End If

                End If

            End If

            '<--fin Mario-->
        End Sub
        'Private Function PrintNote(ByVal InitNote As Integer, ByVal FinalNote As Integer, ByVal otConcep As String)
        Private Function PrintNote(ByVal InitNote As String, ByVal FinalNote As String, ByVal otConcep As String)

            Dim rReport As New Integra_Report.Integra_report.ReportDocument
            Dim rptReport As New CrystalDecisions.CrystalReports.Engine.ReportDocument
            Dim oCrParam As New CrystalDecisions.Shared.ParameterField
            Dim MyTable As CrystalDecisions.CrystalReports.Engine.Table
            Dim myLogin As CrystalDecisions.Shared.TableLogOnInfo

            'application.LocalUserAppDataPath

            Try
                rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" &  "\Cxp\NotesSupplierDeb.rpt")
                rptReport.SetParameterValue("@InitialNoteNumber", InitNote)
                rptReport.SetParameterValue("@FinalNoteNumber", FinalNote)
                rptReport.SetParameterValue("@TravelAgyBranchId", gintTravelAgencyBranchID)

                For Each MyTable In rptReport.Database.Tables
                    myLogin = MyTable.LogOnInfo
                    myLogin.ConnectionInfo.Password = gstrDBPassword
                    myLogin.ConnectionInfo.UserID = gstrDBUser
                    MyTable.ApplyLogOnInfo(myLogin)
                Next

            Catch ex As Exception
                MessageBox.Show("Imposible Generar Reporte", "Notas Débito Proveedores", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try

            PrintDocument(rptReport)

        End Function

        '   
        ' Function PrintDocument
        ' Obj: Obtener la vista preliminar del reporte a imprimir 
        ' report: Reporte a imprimir
        '
        Private Function PrintDocument(ByVal Report As CrystalDecisions.CrystalReports.Engine.ReportDocument)
            Dim PaperDefault As New PrintDocument
            Me.PrintViewer.ReportSource = Report
            Me.tbListNotes.SelectedTab = Me.Tabprint
            Me.Refresh()
        End Function

        Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
            Dim PaperDefault As New PrintDocument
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
                    If MsgBox("No existe el papel definido para impresión, o este no esta como defecto " & _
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

        Private Sub VlrTasas_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles VlrTasas.TextChanged

        End Sub

        Private Sub txtValorReg_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtValorReg.TextChanged

        End Sub

        Private Sub VlrTasas_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles VlrTasas.LostFocus
            Try
                Dim decTRM As Decimal
                If Not String.IsNullOrEmpty(VlrTasas.Text) Then
                    If Decimal.TryParse(VlrTasas.Text, decTRM) Then
                        If decTRM > 0 Then
                            VlrTasas.Text = Format(CDec(VlrTasas.Text), "###,###,###.00") 'Modificacion rfa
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
        Private Overloads Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
            Dim oParam = New SqlClient.SqlParameter
            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)
        End Function

        Private Sub txtIdentificacion_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtIdentificacion.TextChanged

        End Sub

        Private Sub txtIdentificacion_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtIdentificacion.LostFocus
            Dim dsclient As DataSet
            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.SPName = "sp_ListProveedor"
            objParameters = New Collection
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            Dim DocumentNumber As String
            DocumentNumber = Me.txtIdentificacion.Text
            AddParameter("@strDocumentNumber", DbType.String, DocumentNumber, ParameterDirection.Input)
            AddParameter("@strFirstName", DbType.String, "%%", ParameterDirection.Input)
            AddParameter("@strLastName", DbType.String, "%%", ParameterDirection.Input)

            If objDatabase.ExecuteSP(objParameters) Then

                dsclient = objDatabase.Dataset

                If dsclient.Tables(0).Rows.Count = 0 Then   ' no existe el nit
                    ''btnSupplier_Clicl(oo, ii)
                    ''cmdSearch_Click(oo, ii)
                Else

                    Me.NameSupplier.Text = IIf(dsclient.Tables(0).Rows(0).Item("DocumentTypeId") <> 4, dsclient.Tables(0).Rows(0).Item("LastName") & " " &
                            dsclient.Tables(0).Rows(0).Item("FirstName"), dsclient.Tables(0).Rows(0).Item("FirstName"))
                    mintThirdID = dsclient.Tables(0).Rows(0).Item("ID")
                    NameSupplier.Tag = dsclient.Tables(0).Rows(0).Item("IDSUPPLIER")
                    ''''            intThirdPartyID = objSuppliers.ThirdPartyID
                    getSupplier()

                End If

            Else
            End If

            dsclient = Nothing
            ''mobjThridParty = Nothing
        End Sub
        Private Sub getSupplier()
            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.SPName = "sp_GetSupplierCXP"
            objParameters = New Collection
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

            AddParameter("@intId", DbType.Int32, mintThirdID, ParameterDirection.Input)
            AddParameter("@intSupplier", DbType.Int32, 0, ParameterDirection.InputOutput)

            If objDatabase.ExecuteSP(objParameters) Then

                mintSupplierID = objParameters.Item(2).Value

            Else

                Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
                   " " + objDatabase.ErrorDescription)
            End If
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
                MessageBox.Show("Imposible Exportar Reporte", "Cuentas Por Pagar", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try

        End Sub

        Private Sub DeleteItem()
            Dim vResult As MsgBoxResult


            If Me.grdListNotes.CurrentRowIndex = -1 Then
                'MsgBox("No existen notas a anular", MsgBoxStyle.Critical)
                MessageBox.Show("No existen notas para anular", "Anulación de Notas de Proveedores", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            If ClosingContable(Me.grdListNotes.Item(Me.grdListNotes.CurrentRowIndex, 3)) = False Then
                MessageBox.Show("No se puede anular la nota. Existe cierre Contable", "Anulación de Notas de Proveedores", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            vResult = MsgBox("¿Este proceso es irreversible, desea continuar?", MsgBoxStyle.YesNo, Me.Text)
            If vResult = MsgBoxResult.Yes Then

                Dim oNotes As Billing.clsNote
                oNotes = New Billing.clsNote
                oNotes.UdlFileName = gstrBackOfficeUDLName
                oNotes.Id = Me.grdListNotes.Item(Me.grdListNotes.CurrentRowIndex, 0)
                oNotes.NumberNote = Me.grdListNotes.Item(Me.grdListNotes.CurrentRowIndex, 1)
                oNotes.NoteCause = 7 'Notas dedito a Prov.

                If oNotes.CancelCXPNotes(gstrUsuario) Then
                    'aladino-----verificar este proceso...
                    MsgBox("Nota debito anulada exitosamente")
                    oNotes.UdlFileName = gstrBackOfficeUDLName
                    oNotes.TravelAgencyBranchId = gintTravelAgencyBranchID
                    oNotes.NoteType = Billing.clsNote.enNoteType.Debit
                    oNotes.NumberNote = Me.grdListNotes.Item(Me.grdListNotes.CurrentRowIndex, 1)
                    dsNoteCause = oNotes.ListCXPNote()

                    grdListNotes.DataSource = dsNoteCause.Tables(0)
                    grdListNotes.TableStyles(0).MappingName = dsNoteCause.Tables(0).TableName
                    grdListNotes.TableStyles(0).GridColumnStyles(0).MappingName = "Id"
                    grdListNotes.TableStyles(0).GridColumnStyles(1).MappingName = "NoteNumber"
                    grdListNotes.TableStyles(0).GridColumnStyles(2).MappingName = "Tipo"
                    grdListNotes.TableStyles(0).GridColumnStyles(3).MappingName = "NoteDate"
                    grdListNotes.TableStyles(0).GridColumnStyles(4).MappingName = "Value"
                    grdListNotes.TableStyles(0).GridColumnStyles(5).MappingName = "FirstName"
                    grdListNotes.TableStyles(0).GridColumnStyles(6).MappingName = "LastName"
                    grdListNotes.TableStyles(0).GridColumnStyles(7).MappingName = "DocumentNumber"
                    grdListNotes.TableStyles(0).GridColumnStyles(8).MappingName = "Name"
                    grdListNotes.TableStyles(0).GridColumnStyles(9).MappingName = "Coin"
                Else
                    MsgBox(oNotes.ErrorDescription)
                End If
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


    End Class
End Namespace

