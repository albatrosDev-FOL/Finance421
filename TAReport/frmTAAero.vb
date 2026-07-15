Imports System.IO
Imports CrystalDecisions.CrystalReports.Engine
Imports DB_Component_V2

Public Class frmTAAero
    Inherits IntegraMenuUserC.IntegraForm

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
    Friend WithEvents lblFinal As System.Windows.Forms.Label
    Friend WithEvents dtpFinalDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents dtpInitialDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents dtpDatePresentation As System.Windows.Forms.DateTimePicker
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents txtIata As System.Windows.Forms.TextBox
    Friend WithEvents chkAllIata As System.Windows.Forms.CheckBox
    Friend WithEvents grbOption As System.Windows.Forms.GroupBox
    Friend WithEvents optAmbos As System.Windows.Forms.RadioButton
    Friend WithEvents optInternacional As System.Windows.Forms.RadioButton
    Friend WithEvents optNacional As System.Windows.Forms.RadioButton
    Friend WithEvents GroupBox4 As System.Windows.Forms.GroupBox
    Friend WithEvents cboListTravelAgencyBranchs As System.Windows.Forms.ComboBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents chkSucursal As System.Windows.Forms.CheckBox
    Friend WithEvents cmdAceptar As IntegraMenuUserC.uscIntegraBoton
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.grbPeriod = New System.Windows.Forms.GroupBox()
        Me.Label1 = New IntegraMenuUserC.uscLabel()
        Me.dtpDatePresentation = New System.Windows.Forms.DateTimePicker()
        Me.lblInitial = New IntegraMenuUserC.uscLabel()
        Me.lblFinal = New IntegraMenuUserC.uscLabel()
        Me.dtpFinalDate = New System.Windows.Forms.DateTimePicker()
        Me.dtpInitialDate = New System.Windows.Forms.DateTimePicker()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.Label2 = New IntegraMenuUserC.uscLabel()
        Me.txtIata = New System.Windows.Forms.TextBox()
        Me.chkAllIata = New System.Windows.Forms.CheckBox()
        Me.grbOption = New System.Windows.Forms.GroupBox()
        Me.optAmbos = New System.Windows.Forms.RadioButton()
        Me.optInternacional = New System.Windows.Forms.RadioButton()
        Me.optNacional = New System.Windows.Forms.RadioButton()
        Me.GroupBox4 = New System.Windows.Forms.GroupBox()
        Me.chkSucursal = New System.Windows.Forms.CheckBox()
        Me.Label5 = New IntegraMenuUserC.uscLabel()
        Me.cboListTravelAgencyBranchs = New System.Windows.Forms.ComboBox()
        Me.cmdAceptar = New IntegraMenuUserC.uscIntegraBoton()
        Me.grbPeriod.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.grbOption.SuspendLayout()
        Me.GroupBox4.SuspendLayout()
        Me.SuspendLayout()
        '
        'grbPeriod
        '
        Me.grbPeriod.Controls.Add(Me.Label1)
        Me.grbPeriod.Controls.Add(Me.dtpDatePresentation)
        Me.grbPeriod.Controls.Add(Me.lblInitial)
        Me.grbPeriod.Controls.Add(Me.lblFinal)
        Me.grbPeriod.Controls.Add(Me.dtpFinalDate)
        Me.grbPeriod.Controls.Add(Me.dtpInitialDate)
        Me.grbPeriod.Location = New System.Drawing.Point(1, 113)
        Me.grbPeriod.Name = "grbPeriod"
        Me.grbPeriod.Size = New System.Drawing.Size(653, 65)
        Me.grbPeriod.TabIndex = 4
        Me.grbPeriod.TabStop = False
        Me.grbPeriod.Text = "Período de Ventas"
        '
        'Label1
        '
        Me.Label1.Location = New System.Drawing.Point(377, 28)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(134, 26)
        Me.Label1.TabIndex = 7
        Me.Label1.Text = "Fecha Presentación"
        '
        'dtpDatePresentation
        '
        Me.dtpDatePresentation.CustomFormat = "dd/MM/yyyy"
        Me.dtpDatePresentation.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpDatePresentation.Location = New System.Drawing.Point(518, 28)
        Me.dtpDatePresentation.Name = "dtpDatePresentation"
        Me.dtpDatePresentation.Size = New System.Drawing.Size(125, 22)
        Me.dtpDatePresentation.TabIndex = 8
        '
        'lblInitial
        '
        Me.lblInitial.Location = New System.Drawing.Point(19, 28)
        Me.lblInitial.Name = "lblInitial"
        Me.lblInitial.Size = New System.Drawing.Size(48, 26)
        Me.lblInitial.TabIndex = 4
        Me.lblInitial.Text = "Desde"
        '
        'lblFinal
        '
        Me.lblFinal.Location = New System.Drawing.Point(192, 28)
        Me.lblFinal.Name = "lblFinal"
        Me.lblFinal.Size = New System.Drawing.Size(48, 26)
        Me.lblFinal.TabIndex = 3
        Me.lblFinal.Text = "Hasta"
        '
        'dtpFinalDate
        '
        Me.dtpFinalDate.CustomFormat = "dd/MM/yyyy"
        Me.dtpFinalDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpFinalDate.Location = New System.Drawing.Point(240, 28)
        Me.dtpFinalDate.Name = "dtpFinalDate"
        Me.dtpFinalDate.Size = New System.Drawing.Size(106, 22)
        Me.dtpFinalDate.TabIndex = 1
        '
        'dtpInitialDate
        '
        Me.dtpInitialDate.CustomFormat = "dd/MM/yyyy"
        Me.dtpInitialDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpInitialDate.Location = New System.Drawing.Point(77, 28)
        Me.dtpInitialDate.Name = "dtpInitialDate"
        Me.dtpInitialDate.Size = New System.Drawing.Size(105, 22)
        Me.dtpInitialDate.TabIndex = 0
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.txtIata)
        Me.GroupBox1.Controls.Add(Me.chkAllIata)
        Me.GroupBox1.Location = New System.Drawing.Point(1, 0)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(653, 55)
        Me.GroupBox1.TabIndex = 5
        Me.GroupBox1.TabStop = False
        '
        'Label2
        '
        Me.Label2.Location = New System.Drawing.Point(19, 22)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(87, 18)
        Me.Label2.TabIndex = 8
        Me.Label2.Text = "Código IATA"
        '
        'txtIata
        '
        Me.txtIata.Enabled = False
        Me.txtIata.Location = New System.Drawing.Point(113, 18)
        Me.txtIata.Name = "txtIata"
        Me.txtIata.Size = New System.Drawing.Size(127, 22)
        Me.txtIata.TabIndex = 7
        '
        'chkAllIata
        '
        Me.chkAllIata.Checked = True
        Me.chkAllIata.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkAllIata.Location = New System.Drawing.Point(269, 21)
        Me.chkAllIata.Name = "chkAllIata"
        Me.chkAllIata.Size = New System.Drawing.Size(67, 18)
        Me.chkAllIata.TabIndex = 9
        Me.chkAllIata.Text = "Todos"
        '
        'grbOption
        '
        Me.grbOption.Controls.Add(Me.optAmbos)
        Me.grbOption.Controls.Add(Me.optInternacional)
        Me.grbOption.Controls.Add(Me.optNacional)
        Me.grbOption.Location = New System.Drawing.Point(1, 179)
        Me.grbOption.Name = "grbOption"
        Me.grbOption.Size = New System.Drawing.Size(653, 58)
        Me.grbOption.TabIndex = 11
        Me.grbOption.TabStop = False
        Me.grbOption.Text = "Procesar"
        '
        'optAmbos
        '
        Me.optAmbos.Checked = True
        Me.optAmbos.Location = New System.Drawing.Point(470, 18)
        Me.optAmbos.Name = "optAmbos"
        Me.optAmbos.Size = New System.Drawing.Size(96, 28)
        Me.optAmbos.TabIndex = 10
        Me.optAmbos.TabStop = True
        Me.optAmbos.Text = "Ambos"
        '
        'optInternacional
        '
        Me.optInternacional.Location = New System.Drawing.Point(269, 18)
        Me.optInternacional.Name = "optInternacional"
        Me.optInternacional.Size = New System.Drawing.Size(105, 28)
        Me.optInternacional.TabIndex = 9
        Me.optInternacional.Text = "Internacional"
        '
        'optNacional
        '
        Me.optNacional.Location = New System.Drawing.Point(77, 22)
        Me.optNacional.Name = "optNacional"
        Me.optNacional.Size = New System.Drawing.Size(86, 28)
        Me.optNacional.TabIndex = 8
        Me.optNacional.Text = "Nacional"
        '
        'GroupBox4
        '
        Me.GroupBox4.Controls.Add(Me.chkSucursal)
        Me.GroupBox4.Controls.Add(Me.Label5)
        Me.GroupBox4.Controls.Add(Me.cboListTravelAgencyBranchs)
        Me.GroupBox4.Location = New System.Drawing.Point(1, 57)
        Me.GroupBox4.Name = "GroupBox4"
        Me.GroupBox4.Size = New System.Drawing.Size(653, 55)
        Me.GroupBox4.TabIndex = 15
        Me.GroupBox4.TabStop = False
        '
        'chkSucursal
        '
        Me.chkSucursal.Checked = True
        Me.chkSucursal.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkSucursal.Location = New System.Drawing.Point(563, 18)
        Me.chkSucursal.Name = "chkSucursal"
        Me.chkSucursal.Size = New System.Drawing.Size(67, 19)
        Me.chkSucursal.TabIndex = 15
        Me.chkSucursal.Text = "Todas"
        '
        'Label5
        '
        Me.Label5.Location = New System.Drawing.Point(19, 20)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(77, 23)
        Me.Label5.TabIndex = 14
        Me.Label5.Text = "Sucursales"
        '
        'cboListTravelAgencyBranchs
        '
        Me.cboListTravelAgencyBranchs.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cboListTravelAgencyBranchs.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboListTravelAgencyBranchs.Enabled = False
        Me.cboListTravelAgencyBranchs.Location = New System.Drawing.Point(113, 16)
        Me.cboListTravelAgencyBranchs.Name = "cboListTravelAgencyBranchs"
        Me.cboListTravelAgencyBranchs.Size = New System.Drawing.Size(432, 24)
        Me.cboListTravelAgencyBranchs.TabIndex = 13
        '
        'cmdAceptar
        '
        Me.cmdAceptar.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdAceptar.Location = New System.Drawing.Point(563, 256)
        Me.cmdAceptar.Name = "cmdAceptar"
        Me.cmdAceptar.Size = New System.Drawing.Size(90, 27)
        Me.cmdAceptar.TabIndex = 16
        Me.cmdAceptar.Text = "Aceptar"
        '
        'frmTAAero
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.ClientSize = New System.Drawing.Size(682, 312)
        Me.Controls.Add(Me.cmdAceptar)
        Me.Controls.Add(Me.GroupBox4)
        Me.Controls.Add(Me.grbOption)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.grbPeriod)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
        Me.Name = "frmTAAero"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.Manual
        Me.Text = "Reporte TA"
        Me.grbPeriod.ResumeLayout(False)
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.grbOption.ResumeLayout(False)
        Me.GroupBox4.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

