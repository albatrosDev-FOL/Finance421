Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports ThirdParties

Namespace Administration

    Public Class frmCompanies
        Inherits IntegraMenuUserC.ucIntegraBase


        Public Event Desechar(ByVal TagID As Integer)




#Region " Windows Form Designer generated code "

        Public Sub New()
            MyBase.New()

            'This call is required by the Windows Form Designer.
            InitializeComponent()
            LoadDataConceptsContingency()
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
        Friend WithEvents tabList As System.Windows.Forms.TabPage
        Friend WithEvents tabDetail As System.Windows.Forms.TabPage
        Friend WithEvents grdList As System.Windows.Forms.DataGrid
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents txtName As System.Windows.Forms.TextBox
        Friend WithEvents lblAddress As IntegraMenuUserC.uscLabel
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents txtNit As System.Windows.Forms.TextBox
        Friend WithEvents Label1 As IntegraMenuUserC.uscLabel
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents cboDocument As System.Windows.Forms.ComboBox
        Friend WithEvents Label3 As IntegraMenuUserC.uscLabel
        Friend WithEvents cboTransaction As System.Windows.Forms.ComboBox
        Friend WithEvents DataGridTextBoxColumn4 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn5 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn6 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn7 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents txtPlan As System.Windows.Forms.TextBox
        Friend WithEvents lblPlan As IntegraMenuUserC.uscLabel
        Friend WithEvents txtSuper As System.Windows.Forms.TextBox
        Friend WithEvents lblSuper As IntegraMenuUserC.uscLabel
        Friend WithEvents TabFECompany As TabPage
        Friend WithEvents GroupBoxFECompany As GroupBox
        Friend WithEvents ComboBoxReg As ComboBox
        Friend WithEvents TextBoxPrefix As TextBox
        Friend WithEvents Label12 As IntegraMenuUserC.uscLabel
        Friend WithEvents ComboBoxDoc As ComboBox
        Friend WithEvents ComboBoxTipCont As ComboBox
        Friend WithEvents TextBoxSocR As TextBox
        Friend WithEvents TextBoxComName As TextBox
        Friend WithEvents TextBoxIdent As TextBox
        Friend WithEvents Label9 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label8 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label7 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label6 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label5 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label4 As IntegraMenuUserC.uscLabel
        Friend WithEvents ButtonOblFE As Button
        Friend WithEvents Errp As ErrorProvider
        Friend WithEvents UscLabel1 As IntegraMenuUserC.uscLabel
        Friend WithEvents CheckBoxConsol As CheckBox
        Friend WithEvents lblHandledEB As IntegraMenuUserC.uscLabel
        Friend WithEvents chkhandledEB As CheckBox
        Public WithEvents txtDV As TextBox
        Friend WithEvents LabelDV As IntegraMenuUserC.uscLabel
        Friend WithEvents lblContingency As IntegraMenuUserC.uscLabel
        Friend WithEvents chkContingency As CheckBox
        Friend WithEvents grbxContingencyConcept As GroupBox
        Friend WithEvents cboConceptContingency As ComboBox
        Friend WithEvents lblConceptContingency As IntegraMenuUserC.uscLabel
        Friend WithEvents Label2 As IntegraMenuUserC.uscLabel

        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmCompanies))
        Me.tabListDetail = New System.Windows.Forms.TabControl()
        Me.tabList = New System.Windows.Forms.TabPage()
        Me.grdList = New System.Windows.Forms.DataGrid()
        Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
        Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn5 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn6 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn7 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.tabDetail = New System.Windows.Forms.TabPage()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.grbxContingencyConcept = New System.Windows.Forms.GroupBox()
        Me.cboConceptContingency = New System.Windows.Forms.ComboBox()
        Me.lblConceptContingency = New IntegraMenuUserC.uscLabel()
        Me.lblContingency = New IntegraMenuUserC.uscLabel()
        Me.chkContingency = New System.Windows.Forms.CheckBox()
        Me.txtDV = New System.Windows.Forms.TextBox()
        Me.LabelDV = New IntegraMenuUserC.uscLabel()
        Me.lblHandledEB = New IntegraMenuUserC.uscLabel()
        Me.chkhandledEB = New System.Windows.Forms.CheckBox()
        Me.UscLabel1 = New IntegraMenuUserC.uscLabel()
        Me.CheckBoxConsol = New System.Windows.Forms.CheckBox()
        Me.Label3 = New IntegraMenuUserC.uscLabel()
        Me.cboTransaction = New System.Windows.Forms.ComboBox()
        Me.Label2 = New IntegraMenuUserC.uscLabel()
        Me.cboDocument = New System.Windows.Forms.ComboBox()
        Me.txtPlan = New System.Windows.Forms.TextBox()
        Me.lblPlan = New IntegraMenuUserC.uscLabel()
        Me.txtNit = New System.Windows.Forms.TextBox()
        Me.txtSuper = New System.Windows.Forms.TextBox()
        Me.Label1 = New IntegraMenuUserC.uscLabel()
        Me.lblSuper = New IntegraMenuUserC.uscLabel()
        Me.txtName = New System.Windows.Forms.TextBox()
        Me.lblAddress = New IntegraMenuUserC.uscLabel()
        Me.TabFECompany = New System.Windows.Forms.TabPage()
        Me.GroupBoxFECompany = New System.Windows.Forms.GroupBox()
        Me.ButtonOblFE = New System.Windows.Forms.Button()
        Me.ComboBoxReg = New System.Windows.Forms.ComboBox()
        Me.TextBoxPrefix = New System.Windows.Forms.TextBox()
        Me.Label12 = New IntegraMenuUserC.uscLabel()
        Me.ComboBoxDoc = New System.Windows.Forms.ComboBox()
        Me.ComboBoxTipCont = New System.Windows.Forms.ComboBox()
        Me.TextBoxSocR = New System.Windows.Forms.TextBox()
        Me.TextBoxComName = New System.Windows.Forms.TextBox()
        Me.TextBoxIdent = New System.Windows.Forms.TextBox()
        Me.Label9 = New IntegraMenuUserC.uscLabel()
        Me.Label8 = New IntegraMenuUserC.uscLabel()
        Me.Label7 = New IntegraMenuUserC.uscLabel()
        Me.Label6 = New IntegraMenuUserC.uscLabel()
        Me.Label5 = New IntegraMenuUserC.uscLabel()
        Me.Label4 = New IntegraMenuUserC.uscLabel()
        Me.Errp = New System.Windows.Forms.ErrorProvider(Me.components)
        Me.tabListDetail.SuspendLayout
        Me.tabList.SuspendLayout
        CType(Me.grdList,System.ComponentModel.ISupportInitialize).BeginInit
        Me.tabDetail.SuspendLayout
        Me.GroupBox1.SuspendLayout
        Me.grbxContingencyConcept.SuspendLayout
        Me.TabFECompany.SuspendLayout
        Me.GroupBoxFECompany.SuspendLayout
        CType(Me.Errp,System.ComponentModel.ISupportInitialize).BeginInit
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
        'tabListDetail
        '
        Me.tabListDetail.Controls.Add(Me.tabList)
        Me.tabListDetail.Controls.Add(Me.tabDetail)
        Me.tabListDetail.Controls.Add(Me.TabFECompany)
        Me.tabListDetail.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tabListDetail.Location = New System.Drawing.Point(0, 59)
        Me.tabListDetail.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.tabListDetail.Name = "tabListDetail"
        Me.tabListDetail.SelectedIndex = 0
        Me.tabListDetail.Size = New System.Drawing.Size(2546, 1405)
        Me.tabListDetail.TabIndex = 0
        '
        'tabList
        '
        Me.tabList.Controls.Add(Me.grdList)
        Me.tabList.Location = New System.Drawing.Point(8, 40)
        Me.tabList.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.tabList.Name = "tabList"
        Me.tabList.Size = New System.Drawing.Size(2530, 1357)
        Me.tabList.TabIndex = 0
        Me.tabList.Text = "Lista"
        '
        'grdList
        '
        Me.grdList.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom)  _
            Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.grdList.DataMember = ""
        Me.grdList.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.grdList.Location = New System.Drawing.Point(7, 6)
        Me.grdList.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.grdList.Name = "grdList"
        Me.grdList.ReadOnly = true
        Me.grdList.Size = New System.Drawing.Size(2529, 1353)
        Me.grdList.TabIndex = 0
        Me.grdList.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
        '
        'DataGridTableStyle1
        '
        Me.DataGridTableStyle1.DataGrid = Me.grdList
        Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3, Me.DataGridTextBoxColumn4, Me.DataGridTextBoxColumn5, Me.DataGridTextBoxColumn6, Me.DataGridTextBoxColumn7})
        Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.DataGridTableStyle1.ReadOnly = true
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
        Me.DataGridTextBoxColumn2.HeaderText = "Nombre"
        Me.DataGridTextBoxColumn2.Width = 200
        '
        'DataGridTextBoxColumn3
        '
        Me.DataGridTextBoxColumn3.Format = ""
        Me.DataGridTextBoxColumn3.FormatInfo = Nothing
        Me.DataGridTextBoxColumn3.HeaderText = "Nit"
        Me.DataGridTextBoxColumn3.Width = 200
        '
        'DataGridTextBoxColumn4
        '
        Me.DataGridTextBoxColumn4.Format = ""
        Me.DataGridTextBoxColumn4.FormatInfo = Nothing
        Me.DataGridTextBoxColumn4.HeaderText = "Comprobante de Cancelación"
        Me.DataGridTextBoxColumn4.Width = 200
        '
        'DataGridTextBoxColumn5
        '
        Me.DataGridTextBoxColumn5.Format = ""
        Me.DataGridTextBoxColumn5.FormatInfo = Nothing
        Me.DataGridTextBoxColumn5.HeaderText = "Comprobante de NIIF"
        Me.DataGridTextBoxColumn5.Width = 200
        '
        'DataGridTextBoxColumn6
        '
        Me.DataGridTextBoxColumn6.Format = ""
        Me.DataGridTextBoxColumn6.FormatInfo = Nothing
        Me.DataGridTextBoxColumn6.HeaderText = "SuperIntendencia"
        Me.DataGridTextBoxColumn6.Width = 200
        '
        'DataGridTextBoxColumn7
        '
        Me.DataGridTextBoxColumn7.Format = ""
        Me.DataGridTextBoxColumn7.FormatInfo = Nothing
        Me.DataGridTextBoxColumn7.HeaderText = "Plan de Cuentas"
        Me.DataGridTextBoxColumn7.Width = 200
        '
        'tabDetail
        '
        Me.tabDetail.Controls.Add(Me.GroupBox1)
        Me.tabDetail.Location = New System.Drawing.Point(8, 40)
        Me.tabDetail.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.tabDetail.Name = "tabDetail"
        Me.tabDetail.Size = New System.Drawing.Size(2530, 1357)
        Me.tabDetail.TabIndex = 1
        Me.tabDetail.Text = "Detalle"
        '
        'GroupBox1
        '
        Me.GroupBox1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom)  _
            Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.GroupBox1.Controls.Add(Me.grbxContingencyConcept)
        Me.GroupBox1.Controls.Add(Me.lblContingency)
        Me.GroupBox1.Controls.Add(Me.chkContingency)
        Me.GroupBox1.Controls.Add(Me.txtDV)
        Me.GroupBox1.Controls.Add(Me.LabelDV)
        Me.GroupBox1.Controls.Add(Me.lblHandledEB)
        Me.GroupBox1.Controls.Add(Me.chkhandledEB)
        Me.GroupBox1.Controls.Add(Me.UscLabel1)
        Me.GroupBox1.Controls.Add(Me.CheckBoxConsol)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.cboTransaction)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.cboDocument)
        Me.GroupBox1.Controls.Add(Me.txtPlan)
        Me.GroupBox1.Controls.Add(Me.lblPlan)
        Me.GroupBox1.Controls.Add(Me.txtNit)
        Me.GroupBox1.Controls.Add(Me.txtSuper)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.lblSuper)
        Me.GroupBox1.Controls.Add(Me.txtName)
        Me.GroupBox1.Controls.Add(Me.lblAddress)
        Me.GroupBox1.Location = New System.Drawing.Point(17, 14)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.GroupBox1.Size = New System.Drawing.Size(4585, 1824)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = false
        '
        'grbxContingencyConcept
        '
        Me.grbxContingencyConcept.Controls.Add(Me.cboConceptContingency)
        Me.grbxContingencyConcept.Controls.Add(Me.lblConceptContingency)
        Me.grbxContingencyConcept.Location = New System.Drawing.Point(17, 596)
        Me.grbxContingencyConcept.Margin = New System.Windows.Forms.Padding(4)
        Me.grbxContingencyConcept.Name = "grbxContingencyConcept"
        Me.grbxContingencyConcept.Padding = New System.Windows.Forms.Padding(4)
        Me.grbxContingencyConcept.Size = New System.Drawing.Size(1460, 128)
        Me.grbxContingencyConcept.TabIndex = 130
        Me.grbxContingencyConcept.TabStop = false
        Me.grbxContingencyConcept.Text = "Seleccione el motivo por el cual se activa la facturación en contingencia"
        '
        'cboConceptContingency
        '
        Me.cboConceptContingency.Location = New System.Drawing.Point(371, 52)
        Me.cboConceptContingency.Margin = New System.Windows.Forms.Padding(4)
        Me.cboConceptContingency.Name = "cboConceptContingency"
        Me.cboConceptContingency.Size = New System.Drawing.Size(1005, 34)
        Me.cboConceptContingency.TabIndex = 131
        '
        'lblConceptContingency
        '
        Me.lblConceptContingency.AutoSize = true
        Me.lblConceptContingency.Location = New System.Drawing.Point(9, 52)
        Me.lblConceptContingency.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblConceptContingency.Name = "lblConceptContingency"
        Me.lblConceptContingency.Size = New System.Drawing.Size(105, 26)
        Me.lblConceptContingency.TabIndex = 130
        Me.lblConceptContingency.Text = "Concepto"
        '
        'lblContingency
        '
        Me.lblContingency.AutoSize = true
        Me.lblContingency.Location = New System.Drawing.Point(13, 474)
        Me.lblContingency.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblContingency.Name = "lblContingency"
        Me.lblContingency.Size = New System.Drawing.Size(208, 26)
        Me.lblContingency.TabIndex = 129
        Me.lblContingency.Text = "Contingencia Propia"
        '
        'chkContingency
        '
        Me.chkContingency.AutoSize = true
        Me.chkContingency.Location = New System.Drawing.Point(388, 474)
        Me.chkContingency.Margin = New System.Windows.Forms.Padding(4)
        Me.chkContingency.Name = "chkContingency"
        Me.chkContingency.Size = New System.Drawing.Size(28, 27)
        Me.chkContingency.TabIndex = 128
        Me.chkContingency.UseVisualStyleBackColor = true
        '
        'txtDV
        '
        Me.txtDV.Enabled = false
        Me.txtDV.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.txtDV.Location = New System.Drawing.Point(776, 90)
        Me.txtDV.Margin = New System.Windows.Forms.Padding(2, 4, 2, 4)
        Me.txtDV.Name = "txtDV"
        Me.txtDV.Size = New System.Drawing.Size(34, 32)
        Me.txtDV.TabIndex = 126
        '
        'LabelDV
        '
        Me.LabelDV.AutoSize = true
        Me.LabelDV.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.LabelDV.Location = New System.Drawing.Point(745, 94)
        Me.LabelDV.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.LabelDV.Name = "LabelDV"
        Me.LabelDV.Size = New System.Drawing.Size(19, 26)
        Me.LabelDV.TabIndex = 127
        Me.LabelDV.Text = "-"
        '
        'lblHandledEB
        '
        Me.lblHandledEB.AutoSize = true
        Me.lblHandledEB.Location = New System.Drawing.Point(13, 420)
        Me.lblHandledEB.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblHandledEB.Name = "lblHandledEB"
        Me.lblHandledEB.Size = New System.Drawing.Size(313, 26)
        Me.lblHandledEB.TabIndex = 51
        Me.lblHandledEB.Text = "Maneja Facturación electrónica"
        '
        'chkhandledEB
        '
        Me.chkhandledEB.AutoSize = true
        Me.chkhandledEB.Location = New System.Drawing.Point(388, 420)
        Me.chkhandledEB.Margin = New System.Windows.Forms.Padding(4)
        Me.chkhandledEB.Name = "chkhandledEB"
        Me.chkhandledEB.Size = New System.Drawing.Size(28, 27)
        Me.chkhandledEB.TabIndex = 50
        Me.chkhandledEB.UseVisualStyleBackColor = true
        '
        'UscLabel1
        '
        Me.UscLabel1.AutoSize = true
        Me.UscLabel1.Location = New System.Drawing.Point(13, 362)
        Me.UscLabel1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.UscLabel1.Name = "UscLabel1"
        Me.UscLabel1.Size = New System.Drawing.Size(218, 26)
        Me.UscLabel1.TabIndex = 49
        Me.UscLabel1.Text = "Agencia Consolidada"
        '
        'CheckBoxConsol
        '
        Me.CheckBoxConsol.AutoSize = true
        Me.CheckBoxConsol.Location = New System.Drawing.Point(388, 362)
        Me.CheckBoxConsol.Margin = New System.Windows.Forms.Padding(4)
        Me.CheckBoxConsol.Name = "CheckBoxConsol"
        Me.CheckBoxConsol.Size = New System.Drawing.Size(28, 27)
        Me.CheckBoxConsol.TabIndex = 48
        Me.CheckBoxConsol.UseVisualStyleBackColor = true
        '
        'Label3
        '
        Me.Label3.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom)  _
            Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.Label3.AutoSize = true
        Me.Label3.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.Label3.Location = New System.Drawing.Point(13, 202)
        Me.Label3.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(221, 26)
        Me.Label3.TabIndex = 47
        Me.Label3.Text = "Comprobante de NIIF"
        Me.Label3.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'cboTransaction
        '
        Me.cboTransaction.DropDownWidth = 200
        Me.cboTransaction.Enabled = false
        Me.cboTransaction.Location = New System.Drawing.Point(388, 196)
        Me.cboTransaction.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.cboTransaction.Name = "cboTransaction"
        Me.cboTransaction.Size = New System.Drawing.Size(643, 34)
        Me.cboTransaction.TabIndex = 3
        '
        'Label2
        '
        Me.Label2.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom)  _
            Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.Label2.AutoSize = true
        Me.Label2.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.Label2.Location = New System.Drawing.Point(13, 148)
        Me.Label2.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(300, 26)
        Me.Label2.TabIndex = 45
        Me.Label2.Text = "Comprobante de Cancelación"
        Me.Label2.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'cboDocument
        '
        Me.cboDocument.DropDownWidth = 200
        Me.cboDocument.Enabled = false
        Me.cboDocument.Location = New System.Drawing.Point(388, 142)
        Me.cboDocument.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.cboDocument.Name = "cboDocument"
        Me.cboDocument.Size = New System.Drawing.Size(643, 34)
        Me.cboDocument.TabIndex = 2
        '
        'txtPlan
        '
        Me.txtPlan.Location = New System.Drawing.Point(388, 302)
        Me.txtPlan.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.txtPlan.MaxLength = 50
        Me.txtPlan.Name = "txtPlan"
        Me.txtPlan.Size = New System.Drawing.Size(643, 32)
        Me.txtPlan.TabIndex = 5
        '
        'lblPlan
        '
        Me.lblPlan.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom)  _
            Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.lblPlan.AutoSize = true
        Me.lblPlan.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.lblPlan.Location = New System.Drawing.Point(13, 308)
        Me.lblPlan.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.lblPlan.Name = "lblPlan"
        Me.lblPlan.Size = New System.Drawing.Size(173, 26)
        Me.lblPlan.TabIndex = 42
        Me.lblPlan.Text = "Plan de Cuentas"
        Me.lblPlan.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'txtNit
        '
        Me.txtNit.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom)  _
            Or System.Windows.Forms.AnchorStyles.Left),System.Windows.Forms.AnchorStyles)
        Me.txtNit.Location = New System.Drawing.Point(388, 90)
        Me.txtNit.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.txtNit.MaxLength = 50
        Me.txtNit.Name = "txtNit"
        Me.txtNit.Size = New System.Drawing.Size(346, 32)
        Me.txtNit.TabIndex = 1
        '
        'txtSuper
        '
        Me.txtSuper.Location = New System.Drawing.Point(388, 250)
        Me.txtSuper.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.txtSuper.MaxLength = 50
        Me.txtSuper.Name = "txtSuper"
        Me.txtSuper.Size = New System.Drawing.Size(643, 32)
        Me.txtSuper.TabIndex = 4
        '
        'Label1
        '
        Me.Label1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom)  _
            Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.Label1.AutoSize = true
        Me.Label1.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.Label1.Location = New System.Drawing.Point(13, 96)
        Me.Label1.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(45, 26)
        Me.Label1.TabIndex = 42
        Me.Label1.Text = "Nit:"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'lblSuper
        '
        Me.lblSuper.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom)  _
            Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.lblSuper.AutoSize = true
        Me.lblSuper.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.lblSuper.Location = New System.Drawing.Point(13, 256)
        Me.lblSuper.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.lblSuper.Name = "lblSuper"
        Me.lblSuper.Size = New System.Drawing.Size(182, 26)
        Me.lblSuper.TabIndex = 35
        Me.lblSuper.Text = "SuperIntendencia"
        Me.lblSuper.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'txtName
        '
        Me.txtName.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom)  _
            Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.txtName.Location = New System.Drawing.Point(388, 38)
        Me.txtName.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.txtName.MaxLength = 50
        Me.txtName.Name = "txtName"
        Me.txtName.Size = New System.Drawing.Size(1005, 32)
        Me.txtName.TabIndex = 0
        '
        'lblAddress
        '
        Me.lblAddress.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom)  _
            Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.lblAddress.AutoSize = true
        Me.lblAddress.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.lblAddress.Location = New System.Drawing.Point(13, 38)
        Me.lblAddress.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.lblAddress.Name = "lblAddress"
        Me.lblAddress.Size = New System.Drawing.Size(96, 26)
        Me.lblAddress.TabIndex = 35
        Me.lblAddress.Text = "Nombre:"
        Me.lblAddress.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'TabFECompany
        '
        Me.TabFECompany.BackColor = System.Drawing.SystemColors.Control
        Me.TabFECompany.Controls.Add(Me.GroupBoxFECompany)
        Me.TabFECompany.Location = New System.Drawing.Point(8, 40)
        Me.TabFECompany.Margin = New System.Windows.Forms.Padding(4)
        Me.TabFECompany.Name = "TabFECompany"
        Me.TabFECompany.Size = New System.Drawing.Size(2530, 1357)
        Me.TabFECompany.TabIndex = 2
        Me.TabFECompany.Text = "Inf del Obligado a Facturar"
        '
        'GroupBoxFECompany
        '
        Me.GroupBoxFECompany.Controls.Add(Me.ButtonOblFE)
        Me.GroupBoxFECompany.Controls.Add(Me.ComboBoxReg)
        Me.GroupBoxFECompany.Controls.Add(Me.TextBoxPrefix)
        Me.GroupBoxFECompany.Controls.Add(Me.Label12)
        Me.GroupBoxFECompany.Controls.Add(Me.ComboBoxDoc)
        Me.GroupBoxFECompany.Controls.Add(Me.ComboBoxTipCont)
        Me.GroupBoxFECompany.Controls.Add(Me.TextBoxSocR)
        Me.GroupBoxFECompany.Controls.Add(Me.TextBoxComName)
        Me.GroupBoxFECompany.Controls.Add(Me.TextBoxIdent)
        Me.GroupBoxFECompany.Controls.Add(Me.Label9)
        Me.GroupBoxFECompany.Controls.Add(Me.Label8)
        Me.GroupBoxFECompany.Controls.Add(Me.Label7)
        Me.GroupBoxFECompany.Controls.Add(Me.Label6)
        Me.GroupBoxFECompany.Controls.Add(Me.Label5)
        Me.GroupBoxFECompany.Controls.Add(Me.Label4)
        Me.GroupBoxFECompany.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupBoxFECompany.Location = New System.Drawing.Point(0, 0)
        Me.GroupBoxFECompany.Margin = New System.Windows.Forms.Padding(4)
        Me.GroupBoxFECompany.Name = "GroupBoxFECompany"
        Me.GroupBoxFECompany.Padding = New System.Windows.Forms.Padding(4)
        Me.GroupBoxFECompany.Size = New System.Drawing.Size(2530, 1357)
        Me.GroupBoxFECompany.TabIndex = 0
        Me.GroupBoxFECompany.TabStop = false
        '
        'ButtonOblFE
        '
        Me.ButtonOblFE.Location = New System.Drawing.Point(377, 342)
        Me.ButtonOblFE.Margin = New System.Windows.Forms.Padding(4)
        Me.ButtonOblFE.Name = "ButtonOblFE"
        Me.ButtonOblFE.Size = New System.Drawing.Size(303, 78)
        Me.ButtonOblFE.TabIndex = 17
        Me.ButtonOblFE.Text = "Obligaciones y Responsabilidades"
        Me.ButtonOblFE.UseVisualStyleBackColor = true
        '
        'ComboBoxReg
        '
        Me.ComboBoxReg.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboBoxReg.FormattingEnabled = true
        Me.ComboBoxReg.Location = New System.Drawing.Point(377, 204)
        Me.ComboBoxReg.Margin = New System.Windows.Forms.Padding(4)
        Me.ComboBoxReg.Name = "ComboBoxReg"
        Me.ComboBoxReg.Size = New System.Drawing.Size(502, 34)
        Me.ComboBoxReg.TabIndex = 12
        '
        'TextBoxPrefix
        '
        Me.TextBoxPrefix.Location = New System.Drawing.Point(776, 160)
        Me.TextBoxPrefix.Margin = New System.Windows.Forms.Padding(4)
        Me.TextBoxPrefix.Name = "TextBoxPrefix"
        Me.TextBoxPrefix.Size = New System.Drawing.Size(104, 32)
        Me.TextBoxPrefix.TabIndex = 11
        '
        'Label12
        '
        Me.Label12.AutoSize = true
        Me.Label12.Location = New System.Drawing.Point(739, 166)
        Me.Label12.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(19, 26)
        Me.Label12.TabIndex = 16
        Me.Label12.Text = "-"
        '
        'ComboBoxDoc
        '
        Me.ComboBoxDoc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboBoxDoc.FormattingEnabled = true
        Me.ComboBoxDoc.Location = New System.Drawing.Point(377, 118)
        Me.ComboBoxDoc.Margin = New System.Windows.Forms.Padding(4)
        Me.ComboBoxDoc.Name = "ComboBoxDoc"
        Me.ComboBoxDoc.Size = New System.Drawing.Size(502, 34)
        Me.ComboBoxDoc.TabIndex = 9
        '
        'ComboBoxTipCont
        '
        Me.ComboBoxTipCont.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboBoxTipCont.FormattingEnabled = true
        Me.ComboBoxTipCont.Items.AddRange(New Object() {"Natural", "Jurídica"})
        Me.ComboBoxTipCont.Location = New System.Drawing.Point(377, 70)
        Me.ComboBoxTipCont.Margin = New System.Windows.Forms.Padding(4)
        Me.ComboBoxTipCont.Name = "ComboBoxTipCont"
        Me.ComboBoxTipCont.Size = New System.Drawing.Size(502, 34)
        Me.ComboBoxTipCont.TabIndex = 8
        '
        'TextBoxSocR
        '
        Me.TextBoxSocR.Location = New System.Drawing.Point(377, 294)
        Me.TextBoxSocR.Margin = New System.Windows.Forms.Padding(4)
        Me.TextBoxSocR.Name = "TextBoxSocR"
        Me.TextBoxSocR.Size = New System.Drawing.Size(502, 32)
        Me.TextBoxSocR.TabIndex = 14
        '
        'TextBoxComName
        '
        Me.TextBoxComName.Location = New System.Drawing.Point(377, 250)
        Me.TextBoxComName.Margin = New System.Windows.Forms.Padding(4)
        Me.TextBoxComName.Name = "TextBoxComName"
        Me.TextBoxComName.Size = New System.Drawing.Size(502, 32)
        Me.TextBoxComName.TabIndex = 13
        '
        'TextBoxIdent
        '
        Me.TextBoxIdent.Location = New System.Drawing.Point(377, 160)
        Me.TextBoxIdent.Margin = New System.Windows.Forms.Padding(4)
        Me.TextBoxIdent.Name = "TextBoxIdent"
        Me.TextBoxIdent.Size = New System.Drawing.Size(351, 32)
        Me.TextBoxIdent.TabIndex = 10
        '
        'Label9
        '
        Me.Label9.AutoSize = true
        Me.Label9.Location = New System.Drawing.Point(113, 298)
        Me.Label9.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(153, 26)
        Me.Label9.TabIndex = 5
        Me.Label9.Text = "Razon Social: "
        '
        'Label8
        '
        Me.Label8.AutoSize = true
        Me.Label8.Location = New System.Drawing.Point(113, 254)
        Me.Label8.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(207, 26)
        Me.Label8.TabIndex = 4
        Me.Label8.Text = "Nombre Comercial: "
        '
        'Label7
        '
        Me.Label7.AutoSize = true
        Me.Label7.Location = New System.Drawing.Point(113, 210)
        Me.Label7.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(112, 26)
        Me.Label7.TabIndex = 3
        Me.Label7.Text = "Regimen: "
        '
        'Label6
        '
        Me.Label6.AutoSize = true
        Me.Label6.Location = New System.Drawing.Point(113, 166)
        Me.Label6.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(214, 26)
        Me.Label6.TabIndex = 2
        Me.Label6.Text = "Identificacion Fiscal: "
        '
        'Label5
        '
        Me.Label5.AutoSize = true
        Me.Label5.Location = New System.Drawing.Point(113, 122)
        Me.Label5.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(179, 26)
        Me.Label5.TabIndex = 1
        Me.Label5.Text = "Tipo documento: "
        '
        'Label4
        '
        Me.Label4.AutoSize = true
        Me.Label4.Location = New System.Drawing.Point(113, 74)
        Me.Label4.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(236, 26)
        Me.Label4.TabIndex = 0
        Me.Label4.Text = "Tipo de Contribuyente: "
        '
        'Errp
        '
        Me.Errp.ContainerControl = Me
        '
        'frmCompanies
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(13!, 26!)
        Me.AutoSize = false
        Me.Controls.Add(Me.tabListDetail)
        Me.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.Name = "frmCompanies"
        Me.Size = New System.Drawing.Size(2546, 1464)
        Me.Controls.SetChildIndex(Me.tabListDetail, 0)
        Me.tabListDetail.ResumeLayout(false)
        Me.tabList.ResumeLayout(false)
        CType(Me.grdList,System.ComponentModel.ISupportInitialize).EndInit
        Me.tabDetail.ResumeLayout(false)
        Me.GroupBox1.ResumeLayout(false)
        Me.GroupBox1.PerformLayout
        Me.grbxContingencyConcept.ResumeLayout(false)
        Me.grbxContingencyConcept.PerformLayout
        Me.TabFECompany.ResumeLayout(false)
        Me.GroupBoxFECompany.ResumeLayout(false)
        Me.GroupBoxFECompany.PerformLayout
        CType(Me.Errp,System.ComponentModel.ISupportInitialize).EndInit
        Me.ResumeLayout(false)

