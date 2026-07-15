Imports CrystalDecisions.CrystalReports.Engine
Imports DB_Component_V2
Imports System.Windows.Forms
Imports BackOffice.Backoffice
Imports System.IO

Namespace Commision
    Public Class frmComisionVentaOne
        'Inherits IntegraMenuUserC.IntegraForm
        Inherits IntegraMenuUserC.ContainerUF
        Private frmPrim As frmMain
        Private objParameters As Collection
        ' Private mobjThridParty As ThirdParties.clsThirdParties
        'Private objAccount As Accounts.clsAccounts
        Private mintEmployeeID As Integer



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
        Friend WithEvents cmdAccept As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents grbSucursal As System.Windows.Forms.GroupBox
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents cboOficce1 As System.Windows.Forms.ComboBox
        Friend WithEvents cboOficce2 As System.Windows.Forms.ComboBox
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents optTKT As System.Windows.Forms.RadioButton
        Friend WithEvents optFactura As System.Windows.Forms.RadioButton
        Friend WithEvents optResumido As System.Windows.Forms.RadioButton
        Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents lblInitial As System.Windows.Forms.Label
        Friend WithEvents lblFinal As System.Windows.Forms.Label
        Friend WithEvents dtpFinalDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents dtpInitialDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents grpThirdParty As System.Windows.Forms.GroupBox
        Friend WithEvents txtDesdeEmployeeName As System.Windows.Forms.TextBox
        Friend WithEvents cmdSearchDesde As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents optTiqueteador As System.Windows.Forms.RadioButton
        Friend WithEvents optVendedor As System.Windows.Forms.RadioButton
        Friend WithEvents chkAll As System.Windows.Forms.CheckBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmComisionVentaOne))
            Me.cmdAccept = New IntegraMenuUserC.uscIntegraBoton()
            Me.grbSucursal = New System.Windows.Forms.GroupBox()
            Me.cboOficce2 = New System.Windows.Forms.ComboBox()
            Me.cboOficce1 = New System.Windows.Forms.ComboBox()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.optResumido = New System.Windows.Forms.RadioButton()
            Me.optFactura = New System.Windows.Forms.RadioButton()
            Me.optTKT = New System.Windows.Forms.RadioButton()
            Me.GroupBox2 = New System.Windows.Forms.GroupBox()
            Me.lblInitial = New IntegraMenuUserC.uscLabel()
            Me.lblFinal = New IntegraMenuUserC.uscLabel()
            Me.dtpFinalDate = New System.Windows.Forms.DateTimePicker()
            Me.dtpInitialDate = New System.Windows.Forms.DateTimePicker()
            Me.grpThirdParty = New System.Windows.Forms.GroupBox()
            Me.chkAll = New System.Windows.Forms.CheckBox()
            Me.optVendedor = New System.Windows.Forms.RadioButton()
            Me.optTiqueteador = New System.Windows.Forms.RadioButton()
            Me.txtDesdeEmployeeName = New System.Windows.Forms.TextBox()
            Me.cmdSearchDesde = New IntegraMenuUserC.uscIntegraBoton()
            Me.grbSucursal.SuspendLayout()
            Me.GroupBox1.SuspendLayout()
            Me.GroupBox2.SuspendLayout()
            Me.grpThirdParty.SuspendLayout()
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
            'cmdAccept
            '
            Me.cmdAccept.Location = New System.Drawing.Point(344, 337)
            Me.cmdAccept.Name = "cmdAccept"
            Me.cmdAccept.Size = New System.Drawing.Size(80, 24)
            Me.cmdAccept.TabIndex = 4
            Me.cmdAccept.Text = "Aceptar"
            '
            'grbSucursal
            '
            Me.grbSucursal.Controls.Add(Me.cboOficce2)
            Me.grbSucursal.Controls.Add(Me.cboOficce1)
            Me.grbSucursal.Controls.Add(Me.Label1)
            Me.grbSucursal.Controls.Add(Me.Label2)
            Me.grbSucursal.Location = New System.Drawing.Point(3, 243)
            Me.grbSucursal.Name = "grbSucursal"
            Me.grbSucursal.Size = New System.Drawing.Size(427, 88)
            Me.grbSucursal.TabIndex = 3
            Me.grbSucursal.TabStop = False
            Me.grbSucursal.Text = "Sucursales"
            '
            'cboOficce2
            '
            Me.cboOficce2.Location = New System.Drawing.Point(125, 50)
            Me.cboOficce2.Name = "cboOficce2"
            Me.cboOficce2.Size = New System.Drawing.Size(275, 25)
            Me.cboOficce2.TabIndex = 2
            '
            'cboOficce1
            '
            Me.cboOficce1.Location = New System.Drawing.Point(125, 18)
            Me.cboOficce1.Name = "cboOficce1"
            Me.cboOficce1.Size = New System.Drawing.Size(275, 25)
            Me.cboOficce1.TabIndex = 1
            '
            'Label1
            '
            Me.Label1.Location = New System.Drawing.Point(25, 25)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(59, 23)
            Me.Label1.TabIndex = 4
            Me.Label1.Text = "Desde"
            '
            'Label2
            '
            Me.Label2.Location = New System.Drawing.Point(25, 52)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(94, 23)
            Me.Label2.TabIndex = 3
            Me.Label2.Text = "Hasta"
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.optResumido)
            Me.GroupBox1.Controls.Add(Me.optFactura)
            Me.GroupBox1.Controls.Add(Me.optTKT)
            Me.GroupBox1.Location = New System.Drawing.Point(4, 57)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(426, 48)
            Me.GroupBox1.TabIndex = 0
            Me.GroupBox1.TabStop = False
            Me.GroupBox1.Text = "Informe por"
            '
            'optResumido
            '
            Me.optResumido.Location = New System.Drawing.Point(319, 18)
            Me.optResumido.Name = "optResumido"
            Me.optResumido.Size = New System.Drawing.Size(101, 24)
            Me.optResumido.TabIndex = 3
            Me.optResumido.Text = "Resumido"
            '
            'optFactura
            '
            Me.optFactura.Location = New System.Drawing.Point(192, 18)
            Me.optFactura.Name = "optFactura"
            Me.optFactura.Size = New System.Drawing.Size(80, 24)
            Me.optFactura.TabIndex = 2
            Me.optFactura.Text = "Factura"
            '
            'optTKT
            '
            Me.optTKT.Checked = True
            Me.optTKT.Location = New System.Drawing.Point(27, 18)
            Me.optTKT.Name = "optTKT"
            Me.optTKT.Size = New System.Drawing.Size(102, 24)
            Me.optTKT.TabIndex = 1
            Me.optTKT.TabStop = True
            Me.optTKT.Text = "Tiquete"
            '
            'GroupBox2
            '
            Me.GroupBox2.Controls.Add(Me.lblInitial)
            Me.GroupBox2.Controls.Add(Me.lblFinal)
            Me.GroupBox2.Controls.Add(Me.dtpFinalDate)
            Me.GroupBox2.Controls.Add(Me.dtpInitialDate)
            Me.GroupBox2.Location = New System.Drawing.Point(3, 105)
            Me.GroupBox2.Name = "GroupBox2"
            Me.GroupBox2.Size = New System.Drawing.Size(427, 56)
            Me.GroupBox2.TabIndex = 1
            Me.GroupBox2.TabStop = False
            Me.GroupBox2.Text = "Ventas"
            '
            'lblInitial
            '
            Me.lblInitial.Location = New System.Drawing.Point(24, 30)
            Me.lblInitial.Name = "lblInitial"
            Me.lblInitial.Size = New System.Drawing.Size(40, 23)
            Me.lblInitial.TabIndex = 8
            Me.lblInitial.Text = "Desde"
            '
            'lblFinal
            '
            Me.lblFinal.Location = New System.Drawing.Point(201, 30)
            Me.lblFinal.Name = "lblFinal"
            Me.lblFinal.Size = New System.Drawing.Size(40, 23)
            Me.lblFinal.TabIndex = 7
            Me.lblFinal.Text = "Hasta"
            '
            'dtpFinalDate
            '
            Me.dtpFinalDate.CustomFormat = "dd/MM/yyyy"
            Me.dtpFinalDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpFinalDate.Location = New System.Drawing.Point(252, 24)
            Me.dtpFinalDate.Name = "dtpFinalDate"
            Me.dtpFinalDate.Size = New System.Drawing.Size(104, 23)
            Me.dtpFinalDate.TabIndex = 2
            '
            'dtpInitialDate
            '
            Me.dtpInitialDate.CustomFormat = "dd/MM/yyyy"
            Me.dtpInitialDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpInitialDate.Location = New System.Drawing.Point(70, 24)
            Me.dtpInitialDate.Name = "dtpInitialDate"
            Me.dtpInitialDate.Size = New System.Drawing.Size(103, 23)
            Me.dtpInitialDate.TabIndex = 1
            '
            'grpThirdParty
            '
            Me.grpThirdParty.Controls.Add(Me.chkAll)
            Me.grpThirdParty.Controls.Add(Me.optVendedor)
            Me.grpThirdParty.Controls.Add(Me.optTiqueteador)
            Me.grpThirdParty.Controls.Add(Me.txtDesdeEmployeeName)
            Me.grpThirdParty.Controls.Add(Me.cmdSearchDesde)
            Me.grpThirdParty.Location = New System.Drawing.Point(3, 162)
            Me.grpThirdParty.Name = "grpThirdParty"
            Me.grpThirdParty.Size = New System.Drawing.Size(427, 80)
            Me.grpThirdParty.TabIndex = 2
            Me.grpThirdParty.TabStop = False
            '
            'chkAll
            '
            Me.chkAll.Checked = True
            Me.chkAll.CheckState = System.Windows.Forms.CheckState.Checked
            Me.chkAll.Location = New System.Drawing.Point(268, 16)
            Me.chkAll.Name = "chkAll"
            Me.chkAll.Size = New System.Drawing.Size(88, 24)
            Me.chkAll.TabIndex = 3
            Me.chkAll.Text = "Todos"
            '
            'optVendedor
            '
            Me.optVendedor.Checked = True
            Me.optVendedor.Location = New System.Drawing.Point(27, 16)
            Me.optVendedor.Name = "optVendedor"
            Me.optVendedor.Size = New System.Drawing.Size(103, 24)
            Me.optVendedor.TabIndex = 1
            Me.optVendedor.TabStop = True
            Me.optVendedor.Text = "Vendedor"
            '
            'optTiqueteador
            '
            Me.optTiqueteador.Location = New System.Drawing.Point(140, 16)
            Me.optTiqueteador.Name = "optTiqueteador"
            Me.optTiqueteador.Size = New System.Drawing.Size(122, 24)
            Me.optTiqueteador.TabIndex = 2
            Me.optTiqueteador.Text = "Tiqueteador"
            '
            'txtDesdeEmployeeName
            '
            Me.txtDesdeEmployeeName.Enabled = False
            Me.txtDesdeEmployeeName.Location = New System.Drawing.Point(18, 48)
            Me.txtDesdeEmployeeName.Name = "txtDesdeEmployeeName"
            Me.txtDesdeEmployeeName.Size = New System.Drawing.Size(296, 23)
            Me.txtDesdeEmployeeName.TabIndex = 4
            '
            'cmdSearchDesde
            '
            Me.cmdSearchDesde.Enabled = False
            Me.cmdSearchDesde.Location = New System.Drawing.Point(320, 48)
            Me.cmdSearchDesde.Name = "cmdSearchDesde"
            Me.cmdSearchDesde.Size = New System.Drawing.Size(36, 20)
            Me.cmdSearchDesde.TabIndex = 5
            Me.cmdSearchDesde.Text = "..."
            '
            'frmComisionVentaOne
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 17.0!)
            Me.ClientSize = New System.Drawing.Size(442, 372)
            Me.Controls.Add(Me.grpThirdParty)
            Me.Controls.Add(Me.GroupBox2)
            Me.Controls.Add(Me.GroupBox1)
            Me.Controls.Add(Me.grbSucursal)
            Me.Controls.Add(Me.cmdAccept)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.Name = "frmComisionVentaOne"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.Manual
            Me.Text = "Comisiones de Ventas"
            Me.Controls.SetChildIndex(Me.cmdAccept, 0)
            Me.Controls.SetChildIndex(Me.grbSucursal, 0)
            Me.Controls.SetChildIndex(Me.GroupBox1, 0)
            Me.Controls.SetChildIndex(Me.GroupBox2, 0)
            Me.Controls.SetChildIndex(Me.grpThirdParty, 0)
            Me.grbSucursal.ResumeLayout(False)
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox2.ResumeLayout(False)
            Me.grpThirdParty.ResumeLayout(False)
            Me.grpThirdParty.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

