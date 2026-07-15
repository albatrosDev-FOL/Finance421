Imports DB_Component_V2
Imports CrystalDecisions.CrystalReports.Engine
Imports System.Windows.Forms
Imports BackOffice.Backoffice
Imports System.IO

Namespace PortafolioManagement
    Public Class frmExtractAndMovements
        Inherits IntegraMenuUserC.ucIntegraBase
        Public Event Desechar(ByVal TagID As Integer)

        Dim IdCustomer As Integer
        Dim FechaInicio As Date
        Dim FechaCorte As Date
        Dim FechaIniSaldo As Date
        Private objParameters As Collection
        Private frmPrim As frmMain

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
        Friend WithEvents lblNameCustomer As System.Windows.Forms.Label
        Friend WithEvents btnFind As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtCustomer As System.Windows.Forms.TextBox
        Friend WithEvents lblCustomer As System.Windows.Forms.Label
        Friend WithEvents rdbtnAllCustomer As System.Windows.Forms.RadioButton
        Friend WithEvents rdbtnOneCustomer As System.Windows.Forms.RadioButton
        Friend WithEvents Label3 As System.Windows.Forms.Label
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents dtpCorte As System.Windows.Forms.DateTimePicker
        Friend WithEvents btnConfirma As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents grSeleccion As System.Windows.Forms.GroupBox
        Friend WithEvents lblDesde As System.Windows.Forms.Label
        Friend WithEvents dtpDesde As System.Windows.Forms.DateTimePicker
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmExtractAndMovements))
        Me.grSeleccion = New System.Windows.Forms.GroupBox()
        Me.dtpDesde = New System.Windows.Forms.DateTimePicker()
        Me.lblDesde = New IntegraMenuUserC.uscLabel()
        Me.lblNameCustomer = New IntegraMenuUserC.uscLabel()
        Me.btnFind = New IntegraMenuUserC.uscIntegraBoton()
        Me.txtCustomer = New System.Windows.Forms.TextBox()
        Me.lblCustomer = New IntegraMenuUserC.uscLabel()
        Me.rdbtnAllCustomer = New System.Windows.Forms.RadioButton()
        Me.rdbtnOneCustomer = New System.Windows.Forms.RadioButton()
        Me.Label3 = New IntegraMenuUserC.uscLabel()
        Me.Label1 = New IntegraMenuUserC.uscLabel()
        Me.dtpCorte = New System.Windows.Forms.DateTimePicker()
        Me.btnConfirma = New IntegraMenuUserC.uscIntegraBoton()
        Me.grSeleccion.SuspendLayout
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
        'grSeleccion
        '
        Me.grSeleccion.Controls.Add(Me.dtpDesde)
        Me.grSeleccion.Controls.Add(Me.lblDesde)
        Me.grSeleccion.Controls.Add(Me.lblNameCustomer)
        Me.grSeleccion.Controls.Add(Me.btnFind)
        Me.grSeleccion.Controls.Add(Me.txtCustomer)
        Me.grSeleccion.Controls.Add(Me.lblCustomer)
        Me.grSeleccion.Controls.Add(Me.rdbtnAllCustomer)
        Me.grSeleccion.Controls.Add(Me.rdbtnOneCustomer)
        Me.grSeleccion.Controls.Add(Me.Label3)
        Me.grSeleccion.Controls.Add(Me.Label1)
        Me.grSeleccion.Controls.Add(Me.dtpCorte)
        Me.grSeleccion.Location = New System.Drawing.Point(3, 56)
        Me.grSeleccion.Name = "grSeleccion"
        Me.grSeleccion.Size = New System.Drawing.Size(482, 111)
        Me.grSeleccion.TabIndex = 0
        Me.grSeleccion.TabStop = false
        '
        'dtpDesde
        '
        Me.dtpDesde.CustomFormat = "dd/MM/yyyy"
        Me.dtpDesde.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpDesde.Location = New System.Drawing.Point(52, 22)
        Me.dtpDesde.Name = "dtpDesde"
        Me.dtpDesde.Size = New System.Drawing.Size(116, 20)
        Me.dtpDesde.TabIndex = 1
        '
        'lblDesde
        '
        Me.lblDesde.AutoSize = true
        Me.lblDesde.Location = New System.Drawing.Point(6, 22)
        Me.lblDesde.Name = "lblDesde"
        Me.lblDesde.Size = New System.Drawing.Size(41, 13)
        Me.lblDesde.TabIndex = 15
        Me.lblDesde.Text = "Desde:"
        '
        'lblNameCustomer
        '
        Me.lblNameCustomer.AutoSize = true
        Me.lblNameCustomer.Location = New System.Drawing.Point(212, 74)
        Me.lblNameCustomer.Name = "lblNameCustomer"
        Me.lblNameCustomer.Size = New System.Drawing.Size(0, 13)
        Me.lblNameCustomer.TabIndex = 9
        Me.lblNameCustomer.Tag = "0"
        Me.lblNameCustomer.Visible = false
        '
        'btnFind
        '
        Me.btnFind.Location = New System.Drawing.Point(184, 74)
        Me.btnFind.Name = "btnFind"
        Me.btnFind.Size = New System.Drawing.Size(22, 19)
        Me.btnFind.TabIndex = 8
        Me.btnFind.Text = "..."
        Me.btnFind.Visible = false
        '
        'txtCustomer
        '
        Me.txtCustomer.Location = New System.Drawing.Point(52, 74)
        Me.txtCustomer.Name = "txtCustomer"
        Me.txtCustomer.Size = New System.Drawing.Size(132, 20)
        Me.txtCustomer.TabIndex = 7
        Me.txtCustomer.Visible = false
        '
        'lblCustomer
        '
        Me.lblCustomer.AutoSize = true
        Me.lblCustomer.Location = New System.Drawing.Point(6, 74)
        Me.lblCustomer.Name = "lblCustomer"
        Me.lblCustomer.Size = New System.Drawing.Size(45, 13)
        Me.lblCustomer.TabIndex = 6
        Me.lblCustomer.Text = "Cliente :"
        Me.lblCustomer.Visible = false
        '
        'rdbtnAllCustomer
        '
        Me.rdbtnAllCustomer.AutoSize = true
        Me.rdbtnAllCustomer.Checked = true
        Me.rdbtnAllCustomer.Location = New System.Drawing.Point(152, 48)
        Me.rdbtnAllCustomer.Name = "rdbtnAllCustomer"
        Me.rdbtnAllCustomer.Size = New System.Drawing.Size(111, 17)
        Me.rdbtnAllCustomer.TabIndex = 4
        Me.rdbtnAllCustomer.TabStop = true
        Me.rdbtnAllCustomer.Text = "Todos los Clientes"
        '
        'rdbtnOneCustomer
        '
        Me.rdbtnOneCustomer.AutoSize = true
        Me.rdbtnOneCustomer.Location = New System.Drawing.Point(313, 48)
        Me.rdbtnOneCustomer.Name = "rdbtnOneCustomer"
        Me.rdbtnOneCustomer.Size = New System.Drawing.Size(73, 17)
        Me.rdbtnOneCustomer.TabIndex = 5
        Me.rdbtnOneCustomer.Text = "Un cliente"
        '
        'Label3
        '
        Me.Label3.AutoSize = true
        Me.Label3.Location = New System.Drawing.Point(6, 49)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(109, 13)
        Me.Label3.TabIndex = 3
        Me.Label3.Text = "Desea Estados para :"
        '
        'Label1
        '
        Me.Label1.AutoSize = true
        Me.Label1.Location = New System.Drawing.Point(192, 22)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(38, 13)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "Hasta:"
        '
        'dtpCorte
        '
        Me.dtpCorte.CustomFormat = "dd/MM/yyyy"
        Me.dtpCorte.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpCorte.Location = New System.Drawing.Point(240, 22)
        Me.dtpCorte.Name = "dtpCorte"
        Me.dtpCorte.Size = New System.Drawing.Size(96, 20)
        Me.dtpCorte.TabIndex = 2
        '
        'btnConfirma
        '
        Me.btnConfirma.Location = New System.Drawing.Point(421, 179)
        Me.btnConfirma.Name = "btnConfirma"
        Me.btnConfirma.Size = New System.Drawing.Size(64, 21)
        Me.btnConfirma.TabIndex = 10
        Me.btnConfirma.Text = "Aceptar"
        '
        'frmExtractAndMovements
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.Controls.Add(Me.btnConfirma)
        Me.Controls.Add(Me.grSeleccion)
        Me.Name = "frmExtractAndMovements"
        Me.Size = New System.Drawing.Size(488, 203)
        Me.Controls.SetChildIndex(Me.grSeleccion, 0)
        Me.Controls.SetChildIndex(Me.btnConfirma, 0)
        Me.grSeleccion.ResumeLayout(false)
        Me.grSeleccion.PerformLayout
        Me.ResumeLayout(false)

