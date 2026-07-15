Imports CrystalDecisions.CrystalReports.Engine
Imports System.Drawing.Printing
Imports CrystalDecisions.Shared
Imports System.Runtime.InteropServices
Public Class frmReportView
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmReportView))
        Me.crvReportView = New CrystalDecisions.Windows.Forms.CrystalReportViewer()
        Me.SuspendLayout()
        '
        'imageList1
        '
        'Me.imageList1.ImageStream = CType(resources.GetObject("imageList1.ImageStream"), System.Windows.Forms.ImageListStreamer)
        'Me.imageList1.Images.SetKeyName(0, "add.png")
        'Me.imageList1.Images.SetKeyName(1, "back.png")
        'Me.imageList1.Images.SetKeyName(2, "cancel.png")
        'Me.imageList1.Images.SetKeyName(3, "delete.png")
        'Me.imageList1.Images.SetKeyName(4, "edit.png")
        'Me.imageList1.Images.SetKeyName(5, "i.png")
        'Me.imageList1.Images.SetKeyName(6, "next.png")
        'Me.imageList1.Images.SetKeyName(7, "play.png")
        'Me.imageList1.Images.SetKeyName(8, "save.png")
        'Me.imageList1.Images.SetKeyName(9, "search.png")
        'Me.imageList1.Images.SetKeyName(10, "settings.png")
        '
        'crvReportView
        '
        Me.crvReportView.ActiveViewIndex = -1
        Me.crvReportView.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.crvReportView.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.crvReportView.Cursor = System.Windows.Forms.Cursors.Default
        Me.crvReportView.Location = New System.Drawing.Point(0, 54)
        Me.crvReportView.Name = "crvReportView"
        Me.crvReportView.ShowRefreshButton = False
        Me.crvReportView.Size = New System.Drawing.Size(903, 603)
        Me.crvReportView.TabIndex = 0
        '
        'frmReportView
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.ClientSize = New System.Drawing.Size(921, 635)
        Me.Controls.Add(Me.crvReportView)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
        Me.Name = "frmReportView"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.Manual
        Me.Text = "Visor"
        Me.Controls.SetChildIndex(Me.crvReportView, 0)
        Me.ResumeLayout(False)

    End Sub

#End Region

    Private Sub frmReportView_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.crvReportView.ReportSource = rptSource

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
