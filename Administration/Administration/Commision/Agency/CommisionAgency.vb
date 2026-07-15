Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Administration
    Public Class frmCommisionAgency
        'Inherits IntegraMenuUserC.IntegraForm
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
        Friend WithEvents lblDescription As System.Windows.Forms.Label
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents grdListAirports As System.Windows.Forms.DataGrid
        Friend WithEvents tabAirports As System.Windows.Forms.TabControl
        Friend WithEvents tabListAirports As System.Windows.Forms.TabPage
        Friend WithEvents tabDetailAirport As System.Windows.Forms.TabPage
        Friend WithEvents txtPercentage As System.Windows.Forms.TextBox
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents txtSupplierName As System.Windows.Forms.TextBox
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents cmdSearchSupplier As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cboListProducts As System.Windows.Forms.ComboBox
        Friend WithEvents DataGridTextBoxColumn4 As System.Windows.Forms.DataGridTextBoxColumn
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmCommisionAgency))
            Me.tabAirports = New System.Windows.Forms.TabControl()
            Me.tabListAirports = New System.Windows.Forms.TabPage()
            Me.grdListAirports = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.tabDetailAirport = New System.Windows.Forms.TabPage()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.cmdSearchSupplier = New IntegraMenuUserC.uscIntegraBoton(true)
            Me.cboListProducts = New System.Windows.Forms.ComboBox()
            Me.txtSupplierName = New System.Windows.Forms.TextBox()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.txtPercentage = New System.Windows.Forms.TextBox()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.lblDescription = New IntegraMenuUserC.uscLabel()
            Me.tabAirports.SuspendLayout()
            Me.tabListAirports.SuspendLayout()
            CType(Me.grdListAirports, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.tabDetailAirport.SuspendLayout()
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
            'tabAirports
            '
            Me.tabAirports.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.tabAirports.Controls.Add(Me.tabListAirports)
            Me.tabAirports.Controls.Add(Me.tabDetailAirport)
            Me.tabAirports.Location = New System.Drawing.Point(0, 58)
            Me.tabAirports.Multiline = True
            Me.tabAirports.Name = "tabAirports"
            Me.tabAirports.SelectedIndex = 0
            Me.tabAirports.Size = New System.Drawing.Size(592, 409)
            Me.tabAirports.TabIndex = 0
            '
            'tabListAirports
            '
            Me.tabListAirports.Controls.Add(Me.grdListAirports)
            Me.tabListAirports.Location = New System.Drawing.Point(4, 22)
            Me.tabListAirports.Name = "tabListAirports"
            Me.tabListAirports.Size = New System.Drawing.Size(584, 383)
            Me.tabListAirports.TabIndex = 0
            Me.tabListAirports.Text = "Lista"
            '
            'grdListAirports
            '
            Me.grdListAirports.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.grdListAirports.DataMember = ""
            Me.grdListAirports.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdListAirports.Location = New System.Drawing.Point(3, 3)
            Me.grdListAirports.Name = "grdListAirports"
            Me.grdListAirports.ReadOnly = True
            Me.grdListAirports.Size = New System.Drawing.Size(578, 378)
            Me.grdListAirports.TabIndex = 0
            Me.grdListAirports.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
            '
            'DataGridTableStyle1
            '
            Me.DataGridTableStyle1.DataGrid = Me.grdListAirports
            Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3, Me.DataGridTextBoxColumn4})
            Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.DataGridTableStyle1.ReadOnly = True
            '
            'DataGridTextBoxColumn1
            '
            Me.DataGridTextBoxColumn1.Format = ""
            Me.DataGridTextBoxColumn1.FormatInfo = Nothing
            Me.DataGridTextBoxColumn1.Width = 150
            '
            'DataGridTextBoxColumn2
            '
            Me.DataGridTextBoxColumn2.Format = ""
            Me.DataGridTextBoxColumn2.FormatInfo = Nothing
            Me.DataGridTextBoxColumn2.HeaderText = "Sub-Producto"
            Me.DataGridTextBoxColumn2.Width = 150
            '
            'DataGridTextBoxColumn3
            '
            Me.DataGridTextBoxColumn3.Format = ""
            Me.DataGridTextBoxColumn3.FormatInfo = Nothing
            Me.DataGridTextBoxColumn3.HeaderText = "Proveedor"
            Me.DataGridTextBoxColumn3.Width = 150
            '
            'DataGridTextBoxColumn4
            '
            Me.DataGridTextBoxColumn4.Format = "###.##"
            Me.DataGridTextBoxColumn4.FormatInfo = Nothing
            Me.DataGridTextBoxColumn4.HeaderText = "Porcentaje"
            Me.DataGridTextBoxColumn4.Width = 75
            '
            'tabDetailAirport
            '
            Me.tabDetailAirport.Controls.Add(Me.GroupBox1)
            Me.tabDetailAirport.Location = New System.Drawing.Point(4, 22)
            Me.tabDetailAirport.Name = "tabDetailAirport"
            Me.tabDetailAirport.Size = New System.Drawing.Size(584, 383)
            Me.tabDetailAirport.TabIndex = 1
            Me.tabDetailAirport.Text = "Detalle"
            '
            'GroupBox1
            '
            Me.GroupBox1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.GroupBox1.Controls.Add(Me.cmdSearchSupplier)
            Me.GroupBox1.Controls.Add(Me.cboListProducts)
            Me.GroupBox1.Controls.Add(Me.txtSupplierName)
            Me.GroupBox1.Controls.Add(Me.Label2)
            Me.GroupBox1.Controls.Add(Me.txtPercentage)
            Me.GroupBox1.Controls.Add(Me.Label1)
            Me.GroupBox1.Controls.Add(Me.lblDescription)
            Me.GroupBox1.Location = New System.Drawing.Point(5, 5)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(483, 115)
            Me.GroupBox1.TabIndex = 0
            Me.GroupBox1.TabStop = False
            '
            'cmdSearchSupplier
            '
            Me.cmdSearchSupplier.Location = New System.Drawing.Point(444, 48)
            Me.cmdSearchSupplier.Name = "cmdSearchSupplier"
            Me.cmdSearchSupplier.Size = New System.Drawing.Size(27, 20)
            Me.cmdSearchSupplier.TabIndex = 2
            Me.cmdSearchSupplier.Text = "..."
            '
            'cboListProducts
            '
            Me.cboListProducts.Location = New System.Drawing.Point(142, 21)
            Me.cboListProducts.Name = "cboListProducts"
            Me.cboListProducts.Size = New System.Drawing.Size(296, 21)
            Me.cboListProducts.TabIndex = 0
            '
            'txtSupplierName
            '
            Me.txtSupplierName.Enabled = False
            Me.txtSupplierName.Location = New System.Drawing.Point(142, 48)
            Me.txtSupplierName.MaxLength = 50
            Me.txtSupplierName.Name = "txtSupplierName"
            Me.txtSupplierName.Size = New System.Drawing.Size(296, 20)
            Me.txtSupplierName.TabIndex = 1
            '
            'Label2
            '
            Me.Label2.AutoSize = True
            Me.Label2.Location = New System.Drawing.Point(18, 51)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(56, 13)
            Me.Label2.TabIndex = 9
            Me.Label2.Text = "Proveedor"
            '
            'txtPercentage
            '
            Me.txtPercentage.Location = New System.Drawing.Point(142, 74)
            Me.txtPercentage.MaxLength = 50
            Me.txtPercentage.Name = "txtPercentage"
            Me.txtPercentage.Size = New System.Drawing.Size(72, 20)
            Me.txtPercentage.TabIndex = 3
            '
            'Label1
            '
            Me.Label1.AutoSize = True
            Me.Label1.Location = New System.Drawing.Point(18, 77)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(118, 13)
            Me.Label1.TabIndex = 7
            Me.Label1.Text = "Porcentaje de Comisión"
            '
            'lblDescription
            '
            Me.lblDescription.AutoSize = True
            Me.lblDescription.Location = New System.Drawing.Point(18, 24)
            Me.lblDescription.Name = "lblDescription"
            Me.lblDescription.Size = New System.Drawing.Size(50, 13)
            Me.lblDescription.TabIndex = 5
            Me.lblDescription.Text = "Producto"
            '
            'frmCommisionAgency
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.ClientSize = New System.Drawing.Size(592, 469)
            Me.Controls.Add(Me.tabAirports)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.Name = "frmCommisionAgency"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.Manual
            Me.Text = "Comisiones Agencia"
            Me.Controls.SetChildIndex(Me.tabAirports, 0)
            Me.tabAirports.ResumeLayout(False)
            Me.tabListAirports.ResumeLayout(False)
            CType(Me.grdListAirports, System.ComponentModel.ISupportInitialize).EndInit()
            Me.tabDetailAirport.ResumeLayout(False)
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

