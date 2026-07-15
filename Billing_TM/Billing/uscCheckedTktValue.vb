Imports BackOffice.Backoffice
Imports System.ComponentModel
Imports System.Reflection
Imports System.Windows.Forms

Public Class uscCheckedTktValue
    Private objCustomer As Customer.clsCustomer
    Private oReference As Billing.clsReference
    Private mintFileID As Integer
    Private mintFileDetailID As Integer
    Private minttotalTkts As Integer
    Private mintCustomerID As Integer
    Private mintContador As Integer = 0
    Private mstrtkt As String
    Private oParams As Collection
    Private mstrUser As String
    Public Event ActualizarySalir(ByVal blnActualizo As Boolean)
    Public Property FileID As Integer
        Get
            Return mintFileID
        End Get
        Set(value As Integer)
            mintFileID = value
            Dim dstkts As New DataSet
            oReference = New Billing.clsReference
            oReference.UdlFileName = gstrBackOfficeUDLName
            oReference.TravelAgencyBranchId = gintTravelAgencyBranchID
            dstkts = oReference.ListCheckedTktsbyFileID(Me.mintFileID)
            Me.grdTkts.DataSource = dstkts.Tables(0)
            minttotalTkts = dstkts.Tables(0).Rows.Count
            Me.grdTkts.Columns(0).Visible = False
        End Set
    End Property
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
    Private Sub btnCambiar_Click(sender As System.Object, e As System.EventArgs) Handles btnCambiar.Click
        If String.IsNullOrEmpty(Me.txtValor.Text) Then
            Me.errP.SetError(Me.txtValor, "Requerido")
            Exit Sub
        Else
            Me.errP.SetError(Me.txtValor, "")
        End If
        oReference = New Billing.clsReference
        oReference.UdlFileName = gstrBackOfficeUDLName
        oReference.TravelAgencyBranchId = gintTravelAgencyBranchID
        Dim intResult As Integer
        Try

            Dim result As Windows.Forms.DialogResult

            result = MessageBox.Show("Esta seguro de asignar el valor " & Me.txtValor.Text & " al Tiquete " & Me.mstrtkt & "?", "Documentador Automatico", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

            If result = DialogResult.Yes Then
                intResult = oReference.UpdateCheckedTicketValue(Me.mintFileID, CDec(Me.txtValor.Text), mintFileDetailID, Me.mstrtkt)
                If intResult = 1 Then
                    MsgBox(" El valor  " & Me.txtValor.Text & " ha sido asignado al Tiquete  " & mstrtkt, MsgBoxStyle.Information, "Documentador Automatico")
                    Dim dstkts As New DataSet
                    dstkts = oReference.ListCheckedTktsbyFileID(Me.mintFileID)
                    Me.grdTkts.DataSource = dstkts.Tables(0)
                    If CType(Me.grdTkts.DataSource, DataTable).Rows.Count = 0 Then
                        oReference.UpdateALLChecketdTktValues(Me.mintFileID)
                        oReference.CompletarExpediente(Me.mintFileID, Me.mstrUser)
                        RaiseEvent ActualizarySalir(True)
                    Else
                        Me.gpbCustomer.Visible = False
                    End If
                Else
                    RaiseEvent ActualizarySalir(False)
                End If
            End If




        Catch ex As Exception
            RaiseEvent ActualizarySalir(False)
        End Try
        Me.txtValor.Text = String.Empty
    End Sub

    Private Overloads Sub AddParameter(ByVal Name As String, ByVal Value As Object, ByVal Type As DbType)
        Dim oParam As New SqlClient.SqlParameter(Name, Value)
        oParam.DbType = Type
        oParams.Add(oParam)
    End Sub

    Private Sub uscCustomerCostCenterChange_Load(sender As Object, e As System.EventArgs) Handles Me.Load
    End Sub

    Private Sub grdTkts_DoubleClick(sender As Object, e As System.EventArgs) Handles grdTkts.DoubleClick
        mintFileDetailID = CInt(Me.grdTkts.Item(0, Me.grdTkts.CurrentCell.RowIndex).Value)
        mstrtkt = Me.grdTkts.Item(1, Me.grdTkts.CurrentCell.RowIndex).Value.ToString()
        Me.gpbCustomer.Visible = True
        Me.lblTiquete.Text = mstrtkt
    End Sub

    Private Sub btnTerminar_Click(sender As System.Object, e As System.EventArgs) Handles btnTerminar.Click
        If CType(Me.grdTkts.DataSource, DataTable).Rows.Count = 0 Then
            oReference.UpdateALLChecketdTktValues(Me.mintFileID)
            oReference.CompletarExpediente(Me.mintFileID, Me.mstrUser)
            RaiseEvent ActualizarySalir(True)
        Else
            MsgBox("No ha asignado valor a todos los Tiquetes revisados", MsgBoxStyle.Information, "Documentador")
        End If
    End Sub

    Private Sub txtValor_Leave(sender As System.Object, e As System.EventArgs)

    End Sub

    Private Sub txtValor_KeyUp(sender As System.Object, e As System.Windows.Forms.KeyPressEventArgs) Handles txtValor.KeyPress
        If Asc(e.KeyChar) <> 8 And Asc(e.KeyChar) <> 46 And Asc(e.KeyChar) <> 44 Then
            If Asc(e.KeyChar) < 48 Or Asc(e.KeyChar) > 57 Then
                e.Handled = True
            End If
        End If
    End Sub
End Class


