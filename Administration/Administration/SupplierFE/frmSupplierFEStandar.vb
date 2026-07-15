Imports System.Windows.Forms
Imports BackOffice.Backoffice
Imports BasicTables

Namespace Administration
    Public Class frmSupplierFEStandar
        Inherits IntegraMenuUserC.ucIntegraBase
        Public Event Desechar(ByVal TagID As Integer)
        Private mintRowCount As Integer
        Private idSupplier As Integer
        Friend WithEvents TabListDetailSupplier As Windows.Forms.TabControl
        Friend WithEvents TabDetailSupplier As Windows.Forms.TabPage
        Friend WithEvents GroupBox1 As Windows.Forms.GroupBox
        Friend WithEvents TextBoxEndpoint1 As Windows.Forms.TextBox
        Friend WithEvents TextBoxNameService As Windows.Forms.TextBox


        Public Sub New()
            MyBase.New()
            Me.InitializeComponent()

        End Sub


        Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmSupplierFEStandar))
        Me.TabListDetailSupplier = New System.Windows.Forms.TabControl()
        Me.TabDetailSupplier = New System.Windows.Forms.TabPage()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.TextBoxEndpoint2 = New System.Windows.Forms.TextBox()
        Me.Label1 = New IntegraMenuUserC.uscLabel()
        Me.TextBoxEndpoint1 = New System.Windows.Forms.TextBox()
        Me.TextBoxNameService = New System.Windows.Forms.TextBox()
        Me.Label3 = New IntegraMenuUserC.uscLabel()
        Me.Label2 = New IntegraMenuUserC.uscLabel()
        Me.UscLabel1 = New IntegraMenuUserC.uscLabel()
        Me.UscLabel2 = New IntegraMenuUserC.uscLabel()
        Me.TextBox1 = New System.Windows.Forms.TextBox()
        Me.UscLabel3 = New IntegraMenuUserC.uscLabel()
        Me.TextBox2 = New System.Windows.Forms.TextBox()
        Me.UscLabel4 = New IntegraMenuUserC.uscLabel()
        Me.TextBox3 = New System.Windows.Forms.TextBox()
        Me.UscLabel5 = New IntegraMenuUserC.uscLabel()
        Me.TextBox4 = New System.Windows.Forms.TextBox()
        Me.UscLabel6 = New IntegraMenuUserC.uscLabel()
        Me.TextBox5 = New System.Windows.Forms.TextBox()
        Me.UscLabel7 = New IntegraMenuUserC.uscLabel()
        Me.TextBox6 = New System.Windows.Forms.TextBox()
        Me.UscLabel8 = New IntegraMenuUserC.uscLabel()
        Me.TabListDetailSupplier.SuspendLayout
        Me.TabDetailSupplier.SuspendLayout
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
        'TabListDetailSupplier
        '
        Me.TabListDetailSupplier.Controls.Add(Me.TabDetailSupplier)
        Me.TabListDetailSupplier.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TabListDetailSupplier.Location = New System.Drawing.Point(0, 56)
        Me.TabListDetailSupplier.Margin = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.TabListDetailSupplier.Name = "TabListDetailSupplier"
        Me.TabListDetailSupplier.SelectedIndex = 0
        Me.TabListDetailSupplier.Size = New System.Drawing.Size(1724, 750)
        Me.TabListDetailSupplier.TabIndex = 11
        '
        'TabDetailSupplier
        '
        Me.TabDetailSupplier.Controls.Add(Me.GroupBox1)
        Me.TabDetailSupplier.Location = New System.Drawing.Point(8, 40)
        Me.TabDetailSupplier.Margin = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.TabDetailSupplier.Name = "TabDetailSupplier"
        Me.TabDetailSupplier.Padding = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.TabDetailSupplier.Size = New System.Drawing.Size(1708, 702)
        Me.TabDetailSupplier.TabIndex = 1
        Me.TabDetailSupplier.Text = "Detalle"
        Me.TabDetailSupplier.UseVisualStyleBackColor = true
        '
        'GroupBox1
        '
        Me.GroupBox1.BackColor = System.Drawing.Color.WhiteSmoke
        Me.GroupBox1.Controls.Add(Me.TextBox6)
        Me.GroupBox1.Controls.Add(Me.UscLabel8)
        Me.GroupBox1.Controls.Add(Me.TextBox5)
        Me.GroupBox1.Controls.Add(Me.UscLabel7)
        Me.GroupBox1.Controls.Add(Me.TextBox4)
        Me.GroupBox1.Controls.Add(Me.UscLabel6)
        Me.GroupBox1.Controls.Add(Me.TextBox3)
        Me.GroupBox1.Controls.Add(Me.UscLabel5)
        Me.GroupBox1.Controls.Add(Me.TextBox2)
        Me.GroupBox1.Controls.Add(Me.UscLabel4)
        Me.GroupBox1.Controls.Add(Me.TextBox1)
        Me.GroupBox1.Controls.Add(Me.UscLabel3)
        Me.GroupBox1.Controls.Add(Me.UscLabel2)
        Me.GroupBox1.Controls.Add(Me.UscLabel1)
        Me.GroupBox1.Controls.Add(Me.TextBoxEndpoint2)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.TextBoxEndpoint1)
        Me.GroupBox1.Controls.Add(Me.TextBoxNameService)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupBox1.Location = New System.Drawing.Point(5, 5)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.GroupBox1.Size = New System.Drawing.Size(1698, 692)
        Me.GroupBox1.TabIndex = 1
        Me.GroupBox1.TabStop = false
        '
        'TextBoxEndpoint2
        '
        Me.TextBoxEndpoint2.Location = New System.Drawing.Point(356, 206)
        Me.TextBoxEndpoint2.Margin = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.TextBoxEndpoint2.MaxLength = 350
        Me.TextBoxEndpoint2.Name = "TextBoxEndpoint2"
        Me.TextBoxEndpoint2.Size = New System.Drawing.Size(818, 32)
        Me.TextBoxEndpoint2.TabIndex = 15
        '
        'Label1
        '
        Me.Label1.AutoSize = true
        Me.Label1.Location = New System.Drawing.Point(34, 206)
        Me.Label1.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(157, 26)
        Me.Label1.TabIndex = 14
        Me.Label1.Text = "Endpoint https:"
        '
        'TextBoxEndpoint1
        '
        Me.TextBoxEndpoint1.Location = New System.Drawing.Point(356, 164)
        Me.TextBoxEndpoint1.Margin = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.TextBoxEndpoint1.MaxLength = 350
        Me.TextBoxEndpoint1.Name = "TextBoxEndpoint1"
        Me.TextBoxEndpoint1.Size = New System.Drawing.Size(818, 32)
        Me.TextBoxEndpoint1.TabIndex = 13
        '
        'TextBoxNameService
        '
        Me.TextBoxNameService.Location = New System.Drawing.Point(365, 270)
        Me.TextBoxNameService.Margin = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.TextBoxNameService.MaxLength = 50
        Me.TextBoxNameService.Name = "TextBoxNameService"
        Me.TextBoxNameService.Size = New System.Drawing.Size(818, 32)
        Me.TextBoxNameService.TabIndex = 12
        '
        'Label3
        '
        Me.Label3.AutoSize = true
        Me.Label3.Location = New System.Drawing.Point(34, 164)
        Me.Label3.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(146, 26)
        Me.Label3.TabIndex = 5
        Me.Label3.Text = "Endpoint http:"
        '
        'Label2
        '
        Me.Label2.AutoSize = true
        Me.Label2.Location = New System.Drawing.Point(34, 270)
        Me.Label2.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(135, 26)
        Me.Label2.TabIndex = 4
        Me.Label2.Text = "Namespace:"
        '
        'UscLabel1
        '
        Me.UscLabel1.AutoSize = true
        Me.UscLabel1.Location = New System.Drawing.Point(27, 53)
        Me.UscLabel1.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.UscLabel1.Name = "UscLabel1"
        Me.UscLabel1.Size = New System.Drawing.Size(118, 26)
        Me.UscLabel1.TabIndex = 16
        Me.UscLabel1.Text = "Proveedor:"
        '
        'UscLabel2
        '
        Me.UscLabel2.AutoSize = true
        Me.UscLabel2.Location = New System.Drawing.Point(27, 113)
        Me.UscLabel2.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.UscLabel2.Name = "UscLabel2"
        Me.UscLabel2.Size = New System.Drawing.Size(90, 26)
        Me.UscLabel2.TabIndex = 17
        Me.UscLabel2.Text = "Metodo:"
        '
        'TextBox1
        '
        Me.TextBox1.Location = New System.Drawing.Point(358, 330)
        Me.TextBox1.Margin = New System.Windows.Forms.Padding(5)
        Me.TextBox1.MaxLength = 50
        Me.TextBox1.Name = "TextBox1"
        Me.TextBox1.Size = New System.Drawing.Size(818, 32)
        Me.TextBox1.TabIndex = 19
        '
        'UscLabel3
        '
        Me.UscLabel3.AutoSize = true
        Me.UscLabel3.Location = New System.Drawing.Point(27, 330)
        Me.UscLabel3.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.UscLabel3.Name = "UscLabel3"
        Me.UscLabel3.Size = New System.Drawing.Size(80, 26)
        Me.UscLabel3.TabIndex = 18
        Me.UscLabel3.Text = "Prefijo:"
        '
        'TextBox2
        '
        Me.TextBox2.Location = New System.Drawing.Point(358, 385)
        Me.TextBox2.Margin = New System.Windows.Forms.Padding(5)
        Me.TextBox2.MaxLength = 50
        Me.TextBox2.Name = "TextBox2"
        Me.TextBox2.Size = New System.Drawing.Size(818, 32)
        Me.TextBox2.TabIndex = 21
        '
        'UscLabel4
        '
        Me.UscLabel4.AutoSize = true
        Me.UscLabel4.Location = New System.Drawing.Point(27, 385)
        Me.UscLabel4.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.UscLabel4.Name = "UscLabel4"
        Me.UscLabel4.Size = New System.Drawing.Size(62, 26)
        Me.UscLabel4.TabIndex = 20
        Me.UscLabel4.Text = "Raíz:"
        '
        'TextBox3
        '
        Me.TextBox3.Location = New System.Drawing.Point(365, 442)
        Me.TextBox3.Margin = New System.Windows.Forms.Padding(5)
        Me.TextBox3.MaxLength = 50
        Me.TextBox3.Name = "TextBox3"
        Me.TextBox3.Size = New System.Drawing.Size(818, 32)
        Me.TextBox3.TabIndex = 23
        '
        'UscLabel5
        '
        Me.UscLabel5.AutoSize = true
        Me.UscLabel5.Location = New System.Drawing.Point(34, 442)
        Me.UscLabel5.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.UscLabel5.Name = "UscLabel5"
        Me.UscLabel5.Size = New System.Drawing.Size(83, 26)
        Me.UscLabel5.TabIndex = 22
        Me.UscLabel5.Text = "Origen:"
        '
        'TextBox4
        '
        Me.TextBox4.Location = New System.Drawing.Point(365, 500)
        Me.TextBox4.Margin = New System.Windows.Forms.Padding(5)
        Me.TextBox4.MaxLength = 50
        Me.TextBox4.Name = "TextBox4"
        Me.TextBox4.Size = New System.Drawing.Size(818, 32)
        Me.TextBox4.TabIndex = 25
        '
        'UscLabel6
        '
        Me.UscLabel6.AutoSize = true
        Me.UscLabel6.Location = New System.Drawing.Point(34, 500)
        Me.UscLabel6.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.UscLabel6.Name = "UscLabel6"
        Me.UscLabel6.Size = New System.Drawing.Size(84, 26)
        Me.UscLabel6.TabIndex = 24
        Me.UscLabel6.Text = "Tokem:"
        '
        'TextBox5
        '
        Me.TextBox5.Location = New System.Drawing.Point(356, 560)
        Me.TextBox5.Margin = New System.Windows.Forms.Padding(5)
        Me.TextBox5.MaxLength = 50
        Me.TextBox5.Name = "TextBox5"
        Me.TextBox5.Size = New System.Drawing.Size(818, 32)
        Me.TextBox5.TabIndex = 27
        '
        'UscLabel7
        '
        Me.UscLabel7.AutoSize = true
        Me.UscLabel7.Location = New System.Drawing.Point(25, 560)
        Me.UscLabel7.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.UscLabel7.Name = "UscLabel7"
        Me.UscLabel7.Size = New System.Drawing.Size(248, 26)
        Me.UscLabel7.TabIndex = 26
        Me.UscLabel7.Text = "Código de Autenticación"
        '
        'TextBox6
        '
        Me.TextBox6.Location = New System.Drawing.Point(356, 624)
        Me.TextBox6.Margin = New System.Windows.Forms.Padding(5)
        Me.TextBox6.MaxLength = 50
        Me.TextBox6.Name = "TextBox6"
        Me.TextBox6.Size = New System.Drawing.Size(818, 32)
        Me.TextBox6.TabIndex = 29
        '
        'UscLabel8
        '
        Me.UscLabel8.AutoSize = true
        Me.UscLabel8.Location = New System.Drawing.Point(25, 624)
        Me.UscLabel8.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.UscLabel8.Name = "UscLabel8"
        Me.UscLabel8.Size = New System.Drawing.Size(75, 26)
        Me.UscLabel8.TabIndex = 28
        Me.UscLabel8.Text = "Canal:"
        '
        'frmSupplierFEStandar
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(13!, 26!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.TabListDetailSupplier)
        Me.Margin = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.Name = "frmSupplierFEStandar"
        Me.Size = New System.Drawing.Size(1724, 806)
        Me.Controls.SetChildIndex(Me.TabListDetailSupplier, 0)
        Me.TabListDetailSupplier.ResumeLayout(false)
        Me.TabDetailSupplier.ResumeLayout(false)
        Me.GroupBox1.ResumeLayout(false)
        Me.GroupBox1.PerformLayout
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

        Friend WithEvents TextBoxEndpoint2 As Windows.Forms.TextBox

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

        Private Sub btnConfigurar_Click(sender As Object, e As EventArgs) 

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

        Friend WithEvents Label3 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label2 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label1 As IntegraMenuUserC.uscLabel
        Friend WithEvents TextBox6 As TextBox
        Friend WithEvents UscLabel8 As IntegraMenuUserC.uscLabel
        Friend WithEvents TextBox5 As TextBox
        Friend WithEvents UscLabel7 As IntegraMenuUserC.uscLabel
        Friend WithEvents TextBox4 As TextBox
        Friend WithEvents UscLabel6 As IntegraMenuUserC.uscLabel
        Friend WithEvents TextBox3 As TextBox
        Friend WithEvents UscLabel5 As IntegraMenuUserC.uscLabel
        Friend WithEvents TextBox2 As TextBox
        Friend WithEvents UscLabel4 As IntegraMenuUserC.uscLabel
        Friend WithEvents TextBox1 As TextBox
        Friend WithEvents UscLabel3 As IntegraMenuUserC.uscLabel
        Friend WithEvents UscLabel2 As IntegraMenuUserC.uscLabel
        Friend WithEvents UscLabel1 As IntegraMenuUserC.uscLabel
    End Class
End Namespace
