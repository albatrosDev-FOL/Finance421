Imports CrystalDecisions.CrystalReports.Engine
Imports DB_Component_V2
Imports System.Windows.Forms
Imports BackOffice.Backoffice

Namespace Reports
    Public Class frmStatisticSalesByClientAnnual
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
        Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
        Friend WithEvents optUSD As System.Windows.Forms.RadioButton
        Friend WithEvents optCOP As System.Windows.Forms.RadioButton
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents nudYear As System.Windows.Forms.NumericUpDown
        Friend WithEvents Label5 As System.Windows.Forms.Label
        Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents LblBranches As System.Windows.Forms.Label
        Friend WithEvents CmbTravelAgyBranches As System.Windows.Forms.ComboBox
        Friend WithEvents chkAllBranch As System.Windows.Forms.CheckBox
        Friend WithEvents BttnAceptar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents grpBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents rdbtnOneCustomer As System.Windows.Forms.RadioButton
        Friend WithEvents rdbtnAllCustomer As System.Windows.Forms.RadioButton
        Friend WithEvents lblCustomer As System.Windows.Forms.Label
        Friend WithEvents txtCustomer As System.Windows.Forms.TextBox
        Friend WithEvents btnFindCustomer As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents lblNameCustomer As System.Windows.Forms.Label
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmStatisticSalesByClientAnnual))
            Me.GroupBox3 = New System.Windows.Forms.GroupBox()
            Me.optUSD = New System.Windows.Forms.RadioButton()
            Me.optCOP = New System.Windows.Forms.RadioButton()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.nudYear = New System.Windows.Forms.NumericUpDown()
            Me.Label5 = New IntegraMenuUserC.uscLabel()
            Me.GroupBox2 = New System.Windows.Forms.GroupBox()
            Me.CmbTravelAgyBranches = New System.Windows.Forms.ComboBox()
            Me.chkAllBranch = New System.Windows.Forms.CheckBox()
            Me.LblBranches = New IntegraMenuUserC.uscLabel()
            Me.BttnAceptar = New IntegraMenuUserC.uscIntegraBoton()
            Me.grpBox2 = New System.Windows.Forms.GroupBox()
            Me.rdbtnOneCustomer = New System.Windows.Forms.RadioButton()
            Me.rdbtnAllCustomer = New System.Windows.Forms.RadioButton()
            Me.lblCustomer = New IntegraMenuUserC.uscLabel()
            Me.txtCustomer = New System.Windows.Forms.TextBox()
            Me.btnFindCustomer = New IntegraMenuUserC.uscIntegraBoton()
            Me.lblNameCustomer = New IntegraMenuUserC.uscLabel()
            Me.GroupBox3.SuspendLayout()
            Me.GroupBox1.SuspendLayout()
            CType(Me.nudYear, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.GroupBox2.SuspendLayout()
            Me.grpBox2.SuspendLayout()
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
            'GroupBox3
            '
            Me.GroupBox3.Controls.Add(Me.optUSD)
            Me.GroupBox3.Controls.Add(Me.optCOP)
            Me.GroupBox3.Location = New System.Drawing.Point(267, 342)
            Me.GroupBox3.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.GroupBox3.Name = "GroupBox3"
            Me.GroupBox3.Padding = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.GroupBox3.Size = New System.Drawing.Size(301, 72)
            Me.GroupBox3.TabIndex = 26
            Me.GroupBox3.TabStop = False
            Me.GroupBox3.Text = "Moneda"
            '
            'optUSD
            '
            Me.optUSD.Location = New System.Drawing.Point(155, 25)
            Me.optUSD.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.optUSD.Name = "optUSD"
            Me.optUSD.Size = New System.Drawing.Size(92, 29)
            Me.optUSD.TabIndex = 1
            Me.optUSD.Text = "Dólares"
            '
            'optCOP
            '
            Me.optCOP.Checked = True
            Me.optCOP.Location = New System.Drawing.Point(23, 25)
            Me.optCOP.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.optCOP.Name = "optCOP"
            Me.optCOP.Size = New System.Drawing.Size(89, 29)
            Me.optCOP.TabIndex = 0
            Me.optCOP.TabStop = True
            Me.optCOP.Text = "Pesos"
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.nudYear)
            Me.GroupBox1.Controls.Add(Me.Label5)
            Me.GroupBox1.Location = New System.Drawing.Point(29, 342)
            Me.GroupBox1.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Padding = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.GroupBox1.Size = New System.Drawing.Size(230, 72)
            Me.GroupBox1.TabIndex = 25
            Me.GroupBox1.TabStop = False
            Me.GroupBox1.Text = "Periodo"
            '
            'nudYear
            '
            Me.nudYear.Location = New System.Drawing.Point(96, 29)
            Me.nudYear.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.nudYear.Maximum = New Decimal(New Integer() {2100, 0, 0, 0})
            Me.nudYear.Minimum = New Decimal(New Integer() {1990, 0, 0, 0})
            Me.nudYear.Name = "nudYear"
            Me.nudYear.Size = New System.Drawing.Size(80, 23)
            Me.nudYear.TabIndex = 7
            Me.nudYear.Value = New Decimal(New Integer() {1990, 0, 0, 0})
            '
            'Label5
            '
            Me.Label5.Location = New System.Drawing.Point(21, 29)
            Me.Label5.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label5.Name = "Label5"
            Me.Label5.Size = New System.Drawing.Size(43, 20)
            Me.Label5.TabIndex = 6
            Me.Label5.Text = "Año :"
            '
            'GroupBox2
            '
            Me.GroupBox2.Controls.Add(Me.CmbTravelAgyBranches)
            Me.GroupBox2.Controls.Add(Me.chkAllBranch)
            Me.GroupBox2.Location = New System.Drawing.Point(29, 109)
            Me.GroupBox2.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.GroupBox2.Name = "GroupBox2"
            Me.GroupBox2.Padding = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.GroupBox2.Size = New System.Drawing.Size(539, 92)
            Me.GroupBox2.TabIndex = 24
            Me.GroupBox2.TabStop = False
            Me.GroupBox2.Text = "Sucursal"
            '
            'CmbTravelAgyBranches
            '
            Me.CmbTravelAgyBranches.Enabled = False
            Me.CmbTravelAgyBranches.ItemHeight = 17
            Me.CmbTravelAgyBranches.Location = New System.Drawing.Point(8, 41)
            Me.CmbTravelAgyBranches.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.CmbTravelAgyBranches.Name = "CmbTravelAgyBranches"
            Me.CmbTravelAgyBranches.Size = New System.Drawing.Size(276, 25)
            Me.CmbTravelAgyBranches.TabIndex = 11
            '
            'chkAllBranch
            '
            Me.chkAllBranch.Checked = True
            Me.chkAllBranch.CheckState = System.Windows.Forms.CheckState.Checked
            Me.chkAllBranch.Location = New System.Drawing.Point(329, 24)
            Me.chkAllBranch.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.chkAllBranch.Name = "chkAllBranch"
            Me.chkAllBranch.Size = New System.Drawing.Size(167, 59)
            Me.chkAllBranch.TabIndex = 12
            Me.chkAllBranch.Text = "Todas las sucursales"
            '
            'LblBranches
            '
            Me.LblBranches.Location = New System.Drawing.Point(16, 48)
            Me.LblBranches.Name = "LblBranches"
            Me.LblBranches.Size = New System.Drawing.Size(103, 16)
            Me.LblBranches.TabIndex = 10
            Me.LblBranches.Text = "Sucursal :"
            '
            'BttnAceptar
            '
            Me.BttnAceptar.Location = New System.Drawing.Point(468, 437)
            Me.BttnAceptar.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.BttnAceptar.Name = "BttnAceptar"
            Me.BttnAceptar.Size = New System.Drawing.Size(100, 27)
            Me.BttnAceptar.TabIndex = 22
            Me.BttnAceptar.Text = "Aceptar"
            '
            'grpBox2
            '
            Me.grpBox2.Controls.Add(Me.rdbtnOneCustomer)
            Me.grpBox2.Controls.Add(Me.rdbtnAllCustomer)
            Me.grpBox2.Controls.Add(Me.lblCustomer)
            Me.grpBox2.Controls.Add(Me.txtCustomer)
            Me.grpBox2.Controls.Add(Me.btnFindCustomer)
            Me.grpBox2.Controls.Add(Me.lblNameCustomer)
            Me.grpBox2.Location = New System.Drawing.Point(29, 218)
            Me.grpBox2.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.grpBox2.Name = "grpBox2"
            Me.grpBox2.Padding = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.grpBox2.Size = New System.Drawing.Size(539, 116)
            Me.grpBox2.TabIndex = 27
            Me.grpBox2.TabStop = False
            Me.grpBox2.Text = "Selección Cliente"
            '
            'rdbtnOneCustomer
            '
            Me.rdbtnOneCustomer.Location = New System.Drawing.Point(245, 29)
            Me.rdbtnOneCustomer.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.rdbtnOneCustomer.Name = "rdbtnOneCustomer"
            Me.rdbtnOneCustomer.Size = New System.Drawing.Size(149, 20)
            Me.rdbtnOneCustomer.TabIndex = 5
            Me.rdbtnOneCustomer.Text = "Un cliente"
            '
            'rdbtnAllCustomer
            '
            Me.rdbtnAllCustomer.Checked = True
            Me.rdbtnAllCustomer.Location = New System.Drawing.Point(25, 29)
            Me.rdbtnAllCustomer.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.rdbtnAllCustomer.Name = "rdbtnAllCustomer"
            Me.rdbtnAllCustomer.Size = New System.Drawing.Size(193, 20)
            Me.rdbtnAllCustomer.TabIndex = 4
            Me.rdbtnAllCustomer.TabStop = True
            Me.rdbtnAllCustomer.Text = "Todos los Clientes"
            '
            'lblCustomer
            '
            Me.lblCustomer.Location = New System.Drawing.Point(21, 59)
            Me.lblCustomer.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblCustomer.Name = "lblCustomer"
            Me.lblCustomer.Size = New System.Drawing.Size(64, 20)
            Me.lblCustomer.TabIndex = 12
            Me.lblCustomer.Text = "Cliente :"
            Me.lblCustomer.Visible = False
            '
            'txtCustomer
            '
            Me.txtCustomer.Location = New System.Drawing.Point(85, 59)
            Me.txtCustomer.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.txtCustomer.Name = "txtCustomer"
            Me.txtCustomer.Size = New System.Drawing.Size(333, 23)
            Me.txtCustomer.TabIndex = 6
            Me.txtCustomer.Visible = False
            '
            'btnFindCustomer
            '
            Me.btnFindCustomer.Location = New System.Drawing.Point(428, 59)
            Me.btnFindCustomer.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.btnFindCustomer.Name = "btnFindCustomer"
            Me.btnFindCustomer.Size = New System.Drawing.Size(29, 25)
            Me.btnFindCustomer.TabIndex = 7
            Me.btnFindCustomer.Text = "..."
            Me.btnFindCustomer.Visible = False
            '
            'lblNameCustomer
            '
            Me.lblNameCustomer.Location = New System.Drawing.Point(21, 89)
            Me.lblNameCustomer.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblNameCustomer.Name = "lblNameCustomer"
            Me.lblNameCustomer.Size = New System.Drawing.Size(449, 20)
            Me.lblNameCustomer.TabIndex = 15
            Me.lblNameCustomer.Visible = False
            '
            'frmStatisticSalesByClientAnnual
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 17.0!)
            Me.Controls.Add(Me.grpBox2)
            Me.Controls.Add(Me.GroupBox3)
            Me.Controls.Add(Me.GroupBox1)
            Me.Controls.Add(Me.GroupBox2)
            Me.Controls.Add(Me.BttnAceptar)
            Me.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.Name = "frmStatisticSalesByClientAnnual"
            Me.Size = New System.Drawing.Size(585, 468)
            Me.Controls.SetChildIndex(Me.BttnAceptar, 0)
            Me.Controls.SetChildIndex(Me.GroupBox2, 0)
            Me.Controls.SetChildIndex(Me.GroupBox1, 0)
            Me.Controls.SetChildIndex(Me.GroupBox3, 0)
            Me.Controls.SetChildIndex(Me.grpBox2, 0)
            Me.GroupBox3.ResumeLayout(False)
            Me.GroupBox1.ResumeLayout(False)
            CType(Me.nudYear, System.ComponentModel.ISupportInitialize).EndInit()
            Me.GroupBox2.ResumeLayout(False)
            Me.grpBox2.ResumeLayout(False)
            Me.grpBox2.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

