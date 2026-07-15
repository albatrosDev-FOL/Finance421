Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Administration
    Public Class frmProducts
        'Inherits IntegraMenuUserC.IntegraForm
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
        Friend WithEvents tabList As System.Windows.Forms.TabPage
        Friend WithEvents tabDetail As System.Windows.Forms.TabPage
        Friend WithEvents tabProducts As System.Windows.Forms.TabControl
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents grdListProducts As System.Windows.Forms.DataGrid
        Friend WithEvents lblDescription As IntegraMenuUserC.uscLabel
        Friend WithEvents lblValidityDate As IntegraMenuUserC.uscLabel
        Friend WithEvents txtID As System.Windows.Forms.TextBox
        Friend WithEvents txtDescription As System.Windows.Forms.TextBox
        Friend WithEvents dtValidityDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents lblProducType As IntegraMenuUserC.uscLabel
        Friend WithEvents chkInactive As System.Windows.Forms.CheckBox
        Friend WithEvents DataGridBoolColumn1 As System.Windows.Forms.DataGridBoolColumn
        Friend WithEvents cboListProductType As System.Windows.Forms.ComboBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmProducts))
        Me.tabProducts = New System.Windows.Forms.TabControl()
        Me.tabList = New System.Windows.Forms.TabPage()
        Me.grdListProducts = New System.Windows.Forms.DataGrid()
        Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
        Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridBoolColumn1 = New System.Windows.Forms.DataGridBoolColumn()
        Me.tabDetail = New System.Windows.Forms.TabPage()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.cboListProductType = New System.Windows.Forms.ComboBox()
        Me.chkInactive = New System.Windows.Forms.CheckBox()
        Me.lblProducType = New IntegraMenuUserC.uscLabel()
        Me.dtValidityDate = New System.Windows.Forms.DateTimePicker()
        Me.txtDescription = New System.Windows.Forms.TextBox()
        Me.txtID = New System.Windows.Forms.TextBox()
        Me.lblValidityDate = New IntegraMenuUserC.uscLabel()
        Me.lblDescription = New IntegraMenuUserC.uscLabel()
        Me.tabProducts.SuspendLayout
        Me.tabList.SuspendLayout
        CType(Me.grdListProducts,System.ComponentModel.ISupportInitialize).BeginInit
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
        'tabProducts
        '
        Me.tabProducts.Controls.Add(Me.tabList)
        Me.tabProducts.Controls.Add(Me.tabDetail)
        Me.tabProducts.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tabProducts.Location = New System.Drawing.Point(0, 59)
        Me.tabProducts.Multiline = true
        Me.tabProducts.Name = "tabProducts"
        Me.tabProducts.SelectedIndex = 0
        Me.tabProducts.Size = New System.Drawing.Size(768, 937)
        Me.tabProducts.TabIndex = 0
        '
        'tabList
        '
        Me.tabList.Controls.Add(Me.grdListProducts)
        Me.tabList.Location = New System.Drawing.Point(4, 22)
        Me.tabList.Name = "tabList"
        Me.tabList.Size = New System.Drawing.Size(1582, 750)
        Me.tabList.TabIndex = 0
        Me.tabList.Text = "Lista"
        '
        'grdListProducts
        '
        Me.grdListProducts.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom)  _
            Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.grdListProducts.DataMember = ""
        Me.grdListProducts.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.grdListProducts.Location = New System.Drawing.Point(3, 3)
        Me.grdListProducts.Name = "grdListProducts"
        Me.grdListProducts.ReadOnly = true
        Me.grdListProducts.Size = New System.Drawing.Size(1576, 744)
        Me.grdListProducts.TabIndex = 0
        Me.grdListProducts.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
        '
        'DataGridTableStyle1
        '
        Me.DataGridTableStyle1.DataGrid = Me.grdListProducts
        Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3, Me.DataGridBoolColumn1})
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
        Me.DataGridTextBoxColumn2.HeaderText = "Descripción"
        Me.DataGridTextBoxColumn2.Width = 200
        '
        'DataGridTextBoxColumn3
        '
        Me.DataGridTextBoxColumn3.Format = ""
        Me.DataGridTextBoxColumn3.FormatInfo = Nothing
        Me.DataGridTextBoxColumn3.HeaderText = "Vigencia"
        Me.DataGridTextBoxColumn3.Width = 75
        '
        'DataGridBoolColumn1
        '
        Me.DataGridBoolColumn1.HeaderText = "Inactivo"
        Me.DataGridBoolColumn1.Width = 75
        '
        'tabDetail
        '
        Me.tabDetail.Controls.Add(Me.GroupBox1)
        Me.tabDetail.Location = New System.Drawing.Point(4, 22)
        Me.tabDetail.Name = "tabDetail"
        Me.tabDetail.Size = New System.Drawing.Size(760, 911)
        Me.tabDetail.TabIndex = 1
        Me.tabDetail.Text = "Detalle"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.chkInactive)
        Me.GroupBox1.Controls.Add(Me.cboListProductType)
        Me.GroupBox1.Controls.Add(Me.lblProducType)
        Me.GroupBox1.Controls.Add(Me.dtValidityDate)
        Me.GroupBox1.Controls.Add(Me.txtDescription)
        Me.GroupBox1.Controls.Add(Me.txtID)
        Me.GroupBox1.Controls.Add(Me.lblValidityDate)
        Me.GroupBox1.Controls.Add(Me.lblDescription)
        Me.GroupBox1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupBox1.Location = New System.Drawing.Point(0, 0)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(760, 911)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = false
        '
        'cboListProductType
        '
        Me.cboListProductType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboListProductType.Location = New System.Drawing.Point(123, 97)
        Me.cboListProductType.Name = "cboListProductType"
        Me.cboListProductType.Size = New System.Drawing.Size(260, 21)
        Me.cboListProductType.TabIndex = 3
        '
        'chkInactive
        '
        Me.chkInactive.AutoSize = true
        Me.chkInactive.Location = New System.Drawing.Point(388, 101)
        Me.chkInactive.Margin = New System.Windows.Forms.Padding(2)
        Me.chkInactive.Name = "chkInactive"
        Me.chkInactive.Size = New System.Drawing.Size(64, 17)
        Me.chkInactive.TabIndex = 4
        Me.chkInactive.Text = "Inactivo"
        Me.chkInactive.UseVisualStyleBackColor = true
        '
        'lblProducType
        '
        Me.lblProducType.AutoSize = true
        Me.lblProducType.Location = New System.Drawing.Point(21, 101)
        Me.lblProducType.Name = "lblProducType"
        Me.lblProducType.Size = New System.Drawing.Size(89, 13)
        Me.lblProducType.TabIndex = 4
        Me.lblProducType.Text = "Tipo de Producto"
        '
        'dtValidityDate
        '
        Me.dtValidityDate.Location = New System.Drawing.Point(123, 71)
        Me.dtValidityDate.Name = "dtValidityDate"
        Me.dtValidityDate.Size = New System.Drawing.Size(260, 20)
        Me.dtValidityDate.TabIndex = 2
        Me.dtValidityDate.Value = New Date(2004, 3, 29, 0, 0, 0, 0)
        '
        'txtDescription
        '
        Me.txtDescription.Location = New System.Drawing.Point(123, 45)
        Me.txtDescription.Name = "txtDescription"
        Me.txtDescription.Size = New System.Drawing.Size(387, 20)
        Me.txtDescription.TabIndex = 1
        '
        'txtID
        '
        Me.txtID.Enabled = false
        Me.txtID.Location = New System.Drawing.Point(123, 19)
        Me.txtID.Name = "txtID"
        Me.txtID.Size = New System.Drawing.Size(64, 20)
        Me.txtID.TabIndex = 0
        Me.txtID.Visible = false
        '
        'lblValidityDate
        '
        Me.lblValidityDate.AutoSize = true
        Me.lblValidityDate.Location = New System.Drawing.Point(21, 77)
        Me.lblValidityDate.Name = "lblValidityDate"
        Me.lblValidityDate.Size = New System.Drawing.Size(96, 13)
        Me.lblValidityDate.TabIndex = 2
        Me.lblValidityDate.Text = "Fecha de Vigencia"
        '
        'lblDescription
        '
        Me.lblDescription.AutoSize = true
        Me.lblDescription.Location = New System.Drawing.Point(21, 48)
        Me.lblDescription.Name = "lblDescription"
        Me.lblDescription.Size = New System.Drawing.Size(63, 13)
        Me.lblDescription.TabIndex = 1
        Me.lblDescription.Text = "Descripción"
        '
        'frmProducts
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.Controls.Add(Me.tabProducts)
        Me.Name = "frmProducts"
        Me.Size = New System.Drawing.Size(768, 996)
        Me.Controls.SetChildIndex(Me.tabProducts, 0)
        Me.tabProducts.ResumeLayout(false)
        Me.tabList.ResumeLayout(false)
        CType(Me.grdListProducts,System.ComponentModel.ISupportInitialize).EndInit
        Me.tabDetail.ResumeLayout(false)
        Me.GroupBox1.ResumeLayout(false)
        Me.GroupBox1.PerformLayout
        Me.ResumeLayout(false)

