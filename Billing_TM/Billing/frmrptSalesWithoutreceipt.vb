Imports CrystalDecisions.CrystalReports.Engine
Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.IO

Namespace Billing_IO
    Public Class frmrptSalesWithoutreceipt
        Inherits IntegraMenuUserC.ucIntegraBase
        Public Event Desechar(ByVal TagID As Integer)



        Private strCityIataCode As String
        Friend WithEvents dtpFinalDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents dtpInitialDate As System.Windows.Forms.DateTimePicker
        Private intBranchID As Integer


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
        Friend WithEvents cmdOk As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents frmOffices As System.Windows.Forms.GroupBox
        Friend WithEvents grpIncluir As System.Windows.Forms.GroupBox
        Friend WithEvents Chkcontado As System.Windows.Forms.CheckBox
        Friend WithEvents chkTarjeta As System.Windows.Forms.CheckBox
        Friend WithEvents CmbCities As System.Windows.Forms.ComboBox
        Friend WithEvents ChkAllCities As System.Windows.Forms.CheckBox
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents Label3 As System.Windows.Forms.Label
        Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
        Friend WithEvents Label4 As System.Windows.Forms.Label
        Friend WithEvents ChkAllBranch As System.Windows.Forms.CheckBox
        Friend WithEvents cboListTravelAgencyBranchs As System.Windows.Forms.ComboBox
        Friend WithEvents Label5 As System.Windows.Forms.Label
        Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmrptSalesWithoutreceipt))
            Me.cmdOk = New IntegraMenuUserC.uscIntegraBoton()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.GroupBox2 = New System.Windows.Forms.GroupBox()
            Me.Label5 = New IntegraMenuUserC.uscLabel()
            Me.ChkAllBranch = New System.Windows.Forms.CheckBox()
            Me.cboListTravelAgencyBranchs = New System.Windows.Forms.ComboBox()
            Me.Label4 = New IntegraMenuUserC.uscLabel()
            Me.GroupBox3 = New System.Windows.Forms.GroupBox()
            Me.Label3 = New IntegraMenuUserC.uscLabel()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.dtpFinalDate = New System.Windows.Forms.DateTimePicker()
            Me.dtpInitialDate = New System.Windows.Forms.DateTimePicker()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.ChkAllCities = New System.Windows.Forms.CheckBox()
            Me.CmbCities = New System.Windows.Forms.ComboBox()
            Me.grpIncluir = New System.Windows.Forms.GroupBox()
            Me.chkTarjeta = New System.Windows.Forms.CheckBox()
            Me.Chkcontado = New System.Windows.Forms.CheckBox()
            Me.frmOffices = New System.Windows.Forms.GroupBox()
            Me.GroupBox1.SuspendLayout()
            Me.grpIncluir.SuspendLayout()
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
            'cmdOk
            '
            Me.cmdOk.Location = New System.Drawing.Point(361, 456)
            Me.cmdOk.Margin = New System.Windows.Forms.Padding(4)
            Me.cmdOk.Name = "cmdOk"
            Me.cmdOk.Size = New System.Drawing.Size(100, 27)
            Me.cmdOk.TabIndex = 0
            Me.cmdOk.Text = "Aceptar"
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.GroupBox2)
            Me.GroupBox1.Controls.Add(Me.Label5)
            Me.GroupBox1.Controls.Add(Me.ChkAllBranch)
            Me.GroupBox1.Controls.Add(Me.cboListTravelAgencyBranchs)
            Me.GroupBox1.Controls.Add(Me.Label4)
            Me.GroupBox1.Controls.Add(Me.GroupBox3)
            Me.GroupBox1.Controls.Add(Me.Label3)
            Me.GroupBox1.Controls.Add(Me.Label1)
            Me.GroupBox1.Controls.Add(Me.dtpFinalDate)
            Me.GroupBox1.Controls.Add(Me.dtpInitialDate)
            Me.GroupBox1.Controls.Add(Me.Label2)
            Me.GroupBox1.Controls.Add(Me.ChkAllCities)
            Me.GroupBox1.Controls.Add(Me.CmbCities)
            Me.GroupBox1.Controls.Add(Me.grpIncluir)
            Me.GroupBox1.Controls.Add(Me.frmOffices)
            Me.GroupBox1.Location = New System.Drawing.Point(4, 75)
            Me.GroupBox1.Margin = New System.Windows.Forms.Padding(4)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Padding = New System.Windows.Forms.Padding(4)
            Me.GroupBox1.Size = New System.Drawing.Size(481, 373)
            Me.GroupBox1.TabIndex = 1
            Me.GroupBox1.TabStop = False
            '
            'GroupBox2
            '
            Me.GroupBox2.Location = New System.Drawing.Point(24, 251)
            Me.GroupBox2.Margin = New System.Windows.Forms.Padding(4)
            Me.GroupBox2.Name = "GroupBox2"
            Me.GroupBox2.Padding = New System.Windows.Forms.Padding(4)
            Me.GroupBox2.Size = New System.Drawing.Size(436, 9)
            Me.GroupBox2.TabIndex = 24
            Me.GroupBox2.TabStop = False
            '
            'Label5
            '
            Me.Label5.Location = New System.Drawing.Point(28, 178)
            Me.Label5.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label5.Name = "Label5"
            Me.Label5.Size = New System.Drawing.Size(85, 20)
            Me.Label5.TabIndex = 23
            Me.Label5.Text = "Sucursales"
            '
            'ChkAllBranch
            '
            Me.ChkAllBranch.Checked = True
            Me.ChkAllBranch.CheckState = System.Windows.Forms.CheckState.Checked
            Me.ChkAllBranch.Location = New System.Drawing.Point(345, 207)
            Me.ChkAllBranch.Margin = New System.Windows.Forms.Padding(4)
            Me.ChkAllBranch.Name = "ChkAllBranch"
            Me.ChkAllBranch.Size = New System.Drawing.Size(97, 20)
            Me.ChkAllBranch.TabIndex = 22
            Me.ChkAllBranch.Text = "Todas"
            '
            'cboListTravelAgencyBranchs
            '
            Me.cboListTravelAgencyBranchs.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.cboListTravelAgencyBranchs.DropDownStyle = System.Windows.Forms.ComboBoxStyle.Simple
            Me.cboListTravelAgencyBranchs.Enabled = False
            Me.cboListTravelAgencyBranchs.Location = New System.Drawing.Point(33, 203)
            Me.cboListTravelAgencyBranchs.Margin = New System.Windows.Forms.Padding(4)
            Me.cboListTravelAgencyBranchs.Name = "cboListTravelAgencyBranchs"
            Me.cboListTravelAgencyBranchs.Size = New System.Drawing.Size(297, 25)
            Me.cboListTravelAgencyBranchs.TabIndex = 21
            '
            'Label4
            '
            Me.Label4.Location = New System.Drawing.Point(29, 116)
            Me.Label4.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label4.Name = "Label4"
            Me.Label4.Size = New System.Drawing.Size(75, 20)
            Me.Label4.TabIndex = 20
            Me.Label4.Text = "Ciudades"
            '
            'GroupBox3
            '
            Me.GroupBox3.Location = New System.Drawing.Point(21, 97)
            Me.GroupBox3.Margin = New System.Windows.Forms.Padding(4)
            Me.GroupBox3.Name = "GroupBox3"
            Me.GroupBox3.Padding = New System.Windows.Forms.Padding(4)
            Me.GroupBox3.Size = New System.Drawing.Size(436, 9)
            Me.GroupBox3.TabIndex = 19
            Me.GroupBox3.TabStop = False
            '
            'Label3
            '
            Me.Label3.Location = New System.Drawing.Point(21, 9)
            Me.Label3.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label3.Name = "Label3"
            Me.Label3.Size = New System.Drawing.Size(308, 23)
            Me.Label3.TabIndex = 18
            Me.Label3.Text = "Rango de Fechas"
            '
            'Label1
            '
            Me.Label1.Location = New System.Drawing.Point(41, 41)
            Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(108, 18)
            Me.Label1.TabIndex = 17
            Me.Label1.Text = "Desde:"
            '
            'dtpFinalDate
            '
            Me.dtpFinalDate.CustomFormat = "dd/MM/yyyy"
            Me.dtpFinalDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpFinalDate.Location = New System.Drawing.Point(174, 68)
            Me.dtpFinalDate.Margin = New System.Windows.Forms.Padding(4)
            Me.dtpFinalDate.Name = "dtpFinalDate"
            Me.dtpFinalDate.Size = New System.Drawing.Size(116, 23)
            Me.dtpFinalDate.TabIndex = 14
            '
            'dtpInitialDate
            '
            Me.dtpInitialDate.CustomFormat = "dd/MM/yyyy"
            Me.dtpInitialDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpInitialDate.Location = New System.Drawing.Point(172, 36)
            Me.dtpInitialDate.Margin = New System.Windows.Forms.Padding(4)
            Me.dtpInitialDate.Name = "dtpInitialDate"
            Me.dtpInitialDate.Size = New System.Drawing.Size(116, 23)
            Me.dtpInitialDate.TabIndex = 15
            '
            'Label2
            '
            Me.Label2.Location = New System.Drawing.Point(43, 72)
            Me.Label2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(106, 21)
            Me.Label2.TabIndex = 16
            Me.Label2.Text = "Hasta:"
            '
            'ChkAllCities
            '
            Me.ChkAllCities.Checked = True
            Me.ChkAllCities.CheckState = System.Windows.Forms.CheckState.Checked
            Me.ChkAllCities.Location = New System.Drawing.Point(345, 143)
            Me.ChkAllCities.Margin = New System.Windows.Forms.Padding(4)
            Me.ChkAllCities.Name = "ChkAllCities"
            Me.ChkAllCities.Size = New System.Drawing.Size(97, 20)
            Me.ChkAllCities.TabIndex = 13
            Me.ChkAllCities.Text = "Todas"
            '
            'CmbCities
            '
            Me.CmbCities.Location = New System.Drawing.Point(32, 136)
            Me.CmbCities.Margin = New System.Windows.Forms.Padding(4)
            Me.CmbCities.Name = "CmbCities"
            Me.CmbCities.Size = New System.Drawing.Size(297, 25)
            Me.CmbCities.TabIndex = 12
            '
            'grpIncluir
            '
            Me.grpIncluir.Controls.Add(Me.chkTarjeta)
            Me.grpIncluir.Controls.Add(Me.Chkcontado)
            Me.grpIncluir.Location = New System.Drawing.Point(24, 268)
            Me.grpIncluir.Margin = New System.Windows.Forms.Padding(4)
            Me.grpIncluir.Name = "grpIncluir"
            Me.grpIncluir.Padding = New System.Windows.Forms.Padding(4)
            Me.grpIncluir.Size = New System.Drawing.Size(436, 88)
            Me.grpIncluir.TabIndex = 11
            Me.grpIncluir.TabStop = False
            Me.grpIncluir.Text = "Incluir"
            '
            'chkTarjeta
            '
            Me.chkTarjeta.Location = New System.Drawing.Point(21, 59)
            Me.chkTarjeta.Margin = New System.Windows.Forms.Padding(4)
            Me.chkTarjeta.Name = "chkTarjeta"
            Me.chkTarjeta.Size = New System.Drawing.Size(327, 20)
            Me.chkTarjeta.TabIndex = 1
            Me.chkTarjeta.Text = "Ventas Tarjeta de Credito"
            '
            'Chkcontado
            '
            Me.Chkcontado.Location = New System.Drawing.Point(21, 29)
            Me.Chkcontado.Margin = New System.Windows.Forms.Padding(4)
            Me.Chkcontado.Name = "Chkcontado"
            Me.Chkcontado.Size = New System.Drawing.Size(139, 20)
            Me.Chkcontado.TabIndex = 0
            Me.Chkcontado.Text = "Ventas Contado"
            '
            'frmOffices
            '
            Me.frmOffices.Location = New System.Drawing.Point(21, 165)
            Me.frmOffices.Margin = New System.Windows.Forms.Padding(4)
            Me.frmOffices.Name = "frmOffices"
            Me.frmOffices.Padding = New System.Windows.Forms.Padding(4)
            Me.frmOffices.Size = New System.Drawing.Size(436, 9)
            Me.frmOffices.TabIndex = 10
            Me.frmOffices.TabStop = False
            '
            'frmrptSalesWithoutreceipt
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 17.0!)
            Me.Controls.Add(Me.GroupBox1)
            Me.Controls.Add(Me.cmdOk)
            Me.Margin = New System.Windows.Forms.Padding(4)
            Me.Name = "frmrptSalesWithoutreceipt"
            Me.Size = New System.Drawing.Size(491, 487)
            Me.Controls.SetChildIndex(Me.cmdOk, 0)
            Me.Controls.SetChildIndex(Me.GroupBox1, 0)
            Me.GroupBox1.ResumeLayout(False)
            Me.grpIncluir.ResumeLayout(False)
            Me.ResumeLayout(False)

        End Sub

