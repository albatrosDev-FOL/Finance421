Imports CrystalDecisions.CrystalReports.Engine
Imports System
Imports DB_Component_V2
Imports System.Drawing.Printing
Imports CrystalDecisions.Shared
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.IO

Namespace CXP_IO
    Public Class frmNotesCxp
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
        Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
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
        Private WithEvents PrintViewer As CrystalDecisions.Windows.Forms.CrystalReportViewer
        Friend WithEvents Tabprint As System.Windows.Forms.TabPage
        Friend WithEvents imgListToolBar As System.Windows.Forms.ImageList
        Friend WithEvents Button1 As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents dtpDateNote As System.Windows.Forms.DateTimePicker
        Friend WithEvents grpFacturasAfectadas As System.Windows.Forms.GroupBox
        Friend WithEvents grdFacturasAfectadas As System.Windows.Forms.DataGrid
        Friend WithEvents DataGridTableStyle3 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn14 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn15 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents Panel2 As Panel
        Friend WithEvents Panel1 As Panel
        Friend WithEvents btnExportar As IntegraMenuUserC.uscIntegraBoton
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.components = New System.ComponentModel.Container()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmNotesCxp))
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
            Me.Panel2 = New System.Windows.Forms.Panel()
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
            Me.Panel1 = New System.Windows.Forms.Panel()
            Me.TabPage2 = New System.Windows.Forms.TabPage()
            Me.grpFacturasAfectadas = New System.Windows.Forms.GroupBox()
            Me.grdFacturasAfectadas = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle3 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn14 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn15 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.GroupBox7 = New System.Windows.Forms.GroupBox()
            Me.GroupBox8 = New System.Windows.Forms.GroupBox()
            Me.GroupBox9 = New System.Windows.Forms.GroupBox()
            Me.lblNombre = New IntegraMenuUserC.uscLabel()
            Me.txtValorReg = New System.Windows.Forms.TextBox()
            Me.txtDocSupplier = New System.Windows.Forms.TextBox()
            Me.cmbConceptNotes = New System.Windows.Forms.ComboBox()
            Me.Label14 = New IntegraMenuUserC.uscLabel()
            Me.Label15 = New IntegraMenuUserC.uscLabel()
            Me.Label17 = New IntegraMenuUserC.uscLabel()
            Me.GroupBox6 = New System.Windows.Forms.GroupBox()
            Me.btnNoteCancel = New IntegraMenuUserC.uscIntegraBoton()
            Me.lblValueNote = New IntegraMenuUserC.uscLabel()
            Me.txtValueNote = New System.Windows.Forms.TextBox()
            Me.btnSaveNote = New IntegraMenuUserC.uscIntegraBoton()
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
            Me.Panel2.SuspendLayout()
            CType(Me.grdListNotes, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.Panel1.SuspendLayout()
            Me.TabPage2.SuspendLayout()
            Me.grpFacturasAfectadas.SuspendLayout()
            CType(Me.grdFacturasAfectadas, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.GroupBox7.SuspendLayout()
            Me.GroupBox8.SuspendLayout()
            Me.GroupBox9.SuspendLayout()
            Me.GroupBox6.SuspendLayout()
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
            Me.grOtherIt.Location = New System.Drawing.Point(651, 586)
            Me.grOtherIt.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.grOtherIt.Name = "grOtherIt"
            Me.grOtherIt.Padding = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.grOtherIt.Size = New System.Drawing.Size(459, 167)
            Me.grOtherIt.TabIndex = 75
            Me.grOtherIt.TabStop = False
            Me.grOtherIt.Tag = "14"
            '
            'GroupBox2
            '
            Me.GroupBox2.Location = New System.Drawing.Point(-240, -73)
            Me.GroupBox2.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.GroupBox2.Name = "GroupBox2"
            Me.GroupBox2.Padding = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.GroupBox2.Size = New System.Drawing.Size(939, 314)
            Me.GroupBox2.TabIndex = 98
            Me.GroupBox2.TabStop = False
            '
            'btnCancelNote
            '
            Me.btnCancelNote.Enabled = False
            Me.btnCancelNote.Location = New System.Drawing.Point(373, 115)
            Me.btnCancelNote.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.btnCancelNote.Name = "btnCancelNote"
            Me.btnCancelNote.Size = New System.Drawing.Size(75, 30)
            Me.btnCancelNote.TabIndex = 13
            Me.btnCancelNote.Tag = "16"
            Me.btnCancelNote.Text = "Cancelar"
            '
            'lblValueNoteTo
            '
            Me.lblValueNoteTo.AutoSize = True
            Me.lblValueNoteTo.ForeColor = System.Drawing.SystemColors.ControlText
            Me.lblValueNoteTo.Location = New System.Drawing.Point(341, 52)
            Me.lblValueNoteTo.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblValueNoteTo.Name = "lblValueNoteTo"
            Me.lblValueNoteTo.Size = New System.Drawing.Size(79, 17)
            Me.lblValueNoteTo.TabIndex = 96
            Me.lblValueNoteTo.Text = "Valor Nota:"
            Me.lblValueNoteTo.Visible = False
            '
            'txtValueNotaTo
            '
            Me.txtValueNotaTo.Location = New System.Drawing.Point(299, 73)
            Me.txtValueNotaTo.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtValueNotaTo.Name = "txtValueNotaTo"
            Me.txtValueNotaTo.ReadOnly = True
            Me.txtValueNotaTo.Size = New System.Drawing.Size(127, 23)
            Me.txtValueNotaTo.TabIndex = 97
            Me.txtValueNotaTo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            Me.txtValueNotaTo.Visible = False
            '
            'dtgrOthernote
            '
            Me.dtgrOthernote.CaptionText = "Items Ingresados"
            Me.dtgrOthernote.DataMember = ""
            Me.dtgrOthernote.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.dtgrOthernote.Location = New System.Drawing.Point(11, 21)
            Me.dtgrOthernote.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.dtgrOthernote.Name = "dtgrOthernote"
            Me.dtgrOthernote.ReadOnly = True
            Me.dtgrOthernote.Size = New System.Drawing.Size(277, 136)
            Me.dtgrOthernote.TabIndex = 19
            '
            'btnSaveOtherNoteC
            '
            Me.btnSaveOtherNoteC.Enabled = False
            Me.btnSaveOtherNoteC.Location = New System.Drawing.Point(288, 115)
            Me.btnSaveOtherNoteC.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.btnSaveOtherNoteC.Name = "btnSaveOtherNoteC"
            Me.btnSaveOtherNoteC.Size = New System.Drawing.Size(75, 30)
            Me.btnSaveOtherNoteC.TabIndex = 12
            Me.btnSaveOtherNoteC.Tag = "15"
            Me.btnSaveOtherNoteC.Text = "Aceptar"
            '
            'dtgrNote
            '
            Me.dtgrNote.CaptionText = "Items Ingresados"
            Me.dtgrNote.DataMember = ""
            Me.dtgrNote.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.dtgrNote.Location = New System.Drawing.Point(11, 21)
            Me.dtgrNote.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.dtgrNote.Name = "dtgrNote"
            Me.dtgrNote.ReadOnly = True
            Me.dtgrNote.Size = New System.Drawing.Size(277, 136)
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
            Me.DataGridTextBoxColumn2.Format = "###,###,###.00"
            Me.DataGridTextBoxColumn2.FormatInfo = Nothing
            Me.DataGridTextBoxColumn2.HeaderText = "Valor"
            Me.DataGridTextBoxColumn2.Width = 75
            '
            'btnbuscaTercero
            '
            Me.btnbuscaTercero.Location = New System.Drawing.Point(277, 90)
            Me.btnbuscaTercero.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.btnbuscaTercero.Name = "btnbuscaTercero"
            Me.btnbuscaTercero.Size = New System.Drawing.Size(29, 26)
            Me.btnbuscaTercero.TabIndex = 99
            Me.btnbuscaTercero.Tag = "12"
            Me.btnbuscaTercero.Text = "..."
            Me.ToolTip1.SetToolTip(Me.btnbuscaTercero, "Hacer Busqueda de Terceros")
            '
            'btnAccept
            '
            Me.btnAccept.Location = New System.Drawing.Point(299, 129)
            Me.btnAccept.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.btnAccept.Name = "btnAccept"
            Me.btnAccept.Size = New System.Drawing.Size(149, 30)
            Me.btnAccept.TabIndex = 100
            Me.btnAccept.Tag = "13"
            Me.btnAccept.Text = "Adicionar Concepto"
            Me.ToolTip1.SetToolTip(Me.btnAccept, "Selecciona el concepto y lo lleva a la grilla")
            '
            'btnImprimir
            '
            Me.btnImprimir.Dock = System.Windows.Forms.DockStyle.Right
            Me.btnImprimir.Image = CType(resources.GetObject("btnImprimir.Image"), System.Drawing.Image)
            Me.btnImprimir.Location = New System.Drawing.Point(1120, 0)
            Me.btnImprimir.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.btnImprimir.Name = "btnImprimir"
            Me.btnImprimir.Size = New System.Drawing.Size(48, 37)
            Me.btnImprimir.TabIndex = 1
            Me.ToolTip1.SetToolTip(Me.btnImprimir, "Impresion de Documento Seleccionado")
            '
            'tbListNotes
            '
            Me.tbListNotes.Controls.Add(Me.TabPage1)
            Me.tbListNotes.Controls.Add(Me.TabPage2)
            Me.tbListNotes.Controls.Add(Me.Tabprint)
            Me.tbListNotes.Dock = System.Windows.Forms.DockStyle.Fill
            Me.tbListNotes.Location = New System.Drawing.Point(0, 59)
            Me.tbListNotes.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.tbListNotes.Name = "tbListNotes"
            Me.tbListNotes.SelectedIndex = 0
            Me.tbListNotes.Size = New System.Drawing.Size(1176, 728)
            Me.tbListNotes.TabIndex = 76
            '
            'TabPage1
            '
            Me.TabPage1.Controls.Add(Me.Panel2)
            Me.TabPage1.Controls.Add(Me.Panel1)
            Me.TabPage1.Location = New System.Drawing.Point(4, 26)
            Me.TabPage1.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.TabPage1.Name = "TabPage1"
            Me.TabPage1.Size = New System.Drawing.Size(1168, 698)
            Me.TabPage1.TabIndex = 0
            Me.TabPage1.Text = "Lista"
            '
            'Panel2
            '
            Me.Panel2.Controls.Add(Me.grdListNotes)
            Me.Panel2.Dock = System.Windows.Forms.DockStyle.Fill
            Me.Panel2.Location = New System.Drawing.Point(0, 0)
            Me.Panel2.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.Panel2.Name = "Panel2"
            Me.Panel2.Size = New System.Drawing.Size(1168, 661)
            Me.Panel2.TabIndex = 3
            '
            'grdListNotes
            '
            Me.grdListNotes.DataMember = ""
            Me.grdListNotes.Dock = System.Windows.Forms.DockStyle.Fill
            Me.grdListNotes.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdListNotes.Location = New System.Drawing.Point(0, 0)
            Me.grdListNotes.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.grdListNotes.Name = "grdListNotes"
            Me.grdListNotes.ReadOnly = True
            Me.grdListNotes.Size = New System.Drawing.Size(1168, 661)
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
            'Panel1
            '
            Me.Panel1.Controls.Add(Me.btnImprimir)
            Me.Panel1.Dock = System.Windows.Forms.DockStyle.Bottom
            Me.Panel1.Location = New System.Drawing.Point(0, 661)
            Me.Panel1.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.Panel1.Name = "Panel1"
            Me.Panel1.Size = New System.Drawing.Size(1168, 37)
            Me.Panel1.TabIndex = 2
            '
            'TabPage2
            '
            Me.TabPage2.Controls.Add(Me.grpFacturasAfectadas)
            Me.TabPage2.Controls.Add(Me.GroupBox7)
            Me.TabPage2.Location = New System.Drawing.Point(4, 26)
            Me.TabPage2.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.TabPage2.Name = "TabPage2"
            Me.TabPage2.Size = New System.Drawing.Size(1168, 698)
            Me.TabPage2.TabIndex = 1
            Me.TabPage2.Text = "Detalles"
            '
            'grpFacturasAfectadas
            '
            Me.grpFacturasAfectadas.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.grpFacturasAfectadas.Controls.Add(Me.grdFacturasAfectadas)
            Me.grpFacturasAfectadas.Location = New System.Drawing.Point(11, 327)
            Me.grpFacturasAfectadas.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.grpFacturasAfectadas.Name = "grpFacturasAfectadas"
            Me.grpFacturasAfectadas.Padding = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.grpFacturasAfectadas.Size = New System.Drawing.Size(1259, 351)
            Me.grpFacturasAfectadas.TabIndex = 78
            Me.grpFacturasAfectadas.TabStop = False
            Me.grpFacturasAfectadas.Text = "Facturas Afectadas"
            '
            'grdFacturasAfectadas
            '
            Me.grdFacturasAfectadas.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.grdFacturasAfectadas.DataMember = ""
            Me.grdFacturasAfectadas.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdFacturasAfectadas.Location = New System.Drawing.Point(8, 21)
            Me.grdFacturasAfectadas.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.grdFacturasAfectadas.Name = "grdFacturasAfectadas"
            Me.grdFacturasAfectadas.Size = New System.Drawing.Size(1243, 323)
            Me.grdFacturasAfectadas.TabIndex = 0
            Me.grdFacturasAfectadas.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle3})
            '
            'DataGridTableStyle3
            '
            Me.DataGridTableStyle3.DataGrid = Me.grdFacturasAfectadas
            Me.DataGridTableStyle3.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn14, Me.DataGridTextBoxColumn15})
            Me.DataGridTableStyle3.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn14
            '
            Me.DataGridTextBoxColumn14.Format = ""
            Me.DataGridTextBoxColumn14.FormatInfo = Nothing
            Me.DataGridTextBoxColumn14.HeaderText = "Numero"
            Me.DataGridTextBoxColumn14.Width = 150
            '
            'DataGridTextBoxColumn15
            '
            Me.DataGridTextBoxColumn15.Format = "###,###,###,###.00"
            Me.DataGridTextBoxColumn15.FormatInfo = Nothing
            Me.DataGridTextBoxColumn15.HeaderText = "Valor"
            Me.DataGridTextBoxColumn15.Width = 150
            '
            'GroupBox7
            '
            Me.GroupBox7.Controls.Add(Me.GroupBox8)
            Me.GroupBox7.Controls.Add(Me.GroupBox10)
            Me.GroupBox7.Location = New System.Drawing.Point(4, 1)
            Me.GroupBox7.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.GroupBox7.Name = "GroupBox7"
            Me.GroupBox7.Padding = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.GroupBox7.Size = New System.Drawing.Size(1265, 314)
            Me.GroupBox7.TabIndex = 76
            Me.GroupBox7.TabStop = False
            '
            'GroupBox8
            '
            Me.GroupBox8.Controls.Add(Me.GroupBox9)
            Me.GroupBox8.Controls.Add(Me.GroupBox6)
            Me.GroupBox8.Location = New System.Drawing.Point(11, 105)
            Me.GroupBox8.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.GroupBox8.Name = "GroupBox8"
            Me.GroupBox8.Padding = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.GroupBox8.Size = New System.Drawing.Size(1247, 199)
            Me.GroupBox8.TabIndex = 7
            Me.GroupBox8.TabStop = False
            Me.GroupBox8.Text = "Seleecion Conceptos"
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
            Me.GroupBox9.Location = New System.Drawing.Point(11, 21)
            Me.GroupBox9.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.GroupBox9.Name = "GroupBox9"
            Me.GroupBox9.Padding = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.GroupBox9.Size = New System.Drawing.Size(455, 167)
            Me.GroupBox9.TabIndex = 106
            Me.GroupBox9.TabStop = False
            Me.GroupBox9.Tag = "8"
            '
            'lblNombre
            '
            Me.lblNombre.AutoSize = True
            Me.lblNombre.Location = New System.Drawing.Point(12, 129)
            Me.lblNombre.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblNombre.Name = "lblNombre"
            Me.lblNombre.Size = New System.Drawing.Size(0, 17)
            Me.lblNombre.TabIndex = 106
            '
            'txtValorReg
            '
            Me.txtValorReg.Location = New System.Drawing.Point(131, 56)
            Me.txtValorReg.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtValorReg.Name = "txtValorReg"
            Me.txtValorReg.Size = New System.Drawing.Size(137, 23)
            Me.txtValorReg.TabIndex = 97
            Me.txtValorReg.Tag = "10"
            '
            'txtDocSupplier
            '
            Me.txtDocSupplier.Location = New System.Drawing.Point(131, 90)
            Me.txtDocSupplier.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtDocSupplier.Name = "txtDocSupplier"
            Me.txtDocSupplier.Size = New System.Drawing.Size(137, 23)
            Me.txtDocSupplier.TabIndex = 98
            Me.txtDocSupplier.Tag = "11"
            '
            'cmbConceptNotes
            '
            Me.cmbConceptNotes.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cmbConceptNotes.ItemHeight = 17
            Me.cmbConceptNotes.Location = New System.Drawing.Point(131, 21)
            Me.cmbConceptNotes.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.cmbConceptNotes.Name = "cmbConceptNotes"
            Me.cmbConceptNotes.Size = New System.Drawing.Size(305, 25)
            Me.cmbConceptNotes.TabIndex = 96
            Me.cmbConceptNotes.Tag = "9"
            '
            'Label14
            '
            Me.Label14.AutoSize = True
            Me.Label14.Location = New System.Drawing.Point(11, 94)
            Me.Label14.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label14.Name = "Label14"
            Me.Label14.Size = New System.Drawing.Size(62, 17)
            Me.Label14.TabIndex = 105
            Me.Label14.Text = "Tercero:"
            '
            'Label15
            '
            Me.Label15.AutoSize = True
            Me.Label15.Location = New System.Drawing.Point(11, 25)
            Me.Label15.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label15.Name = "Label15"
            Me.Label15.Size = New System.Drawing.Size(76, 17)
            Me.Label15.TabIndex = 102
            Me.Label15.Text = "Concepto :"
            '
            'Label17
            '
            Me.Label17.AutoSize = True
            Me.Label17.Location = New System.Drawing.Point(11, 60)
            Me.Label17.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label17.Name = "Label17"
            Me.Label17.Size = New System.Drawing.Size(49, 17)
            Me.Label17.TabIndex = 103
            Me.Label17.Text = "Valor :"
            '
            'GroupBox6
            '
            Me.GroupBox6.Controls.Add(Me.btnNoteCancel)
            Me.GroupBox6.Controls.Add(Me.lblValueNote)
            Me.GroupBox6.Controls.Add(Me.txtValueNote)
            Me.GroupBox6.Controls.Add(Me.dtgrNote)
            Me.GroupBox6.Controls.Add(Me.btnSaveNote)
            Me.GroupBox6.Location = New System.Drawing.Point(475, 21)
            Me.GroupBox6.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.GroupBox6.Name = "GroupBox6"
            Me.GroupBox6.Padding = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.GroupBox6.Size = New System.Drawing.Size(477, 167)
            Me.GroupBox6.TabIndex = 77
            Me.GroupBox6.TabStop = False
            Me.GroupBox6.Tag = "14"
            '
            'btnNoteCancel
            '
            Me.btnNoteCancel.Enabled = False
            Me.btnNoteCancel.Location = New System.Drawing.Point(379, 127)
            Me.btnNoteCancel.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.btnNoteCancel.Name = "btnNoteCancel"
            Me.btnNoteCancel.Size = New System.Drawing.Size(77, 30)
            Me.btnNoteCancel.TabIndex = 13
            Me.btnNoteCancel.Tag = "16"
            Me.btnNoteCancel.Text = "Cancelar"
            '
            'lblValueNote
            '
            Me.lblValueNote.AutoSize = True
            Me.lblValueNote.ForeColor = System.Drawing.SystemColors.ControlText
            Me.lblValueNote.Location = New System.Drawing.Point(296, 48)
            Me.lblValueNote.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblValueNote.Name = "lblValueNote"
            Me.lblValueNote.Size = New System.Drawing.Size(79, 17)
            Me.lblValueNote.TabIndex = 96
            Me.lblValueNote.Text = "Valor Nota:"
            Me.lblValueNote.Visible = False
            '
            'txtValueNote
            '
            Me.txtValueNote.Location = New System.Drawing.Point(296, 73)
            Me.txtValueNote.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtValueNote.Name = "txtValueNote"
            Me.txtValueNote.ReadOnly = True
            Me.txtValueNote.Size = New System.Drawing.Size(127, 23)
            Me.txtValueNote.TabIndex = 97
            Me.txtValueNote.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            Me.txtValueNote.Visible = False
            '
            'btnSaveNote
            '
            Me.btnSaveNote.Enabled = False
            Me.btnSaveNote.Location = New System.Drawing.Point(296, 127)
            Me.btnSaveNote.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.btnSaveNote.Name = "btnSaveNote"
            Me.btnSaveNote.Size = New System.Drawing.Size(75, 30)
            Me.btnSaveNote.TabIndex = 12
            Me.btnSaveNote.Tag = "15"
            Me.btnSaveNote.Text = "Aceptar"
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
            Me.GroupBox10.Location = New System.Drawing.Point(11, 10)
            Me.GroupBox10.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.GroupBox10.Name = "GroupBox10"
            Me.GroupBox10.Padding = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.GroupBox10.Size = New System.Drawing.Size(1247, 94)
            Me.GroupBox10.TabIndex = 1
            Me.GroupBox10.TabStop = False
            '
            'dtpDateNote
            '
            Me.dtpDateNote.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
            Me.dtpDateNote.Location = New System.Drawing.Point(219, 52)
            Me.dtpDateNote.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.dtpDateNote.Name = "dtpDateNote"
            Me.dtpDateNote.Size = New System.Drawing.Size(159, 23)
            Me.dtpDateNote.TabIndex = 93
            '
            'Label18
            '
            Me.Label18.AutoSize = True
            Me.Label18.Location = New System.Drawing.Point(427, 25)
            Me.Label18.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label18.Name = "Label18"
            Me.Label18.Size = New System.Drawing.Size(66, 17)
            Me.Label18.TabIndex = 92
            Me.Label18.Text = "Nombre :"
            '
            'VlrTasas
            '
            Me.VlrTasas.Location = New System.Drawing.Point(815, 48)
            Me.VlrTasas.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.VlrTasas.Name = "VlrTasas"
            Me.VlrTasas.Size = New System.Drawing.Size(95, 23)
            Me.VlrTasas.TabIndex = 5
            '
            'lblTasas
            '
            Me.lblTasas.AutoSize = True
            Me.lblTasas.Location = New System.Drawing.Point(625, 52)
            Me.lblTasas.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblTasas.Name = "lblTasas"
            Me.lblTasas.Size = New System.Drawing.Size(119, 17)
            Me.lblTasas.TabIndex = 90
            Me.lblTasas.Text = "Tasa de Cambio :"
            '
            'cboMoneda
            '
            Me.cboMoneda.ItemHeight = 17
            Me.cboMoneda.Location = New System.Drawing.Point(544, 48)
            Me.cboMoneda.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.cboMoneda.Name = "cboMoneda"
            Me.cboMoneda.Size = New System.Drawing.Size(73, 25)
            Me.cboMoneda.TabIndex = 6
            '
            'NameSupplier
            '
            Me.NameSupplier.AutoSize = True
            Me.NameSupplier.Location = New System.Drawing.Point(541, 25)
            Me.NameSupplier.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.NameSupplier.Name = "NameSupplier"
            Me.NameSupplier.Size = New System.Drawing.Size(0, 17)
            Me.NameSupplier.TabIndex = 89
            '
            'Label21
            '
            Me.Label21.AutoSize = True
            Me.Label21.Location = New System.Drawing.Point(21, 24)
            Me.Label21.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label21.Name = "Label21"
            Me.Label21.Size = New System.Drawing.Size(130, 17)
            Me.Label21.TabIndex = 82
            Me.Label21.Text = "Codigo Proveedor :"
            '
            'Label22
            '
            Me.Label22.AutoSize = True
            Me.Label22.Location = New System.Drawing.Point(21, 52)
            Me.Label22.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label22.Name = "Label22"
            Me.Label22.Size = New System.Drawing.Size(55, 17)
            Me.Label22.TabIndex = 81
            Me.Label22.Text = "Fecha :"
            '
            'btnSupplier
            '
            Me.btnSupplier.Location = New System.Drawing.Point(387, 20)
            Me.btnSupplier.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.btnSupplier.Name = "btnSupplier"
            Me.btnSupplier.Size = New System.Drawing.Size(32, 27)
            Me.btnSupplier.TabIndex = 3
            Me.btnSupplier.Text = "..."
            '
            'Label23
            '
            Me.Label23.AutoSize = True
            Me.Label23.Location = New System.Drawing.Point(427, 52)
            Me.Label23.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label23.Name = "Label23"
            Me.Label23.Size = New System.Drawing.Size(67, 17)
            Me.Label23.TabIndex = 84
            Me.Label23.Text = "Moneda :"
            '
            'txtIdentificacion
            '
            Me.txtIdentificacion.Location = New System.Drawing.Point(219, 22)
            Me.txtIdentificacion.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtIdentificacion.Name = "txtIdentificacion"
            Me.txtIdentificacion.Size = New System.Drawing.Size(159, 23)
            Me.txtIdentificacion.TabIndex = 2
            '
            'Tabprint
            '
            Me.Tabprint.Controls.Add(Me.btnExportar)
            Me.Tabprint.Controls.Add(Me.Button1)
            Me.Tabprint.Controls.Add(Me.PrintViewer)
            Me.Tabprint.Location = New System.Drawing.Point(4, 26)
            Me.Tabprint.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.Tabprint.Name = "Tabprint"
            Me.Tabprint.Size = New System.Drawing.Size(1168, 680)
            Me.Tabprint.TabIndex = 2
            Me.Tabprint.Text = "Vista de Impresión"
            '
            'btnExportar
            '
            Me.btnExportar.FlatStyle = System.Windows.Forms.FlatStyle.Popup
            Me.btnExportar.Image = CType(resources.GetObject("btnExportar.Image"), System.Drawing.Image)
            Me.btnExportar.Location = New System.Drawing.Point(504, 4)
            Me.btnExportar.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.btnExportar.Name = "btnExportar"
            Me.btnExportar.Size = New System.Drawing.Size(43, 31)
            Me.btnExportar.TabIndex = 4
            '
            'Button1
            '
            Me.Button1.FlatStyle = System.Windows.Forms.FlatStyle.Popup
            Me.Button1.ImageIndex = 11
            Me.Button1.ImageList = Me.imgListToolBar
            Me.Button1.Location = New System.Drawing.Point(453, 4)
            Me.Button1.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.Button1.Name = "Button1"
            Me.Button1.Size = New System.Drawing.Size(43, 31)
            Me.Button1.TabIndex = 3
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
            Me.PrintViewer.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.PrintViewer.Name = "PrintViewer"
            Me.PrintViewer.SelectionFormula = ""
            Me.PrintViewer.ShowCloseButton = False
            Me.PrintViewer.ShowExportButton = False
            Me.PrintViewer.ShowGroupTreeButton = False
            Me.PrintViewer.ShowPrintButton = False
            Me.PrintViewer.ShowRefreshButton = False
            Me.PrintViewer.Size = New System.Drawing.Size(1168, 680)
            Me.PrintViewer.TabIndex = 2
            Me.PrintViewer.ToolPanelWidth = 150
            Me.PrintViewer.ViewTimeSelectionFormula = ""
            '
            'ImageListControl
            '
            Me.ImageListControl.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit
            Me.ImageListControl.ImageSize = New System.Drawing.Size(16, 16)
            Me.ImageListControl.TransparentColor = System.Drawing.Color.Transparent
            '
            'frmNotesCxp
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 17.0!)
            Me.Controls.Add(Me.tbListNotes)
            Me.Controls.Add(Me.grOtherIt)
            Me.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.Name = "frmNotesCxp"
            Me.Size = New System.Drawing.Size(1176, 787)
            Me.Controls.SetChildIndex(Me.grOtherIt, 0)
            Me.Controls.SetChildIndex(Me.tbListNotes, 0)
            Me.grOtherIt.ResumeLayout(False)
            Me.grOtherIt.PerformLayout()
            CType(Me.dtgrOthernote, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.dtgrNote, System.ComponentModel.ISupportInitialize).EndInit()
            Me.tbListNotes.ResumeLayout(False)
            Me.TabPage1.ResumeLayout(False)
            Me.Panel2.ResumeLayout(False)
            CType(Me.grdListNotes, System.ComponentModel.ISupportInitialize).EndInit()
            Me.Panel1.ResumeLayout(False)
            Me.TabPage2.ResumeLayout(False)
            Me.grpFacturasAfectadas.ResumeLayout(False)
            CType(Me.grdFacturasAfectadas, System.ComponentModel.ISupportInitialize).EndInit()
            Me.GroupBox7.ResumeLayout(False)
            Me.GroupBox8.ResumeLayout(False)
            Me.GroupBox9.ResumeLayout(False)
            Me.GroupBox9.PerformLayout()
            Me.GroupBox6.ResumeLayout(False)
            Me.GroupBox6.PerformLayout()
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

        Private Sub loadTRM()
            Dim dsState As DataSet
            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            Dim objparam1 As SqlClient.SqlParameter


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

        Private Overloads Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
            Dim oParam = New SqlClient.SqlParameter
            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)
        End Function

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

        Private Sub cmbTypeConceptNc_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)

        End Sub

        Private Function LoadTypesNote()
            Dim objNotes As New CXP.clsCXP
            objNotes.UdlFileName = gstrBackOfficeUDLName
            NoteSuppliers = New DataSet
            NoteSuppliers.Tables.Add("OtherNotes")
            NoteSuppliers.Tables(0).Columns.Add("Tipo")
            NoteSuppliers.Tables(0).Columns.Add("Valor")

            Dim e As EventArgs
            Try
                dsLoadTypeNote = objNotes.LoadConcepsNdNc()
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
            Dim drSettlement As DataRow
            Dim valTar As Object
            drSettlements = dsLoadTypeNote.Tables(1).Select("ConceptID=" & cmbConceptNotes.SelectedValue)

            Dim drNote As DataRow
            drNote = dsNoteDetail.Tables(0).NewRow

            drNote.Item("Valor") = CDec(txtValorReg.Text) * intSigno
            drNote.Item("DebitCreditNoteId") = 0
            drNote.Item("NoteCauseId") = 6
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

            Call LoadTypesNote()

            Me.grpFacturasAfectadas.Enabled = False
        End Function

        Private Sub Search()
            Dim objfrmLoadNote As frmSearchSupplierNotes
            objfrmLoadNote = New frmSearchSupplierNotes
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
            Try
                If txtValorReg.Text < 0 Then
                    MessageBox.Show("El valor de la nota no pueder ser Negativo. Por favor Revise!", "Notas Crédito ", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Else
                    If txtDocSupplier.Enabled Then
                        If txtDocSupplier.Tag = 0 Then
                            MessageBox.Show("Debe seleccionar un Tercero" & vbNewLine &
                            "El concepto seleccionado requiere datos de un Tercero para su contabilizacion", "Otras Notas Crédito", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                            Exit Sub
                        End If
                    End If

                    If cmbConceptNotes.SelectedValue = 0 Then
                        MessageBox.Show("Debe seleccionar un Concepto" & vbNewLine &
                                        "Por favor revise la configuracion de los conceptos, No hay creados para Notas Crédito de Proveedores", "Otras Notas Crédito", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        Exit Sub
                    End If


                    '''If cboMoneda.SelectedValue. = "USD" And Len(Trim(VlrTasas.Text)) <> 0 Then
                    '''    MessageBox.Show("Por favor ingrese el valor de la TASA." & vbNewLine & _
                    '''                    "Selecciono moneda USD", "Otras Notas Crédito", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    '''    Exit Sub
                    '''End If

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
                                drNoteC.Item("Valor") = txtValorReg.Text * intSigno
                                drNoteC.Item("Valor") = Format(Val(drNoteC.Item("Valor")), "###,###,###.00")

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
            Catch ex As Exception
                MessageBox.Show("Datos Inconsistentes. Por favor Revise!", "Notas Crédito ", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Dim exe As New IntegraExceptions.clsException
                exe.SaveException(ex.Message.ToString, ex.StackTrace.ToString, System.Reflection.MethodInfo.GetCurrentMethod.Name, "", ex.Source.ToString)
            End Try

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

            ''''Dim objSuppliers As New Suppliers.clsSuppliers
            ''''If Len(txtIdentificacion.Text) > 2 Then
            ''''    Try
            ''''        With objSuppliers
            ''''            .UdlFileName = gstrBackOfficeUDLName
            ''''            .ThirdParty.TravelAgencyBranchID = gintTravelAgencyBranchID
            ''''            '''.Load()
            ''''            NameSupplier.Text = objSuppliers.ThirdParty.LastName + " " + objSuppliers.ThirdParty.FirstName
            ''''            txtIdentificacion.Text = objSuppliers.ThirdParty.DocumentNumber
            ''''            NameSupplier.Tag = objSuppliers.ID
            ''''            intThirdPartyID = objSuppliers.ThirdPartyID
            ''''            '''NameSupplier.Text = ofrmSearch.ThirdPartyName
            ''''            '''txtIdentificacion.Text = objSuppliers.ThirdParty.DocumentNumber
            ''''            ''NameSupplier.Tag = ofrmSearch.SupplierID
            ''''            ''intThirdPartyID = objSuppliers.ThirdPartyID
            ''''        End With
            ''''    Catch ex As Exception
            ''''        'ClearCustomerBoxes()
            ''''        MessageBox.Show("Proveedor no encontrado", "Otras Notas Crédito", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            ''''    End Try
            ''''End If
        End Sub

        Private Sub btnSaveNote_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSaveNote.Click
            If Me.dtpDateNote.Value < datInitial1 Then
                MsgBox("¡Ya se realizó el cierre Contable no se puede hacer la nota credito esa fecha!")
                Exit Sub
            End If

            Dim frmDoc As frmAfecta
            Dim drNoteC As DataRow
            frmDoc = New frmAfecta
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
            ' frmDoc.MdiParent = Me.MdiParent

            If Len(Trim(VlrTasas.Text)) <> 0 Then
                frmDoc.TRM = VlrTasas.Text
            Else
                frmDoc.TRM = 1
            End If

            frmDoc.Show()
            RaiseEvent Desechar(Me.tagID)
            Me.Dispose()

        End Sub

        Private Sub grdListNotes_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles grdListNotes.DoubleClick
            TabPage2.Visible = True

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
                Me.grpFacturasAfectadas.Enabled = True
                Me.grdFacturasAfectadas.ReadOnly = True
                Me.tbListNotes.SelectedTab = Me.TabPage2

                Call mLoadNotes()
            End If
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
            dsNote = objNote.LoadNote()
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

            Call mFacturasAfectadas(mintNotesID)
        End Sub

        Private Function mFacturasAfectadas(ByVal intNoteID As Integer)
            Dim objNote As New CXP.clsCXP
            Dim dsFacturasAfectadas As DataSet
            objNote.UdlFileName = gstrBackOfficeUDLName
            objNote.ID = mintNotesID
            dsFacturasAfectadas = objNote.LoadFacturasAfectadas()

            Me.grdFacturasAfectadas.DataSource = dsFacturasAfectadas.Tables(0)
            Me.grdFacturasAfectadas.CaptionText = "Facturas Afectadas"
            Me.grdFacturasAfectadas.TableStyles(0).MappingName = dsNote.Tables(0).TableName
            Me.grdFacturasAfectadas.TableStyles(0).GridColumnStyles(0).MappingName = "InvoiceNumber"
            Me.grdFacturasAfectadas.TableStyles(0).GridColumnStyles(1).MappingName = "Value"
        End Function

        Private Sub txtValorReg_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtValorReg.LostFocus
            If Len(txtValorReg.Text) = 0 Then
                MessageBox.Show("Por favor digite el valor", "Notas Crédito ", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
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
            Dim RCId As Integer
            Dim RCNumber As String
            Dim dr() As DataRow
            Dim DocId As Integer
            Dim decMonto As Decimal
            Dim strIataCoin As String
            Dim dsRC As DataSet

            'Dim InitNote As Integer 'se modifican a cadena 
            'Dim FinalNote As Integer 'se modifican a cadena
            Dim InitNote As String
            Dim FinalNote As String

            Dim otConcep As String


            If grdListNotes.VisibleRowCount > 0 Then

                enResult = MessageBox.Show("Desea imprimir un rango de Notas crédito?" & vbNewLine &
                   "En caso contrario se imprimira la nota crédito actual", "Impresion Notas crédito", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

                If enResult = DialogResult.Yes Then 'Rango de Datos

                    ofrmPrintRC = New FrmPrintNotesRange
                    ofrmPrintRC.ShowDialog()

                    If ofrmPrintRC.Ok Then
                        PrintNote(ofrmPrintRC.InitialNumber, ofrmPrintRC.EndNumber, otConcep)
                        'PrintReport(ofrmPrintRC.InitialNumber, ofrmPrintRC.EndNumber)
                        'PrintInvoice(ofrmPrintInvoice.InitialNumber, ofrmPrintInvoice.EndNumber, _
                        'ofrmPrintInvoice.Report, ofrmPrintInvoice.cboInvoiceFormat.SelectedValue, ofrmPrintInvoice.strSp)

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
        Private Function PrintNote(ByVal InitNote As String, ByVal FinalNote As String, ByVal otConcep As String)
            Dim rptReport As New Integra_Report.Integra_report.ReportDocument
            Dim oCrParam As New CrystalDecisions.Shared.ParameterField
            Dim MyTable As CrystalDecisions.CrystalReports.Engine.Table
            Dim myLogin As CrystalDecisions.Shared.TableLogOnInfo

            'application.LocalUserAppDataPath

            Try
                rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Cxp\NotesSupplierDocSup.rpt")
                rptReport.SetParameterValue("@InitialNoteNumber", InitNote)
                rptReport.SetParameterValue("@FinalNoteNumber", FinalNote)
                rptReport.SetParameterValue("@TravelAgyBranchId", gintTravelAgencyBranchID)
                rptReport.SetParameterValue("picturePath", Directory.GetCurrentDirectory().ToString() & "\CodeQR\CodeQR")

                For Each MyTable In rptReport.Database.Tables
                    myLogin = MyTable.LogOnInfo
                    myLogin.ConnectionInfo.Password = gstrDBPassword
                    myLogin.ConnectionInfo.UserID = gstrDBUser
                    MyTable.ApplyLogOnInfo(myLogin)
                Next

            Catch ex As Exception
                MessageBox.Show("Imposible Generar Reporte", "Notas Crédito Proveedores", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try

            PrintDocument(rptReport)

        End Function
        '   
        ' Function PrintDocument
        ' Obj: Obtener la vista preliminar del reporte a imprimir 
        ' report: Reporte a imprimir
        '
        Private Function PrintDocument(ByVal Report As Integra_Report.Integra_report.ReportDocument)
            Dim PaperDefault As New PrintDocument
            Dim NamePaper As String
            Me.PrintViewer.ReportSource = Report
            Me.PrintViewer.ParameterFieldInfo = Report.ParameterFields
            Me.tbListNotes.SelectedTab = Me.Tabprint
            Me.Refresh()
        End Function

        Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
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
            Dim FirstName As String
            Dim LastName As String

            DocumentNumber = Me.txtIdentificacion.Text

            AddParameter("@strDocumentNumber", DbType.String, DocumentNumber, ParameterDirection.Input)
            AddParameter("@strFirstName", DbType.String, "%%", ParameterDirection.Input)
            AddParameter("@strLastName", DbType.String, "%%", ParameterDirection.Input)

            If objDatabase.ExecuteSP(objParameters) Then

                dsclient = objDatabase.Dataset

                If dsclient.Tables(0).Rows.Count = 0 Then   ' no existe el nit

                    Dim oo As Object
                    Dim ii As System.EventArgs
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

                Dim oo As Object
                Dim ii As System.EventArgs
                ''cmdSearch_Click(oo, ii)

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

                Throw New System.Exception(objDatabase.ErrorNumber.ToString +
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
            'If (dsNoteCause.Tables(0).Rows(Me.grdListNotes.CurrentRowIndex).ItemArray(9) = 8 Or dsNoteCause.Tables(0).Rows(Me.grdListNotes.CurrentRowIndex).ItemArray(9) = 6) Then // mal 
            If (dsNoteCause.Tables(0).Rows(Me.grdListNotes.CurrentRowIndex).ItemArray(9) = 8) Then 'Bien'
                'MsgBox("No existen notas a anular", MsgBoxStyle.Critical)
                MessageBox.Show("No se puede anular una Nota Crédito Fiscal", "Anulación de Notas de Proveedores", MessageBoxButtons.OK, MessageBoxIcon.Warning)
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
                oNotes.NoteCause = 6 'Notas credito a Prov.

                If oNotes.CancelCXPNotes(gstrUsuario) Then
                    'aladino-----verificar este proceso...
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



