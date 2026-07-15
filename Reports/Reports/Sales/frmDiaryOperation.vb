Imports CrystalDecisions.CrystalReports.Engine
Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.IO

Namespace Reports
    Public Class frmDiaryOperation
        Inherits IntegraMenuUserC.ucIntegraBase
        Public Event Desechar(ByVal TagID As Integer)


        Private frmPrim As frmMain
        Private objParameters As Collection
        Private mobjThridParty As ThirdParties.clsThirdParties
        Private objAccount As Accounts.clsAccounts
        Private strCityIataCode As String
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
        Friend WithEvents grbPeriod As System.Windows.Forms.GroupBox
        Friend WithEvents lblInitial As System.Windows.Forms.Label
        Friend WithEvents dtpInitialDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents cmdAccept As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents grbSucursal As System.Windows.Forms.GroupBox
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents cboOficce1 As System.Windows.Forms.ComboBox
        Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
        Friend WithEvents chkAllCities As System.Windows.Forms.CheckBox
        Friend WithEvents CmbCities As System.Windows.Forms.ComboBox
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents cboOficce2 As System.Windows.Forms.ComboBox
        Friend WithEvents Label2 As System.Windows.Forms.Label
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmDiaryOperation))
            Me.grbPeriod = New System.Windows.Forms.GroupBox()
            Me.lblInitial = New IntegraMenuUserC.uscLabel()
            Me.dtpInitialDate = New System.Windows.Forms.DateTimePicker()
            Me.cmdAccept = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.grbSucursal = New System.Windows.Forms.GroupBox()
            Me.cboOficce1 = New System.Windows.Forms.ComboBox()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.GroupBox3 = New System.Windows.Forms.GroupBox()
            Me.chkAllCities = New System.Windows.Forms.CheckBox()
            Me.CmbCities = New System.Windows.Forms.ComboBox()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.cboOficce2 = New System.Windows.Forms.ComboBox()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.grbPeriod.SuspendLayout()
            Me.grbSucursal.SuspendLayout()
            Me.GroupBox3.SuspendLayout()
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
            'grbPeriod
            '
            Me.grbPeriod.Controls.Add(Me.lblInitial)
            Me.grbPeriod.Controls.Add(Me.dtpInitialDate)
            Me.grbPeriod.Location = New System.Drawing.Point(3, 202)
            Me.grbPeriod.Name = "grbPeriod"
            Me.grbPeriod.Size = New System.Drawing.Size(360, 52)
            Me.grbPeriod.TabIndex = 3
            Me.grbPeriod.TabStop = False
            '
            'lblInitial
            '
            Me.lblInitial.Location = New System.Drawing.Point(24, 21)
            Me.lblInitial.Name = "lblInitial"
            Me.lblInitial.Size = New System.Drawing.Size(40, 21)
            Me.lblInitial.TabIndex = 4
            Me.lblInitial.Text = "Fecha"
            '
            'dtpInitialDate
            '
            Me.dtpInitialDate.CustomFormat = "dd/MM/yyyy"
            Me.dtpInitialDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpInitialDate.Location = New System.Drawing.Point(98, 17)
            Me.dtpInitialDate.Name = "dtpInitialDate"
            Me.dtpInitialDate.Size = New System.Drawing.Size(110, 20)
            Me.dtpInitialDate.TabIndex = 0
            '
            'cmdAccept
            '
            Me.cmdAccept.Location = New System.Drawing.Point(275, 271)
            Me.cmdAccept.Name = "cmdAccept"
            Me.cmdAccept.Size = New System.Drawing.Size(80, 22)
            Me.cmdAccept.TabIndex = 6
            Me.cmdAccept.Text = "Aceptar"
            '
            'grbSucursal
            '
            Me.grbSucursal.Controls.Add(Me.cboOficce1)
            Me.grbSucursal.Controls.Add(Me.Label1)
            Me.grbSucursal.Location = New System.Drawing.Point(3, 108)
            Me.grbSucursal.Name = "grbSucursal"
            Me.grbSucursal.Size = New System.Drawing.Size(360, 47)
            Me.grbSucursal.TabIndex = 10
            Me.grbSucursal.TabStop = False
            Me.grbSucursal.Text = "Sucursales"
            '
            'cboOficce1
            '
            Me.cboOficce1.Location = New System.Drawing.Point(98, 19)
            Me.cboOficce1.Name = "cboOficce1"
            Me.cboOficce1.Size = New System.Drawing.Size(254, 21)
            Me.cboOficce1.TabIndex = 5
            '
            'Label1
            '
            Me.Label1.Location = New System.Drawing.Point(24, 23)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(48, 21)
            Me.Label1.TabIndex = 4
            Me.Label1.Text = "Desde"
            '
            'GroupBox3
            '
            Me.GroupBox3.Controls.Add(Me.chkAllCities)
            Me.GroupBox3.Controls.Add(Me.CmbCities)
            Me.GroupBox3.Location = New System.Drawing.Point(3, 58)
            Me.GroupBox3.Name = "GroupBox3"
            Me.GroupBox3.Size = New System.Drawing.Size(361, 49)
            Me.GroupBox3.TabIndex = 19
            Me.GroupBox3.TabStop = False
            Me.GroupBox3.Text = "Ciudades"
            '
            'chkAllCities
            '
            Me.chkAllCities.Location = New System.Drawing.Point(28, 19)
            Me.chkAllCities.Name = "chkAllCities"
            Me.chkAllCities.Size = New System.Drawing.Size(60, 22)
            Me.chkAllCities.TabIndex = 15
            Me.chkAllCities.Text = "Todas"
            '
            'CmbCities
            '
            Me.CmbCities.Location = New System.Drawing.Point(101, 15)
            Me.CmbCities.Name = "CmbCities"
            Me.CmbCities.Size = New System.Drawing.Size(251, 21)
            Me.CmbCities.TabIndex = 14
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.cboOficce2)
            Me.GroupBox1.Controls.Add(Me.Label2)
            Me.GroupBox1.Location = New System.Drawing.Point(4, 155)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(360, 46)
            Me.GroupBox1.TabIndex = 20
            Me.GroupBox1.TabStop = False
            '
            'cboOficce2
            '
            Me.cboOficce2.Location = New System.Drawing.Point(98, 17)
            Me.cboOficce2.Name = "cboOficce2"
            Me.cboOficce2.Size = New System.Drawing.Size(254, 21)
            Me.cboOficce2.TabIndex = 8
            '
            'Label2
            '
            Me.Label2.Location = New System.Drawing.Point(24, 17)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(48, 21)
            Me.Label2.TabIndex = 7
            Me.Label2.Text = "Hasta"
            '
            'frmDiaryOperation
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.GroupBox1)
            Me.Controls.Add(Me.GroupBox3)
            Me.Controls.Add(Me.grbSucursal)
            Me.Controls.Add(Me.cmdAccept)
            Me.Controls.Add(Me.grbPeriod)
            Me.Name = "frmDiaryOperation"
            Me.Size = New System.Drawing.Size(367, 296)
            Me.Controls.SetChildIndex(Me.grbPeriod, 0)
            Me.Controls.SetChildIndex(Me.cmdAccept, 0)
            Me.Controls.SetChildIndex(Me.grbSucursal, 0)
            Me.Controls.SetChildIndex(Me.GroupBox3, 0)
            Me.Controls.SetChildIndex(Me.GroupBox1, 0)
            Me.grbPeriod.ResumeLayout(False)
            Me.grbSucursal.ResumeLayout(False)
            Me.GroupBox3.ResumeLayout(False)
            Me.GroupBox1.ResumeLayout(False)
            Me.ResumeLayout(False)

        End Sub

