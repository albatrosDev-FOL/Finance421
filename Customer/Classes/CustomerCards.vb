Imports DB_Component_V2

'Author:          Ing. Daniel Torres
'Creation Date:   02/03/2004
'Purpose:         Clases que guarda toda la información de las Tarjetas del cliente
'Modified By:    
'Update Date: 

Public Class clsCards
#Region "Variables"
    Private mintID As Integer
    Private mintCustomerID As Integer
    Private mstrCustomerName As String
    Private mstrOwnerName As String
    Private mintIssuerBankID As Integer
    Private mbooInactivo As Boolean
    Private mensaje As String

  Private mstrNumber As String
    Private mintCardTypeID As Integer
    Private mintCardClassID As Integer
    Private mstrExpirationDate As String


    Private mstrMessageError As String
    Private mstrUdlFileName As String
    Private objParameters As Collection
#End Region

#Region "Properties"

    Public Property Inactivo() As Boolean
        Get
            Return mbooInactivo
        End Get
        Set(ByVal Value As Boolean)
            mbooInactivo = Value
        End Set
    End Property

    Public Property ID() As Integer
        Get
            Return mintID
        End Get
        Set(ByVal Value As Integer)
            mintID = Value
        End Set
    End Property 'Consecutivo de la tarjeta

    Public Property CustomerID() As Integer
        Get
            Return mintCustomerID
        End Get
        Set(ByVal Value As Integer)
            mintCustomerID = Value
        End Set
    End Property 'ID del Cliente

    Public Property CustomerName() As String
        Get
            Return mstrCustomerName
        End Get
        Set(ByVal Value As String)
            mstrCustomerName = Value
        End Set
    End Property 'Nombre Cliente

    Public Property OwnerName() As String
        Get
            Return mstrOwnerName
        End Get
        Set(ByVal Value As String)
            mstrOwnerName = Value
        End Set
    End Property 'Tarjeta Habiente 

    Public Property IssuerBankID() As Integer
        Get
            Return mintIssuerBankID
        End Get
        Set(ByVal Value As Integer)
            mintIssuerBankID = Value
        End Set
    End Property 'Banco que expide la tarjeta

    Public Property Number() As String
        Get
            Return mstrNumber
        End Get
        Set(ByVal Value As String)
            mstrNumber = Value
        End Set
    End Property 'Numero de la Tarjeta

    Public Property CardTypeID() As Integer
        Get
            Return mintCardTypeID
        End Get
        Set(ByVal Value As Integer)
            mintCardTypeID = Value
        End Set
    End Property 'Tipo de Tarjeta

    Public Property CardClassID() As Integer
        Get
            Return mintCardClassID
        End Get
        Set(ByVal Value As Integer)
            mintCardClassID = Value
        End Set
    End Property 'Clase de Tarjeta

    Public Property ExpirationDate() As String
        Get
            Return mstrExpirationDate
        End Get
        Set(ByVal Value As String)
            mstrExpirationDate = Value
        End Set
    End Property 'Fecha de Vencimiento


    Public Property UdlFileName() As String
        Get
            Return mstrUdlFileName
        End Get
        Set(ByVal Value As String)
            mstrUdlFileName = Value
        End Set
    End Property 'Archivo donde se encuentra la ruta de la base de datos

    Public Property MessageError() As String
        Get
            Return mstrMessageError
        End Get
        Set(ByVal Value As String)
            mstrMessageError = Value
        End Set
    End Property 'Message de error

#End Region

