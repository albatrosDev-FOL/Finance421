Imports CrystalDecisions.CrystalReports.Engine
Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.IO

Namespace Billing_IO
    Public Class frmSalesResume
        Inherits IntegraMenuUserC.ucIntegraBase
        Public Event Desechar(ByVal TagID As Integer)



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
        Friend WithEvents Label2 As IntegraMenuUserC.uscLabel
        Friend WithEvents cboListTravelAgencyBranchesInit As System.Windows.Forms.ComboBox
        Friend WithEvents dtpEndDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents dtpInitialDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents Label3 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label4 As IntegraMenuUserC.uscLabel
        Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents Label5 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label6 As IntegraMenuUserC.uscLabel
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents cmdOk As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents CmbCities As System.Windows.Forms.ComboBox
        Friend WithEvents ChkAllCities As System.Windows.Forms.CheckBox
        Friend WithEvents GroupBox4 As System.Windows.Forms.GroupBox
        Friend WithEvents ChkAllBranches As System.Windows.Forms.CheckBox
        Friend WithEvents ChkAllIatas As System.Windows.Forms.CheckBox
        Friend WithEvents TxtIATA As System.Windows.Forms.TextBox
        Friend WithEvents Label1 As IntegraMenuUserC.uscLabel
        Friend WithEvents DsRolOpcion1 As Rol.dsRolOpcion
        Friend WithEvents GroupBox5 As System.Windows.Forms.GroupBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmSalesResume))
        Me.Label2 = New IntegraMenuUserC.uscLabel()
        Me.cboListTravelAgencyBranchesInit = New System.Windows.Forms.ComboBox()
        Me.dtpEndDate = New System.Windows.Forms.DateTimePicker()
        Me.dtpInitialDate = New System.Windows.Forms.DateTimePicker()
        Me.Label3 = New IntegraMenuUserC.uscLabel()
        Me.Label4 = New IntegraMenuUserC.uscLabel()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.GroupBox5 = New System.Windows.Forms.GroupBox()
        Me.Label1 = New IntegraMenuUserC.uscLabel()
        Me.TxtIATA = New System.Windows.Forms.TextBox()
        Me.ChkAllIatas = New System.Windows.Forms.CheckBox()
        Me.ChkAllBranches = New System.Windows.Forms.CheckBox()
        Me.GroupBox4 = New System.Windows.Forms.GroupBox()
        Me.ChkAllCities = New System.Windows.Forms.CheckBox()
        Me.CmbCities = New System.Windows.Forms.ComboBox()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.Label6 = New IntegraMenuUserC.uscLabel()
        Me.Label5 = New IntegraMenuUserC.uscLabel()
        Me.cmdOk = New IntegraMenuUserC.uscIntegraBoton()
        Me.DsRolOpcion1 = New Rol.dsRolOpcion()
        Me.GroupBox2.SuspendLayout
        CType(Me.DsRolOpcion1,System.ComponentModel.ISupportInitialize).BeginInit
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
        'Label2
        '
        Me.Label2.AutoSize = true
        Me.Label2.Location = New System.Drawing.Point(17, 394)
        Me.Label2.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(120, 26)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Sucursales"
        '
        'cboListTravelAgencyBranchesInit
        '
        Me.cboListTravelAgencyBranchesInit.Enabled = false
        Me.cboListTravelAgencyBranchesInit.Location = New System.Drawing.Point(17, 426)
        Me.cboListTravelAgencyBranchesInit.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.cboListTravelAgencyBranchesInit.Name = "cboListTravelAgencyBranchesInit"
        Me.cboListTravelAgencyBranchesInit.Size = New System.Drawing.Size(394, 34)
        Me.cboListTravelAgencyBranchesInit.TabIndex = 2
        '
        'dtpEndDate
        '
        Me.dtpEndDate.CustomFormat = "dd/MM/yyyy"
        Me.dtpEndDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpEndDate.Location = New System.Drawing.Point(156, 134)
        Me.dtpEndDate.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.dtpEndDate.Name = "dtpEndDate"
        Me.dtpEndDate.Size = New System.Drawing.Size(173, 32)
        Me.dtpEndDate.TabIndex = 4
        '
        'dtpInitialDate
        '
        Me.dtpInitialDate.CustomFormat = "dd/MM/yyyy"
        Me.dtpInitialDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpInitialDate.Location = New System.Drawing.Point(156, 82)
        Me.dtpInitialDate.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.dtpInitialDate.Name = "dtpInitialDate"
        Me.dtpInitialDate.Size = New System.Drawing.Size(173, 32)
        Me.dtpInitialDate.TabIndex = 5
        '
        'Label3
        '
        Me.Label3.AutoSize = true
        Me.Label3.Location = New System.Drawing.Point(17, 88)
        Me.Label3.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(81, 26)
        Me.Label3.TabIndex = 6
        Me.Label3.Text = "Desde:"
        '
        'Label4
        '
        Me.Label4.AutoSize = true
        Me.Label4.Location = New System.Drawing.Point(17, 138)
        Me.Label4.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(75, 26)
        Me.Label4.TabIndex = 7
        Me.Label4.Text = "Hasta:"
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.GroupBox5)
        Me.GroupBox2.Controls.Add(Me.Label1)
        Me.GroupBox2.Controls.Add(Me.TxtIATA)
        Me.GroupBox2.Controls.Add(Me.ChkAllIatas)
        Me.GroupBox2.Controls.Add(Me.ChkAllBranches)
        Me.GroupBox2.Controls.Add(Me.GroupBox4)
        Me.GroupBox2.Controls.Add(Me.ChkAllCities)
        Me.GroupBox2.Controls.Add(Me.CmbCities)
        Me.GroupBox2.Controls.Add(Me.GroupBox1)
        Me.GroupBox2.Controls.Add(Me.cboListTravelAgencyBranchesInit)
        Me.GroupBox2.Controls.Add(Me.Label6)
        Me.GroupBox2.Controls.Add(Me.Label3)
        Me.GroupBox2.Controls.Add(Me.dtpEndDate)
        Me.GroupBox2.Controls.Add(Me.dtpInitialDate)
        Me.GroupBox2.Controls.Add(Me.Label4)
        Me.GroupBox2.Controls.Add(Me.Label2)
        Me.GroupBox2.Controls.Add(Me.Label5)
        Me.GroupBox2.Location = New System.Drawing.Point(11, 114)
        Me.GroupBox2.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Padding = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.GroupBox2.Size = New System.Drawing.Size(765, 506)
        Me.GroupBox2.TabIndex = 0
        Me.GroupBox2.TabStop = false
        Me.GroupBox2.Text = "Parametros del Reporte"
        '
        'GroupBox5
        '
        Me.GroupBox5.Location = New System.Drawing.Point(28, 364)
        Me.GroupBox5.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.GroupBox5.Name = "GroupBox5"
        Me.GroupBox5.Padding = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.GroupBox5.Size = New System.Drawing.Size(706, 14)
        Me.GroupBox5.TabIndex = 25
        Me.GroupBox5.TabStop = false
        '
        'Label1
        '
        Me.Label1.AutoSize = true
        Me.Label1.Location = New System.Drawing.Point(20, 316)
        Me.Label1.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(147, 26)
        Me.Label1.TabIndex = 24
        Me.Label1.Text = "Código IATA :"
        '
        'TxtIATA
        '
        Me.TxtIATA.Enabled = false
        Me.TxtIATA.Location = New System.Drawing.Point(204, 310)
        Me.TxtIATA.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.TxtIATA.Name = "TxtIATA"
        Me.TxtIATA.Size = New System.Drawing.Size(203, 32)
        Me.TxtIATA.TabIndex = 23
        '
        'ChkAllIatas
        '
        Me.ChkAllIatas.Checked = true
        Me.ChkAllIatas.CheckState = System.Windows.Forms.CheckState.Checked
        Me.ChkAllIatas.Location = New System.Drawing.Point(431, 316)
        Me.ChkAllIatas.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.ChkAllIatas.Name = "ChkAllIatas"
        Me.ChkAllIatas.Size = New System.Drawing.Size(232, 30)
        Me.ChkAllIatas.TabIndex = 22
        Me.ChkAllIatas.Text = "Todas"
        '
        'ChkAllBranches
        '
        Me.ChkAllBranches.Checked = true
        Me.ChkAllBranches.CheckState = System.Windows.Forms.CheckState.Checked
        Me.ChkAllBranches.Location = New System.Drawing.Point(433, 426)
        Me.ChkAllBranches.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.ChkAllBranches.Name = "ChkAllBranches"
        Me.ChkAllBranches.Size = New System.Drawing.Size(210, 44)
        Me.ChkAllBranches.TabIndex = 21
        Me.ChkAllBranches.Text = "Todas"
        '
        'GroupBox4
        '
        Me.GroupBox4.Location = New System.Drawing.Point(28, 286)
        Me.GroupBox4.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.GroupBox4.Name = "GroupBox4"
        Me.GroupBox4.Padding = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.GroupBox4.Size = New System.Drawing.Size(706, 14)
        Me.GroupBox4.TabIndex = 20
        Me.GroupBox4.TabStop = false
        '
        'ChkAllCities
        '
        Me.ChkAllCities.Checked = true
        Me.ChkAllCities.CheckState = System.Windows.Forms.CheckState.Checked
        Me.ChkAllCities.Location = New System.Drawing.Point(433, 246)
        Me.ChkAllCities.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.ChkAllCities.Name = "ChkAllCities"
        Me.ChkAllCities.Size = New System.Drawing.Size(210, 30)
        Me.ChkAllCities.TabIndex = 19
        Me.ChkAllCities.Text = "Todas"
        '
        'CmbCities
        '
        Me.CmbCities.Location = New System.Drawing.Point(17, 238)
        Me.CmbCities.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.CmbCities.Name = "CmbCities"
        Me.CmbCities.Size = New System.Drawing.Size(394, 34)
        Me.CmbCities.TabIndex = 18
        '
        'GroupBox1
        '
        Me.GroupBox1.Location = New System.Drawing.Point(28, 178)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.GroupBox1.Size = New System.Drawing.Size(706, 14)
        Me.GroupBox1.TabIndex = 15
        Me.GroupBox1.TabStop = false
        '
        'Label6
        '
        Me.Label6.AutoSize = true
        Me.Label6.Location = New System.Drawing.Point(26, 44)
        Me.Label6.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(183, 26)
        Me.Label6.TabIndex = 14
        Me.Label6.Text = "Rango de Fechas"
        '
        'Label5
        '
        Me.Label5.AutoSize = true
        Me.Label5.Location = New System.Drawing.Point(17, 200)
        Me.Label5.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(104, 26)
        Me.Label5.TabIndex = 13
        Me.Label5.Text = "Ciudades"
        '
        'cmdOk
        '
        Me.cmdOk.Location = New System.Drawing.Point(568, 656)
        Me.cmdOk.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.cmdOk.Name = "cmdOk"
        Me.cmdOk.Size = New System.Drawing.Size(163, 42)
        Me.cmdOk.TabIndex = 1
        Me.cmdOk.Text = "Aceptar"
        '
        'DsRolOpcion1
        '
        Me.DsRolOpcion1.DataSetName = "dsRolOpcion"
        Me.DsRolOpcion1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'frmSalesResume
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(13!, 26!)
        Me.Controls.Add(Me.cmdOk)
        Me.Controls.Add(Me.GroupBox2)
        Me.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.Name = "frmSalesResume"
        Me.Size = New System.Drawing.Size(1048, 845)
        Me.Controls.SetChildIndex(Me.GroupBox2, 0)
        Me.Controls.SetChildIndex(Me.cmdOk, 0)
        Me.GroupBox2.ResumeLayout(false)
        Me.GroupBox2.PerformLayout
        CType(Me.DsRolOpcion1,System.ComponentModel.ISupportInitialize).EndInit
        Me.ResumeLayout(false)

