Imports BackOffice.Backoffice
Imports System.ComponentModel
Imports System.Reflection
Namespace Billing_IO
    Public Class uscCustomerReasonCodeChange
        Private objCustomer As Customer.clsCustomer
        Private oReference As Billing.clsReference
        Private mintFileID As Integer
        Private mintCustomerID As Integer
        Private oParams As Collection
        Private mstrUser As String
        Private mintFileDetailID As Integer
        Private minttotalTkts As Integer
        Private mintContador As Integer = 0
        Private mstrtkt As String
        Public Property User As String
            Get
                Return mstrUser
            End Get
            Set(value As String)
                mstrUser = value
            End Set
        End Property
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
                dstkts = oReference.ListTktsbyFileIDReasonC(Me.mintFileID)
                Me.grdTkts.DataSource = dstkts.Tables(0)
                minttotalTkts = dstkts.Tables(0).Rows.Count
                Me.grdTkts.Columns(0).Visible = False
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
            If String.IsNullOrEmpty(Me.cboRazonViaje.Text) Then
                Me.errP.SetError(Me.cboRazonViaje, "Requerido")
                Exit Sub
            Else
                Me.errP.SetError(Me.cboRazonViaje, "")
            End If
            oReference = New Billing.clsReference
            oReference.UdlFileName = gstrBackOfficeUDLName
            oReference.TravelAgencyBranchId = gintTravelAgencyBranchID
            Dim intResult As Integer
            Try
                intResult = oReference.UpdateCustomerReasonCodeFile(Me.mintFileDetailID, Convert.ToInt32(Me.cboRazonViaje.SelectedValue), Me.mstrUser)
                If intResult = 1 Then
                    MsgBox("Expediente " & Me.mintFileID.ToString() & " ha sido asignado al ID de Empleado: " & Me.cboRazonViaje.Text)
                    Dim dstkts As New DataSet
                    dstkts = oReference.ListTktsbyFileIDReasonC(Me.mintFileID)
                    Me.grdTkts.DataSource = dstkts.Tables(0)
                    If CType(Me.grdTkts.DataSource, DataTable).Rows.Count = 0 Then
                        oReference.UpdateAllReasonCodeFromFile(Me.mintFileID)
                        oReference.CompletarExpediente(Me.mintFileID, Me.mstrUser)
                        RaiseEvent ActualizarySalir(True)
                        'RaiseEvent Salir()
                        'Me.Close()
                    Else
                        Me.gpbCustomer.Visible = False
                    End If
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

        Private Sub uscCustomerCostCenterChange_Load(sender As Object, e As System.EventArgs) Handles Me.Load
            Dim dsCExtendedProperties As DataSet


            Dim objDb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
            oParams = New Collection
            objDb.UDLFile = System.Environment.SystemDirectory & "/databasesConnections/" & gstrBackOfficeUDLName
            objDb.SPName = "sp_list_ReasonCode_Customer"
            objDb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            AddParameter("@CUSTOMERID", Me.mintCustomerID, DbType.Int64)

            If objDb.ExecuteSP(oParams) Then
                dsCExtendedProperties = objDb.Dataset
                cboRazonViaje.DataSource = dsCExtendedProperties.Tables(0)
                cboRazonViaje.ValueMember = "ID"
                cboRazonViaje.DisplayMember = "Name"
                cboRazonViaje.Refresh()
            End If

        End Sub

        Private Sub btnTerminar_Click(sender As System.Object, e As System.EventArgs) Handles btnTerminar.Click
            If CType(Me.grdTkts.DataSource, DataTable).Rows.Count = 0 Then
                oReference.UpdateAllReasonCodeFromFile(Me.mintFileID)
                oReference.CompletarExpediente(Me.mintFileID, Me.mstrUser)
                MsgBox("Han sido asignados los datos Corporativos para Expediente Seleccionado", MsgBoxStyle.Information, "Documentador")
                 RaiseEvent ActualizarySalir(True)
            Else
                MsgBox("No ha asignado una Razón de Viaje a todos los Tiquetes.", MsgBoxStyle.Information, "Documentador")
            End If
        End Sub

        Private Sub grdTkts_CellContentClick(sender As System.Object, e As System.Windows.Forms.DataGridViewCellEventArgs) Handles grdTkts.CellContentClick

        End Sub

        Private Sub grdTkts_DoubleClick(sender As Object, e As System.EventArgs) Handles grdTkts.DoubleClick
            Try
                mintFileDetailID = CInt(Me.grdTkts.Item(0, Me.grdTkts.CurrentCell.RowIndex).Value)
                mstrtkt = Me.grdTkts.Item(4, Me.grdTkts.CurrentCell.RowIndex).Value.ToString()
                Me.gpbCustomer.Visible = True
                Me.lblTiquete.Text = mstrtkt
            Catch ex As Exception

            End Try
        End Sub
    End Class
End Namespace

