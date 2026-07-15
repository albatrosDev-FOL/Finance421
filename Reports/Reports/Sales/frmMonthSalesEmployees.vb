Imports DB_Component_V2
Imports CrystalDecisions.CrystalReports.Engine
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.IO

Namespace Reports
    Public Class frmMonthSalesEmployees
        ' Inherits IntegraMenuUserC.IntegraForm
        Inherits IntegraMenuUserC.ContainerUF
        Dim IdCustomer As Integer
        Dim IdTravelAgencyBranch As Integer
        Dim intBranchID As Integer
        Dim Comentario As String
        Dim oparams As Collection
        Dim TypeEmployee As Integer
        Private dsFormts As DataSet
        Private frmPrim As frmMain
        Public Report As String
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
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents btnCancelar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents btnConfirma As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents Label4 As System.Windows.Forms.Label
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents dtpDateIni As System.Windows.Forms.DateTimePicker
        Friend WithEvents dtpDateEnd As System.Windows.Forms.DateTimePicker
        Friend WithEvents CmbTravelAgencyBranch As System.Windows.Forms.ComboBox
        Friend WithEvents ChkAllTravelAgencyBranches As System.Windows.Forms.CheckBox
        Friend WithEvents grpBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents chkAll As System.Windows.Forms.CheckBox
        Friend WithEvents rdbnTiqueteador As System.Windows.Forms.RadioButton
        Friend WithEvents rdbtnVendedor As System.Windows.Forms.RadioButton
        Friend WithEvents lblEmployed As System.Windows.Forms.Label
        Friend WithEvents txtEmployed As System.Windows.Forms.TextBox
        Friend WithEvents btnFindEmployed As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents lblNameEmployed As System.Windows.Forms.Label

        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmMonthSalesEmployees))
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.dtpDateIni = New System.Windows.Forms.DateTimePicker()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.dtpDateEnd = New System.Windows.Forms.DateTimePicker()
            Me.ChkAllTravelAgencyBranches = New System.Windows.Forms.CheckBox()
            Me.CmbTravelAgencyBranch = New System.Windows.Forms.ComboBox()
            Me.Label4 = New IntegraMenuUserC.uscLabel()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.btnCancelar = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.btnConfirma = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.grpBox2 = New System.Windows.Forms.GroupBox()
            Me.chkAll = New System.Windows.Forms.CheckBox()
            Me.rdbnTiqueteador = New System.Windows.Forms.RadioButton()
            Me.rdbtnVendedor = New System.Windows.Forms.RadioButton()
            Me.lblEmployed = New IntegraMenuUserC.uscLabel()
            Me.txtEmployed = New System.Windows.Forms.TextBox()
            Me.btnFindEmployed = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.lblNameEmployed = New IntegraMenuUserC.uscLabel()
            Me.GroupBox1.SuspendLayout()
            Me.grpBox2.SuspendLayout()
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
            'Label1
            '
            Me.Label1.Location = New System.Drawing.Point(24, 24)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(72, 17)
            Me.Label1.TabIndex = 0
            Me.Label1.Text = "Fecha inicial:"
            '
            'dtpDateIni
            '
            Me.dtpDateIni.CustomFormat = "dd/MM/yyyy"
            Me.dtpDateIni.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpDateIni.Location = New System.Drawing.Point(96, 18)
            Me.dtpDateIni.Name = "dtpDateIni"
            Me.dtpDateIni.Size = New System.Drawing.Size(144, 20)
            Me.dtpDateIni.TabIndex = 1
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.dtpDateEnd)
            Me.GroupBox1.Controls.Add(Me.ChkAllTravelAgencyBranches)
            Me.GroupBox1.Controls.Add(Me.CmbTravelAgencyBranch)
            Me.GroupBox1.Controls.Add(Me.dtpDateIni)
            Me.GroupBox1.Controls.Add(Me.Label4)
            Me.GroupBox1.Controls.Add(Me.Label1)
            Me.GroupBox1.Controls.Add(Me.Label2)
            Me.GroupBox1.Location = New System.Drawing.Point(3, 53)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(360, 104)
            Me.GroupBox1.TabIndex = 4
            Me.GroupBox1.TabStop = False
            '
            'dtpDateEnd
            '
            Me.dtpDateEnd.CustomFormat = "dd/MM/yyyy"
            Me.dtpDateEnd.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpDateEnd.Location = New System.Drawing.Point(96, 44)
            Me.dtpDateEnd.Name = "dtpDateEnd"
            Me.dtpDateEnd.Size = New System.Drawing.Size(144, 20)
            Me.dtpDateEnd.TabIndex = 21
            '
            'ChkAllTravelAgencyBranches
            '
            Me.ChkAllTravelAgencyBranches.Checked = True
            Me.ChkAllTravelAgencyBranches.CheckState = System.Windows.Forms.CheckState.Checked
            Me.ChkAllTravelAgencyBranches.Location = New System.Drawing.Point(283, 72)
            Me.ChkAllTravelAgencyBranches.Name = "ChkAllTravelAgencyBranches"
            Me.ChkAllTravelAgencyBranches.Size = New System.Drawing.Size(56, 16)
            Me.ChkAllTravelAgencyBranches.TabIndex = 20
            Me.ChkAllTravelAgencyBranches.Text = "Todas"
            '
            'CmbTravelAgencyBranch
            '
            Me.CmbTravelAgencyBranch.Enabled = False
            Me.CmbTravelAgencyBranch.Location = New System.Drawing.Point(96, 70)
            Me.CmbTravelAgencyBranch.Name = "CmbTravelAgencyBranch"
            Me.CmbTravelAgencyBranch.Size = New System.Drawing.Size(144, 21)
            Me.CmbTravelAgencyBranch.TabIndex = 18
            '
            'Label4
            '
            Me.Label4.Location = New System.Drawing.Point(24, 73)
            Me.Label4.Name = "Label4"
            Me.Label4.Size = New System.Drawing.Size(56, 16)
            Me.Label4.TabIndex = 19
            Me.Label4.Text = "Sucursal:"
            '
            'Label2
            '
            Me.Label2.Location = New System.Drawing.Point(24, 48)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(66, 16)
            Me.Label2.TabIndex = 17
            Me.Label2.Text = "Fecha final:"
            '
            'btnCancelar
            '
            Me.btnCancelar.Location = New System.Drawing.Point(324, 300)
            Me.btnCancelar.Name = "btnCancelar"
            Me.btnCancelar.Size = New System.Drawing.Size(64, 23)
            Me.btnCancelar.TabIndex = 21
            Me.btnCancelar.Text = "Cancelar"
            '
            'btnConfirma
            '
            Me.btnConfirma.Location = New System.Drawing.Point(286, 283)
            Me.btnConfirma.Name = "btnConfirma"
            Me.btnConfirma.Size = New System.Drawing.Size(64, 23)
            Me.btnConfirma.TabIndex = 20
            Me.btnConfirma.Text = "Aceptar"
            '
            'grpBox2
            '
            Me.grpBox2.Controls.Add(Me.chkAll)
            Me.grpBox2.Controls.Add(Me.rdbnTiqueteador)
            Me.grpBox2.Controls.Add(Me.rdbtnVendedor)
            Me.grpBox2.Controls.Add(Me.lblEmployed)
            Me.grpBox2.Controls.Add(Me.txtEmployed)
            Me.grpBox2.Controls.Add(Me.btnFindEmployed)
            Me.grpBox2.Controls.Add(Me.lblNameEmployed)
            Me.grpBox2.Location = New System.Drawing.Point(3, 158)
            Me.grpBox2.Name = "grpBox2"
            Me.grpBox2.Size = New System.Drawing.Size(360, 112)
            Me.grpBox2.TabIndex = 22
            Me.grpBox2.TabStop = False
            Me.grpBox2.Text = "Selección Empleado"
            '
            'chkAll
            '
            Me.chkAll.Location = New System.Drawing.Point(283, 80)
            Me.chkAll.Name = "chkAll"
            Me.chkAll.Size = New System.Drawing.Size(56, 16)
            Me.chkAll.TabIndex = 17
            Me.chkAll.Text = "Todos"
            '
            'rdbnTiqueteador
            '
            Me.rdbnTiqueteador.Location = New System.Drawing.Point(152, 24)
            Me.rdbnTiqueteador.Name = "rdbnTiqueteador"
            Me.rdbnTiqueteador.Size = New System.Drawing.Size(88, 16)
            Me.rdbnTiqueteador.TabIndex = 16
            Me.rdbnTiqueteador.Text = "Tiqueteador"
            '
            'rdbtnVendedor
            '
            Me.rdbtnVendedor.Checked = True
            Me.rdbtnVendedor.Location = New System.Drawing.Point(27, 24)
            Me.rdbtnVendedor.Name = "rdbtnVendedor"
            Me.rdbtnVendedor.Size = New System.Drawing.Size(80, 16)
            Me.rdbtnVendedor.TabIndex = 5
            Me.rdbtnVendedor.TabStop = True
            Me.rdbtnVendedor.Text = "Vendedor"
            '
            'lblEmployed
            '
            Me.lblEmployed.Location = New System.Drawing.Point(24, 56)
            Me.lblEmployed.Name = "lblEmployed"
            Me.lblEmployed.Size = New System.Drawing.Size(64, 16)
            Me.lblEmployed.TabIndex = 12
            Me.lblEmployed.Text = "Empleado:"
            '
            'txtEmployed
            '
            Me.txtEmployed.Location = New System.Drawing.Point(90, 53)
            Me.txtEmployed.Name = "txtEmployed"
            Me.txtEmployed.Size = New System.Drawing.Size(208, 20)
            Me.txtEmployed.TabIndex = 6
            '
            'btnFindEmployed
            '
            Me.btnFindEmployed.Location = New System.Drawing.Point(304, 52)
            Me.btnFindEmployed.Name = "btnFindEmployed"
            Me.btnFindEmployed.Size = New System.Drawing.Size(24, 20)
            Me.btnFindEmployed.TabIndex = 7
            Me.btnFindEmployed.Text = "..."
            '
            'lblNameEmployed
            '
            Me.lblNameEmployed.Location = New System.Drawing.Point(24, 81)
            Me.lblNameEmployed.Name = "lblNameEmployed"
            Me.lblNameEmployed.Size = New System.Drawing.Size(242, 16)
            Me.lblNameEmployed.TabIndex = 15
            '
            'frmMonthSalesEmployees
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.ClientSize = New System.Drawing.Size(366, 309)
            Me.Controls.Add(Me.grpBox2)
            Me.Controls.Add(Me.btnCancelar)
            Me.Controls.Add(Me.btnConfirma)
            Me.Controls.Add(Me.GroupBox1)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.MaximizeBox = False
            Me.Name = "frmMonthSalesEmployees"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.Manual
            Me.Text = "Ventas mensuales por empleado"
            Me.Controls.SetChildIndex(Me.GroupBox1, 0)
            Me.Controls.SetChildIndex(Me.btnConfirma, 0)
            Me.Controls.SetChildIndex(Me.btnCancelar, 0)
            Me.Controls.SetChildIndex(Me.grpBox2, 0)
            Me.GroupBox1.ResumeLayout(False)
            Me.grpBox2.ResumeLayout(False)
            Me.grpBox2.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

