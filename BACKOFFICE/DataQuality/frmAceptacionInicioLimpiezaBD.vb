Public Class frmAceptacionInicioLimpiezaBD : Inherits frmBaseLimpiezaBD
    Public Overrides Sub Button2_Click(sender As Object, e As System.EventArgs)
        MyBase.Button2_Click(sender, e)
        Me.DialogResult = Windows.Forms.DialogResult.OK
    End Sub

    Private Sub frmAceptacionInicioLimpiezaBD_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        MyBase.Button2.Text = "Siguiente >"
        MyBase.Button2.Enabled = False
    End Sub

    Private Sub ckAceptacion_CheckedChanged(sender As System.Object, e As System.EventArgs) Handles ckAceptacion.CheckedChanged
        If ckAceptacion.Checked = True Then
            Button2.Enabled = True
        Else
            Button2.Enabled = False
        End If
    End Sub
End Class