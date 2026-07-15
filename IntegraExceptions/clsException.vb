Imports DB_Component_V2
Imports System.IO ' for the StreamWriter
Imports System.Text ' for the UnicodeEncoding
Imports System.Drawing.Printing
Imports System.Runtime.InteropServices
Imports System
Imports System.Windows.Forms
Imports System.Reflection
Imports Microsoft.VisualBasic
Imports System.Globalization

Public Class clsException

#Region "Variables"
    Private mstrMessageError As String
    Private mstrUdlFileName As String
    Private objParameters As Collection
    Private objParametersRegistriesDetails As Collection

#End Region

    Public Function SaveException(ByVal ExceptionGen As String, ByVal InnerExceptionGen As String, ByVal MethodGen As String, ByVal ParamGen As String, ByVal ObjGen As String)

        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        'If Me.UdlFileName = "" Then
        '    Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        'End If
        mstrUdlFileName = "BackOffice.udl"
        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objParameters = New Collection

        Dim objectExcepcion As String
        Dim int1 As Integer
        Dim type1 As Type = int1.GetType()
        objectExcepcion = System.Reflection.Assembly.GetCallingAssembly.GetModules()(0).ToString

        Dim Mytyp1e As Type = GetType(clsException)
        Dim Mymethodbase As MethodBase = Mytyp1e.GetMethod(System.Reflection.MethodInfo.GetCurrentMethod.Name)
        Dim Myarray As ParameterInfo() = Mymethodbase.GetParameters
        Dim longitud As Integer
        Dim aux As Integer
        Dim Param As String
        Param = Nothing
        aux = 1
        longitud = Myarray.Length
        Dim Separador = ""
        While aux < longitud
            Param = Param & Separador & (Myarray(aux).Name)
            aux = aux + 1
        End While

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_SaveException"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
        objParameters = New Collection
        AddParameter("@Proyect", DbType.String, objectExcepcion, ParameterDirection.Input)
        AddParameter("@Method", DbType.String, MethodGen, ParameterDirection.Input)
        AddParameter("@Object", DbType.String, ObjGen, ParameterDirection.Input)
        AddParameter("@Message", DbType.String, ExceptionGen, ParameterDirection.Input)
        AddParameter("@Parameters", DbType.String, ParamGen, ParameterDirection.Input)
        AddParameter("@InnerException", DbType.String, InnerExceptionGen, ParameterDirection.Input)

        If objDatabase.ExecuteSP(objParameters) Then
            'MsgBox("Excepcion Guardada", MsgBoxStyle.OkOnly, "")
        End If

        objDatabase = Nothing

    End Function 'Graba una Excepcion Generada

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

    Public Property UdlFileName() As String
        Get
            Return mstrUdlFileName
        End Get
        Set(ByVal Value As String)
            mstrUdlFileName = Value
        End Set
    End Property
End Class
