Imports CrystalDecisions.CrystalReports.Engine
Imports DB_Component_V2
Imports System.Windows.Forms
Imports BackOffice.Backoffice

Namespace Reports
    Public Class frmStatisticsBySupplierCustomerItinerary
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
        Friend WithEvents optUSD As System.Windows.Forms.RadioButton
        Friend WithEvents optCOP As System.Windows.Forms.RadioButton
        Friend WithEvents nudYear As System.Windows.Forms.NumericUpDown
        Friend WithEvents chkAllBranch As System.Windows.Forms.CheckBox
        Friend WithEvents BttnAceptar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents chkAllCustomer As System.Windows.Forms.CheckBox
        Friend WithEvents gbCoin As System.Windows.Forms.GroupBox
        Friend WithEvents gbYear As System.Windows.Forms.GroupBox
        Friend WithEvents lblYear As System.Windows.Forms.Label
        Friend WithEvents gbBranch As System.Windows.Forms.GroupBox
        Friend WithEvents cboBranch As System.Windows.Forms.ComboBox
        Friend WithEvents gbCustomer As System.Windows.Forms.GroupBox
        Friend WithEvents txtCustomer As System.Windows.Forms.TextBox
        Friend WithEvents btnInitialCustomer As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents lblCustomerName As System.Windows.Forms.Label
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmStatisticsBySupplierCustomerItinerary))
            Me.gbCoin = New System.Windows.Forms.GroupBox()
            Me.optUSD = New System.Windows.Forms.RadioButton()
            Me.optCOP = New System.Windows.Forms.RadioButton()
            Me.gbYear = New System.Windows.Forms.GroupBox()
            Me.nudYear = New System.Windows.Forms.NumericUpDown()
            Me.lblYear = New IntegraMenuUserC.uscLabel()
            Me.gbBranch = New System.Windows.Forms.GroupBox()
            Me.cboBranch = New System.Windows.Forms.ComboBox()
            Me.chkAllBranch = New System.Windows.Forms.CheckBox()
            Me.BttnAceptar = New IntegraMenuUserC.uscIntegraBoton(true)
            Me.gbCustomer = New System.Windows.Forms.GroupBox()
            Me.lblCustomerName = New IntegraMenuUserC.uscLabel()
            Me.btnInitialCustomer = New IntegraMenuUserC.uscIntegraBoton(true)
            Me.txtCustomer = New System.Windows.Forms.TextBox()
            Me.chkAllCustomer = New System.Windows.Forms.CheckBox()
            Me.gbCoin.SuspendLayout()
            Me.gbYear.SuspendLayout()
            CType(Me.nudYear, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.gbBranch.SuspendLayout()
            Me.gbCustomer.SuspendLayout()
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
            'gbCoin
            '
            Me.gbCoin.Controls.Add(Me.optUSD)
            Me.gbCoin.Controls.Add(Me.optCOP)
            Me.gbCoin.Location = New System.Drawing.Point(192, 221)
            Me.gbCoin.Name = "gbCoin"
            Me.gbCoin.Size = New System.Drawing.Size(291, 56)
            Me.gbCoin.TabIndex = 26
            Me.gbCoin.TabStop = False
            Me.gbCoin.Text = "Moneda"
            '
            'optUSD
            '
            Me.optUSD.Location = New System.Drawing.Point(134, 21)
            Me.optUSD.Name = "optUSD"
            Me.optUSD.Size = New System.Drawing.Size(104, 16)
            Me.optUSD.TabIndex = 1
            Me.optUSD.Text = "Dólares"
            '
            'optCOP
            '
            Me.optCOP.Checked = True
            Me.optCOP.Location = New System.Drawing.Point(24, 21)
            Me.optCOP.Name = "optCOP"
            Me.optCOP.Size = New System.Drawing.Size(82, 16)
            Me.optCOP.TabIndex = 0
            Me.optCOP.TabStop = True
            Me.optCOP.Text = "Pesos"
            '
            'gbYear
            '
            Me.gbYear.Controls.Add(Me.nudYear)
            Me.gbYear.Controls.Add(Me.lblYear)
            Me.gbYear.Location = New System.Drawing.Point(6, 221)
            Me.gbYear.Name = "gbYear"
            Me.gbYear.Size = New System.Drawing.Size(180, 56)
            Me.gbYear.TabIndex = 25
            Me.gbYear.TabStop = False
            Me.gbYear.Text = "Periodo"
            '
            'nudYear
            '
            Me.nudYear.Location = New System.Drawing.Point(65, 21)
            Me.nudYear.Maximum = New Decimal(New Integer() {2100, 0, 0, 0})
            Me.nudYear.Minimum = New Decimal(New Integer() {1990, 0, 0, 0})
            Me.nudYear.Name = "nudYear"
            Me.nudYear.Size = New System.Drawing.Size(64, 20)
            Me.nudYear.TabIndex = 7
            Me.nudYear.Value = New Decimal(New Integer() {1990, 0, 0, 0})
            '
            'lblYear
            '
            Me.lblYear.Location = New System.Drawing.Point(27, 23)
            Me.lblYear.Name = "lblYear"
            Me.lblYear.Size = New System.Drawing.Size(32, 16)
            Me.lblYear.TabIndex = 6
            Me.lblYear.Text = "Año :"
            '
            'gbBranch
            '
            Me.gbBranch.Controls.Add(Me.cboBranch)
            Me.gbBranch.Controls.Add(Me.chkAllBranch)
            Me.gbBranch.Location = New System.Drawing.Point(3, 62)
            Me.gbBranch.Name = "gbBranch"
            Me.gbBranch.Size = New System.Drawing.Size(480, 57)
            Me.gbBranch.TabIndex = 24
            Me.gbBranch.TabStop = False
            Me.gbBranch.Text = "Sucursal"
            '
            'cboBranch
            '
            Me.cboBranch.Enabled = False
            Me.cboBranch.ItemHeight = 13
            Me.cboBranch.Location = New System.Drawing.Point(19, 19)
            Me.cboBranch.Name = "cboBranch"
            Me.cboBranch.Size = New System.Drawing.Size(310, 21)
            Me.cboBranch.TabIndex = 11
            '
            'chkAllBranch
            '
            Me.chkAllBranch.Checked = True
            Me.chkAllBranch.CheckState = System.Windows.Forms.CheckState.Checked
            Me.chkAllBranch.Location = New System.Drawing.Point(337, 17)
            Me.chkAllBranch.Name = "chkAllBranch"
            Me.chkAllBranch.Size = New System.Drawing.Size(137, 23)
            Me.chkAllBranch.TabIndex = 12
            Me.chkAllBranch.Text = "Todas las sucursales"
            '
            'BttnAceptar
            '
            Me.BttnAceptar.Location = New System.Drawing.Point(408, 283)
            Me.BttnAceptar.Name = "BttnAceptar"
            Me.BttnAceptar.Size = New System.Drawing.Size(75, 23)
            Me.BttnAceptar.TabIndex = 22
            Me.BttnAceptar.Text = "Aceptar"
            '
            'gbCustomer
            '
            Me.gbCustomer.Controls.Add(Me.lblCustomerName)
            Me.gbCustomer.Controls.Add(Me.btnInitialCustomer)
            Me.gbCustomer.Controls.Add(Me.txtCustomer)
            Me.gbCustomer.Controls.Add(Me.chkAllCustomer)
            Me.gbCustomer.Location = New System.Drawing.Point(6, 125)
            Me.gbCustomer.Name = "gbCustomer"
            Me.gbCustomer.Size = New System.Drawing.Size(477, 90)
            Me.gbCustomer.TabIndex = 27
            Me.gbCustomer.TabStop = False
            Me.gbCustomer.Text = "Cliente"
            '
            'lblCustomerName
            '
            Me.lblCustomerName.Location = New System.Drawing.Point(16, 46)
            Me.lblCustomerName.Name = "lblCustomerName"
            Me.lblCustomerName.Size = New System.Drawing.Size(369, 30)
            Me.lblCustomerName.TabIndex = 15
            '
            'btnInitialCustomer
            '
            Me.btnInitialCustomer.Enabled = False
            Me.btnInitialCustomer.Location = New System.Drawing.Point(303, 20)
            Me.btnInitialCustomer.Name = "btnInitialCustomer"
            Me.btnInitialCustomer.Size = New System.Drawing.Size(25, 19)
            Me.btnInitialCustomer.TabIndex = 14
            Me.btnInitialCustomer.Text = "..."
            '
            'txtCustomer
            '
            Me.txtCustomer.Enabled = False
            Me.txtCustomer.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.txtCustomer.Location = New System.Drawing.Point(19, 19)
            Me.txtCustomer.Name = "txtCustomer"
            Me.txtCustomer.Size = New System.Drawing.Size(278, 20)
            Me.txtCustomer.TabIndex = 13
            '
            'chkAllCustomer
            '
            Me.chkAllCustomer.Checked = True
            Me.chkAllCustomer.CheckState = System.Windows.Forms.CheckState.Checked
            Me.chkAllCustomer.Location = New System.Drawing.Point(337, 21)
            Me.chkAllCustomer.Name = "chkAllCustomer"
            Me.chkAllCustomer.Size = New System.Drawing.Size(123, 19)
            Me.chkAllCustomer.TabIndex = 12
            Me.chkAllCustomer.Text = "Todos los clientes"
            '
            'frmStatisticsBySupplierCustomerItinerary
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.gbCustomer)
            Me.Controls.Add(Me.gbCoin)
            Me.Controls.Add(Me.gbYear)
            Me.Controls.Add(Me.gbBranch)
            Me.Controls.Add(Me.BttnAceptar)
            Me.Name = "frmStatisticsBySupplierCustomerItinerary"
            Me.Size = New System.Drawing.Size(486, 321)
            Me.Controls.SetChildIndex(Me.BttnAceptar, 0)
            Me.Controls.SetChildIndex(Me.gbBranch, 0)
            Me.Controls.SetChildIndex(Me.gbYear, 0)
            Me.Controls.SetChildIndex(Me.gbCoin, 0)
            Me.Controls.SetChildIndex(Me.gbCustomer, 0)
            Me.gbCoin.ResumeLayout(False)
            Me.gbYear.ResumeLayout(False)
            CType(Me.nudYear, System.ComponentModel.ISupportInitialize).EndInit()
            Me.gbBranch.ResumeLayout(False)
            Me.gbCustomer.ResumeLayout(False)
            Me.gbCustomer.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

