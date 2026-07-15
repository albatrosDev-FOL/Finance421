Imports DB_Component_V2
Imports CrystalDecisions.CrystalReports.Engine
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.IO

Namespace Reports
    Public Class frmCustomerTicketsAndOthers
        Inherits IntegraMenuUserC.ucIntegraBase
        Public Event Desechar(ByVal TagID As Integer)

        Dim IdCustomer As Integer
        Dim IdTravelAgencyBranch As Integer
        Dim IdSupplier As Integer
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
        Friend WithEvents txtCustomer As System.Windows.Forms.TextBox
        Friend WithEvents btnFind As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents lblCustomer As System.Windows.Forms.Label
        Friend WithEvents btnConfirma As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents lblNameCustomer As System.Windows.Forms.Label
        Friend WithEvents Label4 As System.Windows.Forms.Label
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents dtpDateIni As System.Windows.Forms.DateTimePicker
        Friend WithEvents dtpDateEnd As System.Windows.Forms.DateTimePicker
        Friend WithEvents CmbTravelAgencyBranch As System.Windows.Forms.ComboBox
        Friend WithEvents ChkAllTravelAgencyBranches As System.Windows.Forms.CheckBox
        Friend WithEvents chkAllSupplier As System.Windows.Forms.CheckBox
        Friend WithEvents Label3 As System.Windows.Forms.Label
        Friend WithEvents btnFindSupplier As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtSupplier As System.Windows.Forms.TextBox
        Friend WithEvents lblSupplierName As System.Windows.Forms.Label
        Friend WithEvents cboMoneda As System.Windows.Forms.ComboBox
        Friend WithEvents Label5 As System.Windows.Forms.Label

        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmCustomerTicketsAndOthers))
        Me.Label1 = New IntegraMenuUserC.uscLabel()
        Me.dtpDateIni = New System.Windows.Forms.DateTimePicker()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.Label5 = New IntegraMenuUserC.uscLabel()
        Me.cboMoneda = New System.Windows.Forms.ComboBox()
        Me.lblSupplierName = New IntegraMenuUserC.uscLabel()
        Me.btnFindSupplier = New IntegraMenuUserC.uscIntegraBoton()
        Me.txtSupplier = New System.Windows.Forms.TextBox()
        Me.chkAllSupplier = New System.Windows.Forms.CheckBox()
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
        Me.btnConfirma = New IntegraMenuUserC.uscIntegraBoton()
        Me.GroupBox1.SuspendLayout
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
        Me.Label1.Location = New System.Drawing.Point(10, 28)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(69, 13)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Fecha inicial:"
        '
        'dtpDateIni
        '
        Me.dtpDateIni.CustomFormat = "dd/MM/yyyy"
        Me.dtpDateIni.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpDateIni.Location = New System.Drawing.Point(96, 22)
        Me.dtpDateIni.Name = "dtpDateIni"
        Me.dtpDateIni.Size = New System.Drawing.Size(144, 20)
        Me.dtpDateIni.TabIndex = 1
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.Label5)
        Me.GroupBox1.Controls.Add(Me.cboMoneda)
        Me.GroupBox1.Controls.Add(Me.lblSupplierName)
        Me.GroupBox1.Controls.Add(Me.btnFindSupplier)
        Me.GroupBox1.Controls.Add(Me.txtSupplier)
        Me.GroupBox1.Controls.Add(Me.chkAllSupplier)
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
        Me.GroupBox1.Location = New System.Drawing.Point(3, 57)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(436, 306)
        Me.GroupBox1.TabIndex = 4
        Me.GroupBox1.TabStop = false
        '
        'Label5
        '
        Me.Label5.AutoSize = true
        Me.Label5.Location = New System.Drawing.Point(10, 256)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(46, 13)
        Me.Label5.TabIndex = 29
        Me.Label5.Text = "Moneda"
        '
        'cboMoneda
        '
        Me.cboMoneda.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboMoneda.Items.AddRange(New Object() {"COP", "USD"})
        Me.cboMoneda.Location = New System.Drawing.Point(96, 253)
        Me.cboMoneda.Name = "cboMoneda"
        Me.cboMoneda.Size = New System.Drawing.Size(144, 21)
        Me.cboMoneda.TabIndex = 28
        '
        'lblSupplierName
        '
        Me.lblSupplierName.Location = New System.Drawing.Point(11, 205)
        Me.lblSupplierName.Name = "lblSupplierName"
        Me.lblSupplierName.Size = New System.Drawing.Size(321, 41)
        Me.lblSupplierName.TabIndex = 27
        Me.lblSupplierName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'btnFindSupplier
        '
        Me.btnFindSupplier.Location = New System.Drawing.Point(338, 178)
        Me.btnFindSupplier.Name = "btnFindSupplier"
        Me.btnFindSupplier.Size = New System.Drawing.Size(22, 19)
        Me.btnFindSupplier.TabIndex = 26
        Me.btnFindSupplier.Text = "..."
        '
        'txtSupplier
        '
        Me.txtSupplier.Location = New System.Drawing.Point(96, 177)
        Me.txtSupplier.Name = "txtSupplier"
        Me.txtSupplier.Size = New System.Drawing.Size(236, 20)
        Me.txtSupplier.TabIndex = 25
        '
        'chkAllSupplier
        '
        Me.chkAllSupplier.AutoSize = true
        Me.chkAllSupplier.Checked = true
        Me.chkAllSupplier.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkAllSupplier.Location = New System.Drawing.Point(364, 181)
        Me.chkAllSupplier.Name = "chkAllSupplier"
        Me.chkAllSupplier.Size = New System.Drawing.Size(56, 17)
        Me.chkAllSupplier.TabIndex = 24
        Me.chkAllSupplier.Text = "Todas"
        '
        'Label3
        '
        Me.Label3.AutoSize = true
        Me.Label3.Location = New System.Drawing.Point(10, 181)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(59, 13)
        Me.Label3.TabIndex = 23
        Me.Label3.Text = "Proveedor:"
        '
        'dtpDateEnd
        '
        Me.dtpDateEnd.CustomFormat = "dd/MM/yyyy"
        Me.dtpDateEnd.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpDateEnd.Location = New System.Drawing.Point(96, 48)
        Me.dtpDateEnd.Name = "dtpDateEnd"
        Me.dtpDateEnd.Size = New System.Drawing.Size(144, 20)
        Me.dtpDateEnd.TabIndex = 21
        '
        'ChkAllTravelAgencyBranches
        '
        Me.ChkAllTravelAgencyBranches.AutoSize = true
        Me.ChkAllTravelAgencyBranches.Checked = true
        Me.ChkAllTravelAgencyBranches.CheckState = System.Windows.Forms.CheckState.Checked
        Me.ChkAllTravelAgencyBranches.Location = New System.Drawing.Point(364, 154)
        Me.ChkAllTravelAgencyBranches.Name = "ChkAllTravelAgencyBranches"
        Me.ChkAllTravelAgencyBranches.Size = New System.Drawing.Size(56, 17)
        Me.ChkAllTravelAgencyBranches.TabIndex = 20
        Me.ChkAllTravelAgencyBranches.Text = "Todas"
        '
        'CmbTravelAgencyBranch
        '
        Me.CmbTravelAgencyBranch.Enabled = false
        Me.CmbTravelAgencyBranch.Location = New System.Drawing.Point(96, 150)
        Me.CmbTravelAgencyBranch.Name = "CmbTravelAgencyBranch"
        Me.CmbTravelAgencyBranch.Size = New System.Drawing.Size(234, 21)
        Me.CmbTravelAgencyBranch.TabIndex = 18
        '
        'lblNameCustomer
        '
        Me.lblNameCustomer.Location = New System.Drawing.Point(10, 102)
        Me.lblNameCustomer.Name = "lblNameCustomer"
        Me.lblNameCustomer.Size = New System.Drawing.Size(321, 38)
        Me.lblNameCustomer.TabIndex = 15
        Me.lblNameCustomer.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'btnFind
        '
        Me.btnFind.Location = New System.Drawing.Point(339, 75)
        Me.btnFind.Name = "btnFind"
        Me.btnFind.Size = New System.Drawing.Size(22, 19)
        Me.btnFind.TabIndex = 14
        Me.btnFind.Text = "..."
        '
        'txtCustomer
        '
        Me.txtCustomer.Location = New System.Drawing.Point(96, 74)
        Me.txtCustomer.Name = "txtCustomer"
        Me.txtCustomer.Size = New System.Drawing.Size(234, 20)
        Me.txtCustomer.TabIndex = 13
        '
        'lblCustomer
        '
        Me.lblCustomer.AutoSize = true
        Me.lblCustomer.Location = New System.Drawing.Point(10, 77)
        Me.lblCustomer.Name = "lblCustomer"
        Me.lblCustomer.Size = New System.Drawing.Size(45, 13)
        Me.lblCustomer.TabIndex = 12
        Me.lblCustomer.Text = "Cliente :"
        '
        'Label4
        '
        Me.Label4.AutoSize = true
        Me.Label4.Location = New System.Drawing.Point(10, 155)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(51, 13)
        Me.Label4.TabIndex = 19
        Me.Label4.Text = "Sucursal:"
        '
        'Label2
        '
        Me.Label2.AutoSize = true
        Me.Label2.Location = New System.Drawing.Point(10, 53)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(62, 13)
        Me.Label2.TabIndex = 17
        Me.Label2.Text = "Fecha final:"
        '
        'btnConfirma
        '
        Me.btnConfirma.Enabled = false
        Me.btnConfirma.Location = New System.Drawing.Point(366, 369)
        Me.btnConfirma.Name = "btnConfirma"
        Me.btnConfirma.Size = New System.Drawing.Size(64, 21)
        Me.btnConfirma.TabIndex = 20
        Me.btnConfirma.Text = "Aceptar"
        '
        'frmCustomerTicketsAndOthers
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.Controls.Add(Me.btnConfirma)
        Me.Controls.Add(Me.GroupBox1)
        Me.Name = "frmCustomerTicketsAndOthers"
        Me.Size = New System.Drawing.Size(460, 403)
        Me.Controls.SetChildIndex(Me.GroupBox1, 0)
        Me.Controls.SetChildIndex(Me.btnConfirma, 0)
        Me.GroupBox1.ResumeLayout(false)
        Me.GroupBox1.PerformLayout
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
            Dim MyTable As CrystalDecisions.CrystalReports.Engine.Table
            Dim myLogin As CrystalDecisions.Shared.TableLogOnInfo
            Dim dateIni As Date
            Dim dateEnd As Date

            IdCustomer = Me.lblCustomer.Tag

            If Me.ChkAllTravelAgencyBranches.Checked Then
                IdTravelAgencyBranch = 0
            Else
                IdTravelAgencyBranch = Me.CmbTravelAgencyBranch.SelectedValue
            End If


            If Me.chkAllSupplier.Checked = False And Not IsNumeric(Me.lblSupplierName.Tag) Then
                MsgBox("Seleccione un proveedor para presentar el informe")
                Exit Sub
            End If

            If Me.chkAllSupplier.Checked Then
                IdSupplier = 0
            Else
                IdSupplier = Me.lblSupplierName.Tag
            End If

            '---------------------------------------------------------

            Dim objDatabase As New DataBaseCompV2.clsDbOperation

            objDatabase.SPName = "sp_ReadInvoiceDetail"

            Dim strNomInforme As String
            strNomInforme = "rptCustomerTicketAndOthers.rpt"

            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            objParameters = New Collection

            AddParameter("@InitialDate", DbType.DateTime, Me.dtpDateIni.Value, ParameterDirection.Input)
            AddParameter("@FinalDate", DbType.DateTime, Me.dtpDateEnd.Value, ParameterDirection.Input)
            AddParameter("@cusThirdPartyId", DbType.Int32, Me.lblCustomer.Tag, ParameterDirection.Input)
            AddParameter("@ShowItinerary", DbType.Boolean, True, ParameterDirection.Input)


            AddParameter("@TravelAgencyBranchId", DbType.Int32, IdTravelAgencyBranch, ParameterDirection.Input)
            AddParameter("@supThirdPartyId", DbType.Int32, IdSupplier, ParameterDirection.Input)


            If objDatabase.ExecuteSP(objParameters) Then

                Dim dsClientesCC As DataSet
                dsClientesCC = objDatabase.Dataset

                Dim rptReport As New Integra_Report.Integra_report.ReportDocument
                Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table

                rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Customer\" & strNomInforme)
                rptReport.SetParameterValue("InitialDate", Me.dtpDateIni.Value)
                rptReport.SetParameterValue("FinalDate", Me.dtpDateEnd.Value)
                rptReport.SetParameterValue("Coin", Me.cboMoneda.Text)
                rptReport.SetParameterValue("Agency", gstrtravelAgencyName)

                tbCurrent = rptReport.Database.Tables(0)
                tbCurrent.SetDataSource(dsClientesCC.Tables(0))

                Dim objfrmReportView As frmReportView
                objfrmReportView = New frmReportView
                '  objfrmReportView.MdiParent = Me.MdiParent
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
            gTlbDeActivateNavigation()
            gTlbDeActivatedEdition()
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
            gTlbSaveToolBarState(Me.Name)
            'Obtain the default format report

            Me.lblSupplierName.Tag = ""

            Me.ListTravelAgencyBranches()
            Me.cboMoneda.SelectedIndex = 0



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

        Private Sub ListSuppliers()





            'Dim dsTravelAgencyBranches As New DataSet
            'Dim tblBranches As New DataTable("Branches")
            'tblBranches.Columns.Add("ID", System.Type.GetType("System.Int32"))
            'tblBranches.Columns.Add("Name", System.Type.GetType("System.String"))
            'dsTravelAgencyBranches.Tables.Add(tblBranches)
            'Dim dsCopy As DataSet = dsTravelAgencyBranches.Clone()

            'Dim objOficce As Object

            'For Each objOficce In gcolTravelAgencyBranches

            '    Dim drNewRow As DataRow = _
            '        dsTravelAgencyBranches.Tables("Branches").NewRow

            '    drNewRow("ID") = objOficce.ID
            '    drNewRow("Name") = objOficce.Name
            '    dsTravelAgencyBranches.Tables("Branches").Rows.Add(drNewRow)

            '    Dim drNewRow1 As DataRow = _
            '                    dsCopy.Tables("Branches").NewRow

            '    drNewRow1("ID") = objOficce.ID
            '    drNewRow1("Name") = objOficce.Name
            '    dsCopy.Tables("Branches").Rows.Add(drNewRow1)

            'Next
            'objOficce = Nothing

            'Try
            '    Me.CmbTravelAgencyBranch.DataSource = Nothing
            '    Me.CmbTravelAgencyBranch.Items.Clear()

            '    Me.CmbTravelAgencyBranch.DataSource = dsTravelAgencyBranches.Tables(0)
            '    Me.CmbTravelAgencyBranch.DisplayMember = "Name"
            '    Me.CmbTravelAgencyBranch.ValueMember = "ID"


            'Catch ex As Exception
            '    MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            'Finally
            '    dsTravelAgencyBranches = Nothing
            'End Try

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

        Private Sub chkAllSupplier_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAllSupplier.CheckedChanged
            If Me.chkAllSupplier.Checked = True Then
                Me.txtSupplier.Enabled = False
                Me.btnFindSupplier.Enabled = False
            Else
                Me.txtSupplier.Enabled = True
                Me.btnFindSupplier.Enabled = True
            End If
        End Sub


        Private Sub btnFindSupplier_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFindSupplier.Click
            Dim objSuppliers As New Suppliers.clsSuppliers
            Dim ofrmSearch As New frmCustomerSearch
            ofrmSearch.ThirdPartyTypeID = 2
            ofrmSearch.ShowDialog()
            If ofrmSearch.OK Then
                objSuppliers = ofrmSearch.Supplier
                Me.lblSupplierName.Text = ofrmSearch.ThirdPartyName
                Me.txtSupplier.Text = objSuppliers.ThirdParty.DocumentNumber
                Me.lblSupplierName.Tag = objSuppliers.ThirdPartyID.ToString

            End If
            ofrmSearch = Nothing
        End Sub

        Private Sub txtSupplier_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSupplier.TextChanged

        End Sub

        Private Sub txtSupplier_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSupplier.LostFocus
            Dim dsclient As DataSet
            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.SPName = "sp_ListProveedor"
            objParameters = New Collection
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            Dim DocumentNumber As String
            Dim FirstName As String
            Dim LastName As String

            DocumentNumber = Me.txtSupplier.Text

            AddParameter("@strDocumentNumber", DbType.String, DocumentNumber, ParameterDirection.Input)
            AddParameter("@strFirstName", DbType.String, "%%", ParameterDirection.Input)
            AddParameter("@strLastName", DbType.String, "%%", ParameterDirection.Input)

            If objDatabase.ExecuteSP(objParameters) Then

                dsclient = objDatabase.Dataset

                If dsclient.Tables(0).Rows.Count = 0 Then   ' no existe el nit

                    Dim obj As Object
                    btnFindSupplier_Click(obj, System.EventArgs.Empty)

                Else

                    Me.lblSupplierName.Text = IIf(dsclient.Tables(0).Rows(0).Item("DocumentTypeId") <> 4, dsclient.Tables(0).Rows(0).Item("LastName") & " " &
                            dsclient.Tables(0).Rows(0).Item("FirstName"), dsclient.Tables(0).Rows(0).Item("FirstName"))
                    lblSupplierName.Tag = dsclient.Tables(0).Rows(0).Item("ID")

                End If

            Else

                Dim oo As Object
                Dim ii As System.EventArgs

            End If

            dsclient = Nothing

        End Sub
    End Class

End Namespace
