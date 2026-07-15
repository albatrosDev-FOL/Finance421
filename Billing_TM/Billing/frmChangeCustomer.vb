Imports BackOffice.Backoffice
Imports System.ComponentModel
Imports System.Reflection
Imports System.Windows.Forms

Namespace Billing_IO
    Public Class frmChangeCustomer
        Private mobjArrIds As ArrayList
        Private mobjIssuesIds As ArrayList
        Private mintFileID As Integer
        Private mintCustomerID As Integer
        Private objCustomer As Customer.clsCustomer
        Private oReference As Billing.clsReference
        Public Event Salir()
        Public Event MostrarFacturas(ByVal FileIds As ArrayList, ByVal strCustomerDoc As String)
        Private mParent As System.Windows.Forms.Form
        Private dsDatos As New ArrayList
        Private mstrUser As String
        Private mtkts As ArrayList
        Private SeAsignaron As New ArrayList


        Private m_iMessage As Integer
        Private Shared WM_QUERYENDSESSION As Integer = &H11 'this is a logoff, shutdown, or reboot
        Private Shared WM_FORMCONTROLMENU As Integer = 16 'form closed via form control menu

        Protected Overrides Sub WndProc(ByRef m As System.Windows.Forms.Message)

            m_iMessage = m.Msg

            ' If this is WM_QUERYENDSESSION, the closing event should be fired in the base WndProc
            MyBase.WndProc(m)

        End Sub 'WndProc



        Public Property User As String
            Get
                Return mstrUser
            End Get
            Set(value As String)
                mstrUser = value
            End Set
        End Property

        Public Property FileIDs() As ArrayList
            Get
                Return mobjArrIds
            End Get
            Set(value As ArrayList)
                mobjArrIds = value
            End Set
        End Property
        Public Property FileID() As Integer
            Get
                Return mintFileID
            End Get
            Set(value As Integer)
                mintFileID = value
                Me.txtExpedienteNo.Text = mintFileID

            End Set
        End Property
        Public Property CustomerID() As Integer
            Get
                Return mintCustomerID
            End Get
            Set(value As Integer)
                mintCustomerID = value
                If mintCustomerID <> 0 Then
                    oReference = New Billing.clsReference
                    oReference.UdlFileName = gstrBackOfficeUDLName
                    oReference.TravelAgencyBranchId = gintTravelAgencyBranchID
                    Dim strNombrecliente As String
                    strNombrecliente = oReference.ObtenerNombreCliente(mintCustomerID)

                    Me.lblCliente.Text = strNombrecliente & " Doc. Número:  " & oReference.ObtenerDocCliente(mintFileID)
                End If


            End Set
        End Property
        Public Property IssuesIDs() As ArrayList
            Get
                Return mobjIssuesIds
            End Get
            Set(value As ArrayList)
                mobjIssuesIds = value
                Dim intIndice As Integer
                Dim objIssues As clsIssues

                For intIndice = 0 To mobjIssuesIds.Count - 1
                    objIssues = New clsIssues
                    objIssues.PermiteCambiar = GetEnumChange(mobjIssuesIds(intIndice))
                    objIssues.PermiteAsignar = GetEnumChangeB(mobjIssuesIds(intIndice))
                    objIssues.ID = mobjIssuesIds(intIndice)
                    objIssues.Descripcion = GetEnumDescription(mobjIssuesIds(intIndice)).Split("/")(0)
                    dsDatos.Add(objIssues)
                Next
                Me.grdListIssues.DataSource = dsDatos

                Me.grdListIssues.Columns(1).Visible = False
                Me.grdListIssues.Columns(3).Visible = False

                Me.grdListIssues.Columns(0).HeaderText = "Descripción"
                Me.grdListIssues.Columns(0).Width = 300
                Me.grdListIssues.Columns(2).Width = 300
                Me.grdListIssues.Columns(2).HeaderText = "Acción"



                Dim objCellStyle As New System.Windows.Forms.DataGridViewCellStyle
                objCellStyle.BackColor = Drawing.Color.WhiteSmoke
                objCellStyle.SelectionForeColor = Drawing.Color.Black

                Dim blnPuedeCambiar As Boolean
                For Each dtRow As DataGridViewRow In Me.grdListIssues.Rows
                    blnPuedeCambiar = CBool(dtRow.Cells(3).Value)
                    If blnPuedeCambiar Then
                        'dtRow.Cells(2).Style = objCellStyle
                        grdListIssues.Rows(dtRow.Index).DefaultCellStyle = objCellStyle
                    End If
                Next






                'Me.grdListIssues.Columns(2).DefaultCellStyle = objCellStyle

            End Set
        End Property
        Public Property Parent As System.Windows.Forms.Form
            Get
                Return mParent
            End Get
            Set(value As System.Windows.Forms.Form)
                mParent = value
            End Set
        End Property
        Public Enum FAIssues
            <Description("Expediente Completo/0")> _
            Expediente_Completo = 0
            <Description("Falta remark numero identificacion cliente/1/Asignar identificacion cliente")> _
            Falta_remark_numero_identificacion_cliente = 1
            <Description("Falta remark tipo identificación cliente/1/Asignar tipo identificación cliente")> _
            Falta_remark_tipo_identificación_cliente = 2
            <Description("Tarjeta de Crédito no creada en BackOffice/0")> _
            Tarjeta_de_Crédito_no_creada_en_BackOffice = 3
            <Description("Falta remark Centro de Costo/1/Asignar Centro de Costo")> _
            Falta_remark_Centro_de_Costo = 4
            <Description("Falta remark ID de empleados/1/Asignar ID de empleados")> _
            Falta_remark_ID_de_empleados = 5
            <Description("Falta remark Orden de servicio/1/Asignar Orden de servicio")> _
            Falta_remark_Orden_de_servicio = 6
            <Description("Falta remark Razón de Viaje/1/Asignar Razón de Viaje")> _
            Falta_remark_Razón_de_Viaje = 7
            <Description("Centro de Costo no creado en BackOffice/1/Asignar Centro de Costo")> _
            Centro_de_Costo_no_creado_en_BackOffice = 8
            <Description("ID de empleado no creado en BackOffice/1/Asignar ID de Empleado")> _
            ID_de_empleado_no_creado_en_BackOffice = 9
            <Description("Razón de viaje no creada en BackOffice/1/Asignar Razòn de Viaje")> _
            Razón_de_viaje_no_creada_en_BackOffice = 10
            <Description("Falta remark Tarifa de referencia/0")> _
            Falta_remark_Tarifa_de_referencia = 11
            <Description("Falta remark Tarifa mínima/0")> _
            Falta_remark_Tarifa_mínima = 12
            <Description("Falta remark Tarifa Máxima/0")> _
            Falta_remark_Tarifa_Máxima = 13
            <Description("Falta remark Codigo del Tipo de viaje/0")> _
            Falta_remark_Codigo_del_Tipo_de_viaje = 14
            <Description("Falta remark Código del Destino/0")> _
            Falta_remark_Código_del_Destino = 15
            <Description("Codigo del Tipo de viaje no creado en BackOffice/0")> _
            Codigo_del_Tipo_de_viaje_no_creado_en_BackOffice = 16
            <Description("Código del Destino no creado en BackOffice/0")> _
            Código_del_Destino_no_creado_en_BackOffice = 17
            <Description("Falta remark Observaciones/0/Asignar Observaciones")> _
            Falta_remark_Observaciones = 18
            <Description("TRM no creada en BackOffice/0/AsignarTRM ")> _
            TRM_no_creada_en_BackOffice = 19
            <Description("Tiqueteador no creado en BackOffice/0")> _
            Tiqueteador_no_creado_en_BackOffice = 20
            <Description("Falta remark Vendedor/0")> _
            Falta_remark_Vendedor = 21
            <Description("Falta remark Sucursal/0")> _
            Falta_remark_Sucursal = 22
            <Description("Sucursal no creada en BackOffice/0")> _
            Sucursal_no_creada_en_BackOffice = 23
            <Description("Cliente no creado en BackOffice/1/Asignar identificacion cliente")> _
                Cliente_no_creado_en_BackOffice = 24
            <Description("Tiquete Original(Revisado) no se encontró en backoffice/1/Asignar Valor a Tiquete Original(Revisado)")> _
              Tiquete_Original_no_encontro_backoffice = 25



            <Description("Falta remark Nombres del Cliente/0/")> _
             Falta_remark_Nombres_del_Cliente = 26


            <Description("Falta remark Apellidos del Cliente/0/")> _
             Falta_remark_Apellidos_del_Cliente = 27

            <Description("Falta remark Teléfono del Cliente/0/")> _
              Falta_remark_Teléfono_del_Cliente = 28

            <Description("Falta remark Dirección del Cliente/0/")> _
              Falta_remark_Direccion_del_Cliente = 29

            <Description("Falta remark Numero de celular del Cliente/0/")> _
              Falta_remark_Numero_de_celular_del_Cliente = 30

            <Description("Falta remark Correo electrónico del Cliente/0/")> _
              Falta_remark_Correo_electrónico_del_Cliente = 31
            <Description("Falta remark Tarifa administrativa especial/0/")> _
            Falta_remark_Tarifa_administrativa_especial = 32
            <Description("Falta remark IVA TA especial/0/")> _
             Falta_remark_IVA_TA_especial = 33
            <Description("Falta remark FEE especial/0/")> _
              Falta_remark_FEE_especial = 34
            <Description("Falta remark IVA del FEE especial/0/")> _
            Falta_remark_IVA_del_FEE_especial = 35
        End Enum
        Public Shared Function GetEnumDescription(value As FAIssues) As String
            Dim fi As FieldInfo = value.GetType().GetField(value.ToString())
            Dim attributes1 As DescriptionAttribute() = CType(fi.GetCustomAttributes(GetType(DescriptionAttribute), False), DescriptionAttribute())
            If (attributes1 IsNot Nothing AndAlso attributes1.Length > 0) Then
                Return attributes1(0).Description
            Else
                Return value.ToString()
            End If
        End Function
        Public Shared Function GetEnumChange(value As FAIssues) As String
            Dim strResult As String
            Dim fi As FieldInfo = value.GetType().GetField(value.ToString())
            Dim attributes1 As DescriptionAttribute() = CType(fi.GetCustomAttributes(GetType(DescriptionAttribute), False), DescriptionAttribute())
            If (attributes1 IsNot Nothing AndAlso attributes1.Length > 0) Then
                If attributes1(0).Description.Split("/")(1) = "1" Then
                    strResult = attributes1(0).Description.Split("/")(2)
                Else
                    strResult = "Esta información se completará al momento de crear la Factura o Remisión"
                End If

            Else
                strResult = "Esta información se completará al momento de crear la Factura o Remisión"

            End If
            Return strResult
        End Function

        Public Shared Function GetEnumChangeB(value As FAIssues) As Boolean
            Dim blnResult As Boolean
            Dim fi As FieldInfo = value.GetType().GetField(value.ToString())
            Dim attributes1 As DescriptionAttribute() = CType(fi.GetCustomAttributes(GetType(DescriptionAttribute), False), DescriptionAttribute())
            If (attributes1 IsNot Nothing AndAlso attributes1.Length > 0) Then
                If attributes1(0).Description.Split("/")(1) = "1" Then
                    blnResult = True
                Else
                    blnResult = False
                End If

            Else
                blnResult = False

            End If
            Return blnResult
        End Function

        Private Sub grdListIssues_DoubleClick(sender As System.Object, e As System.EventArgs) Handles grdListIssues.DoubleClick
            Dim blnPuedeCambiar As Boolean
          

            Dim intFileID As FAIssues
            blnPuedeCambiar = CBool(Me.grdListIssues.Item(3, Me.grdListIssues.CurrentCell.RowIndex).Value)
            If blnPuedeCambiar Then
                intFileID = CInt(Me.grdListIssues.Item(1, Me.grdListIssues.CurrentCell.RowIndex).Value)
                Select Case intFileID
                    Case FAIssues.Falta_remark_numero_identificacion_cliente, FAIssues.Falta_remark_tipo_identificación_cliente, FAIssues.Cliente_no_creado_en_BackOffice
                        For Each ocontrol As System.Windows.Forms.UserControl In Me.pnlChangesControl.Controls
                            If TypeOf (ocontrol) Is uscCustomerChange Then
                                ocontrol.Dispose()
                            End If
                        Next
                        'Me.pnlChangesControl.Controls.Clear()
                        Dim objChangeCustomer As New uscCustomerChange
                        objChangeCustomer.FileID = mintFileID
                        objChangeCustomer.User = mstrUser
                        objChangeCustomer.Dock = Windows.Forms.DockStyle.Top
                        objChangeCustomer.Titulo = "Asignación de Cliente a Expediente"
                        AddHandler objChangeCustomer.ActualizarySalir, AddressOf ActualizarGrillaByCustomer
                        Me.pnlChangesControl.Controls.Add(objChangeCustomer)
                    Case FAIssues.Falta_remark_Centro_de_Costo, FAIssues.Centro_de_Costo_no_creado_en_BackOffice
                        If mintCustomerID <> 0 Then
                            For Each ocontrol As System.Windows.Forms.UserControl In Me.pnlChangesControl.Controls
                                If TypeOf (ocontrol) Is uscCustomerCostCenterChange Then
                                    ocontrol.Dispose()
                                End If
                            Next
                            Dim objChangeCustomer As New uscCustomerCostCenterChange
                            objChangeCustomer.FileID = mintFileID
                            objChangeCustomer.CustomerID = mintCustomerID
                            objChangeCustomer.User = mstrUser
                            objChangeCustomer.Dock = Windows.Forms.DockStyle.Top
                            AddHandler objChangeCustomer.ActualizarySalir, AddressOf ActualizarGrillaByCostCenter
                            objChangeCustomer.Titulo = "Asignación de Centro de Costo"
                            Me.pnlChangesControl.Controls.Add(objChangeCustomer)
                        Else
                            MsgBox("Para asignar un centro de costo, primero asigne un Cliente tipo Corporativo")
                        End If

                    Case FAIssues.Falta_remark_ID_de_empleados, FAIssues.ID_de_empleado_no_creado_en_BackOffice
                        If mintCustomerID <> 0 Then
                            For Each ocontrol As System.Windows.Forms.UserControl In Me.pnlChangesControl.Controls
                                If TypeOf (ocontrol) Is uscCustomerIDEmployeeChange Then
                                    ocontrol.Dispose()
                                End If
                            Next
                            Dim objChangeCustomer As New uscCustomerIDEmployeeChange
                            objChangeCustomer.FileID = mintFileID
                            objChangeCustomer.CustomerID = mintCustomerID
                            objChangeCustomer.Dock = Windows.Forms.DockStyle.Top
                            objChangeCustomer.User = mstrUser
                            AddHandler objChangeCustomer.ActualizarySalir, AddressOf ActualizarGrillaByIDEmployee
                            objChangeCustomer.Titulo = "Asignación de ID de Empleados"
                            Me.pnlChangesControl.Controls.Add(objChangeCustomer)
                        Else
                            MsgBox("Para asignar un ID de Empleados, primero asigne un Cliente tipo Corporativo")
                        End If


                    Case FAIssues.Falta_remark_Orden_de_servicio
                        If mintCustomerID <> 0 Then
                            For Each ocontrol As System.Windows.Forms.UserControl In Me.pnlChangesControl.Controls
                                If TypeOf (ocontrol) Is uscCustomerServiceOrder Then
                                    ocontrol.Dispose()
                                End If
                            Next
                            Dim objChangeCustomer As New uscCustomerServiceOrder
                            objChangeCustomer.FileID = mintFileID
                            objChangeCustomer.CustomerID = mintCustomerID
                            objChangeCustomer.User = mstrUser
                            objChangeCustomer.Dock = Windows.Forms.DockStyle.Top
                            AddHandler objChangeCustomer.ActualizarySalir, AddressOf ActualizarGrillaByserviceOrder
                            objChangeCustomer.Titulo = "Asignación de Orden de Servicio"
                            Me.pnlChangesControl.Controls.Add(objChangeCustomer)
                        Else
                            MsgBox("Para asignar una Orden de Servicio, primero asigne un Cliente tipo Corporativo")
                        End If

                    Case FAIssues.Falta_remark_Razón_de_Viaje, FAIssues.Razón_de_viaje_no_creada_en_BackOffice
                        If mintCustomerID <> 0 Then
                            For Each ocontrol As System.Windows.Forms.UserControl In Me.pnlChangesControl.Controls
                                If TypeOf (ocontrol) Is uscCustomerReasonCodeChange Then
                                    ocontrol.Dispose()
                                End If
                            Next
                            Dim objChangeCustomer As New uscCustomerReasonCodeChange

                            objChangeCustomer.FileID = mintFileID
                            objChangeCustomer.CustomerID = mintCustomerID
                            objChangeCustomer.User = mstrUser
                            objChangeCustomer.Dock = Windows.Forms.DockStyle.Top
                            objChangeCustomer.Titulo = "Asignación de Razon de Viaje"
                            AddHandler objChangeCustomer.ActualizarySalir, AddressOf ActualizarGrillaByReasonCode
                            Me.pnlChangesControl.Controls.Add(objChangeCustomer)
                        Else
                            MsgBox("Para asignar una Razón de Viaje, primero asigne un Cliente tipo Corporativo")
                        End If
                    Case FAIssues.TRM_no_creada_en_BackOffice
                        'Dim objChangeCustomer As New uscCustomerTRM
                        'objChangeCustomer.FileID = mintFileID
                        'objChangeCustomer.CustomerID = mintCustomerID
                        'objChangeCustomer.Dock = Windows.Forms.DockStyle.Top
                        ''objChangeCustomer.User = mstrUser
                        'objChangeCustomer.Titulo = "Asignación de TRM"
                        'AddHandler objChangeCustomer.ActualizarySalir, AddressOf ActualizarGrillaByTRM
                        'Me.pnlChangesControl.Controls.Add(objChangeCustomer)
                    Case FAIssues.Falta_remark_Observaciones
                        'Dim objChangeCustomer As New uscCustomerObservations
                        'objChangeCustomer.FileID = mintFileID
                        'objChangeCustomer.CustomerID = mintCustomerID
                        ''objChangeCustomer.User = mstrUser
                        'objChangeCustomer.Dock = Windows.Forms.DockStyle.Top
                        'objChangeCustomer.Titulo = "Asignación de Observaciones"
                        'AddHandler objChangeCustomer.ActualizarySalir, AddressOf ActualizarGrillaByObservaciones
                        'Me.pnlChangesControl.Controls.Add(objChangeCustomer)
                    Case FAIssues.Tiquete_Original_no_encontro_backoffice

                        For Each ocontrol As System.Windows.Forms.UserControl In Me.pnlChangesControl.Controls
                            If TypeOf (ocontrol) Is uscCheckedTktValue Then
                                ocontrol.Dispose()
                            End If
                        Next
                        Dim objCheckedTktValue As New uscCheckedTktValue

                        objCheckedTktValue.FileID = mintFileID
                        objCheckedTktValue.CustomerID = mintCustomerID
                        objCheckedTktValue.User = mstrUser
                        objCheckedTktValue.Dock = Windows.Forms.DockStyle.Top
                        objCheckedTktValue.Titulo = "Asignación de Valor revisado"
                        AddHandler objCheckedTktValue.ActualizarySalir, AddressOf ActualizarGrillaByCheckedTktValue
                        Me.pnlChangesControl.Controls.Add(objCheckedTktValue)

                End Select
            End If



        End Sub
        Private Sub ActualizarGrillaByCheckedTktValue(ByVal blnActualizo As Boolean)
            If blnActualizo Then
                oReference = New Billing.clsReference
                oReference.UdlFileName = gstrBackOfficeUDLName
                oReference.TravelAgencyBranchId = gintTravelAgencyBranchID
                mobjIssuesIds = oReference.ListFATracebyFileID(Me.mintFileID)
                Dim intIndice As Integer
                Dim objIssues As clsIssues
                dsDatos = New ArrayList

                For intIndice = 0 To mobjIssuesIds.Count - 1
                    objIssues = New clsIssues
                    objIssues.PermiteCambiar = GetEnumChange(mobjIssuesIds(intIndice))
                    objIssues.PermiteAsignar = GetEnumChangeB(mobjIssuesIds(intIndice))
                    objIssues.ID = mobjIssuesIds(intIndice)
                    objIssues.Descripcion = GetEnumDescription(mobjIssuesIds(intIndice)).Split("/")(0)
                    dsDatos.Add(objIssues)
                Next
                Me.grdListIssues.DataSource = Nothing
                Me.grdListIssues.DataSource = dsDatos
                Me.grdListIssues.Columns(1).Visible = False
                Me.grdListIssues.Columns(3).Visible = False

                Me.grdListIssues.Columns(0).HeaderText = "Descripción"
                Me.grdListIssues.Columns(0).Width = 300
                Me.grdListIssues.Columns(2).Width = 300
                Me.grdListIssues.Columns(2).HeaderText = "Acción"



                Dim objCellStyle As New System.Windows.Forms.DataGridViewCellStyle
                objCellStyle.BackColor = Drawing.Color.WhiteSmoke
                objCellStyle.SelectionForeColor = Drawing.Color.Black


                Me.grdListIssues.Columns(2).DefaultCellStyle = objCellStyle
                For Each ocontrol As System.Windows.Forms.UserControl In Me.pnlChangesControl.Controls
                    If TypeOf (ocontrol) Is uscCheckedTktValue Then
                        ocontrol.Dispose()
                    End If
                Next


            End If
        End Sub
        Private Sub ActualizarGrillaByCustomer(ByVal blnActualizo As Boolean, ByVal CustomerID As Integer)
            If blnActualizo Then
                SeAsignaron.Add(1)
                Me.mintCustomerID = CustomerID
                oReference = New Billing.clsReference
                oReference.UdlFileName = gstrBackOfficeUDLName
                oReference.TravelAgencyBranchId = gintTravelAgencyBranchID
                mobjIssuesIds = oReference.ListFATracebyFileID(Me.mintFileID)
                Dim intIndice As Integer
                Dim objIssues As clsIssues
                dsDatos = New ArrayList



                For intIndice = 0 To mobjIssuesIds.Count - 1
                    objIssues = New clsIssues
                    objIssues.PermiteCambiar = GetEnumChange(mobjIssuesIds(intIndice))
                    objIssues.PermiteAsignar = GetEnumChangeB(mobjIssuesIds(intIndice))
                    objIssues.ID = mobjIssuesIds(intIndice)
                    objIssues.Descripcion = GetEnumDescription(mobjIssuesIds(intIndice)).Split("/")(0)
                    dsDatos.Add(objIssues)
                Next
                Me.grdListIssues.DataSource = Nothing
                Me.grdListIssues.DataSource = dsDatos

                Me.grdListIssues.Columns(1).Visible = False
                Me.grdListIssues.Columns(3).Visible = False

                Me.grdListIssues.Columns(0).HeaderText = "Descripción"
                Me.grdListIssues.Columns(0).Width = 300
                Me.grdListIssues.Columns(2).Width = 500
                Me.grdListIssues.Columns(2).HeaderText = "Acción"





                Dim objCellStyle As New System.Windows.Forms.DataGridViewCellStyle
                objCellStyle.BackColor = Drawing.Color.WhiteSmoke
                objCellStyle.SelectionForeColor = Drawing.Color.Black

                Dim blnPuedeCambiar As Boolean
                For Each dtRow As DataGridViewRow In Me.grdListIssues.Rows
                    blnPuedeCambiar = CBool(dtRow.Cells(3).Value)
                    If blnPuedeCambiar Then
                        dtRow.Cells(2).Style = objCellStyle
                    End If
                Next





                'Me.grdListIssues.Columns(2).DefaultCellStyle = objCellStyle



                For Each ocontrol As System.Windows.Forms.UserControl In Me.pnlChangesControl.Controls
                    If TypeOf (ocontrol) Is uscCustomerChange Then
                        ocontrol.Dispose()
                    End If
                Next
            End If
        End Sub
        Private Sub ActualizarGrillaByCostCenter(ByVal blnActualizo As Boolean)
            If blnActualizo Then
                oReference = New Billing.clsReference
                oReference.UdlFileName = gstrBackOfficeUDLName
                oReference.TravelAgencyBranchId = gintTravelAgencyBranchID
                mobjIssuesIds = oReference.ListFATracebyFileID(Me.mintFileID)
                Dim intIndice As Integer
                Dim objIssues As clsIssues
                dsDatos = New ArrayList

                For intIndice = 0 To mobjIssuesIds.Count - 1
                    objIssues = New clsIssues
                    objIssues.PermiteCambiar = GetEnumChange(mobjIssuesIds(intIndice))
                    objIssues.PermiteAsignar = GetEnumChangeB(mobjIssuesIds(intIndice))
                    objIssues.ID = mobjIssuesIds(intIndice)
                    objIssues.Descripcion = GetEnumDescription(mobjIssuesIds(intIndice)).Split("/")(0)
                    dsDatos.Add(objIssues)
                Next
                Me.grdListIssues.DataSource = Nothing
                Me.grdListIssues.DataSource = dsDatos
                Me.grdListIssues.Columns(1).Visible = False
                Me.grdListIssues.Columns(3).Visible = False

                Me.grdListIssues.Columns(0).HeaderText = "Descripción"
                Me.grdListIssues.Columns(0).Width = 300
                Me.grdListIssues.Columns(2).Width = 300
                Me.grdListIssues.Columns(2).HeaderText = "Acción"



                Dim objCellStyle As New System.Windows.Forms.DataGridViewCellStyle
                objCellStyle.BackColor = Drawing.Color.WhiteSmoke
                objCellStyle.SelectionForeColor = Drawing.Color.Black


                Me.grdListIssues.Columns(2).DefaultCellStyle = objCellStyle
                For Each ocontrol As System.Windows.Forms.UserControl In Me.pnlChangesControl.Controls
                    If TypeOf (ocontrol) Is uscCustomerCostCenterChange Then
                        ocontrol.Dispose()
                    End If
                Next

            End If
        End Sub
        Private Sub ActualizarGrillaByIDEmployee(ByVal blnActualizo As Boolean)
            If blnActualizo Then
                oReference = New Billing.clsReference
                oReference.UdlFileName = gstrBackOfficeUDLName
                oReference.TravelAgencyBranchId = gintTravelAgencyBranchID
                mobjIssuesIds = oReference.ListFATracebyFileID(Me.mintFileID)
                Dim intIndice As Integer
                Dim objIssues As clsIssues
                dsDatos = New ArrayList
                SeAsignaron.Add(2)

                For intIndice = 0 To mobjIssuesIds.Count - 1
                    objIssues = New clsIssues
                    objIssues.PermiteCambiar = GetEnumChange(mobjIssuesIds(intIndice))
                    objIssues.PermiteAsignar = GetEnumChangeB(mobjIssuesIds(intIndice))
                    objIssues.ID = mobjIssuesIds(intIndice)
                    objIssues.Descripcion = GetEnumDescription(mobjIssuesIds(intIndice)).Split("/")(0)
                    dsDatos.Add(objIssues)
                Next
                Me.grdListIssues.DataSource = Nothing
                Me.grdListIssues.DataSource = dsDatos
                Me.grdListIssues.Columns(1).Visible = False
                Me.grdListIssues.Columns(3).Visible = False

                Me.grdListIssues.Columns(0).HeaderText = "Descripción"
                Me.grdListIssues.Columns(0).Width = 300
                Me.grdListIssues.Columns(2).Width = 300
                Me.grdListIssues.Columns(2).HeaderText = "Acción"



                Dim objCellStyle As New System.Windows.Forms.DataGridViewCellStyle
                objCellStyle.BackColor = Drawing.Color.WhiteSmoke
                objCellStyle.SelectionForeColor = Drawing.Color.Black


                Me.grdListIssues.Columns(2).DefaultCellStyle = objCellStyle
                For Each ocontrol As System.Windows.Forms.UserControl In Me.pnlChangesControl.Controls
                    If TypeOf (ocontrol) Is uscCustomerIDEmployeeChange Then
                        ocontrol.Dispose()
                    End If
                Next

            End If
        End Sub
        Private Sub ActualizarGrillaByserviceOrder(ByVal blnActualizo As Boolean)
            If blnActualizo Then
                oReference = New Billing.clsReference
                oReference.UdlFileName = gstrBackOfficeUDLName
                oReference.TravelAgencyBranchId = gintTravelAgencyBranchID
                mobjIssuesIds = oReference.ListFATracebyFileID(Me.mintFileID)
                Dim intIndice As Integer
                Dim objIssues As clsIssues
                dsDatos = New ArrayList
                SeAsignaron.Add(4)
                For intIndice = 0 To mobjIssuesIds.Count - 1
                    objIssues = New clsIssues
                    objIssues.PermiteCambiar = GetEnumChange(mobjIssuesIds(intIndice))
                    objIssues.PermiteAsignar = GetEnumChangeB(mobjIssuesIds(intIndice))
                    objIssues.ID = mobjIssuesIds(intIndice)
                    objIssues.Descripcion = GetEnumDescription(mobjIssuesIds(intIndice)).Split("/")(0)
                    dsDatos.Add(objIssues)
                Next
                Me.grdListIssues.DataSource = Nothing
                Me.grdListIssues.DataSource = dsDatos
                Me.grdListIssues.Columns(1).Visible = False
                Me.grdListIssues.Columns(3).Visible = False

                Me.grdListIssues.Columns(0).HeaderText = "Descripción"
                Me.grdListIssues.Columns(0).Width = 300
                Me.grdListIssues.Columns(2).Width = 300
                Me.grdListIssues.Columns(2).HeaderText = "Acción"



                Dim objCellStyle As New System.Windows.Forms.DataGridViewCellStyle
                objCellStyle.BackColor = Drawing.Color.WhiteSmoke
                objCellStyle.SelectionForeColor = Drawing.Color.Black


                Me.grdListIssues.Columns(2).DefaultCellStyle = objCellStyle
                For Each ocontrol As System.Windows.Forms.UserControl In Me.pnlChangesControl.Controls
                    If TypeOf (ocontrol) Is uscCustomerServiceOrder Then
                        ocontrol.Dispose()
                    End If
                Next

            End If
        End Sub
        Private Sub ActualizarGrillaByReasonCode(ByVal blnActualizo As Boolean)
            If blnActualizo Then
                oReference = New Billing.clsReference
                oReference.UdlFileName = gstrBackOfficeUDLName
                oReference.TravelAgencyBranchId = gintTravelAgencyBranchID
                mobjIssuesIds = oReference.ListFATracebyFileID(Me.mintFileID)
                Dim intIndice As Integer
                Dim objIssues As clsIssues
                dsDatos = New ArrayList
                SeAsignaron.Add(3)
                For intIndice = 0 To mobjIssuesIds.Count - 1
                    objIssues = New clsIssues
                    objIssues.PermiteCambiar = GetEnumChange(mobjIssuesIds(intIndice))
                    objIssues.PermiteAsignar = GetEnumChangeB(mobjIssuesIds(intIndice))
                    objIssues.ID = mobjIssuesIds(intIndice)
                    objIssues.Descripcion = GetEnumDescription(mobjIssuesIds(intIndice)).Split("/")(0)
                    dsDatos.Add(objIssues)
                Next
                Me.grdListIssues.DataSource = Nothing
                Me.grdListIssues.DataSource = dsDatos
                Me.grdListIssues.Columns(1).Visible = False
                Me.grdListIssues.Columns(3).Visible = False

                Me.grdListIssues.Columns(0).HeaderText = "Descripción"
                Me.grdListIssues.Columns(0).Width = 300
                Me.grdListIssues.Columns(2).Width = 300
                Me.grdListIssues.Columns(2).HeaderText = "Acción"



                Dim objCellStyle As New System.Windows.Forms.DataGridViewCellStyle
                objCellStyle.BackColor = Drawing.Color.WhiteSmoke
                objCellStyle.SelectionForeColor = Drawing.Color.Black


                Me.grdListIssues.Columns(2).DefaultCellStyle = objCellStyle
                For Each ocontrol As System.Windows.Forms.UserControl In Me.pnlChangesControl.Controls
                    If TypeOf (ocontrol) Is uscCustomerReasonCodeChange Then
                        ocontrol.Dispose()
                    End If
                Next

            End If
        End Sub
        Private Sub ActualizarGrillaByTRM(ByVal blnActualizo As Boolean)
            If blnActualizo Then
                oReference = New Billing.clsReference
                oReference.UdlFileName = gstrBackOfficeUDLName
                oReference.TravelAgencyBranchId = gintTravelAgencyBranchID
                mobjIssuesIds = oReference.ListFATracebyFileID(Me.mintFileID)
                Dim intIndice As Integer
                Dim objIssues As clsIssues
                dsDatos = New ArrayList

                For intIndice = 0 To mobjIssuesIds.Count - 1
                    objIssues = New clsIssues
                    objIssues.PermiteCambiar = GetEnumChange(mobjIssuesIds(intIndice))
                    objIssues.PermiteAsignar = GetEnumChangeB(mobjIssuesIds(intIndice))
                    objIssues.ID = mobjIssuesIds(intIndice)
                    objIssues.Descripcion = GetEnumDescription(mobjIssuesIds(intIndice)).Split("/")(0)
                    dsDatos.Add(objIssues)
                Next
                Me.grdListIssues.DataSource = Nothing
                Me.grdListIssues.DataSource = dsDatos
                Me.grdListIssues.Columns(1).Visible = False
                Me.grdListIssues.Columns(3).Visible = False

                Me.grdListIssues.Columns(0).HeaderText = "Descripción"
                Me.grdListIssues.Columns(0).Width = 300
                Me.grdListIssues.Columns(2).Width = 300
                Me.grdListIssues.Columns(2).HeaderText = "Acción"



                Dim objCellStyle As New System.Windows.Forms.DataGridViewCellStyle
                objCellStyle.BackColor = Drawing.Color.WhiteSmoke
                objCellStyle.SelectionForeColor = Drawing.Color.Black


                Me.grdListIssues.Columns(2).DefaultCellStyle = objCellStyle

                For Each ocontrol As System.Windows.Forms.UserControl In Me.pnlChangesControl.Controls
                    If TypeOf (ocontrol) Is uscCustomerTRM Then
                        ocontrol.Dispose()
                    End If
                Next

            End If
        End Sub
        Private Sub ActualizarGrillaByObservaciones(ByVal blnActualizo As Boolean)
            If blnActualizo Then
                oReference = New Billing.clsReference
                oReference.UdlFileName = gstrBackOfficeUDLName
                oReference.TravelAgencyBranchId = gintTravelAgencyBranchID
                mobjIssuesIds = oReference.ListFATracebyFileID(Me.mintFileID)
                Dim intIndice As Integer
                Dim objIssues As clsIssues
                dsDatos = New ArrayList

                For intIndice = 0 To mobjIssuesIds.Count - 1
                    objIssues = New clsIssues
                    objIssues.PermiteCambiar = GetEnumChange(mobjIssuesIds(intIndice))
                    objIssues.PermiteAsignar = GetEnumChangeB(mobjIssuesIds(intIndice))
                    objIssues.ID = mobjIssuesIds(intIndice)
                    objIssues.Descripcion = GetEnumDescription(mobjIssuesIds(intIndice)).Split("/")(0)
                    dsDatos.Add(objIssues)
                Next
                Me.grdListIssues.DataSource = Nothing
                Me.grdListIssues.DataSource = dsDatos
                Me.grdListIssues.Columns(1).Visible = False
                Me.grdListIssues.Columns(3).Visible = False

                Me.grdListIssues.Columns(0).HeaderText = "Descripción"
                Me.grdListIssues.Columns(0).Width = 300
                Me.grdListIssues.Columns(2).Width = 300
                Me.grdListIssues.Columns(2).HeaderText = "Acción"



                Dim objCellStyle As New System.Windows.Forms.DataGridViewCellStyle
                objCellStyle.BackColor = Drawing.Color.WhiteSmoke
                objCellStyle.SelectionForeColor = Drawing.Color.Black


                Me.grdListIssues.Columns(2).DefaultCellStyle = objCellStyle
                For Each ocontrol As System.Windows.Forms.UserControl In Me.pnlChangesControl.Controls
                    If TypeOf (ocontrol) Is uscCustomerObservations Then
                        ocontrol.Dispose()
                    End If
                Next

            End If
        End Sub
        Private Sub btnTerminar_Click(sender As System.Object, e As System.EventArgs) Handles btnTerminar.Click
            oReference = New Billing.clsReference
            oReference.UdlFileName = gstrBackOfficeUDLName
            oReference.TravelAgencyBranchId = gintTravelAgencyBranchID
            oReference.CompletarExpediente(Me.mintFileID, Me.mstrUser)

            Dim EsExpedienteCompleto As Boolean
            oReference = New Billing.clsReference
            oReference.UdlFileName = gstrBackOfficeUDLName
            oReference.TravelAgencyBranchId = gintTravelAgencyBranchID
            EsExpedienteCompleto = oReference.ESExpedienteCompleto(Me.mintFileID)
            Dim strCustomerDoc As String = oReference.ObtenerDocCliente(Me.mintFileID)
            If EsExpedienteCompleto And SeAsignaron.Count > 0 Then
                MsgBox("Han sido asignados los datos para Expediente Seleccionado", MsgBoxStyle.Information, "Documentador")
            End If
            RaiseEvent Salir()
            Me.Hide()
        End Sub

        Private Sub btnCargar_Click(sender As System.Object, e As System.EventArgs) Handles btnCargar.Click
            Dim EsExpedienteCompleto As Boolean
            oReference = New Billing.clsReference
            oReference.UdlFileName = gstrBackOfficeUDLName
            oReference.TravelAgencyBranchId = gintTravelAgencyBranchID
            oReference.CompletarExpediente(Me.mintFileID, Me.mstrUser)
            EsExpedienteCompleto = oReference.ESExpedienteCompleto(Me.mintFileID)
            Dim strCustomerDoc As String = oReference.ObtenerDocCliente(Me.mintFileID)
            If EsExpedienteCompleto Then
                Me.AddCustomerTAFeea(Me.FileIDs.Item(0))
                RaiseEvent MostrarFacturas(Me.FileIDs, strCustomerDoc)
                'RaiseEvent Salir()
                Me.Hide()
            Else
                MsgBox("Faltan datos al expediente " & Me.FileID & " para poder generar La Remisión o Factura")
            End If

        End Sub
        Private Sub AddCustomerTAFeea(ByVal FileID As Integer)
            Dim dsDatos As New DataSet
            oReference = New Billing.clsReference
            oReference.UdlFileName = gstrBackOfficeUDLName
            oReference.TravelAgencyBranchId = gintTravelAgencyBranchID
            dsDatos = oReference.ObtenerFileDetailsID(Me.mintFileID)

            Dim drResult As DataRow
            Dim objTA As TaFeeCalc.ClsTAFee
            Dim intFileDetailID As Integer
            Dim strAmadeusValidationValue As String

            For Each drResult In dsDatos.Tables(0).Rows
                objTA = New TaFeeCalc.ClsTAFee
                objTA.IsDA = False
                intFileDetailID = drResult.Item("ID")
                strAmadeusValidationValue = drResult.Item("AmadeusValidationValue")

                If oReference.ValidateIftktExistsTA(strAmadeusValidationValue, FileID) Then
                    objTA.FileDetailID = intFileDetailID
                    objTA.UdlFileName = gstrBackOfficeUDLName
                    objTA.Ta = 1
                    If objTA.Ta Then
                        Try
                            objTA.Process()
                        Catch ex As Exception
                            'MsgBox("No ha podido calcular la Tarifa Admnistrativa o el Fee, revise configuración")
                        End Try
                    End If
                End If
                If oReference.ValidateIftktExistsFEE(strAmadeusValidationValue, FileID) Then
                    objTA.FileDetailID = intFileDetailID
                    objTA.UdlFileName = gstrBackOfficeUDLName
                    objTA.Ta = 1
                    If objTA.Ta Then
                        Try
                            objTA.ProcessFEE()
                        Catch ex As Exception
                            'MsgBox("No ha podido calcular la Tarifa Admnistrativa o el Fee, revise configuración")
                        End Try
                    End If
                End If


            Next
        End Sub

        Private Sub frmChangeCustomer_FormClosing(sender As Object, e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
            If m_iMessage = WM_FORMCONTROLMENU Then
                e.Cancel = True
            End If
        End Sub
    End Class
End Namespace
