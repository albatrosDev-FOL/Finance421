Imports CrystalDecisions.CrystalReports.Engine
Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.IO

Namespace Reports
    Public Class frmCustomerSalesByEmpId
        Inherits IntegraMenuUserC.ucIntegraBase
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
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents txtCustomerName As System.Windows.Forms.TextBox
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents txtCustomerDocument As System.Windows.Forms.TextBox
        Friend WithEvents fraCustomer As System.Windows.Forms.GroupBox
        Friend WithEvents optCostCenter As System.Windows.Forms.RadioButton
        Friend WithEvents Label3 As System.Windows.Forms.Label
        Friend WithEvents Label4 As System.Windows.Forms.Label
        Friend WithEvents cmdok As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents fraCCenter As System.Windows.Forms.GroupBox
        Friend WithEvents dtpFrom As System.Windows.Forms.DateTimePicker
        Friend WithEvents dtpto As System.Windows.Forms.DateTimePicker
        Friend WithEvents cmdSearchCustomer As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cboEmployeeId As System.Windows.Forms.ComboBox
        Friend WithEvents optAllEmployees As System.Windows.Forms.RadioButton
        Friend WithEvents chkAllCustomer As System.Windows.Forms.CheckBox
        Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
        Friend WithEvents cboListTravelAgencyBranchs As System.Windows.Forms.ComboBox
        Friend WithEvents lblCoin As System.Windows.Forms.Label
        Friend WithEvents cboCoin As System.Windows.Forms.ComboBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmCustomerSalesByEmpId))
        Me.Label1 = New IntegraMenuUserC.uscLabel()
        Me.txtCustomerDocument = New System.Windows.Forms.TextBox()
        Me.txtCustomerName = New System.Windows.Forms.TextBox()
        Me.cmdSearchCustomer = New IntegraMenuUserC.uscIntegraBoton()
        Me.cboEmployeeId = New System.Windows.Forms.ComboBox()
        Me.optCostCenter = New System.Windows.Forms.RadioButton()
        Me.optAllEmployees = New System.Windows.Forms.RadioButton()
        Me.Label2 = New IntegraMenuUserC.uscLabel()
        Me.dtpFrom = New System.Windows.Forms.DateTimePicker()
        Me.dtpto = New System.Windows.Forms.DateTimePicker()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.lblCoin = New IntegraMenuUserC.uscLabel()
        Me.cboCoin = New System.Windows.Forms.ComboBox()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.cboListTravelAgencyBranchs = New System.Windows.Forms.ComboBox()
        Me.fraCustomer = New System.Windows.Forms.GroupBox()
        Me.chkAllCustomer = New System.Windows.Forms.CheckBox()
        Me.fraCCenter = New System.Windows.Forms.GroupBox()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.Label4 = New IntegraMenuUserC.uscLabel()
        Me.Label3 = New IntegraMenuUserC.uscLabel()
        Me.cmdok = New IntegraMenuUserC.uscIntegraBoton()
        Me.GroupBox1.SuspendLayout
        Me.GroupBox3.SuspendLayout
        Me.fraCustomer.SuspendLayout
        Me.fraCCenter.SuspendLayout
        Me.GroupBox2.SuspendLayout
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
        'Label1
        '
        Me.Label1.AutoSize = true
        Me.Label1.Location = New System.Drawing.Point(16, 43)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(62, 13)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Documento"
        '
        'txtCustomerDocument
        '
        Me.txtCustomerDocument.Enabled = false
        Me.txtCustomerDocument.Location = New System.Drawing.Point(104, 41)
        Me.txtCustomerDocument.MaxLength = 20
        Me.txtCustomerDocument.Name = "txtCustomerDocument"
        Me.txtCustomerDocument.Size = New System.Drawing.Size(112, 20)
        Me.txtCustomerDocument.TabIndex = 2
        '
        'txtCustomerName
        '
        Me.txtCustomerName.Location = New System.Drawing.Point(19, 85)
        Me.txtCustomerName.Name = "txtCustomerName"
        Me.txtCustomerName.ReadOnly = true
        Me.txtCustomerName.Size = New System.Drawing.Size(229, 20)
        Me.txtCustomerName.TabIndex = 2
        '
        'cmdSearchCustomer
        '
        Me.cmdSearchCustomer.Enabled = false
        Me.cmdSearchCustomer.Location = New System.Drawing.Point(224, 41)
        Me.cmdSearchCustomer.Name = "cmdSearchCustomer"
        Me.cmdSearchCustomer.Size = New System.Drawing.Size(24, 20)
        Me.cmdSearchCustomer.TabIndex = 3
        Me.cmdSearchCustomer.Text = "..."
        '
        'cboEmployeeId
        '
        Me.cboEmployeeId.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboEmployeeId.Enabled = false
        Me.cboEmployeeId.Location = New System.Drawing.Point(16, 71)
        Me.cboEmployeeId.Name = "cboEmployeeId"
        Me.cboEmployeeId.Size = New System.Drawing.Size(200, 21)
        Me.cboEmployeeId.TabIndex = 8
        '
        'optCostCenter
        '
        Me.optCostCenter.AutoSize = true
        Me.optCostCenter.Location = New System.Drawing.Point(16, 45)
        Me.optCostCenter.Name = "optCostCenter"
        Me.optCostCenter.Size = New System.Drawing.Size(151, 17)
        Me.optCostCenter.TabIndex = 7
        Me.optCostCenter.Text = "Id de Empleado Especifico"
        '
        'optAllEmployees
        '
        Me.optAllEmployees.AutoSize = true
        Me.optAllEmployees.Checked = true
        Me.optAllEmployees.Location = New System.Drawing.Point(16, 22)
        Me.optAllEmployees.Name = "optAllEmployees"
        Me.optAllEmployees.Size = New System.Drawing.Size(126, 17)
        Me.optAllEmployees.TabIndex = 6
        Me.optAllEmployees.TabStop = true
        Me.optAllEmployees.Text = "Todos los Empleados"
        '
        'Label2
        '
        Me.Label2.AutoSize = true
        Me.Label2.Location = New System.Drawing.Point(16, 67)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(79, 13)
        Me.Label2.TabIndex = 8
        Me.Label2.Text = "Nombre Cliente"
        '
        'dtpFrom
        '
        Me.dtpFrom.CustomFormat = "dd/MM/yyyy"
        Me.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpFrom.Location = New System.Drawing.Point(104, 15)
        Me.dtpFrom.Name = "dtpFrom"
        Me.dtpFrom.Size = New System.Drawing.Size(112, 20)
        Me.dtpFrom.TabIndex = 4
        '
        'dtpto
        '
        Me.dtpto.CustomFormat = "dd/MM/yyyy"
        Me.dtpto.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpto.Location = New System.Drawing.Point(104, 39)
        Me.dtpto.Name = "dtpto"
        Me.dtpto.Size = New System.Drawing.Size(112, 20)
        Me.dtpto.TabIndex = 5
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.lblCoin)
        Me.GroupBox1.Controls.Add(Me.cboCoin)
        Me.GroupBox1.Controls.Add(Me.GroupBox3)
        Me.GroupBox1.Controls.Add(Me.fraCustomer)
        Me.GroupBox1.Controls.Add(Me.fraCCenter)
        Me.GroupBox1.Controls.Add(Me.GroupBox2)
        Me.GroupBox1.Location = New System.Drawing.Point(4, 59)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(276, 425)
        Me.GroupBox1.TabIndex = 11
        Me.GroupBox1.TabStop = false
        Me.GroupBox1.Text = "Criterios de Busqueda"
        '
        'lblCoin
        '
        Me.lblCoin.AutoSize = true
        Me.lblCoin.Location = New System.Drawing.Point(21, 392)
        Me.lblCoin.Name = "lblCoin"
        Me.lblCoin.Size = New System.Drawing.Size(46, 13)
        Me.lblCoin.TabIndex = 17
        Me.lblCoin.Text = "Moneda"
        '
        'cboCoin
        '
        Me.cboCoin.Location = New System.Drawing.Point(112, 389)
        Me.cboCoin.Name = "cboCoin"
        Me.cboCoin.Size = New System.Drawing.Size(144, 21)
        Me.cboCoin.TabIndex = 16
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.cboListTravelAgencyBranchs)
        Me.GroupBox3.Location = New System.Drawing.Point(8, 320)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(260, 59)
        Me.GroupBox3.TabIndex = 15
        Me.GroupBox3.TabStop = false
        Me.GroupBox3.Text = "Sucursales"
        '
        'cboListTravelAgencyBranchs
        '
        Me.cboListTravelAgencyBranchs.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.cboListTravelAgencyBranchs.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboListTravelAgencyBranchs.Enabled = false
        Me.cboListTravelAgencyBranchs.Location = New System.Drawing.Point(16, 19)
        Me.cboListTravelAgencyBranchs.Name = "cboListTravelAgencyBranchs"
        Me.cboListTravelAgencyBranchs.Size = New System.Drawing.Size(232, 21)
        Me.cboListTravelAgencyBranchs.TabIndex = 9
        '
        'fraCustomer
        '
        Me.fraCustomer.Controls.Add(Me.chkAllCustomer)
        Me.fraCustomer.Controls.Add(Me.cmdSearchCustomer)
        Me.fraCustomer.Controls.Add(Me.Label2)
        Me.fraCustomer.Controls.Add(Me.txtCustomerDocument)
        Me.fraCustomer.Controls.Add(Me.txtCustomerName)
        Me.fraCustomer.Controls.Add(Me.Label1)
        Me.fraCustomer.Location = New System.Drawing.Point(8, 21)
        Me.fraCustomer.Name = "fraCustomer"
        Me.fraCustomer.Size = New System.Drawing.Size(260, 118)
        Me.fraCustomer.TabIndex = 11
        Me.fraCustomer.TabStop = false
        Me.fraCustomer.Text = "Seleccion de Cliente"
        '
        'chkAllCustomer
        '
        Me.chkAllCustomer.AutoSize = true
        Me.chkAllCustomer.Checked = true
        Me.chkAllCustomer.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkAllCustomer.Location = New System.Drawing.Point(16, 15)
        Me.chkAllCustomer.Name = "chkAllCustomer"
        Me.chkAllCustomer.Size = New System.Drawing.Size(112, 17)
        Me.chkAllCustomer.TabIndex = 1
        Me.chkAllCustomer.Text = "Todos los Clientes"
        '
        'fraCCenter
        '
        Me.fraCCenter.Controls.Add(Me.optCostCenter)
        Me.fraCCenter.Controls.Add(Me.cboEmployeeId)
        Me.fraCCenter.Controls.Add(Me.optAllEmployees)
        Me.fraCCenter.Location = New System.Drawing.Point(8, 219)
        Me.fraCCenter.Name = "fraCCenter"
        Me.fraCCenter.Size = New System.Drawing.Size(260, 98)
        Me.fraCCenter.TabIndex = 0
        Me.fraCCenter.TabStop = false
        Me.fraCCenter.Text = "Seleccione Id de Empleado"
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.dtpFrom)
        Me.GroupBox2.Controls.Add(Me.dtpto)
        Me.GroupBox2.Controls.Add(Me.Label4)
        Me.GroupBox2.Controls.Add(Me.Label3)
        Me.GroupBox2.Location = New System.Drawing.Point(8, 142)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(260, 74)
        Me.GroupBox2.TabIndex = 14
        Me.GroupBox2.TabStop = false
        Me.GroupBox2.Text = "Seleccione Fechas"
        '
        'Label4
        '
        Me.Label4.AutoSize = true
        Me.Label4.Location = New System.Drawing.Point(16, 45)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(38, 13)
        Me.Label4.TabIndex = 13
        Me.Label4.Text = "Hasta:"
        '
        'Label3
        '
        Me.Label3.AutoSize = true
        Me.Label3.Location = New System.Drawing.Point(16, 21)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(77, 13)
        Me.Label3.TabIndex = 12
        Me.Label3.Text = "Ventas Desde:"
        '
        'cmdok
        '
        Me.cmdok.Location = New System.Drawing.Point(185, 490)
        Me.cmdok.Name = "cmdok"
        Me.cmdok.Size = New System.Drawing.Size(75, 21)
        Me.cmdok.TabIndex = 10
        Me.cmdok.Text = "Aceptar"
        '
        'frmCustomerSalesByEmpId
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.Controls.Add(Me.cmdok)
        Me.Controls.Add(Me.GroupBox1)
        Me.Name = "frmCustomerSalesByEmpId"
        Me.Size = New System.Drawing.Size(285, 514)
        Me.Controls.SetChildIndex(Me.GroupBox1, 0)
        Me.Controls.SetChildIndex(Me.cmdok, 0)
        Me.GroupBox1.ResumeLayout(false)
        Me.GroupBox1.PerformLayout
        Me.GroupBox3.ResumeLayout(false)
        Me.fraCustomer.ResumeLayout(false)
        Me.fraCustomer.PerformLayout
        Me.fraCCenter.ResumeLayout(false)
        Me.fraCCenter.PerformLayout
        Me.GroupBox2.ResumeLayout(false)
        Me.GroupBox2.PerformLayout
        Me.ResumeLayout(false)

