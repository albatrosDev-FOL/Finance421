Imports CrystalDecisions.CrystalReports.Engine
Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.IO

Namespace Billing_IO
    Public Class frmSalesbyEmployed
        Inherits IntegraMenuUserC.ucIntegraBase
        Public Event Desechar(ByVal TagID As Integer)




        Private frmPrim As frmMain
        Private objParameters As Collection
        Dim IdEmployee As Integer
        Dim FecIni As Date
        Dim FecFin As Date
        Dim TypeR As Integer
        Dim TypeEmployee As Integer
        Dim BranchID As Integer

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
        Friend WithEvents grpBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents grpBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents btnAceptar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
        Friend WithEvents dtpFecFin As System.Windows.Forms.DateTimePicker
        Friend WithEvents dtpFecIni As System.Windows.Forms.DateTimePicker
        Friend WithEvents rdbtnVendedor As System.Windows.Forms.RadioButton
        Friend WithEvents rdbnTiqueteador As System.Windows.Forms.RadioButton
        Friend WithEvents lblNameEmployed As System.Windows.Forms.Label
        Friend WithEvents btnFindEmployed As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtEmployed As System.Windows.Forms.TextBox
        Friend WithEvents chkAll As System.Windows.Forms.CheckBox
        Friend WithEvents lblEmployed As System.Windows.Forms.Label
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents ChkAllBranches As System.Windows.Forms.CheckBox
        Friend WithEvents CmbBranches As System.Windows.Forms.ComboBox
        Friend WithEvents LblBranch As System.Windows.Forms.Label
        Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents optCOP As System.Windows.Forms.RadioButton
        Friend WithEvents optUSD As System.Windows.Forms.RadioButton
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmSalesbyEmployed))
        Me.grpBox1 = New System.Windows.Forms.GroupBox()
        Me.Label2 = New IntegraMenuUserC.uscLabel()
        Me.dtpFecIni = New System.Windows.Forms.DateTimePicker()
        Me.Label1 = New IntegraMenuUserC.uscLabel()
        Me.dtpFecFin = New System.Windows.Forms.DateTimePicker()
        Me.lblNameEmployed = New IntegraMenuUserC.uscLabel()
        Me.btnFindEmployed = New IntegraMenuUserC.uscIntegraBoton()
        Me.txtEmployed = New System.Windows.Forms.TextBox()
        Me.lblEmployed = New IntegraMenuUserC.uscLabel()
        Me.rdbtnVendedor = New System.Windows.Forms.RadioButton()
        Me.grpBox2 = New System.Windows.Forms.GroupBox()
        Me.chkAll = New System.Windows.Forms.CheckBox()
        Me.rdbnTiqueteador = New System.Windows.Forms.RadioButton()
        Me.btnAceptar = New IntegraMenuUserC.uscIntegraBoton()
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.ChkAllBranches = New System.Windows.Forms.CheckBox()
        Me.LblBranch = New IntegraMenuUserC.uscLabel()
        Me.CmbBranches = New System.Windows.Forms.ComboBox()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.optUSD = New System.Windows.Forms.RadioButton()
        Me.optCOP = New System.Windows.Forms.RadioButton()
        Me.grpBox1.SuspendLayout
        Me.grpBox2.SuspendLayout
        Me.GroupBox1.SuspendLayout
        Me.GroupBox2.SuspendLayout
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
        'grpBox1
        '
        Me.grpBox1.Controls.Add(Me.Label2)
        Me.grpBox1.Controls.Add(Me.dtpFecIni)
        Me.grpBox1.Controls.Add(Me.Label1)
        Me.grpBox1.Controls.Add(Me.dtpFecFin)
        Me.grpBox1.Location = New System.Drawing.Point(3, 57)
        Me.grpBox1.Name = "grpBox1"
        Me.grpBox1.Size = New System.Drawing.Size(368, 52)
        Me.grpBox1.TabIndex = 0
        Me.grpBox1.TabStop = false
        Me.grpBox1.Text = "Incluir Ventas "
        '
        'Label2
        '
        Me.Label2.AutoSize = true
        Me.Label2.Location = New System.Drawing.Point(16, 22)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(44, 13)
        Me.Label2.TabIndex = 16
        Me.Label2.Text = "Desde :"
        '
        'dtpFecIni
        '
        Me.dtpFecIni.CustomFormat = "dd/MM/yyyy"
        Me.dtpFecIni.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpFecIni.Location = New System.Drawing.Point(64, 22)
        Me.dtpFecIni.Name = "dtpFecIni"
        Me.dtpFecIni.Size = New System.Drawing.Size(112, 20)
        Me.dtpFecIni.TabIndex = 1
        Me.dtpFecIni.Value = New Date(2007, 1, 10, 0, 0, 0, 0)
        '
        'Label1
        '
        Me.Label1.AutoSize = true
        Me.Label1.Location = New System.Drawing.Point(192, 22)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(41, 13)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Hasta :"
        '
        'dtpFecFin
        '
        Me.dtpFecFin.CustomFormat = "dd/MM/yyyy"
        Me.dtpFecFin.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpFecFin.Location = New System.Drawing.Point(240, 22)
        Me.dtpFecFin.Name = "dtpFecFin"
        Me.dtpFecFin.Size = New System.Drawing.Size(112, 20)
        Me.dtpFecFin.TabIndex = 2
        '
        'lblNameEmployed
        '
        Me.lblNameEmployed.Location = New System.Drawing.Point(264, 82)
        Me.lblNameEmployed.Name = "lblNameEmployed"
        Me.lblNameEmployed.Size = New System.Drawing.Size(64, 15)
        Me.lblNameEmployed.TabIndex = 15
        Me.lblNameEmployed.Visible = false
        '
        'btnFindEmployed
        '
        Me.btnFindEmployed.Location = New System.Drawing.Point(272, 52)
        Me.btnFindEmployed.Name = "btnFindEmployed"
        Me.btnFindEmployed.Size = New System.Drawing.Size(24, 19)
        Me.btnFindEmployed.TabIndex = 7
        Me.btnFindEmployed.Text = "..."
        Me.ToolTip1.SetToolTip(Me.btnFindEmployed, "Buscar Empleado")
        '
        'txtEmployed
        '
        Me.txtEmployed.Location = New System.Drawing.Point(80, 52)
        Me.txtEmployed.Name = "txtEmployed"
        Me.txtEmployed.Size = New System.Drawing.Size(176, 20)
        Me.txtEmployed.TabIndex = 6
        '
        'lblEmployed
        '
        Me.lblEmployed.AutoSize = true
        Me.lblEmployed.Location = New System.Drawing.Point(16, 52)
        Me.lblEmployed.Name = "lblEmployed"
        Me.lblEmployed.Size = New System.Drawing.Size(57, 13)
        Me.lblEmployed.TabIndex = 12
        Me.lblEmployed.Text = "Empleado:"
        '
        'rdbtnVendedor
        '
        Me.rdbtnVendedor.AutoSize = true
        Me.rdbtnVendedor.Checked = true
        Me.rdbtnVendedor.Location = New System.Drawing.Point(24, 22)
        Me.rdbtnVendedor.Name = "rdbtnVendedor"
        Me.rdbtnVendedor.Size = New System.Drawing.Size(71, 17)
        Me.rdbtnVendedor.TabIndex = 5
        Me.rdbtnVendedor.TabStop = true
        Me.rdbtnVendedor.Text = "Vendedor"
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
        Me.grpBox2.Location = New System.Drawing.Point(3, 109)
        Me.grpBox2.Name = "grpBox2"
        Me.grpBox2.Size = New System.Drawing.Size(368, 104)
        Me.grpBox2.TabIndex = 3
        Me.grpBox2.TabStop = false
        Me.grpBox2.Text = "Selección Empleado"
        '
        'chkAll
        '
        Me.chkAll.AutoSize = true
        Me.chkAll.Checked = true
        Me.chkAll.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkAll.Location = New System.Drawing.Point(16, 74)
        Me.chkAll.Name = "chkAll"
        Me.chkAll.Size = New System.Drawing.Size(56, 17)
        Me.chkAll.TabIndex = 17
        Me.chkAll.Text = "Todos"
        '
        'rdbnTiqueteador
        '
        Me.rdbnTiqueteador.AutoSize = true
        Me.rdbnTiqueteador.Location = New System.Drawing.Point(144, 22)
        Me.rdbnTiqueteador.Name = "rdbnTiqueteador"
        Me.rdbnTiqueteador.Size = New System.Drawing.Size(82, 17)
        Me.rdbnTiqueteador.TabIndex = 16
        Me.rdbnTiqueteador.Text = "Tiqueteador"
        '
        'btnAceptar
        '
        Me.btnAceptar.Location = New System.Drawing.Point(286, 322)
        Me.btnAceptar.Name = "btnAceptar"
        Me.btnAceptar.Size = New System.Drawing.Size(72, 21)
        Me.btnAceptar.TabIndex = 14
        Me.btnAceptar.Text = "Aceptar"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.ChkAllBranches)
        Me.GroupBox1.Controls.Add(Me.LblBranch)
        Me.GroupBox1.Controls.Add(Me.CmbBranches)
        Me.GroupBox1.Location = New System.Drawing.Point(3, 213)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(368, 52)
        Me.GroupBox1.TabIndex = 15
        Me.GroupBox1.TabStop = false
        Me.GroupBox1.Text = "Selección Sucursal"
        '
        'ChkAllBranches
        '
        Me.ChkAllBranches.AutoSize = true
        Me.ChkAllBranches.Checked = true
        Me.ChkAllBranches.CheckState = System.Windows.Forms.CheckState.Checked
        Me.ChkAllBranches.Location = New System.Drawing.Point(280, 22)
        Me.ChkAllBranches.Name = "ChkAllBranches"
        Me.ChkAllBranches.Size = New System.Drawing.Size(56, 17)
        Me.ChkAllBranches.TabIndex = 23
        Me.ChkAllBranches.Text = "Todas"
        '
        'LblBranch
        '
        Me.LblBranch.AutoSize = true
        Me.LblBranch.Enabled = false
        Me.LblBranch.Location = New System.Drawing.Point(16, 22)
        Me.LblBranch.Name = "LblBranch"
        Me.LblBranch.Size = New System.Drawing.Size(51, 13)
        Me.LblBranch.TabIndex = 22
        Me.LblBranch.Text = "Sucursal:"
        '
        'CmbBranches
        '
        Me.CmbBranches.Enabled = false
        Me.CmbBranches.Location = New System.Drawing.Point(80, 22)
        Me.CmbBranches.Name = "CmbBranches"
        Me.CmbBranches.Size = New System.Drawing.Size(176, 21)
        Me.CmbBranches.TabIndex = 21
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.optUSD)
        Me.GroupBox2.Controls.Add(Me.optCOP)
        Me.GroupBox2.Location = New System.Drawing.Point(3, 265)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(368, 45)
        Me.GroupBox2.TabIndex = 16
        Me.GroupBox2.TabStop = false
        Me.GroupBox2.Text = "Moneda"
        '
        'optUSD
        '
        Me.optUSD.AutoSize = true
        Me.optUSD.Location = New System.Drawing.Point(216, 15)
        Me.optUSD.Name = "optUSD"
        Me.optUSD.Size = New System.Drawing.Size(48, 17)
        Me.optUSD.TabIndex = 1
        Me.optUSD.Text = "USD"
        '
        'optCOP
        '
        Me.optCOP.AutoSize = true
        Me.optCOP.Checked = true
        Me.optCOP.Location = New System.Drawing.Point(56, 15)
        Me.optCOP.Name = "optCOP"
        Me.optCOP.Size = New System.Drawing.Size(47, 17)
        Me.optCOP.TabIndex = 0
        Me.optCOP.TabStop = true
        Me.optCOP.Text = "COP"
        '
        'frmSalesbyEmployed
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.btnAceptar)
        Me.Controls.Add(Me.grpBox2)
        Me.Controls.Add(Me.grpBox1)
        Me.Name = "frmSalesbyEmployed"
        Me.Size = New System.Drawing.Size(374, 346)
        Me.Controls.SetChildIndex(Me.grpBox1, 0)
        Me.Controls.SetChildIndex(Me.grpBox2, 0)
        Me.Controls.SetChildIndex(Me.btnAceptar, 0)
        Me.Controls.SetChildIndex(Me.GroupBox1, 0)
        Me.Controls.SetChildIndex(Me.GroupBox2, 0)
        Me.grpBox1.ResumeLayout(false)
        Me.grpBox1.PerformLayout
        Me.grpBox2.ResumeLayout(false)
        Me.grpBox2.PerformLayout
        Me.GroupBox1.ResumeLayout(false)
        Me.GroupBox1.PerformLayout
        Me.GroupBox2.ResumeLayout(false)
        Me.GroupBox2.PerformLayout
        Me.ResumeLayout(false)

