Imports CrystalDecisions.CrystalReports.Engine
Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.IO

Namespace Reports
    Public Class frmStateBSP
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
        Friend WithEvents Label5 As IntegraMenuUserC.uscLabel
        Friend WithEvents grbtTransaction As System.Windows.Forms.GroupBox
        Friend WithEvents grbPeriod As System.Windows.Forms.GroupBox
        Friend WithEvents lblFinal As IntegraMenuUserC.uscLabel
        Friend WithEvents lblInitial As IntegraMenuUserC.uscLabel
        Friend WithEvents dtpInitialDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents dtpFinalDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents cmdAccept As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cboAereo As System.Windows.Forms.ComboBox
        Friend WithEvents Label1 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtIata As System.Windows.Forms.TextBox
        Friend WithEvents Label2 As IntegraMenuUserC.uscLabel
        Friend WithEvents chkAllIata As System.Windows.Forms.CheckBox
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents dtpDatePresentation As System.Windows.Forms.DateTimePicker
        Friend WithEvents grbOption As System.Windows.Forms.GroupBox
        Friend WithEvents GroupBox4 As System.Windows.Forms.GroupBox
        Friend WithEvents chkAllAer As System.Windows.Forms.CheckBox
        Friend WithEvents optAmbos As System.Windows.Forms.RadioButton
        Friend WithEvents optInternacional As System.Windows.Forms.RadioButton
        Friend WithEvents optNacional As System.Windows.Forms.RadioButton
        Friend WithEvents cmdConcilia As IntegraMenuUserC.uscIntegraBoton
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmStateBSP))
        Me.grbtTransaction = New System.Windows.Forms.GroupBox()
        Me.grbOption = New System.Windows.Forms.GroupBox()
        Me.optAmbos = New System.Windows.Forms.RadioButton()
        Me.optInternacional = New System.Windows.Forms.RadioButton()
        Me.optNacional = New System.Windows.Forms.RadioButton()
        Me.grbPeriod = New System.Windows.Forms.GroupBox()
        Me.cmdConcilia = New IntegraMenuUserC.uscIntegraBoton()
        Me.lblInitial = New IntegraMenuUserC.uscLabel()
        Me.lblFinal = New IntegraMenuUserC.uscLabel()
        Me.dtpFinalDate = New System.Windows.Forms.DateTimePicker()
        Me.dtpInitialDate = New System.Windows.Forms.DateTimePicker()
        Me.Label1 = New IntegraMenuUserC.uscLabel()
        Me.dtpDatePresentation = New System.Windows.Forms.DateTimePicker()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.Label2 = New IntegraMenuUserC.uscLabel()
        Me.txtIata = New System.Windows.Forms.TextBox()
        Me.chkAllIata = New System.Windows.Forms.CheckBox()
        Me.Label5 = New IntegraMenuUserC.uscLabel()
        Me.cboAereo = New System.Windows.Forms.ComboBox()
        Me.GroupBox4 = New System.Windows.Forms.GroupBox()
        Me.chkAllAer = New System.Windows.Forms.CheckBox()
        Me.cmdAccept = New IntegraMenuUserC.uscIntegraBoton()
        Me.grbtTransaction.SuspendLayout
        Me.grbOption.SuspendLayout
        Me.grbPeriod.SuspendLayout
        Me.GroupBox1.SuspendLayout
        Me.GroupBox4.SuspendLayout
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
        Me.grbtTransaction.Controls.Add(Me.grbPeriod)
        Me.grbtTransaction.Controls.Add(Me.GroupBox1)
        Me.grbtTransaction.Controls.Add(Me.Label5)
        Me.grbtTransaction.Controls.Add(Me.cboAereo)
        Me.grbtTransaction.Controls.Add(Me.GroupBox4)
        Me.grbtTransaction.Location = New System.Drawing.Point(7, 111)
        Me.grbtTransaction.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.grbtTransaction.Name = "grbtTransaction"
        Me.grbtTransaction.Padding = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.grbtTransaction.Size = New System.Drawing.Size(865, 486)
        Me.grbtTransaction.TabIndex = 1
        Me.grbtTransaction.TabStop = false
        Me.grbtTransaction.Text = "Selección de Criterios"
        '
        'grbOption
        '
        Me.grbOption.Controls.Add(Me.optAmbos)
        Me.grbOption.Controls.Add(Me.optInternacional)
        Me.grbOption.Controls.Add(Me.optNacional)
        Me.grbOption.Location = New System.Drawing.Point(17, 388)
        Me.grbOption.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.grbOption.Name = "grbOption"
        Me.grbOption.Padding = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.grbOption.Size = New System.Drawing.Size(836, 83)
        Me.grbOption.TabIndex = 10
        Me.grbOption.TabStop = false
        Me.grbOption.Text = "Procesar"
        '
        'optAmbos
        '
        Me.optAmbos.AutoSize = true
        Me.optAmbos.Location = New System.Drawing.Point(601, 28)
        Me.optAmbos.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.optAmbos.Name = "optAmbos"
        Me.optAmbos.Size = New System.Drawing.Size(99, 29)
        Me.optAmbos.TabIndex = 10
        Me.optAmbos.Text = "Ambos"
        '
        'optInternacional
        '
        Me.optInternacional.AutoSize = true
        Me.optInternacional.Location = New System.Drawing.Point(337, 28)
        Me.optInternacional.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.optInternacional.Name = "optInternacional"
        Me.optInternacional.Size = New System.Drawing.Size(148, 29)
        Me.optInternacional.TabIndex = 9
        Me.optInternacional.Text = "Internacional"
        '
        'optNacional
        '
        Me.optNacional.AutoSize = true
        Me.optNacional.Checked = true
        Me.optNacional.Location = New System.Drawing.Point(88, 28)
        Me.optNacional.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.optNacional.Name = "optNacional"
        Me.optNacional.Size = New System.Drawing.Size(113, 29)
        Me.optNacional.TabIndex = 8
        Me.optNacional.TabStop = true
        Me.optNacional.Text = "Nacional"
        '
        'grbPeriod
        '
        Me.grbPeriod.Controls.Add(Me.cmdConcilia)
        Me.grbPeriod.Controls.Add(Me.lblInitial)
        Me.grbPeriod.Controls.Add(Me.lblFinal)
        Me.grbPeriod.Controls.Add(Me.dtpFinalDate)
        Me.grbPeriod.Controls.Add(Me.dtpInitialDate)
        Me.grbPeriod.Controls.Add(Me.Label1)
        Me.grbPeriod.Controls.Add(Me.dtpDatePresentation)
        Me.grbPeriod.Location = New System.Drawing.Point(17, 207)
        Me.grbPeriod.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.grbPeriod.Name = "grbPeriod"
        Me.grbPeriod.Padding = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.grbPeriod.Size = New System.Drawing.Size(836, 170)
        Me.grbPeriod.TabIndex = 3
        Me.grbPeriod.TabStop = false
        Me.grbPeriod.Text = "Período de Ventas"
        '
        'cmdConcilia
        '
        Me.cmdConcilia.Location = New System.Drawing.Point(653, 114)
        Me.cmdConcilia.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.cmdConcilia.Name = "cmdConcilia"
        Me.cmdConcilia.Size = New System.Drawing.Size(138, 39)
        Me.cmdConcilia.TabIndex = 9
        Me.cmdConcilia.Text = "Conciliar"
        '
        'lblInitial
        '
        Me.lblInitial.AutoSize = true
        Me.lblInitial.Location = New System.Drawing.Point(33, 59)
        Me.lblInitial.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.lblInitial.Name = "lblInitial"
        Me.lblInitial.Size = New System.Drawing.Size(69, 25)
        Me.lblInitial.TabIndex = 4
        Me.lblInitial.Text = "Desde"
        '
        'lblFinal
        '
        Me.lblFinal.AutoSize = true
        Me.lblFinal.Location = New System.Drawing.Point(33, 114)
        Me.lblFinal.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.lblFinal.Name = "lblFinal"
        Me.lblFinal.Size = New System.Drawing.Size(63, 25)
        Me.lblFinal.TabIndex = 3
        Me.lblFinal.Text = "Hasta"
        '
        'dtpFinalDate
        '
        Me.dtpFinalDate.CustomFormat = "dd/MM/yyyy"
        Me.dtpFinalDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpFinalDate.Location = New System.Drawing.Point(136, 103)
        Me.dtpFinalDate.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.dtpFinalDate.Name = "dtpFinalDate"
        Me.dtpFinalDate.Size = New System.Drawing.Size(193, 29)
        Me.dtpFinalDate.TabIndex = 6
        '
        'dtpInitialDate
        '
        Me.dtpInitialDate.CustomFormat = "dd/MM/yyyy"
        Me.dtpInitialDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpInitialDate.Location = New System.Drawing.Point(136, 55)
        Me.dtpInitialDate.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.dtpInitialDate.Name = "dtpInitialDate"
        Me.dtpInitialDate.Size = New System.Drawing.Size(193, 29)
        Me.dtpInitialDate.TabIndex = 5
        '
        'Label1
        '
        Me.Label1.AutoSize = true
        Me.Label1.Location = New System.Drawing.Point(370, 59)
        Me.Label1.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(186, 25)
        Me.Label1.TabIndex = 5
        Me.Label1.Text = "Fecha Presentación"
        '
        'dtpDatePresentation
        '
        Me.dtpDatePresentation.CustomFormat = "dd/MM/yyyy"
        Me.dtpDatePresentation.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpDatePresentation.Location = New System.Drawing.Point(587, 55)
        Me.dtpDatePresentation.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.dtpDatePresentation.Name = "dtpDatePresentation"
        Me.dtpDatePresentation.Size = New System.Drawing.Size(200, 29)
        Me.dtpDatePresentation.TabIndex = 7
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.txtIata)
        Me.GroupBox1.Controls.Add(Me.chkAllIata)
        Me.GroupBox1.Location = New System.Drawing.Point(17, 122)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.GroupBox1.Size = New System.Drawing.Size(836, 83)
        Me.GroupBox1.TabIndex = 7
        Me.GroupBox1.TabStop = false
        '
        'Label2
        '
        Me.Label2.AutoSize = true
        Me.Label2.Location = New System.Drawing.Point(33, 35)
        Me.Label2.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(126, 25)
        Me.Label2.TabIndex = 5
        Me.Label2.Text = "Código IATA"
        '
        'txtIata
        '
        Me.txtIata.Enabled = false
        Me.txtIata.Location = New System.Drawing.Point(176, 30)
        Me.txtIata.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.txtIata.Name = "txtIata"
        Me.txtIata.Size = New System.Drawing.Size(288, 29)
        Me.txtIata.TabIndex = 3
        '
        'chkAllIata
        '
        Me.chkAllIata.AutoSize = true
        Me.chkAllIata.Checked = true
        Me.chkAllIata.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkAllIata.Location = New System.Drawing.Point(673, 22)
        Me.chkAllIata.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.chkAllIata.Name = "chkAllIata"
        Me.chkAllIata.Size = New System.Drawing.Size(94, 29)
        Me.chkAllIata.TabIndex = 4
        Me.chkAllIata.Text = "Todos"
        '
        'Label5
        '
        Me.Label5.AutoSize = true
        Me.Label5.Location = New System.Drawing.Point(50, 66)
        Me.Label5.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(95, 25)
        Me.Label5.TabIndex = 2
        Me.Label5.Text = "Aerolinea"
        '
        'cboAereo
        '
        Me.cboAereo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboAereo.DropDownWidth = 300
        Me.cboAereo.Enabled = false
        Me.cboAereo.Location = New System.Drawing.Point(152, 63)
        Me.cboAereo.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.cboAereo.Name = "cboAereo"
        Me.cboAereo.Size = New System.Drawing.Size(523, 32)
        Me.cboAereo.TabIndex = 1
        '
        'GroupBox4
        '
        Me.GroupBox4.Controls.Add(Me.chkAllAer)
        Me.GroupBox4.Location = New System.Drawing.Point(17, 28)
        Me.GroupBox4.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.GroupBox4.Name = "GroupBox4"
        Me.GroupBox4.Padding = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.GroupBox4.Size = New System.Drawing.Size(836, 92)
        Me.GroupBox4.TabIndex = 14
        Me.GroupBox4.TabStop = false
        '
        'chkAllAer
        '
        Me.chkAllAer.AutoSize = true
        Me.chkAllAer.Checked = true
        Me.chkAllAer.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkAllAer.Location = New System.Drawing.Point(673, 33)
        Me.chkAllAer.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.chkAllAer.Name = "chkAllAer"
        Me.chkAllAer.Size = New System.Drawing.Size(94, 29)
        Me.chkAllAer.TabIndex = 2
        Me.chkAllAer.Text = "Todas"
        '
        'cmdAccept
        '
        Me.cmdAccept.Location = New System.Drawing.Point(704, 609)
        Me.cmdAccept.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.cmdAccept.Name = "cmdAccept"
        Me.cmdAccept.Size = New System.Drawing.Size(147, 42)
        Me.cmdAccept.TabIndex = 11
        Me.cmdAccept.Text = "Aceptar"
        '
        'frmStateBSP
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(11!, 24!)
        Me.Controls.Add(Me.cmdAccept)
        Me.Controls.Add(Me.grbtTransaction)
        Me.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.Name = "frmStateBSP"
        Me.Size = New System.Drawing.Size(932, 734)
        Me.Controls.SetChildIndex(Me.grbtTransaction, 0)
        Me.Controls.SetChildIndex(Me.cmdAccept, 0)
        Me.grbtTransaction.ResumeLayout(false)
        Me.grbtTransaction.PerformLayout
        Me.grbOption.ResumeLayout(false)
        Me.grbOption.PerformLayout
        Me.grbPeriod.ResumeLayout(false)
        Me.grbPeriod.PerformLayout
        Me.GroupBox1.ResumeLayout(false)
        Me.GroupBox1.PerformLayout
        Me.GroupBox4.ResumeLayout(false)
        Me.GroupBox4.PerformLayout
        Me.ResumeLayout(false)

