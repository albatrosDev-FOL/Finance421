Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Administration
    Public Class frmCities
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
        Friend WithEvents lstCountryIATACode As System.Windows.Forms.ComboBox
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents grdListCities As System.Windows.Forms.DataGrid
        Friend WithEvents tabCities As System.Windows.Forms.TabControl
        Friend WithEvents tabListCities As System.Windows.Forms.TabPage
        Friend WithEvents tabDetailsCity As System.Windows.Forms.TabPage
        Friend WithEvents lblICA As IntegraMenuUserC.uscLabel
        Friend WithEvents txtICA As System.Windows.Forms.TextBox
        Friend WithEvents txtBase As System.Windows.Forms.TextBox
        Friend WithEvents lblBase As IntegraMenuUserC.uscLabel

        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmCities))
        Me.tabCities = New System.Windows.Forms.TabControl()
        Me.tabListCities = New System.Windows.Forms.TabPage()
        Me.grdListCities = New System.Windows.Forms.DataGrid()
        Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
        Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.tabDetailsCity = New System.Windows.Forms.TabPage()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.txtBase = New System.Windows.Forms.TextBox()
        Me.lblBase = New IntegraMenuUserC.uscLabel()
        Me.txtICA = New System.Windows.Forms.TextBox()
        Me.lblICA = New IntegraMenuUserC.uscLabel()
        Me.lblCountry = New IntegraMenuUserC.uscLabel()
        Me.lstCountryIATACode = New System.Windows.Forms.ComboBox()
        Me.txtCode = New System.Windows.Forms.TextBox()
        Me.lblCode = New IntegraMenuUserC.uscLabel()
        Me.txtName = New System.Windows.Forms.TextBox()
        Me.lblDescription = New IntegraMenuUserC.uscLabel()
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
        Me.tabCities.Size = New System.Drawing.Size(4097, 1933)
        Me.tabCities.TabIndex = 0
        '
        'tabListCities
        '
        Me.tabListCities.Controls.Add(Me.grdListCities)
        Me.tabListCities.Location = New System.Drawing.Point(8, 40)
        Me.tabListCities.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.tabListCities.Name = "tabListCities"
        Me.tabListCities.Size = New System.Drawing.Size(4081, 1885)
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
        Me.grdListCities.Size = New System.Drawing.Size(4067, 1869)
        Me.grdListCities.TabIndex = 0
        Me.grdListCities.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
        '
        'DataGridTableStyle1
        '
        Me.DataGridTableStyle1.DataGrid = Me.grdListCities
        Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3})
        Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.DataGridTableStyle1.ReadOnly = true
        '
        'DataGridTextBoxColumn1
        '
        Me.DataGridTextBoxColumn1.Format = ""
        Me.DataGridTextBoxColumn1.FormatInfo = Nothing
        Me.DataGridTextBoxColumn1.HeaderText = "Codígo Iata"
        Me.DataGridTextBoxColumn1.Width = 75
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
        Me.DataGridTextBoxColumn3.HeaderText = "Código Iata del País"
        Me.DataGridTextBoxColumn3.Width = 75
        '
        'tabDetailsCity
        '
        Me.tabDetailsCity.Controls.Add(Me.GroupBox1)
        Me.tabDetailsCity.Location = New System.Drawing.Point(8, 40)
        Me.tabDetailsCity.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.tabDetailsCity.Name = "tabDetailsCity"
        Me.tabDetailsCity.Size = New System.Drawing.Size(1923, 828)
        Me.tabDetailsCity.TabIndex = 1
        Me.tabDetailsCity.Text = "Detalle"
        '
        'GroupBox1
        '
        Me.GroupBox1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom)  _
            Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.GroupBox1.Controls.Add(Me.txtBase)
        Me.GroupBox1.Controls.Add(Me.lblBase)
        Me.GroupBox1.Controls.Add(Me.txtICA)
        Me.GroupBox1.Controls.Add(Me.lblICA)
        Me.GroupBox1.Controls.Add(Me.lblCountry)
        Me.GroupBox1.Controls.Add(Me.lstCountryIATACode)
        Me.GroupBox1.Controls.Add(Me.txtCode)
        Me.GroupBox1.Controls.Add(Me.lblCode)
        Me.GroupBox1.Controls.Add(Me.txtName)
        Me.GroupBox1.Controls.Add(Me.lblDescription)
        Me.GroupBox1.Location = New System.Drawing.Point(9, 8)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.GroupBox1.Size = New System.Drawing.Size(1077, 374)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = false
        '
        'txtBase
        '
        Me.txtBase.Location = New System.Drawing.Point(154, 256)
        Me.txtBase.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.txtBase.MaxLength = 200
        Me.txtBase.Name = "txtBase"
        Me.txtBase.Size = New System.Drawing.Size(342, 32)
        Me.txtBase.TabIndex = 5
        '
        'lblBase
        '
        Me.lblBase.AutoSize = true
        Me.lblBase.Location = New System.Drawing.Point(33, 262)
        Me.lblBase.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.lblBase.Name = "lblBase"
        Me.lblBase.Size = New System.Drawing.Size(62, 26)
        Me.lblBase.TabIndex = 14
        Me.lblBase.Text = "Base"
        '
        'txtICA
        '
        Me.txtICA.Location = New System.Drawing.Point(154, 204)
        Me.txtICA.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.txtICA.MaxLength = 200
        Me.txtICA.Name = "txtICA"
        Me.txtICA.Size = New System.Drawing.Size(342, 32)
        Me.txtICA.TabIndex = 4
        '
        'lblICA
        '
        Me.lblICA.AutoSize = true
        Me.lblICA.Location = New System.Drawing.Point(33, 210)
        Me.lblICA.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.lblICA.Name = "lblICA"
        Me.lblICA.Size = New System.Drawing.Size(75, 26)
        Me.lblICA.TabIndex = 12
        Me.lblICA.Text = "% ICA"
        '
        'lblCountry
        '
        Me.lblCountry.AutoSize = true
        Me.lblCountry.Location = New System.Drawing.Point(33, 156)
        Me.lblCountry.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.lblCountry.Name = "lblCountry"
        Me.lblCountry.Size = New System.Drawing.Size(61, 26)
        Me.lblCountry.TabIndex = 11
        Me.lblCountry.Text = "País:"
        '
        'lstCountryIATACode
        '
        Me.lstCountryIATACode.Location = New System.Drawing.Point(154, 150)
        Me.lstCountryIATACode.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.lstCountryIATACode.Name = "lstCountryIATACode"
        Me.lstCountryIATACode.Size = New System.Drawing.Size(342, 34)
        Me.lstCountryIATACode.TabIndex = 3
        '
        'txtCode
        '
        Me.txtCode.Location = New System.Drawing.Point(154, 46)
        Me.txtCode.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.txtCode.Name = "txtCode"
        Me.txtCode.Size = New System.Drawing.Size(82, 32)
        Me.txtCode.TabIndex = 1
        '
        'lblCode
        '
        Me.lblCode.AutoSize = true
        Me.lblCode.Location = New System.Drawing.Point(33, 50)
        Me.lblCode.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.lblCode.Name = "lblCode"
        Me.lblCode.Size = New System.Drawing.Size(87, 26)
        Me.lblCode.TabIndex = 7
        Me.lblCode.Text = "Código:"
        '
        'txtName
        '
        Me.txtName.Location = New System.Drawing.Point(154, 98)
        Me.txtName.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.txtName.MaxLength = 200
        Me.txtName.Name = "txtName"
        Me.txtName.Size = New System.Drawing.Size(342, 32)
        Me.txtName.TabIndex = 2
        '
        'lblDescription
        '
        Me.lblDescription.AutoSize = true
        Me.lblDescription.Location = New System.Drawing.Point(33, 104)
        Me.lblDescription.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.lblDescription.Name = "lblDescription"
        Me.lblDescription.Size = New System.Drawing.Size(77, 26)
        Me.lblDescription.TabIndex = 5
        Me.lblDescription.Text = "Name:"
        '
        'frmCities
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(13!, 26!)
        Me.Controls.Add(Me.tabCities)
        Me.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.Name = "frmCities"
        Me.Size = New System.Drawing.Size(4097, 1992)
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
        Private mintRowCount
        Dim strInitialCityIATACode As String
        Dim strFinalCityIATACode As String
        Dim isNewCity As Boolean

        Private Sub frmCities_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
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

            Call ListGrilla()
        End Sub

        Sub ListGrilla()
            Dim objCities As New Cities.clsCities
            Dim dsCities As New DataSet

            Try
                objCities.UdlFileName = gstrBackOfficeUDLName
                objCities.CountryIataCode = ""
                objCities.Name = ""
                objCities.IataCode = ""
                dsCities = objCities.List

                mintRowCount = dsCities.Tables(0).Rows.Count - 1

                Me.grdListCities.DataSource = dsCities.Tables(0)
                Me.grdListCities.TableStyles(0).MappingName = dsCities.Tables(0).TableName
                Me.grdListCities.TableStyles(0).GridColumnStyles(0).MappingName = "IATACode"
                Me.grdListCities.TableStyles(0).GridColumnStyles(1).MappingName = "Name"
                Me.grdListCities.TableStyles(0).GridColumnStyles(2).MappingName = "CountryIATACode"

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objCities = Nothing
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

                    Me.tabDetailsCity.Enabled = True

                    Me.tabCities.SelectedTab = Me.tabDetailsCity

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

                    Me.tabDetailsCity.Enabled = False

                    Me.tabCities.SelectedTab = Me.tabListCities
                Case 9 'Borrar
                    Call DeleteItem()
                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub

        Private Sub NewItem()
            Call ListCountries()

            Me.tabCities.SelectedTab = Me.tabDetailsCity
            Me.tabDetailsCity.Enabled = True

            Me.txtCode.Text = ""
            Me.txtName.Text = ""
            Me.lstCountryIATACode.SelectedIndex = 0

            Call gTlbDeActivateNavigation()

            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)

            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)

            Call gTlbSaveToolBarState(Me.Name)

            isNewCity = True
            Me.strInitialCityIATACode = ""

        End Sub

        Private Sub ListCountries()
            Dim objCountries As New Countries.clsCountries
            Dim dsBT As New DataSet

            Try
                objCountries.UdlFileName = gstrBackOfficeUDLName
                objCountries.Name = ""

                dsBT = objCountries.List

                Me.lstCountryIATACode.Items.Clear()
                Me.lstCountryIATACode.DataSource = dsBT.Tables(0)
                Me.lstCountryIATACode.DisplayMember = "Name"
                Me.lstCountryIATACode.ValueMember = "IATACode"

            Catch ex As Exception
                'MessageBox.Show(ex.Message, Me.Text)
            Finally
                objCountries = Nothing
            End Try
        End Sub

        Private Sub EditItem()
            Dim objCities As New Cities.clsCities
            Dim objCountries As New Countries.clsCountries
            Dim objDataSet As DataSet

            Try
                objCountries.UdlFileName = gstrBackOfficeUDLName
                objDataSet = objCountries.List

                Me.lstCountryIATACode.DataSource = objDataSet.Tables(0)
                Me.lstCountryIATACode.DisplayMember = "Name"
                Me.lstCountryIATACode.ValueMember = "IATACode"

                objCities.UdlFileName = gstrBackOfficeUDLName
                objCities.IataCode = grdListCities.Item(grdListCities.CurrentCell.RowNumber, 0)

                strInitialCityIATACode = objCities.IataCode
                isNewCity = False

                With objCities
                    .Load()
                    Me.txtCode.Text = .IataCode
                    Me.txtName.Text = .Name
                    Me.lstCountryIATACode.SelectedValue = .CountryIataCode
                    Me.txtICA.Text = .Percentaje
                    Me.txtBase.Text = .Base
                End With

                'ListGrilla()

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objCities = Nothing
                objCountries = Nothing
                objDataSet = Nothing
            End Try
        End Sub

        Private Sub SaveItem()
            Dim objCities As New Cities.clsCities

            If mValidate() = True Then
                Try
                    objCities.UdlFileName = gstrBackOfficeUDLName
                    objCities.CountryIataCode = Me.lstCountryIATACode.SelectedValue
                    objCities.Name = Me.txtName.Text
                    objCities.IataCode = Me.txtCode.Text
                    objCities.Percentaje = Me.txtICA.Text
                    objCities.Base = Me.txtBase.Text

                    strFinalCityIATACode = Me.txtCode.Text

                    objCities.InitialIataCode = Me.strInitialCityIATACode
                    objCities.FinalIataCode = Me.strFinalCityIATACode
                    objCities.IsNewCity = isNewCity

                    objCities.Save(gstrUsuario)

                    Call gTlbActivateNavigation()

                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)

                    Call gTlbSaveToolBarState(Me.Name)

                    Call ListGrilla()

                    Me.tabDetailsCity.Enabled = False
                    Me.tabCities.SelectedTab = Me.tabListCities

                Catch ex As Exception
                    MessageBox.Show(ex.Message, Me.Text)
                Finally
                    objCities = Nothing
                End Try
            End If
        End Sub

        Private Sub Search()

            'Dim objCities As New Cities.clsCities
            'Dim dsCities As New DataSet

            'Dim objfrmLoadcity As frmSearchcities
            'objfrmLoadcity = New frmSearchcities
            'objfrmLoadcity.ShowDialog()

            'grdListCities.DataSource = objfrmLoadcity.dsCities.Tables(0)

            'grdListCities.TableStyles(0).MappingName = objfrmLoadcity.dsCities.Tables(0).TableName
            'grdListCities.TableStyles(0).GridColumnStyles(0).MappingName = "Id"
            'grdListCities.TableStyles(0).GridColumnStyles(1).MappingName = "NoteNumber"
            'grdListCities.TableStyles(0).GridColumnStyles(2).MappingName = "Tipo"
            'grdListCities.TableStyles(0).GridColumnStyles(3).MappingName = "NoteDate"
            'grdListCities.TableStyles(0).GridColumnStyles(4).MappingName = "Value"
            'grdListCities.TableStyles(0).GridColumnStyles(5).MappingName = "FirstName"
            'grdListCities.TableStyles(0).GridColumnStyles(6).MappingName = "LastName"
            'objfrmLoadcity = Nothing

        End Sub

        Private Sub DeleteItem()

        End Sub

        Private Function mValidate() As Boolean
            mValidate = True

            If Len(Me.txtCode.Text) = 0 Then
                MessageBox.Show("Falta el código iata de la ciudad", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                mValidate = False

                Exit Function
            End If

            If Len(Me.txtName.Text) = 0 Then
                MessageBox.Show("Falta el nombre de la ciudad", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                mValidate = False

                Exit Function
            End If
        End Function

        Private Sub tabCities_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles tabCities.SelectedIndexChanged
            If Me.tabCities.SelectedTab Is Me.tabDetailsCity Then
                If Me.grdListCities.DataSource.Rows.Count > 0 Then
                    Call EditItem()
                End If
            End If
        End Sub
    End Class
End Namespace