End Sub

#End Region

        Private Sub rdbtnAll_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
            chkAll.Enabled = False
            TypeEmployee = 0
        End Sub

        Private Sub rdbtnVendedor_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdbtnVendedor.CheckedChanged
            chkAll.Enabled = True
            chkAll.Checked = True

            TypeEmployee = 1
        End Sub
        Private Sub rdbnTiqueteador_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdbnTiqueteador.CheckedChanged
            chkAll.Enabled = True
            chkAll.Checked = True
            TypeEmployee = 2
        End Sub

        Private Sub mListTravelAgencyBranches()
            Dim objTravelAgencyBranches As New TravelAgencies.clsTravelAgencyBranches
            Dim dsTravelAgencyBranches As DataSet
            Dim intIndex As Integer

            Try
                objTravelAgencyBranches.UdlFileName = gstrBackOfficeUDLName
                objTravelAgencyBranches.AgencyID = gintTravelAgencyID
                objTravelAgencyBranches.Name = "%"

                dsTravelAgencyBranches = objTravelAgencyBranches.List


                Me.CmbBranches.DataSource = Nothing
                Me.CmbBranches.Items.Clear()

                Me.CmbBranches.DataSource = dsTravelAgencyBranches.Tables(0)
                Me.CmbBranches.DisplayMember = "Name"
                Me.CmbBranches.ValueMember = "ID"

            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                objTravelAgencyBranches = Nothing
                dsTravelAgencyBranches = Nothing
            End Try

        End Sub

        Private Sub btnFindCustomer_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFindEmployed.Click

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

        Private Sub btnAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAceptar.Click

            Dim moneda As Integer
            If Me.optCOP.Checked Then
                moneda = 1
            Else
                moneda = 2
            End If

            Dim intTipo As Integer
            If Me.rdbtnVendedor.Checked Then
                intTipo = 1    'vendedor
            ElseIf rdbnTiqueteador.Checked Then
                intTipo = 2     'tktador

            End If

            Dim intEmpleado As Integer
            If Me.chkAll.Checked Then
                intEmpleado = 0
            Else
                intEmpleado = txtEmployed.Tag
            End If

            Dim intBranch As Integer
            If Me.ChkAllBranches.Checked Then
                intBranch = 0
            Else
                intBranch = Me.CmbBranches.SelectedValue
            End If

            Dim objDatabase As New DataBaseCompV2.clsDbOperation

            objDatabase.SPName = "sp_VenAgente"
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            objParameters = New Collection

            AddParameter("@intTravelAgyBranchID", DbType.Int32, intBranch, ParameterDirection.Input)
            AddParameter("@intTravelAgencyID", DbType.Int32, gintTravelAgencyID, ParameterDirection.Input)
            AddParameter("@datInitialDate", DbType.DateTime, Me.dtpFecIni.Value, ParameterDirection.Input)
            AddParameter("@datFinalDate", DbType.DateTime, Me.dtpFecFin.Value, ParameterDirection.Input)
            AddParameter("@intEmpleado", DbType.Int32, intEmpleado, ParameterDirection.Input)
            AddParameter("@intTipo", DbType.Int32, intTipo, ParameterDirection.Input)
            AddParameter("@moneda", DbType.Int32, moneda, ParameterDirection.Input)

            If objDatabase.ExecuteSP(objParameters) Then

                Dim dsVenempleado As DataSet
                dsVenempleado = objDatabase.Dataset

                Dim rptReport As New Integra_Report.Integra_report.ReportDocument
                Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table

                Dim rptReport1 As New ReportDocument
                Dim tbCurrent1 As CrystalDecisions.CrystalReports.Engine.Table
                Dim rptReport2 As ReportDocument
                Dim tbCurrent2 As CrystalDecisions.CrystalReports.Engine.Table



                rptReport.Load(
                   Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Sales\rptVenagente.rpt")

                tbCurrent = rptReport.Database.Tables(0)
                tbCurrent.SetDataSource(dsVenempleado.Tables(0))


                rptReport1 = rptReport.OpenSubreport("rptAgencia")
                tbCurrent1 = rptReport1.Database.Tables(0)
                tbCurrent1.SetDataSource(dsVenempleado.Tables(1))

                rptReport2 = rptReport.OpenSubreport("rptTotal")
                tbCurrent2 = rptReport2.Database.Tables(0)
                tbCurrent2.SetDataSource(dsVenempleado.Tables(2))


                Dim objfrmReportView As frmReportView  'cambiar y abajo el report
                objfrmReportView = New frmReportView
                objfrmReportView.Tittle = Me.Tittle
                objfrmReportView.Source = rptReport
                objfrmReportView.WindowState = FormWindowState.Maximized
                objfrmReportView.Show()
                objfrmReportView = Nothing

                dsVenempleado = Nothing

            Else

                MsgBox("Error al generar el reporte " &
                       objDatabase.ErrorNumber.ToString &
                       objDatabase.ErrorDescription)

            End If

            objDatabase = Nothing

            'If rdbtnVendedor.Checked = True Then
            '    TypeR = 1
            'End If

            'If rdbnTiqueteador.Checked = True Then
            '    TypeR = 2
            'End If

            'If rdbtnAll.Checked = True Then
            '    TypeR = 0
            'End If

            'If chkAll.Checked = False Then
            '    IdEmployee = txtEmployed.Tag
            'Else
            '    IdEmployee = 0 'todos
            'End If

            'If ChkAllBranches.Checked = False Then
            '    BranchID = Me.CmbBranches.SelectedValue
            'Else
            '    BranchID = 0 'todas
            'End If

            'FecIni = dtpFecIni.Value
            'FecFin = dtpFecFin.Value
            'PrintSalesByEmployee(TypeR, IdEmployee, FecIni, FecFin, TypeEmployee, BranchID)

        End Sub

        Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
            Dim oParam = New SqlClient.SqlParameter

            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)

        End Function

        Private Function PrintSalesByEmployee(ByVal TypeR As Integer, ByVal IdEmployee As Integer, ByVal FecIni As Date,
                                                ByVal FecFin As Date, ByVal TypeEmployee As Integer, ByVal BranchID As Integer)

            Dim rptReport As New Integra_Report.Integra_report.ReportDocument
            Dim oCrParam As New CrystalDecisions.Shared.ParameterField
            Dim objfrmReportView As frmReportView
            Dim MyTable As CrystalDecisions.CrystalReports.Engine.Table
            Dim myLogin As CrystalDecisions.Shared.TableLogOnInfo

            Try
                rptReport.Load((Directory.GetCurrentDirectory().ToString() & "\Reports") & "\Billing\rptSalesbyEmployee.rpt")
                rptReport.SetParameterValue("TypeR", TypeR)
                rptReport.SetParameterValue("IdEmployee", IdEmployee)
                rptReport.SetParameterValue("FecIni", FecIni)
                rptReport.SetParameterValue("FecFin", FecFin)
                rptReport.SetParameterValue("TypeEmployee", TypeEmployee)
                rptReport.SetParameterValue("BranchID", BranchID)

                For Each MyTable In rptReport.Database.Tables
                    myLogin = MyTable.LogOnInfo
                    myLogin.ConnectionInfo.Password = gstrDBPassword
                    myLogin.ConnectionInfo.UserID = gstrDBUser

                    MyTable.ApplyLogOnInfo(myLogin)
                Next

                objfrmReportView = New frmReportView
                '  objfrmReportView.MdiParent = Me.MdiParent
                objfrmReportView.Source = rptReport
                objfrmReportView.Show()

            Catch ex As Exception
                MessageBox.Show("Imposible Generar Reporte", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try
        End Function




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

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)

            Select Case intButtomIndex

                Case 10 'Salir

                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()

            End Select

        End Sub

        Private Sub frmSalesbyEmployed_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load

            'frmPrim = Me.ParentForm
            Me.dtpFecIni.Value = Now
            Me.dtpFecFin.Value = Now
            Call mListTravelAgencyBranches()
        End Sub

        Private Sub ChkAllBranches_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles ChkAllBranches.Click

            If Me.ChkAllBranches.Checked = True Then
                Me.LblBranch.Enabled = False
                Me.CmbBranches.Enabled = False
            Else
                Me.LblBranch.Enabled = True
                Me.CmbBranches.Enabled = True
            End If
        End Sub

    End Class

End Namespace
