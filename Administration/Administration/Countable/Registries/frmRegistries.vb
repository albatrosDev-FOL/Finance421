Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Administration
    Public Class frmRegistries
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
        Friend WithEvents tabListDetail As System.Windows.Forms.TabControl
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents tabList As System.Windows.Forms.TabPage
        Friend WithEvents tabDetail As System.Windows.Forms.TabPage
        Friend WithEvents grdList As System.Windows.Forms.DataGrid
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents Label1 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtName As System.Windows.Forms.TextBox
        Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents Label2 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label3 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtPercentage As System.Windows.Forms.TextBox
        Friend WithEvents grdPercentages As System.Windows.Forms.DataGrid
        Friend WithEvents txtDescription As System.Windows.Forms.TextBox
        Friend WithEvents Label4 As IntegraMenuUserC.uscLabel
        Friend WithEvents cboListCostCenters As System.Windows.Forms.ComboBox
        Friend WithEvents cmdAdd As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents DataGridTableStyle2 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn4 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn5 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn6 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn7 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn8 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents cmdDelete As IntegraMenuUserC.uscIntegraBoton
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmRegistries))
        Me.tabListDetail = New System.Windows.Forms.TabControl()
        Me.tabList = New System.Windows.Forms.TabPage()
        Me.grdList = New System.Windows.Forms.DataGrid()
        Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
        Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.tabDetail = New System.Windows.Forms.TabPage()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.grdPercentages = New System.Windows.Forms.DataGrid()
        Me.DataGridTableStyle2 = New System.Windows.Forms.DataGridTableStyle()
        Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn5 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn6 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn7 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn8 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.cmdDelete = New IntegraMenuUserC.uscIntegraBoton()
        Me.txtDescription = New System.Windows.Forms.TextBox()
        Me.Label4 = New IntegraMenuUserC.uscLabel()
        Me.cmdAdd = New IntegraMenuUserC.uscIntegraBoton()
        Me.txtPercentage = New System.Windows.Forms.TextBox()
        Me.Label3 = New IntegraMenuUserC.uscLabel()
        Me.Label2 = New IntegraMenuUserC.uscLabel()
        Me.cboListCostCenters = New System.Windows.Forms.ComboBox()
        Me.txtName = New System.Windows.Forms.TextBox()
        Me.Label1 = New IntegraMenuUserC.uscLabel()
        Me.tabListDetail.SuspendLayout
        Me.tabList.SuspendLayout
        CType(Me.grdList,System.ComponentModel.ISupportInitialize).BeginInit
        Me.tabDetail.SuspendLayout
        Me.GroupBox1.SuspendLayout
        CType(Me.grdPercentages,System.ComponentModel.ISupportInitialize).BeginInit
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
        'tabListDetail
        '
        Me.tabListDetail.Controls.Add(Me.tabList)
        Me.tabListDetail.Controls.Add(Me.tabDetail)
        Me.tabListDetail.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tabListDetail.Location = New System.Drawing.Point(0, 59)
        Me.tabListDetail.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.tabListDetail.Name = "tabListDetail"
        Me.tabListDetail.SelectedIndex = 0
        Me.tabListDetail.Size = New System.Drawing.Size(1636, 929)
        Me.tabListDetail.TabIndex = 0
        '
        'tabList
        '
        Me.tabList.Controls.Add(Me.grdList)
        Me.tabList.Location = New System.Drawing.Point(8, 40)
        Me.tabList.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.tabList.Name = "tabList"
        Me.tabList.Size = New System.Drawing.Size(1620, 881)
        Me.tabList.TabIndex = 0
        Me.tabList.Text = "Lista"
        '
        'grdList
        '
        Me.grdList.DataMember = ""
        Me.grdList.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grdList.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.grdList.Location = New System.Drawing.Point(0, 0)
        Me.grdList.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.grdList.Name = "grdList"
        Me.grdList.ReadOnly = true
        Me.grdList.Size = New System.Drawing.Size(1620, 881)
        Me.grdList.TabIndex = 0
        Me.grdList.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
        '
        'DataGridTableStyle1
        '
        Me.DataGridTableStyle1.DataGrid = Me.grdList
        Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2})
        Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.DataGridTableStyle1.ReadOnly = true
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
        Me.DataGridTextBoxColumn2.Width = 522
        '
        'tabDetail
        '
        Me.tabDetail.Controls.Add(Me.GroupBox1)
        Me.tabDetail.Location = New System.Drawing.Point(8, 40)
        Me.tabDetail.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.tabDetail.Name = "tabDetail"
        Me.tabDetail.Size = New System.Drawing.Size(1206, 792)
        Me.tabDetail.TabIndex = 1
        Me.tabDetail.Text = "Detalle"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.grdPercentages)
        Me.GroupBox1.Controls.Add(Me.GroupBox2)
        Me.GroupBox1.Controls.Add(Me.txtName)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Location = New System.Drawing.Point(7, 6)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.GroupBox1.Size = New System.Drawing.Size(1190, 776)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = false
        '
        'grdPercentages
        '
        Me.grdPercentages.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom)  _
            Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.grdPercentages.DataMember = ""
        Me.grdPercentages.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.grdPercentages.Location = New System.Drawing.Point(13, 342)
        Me.grdPercentages.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.grdPercentages.Name = "grdPercentages"
        Me.grdPercentages.ReadOnly = true
        Me.grdPercentages.Size = New System.Drawing.Size(1164, 420)
        Me.grdPercentages.TabIndex = 0
        Me.grdPercentages.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle2})
        '
        'DataGridTableStyle2
        '
        Me.DataGridTableStyle2.DataGrid = Me.grdPercentages
        Me.DataGridTableStyle2.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn4, Me.DataGridTextBoxColumn3, Me.DataGridTextBoxColumn5, Me.DataGridTextBoxColumn6, Me.DataGridTextBoxColumn7, Me.DataGridTextBoxColumn8})
        Me.DataGridTableStyle2.HeaderForeColor = System.Drawing.SystemColors.ControlText
        '
        'DataGridTextBoxColumn4
        '
        Me.DataGridTextBoxColumn4.Format = ""
        Me.DataGridTextBoxColumn4.FormatInfo = Nothing
        Me.DataGridTextBoxColumn4.HeaderText = "ID"
        Me.DataGridTextBoxColumn4.Width = 0
        '
        'DataGridTextBoxColumn3
        '
        Me.DataGridTextBoxColumn3.Format = ""
        Me.DataGridTextBoxColumn3.FormatInfo = Nothing
        Me.DataGridTextBoxColumn3.HeaderText = "RegistryID"
        Me.DataGridTextBoxColumn3.Width = 0
        '
        'DataGridTextBoxColumn5
        '
        Me.DataGridTextBoxColumn5.Format = ""
        Me.DataGridTextBoxColumn5.FormatInfo = Nothing
        Me.DataGridTextBoxColumn5.HeaderText = "Descripción"
        Me.DataGridTextBoxColumn5.Width = 125
        '
        'DataGridTextBoxColumn6
        '
        Me.DataGridTextBoxColumn6.Format = ""
        Me.DataGridTextBoxColumn6.FormatInfo = Nothing
        Me.DataGridTextBoxColumn6.Width = 0
        '
        'DataGridTextBoxColumn7
        '
        Me.DataGridTextBoxColumn7.Format = ""
        Me.DataGridTextBoxColumn7.FormatInfo = Nothing
        Me.DataGridTextBoxColumn7.HeaderText = "Centro de Costo"
        Me.DataGridTextBoxColumn7.Width = 125
        '
        'DataGridTextBoxColumn8
        '
        Me.DataGridTextBoxColumn8.Format = ""
        Me.DataGridTextBoxColumn8.FormatInfo = Nothing
        Me.DataGridTextBoxColumn8.HeaderText = "Porcentaje"
        Me.DataGridTextBoxColumn8.Width = 75
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.cmdDelete)
        Me.GroupBox2.Controls.Add(Me.txtDescription)
        Me.GroupBox2.Controls.Add(Me.Label4)
        Me.GroupBox2.Controls.Add(Me.cmdAdd)
        Me.GroupBox2.Controls.Add(Me.txtPercentage)
        Me.GroupBox2.Controls.Add(Me.Label3)
        Me.GroupBox2.Controls.Add(Me.Label2)
        Me.GroupBox2.Controls.Add(Me.cboListCostCenters)
        Me.GroupBox2.Location = New System.Drawing.Point(13, 90)
        Me.GroupBox2.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Padding = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.GroupBox2.Size = New System.Drawing.Size(1166, 238)
        Me.GroupBox2.TabIndex = 2
        Me.GroupBox2.TabStop = false
        Me.GroupBox2.Text = "Porcentajes de Distribución"
        '
        'cmdDelete
        '
        Me.cmdDelete.Location = New System.Drawing.Point(901, 166)
        Me.cmdDelete.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.cmdDelete.Name = "cmdDelete"
        Me.cmdDelete.Size = New System.Drawing.Size(225, 42)
        Me.cmdDelete.TabIndex = 7
        Me.cmdDelete.Text = "Borrar Porcentaje"
        '
        'txtDescription
        '
        Me.txtDescription.Location = New System.Drawing.Point(243, 60)
        Me.txtDescription.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.txtDescription.Name = "txtDescription"
        Me.txtDescription.Size = New System.Drawing.Size(879, 32)
        Me.txtDescription.TabIndex = 6
        '
        'Label4
        '
        Me.Label4.AutoSize = true
        Me.Label4.Location = New System.Drawing.Point(22, 60)
        Me.Label4.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(132, 26)
        Me.Label4.TabIndex = 5
        Me.Label4.Text = "Descripción:"
        '
        'cmdAdd
        '
        Me.cmdAdd.Location = New System.Drawing.Point(628, 166)
        Me.cmdAdd.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.cmdAdd.Name = "cmdAdd"
        Me.cmdAdd.Size = New System.Drawing.Size(260, 42)
        Me.cmdAdd.TabIndex = 4
        Me.cmdAdd.Text = "Adicionar Porcentaje"
        '
        'txtPercentage
        '
        Me.txtPercentage.Location = New System.Drawing.Point(243, 166)
        Me.txtPercentage.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.txtPercentage.MaxLength = 3
        Me.txtPercentage.Name = "txtPercentage"
        Me.txtPercentage.Size = New System.Drawing.Size(169, 32)
        Me.txtPercentage.TabIndex = 3
        '
        'Label3
        '
        Me.Label3.AutoSize = true
        Me.Label3.Location = New System.Drawing.Point(22, 172)
        Me.Label3.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(122, 26)
        Me.Label3.TabIndex = 2
        Me.Label3.Text = "Porcentaje:"
        '
        'Label2
        '
        Me.Label2.AutoSize = true
        Me.Label2.Location = New System.Drawing.Point(22, 118)
        Me.Label2.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(176, 26)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Centro de Costo:"
        '
        'cboListCostCenters
        '
        Me.cboListCostCenters.Location = New System.Drawing.Point(243, 112)
        Me.cboListCostCenters.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.cboListCostCenters.Name = "cboListCostCenters"
        Me.cboListCostCenters.Size = New System.Drawing.Size(879, 34)
        Me.cboListCostCenters.TabIndex = 0
        '
        'txtName
        '
        Me.txtName.Location = New System.Drawing.Point(150, 30)
        Me.txtName.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.txtName.Name = "txtName"
        Me.txtName.Size = New System.Drawing.Size(1025, 32)
        Me.txtName.TabIndex = 1
        '
        'Label1
        '
        Me.Label1.AutoSize = true
        Me.Label1.Location = New System.Drawing.Point(28, 36)
        Me.Label1.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(96, 26)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Nombre:"
        '
        'frmRegistries
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(13!, 26!)
        Me.Controls.Add(Me.tabListDetail)
        Me.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.Name = "frmRegistries"
        Me.Size = New System.Drawing.Size(1636, 988)
        Me.Controls.SetChildIndex(Me.tabListDetail, 0)
        Me.tabListDetail.ResumeLayout(false)
        Me.tabList.ResumeLayout(false)
        CType(Me.grdList,System.ComponentModel.ISupportInitialize).EndInit
        Me.tabDetail.ResumeLayout(false)
        Me.GroupBox1.ResumeLayout(false)
        Me.GroupBox1.PerformLayout
        CType(Me.grdPercentages,System.ComponentModel.ISupportInitialize).EndInit
        Me.GroupBox2.ResumeLayout(false)
        Me.GroupBox2.PerformLayout
        Me.ResumeLayout(false)

