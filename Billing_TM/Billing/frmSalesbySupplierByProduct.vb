Imports CrystalDecisions.CrystalReports.Engine
Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.IO

Namespace Billing_IO
    Public Class frmSalesbySupplierByProduct
        Inherits IntegraMenuUserC.ucIntegraBase
        Public Event Desechar(ByVal TagID As Integer)



        Dim IdBranch As Integer
        Dim IdSupplier As Integer
        Dim FecIni As Date
        Dim FecFin As Date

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
        Friend WithEvents btnAceptar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
        Friend WithEvents rdbtnOnersupplier As System.Windows.Forms.RadioButton
        Friend WithEvents rdbtnAllSupplier As System.Windows.Forms.RadioButton
        Friend WithEvents lblSupplier As System.Windows.Forms.Label
        Friend WithEvents txtSupplier As System.Windows.Forms.TextBox
        Friend WithEvents btnFindSupplier As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents lblNameSupplier As System.Windows.Forms.Label
        Friend WithEvents dtpFecFin As System.Windows.Forms.DateTimePicker
        Friend WithEvents dtpFecIni As System.Windows.Forms.DateTimePicker
        Friend WithEvents frmOffices As System.Windows.Forms.GroupBox
        Friend WithEvents cboListTravelAgencyBranchs As System.Windows.Forms.ComboBox
        Friend WithEvents lblSucursal As System.Windows.Forms.Label
        Friend WithEvents rdbtnOneBranch As System.Windows.Forms.RadioButton
        Friend WithEvents rdbtnAllBranches As System.Windows.Forms.RadioButton
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.components = New System.ComponentModel.Container()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmSalesbySupplierByProduct))
            Me.grpBox1 = New System.Windows.Forms.GroupBox()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.dtpFecIni = New System.Windows.Forms.DateTimePicker()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.dtpFecFin = New System.Windows.Forms.DateTimePicker()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.rdbtnOnersupplier = New System.Windows.Forms.RadioButton()
            Me.rdbtnAllSupplier = New System.Windows.Forms.RadioButton()
            Me.lblSupplier = New IntegraMenuUserC.uscLabel()
            Me.txtSupplier = New System.Windows.Forms.TextBox()
            Me.btnFindSupplier = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.lblNameSupplier = New IntegraMenuUserC.uscLabel()
            Me.btnAceptar = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
            Me.frmOffices = New System.Windows.Forms.GroupBox()
            Me.rdbtnOneBranch = New System.Windows.Forms.RadioButton()
            Me.rdbtnAllBranches = New System.Windows.Forms.RadioButton()
            Me.lblSucursal = New IntegraMenuUserC.uscLabel()
            Me.cboListTravelAgencyBranchs = New System.Windows.Forms.ComboBox()
            Me.grpBox1.SuspendLayout()
            Me.GroupBox1.SuspendLayout()
            Me.frmOffices.SuspendLayout()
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
            Me.grpBox1.Size = New System.Drawing.Size(448, 52)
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
            Me.dtpFecIni.Size = New System.Drawing.Size(136, 20)
            Me.dtpFecIni.TabIndex = 1
            '
            'Label1
            '
            Me.Label1.Location = New System.Drawing.Point(232, 22)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(48, 22)
            Me.Label1.TabIndex = 0
            Me.Label1.Text = "Hasta :"
            '
            'dtpFecFin
            '
            Me.dtpFecFin.CustomFormat = "dd/MM/yyyy"
            Me.dtpFecFin.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpFecFin.Location = New System.Drawing.Point(280, 22)
            Me.dtpFecFin.Name = "dtpFecFin"
            Me.dtpFecFin.Size = New System.Drawing.Size(146, 20)
            Me.dtpFecFin.TabIndex = 2
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.rdbtnOnersupplier)
            Me.GroupBox1.Controls.Add(Me.rdbtnAllSupplier)
            Me.GroupBox1.Controls.Add(Me.lblSupplier)
            Me.GroupBox1.Controls.Add(Me.txtSupplier)
            Me.GroupBox1.Controls.Add(Me.btnFindSupplier)
            Me.GroupBox1.Controls.Add(Me.lblNameSupplier)
            Me.GroupBox1.Location = New System.Drawing.Point(4, 117)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(448, 82)
            Me.GroupBox1.TabIndex = 8
            Me.GroupBox1.TabStop = False
            Me.GroupBox1.Text = "Selección Proveedor"
            '
            'rdbtnOnersupplier
            '
            Me.rdbtnOnersupplier.Location = New System.Drawing.Point(184, 22)
            Me.rdbtnOnersupplier.Name = "rdbtnOnersupplier"
            Me.rdbtnOnersupplier.Size = New System.Drawing.Size(104, 15)
            Me.rdbtnOnersupplier.TabIndex = 10
            Me.rdbtnOnersupplier.Text = "Un Proveedor"
            '
            'rdbtnAllSupplier
            '
            Me.rdbtnAllSupplier.Checked = True
            Me.rdbtnAllSupplier.Location = New System.Drawing.Point(16, 22)
            Me.rdbtnAllSupplier.Name = "rdbtnAllSupplier"
            Me.rdbtnAllSupplier.Size = New System.Drawing.Size(160, 15)
            Me.rdbtnAllSupplier.TabIndex = 9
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
            Me.txtSupplier.Size = New System.Drawing.Size(96, 20)
            Me.txtSupplier.TabIndex = 11
            Me.txtSupplier.Visible = False
            '
            'btnFindSupplier
            '
            Me.btnFindSupplier.Location = New System.Drawing.Point(176, 52)
            Me.btnFindSupplier.Name = "btnFindSupplier"
            Me.btnFindSupplier.Size = New System.Drawing.Size(22, 19)
            Me.btnFindSupplier.TabIndex = 12
            Me.btnFindSupplier.Text = "..."
            Me.ToolTip1.SetToolTip(Me.btnFindSupplier, "Buscar Proveedores")
            Me.btnFindSupplier.Visible = False
            '
            'lblNameSupplier
            '
            Me.lblNameSupplier.Location = New System.Drawing.Point(216, 52)
            Me.lblNameSupplier.Name = "lblNameSupplier"
            Me.lblNameSupplier.Size = New System.Drawing.Size(200, 21)
            Me.lblNameSupplier.TabIndex = 15
            Me.lblNameSupplier.Visible = False
            '
            'btnAceptar
            '
            Me.btnAceptar.Location = New System.Drawing.Point(342, 306)
            Me.btnAceptar.Name = "btnAceptar"
            Me.btnAceptar.Size = New System.Drawing.Size(88, 21)
            Me.btnAceptar.TabIndex = 14
            Me.btnAceptar.Text = "Aceptar"
            '
            'frmOffices
            '
            Me.frmOffices.Controls.Add(Me.rdbtnOneBranch)
            Me.frmOffices.Controls.Add(Me.rdbtnAllBranches)
            Me.frmOffices.Controls.Add(Me.lblSucursal)
            Me.frmOffices.Controls.Add(Me.cboListTravelAgencyBranchs)
            Me.frmOffices.Location = New System.Drawing.Point(4, 206)
            Me.frmOffices.Name = "frmOffices"
            Me.frmOffices.Size = New System.Drawing.Size(448, 82)
            Me.frmOffices.TabIndex = 15
            Me.frmOffices.TabStop = False
            Me.frmOffices.Text = "Selecion Sucursal"
            '
            'rdbtnOneBranch
            '
            Me.rdbtnOneBranch.Location = New System.Drawing.Point(184, 22)
            Me.rdbtnOneBranch.Name = "rdbtnOneBranch"
            Me.rdbtnOneBranch.Size = New System.Drawing.Size(104, 15)
            Me.rdbtnOneBranch.TabIndex = 15
            Me.rdbtnOneBranch.Text = "Una Sucursal"
            '
            'rdbtnAllBranches
            '
            Me.rdbtnAllBranches.Checked = True
            Me.rdbtnAllBranches.Location = New System.Drawing.Point(16, 22)
            Me.rdbtnAllBranches.Name = "rdbtnAllBranches"
            Me.rdbtnAllBranches.Size = New System.Drawing.Size(144, 15)
            Me.rdbtnAllBranches.TabIndex = 14
            Me.rdbtnAllBranches.TabStop = True
            Me.rdbtnAllBranches.Text = "Todas las Sucursales"
            '
            'lblSucursal
            '
            Me.lblSucursal.Location = New System.Drawing.Point(16, 45)
            Me.lblSucursal.Name = "lblSucursal"
            Me.lblSucursal.Size = New System.Drawing.Size(64, 15)
            Me.lblSucursal.TabIndex = 13
            Me.lblSucursal.Text = "Sucursal :"
            Me.lblSucursal.Visible = False
            '
            'cboListTravelAgencyBranchs
            '
            Me.cboListTravelAgencyBranchs.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.cboListTravelAgencyBranchs.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboListTravelAgencyBranchs.Enabled = False
            Me.cboListTravelAgencyBranchs.Location = New System.Drawing.Point(88, 45)
            Me.cboListTravelAgencyBranchs.Name = "cboListTravelAgencyBranchs"
            Me.cboListTravelAgencyBranchs.Size = New System.Drawing.Size(338, 21)
            Me.cboListTravelAgencyBranchs.TabIndex = 11
            Me.cboListTravelAgencyBranchs.Visible = False
            '
            'frmSalesbySupplierByProduct
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.frmOffices)
            Me.Controls.Add(Me.btnAceptar)
            Me.Controls.Add(Me.grpBox1)
            Me.Controls.Add(Me.GroupBox1)
            Me.Name = "frmSalesbySupplierByProduct"
            Me.Size = New System.Drawing.Size(455, 332)
            Me.Controls.SetChildIndex(Me.GroupBox1, 0)
            Me.Controls.SetChildIndex(Me.grpBox1, 0)
            Me.Controls.SetChildIndex(Me.btnAceptar, 0)
            Me.Controls.SetChildIndex(Me.frmOffices, 0)
            Me.grpBox1.ResumeLayout(False)
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            Me.frmOffices.ResumeLayout(False)
            Me.ResumeLayout(False)

        End Sub

