Imports CrystalDecisions.CrystalReports.Engine
Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.IO

Namespace Reports
    Public Class frmCustomerSalesByCCenter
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
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents txtCustomerName As System.Windows.Forms.TextBox
        Friend WithEvents optAllCCenter As System.Windows.Forms.RadioButton
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents txtCustomerDocument As System.Windows.Forms.TextBox
        Friend WithEvents fraCustomer As System.Windows.Forms.GroupBox
        Friend WithEvents cboCostCenter As System.Windows.Forms.ComboBox
        Friend WithEvents optCostCenter As System.Windows.Forms.RadioButton
        Friend WithEvents Label3 As System.Windows.Forms.Label
        Friend WithEvents Label4 As System.Windows.Forms.Label
        Friend WithEvents cmdok As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents fraCCenter As System.Windows.Forms.GroupBox
        Friend WithEvents dtpFrom As System.Windows.Forms.DateTimePicker
        Friend WithEvents dtpto As System.Windows.Forms.DateTimePicker
        Friend WithEvents cmdSearchCustomer As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents lblCoin As System.Windows.Forms.Label
        Friend WithEvents cboCoin As System.Windows.Forms.ComboBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmCustomerSalesByCCenter))
        Me.Label1 = New IntegraMenuUserC.uscLabel()
        Me.txtCustomerDocument = New System.Windows.Forms.TextBox()
        Me.txtCustomerName = New System.Windows.Forms.TextBox()
        Me.cmdSearchCustomer = New IntegraMenuUserC.uscIntegraBoton()
        Me.cboCostCenter = New System.Windows.Forms.ComboBox()
        Me.optCostCenter = New System.Windows.Forms.RadioButton()
        Me.optAllCCenter = New System.Windows.Forms.RadioButton()
        Me.Label2 = New IntegraMenuUserC.uscLabel()
        Me.dtpFrom = New System.Windows.Forms.DateTimePicker()
        Me.dtpto = New System.Windows.Forms.DateTimePicker()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.lblCoin = New IntegraMenuUserC.uscLabel()
        Me.cboCoin = New System.Windows.Forms.ComboBox()
        Me.fraCustomer = New System.Windows.Forms.GroupBox()
        Me.fraCCenter = New System.Windows.Forms.GroupBox()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.Label4 = New IntegraMenuUserC.uscLabel()
        Me.Label3 = New IntegraMenuUserC.uscLabel()
        Me.cmdok = New IntegraMenuUserC.uscIntegraBoton()
        Me.GroupBox1.SuspendLayout
        Me.fraCustomer.SuspendLayout
        Me.fraCCenter.SuspendLayout
        Me.GroupBox2.SuspendLayout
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
        'Label1
        '
        Me.Label1.AutoSize = true
        Me.Label1.Location = New System.Drawing.Point(16, 32)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(62, 13)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Documento"
        '
        'txtCustomerDocument
        '
        Me.txtCustomerDocument.Location = New System.Drawing.Point(87, 32)
        Me.txtCustomerDocument.MaxLength = 20
        Me.txtCustomerDocument.Name = "txtCustomerDocument"
        Me.txtCustomerDocument.Size = New System.Drawing.Size(129, 20)
        Me.txtCustomerDocument.TabIndex = 1
        '
        'txtCustomerName
        '
        Me.txtCustomerName.Location = New System.Drawing.Point(19, 73)
        Me.txtCustomerName.Name = "txtCustomerName"
        Me.txtCustomerName.ReadOnly = true
        Me.txtCustomerName.Size = New System.Drawing.Size(227, 20)
        Me.txtCustomerName.TabIndex = 2
        '
        'cmdSearchCustomer
        '
        Me.cmdSearchCustomer.Location = New System.Drawing.Point(222, 32)
        Me.cmdSearchCustomer.Name = "cmdSearchCustomer"
        Me.cmdSearchCustomer.Size = New System.Drawing.Size(24, 20)
        Me.cmdSearchCustomer.TabIndex = 3
        Me.cmdSearchCustomer.Text = "..."
        '
        'cboCostCenter
        '
        Me.cboCostCenter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboCostCenter.Enabled = false
        Me.cboCostCenter.Location = New System.Drawing.Point(16, 83)
        Me.cboCostCenter.Name = "cboCostCenter"
        Me.cboCostCenter.Size = New System.Drawing.Size(227, 21)
        Me.cboCostCenter.TabIndex = 5
        '
        'optCostCenter
        '
        Me.optCostCenter.AutoSize = true
        Me.optCostCenter.Location = New System.Drawing.Point(16, 58)
        Me.optCostCenter.Name = "optCostCenter"
        Me.optCostCenter.Size = New System.Drawing.Size(138, 17)
        Me.optCostCenter.TabIndex = 6
        Me.optCostCenter.Text = "Centro Costo Especifico"
        '
        'optAllCCenter
        '
        Me.optAllCCenter.AutoSize = true
        Me.optAllCCenter.Checked = true
        Me.optAllCCenter.Location = New System.Drawing.Point(16, 28)
        Me.optAllCCenter.Name = "optAllCCenter"
        Me.optAllCCenter.Size = New System.Drawing.Size(155, 17)
        Me.optAllCCenter.TabIndex = 7
        Me.optAllCCenter.TabStop = true
        Me.optAllCCenter.Text = "Todos los Centros de Costo"
        '
        'Label2
        '
        Me.Label2.AutoSize = true
        Me.Label2.Location = New System.Drawing.Point(16, 56)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(79, 13)
        Me.Label2.TabIndex = 8
        Me.Label2.Text = "Nombre Cliente"
        '
        'dtpFrom
        '
        Me.dtpFrom.CustomFormat = "dd/MM/yyyy"
        Me.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpFrom.Location = New System.Drawing.Point(104, 26)
        Me.dtpFrom.Name = "dtpFrom"
        Me.dtpFrom.Size = New System.Drawing.Size(120, 20)
        Me.dtpFrom.TabIndex = 9
        Me.dtpFrom.Value = New Date(2007, 1, 10, 0, 0, 0, 0)
        '
        'dtpto
        '
        Me.dtpto.CustomFormat = "dd/MM/yyyy"
        Me.dtpto.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpto.Location = New System.Drawing.Point(104, 52)
        Me.dtpto.Name = "dtpto"
        Me.dtpto.Size = New System.Drawing.Size(120, 20)
        Me.dtpto.TabIndex = 10
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.fraCCenter)
        Me.GroupBox1.Controls.Add(Me.lblCoin)
        Me.GroupBox1.Controls.Add(Me.cboCoin)
        Me.GroupBox1.Controls.Add(Me.fraCustomer)
        Me.GroupBox1.Controls.Add(Me.GroupBox2)
        Me.GroupBox1.Location = New System.Drawing.Point(4, 68)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(269, 386)
        Me.GroupBox1.TabIndex = 11
        Me.GroupBox1.TabStop = false
        Me.GroupBox1.Text = "Criterios de Busqueda"
        '
        'lblCoin
        '
        Me.lblCoin.AutoSize = true
        Me.lblCoin.Location = New System.Drawing.Point(21, 352)
        Me.lblCoin.Name = "lblCoin"
        Me.lblCoin.Size = New System.Drawing.Size(46, 13)
        Me.lblCoin.TabIndex = 16
        Me.lblCoin.Text = "Moneda"
        '
        'cboCoin
        '
        Me.cboCoin.Location = New System.Drawing.Point(115, 347)
        Me.cboCoin.Name = "cboCoin"
        Me.cboCoin.Size = New System.Drawing.Size(136, 21)
        Me.cboCoin.TabIndex = 15
        '
        'fraCustomer
        '
        Me.fraCustomer.Controls.Add(Me.cmdSearchCustomer)
        Me.fraCustomer.Controls.Add(Me.Label2)
        Me.fraCustomer.Controls.Add(Me.txtCustomerDocument)
        Me.fraCustomer.Controls.Add(Me.txtCustomerName)
        Me.fraCustomer.Controls.Add(Me.Label1)
        Me.fraCustomer.Location = New System.Drawing.Point(5, 30)
        Me.fraCustomer.Name = "fraCustomer"
        Me.fraCustomer.Size = New System.Drawing.Size(256, 99)
        Me.fraCustomer.TabIndex = 11
        Me.fraCustomer.TabStop = false
        Me.fraCustomer.Text = "Selección de Cliente"
        '
        'fraCCenter
        '
        Me.fraCCenter.Controls.Add(Me.optCostCenter)
        Me.fraCCenter.Controls.Add(Me.cboCostCenter)
        Me.fraCCenter.Controls.Add(Me.optAllCCenter)
        Me.fraCCenter.Location = New System.Drawing.Point(5, 227)
        Me.fraCCenter.Name = "fraCCenter"
        Me.fraCCenter.Size = New System.Drawing.Size(256, 113)
        Me.fraCCenter.TabIndex = 0
        Me.fraCCenter.TabStop = false
        Me.fraCCenter.Text = "Selección Centro de Costo"
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.dtpFrom)
        Me.GroupBox2.Controls.Add(Me.dtpto)
        Me.GroupBox2.Controls.Add(Me.Label4)
        Me.GroupBox2.Controls.Add(Me.Label3)
        Me.GroupBox2.Location = New System.Drawing.Point(5, 139)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(256, 80)
        Me.GroupBox2.TabIndex = 14
        Me.GroupBox2.TabStop = false
        Me.GroupBox2.Text = "Selección de Fechas"
        '
        'Label4
        '
        Me.Label4.AutoSize = true
        Me.Label4.Location = New System.Drawing.Point(16, 52)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(38, 13)
        Me.Label4.TabIndex = 13
        Me.Label4.Text = "Hasta:"
        '
        'Label3
        '
        Me.Label3.AutoSize = true
        Me.Label3.Location = New System.Drawing.Point(16, 32)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(77, 13)
        Me.Label3.TabIndex = 12
        Me.Label3.Text = "Ventas Desde:"
        '
        'cmdok
        '
        Me.cmdok.Location = New System.Drawing.Point(190, 451)
        Me.cmdok.Name = "cmdok"
        Me.cmdok.Size = New System.Drawing.Size(75, 23)
        Me.cmdok.TabIndex = 12
        Me.cmdok.Text = "Aceptar"
        '
        'frmCustomerSalesByCCenter
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.Controls.Add(Me.cmdok)
        Me.Controls.Add(Me.GroupBox1)
        Me.Name = "frmCustomerSalesByCCenter"
        Me.Size = New System.Drawing.Size(277, 477)
        Me.Controls.SetChildIndex(Me.GroupBox1, 0)
        Me.Controls.SetChildIndex(Me.cmdok, 0)
        Me.GroupBox1.ResumeLayout(false)
        Me.GroupBox1.PerformLayout
        Me.fraCustomer.ResumeLayout(false)
        Me.fraCustomer.PerformLayout
        Me.fraCCenter.ResumeLayout(false)
        Me.fraCCenter.PerformLayout
        Me.GroupBox2.ResumeLayout(false)
        Me.GroupBox2.PerformLayout
        Me.ResumeLayout(false)

