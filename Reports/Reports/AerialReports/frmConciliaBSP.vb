Imports CrystalDecisions.CrystalReports.Engine
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.IO

Namespace Reports
    Public Class frmConciliaBSP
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
        Friend WithEvents OpenFileDialog1 As System.Windows.Forms.OpenFileDialog
        Friend WithEvents txtArchivo As System.Windows.Forms.TextBox
        Friend WithEvents cmdBuscar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
        Friend WithEvents cmdProcesar As IntegraMenuUserC.uscIntegraBoton
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.components = New System.ComponentModel.Container
            Me.OpenFileDialog1 = New System.Windows.Forms.OpenFileDialog
            Me.txtArchivo = New System.Windows.Forms.TextBox
            Me.cmdBuscar = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
            Me.cmdProcesar = New IntegraMenuUserC.uscIntegraBoton(True)
            Me.SuspendLayout()
            '
            'txtArchivo
            '
            Me.txtArchivo.Enabled = False
            Me.txtArchivo.Location = New System.Drawing.Point(13, 12)
            Me.txtArchivo.Name = "txtArchivo"
            Me.txtArchivo.Size = New System.Drawing.Size(376, 20)
            Me.txtArchivo.TabIndex = 0
            '
            'cmdBuscar
            '
            Me.cmdBuscar.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdBuscar.Location = New System.Drawing.Point(395, 11)
            Me.cmdBuscar.Name = "cmdBuscar"
            Me.cmdBuscar.Size = New System.Drawing.Size(32, 22)
            Me.cmdBuscar.TabIndex = 1
            Me.cmdBuscar.Text = "..."
            Me.ToolTip1.SetToolTip(Me.cmdBuscar, "Buscar Archivo")
            '
            'cmdProcesar
            '
            Me.cmdProcesar.Location = New System.Drawing.Point(352, 51)
            Me.cmdProcesar.Name = "cmdProcesar"
            Me.cmdProcesar.Size = New System.Drawing.Size(75, 26)
            Me.cmdProcesar.TabIndex = 2
            Me.cmdProcesar.Text = "Procesar"
            '
            'frmConciliaBSP
            '
            Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
            Me.ClientSize = New System.Drawing.Size(436, 89)
            Me.Controls.Add(Me.cmdProcesar)
            Me.Controls.Add(Me.cmdBuscar)
            Me.Controls.Add(Me.txtArchivo)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.MaximizeBox = False
            Me.MinimizeBox = False
            Me.Name = "frmConciliaBSP"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.Manual
            Me.Text = "Conciliación BSP"
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

#End Region
        Public intAer As Integer   'aerolinea  0 todas 1 una
        Public intThirdPartyID As Integer   ' aerolinea
        Public strIataCode As String  ' el iata si es uno
        Public intIata As Integer   ' 0 todas iatas 1 un iata
        Public datInitialDate As Date
        Public datFinalDate As Date
        Public intProc As Integer   ' 0 nac 1 inter 2 ambos
        Private objAccount As ConsiBSP.clsConcilia
        Private frmPrim As frmMain



        Private Sub cmdProcesar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdProcesar.Click
            If Len(Me.txtArchivo.Text) > 0 Then
                Try
                    objAccount = New ConsiBSP.clsConcilia
                    objAccount.DirAr = ""
                    objAccount.Archivo = Me.txtArchivo.Text
                    objAccount.Usuario = gstrUsuario
                    objAccount.udlFile = gstrBackOfficeUDLName
                    objAccount.Aer = Me.intAer
                    objAccount.ThirdPartyID = Me.intThirdPartyID
                    objAccount.Iata = Me.intIata
                    objAccount.IataCode = Me.strIataCode
                    objAccount.Proc = Me.intProc
                    objAccount.InitialDate = Me.datInitialDate
                    objAccount.FinalDate = Me.datFinalDate
                    objAccount.TravelAgencyID = gintTravelAgencyID
                    objAccount.NumDecimals = gintDecimalPrecision

                    'objAccount.LoadBSP()
                    objAccount.LoadBSP1()

                    Dim dsData As New DataSet
                    dsData = objAccount.Resultado

                    Dim rptReport As New Integra_Report.Integra_report.ReportDocument
                    Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table

                    If dsData.Tables(0).Rows.Count > 0 Then
                        rptReport.Load( _
                            Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Sales\rptConciliaBSP1.rpt")

                        tbCurrent = rptReport.Database.Tables(0)
                        tbCurrent.SetDataSource(dsData.Tables(0))

                        Dim objfrmReportView As frmReportView
                        objfrmReportView = New frmReportView
                        objfrmReportView.MdiParent = Me.MdiParent
                        objfrmReportView.Source = rptReport
                        objfrmReportView.Show()
                        'objfrmReportView = Nothing

                        ''''''''''''
                    End If

                    If dsData.Tables(1).Rows.Count > 0 Then
                        Dim rptReport1 As New Integra_Report.Integra_report.ReportDocument
                        Dim tbCurrent1 As CrystalDecisions.CrystalReports.Engine.Table

                        rptReport1.Load( _
                            Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Sales\rptConciliaBSP2.rpt")

                        tbCurrent1 = rptReport1.Database.Tables(0)
                        tbCurrent1.SetDataSource(dsData.Tables(1))

                        Dim objfrmReportView1 As frmReportView
                        objfrmReportView1 = New frmReportView
                        objfrmReportView1.MdiParent = Me.MdiParent
                        objfrmReportView1.Source = rptReport1
                        objfrmReportView1.Show()
                        objfrmReportView1 = Nothing
                    End If

                    If dsData.Tables(2).Rows.Count > 0 Then
                        Dim rptReport2 As New Integra_Report.Integra_report.ReportDocument
                        Dim tbCurrent2 As CrystalDecisions.CrystalReports.Engine.Table

                        rptReport2.Load( _
                            Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Sales\rptConciliaBSP2.rpt")

                        tbCurrent2 = rptReport2.Database.Tables(0)
                        tbCurrent2.SetDataSource(dsData.Tables(2))

                        Dim objfrmReportView2 As frmReportView
                        objfrmReportView2 = New frmReportView
                        objfrmReportView2.MdiParent = Me.MdiParent
                        objfrmReportView2.Source = rptReport2
                        objfrmReportView2.Show()
                        objfrmReportView2 = Nothing
                    End If
                Catch ex As Exception
                    MessageBox.Show(ex.Message, "Conciliación BSP", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End Try
            End If
        End Sub

        Private Sub cmdBuscar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdBuscar.Click
            Dim strArchivo As String = ""

            OpenFileDialog1.InitialDirectory = "c:\"
            OpenFileDialog1.Filter = "txt files (*.txt)|*.txt|All files (*.*)|*.*"
            OpenFileDialog1.FilterIndex = 2
            OpenFileDialog1.RestoreDirectory = True

            If OpenFileDialog1.ShowDialog() = DialogResult.OK Then
                Me.txtArchivo.Text = OpenFileDialog1.FileName.ToString
            End If
        End Sub
    End Class
End Namespace


