Imports CrystalDecisions.CrystalReports.Engine
Imports System.IO ' for the StreamWriter
Imports System.Text ' for the UnicodeEncoding
Imports System.Drawing.Printing
Imports CrystalDecisions.Shared
Imports System.Runtime.InteropServices
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Reports
    Public Class FormVisor
        Inherits IntegraMenuUserC.IntegraForm
        Private rptSource As New Integra_Report.Integra_report.ReportDocument
        Private rptSourceClass As New Integra_Report.Integra_report.ReportClass


        Private rptParameters As CrystalDecisions.Shared.ParameterFields
        Friend WithEvents crvReportView As CrystalDecisions.Windows.Forms.CrystalReportViewer
        Private _enableOnlyPdf As Boolean = False
        Private mTipoRep As TipoRep
        Public Enum TipoRep
            ReportDocument
            ReportClass
        End Enum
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
        Private WithEvents PrintViewer As CrystalDecisions.Windows.Forms.CrystalReportViewer

        'NOTE: The following procedure is required by the Windows Form Designer
        'It can be modified using the Windows Form Designer.  
        'Do not modify it using the code editor.
        Friend WithEvents Print As IntegraMenuUserC.uscIntegraBoton
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.Resources.ResourceManager = New System.Resources.ResourceManager(GetType(FormVisor))
            Me.PrintViewer = New CrystalDecisions.Windows.Forms.CrystalReportViewer
            Me.Print = New IntegraMenuUserC.uscIntegraBoton(true)
            Me.SuspendLayout()
            '
            'PrintViewer
            '
            Me.PrintViewer.ActiveViewIndex = -1
            Me.PrintViewer.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                        Or System.Windows.Forms.AnchorStyles.Left) _
                        Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.PrintViewer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
            Me.PrintViewer.Cursor = System.Windows.Forms.Cursors.Default
            Me.PrintViewer.DisplayBackgroundEdge = False
            Me.PrintViewer.DisplayGroupTree = False
            Me.PrintViewer.Location = New System.Drawing.Point(0, 8)
            Me.PrintViewer.Name = "PrintViewer"
            Me.PrintViewer.ReportSource = Nothing
            Me.PrintViewer.ShowCloseButton = False
            Me.PrintViewer.ShowGroupTreeButton = False
            Me.PrintViewer.ShowPrintButton = False
            Me.PrintViewer.ShowRefreshButton = False
            Me.PrintViewer.Size = New System.Drawing.Size(696, 448)
            Me.PrintViewer.TabIndex = 1
            '
            'Print
            '
            Me.Print.FlatStyle = System.Windows.Forms.FlatStyle.Popup
            Me.Print.ForeColor = System.Drawing.SystemColors.Control
            Me.Print.Image = CType(resources.GetObject("Print.Image"), System.Drawing.Image)
            Me.Print.Location = New System.Drawing.Point(216, 8)
            Me.Print.Name = "Print"
            Me.Print.RightToLeft = System.Windows.Forms.RightToLeft.No
            Me.Print.Size = New System.Drawing.Size(32, 24)
            Me.Print.TabIndex = 2
            Me.Print.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'FormVisor
            '
            Me.AcceptButton = Me.Print
            Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
            Me.ClientSize = New System.Drawing.Size(704, 461)
            Me.Controls.Add(Me.Print)
            Me.Controls.Add(Me.PrintViewer)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.Name = "FormVisor"
            Me.Text = "Visor Impresion Voucher"
            Me.ResumeLayout(False)

        End Sub

#End Region
        Public WriteOnly Property TipoReporte() As TipoRep
            Set(ByVal Value As TipoRep)
                Me.mTipoRep = Value
            End Set
        End Property
        Public Property Source() As ReportDocument
            Get

                Return rptSource
            End Get
            Set(ByVal Value As ReportDocument)
                Me.rptSource = Value
                Me.Parameters = Me.rptSource.ParameterFields
            End Set
        End Property
        Public Property SourceClass() As ReportClass
            Get

                Return rptSourceClass
            End Get
            Set(ByVal Value As ReportClass)
                Me.rptSourceClass = Value
                Me.Parameters = Me.rptSourceClass.ParameterFields
            End Set
        End Property

        Public WriteOnly Property Parameters() As CrystalDecisions.Shared.ParameterFields

            Set(ByVal Value As CrystalDecisions.Shared.ParameterFields)
                Me.rptParameters = Value
            End Set
        End Property
        Public Property EnableOnlyPdf() As Boolean
            Get
                Return _enableOnlyPdf
            End Get
            Set(ByVal Value As Boolean)
                _enableOnlyPdf = Value
            End Set
        End Property
        Private Sub Print_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Print.Click
            Me.PrintDocument(Me.crvReportView.ReportSource, "Amadeus")
        End Sub

        Private Function PrintDocument(ByVal report As ReportDocument, ByVal Paper As Object)



            Dim PaperDefault As New PrintDocument
            Dim NamePaper As String
            NamePaper = PaperDefault.PrinterSettings.DefaultPageSettings.PaperSize.PaperName

            Dim Print As New PrintToPrint
            'Print.End_.Value = report.FormatEngine.GetLastPageNumber(New CrystalDecisions.Shared.ReportPageRequestContext) - 1
            Print.End_.Value = 1
            Print.ShowDialog()


            If Print.Ok Then
                If NamePaper = Print.PaperDefault Then
                    report.PrintOptions.PrinterName = Print.PrintDefault
                    report.PrintToPrinter(Print.copias.Value, Print.Coll.Checked, Print.Init.Value, Print.End_.Value)
                Else
                    report.PrintOptions.PrinterName = Print.PrintDefault

                    report.PrintToPrinter(Print.copias.Value, Print.Coll.Checked, Print.Init.Value, Print.End_.Value)

                End If
            End If

        End Function

        Private Sub FormVisor_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load


            Me.crvReportView.ReportSource = Me.rptSource
            Me.crvReportView.ParameterFieldInfo = Me.rptParameters


        End Sub
    End Class
End Namespace

