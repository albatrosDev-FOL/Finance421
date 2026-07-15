Imports CrystalDecisions.CrystalReports.Engine
Imports DB_Component_V2
Imports System.Windows.Forms
Imports BackOffice.Backoffice

Namespace Reports
    Public Class frmParticipacionAerolinea
        Inherits IntegraMenuUserC.ucIntegraBase
        Public Event Desechar(ByVal TagID As Integer)
 

        Private frmPrim As frmMain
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
        Friend WithEvents fraCustomer As System.Windows.Forms.GroupBox
        Friend WithEvents cmdSearchFromCustomer As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents frmOffices As System.Windows.Forms.GroupBox
        Friend WithEvents cboListTravelAgencyBranchs As System.Windows.Forms.ComboBox
        Friend WithEvents fraFromDate As System.Windows.Forms.GroupBox
        Friend WithEvents lblEvenDate As System.Windows.Forms.Label
        Friend WithEvents lblFromDate As System.Windows.Forms.Label
        Friend WithEvents cmdOK As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents CmbCities As System.Windows.Forms.ComboBox
        Friend WithEvents ChckAllCities As System.Windows.Forms.CheckBox
        Friend WithEvents ChckAllBranches As System.Windows.Forms.CheckBox
        Friend WithEvents chkAllCustomer As System.Windows.Forms.CheckBox
        Friend WithEvents dtFinalDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents dtInitialDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents optUSD As System.Windows.Forms.RadioButton
        Friend WithEvents optCOP As System.Windows.Forms.RadioButton
        Friend WithEvents lblCustomerName As System.Windows.Forms.Label
        Friend WithEvents txtDocumentCustomer As System.Windows.Forms.TextBox
        Friend WithEvents Label1 As System.Windows.Forms.Label
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmParticipacionAerolinea))
            Me.fraCustomer = New System.Windows.Forms.GroupBox()
            Me.lblCustomerName = New IntegraMenuUserC.uscLabel()
            Me.chkAllCustomer = New System.Windows.Forms.CheckBox()
            Me.cmdSearchFromCustomer = New IntegraMenuUserC.uscIntegraBoton(true)
            Me.txtDocumentCustomer = New System.Windows.Forms.TextBox()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.frmOffices = New System.Windows.Forms.GroupBox()
            Me.ChckAllBranches = New System.Windows.Forms.CheckBox()
            Me.cboListTravelAgencyBranchs = New System.Windows.Forms.ComboBox()
            Me.fraFromDate = New System.Windows.Forms.GroupBox()
            Me.dtFinalDate = New System.Windows.Forms.DateTimePicker()
            Me.dtInitialDate = New System.Windows.Forms.DateTimePicker()
            Me.lblEvenDate = New IntegraMenuUserC.uscLabel()
            Me.lblFromDate = New IntegraMenuUserC.uscLabel()
            Me.cmdOK = New IntegraMenuUserC.uscIntegraBoton(true)
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.ChckAllCities = New System.Windows.Forms.CheckBox()
            Me.CmbCities = New System.Windows.Forms.ComboBox()
            Me.GroupBox2 = New System.Windows.Forms.GroupBox()
            Me.optUSD = New System.Windows.Forms.RadioButton()
            Me.optCOP = New System.Windows.Forms.RadioButton()
            Me.fraCustomer.SuspendLayout()
            Me.frmOffices.SuspendLayout()
            Me.fraFromDate.SuspendLayout()
            Me.GroupBox1.SuspendLayout()
            Me.GroupBox2.SuspendLayout()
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
            'fraCustomer
            '
            Me.fraCustomer.Controls.Add(Me.lblCustomerName)
            Me.fraCustomer.Controls.Add(Me.chkAllCustomer)
            Me.fraCustomer.Controls.Add(Me.cmdSearchFromCustomer)
            Me.fraCustomer.Controls.Add(Me.txtDocumentCustomer)
            Me.fraCustomer.Controls.Add(Me.Label1)
            Me.fraCustomer.Location = New System.Drawing.Point(3, 68)
            Me.fraCustomer.Name = "fraCustomer"
            Me.fraCustomer.Size = New System.Drawing.Size(360, 66)
            Me.fraCustomer.TabIndex = 7
            Me.fraCustomer.TabStop = False
            Me.fraCustomer.Text = "Clientes"
            '
            'lblCustomerName
            '
            Me.lblCustomerName.Location = New System.Drawing.Point(20, 42)
            Me.lblCustomerName.Name = "lblCustomerName"
            Me.lblCustomerName.Size = New System.Drawing.Size(318, 15)
            Me.lblCustomerName.TabIndex = 6
            '
            'chkAllCustomer
            '
            Me.chkAllCustomer.Location = New System.Drawing.Point(286, 17)
            Me.chkAllCustomer.Name = "chkAllCustomer"
            Me.chkAllCustomer.Size = New System.Drawing.Size(68, 22)
            Me.chkAllCustomer.TabIndex = 5
            Me.chkAllCustomer.Text = "Todos"
            '
            'cmdSearchFromCustomer
            '
            Me.cmdSearchFromCustomer.Location = New System.Drawing.Point(249, 18)
            Me.cmdSearchFromCustomer.Name = "cmdSearchFromCustomer"
            Me.cmdSearchFromCustomer.Size = New System.Drawing.Size(24, 21)
            Me.cmdSearchFromCustomer.TabIndex = 4
            Me.cmdSearchFromCustomer.Text = "..."
            '
            'txtDocumentCustomer
            '
            Me.txtDocumentCustomer.Location = New System.Drawing.Point(87, 18)
            Me.txtDocumentCustomer.Name = "txtDocumentCustomer"
            Me.txtDocumentCustomer.Size = New System.Drawing.Size(160, 20)
            Me.txtDocumentCustomer.TabIndex = 2
            '
            'Label1
            '
            Me.Label1.Location = New System.Drawing.Point(17, 21)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(64, 21)
            Me.Label1.TabIndex = 18
            Me.Label1.Text = "Documento"
            '
            'frmOffices
            '
            Me.frmOffices.Controls.Add(Me.ChckAllBranches)
            Me.frmOffices.Controls.Add(Me.cboListTravelAgencyBranchs)
            Me.frmOffices.Location = New System.Drawing.Point(3, 186)
            Me.frmOffices.Name = "frmOffices"
            Me.frmOffices.Size = New System.Drawing.Size(360, 52)
            Me.frmOffices.TabIndex = 6
            Me.frmOffices.TabStop = False
            Me.frmOffices.Text = "Sucursales"
            '
            'ChckAllBranches
            '
            Me.ChckAllBranches.Location = New System.Drawing.Point(286, 19)
            Me.ChckAllBranches.Name = "ChckAllBranches"
            Me.ChckAllBranches.Size = New System.Drawing.Size(64, 22)
            Me.ChckAllBranches.TabIndex = 12
            Me.ChckAllBranches.Text = "Todas"
            '
            'cboListTravelAgencyBranchs
            '
            Me.cboListTravelAgencyBranchs.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.cboListTravelAgencyBranchs.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboListTravelAgencyBranchs.Enabled = False
            Me.cboListTravelAgencyBranchs.Location = New System.Drawing.Point(20, 19)
            Me.cboListTravelAgencyBranchs.Name = "cboListTravelAgencyBranchs"
            Me.cboListTravelAgencyBranchs.Size = New System.Drawing.Size(253, 21)
            Me.cboListTravelAgencyBranchs.TabIndex = 11
            '
            'fraFromDate
            '
            Me.fraFromDate.Controls.Add(Me.dtFinalDate)
            Me.fraFromDate.Controls.Add(Me.dtInitialDate)
            Me.fraFromDate.Controls.Add(Me.lblEvenDate)
            Me.fraFromDate.Controls.Add(Me.lblFromDate)
            Me.fraFromDate.Location = New System.Drawing.Point(3, 239)
            Me.fraFromDate.Name = "fraFromDate"
            Me.fraFromDate.Size = New System.Drawing.Size(360, 52)
            Me.fraFromDate.TabIndex = 5
            Me.fraFromDate.TabStop = False
            Me.fraFromDate.Text = "Periodo"
            '
            'dtFinalDate
            '
            Me.dtFinalDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
            Me.dtFinalDate.Location = New System.Drawing.Point(216, 19)
            Me.dtFinalDate.Name = "dtFinalDate"
            Me.dtFinalDate.Size = New System.Drawing.Size(97, 20)
            Me.dtFinalDate.TabIndex = 3
            Me.dtFinalDate.Value = New Date(2007, 1, 10, 0, 0, 0, 0)
            '
            'dtInitialDate
            '
            Me.dtInitialDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
            Me.dtInitialDate.Location = New System.Drawing.Point(64, 19)
            Me.dtInitialDate.Name = "dtInitialDate"
            Me.dtInitialDate.Size = New System.Drawing.Size(95, 20)
            Me.dtInitialDate.TabIndex = 2
            Me.dtInitialDate.Value = New Date(2007, 1, 10, 0, 0, 0, 0)
            '
            'lblEvenDate
            '
            Me.lblEvenDate.AutoSize = True
            Me.lblEvenDate.Location = New System.Drawing.Point(175, 26)
            Me.lblEvenDate.Name = "lblEvenDate"
            Me.lblEvenDate.Size = New System.Drawing.Size(35, 13)
            Me.lblEvenDate.TabIndex = 1
            Me.lblEvenDate.Text = "Hasta"
            '
            'lblFromDate
            '
            Me.lblFromDate.AutoSize = True
            Me.lblFromDate.Location = New System.Drawing.Point(20, 26)
            Me.lblFromDate.Name = "lblFromDate"
            Me.lblFromDate.Size = New System.Drawing.Size(38, 13)
            Me.lblFromDate.TabIndex = 0
            Me.lblFromDate.Text = "Desde"
            '
            'cmdOK
            '
            Me.cmdOK.Location = New System.Drawing.Point(288, 350)
            Me.cmdOK.Name = "cmdOK"
            Me.cmdOK.Size = New System.Drawing.Size(75, 21)
            Me.cmdOK.TabIndex = 8
            Me.cmdOK.Text = "Aceptar"
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.ChckAllCities)
            Me.GroupBox1.Controls.Add(Me.CmbCities)
            Me.GroupBox1.Location = New System.Drawing.Point(3, 135)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(360, 50)
            Me.GroupBox1.TabIndex = 10
            Me.GroupBox1.TabStop = False
            Me.GroupBox1.Text = "Ciudad"
            '
            'ChckAllCities
            '
            Me.ChckAllCities.Location = New System.Drawing.Point(286, 19)
            Me.ChckAllCities.Name = "ChckAllCities"
            Me.ChckAllCities.Size = New System.Drawing.Size(56, 22)
            Me.ChckAllCities.TabIndex = 1
            Me.ChckAllCities.Text = "Todas"
            '
            'CmbCities
            '
            Me.CmbCities.Location = New System.Drawing.Point(20, 20)
            Me.CmbCities.Name = "CmbCities"
            Me.CmbCities.Size = New System.Drawing.Size(253, 21)
            Me.CmbCities.TabIndex = 0
            '
            'GroupBox2
            '
            Me.GroupBox2.Controls.Add(Me.optUSD)
            Me.GroupBox2.Controls.Add(Me.optCOP)
            Me.GroupBox2.Location = New System.Drawing.Point(2, 292)
            Me.GroupBox2.Name = "GroupBox2"
            Me.GroupBox2.Size = New System.Drawing.Size(361, 52)
            Me.GroupBox2.TabIndex = 12
            Me.GroupBox2.TabStop = False
            Me.GroupBox2.Text = "Moneda"
            '
            'optUSD
            '
            Me.optUSD.Location = New System.Drawing.Point(139, 22)
            Me.optUSD.Name = "optUSD"
            Me.optUSD.Size = New System.Drawing.Size(72, 22)
            Me.optUSD.TabIndex = 1
            Me.optUSD.Text = "Dólares"
            '
            'optCOP
            '
            Me.optCOP.Checked = True
            Me.optCOP.Location = New System.Drawing.Point(24, 22)
            Me.optCOP.Name = "optCOP"
            Me.optCOP.Size = New System.Drawing.Size(72, 22)
            Me.optCOP.TabIndex = 0
            Me.optCOP.TabStop = True
            Me.optCOP.Text = "Pesos"
            '
            'frmParticipacionAerolinea
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.GroupBox2)
            Me.Controls.Add(Me.GroupBox1)
            Me.Controls.Add(Me.cmdOK)
            Me.Controls.Add(Me.fraCustomer)
            Me.Controls.Add(Me.frmOffices)
            Me.Controls.Add(Me.fraFromDate)
            Me.Name = "frmParticipacionAerolinea"
            Me.Size = New System.Drawing.Size(366, 382)
            Me.Controls.SetChildIndex(Me.fraFromDate, 0)
            Me.Controls.SetChildIndex(Me.frmOffices, 0)
            Me.Controls.SetChildIndex(Me.fraCustomer, 0)
            Me.Controls.SetChildIndex(Me.cmdOK, 0)
            Me.Controls.SetChildIndex(Me.GroupBox1, 0)
            Me.Controls.SetChildIndex(Me.GroupBox2, 0)
            Me.fraCustomer.ResumeLayout(False)
            Me.fraCustomer.PerformLayout()
            Me.frmOffices.ResumeLayout(False)
            Me.fraFromDate.ResumeLayout(False)
            Me.fraFromDate.PerformLayout()
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox2.ResumeLayout(False)
            Me.ResumeLayout(False)

        End Sub

