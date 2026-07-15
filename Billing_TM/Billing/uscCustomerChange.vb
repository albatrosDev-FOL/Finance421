Imports BackOffice.Backoffice
Imports System.ComponentModel
Imports System.Reflection
Imports System.Text.RegularExpressions

Namespace Billing_IO
    Public Class uscCustomerChange
        Private objCustomer As Customer.clsCustomer
        Private oReference As Billing.clsReference
        Private mintFileID As Integer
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
        Public Event ActualizarySalir(ByVal blnActualizo As Boolean, ByVal CustomerID As Integer)
        Private Sub btnCambiar_Click(sender As System.Object, e As System.EventArgs) Handles btnCambiar.Click
            If String.IsNullOrEmpty(txtCustomer.Tag) Then
                Me.errP.SetError(Me.txtIdentification, "Requerido")
                Exit Sub
            Else
                Me.errP.SetError(Me.txtIdentification, "")
            End If
            oReference = New Billing.clsReference
            oReference.UdlFileName = gstrBackOfficeUDLName
            oReference.TravelAgencyBranchId = gintTravelAgencyBranchID
            Dim intResult As Integer
            Try
                intResult = oReference.UpdateCustomerFromFile(mintFileID, Convert.ToInt32(txtCustomer.Tag), mstrUser)
                If intResult = 1 Then
                    MsgBox("Expediente " & Me.mintFileID.ToString() & " ha sido asignado al cliente: " & txtCustomer.Text & " identificado: " & txtIdentification.Text, MsgBoxStyle.Information, "Documentador Automatico")

                    oReference.UdlFileName = gstrBackOfficeUDLName
                    oReference.TravelAgencyBranchId = gintTravelAgencyBranchID
                    oReference.CompletarExpediente(Me.mintFileID, Me.mstrUser)

                    RaiseEvent ActualizarySalir(True, Me.txtCustomer.Tag)
                    'RaiseEvent Salir()
                    'Me.Close()
                Else
                    RaiseEvent ActualizarySalir(False, 0)
                End If
            Catch ex As Exception
                RaiseEvent ActualizarySalir(False, 0)
            End Try
        End Sub

        Private Sub cmdCustomerSearch_Click(sender As System.Object, e As System.EventArgs) Handles cmdCustomerSearch.Click
                        Try
                objCustomer = New Customer.clsCustomer
                Dim ofrmSearch As New frmCustomerSearch
                Const CUSTOMER As Integer = 1
                ofrmSearch.ThirdPartyTypeID = CUSTOMER
                ofrmSearch.ShowDialog()
                If ofrmSearch.OK Then
                    objCustomer = ofrmSearch.Customer

                    'CJaramillo [EB]
                    Dim message As String = ""
                    If Not objCustomer.ValidateCustomer(objCustomer.ThirdPartyID, message) Then
                        Throw New Exception(message)
                        objCustomer = Nothing
                        Exit Sub
                    End If

                    If Not objCustomer.Enabled Then
                        Throw New Exception("Cliente no se encuentra habilitado")
                        objCustomer = Nothing
                        Exit Sub
                    End If
                    PopulateCustomer()
                End If
                ofrmSearch = Nothing
            Catch ex As Exception
                MsgBox(ex.Message, MsgBoxStyle.Exclamation, "Error Cliente")
            End Try

        End Sub

        Private Sub PopulateCustomer()
            txtIdentification.Text = objCustomer.ThirdParty.DocumentNumber
            txtCustomer.Text = IIf(objCustomer.ThirdParty.DocumentTypeID <> 4, objCustomer.ThirdParty.FirstName & " " & objCustomer.ThirdParty.LastName, objCustomer.ThirdParty.FirstName)
            txtCustomer.Tag = objCustomer.ID
            txtAddress.Text = objCustomer.ThirdParty.Address
            txtPhone.Text = objCustomer.ThirdParty.PhoneNumber
        End Sub

        Private Sub gpbCustomer_Enter(sender As System.Object, e As System.EventArgs) Handles gpbCustomer.Enter

        End Sub
    End Class
End Namespace

