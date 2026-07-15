Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms

Public Class frmInvoiceData

    Public datInitial As Date
    Public diasVence As Integer
    Public dtVendedor As DataTable
    Public dtTiqueteador As DataTable
    Public booOrden As Boolean
    Public dsDestination As DataSet
    Public dsRem As DataSet
    Public Coin As String
    Public ThirdPartyId As Integer
    Private intManual As Integer
    Private objParameters As Collection
    Public Resultado As Boolean
    Private intImprime As Integer
    Private strPrefix As String
    Public Monto As String
    Public llevaVen As Integer
    Public llevaTiq As Integer
    Public ResulCancela As Boolean
    Public numfoc As String
    Dim oinvoice As Billing.clsInvoice
    Dim electronicBilling As Boolean
    Public Enum TipoContingenciaEnum
        Neither = 0
        Dian = 1
        Ebill = 2
        Both = 3
        Parametro = 4
    End Enum

    Public Structure stFile
        Dim Id As Integer
        Dim BillComplete As Boolean
        Dim Details As Object
    End Structure

    Public Property Manual() As Integer
        Get
            Return intManual
        End Get
        Set(ByVal Value As Integer)
            intManual = Value
        End Set
    End Property

    Public Property Imprime() As Integer
        Get
            Return intImprime
        End Get
        Set(ByVal Value As Integer)
            intImprime = Value
        End Set
    End Property
    Public Property Prefix() As String
        Get
            Return strPrefix
        End Get
        Set(ByVal Value As String)
            strPrefix = Value
        End Set
    End Property


    Private Sub frmInvoiceData_Load(sender As Object, e As System.EventArgs) Handles Me.Load

        'CJaramillo 13/02/2019
        If Integra_Base.GlobalVars.MblnhandledEB Then
            electronicBilling = True
        Else
            electronicBilling = False
        End If


        ' OJO PENDIENTE VALIDAR FECHA DE CIERRE
        dtpInvoiceDate.Value = Now
        dtpInvoiceExpiration.Value = DateAdd(DateInterval.Day, diasVence, dtpInvoiceDate.Value)

        Me.cboTiqueteador.DataSource = dtTiqueteador
        cboTiqueteador.ValueMember = "ID"
        cboTiqueteador.DisplayMember = "NAME"

        Me.cboVendedor.DataSource = dtVendedor
        cboVendedor.ValueMember = "ID"
        cboVendedor.DisplayMember = "NAME"

        cbodestination.DataSource = dsDestination.Tables(0)
        cbodestination.DisplayMember = "Name"
        cbodestination.ValueMember = "ID"

        cboSalesType.DataSource = dsDestination.Tables(1)
        cboSalesType.DisplayMember = "Name"
        cboSalesType.ValueMember = "ID"


        If booOrden Then
            Me.txtServiceOrder.Enabled = True
        End If

        If Me.llevaVen > 0 Then
            Me.cboVendedor.SelectedValue = Me.llevaVen
        Else
            Me.cboVendedor.SelectedValue = 0
        End If

        If Me.llevaTiq > 0 Then
            Me.cboTiqueteador.SelectedValue = Me.llevaTiq
        Else
            Me.cboTiqueteador.SelectedValue = 0
        End If

        Call LoadBUnit()

        If gbolUEN = False Then
            UscLabel1.Visible = False
            cboUNegocio.Visible = False
        Else
            UscLabel1.Visible = True
            cboUNegocio.Visible = True

        End If

    End Sub

    Private Sub LoadBUnit()

        Dim objBusinessUnit As New BusinessUnit.BusinessUnit.clsBusinessUnit
        Dim dsBusinessUnit As New DataSet
        Dim foundRows As DataRow()
        Dim dtDataTable As DataTable
        Dim dcDataColumn As DataColumn
        dtDataTable = New DataTable("Table")
        dcDataColumn = New DataColumn("ID", System.Type.GetType("System.Int32"))
        dtDataTable.Columns.Add(dcDataColumn)
        dcDataColumn = New DataColumn("Name", System.Type.GetType("System.String"))
        dtDataTable.Columns.Add(dcDataColumn)

        Dim dr As DataRow
        'dr = dtDataTable.NewRow
        'dr.Item("ID") = 0
        'dr.Item("Name") = "Seleccione..."
        'dtDataTable.Rows.Add(dr)

        Try
            objBusinessUnit.UdlFileName = gstrBackOfficeUDLName
            dsBusinessUnit = objBusinessUnit.List
            foundRows = dsBusinessUnit.Tables(0).Select("Tipo = 1 And TravelAgencyBranchesId = " & gintTravelAgencyBranchID)

            If foundRows.GetLength(0) > 0 Then
                Dim i As New Integer

                For i = 0 To foundRows.GetLength(0) - 1
                    dr = dtDataTable.NewRow
                    dr.Item("ID") = foundRows(i).Item("ID")
                    dr.Item("Name") = foundRows(i).Item("UnitName")
                    dtDataTable.Rows.Add(dr)
                Next

            End If

            cboUNegocio.DataSource = dtDataTable
            cboUNegocio.ValueMember = "ID"
            cboUNegocio.DisplayMember = "Name"

        Catch ex As Exception
            MessageBox.Show(ex.Message, Me.Text)
        Finally
            objBusinessUnit = Nothing
        End Try


    End Sub



    Private Sub dtpInvoiceDate_Leave(sender As Object, e As System.EventArgs) Handles dtpInvoiceDate.Leave

        If Me.dtpInvoiceDate.Value < datInitial Then

            MessageBox.Show("La fecha debe ser mayor al cierre",
                     "Finance", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Me.dtpInvoiceDate.Focus()

        End If

    End Sub

    Private Sub NumeracionManual(ByVal intDocumentId As Integer)
        ' por manuel
        Dim blnNumeroManual As Boolean
        Dim objAccountingDocuments As New AccountingDocuments.clsConsecutiveOfDocuments

        objAccountingDocuments.UdlFileName = gstrBackOfficeUDLName
        objAccountingDocuments.TravelAgencyBranchID = gintTravelAgencyBranchID
        ' objAccountingDocuments.AccountingDocumentID = 3 'nc
        objAccountingDocuments.AccountingDocumentID = intDocumentId

        Try

            objAccountingDocuments.Load()
            blnNumeroManual = objAccountingDocuments.Manual

        Catch ex As Exception

            MessageBox.Show("Imposible validar el documento", "Factura", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub

        End Try

        If blnNumeroManual Then
            Me.Manual = 1
        Else
            Me.Manual = 0

        End If

        objAccountingDocuments = Nothing

    End Sub

    Private Overloads Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
        Dim oParam = New SqlClient.SqlParameter
        oParam.ParameterName = Name
        oParam.DbType = Type
        oParam.Value = Value
        oParam.Direction = Direction
        objParameters.Add(oParam)
    End Function
    Private Function EstaEnContingencia() As TipoContingenciaEnum
        Dim TipoContingencia As TipoContingenciaEnum
        Dim objAccountingDocuments As New AccountingDocuments.clsConsecutiveOfDocuments

        objAccountingDocuments.UdlFileName = gstrBackOfficeUDLName

        Try
            TipoContingencia = CType(objAccountingDocuments.LoadContingenceType(), TipoContingenciaEnum)
        Catch ex As Exception
        End Try

        objAccountingDocuments = Nothing
        Return TipoContingencia
    End Function
    Private Sub cmdBill_Click(sender As System.Object, e As System.EventArgs) Handles cmdBill.Click
        Try

            Dim ResFE As String
            Dim culture As New System.Globalization.CultureInfo("es-CO")

            If Me.cbodestination.SelectedIndex = -1 Or Me.cbodestination.SelectedValue = 0 Then
                MessageBox.Show("Por Favor Seleccione un Destino", "Finance", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)

                Exit Sub
            ElseIf Me.cboSalesType.SelectedIndex = -1 Or Me.cboSalesType.SelectedValue = 0 Then
                MessageBox.Show("Por Favor Seleccione un Tipo de Venta", "Finance", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Exit Sub

            ElseIf Me.cboUNegocio.SelectedIndex = -1 Or Me.cboUNegocio.SelectedValue = 0 Then
                If gbolUEN = True Then
                    MessageBox.Show("Por Favor Seleccione la Unidad de Negocio", "Finance", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    Exit Sub
                End If

            End If
            If dsRem.Tables(0).Rows.Count > 0 Then
                Dim dru As DataRow
                For Each dru In dsRem.Tables(0).Rows
                    If Me.dtpInvoiceDate.Value < Date.Parse(dru.Item("Fecha")) Then
                        MessageBox.Show("La fecha de factura debe ser mayor a las fechas de remisión", "Finance", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Me.dtpInvoiceDate.Focus()
                        Exit Sub
                    End If
                Next
            End If

            If Me.dtpInvoiceDate.Value < datInitial Then
                MessageBox.Show("La fecha debe ser mayor al cierre", "Finance", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Me.dtpInvoiceDate.Focus()
                Exit Sub
            End If

            If Me.cboTiqueteador.SelectedValue = 0 Then
                MessageBox.Show("Debe seleccionar un Tiqueteador", "Facturacion", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If
            If Me.cboVendedor.SelectedValue = 0 Then
                MessageBox.Show("Debe seleccionar un Vendedor", "Facturacion", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If
            'CJaramillo [EB] se deja la variable como global para realizar la representacion grafica de la factura
            'Dim oinvoice As New Billing.clsInvoice
            oinvoice = New Billing.clsInvoice
            oinvoice.UdlFileName = gstrBackOfficeUDLName
            oinvoice.TravelAgencyBranchId = gintTravelAgencyBranchID
            oinvoice.BUID = Me.cboUNegocio.SelectedValue
            Dim datClosingDate As Date = oinvoice.LoadClosingDate()
            Dim datTmp As Date = dtpInvoiceDate.Value.ToShortDateString

            'CJaramillo 13/02/2019
            If electronicBilling Then
                ResFE = oinvoice.LoadResFE()

                If ResFE.Length < 1 Then
                    MessageBox.Show("No existe una Resolución de Factura Electrónica vigente.  Por favor valide la configuración ", "Facturación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If
            End If

            If DateDiff(DateInterval.Day, datClosingDate, datTmp) <= 0 Then
                MessageBox.Show("Fecha de Factura menor a la fecha de Cierre de Facturacion", "Facturacion", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If


            'Valido que el numero de factura a generar no este ya en las ventas
            'En caso que devuelvan el consecutivo
            Const FACTURA As Integer = 1
            Const FACTURACONTINGENCIA As Integer = 82


            If gMPhase = 1 Then
                Me.NumeracionManual(FACTURA)
                gMContingency = 0
            Else
                Select Case EstaEnContingencia()
                    Case TipoContingenciaEnum.Parametro
                        Me.NumeracionManual(FACTURACONTINGENCIA)
                        gMContingency = CInt(TipoContingenciaEnum.Parametro)
                        MsgBox("El sistema Finance se encuentra en Contingencia", MsgBoxStyle.OkOnly, "Facturación")
                    Case TipoContingenciaEnum.Dian
                        Me.NumeracionManual(FACTURA)
                        gMContingency = CInt(TipoContingenciaEnum.Dian)
                        MsgBox("La DIAN se encuentra en Contingencia", MsgBoxStyle.OkOnly, "Facturación")
                    Case TipoContingenciaEnum.Ebill
                        Me.NumeracionManual(FACTURACONTINGENCIA)
                        gMContingency = CInt(TipoContingenciaEnum.Ebill)
                        MsgBox("El proveedor de Facturación Electrónica se encuentra en Contingencia", MsgBoxStyle.OkOnly, "Facturación")
                    Case TipoContingenciaEnum.Both
                        Me.NumeracionManual(FACTURACONTINGENCIA)
                        gMContingency = CInt(TipoContingenciaEnum.Both)
                        MsgBox("Tanto el proveedor de Facturación Electrónica como la DIAN se encuentran en Contingencia", MsgBoxStyle.OkOnly, "Facturación")
                    Case TipoContingenciaEnum.Neither
                        gMContingency = CInt(TipoContingenciaEnum.Neither)
                End Select
                If gMContingency = 2 Or gMContingency = 3 Or gMContingency = 4 Then
                    ResFE = oinvoice.LoadResFEContingency()
                    If ResFE.Length < 1 Then
                        MessageBox.Show("No existe una Resolución de Factura Electrónica en Contigencia vigente.  Por favor valide la configuración.", "Facturación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Exit Sub
                    End If
                End If


            End If



            Dim decTotal As Decimal, file As stFile, dr As DataRow
            For Each dr In dsRem.Tables(0).Rows
                decTotal += dr.Item("ValorTotal")
            Next


            oinvoice.Summarized = 0


            oinvoice.UdlFileName = gstrBackOfficeUDLName
            oinvoice.TotalValue = decTotal
            oinvoice.AppliedDeposits = Nothing
            oinvoice.CoinIATACode = Coin
            oinvoice.ThirdParyId = Me.ThirdPartyId
            oinvoice.ThirdParyTypeId = 1
            oinvoice.AgentID = cboTiqueteador.SelectedValue
            oinvoice.SalesManID = cboVendedor.SelectedValue
            oinvoice.Observations = txtObservations.Text
            oinvoice.ExpirationDate = dtpInvoiceExpiration.Value
            oinvoice.InvoiceDate = dtpInvoiceDate.Value
            oinvoice.SalesTypeId = cboSalesType.SelectedValue
            oinvoice.Number = 0
            oinvoice.StateID = 1
            oinvoice.TravelAgencyBranchId = gintTravelAgencyBranchID
            oinvoice.ServiceOrder = txtServiceOrder.Text
            oinvoice.AccountDocumentId = 1
            file.BillComplete = False
            oinvoice.File = file

            ' add manuel, pedimos el numero de la Factura
            Me.NumeracionManual(1)
            oinvoice.Manual = Me.Manual
            Dim strNumeroFac As String = "               "

            If Me.Manual = 1 Then

                Dim message, title, defaultValue As String
                message = "Entre el número de la Factura"
                title = "Número"
                defaultValue = ""
                strNumeroFac = InputBox(message, title, defaultValue)



                If Len(strNumeroFac) = 0 Then
                    MsgBox("Debe digitar el número de la Factura")
                    Exit Sub
                Else

                    Dim objDatabase As New DataBaseCompV2.clsDbOperation
                    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                    objDatabase.SPName = "sp_getNumero"
                    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
                    objParameters = New Collection

                    AddParameter("@intTravelAgencyBranchID", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)
                    AddParameter("@strNumero", DbType.String, strNumeroFac, ParameterDirection.Input)
                    AddParameter("@intDocumento", DbType.Int32, 1, ParameterDirection.Input)
                    AddParameter("@blbEncontro", DbType.Byte, 0, ParameterDirection.InputOutput)


                    If objDatabase.ExecuteSP(objParameters) Then
                        Dim intEsta As Integer
                        intEsta = objParameters.Item(4).value()
                        If intEsta = 1 Then
                            MsgBox("El número ya existe", MsgBoxStyle.Exclamation, "Facturación")
                            Exit Sub
                        End If
                    End If
                    'CJaramillo 13/02/2019
                    If electronicBilling Then
                        Dim objDatabase_ As New DataBaseCompV2.clsDbOperation
                        objDatabase_.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                        objDatabase_.SPName = "FE_VerifyResFEInvoiceManual"
                        objDatabase_.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
                        objParameters = New Collection

                        AddParameter("@intTravelAgencyBranchID", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)
                        AddParameter("@InvoiceNumber", DbType.String, strNumeroFac, ParameterDirection.Input)
                        AddParameter("@blbEncontro", DbType.Int16, 0, ParameterDirection.InputOutput)

                        Dim validacion As Integer
                        If objDatabase_.ExecuteSP(objParameters) Then

                            validacion = objParameters.Item(3).value()
                            If validacion = 1 Then

                                MessageBox.Show("El prefijo y rango de facturacion configurados en la Resolución de Factura Electrónica no coincide con los asignados en Administrador - Consecutivos", "Facturación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                Exit Sub
                            End If

                            If validacion = 3 Then

                                MessageBox.Show("Prefijo: El prefijo de facturacion configurado en la Resolución de Factura Electrónica no coincide con el asignado en Administrador - Consecutivos", "Facturación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                Exit Sub
                            End If

                            If validacion = 3 Then

                                MessageBox.Show("Numero: El rango de facturacion configurado en la Resolución de Factura Electrónica no coincide con el asignado en Administrador - Consecutivos", "Facturación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                Exit Sub
                            End If
                        End If
                    End If

                End If

            End If

            oinvoice.Number = strNumeroFac

            ''''''''''''''  
            Dim dtReferenceHeader As New DataTable, drNew As DataRow
            dtReferenceHeader.Columns.Add("InvoiceId", System.Type.GetType("System.Int32"))
            dtReferenceHeader.Columns.Add("Id", System.Type.GetType("System.Int32"))


            For Each dr In dsRem.Tables(0).Rows

                drNew = dtReferenceHeader.NewRow
                drNew.Item("InvoiceId") = 0
                drNew.Item("Id") = dr.Item("Id")                'Reference.id
                dtReferenceHeader.Rows.Add(drNew)

            Next

            Dim dtReferenceDetails As New DataTable
            dtReferenceDetails.Columns.Add("InvoiceId", System.Type.GetType("System.Int32"))
            dtReferenceDetails.Columns.Add("FileDetailId", System.Type.GetType("System.Int32"))

            For Each dr In dsRem.Tables(1).Rows
                'If Not dr.RowState.Deleted Then
                drNew = dtReferenceDetails.NewRow
                drNew.Item("InvoiceId") = dr.Item("FileDetailId") ' solo para que no se repita
                drNew.Item("FileDetailId") = dr.Item("FileDetailId")
                dtReferenceDetails.Rows.Add(drNew)
                'End If
            Next
            ''''''''''''''''''''''''


            'CJaramillo 13/02/2019
            If electronicBilling Then
                If gMContingency = 2 Or gMContingency = 3 Or gMContingency = 4 Then
                    ResFE = oinvoice.LoadResFEContingency()
                    If ResFE.Length < 1 Then
                        MessageBox.Show("No existe una Resolución de Factura Electrónica en Contigencia vigente.  Por favor valide la configuración.", "Facturación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Exit Sub
                    End If
                Else
                    Dim Val As Integer
                    Val = ValidateResFEInvoiceNumber()

                    If Val = 1 Then

                        MessageBox.Show("El prefijo y rango de facturacion configurados en la Resolución de Factura Electrónica no coincide con los asignados en Administrador - Consecutivos", "Facturación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Exit Sub
                    End If

                    If Val = 3 Then

                        MessageBox.Show("Prefijo: El prefijo de facturacion configurado en la Resolución de Factura Electrónica no coincide con el asignado en Administrador - Consecutivos", "Facturación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Exit Sub
                    End If

                    If Val = 2 Then

                        MessageBox.Show("Numero: El rango de facturacion configurado en la Resolución de Factura Electrónica no coincide con el asignado en Administrador - Consecutivos", "Facturación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Exit Sub
                    End If
                End If

            End If
            oinvoice.Phase = gMPhase
            oinvoice.ContingencyValue =gMContingency
            If gMContingency=0
           oinvoice.AccountDocumentId= 1
                Else
                oinvoice.AccountDocumentId= 82
                End If

            
            If oinvoice.BillReferences(gstrUsuario, dtReferenceDetails, dtReferenceHeader) Then

                Resultado = True

            Dim Result As Windows.Forms.DialogResult, MontoLetras As String
            Try
            
                     Dim frmFacGenerada As New frmFacturaGenerada
                            frmFacGenerada.FacturaGenerada = "Factura Generada Numero " & oinvoice.Number
                            frmFacGenerada.StartPosition = FormStartPosition.CenterParent
                            frmFacGenerada.ShowDialog()

                'MessageBox.Show("Factura Generada Numero " & oinvoice.Number, "", MessageBoxButtons.OK, MessageBoxIcon.Information)
                'CJaramillo - Se genera CUFE en el metodo BillReferences
                'Dim CUFE As String
                'Dim ClearCUFE As String
                'ClearCUFE = oinvoice.GeneraClearCUFE(oinvoice.Id)
                'CUFE = oinvoice.GeneraCUFE(oinvoice.Id) 'llamado 2
                'oinvoice.GeneraQR(oinvoice.Id, CUFE, ClearCUFE) 'llamado 2
                'CJAramillo [EB] - Se realiza la impresion de la factura
                'Result = MessageBox.Show("Desea Imprimir la Factura?", "Ventas", MessageBoxButtons.YesNo)
                'Result = MessageBox.Show("Se realizara la impresión de la factura", "Ventas", MessageBoxButtons.OK)
                MontoLetras = ValorLetras(decTotal, Coin)

                'If Result = DialogResult.OK Then
                    Imprime = oinvoice.Id
                    numfoc = oinvoice.Number
                    Monto = MontoLetras
                    'PrintInvoice(oinvoice.Id, MontoLetras)
                'End If

            Catch ex As Exception
                'MessageBox.Show("Error imprimiendo la factura.")
            End Try

            Else
            Resultado = False
            MessageBox.Show("Imposible generar Factura", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If


            Me.Close()

            ' End If
            'CJaramillo [EB] Se controla la excepcion
        Catch ex As Exception
            Resultado = False
            MessageBox.Show(ex.Message, "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub



    Private Function ValidateResFEInvoiceNumber() As Integer
        Dim oinv As New Billing.clsInvoice
        oinv.TravelAgencyBranchId = gintTravelAgencyBranchID
        oinv.UdlFileName = gstrBackOfficeUDLName
        Return oinv.ResFEInvoiceNumber

    End Function



    Private Sub cmdCancelar_Click(sender As System.Object, e As System.EventArgs) Handles cmdCancelar.Click
        ResulCancela = True
        Me.Close()
    End Sub

    'CJaramillo [EB]
    Public Sub generateGraphicRepresentation(ByVal type As Integer, ByVal archivo As Byte(), ByVal strNombrePDF As String)
        Try
            oinvoice.generateGraphicRepresentation(type, archivo, 1, strNombrePDF)
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error enviando representación grafica", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub
End Class