#End Region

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

        Private Sub rdbtnAllBranches_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdbtnAllBranches.CheckedChanged
            lblSucursal.Visible = False
            cboListTravelAgencyBranchs.Visible = False
        End Sub

        Private Sub rdbtnOneBranch_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdbtnOneBranch.CheckedChanged
            lblSucursal.Visible = True
            cboListTravelAgencyBranchs.Visible = True
        End Sub

        Private Sub btnFindSupplier_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFindSupplier.Click
            Dim objfrmSearchCustomer As New frmCustomerSearch
            objfrmSearchCustomer.SearchName = "Proveedores"
            objfrmSearchCustomer.ThirdPartyTypeID = 2
            objfrmSearchCustomer.LastName = False
            objfrmSearchCustomer.ShowDialog()

            If objfrmSearchCustomer.OK = True Then
                Dim objSupplier As Suppliers.clsSuppliers
                objSupplier = objfrmSearchCustomer.Supplier
                lblSupplier.Tag = objSupplier.ThirdPartyID
                objSupplier = Nothing
                txtSupplier.Text = objfrmSearchCustomer.Supplier.AmadeusIataCode
                lblNameSupplier.Text = objfrmSearchCustomer.ThirdPartyName
                'mintThirdPartyID = objfrmSearchCustomer.Supplier.ThirdPartyID
                objfrmSearchCustomer = Nothing
            End If
        End Sub

        Private Sub btnAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAceptar.Click
            If rdbtnOnersupplier.Checked And Me.lblSupplier.Tag = 0 Then
                MsgBox("Ingrese un proveedor", MsgBoxStyle.Information, Me.Text)
                Exit Sub
            End If
            If rdbtnAllSupplier.Checked = True Then
                IdSupplier = 0
            Else
                IdSupplier = lblSupplier.Tag
            End If
            If rdbtnAllBranches.Checked = True Then
                IdBranch = 0
            Else
                IdBranch = Me.cboListTravelAgencyBranchs.SelectedValue
            End If
            FecIni = dtpFecIni.Value
            FecFin = dtpFecFin.Value
            PrintSalesBycliente(IdSupplier, IdBranch, FecIni, FecFin)
        End Sub

        Private Function PrintSalesBycliente(ByVal IdSupplier As Integer, ByVal IdBranch As Integer, ByVal FecIni As Date, ByVal FecFin As Date)

            Dim objDatabase As New DataBaseCompV2.clsDbOperation

            objDatabase.SPName = "sp_ReadInvoiceDetail"

            Dim strNomInforme As String
            strNomInforme = "rptSalesbySupplierByProduct.rpt"

            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            objParameters = New Collection

            AddParameter("@supThirdPartyId", DbType.Int32, IdSupplier, ParameterDirection.Input)
            AddParameter("@TravelAgencyBranchId", DbType.Int32, IdBranch, ParameterDirection.Input)
            AddParameter("@InitialDocDate", DbType.DateTime, FecIni, ParameterDirection.Input)
            AddParameter("@FinalDocDate", DbType.DateTime, FecFin, ParameterDirection.Input)
            AddParameter("@ShowItinerary", DbType.Boolean, True, ParameterDirection.Input)
            AddParameter("@ShowActiveInvoiceAndReference", DbType.Boolean, True, ParameterDirection.Input)

            If objDatabase.ExecuteSP(objParameters) Then

                Dim dsClientesCC As DataSet
                dsClientesCC = objDatabase.Dataset

                Dim rptReport As New Integra_Report.Integra_report.ReportDocument
                Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table

                rptReport.Load((Directory.GetCurrentDirectory().ToString() & "\Reports") & "\Billing\" & strNomInforme)
                rptReport.SetParameterValue("InitialDate", FecIni)
                rptReport.SetParameterValue("FinalDate", FecFin)
                rptReport.SetParameterValue("Agency", gstrtravelAgencyName)

                tbCurrent = rptReport.Database.Tables(0)
                tbCurrent.SetDataSource(dsClientesCC.Tables(0))

                Dim objfrmReportView As frmReportView
                objfrmReportView = New frmReportView
                objfrmReportView.Tittle = Me.Tittle
                objfrmReportView.Source = rptReport
                objfrmReportView.WindowState = FormWindowState.Maximized

                objfrmReportView.Show()
                objfrmReportView = Nothing

                dsClientesCC = Nothing

            Else
                MsgBox("Error al generar el reporte " &
                        objDatabase.ErrorNumber.ToString &
                        objDatabase.ErrorDescription)
            End If

        End Function



        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub

        Private Sub frmSalesbySupplier_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

            'frmPrim = Me.ParentForm

            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)

            Call gTlbSaveToolBarState(Me.Name)

            Call mLoadTravelAgencyBranches()
            Me.lblSupplier.Tag = 0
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

            If gcolTravelAgencyBranches.Count > 1 Then
                Me.cboListTravelAgencyBranchs.Enabled = True
            End If

            For intIndex = 1 To gcolTravelAgencyBranches.Count
                drRow = dtDataTable.NewRow
                drRow("ID") = gcolTravelAgencyBranches.Item(intIndex).ID
                drRow("Name") = gcolTravelAgencyBranches.Item(intIndex).Name
                dtDataTable.Rows.Add(drRow)
            Next

            Me.cboListTravelAgencyBranchs.DataSource = dtDataTable
            Me.cboListTravelAgencyBranchs.DisplayMember = "Name"
            Me.cboListTravelAgencyBranchs.ValueMember = "ID"
        End Sub

        'Private Sub frmSalesbySupplier_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        '    Call gTlbRestoreToolBarState(Me.Name)
        'End Sub

        'Private Sub frmSalesbySupplier_Deactivate(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Deactivate
        '    Call gTlbActivateNavigation()
        '    Call gTlbActivatedEdition()
        'End Sub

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

