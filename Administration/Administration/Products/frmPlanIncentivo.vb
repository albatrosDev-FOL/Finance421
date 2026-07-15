Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Administration
    Public Class frmPlanIncentivo
        Inherits IntegraMenuUserC.ucIntegraBase
		Public Event Desechar(ByVal TagID As Integer)

#Region " Código generado por el Diseñador de Windows Forms "

        Public Sub New()
            MyBase.New()

            'El Diseñador de Windows Forms requiere esta llamada.
            InitializeComponent()

            'Agregar cualquier inicialización después de la llamada a InitializeComponent()

        End Sub

        'Form reemplaza a Dispose para limpiar la lista de componentes.
        Protected Overloads Overrides Sub Dispose(ByVal disposing As Boolean)
            If disposing Then
                If Not (components Is Nothing) Then
                    components.Dispose()
                End If
            End If
            MyBase.Dispose(disposing)
        End Sub

        'Requerido por el Diseñador de Windows Forms
        Private components As System.ComponentModel.IContainer

        'NOTA: el Diseñador de Windows Forms requiere el siguiente procedimiento
        'Puede modificarse utilizando el Diseñador de Windows Forms. 
        'No lo modifique con el editor de código.
        Friend WithEvents TabListStockSpecial As System.Windows.Forms.TabPage
        Friend WithEvents TabDetailStockSpecial As System.Windows.Forms.TabPage
        Friend WithEvents grdListStockSpecial As System.Windows.Forms.DataGrid
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents TabSpecialStock As System.Windows.Forms.TabControl
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents LblSupplier As IntegraMenuUserC.uscLabel
        Friend WithEvents cboPlanes As System.Windows.Forms.ComboBox
        Friend WithEvents cmdDerecha As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdIzquierda As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents grdIzquierda As System.Windows.Forms.DataGrid
        Friend WithEvents grdDerecha As System.Windows.Forms.DataGrid
        Friend WithEvents DataGridTableStyle2 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn4 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTableStyle3 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn5 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn6 As System.Windows.Forms.DataGridTextBoxColumn
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmPlanIncentivo))
        Me.TabSpecialStock = New System.Windows.Forms.TabControl()
        Me.TabListStockSpecial = New System.Windows.Forms.TabPage()
        Me.grdListStockSpecial = New System.Windows.Forms.DataGrid()
        Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
        Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.TabDetailStockSpecial = New System.Windows.Forms.TabPage()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.grdDerecha = New System.Windows.Forms.DataGrid()
        Me.DataGridTableStyle3 = New System.Windows.Forms.DataGridTableStyle()
        Me.DataGridTextBoxColumn5 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn6 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.grdIzquierda = New System.Windows.Forms.DataGrid()
        Me.DataGridTableStyle2 = New System.Windows.Forms.DataGridTableStyle()
        Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.cmdIzquierda = New IntegraMenuUserC.uscIntegraBoton()
        Me.cmdDerecha = New IntegraMenuUserC.uscIntegraBoton()
        Me.cboPlanes = New System.Windows.Forms.ComboBox()
        Me.LblSupplier = New IntegraMenuUserC.uscLabel()
        Me.TabSpecialStock.SuspendLayout
        Me.TabListStockSpecial.SuspendLayout
        CType(Me.grdListStockSpecial,System.ComponentModel.ISupportInitialize).BeginInit
        Me.TabDetailStockSpecial.SuspendLayout
        Me.GroupBox1.SuspendLayout
        CType(Me.grdDerecha,System.ComponentModel.ISupportInitialize).BeginInit
        CType(Me.grdIzquierda,System.ComponentModel.ISupportInitialize).BeginInit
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
        'TabSpecialStock
        '
        Me.TabSpecialStock.Controls.Add(Me.TabListStockSpecial)
        Me.TabSpecialStock.Controls.Add(Me.TabDetailStockSpecial)
        Me.TabSpecialStock.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TabSpecialStock.Location = New System.Drawing.Point(0, 59)
        Me.TabSpecialStock.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.TabSpecialStock.Name = "TabSpecialStock"
        Me.TabSpecialStock.SelectedIndex = 0
        Me.TabSpecialStock.Size = New System.Drawing.Size(4097, 1933)
        Me.TabSpecialStock.TabIndex = 0
        '
        'TabListStockSpecial
        '
        Me.TabListStockSpecial.Controls.Add(Me.grdListStockSpecial)
        Me.TabListStockSpecial.Location = New System.Drawing.Point(8, 40)
        Me.TabListStockSpecial.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.TabListStockSpecial.Name = "TabListStockSpecial"
        Me.TabListStockSpecial.Size = New System.Drawing.Size(4081, 1885)
        Me.TabListStockSpecial.TabIndex = 0
        Me.TabListStockSpecial.Text = "Lista"
        '
        'grdListStockSpecial
        '
        Me.grdListStockSpecial.DataMember = ""
        Me.grdListStockSpecial.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grdListStockSpecial.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.grdListStockSpecial.Location = New System.Drawing.Point(0, 0)
        Me.grdListStockSpecial.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.grdListStockSpecial.Name = "grdListStockSpecial"
        Me.grdListStockSpecial.ReadOnly = true
        Me.grdListStockSpecial.Size = New System.Drawing.Size(4081, 1885)
        Me.grdListStockSpecial.TabIndex = 0
        Me.grdListStockSpecial.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
        '
        'DataGridTableStyle1
        '
        Me.DataGridTableStyle1.DataGrid = Me.grdListStockSpecial
        Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2})
        Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
        '
        'DataGridTextBoxColumn1
        '
        Me.DataGridTextBoxColumn1.Format = ""
        Me.DataGridTextBoxColumn1.FormatInfo = Nothing
        Me.DataGridTextBoxColumn1.HeaderText = "Plan"
        Me.DataGridTextBoxColumn1.NullText = ""
        Me.DataGridTextBoxColumn1.Width = 250
        '
        'DataGridTextBoxColumn2
        '
        Me.DataGridTextBoxColumn2.Format = ""
        Me.DataGridTextBoxColumn2.FormatInfo = Nothing
        Me.DataGridTextBoxColumn2.HeaderText = "id"
        Me.DataGridTextBoxColumn2.NullText = ""
        Me.DataGridTextBoxColumn2.Width = 0
        '
        'TabDetailStockSpecial
        '
        Me.TabDetailStockSpecial.Controls.Add(Me.GroupBox1)
        Me.TabDetailStockSpecial.Location = New System.Drawing.Point(8, 40)
        Me.TabDetailStockSpecial.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.TabDetailStockSpecial.Name = "TabDetailStockSpecial"
        Me.TabDetailStockSpecial.Size = New System.Drawing.Size(4081, 1885)
        Me.TabDetailStockSpecial.TabIndex = 1
        Me.TabDetailStockSpecial.Text = "Detalle"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.grdDerecha)
        Me.GroupBox1.Controls.Add(Me.grdIzquierda)
        Me.GroupBox1.Controls.Add(Me.cmdIzquierda)
        Me.GroupBox1.Controls.Add(Me.cmdDerecha)
        Me.GroupBox1.Controls.Add(Me.cboPlanes)
        Me.GroupBox1.Controls.Add(Me.LblSupplier)
        Me.GroupBox1.Location = New System.Drawing.Point(7, 4)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.GroupBox1.Size = New System.Drawing.Size(1213, 710)
        Me.GroupBox1.TabIndex = 20
        Me.GroupBox1.TabStop = false
        '
        'grdDerecha
        '
        Me.grdDerecha.CaptionText = "Incentivos Seleccionados"
        Me.grdDerecha.DataMember = ""
        Me.grdDerecha.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.grdDerecha.Location = New System.Drawing.Point(641, 128)
        Me.grdDerecha.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.grdDerecha.Name = "grdDerecha"
        Me.grdDerecha.Size = New System.Drawing.Size(537, 560)
        Me.grdDerecha.TabIndex = 40
        Me.grdDerecha.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle3})
        '
        'DataGridTableStyle3
        '
        Me.DataGridTableStyle3.DataGrid = Me.grdDerecha
        Me.DataGridTableStyle3.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn5, Me.DataGridTextBoxColumn6})
        Me.DataGridTableStyle3.HeaderForeColor = System.Drawing.SystemColors.ControlText
        '
        'DataGridTextBoxColumn5
        '
        Me.DataGridTextBoxColumn5.Format = ""
        Me.DataGridTextBoxColumn5.FormatInfo = Nothing
        Me.DataGridTextBoxColumn5.HeaderText = "Incentivo"
        Me.DataGridTextBoxColumn5.Width = 200
        '
        'DataGridTextBoxColumn6
        '
        Me.DataGridTextBoxColumn6.Format = ""
        Me.DataGridTextBoxColumn6.FormatInfo = Nothing
        Me.DataGridTextBoxColumn6.HeaderText = "Id"
        Me.DataGridTextBoxColumn6.Width = 0
        '
        'grdIzquierda
        '
        Me.grdIzquierda.CaptionText = "Incentivos Disponibles"
        Me.grdIzquierda.DataMember = ""
        Me.grdIzquierda.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.grdIzquierda.Location = New System.Drawing.Point(35, 128)
        Me.grdIzquierda.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.grdIzquierda.Name = "grdIzquierda"
        Me.grdIzquierda.Size = New System.Drawing.Size(520, 560)
        Me.grdIzquierda.TabIndex = 39
        Me.grdIzquierda.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle2})
        '
        'DataGridTableStyle2
        '
        Me.DataGridTableStyle2.DataGrid = Me.grdIzquierda
        Me.DataGridTableStyle2.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn3, Me.DataGridTextBoxColumn4})
        Me.DataGridTableStyle2.HeaderForeColor = System.Drawing.SystemColors.ControlText
        '
        'DataGridTextBoxColumn3
        '
        Me.DataGridTextBoxColumn3.Format = ""
        Me.DataGridTextBoxColumn3.FormatInfo = Nothing
        Me.DataGridTextBoxColumn3.HeaderText = "Incentivos "
        Me.DataGridTextBoxColumn3.Width = 200
        '
        'DataGridTextBoxColumn4
        '
        Me.DataGridTextBoxColumn4.Format = ""
        Me.DataGridTextBoxColumn4.FormatInfo = Nothing
        Me.DataGridTextBoxColumn4.HeaderText = "id"
        Me.DataGridTextBoxColumn4.Width = 0
        '
        'cmdIzquierda
        '
        Me.cmdIzquierda.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.cmdIzquierda.Location = New System.Drawing.Point(572, 394)
        Me.cmdIzquierda.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.cmdIzquierda.Name = "cmdIzquierda"
        Me.cmdIzquierda.Size = New System.Drawing.Size(52, 46)
        Me.cmdIzquierda.TabIndex = 36
        Me.cmdIzquierda.Text = "<"
        '
        'cmdDerecha
        '
        Me.cmdDerecha.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.cmdDerecha.Location = New System.Drawing.Point(572, 336)
        Me.cmdDerecha.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.cmdDerecha.Name = "cmdDerecha"
        Me.cmdDerecha.Size = New System.Drawing.Size(52, 46)
        Me.cmdDerecha.TabIndex = 35
        Me.cmdDerecha.Text = ">"
        '
        'cboPlanes
        '
        Me.cboPlanes.DropDownWidth = 500
        Me.cboPlanes.Location = New System.Drawing.Point(156, 48)
        Me.cboPlanes.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.cboPlanes.Name = "cboPlanes"
        Me.cboPlanes.Size = New System.Drawing.Size(1018, 34)
        Me.cboPlanes.TabIndex = 32
        '
        'LblSupplier
        '
        Me.LblSupplier.AutoSize = true
        Me.LblSupplier.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.LblSupplier.Location = New System.Drawing.Point(35, 48)
        Me.LblSupplier.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.LblSupplier.Name = "LblSupplier"
        Me.LblSupplier.Size = New System.Drawing.Size(79, 26)
        Me.LblSupplier.TabIndex = 21
        Me.LblSupplier.Text = "Planes"
        '
        'frmPlanIncentivo
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(13!, 26!)
        Me.Controls.Add(Me.TabSpecialStock)
        Me.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.Name = "frmPlanIncentivo"
        Me.Size = New System.Drawing.Size(4097, 1992)
        Me.Controls.SetChildIndex(Me.TabSpecialStock, 0)
        Me.TabSpecialStock.ResumeLayout(false)
        Me.TabListStockSpecial.ResumeLayout(false)
        CType(Me.grdListStockSpecial,System.ComponentModel.ISupportInitialize).EndInit
        Me.TabDetailStockSpecial.ResumeLayout(false)
        Me.GroupBox1.ResumeLayout(false)
        Me.GroupBox1.PerformLayout
        CType(Me.grdDerecha,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.grdIzquierda,System.ComponentModel.ISupportInitialize).EndInit
        Me.ResumeLayout(false)

