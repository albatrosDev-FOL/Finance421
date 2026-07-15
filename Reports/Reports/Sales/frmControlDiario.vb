Imports DB_Component_V2
Imports CrystalDecisions.CrystalReports.Engine
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.IO

Namespace Reports
    Public Class frmControlDiario
        Inherits IntegraMenuUserC.ucIntegraBase
        Public Event Desechar(ByVal TagID As Integer)

        Private objDatabase As DataBaseCompV2.clsDbOperation
        Private objParameters As Collection
        Private frmPrim As frmMain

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
        Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
        Friend WithEvents cboListTravelAgencyBranchs As System.Windows.Forms.ComboBox
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents grbPeriod As System.Windows.Forms.GroupBox
        Friend WithEvents lblInitial As System.Windows.Forms.Label
        Friend WithEvents dtpInitialDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents cmdAceptar As IntegraMenuUserC.uscIntegraBoton
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmControlDiario))
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.cboListTravelAgencyBranchs = New System.Windows.Forms.ComboBox()
        Me.Label1 = New IntegraMenuUserC.uscLabel()
        Me.grbPeriod = New System.Windows.Forms.GroupBox()
        Me.lblInitial = New IntegraMenuUserC.uscLabel()
        Me.dtpInitialDate = New System.Windows.Forms.DateTimePicker()
        Me.cmdAceptar = New IntegraMenuUserC.uscIntegraBoton()
        Me.GroupBox3.SuspendLayout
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
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.cboListTravelAgencyBranchs)
        Me.GroupBox3.Controls.Add(Me.Label1)
        Me.GroupBox3.Location = New System.Drawing.Point(3, 114)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(379, 48)
        Me.GroupBox3.TabIndex = 31
        Me.GroupBox3.TabStop = false
        '
        'cboListTravelAgencyBranchs
        '
        Me.cboListTravelAgencyBranchs.Location = New System.Drawing.Point(76, 16)
        Me.cboListTravelAgencyBranchs.Name = "cboListTravelAgencyBranchs"
        Me.cboListTravelAgencyBranchs.Size = New System.Drawing.Size(294, 21)
        Me.cboListTravelAgencyBranchs.TabIndex = 3
        '
        'Label1
        '
        Me.Label1.AutoSize = true
        Me.Label1.Location = New System.Drawing.Point(14, 19)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(48, 13)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Sucursal"
        '
        'grbPeriod
        '
        Me.grbPeriod.Controls.Add(Me.lblInitial)
        Me.grbPeriod.Controls.Add(Me.dtpInitialDate)
        Me.grbPeriod.Location = New System.Drawing.Point(3, 57)
        Me.grbPeriod.Name = "grbPeriod"
        Me.grbPeriod.Size = New System.Drawing.Size(379, 56)
        Me.grbPeriod.TabIndex = 30
        Me.grbPeriod.TabStop = false
        '
        'lblInitial
        '
        Me.lblInitial.AutoSize = true
        Me.lblInitial.Location = New System.Drawing.Point(14, 21)
        Me.lblInitial.Name = "lblInitial"
        Me.lblInitial.Size = New System.Drawing.Size(37, 13)
        Me.lblInitial.TabIndex = 4
        Me.lblInitial.Text = "Fecha"
        '
        'dtpInitialDate
        '
        Me.dtpInitialDate.CustomFormat = "dd/MM/yyyy"
        Me.dtpInitialDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpInitialDate.Location = New System.Drawing.Point(76, 19)
        Me.dtpInitialDate.Name = "dtpInitialDate"
        Me.dtpInitialDate.Size = New System.Drawing.Size(104, 20)
        Me.dtpInitialDate.TabIndex = 1
        '
        'cmdAceptar
        '
        Me.cmdAceptar.Location = New System.Drawing.Point(298, 174)
        Me.cmdAceptar.Name = "cmdAceptar"
        Me.cmdAceptar.Size = New System.Drawing.Size(75, 23)
        Me.cmdAceptar.TabIndex = 32
        Me.cmdAceptar.Text = "Aceptar"
        '
        'frmControlDiario
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.Controls.Add(Me.cmdAceptar)
        Me.Controls.Add(Me.GroupBox3)
        Me.Controls.Add(Me.grbPeriod)
        Me.Name = "frmControlDiario"
        Me.Size = New System.Drawing.Size(385, 201)
        Me.Controls.SetChildIndex(Me.grbPeriod, 0)
        Me.Controls.SetChildIndex(Me.GroupBox3, 0)
        Me.Controls.SetChildIndex(Me.cmdAceptar, 0)
        Me.GroupBox3.ResumeLayout(false)
        Me.GroupBox3.PerformLayout
        Me.grbPeriod.ResumeLayout(false)
        Me.grbPeriod.PerformLayout
        Me.ResumeLayout(false)

