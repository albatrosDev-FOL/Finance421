Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.IO

Namespace Treasury_IO
    Public Class FrmReportsBankingConciliation
        Inherits IntegraMenuUserC.IntegraForm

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
        Friend WithEvents CmdOK As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents CmdCancel As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents optBankingConciliation As System.Windows.Forms.RadioButton
        Friend WithEvents OptMovNoConciliado As System.Windows.Forms.RadioButton
        Friend WithEvents OptMovConciliado As System.Windows.Forms.RadioButton
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.CmdOK = New IntegraMenuUserC.uscIntegraBoton()
            Me.CmdCancel = New IntegraMenuUserC.uscIntegraBoton()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.OptMovNoConciliado = New System.Windows.Forms.RadioButton()
            Me.OptMovConciliado = New System.Windows.Forms.RadioButton()
            Me.optBankingConciliation = New System.Windows.Forms.RadioButton()
            Me.GroupBox1.SuspendLayout()
            Me.SuspendLayout()
            '
            'CmdOK
            '
            Me.CmdOK.Location = New System.Drawing.Point(146, 132)
            Me.CmdOK.Name = "CmdOK"
            Me.CmdOK.Size = New System.Drawing.Size(90, 26)
            Me.CmdOK.TabIndex = 3
            Me.CmdOK.Text = "Aceptar"
            '
            'CmdCancel
            '
            Me.CmdCancel.Location = New System.Drawing.Point(186, 185)
            Me.CmdCancel.Name = "CmdCancel"
            Me.CmdCancel.Size = New System.Drawing.Size(90, 26)
            Me.CmdCancel.TabIndex = 4
            Me.CmdCancel.Text = "Cancelar"
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.OptMovNoConciliado)
            Me.GroupBox1.Controls.Add(Me.OptMovConciliado)
            Me.GroupBox1.Controls.Add(Me.optBankingConciliation)
            Me.GroupBox1.Location = New System.Drawing.Point(1, 0)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(235, 125)
            Me.GroupBox1.TabIndex = 5
            Me.GroupBox1.TabStop = False
            '
            'OptMovNoConciliado
            '
            Me.OptMovNoConciliado.Location = New System.Drawing.Point(13, 83)
            Me.OptMovNoConciliado.Name = "OptMovNoConciliado"
            Me.OptMovNoConciliado.Size = New System.Drawing.Size(211, 28)
            Me.OptMovNoConciliado.TabIndex = 5
            Me.OptMovNoConciliado.Text = "Movimiento No Conciliado"
            '
            'OptMovConciliado
            '
            Me.OptMovConciliado.Location = New System.Drawing.Point(13, 48)
            Me.OptMovConciliado.Name = "OptMovConciliado"
            Me.OptMovConciliado.Size = New System.Drawing.Size(192, 28)
            Me.OptMovConciliado.TabIndex = 4
            Me.OptMovConciliado.Text = "Movimiento Conciliado"
            '
            'optBankingConciliation
            '
            Me.optBankingConciliation.Checked = True
            Me.optBankingConciliation.Location = New System.Drawing.Point(13, 14)
            Me.optBankingConciliation.Name = "optBankingConciliation"
            Me.optBankingConciliation.Size = New System.Drawing.Size(192, 28)
            Me.optBankingConciliation.TabIndex = 3
            Me.optBankingConciliation.TabStop = True
            Me.optBankingConciliation.Text = "Conciliación Bancaria"
            '
            'FrmReportsBankingConciliation
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
            Me.ClientSize = New System.Drawing.Size(267, 176)
            Me.Controls.Add(Me.GroupBox1)
            Me.Controls.Add(Me.CmdCancel)
            Me.Controls.Add(Me.CmdOK)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.MaximizeBox = False
            Me.MinimizeBox = False
            Me.Name = "FrmReportsBankingConciliation"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.Manual
            Me.Text = "Reportes Conciliación Bancaria"
            Me.GroupBox1.ResumeLayout(False)
            Me.ResumeLayout(False)

        End Sub

