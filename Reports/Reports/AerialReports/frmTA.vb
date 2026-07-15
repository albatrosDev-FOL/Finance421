Imports CrystalDecisions.CrystalReports.Engine
Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.IO

Namespace Reports
    Public Class frmTA
        Inherits IntegraMenuUserC.ucIntegraBase
        Public Event Desechar(ByVal TagID As Integer)

        Private frmPrim As frmMain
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
        Friend WithEvents Label5 As System.Windows.Forms.Label
        Friend WithEvents grbtTransaction As System.Windows.Forms.GroupBox
        Friend WithEvents grbPeriod As System.Windows.Forms.GroupBox
        Friend WithEvents lblFinal As System.Windows.Forms.Label
        Friend WithEvents lblInitial As System.Windows.Forms.Label
        Friend WithEvents dtpInitialDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents dtpFinalDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents cmdAccept As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents grbOption As System.Windows.Forms.GroupBox
        Friend WithEvents GroupBox4 As System.Windows.Forms.GroupBox
        Friend WithEvents optAmbos As System.Windows.Forms.RadioButton
        Friend WithEvents optInternacional As System.Windows.Forms.RadioButton
        Friend WithEvents optNacional As System.Windows.Forms.RadioButton
        Friend WithEvents cboListTravelAgencyBranchs As System.Windows.Forms.ComboBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmTA))
        Me.grbtTransaction = New System.Windows.Forms.GroupBox()
        Me.grbOption = New System.Windows.Forms.GroupBox()
        Me.optAmbos = New System.Windows.Forms.RadioButton()
        Me.optInternacional = New System.Windows.Forms.RadioButton()
        Me.optNacional = New System.Windows.Forms.RadioButton()
        Me.GroupBox4 = New System.Windows.Forms.GroupBox()
        Me.cboListTravelAgencyBranchs = New System.Windows.Forms.ComboBox()
        Me.Label5 = New IntegraMenuUserC.uscLabel()
        Me.grbPeriod = New System.Windows.Forms.GroupBox()
        Me.lblInitial = New IntegraMenuUserC.uscLabel()
        Me.lblFinal = New IntegraMenuUserC.uscLabel()
        Me.dtpFinalDate = New System.Windows.Forms.DateTimePicker()
        Me.dtpInitialDate = New System.Windows.Forms.DateTimePicker()
        Me.cmdAccept = New IntegraMenuUserC.uscIntegraBoton()
        Me.grbtTransaction.SuspendLayout
        Me.grbOption.SuspendLayout
        Me.GroupBox4.SuspendLayout
        Me.grbPeriod.SuspendLayout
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
        'grbtTransaction
        '
        Me.grbtTransaction.Controls.Add(Me.grbOption)
        Me.grbtTransaction.Controls.Add(Me.GroupBox4)
        Me.grbtTransaction.Controls.Add(Me.grbPeriod)
        Me.grbtTransaction.Location = New System.Drawing.Point(4, 61)
        Me.grbtTransaction.Name = "grbtTransaction"
        Me.grbtTransaction.Size = New System.Drawing.Size(403, 183)
        Me.grbtTransaction.TabIndex = 1
        Me.grbtTransaction.TabStop = false
        Me.grbtTransaction.Text = "Selección de Criterios"
        '
        'grbOption
        '
        Me.grbOption.Controls.Add(Me.optAmbos)
        Me.grbOption.Controls.Add(Me.optInternacional)
        Me.grbOption.Controls.Add(Me.optNacional)
        Me.grbOption.Location = New System.Drawing.Point(6, 122)
        Me.grbOption.Name = "grbOption"
        Me.grbOption.Size = New System.Drawing.Size(392, 56)
        Me.grbOption.TabIndex = 10
        Me.grbOption.TabStop = false
        Me.grbOption.Text = "Procesar"
        '
        'optAmbos
        '
        Me.optAmbos.AutoSize = true
        Me.optAmbos.Location = New System.Drawing.Point(246, 19)
        Me.optAmbos.Name = "optAmbos"
        Me.optAmbos.Size = New System.Drawing.Size(57, 17)
        Me.optAmbos.TabIndex = 10
        Me.optAmbos.Text = "Ambos"
        '
        'optInternacional
        '
        Me.optInternacional.AutoSize = true
        Me.optInternacional.Location = New System.Drawing.Point(122, 19)
        Me.optInternacional.Name = "optInternacional"
        Me.optInternacional.Size = New System.Drawing.Size(86, 17)
        Me.optInternacional.TabIndex = 9
        Me.optInternacional.Text = "Internacional"
        '
        'optNacional
        '
        Me.optNacional.AutoSize = true
        Me.optNacional.Checked = true
        Me.optNacional.Location = New System.Drawing.Point(23, 19)
        Me.optNacional.Name = "optNacional"
        Me.optNacional.Size = New System.Drawing.Size(67, 17)
        Me.optNacional.TabIndex = 8
        Me.optNacional.TabStop = true
        Me.optNacional.Text = "Nacional"
        '
        'GroupBox4
        '
        Me.GroupBox4.Controls.Add(Me.cboListTravelAgencyBranchs)
        Me.GroupBox4.Controls.Add(Me.Label5)
        Me.GroupBox4.Location = New System.Drawing.Point(6, 16)
        Me.GroupBox4.Name = "GroupBox4"
        Me.GroupBox4.Size = New System.Drawing.Size(392, 48)
        Me.GroupBox4.TabIndex = 14
        Me.GroupBox4.TabStop = false
        '
        'cboListTravelAgencyBranchs
        '
        Me.cboListTravelAgencyBranchs.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.cboListTravelAgencyBranchs.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboListTravelAgencyBranchs.Enabled = false
        Me.cboListTravelAgencyBranchs.Location = New System.Drawing.Point(95, 15)
        Me.cboListTravelAgencyBranchs.Name = "cboListTravelAgencyBranchs"
        Me.cboListTravelAgencyBranchs.Size = New System.Drawing.Size(291, 21)
        Me.cboListTravelAgencyBranchs.TabIndex = 13
        '
        'Label5
        '
        Me.Label5.AutoSize = true
        Me.Label5.Location = New System.Drawing.Point(20, 18)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(59, 13)
        Me.Label5.TabIndex = 2
        Me.Label5.Text = "Sucursales"
        '
        'grbPeriod
        '
        Me.grbPeriod.Controls.Add(Me.lblInitial)
        Me.grbPeriod.Controls.Add(Me.lblFinal)
        Me.grbPeriod.Controls.Add(Me.dtpFinalDate)
        Me.grbPeriod.Controls.Add(Me.dtpInitialDate)
        Me.grbPeriod.Location = New System.Drawing.Point(6, 65)
        Me.grbPeriod.Name = "grbPeriod"
        Me.grbPeriod.Size = New System.Drawing.Size(392, 56)
        Me.grbPeriod.TabIndex = 3
        Me.grbPeriod.TabStop = false
        Me.grbPeriod.Text = "Período de Ventas"
        '
        'lblInitial
        '
        Me.lblInitial.AutoSize = true
        Me.lblInitial.Location = New System.Drawing.Point(20, 24)
        Me.lblInitial.Name = "lblInitial"
        Me.lblInitial.Size = New System.Drawing.Size(38, 13)
        Me.lblInitial.TabIndex = 4
        Me.lblInitial.Text = "Desde"
        '
        'lblFinal
        '
        Me.lblFinal.AutoSize = true
        Me.lblFinal.Location = New System.Drawing.Point(200, 24)
        Me.lblFinal.Name = "lblFinal"
        Me.lblFinal.Size = New System.Drawing.Size(35, 13)
        Me.lblFinal.TabIndex = 3
        Me.lblFinal.Text = "Hasta"
        '
        'dtpFinalDate
        '
        Me.dtpFinalDate.CustomFormat = "dd/MM/yyyy"
        Me.dtpFinalDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpFinalDate.Location = New System.Drawing.Point(246, 24)
        Me.dtpFinalDate.Name = "dtpFinalDate"
        Me.dtpFinalDate.Size = New System.Drawing.Size(98, 20)
        Me.dtpFinalDate.TabIndex = 6
        '
        'dtpInitialDate
        '
        Me.dtpInitialDate.CustomFormat = "dd/MM/yyyy"
        Me.dtpInitialDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpInitialDate.Location = New System.Drawing.Point(71, 24)
        Me.dtpInitialDate.Name = "dtpInitialDate"
        Me.dtpInitialDate.Size = New System.Drawing.Size(102, 20)
        Me.dtpInitialDate.TabIndex = 5
        '
        'cmdAccept
        '
        Me.cmdAccept.Location = New System.Drawing.Point(326, 248)
        Me.cmdAccept.Name = "cmdAccept"
        Me.cmdAccept.Size = New System.Drawing.Size(70, 24)
        Me.cmdAccept.TabIndex = 11
        Me.cmdAccept.Text = "Aceptar"
        '
        'frmTA
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.Controls.Add(Me.cmdAccept)
        Me.Controls.Add(Me.grbtTransaction)
        Me.Name = "frmTA"
        Me.Size = New System.Drawing.Size(410, 275)
        Me.Controls.SetChildIndex(Me.grbtTransaction, 0)
        Me.Controls.SetChildIndex(Me.cmdAccept, 0)
        Me.grbtTransaction.ResumeLayout(false)
        Me.grbOption.ResumeLayout(false)
        Me.grbOption.PerformLayout
        Me.GroupBox4.ResumeLayout(false)
        Me.GroupBox4.PerformLayout
        Me.grbPeriod.ResumeLayout(false)
        Me.grbPeriod.PerformLayout
        Me.ResumeLayout(false)

