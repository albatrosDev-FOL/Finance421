Imports DB_Component_V2
Imports CrystalDecisions.CrystalReports.Engine
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.IO

Namespace Reports
    Public Class frmRptPaymentsSupport
        Inherits IntegraMenuUserC.ucIntegraBase
        Public Event Desechar(ByVal TagID As Integer)



        Private objDatabase As DataBaseCompV2.clsDbOperation
        Private objParameters As Collection
        Private frmPrim As frmMain
        Private mintThirdID As Integer
        Private mintSupplierID As Integer
        Private mobjThridParty As ThirdParties.clsThirdParties
        Private LocalCoin() As Boolean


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
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents lblThird As System.Windows.Forms.Label
        Friend WithEvents grbPeriod As System.Windows.Forms.GroupBox
        Friend WithEvents lblInitial As System.Windows.Forms.Label
        Friend WithEvents lblFinal As System.Windows.Forms.Label
        Friend WithEvents dtpFinalDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents dtpInitialDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents grpThirdParty As System.Windows.Forms.GroupBox
        Friend WithEvents rdbtnOneSupplier As System.Windows.Forms.RadioButton
        Friend WithEvents rdBtnAllSuplier As System.Windows.Forms.RadioButton
        Friend WithEvents cmdSearchDesde As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtDesdeSupplierName As System.Windows.Forms.TextBox
        Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents cmdAccept As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents chkAllIata As System.Windows.Forms.CheckBox
        Friend WithEvents txtIata As System.Windows.Forms.TextBox
        Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents cboListTravelAgencyBranchs As System.Windows.Forms.ComboBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmRptPaymentsSupport))
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.GroupBox3 = New System.Windows.Forms.GroupBox()
            Me.cboListTravelAgencyBranchs = New System.Windows.Forms.ComboBox()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.cmdAccept = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.GroupBox2 = New System.Windows.Forms.GroupBox()
            Me.txtIata = New System.Windows.Forms.TextBox()
            Me.chkAllIata = New System.Windows.Forms.CheckBox()
            Me.grpThirdParty = New System.Windows.Forms.GroupBox()
            Me.rdbtnOneSupplier = New System.Windows.Forms.RadioButton()
            Me.rdBtnAllSuplier = New System.Windows.Forms.RadioButton()
            Me.cmdSearchDesde = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.txtDesdeSupplierName = New System.Windows.Forms.TextBox()
            Me.grbPeriod = New System.Windows.Forms.GroupBox()
            Me.lblInitial = New IntegraMenuUserC.uscLabel()
            Me.lblFinal = New IntegraMenuUserC.uscLabel()
            Me.dtpFinalDate = New System.Windows.Forms.DateTimePicker()
            Me.dtpInitialDate = New System.Windows.Forms.DateTimePicker()
            Me.lblThird = New IntegraMenuUserC.uscLabel()
            Me.GroupBox3.SuspendLayout()
            Me.GroupBox2.SuspendLayout()
            Me.grpThirdParty.SuspendLayout()
            Me.grbPeriod.SuspendLayout()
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
            'GroupBox1
            '
            Me.GroupBox1.Location = New System.Drawing.Point(8, 58)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(464, 268)
            Me.GroupBox1.TabIndex = 21
            Me.GroupBox1.TabStop = False
            '
            'GroupBox3
            '
            Me.GroupBox3.Controls.Add(Me.cboListTravelAgencyBranchs)
            Me.GroupBox3.Controls.Add(Me.Label1)
            Me.GroupBox3.Location = New System.Drawing.Point(4, 114)
            Me.GroupBox3.Name = "GroupBox3"
            Me.GroupBox3.Size = New System.Drawing.Size(355, 69)
            Me.GroupBox3.TabIndex = 29
            Me.GroupBox3.TabStop = False
            '
            'cboListTravelAgencyBranchs
            '
            Me.cboListTravelAgencyBranchs.Location = New System.Drawing.Point(76, 15)
            Me.cboListTravelAgencyBranchs.Name = "cboListTravelAgencyBranchs"
            Me.cboListTravelAgencyBranchs.Size = New System.Drawing.Size(271, 21)
            Me.cboListTravelAgencyBranchs.TabIndex = 3
            '
            'Label1
            '
            Me.Label1.Location = New System.Drawing.Point(16, 18)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(56, 21)
            Me.Label1.TabIndex = 0
            Me.Label1.Text = "Sucursal"
            '
            'cmdAccept
            '
            Me.cmdAccept.Location = New System.Drawing.Point(270, 289)
            Me.cmdAccept.Name = "cmdAccept"
            Me.cmdAccept.Size = New System.Drawing.Size(80, 22)
            Me.cmdAccept.TabIndex = 9
            Me.cmdAccept.Text = "Aceptar"
            '
            'GroupBox2
            '
            Me.GroupBox2.Controls.Add(Me.txtIata)
            Me.GroupBox2.Controls.Add(Me.chkAllIata)
            Me.GroupBox2.Location = New System.Drawing.Point(274, 189)
            Me.GroupBox2.Name = "GroupBox2"
            Me.GroupBox2.Size = New System.Drawing.Size(85, 89)
            Me.GroupBox2.TabIndex = 28
            Me.GroupBox2.TabStop = False
            Me.GroupBox2.Text = "IATA"
            '
            'txtIata
            '
            Me.txtIata.Enabled = False
            Me.txtIata.Location = New System.Drawing.Point(6, 22)
            Me.txtIata.Name = "txtIata"
            Me.txtIata.Size = New System.Drawing.Size(71, 20)
            Me.txtIata.TabIndex = 9
            '
            'chkAllIata
            '
            Me.chkAllIata.Checked = True
            Me.chkAllIata.CheckState = System.Windows.Forms.CheckState.Checked
            Me.chkAllIata.Location = New System.Drawing.Point(13, 50)
            Me.chkAllIata.Name = "chkAllIata"
            Me.chkAllIata.Size = New System.Drawing.Size(64, 22)
            Me.chkAllIata.TabIndex = 8
            Me.chkAllIata.Text = "Todos"
            '
            'grpThirdParty
            '
            Me.grpThirdParty.Controls.Add(Me.rdbtnOneSupplier)
            Me.grpThirdParty.Controls.Add(Me.rdBtnAllSuplier)
            Me.grpThirdParty.Controls.Add(Me.cmdSearchDesde)
            Me.grpThirdParty.Controls.Add(Me.txtDesdeSupplierName)
            Me.grpThirdParty.Location = New System.Drawing.Point(4, 189)
            Me.grpThirdParty.Name = "grpThirdParty"
            Me.grpThirdParty.Size = New System.Drawing.Size(264, 89)
            Me.grpThirdParty.TabIndex = 26
            Me.grpThirdParty.TabStop = False
            Me.grpThirdParty.Text = "Seleccion Proveedor"
            '
            'rdbtnOneSupplier
            '
            Me.rdbtnOneSupplier.Location = New System.Drawing.Point(97, 22)
            Me.rdbtnOneSupplier.Name = "rdbtnOneSupplier"
            Me.rdbtnOneSupplier.Size = New System.Drawing.Size(134, 22)
            Me.rdbtnOneSupplier.TabIndex = 5
            Me.rdbtnOneSupplier.Text = "Un Proveedor"
            '
            'rdBtnAllSuplier
            '
            Me.rdBtnAllSuplier.Checked = True
            Me.rdBtnAllSuplier.Location = New System.Drawing.Point(19, 22)
            Me.rdBtnAllSuplier.Name = "rdBtnAllSuplier"
            Me.rdBtnAllSuplier.Size = New System.Drawing.Size(72, 22)
            Me.rdBtnAllSuplier.TabIndex = 4
            Me.rdBtnAllSuplier.TabStop = True
            Me.rdBtnAllSuplier.Text = "Todos"
            '
            'cmdSearchDesde
            '
            Me.cmdSearchDesde.Location = New System.Drawing.Point(233, 52)
            Me.cmdSearchDesde.Name = "cmdSearchDesde"
            Me.cmdSearchDesde.Size = New System.Drawing.Size(24, 21)
            Me.cmdSearchDesde.TabIndex = 7
            Me.cmdSearchDesde.Text = "..."
            Me.cmdSearchDesde.Visible = False
            '
            'txtDesdeSupplierName
            '
            Me.txtDesdeSupplierName.Enabled = False
            Me.txtDesdeSupplierName.Location = New System.Drawing.Point(19, 52)
            Me.txtDesdeSupplierName.Name = "txtDesdeSupplierName"
            Me.txtDesdeSupplierName.Size = New System.Drawing.Size(208, 20)
            Me.txtDesdeSupplierName.TabIndex = 6
            Me.txtDesdeSupplierName.Visible = False
            '
            'grbPeriod
            '
            Me.grbPeriod.Controls.Add(Me.lblInitial)
            Me.grbPeriod.Controls.Add(Me.lblFinal)
            Me.grbPeriod.Controls.Add(Me.dtpFinalDate)
            Me.grbPeriod.Controls.Add(Me.dtpInitialDate)
            Me.grbPeriod.Location = New System.Drawing.Point(4, 62)
            Me.grbPeriod.Name = "grbPeriod"
            Me.grbPeriod.Size = New System.Drawing.Size(355, 52)
            Me.grbPeriod.TabIndex = 25
            Me.grbPeriod.TabStop = False
            Me.grbPeriod.Text = "Período de Ventas"
            '
            'lblInitial
            '
            Me.lblInitial.Location = New System.Drawing.Point(16, 28)
            Me.lblInitial.Name = "lblInitial"
            Me.lblInitial.Size = New System.Drawing.Size(50, 21)
            Me.lblInitial.TabIndex = 4
            Me.lblInitial.Text = "Desde"
            '
            'lblFinal
            '
            Me.lblFinal.Location = New System.Drawing.Point(192, 28)
            Me.lblFinal.Name = "lblFinal"
            Me.lblFinal.Size = New System.Drawing.Size(40, 21)
            Me.lblFinal.TabIndex = 3
            Me.lblFinal.Text = "Hasta"
            '
            'dtpFinalDate
            '
            Me.dtpFinalDate.CustomFormat = "dd/MM/yyyy"
            Me.dtpFinalDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpFinalDate.Location = New System.Drawing.Point(238, 22)
            Me.dtpFinalDate.Name = "dtpFinalDate"
            Me.dtpFinalDate.Size = New System.Drawing.Size(109, 20)
            Me.dtpFinalDate.TabIndex = 2
            '
            'dtpInitialDate
            '
            Me.dtpInitialDate.CustomFormat = "dd/MM/yyyy"
            Me.dtpInitialDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpInitialDate.Location = New System.Drawing.Point(72, 22)
            Me.dtpInitialDate.Name = "dtpInitialDate"
            Me.dtpInitialDate.Size = New System.Drawing.Size(112, 20)
            Me.dtpInitialDate.TabIndex = 1
            '
            'lblThird
            '
            Me.lblThird.AutoSize = True
            Me.lblThird.Location = New System.Drawing.Point(187, 156)
            Me.lblThird.Name = "lblThird"
            Me.lblThird.Size = New System.Drawing.Size(0, 13)
            Me.lblThird.TabIndex = 24
            '
            'frmRptPaymentsSupport
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.GroupBox3)
            Me.Controls.Add(Me.GroupBox2)
            Me.Controls.Add(Me.cmdAccept)
            Me.Controls.Add(Me.grpThirdParty)
            Me.Controls.Add(Me.grbPeriod)
            Me.Controls.Add(Me.lblThird)
            Me.Name = "frmRptPaymentsSupport"
            Me.Size = New System.Drawing.Size(363, 327)
            Me.Controls.SetChildIndex(Me.lblThird, 0)
            Me.Controls.SetChildIndex(Me.grbPeriod, 0)
            Me.Controls.SetChildIndex(Me.grpThirdParty, 0)
            Me.Controls.SetChildIndex(Me.cmdAccept, 0)
            Me.Controls.SetChildIndex(Me.GroupBox2, 0)
            Me.Controls.SetChildIndex(Me.GroupBox3, 0)
            Me.GroupBox3.ResumeLayout(False)
            Me.GroupBox2.ResumeLayout(False)
            Me.GroupBox2.PerformLayout()
            Me.grpThirdParty.ResumeLayout(False)
            Me.grpThirdParty.PerformLayout()
            Me.grbPeriod.ResumeLayout(False)
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