#End Region

        Private Sub frmDiaryOperation_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

            'frmPrim = Me.ParentForm
            ''frmPrim.tlbPrincipal.Buttons.Item(0).Enabled = False    'primero
            ''frmPrim.tlbPrincipal.Buttons.Item(1).Enabled = False    'anterior
            ''frmPrim.tlbPrincipal.Buttons.Item(2).Enabled = False    'siguiente
            ''frmPrim.tlbPrincipal.Buttons.Item(3).Enabled = False    'ultimo
            ''frmPrim.tlbPrincipal.Buttons.Item(4).Enabled = False    'ultimo
            ''frmPrim.tlbPrincipal.Buttons.Item(5).Enabled = False    'ultimo
            ''frmPrim.tlbPrincipal.Buttons.Item(6).Enabled = False    'editar
            ''frmPrim.tlbPrincipal.Buttons.Item(7).Enabled = False    'salvar
            ''frmPrim.tlbPrincipal.Buttons.Item(8).Enabled = False    'deshacer
            ''frmPrim.tlbPrincipal.Buttons.Item(9).Enabled = False    'eliminar

            RemoveHandler CmbCities.SelectedIndexChanged, AddressOf CmbCities_SelectedIndexChanged
            strCityIataCode = ""
            Call ListCities()
            Call mListTravelAgencyBranches1()
            Call mListTravelAgencyBranches2()
            AddHandler CmbCities.SelectedIndexChanged, AddressOf CmbCities_SelectedIndexChanged
            Me.chkAllCities.Checked = True
            'Dim objTravelAgencyBranches As New TravelAgencies.clsTravelAgencyBranches
            ''Dim dsTravelAgencyBranches As DataSet
            'Dim intIndex As Integer


            '''''''''''''''''''''''''''  prueba
            'Dim dsTravelAgencyBranches As New DataSet
            'Dim tblBranches As New DataTable("Branches")
            'tblBranches.Columns.Add("ID", System.Type.GetType("System.Int32"))
            'tblBranches.Columns.Add("Name", System.Type.GetType("System.String"))
            'dsTravelAgencyBranches.Tables.Add(tblBranches)

            'Dim dsCopy As DataSet = dsTravelAgencyBranches.Clone()

            'Dim objOficce As Object

            'For Each objOficce In gcolTravelAgencyBranches

            '    Dim drNewRow As DataRow = _
            '        dsTravelAgencyBranches.Tables("Branches").NewRow

            '    drNewRow("ID") = objOficce.ID
            '    drNewRow("Name") = objOficce.Name
            '    dsTravelAgencyBranches.Tables("Branches").Rows.Add(drNewRow)

            '    Dim drNewRow1 As DataRow = _
            '                    dsCopy.Tables("Branches").NewRow

            '    drNewRow1("ID") = objOficce.ID
            '    drNewRow1("Name") = objOficce.Name
            '    dsCopy.Tables("Branches").Rows.Add(drNewRow1)

            'Next
            'objOficce = Nothing

            '''



            'Try
            '    'objTravelAgencyBranches.UdlFileName = gstrBackOfficeUDLName
            '    'objTravelAgencyBranches.AgencyID = gintTravelAgencyID
            '    'objTravelAgencyBranches.Name = "%"

            '    'dsTravelAgencyBranches = objTravelAgencyBranches.List


            '    Me.cboOficce1.DataSource = Nothing
            '    Me.cboOficce1.Items.Clear()

            '    Me.cboOficce1.DataSource = dsTravelAgencyBranches.Tables(0)
            '    Me.cboOficce1.DisplayMember = "Name"
            '    Me.cboOficce1.ValueMember = "ID"

            '    'dsTravelAgencyBranches = Nothing

            '    'objTravelAgencyBranches.UdlFileName = gstrBackOfficeUDLName
            '    'objTravelAgencyBranches.AgencyID = gintTravelAgencyID
            '    'objTravelAgencyBranches.Name = "%"

            '    'dsTravelAgencyBranches = objTravelAgencyBranches.List

            '    Me.cboOficce2.DataSource = Nothing
            '    Me.cboOficce2.Items.Clear()

            '    Me.cboOficce2.DataSource = dsCopy.Tables(0)
            '    Me.cboOficce2.DisplayMember = "Name"
            '    Me.cboOficce2.ValueMember = "ID"

            '    Dim intCant As Integer
            '    intCant = Me.cboOficce2.Items.Count()
            '    Me.cboOficce2.SelectedIndex = intCant - 1

            'Catch ex As Exception
            '    MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            'Finally
            '    objTravelAgencyBranches = Nothing
            '    dsTravelAgencyBranches = Nothing
            'End Try



        End Sub
        Private Sub CmbCities_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles CmbCities.SelectedIndexChanged
            If Not Me.CmbCities.SelectedValue Is Nothing Then
                strCityIataCode = Me.CmbCities.SelectedValue
                Call mListTravelAgencyBranches1()
                Call mListTravelAgencyBranches2()
            End If
        End Sub
        Private Sub mListTravelAgencyBranches1()
            Dim objBranch As New TravelAgencies.clsTravelAgencyBranches
            Dim dsBranch As New DataSet
            Dim intCant As Integer

            Try
                objBranch.UdlFileName = gstrBackOfficeUDLName
                objBranch.CityIataCode = strCityIataCode

                dsBranch = objBranch.ListBranchByIATACode

                Me.cboOficce1.DataSource = Nothing
                Me.cboOficce1.Items.Clear()
                Me.cboOficce1.DataSource = dsBranch.Tables(0)
                Me.cboOficce1.DisplayMember = "Name"
                Me.cboOficce1.ValueMember = "ID"

                'Me.cboOficce2.DataSource = Nothing
                'Me.cboOficce2.Items.Clear()
                'Me.cboOficce2.DataSource = dsBranch.Tables(0)
                'Me.cboOficce2.DisplayMember = "Name"
                'Me.cboOficce2.ValueMember = "ID"


            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objBranch = Nothing
            End Try


        End Sub
        Private Sub mListTravelAgencyBranches2()
            Dim objBranch As New TravelAgencies.clsTravelAgencyBranches
            Dim dsBranch As New DataSet
            Dim intCant As Integer

            Try
                objBranch.UdlFileName = gstrBackOfficeUDLName
                objBranch.CityIataCode = strCityIataCode

                dsBranch = objBranch.ListBranchByIATACode

                'Me.cboOficce1.DataSource = Nothing
                'Me.cboOficce1.Items.Clear()
                'Me.cboOficce1.DataSource = dsBranch.Tables(0)
                'Me.cboOficce1.DisplayMember = "Name"
                'Me.cboOficce1.ValueMember = "ID"

                Me.cboOficce2.DataSource = Nothing
                Me.cboOficce2.Items.Clear()
                Me.cboOficce2.DataSource = dsBranch.Tables(0)
                Me.cboOficce2.DisplayMember = "Name"
                Me.cboOficce2.ValueMember = "ID"


            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objBranch = Nothing
            End Try


        End Sub
        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)

            Select Case intButtomIndex

                Case 10 'Salir

                    ' despues quitar
                    ''frmPrim.tlbPrincipal.Buttons.Item(0).Enabled = True    'primero
                    ''frmPrim.tlbPrincipal.Buttons.Item(1).Enabled = True    'anterior
                    ''frmPrim.tlbPrincipal.Buttons.Item(2).Enabled = True    'siguiente
                    ''frmPrim.tlbPrincipal.Buttons.Item(3).Enabled = True    'ultimo
                    ''frmPrim.tlbPrincipal.Buttons.Item(4).Enabled = True    'ultimo
                    ''frmPrim.tlbPrincipal.Buttons.Item(5).Enabled = True    'ultimo
                    ''frmPrim.tlbPrincipal.Buttons.Item(6).Enabled = True    'editar
                    ''frmPrim.tlbPrincipal.Buttons.Item(7).Enabled = True    'salvar
                    ''frmPrim.tlbPrincipal.Buttons.Item(8).Enabled = True    'deshacer
                    ''frmPrim.tlbPrincipal.Buttons.Item(9).Enabled = True    'eliminar

                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()

            End Select

        End Sub

        Private Sub cmdAccept_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAccept.Click


            Dim objDatabase As New DataBaseCompV2.clsDbOperation

            objDatabase.SPName = "sp_DiaryOperation"

            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            objParameters = New Collection
            If Me.cboOficce1.SelectedValue > Me.cboOficce2.SelectedValue Then
                AddParameter("@intTravelAgyBranchID1", DbType.Int32,
                    Me.cboOficce2.SelectedValue, ParameterDirection.Input)
                AddParameter("@intTravelAgyBranchID2", DbType.Int32,
                    Me.cboOficce1.SelectedValue, ParameterDirection.Input)
            Else
                AddParameter("@intTravelAgyBranchID1", DbType.Int32,
                    Me.cboOficce1.SelectedValue, ParameterDirection.Input)
                AddParameter("@intTravelAgyBranchID2", DbType.Int32,
                    Me.cboOficce2.SelectedValue, ParameterDirection.Input)
            End If
            AddParameter("@datInitialDate", DbType.DateTime, Me.dtpInitialDate.Value,
                ParameterDirection.Input)
            AddParameter("@gintTravelAgencyID", DbType.Int32, gintTravelAgencyID, ParameterDirection.Input)
            AddParameter("@intNumDecimals", DbType.Int32, gintDecimalPrecision, ParameterDirection.Input)
            AddParameter("@strCityIataCode", DbType.String, strCityIataCode, ParameterDirection.Input)

            If objDatabase.ExecuteSP(objParameters) Then

                Dim dsOperation As DataSet
                dsOperation = objDatabase.Dataset

                Dim rptReport As New Integra_Report.Integra_report.ReportDocument
                Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table

                rptReport.Load(
                    Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Sales\rptDiaryOperation.rpt")

                ' rptReport.SetParameterValue("Date", Me.dtpInitialDate.Value)
                rptReport.SetParameterValue("Agency", gstrtravelAgencyName)

                tbCurrent = rptReport.Database.Tables(0)
                tbCurrent.SetDataSource(dsOperation.Tables(0))

                Dim objfrmReportView As frmReportView  'cambiar y abajo el report
                objfrmReportView = New frmReportView
                objfrmReportView.Tittle = Me.Tittle
                objfrmReportView.Source = rptReport
                objfrmReportView.Show()
                objfrmReportView = Nothing

                dsOperation = Nothing

            Else

                MsgBox("Error al generar el reporte " & _
                        objDatabase.ErrorNumber.ToString & _
                        objDatabase.ErrorDescription)

            End If

            objDatabase = Nothing

        End Sub

        Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
            Dim oParam = New SqlClient.SqlParameter

            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)

        End Function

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
        Private Sub chkAllCities_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAllCities.CheckedChanged
            If chkAllCities.Checked Then
                Me.CmbCities.Enabled = False
                strCityIataCode = ""
                Call mListTravelAgencyBranches1()
                Call mListTravelAgencyBranches2()
            Else
                strCityIataCode = Me.CmbCities.SelectedValue
                Call mListTravelAgencyBranches1()
                Call mListTravelAgencyBranches2()
                Me.CmbCities.Enabled = True
            End If
        End Sub

    End Class

End Namespace

