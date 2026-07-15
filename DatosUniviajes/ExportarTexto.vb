Imports System.IO

Public Class ExportarTexto
#Region "Variables"
    Private strDesde As String
    Private strHasta As String
    Dim strStreamW As Stream
    Dim strStreamWriter As StreamWriter
    Dim dr As DataRow
  Dim NumeroTiquete As String = "                    "
  Dim Clase As String = "    "
    Dim FechaAbierta As String = ""
  Dim CodAerolinea As String = "    "
  Dim CodAgencia As String = "            "
  Dim Nit As String = "            "
  Dim FormaPago As String = "                    "
  Dim NoFactura As String = "                    "
  Dim Valor As String = "                    "
  Dim ValorTotal As String = "                 "
  Dim Orden As String = "                       "
  Dim FechaExpediente As String
  Dim NoVoucher As String = "             "
  Private mstrUdlFileName As String
  Private strCliente As String = "                     "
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
#End Region

    Public Function GeneraArchivo() As Boolean
    Dim strTasa As String = "               "
    Dim strIva As String = "                "
    Dim strOtros As String = "                "
    Dim dtFecha As Date
    Dim strNoTrayectos As String = "        "
        Try
            Dim ds As New DataSet
            Dim dsDatos As New ObtenerDatos
            dsDatos.UdlFileName = mstrUdlFileName

            Dim FilePath As String = "C:\Univiajes.txt"

            'Se abre el archivo y si este no existe se crea
            File.Delete(FilePath)
            strStreamW = File.OpenWrite(FilePath)
            strStreamWriter = New StreamWriter(strStreamW, System.Text.Encoding.UTF8)

            'Se traen los datos que necesitamos para el archivo
            ds = dsDatos.List(Desde, Hasta, Cliente)
      strStreamWriter.Write("INTERFAZ UNIVIAJES")
            strStreamWriter.Write("Fecha: ")
            strStreamWriter.WriteLine(DateTime.Now)



      For Each dr In ds.Tables(0).Rows
        'Obtenemos los datos del dataset

        NumeroTiquete = Mid(CStr(dr("NoTiquete")) & NumeroTiquete, 1, 18)
        Clase = CStr(dr("AirClass")) & " "
        FechaAbierta = CStr(dr("FechaAbierta"))
        CodAerolinea = Mid(CStr(dr("CodAerolinea")) & CodAerolinea, 1, 4)
        CodAgencia = Mid(CStr(dr("CodigoAgencia")) & CodAgencia, 1, 5)
        Nit = Mid(CStr(dr("Nit")) & Nit, 1, 12)
        FormaPago = Mid(CStr(dr("FormaPago")) & FormaPago, 1, 5)
        NoFactura = Mid(CStr(dr("InvoiceNumber")) & NoFactura, 1, 16)
        Valor = Mid((dr("Fare")) & Valor, 1, 10)
        strTasa = Mid(dr("TASA") & strTasa, 1, 10)
        strIva = Mid(dr("IVA") & strIva, 1, 10)
        strOtros = Mid(dr("OTROS") & strOtros, 1, 10)
        ValorTotal = Mid((dr("FareWithTaxes")) & ValorTotal, 1, 10)
        Orden = Mid((dr("ServiceOrder")) & Orden, 1, 8)
        dtFecha = dr("CreationDate")
        FechaExpediente = Mid(CStr(dtFecha.Year) + CStr(dtFecha.Month) + CStr(Format(dtFecha.Day, "00")), 1, 8)
        strNoTrayectos = Mid(CStr(dr("Itinerarios")) & "     ", 1, 4)
        NoVoucher = Mid(CStr(dr("VoucherNumber")) & "          ", 1, 10)

        'Escribimos la línea en el achivo de texto

        strStreamWriter.WriteLine(NumeroTiquete & Clase & FechaAbierta & _
                    CodAerolinea & CodAgencia & Nit & FormaPago & _
                    NoFactura & Valor & strTasa & strIva & strOtros & ValorTotal & Orden & _
                    "                                                                  " & _
                    FechaExpediente & strNoTrayectos & NoVoucher)


        NumeroTiquete = "               " : Clase = "                       "
        FechaAbierta = "                " : CodAerolinea = "                "
        CodAgencia = "                  " : Nit = "                         "
        FormaPago = "                   " : NoFactura = "                   "
        Valor = "                        " : strTasa = "                      "
        strIva = "                       " : strOtros = "                     "
        ValorTotal = "                     " : Orden = "                     "
        FechaExpediente = "                     "
        strNoTrayectos = "                     " : NoVoucher = "                     "

      Next


      strStreamWriter.Close()

      MsgBox("El archivo se generó con éxito" & vbNewLine & "El archivo se encuentra en la ubicacion C:\Univiajes.txt", MsgBoxStyle.Information)
      Return True

    Catch ex As Exception
            strStreamWriter.Close()
            MsgBox(ex.Message)
            Return False
        End Try
    End Function

End Class
