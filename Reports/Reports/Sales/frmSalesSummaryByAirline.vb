Imports CrystalDecisions.CrystalReports.Engine
Imports DB_Component_V2
Imports System.Windows.Forms
Imports BackOffice.Backoffice
Imports System.IO

Namespace Reports
    Public Class frmSalesSummaryByAirline
        Inherits IntegraMenuUserC.ucIntegraBase
        Public Event Desechar(ByVal TagID As Integer)


        Private frmPrim As frmMain
        Private objParameters As Collection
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
        Friend WithEvents lblInitial As System.Windows.Forms.Label
        Friend WithEvents lblFinal As System.Windows.Forms.Label
        Friend WithEvents dtpFinalDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents dtpInitialDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents txtIata As System.Windows.Forms.TextBox
        Friend WithEvents chkAllIata As System.Windows.Forms.CheckBox
        Friend WithEvents gbBranches As System.Windows.Forms.GroupBox
        Friend WithEvents gbVentas As System.Windows.Forms.GroupBox
        Friend WithEvents gbIata As System.Windows.Forms.GroupBox
        Friend WithEvents gbSupplier As System.Windows.Forms.GroupBox
        Friend WithEvents chkAllBranch As System.Windows.Forms.CheckBox
        Friend WithEvents chkAllSupplier As System.Windows.Forms.CheckBox
        Friend WithEvents cboBranch As System.Windows.Forms.ComboBox
        Friend WithEvents cmdSearchSupplier As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtSupplier As System.Windows.Forms.TextBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmSalesSummaryByAirline))
            Me.cmdAccept = New IntegraMenuUserC.uscIntegraBoton()
            Me.gbBranches = New System.Windows.Forms.GroupBox()
            Me.chkAllBranch = New System.Windows.Forms.CheckBox()
            Me.cboBranch = New System.Windows.Forms.ComboBox()
            Me.gbVentas = New System.Windows.Forms.GroupBox()
            Me.lblInitial = New IntegraMenuUserC.uscLabel()
            Me.lblFinal = New IntegraMenuUserC.uscLabel()
            Me.dtpFinalDate = New System.Windows.Forms.DateTimePicker()
            Me.dtpInitialDate = New System.Windows.Forms.DateTimePicker()
            Me.gbIata = New System.Windows.Forms.GroupBox()
            Me.txtIata = New System.Windows.Forms.TextBox()
            Me.chkAllIata = New System.Windows.Forms.CheckBox()
            Me.gbSupplier = New System.Windows.Forms.GroupBox()
            Me.cmdSearchSupplier = New IntegraMenuUserC.uscIntegraBoton()
            Me.txtSupplier = New System.Windows.Forms.TextBox()
            Me.chkAllSupplier = New System.Windows.Forms.CheckBox()
            Me.gbBranches.SuspendLayout()
            Me.gbVentas.SuspendLayout()
            Me.gbIata.SuspendLayout()
            Me.gbSupplier.SuspendLayout()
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
            Me.cmdAccept.Location = New System.Drawing.Point(445, 365)
            Me.cmdAccept.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.cmdAccept.Name = "cmdAccept"
            Me.cmdAccept.Size = New System.Drawing.Size(107, 31)
            Me.cmdAccept.TabIndex = 5
            Me.cmdAccept.Text = "Aceptar"
            '
            'gbBranches
            '
            Me.gbBranches.Controls.Add(Me.chkAllBranch)
            Me.gbBranches.Controls.Add(Me.cboBranch)
            Me.gbBranches.Location = New System.Drawing.Point(5, 224)
            Me.gbBranches.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.gbBranches.Name = "gbBranches"
            Me.gbBranches.Padding = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.gbBranches.Size = New System.Drawing.Size(552, 63)
            Me.gbBranches.TabIndex = 4
            Me.gbBranches.TabStop = False
            Me.gbBranches.Text = "Sucursal"
            '
            'chkAllBranch
            '
            Me.chkAllBranch.Checked = True
            Me.chkAllBranch.CheckState = System.Windows.Forms.CheckState.Checked
            Me.chkAllBranch.Location = New System.Drawing.Point(471, 17)
            Me.chkAllBranch.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.chkAllBranch.Name = "chkAllBranch"
            Me.chkAllBranch.Size = New System.Drawing.Size(75, 31)
            Me.chkAllBranch.TabIndex = 7
            Me.chkAllBranch.Text = "Todos"
            '
            'cboBranch
            '
            Me.cboBranch.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboBranch.Location = New System.Drawing.Point(21, 20)
            Me.cboBranch.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.cboBranch.Name = "cboBranch"
            Me.cboBranch.Size = New System.Drawing.Size(431, 25)
            Me.cboBranch.TabIndex = 1
            Me.cboBranch.Visible = False
            '
            'gbVentas
            '
            Me.gbVentas.Controls.Add(Me.lblInitial)
            Me.gbVentas.Controls.Add(Me.lblFinal)
            Me.gbVentas.Controls.Add(Me.dtpFinalDate)
            Me.gbVentas.Controls.Add(Me.dtpInitialDate)
            Me.gbVentas.Location = New System.Drawing.Point(5, 82)
            Me.gbVentas.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.gbVentas.Name = "gbVentas"
            Me.gbVentas.Padding = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.gbVentas.Size = New System.Drawing.Size(553, 63)
            Me.gbVentas.TabIndex = 2
            Me.gbVentas.TabStop = False
            Me.gbVentas.Text = "Ventas"
            '
            'lblInitial
            '
            Me.lblInitial.Location = New System.Drawing.Point(33, 23)
            Me.lblInitial.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblInitial.Name = "lblInitial"
            Me.lblInitial.Size = New System.Drawing.Size(53, 26)
            Me.lblInitial.TabIndex = 8
            Me.lblInitial.Text = "Desde"
            '
            'lblFinal
            '
            Me.lblFinal.Location = New System.Drawing.Point(257, 26)
            Me.lblFinal.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblFinal.Name = "lblFinal"
            Me.lblFinal.Size = New System.Drawing.Size(53, 26)
            Me.lblFinal.TabIndex = 7
            Me.lblFinal.Text = "Hasta"
            '
            'dtpFinalDate
            '
            Me.dtpFinalDate.CustomFormat = "dd/MM/yyyy"
            Me.dtpFinalDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpFinalDate.Location = New System.Drawing.Point(319, 21)
            Me.dtpFinalDate.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.dtpFinalDate.Name = "dtpFinalDate"
            Me.dtpFinalDate.Size = New System.Drawing.Size(116, 23)
            Me.dtpFinalDate.TabIndex = 2
            '
            'dtpInitialDate
            '
            Me.dtpInitialDate.CustomFormat = "dd/MM/yyyy"
            Me.dtpInitialDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpInitialDate.Location = New System.Drawing.Point(101, 21)
            Me.dtpInitialDate.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.dtpInitialDate.Name = "dtpInitialDate"
            Me.dtpInitialDate.Size = New System.Drawing.Size(116, 23)
            Me.dtpInitialDate.TabIndex = 1
            '
            'gbIata
            '
            Me.gbIata.Controls.Add(Me.txtIata)
            Me.gbIata.Controls.Add(Me.chkAllIata)
            Me.gbIata.Location = New System.Drawing.Point(5, 294)
            Me.gbIata.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.gbIata.Name = "gbIata"
            Me.gbIata.Padding = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.gbIata.Size = New System.Drawing.Size(553, 63)
            Me.gbIata.TabIndex = 8
            Me.gbIata.TabStop = False
            Me.gbIata.Text = "Codigo Iata"
            '
            'txtIata
            '
            Me.txtIata.Location = New System.Drawing.Point(20, 25)
            Me.txtIata.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtIata.Name = "txtIata"
            Me.txtIata.Size = New System.Drawing.Size(431, 23)
            Me.txtIata.TabIndex = 4
            Me.txtIata.Visible = False
            '
            'chkAllIata
            '
            Me.chkAllIata.Checked = True
            Me.chkAllIata.CheckState = System.Windows.Forms.CheckState.Checked
            Me.chkAllIata.Location = New System.Drawing.Point(469, 22)
            Me.chkAllIata.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.chkAllIata.Name = "chkAllIata"
            Me.chkAllIata.Size = New System.Drawing.Size(75, 31)
            Me.chkAllIata.TabIndex = 6
            Me.chkAllIata.Text = "Todos"
            '
            'gbSupplier
            '
            Me.gbSupplier.Controls.Add(Me.cmdSearchSupplier)
            Me.gbSupplier.Controls.Add(Me.txtSupplier)
            Me.gbSupplier.Controls.Add(Me.chkAllSupplier)
            Me.gbSupplier.Location = New System.Drawing.Point(5, 153)
            Me.gbSupplier.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.gbSupplier.Name = "gbSupplier"
            Me.gbSupplier.Padding = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.gbSupplier.Size = New System.Drawing.Size(552, 63)
            Me.gbSupplier.TabIndex = 9
            Me.gbSupplier.TabStop = False
            Me.gbSupplier.Text = "Proveedor"
            '
            'cmdSearchSupplier
            '
            Me.cmdSearchSupplier.Location = New System.Drawing.Point(420, 18)
            Me.cmdSearchSupplier.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.cmdSearchSupplier.Name = "cmdSearchSupplier"
            Me.cmdSearchSupplier.Size = New System.Drawing.Size(32, 29)
            Me.cmdSearchSupplier.TabIndex = 10
            Me.cmdSearchSupplier.Text = "..."
            Me.cmdSearchSupplier.Visible = False
            '
            'txtSupplier
            '
            Me.txtSupplier.Enabled = False
            Me.txtSupplier.Location = New System.Drawing.Point(20, 21)
            Me.txtSupplier.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtSupplier.Name = "txtSupplier"
            Me.txtSupplier.Size = New System.Drawing.Size(391, 23)
            Me.txtSupplier.TabIndex = 9
            Me.txtSupplier.Visible = False
            '
            'chkAllSupplier
            '
            Me.chkAllSupplier.Checked = True
            Me.chkAllSupplier.CheckState = System.Windows.Forms.CheckState.Checked
            Me.chkAllSupplier.Location = New System.Drawing.Point(469, 18)
            Me.chkAllSupplier.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.chkAllSupplier.Name = "chkAllSupplier"
            Me.chkAllSupplier.Size = New System.Drawing.Size(75, 31)
            Me.chkAllSupplier.TabIndex = 8
            Me.chkAllSupplier.Text = "Todos"
            '
            'frmSalesSummaryByAirline
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 17.0!)
            Me.Controls.Add(Me.gbSupplier)
            Me.Controls.Add(Me.gbIata)
            Me.Controls.Add(Me.gbVentas)
            Me.Controls.Add(Me.gbBranches)
            Me.Controls.Add(Me.cmdAccept)
            Me.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.Name = "frmSalesSummaryByAirline"
            Me.Size = New System.Drawing.Size(563, 411)
            Me.Controls.SetChildIndex(Me.cmdAccept, 0)
            Me.Controls.SetChildIndex(Me.gbBranches, 0)
            Me.Controls.SetChildIndex(Me.gbVentas, 0)
            Me.Controls.SetChildIndex(Me.gbIata, 0)
            Me.Controls.SetChildIndex(Me.gbSupplier, 0)
            Me.gbBranches.ResumeLayout(False)
            Me.gbVentas.ResumeLayout(False)
            Me.gbIata.ResumeLayout(False)
            Me.gbIata.PerformLayout()
            Me.gbSupplier.ResumeLayout(False)
            Me.gbSupplier.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

