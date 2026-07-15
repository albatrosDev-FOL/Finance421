Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Administration
    Public Class frmAirports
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
        Friend WithEvents txtCode As System.Windows.Forms.TextBox
        Friend WithEvents lblCode As IntegraMenuUserC.uscLabel
        Friend WithEvents txtName As System.Windows.Forms.TextBox
        Friend WithEvents lblDescription As IntegraMenuUserC.uscLabel
        Friend WithEvents lblCountry As IntegraMenuUserC.uscLabel
        Friend WithEvents cboCountryIATACode As System.Windows.Forms.ComboBox
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents grdListAirports As System.Windows.Forms.DataGrid
        Friend WithEvents tabAirports As System.Windows.Forms.TabControl
        Friend WithEvents tabListAirports As System.Windows.Forms.TabPage
        Friend WithEvents tabDetailAirport As System.Windows.Forms.TabPage
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmAirports))
        Me.tabAirports = New System.Windows.Forms.TabControl()
        Me.tabListAirports = New System.Windows.Forms.TabPage()
        Me.grdListAirports = New System.Windows.Forms.DataGrid()
        Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
        Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.tabDetailAirport = New System.Windows.Forms.TabPage()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.lblCountry = New IntegraMenuUserC.uscLabel()
        Me.cboCountryIATACode = New System.Windows.Forms.ComboBox()
        Me.txtCode = New System.Windows.Forms.TextBox()
        Me.lblCode = New IntegraMenuUserC.uscLabel()
        Me.txtName = New System.Windows.Forms.TextBox()
        Me.lblDescription = New IntegraMenuUserC.uscLabel()
        Me.tabAirports.SuspendLayout
        Me.tabListAirports.SuspendLayout
        CType(Me.grdListAirports,System.ComponentModel.ISupportInitialize).BeginInit
        Me.tabDetailAirport.SuspendLayout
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
        'tabAirports
        '
        Me.tabAirports.Controls.Add(Me.tabListAirports)
        Me.tabAirports.Controls.Add(Me.tabDetailAirport)
        Me.tabAirports.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tabAirports.Location = New System.Drawing.Point(0, 59)
        Me.tabAirports.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.tabAirports.Multiline = true
        Me.tabAirports.Name = "tabAirports"
        Me.tabAirports.SelectedIndex = 0
        Me.tabAirports.Size = New System.Drawing.Size(4097, 1933)
        Me.tabAirports.TabIndex = 0
        '
        'tabListAirports
        '
        Me.tabListAirports.Controls.Add(Me.grdListAirports)
        Me.tabListAirports.Location = New System.Drawing.Point(8, 40)
        Me.tabListAirports.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.tabListAirports.Name = "tabListAirports"
        Me.tabListAirports.Size = New System.Drawing.Size(4081, 1885)
        Me.tabListAirports.TabIndex = 0
        Me.tabListAirports.Text = "Lista"
        '
        'grdListAirports
        '
        Me.grdListAirports.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom)  _
            Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.grdListAirports.DataMember = ""
        Me.grdListAirports.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.grdListAirports.Location = New System.Drawing.Point(7, 16)
        Me.grdListAirports.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.grdListAirports.Name = "grdListAirports"
        Me.grdListAirports.ReadOnly = true
        Me.grdListAirports.Size = New System.Drawing.Size(4067, 1859)
        Me.grdListAirports.TabIndex = 0
        Me.grdListAirports.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
        '
        'DataGridTableStyle1
        '
        Me.DataGridTableStyle1.DataGrid = Me.grdListAirports
        Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3})
        Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.DataGridTableStyle1.ReadOnly = true
        '
        'DataGridTextBoxColumn1
        '
        Me.DataGridTextBoxColumn1.Format = ""
        Me.DataGridTextBoxColumn1.FormatInfo = Nothing
        Me.DataGridTextBoxColumn1.HeaderText = "Código Iata"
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
        Me.DataGridTextBoxColumn3.HeaderText = "País"
        Me.DataGridTextBoxColumn3.Width = 150
        '
        'tabDetailAirport
        '
        Me.tabDetailAirport.Controls.Add(Me.GroupBox1)
        Me.tabDetailAirport.Location = New System.Drawing.Point(8, 40)
        Me.tabDetailAirport.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.tabDetailAirport.Name = "tabDetailAirport"
        Me.tabDetailAirport.Size = New System.Drawing.Size(1923, 938)
        Me.tabDetailAirport.TabIndex = 1
        Me.tabDetailAirport.Text = "Detalle"
        '
        'GroupBox1
        '
        Me.GroupBox1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom)  _
            Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.GroupBox1.Controls.Add(Me.lblCountry)
        Me.GroupBox1.Controls.Add(Me.cboCountryIATACode)
        Me.GroupBox1.Controls.Add(Me.txtCode)
        Me.GroupBox1.Controls.Add(Me.lblCode)
        Me.GroupBox1.Controls.Add(Me.txtName)
        Me.GroupBox1.Controls.Add(Me.lblDescription)
        Me.GroupBox1.Location = New System.Drawing.Point(9, 6)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.GroupBox1.Size = New System.Drawing.Size(1361, 430)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = false
        '
        'lblCountry
        '
        Me.lblCountry.AutoSize = true
        Me.lblCountry.Location = New System.Drawing.Point(43, 168)
        Me.lblCountry.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.lblCountry.Name = "lblCountry"
        Me.lblCountry.Size = New System.Drawing.Size(61, 26)
        Me.lblCountry.TabIndex = 11
        Me.lblCountry.Text = "País:"
        '
        'cboCountryIATACode
        '
        Me.cboCountryIATACode.Location = New System.Drawing.Point(165, 162)
        Me.cboCountryIATACode.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.cboCountryIATACode.Name = "cboCountryIATACode"
        Me.cboCountryIATACode.Size = New System.Drawing.Size(342, 34)
        Me.cboCountryIATACode.TabIndex = 3
        '
        'txtCode
        '
        Me.txtCode.Location = New System.Drawing.Point(165, 58)
        Me.txtCode.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.txtCode.MaxLength = 3
        Me.txtCode.Name = "txtCode"
        Me.txtCode.Size = New System.Drawing.Size(82, 32)
        Me.txtCode.TabIndex = 1
        '
        'lblCode
        '
        Me.lblCode.AutoSize = true
        Me.lblCode.Location = New System.Drawing.Point(43, 64)
        Me.lblCode.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.lblCode.Name = "lblCode"
        Me.lblCode.Size = New System.Drawing.Size(87, 26)
        Me.lblCode.TabIndex = 7
        Me.lblCode.Text = "Código:"
        '
        'txtName
        '
        Me.txtName.Location = New System.Drawing.Point(165, 110)
        Me.txtName.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.txtName.MaxLength = 50
        Me.txtName.Name = "txtName"
        Me.txtName.Size = New System.Drawing.Size(342, 32)
        Me.txtName.TabIndex = 2
        '
        'lblDescription
        '
        Me.lblDescription.AutoSize = true
        Me.lblDescription.Location = New System.Drawing.Point(43, 116)
        Me.lblDescription.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.lblDescription.Name = "lblDescription"
        Me.lblDescription.Size = New System.Drawing.Size(96, 26)
        Me.lblDescription.TabIndex = 5
        Me.lblDescription.Text = "Nombre:"
        '
        'frmAirports
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(13!, 26!)
        Me.Controls.Add(Me.tabAirports)
        Me.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.Name = "frmAirports"
        Me.Size = New System.Drawing.Size(4097, 1992)
        Me.Controls.SetChildIndex(Me.tabAirports, 0)
        Me.tabAirports.ResumeLayout(false)
        Me.tabListAirports.ResumeLayout(false)
        CType(Me.grdListAirports,System.ComponentModel.ISupportInitialize).EndInit
        Me.tabDetailAirport.ResumeLayout(false)
        Me.GroupBox1.ResumeLayout(false)
        Me.GroupBox1.PerformLayout
        Me.ResumeLayout(false)

