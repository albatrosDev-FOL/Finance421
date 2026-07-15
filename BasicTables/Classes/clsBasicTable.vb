Imports DB_Component_V2

Public Class clsBasicTable

#Region "Variables Región"
    Private mintID As Integer
    Private mstrName As String
    Private mblnActive As Boolean
    Private mstrotherName As String

    Private mstrTableName As String
    Private mstrUdlFileName As String

    Private objParameters As Collection
#End Region

#Region "Properties Región"
    Public Property ID() As Integer
        Get
            ID = mintID
        End Get

        Set(ByVal intID As Integer)
            mintID = intID
        End Set
    End Property

    Public Property Name() As String
        Get
            Name = mstrName
        End Get

        Set(ByVal strName As String)
            mstrName = strName
        End Set
    End Property

    Public Property Active() As Boolean
        Get
            Return mblnActive
        End Get

        Set(ByVal value As Boolean)
            mblnActive = value
        End Set
    End Property

    Public Property TableName() As String
        Get
            TableName = mstrTableName
        End Get

        Set(ByVal strTableName As String)
            mstrTableName = strTableName
        End Set
    End Property

    Public Property OtherName() As String
        Get
            OtherName = mstrotherName
        End Get

        Set(ByVal strOtherName As String)
            mstrotherName = strOtherName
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

