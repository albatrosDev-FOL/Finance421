Imports CrystalDecisions.CrystalReports.Engine
Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.IO

Namespace Reports
    Public Class frmInvoiceProduct
        ' Inherits IntegraMenuUserC.IntegraForm
        Inherits IntegraMenuUserC.ContainerUF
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
        Friend WithEvents lblInitial As System.Windows.Forms.Label
        Friend WithEvents dtpInitialDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents dtpFinalDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents cmdAccept As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents grbRangeThird As System.Windows.Forms.GroupBox
        Friend WithEvents grbSucursal As System.Windows.Forms.GroupBox
        Friend WithEvents txtCustomer As System.Windows.Forms.TextBox
        Friend WithEvents chkAll As System.Windows.Forms.CheckBox
        Friend WithEvents chkOne As System.Windows.Forms.CheckBox
        Friend WithEvents btnfind As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents lblNameCustomer As System.Windows.Forms.Label
        Friend WithEvents chkResumen As System.Windows.Forms.CheckBox
        Friend WithEvents cboListTravelAgencyBranchs As System.Windows.Forms.ComboBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmInvoiceProduct))
            Me.grbPeriod = New System.Windows.Forms.GroupBox()
            Me.lblInitial = New IntegraMenuUserC.uscLabel()
            Me.lblFinal = New IntegraMenuUserC.uscLabel()
            Me.dtpFinalDate = New System.Windows.Forms.DateTimePicker()
            Me.dtpInitialDate = New System.Windows.Forms.DateTimePicker()
            Me.cmdAccept = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.grbRangeThird = New System.Windows.Forms.GroupBox()
            Me.lblNameCustomer = New IntegraMenuUserC.uscLabel()
            Me.chkAll = New System.Windows.Forms.CheckBox()
            Me.txtCustomer = New System.Windows.Forms.TextBox()
            Me.chkOne = New System.Windows.Forms.CheckBox()
            Me.btnfind = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.grbSucursal = New System.Windows.Forms.GroupBox()
            Me.cboListTravelAgencyBranchs = New System.Windows.Forms.ComboBox()
            Me.chkResumen = New System.Windows.Forms.CheckBox()
            Me.grbPeriod.SuspendLayout()
            Me.grbRangeThird.SuspendLayout()
            Me.grbSucursal.SuspendLayout()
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
            'grbPeriod
            '
            Me.grbPeriod.Controls.Add(Me.lblInitial)
            Me.grbPeriod.Controls.Add(Me.lblFinal)
            Me.grbPeriod.Controls.Add(Me.dtpFinalDate)
            Me.grbPeriod.Controls.Add(Me.dtpInitialDate)
            Me.grbPeriod.Location = New System.Drawing.Point(12, 167)
            Me.grbPeriod.Name = "grbPeriod"
            Me.grbPeriod.Size = New System.Drawing.Size(192, 112)
            Me.grbPeriod.TabIndex = 3
            Me.grbPeriod.TabStop = False
            Me.grbPeriod.Text = "Período"
            '
            'lblInitial
            '
            Me.lblInitial.Location = New System.Drawing.Point(24, 29)
            Me.lblInitial.Name = "lblInitial"
            Me.lblInitial.Size = New System.Drawing.Size(40, 23)
            Me.lblInitial.TabIndex = 4
            Me.lblInitial.Text = "Desde"
            '
            'lblFinal
            '
            Me.lblFinal.Location = New System.Drawing.Point(24, 64)
            Me.lblFinal.Name = "lblFinal"
            Me.lblFinal.Size = New System.Drawing.Size(48, 23)
            Me.lblFinal.TabIndex = 3
            Me.lblFinal.Text = "Hasta"
            '
            'dtpFinalDate
            '
            Me.dtpFinalDate.CustomFormat = "dd/MM/yyyy"
            Me.dtpFinalDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpFinalDate.Location = New System.Drawing.Point(80, 64)
            Me.dtpFinalDate.Name = "dtpFinalDate"
            Me.dtpFinalDate.Size = New System.Drawing.Size(88, 20)
            Me.dtpFinalDate.TabIndex = 5
            '
            'dtpInitialDate
            '
            Me.dtpInitialDate.CustomFormat = "dd/MM/yyyy"
            Me.dtpInitialDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpInitialDate.Location = New System.Drawing.Point(80, 24)
            Me.dtpInitialDate.Name = "dtpInitialDate"
            Me.dtpInitialDate.Size = New System.Drawing.Size(88, 20)
            Me.dtpInitialDate.TabIndex = 4
            '
            'cmdAccept
            '
            Me.cmdAccept.Location = New System.Drawing.Point(396, 311)
            Me.cmdAccept.Name = "cmdAccept"
            Me.cmdAccept.Size = New System.Drawing.Size(80, 32)
            Me.cmdAccept.TabIndex = 11
            Me.cmdAccept.Text = "Aceptar"
            '
            'grbRangeThird
            '
            Me.grbRangeThird.Controls.Add(Me.lblNameCustomer)
            Me.grbRangeThird.Controls.Add(Me.chkAll)
            Me.grbRangeThird.Controls.Add(Me.txtCustomer)
            Me.grbRangeThird.Controls.Add(Me.chkOne)
            Me.grbRangeThird.Controls.Add(Me.btnfind)
            Me.grbRangeThird.Location = New System.Drawing.Point(252, 175)
            Me.grbRangeThird.Name = "grbRangeThird"
            Me.grbRangeThird.Size = New System.Drawing.Size(224, 104)
            Me.grbRangeThird.TabIndex = 6
            Me.grbRangeThird.TabStop = False
            Me.grbRangeThird.Text = "Seleccion cliente"
            '
            'lblNameCustomer
            '
            Me.lblNameCustomer.Location = New System.Drawing.Point(16, 72)
            Me.lblNameCustomer.Name = "lblNameCustomer"
            Me.lblNameCustomer.Size = New System.Drawing.Size(200, 23)
            Me.lblNameCustomer.TabIndex = 11
            '
            'chkAll
            '
            Me.chkAll.Checked = True
            Me.chkAll.CheckState = System.Windows.Forms.CheckState.Checked
            Me.chkAll.Location = New System.Drawing.Point(16, 24)
            Me.chkAll.Name = "chkAll"
            Me.chkAll.Size = New System.Drawing.Size(64, 16)
            Me.chkAll.TabIndex = 7
            Me.chkAll.Text = "Todos "
            '
            'txtCustomer
            '
            Me.txtCustomer.Location = New System.Drawing.Point(16, 48)
            Me.txtCustomer.Name = "txtCustomer"
            Me.txtCustomer.Size = New System.Drawing.Size(160, 20)
            Me.txtCustomer.TabIndex = 9
            Me.txtCustomer.Visible = False
            '
            'chkOne
            '
            Me.chkOne.Location = New System.Drawing.Point(96, 24)
            Me.chkOne.Name = "chkOne"
            Me.chkOne.Size = New System.Drawing.Size(80, 16)
            Me.chkOne.TabIndex = 8
            Me.chkOne.Text = "Un cliente"
            '
            'btnfind
            '
            Me.btnfind.Enabled = False
            Me.btnfind.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.btnfind.Location = New System.Drawing.Point(192, 48)
            Me.btnfind.Name = "btnfind"
            Me.btnfind.Size = New System.Drawing.Size(24, 23)
            Me.btnfind.TabIndex = 10
            Me.btnfind.Text = "..."
            Me.btnfind.Visible = False
            '
            'grbSucursal
            '
            Me.grbSucursal.Controls.Add(Me.cboListTravelAgencyBranchs)
            Me.grbSucursal.Controls.Add(Me.chkResumen)
            Me.grbSucursal.Location = New System.Drawing.Point(12, 67)
            Me.grbSucursal.Name = "grbSucursal"
            Me.grbSucursal.Size = New System.Drawing.Size(464, 87)
            Me.grbSucursal.TabIndex = 0
            Me.grbSucursal.TabStop = False
            Me.grbSucursal.Text = "Sucursales"
            '
            'cboListTravelAgencyBranchs
            '
            Me.cboListTravelAgencyBranchs.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.cboListTravelAgencyBranchs.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboListTravelAgencyBranchs.Enabled = False
            Me.cboListTravelAgencyBranchs.Location = New System.Drawing.Point(24, 24)
            Me.cboListTravelAgencyBranchs.Name = "cboListTravelAgencyBranchs"
            Me.cboListTravelAgencyBranchs.Size = New System.Drawing.Size(424, 21)
            Me.cboListTravelAgencyBranchs.TabIndex = 10
            '
            'chkResumen
            '
            Me.chkResumen.Location = New System.Drawing.Point(360, 51)
            Me.chkResumen.Name = "chkResumen"
            Me.chkResumen.Size = New System.Drawing.Size(80, 24)
            Me.chkResumen.TabIndex = 5
            Me.chkResumen.Text = "Resumido"
            '
            'frmInvoiceProduct
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.ClientSize = New System.Drawing.Size(511, 368)
            Me.Controls.Add(Me.grbSucursal)
            Me.Controls.Add(Me.grbRangeThird)
            Me.Controls.Add(Me.cmdAccept)
            Me.Controls.Add(Me.grbPeriod)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.Name = "frmInvoiceProduct"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.Manual
            Me.Text = "Ventas por Oficina Producto"
            Me.Controls.SetChildIndex(Me.grbPeriod, 0)
            Me.Controls.SetChildIndex(Me.cmdAccept, 0)
            Me.Controls.SetChildIndex(Me.grbRangeThird, 0)
            Me.Controls.SetChildIndex(Me.grbSucursal, 0)
            Me.grbPeriod.ResumeLayout(False)
            Me.grbRangeThird.ResumeLayout(False)
            Me.grbRangeThird.PerformLayout()
            Me.grbSucursal.ResumeLayout(False)
            Me.ResumeLayout(False)

        End Sub

