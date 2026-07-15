Imports CrystalDecisions.CrystalReports.Engine
Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports Treasury_IO.Treasury_IO
Imports System.IO

Namespace Reports
    Public Class FrmRotacionCartera
        Inherits IntegraMenuUserC.ucIntegraBase
        Public Event Desechar(ByVal TagID As Integer)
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
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents BttnOK As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdSearch As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents Label5 As System.Windows.Forms.Label
        Friend WithEvents chkAll As System.Windows.Forms.CheckBox
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents lblCliente As System.Windows.Forms.Label
        Friend WithEvents cboListTravelAgencyBranchs As System.Windows.Forms.ComboBox
        Friend WithEvents Label3 As System.Windows.Forms.Label
        Friend WithEvents DtFechaIni As System.Windows.Forms.DateTimePicker
        Friend WithEvents DtFechaFin As System.Windows.Forms.DateTimePicker
        Friend WithEvents TxtThirdPartyName As System.Windows.Forms.TextBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmRotacionCartera))
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.TxtThirdPartyName = New System.Windows.Forms.TextBox()
            Me.DtFechaFin = New System.Windows.Forms.DateTimePicker()
            Me.DtFechaIni = New System.Windows.Forms.DateTimePicker()
            Me.cboListTravelAgencyBranchs = New System.Windows.Forms.ComboBox()
            Me.Label3 = New IntegraMenuUserC.uscLabel()
            Me.cmdSearch = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.Label5 = New IntegraMenuUserC.uscLabel()
            Me.chkAll = New System.Windows.Forms.CheckBox()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.lblCliente = New IntegraMenuUserC.uscLabel()
            Me.BttnOK = New IntegraMenuUserC.uscIntegraBoton(True)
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
            Me.GroupBox1.Controls.Add(Me.TxtThirdPartyName)
            Me.GroupBox1.Controls.Add(Me.DtFechaFin)
            Me.GroupBox1.Controls.Add(Me.DtFechaIni)
            Me.GroupBox1.Controls.Add(Me.cboListTravelAgencyBranchs)
            Me.GroupBox1.Controls.Add(Me.Label3)
            Me.GroupBox1.Controls.Add(Me.cmdSearch)
            Me.GroupBox1.Controls.Add(Me.Label5)
            Me.GroupBox1.Controls.Add(Me.chkAll)
            Me.GroupBox1.Controls.Add(Me.Label2)
            Me.GroupBox1.Controls.Add(Me.lblCliente)
            Me.GroupBox1.Location = New System.Drawing.Point(3, 57)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(382, 104)
            Me.GroupBox1.TabIndex = 0
            Me.GroupBox1.TabStop = False
            '
            'TxtThirdPartyName
            '
            Me.TxtThirdPartyName.Location = New System.Drawing.Point(81, 22)
            Me.TxtThirdPartyName.Name = "TxtThirdPartyName"
            Me.TxtThirdPartyName.Size = New System.Drawing.Size(184, 20)
            Me.TxtThirdPartyName.TabIndex = 26
            '
            'DtFechaFin
            '
            Me.DtFechaFin.CustomFormat = "dd/MM/yyyy"
            Me.DtFechaFin.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
            Me.DtFechaFin.Location = New System.Drawing.Point(262, 48)
            Me.DtFechaFin.Name = "DtFechaFin"
            Me.DtFechaFin.Size = New System.Drawing.Size(114, 20)
            Me.DtFechaFin.TabIndex = 25
            '
            'DtFechaIni
            '
            Me.DtFechaIni.CustomFormat = "dd/MM/yyyy"
            Me.DtFechaIni.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
            Me.DtFechaIni.Location = New System.Drawing.Point(81, 48)
            Me.DtFechaIni.Name = "DtFechaIni"
            Me.DtFechaIni.Size = New System.Drawing.Size(104, 20)
            Me.DtFechaIni.TabIndex = 24
            '
            'cboListTravelAgencyBranchs
            '
            Me.cboListTravelAgencyBranchs.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboListTravelAgencyBranchs.Location = New System.Drawing.Point(81, 74)
            Me.cboListTravelAgencyBranchs.Name = "cboListTravelAgencyBranchs"
            Me.cboListTravelAgencyBranchs.Size = New System.Drawing.Size(295, 21)
            Me.cboListTravelAgencyBranchs.TabIndex = 22
            '
            'Label3
            '
            Me.Label3.AutoSize = True
            Me.Label3.Location = New System.Drawing.Point(6, 77)
            Me.Label3.Name = "Label3"
            Me.Label3.Size = New System.Drawing.Size(51, 13)
            Me.Label3.TabIndex = 23
            Me.Label3.Text = "Sucursal:"
            '
            'cmdSearch
            '
            Me.cmdSearch.Location = New System.Drawing.Point(271, 20)
            Me.cmdSearch.Name = "cmdSearch"
            Me.cmdSearch.Size = New System.Drawing.Size(24, 22)
            Me.cmdSearch.TabIndex = 19
            Me.cmdSearch.Text = "..."
            '
            'Label5
            '
            Me.Label5.AutoSize = True
            Me.Label5.Location = New System.Drawing.Point(191, 54)
            Me.Label5.Name = "Label5"
            Me.Label5.Size = New System.Drawing.Size(65, 13)
            Me.Label5.TabIndex = 18
            Me.Label5.Text = "Fecha Final:"
            '
            'chkAll
            '
            Me.chkAll.Checked = True
            Me.chkAll.CheckState = System.Windows.Forms.CheckState.Checked
            Me.chkAll.Location = New System.Drawing.Point(312, 22)
            Me.chkAll.Name = "chkAll"
            Me.chkAll.Size = New System.Drawing.Size(64, 22)
            Me.chkAll.TabIndex = 17
            Me.chkAll.Text = "Todos"
            '
            'Label2
            '
            Me.Label2.AutoSize = True
            Me.Label2.Location = New System.Drawing.Point(6, 55)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(70, 13)
            Me.Label2.TabIndex = 15
            Me.Label2.Text = "Fecha Inicial:"
            '
            'lblCliente
            '
            Me.lblCliente.AutoSize = True
            Me.lblCliente.Location = New System.Drawing.Point(6, 26)
            Me.lblCliente.Name = "lblCliente"
            Me.lblCliente.Size = New System.Drawing.Size(42, 13)
            Me.lblCliente.TabIndex = 14
            Me.lblCliente.Text = "Cliente:"
            '
            'BttnOK
            '
            Me.BttnOK.Location = New System.Drawing.Point(314, 171)
            Me.BttnOK.Name = "BttnOK"
            Me.BttnOK.Size = New System.Drawing.Size(68, 21)
            Me.BttnOK.TabIndex = 1
            Me.BttnOK.Text = "Aceptar"
            '
            'FrmRotacionCartera
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.BttnOK)
            Me.Controls.Add(Me.GroupBox1)
            Me.Name = "FrmRotacionCartera"
            Me.Size = New System.Drawing.Size(388, 196)
            Me.Controls.SetChildIndex(Me.GroupBox1, 0)
            Me.Controls.SetChildIndex(Me.BttnOK, 0)
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