#End Region


        Private Sub frmRptPaymentsSupport_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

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

            mLoadTravelAgencyBranches()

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


        Private Sub cmdAccept_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAccept.Click

            Dim dsNational As DataSet
            Dim objDatabase As New DataBaseCompV2.clsDbOperation

            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.SPName = "sp_SoportePago"

            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            objParameters = New Collection

            If Me.rdBtnAllSuplier.Checked Then

                mintSupplierID = 0

            End If

            If Me.chkAllIata.Checked Then

                Me.txtIata.Text = ""

            End If

            AddParameter("@intSucursal", DbType.Int32, _
                Me.cboListTravelAgencyBranchs.SelectedValue, ParameterDirection.Input)
            AddParameter("@datInitialDate", DbType.DateTime, Me.dtpInitialDate.Value, ParameterDirection.Input)
            AddParameter("@datFinalDate", DbType.DateTime, Me.dtpFinalDate.Value, ParameterDirection.Input)
            AddParameter("@intProveedor", DbType.Int32, mintSupplierID, ParameterDirection.Input)
            AddParameter("@strIata", DbType.String, Me.txtIata.Text, ParameterDirection.Input)

            If objDatabase.ExecuteSP(objParameters) Then

                dsNational = objDatabase.Dataset

                Dim rptReport As New Integra_Report.Integra_report.ReportDocument
                Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table


                rptReport.Load( _
                    Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Sales\rptSoportePago.rpt")

                rptReport.SetParameterValue("Agency", gstrtravelAgencyName)
                'rptReport.SetParameterValue("ReportNo", Me.txtReporte.Text)
                tbCurrent = rptReport.Database.Tables(0)
                tbCurrent.SetDataSource(dsNational.Tables(0))

                Dim objfrmReportView As frmReportView
                objfrmReportView = New frmReportView
                ' objfrmReportView.Tittle = me.tittle
                objfrmReportView.Source = rptReport
                objfrmReportView.Show()
                objfrmReportView = Nothing

            Else

                MsgBox("Error al generar el reporte " + objDatabase.ErrorNumber.ToString + _
                       objDatabase.ErrorDescription)

            End If

            objDatabase = Nothing

        End Sub



        Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
            Dim oParam = New SqlClient.SqlParameter

            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)

        End Function

        Private Sub cmdSearchDesde_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSearchDesde.Click
            Dim objFormSearchCustomer As New frmCustomerSearch

            objFormSearchCustomer.ThirdPartyTypeID = 2
            objFormSearchCustomer.LastName = True
            objFormSearchCustomer.SearchName = " Buscar Proveedor"
            objFormSearchCustomer.ShowDialog()

            If objFormSearchCustomer.OK = True Then
                mintSupplierID = objFormSearchCustomer.SupplierID
                Me.txtDesdeSupplierName.Text = objFormSearchCustomer.ThirdPartyName
                Me.txtDesdeSupplierName.Tag = mintSupplierID
            Else
                mintSupplierID = 0
                Me.txtDesdeSupplierName.Text = ""
            End If

            objFormSearchCustomer = Nothing
        End Sub

        Private Sub rdbtnOneSupplier_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdbtnOneSupplier.CheckedChanged
            If rdbtnOneSupplier.Checked = True Then
                rdBtnAllSuplier.Checked = False
                txtDesdeSupplierName.Visible = True
                cmdSearchDesde.Visible = True
            End If
        End Sub

        Private Sub rdBtnAllSuplier_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdBtnAllSuplier.CheckedChanged
            If rdBtnAllSuplier.Checked = True Then
                rdbtnOneSupplier.Checked = False
                txtDesdeSupplierName.Visible = False
                cmdSearchDesde.Visible = False
                Me.txtDesdeSupplierName.Tag = 0
            Else
                rdbtnOneSupplier.Checked = True
                txtDesdeSupplierName.Visible = True
                cmdSearchDesde.Visible = True
                txtDesdeSupplierName.Text = ""
            End If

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
                    ''frmPrim.tlbPrincipal.Buttons.Item(9).Enabled = True

                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()

            End Select

        End Sub

        Private Sub chkAllIata_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAllIata.CheckedChanged

            If Me.chkAllIata.Checked Then
                Me.txtIata.Enabled = False
                Me.txtIata.Text = ""
            Else
                Me.txtIata.Enabled = True
                Me.txtIata.Focus()
            End If

        End Sub

    End Class

End Namespace
