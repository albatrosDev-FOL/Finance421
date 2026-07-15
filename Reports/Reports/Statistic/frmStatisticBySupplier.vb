Imports CrystalDecisions.CrystalReports.Engine
Imports DB_Component_V2
Imports System.Windows.Forms
Imports BackOffice.Backoffice

Namespace Reports
    Public Class FrmStatisticBySupplier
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
        Friend WithEvents CmdAceptar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents optUSD As System.Windows.Forms.RadioButton
        Friend WithEvents optCOP As System.Windows.Forms.RadioButton
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents chkAllSupplier As System.Windows.Forms.CheckBox
        Friend WithEvents txtSupplier As System.Windows.Forms.TextBox
        Friend WithEvents btnFindSupplier As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents lblSupplier As System.Windows.Forms.Label
        Friend WithEvents Label3 As System.Windows.Forms.Label
        Friend WithEvents frmOffices As System.Windows.Forms.GroupBox
        Friend WithEvents chkAllSuc As System.Windows.Forms.CheckBox
        Friend WithEvents cboTravelAgencyBranchs As System.Windows.Forms.ComboBox
        Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
        Friend WithEvents nudYear As System.Windows.Forms.NumericUpDown
        Friend WithEvents Label1 As System.Windows.Forms.Label
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmStatisticBySupplier))
            Me.CmdAceptar = New IntegraMenuUserC.uscIntegraBoton(true)
            Me.GroupBox2 = New System.Windows.Forms.GroupBox()
            Me.optUSD = New System.Windows.Forms.RadioButton()
            Me.optCOP = New System.Windows.Forms.RadioButton()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.chkAllSupplier = New System.Windows.Forms.CheckBox()
            Me.txtSupplier = New System.Windows.Forms.TextBox()
            Me.btnFindSupplier = New IntegraMenuUserC.uscIntegraBoton(true)
            Me.lblSupplier = New IntegraMenuUserC.uscLabel()
            Me.Label3 = New IntegraMenuUserC.uscLabel()
            Me.frmOffices = New System.Windows.Forms.GroupBox()
            Me.chkAllSuc = New System.Windows.Forms.CheckBox()
            Me.cboTravelAgencyBranchs = New System.Windows.Forms.ComboBox()
            Me.GroupBox3 = New System.Windows.Forms.GroupBox()
            Me.nudYear = New System.Windows.Forms.NumericUpDown()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.GroupBox2.SuspendLayout()
            Me.GroupBox1.SuspendLayout()
            Me.frmOffices.SuspendLayout()
            Me.GroupBox3.SuspendLayout()
            CType(Me.nudYear, System.ComponentModel.ISupportInitialize).BeginInit()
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
            'CmdAceptar
            '
            Me.CmdAceptar.Location = New System.Drawing.Point(318, 272)
            Me.CmdAceptar.Name = "CmdAceptar"
            Me.CmdAceptar.Size = New System.Drawing.Size(75, 23)
            Me.CmdAceptar.TabIndex = 13
            Me.CmdAceptar.Text = "Aceptar"
            '
            'GroupBox2
            '
            Me.GroupBox2.Controls.Add(Me.optUSD)
            Me.GroupBox2.Controls.Add(Me.optCOP)
            Me.GroupBox2.Location = New System.Drawing.Point(184, 197)
            Me.GroupBox2.Name = "GroupBox2"
            Me.GroupBox2.Size = New System.Drawing.Size(209, 56)
            Me.GroupBox2.TabIndex = 27
            Me.GroupBox2.TabStop = False
            Me.GroupBox2.Text = "Moneda"
            '
            'optUSD
            '
            Me.optUSD.Location = New System.Drawing.Point(117, 24)
            Me.optUSD.Name = "optUSD"
            Me.optUSD.Size = New System.Drawing.Size(72, 24)
            Me.optUSD.TabIndex = 1
            Me.optUSD.Text = "Dólares"
            '
            'optCOP
            '
            Me.optCOP.Checked = True
            Me.optCOP.Location = New System.Drawing.Point(32, 24)
            Me.optCOP.Name = "optCOP"
            Me.optCOP.Size = New System.Drawing.Size(72, 24)
            Me.optCOP.TabIndex = 0
            Me.optCOP.TabStop = True
            Me.optCOP.Text = "Pesos"
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.chkAllSupplier)
            Me.GroupBox1.Controls.Add(Me.txtSupplier)
            Me.GroupBox1.Controls.Add(Me.btnFindSupplier)
            Me.GroupBox1.Controls.Add(Me.lblSupplier)
            Me.GroupBox1.Controls.Add(Me.Label3)
            Me.GroupBox1.Location = New System.Drawing.Point(6, 68)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(387, 73)
            Me.GroupBox1.TabIndex = 25
            Me.GroupBox1.TabStop = False
            Me.GroupBox1.Text = "Selección Proveedor"
            '
            'chkAllSupplier
            '
            Me.chkAllSupplier.Location = New System.Drawing.Point(320, 25)
            Me.chkAllSupplier.Name = "chkAllSupplier"
            Me.chkAllSupplier.Size = New System.Drawing.Size(61, 24)
            Me.chkAllSupplier.TabIndex = 16
            Me.chkAllSupplier.Text = "Todos"
            '
            'txtSupplier
            '
            Me.txtSupplier.Location = New System.Drawing.Point(77, 27)
            Me.txtSupplier.Name = "txtSupplier"
            Me.txtSupplier.Size = New System.Drawing.Size(204, 20)
            Me.txtSupplier.TabIndex = 11
            '
            'btnFindSupplier
            '
            Me.btnFindSupplier.Location = New System.Drawing.Point(287, 27)
            Me.btnFindSupplier.Name = "btnFindSupplier"
            Me.btnFindSupplier.Size = New System.Drawing.Size(22, 20)
            Me.btnFindSupplier.TabIndex = 12
            Me.btnFindSupplier.Text = "..."
            '
            'lblSupplier
            '
            Me.lblSupplier.Location = New System.Drawing.Point(24, 50)
            Me.lblSupplier.Name = "lblSupplier"
            Me.lblSupplier.Size = New System.Drawing.Size(346, 16)
            Me.lblSupplier.TabIndex = 12
            '
            'Label3
            '
            Me.Label3.Location = New System.Drawing.Point(24, 27)
            Me.Label3.Name = "Label3"
            Me.Label3.Size = New System.Drawing.Size(47, 16)
            Me.Label3.TabIndex = 17
            Me.Label3.Text = "Código"
            '
            'frmOffices
            '
            Me.frmOffices.Controls.Add(Me.chkAllSuc)
            Me.frmOffices.Controls.Add(Me.cboTravelAgencyBranchs)
            Me.frmOffices.Location = New System.Drawing.Point(6, 143)
            Me.frmOffices.Name = "frmOffices"
            Me.frmOffices.Size = New System.Drawing.Size(387, 53)
            Me.frmOffices.TabIndex = 26
            Me.frmOffices.TabStop = False
            Me.frmOffices.Text = "Sucursales"
            '
            'chkAllSuc
            '
            Me.chkAllSuc.Location = New System.Drawing.Point(320, 19)
            Me.chkAllSuc.Name = "chkAllSuc"
            Me.chkAllSuc.Size = New System.Drawing.Size(61, 24)
            Me.chkAllSuc.TabIndex = 13
            Me.chkAllSuc.Text = "Todas"
            '
            'cboTravelAgencyBranchs
            '
            Me.cboTravelAgencyBranchs.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.cboTravelAgencyBranchs.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboTravelAgencyBranchs.Enabled = False
            Me.cboTravelAgencyBranchs.Location = New System.Drawing.Point(27, 21)
            Me.cboTravelAgencyBranchs.Name = "cboTravelAgencyBranchs"
            Me.cboTravelAgencyBranchs.Size = New System.Drawing.Size(282, 21)
            Me.cboTravelAgencyBranchs.TabIndex = 11
            '
            'GroupBox3
            '
            Me.GroupBox3.Controls.Add(Me.nudYear)
            Me.GroupBox3.Controls.Add(Me.Label1)
            Me.GroupBox3.Location = New System.Drawing.Point(6, 197)
            Me.GroupBox3.Name = "GroupBox3"
            Me.GroupBox3.Size = New System.Drawing.Size(172, 56)
            Me.GroupBox3.TabIndex = 28
            Me.GroupBox3.TabStop = False
            Me.GroupBox3.Text = "Periodo"
            '
            'nudYear
            '
            Me.nudYear.Location = New System.Drawing.Point(67, 24)
            Me.nudYear.Maximum = New Decimal(New Integer() {2100, 0, 0, 0})
            Me.nudYear.Minimum = New Decimal(New Integer() {1990, 0, 0, 0})
            Me.nudYear.Name = "nudYear"
            Me.nudYear.Size = New System.Drawing.Size(61, 20)
            Me.nudYear.TabIndex = 24
            Me.nudYear.Value = New Decimal(New Integer() {2100, 0, 0, 0})
            '
            'Label1
            '
            Me.Label1.Location = New System.Drawing.Point(24, 26)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(37, 24)
            Me.Label1.TabIndex = 0
            Me.Label1.Text = "Año"
            '
            'FrmStatisticBySupplier
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.GroupBox3)
            Me.Controls.Add(Me.GroupBox2)
            Me.Controls.Add(Me.GroupBox1)
            Me.Controls.Add(Me.frmOffices)
            Me.Controls.Add(Me.CmdAceptar)
            Me.Name = "FrmStatisticBySupplier"
            Me.Size = New System.Drawing.Size(396, 307)
            Me.Controls.SetChildIndex(Me.CmdAceptar, 0)
            Me.Controls.SetChildIndex(Me.frmOffices, 0)
            Me.Controls.SetChildIndex(Me.GroupBox1, 0)
            Me.Controls.SetChildIndex(Me.GroupBox2, 0)
            Me.Controls.SetChildIndex(Me.GroupBox3, 0)
            Me.GroupBox2.ResumeLayout(False)
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            Me.frmOffices.ResumeLayout(False)
            Me.GroupBox3.ResumeLayout(False)
            CType(Me.nudYear, System.ComponentModel.ISupportInitialize).EndInit()
            Me.ResumeLayout(False)

        End Sub

