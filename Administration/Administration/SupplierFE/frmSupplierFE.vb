Imports System.Windows.Forms
Imports BackOffice.Backoffice
Imports BasicTables

Namespace Administration
    Public Class frmSupplierFE
        Inherits IntegraMenuUserC.ucIntegraBase
        Public Event Desechar(ByVal TagID As Integer)
        Private mintRowCount As Integer
        Private idSupplier As Integer
        Friend WithEvents TabListDetailSupplier As Windows.Forms.TabControl
        Friend WithEvents TabListSupplier As Windows.Forms.TabPage
        Friend WithEvents grdListSupplier As Windows.Forms.DataGrid
        Friend WithEvents TabDetailSupplier As Windows.Forms.TabPage
        Friend WithEvents GroupBox1 As Windows.Forms.GroupBox


        Public Sub New()
            MyBase.New()
            Me.InitializeComponent()

        End Sub


        Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmSupplierFE))
        Me.TabListDetailSupplier = New System.Windows.Forms.TabControl()
        Me.TabListSupplier = New System.Windows.Forms.TabPage()
        Me.grdListSupplier = New System.Windows.Forms.DataGrid()
        Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
        Me.TabDetailSupplier = New System.Windows.Forms.TabPage()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.grpEndPointAlkosto = New System.Windows.Forms.GroupBox()
        Me.TextBoxEndpoint2 = New System.Windows.Forms.TextBox()
        Me.Label1 = New IntegraMenuUserC.uscLabel()
        Me.TextBoxEndpoint1 = New System.Windows.Forms.TextBox()
        Me.TextBoxNameService = New System.Windows.Forms.TextBox()
        Me.Label3 = New IntegraMenuUserC.uscLabel()
        Me.Label2 = New IntegraMenuUserC.uscLabel()
        Me.TabConfiguration = New System.Windows.Forms.TabPage()
        Me.Configuration = New System.Windows.Forms.GroupBox()
        Me.btnConfigurar = New System.Windows.Forms.Button()
        Me.dtpEnvio = New System.Windows.Forms.DateTimePicker()
        Me.Label6 = New IntegraMenuUserC.uscLabel()
        Me.TabListDetailSupplier.SuspendLayout
        Me.TabListSupplier.SuspendLayout
        CType(Me.grdListSupplier,System.ComponentModel.ISupportInitialize).BeginInit
        Me.TabDetailSupplier.SuspendLayout
        Me.GroupBox1.SuspendLayout
        Me.grpEndPointAlkosto.SuspendLayout
        Me.TabConfiguration.SuspendLayout
        Me.Configuration.SuspendLayout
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
        'TabListDetailSupplier
        '
        Me.TabListDetailSupplier.Controls.Add(Me.TabListSupplier)
        Me.TabListDetailSupplier.Controls.Add(Me.TabDetailSupplier)
        Me.TabListDetailSupplier.Controls.Add(Me.TabConfiguration)
        Me.TabListDetailSupplier.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TabListDetailSupplier.Location = New System.Drawing.Point(0, 59)
        Me.TabListDetailSupplier.Margin = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.TabListDetailSupplier.Name = "TabListDetailSupplier"
        Me.TabListDetailSupplier.SelectedIndex = 0
        Me.TabListDetailSupplier.Size = New System.Drawing.Size(1724, 747)
        Me.TabListDetailSupplier.TabIndex = 11
        '
        'TabListSupplier
        '
        Me.TabListSupplier.BackColor = System.Drawing.Color.White
        Me.TabListSupplier.Controls.Add(Me.grdListSupplier)
        Me.TabListSupplier.Location = New System.Drawing.Point(8, 40)
        Me.TabListSupplier.Margin = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.TabListSupplier.Name = "TabListSupplier"
        Me.TabListSupplier.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.TabListSupplier.Size = New System.Drawing.Size(1708, 699)
        Me.TabListSupplier.TabIndex = 0
        Me.TabListSupplier.Text = "Lista"
        '
        'grdListSupplier
        '
        Me.grdListSupplier.DataMember = ""
        Me.grdListSupplier.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grdListSupplier.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.grdListSupplier.Location = New System.Drawing.Point(5, 5)
        Me.grdListSupplier.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.grdListSupplier.Name = "grdListSupplier"
        Me.grdListSupplier.ReadOnly = true
        Me.grdListSupplier.Size = New System.Drawing.Size(1698, 689)
        Me.grdListSupplier.TabIndex = 1
        Me.grdListSupplier.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
        '
        'DataGridTableStyle1
        '
        Me.DataGridTableStyle1.DataGrid = Me.grdListSupplier
        Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
        '
        'TabDetailSupplier
        '
        Me.TabDetailSupplier.Controls.Add(Me.GroupBox1)
        Me.TabDetailSupplier.Location = New System.Drawing.Point(8, 40)
        Me.TabDetailSupplier.Margin = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.TabDetailSupplier.Name = "TabDetailSupplier"
        Me.TabDetailSupplier.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.TabDetailSupplier.Size = New System.Drawing.Size(1708, 699)
        Me.TabDetailSupplier.TabIndex = 1
        Me.TabDetailSupplier.Text = "Detalle"
        Me.TabDetailSupplier.UseVisualStyleBackColor = true
        '
        'GroupBox1
        '
        Me.GroupBox1.BackColor = System.Drawing.Color.WhiteSmoke
        Me.GroupBox1.Controls.Add(Me.grpEndPointAlkosto)
        Me.GroupBox1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupBox1.Location = New System.Drawing.Point(5, 5)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.GroupBox1.Size = New System.Drawing.Size(1698, 689)
        Me.GroupBox1.TabIndex = 1
        Me.GroupBox1.TabStop = false
        '
        'grpEndPointAlkosto
        '
        Me.grpEndPointAlkosto.Controls.Add(Me.TextBoxEndpoint2)
        Me.grpEndPointAlkosto.Controls.Add(Me.Label1)
        Me.grpEndPointAlkosto.Controls.Add(Me.TextBoxEndpoint1)
        Me.grpEndPointAlkosto.Controls.Add(Me.TextBoxNameService)
        Me.grpEndPointAlkosto.Controls.Add(Me.Label3)
        Me.grpEndPointAlkosto.Controls.Add(Me.Label2)
        Me.grpEndPointAlkosto.Location = New System.Drawing.Point(28, 34)
        Me.grpEndPointAlkosto.Name = "grpEndPointAlkosto"
        Me.grpEndPointAlkosto.Size = New System.Drawing.Size(1615, 203)
        Me.grpEndPointAlkosto.TabIndex = 16
        Me.grpEndPointAlkosto.TabStop = false
        Me.grpEndPointAlkosto.Text = "Alkosto"
        '
        'TextBoxEndpoint2
        '
        Me.TextBoxEndpoint2.Location = New System.Drawing.Point(343, 130)
        Me.TextBoxEndpoint2.Margin = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.TextBoxEndpoint2.MaxLength = 350
        Me.TextBoxEndpoint2.Name = "TextBoxEndpoint2"
        Me.TextBoxEndpoint2.Size = New System.Drawing.Size(818, 32)
        Me.TextBoxEndpoint2.TabIndex = 21
        '
        'Label1
        '
        Me.Label1.AutoSize = true
        Me.Label1.Location = New System.Drawing.Point(21, 130)
        Me.Label1.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(157, 26)
        Me.Label1.TabIndex = 20
        Me.Label1.Text = "Endpoint https:"
        '
        'TextBoxEndpoint1
        '
        Me.TextBoxEndpoint1.Location = New System.Drawing.Point(343, 87)
        Me.TextBoxEndpoint1.Margin = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.TextBoxEndpoint1.MaxLength = 350
        Me.TextBoxEndpoint1.Name = "TextBoxEndpoint1"
        Me.TextBoxEndpoint1.Size = New System.Drawing.Size(818, 32)
        Me.TextBoxEndpoint1.TabIndex = 19
        '
        'TextBoxNameService
        '
        Me.TextBoxNameService.Location = New System.Drawing.Point(343, 43)
        Me.TextBoxNameService.Margin = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.TextBoxNameService.MaxLength = 50
        Me.TextBoxNameService.Name = "TextBoxNameService"
        Me.TextBoxNameService.Size = New System.Drawing.Size(818, 32)
        Me.TextBoxNameService.TabIndex = 18
        '
        'Label3
        '
        Me.Label3.AutoSize = true
        Me.Label3.Location = New System.Drawing.Point(21, 87)
        Me.Label3.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(146, 26)
        Me.Label3.TabIndex = 17
        Me.Label3.Text = "Endpoint http:"
        '
        'Label2
        '
        Me.Label2.AutoSize = true
        Me.Label2.Location = New System.Drawing.Point(21, 43)
        Me.Label2.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(96, 26)
        Me.Label2.TabIndex = 16
        Me.Label2.Text = "Servicio:"
        '
        'TabConfiguration
        '
        Me.TabConfiguration.Controls.Add(Me.Configuration)
        Me.TabConfiguration.Location = New System.Drawing.Point(8, 40)
        Me.TabConfiguration.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.TabConfiguration.Name = "TabConfiguration"
        Me.TabConfiguration.Padding = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.TabConfiguration.Size = New System.Drawing.Size(1708, 699)
        Me.TabConfiguration.TabIndex = 2
        Me.TabConfiguration.Text = "Configuración Envío Xml"
        Me.TabConfiguration.UseVisualStyleBackColor = true
        '
        'Configuration
        '
        Me.Configuration.BackColor = System.Drawing.Color.WhiteSmoke
        Me.Configuration.Controls.Add(Me.btnConfigurar)
        Me.Configuration.Controls.Add(Me.dtpEnvio)
        Me.Configuration.Controls.Add(Me.Label6)
        Me.Configuration.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Configuration.Location = New System.Drawing.Point(6, 6)
        Me.Configuration.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.Configuration.Name = "Configuration"
        Me.Configuration.Padding = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.Configuration.Size = New System.Drawing.Size(1696, 687)
        Me.Configuration.TabIndex = 2
        Me.Configuration.TabStop = false
        '
        'btnConfigurar
        '
        Me.btnConfigurar.Location = New System.Drawing.Point(577, 190)
        Me.btnConfigurar.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.btnConfigurar.Name = "btnConfigurar"
        Me.btnConfigurar.Size = New System.Drawing.Size(162, 46)
        Me.btnConfigurar.TabIndex = 14
        Me.btnConfigurar.Text = "Guardar"
        Me.btnConfigurar.UseVisualStyleBackColor = true
        '
        'dtpEnvio
        '
        Me.dtpEnvio.CustomFormat = "HH:00:00 tt"
        Me.dtpEnvio.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpEnvio.Location = New System.Drawing.Point(306, 110)
        Me.dtpEnvio.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.dtpEnvio.Name = "dtpEnvio"
        Me.dtpEnvio.ShowUpDown = true
        Me.dtpEnvio.Size = New System.Drawing.Size(428, 32)
        Me.dtpEnvio.TabIndex = 13
        Me.dtpEnvio.Value = New Date(2018, 5, 8, 15, 39, 14, 0)
        '
        'Label6
        '
        Me.Label6.AutoSize = true
        Me.Label6.Location = New System.Drawing.Point(86, 110)
        Me.Label6.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(194, 26)
        Me.Label6.TabIndex = 4
        Me.Label6.Text = "Hora de envio xml "
        '
        'frmSupplierFE
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(13!, 26!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.TabListDetailSupplier)
        Me.Margin = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.Name = "frmSupplierFE"
        Me.Size = New System.Drawing.Size(1724, 806)
        Me.Controls.SetChildIndex(Me.TabListDetailSupplier, 0)
        Me.TabListDetailSupplier.ResumeLayout(false)
        Me.TabListSupplier.ResumeLayout(false)
        CType(Me.grdListSupplier,System.ComponentModel.ISupportInitialize).EndInit
        Me.TabDetailSupplier.ResumeLayout(false)
        Me.GroupBox1.ResumeLayout(false)
        Me.grpEndPointAlkosto.ResumeLayout(false)
        Me.grpEndPointAlkosto.PerformLayout
        Me.TabConfiguration.ResumeLayout(false)
        Me.Configuration.ResumeLayout(false)
        Me.Configuration.PerformLayout
        Me.ResumeLayout(false)

