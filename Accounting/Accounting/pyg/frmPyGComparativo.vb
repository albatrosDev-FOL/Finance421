Imports CrystalDecisions.CrystalReports.Engine
Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.IO

Namespace Accounting

    Public Class frmPyGComparativo
        Inherits IntegraMenuUserC.ucIntegraBase
        Public Event Desechar(ByVal TagID As Integer)

        Private frmPrim As frmMain
        Friend WithEvents chkNIIF As System.Windows.Forms.CheckBox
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
        Friend WithEvents grbAccountLevel As System.Windows.Forms.GroupBox
        Friend WithEvents optAuxiliar As System.Windows.Forms.RadioButton
        Friend WithEvents optSubAccount As System.Windows.Forms.RadioButton
        Friend WithEvents optGreater As System.Windows.Forms.RadioButton
        Friend WithEvents grbPeriod As System.Windows.Forms.GroupBox
        Friend WithEvents dtpFinalDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents cmdAccept As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents chkNIT As System.Windows.Forms.CheckBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmPyGComparativo))
            Me.grbAccountLevel = New System.Windows.Forms.GroupBox()
            Me.optAuxiliar = New System.Windows.Forms.RadioButton()
            Me.optSubAccount = New System.Windows.Forms.RadioButton()
            Me.optGreater = New System.Windows.Forms.RadioButton()
            Me.grbPeriod = New System.Windows.Forms.GroupBox()
            Me.chkNIT = New System.Windows.Forms.CheckBox()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.dtpFinalDate = New System.Windows.Forms.DateTimePicker()
            Me.cmdAccept = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.chkNIIF = New System.Windows.Forms.CheckBox()
            Me.grbAccountLevel.SuspendLayout()
            Me.grbPeriod.SuspendLayout()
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
            'grbAccountLevel
            '
            Me.grbAccountLevel.Controls.Add(Me.optAuxiliar)
            Me.grbAccountLevel.Controls.Add(Me.optSubAccount)
            Me.grbAccountLevel.Controls.Add(Me.optGreater)
            Me.grbAccountLevel.Location = New System.Drawing.Point(2, 104)
            Me.grbAccountLevel.Name = "grbAccountLevel"
            Me.grbAccountLevel.Size = New System.Drawing.Size(363, 48)
            Me.grbAccountLevel.TabIndex = 1
            Me.grbAccountLevel.TabStop = False
            Me.grbAccountLevel.Text = "Nivel de Cuenta"
            '
            'optAuxiliar
            '
            Me.optAuxiliar.Location = New System.Drawing.Point(232, 16)
            Me.optAuxiliar.Name = "optAuxiliar"
            Me.optAuxiliar.Size = New System.Drawing.Size(64, 24)
            Me.optAuxiliar.TabIndex = 3
            Me.optAuxiliar.Text = "Auxiliar"
            '
            'optSubAccount
            '
            Me.optSubAccount.Location = New System.Drawing.Point(128, 16)
            Me.optSubAccount.Name = "optSubAccount"
            Me.optSubAccount.Size = New System.Drawing.Size(80, 24)
            Me.optSubAccount.TabIndex = 2
            Me.optSubAccount.Text = "SubCuenta"
            '
            'optGreater
            '
            Me.optGreater.Checked = True
            Me.optGreater.Location = New System.Drawing.Point(16, 16)
            Me.optGreater.Name = "optGreater"
            Me.optGreater.Size = New System.Drawing.Size(96, 24)
            Me.optGreater.TabIndex = 1
            Me.optGreater.TabStop = True
            Me.optGreater.Text = "Cuenta Mayor"
            '
            'grbPeriod
            '
            Me.grbPeriod.Controls.Add(Me.chkNIT)
            Me.grbPeriod.Controls.Add(Me.Label1)
            Me.grbPeriod.Controls.Add(Me.dtpFinalDate)
            Me.grbPeriod.Location = New System.Drawing.Point(3, 56)
            Me.grbPeriod.Name = "grbPeriod"
            Me.grbPeriod.Size = New System.Drawing.Size(362, 48)
            Me.grbPeriod.TabIndex = 0
            Me.grbPeriod.TabStop = False
            '
            'chkNIT
            '
            Me.chkNIT.Location = New System.Drawing.Point(231, 16)
            Me.chkNIT.Name = "chkNIT"
            Me.chkNIT.Size = New System.Drawing.Size(104, 24)
            Me.chkNIT.TabIndex = 3
            Me.chkNIT.Text = "Nivel de NIT"
            '
            'Label1
            '
            Me.Label1.Location = New System.Drawing.Point(12, 21)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(48, 23)
            Me.Label1.TabIndex = 2
            Me.Label1.Text = "Fecha"
            '
            'dtpFinalDate
            '
            Me.dtpFinalDate.CustomFormat = "dd/MM/yyyy"
            Me.dtpFinalDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpFinalDate.Location = New System.Drawing.Point(66, 16)
            Me.dtpFinalDate.Name = "dtpFinalDate"
            Me.dtpFinalDate.Size = New System.Drawing.Size(102, 20)
            Me.dtpFinalDate.TabIndex = 1
            '
            'cmdAccept
            '
            Me.cmdAccept.Location = New System.Drawing.Point(285, 158)
            Me.cmdAccept.Name = "cmdAccept"
            Me.cmdAccept.Size = New System.Drawing.Size(80, 24)
            Me.cmdAccept.TabIndex = 3
            Me.cmdAccept.Text = "Aceptar"
            '
            'chkNIIF
            '
            Me.chkNIIF.Location = New System.Drawing.Point(18, 156)
            Me.chkNIIF.Name = "chkNIIF"
            Me.chkNIIF.Size = New System.Drawing.Size(187, 24)
            Me.chkNIIF.TabIndex = 2
            Me.chkNIIF.Text = "Incluir Comprobante de NIIF"
            '
            'frmPyGComparativo
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.chkNIIF)
            Me.Controls.Add(Me.cmdAccept)
            Me.Controls.Add(Me.grbPeriod)
            Me.Controls.Add(Me.grbAccountLevel)
            Me.Name = "frmPyGComparativo"
            Me.Size = New System.Drawing.Size(368, 189)
            Me.Controls.SetChildIndex(Me.grbAccountLevel, 0)
            Me.Controls.SetChildIndex(Me.grbPeriod, 0)
            Me.Controls.SetChildIndex(Me.cmdAccept, 0)
            Me.Controls.SetChildIndex(Me.chkNIIF, 0)
            Me.grbAccountLevel.ResumeLayout(False)
            Me.grbPeriod.ResumeLayout(False)
            Me.ResumeLayout(False)

        End Sub