End Sub

#End Region

        Private Sub frmControlDiario_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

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

            mLoadTravelAgencyBranches()

        End Sub


        Private Sub cmdAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAceptar.Click

            Dim dsNational As DataSet
            Dim objDatabase As New DataBaseCompV2.clsDbOperation

            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.SPName = "sp_ControlDiario"

            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            objParameters = New Collection

            AddParameter("@intSucursal", DbType.Int32, _
                Me.cboListTravelAgencyBranchs.SelectedValue, ParameterDirection.Input)
            AddParameter("@datInitialDate", DbType.DateTime, Me.dtpInitialDate.Value, ParameterDirection.Input)

            If objDatabase.ExecuteSP(objParameters) Then

                dsNational = objDatabase.Dataset

                Dim rptReport As New Integra_Report.Integra_report.ReportDocument
                Dim rptReport1 As New ReportDocument
                Dim rptReport2 As New ReportDocument
                Dim rptReport3 As New ReportDocument
                Dim rptReport4 As New ReportDocument
                Dim rptReport5 As New ReportDocument
                Dim rptReport6 As New ReportDocument

                Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table
                Dim tbCurrent1 As CrystalDecisions.CrystalReports.Engine.Table
                Dim tbCurrent2 As CrystalDecisions.CrystalReports.Engine.Table
                Dim tbCurrent3 As CrystalDecisions.CrystalReports.Engine.Table
                Dim tbCurrent4 As CrystalDecisions.CrystalReports.Engine.Table
                Dim tbCurrent5 As CrystalDecisions.CrystalReports.Engine.Table
                Dim tbCurrent6 As CrystalDecisions.CrystalReports.Engine.Table

                rptReport.Load( _
                    Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Sales\rptControlDiario.rpt")

                tbCurrent = rptReport.Database.Tables(0)
                tbCurrent.SetDataSource(dsNational.Tables(6))

                rptReport1 = rptReport.OpenSubreport("caja")
                tbCurrent1 = rptReport1.Database.Tables(0)
                tbCurrent1.SetDataSource(dsNational.Tables(0))

                rptReport2 = rptReport.OpenSubreport("cajaResumen")
                tbCurrent2 = rptReport2.Database.Tables(0)
                tbCurrent2.SetDataSource(dsNational.Tables(1))

                rptReport3 = rptReport.OpenSubreport("sinRecibo")
                tbCurrent3 = rptReport3.Database.Tables(0)
                tbCurrent3.SetDataSource(dsNational.Tables(2))

                rptReport4 = rptReport.OpenSubreport("cartera")
                tbCurrent4 = rptReport4.Database.Tables(0)
                tbCurrent4.SetDataSource(dsNational.Tables(3))

                rptReport5 = rptReport.OpenSubreport("carteraResumen")
                tbCurrent5 = rptReport5.Database.Tables(0)
                tbCurrent5.SetDataSource(dsNational.Tables(4))

                rptReport6 = rptReport.OpenSubreport("saltos")
                tbCurrent6 = rptReport6.Database.Tables(0)
                tbCurrent6.SetDataSource(dsNational.Tables(5))

                Dim objfrmReportView As frmReportView
                objfrmReportView = New frmReportView
                ' objfrmReportView.Tittle = me.tittle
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
                Case 0 'Primero
                Case 1 'Anterior
                Case 2 'Siguiente
                Case 3 'Ultimo
                Case 4 'Buscar
                Case 5 'Nuevo
                Case 6 'Editar
                Case 7 'Grabar
                Case 8 'Deshacer
                Case 9 'Borrar
                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub
    End Class

End Namespace
