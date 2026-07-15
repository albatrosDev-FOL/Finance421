Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace NewTreasury
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
    Partial Class FrmPrintNTRange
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
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.txtFromNumber = New System.Windows.Forms.TextBox()
            Me.cmdCancel = New IntegraMenuUserC.uscIntegraBoton()
            Me.cmdok = New IntegraMenuUserC.uscIntegraBoton()
            Me.txttoNumber = New System.Windows.Forms.TextBox()
            Me.GroupBox1.SuspendLayout()
            Me.SuspendLayout()
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.Label1)
            Me.GroupBox1.Controls.Add(Me.Label2)
            Me.GroupBox1.Controls.Add(Me.txtFromNumber)
            Me.GroupBox1.Controls.Add(Me.cmdCancel)
            Me.GroupBox1.Controls.Add(Me.cmdok)
            Me.GroupBox1.Controls.Add(Me.txttoNumber)
            Me.GroupBox1.Location = New System.Drawing.Point(3, 0)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(323, 107)
            Me.GroupBox1.TabIndex = 2
            Me.GroupBox1.TabStop = False
            '
            'Label1
            '
            Me.Label1.Location = New System.Drawing.Point(7, 50)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(187, 16)
            Me.Label1.TabIndex = 1
            Me.Label1.Text = "Hasta:"
            '
            'Label2
            '
            Me.Label2.Location = New System.Drawing.Point(7, 24)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(187, 20)
            Me.Label2.TabIndex = 2
            Me.Label2.Text = "Imprimir Notas desde:"
            '
            'txtFromNumber
            '
            Me.txtFromNumber.Location = New System.Drawing.Point(200, 21)
            Me.txtFromNumber.MaxLength = 20
            Me.txtFromNumber.Name = "txtFromNumber"
            Me.txtFromNumber.Size = New System.Drawing.Size(112, 20)
            Me.txtFromNumber.TabIndex = 1
            '
            'cmdCancel
            '
            Me.cmdCancel.Location = New System.Drawing.Point(228, 77)
            Me.cmdCancel.Name = "cmdCancel"
            Me.cmdCancel.Size = New System.Drawing.Size(75, 23)
            Me.cmdCancel.TabIndex = 5
            Me.cmdCancel.Text = "Cancelar"
            '
            'cmdok
            '
            Me.cmdok.Location = New System.Drawing.Point(147, 77)
            Me.cmdok.Name = "cmdok"
            Me.cmdok.Size = New System.Drawing.Size(75, 23)
            Me.cmdok.TabIndex = 4
            Me.cmdok.Text = "Aceptar"
            '
            'txttoNumber
            '
            Me.txttoNumber.Location = New System.Drawing.Point(200, 47)
            Me.txttoNumber.MaxLength = 20
            Me.txttoNumber.Name = "txttoNumber"
            Me.txttoNumber.Size = New System.Drawing.Size(112, 20)
            Me.txttoNumber.TabIndex = 2
            '
            'FrmPrintNTRange
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
            Me.ClientSize = New System.Drawing.Size(330, 109)
            Me.Controls.Add(Me.GroupBox1)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.Name = "FrmPrintNTRange"
            Me.Text = "Imprimir Notas"
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            Me.ResumeLayout(False)

        End Sub
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents txtFromNumber As System.Windows.Forms.TextBox
        Friend WithEvents cmdCancel As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdok As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txttoNumber As System.Windows.Forms.TextBox
    End Class
End Namespace