#Region "Methods"

    Public Function List() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@intCustomerID", DbType.Int32, CustomerID, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_ListCustomersCards1"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If

        objDatabase = Nothing
    End Function 'Lista los centros de costo por cliente

    Public Function Load() As Boolean
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@intID", DbType.Int32, mintID, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_LoadCustomerCards"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Me.ID = objDatabase.Dataset.Tables(0).Rows(0).Item("ID")
            Me.CustomerID = objDatabase.Dataset.Tables(0).Rows(0).Item("CustomerID")
            Me.CustomerName = objDatabase.Dataset.Tables(0).Rows(0).Item("CustomerName")
            If Not IsDBNull(objDatabase.Dataset.Tables(0).Rows(0).Item("CardClassID")) Then
                Me.CardClassID = objDatabase.Dataset.Tables(0).Rows(0).Item("CardClassID")
            Else
                Me.CardClassID = 1
            End If
            If Not IsDBNull(objDatabase.Dataset.Tables(0).Rows(0).Item("CardTypeID")) Then
                Me.CardTypeID = objDatabase.Dataset.Tables(0).Rows(0).Item("CardTypeID")
            Else
                Me.CardTypeID = 1
            End If

            If Not IsDBNull(objDatabase.Dataset.Tables(0).Rows(0).Item("IssuerBankID")) Then
                Me.IssuerBankID = objDatabase.Dataset.Tables(0).Rows(0).Item("IssuerBankID")
            Else
                Me.IssuerBankID = 1
            End If

            Me.Inactivo = objDatabase.Dataset.Tables(0).Rows(0).Item("Inactivo")
            Me.Number = objDatabase.Dataset.Tables(0).Rows(0).Item("Number")
            Me.OwnerName = objDatabase.Dataset.Tables(0).Rows(0).Item("OwnerName")
            Return True
        Else
            Return False

            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If

        objDatabase = Nothing
    End Function 'Carga la información de un Centro de Costo
    'Verificar si existe ya la tarjeta de Credito
    Public Function VerifyCC(ByVal CCNumber As String) As Boolean
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@strNumber", DbType.String, mstrNumber, ParameterDirection.Input)
        AddParameter("@intCustomer", DbType.Int32, CustomerID, ParameterDirection.Input)


        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_VerifyCustomerCard"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) = False Then
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            Return False
        Else
            If objDatabase.Dataset.Tables(0).Rows(0).Item("Exist") > 0 Then
                MsgBox("La tarjeta de Crédito ya se encuentra registrada!.", MsgBoxStyle.OkOnly, "Tarjeta de Credito Existente")
                Return False
            Else
                Return True
            End If

        End If



    End Function


    Public Function ExistPaymentCard() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection
        AddParameter("@CustomerID", DbType.Int32, CustomerID, ParameterDirection.Input)
        AddParameter("@OwnerName", DbType.String, OwnerName, ParameterDirection.Input)
        AddParameter("@IssuerBankID", DbType.Int32, IssuerBankID, ParameterDirection.Input)
        AddParameter("@Number", DbType.String, Number, ParameterDirection.Input)
        AddParameter("@CardTypeID", DbType.Int32, CardTypeID, ParameterDirection.Input)
        AddParameter("@CardClassID", DbType.Int32, CardClassID, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_ExistPaymentCard"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If

        objDatabase = Nothing
    End Function


    Public Function Save(ByVal strUsuario As String) As Boolean

        If VerifyCC(mstrNumber) = True Then
            Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
            Dim objAuditoria As LogAuditoria.clsLog
            Dim objParameter As SqlClient.SqlParameter

            If Me.UdlFileName = "" Then
                Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            End If

            objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

            objParameters = New Collection


            AddParameter("@intID", DbType.Int32, mintID, ParameterDirection.InputOutput)
            AddParameter("@intCustomerID", DbType.Int32, mintCustomerID, ParameterDirection.Input)
            AddParameter("@strOwnerName", DbType.String, mstrOwnerName, ParameterDirection.Input)
            AddParameter("@intIssuerBankID", DbType.Int32, mintIssuerBankID, ParameterDirection.Input)
            AddParameter("@strNumber", DbType.String, mstrNumber, ParameterDirection.Input)
            AddParameter("@intCardTypeID", DbType.Int32, mintCardTypeID, ParameterDirection.Input)
            AddParameter("@intCardClassID", DbType.Int32, mintCardClassID, ParameterDirection.Input)
            AddParameter("@Inactivo", DbType.Boolean, mbooInactivo, ParameterDirection.Input)
            AddParameter("@intTransaction", DbType.Int32, "0", ParameterDirection.InputOutput)

            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
            objDatabase.SPName = "sp_SaveCustomerCard"
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

            If objDatabase.ExecuteSP(objParameters) = False Then
                Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
                Return False

            Else
                Me.ID = objParameters(1).value

                If mbooInactivo Then
                    mensaje = " Inactivo"
                Else
                    mensaje = ""
                End If

                objAuditoria = New LogAuditoria.clsLog

                objParameter = objParameters.Item(objParameters.Count)

                If objParameter.Value = 1 Then
                    objAuditoria.DocumentValue = Me.Number + mensaje
                    objAuditoria.TypeCode = 81
                    objAuditoria.User = strUsuario

                Else
                    objAuditoria.DocumentValue = Me.Number + mensaje
                    objAuditoria.TypeCode = 80
                    objAuditoria.User = strUsuario
                End If

                objAuditoria.UdlFileName = Me.UdlFileName
                objAuditoria.Save()
                Return True

                objAuditoria = Nothing
            End If

            objDatabase = Nothing
        Else
            Return False
        End If
    End Function 'Graba la información de la tarjeta 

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