#End Region

#Region "Variables"
        Private objParameters As Collection
#End Region

        Private Sub FrmRotacionCartera_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Me.TxtThirdPartyName.Text = ""
            Me.TxtThirdPartyName.Tag = 0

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

            'If gcolTravelAgencyBranches.Count > 1 Then
            ' drRow = dtDataTable.NewRow
            'drRow("ID") = 0
            'drRow("Name") = "Todas"
            'dtDataTable.Rows.Add(drRow)

            'Me.cboListTravelAgencyBranchs.Enabled = True
            'End If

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

        'Private Sub FrmRotacionCartera_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        '    Call gTlbRestoreToolBarState(Me.Name)
        'End Sub

        'Private Sub FrmRotacionCartera_Deactivate(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Deactivate
        '    Call gTlbActivateNavigation()
        '    Call gTlbActivatedEdition()
        'End Sub

        Private Function mValidate() As Boolean
            mValidate = True

            If Me.chkAll.Checked = False Then
                If Me.TxtThirdPartyName.Tag = 0 Then
                    MessageBox.Show("Debe Selecionar un Cliente!!", "Rotación Cartera", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    mValidate = False
                End If

                Exit Function
            End If

        End Function

        Private Sub cmdSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSearch.Click
            Call mSearchCustomer()
        End Sub

        Private Sub mSearchCustomer()
            Dim objSearch As New frmCustomerForDepositsSearch
            Try
                objSearch.ThirdPartyTypeID = 1
                objSearch.ShowDialog()

                If objSearch.OK = True Then
                    Me.TxtThirdPartyName.Text = objSearch.ThirdPartyName
                    Me.TxtThirdPartyName.Tag = objSearch.Customer.ThirdPartyID
                Else
                    Me.TxtThirdPartyName.Text = ""
                    Me.TxtThirdPartyName.Tag = 0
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
                Me.TxtThirdPartyName.Text = ""
                Me.TxtThirdPartyName.Enabled = False
                Me.TxtThirdPartyName.Tag = 0
            Else
                Me.cmdSearch.Enabled = True
                Me.TxtThirdPartyName.Enabled = True
            End If
        End Sub




        Private Sub BttnOK_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BttnOK.Click

            Dim objDatabase As New DataBaseCompV2.clsDbOperation

            objDatabase.SPName = "sp_RotacionDeCartera"

            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            objParameters = New Collection

            AddParameter("@TravelAgyBranchId", DbType.Int32, Me.cboListTravelAgencyBranchs.SelectedValue, ParameterDirection.Input)
            AddParameter("@datFechaInicial", DbType.DateTime, Me.DtFechaIni.Value, ParameterDirection.Input)
            AddParameter("@datFechaFinal", DbType.DateTime, Me.DtFechaFin.Value, ParameterDirection.Input)

            If Me.chkAll.Checked = True Then
                AddParameter("@intThirdPartyID", DbType.Int32, 0, ParameterDirection.Input)

            Else
                If Me.TxtThirdPartyName.Tag = 0 Then
                    MessageBox.Show("Debe Selecionar un Cliente!!", "Rotación Cartera", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Exit Sub
                Else
                    AddParameter("@intThirdPartyID", DbType.Int32, Me.TxtThirdPartyName.Tag, ParameterDirection.Input)
                End If

            End If

            AddParameter("@TravelAgyBranchName", DbType.String, gstrtravelAgencyName, ParameterDirection.Input)



            If objDatabase.ExecuteSP(objParameters) Then

                Dim dsOperation As DataSet
                dsOperation = objDatabase.Dataset

                Dim rptReport As New Integra_Report.Integra_report.ReportDocument
                Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table

                rptReport.Load( _
                    Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Cartera\RotacionCartera.rpt")

                rptReport.SetParameterValue("FchDesde", Me.DtFechaIni.Value)
                rptReport.SetParameterValue("FchHasta", Me.DtFechaFin.Value)

                tbCurrent = rptReport.Database.Tables(0)
                tbCurrent.SetDataSource(dsOperation.Tables(0))

                Dim objfrmReportView As frmReportView  'cambiar y abajo el report
                objfrmReportView = New frmReportView
                objfrmReportView.Tittle = Me.Tittle
                objfrmReportView.Source = rptReport
                objfrmReportView.Show()
                objfrmReportView = Nothing


                dsOperation = Nothing

            Else

                MsgBox("Error al generar el reporte " & _
                        objDatabase.ErrorNumber.ToString & _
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
