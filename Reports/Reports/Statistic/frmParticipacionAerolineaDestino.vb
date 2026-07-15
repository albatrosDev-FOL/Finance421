Imports CrystalDecisions.CrystalReports.Engine
Imports DB_Component_V2
Imports System.Windows.Forms
Imports BackOffice.Backoffice

Namespace Reports
    Public Class frmParticipationAirlineDestiny
        Inherits IntegraMenuUserC.ucIntegraBase
        Public Event Desechar(ByVal TagID As Integer)
 

        Private strCityIataCode As String
        Private intBranchID As Integer
        Private objParameters As Collection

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
        Friend WithEvents cmdOK As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents fraFromDate As System.Windows.Forms.GroupBox
        Friend WithEvents dtEvenDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents dtFromDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents lblEvenDate As System.Windows.Forms.Label
        Friend WithEvents lblFromDate As System.Windows.Forms.Label
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents cbxDestinations As System.Windows.Forms.ComboBox
        Friend WithEvents chkAllDestiny As System.Windows.Forms.CheckBox
        Friend WithEvents fraCustomer As System.Windows.Forms.GroupBox
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents cmdSearchFromCustomer As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents chkAllCustomer As System.Windows.Forms.CheckBox
        Friend WithEvents lblCustomerName As System.Windows.Forms.Label
        Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents ChckAllCities As System.Windows.Forms.CheckBox
        Friend WithEvents CmbCities As System.Windows.Forms.ComboBox
        Friend WithEvents frmOffices As System.Windows.Forms.GroupBox
        Friend WithEvents ChckAllBranches As System.Windows.Forms.CheckBox
        Friend WithEvents cboListTravelAgencyBranchs As System.Windows.Forms.ComboBox
        Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
        Friend WithEvents optUSD As System.Windows.Forms.RadioButton
        Friend WithEvents optCOP As System.Windows.Forms.RadioButton
        Friend WithEvents txtCustomerDocument As System.Windows.Forms.TextBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmParticipationAirlineDestiny))
            Me.cmdOK = New IntegraMenuUserC.uscIntegraBoton(true)
            Me.fraFromDate = New System.Windows.Forms.GroupBox()
            Me.dtEvenDate = New System.Windows.Forms.DateTimePicker()
            Me.dtFromDate = New System.Windows.Forms.DateTimePicker()
            Me.lblEvenDate = New IntegraMenuUserC.uscLabel()
            Me.lblFromDate = New IntegraMenuUserC.uscLabel()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.chkAllDestiny = New System.Windows.Forms.CheckBox()
            Me.cbxDestinations = New System.Windows.Forms.ComboBox()
            Me.fraCustomer = New System.Windows.Forms.GroupBox()
            Me.lblCustomerName = New IntegraMenuUserC.uscLabel()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.cmdSearchFromCustomer = New IntegraMenuUserC.uscIntegraBoton(true)
            Me.chkAllCustomer = New System.Windows.Forms.CheckBox()
            Me.txtCustomerDocument = New System.Windows.Forms.TextBox()
            Me.GroupBox2 = New System.Windows.Forms.GroupBox()
            Me.ChckAllCities = New System.Windows.Forms.CheckBox()
            Me.CmbCities = New System.Windows.Forms.ComboBox()
            Me.frmOffices = New System.Windows.Forms.GroupBox()
            Me.ChckAllBranches = New System.Windows.Forms.CheckBox()
            Me.cboListTravelAgencyBranchs = New System.Windows.Forms.ComboBox()
            Me.GroupBox3 = New System.Windows.Forms.GroupBox()
            Me.optUSD = New System.Windows.Forms.RadioButton()
            Me.optCOP = New System.Windows.Forms.RadioButton()
            Me.fraFromDate.SuspendLayout()
            Me.GroupBox1.SuspendLayout()
            Me.fraCustomer.SuspendLayout()
            Me.GroupBox2.SuspendLayout()
            Me.frmOffices.SuspendLayout()
            Me.GroupBox3.SuspendLayout()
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
            'cmdOK
            '
            Me.cmdOK.Location = New System.Drawing.Point(289, 415)
            Me.cmdOK.Name = "cmdOK"
            Me.cmdOK.Size = New System.Drawing.Size(75, 21)
            Me.cmdOK.TabIndex = 13
            Me.cmdOK.Text = "Aceptar"
            '
            'fraFromDate
            '
            Me.fraFromDate.Controls.Add(Me.dtEvenDate)
            Me.fraFromDate.Controls.Add(Me.dtFromDate)
            Me.fraFromDate.Controls.Add(Me.lblEvenDate)
            Me.fraFromDate.Controls.Add(Me.lblFromDate)
            Me.fraFromDate.Location = New System.Drawing.Point(4, 303)
            Me.fraFromDate.Name = "fraFromDate"
            Me.fraFromDate.Size = New System.Drawing.Size(361, 52)
            Me.fraFromDate.TabIndex = 10
            Me.fraFromDate.TabStop = False
            Me.fraFromDate.Text = "Periodo"
            '
            'dtEvenDate
            '
            Me.dtEvenDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
            Me.dtEvenDate.Location = New System.Drawing.Point(231, 22)
            Me.dtEvenDate.Name = "dtEvenDate"
            Me.dtEvenDate.Size = New System.Drawing.Size(99, 20)
            Me.dtEvenDate.TabIndex = 3
            Me.dtEvenDate.Value = New Date(2007, 1, 10, 0, 0, 0, 0)
            '
            'dtFromDate
            '
            Me.dtFromDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
            Me.dtFromDate.Location = New System.Drawing.Point(53, 22)
            Me.dtFromDate.Name = "dtFromDate"
            Me.dtFromDate.Size = New System.Drawing.Size(108, 20)
            Me.dtFromDate.TabIndex = 2
            Me.dtFromDate.Value = New Date(2007, 1, 10, 0, 0, 0, 0)
            '
            'lblEvenDate
            '
            Me.lblEvenDate.AutoSize = True
            Me.lblEvenDate.Location = New System.Drawing.Point(190, 28)
            Me.lblEvenDate.Name = "lblEvenDate"
            Me.lblEvenDate.Size = New System.Drawing.Size(35, 13)
            Me.lblEvenDate.TabIndex = 1
            Me.lblEvenDate.Text = "Hasta"
            '
            'lblFromDate
            '
            Me.lblFromDate.AutoSize = True
            Me.lblFromDate.Location = New System.Drawing.Point(9, 28)
            Me.lblFromDate.Name = "lblFromDate"
            Me.lblFromDate.Size = New System.Drawing.Size(38, 13)
            Me.lblFromDate.TabIndex = 0
            Me.lblFromDate.Text = "Desde"
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.chkAllDestiny)
            Me.GroupBox1.Controls.Add(Me.cbxDestinations)
            Me.GroupBox1.Location = New System.Drawing.Point(5, 252)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(361, 50)
            Me.GroupBox1.TabIndex = 15
            Me.GroupBox1.TabStop = False
            Me.GroupBox1.Text = "Destino"
            '
            'chkAllDestiny
            '
            Me.chkAllDestiny.Location = New System.Drawing.Point(292, 17)
            Me.chkAllDestiny.Name = "chkAllDestiny"
            Me.chkAllDestiny.Size = New System.Drawing.Size(58, 22)
            Me.chkAllDestiny.TabIndex = 12
            Me.chkAllDestiny.Text = "Todos"
            '
            'cbxDestinations
            '
            Me.cbxDestinations.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.cbxDestinations.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cbxDestinations.Enabled = False
            Me.cbxDestinations.Location = New System.Drawing.Point(24, 17)
            Me.cbxDestinations.Name = "cbxDestinations"
            Me.cbxDestinations.Size = New System.Drawing.Size(265, 21)
            Me.cbxDestinations.TabIndex = 11
            '
            'fraCustomer
            '
            Me.fraCustomer.Controls.Add(Me.lblCustomerName)
            Me.fraCustomer.Controls.Add(Me.Label1)
            Me.fraCustomer.Controls.Add(Me.cmdSearchFromCustomer)
            Me.fraCustomer.Controls.Add(Me.chkAllCustomer)
            Me.fraCustomer.Controls.Add(Me.txtCustomerDocument)
            Me.fraCustomer.Location = New System.Drawing.Point(4, 71)
            Me.fraCustomer.Name = "fraCustomer"
            Me.fraCustomer.Size = New System.Drawing.Size(360, 67)
            Me.fraCustomer.TabIndex = 12
            Me.fraCustomer.TabStop = False
            Me.fraCustomer.Text = "Clientes"
            '
            'lblCustomerName
            '
            Me.lblCustomerName.Location = New System.Drawing.Point(81, 47)
            Me.lblCustomerName.Name = "lblCustomerName"
            Me.lblCustomerName.Size = New System.Drawing.Size(184, 15)
            Me.lblCustomerName.TabIndex = 20
            '
            'Label1
            '
            Me.Label1.Location = New System.Drawing.Point(15, 17)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(63, 21)
            Me.Label1.TabIndex = 19
            Me.Label1.Text = "Documento"
            '
            'cmdSearchFromCustomer
            '
            Me.cmdSearchFromCustomer.Location = New System.Drawing.Point(250, 13)
            Me.cmdSearchFromCustomer.Name = "cmdSearchFromCustomer"
            Me.cmdSearchFromCustomer.Size = New System.Drawing.Size(24, 21)
            Me.cmdSearchFromCustomer.TabIndex = 4
            Me.cmdSearchFromCustomer.Text = "..."
            '
            'chkAllCustomer
            '
            Me.chkAllCustomer.Location = New System.Drawing.Point(280, 13)
            Me.chkAllCustomer.Name = "chkAllCustomer"
            Me.chkAllCustomer.Size = New System.Drawing.Size(61, 22)
            Me.chkAllCustomer.TabIndex = 17
            Me.chkAllCustomer.Text = "Todos"
            '
            'txtCustomerDocument
            '
            Me.txtCustomerDocument.Location = New System.Drawing.Point(84, 14)
            Me.txtCustomerDocument.Name = "txtCustomerDocument"
            Me.txtCustomerDocument.Size = New System.Drawing.Size(160, 20)
            Me.txtCustomerDocument.TabIndex = 2
            '
            'GroupBox2
            '
            Me.GroupBox2.Controls.Add(Me.ChckAllCities)
            Me.GroupBox2.Controls.Add(Me.CmbCities)
            Me.GroupBox2.Location = New System.Drawing.Point(5, 144)
            Me.GroupBox2.Name = "GroupBox2"
            Me.GroupBox2.Size = New System.Drawing.Size(360, 54)
            Me.GroupBox2.TabIndex = 18
            Me.GroupBox2.TabStop = False
            Me.GroupBox2.Text = "Ciudad"
            '
            'ChckAllCities
            '
            Me.ChckAllCities.Location = New System.Drawing.Point(292, 19)
            Me.ChckAllCities.Name = "ChckAllCities"
            Me.ChckAllCities.Size = New System.Drawing.Size(56, 22)
            Me.ChckAllCities.TabIndex = 1
            Me.ChckAllCities.Text = "Todas"
            '
            'CmbCities
            '
            Me.CmbCities.Location = New System.Drawing.Point(20, 20)
            Me.CmbCities.Name = "CmbCities"
            Me.CmbCities.Size = New System.Drawing.Size(265, 21)
            Me.CmbCities.TabIndex = 0
            '
            'frmOffices
            '
            Me.frmOffices.Controls.Add(Me.ChckAllBranches)
            Me.frmOffices.Controls.Add(Me.cboListTravelAgencyBranchs)
            Me.frmOffices.Location = New System.Drawing.Point(5, 199)
            Me.frmOffices.Name = "frmOffices"
            Me.frmOffices.Size = New System.Drawing.Size(360, 52)
            Me.frmOffices.TabIndex = 19
            Me.frmOffices.TabStop = False
            Me.frmOffices.Text = "Sucursales"
            '
            'ChckAllBranches
            '
            Me.ChckAllBranches.Location = New System.Drawing.Point(292, 19)
            Me.ChckAllBranches.Name = "ChckAllBranches"
            Me.ChckAllBranches.Size = New System.Drawing.Size(59, 22)
            Me.ChckAllBranches.TabIndex = 12
            Me.ChckAllBranches.Text = "Todas"
            '
            'cboListTravelAgencyBranchs
            '
            Me.cboListTravelAgencyBranchs.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.cboListTravelAgencyBranchs.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboListTravelAgencyBranchs.Enabled = False
            Me.cboListTravelAgencyBranchs.Location = New System.Drawing.Point(24, 19)
            Me.cboListTravelAgencyBranchs.Name = "cboListTravelAgencyBranchs"
            Me.cboListTravelAgencyBranchs.Size = New System.Drawing.Size(265, 21)
            Me.cboListTravelAgencyBranchs.TabIndex = 11
            '
            'GroupBox3
            '
            Me.GroupBox3.Controls.Add(Me.optUSD)
            Me.GroupBox3.Controls.Add(Me.optCOP)
            Me.GroupBox3.Location = New System.Drawing.Point(5, 357)
            Me.GroupBox3.Name = "GroupBox3"
            Me.GroupBox3.Size = New System.Drawing.Size(361, 52)
            Me.GroupBox3.TabIndex = 20
            Me.GroupBox3.TabStop = False
            Me.GroupBox3.Text = "Moneda"
            '
            'optUSD
            '
            Me.optUSD.Location = New System.Drawing.Point(117, 22)
            Me.optUSD.Name = "optUSD"
            Me.optUSD.Size = New System.Drawing.Size(72, 22)
            Me.optUSD.TabIndex = 1
            Me.optUSD.Text = "Dólares"
            '
            'optCOP
            '
            Me.optCOP.Checked = True
            Me.optCOP.Location = New System.Drawing.Point(11, 22)
            Me.optCOP.Name = "optCOP"
            Me.optCOP.Size = New System.Drawing.Size(72, 22)
            Me.optCOP.TabIndex = 0
            Me.optCOP.TabStop = True
            Me.optCOP.Text = "Pesos"
            '
            'frmParticipationAirlineDestiny
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.GroupBox3)
            Me.Controls.Add(Me.frmOffices)
            Me.Controls.Add(Me.GroupBox2)
            Me.Controls.Add(Me.GroupBox1)
            Me.Controls.Add(Me.fraCustomer)
            Me.Controls.Add(Me.cmdOK)
            Me.Controls.Add(Me.fraFromDate)
            Me.Name = "frmParticipationAirlineDestiny"
            Me.Size = New System.Drawing.Size(369, 455)
            Me.Controls.SetChildIndex(Me.fraFromDate, 0)
            Me.Controls.SetChildIndex(Me.cmdOK, 0)
            Me.Controls.SetChildIndex(Me.fraCustomer, 0)
            Me.Controls.SetChildIndex(Me.GroupBox1, 0)
            Me.Controls.SetChildIndex(Me.GroupBox2, 0)
            Me.Controls.SetChildIndex(Me.frmOffices, 0)
            Me.Controls.SetChildIndex(Me.GroupBox3, 0)
            Me.fraFromDate.ResumeLayout(False)
            Me.fraFromDate.PerformLayout()
            Me.GroupBox1.ResumeLayout(False)
            Me.fraCustomer.ResumeLayout(False)
            Me.fraCustomer.PerformLayout()
            Me.GroupBox2.ResumeLayout(False)
            Me.frmOffices.ResumeLayout(False)
            Me.GroupBox3.ResumeLayout(False)
            Me.ResumeLayout(False)

        End Sub

