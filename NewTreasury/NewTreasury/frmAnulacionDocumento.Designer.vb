<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmAnulacionDocumento
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.lblNotaGenerada = New System.Windows.Forms.Label()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.SuspendLayout()
        '
        'lblNotaGenerada
        '
        Me.lblNotaGenerada.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblNotaGenerada.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.875!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblNotaGenerada.Location = New System.Drawing.Point(0, 0)
        Me.lblNotaGenerada.Name = "lblNotaGenerada"
        Me.lblNotaGenerada.Size = New System.Drawing.Size(921, 186)
        Me.lblNotaGenerada.TabIndex = 0
        Me.lblNotaGenerada.Text = "Label1"
        Me.lblNotaGenerada.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Timer1
        '
        '
        'frmFacturaGenerada
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(12.0!, 25.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(921, 186)
        Me.Controls.Add(Me.lblNotaGenerada)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "frmAnulacionDocumento"
        Me.Text = "Documento Soporte"
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents lblNotaGenerada As Windows.Forms.Label
    Friend WithEvents Timer1 As Windows.Forms.Timer
End Class
