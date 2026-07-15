Imports CrystalDecisions.CrystalReports.Engine
Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.IO

Namespace Reports

    Public Class frmCountableBudgetR
        Inherits IntegraMenuUserC.ucIntegraBase
        Public Event Desechar(ByVal TagID As Integer)

        Private frmPrim As frmMain
        Private objParameters As Collection
        Private objAccount As Accounts.clsAccounts
        Friend WithEvents chkNIIF As System.Windows.Forms.CheckBox
        Private mintAccountID As Integer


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
        Friend WithEvents lblFinal As System.Windows.Forms.Label
        Friend WithEvents lblInitial As System.Windows.Forms.Label
        Friend WithEvents dtpInitialDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents dtpFinalDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents cmdAccept As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents grbRangeThird As System.Windows.Forms.GroupBox
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents grbSucursal As System.Windows.Forms.GroupBox
        Friend WithEvents chkAllCostCenters As System.Windows.Forms.CheckBox
        Friend WithEvents cboCostCenter As System.Windows.Forms.ComboBox
        Friend WithEvents chkAllAccounts As System.Windows.Forms.CheckBox
        Friend WithEvents txtAccountName As System.Windows.Forms.TextBox
        Friend WithEvents cmdSelectAccount As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents optDetail As System.Windows.Forms.RadioButton
        Friend WithEvents optResume As System.Windows.Forms.RadioButton
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmCountableBudgetR))
            Me.grbPeriod = New System.Windows.Forms.GroupBox()
            Me.lblInitial = New IntegraMenuUserC.uscLabel()
            Me.lblFinal = New IntegraMenuUserC.uscLabel()
            Me.dtpFinalDate = New System.Windows.Forms.DateTimePicker()
            Me.dtpInitialDate = New System.Windows.Forms.DateTimePicker()
            Me.cmdAccept = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.grbRangeThird = New System.Windows.Forms.GroupBox()
            Me.chkAllCostCenters = New System.Windows.Forms.CheckBox()
            Me.cboCostCenter = New System.Windows.Forms.ComboBox()
            Me.chkAllAccounts = New System.Windows.Forms.CheckBox()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.grbSucursal = New System.Windows.Forms.GroupBox()
            Me.txtAccountName = New System.Windows.Forms.TextBox()
            Me.cmdSelectAccount = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.optResume = New System.Windows.Forms.RadioButton()
            Me.optDetail = New System.Windows.Forms.RadioButton()
            Me.chkNIIF = New System.Windows.Forms.CheckBox()
            Me.grbPeriod.SuspendLayout()
            Me.grbRangeThird.SuspendLayout()
            Me.grbSucursal.SuspendLayout()
            Me.GroupBox1.SuspendLayout()
            Me.SuspendLayout()
            '
            'imageList1
            '
            'Me.imageList1.ImageStream = CType(resources.GetObject("imageList1.ImageStream"), System.Windows.Forms.ImageListStreamer)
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
            'grbPeriod
            '
            Me.grbPeriod.Controls.Add(Me.lblInitial)
            Me.grbPeriod.Controls.Add(Me.lblFinal)
            Me.grbPeriod.Controls.Add(Me.dtpFinalDate)
            Me.grbPeriod.Controls.Add(Me.dtpInitialDate)
            Me.grbPeriod.Location = New System.Drawing.Point(4, 113)
            Me.grbPeriod.Name = "grbPeriod"
            Me.grbPeriod.Size = New System.Drawing.Size(192, 85)
            Me.grbPeriod.TabIndex = 3
            Me.grbPeriod.TabStop = False
            Me.grbPeriod.Text = "Período"
            '
            'lblInitial
            '
            Me.lblInitial.Location = New System.Drawing.Point(24, 29)
            Me.lblInitial.Name = "lblInitial"
            Me.lblInitial.Size = New System.Drawing.Size(40, 23)
            Me.lblInitial.TabIndex = 4
            Me.lblInitial.Text = "Desde"
            '
            'lblFinal
            '
            Me.lblFinal.Location = New System.Drawing.Point(24, 56)
            Me.lblFinal.Name = "lblFinal"
            Me.lblFinal.Size = New System.Drawing.Size(48, 23)
            Me.lblFinal.TabIndex = 3
            Me.lblFinal.Text = "Hasta"
            '
            'dtpFinalDate
            '
            Me.dtpFinalDate.CustomFormat = "MM/yyyy"
            Me.dtpFinalDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpFinalDate.Location = New System.Drawing.Point(80, 50)
            Me.dtpFinalDate.Name = "dtpFinalDate"
            Me.dtpFinalDate.Size = New System.Drawing.Size(88, 20)
            Me.dtpFinalDate.TabIndex = 5
            '
            'dtpInitialDate
            '
            Me.dtpInitialDate.CustomFormat = "MM/yyyy"
            Me.dtpInitialDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpInitialDate.Location = New System.Drawing.Point(80, 24)
            Me.dtpInitialDate.Name = "dtpInitialDate"
            Me.dtpInitialDate.Size = New System.Drawing.Size(88, 20)
            Me.dtpInitialDate.TabIndex = 4
            '
            'cmdAccept
            '
            Me.cmdAccept.Location = New System.Drawing.Point(360, 274)
            Me.cmdAccept.Name = "cmdAccept"
            Me.cmdAccept.Size = New System.Drawing.Size(80, 24)
            Me.cmdAccept.TabIndex = 11
            Me.cmdAccept.Text = "Aceptar"
            '
            'grbRangeThird
            '
            Me.grbRangeThird.Controls.Add(Me.chkAllCostCenters)
            Me.grbRangeThird.Controls.Add(Me.cboCostCenter)
            Me.grbRangeThird.Location = New System.Drawing.Point(202, 113)
            Me.grbRangeThird.Name = "grbRangeThird"
            Me.grbRangeThird.Size = New System.Drawing.Size(242, 85)
            Me.grbRangeThird.TabIndex = 6
            Me.grbRangeThird.TabStop = False
            Me.grbRangeThird.Text = "Seleccion de Centro de Costo"
            '
            'chkAllCostCenters
            '
            Me.chkAllCostCenters.Checked = True
            Me.chkAllCostCenters.CheckState = System.Windows.Forms.CheckState.Checked
            Me.chkAllCostCenters.Location = New System.Drawing.Point(16, 24)
            Me.chkAllCostCenters.Name = "chkAllCostCenters"
            Me.chkAllCostCenters.Size = New System.Drawing.Size(64, 16)
            Me.chkAllCostCenters.TabIndex = 7
            Me.chkAllCostCenters.Text = "Todos "
            '
            'cboCostCenter
            '
            Me.cboCostCenter.Enabled = False
            Me.cboCostCenter.Location = New System.Drawing.Point(16, 49)
            Me.cboCostCenter.Name = "cboCostCenter"
            Me.cboCostCenter.Size = New System.Drawing.Size(200, 21)
            Me.cboCostCenter.TabIndex = 0
            '
            'chkAllAccounts
            '
            Me.chkAllAccounts.Checked = True
            Me.chkAllAccounts.CheckState = System.Windows.Forms.CheckState.Checked
            Me.chkAllAccounts.Location = New System.Drawing.Point(370, 22)
            Me.chkAllAccounts.Name = "chkAllAccounts"
            Me.chkAllAccounts.Size = New System.Drawing.Size(64, 24)
            Me.chkAllAccounts.TabIndex = 5
            Me.chkAllAccounts.Text = "Todas"
            '
            'Label1
            '
            Me.Label1.Location = New System.Drawing.Point(26, 27)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(48, 23)
            Me.Label1.TabIndex = 4
            Me.Label1.Text = "Cuenta"
            '
            'grbSucursal
            '
            Me.grbSucursal.Controls.Add(Me.txtAccountName)
            Me.grbSucursal.Controls.Add(Me.cmdSelectAccount)
            Me.grbSucursal.Controls.Add(Me.chkAllAccounts)
            Me.grbSucursal.Controls.Add(Me.Label1)
            Me.grbSucursal.Location = New System.Drawing.Point(4, 58)
            Me.grbSucursal.Name = "grbSucursal"
            Me.grbSucursal.Size = New System.Drawing.Size(440, 54)
            Me.grbSucursal.TabIndex = 0
            Me.grbSucursal.TabStop = False
            Me.grbSucursal.Text = "Cuentas"
            '
            'txtAccountName
            '
            Me.txtAccountName.Location = New System.Drawing.Point(80, 24)
            Me.txtAccountName.Name = "txtAccountName"
            Me.txtAccountName.Size = New System.Drawing.Size(248, 20)
            Me.txtAccountName.TabIndex = 11
            '
            'cmdSelectAccount
            '
            Me.cmdSelectAccount.Enabled = False
            Me.cmdSelectAccount.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdSelectAccount.Location = New System.Drawing.Point(334, 24)
            Me.cmdSelectAccount.Name = "cmdSelectAccount"
            Me.cmdSelectAccount.Size = New System.Drawing.Size(28, 20)
            Me.cmdSelectAccount.TabIndex = 12
            Me.cmdSelectAccount.Text = "..."
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.optResume)
            Me.GroupBox1.Controls.Add(Me.optDetail)
            Me.GroupBox1.Location = New System.Drawing.Point(4, 204)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(440, 54)
            Me.GroupBox1.TabIndex = 12
            Me.GroupBox1.TabStop = False
            Me.GroupBox1.Text = "Tipo de Reporte"
            '
            'optResume
            '
            Me.optResume.Location = New System.Drawing.Point(214, 19)
            Me.optResume.Name = "optResume"
            Me.optResume.Size = New System.Drawing.Size(104, 24)
            Me.optResume.TabIndex = 1
            Me.optResume.Text = "Resumido"
            '
            'optDetail
            '
            Me.optDetail.Checked = True
            Me.optDetail.Location = New System.Drawing.Point(29, 19)
            Me.optDetail.Name = "optDetail"
            Me.optDetail.Size = New System.Drawing.Size(104, 24)
            Me.optDetail.TabIndex = 0
            Me.optDetail.TabStop = True
            Me.optDetail.Text = "Detallado"
            '
            'chkNIIF
            '
            Me.chkNIIF.Location = New System.Drawing.Point(31, 264)
            Me.chkNIIF.Name = "chkNIIF"
            Me.chkNIIF.Size = New System.Drawing.Size(165, 24)
            Me.chkNIIF.TabIndex = 22
            Me.chkNIIF.Text = "Incluir Comprobante de NIIF"
            '
            'frmCountableBudgetR
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.chkNIIF)
            Me.Controls.Add(Me.GroupBox1)
            Me.Controls.Add(Me.grbSucursal)
            Me.Controls.Add(Me.grbRangeThird)
            Me.Controls.Add(Me.cmdAccept)
            Me.Controls.Add(Me.grbPeriod)
            Me.Name = "frmCountableBudgetR"
            Me.Size = New System.Drawing.Size(448, 305)
            Me.Controls.SetChildIndex(Me.grbPeriod, 0)
            Me.Controls.SetChildIndex(Me.cmdAccept, 0)
            Me.Controls.SetChildIndex(Me.grbRangeThird, 0)
            Me.Controls.SetChildIndex(Me.grbSucursal, 0)
            Me.Controls.SetChildIndex(Me.GroupBox1, 0)
            Me.Controls.SetChildIndex(Me.chkNIIF, 0)
            Me.grbPeriod.ResumeLayout(False)
            Me.grbRangeThird.ResumeLayout(False)
            Me.grbSucursal.ResumeLayout(False)
            Me.grbSucursal.PerformLayout()
            Me.GroupBox1.ResumeLayout(False)
            Me.ResumeLayout(False)

        End Sub

