Imports CrystalDecisions.CrystalReports.Engine
Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Reports
    Public Class frmResumSalesBySubProductType
        Inherits IntegraMenuUserC.ucIntegraBase
        Public Event Desechar(ByVal TagID As Integer)


        Private strCityIataCode As String
        Private intBranchID As Integer
        Private intSubProductID As Integer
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
        Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents cmdOK As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents cboListTravelAgencyBranchs As System.Windows.Forms.ComboBox
        Friend WithEvents dtpInitialDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents dtpFinalDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents CmbCities As System.Windows.Forms.ComboBox
        Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
        Friend WithEvents chkAllCities As System.Windows.Forms.CheckBox
        Friend WithEvents chkAllSuc As System.Windows.Forms.CheckBox
        Friend WithEvents GroupBox4 As System.Windows.Forms.GroupBox
        Friend WithEvents chkAllSubProductType As System.Windows.Forms.CheckBox
        Friend WithEvents cmbSubProductType As System.Windows.Forms.ComboBox
        Friend WithEvents GroupBox5 As System.Windows.Forms.GroupBox
        Friend WithEvents optUSD As System.Windows.Forms.RadioButton
        Friend WithEvents optCOP As System.Windows.Forms.RadioButton
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmResumSalesBySubProductType))
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.dtpFinalDate = New System.Windows.Forms.DateTimePicker()
            Me.dtpInitialDate = New System.Windows.Forms.DateTimePicker()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.GroupBox2 = New System.Windows.Forms.GroupBox()
            Me.chkAllSuc = New System.Windows.Forms.CheckBox()
            Me.cboListTravelAgencyBranchs = New System.Windows.Forms.ComboBox()
            Me.cmdOK = New IntegraMenuUserC.uscIntegraBoton(true)
            Me.CmbCities = New System.Windows.Forms.ComboBox()
            Me.GroupBox3 = New System.Windows.Forms.GroupBox()
            Me.chkAllCities = New System.Windows.Forms.CheckBox()
            Me.GroupBox4 = New System.Windows.Forms.GroupBox()
            Me.chkAllSubProductType = New System.Windows.Forms.CheckBox()
            Me.cmbSubProductType = New System.Windows.Forms.ComboBox()
            Me.GroupBox5 = New System.Windows.Forms.GroupBox()
            Me.optUSD = New System.Windows.Forms.RadioButton()
            Me.optCOP = New System.Windows.Forms.RadioButton()
            Me.GroupBox1.SuspendLayout()
            Me.GroupBox2.SuspendLayout()
            Me.GroupBox3.SuspendLayout()
            Me.GroupBox4.SuspendLayout()
            Me.GroupBox5.SuspendLayout()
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
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.dtpFinalDate)
            Me.GroupBox1.Controls.Add(Me.dtpInitialDate)
            Me.GroupBox1.Controls.Add(Me.Label2)
            Me.GroupBox1.Controls.Add(Me.Label1)
            Me.GroupBox1.Location = New System.Drawing.Point(6, 62)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(384, 56)
            Me.GroupBox1.TabIndex = 0
            Me.GroupBox1.TabStop = False
            Me.GroupBox1.Text = "Periodo"
            '
            'dtpFinalDate
            '
            Me.dtpFinalDate.CustomFormat = "dd/MM/yyyy"
            Me.dtpFinalDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpFinalDate.Location = New System.Drawing.Point(288, 24)
            Me.dtpFinalDate.Name = "dtpFinalDate"
            Me.dtpFinalDate.Size = New System.Drawing.Size(88, 20)
            Me.dtpFinalDate.TabIndex = 3
            '
            'dtpInitialDate
            '
            Me.dtpInitialDate.CustomFormat = "dd/MM/yyyy"
            Me.dtpInitialDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpInitialDate.Location = New System.Drawing.Point(136, 24)
            Me.dtpInitialDate.Name = "dtpInitialDate"
            Me.dtpInitialDate.Size = New System.Drawing.Size(88, 20)
            Me.dtpInitialDate.TabIndex = 2
            '
            'Label2
            '
            Me.Label2.AutoSize = True
            Me.Label2.Location = New System.Drawing.Point(240, 26)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(35, 13)
            Me.Label2.TabIndex = 1
            Me.Label2.Text = "Hasta"
            '
            'Label1
            '
            Me.Label1.AutoSize = True
            Me.Label1.Location = New System.Drawing.Point(16, 26)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(105, 13)
            Me.Label1.TabIndex = 0
            Me.Label1.Text = "Incluir Ventas Desde"
            '
            'GroupBox2
            '
            Me.GroupBox2.Controls.Add(Me.chkAllSuc)
            Me.GroupBox2.Controls.Add(Me.cboListTravelAgencyBranchs)
            Me.GroupBox2.Location = New System.Drawing.Point(6, 217)
            Me.GroupBox2.Name = "GroupBox2"
            Me.GroupBox2.Size = New System.Drawing.Size(384, 48)
            Me.GroupBox2.TabIndex = 1
            Me.GroupBox2.TabStop = False
            Me.GroupBox2.Text = "Oficina"
            '
            'chkAllSuc
            '
            Me.chkAllSuc.Location = New System.Drawing.Point(287, 17)
            Me.chkAllSuc.Name = "chkAllSuc"
            Me.chkAllSuc.Size = New System.Drawing.Size(67, 24)
            Me.chkAllSuc.TabIndex = 12
            Me.chkAllSuc.Text = "Todas"
            '
            'cboListTravelAgencyBranchs
            '
            Me.cboListTravelAgencyBranchs.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.cboListTravelAgencyBranchs.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboListTravelAgencyBranchs.Location = New System.Drawing.Point(44, 16)
            Me.cboListTravelAgencyBranchs.Name = "cboListTravelAgencyBranchs"
            Me.cboListTravelAgencyBranchs.Size = New System.Drawing.Size(224, 21)
            Me.cboListTravelAgencyBranchs.TabIndex = 11
            '
            'cmdOK
            '
            Me.cmdOK.Location = New System.Drawing.Point(321, 328)
            Me.cmdOK.Name = "cmdOK"
            Me.cmdOK.Size = New System.Drawing.Size(69, 26)
            Me.cmdOK.TabIndex = 2
            Me.cmdOK.Text = "Aceptar"
            '
            'CmbCities
            '
            Me.CmbCities.Location = New System.Drawing.Point(45, 16)
            Me.CmbCities.Name = "CmbCities"
            Me.CmbCities.Size = New System.Drawing.Size(224, 21)
            Me.CmbCities.TabIndex = 14
            '
            'GroupBox3
            '
            Me.GroupBox3.Controls.Add(Me.chkAllCities)
            Me.GroupBox3.Controls.Add(Me.CmbCities)
            Me.GroupBox3.Location = New System.Drawing.Point(6, 168)
            Me.GroupBox3.Name = "GroupBox3"
            Me.GroupBox3.Size = New System.Drawing.Size(384, 48)
            Me.GroupBox3.TabIndex = 15
            Me.GroupBox3.TabStop = False
            Me.GroupBox3.Text = "Ciudades"
            '
            'chkAllCities
            '
            Me.chkAllCities.Location = New System.Drawing.Point(287, 16)
            Me.chkAllCities.Name = "chkAllCities"
            Me.chkAllCities.Size = New System.Drawing.Size(76, 24)
            Me.chkAllCities.TabIndex = 15
            Me.chkAllCities.Text = "Todas"
            '
            'GroupBox4
            '
            Me.GroupBox4.Controls.Add(Me.chkAllSubProductType)
            Me.GroupBox4.Controls.Add(Me.cmbSubProductType)
            Me.GroupBox4.Location = New System.Drawing.Point(7, 119)
            Me.GroupBox4.Name = "GroupBox4"
            Me.GroupBox4.Size = New System.Drawing.Size(384, 48)
            Me.GroupBox4.TabIndex = 16
            Me.GroupBox4.TabStop = False
            Me.GroupBox4.Text = "Tipos de subproducto"
            '
            'chkAllSubProductType
            '
            Me.chkAllSubProductType.Location = New System.Drawing.Point(287, 16)
            Me.chkAllSubProductType.Name = "chkAllSubProductType"
            Me.chkAllSubProductType.Size = New System.Drawing.Size(76, 24)
            Me.chkAllSubProductType.TabIndex = 15
            Me.chkAllSubProductType.Text = "Todas"
            '
            'cmbSubProductType
            '
            Me.cmbSubProductType.Location = New System.Drawing.Point(45, 16)
            Me.cmbSubProductType.Name = "cmbSubProductType"
            Me.cmbSubProductType.Size = New System.Drawing.Size(224, 21)
            Me.cmbSubProductType.TabIndex = 14
            '
            'GroupBox5
            '
            Me.GroupBox5.Controls.Add(Me.optUSD)
            Me.GroupBox5.Controls.Add(Me.optCOP)
            Me.GroupBox5.Location = New System.Drawing.Point(7, 266)
            Me.GroupBox5.Name = "GroupBox5"
            Me.GroupBox5.Size = New System.Drawing.Size(384, 56)
            Me.GroupBox5.TabIndex = 21
            Me.GroupBox5.TabStop = False
            Me.GroupBox5.Text = "Moneda"
            '
            'optUSD
            '
            Me.optUSD.Location = New System.Drawing.Point(135, 24)
            Me.optUSD.Name = "optUSD"
            Me.optUSD.Size = New System.Drawing.Size(72, 24)
            Me.optUSD.TabIndex = 1
            Me.optUSD.Text = "Dólares"
            '
            'optCOP
            '
            Me.optCOP.Checked = True
            Me.optCOP.Location = New System.Drawing.Point(32, 24)
            Me.optCOP.Name = "optCOP"
            Me.optCOP.Size = New System.Drawing.Size(72, 24)
            Me.optCOP.TabIndex = 0
            Me.optCOP.TabStop = True
            Me.optCOP.Text = "Pesos"
            '
            'frmResumSalesBySubProductType
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.GroupBox5)
            Me.Controls.Add(Me.GroupBox4)
            Me.Controls.Add(Me.GroupBox3)
            Me.Controls.Add(Me.cmdOK)
            Me.Controls.Add(Me.GroupBox2)
            Me.Controls.Add(Me.GroupBox1)
            Me.Name = "frmResumSalesBySubProductType"
            Me.Size = New System.Drawing.Size(394, 369)
            Me.Controls.SetChildIndex(Me.GroupBox1, 0)
            Me.Controls.SetChildIndex(Me.GroupBox2, 0)
            Me.Controls.SetChildIndex(Me.cmdOK, 0)
            Me.Controls.SetChildIndex(Me.GroupBox3, 0)
            Me.Controls.SetChildIndex(Me.GroupBox4, 0)
            Me.Controls.SetChildIndex(Me.GroupBox5, 0)
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            Me.GroupBox2.ResumeLayout(False)
            Me.GroupBox3.ResumeLayout(False)
            Me.GroupBox4.ResumeLayout(False)
            Me.GroupBox5.ResumeLayout(False)
            Me.ResumeLayout(False)

        End Sub

