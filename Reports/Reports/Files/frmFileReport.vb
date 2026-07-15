Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.IO

Namespace Reports
    Public Class frmFileReport
        Inherits IntegraMenuUserC.ucIntegraBase
        Public Event Desechar(ByVal TagID As Integer)


        '' Modify Ing. Elkin Fernando Ramirez
        '' Cambio para que pida uno o mas clientes y un rango de Fecha
        '' Dciiembre 13 de 2005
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
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents cmdok As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cboFileState As System.Windows.Forms.ComboBox
        Friend WithEvents Label4 As System.Windows.Forms.Label
        Friend WithEvents grpSeleccion As System.Windows.Forms.GroupBox
        Friend WithEvents rdbtAll As System.Windows.Forms.RadioButton
        Friend WithEvents lblCustomer As System.Windows.Forms.Label
        Friend WithEvents txtCustomer As System.Windows.Forms.TextBox
        Friend WithEvents btnFind As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
        Friend WithEvents rdbtnOne As System.Windows.Forms.RadioButton
        Friend WithEvents lblNameCustomer As System.Windows.Forms.Label
        Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents dtpDesde As System.Windows.Forms.DateTimePicker
        Friend WithEvents dtpHasta As System.Windows.Forms.DateTimePicker
        Friend WithEvents lblDesde As System.Windows.Forms.Label
        Friend WithEvents lblHasta As System.Windows.Forms.Label
        Friend WithEvents ChkAllState As System.Windows.Forms.CheckBox
        Friend WithEvents grpAsesor As System.Windows.Forms.GroupBox
        Friend WithEvents lblNameSalesMan As System.Windows.Forms.Label
        Friend WithEvents txtSalesMan As System.Windows.Forms.TextBox
        Friend WithEvents rdbOneSalesMan As System.Windows.Forms.RadioButton
        Friend WithEvents rdbAllSalesMan As System.Windows.Forms.RadioButton
        Friend WithEvents btnFind1 As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents lblSalesMan As System.Windows.Forms.Label
        Friend WithEvents lblTicket As System.Windows.Forms.Label
        Friend WithEvents txtTicket As System.Windows.Forms.TextBox
        Friend WithEvents lblSerie As System.Windows.Forms.Label
        Friend WithEvents txtSerie As System.Windows.Forms.TextBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.components = New System.ComponentModel.Container()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmFileReport))
            Me.cboFileState = New System.Windows.Forms.ComboBox()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.grpAsesor = New System.Windows.Forms.GroupBox()
            Me.lblNameSalesMan = New IntegraMenuUserC.uscLabel()
            Me.btnFind1 = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.txtSalesMan = New System.Windows.Forms.TextBox()
            Me.lblSalesMan = New IntegraMenuUserC.uscLabel()
            Me.rdbOneSalesMan = New System.Windows.Forms.RadioButton()
            Me.rdbAllSalesMan = New System.Windows.Forms.RadioButton()
            Me.GroupBox2 = New System.Windows.Forms.GroupBox()
            Me.txtSerie = New System.Windows.Forms.TextBox()
            Me.lblSerie = New IntegraMenuUserC.uscLabel()
            Me.lblTicket = New IntegraMenuUserC.uscLabel()
            Me.txtTicket = New System.Windows.Forms.TextBox()
            Me.ChkAllState = New System.Windows.Forms.CheckBox()
            Me.lblHasta = New IntegraMenuUserC.uscLabel()
            Me.lblDesde = New IntegraMenuUserC.uscLabel()
            Me.dtpHasta = New System.Windows.Forms.DateTimePicker()
            Me.dtpDesde = New System.Windows.Forms.DateTimePicker()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.grpSeleccion = New System.Windows.Forms.GroupBox()
            Me.lblNameCustomer = New IntegraMenuUserC.uscLabel()
            Me.btnFind = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.txtCustomer = New System.Windows.Forms.TextBox()
            Me.lblCustomer = New IntegraMenuUserC.uscLabel()
            Me.rdbtnOne = New System.Windows.Forms.RadioButton()
            Me.rdbtAll = New System.Windows.Forms.RadioButton()
            Me.Label4 = New IntegraMenuUserC.uscLabel()
            Me.cmdok = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
            Me.GroupBox1.SuspendLayout()
            Me.grpAsesor.SuspendLayout()
            Me.GroupBox2.SuspendLayout()
            Me.grpSeleccion.SuspendLayout()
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
            'cboFileState
            '
            Me.cboFileState.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboFileState.Location = New System.Drawing.Point(252, 59)
            Me.cboFileState.Name = "cboFileState"
            Me.cboFileState.Size = New System.Drawing.Size(134, 21)
            Me.cboFileState.TabIndex = 2
            Me.cboFileState.Visible = False
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.grpAsesor)
            Me.GroupBox1.Controls.Add(Me.GroupBox2)
            Me.GroupBox1.Controls.Add(Me.grpSeleccion)
            Me.GroupBox1.Controls.Add(Me.Label4)
            Me.GroupBox1.Location = New System.Drawing.Point(2, 57)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(470, 278)
            Me.GroupBox1.TabIndex = 3
            Me.GroupBox1.TabStop = False
            '
            'grpAsesor
            '
            Me.grpAsesor.Controls.Add(Me.lblNameSalesMan)
            Me.grpAsesor.Controls.Add(Me.btnFind1)
            Me.grpAsesor.Controls.Add(Me.txtSalesMan)
            Me.grpAsesor.Controls.Add(Me.lblSalesMan)
            Me.grpAsesor.Controls.Add(Me.rdbOneSalesMan)
            Me.grpAsesor.Controls.Add(Me.rdbAllSalesMan)
            Me.grpAsesor.Location = New System.Drawing.Point(6, 115)
            Me.grpAsesor.Name = "grpAsesor"
            Me.grpAsesor.Size = New System.Drawing.Size(456, 67)
            Me.grpAsesor.TabIndex = 9
            Me.grpAsesor.TabStop = False
            Me.grpAsesor.Text = "Seleccion Asesor"
            '
            'lblNameSalesMan
            '
            Me.lblNameSalesMan.Location = New System.Drawing.Point(144, 45)
            Me.lblNameSalesMan.Name = "lblNameSalesMan"
            Me.lblNameSalesMan.Size = New System.Drawing.Size(296, 15)
            Me.lblNameSalesMan.TabIndex = 5
            '
            'btnFind1
            '
            Me.btnFind1.Location = New System.Drawing.Point(424, 22)
            Me.btnFind1.Name = "btnFind1"
            Me.btnFind1.Size = New System.Drawing.Size(24, 20)
            Me.btnFind1.TabIndex = 4
            Me.btnFind1.Text = "..."
            Me.ToolTip1.SetToolTip(Me.btnFind1, "Buscar Cliente")
            Me.btnFind1.Visible = False
            '
            'txtSalesMan
            '
            Me.txtSalesMan.Location = New System.Drawing.Point(282, 22)
            Me.txtSalesMan.Name = "txtSalesMan"
            Me.txtSalesMan.Size = New System.Drawing.Size(136, 20)
            Me.txtSalesMan.TabIndex = 3
            Me.txtSalesMan.Visible = False
            '
            'lblSalesMan
            '
            Me.lblSalesMan.Location = New System.Drawing.Point(238, 27)
            Me.lblSalesMan.Name = "lblSalesMan"
            Me.lblSalesMan.Size = New System.Drawing.Size(46, 15)
            Me.lblSalesMan.TabIndex = 2
            Me.lblSalesMan.Tag = ""
            Me.lblSalesMan.Text = "Asesor:"
            Me.lblSalesMan.Visible = False
            '
            'rdbOneSalesMan
            '
            Me.rdbOneSalesMan.Location = New System.Drawing.Point(144, 27)
            Me.rdbOneSalesMan.Name = "rdbOneSalesMan"
            Me.rdbOneSalesMan.Size = New System.Drawing.Size(80, 15)
            Me.rdbOneSalesMan.TabIndex = 1
            Me.rdbOneSalesMan.Text = "Un Asesor"
            '
            'rdbAllSalesMan
            '
            Me.rdbAllSalesMan.Checked = True
            Me.rdbAllSalesMan.Location = New System.Drawing.Point(16, 27)
            Me.rdbAllSalesMan.Name = "rdbAllSalesMan"
            Me.rdbAllSalesMan.Size = New System.Drawing.Size(122, 15)
            Me.rdbAllSalesMan.TabIndex = 0
            Me.rdbAllSalesMan.TabStop = True
            Me.rdbAllSalesMan.Text = "Todos Los asesores"
            '
            'GroupBox2
            '
            Me.GroupBox2.Controls.Add(Me.txtSerie)
            Me.GroupBox2.Controls.Add(Me.lblSerie)
            Me.GroupBox2.Controls.Add(Me.lblTicket)
            Me.GroupBox2.Controls.Add(Me.txtTicket)
            Me.GroupBox2.Controls.Add(Me.ChkAllState)
            Me.GroupBox2.Controls.Add(Me.lblHasta)
            Me.GroupBox2.Controls.Add(Me.lblDesde)
            Me.GroupBox2.Controls.Add(Me.dtpHasta)
            Me.GroupBox2.Controls.Add(Me.dtpDesde)
            Me.GroupBox2.Controls.Add(Me.cboFileState)
            Me.GroupBox2.Controls.Add(Me.Label1)
            Me.GroupBox2.Location = New System.Drawing.Point(6, 184)
            Me.GroupBox2.Name = "GroupBox2"
            Me.GroupBox2.Size = New System.Drawing.Size(456, 89)
            Me.GroupBox2.TabIndex = 8
            Me.GroupBox2.TabStop = False
            Me.GroupBox2.Text = "Selección de Rangos y estado y numero de ticket"
            '
            'txtSerie
            '
            Me.txtSerie.Location = New System.Drawing.Point(48, 59)
            Me.txtSerie.Name = "txtSerie"
            Me.txtSerie.Size = New System.Drawing.Size(48, 20)
            Me.txtSerie.TabIndex = 25
            '
            'lblSerie
            '
            Me.lblSerie.Location = New System.Drawing.Point(13, 62)
            Me.lblSerie.Name = "lblSerie"
            Me.lblSerie.Size = New System.Drawing.Size(40, 15)
            Me.lblSerie.TabIndex = 24
            Me.lblSerie.Tag = ""
            Me.lblSerie.Text = "Serie:"
            '
            'lblTicket
            '
            Me.lblTicket.Location = New System.Drawing.Point(100, 63)
            Me.lblTicket.Name = "lblTicket"
            Me.lblTicket.Size = New System.Drawing.Size(45, 15)
            Me.lblTicket.TabIndex = 23
            Me.lblTicket.Tag = ""
            Me.lblTicket.Text = "Boleto:"
            '
            'txtTicket
            '
            Me.txtTicket.Location = New System.Drawing.Point(144, 59)
            Me.txtTicket.Name = "txtTicket"
            Me.txtTicket.Size = New System.Drawing.Size(53, 20)
            Me.txtTicket.TabIndex = 22
            '
            'ChkAllState
            '
            Me.ChkAllState.Checked = True
            Me.ChkAllState.CheckState = System.Windows.Forms.CheckState.Checked
            Me.ChkAllState.Location = New System.Drawing.Point(393, 63)
            Me.ChkAllState.Name = "ChkAllState"
            Me.ChkAllState.Size = New System.Drawing.Size(58, 15)
            Me.ChkAllState.TabIndex = 21
            Me.ChkAllState.Text = "Todos"
            Me.ChkAllState.Visible = False
            '
            'lblHasta
            '
            Me.lblHasta.Location = New System.Drawing.Point(208, 30)
            Me.lblHasta.Name = "lblHasta"
            Me.lblHasta.Size = New System.Drawing.Size(40, 15)
            Me.lblHasta.TabIndex = 7
            Me.lblHasta.Text = "Hasta:"
            '
            'lblDesde
            '
            Me.lblDesde.Location = New System.Drawing.Point(13, 30)
            Me.lblDesde.Name = "lblDesde"
            Me.lblDesde.Size = New System.Drawing.Size(40, 15)
            Me.lblDesde.TabIndex = 6
            Me.lblDesde.Text = "Desde:"
            '
            'dtpHasta
            '
            Me.dtpHasta.CustomFormat = "dd/MM/yyyy"
            Me.dtpHasta.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpHasta.Location = New System.Drawing.Point(252, 24)
            Me.dtpHasta.Name = "dtpHasta"
            Me.dtpHasta.Size = New System.Drawing.Size(136, 20)
            Me.dtpHasta.TabIndex = 5
            '
            'dtpDesde
            '
            Me.dtpDesde.CustomFormat = "dd/MM/yyyy"
            Me.dtpDesde.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpDesde.Location = New System.Drawing.Point(59, 25)
            Me.dtpDesde.Name = "dtpDesde"
            Me.dtpDesde.Size = New System.Drawing.Size(138, 20)
            Me.dtpDesde.TabIndex = 4
            '
            'Label1
            '
            Me.Label1.Location = New System.Drawing.Point(208, 63)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(58, 15)
            Me.Label1.TabIndex = 3
            Me.Label1.Text = "Estado"
            Me.Label1.Visible = False
            '
            'grpSeleccion
            '
            Me.grpSeleccion.Controls.Add(Me.lblNameCustomer)
            Me.grpSeleccion.Controls.Add(Me.btnFind)
            Me.grpSeleccion.Controls.Add(Me.txtCustomer)
            Me.grpSeleccion.Controls.Add(Me.lblCustomer)
            Me.grpSeleccion.Controls.Add(Me.rdbtnOne)
            Me.grpSeleccion.Controls.Add(Me.rdbtAll)
            Me.grpSeleccion.Location = New System.Drawing.Point(6, 46)
            Me.grpSeleccion.Name = "grpSeleccion"
            Me.grpSeleccion.Size = New System.Drawing.Size(456, 67)
            Me.grpSeleccion.TabIndex = 7
            Me.grpSeleccion.TabStop = False
            Me.grpSeleccion.Text = "Seleccion Cliente"
            '
            'lblNameCustomer
            '
            Me.lblNameCustomer.Location = New System.Drawing.Point(148, 48)
            Me.lblNameCustomer.Name = "lblNameCustomer"
            Me.lblNameCustomer.Size = New System.Drawing.Size(296, 15)
            Me.lblNameCustomer.TabIndex = 5
            '
            'btnFind
            '
            Me.btnFind.Location = New System.Drawing.Point(424, 24)
            Me.btnFind.Name = "btnFind"
            Me.btnFind.Size = New System.Drawing.Size(24, 20)
            Me.btnFind.TabIndex = 4
            Me.btnFind.Text = "..."
            Me.ToolTip1.SetToolTip(Me.btnFind, "Buscar Cliente")
            Me.btnFind.Visible = False
            '
            'txtCustomer
            '
            Me.txtCustomer.Location = New System.Drawing.Point(282, 25)
            Me.txtCustomer.Name = "txtCustomer"
            Me.txtCustomer.Size = New System.Drawing.Size(136, 20)
            Me.txtCustomer.TabIndex = 3
            Me.txtCustomer.Visible = False
            '
            'lblCustomer
            '
            Me.lblCustomer.Location = New System.Drawing.Point(238, 28)
            Me.lblCustomer.Name = "lblCustomer"
            Me.lblCustomer.Size = New System.Drawing.Size(48, 15)
            Me.lblCustomer.TabIndex = 2
            Me.lblCustomer.Tag = ""
            Me.lblCustomer.Text = "Cliente:"
            Me.lblCustomer.Visible = False
            '
            'rdbtnOne
            '
            Me.rdbtnOne.Location = New System.Drawing.Point(144, 27)
            Me.rdbtnOne.Name = "rdbtnOne"
            Me.rdbtnOne.Size = New System.Drawing.Size(88, 15)
            Me.rdbtnOne.TabIndex = 1
            Me.rdbtnOne.Text = "Un Cliente"
            '
            'rdbtAll
            '
            Me.rdbtAll.Checked = True
            Me.rdbtAll.Location = New System.Drawing.Point(16, 27)
            Me.rdbtAll.Name = "rdbtAll"
            Me.rdbtAll.Size = New System.Drawing.Size(122, 15)
            Me.rdbtAll.TabIndex = 0
            Me.rdbtAll.TabStop = True
            Me.rdbtAll.Text = "Todos Los clientes"
            '
            'Label4
            '
            Me.Label4.Location = New System.Drawing.Point(13, 21)
            Me.Label4.Name = "Label4"
            Me.Label4.Size = New System.Drawing.Size(328, 15)
            Me.Label4.TabIndex = 6
            Me.Label4.Text = "Seleccione los criterios para la presentacion del reporte"
            '
            'cmdok
            '
            Me.cmdok.Location = New System.Drawing.Point(389, 351)
            Me.cmdok.Name = "cmdok"
            Me.cmdok.Size = New System.Drawing.Size(75, 21)
            Me.cmdok.TabIndex = 5
            Me.cmdok.Text = "Aceptar"
            '
            'frmFileReport
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.cmdok)
            Me.Controls.Add(Me.GroupBox1)
            Me.Name = "frmFileReport"
            Me.Size = New System.Drawing.Size(475, 375)
            Me.Controls.SetChildIndex(Me.GroupBox1, 0)
            Me.Controls.SetChildIndex(Me.cmdok, 0)
            Me.GroupBox1.ResumeLayout(False)
            Me.grpAsesor.ResumeLayout(False)
            Me.grpAsesor.PerformLayout()
            Me.GroupBox2.ResumeLayout(False)
            Me.GroupBox2.PerformLayout()
            Me.grpSeleccion.ResumeLayout(False)
            Me.grpSeleccion.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