End Sub

#End Region
        Private mintRowCount As Integer
        Private alreadyInactive As Boolean = False

        Private Sub frmProducts_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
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
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

            Call gTlbSaveToolBarState(Me.Name)

            Me.tabDetail.Enabled = False

            Call ListProducts()
        End Sub

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                    Call gFirstitem(Me.grdListProducts)
                    Call EditItem()
                Case 1 'Anterior
                    Call gPrevItem(Me.grdListProducts)
                    Call EditItem()
                Case 2 'Siguiente
                    Call gNextItem(Me.grdListProducts, mintRowCount)
                    Call EditItem()
                Case 3 'Ultimo
                    Call gLastItem(Me.grdListProducts, mintRowCount)
                    Call EditItem()
                Case 4 'Buscar
                    Call Search()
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
                    Me.tabProducts.SelectedTab = Me.tabDetail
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
                    Me.tabProducts.SelectedTab = Me.tabList
                Case 9 'Borrar
                    Call DeleteItem()
                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub

        Private Sub ListProducts()
            Dim objListProducts As Products.clsProducts
            Dim dsListProducts As DataSet

            Try
                objListProducts = New Products.clsProducts
                With objListProducts
                    .UdlFileName = gstrBackOfficeUDLName
                    .TravelAgencyBranchID = gintTravelAgencyBranchID
                    .Description = "%"
                    dsListProducts = .ListAll
                End With

                mintRowCount = dsListProducts.Tables(0).Rows.Count - 1

                Me.grdListProducts.DataSource = dsListProducts.Tables(0)
                Me.grdListProducts.TableStyles(0).MappingName = dsListProducts.Tables(0).TableName
                Me.grdListProducts.TableStyles(0).GridColumnStyles(0).MappingName = "ID"
                Me.grdListProducts.TableStyles(0).GridColumnStyles(1).MappingName = "Description"
                Me.grdListProducts.TableStyles(0).GridColumnStyles(2).MappingName = "ValidityDate"
                Me.grdListProducts.TableStyles(0).GridColumnStyles(3).MappingName = "Inactive"
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                objListProducts = Nothing
                dsListProducts = Nothing
            End Try
        End Sub

        Private Sub NewItem()
            Me.tabDetail.Enabled = True
            Me.tabProducts.SelectedTab = Me.tabDetail

            'Call mLoadProductType()
            Call gLoadComboBoxWithBasicTables("ProductTypes", Me.cboListProductType)

            Me.txtID.Text = "0"
            Me.txtDescription.Text = ""
            Me.dtValidityDate.Value = Now
            Me.cboListProductType.SelectedIndex = 0

            Call gTlbDeActivateNavigation()

            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)

            Call gTlbSaveToolBarState(Me.Name)
            Me.chkInactive.Checked = False
        End Sub

        Private Sub EditItem()
            Dim objProduct As Products.clsProducts

            Call gLoadComboBoxWithBasicTables("ProductTypes", Me.cboListProductType)

            Try
                objProduct = New Products.clsProducts
                Me.txtID.Text = CType(Me.grdListProducts.Item(Me.grdListProducts.CurrentCell.RowNumber, 0), String)

                With objProduct
                    .UdlFileName = gstrBackOfficeUDLName
                    .ID = Me.grdListProducts.Item(Me.grdListProducts.CurrentCell.RowNumber, 0)
                    .Load()

                    Me.txtDescription.Text = .Description
                    Me.dtValidityDate.Value = .ValidityDate
                    Me.cboListProductType.SelectedValue = .ProductTypeID
                    Me.chkInactive.Checked = .Inactive
                    alreadyInactive = .Inactive
                End With
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                objProduct = Nothing
            End Try
        End Sub

        Private Sub SaveItem()
            Dim blnConfirmOk As Boolean
            Dim objProduct As Products.clsProducts

            If mValidate() = True Then
                Try
                    objProduct = New Products.clsProducts

                    With objProduct
                        .UdlFileName = gstrBackOfficeUDLName
                        .ID = CType(Me.txtID.Text, Integer)
                        .Description = Me.txtDescription.Text
                        .ValidityDate = CType(Me.dtValidityDate.Value, String)
                        .TravelAgencyBranchID = gintTravelAgencyBranchID
                        .ProductTypeID = Me.cboListProductType.SelectedValue

                        If chkInactive.Checked And Not alreadyInactive Then
                            If .ID = 3 Or .ID = 4 Then
                                MessageBox.Show("Este producto es fijo del sistema y no puede ser inactivado", "Producto Obligatorio", MessageBoxButtons.OK, MessageBoxIcon.Stop)
                                Exit Sub
                            End If
                            blnConfirmOk = MessageBox.Show("¿Esta seguro de inactivar este producto?", "Inactivación Producto - Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                            If blnConfirmOk Then
                                If Not (Me.txtID.Text.ToString = "0") Then
                                    'Dim dsSubProductsDesc As New DataSet
                                    'dsSubProductsDesc = .ListSubProductDescByProduct()
                                    'If dsSubProductsDesc.Tables(0).Rows.Count > 0 Then
                                    '    Dim listSubProductDescByProduct As New frmListSubProductDescByProduct
                                    '    listSubProductDescByProduct.dsListSubProductDescByProduct = dsSubProductsDesc
                                    '    listSubProductDescByProduct.cargarGrilla()
                                    '    listSubProductDescByProduct.Show()
                                    '    Exit Sub
                                    'End If
                                End If
                            Else
                                Exit Sub
                            End If
                        End If

                        .Inactive = chkInactive.Checked

                        .Save(gstrUsuario)
                        If txtID.Text.ToString = 0 Then
                            MessageBox.Show("El Producto se ha creado correctamente", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        Else
                            MessageBox.Show("El Producto se ha modificado correctamente", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        End If

                    End With

                    Call gTlbActivateNavigation()
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

                    Call gTlbSaveToolBarState(Me.Name)

                    Call ListProducts()

                    Me.tabDetail.Enabled = False
                    Me.tabProducts.SelectedTab = Me.tabList
                Catch ex As Exception
                    MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Finally
                    objProduct = Nothing

                    Me.tabProducts.SelectedTab = Me.tabList
                End Try
            End If
        End Sub

        Private Sub Search()

        End Sub

        Private Sub DeleteItem()

        End Sub

        Private Function mValidate() As Boolean
            mValidate = True

            If Len(Me.txtDescription.Text) = 0 Then
                MessageBox.Show("Falta la Descripción del Producto", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                mValidate = False
                Exit Function
            End If

            If Me.dtValidityDate.Value <= Now Then
                MessageBox.Show("La fecha de Vencimiento debe ser mayor a la del día", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                mValidate = False
                Exit Function
            End If

        End Function

        'Private Sub frmProducts_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        '    Call gTlbRestoreToolBarState(Me.Name)
        'End Sub

        'Private Sub frmProducts_Deactivate(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Deactivate
        '    Call gTlbActivateNavigation()
        '    Call gTlbActivatedEdition()
        'End Sub

        Private Sub tabProducts_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles tabProducts.SelectedIndexChanged
            If Me.tabProducts.SelectedTab Is Me.tabDetail Then
                If Me.grdListProducts.DataSource.Rows.Count > 0 Then
                    Call EditItem()
                End If
            End If
        End Sub

        Private Sub mLoadProductType()
            Dim objBasicTables As New BasicTables.clsBasicTable
            Dim dsProductTypes As New DataSet
            Dim dtProductTypes As DataTable
            Dim drRow As DataRow
            Dim dcDataColumn As DataColumn
            Dim intIndex As Integer

            objBasicTables.UdlFileName = gstrBackOfficeUDLName
            objBasicTables.TableName = "ProductTypes"
            objBasicTables.Name = ""

            dsProductTypes = objBasicTables.List

            objBasicTables = Nothing

            dtProductTypes = New DataTable("ProductTypes")
            dcDataColumn = New DataColumn("ID", System.Type.GetType("System.Int32"))
            dcDataColumn.ReadOnly = False
            dtProductTypes.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("Name", System.Type.GetType("System.String"))
            dcDataColumn.ReadOnly = False
            dtProductTypes.Columns.Add(dcDataColumn)

            dcDataColumn = Nothing

            For intIndex = 0 To 4
                drRow = dtProductTypes.NewRow
                drRow("ID") = dsProductTypes.Tables(0).Rows(intIndex).Item(0)
                drRow("Name") = dsProductTypes.Tables(0).Rows(intIndex).Item(1)

                dtProductTypes.Rows.Add(drRow)
            Next

            Me.cboListProductType.DataSource = Nothing
            Me.cboListProductType.Items.Clear()


            Me.cboListProductType.DataSource = dtProductTypes
            Me.cboListProductType.DisplayMember = "Name"
            Me.cboListProductType.ValueMember = "ID"
        End Sub



    End Class

End Namespace
