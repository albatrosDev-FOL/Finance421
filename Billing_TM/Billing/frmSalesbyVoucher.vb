Imports CrystalDecisions.CrystalReports.Engine
Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.IO

Namespace Billing_IO
    Public Class frmSalesbyVoucher
        Inherits IntegraMenuUserC.ucIntegraBase
        Public Event Desechar(ByVal TagID As Integer)



        Dim IdCustomer As Integer
        Dim IdSupplier As Integer
        Dim FecIni As Date
        Dim FecFin As Date
        Private strCityIataCode As String
        Private intBranchID As Integer
        Private objParameters As Collection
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
        Friend WithEvents grpBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
        Friend WithEvents lblSupplier As System.Windows.Forms.Label
        Friend WithEvents txtSupplier As System.Windows.Forms.TextBox
        Friend WithEvents btnFindSupplier As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents frmOffices As System.Windows.Forms.GroupBox
        Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
        Friend WithEvents chkAllCities As System.Windows.Forms.CheckBox
        Friend WithEvents chkAllSuc As System.Windows.Forms.CheckBox
        Friend WithEvents dtpDateInitial As System.Windows.Forms.DateTimePicker
        Friend WithEvents dtpDateFinal As System.Windows.Forms.DateTimePicker
        Friend WithEvents cboCities As System.Windows.Forms.ComboBox
        Friend WithEvents cboTravelAgencyBranchs As System.Windows.Forms.ComboBox
        Friend WithEvents cmdAccept As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents optUSD As System.Windows.Forms.RadioButton
        Friend WithEvents optCOP As System.Windows.Forms.RadioButton
        Friend WithEvents chkAllSupplier As System.Windows.Forms.CheckBox
        Friend WithEvents Label3 As System.Windows.Forms.Label
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.components = New System.ComponentModel.Container()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmSalesbyVoucher))
            Me.grpBox1 = New System.Windows.Forms.GroupBox()
            Me.dtpDateInitial = New System.Windows.Forms.DateTimePicker()
            Me.dtpDateFinal = New System.Windows.Forms.DateTimePicker()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.chkAllSupplier = New System.Windows.Forms.CheckBox()
            Me.txtSupplier = New System.Windows.Forms.TextBox()
            Me.btnFindSupplier = New IntegraMenuUserC.uscIntegraBoton()
            Me.lblSupplier = New IntegraMenuUserC.uscLabel()
            Me.Label3 = New IntegraMenuUserC.uscLabel()
            Me.cmdAccept = New IntegraMenuUserC.uscIntegraBoton()
            Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
            Me.frmOffices = New System.Windows.Forms.GroupBox()
            Me.chkAllSuc = New System.Windows.Forms.CheckBox()
            Me.cboTravelAgencyBranchs = New System.Windows.Forms.ComboBox()
            Me.GroupBox3 = New System.Windows.Forms.GroupBox()
            Me.chkAllCities = New System.Windows.Forms.CheckBox()
            Me.cboCities = New System.Windows.Forms.ComboBox()
            Me.GroupBox2 = New System.Windows.Forms.GroupBox()
            Me.optUSD = New System.Windows.Forms.RadioButton()
            Me.optCOP = New System.Windows.Forms.RadioButton()
            Me.grpBox1.SuspendLayout()
            Me.GroupBox1.SuspendLayout()
            Me.frmOffices.SuspendLayout()
            Me.GroupBox3.SuspendLayout()
            Me.GroupBox2.SuspendLayout()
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
            Me.grpBox1.Controls.Add(Me.dtpDateInitial)
            Me.grpBox1.Controls.Add(Me.dtpDateFinal)
            Me.grpBox1.Controls.Add(Me.Label2)
            Me.grpBox1.Controls.Add(Me.Label1)
            Me.grpBox1.Location = New System.Drawing.Point(4, 75)
            Me.grpBox1.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.grpBox1.Name = "grpBox1"
            Me.grpBox1.Padding = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.grpBox1.Size = New System.Drawing.Size(484, 77)
            Me.grpBox1.TabIndex = 0
            Me.grpBox1.TabStop = False
            Me.grpBox1.Text = "Incluir Ventas "
            '
            'dtpDateInitial
            '
            Me.dtpDateInitial.CustomFormat = "dd/MM/yyyy"
            Me.dtpDateInitial.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpDateInitial.Location = New System.Drawing.Point(64, 29)
            Me.dtpDateInitial.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.dtpDateInitial.Name = "dtpDateInitial"
            Me.dtpDateInitial.Size = New System.Drawing.Size(127, 23)
            Me.dtpDateInitial.TabIndex = 1
            '
            'dtpDateFinal
            '
            Me.dtpDateFinal.CustomFormat = "dd/MM/yyyy"
            Me.dtpDateFinal.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpDateFinal.Location = New System.Drawing.Point(264, 29)
            Me.dtpDateFinal.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.dtpDateFinal.Name = "dtpDateFinal"
            Me.dtpDateFinal.Size = New System.Drawing.Size(127, 23)
            Me.dtpDateFinal.TabIndex = 2
            '
            'Label2
            '
            Me.Label2.Location = New System.Drawing.Point(11, 29)
            Me.Label2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(64, 29)
            Me.Label2.TabIndex = 16
            Me.Label2.Text = "Desde "
            '
            'Label1
            '
            Me.Label1.Location = New System.Drawing.Point(203, 29)
            Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(53, 20)
            Me.Label1.TabIndex = 0
            Me.Label1.Text = "Hasta "
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.chkAllSupplier)
            Me.GroupBox1.Controls.Add(Me.txtSupplier)
            Me.GroupBox1.Controls.Add(Me.btnFindSupplier)
            Me.GroupBox1.Controls.Add(Me.lblSupplier)
            Me.GroupBox1.Controls.Add(Me.Label3)
            Me.GroupBox1.Location = New System.Drawing.Point(4, 153)
            Me.GroupBox1.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Padding = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.GroupBox1.Size = New System.Drawing.Size(484, 136)
            Me.GroupBox1.TabIndex = 8
            Me.GroupBox1.TabStop = False
            Me.GroupBox1.Text = "Selección Proveedor"
            '
            'chkAllSupplier
            '
            Me.chkAllSupplier.Location = New System.Drawing.Point(21, 29)
            Me.chkAllSupplier.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.chkAllSupplier.Name = "chkAllSupplier"
            Me.chkAllSupplier.Size = New System.Drawing.Size(89, 29)
            Me.chkAllSupplier.TabIndex = 16
            Me.chkAllSupplier.Text = "Todos"
            '
            'txtSupplier
            '
            Me.txtSupplier.Location = New System.Drawing.Point(128, 64)
            Me.txtSupplier.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtSupplier.Name = "txtSupplier"
            Me.txtSupplier.Size = New System.Drawing.Size(201, 23)
            Me.txtSupplier.TabIndex = 11
            '
            'btnFindSupplier
            '
            Me.btnFindSupplier.Location = New System.Drawing.Point(341, 64)
            Me.btnFindSupplier.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.btnFindSupplier.Name = "btnFindSupplier"
            Me.btnFindSupplier.Size = New System.Drawing.Size(29, 25)
            Me.btnFindSupplier.TabIndex = 12
            Me.btnFindSupplier.Text = "..."
            Me.ToolTip1.SetToolTip(Me.btnFindSupplier, "Buscar Proveedores")
            '
            'lblSupplier
            '
            Me.lblSupplier.Location = New System.Drawing.Point(128, 97)
            Me.lblSupplier.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblSupplier.Name = "lblSupplier"
            Me.lblSupplier.Size = New System.Drawing.Size(235, 20)
            Me.lblSupplier.TabIndex = 12
            '
            'Label3
            '
            Me.Label3.Location = New System.Drawing.Point(21, 68)
            Me.Label3.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label3.Name = "Label3"
            Me.Label3.Size = New System.Drawing.Size(128, 20)
            Me.Label3.TabIndex = 17
            Me.Label3.Text = "Código IATA"
            '
            'cmdAccept
            '
            Me.cmdAccept.Location = New System.Drawing.Point(357, 575)
            Me.cmdAccept.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.cmdAccept.Name = "cmdAccept"
            Me.cmdAccept.Size = New System.Drawing.Size(117, 30)
            Me.cmdAccept.TabIndex = 14
            Me.cmdAccept.Text = "Aceptar"
            '
            'frmOffices
            '
            Me.frmOffices.Controls.Add(Me.chkAllSuc)
            Me.frmOffices.Controls.Add(Me.cboTravelAgencyBranchs)
            Me.frmOffices.Location = New System.Drawing.Point(8, 396)
            Me.frmOffices.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.frmOffices.Name = "frmOffices"
            Me.frmOffices.Padding = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.frmOffices.Size = New System.Drawing.Size(484, 90)
            Me.frmOffices.TabIndex = 15
            Me.frmOffices.TabStop = False
            Me.frmOffices.Text = "Sucursales"
            '
            'chkAllSuc
            '
            Me.chkAllSuc.Location = New System.Drawing.Point(21, 20)
            Me.chkAllSuc.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.chkAllSuc.Name = "chkAllSuc"
            Me.chkAllSuc.Size = New System.Drawing.Size(89, 29)
            Me.chkAllSuc.TabIndex = 13
            Me.chkAllSuc.Text = "Todas"
            '
            'cboTravelAgencyBranchs
            '
            Me.cboTravelAgencyBranchs.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.cboTravelAgencyBranchs.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboTravelAgencyBranchs.Enabled = False
            Me.cboTravelAgencyBranchs.Location = New System.Drawing.Point(25, 50)
            Me.cboTravelAgencyBranchs.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.cboTravelAgencyBranchs.Name = "cboTravelAgencyBranchs"
            Me.cboTravelAgencyBranchs.Size = New System.Drawing.Size(415, 25)
            Me.cboTravelAgencyBranchs.TabIndex = 11
            '
            'GroupBox3
            '
            Me.GroupBox3.Controls.Add(Me.chkAllCities)
            Me.GroupBox3.Controls.Add(Me.cboCities)
            Me.GroupBox3.Location = New System.Drawing.Point(8, 290)
            Me.GroupBox3.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.GroupBox3.Name = "GroupBox3"
            Me.GroupBox3.Padding = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.GroupBox3.Size = New System.Drawing.Size(484, 105)
            Me.GroupBox3.TabIndex = 16
            Me.GroupBox3.TabStop = False
            Me.GroupBox3.Text = "Ciudades"
            '
            'chkAllCities
            '
            Me.chkAllCities.Location = New System.Drawing.Point(21, 20)
            Me.chkAllCities.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.chkAllCities.Name = "chkAllCities"
            Me.chkAllCities.Size = New System.Drawing.Size(101, 29)
            Me.chkAllCities.TabIndex = 15
            Me.chkAllCities.Text = "Todas"
            '
            'cboCities
            '
            Me.cboCities.Enabled = False
            Me.cboCities.Location = New System.Drawing.Point(21, 59)
            Me.cboCities.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.cboCities.Name = "cboCities"
            Me.cboCities.Size = New System.Drawing.Size(319, 25)
            Me.cboCities.TabIndex = 14
            '
            'GroupBox2
            '
            Me.GroupBox2.Controls.Add(Me.optUSD)
            Me.GroupBox2.Controls.Add(Me.optCOP)
            Me.GroupBox2.Location = New System.Drawing.Point(8, 488)
            Me.GroupBox2.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.GroupBox2.Name = "GroupBox2"
            Me.GroupBox2.Padding = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.GroupBox2.Size = New System.Drawing.Size(484, 68)
            Me.GroupBox2.TabIndex = 17
            Me.GroupBox2.TabStop = False
            Me.GroupBox2.Text = "Moneda"
            '
            'optUSD
            '
            Me.optUSD.Location = New System.Drawing.Point(203, 29)
            Me.optUSD.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.optUSD.Name = "optUSD"
            Me.optUSD.Size = New System.Drawing.Size(96, 29)
            Me.optUSD.TabIndex = 1
            Me.optUSD.Text = "Dólares"
            '
            'optCOP
            '
            Me.optCOP.Checked = True
            Me.optCOP.Location = New System.Drawing.Point(43, 29)
            Me.optCOP.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.optCOP.Name = "optCOP"
            Me.optCOP.Size = New System.Drawing.Size(96, 29)
            Me.optCOP.TabIndex = 0
            Me.optCOP.TabStop = True
            Me.optCOP.Text = "Pesos"
            '
            'frmSalesbyVoucher
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 17.0!)
            Me.Controls.Add(Me.GroupBox2)
            Me.Controls.Add(Me.GroupBox3)
            Me.Controls.Add(Me.frmOffices)
            Me.Controls.Add(Me.cmdAccept)
            Me.Controls.Add(Me.grpBox1)
            Me.Controls.Add(Me.GroupBox1)
            Me.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.Name = "frmSalesbyVoucher"
            Me.Size = New System.Drawing.Size(496, 615)
            Me.Controls.SetChildIndex(Me.GroupBox1, 0)
            Me.Controls.SetChildIndex(Me.grpBox1, 0)
            Me.Controls.SetChildIndex(Me.cmdAccept, 0)
            Me.Controls.SetChildIndex(Me.frmOffices, 0)
            Me.Controls.SetChildIndex(Me.GroupBox3, 0)
            Me.Controls.SetChildIndex(Me.GroupBox2, 0)
            Me.grpBox1.ResumeLayout(False)
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            Me.frmOffices.ResumeLayout(False)
            Me.GroupBox3.ResumeLayout(False)
            Me.GroupBox2.ResumeLayout(False)
            Me.ResumeLayout(False)

        End Sub

