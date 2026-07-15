<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ReportDocuments
    Inherits IntegraMenuUserC.IntegraForm

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.PrintViewer = New CrystalDecisions.Windows.Forms.CrystalReportViewer()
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
        Me.PrintViewer.Location = New System.Drawing.Point(16, 16)
        Me.PrintViewer.Name = "PrintViewer"
        Me.PrintViewer.SelectionFormula = ""
        Me.PrintViewer.ShowExportButton = False
        Me.PrintViewer.ShowGroupTreeButton = False
        Me.PrintViewer.ShowPrintButton = False
        Me.PrintViewer.ShowRefreshButton = False
        Me.PrintViewer.Size = New System.Drawing.Size(854, 302)
        Me.PrintViewer.TabIndex = 0
        Me.PrintViewer.ViewTimeSelectionFormula = ""
        '
        'ReportDocuments
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.ClientSize = New System.Drawing.Size(985, 638)
        Me.Controls.Add(Me.PrintViewer)
        Me.Name = "ReportDocuments"
        Me.Text = "ReportDocuments"
        Me.ResumeLayout(False)

    End Sub


    Private WithEvents PrintViewer As CrystalDecisions.Windows.Forms.CrystalReportViewer
End Class
