Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Administration
    Public Class frmCommisionEmployees
        ' Inherits IntegraMenuUserC.IntegraForm
        Inherits IntegraMenuUserC.ContainerUF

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
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents grdListCommisionEmployee As System.Windows.Forms.DataGrid
        Friend WithEvents DataGridTextBoxColumn4 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn5 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents lblSunProducts As System.Windows.Forms.Label
        Friend WithEvents cboListSubProducts As System.Windows.Forms.ComboBox
        Friend WithEvents txtSupplierName As System.Windows.Forms.TextBox
        Friend WithEvents lblSupplier As System.Windows.Forms.Label
        Friend WithEvents txtEmployeeName As System.Windows.Forms.TextBox
        Friend WithEvents lblEmployee As System.Windows.Forms.Label
        Friend WithEvents txtCommisionPercentage As System.Windows.Forms.TextBox
        Friend WithEvents lblCommision As System.Windows.Forms.Label
        Friend WithEvents cmdSearchEmployee As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdSearchSupplier As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents tabCommisionEmployee As System.Windows.Forms.TabControl
        Friend WithEvents tabList As System.Windows.Forms.TabPage
        Friend WithEvents tabDetail As System.Windows.Forms.TabPage
        Friend WithEvents ChkAllEmployees As System.Windows.Forms.CheckBox
        Friend WithEvents chkAllSuppliers As System.Windows.Forms.CheckBox
        Friend WithEvents chkAllSubProducts As System.Windows.Forms.CheckBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmCommisionEmployees))
            Me.tabCommisionEmployee = New System.Windows.Forms.TabControl()
            Me.tabList = New System.Windows.Forms.TabPage()
            Me.grdListCommisionEmployee = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn5 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.tabDetail = New System.Windows.Forms.TabPage()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.chkAllSubProducts = New System.Windows.Forms.CheckBox()
            Me.chkAllSuppliers = New System.Windows.Forms.CheckBox()
            Me.ChkAllEmployees = New System.Windows.Forms.CheckBox()
            Me.cmdSearchSupplier = New IntegraMenuUserC.uscIntegraBoton(true)
            Me.cmdSearchEmployee = New IntegraMenuUserC.uscIntegraBoton(true)
            Me.txtCommisionPercentage = New System.Windows.Forms.TextBox()
            Me.lblCommision = New IntegraMenuUserC.uscLabel()
            Me.txtEmployeeName = New System.Windows.Forms.TextBox()
            Me.lblEmployee = New IntegraMenuUserC.uscLabel()
            Me.lblSunProducts = New IntegraMenuUserC.uscLabel()
            Me.cboListSubProducts = New System.Windows.Forms.ComboBox()
            Me.txtSupplierName = New System.Windows.Forms.TextBox()
            Me.lblSupplier = New IntegraMenuUserC.uscLabel()
            Me.tabCommisionEmployee.SuspendLayout()
            Me.tabList.SuspendLayout()
            CType(Me.grdListCommisionEmployee, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.tabDetail.SuspendLayout()
            Me.GroupBox1.SuspendLayout()
            Me.SuspendLayout()
            '
            'imageList1
            '
            'Me.imageList1.ImageStream = CType(resources.GetObject("imageList1.ImageStream"), System.Windows.Forms.ImageListStreamer)
            'Me.imageList1.Images.SetKeyName(0, "add.png")
            'Me.imageList1.Images.SetKeyName(1, "back.png")
            'Me.imageList1.Images.SetKeyName(2, "cancel.png")
            'Me.imageList1.Images.SetKeyName(3, "delete.png")
            'Me.imageList1.Images.SetKeyName(4, "edit.png")
            'Me.imageList1.Images.SetKeyName(5, "i.png")
            'Me.imageList1.Images.SetKeyName(6, "next.png")
            'Me.imageList1.Images.SetKeyName(7, "play.png")
            'Me.imageList1.Images.SetKeyName(8, "save.png")
            'Me.imageList1.Images.SetKeyName(9, "search.png")
            'Me.imageList1.Images.SetKeyName(10, "settings.png")
            '
            'tabCommisionEmployee
            '
            Me.tabCommisionEmployee.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.tabCommisionEmployee.Controls.Add(Me.tabList)
            Me.tabCommisionEmployee.Controls.Add(Me.tabDetail)
            Me.tabCommisionEmployee.Location = New System.Drawing.Point(0, 58)
            Me.tabCommisionEmployee.Multiline = True
            Me.tabCommisionEmployee.Name = "tabCommisionEmployee"
            Me.tabCommisionEmployee.SelectedIndex = 0
            Me.tabCommisionEmployee.Size = New System.Drawing.Size(592, 373)
            Me.tabCommisionEmployee.TabIndex = 0
            '
            'tabList
            '
            Me.tabList.Controls.Add(Me.grdListCommisionEmployee)
            Me.tabList.Location = New System.Drawing.Point(4, 22)
            Me.tabList.Name = "tabList"
            Me.tabList.Size = New System.Drawing.Size(584, 347)
            Me.tabList.TabIndex = 0
            Me.tabList.Text = "Lista"
            '
            'grdListCommisionEmployee
            '
            Me.grdListCommisionEmployee.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.grdListCommisionEmployee.DataMember = ""
            Me.grdListCommisionEmployee.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdListCommisionEmployee.Location = New System.Drawing.Point(3, 3)
            Me.grdListCommisionEmployee.Name = "grdListCommisionEmployee"
            Me.grdListCommisionEmployee.ReadOnly = True
            Me.grdListCommisionEmployee.Size = New System.Drawing.Size(578, 342)
            Me.grdListCommisionEmployee.TabIndex = 0
            Me.grdListCommisionEmployee.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
            '
            'DataGridTableStyle1
            '
            Me.DataGridTableStyle1.DataGrid = Me.grdListCommisionEmployee
            Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3, Me.DataGridTextBoxColumn4, Me.DataGridTextBoxColumn5})
            Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.DataGridTableStyle1.ReadOnly = True
            '
            'DataGridTextBoxColumn1
            '
            Me.DataGridTextBoxColumn1.Format = ""
            Me.DataGridTextBoxColumn1.FormatInfo = Nothing
            Me.DataGridTextBoxColumn1.HeaderText = "ID"
            Me.DataGridTextBoxColumn1.Width = 150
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
            Me.DataGridTextBoxColumn3.HeaderText = "Incentivos"
            Me.DataGridTextBoxColumn3.Width = 150
            '
            'DataGridTextBoxColumn4
            '
            Me.DataGridTextBoxColumn4.Format = ""
            Me.DataGridTextBoxColumn4.FormatInfo = Nothing
            Me.DataGridTextBoxColumn4.HeaderText = "Sub-Producto"
            Me.DataGridTextBoxColumn4.Width = 75
            '
            'DataGridTextBoxColumn5
            '
            Me.DataGridTextBoxColumn5.Format = ""
            Me.DataGridTextBoxColumn5.FormatInfo = Nothing
            Me.DataGridTextBoxColumn5.HeaderText = "Proveedor"
            Me.DataGridTextBoxColumn5.Width = 75
            '
            'tabDetail
            '
            Me.tabDetail.Controls.Add(Me.GroupBox1)
            Me.tabDetail.Location = New System.Drawing.Point(4, 22)
            Me.tabDetail.Name = "tabDetail"
            Me.tabDetail.Size = New System.Drawing.Size(584, 347)
            Me.tabDetail.TabIndex = 1
            Me.tabDetail.Text = "Detalle"
            '
            'GroupBox1
            '
            Me.GroupBox1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.GroupBox1.Controls.Add(Me.chkAllSubProducts)
            Me.GroupBox1.Controls.Add(Me.chkAllSuppliers)
            Me.GroupBox1.Controls.Add(Me.ChkAllEmployees)
            Me.GroupBox1.Controls.Add(Me.cmdSearchSupplier)
            Me.GroupBox1.Controls.Add(Me.cmdSearchEmployee)
            Me.GroupBox1.Controls.Add(Me.txtCommisionPercentage)
            Me.GroupBox1.Controls.Add(Me.lblCommision)
            Me.GroupBox1.Controls.Add(Me.txtEmployeeName)
            Me.GroupBox1.Controls.Add(Me.lblEmployee)
            Me.GroupBox1.Controls.Add(Me.lblSunProducts)
            Me.GroupBox1.Controls.Add(Me.cboListSubProducts)
            Me.GroupBox1.Controls.Add(Me.txtSupplierName)
            Me.GroupBox1.Controls.Add(Me.lblSupplier)
            Me.GroupBox1.Location = New System.Drawing.Point(5, 4)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(464, 235)
            Me.GroupBox1.TabIndex = 0
            Me.GroupBox1.TabStop = False
            '
            'chkAllSubProducts
            '
            Me.chkAllSubProducts.Location = New System.Drawing.Point(103, 150)
            Me.chkAllSubProducts.Name = "chkAllSubProducts"
            Me.chkAllSubProducts.Size = New System.Drawing.Size(320, 24)
            Me.chkAllSubProducts.TabIndex = 6
            Me.chkAllSubProducts.Text = "Todos los Sub Productos"
            '
            'chkAllSuppliers
            '
            Me.chkAllSuppliers.Location = New System.Drawing.Point(103, 86)
            Me.chkAllSuppliers.Name = "chkAllSuppliers"
            Me.chkAllSuppliers.Size = New System.Drawing.Size(320, 24)
            Me.chkAllSuppliers.TabIndex = 3
            Me.chkAllSuppliers.Text = "Todos los Proveedores"
            '
            'ChkAllEmployees
            '
            Me.ChkAllEmployees.Location = New System.Drawing.Point(103, 22)
            Me.ChkAllEmployees.Name = "ChkAllEmployees"
            Me.ChkAllEmployees.Size = New System.Drawing.Size(320, 24)
            Me.ChkAllEmployees.TabIndex = 0
            Me.ChkAllEmployees.Text = "Asignar Incentivos a Todos los Empleados"
            '
            'cmdSearchSupplier
            '
            Me.cmdSearchSupplier.Location = New System.Drawing.Point(429, 114)
            Me.cmdSearchSupplier.Name = "cmdSearchSupplier"
            Me.cmdSearchSupplier.Size = New System.Drawing.Size(24, 23)
            Me.cmdSearchSupplier.TabIndex = 5
            Me.cmdSearchSupplier.Text = "..."
            '
            'cmdSearchEmployee
            '
            Me.cmdSearchEmployee.Location = New System.Drawing.Point(429, 48)
            Me.cmdSearchEmployee.Name = "cmdSearchEmployee"
            Me.cmdSearchEmployee.Size = New System.Drawing.Size(24, 23)
            Me.cmdSearchEmployee.TabIndex = 2
            Me.cmdSearchEmployee.Text = "..."
            '
            'txtCommisionPercentage
            '
            Me.txtCommisionPercentage.Location = New System.Drawing.Point(103, 207)
            Me.txtCommisionPercentage.MaxLength = 50
            Me.txtCommisionPercentage.Name = "txtCommisionPercentage"
            Me.txtCommisionPercentage.Size = New System.Drawing.Size(72, 20)
            Me.txtCommisionPercentage.TabIndex = 8
            '
            'lblCommision
            '
            Me.lblCommision.AutoSize = True
            Me.lblCommision.Location = New System.Drawing.Point(17, 210)
            Me.lblCommision.Name = "lblCommision"
            Me.lblCommision.Size = New System.Drawing.Size(56, 13)
            Me.lblCommision.TabIndex = 15
            Me.lblCommision.Text = "Incentivos"
            '
            'txtEmployeeName
            '
            Me.txtEmployeeName.Enabled = False
            Me.txtEmployeeName.Location = New System.Drawing.Point(103, 50)
            Me.txtEmployeeName.MaxLength = 50
            Me.txtEmployeeName.Name = "txtEmployeeName"
            Me.txtEmployeeName.Size = New System.Drawing.Size(320, 20)
            Me.txtEmployeeName.TabIndex = 1
            '
            'lblEmployee
            '
            Me.lblEmployee.AutoSize = True
            Me.lblEmployee.Location = New System.Drawing.Point(17, 57)
            Me.lblEmployee.Name = "lblEmployee"
            Me.lblEmployee.Size = New System.Drawing.Size(54, 13)
            Me.lblEmployee.TabIndex = 13
            Me.lblEmployee.Text = "Empleado"
            '
            'lblSunProducts
            '
            Me.lblSunProducts.AutoSize = True
            Me.lblSunProducts.Location = New System.Drawing.Point(17, 183)
            Me.lblSunProducts.Name = "lblSunProducts"
            Me.lblSunProducts.Size = New System.Drawing.Size(80, 13)
            Me.lblSunProducts.TabIndex = 11
            Me.lblSunProducts.Text = "Sub- Productos"
            '
            'cboListSubProducts
            '
            Me.cboListSubProducts.Location = New System.Drawing.Point(103, 180)
            Me.cboListSubProducts.Name = "cboListSubProducts"
            Me.cboListSubProducts.Size = New System.Drawing.Size(320, 21)
            Me.cboListSubProducts.TabIndex = 7
            '
            'txtSupplierName
            '
            Me.txtSupplierName.Enabled = False
            Me.txtSupplierName.Location = New System.Drawing.Point(103, 116)
            Me.txtSupplierName.MaxLength = 50
            Me.txtSupplierName.Name = "txtSupplierName"
            Me.txtSupplierName.Size = New System.Drawing.Size(320, 20)
            Me.txtSupplierName.TabIndex = 4
            '
            'lblSupplier
            '
            Me.lblSupplier.AutoSize = True
            Me.lblSupplier.Location = New System.Drawing.Point(17, 119)
            Me.lblSupplier.Name = "lblSupplier"
            Me.lblSupplier.Size = New System.Drawing.Size(56, 13)
            Me.lblSupplier.TabIndex = 5
            Me.lblSupplier.Text = "Proveedor"
            '
            'frmCommisionEmployees
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.ClientSize = New System.Drawing.Size(592, 433)
            Me.Controls.Add(Me.tabCommisionEmployee)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.Name = "frmCommisionEmployees"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.Manual
            Me.Text = "Incentivos Empleados"
            Me.Controls.SetChildIndex(Me.tabCommisionEmployee, 0)
            Me.tabCommisionEmployee.ResumeLayout(False)
            Me.tabList.ResumeLayout(False)
            CType(Me.grdListCommisionEmployee, System.ComponentModel.ISupportInitialize).EndInit()
            Me.tabDetail.ResumeLayout(False)
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

