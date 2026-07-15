#Region "Creation And Modification Information"
'********************CREATION DATE: FEBRUARY 10 2004***************
'********************DEVELOPED BY:  ELKIN RODRIGUEZ M***************
'********************MODIFIED BY:   ELKIN RODRIGUEZ M***************
#End Region
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Administration
    Public Class frmCountry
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
        Friend WithEvents lblIATACode As IntegraMenuUserC.uscLabel
        Friend WithEvents lblName As IntegraMenuUserC.uscLabel
        Friend WithEvents txtCode As System.Windows.Forms.TextBox
        Friend WithEvents txtName As System.Windows.Forms.TextBox
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents tabCountries As System.Windows.Forms.TabControl
        Friend WithEvents tabListCountries As System.Windows.Forms.TabPage
        Friend WithEvents grdListCountries As System.Windows.Forms.DataGrid
        Friend WithEvents txtCodigoDIAN As System.Windows.Forms.TextBox
        Friend WithEvents Label1 As IntegraMenuUserC.uscLabel
        Friend WithEvents tabDetailCountry As System.Windows.Forms.TabPage
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmCountry))
            Me.tabCountries = New System.Windows.Forms.TabControl()
            Me.tabListCountries = New System.Windows.Forms.TabPage()
            Me.grdListCountries = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.tabDetailCountry = New System.Windows.Forms.TabPage()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.txtCodigoDIAN = New System.Windows.Forms.TextBox()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.txtName = New System.Windows.Forms.TextBox()
            Me.txtCode = New System.Windows.Forms.TextBox()
            Me.lblName = New IntegraMenuUserC.uscLabel()
            Me.lblIATACode = New IntegraMenuUserC.uscLabel()
            Me.tabCountries.SuspendLayout()
            Me.tabListCountries.SuspendLayout()
            CType(Me.grdListCountries, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.tabDetailCountry.SuspendLayout()
            Me.GroupBox1.SuspendLayout()
            Me.SuspendLayout()
            '
            'imageList1
            '
            Me.imageList1.ImageStream = CType(resources.GetObject("imageList1.ImageStream"), System.Windows.Forms.ImageListStreamer)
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
            'tabCountries
            '
            Me.tabCountries.Controls.Add(Me.tabListCountries)
            Me.tabCountries.Controls.Add(Me.tabDetailCountry)
            Me.tabCountries.Dock = System.Windows.Forms.DockStyle.Fill
            Me.tabCountries.Location = New System.Drawing.Point(0, 59)
            Me.tabCountries.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
            Me.tabCountries.Name = "tabCountries"
            Me.tabCountries.SelectedIndex = 0
            Me.tabCountries.Size = New System.Drawing.Size(1891, 937)
            Me.tabCountries.TabIndex = 0
            '
            'tabListCountries
            '
            Me.tabListCountries.Controls.Add(Me.grdListCountries)
            Me.tabListCountries.Location = New System.Drawing.Point(8, 40)
            Me.tabListCountries.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
            Me.tabListCountries.Name = "tabListCountries"
            Me.tabListCountries.Size = New System.Drawing.Size(1875, 889)
            Me.tabListCountries.TabIndex = 0
            Me.tabListCountries.Text = "Lista"
            '
            'grdListCountries
            '
            Me.grdListCountries.DataMember = ""
            Me.grdListCountries.Dock = System.Windows.Forms.DockStyle.Fill
            Me.grdListCountries.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdListCountries.Location = New System.Drawing.Point(0, 0)
            Me.grdListCountries.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
            Me.grdListCountries.Name = "grdListCountries"
            Me.grdListCountries.ReadOnly = True
            Me.grdListCountries.Size = New System.Drawing.Size(1875, 889)
            Me.grdListCountries.TabIndex = 0
            Me.grdListCountries.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
            '
            'DataGridTableStyle1
            '
            Me.DataGridTableStyle1.DataGrid = Me.grdListCountries
            Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2})
            Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.DataGridTableStyle1.ReadOnly = True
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
            Me.DataGridTextBoxColumn2.Width = 200
            '
            'tabDetailCountry
            '
            Me.tabDetailCountry.Controls.Add(Me.GroupBox1)
            Me.tabDetailCountry.Location = New System.Drawing.Point(8, 40)
            Me.tabDetailCountry.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
            Me.tabDetailCountry.Name = "tabDetailCountry"
            Me.tabDetailCountry.Size = New System.Drawing.Size(1875, 889)
            Me.tabDetailCountry.TabIndex = 1
            Me.tabDetailCountry.Text = "Detalle"
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.txtCodigoDIAN)
            Me.GroupBox1.Controls.Add(Me.Label1)
            Me.GroupBox1.Controls.Add(Me.txtName)
            Me.GroupBox1.Controls.Add(Me.txtCode)
            Me.GroupBox1.Controls.Add(Me.lblName)
            Me.GroupBox1.Controls.Add(Me.lblIATACode)
            Me.GroupBox1.Dock = System.Windows.Forms.DockStyle.Fill
            Me.GroupBox1.Location = New System.Drawing.Point(0, 0)
            Me.GroupBox1.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Padding = New System.Windows.Forms.Padding(7, 6, 7, 6)
            Me.GroupBox1.Size = New System.Drawing.Size(1875, 889)
            Me.GroupBox1.TabIndex = 0
            Me.GroupBox1.TabStop = False
            '
            'txtCodigoDIAN
            '
            Me.txtCodigoDIAN.Location = New System.Drawing.Point(208, 150)
            Me.txtCodigoDIAN.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
            Me.txtCodigoDIAN.MaxLength = 50
            Me.txtCodigoDIAN.Name = "txtCodigoDIAN"
            Me.txtCodigoDIAN.Size = New System.Drawing.Size(249, 32)
            Me.txtCodigoDIAN.TabIndex = 2
            '
            'Label1
            '
            Me.Label1.AutoSize = True
            Me.Label1.Location = New System.Drawing.Point(39, 156)
            Me.Label1.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(146, 26)
            Me.Label1.TabIndex = 3
            Me.Label1.Text = "Código DIAN:"
            '
            'txtName
            '
            Me.txtName.Location = New System.Drawing.Point(208, 98)
            Me.txtName.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
            Me.txtName.MaxLength = 50
            Me.txtName.Name = "txtName"
            Me.txtName.Size = New System.Drawing.Size(619, 32)
            Me.txtName.TabIndex = 1
            '
            'txtCode
            '
            Me.txtCode.Location = New System.Drawing.Point(208, 46)
            Me.txtCode.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
            Me.txtCode.MaxLength = 3
            Me.txtCode.Name = "txtCode"
            Me.txtCode.Size = New System.Drawing.Size(249, 32)
            Me.txtCode.TabIndex = 0
            '
            'lblName
            '
            Me.lblName.AutoSize = True
            Me.lblName.Location = New System.Drawing.Point(39, 104)
            Me.lblName.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
            Me.lblName.Name = "lblName"
            Me.lblName.Size = New System.Drawing.Size(96, 26)
            Me.lblName.TabIndex = 1
            Me.lblName.Text = "Nombre:"
            '
            'lblIATACode
            '
            Me.lblIATACode.AutoSize = True
            Me.lblIATACode.Location = New System.Drawing.Point(39, 52)
            Me.lblIATACode.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
            Me.lblIATACode.Name = "lblIATACode"
            Me.lblIATACode.Size = New System.Drawing.Size(141, 26)
            Me.lblIATACode.TabIndex = 0
            Me.lblIATACode.Text = "Código IATA:"
            '
            'frmCountry
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(13.0!, 26.0!)
            Me.Controls.Add(Me.tabCountries)
            Me.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
            Me.Name = "frmCountry"
            Me.Controls.SetChildIndex(Me.tabCountries, 0)
            Me.tabCountries.ResumeLayout(False)
            Me.tabListCountries.ResumeLayout(False)
            CType(Me.grdListCountries, System.ComponentModel.ISupportInitialize).EndInit()
            Me.tabDetailCountry.ResumeLayout(False)
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

