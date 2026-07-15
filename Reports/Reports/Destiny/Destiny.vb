Imports CrystalDecisions.CrystalReports.Engine
Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Reports
    Public Class frmDestiny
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

        'NOTE: The following procedure is required by the Windows Form Designer
        'It can be modified using the Windows Form Designer.  
        'Do not modify it using the code editor.
        Friend WithEvents frdDestiny As System.Windows.Forms.GroupBox
        Friend WithEvents fraFromDate As System.Windows.Forms.GroupBox
        Friend WithEvents cmdOK As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cboListFromDestiny As System.Windows.Forms.ComboBox
        Friend WithEvents lblFromCustomer As System.Windows.Forms.Label
        Friend WithEvents fraCustomer As System.Windows.Forms.GroupBox
        Friend WithEvents cmdSearchFromCustomer As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents lblFromDate As System.Windows.Forms.Label
        Friend WithEvents lblEvenDate As System.Windows.Forms.Label
        Friend WithEvents dtFromDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents dtEvenDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents frmOffices As System.Windows.Forms.GroupBox
        Friend WithEvents cboListTravelAgencyBranchs As System.Windows.Forms.ComboBox
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents optCOP As System.Windows.Forms.RadioButton
        Friend WithEvents optUSD As System.Windows.Forms.RadioButton
        Friend WithEvents chkAllDestiny As System.Windows.Forms.CheckBox
        Friend WithEvents txtCustomerDocument As System.Windows.Forms.TextBox
        Friend WithEvents chkAllCustomer As System.Windows.Forms.CheckBox
        Friend WithEvents txtCustomerName As System.Windows.Forms.TextBox
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents chkAllBranch As System.Windows.Forms.CheckBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmDestiny))
            Me.frdDestiny = New System.Windows.Forms.GroupBox()
            Me.chkAllDestiny = New System.Windows.Forms.CheckBox()
            Me.cboListFromDestiny = New System.Windows.Forms.ComboBox()
            Me.fraFromDate = New System.Windows.Forms.GroupBox()
            Me.dtEvenDate = New System.Windows.Forms.DateTimePicker()
            Me.dtFromDate = New System.Windows.Forms.DateTimePicker()
            Me.lblEvenDate = New IntegraMenuUserC.uscLabel()
            Me.lblFromDate = New IntegraMenuUserC.uscLabel()
            Me.fraCustomer = New System.Windows.Forms.GroupBox()
            Me.txtCustomerName = New System.Windows.Forms.TextBox()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.chkAllCustomer = New System.Windows.Forms.CheckBox()
            Me.cmdSearchFromCustomer = New IntegraMenuUserC.uscIntegraBoton(true)
            Me.txtCustomerDocument = New System.Windows.Forms.TextBox()
            Me.lblFromCustomer = New IntegraMenuUserC.uscLabel()
            Me.cmdOK = New IntegraMenuUserC.uscIntegraBoton(true)
            Me.frmOffices = New System.Windows.Forms.GroupBox()
            Me.chkAllBranch = New System.Windows.Forms.CheckBox()
            Me.cboListTravelAgencyBranchs = New System.Windows.Forms.ComboBox()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.optUSD = New System.Windows.Forms.RadioButton()
            Me.optCOP = New System.Windows.Forms.RadioButton()
            Me.frdDestiny.SuspendLayout()
            Me.fraFromDate.SuspendLayout()
            Me.fraCustomer.SuspendLayout()
            Me.frmOffices.SuspendLayout()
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
            'frdDestiny
            '
            Me.frdDestiny.BackColor = System.Drawing.SystemColors.Control
            Me.frdDestiny.Controls.Add(Me.chkAllDestiny)
            Me.frdDestiny.Controls.Add(Me.cboListFromDestiny)
            Me.frdDestiny.Location = New System.Drawing.Point(2, 57)
            Me.frdDestiny.Name = "frdDestiny"
            Me.frdDestiny.Size = New System.Drawing.Size(364, 74)
            Me.frdDestiny.TabIndex = 0
            Me.frdDestiny.TabStop = False
            Me.frdDestiny.Text = "Destinos"
            '
            'chkAllDestiny
            '
            Me.chkAllDestiny.Location = New System.Drawing.Point(16, 22)
            Me.chkAllDestiny.Name = "chkAllDestiny"
            Me.chkAllDestiny.Size = New System.Drawing.Size(152, 22)
            Me.chkAllDestiny.TabIndex = 4
            Me.chkAllDestiny.Text = "Todos los destinos"
            '
            'cboListFromDestiny
            '
            Me.cboListFromDestiny.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboListFromDestiny.Enabled = False
            Me.cboListFromDestiny.Location = New System.Drawing.Point(16, 45)
            Me.cboListFromDestiny.Name = "cboListFromDestiny"
            Me.cboListFromDestiny.Size = New System.Drawing.Size(342, 21)
            Me.cboListFromDestiny.TabIndex = 3
            '
            'fraFromDate
            '
            Me.fraFromDate.Controls.Add(Me.dtEvenDate)
            Me.fraFromDate.Controls.Add(Me.dtFromDate)
            Me.fraFromDate.Controls.Add(Me.lblEvenDate)
            Me.fraFromDate.Controls.Add(Me.lblFromDate)
            Me.fraFromDate.Location = New System.Drawing.Point(1, 320)
            Me.fraFromDate.Name = "fraFromDate"
            Me.fraFromDate.Size = New System.Drawing.Size(364, 59)
            Me.fraFromDate.TabIndex = 2
            Me.fraFromDate.TabStop = False
            Me.fraFromDate.Text = "Periodo"
            '
            'dtEvenDate
            '
            Me.dtEvenDate.CustomFormat = "dd/MM/yyyy"
            Me.dtEvenDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtEvenDate.Location = New System.Drawing.Point(221, 22)
            Me.dtEvenDate.Name = "dtEvenDate"
            Me.dtEvenDate.Size = New System.Drawing.Size(98, 20)
            Me.dtEvenDate.TabIndex = 3
            Me.dtEvenDate.Value = New Date(2007, 1, 10, 0, 0, 0, 0)
            '
            'dtFromDate
            '
            Me.dtFromDate.CustomFormat = "dd/MM/yyyy"
            Me.dtFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtFromDate.Location = New System.Drawing.Point(58, 22)
            Me.dtFromDate.Name = "dtFromDate"
            Me.dtFromDate.Size = New System.Drawing.Size(96, 20)
            Me.dtFromDate.TabIndex = 2
            Me.dtFromDate.Value = New Date(2007, 1, 10, 0, 0, 0, 0)
            '
            'lblEvenDate
            '
            Me.lblEvenDate.AutoSize = True
            Me.lblEvenDate.Location = New System.Drawing.Point(180, 28)
            Me.lblEvenDate.Name = "lblEvenDate"
            Me.lblEvenDate.Size = New System.Drawing.Size(35, 13)
            Me.lblEvenDate.TabIndex = 1
            Me.lblEvenDate.Text = "Hasta"
            '
            'lblFromDate
            '
            Me.lblFromDate.AutoSize = True
            Me.lblFromDate.Location = New System.Drawing.Point(14, 28)
            Me.lblFromDate.Name = "lblFromDate"
            Me.lblFromDate.Size = New System.Drawing.Size(38, 13)
            Me.lblFromDate.TabIndex = 0
            Me.lblFromDate.Text = "Desde"
            '
            'fraCustomer
            '
            Me.fraCustomer.Controls.Add(Me.txtCustomerName)
            Me.fraCustomer.Controls.Add(Me.Label1)
            Me.fraCustomer.Controls.Add(Me.chkAllCustomer)
            Me.fraCustomer.Controls.Add(Me.cmdSearchFromCustomer)
            Me.fraCustomer.Controls.Add(Me.txtCustomerDocument)
            Me.fraCustomer.Controls.Add(Me.lblFromCustomer)
            Me.fraCustomer.Location = New System.Drawing.Point(1, 132)
            Me.fraCustomer.Name = "fraCustomer"
            Me.fraCustomer.Size = New System.Drawing.Size(364, 104)
            Me.fraCustomer.TabIndex = 4
            Me.fraCustomer.TabStop = False
            Me.fraCustomer.Text = "Clientes"
            '
            'txtCustomerName
            '
            Me.txtCustomerName.Location = New System.Drawing.Point(91, 74)
            Me.txtCustomerName.Name = "txtCustomerName"
            Me.txtCustomerName.ReadOnly = True
            Me.txtCustomerName.Size = New System.Drawing.Size(268, 20)
            Me.txtCustomerName.TabIndex = 7
            Me.txtCustomerName.Tag = "0"
            '
            'Label1
            '
            Me.Label1.AutoSize = True
            Me.Label1.Location = New System.Drawing.Point(14, 77)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(44, 13)
            Me.Label1.TabIndex = 6
            Me.Label1.Text = "Nombre"
            '
            'chkAllCustomer
            '
            Me.chkAllCustomer.Location = New System.Drawing.Point(17, 24)
            Me.chkAllCustomer.Name = "chkAllCustomer"
            Me.chkAllCustomer.Size = New System.Drawing.Size(168, 22)
            Me.chkAllCustomer.TabIndex = 5
            Me.chkAllCustomer.Text = "Todos los clientes"
            '
            'cmdSearchFromCustomer
            '
            Me.cmdSearchFromCustomer.Location = New System.Drawing.Point(191, 48)
            Me.cmdSearchFromCustomer.Name = "cmdSearchFromCustomer"
            Me.cmdSearchFromCustomer.Size = New System.Drawing.Size(24, 21)
            Me.cmdSearchFromCustomer.TabIndex = 4
            Me.cmdSearchFromCustomer.Text = "..."
            '
            'txtCustomerDocument
            '
            Me.txtCustomerDocument.Location = New System.Drawing.Point(91, 49)
            Me.txtCustomerDocument.Name = "txtCustomerDocument"
            Me.txtCustomerDocument.Size = New System.Drawing.Size(94, 20)
            Me.txtCustomerDocument.TabIndex = 2
            '
            'lblFromCustomer
            '
            Me.lblFromCustomer.AutoSize = True
            Me.lblFromCustomer.Location = New System.Drawing.Point(14, 52)
            Me.lblFromCustomer.Name = "lblFromCustomer"
            Me.lblFromCustomer.Size = New System.Drawing.Size(62, 13)
            Me.lblFromCustomer.TabIndex = 0
            Me.lblFromCustomer.Text = "Documento"
            '
            'cmdOK
            '
            Me.cmdOK.Location = New System.Drawing.Point(285, 447)
            Me.cmdOK.Name = "cmdOK"
            Me.cmdOK.Size = New System.Drawing.Size(75, 21)
            Me.cmdOK.TabIndex = 5
            Me.cmdOK.Text = "Aceptar"
            '
            'frmOffices
            '
            Me.frmOffices.Controls.Add(Me.chkAllBranch)
            Me.frmOffices.Controls.Add(Me.cboListTravelAgencyBranchs)
            Me.frmOffices.Location = New System.Drawing.Point(1, 237)
            Me.frmOffices.Name = "frmOffices"
            Me.frmOffices.Size = New System.Drawing.Size(364, 82)
            Me.frmOffices.TabIndex = 3
            Me.frmOffices.TabStop = False
            Me.frmOffices.Text = "Sucursales"
            '
            'chkAllBranch
            '
            Me.chkAllBranch.Location = New System.Drawing.Point(17, 22)
            Me.chkAllBranch.Name = "chkAllBranch"
            Me.chkAllBranch.Size = New System.Drawing.Size(168, 22)
            Me.chkAllBranch.TabIndex = 12
            Me.chkAllBranch.Text = "Todas las sucursales"
            '
            'cboListTravelAgencyBranchs
            '
            Me.cboListTravelAgencyBranchs.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.cboListTravelAgencyBranchs.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboListTravelAgencyBranchs.Enabled = False
            Me.cboListTravelAgencyBranchs.Location = New System.Drawing.Point(17, 50)
            Me.cboListTravelAgencyBranchs.Name = "cboListTravelAgencyBranchs"
            Me.cboListTravelAgencyBranchs.Size = New System.Drawing.Size(342, 21)
            Me.cboListTravelAgencyBranchs.TabIndex = 11
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.optUSD)
            Me.GroupBox1.Controls.Add(Me.optCOP)
            Me.GroupBox1.Location = New System.Drawing.Point(2, 380)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(364, 52)
            Me.GroupBox1.TabIndex = 7
            Me.GroupBox1.TabStop = False
            Me.GroupBox1.Text = "Moneda"
            '
            'optUSD
            '
            Me.optUSD.Location = New System.Drawing.Point(182, 19)
            Me.optUSD.Name = "optUSD"
            Me.optUSD.Size = New System.Drawing.Size(72, 22)
            Me.optUSD.TabIndex = 1
            Me.optUSD.Text = "Dólares"
            '
            'optCOP
            '
            Me.optCOP.Checked = True
            Me.optCOP.Location = New System.Drawing.Point(16, 22)
            Me.optCOP.Name = "optCOP"
            Me.optCOP.Size = New System.Drawing.Size(72, 22)
            Me.optCOP.TabIndex = 0
            Me.optCOP.TabStop = True
            Me.optCOP.Text = "Pesos"
            '
            'frmDestiny
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.GroupBox1)
            Me.Controls.Add(Me.cmdOK)
            Me.Controls.Add(Me.fraCustomer)
            Me.Controls.Add(Me.frmOffices)
            Me.Controls.Add(Me.fraFromDate)
            Me.Controls.Add(Me.frdDestiny)
            Me.Name = "frmDestiny"
            Me.Size = New System.Drawing.Size(369, 471)
            Me.Controls.SetChildIndex(Me.frdDestiny, 0)
            Me.Controls.SetChildIndex(Me.fraFromDate, 0)
            Me.Controls.SetChildIndex(Me.frmOffices, 0)
            Me.Controls.SetChildIndex(Me.fraCustomer, 0)
            Me.Controls.SetChildIndex(Me.cmdOK, 0)
            Me.Controls.SetChildIndex(Me.GroupBox1, 0)
            Me.frdDestiny.ResumeLayout(False)
            Me.fraFromDate.ResumeLayout(False)
            Me.fraFromDate.PerformLayout()
            Me.fraCustomer.ResumeLayout(False)
            Me.fraCustomer.PerformLayout()
            Me.frmOffices.ResumeLayout(False)
            Me.GroupBox1.ResumeLayout(False)
            Me.ResumeLayout(False)

        End Sub