#End Region

        Private Sub frmrptSalesWithoutreceipt_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)

            Call gTlbSaveToolBarState(Me.Name)

            strCityIataCode = ""
            RemoveHandler CmbCities.SelectedIndexChanged, AddressOf CmbCities_SelectedIndexChanged
            Call ListCities()
            Call ListBranches()

            AddHandler CmbCities.SelectedIndexChanged, AddressOf CmbCities_SelectedIndexChanged

            ' Call mLoadTravelAgencyBranches()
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

        'Private Sub frmrptSalesWithoutreceipt_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        '    Call gTlbRestoreToolBarState(Me.Name)
        'End Sub

        'Private Sub frmrptSalesWithoutreceipt_Deactivate(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Deactivate
        '    Call gTlbActivateNavigation()
        '    Call gTlbActivatedEdition()
        'End Sub

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub

        Private Sub AddParameter(ByRef colSPParameters As Collection, ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)

            Dim parNewParameter = New SqlClient.SqlParameter

            'Configures the new parameter
            parNewParameter.ParameterName = Name
            parNewParameter.DbType = Type
            parNewParameter.Value = Value
            parNewParameter.Direction = Direction

            'Add new parameter to collection
            colSPParameters.Add(parNewParameter)
        End Sub

        Private Sub cmdOk_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdOk.Click
            Dim rptReport As New Integra_Report.Integra_report.ReportDocument
            Dim oCrParam As New CrystalDecisions.Shared.ParameterField
            Dim objfrmReportView As frmReportView

            Dim strErrorMessage As String


            If Chkcontado.Checked = False And chkTarjeta.Checked = False Then
                strErrorMessage = "- Debe especificar el tipo de pago a considerar(Contado/Crédito)."
            End If

            If dtpFinalDate.Value.Date < dtpInitialDate.Value.Date Then
                'If dtpInitialDate.Value > dtpFinalDate.Value Then
                strErrorMessage = IIf(strErrorMessage = String.Empty, String.Empty, strErrorMessage & vbCr & vbLf) & "- Rango de fechas inválido: La fecha de inicio no puede ser posterior a la fecha final"
            End If

            If strErrorMessage <> String.Empty Then
                MessageBox.Show("Debe corregir la(s) siguientes inconsistencia(s) para ejecutar el reporte: " & vbCr & vbLf & strErrorMessage, "Reporte Facturas Sin Recibo de Caja", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Try
                Dim colSPParameters = New Collection
                Dim dbDatabase As New DataBaseCompV2.clsDbOperation

                dbDatabase.SPName = "sp_ReadInvoiceDetail"
                dbDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                dbDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

                AddParameter(colSPParameters, "@InitialDocDate", DbType.Date, dtpInitialDate.Value, ParameterDirection.Input)
                AddParameter(colSPParameters, "@FinalDocDate", DbType.Date, dtpFinalDate.Value, ParameterDirection.Input)
                AddParameter(colSPParameters, "@ShowOnlyActiveInvoices", DbType.Boolean, True, ParameterDirection.Input)
                AddParameter(colSPParameters, "@ShowInvoiceReceipt", DbType.Int16, 2, ParameterDirection.Input)

                If Not ChkAllBranch.Checked Then
                    AddParameter(colSPParameters, "@TravelAgencyBranchId", DbType.Int32, cboListTravelAgencyBranchs.SelectedValue, ParameterDirection.Input)
                End If

                If Not ChkAllCities.Checked Then
                    AddParameter(colSPParameters, "@CityBranchIATA", DbType.String, CmbCities.SelectedValue, ParameterDirection.Input)
                End If

                If Chkcontado.Checked Then
                    AddParameter(colSPParameters, "@ShowCashCheckPayment", DbType.Boolean, True, ParameterDirection.Input)
                    AddParameter(colSPParameters, "@ShowCreditAgyPayment", DbType.Boolean, True, ParameterDirection.Input)
                End If

                If chkTarjeta.Checked Then
                    AddParameter(colSPParameters, "@ShowCreditCardPayment", DbType.Boolean, True, ParameterDirection.Input)
                    'AddParameter(colSPParameters, "@ShowCreditAgyPayment", DbType.Boolean, True, ParameterDirection.Input)
                End If

                If dbDatabase.ExecuteSP(colSPParameters) Then 'Execute Stored Procedure

                    Dim tblInvoiceWithoutReceipt As DataTable

                    tblInvoiceWithoutReceipt = CType(dbDatabase.Dataset, DataSet).Tables(0)

                    Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table

                    rptReport.Load((Directory.GetCurrentDirectory().ToString() & "\Reports") & "\Billing\rptInvoiceWithoutReceipt.rpt")

                    'Set report parameters
                    rptReport.SetParameterValue("InitialDate", dtpInitialDate.Value)
                    rptReport.SetParameterValue("FinalDate", dtpFinalDate.Value)
                    rptReport.SetParameterValue("Ciudad", IIf(ChkAllCities.Checked, "Todas", CmbCities.Text))
                    rptReport.SetParameterValue("Sucursal", IIf(ChkAllBranch.Checked, "Todas", cboListTravelAgencyBranchs.Text))
                    rptReport.SetParameterValue("Agency", gstrtravelAgencyName)

                    tbCurrent = rptReport.Database.Tables(0)
                    tbCurrent.SetDataSource(tblInvoiceWithoutReceipt)

                    'Show report into an MDI Window
                    objfrmReportView = New frmReportView
                    objfrmReportView.Tittle = Me.Tittle
                    objfrmReportView.Source = rptReport
                    objfrmReportView.WindowState = FormWindowState.Maximized
                    objfrmReportView.Show()

                    objfrmReportView = Nothing
                    tblInvoiceWithoutReceipt = Nothing
                Else
                    Throw New Exception("Error al generar el reporte " & dbDatabase.ErrorNumber.ToString() & " " & dbDatabase.ErrorDescription)
                End If
            Catch ex As EngineException
                MessageBox.Show(ex.Message, "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try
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

        'Private Sub optWithoutReceipt_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
        '    If optWithoutReceipt.Checked = True Then
        '        grpIncluir.Visible = True
        '        Chkcontado.Visible = True
        '        chkTarjeta.Visible = True
        '    Else
        '        grpIncluir.Visible = False
        '        Chkcontado.Visible = False
        '        chkTarjeta.Visible = False
        '    End If
        'End Sub

        'Private Sub optWithReceipt_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
        '    If optWithReceipt.Checked = True Then
        '        grpIncluir.Visible = False
        '        Chkcontado.Visible = False
        '        chkTarjeta.Visible = False
        '    Else
        '        grpIncluir.Visible = True
        '        Chkcontado.Visible = True
        '        chkTarjeta.Visible = True
        '    End If
        'End Sub

        Private Sub ChkAllCities_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ChkAllCities.CheckedChanged
            If Me.ChkAllCities.Checked = True Then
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

        Private Sub ChkAllBranch_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ChkAllBranch.CheckedChanged
            If Me.ChkAllBranch.Checked = True Then
                Me.cboListTravelAgencyBranchs.Enabled = False
                strCityIataCode = ""
                intBranchID = 0

            Else
                Me.cboListTravelAgencyBranchs.Enabled = True
            End If
        End Sub

    End Class

End Namespace
