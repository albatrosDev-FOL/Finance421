Imports System
Imports System.Collections.Generic
Imports System.Linq
Imports System.Text
Imports DB_Component_V2
Imports DB_Component_V2.DataBaseCompV2
Imports System.Data.SqlClient

Public Class SupportDateIMUC
    'CLASE PARA LLAMAR LA FECHA DE SOPORTE DE AGENCIA EN FINANCES Y VALIDAR SI AUN TIENE SOPORTE LA AGENCIA O NO Y NO PERMITIRLE HACER NINGUN TIPO DE OPERACIÓN SOLO CONSULTAR'

    Private mstrUDLFile As String = "AutConnection.udl"
    Private oParam As SqlClient.SqlParameter
    Private oParams As Collection

    'METODO PARA EJECUTAR SP Y OBTENER LA FECHA DE VIGENCIA DE FINANCES PARA LA AGENCIA LA CUAL ESTA ENCRIPTADA Y DEVUELVE UN STRING'
    Public Function GetSupportDateAppAgency() As Boolean
        Dim oDatabase As New DataBaseCompV2.clsDbOperation
        Dim appNameDS As Data.DataSet
        Dim supportDate As String


        oDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUDLFile
        oParams = New Collection
        oDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        oDatabase.SPName = "GetSupportDateAppAgency"
        If oDatabase.ExecuteSP() Then
            appNameDS = oDatabase.Dataset
            If Not IsDBNull(oDatabase.Dataset.Tables(0).Rows(0).Item(0)) Then
                supportDate = oDatabase.Dataset.Tables(0).Rows(0).Item(0)
            End If
        End If

        Return DifFDate(supportDate)
    End Function


    Private Function DifFDate(ByVal df As String) As Boolean
        'METODO PARA VALIDAR SI LA FECHA DE SOPORTE DE FINANCES PARA LA AGENCIA ESTA VIGENETE O NO, DE NO ESTARLO DEVUELVE UN FALSE Y SE INHABILITAN LAS OPERACIONES SOLO SE DEJA EN MODO CONSULTA'
        Dim dfE As New Integra_Base.Integra_Base.Encriptar()

        If df = "1/1/1" Then
            Return False
        End If
        Dim dteF As Date = New Date(Convert.ToInt32(dfE.DesEncriptarCadena(df.Split("/")(2))), Convert.ToInt32(dfE.DesEncriptarCadena(df.Split("/")(1))), Convert.ToInt32(dfE.DesEncriptarCadena(df.Split("/")(0))))
        If DateDiff(DateInterval.Day, dteF, Now.Date) >= 0 Then
            Return False
        Else
            Return True
        End If
    End Function
End Class