End Sub

#End Region
        Private mintCompanyID As Integer
        Private mintRowCount As Integer
        Private mblnEdit As Boolean
        Private comThirdPartyID As Integer = 0

        Private stablishment As StablismentCommercial
        Private tributary_info As TributaryInfo
        Private camera_info As CameraInfo
        Private listTextBox As New List(Of TextBox)
        Private listComboBox As New List(Of ComboBox)
        Private validateControlsOBL As Boolean


#Region "Event Handling"

        Private Sub Companies_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

            gLoadComboBoxWithBasicTables("AccountingDocuments", Me.cboDocument)
            gLoadComboBoxWithBasicTables("Transactions", Me.cboTransaction)

            gTlbSaveToolBarState(Me.Name)

            Call ListGrilla()


            Dim ds As New DataSet()
            ds = gListBasicTable("TypeRef")
            ComboBoxReg.DataSource = ds.Tables(0)
            ComboBoxReg.DisplayMember = "Name"
            ComboBoxReg.ValueMember = "Id"


        End Sub
         Private Function gListBasicTable(ByVal strTableName As String) As DataSet
            Dim objBasicTables As New BasicTables.clsBasicTable
            Dim dsThirdParty As New DataSet

            objBasicTables.UdlFileName = gstrBackOfficeUDLName
            objBasicTables.TableName = strTableName
            objBasicTables.Name = ""

            dsThirdParty = objBasicTables.List
            Return dsThirdParty

            objBasicTables = Nothing
        End Function
        Private Sub tabList_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles tabList.Click
            Call ListGrilla()
        End Sub

        Private Sub tabListDetail_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles tabListDetail.Click
            Call ListGrilla()
        End Sub

        Private Sub grdList_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles grdList.Click
            mintCompanyID = CType(grdList.Item(grdList.CurrentCell.RowNumber, 0), Integer)

            Call EditItem()

            txtName.Enabled = False
            txtNit.Enabled = False
            cboDocument.Enabled = False
            cboTransaction.Enabled = False
            txtSuper.Enabled = False
            txtPlan.Enabled = False
            CheckBoxConsol.Enabled = False
        End Sub

        Private Sub tabDetail_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles tabDetail.Click
            mintCompanyID = CType(grdList.Item(grdList.CurrentCell.RowNumber, 0), Integer)
        End Sub

