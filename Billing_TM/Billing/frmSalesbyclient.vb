Imports DB_Component_V2
Imports CrystalDecisions.CrystalReports.Engine
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.IO

Namespace Billing_IO
    Public Class frmSalesbyclient
        Inherits IntegraMenuUserC.ucIntegraBase
        Public Event Desechar(ByVal TagID As Integer)



        Dim IdCustomer As Integer
        Dim IdSupplier As Integer
        Dim FecIni As Date
        Dim FecFin As Date
        Private objDatabase As DataBaseCompV2.clsDbOperation
        Private objParameters As Collection
        Private frmPrim As frmMain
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
        Friend WithEvents grpBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents lblNameCustomer As System.Windows.Forms.Label
        Friend WithEvents txtCustomer As System.Windows.Forms.TextBox
        Friend WithEvents lblCustomer As System.Windows.Forms.Label
        Friend WithEvents rdbtnAllCustomer As System.Windows.Forms.RadioButton
        Friend WithEvents rdbtnOneCustomer As System.Windows.Forms.RadioButton
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents grpBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents btnAceptar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
        Friend WithEvents btnFindCustomer As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents rdbtnOnersupplier As System.Windows.Forms.RadioButton
        Friend WithEvents rdbtnAllSupplier As System.Windows.Forms.RadioButton
        Friend WithEvents lblSupplier As System.Windows.Forms.Label
        Friend WithEvents txtSupplier As System.Windows.Forms.TextBox
        Friend WithEvents btnFindSupplier As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents lblNameSupplier As System.Windows.Forms.Label
        Friend WithEvents dtpFecFin As System.Windows.Forms.DateTimePicker
        Friend WithEvents dtpFecIni As System.Windows.Forms.DateTimePicker
        Friend WithEvents lblCoin As System.Windows.Forms.Label
        Friend WithEvents cboCoin As System.Windows.Forms.ComboBox
        Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmSalesbyclient))
        Me.grpBox1 = New System.Windows.Forms.GroupBox()
        Me.Label2 = New IntegraMenuUserC.uscLabel()
        Me.dtpFecIni = New System.Windows.Forms.DateTimePicker()
        Me.Label1 = New IntegraMenuUserC.uscLabel()
        Me.dtpFecFin = New System.Windows.Forms.DateTimePicker()
        Me.lblNameCustomer = New IntegraMenuUserC.uscLabel()
        Me.btnFindCustomer = New IntegraMenuUserC.uscIntegraBoton()
        Me.txtCustomer = New System.Windows.Forms.TextBox()
        Me.lblCustomer = New IntegraMenuUserC.uscLabel()
        Me.rdbtnAllCustomer = New System.Windows.Forms.RadioButton()
        Me.rdbtnOneCustomer = New System.Windows.Forms.RadioButton()
        Me.grpBox2 = New System.Windows.Forms.GroupBox()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.rdbtnOnersupplier = New System.Windows.Forms.RadioButton()
        Me.rdbtnAllSupplier = New System.Windows.Forms.RadioButton()
        Me.lblSupplier = New IntegraMenuUserC.uscLabel()
        Me.txtSupplier = New System.Windows.Forms.TextBox()
        Me.btnFindSupplier = New IntegraMenuUserC.uscIntegraBoton()
        Me.lblNameSupplier = New IntegraMenuUserC.uscLabel()
        Me.btnAceptar = New IntegraMenuUserC.uscIntegraBoton()
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.lblCoin = New IntegraMenuUserC.uscLabel()
        Me.cboCoin = New System.Windows.Forms.ComboBox()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.grpBox1.SuspendLayout
        Me.grpBox2.SuspendLayout
        Me.GroupBox1.SuspendLayout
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
        'grpBox1
        '
        Me.grpBox1.Controls.Add(Me.Label2)
        Me.grpBox1.Controls.Add(Me.dtpFecIni)
        Me.grpBox1.Controls.Add(Me.Label1)
        Me.grpBox1.Controls.Add(Me.dtpFecFin)
        Me.grpBox1.Location = New System.Drawing.Point(4, 57)
        Me.grpBox1.Name = "grpBox1"
        Me.grpBox1.Size = New System.Drawing.Size(359, 52)
        Me.grpBox1.TabIndex = 0
        Me.grpBox1.TabStop = false
        Me.grpBox1.Text = "Incluir Ventas "
        '
        'Label2
        '
        Me.Label2.AutoSize = true
        Me.Label2.Location = New System.Drawing.Point(16, 22)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(44, 13)
        Me.Label2.TabIndex = 16
        Me.Label2.Text = "Desde :"
        '
        'dtpFecIni
        '
        Me.dtpFecIni.CustomFormat = "dd/MM/yyyy"
        Me.dtpFecIni.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpFecIni.Location = New System.Drawing.Point(64, 22)
        Me.dtpFecIni.Name = "dtpFecIni"
        Me.dtpFecIni.Size = New System.Drawing.Size(96, 20)
        Me.dtpFecIni.TabIndex = 1
        '
        'Label1
        '
        Me.Label1.AutoSize = true
        Me.Label1.Location = New System.Drawing.Point(176, 22)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(41, 13)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Hasta :"
        '
        'dtpFecFin
        '
        Me.dtpFecFin.CustomFormat = "dd/MM/yyyy"
        Me.dtpFecFin.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpFecFin.Location = New System.Drawing.Point(224, 22)
        Me.dtpFecFin.Name = "dtpFecFin"
        Me.dtpFecFin.Size = New System.Drawing.Size(96, 20)
        Me.dtpFecFin.TabIndex = 2
        '
        'lblNameCustomer
        '
        Me.lblNameCustomer.Location = New System.Drawing.Point(16, 68)
        Me.lblNameCustomer.Name = "lblNameCustomer"
        Me.lblNameCustomer.Size = New System.Drawing.Size(304, 21)
        Me.lblNameCustomer.TabIndex = 15
        Me.lblNameCustomer.Visible = false
        '
        'btnFindCustomer
        '
        Me.btnFindCustomer.Location = New System.Drawing.Point(176, 45)
        Me.btnFindCustomer.Name = "btnFindCustomer"
        Me.btnFindCustomer.Size = New System.Drawing.Size(22, 19)
        Me.btnFindCustomer.TabIndex = 7
        Me.btnFindCustomer.Text = "..."
        Me.ToolTip1.SetToolTip(Me.btnFindCustomer, "Buscar Clientes")
        Me.btnFindCustomer.Visible = false
        '
        'txtCustomer
        '
        Me.txtCustomer.Location = New System.Drawing.Point(64, 45)
        Me.txtCustomer.Name = "txtCustomer"
        Me.txtCustomer.Size = New System.Drawing.Size(112, 20)
        Me.txtCustomer.TabIndex = 6
        Me.txtCustomer.Visible = false
        '
        'lblCustomer
        '
        Me.lblCustomer.AutoSize = true
        Me.lblCustomer.Location = New System.Drawing.Point(16, 45)
        Me.lblCustomer.Name = "lblCustomer"
        Me.lblCustomer.Size = New System.Drawing.Size(45, 13)
        Me.lblCustomer.TabIndex = 12
        Me.lblCustomer.Text = "Cliente :"
        Me.lblCustomer.Visible = false
        '
        'rdbtnAllCustomer
        '
        Me.rdbtnAllCustomer.AutoSize = true
        Me.rdbtnAllCustomer.Checked = true
        Me.rdbtnAllCustomer.Location = New System.Drawing.Point(16, 22)
        Me.rdbtnAllCustomer.Name = "rdbtnAllCustomer"
        Me.rdbtnAllCustomer.Size = New System.Drawing.Size(111, 17)
        Me.rdbtnAllCustomer.TabIndex = 4
        Me.rdbtnAllCustomer.TabStop = true
        Me.rdbtnAllCustomer.Text = "Todos los Clientes"
        '
        'rdbtnOneCustomer
        '
        Me.rdbtnOneCustomer.AutoSize = true
        Me.rdbtnOneCustomer.Location = New System.Drawing.Point(176, 22)
        Me.rdbtnOneCustomer.Name = "rdbtnOneCustomer"
        Me.rdbtnOneCustomer.Size = New System.Drawing.Size(73, 17)
        Me.rdbtnOneCustomer.TabIndex = 5
        Me.rdbtnOneCustomer.Text = "Un cliente"
        '
        'grpBox2
        '
        Me.grpBox2.Controls.Add(Me.rdbtnOneCustomer)
        Me.grpBox2.Controls.Add(Me.rdbtnAllCustomer)
        Me.grpBox2.Controls.Add(Me.lblCustomer)
        Me.grpBox2.Controls.Add(Me.txtCustomer)
        Me.grpBox2.Controls.Add(Me.btnFindCustomer)
        Me.grpBox2.Controls.Add(Me.lblNameCustomer)
        Me.grpBox2.Location = New System.Drawing.Point(4, 109)
        Me.grpBox2.Name = "grpBox2"
        Me.grpBox2.Size = New System.Drawing.Size(359, 99)
        Me.grpBox2.TabIndex = 3
        Me.grpBox2.TabStop = false
        Me.grpBox2.Text = "Selección Cliente"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.rdbtnOnersupplier)
        Me.GroupBox1.Controls.Add(Me.rdbtnAllSupplier)
        Me.GroupBox1.Controls.Add(Me.lblSupplier)
        Me.GroupBox1.Controls.Add(Me.txtSupplier)
        Me.GroupBox1.Controls.Add(Me.btnFindSupplier)
        Me.GroupBox1.Controls.Add(Me.lblNameSupplier)
        Me.GroupBox1.Location = New System.Drawing.Point(4, 209)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(359, 106)
        Me.GroupBox1.TabIndex = 8
        Me.GroupBox1.TabStop = false
        Me.GroupBox1.Text = "Selección Proveedor"
        '
        'rdbtnOnersupplier
        '
        Me.rdbtnOnersupplier.AutoSize = true
        Me.rdbtnOnersupplier.Location = New System.Drawing.Point(184, 22)
        Me.rdbtnOnersupplier.Name = "rdbtnOnersupplier"
        Me.rdbtnOnersupplier.Size = New System.Drawing.Size(91, 17)
        Me.rdbtnOnersupplier.TabIndex = 10
        Me.rdbtnOnersupplier.Text = "Un Proveedor"
        '
        'rdbtnAllSupplier
        '
        Me.rdbtnAllSupplier.AutoSize = true
        Me.rdbtnAllSupplier.Checked = true
        Me.rdbtnAllSupplier.Location = New System.Drawing.Point(16, 22)
        Me.rdbtnAllSupplier.Name = "rdbtnAllSupplier"
        Me.rdbtnAllSupplier.Size = New System.Drawing.Size(134, 17)
        Me.rdbtnAllSupplier.TabIndex = 9
        Me.rdbtnAllSupplier.TabStop = true
        Me.rdbtnAllSupplier.Text = "Todos los Proveedores"
        '
        'lblSupplier
        '
        Me.lblSupplier.AutoSize = true
        Me.lblSupplier.Location = New System.Drawing.Point(16, 52)
        Me.lblSupplier.Name = "lblSupplier"
        Me.lblSupplier.Size = New System.Drawing.Size(62, 13)
        Me.lblSupplier.TabIndex = 12
        Me.lblSupplier.Text = "Proveedor :"
        Me.lblSupplier.Visible = false
        '
        'txtSupplier
        '
        Me.txtSupplier.Location = New System.Drawing.Point(80, 52)
        Me.txtSupplier.Name = "txtSupplier"
        Me.txtSupplier.Size = New System.Drawing.Size(96, 20)
        Me.txtSupplier.TabIndex = 11
        Me.txtSupplier.Visible = false
        '
        'btnFindSupplier
        '
        Me.btnFindSupplier.Location = New System.Drawing.Point(176, 52)
        Me.btnFindSupplier.Name = "btnFindSupplier"
        Me.btnFindSupplier.Size = New System.Drawing.Size(22, 19)
        Me.btnFindSupplier.TabIndex = 12
        Me.btnFindSupplier.Text = "..."
        Me.ToolTip1.SetToolTip(Me.btnFindSupplier, "Buscar Proveedores")
        Me.btnFindSupplier.Visible = false
        '
        'lblNameSupplier
        '
        Me.lblNameSupplier.Location = New System.Drawing.Point(17, 75)
        Me.lblNameSupplier.Name = "lblNameSupplier"
        Me.lblNameSupplier.Size = New System.Drawing.Size(304, 21)
        Me.lblNameSupplier.TabIndex = 15
        Me.lblNameSupplier.Visible = false
        '
        'btnAceptar
        '
        Me.btnAceptar.Location = New System.Drawing.Point(262, 378)
        Me.btnAceptar.Name = "btnAceptar"
        Me.btnAceptar.Size = New System.Drawing.Size(88, 21)
        Me.btnAceptar.TabIndex = 14
        Me.btnAceptar.Text = "Aceptar"
        '
        'lblCoin
        '
        Me.lblCoin.AutoSize = true
        Me.lblCoin.Location = New System.Drawing.Point(16, 22)
        Me.lblCoin.Name = "lblCoin"
        Me.lblCoin.Size = New System.Drawing.Size(46, 13)
        Me.lblCoin.TabIndex = 18
        Me.lblCoin.Text = "Moneda"
        '
        'cboCoin
        '
        Me.cboCoin.Location = New System.Drawing.Point(80, 22)
        Me.cboCoin.Name = "cboCoin"
        Me.cboCoin.Size = New System.Drawing.Size(120, 21)
        Me.cboCoin.TabIndex = 17
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.cboCoin)
        Me.GroupBox2.Controls.Add(Me.lblCoin)
        Me.GroupBox2.Location = New System.Drawing.Point(3, 316)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(359, 52)
        Me.GroupBox2.TabIndex = 19
        Me.GroupBox2.TabStop = false
        Me.GroupBox2.Text = "Seleccion de Moneda"
        '
        'frmSalesbyclient
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.btnAceptar)
        Me.Controls.Add(Me.grpBox2)
        Me.Controls.Add(Me.grpBox1)
        Me.Controls.Add(Me.GroupBox1)
        Me.Name = "frmSalesbyclient"
        Me.Size = New System.Drawing.Size(366, 404)
        Me.Controls.SetChildIndex(Me.GroupBox1, 0)
        Me.Controls.SetChildIndex(Me.grpBox1, 0)
        Me.Controls.SetChildIndex(Me.grpBox2, 0)
        Me.Controls.SetChildIndex(Me.btnAceptar, 0)
        Me.Controls.SetChildIndex(Me.GroupBox2, 0)
        Me.grpBox1.ResumeLayout(false)
        Me.grpBox1.PerformLayout
        Me.grpBox2.ResumeLayout(false)
        Me.grpBox2.PerformLayout
        Me.GroupBox1.ResumeLayout(false)
        Me.GroupBox1.PerformLayout
        Me.GroupBox2.ResumeLayout(false)
        Me.GroupBox2.PerformLayout
        Me.ResumeLayout(false)