End Sub

#End Region

        Public CustomerId As Integer
        Private frmPrim As frmMain
        Private objParameters As Collection
        Private LocalCoin() As Boolean

        Private Sub cmdok_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdok.Click

            Dim objDatabase As New DataBaseCompV2.clsDbOperation

            objDatabase.SPName = "sp_ReadInvoiceDetail"

            Dim strNomInforme As String
            strNomInforme = "rptCustomerSalesByCCenter.rpt"

            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            objParameters = New Collection

            If Me.txtCustomerDocument.Tag = Nothing Then
                MessageBox.Show("Debe seleccionar un cliente valido", "Centros de Costo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            AddParameter("@cusThirdPartyId", DbType.Int32, Me.txtCustomerDocument.Tag, ParameterDirection.Input)
            AddParameter("@InitialDate", DbType.DateTime, Me.dtpFrom.Value, ParameterDirection.Input)
            AddParameter("@FinalDate", DbType.DateTime, Me.dtpto.Value, ParameterDirection.Input)
            AddParameter("@ShowItineraryClass", DbType.Boolean, True, ParameterDirection.Input)

            If optCostCenter.Checked Then
                AddParameter("@CustomerCenterCostId", DbType.Int32, Me.cboCostCenter.SelectedValue, ParameterDirection.Input)
            End If

            If objDatabase.ExecuteSP(objParameters) Then

                Dim dsClientesCC As DataSet
                dsClientesCC = objDatabase.Dataset

                Dim rptReport As New Integra_Report.Integra_report.ReportDocument
                Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table

                rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Customer\" & strNomInforme)
                rptReport.SetParameterValue("InitialDate", Me.dtpFrom.Value)
                rptReport.SetParameterValue("FinalDate", Me.dtpto.Value)
                rptReport.SetParameterValue("Coin", cboCoin.Text)
                rptReport.SetParameterValue("Agency", gstrtravelAgencyName)

                tbCurrent = rptReport.Database.Tables(0)
                tbCurrent.SetDataSource(dsClientesCC.Tables(0))

                Dim objfrmReportView As frmReportView
                objfrmReportView = New frmReportView
                ' objfrmReportView.Tittle = me.tittle
                objfrmReportView.Source = rptReport
                objfrmReportView.WindowState = FormWindowState.Maximized

                objfrmReportView.Show()
                objfrmReportView = Nothing

                dsClientesCC = Nothing

            Else
                MsgBox("Error al generar el reporte " &
                        objDatabase.ErrorNumber.ToString &
                        objDatabase.ErrorDescription)
            End If
        End Sub

        Private Sub txtCustomerDocument_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtCustomerDocument.Leave
            Dim objCustomer As Customer.clsCustomer
            'frmPrim = Me.ParentForm

            If Len(txtCustomerDocument.Text) > 2 Then
                objCustomer = New Customer.clsCustomer
                Try
                    With objCustomer
                        .UdlFileName = gstrBackOfficeUDLName
                        .ThirdParty.TravelAgencyBranchID = gintTravelAgencyBranchID
                        .ThirdParty.DocumentNumber = txtCustomerDocument.Text
                        .ThirdParty.FirstName = "%"
                        .ThirdParty.LastName = "%"
                        If .Load() Then
                            If Not objCustomer.HCostCenter Then
                                MessageBox.Show("El Cliente no maneja centros de costo", "Centros de Costo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                CustomerId = 0
                                txtCustomerDocument.Tag = ""
                            Else
                                txtCustomerDocument.Tag = objCustomer.ThirdParty.ID
                                txtCustomerName.Text =  IIf(objCustomer.ThirdParty.DocumentTypeID <> 4, objCustomer.ThirdParty.FirstName & " " & objCustomer.ThirdParty.LastName, objCustomer.ThirdParty.FirstName)
                                CustomerId = objCustomer.ID
                                LoadCustomerCCenter()
                            End If

                        End If
                    End With
                Catch ex As Exception
                    objCustomer = Nothing
                End Try

            Else
                txtCustomerDocument.Tag = ""

            End If
        End Sub

        Private Sub cmdSearchCustomer_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSearchCustomer.Click
            ShowCustomerSearchForm()
        End Sub

        Private Sub ShowCustomerSearchForm()
            Dim ofrmSearch As New frmCustomerSearch
            Dim bLoadCCenter As Boolean
            Dim objCustomer As Customer.clsCustomer

            Const CUSTOMER As Integer = 1
            ofrmSearch.ThirdPartyTypeID = CUSTOMER
            ofrmSearch.ShowDialog()

            If ofrmSearch.OK Then
                objCustomer = ofrmSearch.Customer

                If Not CBool(objCustomer.HCostCenter) Then
                    MessageBox.Show("El cliente no maneja centros de costo", "Cliente", MessageBoxButtons.OK)
                    txtCustomerName.Text = ""
                    txtCustomerDocument.Tag = ""
                    CustomerId = 0
                    txtCustomerDocument.Text = ""
                Else
                    txtCustomerDocument.Tag = objCustomer.ThirdParty.ID
                    txtCustomerDocument.Text = objCustomer.ThirdParty.DocumentNumber
                    txtCustomerName.Text =  IIf(objCustomer.ThirdParty.DocumentTypeID <> 4, objCustomer.ThirdParty.FirstName & " " & objCustomer.ThirdParty.LastName, objCustomer.ThirdParty.FirstName)
                    CustomerId = objCustomer.ID
                    LoadCustomerCCenter()
                End If
            End If
            ofrmSearch = Nothing
        End Sub

        Private Function LoadCustomerCCenter()
            Dim CCostcenter As New Customer.clsCustomerCenterCost
            Dim dsCCostCenter As DataSet
            CCostcenter.UdlFileName = gstrBackOfficeUDLName
            CCostcenter.CustomerID = Me.CustomerId
            dsCCostCenter = CCostcenter.List

            If dsCCostCenter.Tables.Count > 0 Then
                cboCostCenter.DataSource = dsCCostCenter.Tables(0)
                cboCostCenter.ValueMember = "ID"
                cboCostCenter.DisplayMember = "Name"
                cboCostCenter.Refresh()
            End If

        End Function

        Private Sub optCostCenter_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles optCostCenter.CheckedChanged
            If optCostCenter.Checked Then
                cboCostCenter.Enabled = True
            Else
                cboCostCenter.Enabled = False
            End If
        End Sub



        Private Sub frmCustomerSalesByCCenter_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            'frmPrim = Me.ParentForm
            gTlbDeActivatedEdition()
            gTlbDeActivateNavigation()
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
            gTlbSaveToolBarState(Me.Name)
            Me.dtpFrom.Value = Now
            Me.dtpto.Value = Now

            Call LoadCoins()
        End Sub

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

    End Class
End Namespace