#End Region

        Private Sub frmPyGComparativo_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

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

        End Sub

        Private Sub cmdAccept_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAccept.Click
            Dim strReporte As String
            Dim intNivel As Integer
            Dim objDatabase As New DataBaseCompV2.clsDbOperation

            If Me.optGreater.Checked Then
                intNivel = 1
            ElseIf Me.optSubAccount.Checked Then
                intNivel = 2
            Else
                intNivel = 3
            End If

            strReporte = "\Reports\Accounting\rptBalComparacionPyG1.rpt"

            If Me.chkNIT.Checked Then
                intNivel = 0
                strReporte = "\Reports\Accounting\rptBalComparacionPyG.rpt"
            End If

            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            objDatabase.SPName = "sp_BalancePyGCompara"



            objParameters = New Collection
            AddParameter("@intCompanyID", DbType.Int32, gintCompanyID, ParameterDirection.Input)
            AddParameter("@datFinalDate", DbType.DateTime, Me.dtpFinalDate.Value, ParameterDirection.Input)
            AddParameter("@intNivel", DbType.Int32, intNivel, ParameterDirection.Input)
            AddParameter("@intNumDecimals", DbType.Int32, gintDecimalPrecision, ParameterDirection.Input)
            AddParameter("@blnNIIF", DbType.Boolean, Me.chkNIIF.Checked, ParameterDirection.Input)


            If objDatabase.ExecuteSP(objParameters) Then

                Dim dsBalance As DataSet
                dsBalance = objDatabase.Dataset

                Dim rptReport As New Integra_Report.Integra_report.ReportDocument
                Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table
                'Dim rptReport1  As New Integra_Report.Integra_report.ReportDocument
                'Dim tbCurrent1 As CrystalDecisions.CrystalReports.Engine.Table

                rptReport.Load(
                   Directory.GetCurrentDirectory().ToString() & strReporte)

                'rptReport.SetParameterValue("Razon", strRazon)
                'rptReport.SetParameterValue("Titulo", strTitulo)
                'rptReport.SetParameterValue("Desde", strFecha)
                'rptReport.SetParameterValue("Cuenta", strCuenta)
                'rptReport.SetParameterValue("nit", strNIT)
                rptReport.SetParameterValue("IncCompNiif", chkNIIF.Checked)

                tbCurrent = rptReport.Database.Tables(0)
                tbCurrent.SetDataSource(dsBalance.Tables(0))

                'rptReport1 = rptReport.OpenSubreport("rptPasivo")
                'tbCurrent1 = rptReport1.Database.Tables(0)
                'tbCurrent1.SetDataSource(dsBalance.Tables(1))

                Dim objfrmReportView As frmReportView  'cambiar y abajo el report
                objfrmReportView = New frmReportView
                objfrmReportView.Tittle = Me.Tittle
                objfrmReportView.Source = rptReport
                objfrmReportView.Show()
                objfrmReportView = Nothing

                dsBalance = Nothing

            Else

                MsgBox("Error al generar el reporte " &
                        objDatabase.ErrorNumber.ToString &
                        objDatabase.ErrorDescription)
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

        Private Sub chkNIT_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkNIT.CheckedChanged

            If Me.chkNIT.Checked Then
                Me.optAuxiliar.Enabled = False
                Me.optGreater.Enabled = False
                Me.optSubAccount.Enabled = False
            Else
                Me.optAuxiliar.Enabled = True
                Me.optGreater.Enabled = True
                Me.optSubAccount.Enabled = True
            End If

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

    End Class

End Namespace