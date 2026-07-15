Imports CrystalDecisions.CrystalReports.Engine
Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.IO

Namespace Treasury_IO
    Public Class frmNumberDeposit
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
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents cmdOk As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cboListTravelAgencyBranchs As System.Windows.Forms.ComboBox
        Friend WithEvents Label3 As System.Windows.Forms.Label
        Friend WithEvents lblCliente As System.Windows.Forms.Label
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents Label5 As System.Windows.Forms.Label
        Friend WithEvents cmdSearch As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents lblThirdPartyName As System.Windows.Forms.Label
        Friend WithEvents chkAll As System.Windows.Forms.CheckBox
        Friend WithEvents datFechaFinal As System.Windows.Forms.DateTimePicker
        Friend WithEvents datFechaInicial As System.Windows.Forms.DateTimePicker
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmNumberDeposit))
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.datFechaFinal = New System.Windows.Forms.DateTimePicker()
            Me.cmdSearch = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.Label5 = New IntegraMenuUserC.uscLabel()
            Me.chkAll = New System.Windows.Forms.CheckBox()
            Me.lblThirdPartyName = New IntegraMenuUserC.uscLabel()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.lblCliente = New IntegraMenuUserC.uscLabel()
            Me.cboListTravelAgencyBranchs = New System.Windows.Forms.ComboBox()
            Me.Label3 = New IntegraMenuUserC.uscLabel()
            Me.datFechaInicial = New System.Windows.Forms.DateTimePicker()
            Me.cmdOk = New IntegraMenuUserC.uscIntegraBoton(True)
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
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.datFechaFinal)
            Me.GroupBox1.Controls.Add(Me.cmdSearch)
            Me.GroupBox1.Controls.Add(Me.Label5)
            Me.GroupBox1.Controls.Add(Me.chkAll)
            Me.GroupBox1.Controls.Add(Me.lblThirdPartyName)
            Me.GroupBox1.Controls.Add(Me.Label2)
            Me.GroupBox1.Controls.Add(Me.lblCliente)
            Me.GroupBox1.Controls.Add(Me.cboListTravelAgencyBranchs)
            Me.GroupBox1.Controls.Add(Me.Label3)
            Me.GroupBox1.Controls.Add(Me.datFechaInicial)
            Me.GroupBox1.Location = New System.Drawing.Point(3, 56)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(565, 157)
            Me.GroupBox1.TabIndex = 0
            Me.GroupBox1.TabStop = False
            '
            'datFechaFinal
            '
            Me.datFechaFinal.CustomFormat = "dd/MM/yyyy"
            Me.datFechaFinal.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.datFechaFinal.Location = New System.Drawing.Point(102, 18)
            Me.datFechaFinal.Name = "datFechaFinal"
            Me.datFechaFinal.Size = New System.Drawing.Size(101, 20)
            Me.datFechaFinal.TabIndex = 13
            '
            'cmdSearch
            '
            Me.cmdSearch.Location = New System.Drawing.Point(446, 71)
            Me.cmdSearch.Name = "cmdSearch"
            Me.cmdSearch.Size = New System.Drawing.Size(24, 24)
            Me.cmdSearch.TabIndex = 11
            Me.cmdSearch.Text = "..."
            '
            'Label5
            '
            Me.Label5.AutoSize = True
            Me.Label5.Location = New System.Drawing.Point(13, 24)
            Me.Label5.Name = "Label5"
            Me.Label5.Size = New System.Drawing.Size(83, 13)
            Me.Label5.TabIndex = 9
            Me.Label5.Text = "Fecha de Corte:"
            '
            'chkAll
            '
            Me.chkAll.Checked = True
            Me.chkAll.CheckState = System.Windows.Forms.CheckState.Checked
            Me.chkAll.Location = New System.Drawing.Point(490, 71)
            Me.chkAll.Name = "chkAll"
            Me.chkAll.Size = New System.Drawing.Size(56, 24)
            Me.chkAll.TabIndex = 8
            Me.chkAll.Text = "Todos"
            '
            'lblThirdPartyName
            '
            Me.lblThirdPartyName.Location = New System.Drawing.Point(102, 75)
            Me.lblThirdPartyName.Name = "lblThirdPartyName"
            Me.lblThirdPartyName.Size = New System.Drawing.Size(338, 44)
            Me.lblThirdPartyName.TabIndex = 7
            '
            'Label2
            '
            Me.Label2.AutoSize = True
            Me.Label2.Location = New System.Drawing.Point(13, 128)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(70, 13)
            Me.Label2.TabIndex = 6
            Me.Label2.Text = "Fecha Inicial:"
            Me.Label2.Visible = False
            '
            'lblCliente
            '
            Me.lblCliente.AutoSize = True
            Me.lblCliente.Location = New System.Drawing.Point(13, 75)
            Me.lblCliente.Name = "lblCliente"
            Me.lblCliente.Size = New System.Drawing.Size(42, 13)
            Me.lblCliente.TabIndex = 5
            Me.lblCliente.Text = "Cliente:"
            '
            'cboListTravelAgencyBranchs
            '
            Me.cboListTravelAgencyBranchs.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboListTravelAgencyBranchs.Enabled = False
            Me.cboListTravelAgencyBranchs.Location = New System.Drawing.Point(102, 44)
            Me.cboListTravelAgencyBranchs.Name = "cboListTravelAgencyBranchs"
            Me.cboListTravelAgencyBranchs.Size = New System.Drawing.Size(350, 21)
            Me.cboListTravelAgencyBranchs.TabIndex = 1
            '
            'Label3
            '
            Me.Label3.AutoSize = True
            Me.Label3.Location = New System.Drawing.Point(13, 47)
            Me.Label3.Name = "Label3"
            Me.Label3.Size = New System.Drawing.Size(51, 13)
            Me.Label3.TabIndex = 4
            Me.Label3.Text = "Sucursal:"
            '
            'datFechaInicial
            '
            Me.datFechaInicial.CustomFormat = "dd/MM/yyyy"
            Me.datFechaInicial.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.datFechaInicial.Location = New System.Drawing.Point(102, 122)
            Me.datFechaInicial.Name = "datFechaInicial"
            Me.datFechaInicial.Size = New System.Drawing.Size(101, 20)
            Me.datFechaInicial.TabIndex = 12
            Me.datFechaInicial.Visible = False
            '
            'cmdOk
            '
            Me.cmdOk.Location = New System.Drawing.Point(493, 219)
            Me.cmdOk.Name = "cmdOk"
            Me.cmdOk.Size = New System.Drawing.Size(75, 23)
            Me.cmdOk.TabIndex = 5
            Me.cmdOk.Text = "Aceptar"
            '
            'frmNumberDeposit
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.cmdOk)
            Me.Controls.Add(Me.GroupBox1)
            Me.Name = "frmNumberDeposit"
            Me.Size = New System.Drawing.Size(584, 267)
            Me.Controls.SetChildIndex(Me.GroupBox1, 0)
            Me.Controls.SetChildIndex(Me.cmdOk, 0)
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

