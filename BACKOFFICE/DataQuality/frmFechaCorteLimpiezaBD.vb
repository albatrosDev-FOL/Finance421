Public Class frmFechaCorteLimpiezaBD : Inherits frmBaseLimpiezaBD

    Dim _fechaCorte As Date

    Public Function GetFechaCorte() As Date
        Return _fechaCorte
    End Function


    Private Sub frmFechaCorteLimpiezaBD_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        MyBase.Button2.Text = "Finalizar!"
        dtpFechaCorte.Value = New Date(Date.Now.Year - 1, Date.Now.Month, Date.Now.Day) 'Seteamos el DatetimePicker con fecha de hace un año
    End Sub

    Public Overrides Sub Button2_Click(sender As Object, e As System.EventArgs)
        Dim dt As New DataTable
        MyBase.Button2_Click(sender, e)
        _fechaCorte = Convert.ToDateTime(dtpFechaCorte.Text)
        If _fechaCorte < Date.Now.AddMonths(-24) Then
            'Ejecuta script de borrado
            Try

                If MessageBox.Show("Este proceso puede tardar varios minutos dependiendo de: " & vbCrLf & _
                             "1. La cantidad de información que se vaya a eliminar" & vbCrLf & _
                             "2. Cantidad de procesos que se esten ejecutando en paralelo en el Servidor de Base de Datos" & vbCrLf & _
                             "3. Rendimiento del Servidor" & vbCrLf & _
                             "¿Desea continuar?", "Notificación", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) = System.Windows.Forms.DialogResult.OK Then
                    Dim user As String = Backoffice.General.UserName
                    dt = DataQualityBD.DataQuality(_fechaCorte, user)
                    If Convert.ToInt32(dt.Rows(0).Item(0)) = 0 Then
                        MessageBox.Show("Proceso realizado exitosamente." & Environment.NewLine & "Usuario: " & user & Environment.NewLine & "Fecha de Corte: " & _fechaCorte, "Confirmación", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        Me.DialogResult = Windows.Forms.DialogResult.OK
                    Else
                        MessageBox.Show("Datos del Error!" & Environment.NewLine & "Error codigo: " & dt.Rows(0).Item(0).ToString() & Environment.NewLine & "Descripción: " & dt.Rows(0).Item(1).ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        Me.DialogResult = Windows.Forms.DialogResult.Abort
                    End If
                Else
                    Exit Sub
                End If


            Catch ex As Exception
                MessageBox.Show("Se presentó un error en la ejecución del Script de borrado - descripción: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        Else
            MessageBox.Show("Debe Seleccionar una fecha mayor a 24 meses de antiguedad", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub

End Class