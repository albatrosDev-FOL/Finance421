Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Accounting
    Public Class frmClonePay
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
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents cmdAceptar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtNumero As System.Windows.Forms.TextBox
        Friend WithEvents txtDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.txtNumero = New System.Windows.Forms.TextBox()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.txtDate = New System.Windows.Forms.DateTimePicker()
            Me.cmdAceptar = New IntegraMenuUserC.uscIntegraBoton()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.GroupBox1.SuspendLayout()
            Me.SuspendLayout()
            '
            'Label1
            '
            Me.Label1.Location = New System.Drawing.Point(20, 25)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(135, 27)
            Me.Label1.TabIndex = 0
            Me.Label1.Text = "Documento Número"
            '
            'txtNumero
            '
            Me.txtNumero.Location = New System.Drawing.Point(155, 22)
            Me.txtNumero.Name = "txtNumero"
            Me.txtNumero.Size = New System.Drawing.Size(194, 22)
            Me.txtNumero.TabIndex = 1
            '
            'Label2
            '
            Me.Label2.Location = New System.Drawing.Point(20, 59)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(120, 26)
            Me.Label2.TabIndex = 2
            Me.Label2.Text = "Fecha"
            '
            'txtDate
            '
            Me.txtDate.CustomFormat = "dd/MM/yyyy"
            Me.txtDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.txtDate.Location = New System.Drawing.Point(155, 52)
            Me.txtDate.Name = "txtDate"
            Me.txtDate.Size = New System.Drawing.Size(194, 22)
            Me.txtDate.TabIndex = 3
            '
            'cmdAceptar
            '
            Me.cmdAceptar.Location = New System.Drawing.Point(259, 82)
            Me.cmdAceptar.Name = "cmdAceptar"
            Me.cmdAceptar.Size = New System.Drawing.Size(90, 26)
            Me.cmdAceptar.TabIndex = 4
            Me.cmdAceptar.Text = "Aceptar"
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.Label2)
            Me.GroupBox1.Controls.Add(Me.cmdAceptar)
            Me.GroupBox1.Controls.Add(Me.Label1)
            Me.GroupBox1.Controls.Add(Me.txtDate)
            Me.GroupBox1.Controls.Add(Me.txtNumero)
            Me.GroupBox1.Location = New System.Drawing.Point(1, 3)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(359, 119)
            Me.GroupBox1.TabIndex = 0
            Me.GroupBox1.TabStop = False
            Me.GroupBox1.Text = "Clonar"
            '
            'frmClone
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
            Me.ClientSize = New System.Drawing.Size(372, 138)
            Me.Controls.Add(Me.GroupBox1)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.Name = "frmClone"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
            Me.Text = "Clonar documento"
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

#End Region

        Private Sub cmdAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAceptar.Click

            If Me.txtNumero.Text = "" Then

                MsgBox("Debe digitar el número de documento")
                Me.txtNumero.Focus()

            Else

                Me.Close()

            End If

        End Sub
    End Class

End Namespace
