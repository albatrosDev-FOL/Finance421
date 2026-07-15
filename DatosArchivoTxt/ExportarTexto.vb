Imports System.IO

Public Class ExportarTexto
#Region "Variables"
    Private strDesde As String
    Private strHasta As String
    Dim strStreamW As Stream
    Dim strStreamWriter As StreamWriter
    Dim dr As DataRow
    Dim RifAgencia As String
    Dim AñoMes As String
    Dim FechaFac As String
    Dim Constante As String
    Dim ValorConstante As String
    Dim RifProveedor As String
    Dim NoFactura As String
    Dim NoControl As String
    Dim ValorFactura As String
    Dim Base As String
    Dim VlrIva As String
    Dim VlrOtrosExcentos As String
    Dim ValorRetencion As String
    Dim Comprobante As String
    Private mstrUdlFileName As String
    Private strCliente As String
    Private Iva As String
    Private strSeparator As String
    Private strFileName As String

    '------------ArchivoPleasure----------
    Private NomCliente As String
    Private DocumenNumber As String
    Private InvoiceNumber As String
    Private InvoiceDate As String
    Private Fare As String
    Private Proveedor As String



#End Region

#Region "Propiedades"
    Public Property Desde()
        Get
            Return strDesde
        End Get
        Set(ByVal Value)
            strDesde = Value
        End Set
    End Property
    Public Property Hasta()
        Get
            Return strHasta
        End Get
        Set(ByVal Value)
            strHasta = Value
        End Set
    End Property
    Public Property Cliente()
        Get
            Return strCliente
        End Get
        Set(ByVal Value)
            strCliente = Value
        End Set
    End Property
    Public Property UdlFileName()
        Get
            Return mstrUdlFileName
        End Get
        Set(ByVal Value)
            mstrUdlFileName = Value
        End Set
    End Property
    Public Property Separator()
        Get
            Return strSeparator
        End Get
        Set(ByVal Value)
            strSeparator = Value
        End Set
    End Property

    Public Property FileName()
        Get
            Return strFileName
        End Get
        Set(ByVal Value)
            strFileName = Value
        End Set
    End Property

