Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.IO

Namespace Accounting
    Public Class frmDocumentReport
        Inherits IntegraMenuUserC.ucIntegraBase
        Public Event Desechar(ByVal TagID As Integer)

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
        Friend WithEvents frmOffices As System.Windows.Forms.GroupBox
        Friend WithEvents cboListTravelAgencyBranchs As System.Windows.Forms.ComboBox
        Friend WithEvents fraFromDate As System.Windows.Forms.GroupBox
        Friend WithEvents dtEvenDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents dtFromDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents lblEvenDate As System.Windows.Forms.Label
        Friend WithEvents lblFromDate As System.Windows.Forms.Label
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents cboListDocuments As System.Windows.Forms.ComboBox
        Friend WithEvents cmdOK As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents chkAll As System.Windows.Forms.RadioButton
        Friend WithEvents chkOne As System.Windows.Forms.RadioButton
        Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents CmbCities As System.Windows.Forms.ComboBox
        Friend WithEvents ChkAllCities As System.Windows.Forms.CheckBox
        Friend WithEvents ChkTodas As System.Windows.Forms.CheckBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmDocumentReport))
            Me.frmOffices = New System.Windows.Forms.GroupBox()
            Me.ChkTodas = New System.Windows.Forms.CheckBox()
            Me.cboListTravelAgencyBranchs = New System.Windows.Forms.ComboBox()
            Me.fraFromDate = New System.Windows.Forms.GroupBox()
            Me.dtEvenDate = New System.Windows.Forms.DateTimePicker()
            Me.dtFromDate = New System.Windows.Forms.DateTimePicker()
            Me.lblEvenDate = New IntegraMenuUserC.uscLabel()
            Me.lblFromDate = New IntegraMenuUserC.uscLabel()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.chkAll = New System.Windows.Forms.RadioButton()
            Me.chkOne = New System.Windows.Forms.RadioButton()
            Me.cboListDocuments = New System.Windows.Forms.ComboBox()
            Me.cmdOK = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.GroupBox2 = New System.Windows.Forms.GroupBox()
            Me.ChkAllCities = New System.Windows.Forms.CheckBox()
            Me.CmbCities = New System.Windows.Forms.ComboBox()
            Me.frmOffices.SuspendLayout()
            Me.fraFromDate.SuspendLayout()
            Me.GroupBox1.SuspendLayout()
            Me.GroupBox2.SuspendLayout()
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
            'frmOffices
            '
            Me.frmOffices.Controls.Add(Me.ChkTodas)
            Me.frmOffices.Controls.Add(Me.cboListTravelAgencyBranchs)
            Me.frmOffices.Location = New System.Drawing.Point(2, 116)
            Me.frmOffices.Name = "frmOffices"
            Me.frmOffices.Size = New System.Drawing.Size(354, 56)
            Me.frmOffices.TabIndex = 1
            Me.frmOffices.TabStop = False
            Me.frmOffices.Text = "Sucursales"
            '
            'ChkTodas
            '
            Me.ChkTodas.Checked = True
            Me.ChkTodas.CheckState = System.Windows.Forms.CheckState.Checked
            Me.ChkTodas.Location = New System.Drawing.Point(282, 24)
            Me.ChkTodas.Name = "ChkTodas"
            Me.ChkTodas.Size = New System.Drawing.Size(60, 16)
            Me.ChkTodas.TabIndex = 1
            Me.ChkTodas.Text = "Todas"
            '
            'cboListTravelAgencyBranchs
            '
            Me.cboListTravelAgencyBranchs.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.cboListTravelAgencyBranchs.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboListTravelAgencyBranchs.Enabled = False
            Me.cboListTravelAgencyBranchs.Location = New System.Drawing.Point(16, 22)
            Me.cboListTravelAgencyBranchs.Name = "cboListTravelAgencyBranchs"
            Me.cboListTravelAgencyBranchs.Size = New System.Drawing.Size(248, 21)
            Me.cboListTravelAgencyBranchs.TabIndex = 0
            '
            'fraFromDate
            '
            Me.fraFromDate.Controls.Add(Me.dtEvenDate)
            Me.fraFromDate.Controls.Add(Me.dtFromDate)
            Me.fraFromDate.Controls.Add(Me.lblEvenDate)
            Me.fraFromDate.Controls.Add(Me.lblFromDate)
            Me.fraFromDate.Location = New System.Drawing.Point(2, 174)
            Me.fraFromDate.Name = "fraFromDate"
            Me.fraFromDate.Size = New System.Drawing.Size(354, 64)
            Me.fraFromDate.TabIndex = 2
            Me.fraFromDate.TabStop = False
            Me.fraFromDate.Text = "Periodo"
            '
            'dtEvenDate
            '
            Me.dtEvenDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
            Me.dtEvenDate.Location = New System.Drawing.Point(231, 24)
            Me.dtEvenDate.Name = "dtEvenDate"
            Me.dtEvenDate.Size = New System.Drawing.Size(88, 20)
            Me.dtEvenDate.TabIndex = 1
            Me.dtEvenDate.Value = New Date(2004, 6, 3, 0, 0, 0, 0)
            '
            'dtFromDate
            '
            Me.dtFromDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
            Me.dtFromDate.Location = New System.Drawing.Point(59, 24)
            Me.dtFromDate.Name = "dtFromDate"
            Me.dtFromDate.Size = New System.Drawing.Size(97, 20)
            Me.dtFromDate.TabIndex = 0
            Me.dtFromDate.Value = New Date(2004, 6, 3, 0, 0, 0, 0)
            '
            'lblEvenDate
            '
            Me.lblEvenDate.AutoSize = True
            Me.lblEvenDate.Location = New System.Drawing.Point(190, 27)
            Me.lblEvenDate.Name = "lblEvenDate"
            Me.lblEvenDate.Size = New System.Drawing.Size(35, 13)
            Me.lblEvenDate.TabIndex = 3
            Me.lblEvenDate.Text = "Hasta"
            '
            'lblFromDate
            '
            Me.lblFromDate.AutoSize = True
            Me.lblFromDate.Location = New System.Drawing.Point(13, 27)
            Me.lblFromDate.Name = "lblFromDate"
            Me.lblFromDate.Size = New System.Drawing.Size(38, 13)
            Me.lblFromDate.TabIndex = 2
            Me.lblFromDate.Text = "Desde"
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.chkAll)
            Me.GroupBox1.Controls.Add(Me.chkOne)
            Me.GroupBox1.Controls.Add(Me.cboListDocuments)
            Me.GroupBox1.Location = New System.Drawing.Point(2, 240)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(354, 88)
            Me.GroupBox1.TabIndex = 3
            Me.GroupBox1.TabStop = False
            Me.GroupBox1.Text = "Documentos"
            '
            'chkAll
            '
            Me.chkAll.Checked = True
            Me.chkAll.Location = New System.Drawing.Point(16, 24)
            Me.chkAll.Name = "chkAll"
            Me.chkAll.Size = New System.Drawing.Size(104, 24)
            Me.chkAll.TabIndex = 2
            Me.chkAll.TabStop = True
            Me.chkAll.Text = "Todos"
            '
            'chkOne
            '
            Me.chkOne.Location = New System.Drawing.Point(16, 53)
            Me.chkOne.Name = "chkOne"
            Me.chkOne.Size = New System.Drawing.Size(56, 24)
            Me.chkOne.TabIndex = 1
            Me.chkOne.Text = "Uno"
            '
            'cboListDocuments
            '
            Me.cboListDocuments.DropDownWidth = 300
            Me.cboListDocuments.Location = New System.Drawing.Point(78, 56)
            Me.cboListDocuments.Name = "cboListDocuments"
            Me.cboListDocuments.Size = New System.Drawing.Size(264, 21)
            Me.cboListDocuments.TabIndex = 0
            '
            'cmdOK
            '
            Me.cmdOK.Location = New System.Drawing.Point(281, 334)
            Me.cmdOK.Name = "cmdOK"
            Me.cmdOK.Size = New System.Drawing.Size(75, 23)
            Me.cmdOK.TabIndex = 4
            Me.cmdOK.Text = "Aceptar"
            '
            'GroupBox2
            '
            Me.GroupBox2.Controls.Add(Me.ChkAllCities)
            Me.GroupBox2.Controls.Add(Me.CmbCities)
            Me.GroupBox2.Location = New System.Drawing.Point(2, 58)
            Me.GroupBox2.Name = "GroupBox2"
            Me.GroupBox2.Size = New System.Drawing.Size(354, 56)
            Me.GroupBox2.TabIndex = 0
            Me.GroupBox2.TabStop = False
            Me.GroupBox2.Text = "Ciudades"
            '
            'ChkAllCities
            '
            Me.ChkAllCities.Checked = True
            Me.ChkAllCities.CheckState = System.Windows.Forms.CheckState.Checked
            Me.ChkAllCities.Location = New System.Drawing.Point(282, 24)
            Me.ChkAllCities.Name = "ChkAllCities"
            Me.ChkAllCities.Size = New System.Drawing.Size(60, 24)
            Me.ChkAllCities.TabIndex = 1
            Me.ChkAllCities.Text = "Todas"
            '
            'CmbCities
            '
            Me.CmbCities.Location = New System.Drawing.Point(16, 24)
            Me.CmbCities.Name = "CmbCities"
            Me.CmbCities.Size = New System.Drawing.Size(248, 21)
            Me.CmbCities.TabIndex = 1
            '
            'frmDocumentReport
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.GroupBox2)
            Me.Controls.Add(Me.cmdOK)
            Me.Controls.Add(Me.GroupBox1)
            Me.Controls.Add(Me.frmOffices)
            Me.Controls.Add(Me.fraFromDate)
            Me.Name = "frmDocumentReport"
            Me.Size = New System.Drawing.Size(359, 361)
            Me.Controls.SetChildIndex(Me.fraFromDate, 0)
            Me.Controls.SetChildIndex(Me.frmOffices, 0)
            Me.Controls.SetChildIndex(Me.GroupBox1, 0)
            Me.Controls.SetChildIndex(Me.cmdOK, 0)
            Me.Controls.SetChildIndex(Me.GroupBox2, 0)
            Me.frmOffices.ResumeLayout(False)
            Me.fraFromDate.ResumeLayout(False)
            Me.fraFromDate.PerformLayout()
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox2.ResumeLayout(False)
            Me.ResumeLayout(False)

        End Sub

