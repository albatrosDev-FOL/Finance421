Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Administration
    Public Class frmCenterCosts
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
        Friend WithEvents lblAddress As IntegraMenuUserC.uscLabel
        Friend WithEvents lblName As IntegraMenuUserC.uscLabel
        Friend WithEvents txtCode As System.Windows.Forms.TextBox
        Friend WithEvents txtName As System.Windows.Forms.TextBox
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents chkGasto As CheckBox
        Friend WithEvents chkIngreso As CheckBox
        Friend WithEvents UscLabel1 As IntegraMenuUserC.uscLabel
        Friend WithEvents DataGridTextBoxColumn5 As DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn4 As System.Windows.Forms.DataGridTextBoxColumn
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmCenterCosts))
        Me.tabListDetail = New System.Windows.Forms.TabControl()
        Me.tabList = New System.Windows.Forms.TabPage()
        Me.grdList = New System.Windows.Forms.DataGrid()
        Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
        Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn5 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.tabDetail = New System.Windows.Forms.TabPage()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.chkGasto = New System.Windows.Forms.CheckBox()
        Me.chkIngreso = New System.Windows.Forms.CheckBox()
        Me.UscLabel1 = New IntegraMenuUserC.uscLabel()
        Me.txtName = New System.Windows.Forms.TextBox()
        Me.txtCode = New System.Windows.Forms.TextBox()
        Me.lblAddress = New IntegraMenuUserC.uscLabel()
        Me.lblName = New IntegraMenuUserC.uscLabel()
        Me.tabListDetail.SuspendLayout
        Me.tabList.SuspendLayout
        CType(Me.grdList,System.ComponentModel.ISupportInitialize).BeginInit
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
        'tabListDetail
        '
        Me.tabListDetail.Controls.Add(Me.tabList)
        Me.tabListDetail.Controls.Add(Me.tabDetail)
        Me.tabListDetail.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tabListDetail.Location = New System.Drawing.Point(0, 59)
        Me.tabListDetail.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.tabListDetail.Name = "tabListDetail"
        Me.tabListDetail.SelectedIndex = 0
        Me.tabListDetail.Size = New System.Drawing.Size(4097, 1933)
        Me.tabListDetail.TabIndex = 0
        '
        'tabList
        '
        Me.tabList.Controls.Add(Me.grdList)
        Me.tabList.Location = New System.Drawing.Point(8, 40)
        Me.tabList.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.tabList.Name = "tabList"
        Me.tabList.Size = New System.Drawing.Size(4081, 1885)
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
        Me.grdList.Size = New System.Drawing.Size(4067, 1869)
        Me.grdList.TabIndex = 0
        Me.grdList.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
        '
        'DataGridTableStyle1
        '
        Me.DataGridTableStyle1.DataGrid = Me.grdList
        Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3, Me.DataGridTextBoxColumn4, Me.DataGridTextBoxColumn5})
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
        Me.DataGridTextBoxColumn2.Width = 0
        '
        'DataGridTextBoxColumn3
        '
        Me.DataGridTextBoxColumn3.Format = ""
        Me.DataGridTextBoxColumn3.FormatInfo = Nothing
        Me.DataGridTextBoxColumn3.HeaderText = "Código"
        Me.DataGridTextBoxColumn3.Width = 75
        '
        'DataGridTextBoxColumn4
        '
        Me.DataGridTextBoxColumn4.Format = ""
        Me.DataGridTextBoxColumn4.FormatInfo = Nothing
        Me.DataGridTextBoxColumn4.HeaderText = "Centro de Costo"
        Me.DataGridTextBoxColumn4.Width = 250
        '
        'DataGridTextBoxColumn5
        '
        Me.DataGridTextBoxColumn5.Format = ""
        Me.DataGridTextBoxColumn5.FormatInfo = Nothing
        Me.DataGridTextBoxColumn5.HeaderText = "Tipo"
        Me.DataGridTextBoxColumn5.Width = 75
        '
        'tabDetail
        '
        Me.tabDetail.Controls.Add(Me.GroupBox1)
        Me.tabDetail.Location = New System.Drawing.Point(8, 40)
        Me.tabDetail.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.tabDetail.Name = "tabDetail"
        Me.tabDetail.Size = New System.Drawing.Size(2081, 926)
        Me.tabDetail.TabIndex = 1
        Me.tabDetail.Text = "Detalle"
        '
        'GroupBox1
        '
        Me.GroupBox1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom)  _
            Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.GroupBox1.Controls.Add(Me.chkGasto)
        Me.GroupBox1.Controls.Add(Me.chkIngreso)
        Me.GroupBox1.Controls.Add(Me.UscLabel1)
        Me.GroupBox1.Controls.Add(Me.txtName)
        Me.GroupBox1.Controls.Add(Me.txtCode)
        Me.GroupBox1.Controls.Add(Me.lblAddress)
        Me.GroupBox1.Controls.Add(Me.lblName)
        Me.GroupBox1.Location = New System.Drawing.Point(17, 14)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.GroupBox1.Size = New System.Drawing.Size(1233, 218)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = false
        '
        'chkGasto
        '
        Me.chkGasto.AutoSize = true
        Me.chkGasto.Location = New System.Drawing.Point(342, 140)
        Me.chkGasto.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.chkGasto.Name = "chkGasto"
        Me.chkGasto.Size = New System.Drawing.Size(113, 30)
        Me.chkGasto.TabIndex = 33
        Me.chkGasto.Text = "Gastos"
        Me.chkGasto.UseVisualStyleBackColor = true
        '
        'chkIngreso
        '
        Me.chkIngreso.AutoSize = true
        Me.chkIngreso.Location = New System.Drawing.Point(154, 140)
        Me.chkIngreso.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.chkIngreso.Name = "chkIngreso"
        Me.chkIngreso.Size = New System.Drawing.Size(127, 30)
        Me.chkIngreso.TabIndex = 32
        Me.chkIngreso.Text = "Ingresos"
        Me.chkIngreso.UseVisualStyleBackColor = true
        '
        'UscLabel1
        '
        Me.UscLabel1.AutoSize = true
        Me.UscLabel1.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.UscLabel1.Location = New System.Drawing.Point(48, 148)
        Me.UscLabel1.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.UscLabel1.Name = "UscLabel1"
        Me.UscLabel1.Size = New System.Drawing.Size(59, 26)
        Me.UscLabel1.TabIndex = 31
        Me.UscLabel1.Text = "Tipo:"
        Me.UscLabel1.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'txtName
        '
        Me.txtName.Location = New System.Drawing.Point(154, 88)
        Me.txtName.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.txtName.MaxLength = 50
        Me.txtName.Name = "txtName"
        Me.txtName.Size = New System.Drawing.Size(1022, 32)
        Me.txtName.TabIndex = 30
        '
        'txtCode
        '
        Me.txtCode.Location = New System.Drawing.Point(154, 38)
        Me.txtCode.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.txtCode.MaxLength = 50
        Me.txtCode.Name = "txtCode"
        Me.txtCode.Size = New System.Drawing.Size(1022, 32)
        Me.txtCode.TabIndex = 24
        '
        'lblAddress
        '
        Me.lblAddress.AutoSize = true
        Me.lblAddress.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.lblAddress.Location = New System.Drawing.Point(48, 94)
        Me.lblAddress.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.lblAddress.Name = "lblAddress"
        Me.lblAddress.Size = New System.Drawing.Size(96, 26)
        Me.lblAddress.TabIndex = 18
        Me.lblAddress.Text = "Nombre:"
        Me.lblAddress.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'lblName
        '
        Me.lblName.AutoSize = true
        Me.lblName.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.lblName.Location = New System.Drawing.Point(48, 44)
        Me.lblName.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.lblName.Name = "lblName"
        Me.lblName.Size = New System.Drawing.Size(87, 26)
        Me.lblName.TabIndex = 17
        Me.lblName.Text = "Código:"
        '
        'frmCenterCosts
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(13!, 26!)
        Me.Controls.Add(Me.tabListDetail)
        Me.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.Name = "frmCenterCosts"
        Me.Size = New System.Drawing.Size(4097, 1992)
        Me.Controls.SetChildIndex(Me.tabListDetail, 0)
        Me.tabListDetail.ResumeLayout(false)
        Me.tabList.ResumeLayout(false)
        CType(Me.grdList,System.ComponentModel.ISupportInitialize).EndInit
        Me.tabDetail.ResumeLayout(false)
        Me.GroupBox1.ResumeLayout(false)
        Me.GroupBox1.PerformLayout
        Me.ResumeLayout(false)

