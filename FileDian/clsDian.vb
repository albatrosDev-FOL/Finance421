Imports Microsoft.Office.Interop
Imports DB_Component_V2
Imports System.Data
Imports System.Data.SqlClient
Imports System
Imports System.IO

Public Class clsDian

#Region "Variables"

  Private intCompany As Integer
  Private intCodDianID As Integer

  Private intTipoRegistro As Integer
  Private intCodigo As Integer
  Private intSubCodigo As Integer
  Private decValorMinimo As Decimal
  Private strNITMenores As String
  Private strValor1 As String
  Private strValor2 As String
  Private strValor3 As String
  Private dsDAccount As FileDian.dsDianAccount

  ' variables de componentes
  Private intNewReg As Integer
  Private objParameters As Collection
  Private objParameters77 As Collection
  Private mudlFile As String

  ' variables version 2006
  Private strNombre As String
  Private intAno As Integer
  Private intCodCpt As Integer
  Private intFormato As Integer
  Private intVersion As Integer
  Private intEnvio As Integer
  Private datEnvio As Date
  Private datInicio As Date
  Private datFinal As Date
  Private intMaxRegistro As Integer
  Private strArchivo As String
  Private dsDetalle As DataSet
  Private strRazonSocialMenores As String
  Private strDocumento As String
  Private intCuenta1 As Integer
  Private intCuenta2 As Integer
  Private intTipoValor As Integer
  Private intId As Integer
  Private strNombreParagrafo As String


#End Region

