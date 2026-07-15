Imports BackOffice.Backoffice
Imports System.ComponentModel
Imports System.Reflection
Namespace Billing_IO
    Public Class uscCustomerTRM
        Private objCustomer As Customer.clsCustomer
        Private oReference As Billing.clsReference
        Private mintFileID As Integer
        Private mintCustomerID As Integer
        Private oParams As Collection
        Public Property FileID As Integer
            Get
                Return mintFileID
            End Get
            Set(value As Integer)
                mintFileID = value
            End Set
        End Property
        Public Property CustomerID As Integer
            Get
                Return mintCustomerID
            End Get
            Set(value As Integer)
                mintCustomerID = value
            End Set
        End Property

        Public Event ActualizarySalir(ByVal blnActualizo As Boolean)
        Private Sub btnCambiar_Click(sender As System.Object, e As System.EventArgs) Handles btnCambiar.Click
            If String.IsNullOrEmpty(Me.txtServiceOrder.Text) Then
                Me.errP.SetError(Me.txtServiceOrder, "Requerido")
                Exit Sub
            Else
                Me.errP.SetError(Me.txtServiceOrder, "")
            End If
            oReference = New Billing.clsReference
            oReference.UdlFileName = gstrBackOfficeUDLName
            oReference.TravelAgencyBranchId = gintTravelAgencyBranchID
            Dim intResult As Integer
            Try
                intResult = oReference.UpdateCustomerTRMbyFile(mintFileID, CDec(Me.txtServiceOrder.Text))
                If intResult = 1 Then
                    MsgBox("Al Expediente " & Me.mintFileID.ToString() & " se le ha asignado la TRM: " & Me.txtServiceOrder.Text)
                    RaiseEvent ActualizarySalir(True)
                    'RaiseEvent Salir()
                    'Me.Close()
                Else
                    RaiseEvent ActualizarySalir(False)
                End If
            Catch ex As Exception
                RaiseEvent ActualizarySalir(False)
            End Try

        End Sub

        Private Overloads Sub AddParameter(ByVal Name As String, ByVal Value As Object, ByVal Type As DbType)
            Dim oParam As New SqlClient.SqlParameter(Name, Value)
            oParam.DbType = Type
            oParams.Add(oParam)
        End Sub

        Private Sub txtServiceOrder_KeyPress(sender As Object, e As System.Windows.Forms.KeyPressEventArgs) Handles txtServiceOrder.KeyPress
            If Char.IsDigit(e.KeyChar) Then
                e.Handled = False
            ElseIf Char.IsControl(e.KeyChar) Then
                e.Handled = False
            Else
                e.Handled = True
            End If
        End Sub

       

    End Class
End Namespace

