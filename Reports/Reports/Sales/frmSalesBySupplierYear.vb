Imports DB_Component_V2
Imports CrystalDecisions.CrystalReports.Engine
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Reports
    Public Class frmSalesBySupplierYear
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
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents btnConfirma As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents nudYear As System.Windows.Forms.NumericUpDown
        Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents optUSD As System.Windows.Forms.RadioButton
        Friend WithEvents optCOP As System.Windows.Forms.RadioButton
        Friend WithEvents grbRangeThird As System.Windows.Forms.GroupBox
        Friend WithEvents chkAllCustomer As System.Windows.Forms.CheckBox
        Friend WithEvents txtDocumentCustomer As System.Windows.Forms.TextBox
        Friend WithEvents btnfind As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents Label3 As System.Windows.Forms.Label
        Friend WithEvents lblNameCustomer As System.Windows.Forms.Label
        Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
        Friend WithEvents optNoGroupByAgency As System.Windows.Forms.RadioButton
        Friend WithEvents optGroupByAgency As System.Windows.Forms.RadioButton

        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmSalesBySupplierYear))
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.nudYear = New System.Windows.Forms.NumericUpDown()
            Me.btnConfirma = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.GroupBox2 = New System.Windows.Forms.GroupBox()
            Me.optUSD = New System.Windows.Forms.RadioButton()
            Me.optCOP = New System.Windows.Forms.RadioButton()
            Me.grbRangeThird = New System.Windows.Forms.GroupBox()
            Me.lblNameCustomer = New IntegraMenuUserC.uscLabel()
            Me.chkAllCustomer = New System.Windows.Forms.CheckBox()
            Me.txtDocumentCustomer = New System.Windows.Forms.TextBox()
            Me.btnfind = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.Label3 = New IntegraMenuUserC.uscLabel()
            Me.GroupBox3 = New System.Windows.Forms.GroupBox()
            Me.optGroupByAgency = New System.Windows.Forms.RadioButton()
            Me.optNoGroupByAgency = New System.Windows.Forms.RadioButton()
            Me.GroupBox1.SuspendLayout()
            CType(Me.nudYear, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.GroupBox2.SuspendLayout()
            Me.grbRangeThird.SuspendLayout()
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
            'Label1
            '
            Me.Label1.Location = New System.Drawing.Point(19, 26)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(44, 22)
            Me.Label1.TabIndex = 0
            Me.Label1.Text = "Año"
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.nudYear)
            Me.GroupBox1.Controls.Add(Me.Label1)
            Me.GroupBox1.Location = New System.Drawing.Point(3, 141)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(364, 59)
            Me.GroupBox1.TabIndex = 4
            Me.GroupBox1.TabStop = False
            Me.GroupBox1.Text = "Periodo"
            '
            'nudYear
            '
            Me.nudYear.Location = New System.Drawing.Point(97, 24)
            Me.nudYear.Maximum = New Decimal(New Integer() {2100, 0, 0, 0})
            Me.nudYear.Minimum = New Decimal(New Integer() {1990, 0, 0, 0})
            Me.nudYear.Name = "nudYear"
            Me.nudYear.Size = New System.Drawing.Size(120, 20)
            Me.nudYear.TabIndex = 24
            Me.nudYear.Value = New Decimal(New Integer() {2100, 0, 0, 0})
            '
            'btnConfirma
            '
            Me.btnConfirma.Location = New System.Drawing.Point(299, 315)
            Me.btnConfirma.Name = "btnConfirma"
            Me.btnConfirma.Size = New System.Drawing.Size(64, 21)
            Me.btnConfirma.TabIndex = 20
            Me.btnConfirma.Text = "Aceptar"
            '
            'GroupBox2
            '
            Me.GroupBox2.Controls.Add(Me.optUSD)
            Me.GroupBox2.Controls.Add(Me.optCOP)
            Me.GroupBox2.Location = New System.Drawing.Point(3, 201)
            Me.GroupBox2.Name = "GroupBox2"
            Me.GroupBox2.Size = New System.Drawing.Size(364, 52)
            Me.GroupBox2.TabIndex = 23
            Me.GroupBox2.TabStop = False
            Me.GroupBox2.Text = "Moneda"
            '
            'optUSD
            '
            Me.optUSD.Location = New System.Drawing.Point(133, 22)
            Me.optUSD.Name = "optUSD"
            Me.optUSD.Size = New System.Drawing.Size(72, 22)
            Me.optUSD.TabIndex = 1
            Me.optUSD.Text = "Dólares"
            '
            'optCOP
            '
            Me.optCOP.Checked = True
            Me.optCOP.Location = New System.Drawing.Point(22, 22)
            Me.optCOP.Name = "optCOP"
            Me.optCOP.Size = New System.Drawing.Size(72, 22)
            Me.optCOP.TabIndex = 0
            Me.optCOP.TabStop = True
            Me.optCOP.Text = "Pesos"
            '
            'grbRangeThird
            '
            Me.grbRangeThird.Controls.Add(Me.lblNameCustomer)
            Me.grbRangeThird.Controls.Add(Me.chkAllCustomer)
            Me.grbRangeThird.Controls.Add(Me.txtDocumentCustomer)
            Me.grbRangeThird.Controls.Add(Me.btnfind)
            Me.grbRangeThird.Controls.Add(Me.Label3)
            Me.grbRangeThird.Location = New System.Drawing.Point(4, 66)
            Me.grbRangeThird.Name = "grbRangeThird"
            Me.grbRangeThird.Size = New System.Drawing.Size(364, 75)
            Me.grbRangeThird.TabIndex = 24
            Me.grbRangeThird.TabStop = False
            Me.grbRangeThird.Text = "Cliente"
            '
            'lblNameCustomer
            '
            Me.lblNameCustomer.Location = New System.Drawing.Point(18, 49)
            Me.lblNameCustomer.Name = "lblNameCustomer"
            Me.lblNameCustomer.Size = New System.Drawing.Size(332, 21)
            Me.lblNameCustomer.TabIndex = 16
            '
            'chkAllCustomer
            '
            Me.chkAllCustomer.Checked = True
            Me.chkAllCustomer.CheckState = System.Windows.Forms.CheckState.Checked
            Me.chkAllCustomer.Location = New System.Drawing.Point(300, 29)
            Me.chkAllCustomer.Name = "chkAllCustomer"
            Me.chkAllCustomer.Size = New System.Drawing.Size(59, 15)
            Me.chkAllCustomer.TabIndex = 12
            Me.chkAllCustomer.Text = "Todos"
            '
            'txtDocumentCustomer
            '
            Me.txtDocumentCustomer.Location = New System.Drawing.Point(96, 25)
            Me.txtDocumentCustomer.Name = "txtDocumentCustomer"
            Me.txtDocumentCustomer.Size = New System.Drawing.Size(168, 20)
            Me.txtDocumentCustomer.TabIndex = 14
            '
            'btnfind
            '
            Me.btnfind.Enabled = False
            Me.btnfind.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.btnfind.Location = New System.Drawing.Point(270, 25)
            Me.btnfind.Name = "btnfind"
            Me.btnfind.Size = New System.Drawing.Size(24, 21)
            Me.btnfind.TabIndex = 15
            Me.btnfind.Text = "..."
            '
            'Label3
            '
            Me.Label3.Location = New System.Drawing.Point(18, 28)
            Me.Label3.Name = "Label3"
            Me.Label3.Size = New System.Drawing.Size(72, 21)
            Me.Label3.TabIndex = 17
            Me.Label3.Text = "Documento"
            '
            'GroupBox3
            '
            Me.GroupBox3.Controls.Add(Me.optGroupByAgency)
            Me.GroupBox3.Controls.Add(Me.optNoGroupByAgency)
            Me.GroupBox3.Location = New System.Drawing.Point(3, 254)
            Me.GroupBox3.Name = "GroupBox3"
            Me.GroupBox3.Size = New System.Drawing.Size(364, 52)
            Me.GroupBox3.TabIndex = 25
            Me.GroupBox3.TabStop = False
            Me.GroupBox3.Text = "Presentación"
            '
            'optGroupByAgency
            '
            Me.optGroupByAgency.Location = New System.Drawing.Point(133, 22)
            Me.optGroupByAgency.Name = "optGroupByAgency"
            Me.optGroupByAgency.Size = New System.Drawing.Size(104, 22)
            Me.optGroupByAgency.TabIndex = 1
            Me.optGroupByAgency.Text = "Por oficina"
            '
            'optNoGroupByAgency
            '
            Me.optNoGroupByAgency.Checked = True
            Me.optNoGroupByAgency.Location = New System.Drawing.Point(22, 22)
            Me.optNoGroupByAgency.Name = "optNoGroupByAgency"
            Me.optNoGroupByAgency.Size = New System.Drawing.Size(96, 22)
            Me.optNoGroupByAgency.TabIndex = 0
            Me.optNoGroupByAgency.TabStop = True
            Me.optNoGroupByAgency.Text = "Consolidado"
            '
            'frmSalesBySupplierYear
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.GroupBox3)
            Me.Controls.Add(Me.grbRangeThird)
            Me.Controls.Add(Me.GroupBox2)
            Me.Controls.Add(Me.btnConfirma)
            Me.Controls.Add(Me.GroupBox1)
            Me.Name = "frmSalesBySupplierYear"
            Me.Size = New System.Drawing.Size(371, 339)
            Me.Controls.SetChildIndex(Me.GroupBox1, 0)
            Me.Controls.SetChildIndex(Me.btnConfirma, 0)
            Me.Controls.SetChildIndex(Me.GroupBox2, 0)
            Me.Controls.SetChildIndex(Me.grbRangeThird, 0)
            Me.Controls.SetChildIndex(Me.GroupBox3, 0)
            Me.GroupBox1.ResumeLayout(False)
            CType(Me.nudYear, System.ComponentModel.ISupportInitialize).EndInit()
            Me.GroupBox2.ResumeLayout(False)
            Me.grbRangeThird.ResumeLayout(False)
            Me.grbRangeThird.PerformLayout()
            Me.GroupBox3.ResumeLayout(False)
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

            Dim vCustomerId As Integer = Me.lblNameCustomer.Tag
            If chkAllCustomer.Checked Then
                vCustomerId = 0
            Else
                If vCustomerId = 0 Then
                    MessageBox.Show("Debe seleccionar un cliente", "Seleccione cliente", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If
            End If

            Dim vInitialDate As Date
            Dim vFinalDate As Date
            vInitialDate = New Date(Me.nudYear.Value - 1, 1, 1)
            vFinalDate = New Date(Me.nudYear.Value, 12, 31)

            Me.Cursor = System.Windows.Forms.Cursors.WaitCursor
            Try
                Dim objDatabase As New DataBaseCompV2.clsDbOperation

                ''objDatabase.SPName = "sp_ReadInvoiceDetail"

                ''Dim strNomInforme As String
                ''strNomInforme = "\Reports\Sales\rptSalesBySupplierYear.rpt"


                ''objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                ''objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
                ''objParameters = New Collection

                ''AddParameter("@InitialDate", DbType.DateTime, vInitialDate, ParameterDirection.Input)
                ''AddParameter("@FinalDate", DbType.DateTime, vFinalDate, ParameterDirection.Input)
                ''AddParameter("@cusThirdPartyId", DbType.Int32, vCustomerId, ParameterDirection.Input)
                ''AddParameter("@ShowAerealSales", DbType.Boolean, True, ParameterDirection.Input)
                ''objDatabase.SPName = "sp_ReadInvoiceDetail"
                objDatabase.SPName = "sp_SalesbySupplierYear"

                Dim strNomInforme As String
                strNomInforme = "\Reports\Sales\rptSalesBySupplierYear.rpt"


                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
                objParameters = New Collection

                AddParameter("@SInitialDate", DbType.DateTime, vInitialDate, ParameterDirection.Input)
                AddParameter("@SFinalDate", DbType.DateTime, vFinalDate, ParameterDirection.Input)
                AddParameter("@ScusThirdPartyId", DbType.Int32, vCustomerId, ParameterDirection.Input)
                AddParameter("@SShowAerealSales", DbType.Boolean, True, ParameterDirection.Input)
                AddParameter("@Coin", DbType.Boolean, Me.optCOP.Checked, ParameterDirection.Input)

                If objDatabase.ExecuteSP(objParameters) Then

                    Dim dsDetailSales As DataSet
                    dsDetailSales = objDatabase.Dataset

                    Dim rptReport As New Integra_Report.Integra_report.ReportDocument
                    Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table

                    rptReport.Load(Application.StartupPath & strNomInforme)
                    rptReport.SetParameterValue("InitialDate", vInitialDate)
                    rptReport.SetParameterValue("FinalDate", vFinalDate)
                    '  rptReport.SetParameterValue("COPCoin", Me.optCOP.Checked)
                    rptReport.SetParameterValue("Year", Me.nudYear.Value)
                    rptReport.SetParameterValue("GroupByBranch", Me.optGroupByAgency.Checked)
                    ' rptReport.SetParameterValue("Agency", gstrtravelAgencyName)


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
                    MsgBox("Error al generar el reporte " &
                            objDatabase.ErrorNumber.ToString &
                            objDatabase.ErrorDescription)
                End If
            Catch ex As Exception
                MsgBox("Error al generar reporte " & ex.Message, MsgBoxStyle.Critical)
            End Try
            Me.Cursor = System.Windows.Forms.Cursors.Default

        End Sub

        Private Sub frmSalesBySupplierYear_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            gTlbDeActivateNavigation()
            gTlbDeActivatedEdition()
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
            gTlbSaveToolBarState(Me.Name)
            Me.nudYear.Value = CDec(Year(Now()))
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

        Private Sub txtCustomer_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)

        End Sub

        Private Sub btnfind_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnfind.Click

            Dim objCustomer As New Customer.clsCustomer
            Dim ofrmSearch As New frmCustomerSearch
            ofrmSearch.ThirdPartyTypeID = 1
            ofrmSearch.ShowDialog()

            If ofrmSearch.OK Then

                objCustomer = ofrmSearch.Customer
                Me.lblNameCustomer.Enabled = True
                lblNameCustomer.Text = ofrmSearch.ThirdPartyName
                txtDocumentCustomer.Text = objCustomer.ThirdParty.DocumentNumber
                'txtIdentification.Text = objCustomer.ThirdParty.DocumentNumber
                lblNameCustomer.Tag = objCustomer.ThirdPartyID
            End If
            ofrmSearch = Nothing

        End Sub

        Private Sub txtDocumentCustomer_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtDocumentCustomer.Leave
            Dim objCustomer As Customer.clsCustomer
            objCustomer = New Customer.clsCustomer
            If Len(txtDocumentCustomer.Text) > 2 Then
                Try
                    With objCustomer
                        .UdlFileName = gstrBackOfficeUDLName
                        .ThirdParty.TravelAgencyBranchID = gintTravelAgencyBranchID
                        .ThirdParty.DocumentNumber = txtDocumentCustomer.Text
                        .ThirdParty.FirstName = "%"
                        .ThirdParty.LastName = "%"
                        .Load()
                        lblNameCustomer.Text = .ThirdParty.FirstName + " " + .ThirdParty.LastName
                        lblNameCustomer.Tag = objCustomer.ThirdPartyID
                    End With
                Catch ex As Exception
                    'ClearCustomerBoxes()
                    MessageBox.Show("Cliente no encontrado", "Ventas por producto", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                End Try
            End If

        End Sub

        Private Sub chkAllCustomer_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAllCustomer.CheckedChanged
            Me.txtDocumentCustomer.Enabled = Not Me.chkAllCustomer.Checked
            Me.btnfind.Enabled = Not Me.chkAllCustomer.Checked
        End Sub

    End Class

End Namespace
