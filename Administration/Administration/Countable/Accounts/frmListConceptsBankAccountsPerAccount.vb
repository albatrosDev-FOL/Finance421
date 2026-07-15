Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Administration
    Public Class frmListConceptsBankAccountsPerAccount

        Public dsListConceptsBankAccounts As New DataSet

        Private Sub btnAceptar_Click(sender As System.Object, e As System.EventArgs) Handles btnAceptar.Click
            Me.Close()
        End Sub

        Public Sub cargarGrillas()
            dgvConcepts.DataSource = dsListConceptsBankAccounts.Tables(0)
            dgvBankAccounts.DataSource = dsListConceptsBankAccounts.Tables(1)
        End Sub
    End Class
End Namespace
