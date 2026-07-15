Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Administration
    Public Class frmThirdParties
        ' Inherits IntegraMenuUserC.IntegraForm
         Inherits IntegraMenuUserC.ucIntegraBase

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
         Public Event Desechar(ByVal TagID As Integer)
        'Required by the Windows Form Designer
        Private components As System.ComponentModel.IContainer

        'NOTE: The following procedure is required by the Windows Form Designer
        'It can be modified using the Windows Form Designer.  
        'Do not modify it using the code editor.
        Friend WithEvents tabList As System.Windows.Forms.TabPage
        Friend WithEvents grdListThirdParties As System.Windows.Forms.DataGrid
        Friend WithEvents tabDetail As System.Windows.Forms.TabPage
        Friend WithEvents grbDetails As System.Windows.Forms.GroupBox
        Friend WithEvents ThirdPartyBasicData1 As BackOffice.Backoffice.UserControlThirdPartyBasicDataCustomer
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn4 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents tabThridParties As System.Windows.Forms.TabControl
        Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents cmdAllTravelAgencyBranches As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdDeleteTravelAgencyBranch As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdDeleteAllTravelAgencyBranches As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdAddTravelAgencyBranch As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents lstEmployeesTravelAgencyBranches As System.Windows.Forms.ListBox
        Friend WithEvents lstTravelAgencyBranches As System.Windows.Forms.ListBox
        Friend WithEvents CachedrptUniviajes1 As BackOffice.CachedrptUniviajes
        Friend WithEvents DataGridTextBoxColumn5 As System.Windows.Forms.DataGridTextBoxColumn
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmThirdParties))
            Me.tabThridParties = New System.Windows.Forms.TabControl()
            Me.tabList = New System.Windows.Forms.TabPage()
            Me.grdListThirdParties = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn5 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.tabDetail = New System.Windows.Forms.TabPage()
            Me.GroupBox2 = New System.Windows.Forms.GroupBox()
            Me.cmdAllTravelAgencyBranches = New IntegraMenuUserC.uscIntegraBoton()
            Me.cmdDeleteTravelAgencyBranch = New IntegraMenuUserC.uscIntegraBoton()
            Me.cmdDeleteAllTravelAgencyBranches = New IntegraMenuUserC.uscIntegraBoton()
            Me.cmdAddTravelAgencyBranch = New IntegraMenuUserC.uscIntegraBoton()
            Me.lstEmployeesTravelAgencyBranches = New System.Windows.Forms.ListBox()
            Me.lstTravelAgencyBranches = New System.Windows.Forms.ListBox()
            Me.grbDetails = New System.Windows.Forms.GroupBox()
            Me.ThirdPartyBasicData1 = New BackOffice.Backoffice.UserControlThirdPartyBasicDataCustomer()
            Me.CachedrptUniviajes1 = New BackOffice.CachedrptUniviajes()
            Me.tabThridParties.SuspendLayout()
            Me.tabList.SuspendLayout()
            CType(Me.grdListThirdParties, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.tabDetail.SuspendLayout()
            Me.GroupBox2.SuspendLayout()
            Me.grbDetails.SuspendLayout()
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
            'tabThridParties
            '
            Me.tabThridParties.Controls.Add(Me.tabList)
            Me.tabThridParties.Controls.Add(Me.tabDetail)
            Me.tabThridParties.Dock = System.Windows.Forms.DockStyle.Fill
            Me.tabThridParties.Location = New System.Drawing.Point(0, 59)
            Me.tabThridParties.Multiline = True
            Me.tabThridParties.Name = "tabThridParties"
            Me.tabThridParties.SelectedIndex = 0
            Me.tabThridParties.Size = New System.Drawing.Size(1891, 937)
            Me.tabThridParties.TabIndex = 0
            '
            'tabList
            '
            Me.tabList.Controls.Add(Me.grdListThirdParties)
            Me.tabList.Location = New System.Drawing.Point(4, 22)
            Me.tabList.Name = "tabList"
            Me.tabList.Size = New System.Drawing.Size(1883, 911)
            Me.tabList.TabIndex = 0
            Me.tabList.Text = "Lista"
            '
            'grdListThirdParties
            '
            Me.grdListThirdParties.DataMember = ""
            Me.grdListThirdParties.Dock = System.Windows.Forms.DockStyle.Fill
            Me.grdListThirdParties.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdListThirdParties.Location = New System.Drawing.Point(0, 0)
            Me.grdListThirdParties.Name = "grdListThirdParties"
            Me.grdListThirdParties.ReadOnly = True
            Me.grdListThirdParties.Size = New System.Drawing.Size(1883, 911)
            Me.grdListThirdParties.TabIndex = 0
            Me.grdListThirdParties.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
            '
            'DataGridTableStyle1
            '
            Me.DataGridTableStyle1.DataGrid = Me.grdListThirdParties
            Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn5, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3, Me.DataGridTextBoxColumn4})
            Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn1
            '
            Me.DataGridTextBoxColumn1.Format = ""
            Me.DataGridTextBoxColumn1.FormatInfo = Nothing
            Me.DataGridTextBoxColumn1.Width = 0
            '
            'DataGridTextBoxColumn5
            '
            Me.DataGridTextBoxColumn5.Format = ""
            Me.DataGridTextBoxColumn5.FormatInfo = Nothing
            Me.DataGridTextBoxColumn5.Width = 0
            '
            'DataGridTextBoxColumn2
            '
            Me.DataGridTextBoxColumn2.Format = ""
            Me.DataGridTextBoxColumn2.FormatInfo = Nothing
            Me.DataGridTextBoxColumn2.HeaderText = "Nombre"
            Me.DataGridTextBoxColumn2.Width = 200
            '
            'DataGridTextBoxColumn3
            '
            Me.DataGridTextBoxColumn3.Format = ""
            Me.DataGridTextBoxColumn3.FormatInfo = Nothing
            Me.DataGridTextBoxColumn3.HeaderText = "Apellido"
            Me.DataGridTextBoxColumn3.Width = 200
            '
            'DataGridTextBoxColumn4
            '
            Me.DataGridTextBoxColumn4.Format = ""
            Me.DataGridTextBoxColumn4.FormatInfo = Nothing
            Me.DataGridTextBoxColumn4.HeaderText = "Documento"
            Me.DataGridTextBoxColumn4.Width = 200
            '
            'tabDetail
            '
            Me.tabDetail.AutoScroll = True
            Me.tabDetail.Controls.Add(Me.GroupBox2)
            Me.tabDetail.Controls.Add(Me.grbDetails)
            Me.tabDetail.Location = New System.Drawing.Point(4, 22)
            Me.tabDetail.Name = "tabDetail"
            Me.tabDetail.Size = New System.Drawing.Size(1883, 911)
            Me.tabDetail.TabIndex = 1
            Me.tabDetail.Text = "Detalle"
            Me.tabDetail.Visible = False
            '
            'GroupBox2
            '
            Me.GroupBox2.Controls.Add(Me.cmdAllTravelAgencyBranches)
            Me.GroupBox2.Controls.Add(Me.cmdDeleteTravelAgencyBranch)
            Me.GroupBox2.Controls.Add(Me.cmdDeleteAllTravelAgencyBranches)
            Me.GroupBox2.Controls.Add(Me.cmdAddTravelAgencyBranch)
            Me.GroupBox2.Controls.Add(Me.lstEmployeesTravelAgencyBranches)
            Me.GroupBox2.Controls.Add(Me.lstTravelAgencyBranches)
            Me.GroupBox2.Location = New System.Drawing.Point(11, 486)
            Me.GroupBox2.Name = "GroupBox2"
            Me.GroupBox2.Size = New System.Drawing.Size(532, 126)
            Me.GroupBox2.TabIndex = 80
            Me.GroupBox2.TabStop = False
            Me.GroupBox2.Text = "Sucursales"
            '
            'cmdAllTravelAgencyBranches
            '
            Me.cmdAllTravelAgencyBranches.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.cmdAllTravelAgencyBranches.Location = New System.Drawing.Point(245, 42)
            Me.cmdAllTravelAgencyBranches.Name = "cmdAllTravelAgencyBranches"
            Me.cmdAllTravelAgencyBranches.Size = New System.Drawing.Size(32, 23)
            Me.cmdAllTravelAgencyBranches.TabIndex = 83
            Me.cmdAllTravelAgencyBranches.Text = ">>"
            Me.cmdAllTravelAgencyBranches.UseVisualStyleBackColor = False
            '
            'cmdDeleteTravelAgencyBranch
            '
            Me.cmdDeleteTravelAgencyBranch.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.cmdDeleteTravelAgencyBranch.Location = New System.Drawing.Point(245, 66)
            Me.cmdDeleteTravelAgencyBranch.Name = "cmdDeleteTravelAgencyBranch"
            Me.cmdDeleteTravelAgencyBranch.Size = New System.Drawing.Size(32, 23)
            Me.cmdDeleteTravelAgencyBranch.TabIndex = 82
            Me.cmdDeleteTravelAgencyBranch.Text = "<"
            Me.cmdDeleteTravelAgencyBranch.UseVisualStyleBackColor = False
            '
            'cmdDeleteAllTravelAgencyBranches
            '
            Me.cmdDeleteAllTravelAgencyBranches.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.cmdDeleteAllTravelAgencyBranches.Location = New System.Drawing.Point(245, 90)
            Me.cmdDeleteAllTravelAgencyBranches.Name = "cmdDeleteAllTravelAgencyBranches"
            Me.cmdDeleteAllTravelAgencyBranches.Size = New System.Drawing.Size(32, 23)
            Me.cmdDeleteAllTravelAgencyBranches.TabIndex = 81
            Me.cmdDeleteAllTravelAgencyBranches.Text = "<<"
            Me.cmdDeleteAllTravelAgencyBranches.UseVisualStyleBackColor = False
            '
            'cmdAddTravelAgencyBranch
            '
            Me.cmdAddTravelAgencyBranch.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.cmdAddTravelAgencyBranch.Location = New System.Drawing.Point(245, 18)
            Me.cmdAddTravelAgencyBranch.Name = "cmdAddTravelAgencyBranch"
            Me.cmdAddTravelAgencyBranch.Size = New System.Drawing.Size(32, 23)
            Me.cmdAddTravelAgencyBranch.TabIndex = 80
            Me.cmdAddTravelAgencyBranch.Text = ">"
            Me.cmdAddTravelAgencyBranch.UseVisualStyleBackColor = False
            '
            'lstEmployeesTravelAgencyBranches
            '
            Me.lstEmployeesTravelAgencyBranches.Location = New System.Drawing.Point(283, 18)
            Me.lstEmployeesTravelAgencyBranches.Name = "lstEmployeesTravelAgencyBranches"
            Me.lstEmployeesTravelAgencyBranches.ScrollAlwaysVisible = True
            Me.lstEmployeesTravelAgencyBranches.Size = New System.Drawing.Size(242, 95)
            Me.lstEmployeesTravelAgencyBranches.TabIndex = 79
            '
            'lstTravelAgencyBranches
            '
            Me.lstTravelAgencyBranches.Location = New System.Drawing.Point(7, 18)
            Me.lstTravelAgencyBranches.Name = "lstTravelAgencyBranches"
            Me.lstTravelAgencyBranches.ScrollAlwaysVisible = True
            Me.lstTravelAgencyBranches.Size = New System.Drawing.Size(232, 95)
            Me.lstTravelAgencyBranches.TabIndex = 78
            '
            'grbDetails
            '
            Me.grbDetails.Controls.Add(Me.ThirdPartyBasicData1)
            Me.grbDetails.Dock = System.Windows.Forms.DockStyle.Left
            Me.grbDetails.Location = New System.Drawing.Point(0, 0)
            Me.grbDetails.Name = "grbDetails"
            Me.grbDetails.Size = New System.Drawing.Size(543, 911)
            Me.grbDetails.TabIndex = 0
            Me.grbDetails.TabStop = False
            Me.grbDetails.Text = "Básicos"
            '
            'ThirdPartyBasicData1
            '
            Me.ThirdPartyBasicData1.AutoScroll = True
            Me.ThirdPartyBasicData1.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.ThirdPartyBasicData1.IsCustomer1 = False
            Me.ThirdPartyBasicData1.IsSupplier1 = False
            Me.ThirdPartyBasicData1.Location = New System.Drawing.Point(6, 19)
            Me.ThirdPartyBasicData1.Name = "ThirdPartyBasicData1"
            Me.ThirdPartyBasicData1.Size = New System.Drawing.Size(530, 439)
            Me.ThirdPartyBasicData1.SupplierHidden1 = False
            Me.ThirdPartyBasicData1.TabIndex = 0
            '
            'frmThirdParties
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.tabThridParties)
            Me.Name = "frmThirdParties"
            Me.Controls.SetChildIndex(Me.tabThridParties, 0)
            Me.tabThridParties.ResumeLayout(False)
            Me.tabList.ResumeLayout(False)
            CType(Me.grdListThirdParties, System.ComponentModel.ISupportInitialize).EndInit()
            Me.tabDetail.ResumeLayout(False)
            Me.GroupBox2.ResumeLayout(False)
            Me.grbDetails.ResumeLayout(False)
            Me.ResumeLayout(False)

        End Sub

