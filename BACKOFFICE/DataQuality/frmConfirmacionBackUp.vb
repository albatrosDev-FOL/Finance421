Imports System.Windows.Forms

Public Class frmConfirmacionBackUp

    Private Sub OK_Button_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OK_Button.Click
        If IO.File.Exists(txtRouteBak.Text & "\backoffice.bak") Then
            Me.DialogResult = System.Windows.Forms.DialogResult.OK
            Me.Close()
        Else
            MessageBox.Show("La ruta no contiene el archivo solicitado.", "Error!", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End If
    End Sub

    Private Sub Cancel_Button_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Cancel_Button.Click
        Me.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.Close()
    End Sub

    Private Sub btnCargarBak_Click(sender As System.Object, e As System.EventArgs) Handles btnCargarBak.Click
        fbdCargarBak.ShowDialog()
        txtRouteBak.Text = fbdCargarBak.SelectedPath
    End Sub
End Class
