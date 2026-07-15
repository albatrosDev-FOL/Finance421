Namespace Backoffice
    Public Class frmSimpleForm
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
        Friend WithEvents btnOk As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents btnCancel As IntegraMenuUserC.uscIntegraBoton
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.btnOk = New IntegraMenuUserC.uscIntegraBoton()
            Me.btnCancel = New IntegraMenuUserC.uscIntegraBoton()
            Me.SuspendLayout()
            '
            'btnOk
            '
            Me.btnOk.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.btnOk.Location = New System.Drawing.Point(428, 385)
            Me.btnOk.Name = "btnOk"
            Me.btnOk.Size = New System.Drawing.Size(0, 27)
            Me.btnOk.TabIndex = 0
            Me.btnOk.Text = "Aceptar"
            '
            'btnCancel
            '
            Me.btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom
            Me.btnCancel.Location = New System.Drawing.Point(492, 385)
            Me.btnCancel.Name = "btnCancel"
            Me.btnCancel.Size = New System.Drawing.Size(115, 27)
            Me.btnCancel.TabIndex = 1
            Me.btnCancel.Text = "Cancelar"
            '
            'frmSimpleForm
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
            Me.ClientSize = New System.Drawing.Size(592, 433)
            Me.Controls.Add(Me.btnCancel)
            Me.Controls.Add(Me.btnOk)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.Name = "frmSimpleForm"
            Me.Text = "frmSimpleForm"
            Me.ResumeLayout(False)

        End Sub

#End Region

    End Class
End Namespace

