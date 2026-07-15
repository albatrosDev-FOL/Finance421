Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Notes
    Public Class frmDescuento
        Inherits IntegraMenuUserC.IntegraForm
        Public vlrDescuento As Decimal
        Public bCancel As Boolean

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
        Friend WithEvents lblPena As System.Windows.Forms.Label
        Friend WithEvents btnAceptar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents btnCancelar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtDescuento As System.Windows.Forms.TextBox
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.lblPena = New IntegraMenuUserC.uscLabel()
            Me.txtDescuento = New System.Windows.Forms.TextBox()
            Me.btnAceptar = New IntegraMenuUserC.uscIntegraBoton()
            Me.btnCancelar = New IntegraMenuUserC.uscIntegraBoton()
            Me.SuspendLayout()
            '
            'lblPena
            '
            Me.lblPena.Location = New System.Drawing.Point(14, 10)
            Me.lblPena.Name = "lblPena"
            Me.lblPena.Size = New System.Drawing.Size(106, 50)
            Me.lblPena.TabIndex = 0
            Me.lblPena.Text = "Valor Descuento"
            '
            'txtDescuento
            '
            Me.txtDescuento.Location = New System.Drawing.Point(117, 21)
            Me.txtDescuento.Name = "txtDescuento"
            Me.txtDescuento.Size = New System.Drawing.Size(141, 22)
            Me.txtDescuento.TabIndex = 1
            '
            'btnAceptar
            '
            Me.btnAceptar.Location = New System.Drawing.Point(83, 63)
            Me.btnAceptar.Name = "btnAceptar"
            Me.btnAceptar.Size = New System.Drawing.Size(90, 27)
            Me.btnAceptar.TabIndex = 2
            Me.btnAceptar.Text = "Aceptar"
            '
            'btnCancelar
            '
            Me.btnCancelar.Location = New System.Drawing.Point(180, 63)
            Me.btnCancelar.Name = "btnCancelar"
            Me.btnCancelar.Size = New System.Drawing.Size(90, 27)
            Me.btnCancelar.TabIndex = 3
            Me.btnCancelar.Text = "Cancelar"
            '
            'frmDescuento
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
            Me.ClientSize = New System.Drawing.Size(300, 106)
            Me.Controls.Add(Me.btnCancelar)
            Me.Controls.Add(Me.btnAceptar)
            Me.Controls.Add(Me.txtDescuento)
            Me.Controls.Add(Me.lblPena)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.MaximizeBox = False
            Me.MinimizeBox = False
            Me.Name = "frmDescuento"
            Me.Text = "Descuentos en Reembolsos"
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

#End Region
        Private Sub btnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancelar.Click
            bCancel = True
            Me.Close()
        End Sub

        Private Sub btnAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAceptar.Click
            If txtDescuento.Text < 0 Then
                MessageBox.Show("El valor del Descuento no puede ser Negativo", "Descuentos Nota Crédito", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                vlrDescuento = txtDescuento.Text
                Me.Close()
            End If
        End Sub

        Private Sub txtDescuento_LostFocus(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtDescuento.LostFocus
            txtDescuento.Text = Format(Val(txtDescuento.Text), "###,###,###.00")
        End Sub

        Private Sub txtDescuento_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtDescuento.TextChanged

        End Sub
    End Class

End Namespace