#End Region

#Region "Methods"
        '********************SAVE ITEM***************
        Function SaveItem()
            If tabListDetail.SelectedTab.Name.Equals("TabFECompany") Then
                saveFECompany()
            Else
                saveCompany()
            End If
        End Function

        Private Sub saveFECompany()
            If (validateItems()) Then
                Dim objCompanies As New CountableCompanies.clsCountableCompanies

                Try
                    objCompanies.UdlFileName = gstrBackOfficeUDLName
                    objCompanies.ID = mintCompanyID

                    With objCompanies

                        .Thirdpartyid = comThirdPartyID
                        .Taxpayertypr = ComboBoxTipCont.SelectedItem
                        .DocumentTypeid = ComboBoxDoc.SelectedValue
                        .IdentNumber = TextBoxIdent.Text
                        .NameCom = TextBoxComName.Text
                        .BusinessName = TextBoxSocR.Text
                        .Cityiatacode = stablishment.City1
                        .Address = stablishment.Address1
                        .RegFE = ComboBoxReg.Text

                        If String.IsNullOrEmpty(TextBoxPrefix.Text) Then
                            .VerificationDigit = -1
                        Else
                            .VerificationDigit = Integer.Parse(TextBoxPrefix.Text)
                        End If

                        If (.saveFE(gstrUsuario)) Then
                            updateRespObl(.UpdInsertFE)
                            MessageBox.Show("Información Almacenada Exitosamente.")
                        End If


                    End With
                Catch ex As Exception
                    MessageBox.Show(ex.Message, Me.Text)
                Finally
                    objCompanies = Nothing
                End Try
            Else
                Exit Sub
            End If
        End Sub



        Private Sub LoadDataConceptsContingency()
            Try

                Dim objAppParamByTAB As CountableCompanies.clsFE_ConceptContingency
                Dim concepts As DataSet

                objAppParamByTAB = New CountableCompanies.clsFE_ConceptContingency
                With objAppParamByTAB
                    .UdlFileName = gstrBackOfficeUDLName
                    concepts = .List()
                End With

                cboConceptContingency.DataSource = concepts.Tables()(0)
                cboConceptContingency.ValueMember = "ID"
                cboConceptContingency.DisplayMember = "ConceptContingency"

            Catch ex As Exception
                MessageBox.Show(ex.Message)
            End Try
        End Sub



        Private Sub updateRespObl(ByVal updInsertFE As Integer)
            stablishment.MstrUdlFileName1 = gstrBackOfficeUDLName
            tributary_info.MstrUdlFileName1 = gstrBackOfficeUDLName
            camera_info.MstrUdlFileName1 = gstrBackOfficeUDLName

            If (updInsertFE = 1) Then
                tributary_info.IsNew1 = "0"
                camera_info.IsNew1 = "0"
                stablishment.IsNew1 = "0"

            ElseIf (updInsertFE = 2) Then
                tributary_info.IsNew1 = "1"
                camera_info.IsNew1 = "1"
                stablishment.IsNew1 = "1"
            End If
            tributary_info.Save()
            camera_info.Save()
            stablishment.Save()
        End Sub

        Private Function validateItems() As Boolean
            Dim val As Boolean = True
            If Not valEmptyControls() Then
                val = False
            ElseIf Not validateDocumentNumber() Then
                val = False
            End If
            If Not validateControlsOBL Then
                MessageBox.Show("Los campos del formulario de obligaciones y responsabilidades debe ser diligenciado")
                val = False
            End If
            If val AndAlso ComboBoxDoc.SelectedValue = "4" Then
                TextBoxPrefix.Text = calculateVD(Trim(TextBoxIdent.Text))
            ElseIf (ComboBoxDoc.SelectedValue <> "4") Then
                TextBoxPrefix.Text = ""
            End If


            Return val
        End Function

        Private Function valEmptyControls() As Boolean
            Dim val As Boolean = True
            GetTypeControls(TabFECompany)
            For Each ctrl As TextBox In listTextBox
                If (ctrl.Text = String.Empty And Not ctrl.Name.Equals("TextBoxPrefix")) Then
                    Errp.SetError(ctrl, "Requerido")
                    val = False
                Else
                    Errp.SetError(ctrl, "")
                End If

            Next

            For Each ctrl As ComboBox In listComboBox
                If (ctrl.Text = String.Empty) Then
                    Errp.SetError(ctrl, "Requerido")
                    val = False
                Else
                    Errp.SetError(ctrl, "")
                End If

            Next
            Return val
        End Function

        Private Sub GetTypeControls(ocontrolR As System.Windows.Forms.Control)

            For Each c As Control In ocontrolR.Controls
                If TypeOf c Is System.Windows.Forms.TextBox Then
                    listTextBox.Add(c)
                Else
                    If c.Controls.Count > 0 Then
                        GetTypeControls(c)
                    End If
                End If
                If TypeOf c Is System.Windows.Forms.ComboBox Then
                    listComboBox.Add(c)
                Else
                    If c.Controls.Count > 0 Then
                        GetTypeControls(c)
                    End If
                End If
            Next
        End Sub

        Private Function saveCompany()




            If String.IsNullOrEmpty(txtName.Text) Then
                MsgBox("Falta ingresar Nombre de la Compañia")
                Exit Function
            End If
            If String.IsNullOrEmpty(txtNit.Text) Then
                MsgBox("Falta ingresar NIT de la Compañia")
                Exit Function
            End If

            Dim intConceptId As Integer

            If chkContingency.Checked Then
                intConceptId = Convert.ToInt32(cboConceptContingency.SelectedValue)
            End If

            If ExistCompany(Me.txtNit.Text) = False Or (ExistCompany(Me.txtNit.Text) = True And mblnEdit = True) Then
                Dim objCompanies As New CountableCompanies.clsCountableCompanies

                Try
                    objCompanies.UdlFileName = gstrBackOfficeUDLName
                    objCompanies.ID = mintCompanyID

                    With objCompanies

                        .Name = Me.txtName.Text
                        .NIT = String.Concat(Me.txtNit.Text, "-", Me.txtDV.Text)
                        .DocumentIDCancel = Me.cboDocument.SelectedValue
                        .TransactionIDNIIF = Me.cboTransaction.SelectedValue
                        .SuperIntendencia = Me.txtSuper.Text
                        .PlanCuentas = Me.txtPlan.Text
                        .MConsolidada = CheckBoxConsol.Checked
                        .MManejaEB = chkhandledEB.Checked
                        .MContingencia = chkContingency.Checked
                        .ConceptContingency = intConceptId
                        .Save(gstrUsuario)
                        MsgBox("Despues de guardar esta configuración, todos los usuarios de Finance deben salir y volver a ingresar para que sea confirmada")
                    End With

                    Call ListGrilla()

                    Call gTlbActivateNavigation()

                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

                    Call gTlbSaveToolBarState(Me.Name)

                    Me.tabDetail.Enabled = False
                    Me.tabListDetail.SelectedTab = Me.tabList
                Catch ex As Exception
                    MessageBox.Show(ex.Message, Me.Text)
                Finally
                    objCompanies = Nothing
                End Try
            Else
                MsgBox("Ya existe este Nit")
            End If

        End Function


        ''' <summary>
        ''' Valida si todas las sucursales tienen una resolución
        ''' </summary>
        ''' <returns>Validación correcta</returns>
        Private Function ValidateContingencyCompany() As Boolean
            Try

                Dim booValid As Boolean = True

                If chkContingency.Checked Then

                    Dim objAppParamByTAB As TravelAgencies.ResolutionBE

                    'Se obtienen todas las resoluciones vigentes que tiene la agencia
                    Dim resolutions As DataSet
                    objAppParamByTAB = New TravelAgencies.ResolutionBE
                    With objAppParamByTAB
                        .MstrUdlFileName1 = gstrBackOfficeUDLName
                        resolutions = .List()
                    End With

                    ''Se separan los datos en una lista para Facturación electrónica y otro para las de contingencia
                    Dim lstResContingencia = resolutions.Tables(0).AsEnumerable().Where(Function(f) f.Item("Tipo").Equals("Contingencia") And CDate(f.Item("FecVigenciaHasta")) >= DateTime.Now).ToList()
                    Dim lstResFactElectronica = resolutions.Tables(0).AsEnumerable().Where(Function(f) f.Item("Tipo").Equals("Factura Electrónica") And CDate(f.Item("FecVigenciaHasta")) >= DateTime.Now).ToList()

                    'Se valida que la cantidad de sucursales con Facturación electrónica sean las mismas que con contingencia
                    If Not (lstResContingencia.Count() = lstResFactElectronica.Count()) Then

                        'Se recorren todas las sucursales que tienen facturación electrónica
                        Dim strSucursalesPendientes As String = ""
                        For Each item As DataRow In lstResFactElectronica

                            'Si la sucursal no tiene resolución vigente para contingencia se añade para mostrarla al usuario
                            If Not (lstResContingencia.Where(Function(f) f.Item("Name").Equals(item("Name"))).Any()) Then
                                strSucursalesPendientes = strSucursalesPendientes & item("Name") & vbNewLine
                            End If

                        Next

                        MsgBox("No se ha encontrado resolución de contingencia para las siguientes sucursales: " & vbNewLine & strSucursalesPendientes)
                        booValid = False
                    End If

                End If
                Return booValid
            Catch ex As Exception
                Throw New Exception(ex.Message)
            End Try
        End Function




        '********************DELETE COMPANY*****************
        Function DeleteItem()
            Dim objCompanies As New CountableCompanies.clsCountableCompanies

            Try
                objCompanies.UdlFileName = gstrBackOfficeUDLName
                objCompanies.ID = mintCompanyID

                With objCompanies

                    .Delete(gstrUsuario)
                End With

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objCompanies = Nothing

                Me.txtName.Text = ""
                Me.txtNit.Text = ""

            End Try

            Call ListGrilla()
        End Function

        '********************LOAD ITEM***************
        Function EditItem()
            Dim objCompanies As New CountableCompanies.clsCountableCompanies

            mintCompanyID = CType(grdList.Item(grdList.CurrentCell.RowNumber, 0), Integer)

            Try
                objCompanies.UdlFileName = gstrBackOfficeUDLName
                objCompanies.ID = mintCompanyID

                With objCompanies
                    .Load()

                    Me.txtName.Text = .Name
                    Me.txtName.Enabled = True
                    If (.NIT.Contains("-")) Then
                        Me.txtNit.Text = .NIT.Split("-")(0)
                        Me.txtDV.Text = .NIT.Split("-")(1)
                    Else
                        Me.txtNit.Text = .NIT
                        Me.txtDV.Visible = False
                    End If
                    Me.txtNit.Enabled = True
                    Me.cboDocument.Enabled = True
                    Me.cboDocument.SelectedValue = .DocumentIDCancel
                    Me.cboTransaction.Enabled = True
                    Me.cboTransaction.SelectedValue = .TransactionIDNIIF
                    Me.txtSuper.Text = .SuperIntendencia
                    Me.txtPlan.Text = .PlanCuentas
                    Me.CheckBoxConsol.Checked = .MConsolidada
                    Me.chkhandledEB.Checked = .MManejaEB
                    If (.MManejaEB) Then
                        Me.chkhandledEB.Enabled = False
                    Else
                        Me.chkhandledEB.Enabled = True
                    End If

                    txtSuper.Enabled = True
                    txtPlan.Enabled = True
                    CheckBoxConsol.Enabled = True
                    chkContingency.Checked = .MContingencia
                    grbxContingencyConcept.Visible = .MContingencia
                End With


                If chkContingency.Checked Then

                    Dim objAppParamByTAB As CountableCompanies.clsFE_ConceptContingency
                    Dim concepts As DataSet
                    objAppParamByTAB = New CountableCompanies.clsFE_ConceptContingency
                    objAppParamByTAB.ID = mintCompanyID
                    With objAppParamByTAB
                        .UdlFileName = gstrBackOfficeUDLName
                        concepts = .ListContingencyCompany()
                    End With

                    If concepts.Tables.Count > 0 And concepts.Tables(0).Rows.Count() > 0 Then
                        cboConceptContingency.SelectedValue = concepts.Tables(0).Rows(0)("ConceptId")
                    End If

                End If

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objCompanies = Nothing
            End Try
        End Function

        '********************LIST***************
        Function ListGrilla(Optional ByVal strName As String = "", Optional ByVal strNit As String = "")
            Dim objCompanies As New CountableCompanies.clsCountableCompanies
            Dim dsCompanies As New DataSet

            Try
                objCompanies.UdlFileName = gstrBackOfficeUDLName
                objCompanies.TravelAgencyID = gintTravelAgencyID
                objCompanies.Name = strName
                objCompanies.NIT = strNit

                dsCompanies = objCompanies.List

                mintRowCount = dsCompanies.Tables(0).Rows.Count - 1

                Me.grdList.DataSource = dsCompanies.Tables(0)
                Me.grdList.TableStyles(0).MappingName = dsCompanies.Tables(0).TableName
                Me.grdList.TableStyles(0).GridColumnStyles(0).MappingName = "ID"
                Me.grdList.TableStyles(0).GridColumnStyles(1).MappingName = "Name"
                Me.grdList.TableStyles(0).GridColumnStyles(2).MappingName = "Nit"
                Me.grdList.TableStyles(0).GridColumnStyles(3).MappingName = "DocumentIDcancel"
                Me.grdList.TableStyles(0).GridColumnStyles(4).MappingName = "TransactionIDNIIF"
                Me.grdList.TableStyles(0).GridColumnStyles(5).MappingName = "SuperIntendencia"
                Me.grdList.TableStyles(0).GridColumnStyles(6).MappingName = "PlanCuentas"

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objCompanies = Nothing
            End Try
        End Function

        Private Sub NewItem()
            Me.tabListDetail.SelectedTab = Me.tabDetail
            Me.tabDetail.Enabled = True

            mintCompanyID = 0

            Me.txtName.Text = ""
            Me.txtNit.Text = ""

            Me.txtName.Enabled = True
            Me.txtNit.Enabled = True
            Me.cboDocument.Enabled = True
            Me.cboTransaction.Enabled = True
            txtSuper.Enabled = True
            txtPlan.Enabled = True
            CheckBoxConsol.Enabled = True

            Call gTlbDeActivateNavigation()

            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)

            Call gTlbSaveToolBarState(Me.Name)
        End Sub

        Private Sub Search()

        End Sub

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                    Call gFirstitem(Me.grdList)
                    Call EditItem()
                Case 1 'Anterior
                    Call gPrevItem(Me.grdList)
                    Call EditItem()
                Case 2 'Siguiente
                    Call gNextItem(Me.grdList, mintRowCount)
                    Call EditItem()
                Case 3 'Ultimo
                    Call gLastItem(Me.grdList, mintRowCount)
                    Call EditItem()
                Case 4 ' Buscar
                    Call Search()
                Case 5 'Nuevo
                    mblnEdit = False

                    Call NewItem()
                Case 6 'Editar
                    mblnEdit = True

                    Call EditItem()

                    Call gTlbDeActivateNavigation()

                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)

                    Call gTlbSaveToolBarState(Me.Name)

                    Me.tabDetail.Enabled = True
                    Me.tabListDetail.SelectedTab = Me.tabDetail
                Case 7 'Grabar
                    Call SaveItem()
                Case 8 'Deshacer
                    Call gTlbActivateNavigation()

                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

                    Call gTlbSaveToolBarState(Me.Name)

                    Me.tabDetail.Enabled = False
                    Me.tabListDetail.SelectedTab = Me.tabList
                Case 9 'Borrar
                    Call DeleteItem()


                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub

