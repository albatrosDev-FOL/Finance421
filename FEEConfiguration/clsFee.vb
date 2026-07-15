Option Explicit On 
Option Strict Off

Imports System.Data.SqlClient
Imports System.Data.SqlDbType
Imports LogAuditoria.clsLog
Imports DB_Component_V2.DataBaseCompV2
Imports System

'Clase para el manejo del cobro del FEE
'Creado por Javier Novoa - Julio 11 de 2008
Public Class clsFee

    Private mUdlFile As String
    Public Property UdlFile() As String
        Get
            Return mUdlFile
        End Get
        Set(ByVal Value As String)
            mUdlFile = Value
        End Set
    End Property

    'Constructor de la clase
    Sub New()

    End Sub

    'Constructor de la clase
    'UdlFile = Es el nombre del archivo Udl que se usa para la conexion a la base de datos
    Sub New(ByVal UdlFile As String)
        mUdlFile = UdlFile
    End Sub

    'Trae el producto configurado para el Fee
    'Branch = Es el id de la sucursal actual
    'Type = Es el tipo de Fee del que se quiere saber el producto (Nacional, Internacional)
    'Return = Id del producto que esta parametrizado, si hay algun error devuelve -1
    Public Function GetProductFee(ByVal Branch As Integer, ByVal Type As FEEType) As Integer
        Dim ValueToReturn As Integer
        Dim Conection As New SqlConnection(GetConnectionString())
        Dim Comando As New SqlCommand("sp_GetProductFee", Conection)
        Comando.CommandType = CommandType.StoredProcedure
        AddParameter(Comando, "@BRANCH", Int, Branch)
        AddParameter(Comando, "@FEE_TYPE", Int, Type)
        AddParameter(Comando, "@PRODUCT", Int, ParameterDirection.InputOutput, 0)
        AddParameter(Comando, "@SUPPLIER", Int, ParameterDirection.InputOutput, 0)

        Try
            Conection.Open()

            Comando.ExecuteNonQuery()
            ValueToReturn = CInt(Comando.Parameters("@PRODUCT").Value)

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Exclamation, "Error on Server")
            ValueToReturn = -1
        Finally
            If Conection.State = ConnectionState.Open Then
                Conection.Close()
            ElseIf Conection.State <> ConnectionState.Closed Then
                Conection.Close()
            End If
        End Try
        Return ValueToReturn
    End Function

    'Trae el proveedor asociado a un producto configurado para el cobro del Fee
    'Branch = Es el id de la sucursal actual
    'Type = Es el tipo de Fee del que se quiere saber el producto (Nacional, Internacional)
    'Return = Id del proveedor que esta parametrizado para el producto, si hay algun error devuelve -1
    Public Function GetSupplierProductFee(ByVal Branch As Integer, ByVal Type As FEEType) As Integer
        Dim ValueToReturn As Integer
        Dim Conection As New SqlConnection(GetConnectionString())
        Dim Comando As New SqlCommand("sp_GetProductFee", Conection)
        Comando.CommandType = CommandType.StoredProcedure
        AddParameter(Comando, "@BRANCH", Int, Branch)
        AddParameter(Comando, "@FEE_TYPE", Int, Type)
        AddParameter(Comando, "@PRODUCT", Int, ParameterDirection.InputOutput, 0)
        AddParameter(Comando, "@SUPPLIER", Int, ParameterDirection.InputOutput, 0)

        Try
            Conection.Open()

            Comando.ExecuteNonQuery()
            ValueToReturn = CInt(Comando.Parameters("@SUPPLIER").Value)

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Exclamation, "Error on Server")
            ValueToReturn = -1
        Finally
            If Conection.State = ConnectionState.Open Then
                Conection.Close()
            ElseIf Conection.State <> ConnectionState.Closed Then
                Conection.Close()
            End If
        End Try
        Return ValueToReturn
    End Function

    'Guarda los productos y proveedores para el cobro del Fee en la base de datos
    'TktNacional = Id del producto que se va a guardar para el cobro del Fee en tiquetes nacionales
    'TktInternacional = Id del producto que se va a guardar para el cobro del Fee en tiquetes internacionales
    'Branch = Es la sucursal actual
    'Supplier_TktNacional = Id del proveedor que se va a guardar asociado al producto para el cobro del Fee en tiquetes nacionales
    'Supplier_TktInternacional = Id del proveedor que se va a guardar asociado al producto para el cobro del Fee en tiquetes internacionales
    'Return = Devuelve true o false, si es false es porque hubo algun error al guardar la informacion en la base de datos
    Public Function SaveConfiguration(ByVal TktNacional As Integer, ByVal TktInternacional As Integer, ByVal Branch As Integer, ByVal Supplier_TktNacional As Integer, ByVal Supplier_TktInternacional As Integer) As Boolean
        Dim Conection As New SqlConnection(GetConnectionString())
        Dim Comand As New SqlCommand("sp_SaveFee", Conection)
        Dim Transaction As SqlTransaction
        Dim Result As Boolean

        Comand.CommandType = CommandType.StoredProcedure

        AddParameter(Comand, "@TKTNACIONAL", Int, TktNacional)
        AddParameter(Comand, "@TKTINTERNACIONAL", Int, TktInternacional)
        AddParameter(Comand, "@SUPPLIER_TKTNACIONAL", Int, Supplier_TktNacional)
        AddParameter(Comand, "@SUPPKIER_TKTINTERNACIONAL", Int, Supplier_TktInternacional)
        AddParameter(Comand, "@BRANCH", Int, Branch)


        Try
            Conection.Open()

            Transaction = Conection.BeginTransaction(IsolationLevel.ReadCommitted)
            Comand.Transaction = Transaction
            Comand.ExecuteNonQuery()

            Transaction.Commit()
            Result = True

        Catch ex As Exception
            Transaction.Rollback()
            MsgBox(ex.Message, MsgBoxStyle.Exclamation, "Error on Server")
            Result = False
        Finally
            If Conection.State = ConnectionState.Open Then
                Conection.Close()
            ElseIf Conection.State <> ConnectionState.Closed Then
                Conection.Close()
            End If
        End Try
        Return Result

    End Function

    'Trae los impuestos de un producto
    'Product = Es el id del producto del que se quiere traer los impuestos
    'Brach = Es el id de la sucursal acutual, esto se hace para que traiga los productos asociados a la sucursal
    'Return = Devuelve un objeto DataTable con los datos de los impuestos, si el objeto es Nothing(null) hubo un error al obtener los datos
    Public Function GetTaxesProducts(ByVal Product As Integer, ByVal Brach As Integer) As DataTable
        Dim TableToReturn As DataTable
        Dim dsTaxes As New DataSet
        Dim Conection As New SqlConnection(GetConnectionString())
        Dim Comando As New SqlCommand("sp_GetTaxesByProduct", Conection)
        Comando.CommandType = CommandType.StoredProcedure

        AddParameter(Comando, "@PRODUCT", Int, Product)
        AddParameter(Comando, "@BRANCH", Int, Brach)

        Try
            Dim myAdapter As New SqlDataAdapter
            myAdapter.SelectCommand = Comando
            myAdapter.MissingSchemaAction = MissingSchemaAction.AddWithKey
            myAdapter.Fill(dsTaxes, "Taxes")
            TableToReturn = dsTaxes.Tables("Taxes")
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Exclamation, "Error on Server")
            TableToReturn = Nothing
        End Try
        Return TableToReturn
    End Function

    'Trae el nombre del proveedor que se tiene configurado para el cobro del Fee
    'Branch = Es el id de la sucursal actual
    'Type = Es el tipo de Fee del que se quiere saber el producto (Nacional, Internacional)
    'Return = Nombre del proveedor, si hay algun error devuelve una cadena vacia
    Public Function GetSupplierProductFeeName(ByVal Brach As Integer, ByVal Type As FEEType) As String
        Dim ValueToReturn As String
        Dim Conection As New SqlConnection(GetConnectionString())
        Dim Comando As New SqlCommand("sp_GetDescriptionParameterFee", Conection)
        Comando.CommandType = CommandType.StoredProcedure
        AddParameter(Comando, "@BRANCH", Int, Brach)
        AddParameter(Comando, "@FEE_TYPE", Int, Type)
        AddParameterWithSize(Comando, "@PRUDUCTNAME", NVarChar, ParameterDirection.InputOutput, 300, String.Empty)
        AddParameterWithSize(Comando, "@SUPPLIERNAME", NVarChar, ParameterDirection.InputOutput, 300, String.Empty)

        Try
            Conection.Open()

            Comando.ExecuteNonQuery()
            ValueToReturn = CStr(Comando.Parameters("@SUPPLIERNAME").Value)

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Exclamation, "Error on Server")
            ValueToReturn = String.Empty
        Finally
            If Conection.State = ConnectionState.Open Then
                Conection.Close()
            ElseIf Conection.State <> ConnectionState.Closed Then
                Conection.Close()
            End If
        End Try
        Return ValueToReturn
    End Function

    'Trae el nombre del producto que se tiene configurado para el cobro del Fee
    'Branch = Es el id de la sucursal actual
    'Type = Es el tipo de Fee del que se quiere saber el producto (Nacional, Internacional)
    'Return = Nombre del producto, si hay algun error devuelve una cadena vacia
    Public Function GetDescriptionProductFee(ByVal Branch As Integer, ByVal Type As FEEType) As String
        Dim ValueToReturn As String
        Dim Conection As New SqlConnection(GetConnectionString())
        Dim Comando As New SqlCommand("sp_GetDescriptionParameterFee", Conection)
        Comando.CommandType = CommandType.StoredProcedure
        AddParameter(Comando, "@BRANCH", Int, Branch)
        AddParameter(Comando, "@FEE_TYPE", Int, Type)
        AddParameterWithSize(Comando, "@PRUDUCTNAME", NVarChar, ParameterDirection.InputOutput, 300, String.Empty)
        AddParameterWithSize(Comando, "@SUPPLIERNAME", NVarChar, ParameterDirection.InputOutput, 300, String.Empty)

        Try
            Conection.Open()

            Comando.ExecuteNonQuery()
            ValueToReturn = CStr(Comando.Parameters("@PRUDUCTNAME").Value)

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Exclamation, "Error on Server")
            ValueToReturn = String.Empty
        Finally
            If Conection.State = ConnectionState.Open Then
                Conection.Close()
            ElseIf Conection.State <> ConnectionState.Closed Then
                Conection.Close()
            End If
        End Try
        Return ValueToReturn
    End Function

    'Trae el costo del producto que esta configurado para el cobro del fee
    'Branch = Es el id de la sucursal actual
    'Type = Es el tipo de Fee del que se quiere saber el producto (Nacional, Internacional)
    'Return = El costo del producto, si hay error devuelve cero(0); pero este valor no indica error
    Public Function GetProductCostFee(ByVal Branch As Integer, ByVal Type As FEEType) As Decimal
        Dim ValueToReturn As Decimal
        Dim Conection As New SqlConnection(GetConnectionString())
        Dim Comando As New SqlCommand("sp_GetSubproductPrice", Conection)
        Comando.CommandType = CommandType.StoredProcedure
        AddParameter(Comando, "@BRANCH", Int, Branch)
        AddParameter(Comando, "@FEE_TYPE", Int, Type)
        AddParameter(Comando, "@PRUDUCTCOST", Int, 1)

        Try
            Conection.Open()

            ValueToReturn = CDbl(Comando.ExecuteScalar())


            'Comando.ExecuteNonQuery()
            'ValueToReturn = CDec(Comando.Parameters("@PRUDUCTCOST").Value)

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Exclamation, "Error on Server")
            ValueToReturn = 0
        Finally
            If Conection.State = ConnectionState.Open Then
                Conection.Close()
            ElseIf Conection.State <> ConnectionState.Closed Then
                Conection.Close()
            End If
        End Try
        Return ValueToReturn
    End Function

    'Valida que la configuracion del Fee sea la correcta
    'Branch = Es el id de la sucursal actual
    'Type = Es el tipo de Fee del que se quiere saber el producto (Nacional, Internacional)
    'Return = True si la configuracion es correcta, False si la configuracio es erronea o hubo un problema al recuperar los datos
    Public Shared Function ValidateConfiguration(ByVal UdlFile As String, ByVal Branch As Integer, ByVal Type As FEEType) As Boolean
        Dim ValueToReturn As Boolean
        Dim objFee As New clsFee(UdlFile)
        Dim Conection As New SqlConnection(objFee.GetConnectionString())
        Dim Comando As New SqlCommand("sp_ValidateFeeConfiguration", Conection)
        Comando.CommandType = CommandType.StoredProcedure
        objFee.AddParameter(Comando, "@BRANCH", Int, Branch)
        objFee.AddParameter(Comando, "@FEE_TYPE", Int, Type)
        objFee.AddParameter(Comando, "@RESULT", Bit, ParameterDirection.InputOutput, 0)

        Try
            Conection.Open()

            Comando.ExecuteNonQuery()
            ValueToReturn = CBool(Comando.Parameters("@RESULT").Value)

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Exclamation, "Error on Server")
            ValueToReturn = False
        Finally
            If Conection.State = ConnectionState.Open Then
                Conection.Close()
            ElseIf Conection.State <> ConnectionState.Closed Then
                Conection.Close()
            End If
        End Try
        Return ValueToReturn
    End Function



    'Obtiene la cadena de conexion apartir de un archivo udl
    Friend Function GetConnectionString() As String
        Dim objDatabase As New clsDbOperation
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mUdlFile
        Dim conString As String = objDatabase.ConnectionString()
        objDatabase = Nothing
        Return conString
    End Function

    'Los tipos de tiquete a los que se les puede aplicar el Fee
    Public Enum FEEType As Integer
        TKTNacional = 1
        TKTInterNacional = 2
    End Enum

    'Agrega un parametro a un comando
    'Comand = Comando al que se le agrega el parametro, es un parametro por refernecia
    'ParameterName = Nombre que va a tener el parametro
    'ParameterType = Tipo de parametro (SqlDbType)
    'Value = El valor que va a tener el parametro al ejecutarse ante el motor de base de datos
    'Return = Nothing
    Private Sub AddParameter(ByRef Comand As SqlCommand, ByVal ParameterName As String, ByVal ParameterType As SqlDbType, ByVal Value As Object)
        Dim myParam As New SqlParameter(ParameterName, ParameterType)
        myParam.Value = Value
        Comand.Parameters.Add(myParam)
    End Sub

    'Agrega un parametro a un comando
    'Comand = Comando al que se le agrega el parametro, es un parametro por refernecia
    'ParameterName = Nombre que va a tener el parametro
    'ParameterType = Tipo de parametro (SqlDbType)
    'CommandParameterDirection = Direccion que  va a tener el parametro
    'Value = El valor que va a tener el parametro al ejecutarse ante el motor de base de datos, es un parametro opcional; valor por defecto Nothing(null)
    'Return = Nothing
    Private Sub AddParameter(ByRef Comand As SqlCommand, ByVal ParameterName As String, ByVal ParameterType As SqlDbType, ByVal CommandParameterDirection As ParameterDirection, Optional ByVal Value As Object = Nothing)
        Dim myParam As New SqlParameter(ParameterName, ParameterType)
        myParam.Direction = CommandParameterDirection
        myParam.Value = Value
        Comand.Parameters.Add(myParam)
    End Sub

    'Agrega un parametro a un comando, el parametro tiene un tamaño definido
    'Comand = Comando al que se le agrega el parametro, es un parametro por refernecia
    'ParameterName = Nombre que va a tener el parametro
    'ParameterType = Tipo de parametro (SqlDbType)
    'CommandParameterDirection = Direccion que  va a tener el parametro
    'Size = Tamaño en bytes que va a tener el comando, por lo general es el mismo que se usa en el query
    'Value = El valor que va a tener el parametro al ejecutarse ante el motor de base de datos, es un parametro opcional; valor por defecto Nothing(null)
    'Return = Nothing
    Private Sub AddParameterWithSize(ByRef Comand As SqlCommand, ByVal ParameterName As String, ByVal ParameterType As SqlDbType, ByVal CommandParameterDirection As ParameterDirection, ByVal Size As Integer, Optional ByVal Value As Object = Nothing)
        Dim myParam As New SqlParameter(ParameterName, ParameterType)
        myParam.Direction = CommandParameterDirection
        myParam.Value = Value
        myParam.Size = Size
        Comand.Parameters.Add(myParam)
    End Sub

End Class