#End Region

#Region "Variable"
        Private mintCustomerID As Integer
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


        Private Sub mListTravelAgencyBranches()
            Dim objTravelAgencyBranches As New TravelAgencies.clsTravelAgencyBranches
            Dim dsTravelAgencyBranches As DataSet
            Dim intIndex As Integer

            Try
                objTravelAgencyBranches.UdlFileName = gstrBackOfficeUDLName
                objTravelAgencyBranches.AgencyID = gintTravelAgencyID
                objTravelAgencyBranches.Name = "%"

                dsTravelAgencyBranches = objTravelAgencyBranches.List


                Me.CmbTravelAgyBranches.DataSource = Nothing
                Me.CmbTravelAgyBranches.Items.Clear()

                Me.CmbTravelAgyBranches.DataSource = dsTravelAgencyBranches.Tables(0)
                Me.CmbTravelAgyBranches.DisplayMember = "Name"
                Me.CmbTravelAgyBranches.ValueMember = "ID"

            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                objTravelAgencyBranches = Nothing
                dsTravelAgencyBranches = Nothing
            End Try

        End Sub




        Private Sub BttnAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BttnAceptar.Click



            Dim vInitialDate As DateTime
            Dim vFinalDate As DateTime
            vInitialDate = New System.DateTime(Me.nudYear.Value, 1, 1)
            vFinalDate = New System.DateTime(Me.nudYear.Value, 12, 31)
            Dim vBranchId As Integer
            Dim IdCustomer As Integer
            If Me.chkAllBranch.Checked Then
                vBranchId = 0
            Else
                vBranchId = Me.CmbTravelAgyBranches.SelectedValue
            End If

            If rdbtnAllCustomer.Checked = True Then
                IdCustomer = 0
            Else
                IdCustomer = lblCustomer.Tag
            End If
            Me.Cursor = System.Windows.Forms.Cursors.WaitCursor
            Try
                Dim objDatabase As New DataBaseCompV2.clsDbOperation

                objDatabase.SPName = "sp_ReadInvoiceDetail"

                Dim strNomInforme As String
                strNomInforme = "\Reports\Statistics\rptStatisticSalesByClientAnnual.rpt"

                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
                objParameters = New Collection

                AddParameter("@InitialDate", DbType.DateTime, vInitialDate, ParameterDirection.Input)
                AddParameter("@FinalDate", DbType.DateTime, vFinalDate, ParameterDirection.Input)
                AddParameter("@TravelAgencyBranchId", DbType.Int32, vBranchId, ParameterDirection.Input)
                AddParameter("@cusThirdPartyId", DbType.Int32, IdCustomer, ParameterDirection.Input)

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
                    objfrmReportView.Tittle = Me.Tittle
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

       


        Private Sub FrmStatisticBySupplierRuta_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load

            Call mListTravelAgencyBranches()
            Me.nudYear.Value = Now().Year
        End Sub



        Private Sub chkAllBranch_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkAllBranch.CheckedChanged
            Me.CmbTravelAgyBranches.Enabled = Not Me.chkAllBranch.Checked
        End Sub

        Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
            Dim oParam = New SqlClient.SqlParameter

            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)

        End Function

        Private Sub rdbtnAllCustomer_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdbtnAllCustomer.CheckedChanged
            lblCustomer.Visible = False
            txtCustomer.Visible = False
            btnFindCustomer.Visible = False
            lblNameCustomer.Visible = False

        End Sub

        Private Sub rdbtnOneCustomer_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdbtnOneCustomer.CheckedChanged
            lblCustomer.Visible = True
            txtCustomer.Visible = True
            btnFindCustomer.Visible = True
            lblNameCustomer.Visible = True
        End Sub



        Private Sub btnFindCustomer_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFindCustomer.Click
            Dim objCustomer As New Customer.clsCustomer
            Dim ofrmSearch As New frmCustomerSearch
            ofrmSearch.ThirdPartyTypeID = 1
            ofrmSearch.ShowDialog()
            If ofrmSearch.OK Then
                objCustomer = ofrmSearch.Customer
                lblCustomer.Tag = objCustomer.ThirdParty.ID
                txtCustomer.Text = objCustomer.ThirdParty.DocumentNumber
                lblNameCustomer.Text = IIf(objCustomer.TipoDocumento <> 4, Trim(objCustomer.ThirdParty.FirstName) + " " + Trim(objCustomer.ThirdParty.LastName), Trim(objCustomer.ThirdParty.FirstName))
            End If
            ofrmSearch = Nothing
        End Sub
    End Class
End Namespace