End Sub

#End Region

        Private Sub rdbtnAllCustomer_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdbtnAllCustomer.CheckedChanged
            lblNameCustomer.Tag = "0"
            txtCustomer.Text = ""
            lblNameCustomer.Text = ""
        End Sub

        Private Sub btnFind_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFind.Click
            Dim objCustomer As New Customer.clsCustomer
            Dim ofrmSearch As New frmCustomerSearch
            ofrmSearch.ThirdPartyTypeID = 1
            ofrmSearch.SearchName = "Buscar Cliente"
            ofrmSearch.ShowDialog()
            If ofrmSearch.OK Then
                objCustomer = ofrmSearch.Customer
                lblNameCustomer.Tag = objCustomer.ThirdParty.ID
                txtCustomer.Text = objCustomer.ThirdParty.DocumentNumber
                lblNameCustomer.Text = IIf(objCustomer.TipoDocumento <> 4, Trim(objCustomer.ThirdParty.FirstName) + " " + Trim(objCustomer.ThirdParty.LastName), Trim(objCustomer.ThirdParty.FirstName))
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

        Private Sub btnConfirma_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnConfirma.Click
            If rdbtnAllCustomer.Checked = True Then
                IdCustomer = 0
            Else
                IdCustomer = CInt(lblNameCustomer.Tag)
            End If
            FechaInicio = dtpDesde.Value
            FechaCorte = dtpCorte.Value
            FechaIniSaldo = dtpDesde.Value

            Dim datFechaI As Date
            Dim datFechaC As Date
            Dim datFechaS As Date

            datFechaI = New Date(dtpDesde.Value.Year, dtpDesde.Value.Month, dtpDesde.Value.Day, 0, 0, 1)
            datFechaC = New Date(dtpCorte.Value.Year, dtpCorte.Value.Month, dtpCorte.Value.Day, 23, 59, 0)
            datFechaS = New Date(dtpDesde.Value.Year, dtpDesde.Value.Month, dtpDesde.Value.Day, 0, 0, 1)


            FechaInicio = datFechaI
            FechaCorte = datFechaC
            FechaIniSaldo = datFechaS


            If FechaInicio > FechaCorte Then
                MessageBox.Show("Fecha Inicial mayor a Fecha final. Por favor Verifique !", "Extractos y Movimientos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            Else
                PrintExtracto(IdCustomer, FechaInicio, FechaCorte, FechaIniSaldo)
            End If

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

        Private Function PrintExtracto(ByVal IdCustomer As Integer, ByVal FechaInicio As Date, ByVal FechaCorte As Date, ByVal FechaIniSaldo As Date)
            Dim rptReport As New Integra_Report.Integra_report.ReportDocument
            Dim oCrParam As New CrystalDecisions.Shared.ParameterField
            Dim objfrmReportView As frmReportView
            Dim MyTable As CrystalDecisions.CrystalReports.Engine.Table
            Dim myLogin As CrystalDecisions.Shared.TableLogOnInfo

            Try
                rptReport.Load((Directory.GetCurrentDirectory().ToString() & "\Reports") & "\AnalisisOfPortfolio\rtpExtraMove.rpt")
                rptReport.SetDatabaseLogon(gstrDBUser, gstrDBPassword, gstrDBServerName, gstrDBName)
                rptReport.Refresh()

                rptReport.SetParameterValue("@IdCustomer", IdCustomer)
                rptReport.SetParameterValue("@FechaInicio", Format(FechaInicio, "dd/MM/yyyy"))
                rptReport.SetParameterValue("@FechaCorte", Format(FechaCorte, "dd/MM/yyyy"))
                rptReport.SetParameterValue("@FechaIniSaldo", Format(FechaIniSaldo, "dd/MM/yyyy"))

                For Each MyTable In rptReport.Database.Tables
                    myLogin = MyTable.LogOnInfo
                    myLogin.ConnectionInfo.Password = gstrDBPassword
                    myLogin.ConnectionInfo.UserID = gstrDBUser
                    MyTable.ApplyLogOnInfo(myLogin)
                Next

                objfrmReportView = New frmReportView
                objfrmReportView.Tittle = Me.Tittle
                objfrmReportView.Source = rptReport
                objfrmReportView.Show()
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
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
            Dim objCustomer As New Customer.clsCustomer
            If Len(txtCustomer.Text) > 0 Then
                Try
                    With objCustomer
                        .UdlFileName = gstrBackOfficeUDLName
                        .ThirdParty.TravelAgencyBranchID = gintTravelAgencyBranchID
                        ''aqui
                        .ThirdParty.DocumentNumber = txtCustomer.Text
                        .ThirdParty.FirstName = "%"
                        .ThirdParty.LastName = "%"
                        .Load()

                        If .ID > 0 Then
                            lblNameCustomer.Text = .ThirdParty.FirstName + " " + .ThirdParty.LastName
                            lblNameCustomer.Tag = objCustomer.ID
                            txtCustomer.Text = objCustomer.ThirdParty.DocumentNumber
                        Else
                            Call btnFind_Click(sender, e)
                        End If
                    End With
                Catch ex As Exception
                    MessageBox.Show("Cliente no encontrado", "Otras Notas Crédito", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                End Try
            End If
        End Sub

        Private Sub frmExtractAndMovements_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)

            Call gTlbSaveToolBarState(Me.Name)
        End Sub

        'Private Sub frmExtractAndMovements_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        '    Call gTlbRestoreToolBarState(Me.Name)
        'End Sub

        'Private Sub frmExtractAndMovements_Deactivate(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Deactivate
        '    Call gTlbActivateNavigation()
        '    Call gTlbActivatedEdition()
        'End Sub
    End Class
End Namespace

