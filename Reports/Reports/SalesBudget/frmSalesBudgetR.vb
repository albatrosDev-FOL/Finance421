Imports CrystalDecisions.CrystalReports.Engine
Imports DB_Component_V2
Imports System.Windows.Forms
Imports BackOffice.Backoffice
Imports System.IO

Namespace Reports
    Public Class frmSalesBudgetR
        Inherits IntegraMenuUserC.ucIntegraBase
        Public Event Desechar(ByVal TagID As Integer)

        Private frmPrim As frmMain
        Private objParameters As Collection
        Private mobjThridParty As ThirdParties.clsThirdParties
        Private objAccount As Accounts.clsAccounts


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
        Friend WithEvents lblFinal As System.Windows.Forms.Label
        Friend WithEvents cmdAccept As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents grbRangeThird As System.Windows.Forms.GroupBox
        Friend WithEvents grbSucursal As System.Windows.Forms.GroupBox
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents cboOficce1 As System.Windows.Forms.ComboBox
        Friend WithEvents txtCustomer As System.Windows.Forms.TextBox
        Friend WithEvents chkAll As System.Windows.Forms.CheckBox
        Friend WithEvents btnfind As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents lblNameCustomer As System.Windows.Forms.Label
        Friend WithEvents chkAllOficina As System.Windows.Forms.CheckBox
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents chkAllProduct As System.Windows.Forms.CheckBox
        Friend WithEvents cboProductType As System.Windows.Forms.ComboBox
        Friend WithEvents optVendedor As System.Windows.Forms.RadioButton
        Friend WithEvents optTiqueteador As System.Windows.Forms.RadioButton
        Friend WithEvents Spiner As System.Windows.Forms.NumericUpDown
        Friend WithEvents spinerMes As System.Windows.Forms.NumericUpDown
        Friend WithEvents Label2 As System.Windows.Forms.Label
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmSalesBudgetR))
        Me.grbPeriod = New System.Windows.Forms.GroupBox()
        Me.spinerMes = New System.Windows.Forms.NumericUpDown()
        Me.Label2 = New IntegraMenuUserC.uscLabel()
        Me.Spiner = New System.Windows.Forms.NumericUpDown()
        Me.lblFinal = New IntegraMenuUserC.uscLabel()
        Me.cmdAccept = New IntegraMenuUserC.uscIntegraBoton()
        Me.grbRangeThird = New System.Windows.Forms.GroupBox()
        Me.optTiqueteador = New System.Windows.Forms.RadioButton()
        Me.optVendedor = New System.Windows.Forms.RadioButton()
        Me.lblNameCustomer = New IntegraMenuUserC.uscLabel()
        Me.chkAll = New System.Windows.Forms.CheckBox()
        Me.txtCustomer = New System.Windows.Forms.TextBox()
        Me.btnfind = New IntegraMenuUserC.uscIntegraBoton()
        Me.grbSucursal = New System.Windows.Forms.GroupBox()
        Me.chkAllOficina = New System.Windows.Forms.CheckBox()
        Me.cboOficce1 = New System.Windows.Forms.ComboBox()
        Me.Label1 = New IntegraMenuUserC.uscLabel()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.chkAllProduct = New System.Windows.Forms.CheckBox()
        Me.cboProductType = New System.Windows.Forms.ComboBox()
        Me.grbPeriod.SuspendLayout
        CType(Me.spinerMes,System.ComponentModel.ISupportInitialize).BeginInit
        CType(Me.Spiner,System.ComponentModel.ISupportInitialize).BeginInit
        Me.grbRangeThird.SuspendLayout
        Me.grbSucursal.SuspendLayout
        Me.GroupBox1.SuspendLayout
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
        'grbPeriod
        '
        Me.grbPeriod.Controls.Add(Me.spinerMes)
        Me.grbPeriod.Controls.Add(Me.Label2)
        Me.grbPeriod.Controls.Add(Me.Spiner)
        Me.grbPeriod.Controls.Add(Me.lblFinal)
        Me.grbPeriod.Location = New System.Drawing.Point(3, 125)
        Me.grbPeriod.Name = "grbPeriod"
        Me.grbPeriod.Size = New System.Drawing.Size(136, 88)
        Me.grbPeriod.TabIndex = 3
        Me.grbPeriod.TabStop = false
        Me.grbPeriod.Text = "Período"
        '
        'spinerMes
        '
        Me.spinerMes.Location = New System.Drawing.Point(78, 27)
        Me.spinerMes.Maximum = New Decimal(New Integer() {12, 0, 0, 0})
        Me.spinerMes.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        Me.spinerMes.Name = "spinerMes"
        Me.spinerMes.Size = New System.Drawing.Size(48, 20)
        Me.spinerMes.TabIndex = 6
        Me.spinerMes.Value = New Decimal(New Integer() {12, 0, 0, 0})
        '
        'Label2
        '
        Me.Label2.AutoSize = true
        Me.Label2.Location = New System.Drawing.Point(24, 29)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(27, 13)
        Me.Label2.TabIndex = 5
        Me.Label2.Text = "Mes"
        '
        'Spiner
        '
        Me.Spiner.Location = New System.Drawing.Point(78, 53)
        Me.Spiner.Maximum = New Decimal(New Integer() {2050, 0, 0, 0})
        Me.Spiner.Minimum = New Decimal(New Integer() {2000, 0, 0, 0})
        Me.Spiner.Name = "Spiner"
        Me.Spiner.Size = New System.Drawing.Size(48, 20)
        Me.Spiner.TabIndex = 4
        Me.Spiner.Value = New Decimal(New Integer() {2007, 0, 0, 0})
        '
        'lblFinal
        '
        Me.lblFinal.AutoSize = true
        Me.lblFinal.Location = New System.Drawing.Point(24, 55)
        Me.lblFinal.Name = "lblFinal"
        Me.lblFinal.Size = New System.Drawing.Size(26, 13)
        Me.lblFinal.TabIndex = 3
        Me.lblFinal.Text = "Año"
        '
        'cmdAccept
        '
        Me.cmdAccept.Location = New System.Drawing.Point(331, 280)
        Me.cmdAccept.Name = "cmdAccept"
        Me.cmdAccept.Size = New System.Drawing.Size(80, 22)
        Me.cmdAccept.TabIndex = 11
        Me.cmdAccept.Text = "Aceptar"
        '
        'grbRangeThird
        '
        Me.grbRangeThird.Controls.Add(Me.optTiqueteador)
        Me.grbRangeThird.Controls.Add(Me.optVendedor)
        Me.grbRangeThird.Controls.Add(Me.lblNameCustomer)
        Me.grbRangeThird.Controls.Add(Me.chkAll)
        Me.grbRangeThird.Controls.Add(Me.txtCustomer)
        Me.grbRangeThird.Controls.Add(Me.btnfind)
        Me.grbRangeThird.Location = New System.Drawing.Point(145, 125)
        Me.grbRangeThird.Name = "grbRangeThird"
        Me.grbRangeThird.Size = New System.Drawing.Size(272, 88)
        Me.grbRangeThird.TabIndex = 6
        Me.grbRangeThird.TabStop = false
        Me.grbRangeThird.Text = "Seleccion de Empleado"
        '
        'optTiqueteador
        '
        Me.optTiqueteador.AutoSize = true
        Me.optTiqueteador.Location = New System.Drawing.Point(105, 66)
        Me.optTiqueteador.Name = "optTiqueteador"
        Me.optTiqueteador.Size = New System.Drawing.Size(93, 17)
        Me.optTiqueteador.TabIndex = 13
        Me.optTiqueteador.Text = "Tiqueteadores"
        '
        'optVendedor
        '
        Me.optVendedor.AutoSize = true
        Me.optVendedor.Checked = true
        Me.optVendedor.Location = New System.Drawing.Point(9, 66)
        Me.optVendedor.Name = "optVendedor"
        Me.optVendedor.Size = New System.Drawing.Size(82, 17)
        Me.optVendedor.TabIndex = 12
        Me.optVendedor.TabStop = true
        Me.optVendedor.Text = "Vendedores"
        '
        'lblNameCustomer
        '
        Me.lblNameCustomer.Location = New System.Drawing.Point(6, 42)
        Me.lblNameCustomer.Name = "lblNameCustomer"
        Me.lblNameCustomer.Size = New System.Drawing.Size(260, 21)
        Me.lblNameCustomer.TabIndex = 11
        '
        'chkAll
        '
        Me.chkAll.AutoSize = true
        Me.chkAll.Checked = true
        Me.chkAll.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkAll.Location = New System.Drawing.Point(202, 22)
        Me.chkAll.Name = "chkAll"
        Me.chkAll.Size = New System.Drawing.Size(59, 17)
        Me.chkAll.TabIndex = 7
        Me.chkAll.Text = "Todos "
        '
        'txtCustomer
        '
        Me.txtCustomer.Location = New System.Drawing.Point(6, 19)
        Me.txtCustomer.Name = "txtCustomer"
        Me.txtCustomer.Size = New System.Drawing.Size(160, 20)
        Me.txtCustomer.TabIndex = 9
        '
        'btnfind
        '
        Me.btnfind.Enabled = false
        Me.btnfind.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.btnfind.Location = New System.Drawing.Point(172, 18)
        Me.btnfind.Name = "btnfind"
        Me.btnfind.Size = New System.Drawing.Size(24, 21)
        Me.btnfind.TabIndex = 10
        Me.btnfind.Text = "..."
        '
        'grbSucursal
        '
        Me.grbSucursal.Controls.Add(Me.chkAllOficina)
        Me.grbSucursal.Controls.Add(Me.cboOficce1)
        Me.grbSucursal.Controls.Add(Me.Label1)
        Me.grbSucursal.Location = New System.Drawing.Point(3, 65)
        Me.grbSucursal.Name = "grbSucursal"
        Me.grbSucursal.Size = New System.Drawing.Size(414, 59)
        Me.grbSucursal.TabIndex = 0
        Me.grbSucursal.TabStop = false
        Me.grbSucursal.Text = "Sucursales"
        '
        'chkAllOficina
        '
        Me.chkAllOficina.AutoSize = true
        Me.chkAllOficina.Checked = true
        Me.chkAllOficina.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkAllOficina.Location = New System.Drawing.Point(344, 24)
        Me.chkAllOficina.Name = "chkAllOficina"
        Me.chkAllOficina.Size = New System.Drawing.Size(56, 17)
        Me.chkAllOficina.TabIndex = 5
        Me.chkAllOficina.Text = "Todas"
        '
        'cboOficce1
        '
        Me.cboOficce1.Enabled = false
        Me.cboOficce1.Location = New System.Drawing.Point(88, 24)
        Me.cboOficce1.Name = "cboOficce1"
        Me.cboOficce1.Size = New System.Drawing.Size(250, 21)
        Me.cboOficce1.TabIndex = 1
        '
        'Label1
        '
        Me.Label1.AutoSize = true
        Me.Label1.Location = New System.Drawing.Point(24, 27)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(48, 13)
        Me.Label1.TabIndex = 4
        Me.Label1.Text = "Sucursal"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.chkAllProduct)
        Me.GroupBox1.Controls.Add(Me.cboProductType)
        Me.GroupBox1.Location = New System.Drawing.Point(3, 214)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(414, 52)
        Me.GroupBox1.TabIndex = 12
        Me.GroupBox1.TabStop = false
        Me.GroupBox1.Text = "Tipo de Producto"
        '
        'chkAllProduct
        '
        Me.chkAllProduct.AutoSize = true
        Me.chkAllProduct.Checked = true
        Me.chkAllProduct.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkAllProduct.Location = New System.Drawing.Point(344, 22)
        Me.chkAllProduct.Name = "chkAllProduct"
        Me.chkAllProduct.Size = New System.Drawing.Size(56, 17)
        Me.chkAllProduct.TabIndex = 1
        Me.chkAllProduct.Text = "Todos"
        '
        'cboProductType
        '
        Me.cboProductType.Enabled = false
        Me.cboProductType.Location = New System.Drawing.Point(27, 22)
        Me.cboProductType.Name = "cboProductType"
        Me.cboProductType.Size = New System.Drawing.Size(311, 21)
        Me.cboProductType.TabIndex = 0
        '
        'frmSalesBudgetR
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.grbSucursal)
        Me.Controls.Add(Me.grbRangeThird)
        Me.Controls.Add(Me.cmdAccept)
        Me.Controls.Add(Me.grbPeriod)
        Me.Name = "frmSalesBudgetR"
        Me.Size = New System.Drawing.Size(420, 317)
        Me.Controls.SetChildIndex(Me.grbPeriod, 0)
        Me.Controls.SetChildIndex(Me.cmdAccept, 0)
        Me.Controls.SetChildIndex(Me.grbRangeThird, 0)
        Me.Controls.SetChildIndex(Me.grbSucursal, 0)
        Me.Controls.SetChildIndex(Me.GroupBox1, 0)
        Me.grbPeriod.ResumeLayout(false)
        Me.grbPeriod.PerformLayout
        CType(Me.spinerMes,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.Spiner,System.ComponentModel.ISupportInitialize).EndInit
        Me.grbRangeThird.ResumeLayout(false)
        Me.grbRangeThird.PerformLayout
        Me.grbSucursal.ResumeLayout(false)
        Me.grbSucursal.PerformLayout
        Me.GroupBox1.ResumeLayout(false)
        Me.GroupBox1.PerformLayout
        Me.ResumeLayout(false)

