Imports DB_Component_V2
Imports System.Data
Imports System.Data.SqlClient

Public Class clsNewCxP1

#Region "Variables"

    Private oParams As Collection
    Private mudlFile As String
    Private objParameters As Collection
    Private objAuditoria As LogAuditoria.clsLog
    Private strDocumentNumber As String = ""
    Private intBusqueda As Integer
    Private strCheckNumber As String = ""
    Private mintAgencyBranchID As Integer
    Private intAccountingDocumentID As Integer
    Private strMoneda As String
    ' para guardar
    Private intThirdPartyID As Integer
    Private mdatInitialDate As DateTime ' tambien fecha egreso
    Private decTRM As Decimal
    Private strCuenta As String
    Private decValor As Decimal
    Private blnEfectivo As Integer
    Private intChequeId As Integer
    Private mdatFinalDate As DateTime   ' también fecha de cheque
    Private strBeneficiario As String = ""
    Private strObservacion As String
    Private dsPagos As DataSet      'las facturas de cartera proveedor 
    Private dsContab As DataSet
    Private dsComision As DataSet
    Private dsDeposito As DataSet
    Private datVence As DateTime

    Private strUsuario As String
    Private intBankId As Integer
    Private intEgreso As Integer
    Private blnAnulaCheque As Boolean
    Private strNumeroEgreso As String

    Private dsCruce As DataSet

#End Region

#Region "Propertys"

    Public Property Cruce() As DataSet
        Get
            Return dsCruce
        End Get
        Set(ByVal Value As DataSet)
            dsCruce = Value
        End Set
    End Property


    Public Property NumeroEgreso() As String
        Get
            Return strNumeroEgreso
        End Get
        Set(ByVal Value As String)
            strNumeroEgreso = Value
        End Set
    End Property



    Public Property Vence() As DateTime
        Get
            Return datVence
        End Get
        Set(ByVal Value As DateTime)
            datVence = Value
        End Set
    End Property

    Public Property Deposito() As DataSet
        Get
            Return dsDeposito
        End Get
        Set(ByVal Value As DataSet)
            dsDeposito = Value
        End Set
    End Property


    Public Property Comision() As DataSet
        Get
            Return dsComision
        End Get
        Set(ByVal Value As DataSet)
            dsComision = Value
        End Set
    End Property

    Public Property AnulaCheque() As Boolean
        Get
            Return blnAnulaCheque
        End Get
        Set(ByVal value As Boolean)
            blnAnulaCheque = value
        End Set
    End Property

    Public Property Egreso() As Integer
        Get
            Return intEgreso
        End Get
        Set(ByVal value As Integer)
            intEgreso = value
        End Set
    End Property

    Public Property BankId() As Integer
        Get
            Return intBankId
        End Get
        Set(ByVal value As Integer)
            intBankId = value
        End Set
    End Property

    Public Property Usuario() As String
        Get
            Return strUsuario
        End Get
        Set(ByVal Value As String)
            strUsuario = Value
        End Set
    End Property

    Public Property Contab() As DataSet
        Get
            Return dsContab
        End Get
        Set(ByVal Value As DataSet)
            dsContab = Value
        End Set
    End Property

    Public Property Observacion() As String
        Get
            Return strObservacion
        End Get
        Set(ByVal Value As String)
            strObservacion = Value
        End Set
    End Property

    Public Property ChequeId() As Integer
        Get
            Return intChequeId
        End Get
        Set(ByVal value As Integer)
            intChequeId = value
        End Set
    End Property

    Public Property Efectivo() As Integer
        Get
            Return blnEfectivo
        End Get
        Set(ByVal value As Integer)
            blnEfectivo = value
        End Set
    End Property

    Public Property Valor() As Decimal
        Get
            Return decValor
        End Get
        Set(ByVal value As Decimal)
            decValor = value
        End Set
    End Property

    Public Property Cuenta() As String
        Get
            Return strCuenta
        End Get
        Set(ByVal Value As String)
            strCuenta = Value
        End Set
    End Property

    Public Property TRM() As Decimal
        Get
            Return decTRM
        End Get
        Set(ByVal value As Decimal)
            decTRM = value
        End Set
    End Property

    Public Property Moneda() As String
        Get
            Return strMoneda
        End Get
        Set(ByVal Value As String)
            strMoneda = Value
        End Set
    End Property

    Public Property ThirdPartyID() As Integer
        Get
            Return intThirdPartyID
        End Get
        Set(ByVal value As Integer)
            intThirdPartyID = value
        End Set
    End Property

    Public Property AccountingDocumentID() As Integer
        Get
            Return intAccountingDocumentID
        End Get
        Set(ByVal value As Integer)
            intAccountingDocumentID = value
        End Set
    End Property

    Public Property AgencyBranchID() As Integer
        Get
            Return mintAgencyBranchID
        End Get
        Set(ByVal value As Integer)
            mintAgencyBranchID = value
        End Set
    End Property

    Public Property Pagos() As DataSet
        Get
            Return dsPagos
        End Get
        Set(ByVal Value As DataSet)
            dsPagos = Value
        End Set
    End Property

    Public Property Beneficiario() As String
        Get
            Return strBeneficiario
        End Get
        Set(ByVal Value As String)
            strBeneficiario = Value
        End Set
    End Property

    Public Property CheckNumber() As String
        Get
            Return strCheckNumber
        End Get
        Set(ByVal Value As String)
            strCheckNumber = Value
        End Set
    End Property

    Public Property Busqueda() As Integer
        Get
            Return intBusqueda
        End Get
        Set(ByVal value As Integer)
            intBusqueda = value
        End Set
    End Property

    Public Property DocumentNumber() As String
        Get
            Return strDocumentNumber
        End Get
        Set(ByVal Value As String)
            strDocumentNumber = Value
        End Set
    End Property

    Public Property InitialDate() As DateTime
        Get
            Return mdatInitialDate
        End Get
        Set(ByVal Value As DateTime)
            mdatInitialDate = Value
        End Set
    End Property

    Public Property FinalDate() As DateTime
        Get
            Return mdatFinalDate
        End Get
        Set(ByVal Value As DateTime)
            mdatFinalDate = Value
        End Set
    End Property

    Public Property udlFile() As String
        Get
            Return mudlFile
        End Get
        Set(ByVal Value As String)
            mudlFile = Value
        End Set
    End Property