End Sub

#End Region
        Private mintRowCount As Integer
        Private mintRegistryID As Integer
        Private mblnEdit As Boolean
        Private mdsPercentages As DataSet

        Sub ListGrilla()
            Dim objRegistries As New Registries.clsRegistries
            Dim dsRegistries As New DataSet

            Try
                objRegistries.UdlFileName = gstrBackOfficeUDLName
                objRegistries.TravelAgencyID = gintTravelAgencyID
                objRegistries.Name = ""

                dsRegistries = objRegistries.List()

                mintRowCount = dsRegistries.Tables(0).Rows.Count - 1

                Me.grdList.DataSource = dsRegistries.Tables(0)
                Me.grdList.TableStyles(0).MappingName = dsRegistries.Tables(0).TableName
                Me.grdList.TableStyles(0).GridColumnStyles(0).MappingName = "ID"
                Me.grdList.TableStyles(0).GridColumnStyles(1).MappingName = "Name"

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objRegistries = Nothing
                dsRegistries = Nothing
            End Try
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
                    Call NewItem()
                Case 6 'Editar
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

        Private Sub NewItem()
            Me.tabListDetail.SelectedTab = Me.tabDetail
            Me.tabDetail.Enabled = True

            Call ListCostCenters()
            Call mCreateDataSet()

            mintRegistryID = 0

            Me.txtName.Text = ""
            Me.cboListCostCenters.SelectedIndex = 0

            Me.grdPercentages.DataSource = mdsPercentages.Tables(0)
            Me.grdPercentages.TableStyles(0).MappingName = mdsPercentages.Tables(0).TableName
            Me.grdPercentages.TableStyles(0).GridColumnStyles(0).MappingName = "ID"
            Me.grdPercentages.TableStyles(0).GridColumnStyles(1).MappingName = "RegistryID"
            Me.grdPercentages.TableStyles(0).GridColumnStyles(2).MappingName = "Description"
            Me.grdPercentages.TableStyles(0).GridColumnStyles(3).MappingName = "CostCenterID"
            Me.grdPercentages.TableStyles(0).GridColumnStyles(4).MappingName = "CostCenterName"
            Me.grdPercentages.TableStyles(0).GridColumnStyles(5).MappingName = "Percentage"

            Call gTlbDeActivateNavigation()

            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)

            Call gTlbSaveToolBarState(Me.Name)
        End Sub

        Private Sub EditItem()
            Dim objRegistry As New Registries.clsRegistries

            Call ListCostCenters()
            Call mCreateDataSet()
            Me.txtDescription.Text = ""
            Me.txtPercentage.Text = ""

            mintRegistryID = grdList.Item(grdList.CurrentCell.RowNumber, 0)

            Try
                With objRegistry
                    .UdlFileName = gstrBackOfficeUDLName
                    .ID = mintRegistryID
                    .Load()

                    Me.txtName.Text = .Name
                    mdsPercentages = .RegistriesDetails
                End With

                mdsPercentages.Tables(0).TableName = "Percentages"

                Me.grdPercentages.DataSource = mdsPercentages.Tables("Percentages")
                Me.grdPercentages.TableStyles(0).MappingName = mdsPercentages.Tables("Percentages").TableName
                Me.grdPercentages.TableStyles(0).GridColumnStyles(0).MappingName = "ID"
                Me.grdPercentages.TableStyles(0).GridColumnStyles(1).MappingName = "RegistryID"
                Me.grdPercentages.TableStyles(0).GridColumnStyles(2).MappingName = "Description"
                Me.grdPercentages.TableStyles(0).GridColumnStyles(3).MappingName = "CostCenterID"
                Me.grdPercentages.TableStyles(0).GridColumnStyles(4).MappingName = "CostCenterName"
                Me.grdPercentages.TableStyles(0).GridColumnStyles(5).MappingName = "Percentage"

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objRegistry = Nothing
            End Try
        End Sub

        Private Sub SaveItem()
            Dim objRegistry As New Registries.clsRegistries
            Dim dsTemp As DataSet
            Dim intIndex As Integer
            Dim objRow As DataRow

            If mValidate() = True Then

                dsTemp = mdsPercentages
                mdsPercentages = Nothing

                Call mCreateDataSet()

                For intIndex = 0 To dsTemp.Tables(0).Rows.Count - 1
                    Select Case dsTemp.Tables(0).Rows(intIndex).RowState
                        Case DataRowState.Added
                            objRow = mdsPercentages.Tables("Percentages").NewRow
                            objRow("ID") = dsTemp.Tables(0).Rows(intIndex).Item("ID")
                            objRow("RegistryID") = dsTemp.Tables(0).Rows(intIndex).Item("RegistryID")
                            objRow("Description") = dsTemp.Tables(0).Rows(intIndex).Item("Description")
                            objRow("CostCenterID") = dsTemp.Tables(0).Rows(intIndex).Item("CostCenterID")
                            objRow("CostCenterName") = dsTemp.Tables(0).Rows(intIndex).Item("CostCenterName")
                            objRow("Percentage") = dsTemp.Tables(0).Rows(intIndex).Item("Percentage")

                            mdsPercentages.Tables("Percentages").Rows.Add(objRow)

                            objRow = Nothing
                        Case DataRowState.Modified
                            objRow = mdsPercentages.Tables("Percentages").NewRow
                            objRow("ID") = dsTemp.Tables(0).Rows(intIndex).Item("ID")
                            objRow("RegistryID") = dsTemp.Tables(0).Rows(intIndex).Item("RegistryID")
                            objRow("Description") = dsTemp.Tables(0).Rows(intIndex).Item("Description")
                            objRow("CostCenterID") = dsTemp.Tables(0).Rows(intIndex).Item("CostCenterID")
                            objRow("CostCenterName") = dsTemp.Tables(0).Rows(intIndex).Item("CostCenterName")
                            objRow("Percentage") = dsTemp.Tables(0).Rows(intIndex).Item("Percentage")

                            mdsPercentages.Tables("Percentages").Rows.Add(objRow)

                            objRow = Nothing
                        Case DataRowState.Unchanged
                            objRow = mdsPercentages.Tables("Percentages").NewRow
                            objRow("ID") = dsTemp.Tables(0).Rows(intIndex).Item("ID")
                            objRow("RegistryID") = dsTemp.Tables(0).Rows(intIndex).Item("RegistryID")
                            objRow("Description") = dsTemp.Tables(0).Rows(intIndex).Item("Description")
                            objRow("CostCenterID") = dsTemp.Tables(0).Rows(intIndex).Item("CostCenterID")
                            objRow("CostCenterName") = dsTemp.Tables(0).Rows(intIndex).Item("CostCenterName")
                            objRow("Percentage") = dsTemp.Tables(0).Rows(intIndex).Item("Percentage")

                            mdsPercentages.Tables("Percentages").Rows.Add(objRow)

                            objRow = Nothing
                    End Select
                Next

                Try
                    With objRegistry
                        .UdlFileName = gstrBackOfficeUDLName
                        .TravelAgencyID = gintTravelAgencyID
                        .Name = Me.txtName.Text
                        .ID = mintRegistryID
                        .RegistriesDetails = mdsPercentages

                        .Save(gstrUsuario)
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
                    objRegistry = Nothing
                End Try

            End If
        End Sub

        Private Sub Search()

        End Sub

        Private Sub DeleteItem()

        End Sub

        Private Sub mCreateDataSet()
            Dim dtDataTable As DataTable
            Dim dcDataColumn As DataColumn

            mdsPercentages = New DataSet

            dtDataTable = New DataTable("Percentages")

            dcDataColumn = New DataColumn("ID", System.Type.GetType("System.Int32"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("RegistryID", System.Type.GetType("System.Int32"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("Description", System.Type.GetType("System.String"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("CostCenterID", System.Type.GetType("System.Int32"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("CostCenterName", System.Type.GetType("System.String"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("Percentage", System.Type.GetType("System.Int32"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            mdsPercentages.Tables.Add(dtDataTable)
            dtDataTable = Nothing
        End Sub

        Function ListCostCenters()
            Dim objCostCenters As New CostCenters.clsCostCenters
            Dim dsCostCenter As New DataSet

            Try
                objCostCenters.UdlFileName = gstrBackOfficeUDLName
                objCostCenters.TravelAgencyID = gintTravelAgencyID
                objCostCenters.Name = ""
                objCostCenters.Code = ""

                dsCostCenter = objCostCenters.List

                Me.cboListCostCenters.DataSource = Nothing
                Me.cboListCostCenters.Items.Clear()
                Me.cboListCostCenters.DataSource = dsCostCenter.Tables(0)
                Me.cboListCostCenters.DisplayMember = "Name"
                Me.cboListCostCenters.ValueMember = "ID"

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objCostCenters = Nothing
            End Try
        End Function

        Private Sub frmRegistries_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)

            gTlbSaveToolBarState(Me.Name)

            Call ListGrilla()
        End Sub

        Private Sub grdPercentages_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles grdPercentages.DoubleClick

            If IsDBNull(Me.grdPercentages.Item(Me.grdPercentages.CurrentCell.RowNumber, 2)) Then
                Me.txtDescription.Text = ""
            Else
                Me.txtDescription.Text = Me.grdPercentages.Item(Me.grdPercentages.CurrentCell.RowNumber, 2)
            End If

            If IsDBNull(Me.grdPercentages.Item(Me.grdPercentages.CurrentCell.RowNumber, 3)) > 0 Then
                Me.cboListCostCenters.SelectedValue = Me.grdPercentages.Item(Me.grdPercentages.CurrentCell.RowNumber, 3)
            End If

            If IsDBNull(Me.grdPercentages.Item(Me.grdPercentages.CurrentCell.RowNumber, 5)) Then
                Me.txtPercentage.Text = ""
            Else
                Me.txtPercentage.Text = Me.grdPercentages.Item(Me.grdPercentages.CurrentCell.RowNumber, 5)
            End If

            Me.cboListCostCenters.SelectedValue = Me.grdPercentages.Item(Me.grdPercentages.CurrentCell.RowNumber, 3)

            mblnEdit = True
        End Sub

        Private Sub cmdAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAdd.Click
            Dim objRow As DataRow

            If mValidatePorcentage() = True Then
                If mblnEdit = True Then
                    Me.grdPercentages.Item(Me.grdPercentages.CurrentCell.RowNumber, 1) = mintRegistryID

                    Me.grdPercentages.Item(Me.grdPercentages.CurrentCell.RowNumber, 2) = Me.txtDescription.Text

                    Me.grdPercentages.Item(Me.grdPercentages.CurrentCell.RowNumber, 3) = IIf(Me.cboListCostCenters.SelectedValue = 0, 0, Me.cboListCostCenters.SelectedValue)
                    Me.grdPercentages.Item(Me.grdPercentages.CurrentCell.RowNumber, 4) = IIf(Me.cboListCostCenters.SelectedValue = 0, "", Me.cboListCostCenters.Text)

                    Me.grdPercentages.Item(Me.grdPercentages.CurrentCell.RowNumber, 5) = Me.txtPercentage.Text

                Else
                    objRow = mdsPercentages.Tables("Percentages").NewRow
                    objRow("ID") = 0
                    objRow("RegistryID") = mintRegistryID
                    objRow("Description") = Me.txtDescription.Text
                    objRow("CostCenterID") = IIf(Me.cboListCostCenters.SelectedValue = 0, 0, Me.cboListCostCenters.SelectedValue)
                    objRow("CostCenterName") = IIf(Me.cboListCostCenters.SelectedValue = 0, 0, Me.cboListCostCenters.Text)
                    objRow("Percentage") = Me.txtPercentage.Text

                    mdsPercentages.Tables("Percentages").Rows.Add(objRow)
                End If

                mblnEdit = False
            Else
                MessageBox.Show("El Porcentage supera el 100% de la aplicación no se puede realizar!!", "Causaciones", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        End Sub

        Private Function mValidatePorcentage() As Boolean
            Dim intIndex As Integer
            Dim intTotalPorcentage As Decimal

            For intIndex = 0 To mdsPercentages.Tables("Percentages").Rows.Count - 1
                intTotalPorcentage = intTotalPorcentage + mdsPercentages.Tables("Percentages").Rows(intIndex).Item("Percentage")
            Next

            intTotalPorcentage = intTotalPorcentage + CDec(Me.txtPercentage.Text)

            If intTotalPorcentage <= 100 Then
                Return True
            Else
                Return False
            End If
        End Function

        Private Function mValidate() As Boolean
            Dim intIndex As Integer
            Dim decTotal As Decimal

            mValidate = True

            If Len(Me.txtName.Text) = 0 Then
                MessageBox.Show("Por favor digite el nombre de la causación ", "Nombre!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                Return False

                Exit Function
            End If

            If mdsPercentages.Tables(0).Rows.Count = 0 Then
                MessageBox.Show("Por favor ingrese los porcentajes ", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                mValidate = False

                Exit Function
            Else
                For intIndex = 0 To mdsPercentages.Tables(0).Rows.Count - 1
                    decTotal = decTotal + mdsPercentages.Tables(0).Rows(intIndex).Item("Percentage")
                Next

                If decTotal < 100 Then
                    MessageBox.Show("Los porcentajes ingresados son menores al 100% " + vbCr + " por favor ingrese el faltante", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                    mValidate = False

                    Exit Function
                End If
            End If

        End Function
        Private Sub txtPercentage_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtPercentage.KeyPress
            Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
            KeyAscii = CShort(gSingleNumbers(KeyAscii))
            If KeyAscii = 0 Then
                e.Handled = True
            End If
        End Sub

        Private Sub tabListDetail_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles tabListDetail.SelectedIndexChanged
            If Me.tabListDetail.SelectedTab Is Me.tabDetail Then
                If Me.grdList.DataSource.Rows.Count > 0 Then
                    Call EditItem()
                End If
            End If
        End Sub

        Private Sub cmdDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdDelete.Click
            If mdsPercentages.Tables(0).Rows.Count > 0 Then
                mdsPercentages.Tables(0).Rows.RemoveAt(Me.grdPercentages.CurrentCell.RowNumber)
            End If
        End Sub

        Private Sub grdList_Navigate(ByVal sender As System.Object, ByVal ne As System.Windows.Forms.NavigateEventArgs) Handles grdList.Navigate

        End Sub
    End Class
End Namespace