#Region "Methods Región"

    Public Function List() As DataSet
        Dim objDataBase As DataBaseCompV2.clsDbOperation

        objDataBase = New DataBaseCompV2.clsDbOperation
        objDataBase.UDLFile = System.Environment.SystemDirectory & "\DataBasesConnections\" & mstrUdlFileName

        objDataBase.SPName = "sp_ListTableBasic"

        objParameters = New Collection

        AddParameter("@strTableName", DbType.String, mstrTableName, ParameterDirection.Input)
        AddParameter("@strName", DbType.String, mstrName, ParameterDirection.Input)

        If objDataBase.ExecuteSP(objParameters) Then
            Return objDataBase.Dataset

        Else
            Throw New System.Exception(objDataBase.ErrorNumber.ToString + " " + objDataBase.ErrorDescription)
        End If

        objDataBase = Nothing
    End Function

    Public Function ListDocumentsForConcepts() As DataSet
        Dim objDataBase As DataBaseCompV2.clsDbOperation

        objDataBase = New DataBaseCompV2.clsDbOperation
        objDataBase.UDLFile = System.Environment.SystemDirectory & "\DataBasesConnections\" & mstrUdlFileName

        objDataBase.SPName = "FE_ListDocumentsForConcepts"

        objParameters = New Collection

        AddParameter("@strTableName", DbType.String, mstrTableName, ParameterDirection.Input)
        AddParameter("@strName", DbType.String, mstrName, ParameterDirection.Input)

        If objDataBase.ExecuteSP(objParameters) Then
            Return objDataBase.Dataset

        Else
            Throw New System.Exception(objDataBase.ErrorNumber.ToString + " " + objDataBase.ErrorDescription)
        End If

        objDataBase = Nothing
    End Function

    Public Function GetDaneCode(ByVal Municipio As String) As DataSet
        Dim objDataBase As DataBaseCompV2.clsDbOperation

        objDataBase = New DataBaseCompV2.clsDbOperation
        objDataBase.UDLFile = System.Environment.SystemDirectory & "\DataBasesConnections\" & mstrUdlFileName

        objDataBase.SPName = "SP_GETZipCodeFromMUN"

        objParameters = New Collection

        AddParameter("@mun", DbType.String, Municipio, ParameterDirection.Input)

        If objDataBase.ExecuteSP(objParameters) Then
            Return objDataBase.Dataset
        Else
            Throw New System.Exception(objDataBase.ErrorNumber.ToString + " " + objDataBase.ErrorDescription)
        End If
        objDataBase = Nothing
    End Function

    Public Function Load() As Boolean
        Dim objDataBase As DataBaseCompV2.clsDbOperation
        Dim dsBasicTable As DataSet
        Dim objRow As DataRow

        objDataBase = New DataBaseCompV2.clsDbOperation

        objDataBase.UDLFile = System.Environment.SystemDirectory & "\DataBasesConnections\" & mstrUdlFileName

        objDataBase.SPName = "sp_LoadBasicTable"

        objParameters = New Collection

        AddParameter("@strTableName", DbType.String, mstrTableName, ParameterDirection.Input)
        AddParameter("@intID", DbType.Int32, mintID, ParameterDirection.Input)

        If objDataBase.ExecuteSP(objParameters) Then
            dsBasicTable = objDataBase.Dataset
        Else
            Throw New System.Exception(objDataBase.ErrorNumber.ToString + " " + objDataBase.ErrorDescription)
            Return False
        End If

        If Not IsNothing(dsBasicTable) Then
            If dsBasicTable.Tables(0).Rows.Count <> 0 Then
                objRow = dsBasicTable.Tables(0).Rows.Item(0)

                Me.ID = objRow.Item("ID")
                Me.Name = objRow.Item("Name")
                If mstrTableName = "Destinations" Or mstrTableName = "SalesType" Then
                    Me.mblnActive = CBool(objRow.Item("Active"))
                End If
            End If
        Else
            Return False
        End If

        objDataBase = Nothing
    End Function

    Public Function Save(ByVal strUsuario As String) As Boolean
        Dim objDataBase As DataBaseCompV2.clsDbOperation
        Dim objAuditoria As LogAuditoria.clsLog
        Dim objParameter As SqlClient.SqlParameter

        objDataBase = New DataBaseCompV2.clsDbOperation
        objDataBase.UDLFile = System.Environment.SystemDirectory & "\DataBasesConnections\" & mstrUdlFileName
        objDataBase.SPName = "sp_SaveTableBasic"

        objParameters = New Collection

        AddParameter("@strTableName", DbType.String, mstrTableName, ParameterDirection.Input)
        AddParameter("@intID", DbType.Int32, mintID, ParameterDirection.Input)
        AddParameter("@strName", DbType.String, mstrName, ParameterDirection.Input)

        If mstrTableName = "Destinations" Or mstrTableName = "SalesType" Then
            AddParameter("@blnActive", DbType.Boolean, mblnActive, ParameterDirection.Input)
        End If
        AddParameter("@intTransaction", DbType.Int32, "0", ParameterDirection.InputOutput)
        If objDataBase.ExecuteSP(objParameters) Then
            objAuditoria = New LogAuditoria.clsLog

            objParameter = objParameters.Item(objParameters.Count)

            If objParameter.Value = 1 Then
                objAuditoria.DocumentValue = Me.OtherName + "-" + Me.Name
                objAuditoria.TypeCode = 55
                objAuditoria.User = strUsuario

            Else
                objAuditoria.DocumentValue = Me.OtherName + "-" + Me.Name
                objAuditoria.TypeCode = 54
                objAuditoria.User = strUsuario
            End If

            objAuditoria.UdlFileName = Me.UdlFileName
            objAuditoria.Save()

            Return True

            objAuditoria = Nothing
            Return True
        Else
            Throw New System.Exception(objDataBase.ErrorNumber.ToString & " " & objDataBase.ErrorDescription)
            Return False
        End If

        objDataBase = Nothing
    End Function

    Public Function LoadErrorForEB() As DataSet
        Dim objDataBase As DataBaseCompV2.clsDbOperation
        Dim dsDatos As New DataSet

        objDataBase = New DataBaseCompV2.clsDbOperation
        objDataBase.UDLFile = System.Environment.SystemDirectory & "\DataBasesConnections\" & mstrUdlFileName
        objDataBase.SPName = "FE_LoadErrorForSend"

        objParameters = New Collection
        If objDataBase.ExecuteSP(objParameters) Then
            dsDatos = objDataBase.Dataset

            Return dsDatos
        Else
            Throw New System.Exception(objDataBase.ErrorNumber.ToString & " " & objDataBase.ErrorDescription)

        End If

        objDataBase = Nothing
    End Function

    Public Function LoadCUFEByInvoice(ByVal Invoiceid As Integer) As DataSet
        Dim objDataBase As DataBaseCompV2.clsDbOperation
        Dim dsDatos As New DataSet

        objDataBase = New DataBaseCompV2.clsDbOperation
        objDataBase.UDLFile = System.Environment.SystemDirectory & "\DataBasesConnections\" & mstrUdlFileName
        objDataBase.SPName = "FE_ListCUFEBYInvoice"

        objParameters = New Collection
        AddParameter("@InvoiceId", DbType.Int32, Invoiceid.ToString(), ParameterDirection.Input)
        If objDataBase.ExecuteSP(objParameters) Then
            dsDatos = objDataBase.Dataset
            Return dsDatos
        Else
            Throw New System.Exception(objDataBase.ErrorNumber.ToString & " " & objDataBase.ErrorDescription)

        End If

        objDataBase = Nothing
    End Function

    Public Function LoadDocsWithoutResponseDIAN(ByVal DocumentNumber As String, ByVal DocType As Integer) As DataSet
        Dim objDataBase As DataBaseCompV2.clsDbOperation
        Dim dsDatos As New DataSet

        objDataBase = New DataBaseCompV2.clsDbOperation
        objDataBase.UDLFile = System.Environment.SystemDirectory & "\DataBasesConnections\" & mstrUdlFileName
        objDataBase.SPName = "FE_LoadDocsByPendingResponses"

        objParameters = New Collection
        AddParameter("@docNumber", DbType.String, DocumentNumber, ParameterDirection.Input)
        AddParameter("@DocTypeID", DbType.Int32, DocType.ToString(), ParameterDirection.Input)
        If objDataBase.ExecuteSP(objParameters) Then
            dsDatos = objDataBase.Dataset
            Return dsDatos
        Else
            Throw New System.Exception(objDataBase.ErrorNumber.ToString & " " & objDataBase.ErrorDescription)

        End If

        objDataBase = Nothing
    End Function
    Public Function UpdateDocsWithoutResponseDIAN(ByVal CodeError As String, ByVal DocumentNumber As String, ByVal DocType As Integer) As Boolean
        Dim objDataBase As DataBaseCompV2.clsDbOperation
        Dim dsDatos As New DataSet

        objDataBase = New DataBaseCompV2.clsDbOperation
        objDataBase.UDLFile = System.Environment.SystemDirectory & "\DataBasesConnections\" & mstrUdlFileName
        objDataBase.SPName = "FE_UpdateDocForward"


        objParameters = New Collection
        AddParameter("@CodeError", DbType.String, CodeError, ParameterDirection.Input)
        AddParameter("@DocNumber", DbType.String, DocumentNumber, ParameterDirection.Input)
        AddParameter("@DocTypeid", DbType.Int32, DocType.ToString(), ParameterDirection.Input)
        If objDataBase.ExecuteSP(objParameters) Then
            Return True
        Else
            Throw New System.Exception(objDataBase.ErrorNumber.ToString & " " & objDataBase.ErrorDescription)
        End If

        objDataBase = Nothing
    End Function

    Public Function LoadXmlInvoiceToEB(ByVal _phase As Integer, ByVal InvoiceID As Integer, ByVal ContingencyValue As Integer, ByVal DocType As Integer) As DataSet
        Dim objDataBase As DataBaseCompV2.clsDbOperation
        Dim dsDatos As New DataSet

        objDataBase = New DataBaseCompV2.clsDbOperation
        objDataBase.UDLFile = System.Environment.SystemDirectory & "\DataBasesConnections\" & mstrUdlFileName

        objParameters = New Collection

        AddParameter("@InvoiceId", DbType.Int64, InvoiceID.ToString(), ParameterDirection.Input)
        If _phase = 2 Then
            If DocType = 82 Then
                AddParameter("@Contingency", DbType.Int64, "4", ParameterDirection.Input)
            Else
                AddParameter("@Contingency", DbType.Int64, ContingencyValue.ToString(), ParameterDirection.Input)
            End If

            objDataBase.SPName = "FE_loadInfoInvoiceXMLAlkostoPhase2"
        Else
            objDataBase.SPName = "FE_loadInfoInvoiceXMLAlkosto"
        End If



        If objDataBase.ExecuteSP(objParameters) Then
            dsDatos = objDataBase.Dataset

            Return dsDatos
        Else
            Throw New System.Exception(objDataBase.ErrorNumber.ToString & " " & objDataBase.ErrorDescription)

        End If

        objDataBase = Nothing
    End Function




    Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
        Dim oParam = New SqlClient.SqlParameter

        oParam.ParameterName = Name

        oParam.DbType = Type

        oParam.Value = Value

        oParam.Direction = Direction

        objParameters.Add(oParam)

        oParam = Nothing
    End Function

    Public Function isAssociateSupplier() As Boolean
        Dim objDataBase As DataBaseCompV2.clsDbOperation
        Dim dsBasicTable As DataSet
        Dim res As Boolean = False


        objDataBase = New DataBaseCompV2.clsDbOperation
        objDataBase.UDLFile = System.Environment.SystemDirectory & "\DataBasesConnections\" & mstrUdlFileName
        objDataBase.SPName = "FE_validateSupplierType"
        objParameters = New Collection


        AddParameter("@intID", DbType.Int32, mintID, ParameterDirection.Input)
        If objDataBase.ExecuteSP(objParameters) Then
            dsBasicTable = objDataBase.Dataset
            If dsBasicTable.Tables(0).Rows.Count > 0 Then
                res = True
            End If
        Else
            Throw New System.Exception(objDataBase.ErrorNumber.ToString + " " + objDataBase.ErrorDescription)
            Return False

        End If
        Return res
    End Function

    Public Sub Delete(gstrUsuario As String)
        Dim objDataBase As DataBaseCompV2.clsDbOperation
        Dim objAuditoria As LogAuditoria.clsLog


        objDataBase = New DataBaseCompV2.clsDbOperation
        objDataBase.UDLFile = System.Environment.SystemDirectory & "\DataBasesConnections\" & mstrUdlFileName
        objDataBase.SPName = "FE_DeleteSupplierType"

        objParameters = New Collection


        AddParameter("@intID", DbType.Int32, mintID, ParameterDirection.Input)


        If objDataBase.ExecuteSP(objParameters) Then
            objAuditoria = New LogAuditoria.clsLog


            objAuditoria.DocumentValue = Me.OtherName + "-" + Me.Name
            objAuditoria.TypeCode = 56
            objAuditoria.User = gstrUsuario



            objAuditoria.UdlFileName = Me.UdlFileName
            objAuditoria.Save()



            objAuditoria = Nothing

        Else
            Throw New System.Exception(objDataBase.ErrorNumber.ToString & " " & objDataBase.ErrorDescription)

        End If

        objDataBase = Nothing
    End Sub
    Public Function LoadResponsabilities(ByVal is_resp As Boolean) As DataSet
        Dim objDataBase As DataBaseCompV2.clsDbOperation
        Dim dsBasicTable As New DataSet()
        objDataBase = New DataBaseCompV2.clsDbOperation
        Try





            objDataBase.UDLFile = System.Environment.SystemDirectory & "\DataBasesConnections\" & mstrUdlFileName

            objDataBase.SPName = "FE_LoadResponsability"

            objParameters = New Collection

            AddParameter("@responsabilities", DbType.Boolean, is_resp, ParameterDirection.Input)


            If objDataBase.ExecuteSP(objParameters) Then
                dsBasicTable = objDataBase.Dataset


            End If





        Catch ex As Exception
            Throw New System.Exception(ex.Message)
        Finally
            objDataBase = Nothing

        End Try

        Return dsBasicTable
    End Function

    Public Function LoadPaymentMode() As DataSet
        Dim objDataBase As DataBaseCompV2.clsDbOperation
        Dim dsBasicTable As New DataSet()
        objDataBase = New DataBaseCompV2.clsDbOperation
        Try

            objDataBase.UDLFile = System.Environment.SystemDirectory & "\DataBasesConnections\" & mstrUdlFileName
            objDataBase.SPName = "LoadPaymentMode"

            If objDataBase.ExecuteSP(objParameters) Then
                dsBasicTable = objDataBase.Dataset
            End If
        Catch ex As Exception
            Throw New System.Exception(ex.Message)
        Finally
            objDataBase = Nothing

        End Try

        Return dsBasicTable
    End Function

    Public Function LoadPaymentFormDian() As DataSet
        Dim objDataBase As DataBaseCompV2.clsDbOperation
        Dim dsBasicTable As New DataSet()
        objDataBase = New DataBaseCompV2.clsDbOperation
        Try





            objDataBase.UDLFile = System.Environment.SystemDirectory & "\DataBasesConnections\" & mstrUdlFileName

            objDataBase.SPName = "LoadPaymentForm"




            If objDataBase.ExecuteSP(objParameters) Then
                dsBasicTable = objDataBase.Dataset


            End If





        Catch ex As Exception
            Throw New System.Exception(ex.Message)
        Finally
            objDataBase = Nothing

        End Try

        Return dsBasicTable
    End Function

    Public Function LoadTypesProductDian() As DataSet
        Dim objDataBase As DataBaseCompV2.clsDbOperation
        Dim dsBasicTable As New DataSet()
        objDataBase = New DataBaseCompV2.clsDbOperation
        Try





            objDataBase.UDLFile = System.Environment.SystemDirectory & "\DataBasesConnections\" & mstrUdlFileName

            objDataBase.SPName = "LoadProductTypeDian"




            If objDataBase.ExecuteSP(objParameters) Then
                dsBasicTable = objDataBase.Dataset


            End If





        Catch ex As Exception
            Throw New System.Exception(ex.Message)
        Finally
            objDataBase = Nothing

        End Try

        Return dsBasicTable
    End Function

    Public Function LoadPriceRef() As DataSet
        Dim objDataBase As DataBaseCompV2.clsDbOperation
        Dim dsBasicTable As New DataSet()
        objDataBase = New DataBaseCompV2.clsDbOperation
        Try





            objDataBase.UDLFile = System.Environment.SystemDirectory & "\DataBasesConnections\" & mstrUdlFileName

            objDataBase.SPName = "LoadPriceRef"




            If objDataBase.ExecuteSP(objParameters) Then
                dsBasicTable = objDataBase.Dataset


            End If





        Catch ex As Exception
            Throw New System.Exception(ex.Message)
        Finally
            objDataBase = Nothing

        End Try

        Return dsBasicTable
    End Function
#End Region
End Class
