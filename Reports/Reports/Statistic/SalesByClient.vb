Imports Products
Imports CrystalDecisions.CrystalReports.Engine
Imports DB_Component_V2
Imports System.Windows.Forms
Imports BackOffice.Backoffice
Imports System.IO

Namespace Reports
    Public Class SalesByClient
        Inherits IntegraMenuUserC.ucIntegraBase
        Public Event Desechar(ByVal TagID As Integer)

        Private frmPrim As frmMain
        Private objParameters As Collection
        Private mobjThridParty As ThirdParties.clsThirdParties
        Private objAccount As Accounts.clsAccounts
        Private strCityIataCode As String
        Private intBranchID As Integer

#Region " Código generado por el Diseñador de Windows Forms "

        Public Sub New()
            MyBase.New()

            'El Diseñador de Windows Forms requiere esta llamada.
            InitializeComponent()

            'Agregar cualquier inicialización después de la llamada a InitializeComponent()

        End Sub
#Region "Variables"

        Private mintRowCount As Integer
        Private oParams As Collection
        Private LocalCoin() As Boolean
        Private objCustomer As Customer.clsCustomer
        Private oTravelFile As New Billing.clsFile
        Private dsPaymentMethods As DataSet

#End Region

        'Form reemplaza a Dispose para limpiar la lista de componentes.
        Protected Overloads Overrides Sub Dispose(ByVal disposing As Boolean)
            If disposing Then
                If Not (components Is Nothing) Then
                    components.Dispose()
                End If
            End If
            MyBase.Dispose(disposing)
        End Sub

        'Requerido por el Diseñador de Windows Forms
        Private components As System.ComponentModel.IContainer

        'NOTA: el Diseñador de Windows Forms requiere el siguiente procedimiento
        'Puede modificarse utilizando el Diseñador de Windows Forms. 
        'No lo modifique con el editor de código.
        Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents grpRango As System.Windows.Forms.GroupBox
        Friend WithEvents dtpDesde As System.Windows.Forms.DateTimePicker
        Friend WithEvents dtpHasta As System.Windows.Forms.DateTimePicker
        Friend WithEvents lblDesde As System.Windows.Forms.Label
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents optResumido As System.Windows.Forms.RadioButton
        Friend WithEvents optTipoVenta As System.Windows.Forms.RadioButton
        Friend WithEvents btnConfirmar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents cboOficina As System.Windows.Forms.ComboBox
        Friend WithEvents chkTodas As System.Windows.Forms.CheckBox
        Friend WithEvents lblMoneda As System.Windows.Forms.Label
        Friend WithEvents cboMoneda As System.Windows.Forms.ComboBox
        Friend WithEvents ChkAllCities As System.Windows.Forms.CheckBox
        Friend WithEvents CmbCities As System.Windows.Forms.ComboBox
        Friend WithEvents txtLimiteVentas As System.Windows.Forms.TextBox
        Friend WithEvents Label2 As System.Windows.Forms.Label
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(SalesByClient))
        Me.grpRango = New System.Windows.Forms.GroupBox()
        Me.Label1 = New IntegraMenuUserC.uscLabel()
        Me.lblDesde = New IntegraMenuUserC.uscLabel()
        Me.dtpHasta = New System.Windows.Forms.DateTimePicker()
        Me.dtpDesde = New System.Windows.Forms.DateTimePicker()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.optTipoVenta = New System.Windows.Forms.RadioButton()
        Me.optResumido = New System.Windows.Forms.RadioButton()
        Me.btnConfirmar = New IntegraMenuUserC.uscIntegraBoton()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.Label2 = New IntegraMenuUserC.uscLabel()
        Me.txtLimiteVentas = New System.Windows.Forms.TextBox()
        Me.ChkAllCities = New System.Windows.Forms.CheckBox()
        Me.CmbCities = New System.Windows.Forms.ComboBox()
        Me.cboOficina = New System.Windows.Forms.ComboBox()
        Me.chkTodas = New System.Windows.Forms.CheckBox()
        Me.lblMoneda = New IntegraMenuUserC.uscLabel()
        Me.cboMoneda = New System.Windows.Forms.ComboBox()
        Me.grpRango.SuspendLayout
        Me.GroupBox2.SuspendLayout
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
        'grpRango
        '
        Me.grpRango.Controls.Add(Me.Label1)
        Me.grpRango.Controls.Add(Me.lblDesde)
        Me.grpRango.Controls.Add(Me.dtpHasta)
        Me.grpRango.Controls.Add(Me.dtpDesde)
        Me.grpRango.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.grpRango.Location = New System.Drawing.Point(12, 62)
        Me.grpRango.Name = "grpRango"
        Me.grpRango.Size = New System.Drawing.Size(358, 52)
        Me.grpRango.TabIndex = 0
        Me.grpRango.TabStop = false
        Me.grpRango.Text = "Incluir Estadísticas"
        '
        'Label1
        '
        Me.Label1.AutoSize = true
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.Label1.Location = New System.Drawing.Point(198, 25)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(38, 13)
        Me.Label1.TabIndex = 3
        Me.Label1.Text = "Hasta:"
        '
        'lblDesde
        '
        Me.lblDesde.AutoSize = true
        Me.lblDesde.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.lblDesde.Location = New System.Drawing.Point(20, 25)
        Me.lblDesde.Name = "lblDesde"
        Me.lblDesde.Size = New System.Drawing.Size(41, 13)
        Me.lblDesde.TabIndex = 2
        Me.lblDesde.Text = "Desde:"
        '
        'dtpHasta
        '
        Me.dtpHasta.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.dtpHasta.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpHasta.Location = New System.Drawing.Point(246, 19)
        Me.dtpHasta.Name = "dtpHasta"
        Me.dtpHasta.Size = New System.Drawing.Size(104, 20)
        Me.dtpHasta.TabIndex = 1
        '
        'dtpDesde
        '
        Me.dtpDesde.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.dtpDesde.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpDesde.Location = New System.Drawing.Point(68, 19)
        Me.dtpDesde.Name = "dtpDesde"
        Me.dtpDesde.Size = New System.Drawing.Size(96, 20)
        Me.dtpDesde.TabIndex = 0
        Me.dtpDesde.Value = New Date(2007, 1, 10, 0, 0, 0, 0)
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.optTipoVenta)
        Me.GroupBox2.Controls.Add(Me.optResumido)
        Me.GroupBox2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.GroupBox2.Location = New System.Drawing.Point(12, 115)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(357, 54)
        Me.GroupBox2.TabIndex = 1
        Me.GroupBox2.TabStop = false
        Me.GroupBox2.Text = "Tipo Informe"
        '
        'optTipoVenta
        '
        Me.optTipoVenta.AutoSize = true
        Me.optTipoVenta.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.optTipoVenta.Location = New System.Drawing.Point(138, 25)
        Me.optTipoVenta.Name = "optTipoVenta"
        Me.optTipoVenta.Size = New System.Drawing.Size(111, 17)
        Me.optTipoVenta.TabIndex = 1
        Me.optTipoVenta.Text = "Por Tipo de Venta"
        '
        'optResumido
        '
        Me.optResumido.AutoSize = true
        Me.optResumido.Checked = true
        Me.optResumido.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.optResumido.Location = New System.Drawing.Point(23, 25)
        Me.optResumido.Name = "optResumido"
        Me.optResumido.Size = New System.Drawing.Size(72, 17)
        Me.optResumido.TabIndex = 0
        Me.optResumido.TabStop = true
        Me.optResumido.Text = "Resumido"
        '
        'btnConfirmar
        '
        Me.btnConfirmar.Location = New System.Drawing.Point(287, 314)
        Me.btnConfirmar.Name = "btnConfirmar"
        Me.btnConfirmar.Size = New System.Drawing.Size(75, 23)
        Me.btnConfirmar.TabIndex = 6
        Me.btnConfirmar.Text = "Aceptar"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.txtLimiteVentas)
        Me.GroupBox1.Controls.Add(Me.ChkAllCities)
        Me.GroupBox1.Controls.Add(Me.CmbCities)
        Me.GroupBox1.Controls.Add(Me.cboOficina)
        Me.GroupBox1.Controls.Add(Me.chkTodas)
        Me.GroupBox1.Controls.Add(Me.lblMoneda)
        Me.GroupBox1.Controls.Add(Me.cboMoneda)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 170)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(358, 134)
        Me.GroupBox1.TabIndex = 17
        Me.GroupBox1.TabStop = false
        '
        'Label2
        '
        Me.Label2.AutoSize = true
        Me.Label2.Location = New System.Drawing.Point(20, 46)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(75, 13)
        Me.Label2.TabIndex = 16
        Me.Label2.Text = "Límite Ventas:"
        Me.Label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'txtLimiteVentas
        '
        Me.txtLimiteVentas.Location = New System.Drawing.Point(156, 47)
        Me.txtLimiteVentas.Name = "txtLimiteVentas"
        Me.txtLimiteVentas.Size = New System.Drawing.Size(194, 20)
        Me.txtLimiteVentas.TabIndex = 15
        Me.txtLimiteVentas.Text = "0"
        Me.txtLimiteVentas.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'ChkAllCities
        '
        Me.ChkAllCities.AutoSize = true
        Me.ChkAllCities.Checked = true
        Me.ChkAllCities.CheckState = System.Windows.Forms.CheckState.Checked
        Me.ChkAllCities.Location = New System.Drawing.Point(23, 76)
        Me.ChkAllCities.Name = "ChkAllCities"
        Me.ChkAllCities.Size = New System.Drawing.Size(119, 17)
        Me.ChkAllCities.TabIndex = 14
        Me.ChkAllCities.Text = "Todas las Ciudades"
        '
        'CmbCities
        '
        Me.CmbCities.Location = New System.Drawing.Point(156, 73)
        Me.CmbCities.Name = "CmbCities"
        Me.CmbCities.Size = New System.Drawing.Size(194, 21)
        Me.CmbCities.TabIndex = 13
        '
        'cboOficina
        '
        Me.cboOficina.Enabled = false
        Me.cboOficina.Location = New System.Drawing.Point(156, 100)
        Me.cboOficina.Name = "cboOficina"
        Me.cboOficina.Size = New System.Drawing.Size(194, 21)
        Me.cboOficina.TabIndex = 12
        '
        'chkTodas
        '
        Me.chkTodas.AutoSize = true
        Me.chkTodas.Checked = true
        Me.chkTodas.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkTodas.Location = New System.Drawing.Point(22, 101)
        Me.chkTodas.Name = "chkTodas"
        Me.chkTodas.Size = New System.Drawing.Size(113, 17)
        Me.chkTodas.TabIndex = 11
        Me.chkTodas.Text = "Todas las Oficinas"
        '
        'lblMoneda
        '
        Me.lblMoneda.AutoSize = true
        Me.lblMoneda.Location = New System.Drawing.Point(20, 23)
        Me.lblMoneda.Name = "lblMoneda"
        Me.lblMoneda.Size = New System.Drawing.Size(46, 13)
        Me.lblMoneda.TabIndex = 10
        Me.lblMoneda.Text = "Moneda"
        '
        'cboMoneda
        '
        Me.cboMoneda.Location = New System.Drawing.Point(156, 20)
        Me.cboMoneda.Name = "cboMoneda"
        Me.cboMoneda.Size = New System.Drawing.Size(194, 21)
        Me.cboMoneda.TabIndex = 9
        '
        'SalesByClient
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.Controls.Add(Me.btnConfirmar)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.grpRango)
        Me.Controls.Add(Me.GroupBox1)
        Me.Name = "SalesByClient"
        Me.Size = New System.Drawing.Size(373, 340)
        Me.Controls.SetChildIndex(Me.GroupBox1, 0)
        Me.Controls.SetChildIndex(Me.grpRango, 0)
        Me.Controls.SetChildIndex(Me.GroupBox2, 0)
        Me.Controls.SetChildIndex(Me.btnConfirmar, 0)
        Me.grpRango.ResumeLayout(false)
        Me.grpRango.PerformLayout
        Me.GroupBox2.ResumeLayout(false)
        Me.GroupBox2.PerformLayout
        Me.GroupBox1.ResumeLayout(false)
        Me.GroupBox1.PerformLayout
        Me.ResumeLayout(false)

