Imports CrystalDecisions.CrystalReports.Engine
Imports DB_Component_V2
Imports System.Windows.Forms
Imports BackOffice.Backoffice

Namespace Reports
    Public Class FrmStatisticBySupplierRuta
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
        Friend WithEvents BttnAceptar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents LblBranches As System.Windows.Forms.Label
        Friend WithEvents CmbTravelAgyBranches As System.Windows.Forms.ComboBox
        Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents Label5 As System.Windows.Forms.Label
        Friend WithEvents nudYear As System.Windows.Forms.NumericUpDown
        Friend WithEvents chkAllBranch As System.Windows.Forms.CheckBox
        Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
        Friend WithEvents optCOP As System.Windows.Forms.RadioButton
        Friend WithEvents optUSD As System.Windows.Forms.RadioButton
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmStatisticBySupplierRuta))
            Me.BttnAceptar = New IntegraMenuUserC.uscIntegraBoton()
            Me.LblBranches = New IntegraMenuUserC.uscLabel()
            Me.CmbTravelAgyBranches = New System.Windows.Forms.ComboBox()
            Me.chkAllBranch = New System.Windows.Forms.CheckBox()
            Me.GroupBox2 = New System.Windows.Forms.GroupBox()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.nudYear = New System.Windows.Forms.NumericUpDown()
            Me.Label5 = New IntegraMenuUserC.uscLabel()
            Me.GroupBox3 = New System.Windows.Forms.GroupBox()
            Me.optUSD = New System.Windows.Forms.RadioButton()
            Me.optCOP = New System.Windows.Forms.RadioButton()
            Me.GroupBox2.SuspendLayout()
            Me.GroupBox1.SuspendLayout()
            CType(Me.nudYear, System.ComponentModel.ISupportInitialize).BeginInit()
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
            'BttnAceptar
            '
            Me.BttnAceptar.Location = New System.Drawing.Point(510, 249)
            Me.BttnAceptar.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.BttnAceptar.Name = "BttnAceptar"
            Me.BttnAceptar.Size = New System.Drawing.Size(100, 27)
            Me.BttnAceptar.TabIndex = 17
            Me.BttnAceptar.Text = "Aceptar"
            '
            'LblBranches
            '
            Me.LblBranches.Location = New System.Drawing.Point(0, 0)
            Me.LblBranches.Name = "LblBranches"
            Me.LblBranches.Size = New System.Drawing.Size(100, 23)
            Me.LblBranches.TabIndex = 0
            '
            'CmbTravelAgyBranches
            '
            Me.CmbTravelAgyBranches.Enabled = False
            Me.CmbTravelAgyBranches.ItemHeight = 17
            Me.CmbTravelAgyBranches.Location = New System.Drawing.Point(25, 25)
            Me.CmbTravelAgyBranches.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.CmbTravelAgyBranches.Name = "CmbTravelAgyBranches"
            Me.CmbTravelAgyBranches.Size = New System.Drawing.Size(368, 25)
            Me.CmbTravelAgyBranches.TabIndex = 11
            '
            'chkAllBranch
            '
            Me.chkAllBranch.Checked = True
            Me.chkAllBranch.CheckState = System.Windows.Forms.CheckState.Checked
            Me.chkAllBranch.Location = New System.Drawing.Point(403, 25)
            Me.chkAllBranch.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.chkAllBranch.Name = "chkAllBranch"
            Me.chkAllBranch.Size = New System.Drawing.Size(184, 29)
            Me.chkAllBranch.TabIndex = 12
            Me.chkAllBranch.Text = "Todas las sucursales"
            '
            'GroupBox2
            '
            Me.GroupBox2.Controls.Add(Me.CmbTravelAgyBranches)
            Me.GroupBox2.Controls.Add(Me.chkAllBranch)
            Me.GroupBox2.Location = New System.Drawing.Point(4, 85)
            Me.GroupBox2.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.GroupBox2.Name = "GroupBox2"
            Me.GroupBox2.Padding = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.GroupBox2.Size = New System.Drawing.Size(606, 73)
            Me.GroupBox2.TabIndex = 19
            Me.GroupBox2.TabStop = False
            Me.GroupBox2.Text = "Sucursal"
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.nudYear)
            Me.GroupBox1.Controls.Add(Me.Label5)
            Me.GroupBox1.Location = New System.Drawing.Point(4, 160)
            Me.GroupBox1.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Padding = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.GroupBox1.Size = New System.Drawing.Size(229, 68)
            Me.GroupBox1.TabIndex = 20
            Me.GroupBox1.TabStop = False
            Me.GroupBox1.Text = "Periodo"
            '
            'nudYear
            '
            Me.nudYear.Location = New System.Drawing.Point(84, 29)
            Me.nudYear.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.nudYear.Maximum = New Decimal(New Integer() {2100, 0, 0, 0})
            Me.nudYear.Minimum = New Decimal(New Integer() {1990, 0, 0, 0})
            Me.nudYear.Name = "nudYear"
            Me.nudYear.Size = New System.Drawing.Size(79, 23)
            Me.nudYear.TabIndex = 7
            Me.nudYear.Value = New Decimal(New Integer() {1990, 0, 0, 0})
            '
            'Label5
            '
            Me.Label5.Location = New System.Drawing.Point(33, 31)
            Me.Label5.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label5.Name = "Label5"
            Me.Label5.Size = New System.Drawing.Size(43, 20)
            Me.Label5.TabIndex = 6
            Me.Label5.Text = "Año :"
            '
            'GroupBox3
            '
            Me.GroupBox3.Controls.Add(Me.optUSD)
            Me.GroupBox3.Controls.Add(Me.optCOP)
            Me.GroupBox3.Location = New System.Drawing.Point(241, 160)
            Me.GroupBox3.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.GroupBox3.Name = "GroupBox3"
            Me.GroupBox3.Padding = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.GroupBox3.Size = New System.Drawing.Size(369, 68)
            Me.GroupBox3.TabIndex = 21
            Me.GroupBox3.TabStop = False
            Me.GroupBox3.Text = "Moneda"
            '
            'optUSD
            '
            Me.optUSD.Location = New System.Drawing.Point(195, 24)
            Me.optUSD.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.optUSD.Name = "optUSD"
            Me.optUSD.Size = New System.Drawing.Size(95, 29)
            Me.optUSD.TabIndex = 1
            Me.optUSD.Text = "Dólares"
            '
            'optCOP
            '
            Me.optCOP.Checked = True
            Me.optCOP.Location = New System.Drawing.Point(35, 25)
            Me.optCOP.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.optCOP.Name = "optCOP"
            Me.optCOP.Size = New System.Drawing.Size(84, 29)
            Me.optCOP.TabIndex = 0
            Me.optCOP.TabStop = True
            Me.optCOP.Text = "Pesos"
            '
            'FrmStatisticBySupplierRuta
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 17.0!)
            Me.Controls.Add(Me.GroupBox3)
            Me.Controls.Add(Me.GroupBox1)
            Me.Controls.Add(Me.GroupBox2)
            Me.Controls.Add(Me.BttnAceptar)
            Me.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.Name = "FrmStatisticBySupplierRuta"
            Me.Size = New System.Drawing.Size(620, 302)
            Me.Controls.SetChildIndex(Me.BttnAceptar, 0)
            Me.Controls.SetChildIndex(Me.GroupBox2, 0)
            Me.Controls.SetChildIndex(Me.GroupBox1, 0)
            Me.Controls.SetChildIndex(Me.GroupBox3, 0)
            Me.GroupBox2.ResumeLayout(False)
            Me.GroupBox1.ResumeLayout(False)
            CType(Me.nudYear, System.ComponentModel.ISupportInitialize).EndInit()
            Me.GroupBox3.ResumeLayout(False)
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
            If Me.chkAllBranch.Checked Then
                vBranchId = 0
            Else
                vBranchId = Me.CmbTravelAgyBranches.SelectedValue
            End If

            Me.Cursor = System.Windows.Forms.Cursors.WaitCursor
            Try
                Dim objDatabase As New DataBaseCompV2.clsDbOperation

                objDatabase.SPName = "sp_ReadInvoiceDetail"

                Dim strNomInforme As String
                strNomInforme = "\Reports\Statistics\Rpt_StatisticBySuppler_Rutas.rpt"

                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
                objParameters = New Collection

                AddParameter("@InitialDate", DbType.DateTime, vInitialDate, ParameterDirection.Input)
                AddParameter("@FinalDate", DbType.DateTime, vFinalDate, ParameterDirection.Input)
                AddParameter("@TravelAgencyBranchId", DbType.Int32, vBranchId, ParameterDirection.Input)
                AddParameter("@ShowItinerary", DbType.Boolean, True, ParameterDirection.Input)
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

    End Class
End Namespace


