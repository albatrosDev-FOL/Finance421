Imports CrystalDecisions.CrystalReports.Engine
Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.IO

Namespace Billing_IO
    Public Class frmSalesByOtherProducts
        Inherits IntegraMenuUserC.ucIntegraBase
        Public Event Desechar(ByVal TagID As Integer)



        Private FecIni As Date
        Private FecFin As Date
        Private IdProduct As Integer
        Private Idsupplier As Integer
        Private striataCode As String
        Dim objParameters As Collection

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
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents dtpFecIni As System.Windows.Forms.DateTimePicker
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents dtpFecFin As System.Windows.Forms.DateTimePicker
        Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents cboProduct As System.Windows.Forms.ComboBox
        Friend WithEvents btnAceptar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents chkAllProduct As System.Windows.Forms.CheckBox
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents rdbtnOnersupplier As System.Windows.Forms.RadioButton
        Friend WithEvents rdbtnAllSupplier As System.Windows.Forms.RadioButton
        Friend WithEvents lblSupplier As System.Windows.Forms.Label
        Friend WithEvents txtSupplier As System.Windows.Forms.TextBox
        Friend WithEvents btnFindSupplier As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents lblNameSupplier As System.Windows.Forms.Label
        Friend WithEvents ChkAllCities As System.Windows.Forms.CheckBox
        Friend WithEvents CmbCities As System.Windows.Forms.ComboBox
        Friend WithEvents ChkAllBranches As System.Windows.Forms.CheckBox
        Friend WithEvents cboListTravelAgencyBranchesInit As System.Windows.Forms.ComboBox
        Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
        Friend WithEvents GroupBox4 As System.Windows.Forms.GroupBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmSalesByOtherProducts))
            Me.grpBox1 = New System.Windows.Forms.GroupBox()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.dtpFecIni = New System.Windows.Forms.DateTimePicker()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.dtpFecFin = New System.Windows.Forms.DateTimePicker()
            Me.GroupBox2 = New System.Windows.Forms.GroupBox()
            Me.chkAllProduct = New System.Windows.Forms.CheckBox()
            Me.cboProduct = New System.Windows.Forms.ComboBox()
            Me.btnAceptar = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.rdbtnOnersupplier = New System.Windows.Forms.RadioButton()
            Me.rdbtnAllSupplier = New System.Windows.Forms.RadioButton()
            Me.lblSupplier = New IntegraMenuUserC.uscLabel()
            Me.txtSupplier = New System.Windows.Forms.TextBox()
            Me.btnFindSupplier = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.lblNameSupplier = New IntegraMenuUserC.uscLabel()
            Me.ChkAllCities = New System.Windows.Forms.CheckBox()
            Me.CmbCities = New System.Windows.Forms.ComboBox()
            Me.ChkAllBranches = New System.Windows.Forms.CheckBox()
            Me.cboListTravelAgencyBranchesInit = New System.Windows.Forms.ComboBox()
            Me.GroupBox3 = New System.Windows.Forms.GroupBox()
            Me.GroupBox4 = New System.Windows.Forms.GroupBox()
            Me.grpBox1.SuspendLayout()
            Me.GroupBox2.SuspendLayout()
            Me.GroupBox1.SuspendLayout()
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
            'grpBox1
            '
            Me.grpBox1.Controls.Add(Me.Label2)
            Me.grpBox1.Controls.Add(Me.dtpFecIni)
            Me.grpBox1.Controls.Add(Me.Label1)
            Me.grpBox1.Controls.Add(Me.dtpFecFin)
            Me.grpBox1.Location = New System.Drawing.Point(3, 57)
            Me.grpBox1.Name = "grpBox1"
            Me.grpBox1.Size = New System.Drawing.Size(359, 52)
            Me.grpBox1.TabIndex = 0
            Me.grpBox1.TabStop = False
            Me.grpBox1.Text = "Incluir Ventas "
            '
            'Label2
            '
            Me.Label2.Location = New System.Drawing.Point(8, 22)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(48, 22)
            Me.Label2.TabIndex = 16
            Me.Label2.Text = "Desde :"
            '
            'dtpFecIni
            '
            Me.dtpFecIni.CustomFormat = "dd/MM/yyyy"
            Me.dtpFecIni.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpFecIni.Location = New System.Drawing.Point(56, 22)
            Me.dtpFecIni.Name = "dtpFecIni"
            Me.dtpFecIni.Size = New System.Drawing.Size(96, 20)
            Me.dtpFecIni.TabIndex = 1
            '
            'Label1
            '
            Me.Label1.Location = New System.Drawing.Point(168, 22)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(48, 22)
            Me.Label1.TabIndex = 0
            Me.Label1.Text = "Hasta :"
            '
            'dtpFecFin
            '
            Me.dtpFecFin.CustomFormat = "dd/MM/yyyy"
            Me.dtpFecFin.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpFecFin.Location = New System.Drawing.Point(216, 22)
            Me.dtpFecFin.Name = "dtpFecFin"
            Me.dtpFecFin.Size = New System.Drawing.Size(96, 20)
            Me.dtpFecFin.TabIndex = 2
            '
            'GroupBox2
            '
            Me.GroupBox2.Controls.Add(Me.chkAllProduct)
            Me.GroupBox2.Controls.Add(Me.cboProduct)
            Me.GroupBox2.Location = New System.Drawing.Point(3, 235)
            Me.GroupBox2.Name = "GroupBox2"
            Me.GroupBox2.Size = New System.Drawing.Size(359, 52)
            Me.GroupBox2.TabIndex = 3
            Me.GroupBox2.TabStop = False
            Me.GroupBox2.Text = "Seleccion Producto"
            '
            'chkAllProduct
            '
            Me.chkAllProduct.Checked = True
            Me.chkAllProduct.CheckState = System.Windows.Forms.CheckState.Checked
            Me.chkAllProduct.Location = New System.Drawing.Point(232, 22)
            Me.chkAllProduct.Name = "chkAllProduct"
            Me.chkAllProduct.Size = New System.Drawing.Size(72, 15)
            Me.chkAllProduct.TabIndex = 4
            Me.chkAllProduct.Text = "Todos"
            '
            'cboProduct
            '
            Me.cboProduct.Enabled = False
            Me.cboProduct.Location = New System.Drawing.Point(16, 22)
            Me.cboProduct.Name = "cboProduct"
            Me.cboProduct.Size = New System.Drawing.Size(200, 21)
            Me.cboProduct.TabIndex = 5
            '
            'btnAceptar
            '
            Me.btnAceptar.Location = New System.Drawing.Point(263, 389)
            Me.btnAceptar.Name = "btnAceptar"
            Me.btnAceptar.Size = New System.Drawing.Size(88, 21)
            Me.btnAceptar.TabIndex = 11
            Me.btnAceptar.Text = "Aceptar"
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.rdbtnOnersupplier)
            Me.GroupBox1.Controls.Add(Me.rdbtnAllSupplier)
            Me.GroupBox1.Controls.Add(Me.lblSupplier)
            Me.GroupBox1.Controls.Add(Me.txtSupplier)
            Me.GroupBox1.Controls.Add(Me.btnFindSupplier)
            Me.GroupBox1.Controls.Add(Me.lblNameSupplier)
            Me.GroupBox1.Location = New System.Drawing.Point(3, 294)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(359, 82)
            Me.GroupBox1.TabIndex = 6
            Me.GroupBox1.TabStop = False
            Me.GroupBox1.Text = "Selección Proveedor"
            '
            'rdbtnOnersupplier
            '
            Me.rdbtnOnersupplier.Location = New System.Drawing.Point(160, 22)
            Me.rdbtnOnersupplier.Name = "rdbtnOnersupplier"
            Me.rdbtnOnersupplier.Size = New System.Drawing.Size(104, 15)
            Me.rdbtnOnersupplier.TabIndex = 8
            Me.rdbtnOnersupplier.Text = "Un Proveedor"
            '
            'rdbtnAllSupplier
            '
            Me.rdbtnAllSupplier.Checked = True
            Me.rdbtnAllSupplier.Location = New System.Drawing.Point(16, 22)
            Me.rdbtnAllSupplier.Name = "rdbtnAllSupplier"
            Me.rdbtnAllSupplier.Size = New System.Drawing.Size(158, 15)
            Me.rdbtnAllSupplier.TabIndex = 7
            Me.rdbtnAllSupplier.TabStop = True
            Me.rdbtnAllSupplier.Text = "Todos los Proveedores"
            '
            'lblSupplier
            '
            Me.lblSupplier.Location = New System.Drawing.Point(16, 52)
            Me.lblSupplier.Name = "lblSupplier"
            Me.lblSupplier.Size = New System.Drawing.Size(64, 15)
            Me.lblSupplier.TabIndex = 12
            Me.lblSupplier.Text = "Proveedor :"
            Me.lblSupplier.Visible = False
            '
            'txtSupplier
            '
            Me.txtSupplier.Location = New System.Drawing.Point(80, 52)
            Me.txtSupplier.Name = "txtSupplier"
            Me.txtSupplier.Size = New System.Drawing.Size(64, 20)
            Me.txtSupplier.TabIndex = 9
            Me.txtSupplier.Visible = False
            '
            'btnFindSupplier
            '
            Me.btnFindSupplier.Location = New System.Drawing.Point(152, 52)
            Me.btnFindSupplier.Name = "btnFindSupplier"
            Me.btnFindSupplier.Size = New System.Drawing.Size(22, 19)
            Me.btnFindSupplier.TabIndex = 10
            Me.btnFindSupplier.Text = "..."
            Me.btnFindSupplier.Visible = False
            '
            'lblNameSupplier
            '
            Me.lblNameSupplier.Location = New System.Drawing.Point(184, 52)
            Me.lblNameSupplier.Name = "lblNameSupplier"
            Me.lblNameSupplier.Size = New System.Drawing.Size(128, 21)
            Me.lblNameSupplier.TabIndex = 15
            Me.lblNameSupplier.Visible = False
            '
            'ChkAllCities
            '
            Me.ChkAllCities.Checked = True
            Me.ChkAllCities.CheckState = System.Windows.Forms.CheckState.Checked
            Me.ChkAllCities.Location = New System.Drawing.Point(232, 22)
            Me.ChkAllCities.Name = "ChkAllCities"
            Me.ChkAllCities.Size = New System.Drawing.Size(80, 15)
            Me.ChkAllCities.TabIndex = 22
            Me.ChkAllCities.Text = "Todas"
            '
            'CmbCities
            '
            Me.CmbCities.Enabled = False
            Me.CmbCities.Location = New System.Drawing.Point(16, 22)
            Me.CmbCities.Name = "CmbCities"
            Me.CmbCities.Size = New System.Drawing.Size(200, 21)
            Me.CmbCities.TabIndex = 21
            '
            'ChkAllBranches
            '
            Me.ChkAllBranches.Checked = True
            Me.ChkAllBranches.CheckState = System.Windows.Forms.CheckState.Checked
            Me.ChkAllBranches.Location = New System.Drawing.Point(232, 22)
            Me.ChkAllBranches.Name = "ChkAllBranches"
            Me.ChkAllBranches.Size = New System.Drawing.Size(80, 22)
            Me.ChkAllBranches.TabIndex = 25
            Me.ChkAllBranches.Text = "Todas"
            '
            'cboListTravelAgencyBranchesInit
            '
            Me.cboListTravelAgencyBranchesInit.Enabled = False
            Me.cboListTravelAgencyBranchesInit.Location = New System.Drawing.Point(16, 22)
            Me.cboListTravelAgencyBranchesInit.Name = "cboListTravelAgencyBranchesInit"
            Me.cboListTravelAgencyBranchesInit.Size = New System.Drawing.Size(200, 21)
            Me.cboListTravelAgencyBranchesInit.TabIndex = 24
            '
            'GroupBox3
            '
            Me.GroupBox3.Controls.Add(Me.ChkAllCities)
            Me.GroupBox3.Controls.Add(Me.CmbCities)
            Me.GroupBox3.Location = New System.Drawing.Point(3, 116)
            Me.GroupBox3.Name = "GroupBox3"
            Me.GroupBox3.Size = New System.Drawing.Size(359, 52)
            Me.GroupBox3.TabIndex = 26
            Me.GroupBox3.TabStop = False
            Me.GroupBox3.Text = "Seleccion Ciudad"
            '
            'GroupBox4
            '
            Me.GroupBox4.Controls.Add(Me.ChkAllBranches)
            Me.GroupBox4.Controls.Add(Me.cboListTravelAgencyBranchesInit)
            Me.GroupBox4.Location = New System.Drawing.Point(3, 175)
            Me.GroupBox4.Name = "GroupBox4"
            Me.GroupBox4.Size = New System.Drawing.Size(359, 52)
            Me.GroupBox4.TabIndex = 27
            Me.GroupBox4.TabStop = False
            Me.GroupBox4.Text = "Seleccion Sucursal"
            '
            'frmSalesByOtherProducts
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.GroupBox4)
            Me.Controls.Add(Me.GroupBox3)
            Me.Controls.Add(Me.GroupBox1)
            Me.Controls.Add(Me.btnAceptar)
            Me.Controls.Add(Me.GroupBox2)
            Me.Controls.Add(Me.grpBox1)
            Me.Name = "frmSalesByOtherProducts"
            Me.Size = New System.Drawing.Size(365, 415)
            Me.Controls.SetChildIndex(Me.grpBox1, 0)
            Me.Controls.SetChildIndex(Me.GroupBox2, 0)
            Me.Controls.SetChildIndex(Me.btnAceptar, 0)
            Me.Controls.SetChildIndex(Me.GroupBox1, 0)
            Me.Controls.SetChildIndex(Me.GroupBox3, 0)
            Me.Controls.SetChildIndex(Me.GroupBox4, 0)
            Me.grpBox1.ResumeLayout(False)
            Me.GroupBox2.ResumeLayout(False)
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            Me.GroupBox3.ResumeLayout(False)
            Me.GroupBox4.ResumeLayout(False)
            Me.ResumeLayout(False)

        End Sub