#End Region
    Private frmPrim As frmTAReport
    Private objParameters As Collection


    Private Sub frmTAAero_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        'frmPrim = Me.ParentForm
        Dim objBranch As New TravelAgencies.clsTravelAgencyBranches
        Dim dsBranch As New DataSet
        Try
            objBranch.UdlFileName = "BackOffice.udl"
            objBranch.CityIataCode = ""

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

    Private Sub cmdAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAceptar.Click

        Dim dsTA As DataSet
        Dim objDatabase As New DataBaseCompV2.clsDbOperation

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\BackOffice.udl"
        objDatabase.SPName = "sp_TAAero"

        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        objParameters = New Collection

        If Me.chkAllIata.Checked Then
            Me.txtIata.Text = ""
        End If

        Dim intSuc As Integer
        intSuc = 0
        If Me.chkSucursal.Checked = False Then
            intSuc = Me.cboListTravelAgencyBranchs.SelectedValue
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

        AddParameter("@intSucursal", DbType.Int32, intSuc, ParameterDirection.Input)
        AddParameter("@intProc", DbType.Int32, intProc, ParameterDirection.Input)
        AddParameter("@datInitialDate", DbType.DateTime, Me.dtpInitialDate.Value, ParameterDirection.Input)
        AddParameter("@datFinalDate", DbType.DateTime, Me.dtpFinalDate.Value, ParameterDirection.Input)
        AddParameter("@datPresDate", DbType.DateTime, Me.dtpDatePresentation.Value, ParameterDirection.Input)
        AddParameter("@strIata", DbType.String, Me.txtIata.Text, ParameterDirection.Input)

        If objDatabase.ExecuteSP(objParameters) Then

            dsTA = objDatabase.Dataset

            Dim rptReport As New Integra_Report.Integra_report.ReportDocument
            Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table

            rptReport.Load(
                Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Sales\TAAero.rpt")

            tbCurrent = rptReport.Database.Tables(0)
            tbCurrent.SetDataSource(dsTA.Tables(0))

            Dim objfrmReportView As frmReportView
            objfrmReportView = New frmReportView
            objfrmReportView.MdiParent = frmPrim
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

    Private Sub chkSucursal_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkSucursal.CheckedChanged

        If Me.chkSucursal.Checked Then
            Me.cboListTravelAgencyBranchs.Enabled = False
        Else
            Me.cboListTravelAgencyBranchs.Enabled = True
            Me.cboListTravelAgencyBranchs.Focus()
        End If

    End Sub

    Private Sub chkAllIata_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAllIata.CheckedChanged

        If Me.chkAllIata.Checked Then
            Me.txtIata.Enabled = False
        Else
            Me.txtIata.Enabled = True
            Me.txtIata.Focus()
        End If

    End Sub

End Class