#End Region
#Region "Variables"
        Private mintThirdPartyID As Integer
        Private objParameters As Collection
#End Region

#Region "Property "
        Public Property ThirdPartyID() As Integer
            Get
                Return mintThirdPartyID
            End Get
            Set(ByVal Value As Integer)
                mintThirdPartyID = Value
            End Set
        End Property
#End Region




        Private Sub frmNumberDeposit_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            If Me.ThirdPartyID = 1 Then
                Me.Text = "Reporte Depósito de Cliente"
                Me.lblCliente.Text = "Cliente:"
            Else
                Me.Text = "Reporte Depósito de Proveedor"
                Me.lblCliente.Text = "Proveedor:"
            End If

            Me.lblThirdPartyName.Text = ""
            Me.lblThirdPartyName.Tag = 0

            Call mLoadTravelAgencyBranches()

            gTlbDeActivateNavigation()
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)

            gTlbSaveToolBarState(Me.Name)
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
            Me.cboListTravelAgencyBranchs.SelectedIndex = 0
        End Sub

        Private Sub cmdOk_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdOk.Click
            Dim rptReport As New Integra_Report.Integra_report.ReportDocument
            Dim oCrParam As New CrystalDecisions.Shared.ParameterField
            Dim objfrmReportView As frmReportView
            Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table
            Dim dsInforme As DataSet
            Dim objDatabase As New DataBaseCompV2.clsDbOperation

            Try
                If mValidate() = True Then
                    objDatabase.SPName = "sp_ReportDepositNumber"

                    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
                    objParameters = New Collection

                    AddParameter("@intTravelAgencyBranchID", DbType.Int32, Me.cboListTravelAgencyBranchs.SelectedValue, ParameterDirection.Input)
                    AddParameter("@intThridPartyTypeID", DbType.Int32, Me.ThirdPartyID, ParameterDirection.Input)
                    AddParameter("@datFechaInicial", DbType.String, Format(Me.datFechaInicial.Value, "MM/dd/yyyy"), ParameterDirection.Input)
                    AddParameter("@datFechaFinal", DbType.String, Format(Me.datFechaFinal.Value, "MM/dd/yyyy"), ParameterDirection.Input)
                    'AddParameter("@datFechaInicial", DbType.String, Me.datFechaInicial.Value.ToString(), ParameterDirection.Input)
                    'AddParameter("@datFechaFinal", DbType.String, Me.datFechaFinal.Value.ToString(), ParameterDirection.Input)
                    'AddParameter("@datFechaFinal", DbType.String, Format(Me.datFechaFinal.Value, "dd/MM/yyyy"), ParameterDirection.Input)
                    If Me.chkAll.Checked = True Then
                        AddParameter("@intThirdPartyID", DbType.Int32, 0, ParameterDirection.Input)
                    Else
                        AddParameter("@intThirdPartyID", DbType.Int32, Me.lblThirdPartyName.Tag, ParameterDirection.Input)
                    End If

                    If objDatabase.ExecuteSP(objParameters) Then
                        dsInforme = objDatabase.Dataset

                        rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Treasury\rptDepositNumber.rpt")

                        tbCurrent = rptReport.Database.Tables(0)
                        tbCurrent.SetDataSource(dsInforme.Tables(0))

                        objfrmReportView = New frmReportView
                        'objfrmReportView.MdiParent = Me.MdiParent
                        objfrmReportView.Source = rptReport
                        objfrmReportView.Show()
                    Else
                        MessageBox.Show(objDatabase.ErrorNumber.ToString & Space(2) & objDatabase.ErrorDescription, "Tesoreria", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    End If
                End If
            Catch ex As Exception
                MessageBox.Show("Imposible Generar Reporte", "Tesoreria", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try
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
                Case 9 'Delete
                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub

        'Private Sub frmNumberDeposit_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        '    Call gTlbRestoreToolBarState(Me.Name)
        'End Sub

        'Private Sub frmNumberDeposit_Deactivate(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Deactivate
        '    Call gTlbActivateNavigation()
        '    Call gTlbActivatedEdition()
        'End Sub

        Private Function mValidate() As Boolean
            mValidate = True

            If Me.chkAll.Checked = False Then
                If Me.lblThirdPartyName.Tag = 0 Then
                    If Me.ThirdPartyID = 1 Then
                        MessageBox.Show("Debe Selecionar un Cliente!!", "Depositos", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Else
                        MessageBox.Show("Debe Selecionar un Proveedor!!", "Depositos", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    End If
                    mValidate = False
                    Exit Function
                End If
            End If
        End Function

        Private Sub cmdSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSearch.Click
            If Me.ThirdPartyID = 1 Then
                Call mSearchCustomer()
            Else
                Call mSearchSupplier()
            End If
        End Sub

        Private Sub mSearchCustomer()
            Dim objSearch As New frmCustomerForDepositsSearch
            Try
                objSearch.ThirdPartyTypeID = Me.ThirdPartyID
                objSearch.ShowDialog()

                If objSearch.OK = True Then
                    Me.lblThirdPartyName.Text = objSearch.ThirdPartyName
                    Me.lblThirdPartyName.Tag = objSearch.Customer.ThirdPartyID
                Else
                    Me.lblThirdPartyName.Text = ""
                    Me.lblThirdPartyName.Tag = 0
                End If
            Catch ex As Exception
                MsgBox(ex.ToString)
            Finally
                objSearch = Nothing
            End Try
        End Sub

        Private Sub mSearchSupplier()
            Dim objSearch As New frmCustomerForDepositsSearch
            Try
                objSearch.ThirdPartyTypeID = Me.ThirdPartyID
                objSearch.ShowDialog()

                If objSearch.OK = True Then
                    Me.lblThirdPartyName.Text = objSearch.ThirdPartyName
                    Me.lblThirdPartyName.Tag = objSearch.Supplier.ThirdPartyID
                Else
                    Me.lblThirdPartyName.Text = ""
                    Me.lblThirdPartyName.Tag = 0
                End If
            Catch ex As Exception
                MsgBox(ex.ToString)
            Finally
                objSearch = Nothing
            End Try
        End Sub

        Private Sub chkAll_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAll.CheckedChanged
            If Me.chkAll.Checked = True Then
                Me.cmdSearch.Enabled = False
                Me.lblThirdPartyName.Text = ""
                Me.lblThirdPartyName.Tag = 0
            Else
                Me.cmdSearch.Enabled = True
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
    End Class
End Namespace

