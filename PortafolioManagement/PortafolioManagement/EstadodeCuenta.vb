Imports DB_Component_V2
Imports CrystalDecisions.CrystalReports.Engine
Imports System.Windows.Forms
Imports BackOffice.Backoffice
Imports System.IO

Namespace PortafolioManagement
    Public Class frmEstadodeCuenta
        Inherits IntegraMenuUserC.ucIntegraBase
        Public Event Desechar(ByVal TagID As Integer)






        Dim IdCustomer As Integer
        Dim FechaCorte As Date
        Dim Comentario As String
        Dim oparams As Collection
        Private dsFormts As DataSet
        Private frmPrim As frmMain
        Public Report As String
        Private objParameters As Collection
        Private strCityIataCode As String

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
        Friend WithEvents Label3 As System.Windows.Forms.Label
        Friend WithEvents dtpCorte As System.Windows.Forms.DateTimePicker
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents gpTitle As System.Windows.Forms.GroupBox
        Friend WithEvents txtCustomer As System.Windows.Forms.TextBox
        Friend WithEvents btnFind As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents rdbtnAllCustomer As System.Windows.Forms.RadioButton
        Friend WithEvents rdbtnOneCustomer As System.Windows.Forms.RadioButton
        Friend WithEvents lblCustomer As System.Windows.Forms.Label
        Friend WithEvents btnConfirma As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtLeyenda As System.Windows.Forms.TextBox
        Friend WithEvents lblNameCustomer As System.Windows.Forms.Label
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents cboStateFormat As System.Windows.Forms.ComboBox
        Friend WithEvents CmbCities As System.Windows.Forms.ComboBox
        Friend WithEvents Label4 As System.Windows.Forms.Label
        Friend WithEvents ChkAllCities As System.Windows.Forms.CheckBox
        Friend WithEvents chkVencida As System.Windows.Forms.CheckBox
        Friend WithEvents chkInteres As System.Windows.Forms.CheckBox
        Friend WithEvents txtInteres As System.Windows.Forms.TextBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmEstadodeCuenta))
        Me.Label1 = New IntegraMenuUserC.uscLabel()
        Me.Label3 = New IntegraMenuUserC.uscLabel()
        Me.dtpCorte = New System.Windows.Forms.DateTimePicker()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.txtInteres = New System.Windows.Forms.TextBox()
        Me.chkInteres = New System.Windows.Forms.CheckBox()
        Me.chkVencida = New System.Windows.Forms.CheckBox()
        Me.ChkAllCities = New System.Windows.Forms.CheckBox()
        Me.CmbCities = New System.Windows.Forms.ComboBox()
        Me.lblNameCustomer = New IntegraMenuUserC.uscLabel()
        Me.btnFind = New IntegraMenuUserC.uscIntegraBoton()
        Me.txtCustomer = New System.Windows.Forms.TextBox()
        Me.lblCustomer = New IntegraMenuUserC.uscLabel()
        Me.rdbtnAllCustomer = New System.Windows.Forms.RadioButton()
        Me.rdbtnOneCustomer = New System.Windows.Forms.RadioButton()
        Me.cboStateFormat = New System.Windows.Forms.ComboBox()
        Me.Label2 = New IntegraMenuUserC.uscLabel()
        Me.Label4 = New IntegraMenuUserC.uscLabel()
        Me.gpTitle = New System.Windows.Forms.GroupBox()
        Me.txtLeyenda = New System.Windows.Forms.TextBox()
        Me.btnConfirma = New IntegraMenuUserC.uscIntegraBoton()
        Me.GroupBox1.SuspendLayout
        Me.gpTitle.SuspendLayout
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
        Me.Label1.Location = New System.Drawing.Point(13, 26)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(86, 13)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Fecha de Corte :"
        '
        'Label3
        '
        Me.Label3.AutoSize = true
        Me.Label3.Location = New System.Drawing.Point(13, 87)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(109, 13)
        Me.Label3.TabIndex = 5
        Me.Label3.Text = "Desea Estados para :"
        '
        'dtpCorte
        '
        Me.dtpCorte.CustomFormat = "dd/MM/yyyy"
        Me.dtpCorte.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpCorte.Location = New System.Drawing.Point(150, 22)
        Me.dtpCorte.Name = "dtpCorte"
        Me.dtpCorte.Size = New System.Drawing.Size(152, 20)
        Me.dtpCorte.TabIndex = 1
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.txtInteres)
        Me.GroupBox1.Controls.Add(Me.chkInteres)
        Me.GroupBox1.Controls.Add(Me.chkVencida)
        Me.GroupBox1.Controls.Add(Me.ChkAllCities)
        Me.GroupBox1.Controls.Add(Me.CmbCities)
        Me.GroupBox1.Controls.Add(Me.lblNameCustomer)
        Me.GroupBox1.Controls.Add(Me.btnFind)
        Me.GroupBox1.Controls.Add(Me.txtCustomer)
        Me.GroupBox1.Controls.Add(Me.lblCustomer)
        Me.GroupBox1.Controls.Add(Me.rdbtnAllCustomer)
        Me.GroupBox1.Controls.Add(Me.rdbtnOneCustomer)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.dtpCorte)
        Me.GroupBox1.Controls.Add(Me.cboStateFormat)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.Label4)
        Me.GroupBox1.Location = New System.Drawing.Point(5, 59)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(566, 171)
        Me.GroupBox1.TabIndex = 4
        Me.GroupBox1.TabStop = false
        '
        'txtInteres
        '
        Me.txtInteres.Enabled = false
        Me.txtInteres.Location = New System.Drawing.Point(424, 48)
        Me.txtInteres.Name = "txtInteres"
        Me.txtInteres.Size = New System.Drawing.Size(55, 20)
        Me.txtInteres.TabIndex = 23
        Me.txtInteres.Text = "0.00"
        Me.txtInteres.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'chkInteres
        '
        Me.chkInteres.AutoSize = true
        Me.chkInteres.Location = New System.Drawing.Point(321, 46)
        Me.chkInteres.Name = "chkInteres"
        Me.chkInteres.Size = New System.Drawing.Size(84, 17)
        Me.chkInteres.TabIndex = 22
        Me.chkInteres.Text = "Interés mora"
        '
        'chkVencida
        '
        Me.chkVencida.AutoSize = true
        Me.chkVencida.Location = New System.Drawing.Point(321, 22)
        Me.chkVencida.Name = "chkVencida"
        Me.chkVencida.Size = New System.Drawing.Size(115, 17)
        Me.chkVencida.TabIndex = 21
        Me.chkVencida.Text = "Solo Fac.Vencidas"
        '
        'ChkAllCities
        '
        Me.ChkAllCities.AutoSize = true
        Me.ChkAllCities.Checked = true
        Me.ChkAllCities.CheckState = System.Windows.Forms.CheckState.Checked
        Me.ChkAllCities.Location = New System.Drawing.Point(357, 148)
        Me.ChkAllCities.Name = "ChkAllCities"
        Me.ChkAllCities.Size = New System.Drawing.Size(56, 17)
        Me.ChkAllCities.TabIndex = 20
        Me.ChkAllCities.Text = "Todas"
        '
        'CmbCities
        '
        Me.CmbCities.Location = New System.Drawing.Point(148, 145)
        Me.CmbCities.Name = "CmbCities"
        Me.CmbCities.Size = New System.Drawing.Size(192, 21)
        Me.CmbCities.TabIndex = 18
        '
        'lblNameCustomer
        '
        Me.lblNameCustomer.Location = New System.Drawing.Point(289, 116)
        Me.lblNameCustomer.Name = "lblNameCustomer"
        Me.lblNameCustomer.Size = New System.Drawing.Size(250, 21)
        Me.lblNameCustomer.TabIndex = 15
        Me.lblNameCustomer.Visible = false
        '
        'btnFind
        '
        Me.btnFind.Location = New System.Drawing.Point(261, 118)
        Me.btnFind.Name = "btnFind"
        Me.btnFind.Size = New System.Drawing.Size(22, 19)
        Me.btnFind.TabIndex = 14
        Me.btnFind.Text = "..."
        Me.btnFind.Visible = false
        '
        'txtCustomer
        '
        Me.txtCustomer.Location = New System.Drawing.Point(148, 119)
        Me.txtCustomer.Name = "txtCustomer"
        Me.txtCustomer.Size = New System.Drawing.Size(112, 20)
        Me.txtCustomer.TabIndex = 13
        Me.txtCustomer.Visible = false
        '
        'lblCustomer
        '
        Me.lblCustomer.AutoSize = true
        Me.lblCustomer.Location = New System.Drawing.Point(13, 122)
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
        Me.rdbtnAllCustomer.Location = New System.Drawing.Point(149, 86)
        Me.rdbtnAllCustomer.Name = "rdbtnAllCustomer"
        Me.rdbtnAllCustomer.Size = New System.Drawing.Size(111, 17)
        Me.rdbtnAllCustomer.TabIndex = 0
        Me.rdbtnAllCustomer.TabStop = true
        Me.rdbtnAllCustomer.Text = "Todos los Clientes"
        '
        'rdbtnOneCustomer
        '
        Me.rdbtnOneCustomer.AutoSize = true
        Me.rdbtnOneCustomer.Location = New System.Drawing.Point(278, 87)
        Me.rdbtnOneCustomer.Name = "rdbtnOneCustomer"
        Me.rdbtnOneCustomer.Size = New System.Drawing.Size(73, 17)
        Me.rdbtnOneCustomer.TabIndex = 1
        Me.rdbtnOneCustomer.Text = "Un cliente"
        '
        'cboStateFormat
        '
        Me.cboStateFormat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboStateFormat.DropDownWidth = 150
        Me.cboStateFormat.Location = New System.Drawing.Point(150, 48)
        Me.cboStateFormat.Name = "cboStateFormat"
        Me.cboStateFormat.Size = New System.Drawing.Size(152, 21)
        Me.cboStateFormat.TabIndex = 16
        '
        'Label2
        '
        Me.Label2.AutoSize = true
        Me.Label2.Location = New System.Drawing.Point(13, 51)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(48, 13)
        Me.Label2.TabIndex = 17
        Me.Label2.Text = "Formato:"
        '
        'Label4
        '
        Me.Label4.AutoSize = true
        Me.Label4.Location = New System.Drawing.Point(13, 148)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(54, 13)
        Me.Label4.TabIndex = 19
        Me.Label4.Text = "Ciudades:"
        '
        'gpTitle
        '
        Me.gpTitle.Controls.Add(Me.txtLeyenda)
        Me.gpTitle.Location = New System.Drawing.Point(5, 237)
        Me.gpTitle.Name = "gpTitle"
        Me.gpTitle.Size = New System.Drawing.Size(566, 136)
        Me.gpTitle.TabIndex = 18
        Me.gpTitle.TabStop = false
        Me.gpTitle.Text = "Leyenda para cada estado de Cuenta"
        '
        'txtLeyenda
        '
        Me.txtLeyenda.Location = New System.Drawing.Point(6, 26)
        Me.txtLeyenda.Multiline = true
        Me.txtLeyenda.Name = "txtLeyenda"
        Me.txtLeyenda.Size = New System.Drawing.Size(525, 94)
        Me.txtLeyenda.TabIndex = 19
        '
        'btnConfirma
        '
        Me.btnConfirma.Location = New System.Drawing.Point(507, 381)
        Me.btnConfirma.Name = "btnConfirma"
        Me.btnConfirma.Size = New System.Drawing.Size(64, 21)
        Me.btnConfirma.TabIndex = 20
        Me.btnConfirma.Text = "Aceptar"
        '
        'frmEstadodeCuenta
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.Controls.Add(Me.btnConfirma)
        Me.Controls.Add(Me.gpTitle)
        Me.Controls.Add(Me.GroupBox1)
        Me.Name = "frmEstadodeCuenta"
        Me.Size = New System.Drawing.Size(574, 406)
        Me.Controls.SetChildIndex(Me.GroupBox1, 0)
        Me.Controls.SetChildIndex(Me.gpTitle, 0)
        Me.Controls.SetChildIndex(Me.btnConfirma, 0)
        Me.GroupBox1.ResumeLayout(false)
        Me.GroupBox1.PerformLayout
        Me.gpTitle.ResumeLayout(false)
        Me.gpTitle.PerformLayout
        Me.ResumeLayout(false)

