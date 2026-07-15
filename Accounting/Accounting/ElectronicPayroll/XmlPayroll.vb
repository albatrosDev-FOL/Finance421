Public Class XmlPayroll

    Public xmlDatosHeader As String
    Public dsxmlpayroll As DataSet

    Private getxmlPayrollFull As String
    Private xmlDatosGenerales As String
    Private xmlDatosEmpleador As String
    Private xmlDatosTrabajador As String
    Private xmlDatosFormaPago As String
    Private xmlDatosDevengados As String
    Private xmlDatosDeduciones As String
    Private xmlDatosFooter As String
    Private ReemplazandoPredecesor As String



    Private xmlBasico As String
    Private xmlTransporte As String
    Private xmlHENs As String
    Private xmlHRNs As String
    Private xmlHEDs As String
    Private xmlHEDDFs As String
    Private xmlHRDDFs As String
    Private xmlHENDFs As String
    Private xmlHRNDFs As String
    Private xmlVacaciones As String
    Private xmlPrimas As String
    Private xmlCesantias As String
    Private xmlIncapacidades As String
    Private xmlLicencias As String
    Private xmlBonificaciones As String
    Private xmlAuxilios As String
    Private xmlHuelgasLegales As String
    Private xmlOtrosConceptos As String
    Private xmlCompensaciones As String
    Private xmlBonoEPCTVs As String
    Private xmlComisiones As String
    Private xmlPagosTerceros As String
    Private xmlAnticipos As String
    Private xmlDotacion As String
    Private xmlApoyoSost As String
    Private xmlTeletrabajo As String
    Private xmlBonifRetiro As String
    Private xmlIndemnizacion As String
    Private xmlReintegro As String

    ''xml deduciones
    Private xmlSalud As String
    Private xmlFondoPension As String
    Private xmlFondoSP As String
    Private xmlSindicatos As String
    Private xmlSanciones As String
    Private xmlLibranzas As String
    Private xmlPagosTercerosd As String
    Private xmlAnticiposd As String
    Private xmlOtrasDeducciones As String
    Private xmlPensionVoluntaria As String
    Private xmlRetencionFuente As String
    Private xmlAFC As String
    Private xmlCooperativa As String
    Private xmlEmbargoFiscal As String
    Private xmlPlanComplementarios As String
    Private xmlEducacion As String
    Private xmlReintegrod As String
    Private xmlDeuda As String




#Region "Properties"


    Public Property strgetxmlPayrollfull() As String
        Get
            Return getxmlPayrollFull
        End Get
        Set(ByVal Value As String)
            getxmlPayrollFull = Value
        End Set
    End Property





#End Region


    Public Sub getxmlPayroll(ByVal typePayroll As Integer)

        Try

            Call XmlHeadPayroll(typePayroll)

            ''XML DATOS NOMINA PADRE
            If (typePayroll = 1) Then
                Call DatosNominaAnterior()
            End If


            ''XML DATOS GENERALES
            Call GetxmlDatosGenerales(typePayroll)

            ''XML DATOS EMPLEADOR
            Call GetxmlDatosEmpleador()

            ''XML DATOS TRABAJADOR
            Call GetxmlDatosTrabajador()

            ''XML DATOS FORMA PAGO
            Call GetxmlDatosFormaPago()

            ''XML DATOS DEVENGADOS
            Call GetxmlDatosDevengados()

            ''XML DATOS DEDUCIONES
            Call GetxmlDatosDeduciones()

            Call xmlfooter(typePayroll)

            If (typePayroll = 0) Then
                getxmlPayrollFull = xmlDatosHeader + xmlDatosGenerales + "" + xmlDatosEmpleador + "" + xmlDatosTrabajador + "" + xmlDatosFormaPago + xmlDatosDevengados + xmlDatosDeduciones + xmlDatosFooter
            Else
                getxmlPayrollFull = xmlDatosHeader + "" + ReemplazandoPredecesor + xmlDatosGenerales + "" + xmlDatosEmpleador + "" + xmlDatosTrabajador + "" + xmlDatosFormaPago + xmlDatosDevengados + xmlDatosDeduciones + xmlDatosFooter
            End If


        Catch ex As Exception
            MsgBox("Error al generar xml " & ex.Message)
        End Try

    End Sub


    Private Sub XmlHeadPayroll(ByVal typePayroll As Integer)

        If typePayroll = 0 Then
            xmlDatosHeader = "<NominaIndividual xmlns='dian:gov:co:facturaelectronica:NominaIndividual' xmlns:xs='http://www.w3.org/2001/XMLSchema-instance' xmlns:ds='http://www.w3.org/2000/09/xmldsig#' xmlns:ext='urn:oasis:names:specification:ubl:schema:xsd:CommonExtensionComponents-2' xmlns:xades='http://uri.etsi.org/01903/v1.3.2#' xmlns:xades141='http://uri.etsi.org/01903/v1.4.1#' xmlns:xsi='http://www.w3.org/2001/XMLSchema-instance' SchemaLocation='' xsi:schemaLocation='dian:gov:co:facturaelectronica:NominaIndividual NominaIndividualElectronicaXSD.xsd'>
    <ext:UBLExtensions>
        <ext:UBLExtension>
            <ext:ExtensionContent></ext:ExtensionContent>
        </ext:UBLExtension>
    </ext:UBLExtensions>
