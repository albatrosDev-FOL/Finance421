Imports System.IO
Imports System.Windows.Forms
Imports BackOffice.Backoffice

Namespace Reports
    Public Class frmAirlineStatistic
        Inherits IntegraMenuUserC.IntegraForm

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
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents Label3 As System.Windows.Forms.Label
        Friend WithEvents cboFromAirline As System.Windows.Forms.ComboBox
        Friend WithEvents cboToAirline As System.Windows.Forms.ComboBox
        Friend WithEvents cmdok As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdcancel As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cbocoins As System.Windows.Forms.ComboBox
        Friend WithEvents Label4 As System.Windows.Forms.Label
        Friend WithEvents txtyear As System.Windows.Forms.TextBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.cboFromAirline = New System.Windows.Forms.ComboBox()
            Me.cboToAirline = New System.Windows.Forms.ComboBox()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.GroupBox2 = New System.Windows.Forms.GroupBox()
            Me.txtyear = New System.Windows.Forms.TextBox()
            Me.Label4 = New IntegraMenuUserC.uscLabel()
            Me.cbocoins = New System.Windows.Forms.ComboBox()
            Me.Label3 = New IntegraMenuUserC.uscLabel()
            Me.cmdok = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.cmdcancel = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.GroupBox1.SuspendLayout()
            Me.GroupBox2.SuspendLayout()
            Me.SuspendLayout()
            '
            'cboFromAirline
            '
            Me.cboFromAirline.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboFromAirline.Location = New System.Drawing.Point(85, 21)
            Me.cboFromAirline.Name = "cboFromAirline"
            Me.cboFromAirline.Size = New System.Drawing.Size(152, 21)
            Me.cboFromAirline.TabIndex = 0
            '
            'cboToAirline
            '
            Me.cboToAirline.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboToAirline.Location = New System.Drawing.Point(85, 48)
            Me.cboToAirline.Name = "cboToAirline"
            Me.cboToAirline.Size = New System.Drawing.Size(152, 21)
            Me.cboToAirline.TabIndex = 1
            '
            'Label1
            '
            Me.Label1.Location = New System.Drawing.Point(24, 24)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(64, 16)
            Me.Label1.TabIndex = 2
            Me.Label1.Text = "Desde:"
            '
            'Label2
            '
            Me.Label2.Location = New System.Drawing.Point(24, 51)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(64, 16)
            Me.Label2.TabIndex = 3
            Me.Label2.Text = "Hasta:"
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.cboFromAirline)
            Me.GroupBox1.Controls.Add(Me.Label1)
            Me.GroupBox1.Controls.Add(Me.cboToAirline)
            Me.GroupBox1.Controls.Add(Me.Label2)
            Me.GroupBox1.Location = New System.Drawing.Point(2, 7)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(248, 79)
            Me.GroupBox1.TabIndex = 4
            Me.GroupBox1.TabStop = False
            Me.GroupBox1.Text = "Proveedores"
            '
            'GroupBox2
            '
            Me.GroupBox2.Controls.Add(Me.txtyear)
            Me.GroupBox2.Controls.Add(Me.Label4)
            Me.GroupBox2.Controls.Add(Me.cbocoins)
            Me.GroupBox2.Controls.Add(Me.Label3)
            Me.GroupBox2.Location = New System.Drawing.Point(2, 87)
            Me.GroupBox2.Name = "GroupBox2"
            Me.GroupBox2.Size = New System.Drawing.Size(248, 80)
            Me.GroupBox2.TabIndex = 5
            Me.GroupBox2.TabStop = False
            '
            'txtyear
            '
            Me.txtyear.Location = New System.Drawing.Point(85, 24)
            Me.txtyear.Name = "txtyear"
            Me.txtyear.Size = New System.Drawing.Size(152, 20)
            Me.txtyear.TabIndex = 9
            '
            'Label4
            '
            Me.Label4.Location = New System.Drawing.Point(24, 24)
            Me.Label4.Name = "Label4"
            Me.Label4.Size = New System.Drawing.Size(64, 16)
            Me.Label4.TabIndex = 8
            Me.Label4.Text = "Año"
            '
            'cbocoins
            '
            Me.cbocoins.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cbocoins.Location = New System.Drawing.Point(85, 50)
            Me.cbocoins.Name = "cbocoins"
            Me.cbocoins.Size = New System.Drawing.Size(152, 21)
            Me.cbocoins.TabIndex = 0
            '
            'Label3
            '
            Me.Label3.Location = New System.Drawing.Point(24, 53)
            Me.Label3.Name = "Label3"
            Me.Label3.Size = New System.Drawing.Size(51, 16)
            Me.Label3.TabIndex = 6
            Me.Label3.Text = "Moneda"
            '
            'cmdok
            '
            Me.cmdok.Location = New System.Drawing.Point(175, 173)
            Me.cmdok.Name = "cmdok"
            Me.cmdok.Size = New System.Drawing.Size(75, 23)
            Me.cmdok.TabIndex = 6
            Me.cmdok.Text = "Aceptar"
            '
            'cmdcancel
            '
            Me.cmdcancel.Location = New System.Drawing.Point(0, 0)
            Me.cmdcancel.Name = "cmdcancel"
            Me.cmdcancel.Size = New System.Drawing.Size(75, 23)
            Me.cmdcancel.TabIndex = 0
            '
            'frmAirlineStatistic
            '
            Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
            Me.ClientSize = New System.Drawing.Size(253, 208)
            Me.Controls.Add(Me.cmdok)
            Me.Controls.Add(Me.GroupBox2)
            Me.Controls.Add(Me.GroupBox1)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.Name = "frmAirlineStatistic"
            Me.Text = "Estadistica por aerolinea"
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox2.ResumeLayout(False)
            Me.GroupBox2.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