#End Region

#Region "Methods"

  '''''''''''''''''''''''''''''''''''''''
    '  factura proveedor
  Public Function AnulaFactura() As String

    Dim objDatabase As New DataBaseCompV2.clsDbOperation
    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
    objDatabase.SPName = "sp_AnulaFactura"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
    objParameters = New Collection

    AddParameter("@intEgreso", DbType.Int32, Me.Egreso, ParameterDirection.Input)
    AddParameter("@intError", DbType.String, _
    "                                                                                         ", _
    ParameterDirection.InputOutput)

    If objDatabase.ExecuteSP(objParameters) Then
      Return objParameters.Item(2).Value
    Else
      Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
          " " + objDatabase.ErrorDescription)
      Return objParameters.Item(2).Value
    End If
  End Function

  Public Function ValidaNumero() As String

    Dim objDatabase As New DataBaseCompV2.clsDbOperation
    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
    objDatabase.SPName = "sp_ValidaNumero"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
    objParameters = New Collection

    AddParameter("@strDocumento", DbType.String, Me.DocumentNumber, ParameterDirection.Input)
    AddParameter("@datFechaEgreso", DbType.DateTime, Me.InitialDate, ParameterDirection.Input)
    AddParameter("@intThirdPartyID", DbType.Int32, Me.ThirdPartyID, ParameterDirection.Input)
    AddParameter("@intError", DbType.Int32, 0, ParameterDirection.InputOutput)

    If objDatabase.ExecuteSP(objParameters) Then

            Select Case objParameters.Item(4).Value
                Case 0
                    Return "SI"
                Case 1
                    Return "El documento ya fué digitado en el día"
                Case 2
                    Return "El documento ya esta asociado a un proveedor"
                Case Else
                    Return "Eror al validar el documento"
            End Select
    Else
      Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
          " " + objDatabase.ErrorDescription)
      Return "ERROR"
    End If
  End Function
     Public Function LoadResFE() As Object
        Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
       Dim dr As SqlClient.SqlDataReader
        Dim ResFE As String
        objParameters = New Collection

        AddParameter("@TravelAgencyBranchId", DbType.Int64, me.AgencyBranchID.ToString(), ParameterDirection.Input)
        odb.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
        odb.SPName = "FE_VerifyResSupportDoc"
        odb.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataReader
        If odb.ExecuteSP(objParameters) Then
            dr = odb.SqlDataReader
            If dr.Read Then
                ResFE = dr.Item("ResFE")
                dr = Nothing
                odb = Nothing
                Return ResFE
            Else
                Return Nothing
            End If
        Else
            Return Nothing
        End If

    End Function
    Public Function ResFEInvoiceNumber() As Integer
        Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection
        AddParameter("@intTravelAgyBranchID", DbType.Int32, me.AgencyBranchID.ToString(), ParameterDirection.Input)
        AddParameter("@Exist", DbType.Int16, 0, ParameterDirection.InputOutput)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
        objDatabase.SPName = "FE_VerifyResSupportDocNumber"
        objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

        If objDatabase.ExecuteSP(objParameters) Then
            Return objParameters.Item(2).value
        Else
           
            Return 0
        End If

    End Function
  Public Function SaveFacCXP(ByVal gstrUsuario As String) As String

    DeleteComision()
    SaveComision()
    SaveDeposito()

    DeleteCuenta()
    SaveCuenta()

    Dim oLog As LogAuditoria.clsLog

    Dim objDatabase As New DataBaseCompV2.clsDbOperation

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
    objDatabase.SPName = "sp_FacturaCXPSave"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
    objParameters = New Collection

    AddParameter("@intTravelAgencyBranchId", DbType.Int32, Me.AgencyBranchID, ParameterDirection.Input)
    AddParameter("@intThirdID", DbType.Int32, Me.ThirdPartyID, ParameterDirection.Input)
    AddParameter("@datFechaEgreso", DbType.DateTime, Me.InitialDate, ParameterDirection.Input)
    AddParameter("@decTasa", DbType.Decimal, Me.TRM, ParameterDirection.Input)
    AddParameter("@decValor", DbType.Decimal, Me.Valor, ParameterDirection.Input)
    AddParameter("@strObservacion", DbType.String, Me.Observacion, ParameterDirection.Input)
    AddParameter("@strUsuario", DbType.String, Me.Usuario, ParameterDirection.Input)
    AddParameter("@strDocumento", DbType.String, Me.DocumentNumber, ParameterDirection.Input)
    AddParameter("@strMoneda", DbType.String, Me.Moneda, ParameterDirection.Input)
    AddParameter("@intError", DbType.Int32, 0, ParameterDirection.InputOutput)
    AddParameter("@datVence", DbType.DateTime, Me.Vence, ParameterDirection.Input)

    If objDatabase.ExecuteSP(objParameters) Then
      If objParameters.Item(10).Value = 8 Then
        Return "ERROR Contabilización descuadrada"
      Else
        oLog = New LogAuditoria.clsLog
        oLog.UdlFileName = Me.udlFile
        oLog.DocumentValue = Me.DocumentNumber + " Valor: " + Me.Valor.ToString
        oLog.TypeCode = 210
        oLog.User = gstrusuario
        oLog.Save()
      End If
    Else
      Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
          " " + objDatabase.ErrorDescription)
      Return "ERROR"
    End If
  End Function

  Private Function SaveDeposito()
    Dim row As DataRow
    For Each row In Me.dsDeposito.Tables(0).Rows
      If row.Item("aplicado") > 0 Then
        Dim objDatabase As New DataBaseCompV2.clsDbOperation
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
        objDatabase.SPName = "sp_InsertTempDeposito"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
        objParameters = New Collection

        AddParameter("@DocumentNumber", DbType.String, row.Item("DocumentNumber"), ParameterDirection.Input)
        AddParameter("@saldo", DbType.Decimal, row.Item("saldo"), ParameterDirection.Input)
        objParameters(2).Precision = 18
        objParameters(2).Scale = 2

        AddParameter("@aplicado", DbType.Decimal, row.Item("aplicado"), ParameterDirection.Input)
        objParameters(3).Precision = 18
        objParameters(3).Scale = 2

        AddParameter("@Id", DbType.Int32, row.Item("id"), ParameterDirection.Input)
        AddParameter("@usuario", DbType.String, row.Item("usuario"), ParameterDirection.Input)

        If objDatabase.ExecuteSP(objParameters) Then
        Else
          Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
              " " + objDatabase.ErrorDescription)
        End If
      End If
    Next
  End Function

  Private Function SaveComision()

    Dim objDatabase As New DataBaseCompV2.clsDbOperation
    Dim daMovement As SqlClient.SqlDataAdapter
    Dim daImpuesto As SqlClient.SqlDataAdapter
    'Dim daDeposito As SqlClient.SqlDataAdapter
    Dim daItem As SqlClient.SqlDataAdapter

    Dim objCommInsert As New SqlClient.SqlCommand
    Dim objCommImpuesto As New SqlClient.SqlCommand
    'Dim objCommDeposito As New SqlClient.SqlCommand
    Dim objCommItem As New SqlClient.SqlCommand

    Dim param As SqlParameter
    Dim myTrans As SqlTransaction

    objDatabase.UDLFile = _
        System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile

    Dim conString As String = objDatabase.ConnectionString()
    Dim con As New SqlConnection(conString)

    ' items
    daItem = New SqlClient.SqlDataAdapter
    objCommItem.Connection = con
    objCommItem.CommandType = CommandType.StoredProcedure
    objCommItem.CommandText = "sp_InsertTempItem"

    daItem.InsertCommand = objCommItem

    daItem.InsertCommand.Parameters.Add _
        ("@factura", System.Data.SqlDbType.VarChar, 50, "factura")
    daItem.InsertCommand.Parameters.Add _
        ("@cliente", System.Data.SqlDbType.VarChar, 100, "cliente")
    daItem.InsertCommand.Parameters.Add _
        ("@producto", System.Data.SqlDbType.VarChar, 100, "producto")

    param = New SqlParameter("@tarifa", System.Data.SqlDbType.Decimal, 9, "tarifa")
    param.Precision = 18
    param.Scale = 2
    daItem.InsertCommand.Parameters.Add(param)

    param = New SqlParameter("@total", System.Data.SqlDbType.Decimal, 9, "total")
    param.Precision = 18
    param.Scale = 2
    daItem.InsertCommand.Parameters.Add(param)

    daItem.InsertCommand.Parameters.Add _
        ("@fecha", System.Data.SqlDbType.DateTime, 8, "fecha")

    param = New SqlParameter("@ValorAplicado", System.Data.SqlDbType.Decimal, 9, "ValorAplicado")
    param.Precision = 18
    param.Scale = 2
    daItem.InsertCommand.Parameters.Add(param)

    daItem.InsertCommand.Parameters.Add _
        ("@id", System.Data.SqlDbType.Int, 4, "id")
    daItem.InsertCommand.Parameters.Add _
        ("@usuario", System.Data.SqlDbType.VarChar, 50, "usuario")

    ' comision
    daMovement = New SqlClient.SqlDataAdapter
    objCommInsert.Connection = con
    objCommInsert.CommandType = CommandType.StoredProcedure
    objCommInsert.CommandText = "sp_InsertTempComision"

    daMovement.InsertCommand = objCommInsert

    param = New SqlParameter("@valor", System.Data.SqlDbType.Decimal, 9, "valor")
    param.Precision = 18
    param.Scale = 2
    daMovement.InsertCommand.Parameters.Add(param)
    daMovement.InsertCommand.Parameters.Add _
        ("@id", System.Data.SqlDbType.Int, 4, "id")
    daMovement.InsertCommand.Parameters.Add _
        ("@usuario", System.Data.SqlDbType.VarChar, 50, "usuario")

    ' impuesto
    daImpuesto = New SqlClient.SqlDataAdapter
    objCommImpuesto.Connection = con
    objCommImpuesto.CommandType = CommandType.StoredProcedure
    objCommImpuesto.CommandText = "sp_InsertTempImpuesto"

    daImpuesto.InsertCommand = objCommImpuesto

    daImpuesto.InsertCommand.Parameters.Add _
        ("@impuesto", System.Data.SqlDbType.VarChar, 50, "impuesto")
    daImpuesto.InsertCommand.Parameters.Add _
        ("@signo", System.Data.SqlDbType.VarChar, 50, "signo")

    param = New SqlParameter("@valor", System.Data.SqlDbType.Decimal, 9, "valor")
    param.Precision = 18
    param.Scale = 2
    daImpuesto.InsertCommand.Parameters.Add(param)

    daImpuesto.InsertCommand.Parameters.Add _
        ("@taxid", System.Data.SqlDbType.Int, 4, "taxid")
    daImpuesto.InsertCommand.Parameters.Add _
        ("@id", System.Data.SqlDbType.Int, 4, "id")
    daImpuesto.InsertCommand.Parameters.Add _
        ("@usuario", System.Data.SqlDbType.VarChar, 50, "usuario")

    ' deposito
    'daDeposito = New SqlClient.SqlDataAdapter
    'objCommDeposito.Connection = con
    'objCommDeposito.CommandType = CommandType.StoredProcedure
    'objCommDeposito.CommandText = "sp_InsertTempDeposito"

    'daDeposito.InsertCommand = objCommDeposito

    'daDeposito.InsertCommand.Parameters.Add _
    '   ("@DocumentNumber", System.Data.SqlDbType.VarChar, 50, "DocumentNumber")

    'param = New SqlParameter("@saldo", System.Data.SqlDbType.Decimal, 9, "saldo")
    'param.Precision = 18
    'param.Scale = 2
    'daDeposito.InsertCommand.Parameters.Add(param)

    'param = New SqlParameter("@aplicado", System.Data.SqlDbType.Decimal, 9, "aplicado")
    'param.Precision = 18
    'param.Scale = 2
    'daDeposito.InsertCommand.Parameters.Add(param)

    'daDeposito.InsertCommand.Parameters.Add _
    '   ("@id", System.Data.SqlDbType.Int, 4, "id")
    'daDeposito.InsertCommand.Parameters.Add _
    '    ("@usuario", System.Data.SqlDbType.VarChar, 50, "usuario")

    con.Open()
    myTrans = con.BeginTransaction()

    daMovement.InsertCommand.Transaction = myTrans
    daImpuesto.InsertCommand.Transaction = myTrans
    'daDeposito.InsertCommand.Transaction = myTrans
    daItem.InsertCommand.Transaction = myTrans

    Try

      daMovement.Update(Me.dsComision, "comision")
      daImpuesto.Update(Me.dsComision, "impuesto")
      daItem.Update(Me.dsPagos, "Aplicado")
      'daDeposito.Update(Me.dsDeposito, "Table")

      myTrans.Commit()
      Return True

    Catch ex As Exception

      myTrans.Rollback()
      MsgBox(ex.Message)
      Return False

    Finally

      con.Close()

    End Try

    daMovement = Nothing
    daImpuesto = Nothing
    'daDeposito = Nothing
    objDatabase = Nothing

  End Function

  Private Function DeleteComision()

    Dim objDatabase As New DataBaseCompV2.clsDbOperation
    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
    objDatabase.SPName = "sp_DeleteTempComision"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
    objParameters = New Collection
    AddParameter("@Usuario", DbType.String, Me.Usuario, ParameterDirection.Input)

    If objDatabase.ExecuteSP(objParameters) Then
    Else
      Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
          " " + objDatabase.ErrorDescription)
    End If

  End Function

  Public Function VentaXAplicar()


    Dim objDatabase As New DataBaseCompV2.clsDbOperation
    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
    objDatabase.SPName = "sp_VentaXAplicar"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
    objParameters = New Collection

    AddParameter("@intAgencyBranchID", DbType.Int32, Me.AgencyBranchID, ParameterDirection.Input)
    AddParameter("@intThirdPartyID", DbType.Int32, Me.ThirdPartyID, ParameterDirection.Input)
    AddParameter("@strMoneda", DbType.String, Me.strMoneda, ParameterDirection.Input)

    If objDatabase.ExecuteSP(objParameters) Then

      Me.dsPagos = objDatabase.Dataset

    Else

      Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
          " " + objDatabase.ErrorDescription)

    End If


  End Function

  Public Function LoadFacturaProveedor()

    Dim objDatabase As New DataBaseCompV2.clsDbOperation

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
    objDatabase.SPName = "sp_LoadFacturaProveedor"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
    objParameters = New Collection

    AddParameter("@intID", DbType.Int32, Me.intBusqueda, ParameterDirection.Input)

    If objDatabase.ExecuteSP(objParameters) Then

      Me.dsPagos = objDatabase.Dataset

    Else

      Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
          " " + objDatabase.ErrorDescription)

    End If


  End Function

  Public Function SearchFProveedor()

    Dim objDatabase As New DataBaseCompV2.clsDbOperation
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
    objDatabase.SPName = "sp_BuscaFProveedor"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
    objParameters = New Collection

    AddParameter("@intAgencyBranchID", DbType.Int32, Me.AgencyBranchID, ParameterDirection.Input)
    AddParameter("@intBusca", DbType.Int32, Me.Busqueda, ParameterDirection.Input)
    AddParameter("@datInitialDate", DbType.DateTime, Me.mdatInitialDate, ParameterDirection.Input)
    AddParameter("@datFinalDate", DbType.DateTime, Me.mdatFinalDate, ParameterDirection.Input)
    AddParameter("@strDocumentNumber", DbType.String, Me.DocumentNumber, ParameterDirection.Input)
    AddParameter("@strProveedor", DbType.Int32, Me.ThirdPartyID, ParameterDirection.Input)
    AddParameter("@bitPendiente", DbType.Boolean, Me.AnulaCheque, ParameterDirection.Input)


    If objDatabase.ExecuteSP(objParameters) Then

      Me.dsPagos = objDatabase.Dataset

    Else

      Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
          " " + objDatabase.ErrorDescription)

    End If

  End Function

  '''''''''''''''''''''''''''''''''''''''
  ' notas de tesoreria

  Public Function SaveNotaTesoreriaD()
    Dim objAuditoria As LogAuditoria.clsLog

    DeleteFPago()
    SaveFPago()

    DeleteCuenta()
    SaveCuenta()

    Dim strNN As String

    If Me.NumeroEgreso <> "" Then
      strNN = Me.NumeroEgreso
    Else
      strNN = "                              "
    End If

    Dim objDatabase As New DataBaseCompV2.clsDbOperation

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
    objDatabase.SPName = "sp_SaveNotaTesoreriaD"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
    objParameters = New Collection

    AddParameter("@intTravelAgencyBranchId", DbType.Int32, Me.AgencyBranchID, ParameterDirection.Input)
    AddParameter("@intThirdID", DbType.Int32, Me.ThirdPartyID, ParameterDirection.Input)
    AddParameter("@datFechaEgreso", DbType.DateTime, Me.InitialDate, ParameterDirection.Input)
    AddParameter("@decTasa", DbType.Decimal, Me.TRM, ParameterDirection.Input)
    AddParameter("@strCuenta", DbType.String, Me.Cuenta, ParameterDirection.Input)
    AddParameter("@intBankId", DbType.Int32, Me.BankId, ParameterDirection.Input)
    AddParameter("@decValor", DbType.Decimal, Me.Valor, ParameterDirection.Input)
    AddParameter("@strObservacion", DbType.String, Me.Observacion, ParameterDirection.Input)
    AddParameter("@strUsuario", DbType.String, Me.Usuario, ParameterDirection.Input)
    AddParameter("@strDocumento", DbType.String, strNN, ParameterDirection.InputOutput)

    If objDatabase.ExecuteSP(objParameters) Then
      objAuditoria = New LogAuditoria.clsLog

      objAuditoria.UdlFileName = mudlFile
      objAuditoria.DocumentValue = objParameters.Item(10).Value
            'objAuditoria.TypeCode = 196
            objAuditoria.TypeCode = 160
      objAuditoria.User = strUsuario
      objAuditoria.Save()
      objAuditoria = Nothing

      Return objParameters.Item(10).Value
    Else
      Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
          " " + objDatabase.ErrorDescription)
    End If
  End Function

  Public Function SaveNotaTesoreriaC()
    Dim objAuditoria As LogAuditoria.clsLog

    DeleteFPago()
    SaveFPago()

    DeleteCuenta()
    SaveCuenta()

    Dim strNN As String

    If Me.NumeroEgreso <> "" Then
      strNN = Me.NumeroEgreso
    Else
      strNN = "                              "
    End If

    Dim objDatabase As New DataBaseCompV2.clsDbOperation

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
    objDatabase.SPName = "sp_SaveNotaTesoreriaC"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
    objParameters = New Collection

    AddParameter("@intTravelAgencyBranchId", DbType.Int32, Me.AgencyBranchID, ParameterDirection.Input)
    AddParameter("@intThirdID", DbType.Int32, Me.ThirdPartyID, ParameterDirection.Input)
    AddParameter("@datFechaEgreso", DbType.DateTime, Me.InitialDate, ParameterDirection.Input)
    AddParameter("@decTasa", DbType.Decimal, Me.TRM, ParameterDirection.Input)
    AddParameter("@strCuenta", DbType.String, Me.Cuenta, ParameterDirection.Input)
    AddParameter("@intBankId", DbType.Int32, Me.BankId, ParameterDirection.Input)
    AddParameter("@decValor", DbType.Decimal, Me.Valor, ParameterDirection.Input)
    AddParameter("@strObservacion", DbType.String, Me.Observacion, ParameterDirection.Input)
    AddParameter("@strUsuario", DbType.String, Me.Usuario, ParameterDirection.Input)
    AddParameter("@strDocumento", DbType.String, strNN, ParameterDirection.InputOutput)

    If objDatabase.ExecuteSP(objParameters) Then
      objAuditoria = New LogAuditoria.clsLog

      objAuditoria.UdlFileName = mudlFile
      objAuditoria.DocumentValue = objParameters.Item(10).Value
            'objAuditoria.TypeCode = 197
            objAuditoria.TypeCode = 158
      objAuditoria.User = strUsuario
      objAuditoria.Save()
      objAuditoria = Nothing

      Return objParameters.Item(10).Value
    Else
      Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
          " " + objDatabase.ErrorDescription)
    End If
  End Function

  Private Function DeleteFPago()

    Dim objDatabase As New DataBaseCompV2.clsDbOperation

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
    objDatabase.SPName = "sp_DeleteTempFPago"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
    objParameters = New Collection

    AddParameter("@Usuario", DbType.String, Me.Usuario, ParameterDirection.Input)

    If objDatabase.ExecuteSP(objParameters) Then


    Else

      Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
          " " + objDatabase.ErrorDescription)

    End If

  End Function

  Private Function SaveFPago()

    Dim objDatabase As New DataBaseCompV2.clsDbOperation
    Dim daMovement As SqlClient.SqlDataAdapter
    Dim objCommInsert As New SqlClient.SqlCommand
    Dim param As SqlParameter
    Dim myTrans As SqlTransaction

    objDatabase.UDLFile = _
        System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile

    Dim conString As String = objDatabase.ConnectionString()
    Dim con As New SqlConnection(conString)

    daMovement = New SqlClient.SqlDataAdapter

    objCommInsert.Connection = con
    objCommInsert.CommandType = CommandType.StoredProcedure
    objCommInsert.CommandText = "sp_InsertTempFPago"

    daMovement.InsertCommand = objCommInsert

    daMovement.InsertCommand.Parameters.Add _
        ("@Nombre", System.Data.SqlDbType.VarChar, 100, "Nombre")

    param = New SqlParameter("@Valor", System.Data.SqlDbType.Decimal, 9, "Valor")
    param.Precision = 18
    param.Scale = 2
    daMovement.InsertCommand.Parameters.Add(param)

    daMovement.InsertCommand.Parameters.Add _
        ("@Numero", System.Data.SqlDbType.VarChar, 100, "Numero")
    daMovement.InsertCommand.Parameters.Add _
        ("@Voucher", System.Data.SqlDbType.VarChar, 100, "Voucher")
    daMovement.InsertCommand.Parameters.Add _
        ("@Usuario", System.Data.SqlDbType.VarChar, 50, "Usuario")

    con.Open()
    myTrans = con.BeginTransaction()

    daMovement.InsertCommand.Transaction = myTrans

    Try

      daMovement.Update(Me.dsPagos, "Pago")
      myTrans.Commit()
      Return True

    Catch ex As Exception

      myTrans.Rollback()
      MsgBox(ex.Message)
      Return False

    Finally

      con.Close()

    End Try

    daMovement = Nothing
    objDatabase = Nothing


  End Function

  Public Function SearchNotaT()

    Dim objDatabase As New DataBaseCompV2.clsDbOperation
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
    objDatabase.SPName = "sp_BuscaNotaT"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
    objParameters = New Collection

    AddParameter("@intAgencyBranchID", DbType.Int32, Me.AgencyBranchID, ParameterDirection.Input)
    AddParameter("@intBusca", DbType.Int32, Me.Busqueda, ParameterDirection.Input)
    AddParameter("@datInitialDate", DbType.DateTime, Me.mdatInitialDate, ParameterDirection.Input)
    AddParameter("@datFinalDate", DbType.DateTime, Me.mdatFinalDate, ParameterDirection.Input)
    AddParameter("@strDocumentNumber", DbType.String, Me.DocumentNumber, ParameterDirection.Input)
    AddParameter("@intAccountingDocumentID", DbType.Int32, Me.AccountingDocumentID, ParameterDirection.Input)

    If objDatabase.ExecuteSP(objParameters) Then
      Me.dsPagos = objDatabase.Dataset
    Else
      Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
          " " + objDatabase.ErrorDescription)
    End If
  End Function

  Public Function AnulaNotaT()
    ' anulacion de egreso y cheque
    Dim objAuditoria As LogAuditoria.clsLog
    Dim objDatabase As New DataBaseCompV2.clsDbOperation

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
    objDatabase.SPName = "sp_NotaTAnula"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
    objParameters = New Collection

    AddParameter("@intEgreso", DbType.Int32, Me.Egreso, ParameterDirection.Input)
    AddParameter("@intAccountingDocumentID", DbType.Int32, Me.AccountingDocumentID, ParameterDirection.Input)

    If objDatabase.ExecuteSP(objParameters) Then
      objAuditoria = New LogAuditoria.clsLog

      If Me.AccountingDocumentID = 13 Then
                'objAuditoria.TypeCode = 198
                objAuditoria.TypeCode = 168
      Else
                'objAuditoria.TypeCode = 199
                objAuditoria.TypeCode = 159
      End If

      objAuditoria.UdlFileName = mudlFile
      objAuditoria.DocumentValue = Me.NumeroEgreso
      objAuditoria.User = strUsuario
      objAuditoria.Save()
      objAuditoria = Nothing
    Else
      Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
          " " + objDatabase.ErrorDescription)
    End If
  End Function

  Public Function VerifyConciliation() As Boolean
    Dim objDatabase As New DataBaseCompV2.clsDbOperation
    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
    objDatabase.SPName = "sp_VerificaConciliacion"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
    objParameters = New Collection

    AddParameter("@intDocumento", DbType.Int32, Me.Egreso, ParameterDirection.Input)
    AddParameter("@bitResultado", DbType.Boolean, True, ParameterDirection.Output)

    If objDatabase.ExecuteSP(objParameters) Then
      Return objParameters.Item(2).Value
    Else
      Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
          " " + objDatabase.ErrorDescription)
      Return False
    End If
  End Function

  ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
  ' abajo pagos, 

  Public Function BuscaCruce() As Boolean

    Dim objDatabase As New DataBaseCompV2.clsDbOperation

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
    objDatabase.SPName = "sp_BuscaCarteraCliente"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
    objParameters = New Collection

    AddParameter("@intThirdPartyID", DbType.Int32, Me.ThirdPartyID, ParameterDirection.Input)
    AddParameter("@strMoneda", DbType.String, Me.strMoneda, ParameterDirection.Input)
    AddParameter("@intRegis", DbType.Int32, 0, ParameterDirection.InputOutput)

    If objDatabase.ExecuteSP(objParameters) Then

      If objParameters(3).Value > 0 Then
        Me.dsCruce = objDatabase.Dataset
        Return True
      Else
        Return False
      End If

    Else

      Return False
      Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
          " " + objDatabase.ErrorDescription)

    End If

  End Function

  Public Function CarteraProveedor()

    Dim objDatabase As New DataBaseCompV2.clsDbOperation
    Dim dsMovement As DataSet

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
    objDatabase.SPName = "sp_ListaCarteraProveedor"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
    objParameters = New Collection

    AddParameter("@intAgencyBranchID", DbType.Int32, Me.AgencyBranchID, ParameterDirection.Input)
    AddParameter("@intThirdPartyID", DbType.Int32, Me.ThirdPartyID, ParameterDirection.Input)
    AddParameter("@strMoneda", DbType.String, Me.strMoneda, ParameterDirection.Input)

    If objDatabase.ExecuteSP(objParameters) Then

      Me.dsPagos = objDatabase.Dataset

    Else

      Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
          " " + objDatabase.ErrorDescription)

    End If

  End Function

  Public Function AnulaPago(ByVal strUsuario As String, ByVal strDocumento As String)
    ' anulacion de egreso y cheque

    Dim objDatabase As New DataBaseCompV2.clsDbOperation
    Dim objAuditoria As LogAuditoria.clsLog


    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
    objDatabase.SPName = "sp_PagoAnula"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
    objParameters = New Collection

    AddParameter("@intEgreso", DbType.Int32, Me.Egreso, ParameterDirection.Input)
    AddParameter("@blnAnulaCheque", DbType.Boolean, Me.AnulaCheque, ParameterDirection.Input)

    If objDatabase.ExecuteSP(objParameters) Then

      ' Me.dsPagos = objDatabase.Dataset
        objAuditoria = New LogAuditoria.clsLog
        objAuditoria.DocumentValue = strDocumento
        objAuditoria.TypeCode = 108
        objAuditoria.User = strUsuario
        objAuditoria.UdlFileName = mudlFile
        objAuditoria.Save()
        objAuditoria = Nothing

    Else

      Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
          " " + objDatabase.ErrorDescription)

    End If

  End Function

  Private Function SavePago()

    Dim objDatabase As New DataBaseCompV2.clsDbOperation
    Dim daMovement As SqlClient.SqlDataAdapter
    Dim objCommInsert As New SqlClient.SqlCommand
    Dim param As SqlParameter
    Dim myTrans As SqlTransaction

    objDatabase.UDLFile = _
        System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile

    Dim conString As String = objDatabase.ConnectionString()
    Dim con As New SqlConnection(conString)

    daMovement = New SqlClient.SqlDataAdapter

    objCommInsert.Connection = con
    objCommInsert.CommandType = CommandType.StoredProcedure
    objCommInsert.CommandText = "sp_InsertTempPago"

    daMovement.InsertCommand = objCommInsert

    daMovement.InsertCommand.Parameters.Add _
        ("@InvoiceNumber", System.Data.SqlDbType.VarChar, 50, "InvoiceNumber")

    param = New SqlParameter("@BalanceValue", System.Data.SqlDbType.Decimal, 9, "BalanceValue")
    param.Precision = 18
    param.Scale = 2
    daMovement.InsertCommand.Parameters.Add(param)

    param = New SqlParameter("@ValorAplicado", System.Data.SqlDbType.Decimal, 9, "ValorAplicado")
    param.Precision = 18
    param.Scale = 2
    daMovement.InsertCommand.Parameters.Add(param)

    daMovement.InsertCommand.Parameters.Add _
        ("@BalanceId", System.Data.SqlDbType.Int, 4, "BalanceId")
    daMovement.InsertCommand.Parameters.Add _
        ("@InvoiceId", System.Data.SqlDbType.Int, 4, "InvoiceId")
    daMovement.InsertCommand.Parameters.Add _
        ("@Usuario", System.Data.SqlDbType.VarChar, 50, "Usuario")

    con.Open()
    myTrans = con.BeginTransaction()

    daMovement.InsertCommand.Transaction = myTrans

    Try

      daMovement.Update(Me.dsPagos, "Aplicado")
      myTrans.Commit()
      Return True

    Catch ex As Exception

      myTrans.Rollback()
      MsgBox(ex.Message)
      Return False

    Finally

      con.Close()

    End Try

    daMovement = Nothing
    objDatabase = Nothing

  End Function

  Private Function SavePagoCruce()

    Try

      Dim workRow() As DataRow
      workRow = dsCruce.Tables(0).Select("Aplicado > 0 ")
      Dim i As New Integer

      For i = 0 To workRow.GetLength(0) - 1

        Dim drNewRow As DataRow = Me.dsPagos.Tables(0).NewRow
        drNewRow("InvoiceNumber") = workRow(i).Item("InvoiceNumber")
        ' aqui poner identificador
        drNewRow("BalanceValue") = 1707
        drNewRow("ValorAplicado") = workRow(i).Item("Aplicado")
        drNewRow("BalanceId") = workRow(i).Item("Id")
        drNewRow("InvoiceId") = workRow(i).Item("InvoiceId")
        drNewRow("Usuario") = Me.Usuario
        Me.dsPagos.Tables(0).Rows.Add(drNewRow)

      Next

    Catch ex As Exception

    End Try

  End Function

  Private Function DeletePago()

    Dim objDatabase As New DataBaseCompV2.clsDbOperation

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
    objDatabase.SPName = "sp_DeleteTempPago"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
    objParameters = New Collection

    AddParameter("@Usuario", DbType.String, Me.Usuario, ParameterDirection.Input)

    If objDatabase.ExecuteSP(objParameters) Then


    Else

      Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
          " " + objDatabase.ErrorDescription)

    End If

  End Function

  Private Function DeleteCuenta()

    Dim objDatabase As New DataBaseCompV2.clsDbOperation

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
    objDatabase.SPName = "sp_DeleteTempCuenta"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
    objParameters = New Collection

    AddParameter("@Usuario", DbType.String, Me.Usuario, ParameterDirection.Input)

    If objDatabase.ExecuteSP(objParameters) Then

    Else

      Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
          " " + objDatabase.ErrorDescription)

    End If

  End Function

  Private Function SaveCuenta()

    Try
      Dim qq As Integer
      qq = Me.dsContab.Tables(0).Rows.Count()
    Catch ex As Exception
      Exit Function
    End Try

    Dim objDatabase As New DataBaseCompV2.clsDbOperation
    Dim daMovement As SqlClient.SqlDataAdapter
    Dim objCommInsert As New SqlClient.SqlCommand

    Dim param As SqlParameter
    Dim myTrans As SqlTransaction

    objDatabase.UDLFile = _
        System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile

    Dim conString As String = objDatabase.ConnectionString()
    Dim con As New SqlConnection(conString)

    daMovement = New SqlClient.SqlDataAdapter

    ' INSERT

    objCommInsert.Connection = con
    objCommInsert.CommandType = CommandType.StoredProcedure
    objCommInsert.CommandText = "sp_InsertTempCuenta"

    daMovement.InsertCommand = objCommInsert

    daMovement.InsertCommand.Parameters.Add _
        ("@intCompanyID", System.Data.SqlDbType.Int, 4, "CompanyID")
    daMovement.InsertCommand.Parameters.Add _
        ("@intAgencyBranchID", System.Data.SqlDbType.Int, 4, "AgencyBranchID")
    daMovement.InsertCommand.Parameters.Add _
        ("@intDocumentID", System.Data.SqlDbType.Int, 4, "DocumentID")
    daMovement.InsertCommand.Parameters.Add _
        ("@strDocumentNumber", System.Data.SqlDbType.VarChar, 10, "DocumentNumber")
    daMovement.InsertCommand.Parameters.Add _
        ("@datDate", System.Data.SqlDbType.DateTime, 8, "Date")
    daMovement.InsertCommand.Parameters.Add _
        ("@intMonth", System.Data.SqlDbType.Int, 4, "Month")
    daMovement.InsertCommand.Parameters.Add _
        ("@intYear", System.Data.SqlDbType.Int, 4, "Year")
    daMovement.InsertCommand.Parameters.Add _
        ("@intAccountID", System.Data.SqlDbType.Int, 4, "AccountID")
    daMovement.InsertCommand.Parameters.Add _
        ("@strAccountClass", System.Data.SqlDbType.VarChar, 1, "AccountClass")
    daMovement.InsertCommand.Parameters.Add _
        ("@strAccountGroup", System.Data.SqlDbType.VarChar, 1, "AccountGroup")
    daMovement.InsertCommand.Parameters.Add _
        ("@strAccountGreater", System.Data.SqlDbType.VarChar, 2, "AccountGreater")
    daMovement.InsertCommand.Parameters.Add _
        ("@strSubAccount", System.Data.SqlDbType.VarChar, 2, "SubAccount")
    daMovement.InsertCommand.Parameters.Add _
        ("@strAuxiliarAccount", System.Data.SqlDbType.VarChar, 44, "AuxiliarAccount")
    daMovement.InsertCommand.Parameters.Add _
        ("@intThirdPartyID", System.Data.SqlDbType.Int, 4, "ThirdPartyID")
    daMovement.InsertCommand.Parameters.Add _
        ("@intCenterCostID", System.Data.SqlDbType.Int, 4, "CenterCostID")
    daMovement.InsertCommand.Parameters.Add _
        ("@strMovementType", System.Data.SqlDbType.VarChar, 1, "MovementType")

    ''''''''
    param = New SqlParameter("@decValue", System.Data.SqlDbType.Decimal, 9, "Value")
    param.Precision = 18
    param.Scale = 2
    daMovement.InsertCommand.Parameters.Add(param)

    param = New SqlParameter("@decBase", System.Data.SqlDbType.Decimal, 9, "Base")
    param.Precision = 18
    param.Scale = 2
    daMovement.InsertCommand.Parameters.Add(param)

    daMovement.InsertCommand.Parameters.Add _
        ("@strDetail", System.Data.SqlDbType.VarChar, 100, "Detail")
    daMovement.InsertCommand.Parameters.Add _
        ("@blnClosed", System.Data.SqlDbType.Bit, 1, "Closed")
    daMovement.InsertCommand.Parameters.Add _
        ("@intTransactionID", System.Data.SqlDbType.Int, 4, "TransactionID")

    ' FIN UPDATE


    con.Open()
    myTrans = con.BeginTransaction()

    daMovement.InsertCommand.Transaction = myTrans

    Try

      daMovement.Update(Me.dsContab, "CountableMovement")
      myTrans.Commit()
      Return True

    Catch ex As Exception

      myTrans.Rollback()
      MsgBox(ex.Message)
      Return False

    Finally

      con.Close()

    End Try

    daMovement = Nothing
    objDatabase = Nothing


  End Function

  Public Function SaveEgreso() As String

    DeleteCuenta()
    SaveCuenta()

    Dim strNN As String

    If Me.NumeroEgreso <> "" Then
        strNN = Me.NumeroEgreso
    Else
        strNN = "                              "
    End If

    Dim objDatabase As New DataBaseCompV2.clsDbOperation

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
    objDatabase.SPName = "sp_PagoSaveEgreso"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
    objParameters = New Collection

    AddParameter("@intTravelAgencyBranchId", DbType.Int32, Me.AgencyBranchID, ParameterDirection.Input)
    AddParameter("@intThirdID", DbType.Int32, Me.ThirdPartyID, ParameterDirection.Input)
    AddParameter("@datFechaEgreso", DbType.DateTime, Me.InitialDate, ParameterDirection.Input)
    AddParameter("@decTasa", DbType.Decimal, Me.TRM, ParameterDirection.Input)
    AddParameter("@strCuenta", DbType.String, Me.Cuenta, ParameterDirection.Input)
    AddParameter("@intBankId", DbType.Int32, Me.BankId, ParameterDirection.Input)
    AddParameter("@decValor", DbType.Decimal, Me.Valor, ParameterDirection.Input)
    AddParameter("@intEfectivo", DbType.Int32, Me.Efectivo, ParameterDirection.Input)
    AddParameter("@intChequeId", DbType.Int32, Me.intChequeId, ParameterDirection.Input)
    AddParameter("@datFechaCheque", DbType.DateTime, Me.FinalDate, ParameterDirection.Input)
    AddParameter("@strBeneficiario", DbType.String, Me.Beneficiario, ParameterDirection.Input)
    AddParameter("@strObservacion", DbType.String, Me.Observacion, ParameterDirection.Input)
    AddParameter("@strUsuario", DbType.String, Me.Usuario, ParameterDirection.Input)
    AddParameter("@strDocumento", DbType.String, strNN, ParameterDirection.InputOutput)

    If objDatabase.ExecuteSP(objParameters) Then

      Return objParameters.Item(14).Value

    Else

            Throw New System.Exception(objDatabase.ErrorDescription)
        End If

    End Function

  Public Function Save() As String

    DeletePago()
    SavePagoCruce()
    SavePago()


    DeleteCuenta()
    SaveCuenta()

    Dim strNN As String
    If Me.NumeroEgreso <> "" Then
      strNN = Me.NumeroEgreso
    Else
      strNN = "                              "
    End If

    Dim objDatabase As New DataBaseCompV2.clsDbOperation

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
    objDatabase.SPName = "sp_PagoSave"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
    objParameters = New Collection

    AddParameter("@intTravelAgencyBranchId", DbType.Int32, Me.AgencyBranchID, ParameterDirection.Input)
    AddParameter("@intThirdID", DbType.Int32, Me.ThirdPartyID, ParameterDirection.Input)
    AddParameter("@datFechaEgreso", DbType.DateTime, Me.InitialDate, ParameterDirection.Input)
    AddParameter("@decTasa", DbType.Decimal, Me.TRM, ParameterDirection.Input)
    AddParameter("@strCuenta", DbType.String, Me.Cuenta, ParameterDirection.Input)
    AddParameter("@intBankId", DbType.Int32, Me.BankId, ParameterDirection.Input)
    AddParameter("@decValor", DbType.Decimal, Me.Valor, ParameterDirection.Input)
    AddParameter("@intEfectivo", DbType.Int32, Me.Efectivo, ParameterDirection.Input)
    AddParameter("@intChequeId", DbType.Int32, Me.intChequeId, ParameterDirection.Input)
    AddParameter("@datFechaCheque", DbType.DateTime, Me.FinalDate, ParameterDirection.Input)
    AddParameter("@strBeneficiario", DbType.String, Me.Beneficiario, ParameterDirection.Input)
    AddParameter("@strObservacion", DbType.String, Me.Observacion, ParameterDirection.Input)
    AddParameter("@strUsuario", DbType.String, Me.Usuario, ParameterDirection.Input)
    AddParameter("@strDocumento", DbType.String, strNN, ParameterDirection.InputOutput)

    If objDatabase.ExecuteSP(objParameters) Then

      Return objParameters.Item(14).Value

    Else

      Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
          " " + objDatabase.ErrorDescription)

    End If


  End Function

  Public Function LoadPago()

    Dim objDatabase As New DataBaseCompV2.clsDbOperation

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
    objDatabase.SPName = "sp_LoadPago"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
    objParameters = New Collection

    AddParameter("@intID", DbType.Int32, Me.intBusqueda, ParameterDirection.Input)

    If objDatabase.ExecuteSP(objParameters) Then

      Me.dsPagos = objDatabase.Dataset

    Else

      Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
          " " + objDatabase.ErrorDescription)

    End If

  End Function

  Public Function Search()

    Dim objDatabase As New DataBaseCompV2.clsDbOperation
    Dim dsMovement As DataSet

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
    objDatabase.SPName = "sp_BuscaPagos"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
    objParameters = New Collection

    AddParameter("@intAccountingDocumentID", DbType.Int32, Me.AccountingDocumentID, ParameterDirection.Input)
    AddParameter("@intAgencyBranchID", DbType.Int32, Me.AgencyBranchID, ParameterDirection.Input)
    AddParameter("@intBusca", DbType.Int32, Me.Busqueda, ParameterDirection.Input)
    AddParameter("@datInitialDate", DbType.DateTime, Me.mdatInitialDate, ParameterDirection.Input)
    AddParameter("@datFinalDate", DbType.DateTime, Me.mdatFinalDate, ParameterDirection.Input)
    AddParameter("@strDocumentNumber", DbType.String, Me.DocumentNumber, ParameterDirection.Input)
    AddParameter("@strCheckNumber", DbType.String, Me.CheckNumber, ParameterDirection.Input)
    AddParameter("@strBeneficiario", DbType.String, Me.Beneficiario, ParameterDirection.Input)

    If objDatabase.ExecuteSP(objParameters) Then

      Me.dsPagos = objDatabase.Dataset

    Else

      Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
          " " + objDatabase.ErrorDescription)

    End If

  End Function

  Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
    Dim oParam = New SqlClient.SqlParameter

    oParam.ParameterName = Name
    oParam.DbType = Type
    oParam.Value = Value
    oParam.Direction = Direction
    objParameters.Add(oParam)

  End Function

#End Region

End Class