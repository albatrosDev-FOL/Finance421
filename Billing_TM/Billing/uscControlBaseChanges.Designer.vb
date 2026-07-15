Namespace Billing_IO
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
    Partial Class uscControlBaseChanges
        Inherits System.Windows.Forms.UserControl

        'UserControl overrides dispose to clean up the component list.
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
            Me.lblTituloControl = New IntegraMenuUserC.uscLabel()
            Me.SuspendLayout()
            '
            'lblTituloControl
            '
            Me.lblTituloControl.BackColor = System.Drawing.Color.LightSkyBlue
            Me.lblTituloControl.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
            Me.lblTituloControl.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblTituloControl.Font = New System.Drawing.Font("Georgia", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblTituloControl.ForeColor = System.Drawing.Color.RoyalBlue
            Me.lblTituloControl.Location = New System.Drawing.Point(0, 0)
            Me.lblTituloControl.Name = "lblTituloControl"
            Me.lblTituloControl.Size = New System.Drawing.Size(681, 24)
            Me.lblTituloControl.TabIndex = 6
            Me.lblTituloControl.Text = "Titulo"
            Me.lblTituloControl.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
            '
            'uscControlBaseChanges
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
            Me.Controls.Add(Me.lblTituloControl)
            Me.Name = "uscControlBaseChanges"
            Me.Size = New System.Drawing.Size(681, 143)
            Me.ResumeLayout(False)

        End Sub
        Friend WithEvents lblTituloControl As System.Windows.Forms.Label

    End Class
End Namespace

