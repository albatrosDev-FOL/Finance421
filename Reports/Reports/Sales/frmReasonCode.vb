Imports Products
Imports CrystalDecisions.CrystalReports.Engine
Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.IO

Namespace Reports
    Public Class frmReasonCode
        Inherits IntegraMenuUserC.ucIntegraBase
        Public Event Desechar(ByVal TagID As Integer)


        Private frmPrim As frmMain
        Private objParameters As Collection
        Private mobjThridParty As ThirdParties.clsThirdParties
        Private objAccount As Accounts.clsAccounts

#Region " Código generado por el Diseñador de Windows Forms "

        Public Sub New()
            MyBase.New()

            'El Diseñador de Windows Forms requiere esta llamada.
            InitializeComponent()

            'Agregar cualquier inicialización después de la llamada a InitializeComponent()

        End Sub
#Region "Variables"

        Private mintRowCount As Integer
        Private oParams As Collection
        Private LocalCoin() As Boolean
        Private objCustomer As Customer.clsCustomer
        Private oTravelFile As New Billing.clsFile
        Private dsPaymentMethods As DataSet

#End Region

        'Form reemplaza a Dispose para limpiar la lista de componentes.
        Protected Overloads Overrides Sub Dispose(ByVal disposing As Boolean)
            If disposing Then
                If Not (components Is Nothing) Then
                    components.Dispose()
                End If
            End If
            MyBase.Dispose(disposing)
        End Sub

        'Requerido por el Diseñador de Windows Forms
        Private components As System.ComponentModel.IContainer

        'NOTA: el Diseñador de Windows Forms requiere el siguiente procedimiento
        'Puede modificarse utilizando el Diseñador de Windows Forms. 
        'No lo modifique con el editor de código.
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents Label3 As System.Windows.Forms.Label
        Friend WithEvents cboCoin As System.Windows.Forms.ComboBox
        Friend WithEvents txtCustomer As System.Windows.Forms.TextBox
        Friend WithEvents lblCustomer As System.Windows.Forms.Label
        Friend WithEvents cmdAccept As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents lblCoin As System.Windows.Forms.Label
        Friend WithEvents dtpInitialDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents dtpFinalDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents grbClassifiedby As System.Windows.Forms.GroupBox
        Friend WithEvents optReserve As System.Windows.Forms.RadioButton
        Friend WithEvents optCostCenter As System.Windows.Forms.RadioButton
        Friend WithEvents optReasonCode As System.Windows.Forms.RadioButton
        Friend WithEvents cmdCustomerSearch As IntegraMenuUserC.uscIntegraBoton
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmReasonCode))
        Me.txtCustomer = New System.Windows.Forms.TextBox()
        Me.dtpInitialDate = New System.Windows.Forms.DateTimePicker()
        Me.dtpFinalDate = New System.Windows.Forms.DateTimePicker()
        Me.lblCustomer = New IntegraMenuUserC.uscLabel()
        Me.Label2 = New IntegraMenuUserC.uscLabel()
        Me.Label3 = New IntegraMenuUserC.uscLabel()
        Me.grbClassifiedby = New System.Windows.Forms.GroupBox()
        Me.optReserve = New System.Windows.Forms.RadioButton()
        Me.optCostCenter = New System.Windows.Forms.RadioButton()
        Me.optReasonCode = New System.Windows.Forms.RadioButton()
        Me.cmdAccept = New IntegraMenuUserC.uscIntegraBoton()
        Me.cboCoin = New System.Windows.Forms.ComboBox()
        Me.lblCoin = New IntegraMenuUserC.uscLabel()
        Me.cmdCustomerSearch = New IntegraMenuUserC.uscIntegraBoton()
        Me.grbClassifiedby.SuspendLayout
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
        'txtCustomer
        '
        Me.txtCustomer.Location = New System.Drawing.Point(56, 73)
        Me.txtCustomer.Name = "txtCustomer"
        Me.txtCustomer.Size = New System.Drawing.Size(272, 20)
        Me.txtCustomer.TabIndex = 0
        '
        'dtpInitialDate
        '
        Me.dtpInitialDate.CustomFormat = "dd/MM/yyyy"
        Me.dtpInitialDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpInitialDate.Location = New System.Drawing.Point(56, 99)
        Me.dtpInitialDate.Name = "dtpInitialDate"
        Me.dtpInitialDate.Size = New System.Drawing.Size(144, 20)
        Me.dtpInitialDate.TabIndex = 1
        '
        'dtpFinalDate
        '
        Me.dtpFinalDate.CustomFormat = "dd/MM/yyyy"
        Me.dtpFinalDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpFinalDate.Location = New System.Drawing.Point(56, 125)
        Me.dtpFinalDate.Name = "dtpFinalDate"
        Me.dtpFinalDate.Size = New System.Drawing.Size(144, 20)
        Me.dtpFinalDate.TabIndex = 2
        '
        'lblCustomer
        '
        Me.lblCustomer.AutoSize = true
        Me.lblCustomer.Location = New System.Drawing.Point(12, 76)
        Me.lblCustomer.Name = "lblCustomer"
        Me.lblCustomer.Size = New System.Drawing.Size(39, 13)
        Me.lblCustomer.TabIndex = 3
        Me.lblCustomer.Text = "Cliente"
        '
        'Label2
        '
        Me.Label2.AutoSize = true
        Me.Label2.Location = New System.Drawing.Point(12, 103)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(38, 13)
        Me.Label2.TabIndex = 4
        Me.Label2.Text = "Desde"
        '
        'Label3
        '
        Me.Label3.AutoSize = true
        Me.Label3.Location = New System.Drawing.Point(12, 131)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(35, 13)
        Me.Label3.TabIndex = 5
        Me.Label3.Text = "Hasta"
        '
        'grbClassifiedby
        '
        Me.grbClassifiedby.Controls.Add(Me.optReserve)
        Me.grbClassifiedby.Controls.Add(Me.optCostCenter)
        Me.grbClassifiedby.Controls.Add(Me.optReasonCode)
        Me.grbClassifiedby.Location = New System.Drawing.Point(7, 151)
        Me.grbClassifiedby.Name = "grbClassifiedby"
        Me.grbClassifiedby.Size = New System.Drawing.Size(351, 104)
        Me.grbClassifiedby.TabIndex = 6
        Me.grbClassifiedby.TabStop = false
        Me.grbClassifiedby.Text = "Clasificado por:"
        '
        'optReserve
        '
        Me.optReserve.AutoSize = true
        Me.optReserve.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.optReserve.Location = New System.Drawing.Point(48, 72)
        Me.optReserve.Name = "optReserve"
        Me.optReserve.Size = New System.Drawing.Size(106, 17)
        Me.optReserve.TabIndex = 2
        Me.optReserve.Text = "Días de Reserva"
        '
        'optCostCenter
        '
        Me.optCostCenter.AutoSize = true
        Me.optCostCenter.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.optCostCenter.Location = New System.Drawing.Point(48, 48)
        Me.optCostCenter.Name = "optCostCenter"
        Me.optCostCenter.Size = New System.Drawing.Size(101, 17)
        Me.optCostCenter.TabIndex = 1
        Me.optCostCenter.Text = "Centro de Costo"
        '
        'optReasonCode
        '
        Me.optReasonCode.AutoSize = true
        Me.optReasonCode.Checked = true
        Me.optReasonCode.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.optReasonCode.Location = New System.Drawing.Point(48, 24)
        Me.optReasonCode.Name = "optReasonCode"
        Me.optReasonCode.Size = New System.Drawing.Size(90, 17)
        Me.optReasonCode.TabIndex = 0
        Me.optReasonCode.TabStop = true
        Me.optReasonCode.Text = "Reason Code"
        '
        'cmdAccept
        '
        Me.cmdAccept.Location = New System.Drawing.Point(286, 293)
        Me.cmdAccept.Name = "cmdAccept"
        Me.cmdAccept.Size = New System.Drawing.Size(72, 25)
        Me.cmdAccept.TabIndex = 7
        Me.cmdAccept.Text = "Confirmar"
        '
        'cboCoin
        '
        Me.cboCoin.Location = New System.Drawing.Point(66, 267)
        Me.cboCoin.Name = "cboCoin"
        Me.cboCoin.Size = New System.Drawing.Size(70, 21)
        Me.cboCoin.TabIndex = 9
        '
        'lblCoin
        '
        Me.lblCoin.AutoSize = true
        Me.lblCoin.Location = New System.Drawing.Point(12, 270)
        Me.lblCoin.Name = "lblCoin"
        Me.lblCoin.Size = New System.Drawing.Size(46, 13)
        Me.lblCoin.TabIndex = 10
        Me.lblCoin.Text = "Moneda"
        '
        'cmdCustomerSearch
        '
        Me.cmdCustomerSearch.Location = New System.Drawing.Point(334, 71)
        Me.cmdCustomerSearch.Name = "cmdCustomerSearch"
        Me.cmdCustomerSearch.Size = New System.Drawing.Size(24, 21)
        Me.cmdCustomerSearch.TabIndex = 11
        Me.cmdCustomerSearch.Text = "..."
        '
        'frmReasonCode
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.Controls.Add(Me.cmdCustomerSearch)
        Me.Controls.Add(Me.lblCoin)
        Me.Controls.Add(Me.cboCoin)
        Me.Controls.Add(Me.cmdAccept)
        Me.Controls.Add(Me.grbClassifiedby)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.lblCustomer)
        Me.Controls.Add(Me.dtpFinalDate)
        Me.Controls.Add(Me.dtpInitialDate)
        Me.Controls.Add(Me.txtCustomer)
        Me.Name = "frmReasonCode"
        Me.Size = New System.Drawing.Size(363, 321)
        Me.Controls.SetChildIndex(Me.txtCustomer, 0)
        Me.Controls.SetChildIndex(Me.dtpInitialDate, 0)
        Me.Controls.SetChildIndex(Me.dtpFinalDate, 0)
        Me.Controls.SetChildIndex(Me.lblCustomer, 0)
        Me.Controls.SetChildIndex(Me.Label2, 0)
        Me.Controls.SetChildIndex(Me.Label3, 0)
        Me.Controls.SetChildIndex(Me.grbClassifiedby, 0)
        Me.Controls.SetChildIndex(Me.cmdAccept, 0)
        Me.Controls.SetChildIndex(Me.cboCoin, 0)
        Me.Controls.SetChildIndex(Me.lblCoin, 0)
        Me.Controls.SetChildIndex(Me.cmdCustomerSearch, 0)
        Me.grbClassifiedby.ResumeLayout(false)
        Me.grbClassifiedby.PerformLayout
        Me.ResumeLayout(false)
        Me.PerformLayout

