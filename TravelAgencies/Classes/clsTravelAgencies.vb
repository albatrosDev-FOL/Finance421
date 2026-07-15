'Author:         ELKIN RODRIGUEZ M
'Creation Date:  11/02/2004
'Purpose:        Travel Agencies table
'Modified By:    
'Update Date:  


Public Class clsTravelAgencies

#Region "Variables"
  Private mintID As Integer
    Private mstrName As String
    Private mstrContact As String
    Private mstrAddress As String
  Private mstrPhone As String
  Private mstrMobile As String
  Private mstrEmail As String
  Private mstrPOBox As String
  Private mstrWebPage As String
  Private mintGroupID As Integer
  Private mintTaxPayerID As Integer

  Private mstrUdlFileName As String
  Private objParameters As Collection

    Public Sub New()

    End Sub
#End Region

#Region "Properties"
    Public Property ID() As Integer
        Get
            Return mintID
        End Get
        Set(ByVal Value As Integer)
            mintID = Value
        End Set
    End Property

    Public Property Name() As String
    Get
      Return mstrName
    End Get
    Set(ByVal Value As String)
      mstrName = Value
    End Set
  End Property

  Public Property Address() As String
    Get
      Return mstrAddress
    End Get
    Set(ByVal Value As String)
      mstrAddress = Value
    End Set
  End Property

  Public Property Phone() As String
    Get
      Return mstrPhone
    End Get
    Set(ByVal Value As String)
      mstrPhone = Value
    End Set
  End Property

  Public Property Mobile() As String
    Get
      Return mstrMobile
    End Get
    Set(ByVal Value As String)
      mstrMobile = Value
    End Set
  End Property

  Public Property Email() As String
    Get
      Return mstrEmail
    End Get
    Set(ByVal Value As String)
      mstrEmail = Value
    End Set
  End Property

  Public Property POBox() As String
    Get
      Return mstrPOBox
    End Get
    Set(ByVal Value As String)
      mstrPOBox = Value
    End Set
  End Property

  Public Property WebPage() As String
    Get
      Return mstrWebPage
    End Get
    Set(ByVal Value As String)
      mstrWebPage = Value
    End Set
  End Property

  Public Property GroupID() As Integer
    Get
      Return mintGroupID
    End Get
    Set(ByVal Value As Integer)
      mintGroupID = Value
    End Set
  End Property

  Public Property TaxPayerID() As Integer
    Get
      Return mintTaxPayerID
    End Get
    Set(ByVal Value As Integer)
      mintTaxPayerID = Value
    End Set
  End Property

  Public Property UdlFileName() As String
    Get
      Return mstrUdlFileName
    End Get
    Set(ByVal Value As String)
      mstrUdlFileName = Value
    End Set
  End Property

    Public Property ApA As String
    Public Property Fax As String
    Public Property Iatacode As String
    Public Property OID As String
    Public Property City As String
    Public Property CostCenter As Integer
    Public Property NameCom As String
    Public Property TypeStab As Integer
    Public Property NoMat As String
    Public Property Zone As String
    Public Property Travelidother As Integer
    Public Property Checkcustom As Boolean
    Public Property Checksupp As Boolean
    Public Property Checkemployee As Boolean

    Public Property ContactName As String
        Get
            Return mstrContact
        End Get
        Set(value As String)
            mstrContact = value
        End Set
    End Property
#End Region