#End Region
        Dim CORNER As New Drawing.Point(0, 0)

        Private mintBankID As Integer
        Private mstrAccountNumber As String
        Private mdtBankingConciliationDate As DateTime
        Private mdecBalance As Decimal
        Private mdecBalanceBancos As Decimal
        Private intIsPost As Boolean = 0

        Public Property BankID() As Integer
            Get
                Return mintBankID
            End Get
            Set(ByVal Value As Integer)
                mintBankID = Value
            End Set
        End Property

        Public Property AccountNumber() As String
            Get
                Return mstrAccountNumber
            End Get
            Set(ByVal Value As String)
                mstrAccountNumber = Value
            End Set
        End Property

        Public Property BankingConciliationDate() As DateTime
            Get
                Return mdtBankingConciliationDate
            End Get
            Set(ByVal Value As DateTime)
                mdtBankingConciliationDate = Value
            End Set
        End Property

        Public Property Balance() As Decimal
            Get
                Return mdecBalance
            End Get
            Set(ByVal Value As Decimal)
                mdecBalance = Value
            End Set
        End Property

        Public Property BalanceBancos() As Decimal
            Get
                Return mdecBalanceBancos
            End Get
            Set(ByVal Value As Decimal)
                mdecBalanceBancos = Value
            End Set
        End Property

        Public Property isPost() As Integer
            Get
                Return intIsPost
            End Get
            Set(ByVal Value As Integer)
                intIsPost = Value
            End Set
        End Property

        Private Sub CmdOK_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdOK.Click
            Dim rptReport As New Integra_Report.Integra_report.ReportDocument
            Dim objConciliation As New TreasuryConciliation.clsTreasuryConciliation
            Dim oCrParam As New CrystalDecisions.Shared.ParameterField
            Dim objfrmReportView As frmReportView
            Dim MyTable As CrystalDecisions.CrystalReports.Engine.Table
            Dim myLogin As CrystalDecisions.Shared.TableLogOnInfo

            Try
                objConciliation.UdlFileName = gstrBackOfficeUDLName
                objConciliation.BankID = mintBankID
                objConciliation.AccountNumber = mstrAccountNumber
                objConciliation.BankingConciliationDate = mdtBankingConciliationDate
                objConciliation.Balance = mdecBalance
                If isPost = 0 Then

                    If Me.optBankingConciliation.Checked = True Then
                        If objConciliation.ExecRptConciliacionBancaria Then
                            rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Conciliation\BankingConciliation.rpt")
                        Else
                            MessageBox.Show("No se pudo Generar el informe Intente mas tarde", "Conciliacion", MessageBoxButtons.OK, MessageBoxIcon.Information)
                            Exit Sub
                        End If
                    End If

                    If Me.OptMovConciliado.Checked = True Then
                        If objConciliation.ExecRptMovimientoConciliado Then
                            rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Conciliation\MovimientoConciliado.rpt")
                        Else
                            MessageBox.Show("No se pudo Generar el informe Intente mas tarde", "Conciliacion", MessageBoxButtons.OK, MessageBoxIcon.Information)
                            Exit Sub
                        End If
                    End If

                    If Me.OptMovNoConciliado.Checked = True Then
                        If objConciliation.ExecRptMovimientoNoConciliado Then
                            rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Conciliation\MovimientoNoConciliado.rpt")
                        Else
                            MessageBox.Show("No Hay Informacion para este reporte", "Conciliacion", MessageBoxButtons.OK, MessageBoxIcon.Information)
                            Exit Sub
                        End If
                    End If

                    rptReport.SetParameterValue("@intSaldoAnterior", mdecBalance)
                    rptReport.SetParameterValue("@strNombreAgencia", gstrTravelAgencyBranchName)

                    For Each MyTable In rptReport.Database.Tables
                        myLogin = MyTable.LogOnInfo
                        myLogin.ConnectionInfo.Password = gstrDBPassword
                        myLogin.ConnectionInfo.UserID = gstrDBUser
                        MyTable.ApplyLogOnInfo(myLogin)
                    Next

                    objfrmReportView = New frmReportView
                    objfrmReportView.MdiParent = Me.MdiParent
                    objfrmReportView.Source = rptReport
                    objfrmReportView.Show()
                Else
                    If Me.optBankingConciliation.Checked = True Then
                        If objConciliation.ExecRptConciliacionBancariaPost Then
                            rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Conciliation\BankingConciliation.rpt")
                        Else
                            MessageBox.Show("No se pudo Generar el informe Intente mas tarde", "Conciliacion", MessageBoxButtons.OK, MessageBoxIcon.Information)
                            Exit Sub
                        End If
                    End If

                    If Me.OptMovConciliado.Checked = True Then
                        If objConciliation.ExecRptMovimientoConciliadoPost Then
                            rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Conciliation\MovimientoConciliado.rpt")
                        Else
                            MessageBox.Show("No se pudo Generar el informe Intente mas tarde", "Conciliacion", MessageBoxButtons.OK, MessageBoxIcon.Information)
                            Exit Sub
                        End If
                    End If

                    If Me.OptMovNoConciliado.Checked = True Then
                        If objConciliation.ExecRptMovimientoNoConciliadoPost Then
                            rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Conciliation\MovimientoNoConciliado.rpt")
                        Else
                            MessageBox.Show("No Hay Informacion para este reporte", "Conciliacion", MessageBoxButtons.OK, MessageBoxIcon.Information)
                            Exit Sub
                        End If
                    End If

                    rptReport.SetParameterValue("@intSaldoAnterior", mdecBalance)
                    rptReport.SetParameterValue("@strNombreAgencia", gstrTravelAgencyBranchName)

                    For Each MyTable In rptReport.Database.Tables
                        myLogin = MyTable.LogOnInfo
                        myLogin.ConnectionInfo.Password = gstrDBPassword
                        myLogin.ConnectionInfo.UserID = gstrDBUser
                        MyTable.ApplyLogOnInfo(myLogin)
                    Next

                    objfrmReportView = New frmReportView
                    objfrmReportView.MdiParent = Me.MdiParent
                    objfrmReportView.Source = rptReport
                    objfrmReportView.Show()
                End If
            Catch ex As Exception
                MessageBox.Show(ex.Message)
            End Try
        End Sub

        Private Sub CmdCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdCancel.Click
            Me.Close()
        End Sub

        Private Sub FrmReportsBankingConciliation_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Me.Location = CORNER
            'gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            'gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            'gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            'gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
            'gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            'gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            'gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            'gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            'gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

            'gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)

            Call gTlbSaveToolBarState(Me.Name)
        End Sub

        Private Sub FrmReportsBankingConciliation_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
            Call gTlbRestoreToolBarState(Me.Name)
        End Sub

        Private Sub FrmReportsBankingConciliation_Deactivate(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Deactivate
            Call gTlbActivateNavigation()
            Call gTlbActivatedEdition()
        End Sub
    End Class
End Namespace