#End Region
        Private Sub frmComisionVenta_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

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



                Me.cboOficce1.DataSource = Nothing
                Me.cboOficce1.Items.Clear()

                Me.cboOficce1.DataSource = dsTravelAgencyBranches.Tables(0)
                Me.cboOficce1.DisplayMember = "Name"
                Me.cboOficce1.ValueMember = "ID"

                Me.cboOficce2.DataSource = Nothing
                Me.cboOficce2.Items.Clear()

                Me.cboOficce2.DataSource = dsCopy.Tables(0)
                Me.cboOficce2.DisplayMember = "Name"
                Me.cboOficce2.ValueMember = "ID"

                Dim intCant As Integer
                intCant = Me.cboOficce2.Items.Count()
                Me.cboOficce2.SelectedIndex = intCant - 1

            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                objTravelAgencyBranches = Nothing
                dsTravelAgencyBranches = Nothing
            End Try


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

                    Me.Close()

            End Select

        End Sub

        Private Sub cmdAccept_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAccept.Click


            Dim intTipo As Integer
            If Me.optTKT.Checked Then
                intTipo = 1             ' tkt
            ElseIf Me.optFactura.Checked Then
                intTipo = 2             ' factura
            Else
                intTipo = 3             ' resumido
            End If

            ' vendedor o tkt
            Dim intTipoVende As Integer
            If Me.optVendedor.Checked Then
                intTipoVende = 1
            Else
                intTipoVende = 2
            End If
            If Me.chkAll.Checked Then
                mintEmployeeID = 0
            End If

            Dim objDatabase As New DataBaseCompV2.clsDbOperation

            objDatabase.SPName = "sp_ComiVenta"
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            objParameters = New Collection

            AddParameter("@intTravelAgyBranchID1", DbType.Int32, _
                Me.cboOficce1.SelectedValue, ParameterDirection.Input)
            AddParameter("@intTravelAgyBranchID2", DbType.Int32, _
                Me.cboOficce2.SelectedValue, ParameterDirection.Input)
            AddParameter("@datInitialDate", DbType.DateTime, Me.dtpInitialDate.Value, ParameterDirection.Input)
            AddParameter("@datFinalDate", DbType.DateTime, Me.dtpFinalDate.Value, ParameterDirection.Input)

            AddParameter("@intTipo", DbType.Int32, intTipo, ParameterDirection.Input)

            AddParameter("@intTipoVende", DbType.Int32, intTipoVende, ParameterDirection.Input)
            AddParameter("@mintEmployeeID", DbType.Int32, mintEmployeeID, ParameterDirection.Input)
            AddParameter("@intNumDecimals", DbType.Int32, gintDecimalPrecision, ParameterDirection.Input)

            If objDatabase.ExecuteSP(objParameters) Then

                Dim dsOperation As DataSet
                dsOperation = objDatabase.Dataset

                Dim rptReport As New Integra_Report.Integra_report.ReportDocument
                Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table

                If intTipo = 1 Then

                    rptReport.Load(
                        Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Commision\rptComiTKT.rpt")

                ElseIf intTipo = 2 Then

                    rptReport.Load(
                        Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Commision\rptComiFac.rpt")
                Else

                    rptReport.Load(
                       Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Commision\rptComiRes.rpt")

                End If

                tbCurrent = rptReport.Database.Tables(0)
                tbCurrent.SetDataSource(dsOperation.Tables(0))

                Dim objfrmReportView As frmReportView  'cambiar y abajo el report
                objfrmReportView = New frmReportView
                objfrmReportView.MdiParent = frmPrim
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

        Private Sub chkAll_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAll.CheckedChanged

            If Me.chkAll.Checked = True Then

                cmdSearchDesde.Enabled = False
                txtDesdeEmployeeName.Enabled = False

            Else

                cmdSearchDesde.Enabled = True
                txtDesdeEmployeeName.Enabled = True

            End If

        End Sub

        Private Sub cmdSearchDesde_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSearchDesde.Click

            Dim objFormSearchCustomer As New frmCustomerSearchOne

            If Me.optVendedor.Checked Then
                objFormSearchCustomer.ThirdPartyTypeID = 4
            Else
                objFormSearchCustomer.ThirdPartyTypeID = 3
            End If

            objFormSearchCustomer.LastName = True
            objFormSearchCustomer.ShowDialog()

            If objFormSearchCustomer.OK = True Then
                mintEmployeeID = objFormSearchCustomer.EmployeeID
                Me.txtDesdeEmployeeName.Text = objFormSearchCustomer.ThirdPartyName
                Me.txtDesdeEmployeeName.Tag = mintEmployeeID
            Else
                mintEmployeeID = 0
                Me.txtDesdeEmployeeName.Text = ""
                Me.txtDesdeEmployeeName.Tag = 0
            End If

            objFormSearchCustomer = Nothing

        End Sub
    End Class
End Namespace


