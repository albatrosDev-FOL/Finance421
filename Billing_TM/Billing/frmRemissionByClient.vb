Imports CrystalDecisions.CrystalReports.Engine
Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.IO

Namespace Billing_IO
    Public Class frmRemissionByClient
        Inherits IntegraMenuUserC.ucIntegraBase
        Public Event Desechar(ByVal TagID As Integer)



        Dim IdCustomer As Integer
        Dim FecIni As Date
        Dim FecFin As Date
        Dim travelagencyBranch As Integer
        Private frmPrim As frmMain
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
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents dtpHasta As System.Windows.Forms.DateTimePicker
        Friend WithEvents dtpDesde As System.Windows.Forms.DateTimePicker
        Friend WithEvents lblHasta As IntegraMenuUserC.uscLabel
        Friend WithEvents lblDesde As IntegraMenuUserC.uscLabel
        Friend WithEvents rbTodosClientes As System.Windows.Forms.RadioButton
        Friend WithEvents rbCliente As System.Windows.Forms.RadioButton
        Friend WithEvents lblCliente As IntegraMenuUserC.uscLabel
        Friend WithEvents btnBuscarClientes As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents btnAceptar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtClientes As System.Windows.Forms.TextBox
        Friend WithEvents lblNombreCliente As IntegraMenuUserC.uscLabel
        Friend WithEvents GroupBox4 As System.Windows.Forms.GroupBox
        Friend WithEvents Label1 As IntegraMenuUserC.uscLabel
        Friend WithEvents CboAgency As System.Windows.Forms.ComboBox
        Friend WithEvents rbSucursal As System.Windows.Forms.RadioButton
        Friend WithEvents rbTodasSucursales As System.Windows.Forms.RadioButton
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmRemissionByClient))
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.lblDesde = New IntegraMenuUserC.uscLabel()
            Me.lblHasta = New IntegraMenuUserC.uscLabel()
            Me.dtpDesde = New System.Windows.Forms.DateTimePicker()
            Me.dtpHasta = New System.Windows.Forms.DateTimePicker()
            Me.GroupBox2 = New System.Windows.Forms.GroupBox()
            Me.lblNombreCliente = New IntegraMenuUserC.uscLabel()
            Me.btnBuscarClientes = New IntegraMenuUserC.uscIntegraBoton()
            Me.lblCliente = New IntegraMenuUserC.uscLabel()
            Me.txtClientes = New System.Windows.Forms.TextBox()
            Me.rbCliente = New System.Windows.Forms.RadioButton()
            Me.rbTodosClientes = New System.Windows.Forms.RadioButton()
            Me.btnAceptar = New IntegraMenuUserC.uscIntegraBoton()
            Me.GroupBox4 = New System.Windows.Forms.GroupBox()
            Me.rbSucursal = New System.Windows.Forms.RadioButton()
            Me.rbTodasSucursales = New System.Windows.Forms.RadioButton()
            Me.CboAgency = New System.Windows.Forms.ComboBox()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.GroupBox1.SuspendLayout()
            Me.GroupBox2.SuspendLayout()
            Me.GroupBox4.SuspendLayout()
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
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.lblDesde)
            Me.GroupBox1.Controls.Add(Me.lblHasta)
            Me.GroupBox1.Controls.Add(Me.dtpDesde)
            Me.GroupBox1.Controls.Add(Me.dtpHasta)
            Me.GroupBox1.Location = New System.Drawing.Point(4, 57)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(456, 56)
            Me.GroupBox1.TabIndex = 0
            Me.GroupBox1.TabStop = False
            Me.GroupBox1.Text = "Incluir Ventas"
            '
            'lblDesde
            '
            Me.lblDesde.AutoSize = True
            Me.lblDesde.Location = New System.Drawing.Point(21, 24)
            Me.lblDesde.Name = "lblDesde"
            Me.lblDesde.Size = New System.Drawing.Size(38, 13)
            Me.lblDesde.TabIndex = 3
            Me.lblDesde.Text = "Desde"
            '
            'lblHasta
            '
            Me.lblHasta.AutoSize = True
            Me.lblHasta.Location = New System.Drawing.Point(253, 24)
            Me.lblHasta.Name = "lblHasta"
            Me.lblHasta.Size = New System.Drawing.Size(38, 13)
            Me.lblHasta.TabIndex = 2
            Me.lblHasta.Text = "Hasta:"
            '
            'dtpDesde
            '
            Me.dtpDesde.CustomFormat = "dd/mm/aaaa"
            Me.dtpDesde.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
            Me.dtpDesde.Location = New System.Drawing.Point(96, 24)
            Me.dtpDesde.Name = "dtpDesde"
            Me.dtpDesde.Size = New System.Drawing.Size(96, 20)
            Me.dtpDesde.TabIndex = 1
            '
            'dtpHasta
            '
            Me.dtpHasta.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
            Me.dtpHasta.Location = New System.Drawing.Point(330, 24)
            Me.dtpHasta.Name = "dtpHasta"
            Me.dtpHasta.Size = New System.Drawing.Size(96, 20)
            Me.dtpHasta.TabIndex = 0
            '
            'GroupBox2
            '
            Me.GroupBox2.Controls.Add(Me.lblNombreCliente)
            Me.GroupBox2.Controls.Add(Me.btnBuscarClientes)
            Me.GroupBox2.Controls.Add(Me.lblCliente)
            Me.GroupBox2.Controls.Add(Me.txtClientes)
            Me.GroupBox2.Controls.Add(Me.rbCliente)
            Me.GroupBox2.Controls.Add(Me.rbTodosClientes)
            Me.GroupBox2.Location = New System.Drawing.Point(4, 203)
            Me.GroupBox2.Name = "GroupBox2"
            Me.GroupBox2.Size = New System.Drawing.Size(456, 80)
            Me.GroupBox2.TabIndex = 1
            Me.GroupBox2.TabStop = False
            Me.GroupBox2.Text = "Seleccion Cliente"
            '
            'lblNombreCliente
            '
            Me.lblNombreCliente.AutoSize = True
            Me.lblNombreCliente.Location = New System.Drawing.Point(236, 43)
            Me.lblNombreCliente.Name = "lblNombreCliente"
            Me.lblNombreCliente.Size = New System.Drawing.Size(0, 13)
            Me.lblNombreCliente.TabIndex = 5
            '
            'btnBuscarClientes
            '
            Me.btnBuscarClientes.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.btnBuscarClientes.Location = New System.Drawing.Point(198, 45)
            Me.btnBuscarClientes.Name = "btnBuscarClientes"
            Me.btnBuscarClientes.Size = New System.Drawing.Size(32, 21)
            Me.btnBuscarClientes.TabIndex = 4
            Me.btnBuscarClientes.Text = "..."
            Me.btnBuscarClientes.UseVisualStyleBackColor = False
            '
            'lblCliente
            '
            Me.lblCliente.AutoSize = True
            Me.lblCliente.Location = New System.Drawing.Point(21, 48)
            Me.lblCliente.Name = "lblCliente"
            Me.lblCliente.Size = New System.Drawing.Size(42, 13)
            Me.lblCliente.TabIndex = 3
            Me.lblCliente.Text = "Cliente:"
            '
            'txtClientes
            '
            Me.txtClientes.Location = New System.Drawing.Point(72, 45)
            Me.txtClientes.Name = "txtClientes"
            Me.txtClientes.Size = New System.Drawing.Size(120, 20)
            Me.txtClientes.TabIndex = 2
            '
            'rbCliente
            '
            Me.rbCliente.Location = New System.Drawing.Point(256, 24)
            Me.rbCliente.Name = "rbCliente"
            Me.rbCliente.Size = New System.Drawing.Size(136, 16)
            Me.rbCliente.TabIndex = 1
            Me.rbCliente.Text = "Un Cliente"
            '
            'rbTodosClientes
            '
            Me.rbTodosClientes.Checked = True
            Me.rbTodosClientes.Location = New System.Drawing.Point(24, 24)
            Me.rbTodosClientes.Name = "rbTodosClientes"
            Me.rbTodosClientes.Size = New System.Drawing.Size(168, 16)
            Me.rbTodosClientes.TabIndex = 0
            Me.rbTodosClientes.TabStop = True
            Me.rbTodosClientes.Text = "Todos los Clientes"
            '
            'btnAceptar
            '
            Me.btnAceptar.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.btnAceptar.Location = New System.Drawing.Point(373, 301)
            Me.btnAceptar.Name = "btnAceptar"
            Me.btnAceptar.Size = New System.Drawing.Size(71, 25)
            Me.btnAceptar.TabIndex = 3
            Me.btnAceptar.Text = "Aceptar"
            Me.btnAceptar.UseVisualStyleBackColor = False
            '
            'GroupBox4
            '
            Me.GroupBox4.Controls.Add(Me.rbSucursal)
            Me.GroupBox4.Controls.Add(Me.rbTodasSucursales)
            Me.GroupBox4.Controls.Add(Me.CboAgency)
            Me.GroupBox4.Controls.Add(Me.Label1)
            Me.GroupBox4.Location = New System.Drawing.Point(4, 114)
            Me.GroupBox4.Name = "GroupBox4"
            Me.GroupBox4.Size = New System.Drawing.Size(456, 88)
            Me.GroupBox4.TabIndex = 5
            Me.GroupBox4.TabStop = False
            Me.GroupBox4.Text = "Seleccion Sucursal"
            '
            'rbSucursal
            '
            Me.rbSucursal.Location = New System.Drawing.Point(256, 24)
            Me.rbSucursal.Name = "rbSucursal"
            Me.rbSucursal.Size = New System.Drawing.Size(136, 16)
            Me.rbSucursal.TabIndex = 3
            Me.rbSucursal.Text = "Una Sucursal"
            '
            'rbTodasSucursales
            '
            Me.rbTodasSucursales.Checked = True
            Me.rbTodasSucursales.Location = New System.Drawing.Point(24, 24)
            Me.rbTodasSucursales.Name = "rbTodasSucursales"
            Me.rbTodasSucursales.Size = New System.Drawing.Size(136, 16)
            Me.rbTodasSucursales.TabIndex = 2
            Me.rbTodasSucursales.TabStop = True
            Me.rbTodasSucursales.Text = "Todas las Sucursales"
            '
            'CboAgency
            '
            Me.CboAgency.Location = New System.Drawing.Point(74, 56)
            Me.CboAgency.Name = "CboAgency"
            Me.CboAgency.Size = New System.Drawing.Size(352, 21)
            Me.CboAgency.TabIndex = 1
            '
            'Label1
            '
            Me.Label1.AutoSize = True
            Me.Label1.Location = New System.Drawing.Point(16, 59)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(48, 13)
            Me.Label1.TabIndex = 0
            Me.Label1.Text = "Sucursal"
            '
            'frmRemissionByClient
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.GroupBox4)
            Me.Controls.Add(Me.btnAceptar)
            Me.Controls.Add(Me.GroupBox2)
            Me.Controls.Add(Me.GroupBox1)
            Me.Name = "frmRemissionByClient"
            Me.Size = New System.Drawing.Size(544, 389)
            Me.Controls.SetChildIndex(Me.GroupBox1, 0)
            Me.Controls.SetChildIndex(Me.GroupBox2, 0)
            Me.Controls.SetChildIndex(Me.btnAceptar, 0)
            Me.Controls.SetChildIndex(Me.GroupBox4, 0)
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            Me.GroupBox2.ResumeLayout(False)
            Me.GroupBox2.PerformLayout()
            Me.GroupBox4.ResumeLayout(False)
            Me.GroupBox4.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

