Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Administration
    Public Class frmTaxes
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
        Friend WithEvents txtName As System.Windows.Forms.TextBox
        Friend WithEvents lblDescription As IntegraMenuUserC.uscLabel
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents lblPercentage As IntegraMenuUserC.uscLabel
        Friend WithEvents lblTaxesType As IntegraMenuUserC.uscLabel
        Friend WithEvents cboListTaxesType As System.Windows.Forms.ComboBox
        Friend WithEvents txtBase As System.Windows.Forms.TextBox
        Friend WithEvents lblBase As IntegraMenuUserC.uscLabel
        Friend WithEvents txtNet As System.Windows.Forms.TextBox
        Friend WithEvents lblNet As IntegraMenuUserC.uscLabel
        Friend WithEvents lblAmadeusCode As IntegraMenuUserC.uscLabel
        Friend WithEvents grdListTaxes As System.Windows.Forms.DataGrid
        Friend WithEvents DataGridTextBoxColumn4 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents tabTaxes As System.Windows.Forms.TabControl
        Friend WithEvents txtAmadeusCode As System.Windows.Forms.TextBox
        Friend WithEvents tabList As System.Windows.Forms.TabPage
        Friend WithEvents tabDetail As System.Windows.Forms.TabPage
        Friend WithEvents Label1 As IntegraMenuUserC.uscLabel
        Friend WithEvents cboListConcepts As System.Windows.Forms.ComboBox
        Friend WithEvents LblTypeVizualitation As IntegraMenuUserC.uscLabel
        Friend WithEvents txtPorcentage As TextBox
        Friend WithEvents CmbVisualizationType As System.Windows.Forms.ComboBox
        Friend WithEvents percentageCombo As ComboBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmTaxes))
        Me.tabTaxes = New System.Windows.Forms.TabControl()
        Me.tabList = New System.Windows.Forms.TabPage()
        Me.grdListTaxes = New System.Windows.Forms.DataGrid()
        Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
        Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.tabDetail = New System.Windows.Forms.TabPage()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.CmbVisualizationType = New System.Windows.Forms.ComboBox()
        Me.LblTypeVizualitation = New IntegraMenuUserC.uscLabel()
        Me.cboListConcepts = New System.Windows.Forms.ComboBox()
        Me.Label1 = New IntegraMenuUserC.uscLabel()
        Me.txtAmadeusCode = New System.Windows.Forms.TextBox()
        Me.lblAmadeusCode = New IntegraMenuUserC.uscLabel()
        Me.txtNet = New System.Windows.Forms.TextBox()
        Me.lblNet = New IntegraMenuUserC.uscLabel()
        Me.txtBase = New System.Windows.Forms.TextBox()
        Me.lblBase = New IntegraMenuUserC.uscLabel()
        Me.cboListTaxesType = New System.Windows.Forms.ComboBox()
        Me.lblTaxesType = New IntegraMenuUserC.uscLabel()
        Me.txtPorcentage = New System.Windows.Forms.TextBox()
        Me.percentageCombo = New System.Windows.Forms.ComboBox()
        Me.lblPercentage = New IntegraMenuUserC.uscLabel()
        Me.txtName = New System.Windows.Forms.TextBox()
        Me.lblDescription = New IntegraMenuUserC.uscLabel()
        Me.tabTaxes.SuspendLayout
        Me.tabList.SuspendLayout
        CType(Me.grdListTaxes,System.ComponentModel.ISupportInitialize).BeginInit
        Me.tabDetail.SuspendLayout
        Me.GroupBox1.SuspendLayout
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
        'tabTaxes
        '
        Me.tabTaxes.Controls.Add(Me.tabList)
        Me.tabTaxes.Controls.Add(Me.tabDetail)
        Me.tabTaxes.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tabTaxes.Location = New System.Drawing.Point(0, 59)
            Me.tabTaxes.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.tabTaxes.Multiline = True
            Me.tabTaxes.Name = "tabTaxes"
            Me.tabTaxes.SelectedIndex = 0
            Me.tabTaxes.Size = New System.Drawing.Size(1176, 775)
            Me.tabTaxes.TabIndex = 0
            '
            'tabList
            '
            Me.tabList.Controls.Add(Me.grdListTaxes)
            Me.tabList.Location = New System.Drawing.Point(4, 26)
            Me.tabList.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.tabList.Name = "tabList"
            Me.tabList.Size = New System.Drawing.Size(1168, 745)
            Me.tabList.TabIndex = 0
            Me.tabList.Text = "Lista"
            '
            'grdListTaxes
            '
            Me.grdListTaxes.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.grdListTaxes.DataMember = ""
            Me.grdListTaxes.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdListTaxes.Location = New System.Drawing.Point(4, 4)
            Me.grdListTaxes.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.grdListTaxes.Name = "grdListTaxes"
            Me.grdListTaxes.ReadOnly = True
            Me.grdListTaxes.Size = New System.Drawing.Size(1157, 735)
            Me.grdListTaxes.TabIndex = 0
            Me.grdListTaxes.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
            '
            'DataGridTableStyle1
            '
            Me.DataGridTableStyle1.DataGrid = Me.grdListTaxes
            Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3, Me.DataGridTextBoxColumn4})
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
            Me.DataGridTextBoxColumn2.HeaderText = "Nombre"
            Me.DataGridTextBoxColumn2.Width = 150
            '
            'DataGridTextBoxColumn3
            '
            Me.DataGridTextBoxColumn3.Format = ""
            Me.DataGridTextBoxColumn3.FormatInfo = Nothing
            Me.DataGridTextBoxColumn3.HeaderText = "Tipo de Impuesto"
            Me.DataGridTextBoxColumn3.Width = 150
            '
            'DataGridTextBoxColumn4
            '
            Me.DataGridTextBoxColumn4.Format = ""
            Me.DataGridTextBoxColumn4.FormatInfo = Nothing
            Me.DataGridTextBoxColumn4.HeaderText = "Código Iata"
            Me.DataGridTextBoxColumn4.Width = 200
            '
            'tabDetail
            '
            Me.tabDetail.Controls.Add(Me.GroupBox1)
            Me.tabDetail.Location = New System.Drawing.Point(4, 26)
            Me.tabDetail.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.tabDetail.Name = "tabDetail"
            Me.tabDetail.Size = New System.Drawing.Size(1168, 745)
            Me.tabDetail.TabIndex = 1
            Me.tabDetail.Text = "Detalle"
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.CmbVisualizationType)
            Me.GroupBox1.Controls.Add(Me.LblTypeVizualitation)
            Me.GroupBox1.Controls.Add(Me.cboListConcepts)
            Me.GroupBox1.Controls.Add(Me.Label1)
            Me.GroupBox1.Controls.Add(Me.txtAmadeusCode)
            Me.GroupBox1.Controls.Add(Me.lblAmadeusCode)
            Me.GroupBox1.Controls.Add(Me.txtNet)
            Me.GroupBox1.Controls.Add(Me.lblNet)
            Me.GroupBox1.Controls.Add(Me.txtBase)
            Me.GroupBox1.Controls.Add(Me.lblBase)
            Me.GroupBox1.Controls.Add(Me.cboListTaxesType)
            Me.GroupBox1.Controls.Add(Me.lblTaxesType)
            Me.GroupBox1.Controls.Add(Me.txtPorcentage)
            Me.GroupBox1.Controls.Add(Me.percentageCombo)
            Me.GroupBox1.Controls.Add(Me.lblPercentage)
            Me.GroupBox1.Controls.Add(Me.txtName)
            Me.GroupBox1.Controls.Add(Me.lblDescription)
            Me.GroupBox1.Location = New System.Drawing.Point(25, 26)
            Me.GroupBox1.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Padding = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.GroupBox1.Size = New System.Drawing.Size(468, 325)
            Me.GroupBox1.TabIndex = 0
            Me.GroupBox1.TabStop = False
            '
            'CmbVisualizationType
            '
            Me.CmbVisualizationType.Location = New System.Drawing.Point(180, 97)
            Me.CmbVisualizationType.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.CmbVisualizationType.Name = "CmbVisualizationType"
            Me.CmbVisualizationType.Size = New System.Drawing.Size(255, 25)
            Me.CmbVisualizationType.TabIndex = 2
            '
            'LblTypeVizualitation
            '
            Me.LblTypeVizualitation.AutoSize = True
            Me.LblTypeVizualitation.Location = New System.Drawing.Point(25, 101)
            Me.LblTypeVizualitation.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.LblTypeVizualitation.Name = "LblTypeVizualitation"
            Me.LblTypeVizualitation.Size = New System.Drawing.Size(146, 17)
            Me.LblTypeVizualitation.TabIndex = 18
            Me.LblTypeVizualitation.Text = "Tipo de Visualización "
            '
            'cboListConcepts
            '
            Me.cboListConcepts.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboListConcepts.Location = New System.Drawing.Point(180, 266)
            Me.cboListConcepts.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.cboListConcepts.Name = "cboListConcepts"
            Me.cboListConcepts.Size = New System.Drawing.Size(255, 25)
            Me.cboListConcepts.TabIndex = 8
            '
            'Label1
            '
            Me.Label1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.Label1.AutoSize = True
            Me.Label1.Location = New System.Drawing.Point(25, 270)
            Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(68, 17)
            Me.Label1.TabIndex = 17
            Me.Label1.Text = "Concepto"
            '
            'txtAmadeusCode
            '
            Me.txtAmadeusCode.Location = New System.Drawing.Point(180, 232)
            Me.txtAmadeusCode.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtAmadeusCode.MaxLength = 4
            Me.txtAmadeusCode.Name = "txtAmadeusCode"
            Me.txtAmadeusCode.Size = New System.Drawing.Size(95, 23)
            Me.txtAmadeusCode.TabIndex = 7
            '
            'lblAmadeusCode
            '
            Me.lblAmadeusCode.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.lblAmadeusCode.AutoSize = True
            Me.lblAmadeusCode.Location = New System.Drawing.Point(25, 236)
            Me.lblAmadeusCode.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblAmadeusCode.Name = "lblAmadeusCode"
            Me.lblAmadeusCode.Size = New System.Drawing.Size(79, 17)
            Me.lblAmadeusCode.TabIndex = 15
            Me.lblAmadeusCode.Text = "Código Iata"
            '
            'txtNet
            '
            Me.txtNet.Location = New System.Drawing.Point(180, 198)
            Me.txtNet.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtNet.MaxLength = 18
            Me.txtNet.Name = "txtNet"
            Me.txtNet.Size = New System.Drawing.Size(159, 23)
            Me.txtNet.TabIndex = 6
            '
            'lblNet
            '
            Me.lblNet.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.lblNet.AutoSize = True
            Me.lblNet.Location = New System.Drawing.Point(25, 202)
            Me.lblNet.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblNet.Name = "lblNet"
            Me.lblNet.Size = New System.Drawing.Size(38, 17)
            Me.lblNet.TabIndex = 13
            Me.lblNet.Text = "Neto"
            '
            'txtBase
            '
            Me.txtBase.Location = New System.Drawing.Point(180, 164)
            Me.txtBase.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtBase.MaxLength = 3
            Me.txtBase.Name = "txtBase"
            Me.txtBase.Size = New System.Drawing.Size(52, 23)
            Me.txtBase.TabIndex = 5
            '
            'lblBase
            '
            Me.lblBase.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.lblBase.AutoSize = True
            Me.lblBase.Location = New System.Drawing.Point(25, 168)
            Me.lblBase.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblBase.Name = "lblBase"
            Me.lblBase.Size = New System.Drawing.Size(40, 17)
            Me.lblBase.TabIndex = 11
            Me.lblBase.Text = "Base"
            '
            'cboListTaxesType
            '
            Me.cboListTaxesType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboListTaxesType.Location = New System.Drawing.Point(180, 58)
            Me.cboListTaxesType.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.cboListTaxesType.Name = "cboListTaxesType"
            Me.cboListTaxesType.Size = New System.Drawing.Size(255, 25)
            Me.cboListTaxesType.TabIndex = 1
            '
            'lblTaxesType
            '
            Me.lblTaxesType.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.lblTaxesType.AutoSize = True
            Me.lblTaxesType.Location = New System.Drawing.Point(25, 61)
            Me.lblTaxesType.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblTaxesType.Name = "lblTaxesType"
            Me.lblTaxesType.Size = New System.Drawing.Size(117, 17)
            Me.lblTaxesType.TabIndex = 8
            Me.lblTaxesType.Text = "Tipo de Impuesto"
            '
            'txtPorcentage
            '
            Me.txtPorcentage.Location = New System.Drawing.Point(180, 131)
            Me.txtPorcentage.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtPorcentage.MaxLength = 50
            Me.txtPorcentage.Name = "txtPorcentage"
            Me.txtPorcentage.Size = New System.Drawing.Size(159, 23)
            Me.txtPorcentage.TabIndex = 3
            '
            'percentageCombo
            '
            Me.percentageCombo.Location = New System.Drawing.Point(180, 130)
            Me.percentageCombo.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.percentageCombo.Name = "percentageCombo"
            Me.percentageCombo.Size = New System.Drawing.Size(159, 25)
            Me.percentageCombo.TabIndex = 4
            Me.percentageCombo.Visible = False
            '
            'lblPercentage
            '
            Me.lblPercentage.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.lblPercentage.AutoSize = True
            Me.lblPercentage.Location = New System.Drawing.Point(25, 134)
            Me.lblPercentage.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblPercentage.Name = "lblPercentage"
            Me.lblPercentage.Size = New System.Drawing.Size(76, 17)
            Me.lblPercentage.TabIndex = 7
            Me.lblPercentage.Text = "Porcentaje"
            '
            'txtName
            '
            Me.txtName.Location = New System.Drawing.Point(180, 24)
            Me.txtName.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtName.MaxLength = 50
            Me.txtName.Name = "txtName"
            Me.txtName.Size = New System.Drawing.Size(255, 23)
            Me.txtName.TabIndex = 0
            '
            'lblDescription
            '
            Me.lblDescription.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.lblDescription.AutoSize = True
            Me.lblDescription.Location = New System.Drawing.Point(25, 27)
            Me.lblDescription.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblDescription.Name = "lblDescription"
            Me.lblDescription.Size = New System.Drawing.Size(58, 17)
            Me.lblDescription.TabIndex = 5
            Me.lblDescription.Text = "Nombre"
            '
            'frmTaxes
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 17.0!)
            Me.Controls.Add(Me.tabTaxes)
            Me.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.Name = "frmTaxes"
            Me.Size = New System.Drawing.Size(1176, 834)
            Me.Controls.SetChildIndex(Me.tabTaxes, 0)
        Me.tabTaxes.ResumeLayout(false)
        Me.tabList.ResumeLayout(false)
        CType(Me.grdListTaxes,System.ComponentModel.ISupportInitialize).EndInit
        Me.tabDetail.ResumeLayout(false)
        Me.GroupBox1.ResumeLayout(false)
        Me.GroupBox1.PerformLayout
        Me.ResumeLayout(false)