#End Region

        Private Sub frmSalesBudgetR_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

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

            Call LoadCostCenters()
        End Sub

        Public Sub LoadCostCenters()
            Dim objCostCenters As New CostCenters.clsCostCenters
            Dim dsCostCenter As New DataSet

            objCostCenters.UdlFileName = gstrBackOfficeUDLName
            objCostCenters.TravelAgencyID = gintTravelAgencyID
            objCostCenters.Code = ""
            objCostCenters.Name = ""
            dsCostCenter = objCostCenters.List

            If Not IsNothing(dsCostCenter) Then
                cboCostCenter.DataSource = dsCostCenter.Tables(0)
                cboCostCenter.ValueMember = "ID"
                cboCostCenter.DisplayMember = "Name"
            End If

            objCostCenters = Nothing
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
            Dim intCostCenter As Integer

            If Me.chkAllCostCenters.Checked Then
                intCostCenter = 0
            Else
                intCostCenter = Me.cboCostCenter.SelectedValue
            End If

            Dim intAccountID As Integer
            If Me.chkAllAccounts.Checked Then
                intAccountID = 0
            Else
                intAccountID = mintAccountID
            End If

            'Dim rptReport As New Integra_Report.Integra_report.ReportDocument
            'Dim oCrParam As New CrystalDecisions.Shared.ParameterField
            'Dim objfrmReportView As frmReportView
            'objDatabase.SPName = "sp_ReportCountableBudget"

            'objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            'objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            'objParameters = New Collection

            'AddParameter("@intTravelAgencyID", DbType.Int32, gintTravelAgencyID, ParameterDirection.Input)
            'AddParameter("@intAccountID", DbType.Int32, intAccountID, ParameterDirection.Input)
            'AddParameter("@intCostCenterID", DbType.Int32, intCostCenter, ParameterDirection.Input)
            'AddParameter("@intYear1", DbType.Int32, dtpInitialDate.Value.Year, ParameterDirection.Input)
            'AddParameter("@intYear2", DbType.Int32, dtpFinalDate.Value.Year, ParameterDirection.Input)
            'AddParameter("@intMes1", DbType.Int32, dtpInitialDate.Value.Month, ParameterDirection.Input)
            'AddParameter("@intMes2", DbType.Int32, dtpFinalDate.Value.Month, ParameterDirection.Input)
            'Try

            '  If objDatabase.ExecuteSP(objParameters) Then
            '    dsInforme = objDatabase.Dataset

            '    If optDetail.Checked = True Then
            '      rptReport.Load(Application.StartupPath & "\Reports\Countable\rptCountableBudget.rpt")
            '    ElseIf optResume.Checked = True Then
            '      rptReport.Load(Application.StartupPath & "\Reports\Countable\rptResumeCountableBudget.rpt")
            '    End If

            '    tbCurrent = rptReport.Database.Tables(0)
            '    tbCurrent.SetDataSource(dsInforme.Tables(0))

            '    objfrmReportView = New frmReportView
            '    objfrmReportView.MdiParent = Me.MdiParent
            '    objfrmReportView.Source = rptReport
            '    objfrmReportView.Show()
            '    objfrmReportView = Nothing

            '    dsInforme = Nothing
            '  Else
            '    MsgBox("Error al generar el reporte " & _
            '               objDatabase.ErrorNumber.ToString & _
            '               objDatabase.ErrorDescription)
            '  End If

            'Catch ex As Exception
            '  MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            'End Try

            Dim dsCountableBudget As DataSet
            Dim objDatabase As New DataBaseCompV2.clsDbOperation

            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.SPName = "sp_ReportCountableBudget"

            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            objParameters = New Collection

            AddParameter("@intTravelAgencyID", DbType.Int32, gintTravelAgencyID, ParameterDirection.Input)
            AddParameter("@intAccountID", DbType.Int32, intAccountID, ParameterDirection.Input)
            AddParameter("@intCostCenterID", DbType.Int32, intCostCenter, ParameterDirection.Input)
            AddParameter("@intYear1", DbType.Int32, dtpInitialDate.Value.Year, ParameterDirection.Input)
            AddParameter("@intYear2", DbType.Int32, dtpFinalDate.Value.Year, ParameterDirection.Input)
            AddParameter("@intMes1", DbType.Int32, dtpInitialDate.Value.Month, ParameterDirection.Input)
            AddParameter("@intMes2", DbType.Int32, dtpFinalDate.Value.Month, ParameterDirection.Input)
            AddParameter("@blnNIIF", DbType.Boolean, Me.chkNIIF.Checked, ParameterDirection.Input)

            Try

                If objDatabase.ExecuteSP(objParameters) Then
                    dsCountableBudget = objDatabase.Dataset

                    Dim rptReport As New Integra_Report.Integra_report.ReportDocument
                    Dim rptReport1 As New Integra_Report.Integra_report.ReportDocument
                    Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table
                    Dim tbCurrent1 As CrystalDecisions.CrystalReports.Engine.Table

                    If optDetail.Checked = True Then
                        rptReport.Load(Directory.GetCurrentDirectory().ToString() &
                                       "\Reports\Countable\rptCountableBudget.rpt")
                    ElseIf optResume.Checked = True Then
                        rptReport.Load(Directory.GetCurrentDirectory().ToString() &
                                       "\Reports\Countable\rptResumeCountableBudget.rpt")
                    End If

                    rptReport.SetParameterValue("@Agency", gstrtravelAgencyName)
                    rptReport.SetParameterValue("@FechaInit", Me.dtpInitialDate.Value)
                    rptReport.SetParameterValue("@FechaEnd", Me.dtpFinalDate.Value)
                    rptReport.SetParameterValue("IncCompNiif", chkNIIF.Checked)

                    tbCurrent = rptReport.Database.Tables(0)
                    tbCurrent.SetDataSource(dsCountableBudget.Tables(0))


                    Dim objfrmReportView As frmReportView
                    objfrmReportView = New frmReportView
                    objfrmReportView.Tittle = Me.Tittle
                    objfrmReportView.Source = rptReport
                    objfrmReportView.Show()
                    objfrmReportView = Nothing

                End If

            Catch ex As Exception
                MessageBox.Show(ex.Message, "Finance", MessageBoxButtons.OK)
            End Try
            'PrintPaymentsSupport()

        End Sub

        Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
            Dim oParam = New SqlClient.SqlParameter

            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)

        End Function

        Private Sub btnfind_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
            Dim objAccountSearch As New frmAccountsSearch
            Dim objAccount As Accounts.clsAccounts

            objAccountSearch.ShowDialog()

            If objAccountSearch.OK = True Then
                objAccount = objAccountSearch.Account

                mintAccountID = objAccount.ID

                Me.txtAccountName.Text = objAccount.Name
            End If

            objAccount = Nothing
            objAccountSearch = Nothing
        End Sub

        Private Sub chkAllCostCenters_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAllCostCenters.CheckedChanged

            If chkAllCostCenters.Checked = True Then
                cboCostCenter.Enabled = False

            Else
                cboCostCenter.Enabled = True
            End If

        End Sub

        Private Sub chkAllAccounts_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkAllAccounts.CheckedChanged
            If chkAllAccounts.Checked = True Then
                txtAccountName.Text = ""
                txtAccountName.Enabled = False
                Me.cmdSelectAccount.Enabled = False

            Else
                txtAccountName.Text = ""
                txtAccountName.Enabled = True
                Me.cmdSelectAccount.Enabled = True
            End If
        End Sub

        Private Sub cmdSelectAccount_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSelectAccount.Click
            Dim objAccountSearch As New frmAccountsSearch
            Dim objAccount As Accounts.clsAccounts

            objAccountSearch.ShowDialog()

            If objAccountSearch.OK = True Then
                objAccount = objAccountSearch.Account

                mintAccountID = objAccount.ID

                Me.txtAccountName.Text = objAccount.Name
            End If

            objAccount = Nothing
            objAccountSearch = Nothing
        End Sub
    End Class

End Namespace