End Sub

#End Region
        Private Sub frmReasonCode_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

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

            Call LoadCoins()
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
                    ''frmPrim.tlbPrincipal.Buttons.Item(9).Enabled = True    'eliminar

                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()

            End Select

        End Sub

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
                        cboCoin.Items.Add(drCoin("IATACODE"))
                        ReDim Preserve LocalCoin(i)
                        LocalCoin(i) = drCoin("islocal")
                        i += 1
                    Loop
                    objDb = Nothing

                    For i = 0 To LocalCoin.GetUpperBound(0)
                        If LocalCoin(i) = True Then
                            cboCoin.SelectedIndex = i
                        End If
                    Next

                Else
                    MessageBox.Show("Imposible Traer listado de Monedas", "Listado Monedas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
            Catch ex As Exception
                MessageBox.Show("Imposible Traer listado de Monedas", "Listado Monedas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try

        End Sub

        Private Sub cmdAccept_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAccept.Click

            ShowReasonCodeReport()

        End Sub

        Private Function ShowReasonCodeReport()
            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            objDatabase.SPName = "sp_ReadInvoiceDetail"
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            objParameters = New Collection

            Dim strNomInforme As String
            If optReasonCode.Checked Then
                strNomInforme = "rptReasonByReason.rpt"
            End If
            If optCostCenter.Checked Then
                strNomInforme = "rptReasonByCenterC.rpt"
            End If
            If optReserve.Checked Then
                strNomInforme = "rptReasonByReserve.rpt"
            End If

            AddParameter("@cusThirdPartyId", DbType.Int32, Me.txtCustomer.Tag, ParameterDirection.Input)
            AddParameter("@InitialDate", DbType.DateTime, Me.dtpInitialDate.Value, ParameterDirection.Input)
            AddParameter("@FinalDate", DbType.DateTime, Me.dtpFinalDate.Value, ParameterDirection.Input)
            AddParameter("@ShowItinerary", DbType.Boolean, True, ParameterDirection.Input)

            If objDatabase.ExecuteSP(objParameters) Then

                Dim dsReasonCode As DataSet
                dsReasonCode = objDatabase.Dataset

                Dim rptReport As New Integra_Report.Integra_report.ReportDocument
                Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table

                rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Sales\" & strNomInforme)
                rptReport.SetParameterValue("InitialDate", Me.dtpInitialDate.Value)
                rptReport.SetParameterValue("FinalDate", Me.dtpFinalDate.Value)
                rptReport.SetParameterValue("Coin", cboCoin.Text)
                rptReport.SetParameterValue("Agency", gstrtravelAgencyName)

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

        End Function

        Private Sub cmdCustomerSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdCustomerSearch.Click
            ShowCustomerSearchForm()
        End Sub

        Private Sub ShowCustomerSearchForm()
            Dim ofrmSearch As New frmCustomerSearch
            Dim bLoadReasonCode As Boolean
            Dim bLoadCCenter As Boolean
            Dim bLoadEmployeeId As Boolean
            Const CUSTOMER As Integer = 1
            ofrmSearch.ThirdPartyTypeID = CUSTOMER
            ofrmSearch.ShowDialog()
            If ofrmSearch.OK Then
                objCustomer = ofrmSearch.Customer
                PopulateCustomer()
            End If
            ofrmSearch = Nothing
        End Sub

        Private Function PopulateCustomer()
            txtCustomer.Text = objCustomer.ThirdParty.DocumentNumber
            'txtCustomer.Text =  IIf(objCustomer.ThirdParty.DocumentTypeID <> 4, objCustomer.ThirdParty.FirstName & " " & objCustomer.ThirdParty.LastName, objCustomer.ThirdParty.FirstName)
            txtCustomer.Tag = objCustomer.ThirdParty.ID
            'Cargar caracteristicas de pago
            Call LoadPaymentCharacteristics()

        End Function

        Private Function LoadPaymentCharacteristics()
            If oTravelFile Is Nothing Then
                oTravelFile = New Billing.clsFile
            End If
            oTravelFile.UdlFileName = gstrBackOfficeUDLName
            oTravelFile.CustomerID = txtCustomer.Tag
            dsPaymentMethods = oTravelFile.LoadPaymentCharacteristics()
        End Function

        Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
            Dim oParam = New SqlClient.SqlParameter

            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)
        End Function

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
                            If Not objCustomer.HCostCenter Then
                                MessageBox.Show("El Cliente no maneja centros de costo", "Centros de Costo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                txtCustomer.Tag = ""
                            Else
                                txtCustomer.Tag = objCustomer.ThirdParty.ID
                            End If

                        End If
                    End With
                Catch ex As Exception
                    objCustomer = Nothing
                End Try

            Else
                txtCustomer.Tag = ""

            End If
        End Sub
    End Class
End Namespace
