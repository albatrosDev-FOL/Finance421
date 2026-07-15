Imports DB_Component_V2
'Autor:             Ing. Daniel Torres De Janón
'Fecha Creacion:    17/03/2004
'Proposito:         Objeto de manejo de la tabla de subproductos
'Modificado por:    
'Fecha Modificado:  

Public Class clsSubProducts

#Region "Variables"
    Private mintID As Integer
    Private mintProductID As Integer
    Private mstrCode As String
    Private mstrDescription As String
    Private mintProductTypeID As Integer
    Private mstrProductTypeName As String
    Private mintConceptID As Integer
    Private mblnOwner As Boolean
    Private mdecComissionPercentage As Decimal
    Private mdecPrice As Decimal
    Private mintTypeOfIva As Integer
    Private mdecNetComission As Decimal
    Private mdsListTaxes As DataSet
    Private mstrUdlFileName As String
    Private objParameters As Collection
    Private objParametersRegistriesDetails As Collection
    Private _DiscountId As Integer
    Private _UnitTypeId As Integer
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

    Public Property ProductID() As Integer
        Get
            Return mintProductID
        End Get
        Set(ByVal Value As Integer)
            mintProductID = Value
        End Set
    End Property
    Public Property Code() As String
        Get
            Return mstrCode
        End Get
        Set(ByVal Value As String)
            mstrCode = Value
        End Set
    End Property
    Public Property Description() As String
        Get
            Return mstrDescription
        End Get
        Set(ByVal Value As String)
            mstrDescription = Value
        End Set
    End Property

    Public Property ProductTypeID() As Integer
        Get
            Return mintProductTypeID
        End Get
        Set(ByVal Value As Integer)
            mintProductTypeID = Value
        End Set
    End Property

    Public Property ProductTypeName() As String
        Get
            Return mstrProductTypeName
        End Get
        Set(ByVal Value As String)
            mstrProductTypeName = Value
        End Set
    End Property

    Public Property Owner() As Boolean
        Get
            Return mblnOwner
        End Get
        Set(ByVal Value As Boolean)
            mblnOwner = Value
        End Set
    End Property

    Public Property ComissionPercentage() As Decimal
        Get
            Return mdecComissionPercentage
        End Get
        Set(ByVal Value As Decimal)
            mdecComissionPercentage = Value
        End Set
    End Property

    Public Property Price() As Decimal
        Get
            Return mdecPrice
        End Get
        Set(ByVal Value As Decimal)
            mdecPrice = Value
        End Set
    End Property

    Public Property TypeOfIva() As Integer
        Get
            Return mintTypeOfIva
        End Get
        Set(ByVal Value As Integer)
            mintTypeOfIva = Value
        End Set
    End Property

    Public Property NetComission() As Decimal
        Get
            Return mdecNetComission
        End Get
        Set(ByVal Value As Decimal)
            mdecNetComission = Value
        End Set
    End Property

    Public Property ConceptID() As Integer
        Get
            Return mintConceptID
        End Get
        Set(ByVal Value As Integer)
            mintConceptID = Value
        End Set
    End Property

    Public Property ListTaxes() As DataSet
        Get
            Return mdsListTaxes
        End Get
        Set(ByVal Value As DataSet)
            mdsListTaxes = Value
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

    Public Property DiscountId As Integer
        Get
            Return _DiscountId
        End Get
        Set(value As Integer)
            _DiscountId = value
        End Set
    End Property

    Public Property UnitTypeId As Integer
        Get
            Return _UnitTypeId
        End Get
        Set(value As Integer)
            _UnitTypeId = value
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

        AddParameter("@intProductTypeID", DbType.Int32, mintProductTypeID, ParameterDirection.Input)
        AddParameter("@intProductID", DbType.Int32, mintProductID, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_ListSubProducts"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function

    Public Function LoadTypesDiscount() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "LoadTypesDiscount"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If

    End Function

    Public Function LoadUnitMeasure() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "LoadUnitMeasure"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If

    End Function
    Public Function ListSubProductOnline() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@intProductTypeID", DbType.Int32, mintProductTypeID, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_ListSubProductsOnline"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function

    Public Function Load() As Boolean
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dsProducts As DataSet
        Dim objRow As DataRow

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@intID", DbType.Int32, mintID, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_LoadSubProduct"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            dsProducts = objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            Return False
        End If

        If Not IsNothing(dsProducts) Then
            If dsProducts.Tables(0).Rows.Count <> 0 Then
                objRow = dsProducts.Tables(0).Rows.Item(0)
                Me.ID = objRow.Item("ID")
                Me.ProductID = objRow.Item("ProductID")
                Me.Description = objRow.Item("Description")
                Me.ProductTypeID = objRow.Item("SubProductTypeID")
                Me.TypeOfIva = objRow.Item("TypeOfIva")
                Me.Owner = objRow.Item("Owner")
                Me.Price = objRow.Item("Price")
                Me.ComissionPercentage = objRow.Item("ComissionPercentage")
                Me.NetComission = objRow.Item("NetComission")
                Me.ConceptID = objRow.Item("ConceptID")
                Me.Code = objRow.Item("Code")
                Me._UnitTypeId = objRow.Item("UnitMID")
                If (Not IsDBNull(objRow.Item("DiscountID"))) Then
                    Me.DiscountId = objRow.Item("DiscountID")


                End If


                Me.ListTaxes = dsProducts
                Me.ListTaxes.Tables.Remove(Me.ListTaxes.Tables(0))

                Return True
            Else
                Throw New System.Exception("No existe este Sub - Producto")
                Return False

            End If
        Else
            Return False
        End If
    End Function

    Public Function Save(ByVal strUsuario As String) As Boolean
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim objAuditoria As LogAuditoria.clsLog
        Dim objParameter As SqlClient.SqlParameter
        Dim ColParametersRegistryDetails As Collection
        Dim intSubProductID As Integer

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@intID", DbType.Int32, mintID, ParameterDirection.Input)
        AddParameter("@strDescription", DbType.String, mstrDescription, ParameterDirection.Input)
        AddParameter("@intProductTypeID", DbType.Int32, mintProductTypeID, ParameterDirection.Input)
        AddParameter("@blnOwner", DbType.Boolean, mblnOwner, ParameterDirection.Input)
        AddTxParameterDec("@decComissionPercentage", System.Data.SqlDbType.Decimal, CDec(mdecComissionPercentage), ParameterDirection.Input, 18, CType(12, Byte), CType(4, Byte))
        AddParameter("@intProductID", DbType.Int32, mintProductID, ParameterDirection.Input)
        AddTxParameterDec("@decPrice", System.Data.SqlDbType.Decimal, CDec(mdecPrice), ParameterDirection.Input, 18, CType(12, Byte), CType(4, Byte))
        AddParameter("@intTypeOfIva", DbType.Int32, mintTypeOfIva, ParameterDirection.Input)
        AddTxParameterDec("@decNetComission", System.Data.SqlDbType.Decimal, 0, ParameterDirection.Input, 18, CType(12, Byte), CType(4, Byte))
        AddParameter("@intConceptID", DbType.Int32, mintConceptID, ParameterDirection.Input)
        AddParameter("@codigo", DbType.String, mstrCode, ParameterDirection.Input)
        If DiscountId > 0 Then
            AddParameter("@id_discount", DbType.Int32, _DiscountId, ParameterDirection.Input)
        End If
        AddParameter("@id_unittype", DbType.Int32, _UnitTypeId, ParameterDirection.Input)
        AddParameter("@intMAXID", DbType.Int32, "0", ParameterDirection.InputOutput)
        AddParameter("@intTransaction", DbType.Int32, "0", ParameterDirection.InputOutput)

        ColParametersRegistryDetails = CreateRegistryDetailsParams()

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName

        If objDatabase.OpenCx_Tx() Then
            objDatabase.BeginTrans()
            objDatabase.InsertParameters = objParameters
            objDatabase.SPName = "sp_SaveSubProduct"

            Try
                objDatabase.ExecuteSP_Tx(objParameters, False)

                If mintID > 0 Then
                    objParameters = Nothing
                    objParameters = New Collection

                    AddParameter_PTX("@intSubProductID", System.Data.SqlDbType.Int, mintID, ParameterDirection.Input, 4)

                    objDatabase.InsertParameters = objParameters
                    objDatabase.SPName = "sp_DeleteSubProductTaxes"
                    objDatabase.ExecuteSP_Tx(objParameters, False)

                    objDatabase.InsertParameters = ColParametersRegistryDetails
                    objDatabase.InsertSpName_Tx = "sp_InsertubProductTaxes"
                Else
                    objDatabase.InsertParameters = ColParametersRegistryDetails
                    objDatabase.InsertSpName_Tx = "sp_InsertubProductTaxes"

                    objParameter = objParameters.Item(objParameters.Count - 1)
                    intSubProductID = objParameter.Value

                    Call mUpdateDataSet(intSubProductID)
                End If

                objDatabase.UpdateDs(mdsListTaxes.Tables(0), False)
                objDatabase.CommmitTrans()

                objAuditoria = New LogAuditoria.clsLog

                objParameter = objParameters.Item(objParameters.Count)


                If mintID > 0 Then 'Actualizar un subproducto
                    objAuditoria.DocumentValue = Me.Description
                    objAuditoria.TypeCode = 95
                    objAuditoria.User = strUsuario

                Else
                    objAuditoria.DocumentValue = Me.Description
                    objAuditoria.TypeCode = 94
                    objAuditoria.User = strUsuario

                End If

                objAuditoria.UdlFileName = Me.UdlFileName
                objAuditoria.Save()
                Return True

                objAuditoria = Nothing

                Return True

            Catch ex As Exception
                objDatabase.RollBackTrans()

                Throw New System.Exception("No se pudo guardar el Sub-Producto " + ex.ToString)
                Return False
            Finally
                objDatabase.CloseCx_Tx()
                objDatabase = Nothing
            End Try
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

    Private Function AddParameter_PTX(ByVal Name As String, ByVal Type As System.Data.SqlDbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection, ByVal Size As Integer)

        Dim oParam As New SqlClient.SqlParameter(Name, Type, Size)

        oParam.Value = Value

        oParam.Direction = Direction

        objParameters.Add(oParam)
    End Function

    Private Function CreateRegistryDetailsParams() As Collection

        objParametersRegistriesDetails = New Collection

        AddParameter_TX("@intSubProductID", System.Data.SqlDbType.Int, 4, "SubProductID")
        AddParameter_TX("@intTaxesID", System.Data.SqlDbType.Int, 4, "ID")

        Return objParametersRegistriesDetails
    End Function

    Private Function AddParameter_TX(ByVal Name As String, ByVal Type As System.Data.SqlDbType, ByVal size As Integer, ByVal DsColumn As String)

        Dim oParam As New SqlClient.SqlParameter(Name, Type, size, DsColumn)

        objParametersRegistriesDetails.Add(oParam)

    End Function

    Private Function AddTxParameterDec(ByVal Name As String, ByVal Type As System.Data.SqlDbType, ByVal Value As Object, ByVal Direction As Data.ParameterDirection, ByVal size As Integer, ByVal Pres As Byte, ByVal Scale As Byte)
        Dim oParam As New SqlClient.SqlParameter(Name, Type, size)

        oParam.Value = Value

        oParam.Direction = Direction

        oParam.Precision = Pres

        oParam.Scale = Scale

        objParameters.Add(oParam)

    End Function


    Private Sub mUpdateDataSet(ByVal intSubproductID As Integer)
        Dim intIndex As Integer

        For intIndex = 0 To mdsListTaxes.Tables(0).Rows.Count - 1
            mdsListTaxes.Tables(0).Rows(intIndex).Item("SubProductID") = intSubproductID
        Next
    End Sub

    Public Sub New()
        mdsListTaxes = New DataSet
    End Sub
#End Region

End Class