End Sub

#End Region

        Private frmPrim As frmMain
        Private objParameters As Collection
        Private mintRowCount As Integer
        Private dsPlan As DataSet
        Private dsPlanDetail As DataSet
        Private dsPlanDetailOriginal As DataSet
        Private mintID As Integer
        Private blnNuevo As Boolean

        Private Sub frmPlanIncentivo_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load

            'frmPrim = Me.ParentForm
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
            Me.TabDetailStockSpecial.Enabled = False
            Call ListGrilla()

        End Sub

        Private Sub ListGrilla()

            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.SPName = "sp_ListPlanIncentivo"

            objParameters = New Collection
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

            AddParameter("@intConSin", DbType.Int32, 1, ParameterDirection.Input)

            If objDatabase.ExecuteSP(objParameters) Then

                dsPlan = objDatabase.Dataset
                Me.grdListStockSpecial.DataSource = dsPlan.Tables(0)
                Me.grdListStockSpecial.TableStyles(0).MappingName = dsPlan.Tables(0).TableName
                Me.grdListStockSpecial.TableStyles(0).GridColumnStyles(0).MappingName = "Description"
                Me.grdListStockSpecial.TableStyles(0).GridColumnStyles(1).MappingName = "PlanId"
                mintRowCount = dsPlan.Tables(0).Rows.Count

            Else

                MessageBox.Show("Error al guardar", _
                   "Finance", MessageBoxButtons.OK, MessageBoxIcon.Warning)

            End If

        End Sub

        Private Sub CargaCombo(ByVal tipo As Integer)

            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.SPName = "sp_ListPlanIncentivo"

            objParameters = New Collection
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

            AddParameter("@intConSin", DbType.Int32, tipo, ParameterDirection.Input)

            Dim dsPlano As New DataSet

            If objDatabase.ExecuteSP(objParameters) Then

                dsPlano = objDatabase.Dataset
                Me.cboPlanes.DataSource = dsPlano.Tables(0)
                Me.cboPlanes.DisplayMember = "Description"
                Me.cboPlanes.ValueMember = "PlanId"


            Else

                MessageBox.Show("Error al guardar", _
                  "Finance", MessageBoxButtons.OK, MessageBoxIcon.Warning)

            End If

        End Sub

        Private Sub TabSpecialStock_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles TabSpecialStock.SelectedIndexChanged

            If Me.blnNuevo = False Then ' no se ejecuta cuando es nuevo

                If Me.TabSpecialStock.SelectedTab.Name = "TabDetailStockSpecial" And _
                    Me.grdListStockSpecial.VisibleRowCount > 0 Then

                    Dim intID As Integer
                    Me.CargaCombo(1)

                    Dim objDatabase As New DataBaseCompV2.clsDbOperation
                    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                    objDatabase.SPName = "sp_GetPlanIncentivo"

                    objParameters = New Collection
                    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

                    intID = Me.grdListStockSpecial.Item(Me.grdListStockSpecial.CurrentCell.RowNumber, 1)
                    AddParameter("@intPlanId", DbType.Int32, intID, ParameterDirection.Input)

                    If objDatabase.ExecuteSP(objParameters) Then

                        dsPlanDetail = objDatabase.Dataset
                        dsPlanDetailOriginal = dsPlanDetail.Copy

                        Me.cboPlanes.SelectedValue = dsPlanDetail.Tables(0).Rows(0).Item("PlanId")

                        Me.grdIzquierda.DataSource = dsPlanDetail.Tables(1)
                        Me.grdIzquierda.TableStyles(0).MappingName = dsPlanDetail.Tables(1).TableName
                        Me.grdIzquierda.TableStyles(0).GridColumnStyles(0).MappingName = "Description"
                        Me.grdIzquierda.TableStyles(0).GridColumnStyles(1).MappingName = "IncentivoId"

                        Me.grdDerecha.DataSource = dsPlanDetail.Tables(2)
                        Me.grdDerecha.TableStyles(0).MappingName = dsPlanDetail.Tables(2).TableName
                        Me.grdDerecha.TableStyles(0).GridColumnStyles(0).MappingName = "Description"
                        Me.grdDerecha.TableStyles(0).GridColumnStyles(1).MappingName = "IncentivoId"

                    Else

                        MessageBox.Show("Error al guardar", _
                           "Finance", MessageBoxButtons.OK, MessageBoxIcon.Warning)

                    End If
                End If
            End If

        End Sub

        Private Sub EditItem()

            If Me.grdListStockSpecial.VisibleRowCount > 0 Then

                Me.TabDetailStockSpecial.Enabled = True
                Me.TabSpecialStock.SelectedTab = Me.TabDetailStockSpecial
                'Me.TabSpecialStock.SelectedTab.Name = "TabDetailStockSpecial"

                Call gTlbDeActivateNavigation()
                Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
                Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                Call gTlbSaveToolBarState(Me.Name)

                Me.cboPlanes.Enabled = False
                Me.cmdDerecha.Enabled = True
                Me.cmdIzquierda.Enabled = True
                Me.grdIzquierda.Focus()

            End If

        End Sub

        Private Sub NewItem()

            Me.blnNuevo = True

            Call gTlbDeActivateNavigation()
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            Call gTlbSaveToolBarState(Me.Name)

            Me.CargaCombo(0)

            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.SPName = "sp_GetPlanIncentivo"

            objParameters = New Collection
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

            AddParameter("@intPlanId", DbType.Int32, 0, ParameterDirection.Input)

            If objDatabase.ExecuteSP(objParameters) Then

                dsPlanDetail = objDatabase.Dataset
                dsPlanDetailOriginal = dsPlanDetail.Copy

                Me.grdIzquierda.DataSource = dsPlanDetail.Tables(1)
                Me.grdIzquierda.TableStyles(0).MappingName = dsPlanDetail.Tables(1).TableName
                Me.grdIzquierda.TableStyles(0).GridColumnStyles(0).MappingName = "Description"
                Me.grdIzquierda.TableStyles(0).GridColumnStyles(1).MappingName = "IncentivoId"

                Me.grdDerecha.DataSource = dsPlanDetail.Tables(2)
                Me.grdDerecha.TableStyles(0).MappingName = dsPlanDetail.Tables(2).TableName
                Me.grdDerecha.TableStyles(0).GridColumnStyles(0).MappingName = "Description"
                Me.grdDerecha.TableStyles(0).GridColumnStyles(1).MappingName = "IncentivoId"

            Else

                MessageBox.Show("Error al guardar", _
                    "Finance", MessageBoxButtons.OK, MessageBoxIcon.Warning)

            End If


            Me.TabDetailStockSpecial.Enabled = True
            Me.TabSpecialStock.SelectedTab = Me.TabDetailStockSpecial
            Me.blnNuevo = False
            Me.cboPlanes.Enabled = True
            Me.cmdDerecha.Enabled = True
            Me.cmdIzquierda.Enabled = True
            Me.cboPlanes.Focus()

        End Sub

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                    Call gFirstitem(Me.grdListStockSpecial)
                Case 1 'Anterior
                    Call gPrevItem(Me.grdListStockSpecial)
                Case 2 'Siguiente
                    Call gNextItem(Me.grdListStockSpecial, mintRowCount)
                Case 3 'Ultimo
                    Call gLastItem(Me.grdListStockSpecial, mintRowCount)

                Case 4 ' Buscar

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
                    'Me.TabDetailStockSpecial.Enabled = True
                    'Me.TabSpecialStock.SelectedTab = Me.TabDetailStockSpecial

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
                    Me.TabDetailStockSpecial.Enabled = False
                    Me.TabSpecialStock.SelectedTab = Me.TabListStockSpecial

                Case 9 'Borrar
                    Call DeleteItem()
                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub

        Private Sub cmdDerecha_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdDerecha.Click

            If dsPlanDetail.Tables(1).Rows.Count = 0 Then

                MessageBox.Show("No existe incentivo", _
                    "Finance", MessageBoxButtons.OK, MessageBoxIcon.Warning)

            Else

                Try

                    Dim workRow() As DataRow

                    workRow = dsPlanDetail.Tables(1).Select("IncentivoId='" & _
                       Me.grdIzquierda.Item(Me.grdIzquierda.CurrentCell.RowNumber, 1) & _
                       "'")

                    Dim drAplicado As DataRow
                    drAplicado = dsPlanDetail.Tables(2).NewRow()
                    drAplicado.Item("Description") = workRow(0).Item("Description")
                    drAplicado.Item("IncentivoId") = workRow(0).Item("IncentivoId")
                    dsPlanDetail.Tables(2).Rows.Add(drAplicado)

                    workRow(0).Delete()

                Catch ex As Exception

                End Try

            End If

        End Sub

        Private Sub cmdIzquierda_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdIzquierda.Click

            If dsPlanDetail.Tables(2).Rows.Count = 0 Then

                MessageBox.Show("No existe incentivo", _
                    "Finance", MessageBoxButtons.OK, MessageBoxIcon.Warning)

            Else

                Try

                    Dim workRow() As DataRow

                    workRow = dsPlanDetail.Tables(2).Select("IncentivoId='" & _
                       Me.grdDerecha.Item(Me.grdDerecha.CurrentCell.RowNumber, 1) & _
                       "'")

                    Dim drAplicado As DataRow
                    drAplicado = dsPlanDetail.Tables(1).NewRow()
                    drAplicado.Item("Description") = workRow(0).Item("Description")
                    drAplicado.Item("IncentivoId") = workRow(0).Item("IncentivoId")
                    dsPlanDetail.Tables(1).Rows.Add(drAplicado)
                    workRow(0).Delete()

                Catch ex As Exception

                End Try

            End If

        End Sub

        Private Sub SaveItem()

            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.SPName = "sp_DeletePlanIncentivo"

            objParameters = New Collection
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

            AddParameter("@intPlanId", DbType.Int32, Me.cboPlanes.SelectedValue, ParameterDirection.Input)

            If objDatabase.ExecuteSP(objParameters) Then
                ''''''''''''''''''''
                ''Dim objAuditoria As LogAuditoria.clsLog
                ''objAuditoria = New LogAuditoria.clsLog
                ''objAuditoria.DocumentValue = Me.cboPlanes.Text
                ''objAuditoria.TypeCode = 212
                ''objAuditoria.User = gstrUsuario
                ''objAuditoria.UdlFileName = gstrBackOfficeUDLName
                ''objAuditoria.Save()
                ''objAuditoria = Nothing

                ''''''''''''''''''
            Else
                MessageBox.Show("Error al guardar", _
                   "Finance", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If


            Dim row As DataRow
            For Each row In dsPlanDetail.Tables(2).Rows

                If Not row.RowState = DataRowState.Deleted Then

                    Dim objDatabase1 As New DataBaseCompV2.clsDbOperation
                    objDatabase1.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                    objDatabase1.SPName = "sp_SavePlanIncentivo"

                    objParameters = New Collection
                    objDatabase1.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

                    AddParameter("@intPlanId", DbType.Int32, Me.cboPlanes.SelectedValue, ParameterDirection.Input)
                    AddParameter("@intIncentivoId", DbType.Int32, row.Item("IncentivoId"), ParameterDirection.Input)

                    If objDatabase1.ExecuteSP(objParameters) Then

                        ''''''''''''''''''''
                        ''Dim objAuditoria As LogAuditoria.clsLog
                        ''objAuditoria = New LogAuditoria.clsLog
                        ''objAuditoria.DocumentValue = Me.cboPlanes.Text & " - " & CStr(row.Item("description"))
                        ''objAuditoria.TypeCode = 211
                        ''objAuditoria.User = gstrUsuario
                        ''objAuditoria.UdlFileName = gstrBackOfficeUDLName
                        ''objAuditoria.Save()
                        ''objAuditoria = Nothing

                        ''''''''''''''''''


                    Else
                        MessageBox.Show("Error al guardar", _
                            "Finance", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    End If

                End If

            Next


            Dim objAuditoria As LogAuditoria.clsLog
            objAuditoria = New LogAuditoria.clsLog
            objAuditoria.User = gstrUsuario
            objAuditoria.UdlFileName = gstrBackOfficeUDLName
            objAuditoria.TypeCode = 212

            Dim RowExist As DataRow()
            For Each row In dsPlanDetailOriginal.Tables(2).Rows

                RowExist = dsPlanDetail.Tables(2).Select("IncentivoId=" & row("IncentivoId"))
                If RowExist.Length = 0 Then
                    objAuditoria.DocumentValue = Me.cboPlanes.Text & " - " & CStr(row.Item("description"))
                    objAuditoria.Save()
                End If
            Next

            objAuditoria.TypeCode = 211
            For Each row In dsPlanDetail.Tables(2).Rows
                If row.RowState <> DataRowState.Deleted Then
                    RowExist = dsPlanDetailOriginal.Tables(2).Select("IncentivoId=" & row("IncentivoId"))
                    If RowExist.Length = 0 Then
                        objAuditoria.DocumentValue = Me.cboPlanes.Text & " - " & CStr(row.Item("description"))
                        objAuditoria.Save()
                    End If
                End If
            Next


            Me.TabDetailStockSpecial.Enabled = False
            Me.TabSpecialStock.SelectedTab = Me.TabListStockSpecial
            Me.cboPlanes.Enabled = False
            Me.cmdDerecha.Enabled = False
            Me.cmdIzquierda.Enabled = False

            Call gTlbDeActivateNavigation()
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            Call gTlbSaveToolBarState(Me.Name)

            Me.ListGrilla()

        End Sub

        Private Sub DeleteItem()

            If Me.grdListStockSpecial.VisibleRowCount > 0 Then

                Dim intID As Integer
                intID = Me.grdListStockSpecial.Item(Me.grdListStockSpecial.CurrentCell.RowNumber, 1)

                Dim objDatabase As New DataBaseCompV2.clsDbOperation
                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objDatabase.SPName = "sp_DeletePlanIncentivo"

                objParameters = New Collection
                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

                AddParameter("@intPlanId", DbType.Int32, intID, ParameterDirection.Input)

                If objDatabase.ExecuteSP(objParameters) Then

                    'Dim workRow() As DataRow
                    'workRow = dsPlan.Tables(0).Select("PlanId='" & intID & "'")
                    'workRow(0).Delete()

                    Me.ListGrilla()

                Else

                    Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
                        " " + objDatabase.ErrorDescription)

                End If

            End If

        End Sub

        'Private Sub frmPlanIncentivo_Deactivate(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Deactivate
        '    Call gTlbActivateNavigation()
        '    Call gTlbActivatedEdition()
        'End Sub

        Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
            Dim oParam = New SqlClient.SqlParameter

            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)

        End Function

        'Private Sub frmStockSpecial_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        '    Call gTlbRestoreToolBarState(Me.Name)
        'End Sub

    End Class

End Namespace