#End Region

#Region "Variables"
        Private mintRowCount As Integer
        Private mintCommisionAgencyID As Integer
        Private mintSupplierID As Integer
#End Region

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

            Me.tabDetailAirport.Enabled = False

            Call ListGrilla()
        End Sub

        Private Sub ListGrilla()
            Dim objListCommision As Commissions.clsCommisionAgency
            Dim dsCommision As New DataSet

            Try
                objListCommision = New Commissions.clsCommisionAgency
                objListCommision.UdlFileName = gstrBackOfficeUDLName
                objListCommision.TravelAgencyID = gintTravelAgencyID
                objListCommision.ProductID = 0
                objListCommision.SupplierID = 0
                dsCommision = objListCommision.List

                mintRowCount = dsCommision.Tables(0).Rows.Count - 1

                Me.grdListAirports.DataSource = dsCommision.Tables(0)
                Me.grdListAirports.TableStyles(0).MappingName = dsCommision.Tables(0).TableName
                Me.grdListAirports.TableStyles(0).GridColumnStyles(0).MappingName = "ID"
                Me.grdListAirports.TableStyles(0).GridColumnStyles(1).MappingName = "ProductName"
                Me.grdListAirports.TableStyles(0).GridColumnStyles(2).MappingName = "SupplierName"
                Me.grdListAirports.TableStyles(0).GridColumnStyles(3).MappingName = "AgencyPercentage"

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                dsCommision = Nothing
            End Try
        End Sub

        Private Sub ListProducts()
            Dim objListProducts As Products.clsProducts
            Dim dsProducts As DataSet

            Try
                objListProducts = New Products.clsProducts

                With objListProducts
                    .UdlFileName = gstrBackOfficeUDLName
                    .TravelAgencyBranchID = gintTravelAgencyBranchID
                    .Description = "%"
                    dsProducts = .List
                End With

                Me.cboListProducts.DataSource = Nothing
                Me.cboListProducts.Items.Clear()
                Me.cboListProducts.DataSource = dsProducts.Tables(0)
                Me.cboListProducts.DisplayMember = "Description"
                Me.cboListProducts.ValueMember = "ID"

            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

            Finally
                objListProducts = Nothing
                dsProducts = Nothing
            End Try
        End Sub

        Private Function mSupplierName(ByVal intSupplierID As Integer) As String
            Dim objSupplier As Suppliers.clsSuppliers

            Try
                objSupplier = New Suppliers.clsSuppliers

                With objSupplier
                    .UdlFileName = gstrBackOfficeUDLName
                    .ID = intSupplierID
                    .Load()

                    Return .ThirdParty.FirstName & Space(2) & .ThirdParty.LastName
                End With

            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Function

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                    Call gFirstitem(Me.grdListAirports)
                    Call EditItem()
                Case 1 'Anterior
                    Call gPrevItem(Me.grdListAirports)
                    Call EditItem()
                Case 2 'Siguiente
                    Call gNextItem(Me.grdListAirports, mintRowCount)
                    Call EditItem()
                Case 3 'Ultimo
                    Call gLastItem(Me.grdListAirports, mintRowCount)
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

                    Call gTlbSaveToolBarState(Me.Name)

                    Me.tabDetailAirport.Enabled = True

                    Me.tabAirports.SelectedTab = Me.tabDetailAirport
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

                    Me.tabDetailAirport.Enabled = False

                    Me.tabAirports.SelectedTab = Me.tabListAirports
                Case 9 'Borrar
                    Call Delete()
                Case 10 'Salir
                    Me.Close()
            End Select
        End Sub

        Private Sub NewItem()
            Call ListProducts()

            Me.tabDetailAirport.Enabled = True
            Me.tabAirports.SelectedTab = Me.tabDetailAirport

            mintCommisionAgencyID = 0
            Me.txtPercentage.Text = 0
            Me.txtSupplierName.Text = ""
            Me.cboListProducts.SelectedIndex = 0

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
            Dim objCommissions As New Commissions.clsCommisionAgency

            Try
                Call ListProducts()

                mintCommisionAgencyID = grdListAirports.Item(grdListAirports.CurrentCell.RowNumber, 0)

                With objCommissions
                    .UdlFileName = gstrBackOfficeUDLName
                    .ID = mintCommisionAgencyID
                    .Load()

                    mintSupplierID = .SupplierID
                    'Me.txtPercentage.Text = CType(.AgencyPercentage, String)
                    Me.txtPercentage.Text = CType(.AgencyPercentage, Decimal)
                    Me.txtSupplierName.Text = mSupplierName(mintSupplierID)
                    Me.cboListProducts.SelectedValue = .ProductID
                End With

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                '  objAirport = Nothing
            End Try
        End Sub

        Private Sub SaveItem()
            Dim objCommisions As New Commissions.clsCommisionAgency

            If mValidate() = True Then
                Try
                    With objCommisions
                        .UdlFileName = gstrBackOfficeUDLName
                        .ID = mintCommisionAgencyID
                        .ProductID = Me.cboListProducts.SelectedValue
                        .SupplierID = mintSupplierID
                        .AgencyPercentage = CType(Me.txtPercentage.Text, Decimal)
                        .TravelAgencyID = gintTravelAgencyID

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

                    Me.tabDetailAirport.Enabled = False
                    Me.tabAirports.SelectedTab = Me.tabListAirports

                Catch ex As Exception
                    MessageBox.Show(ex.Message, Me.Text)
                Finally
                    objCommisions = Nothing
                End Try
            End If
        End Sub

        Private Sub Search()

        End Sub

        Private Sub Delete()

        End Sub

        Private Function mValidate() As Boolean
            mValidate = True

            If Me.txtPercentage.Text <= 0 Then
                MessageBox.Show("Falta digitar la comisión de la agencia", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If

            If mintSupplierID = 0 Then
                MessageBox.Show("Falta selecionar el proveedor", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If
        End Function

        Private Sub cmdSearchSupplier_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSearchSupplier.Click
            Dim objFormSerachCustomer As New frmCustomerSearch

            objFormSerachCustomer.SearchName = "Proveedores"
            objFormSerachCustomer.ThirdPartyTypeID = 2
            objFormSerachCustomer.LastName = True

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

        Private Sub txtPercentage_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtPercentage.KeyPress
            Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
            KeyAscii = CShort(gSingleNumbers(KeyAscii))
            If KeyAscii = 0 Then
                e.Handled = True
            End If
        End Sub

        Private Sub frmCommisionAgency_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
            Call gTlbRestoreToolBarState(Me.Name)
        End Sub

        Private Sub frmCommisionAgency_Deactivate(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Deactivate
            Call gTlbActivateNavigation()
            Call gTlbActivatedEdition()
        End Sub

        Private Sub tabAirports_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles tabAirports.SelectedIndexChanged
            If Me.tabAirports.SelectedTab Is Me.tabDetailAirport Then
                If Me.grdListAirports.DataSource.Rows.Count > 0 Then
                    Call EditItem()
                End If
            End If
        End Sub

        Private Sub txtPercentage_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtPercentage.TextChanged

        End Sub

        Private Sub txtPercentage_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtPercentage.LostFocus
            Dim porcenta As Decimal
            porcenta = txtPercentage.Text
            txtPercentage.Text = Format(porcenta, "###.##")
        End Sub
    End Class

End Namespace