End Sub

#End Region

        Private Sub frmSalesBudgetR_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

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

            Dim objTravelAgencyBranches As New TravelAgencies.clsTravelAgencyBranches
            'Dim dsTravelAgencyBranches As DataSet
            Dim intIndex As Integer


            Dim dsTravelAgencyBranches As New DataSet
            Dim tblBranches As New DataTable("Branches")
            tblBranches.Columns.Add("ID", System.Type.GetType("System.Int32"))
            tblBranches.Columns.Add("Name", System.Type.GetType("System.String"))
            dsTravelAgencyBranches.Tables.Add(tblBranches)
            Dim dsCopy As DataSet = dsTravelAgencyBranches.Clone()

            Dim objOficce As Object

            For Each objOficce In gcolTravelAgencyBranches

                Dim drNewRow As DataRow =
                    dsTravelAgencyBranches.Tables("Branches").NewRow

                drNewRow("ID") = objOficce.ID
                drNewRow("Name") = objOficce.Name
                dsTravelAgencyBranches.Tables("Branches").Rows.Add(drNewRow)

            Next
            objOficce = Nothing

            Try

                Me.cboOficce1.DataSource = Nothing
                Me.cboOficce1.Items.Clear()
                Me.cboOficce1.DataSource = dsTravelAgencyBranches.Tables(0)
                Me.cboOficce1.DisplayMember = "Name"
                Me.cboOficce1.ValueMember = "ID"

            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                objTravelAgencyBranches = Nothing
                dsTravelAgencyBranches = Nothing
            End Try
            '''
            Dim osalesBudget As New SalesBudget.clsSalesBudget
            Dim dsProductType As DataSet
            osalesBudget.UdlFileName = gstrBackOfficeUDLName
            dsProductType = osalesBudget.ListSalesProductTypes
            If Not IsNothing(dsProductType) Then
                cboProductType.DataSource = dsProductType.Tables(0)
                cboProductType.ValueMember = "Id"
                cboProductType.DisplayMember = "Name"
            End If

            Me.Spiner.Value = Now.Year
            Me.spinerMes.Value = Now.Month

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
                    ''frmPrim.tlbPrincipal.Buttons.Item(9).Enabled = True    'eliminar
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()

            End Select

        End Sub

        Private Sub cmdAccept_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAccept.Click

            Dim intBranch As Integer
            If Me.chkAllOficina.Checked Then
                intBranch = 0
            Else
                intBranch = Me.cboOficce1.SelectedValue
            End If

            Dim intProd As Integer
            If Me.chkAllProduct.Checked Then
                intProd = 0
            Else
                intProd = Me.cboProductType.SelectedValue
            End If

            Dim intEmpleado As Integer
            If Me.chkAll.Checked Then
                intEmpleado = 0
            Else
                intEmpleado = Me.txtCustomer.Tag
            End If

            Dim intTipo As Integer
            If Me.optVendedor.Checked Then
                intTipo = 1    'vendedor
            Else
                intTipo = 2     'tktador
            End If

            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            'objDatabase.SPName = "sp_ListBudget"

            objDatabase.SPName = "sp_ListPresupuesto"
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            objParameters = New Collection

            AddParameter("@intTravelAgyBranchID", DbType.Int32, intBranch, ParameterDirection.Input)
            AddParameter("@intTravelAgencyID", DbType.Int32, gintTravelAgencyID, ParameterDirection.Input)
            AddParameter("@intYear", DbType.Int32, Me.Spiner.Value, ParameterDirection.Input)
            AddParameter("@intProd", DbType.Int32, intProd, ParameterDirection.Input)
            AddParameter("@intEmpleado", DbType.Int32, intEmpleado, ParameterDirection.Input)
            AddParameter("@intTipo", DbType.Int32, intTipo, ParameterDirection.Input)
            AddParameter("@intMes", DbType.Int32, Me.spinerMes.Value, ParameterDirection.Input)

            If objDatabase.ExecuteSP(objParameters) Then


                Dim dsInvoiceProduct As DataSet
                dsInvoiceProduct = objDatabase.Dataset

                Dim rptReport As New Integra_Report.Integra_report.ReportDocument
                Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table

                'rptReport.Load( _
                '    Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Sales\rptPresupuestoV.rpt")
                rptReport.Load(
                   Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Sales\rptListPresupuesto.rpt")

                tbCurrent = rptReport.Database.Tables(0)
                tbCurrent.SetDataSource(dsInvoiceProduct.Tables(0))

                Dim objfrmReportView As frmReportView  'cambiar y abajo el report
                objfrmReportView = New frmReportView
                objfrmReportView.Tittle = Me.Tittle
                objfrmReportView.Source = rptReport
                objfrmReportView.WindowState = FormWindowState.Maximized
                objfrmReportView.Show()
                objfrmReportView = Nothing

                dsInvoiceProduct = Nothing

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

        Private Sub btnfind_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnfind.Click

            Dim objFormSerachCustomer As New frmCustomerSearch

            If Me.optTiqueteador.Checked = True Then
                objFormSerachCustomer.ThirdPartyTypeID = 3
            Else
                objFormSerachCustomer.ThirdPartyTypeID = 4
            End If

            objFormSerachCustomer.LastName = True
            objFormSerachCustomer.ShowDialog()

            If objFormSerachCustomer.OK Then
                txtCustomer.Tag = objFormSerachCustomer.EmployeeID
                Me.lblNameCustomer.Text = objFormSerachCustomer.ThirdPartyName
                txtCustomer.Text = objFormSerachCustomer.Employee.ThirdParty.DocumentNumber

            Else
                txtCustomer.Tag = 0
                txtCustomer.Text = ""
                Me.lblNameCustomer.Text = ""
            End If
            objFormSerachCustomer = Nothing

        End Sub

        Private Sub chkAll_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAll.CheckedChanged

            If chkAll.Checked = True Then
                txtCustomer.Enabled = False
                txtCustomer.Text = ""
                lblNameCustomer.Text = ""
                btnfind.Enabled = False

            Else
                txtCustomer.Enabled = True
                btnfind.Enabled = True
            End If

        End Sub

        Private Sub txtCustomer_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtCustomer.Leave

            Dim intTipo As Integer
            If Me.optTiqueteador.Checked = True Then
                intTipo = 3
            Else
                intTipo = 4
            End If

            Dim objEmployee As Employees.clsEmployees
            Dim objDataSet As DataSet

            Try
                objEmployee = New Employees.clsEmployees
                With objEmployee
                    .UdlFileName = gstrBackOfficeUDLName
                    .ThirdParty.TravelAgencyBranchID = gintTravelAgencyBranchID
                    '.ThirdParty.ThirdPartyTypeID = intTipo
                    .ThirdParty.DocumentNumber = Me.txtCustomer.Text
                    .ThirdParty.FirstName = "%"
                    .ThirdParty.LastName = "%"

                    objDataSet = .List
                End With


                If Not IsNothing(objDataSet) Then

                    Me.txtCustomer.Tag = objDataSet.Tables(0).Rows(0).Item("Id")
                    ' el id de arriba es de la tabla employee    ThirdPartyID
                    Me.lblNameCustomer.Text = objDataSet.Tables(0).Rows(0).Item("FirstName")


                Else

                    Dim oo As Object
                    Dim ii As System.EventArgs
                    btnfind_Click(oo, ii)

                End If

            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)

            Finally
                objEmployee = Nothing
                objDataSet = Nothing
            End Try

        End Sub

        Private Sub chkAllProduct_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAllProduct.CheckedChanged

            If Me.chkAllProduct.Checked Then
                Me.cboProductType.Enabled = False
            Else
                Me.cboProductType.Enabled = True
            End If

        End Sub

        Private Sub chkAllOficina_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAllOficina.CheckedChanged

            If Me.chkAllOficina.Checked Then
                Me.cboOficce1.Enabled = False
            Else
                Me.cboOficce1.Enabled = True
            End If

        End Sub
    End Class

End Namespace