<Novedad CUNENov='A'>false</Novedad>"
        Else
            xmlDatosHeader = "<NominaIndividualDeAjuste xmlns='dian:gov:co:facturaelectronica:NominaIndividualDeAjuste' xmlns:xs='http://www.w3.org/2001/XMLSchema-instance' xmlns:ds='http://www.w3.org/2000/09/xmldsig#' xmlns:ext='urn:oasis:names:specification:ubl:schema:xsd:CommonExtensionComponents-2' xmlns:xades='http://uri.etsi.org/01903/v1.3.2#' xmlns:xades141='http://uri.etsi.org/01903/v1.4.1#' xmlns:xsi='http://www.w3.org/2001/XMLSchema-instance' SchemaLocation='' xsi:schemaLocation='dian:gov:co:facturaelectronica:NominaIndividualDeAjuste NominaIndividualDeAjusteElectronicaXSD.xsd'>
    <ext:UBLExtensions>
        <ext:UBLExtension>
            <ext:ExtensionContent></ext:ExtensionContent>
        </ext:UBLExtension>
    </ext:UBLExtensions>
    <TipoNota>1</TipoNota>
    <Reemplazar>"
        End If

    End Sub

    Private Sub DatosNominaAnterior()
        If dsxmlpayroll.Tables(6).Rows.Count > 0 Then
            ReemplazandoPredecesor = "<ReemplazandoPredecesor NumeroPred='" + dsxmlpayroll.Tables(6).Rows(0).Item("NumeroPred").ToString() + "' CUNEPred='" + dsxmlpayroll.Tables(6).Rows(0).Item("CUNEPred").ToString() + "' FechaGenPred='" + dsxmlpayroll.Tables(6).Rows(0).Item("FechaGenPred").ToString() + "'/>"
        End If
    End Sub


    Private Sub GetxmlDatosGenerales(ByVal typePayroll As Integer)

        If dsxmlpayroll.Tables(0).Rows.Count > 0 Then

            If typePayroll = 0 Then
                xmlDatosGenerales = "<Periodo FechaIngreso='" + dsxmlpayroll.Tables(0).Rows(0).Item("FechaIngreso").ToString() + "' FechaLiquidacionInicio='" + dsxmlpayroll.Tables(0).Rows(0).Item("FechaLiquidacionInicio").ToString() + "' FechaLiquidacionFin='" + dsxmlpayroll.Tables(0).Rows(0).Item("FechaLiquidacionFin").ToString() + "' TiempoLaborado='5430' FechaGen='" + dsxmlpayroll.Tables(0).Rows(0).Item("FechaGen").ToString() + "' />
    <NumeroSecuenciaXML CodigoTrabajador='" + dsxmlpayroll.Tables(0).Rows(0).Item("CodigoTrabajador").ToString() + "' Prefijo='" + dsxmlpayroll.Tables(0).Rows(0).Item("Prefijo").ToString() + "' Consecutivo='" + dsxmlpayroll.Tables(0).Rows(0).Item("Consecutivo").ToString() + "' Numero='" + dsxmlpayroll.Tables(0).Rows(0).Item("Numero").ToString() + "' />
    <LugarGeneracionXML Pais='" + dsxmlpayroll.Tables(0).Rows(0).Item("Pais").ToString() + "' DepartamentoEstado='" + dsxmlpayroll.Tables(0).Rows(0).Item("DepartamentoEstado").ToString() + "' MunicipioCiudad='" + dsxmlpayroll.Tables(0).Rows(0).Item("MunicipioCiudad").ToString() + "' Idioma='es' />
    <ProveedorXML RazonSocial='INNAPSIS APPFLOW SAS' NIT='900738794' DV='2' SoftwareID='d3f5913e-66cb-45eb-bdbe-65de6152511c' SoftwareSC='' />
    <CodigoQR></CodigoQR>
    <InformacionGeneral Version='V1.0: Documento Soporte de Pago de Nómina Electrónica' Ambiente='" + dsxmlpayroll.Tables(0).Rows(0).Item("Ambiente").ToString() + "' TipoXML='102' CUNE='' EncripCUNE='' FechaGen='" + dsxmlpayroll.Tables(0).Rows(0).Item("fechaEnvio").ToString() + "' HoraGen='" + dsxmlpayroll.Tables(0).Rows(0).Item("HoraEnvio").ToString() + "-05:00' PeriodoNomina='" + dsxmlpayroll.Tables(0).Rows(0).Item("PeriodoNomina").ToString() + "' TipoMoneda='COP' TRM='0' />"

            Else
                xmlDatosGenerales = "<Periodo FechaIngreso='" + dsxmlpayroll.Tables(0).Rows(0).Item("FechaIngreso").ToString() + "' FechaLiquidacionInicio='" + dsxmlpayroll.Tables(0).Rows(0).Item("FechaLiquidacionInicio").ToString() + "' FechaLiquidacionFin='" + dsxmlpayroll.Tables(0).Rows(0).Item("FechaLiquidacionFin").ToString() + "' TiempoLaborado='5430' FechaGen='" + dsxmlpayroll.Tables(0).Rows(0).Item("FechaGen").ToString() + "' />
    <NumeroSecuenciaXML CodigoTrabajador='" + dsxmlpayroll.Tables(0).Rows(0).Item("CodigoTrabajador").ToString() + "' Prefijo='" + dsxmlpayroll.Tables(0).Rows(0).Item("Prefijo").ToString() + "' Consecutivo='" + dsxmlpayroll.Tables(0).Rows(0).Item("Consecutivo").ToString() + "' Numero='" + dsxmlpayroll.Tables(0).Rows(0).Item("Numero").ToString() + "' />
    <LugarGeneracionXML Pais='" + dsxmlpayroll.Tables(0).Rows(0).Item("Pais").ToString() + "' DepartamentoEstado='" + dsxmlpayroll.Tables(0).Rows(0).Item("DepartamentoEstado").ToString() + "' MunicipioCiudad='" + dsxmlpayroll.Tables(0).Rows(0).Item("MunicipioCiudad").ToString() + "' Idioma='es' />
    <ProveedorXML RazonSocial='' NIT = '' DV = '' SoftwareID = '' SoftwareSC=''/>
    <CodigoQR></CodigoQR>
    <InformacionGeneral Version='V1.0: Documento Soporte de Pago de Nómina Electrónica' Ambiente='" + dsxmlpayroll.Tables(0).Rows(0).Item("Ambiente").ToString() + "' TipoXML='102' CUNE='' EncripCUNE='' FechaGen='" + dsxmlpayroll.Tables(0).Rows(0).Item("fechaEnvio").ToString() + "' HoraGen='" + dsxmlpayroll.Tables(0).Rows(0).Item("HoraEnvio").ToString() + "-05:00' PeriodoNomina='" + dsxmlpayroll.Tables(0).Rows(0).Item("PeriodoNomina").ToString() + "' TipoMoneda='COP' TRM='0' />"

            End If

        End If


    End Sub


    Private Sub GetxmlDatosEmpleador()

        If dsxmlpayroll.Tables(1).Rows.Count > 0 Then

            xmlDatosEmpleador = "<Empleador RazonSocial='" + dsxmlpayroll.Tables(1).Rows(0).Item("RazonSocial").ToString() + "' NIT='" + dsxmlpayroll.Tables(1).Rows(0).Item("NIT").ToString() + "' DV='" + dsxmlpayroll.Tables(1).Rows(0).Item("DV").ToString() + "' Pais='" + dsxmlpayroll.Tables(1).Rows(0).Item("Pais").ToString() + "' DepartamentoEstado='" + dsxmlpayroll.Tables(1).Rows(0).Item("DepartamentoEstado").ToString() + "' MunicipioCiudad='" + dsxmlpayroll.Tables(1).Rows(0).Item("MunicipioCiudad").ToString() + "' Direccion='" + dsxmlpayroll.Tables(1).Rows(0).Item("Direccion").ToString() + "' />"

        End If
    End Sub

    Public Sub GetxmlDatosTrabajador()

        If dsxmlpayroll.Tables(2).Rows.Count > 0 Then

            xmlDatosTrabajador = "<Trabajador TipoDocumento='" + dsxmlpayroll.Tables(2).Rows(0).Item("TipoDocumento").ToString() + "' NumeroDocumento='" + dsxmlpayroll.Tables(2).Rows(0).Item("NumeroDocumento").ToString() + "' PrimerApellido='" + dsxmlpayroll.Tables(2).Rows(0).Item("PrimerApellido").ToString() + "' SegundoApellido='" + dsxmlpayroll.Tables(2).Rows(0).Item("SegundoApellido").ToString() + "' PrimerNombre='" + dsxmlpayroll.Tables(2).Rows(0).Item("PrimerNombre").ToString() + "' OtrosNombres='" + dsxmlpayroll.Tables(2).Rows(0).Item("OtrosNombres").ToString() + "' TipoTrabajador='" + dsxmlpayroll.Tables(2).Rows(0).Item("TipoTrabajador").ToString() + "' SubTipoTrabajador='" + dsxmlpayroll.Tables(2).Rows(0).Item("SubTipoTrabajador").ToString() + "' AltoRiesgoPension='" + dsxmlpayroll.Tables(2).Rows(0).Item("AltoRiesgoPension").ToString() + "' LugarTrabajoPais='" + dsxmlpayroll.Tables(2).Rows(0).Item("LugarTrabajoPais").ToString() + "' LugarTrabajoDepartamentoEstado='" + dsxmlpayroll.Tables(2).Rows(0).Item("LugarTrabajoDepartamentoEstado").ToString() + "' LugarTrabajoMunicipioCiudad='" + dsxmlpayroll.Tables(2).Rows(0).Item("LugarTrabajoMunicipioCiudad").ToString() + "' LugarTrabajoDireccion='" + dsxmlpayroll.Tables(2).Rows(0).Item("LugarTrabajoDireccion").ToString() + "' SalarioIntegral='" + dsxmlpayroll.Tables(2).Rows(0).Item("SalarioIntegral").ToString() + "' TipoContrato='" + dsxmlpayroll.Tables(2).Rows(0).Item("TipoContrato").ToString() + "' Sueldo='" + dsxmlpayroll.Tables(2).Rows(0).Item("Sueldo").ToString() + "' />"

        End If
    End Sub

    Private Sub GetxmlDatosFormaPago()
        If dsxmlpayroll.Tables(3).Rows.Count > 0 Then

            xmlDatosFormaPago = "<Pago Forma='" + dsxmlpayroll.Tables(3).Rows(0).Item("Forma").ToString() + "' Metodo='" + dsxmlpayroll.Tables(3).Rows(0).Item("Metodo").ToString() + "' Banco='" + dsxmlpayroll.Tables(3).Rows(0).Item("Banco").ToString() + "' TipoCuenta='" + dsxmlpayroll.Tables(3).Rows(0).Item("TipoCuenta").ToString() + "' NumeroCuenta='" + dsxmlpayroll.Tables(3).Rows(0).Item("NumeroCuenta").ToString() + "' />
                            <FechasPagos><FechaPago>" + dsxmlpayroll.Tables(0).Rows(0).Item("Fechapago").ToString() + "</FechaPago></FechasPagos>"

        End If
    End Sub

    Private Sub GetxmlDatosDevengados()

        If dsxmlpayroll.Tables(4).Rows.Count > 0 Then

            For Each item As DataRow In dsxmlpayroll.Tables(4).Rows

                If item("EtiquetaP").ToString() = "Basico" Then
                    xmlBasico = "<Basico DiasTrabajados='" + item("Cantidad").ToString() + "' SueldoTrabajado='" + item("valor").ToString() + "'/>"
                End If

                If item("EtiquetaP").ToString() = "Transporte" Then
                    If item("EtiquetaH").ToString() = "AuxilioTransporte" Then
                        xmlTransporte = xmlTransporte + "AuxilioTransporte='" + item("valor").ToString() + "'"
                    End If
                    If item("EtiquetaH").ToString() = "ViaticoManutAlojS" Then
                        xmlTransporte = xmlTransporte + "ViaticoManutAlojS='" + item("valor").ToString() + "'"
                    End If
                    If item("EtiquetaH").ToString() = "ViaticoManutAlojNS" Then
                        xmlTransporte = xmlTransporte + "ViaticoManutAlojNS='" + item("valor").ToString() + "'"
                    End If
                End If

                If item("EtiquetaP").ToString() = "HEDs" Then
                    xmlHEDs = xmlHEDs + "<HED HoraInicio = '" + item("fechaIni").ToString() + "T" + item("horaIni").ToString() + ":00:00' HoraFin = '" + item("fechaFin").ToString() + "T" + item("horaFin").ToString() + ":00:00' Cantidad = '" + item("Cantidad").ToString() + "' Porcentaje = '" + item("Ids").ToString() + "' Pago = '" + item("valor").ToString() + "' />"
                End If

                If item("EtiquetaP").ToString() = "HENs" Then
                    xmlHENs = xmlHENs + "<HEN HoraInicio = '" + item("fechaIni").ToString() + "T" + item("horaIni").ToString() + ":00:00' HoraFin = '" + item("fechaFin").ToString() + "T" + item("horaFin").ToString() + ":00:00' Cantidad = '" + item("Cantidad").ToString() + "' Porcentaje = '" + item("Ids").ToString() + "' Pago = '" + item("valor").ToString() + "' />"
                End If

                If item("EtiquetaP").ToString() = "HRNs" Then
                    xmlHRNs = xmlHRNs + "<HRN HoraInicio = '" + item("fechaIni").ToString() + "T" + item("horaIni").ToString() + ":00:00' HoraFin = '" + item("fechaFin").ToString() + "T" + item("horaFin").ToString() + ":00:00' Cantidad = '" + item("Cantidad").ToString() + "' Porcentaje = '" + item("Ids").ToString() + "' Pago = '" + item("valor").ToString() + "' />"
                End If

                If item("EtiquetaP").ToString() = "HEDDFs" Then
                    xmlHEDDFs = xmlHEDDFs + "<HEDDF HoraInicio = '" + item("fechaIni").ToString() + "T" + item("horaIni").ToString() + ":00:00' HoraFin = '" + item("fechaFin").ToString() + "T" + item("horaFin").ToString() + ":00:00' Cantidad = '" + item("Cantidad").ToString() + "' Porcentaje = '" + item("Ids").ToString() + "' Pago = '" + item("valor").ToString() + "' />"
                End If

                If item("EtiquetaP").ToString() = "HRDDFs" Then
                    xmlHRDDFs = xmlHRDDFs + "<HRDDF HoraInicio = '" + item("fechaIni").ToString() + "T" + item("horaIni").ToString() + ":00:00' HoraFin = '" + item("fechaFin").ToString() + "T" + item("horaFin").ToString() + ":00:00' Cantidad = '" + item("Cantidad").ToString() + "' Porcentaje = '" + item("Ids").ToString() + "' Pago = '" + item("valor").ToString() + "' />"
                End If

                If item("EtiquetaP").ToString() = "HENDFs" Then
                    xmlHENDFs = xmlHENDFs + "<HENDF HoraInicio = '" + item("fechaIni").ToString() + "T" + item("horaIni").ToString() + ":00:00' HoraFin = '" + item("fechaFin").ToString() + "T" + item("horaFin").ToString() + ":00:00' Cantidad = '" + item("Cantidad").ToString() + "' Porcentaje = '" + item("Ids").ToString() + "' Pago = '" + item("valor").ToString() + "' />"
                End If

                If item("EtiquetaP").ToString() = "HRNDFs" Then
                    xmlHRNDFs = xmlHRNDFs + "<HRNDF HoraInicio = '" + item("fechaIni").ToString() + "T" + item("horaIni").ToString() + ":00:00' HoraFin = '" + item("fechaFin").ToString() + "T" + item("horaFin").ToString() + ":00:00' Cantidad = '" + item("Cantidad").ToString() + "' Porcentaje = '" + item("Ids").ToString() + "' Pago = '" + item("valor").ToString() + "' />"
                End If

                If item("EtiquetaP").ToString() = "Vacaciones" Then
                    If item("EtiquetaH").ToString() = "VacacionesComunes" Then
                        xmlVacaciones = xmlVacaciones + "<VacacionesComunes FechaInicio='" + item("fechaIni").ToString() + "' FechaFin='" + item("fechaFin").ToString() + "' Cantidad='" + item("Cantidad").ToString() + "' Pago='" + item("valor").ToString() + "'/>"
                    End If
                    If item("EtiquetaH").ToString() = "VacacionesCompensadas" Then
                        xmlVacaciones = xmlVacaciones + "<VacacionesCompensadas Cantidad='" + item("Cantidad").ToString() + "' Pago='" + item("valor").ToString() + "'/>"
                    End If
                End If

                If item("EtiquetaP").ToString() = "Primas" Then
                    If item("EtiquetaH").ToString() = "Pago" Then
                        xmlPrimas = xmlPrimas + "Cantidad'" + item("Cantidad").ToString() + "' Pago='" + item("valor").ToString() + "'"
                    End If
                    If item("EtiquetaH").ToString() = "PagoNS" Then
                        xmlPrimas = xmlPrimas + "PagoNS='" + item("valor").ToString() + "'"
                    End If
                End If

                If item("EtiquetaP").ToString() = "Cesantias" Then
                    If item("EtiquetaH").ToString() = "Pago" Then
                        xmlCesantias = xmlCesantias + "Pago'" + item("valor").ToString() + "' Porcentaje='" + item("porcentaje").ToString() + "'"
                    End If
                    If item("EtiquetaH").ToString() = "PagoIntereses" Then
                        xmlCesantias = xmlCesantias + "PagoIntereses='" + item("valor").ToString() + "'"
                    End If
                End If

                If item("EtiquetaP").ToString() = "Incapacidades" Then
                    xmlIncapacidades = xmlIncapacidades + "<Incapacidad FechaInicio = '" + item("fechaIni").ToString() + "'FechaFin = '" + item("fechaFin").ToString() + "' Cantidad = '" + item("Cantidad").ToString() + "' Tipo = '" + item("Ids").ToString() + "' Pago = '" + item("valor").ToString() + "' />"
                End If


                If item("EtiquetaP").ToString() = "Licencias" Then
                    If item("EtiquetaH").ToString() = "LicenciaMP" Then
                        xmlLicencias = xmlLicencias + "<LicenciaMP FechaInicio='" + item("fechaIni").ToString() + "' FechaFin='" + item("fechaFin").ToString() + "' Cantidad='" + item("Cantidad").ToString() + "' Pago='" + item("valor").ToString() + "'/>"
                    End If
                    If item("EtiquetaH").ToString() = "LicenciaR" Then
                        xmlLicencias = xmlLicencias + "<LicenciaR FechaInicio='" + item("fechaIni").ToString() + "' FechaFin='" + item("fechaFin").ToString() + "' Cantidad='" + item("Cantidad").ToString() + "' Pago='" + item("valor").ToString() + "'/>"
                    End If
                    If item("EtiquetaH").ToString() = "<LicenciaNR" Then
                        xmlLicencias = xmlLicencias + "<LicenciaNR FechaInicio='" + item("fechaIni").ToString() + "' FechaFin='" + item("fechaFin").ToString() + "' Cantidad='" + item("Cantidad").ToString() + "'/>"
                    End If
                End If

                If item("EtiquetaP").ToString() = "Bonificaciones" Then
                    If item("EtiquetaH").ToString() = "BonificacionS" Then
                        xmlBonificaciones = xmlBonificaciones + "BonificacionS='" + item("valor").ToString() + "' "
                    End If
                    If item("EtiquetaH").ToString() = "BonificacionNS" Then
                        xmlBonificaciones = xmlBonificaciones + "BonificacionNS='" + item("valor").ToString() + "' "
                    End If
                End If

                If item("EtiquetaP").ToString() = "Auxilios" Then
                    If item("EtiquetaH").ToString() = "AuxilioS" Then
                        xmlAuxilios = xmlAuxilios + "AuxilioS='" + item("valor").ToString() + "' "
                    End If
                    If item("EtiquetaH").ToString() = "AuxilioNS" Then
                        xmlAuxilios = xmlAuxilios + "AuxilioNS='" + item("valor").ToString() + "' "
                    End If
                End If

                If item("EtiquetaP").ToString() = "HuelgasLegales" Then
                    xmlHuelgasLegales = xmlHuelgasLegales + "<HuelgaLegal FechaInicio = '" + item("fechaIni").ToString() + "'FechaFin = '" + item("fechaFin").ToString() + "' Cantidad = '" + item("Cantidad").ToString() + "' />"
                End If


                If item("EtiquetaP").ToString() = "OtrosConceptos" Then
                    If item("EtiquetaH").ToString() = "ConceptoS" Then
                        xmlOtrosConceptos = xmlOtrosConceptos + "DescripcionConcepto='" + item("concepto").ToString() + "' ConceptoS='" + item("valor").ToString() + "' "
                    End If
                    If item("EtiquetaH").ToString() = "ConceptoNS" Then
                        xmlOtrosConceptos = xmlOtrosConceptos + "ConceptoNS='" + item("valor").ToString() + "' "
                    End If
                End If

                If item("EtiquetaP").ToString() = "Compensaciones" Then
                    If item("EtiquetaH").ToString() = "CompensacionO" Then
                        xmlCompensaciones = xmlCompensaciones + "CompensacionO='" + item("valor").ToString() + "' "
                    End If
                    If item("EtiquetaH").ToString() = "CompensacionE" Then
                        xmlCompensaciones = xmlCompensaciones + "CompensacionE='" + item("valor").ToString() + "' "
                    End If
                End If

                If item("EtiquetaP").ToString() = "BonoEPCTVs" Then
                    If item("EtiquetaH").ToString() = "PagoS" Then
                        xmlBonoEPCTVs = xmlBonoEPCTVs + "PagoNS='" + item("valor").ToString() + "' "
                    End If
                    If item("EtiquetaH").ToString() = "PagoNS" Then
                        xmlBonoEPCTVs = xmlBonoEPCTVs + "PagoNS='" + item("valor").ToString() + "' "
                    End If
                    If item("EtiquetaH").ToString() = "PagoAlimentacionS" Then
                        xmlBonoEPCTVs = xmlBonoEPCTVs + "PagoAlimentacionS='" + item("valor").ToString() + "' "
                    End If
                    If item("EtiquetaH").ToString() = "PagoAlimentacionNS" Then
                        xmlBonoEPCTVs = xmlBonoEPCTVs + "PagoAlimentacionNS='" + item("valor").ToString() + "' "
                    End If
                End If

                If item("EtiquetaP").ToString() = "Comisiones" Then
                    xmlComisiones = xmlComisiones + "<Comisiones><Comision> " + item("valor").ToString() + "</Comision></Comisiones>"
                End If

                If item("EtiquetaP").ToString() = "PagosTerceros" Then
                    xmlPagosTerceros = xmlPagosTerceros + "<PagosTerceros><PagoTercero> " + item("valor").ToString() + "</PagoTercero></PagosTerceros>"
                End If
                If item("EtiquetaP").ToString() = "Anticipos" Then
                    xmlAnticipos = xmlAnticipos + "<Anticipos><Anticipo> " + item("valor").ToString() + "</Anticipo></Anticipos>"
                End If
                If item("EtiquetaP").ToString() = "Dotacion" Then
                    xmlDotacion = xmlDotacion + "<Dotacion>'" + item("valor").ToString() + "'</Dotacion>"
                End If

                If item("EtiquetaP").ToString() = "ApoyoSost" Then
                    xmlApoyoSost = "<ApoyoSost>" + item("valor").ToString() + "</ApoyoSost>"
                End If

                If item("EtiquetaP").ToString() = "Teletrabajo" Then
                    xmlTeletrabajo = "<Teletrabajo>" + item("valor").ToString() + "</Teletrabajo>"
                End If

                If item("EtiquetaP").ToString() = "BonifRetiro" Then
                    xmlBonifRetiro = "<BonifRetiro>" + item("valor").ToString() + "</BonifRetiro>"
                End If

                If item("EtiquetaP").ToString() = "Indemnizacion" Then
                    xmlIndemnizacion = "<Indemnizacion>" + item("valor").ToString() + "</Indemnizacion>"
                End If

                If item("EtiquetaP").ToString() = "Reintegro" Then
                    xmlReintegro = "<Reintegro>" + item("valor").ToString() + "</Reintegro>"
                End If



            Next item
            If (Not String.IsNullOrEmpty(xmlTransporte)) Then
                xmlTransporte = "<Transporte" + xmlTransporte + "/>"
            End If

            If (Not String.IsNullOrEmpty(xmlHEDs)) Then
                xmlHEDs = "<HEDs>" + xmlHEDs + "</HEDs>"
            End If

            If (Not String.IsNullOrEmpty(xmlHENs)) Then
                xmlHENs = "<HENs>" + xmlHENs + "</HENs>"
            End If

            If (Not String.IsNullOrEmpty(xmlHRNs)) Then
                xmlHRNs = "<HRNs>" + xmlHRNs + "</HRNs>"
            End If

            If (Not String.IsNullOrEmpty(xmlHEDDFs)) Then
                xmlHEDDFs = "<HEDDFs>" + xmlHEDDFs + "</HEDDFs>"
            End If

            If (Not String.IsNullOrEmpty(xmlHRDDFs)) Then
                xmlHRDDFs = "<HRDDFs>" + xmlHRDDFs + "</HRDDFs>"
            End If

            If (Not String.IsNullOrEmpty(xmlHENDFs)) Then
                xmlHENDFs = "<HENDFs>" + xmlHENDFs + "</HENDFs>"
            End If

            If (Not String.IsNullOrEmpty(xmlHRNDFs)) Then
                xmlHRNDFs = "<HRNDFs>" + xmlHRNDFs + "</HRNDFs>"
            End If

            If (Not String.IsNullOrEmpty(xmlVacaciones)) Then
                xmlVacaciones = "<Vacaciones>" + xmlVacaciones + "</Vacaciones>"
            End If

            If (Not String.IsNullOrEmpty(xmlPrimas)) Then
                xmlPrimas = "<Primas" + xmlPrimas + "/>"
            End If

            If (Not String.IsNullOrEmpty(xmlCesantias)) Then
                xmlCesantias = "Cesantias" + xmlCesantias + "/>"
            End If

            If (Not String.IsNullOrEmpty(xmlIncapacidades)) Then
                xmlIncapacidades = "<Incapacidades>" + xmlIncapacidades + "</Incapacidades>"
            End If

            If (Not String.IsNullOrEmpty(xmlLicencias)) Then
                xmlLicencias = "<Licencias>" + xmlLicencias + "</Licencias>"
            End If

            If (Not String.IsNullOrEmpty(xmlBonificaciones)) Then
                xmlBonificaciones = "<Bonificaciones><Bonificacion" + xmlBonificaciones + "/></Bonificaciones>"
            End If

            If (Not String.IsNullOrEmpty(xmlAuxilios)) Then
                xmlAuxilios = "<Auxilios><Auxilio" + xmlAuxilios + "/></Auxilios>"
            End If

            If (Not String.IsNullOrEmpty(xmlHuelgasLegales)) Then
                xmlHuelgasLegales = "<HuelgasLegales>" + xmlHuelgasLegales + "</HuelgasLegales>"
            End If

            If (Not String.IsNullOrEmpty(xmlOtrosConceptos)) Then
                xmlOtrosConceptos = "<OtrosConceptos><OtroConcepto" + xmlOtrosConceptos + "/></OtrosConceptos>"
            End If

            If (Not String.IsNullOrEmpty(xmlCompensaciones)) Then
                xmlCompensaciones = "<Compensaciones><Compensacion" + xmlCompensaciones + "/></Compensaciones>"
            End If
            If (Not String.IsNullOrEmpty(xmlBonoEPCTVs)) Then
                xmlBonoEPCTVs = "<BonoEPCTVs><BonoEPCTV" + xmlBonoEPCTVs + "/></BonoEPCTVs>"
            End If


            ''xml de los devengados
            xmlDatosDevengados = "<Devengados>" + xmlBasico + xmlTransporte + xmlHEDs + xmlHENs + xmlHRNs + xmlHRNDFs + xmlHEDDFs + xmlHRDDFs + xmlHENDFs + xmlVacaciones + xmlPrimas + xmlCesantias + xmlIncapacidades + xmlLicencias + xmlBonificaciones + xmlAuxilios + xmlHuelgasLegales + xmlOtrosConceptos + xmlCompensaciones + xmlBonoEPCTVs + xmlComisiones + xmlPagosTerceros + xmlAnticipos + xmlDotacion + xmlApoyoSost + xmlTeletrabajo + xmlBonifRetiro + xmlIndemnizacion + xmlReintegro + "</Devengados>"

        End If
    End Sub


    Private Sub GetxmlDatosDeduciones()
        If dsxmlpayroll.Tables(5).Rows.Count > 0 Then
            For Each dedu As DataRow In dsxmlpayroll.Tables(5).Rows


                If dedu("EtiquetaP").ToString() = "Salud" Then
                    xmlSalud = "<Salud Porcentaje = '" + dedu("porcentaje").ToString() + "' Deduccion = '" + dedu("valor").ToString() + "' />"
                End If

                If dedu("EtiquetaP").ToString() = "FondoPension" Then
                    xmlFondoPension = "<FondoPension Porcentaje = '" + dedu("porcentaje").ToString() + "' Deduccion = '" + dedu("valor").ToString() + "' />"
                End If


                If dedu("EtiquetaP").ToString() = "FondoSP" Then
                    If dedu("EtiquetaH").ToString() = "Porcentaje" Then
                        xmlFondoSP = xmlFondoSP + "Porcentaje='" + dedu("porcentaje").ToString() + "' Deduccion='" + dedu("valor").ToString() + "'"
                    End If
                    If dedu("EtiquetaH").ToString() = "PorcentajeSub" Then
                        xmlFondoSP = xmlFondoSP + "PorcentajeSub='" + dedu("valor").ToString() + "'"
                    End If

                    If dedu("EtiquetaH").ToString() = "DeduccionSub" Then
                        xmlFondoSP = xmlFondoSP + "DeduccionSub='" + dedu("valor").ToString() + "'"
                    End If
                End If

                If dedu("EtiquetaP").ToString() = "Sindicatos" Then
                    xmlSindicatos = "<Sindicato Porcentaje = '" + dedu("porcentaje").ToString() + "' Deduccion = '" + dedu("valor").ToString() + "' />"
                End If

                If dedu("EtiquetaP").ToString() = "Sanciones" Then
                    If dedu("EtiquetaH").ToString() = "SancionPublic" Then
                        xmlSanciones = xmlSanciones + "SancionPublic='" + dedu("valor").ToString() + "'"
                    End If
                    If dedu("EtiquetaH").ToString() = "SancionPriv" Then
                        xmlSanciones = xmlSanciones + "SancionPriv='" + dedu("valor").ToString() + "'"
                    End If
                End If

                If dedu("EtiquetaP").ToString() = "Libranzas" Then
                    xmlLibranzas = xmlLibranzas + "<Libranza Descripcion = '" + dedu("concepto").ToString() + "' Deduccion = '" + dedu("valor").ToString() + "' />"
                End If

                If dedu("EtiquetaH").ToString() = "PagosTerceros" Then
                    xmlPagosTercerosd = xmlPagosTercerosd + "<PagoTercero>'" + dedu("valor").ToString() + "'</PagoTercero>"
                End If

                If dedu("EtiquetaH").ToString() = "Anticipos" Then
                    xmlAnticiposd = xmlAnticiposd + "<Anticipo>'" + dedu("valor").ToString() + "'</Anticipo>"
                End If

                If dedu("EtiquetaH").ToString() = "OtrasDeducciones" Then
                    xmlOtrasDeducciones = xmlOtrasDeducciones + "<OtraDeduccion>'" + dedu("valor").ToString() + "'</OtraDeduccion>"
                End If

                If dedu("EtiquetaH").ToString() = "PensionVoluntaria" Then
                    xmlPensionVoluntaria = xmlPensionVoluntaria + "<PensionVoluntaria>'" + dedu("valor").ToString() + "'</PensionVoluntaria>"
                End If

                If dedu("EtiquetaH").ToString() = "RetencionFuente" Then
                    xmlRetencionFuente = xmlRetencionFuente + "<RetencionFuente>'" + dedu("valor").ToString() + "'</RetencionFuente>"
                End If
                If dedu("EtiquetaH").ToString() = "AFC" Then
                    xmlAFC = xmlAFC + "<AFC>'" + dedu("valor").ToString() + "'</AFC>"
                End If
                If dedu("EtiquetaH").ToString() = "Cooperativa" Then
                    xmlCooperativa = xmlCooperativa + "<Cooperativa>'" + dedu("valor").ToString() + "'</Cooperativa>"
                End If
                If dedu("EtiquetaH").ToString() = "EmbargoFiscal" Then
                    xmlEmbargoFiscal = xmlEmbargoFiscal + "<EmbargoFiscal>'" + dedu("valor").ToString() + "'</EmbargoFiscal>"
                End If

                If dedu("EtiquetaH").ToString() = "PlanComplementarios" Then
                    xmlPlanComplementarios = xmlPlanComplementarios + "<PlanComplementarios>'" + dedu("valor").ToString() + "'</PlanComplementarios>"
                End If
                If dedu("EtiquetaH").ToString() = "Educacion" Then
                    xmlEducacion = xmlEducacion + "<Educacion>'" + dedu("valor").ToString() + "'</Educacion>"
                End If
                If dedu("EtiquetaH").ToString() = "Reintegro" Then
                    xmlReintegrod = xmlReintegrod + "<Reintegro>'" + dedu("valor").ToString() + "'</Reintegro>"
                End If
                If dedu("EtiquetaH").ToString() = "Deuda" Then
                    xmlDeuda = xmlDeuda + "<Deuda>'" + dedu("valor").ToString() + "'</Deuda>"
                End If

            Next dedu

            If (Not String.IsNullOrEmpty(xmlFondoSP)) Then
                xmlFondoSP = "<FondoSP" + xmlFondoSP + "/>"
            End If
            If (Not String.IsNullOrEmpty(xmlSanciones)) Then
                xmlSanciones = "<Sanciones><Sancion" + xmlSanciones + "/></Sanciones>"
            End If
            If (Not String.IsNullOrEmpty(xmlLibranzas)) Then
                xmlLibranzas = "<Libranzas>" + xmlLibranzas + "</Libranzas>"
            End If
            If (Not String.IsNullOrEmpty(xmlPagosTercerosd)) Then
                xmlPagosTercerosd = "<PagosTerceros>" + xmlPagosTercerosd + "</PagosTerceros>"
            End If
            If (Not String.IsNullOrEmpty(xmlAnticiposd)) Then
                xmlAnticiposd = "<Anticipos>" + xmlAnticiposd + "</Anticipos>"
            End If
            If (Not String.IsNullOrEmpty(xmlOtrasDeducciones)) Then
                xmlOtrasDeducciones = "<OtrasDeducciones>" + xmlOtrasDeducciones + "</OtrasDeducciones>"
            End If

            xmlDatosDeduciones = "<Deducciones>" + xmlSalud + xmlFondoPension + xmlFondoSP + xmlSindicatos + xmlSanciones + xmlLibranzas + xmlPagosTercerosd + xmlAnticiposd + xmlOtrasDeducciones + xmlPensionVoluntaria + xmlRetencionFuente + xmlAFC + xmlCooperativa + xmlEmbargoFiscal + xmlPlanComplementarios + xmlEducacion + xmlReintegrod + xmlDeuda + "</Deducciones>"
        End If




    End Sub

    Private Sub xmlfooter(ByVal typePayroll As Integer)

        If dsxmlpayroll.Tables(0).Rows.Count > 0 Then

            If (typePayroll = 0) Then
                xmlDatosFooter = "<Redondeo>0.00</Redondeo>
	                <DevengadosTotal>" + dsxmlpayroll.Tables(0).Rows(0).Item("DevengadosTotal").ToString() + "</DevengadosTotal>
	                <DeduccionesTotal>" + dsxmlpayroll.Tables(0).Rows(0).Item("DeduccionesTotal").ToString() + "</DeduccionesTotal>
	                <ComprobanteTotal>" + dsxmlpayroll.Tables(0).Rows(0).Item("ComprobanteTotal").ToString() + "</ComprobanteTotal>
                </NominaIndividual>"
            Else
                xmlDatosFooter = "<Redondeo>0.00</Redondeo>
	                <DevengadosTotal>" + dsxmlpayroll.Tables(0).Rows(0).Item("DevengadosTotal").ToString() + "</DevengadosTotal>
	                <DeduccionesTotal>" + dsxmlpayroll.Tables(0).Rows(0).Item("DeduccionesTotal").ToString() + "</DeduccionesTotal>
	                <ComprobanteTotal>" + dsxmlpayroll.Tables(0).Rows(0).Item("ComprobanteTotal").ToString() + "</ComprobanteTotal>
                 </Reemplazar>
</NominaIndividualDeAjuste>"
            End If


        End If
    End Sub

End Class