End Sub

#End Region
        Private mintCostCenterID As Integer
        Private mintRowCount As Integer
        Private mblnEdit As Boolean

#Region "Event Handling"
        Private Sub CenterCosts_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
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

        Private Sub tabList_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles tabList.Click
            Call ListGrilla()
        End Sub

        Private Sub tabListDetail_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles tabListDetail.Click

            If Me.tabListDetail.SelectedTab.Name = "tabDetail" Then
                mintCostCenterID = CType(grdList.Item(grdList.CurrentCell.RowNumber, 0), Integer)

                Call EditItem()

                Me.txtCode.Enabled = False
                Me.txtName.Enabled = False
                Me.chkGasto.Enabled = False
                Me.chkIngreso.Enabled = False

            Else
                Call ListGrilla()
            End If

        End Sub

        Private Sub grdList_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles grdList.Click
            mintCostCenterID = CType(grdList.Item(grdList.CurrentCell.RowNumber, 0), Integer)
            Call EditItem()

            Me.txtCode.Enabled = False
            Me.txtName.Enabled = False
            Me.chkGasto.Enabled = False
            Me.chkIngreso.Enabled = False

        End Sub

        Private Sub tabDetail_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles tabDetail.Click
            mintCostCenterID = CType(grdList.Item(grdList.CurrentCell.RowNumber, 0), Integer)

            Call EditItem()

            Me.txtCode.Enabled = False
            Me.txtName.Enabled = False
            Me.chkGasto.Enabled = False
            Me.chkIngreso.Enabled = False

        End Sub
