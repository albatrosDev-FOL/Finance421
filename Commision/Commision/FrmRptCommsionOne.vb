Imports System.IO
Imports System.Windows.Forms
Imports BackOffice.Backoffice

Namespace Commision
    Public Class FrmRptCommisonOne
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
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents grpThirdParty As System.Windows.Forms.GroupBox
        Friend WithEvents cmdSearchDesde As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents LblUltimaLiquidacion As System.Windows.Forms.Label
        Friend WithEvents RdoButtonAmbos As System.Windows.Forms.RadioButton
        Friend WithEvents RdoButtonVendedor As System.Windows.Forms.RadioButton
        Friend WithEvents RdoButtonTiqueteador As System.Windows.Forms.RadioButton
        Friend WithEvents CmdAceptar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents dtFinalDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents dtInitialDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents Label3 As System.Windows.Forms.Label
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents dtPresentationDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents rdbtnAll As System.Windows.Forms.RadioButton
        Friend WithEvents rdbtnOne As System.Windows.Forms.RadioButton
        Friend WithEvents txtDesdeEmployeeName As System.Windows.Forms.TextBox
        Friend WithEvents rdDetallado As System.Windows.Forms.RadioButton
        Friend WithEvents rdResumido As System.Windows.Forms.RadioButton
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmRptCommisonOne))
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.RdoButtonAmbos = New System.Windows.Forms.RadioButton()
            Me.RdoButtonVendedor = New System.Windows.Forms.RadioButton()
            Me.RdoButtonTiqueteador = New System.Windows.Forms.RadioButton()
            Me.grpThirdParty = New System.Windows.Forms.GroupBox()
            Me.txtDesdeEmployeeName = New System.Windows.Forms.TextBox()
            Me.rdbtnOne = New System.Windows.Forms.RadioButton()
            Me.rdbtnAll = New System.Windows.Forms.RadioButton()
            Me.cmdSearchDesde = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.CmdAceptar = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.LblUltimaLiquidacion = New IntegraMenuUserC.uscLabel()
            Me.GroupBox2 = New System.Windows.Forms.GroupBox()
            Me.rdResumido = New System.Windows.Forms.RadioButton()
            Me.rdDetallado = New System.Windows.Forms.RadioButton()
            Me.dtPresentationDate = New System.Windows.Forms.DateTimePicker()
            Me.dtFinalDate = New System.Windows.Forms.DateTimePicker()
            Me.dtInitialDate = New System.Windows.Forms.DateTimePicker()
            Me.Label3 = New IntegraMenuUserC.uscLabel()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.GroupBox1.SuspendLayout()
            Me.grpThirdParty.SuspendLayout()
            Me.GroupBox2.SuspendLayout()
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
            Me.GroupBox1.Controls.Add(Me.RdoButtonAmbos)
            Me.GroupBox1.Controls.Add(Me.RdoButtonVendedor)
            Me.GroupBox1.Controls.Add(Me.RdoButtonTiqueteador)
            Me.GroupBox1.Location = New System.Drawing.Point(3, 80)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(405, 45)
            Me.GroupBox1.TabIndex = 1
            Me.GroupBox1.TabStop = False
            Me.GroupBox1.Text = "Informe Por"
            '
            'RdoButtonAmbos
            '
            Me.RdoButtonAmbos.Location = New System.Drawing.Point(297, 15)
            Me.RdoButtonAmbos.Name = "RdoButtonAmbos"
            Me.RdoButtonAmbos.Size = New System.Drawing.Size(64, 22)
            Me.RdoButtonAmbos.TabIndex = 7
            Me.RdoButtonAmbos.Text = "Ambos"
            '
            'RdoButtonVendedor
            '
            Me.RdoButtonVendedor.Checked = True
            Me.RdoButtonVendedor.Location = New System.Drawing.Point(32, 15)
            Me.RdoButtonVendedor.Name = "RdoButtonVendedor"
            Me.RdoButtonVendedor.Size = New System.Drawing.Size(80, 22)
            Me.RdoButtonVendedor.TabIndex = 3
            Me.RdoButtonVendedor.TabStop = True
            Me.RdoButtonVendedor.Text = "Vendedor"
            '
            'RdoButtonTiqueteador
            '
            Me.RdoButtonTiqueteador.Location = New System.Drawing.Point(148, 17)
            Me.RdoButtonTiqueteador.Name = "RdoButtonTiqueteador"
            Me.RdoButtonTiqueteador.Size = New System.Drawing.Size(96, 22)
            Me.RdoButtonTiqueteador.TabIndex = 2
            Me.RdoButtonTiqueteador.Text = "Tiqueteador"
            '
            'grpThirdParty
            '
            Me.grpThirdParty.Controls.Add(Me.txtDesdeEmployeeName)
            Me.grpThirdParty.Controls.Add(Me.rdbtnOne)
            Me.grpThirdParty.Controls.Add(Me.rdbtnAll)
            Me.grpThirdParty.Controls.Add(Me.cmdSearchDesde)
            Me.grpThirdParty.Location = New System.Drawing.Point(3, 223)
            Me.grpThirdParty.Name = "grpThirdParty"
            Me.grpThirdParty.Size = New System.Drawing.Size(405, 74)
            Me.grpThirdParty.TabIndex = 3
            Me.grpThirdParty.TabStop = False
            Me.grpThirdParty.Text = "Vendedores"
            '
            'txtDesdeEmployeeName
            '
            Me.txtDesdeEmployeeName.Enabled = False
            Me.txtDesdeEmployeeName.Location = New System.Drawing.Point(16, 45)
            Me.txtDesdeEmployeeName.Name = "txtDesdeEmployeeName"
            Me.txtDesdeEmployeeName.Size = New System.Drawing.Size(296, 20)
            Me.txtDesdeEmployeeName.TabIndex = 9
            '
            'rdbtnOne
            '
            Me.rdbtnOne.Location = New System.Drawing.Point(148, 19)
            Me.rdbtnOne.Name = "rdbtnOne"
            Me.rdbtnOne.Size = New System.Drawing.Size(104, 22)
            Me.rdbtnOne.TabIndex = 8
            Me.rdbtnOne.Text = "Un Vendedor"
            '
            'rdbtnAll
            '
            Me.rdbtnAll.Checked = True
            Me.rdbtnAll.Location = New System.Drawing.Point(32, 19)
            Me.rdbtnAll.Name = "rdbtnAll"
            Me.rdbtnAll.Size = New System.Drawing.Size(72, 22)
            Me.rdbtnAll.TabIndex = 7
            Me.rdbtnAll.TabStop = True
            Me.rdbtnAll.Text = "Todos"
            '
            'cmdSearchDesde
            '
            Me.cmdSearchDesde.Enabled = False
            Me.cmdSearchDesde.Location = New System.Drawing.Point(320, 45)
            Me.cmdSearchDesde.Name = "cmdSearchDesde"
            Me.cmdSearchDesde.Size = New System.Drawing.Size(24, 21)
            Me.cmdSearchDesde.TabIndex = 4
            Me.cmdSearchDesde.Text = "..."
            '
            'CmdAceptar
            '
            Me.CmdAceptar.Location = New System.Drawing.Point(333, 303)
            Me.CmdAceptar.Name = "CmdAceptar"
            Me.CmdAceptar.Size = New System.Drawing.Size(75, 21)
            Me.CmdAceptar.TabIndex = 4
            Me.CmdAceptar.Text = "Aceptar"
            '
            'LblUltimaLiquidacion
            '
            Me.LblUltimaLiquidacion.Location = New System.Drawing.Point(12, 57)
            Me.LblUltimaLiquidacion.Name = "LblUltimaLiquidacion"
            Me.LblUltimaLiquidacion.Size = New System.Drawing.Size(288, 21)
            Me.LblUltimaLiquidacion.TabIndex = 0
            '
            'GroupBox2
            '
            Me.GroupBox2.Controls.Add(Me.rdResumido)
            Me.GroupBox2.Controls.Add(Me.rdDetallado)
            Me.GroupBox2.Controls.Add(Me.dtPresentationDate)
            Me.GroupBox2.Controls.Add(Me.dtFinalDate)
            Me.GroupBox2.Controls.Add(Me.dtInitialDate)
            Me.GroupBox2.Controls.Add(Me.Label3)
            Me.GroupBox2.Controls.Add(Me.Label2)
            Me.GroupBox2.Controls.Add(Me.Label1)
            Me.GroupBox2.Location = New System.Drawing.Point(3, 126)
            Me.GroupBox2.Name = "GroupBox2"
            Me.GroupBox2.Size = New System.Drawing.Size(405, 96)
            Me.GroupBox2.TabIndex = 2
            Me.GroupBox2.TabStop = False
            '
            'rdResumido
            '
            Me.rdResumido.Location = New System.Drawing.Point(148, 69)
            Me.rdResumido.Name = "rdResumido"
            Me.rdResumido.Size = New System.Drawing.Size(104, 15)
            Me.rdResumido.TabIndex = 18
            Me.rdResumido.Text = "Resumido"
            '
            'rdDetallado
            '
            Me.rdDetallado.Checked = True
            Me.rdDetallado.Location = New System.Drawing.Point(13, 69)
            Me.rdDetallado.Name = "rdDetallado"
            Me.rdDetallado.Size = New System.Drawing.Size(104, 15)
            Me.rdDetallado.TabIndex = 17
            Me.rdDetallado.TabStop = True
            Me.rdDetallado.Text = "Detallado"
            '
            'dtPresentationDate
            '
            Me.dtPresentationDate.CustomFormat = "dd/MM/yyyy"
            Me.dtPresentationDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtPresentationDate.Location = New System.Drawing.Point(148, 43)
            Me.dtPresentationDate.Name = "dtPresentationDate"
            Me.dtPresentationDate.Size = New System.Drawing.Size(95, 20)
            Me.dtPresentationDate.TabIndex = 16
            Me.dtPresentationDate.Value = New Date(2004, 11, 22, 16, 5, 0, 0)
            '
            'dtFinalDate
            '
            Me.dtFinalDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
            Me.dtFinalDate.Location = New System.Drawing.Point(297, 17)
            Me.dtFinalDate.Name = "dtFinalDate"
            Me.dtFinalDate.Size = New System.Drawing.Size(102, 20)
            Me.dtFinalDate.TabIndex = 15
            Me.dtFinalDate.Value = New Date(2004, 11, 17, 0, 0, 0, 0)
            '
            'dtInitialDate
            '
            Me.dtInitialDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
            Me.dtInitialDate.Location = New System.Drawing.Point(148, 17)
            Me.dtInitialDate.Name = "dtInitialDate"
            Me.dtInitialDate.Size = New System.Drawing.Size(95, 20)
            Me.dtInitialDate.TabIndex = 14
            Me.dtInitialDate.Value = New Date(2004, 5, 2, 0, 0, 0, 0)
            '
            'Label3
            '
            Me.Label3.Location = New System.Drawing.Point(10, 45)
            Me.Label3.Name = "Label3"
            Me.Label3.Size = New System.Drawing.Size(128, 18)
            Me.Label3.TabIndex = 13
            Me.Label3.Text = "Fecha de Presentación: "
            '
            'Label2
            '
            Me.Label2.Location = New System.Drawing.Point(249, 22)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(48, 15)
            Me.Label2.TabIndex = 12
            Me.Label2.Text = "Hasta :"
            '
            'Label1
            '
            Me.Label1.Location = New System.Drawing.Point(10, 22)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(140, 15)
            Me.Label1.TabIndex = 11
            Me.Label1.Text = "Incluir Comisiones Desde :"
            '
            'FrmRptCommisonOne
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.LblUltimaLiquidacion)
            Me.Controls.Add(Me.CmdAceptar)
            Me.Controls.Add(Me.grpThirdParty)
            Me.Controls.Add(Me.GroupBox1)
            Me.Controls.Add(Me.GroupBox2)
            Me.Name = "FrmRptCommisonOne"
            Me.Size = New System.Drawing.Size(411, 327)
            Me.Controls.SetChildIndex(Me.GroupBox2, 0)
            Me.Controls.SetChildIndex(Me.GroupBox1, 0)
            Me.Controls.SetChildIndex(Me.grpThirdParty, 0)
            Me.Controls.SetChildIndex(Me.CmdAceptar, 0)
            Me.Controls.SetChildIndex(Me.LblUltimaLiquidacion, 0)
            Me.GroupBox1.ResumeLayout(False)
            Me.grpThirdParty.ResumeLayout(False)
            Me.grpThirdParty.PerformLayout()
            Me.GroupBox2.ResumeLayout(False)
            Me.ResumeLayout(False)

        End Sub

