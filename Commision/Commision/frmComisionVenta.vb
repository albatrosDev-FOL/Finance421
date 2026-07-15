Imports CrystalDecisions.CrystalReports.Engine
Imports DB_Component_V2
Imports System.Windows.Forms
Imports BackOffice.Backoffice
Imports System.IO

Namespace Commision
    Public Class frmComisionVenta

        ' Inherits IntegraMenuUserC.IntegraForm
        Inherits IntegraMenuUserC.ucIntegraBase
        Private frmPrim As frmMain
        Private objParameters As Collection
        ' Private mobjThridParty As ThirdParties.clsThirdParties
        'Private objAccount As Accounts.clsAccounts
        Private mintEmployeeID As Integer
        Private Declare Auto Function SetProcessWorkingSetSize Lib "kernel32.dll" (ByVal procHandle As IntPtr, ByVal min As Int32, ByVal max As Int32) As Boolean
        Private strCityIataCode As String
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
        Friend WithEvents cmdAccept As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents grbSucursal As System.Windows.Forms.GroupBox
        Friend WithEvents cboOficce1 As System.Windows.Forms.ComboBox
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
        Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
        Friend WithEvents ChkAllCities As System.Windows.Forms.CheckBox
        Friend WithEvents CmbCities As System.Windows.Forms.ComboBox
        Friend WithEvents GroupBox4 As System.Windows.Forms.GroupBox
        Friend WithEvents optUSD As System.Windows.Forms.RadioButton
        Friend WithEvents optCOP As System.Windows.Forms.RadioButton
        Friend WithEvents chkAllBranches As System.Windows.Forms.CheckBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmComisionVenta))
            Me.cmdAccept = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.grbSucursal = New System.Windows.Forms.GroupBox()
            Me.chkAllBranches = New System.Windows.Forms.CheckBox()
            Me.cboOficce1 = New System.Windows.Forms.ComboBox()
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
            Me.cmdSearchDesde = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.GroupBox3 = New System.Windows.Forms.GroupBox()
            Me.ChkAllCities = New System.Windows.Forms.CheckBox()
            Me.CmbCities = New System.Windows.Forms.ComboBox()
            Me.GroupBox4 = New System.Windows.Forms.GroupBox()
            Me.optUSD = New System.Windows.Forms.RadioButton()
            Me.optCOP = New System.Windows.Forms.RadioButton()
            Me.grbSucursal.SuspendLayout()
            Me.GroupBox1.SuspendLayout()
            Me.GroupBox2.SuspendLayout()
            Me.grpThirdParty.SuspendLayout()
            Me.GroupBox3.SuspendLayout()
            Me.GroupBox4.SuspendLayout()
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
            'cmdAccept
            '
            Me.cmdAccept.Location = New System.Drawing.Point(267, 413)
            Me.cmdAccept.Name = "cmdAccept"
            Me.cmdAccept.Size = New System.Drawing.Size(80, 24)
            Me.cmdAccept.TabIndex = 6
            Me.cmdAccept.Text = "Aceptar"
            '
            'grbSucursal
            '
            Me.grbSucursal.Controls.Add(Me.chkAllBranches)
            Me.grbSucursal.Controls.Add(Me.cboOficce1)
            Me.grbSucursal.Location = New System.Drawing.Point(3, 292)
            Me.grbSucursal.Name = "grbSucursal"
            Me.grbSucursal.Size = New System.Drawing.Size(344, 64)
            Me.grbSucursal.TabIndex = 4
            Me.grbSucursal.TabStop = False
            Me.grbSucursal.Text = "Sucursal"
            '
            'chkAllBranches
            '
            Me.chkAllBranches.Checked = True
            Me.chkAllBranches.CheckState = System.Windows.Forms.CheckState.Checked
            Me.chkAllBranches.Location = New System.Drawing.Point(256, 22)
            Me.chkAllBranches.Name = "chkAllBranches"
            Me.chkAllBranches.Size = New System.Drawing.Size(56, 24)
            Me.chkAllBranches.TabIndex = 2
            Me.chkAllBranches.Text = "Todas"
            '
            'cboOficce1
            '
            Me.cboOficce1.Enabled = False
            Me.cboOficce1.Location = New System.Drawing.Point(19, 24)
            Me.cboOficce1.Name = "cboOficce1"
            Me.cboOficce1.Size = New System.Drawing.Size(216, 21)
            Me.cboOficce1.TabIndex = 1
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.optResumido)
            Me.GroupBox1.Controls.Add(Me.optFactura)
            Me.GroupBox1.Controls.Add(Me.optTKT)
            Me.GroupBox1.Location = New System.Drawing.Point(3, 57)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(344, 48)
            Me.GroupBox1.TabIndex = 0
            Me.GroupBox1.TabStop = False
            Me.GroupBox1.Text = "Informe por"
            '
            'optResumido
            '
            Me.optResumido.Location = New System.Drawing.Point(232, 20)
            Me.optResumido.Name = "optResumido"
            Me.optResumido.Size = New System.Drawing.Size(80, 24)
            Me.optResumido.TabIndex = 3
            Me.optResumido.Text = "Resumido"
            '
            'optFactura
            '
            Me.optFactura.Location = New System.Drawing.Point(121, 20)
            Me.optFactura.Name = "optFactura"
            Me.optFactura.Size = New System.Drawing.Size(80, 24)
            Me.optFactura.TabIndex = 2
            Me.optFactura.Text = "Factura"
            '
            'optTKT
            '
            Me.optTKT.Checked = True
            Me.optTKT.Location = New System.Drawing.Point(19, 20)
            Me.optTKT.Name = "optTKT"
            Me.optTKT.Size = New System.Drawing.Size(64, 24)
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
            Me.GroupBox2.Location = New System.Drawing.Point(3, 106)
            Me.GroupBox2.Name = "GroupBox2"
            Me.GroupBox2.Size = New System.Drawing.Size(344, 56)
            Me.GroupBox2.TabIndex = 1
            Me.GroupBox2.TabStop = False
            Me.GroupBox2.Text = "Ventas"
            '
            'lblInitial
            '
            Me.lblInitial.Location = New System.Drawing.Point(16, 30)
            Me.lblInitial.Name = "lblInitial"
            Me.lblInitial.Size = New System.Drawing.Size(40, 23)
            Me.lblInitial.TabIndex = 8
            Me.lblInitial.Text = "Desde"
            '
            'lblFinal
            '
            Me.lblFinal.Location = New System.Drawing.Point(184, 30)
            Me.lblFinal.Name = "lblFinal"
            Me.lblFinal.Size = New System.Drawing.Size(40, 18)
            Me.lblFinal.TabIndex = 7
            Me.lblFinal.Text = "Hasta"
            '
            'dtpFinalDate
            '
            Me.dtpFinalDate.CustomFormat = "dd/MM/yyyy"
            Me.dtpFinalDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpFinalDate.Location = New System.Drawing.Point(232, 24)
            Me.dtpFinalDate.Name = "dtpFinalDate"
            Me.dtpFinalDate.Size = New System.Drawing.Size(88, 20)
            Me.dtpFinalDate.TabIndex = 2
            '
            'dtpInitialDate
            '
            Me.dtpInitialDate.CustomFormat = "dd/MM/yyyy"
            Me.dtpInitialDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpInitialDate.Location = New System.Drawing.Point(72, 24)
            Me.dtpInitialDate.Name = "dtpInitialDate"
            Me.dtpInitialDate.Size = New System.Drawing.Size(88, 20)
            Me.dtpInitialDate.TabIndex = 1
            '
            'grpThirdParty
            '
            Me.grpThirdParty.Controls.Add(Me.chkAll)
            Me.grpThirdParty.Controls.Add(Me.optVendedor)
            Me.grpThirdParty.Controls.Add(Me.optTiqueteador)
            Me.grpThirdParty.Controls.Add(Me.txtDesdeEmployeeName)
            Me.grpThirdParty.Controls.Add(Me.cmdSearchDesde)
            Me.grpThirdParty.Location = New System.Drawing.Point(4, 162)
            Me.grpThirdParty.Name = "grpThirdParty"
            Me.grpThirdParty.Size = New System.Drawing.Size(343, 80)
            Me.grpThirdParty.TabIndex = 2
            Me.grpThirdParty.TabStop = False
            '
            'chkAll
            '
            Me.chkAll.Checked = True
            Me.chkAll.CheckState = System.Windows.Forms.CheckState.Checked
            Me.chkAll.Location = New System.Drawing.Point(231, 16)
            Me.chkAll.Name = "chkAll"
            Me.chkAll.Size = New System.Drawing.Size(64, 24)
            Me.chkAll.TabIndex = 3
            Me.chkAll.Text = "Todos"
            '
            'optVendedor
            '
            Me.optVendedor.Checked = True
            Me.optVendedor.Location = New System.Drawing.Point(18, 16)
            Me.optVendedor.Name = "optVendedor"
            Me.optVendedor.Size = New System.Drawing.Size(80, 24)
            Me.optVendedor.TabIndex = 1
            Me.optVendedor.TabStop = True
            Me.optVendedor.Text = "Vendedor"
            '
            'optTiqueteador
            '
            Me.optTiqueteador.Location = New System.Drawing.Point(120, 16)
            Me.optTiqueteador.Name = "optTiqueteador"
            Me.optTiqueteador.Size = New System.Drawing.Size(88, 24)
            Me.optTiqueteador.TabIndex = 2
            Me.optTiqueteador.Text = "Tiqueteador"
            '
            'txtDesdeEmployeeName
            '
            Me.txtDesdeEmployeeName.Enabled = False
            Me.txtDesdeEmployeeName.Location = New System.Drawing.Point(18, 51)
            Me.txtDesdeEmployeeName.Name = "txtDesdeEmployeeName"
            Me.txtDesdeEmployeeName.Size = New System.Drawing.Size(264, 20)
            Me.txtDesdeEmployeeName.TabIndex = 4
            '
            'cmdSearchDesde
            '
            Me.cmdSearchDesde.Enabled = False
            Me.cmdSearchDesde.Location = New System.Drawing.Point(288, 49)
            Me.cmdSearchDesde.Name = "cmdSearchDesde"
            Me.cmdSearchDesde.Size = New System.Drawing.Size(31, 23)
            Me.cmdSearchDesde.TabIndex = 5
            Me.cmdSearchDesde.Text = "..."
            '
            'GroupBox3
            '
            Me.GroupBox3.Controls.Add(Me.ChkAllCities)
            Me.GroupBox3.Controls.Add(Me.CmbCities)
            Me.GroupBox3.Location = New System.Drawing.Point(3, 243)
            Me.GroupBox3.Name = "GroupBox3"
            Me.GroupBox3.Size = New System.Drawing.Size(344, 48)
            Me.GroupBox3.TabIndex = 3
            Me.GroupBox3.TabStop = False
            Me.GroupBox3.Text = "Ciudad"
            '
            'ChkAllCities
            '
            Me.ChkAllCities.Checked = True
            Me.ChkAllCities.CheckState = System.Windows.Forms.CheckState.Checked
            Me.ChkAllCities.Location = New System.Drawing.Point(256, 16)
            Me.ChkAllCities.Name = "ChkAllCities"
            Me.ChkAllCities.Size = New System.Drawing.Size(64, 24)
            Me.ChkAllCities.TabIndex = 1
            Me.ChkAllCities.Text = "Todas"
            '
            'CmbCities
            '
            Me.CmbCities.Enabled = False
            Me.CmbCities.Location = New System.Drawing.Point(19, 18)
            Me.CmbCities.Name = "CmbCities"
            Me.CmbCities.Size = New System.Drawing.Size(223, 21)
            Me.CmbCities.TabIndex = 0
            '
            'GroupBox4
            '
            Me.GroupBox4.Controls.Add(Me.optUSD)
            Me.GroupBox4.Controls.Add(Me.optCOP)
            Me.GroupBox4.Location = New System.Drawing.Point(3, 357)
            Me.GroupBox4.Name = "GroupBox4"
            Me.GroupBox4.Size = New System.Drawing.Size(344, 48)
            Me.GroupBox4.TabIndex = 5
            Me.GroupBox4.TabStop = False
            Me.GroupBox4.Text = "Moneda"
            '
            'optUSD
            '
            Me.optUSD.Location = New System.Drawing.Point(216, 16)
            Me.optUSD.Name = "optUSD"
            Me.optUSD.Size = New System.Drawing.Size(64, 24)
            Me.optUSD.TabIndex = 1
            Me.optUSD.Text = "USD"
            '
            'optCOP
            '
            Me.optCOP.Checked = True
            Me.optCOP.Location = New System.Drawing.Point(56, 16)
            Me.optCOP.Name = "optCOP"
            Me.optCOP.Size = New System.Drawing.Size(72, 24)
            Me.optCOP.TabIndex = 0
            Me.optCOP.TabStop = True
            Me.optCOP.Text = "COP"
            '
            'frmComisionVenta
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.GroupBox4)
            Me.Controls.Add(Me.GroupBox3)
            Me.Controls.Add(Me.grpThirdParty)
            Me.Controls.Add(Me.GroupBox2)
            Me.Controls.Add(Me.GroupBox1)
            Me.Controls.Add(Me.grbSucursal)
            Me.Controls.Add(Me.cmdAccept)
            Me.Name = "frmComisionVenta"
            Me.Size = New System.Drawing.Size(350, 442)
            Me.Controls.SetChildIndex(Me.cmdAccept, 0)
            Me.Controls.SetChildIndex(Me.grbSucursal, 0)
            Me.Controls.SetChildIndex(Me.GroupBox1, 0)
            Me.Controls.SetChildIndex(Me.GroupBox2, 0)
            Me.Controls.SetChildIndex(Me.grpThirdParty, 0)
            Me.Controls.SetChildIndex(Me.GroupBox3, 0)
            Me.Controls.SetChildIndex(Me.GroupBox4, 0)
            Me.grbSucursal.ResumeLayout(False)
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox2.ResumeLayout(False)
            Me.grpThirdParty.ResumeLayout(False)
            Me.grpThirdParty.PerformLayout()
            Me.GroupBox3.ResumeLayout(False)
            Me.GroupBox4.ResumeLayout(False)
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

            strCityIataCode = ""
            RemoveHandler CmbCities.SelectedIndexChanged, AddressOf CmbCities_SelectedIndexChanged
            Call ListCities()
            Call ListBranchesInicial()
            AddHandler CmbCities.SelectedIndexChanged, AddressOf CmbCities_SelectedIndexChanged

            'Dim objTravelAgencyBranches As New TravelAgencies.clsTravelAgencyBranches
            'Dim intIndex As Integer
            'Dim dsTravelAgencyBranches As New DataSet
            'Dim tblBranches As New DataTable("Branches")
            'tblBranches.Columns.Add("ID", System.Type.GetType("System.Int32"))
            'tblBranches.Columns.Add("Name", System.Type.GetType("System.String"))
            'dsTravelAgencyBranches.Tables.Add(tblBranches)
            'Dim dsCopy As DataSet = dsTravelAgencyBranches.Clone()

            'Dim objOficce As Object

            'For Each objOficce In gcolTravelAgencyBranches

            '  Dim drNewRow As DataRow = _
            '      dsTravelAgencyBranches.Tables("Branches").NewRow

            '  drNewRow("ID") = objOficce.ID
            '  drNewRow("Name") = objOficce.Name
            '  dsTravelAgencyBranches.Tables("Branches").Rows.Add(drNewRow)

            '  Dim drNewRow1 As DataRow = _
            '                  dsCopy.Tables("Branches").NewRow

            '  drNewRow1("ID") = objOficce.ID
            '  drNewRow1("Name") = objOficce.Name
            '  dsCopy.Tables("Branches").Rows.Add(drNewRow1)

            'Next
            'objOficce = Nothing

            'Try

            '  Me.cboOficce1.DataSource = Nothing
            '  Me.cboOficce1.Items.Clear()

            '  Me.cboOficce1.DataSource = dsTravelAgencyBranches.Tables(0)
            '  Me.cboOficce1.DisplayMember = "Name"
            '  Me.cboOficce1.ValueMember = "ID"

            '  Me.cboOficce2.DataSource = Nothing
            '  Me.cboOficce2.Items.Clear()

            '  Me.cboOficce2.DataSource = dsCopy.Tables(0)
            '  Me.cboOficce2.DisplayMember = "Name"
            '  Me.cboOficce2.ValueMember = "ID"

            '  Dim intCant As Integer
            '  intCant = Me.cboOficce2.Items.Count()
            '  Me.cboOficce2.SelectedIndex = intCant - 1

            'Catch ex As Exception
            '  MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            'Finally
            '  objTravelAgencyBranches = Nothing
            '  dsTravelAgencyBranches = Nothing
            'End Try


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
            Try
                objBranch.UdlFileName = gstrBackOfficeUDLName
                objBranch.CityIataCode = strCityIataCode
                dsBranch = objBranch.ListBranchByIATACode
                Me.cboOficce1.DataSource = Nothing
                Me.cboOficce1.Items.Clear()
                Me.cboOficce1.DataSource = dsBranch.Tables(0)
                Me.cboOficce1.DisplayMember = "Name"
                Me.cboOficce1.ValueMember = "ID"

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objBranch = Nothing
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

                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()

            End Select

        End Sub

        Private Sub cmdAccept_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAccept.Click

            Dim moneda As Integer
            If Me.optCOP.Checked Then
                moneda = 1
            Else
                moneda = 2
            End If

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

            ' Ciudad
            If Me.ChkAllCities.Checked Then
                strCityIataCode = ""
            Else
                strCityIataCode = Me.CmbCities.SelectedValue
            End If

            'Sucursal
            Dim intBranch As Integer
            If Me.chkAllBranches.Checked Then
                intBranch = 0
            Else
                intBranch = Me.cboOficce1.SelectedValue
            End If


            Dim objDatabase As New DataBaseCompV2.clsDbOperation

            objDatabase.SPName = "sp_ComiVenta"
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            objParameters = New Collection

            AddParameter("@intTravelAgyBranchID1", DbType.Int32, intBranch, ParameterDirection.Input)
            AddParameter("@intTravelAgyBranchID2", DbType.Int32, 0, ParameterDirection.Input)
            AddParameter("@datInitialDate", DbType.DateTime, Me.dtpInitialDate.Value, ParameterDirection.Input)
            AddParameter("@datFinalDate", DbType.DateTime, Me.dtpFinalDate.Value, ParameterDirection.Input)
            AddParameter("@intTipo", DbType.Int32, intTipo, ParameterDirection.Input)
            AddParameter("@intTipoVende", DbType.Int32, intTipoVende, ParameterDirection.Input)
            AddParameter("@mintEmployeeID", DbType.Int32, mintEmployeeID, ParameterDirection.Input)
            AddParameter("@intNumDecimals", DbType.Int32, gintDecimalPrecision, ParameterDirection.Input)
            AddParameter("@strCityIataCode", DbType.String, strCityIataCode, ParameterDirection.Input)
            AddParameter("@moneda", DbType.Int32, moneda, ParameterDirection.Input)


            If objDatabase.ExecuteSP(objParameters) Then
                LiberarMemoria()
                Dim dsOperation As DataSet
                dsOperation = objDatabase.Dataset
                objDatabase.CloseCx_Tx()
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
                LiberarMemoria()
                GC.SuppressFinalize(Me)
                tbCurrent = rptReport.Database.Tables(0)
                tbCurrent.SetDataSource(dsOperation.Tables(0))
                Dim objfrmReportView As frmReportView  'cambiar y abajo el report
                objfrmReportView = New frmReportView
                objfrmReportView.MdiParent = frmPrim
                objfrmReportView.Source = rptReport
                objfrmReportView.WindowState = FormWindowState.Maximized
                objfrmReportView.Show()
                objfrmReportView = Nothing
                dsOperation = Nothing
                LiberarMemoria()
            Else

                MsgBox("Error al generar el reporte " & _
                       objDatabase.ErrorNumber.ToString & _
                       objDatabase.ErrorDescription)

            End If

            objDatabase = Nothing

        End Sub


        Public Sub LiberarMemoria()

            Try
                Dim memoria As Process
                memoria = Process.GetCurrentProcess()
                SetProcessWorkingSetSize(memoria.Handle, -1, -1)
                GC.SuppressFinalize(Me)
            Catch ex As Exception

            End Try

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

            Dim objFormSearchCustomer As New frmCustomerSearch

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

        Private Sub ChkAllCities_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ChkAllCities.CheckedChanged

            If Me.ChkAllCities.Checked = True Then
                Me.CmbCities.Enabled = False
                strCityIataCode = ""
                Call ListBranchesInicial()
            Else
                Me.CmbCities.Enabled = True
            End If

        End Sub

        Private Sub CmbCities_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles CmbCities.SelectedIndexChanged

            If Not Me.CmbCities.SelectedValue Is Nothing Then

                strCityIataCode = Me.CmbCities.SelectedValue
                Call ListBranchesInicial()

            End If

        End Sub

        Private Sub chkAllBranches_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAllBranches.CheckedChanged
            If Me.chkAllBranches.Checked = True Then
                Me.cboOficce1.Enabled = False
            Else
                Me.cboOficce1.Enabled = True
            End If
        End Sub
    End Class
End Namespace