#End Region

#Region "Variables"
        Private mintID As Integer
        Private mintRowCount As Integer
        Private mintEmployeeTypeID As Integer
        Private mintThirdPartyID As Integer
        Private mdsTravelAgencyBranches As DataSet
#End Region

        Public Property EmployeeTypeID() As Integer
            Get
                Return mintEmployeeTypeID
            End Get
            Set(ByVal Value As Integer)
                mintEmployeeTypeID = Value
            End Set
        End Property

        Private Sub frmThirdParties_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            ThirdPartyBasicData1.IsSupplier1 = True
            ThirdPartyBasicData1.SupplierHidden1 = True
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

            Me.tabDetail.Enabled = False
            ThirdPartyBasicData1.lblSubCliente.Visible = False
            ThirdPartyBasicData1.txtCodigoSubCliente.Visible=False
            'Call mLoadListEmployeeAdministrator()
        End Sub

        Private Sub mLoadBasciTable()
            'Dim objCities As Cities.clsCities
            'Dim objDataSet As DataSet

            'Try
            '  objCities = New Cities.clsCities
            '  objCities.UdlFileName = gstrBackOfficeUDLName
            '  objCities.CountryIataCode = ""
            '  objDataSet = objCities.List

            '  Me.ThirdPartyBasicData1.lstCity.DataSource = objDataSet.Tables(0)
            '  Me.ThirdPartyBasicData1.lstCity.DisplayMember = "Name"
            '  Me.ThirdPartyBasicData1.lstCity.ValueMember = "IATACode"
            '  Me.ThirdPartyBasicData1.lstCity.SelectedIndex = 0

            '  Call gLoadComboBoxWithBasicTables("IdentificationDocuments", Me.ThirdPartyBasicData1.lstDocumentType)
            '  Call gLoadComboBoxWithBasicTables("TaxPayerType", Me.ThirdPartyBasicData1.lstTaxPayerType)

            'Catch ex As Exception
            '  MessageBox.Show(ex.Message, Me.Text)

            'Finally
            '  objCities = Nothing
            '  objDataSet = Nothing
            'End Try

            Dim objCountries As Countries.clsCountries
            Dim objDataSet As DataSet
            Dim objCities As Cities.clsCities
            'Dim objDataSet2 As DataSet

            Try
                objCountries = New Countries.clsCountries
                objCountries.UdlFileName = gstrBackOfficeUDLName
                objDataSet = objCountries.ListByID

                Dim dtDataTable As DataTable
                Dim dcDataColumn As DataColumn
                Dim drRow As DataRow
                Dim intIndex As Integer

                dtDataTable = New DataTable("Countries")
                dcDataColumn = New DataColumn("ID", System.Type.GetType("System.Int32"))
                dcDataColumn.ReadOnly = False
                dtDataTable.Columns.Add(dcDataColumn)
                dcDataColumn = New DataColumn("Name", System.Type.GetType("System.String"))
                dcDataColumn.ReadOnly = False
                dtDataTable.Columns.Add(dcDataColumn)
                dcDataColumn = Nothing

                If objDataSet.Tables(0).Rows.Count > 1 Then
                    drRow = dtDataTable.NewRow
                    drRow("ID") = 0
                    drRow("Name") = "Seleccione..."
                    dtDataTable.Rows.Add(drRow)
                End If

                For intIndex = 0 To objDataSet.Tables(0).Rows.Count - 1
                    drRow = dtDataTable.NewRow
                    drRow("ID") = objDataSet.Tables(0).Rows(intIndex).Item("ID")
                    drRow("Name") = objDataSet.Tables(0).Rows(intIndex).Item("Name")
                    dtDataTable.Rows.Add(drRow)
                Next

                RemoveHandler Me.ThirdPartyBasicData1.lstCountry.SelectedIndexChanged, AddressOf Me.ThirdPartyBasicData1.lstCountry_SelectedIndexChanged
                Me.ThirdPartyBasicData1.lstCountry.DataSource = dtDataTable
                Me.ThirdPartyBasicData1.lstCountry.DisplayMember = "Name"
                Me.ThirdPartyBasicData1.lstCountry.ValueMember = "ID"
                AddHandler Me.ThirdPartyBasicData1.lstCountry.SelectedIndexChanged, AddressOf Me.ThirdPartyBasicData1.lstCountry_SelectedIndexChanged

                objCities = New Cities.clsCities
                objCities.UdlFileName = gstrBackOfficeUDLName
                objCities.CountryIataCode = ""
                objDataSet = objCities.List

                RemoveHandler Me.ThirdPartyBasicData1.lstCity.SelectedIndexChanged, AddressOf Me.ThirdPartyBasicData1.lstCity_SelectedIndexChanged
                Me.ThirdPartyBasicData1.lstCity.DataSource = objDataSet.Tables(0)
                Me.ThirdPartyBasicData1.lstCity.DisplayMember = "Name"
                Me.ThirdPartyBasicData1.lstCity.ValueMember = "IATACode"
                Me.ThirdPartyBasicData1.lstCity.SelectedIndex = -1
                AddHandler Me.ThirdPartyBasicData1.lstCity.SelectedIndexChanged, AddressOf Me.ThirdPartyBasicData1.lstCity_SelectedIndexChanged

                Call gLoadComboBoxWithBasicTables("IdentificationDocuments", Me.ThirdPartyBasicData1.lstDocumentType)
                Call gLoadComboBoxWithBasicTables("TaxPayerType", Me.ThirdPartyBasicData1.lstTaxPayerType)

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)

            Finally
                objDataSet = Nothing
                objCountries = Nothing
                objCities = Nothing
            End Try
        End Sub

        Private Sub mLoadListEmployeeAdministrator()
            Dim objEmployees As Employees.clsEmployees
            Dim dsListEmployees As DataSet

            Try
                objEmployees = New Employees.clsEmployees

                With objEmployees
                    .UdlFileName = gstrBackOfficeUDLName
                    .ThirdParty.DocumentNumber = "%"
                    .ThirdParty.FirstName = "%"
                    .ThirdParty.LastName = "%"
                    .ThirdParty.TravelAgencyBranchID = gintTravelAgencyBranchID
                    .EmployeeTypeID = Me.EmployeeTypeID

                    dsListEmployees = .List
                End With

                mintRowCount = dsListEmployees.Tables(0).Rows.Count - 1


                Me.grdListThirdParties.DataSource = dsListEmployees.Tables(0)
                Me.grdListThirdParties.TableStyles(0).MappingName = dsListEmployees.Tables(0).TableName
                Me.grdListThirdParties.TableStyles(0).GridColumnStyles(0).MappingName = "ID"
                Me.grdListThirdParties.TableStyles(0).GridColumnStyles(1).MappingName = "ThirdPartyID"
                Me.grdListThirdParties.TableStyles(0).GridColumnStyles(2).MappingName = "FirstName"
                Me.grdListThirdParties.TableStyles(0).GridColumnStyles(3).MappingName = "LastName"
                Me.grdListThirdParties.TableStyles(0).GridColumnStyles(4).MappingName = "DocumentNumber"


            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

            Finally
                objEmployees = Nothing
            End Try
        End Sub

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                    Call gFirstitem(Me.grdListThirdParties)
                    Call EditItem()
                Case 1 'Anterior
                    Call gPrevItem(Me.grdListThirdParties)
                    Call EditItem()
                Case 2 'Siguiente
                    Call gNextItem(Me.grdListThirdParties, mintRowCount)
                    Call EditItem()
                Case 3 'Ultimo
                    Call gLastItem(Me.grdListThirdParties, mintRowCount)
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
                    Me.tabThridParties.SelectedTab = Me.tabDetail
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

                    Me.tabDetail.Enabled = False
                    Me.tabThridParties.SelectedTab = Me.tabList
                Case 9 'Delete
                    Call DeleteItem()
                Case 10 'Exit
                   RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub

        Private Sub NewItem()
            Me.tabDetail.Enabled = True
            Me.tabThridParties.SelectedTab = Me.tabDetail


            Call mListTravelAgencyBranches()

            Call mLoadBasciTable()

            mintID = 0
            mintThirdPartyID = 0

            Me.ThirdPartyBasicData1.txtFirstName.Text = ""
            Me.ThirdPartyBasicData1.txtLastName.Text = ""
            Me.ThirdPartyBasicData1.txtMobile.Text = ""
            Me.ThirdPartyBasicData1.txtPhone.Text = ""
            Me.ThirdPartyBasicData1.txtPOBox.Text = ""
            Me.ThirdPartyBasicData1.txtCodeDANE.Text = ""
            Me.ThirdPartyBasicData1.txtFax.Text = ""
            Me.ThirdPartyBasicData1.txtEmail.Text = ""
            Me.ThirdPartyBasicData1.txtDocumentNumber.Text = ""
            Me.ThirdPartyBasicData1.txtDocumentNumber.Enabled = True
            Me.ThirdPartyBasicData1.txtAddress.Text = ""
            Me.ThirdPartyBasicData1.lstCountry.SelectedValue = 0
            'Me.ThirdPartyBasicData1.lstCity.SelectedIndex = 0
            Me.ThirdPartyBasicData1.lstDocumentType.SelectedIndex = 0
            Me.ThirdPartyBasicData1.lstTaxPayerType.SelectedIndex = 1
            Me.ThirdPartyBasicData1.lstTaxPayerType.Enabled = False
            'Me.ThirdPartyBasicData1.txtCodeDANE.Enabled = False
            Me.lstEmployeesTravelAgencyBranches.Items.Clear()

            Me.ThirdPartyBasicData1.txtActividad.Text = ""
            Me.ThirdPartyBasicData1.lsNaturaleza.SelectedIndex = 0
            Me.ThirdPartyBasicData1.txtCodigoSubCliente.Visible=False
            Me.ThirdPartyBasicData1.lblSubCliente.Visible=False
            Call gTlbDeActivateNavigation()

            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)

            Call gTlbSaveToolBarState(Me.Name)
        End Sub

        Private Sub EditItem()
            Dim objEmployee As Employees.clsEmployees
            objEmployee = New Employees.clsEmployees
            Dim intIndex As Integer
            Dim intIndex1 As Integer

            mintID = Me.grdListThirdParties.Item(Me.grdListThirdParties.CurrentCell.RowNumber, 0)
            mintThirdPartyID = Me.grdListThirdParties.Item(Me.grdListThirdParties.CurrentCell.RowNumber, 1)

            Try
                Call mLoadBasciTable()

                Call mListTravelAgencyBranches()

                objEmployee.UdlFileName = gstrBackOfficeUDLName
                objEmployee.ID = mintID
                objEmployee.ThirdParty.TravelAgencyBranchID = gintTravelAgencyBranchID
                objEmployee.Load()

                Me.ThirdPartyBasicData1.txtFirstName.Text = objEmployee.ThirdParty.FirstName
                Me.ThirdPartyBasicData1.txtLastName.Text = objEmployee.ThirdParty.LastName
                Me.ThirdPartyBasicData1.txtMobile.Text = objEmployee.ThirdParty.MobilePhoneNumber
                Me.ThirdPartyBasicData1.txtPhone.Text = objEmployee.ThirdParty.PhoneNumber
                Me.ThirdPartyBasicData1.txtPOBox.Text = objEmployee.ThirdParty.POBox
                Me.ThirdPartyBasicData1.txtCodeDANE.Text = objEmployee.ThirdParty.CodeDANE
                Me.ThirdPartyBasicData1.txtFax.Text = objEmployee.ThirdParty.FaxNumber
                Me.ThirdPartyBasicData1.txtEmail.Text = objEmployee.ThirdParty.Email
                Me.ThirdPartyBasicData1.txtDocumentNumber.Text = objEmployee.ThirdParty.DocumentNumber
                Me.ThirdPartyBasicData1.txtDocumentNumber.Enabled = False
                Me.ThirdPartyBasicData1.txtAddress.Text = objEmployee.ThirdParty.Address

                Me.ThirdPartyBasicData1.txtActividad.Text = objEmployee.sActividad
                Me.ThirdPartyBasicData1.txtActividad.Tag = objEmployee.Actividad
                Me.ThirdPartyBasicData1.lsNaturaleza.SelectedItem = objEmployee.Naturaleza


                RemoveHandler Me.ThirdPartyBasicData1.lstCountry.SelectedIndexChanged, AddressOf Me.ThirdPartyBasicData1.lstCountry_SelectedIndexChanged
                Me.ThirdPartyBasicData1.lstCountry.SelectedValue = objEmployee.ThirdParty.CountryID
                AddHandler Me.ThirdPartyBasicData1.lstCountry.SelectedIndexChanged, AddressOf Me.ThirdPartyBasicData1.lstCountry_SelectedIndexChanged

                Call mLoadCityByCountry()

                RemoveHandler Me.ThirdPartyBasicData1.lstCity.SelectedIndexChanged, AddressOf Me.ThirdPartyBasicData1.lstCity_SelectedIndexChanged
                Me.ThirdPartyBasicData1.lstCity.SelectedValue = objEmployee.ThirdParty.CityIataCode
                AddHandler Me.ThirdPartyBasicData1.lstCity.SelectedIndexChanged, AddressOf Me.ThirdPartyBasicData1.lstCity_SelectedIndexChanged


                Me.ThirdPartyBasicData1.lstDocumentType.SelectedValue = objEmployee.ThirdParty.DocumentTypeID
                Me.ThirdPartyBasicData1.lstTaxPayerType.SelectedValue = objEmployee.ThirdParty.TaxPayerTypeID
                Me.EmployeeTypeID = objEmployee.EmployeeTypeID
                Me.ThirdPartyBasicData1.lstTaxPayerType.Enabled = False
                'Me.ThirdPartyBasicData1.txtCodeDANE.Enabled = False

                Me.lstEmployeesTravelAgencyBranches.Items.Clear()

                If objEmployee.TravelAgencyBranches.Tables.Count > 0 Then
                    For intIndex = 0 To objEmployee.TravelAgencyBranches.Tables(0).Rows.Count - 1
                        Me.lstEmployeesTravelAgencyBranches.Items.Add(CType(objEmployee.TravelAgencyBranches.Tables(0).Rows(intIndex).Item("TravelAgencyBranchId"), String) & Space(3) & objEmployee.TravelAgencyBranches.Tables(0).Rows(intIndex).Item("Name"))
                    Next

                    'Adición 01032006
                    For intIndex = 0 To Me.lstEmployeesTravelAgencyBranches.Items.Count - 1
                        For intIndex1 = 0 To Me.lstTravelAgencyBranches.Items.Count - 1
                            If Me.lstTravelAgencyBranches.Items.Item(intIndex1) = Me.lstEmployeesTravelAgencyBranches.Items.Item(intIndex) Then
                                Me.lstTravelAgencyBranches.Items.RemoveAt(intIndex1)

                                Exit For
                            End If
                        Next
                    Next
                End If

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objEmployee = Nothing
            End Try
        End Sub

        Private Sub mLoadCityByCountry()

            Dim objCities As Cities.clsCities
            Dim objDataSet2 As DataSet

            Try
                objCities = New Cities.clsCities
                objCities.UdlFileName = gstrBackOfficeUDLName
                objCities.CountryID = Me.ThirdPartyBasicData1.lstCountry.SelectedValue
                objDataSet2 = objCities.ListByCountry

                RemoveHandler Me.ThirdPartyBasicData1.lstCity.SelectedIndexChanged, AddressOf Me.ThirdPartyBasicData1.lstCity_SelectedIndexChanged
                Me.ThirdPartyBasicData1.lstCity.DataSource = objDataSet2.Tables(0)
                Me.ThirdPartyBasicData1.lstCity.DisplayMember = "Name"
                Me.ThirdPartyBasicData1.lstCity.ValueMember = "IATACode"
                Me.ThirdPartyBasicData1.lstCity.SelectedIndex = -1
                AddHandler Me.ThirdPartyBasicData1.lstCity.SelectedIndexChanged, AddressOf Me.ThirdPartyBasicData1.lstCity_SelectedIndexChanged
            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objCities = Nothing
                objDataSet2 = Nothing
            End Try

        End Sub

        Private Sub SaveItem()
            Dim objEmployee As Employees.clsEmployees
            objEmployee = New Employees.clsEmployees
            Dim intindex As Integer
            Dim objrow As DataRow

            Call CreateDataset()

            For intindex = 0 To Me.lstEmployeesTravelAgencyBranches.Items.Count - 1
                objrow = mdsTravelAgencyBranches.Tables("TravelAgencyBranches").NewRow
                objrow("EmployeeID") = mintThirdPartyID
                objrow("TravelAgencyBranchID") = CType(Mid(Me.lstEmployeesTravelAgencyBranches.Items.Item(intindex), 1, InStr(Me.lstEmployeesTravelAgencyBranches.Items.Item(intindex), "   ", CompareMethod.Text)), Integer)
                mdsTravelAgencyBranches.Tables("TravelAgencyBranches").Rows.Add(objrow)
            Next

            Try
                If mValidate() = True Then
                    With objEmployee
                        .UdlFileName = gstrBackOfficeUDLName
                        .ID = mintID

                        If mintID > 0 Then
                            .ThirdPartyID = Me.grdListThirdParties.Item(Me.grdListThirdParties.CurrentCell.RowNumber, 1)
                        Else
                            .ThirdPartyID = mintThirdPartyID
                        End If

                        .ThirdParty.FirstName = Me.ThirdPartyBasicData1.txtFirstName.Text
                        .ThirdParty.LastName = Me.ThirdPartyBasicData1.txtLastName.Text
                        .ThirdParty.Address = Me.ThirdPartyBasicData1.txtAddress.Text
                        .ThirdParty.CountryID = Me.ThirdPartyBasicData1.lstCountry.SelectedValue
                        .ThirdParty.CityIataCode = Me.ThirdPartyBasicData1.lstCity.SelectedValue
                        .ThirdParty.DocumentNumber = Me.ThirdPartyBasicData1.txtDocumentNumber.Text
                        .ThirdParty.DocumentTypeID = Me.ThirdPartyBasicData1.lstDocumentType.SelectedValue
                        .ThirdParty.Email = Me.ThirdPartyBasicData1.txtEmail.Text
                        .ThirdParty.FaxNumber = Me.ThirdPartyBasicData1.txtFax.Text
                        .ThirdParty.MobilePhoneNumber = Me.ThirdPartyBasicData1.txtMobile.Text
                        .ThirdParty.PhoneNumber = Me.ThirdPartyBasicData1.txtPhone.Text
                        .ThirdParty.POBox = Me.ThirdPartyBasicData1.txtPOBox.Text

                        .sActividad = Me.ThirdPartyBasicData1.txtActividad.Text
                        .Actividad = Me.ThirdPartyBasicData1.txtActividad.Tag
                        .Naturaleza = Me.ThirdPartyBasicData1.lsNaturaleza.SelectedItem

                        .ThirdParty.TaxPayerTypeID = Me.ThirdPartyBasicData1.lstTaxPayerType.SelectedValue
                        .ThirdParty.CodeDANE = Me.ThirdPartyBasicData1.txtCodeDANE.Text
                        .EmployeeTypeID = Me.EmployeeTypeID
                        .TravelAgencyBranches = mdsTravelAgencyBranches
                        .IsActive = True

                        .Save(gstrUsuario)
                    End With

                    Call gTlbActivateNavigation()

                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

                    Call gTlbSaveToolBarState(Me.Name)

                    Call mLoadListEmployeeAdministrator()

                    Me.tabDetail.Enabled = False
                    Me.tabThridParties.SelectedTab = Me.tabList
                End If

            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)

            Finally
                objEmployee = Nothing
            End Try
        End Sub

        Private Function mValidate() As Boolean
            mValidate = True


            If Len(Me.ThirdPartyBasicData1.txtActividad.Text) = 0 Then
                MessageBox.Show("Falta digitar la actividad económica", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If

            If Len(Me.ThirdPartyBasicData1.lsNaturaleza.SelectedItem) = 0 Then
                MessageBox.Show("Falta digitar la Naturaleza Jurídica", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If


            If Len(Me.ThirdPartyBasicData1.txtFirstName.Text) = 0 Then
                MessageBox.Show("Falta Digitar El Nombre", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                mValidate = False
                Exit Function
            End If

            If Len(Me.ThirdPartyBasicData1.txtLastName.Text) = 0 Then
                MessageBox.Show("Falta Digitar Los Apellidos", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                mValidate = False
                Exit Function
            End If

            If Len(Me.ThirdPartyBasicData1.txtDocumentNumber.Text) = 0 Then
                MessageBox.Show("Falta Digitar Documento de Identificación", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                mValidate = False
                Exit Function
            End If

            If Len(Me.ThirdPartyBasicData1.txtPhone.Text) = 0 Then
                MessageBox.Show("Falta Digitar teléfono de contacto del empleado", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                mValidate = False
                Exit Function
            End If

            'If Len(Me.ThirdPartyBasicData1.txtAddress.Text) = 0 Then
            '  MessageBox.Show("Falta Digitar Dirección de contacto", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

            '  mValidate = False
            '  Exit Function
            'End If

            If Len(Me.ThirdPartyBasicData1.txtAddress.Text) < 8 Then
                MessageBox.Show("La dirección de contacto debe tener al menos 8 dígitos", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If

            ' If Len(Me.ThirdPartyBasicData1.txtDocumentNumber.Text) > 0 And mintID = 0 Then
            ' Dim intIndex As Integer

            'For intIndex = 0 To mintRowCount
            'I'f Me.grdListThirdParties.Item(intIndex, 3) = Me.ThirdPartyBasicData1.txtDocumentNumber.Text Then
            'MessageBox.Show("Tercero ya creado", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

            'mValidate = False
            'Exit Function
            'End If
            'Next
            'End If
            If (Not Me.ThirdPartyBasicData1.validateDocumentNumber()) Then
                mValidate = False
                Exit Function
            End If
            If Me.ThirdPartyBasicData1.lstCountry.SelectedValue = Nothing Then
                MessageBox.Show("Falta seleccionar el pais", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If

            If Me.ThirdPartyBasicData1.lstCity.SelectedValue = Nothing Then
                MessageBox.Show("Falta seleccionar la ciudad", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If

            If Me.lstEmployeesTravelAgencyBranches.Items.Count = 0 Then
                MessageBox.Show("Debe Asociarlo a una Sucursal Minimo", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                mValidate = False
                Exit Function
            End If

            If Len(Me.ThirdPartyBasicData1.txtDocumentNumber.Text) > 0 And mintID = 0 Then
                Dim objEmployees As Employees.clsEmployees
                Dim dsListEmployees As DataSet

                objEmployees = New Employees.clsEmployees

                With objEmployees
                    .UdlFileName = gstrBackOfficeUDLName
                    .ThirdParty.DocumentNumber = Me.ThirdPartyBasicData1.txtDocumentNumber.Text
                    .ThirdParty.FirstName = "%"
                    .ThirdParty.LastName = "%"
                    .ThirdParty.TravelAgencyBranchID = gintTravelAgencyBranchID
                    .EmployeeTypeID = Me.EmployeeTypeID

                    dsListEmployees = .List
                End With

                If Not IsDBNull(dsListEmployees) Then
                    If dsListEmployees.Tables.Count > 0 Then
                        If dsListEmployees.Tables(0).Rows.Count > 0 Then
                            MessageBox.Show(" El Empleado ya Existe", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                            mValidate = False
                            Exit Function
                        End If
                    End If
                End If
                objEmployees = Nothing
            End If
        End Function

        Private Sub Search()
            Dim objForm As New frmEmployeeSearch

            objForm.EmployeeTypeID = 3
            objForm.ShowDialog()

            If Not IsNothing(objForm.dsEmployee) Then
                mintRowCount = objForm.dsEmployee.Tables(0).Rows.Count - 1

                Me.grdListThirdParties.DataSource = objForm.dsEmployee.Tables(0)
                Me.grdListThirdParties.TableStyles(0).MappingName = objForm.dsEmployee.Tables(0).TableName
                Me.grdListThirdParties.TableStyles(0).GridColumnStyles(0).MappingName = "ID"
                Me.grdListThirdParties.TableStyles(0).GridColumnStyles(1).MappingName = "ThirdPartyId"
                Me.grdListThirdParties.TableStyles(0).GridColumnStyles(2).MappingName = "FirstName"
                Me.grdListThirdParties.TableStyles(0).GridColumnStyles(3).MappingName = "LastName"
                Me.grdListThirdParties.TableStyles(0).GridColumnStyles(4).MappingName = "DocumentNumber"

                objForm = Nothing
            Else
                MessageBox.Show("No se encontro ningun registro que cumpla con la condición solicitada", "BackOffice", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        End Sub

        Private Sub DeleteItem()
            Dim objEmployee As Employees.clsEmployees
            Dim intError As Integer

            objEmployee = New Employees.clsEmployees

            Try
                With objEmployee
                    .UdlFileName = gstrBackOfficeUDLName
                    .ID = Me.grdListThirdParties.Item(Me.grdListThirdParties.CurrentCell.RowNumber, 0)
                    .ThirdPartyID = Me.grdListThirdParties.Item(Me.grdListThirdParties.CurrentCell.RowNumber, 1)
                    .ThirdParty.DocumentNumber = Me.grdListThirdParties.Item(Me.grdListThirdParties.CurrentCell.RowNumber, 4)
                    intError = .Delete(gstrUsuario)

                    If intError > 0 Then
                        MessageBox.Show("No se puede eliminar el Empleado", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Else
                        Call mLoadListEmployeeAdministrator()
                    End If
                End With
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                objEmployee = Nothing
            End Try
        End Sub

      

        Private Sub tabThridParties_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles tabThridParties.SelectedIndexChanged
            If Me.tabThridParties.SelectedTab Is Me.tabDetail Then
                If Not IsNothing(Me.grdListThirdParties.DataSource) Then
                    If Me.grdListThirdParties.DataSource.Rows.Count > 0 Then
                        Call EditItem()
                    End If
                End If
            End If
        End Sub

        Private Sub cmdAddTravelAgencyBranch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAddTravelAgencyBranch.Click
            If Me.lstTravelAgencyBranches.Items.Count > 0 And Me.lstTravelAgencyBranches.SelectedItem <> Nothing Then
                Me.lstEmployeesTravelAgencyBranches.Items.Add(Me.lstTravelAgencyBranches.SelectedItem)

                Me.lstTravelAgencyBranches.Items.RemoveAt(Me.lstTravelAgencyBranches.SelectedIndex)
            End If
        End Sub

        Private Sub cmdAllTravelAgencyBranches_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAllTravelAgencyBranches.Click
            Dim intIndex As Integer

            If Me.lstTravelAgencyBranches.Items.Count > 0 Then
                For intIndex = 0 To Me.lstTravelAgencyBranches.Items.Count - 1
                    Me.lstEmployeesTravelAgencyBranches.Items.Add(Me.lstTravelAgencyBranches.Items.Item(intIndex))
                Next

                Me.lstTravelAgencyBranches.Items.Clear()
            End If
        End Sub

        Private Sub cmdDeleteTravelAgencyBranch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdDeleteTravelAgencyBranch.Click
            If Me.lstEmployeesTravelAgencyBranches.Items.Count > 0 And Me.lstEmployeesTravelAgencyBranches.SelectedItem <> Nothing Then
                Me.lstTravelAgencyBranches.Items.Add(Me.lstEmployeesTravelAgencyBranches.SelectedItem)

                Me.lstEmployeesTravelAgencyBranches.Items.RemoveAt(Me.lstEmployeesTravelAgencyBranches.SelectedIndex)
            End If
        End Sub

        Private Sub cmdDeleteAllTravelAgencyBranches_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdDeleteAllTravelAgencyBranches.Click
            Dim intIndex As Integer
            If Me.lstEmployeesTravelAgencyBranches.Items.Count > 0 Then
                For intIndex = 0 To Me.lstEmployeesTravelAgencyBranches.Items.Count - 1
                    Me.lstTravelAgencyBranches.Items.Add(Me.lstEmployeesTravelAgencyBranches.Items.Item(intIndex))
                Next

                Me.lstEmployeesTravelAgencyBranches.Items.Clear()
            End If
        End Sub

        Private Sub mListTravelAgencyBranches()
            Dim objTravelAgencyBranches As New TravelAgencies.clsTravelAgencyBranches
            Dim dsTravelAgencyBranches As DataSet
            Dim intIndex As Integer

            Try
                objTravelAgencyBranches.UdlFileName = gstrBackOfficeUDLName
                objTravelAgencyBranches.AgencyID = gintTravelAgencyID
                objTravelAgencyBranches.CompanyID = 0
                objTravelAgencyBranches.Name = ""
                dsTravelAgencyBranches = objTravelAgencyBranches.List

                Me.lstTravelAgencyBranches.DataSource = Nothing
                Me.lstTravelAgencyBranches.Items.Clear()

                For intIndex = 0 To dsTravelAgencyBranches.Tables(0).Rows.Count - 1
                    Me.lstTravelAgencyBranches.Items.Add(CType(dsTravelAgencyBranches.Tables(0).Rows(intIndex).Item("ID"), String) & Space(3) & dsTravelAgencyBranches.Tables(0).Rows(intIndex).Item("Name"))
                Next

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objTravelAgencyBranches = Nothing
            End Try
        End Sub

        Private Sub CreateDataset()
            Dim dtDataTable As DataTable
            Dim dcDataColumn As DataColumn

            mdsTravelAgencyBranches = New DataSet

            dtDataTable = New DataTable("TravelAgencyBranches")

            dcDataColumn = New DataColumn("EmployeeID", System.Type.GetType("System.Int32"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("TravelAgencyBranchID", System.Type.GetType("System.Int32"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("Name", System.Type.GetType("System.String"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            mdsTravelAgencyBranches.Tables.Add(dtDataTable)
            dtDataTable = Nothing
            dcDataColumn = Nothing
        End Sub

        Private Sub ThirdPartyBasicData1_txtDocumentNumberLeave(ByVal sender As Object, ByVal e As System.EventArgs) Handles ThirdPartyBasicData1.txtDocumentNumberLeave
            Dim objThirdParty As New ThirdParties.clsThirdParties
            If (ThirdPartyBasicData1.validateDocumentNumber() AndAlso (ThirdPartyBasicData1.lstDocumentType.SelectedValue.ToString = "4")) Then
                ThirdPartyBasicData1.TextBoxDV.Text = ThirdPartyBasicData1.calculateVD(Me.ThirdPartyBasicData1.txtDocumentNumber.Text)
            End If
            With objThirdParty
                .UdlFileName = gstrBackOfficeUDLName
                .DocumentNumber = Me.ThirdPartyBasicData1.txtDocumentNumber.Text
                .DocumentTypeID = Me.ThirdPartyBasicData1.lstDocumentType.SelectedValue
                If .LoadByDocumentNumber() = True Then

                    mintThirdPartyID = .ID

                    Me.ThirdPartyBasicData1.txtFirstName.Text = .FirstName
                    Me.ThirdPartyBasicData1.txtLastName.Text = .LastName
                    Me.ThirdPartyBasicData1.txtAddress.Text = .Address

                    RemoveHandler Me.ThirdPartyBasicData1.lstCountry.SelectedIndexChanged, AddressOf Me.ThirdPartyBasicData1.lstCountry_SelectedIndexChanged
                    Me.ThirdPartyBasicData1.lstCountry.SelectedValue = .CountryID
                    AddHandler Me.ThirdPartyBasicData1.lstCountry.SelectedIndexChanged, AddressOf Me.ThirdPartyBasicData1.lstCountry_SelectedIndexChanged

                    RemoveHandler Me.ThirdPartyBasicData1.lstCity.SelectedIndexChanged, AddressOf Me.ThirdPartyBasicData1.lstCity_SelectedIndexChanged
                    Me.ThirdPartyBasicData1.lstCity.SelectedValue = .CityIataCode
                    AddHandler Me.ThirdPartyBasicData1.lstCity.SelectedIndexChanged, AddressOf Me.ThirdPartyBasicData1.lstCity_SelectedIndexChanged

                    Me.ThirdPartyBasicData1.txtEmail.Text = .Email
                    Me.ThirdPartyBasicData1.txtFax.Text = .FaxNumber
                    Me.ThirdPartyBasicData1.txtMobile.Text = .MobilePhoneNumber
                    Me.ThirdPartyBasicData1.txtPhone.Text = .PhoneNumber
                    Me.ThirdPartyBasicData1.txtPOBox.Text = .POBox
                    Me.ThirdPartyBasicData1.txtCodeDANE.Text = .CodeDANE
                    Me.ThirdPartyBasicData1.lstTaxPayerType.SelectedValue = .TaxPayerTypeID


                End If
            End With

            objThirdParty = Nothing
        End Sub
    End Class

End Namespace