#End Region

        Private Sub rbTodosClientes_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rbTodosClientes.CheckedChanged
            lblNombreCliente.Visible = False
            txtClientes.Visible = False
            btnBuscarClientes.Visible = False
            lblCliente.Visible = False

        End Sub

        Private Sub rbCliente_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rbCliente.CheckedChanged
            lblNombreCliente.Visible = True
            txtClientes.Visible = True
            btnBuscarClientes.Visible = True
            lblCliente.Visible = True
        End Sub

        Private Sub rbTodasSucursales_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rbTodasSucursales.CheckedChanged
            Label1.Visible = False
            CboAgency.Visible = False
        End Sub

        Private Sub rbSucursal_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rbSucursal.CheckedChanged
            Label1.Visible = True
            CboAgency.Visible = True
        End Sub

        Private Sub btnBuscarClientes_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnBuscarClientes.Click
            Dim objCustomer As New Customer.clsCustomer
            Dim ofrmSearch As New frmCustomerSearch
            ofrmSearch.ThirdPartyTypeID = 1
            ofrmSearch.ShowDialog()
            If ofrmSearch.OK Then
                objCustomer = ofrmSearch.Customer
                lblCliente.Tag = objCustomer.ThirdParty.ID
                txtClientes.Text = objCustomer.ThirdParty.DocumentNumber
                lblNombreCliente.Text = IIf(objCustomer.TipoDocumento <> 4, Trim(objCustomer.ThirdParty.FirstName) + " " + Trim(objCustomer.ThirdParty.LastName), Trim(objCustomer.ThirdParty.FirstName))
            End If
            ofrmSearch = Nothing
        End Sub

        Private Sub btnAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAceptar.Click
            If rbTodosClientes.Checked = True Then
                IdCustomer = 0
            Else
                IdCustomer = lblCliente.Tag
            End If
            If rbTodasSucursales.Checked = True Then
                travelagencyBranch = 0
            Else
                travelagencyBranch = Me.CboAgency.SelectedValue
            End If
            FecIni = Me.dtpDesde.Value
            FecFin = Me.dtpHasta.Value

            PrintSalesBycliente(IdCustomer, FecIni, FecFin, travelagencyBranch)

        End Sub
        Private Function PrintSalesBycliente(ByVal IdCustomer As Integer,
                                                ByVal FecIni As Date, ByVal FecFin As Date,
                                                ByVal AgencyBranchId As Integer)

            Dim objDatabase As New DataBaseCompV2.clsDbOperation

            objDatabase.SPName = "sp_ReadInvoiceDetail"

            Dim strNomInforme As String
            strNomInforme = "rptRemissionbyClient.rpt"

            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            objParameters = New Collection

            AddParameter("@cusThirdPartyId", DbType.Int32, IdCustomer, ParameterDirection.Input)
            AddParameter("@TravelAgencyBranchId", DbType.Int32, AgencyBranchId, ParameterDirection.Input)
            AddParameter("@InitialDate", DbType.DateTime, FecIni, ParameterDirection.Input)
            AddParameter("@FinalDate", DbType.DateTime, FecFin, ParameterDirection.Input)
            AddParameter("@ShowFullReference", DbType.Boolean, True, ParameterDirection.Input)

            If objDatabase.ExecuteSP(objParameters) Then

                Dim dsClientesCC As DataSet
                dsClientesCC = objDatabase.Dataset

                Dim rptReport As New Integra_Report.Integra_report.ReportDocument
                Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table

                rptReport.Load((Directory.GetCurrentDirectory().ToString() & "\Reports") & "\Billing\" & strNomInforme)
                rptReport.SetParameterValue("InitialDate", FecIni)
                rptReport.SetParameterValue("FinalDate", FecFin)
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

        End Function



        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)

            Select Case intButtomIndex

                Case 10 'Salir

                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()

            End Select

        End Sub

        Private Sub frmRemissionByClient_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Call ListTravelAgencyBranches()
            'frmPrim = Me.ParentForm
        End Sub
        Private Sub ListTravelAgencyBranches()
            Dim objTravelagencyBranches As New TravelAgencies.clsTravelAgencyBranches
            Dim dsTravelAgencyBrnche As DataSet

            With objTravelagencyBranches
                .UdlFileName = gstrBackOfficeUDLName
                .Name = ""
                dsTravelAgencyBrnche = .List
            End With

            With Me.CboAgency
                .DataSource = dsTravelAgencyBrnche.Tables(0)
                .DisplayMember = "Name"
                .ValueMember = "ID"
            End With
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