#End Region
        Dim objParameters As Collection
        Private Sub Label1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Label1.Click

        End Sub

        Private Sub frmAirlineStatistic_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            loadAirlines()
            LoadCoins()
            gTlbDeActivatedEdition()
            gTlbDeActivateNavigation()
            gTlbSaveToolBarState(Me.Name)

        End Sub
        Private Function loadAirlines()
            Dim objDb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
            Dim dsDestination As DataSet

            objParameters = New Collection

            objDb.UDLFile = System.Environment.SystemDirectory & "/databasesConnections/" & gstrBackOfficeUDLName
            objDb.SPName = "SP_LIST_SUPPLIERWITHACRONYM"
            objDb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            AddParameter("@TravelAgencyBranchId", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)

            Try

                If objDb.ExecuteSP(objParameters) Then
                    dsDestination = objDb.Dataset

                    cboFromAirline.DataSource = dsDestination.Tables(0)
                    cboFromAirline.DisplayMember = "SupplierName"
                    cboFromAirline.ValueMember = "Acronym"

                    cboToAirline.DataSource = dsDestination.Tables(1)
                    cboToAirline.DisplayMember = "SupplierName"
                    cboToAirline.ValueMember = "Acronym"


                    dsDestination = Nothing
                    objDb = Nothing


                Else
                    MessageBox.Show("Imposible Traer listado de Aerolineas", "Listado Destinos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
            Catch ex As Exception
                MessageBox.Show("Imposible Traer listado de Aerolineas", "Listado Destinos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try

        End Function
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
                        cbocoins.Items.Add(drCoin("IATACODE"))
                        cbocoins.SelectedIndex = 0

                    Loop
                    objDb = Nothing
                Else
                    MessageBox.Show("Imposible Traer listado de Monedas", "Listado Monedas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
            Catch ex As Exception
                MessageBox.Show("Imposible Traer listado de Monedas", "Listado Monedas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try

        End Sub
        Private Sub cmdok_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdok.Click
            Dim rptReport As New Integra_Report.Integra_report.ReportDocument
            Dim oCrParam As New CrystalDecisions.Shared.ParameterField
            Dim objfrmReportView As frmReportView


            If Not IsNumeric(txtyear.Text) Then
                MessageBox.Show("Año no Valido", "Año", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            ElseIf CInt(txtyear.Text) < 1900 Or CInt(txtyear.Text) > 2500 Then
                MessageBox.Show("Año no Valido", "Año", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            Try
                rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Statistics\rptStatisticBySuppler1.rpt")


                rptReport.SetParameterValue("@COIN", cbocoins.Text)
                rptReport.SetParameterValue("@YEAR", txtyear.Text)
                rptReport.SetParameterValue("@SUPPLIERACR_IN", cboFromAirline.SelectedValue)
                rptReport.SetParameterValue("@SUPPLIERACR_END", cboToAirline.SelectedValue)
                rptReport.SetParameterValue("@TRAVELAGYBRANCHID", gintTravelAgencyBranchID)
            Catch ex As Exception
                MessageBox.Show("Imposible Generar Reporte" & ex.Message, "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try

            objfrmReportView = New frmReportView
            objfrmReportView.MdiParent = Me.MdiParent
            objfrmReportView.Text = "Reporte Estadistica por aerolinea"
            objfrmReportView.Source = rptReport
            'objfrmReportView.crvReportView.RefreshReport()
            objfrmReportView.Show()

        End Sub

        Private Sub cmdcancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
            Me.Close()
        End Sub

        Private Sub frmAirlineStatistic_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
            gTlbRestoreToolBarState(Me.Name)
        End Sub

        Private Sub frmAirlineStatistic_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Leave
            gTlbSaveToolBarState(Me.Name)
        End Sub
    End Class
End Namespace