#End Region

        Private Sub btnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancelar.Click
            Me.Hide()
        End Sub


        Private Overloads Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
            Dim oParam = New SqlClient.SqlParameter

            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)

        End Function

        Private Sub btnConfirma_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnConfirma.Click

            Dim rptReport As New Integra_Report.Integra_report.ReportDocument
            Dim oCrParam As New CrystalDecisions.Shared.ParameterField
            Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table
            Dim objfrmReportView As frmReportView
            Dim dsInforme As DataSet
            Dim objDatabase As New DataBaseCompV2.clsDbOperation

            Dim AgencyBranchId As Integer
            Dim AgencyBranchName As String
            Dim EmployeeId As Integer
            Dim IsSaller As Boolean

            If Me.chkAll.Checked = False And Me.txtEmployed.Tag = 0 Then
                MsgBox("Seleccione un empleado para presentar el reporte", MsgBoxStyle.Critical, Me.Text)
                Exit Sub
            End If

            Try
                objDatabase.SPName = "sp_RptMonthSalesEmployees"

                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
                objParameters = New Collection

                If Me.ChkAllTravelAgencyBranches.Checked = True Then
                    AgencyBranchId = 0
                    AgencyBranchName = "Todas"
                Else
                    AgencyBranchId = Me.CmbTravelAgencyBranch.SelectedValue
                    AgencyBranchName = Me.CmbTravelAgencyBranch.Text
                End If

                If Me.chkAll.Checked = True Then
                    EmployeeId = 0
                Else
                    EmployeeId = CInt(Me.txtEmployed.Tag)
                End If

                If Me.rdbtnVendedor.Checked = True Then
                    IsSaller = True
                Else
                    IsSaller = False
                End If


                AddParameter("@datInitialDate", DbType.DateTime, Me.dtpDateIni.Value, ParameterDirection.Input)
                AddParameter("@datFinalDate", DbType.DateTime, Me.dtpDateEnd.Value, ParameterDirection.Input)
                AddParameter("@EmployeeId", DbType.Int32, EmployeeId, ParameterDirection.Input)
                AddParameter("@TravelAgencyBranchID", DbType.Int32, AgencyBranchId, ParameterDirection.Input)
                AddParameter("@IsSaller", DbType.Boolean, IsSaller, ParameterDirection.Input)


                If objDatabase.ExecuteSP(objParameters) Then
                    dsInforme = objDatabase.Dataset

                    rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Sales\RptMonthSalesEmployees.rpt")
                    rptReport.SetParameterValue("@AgencyBranchName", AgencyBranchName)
                    rptReport.SetParameterValue("@InitialDate", Me.dtpDateIni.Value)
                    rptReport.SetParameterValue("@FinalDate", Me.dtpDateEnd.Value)
                    rptReport.SetParameterValue("@IsSaller", IsSaller)


                    tbCurrent = rptReport.Database.Tables(0)
                    tbCurrent.SetDataSource(dsInforme.Tables(0))

                    objfrmReportView = New frmReportView
                    objfrmReportView.MdiParent = Me.MdiParent
                    objfrmReportView.Source = rptReport
                    objfrmReportView.Show()
                    objfrmReportView = Nothing

                    dsInforme = Nothing
                Else
                    MsgBox("Error al generar el reporte " & _
                               objDatabase.ErrorNumber.ToString & _
                               objDatabase.ErrorDescription)
                End If
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try


            '----------------------------------

            'Dim dateIni As Date
            'Dim dateEnd As Date

            'IdCustomer = Me.lblCustomer.Tag
            'If Me.ChkAllTravelAgencyBranches.Checked Then
            '    IdTravelAgencyBranch = 0
            'Else
            '    IdTravelAgencyBranch = Me.CmbTravelAgencyBranch.SelectedValue
            'End If

            'dateIni = New Date(dtpDateIni.Value.Year, dtpDateIni.Value.Month, dtpDateIni.Value.Day, 23, 59, 0)
            'dateEnd = New Date(dtpDateEnd.Value.Year, dtpDateEnd.Value.Month, dtpDateEnd.Value.Day, 23, 59, 0)



            'Dim rptReport As New Integra_Report.Integra_report.ReportDocument
            'Dim oCrParam As New CrystalDecisions.Shared.ParameterField
            ''application.LocalUserAppDataPath

            'Try
            '    rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Sales\rptCustomerBilling.rpt")
            '    rptReport.SetParameterValue("@datInitialDate", dateIni)
            '    rptReport.SetParameterValue("@datFinalDate", dateEnd)
            '    rptReport.SetParameterValue("@strComentario", Comentario)
            '    rptReport.SetParameterValue("@IdCustomer", IdCustomer)
            '    rptReport.SetParameterValue("@TravelAgencyId", IdTravelAgencyBranch)

            'Catch ex As Exception
            '    MessageBox.Show("Imposible Generar Reporte", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            '    MsgBox(ex.Message)
            'End Try
            'Dim objfrmReportView As frmReportView
            'objfrmReportView = New frmReportView
            'objfrmReportView.MdiParent = Me.MdiParent
            'Try
            '    objfrmReportView.Source = rptReport
            '    ''objfrmReportView.crvReportView.RefreshReport()
            '    objfrmReportView.Show()
            'Catch ex As Exception
            '    MsgBox(ex.Message)
            'End Try



        End Sub



        Private Sub frmEstadodeCuenta_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            gTlbDeActivateNavigation()
            gTlbDeActivatedEdition()
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
            gTlbSaveToolBarState(Me.Name)
            'Obtain the default format report

            TypeEmployee = 1
            Me.chkAll.Checked = True

            Me.ListTravelAgencyBranches()



        End Sub

        Private Sub ListTravelAgencyBranches()


            Dim dsTravelAgencyBranches As New DataSet
            Dim tblBranches As New DataTable("Branches")
            tblBranches.Columns.Add("ID", System.Type.GetType("System.Int32"))
            tblBranches.Columns.Add("Name", System.Type.GetType("System.String"))
            dsTravelAgencyBranches.Tables.Add(tblBranches)
            Dim dsCopy As DataSet = dsTravelAgencyBranches.Clone()

            Dim objOficce As Object

            For Each objOficce In gcolTravelAgencyBranches

                Dim drNewRow As DataRow = _
                    dsTravelAgencyBranches.Tables("Branches").NewRow

                drNewRow("ID") = objOficce.ID
                drNewRow("Name") = objOficce.Name
                dsTravelAgencyBranches.Tables("Branches").Rows.Add(drNewRow)

                Dim drNewRow1 As DataRow = _
                                dsCopy.Tables("Branches").NewRow

                drNewRow1("ID") = objOficce.ID
                drNewRow1("Name") = objOficce.Name
                dsCopy.Tables("Branches").Rows.Add(drNewRow1)

            Next
            objOficce = Nothing

            Try
                Me.CmbTravelAgencyBranch.DataSource = Nothing
                Me.CmbTravelAgencyBranch.Items.Clear()

                Me.CmbTravelAgencyBranch.DataSource = dsTravelAgencyBranches.Tables(0)
                Me.CmbTravelAgencyBranch.DisplayMember = "Name"
                Me.CmbTravelAgencyBranch.ValueMember = "ID"


            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                dsTravelAgencyBranches = Nothing
            End Try

        End Sub

        Private Overloads Function AddParameter(ByVal Name As String, ByVal Value As Object, ByVal Type As DbType)
            Dim oParam As New SqlClient.SqlParameter(Name, Value)
            oParam.DbType = Type
            oparams.Add(oParam)
        End Function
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
                    Me.Close()

            End Select
        End Sub

        Private Sub txtCustomer_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)

        End Sub




        Private Sub ChkAllTravelAgencyBranches_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ChkAllTravelAgencyBranches.CheckedChanged
            If Me.ChkAllTravelAgencyBranches.Checked = True Then
                Me.CmbTravelAgencyBranch.Enabled = False
            Else
                Me.CmbTravelAgencyBranch.Enabled = True
            End If
        End Sub



        Private Sub rdbtnVendedor_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdbtnVendedor.CheckedChanged
            chkAll.Enabled = True
            chkAll.Checked = True
            TypeEmployee = 1
            txtEmployed.Tag = 0
            txtEmployed.Text = ""
            lblNameEmployed.Text = ""
        End Sub

        Private Sub rdbnTiqueteador_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdbnTiqueteador.CheckedChanged
            chkAll.Enabled = True
            chkAll.Checked = True
            TypeEmployee = 2
            txtEmployed.Tag = 0
            txtEmployed.Text = ""
            lblNameEmployed.Text = ""
        End Sub

        Private Sub btnFindEmployed_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFindEmployed.Click

            Dim objCustomer As New Customer.clsCustomer
            Dim objFormSerachCustomer As New frmCustomerSearch

            If rdbnTiqueteador.Checked = True Then
                objFormSerachCustomer.ThirdPartyTypeID = 3
            Else
                objFormSerachCustomer.ThirdPartyTypeID = 4
            End If

            objFormSerachCustomer.LastName = True
            objFormSerachCustomer.SearchName = "Buscar Empleado"
            objFormSerachCustomer.ShowDialog()

            If objFormSerachCustomer.OK Then
                objCustomer = objFormSerachCustomer.Customer
                txtEmployed.Tag = objFormSerachCustomer.EmployeeID
                lblNameEmployed.Text = objFormSerachCustomer.ThirdPartyName
                Me.txtEmployed.Text = objFormSerachCustomer.ThirdPartyName
            Else
                txtEmployed.Tag = 0
                txtEmployed.Text = ""
            End If
            objFormSerachCustomer = Nothing

        End Sub

        Private Sub chkAll_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAll.CheckedChanged
            If chkAll.Checked = False Then
                lblEmployed.Enabled = True
                txtEmployed.Enabled = True
                btnFindEmployed.Enabled = True
            Else
                lblEmployed.Enabled = False
                txtEmployed.Enabled = False
                btnFindEmployed.Enabled = False
            End If
        End Sub
    End Class
End Namespace