#End Region

#Region " Variables "

        Private vInitialDate As DateTime
        Private vFinalDate As DateTime
        Private vBranchId As Integer
        Private vCustomerId As Integer
        Private objCustomer As Customer.clsCustomer
        Private objParameters As Collection
        Private frmPrim As frmMain

#End Region

#Region " Events "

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

        Private Sub FrmStatisticBySupplierRuta_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Call mListTravelAgencyBranches()
            Me.nudYear.Value = Now().Year
            'frmPrim = Me.ParentForm
        End Sub

        Private Sub chkAllBranch_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkAllBranch.CheckedChanged
            Me.cboBranch.Enabled = Not Me.chkAllBranch.Checked
        End Sub

        Private Sub chkAllCustomer_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAllCustomer.CheckedChanged
            Me.txtCustomer.Enabled = Not Me.chkAllCustomer.Checked
            Me.btnInitialCustomer.Enabled = Not Me.chkAllCustomer.Checked
        End Sub

        Private Sub txtCustomer_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtCustomer.Leave
            Dim objCustomer As Customer.clsCustomer
            'frmPrim = Me.ParentForm

            If Len(txtCustomer.Text) > 2 Then
                objCustomer = New Customer.clsCustomer
                Try
                    With objCustomer
                        .UdlFileName = gstrBackOfficeUDLName
                        .ThirdParty.TravelAgencyBranchID = gintTravelAgencyBranchID
                        .ThirdParty.DocumentNumber = txtCustomer.Text
                        .ThirdParty.FirstName = "%"
                        .ThirdParty.LastName = "%"
                        If .Load() Then
                            txtCustomer.Text = objCustomer.ThirdParty.DocumentNumber
                            txtCustomer.Tag = objCustomer.ThirdParty.ID
                            lblCustomerName.Text =  IIf(objCustomer.ThirdParty.DocumentTypeID <> 4, objCustomer.ThirdParty.FirstName & " " & objCustomer.ThirdParty.LastName, objCustomer.ThirdParty.FirstName)
                            vCustomerId = objCustomer.ID
                        End If
                    End With
                Catch ex As Exception
                    objCustomer = Nothing
                End Try

            Else
                txtCustomer.Tag = ""

            End If
        End Sub

        Private Sub btnInitialCustomer_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnInitialCustomer.Click
            Dim ofrmSearch As New frmCustomerSearch
            Const Customer As Integer = 1

            ofrmSearch.ThirdPartyTypeID = Customer
            ofrmSearch.SearchName = "Buscar Cliente"
            ofrmSearch.ShowDialog()

            If ofrmSearch.OK Then
                objCustomer = ofrmSearch.Customer
                txtCustomer.Text = objCustomer.ThirdParty.DocumentNumber
                lblCustomerName.Text =  IIf(objCustomer.ThirdParty.DocumentTypeID <> 4, objCustomer.ThirdParty.FirstName & " " & objCustomer.ThirdParty.LastName, objCustomer.ThirdParty.FirstName)
                txtCustomer.Tag = objCustomer.ThirdParty.ID
            End If

            ofrmSearch = Nothing
        End Sub

        Private Sub BttnAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BttnAceptar.Click

            vInitialDate = New System.DateTime(Me.nudYear.Value, 1, 1)
            vFinalDate = New System.DateTime(Me.nudYear.Value, 12, 31)

            If Me.chkAllBranch.Checked Then
                vBranchId = 0
            Else
                vBranchId = Me.cboBranch.SelectedValue
            End If

            If Me.chkAllCustomer.Checked Then
                vCustomerId = 0
            Else
                vCustomerId = Me.txtCustomer.Tag
            End If

            Me.Cursor = System.Windows.Forms.Cursors.WaitCursor

            Try
                Dim objDatabase As New DataBaseCompV2.clsDbOperation

                objDatabase.SPName = "sp_ReadInvoiceDetail"

                Dim strNomInforme As String
                strNomInforme = "\Reports\Statistics\rptStatisticsBySupplerCustomerItineray.rpt"

                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
                objParameters = New Collection

                AddParameter("@InitialDate", DbType.DateTime, vInitialDate, ParameterDirection.Input)
                AddParameter("@FinalDate", DbType.DateTime, vFinalDate, ParameterDirection.Input)
                AddParameter("@TravelAgencyBranchId", DbType.Int32, vBranchId, ParameterDirection.Input)
                AddParameter("@cusThirdPartyId", DbType.Int32, vCustomerId, ParameterDirection.Input)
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

       


#End Region

#Region " Functions & Procedures "

        Private Sub mListTravelAgencyBranches()
            Dim objTravelAgencyBranches As New TravelAgencies.clsTravelAgencyBranches
            Dim dsTravelAgencyBranches As DataSet
            Dim intIndex As Integer

            Try
                objTravelAgencyBranches.UdlFileName = gstrBackOfficeUDLName
                objTravelAgencyBranches.AgencyID = gintTravelAgencyID
                objTravelAgencyBranches.Name = "%"

                dsTravelAgencyBranches = objTravelAgencyBranches.List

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

        Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
            Dim oParam = New SqlClient.SqlParameter
            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)
        End Function

#End Region

    End Class

End Namespace