#End Region

        Private Sub chkAllProduct_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAllProduct.CheckedChanged
            If chkAllProduct.Checked = True Then
                cboProduct.Enabled = False
            Else
                cboProduct.Enabled = True
            End If
        End Sub

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)

            Select Case intButtomIndex

                Case 10 'Salir

                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select

        End Sub

        Private Sub LoadProduct()
            Dim dsProducts As DataSet
            Dim dsProductsClone As DataSet
            Dim oProducts As New Products.clsProducts
            Dim vRow As DataRow

            oProducts.UdlFileName = gstrBackOfficeUDLName
            oProducts.TravelAgencyBranchID = gintTravelAgencyBranchID
            Try

                oProducts.Description = "%"
                dsProducts = oProducts.ListAll
                dsProductsClone = dsProducts.Clone
                For Each vRow In dsProducts.Tables(0).Select("ProductTypeId<>5")
                    vRow.Delete()
                Next

                cboProduct.DataSource = dsProducts.Tables(0)
                cboProduct.DisplayMember = "Description"
                cboProduct.ValueMember = "ID"

            Catch ex As Exception
                MessageBox.Show("Imposible cargar Productos" & vbNewLine & ex.Message, "Listado Productos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try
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
            Dim intCant As Integer

            Try
                objBranch.UdlFileName = gstrBackOfficeUDLName
                objBranch.CityIataCode = striataCode

                dsBranch = objBranch.ListBranchByIATACode

                Me.cboListTravelAgencyBranchesInit.DataSource = Nothing
                Me.cboListTravelAgencyBranchesInit.Items.Clear()
                Me.cboListTravelAgencyBranchesInit.DataSource = dsBranch.Tables(0)
                Me.cboListTravelAgencyBranchesInit.DisplayMember = "Name"
                Me.cboListTravelAgencyBranchesInit.ValueMember = "ID"

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objBranch = Nothing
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

        Private Sub btnAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAceptar.Click

            If rdbtnOnersupplier.Checked And Me.lblSupplier.Tag = 0 Then
                MsgBox("Ingrese un proveedor", MsgBoxStyle.Information, Me.Text)
                Exit Sub
            End If

            Try
                FecIni = dtpFecIni.Value
                FecFin = dtpFecFin.Value
                If chkAllProduct.Checked = True Then
                    IdProduct = 0
                Else
                    IdProduct = cboProduct.SelectedValue
                End If
                If rdbtnAllSupplier.Checked = True Then
                    Idsupplier = 0
                Else
                    Idsupplier = lblSupplier.Tag
                End If

                Dim objDatabase As New DataBaseCompV2.clsDbOperation

                objDatabase.SPName = "sp_ReadInvoiceDetail"

                Dim strNomInforme As String
                strNomInforme = "\Reports\Billing\rptSalesByOtherProducts.rpt"

                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
                objParameters = New Collection

                AddParameter("@InitialDocDate", DbType.DateTime, Me.dtpFecIni.Value, ParameterDirection.Input)
                AddParameter("@FinalDocDate", DbType.DateTime, Me.dtpFecFin.Value, ParameterDirection.Input)
                AddParameter("@supThirdPartyId", DbType.Int32, Idsupplier, ParameterDirection.Input)
                AddParameter("@ProductTypeId", DbType.Int32, 5, ParameterDirection.Input)
                AddParameter("@ProductId", DbType.Int32, IdProduct, ParameterDirection.Input)
                AddParameter("@ShowActiveInvoiceAndReference", DbType.Boolean, True, ParameterDirection.Input)

                If Not ChkAllCities.Checked Then
                    AddParameter("@CityBranchIATA", DbType.String, CmbCities.SelectedValue, ParameterDirection.Input)
                End If
                If Not ChkAllBranches.Checked Then
                    AddParameter("@TravelAgencyBranchId", DbType.Int32, cboListTravelAgencyBranchesInit.SelectedValue, ParameterDirection.Input)
                End If

                If objDatabase.ExecuteSP(objParameters) Then
                    Dim dsDetailSales As DataSet
                    dsDetailSales = objDatabase.Dataset

                    Dim rptReport As New Integra_Report.Integra_report.ReportDocument
                    Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table

                    rptReport.Load(Application.StartupPath & strNomInforme)
                    rptReport.SetParameterValue("InitialDate", Me.dtpFecIni.Value)
                    rptReport.SetParameterValue("FinalDate", Me.dtpFecFin.Value)
                    rptReport.SetParameterValue("COPCoin", True)
                    rptReport.SetParameterValue("Agency", gstrtravelAgencyName)



                    tbCurrent = rptReport.Database.Tables(0)
                    tbCurrent.SetDataSource(dsDetailSales.Tables(0))

                    Dim objfrmReportView As frmReportView
                    objfrmReportView = New frmReportView
                    objfrmReportView.Tittle = Me.Tittle
                    objfrmReportView.Source = rptReport
                    objfrmReportView.WindowState = FormWindowState.Maximized

                    objfrmReportView.Show()
                    objfrmReportView = Nothing

                    dsDetailSales = Nothing
                Else
                    MsgBox("Error al generar el reporte " & objDatabase.ErrorNumber.ToString & " " & objDatabase.ErrorDescription)
                End If


            Catch ex As Exception

            End Try
            'PrintSalesByOtherProducts(IdProduct, FecIni, FecFin, Idsupplier)
        End Sub

        Private Function PrintSalesByOtherProducts(ByVal IdProduct As Integer, ByVal FecIni As Date, ByVal FecFin As Date, ByVal IdSupplier As Integer)

            Dim rptReport As New Integra_Report.Integra_report.ReportDocument
            Dim oCrParam As New CrystalDecisions.Shared.ParameterField
            'application.LocalUserAppDataPath
            Dim MyTable As CrystalDecisions.CrystalReports.Engine.Table
            Dim myLogin As CrystalDecisions.Shared.TableLogOnInfo

            Try
                rptReport.Load((Directory.GetCurrentDirectory().ToString() & "\Reports") & "\Billing\rptSalesbyOtherProducts.rpt")
                rptReport.SetParameterValue("IdProduct", IdProduct)
                rptReport.SetParameterValue("FecIni", FecIni)
                rptReport.SetParameterValue("FecFin", FecFin)
                rptReport.SetParameterValue("IdSupplier", IdSupplier)

            Catch ex As Exception
                MessageBox.Show("Imposible Generar Reporte", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try

            For Each MyTable In rptReport.Database.Tables
                myLogin = MyTable.LogOnInfo
                myLogin.ConnectionInfo.Password = gstrDBPassword
                myLogin.ConnectionInfo.UserID = gstrDBUser
                MyTable.ApplyLogOnInfo(myLogin)
            Next

            Dim objfrmReportView As frmReportView
            objfrmReportView = New frmReportView
            objfrmReportView.Tittle = Me.Tittle
            objfrmReportView.Source = rptReport
            ''objfrmReportView.crvReportView.RefreshReport()
            objfrmReportView.Show()
            ''objfrmReportView.crvReportView.RefreshReport()
            'objfrmReportView = Nothing

        End Function



        Private Sub rdbtnAllSupplier_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdbtnAllSupplier.CheckedChanged
            lblSupplier.Visible = False
            txtSupplier.Visible = False
            btnFindSupplier.Visible = False
            lblNameSupplier.Visible = False
        End Sub

        Private Sub rdbtnOnersupplier_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdbtnOnersupplier.CheckedChanged
            lblSupplier.Visible = True
            txtSupplier.Visible = True
            btnFindSupplier.Visible = True
            lblNameSupplier.Visible = True
        End Sub

        Private Sub btnFindSupplier_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFindSupplier.Click
            Dim objfrmSearchCustomer As New frmCustomerSearch
            objfrmSearchCustomer.SearchName = "Proveedores"
            objfrmSearchCustomer.ThirdPartyTypeID = 2
            objfrmSearchCustomer.LastName = False
            objfrmSearchCustomer.ShowDialog()

            If objfrmSearchCustomer.OK = True Then
                lblSupplier.Tag = objfrmSearchCustomer.Supplier.ThirdPartyID
                txtSupplier.Text = objfrmSearchCustomer.Supplier.AmadeusIataCode
                lblNameSupplier.Text = objfrmSearchCustomer.ThirdPartyName
                'mintThirdPartyID = objfrmSearchCustomer.Supplier.ThirdPartyID
                objfrmSearchCustomer = Nothing
            End If
        End Sub

        Private Sub frmSalesByOtherProducts_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Call LoadProduct()
            striataCode = ""
            RemoveHandler CmbCities.SelectedIndexChanged, AddressOf CmbCities_SelectedIndexChanged
            Call ListCities()
            Call ListBranchesInicial()
            AddHandler CmbCities.SelectedIndexChanged, AddressOf CmbCities_SelectedIndexChanged
            Me.lblSupplier.Tag = 0
        End Sub

        Private Sub ChkAllBranches_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ChkAllBranches.CheckedChanged
            If Me.ChkAllBranches.Checked Then
                Me.cboListTravelAgencyBranchesInit.Enabled = False
            Else
                Me.cboListTravelAgencyBranchesInit.Enabled = True
            End If
        End Sub

        Private Sub ChkAllCities_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ChkAllCities.CheckedChanged

            If Me.ChkAllCities.Checked Then
                Me.CmbCities.Enabled = False
            Else
                Me.CmbCities.Enabled = True
            End If

            If Not Me.CmbCities.SelectedValue Is Nothing Then
                striataCode = Me.CmbCities.SelectedValue
                Call ListBranchesInicial()
            End If
        End Sub

        Private Sub CmbCities_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles CmbCities.SelectedIndexChanged
            If Not Me.CmbCities.SelectedValue Is Nothing Then
                striataCode = Me.CmbCities.SelectedValue
                Call ListBranchesInicial()
            End If
        End Sub

    End Class

End Namespace