#End Region

        Dim objParameters As Collection

        Private Sub frmDestiny_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)

            Call gTlbSaveToolBarState(Me.Name)

            Call gLoadComboBoxWithBasicTables("Destinations", Me.cboListFromDestiny)
            Call mLoadTravelAgencyBranches()
            Me.txtCustomerName.Tag = 0
            Me.dtFromDate.Value = Now
            Me.dtEvenDate.Value = Now
            Me.chkAllDestiny.Checked = True
            Me.chkAllCustomer.Checked = True
            Me.chkAllBranch.Checked = True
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
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub

        'Private Sub frmDestiny_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        '    Call gTlbRestoreToolBarState(Me.Name)
        'End Sub

        'Private Sub frmDestiny_Deactivate(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Deactivate
        '    Call gTlbActivateNavigation()
        '    Call gTlbActivatedEdition()
        'End Sub

        Private Sub cmdSearchFromCustomer_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSearchFromCustomer.Click
            Dim objFormSerachCustomer As New frmCustomerSearch
            Dim objCustomer As Customer.clsCustomer

            objFormSerachCustomer.ThirdPartyTypeID = 1
            objFormSerachCustomer.LastName = True

            objFormSerachCustomer.ShowDialog()

            If objFormSerachCustomer.OK = True Then
                objCustomer = objFormSerachCustomer.Customer
                Me.txtCustomerDocument.Text = objCustomer.ThirdParty.DocumentNumber
                Me.txtCustomerName.Text =  IIf(objCustomer.ThirdParty.DocumentTypeID <> 4, objCustomer.ThirdParty.FirstName & " " & objCustomer.ThirdParty.LastName, objCustomer.ThirdParty.FirstName)
                Me.txtCustomerName.Tag = objCustomer.ThirdPartyID
            Else
                Me.txtCustomerDocument.Text = ""
                Me.txtCustomerName.Text = ""
                Me.txtCustomerName.Tag = 0
            End If

            objFormSerachCustomer = Nothing

        End Sub

        Private Sub cmdOK_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdOK.Click

            Dim vCustomerId As Integer = Me.txtCustomerName.Tag
            If chkAllCustomer.Checked Then
                vCustomerId = 0
            Else
                If vCustomerId = 0 Then
                    MessageBox.Show("Debe seleccionar un cliente", "Seleccione cliente", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If
            End If

            Dim vDestinationId As Integer
            If Me.chkAllDestiny.Checked Then
                vDestinationId = 0
            Else
                vDestinationId = Me.cboListFromDestiny.SelectedValue
            End If

            Dim vBranchId As Integer
            If Me.chkAllBranch.Checked Then
                vBranchId = 0
            Else
                vBranchId = Me.cboListTravelAgencyBranchs.SelectedValue
            End If

            Me.Cursor = System.Windows.Forms.Cursors.WaitCursor
            Try
                Dim objDatabase As New DataBaseCompV2.clsDbOperation

                objDatabase.SPName = "sp_ReadInvoiceDetail"

                Dim strNomInforme As String
                strNomInforme = "\Reports\Sales\rptDestination.rpt"

                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
                objParameters = New Collection

                AddParameter("@InitialDate", DbType.DateTime, Me.dtFromDate.Value, ParameterDirection.Input)
                AddParameter("@FinalDate", DbType.DateTime, Me.dtEvenDate.Value, ParameterDirection.Input)
                AddParameter("@cusThirdPartyId", DbType.Int32, vCustomerId, ParameterDirection.Input)
                AddParameter("@TravelAgencyBranchId", DbType.Int32, vBranchId, ParameterDirection.Input)
                AddParameter("@DestinationId", DbType.Int32, vDestinationId, ParameterDirection.Input)



                If objDatabase.ExecuteSP(objParameters) Then

                    Dim dsClientesCC As DataSet
                    dsClientesCC = objDatabase.Dataset

                    Dim rptReport As New Integra_Report.Integra_report.ReportDocument
                    Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table

                    rptReport.Load(Application.StartupPath & strNomInforme)
                    rptReport.SetParameterValue("InitialDate", Me.dtFromDate.Value)
                    rptReport.SetParameterValue("FinalDate", Me.dtEvenDate.Value)
                    rptReport.SetParameterValue("COPCoin", Me.optCOP.Checked)
                    rptReport.SetParameterValue("Agency", gstrtravelAgencyName)

                    tbCurrent = rptReport.Database.Tables(0)
                    tbCurrent.SetDataSource(dsClientesCC.Tables(0))

                    Dim objfrmReportView As frmReportView
                    objfrmReportView = New frmReportView
                    objfrmReportView.Tittle = Me.Tittle
                    objfrmReportView.Source = rptReport
                    objfrmReportView.WindowState = FormWindowState.Maximized

                    objfrmReportView.Show()
                    objfrmReportView = Nothing

                    dsClientesCC = Nothing

                Else
                    MsgBox("Error al generar el reporte " & _
                            objDatabase.ErrorNumber.ToString & _
                            objDatabase.ErrorDescription)
                End If
            Catch ex As Exception
                MsgBox("Error al generar reporte " & ex.Message, MsgBoxStyle.Critical)
            End Try
            Me.Cursor = System.Windows.Forms.Cursors.Default


        End Sub


        Private Sub chkAllDestiny_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkAllDestiny.CheckedChanged
            Me.cboListFromDestiny.Enabled = Not (Me.chkAllDestiny.Checked)
        End Sub



        Private Sub txtCustomerDocument_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtCustomerDocument.Leave
            Dim objCustomer As Customer.clsCustomer

            If Len(txtCustomerDocument.Text) > 2 Then
                objCustomer = New Customer.clsCustomer
                Try
                    With objCustomer
                        .UdlFileName = gstrBackOfficeUDLName
                        .ThirdParty.TravelAgencyBranchID = gintTravelAgencyBranchID
                        .ThirdParty.DocumentNumber = Me.txtCustomerDocument.Text
                        .ThirdParty.FirstName = "%"
                        .ThirdParty.LastName = "%"


                        If .Load() Then
                            Me.txtCustomerName.Tag = objCustomer.ThirdParty.ID
                            Me.txtCustomerName.Text =  IIf(objCustomer.ThirdParty.DocumentTypeID <> 4, objCustomer.ThirdParty.FirstName & " " & objCustomer.ThirdParty.LastName, objCustomer.ThirdParty.FirstName)
                            Me.txtCustomerDocument.Text = objCustomer.ThirdParty.DocumentNumber
                        End If
                    End With
                Catch ex As Exception
                    objCustomer = Nothing
                End Try
            End If

        End Sub

        Private Sub chkAllCustomer_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkAllCustomer.CheckedChanged
            Me.txtCustomerDocument.Enabled = Not (Me.chkAllCustomer.Checked)
            Me.cmdSearchFromCustomer.Enabled = Not (Me.chkAllCustomer.Checked)
        End Sub


        Private Sub chkAllBranch_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkAllBranch.CheckedChanged
            Me.cboListTravelAgencyBranchs.Enabled = Not (Me.chkAllBranch.Checked)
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