#End Region




        Private Sub btnFindSupplier_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFindSupplier.Click

            Dim objfrmSearchCustomer As New frmCustomerSearch
            Dim objSupplier As Suppliers.clsSuppliers
            objfrmSearchCustomer.SearchName = "Proveedores"
            objfrmSearchCustomer.ThirdPartyTypeID = 2
            objfrmSearchCustomer.LastName = False
            objfrmSearchCustomer.ShowDialog()

            If objfrmSearchCustomer.OK = True Then
                objSupplier = objfrmSearchCustomer.Supplier
                lblSupplier.Tag = objSupplier.ThirdPartyID
                txtSupplier.Text = objSupplier.AmadeusIataCode
                lblSupplier.Text = objSupplier.ThirdParty.FirstName
                'mintThirdPartyID = objfrmSearchCustomer.Supplier.ThirdPartyID
                objfrmSearchCustomer = Nothing
            End If
        End Sub

        Private Sub cmdAccept_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAccept.Click

            Dim vSupplierId As Integer = Me.lblSupplier.Tag
            If chkAllSupplier.Checked Then
                vSupplierId = 0
            Else
                If vSupplierId = 0 Then
                    MessageBox.Show("Debe seleccionar un cliente", "Seleccione cliente", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If
            End If


            Dim vBranchId As Integer
            If Me.chkAllSuc.Checked Then
                vBranchId = 0
            Else
                vBranchId = Me.cboTravelAgencyBranchs.SelectedValue
            End If

            Dim vCityId As String
            If Me.chkAllCities.Checked Then
                vCityId = ""
            Else
                vCityId = Me.cboCities.SelectedValue
            End If

            Me.Cursor = System.Windows.Forms.Cursors.WaitCursor
            Try
                Dim objDatabase As New DataBaseCompV2.clsDbOperation

                objDatabase.SPName = "sp_ReadInvoiceDetail"

                Dim strNomInforme As String
                strNomInforme = "\Reports\Sales\rptSalesVouchers.rpt"

                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
                objParameters = New Collection

                AddParameter("@InitialDate", DbType.DateTime, Me.dtpDateInitial.Value, ParameterDirection.Input)
                AddParameter("@FinalDate", DbType.DateTime, Me.dtpDateFinal.Value, ParameterDirection.Input)
                AddParameter("@supThirdPartyId", DbType.Int32, vSupplierId, ParameterDirection.Input)
                AddParameter("@TravelAgencyBranchId", DbType.Int32, vBranchId, ParameterDirection.Input)
                AddParameter("@CityBranchIATA", DbType.String, vCityId, ParameterDirection.Input)
                ' filtro por productos tipo 4 (porcion terrestre)
                AddParameter("@ProductTypeId", DbType.Int32, 4, ParameterDirection.Input)

                If objDatabase.ExecuteSP(objParameters) Then

                    Dim dsDetailSales As DataSet
                    dsDetailSales = objDatabase.Dataset

                    Dim rptReport As New Integra_Report.Integra_report.ReportDocument
                    Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table

                    rptReport.Load(Application.StartupPath & strNomInforme)
                    rptReport.SetParameterValue("InitialDate", Me.dtpDateInitial.Value)
                    rptReport.SetParameterValue("FinalDate", Me.dtpDateFinal.Value)
                    rptReport.SetParameterValue("COPCoin", Me.optCOP.Checked)
                    rptReport.SetParameterValue("Agency", gstrtravelAgencyName)

                    tbCurrent = rptReport.Database.Tables(0)
                    tbCurrent.SetDataSource(dsDetailSales.Tables(0))

                    Dim objfrmReportView As frmReportView
                    objfrmReportView = New frmReportView
                    '  objfrmReportView.MdiParent = Me.MdiParent
                    objfrmReportView.Source = rptReport
                    objfrmReportView.WindowState = FormWindowState.Maximized

                    objfrmReportView.Show()
                    objfrmReportView = Nothing

                    dsDetailSales = Nothing

                Else
                    MsgBox("Error al generar el reporte " &
                            objDatabase.ErrorNumber.ToString &
                            objDatabase.ErrorDescription)
                End If
            Catch ex As Exception
                MsgBox("Error al generar reporte " & ex.Message, MsgBoxStyle.Critical)
            End Try
            Me.Cursor = System.Windows.Forms.Cursors.Default


        End Sub


        Private Function PrintSalesByVoucher(ByVal IdSupplier As Integer, ByVal FecIni As Date, ByVal FecFin As Date)
            Dim rptReport As New Integra_Report.Integra_report.ReportDocument
            Dim oCrParam As New CrystalDecisions.Shared.ParameterField
            Dim MyTable As CrystalDecisions.CrystalReports.Engine.Table
            Dim myLogin As CrystalDecisions.Shared.TableLogOnInfo
            'application.LocalUserAppDataPath

            Try
                If Me.chkAllSuc.Checked Then
                    intBranchID = 0
                Else
                    intBranchID = Me.cboTravelAgencyBranchs.SelectedValue
                    'rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Sales\rptSalesByVoucher.rpt")
                End If
                rptReport.Load((Directory.GetCurrentDirectory().ToString() & "\Reports") & "\Sales\rptSalesByVoucherT.rpt")
                rptReport.SetParameterValue("@SupplierId", IdSupplier)
                rptReport.SetParameterValue("@FecIni", FecIni)
                rptReport.SetParameterValue("@FecFin", FecFin)
                rptReport.SetParameterValue("@TravelAgencyBrancID", intBranchID)
                rptReport.SetParameterValue("@CityIataCode", strCityIataCode)

                For Each MyTable In rptReport.Database.Tables
                    myLogin = MyTable.LogOnInfo
                    myLogin.ConnectionInfo.Password = gstrDBPassword
                    myLogin.ConnectionInfo.UserID = gstrDBUser
                    MyTable.ApplyLogOnInfo(myLogin)
                Next

                Dim objfrmReportView As frmReportView
                objfrmReportView = New frmReportView
                '  objfrmReportView.MdiParent = Me.MdiParent
                objfrmReportView.Source = rptReport
                objfrmReportView.Show()
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try

        End Function



        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub

        Private Sub frmSalesbyVoucher_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)

            Call gTlbSaveToolBarState(Me.Name)
            strCityIataCode = Space(0)
            RemoveHandler cboCities.SelectedIndexChanged, AddressOf cboCities_SelectedIndexChanged
            Call ListCities()
            Call mLoadTravelAgencyBranches()
            AddHandler cboCities.SelectedIndexChanged, AddressOf cboCities_SelectedIndexChanged
            Me.chkAllCities.Checked = True
            Me.chkAllSuc.Checked = True
            Me.chkAllSupplier.Checked = True
        End Sub

        Private Sub mLoadTravelAgencyBranches()
            Dim objBranch As New TravelAgencies.clsTravelAgencyBranches
            Dim dsBranch As New DataSet
            Dim intCant As Integer

            Try
                objBranch.UdlFileName = gstrBackOfficeUDLName
                objBranch.CityIataCode = strCityIataCode

                dsBranch = objBranch.ListBranchByIATACode

                Me.cboTravelAgencyBranchs.DataSource = Nothing
                Me.cboTravelAgencyBranchs.Items.Clear()
                Me.cboTravelAgencyBranchs.DataSource = dsBranch.Tables(0)
                Me.cboTravelAgencyBranchs.DisplayMember = "Name"
                Me.cboTravelAgencyBranchs.ValueMember = "ID"


            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objBranch = Nothing
            End Try


        End Sub
        'Private Sub mLoadTravelAgencyBranches_()
        '    Dim dtDataTable As DataTable
        '    Dim dcDataColumn As DataColumn
        '    Dim drRow As DataRow
        '    Dim intIndex As Integer

        '    dtDataTable = New DataTable("TravelAgencyBranches")
        '    dcDataColumn = New DataColumn("ID", System.Type.GetType("System.Int32"))
        '    dcDataColumn.ReadOnly = False
        '    dtDataTable.Columns.Add(dcDataColumn)

        '    dcDataColumn = New DataColumn("Name", System.Type.GetType("System.String"))
        '    dcDataColumn.ReadOnly = False
        '    dtDataTable.Columns.Add(dcDataColumn)

        '    dcDataColumn = Nothing

        '    If gcolTravelAgencyBranches.Count > 1 Then
        '        drRow = dtDataTable.NewRow
        '        drRow("ID") = 0
        '        drRow("Name") = "Todas"
        '        dtDataTable.Rows.Add(drRow)

        '        Me.cboTravelAgencyBranchs.Enabled = True
        '    End If

        '    For intIndex = 1 To gcolTravelAgencyBranches.Count
        '        drRow = dtDataTable.NewRow
        '        drRow("ID") = gcolTravelAgencyBranches.Item(intIndex).ID
        '        drRow("Name") = gcolTravelAgencyBranches.Item(intIndex).Name
        '        dtDataTable.Rows.Add(drRow)
        '    Next

        '    Me.cboTravelAgencyBranchs.DataSource = dtDataTable
        '    Me.cboTravelAgencyBranchs.DisplayMember = "Name"
        '    Me.cboTravelAgencyBranchs.ValueMember = "ID"
        'End Sub
        Private Sub ListCities()
            Dim objCity As New Cities.clsCities
            Dim dsCities As New DataSet

            Try
                objCity.UdlFileName = gstrBackOfficeUDLName

                dsCities = objCity.ListByBranch

                Me.cboCities.DataSource = Nothing
                Me.cboCities.Items.Clear()
                Me.cboCities.DataSource = dsCities.Tables(0)
                Me.cboCities.DisplayMember = "Name"
                Me.cboCities.ValueMember = "IATACode"

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objCity = Nothing
            End Try

        End Sub
        Private Sub cboCities_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboCities.SelectedIndexChanged
            If Not Me.cboCities.SelectedValue Is Nothing Then
                strCityIataCode = Me.cboCities.SelectedValue
                Call mLoadTravelAgencyBranches()
            End If
        End Sub
        Private Sub chkAllCities_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAllCities.CheckedChanged
            If chkAllCities.Checked Then
                Me.cboCities.Enabled = False
                strCityIataCode = Space(0)
                Call mLoadTravelAgencyBranches()
            Else
                strCityIataCode = Me.cboCities.SelectedValue
                Call mLoadTravelAgencyBranches()
                Me.cboCities.Enabled = True
            End If
        End Sub

        Private Sub chkAllSuc_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAllSuc.CheckedChanged
            If chkAllSuc.Checked Then
                Me.cboTravelAgencyBranchs.Enabled = False
                intBranchID = 0
            Else
                Me.cboTravelAgencyBranchs.Enabled = True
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

        Private Sub chkAllSupplier_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAllSupplier.CheckedChanged
            Me.txtSupplier.Enabled = Not Me.chkAllSupplier.Checked
            Me.btnFindSupplier.Enabled = Not Me.chkAllSupplier.Checked
        End Sub


        Private Sub txtSupplier_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSupplier.Leave

            Dim objSupplier As Suppliers.clsSuppliers
            objSupplier = New Suppliers.clsSuppliers
            If Len(txtSupplier.Text) > 2 Then
                Try
                    With objSupplier
                        .UdlFileName = gstrBackOfficeUDLName
                        .ThirdParty.TravelAgencyBranchID = gintTravelAgencyBranchID
                        .AmadeusIataCode = Me.txtSupplier.Text
                        .LoadIataCode()
                        lblSupplier.Text = .ThirdParty.FirstName + " " + .ThirdParty.LastName
                        lblSupplier.Tag = .ThirdParty.ID
                    End With
                Catch ex As Exception
                    MessageBox.Show("Cliente no encontrado", "Ventas por producto", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                End Try
            End If

        End Sub


    End Class
End Namespace
