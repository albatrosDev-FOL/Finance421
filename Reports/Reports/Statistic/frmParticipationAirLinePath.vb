Imports CrystalDecisions.CrystalReports.Engine
Imports DB_Component_V2
Imports System.Windows.Forms
Imports BackOffice.Backoffice

Namespace Reports
    Public Class frmParticipationAirLinePath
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
        Friend WithEvents fraFromDate As System.Windows.Forms.GroupBox
        Friend WithEvents dtEvenDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents dtFromDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents lblEvenDate As System.Windows.Forms.Label
        Friend WithEvents lblFromDate As System.Windows.Forms.Label
        Friend WithEvents cmdOK As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtAirline As System.Windows.Forms.TextBox
        Friend WithEvents chkAllBranches As System.Windows.Forms.CheckBox
        Friend WithEvents cboTravelAgencyBranchs As System.Windows.Forms.ComboBox
        Friend WithEvents chkAllSupplier As System.Windows.Forms.CheckBox
        Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents optUSD As System.Windows.Forms.RadioButton
        Friend WithEvents optCOP As System.Windows.Forms.RadioButton
        Friend WithEvents lblSupplierName As System.Windows.Forms.Label
        Friend WithEvents Label1 As System.Windows.Forms.Label
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmParticipationAirLinePath))
            Me.fraCustomer = New System.Windows.Forms.GroupBox()
            Me.lblSupplierName = New IntegraMenuUserC.uscLabel()
            Me.chkAllSupplier = New System.Windows.Forms.CheckBox()
            Me.cmdSearchFromCustomer = New IntegraMenuUserC.uscIntegraBoton(true)
            Me.txtAirline = New System.Windows.Forms.TextBox()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.frmOffices = New System.Windows.Forms.GroupBox()
            Me.chkAllBranches = New System.Windows.Forms.CheckBox()
            Me.cboTravelAgencyBranchs = New System.Windows.Forms.ComboBox()
            Me.fraFromDate = New System.Windows.Forms.GroupBox()
            Me.dtEvenDate = New System.Windows.Forms.DateTimePicker()
            Me.dtFromDate = New System.Windows.Forms.DateTimePicker()
            Me.lblEvenDate = New IntegraMenuUserC.uscLabel()
            Me.lblFromDate = New IntegraMenuUserC.uscLabel()
            Me.cmdOK = New IntegraMenuUserC.uscIntegraBoton(true)
            Me.GroupBox2 = New System.Windows.Forms.GroupBox()
            Me.optUSD = New System.Windows.Forms.RadioButton()
            Me.optCOP = New System.Windows.Forms.RadioButton()
            Me.fraCustomer.SuspendLayout()
            Me.frmOffices.SuspendLayout()
            Me.fraFromDate.SuspendLayout()
            Me.GroupBox2.SuspendLayout()
            Me.SuspendLayout()
            '
            'imageList1
            '
            'Me.imageList1.ImageStream = CType(Resources.GetObject("imageList1.ImageStream"), System.Windows.Forms.ImageListStreamer)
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
            'fraCustomer
            '
            Me.fraCustomer.Controls.Add(Me.lblSupplierName)
            Me.fraCustomer.Controls.Add(Me.chkAllSupplier)
            Me.fraCustomer.Controls.Add(Me.cmdSearchFromCustomer)
            Me.fraCustomer.Controls.Add(Me.txtAirline)
            Me.fraCustomer.Controls.Add(Me.Label1)
            Me.fraCustomer.Location = New System.Drawing.Point(6, 62)
            Me.fraCustomer.Name = "fraCustomer"
            Me.fraCustomer.Size = New System.Drawing.Size(366, 80)
            Me.fraCustomer.TabIndex = 7
            Me.fraCustomer.TabStop = False
            Me.fraCustomer.Text = "Aerolíneas"
            '
            'lblSupplierName
            '
            Me.lblSupplierName.Location = New System.Drawing.Point(12, 47)
            Me.lblSupplierName.Name = "lblSupplierName"
            Me.lblSupplierName.Size = New System.Drawing.Size(348, 24)
            Me.lblSupplierName.TabIndex = 14
            '
            'chkAllSupplier
            '
            Me.chkAllSupplier.Checked = True
            Me.chkAllSupplier.CheckState = System.Windows.Forms.CheckState.Checked
            Me.chkAllSupplier.Location = New System.Drawing.Point(296, 20)
            Me.chkAllSupplier.Name = "chkAllSupplier"
            Me.chkAllSupplier.Size = New System.Drawing.Size(64, 24)
            Me.chkAllSupplier.TabIndex = 13
            Me.chkAllSupplier.Text = "Todas"
            '
            'cmdSearchFromCustomer
            '
            Me.cmdSearchFromCustomer.Location = New System.Drawing.Point(266, 22)
            Me.cmdSearchFromCustomer.Name = "cmdSearchFromCustomer"
            Me.cmdSearchFromCustomer.Size = New System.Drawing.Size(24, 19)
            Me.cmdSearchFromCustomer.TabIndex = 4
            Me.cmdSearchFromCustomer.Text = "..."
            '
            'txtAirline
            '
            Me.txtAirline.Location = New System.Drawing.Point(65, 24)
            Me.txtAirline.Name = "txtAirline"
            Me.txtAirline.Size = New System.Drawing.Size(198, 20)
            Me.txtAirline.TabIndex = 2
            '
            'Label1
            '
            Me.Label1.Location = New System.Drawing.Point(12, 27)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(47, 16)
            Me.Label1.TabIndex = 15
            Me.Label1.Text = "Código"
            '
            'frmOffices
            '
            Me.frmOffices.Controls.Add(Me.chkAllBranches)
            Me.frmOffices.Controls.Add(Me.cboTravelAgencyBranchs)
            Me.frmOffices.Location = New System.Drawing.Point(5, 143)
            Me.frmOffices.Name = "frmOffices"
            Me.frmOffices.Size = New System.Drawing.Size(366, 54)
            Me.frmOffices.TabIndex = 6
            Me.frmOffices.TabStop = False
            Me.frmOffices.Text = "Sucursales"
            '
            'chkAllBranches
            '
            Me.chkAllBranches.Checked = True
            Me.chkAllBranches.CheckState = System.Windows.Forms.CheckState.Checked
            Me.chkAllBranches.Location = New System.Drawing.Point(297, 19)
            Me.chkAllBranches.Name = "chkAllBranches"
            Me.chkAllBranches.Size = New System.Drawing.Size(64, 24)
            Me.chkAllBranches.TabIndex = 12
            Me.chkAllBranches.Text = "Todas"
            '
            'cboTravelAgencyBranchs
            '
            Me.cboTravelAgencyBranchs.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.cboTravelAgencyBranchs.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboTravelAgencyBranchs.Enabled = False
            Me.cboTravelAgencyBranchs.Location = New System.Drawing.Point(16, 22)
            Me.cboTravelAgencyBranchs.Name = "cboTravelAgencyBranchs"
            Me.cboTravelAgencyBranchs.Size = New System.Drawing.Size(275, 21)
            Me.cboTravelAgencyBranchs.TabIndex = 11
            '
            'fraFromDate
            '
            Me.fraFromDate.Controls.Add(Me.dtEvenDate)
            Me.fraFromDate.Controls.Add(Me.dtFromDate)
            Me.fraFromDate.Controls.Add(Me.lblEvenDate)
            Me.fraFromDate.Controls.Add(Me.lblFromDate)
            Me.fraFromDate.Location = New System.Drawing.Point(6, 198)
            Me.fraFromDate.Name = "fraFromDate"
            Me.fraFromDate.Size = New System.Drawing.Size(366, 54)
            Me.fraFromDate.TabIndex = 5
            Me.fraFromDate.TabStop = False
            Me.fraFromDate.Text = "Periodo"
            '
            'dtEvenDate
            '
            Me.dtEvenDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
            Me.dtEvenDate.Location = New System.Drawing.Point(220, 19)
            Me.dtEvenDate.Name = "dtEvenDate"
            Me.dtEvenDate.Size = New System.Drawing.Size(95, 20)
            Me.dtEvenDate.TabIndex = 3
            Me.dtEvenDate.Value = New Date(2007, 1, 10, 0, 0, 0, 0)
            '
            'dtFromDate
            '
            Me.dtFromDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
            Me.dtFromDate.Location = New System.Drawing.Point(56, 19)
            Me.dtFromDate.Name = "dtFromDate"
            Me.dtFromDate.Size = New System.Drawing.Size(97, 20)
            Me.dtFromDate.TabIndex = 2
            Me.dtFromDate.Value = New Date(2007, 1, 10, 0, 0, 0, 0)
            '
            'lblEvenDate
            '
            Me.lblEvenDate.AutoSize = True
            Me.lblEvenDate.Location = New System.Drawing.Point(179, 24)
            Me.lblEvenDate.Name = "lblEvenDate"
            Me.lblEvenDate.Size = New System.Drawing.Size(35, 13)
            Me.lblEvenDate.TabIndex = 1
            Me.lblEvenDate.Text = "Hasta"
            '
            'lblFromDate
            '
            Me.lblFromDate.AutoSize = True
            Me.lblFromDate.Location = New System.Drawing.Point(12, 24)
            Me.lblFromDate.Name = "lblFromDate"
            Me.lblFromDate.Size = New System.Drawing.Size(38, 13)
            Me.lblFromDate.TabIndex = 0
            Me.lblFromDate.Text = "Desde"
            '
            'cmdOK
            '
            Me.cmdOK.Location = New System.Drawing.Point(291, 326)
            Me.cmdOK.Name = "cmdOK"
            Me.cmdOK.Size = New System.Drawing.Size(75, 23)
            Me.cmdOK.TabIndex = 8
            Me.cmdOK.Text = "Aceptar"
            '
            'GroupBox2
            '
            Me.GroupBox2.Controls.Add(Me.optUSD)
            Me.GroupBox2.Controls.Add(Me.optCOP)
            Me.GroupBox2.Location = New System.Drawing.Point(6, 253)
            Me.GroupBox2.Name = "GroupBox2"
            Me.GroupBox2.Size = New System.Drawing.Size(366, 56)
            Me.GroupBox2.TabIndex = 13
            Me.GroupBox2.TabStop = False
            Me.GroupBox2.Text = "Moneda"
            '
            'optUSD
            '
            Me.optUSD.Location = New System.Drawing.Point(124, 24)
            Me.optUSD.Name = "optUSD"
            Me.optUSD.Size = New System.Drawing.Size(72, 24)
            Me.optUSD.TabIndex = 1
            Me.optUSD.Text = "Dólares"
            '
            'optCOP
            '
            Me.optCOP.Checked = True
            Me.optCOP.Location = New System.Drawing.Point(15, 24)
            Me.optCOP.Name = "optCOP"
            Me.optCOP.Size = New System.Drawing.Size(72, 24)
            Me.optCOP.TabIndex = 0
            Me.optCOP.TabStop = True
            Me.optCOP.Text = "Pesos"
            '
            'frmParticipationAirLinePath
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.GroupBox2)
            Me.Controls.Add(Me.cmdOK)
            Me.Controls.Add(Me.fraCustomer)
            Me.Controls.Add(Me.frmOffices)
            Me.Controls.Add(Me.fraFromDate)
            Me.Name = "frmParticipationAirLinePath"
            Me.Size = New System.Drawing.Size(375, 353)
            Me.Controls.SetChildIndex(Me.fraFromDate, 0)
            Me.Controls.SetChildIndex(Me.frmOffices, 0)
            Me.Controls.SetChildIndex(Me.fraCustomer, 0)
            Me.Controls.SetChildIndex(Me.cmdOK, 0)
            Me.Controls.SetChildIndex(Me.GroupBox2, 0)
            Me.fraCustomer.ResumeLayout(False)
            Me.fraCustomer.PerformLayout()
            Me.frmOffices.ResumeLayout(False)
            Me.fraFromDate.ResumeLayout(False)
            Me.fraFromDate.PerformLayout()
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
            'RemoveHandler CmbCities.SelectedIndexChanged, AddressOf CmbCities_SelectedIndexChanged
            'Call ListCities()
            Call ListBranches()

            'AddHandler CmbCities.SelectedIndexChanged, AddressOf CmbCities_SelectedIndexChanged

            'Call mLoadTravelAgencyBranches()
            Me.txtAirline.Tag = 0
            intBranchID = 0
            strCityIataCode = ""
            Me.dtFromDate.Value = Now
            Me.dtEvenDate.Value = Now

        End Sub

        'Private Sub ListCities()
        '  Dim objCity As New Cities.clsCities
        '  Dim dsCities As New DataSet

        '  Try
        '    objCity.UdlFileName = gstrBackOfficeUDLName

        '    dsCities = objCity.ListByBranch

        '    Me.CmbCities.DataSource = Nothing
        '    Me.CmbCities.Items.Clear()
        '    Me.CmbCities.DataSource = dsCities.Tables(0)
        '    Me.CmbCities.DisplayMember = "Name"
        '    Me.CmbCities.ValueMember = "IATACode"

        '  Catch ex As Exception
        '    MessageBox.Show(ex.Message, Me.Text)
        '  Finally
        '    objCity = Nothing
        '  End Try

        'End Sub

        Private Sub ListBranches()
            Dim objBranch As New TravelAgencies.clsTravelAgencyBranches
            Dim dsBranch As New DataSet
            Dim intCant As Integer

            Try
                objBranch.UdlFileName = gstrBackOfficeUDLName
                objBranch.CityIataCode = strCityIataCode

                dsBranch = objBranch.ListBranchByIATACode

                Me.cboTravelAgencyBranchs.DataSource = Nothing
                Me.cboTravelAgencyBranchs.Items.Clear()
                Me.cboTravelAgencyBranchs.DataSource = dsBranch.Tables(0)
                Me.cboTravelAgencyBranchs.DisplayMember = "Name"
                Me.cboTravelAgencyBranchs.ValueMember = "ID"


            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objBranch = Nothing
            End Try

        End Sub

        Private Sub cmdSearchFromCustomer_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSearchFromCustomer.Click
            Dim objFormSerachCustomer As New frmCustomerSearch
            Dim objSupplier As Suppliers.clsSuppliers

            objFormSerachCustomer.ThirdPartyTypeID = 2
            objFormSerachCustomer.LastName = True
            objFormSerachCustomer.ShowDialog()


            If objFormSerachCustomer.OK = True Then
                objSupplier = objFormSerachCustomer.Supplier

                Me.txtAirline.Text = objSupplier.AmadeusIataCode
                Me.lblSupplierName.Text = objSupplier.ThirdParty.FirstName
                Me.lblSupplierName.Tag = objSupplier.ThirdParty.ID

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

                Me.cboTravelAgencyBranchs.Enabled = True
            End If

            For intIndex = 1 To gcolTravelAgencyBranches.Count
                drRow = dtDataTable.NewRow
                drRow("ID") = gcolTravelAgencyBranches.Item(intIndex).ID
                drRow("Name") = gcolTravelAgencyBranches.Item(intIndex).Name
                dtDataTable.Rows.Add(drRow)
            Next

            Me.cboTravelAgencyBranchs.DataSource = dtDataTable
            Me.cboTravelAgencyBranchs.DisplayMember = "Name"
            Me.cboTravelAgencyBranchs.ValueMember = "ID"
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


            Dim vSupplierId As Integer = Me.lblSupplierName.Tag
            If chkAllSupplier.Checked Then
                vSupplierId = 0
            Else
                If vSupplierId = 0 Then
                    MessageBox.Show("Debe seleccionar una aerolínea", "Seleccione Aerolínea", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If
            End If


            Dim vBranchId As Integer
            If Me.chkAllBranches.Checked Then
                vBranchId = 0
            Else
                vBranchId = Me.cboTravelAgencyBranchs.SelectedValue
            End If

            Me.Cursor = System.Windows.Forms.Cursors.WaitCursor
            Try
                Dim objDatabase As New DataBaseCompV2.clsDbOperation

                objDatabase.SPName = "sp_ReadInvoiceDetail"

                Dim strNomInforme As String
                strNomInforme = "\Reports\Statistics\rptParticipationByAirLinePath.rpt"

                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
                objParameters = New Collection

                AddParameter("@InitialDate", DbType.DateTime, Me.dtFromDate.Value, ParameterDirection.Input)
                AddParameter("@FinalDate", DbType.DateTime, Me.dtEvenDate.Value, ParameterDirection.Input)
                AddParameter("@supThirdPartyId", DbType.Int32, vSupplierId, ParameterDirection.Input)
                AddParameter("@TravelAgencyBranchId", DbType.Int32, vBranchId, ParameterDirection.Input)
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
                    '  objfrmReportView.MdiParent = Me.MdiParent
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


        Private Sub ChckAllBranches_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAllBranches.CheckedChanged
            If Me.chkAllBranches.Checked = True Then
                Me.cboTravelAgencyBranchs.Enabled = False
                strCityIataCode = ""
                intBranchID = 0

            Else
                Me.cboTravelAgencyBranchs.Enabled = True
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


        Private Sub chkAllSupplier_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAllSupplier.CheckedChanged
            Me.txtAirline.Enabled = Not Me.chkAllSupplier.Checked
            Me.cmdSearchFromCustomer.Enabled = Not Me.chkAllSupplier.Checked
        End Sub

        Private Sub txtAirline_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtAirline.TextChanged

        End Sub

        Private Sub txtAirline_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtAirline.Leave
            Dim objSupplier As Suppliers.clsSuppliers
            objSupplier = New Suppliers.clsSuppliers
            If Len(txtAirline.Text) > 2 Then
                Try
                    With objSupplier
                        .UdlFileName = gstrBackOfficeUDLName
                        .ThirdParty.TravelAgencyBranchID = gintTravelAgencyBranchID
                        .AmadeusIataCode = Me.txtAirline.Text
                        .ThirdParty.FirstName = "%"
                        .ThirdParty.LastName = "%"
                        .LoadIataCode()
                        lblSupplierName.Text = .ThirdParty.FirstName + " " + .ThirdParty.LastName
                        lblSupplierName.Tag = .ThirdParty.ID
                    End With
                Catch ex As Exception
                    'ClearCustomerBoxes()
                    MessageBox.Show("Cliente no encontrado", "Ventas por producto", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                End Try
            End If

        End Sub
    End Class

End Namespace
