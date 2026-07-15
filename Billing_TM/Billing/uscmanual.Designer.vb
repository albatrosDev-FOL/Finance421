Namespace Billing_IO.Billing_IO
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
    Partial Class uscmanual
        Inherits IntegraMenuUserC.ucIntegraBase

        'Form overrides dispose to clean up the component list.
        <System.Diagnostics.DebuggerNonUserCode()> _
        Protected Overrides Sub Dispose(ByVal disposing As Boolean)
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
            MyBase.Dispose(disposing)
        End Sub

        'Required by the Windows Form Designer
        Private components As System.ComponentModel.IContainer

        'NOTE: The following procedure is required by the Windows Form Designer
        'It can be modified using the Windows Form Designer.  
        'Do not modify it using the code editor.
        <System.Diagnostics.DebuggerStepThrough()> _
        Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(uscmanual))
            Me.CachedrptUniviajes1 = New BackOffice.CachedrptUniviajes()
            Me.pdfViewer1 = New ceTe.DynamicPDF.Viewer.PdfViewer()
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
            'pdfViewer1
            '
            Me.pdfViewer1.BackColor = System.Drawing.Color.FromArgb(CType(CType(86, Byte), Integer), CType(CType(86, Byte), Integer), CType(CType(86, Byte), Integer))
            Me.pdfViewer1.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pdfViewer1.InitialOrientation = Nothing
            Me.pdfViewer1.InitialPage = Nothing
            Me.pdfViewer1.InitialPageMode = Nothing
            Me.pdfViewer1.InitialVisibleNavigationPane = Nothing
            Me.pdfViewer1.InitialZoomMode = Nothing
            Me.pdfViewer1.InitialZoomPercent = Nothing
            Me.pdfViewer1.Location = New System.Drawing.Point(0, 56)
            Me.pdfViewer1.MinimumSize = New System.Drawing.Size(200, 150)
            Me.pdfViewer1.Name = "pdfViewer1"
            Me.pdfViewer1.NavigationPanelWidth = 345
            Me.pdfViewer1.PageColor = System.Drawing.Color.White
            Me.pdfViewer1.ShowBookmarkIcon = False
            Me.pdfViewer1.ShowThumbnailIcon = False
            Me.pdfViewer1.ShowToolbar = True
            Me.pdfViewer1.Size = New System.Drawing.Size(891, 467)
            Me.pdfViewer1.TabIndex = 10
            '
            'uscmanual
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.AutoScroll = True
            Me.Controls.Add(Me.pdfViewer1)
            Me.Name = "uscmanual"
            Me.Size = New System.Drawing.Size(891, 523)
            Me.Controls.SetChildIndex(Me.pdfViewer1, 0)
            Me.ResumeLayout(False)

        End Sub
        Friend WithEvents CachedrptUniviajes1 As BackOffice.CachedrptUniviajes
        Private WithEvents pdfViewer1 As ceTe.DynamicPDF.Viewer.PdfViewer



    End Class

End Namespace
