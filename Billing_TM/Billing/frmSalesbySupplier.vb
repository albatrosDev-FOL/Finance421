Imports CrystalDecisions.CrystalReports.Engine
Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Billing_IO
    Public Class frmSalesbySupplier
        Inherits IntegraMenuUserC.ucIntegraBase
        Public Event Desechar(ByVal TagID As Integer)



        Dim IdCustomer As Integer
        Dim IdSupplier As Integer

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
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents btnAceptar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
        Friend WithEvents lblSupplier As System.Windows.Forms.Label
        Friend WithEvents txtSupplier As System.Windows.Forms.TextBox
        Friend WithEvents btnFindSupplier As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents lblNameSupplier As System.Windows.Forms.Label
        Friend WithEvents dtpFecFin As System.Windows.Forms.DateTimePicker
        Friend WithEvents dtpFecIni As System.Windows.Forms.DateTimePicker
        Friend WithEvents frmOffices As System.Windows.Forms.GroupBox
        Friend WithEvents cboListTravelAgencyBranchs As System.Windows.Forms.ComboBox
        Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents optUSD As System.Windows.Forms.RadioButton
        Friend WithEvents optCOP As System.Windows.Forms.RadioButton
        Friend WithEvents ChckAllBranches As System.Windows.Forms.CheckBox
        Friend WithEvents chkAllSupplier As System.Windows.Forms.CheckBox
        Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
        Friend WithEvents chkShowBranches As System.Windows.Forms.CheckBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.components = New System.ComponentModel.Container()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmSalesbySupplier))
            Me.grpBox1 = New System.Windows.Forms.GroupBox()
            Me.dtpFecIni = New System.Windows.Forms.DateTimePicker()
            Me.dtpFecFin = New System.Windows.Forms.DateTimePicker()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.chkAllSupplier = New System.Windows.Forms.CheckBox()
            Me.lblSupplier = New IntegraMenuUserC.uscLabel()
            Me.txtSupplier = New System.Windows.Forms.TextBox()
            Me.btnFindSupplier = New IntegraMenuUserC.uscIntegraBoton(true)
            Me.lblNameSupplier = New IntegraMenuUserC.uscLabel()
            Me.btnAceptar = New IntegraMenuUserC.uscIntegraBoton(true)
            Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
            Me.frmOffices = New System.Windows.Forms.GroupBox()
            Me.ChckAllBranches = New System.Windows.Forms.CheckBox()
            Me.cboListTravelAgencyBranchs = New System.Windows.Forms.ComboBox()
            Me.GroupBox2 = New System.Windows.Forms.GroupBox()
            Me.optUSD = New System.Windows.Forms.RadioButton()
            Me.optCOP = New System.Windows.Forms.RadioButton()
            Me.GroupBox3 = New System.Windows.Forms.GroupBox()
            Me.chkShowBranches = New System.Windows.Forms.CheckBox()
            Me.grpBox1.SuspendLayout()
            Me.GroupBox1.SuspendLayout()
            Me.frmOffices.SuspendLayout()
            Me.GroupBox2.SuspendLayout()
            Me.GroupBox3.SuspendLayout()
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
            Me.grpBox1.Controls.Add(Me.dtpFecIni)
            Me.grpBox1.Controls.Add(Me.dtpFecFin)
            Me.grpBox1.Controls.Add(Me.Label2)
            Me.grpBox1.Controls.Add(Me.Label1)
            Me.grpBox1.Location = New System.Drawing.Point(3, 246)
            Me.grpBox1.Name = "grpBox1"
            Me.grpBox1.Size = New System.Drawing.Size(352, 52)
            Me.grpBox1.TabIndex = 0
            Me.grpBox1.TabStop = False
            Me.grpBox1.Text = "Periodo"
            '
            'dtpFecIni
            '
            Me.dtpFecIni.CustomFormat = "dd/MM/yyyy"
            Me.dtpFecIni.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpFecIni.Location = New System.Drawing.Point(48, 22)
            Me.dtpFecIni.Name = "dtpFecIni"
            Me.dtpFecIni.Size = New System.Drawing.Size(88, 20)
            Me.dtpFecIni.TabIndex = 1
            '
            'dtpFecFin
            '
            Me.dtpFecFin.CustomFormat = "dd/MM/yyyy"
            Me.dtpFecFin.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpFecFin.Location = New System.Drawing.Point(184, 22)
            Me.dtpFecFin.Name = "dtpFecFin"
            Me.dtpFecFin.Size = New System.Drawing.Size(96, 20)
            Me.dtpFecFin.TabIndex = 2
            '
            'Label2
            '
            Me.Label2.Location = New System.Drawing.Point(8, 22)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(48, 22)
            Me.Label2.TabIndex = 16
            Me.Label2.Text = "Desde :"
            '
            'Label1
            '
            Me.Label1.Location = New System.Drawing.Point(144, 22)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(48, 22)
            Me.Label1.TabIndex = 0
            Me.Label1.Text = "Hasta :"
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.chkAllSupplier)
            Me.GroupBox1.Controls.Add(Me.lblSupplier)
            Me.GroupBox1.Controls.Add(Me.txtSupplier)
            Me.GroupBox1.Controls.Add(Me.btnFindSupplier)
            Me.GroupBox1.Controls.Add(Me.lblNameSupplier)
            Me.GroupBox1.Location = New System.Drawing.Point(3, 58)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(352, 104)
            Me.GroupBox1.TabIndex = 8
            Me.GroupBox1.TabStop = False
            Me.GroupBox1.Text = "Proveedor"
            '
            'chkAllSupplier
            '
            Me.chkAllSupplier.Location = New System.Drawing.Point(24, 13)
            Me.chkAllSupplier.Name = "chkAllSupplier"
            Me.chkAllSupplier.Size = New System.Drawing.Size(67, 22)
            Me.chkAllSupplier.TabIndex = 17
            Me.chkAllSupplier.Text = "Todos"
            '
            'lblSupplier
            '
            Me.lblSupplier.Location = New System.Drawing.Point(22, 34)
            Me.lblSupplier.Name = "lblSupplier"
            Me.lblSupplier.Size = New System.Drawing.Size(64, 15)
            Me.lblSupplier.TabIndex = 12
            Me.lblSupplier.Text = "Proveedor :"
            '
            'txtSupplier
            '
            Me.txtSupplier.Location = New System.Drawing.Point(86, 34)
            Me.txtSupplier.Name = "txtSupplier"
            Me.txtSupplier.Size = New System.Drawing.Size(152, 20)
            Me.txtSupplier.TabIndex = 11
            '
            'btnFindSupplier
            '
            Me.btnFindSupplier.Location = New System.Drawing.Point(246, 34)
            Me.btnFindSupplier.Name = "btnFindSupplier"
            Me.btnFindSupplier.Size = New System.Drawing.Size(22, 19)
            Me.btnFindSupplier.TabIndex = 12
            Me.btnFindSupplier.Text = "..."
            Me.ToolTip1.SetToolTip(Me.btnFindSupplier, "Buscar Proveedores")
            '
            'lblNameSupplier
            '
            Me.lblNameSupplier.Location = New System.Drawing.Point(86, 56)
            Me.lblNameSupplier.Name = "lblNameSupplier"
            Me.lblNameSupplier.Size = New System.Drawing.Size(260, 45)
            Me.lblNameSupplier.TabIndex = 15
            Me.lblNameSupplier.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'btnAceptar
            '
            Me.btnAceptar.Location = New System.Drawing.Point(275, 421)
            Me.btnAceptar.Name = "btnAceptar"
            Me.btnAceptar.Size = New System.Drawing.Size(64, 21)
            Me.btnAceptar.TabIndex = 14
            Me.btnAceptar.Text = "Aceptar"
            '
            'frmOffices
            '
            Me.frmOffices.Controls.Add(Me.ChckAllBranches)
            Me.frmOffices.Controls.Add(Me.cboListTravelAgencyBranchs)
            Me.frmOffices.Location = New System.Drawing.Point(3, 163)
            Me.frmOffices.Name = "frmOffices"
            Me.frmOffices.Size = New System.Drawing.Size(352, 82)
            Me.frmOffices.TabIndex = 15
            Me.frmOffices.TabStop = False
            Me.frmOffices.Text = "Sucursales"
            '
            'ChckAllBranches
            '
            Me.ChckAllBranches.Location = New System.Drawing.Point(16, 22)
            Me.ChckAllBranches.Name = "ChckAllBranches"
            Me.ChckAllBranches.Size = New System.Drawing.Size(64, 22)
            Me.ChckAllBranches.TabIndex = 13
            Me.ChckAllBranches.Text = "Todas"
            '
            'cboListTravelAgencyBranchs
            '
            Me.cboListTravelAgencyBranchs.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.cboListTravelAgencyBranchs.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboListTravelAgencyBranchs.Enabled = False
            Me.cboListTravelAgencyBranchs.Location = New System.Drawing.Point(80, 45)
            Me.cboListTravelAgencyBranchs.Name = "cboListTravelAgencyBranchs"
            Me.cboListTravelAgencyBranchs.Size = New System.Drawing.Size(256, 21)
            Me.cboListTravelAgencyBranchs.TabIndex = 11
            '
            'GroupBox2
            '
            Me.GroupBox2.Controls.Add(Me.optUSD)
            Me.GroupBox2.Controls.Add(Me.optCOP)
            Me.GroupBox2.Location = New System.Drawing.Point(3, 299)
            Me.GroupBox2.Name = "GroupBox2"
            Me.GroupBox2.Size = New System.Drawing.Size(352, 52)
            Me.GroupBox2.TabIndex = 19
            Me.GroupBox2.TabStop = False
            Me.GroupBox2.Text = "Moneda"
            '
            'optUSD
            '
            Me.optUSD.Location = New System.Drawing.Point(152, 22)
            Me.optUSD.Name = "optUSD"
            Me.optUSD.Size = New System.Drawing.Size(72, 22)
            Me.optUSD.TabIndex = 1
            Me.optUSD.Text = "Dólares"
            '
            'optCOP
            '
            Me.optCOP.Checked = True
            Me.optCOP.Location = New System.Drawing.Point(32, 22)
            Me.optCOP.Name = "optCOP"
            Me.optCOP.Size = New System.Drawing.Size(72, 22)
            Me.optCOP.TabIndex = 0
            Me.optCOP.TabStop = True
            Me.optCOP.Text = "Pesos"
            '
            'GroupBox3
            '
            Me.GroupBox3.Controls.Add(Me.chkShowBranches)
            Me.GroupBox3.Location = New System.Drawing.Point(3, 352)
            Me.GroupBox3.Name = "GroupBox3"
            Me.GroupBox3.Size = New System.Drawing.Size(352, 52)
            Me.GroupBox3.TabIndex = 26
            Me.GroupBox3.TabStop = False
            Me.GroupBox3.Text = "Presentación"
            '
            'chkShowBranches
            '
            Me.chkShowBranches.Location = New System.Drawing.Point(16, 22)
            Me.chkShowBranches.Name = "chkShowBranches"
            Me.chkShowBranches.Size = New System.Drawing.Size(224, 22)
            Me.chkShowBranches.TabIndex = 0
            Me.chkShowBranches.Text = "Agrupado por sucursal"
            '
            'frmSalesbySupplier
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.GroupBox3)
            Me.Controls.Add(Me.GroupBox2)
            Me.Controls.Add(Me.frmOffices)
            Me.Controls.Add(Me.btnAceptar)
            Me.Controls.Add(Me.grpBox1)
            Me.Controls.Add(Me.GroupBox1)
            Me.Name = "frmSalesbySupplier"
            Me.Size = New System.Drawing.Size(362, 445)
            Me.Controls.SetChildIndex(Me.GroupBox1, 0)
            Me.Controls.SetChildIndex(Me.grpBox1, 0)
            Me.Controls.SetChildIndex(Me.btnAceptar, 0)
            Me.Controls.SetChildIndex(Me.frmOffices, 0)
            Me.Controls.SetChildIndex(Me.GroupBox2, 0)
            Me.Controls.SetChildIndex(Me.GroupBox3, 0)
            Me.grpBox1.ResumeLayout(False)
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            Me.frmOffices.ResumeLayout(False)
            Me.GroupBox2.ResumeLayout(False)
            Me.GroupBox3.ResumeLayout(False)
            Me.ResumeLayout(False)

        End Sub