End Sub

        Private Sub frmSupplierFE_Load(sender As Object, e As EventArgs) Handles MyBase.Load

            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)

            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)

            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)


            Call gTlbSaveToolBarState(Me.Name)

            Me.TabListDetailSupplier.Enabled = True

            Call ListSupplierEndpoints()

            Call Configurationxml()


        End Sub

        Private Sub ListSupplierEndpoints()

            Dim dsSupplierFE As New DataSet
            Dim clsSupplier As New clsSupplierFE

            clsSupplier.MstrUdlFileName1 = gstrBackOfficeUDLName
            dsSupplierFE = clsSupplier.List

            dsSupplierFE.Tables(0).TableName = "FE_SupplierInfo"

            MintRowCount1 = dsSupplierFE.Tables(0).Rows.Count - 1


            Me.grdListSupplier.DataSource = dsSupplierFE.Tables(0)

            Me.grdListSupplier.TableStyles(0).MappingName = dsSupplierFE.Tables(0).TableName
            Me.grdListSupplier.TableStyles(0).GridColumnStyles(0).MappingName = "ID"
            Me.grdListSupplier.TableStyles(0).GridColumnStyles(0).HeaderText = "ID"

            Me.grdListSupplier.TableStyles(0).GridColumnStyles(1).MappingName = "Servicio"
            Me.grdListSupplier.TableStyles(0).GridColumnStyles(1).HeaderText = "Servicio"
            Me.grdListSupplier.TableStyles(0).GridColumnStyles(1).Width = 180

            Me.grdListSupplier.TableStyles(0).GridColumnStyles(2).MappingName = "Endpoint_Http"
            Me.grdListSupplier.TableStyles(0).GridColumnStyles(2).HeaderText = "Endpoint Http"
            Me.grdListSupplier.TableStyles(0).GridColumnStyles(2).Width = 580

            Me.grdListSupplier.TableStyles(0).GridColumnStyles(3).MappingName = "Endpoint_Https"
            Me.grdListSupplier.TableStyles(0).GridColumnStyles(3).HeaderText = "Endpoint Https"
            Me.grdListSupplier.TableStyles(0).GridColumnStyles(3).Width = 580



        End Sub


        Private Sub Configurationxml()

            Dim TimeConfiguration As String
            Dim clsSupplier As New clsSupplierFE

            clsSupplier.MstrUdlFileName1 = gstrBackOfficeUDLName
            TimeConfiguration = clsSupplier.ListConfigurationXML


            Me.dtpEnvio.Text = TimeConfiguration


        End Sub
        Friend WithEvents DataGridTableStyle1 As Windows.Forms.DataGridTableStyle

        Public Property MintRowCount1 As Integer
            Get
                Return mintRowCount
            End Get
            Set(value As Integer)
                mintRowCount = value
            End Set
        End Property

        Public Property IdSupplier1 As Integer
            Get
                Return idSupplier
            End Get
            Set(value As Integer)
                idSupplier = value
            End Set
        End Property

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                    Call gFirstitem(Me.grdListSupplier)
                    Call EditItem()
                Case 1 'Anterior
                    Call gPrevItem(Me.grdListSupplier)
                    Call EditItem()
                Case 2 'Siguiente
                    Call gNextItem(Me.grdListSupplier, mintRowCount)
                    Call EditItem()
                Case 3 'Ultimo
                    Call gLastItem(Me.grdListSupplier, mintRowCount)
                    Call EditItem()
                Case 4 'Buscar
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
                    TabDetailSupplier.Enabled = True
                    Me.TextBoxNameService.Enabled = True
                    Me.TextBoxEndpoint1.Enabled = True
                    Me.TextBoxEndpoint1.Enabled = True
                    Me.TabListDetailSupplier.SelectedTab = Me.TabDetailSupplier

                Case 7 'Grabar
                    Call SaveItem()
                Case 8 'DesHacer
                    Call gTlbActivateNavigation()

                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

                    Call gTlbSaveToolBarState(Me.Name)


                    Me.TabDetailSupplier.Enabled = False
                    Me.TabListDetailSupplier.SelectedTab = Me.TabListSupplier

                Case 10 'Exit
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub

        Private Sub NewItem()
            idSupplier = 0
            Me.TabDetailSupplier.Enabled = True
            Me.TabListDetailSupplier.SelectedTab = Me.TabDetailSupplier
            clean()

            Me.TextBoxNameService.Enabled = True
            Me.TextBoxEndpoint1.Enabled = True
            Me.TextBoxEndpoint2.Enabled = True


            Call gTlbDeActivateNavigation()

            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)

            Call gTlbSaveToolBarState(Me.Name)
        End Sub

        Private Sub clean()
            For Each control As Windows.Forms.Control In Me.GroupBox1.Controls
                If TypeOf (control) Is System.Windows.Forms.TextBox Then
                    CType(control, TextBox).Text = ""
                End If

            Next
        End Sub

        Private Sub EditItem()

            TextBoxNameService.Text = Me.grdListSupplier.Item(Me.grdListSupplier.CurrentCell.RowNumber, 1).ToString
            TextBoxEndpoint1.Text = Me.grdListSupplier.Item(Me.grdListSupplier.CurrentCell.RowNumber, 2).ToString
            TextBoxEndpoint2.Text = Me.grdListSupplier.Item(Me.grdListSupplier.CurrentCell.RowNumber, 3).ToString
            idSupplier = Integer.Parse(Me.grdListSupplier.Item(Me.grdListSupplier.CurrentCell.RowNumber, 0).ToString)
        End Sub

        Private Sub SaveItem()
            Dim objAppParamByTAB As clsSupplierFE
            objAppParamByTAB = New clsSupplierFE

            Try
                If mValidate() = True Then
                    With objAppParamByTAB
                        .SupID1 = idSupplier
                        .MstrUdlFileName1 = gstrBackOfficeUDLName
                        .SupEndpoint1 = TextBoxEndpoint1.Text
                        .SupEndpointHttps1 = TextBoxEndpoint2.Text
                        .SupService1 = TextBoxNameService.Text
                        .Save()
                    End With
                    MessageBox.Show("Configuración almacenada con exito", "Facturación Electronica", MessageBoxButtons.OK)
                    Call gTlbActivateNavigation()

                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

                    Call gTlbSaveToolBarState(Me.Name)

                    Me.TextBoxNameService.Enabled = False

                    Me.TabDetailSupplier.Enabled = False
                    Me.TabListDetailSupplier.SelectedTab = Me.TabListSupplier
                End If

                Call ListSupplierEndpoints()
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)

            Finally
                objAppParamByTAB = Nothing
            End Try
        End Sub

        Private Function mValidate() As Boolean
            Dim res As Boolean = True
            If (RTrim(LTrim(Trim(TextBoxNameService.Text))).Equals("") Or RTrim(LTrim(Trim(TextBoxEndpoint1.Text))).Equals("") Or RTrim(LTrim(Trim(TextBoxEndpoint2.Text))).Equals("")) Then
                MsgBox("Todos los campos son obligatorios")
                res = False
            End If
            Return res

        End Function

        Friend WithEvents TabConfiguration As TabPage
        Friend WithEvents Configuration As GroupBox
        Friend WithEvents dtpEnvio As DateTimePicker
        Friend WithEvents btnConfigurar As Button

        Private Sub btnConfigurar_Click(sender As Object, e As EventArgs) Handles btnConfigurar.Click

            Dim objAppParamByTAB As clsSupplierFE
            objAppParamByTAB = New clsSupplierFE

            Try

                With objAppParamByTAB
                    .MstrUdlFileName1 = gstrBackOfficeUDLName
                    .TimeEjecution1 = dtpEnvio.Value.ToString("HH:mm:ss")
                    .SaveConfiguration(gstrUsuario)
                End With

                MessageBox.Show("Se guardo correctamente la configuración", "Configuración envío XML", MessageBoxButtons.OK, MessageBoxIcon.None)
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)

            Finally
                objAppParamByTAB = Nothing
            End Try
        End Sub

        Friend WithEvents grpEndPointAlkosto As GroupBox
        Friend WithEvents TextBoxEndpoint2 As TextBox
        Friend WithEvents Label1 As IntegraMenuUserC.uscLabel
        Friend WithEvents TextBoxEndpoint1 As TextBox
        Friend WithEvents TextBoxNameService As TextBox
        Friend WithEvents Label3 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label2 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label6 As IntegraMenuUserC.uscLabel
    End Class
End Namespace
