Imports CrystalDecisions.CrystalReports.Engine
Imports DB_Component_V2
Imports System.Windows.Forms
Imports BackOffice.Backoffice
Imports System.IO

Namespace Reports
    Public Class frmVentaDetallada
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmVentaDetallada))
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
        Me.gbBranches.SuspendLayout
        Me.gbVentas.SuspendLayout
        Me.gbIata.SuspendLayout
        Me.gbSupplier.SuspendLayout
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
        'cmdAccept
        '
        Me.cmdAccept.Location = New System.Drawing.Point(266, 262)
        Me.cmdAccept.Name = "cmdAccept"
        Me.cmdAccept.Size = New System.Drawing.Size(80, 22)
        Me.cmdAccept.TabIndex = 5
        Me.cmdAccept.Text = "Aceptar"
        '
        'gbBranches
        '
        Me.gbBranches.Controls.Add(Me.chkAllBranch)
        Me.gbBranches.Controls.Add(Me.cboBranch)
        Me.gbBranches.Location = New System.Drawing.Point(6, 156)
        Me.gbBranches.Name = "gbBranches"
        Me.gbBranches.Size = New System.Drawing.Size(356, 45)
        Me.gbBranches.TabIndex = 4
        Me.gbBranches.TabStop = false
        Me.gbBranches.Text = "Sucursal"
        '
        'chkAllBranch
        '
        Me.chkAllBranch.AutoSize = true
        Me.chkAllBranch.Checked = true
        Me.chkAllBranch.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkAllBranch.Location = New System.Drawing.Point(282, 14)
        Me.chkAllBranch.Name = "chkAllBranch"
        Me.chkAllBranch.Size = New System.Drawing.Size(56, 17)
        Me.chkAllBranch.TabIndex = 7
        Me.chkAllBranch.Text = "Todos"
        '
        'cboBranch
        '
        Me.cboBranch.Location = New System.Drawing.Point(15, 15)
        Me.cboBranch.Name = "cboBranch"
        Me.cboBranch.Size = New System.Drawing.Size(246, 21)
        Me.cboBranch.TabIndex = 1
        Me.cboBranch.Visible = false
        '
        'gbVentas
        '
        Me.gbVentas.Controls.Add(Me.lblInitial)
        Me.gbVentas.Controls.Add(Me.lblFinal)
        Me.gbVentas.Controls.Add(Me.dtpFinalDate)
        Me.gbVentas.Controls.Add(Me.dtpInitialDate)
        Me.gbVentas.Location = New System.Drawing.Point(6, 64)
        Me.gbVentas.Name = "gbVentas"
        Me.gbVentas.Size = New System.Drawing.Size(356, 45)
        Me.gbVentas.TabIndex = 2
        Me.gbVentas.TabStop = false
        Me.gbVentas.Text = "Ventas"
        '
        'lblInitial
        '
        Me.lblInitial.AutoSize = true
        Me.lblInitial.Location = New System.Drawing.Point(12, 21)
        Me.lblInitial.Name = "lblInitial"
        Me.lblInitial.Size = New System.Drawing.Size(38, 13)
        Me.lblInitial.TabIndex = 8
        Me.lblInitial.Text = "Desde"
        '
        'lblFinal
        '
        Me.lblFinal.AutoSize = true
        Me.lblFinal.Location = New System.Drawing.Point(172, 21)
        Me.lblFinal.Name = "lblFinal"
        Me.lblFinal.Size = New System.Drawing.Size(35, 13)
        Me.lblFinal.TabIndex = 7
        Me.lblFinal.Text = "Hasta"
        '
        'dtpFinalDate
        '
        Me.dtpFinalDate.CustomFormat = "dd/MM/yyyy"
        Me.dtpFinalDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpFinalDate.Location = New System.Drawing.Point(218, 15)
        Me.dtpFinalDate.Name = "dtpFinalDate"
        Me.dtpFinalDate.Size = New System.Drawing.Size(102, 20)
        Me.dtpFinalDate.TabIndex = 2
        '
        'dtpInitialDate
        '
        Me.dtpInitialDate.CustomFormat = "dd/MM/yyyy"
        Me.dtpInitialDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpInitialDate.Location = New System.Drawing.Point(68, 15)
        Me.dtpInitialDate.Name = "dtpInitialDate"
        Me.dtpInitialDate.Size = New System.Drawing.Size(98, 20)
        Me.dtpInitialDate.TabIndex = 1
        '
        'gbIata
        '
        Me.gbIata.Controls.Add(Me.txtIata)
        Me.gbIata.Controls.Add(Me.chkAllIata)
        Me.gbIata.Location = New System.Drawing.Point(5, 202)
        Me.gbIata.Name = "gbIata"
        Me.gbIata.Size = New System.Drawing.Size(356, 45)
        Me.gbIata.TabIndex = 8
        Me.gbIata.TabStop = false
        Me.gbIata.Text = "Codigo Iata"
        '
        'txtIata
        '
        Me.txtIata.Location = New System.Drawing.Point(15, 17)
        Me.txtIata.Name = "txtIata"
        Me.txtIata.Size = New System.Drawing.Size(246, 20)
        Me.txtIata.TabIndex = 4
        Me.txtIata.Visible = false
        '
        'chkAllIata
        '
        Me.chkAllIata.AutoSize = true
        Me.chkAllIata.Checked = true
        Me.chkAllIata.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkAllIata.Location = New System.Drawing.Point(282, 15)
        Me.chkAllIata.Name = "chkAllIata"
        Me.chkAllIata.Size = New System.Drawing.Size(56, 17)
        Me.chkAllIata.TabIndex = 6
        Me.chkAllIata.Text = "Todos"
        '
        'gbSupplier
        '
        Me.gbSupplier.Controls.Add(Me.cmdSearchSupplier)
        Me.gbSupplier.Controls.Add(Me.txtSupplier)
        Me.gbSupplier.Controls.Add(Me.chkAllSupplier)
        Me.gbSupplier.Location = New System.Drawing.Point(6, 110)
        Me.gbSupplier.Name = "gbSupplier"
        Me.gbSupplier.Size = New System.Drawing.Size(355, 45)
        Me.gbSupplier.TabIndex = 9
        Me.gbSupplier.TabStop = false
        Me.gbSupplier.Text = "Proveedor"
        '
        'cmdSearchSupplier
        '
        Me.cmdSearchSupplier.Location = New System.Drawing.Point(245, 18)
        Me.cmdSearchSupplier.Name = "cmdSearchSupplier"
        Me.cmdSearchSupplier.Size = New System.Drawing.Size(24, 21)
        Me.cmdSearchSupplier.TabIndex = 10
        Me.cmdSearchSupplier.Text = "..."
        Me.cmdSearchSupplier.Visible = false
        '
        'txtSupplier
        '
        Me.txtSupplier.Enabled = false
        Me.txtSupplier.Location = New System.Drawing.Point(15, 19)
        Me.txtSupplier.Name = "txtSupplier"
        Me.txtSupplier.Size = New System.Drawing.Size(224, 20)
        Me.txtSupplier.TabIndex = 9
        Me.txtSupplier.Visible = false
        '
        'chkAllSupplier
        '
        Me.chkAllSupplier.AutoSize = true
        Me.chkAllSupplier.Checked = true
        Me.chkAllSupplier.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkAllSupplier.Location = New System.Drawing.Point(282, 17)
        Me.chkAllSupplier.Name = "chkAllSupplier"
        Me.chkAllSupplier.Size = New System.Drawing.Size(56, 17)
        Me.chkAllSupplier.TabIndex = 8
        Me.chkAllSupplier.Text = "Todos"
        '
        'frmVentaDetallada
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.Controls.Add(Me.gbSupplier)
        Me.Controls.Add(Me.gbIata)
        Me.Controls.Add(Me.gbVentas)
        Me.Controls.Add(Me.gbBranches)
        Me.Controls.Add(Me.cmdAccept)
        Me.Name = "frmVentaDetallada"
        Me.Size = New System.Drawing.Size(365, 290)
        Me.Controls.SetChildIndex(Me.cmdAccept, 0)
        Me.Controls.SetChildIndex(Me.gbBranches, 0)
        Me.Controls.SetChildIndex(Me.gbVentas, 0)
        Me.Controls.SetChildIndex(Me.gbIata, 0)
        Me.Controls.SetChildIndex(Me.gbSupplier, 0)
        Me.gbBranches.ResumeLayout(false)
        Me.gbBranches.PerformLayout
        Me.gbVentas.ResumeLayout(false)
        Me.gbVentas.PerformLayout
        Me.gbIata.ResumeLayout(false)
        Me.gbIata.PerformLayout
        Me.gbSupplier.ResumeLayout(false)
        Me.gbSupplier.PerformLayout
        Me.ResumeLayout(false)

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
            Dim intIndex As Integer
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
            Dim strIata As String
            Dim strNomInforme As String
            Dim objDatabase As New DataBaseCompV2.clsDbOperation

            objDatabase.SPName = "sp_ReadInvoiceDetail"
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            objParameters = New Collection

            AddParameter("@ShowItinerary", DbType.Boolean, True, ParameterDirection.Input)
            AddParameter("@InitialDocDate", DbType.DateTime, Me.dtpInitialDate.Value, ParameterDirection.Input)
            AddParameter("@FinalDocDate", DbType.DateTime, Me.dtpFinalDate.Value, ParameterDirection.Input)

            If Me.chkAllIata.Checked Then
                strIata = ""
                strNomInforme = "rptVentaDetalladaOfic.rpt"
            Else
                strIata = Me.txtIata.Text
                strNomInforme = "rptVentaDetalladaIata.rpt"
                AddParameter("@TicketBranchIATACode", DbType.String, Me.txtIata.Text, ParameterDirection.Input)
            End If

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
                rptReport.SetParameterValue("Agency", gstrtravelAgencyName)

                If Not Me.chkAllIata.Checked Then
                    rptReport.SetParameterValue("iata", Me.txtIata.Text)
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