End Sub

#End Region

        Private Sub btnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
            Me.Hide()
        End Sub
        Private Sub btnFind_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFind.Click
            Dim objCustomer As New Customer.clsCustomer
            Dim ofrmSearch As New frmCustomerSearch
            ofrmSearch.ThirdPartyTypeID = 1
            ofrmSearch.ShowDialog()
            If ofrmSearch.OK Then
                objCustomer = ofrmSearch.Customer
                lblCustomer.Tag = objCustomer.ThirdParty.ID
                txtCustomer.Text = objCustomer.ThirdParty.DocumentNumber
                lblNameCustomer.Text = IIf(objCustomer.TipoDocumento <> 4, IIf(objCustomer.TipoDocumento <> 4, Trim(objCustomer.ThirdParty.FirstName) + " " + Trim(objCustomer.ThirdParty.LastName), Trim(objCustomer.ThirdParty.FirstName)), Trim(objCustomer.ThirdParty.FirstName))
            End If
            ofrmSearch = Nothing
        End Sub

        Private Sub rdbtnOneCustomer_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdbtnOneCustomer.CheckedChanged
            If rdbtnOneCustomer.Checked Then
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

        Private Overloads Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
            Dim oParam = New SqlClient.SqlParameter

            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)

        End Function

        Private Sub btnConfirma_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnConfirma.Click
            Dim datFecha As Date
            If rdbtnOneCustomer.Checked = True And Len(txtCustomer.Text) = 0 Then
                MessageBox.Show("Por favor seleccione el cliente", "Reporte Estado de Cuenta", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Else

                Report = Me.cboStateFormat.SelectedValue
                If rdbtnAllCustomer.Checked = True Then
                    IdCustomer = 0
                Else
                    IdCustomer = lblCustomer.Tag
                End If

                datFecha = New Date(dtpCorte.Value.Year, dtpCorte.Value.Month, dtpCorte.Value.Day, 23, 59, 0)
                FechaCorte = datFecha
                Comentario = txtLeyenda.Text

                If Report.Contains("EstadodeCuentaTodos.rpt") Then

                    If Me.chkInteres.Checked = False Then

                        Me.txtInteres.Text = 0

                    End If


                    Dim objDatabase As New DataBaseCompV2.clsDbOperation
                    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                    objDatabase.SPName = "sp_EstadoCuenta"

                    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
                    objParameters = New Collection

                    AddParameter("@datCorte", DbType.DateTime, FechaCorte, ParameterDirection.Input)
                    AddParameter("@strComentario", DbType.String, Comentario, ParameterDirection.Input)
                    AddParameter("@IdCustomer", DbType.Int32, IdCustomer, ParameterDirection.Input)
                    AddParameter("@strAgencia", DbType.String, gstrtravelAgencyName, ParameterDirection.Input)
                    AddParameter("@strCityIataCode", DbType.String, strCityIataCode, ParameterDirection.Input)
                    AddParameter("@blnVencida", DbType.Boolean, Me.chkVencida.Checked, ParameterDirection.Input)
                    AddParameter("@decMora", DbType.Decimal, Me.txtInteres.Text, ParameterDirection.Input)
                    objParameters(7).Precision = 18
                    objParameters(7).Scale = 2

                    If objDatabase.ExecuteSP(objParameters) Then

                        Dim dsAuxiliar As DataSet
                        dsAuxiliar = objDatabase.Dataset

                        Dim rptReport As New Integra_Report.Integra_report.ReportDocument
                        Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table

                        rptReport.Load(
                            Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Cartera\rptEstadoCartera.rpt")

                        tbCurrent = rptReport.Database.Tables(0)
                        tbCurrent.SetDataSource(dsAuxiliar.Tables(0))


                        Dim objfrmReportView As frmReportView
                        objfrmReportView = New frmReportView
                        objfrmReportView.Tittle = Me.Tittle
                        objfrmReportView.Source = rptReport

                        objfrmReportView.Show()
                        objfrmReportView = Nothing

                        dsAuxiliar = Nothing

                    Else

                        MsgBox("Error al generar el reporte " &
                                objDatabase.ErrorNumber.ToString &
                                objDatabase.ErrorDescription)

                    End If

                    objDatabase = Nothing


                Else

                    PrintEstadodeCuenta(IdCustomer, FechaCorte, Comentario, Report)

                End If
            End If
        End Sub

        Private Function PrintEstadodeCuenta(ByVal IdCustomer As Integer, ByVal FechaCorte As Date, ByVal Comentario As String, ByVal Report As String)

            Dim rptReport As New Integra_Report.Integra_report.ReportDocument
            Dim oCrParam As New CrystalDecisions.Shared.ParameterField
            'application.LocalUserAppDataPath

            Try
                rptReport.Load(Directory.GetCurrentDirectory().ToString() & Report)
                rptReport.SetParameterValue("IdCustomer", IdCustomer)
                rptReport.SetParameterValue("FECHACORTE", FechaCorte)
                rptReport.SetParameterValue("Comentario", Comentario)
            Catch ex As Exception
                MessageBox.Show("Imposible Generar Reporte", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try
            Dim objfrmReportView As frmReportView
            objfrmReportView = New frmReportView
            objfrmReportView.Tittle = Me.Tittle
            objfrmReportView.Source = rptReport
            ''objfrmReportView.crvReportView.RefreshReport()
            objfrmReportView.Show()
            ''objfrmReportView.crvReportView.RefreshReport()
            'objfrmReportView = Nothing

        End Function

        Private Sub frmEstadodeCuenta_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            gTlbDeActivateNavigation()
            gTlbDeActivatedEdition()
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
            gTlbSaveToolBarState(Me.Name)
            'Obtain the default format report
            Dim odb As DB_Component_V2.DataBaseCompV2.clsDbOperation
            Const REPORTFORMAT As Integer = 5
            odb = New DB_Component_V2.DataBaseCompV2.clsDbOperation
            odb.UDLFile = System.Environment.SystemDirectory & "/databasesconnections/" & gstrBackOfficeUDLName
            oparams = New Collection
            AddParameter("@travelagencybranchId", gintTravelAgencyBranchID, DbType.Int64)

            odb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            odb.SPName = "sp_ListStatusFormats"
            If odb.ExecuteSP(oparams) Then
                dsFormts = odb.Dataset
                cboStateFormat.DisplayMember = "FormatName"
                cboStateFormat.ValueMember = "ReportName"
                cboStateFormat.DataSource = dsFormts.Tables(0)
            End If

            strCityIataCode = ""
            RemoveHandler CmbCities.SelectedIndexChanged, AddressOf CmbCities_SelectedIndexChanged
            Call ListCities()

            AddHandler CmbCities.SelectedIndexChanged, AddressOf CmbCities_SelectedIndexChanged
        End Sub

        Private Sub ListCities()
            Dim objCity As New Cities.clsCities
            Dim dsCities As New DataSet

            Try
                objCity.UdlFileName = gstrBackOfficeUDLName

                dsCities = objCity.ListByBranch

                Me.CmbCities.DataSource = Nothing
                Me.CmbCities.Items.Clear()
                Me.CmbCities.DataSource = dsCities.Tables(0)
                Me.CmbCities.DisplayMember = "Name"
                Me.CmbCities.ValueMember = "IATACode"

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objCity = Nothing
            End Try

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

        Private Sub txtCustomer_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtCustomer.TextChanged

        End Sub

        Private Sub txtCustomer_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtCustomer.Leave
            Dim objCustomer As Customer.clsCustomer
            objCustomer = New Customer.clsCustomer
            If Len(txtCustomer.Text) > 2 Then
                Try
                    With objCustomer
                        .UdlFileName = gstrBackOfficeUDLName
                        .ThirdParty.TravelAgencyBranchID = gintTravelAgencyBranchID
                        .ThirdParty.DocumentNumber = txtCustomer.Text
                        .ThirdParty.FirstName = "%"
                        .ThirdParty.LastName = "%"
                        .Load()

                        lblCustomer.Tag = objCustomer.ThirdParty.ID
                        txtCustomer.Text = objCustomer.ThirdParty.DocumentNumber
                        lblNameCustomer.Text = IIf(objCustomer.TipoDocumento <> 4, Trim(objCustomer.ThirdParty.FirstName) + " " + Trim(objCustomer.ThirdParty.LastName), Trim(objCustomer.ThirdParty.FirstName))
                    End With
                Catch ex As Exception
                    MessageBox.Show("Cliente no encontrado", "Reporte Estado de Cuenta", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                End Try
            End If
        End Sub

        Private Sub CmbCities_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles CmbCities.SelectedIndexChanged
            If Not Me.CmbCities.SelectedValue Is Nothing Then
                strCityIataCode = Me.CmbCities.SelectedValue
            End If
        End Sub

        Private Sub ChkAllCities_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ChkAllCities.CheckedChanged
            If Me.ChkAllCities.Checked = True Then
                strCityIataCode = ""
                Me.CmbCities.Enabled = False
            Else
                strCityIataCode = Me.CmbCities.SelectedValue
                Me.CmbCities.Enabled = True
            End If

        End Sub

        Private Sub chkInteres_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkInteres.CheckedChanged

            If Me.chkInteres.Checked Then
                Me.txtInteres.Enabled = True
                Me.txtInteres.Focus()
            Else
                Me.txtInteres.Enabled = False

            End If

        End Sub

    End Class
End Namespace


