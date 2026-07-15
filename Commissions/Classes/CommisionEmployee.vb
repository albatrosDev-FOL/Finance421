Imports DB_Component_V2

'Autor:             Ing. Daniel Torres De Janón
'Fecha Creacion:    07/04/2004
'Proposito:         Objeto de manejo de la tabla de Comisiones Empleados por producto proveedor
'Modificado por:    
'Fecha Modificado: 

Public Class clsCommisionEmployee

#Region "Variables"
  Private mintID As Integer
  Private mintSubProductID As Integer
  Private mintSupplierID As Integer
  Private mdecPercentage As Decimal
  Private mintEmployeeID As Integer
    Private mintEmployeeTypeID As Integer
    Private mblnOnlyEmployees As Boolean
    Private DocumentLogA As String
    Private mstrUdlFileName As String
    Private strDocumentoLog As String
  Private objParameters As Collection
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

  Public Property SubProductID() As Integer
    Get
      Return mintSubProductID
    End Get
    Set(ByVal Value As Integer)
      mintSubProductID = Value
    End Set
  End Property

  Public Property SupplierID() As Integer
    Get
      Return mintSupplierID
    End Get
    Set(ByVal Value As Integer)
      mintSupplierID = Value
    End Set
  End Property

  Public Property Percentage() As Decimal
    Get
      Return mdecPercentage
    End Get
    Set(ByVal Value As Decimal)
      mdecPercentage = Value
    End Set
    End Property
    Public Property DocumentoLog() As String
        Get
            Return DocumentLogA
        End Get
        Set(ByVal Value As String)
            DocumentLogA = Value
        End Set
    End Property

    Public Property EmployeeID() As Integer
        Get
            Return mintEmployeeID
        End Get
        Set(ByVal Value As Integer)
            mintEmployeeID = Value
        End Set
    End Property

    Public Property EmployeeTypeID() As Integer
        Get
            Return mintEmployeeTypeID
        End Get
        Set(ByVal Value As Integer)
            mintEmployeeTypeID = Value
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

    Public Property OnlyEmployees() As Boolean
        Get
            Return mblnOnlyEmployees
        End Get
        Set(ByVal Value As Boolean)
            mblnOnlyEmployees = Value
        End Set
    End Property

#End Region