#End Region

#Region "Variable"
        Private mintEmployeeType As Integer
        Private mintEmployeeID As Integer
        Private mintTodos As Integer
        Private objParameters As Collection
#End Region

        Private Sub cmdSearchDesde_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmdSearchDesde.Click
            Dim objFormSearchCustomer As New frmCustomerSearchOne

            If mintEmployeeType = 1 Then
                objFormSearchCustomer.ThirdPartyTypeID = 4
            ElseIf mintEmployeeType = 2 Then
                objFormSearchCustomer.ThirdPartyTypeID = 3
            End If

            objFormSearchCustomer.LastName = True
            objFormSearchCustomer.ShowDialog()

            If objFormSearchCustomer.OK = True Then
                mintEmployeeID = objFormSearchCustomer.EmployeeID
                Me.txtDesdeEmployeeName.Text = objFormSearchCustomer.ThirdPartyName
                Me.txtDesdeEmployeeName.Tag = mintEmployeeID
            Else
                mintEmployeeID = 0
                Me.txtDesdeEmployeeName.Text = ""
                Me.txtDesdeEmployeeName.Tag = 0
            End If

            objFormSearchCustomer = Nothing
        End Sub

        Private Sub CmdAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdAceptar.Click
            Dim rptReport As New Integra_Report.Integra_report.ReportDocument
            Dim oCrParam As New CrystalDecisions.Shared.ParameterField
            Dim MyTable As CrystalDecisions.CrystalReports.Engine.Table
            Dim myLogin As CrystalDecisions.Shared.TableLogOnInfo
            Dim objfrmReportView As frmReportView

            'If mintEmployeeType < 0 Or mintTodos < 0 Then
            '    Me.txtDesdeEmployeeName.Tag = 0
            '    'Me.txtHastaEmployeeName.Tag = 0
            'End If

            If mValidate() = True Then
                If rdDetallado.Checked = True Then
                    rptReport.Load((Directory.GetCurrentDirectory().ToString() & "\Reports") & "\Commision\EmployeeCommisionOne.rpt")
                Else
                    rptReport.Load((Directory.GetCurrentDirectory().ToString() & "\Reports") & "\Commision\EmployeeCommisionRes.rpt")
                End If


                rptReport.SetParameterValue("@EMPLOYEETYPE", mintEmployeeType)
                rptReport.SetParameterValue("@TravelAgyBranchId", gintTravelAgencyBranchID)
                rptReport.SetParameterValue("@strFromDate", Format(Me.dtInitialDate.Value, "MM/dd/yyyy"))
                rptReport.SetParameterValue("@strEvenDate", Format(Me.dtFinalDate.Value, "MM/dd/yyyy"))
                rptReport.SetParameterValue("@intFromEmployeeID", Me.txtDesdeEmployeeName.Tag)
                'rptReport.SetParameterValue("@intEvenEmployeeID", Me.txtHastaEmployeeName.Tag)
                rptReport.SetParameterValue("@strFechaPresentacion", Format(Me.dtPresentationDate.Value, "MM/dd/yyyy"))
                rptReport.SetParameterValue("@strNombreAgencia", gstrTravelAgencyBranchName)

                For Each MyTable In rptReport.Database.Tables
                    myLogin = MyTable.LogOnInfo
                    myLogin.ConnectionInfo.Password = gstrDBPassword
                    myLogin.ConnectionInfo.UserID = gstrDBUser
                    MyTable.ApplyLogOnInfo(myLogin)
                Next

                objfrmReportView = New frmReportView
                objfrmReportView.Tittle = Me.Tittle
                objfrmReportView.Source = rptReport
                'objfrmReportView.crvReportView.RefreshReport()
                objfrmReportView.Show()
                ''objfrmReportView.crvReportView.RefreshReport()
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


        Private Sub FrmRptCommison_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load

            Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
            mintEmployeeType = 1
            mintTodos = -2
            Me.dtInitialDate.Value = Now
            Me.dtFinalDate.Value = Now
            Me.dtPresentationDate.Value = Now

            objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.SPName = "sp_LastDate"
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

            If objDatabase.ExecuteSP Then
                Me.LblUltimaLiquidacion.Text = "Fecha de la Ultima Liquidación : " & objDatabase.Dataset.Tables(0).Rows(0).Item(0)

            Else
                Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            End If

        End Sub

        Private Sub cmdSearchHasta_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
            Dim objFormSearchCustomer As New frmCustomerSearch

            If mintEmployeeType = 1 Then
                objFormSearchCustomer.ThirdPartyTypeID = 4
            ElseIf mintEmployeeType = 2 Then
                objFormSearchCustomer.ThirdPartyTypeID = 3
            End If

            objFormSearchCustomer.LastName = True
            objFormSearchCustomer.ShowDialog()

            If objFormSearchCustomer.OK = True Then
                mintEmployeeID = objFormSearchCustomer.EmployeeID
                'Me.txtHastaEmployeeName.Text = objFormSearchCustomer.ThirdPartyName
                'Me.txtHastaEmployeeName.Tag = mintEmployeeID
            Else
                mintEmployeeID = 0
                'Me.txtHastaEmployeeName.Text = ""
            End If

            objFormSearchCustomer = Nothing
        End Sub

        Private Sub RdoButtonTiqueteador_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles RdoButtonTiqueteador.Click
            mintEmployeeType = 2
            Me.grpThirdParty.Enabled = True
            Me.grpThirdParty.Text = "Tiqueteadores"
            Me.rdbtnOne.Text = "Un Tiqueteador"
        End Sub

        Private Sub RdoButtonVendedor_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles RdoButtonVendedor.Click
            mintEmployeeType = 1
            Me.grpThirdParty.Enabled = True
            Me.grpThirdParty.Text = "Vendedores"
            Me.rdbtnOne.Text = "Un Vendedor"
        End Sub

        Private Sub RdoButtonAmbos_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles RdoButtonAmbos.Click
            mintEmployeeType = -1
            Me.grpThirdParty.Enabled = False
        End Sub



        Private Sub ChkTodos_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

            If Me.rdbtnAll.Checked = True Then
                mintTodos = -2
                'Me.lblDesde.Enabled = False
                'Me.lblHasta.Enabled = False
                'Me.cmdSearchDesde.Enabled = False
                'Me.cmdSearchHasta.Enabled = False
            Else
                mintTodos = 0
                'Me.lblDesde.Enabled = True
                'Me.lblHasta.Enabled = True
                Me.cmdSearchDesde.Enabled = True
                'Me.cmdSearchHasta.Enabled = True
            End If

        End Sub
        Private Function mValidate() As Boolean
            mValidate = True

            If mintTodos >= 0 Then

                If Len(Me.txtDesdeEmployeeName.Text) = 0 Then
                    MessageBox.Show("Seleccione el rango de vendedores que desea visualizar", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                    mValidate = False

                    Exit Function
                End If

                'If Len(Me.txtHastaEmployeeName.Text) = 0 Then
                '    MessageBox.Show("seleccione el rango de vendedores que desea visualizar ", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                '    mValidate = False

                '    Exit Function
                'End If
            End If

        End Function

        Private Sub RdoButtonTiqueteador_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RdoButtonTiqueteador.CheckedChanged

        End Sub

        Private Sub rdbtnAll_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdbtnAll.CheckedChanged
            If rdbtnAll.Checked = True Then
                rdbtnOne.Checked = False
                Me.txtDesdeEmployeeName.Tag = 0
            Else
                rdbtnAll.Checked = False
            End If
        End Sub

        Private Sub rdbtnOne_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdbtnOne.CheckedChanged
            If rdbtnOne.Checked = True Then
                rdbtnAll.Checked = False
                cmdSearchDesde.Enabled = True
                txtDesdeEmployeeName.Enabled = True
            Else
                rdbtnAll.Checked = True
                cmdSearchDesde.Enabled = False
                txtDesdeEmployeeName.Enabled = False

            End If
        End Sub

        Private Sub RdoButtonVendedor_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RdoButtonVendedor.CheckedChanged

        End Sub

        Private Sub txtDesdeEmployeeName_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)

        End Sub

        Private Sub rdDetallado_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdDetallado.CheckedChanged
            If rdDetallado.Checked = True Then
                rdResumido.Checked = False
            Else
                rdResumido.Checked = True
            End If

        End Sub

        Private Sub rdResumido_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdResumido.CheckedChanged
            If rdResumido.Checked = True Then
                rdDetallado.Checked = False
            Else
                rdDetallado.Checked = True
            End If
        End Sub
    End Class

End Namespace
