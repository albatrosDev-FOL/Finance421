Imports CrystalDecisions.CrystalReports.Engine
Imports DB_Component_V2
Imports System.Windows.Forms
Imports BackOffice.Backoffice


Namespace Reports
    Public Class frmTransactionDailyReport
        Inherits IntegraMenuUserC.ucIntegraBase
        Public Event Desechar(ByVal TagID As Integer)
 

        Private frmPrim As frmMain
        Private objParameters As Collection
        Friend WithEvents GroupBox4 As System.Windows.Forms.GroupBox
        Friend WithEvents cboUsuario As System.Windows.Forms.ComboBox
        Friend WithEvents lblDescription As System.Windows.Forms.Label
        Friend WithEvents chkTodos As System.Windows.Forms.CheckBox
        Private strServidor As String = ""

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
        Friend WithEvents lblFrom As System.Windows.Forms.Label
        Friend WithEvents dtFromDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents dtEvenDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents lblEven As System.Windows.Forms.Label
        Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents cmdAcept As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cboListTravelAgencyBranchs As System.Windows.Forms.ComboBox
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents optSummarized As System.Windows.Forms.RadioButton
        Friend WithEvents optDetailed As System.Windows.Forms.RadioButton
        Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmTransactionDailyReport))
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.dtEvenDate = New System.Windows.Forms.DateTimePicker()
            Me.lblEven = New IntegraMenuUserC.uscLabel()
            Me.dtFromDate = New System.Windows.Forms.DateTimePicker()
            Me.lblFrom = New IntegraMenuUserC.uscLabel()
            Me.GroupBox2 = New System.Windows.Forms.GroupBox()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.cboListTravelAgencyBranchs = New System.Windows.Forms.ComboBox()
            Me.cmdAcept = New IntegraMenuUserC.uscIntegraBoton(true)
            Me.optSummarized = New System.Windows.Forms.RadioButton()
            Me.optDetailed = New System.Windows.Forms.RadioButton()
            Me.GroupBox3 = New System.Windows.Forms.GroupBox()
            Me.GroupBox4 = New System.Windows.Forms.GroupBox()
            Me.chkTodos = New System.Windows.Forms.CheckBox()
            Me.cboUsuario = New System.Windows.Forms.ComboBox()
            Me.lblDescription = New IntegraMenuUserC.uscLabel()
            Me.GroupBox1.SuspendLayout()
            Me.GroupBox2.SuspendLayout()
            Me.GroupBox3.SuspendLayout()
            Me.GroupBox4.SuspendLayout()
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
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.optSummarized)
            Me.GroupBox1.Controls.Add(Me.dtEvenDate)
            Me.GroupBox1.Controls.Add(Me.optDetailed)
            Me.GroupBox1.Controls.Add(Me.lblEven)
            Me.GroupBox1.Controls.Add(Me.dtFromDate)
            Me.GroupBox1.Controls.Add(Me.lblFrom)
            Me.GroupBox1.Location = New System.Drawing.Point(3, 57)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(386, 80)
            Me.GroupBox1.TabIndex = 0
            Me.GroupBox1.TabStop = False
            '
            'dtEvenDate
            '
            Me.dtEvenDate.CustomFormat = "dd/MM/yyyy"
            Me.dtEvenDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtEvenDate.Location = New System.Drawing.Point(128, 52)
            Me.dtEvenDate.Name = "dtEvenDate"
            Me.dtEvenDate.Size = New System.Drawing.Size(105, 20)
            Me.dtEvenDate.TabIndex = 3
            Me.dtEvenDate.Value = New Date(2004, 4, 29, 0, 0, 0, 0)
            '
            'lblEven
            '
            Me.lblEven.AutoSize = True
            Me.lblEven.Location = New System.Drawing.Point(17, 52)
            Me.lblEven.Name = "lblEven"
            Me.lblEven.Size = New System.Drawing.Size(35, 13)
            Me.lblEven.TabIndex = 2
            Me.lblEven.Text = "Hasta"
            '
            'dtFromDate
            '
            Me.dtFromDate.CustomFormat = "dd/MM/yyyy"
            Me.dtFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtFromDate.Location = New System.Drawing.Point(128, 20)
            Me.dtFromDate.Name = "dtFromDate"
            Me.dtFromDate.Size = New System.Drawing.Size(105, 20)
            Me.dtFromDate.TabIndex = 1
            Me.dtFromDate.Value = New Date(2004, 4, 15, 0, 0, 0, 0)
            '
            'lblFrom
            '
            Me.lblFrom.AutoSize = True
            Me.lblFrom.Location = New System.Drawing.Point(17, 20)
            Me.lblFrom.Name = "lblFrom"
            Me.lblFrom.Size = New System.Drawing.Size(105, 13)
            Me.lblFrom.TabIndex = 0
            Me.lblFrom.Text = "Incluir Ventas Desde"
            '
            'GroupBox2
            '
            Me.GroupBox2.Controls.Add(Me.Label1)
            Me.GroupBox2.Controls.Add(Me.cboListTravelAgencyBranchs)
            Me.GroupBox2.Location = New System.Drawing.Point(3, 138)
            Me.GroupBox2.Name = "GroupBox2"
            Me.GroupBox2.Size = New System.Drawing.Size(386, 56)
            Me.GroupBox2.TabIndex = 1
            Me.GroupBox2.TabStop = False
            '
            'Label1
            '
            Me.Label1.AutoSize = True
            Me.Label1.Location = New System.Drawing.Point(17, 24)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(59, 13)
            Me.Label1.TabIndex = 13
            Me.Label1.Text = "Sucursales"
            '
            'cboListTravelAgencyBranchs
            '
            Me.cboListTravelAgencyBranchs.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.cboListTravelAgencyBranchs.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboListTravelAgencyBranchs.DropDownWidth = 500
            Me.cboListTravelAgencyBranchs.Enabled = False
            Me.cboListTravelAgencyBranchs.Location = New System.Drawing.Point(81, 21)
            Me.cboListTravelAgencyBranchs.Name = "cboListTravelAgencyBranchs"
            Me.cboListTravelAgencyBranchs.Size = New System.Drawing.Size(293, 21)
            Me.cboListTravelAgencyBranchs.TabIndex = 12
            '
            'cmdAcept
            '
            Me.cmdAcept.Location = New System.Drawing.Point(302, 282)
            Me.cmdAcept.Name = "cmdAcept"
            Me.cmdAcept.Size = New System.Drawing.Size(75, 23)
            Me.cmdAcept.TabIndex = 2
            Me.cmdAcept.Text = "Aceptar"
            '
            'optSummarized
            '
            Me.optSummarized.Location = New System.Drawing.Point(256, 48)
            Me.optSummarized.Name = "optSummarized"
            Me.optSummarized.Size = New System.Drawing.Size(80, 24)
            Me.optSummarized.TabIndex = 1
            Me.optSummarized.Text = "Resumido"
            '
            'optDetailed
            '
            Me.optDetailed.Checked = True
            Me.optDetailed.Location = New System.Drawing.Point(256, 19)
            Me.optDetailed.Name = "optDetailed"
            Me.optDetailed.Size = New System.Drawing.Size(72, 24)
            Me.optDetailed.TabIndex = 0
            Me.optDetailed.TabStop = True
            Me.optDetailed.Text = "Detallado"
            '
            'GroupBox3
            '
            Me.GroupBox3.Controls.Add(Me.optSummarized)
            Me.GroupBox3.Controls.Add(Me.optDetailed)
            Me.GroupBox3.Location = New System.Drawing.Point(315, 87)
            Me.GroupBox3.Name = "GroupBox3"
            Me.GroupBox3.Size = New System.Drawing.Size(112, 72)
            Me.GroupBox3.TabIndex = 4
            Me.GroupBox3.TabStop = False
            Me.GroupBox3.Visible = False
            '
            'GroupBox4
            '
            Me.GroupBox4.Controls.Add(Me.chkTodos)
            Me.GroupBox4.Controls.Add(Me.cboUsuario)
            Me.GroupBox4.Controls.Add(Me.lblDescription)
            Me.GroupBox4.Location = New System.Drawing.Point(3, 195)
            Me.GroupBox4.Name = "GroupBox4"
            Me.GroupBox4.Size = New System.Drawing.Size(385, 68)
            Me.GroupBox4.TabIndex = 5
            Me.GroupBox4.TabStop = False
            '
            'chkTodos
            '
            Me.chkTodos.AutoSize = True
            Me.chkTodos.Location = New System.Drawing.Point(318, 46)
            Me.chkTodos.Name = "chkTodos"
            Me.chkTodos.Size = New System.Drawing.Size(56, 17)
            Me.chkTodos.TabIndex = 16
            Me.chkTodos.Text = "Todos"
            Me.chkTodos.UseVisualStyleBackColor = True
            '
            'cboUsuario
            '
            Me.cboUsuario.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboUsuario.DropDownWidth = 500
            Me.cboUsuario.Location = New System.Drawing.Point(81, 19)
            Me.cboUsuario.Name = "cboUsuario"
            Me.cboUsuario.Size = New System.Drawing.Size(293, 21)
            Me.cboUsuario.TabIndex = 15
            '
            'lblDescription
            '
            Me.lblDescription.AutoSize = True
            Me.lblDescription.Location = New System.Drawing.Point(16, 23)
            Me.lblDescription.Name = "lblDescription"
            Me.lblDescription.Size = New System.Drawing.Size(46, 13)
            Me.lblDescription.TabIndex = 14
            Me.lblDescription.Text = "Usuario:"
            '
            'frmTransactionDailyReport
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.GroupBox4)
            Me.Controls.Add(Me.GroupBox3)
            Me.Controls.Add(Me.cmdAcept)
            Me.Controls.Add(Me.GroupBox2)
            Me.Controls.Add(Me.GroupBox1)
            Me.Name = "frmTransactionDailyReport"
            Me.Size = New System.Drawing.Size(392, 308)
            Me.Controls.SetChildIndex(Me.GroupBox1, 0)
            Me.Controls.SetChildIndex(Me.GroupBox2, 0)
            Me.Controls.SetChildIndex(Me.cmdAcept, 0)
            Me.Controls.SetChildIndex(Me.GroupBox4, 0)
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            Me.GroupBox2.ResumeLayout(False)
            Me.GroupBox2.PerformLayout()
            Me.GroupBox3.ResumeLayout(False)
            Me.GroupBox4.ResumeLayout(False)
            Me.GroupBox4.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