#End Region

        Private Sub frmInvoiceProduct_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Call mLoadTravelAgencyBranches()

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

            Dim pasa As Boolean
            pasa = True


            If pasa Then

                Dim intTercero As Integer
                Dim objDatabase As New DataBaseCompV2.clsDbOperation

                objDatabase.SPName = "sp_InvoiceProduct"
                'intTercero = 1

                If Me.chkAll.Checked Then
                    intTercero = 1
                Else
                    intTercero = 0
                End If

                Dim intResumen As Integer
                Dim strReporte As String
                If Me.chkResumen.Checked Then
                    strReporte = "rptInvoiceProductR.rpt"
                    intResumen = 1
                Else
                    intResumen = 0
                    strReporte = "rptInvoiceProduct.rpt"
                End If


                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
                objParameters = New Collection

                AddParameter("@intTravelAgyBranchID1", DbType.Int32, _
                    Me.cboListTravelAgencyBranchs.SelectedValue, ParameterDirection.Input)
                AddParameter("@intTravelAgyBranchID2", DbType.Int32, _
                    Me.cboListTravelAgencyBranchs.SelectedValue, ParameterDirection.Input)
                AddParameter("@datInitialDate", DbType.DateTime, Me.dtpInitialDate.Value, _
                    ParameterDirection.Input)
                AddParameter("@datFinalDate", DbType.DateTime, Me.dtpFinalDate.Value, _
                    ParameterDirection.Input)
                AddParameter("@blnAllThird", DbType.Int32, intTercero, ParameterDirection.Input)
                AddParameter("@strThird1", DbType.String, Me.txtCustomer.Text, ParameterDirection.Input)
                AddParameter("@strThird2", DbType.String, Me.txtCustomer.Text, ParameterDirection.Input)
                AddParameter("@gintTravelAgencyID", DbType.Int32, gintTravelAgencyID, ParameterDirection.Input)
                AddParameter("@intNumDecimals", DbType.Int32, gintDecimalPrecision, ParameterDirection.Input)
                AddParameter("@blnResumido", DbType.Int32, intResumen, ParameterDirection.Input)

                If objDatabase.ExecuteSP(objParameters) Then


                    Dim dsInvoiceProduct As DataSet
                    dsInvoiceProduct = objDatabase.Dataset

                    Dim rptReport As New Integra_Report.Integra_report.ReportDocument
                    Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table

                    rptReport.Load( _
                        Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Sales\" & strReporte)

                    'rptReport.Load("..\Reports\Sales\rptInvoiceProduct.rpt")

                    tbCurrent = rptReport.Database.Tables(0)
                    tbCurrent.SetDataSource(dsInvoiceProduct.Tables(0))

                    Dim objfrmReportView As frmReportView  'cambiar y abajo el report
                    objfrmReportView = New frmReportView
                    objfrmReportView.MdiParent = frmPrim
                    objfrmReportView.Source = rptReport
                    objfrmReportView.Show()
                    objfrmReportView = Nothing

                    dsInvoiceProduct = Nothing


                Else

                    MsgBox("Error al generar el reporte " & _
                            objDatabase.ErrorNumber.ToString & _
                            objDatabase.ErrorDescription)

                End If


                objDatabase = Nothing

            End If  ' pasa


        End Sub

        Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
            Dim oParam = New SqlClient.SqlParameter

            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)

        End Function

        Private Sub chkAllThird_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkOne.CheckedChanged

            If chkOne.Checked = True Then
                chkAll.Checked = False
                txtCustomer.Visible = True
                btnfind.Visible = True
                btnfind.Enabled = True
            Else
                chkAll.Checked = True
                txtCustomer.Visible = False
                btnfind.Visible = False
            End If

        End Sub

        Private Sub txtThirdParty1_Leave(ByVal sender As System.Object, ByVal e As System.EventArgs)

            Dim dsclient As DataSet
            mobjThridParty = New ThirdParties.clsThirdParties
            mobjThridParty.UdlFileName = gstrBackOfficeUDLName

            'mobjThridParty.ThirdPartyTypeID = 0
            ''mobjThridParty.DocumentNumber = Me.txtThirdParty1.Text
            mobjThridParty.FirstName = "%"
            mobjThridParty.LastName = "%"
            mobjThridParty.TravelAgencyBranchID = gintTravelAgencyBranchID

            dsclient = mobjThridParty.List()

            If dsclient.Tables(0).Rows.Count = 0 Then   ' no existe el nit

                ' MsgBox("No existe el tercero")
                Dim oo As Object
                Dim ii As System.EventArgs
                cmdFindThird1_Click(oo, ii)

            Else

                'Me.lblThird1.Text = dsclient.Tables(0).Rows(0).Item("LastName") & " " & _
                'dsclient.Tables(0).Rows(0).Item("FirstName")

            End If

            dsclient = Nothing
            mobjThridParty = Nothing


        End Sub

        Private Sub cmdFindThird1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

            mobjThridParty = New ThirdParties.clsThirdParties
            Dim objfrmSearchT As frmCustomerSearchc
            objfrmSearchT = New frmCustomerSearchc
            objfrmSearchT.objThirdParty = mobjThridParty
            objfrmSearchT.ThirdPartyTypeID = 0
            objfrmSearchT.ShowDialog()
            'Me.txtThirdParty1.Text = mobjThridParty.DocumentNumber
            'pMe.lblThird1.Text = mobjThridParty.LastName & " " & _
            'mobjThridParty.FirstName
            mobjThridParty = Nothing
            objfrmSearchT = Nothing

        End Sub

        Private Sub btnfind_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnfind.Click

            Dim objCustomer As New Customer.clsCustomer
            Dim ofrmSearch As New frmCustomerSearch
            ofrmSearch.ThirdPartyTypeID = 1
            ofrmSearch.ShowDialog()

            If ofrmSearch.OK Then

                objCustomer = ofrmSearch.Customer
                lblNameCustomer.Text = ofrmSearch.ThirdPartyName
                txtCustomer.Text = objCustomer.ThirdParty.DocumentNumber
                'txtIdentification.Text = objCustomer.ThirdParty.DocumentNumber
                lblNameCustomer.Tag = ofrmSearch.CustomerID
            End If
            ofrmSearch = Nothing
        End Sub

        Private Sub chkAll_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAll.CheckedChanged
            If chkAll.Checked = True Then
                chkOne.Checked = False
                txtCustomer.Visible = False
                txtCustomer.Text = ""
                lblNameCustomer.Text = ""
                btnfind.Visible = False
            Else
                chkOne.Checked = True
                txtCustomer.Visible = True
                btnfind.Visible = True
            End If
        End Sub

        Private Sub txtCustomer_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtCustomer.TextChanged

        End Sub

        Private Sub txtCustomer_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtCustomer.Leave

            Dim objCustomer As Customer.clsCustomer
            objCustomer = New Customer.clsCustomer
            If Len(txtCustomer.Text) > 2 Then
                Try
                    With objCustomer
                        .UdlFileName = gstrBackOfficeUDLName
                        .ThirdParty.TravelAgencyBranchID = gintTravelAgencyBranchID
                        .ThirdParty.DocumentNumber = txtCustomer.Text
                        .ThirdParty.FirstName = "%"
                        .ThirdParty.LastName = "%"
                        .Load()
                        lblNameCustomer.Text = .ThirdParty.FirstName + " " + .ThirdParty.LastName
                        lblNameCustomer.Tag = objCustomer.ID()
                    End With
                Catch ex As Exception
                    'ClearCustomerBoxes()
                    MessageBox.Show("Cliente no encontrado", "Ventas por producto", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                End Try
            End If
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
                drRow = dtDataTable.NewRow
                drRow("ID") = 0
                drRow("Name") = "Todas"
                dtDataTable.Rows.Add(drRow)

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
    End Class
End Namespace


