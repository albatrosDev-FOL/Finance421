Imports DB_Component_V2
Imports CrystalDecisions.CrystalReports.Engine
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Reports
    Public Class frmMonthSalesByProduct
        Inherits IntegraMenuUserC.ucIntegraBase
        Public Event Desechar(ByVal TagID As Integer)


        Dim IdCustomer As Integer
        Dim IdMonth As Integer
        Dim Comentario As String
        Dim oparams As Collection
        Private dsFormts As DataSet
        Private frmPrim As frmMain
        Public Report As String
        Private objParameters As Collection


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
        Friend WithEvents btnConfirma As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents grbRangeThird As System.Windows.Forms.GroupBox
        Friend WithEvents txtDocumentCustomer As System.Windows.Forms.TextBox
        Friend WithEvents Label4 As System.Windows.Forms.Label
        Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents optUSD As System.Windows.Forms.RadioButton
        Friend WithEvents optCOP As System.Windows.Forms.RadioButton
        Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
        Friend WithEvents nudYear As System.Windows.Forms.NumericUpDown
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents nudMonth As System.Windows.Forms.NumericUpDown
        Friend WithEvents ChkAllMonth As System.Windows.Forms.CheckBox
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents lblCustomerName As System.Windows.Forms.Label
        Friend WithEvents chkAllCustomer As System.Windows.Forms.CheckBox
        Friend WithEvents cmdFindCustomer As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents chkShowBranches As System.Windows.Forms.CheckBox

        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmMonthSalesByProduct))
            Me.btnConfirma = New IntegraMenuUserC.uscIntegraBoton(true)
            Me.grbRangeThird = New System.Windows.Forms.GroupBox()
            Me.lblCustomerName = New IntegraMenuUserC.uscLabel()
            Me.chkAllCustomer = New System.Windows.Forms.CheckBox()
            Me.txtDocumentCustomer = New System.Windows.Forms.TextBox()
            Me.cmdFindCustomer = New IntegraMenuUserC.uscIntegraBoton(true)
            Me.Label4 = New IntegraMenuUserC.uscLabel()
            Me.GroupBox2 = New System.Windows.Forms.GroupBox()
            Me.optUSD = New System.Windows.Forms.RadioButton()
            Me.optCOP = New System.Windows.Forms.RadioButton()
            Me.GroupBox3 = New System.Windows.Forms.GroupBox()
            Me.nudMonth = New System.Windows.Forms.NumericUpDown()
            Me.ChkAllMonth = New System.Windows.Forms.CheckBox()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.nudYear = New System.Windows.Forms.NumericUpDown()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.chkShowBranches = New System.Windows.Forms.CheckBox()
            Me.grbRangeThird.SuspendLayout()
            Me.GroupBox2.SuspendLayout()
            Me.GroupBox3.SuspendLayout()
            CType(Me.nudMonth, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.nudYear, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.GroupBox1.SuspendLayout()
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
            'btnConfirma
            '
            Me.btnConfirma.Location = New System.Drawing.Point(303, 333)
            Me.btnConfirma.Name = "btnConfirma"
            Me.btnConfirma.Size = New System.Drawing.Size(64, 21)
            Me.btnConfirma.TabIndex = 20
            Me.btnConfirma.Text = "Aceptar"
            '
            'grbRangeThird
            '
            Me.grbRangeThird.Controls.Add(Me.lblCustomerName)
            Me.grbRangeThird.Controls.Add(Me.chkAllCustomer)
            Me.grbRangeThird.Controls.Add(Me.txtDocumentCustomer)
            Me.grbRangeThird.Controls.Add(Me.cmdFindCustomer)
            Me.grbRangeThird.Controls.Add(Me.Label4)
            Me.grbRangeThird.Location = New System.Drawing.Point(3, 61)
            Me.grbRangeThird.Name = "grbRangeThird"
            Me.grbRangeThird.Size = New System.Drawing.Size(374, 77)
            Me.grbRangeThird.TabIndex = 22
            Me.grbRangeThird.TabStop = False
            Me.grbRangeThird.Text = "Cliente"
            '
            'lblCustomerName
            '
            Me.lblCustomerName.Location = New System.Drawing.Point(16, 52)
            Me.lblCustomerName.Name = "lblCustomerName"
            Me.lblCustomerName.Size = New System.Drawing.Size(342, 21)
            Me.lblCustomerName.TabIndex = 16
            '
            'chkAllCustomer
            '
            Me.chkAllCustomer.Location = New System.Drawing.Point(290, 32)
            Me.chkAllCustomer.Name = "chkAllCustomer"
            Me.chkAllCustomer.Size = New System.Drawing.Size(58, 15)
            Me.chkAllCustomer.TabIndex = 12
            Me.chkAllCustomer.Text = "Todos"
            '
            'txtDocumentCustomer
            '
            Me.txtDocumentCustomer.Location = New System.Drawing.Point(78, 28)
            Me.txtDocumentCustomer.Name = "txtDocumentCustomer"
            Me.txtDocumentCustomer.Size = New System.Drawing.Size(162, 20)
            Me.txtDocumentCustomer.TabIndex = 14
            '
            'cmdFindCustomer
            '
            Me.cmdFindCustomer.Enabled = False
            Me.cmdFindCustomer.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdFindCustomer.Location = New System.Drawing.Point(246, 28)
            Me.cmdFindCustomer.Name = "cmdFindCustomer"
            Me.cmdFindCustomer.Size = New System.Drawing.Size(24, 21)
            Me.cmdFindCustomer.TabIndex = 15
            Me.cmdFindCustomer.Text = "..."
            '
            'Label4
            '
            Me.Label4.Location = New System.Drawing.Point(13, 31)
            Me.Label4.Name = "Label4"
            Me.Label4.Size = New System.Drawing.Size(64, 21)
            Me.Label4.TabIndex = 17
            Me.Label4.Text = "Documento"
            '
            'GroupBox2
            '
            Me.GroupBox2.Controls.Add(Me.optUSD)
            Me.GroupBox2.Controls.Add(Me.optCOP)
            Me.GroupBox2.Location = New System.Drawing.Point(3, 221)
            Me.GroupBox2.Name = "GroupBox2"
            Me.GroupBox2.Size = New System.Drawing.Size(374, 52)
            Me.GroupBox2.TabIndex = 23
            Me.GroupBox2.TabStop = False
            Me.GroupBox2.Text = "Moneda"
            '
            'optUSD
            '
            Me.optUSD.Location = New System.Drawing.Point(128, 19)
            Me.optUSD.Name = "optUSD"
            Me.optUSD.Size = New System.Drawing.Size(72, 22)
            Me.optUSD.TabIndex = 1
            Me.optUSD.Text = "Dólares"
            '
            'optCOP
            '
            Me.optCOP.Checked = True
            Me.optCOP.Location = New System.Drawing.Point(19, 19)
            Me.optCOP.Name = "optCOP"
            Me.optCOP.Size = New System.Drawing.Size(72, 22)
            Me.optCOP.TabIndex = 0
            Me.optCOP.TabStop = True
            Me.optCOP.Text = "Pesos"
            '
            'GroupBox3
            '
            Me.GroupBox3.Controls.Add(Me.nudMonth)
            Me.GroupBox3.Controls.Add(Me.ChkAllMonth)
            Me.GroupBox3.Controls.Add(Me.Label2)
            Me.GroupBox3.Controls.Add(Me.nudYear)
            Me.GroupBox3.Controls.Add(Me.Label1)
            Me.GroupBox3.Location = New System.Drawing.Point(3, 138)
            Me.GroupBox3.Name = "GroupBox3"
            Me.GroupBox3.Size = New System.Drawing.Size(374, 83)
            Me.GroupBox3.TabIndex = 24
            Me.GroupBox3.TabStop = False
            Me.GroupBox3.Text = "Periodo"
            '
            'nudMonth
            '
            Me.nudMonth.Location = New System.Drawing.Point(78, 50)
            Me.nudMonth.Maximum = New Decimal(New Integer() {12, 0, 0, 0})
            Me.nudMonth.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
            Me.nudMonth.Name = "nudMonth"
            Me.nudMonth.Size = New System.Drawing.Size(70, 20)
            Me.nudMonth.TabIndex = 29
            Me.nudMonth.Value = New Decimal(New Integer() {1, 0, 0, 0})
            '
            'ChkAllMonth
            '
            Me.ChkAllMonth.Location = New System.Drawing.Point(290, 24)
            Me.ChkAllMonth.Name = "ChkAllMonth"
            Me.ChkAllMonth.Size = New System.Drawing.Size(72, 15)
            Me.ChkAllMonth.TabIndex = 28
            Me.ChkAllMonth.Text = "Todas"
            '
            'Label2
            '
            Me.Label2.Location = New System.Drawing.Point(13, 52)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(42, 15)
            Me.Label2.TabIndex = 27
            Me.Label2.Text = "Mes:"
            '
            'nudYear
            '
            Me.nudYear.Location = New System.Drawing.Point(78, 24)
            Me.nudYear.Maximum = New Decimal(New Integer() {2100, 0, 0, 0})
            Me.nudYear.Minimum = New Decimal(New Integer() {1990, 0, 0, 0})
            Me.nudYear.Name = "nudYear"
            Me.nudYear.Size = New System.Drawing.Size(70, 20)
            Me.nudYear.TabIndex = 26
            Me.nudYear.Value = New Decimal(New Integer() {2099, 0, 0, 0})
            '
            'Label1
            '
            Me.Label1.Location = New System.Drawing.Point(13, 26)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(42, 22)
            Me.Label1.TabIndex = 25
            Me.Label1.Text = "Año"
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.chkShowBranches)
            Me.GroupBox1.Location = New System.Drawing.Point(3, 274)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(374, 52)
            Me.GroupBox1.TabIndex = 25
            Me.GroupBox1.TabStop = False
            Me.GroupBox1.Text = "Presentación"
            '
            'chkShowBranches
            '
            Me.chkShowBranches.Location = New System.Drawing.Point(19, 19)
            Me.chkShowBranches.Name = "chkShowBranches"
            Me.chkShowBranches.Size = New System.Drawing.Size(343, 22)
            Me.chkShowBranches.TabIndex = 0
            Me.chkShowBranches.Text = "Agrupado por sucursal"
            '
            'frmMonthSalesByProduct
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.GroupBox1)
            Me.Controls.Add(Me.GroupBox3)
            Me.Controls.Add(Me.GroupBox2)
            Me.Controls.Add(Me.grbRangeThird)
            Me.Controls.Add(Me.btnConfirma)
            Me.Name = "frmMonthSalesByProduct"
            Me.Size = New System.Drawing.Size(380, 365)
            Me.Controls.SetChildIndex(Me.btnConfirma, 0)
            Me.Controls.SetChildIndex(Me.grbRangeThird, 0)
            Me.Controls.SetChildIndex(Me.GroupBox2, 0)
            Me.Controls.SetChildIndex(Me.GroupBox3, 0)
            Me.Controls.SetChildIndex(Me.GroupBox1, 0)
            Me.grbRangeThird.ResumeLayout(False)
            Me.grbRangeThird.PerformLayout()
            Me.GroupBox2.ResumeLayout(False)
            Me.GroupBox3.ResumeLayout(False)
            CType(Me.nudMonth, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.nudYear, System.ComponentModel.ISupportInitialize).EndInit()
            Me.GroupBox1.ResumeLayout(False)
            Me.ResumeLayout(False)

        End Sub