#End Region

        Private Sub frmTransactionDailyReport_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

            'frmPrim = Me.ParentForm

            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)

            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)

            Call gTlbSaveToolBarState(Me.Name)

            Call mLoadTravelAgencyBranches()

            Me.dtFromDate.Value = Now
            Me.dtEvenDate.Value = Now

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


            RemoveHandler cboListTravelAgencyBranchs.SelectedIndexChanged, AddressOf cboListTravelAgencyBranchs_SelectedIndexChanged
            Me.cboListTravelAgencyBranchs.DataSource = dtDataTable
            Me.cboListTravelAgencyBranchs.DisplayMember = "Name"
            Me.cboListTravelAgencyBranchs.ValueMember = "ID"
            AddHandler cboListTravelAgencyBranchs.SelectedIndexChanged, AddressOf cboListTravelAgencyBranchs_SelectedIndexChanged

            Call ListUsuario("%", 0)

        End Sub

        Function ListUsuario(Optional ByVal strName As String = "%", Optional ByVal intSucursal As Integer = 0)

            Dim objDatabase As DataBaseCompV2.clsDbOperation
            Dim dsUsuario As New DataSet


            objDatabase = New DataBaseCompV2.clsDbOperation
            objParameters = New Collection

            AddParameter("@strUsuario", DbType.String, strName, ParameterDirection.Input)
            AddParameter("@intTravelAgyBranchId", DbType.Int32, intSucursal, ParameterDirection.Input)

            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.SPName = "sp_ListUsuarioMAC"
            If objDatabase.ExecuteSP(objParameters) = True Then

                dsUsuario = objDatabase.Dataset

                ' RemoveHandler cboUsuario.SelectedIndexChanged, AddressOf cboUsuario_SelectedIndexChanged
                Me.cboUsuario.DataSource = Nothing
                Me.cboUsuario.Items.Clear()
                Me.cboUsuario.DataSource = dsUsuario.Tables(0)
                Me.cboUsuario.ValueMember = "CodeUser"
                Me.cboUsuario.DisplayMember = "nombre"
                'AddHandler cboUsuario.SelectedIndexChanged, AddressOf cboUsuario_SelectedIndexChanged

            End If

            objDatabase = Nothing

        End Function

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub

        

        Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
            Dim oParam = New SqlClient.SqlParameter

            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)

        End Function

        Private Sub cmdAcept_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAcept.Click


            Dim strErrorMessage As String, intUser As Integer

            If dtEvenDate.Value.Date < dtFromDate.Value.Date Then
                strErrorMessage = IIf(strErrorMessage = String.Empty, String.Empty, strErrorMessage & vbCr & vbLf) & "- Rango de fechas inválido: La fecha de inicio no puede ser posterior a la fecha final"
            End If

            If strErrorMessage <> String.Empty Then
                MessageBox.Show("Debe corregir la(s) siguientes inconsistencia(s) para ejecutar el reporte: " & vbCr & vbLf & strErrorMessage, "Reporte Comprobante Informe Diario", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Me.dtEvenDate.Focus()
                Exit Sub
            End If

            If Me.chkTodos.Checked Then
                intUser = 0
            Else
                intUser = Me.cboUsuario.SelectedValue
            End If

            Dim dsNational As DataSet
            Dim objDatabase As New DataBaseCompV2.clsDbOperation

            'Obtener el nombre del computador
            Dim NomComputer As String
            NomComputer = SystemInformation.ComputerName

            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.SPName = "sp_TransactionDailyReport"

            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            objParameters = New Collection

            AddParameter("@intTravelAgencyID", DbType.Int32, gintTravelAgencyID, ParameterDirection.Input)
            AddParameter("@intTravelAgencyBranchID", DbType.Int32, Me.cboListTravelAgencyBranchs.SelectedValue, ParameterDirection.Input)
            AddParameter("@datInitialDate", DbType.DateTime, Me.dtFromDate.Value, ParameterDirection.Input)
            AddParameter("@datFinalDate", DbType.DateTime, Me.dtEvenDate.Value, ParameterDirection.Input)
            AddParameter("@strServer", DbType.String, "45454                          ", ParameterDirection.InputOutput)
            AddParameter("@intUser", DbType.Int32, intUser, ParameterDirection.Input)

            If objDatabase.ExecuteSP(objParameters) Then

                Dim strReporte As String
                'strReporte = "\Reports\Sales\TransactionDailyReportResumen.rpt"

                dsNational = objDatabase.Dataset
                strServidor = objParameters.Item(5).value

                ''''
                Dim strReporte7 As String
                strReporte7 = "\Reports\Sales\rptTransactionDailyReport.rpt"

                Dim rptReport7 As New Integra_Report.Integra_report.ReportDocument
                Dim tbCurrent7 As CrystalDecisions.CrystalReports.Engine.Table

                rptReport7.Load(Application.StartupPath & strReporte7)
                rptReport7.SetParameterValue("strServidor", strServidor)
                rptReport7.SetParameterValue("datInitialDate", Me.dtFromDate.Value)
                rptReport7.SetParameterValue("datFinalDate", Me.dtEvenDate.Value)

                tbCurrent7 = rptReport7.Database.Tables(0)
                'tbCurrent7.SetDataSource(dsNational.Tables(5))
                tbCurrent7.SetDataSource(dsNational.Tables(0))

                Dim objfrmReportView1 As frmReportView
                objfrmReportView1 = New frmReportView
                objfrmReportView1.MdiParent = frmPrim
                objfrmReportView1.Source = rptReport7
                objfrmReportView1.Show()
                objfrmReportView1 = Nothing

                '''''


                'Dim rptReport As New Integra_Report.Integra_report.ReportDocument
                'Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table

                'rptReport.Load(Application.StartupPath & strReporte)
                'rptReport.SetParameterValue("strServidor", strServidor)

                'Dim rptReport1  As New Integra_Report.Integra_report.ReportDocument
                'Dim tbCurrent1 As CrystalDecisions.CrystalReports.Engine.Table
                'Dim rptReport2  As New Integra_Report.Integra_report.ReportDocument
                'Dim tbCurrent2 As CrystalDecisions.CrystalReports.Engine.Table
                'Dim rptReport3  As New Integra_Report.Integra_report.ReportDocument
                'Dim tbCurrent3 As CrystalDecisions.CrystalReports.Engine.Table
                'Dim rptReport4  As New Integra_Report.Integra_report.ReportDocument
                'Dim tbCurrent4 As CrystalDecisions.CrystalReports.Engine.Table
                'Dim rptReport5  As New Integra_Report.Integra_report.ReportDocument
                'Dim tbCurrent5 As CrystalDecisions.CrystalReports.Engine.Table

                'tbCurrent = rptReport.Database.Tables(0)
                'tbCurrent.SetDataSource(dsNational.Tables(0))
                'rptReport1 = rptReport.OpenSubreport("TipoDocumento")
                'tbCurrent1 = rptReport1.Database.Tables(0)
                'tbCurrent1.SetDataSource(dsNational.Tables(1))

                'rptReport2 = rptReport.OpenSubreport("MediosPago")
                'tbCurrent2 = rptReport2.Database.Tables(0)
                'tbCurrent2.SetDataSource(dsNational.Tables(2))

                'rptReport3 = rptReport.OpenSubreport("ModosPago1")
                'tbCurrent3 = rptReport3.Database.Tables(0)
                'tbCurrent3.SetDataSource(dsNational.Tables(3))

                'rptReport4 = rptReport.OpenSubreport("Gravado1")
                'tbCurrent4 = rptReport4.Database.Tables(0)
                'tbCurrent4.SetDataSource(dsNational.Tables(4))

                'rptReport5 = rptReport.OpenSubreport("Estacion")
                'tbCurrent5 = rptReport5.Database.Tables(0)
                'tbCurrent5.SetDataSource(dsNational.Tables(6))

                'Dim objfrmReportView As frmReportView
                'objfrmReportView = New frmReportView
                'objfrmReportView.Tittle = me.tittle
                'objfrmReportView.Source = rptReport
                'objfrmReportView.Show()
                'objfrmReportView = Nothing

            Else
                MsgBox("Error al generar el reporte " + objDatabase.ErrorNumber.ToString + _
                    objDatabase.ErrorDescription)
            End If

        End Sub

        'Private Sub frmTransactionDailyReport_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        '    Call gTlbRestoreToolBarState(Me.Name)
        'End Sub

        'Private Sub frmTransactionDailyReport_Deactivate(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Deactivate
        '    Call gTlbActivateNavigation()
        '    Call gTlbActivatedEdition()
        'End Sub

        Private Sub cboListTravelAgencyBranchs_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles cboListTravelAgencyBranchs.SelectedIndexChanged

            Me.ListUsuario("%", Me.cboListTravelAgencyBranchs.SelectedValue)

        End Sub

        Private Sub chkTodos_CheckedChanged(sender As Object, e As System.EventArgs) Handles chkTodos.CheckedChanged

            If Me.chkTodos.Checked = True Then
                Me.cboUsuario.Enabled = False
            Else
                Me.cboUsuario.Enabled = True
            End If

        End Sub


    End Class
End Namespace

