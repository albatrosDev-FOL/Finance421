Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Administration
    Public Class frmCodigoDANE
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
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents grdListCities As System.Windows.Forms.DataGrid
        Friend WithEvents tabCities As System.Windows.Forms.TabControl
        Friend WithEvents tabListCities As System.Windows.Forms.TabPage
        Friend WithEvents tabDetailsCity As System.Windows.Forms.TabPage
        Friend WithEvents DataGridTextBoxColumn4 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents txtCodIATA As System.Windows.Forms.TextBox
        Friend WithEvents txtCodDANE As System.Windows.Forms.TextBox
        Friend WithEvents txtMcpio As System.Windows.Forms.TextBox
        Friend WithEvents txtDepto As System.Windows.Forms.TextBox
        Friend WithEvents lblCodIATA As IntegraMenuUserC.uscLabel

        Friend WithEvents lblCodDANE As IntegraMenuUserC.uscLabel

        Friend WithEvents lblMunicipio As IntegraMenuUserC.uscLabel

        Friend WithEvents lblDepartamento As IntegraMenuUserC.uscLabel

        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmCodigoDANE))
        Me.tabCities = New System.Windows.Forms.TabControl()
        Me.tabListCities = New System.Windows.Forms.TabPage()
        Me.grdListCities = New System.Windows.Forms.DataGrid()
        Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
        Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.tabDetailsCity = New System.Windows.Forms.TabPage()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.txtCodIATA = New System.Windows.Forms.TextBox()
        Me.txtCodDANE = New System.Windows.Forms.TextBox()
        Me.txtMcpio = New System.Windows.Forms.TextBox()
        Me.txtDepto = New System.Windows.Forms.TextBox()
        Me.lblCodIATA = New IntegraMenuUserC.uscLabel()
        Me.lblCodDANE = New IntegraMenuUserC.uscLabel()
        Me.lblMunicipio = New IntegraMenuUserC.uscLabel()
        Me.lblDepartamento = New IntegraMenuUserC.uscLabel()
        Me.tabCities.SuspendLayout
        Me.tabListCities.SuspendLayout
        CType(Me.grdListCities,System.ComponentModel.ISupportInitialize).BeginInit
        Me.tabDetailsCity.SuspendLayout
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
        'tabCities
        '
        Me.tabCities.Controls.Add(Me.tabListCities)
        Me.tabCities.Controls.Add(Me.tabDetailsCity)
        Me.tabCities.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tabCities.Location = New System.Drawing.Point(0, 59)
        Me.tabCities.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.tabCities.Multiline = true
        Me.tabCities.Name = "tabCities"
        Me.tabCities.SelectedIndex = 0
        Me.tabCities.Size = New System.Drawing.Size(1891, 937)
        Me.tabCities.TabIndex = 0
        '
        'tabListCities
        '
        Me.tabListCities.Controls.Add(Me.grdListCities)
        Me.tabListCities.Location = New System.Drawing.Point(8, 40)
        Me.tabListCities.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.tabListCities.Name = "tabListCities"
        Me.tabListCities.Size = New System.Drawing.Size(1875, 889)
        Me.tabListCities.TabIndex = 0
        Me.tabListCities.Text = "Lista"
        '
        'grdListCities
        '
        Me.grdListCities.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom)  _
            Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.grdListCities.DataMember = ""
        Me.grdListCities.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.grdListCities.Location = New System.Drawing.Point(7, 6)
        Me.grdListCities.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.grdListCities.Name = "grdListCities"
        Me.grdListCities.ReadOnly = true
        Me.grdListCities.Size = New System.Drawing.Size(2318, 875)
        Me.grdListCities.TabIndex = 0
        Me.grdListCities.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
        '
        'DataGridTableStyle1
        '
        Me.DataGridTableStyle1.DataGrid = Me.grdListCities
        Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3, Me.DataGridTextBoxColumn4})
        Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.DataGridTableStyle1.ReadOnly = true
        '
        'DataGridTextBoxColumn1
        '
        Me.DataGridTextBoxColumn1.Format = ""
        Me.DataGridTextBoxColumn1.FormatInfo = Nothing
        Me.DataGridTextBoxColumn1.HeaderText = "Departamento"
        Me.DataGridTextBoxColumn1.Width = 75
        '
        'DataGridTextBoxColumn2
        '
        Me.DataGridTextBoxColumn2.Format = ""
        Me.DataGridTextBoxColumn2.FormatInfo = Nothing
        Me.DataGridTextBoxColumn2.HeaderText = "Municipio"
        Me.DataGridTextBoxColumn2.Width = 150
        '
        'DataGridTextBoxColumn3
        '
        Me.DataGridTextBoxColumn3.Format = ""
        Me.DataGridTextBoxColumn3.FormatInfo = Nothing
        Me.DataGridTextBoxColumn3.HeaderText = "Código DANE"
        Me.DataGridTextBoxColumn3.Width = 75
        '
        'DataGridTextBoxColumn4
        '
        Me.DataGridTextBoxColumn4.Format = ""
        Me.DataGridTextBoxColumn4.FormatInfo = Nothing
        Me.DataGridTextBoxColumn4.HeaderText = "Codigo IATA"
        Me.DataGridTextBoxColumn4.Width = 75
        '
        'tabDetailsCity
        '
        Me.tabDetailsCity.Controls.Add(Me.GroupBox1)
        Me.tabDetailsCity.Location = New System.Drawing.Point(8, 40)
        Me.tabDetailsCity.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.tabDetailsCity.Name = "tabDetailsCity"
        Me.tabDetailsCity.Size = New System.Drawing.Size(1875, 889)
        Me.tabDetailsCity.TabIndex = 1
        Me.tabDetailsCity.Text = "Detalle"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.txtCodIATA)
        Me.GroupBox1.Controls.Add(Me.txtCodDANE)
        Me.GroupBox1.Controls.Add(Me.txtMcpio)
        Me.GroupBox1.Controls.Add(Me.txtDepto)
        Me.GroupBox1.Controls.Add(Me.lblCodIATA)
        Me.GroupBox1.Controls.Add(Me.lblCodDANE)
        Me.GroupBox1.Controls.Add(Me.lblMunicipio)
        Me.GroupBox1.Controls.Add(Me.lblDepartamento)
        Me.GroupBox1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupBox1.Location = New System.Drawing.Point(0, 0)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.GroupBox1.Size = New System.Drawing.Size(1875, 889)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = false
        '
        'txtCodIATA
        '
        Me.txtCodIATA.Location = New System.Drawing.Point(193, 183)
        Me.txtCodIATA.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.txtCodIATA.MaxLength = 3
        Me.txtCodIATA.Name = "txtCodIATA"
        Me.txtCodIATA.Size = New System.Drawing.Size(110, 32)
        Me.txtCodIATA.TabIndex = 3
        '
        'txtCodDANE
        '
        Me.txtCodDANE.Enabled = false
        Me.txtCodDANE.Location = New System.Drawing.Point(193, 131)
        Me.txtCodDANE.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.txtCodDANE.Name = "txtCodDANE"
        Me.txtCodDANE.Size = New System.Drawing.Size(110, 32)
        Me.txtCodDANE.TabIndex = 2
        '
        'txtMcpio
        '
        Me.txtMcpio.Enabled = false
        Me.txtMcpio.Location = New System.Drawing.Point(193, 79)
        Me.txtMcpio.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.txtMcpio.Name = "txtMcpio"
        Me.txtMcpio.Size = New System.Drawing.Size(405, 32)
        Me.txtMcpio.TabIndex = 1
        '
        'txtDepto
        '
        Me.txtDepto.Enabled = false
        Me.txtDepto.Location = New System.Drawing.Point(193, 25)
        Me.txtDepto.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.txtDepto.Name = "txtDepto"
        Me.txtDepto.Size = New System.Drawing.Size(405, 32)
        Me.txtDepto.TabIndex = 0
        '
        'lblCodIATA
        '
        Me.lblCodIATA.AutoSize = true
        Me.lblCodIATA.Location = New System.Drawing.Point(16, 189)
        Me.lblCodIATA.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.lblCodIATA.Name = "lblCodIATA"
        Me.lblCodIATA.Size = New System.Drawing.Size(135, 26)
        Me.lblCodIATA.TabIndex = 18
        Me.lblCodIATA.Text = "Código IATA"
        '
        'lblCodDANE
        '
        Me.lblCodDANE.AutoSize = true
        Me.lblCodDANE.Location = New System.Drawing.Point(16, 137)
        Me.lblCodDANE.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.lblCodDANE.Name = "lblCodDANE"
        Me.lblCodDANE.Size = New System.Drawing.Size(149, 26)
        Me.lblCodDANE.TabIndex = 17
        Me.lblCodDANE.Text = "Código DANE"
        '
        'lblMunicipio
        '
        Me.lblMunicipio.AutoSize = true
        Me.lblMunicipio.Location = New System.Drawing.Point(14, 85)
        Me.lblMunicipio.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.lblMunicipio.Name = "lblMunicipio"
        Me.lblMunicipio.Size = New System.Drawing.Size(104, 26)
        Me.lblMunicipio.TabIndex = 16
        Me.lblMunicipio.Text = "Municipio"
        '
        'lblDepartamento
        '
        Me.lblDepartamento.AutoSize = true
        Me.lblDepartamento.Location = New System.Drawing.Point(14, 31)
        Me.lblDepartamento.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.lblDepartamento.Name = "lblDepartamento"
        Me.lblDepartamento.Size = New System.Drawing.Size(150, 26)
        Me.lblDepartamento.TabIndex = 15
        Me.lblDepartamento.Text = "Departamento"
        '
        'frmCodigoDANE
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(13!, 26!)
        Me.Controls.Add(Me.tabCities)
        Me.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.Name = "frmCodigoDANE"
        Me.Controls.SetChildIndex(Me.tabCities, 0)
        Me.tabCities.ResumeLayout(false)
        Me.tabListCities.ResumeLayout(false)
        CType(Me.grdListCities,System.ComponentModel.ISupportInitialize).EndInit
        Me.tabDetailsCity.ResumeLayout(false)
        Me.GroupBox1.ResumeLayout(false)
        Me.GroupBox1.PerformLayout
        Me.ResumeLayout(false)