#End Region

      



        Private Overloads Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
            Dim oParam = New SqlClient.SqlParameter

            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)

        End Function

        Private Sub btnConfirma_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnConfirma.Click


            Dim vCustomerId As Integer = Me.lblCustomerName.Tag
            If chkAllCustomer.Checked Then
                vCustomerId = 0
            Else
                If vCustomerId = 0 Then
                    MessageBox.Show("Debe seleccionar un cliente", "Seleccione cliente", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If
            End If

            Dim vMonth As Integer = Me.nudMonth.Value
            If ChkAllMonth.Checked Then
                vMonth = 0
            End If

            Dim vInitialDate As Date
            Dim vFinalDate As Date
            vInitialDate = New Date(Me.nudYear.Value - 1, 1, 1)
            vFinalDate = New Date(Me.nudYear.Value, 12, 31)


            Me.Cursor = System.Windows.Forms.Cursors.WaitCursor
            Try
                Dim objDatabase As New DataBaseCompV2.clsDbOperation

                objDatabase.SPName = "sp_ReadInvoiceDetail"

                Dim strNomInforme As String
                If Me.chkShowBranches.Checked Then
                    strNomInforme = "\Reports\Sales\rptSalesMonthBranches.rpt"
                Else
                    strNomInforme = "\Reports\Sales\rptSalesMonthAgency.rpt"
                End If

                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
                objParameters = New Collection

                AddParameter("@InitialDate", DbType.DateTime, vInitialDate, ParameterDirection.Input)
                AddParameter("@FinalDate", DbType.DateTime, vFinalDate, ParameterDirection.Input)
                AddParameter("@cusThirdPartyId", DbType.Int32, vCustomerId, ParameterDirection.Input)
                AddParameter("@Month", DbType.Int32, vMonth, ParameterDirection.Input)



                If objDatabase.ExecuteSP(objParameters) Then

                    Dim dsDetailSales As DataSet
                    dsDetailSales = objDatabase.Dataset

                    Dim rptReport As New Integra_Report.Integra_report.ReportDocument
                    Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table

                    rptReport.Load(Application.StartupPath & strNomInforme)
                    rptReport.SetParameterValue("InitialDate", vInitialDate)
                    rptReport.SetParameterValue("FinalDate", vFinalDate)
                    rptReport.SetParameterValue("COPCoin", Me.optCOP.Checked)
                    rptReport.SetParameterValue("Year", Me.nudYear.Value)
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



        Private Sub frmMonthSalesByProduct_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            gTlbDeActivateNavigation()
            gTlbDeActivatedEdition()
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
            gTlbSaveToolBarState(Me.Name)

            Me.nudYear.Value = CDec(Year(Now()))
            Me.nudMonth.Value = CDec(Month(Now()))
            Me.ChkAllMonth.Checked = True
            Me.chkAllCustomer.Checked = True



        End Sub


        Private Overloads Function AddParameter(ByVal Name As String, ByVal Value As Object, ByVal Type As DbType)
            Dim oParam As New SqlClient.SqlParameter(Name, Value)
            oParam.DbType = Type
            oparams.Add(oParam)
        End Function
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
            Me.txtDocumentCustomer.Enabled = Not Me.chkAllCustomer.Checked
            Me.cmdFindCustomer.Enabled = Not Me.chkAllCustomer.Checked
        End Sub

        Private Sub ChkAllMonth_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ChkAllMonth.CheckedChanged
            Me.nudMonth.Enabled = Not Me.ChkAllMonth.Checked
        End Sub

        Private Sub cmdFindCustomer_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdFindCustomer.Click
            Dim objCustomer As New Customer.clsCustomer
            Dim ofrmSearch As New frmCustomerSearch
            ofrmSearch.ThirdPartyTypeID = 1
            ofrmSearch.ShowDialog()
            If ofrmSearch.OK Then
                objCustomer = ofrmSearch.Customer
                lblCustomerName.Tag = objCustomer.ThirdParty.ID
                txtDocumentCustomer.Text = objCustomer.ThirdParty.DocumentNumber
                lblCustomerName.Text = IIf(objCustomer.TipoDocumento <> 4, Trim(objCustomer.ThirdParty.FirstName) + " " + Trim(objCustomer.ThirdParty.LastName), Trim(objCustomer.ThirdParty.FirstName))
            End If
            ofrmSearch = Nothing

        End Sub

        Private Sub txtDocumentCustomer_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtDocumentCustomer.TextChanged

        End Sub

        Private Sub txtDocumentCustomer_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtDocumentCustomer.Leave

            Dim objCustomer As Customer.clsCustomer
            objCustomer = New Customer.clsCustomer
            If Len(Me.txtDocumentCustomer.Text) > 2 Then
                Try
                    With objCustomer
                        .UdlFileName = gstrBackOfficeUDLName
                        .ThirdParty.TravelAgencyBranchID = gintTravelAgencyBranchID
                        .ThirdParty.DocumentNumber = txtDocumentCustomer.Text
                        .ThirdParty.FirstName = "%"
                        .ThirdParty.LastName = "%"
                        .Load()

                        Me.lblCustomerName.Tag = objCustomer.ThirdParty.ID
                        txtDocumentCustomer.Text = objCustomer.ThirdParty.DocumentNumber
                        Me.lblCustomerName.Text = IIf(objCustomer.TipoDocumento <> 4, Trim(objCustomer.ThirdParty.FirstName) + " " + Trim(objCustomer.ThirdParty.LastName), Trim(objCustomer.ThirdParty.FirstName))
                    End With
                Catch ex As Exception
                    MessageBox.Show("Cliente no encontrado", "Reporte Estado de Cuenta", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                End Try
            End If

        End Sub
    End Class
End Namespace