End Sub

#End Region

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

        Private Sub rdbtnAllSupplier_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdbtnAllSupplier.CheckedChanged
            lblSupplier.Visible = False
            txtSupplier.Visible = False
            btnFindSupplier.Visible = False
            lblNameSupplier.Visible = False
        End Sub

        Private Sub rdbtnOnersupplier_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdbtnOnersupplier.CheckedChanged
            lblSupplier.Visible = True
            txtSupplier.Visible = True
            btnFindSupplier.Visible = True
            lblNameSupplier.Visible = True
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

        Private Sub btnFindSupplier_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFindSupplier.Click
            Dim objfrmSearchCustomer As New frmCustomerSearch
            Dim objSupplier As Suppliers.clsSuppliers

            objfrmSearchCustomer.SearchName = "Proveedores"
            objfrmSearchCustomer.ThirdPartyTypeID = 2
            objfrmSearchCustomer.LastName = False
            objfrmSearchCustomer.ShowDialog()

            If objfrmSearchCustomer.OK = True Then
                'lblSupplier.Tag = objfrmSearchCustomer.SupplierID
                txtSupplier.Text = objfrmSearchCustomer.Supplier.AmadeusIataCode
                objSupplier = objfrmSearchCustomer.Supplier
                lblSupplier.Tag = objSupplier.ThirdPartyID
                lblNameSupplier.Text = objfrmSearchCustomer.ThirdPartyName
                'mintThirdPartyID = objfrmSearchCustomer.Supplier.ThirdPartyID
                objfrmSearchCustomer = Nothing
            End If
        End Sub

        Private Sub btnAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAceptar.Click
            If rdbtnAllCustomer.Checked = True Then
                IdCustomer = 0
            Else
                IdCustomer = lblCustomer.Tag
            End If
            If rdbtnAllSupplier.Checked = True Then
                IdSupplier = 0
            Else
                IdSupplier = lblSupplier.Tag
            End If
            FecIni = dtpFecIni.Value
            FecFin = dtpFecFin.Value

            PrintSalesBycliente(IdCustomer, IdSupplier, FecIni, FecFin)
        End Sub

        Private Function PrintSalesBycliente(ByVal IdCustomer As Integer, ByVal IdSupplier As Integer, ByVal FecIni As Date, ByVal FecFin As Date)
            Dim objDatabase As New DataBaseCompV2.clsDbOperation

            objDatabase.SPName = "sp_ReadInvoiceDetail"

            Dim strNomInforme As String
            strNomInforme = "rptComprasCliente.rpt"

            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            objParameters = New Collection
            AddParameter("@cusThirdPartyId", DbType.Int32, IdCustomer, ParameterDirection.Input)
            AddParameter("@InitialDate", DbType.DateTime, FecIni, ParameterDirection.Input)
            AddParameter("@FinalDate", DbType.DateTime, FecFin, ParameterDirection.Input)
            AddParameter("@supThirdPartyId", DbType.Int32, IdSupplier, ParameterDirection.Input)
            AddParameter("@ShowItineraryClass", DbType.Boolean, True, ParameterDirection.Input)


            If objDatabase.ExecuteSP(objParameters) Then

                Dim dsClientes As DataSet
                dsClientes = objDatabase.Dataset

                Dim rptReport As New Integra_Report.Integra_report.ReportDocument
                Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table

                rptReport.Load((Directory.GetCurrentDirectory().ToString() & "\Reports") & "\Sales\" & strNomInforme)
                rptReport.SetParameterValue("InitialDate", FecIni)
                rptReport.SetParameterValue("FinalDate", FecFin)
                rptReport.SetParameterValue("Coin", cboCoin.Text)
                rptReport.SetParameterValue("Agency", gstrtravelAgencyName)

                tbCurrent = rptReport.Database.Tables(0)
                tbCurrent.SetDataSource(dsClientes.Tables(0))

                Dim objfrmReportView As frmReportView
                objfrmReportView = New frmReportView
                objfrmReportView.Tittle = Me.Tittle
                objfrmReportView.Source = rptReport
                objfrmReportView.WindowState = FormWindowState.Maximized

                objfrmReportView.Show()
                objfrmReportView = Nothing

                dsClientes = Nothing

            Else
                MsgBox("Error al generar el reporte " &
                        objDatabase.ErrorNumber.ToString &
                        objDatabase.ErrorDescription)
            End If

        End Function

        Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
            Dim oParam = New SqlClient.SqlParameter

            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)

        End Function




        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)

            Select Case intButtomIndex

                Case 10 'Salir

                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()

            End Select

        End Sub

        Private Sub frmSalesbyclient_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            'frmPrim = Me.ParentForm

            Call LoadCoins()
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

    End Class
End Namespace