End Sub

#End Region

        Private Sub frmTA_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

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
                    ''frmPrim.tlbPrincipal.Buttons.Item(9).Enabled = True


                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()

            End Select

        End Sub


        Private Sub cmdAccept_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAccept.Click

            Dim dsTA As DataSet
            Dim objDatabase As New DataBaseCompV2.clsDbOperation

            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.SPName = "sp_TAReport"

            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            objParameters = New Collection

            Dim intProc As Integer
            If Me.optNacional.Checked Then
                intProc = 0
            End If
            If Me.optInternacional.Checked Then
                intProc = 1
            End If
            If Me.optAmbos.Checked Then
                intProc = 2
            End If

            AddParameter("@intSucursal", DbType.Int32, Me.cboListTravelAgencyBranchs.SelectedValue, ParameterDirection.Input)
            AddParameter("@intProc", DbType.Int32, intProc, ParameterDirection.Input)
            AddParameter("@datInitialDate", DbType.DateTime, Me.dtpInitialDate.Value, ParameterDirection.Input)
            AddParameter("@datFinalDate", DbType.DateTime, Me.dtpFinalDate.Value, ParameterDirection.Input)
            AddParameter("@intNumDecimals", DbType.Int32, gintDecimalPrecision, ParameterDirection.Input)
            AddParameter("@intAgency", DbType.Int32, gintTravelAgencyID, ParameterDirection.Input)

            If objDatabase.ExecuteSP(objParameters) Then

                dsTA = objDatabase.Dataset

                Dim rptReport As New Integra_Report.Integra_report.ReportDocument
                Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table

                rptReport.Load(
                    Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Sales\rptTA.rpt")

                'rptReport.SetParameterValue("numDecimal", gintDecimalPrecision)
                rptReport.SetParameterValue("Agency", gstrtravelAgencyName)

                tbCurrent = rptReport.Database.Tables(0)
                tbCurrent.SetDataSource(dsTA.Tables(0))

                Dim objfrmReportView As frmReportView
                objfrmReportView = New frmReportView
                objfrmReportView.Tittle = Me.Tittle
                objfrmReportView.Source = rptReport
                objfrmReportView.Show()
                objfrmReportView = Nothing

            Else

                MsgBox("Error al generar el reporte " + objDatabase.ErrorNumber.ToString + _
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

    End Class
End Namespace