#End Region

        Private objParameters As Collection
        Private Sub frmResumSalesBySubProductType_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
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
            Call mLoadTravelAgencyBranches()
            Call gLoadComboBoxWithBasicTables("SubProductTypes", Me.cmbSubProductType)
            AddHandler CmbCities.SelectedIndexChanged, AddressOf CmbCities_SelectedIndexChanged
            Me.dtpFinalDate.Value = Now
            Me.dtpInitialDate.Value = Now
            Me.chkAllCities.Checked = True
            Me.chkAllSuc.Checked = True
            Me.chkAllSubProductType.Checked = True
        End Sub
        Private Sub CmbCities_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles CmbCities.SelectedIndexChanged
            If Not Me.CmbCities.SelectedValue Is Nothing Then
                strCityIataCode = Me.CmbCities.SelectedValue
                Call mLoadTravelAgencyBranches()
            End If
        End Sub
        Private Sub mLoadTravelAgencyBranches()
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
        Private Sub cmdOK_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdOK.Click

            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            Dim rptReport As New Integra_Report.Integra_report.ReportDocument
            Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table
            Dim objfrmReportView As frmReportView

            Dim vBranchId As Integer
            If chkAllSuc.Checked Then
                vBranchId = 0
            Else
                vBranchId = Me.cboListTravelAgencyBranchs.SelectedValue
            End If

            Dim vCityId As String
            If Me.chkAllCities.Checked Then
                vCityId = ""
            Else
                vCityId = Me.CmbCities.SelectedValue
            End If

            Dim vSubProductType As Integer
            If Me.chkAllSubProductType.Checked Then
                vSubProductType = 0
            Else
                vSubProductType = Me.cmbSubProductType.SelectedValue
            End If

            Me.Cursor = System.Windows.Forms.Cursors.WaitCursor
            Try

                objDatabase.SPName = "sp_ReadInvoiceDetail"

                Dim strNomInforme As String
                strNomInforme = "\Reports\Sales\rptResumSalesBySubproductType.rpt"

                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
                objParameters = New Collection

                AddParameter("@InitialDocDate", DbType.DateTime, Me.dtpInitialDate.Value, ParameterDirection.Input)
                AddParameter("@FinalDocDate", DbType.DateTime, Me.dtpFinalDate.Value, ParameterDirection.Input)
                AddParameter("@TravelAgencyBranchId", DbType.Int32, vBranchId, ParameterDirection.Input)
                AddParameter("@SubProductTypeId", DbType.Int32, vSubProductType, ParameterDirection.Input)
                AddParameter("@CityBranchIATA", DbType.String, vCityId, ParameterDirection.Input)
                AddParameter("@ShowActiveInvoiceAndReference", DbType.Boolean, True, ParameterDirection.Input)

                If objDatabase.ExecuteSP(objParameters) Then

                    Dim dsDetailSales As DataSet
                    dsDetailSales = objDatabase.Dataset


                    rptReport.Load(Application.StartupPath & strNomInforme)
                    rptReport.SetParameterValue("InitialDate", Me.dtpInitialDate.Value)
                    rptReport.SetParameterValue("FinalDate", Me.dtpFinalDate.Value)
                    rptReport.SetParameterValue("COPCoin", Me.optCOP.Checked)
                    rptReport.SetParameterValue("Agency", gstrtravelAgencyName)


                    tbCurrent = rptReport.Database.Tables(0)
                    tbCurrent.SetDataSource(dsDetailSales.Tables(0))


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

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub

        'Private Sub frmResumSalesBySubProductType_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        '    Call gTlbRestoreToolBarState(Me.Name)
        'End Sub

        'Private Sub frmResumSalesBySubProductType_Deactivate(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Deactivate
        '    Call gTlbActivateNavigation()
        '    Call gTlbActivatedEdition()
        'End Sub

        Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
            Dim oParam = New SqlClient.SqlParameter

            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)
        End Function

        Private Sub chkAllCities_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAllCities.CheckedChanged
            If chkAllCities.Checked Then
                Me.CmbCities.Enabled = False
                strCityIataCode = ""
                Call mLoadTravelAgencyBranches()
            Else
                strCityIataCode = Me.CmbCities.SelectedValue
                Call mLoadTravelAgencyBranches()
                Me.CmbCities.Enabled = True
            End If
        End Sub

        Private Sub chkAllSuc_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAllSuc.CheckedChanged
            If chkAllSuc.Checked Then
                Me.cboListTravelAgencyBranchs.Enabled = False
                intBranchID = 0
            Else
                Me.cboListTravelAgencyBranchs.Enabled = True
            End If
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


        Private Sub chkAllSubProductType_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAllSubProductType.CheckedChanged
            If chkAllSubProductType.Checked Then
                Me.cmbSubProductType.Enabled = False
                intSubProductID = 0
            Else
                Me.cmbSubProductType.Enabled = True
            End If
        End Sub

        Private Sub cmbSubProductType_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmbSubProductType.SelectedIndexChanged

        End Sub

    End Class

End Namespace