#End Region

        Private Sub rdbtnAllSupplier_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
            lblSupplier.Visible = False
            txtSupplier.Visible = False
            btnFindSupplier.Visible = False
            lblNameSupplier.Visible = False
        End Sub

        Private Sub rdbtnOnersupplier_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
            lblSupplier.Visible = True
            txtSupplier.Visible = True
            btnFindSupplier.Visible = True
            lblNameSupplier.Visible = True
        End Sub

        Private Sub btnFindSupplier_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFindSupplier.Click
            Dim ofrmSearch As New frmCustomerSearch
            Dim bLoadCCenter As Boolean
            Dim objSupplier As Suppliers.clsSuppliers

            Const Supplier As Integer = 2
            ofrmSearch.ThirdPartyTypeID = Supplier
            ofrmSearch.ShowDialog()

            If ofrmSearch.OK Then
                objSupplier = ofrmSearch.Supplier
                Me.lblNameSupplier.Tag = objSupplier.ThirdParty.ID
                Me.txtSupplier.Text = objSupplier.AmadeusIataCode
                Me.lblNameSupplier.Text = IIf(objSupplier.ThirdParty.DocumentTypeID <> 4, objSupplier.ThirdParty.FirstName & " " & objSupplier.ThirdParty.LastName, objSupplier.ThirdParty.FirstName)
            End If
            ofrmSearch = Nothing
        End Sub

        Private Sub btnAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAceptar.Click

            Dim vSupplierId As Integer = Me.lblNameSupplier.Tag
            If chkAllSupplier.Checked Then
                vSupplierId = 0
            Else
                If vSupplierId = 0 Then
                    MessageBox.Show("Debe seleccionar un cliente", "Seleccione cliente", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If
            End If

            Dim vBranchId As Integer
            If ChckAllBranches.Checked Then
                vBranchId = 0
            Else
                vBranchId = Me.cboListTravelAgencyBranchs.SelectedValue

            End If



            Me.Cursor = System.Windows.Forms.Cursors.WaitCursor
            Try
                Dim objDatabase As New DataBaseCompV2.clsDbOperation

                objDatabase.SPName = "sp_ReadInvoiceDetail"

                Dim strNomInforme As String
                If Me.chkShowBranches.Checked Then
                    strNomInforme = "\Reports\Billing\rptSalesbySupplierBranches.rpt"
                Else
                    strNomInforme = "\Reports\Billing\rptSalesbySupplierAgency.rpt"
                End If

                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
                objParameters = New Collection

                AddParameter("@InitialDocDate", DbType.DateTime, Me.dtpFecIni.Value, ParameterDirection.Input)
                AddParameter("@FinalDocDate", DbType.DateTime, Me.dtpFecFin.Value, ParameterDirection.Input)
                AddParameter("@supThirdPartyId", DbType.Int32, vSupplierId, ParameterDirection.Input)
                AddParameter("@TravelAgencyBranchId", DbType.Int32, vBranchId, ParameterDirection.Input)
                AddParameter("@ProductTypeId", DbType.Int32, 4, ParameterDirection.Input)
                AddParameter("@ShowActiveInvoiceAndReference", DbType.Boolean, True, ParameterDirection.Input)



                If objDatabase.ExecuteSP(objParameters) Then

                    Dim dsDetailSales As DataSet
                    dsDetailSales = objDatabase.Dataset

                    Dim rptReport As New Integra_Report.Integra_report.ReportDocument
                    Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table

                    rptReport.Load(Application.StartupPath & strNomInforme)
                    rptReport.SetParameterValue("InitialDate", Me.dtpFecIni.Value)
                    rptReport.SetParameterValue("FinalDate", Me.dtpFecFin.Value)
                    rptReport.SetParameterValue("COPCoin", Me.optCOP.Checked)
                    rptReport.SetParameterValue("Agency", gstrtravelAgencyName)



                    tbCurrent = rptReport.Database.Tables(0)
                    tbCurrent.SetDataSource(dsDetailSales.Tables(0))

                    Dim objfrmReportView As frmReportView
                    objfrmReportView = New frmReportView
                    'objfrmReportView.MdiParent = Me.MdiParent
                    objfrmReportView.Source = rptReport
                    objfrmReportView.WindowState = FormWindowState.Maximized

                    objfrmReportView.Show()
                    objfrmReportView = Nothing

                    dsDetailSales = Nothing

                Else
                    MsgBox("Error al generar el reporte " & _
                            objDatabase.ErrorNumber.ToString & _
                            objDatabase.ErrorDescription)
                End If
            Catch ex As Exception
                MsgBox("Error al generar reporte " & ex.Message, MsgBoxStyle.Critical)
            End Try
            Me.Cursor = System.Windows.Forms.Cursors.Default


        End Sub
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

            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)

            Call gTlbSaveToolBarState(Me.Name)

            Call mLoadTravelAgencyBranches()
            Me.chkAllSupplier.Checked = True
            Me.ChckAllBranches.Checked = True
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

        Private Sub chkAllSupplier_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAllSupplier.CheckedChanged
            Me.txtSupplier.Enabled = Not Me.chkAllSupplier.Checked
            Me.btnFindSupplier.Enabled = Not Me.chkAllSupplier.Checked
        End Sub

        Private Sub ChckAllBranches_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ChckAllBranches.CheckedChanged
            Me.cboListTravelAgencyBranchs.Enabled = Not Me.ChckAllBranches.Checked
        End Sub
        Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
            Dim oParam = New SqlClient.SqlParameter

            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)

        End Function



        Private Sub txtSupplier_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSupplier.Leave
            Dim objSupplier As Suppliers.clsSuppliers

            If Len(Me.txtSupplier.Text) > 2 Then
                objSupplier = New Suppliers.clsSuppliers
                Try
                    With objSupplier
                        .UdlFileName = gstrBackOfficeUDLName
                        .ThirdParty.TravelAgencyBranchID = gintTravelAgencyBranchID
                        .AmadeusIataCode = txtSupplier.Text


                        If .LoadIataCode() Then
                            Me.lblNameSupplier.Tag = objSupplier.ThirdParty.ID
                            Me.lblNameSupplier.Text = IIf(objSupplier.ThirdParty.DocumentTypeID <> 4, objSupplier.ThirdParty.FirstName & " " & objSupplier.ThirdParty.LastName, objSupplier.ThirdParty.FirstName)


                        End If
                    End With
                Catch ex As Exception
                    objSupplier = Nothing
                End Try

            End If

        End Sub
    End Class
End Namespace