#Region "Methods"
    Public Function List() As DataSet
    Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

    If Me.UdlFileName = "" Then
      Throw New System.Exception("Falta establecer la propiedad UdlFileName")
    End If

    objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

    objParameters = New Collection

    AddParameter("@intGroupTravelAgenciesID", DbType.Int32, mintGroupID, ParameterDirection.Input)
    AddParameter("@strName", DbType.String, mstrName, ParameterDirection.Input)

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
    objDatabase.SPName = "sp_ListAgencies"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

    If objDatabase.ExecuteSP(objParameters) Then
      Return objDatabase.Dataset

    Else
      Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
    End If
  End Function

  Public Function Load() As Boolean
    Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
    Dim dsAgencies As DataSet
    Dim objRow As DataRow

    If Me.UdlFileName = "" Then
      Throw New System.Exception("Falta establecer la propiedad UdlFileName")
      Return False
    End If

    objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

    objParameters = New Collection

    AddParameter("@intID", DbType.Int32, mintID, ParameterDirection.Input)

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
    objDatabase.SPName = "sp_LoadAgencies"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

    If objDatabase.ExecuteSP(objParameters) Then
      dsAgencies = objDatabase.Dataset

    Else
      Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
      Return False
    End If

    If Not IsNothing(dsAgencies) Then
      If dsAgencies.Tables(0).Rows.Count <> 0 Then
        objRow = dsAgencies.Tables(0).Rows.Item(0)

        Me.ID = objRow.Item("AgencyID")
        Me.Name = objRow.Item("Name")
        Me.Address = objRow.Item("Address")
        Me.Phone = objRow.Item("Phone")
        Me.Mobile = objRow.Item("Mobile")
        Me.Email = objRow.Item("Email")
        Me.POBox = objRow.Item("POBox")
        Me.WebPage = objRow.Item("WebPage")
        Me.GroupID = objRow.Item("GroupTravelAgenciesID")
        Me.TaxPayerID = objRow.Item("TaxPayerTypeID")


        Return True
      Else
        Throw New System.Exception("No existe esa Agencia")
        Return False
      End If
    Else
      Return False
    End If
  End Function

  Public Function GetGroupTtravelAgenciesID() As Boolean
    Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
    Dim dsAgencies As DataSet
    Dim objRow As DataRow

    If Me.UdlFileName = "" Then
      Throw New System.Exception("Falta establecer la propiedad UdlFileName")
      Return False
    End If

    objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

    objParameters = New Collection

    AddParameter("@intTravelAgencyID", DbType.Int32, mintID, ParameterDirection.Input)

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
    objDatabase.SPName = "sp_GetGroupTravelAgenciesID"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

    If objDatabase.ExecuteSP(objParameters) Then
      dsAgencies = objDatabase.Dataset

    Else
      Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
      Return False
    End If

    If Not IsNothing(dsAgencies) Then
      If dsAgencies.Tables(0).Rows.Count <> 0 Then
        objRow = dsAgencies.Tables(0).Rows.Item(0)

        Me.GroupID = objRow.Item("GroupID")

        Return True
      Else
        Throw New System.Exception("No existe esa Agencia")
        Return False
      End If
    Else
      Return False
    End If
  End Function

    Public Function Save(user As String) As Boolean
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim objAuditoria As LogAuditoria.clsLog
        Dim sqlparam As SqlClient.SqlParameter
        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@id", DbType.Int32, Me.ID, ParameterDirection.InputOutput)
        AddParameter("@name", DbType.String, Name, ParameterDirection.Input)
        AddParameter("@phone", DbType.String, Phone, ParameterDirection.Input)
        AddParameter("@mobile", DbType.String, Mobile, ParameterDirection.Input)
        AddParameter("@mail", DbType.String, Email, ParameterDirection.Input)
        AddParameter("@apartadoAereo", DbType.String, POBox, ParameterDirection.Input)
        AddParameter("@webp", DbType.String, WebPage, ParameterDirection.Input)
        AddParameter("@fax", DbType.String, Fax, ParameterDirection.Input)
        AddParameter("@iatac", DbType.String, Iatacode, ParameterDirection.Input)
        AddParameter("@oid", DbType.String, OID, ParameterDirection.Input)
        AddParameter("@cityiatacode", DbType.String, City, ParameterDirection.Input)
        AddParameter("@costcenter", DbType.Int32, CostCenter, ParameterDirection.Input)
        AddParameter("@namecom", DbType.String, NameCom, ParameterDirection.Input)
        AddParameter("@typecom", DbType.Int32, TypeStab, ParameterDirection.Input)
        AddParameter("@nummat", DbType.String, NoMat, ParameterDirection.Input)
        AddParameter("@address", DbType.String, Address, ParameterDirection.Input)
        AddParameter("@zone", DbType.String, Zone, ParameterDirection.Input)
        AddParameter("@travelidother", DbType.Int32, Travelidother, ParameterDirection.Input)
        AddParameter("@checkcustom", DbType.Boolean, Checkcustom, ParameterDirection.Input)
        AddParameter("@checksupp", DbType.Boolean, Checksupp, ParameterDirection.Input)
        AddParameter("@checkEmplo", DbType.Boolean, Checkemployee, ParameterDirection.Input)
        AddParameter("@namecontact", DbType.String, ContactName, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "FE_SaveTravelAgency"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
        If objDatabase.OpenCx_Tx() Then
            objDatabase.BeginTrans()
            Try
                If objDatabase.ExecuteSP_Tx(objParameters, True) = False Then
                    Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
                    Return False

                Else
                    objAuditoria = New LogAuditoria.clsLog


                    If Me.ID > 0 Then
                        saveLog(855, user, ID.ToString)
                    Else
                        sqlparam = objParameters.Item(1)
                        saveLog(856, user, sqlparam.Value.ToString)
                    End If


                    objDatabase.CommmitTrans()
                    Return True
                End If
            Catch ex As Exception
                objDatabase.RollBackTrans()

                Throw New System.Exception("No se pudo guardar la Sucursal" + ex.Message)
                Return False
            Finally
                objDatabase.CloseCx_Tx()
                objDatabase = Nothing
            End Try
        End If


    End Function
    Private Sub saveLog(ByVal typec As Integer, ByVal user As String, ByVal docnum As String)
        Dim objAuditoria As LogAuditoria.clsLog
        objAuditoria = New LogAuditoria.clsLog
        objAuditoria.UdlFileName = mstrUdlFileName
        objAuditoria.DocumentValue = docnum
        objAuditoria.TypeCode = typec
        objAuditoria.User = user
        objAuditoria.Save()
        objAuditoria = Nothing
    End Sub
    Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
        Dim oParam = New SqlClient.SqlParameter

        oParam.ParameterName = Name

        oParam.DbType = Type

        oParam.Value = Value

        oParam.Direction = Direction

        objParameters.Add(oParam)
    End Function

    Public Function HaveContactInfo() As Boolean
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim ds_contact As New DataSet()
        Dim param As SqlClient.SqlParameter
        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@idtravel", DbType.Int32, mintID, ParameterDirection.Input)
        AddParameter("@response", DbType.Int32, 0, ParameterDirection.InputOutput)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "FE_ValidateContactInfo"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            ds_contact = objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            Return False
        End If
        param = objParameters.Item(2)
        If param.Value.ToString().Equals("1") Then
            Return True
        Else
            Return False
        End If

    End Function

    Public Function LoadByid() As Boolean
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dsAgencies As DataSet
        Dim objRow As DataRow

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@idtravel", DbType.Int32, mintID, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "FE_LoadInfoTravel"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            dsAgencies = objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            Return False
        End If

        If Not IsNothing(dsAgencies) Then
            If dsAgencies.Tables(0).Rows.Count > 0 Then
                objRow = dsAgencies.Tables(0).Rows.Item(0)

                If (Not IsDBNull(objRow.Item("Name"))) Then
                    Me.Name = objRow.Item("Name").ToString
                End If
                If (Not IsDBNull(objRow.Item("ContactName"))) Then
                    Me.ContactName = objRow.Item("ContactName").ToString
                End If
                If (Not IsDBNull(objRow.Item("Address"))) Then
                    Me.Address = objRow.Item("Address").ToString
                End If
                If (Not IsDBNull(objRow.Item("Phone"))) Then
                    Me.Phone = objRow.Item("Phone").ToString
                End If
                If (Not IsDBNull(objRow.Item("Mobile"))) Then
                    Me.Mobile = objRow.Item("Mobile").ToString
                End If
                If (Not IsDBNull(objRow.Item("Email"))) Then
                    Me.Email = objRow.Item("Email").ToString
                End If
                If (Not IsDBNull(objRow.Item("WebPage"))) Then
                    Me.WebPage = objRow.Item("WebPage").ToString
                End If
                If (Not IsDBNull(objRow.Item("Fax"))) Then
                    Me.Fax = objRow.Item("Fax").ToString
                End If
                If (Not IsDBNull(objRow.Item("CityIataCode"))) Then
                    Me.City = objRow.Item("CityIataCode").ToString
                End If
                If (Not IsDBNull(objRow.Item("IataCode"))) Then
                    Me.Iatacode = objRow.Item("IataCode").ToString
                End If
                If (Not IsDBNull(objRow.Item("AmadeusOfficeID"))) Then
                    Me.OID = objRow.Item("AmadeusOfficeID").ToString
                End If
                If (Not IsDBNull(objRow.Item("CostCenter"))) Then
                    Me.CostCenter = objRow.Item("CostCenter").ToString
                End If
                If (Not IsDBNull(objRow.Item("ApartadoAereo"))) Then
                    Me.ApA = objRow.Item("ApartadoAereo").ToString
                End If
                If (Not IsDBNull(objRow.Item("ComName"))) Then
                    Me.NameCom = objRow.Item("ComName").ToString
                End If
                If (Not IsDBNull(objRow.Item("ComNumMat"))) Then
                    Me.NoMat = objRow.Item("ComNumMat").ToString
                End If
                If (Not IsDBNull(objRow.Item("ComType"))) Then
                    Me.TypeStab = Integer.Parse(objRow.Item("ComType").ToString)
                End If
                If (Not IsDBNull(objRow.Item("ComZone"))) Then
                    Me.Zone = objRow.Item("ComZone").ToString
                End If



                Return True
            Else
                Throw New System.Exception("No existe esa Agencia")
                Return False
            End If
        Else
            Return False
        End If
    End Function
#End Region
End Class