End Sub

#End Region

#Region "Variables"
        Public CustomerId As Integer
        Private frmPrim As frmMain
        Private objParameters As Collection
        Private LocalCoin() As Boolean
#End Region

        Private Sub cmdok_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdok.Click
            Dim objDatabase As New DataBaseCompV2.clsDbOperation

            objDatabase.SPName = "sp_ReadInvoiceDetail"

            Dim strNomInforme As String
            strNomInforme = "rptCustomerSalesByEmployeeId.rpt"

            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            objParameters = New Collection

            AddParameter("@cusThirdPartyId", DbType.Int32, Me.txtCustomerDocument.Tag, ParameterDirection.Input)
            If cboEmployeeId.Enabled = False Then
                AddParameter("@CustomerEmployeeId", DbType.Int32, 0, ParameterDirection.Input)
            Else
                AddParameter("@CustomerEmployeeId", DbType.Int32, CInt(Me.cboEmployeeId.SelectedValue), ParameterDirection.Input)
            End If
            AddParameter("@TravelAgencyBranchId", DbType.Int32, Me.cboListTravelAgencyBranchs.SelectedValue, ParameterDirection.Input)
            AddParameter("@InitialDate", DbType.DateTime, Me.dtpFrom.Value, ParameterDirection.Input)
            AddParameter("@FinalDate", DbType.DateTime, Me.dtpto.Value, ParameterDirection.Input)

            AddParameter("@supThirdPartyId", DbType.Int32, 0, ParameterDirection.Input)
            AddParameter("@AgencyId", DbType.Int32, 0, ParameterDirection.Input)
            AddParameter("@CityBranchIATA", DbType.String, "", ParameterDirection.Input)
            AddParameter("@CoinIATA", DbType.String, "", ParameterDirection.Input)
            AddParameter("@CustomerCenterCostId ", DbType.Int32, 0, ParameterDirection.Input)
            AddParameter("@CustomerGroupId", DbType.Int32, 0, ParameterDirection.Input)
            AddParameter("@ShowItinerary", DbType.Boolean, True, ParameterDirection.Input)

            If objDatabase.ExecuteSP(objParameters) Then

                Dim dsClientesCC As DataSet
                dsClientesCC = objDatabase.Dataset

                Dim rptReport As New Integra_Report.Integra_report.ReportDocument
                Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table

                rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Customer\" & strNomInforme)
                rptReport.SetParameterValue("InitialDate", Me.dtpFrom.Value)
                rptReport.SetParameterValue("FinalDate", Me.dtpto.Value)
                rptReport.SetParameterValue("Coin", cboCoin.Text)
                rptReport.SetParameterValue("Agency", gstrtravelAgencyName)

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
                MsgBox("Error al generar el reporte " &
                        objDatabase.ErrorNumber.ToString &
                        objDatabase.ErrorDescription)
            End If
        End Sub

        Private Sub txtCustomerDocument_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtCustomerDocument.Leave
            Dim objCustomer As Customer.clsCustomer

            If Len(txtCustomerDocument.Text) > 2 Then
                objCustomer = New Customer.clsCustomer
                Try
                    With objCustomer
                        .UdlFileName = gstrBackOfficeUDLName
                        .ThirdParty.TravelAgencyBranchID = gintTravelAgencyBranchID
                        .ThirdParty.DocumentNumber = txtCustomerDocument.Text
                        .ThirdParty.FirstName = "%"
                        .ThirdParty.LastName = "%"

                        If .Load() Then
                            If Not objCustomer.HEmployees Then
                                MessageBox.Show("El Cliente no maneja id de empleado", "Id de empleado", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                CustomerId = 0
                                txtCustomerDocument.Tag = ""
                            Else
                                txtCustomerDocument.Tag = objCustomer.ThirdParty.ID
                                txtCustomerName.Text =  IIf(objCustomer.ThirdParty.DocumentTypeID <> 4, objCustomer.ThirdParty.FirstName & " " & objCustomer.ThirdParty.LastName, objCustomer.ThirdParty.FirstName)
                                CustomerId = objCustomer.ID
                                Call LoadCustomerEmployeeId()
                            End If
                        End If
                    End With
                Catch ex As Exception
                    objCustomer = Nothing
                End Try
            Else
                txtCustomerDocument.Tag = ""
            End If
        End Sub

        Private Sub cmdSearchCustomer_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSearchCustomer.Click
            Call ShowCustomerSearchForm()
        End Sub

        Private Sub ShowCustomerSearchForm()
            Dim ofrmSearch As New frmCustomerSearch
            Dim bLoadCCenter As Boolean
            Dim objCustomer As Customer.clsCustomer

            Const CUSTOMER As Integer = 1
            ofrmSearch.ThirdPartyTypeID = CUSTOMER
            ofrmSearch.ShowDialog()

            If ofrmSearch.OK Then
                objCustomer = ofrmSearch.Customer
                If Not objCustomer.HEmployees Then
                    MessageBox.Show("El cliente no maneja Id de Empleado", "Cliente", MessageBoxButtons.OK)
                    txtCustomerName.Text = ""
                    txtCustomerDocument.Tag = ""
                    CustomerId = 0
                    txtCustomerDocument.Text = ""
                Else
                    txtCustomerDocument.Tag = objCustomer.ThirdParty.ID
                    txtCustomerDocument.Text = objCustomer.ThirdParty.DocumentNumber
                    txtCustomerName.Text =  IIf(objCustomer.ThirdParty.DocumentTypeID <> 4, objCustomer.ThirdParty.FirstName & " " & objCustomer.ThirdParty.LastName, objCustomer.ThirdParty.FirstName)
                    CustomerId = objCustomer.ID

                    Call LoadCustomerEmployeeId()
                End If
            End If
            ofrmSearch = Nothing
        End Sub

        Private Function LoadCustomerEmployeeId()
            Dim EmployeesId As New Customer.clsEmployeeID
            Dim dsEmployeeId As DataSet
            EmployeesId.UdlFileName = gstrBackOfficeUDLName
            EmployeesId.CustomerID = Me.CustomerId
            dsEmployeeId = EmployeesId.List

            If dsEmployeeId.Tables.Count > 0 Then
                cboEmployeeId.DataSource = dsEmployeeId.Tables(0)
                cboEmployeeId.ValueMember = "ID"
                cboEmployeeId.DisplayMember = "CustomerEmployeeID"
                cboEmployeeId.Refresh()
            End If

        End Function

        Private Sub optCostCenter_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles optCostCenter.CheckedChanged
            If optCostCenter.Checked Then
                If CustomerId > 0 Then
                    cboEmployeeId.Enabled = True
                Else
                    MessageBox.Show("Debe Selecionar un Cliente en especifico", "Informes!!", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Me.optAllEmployees.Checked = True
                End If
            Else
                cboEmployeeId.Enabled = False
            End If
        End Sub




        Private Sub frmCustomerSalesByEmpId_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            'frmPrim = Me.ParentForm
            Call gTlbDeActivatedEdition()
            Call gTlbDeActivateNavigation()
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
            Call gTlbSaveToolBarState(Me.Name)

            Call mLoadTravelAgencyBranches()

            Call LoadCoins()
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




        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                Case 1 'Anterior
                Case 2 'Siguiente
                Case 3 'Ultimo
                Case 4 ' Buscar
                Case 5 'Nuevo
                Case 6 'Editar
                Case 7 'Grabar
                Case 8 'Deshacer
                Case 9 'Borrar
                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub

        Private Sub chkAllCustomer_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAllCustomer.CheckedChanged
            If Me.chkAllCustomer.Checked = True Then
                Me.txtCustomerDocument.Enabled = False
                Me.cmdSearchCustomer.Enabled = False
                Me.txtCustomerDocument.Text = ""
                Me.txtCustomerDocument.Tag = 0
                Me.txtCustomerName.Text = ""
                Me.CustomerId = 0
                Me.cboEmployeeId.DataSource = Nothing
            Else
                Me.txtCustomerDocument.Enabled = True
                Me.cmdSearchCustomer.Enabled = True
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
                        cboCoin.Items.Add(drCoin("IATACODE"))
                        ReDim Preserve LocalCoin(i)
                        LocalCoin(i) = drCoin("islocal")
                        i += 1
                    Loop
                    objDb = Nothing

                    For i = 0 To LocalCoin.GetUpperBound(0)
                        If LocalCoin(i) = True Then
                            cboCoin.SelectedIndex = i
                        End If
                    Next

                Else
                    MessageBox.Show("Imposible Traer listado de Monedas", "Listado Monedas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
            Catch ex As Exception
                MessageBox.Show("Imposible Traer listado de Monedas", "Listado Monedas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try

        End Sub

    End Class
End Namespace