#End Region
#Region "Variable"
        Private mintSupplierID As Integer
        Private mintTravelAgencyBranches
        Private objParameters As Collection
#End Region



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



        Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
            Dim oParam = New SqlClient.SqlParameter

            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)
        End Function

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

        Private Sub CmdAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdAceptar.Click

            Dim vInitialDate As Date
            Dim vFinalDate As Date
            vInitialDate = New Date(Me.nudYear.Value, 1, 1)
            vFinalDate = New Date(Me.nudYear.Value, 12, 31)

            Dim vSupplierId As Integer = Me.lblSupplier.Tag
            If chkAllSupplier.Checked Then
                vSupplierId = 0
            Else
                If vSupplierId = 0 Then
                    MessageBox.Show("Debe seleccionar una aerolínea", "Seleccione Aerolínea", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If
            End If


            Dim vBranchId As Integer
            If Me.chkAllSuc.Checked Then
                vBranchId = 0
            Else
                vBranchId = Me.cboTravelAgencyBranchs.SelectedValue
            End If

            Me.Cursor = System.Windows.Forms.Cursors.WaitCursor
            Try
                Dim objDatabase As New DataBaseCompV2.clsDbOperation

                objDatabase.SPName = "sp_ReadInvoiceDetail"

                Dim strNomInforme As String
                strNomInforme = "\Reports\Statistics\Rpt_StatisticBySuppler_Classes.rpt"

                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
                objParameters = New Collection

                AddParameter("@InitialDate", DbType.DateTime, vInitialDate, ParameterDirection.Input)
                AddParameter("@FinalDate", DbType.DateTime, vFinalDate, ParameterDirection.Input)
                AddParameter("@supThirdPartyId", DbType.Int32, vSupplierId, ParameterDirection.Input)
                AddParameter("@TravelAgencyBranchId", DbType.Int32, vBranchId, ParameterDirection.Input)
                AddParameter("@ShowFullItineraryDetail", DbType.Boolean, True, ParameterDirection.Input)
                AddParameter("@ShowAerealSales", DbType.Boolean, True, ParameterDirection.Input)


                If objDatabase.ExecuteSP(objParameters) Then

                    Dim dsDetailSales As DataSet
                    dsDetailSales = objDatabase.Dataset

                    Dim rptReport As New Integra_Report.Integra_report.ReportDocument
                    Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table

                    rptReport.Load(Application.StartupPath & strNomInforme)
                    rptReport.SetParameterValue("InitialDate", vInitialDate)
                    rptReport.SetParameterValue("FinalDate", vFinalDate)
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
                    MsgBox("Error al generar el reporte " & _
                            objDatabase.ErrorNumber.ToString & _
                            objDatabase.ErrorDescription)
                End If
            Catch ex As Exception
                MsgBox("Error al generar reporte " & ex.Message, MsgBoxStyle.Critical)
            End Try
            Me.Cursor = System.Windows.Forms.Cursors.Default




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


        Private Sub chkAllSupplier_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAllSupplier.CheckedChanged
            Me.btnFindSupplier.Enabled = Not Me.chkAllSupplier.Checked
            Me.txtSupplier.Enabled = Not Me.chkAllSupplier.Checked
        End Sub


        Private Sub chkAllSuc_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAllSuc.CheckedChanged
            Me.cboTravelAgencyBranchs.Enabled = Not Me.chkAllSuc.Checked
        End Sub

        Private Sub FrmStatisticBySupplier_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

            ListBranches()

            Me.nudYear.Value = Year(Now())
            Me.chkAllSuc.Checked = True
            Me.chkAllSupplier.Checked = True

        End Sub

        Private Sub ListBranches()
            Dim objBranch As New TravelAgencies.clsTravelAgencyBranches
            Dim dsBranch As New DataSet
            Try
                objBranch.UdlFileName = gstrBackOfficeUDLName
                objBranch.CityIataCode = ""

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
    End Class
End Namespace