End Sub

#End Region

        Private Sub SalesByClient_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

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

            Me.cboOficina.Enabled = False

            Call LoadCoins()
            strCityIataCode = ""
            RemoveHandler CmbCities.SelectedIndexChanged, AddressOf CmbCities_SelectedIndexChanged
            Call ListCities()
            Call ListBranches()

            AddHandler CmbCities.SelectedIndexChanged, AddressOf CmbCities_SelectedIndexChanged

            'Call mListTravelAgencyBranches()
            Me.dtpDesde.Value = Now
            Me.dtpHasta.Value = Now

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

                Me.cboOficina.DataSource = Nothing
                Me.cboOficina.Items.Clear()
                Me.cboOficina.DataSource = dsBranch.Tables(0)
                Me.cboOficina.DisplayMember = "Name"
                Me.cboOficina.ValueMember = "ID"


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

        Private Sub LoadCoins()
            Dim objDb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
            Dim drCoin As SqlClient.SqlDataReader
            Dim i As Integer

            objDb.UDLFile = System.Environment.SystemDirectory & "/databasesConnections/" & gstrBackOfficeUDLName
            objDb.SPName = "sp_list_Coins"
            objDb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataReader
            Try
                If objDb.ExecuteSP() Then
                    drCoin = objDb.SqlDataReader
                    Do While drCoin.Read
                        cboMoneda.Items.Add(drCoin("IATACODE"))
                        ReDim Preserve LocalCoin(i)
                        LocalCoin(i) = drCoin("islocal")
                        i += 1
                    Loop
                    objDb = Nothing

                    For i = 0 To LocalCoin.GetUpperBound(0)
                        If LocalCoin(i) = True Then
                            cboMoneda.SelectedIndex = i
                        End If
                    Next

                Else
                    MessageBox.Show("Imposible Traer listado de Monedas", "Listado Monedas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
            Catch ex As Exception
                MessageBox.Show("Imposible Traer listado de Monedas", "Listado Monedas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try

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


                Me.cboOficina.DataSource = Nothing
                Me.cboOficina.Items.Clear()

                Me.cboOficina.DataSource = dsTravelAgencyBranches.Tables(0)
                Me.cboOficina.DisplayMember = "Name"
                Me.cboOficina.ValueMember = "ID"

                dsTravelAgencyBranches = Nothing


            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                objTravelAgencyBranches = Nothing
                dsTravelAgencyBranches = Nothing
            End Try
        End Sub



        Private Sub btnConfirmar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnConfirmar.Click

            Dim objDatabase As New DataBaseCompV2.clsDbOperation

            objDatabase.SPName = "usp_ReadInvoiceDetailRanking"

            Dim strNomInforme As String
            strNomInforme = "rptRankingClientes.rpt"

            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            objParameters = New Collection

            AddParameter("@InitialDate", DbType.DateTime, Me.dtpDesde.Value, ParameterDirection.Input)
            AddParameter("@FinalDate", DbType.DateTime, Me.dtpHasta.Value, ParameterDirection.Input)

            If Me.chkTodas.Checked = True Then
                AddParameter("@TravelAgencyBranchId", DbType.Int32, 0, ParameterDirection.Input)
            Else
                AddParameter("@TravelAgencyBranchId", DbType.Int32, Me.cboOficina.SelectedValue, ParameterDirection.Input)

            End If

            If Me.ChkAllCities.Checked = True Then
                AddParameter("@CityBranchIataCode", DbType.String, "", ParameterDirection.Input)
            Else
                AddParameter("@CityBranchIataCode", DbType.String, Me.CmbCities.SelectedValue, ParameterDirection.Input)
            End If

            If cboMoneda.Text = "COP" Then
                AddParameter("@COPCoin", DbType.Int32, 1, ParameterDirection.Input)
            Else
                AddParameter("@COPCoin", DbType.Int32, 0, ParameterDirection.Input)
            End If

            If objDatabase.ExecuteSP(objParameters) Then

                Dim dsClientesCC As DataSet
                dsClientesCC = objDatabase.Dataset

                Dim rptReport As New Integra_Report.Integra_report.ReportDocument
                Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table

                rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Sales\" & strNomInforme)

                rptReport.SetParameterValue("InitialDate", Me.dtpDesde.Value)
                rptReport.SetParameterValue("FinalDate", Me.dtpHasta.Value)
                rptReport.SetParameterValue("SalesLimit", Me.txtLimiteVentas.Text)
                rptReport.SetParameterValue("Agency", gstrtravelAgencyName)

                If cboMoneda.Text = "COP" Then
                    rptReport.SetParameterValue("COPCoin", True)
                Else
                    rptReport.SetParameterValue("COPCoin", False)
                End If

                If optTipoVenta.Checked Then
                    rptReport.SetParameterValue("Detallado", True)
                Else
                    rptReport.SetParameterValue("Detallado", False)
                End If

                tbCurrent = rptReport.Database.Tables(0)
                tbCurrent.SetDataSource(dsClientesCC.Tables(0))

                Dim objfrmReportView As frmReportView
                objfrmReportView = New frmReportView
                ' objfrmReportView.Tittle = me.tittle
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

        End Sub

        Private Sub chkTodas_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkTodas.Click

            If chkTodas.Checked = True Then
                cboOficina.Enabled = False
            Else
                cboOficina.Enabled = True

            End If

        End Sub

        Private Sub ChkAllCities_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ChkAllCities.CheckedChanged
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

        Private Sub chkTodas_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkTodas.CheckedChanged
            If Me.chkTodas.Checked = True Then
                Me.cboOficina.Enabled = False
                strCityIataCode = ""
                intBranchID = 0

            Else
                Me.cboOficina.Enabled = True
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

        Private Sub txtLimiteVentas_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtLimiteVentas.KeyPress
            If Not IsNumeric(e.KeyChar) Then
                If Not Asc(e.KeyChar) = 8 Then
                    e.Handled = True
                End If
            End If
        End Sub
    End Class
End Namespace