#End Region

        Private mintRowCount

        Private Sub frmCountry_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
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

            Me.tabDetailCountry.Enabled = False

            Call ListGrilla()
        End Sub

        Function ListGrilla(Optional ByVal strName As String = "")
            Dim objCountries As New Countries.clsCountries
            Dim dsCountries As DataSet

            Try
                objCountries.UdlFileName = gstrBackOfficeUDLName

                objCountries.Name = strName

                dsCountries = objCountries.List

                mintRowCount = dsCountries.Tables(0).Rows.Count - 1

                Me.grdListCountries.DataSource = dsCountries.Tables(0)
                Me.grdListCountries.TableStyles(0).MappingName = dsCountries.Tables(0).TableName
                Me.grdListCountries.TableStyles(0).GridColumnStyles(0).MappingName = "IATACode"
                Me.grdListCountries.TableStyles(0).GridColumnStyles(1).MappingName = "Name"

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objCountries = Nothing
            End Try
        End Function

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                    Call gFirstitem(Me.grdListCountries)
                    Call EditItem()
                Case 1 'Anterior
                    Call gPrevItem(Me.grdListCountries)
                    Call EditItem()
                Case 2 'Siguiente
                    Call gNextItem(Me.grdListCountries, mintRowCount)
                    Call EditItem()
                Case 3 'Ultimo
                    Call gLastItem(Me.grdListCountries, mintRowCount)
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
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)

                    Call gTlbSaveToolBarState(Me.Name)

                    Me.tabDetailCountry.Enabled = True

                    Me.tabCountries.SelectedTab = Me.tabDetailCountry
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

                    Me.tabDetailCountry.Enabled = False

                    Me.tabCountries.SelectedTab = Me.tabListCountries
                Case 9 'Borrar
                    Call DeleteItem()
                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub

        Private Sub NewItem()
            Me.tabDetailCountry.Enabled = True

            Me.tabCountries.SelectedTab = Me.tabDetailCountry

            Me.txtCode.Text = ""
            Me.txtName.Text = ""
            Me.txtCodigoDIAN.Text = ""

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
            Dim objCountries As New Countries.clsCountries

            Try
                objCountries.UdlFileName = gstrBackOfficeUDLName
                objCountries.IataCode = Me.grdListCountries.Item(Me.grdListCountries.CurrentCell.RowNumber, 0)

                With objCountries
                    .Load()

                    Me.txtCode.Text = .IataCode
                    Me.txtName.Text = .Name
                    Me.txtCodigoDIAN.Text = .DIAN

                End With

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objCountries = Nothing
            End Try
        End Sub

        Private Sub SaveItem()
            Dim objCountries As New Countries.clsCountries

            If mValidate = True Then
                Try
                    objCountries.UdlFileName = gstrBackOfficeUDLName
                    objCountries.IataCode = Me.txtCode.Text
                    objCountries.Name = Me.txtName.Text
                    objCountries.DIAN = Me.txtCodigoDIAN.Text

                    objCountries.Save(gstrUsuario)

                    Call gTlbActivateNavigation()

                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)

                    Call gTlbSaveToolBarState(Me.Name)

                    Call ListGrilla()

                    Me.tabDetailCountry.Enabled = False
                    Me.tabCountries.SelectedTab = Me.tabListCountries

                Catch ex As Exception
                    MessageBox.Show(ex.Message, Me.Text)
                Finally
                    objCountries = Nothing
                End Try
            End If
        End Sub

        Private Sub Search()

        End Sub

        Private Sub DeleteItem()

        End Sub

        Private Function mValidate() As Boolean
            mValidate = True

            If Len(Me.txtCode.Text) < 2 Then
                MessageBox.Show("Falta Digitar el Código", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                mValidate = False
                Exit Function
            End If

            If Len(Me.txtName.Text) = 0 Then
                MessageBox.Show("Falta Digitar el nombre del País", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                mValidate = False
                Exit Function
            End If
        End Function

        Private Sub tabCountries_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles tabCountries.SelectedIndexChanged
            If Me.tabCountries.SelectedTab Is Me.tabDetailCountry Then
                If Me.grdListCountries.DataSource.Rows.Count > 0 Then
                    Call EditItem()
                End If
            End If
        End Sub
    End Class
End Namespace