#End Region

        Private Sub frmCompanies_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Leave
            gTlbSaveToolBarState(Me.Name)
        End Sub
        Private Function ExistCompany(ByVal strNit As String) As Boolean
            Dim objCompany As New CountableCompanies.clsCountableCompanies

            Try
                objCompany.UdlFileName = gstrBackOfficeUDLName

                objCompany.TravelAgencyID = gintTravelAgencyID
                objCompany.NIT = strNit
                ExistCompany = objCompany.ExistCompany
            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objCompany = Nothing
            End Try
        End Function

        Private Sub txtNit_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtNit.KeyPress
            Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
            KeyAscii = CShort(gSingleNumbers(KeyAscii))
            If KeyAscii = 0 Then
                e.Handled = True
            End If
        End Sub

        Private Sub txtNit_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtNit.LostFocus
            txtNit.Text = Format(Val(txtNit.Text), "############")
        End Sub

        Private Sub TabFECompany_Click(sender As Object, e As EventArgs) Handles TabFECompany.Click



        End Sub

        Private Sub loadInfoFECompany()

            Dim objCompaniesFE As New CountableCompanies.clsCountableCompanies
            stablishment = New StablismentCommercial()
            camera_info = New CameraInfo()
            tributary_info = New TributaryInfo()
            stablishment.MstrUdlFileName1 = gstrBackOfficeUDLName
            camera_info.MstrUdlFileName1 = gstrBackOfficeUDLName
            tributary_info.MstrUdlFileName1 = gstrBackOfficeUDLName
            objCompaniesFE.UdlFileName = gstrBackOfficeUDLName
            objCompaniesFE.ID = CType(grdList.Item(grdList.CurrentCell.RowNumber, 0), Integer)
            With objCompaniesFE
                .LoadInfoFE()
                TextBoxIdent.Text = IIf(IsNothing(.IdentNumber), "", .IdentNumber.ToString)
                TextBoxPrefix.Text = IIf(.VerificationDigit = -1, "", .VerificationDigit.ToString)
                TextBoxComName.Text = IIf(IsNothing(.NameCom), "", .NameCom)
                TextBoxSocR.Text = IIf(IsNothing(.BusinessName), "", .BusinessName)

                comThirdPartyID = IIf(IsNothing(.Thirdpartyid), "", .Thirdpartyid)
                ComboBoxTipCont.SelectedItem = .Taxpayertypr
                ComboBoxReg.SelectedItem = .RegFE
                ComboBoxDoc.SelectedValue = .DocumentTypeid

                stablishment.LoadByDocumentNumber(.Stablishmentid)
                camera_info.LoadByDocumentNumber(.Cameraid)
                tributary_info.LoadByDocumentNumber(.Tributaryid)
            End With
            validateLoadOBl()


        End Sub

        Private Sub validateLoadOBl()

            If (stablishment.validateAttributes() And camera_info.validateAttributes() And tributary_info.validateAttributes()) Then
                validateControlsOBL = True
            Else
                validateControlsOBL = False
            End If

        End Sub



        Private Sub ButtonOblFE_Click(sender As Object, e As EventArgs) Handles ButtonOblFE.Click
            Dim frminfolegal As PersonLegalInfo
            frminfolegal = New PersonLegalInfo(comThirdPartyID)


            frminfolegal.ValidaControles = True
            frminfolegal.Stb1 = stablishment
            frminfolegal.Trb1 = tributary_info
            frminfolegal.Cam1 = camera_info
            frminfolegal.ShowDialog()
            validateControlsOBL = frminfolegal.EmptyControls
            stablishment = frminfolegal.Stb1
            tributary_info = frminfolegal.Trb1
            camera_info = frminfolegal.Cam1


            'End If






        End Sub

        Private Sub tabListDetail_SelectedIndexChanged(sender As Object, e As EventArgs) Handles tabListDetail.SelectedIndexChanged
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            If tabListDetail.SelectedTab.Name.Equals("TabFECompany") Then

                gLoadComboBoxWithBasicTables("IdentificationDocuments", ComboBoxDoc)

                loadInfoFECompany()
                TextBoxPrefix.ReadOnly = True

            End If
        End Sub

        Private Sub ComboBoxDoc_SelectedValueChanged(sender As Object, e As EventArgs) Handles ComboBoxDoc.SelectedValueChanged
            If (Not IsNothing(ComboBoxDoc.SelectedValue) AndAlso ComboBoxDoc.SelectedValue.ToString = "4") Then
                TextBoxIdent.MaxLength = 9
                If (Not String.IsNullOrEmpty(TextBoxIdent.Text)) Then
                    If (TextBoxIdent.Text.Length >= 9) Then
                        TextBoxIdent.Text = TextBoxIdent.Text.Substring(0, 9)
                        TextBoxPrefix.Text = calculateVD(TextBoxIdent.Text.Substring(0, 9))
                    End If
                End If

            ElseIf (Not IsNothing(ComboBoxDoc.SelectedValue) AndAlso ComboBoxDoc.SelectedValue.ToString = "1") Then
                TextBoxPrefix.Text = ""
                TextBoxIdent.MaxLength = 10
                If (TextBoxIdent.Text.Length > 10) Then
                    TextBoxIdent.Text = TextBoxIdent.Text.Substring(0, 10)
                End If
            ElseIf (Not IsNothing(ComboBoxDoc.SelectedValue) AndAlso ComboBoxDoc.SelectedValue.ToString <> "4" AndAlso ComboBoxDoc.SelectedValue.ToString <> "1") Then
                TextBoxIdent.MaxLength = 20
                TextBoxPrefix.Text = ""
            End If



        End Sub
        Public Function validateDocumentNumber() As Boolean
            Dim res As Boolean = True
            If (ComboBoxDoc.SelectedValue.ToString = "4" AndAlso TextBoxIdent.Text.Length < 9) Then
                MessageBox.Show("El número de identificacion debe ser de nueve (9) digitos.", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                res = False
            End If
            If (ComboBoxDoc.SelectedValue.ToString = "1" AndAlso TextBoxIdent.Text.Length < 6) Then
                MessageBox.Show("El número de identificacion debe ser mayor o igual a seis (6)", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                res = False
            End If
            Return res
        End Function
        Public Function calculateVD(ByVal Nit As String) As String
            Dim Temp As String
            Dim Contador As Integer
            Dim Residuo As Integer
            Dim Acumulador As Integer
            Dim Vector As Integer() = New Integer(14) {}
            Vector(0) = 3
            Vector(1) = 7
            Vector(2) = 13
            Vector(3) = 17
            Vector(4) = 19
            Vector(5) = 23
            Vector(6) = 29
            Vector(7) = 37
            Vector(8) = 41
            Vector(9) = 43
            Vector(10) = 47
            Vector(11) = 53
            Vector(12) = 59
            Vector(13) = 67
            Vector(14) = 71
            Acumulador = 0
            Residuo = 0
            For Contador = 0 To Nit.Length - 1
                Temp = Nit((Nit.Length - 1) - Contador).ToString()
                Acumulador = Acumulador + (Convert.ToInt32(Temp) * Vector(Contador))
            Next

            Residuo = Acumulador Mod 11
            If Residuo > 1 Then Return Convert.ToString(11 - Residuo)
            Return Residuo.ToString()
        End Function

        Private Sub TextBoxIdent_Leave(sender As Object, e As EventArgs) Handles TextBoxIdent.Leave
            If (Not String.IsNullOrEmpty(Trim(TextBoxIdent.Text)) AndAlso ComboBoxDoc.SelectedValue = "4") Then
                TextBoxPrefix.Text = calculateVD(Trim(TextBoxIdent.Text))
            ElseIf (Not ComboBoxDoc.SelectedValue = "4") Then
                TextBoxPrefix.Text = ""
            End If

        End Sub

        Private Sub TextBoxIdent_TextChanged(sender As Object, e As EventArgs) Handles TextBoxIdent.TextChanged
            onlyNumbers(TextBoxIdent)
        End Sub
        Private Sub onlyNumbers(textComponent As TextBox)
            If (System.Text.RegularExpressions.Regex.IsMatch(textComponent.Text, "[^0-9]")) Then
                MessageBox.Show("Por favor ingrese solo numeros.")
                textComponent.Text = textComponent.Text.Remove(textComponent.Text.Length - 1)
                textComponent.SelectionStart = textComponent.Text.Length
            End If
        End Sub

        Private Sub chkhandledEB_CheckedChanged(sender As Object, e As EventArgs) Handles chkhandledEB.CheckedChanged

        End Sub

        Private Sub txtNit_Leave(sender As Object, e As EventArgs) Handles txtNit.Leave
            If String.IsNullOrEmpty(calculateVD(txtNit.Text)) Then
                txtDV.Visible = False
                LabelDV.Visible = False
            Else
                txtDV.Visible = True
                LabelDV.Visible = True
                Me.txtDV.Text = calculateVD(txtNit.Text)
            End If
        End Sub

        Private Sub txtNit_TextChanged(sender As Object, e As EventArgs) Handles txtNit.TextChanged

        End Sub

        Private Sub chkContingency_CheckedChanged(sender As Object, e As EventArgs) Handles chkContingency.CheckedChanged
            Try

                If chkContingency.Checked And Not chkhandledEB.Checked Then
                    MessageBox.Show("Para activar la contingencia debe de estar activa la facturación electrónica")
                    chkContingency.Checked = False
                End If

                If Not ValidateContingencyCompany() Then
                    chkContingency.Checked = False
                End If

                grbxContingencyConcept.Visible = chkContingency.Checked

            Catch ex As Exception

            End Try
        End Sub


    End Class


End Namespace