#End Region

        Private Sub frmParticipationAirlineDestiny_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)

            Call gTlbSaveToolBarState(Me.Name)
            Call gLoadComboBoxWithBasicTables("Destinations", Me.cbxDestinations)
            Call gTlbSaveToolBarState(Me.Name)

            strCityIataCode = ""
            RemoveHandler CmbCities.SelectedIndexChanged, AddressOf CmbCities_SelectedIndexChanged
            Call ListCities()
            Call ListBranches()

            AddHandler CmbCities.SelectedIndexChanged, AddressOf CmbCities_SelectedIndexChanged

            'Call mLoadTravelAgencyBranches()
            Me.lblCustomerName.Tag = 0
            intBranchID = 0
            Me.dtFromDate.Value = Now
            Me.dtEvenDate.Value = Now
            Me.chkAllCustomer.Checked = True
            Me.ChckAllCities.Checked = True
            Me.ChckAllBranches.Checked = True
            Me.chkAllDestiny.Checked = True

        End Sub

        Private Sub ListCities()
            Dim objCity As New Cities.clsCities
            Dim dsCities As New DataSet

            Try
                objCity.UdlFileName = gstrBackOfficeUDLName

                dsCities = objCity.ListByBranch

                Me.CmbCities.DataSource = Nothing
                Me.CmbCities.Items.Clear()
                Me.CmbCities.DataSource = dsCities.Tables(0)
                Me.CmbCities.DisplayMember = "Name"
                Me.CmbCities.ValueMember = "IATACode"

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objCity = Nothing
            End Try
        End Sub

        Private Sub ListBranches()
            Dim objBranch As New TravelAgencies.clsTravelAgencyBranches
            Dim dsBranch As New DataSet
            Dim intCant As Integer

            Try
                objBranch.UdlFileName = gstrBackOfficeUDLName
                objBranch.CityIataCode = strCityIataCode

                dsBranch = objBranch.ListBranchByIATACode

                Me.cboListTravelAgencyBranchs.DataSource = Nothing
                Me.cboListTravelAgencyBranchs.Items.Clear()
                Me.cboListTravelAgencyBranchs.DataSource = dsBranch.Tables(0)
                Me.cboListTravelAgencyBranchs.DisplayMember = "Name"
                Me.cboListTravelAgencyBranchs.ValueMember = "ID"
            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objBranch = Nothing
            End Try
        End Sub


        Private Sub cmdSearchFromCustomer_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSearchFromCustomer.Click
            Dim objFormSerachCustomer As New frmCustomerSearch
            Dim objCustomer As Customer.clsCustomer
            objFormSerachCustomer.ThirdPartyTypeID = 1

            objFormSerachCustomer.ShowDialog()

            If objFormSerachCustomer.OK = True Then
                objCustomer = objFormSerachCustomer.Customer
                Me.txtCustomerDocument.Text = objCustomer.ThirdParty.DocumentNumber
                Me.lblCustomerName.Text =  IIf(objCustomer.ThirdParty.DocumentTypeID <> 4, objCustomer.ThirdParty.FirstName & " " & objCustomer.ThirdParty.LastName, objCustomer.ThirdParty.FirstName)
                Me.lblCustomerName.Tag = objCustomer.ThirdPartyID
            End If

            objFormSerachCustomer = Nothing
        End Sub

        Private Sub mLoadTravelAgencyBranches()
            Dim dtDataTable As DataTable
            Dim dcDataColumn As DataColumn
            Dim drRow As DataRow
            Dim intIndex As Integer

            dtDataTable = New DataTable("TravelAgencyBranches")
            dcDataColumn = New DataColumn("ID", System.Type.GetType("System.Int32"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("Name", System.Type.GetType("System.String"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = Nothing

            If gcolTravelAgencyBranches.Count > 1 Then
                drRow = dtDataTable.NewRow
                drRow("ID") = 0
                drRow("Name") = "Todas"
                dtDataTable.Rows.Add(drRow)

                Me.cboListTravelAgencyBranchs.Enabled = True
                Me.cbxDestinations.Enabled = True
            End If

            For intIndex = 1 To gcolTravelAgencyBranches.Count
                drRow = dtDataTable.NewRow
                drRow("ID") = gcolTravelAgencyBranches.Item(intIndex).ID
                drRow("Name") = gcolTravelAgencyBranches.Item(intIndex).Name
                dtDataTable.Rows.Add(drRow)
            Next

            Me.cboListTravelAgencyBranchs.DataSource = dtDataTable
            Me.cboListTravelAgencyBranchs.DisplayMember = "Name"
            Me.cboListTravelAgencyBranchs.ValueMember = "ID"
        End Sub

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()

            End Select
        End Sub

       


        'Private Sub frmParticipacionAerolinea_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        '    Call gTlbRestoreToolBarState(Me.Name)
        'End Sub

        'Private Sub frmParticipacionAerolinea_Deactivate(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Deactivate
        '    Call gTlbActivateNavigation()
        '    Call gTlbActivatedEdition()
        'End Sub


        Private Sub cmdOK_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdOK.Click

            Dim vCustomerId As Integer = Me.lblCustomerName.Tag
            If chkAllCustomer.Checked Then
                vCustomerId = 0
            Else
                If vCustomerId = 0 Then
                    MessageBox.Show("Debe seleccionar un cliente", "Seleccione cliente", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If
            End If

            Dim vCityBranchId As String = Me.CmbCities.SelectedValue
            If ChckAllCities.Checked Then
                vCityBranchId = ""
            End If

            Dim vBranchId As Integer
            If Me.ChckAllBranches.Checked Then
                vBranchId = 0
            Else
                vBranchId = Me.cboListTravelAgencyBranchs.SelectedValue
            End If

            Dim vDestinationId As Integer
            If Me.chkAllDestiny.Checked Then
                vDestinationId = 0
            Else
                vDestinationId = Me.cbxDestinations.SelectedValue
            End If

            Me.Cursor = System.Windows.Forms.Cursors.WaitCursor
            Try
                Dim objDatabase As New DataBaseCompV2.clsDbOperation

                objDatabase.SPName = "sp_ReadInvoiceDetail"

                Dim strNomInforme As String
                strNomInforme = "\Reports\Sales\rptParticipationByAirlineDestiny.rpt"

                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
                objParameters = New Collection

                AddParameter("@InitialDate", DbType.DateTime, Me.dtFromDate.Value, ParameterDirection.Input)
                AddParameter("@FinalDate", DbType.DateTime, Me.dtEvenDate.Value, ParameterDirection.Input)
                AddParameter("@cusThirdPartyId", DbType.Int32, vCustomerId, ParameterDirection.Input)
                AddParameter("@CityBranchIATA", DbType.String, vCityBranchId, ParameterDirection.Input)
                AddParameter("@TravelAgencyBranchId", DbType.Int32, vBranchId, ParameterDirection.Input)
                AddParameter("@DestinationId", DbType.Int32, vDestinationId, ParameterDirection.Input)
                AddParameter("@ShowItinerary", DbType.Boolean, True, ParameterDirection.Input)
                AddParameter("@ShowAerealSales", DbType.Boolean, True, ParameterDirection.Input)


                If objDatabase.ExecuteSP(objParameters) Then

                    Dim dsDetailSales As DataSet
                    dsDetailSales = objDatabase.Dataset

                    Dim rptReport As New Integra_Report.Integra_report.ReportDocument
                    Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table

                    rptReport.Load(Application.StartupPath & strNomInforme)
                    rptReport.SetParameterValue("InitialDate", Me.dtFromDate.Value)
                    rptReport.SetParameterValue("FinalDate", Me.dtEvenDate.Value)
                    rptReport.SetParameterValue("COPCoin", Me.optCOP.Checked)
                    rptReport.SetParameterValue("Agency", gstrtravelAgencyName)

                    tbCurrent = rptReport.Database.Tables(0)
                    tbCurrent.SetDataSource(dsDetailSales.Tables(0))

                    Dim objfrmReportView As frmReportView
                    objfrmReportView = New frmReportView
                    'objfrmReportView.MdiParent = Me.MdiParent
                    objfrmReportView.Source = rptReport
                    objfrmReportView.WindowState = FormWindowState.Maximized

                    objfrmReportView.Show()
                    objfrmReportView = Nothing

                    dsDetailSales = Nothing

                Else
                    MsgBox("Error al generar el reporte " & _
                            objDatabase.ErrorNumber.ToString & _
                            objDatabase.ErrorDescription)
                End If
            Catch ex As Exception
                MsgBox("Error al generar reporte " & ex.Message, MsgBoxStyle.Critical)
            End Try
            Me.Cursor = System.Windows.Forms.Cursors.Default


        End Sub

        Private Sub chkAllDestiny_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAllDestiny.CheckedChanged
            Me.cbxDestinations.Enabled = Not Me.chkAllDestiny.Checked
        End Sub


        Private Sub CmbCities_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
            If Not Me.CmbCities.SelectedValue Is Nothing Then
                strCityIataCode = Me.CmbCities.SelectedValue
                Call ListBranches()
            End If
        End Sub


        Private Sub chkAllCustomer_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAllCustomer.CheckedChanged
            Me.txtCustomerDocument.Enabled = Not Me.chkAllCustomer.Checked
            Me.cmdSearchFromCustomer.Enabled = Not Me.chkAllCustomer.Checked
        End Sub

        Private Sub ChckAllCities_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ChckAllCities.CheckedChanged
            Me.CmbCities.Enabled = Not Me.ChckAllCities.Checked
        End Sub

        Private Sub ChckAllBranches_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ChckAllBranches.CheckedChanged
            Me.cboListTravelAgencyBranchs.Enabled = Not Me.ChckAllBranches.Checked
        End Sub

        Private Sub txtCustomerDocument_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtCustomerDocument.Leave

            Dim objCustomer As Customer.clsCustomer
            objCustomer = New Customer.clsCustomer
            If Len(Me.txtCustomerDocument.Text) > 2 Then
                Try
                    With objCustomer
                        .UdlFileName = gstrBackOfficeUDLName
                        .ThirdParty.TravelAgencyBranchID = gintTravelAgencyBranchID
                        .ThirdParty.DocumentNumber = Me.txtCustomerDocument.Text
                        .ThirdParty.FirstName = "%"
                        .ThirdParty.LastName = "%"
                        .Load()
                        lblCustomerName.Text = .ThirdParty.FirstName + " " + .ThirdParty.LastName
                        lblCustomerName.Tag = objCustomer.ThirdPartyID
                    End With
                Catch ex As Exception
                    'ClearCustomerBoxes()
                    MessageBox.Show("Cliente no encontrado", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                End Try
            End If

        End Sub

        Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
            Dim oParam = New SqlClient.SqlParameter

            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)

        End Function

        Private Sub fraCustomer_Enter(sender As System.Object, e As System.EventArgs) Handles fraCustomer.Enter

        End Sub
    End Class

End Namespace