End Sub

#End Region
        Private mintRowCount As Integer
        Private mintTaxesID As Integer
        Private mintLogTransaction As Integer

        Private Sub frmTaxes_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)

            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)


            Call gTlbSaveToolBarState(Me.Name)

            Me.tabDetail.Enabled = False

            Call ListGrilla()
        End Sub

        Private Sub ListGrilla()
            Dim objTaxes As New Taxes.clsTaxes
            Dim dsTaxes As DataSet

            Try
                objTaxes.UdlFileName = gstrBackOfficeUDLName
                objTaxes.Name = ""
                objTaxes.TypeID = 0
                dsTaxes = objTaxes.List

                mintRowCount = dsTaxes.Tables(0).Rows.Count - 1

                Me.grdListTaxes.DataSource = dsTaxes.Tables(0)
                Me.grdListTaxes.TableStyles(0).MappingName = dsTaxes.Tables(0).TableName
                Me.grdListTaxes.TableStyles(0).GridColumnStyles(0).MappingName = "ID"
                Me.grdListTaxes.TableStyles(0).GridColumnStyles(1).MappingName = "Name"
                Me.grdListTaxes.TableStyles(0).GridColumnStyles(2).MappingName = "TypeName"
                Me.grdListTaxes.TableStyles(0).GridColumnStyles(3).MappingName = "AmadeusCode"

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                dsTaxes = Nothing
            End Try
        End Sub

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                    Call gFirstitem(Me.grdListTaxes)
                    Call EditItem()
                Case 1 'Anterior
                    Call gPrevItem(Me.grdListTaxes)
                    Call EditItem()
                Case 2 'Siguiente
                    Call gNextItem(Me.grdListTaxes, mintRowCount)
                    Call EditItem()
                Case 3 'Ultimo
                    Call gLastItem(Me.grdListTaxes, mintRowCount)
                    Call EditItem()
                Case 4 ' Buscar
                    'Call Search()
                Case 5 'Nuevo
                    Call NewItem()
                Case 6 'Editar
                    Call EditItem()

                    Call gTlbDeActivateNavigation()

                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)

                    Call gTlbSaveToolBarState(Me.Name)

                    Me.tabDetail.Enabled = True
                    Me.tabTaxes.SelectedTab = Me.tabDetail
                Case 7 'Grabar
                    Call SaveItem()
                Case 8 'Deshacer
                    Call gTlbActivateNavigation()

                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

                    Call gTlbSaveToolBarState(Me.Name)

                    Me.tabDetail.Enabled = False
                    Me.tabTaxes.SelectedTab = Me.tabList
                Case 9 'Borrar
                    Call Delete()
                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub

        Private Sub NewItem()
            Me.tabTaxes.SelectedTab = Me.tabDetail
            Me.tabDetail.Enabled = True
            Me.mintLogTransaction = 100

            Call gLoadComboBoxWithBasicTables("TaxTypes", Me.cboListTaxesType)
            Call gLoadComboBoxWithBasicTables("VIEW_VisualizationType", Me.CmbVisualizationType)
            Call mLoadConcepts()
            Call LoadPercentageDian()

            mintTaxesID = 0
            Me.txtBase.Text = 0
            Me.txtName.Text = ""
            Me.txtNet.Text = 0
            Me.txtPorcentage.Text = 0
            Me.txtAmadeusCode.Text = ""
            Me.cboListTaxesType.SelectedIndex = 0
            Me.cboListConcepts.SelectedIndex = 0
            Me.CmbVisualizationType.SelectedIndex = 0

            Call gTlbDeActivateNavigation()

            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)

            Call gTlbSaveToolBarState(Me.Name)
        End Sub

        Private Sub LoadPercentageDian()
            Dim ds As New DataSet()
            Dim objTaxes As New Taxes.clsTaxes With {
                .UdlFileName = gstrBackOfficeUDLName
            }
            ds = objTaxes.LoadPercentageDian()
            percentageCombo.DataSource = ds.Tables(0)
            percentageCombo.ValueMember = "id"
            percentageCombo.DisplayMember = "value"
        End Sub

        Private Sub EditItem()
            Dim objTaxes As New Taxes.clsTaxes
            Me.mintLogTransaction = 101

            Call gLoadComboBoxWithBasicTables("TaxTypes", Me.cboListTaxesType)
            Call gLoadComboBoxWithBasicTables("VIEW_VisualizationType", Me.CmbVisualizationType)
            Call mLoadConcepts()
            Call LoadPercentageDian()

            mintTaxesID = grdListTaxes.Item(grdListTaxes.CurrentCell.RowNumber, 0)

            Try
                With objTaxes
                    .UdlFileName = gstrBackOfficeUDLName
                    .ID = mintTaxesID
                    .Load()

                    Me.txtAmadeusCode.Text = .AmadeusCode
                    Me.txtBase.Text = .Base
                    Me.txtName.Text = .Name
                    Me.txtNet.Text = .Net
                    Me.txtPorcentage.Text = .Percentage
                    If (.PercentageDianId > 0) Then
                        percentageCombo.SelectedValue = .PercentageDianId
                        Me.txtPorcentage.Text = Format(CDec(txtPorcentage.Text), "###,###.0000")
                    Else
                        Me.txtPorcentage.Text = .Percentage
                        Me.txtPorcentage.Text = Format(CDec(txtPorcentage.Text), "###,###.0000")
                    End If

                    Me.cboListTaxesType.SelectedValue = .TypeID
                    Me.cboListConcepts.SelectedValue = .ConceptID
                    Me.CmbVisualizationType.SelectedValue = .VisualizationTypeID
                End With

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objTaxes = Nothing
            End Try
        End Sub

        Private Sub SaveItem()
            Dim objTaxes As New Taxes.clsTaxes
            Try
                If mValidate() = True Then
                    With objTaxes
                        .UdlFileName = gstrBackOfficeUDLName
                        .ID = mintTaxesID
                        .AmadeusCode = Me.txtAmadeusCode.Text
                        .Base = CType(Me.txtBase.Text, Decimal)
                        .Name = Me.txtName.Text
                        If (txtNet.Enabled) Then
                            .Net = CType(Me.txtNet.Text, Decimal)
                            .Percentage = CType(Me.txtPorcentage.Text, Decimal)
                        Else
                            .Net = 0
                            .Percentage = Decimal.Parse(percentageCombo.Text)
                        End If
                        .percentageDianId = percentageCombo.SelectedValue
                        .TypeID = Me.cboListTaxesType.SelectedValue
                        .ConceptID = Me.cboListConcepts.SelectedValue
                        .VisualizationTypeID = Me.CmbVisualizationType.SelectedValue
                        .Logauditoria = Me.mintLogTransaction
                        .Save(gstrUsuario)
                    End With

                    Call gTlbActivateNavigation()

                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

                    Call gTlbSaveToolBarState(Me.Name)

                    Call ListGrilla()

                    Me.tabDetail.Enabled = False
                    Me.tabTaxes.SelectedTab = Me.tabList
                End If
            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objTaxes = Nothing
            End Try
        End Sub

        Private Sub Delete()
            If grdListTaxes.DataSource.Rows.Count > 0 Then
                If MessageBox.Show("Se dispone a borrar un impuesto, esta seguro", "Información", MessageBoxButtons.YesNo, MessageBoxIcon.Information) = DialogResult.Yes Then
                    Dim objTax As New Taxes.clsTaxes

                    Try
                        With objTax
                            .UdlFileName = gstrBackOfficeUDLName
                            .ID = grdListTaxes.Item(grdListTaxes.CurrentCell.RowNumber, 0)
                            .Name = grdListTaxes.Item(grdListTaxes.CurrentCell.RowNumber, 1)
                            .Delete(gstrUsuario)
                        End With

                        objTax = Nothing

                        Call ListGrilla()
                    Catch ex As Exception
                        MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End Try
                End If
            Else
                MessageBox.Show("No hay ningun impuesto para eliminar", "Información!!", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        End Sub

        Private Sub mLoadConcepts()
            Dim objConcepts As New Concepts.clsConcepts
            Dim dsConcepts As DataSet

            Try
                With objConcepts
                    .UdlFileName = gstrBackOfficeUDLName
                    .AccountDocumentID = 0
                    .Description = ""

                    dsConcepts = .List
                End With

                Me.cboListConcepts.DataSource = Nothing
                Me.cboListConcepts.Items.Clear()

                Me.cboListConcepts.DataSource = dsConcepts.Tables(0)
                Me.cboListConcepts.DisplayMember = "Description"
                Me.cboListConcepts.ValueMember = "ID"

            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

            Finally
                objConcepts = Nothing
                dsConcepts = Nothing
            End Try
        End Sub

        Private Function mValidate() As Boolean
            mValidate = True

            If Len(Me.txtName.Text) = 0 Then
                MessageBox.Show("Falta Digitar el nombre del impuesto", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                mValidate = False
                Exit Function
            End If

            If txtNet.Enabled AndAlso (Me.txtPorcentage.Text < 0 And Me.txtNet.Text < 0) Then
                MessageBox.Show("Falta Digitar el porcentage o la tarifa neta del impuesto", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                mValidate = False
                Exit Function
            End If

            If txtNet.Enabled AndAlso (Me.txtPorcentage.Text > 0 And Me.txtNet.Text > 0) Then
                'MessageBox.Show("Debe selecionar uno solo valor del impuesto", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                MessageBox.Show("Debe selecionar un valor de porcentaje o un valor base", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                mValidate = False
                Exit Function
            End If

            If Me.txtBase.Text = 0 Then
                MessageBox.Show("Falta Digitar la base del impuesto", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                mValidate = False
                Exit Function
            End If

            If Len(Me.txtAmadeusCode.Text) = 0 Then
                MessageBox.Show("Falta Digitar el Código del Impuesto", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                mValidate = False
                Exit Function
            Else
                Dim objTaxes As New Taxes.clsTaxes
                Dim dsTaxes As DataSet
                Dim intIndex As Integer

                Try
                    objTaxes.UdlFileName = gstrBackOfficeUDLName
                    objTaxes.Name = ""
                    objTaxes.TypeID = 0
                    dsTaxes = objTaxes.List

                    For intIndex = 0 To dsTaxes.Tables(0).Rows.Count - 1
                        If UCase(Me.txtAmadeusCode.Text) = UCase(dsTaxes.Tables(0).Rows(intIndex).Item("AmadeusCode")) And mintTaxesID <> dsTaxes.Tables(0).Rows(intIndex).Item("Id") Then
                            MessageBox.Show("Código del Impuesto ya existe", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                            mValidate = False
                            Exit For
                        End If
                    Next
                Catch ex As Exception
                    MessageBox.Show(ex.Message, Me.Text)
                Finally
                    dsTaxes = Nothing
                End Try
            End If
        End Function

        Private Sub tabTaxes_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles tabTaxes.SelectedIndexChanged
            If Me.tabTaxes.SelectedTab Is Me.tabDetail Then
                If Me.grdListTaxes.DataSource.Rows.Count > 0 Then
                    Call EditItem()
                End If
            End If
        End Sub
        Private Sub txtPorcentage_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtPorcentage.KeyPress
            Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
            KeyAscii = CShort(gSingleNumbers(KeyAscii))
            If KeyAscii = 0 Then
                e.Handled = True
            End If
        End Sub

        Private Sub txtNet_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtNet.KeyPress
            Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
            KeyAscii = CShort(gSingleNumbers(KeyAscii))
            If KeyAscii = 0 Then
                e.Handled = True
            End If
        End Sub

        Private Sub txtBase_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtBase.KeyPress
            Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
            KeyAscii = CShort(gSingleNumbers(KeyAscii))
            If KeyAscii = 0 Then
                e.Handled = True
            End If
        End Sub

        Private Sub txtPorcentage_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtPorcentage.TextChanged

        End Sub

        Private Sub txtPorcentage_SizeChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtPorcentage.SizeChanged

        End Sub

        Private Sub txtPorcentage_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtPorcentage.LostFocus

        End Sub

        Private Sub CmbVisualizationType_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CmbVisualizationType.SelectedIndexChanged


        End Sub

        Private Sub CmbVisualizationType_SelectedValueChanged(sender As Object, e As EventArgs) Handles CmbVisualizationType.SelectedValueChanged
            If Not IsNothing(CmbVisualizationType.SelectedValue) AndAlso CmbVisualizationType.SelectedValue.ToString().Equals("1") Then
                txtPorcentage.Visible = False
                txtPorcentage.Enabled = False
                percentageCombo.Visible = True
                percentageCombo.Enabled = True
                txtNet.Text = ""
                txtNet.Enabled = False
            Else
                txtPorcentage.Visible = True
                txtPorcentage.Enabled = True
                percentageCombo.Visible = False
                percentageCombo.Enabled = False
                txtNet.Enabled = True
            End If
        End Sub
    End Class
End Namespace

