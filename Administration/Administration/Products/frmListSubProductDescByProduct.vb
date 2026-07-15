Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Administration
    Public Class frmListSubProductDescByProduct
        Public dsListSubProductDescByProduct As New DataSet

        Public Sub cargarGrilla()
            dgvSubProducts.DataSource = dsListSubProductDescByProduct.Tables(0)
        End Sub

        Private Sub btnAceptar_Click(sender As System.Object, e As System.EventArgs) Handles btnAceptar.Click
            Me.Close()
        End Sub
    End Class
End Namespace