#End Region

    Public Function GenerararchivoTxt() As Boolean
        Dim strTasa As String = "               "
        Dim strIva As String = "                "
        Dim strOtros As String = "                "
        Dim dtFecha As Date
        Dim strNoTrayectos As String = "        "
        Try
            Dim ds As New DataSet
            Dim dsDatos As New ObtenerDatos
            Dim FilePath As String = "C:\Iva\ArchivoTXT.txt"

            dsDatos.UdlFileName = mstrUdlFileName

            ' Actualizado 04/08/2008. Andrés Argüelles. Se valida que exista el directorio definido en la ruta del archivo
            ' En caso contrario se crea para evitar inconvenientes en su creación
            If Not Directory.Exists(Left(FilePath, 6)) Then
                Directory.CreateDirectory(Left(FilePath, 6))
            End If
            ' Fin Actualizado 04/08/2008
            'Se abre el archivo y si este no existe se crea
            File.Delete(FilePath)
            strStreamW = File.OpenWrite(FilePath)
            strStreamWriter = New StreamWriter(strStreamW, System.Text.Encoding.UTF8)

            'Se traen los datos que necesitamos para el archivo
            ds = dsDatos.List(Desde, Hasta)
            Dim sb As New System.Text.StringBuilder

       
            For Each dr In ds.Tables(0).Rows
                'Obtenemos los datos del dataset
                RifAgencia = Mid(CStr(dr("RifAgencia")) & RifAgencia, 1, 10) + vbTab
                AñoMes = CStr(dr("AñoMes")) + vbTab
                FechaFac = CStr(dr("FechaFac")) + vbTab
                Constante = Mid(CStr(dr("Constante")) & Constante, 1, 1) + vbTab
                ValorConstante = Mid(CStr(dr("ValorConstante")) & ValorConstante, 1, 2) + vbTab
                RifProveedor = Mid(CStr(dr("RifProveedor")) & RifProveedor, 1, 10) + vbTab
                NoFactura = Mid(CStr(dr("NoFactura")) & NoFactura, 1, 20) + vbTab
                NoControl = Mid(CStr(dr("NoControl")) & NoControl, 1, 20) + vbTab
                ValorFactura = Mid((dr("ValorFactura")) & ValorFactura, 1, 15) + vbTab
                Base = Mid(dr("Base") & Base, 1, 15) + vbTab
                VlrIva = Mid(dr("VlrIva") & VlrIva, 1, 15) + vbTab + "0" + vbTab
                Comprobante = Mid((dr("Comprobante")) & Comprobante, 1, 14) + vbTab
                VlrOtrosExcentos = Mid(dr("VlrOtrosExcentos") & VlrOtrosExcentos, 1, 15) + vbTab
                Iva = Mid((dr("Iva")) & Iva, 1, 5) + vbTab + "0"
                'ValorRetencion = Mid((dr("ValorRetencion")) & ValorRetencion, 1, 15) + vbTab

                ''Escribimos la línea en el achivo de texto
                strStreamWriter.WriteLine(RifAgencia & AñoMes & FechaFac & _
                             Constante & ValorConstante & RifProveedor & NoFactura & _
                             NoControl & ValorFactura & Base & VlrIva & Comprobante & VlrOtrosExcentos & Iva)


                RifAgencia = ""
                AñoMes = ""
                FechaFac = ""
                Constante = ""
                ValorConstante = ""
                RifProveedor = ""
                NoFactura = ""
                NoControl = ""
                ValorFactura = ""
                Base = ""
                VlrIva = ""
                VlrOtrosExcentos = ""
                ValorRetencion = ""
                Comprobante = ""
                Iva = ""
            Next

            strStreamWriter.Close()

            MsgBox("El archivo se generó con éxito" & vbNewLine & "El archivo se encuentra en la ubicacion C:\IVA\ArchivoTXT.txt", MsgBoxStyle.Information)
            Return True
        Catch ex As Exception
            strStreamWriter.Close()
            MsgBox(ex.Message)
            Return False
        End Try

    End Function


    Public Function FileTxtMovCountable() As Boolean
        Try
            Dim ds As New DataSet
            Dim dsDatos As New ObtenerDatos
            Dim FilePath As String = "Mis documentos\MovContable.txt"

            FilePath = Me.FileName

            dsDatos.UdlFileName = mstrUdlFileName

            File.Delete(FilePath)
            strStreamW = File.OpenWrite(FilePath)
            strStreamWriter = New StreamWriter(strStreamW, System.Text.Encoding.UTF8)

            'Se traen los datos que necesitamos para el archivo
            ds = dsDatos.ListFileCountble(Desde, Hasta)
            Dim sb As New System.Text.StringBuilder


            For Each dr In ds.Tables(0).Rows
                'Obtenemos los datos del dataset
                sb.Append(CStr(dr("DocumentID")) + Me.Separator)
                sb.Append(dr("DocumentName") + Me.Separator)
                sb.Append(dr("DocumentNumber") + Me.Separator)
                sb.Append(dr("Date") + Me.Separator)
                sb.Append(dr("Account") + Me.Separator)
                sb.Append(dr("AccountName") + Me.Separator)
                sb.Append(dr("Nit") + Me.Separator)
                sb.Append(dr("ThirdPartyName") + Me.Separator)
                sb.Append(dr("CenterCostName") + Me.Separator)
                sb.Append(dr("MovementType") + Me.Separator)
                sb.Append(CStr(dr("Value")) + Me.Separator)
                sb.Append(CStr(dr("Base")) + Me.Separator)
                sb.Append(dr("Detail") + Me.Separator)
                sb.Append(dr("Oficina") + Me.Separator)
                sb.Append(vbCrLf)


            Next
            strStreamWriter.Write(sb.ToString())
            strStreamWriter.Close()

            MsgBox("El archivo se generó con éxito" & vbNewLine & "El archivo se encuentra en la ubicacion  " & FilePath, MsgBoxStyle.Information)
            Return True
        Catch ex As Exception
            strStreamWriter.Close()
            MsgBox(ex.Message)
            Return False
        End Try
    End Function



    Public Function GenerararchivoTxtPLE() As Boolean
        Dim strTasa As String = "               "
        Dim strIva As String = "                "
        Dim strOtros As String = "                "
        Dim dtFecha As String
        Dim strNoTrayectos As String = "        "
        Dim FechaFile As String
        Dim strMonth As String
        Dim strDay As String
        Dim strYear As String
        strMonth = Now.Month
        strDay = Now.Day
        strYear = Now.Year

        Try

            Dim ds As New DataSet
            Dim dsDatos As New ObtenerDatos
            Dim FilePath As String = "C:\ArchivosPlanos\InfCliente" & strYear & strMonth & strDay & ".txt"

            'Dim FilePath As String = "C:\ArchivosPlanos\InfClientes.txt"

            dsDatos.UdlFileName = mstrUdlFileName

            'Se abre el archivo y si este no existe se crea
            File.Delete(FilePath)
            strStreamW = File.OpenWrite(FilePath)
            strStreamWriter = New StreamWriter(strStreamW, System.Text.Encoding.UTF8)

            'Se traen los datos que necesitamos para el archivo
            ds = dsDatos.ListFilePLE(Desde, Hasta)

            For Each dr In ds.Tables(0).Rows
                'Obtenemos los datos del dataset
                NomCliente = Trim(dr("Cliente")) + ";"
                DocumenNumber = dr("DocumentNumber") + ";"
                InvoiceNumber = dr("InvoiceNumber") + ";"
                InvoiceDate = dr("InvoiceDate") + ";"
                Fare = CStr(dr("Fare")) + ";"
                Proveedor = dr("Proveedor") + ";"

                ''Escribimos la línea en el achivo de texto
                strStreamWriter.WriteLine(NomCliente & DocumenNumber & InvoiceNumber & _
                             InvoiceDate & Fare & Proveedor)

                NomCliente = ""
                DocumenNumber = ""
                InvoiceNumber = ""
                InvoiceDate = ""
                Fare = ""
                Proveedor = ""

            Next

            strStreamWriter.Close()

            MsgBox("El archivo se generó con éxito" & vbNewLine & "El archivo se encuentra en la ubicacion" & FilePath, MsgBoxStyle.Information)
            Return True
        Catch ex As Exception
            strStreamWriter.Close()
            MsgBox(ex.Message)
            Return False
        End Try

    End Function


End Class