End Sub

#End Region
        Public TravelAgencyBranches As Collection
        Private striataCode As String
        Private intBranchID As Integer
        Private strCityIataCode As String
        Private objParameters As Collection
        Public Property mTravelAgencyBranches As Collection
            Get
                Return TravelAgencyBranches
            End Get
            Set(value As Collection)
                TravelAgencyBranches = value
            End Set
        End Property



        Private Sub frmSalesResume_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            striataCode = ""
            RemoveHandler CmbCities.SelectedIndexChanged, AddressOf CmbCities_SelectedIndexChanged
            Call ListCities()
            Call ListBranchesInicial()

            AddHandler CmbCities.SelectedIndexChanged, AddressOf CmbCities_SelectedIndexChanged

            'PopulateTravelAgencyBranches()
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

        Private Sub ListBranchesInicial()
            Dim objBranch As New TravelAgencies.clsTravelAgencyBranches
            Dim dsBranch As New DataSet
            Dim intCant As Integer

            Try
                objBranch.UdlFileName = gstrBackOfficeUDLName
                objBranch.CityIataCode = striataCode

                dsBranch = objBranch.ListBranchByIATACode

                Me.cboListTravelAgencyBranchesInit.DataSource = Nothing
                Me.cboListTravelAgencyBranchesInit.Items.Clear()
                Me.cboListTravelAgencyBranchesInit.DataSource = dsBranch.Tables(0)
                Me.cboListTravelAgencyBranchesInit.DisplayMember = "Name"
                Me.cboListTravelAgencyBranchesInit.ValueMember = "ID"

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objBranch = Nothing
            End Try

        End Sub

        Private Sub PopulateTravelAgencyBranches()
            Dim dt As New DataTable
            Dim dt1 As New DataTable
            Dim dr As DataRow
            Dim item As Object

            dt.Columns.Add("Id")
            dt.Columns.Add("Name")

            dt1.Columns.Add("Id")
            dt1.Columns.Add("Name")

            For Each item In Me.TravelAgencyBranches
                dr = dt.NewRow
                dr.Item("Id") = item.Id
                dr.Item("Name") = item.Name
                dt.Rows.Add(dr)

            Next

            Me.cboListTravelAgencyBranchesInit.DataSource = dt
            Me.cboListTravelAgencyBranchesInit.ValueMember = "Id"
            Me.cboListTravelAgencyBranchesInit.DisplayMember = "Name"

        End Sub

        Private Sub cmdOk_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdOk.Click

            Dim rptReport As New Integra_Report.Integra_report.ReportDocument
            Dim oCrParam As New CrystalDecisions.Shared.ParameterField
            Dim objfrmReportView As frmReportView

            Dim strErrorMessage As String


            If dtpInitialDate.Value > dtpEndDate.Value Then
                strErrorMessage = IIf(strErrorMessage = String.Empty, String.Empty, strErrorMessage & vbCr & vbLf) & "- Rango de fechas inválido: La fecha de inicio no puede ser posterior a la fecha final"
            End If

            If (Not ChkAllBranches.Checked And Not ChkAllIatas.Checked) And Trim(TxtIATA.Text) <> String.Empty Then
                strErrorMessage = IIf(strErrorMessage = String.Empty, String.Empty, strErrorMessage & vbCr & vbLf) & "- No puede especificarse un Código IATA y una sucursal al tiempo para la ejecución del reporte."
            End If

            If Trim(TxtIATA.Text) = String.Empty And Not ChkAllIatas.Checked Then
                strErrorMessage = IIf(strErrorMessage = String.Empty, String.Empty, strErrorMessage & vbCr & vbLf) & "- No puede dejar en blanco en código IATA. Especifique uno o marque la opción ""Todas"""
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
                AddParameter(colSPParameters, "@FinalDocDate", DbType.Date, dtpEndDate.Value, ParameterDirection.Input)
                AddParameter(colSPParameters, "@ShowAllInvoiceAndActiveReference", DbType.Boolean, True, ParameterDirection.Input)

                If Not ChkAllCities.Checked Then
                    AddParameter(colSPParameters, "@CityBranchIATA", DbType.String, CmbCities.SelectedValue, ParameterDirection.Input)
                End If

                If Not ChkAllIatas.Checked Then
                    AddParameter(colSPParameters, "@TicketBranchIATACode", DbType.String, TxtIATA.Text, ParameterDirection.Input)
                End If

                If Not ChkAllBranches.Checked Then
                    AddParameter(colSPParameters, "@TravelAgencyBranchId", DbType.Int32, cboListTravelAgencyBranchesInit.SelectedValue, ParameterDirection.Input)
                End If

                If dbDatabase.ExecuteSP(colSPParameters) Then 'Execute Stored Procedure

                    Dim tblInvoicePerAgencyBranch As DataTable

                    tblInvoicePerAgencyBranch = CType(dbDatabase.Dataset, DataSet).Tables(0)

                    Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table

                    rptReport.Load((Directory.GetCurrentDirectory().ToString() & "\Reports") & "\Billing\rptBillingSummaryPerBranch.rpt")

                    'Set report parameters
                    rptReport.SetParameterValue("InitialDate", dtpInitialDate.Value)
                    rptReport.SetParameterValue("FinalDate", dtpEndDate.Value)
                    rptReport.SetParameterValue("Agency", gstrtravelAgencyName)

                    tbCurrent = rptReport.Database.Tables(0)
                    tbCurrent.SetDataSource(tblInvoicePerAgencyBranch)

                    'Show report into an MDI Window
                    objfrmReportView = New frmReportView
                    objfrmReportView.Tittle = Me.Tittle
                    objfrmReportView.Source = rptReport
                    objfrmReportView.WindowState = FormWindowState.Maximized
                    objfrmReportView.Show()

                    objfrmReportView = Nothing
                    tblInvoicePerAgencyBranch = Nothing
                Else
                    Throw New Exception("Error al generar el reporte " & dbDatabase.ErrorNumber.ToString() & " " & dbDatabase.ErrorDescription)
                End If
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try
        End Sub

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                Case 1 'Anterior
                Case 2 'Siguiente
                Case 3 'Ultimo
                Case 4 ' Buscar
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




        Private Sub ChkAllCities_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ChkAllCities.CheckedChanged
            If Me.ChkAllCities.Checked = True Then
                Me.CmbCities.Enabled = False
                striataCode = ""
                Call ListBranchesInicial()
            Else
                Me.CmbCities.Enabled = True
            End If
        End Sub

        Private Sub CmbCities_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles CmbCities.SelectedIndexChanged
            If Not Me.CmbCities.SelectedValue Is Nothing Then
                striataCode = Me.CmbCities.SelectedValue
                Call ListBranchesInicial()
            End If
        End Sub

        Private Sub ChkAllIatas_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ChkAllIatas.CheckedChanged
            TxtIATA.Enabled = IIf(ChkAllIatas.Checked, False, True)
            If Not TxtIATA.Enabled Then
                TxtIATA.Text = String.Empty
            End If
        End Sub

        Private Sub ChkAllBranches_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ChkAllBranches.CheckedChanged
            If Me.ChkAllBranches.Checked Then
                Me.cboListTravelAgencyBranchesInit.Enabled = False
            Else
                Me.cboListTravelAgencyBranchesInit.Enabled = True
            End If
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

        Private Sub TxtIATA_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TxtIATA.KeyPress
            Try
                If Not e.KeyChar.IsNumber(e.KeyChar) Then
                    If Not e.KeyChar.IsPunctuation(e.KeyChar) And Not e.KeyChar.IsControl(e.KeyChar) Then
                        e.Handled = True
                    End If

                End If
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Finance", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub
    End Class
End Namespace