End Sub

#End Region

        Private mintRowCount As Integer
        Private mintBandera As Integer

        Private Sub frmAirports_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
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

            Me.tabDetailAirport.Enabled = False

            Call ListGrilla()
        End Sub

        Sub ListGrilla()
            Dim objAirport As New AirPorts.clsAirports
            Dim dsAirports As New DataSet

            Try
                objAirport.UdlFileName = gstrBackOfficeUDLName
                objAirport.CountryIataCode = ""
                objAirport.Name = ""
                objAirport.IataCode = ""

                dsAirports = objAirport.List

                mintRowCount = dsAirports.Tables(0).Rows.Count - 1

                Me.grdListAirports.DataSource = dsAirports.Tables(0)
                Me.grdListAirports.TableStyles(0).MappingName = dsAirports.Tables(0).TableName
                Me.grdListAirports.TableStyles(0).GridColumnStyles(0).MappingName = "IATACode"
                Me.grdListAirports.TableStyles(0).GridColumnStyles(1).MappingName = "Name"
                Me.grdListAirports.TableStyles(0).GridColumnStyles(2).MappingName = "CountryName"

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objAirport = Nothing
            End Try
        End Sub

        Function ListCountries(Optional ByVal strName As String = "")
            Dim objCountries As New Countries.clsCountries
            Dim dsBT As New DataSet

            Try
                objCountries.UdlFileName = gstrBackOfficeUDLName
                objCountries.Name = strName

                dsBT = objCountries.List

                Me.cboCountryIATACode.DataSource = Nothing
                Me.cboCountryIATACode.Items.Clear()
                Me.cboCountryIATACode.DataSource = dsBT.Tables(0)
                Me.cboCountryIATACode.DisplayMember = "Name"
                Me.cboCountryIATACode.ValueMember = "IATACode"

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objCountries = Nothing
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
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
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
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub

        Private Sub NewItem()

            Call ListCountries()

            Me.tabDetailAirport.Enabled = True
            Me.tabAirports.SelectedTab = Me.tabDetailAirport

            mintBandera = 0

            Me.txtCode.Text = 0
            Me.txtName.Text = ""
            Me.txtCode.Enabled = True

            Me.cboCountryIATACode.SelectedIndex = 0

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
            Dim objAirport As New AirPorts.clsAirports

            mintBandera = 1
            Me.txtCode.Enabled = False

            Try
                Call ListCountries()

                objAirport.UdlFileName = gstrBackOfficeUDLName
                objAirport.IataCode = grdListAirports.Item(grdListAirports.CurrentCell.RowNumber, 0)

                With objAirport
                    .Load()
                    Me.txtCode.Text = .IataCode
                    Me.txtName.Text = .Name
                    Me.cboCountryIATACode.SelectedValue = .CountryIataCode
                End With

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objAirport = Nothing
            End Try
        End Sub

        Private Sub SaveItem()
            Dim objAirport As New AirPorts.clsAirports

            If mValidate() = True Then
                Try
                    objAirport.UdlFileName = gstrBackOfficeUDLName
                    objAirport.CountryIataCode = Me.cboCountryIATACode.SelectedValue
                    objAirport.Name = Me.txtName.Text
                    objAirport.IataCode = Me.txtCode.Text

                    objAirport.Save(gstrUsuario)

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
                    objAirport = Nothing
                End Try
            End If

        End Sub

        Private Sub Search()
            Dim objForm As New FrmsearchAirport

            objForm.ShowDialog()

            If Not objForm.AirPorts Is Nothing Then
                Me.grdListAirports.DataSource = objForm.AirPorts.Tables(0)

                mintRowCount = objForm.AirPorts.Tables(0).Rows.Count - 1

                Me.grdListAirports.TableStyles(0).MappingName = objForm.AirPorts.Tables(0).TableName

                Me.grdListAirports.TableStyles(0).GridColumnStyles(0).MappingName = "IATACode"
                Me.grdListAirports.TableStyles(0).GridColumnStyles(1).MappingName = "Name"
                Me.grdListAirports.TableStyles(0).GridColumnStyles(2).MappingName = "CountryName"

            End If
        End Sub

        Private Sub Delete()

        End Sub

        Function ValidateExistAirPortCode() As Boolean

            Dim objAirPort As New AirPorts.clsAirports

            Try
                objAirPort.UdlFileName = gstrBackOfficeUDLName

                objAirPort.IataCode = Me.txtCode.Text
                ValidateExistAirPortCode = objAirPort.ValidateExistAirPort

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objAirPort = Nothing
            End Try

        End Function

        Private Function mValidate() As Boolean
            Dim blnOK As Boolean

            mValidate = True

            If Len(Me.txtName.Text) = 0 Then
                MessageBox.Show("Falta el nombre del Aeropuerto", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                mValidate = False

                Exit Function
            End If

            If Len(Me.txtCode.Text) = 0 Then
                MessageBox.Show("Falta digitar el código iata del aeropuerto", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                mValidate = False

                Exit Function
            End If

            If Me.cboCountryIATACode.SelectedValue = Nothing Then
                MessageBox.Show("Por favor seleccione una ciudad de la lista", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                mValidate = False

                Exit Function
            End If

            If ValidateExistAirPortCode() = True And mintBandera = 0 Then
                If MsgBox("El Aereopuerto ya existe desea modificarlo", MsgBoxStyle.YesNo, "Modificación de Aereopuertos") = MsgBoxResult.No Then

                    mValidate = False

                    Exit Function
                End If

            End If
        End Function

        Private Sub tabAirports_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles tabAirports.SelectedIndexChanged
            If Me.tabAirports.SelectedTab Is Me.tabDetailAirport Then
                If Me.grdListAirports.DataSource.Rows.Count > 0 Then
                    Call EditItem()
                End If
            End If
        End Sub
    End Class
End Namespace