#End Region
        Private Sub frmVentaDetallada_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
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

            Dim objOficce As Object

            For Each objOficce In gcolTravelAgencyBranches

                Dim drNewRow As DataRow = dsTravelAgencyBranches.Tables("Branches").NewRow

                drNewRow("ID") = objOficce.ID
                drNewRow("Name") = objOficce.Name
                dsTravelAgencyBranches.Tables("Branches").Rows.Add(drNewRow)

            Next

            Try

                Me.cboBranch.DataSource = Nothing
                Me.cboBranch.Items.Clear()
                Me.cboBranch.DataSource = dsTravelAgencyBranches.Tables(0)
                Me.cboBranch.DisplayMember = "Name"
                Me.cboBranch.ValueMember = "ID"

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

        Private Sub chkAllIata_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAllIata.CheckedChanged
            If chkAllIata.Checked = True Then
                Me.txtIata.Visible = False
                Me.txtIata.Text = ""
            Else
                Me.txtIata.Visible = True
                Me.txtIata.Focus()
            End If
        End Sub

        Private Sub chkAllSupplier_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAllSupplier.CheckedChanged
            If chkAllSupplier.Checked = True Then
                Me.txtSupplier.Visible = False
                Me.cmdSearchSupplier.Visible = False
                Me.txtSupplier.Text = ""
                Me.txtSupplier.Tag = 0
            ElseIf chkAllSupplier.Checked = False Then
                Me.txtSupplier.Visible = True
                Me.cmdSearchSupplier.Visible = True
            End If
        End Sub

        Private Sub chkAllBranch_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAllBranch.CheckedChanged
            If chkAllBranch.Checked = True Then
                Me.cboBranch.Visible = False
            ElseIf chkAllBranch.Checked = False Then
                Me.cboBranch.Visible = True
            End If
        End Sub

        Private Sub cmdSearchSupplier_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSearchSupplier.Click
            Dim objFormSearchCustomer As New frmCustomerSearch

            objFormSearchCustomer.ThirdPartyTypeID = 2
            objFormSearchCustomer.LastName = True
            objFormSearchCustomer.SearchName = " Buscar Proveedor"
            objFormSearchCustomer.ShowDialog()

            If objFormSearchCustomer.OK = True Then
                Dim objSup As Suppliers.clsSuppliers
                objSup = objFormSearchCustomer.Supplier
                Me.txtSupplier.Text = objFormSearchCustomer.ThirdPartyName
                Me.txtSupplier.Tag = objSup.ThirdPartyID
                objSup = Nothing
            Else
                Me.txtSupplier.Text = ""
                Me.txtSupplier.Tag = 0
            End If

            objFormSearchCustomer = Nothing
        End Sub

        Private Sub cmdAccept_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAccept.Click
            Dim strNomInforme As String
            Dim objDatabase As New DataBaseCompV2.clsDbOperation

            objDatabase.SPName = "sp_ReadInvoiceDetail"
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            objParameters = New Collection

            AddParameter("@ShowItinerary", DbType.Boolean, True, ParameterDirection.Input)
            AddParameter("@ShowAerealSales", DbType.Boolean, True, ParameterDirection.Input)

            AddParameter("@InitialDate", DbType.DateTime, Me.dtpInitialDate.Value, ParameterDirection.Input)
            AddParameter("@FinalDate", DbType.DateTime, Me.dtpFinalDate.Value, ParameterDirection.Input)

            If Not Me.chkAllIata.Checked Then
                AddParameter("@TicketBranchIATACode", DbType.String, Me.txtIata.Text, ParameterDirection.Input)
            End If
            strNomInforme = "rptSalesSummaryByAirline.rpt"

            If Not Me.chkAllBranch.Checked Then
                AddParameter("@TravelAgencyBranchId", DbType.Int32, Me.cboBranch.SelectedValue, ParameterDirection.Input)
            End If

            If Not Me.chkAllSupplier.Checked Then
                AddParameter("@supThirdPartyId", DbType.Int32, Me.txtSupplier.Tag, ParameterDirection.Input)
            End If

            If objDatabase.ExecuteSP(objParameters) Then

                Dim dsReasonCode As DataSet
                dsReasonCode = objDatabase.Dataset

                Dim rptReport As New Integra_Report.Integra_report.ReportDocument
                Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table

                rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Sales\" & strNomInforme)
                rptReport.SetParameterValue("InitialDate", Me.dtpInitialDate.Value)
                rptReport.SetParameterValue("FinalDate", Me.dtpFinalDate.Value)
                If Not Me.chkAllBranch.Checked Then
                    rptReport.SetParameterValue("Agency", Me.cboBranch.Text)
                Else
                    rptReport.SetParameterValue("Agency", "Todas")
                End If

                If Not Me.chkAllIata.Checked Then
                    rptReport.SetParameterValue("iata", Me.txtIata.Text)
                Else
                    rptReport.SetParameterValue("iata", "Todos")
                End If

                If Not Me.chkAllSupplier.Checked Then
                    rptReport.SetParameterValue("Supplier", Me.txtSupplier.Text)
                Else
                    rptReport.SetParameterValue("Supplier", "Todos")
                End If

                tbCurrent = rptReport.Database.Tables(0)
                tbCurrent.SetDataSource(dsReasonCode.Tables(0))

                Dim objfrmReportView As frmReportView
                objfrmReportView = New frmReportView
                objfrmReportView.Tittle = Me.Tittle
                objfrmReportView.Source = rptReport
                objfrmReportView.WindowState = FormWindowState.Maximized

                objfrmReportView.Show()
                objfrmReportView = Nothing

                dsReasonCode = Nothing

            Else
                MsgBox("Error al generar el reporte " & _
                        objDatabase.ErrorNumber.ToString & _
                        objDatabase.ErrorDescription)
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

    End Class
End Namespace


