'Author:         ELKIN RODRIGUEZ M
'Creation Date:  11/02/2004
'Purpose:        Enumerate the customers movements, deposits and withdrawals CustomerMovements
'Modified By:    ELKIN RODRIGUEZ M
'Update Date:    19/03/2004

Imports LogAuditoria
Imports DB_Component_V2

Public Class clsMovements

#Region "Variables"
    Private mintID As Integer
    Private mintTransactionTypeID As Integer
    Private mintThirdpartyID As Integer
    Private mintCustomerID As Integer
    Private mstrInvoiceNumber As String

    Private mstrUdlFileName As String
    Private objParameters As Collection
#End Region

#Region "Properties"
    Public Property InvoiceNumber() As String
        Get
            Return mstrInvoiceNumber
        End Get
        Set(ByVal Value As String)
            mstrInvoiceNumber = Value
        End Set
    End Property
    Public Property TransactionTypeID() As Integer
        Get
            Return mintTransactionTypeID
        End Get
        Set(ByVal Value As Integer)
            mintTransactionTypeID = Value
        End Set
    End Property

    Public Property ThirdpartyID() As Integer
        Get
            Return mintThirdpartyID
        End Get
        Set(ByVal Value As Integer)
            mintThirdpartyID = Value
        End Set
    End Property

    Public Property CustomerID() As Integer
        Get
            Return mintCustomerID
        End Get
        Set(ByVal Value As Integer)
            mintCustomerID = Value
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

#End Region

#Region "Methods"
    Public Function List() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@intThirdpartyID", DbType.Int32, mintThirdpartyID, ParameterDirection.Input)
        AddParameter("@intTransactionTypeID", DbType.Int32, mintTransactionTypeID, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "SP_ListTreasuryAccountMovements"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function

    Public Function LoadCustomerBills() As DataSet

        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation


        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection
        AddParameter("@intThirdpartyID", DbType.Int32, Me.mintThirdpartyID, ParameterDirection.Input)
        AddParameter("@strInvoiceNumber", DbType.String, Me.mstrInvoiceNumber, ParameterDirection.Input)
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_ListCustomerBills"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function

    Function ListCustomerCardsClassAndNumber()
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation


        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection
        AddParameter("@intCustomerId", DbType.Int32, Me.mintCustomerID, ParameterDirection.Input)
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_ListCustomerCardsClassAndNumber"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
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

