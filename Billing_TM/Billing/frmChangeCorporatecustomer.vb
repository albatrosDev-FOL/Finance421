Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Billing_IO
    Public Class frmChangeCorporatecustomer
        'Inherits IntegraMenuUserC.IntegraForm

        Inherits IntegraMenuUserC.ucIntegraBase


        Public Event Desechar(ByVal TagID As Integer)

        Dim intFileDetailID As Integer
        'variables para almacenar valores iniciales y finales del encabezado de la factura
        Dim OrdenServicioInicial As String
        Dim OrdenServicioFinal As String
        Dim SalesTypeInicial As String
        Dim SalesTypeFinal As String
        Dim DestinationInicial As String
        Dim DestinationFinal As String
        Dim CostCenterInicial As String
        Dim CostCenterFinal As String
        Dim EmpleadoInicial As String
        Dim EmpleadoFinal As String
        Dim ReasonCodeInicial As String
        Dim ReasonCodeFinal As String
        Dim strConvenioInicial As String
        Dim strConvenioFinal As String
        Dim strMensajeLog As String

        Dim objParameters As Collection


        Private Sub frmChangeCorporatecustomer_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Call gTlbDeActivatedEdition()
            Call gTlbDeActivateNavigation()
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
            Call gTlbSaveToolBarState(Me.Name)

            Call mLoadTravelAgencyBranches()
            Call LoadDestinationAndSalesType()
        End Sub

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                Case 1 'Anterior
                Case 2 'Siguiente
                Case 3 'Ultimo
                Case 4 ' Buscar
                Case 5 'Nuevo
                Case 6 'Editar
                Case 7 'Grabar
                Case 8 'Deshacer
                Case 9 'Borrar
                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub

        Private Sub mLoadTravelAgencyBranches()
            Dim dtDataTable As DataTable
            Dim dcDataColumn As DataColumn
            Dim drRow As DataRow
            Dim intIndex As Integer

            dtDataTable = New DataTable("TravelAgencyBranches")
            dcDataColumn = New DataColumn("ID", System.Type.GetType("System.Int32"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = New DataColumn("Name", System.Type.GetType("System.String"))
            dcDataColumn.ReadOnly = False
            dtDataTable.Columns.Add(dcDataColumn)

            dcDataColumn = Nothing

            For intIndex = 1 To gcolTravelAgencyBranches.Count
                drRow = dtDataTable.NewRow
                drRow("ID") = gcolTravelAgencyBranches.Item(intIndex).ID
                drRow("Name") = gcolTravelAgencyBranches.Item(intIndex).Name
                dtDataTable.Rows.Add(drRow)
            Next

            Me.CmbBoxBranches.DataSource = dtDataTable
            Me.CmbBoxBranches.DisplayMember = "Name"
            Me.CmbBoxBranches.ValueMember = "ID"
        End Sub

        Private Sub LoadDestinationAndSalesType()
            Dim objDb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
            Dim dsDestination As DataSet

            objDb.UDLFile = System.Environment.SystemDirectory & "/databasesConnections/" & gstrBackOfficeUDLName
            objDb.SPName = "sp_list_DestinationsSalesType"
            objDb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            Try

                If objDb.ExecuteSP() Then
                    dsDestination = objDb.Dataset
                    cboDestino.DataSource = dsDestination.Tables(0)
                    cboDestino.DisplayMember = "Name"
                    cboDestino.ValueMember = "ID"
                    cboDestino.SelectedIndex = -1

                    cboTipoViaje.DataSource = dsDestination.Tables(1)
                    cboTipoViaje.DisplayMember = "Name"
                    cboTipoViaje.ValueMember = "ID"
                    cboTipoViaje.SelectedIndex = -1

                    dsDestination = Nothing
                    objDb = Nothing
                Else
                    MessageBox.Show("Imposible Traer listado de Destinos", "Listado Destinos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
            Catch ex As Exception
                MessageBox.Show("Imposible Traer listado de Destinos", "Listado Destinos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try

        End Sub

        Private Sub BttnSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BttnSearch.Click
            Dim oinvoice As New Billing.clsInvoice
            Dim dsInvoice As DataSet

            Call CleanAllFields()

            If (TxtInvoiceNumber.TextLength = 0) Then
                MessageBox.Show("Ingrese el número de factura a buscar", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Exit Sub
            End If

            oinvoice.UdlFileName = gstrBackOfficeUDLName
            oinvoice.TravelAgencyBranchId = Me.CmbBoxBranches.SelectedValue
            oinvoice.Number = Me.TxtInvoiceNumber.Text
            dsInvoice = oinvoice.ListChangeCorporateCustomer()

            If dsInvoice.Tables(0).Rows.Count = 0 Then
                MessageBox.Show("Factura no Encontrada y/o Anulada", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                dtgItems.DataSource = Nothing
            Else
                If Not IsNothing(dsInvoice) Then
                    If dsInvoice.Tables(0).Rows(0).Item("CustomerTypeId") = 1 Then
                        MessageBox.Show("La factura no pertenece a un cliente corporativo", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        dtgItems.DataSource = Nothing
                    Else
                        Me.txtOrden.Text = dsInvoice.Tables(0).Rows(0).Item("ServiceOrder")
                        Me.cboTipoViaje.SelectedValue = dsInvoice.Tables(0).Rows(0).Item("SalesTypeId")
                        Me.cboDestino.SelectedValue = dsInvoice.Tables(0).Rows(0).Item("DestinationID")

                        With dtgItems.TableStyles(0)
                            .MappingName = dsInvoice.Tables(0).TableName
                            .GridColumnStyles(0).MappingName = "InvoiceDate"
                            .GridColumnStyles(1).MappingName = "SalesTypeName"
                            .GridColumnStyles(2).MappingName = "DestinationName"
                            .GridColumnStyles(3).MappingName = "AmadeusValidationValue"
                            .GridColumnStyles(4).MappingName = "CustomerCostCenterName"
                            .GridColumnStyles(5).MappingName = "CustomerEmployeeName"
                            .GridColumnStyles(6).MappingName = "CustomerReasonCodeName"
                            .GridColumnStyles(7).MappingName = "ServiceOrder"
                            .GridColumnStyles(8).MappingName = "TourCode"
                            .GridColumnStyles(9).MappingName = "FileDetailId"
                            .GridColumnStyles(10).MappingName = "ProductId"
                            .GridColumnStyles(11).MappingName = "InvoiceId"
                            .GridColumnStyles(12).MappingName = "FileId"
                            .GridColumnStyles(13).MappingName = "CCostCenterId"
                            .GridColumnStyles(14).MappingName = "CEmyId"
                            .GridColumnStyles(15).MappingName = "CReasonCodeId"
                        End With

                        dtgItems.DataSource = dsInvoice.Tables(0)

                        Call ActivateInvoiceOptions(dsInvoice.Tables(1))

                        oinvoice = Nothing
                    End If
                End If
            End If
        End Sub

        Private Sub CleanAllFields()
            GroupBox1.Enabled = False
            txtOrden.Text = String.Empty
            cboTipoViaje.SelectedIndex = -1
            cboDestino.SelectedIndex = -1
            dtgItems.DataSource = Nothing
            GroupBox4.Enabled = False
            chkCCost.Checked = False
            cboCCost.DataSource = Nothing
            GroupBox5.Enabled = False
            chkRazonesViaje.Checked = False
            cboRazonesViaje.DataSource = Nothing
            GroupBox6.Enabled = False
            chkIdEmpleado.Checked = False
            cboIdEmpleado.DataSource = Nothing
            GroupBox7.Enabled = False
            chkConvenio.Checked = False
            txtConvenio.Text = String.Empty
        End Sub

        Private Sub ActivateInvoiceOptions(ByVal dtEnableChecks As DataTable)
            If dtEnableChecks.Rows.Count > 0 Then
                If dtEnableChecks.Rows(0).Item("HOrderonwatch") = True Then
                    Me.GroupBox1.Enabled = True
                    Me.txtOrden.Enabled = True
                Else
                    Me.GroupBox1.Enabled = False
                    Me.txtOrden.Enabled = False
                End If
            End If
        End Sub

        Private Sub dtgItems_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles dtgItems.DoubleClick
            Try
                If dtgItems.VisibleRowCount > 0 Then

                    Call CleanItemsFields()

                    If (dtgItems.Item(dtgItems.CurrentCell.RowNumber, 10) = 3) Or (dtgItems.Item(dtgItems.CurrentCell.RowNumber, 10) = 4) Then
                        GroupBox7.Enabled = True
                        GroupBox5.Enabled = True
                    End If

                    intFileDetailID = dtgItems.Item(dtgItems.CurrentCell.RowNumber, 9)
                    Call LoadCboItemsData(intFileDetailID)

                End If
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub CleanItemsFields()
            GroupBox4.Enabled = False
            chkCCost.Checked = False
            cboCCost.DataSource = Nothing
            GroupBox5.Enabled = False
            chkRazonesViaje.Checked = False
            cboRazonesViaje.DataSource = Nothing
            GroupBox6.Enabled = False
            chkIdEmpleado.Checked = False
            cboIdEmpleado.DataSource = Nothing
            GroupBox7.Enabled = False
            chkConvenio.Checked = False
            txtConvenio.Text = String.Empty
        End Sub

        Private Sub LoadCboItemsData(ByVal FiledetailId As Integer)
            Dim oitems As New Billing.clsFileDetail
            Dim dsItems As New DataSet

            oitems.UdlFileName = gstrBackOfficeUDLName
            oitems.Id = FiledetailId
            dsItems = oitems.LoadCorporateCustomerChanges()

            'Proceso para activar/desactivar los combos de acuerdo a la configuracion del usuario.
            If dsItems.Tables(0).Rows.Count > 0 Then
                If dsItems.Tables(0).Rows(0).IsNull(0) Then
                    Me.GroupBox4.Enabled = False
                    Me.chkCCost.Checked = False
                    Me.cboCCost.DataSource = Nothing
                Else
                    Me.GroupBox4.Enabled = True
                    Me.chkCCost.Checked = False
                    Me.cboCCost.DataSource = dsItems.Tables(0)
                    Me.cboCCost.DisplayMember = "Name"
                    Me.cboCCost.ValueMember = "ID"
                    'Me.cboCCost.SelectedIndex = 0
                    Me.cboCCost.SelectedValue = dtgItems.Item(dtgItems.CurrentCell.RowNumber, 13)
                End If
            End If

            If dsItems.Tables(1).Rows.Count > 0 Then
                If dsItems.Tables(1).Rows(0).IsNull(0) Then
                    Me.GroupBox6.Enabled = False
                    Me.chkIdEmpleado.Checked = False
                    Me.cboIdEmpleado.DataSource = Nothing
                Else
                    Me.GroupBox6.Enabled = True
                    Me.chkIdEmpleado.Checked = False
                    Me.cboIdEmpleado.DataSource = dsItems.Tables(1)
                    Me.cboIdEmpleado.DisplayMember = "Name"
                    Me.cboIdEmpleado.ValueMember = "ID"
                    'Me.cboIdEmpleado.SelectedIndex = 0
                    Me.cboIdEmpleado.SelectedValue = dtgItems.Item(dtgItems.CurrentCell.RowNumber, 14)
                End If
            End If

            If (dtgItems.Item(dtgItems.CurrentCell.RowNumber, 10) = 3) Or (dtgItems.Item(dtgItems.CurrentCell.RowNumber, 10) = 4) Then
                If dsItems.Tables(2).Rows.Count > 0 Then
                    If dsItems.Tables(2).Rows(0).IsNull(0) Then
                        Me.GroupBox5.Enabled = False
                        Me.chkRazonesViaje.Checked = False
                        Me.cboRazonesViaje.DataSource = Nothing
                    Else
                        Me.GroupBox5.Enabled = True
                        Me.chkRazonesViaje.Checked = False
                        Me.cboRazonesViaje.DataSource = dsItems.Tables(2)
                        Me.cboRazonesViaje.DisplayMember = "Name"
                        Me.cboRazonesViaje.ValueMember = "ID"
                        'Me.cboRazonesViaje.SelectedIndex = 0
                        Me.cboRazonesViaje.SelectedValue = dtgItems.Item(dtgItems.CurrentCell.RowNumber, 15)
                    End If
                End If

                If dsItems.Tables(3).Rows.Count > 0 Then
                    Me.GroupBox7.Enabled = True
                    Me.txtConvenio.Text = dtgItems.Item(dtgItems.CurrentCell.RowNumber, 8)
                End If
            End If
        End Sub

        Private Sub chkCCost_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkCCost.CheckedChanged
            If Me.chkCCost.Checked = True Then
                Me.cboCCost.Enabled = True
            Else
                Me.cboCCost.Enabled = False
            End If
        End Sub

        Private Sub chkIdEmpleado_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkIdEmpleado.CheckedChanged
            If Me.chkIdEmpleado.Checked = True Then
                Me.cboIdEmpleado.Enabled = True
            Else
                Me.cboIdEmpleado.Enabled = False
            End If
        End Sub

        Private Sub chkRazonesViaje_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkRazonesViaje.CheckedChanged
            If Me.chkRazonesViaje.Checked = True Then
                Me.cboRazonesViaje.Enabled = True
            Else
                Me.cboRazonesViaje.Enabled = False
            End If
        End Sub

        Private Sub chkConvenio_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkConvenio.CheckedChanged
            If Me.chkConvenio.Checked = True Then
                Me.txtConvenio.Enabled = True
            Else
                Me.txtConvenio.Enabled = False
            End If
        End Sub

        Private Sub btnAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAceptar.Click
            If dtgItems.VisibleRowCount > 0 Then

                'strMensajeLog = "AmadeusValidationValue = " + Me.dtgItems.Item(Me.dtgItems.CurrentCell.RowNumber, 3)
                strMensajeLog = ""

                If txtOrden.Enabled = True Then
                    If txtOrden.TextLength = 0 Then
                        MessageBox.Show("Ingrese la informacion del campo Orden de servicio", "Cambio Ventas Cliente Corporativo", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        Exit Sub
                    End If
                End If

                If Me.txtOrden.Enabled = True Then
                    OrdenServicioInicial = Me.dtgItems.Item(Me.dtgItems.CurrentCell.RowNumber, 7)
                    OrdenServicioFinal = Me.txtOrden.Text
                    If OrdenServicioInicial <> OrdenServicioFinal Then
                        strMensajeLog = strMensajeLog + " - Ord.Srv: " + OrdenServicioInicial + " por " + OrdenServicioFinal
                    End If
                End If

                SalesTypeInicial = Me.dtgItems.Item(Me.dtgItems.CurrentCell.RowNumber, 1)
                SalesTypeFinal = Me.cboTipoViaje.Text
                If SalesTypeInicial <> SalesTypeFinal Then
                    strMensajeLog = strMensajeLog + " - TipoViaje: " + SalesTypeInicial + " por " + SalesTypeFinal
                End If

                DestinationInicial = Me.dtgItems.Item(Me.dtgItems.CurrentCell.RowNumber, 2)
                DestinationFinal = Me.cboDestino.Text
                If DestinationInicial <> DestinationFinal Then
                    strMensajeLog = strMensajeLog + " - Destino: " + DestinationInicial + " por " + DestinationFinal
                End If

                If chkCCost.Checked = True Then
                    CostCenterInicial = Me.dtgItems.Item(Me.dtgItems.CurrentCell.RowNumber, 4)
                    CostCenterFinal = Me.cboCCost.Text
                    If CostCenterInicial <> CostCenterFinal Then
                        strMensajeLog = strMensajeLog + " - CC: " + CostCenterInicial + " por " + CostCenterFinal
                    End If
                End If

                If chkIdEmpleado.Checked = True Then
                    EmpleadoInicial = Me.dtgItems.Item(Me.dtgItems.CurrentCell.RowNumber, 5)
                    EmpleadoFinal = Me.cboIdEmpleado.Text
                    If EmpleadoInicial <> EmpleadoFinal Then
                        strMensajeLog = strMensajeLog + " - Empl.: " + EmpleadoInicial + " por " + EmpleadoFinal
                    End If
                End If

                If chkRazonesViaje.Checked = True Then
                    ReasonCodeInicial = Me.dtgItems.Item(Me.dtgItems.CurrentCell.RowNumber, 6)
                    ReasonCodeFinal = Me.cboRazonesViaje.Text
                    If ReasonCodeInicial <> ReasonCodeFinal Then
                        strMensajeLog = strMensajeLog + " - Razón: " + ReasonCodeInicial + " por " + ReasonCodeFinal
                    End If
                End If

                If chkConvenio.Checked = True Then
                    strConvenioInicial = Me.dtgItems.Item(Me.dtgItems.CurrentCell.RowNumber, 8)
                    strConvenioFinal = Me.txtConvenio.Text
                    If strConvenioInicial <> strConvenioFinal Then
                        strMensajeLog = strMensajeLog + " - Convenio: " + strConvenioInicial + " por " + strConvenioFinal
                    End If
                End If

                'se valida que haya algun cambio para que pueda ir al log...
                If strMensajeLog.Length > 0 Then

                    Dim objDatabase As New DataBaseCompV2.clsDbOperation
                    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                    objDatabase.SPName = "sp_SaveChangesCorporateCustomerSales"
                    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
                    objParameters = New Collection

                    AddParameter("@strServiceOrder", DbType.String, IIf(Me.txtOrden.Enabled = True, OrdenServicioFinal, String.Empty), ParameterDirection.Input)
                    AddParameter("@intSalesTypeId", DbType.Int32, Me.cboTipoViaje.SelectedValue, ParameterDirection.Input)
                    AddParameter("@intDestinationId", DbType.Int32, Me.cboDestino.SelectedValue, ParameterDirection.Input)
                    AddParameter("@intCenCostId", DbType.Int32, IIf(Me.chkCCost.Checked = True, Me.cboCCost.SelectedValue, 0), ParameterDirection.Input)
                    AddParameter("@intEmployeeId", DbType.Int32, IIf(Me.chkIdEmpleado.Checked = True, Me.cboIdEmpleado.SelectedValue, 0), ParameterDirection.Input)
                    AddParameter("@intReasonCodeId", DbType.Int32, IIf(Me.chkRazonesViaje.Checked = True, Me.cboRazonesViaje.SelectedValue, 0), ParameterDirection.Input)
                    'AddParameter("@strTourCode", DbType.String, IIf(Me.chkConvenio.Checked = True, Me.txtConvenio.Text, String.Empty), ParameterDirection.Input)
                    AddParameter("@strTourCode", DbType.String, IIf(Me.chkConvenio.Checked = True, IIf(Me.txtConvenio.TextLength = 0, "", Me.txtConvenio.Text), ""), ParameterDirection.Input)
                    AddParameter("@intInvoiceId", DbType.Int32, Me.dtgItems.Item(Me.dtgItems.CurrentCell.RowNumber, 11), ParameterDirection.Input)
                    AddParameter("@intFileId", DbType.Int32, Me.dtgItems.Item(Me.dtgItems.CurrentCell.RowNumber, 12), ParameterDirection.Input)
                    AddParameter("@intFileDetailId", DbType.Int32, Me.dtgItems.Item(Me.dtgItems.CurrentCell.RowNumber, 9), ParameterDirection.Input)


                    If objDatabase.ExecuteSP(objParameters) Then

                        Dim strMensajeFinalLog As String
                        Dim objAuditoria As LogAuditoria.clsLog
                        objAuditoria = New LogAuditoria.clsLog

                        strMensajeFinalLog = "Nro. Documento = " + Me.dtgItems.Item(Me.dtgItems.CurrentCell.RowNumber, 3) + strMensajeLog
                        'strMensajeLog.Insert(0, "AmadeusValidationValue = " + Me.dtgItems.Item(Me.dtgItems.CurrentCell.RowNumber, 3))

                        objAuditoria.DocumentValue = strMensajeFinalLog
                        objAuditoria.TypeCode = 218
                        objAuditoria.User = gstrUsuario
                        objAuditoria.UdlFileName = gstrBackOfficeUDLName
                        objAuditoria.Save()

                        MsgBox("Los cambios fueron realizados correctamente")

                        Call CleanItemsFields()

                    Else
                        MsgBox("Error " & objDatabase.ErrorNumber.ToString & objDatabase.ErrorDescription)
                    End If
                Else
                    MessageBox.Show("No se registran cambios a realizar", "Cambio Ventas Cliente Corporativo", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                End If
            Else
                MessageBox.Show("Seleccione una factura para realizar los cambios", "Cambio Ventas Cliente Corporativo", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            End If
        End Sub

        Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
            Dim oParam = New SqlClient.SqlParameter
            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)
        End Function

        'Private Sub frmChangeCorporatecustomer_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Activated
        '    Call gTlbRestoreToolBarState(Me.Name)
        'End Sub

        'Private Sub frmChangeCorporatecustomer_Deactivate(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Deactivate
        '    Call gTlbActivateNavigation()
        '    Call gTlbActivatedEdition()
        'End Sub

        Private Sub btnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancelar.Click
            RaiseEvent Desechar(Me.tagID)
            Me.Dispose()
        End Sub

    End Class
End Namespace