#End Region

#Region "Methods"
        '********************SAVE ITEM***************
        Function SaveItem()

            If ExistCostCenter(Me.txtCode.Text) = False Or (ExistCostCenter(Me.txtCode.Text) = True And mblnEdit = True) Then

                Dim objCostCenter As New CostCenters.clsCostCenters

                Try
                    objCostCenter.UdlFileName = gstrBackOfficeUDLName
                    objCostCenter.ID = mintCostCenterID

                    With objCostCenter

                        .TravelAgencyID = gintTravelAgencyID
                        .Code = Me.txtCode.Text
                        .Name = Me.txtName.Text
                        .IG = IIf(Me.chkIngreso.Checked, 1, 2)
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
                    objCostCenter = Nothing
                End Try
            Else
                MessageBox.Show("No se pudo guardar, ya existe el código o faltan datos",
                    "Administración", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If

        End Function

        '**********************DELETE ITEM**********
        Function DeleteItem()

            Dim objCostCenter As New CostCenters.clsCostCenters
            Dim si As Boolean

            Try
                objCostCenter.UdlFileName = gstrBackOfficeUDLName
                objCostCenter.ID = mintCostCenterID

                With objCostCenter

                    .ID = CType(grdList.Item(grdList.CurrentCell.RowNumber, 0), Integer)
                    .TravelAgencyID = gintTravelAgencyID
                    .Code = Me.txtCode.Text
                    .Name = Me.txtName.Text

                    si = .Delete(gstrUsuario)

                    If si = False Then
                        MessageBox.Show("El Centro de Costo seleccionado no puede ser eliminado, existe información asociada a este centro de costo", Me.Text)
                    Else
                        MessageBox.Show("El Centro de Costo se eliminó correctamente", Me.Text)
                    End If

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
                MessageBox.Show("El Centro de Costo seleccionado no puede ser eliminado, existe información asociada a este centro de costo", Me.Text)
            Finally
                objCostCenter = Nothing
            End Try
        End Function

        '********************LOAD ITEM***************
        Function EditItem()
            Dim objCostCenter As New CostCenters.clsCostCenters

            mintCostCenterID = CType(grdList.Item(grdList.CurrentCell.RowNumber, 0), Integer)

            Try
                objCostCenter.UdlFileName = gstrBackOfficeUDLName
                objCostCenter.ID = mintCostCenterID

                With objCostCenter
                    .Load()

                    Me.txtCode.Text = .Code
                    Me.txtName.Text = .Name
                    Me.txtCode.Enabled = True
                    Me.txtCode.ReadOnly = True
                    Me.txtName.Enabled = True

                    If .IG = 1 Then
                        Me.chkIngreso.Checked = True
                        Me.chkGasto.Checked = False
                    Else
                        Me.chkIngreso.Checked = False
                        Me.chkGasto.Checked = True
                    End If
                    Me.chkIngreso.Enabled = True
                    Me.chkGasto.Enabled = True

                End With

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objCostCenter = Nothing
            End Try
        End Function

        '********************LIST***************
        Function ListGrilla(Optional ByVal intCompanyID As Integer = 0, Optional ByVal strCode As String = "", Optional ByVal strName As String = "")
            Dim objCostCenters As New CostCenters.clsCostCenters
            Dim dsCostCenters As New DataSet

            Try
                objCostCenters.UdlFileName = gstrBackOfficeUDLName
                objCostCenters.TravelAgencyID = gintTravelAgencyID
                objCostCenters.Code = strCode
                objCostCenters.Name = strName

                dsCostCenters = objCostCenters.List

                mintRowCount = dsCostCenters.Tables(0).Rows.Count - 1

                Me.grdList.DataSource = dsCostCenters.Tables(0)
                Me.grdList.TableStyles(0).MappingName = dsCostCenters.Tables(0).TableName
                Me.grdList.TableStyles(0).GridColumnStyles(0).MappingName = "ID"
                Me.grdList.TableStyles(0).GridColumnStyles(1).MappingName = "CompanyName"
                Me.grdList.TableStyles(0).GridColumnStyles(2).MappingName = "RealCode"
                Me.grdList.TableStyles(0).GridColumnStyles(3).MappingName = "Name"
                Me.grdList.TableStyles(0).GridColumnStyles(4).MappingName = "Tipo"

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objCostCenters = Nothing
            End Try
        End Function

        Private Function ExistCostCenter(ByVal strCode As String) As Boolean
            Dim objCostCenter As New CostCenters.clsCostCenters

            Try
                objCostCenter.UdlFileName = gstrBackOfficeUDLName

                objCostCenter.TravelAgencyID = gintTravelAgencyID
                objCostCenter.Code = strCode
                ExistCostCenter = objCostCenter.ExistCostCenterCode()
            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objCostCenter = Nothing
            End Try
        End Function

        Private Sub Search()

        End Sub

        Private Sub NewItem()
            Me.tabListDetail.SelectedTab = Me.tabDetail
            Me.tabDetail.Enabled = True

            mintCostCenterID = 0

            Me.txtCode.Text = ""
            Me.txtName.Text = ""

            Me.txtCode.Enabled = True
            Me.txtCode.ReadOnly = False
            Me.txtName.Enabled = True

            Me.chkIngreso.Enabled = True
            Me.chkGasto.Enabled = True
            Me.chkIngreso.Checked = False
            Me.chkGasto.Checked = False

            Call gTlbDeActivateNavigation()

            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)

            Call gTlbSaveToolBarState(Me.Name)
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

                    If (Me.chkGasto.Checked Or Me.chkIngreso.Checked) And (Me.txtCode.Text.Length > 0 And Me.txtName.Text.Length > 0) Then
                        Call SaveItem()
                    Else
                        MessageBox.Show("Faltan datos", "Administración", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End If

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

        Private Sub chkIngreso_CheckedChanged(sender As Object, e As EventArgs) Handles chkIngreso.CheckedChanged
            If Me.chkIngreso.Checked Then
                Me.chkGasto.Checked = False
            End If
        End Sub

        Private Sub chkGasto_CheckedChanged(sender As Object, e As EventArgs) Handles chkGasto.CheckedChanged
            If Me.chkGasto.Checked Then
                Me.chkIngreso.Checked = False
            End If
        End Sub

#End Region
    End Class
End Namespace