#End Region

#Region "Variables"
        Private mintRowCount As Integer
        Private mintSupplierID As Integer
        Private mintEmployeeID As Integer
        Private mintCommisionID As Integer
        Private mintEmployeeTypeID As Integer

#End Region

        Public Property EmployeeTypeID() As Integer
            Get
                Return mintEmployeeTypeID
            End Get
            Set(ByVal Value As Integer)
                mintEmployeeTypeID = Value
            End Set
        End Property

        Private Sub frmAirports_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)

            Call gTlbSaveToolBarState(Me.Name)

            Me.tabDetail.Enabled = False

            Call ListGrilla()
        End Sub

        Sub ListGrilla()
            Dim objCommisionEmployee As New Commissions.clsCommisionEmployee
            Dim dsCommisionEmployee As New DataSet

            Try
                objCommisionEmployee.UdlFileName = gstrBackOfficeUDLName
                objCommisionEmployee.SubProductID = 0
                objCommisionEmployee.SupplierID = 0
                objCommisionEmployee.EmployeeID = 0
                objCommisionEmployee.EmployeeTypeID = Me.EmployeeTypeID


                dsCommisionEmployee = objCommisionEmployee.List

                mintRowCount = dsCommisionEmployee.Tables(0).Rows.Count - 1

                Me.grdListCommisionEmployee.DataSource = dsCommisionEmployee.Tables(0)
                Me.grdListCommisionEmployee.TableStyles(0).MappingName = dsCommisionEmployee.Tables(0).TableName
                Me.grdListCommisionEmployee.TableStyles(0).GridColumnStyles(0).MappingName = "ID"
                Me.grdListCommisionEmployee.TableStyles(0).GridColumnStyles(1).MappingName = "EmployeeName"
                Me.grdListCommisionEmployee.TableStyles(0).GridColumnStyles(2).MappingName = "Percentage"
                Me.grdListCommisionEmployee.TableStyles(0).GridColumnStyles(3).MappingName = "SubProductName"
                Me.grdListCommisionEmployee.TableStyles(0).GridColumnStyles(4).MappingName = "SupplierName"

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objCommisionEmployee = Nothing
            End Try
        End Sub

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                    Call gFirstitem(Me.grdListCommisionEmployee)
                    Call EditItem()
                Case 1 'Anterior
                    Call gPrevItem(Me.grdListCommisionEmployee)
                    Call EditItem()
                Case 2 'Siguiente
                    Call gNextItem(Me.grdListCommisionEmployee, mintRowCount)
                    Call EditItem()
                Case 3 'Ultimo
                    Call gLastItem(Me.grdListCommisionEmployee, mintRowCount)
                    Call EditItem()
                Case 4 ' Buscar
                    Call Search()
                Case 5 'Nuevo
                    Call NewItem()
                Case 6 'Editar
                    Call EditItem()

                    Call gTlbDeActivateNavigation()

                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)

                    Call gTlbSaveToolBarState(Me.Name)

                    Me.tabDetail.Enabled = True

                    Me.tabCommisionEmployee.SelectedTab = Me.tabDetail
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

                    Me.tabCommisionEmployee.SelectedTab = Me.tabList
                Case 9 'Borrar
                    Call Delete()
                Case 10 'Salir
                    Me.Close()
            End Select
        End Sub

        Private Sub NewItem()
            Call ListSubProducts()

            Me.tabDetail.Enabled = True
            Me.tabCommisionEmployee.SelectedTab = Me.tabDetail

            Me.txtEmployeeName.Text = ""
            Me.txtSupplierName.Text = ""
            Me.txtCommisionPercentage.Text = "0.0000"
            mintCommisionID = 0
            mintSupplierID = 0
            mintEmployeeID = 0
            Me.cboListSubProducts.SelectedIndex = 0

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
            Dim objCommisionEmployee As New Commissions.clsCommisionEmployee

            mintCommisionID = Me.grdListCommisionEmployee.Item(Me.grdListCommisionEmployee.CurrentCell.RowNumber, 0)

            Try
                Call ListSubProducts()

                With objCommisionEmployee
                    .UdlFileName = gstrBackOfficeUDLName
                    .ID = mintCommisionID
                    .Load()
                    mintSupplierID = .SupplierID
                    mintEmployeeID = .EmployeeID
                    Me.txtCommisionPercentage.Text = CType(.Percentage, String)
                    Me.txtCommisionPercentage.Text = Format(CDec(txtCommisionPercentage.Text), "##.0000")
                    Me.cboListSubProducts.SelectedValue = .SubProductID
                End With

                Call LoadEmployee()
                Call LoadSupplier()

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objCommisionEmployee = Nothing
            End Try
        End Sub

        Private Sub SaveItem()
            Dim objCommissionEmploye As New Commissions.clsCommisionEmployee

            If mValidate() = True Then
                Try
                    With objCommissionEmploye
                        .UdlFileName = gstrBackOfficeUDLName
                        .ID = mintCommisionID

                        If Me.ChkAllEmployees.Checked = True Then
                            .EmployeeID = 0
                        Else
                            .EmployeeID = mintEmployeeID
                        End If

                        .EmployeeTypeID = mintEmployeeTypeID

                        If Me.chkAllSuppliers.Checked = True Then
                            .SupplierID = 0
                        Else
                            .SupplierID = mintSupplierID
                        End If

                        If Me.chkAllSubProducts.Checked = True Then
                            .SubProductID = 0
                        Else
                            .SubProductID = Me.cboListSubProducts.SelectedValue
                        End If

                        If Me.chkAllSubProducts.Checked = True Then
                            .DocumentoLog = "Todos los Subproductos"
                        Else
                            .DocumentoLog = cboListSubProducts.Text
                        End If

                        .Percentage = CType(Me.txtCommisionPercentage.Text, Decimal)

                        If .Save(gstrUsuario) = False Then
                            MsgBox("Si ha escogido Sub-producto especifico verifique que este tiene Proveedor asociado", MsgBoxStyle.Critical, "Comisiones")
                        End If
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

                    Me.tabDetail.Enabled = False
                    Me.tabCommisionEmployee.SelectedTab = Me.tabList

                Catch ex As Exception
                    MessageBox.Show(ex.Message, Me.Text)
                Finally
                    objCommissionEmploye = Nothing
                End Try
            End If
        End Sub

        Private Sub Search()

        End Sub

        Private Sub Delete()
            Dim objCommissiom As Commissions.clsCommisionEmployee

            Try
                If Not IsNothing(Me.grdListCommisionEmployee.DataSource) Then
                    If Me.grdListCommisionEmployee.DataSource.Rows.Count > 0 Then
                        objCommissiom = New Commissions.clsCommisionEmployee

                        With objCommissiom
                            .UdlFileName = gstrBackOfficeUDLName
                            .ID = Me.grdListCommisionEmployee.Item(Me.grdListCommisionEmployee.CurrentCell.RowNumber, 0)
                            .DeleteComision(gstrUsuario)
                        End With

                        Call ListGrilla()
                    Else
                        MessageBox.Show("No Hay Registros para Eliminar", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End If
                Else
                    MessageBox.Show("No Hay Registros para Eliminar", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub cmdSearchEmployee_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSearchEmployee.Click
            Dim objFormSerachCustomer As New frmCustomerSearch

            If mintEmployeeTypeID = 1 Then
                objFormSerachCustomer.ThirdPartyTypeID = 4
            ElseIf mintEmployeeTypeID = 2 Then
                objFormSerachCustomer.ThirdPartyTypeID = 3
            End If

            objFormSerachCustomer.LastName = True
            objFormSerachCustomer.ShowDialog()

            If objFormSerachCustomer.OK = True Then
                mintEmployeeID = objFormSerachCustomer.EmployeeID
                Me.txtEmployeeName.Text = objFormSerachCustomer.ThirdPartyName
            Else
                mintEmployeeID = 0
                Me.txtEmployeeName.Text = ""
            End If

            objFormSerachCustomer = Nothing
        End Sub

        Private Sub cmdSearchSupplier_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSearchSupplier.Click
            Dim objFormSerachCustomer As New frmCustomerSearch

            objFormSerachCustomer.SearchName = "Proveedores"
            objFormSerachCustomer.ThirdPartyTypeID = 2
            objFormSerachCustomer.LastName = False

            objFormSerachCustomer.ShowDialog()

            If objFormSerachCustomer.OK = True Then
                mintSupplierID = objFormSerachCustomer.SupplierID
                Me.txtSupplierName.Text = objFormSerachCustomer.ThirdPartyName
            Else
                mintSupplierID = 0
                Me.txtSupplierName.Text = ""
            End If

            objFormSerachCustomer = Nothing
        End Sub

        Private Sub ListSubProducts()
            Dim objListSubProducts As New Products.clsSubProducts
            Dim dsSubProducts As DataSet

            Try
                With objListSubProducts
                    .UdlFileName = gstrBackOfficeUDLName
                    .ProductID = 0
                    .ProductTypeID = 0

                    dsSubProducts = .List
                End With

                Me.cboListSubProducts.DataSource = Nothing
                Me.cboListSubProducts.Items.Clear()

                Me.cboListSubProducts.DataSource = dsSubProducts.Tables(0)
                Me.cboListSubProducts.DisplayMember = "Description"
                Me.cboListSubProducts.ValueMember = "ID"

            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                objListSubProducts = Nothing
            End Try
        End Sub

        Private Sub LoadEmployee()
            Dim objEmployee As New Employees.clsEmployees

            Try
                With objEmployee
                    .UdlFileName = gstrBackOfficeUDLName
                    .ID = mintEmployeeID
                    .Load()

                    Me.txtEmployeeName.Text = .ThirdParty.FirstName & "  " & .ThirdParty.LastName

                End With
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                objEmployee = Nothing
            End Try

        End Sub

        Private Sub LoadSupplier()
            Dim objSupplier As New Suppliers.clsSuppliers

            Try
                With objSupplier
                    .UdlFileName = gstrBackOfficeUDLName
                    .ID = mintSupplierID
                    .Load()

                    Me.txtSupplierName.Text = .ThirdParty.FirstName & Space(2) & .ThirdParty.LastName
                End With
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Rttor!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                objSupplier = Nothing
            End Try
        End Sub

        Private Sub frmCommisionEmployees_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
            Call gTlbRestoreToolBarState(Me.Name)
        End Sub

        Private Sub frmCommisionEmployees_Deactivate(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Deactivate
            Call gTlbActivateNavigation()
            Call gTlbActivatedEdition()
        End Sub

        Private Sub tabCommisionEmployee_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles tabCommisionEmployee.SelectedIndexChanged
            If Me.tabCommisionEmployee.SelectedTab Is Me.tabDetail Then
                If Me.grdListCommisionEmployee.DataSource.Rows.Count > 0 Then
                    Call EditItem()
                End If
            End If
        End Sub

        Private Function mValidate() As Boolean
            mValidate = True

            If Me.txtCommisionPercentage.Text < 0 Then
                MessageBox.Show("Falta digitar el porcentage del incentivo", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If

            If mintSupplierID = 0 And chkAllSuppliers.Checked = False Then
                MessageBox.Show("Falta selecionar el proveedor", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If

            If mintEmployeeID = 0 And ChkAllEmployees.Checked = False Then
                MessageBox.Show("Falta selecionar el empleado", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If
        End Function

        Private Sub ChkAllEmployees_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ChkAllEmployees.CheckedChanged
            If ChkAllEmployees.Checked = True Then
                cmdSearchEmployee.Enabled = False
            Else
                cmdSearchEmployee.Enabled = True
            End If
        End Sub

        Private Sub chkAllSuppliers_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAllSuppliers.CheckedChanged
            If chkAllSuppliers.Checked = True Then
                cmdSearchSupplier.Enabled = False
            Else
                cmdSearchSupplier.Enabled = True
            End If
        End Sub

        Private Sub chkAllSubProducts_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAllSubProducts.CheckedChanged
            If chkAllSubProducts.Checked = True Then
                cboListSubProducts.Enabled = False
            Else
                cboListSubProducts.Enabled = True
            End If
        End Sub

        Private Sub txtCommisionPercentage_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtCommisionPercentage.TextChanged

        End Sub

        Private Sub txtCommisionPercentage_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtCommisionPercentage.LostFocus
            txtCommisionPercentage.Text = Format(CDec(txtCommisionPercentage.Text), "###.0000")
        End Sub
    End Class
End Namespace