#End Region

        Private Sub frmParticipacionAerolinea_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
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

            strCityIataCode = ""
            RemoveHandler CmbCities.SelectedIndexChanged, AddressOf CmbCities_SelectedIndexChanged
            Call ListCities()
            Call ListBranches()

            AddHandler CmbCities.SelectedIndexChanged, AddressOf CmbCities_SelectedIndexChanged

            'Call mLoadTravelAgencyBranches()
            Me.lblCustomerName.Tag = 0
            intBranchID = 0
            strCityIataCode = ""
            Me.dtInitialDate.Value = Now
            Me.dtFinalDate.Value = Now
            Me.chkAllCustomer.Checked = True
            Me.ChckAllCities.Checked = True
            Me.ChckAllBranches.Checked = True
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

            Dim objCustomer As New Customer.clsCustomer
            Dim ofrmSearch As New frmCustomerSearch
            ofrmSearch.ThirdPartyTypeID = 1
            ofrmSearch.ShowDialog()

            If ofrmSearch.OK Then

                objCustomer = ofrmSearch.Customer
                lblCustomerName.Text = ofrmSearch.ThirdPartyName
                txtDocumentCustomer.Text = objCustomer.ThirdParty.DocumentNumber
                'txtIdentification.Text = objCustomer.ThirdParty.DocumentNumber
                lblCustomerName.Tag = objCustomer.ThirdPartyID
            End If
            ofrmSearch = Nothing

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

            Me.Cursor = System.Windows.Forms.Cursors.WaitCursor
            Try
                Dim objDatabase As New DataBaseCompV2.clsDbOperation

                objDatabase.SPName = "sp_ReadInvoiceDetail"

                Dim strNomInforme As String
                strNomInforme = "\Reports\Sales\rptParticipationByAirline.rpt"

                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
                objParameters = New Collection

                AddParameter("@InitialDate", DbType.DateTime, Me.dtInitialDate.Value, ParameterDirection.Input)
                AddParameter("@FinalDate", DbType.DateTime, Me.dtFinalDate.Value, ParameterDirection.Input)
                AddParameter("@cusThirdPartyId", DbType.Int32, vCustomerId, ParameterDirection.Input)
                AddParameter("@CityBranchIATA", DbType.String, vCityBranchId, ParameterDirection.Input)
                AddParameter("@TravelAgencyBranchId", DbType.Int32, vBranchId, ParameterDirection.Input)
                AddParameter("@ShowItinerary", DbType.Boolean, True, ParameterDirection.Input)
                AddParameter("@ShowAerealSales", DbType.Boolean, True, ParameterDirection.Input)


                If objDatabase.ExecuteSP(objParameters) Then

                    Dim dsDetailSales As DataSet
                    dsDetailSales = objDatabase.Dataset

                    Dim rptReport As New Integra_Report.Integra_report.ReportDocument
                    Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table

                    rptReport.Load(Application.StartupPath & strNomInforme)
                    rptReport.SetParameterValue("InitialDate", Me.dtInitialDate.Value)
                    rptReport.SetParameterValue("FinalDate", Me.dtFinalDate.Value)
                    rptReport.SetParameterValue("COPCoin", Me.optCOP.Checked)
                    rptReport.SetParameterValue("Agency", gstrtravelAgencyName)

                    tbCurrent = rptReport.Database.Tables(0)
                    tbCurrent.SetDataSource(dsDetailSales.Tables(0))

                    Dim objfrmReportView As frmReportView
                    objfrmReportView = New frmReportView
                    objfrmReportView.Tittle = Me.Tittle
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

        Private Sub ChckAllCities_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ChckAllCities.CheckedChanged
            If Me.ChckAllCities.Checked = True Then
                Me.CmbCities.Enabled = False
                strCityIataCode = ""
                Call ListBranches()

            Else
                Me.CmbCities.Enabled = True
            End If

        End Sub

        Private Sub CmbCities_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles CmbCities.SelectedIndexChanged

            If Not Me.CmbCities.SelectedValue Is Nothing Then
                strCityIataCode = Me.CmbCities.SelectedValue
                Call ListBranches()
            End If

        End Sub

        Private Sub ChckAllBranches_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ChckAllBranches.CheckedChanged
            If Me.ChckAllBranches.Checked = True Then
                Me.cboListTravelAgencyBranchs.Enabled = False
                strCityIataCode = ""
                intBranchID = 0

            Else
                Me.cboListTravelAgencyBranchs.Enabled = True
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

        Private Sub chkAllCustomer_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAllCustomer.CheckedChanged
            Me.txtDocumentCustomer.Enabled = Not Me.chkAllCustomer.Checked
            Me.cmdSearchFromCustomer.Enabled = Not Me.chkAllCustomer.Checked

        End Sub

        Private Sub txtDocumentCustomer_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtDocumentCustomer.TextChanged

        End Sub

        Private Sub txtDocumentCustomer_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtDocumentCustomer.Leave

            Dim objCustomer As Customer.clsCustomer
            objCustomer = New Customer.clsCustomer
            If Len(txtDocumentCustomer.Text) > 2 Then
                Try
                    With objCustomer
                        .UdlFileName = gstrBackOfficeUDLName
                        .ThirdParty.TravelAgencyBranchID = gintTravelAgencyBranchID
                        .ThirdParty.DocumentNumber = txtDocumentCustomer.Text
                        .ThirdParty.FirstName = "%"
                        .ThirdParty.LastName = "%"
                        .Load()
                        lblCustomerName.Text = .ThirdParty.FirstName + " " + .ThirdParty.LastName
                        lblCustomerName.Tag = objCustomer.ThirdPartyID
                    End With
                Catch ex As Exception
                    'ClearCustomerBoxes()
                    MessageBox.Show("Cliente no encontrado", "Ventas por producto", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                End Try
            End If


        End Sub
    End Class

End Namespace
