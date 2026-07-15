Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Administration
    Public Class frmConcepts
        Inherits IntegraMenuUserC.ucIntegraBase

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
        Friend WithEvents txtName As System.Windows.Forms.TextBox
        Friend WithEvents lblDescription As IntegraMenuUserC.uscLabel
        Friend WithEvents lblCountry As IntegraMenuUserC.uscLabel
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents tabConcepts As System.Windows.Forms.TabControl
        Friend WithEvents tabList As System.Windows.Forms.TabPage
        Friend WithEvents grdListConcepts As System.Windows.Forms.DataGrid
        Friend WithEvents tabDetail As System.Windows.Forms.TabPage
        Friend WithEvents cboListDocument As System.Windows.Forms.ComboBox
        Friend WithEvents grpSettlements As System.Windows.Forms.GroupBox
        Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents lblDescription1 As IntegraMenuUserC.uscLabel
        Friend WithEvents lblAccount As IntegraMenuUserC.uscLabel
        Friend WithEvents lblObservation As IntegraMenuUserC.uscLabel
        Friend WithEvents lblSign As IntegraMenuUserC.uscLabel
        Friend WithEvents lblSettlementType As IntegraMenuUserC.uscLabel
        Friend WithEvents cmdAdd As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtDescription As System.Windows.Forms.TextBox
        Friend WithEvents txtObservation As System.Windows.Forms.TextBox
        Friend WithEvents txtAccount As System.Windows.Forms.TextBox
        Friend WithEvents cmdSearchAccount As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cboListSettlementType As System.Windows.Forms.ComboBox
        Friend WithEvents cboListSign As System.Windows.Forms.ComboBox
        Friend WithEvents grdSettlements As System.Windows.Forms.DataGrid
        Friend WithEvents DataGridTableStyle2 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn4 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn5 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn6 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn7 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn10 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents cboListThridType As System.Windows.Forms.ComboBox
        Friend WithEvents lblThridType As IntegraMenuUserC.uscLabel
        Friend WithEvents DataGridTextBoxColumn11 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents Label1 As IntegraMenuUserC.uscLabel
        Friend WithEvents cboSingConcept As System.Windows.Forms.ComboBox
        Friend WithEvents DataGridTextBoxColumn12 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn8 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn9 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents chkToEliminate As System.Windows.Forms.CheckBox
        Friend WithEvents cboElectronicConceptsOfNotes As ComboBox
        Friend WithEvents chkElectronicNotes As CheckBox
        Friend WithEvents DataGridTextBoxColumn13 As DataGridTextBoxColumn
        Friend WithEvents cmdDelete As IntegraMenuUserC.uscIntegraBoton
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmConcepts))
        Me.tabConcepts = New System.Windows.Forms.TabControl()
        Me.tabList = New System.Windows.Forms.TabPage()
        Me.grdListConcepts = New System.Windows.Forms.DataGrid()
        Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
        Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn12 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn9 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn13 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.tabDetail = New System.Windows.Forms.TabPage()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.cboElectronicConceptsOfNotes = New System.Windows.Forms.ComboBox()
        Me.chkElectronicNotes = New System.Windows.Forms.CheckBox()
        Me.chkToEliminate = New System.Windows.Forms.CheckBox()
        Me.cboSingConcept = New System.Windows.Forms.ComboBox()
        Me.Label1 = New IntegraMenuUserC.uscLabel()
        Me.grpSettlements = New System.Windows.Forms.GroupBox()
        Me.grdSettlements = New System.Windows.Forms.DataGrid()
        Me.DataGridTableStyle2 = New System.Windows.Forms.DataGridTableStyle()
        Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn5 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn6 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn7 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn10 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn11 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn8 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.cboListThridType = New System.Windows.Forms.ComboBox()
        Me.cboListSign = New System.Windows.Forms.ComboBox()
        Me.cboListSettlementType = New System.Windows.Forms.ComboBox()
        Me.cmdSearchAccount = New IntegraMenuUserC.uscIntegraBoton()
        Me.txtAccount = New System.Windows.Forms.TextBox()
        Me.txtObservation = New System.Windows.Forms.TextBox()
        Me.txtDescription = New System.Windows.Forms.TextBox()
        Me.cmdAdd = New IntegraMenuUserC.uscIntegraBoton()
        Me.lblSettlementType = New IntegraMenuUserC.uscLabel()
        Me.lblSign = New IntegraMenuUserC.uscLabel()
        Me.lblObservation = New IntegraMenuUserC.uscLabel()
        Me.lblAccount = New IntegraMenuUserC.uscLabel()
        Me.lblDescription1 = New IntegraMenuUserC.uscLabel()
        Me.lblThridType = New IntegraMenuUserC.uscLabel()
        Me.cmdDelete = New IntegraMenuUserC.uscIntegraBoton()
        Me.lblCountry = New IntegraMenuUserC.uscLabel()
        Me.cboListDocument = New System.Windows.Forms.ComboBox()
        Me.txtName = New System.Windows.Forms.TextBox()
        Me.lblDescription = New IntegraMenuUserC.uscLabel()
        Me.tabConcepts.SuspendLayout
        Me.tabList.SuspendLayout
        CType(Me.grdListConcepts,System.ComponentModel.ISupportInitialize).BeginInit
        Me.tabDetail.SuspendLayout
        Me.GroupBox1.SuspendLayout
        Me.grpSettlements.SuspendLayout
        CType(Me.grdSettlements,System.ComponentModel.ISupportInitialize).BeginInit
        Me.GroupBox2.SuspendLayout
        Me.SuspendLayout
        '
        'imageList1
        '
        Me.imageList1.ImageStream = CType(resources.GetObject("imageList1.ImageStream"),System.Windows.Forms.ImageListStreamer)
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
        'tabConcepts
        '
        Me.tabConcepts.Controls.Add(Me.tabList)
        Me.tabConcepts.Controls.Add(Me.tabDetail)
        Me.tabConcepts.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tabConcepts.Location = New System.Drawing.Point(0, 59)
            Me.tabConcepts.Multiline = True
            Me.tabConcepts.Name = "tabConcepts"
            Me.tabConcepts.SelectedIndex = 0
            Me.tabConcepts.Size = New System.Drawing.Size(1418, 703)
            Me.tabConcepts.TabIndex = 0
            '
            'tabList
            '
            Me.tabList.Controls.Add(Me.grdListConcepts)
            Me.tabList.Location = New System.Drawing.Point(4, 22)
            Me.tabList.Name = "tabList"
            Me.tabList.Size = New System.Drawing.Size(1410, 677)
            Me.tabList.TabIndex = 0
            Me.tabList.Text = "Lista"
            '
            'grdListConcepts
            '
            Me.grdListConcepts.DataMember = ""
            Me.grdListConcepts.Dock = System.Windows.Forms.DockStyle.Fill
            Me.grdListConcepts.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdListConcepts.Location = New System.Drawing.Point(0, 0)
            Me.grdListConcepts.Name = "grdListConcepts"
            Me.grdListConcepts.ReadOnly = True
            Me.grdListConcepts.Size = New System.Drawing.Size(1410, 677)
            Me.grdListConcepts.TabIndex = 0
            Me.grdListConcepts.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
            '
            'DataGridTableStyle1
            '
            Me.DataGridTableStyle1.DataGrid = Me.grdListConcepts
            Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3, Me.DataGridTextBoxColumn12, Me.DataGridTextBoxColumn9, Me.DataGridTextBoxColumn13})
            Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.DataGridTableStyle1.ReadOnly = True
            '
            'DataGridTextBoxColumn1
            '
            Me.DataGridTextBoxColumn1.Format = ""
            Me.DataGridTextBoxColumn1.FormatInfo = Nothing
            Me.DataGridTextBoxColumn1.Width = 0
            '
            'DataGridTextBoxColumn2
            '
            Me.DataGridTextBoxColumn2.Format = ""
            Me.DataGridTextBoxColumn2.FormatInfo = Nothing
            Me.DataGridTextBoxColumn2.HeaderText = "Descripción"
            Me.DataGridTextBoxColumn2.Width = 150
            '
            'DataGridTextBoxColumn3
            '
            Me.DataGridTextBoxColumn3.Format = ""
            Me.DataGridTextBoxColumn3.FormatInfo = Nothing
            Me.DataGridTextBoxColumn3.HeaderText = "Documento"
            Me.DataGridTextBoxColumn3.Width = 150
            '
            'DataGridTextBoxColumn12
            '
            Me.DataGridTextBoxColumn12.Format = ""
            Me.DataGridTextBoxColumn12.FormatInfo = Nothing
            Me.DataGridTextBoxColumn12.HeaderText = "Signo"
            Me.DataGridTextBoxColumn12.Width = 75
            '
            'DataGridTextBoxColumn9
            '
            Me.DataGridTextBoxColumn9.Format = ""
            Me.DataGridTextBoxColumn9.FormatInfo = Nothing
            Me.DataGridTextBoxColumn9.HeaderText = "Eliminar"
            Me.DataGridTextBoxColumn9.Width = 0
            '
            'DataGridTextBoxColumn13
            '
            Me.DataGridTextBoxColumn13.Format = ""
            Me.DataGridTextBoxColumn13.FormatInfo = Nothing
            Me.DataGridTextBoxColumn13.HeaderText = "Tipo"
            Me.DataGridTextBoxColumn13.Width = 75
            '
            'tabDetail
            '
            Me.tabDetail.Controls.Add(Me.GroupBox1)
            Me.tabDetail.Location = New System.Drawing.Point(4, 22)
            Me.tabDetail.Name = "tabDetail"
            Me.tabDetail.Size = New System.Drawing.Size(1410, 677)
            Me.tabDetail.TabIndex = 1
            Me.tabDetail.Text = "Detalle"
            '
            'GroupBox1
            '
            Me.GroupBox1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.GroupBox1.Controls.Add(Me.cboElectronicConceptsOfNotes)
            Me.GroupBox1.Controls.Add(Me.chkElectronicNotes)
            Me.GroupBox1.Controls.Add(Me.chkToEliminate)
            Me.GroupBox1.Controls.Add(Me.cboSingConcept)
            Me.GroupBox1.Controls.Add(Me.Label1)
            Me.GroupBox1.Controls.Add(Me.grpSettlements)
            Me.GroupBox1.Controls.Add(Me.lblCountry)
            Me.GroupBox1.Controls.Add(Me.cboListDocument)
            Me.GroupBox1.Controls.Add(Me.txtName)
            Me.GroupBox1.Controls.Add(Me.lblDescription)
            Me.GroupBox1.Location = New System.Drawing.Point(8, 7)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(1399, 673)
            Me.GroupBox1.TabIndex = 0
            Me.GroupBox1.TabStop = False
            '
            'cboElectronicConceptsOfNotes
            '
            Me.cboElectronicConceptsOfNotes.FormattingEnabled = True
            Me.cboElectronicConceptsOfNotes.Location = New System.Drawing.Point(535, 42)
            Me.cboElectronicConceptsOfNotes.Name = "cboElectronicConceptsOfNotes"
            Me.cboElectronicConceptsOfNotes.Size = New System.Drawing.Size(359, 21)
            Me.cboElectronicConceptsOfNotes.TabIndex = 17
            Me.cboElectronicConceptsOfNotes.Visible = False
            '
            'chkElectronicNotes
            '
            Me.chkElectronicNotes.AutoSize = True
            Me.chkElectronicNotes.Location = New System.Drawing.Point(370, 43)
            Me.chkElectronicNotes.Name = "chkElectronicNotes"
            Me.chkElectronicNotes.Size = New System.Drawing.Size(164, 17)
            Me.chkElectronicNotes.TabIndex = 16
            Me.chkElectronicNotes.Text = "Concepto Notas Electrónicas"
            Me.chkElectronicNotes.UseVisualStyleBackColor = True
            Me.chkElectronicNotes.Visible = False
            '
            'chkToEliminate
            '
            Me.chkToEliminate.Location = New System.Drawing.Point(368, 65)
            Me.chkToEliminate.Name = "chkToEliminate"
            Me.chkToEliminate.Size = New System.Drawing.Size(176, 22)
            Me.chkToEliminate.TabIndex = 15
            Me.chkToEliminate.Text = "Permitir Eliminar el Concepto"
            Me.chkToEliminate.Visible = False
            '
            'cboSingConcept
            '
            Me.cboSingConcept.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboSingConcept.Items.AddRange(New Object() {"+", "-"})
            Me.cboSingConcept.Location = New System.Drawing.Point(88, 42)
            Me.cboSingConcept.Name = "cboSingConcept"
            Me.cboSingConcept.Size = New System.Drawing.Size(40, 21)
            Me.cboSingConcept.TabIndex = 14
            '
            'Label1
            '
            Me.Label1.AutoSize = True
            Me.Label1.Location = New System.Drawing.Point(20, 42)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(34, 13)
            Me.Label1.TabIndex = 13
            Me.Label1.Text = "Signo"
            '
            'grpSettlements
            '
            Me.grpSettlements.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.grpSettlements.Controls.Add(Me.grdSettlements)
            Me.grpSettlements.Controls.Add(Me.GroupBox2)
            Me.grpSettlements.Location = New System.Drawing.Point(8, 101)
            Me.grpSettlements.Name = "grpSettlements"
            Me.grpSettlements.Size = New System.Drawing.Size(1384, 566)
            Me.grpSettlements.TabIndex = 0
            Me.grpSettlements.TabStop = False
            Me.grpSettlements.Text = "Asientos"
            '
            'grdSettlements
            '
            Me.grdSettlements.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.grdSettlements.DataMember = ""
            Me.grdSettlements.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdSettlements.Location = New System.Drawing.Point(8, 216)
            Me.grdSettlements.Name = "grdSettlements"
            Me.grdSettlements.ReadOnly = True
            Me.grdSettlements.Size = New System.Drawing.Size(1367, 345)
            Me.grdSettlements.TabIndex = 1
            Me.grdSettlements.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle2})
            '
            'DataGridTableStyle2
            '
            Me.DataGridTableStyle2.DataGrid = Me.grdSettlements
            Me.DataGridTableStyle2.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn4, Me.DataGridTextBoxColumn5, Me.DataGridTextBoxColumn6, Me.DataGridTextBoxColumn7, Me.DataGridTextBoxColumn10, Me.DataGridTextBoxColumn11, Me.DataGridTextBoxColumn8})
            Me.DataGridTableStyle2.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn4
            '
            Me.DataGridTextBoxColumn4.Format = ""
            Me.DataGridTextBoxColumn4.FormatInfo = Nothing
            Me.DataGridTextBoxColumn4.Width = 0
            '
            'DataGridTextBoxColumn5
            '
            Me.DataGridTextBoxColumn5.Format = ""
            Me.DataGridTextBoxColumn5.FormatInfo = Nothing
            Me.DataGridTextBoxColumn5.Width = 0
            '
            'DataGridTextBoxColumn6
            '
            Me.DataGridTextBoxColumn6.Format = ""
            Me.DataGridTextBoxColumn6.FormatInfo = Nothing
            Me.DataGridTextBoxColumn6.HeaderText = "Descripción"
            Me.DataGridTextBoxColumn6.Width = 150
            '
            'DataGridTextBoxColumn7
            '
            Me.DataGridTextBoxColumn7.Format = ""
            Me.DataGridTextBoxColumn7.FormatInfo = Nothing
            Me.DataGridTextBoxColumn7.HeaderText = "Observación"
            Me.DataGridTextBoxColumn7.Width = 200
            '
            'DataGridTextBoxColumn10
            '
            Me.DataGridTextBoxColumn10.Format = ""
            Me.DataGridTextBoxColumn10.FormatInfo = Nothing
            Me.DataGridTextBoxColumn10.HeaderText = "Tipo de Asiento"
            Me.DataGridTextBoxColumn10.Width = 150
            '
            'DataGridTextBoxColumn11
            '
            Me.DataGridTextBoxColumn11.Format = ""
            Me.DataGridTextBoxColumn11.FormatInfo = Nothing
            Me.DataGridTextBoxColumn11.Width = 0
            '
            'DataGridTextBoxColumn8
            '
            Me.DataGridTextBoxColumn8.Format = ""
            Me.DataGridTextBoxColumn8.FormatInfo = Nothing
            Me.DataGridTextBoxColumn8.Width = 0
            '
            'GroupBox2
            '
            Me.GroupBox2.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.GroupBox2.Controls.Add(Me.cboListThridType)
            Me.GroupBox2.Controls.Add(Me.cboListSign)
            Me.GroupBox2.Controls.Add(Me.cboListSettlementType)
            Me.GroupBox2.Controls.Add(Me.cmdSearchAccount)
            Me.GroupBox2.Controls.Add(Me.txtAccount)
            Me.GroupBox2.Controls.Add(Me.txtObservation)
            Me.GroupBox2.Controls.Add(Me.txtDescription)
            Me.GroupBox2.Controls.Add(Me.cmdAdd)
            Me.GroupBox2.Controls.Add(Me.lblSettlementType)
            Me.GroupBox2.Controls.Add(Me.lblSign)
            Me.GroupBox2.Controls.Add(Me.lblObservation)
            Me.GroupBox2.Controls.Add(Me.lblAccount)
            Me.GroupBox2.Controls.Add(Me.lblDescription1)
            Me.GroupBox2.Controls.Add(Me.lblThridType)
            Me.GroupBox2.Controls.Add(Me.cmdDelete)
            Me.GroupBox2.Location = New System.Drawing.Point(8, 16)
            Me.GroupBox2.Name = "GroupBox2"
            Me.GroupBox2.Size = New System.Drawing.Size(1367, 417)
            Me.GroupBox2.TabIndex = 0
            Me.GroupBox2.TabStop = False
            '
            'cboListThridType
            '
            Me.cboListThridType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboListThridType.Location = New System.Drawing.Point(410, 68)
            Me.cboListThridType.Name = "cboListThridType"
            Me.cboListThridType.Size = New System.Drawing.Size(120, 21)
            Me.cboListThridType.TabIndex = 6
            Me.cboListThridType.Visible = False
            '
            'cboListSign
            '
            Me.cboListSign.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboListSign.Items.AddRange(New Object() {"+", "-"})
            Me.cboListSign.Location = New System.Drawing.Point(411, 94)
            Me.cboListSign.Name = "cboListSign"
            Me.cboListSign.Size = New System.Drawing.Size(40, 21)
            Me.cboListSign.TabIndex = 8
            Me.cboListSign.Visible = False
            '
            'cboListSettlementType
            '
            Me.cboListSettlementType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboListSettlementType.Location = New System.Drawing.Point(105, 94)
            Me.cboListSettlementType.Name = "cboListSettlementType"
            Me.cboListSettlementType.Size = New System.Drawing.Size(184, 21)
            Me.cboListSettlementType.TabIndex = 7
            '
            'cmdSearchAccount
            '
            Me.cmdSearchAccount.Location = New System.Drawing.Point(295, 68)
            Me.cmdSearchAccount.Name = "cmdSearchAccount"
            Me.cmdSearchAccount.Size = New System.Drawing.Size(24, 20)
            Me.cmdSearchAccount.TabIndex = 9
            Me.cmdSearchAccount.Text = "..."
            '
            'txtAccount
            '
            Me.txtAccount.Enabled = False
            Me.txtAccount.Location = New System.Drawing.Point(105, 68)
            Me.txtAccount.MaxLength = 100
            Me.txtAccount.Name = "txtAccount"
            Me.txtAccount.Size = New System.Drawing.Size(184, 20)
            Me.txtAccount.TabIndex = 5
            '
            'txtObservation
            '
            Me.txtObservation.Location = New System.Drawing.Point(105, 42)
            Me.txtObservation.MaxLength = 100
            Me.txtObservation.Name = "txtObservation"
            Me.txtObservation.Size = New System.Drawing.Size(424, 20)
            Me.txtObservation.TabIndex = 4
            '
            'txtDescription
            '
            Me.txtDescription.Location = New System.Drawing.Point(105, 16)
            Me.txtDescription.MaxLength = 50
            Me.txtDescription.Name = "txtDescription"
            Me.txtDescription.Size = New System.Drawing.Size(424, 20)
            Me.txtDescription.TabIndex = 3
            '
            'cmdAdd
            '
            Me.cmdAdd.Enabled = False
            Me.cmdAdd.Location = New System.Drawing.Point(395, 133)
            Me.cmdAdd.Name = "cmdAdd"
            Me.cmdAdd.Size = New System.Drawing.Size(64, 22)
            Me.cmdAdd.TabIndex = 9
            Me.cmdAdd.Text = "Adicionar"
            '
            'lblSettlementType
            '
            Me.lblSettlementType.AutoSize = True
            Me.lblSettlementType.Location = New System.Drawing.Point(13, 96)
            Me.lblSettlementType.Name = "lblSettlementType"
            Me.lblSettlementType.Size = New System.Drawing.Size(81, 13)
            Me.lblSettlementType.TabIndex = 4
            Me.lblSettlementType.Text = "Tipo de Asiento"
            '
            'lblSign
            '
            Me.lblSign.AutoSize = True
            Me.lblSign.Location = New System.Drawing.Point(371, 96)
            Me.lblSign.Name = "lblSign"
            Me.lblSign.Size = New System.Drawing.Size(34, 13)
            Me.lblSign.TabIndex = 3
            Me.lblSign.Text = "Signo"
            Me.lblSign.Visible = False
            '
            'lblObservation
            '
            Me.lblObservation.AutoSize = True
            Me.lblObservation.Location = New System.Drawing.Point(13, 44)
            Me.lblObservation.Name = "lblObservation"
            Me.lblObservation.Size = New System.Drawing.Size(78, 13)
            Me.lblObservation.TabIndex = 2
            Me.lblObservation.Text = "Observaciones"
            '
            'lblAccount
            '
            Me.lblAccount.AutoSize = True
            Me.lblAccount.Location = New System.Drawing.Point(13, 70)
            Me.lblAccount.Name = "lblAccount"
            Me.lblAccount.Size = New System.Drawing.Size(86, 13)
            Me.lblAccount.TabIndex = 1
            Me.lblAccount.Text = "Cuenta Contable"
            '
            'lblDescription1
            '
            Me.lblDescription1.AutoSize = True
            Me.lblDescription1.Location = New System.Drawing.Point(13, 18)
            Me.lblDescription1.Name = "lblDescription1"
            Me.lblDescription1.Size = New System.Drawing.Size(63, 13)
            Me.lblDescription1.TabIndex = 0
            Me.lblDescription1.Text = "Descripción"
            '
            'lblThridType
            '
            Me.lblThridType.AutoSize = True
            Me.lblThridType.Location = New System.Drawing.Point(325, 70)
            Me.lblThridType.Name = "lblThridType"
            Me.lblThridType.Size = New System.Drawing.Size(83, 13)
            Me.lblThridType.TabIndex = 13
            Me.lblThridType.Text = "Tipo de Tercero"
            Me.lblThridType.Visible = False
            '
            'cmdDelete
            '
            Me.cmdDelete.Location = New System.Drawing.Point(465, 133)
            Me.cmdDelete.Name = "cmdDelete"
            Me.cmdDelete.Size = New System.Drawing.Size(64, 22)
            Me.cmdDelete.TabIndex = 16
            Me.cmdDelete.Text = "Borrar"
            '
            'lblCountry
            '
            Me.lblCountry.AutoSize = True
            Me.lblCountry.Location = New System.Drawing.Point(302, 18)
            Me.lblCountry.Name = "lblCountry"
            Me.lblCountry.Size = New System.Drawing.Size(62, 13)
            Me.lblCountry.TabIndex = 11
            Me.lblCountry.Text = "Documento"
            '
            'cboListDocument
            '
            Me.cboListDocument.Location = New System.Drawing.Point(370, 14)
            Me.cboListDocument.Name = "cboListDocument"
            Me.cboListDocument.Size = New System.Drawing.Size(184, 21)
            Me.cboListDocument.TabIndex = 2
            '
            'txtName
            '
            Me.txtName.Location = New System.Drawing.Point(88, 16)
            Me.txtName.MaxLength = 50
            Me.txtName.Name = "txtName"
            Me.txtName.Size = New System.Drawing.Size(208, 20)
            Me.txtName.TabIndex = 1
            '
            'lblDescription
            '
            Me.lblDescription.AutoSize = True
            Me.lblDescription.Location = New System.Drawing.Point(20, 18)
            Me.lblDescription.Name = "lblDescription"
            Me.lblDescription.Size = New System.Drawing.Size(53, 13)
            Me.lblDescription.TabIndex = 5
            Me.lblDescription.Text = "Concepto"
            '
            'frmConcepts
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.tabConcepts)
            Me.Name = "frmConcepts"
            Me.Size = New System.Drawing.Size(1418, 762)
            Me.Controls.SetChildIndex(Me.tabConcepts, 0)
        Me.tabConcepts.ResumeLayout(false)
        Me.tabList.ResumeLayout(false)
        CType(Me.grdListConcepts,System.ComponentModel.ISupportInitialize).EndInit
        Me.tabDetail.ResumeLayout(false)
        Me.GroupBox1.ResumeLayout(false)
        Me.GroupBox1.PerformLayout
        Me.grpSettlements.ResumeLayout(false)
        CType(Me.grdSettlements,System.ComponentModel.ISupportInitialize).EndInit
        Me.GroupBox2.ResumeLayout(false)
        Me.GroupBox2.PerformLayout
        Me.ResumeLayout(false)

