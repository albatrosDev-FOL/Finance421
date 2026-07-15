Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Notes
    Public Class frmPenalidad
        Inherits IntegraMenuUserC.IntegraForm
        Public vlrPenalidad As Decimal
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
        Friend WithEvents txtVlrPena As System.Windows.Forms.TextBox
        Friend WithEvents btnAceptar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents btnCancelar As IntegraMenuUserC.uscIntegraBoton
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.lblPena = New IntegraMenuUserC.uscLabel()
            Me.txtVlrPena = New System.Windows.Forms.TextBox()
            Me.btnAceptar = New IntegraMenuUserC.uscIntegraBoton()
            Me.btnCancelar = New IntegraMenuUserC.uscIntegraBoton()
            Me.SuspendLayout()
            '
            'lblPena
            '
            Me.lblPena.Location = New System.Drawing.Point(12, 30)
            Me.lblPena.Name = "lblPena"
            Me.lblPena.Size = New System.Drawing.Size(106, 47)
            Me.lblPena.TabIndex = 0
            Me.lblPena.Text = "Valor Penalidad"
            '
            'txtVlrPena
            '
            Me.txtVlrPena.Location = New System.Drawing.Point(143, 35)
            Me.txtVlrPena.Name = "txtVlrPena"
            Me.txtVlrPena.Size = New System.Drawing.Size(212, 22)
            Me.txtVlrPena.TabIndex = 1
            '
            'btnAceptar
            '
            Me.btnAceptar.Location = New System.Drawing.Point(168, 76)
            Me.btnAceptar.Name = "btnAceptar"
            Me.btnAceptar.Size = New System.Drawing.Size(90, 26)
            Me.btnAceptar.TabIndex = 2
            Me.btnAceptar.Text = "Aceptar"
            '
            'btnCancelar
            '
            Me.btnCancelar.Location = New System.Drawing.Point(265, 76)
            Me.btnCancelar.Name = "btnCancelar"
            Me.btnCancelar.Size = New System.Drawing.Size(90, 26)
            Me.btnCancelar.TabIndex = 3
            Me.btnCancelar.Text = "Cancelar"
            '
            'frmPenalidad
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
            Me.ClientSize = New System.Drawing.Size(367, 124)
            Me.Controls.Add(Me.btnCancelar)
            Me.Controls.Add(Me.btnAceptar)
            Me.Controls.Add(Me.txtVlrPena)
            Me.Controls.Add(Me.lblPena)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.MaximizeBox = False
            Me.MinimizeBox = False
            Me.Name = "frmPenalidad"
            Me.Text = "Penalidades por Reembolsos"
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

#End Region



        Private Sub btnAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAceptar.Click
            Dim vlrPena As Decimal
            If txtVlrPena.Text < 0 Then
                MessageBox.Show("El valor de la penalidad no puede ser Negativo", "Penalidad Nota Crédito", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Exit Sub
            Else
                vlrPenalidad = Format(CDec(txtVlrPena.Text), "###,###,###.00")
                Me.Close()
            End If
        End Sub

        Private Sub txtVlrPena_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtVlrPena.LostFocus
            'If Len(txtVlrPena.Text) = 0 Then
            'MessageBox.Show("Por favor digite valor de Penalidad", "Penalidad Nota Crédito", MessageBoxButtons.OK, MessageBoxIcon.Information)
            'Else
            txtVlrPena.Text = Format(Val(txtVlrPena.Text), "###,###,###.00")
            'End If
        End Sub

        Private Sub btnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancelar.Click
            bCancel = True
            Me.Close()
        End Sub
    End Class
End Namespace