#Region "Methodos"

    Public Function ListCommissionBySubProductSupplier() As DataSet

        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@intEmployeeID", DbType.Int32, mintEmployeeID, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "ListCommissionBySubProductSupplier"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function


    Public Function List() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@intProductID", DbType.Int32, mintSubProductID, ParameterDirection.Input)
        AddParameter("@intSupplierID", DbType.Int32, mintSupplierID, ParameterDirection.Input)
        AddParameter("@intEmployeeID", DbType.Int32, mintEmployeeID, ParameterDirection.Input)
        AddParameter("@intEmployeeTypeID", DbType.Int32, mintEmployeeTypeID, ParameterDirection.Input)
        AddParameter("@bitOnlyEmployees", DbType.Boolean, mblnOnlyEmployees, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_ListCommisionEmployee"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function

    Public Function Load() As Boolean
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dsCommisionAgency As DataSet
        Dim objRow As DataRow

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@intID", DbType.Int32, mintID, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_LoadCommisionEmployee"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            dsCommisionAgency = objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            Return False
        End If

        If Not IsNothing(dsCommisionAgency) Then
            If dsCommisionAgency.Tables(0).Rows.Count <> 0 Then
                objRow = dsCommisionAgency.Tables(0).Rows.Item(0)
                Me.ID = objRow.Item("ID")
                Me.SubProductID = objRow.Item("SubProductID")
                Me.SupplierID = objRow.Item("SupplierID")
                Me.EmployeeID = objRow.Item("EmployeeID")
                Me.Percentage = objRow.Item("Percentage")

                Return True
            Else
                Throw New System.Exception("No existe esta Comisión")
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

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@intID", DbType.Int32, mintID, ParameterDirection.Input)
        AddParameter("@intSubProductID", DbType.Int32, mintSubProductID, ParameterDirection.Input)
        AddParameter("@decPercentage", DbType.Decimal, mdecPercentage, ParameterDirection.Input)
        AddParameter("@intSupplierID", DbType.Int32, mintSupplierID, ParameterDirection.Input)
        AddParameter("@intEmployeeID", DbType.Int32, mintEmployeeID, ParameterDirection.Input)
        AddParameter("@intEmployeeTypeID", DbType.Int32, mintEmployeeTypeID, ParameterDirection.Input)
        AddParameter("@intTransaction", DbType.Int32, "0", ParameterDirection.Output)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_SaveCommisionEmployee"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

        If objDatabase.ExecuteSP(objParameters) = False Then
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            Return False

        Else
            objAuditoria = New LogAuditoria.clsLog
            DocumentLogA = Me.DocumentLogA '+ Me.Percentage.ToString
            objParameter = objParameters.Item(objParameters.Count)

            If objParameter.Value = 1 Then
                '''objAuditoria.DocumentValue = CType(Me.SubProductID, String) & Space(2) & CType(Me.mintSupplierID, String) & Space(2) & CType(Me.EmployeeID, String)
                objAuditoria.DocumentValue = DocumentLogA
                objAuditoria.TypeCode = 125
                objAuditoria.User = strUsuario

            ElseIf objParameter.Value = 2 Then
                '''objAuditoria.DocumentValue = CType(Me.SubProductID, String) & Space(2) & CType(Me.mintSupplierID, String) & Space(2) & CType(Me.EmployeeID, String)
                objAuditoria.DocumentValue = DocumentLogA
                objAuditoria.TypeCode = 124
                objAuditoria.User = strUsuario

            ElseIf objParameter.Value = 3 Then
                Return False
            End If

            objAuditoria.UdlFileName = Me.UdlFileName
            objAuditoria.Save()
            Return True

            objAuditoria = Nothing
        End If

        objDatabase = Nothing
    End Function

    Public Function DeleteComision(ByVal strUsuario As String) As Boolean
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim objAuditoria As LogAuditoria.clsLog

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@intID", DbType.Int32, mintID, ParameterDirection.Input)
        AddParameter("@intEmployeeID", System.Data.SqlDbType.Int, 0, ParameterDirection.Input)
        AddParameter("@intEmployeeTypeID", System.Data.SqlDbType.Int, 0, ParameterDirection.Input)


        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_DeleteCommisionEmployee"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            objAuditoria = New LogAuditoria.clsLog

            objAuditoria.DocumentValue = DocumentLogA
            objAuditoria.TypeCode = 126
            objAuditoria.User = strUsuario
            objAuditoria.UdlFileName = Me.UdlFileName
            objAuditoria.Save()
            Return True

            objAuditoria = Nothing
        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            Return False
        End If
    End Function

    Public Function Save(ByVal dtCommisionsByEmployee As DataTable, ByVal strUsuario As String, ByVal dtCommisionsByEmployeeOriginal As DataTable) As Boolean

        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim objAuditoria As LogAuditoria.clsLog

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName

        If objDatabase.OpenCx_Tx() Then
            objDatabase.BeginTrans()
            Try

                objParameters = Nothing

                objParameters = New Collection

                AddParameter_PTX("@intID", System.Data.SqlDbType.Int, 0, ParameterDirection.Input, 4)
                AddParameter_PTX("@intEmployeeID", System.Data.SqlDbType.Int, mintEmployeeID, ParameterDirection.Input, 4)
                AddParameter_PTX("@intEmployeeTypeID", System.Data.SqlDbType.Int, mintEmployeeTypeID, ParameterDirection.Input, 4)

                objDatabase.InsertParameters = objParameters
                objDatabase.SPName = "sp_DeleteCommisionEmployee"
                objDatabase.ExecuteSP_Tx(objParameters, False)

                For Each dr As DataRow In dtCommisionsByEmployee.Rows
                    If dr.RowState <> DataRowState.Deleted Then

                    objParameters = Nothing
                    objParameters = New Collection
                    AddParameter_PTX("@intID", System.Data.SqlDbType.Int, mintID, ParameterDirection.Input, 4)
                    AddParameter_PTX("@intSubProductID", System.Data.SqlDbType.Int, Convert.ToInt32(dr("SubProductID")), ParameterDirection.Input, 4)
                    AddParameter_PTX("@decPercentage", System.Data.SqlDbType.Decimal, CType(dr("Comision"), Decimal), ParameterDirection.Input, 18)
                    AddParameter_PTX("@intSupplierID", System.Data.SqlDbType.Int, Convert.ToInt32(dr("SupplierID")), ParameterDirection.Input, 4)
                    AddParameter_PTX("@intEmployeeID", System.Data.SqlDbType.Int, mintEmployeeID, ParameterDirection.Input, 4)
                    AddParameter_PTX("@intEmployeeTypeID", System.Data.SqlDbType.Int, mintEmployeeTypeID, ParameterDirection.Input, 4)
                    AddParameter_PTX("@intTransaction", System.Data.SqlDbType.Int, "0", ParameterDirection.Output, 4)
                    objDatabase.InsertParameters = objParameters
                    objDatabase.SPName = "sp_SaveCommisionEmployee"
                    objDatabase.ExecuteSP_Tx(objParameters, False)

                    End If
                Next

                objAuditoria = New LogAuditoria.clsLog
                objAuditoria.TypeCode = 126
                objAuditoria.User = strUsuario
                objAuditoria.UdlFileName = Me.UdlFileName

                Dim RowExist As DataRow()
                For Each dr As DataRow In dtCommisionsByEmployeeOriginal.Rows
                    RowExist = dtCommisionsByEmployee.Select("SubProductID=" & dr("subProductId") & " AND SupplierID=" & dr("SupplierId"))
                    If RowExist.Length = 0 Then
                        objAuditoria.DocumentValue = DocumentLogA & " " & dr(2)
                        objAuditoria.Save()
                    End If
                Next

                For Each dr As DataRow In dtCommisionsByEmployee.Rows
                    If dr.RowState <> DataRowState.Deleted Then
                        RowExist = dtCommisionsByEmployeeOriginal.Select("SubProductID=" & dr("subProductId") & " AND SupplierID=" & dr("SupplierId"))
                        If RowExist.Length = 0 Then
                            objAuditoria.TypeCode = 124
                        Else
                            objAuditoria.TypeCode = 125
                        End If
                        objAuditoria.DocumentValue = DocumentLogA & " " & dr(2) & " " & dr(3)
                        objAuditoria.Save()
                    End If
                Next

                objDatabase.CommmitTrans()

            Catch ex As Exception
                objDatabase.RollBackTrans()

                Throw New System.Exception("Error al guardar comisiones " + ex.Message)
                Return False
            Finally
                objDatabase.CloseCx_Tx()
                objDatabase = Nothing
            End Try
        End If

        objDatabase = Nothing

        Return True
    End Function 'Graba la información del empleado





    Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
        Dim oParam = New SqlClient.SqlParameter

        oParam.ParameterName = Name

        oParam.DbType = Type

        oParam.Value = Value

        oParam.Direction = Direction

        objParameters.Add(oParam)
    End Function

    Private Function AddTxParameterDec(ByVal Name As String, _
                                       ByVal Type As System.Data.SqlDbType, _
                                       ByVal Value As String, _
                                       ByVal Direction As Data.ParameterDirection, _
                                       ByVal size As Integer, _
                                       ByVal Pres As Byte, _
                                       ByVal Scale As Byte)

        Dim oParam As New SqlClient.SqlParameter(Name, Type, size)

        oParam.Value = Value

        oParam.Direction = Direction

        oParam.Precision = Pres

        oParam.Scale = Scale

        objParameters.Add(oParam)

    End Function

    Private Function AddParameter_PTX(ByVal Name As String, ByVal Type As System.Data.SqlDbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection, ByVal Size As Integer)

        Dim oParam As New SqlClient.SqlParameter(Name, Type, Size)

        oParam.Value = Value

        oParam.Direction = Direction

        objParameters.Add(oParam)
    End Function
#End Region
End Class