End Sub

#End Region

#Region "Variables"
        Private mintRowCount As Integer
        Private mintCountID As Integer
        Private mintConceptID As Integer
        Private mdsSettlements As DataSet
        Private mblnEdit As Boolean
        Private mintRowEdit As Integer
        Public Event Desechar(ByVal TagID As Integer)

        Private mintAccDocID As Integer
#End Region

        Private Sub frmConcepts_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)

            Call gTlbSaveToolBarState(Me.Name)

            Me.tabDetail.Enabled = False

            Call ListGrilla()
        End Sub

        Sub ListGrilla()
            Dim objConcepts As New Concepts.clsConcepts
            Dim dsConcepts As DataSet

            Try
                objConcepts.UdlFileName = gstrBackOfficeUDLName
                objConcepts.Description = ""
                objConcepts.AccountDocumentID = 0
                dsConcepts = objConcepts.List

                mintRowCount = dsConcepts.Tables(0).Rows.Count - 1

                Me.grdListConcepts.DataSource = dsConcepts.Tables(0)
                Me.grdListConcepts.TableStyles(0).MappingName = dsConcepts.Tables(0).TableName
                Me.grdListConcepts.TableStyles(0).GridColumnStyles(0).MappingName = "ID"
                Me.grdListConcepts.TableStyles(0).GridColumnStyles(1).MappingName = "Description"
                Me.grdListConcepts.TableStyles(0).GridColumnStyles(2).MappingName = "AccountDocumentName"
                Me.grdListConcepts.TableStyles(0).GridColumnStyles(3).MappingName = "Sign"
                Me.grdListConcepts.TableStyles(0).GridColumnStyles(4).MappingName = "ToEliminate"
                If Integra_Base.GlobalVars.MblnhandledEB
                    Me.grdListConcepts.TableStyles(0).GridColumnStyles(5).MappingName = "HaveElectronicConcept"
                End If
                



            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objConcepts = Nothing
                dsConcepts = Nothing
            End Try
        End Sub

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                    Call gFirstitem(Me.grdListConcepts)
                    Call EditItem()
                Case 1 'Anterior
                    Call gPrevItem(Me.grdListConcepts)
                    Call EditItem()
                Case 2 'Siguiente
                    Call gNextItem(Me.grdListConcepts, mintRowCount)
                    Call EditItem()
                Case 3 'Ultimo
                    Call gLastItem(Me.grdListConcepts, mintRowCount)
                    Call EditItem()
                Case 4 ' Buscar
                    Call Search()
                Case 5 'Nuevo
                    Call NewItem()
                Case 6 'Editar
                    Call EditItem()

                    Call gTlbDeActivateNavigation()

                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)

                    Call gTlbSaveToolBarState(Me.Name)

                    Me.tabDetail.Enabled = True

                    Me.tabConcepts.SelectedTab = Me.tabDetail
                Case 7 'Grabar
                    Call SaveItem()
                Case 8 'Deshacer
                    Call gTlbActivateNavigation()

                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)

                    Call gTlbSaveToolBarState(Me.Name)

                    Me.tabDetail.Enabled = False
                    chkElectronicNotes.CheckState = CheckState.Unchecked
                    chkElectronicNotes.Visible = False
                    cboElectronicConceptsOfNotes.Visible = False

                    Me.tabConcepts.SelectedTab = Me.tabList
                Case 9 'Borrar
                    Call DeleteItem()
                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub

        Private Sub NewItem()
            Me.tabConcepts.SelectedTab = Me.tabDetail
            Me.tabDetail.Enabled = True

            Call gLoadComboBoxWithBasicTablesForConcepts("AccountingDocuments", Me.cboListDocument)
            Call gLoadComboBoxWithBasicTables("ThirdPartyTypes", Me.cboListThridType)
            Call LoadSettlementType()
            Call mCreateDataSet()

            Me.txtName.Text = ""
            Me.cboListDocument.SelectedIndex = 0
            Me.cboListSettlementType.SelectedIndex = 0
            Me.cboListSign.SelectedIndex = 0
            Me.cboSingConcept.SelectedIndex = 0
            mintConceptID = 0
            Me.txtDescription.Text = ""
            Me.txtObservation.Text = ""
            Me.chkToEliminate.Checked = True
            Me.chkToEliminate.Visible = False
            Me.txtAccount.Text = ""
            Me.txtName.Enabled = True
            Me.cboListDocument.Enabled = True
            Me.cboSingConcept.Enabled = True

            Me.grdSettlements.DataSource = mdsSettlements.Tables(0)
            Me.grdSettlements.TableStyles(0).MappingName = mdsSettlements.Tables(0).TableName
            Me.grdSettlements.TableStyles(0).GridColumnStyles(0).MappingName = "ID"
            Me.grdSettlements.TableStyles(0).GridColumnStyles(1).MappingName = "ConceptID"
            Me.grdSettlements.TableStyles(0).GridColumnStyles(2).MappingName = "Description"
            Me.grdSettlements.TableStyles(0).GridColumnStyles(3).MappingName = "Observation"
            Me.grdSettlements.TableStyles(0).GridColumnStyles(4).MappingName = "SettlementTypeID"
            Me.grdSettlements.TableStyles(0).GridColumnStyles(5).MappingName = "AccountID"
            Me.grdSettlements.TableStyles(0).GridColumnStyles(6).MappingName = "ThirdPartyTypeID"

            Call gTlbDeActivateNavigation()

            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)

            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)

            Call gTlbSaveToolBarState(Me.Name)
        End Sub

        Private Sub EditItem()
            Dim objConcept As New Concepts.clsConcepts

            Call gLoadComboBoxWithBasicTablesForConcepts("AccountingDocuments", Me.cboListDocument)
            Call gLoadComboBoxWithBasicTables("ThirdPartyTypes", Me.cboListThridType)
            Call mCreateDataSet()

            Call LoadSettlementType()

            mintConceptID = grdListConcepts.Item(grdListConcepts.CurrentCell.RowNumber, 0)
            Me.txtDescription.Text = ""
            Me.txtObservation.Text = ""
            Me.txtAccount.Text = ""

            Try
                With objConcept
                    .UdlFileName = gstrBackOfficeUDLName
                    .ID = mintConceptID
                    .Load()

                    Me.txtName.Text = .Description
                    Me.cboListDocument.SelectedValue = .AccountDocumentID
                    Me.cboSingConcept.Text = .Sign
                    mdsSettlements = .Settlements
                    Me.chkToEliminate.Checked = .ToEliminate

                    If .ToEliminate = False Then
                        Me.txtName.Enabled = False
                        Me.cboListDocument.Enabled = False
                        Me.cboSingConcept.Enabled = False
                    Else
                        Me.txtName.Enabled = True
                        Me.cboListDocument.Enabled = True
                        Me.cboSingConcept.Enabled = True
                    End If

                    Me.chkToEliminate.Visible = False
                    If  Integra_Base.GlobalVars.MblnhandledEB

                                 If .HaveElectronicConcept = False Then
                        Select Case .AccountDocumentID
                            Case 2
                                chkElectronicNotes.Visible = True
                                chkElectronicNotes.CheckState = CheckState.Unchecked
                            Case 3
                                chkElectronicNotes.Visible = True
                                chkElectronicNotes.CheckState = CheckState.Unchecked
                            Case Else
                                chkElectronicNotes.Visible = False
                                chkElectronicNotes.CheckState = CheckState.Unchecked
                                cboElectronicConceptsOfNotes.Visible = False
                        End Select



                    Else
                        chkElectronicNotes.Visible = True
                        chkElectronicNotes.CheckState = CheckState.Checked
                        cboElectronicConceptsOfNotes.Visible = True
                        If .ElectronicConcept <> 0 Then

                            cboElectronicConceptsOfNotes.DataSource = objConcept.List_FE_Concepts(.AccountDocumentID).Tables(0)
                            cboElectronicConceptsOfNotes.DisplayMember = "Name"
                            cboElectronicConceptsOfNotes.ValueMember = "ID"
                            cboElectronicConceptsOfNotes.Visible = True
                            cboElectronicConceptsOfNotes.SelectedValue = .ElectronicConcept
                        End If
                    End If
                    End If
                   
                End With

                mdsSettlements.Tables(0).TableName = "Settlements"

                Me.grdSettlements.DataSource = mdsSettlements.Tables(0)
                Me.grdSettlements.TableStyles(0).MappingName = mdsSettlements.Tables(0).TableName
                Me.grdSettlements.TableStyles(0).GridColumnStyles(0).MappingName = "ID"
                Me.grdSettlements.TableStyles(0).GridColumnStyles(1).MappingName = "ConceptID"
                Me.grdSettlements.TableStyles(0).GridColumnStyles(2).MappingName = "Description"
                Me.grdSettlements.TableStyles(0).GridColumnStyles(3).MappingName = "Observation"
                Me.grdSettlements.TableStyles(0).GridColumnStyles(4).MappingName = "SettlementTypeID"
                Me.grdSettlements.TableStyles(0).GridColumnStyles(5).MappingName = "AccountID"
                Me.grdSettlements.TableStyles(0).GridColumnStyles(6).MappingName = "ThirdPartyTypeID"

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objConcept = Nothing
            End Try
        End Sub

        Private Sub SaveItem()
            Dim objConcept As New Concepts.clsConcepts
            Dim dsTemp As DataSet
            Dim intIndex As Integer
            Dim objRow As DataRow

            If mValidate() = True Then
                dsTemp = mdsSettlements
                mdsSettlements = Nothing

                Call mCreateDataSet()

                For intIndex = 0 To dsTemp.Tables(0).Rows.Count - 1
                    Select Case dsTemp.Tables(0).Rows(intIndex).RowState
                        Case DataRowState.Added
                            objRow = mdsSettlements.Tables("Settlements").NewRow
                            objRow("ID") = dsTemp.Tables(0).Rows(intIndex).Item(0)
                            objRow("ConceptID") = dsTemp.Tables(0).Rows(intIndex).Item(1)
                            objRow("AccountID") = dsTemp.Tables(0).Rows(intIndex).Item(4)
                            objRow("Description") = dsTemp.Tables(0).Rows(intIndex).Item(2)
                            objRow("Observation") = dsTemp.Tables(0).Rows(intIndex).Item(3)
                            objRow("Sign") = dsTemp.Tables(0).Rows(intIndex).Item(5)
                            objRow("SettlementTypeID") = dsTemp.Tables(0).Rows(intIndex).Item(6)
                            objRow("ThirdPartyTypeID") = dsTemp.Tables(0).Rows(intIndex).Item(7)

                            mdsSettlements.Tables("Settlements").Rows.Add(objRow)

                            objRow = Nothing
                        Case DataRowState.Modified
                            objRow = mdsSettlements.Tables("Settlements").NewRow
                            objRow("ID") = dsTemp.Tables(0).Rows(intIndex).Item(0)
                            objRow("ConceptID") = dsTemp.Tables(0).Rows(intIndex).Item(1)
                            objRow("AccountID") = dsTemp.Tables(0).Rows(intIndex).Item(4)
                            objRow("Description") = dsTemp.Tables(0).Rows(intIndex).Item(2)
                            objRow("Observation") = dsTemp.Tables(0).Rows(intIndex).Item(3)
                            objRow("Sign") = dsTemp.Tables(0).Rows(intIndex).Item(5)
                            objRow("SettlementTypeID") = dsTemp.Tables(0).Rows(intIndex).Item(6)
                            objRow("ThirdPartyTypeID") = dsTemp.Tables(0).Rows(intIndex).Item(7)

                            mdsSettlements.Tables("Settlements").Rows.Add(objRow)

                            objRow = Nothing
                        Case DataRowState.Unchanged
                            objRow = mdsSettlements.Tables("Settlements").NewRow
                            objRow("ID") = dsTemp.Tables(0).Rows(intIndex).Item(0)
                            objRow("ConceptID") = dsTemp.Tables(0).Rows(intIndex).Item(1)
                            objRow("AccountID") = dsTemp.Tables(0).Rows(intIndex).Item(4)
                            objRow("Description") = dsTemp.Tables(0).Rows(intIndex).Item(2)
                            objRow("Observation") = dsTemp.Tables(0).Rows(intIndex).Item(3)
                            objRow("Sign") = dsTemp.Tables(0).Rows(intIndex).Item(5)
                            objRow("SettlementTypeID") = dsTemp.Tables(0).Rows(intIndex).Item(6)
                            objRow("ThirdPartyTypeID") = dsTemp.Tables(0).Rows(intIndex).Item(7)

                            mdsSettlements.Tables("Settlements").Rows.Add(objRow)

                            objRow = Nothing
                    End Select
                Next

                Try
                    With objConcept
                        .UdlFileName = gstrBackOfficeUDLName
                        .AccountDocumentID = Me.cboListDocument.SelectedValue
                        .Description = Me.txtName.Text
                        .ID = mintConceptID
                        .Sign = Me.cboSingConcept.Text
                        .Settlements = mdsSettlements
                        .ToEliminate = Me.chkToEliminate.Checked
                        If Integra_Base.GlobalVars.MblnhandledEB
                            If chkElectronicNotes.CheckState = CheckState.Indeterminate Or chkElectronicNotes.CheckState = CheckState.Unchecked Then
                            .HaveElectronicConcept = False
                        Else
                            .HaveElectronicConcept = True
                            .ElectronicConcept = Convert.ToInt32(cboElectronicConceptsOfNotes.SelectedValue)
                        End If
                        End If
                      


                        .Save(gstrUsuario)
                    End With

                    Call gTlbActivateNavigation()

                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)

                    Call gTlbSaveToolBarState(Me.Name)

                    Call ListGrilla()

                    Me.tabConcepts.SelectedTab = Me.tabList

                Catch ex As Exception
                    MessageBox.Show(ex.Message, Me.Text)
                Finally
                    objConcept = Nothing
                End Try
            End If
        End Sub

        Private Sub Search()
            Dim frmSearch As New frmSearchConcepts

            frmSearch.ShowDialog()

            If Not (frmSearch.ListConcepts Is Nothing) Then

                mintRowCount = frmSearch.ListConcepts.Tables(0).Rows.Count - 1

                Me.grdListConcepts.DataSource = frmSearch.ListConcepts.Tables(0)
                Me.grdListConcepts.TableStyles(0).MappingName = frmSearch.ListConcepts.Tables(0).TableName
                Me.grdListConcepts.TableStyles(0).GridColumnStyles(0).MappingName = "ID"
                Me.grdListConcepts.TableStyles(0).GridColumnStyles(1).MappingName = "Description"
                Me.grdListConcepts.TableStyles(0).GridColumnStyles(2).MappingName = "AccountDocumentName"
            End If

            frmSearch = Nothing
        End Sub

        Private Sub DeleteItem()
            Dim objConcept As New Concepts.clsConcepts
            Dim intConceptID As Integer
            Dim intError As Integer
            Dim blnToEliminate As Boolean
            Dim Result As Windows.Forms.DialogResult
            Try
                If Me.grdListConcepts.DataSource.Rows.Count > 0 Then
                    intConceptID = Me.grdListConcepts.Item(Me.grdListConcepts.CurrentCell.RowNumber, 0)
                    blnToEliminate = Me.grdListConcepts.Item(Me.grdListConcepts.CurrentCell.RowNumber, 4)

                    Result = MessageBox.Show("Desea Eliminar este concepto?", "Administración", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
                    If Result = DialogResult.No Then
                        Exit Sub
                    Else
                        If blnToEliminate = True Then
                            With objConcept
                                .UdlFileName = gstrBackOfficeUDLName
                                .ID = intConceptID
                                .Description = Me.grdListConcepts.Item(Me.grdListConcepts.CurrentCell.RowNumber, 1)
                                intError = .Delete(gstrUsuario)
                            End With
                            If intError > 0 And intError = 1 Then
                                MessageBox.Show("No sepudo eliminar el Concepto selecionado", "BackOffice", MessageBoxButtons.OK, MessageBoxIcon.Error)
                            Else
                                Call ListGrilla()
                            End If

                            objConcept = Nothing
                        Else
                            MessageBox.Show("Este Concepto no se puede Borrar es Exclusivo del Sistema", "BackOffice", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        End If
                    End If
                Else
                    MessageBox.Show("No hay Conceptos para Borrar", "BackOffice", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            Catch ex As Exception
                MessageBox.Show(ex.Message, "BackOffice", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Function mValidate() As Boolean
            Dim intIndex As Integer

            mValidate = True

            If Len(Me.txtName.Text) = 0 Then
                MessageBox.Show("Falta digitar la descripción del Concepto", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If

            If mdsSettlements.Tables(0).Rows.Count = 0 Then
                MessageBox.Show("Falta ingresar los asientos contables del concepto", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If

            If Len(Me.cboSingConcept.Text) = 0 Then
                MessageBox.Show("Falta selecionar el signo del concepto", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If

            If mintConceptID = 0 Then
                Dim objConcepts As New Concepts.clsConcepts
                Dim dsConcepts As DataSet

                Try
                    objConcepts.UdlFileName = gstrBackOfficeUDLName
                    objConcepts.Description = Me.txtName.Text
                    objConcepts.AccountDocumentID = Me.cboListDocument.SelectedValue
                    dsConcepts = objConcepts.List

                    If dsConcepts.Tables(0).Rows.Count > 0 Then
                        For intIndex = 0 To dsConcepts.Tables(0).Rows.Count - 1
                            If dsConcepts.Tables(0).Rows(intIndex).Item(1) = Me.txtName.Text Then
                                MessageBox.Show("Concepto ya existe", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                                mValidate = False
                            End If
                            If mValidate = False Then
                                Exit Function
                            End If
                        Next
                    End If
                Catch ex As Exception
                    MessageBox.Show(ex.Message, Me.Text)
                Finally
                    objConcepts = Nothing
                    dsConcepts = Nothing
                End Try
            End If
        End Function

        Private Sub mCreateDataSet()
            Dim dtDataTable As DataTable
            Dim dcDataColumn As DataColumn

            mdsSettlements = New DataSet

            dtDataTable = New DataTable("Settlements")

            dcDataColumn = New DataColumn("ID", System.Type.GetType("System.Int32"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("ConceptID", System.Type.GetType("System.Int32"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("Description", System.Type.GetType("System.String"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("Observation", System.Type.GetType("System.String"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("AccountID", System.Type.GetType("System.Int32"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("Sign", System.Type.GetType("System.String"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("SettlementTypeID", System.Type.GetType("System.String"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("ThirdPartyTypeID", System.Type.GetType("System.Int32"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            mdsSettlements.Tables.Add(dtDataTable)
            dtDataTable = Nothing
        End Sub

        Private Sub LoadSettlementType()
            Me.cboListSettlementType.DataSource = Nothing
            Me.cboListSettlementType.Items.Clear()

            Me.cboListSettlementType.Items.Add("Crédito")
            Me.cboListSettlementType.Items.Add("Débito")
        End Sub

        Private Sub grdSettlements_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles grdSettlements.DoubleClick
            Dim objAccounts As New Accounts.clsAccounts

            mintRowEdit = Me.grdSettlements.CurrentCell.RowNumber

            If IsDBNull(Me.grdSettlements.Item(Me.grdSettlements.CurrentCell.RowNumber, 2)) Then
                Me.txtDescription.Text = ""
            Else
                Me.txtDescription.Text = Me.grdSettlements.Item(Me.grdSettlements.CurrentCell.RowNumber, 2)
            End If

            If IsDBNull(Me.grdSettlements.Item(Me.grdSettlements.CurrentCell.RowNumber, 3)) Then
                Me.txtObservation.Text = ""
            Else
                Me.txtObservation.Text = Me.grdSettlements.Item(Me.grdSettlements.CurrentCell.RowNumber, 3)
            End If

            'Me.cboListSign.SelectedIndex = CType(Me.grdSettlements.Item(Me.grdSettlements.CurrentCell.RowNumber, 5), Integer)

            If Me.grdSettlements.Item(Me.grdSettlements.CurrentCell.RowNumber, 4) = "C" Then
                Me.cboListSettlementType.SelectedIndex = 0
            Else
                Me.cboListSettlementType.SelectedIndex = 1
            End If

            mintCountID = Me.grdSettlements.Item(Me.grdSettlements.CurrentCell.RowNumber, 5)

            If Me.grdSettlements.Item(Me.grdSettlements.CurrentCell.RowNumber, 6) > 0 Then
                Me.cboListThridType.SelectedValue = Me.grdSettlements.Item(Me.grdSettlements.CurrentCell.RowNumber, 6)
                Me.cboListThridType.Visible = True
                Me.lblThridType.Visible = True
            Else
                Me.cboListThridType.Visible = False
                Me.lblThridType.Visible = False
            End If

            Try
                With objAccounts
                    .UdlFileName = gstrBackOfficeUDLName
                    .ID = mintCountID
                    .AccountCode = ""
                    .Load()

                    Me.txtAccount.Text = .AccountCode
                End With

            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

            Finally
                objAccounts = Nothing
            End Try

            mblnEdit = True
        End Sub

        Private Sub cmdAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAdd.Click
            If mValidateAddSettlement() = True Then
                Dim objRow As DataRow

                If mblnEdit = True And Me.grdSettlements.DataSource.Rows.Count > 0 Then
                    Me.grdSettlements.Item(Me.grdSettlements.CurrentCell.RowNumber, 2) = Me.txtDescription.Text
                    Me.grdSettlements.Item(Me.grdSettlements.CurrentCell.RowNumber, 3) = Me.txtObservation.Text

                    'Me.grdSettlements.Item(Me.grdSettlements.CurrentCell.RowNumber, 5) = CType(Me.cboListSign.SelectedIndex, String)
                    Me.grdSettlements.Item(Me.grdSettlements.CurrentCell.RowNumber, 5) = mintCountID

                    If Me.cboListSettlementType.SelectedIndex = 0 Then
                        Me.grdSettlements.Item(Me.grdSettlements.CurrentCell.RowNumber, 4) = "C"
                    Else
                        Me.grdSettlements.Item(Me.grdSettlements.CurrentCell.RowNumber, 4) = "D"
                    End If

                    If Me.cboListThridType.Visible = True Then
                        Me.grdSettlements.Item(Me.grdSettlements.CurrentCell.RowNumber, 6) = Me.cboListThridType.SelectedValue
                    Else
                        Me.grdSettlements.Item(Me.grdSettlements.CurrentCell.RowNumber, 6) = 0
                    End If
                Else
                    objRow = mdsSettlements.Tables("Settlements").NewRow
                    objRow("ID") = 0
                    objRow("ConceptID") = mintConceptID
                    objRow("AccountID") = mintCountID
                    objRow("Description") = Me.txtDescription.Text
                    objRow("Observation") = Me.txtObservation.Text
                    objRow("Sign") = "0"
                    If Me.cboListSettlementType.SelectedIndex = 0 Then
                        objRow("SettlementTypeID") = "C"
                    Else
                        objRow("SettlementTypeID") = "D"
                    End If

                    If Me.cboListThridType.Visible = True Then
                        objRow("ThirdPartyTypeID") = Me.cboListThridType.SelectedValue
                    Else
                        objRow("ThirdPartyTypeID") = 0
                    End If

                    mdsSettlements.Tables("Settlements").Rows.Add(objRow)
                End If

                mblnEdit = False
            End If
        End Sub

        Private Sub cmdSearchAccount_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSearchAccount.Click
            Dim objAccountSearch As New frmAccountsSearch
            Dim objAccount As Accounts.clsAccounts

            objAccountSearch.ShowDialog()

            If objAccountSearch.OK = True Then
                objAccount = objAccountSearch.Account

                mintCountID = objAccount.ID
                Me.txtAccount.Text = objAccount.AccountCode

                If objAccount.ThirdParty = True Or objAccount.AccountCharacteristicID > 0 Then
                    Me.lblThridType.Visible = True
                    Me.cboListThridType.Visible = True
                Else
                    Me.lblThridType.Visible = False
                    Me.cboListThridType.Visible = False
                End If

                Me.cmdAdd.Enabled = True
            End If

            objAccount = Nothing
            objAccountSearch = Nothing
        End Sub

        'Private Sub frmConcepts_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        '    Call gTlbRestoreToolBarState(Me.Name)
        'End Sub

        'Private Sub frmConcepts_Deactivate(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Deactivate
        '    Call gTlbActivateNavigation()
        '    Call gTlbActivatedEdition()
        'End Sub

        Private Sub tabConcepts_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles tabConcepts.SelectedIndexChanged
            If Me.tabConcepts.SelectedTab Is Me.tabDetail Then
                If Me.grdListConcepts.DataSource.Rows.Count > 0 Then
                    Call EditItem()
                End If
            End If
        End Sub

        Private Function mValidateAddSettlement() As Boolean
            mValidateAddSettlement = True

            If Len(Me.txtDescription.Text) = 0 Then
                MessageBox.Show("Falta digitar la descripción del Asiento", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidateAddSettlement = False
                Exit Function
            End If

            If Len(Me.txtObservation.Text) = 0 Then
                MessageBox.Show("Falta digitar la observación del Asiento", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidateAddSettlement = False
                Exit Function
            End If

            If Len(Me.txtAccount.Text) = 0 Then
                MessageBox.Show("Falta selecionar la cuenta contable del Asiento", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidateAddSettlement = False
                Exit Function
            End If
        End Function


        Private Sub cmdDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdDelete.Click
            If Me.grdSettlements.DataSource.Rows.Count > 0 Then
                Dim mintDelID As New Integer
                mintDelID = Me.grdSettlements.CurrentCell.RowNumber

                Me.grdSettlements.DataSource.Rows.RemoveAt(mintDelID)
                mblnEdit = False
            End If
        End Sub

        Private Sub GroupBox2_Enter(sender As System.Object, e As System.EventArgs) Handles GroupBox2.Enter

        End Sub

        Private Sub cboSingConcept_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) Handles cboSingConcept.SelectedIndexChanged

        End Sub

        Private Sub grdListConcepts_Navigate(sender As System.Object, ne As System.Windows.Forms.NavigateEventArgs) Handles grdListConcepts.Navigate

        End Sub

        Private Sub cboListDocument_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboListDocument.SelectedIndexChanged

            If Not IsNothing(cboListDocument.DataSource) Then
                If Not TypeOf (cboListDocument.SelectedValue) Is System.Data.DataRowView Then
                    mintAccDocID = Convert.ToInt32(cboListDocument.SelectedValue)
                    If Integra_Base.GlobalVars.MblnhandledEB
 Select Case mintAccDocID
                        Case 2
                            chkElectronicNotes.Visible = True
                        Case 3
                            chkElectronicNotes.Visible = True
                        Case Else
                            chkElectronicNotes.Visible = False
                            chkElectronicNotes.CheckState = CheckState.Unchecked
                            cboElectronicConceptsOfNotes.Visible = False
                    End Select
                    End If
                   
                End If


            End If

        End Sub

        Private Sub chkElectronicNotes_CheckedChanged(sender As Object, e As EventArgs) Handles chkElectronicNotes.CheckedChanged
            If chkElectronicNotes.CheckState = CheckState.Checked Then
                Dim objConcept As New Concepts.clsConcepts
                objConcept.UdlFileName = gstrBackOfficeUDLName
                cboElectronicConceptsOfNotes.DataSource = objConcept.List_FE_Concepts(mintAccDocID).Tables(0)
                cboElectronicConceptsOfNotes.DisplayMember = "Name"
                cboElectronicConceptsOfNotes.ValueMember = "ID"
                cboElectronicConceptsOfNotes.Visible = True
            End If
            If chkElectronicNotes.CheckState = CheckState.Unchecked Or chkElectronicNotes.CheckState = CheckState.Indeterminate Then
                cboElectronicConceptsOfNotes.Visible = False
            End If
        End Sub
    End Class

End Namespace