#Region "Propertys"

  Public Property NombreParagrafo() As String
    Get
      Return strNombreParagrafo
    End Get
    Set(ByVal Value As String)
      strNombreParagrafo = Value
    End Set
  End Property

  Public Property Id() As Integer
    Get
      Return intId
    End Get
    Set(ByVal Value As Integer)
      intId = Value
    End Set
  End Property

  Public Property TipoValor() As Integer
    Get
      Return intTipoValor
    End Get
    Set(ByVal Value As Integer)
      intTipoValor = Value
    End Set
  End Property

  Public Property Cuenta2() As Integer
    Get
      Return intCuenta2
    End Get
    Set(ByVal Value As Integer)
      intCuenta2 = Value
    End Set
  End Property

  Public Property Cuenta1() As Integer
    Get
      Return intCuenta1
    End Get
    Set(ByVal Value As Integer)
      intCuenta1 = Value
    End Set
  End Property

  Public Property Documento() As String
    Get
      Return strDocumento
    End Get
    Set(ByVal Value As String)
      strDocumento = Value
    End Set
  End Property

  Public Property RazonSocialMenores() As String
    Get
      Return strRazonSocialMenores
    End Get
    Set(ByVal Value As String)
      strRazonSocialMenores = Value
    End Set
  End Property

  Public Property Detalle() As DataSet
    Get
      Return dsDetalle
    End Get
    Set(ByVal Value As DataSet)
      dsDetalle = Value
    End Set
  End Property

  Public Property dInicio() As Date
    Get
      Return datInicio
    End Get
    Set(ByVal Value As Date)
      datInicio = Value
    End Set
  End Property

  Public Property dFinal() As Date
    Get
      Return datFinal
    End Get
    Set(ByVal Value As Date)
      datFinal = Value
    End Set
  End Property

  Public Property dEnvio() As Date
    Get
      Return datEnvio
    End Get
    Set(ByVal Value As Date)
      datEnvio = Value
    End Set
  End Property

  Public Property Archivo() As String
    Get
      Return strArchivo
    End Get
    Set(ByVal Value As String)
      strArchivo = Value
    End Set
  End Property

  Public Property Nombre() As String
    Get
      Return strNombre
    End Get
    Set(ByVal Value As String)
      strNombre = Value
    End Set
  End Property

  Public Property MaxRegistro() As Integer
    Get
      Return intMaxRegistro
    End Get
    Set(ByVal Value As Integer)
      intMaxRegistro = Value
    End Set
  End Property

  Public Property Envio() As Integer
    Get
      Return intEnvio
    End Get
    Set(ByVal Value As Integer)
      intEnvio = Value
    End Set
  End Property

  Public Property Version() As Integer
    Get
      Return intVersion
    End Get
    Set(ByVal Value As Integer)
      intVersion = Value
    End Set
  End Property

  Public Property Formato() As Integer
    Get
      Return intFormato
    End Get
    Set(ByVal Value As Integer)
      intFormato = Value
    End Set
  End Property

  Public Property CodCpt() As Integer
    Get
      Return intCodCpt
    End Get
    Set(ByVal Value As Integer)
      intCodCpt = Value
    End Set
  End Property

  Public Property Ano() As Integer
    Get
      Return intAno
    End Get
    Set(ByVal Value As Integer)
      intAno = Value
    End Set
  End Property

  ''''''''''''''''''''''''''''

  Public Property NewReg() As Integer
    Get
      Return intNewReg
    End Get
    Set(ByVal Value As Integer)
      intNewReg = Value
    End Set
  End Property

  Public Property DAccount() As FileDian.dsDianAccount
    Get
      Return dsDAccount
    End Get
    Set(ByVal Value As FileDian.dsDianAccount)
      dsDAccount = Value
    End Set
  End Property


  Public Property Valor3() As String
    Get
      Return strValor3
    End Get
    Set(ByVal Value As String)
      strValor3 = Value
    End Set
  End Property

  Public Property Valor2() As String
    Get
      Return strValor2
    End Get
    Set(ByVal Value As String)
      strValor2 = Value
    End Set
  End Property

  Public Property Valor1() As String
    Get
      Return strValor1
    End Get
    Set(ByVal Value As String)
      strValor1 = Value
    End Set
  End Property

  Public Property NITMenores() As String
    Get
      Return strNITMenores
    End Get
    Set(ByVal Value As String)
      strNITMenores = Value
    End Set
  End Property

  Public Property ValorMinimo() As Decimal
    Get
      Return decValorMinimo
    End Get
    Set(ByVal Value As Decimal)
      decValorMinimo = Value
    End Set
  End Property


  Public Property SubCodigo() As Integer
    Get
      Return intSubCodigo
    End Get
    Set(ByVal Value As Integer)
      intSubCodigo = Value
    End Set
  End Property

  Public Property Codigo() As Integer
    Get
      Return intCodigo
    End Get
    Set(ByVal Value As Integer)
      intCodigo = Value
    End Set
  End Property


  Public Property TipoRegistro() As Integer
    Get
      Return intTipoRegistro
    End Get
    Set(ByVal Value As Integer)
      intTipoRegistro = Value
    End Set
  End Property


  Public Property CodDianID() As Integer
    Get
      Return intCodDianID
    End Get
    Set(ByVal Value As Integer)
      intCodDianID = Value
    End Set
  End Property

  Public Property Company() As Integer
    Get
      Return intCompany
    End Get
    Set(ByVal Value As Integer)
      intCompany = Value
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

  Public Function ListCodDian() As DataSet

    Dim objDatabase As New DataBaseCompV2.clsDbOperation

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
    objDatabase.SPName = "sp_ListCodDian"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
    objParameters = New Collection
    AddParameter("@intCompany", DbType.Int32, Me.intCompany, ParameterDirection.Input)

    If objDatabase.ExecuteSP(objParameters) Then

      Return objDatabase.Dataset

    Else

      Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
          " " + objDatabase.ErrorDescription)

    End If

    objDatabase = Nothing

  End Function

  Public Function LoadCodDianAccount() As DataSet

    Dim objDatabase As New DataBaseCompV2.clsDbOperation

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
    objDatabase.SPName = "sp_LoadCodDianAccount"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
    objParameters = New Collection
    AddParameter("@intCodDianID", DbType.Int32, Me.intCodDianID, ParameterDirection.Input)

    If objDatabase.ExecuteSP(objParameters) Then

      Return objDatabase.Dataset

    Else

      Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
          " " + objDatabase.ErrorDescription)

    End If

    objDatabase = Nothing

  End Function

  Public Function SaveCodDian() As Boolean

    ' extraemos el conectionstring del componente 
    Dim objDatabase As New DataBaseCompV2.clsDbOperation
    objDatabase.UDLFile = _
        System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
    Dim conString As String = objDatabase.ConnectionString()
    objDatabase = Nothing

    Dim myTrans As SqlTransaction
    Dim con As New SqlConnection(conString)

    '' coddian
    Dim cmdCodDian As SqlCommand = _
        New SqlCommand("sp_CodDian", con)

    cmdCodDian.CommandType = CommandType.StoredProcedure

    Dim CodDianParam As SqlParameter
    CodDianParam = New SqlParameter("@intCodDianId", DbType.Int32)
    CodDianParam.Direction = ParameterDirection.InputOutput
    CodDianParam.Value = Me.intCodDianID
    cmdCodDian.Parameters.Add(CodDianParam)

    Dim CompanyParamName As SqlParameter
    CompanyParamName = New SqlParameter("@intCompany", DbType.Int32)
    CompanyParamName.Direction = ParameterDirection.Input
    CompanyParamName.Value = Me.intCompany
    cmdCodDian.Parameters.Add(CompanyParamName)

    Dim TipoRegistroParamDes As SqlParameter
    TipoRegistroParamDes = New SqlParameter("@intTipoRegistro", DbType.Int32)
    TipoRegistroParamDes.Direction = ParameterDirection.Input
    TipoRegistroParamDes.Value = Me.intTipoRegistro
    cmdCodDian.Parameters.Add(TipoRegistroParamDes)

    Dim CodigoParamDes As SqlParameter
    CodigoParamDes = New SqlParameter("@intCodigo", DbType.Int32)
    CodigoParamDes.Direction = ParameterDirection.Input
    CodigoParamDes.Value = Me.Codigo
    cmdCodDian.Parameters.Add(CodigoParamDes)

    Dim SubCodigoParamDes As SqlParameter
    SubCodigoParamDes = New SqlParameter("@intSubCodigo", DbType.Int32)
    SubCodigoParamDes.Direction = ParameterDirection.Input
    SubCodigoParamDes.Value = Me.SubCodigo
    cmdCodDian.Parameters.Add(SubCodigoParamDes)

    Dim ValorMinimoParamDes As SqlParameter
    ValorMinimoParamDes = New SqlParameter("@decValorMinimo", DbType.Decimal)
    'ValorMinimoParamDes.Precision  '' faltan los decimales y presision
    ValorMinimoParamDes.Direction = ParameterDirection.Input
    ValorMinimoParamDes.Value = Me.decValorMinimo
    cmdCodDian.Parameters.Add(ValorMinimoParamDes)

    SubCodigoParamDes = New SqlParameter("@strNITMenores", DbType.String)
    SubCodigoParamDes.Direction = ParameterDirection.Input
    SubCodigoParamDes.Value = Me.NITMenores
    cmdCodDian.Parameters.Add(SubCodigoParamDes)

    Dim Valor1ParamDes As SqlParameter
    Valor1ParamDes = New SqlParameter("@strValor1", DbType.String)
    Valor1ParamDes.Direction = ParameterDirection.Input
    Valor1ParamDes.Value = Me.Valor1
    cmdCodDian.Parameters.Add(Valor1ParamDes)

    Dim Valor2ParamDes As SqlParameter
    Valor2ParamDes = New SqlParameter("@strValor2", DbType.String)
    Valor2ParamDes.Direction = ParameterDirection.Input
    Valor2ParamDes.Value = Me.Valor2
    cmdCodDian.Parameters.Add(Valor2ParamDes)

    Dim Valor3ParamDes As SqlParameter
    Valor3ParamDes = New SqlParameter("@strValor3", DbType.String)
    Valor3ParamDes.Direction = ParameterDirection.Input
    Valor3ParamDes.Value = Me.Valor3
    cmdCodDian.Parameters.Add(Valor3ParamDes)


    ' delete de las opciones
    Dim cmdDelOpcion As SqlCommand = _
        New SqlCommand("sp_DelCodDianAccount", con)
    cmdDelOpcion.CommandType = CommandType.StoredProcedure

    Dim delParam As SqlParameter
    delParam = New SqlParameter("@intCodDianId", DbType.Int32)
    delParam.Direction = ParameterDirection.Input


    '''''''''''''''
    'CodDIANAccount
    Dim daCodDianAccount As SqlClient.SqlDataAdapter
    Dim objCommInsert As New SqlClient.SqlCommand

    daCodDianAccount = New SqlClient.SqlDataAdapter

    ' insert roles opciones
    objCommInsert.Connection = con
    objCommInsert.CommandType = CommandType.StoredProcedure
    objCommInsert.CommandText = "sp_InsCodDianAccount"

    daCodDianAccount.InsertCommand = objCommInsert

    daCodDianAccount.InsertCommand.Parameters.Add _
        ("@intCodDianID", System.Data.SqlDbType.Int, 4, "CodDianID")
    daCodDianAccount.InsertCommand.Parameters.Add _
        ("@intAccountID1", System.Data.SqlDbType.Int, 4, "AccountID1")
    daCodDianAccount.InsertCommand.Parameters.Add _
        ("@intAccountID2", System.Data.SqlDbType.Int, 4, "AccountID2")


    'transaccion
    con.Open()
    myTrans = con.BeginTransaction()

    cmdCodDian.Transaction = myTrans
    cmdDelOpcion.Transaction = myTrans
    daCodDianAccount.InsertCommand.Transaction = myTrans

    Try

      cmdCodDian.ExecuteNonQuery()

      'en el caso de rol nuevo actualiza el código de rol
      If Me.intCodDianID = 0 Then

        Dim row As DataRow
        For Each row In dsDAccount.Tables(0).Rows
          row.BeginEdit()
          row.Item("CodDianID") = CodDianParam.Value()
          row.EndEdit()
        Next

      End If

      '  delete de todas las opciones (solo para modificacion)
      delParam.Value = CodDianParam.Value()
      cmdDelOpcion.Parameters.Add(delParam)
      cmdDelOpcion.ExecuteNonQuery()

      daCodDianAccount.Update(dsDAccount, "CodDIANAccount")
      Me.intNewReg = CodDianParam.Value()

      myTrans.Commit()
      Return True

    Catch ex As Exception

      myTrans.Rollback()
      MsgBox(ex.Message)
      Return False

    Finally

      con.Close()

    End Try

    daCodDianAccount = Nothing


  End Function

  Public Function DeleteCod() As Boolean

    Dim objDatabase As New DataBaseCompV2.clsDbOperation

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
    objDatabase.SPName = "sp_DelCodDian"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

    objParameters = New Collection
    AddParameter("@intCodDianId", DbType.Int32, Me.intCodDianID, ParameterDirection.Input)
    If objDatabase.ExecuteSP(objParameters) Then

      Return True

    Else

      Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
          " " + objDatabase.ErrorDescription)

    End If

    objDatabase = Nothing

  End Function

    ' guarda la estación que realizó la transacción

  Public Function EstacionSave()

    Dim objDatabase As New DataBaseCompV2.clsDbOperation

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
    objDatabase.SPName = "sp_EstacionSave"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
    objParameters = New Collection

    AddParameter("@intId", DbType.Int32, Me.Codigo, ParameterDirection.Input)
    AddParameter("@intAccountingDocumentId", DbType.Int32, Me.intCompany, ParameterDirection.Input)
    AddParameter("@strEstacion", DbType.String, Me.strValor1, ParameterDirection.Input)

    If objDatabase.ExecuteSP(objParameters) Then

    Else

      Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
          " " + objDatabase.ErrorDescription)

    End If
    objDatabase = Nothing

  End Function

  'versión 2006
  Public Function Genera()

        Dim intFormato As Integer
        Dim dsResultado As DataSet
        Dim objDatabase As New DataBaseCompV2.clsDbOperation

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
        objDatabase.SPName = "sp_GenDian"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        objParameters = New Collection
        AddParameter("@intCompany", DbType.Int32, Me.intCompany, ParameterDirection.Input)
        AddParameter("@intCodDianID", DbType.Int32, Me.intCodDianID, ParameterDirection.Input)
        AddParameter("@intFormato", DbType.Int32, 0, ParameterDirection.InputOutput)

        If objDatabase.ExecuteSP(objParameters) Then

            dsResultado = objDatabase.Dataset
            intFormato = objParameters.Item(3).value

            If IsDBNull(dsResultado) Then
                MsgBox("No existe información")
                Exit Function
            End If

            ''''''''''''''''''''''''''''''''''''  nuevo
            'Try

            '    Dim oExcel As Object
            '    Dim oBook As Object
            '    Dim oSheet As Object
            '    Dim oSheet2 As Object
            '    Dim oSheet3 As Object

            '    oExcel = CreateObject("Excel.Application")
            '    oBook = oExcel.Workbooks.Add
            '    oSheet = oBook.Worksheets(1)

            '    oSheet.Range("A" & Trim(Str(1))).Value = dsResultado.Tables(0).Rows(0).Item("Ano")
            '    oSheet.Range("B" & Trim(Str(1))).Value = dsResultado.Tables(0).Rows(0).Item("CodCpt")
            '    oSheet.Range("C" & Trim(Str(1))).Value = dsResultado.Tables(0).Rows(0).Item("Formato")
            '    oSheet.Range("D" & Trim(Str(1))).Value = dsResultado.Tables(0).Rows(0).Item("Version")
            '    oSheet.Range("E" & Trim(Str(1))).Value = dsResultado.Tables(0).Rows(0).Item("NumEnvio")
            '    oSheet.Range("F" & Trim(Str(1))).Value = dsResultado.Tables(0).Rows(0).Item("FecEnvio")
            '    oSheet.Range("G" & Trim(Str(1))).Value = dsResultado.Tables(0).Rows(0).Item("FecInicial")
            '    oSheet.Range("H" & Trim(Str(1))).Value = dsResultado.Tables(0).Rows(0).Item("FecFinal")
            '    oSheet.Range("I" & Trim(Str(1))).Value = dsResultado.Tables(0).Rows(0).Item("ValorTotal")
            '    oSheet.Range("J" & Trim(Str(1))).Value = dsResultado.Tables(0).Rows(0).Item("CantReg")

            '    oSheet2 = oBook.Worksheets(2)

            '    Dim intReg As Integer
            '    intReg = 1
            '    Dim row As DataRow

            '    For Each row In dsResultado.Tables(1).Rows

            '        If intFormato = 1002 Then

            '            oSheet2.Range("A" & Trim(Str(intReg))).Value = row.Item("cpt")
            '            oSheet2.Range("B" & Trim(Str(intReg))).Value = row.Item("tdoc")
            '            oSheet2.Range("C" & Trim(Str(intReg))).Value = row.Item("nid")
            '            oSheet2.Range("D" & Trim(Str(intReg))).Value = row.Item("dv")
            '            oSheet2.Range("E" & Trim(Str(intReg))).Value = row.Item("apl1")
            '            oSheet2.Range("F" & Trim(Str(intReg))).Value = row.Item("apl2")
            '            oSheet2.Range("G" & Trim(Str(intReg))).Value = row.Item("nom1")
            '            oSheet2.Range("H" & Trim(Str(intReg))).Value = row.Item("nom2")
            '            oSheet2.Range("I" & Trim(Str(intReg))).Value = row.Item("raz")
            '            oSheet2.Range("J" & Trim(Str(intReg))).Value = row.Item("dir")
            '            oSheet2.Range("K" & Trim(Str(intReg))).Value = row.Item("dpto")
            '            oSheet2.Range("L" & Trim(Str(intReg))).Value = row.Item("mun")
            '            oSheet2.Range("M" & Trim(Str(intReg))).Value = row.Item("vabo")
            '            oSheet2.Range("N" & Trim(Str(intReg))).Value = row.Item("vret")

            '        ElseIf intFormato = 1017 Then

            '            oSheet2.Range("A" & Trim(Str(intReg))).Value = row.Item("cpt")
            '            oSheet2.Range("B" & Trim(Str(intReg))).Value = row.Item("tdoc")
            '            oSheet2.Range("C" & Trim(Str(intReg))).Value = row.Item("nid")
            '            oSheet2.Range("D" & Trim(Str(intReg))).Value = row.Item("dv")
            '            oSheet2.Range("E" & Trim(Str(intReg))).Value = row.Item("apl1")
            '            oSheet2.Range("F" & Trim(Str(intReg))).Value = row.Item("apl2")
            '            oSheet2.Range("G" & Trim(Str(intReg))).Value = row.Item("nom1")
            '            oSheet2.Range("H" & Trim(Str(intReg))).Value = row.Item("nom2")
            '            oSheet2.Range("I" & Trim(Str(intReg))).Value = row.Item("raz")
            '            oSheet2.Range("J" & Trim(Str(intReg))).Value = row.Item("ing")
            '            oSheet2.Range("K" & Trim(Str(intReg))).Value = row.Item("des")
            '            oSheet2.Range("L" & Trim(Str(intReg))).Value = row.Item("tdocm")
            '            oSheet2.Range("M" & Trim(Str(intReg))).Value = row.Item("nitm")
            '            oSheet2.Range("N" & Trim(Str(intReg))).Value = row.Item("dvm")
            '            oSheet2.Range("O" & Trim(Str(intReg))).Value = row.Item("apl1m")
            '            oSheet2.Range("P" & Trim(Str(intReg))).Value = row.Item("apl2m")
            '            oSheet2.Range("Q" & Trim(Str(intReg))).Value = row.Item("nom1m")
            '            oSheet2.Range("R" & Trim(Str(intReg))).Value = row.Item("nom2m")
            '            oSheet2.Range("S" & Trim(Str(intReg))).Value = row.Item("razm")

            '        ElseIf intFormato = 1055 Then

            '            oSheet2.Range("A" & Trim(Str(intReg))).Value = row.Item("tdoc")
            '            oSheet2.Range("B" & Trim(Str(intReg))).Value = row.Item("nid")
            '            oSheet2.Range("C" & Trim(Str(intReg))).Value = row.Item("dv")
            '            oSheet2.Range("D" & Trim(Str(intReg))).Value = row.Item("apl1")
            '            oSheet2.Range("E" & Trim(Str(intReg))).Value = row.Item("apl2")
            '            oSheet2.Range("F" & Trim(Str(intReg))).Value = row.Item("nom1")
            '            oSheet2.Range("G" & Trim(Str(intReg))).Value = row.Item("nom2")
            '            oSheet2.Range("H" & Trim(Str(intReg))).Value = row.Item("raz")
            '            oSheet2.Range("I" & Trim(Str(intReg))).Value = row.Item("val")
            '            oSheet2.Range("J" & Trim(Str(intReg))).Value = row.Item("tdocm")
            '            oSheet2.Range("K" & Trim(Str(intReg))).Value = row.Item("nitm")
            '            oSheet2.Range("L" & Trim(Str(intReg))).Value = row.Item("dvm")
            '            oSheet2.Range("M" & Trim(Str(intReg))).Value = row.Item("apl1m")
            '            oSheet2.Range("N" & Trim(Str(intReg))).Value = row.Item("apl2m")
            '            oSheet2.Range("O" & Trim(Str(intReg))).Value = row.Item("nom1m")
            '            oSheet2.Range("P" & Trim(Str(intReg))).Value = row.Item("nom2m")
            '            oSheet2.Range("Q" & Trim(Str(intReg))).Value = row.Item("razm")

            '        ElseIf intFormato = 1018 Then

            '            oSheet2.Range("A" & Trim(Str(intReg))).Value = row.Item("cpt")
            '            oSheet2.Range("B" & Trim(Str(intReg))).Value = row.Item("tdoc")
            '            oSheet2.Range("C" & Trim(Str(intReg))).Value = row.Item("nid")
            '            oSheet2.Range("D" & Trim(Str(intReg))).Value = row.Item("dv")
            '            oSheet2.Range("E" & Trim(Str(intReg))).Value = row.Item("apl1")
            '            oSheet2.Range("F" & Trim(Str(intReg))).Value = row.Item("apl2")
            '            oSheet2.Range("G" & Trim(Str(intReg))).Value = row.Item("nom1")
            '            oSheet2.Range("H" & Trim(Str(intReg))).Value = row.Item("nom2")
            '            oSheet2.Range("I" & Trim(Str(intReg))).Value = row.Item("raz")
            '            oSheet2.Range("J" & Trim(Str(intReg))).Value = row.Item("dir")
            '            oSheet2.Range("K" & Trim(Str(intReg))).Value = row.Item("dpto")
            '            oSheet2.Range("L" & Trim(Str(intReg))).Value = row.Item("mun")
            '            oSheet2.Range("M" & Trim(Str(intReg))).Value = row.Item("sal")
            '            oSheet2.Range("N" & Trim(Str(intReg))).Value = row.Item("tdocm")
            '            oSheet2.Range("O" & Trim(Str(intReg))).Value = row.Item("nitm")
            '            oSheet2.Range("P" & Trim(Str(intReg))).Value = row.Item("dvm")
            '            oSheet2.Range("Q" & Trim(Str(intReg))).Value = row.Item("apl1m")
            '            oSheet2.Range("R" & Trim(Str(intReg))).Value = row.Item("apl2m")
            '            oSheet2.Range("S" & Trim(Str(intReg))).Value = row.Item("nom1m")
            '            oSheet2.Range("T" & Trim(Str(intReg))).Value = row.Item("nom2m")
            '            oSheet2.Range("U" & Trim(Str(intReg))).Value = row.Item("razm")


            '        End If

            '        intReg += 1

            '    Next


            '    oSheet3 = oBook.Worksheets(3)
            '    intReg = 1
            '    Dim row1 As DataRow

            '    For Each row1 In dsResultado.Tables(2).Rows

            '        If intFormato = 1002 Then

            '            oSheet3.Range("A" & Trim(Str(intReg))).Value = row1.Item("cpt")
            '            oSheet3.Range("B" & Trim(Str(intReg))).Value = row1.Item("tdoc")
            '            oSheet3.Range("C" & Trim(Str(intReg))).Value = row1.Item("nid")
            '            oSheet3.Range("D" & Trim(Str(intReg))).Value = row1.Item("dv")
            '            oSheet3.Range("E" & Trim(Str(intReg))).Value = row1.Item("apl1")
            '            oSheet3.Range("F" & Trim(Str(intReg))).Value = row1.Item("apl2")
            '            oSheet3.Range("G" & Trim(Str(intReg))).Value = row1.Item("nom1")
            '            oSheet3.Range("H" & Trim(Str(intReg))).Value = row1.Item("nom2")
            '            oSheet3.Range("I" & Trim(Str(intReg))).Value = row1.Item("raz")
            '            oSheet3.Range("J" & Trim(Str(intReg))).Value = row1.Item("dir")
            '            oSheet3.Range("K" & Trim(Str(intReg))).Value = row1.Item("dpto")
            '            oSheet3.Range("L" & Trim(Str(intReg))).Value = row1.Item("mun")
            '            oSheet3.Range("M" & Trim(Str(intReg))).Value = row1.Item("vabo")
            '            oSheet3.Range("N" & Trim(Str(intReg))).Value = row1.Item("vret")

            '        ElseIf intFormato = 1017 Then

            '            oSheet3.Range("A" & Trim(Str(intReg))).Value = row1.Item("cpt")
            '            oSheet3.Range("B" & Trim(Str(intReg))).Value = row1.Item("tdoc")
            '            oSheet3.Range("C" & Trim(Str(intReg))).Value = row1.Item("nid")
            '            oSheet3.Range("D" & Trim(Str(intReg))).Value = row1.Item("dv")
            '            oSheet3.Range("E" & Trim(Str(intReg))).Value = row1.Item("apl1")
            '            oSheet3.Range("F" & Trim(Str(intReg))).Value = row1.Item("apl2")
            '            oSheet3.Range("G" & Trim(Str(intReg))).Value = row1.Item("nom1")
            '            oSheet3.Range("H" & Trim(Str(intReg))).Value = row1.Item("nom2")
            '            oSheet3.Range("I" & Trim(Str(intReg))).Value = row1.Item("raz")
            '            oSheet3.Range("J" & Trim(Str(intReg))).Value = row1.Item("ing")
            '            oSheet3.Range("K" & Trim(Str(intReg))).Value = row1.Item("des")
            '            oSheet3.Range("L" & Trim(Str(intReg))).Value = row1.Item("tdocm")
            '            oSheet3.Range("M" & Trim(Str(intReg))).Value = row1.Item("nitm")
            '            oSheet3.Range("N" & Trim(Str(intReg))).Value = row1.Item("dvm")
            '            oSheet3.Range("O" & Trim(Str(intReg))).Value = row1.Item("apl1m")
            '            oSheet3.Range("P" & Trim(Str(intReg))).Value = row1.Item("apl2m")
            '            oSheet3.Range("Q" & Trim(Str(intReg))).Value = row1.Item("nom1m")
            '            oSheet3.Range("R" & Trim(Str(intReg))).Value = row1.Item("nom2m")
            '            oSheet3.Range("S" & Trim(Str(intReg))).Value = row1.Item("razm")

            '        ElseIf intFormato = 1055 Then

            '            oSheet3.Range("A" & Trim(Str(intReg))).Value = row1.Item("tdoc")
            '            oSheet3.Range("B" & Trim(Str(intReg))).Value = row1.Item("nid")
            '            oSheet3.Range("C" & Trim(Str(intReg))).Value = row1.Item("dv")
            '            oSheet3.Range("D" & Trim(Str(intReg))).Value = row1.Item("apl1")
            '            oSheet3.Range("E" & Trim(Str(intReg))).Value = row1.Item("apl2")
            '            oSheet3.Range("F" & Trim(Str(intReg))).Value = row1.Item("nom1")
            '            oSheet3.Range("G" & Trim(Str(intReg))).Value = row1.Item("nom2")
            '            oSheet3.Range("H" & Trim(Str(intReg))).Value = row1.Item("raz")
            '            oSheet3.Range("I" & Trim(Str(intReg))).Value = row1.Item("val")
            '            oSheet3.Range("J" & Trim(Str(intReg))).Value = row1.Item("tdocm")
            '            oSheet3.Range("K" & Trim(Str(intReg))).Value = row1.Item("nitm")
            '            oSheet3.Range("L" & Trim(Str(intReg))).Value = row1.Item("dvm")
            '            oSheet3.Range("M" & Trim(Str(intReg))).Value = row1.Item("apl1m")
            '            oSheet3.Range("N" & Trim(Str(intReg))).Value = row1.Item("apl2m")
            '            oSheet3.Range("O" & Trim(Str(intReg))).Value = row1.Item("nom1m")
            '            oSheet3.Range("P" & Trim(Str(intReg))).Value = row1.Item("nom2m")
            '            oSheet3.Range("Q" & Trim(Str(intReg))).Value = row1.Item("razm")

            '        ElseIf intFormato = 1018 Then

            '            oSheet3.Range("A" & Trim(Str(intReg))).Value = row1.Item("cpt")
            '            oSheet3.Range("B" & Trim(Str(intReg))).Value = row1.Item("tdoc")
            '            oSheet3.Range("C" & Trim(Str(intReg))).Value = row1.Item("nid")
            '            oSheet3.Range("D" & Trim(Str(intReg))).Value = row1.Item("dv")
            '            oSheet3.Range("E" & Trim(Str(intReg))).Value = row1.Item("apl1")
            '            oSheet3.Range("F" & Trim(Str(intReg))).Value = row1.Item("apl2")
            '            oSheet3.Range("G" & Trim(Str(intReg))).Value = row1.Item("nom1")
            '            oSheet3.Range("H" & Trim(Str(intReg))).Value = row1.Item("nom2")
            '            oSheet3.Range("I" & Trim(Str(intReg))).Value = row1.Item("raz")
            '            oSheet3.Range("J" & Trim(Str(intReg))).Value = row1.Item("dir")
            '            oSheet3.Range("K" & Trim(Str(intReg))).Value = row1.Item("dpto")
            '            oSheet3.Range("L" & Trim(Str(intReg))).Value = row1.Item("mun")
            '            oSheet3.Range("M" & Trim(Str(intReg))).Value = row1.Item("sal")
            '            oSheet3.Range("N" & Trim(Str(intReg))).Value = row1.Item("tdocm")
            '            oSheet3.Range("O" & Trim(Str(intReg))).Value = row1.Item("nitm")
            '            oSheet3.Range("P" & Trim(Str(intReg))).Value = row1.Item("dvm")
            '            oSheet3.Range("Q" & Trim(Str(intReg))).Value = row1.Item("apl1m")
            '            oSheet3.Range("R" & Trim(Str(intReg))).Value = row1.Item("apl2m")
            '            oSheet3.Range("S" & Trim(Str(intReg))).Value = row1.Item("nom1m")
            '            oSheet3.Range("T" & Trim(Str(intReg))).Value = row1.Item("nom2m")
            '            oSheet3.Range("U" & Trim(Str(intReg))).Value = row1.Item("razm")

            '        End If

            '        intReg += 1

            '    Next

            '    oBook.SaveAs(Me.Archivo)

            '    oSheet = Nothing
            '    oSheet2 = Nothing
            '    oSheet3 = Nothing
            '    oBook = Nothing
            '    oExcel.Quit()
            '    oExcel = Nothing

            '    Return True

            'Catch ex As Exception
            '    MsgBox(ex.Message)
            'End Try



            '''''''''''''''''''''''''''''''  fin nuevo


            Try

                Dim oExcel As Excel.Application
                Dim OldCultureInfo As System.Globalization.CultureInfo = _
                        System.Threading.Thread.CurrentThread.CurrentCulture

                Dim objLibroExcel As Excel.Workbook

                '' Creamos un objeto WorkSheet
                Dim objHojaExcel As Excel.Worksheet
                Dim objHojaExcel1 As Excel.Worksheet
                Dim objHojaExcel2 As Excel.Worksheet

                oExcel = New Excel.Application

                System.Threading.Thread.CurrentThread.CurrentCulture = _
                            New System.Globalization.CultureInfo("en-US")

                objLibroExcel = oExcel.Workbooks.Add()
                objHojaExcel = objLibroExcel.Worksheets(1)
                objHojaExcel.Visible = Excel.XlSheetVisibility.xlSheetVisible

                objHojaExcel.Activate()

                objHojaExcel.Range("A" & Trim(Str(1))).Value = dsResultado.Tables(0).Rows(0).Item("Ano")
                objHojaExcel.Range("B" & Trim(Str(1))).Value = dsResultado.Tables(0).Rows(0).Item("CodCpt")
                objHojaExcel.Range("C" & Trim(Str(1))).Value = dsResultado.Tables(0).Rows(0).Item("Formato")
                objHojaExcel.Range("D" & Trim(Str(1))).Value = dsResultado.Tables(0).Rows(0).Item("Version")
                objHojaExcel.Range("E" & Trim(Str(1))).Value = dsResultado.Tables(0).Rows(0).Item("NumEnvio")
                objHojaExcel.Range("F" & Trim(Str(1))).Value = dsResultado.Tables(0).Rows(0).Item("FecEnvio")
                objHojaExcel.Range("G" & Trim(Str(1))).Value = dsResultado.Tables(0).Rows(0).Item("FecInicial")
                objHojaExcel.Range("H" & Trim(Str(1))).Value = dsResultado.Tables(0).Rows(0).Item("FecFinal")
                objHojaExcel.Range("I" & Trim(Str(1))).Value = dsResultado.Tables(0).Rows(0).Item("ValorTotal")
                objHojaExcel.Range("J" & Trim(Str(1))).Value = dsResultado.Tables(0).Rows(0).Item("CantReg")

                'objLibroExcel = oExcel.Workbooks.Add()
                objHojaExcel1 = objLibroExcel.Worksheets(2)
                objHojaExcel1.Activate()

                Dim intReg As Integer
                intReg = 1
                Dim row As DataRow
                For Each row In dsResultado.Tables(1).Rows


                    If intFormato = 1002 Then

                        objHojaExcel1.Range("A" & Trim(Str(intReg))).Value = row.Item("cpt")
                        objHojaExcel1.Range("B" & Trim(Str(intReg))).Value = row.Item("tdoc")
                        objHojaExcel1.Range("C" & Trim(Str(intReg))).Value = row.Item("nid")
                        objHojaExcel1.Range("D" & Trim(Str(intReg))).Value = row.Item("dv")
                        objHojaExcel1.Range("E" & Trim(Str(intReg))).Value = row.Item("apl1")
                        objHojaExcel1.Range("F" & Trim(Str(intReg))).Value = row.Item("apl2")
                        objHojaExcel1.Range("G" & Trim(Str(intReg))).Value = row.Item("nom1")
                        objHojaExcel1.Range("H" & Trim(Str(intReg))).Value = row.Item("nom2")
                        objHojaExcel1.Range("I" & Trim(Str(intReg))).Value = row.Item("raz")
                        objHojaExcel1.Range("J" & Trim(Str(intReg))).Value = row.Item("dir")
                        objHojaExcel1.Range("K" & Trim(Str(intReg))).Value = row.Item("dpto")
                        objHojaExcel1.Range("L" & Trim(Str(intReg))).Value = row.Item("mun")
                        objHojaExcel1.Range("M" & Trim(Str(intReg))).Value = row.Item("vabo")
                        objHojaExcel1.Range("N" & Trim(Str(intReg))).Value = row.Item("vret")


                    ElseIf intFormato = 1017 Then

                        objHojaExcel1.Range("A" & Trim(Str(intReg))).Value = row.Item("cpt")
                        objHojaExcel1.Range("B" & Trim(Str(intReg))).Value = row.Item("tdoc")
                        objHojaExcel1.Range("C" & Trim(Str(intReg))).Value = row.Item("nid")
                        objHojaExcel1.Range("D" & Trim(Str(intReg))).Value = row.Item("dv")
                        objHojaExcel1.Range("E" & Trim(Str(intReg))).Value = row.Item("apl1")
                        objHojaExcel1.Range("F" & Trim(Str(intReg))).Value = row.Item("apl2")
                        objHojaExcel1.Range("G" & Trim(Str(intReg))).Value = row.Item("nom1")
                        objHojaExcel1.Range("H" & Trim(Str(intReg))).Value = row.Item("nom2")
                        objHojaExcel1.Range("I" & Trim(Str(intReg))).Value = row.Item("raz")
                        objHojaExcel1.Range("J" & Trim(Str(intReg))).Value = row.Item("ing")
                        objHojaExcel1.Range("K" & Trim(Str(intReg))).Value = row.Item("des")
                        objHojaExcel1.Range("L" & Trim(Str(intReg))).Value = row.Item("tdocm")
                        objHojaExcel1.Range("M" & Trim(Str(intReg))).Value = row.Item("nitm")
                        objHojaExcel1.Range("N" & Trim(Str(intReg))).Value = row.Item("dvm")
                        objHojaExcel1.Range("O" & Trim(Str(intReg))).Value = row.Item("apl1m")
                        objHojaExcel1.Range("P" & Trim(Str(intReg))).Value = row.Item("apl2m")
                        objHojaExcel1.Range("Q" & Trim(Str(intReg))).Value = row.Item("nom1m")
                        objHojaExcel1.Range("R" & Trim(Str(intReg))).Value = row.Item("nom2m")
                        objHojaExcel1.Range("S" & Trim(Str(intReg))).Value = row.Item("razm")

                    ElseIf intFormato = 1055 Then

                        objHojaExcel1.Range("A" & Trim(Str(intReg))).Value = row.Item("tdoc")
                        objHojaExcel1.Range("B" & Trim(Str(intReg))).Value = row.Item("nid")
                        objHojaExcel1.Range("C" & Trim(Str(intReg))).Value = row.Item("dv")
                        objHojaExcel1.Range("D" & Trim(Str(intReg))).Value = row.Item("apl1")
                        objHojaExcel1.Range("E" & Trim(Str(intReg))).Value = row.Item("apl2")
                        objHojaExcel1.Range("F" & Trim(Str(intReg))).Value = row.Item("nom1")
                        objHojaExcel1.Range("G" & Trim(Str(intReg))).Value = row.Item("nom2")
                        objHojaExcel1.Range("H" & Trim(Str(intReg))).Value = row.Item("raz")
                        objHojaExcel1.Range("I" & Trim(Str(intReg))).Value = row.Item("val")
                        objHojaExcel1.Range("J" & Trim(Str(intReg))).Value = row.Item("tdocm")
                        objHojaExcel1.Range("K" & Trim(Str(intReg))).Value = row.Item("nitm")
                        objHojaExcel1.Range("L" & Trim(Str(intReg))).Value = row.Item("dvm")
                        objHojaExcel1.Range("M" & Trim(Str(intReg))).Value = row.Item("apl1m")
                        objHojaExcel1.Range("N" & Trim(Str(intReg))).Value = row.Item("apl2m")
                        objHojaExcel1.Range("O" & Trim(Str(intReg))).Value = row.Item("nom1m")
                        objHojaExcel1.Range("P" & Trim(Str(intReg))).Value = row.Item("nom2m")
                        objHojaExcel1.Range("Q" & Trim(Str(intReg))).Value = row.Item("razm")

                    ElseIf intFormato = 1018 Then

                        objHojaExcel1.Range("A" & Trim(Str(intReg))).Value = row.Item("cpt")
                        objHojaExcel1.Range("B" & Trim(Str(intReg))).Value = row.Item("tdoc")
                        objHojaExcel1.Range("C" & Trim(Str(intReg))).Value = row.Item("nid")
                        objHojaExcel1.Range("D" & Trim(Str(intReg))).Value = row.Item("dv")
                        objHojaExcel1.Range("E" & Trim(Str(intReg))).Value = row.Item("apl1")
                        objHojaExcel1.Range("F" & Trim(Str(intReg))).Value = row.Item("apl2")
                        objHojaExcel1.Range("G" & Trim(Str(intReg))).Value = row.Item("nom1")
                        objHojaExcel1.Range("H" & Trim(Str(intReg))).Value = row.Item("nom2")
                        objHojaExcel1.Range("I" & Trim(Str(intReg))).Value = row.Item("raz")
                        objHojaExcel1.Range("J" & Trim(Str(intReg))).Value = row.Item("dir")
                        objHojaExcel1.Range("K" & Trim(Str(intReg))).Value = row.Item("dpto")
                        objHojaExcel1.Range("L" & Trim(Str(intReg))).Value = row.Item("mun")
                        objHojaExcel1.Range("M" & Trim(Str(intReg))).Value = row.Item("sal")
                        objHojaExcel1.Range("N" & Trim(Str(intReg))).Value = row.Item("tdocm")
                        objHojaExcel1.Range("O" & Trim(Str(intReg))).Value = row.Item("nitm")
                        objHojaExcel1.Range("P" & Trim(Str(intReg))).Value = row.Item("dvm")
                        objHojaExcel1.Range("Q" & Trim(Str(intReg))).Value = row.Item("apl1m")
                        objHojaExcel1.Range("R" & Trim(Str(intReg))).Value = row.Item("apl2m")
                        objHojaExcel1.Range("S" & Trim(Str(intReg))).Value = row.Item("nom1m")
                        objHojaExcel1.Range("T" & Trim(Str(intReg))).Value = row.Item("nom2m")
                        objHojaExcel1.Range("U" & Trim(Str(intReg))).Value = row.Item("razm")

                    End If

                    intReg += 1
                Next

                objHojaExcel2 = objLibroExcel.Worksheets(3)
                objHojaExcel.Activate()

                intReg = 1
                Dim row1 As DataRow
                For Each row1 In dsResultado.Tables(2).Rows

                    If intFormato = 1002 Then

                        objHojaExcel2.Range("A" & Trim(Str(intReg))).Value = row1.Item("cpt")
                        objHojaExcel2.Range("B" & Trim(Str(intReg))).Value = row1.Item("tdoc")
                        objHojaExcel2.Range("C" & Trim(Str(intReg))).Value = row1.Item("nid")
                        objHojaExcel2.Range("D" & Trim(Str(intReg))).Value = row1.Item("dv")
                        objHojaExcel2.Range("E" & Trim(Str(intReg))).Value = row1.Item("apl1")
                        objHojaExcel2.Range("F" & Trim(Str(intReg))).Value = row1.Item("apl2")
                        objHojaExcel2.Range("G" & Trim(Str(intReg))).Value = row1.Item("nom1")
                        objHojaExcel2.Range("H" & Trim(Str(intReg))).Value = row1.Item("nom2")
                        objHojaExcel2.Range("I" & Trim(Str(intReg))).Value = row1.Item("raz")
                        objHojaExcel2.Range("J" & Trim(Str(intReg))).Value = row1.Item("dir")
                        objHojaExcel2.Range("K" & Trim(Str(intReg))).Value = row1.Item("dpto")
                        objHojaExcel2.Range("L" & Trim(Str(intReg))).Value = row1.Item("mun")
                        objHojaExcel2.Range("M" & Trim(Str(intReg))).Value = row1.Item("vabo")
                        objHojaExcel2.Range("N" & Trim(Str(intReg))).Value = row1.Item("vret")

                    ElseIf intFormato = 1017 Then

                        objHojaExcel2.Range("A" & Trim(Str(intReg))).Value = row1.Item("cpt")
                        objHojaExcel2.Range("B" & Trim(Str(intReg))).Value = row1.Item("tdoc")
                        objHojaExcel2.Range("C" & Trim(Str(intReg))).Value = row1.Item("nid")
                        objHojaExcel2.Range("D" & Trim(Str(intReg))).Value = row1.Item("dv")
                        objHojaExcel2.Range("E" & Trim(Str(intReg))).Value = row1.Item("apl1")
                        objHojaExcel2.Range("F" & Trim(Str(intReg))).Value = row1.Item("apl2")
                        objHojaExcel2.Range("G" & Trim(Str(intReg))).Value = row1.Item("nom1")
                        objHojaExcel2.Range("H" & Trim(Str(intReg))).Value = row1.Item("nom2")
                        objHojaExcel2.Range("I" & Trim(Str(intReg))).Value = row1.Item("raz")
                        objHojaExcel2.Range("J" & Trim(Str(intReg))).Value = row1.Item("ing")
                        objHojaExcel2.Range("K" & Trim(Str(intReg))).Value = row1.Item("des")
                        objHojaExcel2.Range("L" & Trim(Str(intReg))).Value = row1.Item("tdocm")
                        objHojaExcel2.Range("M" & Trim(Str(intReg))).Value = row1.Item("nitm")
                        objHojaExcel2.Range("N" & Trim(Str(intReg))).Value = row1.Item("dvm")
                        objHojaExcel2.Range("O" & Trim(Str(intReg))).Value = row1.Item("apl1m")
                        objHojaExcel2.Range("P" & Trim(Str(intReg))).Value = row1.Item("apl2m")
                        objHojaExcel2.Range("Q" & Trim(Str(intReg))).Value = row1.Item("nom1m")
                        objHojaExcel2.Range("R" & Trim(Str(intReg))).Value = row1.Item("nom2m")
                        objHojaExcel2.Range("S" & Trim(Str(intReg))).Value = row1.Item("razm")

                    ElseIf intFormato = 1055 Then

                        objHojaExcel2.Range("A" & Trim(Str(intReg))).Value = row1.Item("tdoc")
                        objHojaExcel2.Range("B" & Trim(Str(intReg))).Value = row1.Item("nid")
                        objHojaExcel2.Range("C" & Trim(Str(intReg))).Value = row1.Item("dv")
                        objHojaExcel2.Range("D" & Trim(Str(intReg))).Value = row1.Item("apl1")
                        objHojaExcel2.Range("E" & Trim(Str(intReg))).Value = row1.Item("apl2")
                        objHojaExcel2.Range("F" & Trim(Str(intReg))).Value = row1.Item("nom1")
                        objHojaExcel2.Range("G" & Trim(Str(intReg))).Value = row1.Item("nom2")
                        objHojaExcel2.Range("H" & Trim(Str(intReg))).Value = row1.Item("raz")
                        objHojaExcel2.Range("I" & Trim(Str(intReg))).Value = row1.Item("val")
                        objHojaExcel2.Range("J" & Trim(Str(intReg))).Value = row1.Item("tdocm")
                        objHojaExcel2.Range("K" & Trim(Str(intReg))).Value = row1.Item("nitm")
                        objHojaExcel2.Range("L" & Trim(Str(intReg))).Value = row1.Item("dvm")
                        objHojaExcel2.Range("M" & Trim(Str(intReg))).Value = row1.Item("apl1m")
                        objHojaExcel2.Range("N" & Trim(Str(intReg))).Value = row1.Item("apl2m")
                        objHojaExcel2.Range("O" & Trim(Str(intReg))).Value = row1.Item("nom1m")
                        objHojaExcel2.Range("P" & Trim(Str(intReg))).Value = row1.Item("nom2m")
                        objHojaExcel2.Range("Q" & Trim(Str(intReg))).Value = row1.Item("razm")


                    ElseIf intFormato = 1018 Then

                        objHojaExcel2.Range("A" & Trim(Str(intReg))).Value = row1.Item("cpt")
                        objHojaExcel2.Range("B" & Trim(Str(intReg))).Value = row1.Item("tdoc")
                        objHojaExcel2.Range("C" & Trim(Str(intReg))).Value = row1.Item("nid")
                        objHojaExcel2.Range("D" & Trim(Str(intReg))).Value = row1.Item("dv")
                        objHojaExcel2.Range("E" & Trim(Str(intReg))).Value = row1.Item("apl1")
                        objHojaExcel2.Range("F" & Trim(Str(intReg))).Value = row1.Item("apl2")
                        objHojaExcel2.Range("G" & Trim(Str(intReg))).Value = row1.Item("nom1")
                        objHojaExcel2.Range("H" & Trim(Str(intReg))).Value = row1.Item("nom2")
                        objHojaExcel2.Range("I" & Trim(Str(intReg))).Value = row1.Item("raz")
                        objHojaExcel2.Range("J" & Trim(Str(intReg))).Value = row1.Item("dir")
                        objHojaExcel2.Range("K" & Trim(Str(intReg))).Value = row1.Item("dpto")
                        objHojaExcel2.Range("L" & Trim(Str(intReg))).Value = row1.Item("mun")
                        objHojaExcel2.Range("M" & Trim(Str(intReg))).Value = row1.Item("sal")
                        objHojaExcel2.Range("N" & Trim(Str(intReg))).Value = row1.Item("tdocm")
                        objHojaExcel2.Range("O" & Trim(Str(intReg))).Value = row1.Item("nitm")
                        objHojaExcel2.Range("P" & Trim(Str(intReg))).Value = row1.Item("dvm")
                        objHojaExcel2.Range("Q" & Trim(Str(intReg))).Value = row1.Item("apl1m")
                        objHojaExcel2.Range("R" & Trim(Str(intReg))).Value = row1.Item("apl2m")
                        objHojaExcel2.Range("S" & Trim(Str(intReg))).Value = row1.Item("nom1m")
                        objHojaExcel2.Range("T" & Trim(Str(intReg))).Value = row1.Item("nom2m")
                        objHojaExcel2.Range("U" & Trim(Str(intReg))).Value = row1.Item("razm")

                    End If

                    intReg += 1
                Next

                objLibroExcel.SaveAs(Me.Archivo)

                objHojaExcel = Nothing
                objHojaExcel1 = Nothing
                objHojaExcel2 = Nothing

                oExcel.Quit()
                oExcel = Nothing
                GC.Collect()

                MsgBox("Proceso terminado")
            Catch ex As Exception
                MsgBox(ex.Message)
            End Try

        Else

            Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
                " " + objDatabase.ErrorDescription)

        End If

        objDatabase = Nothing

    End Function


    Public Function ListDian() As DataSet

        Dim objDatabase As New DataBaseCompV2.clsDbOperation

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
        objDatabase.SPName = "sp_ListAnexoDian"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        objParameters = New Collection
        AddParameter("@intCompany", DbType.Int32, Me.intCompany, ParameterDirection.Input)

        If objDatabase.ExecuteSP(objParameters) Then

            Return objDatabase.Dataset

        Else

            Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
                " " + objDatabase.ErrorDescription)

        End If

        objDatabase = Nothing

    End Function

    Public Function LoadDianAccount() As DataSet

        Dim objDatabase As New DataBaseCompV2.clsDbOperation

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
        objDatabase.SPName = "sp_LoadDianAccount"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        objParameters = New Collection
        AddParameter("@intCodDianID", DbType.Int32, Me.intCodDianID, ParameterDirection.Input)

        If objDatabase.ExecuteSP(objParameters) Then

            Return objDatabase.Dataset

        Else

            Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
                " " + objDatabase.ErrorDescription)

        End If

        objDatabase = Nothing

    End Function

    Public Function Savedian()

        Dim objDatabase As New DataBaseCompV2.clsDbOperation

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
        objParameters = New Collection

        If Me.CodDianID = 0 Then
            objDatabase.SPName = "sp_DianSave"
            AddParameter("@intId", DbType.Int32, Me.CodDianID, ParameterDirection.InputOutput)
        Else
            objDatabase.SPName = "sp_DianUpdate"
            AddParameter("@intId", DbType.Int32, Me.CodDianID, ParameterDirection.Input)
        End If

        AddParameter("@intCompany", DbType.Int32, Me.intCompany, ParameterDirection.Input)
        AddParameter("@Nombre", DbType.String, Me.Nombre, ParameterDirection.Input)
        AddParameter("@Ano", DbType.Int32, Me.Ano, ParameterDirection.Input)
        AddParameter("@CodCpt", DbType.Int32, Me.CodCpt, ParameterDirection.Input)
        AddParameter("@Formato", DbType.Int32, Me.Formato, ParameterDirection.Input)
        AddParameter("@Version", DbType.Int32, Me.Version, ParameterDirection.Input)
        AddParameter("@Envio", DbType.Int32, Me.Envio, ParameterDirection.Input)
        AddParameter("@dEnvio", DbType.DateTime, Me.dEnvio, ParameterDirection.Input)
        AddParameter("@dInicio", DbType.DateTime, Me.dInicio, ParameterDirection.Input)
        AddParameter("@dFinal", DbType.DateTime, Me.dFinal, ParameterDirection.Input)
        AddParameter("@MaxRegistro", DbType.Int32, Me.MaxRegistro, ParameterDirection.Input)
        AddParameter("@Archivo", DbType.String, Me.Archivo, ParameterDirection.Input)

        If objDatabase.ExecuteSP(objParameters) Then

            If Me.CodDianID = 0 Then

                Me.CodDianID = objParameters.Item(1).Value



            End If

        Else

            Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
                " " + objDatabase.ErrorDescription)

        End If

        objDatabase = Nothing

    End Function

    Public Function SavedianItem()

        Dim objDatabase As New DataBaseCompV2.clsDbOperation

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
        objParameters = New Collection

        objDatabase.SPName = "sp_DianSaveItem"
        AddParameter("@Id", DbType.Int32, 0, ParameterDirection.InputOutput)
        AddParameter("@AnexoId", DbType.Int32, Me.CodDianID, ParameterDirection.Input)
        AddParameter("@NombreParagrafo", DbType.String, Me.NombreParagrafo, ParameterDirection.Input)
        AddParameter("@ValorMinimo", DbType.Decimal, Me.ValorMinimo, ParameterDirection.Input)
        AddParameter("@NitMenores", DbType.String, Me.NITMenores, ParameterDirection.Input)
        AddParameter("@RazonSocialMenores", DbType.String, Me.RazonSocialMenores, ParameterDirection.Input)
        AddParameter("@Documento", DbType.String, Me.Documento, ParameterDirection.Input)
        AddParameter("@Cuenta1", DbType.Int32, Me.Cuenta1, ParameterDirection.Input)
        AddParameter("@Cuenta2", DbType.Int32, Me.Cuenta2, ParameterDirection.Input)
        AddParameter("@TipoValor", DbType.Int32, Me.TipoValor, ParameterDirection.Input)

        If objDatabase.ExecuteSP(objParameters) Then

            Me.Id = objParameters.Item(1).Value

        Else

            Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
                " " + objDatabase.ErrorDescription)

        End If

        objDatabase = Nothing

    End Function

    Public Function DeleteDian()

        Dim objDatabase As New DataBaseCompV2.clsDbOperation

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
        objDatabase.SPName = "sp_DianDelete"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
        objParameters = New Collection
        AddParameter("@intId", DbType.Int32, Me.intCodDianID, ParameterDirection.Input)

        If objDatabase.ExecuteSP(objParameters) Then



        Else

            Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
                " " + objDatabase.ErrorDescription)

        End If

        objDatabase = Nothing


    End Function

    Public Function DeleteItem()

        Dim objDatabase As New DataBaseCompV2.clsDbOperation

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
        objDatabase.SPName = "sp_DianItemDelete"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
        objParameters = New Collection
        AddParameter("@intId", DbType.Int32, Me.Id, ParameterDirection.Input)

        If objDatabase.ExecuteSP(objParameters) Then



        Else

            Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
                " " + objDatabase.ErrorDescription)

        End If

        objDatabase = Nothing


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