#End Region

        Private Sub cmdok_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdok.Click
            Dim rptReport As New Integra_Report.Integra_report.ReportDocument
            Dim oCrParam As New CrystalDecisions.Shared.ParameterField
            Dim MyTable As CrystalDecisions.CrystalReports.Engine.Table
            Dim myLogin As CrystalDecisions.Shared.TableLogOnInfo
           Dim objfrmReportView As frmReportView
                objfrmReportView = New frmReportView
            Dim datFechaIni As DateTime
            Dim datFechaFin As DateTime
            Dim CustomerId As Integer
            Dim strSerieTicket As String

            datFechaIni = New Date(dtpDesde.Value.Year, dtpDesde.Value.Month, dtpDesde.Value.Day, 1, 1, 0)
            datFechaFin = New Date(dtpHasta.Value.Year, dtpHasta.Value.Month, dtpHasta.Value.Day, 23, 59, 0)

            strSerieTicket = txtSerie.Text & "-" & txtTicket.Text

            Try
                rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\File\rptFiles.rpt")
                rptReport.SetParameterValue("FileStateName", IIf(ChkAllState.Checked, "TODOS", cboFileState.Text))
                rptReport.SetParameterValue("@CUSTOMERID", IIf(rdbtnOne.Checked, lblCustomer.Tag, -1))
                rptReport.SetParameterValue("@FILESTATEID", IIf(ChkAllState.Checked, -1, cboFileState.SelectedValue))
                rptReport.SetParameterValue("@TRAVELAGENCYBRANCHID", gintTravelAgencyBranchID)
                rptReport.SetParameterValue("@DATEINI", datFechaIni)
                rptReport.SetParameterValue("@DATEFIN", datFechaFin)
                rptReport.SetParameterValue("@SALESMANID", IIf(rdbAllSalesMan.Checked, -1, lblSalesMan.Tag))
                rptReport.SetParameterValue("@TICKETID", IIf(strSerieTicket = "-", "-1", strSerieTicket))
                rptReport.SetParameterValue("Agency", gstrtravelAgencyName)
            Catch ex As Exception
                MessageBox.Show("Imposible Generar Reporte" & ex.Message, "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try

            For Each MyTable In rptReport.Database.Tables
                myLogin = MyTable.LogOnInfo
                myLogin.ConnectionInfo.Password = gstrDBPassword
                myLogin.ConnectionInfo.UserID = gstrDBUser
                MyTable.ApplyLogOnInfo(myLogin)
            Next

            'objfrmReportView = New frmReportView
            'objfrmReportView.Tittle = Me.Tittle
            objfrmReportView.Text = "Reporte de Expedientes"
            objfrmReportView.Source = rptReport
            'objfrmReportView.crvReportView.RefreshReport()
            objfrmReportView.Show()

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




        Private Sub frmFileReport_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

            LoadCustomer()
            LoadFileState()
            gTlbDeActivatedEdition()
            gTlbDeActivateNavigation()
            gTlbSaveToolBarState(Me.Name)

        End Sub

        Private Function LoadCustomer()
            Dim oCustomer As New Customer.clsCustomer
            Dim ds As DataSet
            Dim DR As DataRow

            oCustomer.UdlFileName = gstrBackOfficeUDLName
            oCustomer.ThirdParty.TravelAgencyBranchID = gintTravelAgencyBranchID
            oCustomer.ThirdParty.DocumentNumber = "%"
            oCustomer.ThirdParty.FirstName = "%"
            oCustomer.ThirdParty.LastName = "%"
            ds = oCustomer.List()
            DR = ds.Tables(0).NewRow
            DR.Item("ID") = "-1"
            DR.Item("FirstName") = "-TODOS LOS CLIENTES-"
            ds.Tables(0).Rows.Add(DR)

            If Not IsNothing(ds) Then
                'cboCustomer.DataSource = ds.Tables(0)
                ''cboCustomer.DisplayMember = "FirstName"
                ''cboCustomer.ValueMember = "ID"
            End If

        End Function
        Private Function LoadFileState()
            Dim objBasicTables As New BasicTables.clsBasicTable
            Dim dsBasicTable As DataSet

            Try
                objBasicTables.UdlFileName = gstrBackOfficeUDLName
                objBasicTables.TableName = "FileState"
                objBasicTables.Name = "%"

                dsBasicTable = objBasicTables.List
                cboFileState.DataSource = dsBasicTable.Tables(0)
                cboFileState.DisplayMember = "Name"
                cboFileState.ValueMember = "ID"

            Catch ex As Exception
                MessageBox.Show("Imposible cargar estados", Me.Text)
            Finally
                objBasicTables = Nothing
            End Try
        End Function

        Private Sub frmFileReport_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Leave
            gTlbSaveToolBarState(Me.Name)
        End Sub



        Private Sub rdbtnOne_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdbtnOne.CheckedChanged
            If rdbtnOne.Checked Then
                lblCustomer.Visible = True
                txtCustomer.Visible = True
                btnFind.Visible = True
                lblNameCustomer.Visible = True
            Else
                lblCustomer.Visible = False
                txtCustomer.Visible = False
                btnFind.Visible = False
                lblNameCustomer.Visible = False
            End If
        End Sub

        Private Sub btnFind_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFind.Click
            Dim objCustomer As New Customer.clsCustomer
            Dim ofrmSearch As New frmCustomerSearch
            ofrmSearch.ThirdPartyTypeID = 1
            ofrmSearch.ShowDialog()
            If ofrmSearch.OK Then
                objCustomer = ofrmSearch.Customer
                'lblCustomer.Tag = objCustomer.ThirdParty.ID
                lblCustomer.Tag = objCustomer.ID
                txtCustomer.Text = objCustomer.ThirdParty.DocumentNumber
                lblNameCustomer.Text = IIf(objCustomer.TipoDocumento <> 4, Trim(objCustomer.ThirdParty.FirstName) + " " + Trim(objCustomer.ThirdParty.LastName), Trim(objCustomer.ThirdParty.FirstName))
            End If
            ofrmSearch = Nothing
        End Sub

        Private Sub ChkAllState_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ChkAllState.CheckedChanged
            cboFileState.Enabled = Not ChkAllState.Checked
        End Sub

        Private Sub rdbOneSalesMan_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdbOneSalesMan.CheckedChanged
            'If rdbOneSalesMan.Checked Then
            lblSalesMan.Visible = rdbOneSalesMan.Checked
            txtSalesMan.Visible = rdbOneSalesMan.Checked
            btnFind1.Visible = rdbOneSalesMan.Checked
            lblNameSalesMan.Visible = rdbOneSalesMan.Checked
            'Else
            '  lblSalesMan.Visible = False
            '  txtSalesMan.Visible = False
            '  btnFind1.Visible = False
            '  lblNameSalesMan.Visible = False
            'End If
        End Sub

        Private Sub btnFind1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFind1.Click
            Dim objEmployee As New Employees.clsEmployees
            Dim ofrmSearch As New frmCustomerSearch

            ofrmSearch.ThirdPartyTypeID = 4
            ofrmSearch.ShowDialog()
            If ofrmSearch.OK Then
                objEmployee = ofrmSearch.Employee
                'lblCustomer.Tag = objCustomer.ThirdParty.ID
                lblSalesMan.Tag = objEmployee.ThirdPartyID
                txtSalesMan.Text = objEmployee.ThirdParty.DocumentNumber
                lblNameSalesMan.Text = Trim(objEmployee.ThirdParty.FirstName) + " " + Trim(objEmployee.ThirdParty.LastName)
            End If
            ofrmSearch = Nothing
        End Sub

        Private Sub txtCustomer_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtCustomer.TextChanged
            'Dim intTipo As Integer

            'If Me.optTiqueteador.Checked = True Then
            '  intTipo = 3
            'Else
            '  intTipo = 4
            'End If

            'Dim objEmployee As Employees.clsEmployees
            'Dim objCustomer As New Customer.clsCustomer
            'Dim objDataSet As DataSet

            'Try
            '  Dim objCustomer As New Customer.clsCustomer
            '  objEmployee = New Employees.clsEmployees
            '  With objEmployee
            '    .UdlFileName = gstrBackOfficeUDLName
            '    .ThirdParty.TravelAgencyBranchID = gintTravelAgencyBranchID
            '    '.ThirdParty.ThirdPartyTypeID = intTipo
            '    .ThirdParty.DocumentNumber = Me.txtCustomer.Text
            '    .ThirdParty.FirstName = "%"
            '    .ThirdParty.LastName = "%"
            '    objDataSet = .List
            '  End With
            '  If Not IsNothing(objDataSet) Then
            '    Me.txtCustomer.Tag = objDataSet.Tables(0).Rows(0).Item("Id")
            '    ' el id de arriba es de la tabla employee    ThirdPartyID
            '    Me.lblNameCustomer.Text = objDataSet.Tables(0).Rows(0).Item("FirstName")
            '  Else
            '    Dim oo As Object
            '    Dim ii As System.EventArgs
            '    btnFind_Click(oo, ii)
            '  End If
            'Catch ex As Exception
            '  MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            'Finally
            '  objEmployee = Nothing
            '  objDataSet = Nothing
            'End Try
        End Sub

        Private Sub txtCustomer_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtCustomer.LostFocus
            Dim objCustomer As New Customer.clsCustomer
            Dim dtsCustomer As New DataSet

            If (txtCustomer.Text = "") Then Exit Sub

            dtsCustomer = Nothing

            objCustomer.UdlFileName = gstrBackOfficeUDLName
            objCustomer.ThirdParty.TravelAgencyBranchID = gintTravelAgencyBranchID
            objCustomer.ThirdParty.DocumentNumber = txtCustomer.Text
            objCustomer.ThirdParty.FirstName = "%"
            objCustomer.ThirdParty.LastName = "%"

            dtsCustomer = objCustomer.List

            If (dtsCustomer.Tables(0).Rows.Count = 0) Then
                MessageBox.Show("No existe el cliente")
                lblNameCustomer.Text = ""
                txtCustomer.Text = ""
                txtCustomer.Focus()
            Else
                lblNameCustomer.Text = dtsCustomer.Tables(0).Rows(0).Item("FirstName") & " " & dtsCustomer.Tables(0).Rows(0).Item("LastName")
                dtsCustomer.Reset()
            End If
        End Sub
    End Class
End Namespace