End Sub

#End Region
        Private Sub frmStateBSP_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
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


            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.SPName = "sp_GetSupplier"

            objParameters = New Collection
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

            AddParameter("@intTravelAgencyBranchID", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)
            AddParameter("@intTravelagencyID", DbType.Int32, gintTravelAgencyID, ParameterDirection.Input)
            AddParameter("@strIataCode", DbType.String, "", ParameterDirection.Input)
            AddParameter("@intDesicion", DbType.Int32, 0, ParameterDirection.Input)

            Dim dsSupplier As DataSet

            If objDatabase.ExecuteSP(objParameters) Then

                dsSupplier = objDatabase.Dataset

            Else

                Throw New System.Exception(objDatabase.ErrorNumber.ToString +
                    " " + objDatabase.ErrorDescription)

            End If

            Me.cboAereo.DataSource = dsSupplier.Tables(0)
            Me.cboAereo.DisplayMember = "FirstName"
            Me.cboAereo.ValueMember = "ThirdPartyID"

            objDatabase = Nothing
            dsSupplier = Nothing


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

            Dim dsState As DataSet
            Dim objDatabase As New DataBaseCompV2.clsDbOperation

            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.SPName = "sp_StateBSP"

            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            objParameters = New Collection

            Dim intIata As Integer
            If Me.chkAllIata.Checked Then
                intIata = 0
            Else
                intIata = 1
            End If

            Dim intAer As Integer
            If Me.chkAllAer.Checked Then
                intAer = 0
            Else
                intAer = 1
            End If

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

            If Me.chkAllAer.Checked Then
                AddParameter("@intThirdPartyID", DbType.Int32, 0, ParameterDirection.Input)
            Else
                AddParameter("@intThirdPartyID", DbType.Int32, Me.cboAereo.SelectedValue, ParameterDirection.Input)
            End If

            AddParameter("@intAer", DbType.Int32, intAer, ParameterDirection.Input)
            AddParameter("@strIataCode", DbType.String, Me.txtIata.Text, ParameterDirection.Input)
            AddParameter("@intIata", DbType.Int32, intIata, ParameterDirection.Input)
            AddParameter("@datInitialDate", DbType.DateTime, Me.dtpInitialDate.Value, ParameterDirection.Input)
            AddParameter("@datFinalDate", DbType.DateTime, Me.dtpFinalDate.Value, ParameterDirection.Input)
            AddParameter("@datPresentationDate", DbType.DateTime, Me.dtpDatePresentation.Value, ParameterDirection.Input)
            AddParameter("@intProc", DbType.Int32, intProc, ParameterDirection.Input)
            'AddParameter("@intTravelAgencyID", DbType.Int32, gintTravelAgencyID, ParameterDirection.Input)

            AddParameter("@intTravelAgencyID", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)


            AddParameter("@intNumDecimals", DbType.Int32, gintDecimalPrecision, ParameterDirection.Input)


            If objDatabase.ExecuteSP(objParameters) Then

                dsState = objDatabase.Dataset

                Dim rptReport As New Integra_Report.Integra_report.ReportDocument
                Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table

                rptReport.Load(
                    Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Sales\rptState.rpt")

                rptReport.SetParameterValue("numDecimal", gintDecimalPrecision)


                tbCurrent = rptReport.Database.Tables(0)
                tbCurrent.SetDataSource(dsState.Tables(0))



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

        Private Sub chkAllIata_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAllIata.CheckedChanged

            If Me.chkAllIata.Checked Then
                Me.txtIata.Enabled = False
            Else
                Me.txtIata.Enabled = True
                Me.txtIata.Focus()
            End If

        End Sub

        Private Sub chkAllAer_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAllAer.CheckedChanged

            If Me.chkAllAer.Checked Then
                Me.cboAereo.Enabled = False
            Else
                Me.cboAereo.Enabled = True
                Me.cboAereo.Focus()
            End If

        End Sub

        Private Sub cmdConcilia_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdConcilia.Click
            Dim intIata As Integer
            If Me.chkAllIata.Checked Then
                intIata = 0
            Else
                intIata = 1
            End If

            Dim intAer As Integer
            If Me.chkAllAer.Checked Then
                intAer = 0
            Else
                intAer = 1
            End If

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

            Dim intThirdPartyID As Integer = 0
            If Not Me.chkAllAer.Checked Then
                intThirdPartyID = Me.cboAereo.SelectedValue
            End If

            Dim objfrmConciliaBSP As frmConciliaBSP
            objfrmConciliaBSP = New frmConciliaBSP
            objfrmConciliaBSP.intAer = intAer
            objfrmConciliaBSP.intIata = intIata
            objfrmConciliaBSP.intProc = intProc
            objfrmConciliaBSP.intThirdPartyID = intThirdPartyID
            objfrmConciliaBSP.strIataCode = Me.txtIata.Text
            objfrmConciliaBSP.datInitialDate = Me.dtpInitialDate.Value
            objfrmConciliaBSP.datFinalDate = Me.dtpFinalDate.Value
            ' objfrmConciliaBSP.MdiParent = Me.MdiParent
            objfrmConciliaBSP.Show()
        End Sub
    End Class
End Namespace
