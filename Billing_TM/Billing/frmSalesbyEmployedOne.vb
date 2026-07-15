Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.IO

Namespace Billing_IO
    Public Class frmSalesbyEmployedOne
        Inherits IntegraMenuUserC.ucIntegraBase
        Public Event Desechar(ByVal TagID As Integer)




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
        Friend WithEvents rdbtnAll As System.Windows.Forms.RadioButton
        Friend WithEvents lblNameEmployed As System.Windows.Forms.Label
        Friend WithEvents btnFindEmployed As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtEmployed As System.Windows.Forms.TextBox
        Friend WithEvents chkAll As System.Windows.Forms.CheckBox
        Friend WithEvents lblEmployed As System.Windows.Forms.Label
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents ChkAllBranches As System.Windows.Forms.CheckBox
        Friend WithEvents CmbBranches As System.Windows.Forms.ComboBox
        Friend WithEvents LblBranch As System.Windows.Forms.Label
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.components = New System.ComponentModel.Container()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmSalesbyEmployedOne))
            Me.grpBox1 = New System.Windows.Forms.GroupBox()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.dtpFecIni = New System.Windows.Forms.DateTimePicker()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.dtpFecFin = New System.Windows.Forms.DateTimePicker()
            Me.lblNameEmployed = New IntegraMenuUserC.uscLabel()
            Me.btnFindEmployed = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.txtEmployed = New System.Windows.Forms.TextBox()
            Me.lblEmployed = New IntegraMenuUserC.uscLabel()
            Me.rdbtnVendedor = New System.Windows.Forms.RadioButton()
            Me.grpBox2 = New System.Windows.Forms.GroupBox()
            Me.chkAll = New System.Windows.Forms.CheckBox()
            Me.rdbnTiqueteador = New System.Windows.Forms.RadioButton()
            Me.rdbtnAll = New System.Windows.Forms.RadioButton()
            Me.btnAceptar = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.ChkAllBranches = New System.Windows.Forms.CheckBox()
            Me.LblBranch = New IntegraMenuUserC.uscLabel()
            Me.CmbBranches = New System.Windows.Forms.ComboBox()
            Me.grpBox1.SuspendLayout()
            Me.grpBox2.SuspendLayout()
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
            'grpBox1
            '
            Me.grpBox1.Controls.Add(Me.Label2)
            Me.grpBox1.Controls.Add(Me.dtpFecIni)
            Me.grpBox1.Controls.Add(Me.Label1)
            Me.grpBox1.Controls.Add(Me.dtpFecFin)
            Me.grpBox1.Location = New System.Drawing.Point(4, 58)
            Me.grpBox1.Name = "grpBox1"
            Me.grpBox1.Size = New System.Drawing.Size(368, 52)
            Me.grpBox1.TabIndex = 0
            Me.grpBox1.TabStop = False
            Me.grpBox1.Text = "Incluir Ventas "
            '
            'Label2
            '
            Me.Label2.Location = New System.Drawing.Point(16, 22)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(48, 22)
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
            Me.Label1.Location = New System.Drawing.Point(192, 22)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(48, 15)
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
            Me.dtpFecFin.Value = New Date(2007, 1, 10, 0, 0, 0, 0)
            '
            'lblNameEmployed
            '
            Me.lblNameEmployed.Location = New System.Drawing.Point(264, 82)
            Me.lblNameEmployed.Name = "lblNameEmployed"
            Me.lblNameEmployed.Size = New System.Drawing.Size(64, 15)
            Me.lblNameEmployed.TabIndex = 15
            Me.lblNameEmployed.Visible = False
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
            Me.lblEmployed.Location = New System.Drawing.Point(16, 52)
            Me.lblEmployed.Name = "lblEmployed"
            Me.lblEmployed.Size = New System.Drawing.Size(64, 15)
            Me.lblEmployed.TabIndex = 12
            Me.lblEmployed.Text = "Empleado:"
            '
            'rdbtnVendedor
            '
            Me.rdbtnVendedor.Location = New System.Drawing.Point(16, 22)
            Me.rdbtnVendedor.Name = "rdbtnVendedor"
            Me.rdbtnVendedor.Size = New System.Drawing.Size(80, 15)
            Me.rdbtnVendedor.TabIndex = 5
            Me.rdbtnVendedor.Text = "Vendedor"
            '
            'grpBox2
            '
            Me.grpBox2.Controls.Add(Me.chkAll)
            Me.grpBox2.Controls.Add(Me.rdbnTiqueteador)
            Me.grpBox2.Controls.Add(Me.rdbtnVendedor)
            Me.grpBox2.Controls.Add(Me.rdbtnAll)
            Me.grpBox2.Controls.Add(Me.lblEmployed)
            Me.grpBox2.Controls.Add(Me.txtEmployed)
            Me.grpBox2.Controls.Add(Me.btnFindEmployed)
            Me.grpBox2.Controls.Add(Me.lblNameEmployed)
            Me.grpBox2.Location = New System.Drawing.Point(4, 110)
            Me.grpBox2.Name = "grpBox2"
            Me.grpBox2.Size = New System.Drawing.Size(368, 104)
            Me.grpBox2.TabIndex = 3
            Me.grpBox2.TabStop = False
            Me.grpBox2.Text = "Selección Empleado"
            '
            'chkAll
            '
            Me.chkAll.Checked = True
            Me.chkAll.CheckState = System.Windows.Forms.CheckState.Checked
            Me.chkAll.Location = New System.Drawing.Point(19, 82)
            Me.chkAll.Name = "chkAll"
            Me.chkAll.Size = New System.Drawing.Size(56, 15)
            Me.chkAll.TabIndex = 17
            Me.chkAll.Text = "Todos"
            '
            'rdbnTiqueteador
            '
            Me.rdbnTiqueteador.Location = New System.Drawing.Point(136, 22)
            Me.rdbnTiqueteador.Name = "rdbnTiqueteador"
            Me.rdbnTiqueteador.Size = New System.Drawing.Size(104, 15)
            Me.rdbnTiqueteador.TabIndex = 16
            Me.rdbnTiqueteador.Text = "Tiqueteador"
            '
            'rdbtnAll
            '
            Me.rdbtnAll.Checked = True
            Me.rdbtnAll.Location = New System.Drawing.Point(272, 22)
            Me.rdbtnAll.Name = "rdbtnAll"
            Me.rdbtnAll.Size = New System.Drawing.Size(80, 15)
            Me.rdbtnAll.TabIndex = 4
            Me.rdbtnAll.TabStop = True
            Me.rdbtnAll.Text = "Todos"
            '
            'btnAceptar
            '
            Me.btnAceptar.Location = New System.Drawing.Point(284, 284)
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
            Me.GroupBox1.Location = New System.Drawing.Point(4, 214)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(368, 52)
            Me.GroupBox1.TabIndex = 15
            Me.GroupBox1.TabStop = False
            Me.GroupBox1.Text = "Selección Sucursal"
            '
            'ChkAllBranches
            '
            Me.ChkAllBranches.Checked = True
            Me.ChkAllBranches.CheckState = System.Windows.Forms.CheckState.Checked
            Me.ChkAllBranches.Location = New System.Drawing.Point(280, 22)
            Me.ChkAllBranches.Name = "ChkAllBranches"
            Me.ChkAllBranches.Size = New System.Drawing.Size(72, 22)
            Me.ChkAllBranches.TabIndex = 23
            Me.ChkAllBranches.Text = "Todas"
            '
            'LblBranch
            '
            Me.LblBranch.Enabled = False
            Me.LblBranch.Location = New System.Drawing.Point(16, 22)
            Me.LblBranch.Name = "LblBranch"
            Me.LblBranch.Size = New System.Drawing.Size(56, 21)
            Me.LblBranch.TabIndex = 22
            Me.LblBranch.Text = "Sucursal:"
            '
            'CmbBranches
            '
            Me.CmbBranches.Enabled = False
            Me.CmbBranches.Location = New System.Drawing.Point(80, 22)
            Me.CmbBranches.Name = "CmbBranches"
            Me.CmbBranches.Size = New System.Drawing.Size(176, 21)
            Me.CmbBranches.TabIndex = 21
            '
            'frmSalesbyEmployedOne
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.GroupBox1)
            Me.Controls.Add(Me.btnAceptar)
            Me.Controls.Add(Me.grpBox2)
            Me.Controls.Add(Me.grpBox1)
            Me.Name = "frmSalesbyEmployedOne"
            Me.Size = New System.Drawing.Size(376, 308)
            Me.Controls.SetChildIndex(Me.grpBox1, 0)
            Me.Controls.SetChildIndex(Me.grpBox2, 0)
            Me.Controls.SetChildIndex(Me.btnAceptar, 0)
            Me.Controls.SetChildIndex(Me.GroupBox1, 0)
            Me.grpBox1.ResumeLayout(False)
            Me.grpBox2.ResumeLayout(False)
            Me.grpBox2.PerformLayout()
            Me.GroupBox1.ResumeLayout(False)
            Me.ResumeLayout(False)

        End Sub

#End Region

        Private Sub rdbtnAll_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdbtnAll.CheckedChanged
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
            Dim objFormSerachCustomer As New frmCustomerSearchOne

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

            If rdbtnVendedor.Checked = True Then
                TypeR = 1
            End If

            If rdbnTiqueteador.Checked = True Then
                TypeR = 2
            End If

            If rdbtnAll.Checked = True Then
                TypeR = 0
            End If

            If chkAll.Checked = False Then
                IdEmployee = txtEmployed.Tag
            Else
                IdEmployee = 0 'todos
            End If

            If ChkAllBranches.Checked = False Then
                BranchID = Me.CmbBranches.SelectedValue
            Else
                BranchID = 0 'todas
            End If

            FecIni = dtpFecIni.Value
            FecFin = dtpFecFin.Value
            PrintSalesByEmployee(TypeR, IdEmployee, FecIni, FecFin, TypeEmployee, BranchID)

        End Sub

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