#End Region

        Private Sub frmDocumentReport_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)

            Call gTlbSaveToolBarState(Me.Name)

            Call gLoadComboBoxWithBasicTables("AccountingDocuments", Me.cboListDocuments)

            strCityIataCode = ""
            RemoveHandler CmbCities.SelectedIndexChanged, AddressOf CmbCities_SelectedIndexChanged
            Call ListCities()
            Call ListBranches()

            AddHandler CmbCities.SelectedIndexChanged, AddressOf CmbCities_SelectedIndexChanged

            'Call mLoadTravelAgencyBranches()

            Me.dtFromDate.Value = Now
            Me.dtEvenDate.Value = Now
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

        Private Sub ListBranches()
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

        Private Sub chkAll_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAll.CheckedChanged
            If Me.chkAll.Checked = True Then
                Me.cboListDocuments.Enabled = False
                Me.chkOne.Checked = False
            End If
        End Sub

        Private Sub chkOne_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkOne.CheckedChanged
            If Me.chkOne.Checked = True Then
                Me.cboListDocuments.Enabled = True
                Me.chkAll.Checked = False
            End If
        End Sub

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub

        Private Sub cmdOK_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdOK.Click
            Dim rptReport As New Integra_Report.Integra_report.ReportDocument
            Dim oCrParam As New CrystalDecisions.Shared.ParameterField
            Dim objfrmReportView As frmReportView

            Dim MyTable As CrystalDecisions.CrystalReports.Engine.Table
            Dim myLogin As CrystalDecisions.Shared.TableLogOnInfo


            Try
                rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Accounting\rptDocumentes.rpt")
                rptReport.SetDatabaseLogon(gstrDBUser, gstrDBPassword, gstrDBServerName, gstrDBName)
                rptReport.Refresh()

                If Me.chkAll.Checked = True Then
                    rptReport.SetParameterValue("@intDocumentID", 0)
                Else
                    rptReport.SetParameterValue("@intDocumentID", Me.cboListDocuments.SelectedValue)
                End If

                If Me.ChkTodas.Checked = True Then
                    rptReport.SetParameterValue("@intTravelAgencyBranchID", 0)
                Else
                    rptReport.SetParameterValue("@intTravelAgencyBranchID", Me.cboListTravelAgencyBranchs.SelectedValue)
                End If

                rptReport.SetParameterValue("@strFromDate", Me.dtFromDate.Value)
                rptReport.SetParameterValue("@strEvenDate", Me.dtEvenDate.Value)

                If Me.ChkAllCities.Checked = True Then
                    rptReport.SetParameterValue("@strCityIataCode", "")
                Else
                    rptReport.SetParameterValue("@strCityIataCode", Me.CmbCities.SelectedValue)
                End If


                For Each MyTable In rptReport.Database.Tables

                    myLogin = MyTable.LogOnInfo
                    myLogin.ConnectionInfo.Password = gstrDBPassword
                    myLogin.ConnectionInfo.UserID = gstrDBUser
                    ' myLogin.ConnectionInfo.DatabaseName = gstrDBName 'Si se quiere colocar el nombre de la base de datos
                    'myLogin.ConnectionInfo.ServerName = gstrDBServerName  'Si se quiere colocar el nombre del servidor 
                    MyTable.ApplyLogOnInfo(myLogin)

                Next

                objfrmReportView = New frmReportView
                objfrmReportView.Tittle = Me.Tittle
                objfrmReportView.Source = rptReport
                objfrmReportView.Show()
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub ChkAllCities_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ChkAllCities.CheckedChanged
            If Me.ChkAllCities.Checked = True Then
                Me.CmbCities.Enabled = False
                strCityIataCode = ""
                Call ListBranches()
            Else
                Me.CmbCities.Enabled = True
            End If
        End Sub

        Private Sub CmbCities_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles CmbCities.SelectedIndexChanged
            If Not Me.CmbCities.SelectedValue Is Nothing Then
                strCityIataCode = Me.CmbCities.SelectedValue
                Call ListBranches()
            End If
        End Sub

        Private Sub ChkTodas_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ChkTodas.CheckedChanged
            If Me.ChkTodas.Checked = True Then
                Me.cboListTravelAgencyBranchs.Enabled = False
                strCityIataCode = ""
                intBranchID = 0
            Else
                Me.cboListTravelAgencyBranchs.Enabled = True
            End If
        End Sub

    End Class

End Namespace
