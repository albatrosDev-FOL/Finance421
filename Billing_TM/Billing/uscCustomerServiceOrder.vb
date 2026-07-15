Imports BackOffice.Backoffice
Imports System.ComponentModel
Imports System.Reflection
Namespace Billing_IO
    Public Class uscCustomerServiceOrder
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
        Private mstrUser As String
        Public Property User As String
            Get
                Return mstrUser
            End Get
            Set(value As String)
                mstrUser = value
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
                intResult = oReference.UpdateCustomerServiceOrderbyFile(mintFileID, Me.txtServiceOrder.Text, Me.mstrUser)
                If intResult = 1 Then
                    MsgBox("Al Expediente " & Me.mintFileID.ToString() & " se le ha asignado la Orden de Servicio: " & Me.txtServiceOrder.Text)
                    oReference.CompletarExpediente(Me.mintFileID, Me.mstrUser)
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
    End Class
End Namespace

