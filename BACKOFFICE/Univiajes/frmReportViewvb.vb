Imports CrystalDecisions.CrystalReports.Engine
Namespace Backoffice
    Public Class frmReportViewvb
        'Inherits IntegraMenuUserC.IntegraForm
        Inherits IntegraMenuUserC.ContainerUF

        Private rptSource As ReportDocument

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
        Friend WithEvents crvReportView As CrystalDecisions.Windows.Forms.CrystalReportViewer
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.crvReportView = New CrystalDecisions.Windows.Forms.CrystalReportViewer
            Me.SuspendLayout()
            '
            'crvReportView
            '
            Me.crvReportView.ActiveViewIndex = -1
            Me.crvReportView.Location = New System.Drawing.Point(0, 0)
            Me.crvReportView.Name = "crvReportView"
            Me.crvReportView.ReportSource = Nothing
            Me.crvReportView.Size = New System.Drawing.Size(752, 448)
            Me.crvReportView.TabIndex = 0
            '
            'frmReportViewvb
            '
            Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
            Me.ClientSize = New System.Drawing.Size(746, 448)
            Me.Controls.Add(Me.crvReportView)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.Name = "frmReportViewvb"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.Manual
            Me.Text = "Visor"
            Me.ResumeLayout(False)

        End Sub

#End Region

        Private Sub frmReportViewvb_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Me.crvReportView.ReportSource = rptSource
        End Sub

        Private Sub CrystalReportViewer1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles crvReportView.Load

        End Sub
        Public Property Source() As ReportDocument
            Get
                Return rptSource
            End Get
            Set(ByVal Value As ReportDocument)
                rptSource = Value
            End Set
        End Property

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)

            Select Case intButtomIndex

                Case 10 'Salir
                    Me.Close()

            End Select

        End Sub
    End Class
End Namespace

