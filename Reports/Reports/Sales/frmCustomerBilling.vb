Imports DB_Component_V2
Imports CrystalDecisions.CrystalReports.Engine
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.IO

Namespace Reports
    Public Class frmCustomerBilling
        Inherits IntegraMenuUserC.ucIntegraBase
        Public Event Desechar(ByVal TagID As Integer)

        Dim IdCustomer As Integer
        Dim IdTravelAgencyBranch As Integer
        Dim Comentario As String
        Dim oparams As Collection
        Private dsFormts As DataSet
        Private frmPrim As frmMain
        Public Report As String
        Private objParameters As Collection
        Friend WithEvents Label5 As Label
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
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents gpTitle As System.Windows.Forms.GroupBox
        Friend WithEvents txtCustomer As System.Windows.Forms.TextBox
        Friend WithEvents btnFind As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents lblCustomer As System.Windows.Forms.Label
        Friend WithEvents btnConfirma As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtLeyenda As System.Windows.Forms.TextBox
        Friend WithEvents lblNameCustomer As System.Windows.Forms.Label
        Friend WithEvents Label4 As System.Windows.Forms.Label
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents dtpDateIni As System.Windows.Forms.DateTimePicker
        Friend WithEvents dtpDateEnd As System.Windows.Forms.DateTimePicker
        Friend WithEvents CmbTravelAgencyBranch As System.Windows.Forms.ComboBox
        Friend WithEvents ChkAllTravelAgencyBranches As System.Windows.Forms.CheckBox
        Friend WithEvents Label3 As System.Windows.Forms.Label
        Friend WithEvents cboMoneda As System.Windows.Forms.ComboBox

        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmCustomerBilling))
        Me.Label1 = New IntegraMenuUserC.uscLabel()
        Me.dtpDateIni = New System.Windows.Forms.DateTimePicker()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.Label5 = New IntegraMenuUserC.uscLabel()
        Me.cboMoneda = New System.Windows.Forms.ComboBox()
        Me.Label3 = New IntegraMenuUserC.uscLabel()
        Me.dtpDateEnd = New System.Windows.Forms.DateTimePicker()
        Me.ChkAllTravelAgencyBranches = New System.Windows.Forms.CheckBox()
        Me.CmbTravelAgencyBranch = New System.Windows.Forms.ComboBox()
        Me.lblNameCustomer = New IntegraMenuUserC.uscLabel()
        Me.btnFind = New IntegraMenuUserC.uscIntegraBoton()
        Me.txtCustomer = New System.Windows.Forms.TextBox()
        Me.lblCustomer = New IntegraMenuUserC.uscLabel()
        Me.Label4 = New IntegraMenuUserC.uscLabel()
        Me.Label2 = New IntegraMenuUserC.uscLabel()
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
        Me.Label1.Location = New System.Drawing.Point(16, 26)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(69, 13)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Fecha inicial:"
        '
        'dtpDateIni
        '
        Me.dtpDateIni.CustomFormat = "dd/MM/yyyy"
        Me.dtpDateIni.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpDateIni.Location = New System.Drawing.Point(94, 20)
        Me.dtpDateIni.Name = "dtpDateIni"
        Me.dtpDateIni.Size = New System.Drawing.Size(128, 20)
        Me.dtpDateIni.TabIndex = 1
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.Label5)
        Me.GroupBox1.Controls.Add(Me.cboMoneda)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.dtpDateEnd)
        Me.GroupBox1.Controls.Add(Me.ChkAllTravelAgencyBranches)
        Me.GroupBox1.Controls.Add(Me.CmbTravelAgencyBranch)
        Me.GroupBox1.Controls.Add(Me.lblNameCustomer)
        Me.GroupBox1.Controls.Add(Me.btnFind)
        Me.GroupBox1.Controls.Add(Me.txtCustomer)
        Me.GroupBox1.Controls.Add(Me.lblCustomer)
        Me.GroupBox1.Controls.Add(Me.dtpDateIni)
        Me.GroupBox1.Controls.Add(Me.Label4)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Location = New System.Drawing.Point(2, 57)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(362, 190)
        Me.GroupBox1.TabIndex = 4
        Me.GroupBox1.TabStop = false
        '
        'Label5
        '
        Me.Label5.AutoSize = true
        Me.Label5.Location = New System.Drawing.Point(16, 155)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(48, 13)
        Me.Label5.TabIndex = 24
        Me.Label5.Text = "Sucursal"
        '
        'cboMoneda
        '
        Me.cboMoneda.Location = New System.Drawing.Point(94, 72)
        Me.cboMoneda.Name = "cboMoneda"
        Me.cboMoneda.Size = New System.Drawing.Size(128, 21)
        Me.cboMoneda.TabIndex = 23
        '
        'Label3
        '
        Me.Label3.AutoSize = true
        Me.Label3.Location = New System.Drawing.Point(16, 75)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(52, 13)
        Me.Label3.TabIndex = 22
        Me.Label3.Text = "Moneda :"
        '
        'dtpDateEnd
        '
        Me.dtpDateEnd.CustomFormat = "dd/MM/yyyy"
        Me.dtpDateEnd.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpDateEnd.Location = New System.Drawing.Point(94, 46)
        Me.dtpDateEnd.Name = "dtpDateEnd"
        Me.dtpDateEnd.Size = New System.Drawing.Size(128, 20)
        Me.dtpDateEnd.TabIndex = 21
        '
        'ChkAllTravelAgencyBranches
        '
        Me.ChkAllTravelAgencyBranches.AutoSize = true
        Me.ChkAllTravelAgencyBranches.Checked = true
        Me.ChkAllTravelAgencyBranches.CheckState = System.Windows.Forms.CheckState.Checked
        Me.ChkAllTravelAgencyBranches.Location = New System.Drawing.Point(264, 152)
        Me.ChkAllTravelAgencyBranches.Name = "ChkAllTravelAgencyBranches"
        Me.ChkAllTravelAgencyBranches.Size = New System.Drawing.Size(56, 17)
        Me.ChkAllTravelAgencyBranches.TabIndex = 20
        Me.ChkAllTravelAgencyBranches.Text = "Todas"
        '
        'CmbTravelAgencyBranch
        '
        Me.CmbTravelAgencyBranch.Enabled = false
        Me.CmbTravelAgencyBranch.Location = New System.Drawing.Point(94, 149)
        Me.CmbTravelAgencyBranch.Name = "CmbTravelAgencyBranch"
        Me.CmbTravelAgencyBranch.Size = New System.Drawing.Size(160, 21)
        Me.CmbTravelAgencyBranch.TabIndex = 18
        '
        'lblNameCustomer
        '
        Me.lblNameCustomer.Location = New System.Drawing.Point(16, 124)
        Me.lblNameCustomer.Name = "lblNameCustomer"
        Me.lblNameCustomer.Size = New System.Drawing.Size(272, 15)
        Me.lblNameCustomer.TabIndex = 15
        '
        'btnFind
        '
        Me.btnFind.Location = New System.Drawing.Point(264, 100)
        Me.btnFind.Name = "btnFind"
        Me.btnFind.Size = New System.Drawing.Size(24, 20)
        Me.btnFind.TabIndex = 14
        Me.btnFind.Text = "..."
        '
        'txtCustomer
        '
        Me.txtCustomer.Location = New System.Drawing.Point(94, 99)
        Me.txtCustomer.Name = "txtCustomer"
        Me.txtCustomer.Size = New System.Drawing.Size(164, 20)
        Me.txtCustomer.TabIndex = 13
        '
        'lblCustomer
        '
        Me.lblCustomer.AutoSize = true
        Me.lblCustomer.Location = New System.Drawing.Point(16, 102)
        Me.lblCustomer.Name = "lblCustomer"
        Me.lblCustomer.Size = New System.Drawing.Size(45, 13)
        Me.lblCustomer.TabIndex = 12
        Me.lblCustomer.Text = "Cliente :"
        '
        'Label4
        '
        Me.Label4.Location = New System.Drawing.Point(16, 128)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(56, 15)
        Me.Label4.TabIndex = 19
        Me.Label4.Text = "Sucursal:"
        '
        'Label2
        '
        Me.Label2.AutoSize = true
        Me.Label2.Location = New System.Drawing.Point(16, 52)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(62, 13)
        Me.Label2.TabIndex = 17
        Me.Label2.Text = "Fecha final:"
        '
        'gpTitle
        '
        Me.gpTitle.Controls.Add(Me.txtLeyenda)
        Me.gpTitle.Location = New System.Drawing.Point(2, 253)
        Me.gpTitle.Name = "gpTitle"
        Me.gpTitle.Size = New System.Drawing.Size(361, 111)
        Me.gpTitle.TabIndex = 18
        Me.gpTitle.TabStop = false
        Me.gpTitle.Text = "Leyenda para el informe"
        '
        'txtLeyenda
        '
        Me.txtLeyenda.Location = New System.Drawing.Point(8, 15)
        Me.txtLeyenda.Multiline = true
        Me.txtLeyenda.Name = "txtLeyenda"
        Me.txtLeyenda.Size = New System.Drawing.Size(347, 89)
        Me.txtLeyenda.TabIndex = 19
        '
        'btnConfirma
        '
        Me.btnConfirma.Enabled = false
        Me.btnConfirma.Location = New System.Drawing.Point(293, 370)
        Me.btnConfirma.Name = "btnConfirma"
        Me.btnConfirma.Size = New System.Drawing.Size(64, 21)
        Me.btnConfirma.TabIndex = 20
        Me.btnConfirma.Text = "Aceptar"
        '
        'frmCustomerBilling
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.Controls.Add(Me.btnConfirma)
        Me.Controls.Add(Me.gpTitle)
        Me.Controls.Add(Me.GroupBox1)
        Me.Name = "frmCustomerBilling"
        Me.Size = New System.Drawing.Size(367, 394)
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
                lblNameCustomer.Text = IIf(objCustomer.TipoDocumento <> 4, Trim(objCustomer.ThirdParty.FirstName) + " " + Trim(objCustomer.ThirdParty.LastName), Trim(objCustomer.ThirdParty.FirstName))
            End If
            ofrmSearch = Nothing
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

            Dim objDatabase As New DataBaseCompV2.clsDbOperation

            objDatabase.SPName = "sp_ReadInvoiceDetail"

            Dim strNomInforme As String
            strNomInforme = "rptCustomerBilling.rpt"

            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            objParameters = New Collection

            AddParameter("@InitialDate", DbType.DateTime, Me.dtpDateIni.Value, ParameterDirection.Input)
            AddParameter("@FinalDate", DbType.DateTime, Me.dtpDateEnd.Value, ParameterDirection.Input)
            AddParameter("@cusThirdPartyId", DbType.Int32, Me.lblCustomer.Tag, ParameterDirection.Input)

            If Me.ChkAllTravelAgencyBranches.Checked Then
                AddParameter("@TravelAgencyBranchId", DbType.Int32, 0, ParameterDirection.Input)
            Else
                AddParameter("@TravelAgencyBranchId", DbType.Int32, Me.CmbTravelAgencyBranch.SelectedValue, ParameterDirection.Input)
            End If

            If objDatabase.ExecuteSP(objParameters) Then

                Dim dsClientesCC As DataSet
                dsClientesCC = objDatabase.Dataset

                Dim rptReport As New Integra_Report.Integra_report.ReportDocument
                Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table

                rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Sales\" & strNomInforme)
                rptReport.SetParameterValue("InitialDate", Me.dtpDateIni.Value)
                rptReport.SetParameterValue("FinalDate", Me.dtpDateEnd.Value)
                rptReport.SetParameterValue("Comentario", txtLeyenda.Text)
                rptReport.SetParameterValue("Agency", gstrtravelAgencyName)
                If cboMoneda.Text = "COP" Then
                    rptReport.SetParameterValue("COPCoin", 1)
                Else
                    rptReport.SetParameterValue("COPCoin", 0)
                End If

                tbCurrent = rptReport.Database.Tables(0)
                tbCurrent.SetDataSource(dsClientesCC.Tables(0))

                Dim objfrmReportView As frmReportView
                objfrmReportView = New frmReportView
                objfrmReportView.Tittle = Me.Tittle
                objfrmReportView.Source = rptReport
                objfrmReportView.WindowState = FormWindowState.Maximized

                objfrmReportView.Show()
                objfrmReportView = Nothing

                dsClientesCC = Nothing

            Else
                MsgBox("Error al generar el reporte " & _
                        objDatabase.ErrorNumber.ToString & _
                        objDatabase.ErrorDescription)
            End If

        End Sub

        Private Sub frmEstadodeCuenta_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            'frmPrim = Me.ParentForm
            gTlbDeActivateNavigation()
            gTlbDeActivatedEdition()
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
            gTlbSaveToolBarState(Me.Name)
            'Obtain the default format report

            Me.ListTravelAgencyBranches()

            Call LoadCoins()

        End Sub

        Private Sub ListTravelAgencyBranches()


            Dim dsTravelAgencyBranches As New DataSet
            Dim tblBranches As New DataTable("Branches")
            tblBranches.Columns.Add("ID", System.Type.GetType("System.Int32"))
            tblBranches.Columns.Add("Name", System.Type.GetType("System.String"))
            dsTravelAgencyBranches.Tables.Add(tblBranches)
            Dim dsCopy As DataSet = dsTravelAgencyBranches.Clone()

            Dim objOficce As Object

            For Each objOficce In gcolTravelAgencyBranches

                Dim drNewRow As DataRow = _
                    dsTravelAgencyBranches.Tables("Branches").NewRow

                drNewRow("ID") = objOficce.ID
                drNewRow("Name") = objOficce.Name
                dsTravelAgencyBranches.Tables("Branches").Rows.Add(drNewRow)

                Dim drNewRow1 As DataRow = _
                                dsCopy.Tables("Branches").NewRow

                drNewRow1("ID") = objOficce.ID
                drNewRow1("Name") = objOficce.Name
                dsCopy.Tables("Branches").Rows.Add(drNewRow1)

            Next
            objOficce = Nothing

            Try
                Me.CmbTravelAgencyBranch.DataSource = Nothing
                Me.CmbTravelAgencyBranch.Items.Clear()

                Me.CmbTravelAgencyBranch.DataSource = dsTravelAgencyBranches.Tables(0)
                Me.CmbTravelAgencyBranch.DisplayMember = "Name"
                Me.CmbTravelAgencyBranch.ValueMember = "ID"


            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                dsTravelAgencyBranches = Nothing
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

        Private Sub ChkAllTravelAgencyBranches_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ChkAllTravelAgencyBranches.CheckedChanged
            If Me.ChkAllTravelAgencyBranches.Checked = True Then
                Me.CmbTravelAgencyBranch.Enabled = False
            Else
                Me.CmbTravelAgencyBranch.Enabled = True
            End If
        End Sub

        Private Sub lblNameCustomer_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles lblNameCustomer.TextChanged
            If Me.lblCustomer.Text = "" Then
                Me.btnConfirma.Enabled = False
            Else
                Me.btnConfirma.Enabled = True
            End If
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
                        cboMoneda.Items.Add(drCoin("IATACODE"))
                        ReDim Preserve LocalCoin(i)
                        LocalCoin(i) = drCoin("islocal")
                        i += 1
                    Loop
                    objDb = Nothing

                    For i = 0 To LocalCoin.GetUpperBound(0)
                        If LocalCoin(i) = True Then
                            cboMoneda.SelectedIndex = i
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