End Sub

#End Region
        Private mintRowCount As Integer

        Private Sub frmCodigoDANE_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            Call gTlbSaveToolBarState(Me.Name)
            Call ListGrilla()
        End Sub

        Sub ListGrilla()
            Dim objmunicipios As New Cities.CodigoDANE
            Dim dsMunicipios As New DataSet

            Try
                objmunicipios.UdlFileName = gstrBackOfficeUDLName
                dsMunicipios = objmunicipios.List
                mintRowCount = dsMunicipios.Tables(0).Rows.Count - 1

                Me.grdListCities.DataSource = dsMunicipios.Tables(0)
                Me.grdListCities.TableStyles(0).MappingName = dsMunicipios.Tables(0).TableName
                Me.grdListCities.TableStyles(0).GridColumnStyles(0).MappingName = "Departamento"
                Me.grdListCities.TableStyles(0).GridColumnStyles(1).MappingName = "Municipio"
                Me.grdListCities.TableStyles(0).GridColumnStyles(2).MappingName = "DANECode"
                Me.grdListCities.TableStyles(0).GridColumnStyles(3).MappingName = "IATACode"

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objmunicipios = Nothing
            End Try
        End Sub

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                    Call gFirstitem(Me.grdListCities)
                    Call EditItem()
                Case 1 'Anterior
                    Call gPrevItem(Me.grdListCities)
                    Call EditItem()
                Case 2 'Siguiente
                    Call gNextItem(Me.grdListCities, mintRowCount)
                    Call EditItem()
                Case 3 'Ultimo
                    Call gLastItem(Me.grdListCities, mintRowCount)
                    Call EditItem()
                Case 4 'Buscar
                    'Call Search()
                    'Case 5 'Nuevo
                    'Call NewItem()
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
                    Me.tabDetailsCity.Enabled = True
                    Me.tabCities.SelectedTab = Me.tabDetailsCity
                Case 7 'Grabar
                    Call SaveItem()
                Case 8 'Deshacer
                    Call gTlbActivateNavigation()
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)

                    Call gTlbSaveToolBarState(Me.Name)

                    Me.tabDetailsCity.Enabled = False

                    Me.tabCities.SelectedTab = Me.tabListCities
                    'Case 9 'Borrar
                    'Call DeleteItem()
                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub

        Private Sub tabCities_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles tabCities.SelectedIndexChanged
            If Me.tabCities.SelectedTab Is Me.tabDetailsCity Then
                If Me.grdListCities.DataSource.Rows.Count > 0 Then
                    Call EditItem()
                End If
            End If
        End Sub

        Private Sub EditItem()
            Try
                Me.txtDepto.Text = grdListCities.Item(grdListCities.CurrentCell.RowNumber, 0)
                Me.txtMcpio.Text = grdListCities.Item(grdListCities.CurrentCell.RowNumber, 1)
                Me.txtCodDANE.Text = grdListCities.Item(grdListCities.CurrentCell.RowNumber, 2)
                Me.txtCodIATA.Text = grdListCities.Item(grdListCities.CurrentCell.RowNumber, 3)

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            End Try
        End Sub

        Private Sub SaveItem()

            Dim objmunicipios As New Cities.CodigoDANE

            If mValidate() = True Then
                Try
                    objmunicipios.UdlFileName = gstrBackOfficeUDLName
                    objmunicipios.DANECode = Me.txtCodDANE.Text
                    objmunicipios.IataCode = Me.txtCodIATA.Text
                    If objmunicipios.Save(gstrUsuario) Then
                        MessageBox.Show("El Código IATA del municipio ha sido modificado")
                    End If

                    Call gTlbActivateNavigation()
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
                    Call gTlbSaveToolBarState(Me.Name)

                    Call ListGrilla()
                    Me.tabDetailsCity.Enabled = False
                    Me.tabCities.SelectedTab = Me.tabListCities

                Catch ex As Exception
                    MessageBox.Show(ex.Message, Me.Text)
                Finally
                    objmunicipios = Nothing
                End Try
            End If
        End Sub

        Private Function mValidate() As Boolean
            mValidate = True

            If Len(Me.txtCodIATA.Text) > 3 Then
                MessageBox.Show("Falta el código iata de la ciudad", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If

        End Function
    End Class
End Namespace

