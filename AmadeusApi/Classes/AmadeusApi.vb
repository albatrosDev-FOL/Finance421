Imports k1aHostToolKit
Imports k1aHostConstantsLib
'Imports k1aSignIn
'Imports s1aAirlineDate
Imports s1aPNR
Imports System.Configuration
Imports System.Linq

Public Class clsAmadeusApi

#Region "Variables"
    Private mstrMessageError As String
    Private mdsDataSet As DataSet
    Private moPNRObject As s1aPNR.PNRClass
    Private dsPNR As DataSet
    Private mdtSegmentosAereos As DataTable

    Private mEnPState As PNRAmadeusState
    Private FarePaxAssoc As String



#End Region

#Region "Properties"
    Public Property MessageError() As String
        Get
            Return mstrMessageError
        End Get
        Set(ByVal Value As String)
            mstrMessageError = Value
        End Set
    End Property

    Public Property DataSet() As DataSet
        Get
            Return mdsDataSet
        End Get
        Set(ByVal Value As DataSet)
            mdsDataSet = Value
        End Set
    End Property

    Public Enum PNRAmadeusState
        AutoEmitTKT
        MaualTKT
        NOTKT
    End Enum

    Public Property PNRTicketState() As PNRAmadeusState
        Get
            Return mEnPState
        End Get
        Set(ByVal Value As PNRAmadeusState)
            mEnPState = Value
        End Set
    End Property
    Public Property PNRObject() As s1aPNR.PNRClass
        Get
            Return moPNRObject
        End Get
        Set(ByVal Value As s1aPNR.PNRClass)
            moPNRObject = Value
        End Set
    End Property
#End Region

#Region "Methodos"
    Public Function OpenSession() As Boolean
        Dim objHosts As Hosts
        'Dim objConstError As k1aHostConstantsLib.k1aHostErrorConstants
        Try
            objHosts = New Hosts

            If objHosts.Count > 0 Then
                Return True

            Else
                mstrMessageError = "Contacte su administrator. No hay un hosts definido en la maquina"

                Return False
            End If

        Catch ex As Exception
            mstrMessageError = ex.Message

            Return False

        Finally
            objHosts = Nothing
        End Try
    End Function

    Public Function SendAmadeus(ByVal strSendString As String) As Boolean
        Dim objHosts As k1aHostToolKit.Hosts
        Dim objSession As k1aHostToolKit.HostSession
        'Dim objConstAmadeus As k1aHostConstantsLib.AmaKeyValues

        Try
            objHosts = New k1aHostToolKit.Hosts

            If objHosts.Count > 0 Then
                objSession = New k1aHostToolKit.HostSession

                objSession.SendSpecialKey(k1aHostConstantsLib.AmaKeyValues.keyPause)

                objSession.Send(strSendString)

                Return True

            Else
                mstrMessageError = "Contacte su administrator. No hosts definido en la maquina"

                Return False
            End If

        Catch ex As Exception
            mstrMessageError = ex.Message

            Return False
        Finally
            objSession = Nothing
            objHosts = Nothing
        End Try
    End Function

    Public Function ResponseSendAmadeus(ByVal strSendString As String) As String
        Dim objHosts As k1aHostToolKit.Hosts
        Dim objSession As k1aHostToolKit.HostSession
        Dim objResponse As k1aHostToolKit.HostResponse
        'Dim strRecordLocator As String

        Try
            objHosts = New k1aHostToolKit.Hosts
            If objHosts.Count > 0 Then
                objSession = New k1aHostToolKit.HostSession

                objResponse = objSession.Send(strSendString)

                Return objResponse.Text

            Else
                mstrMessageError = "Contacte su administrator. No hosts definido en la maquina"

            End If

        Catch ex As Exception
            mstrMessageError = ex.Message

        Finally
            objHosts = Nothing

            objSession = Nothing
        End Try
    End Function

    Public Function PNR(Optional ByVal strSendAmadeus As String = "") As DataSet
        Dim objPnr As s1aPNR.PNR
        'Dim objConstAmadeus As k1aHostConstantsLib.AmaKeyValues
        'Dim strFareDisplay As String
        Dim objSession As k1aHostToolKit.HostSession
        Dim intReturn As Integer

        Try
            objSession = New k1aHostToolKit.HostSession
            If objSession.IsLastUIActive = True Then
                objPnr = New s1aPNR.PNR
                If Len(strSendAmadeus) > 0 Then
                    intReturn = objPnr.RetrievePNR(objSession, strSendAmadeus)
                Else
                    intReturn = objPnr.RetrieveCurrent(objSession)
                End If
                If objPnr.Header Is Nothing Then
                    mstrMessageError = "PNR not initialised"
                    Exit Function
                End If
                Select Case intReturn
                    Case k1aHostConstantsLib.k1aHostErrorConstants.k1aHstErrSession
                        mstrMessageError = "Existe un error de la sesión"
                    Case k1aHostConstantsLib.k1aHostErrorConstants.k1aHstErrDisconnected
                        mstrMessageError = "Se ha desconectado el Host de Amadeus"
                    Case s1aPNR.PNRErr.CannotRetrievePNR
                        mstrMessageError = "Indica que la respuesta no es un PNR"
                    Case s1aPNR.PNRErr.CannotRetrieveResponse
                        mstrMessageError = "No puede recuperar ninguna respuesta de la sesión"
                    Case s1aPNR.PNRErr.CannotRetrieveTypedResponse
                        mstrMessageError = "No puede recuperar la interfaz de PNR"
                    Case s1aPNR.PNRErr.ParsingError
                        mstrMessageError = "El PNR se ha recuperado pero no puede ser analizado"
                    Case s1aPNR.PNRErr.CannotCreateTransaction
                        mstrMessageError = "No puede crear la transacción"
                    Case s1aPNR.PNRErr.Initialised
                        mstrMessageError = "PNR se ha recuperado y se ha inicializado ya"
                    Case s1aPNR.PNRErr.NotReady
                        mstrMessageError = "Indica que la sesión no esta lista"
                    Case s1aPNR.PNRErr.NotSignedIn
                        mstrMessageError = "la sesión no tiene ninguna firma "
                        'Case s1aPNR.PNRErr.ParsingWarning
                        '    mstrMessageError = "Se ha recuperado el PNR solamente el programa de análisis ha detectado un problema en este"
                        'Case k1aHostConstantsLib.k1aHostErrorConstants.k1aErrParsingWarning
                        '    mstrMessageError = "Se ha recuperado el PNR que estamos analizando, pero el programa de análisis ha detectado un problema con el PNR"
                    Case 0
                        'Inicializo Propiedad para identificar que no se ha emitido TKT
                        mEnPState = PNRAmadeusState.NOTKT

                        Call CrearDataSet(objPnr)
                        'Call Remarks(objSession, objPnr)

                        'Crear DataTable de Tarifas
                        Call SendFareQuery(ExtractFaresNumber2, objSession)

                        'Recrear Tabla FareOriginalIssueElement -- gonzalezc
                        'If objPnr.FareOriginalIssueElements.Count > 0 Then
                        'Dim drRow As DataRow
                        'For Each drRow In mdsDataSet.Tables("FareOriginalIssueElement").Rows
                        'mdsDataSet.Tables("FareOriginalIssueElement").Rows.Remove(drRow)
                        'Next

                        'Call SendFO(objSession)
                        'End If

                        'objSession.SendSpecialKey(objConstAmadeus.keyPause)
                        moPNRObject = objPnr

                        Return mdsDataSet
                    Case 1005
                        'Inicializo Propiedad para identificar que no se ha emitido TKT
                        mEnPState = PNRAmadeusState.NOTKT

                        Call CrearDataSet(objPnr)
                        'Call Remarks(objSession, objPnr)

                        'Crear DataTable de Tarifas
                        Call SendFareQuery(ExtractFaresNumber2, objSession)

                        'Recrear Tabla FareOriginalIssueElement -- gonzalezc
                        'If objPnr.FareOriginalIssueElements.Count > 0 Then
                        'Dim drRow As DataRow
                        'For Each drRow In mdsDataSet.Tables("FareOriginalIssueElement").Rows
                        'mdsDataSet.Tables("FareOriginalIssueElement").Rows.Remove(drRow)
                        'Next

                        'Call SendFO(objSession)
                        'End If

                        'objSession.SendSpecialKey(objConstAmadeus.keyPause)
                        moPNRObject = objPnr

                        Return mdsDataSet
                    Case Else
                        mstrMessageError = ""
                End Select

            Else
                mstrMessageError = "Contacte su administrator. No hosts definido en la maquina"
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
            mstrMessageError = ex.Message
        Finally
            objSession = Nothing
            objPnr = Nothing
        End Try

    End Function

    Private Sub SendFareQuery(ByVal Fares As Object, ByRef oSession As HostSession)
        Dim oHostResponse As k1aHostToolKit.HostResponse
        Dim i As Integer
        'Dim FarePaxAssoc() As String

        For i = 1 To Fares.GetLength(0) - 1
            oHostResponse = oSession.Send("TQT/T" & Fares(i))
            ParseResponse(oHostResponse, oSession)
        Next
    End Sub

    Private Sub SendFO(ByRef oSession As HostSession)
        Dim oHostResponse As k1aHostToolKit.HostResponse
        oHostResponse = oSession.Send("TR")
        ParseResponseFO(oHostResponse, oSession)
    End Sub

    Private Structure stTax
        Dim Value As String
        Dim Code As String
    End Structure

    Private Sub ParseResponseFO(ByRef oHostResponse As HostResponse, ByRef oSession As HostSession)
        'Dim intIndex As Integer
        'Dim intIndex1 As Integer


    End Sub

    Private Sub ParseResponse(ByRef oHostResponse As HostResponse, ByRef oSession As HostSession)
        Dim i As Integer, j As Integer
        Dim strLine As String
        Dim NameRelated As String
        Dim index As Integer
        Dim strFare As String
        Dim strUSDFare As String
        Dim strLocalFare As String
        Dim intLineNumber As String
        Dim strFareWithTaxes As String
        Dim aTax() As stTax
        Dim strTMR As String
        Dim strTRM As String
        Dim strFareCoin As String
        Dim strTotalCoin As String
        Dim drTax As DataRow
        Dim DrName As DataRow
        Dim drFare As DataRow
        Dim DrTicket As DataRow
        Dim intPosDot As Integer
        Dim blnLocal As Boolean
        Dim strSegmentsRelated As String
        Dim intLastLine As Integer
        Dim strTipoPax As String
        Dim strFareCoin1 As String
        strSegmentsRelated = ""
        NameRelated = ""
        Dim objSession = New k1aHostToolKit.HostSession

        strLine = FindLine(1, "TST", oHostResponse, intLineNumber)
        If Len(strLine) > 0 Then
            If Mid(strLine, 1, 3) = "TST" Then
                intLastLine = 1
                NameRelated = ExtractNameRelatedNuevo(oHostResponse, intLastLine)
                strSegmentsRelated = ExtractSegmentsRelatedNuevo(oHostResponse, intLastLine)

                FarePaxAssoc = ""

                strLine = FindLine(5, "TOTAL", oHostResponse, intLineNumber)

                If Len(strLine) = 0 Then
                    oHostResponse = oSession.Send("MD")
                End If

                intLineNumber = 1

                strLine = Trim(FindLine(intLineNumber, "EQUIV", oHostResponse, intLineNumber))

                If Len(strLine) > 0 Then
                    strLine = FindLine(intLineNumber, "EQUIV", oHostResponse, intLineNumber)
                    strLocalFare = Trim(Mid(strLine, 12, 12))
                    strFareCoin = Mid(strLine, 9, 3)
                    blnLocal = False

                    'TOMO TARIFA EN DOLARES 
                    strLine = FindLine(5, "FARE", oHostResponse, intLineNumber)
                    strUSDFare = Trim(Mid(strLine, 12, 12))

                    'Se agrego validación para cuando trae un boleto con revisado 02/08/2006
                    strFareCoin1 = Mid(strLine, 9, 3)
                    If strFareCoin = strFareCoin1 Then
                        blnLocal = True
                    End If
                Else
                    strLine = FindLine(5, "FARE", oHostResponse, intLineNumber)
                    strLocalFare = Trim(Mid(strLine, 12, 12))
                    strFareCoin = Mid(strLine, 9, 3)
                    strUSDFare = 0
                    blnLocal = True
                End If

                If Len(strLocalFare) = 0 Then
                    strLocalFare = 0
                End If

                aTax = ExtractTaxes(oHostResponse)
                strLine = FindLine(5, "TOTAL", oHostResponse, intLineNumber)
                strFareWithTaxes = Trim(Mid(strLine, 12, 12))
                strTotalCoin = Mid(strLine, 9, 3)

                If strFareCoin1 <> "USD" And Len(strFareCoin1) > 0 Then
                    strTMR = Trim(Mid(strLine, 47, 12))
                    strTRM = Trim(Mid(strLine, 30, 12))
                Else
                    strTMR = Trim(Mid(strLine, 30, 12))
                End If

                If Len(strTMR) = 0 Then strTMR = 0
                If Len(strTRM) = 0 Then strTRM = 0

                If strFareCoin <> strTotalCoin Then
                    strUSDFare = strLocalFare
                    strLocalFare = CStr((CDec(strUSDFare) * CDec(strTMR)))
                    blnLocal = False
                End If

                If strFareCoin1 <> "USD" And Len(strFareCoin1) > 0 Then
                    strUSDFare = CStr((CDec(strUSDFare) * CDec(strTRM)))
                End If

                Dim bInfantFare As Boolean
                'Verifico si la tarifa esta asociada a un Infante
                strLine = Trim(FindLine(2, "(INF", oHostResponse, intLineNumber))
                If Len(strLine) <> 0 Then
                    bInfantFare = True
                    strTipoPax = "INF"
                Else
                    strLine = Trim(FindLine(2, "(CHD", oHostResponse, intLineNumber))
                    If Len(strLine) <> 0 Then
                        strTipoPax = "CHD"
                    Else
                        strLine = Trim(FindLine(2, "(YCD", oHostResponse, intLineNumber))
                        If Len(strLine) <> 0 Then
                            strTipoPax = "YCD"
                        Else
                            strTipoPax = "ADT"
                        End If

                    End If
                    bInfantFare = False
                    'strTipoPax = "ADT"
                End If

                If Not IsNothing(aTax) Then
                    For j = 0 To aTax.GetUpperBound(0)
                        drTax = mdsDataSet.Tables("TAXES").NewRow
                        drTax("PassengerAssociations") = NameRelated
                        drTax("SegmentAssociations") = strSegmentsRelated

                        drTax("Value") = aTax(j).Value
                        drTax("TaxCode") = aTax(j).Code
                        drTax("INF") = strTipoPax
                        mdsDataSet.Tables("TAXES").Rows.Add(drTax)
                    Next
                End If

                drFare = mdsDataSet.Tables("FARES").NewRow()
                drFare.Item("USDFare") = strUSDFare
                drFare.Item("LocalFare") = strLocalFare
                drFare.Item("Total") = strFareWithTaxes
                drFare.Item("TRM") = strTMR
                drFare.Item("SegmentAssociations") = strSegmentsRelated
                drFare.Item("PassengerAssociations") = NameRelated
                drFare.Item("InfantFare") = bInfantFare
                mdsDataSet.Tables("FARES").Rows.Add(drFare)
            End If
        End If
    End Sub

    Private Function ExtractNameRelated(ByVal oResponse As HostResponse) As Object
        Dim i As Integer
        Dim strLine As String
        Dim index As Integer
        Dim IntDotPos As Integer
        Dim NameRelated() As String
        For i = 3 To 7
            strLine = oResponse.GetLineFromBuffer(i)
            IntDotPos = InStr(1, strLine, ".", CompareMethod.Text)
            'Verifico que el sgte caracter sea una Letra
            If IntDotPos <> 0 Then
                If IsNumeric(Mid(strLine, IntDotPos + 1, 1)) Then IntDotPos = 0
            End If

            Do While IntDotPos <> 0
                ReDim Preserve NameRelated(index)
                'manejo de infantes
                If InStr(strLine, "INF", CompareMethod.Text) > 0 Then
                    'Verifico si ese pasajero ya tiene asociado una tarifa
                    If InStr(FarePaxAssoc, Trim(Mid(strLine, IntDotPos - 2, 2)) & "100", CompareMethod.Text) > 0 Then
                        NameRelated(index) = Trim(Mid(strLine, IntDotPos - 2, 2)) & "100120"
                    Else
                        NameRelated(index) = Trim(Mid(strLine, IntDotPos - 2, 2)) & "100"
                        FarePaxAssoc += Trim(Mid(strLine, IntDotPos - 2, 2)) & "100,"
                    End If

                Else
                    If InStr(FarePaxAssoc, Trim(Mid(strLine, IntDotPos - 2, 2)) & ",", CompareMethod.Text) Then
                        NameRelated(index) = Trim(Mid(strLine, IntDotPos - 2, 2)) & "120"
                    Else
                        NameRelated(index) = Trim(Mid(strLine, IntDotPos - 2, 2))
                        FarePaxAssoc += Trim(Mid(strLine, IntDotPos - 2, 2)) & ","
                    End If

                End If

                strLine = Mid(strLine, IntDotPos + 1)
                IntDotPos = InStr(1, strLine, ".", CompareMethod.Text)
                index += 1
            Loop
        Next
        Return NameRelated
    End Function

    Private Function ExtractNameRelatedNuevo(ByVal oResponse As HostResponse, ByRef LastLine As Integer) As String
        Dim i As Integer
        Dim strLine As String
        Dim index As Integer
        Dim IntDotPos As Integer
        Dim NameRelated() As String
        i = 3
        Do While Mid(strLine, 1, 4) <> "FARE"
            'For i = 3 To 7
            strLine = oResponse.GetLineFromBuffer(i)
            IntDotPos = InStr(1, strLine, ".", CompareMethod.Text)
            'Verifico que el sgte caracter sea una Letra
            If IntDotPos <> 0 Then
                If IsNumeric(Mid(strLine, IntDotPos + 1, 1)) Then IntDotPos = 0
            End If

            Do While IntDotPos <> 0
                ReDim Preserve NameRelated(index)

                NameRelated(index) = Trim(Mid(strLine, IntDotPos - 2, 2))
                FarePaxAssoc += Trim(Mid(strLine, IntDotPos - 2, 2)) & ","
                LastLine = i
                strLine = Mid(strLine, IntDotPos + 1)
                IntDotPos = InStr(1, strLine, ".", CompareMethod.Text)
                index += 1
            Loop

            i += 1
            'Next
        Loop
        Return FarePaxAssoc
    End Function

    Private Function ExtractSegmentsRelatedNuevo(ByVal oResponse As HostResponse, ByVal initialLine As Integer) As Object
        Dim i As Integer
        Dim strLine As String
        Dim FareSegAssoc As String
        Dim intSegPos As Integer
        Dim intnameLine As Integer
        Dim strSepPos As String
        Dim j As Integer
        'Busco line de nombres
        strLine = FindLine(2, ".", oResponse, intnameLine)

        For i = 2 To intnameLine - 1
            strLine = oResponse.GetLineFromBuffer(i)
            intSegPos = InStr(strLine, "/S", CompareMethod.Text)
            If intSegPos = 0 Then
                FareSegAssoc = ""
            Else
                strLine = Trim(Mid(strLine, intSegPos + 2))
                strSepPos = InStr(strLine, "-", CompareMethod.Text)
                If strSepPos = 0 Then
                    FareSegAssoc = strLine & ","
                    Exit For
                Else  'un rango de segmentos
                    Dim strIn As String
                    Dim strFin As String
                    strIn = Mid(strLine, strSepPos - 1, 1)
                    strFin = Mid(strLine, strSepPos + 1, 1)
                    For j = strIn To strFin
                        FareSegAssoc = FareSegAssoc & j & ","
                    Next
                    Exit For
                End If
            End If

        Next
        Return FareSegAssoc
    End Function

    Private Function ExtractTaxes(ByVal ohostResponse As HostResponse) As Object
        Dim strLine As String
        Dim intLineNumber As Integer
        Dim aTax() As stTax
        Dim i As Integer
        strLine = FindLine(5, "TX", ohostResponse, intLineNumber)
        i = 0
        Do While Len(strLine) > 0
            Do While Len(strLine) > 0
                'Recorro linea y tomo cada impuesto
                If Trim(Mid(strLine, 7, 1)) = "X" Then
                    ReDim Preserve aTax(i)
                    aTax(i).Code = Trim(Mid(strLine, 22, 2))
                    aTax(i).Value = Trim(Mid(strLine, 12, 9))
                    strLine = Trim(Mid(strLine, 26))
                    i += 1
                Else
                    strLine = Trim(Mid(strLine, 26))
                End If
            Loop
            strLine = FindLine(intLineNumber + 1, "TX", ohostResponse, intLineNumber)
            'Recorro todo el despliegue de tarifa
            'por si hay mas lineas de impuestos
        Loop
        Return aTax
    End Function

    Private Function FindLine(ByVal InitialLine As Integer, ByVal strKey As String, _
                              ByRef HostResponse As HostResponse, ByRef LineNumber As Integer) As String

        Dim strLine As String
        Dim intpos As Integer
        Dim i As Integer

        i = InitialLine
        Do While intpos = 0
            strLine = HostResponse.GetLineFromBuffer(i)
            intpos = InStr(strLine, strKey)
            i += 1
            If i = HostResponse.NumberOfLines Then
                strLine = ""
                Exit Do
            End If

        Loop
        LineNumber = i - 1
        Return Trim(strLine)
    End Function

    Private Function CrearDataSet(ByVal PNR As s1aPNR.PNR)
        Dim drDataRow As DataRow
        Dim objAccountingAIElement As Object
        Dim objAdjRmkInvoiceElement As Object
        Dim objAgencyBillingDateElement As Object
        Dim objAgencyDueDateElement As Object
        Dim objAirArnkSegment As Object
        Dim objAirFlownSegment As Object
        Dim objAirOpenSegment As Object
        Dim objAirSegment As s1aPNR.AirSegment
        Dim objAmadeusTourSegment As Object
        Dim objBillingAddressElement As Object
        Dim objCarSegment As s1aPNR.CarSegment
        Dim objConfidentialRemarkElement As Object
        Dim objFareAutoinvoiceElement As Object
        Dim objFareAutoTktElement As Object
        Dim objFareCommissionElement As Object
        Dim objFareDiscountElemnt As Object
        Dim objFareEndoElemnt As Object
        Dim objFareFormofPaymentElement As Object
        Dim objFareManualTktElement As Object
        Dim objFareMiscTktInfoElemnt As Object
        Dim objFareOriginalIssueElement As Object
        Dim objFareTourCodeElement As Object
        Dim objFreeFlowInvRemarkElement As Object
        Dim objGroupNameElement As Object
        Dim objHeader As s1aPNR.Header
        Dim objHotelSegment As Object
        Dim objInvItineraryRmkElement As Object
        Dim objInvoiceRemarkElement As Object
        Dim objItineraryInvRmkElement As Object
        Dim objItineraryRemarkElement As Object
        Dim objMailingAddressElement As Object
        Dim objMemoSegment As Object
        Dim objNameElement As s1aPNR.NameElement
        Dim objOtherServiceElement As Object
        Dim objOptionQueueElement As Object
        Dim objOverrideInvTotalElement As Object
        Dim objPhoneElement As Object
        Dim objPrintAgencyDueDateElement As Object
        Dim objProfileItineraryRmkElement As Object
        Dim objRemarkElement As s1aPNR.RemarkElement
        Dim objServiceFeeAirElement As Object
        Dim objSSRElement As Object
        Dim objSSRFQTRElement As Object
        Dim objSSRFQTSElement As Object
        Dim objSSRFQTUElement As Object
        Dim objSSRFQTVElement As Object
        Dim objSSRFOIDElement As Object
        Dim objSSRPSPTElement As Object
        Dim objSSRSeatElement As Object
        Dim objTicketElement As Object
        Dim objTicketingAirlineElement As Object
        Dim objTotalPriceElement As s1aPNR.TotalPriceElement
        Dim objTravelAssistanceElement As s1aPNR.TravelAssistanceElement
        Dim objTrainSegment As Object
        Dim oAsoc As Object
        Dim strAsoc As String
        Dim blnAutomatico As Boolean

        'Variables para 1 pax varias aerolineas
        Dim LastPaxAsso As String
        Dim LastAirCode As String
        Dim blnDuplicateNames As Boolean
        Dim blnSamePax As Boolean
        Dim blsDiferentAirline As Boolean

        '''


        Call MakeTable()

        For Each objAccountingAIElement In PNR.AccountingAIElements
            drDataRow = mdsDataSet.Tables("AccountingAIElements").NewRow
            drDataRow("ElementNo") = CType(objAccountingAIElement.ElementNo, String)
            drDataRow("AccountNo") = CType(objAccountingAIElement.AccountNo, String)
            drDataRow("CostCenter") = CType(objAccountingAIElement.CostCenter, String)
            drDataRow("IataCompanyNo") = CType(objAccountingAIElement.IataCompanyNo, String)
            drDataRow("PassengerType") = CType(objAccountingAIElement.PassengerType, String)
            drDataRow("Text") = CType(objAccountingAIElement.Text, String)

            With objAccountingAIElement
                'Add Segments Association 
                strAsoc = ""
                If .Associations.Segments.count > 0 Then
                    For Each oAsoc In .Associations.Segments
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("SegmentAssociations") = strAsoc
                End If
                'Add Passenger Association 
                strAsoc = ""
                If .Associations.Passengers.count > 0 Then
                    For Each oAsoc In .Associations.Passengers
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("PaxAssociations") = strAsoc
                End If
            End With

            mdsDataSet.Tables("AccountingAIElements").Rows.Add(drDataRow)
        Next 'AccountingAIElement

        For Each objAdjRmkInvoiceElement In PNR.AdjRmkInvoiceElements
            drDataRow = mdsDataSet.Tables("AdjRmkInvoiceElements").NewRow
            drDataRow("ElementNo") = CType(objAdjRmkInvoiceElement.ElementNo, String)
            drDataRow("Amount") = CType(objAdjRmkInvoiceElement.Amount, String)
            drDataRow("Currency") = CType(objAdjRmkInvoiceElement.Currency, String)
            drDataRow("ServiceType") = CType(objAdjRmkInvoiceElement.ServiceType, String)
            drDataRow("Text") = CType(objAdjRmkInvoiceElement.Text, String)

            With objAdjRmkInvoiceElement
                'Add Segments Association 
                strAsoc = ""
                If .Associations.Segments.count > 0 Then
                    For Each oAsoc In .Associations.Segments
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("SegmentAssociations") = strAsoc
                End If
                'Add Passenger Association 
                strAsoc = ""
                If .Associations.Passengers.count > 0 Then
                    For Each oAsoc In .Associations.Passengers
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("PaxAssociations") = strAsoc
                End If
            End With

            mdsDataSet.Tables("AdjRmkInvoiceElements").Rows.Add(drDataRow)
        Next 'AdjRmkInvoiceElementClass


        For Each objAgencyBillingDateElement In PNR.AgencyBillingDataElements
            drDataRow = mdsDataSet.Tables("AgencyBillingDataElements").NewRow
            drDataRow("ElementNo") = CType(objAgencyBillingDateElement.ElementNo, String)
            drDataRow("Text") = objAgencyBillingDateElement.Text

            With objAgencyBillingDateElement
                'Add Segments Association 
                strAsoc = ""
                If .Associations.Segments.count > 0 Then
                    For Each oAsoc In .Associations.Segments
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("SegmentAssociations") = strAsoc
                End If
                'Add Passenger Association 
                strAsoc = ""
                If .Associations.Passengers.count > 0 Then
                    For Each oAsoc In .Associations.Passengers
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("PaxAssociations") = strAsoc
                End If
            End With

            mdsDataSet.Tables("AgencyBillingDataElements").Rows.Add(drDataRow)
        Next 'AgencyBillingDataElements

        For Each objAgencyDueDateElement In PNR.AgencyDueDateElements
            drDataRow = mdsDataSet.Tables("AgencyDueDateElements").NewRow
            drDataRow("ElementNo") = CType(objAgencyDueDateElement.ElementNo, String)
            drDataRow("Text") = objAgencyDueDateElement.Text

            With objAgencyDueDateElement
                'Add Segments Association 
                strAsoc = ""
                If .Associations.Segments.count > 0 Then
                    For Each oAsoc In .Associations.Segments
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("SegmentAssociations") = strAsoc
                End If
                'Add Passenger Association 
                strAsoc = ""
                If .Associations.Passengers.count > 0 Then
                    For Each oAsoc In .Associations.Passengers
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("PaxAssociations") = strAsoc
                End If
            End With

            mdsDataSet.Tables("AgencyDueDateElements").Rows.Add(drDataRow)
        Next 'AgencyDueDateElements

        For Each objAirArnkSegment In PNR.AirArnkSegments
            drDataRow = mdsDataSet.Tables("AirArnkSegments").NewRow
            drDataRow("ElementNo") = objAirArnkSegment.ElementNo
            drDataRow("DepartureDate") = objAirArnkSegment.DepartureDate
            drDataRow("Text") = objAirArnkSegment.Text

            With objAirArnkSegment
                'Add Segments Association 
                strAsoc = ""
                If .Associations.Segments.count > 0 Then
                    For Each oAsoc In .Associations.Segments
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("SegmentAssociations") = strAsoc
                End If
                'Add Passenger Association 
                strAsoc = ""
                If .Associations.Passengers.count > 0 Then
                    For Each oAsoc In .Associations.Passengers
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("PaxAssociations") = strAsoc
                End If
            End With

            mdsDataSet.Tables("AirArnkSegments").Rows.Add(drDataRow)
        Next 'AirArnkSegments

        For Each objAirFlownSegment In PNR.AirFlownSegments
            drDataRow = mdsDataSet.Tables("AirFlownSegments").NewRow
            drDataRow("ElementNo") = CType(objAirFlownSegment.ElementNo, String)
            drDataRow("Airline") = CType(objAirFlownSegment.Airline, String)
            drDataRow("BoardPoint") = CType(objAirFlownSegment.BoardPoint, String)
            drDataRow("Class") = CType(objAirFlownSegment.Class, String)
            drDataRow("DayOfWeek") = CType(objAirFlownSegment.DayOfWeek, String)
            drDataRow("DepartureDate") = CType(objAirFlownSegment.DepartureDate, String)
            drDataRow("FlightNo") = CType(objAirFlownSegment.FlightNo, String)
            drDataRow("FlownIndicator") = CType(objAirFlownSegment.FlownIndicator, String)
            drDataRow("JointAirline") = CType(objAirFlownSegment.JointAirline, String)
            drDataRow("OffPoint") = CType(objAirFlownSegment.OffPoint, String)
            drDataRow("Text") = CType(objAirFlownSegment.Text, String)

            With objAirFlownSegment
                'Add Segments Association 
                strAsoc = ""
                If .Associations.Segments.count > 0 Then
                    For Each oAsoc In .Associations.Segments
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("SegmentAssociations") = strAsoc
                End If
                'Add Passenger Association 
                strAsoc = ""
                If .Associations.Passengers.count > 0 Then
                    For Each oAsoc In .Associations.Passengers
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("PaxAssociations") = strAsoc
                End If
            End With

            mdsDataSet.Tables("AirFlownSegments").Rows.Add(drDataRow)
        Next 'AirFlownSegments

        For Each objAirOpenSegment In PNR.AirOpenSegments
            drDataRow = mdsDataSet.Tables("AirOpenSegments").NewRow
            drDataRow("ElementNo") = CType(objAirOpenSegment.ElementNo, String)
            drDataRow("Airline") = CType(objAirOpenSegment.Airline, String)
            drDataRow("BoardPoint") = CType(objAirOpenSegment.BoardPoint, String)
            drDataRow("Class") = CType(objAirOpenSegment.Class, String)
            drDataRow("DayOfWeek") = CType(objAirOpenSegment.DayOfWeek, String)
            drDataRow("DepartureDate") = CType(objAirOpenSegment.DepartureDate, String)
            drDataRow("JointAirline") = CType(objAirOpenSegment.JointAirline, String)
            drDataRow("OffPoint") = CType(objAirOpenSegment.OffPoint, String)
            drDataRow("Text") = CType(objAirOpenSegment.Text, String)

            With objAirOpenSegment
                'Add Segments Association 
                strAsoc = ""
                If .Associations.Segments.count > 0 Then
                    For Each oAsoc In .Associations.Segments
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("SegmentAssociations") = strAsoc
                End If
                'Add Passenger Association 
                strAsoc = ""
                If .Associations.Passengers.count > 0 Then
                    For Each oAsoc In .Associations.Passengers
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("PaxAssociations") = strAsoc
                End If
            End With

            mdsDataSet.Tables("AirOpenSegments").Rows.Add(drDataRow)
        Next 'AirOpenSegments

        For Each objAirSegment In PNR.AirSegments
            drDataRow = mdsDataSet.Tables("AirSegment").NewRow()
            drDataRow("ElementNo") = CType(objAirSegment.ElementNo, String)
            drDataRow("Airline") = CType(objAirSegment.Airline, String)
            drDataRow("FlightNo") = CType(objAirSegment.FlightNo, String)
            drDataRow("Class") = CType(objAirSegment.Class, String)
            drDataRow("DepartureDate") = CType(objAirSegment.DepartureDate, String)
            drDataRow("BoardPoint") = CType(objAirSegment.BoardPoint, String)
            drDataRow("OffPoint") = CType(objAirSegment.OffPoint, String)
            drDataRow("DepartureTime") = CType(objAirSegment.DepartureTime, String)
            drDataRow("ArrivalTime") = CType(objAirSegment.ArrivalTime, String)
            drDataRow("Equipment") = CType(objAirSegment.Equipment, String)
            drDataRow("Text") = CType(objAirSegment.Text, String)
            drDataRow("AirlineReference") = CType(objAirSegment.AirlineReference, String)
            drDataRow("AirportBoardZone") = CType(objAirSegment.AirportBoardZone, String)
            drDataRow("CheckinTime") = CType(objAirSegment.CheckinTime, String)
            drDataRow("DayChange") = CType(objAirSegment.DayChange, String)
            drDataRow("DayOfWeek") = CType(objAirSegment.DayOfWeek, String)
            drDataRow("DirectAccess") = CType(objAirSegment.DirectAccess, String)
            drDataRow("ElectronicTicketingTag") = CType(objAirSegment.ElectronicTicketingTag, String)
            drDataRow("Entertainment") = CType(objAirSegment.Entertainment, String)
            drDataRow("JointAirline") = CType(objAirSegment.JointAirline, String)
            drDataRow("Kind") = CType(objAirSegment.Kind, String)
            drDataRow("MarriedSegmentId") = CType(objAirSegment.MarriedSegmentId, String)
            drDataRow("MealSvc") = CType(objAirSegment.MealSvc, String)
            drDataRow("NbrOfPsgrs") = CType(objAirSegment.NbrOfPsgrs, String)
            drDataRow("NbrOfStops") = CType(objAirSegment.NbrOfStops, String)
            drDataRow("StatusCode") = CType(objAirSegment.StatusCode, String)

            With objAirSegment
                'Add Segments Association 
                strAsoc = ""
                drDataRow("SegmentAssociations") = ""
                If .Associations.Segments.count > 0 Then
                    For Each oAsoc In .Associations.Segments
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("SegmentAssociations") = strAsoc
                End If
                'Add Passenger Association 
                strAsoc = ""
                If .Associations.Passengers.count > 0 Then
                    For Each oAsoc In .Associations.Passengers
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("PaxAssociations") = strAsoc
                End If
            End With

            mdsDataSet.Tables("AirSegment").Rows.Add(drDataRow)
        Next 'AirSegment

        For Each objAmadeusTourSegment In PNR.AmadeusTourSegments
            drDataRow = mdsDataSet.Tables("AmadeusTourSegment").NewRow
            drDataRow("ElementNo") = CType(objAmadeusTourSegment.ElementNo, String)
            drDataRow("Text") = CType(objAmadeusTourSegment.Text, String)

            mdsDataSet.Tables("AmadeusTourSegment").Rows.Add(drDataRow)
        Next 'AmadeusTourSegment

        For Each objBillingAddressElement In PNR.BillingAddressElements
            drDataRow = mdsDataSet.Tables("BillingAddressElements").NewRow
            drDataRow("ElementNo") = CType(objBillingAddressElement.ElementNo, String)
            drDataRow("AddressData") = CType(objBillingAddressElement.AddressData, String)
            drDataRow("NbrOfLines") = CType(objBillingAddressElement.NbrOfLines, String)
            drDataRow("Text") = CType(objBillingAddressElement.Text, String)

            With objBillingAddressElement
                'Add Segments Association 
                strAsoc = ""
                If .Associations.Segments.count > 0 Then
                    For Each oAsoc In .Associations.Segments
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("SegmentAssociations") = strAsoc
                End If
                'Add Passenger Association 
                strAsoc = ""
                If .Associations.Passengers.count > 0 Then
                    For Each oAsoc In .Associations.Passengers
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("PaxAssociations") = strAsoc
                End If
            End With

            mdsDataSet.Tables("BillingAddressElements").Rows.Add(drDataRow)
        Next 'BillingAddressElements

        For Each objCarSegment In PNR.CarSegments
            drDataRow = mdsDataSet.Tables("CarSegment").NewRow()
            drDataRow("ElementNo") = CType(objCarSegment.ElementNo, String)
            drDataRow("Company") = CType(objCarSegment.Company, String)
            drDataRow("Location") = CType(objCarSegment.Location, String)
            drDataRow("PickUpDate") = CType(objCarSegment.PickupDate, String)
            drDataRow("DropOffDate") = CType(objCarSegment.DropoffDate, String)
            drDataRow("CarType") = CType(objCarSegment.CarType, String)
            drDataRow("RateGuarantee") = CType(objCarSegment.RateGuarantee, String)
            drDataRow("ConfirmationNo") = CType(objCarSegment.ConfirmationNo, String)
            drDataRow("Text") = CType(objCarSegment.Text, String)
            drDataRow("AgencyAccountingData") = CType(objCarSegment.AgencyAccountingData, String)
            drDataRow("BillingNo") = CType(objCarSegment.BillingNo, String)
            drDataRow("BillingReference") = CType(objCarSegment.BillingReference, String)
            drDataRow("BookingAgent") = CType(objCarSegment.BookingAgent, String)
            drDataRow("BookingSource") = CType(objCarSegment.BookingSource, String)
            drDataRow("CarBaseRateAmount") = CType(objCarSegment.CarBaseRateAmount, String)
            drDataRow("CarBaseRateCarCompany") = CType(objCarSegment.CarBaseRateCarCompany, String)
            drDataRow("CarBaseRateCurrency") = CType(objCarSegment.CarBaseRateCurrency, String)
            drDataRow("CorporateRate") = CType(objCarSegment.CorporateRate, String)
            drDataRow("CustomerID") = CType(objCarSegment.CustomerID, String)
            drDataRow("Delivery") = CType(objCarSegment.Delivery, String)
            drDataRow("DropoffInformation") = CType(objCarSegment.DropoffInformation, String)
            drDataRow("FrequentTravelerNo") = CType(objCarSegment.FrequentTravelerNo, String)
            drDataRow("Name") = CType(objCarSegment.Name, String)
            drDataRow("NbrOfCars") = CType(objCarSegment.NbrOfCars, String)
            drDataRow("PastTag") = CType(objCarSegment.PastTag, String)
            drDataRow("PickupInstructions") = CType(objCarSegment.PickupInstructions, String)
            drDataRow("RateCode") = CType(objCarSegment.RateCode, String)
            drDataRow("RateGuaranteeAmount") = CType(objCarSegment.RateGuaranteeAmount, String)
            drDataRow("RateGuaranteeCurrency") = CType(objCarSegment.RateGuaranteeCurrency, String)
            drDataRow("RateGuaranteeData") = CType(objCarSegment.RateGuaranteeData, String)
            drDataRow("RateQuoted") = CType(objCarSegment.RateQuoted, String)
            drDataRow("RateQuotedAmount") = CType(objCarSegment.RateQuotedAmount, String)
            drDataRow("RateQuotedCurrency") = CType(objCarSegment.RateQuotedCurrency, String)
            drDataRow("RateQuotedData") = CType(objCarSegment.RateQuotedData, String)
            drDataRow("ReturnTime") = CType(objCarSegment.ReturnTime, String)
            drDataRow("SegmentID") = CType(objCarSegment.SegmentID, String)
            drDataRow("SpecialEquipment") = CType(objCarSegment.SpecialEquipment, String)
            drDataRow("SpecialInformation") = CType(objCarSegment.SpecialInformation, String)
            drDataRow("StatusCode") = CType(objCarSegment.StatusCode, String)
            drDataRow("SystemLocationCode") = CType(objCarSegment.SystemLocationCode, String)
            drDataRow("TourNo") = CType(objCarSegment.TourNo, String)
            drDataRow("TrackingData") = CType(objCarSegment.TrackingData, String)
            drDataRow("VoucherValue") = CType(objCarSegment.VoucherValue, String)

            With objCarSegment
                'Add Segments Association 
                strAsoc = ""
                If .Associations.Segments.count > 0 Then
                    For Each oAsoc In .Associations.Segments
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("SegmentAssociations") = strAsoc
                End If
                'Add Passenger Association 
                strAsoc = ""
                If .Associations.Passengers.count > 0 Then
                    For Each oAsoc In .Associations.Passengers
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("PaxAssociations") = strAsoc
                End If
            End With

            mdsDataSet.Tables("CarSegment").Rows.Add(drDataRow)
        Next 'CarSegments

        For Each objConfidentialRemarkElement In PNR.ConfidentialRemarkElements
            drDataRow = mdsDataSet.Tables("ConfidentialRemarkElements").NewRow
            drDataRow("ElementNo") = CType(objConfidentialRemarkElement.ElementNo, String)
            drDataRow("OfficeId") = CType(objConfidentialRemarkElement.OfficeId, String)
            drDataRow("OfficeIDAndAccessMode") = CType(objConfidentialRemarkElement.OfficeIDAndAccessMode, String)
            drDataRow("Restricted") = CType(objConfidentialRemarkElement.Restricted, String)
            drDataRow("Text") = CType(objConfidentialRemarkElement.Text, String)

            With objConfidentialRemarkElement
                'Add Segments Association 
                strAsoc = ""
                If .Associations.Segments.count > 0 Then
                    For Each oAsoc In .Associations.Segments
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("SegmentAssociations") = strAsoc
                End If
                'Add Passenger Association 
                strAsoc = ""
                If .Associations.Passengers.count > 0 Then
                    For Each oAsoc In .Associations.Passengers
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("PaxAssociations") = strAsoc
                End If
            End With

            mdsDataSet.Tables("ConfidentialRemarkElements").Rows.Add(drDataRow)
        Next 'ConfidentialRemarkElements

        For Each objFareAutoinvoiceElement In PNR.FareAutoInvoiceElements
            drDataRow = mdsDataSet.Tables("FareAutoInvoiceElements").NewRow
            drDataRow("ElementNo") = CType(objFareAutoinvoiceElement.ElementNo, String)
            drDataRow("FreeFlow") = CType(objFareAutoinvoiceElement.InvoiceNo, String)
            drDataRow("OfficeId") = CType(objFareAutoinvoiceElement.PassengerType, String)
            drDataRow("Text") = CType(objFareAutoinvoiceElement.Text, String)

            With objFareAutoinvoiceElement
                'Add Segments Association 
                strAsoc = ""
                If .Associations.Segments.count > 0 Then
                    For Each oAsoc In .Associations.Segments
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("SegmentAssociations") = strAsoc
                End If
                'Add Passenger Association 
                strAsoc = ""
                If .Associations.Passengers.count > 0 Then
                    For Each oAsoc In .Associations.Passengers
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("PaxAssociations") = strAsoc
                End If
            End With

            mdsDataSet.Tables("FareAutoInvoiceElements").Rows.Add(drDataRow)
        Next 'FareAutoInvoiceElements

        LastPaxAsso = "XXX"
        Dim strINFOwner As String
        For Each objFareAutoTktElement In PNR.FareAutoTktElements
            blnAutomatico = True
            'Propiedad para identificar que se ha emitido TKT (FA)
            mEnPState = PNRAmadeusState.AutoEmitTKT
            drDataRow = mdsDataSet.Tables("FareAutoTktElement").NewRow
            drDataRow("ElementNo") = CType(objFareAutoTktElement.ElementNo, String)
            drDataRow("Text") = CType(objFareAutoTktElement.Text, String)
            drDataRow("ConjunctedTicketNo") = CType(objFareAutoTktElement.ConjunctedTicketNo, String)
            drDataRow("ElectronicTicketingCarrier") = CType(objFareAutoTktElement.ElectronicTicketingCarrier, String)
            drDataRow("ElectronicTktResConfNo") = CType(objFareAutoTktElement.ElectronicTktResConfNo, String)
            drDataRow("NumericAirlineCode") = CType(objFareAutoTktElement.NumericAirlineCode, String)
            drDataRow("Amount") = CType(objFareAutoTktElement.Amount, String)

            Dim obj As FareAutoTktElementClass
            Dim str As String
            str = CType(objFareAutoTktElement.Amount, String)

            drDataRow("Currency") = CType(objFareAutoTktElement.Currency, String)
            drDataRow("TicketNo") = objFareAutoTktElement.TicketNo
            If LastAirCode <> drDataRow("NumericAirlineCode") Then blsDiferentAirline = True
            If InStr(drDataRow("Text"), " INF ", CompareMethod.Text) > 0 Then
                'TKT Pertenece a un infante
                drDataRow("InfantTicket") = True
            Else
                drDataRow("InfantTicket") = False
            End If

            LastAirCode = drDataRow("NumericAirlineCode")
            With objFareAutoTktElement
                'Add Segments Association 
                strAsoc = ""

                If .Associations.Segments.count > 0 Then
                    For Each oAsoc In .Associations.Segments
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("SegmentAssociations") = strAsoc
                End If
                'Add Passenger Association 
                strAsoc = ""
                If .Associations.Passengers.count > 0 Then

                    For Each oAsoc In .Associations.Passengers
                        strAsoc = oAsoc.ElementNo & strINFOwner & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("PaxAssociations") = strAsoc
                Else
                    drDataRow("PaxAssociations") = ""
                End If
                If LastPaxAsso = strAsoc Then blnSamePax = True

                LastPaxAsso = strAsoc
            End With
            mdsDataSet.Tables("FareAutoTktElement").Rows.Add(drDataRow)

            If blnSamePax And blsDiferentAirline Then
                blnDuplicateNames = True
            End If

        Next 'FareAutoTktElement


        For Each objFareCommissionElement In PNR.FareCommissionElements
            drDataRow = mdsDataSet.Tables("FareCommissionElement").NewRow
            drDataRow("ElementNo") = CType(objFareCommissionElement.ElementNo, String)
            drDataRow("Percent") = CType(objFareCommissionElement.Percent, String)
            drDataRow("Cap") = CType(objFareCommissionElement.Cap, String)
            drDataRow("Flatamount") = CType(objFareCommissionElement.Flatamount, String)
            drDataRow("Indicator") = CType(objFareCommissionElement.Indicator, String)
            drDataRow("OldFlatamount") = CType(objFareCommissionElement.OldFlatamount, String)
            drDataRow("OldPercent") = CType(objFareCommissionElement.OldPercent, String)
            drDataRow("PassengerType") = CType(objFareCommissionElement.PassengerType, String)
            drDataRow("VAT") = CType(objFareCommissionElement.VAT, String)
            drDataRow("Text") = CType(objFareCommissionElement.Text, String)

            With objFareCommissionElement
                'Add Segments Association 
                strAsoc = ""
                If .Associations.Segments.count > 0 Then
                    For Each oAsoc In .Associations.Segments
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("SegmentAssociations") = strAsoc
                End If
                'Add Passenger Association 
                strAsoc = ""
                If .Associations.Passengers.count > 0 Then
                    For Each oAsoc In .Associations.Passengers
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("PaxAssociations") = strAsoc
                End If
            End With

            mdsDataSet.Tables("FareCommissionElement").Rows.Add(drDataRow)
        Next 'FareCommissionElement

        For Each objFareDiscountElemnt In PNR.FareDiscountElements
            drDataRow = mdsDataSet.Tables("FareDiscountElements").NewRow
            drDataRow("ElementNo") = CType(objFareDiscountElemnt.ElementNo, String)
            drDataRow("Percent") = CType(objFareDiscountElemnt.Data, String)
            drDataRow("Cap") = CType(objFareDiscountElemnt.DiscountCode, String)
            drDataRow("Flatamount") = CType(objFareDiscountElemnt.ExtraDiscount, String)
            drDataRow("Indicator") = CType(objFareDiscountElemnt.ExtraDiscountData, String)
            drDataRow("OldFlatamount") = CType(objFareDiscountElemnt.PassengerType, String)
            drDataRow("Text") = CType(objFareDiscountElemnt.Text, String)

            With objFareDiscountElemnt
                'Add Segments Association 
                strAsoc = ""
                If .Associations.Segments.count > 0 Then
                    For Each oAsoc In .Associations.Segments
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("SegmentAssociations") = strAsoc
                End If
                'Add Passenger Association 
                strAsoc = ""
                If .Associations.Passengers.count > 0 Then
                    For Each oAsoc In .Associations.Passengers
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("PaxAssociations") = strAsoc
                End If
            End With

            mdsDataSet.Tables("FareDiscountElements").Rows.Add(drDataRow)
        Next 'FareDiscountElements

        For Each objFareEndoElemnt In PNR.FareEndoElements
            drDataRow = mdsDataSet.Tables("FareEndoElements").NewRow
            drDataRow("ElementNo") = CType(objFareEndoElemnt.ElementNo, String)
            drDataRow("PassengerType") = CType(objFareEndoElemnt.PassengerType, String)
            drDataRow("Text") = CType(objFareEndoElemnt.Text, String)

            With objFareEndoElemnt
                'Add Segments Association 
                strAsoc = ""
                If .Associations.Segments.count > 0 Then
                    For Each oAsoc In .Associations.Segments
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("SegmentAssociations") = strAsoc
                End If
                'Add Passenger Association 
                strAsoc = ""
                If .Associations.Passengers.count > 0 Then
                    For Each oAsoc In .Associations.Passengers
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("PaxAssociations") = strAsoc
                End If
            End With

            mdsDataSet.Tables("FareEndoElements").Rows.Add(drDataRow)
        Next 'FareEndoElements

        For Each objFareFormofPaymentElement In PNR.FareFormOfPaymentElements
            drDataRow = mdsDataSet.Tables("FareFormofPaymentElement").NewRow
            drDataRow("ElementNo") = objFareFormofPaymentElement.ElementNo
            drDataRow("Text") = objFareFormofPaymentElement.Text
            drDataRow("AQText") = objFareFormofPaymentElement.AQText
            drDataRow("FPText") = objFareFormofPaymentElement.FPText
            drDataRow("AccountNoID") = objFareFormofPaymentElement.AccountNoID
            drDataRow("ExtraFOPIndicator") = objFareFormofPaymentElement.ExtraFOPIndicator
            drDataRow("FOP") = objFareFormofPaymentElement.FOP
            drDataRow("NewFOP") = objFareFormofPaymentElement.NewFOP
            drDataRow("OldFOP") = objFareFormofPaymentElement.OldFOP
            drDataRow("PassengerType") = objFareFormofPaymentElement.PassengerType

            With objFareFormofPaymentElement
                'Add Segments Association 
                drDataRow("SegmentAssociations") = ""
                strAsoc = ""
                If .Associations.Segments.count > 0 Then
                    For Each oAsoc In .Associations.Segments
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("SegmentAssociations") = strAsoc
                End If
                'Add Passenger Association 
                strAsoc = ""
                drDataRow("PaxAssociations") = ""
                If .Associations.Passengers.count > 0 Then
                    For Each oAsoc In .Associations.Passengers
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("PaxAssociations") = strAsoc
                End If

            End With

            mdsDataSet.Tables("FareFormofPaymentElement").Rows.Add(drDataRow)
        Next 'FareEndoElements

        ' If Not blnAutomatico Then
        For Each objFareManualTktElement In PNR.FareManualTktElements
            'Propiedad para identificar que se ha emo
            mEnPState = PNRAmadeusState.MaualTKT
            drDataRow = mdsDataSet.Tables("FareManualTktElement").NewRow
            drDataRow("ElementNo") = CType(objFareManualTktElement.ElementNo, String)
            drDataRow("Text") = CType(objFareManualTktElement.Text, String)
            drDataRow("ConjunctedTicketNo") = CType(objFareManualTktElement.ConjunctedTicketNo, String)
            drDataRow("FHType") = CType(objFareManualTktElement.FHType, String)
            drDataRow("NumericAirlineCode") = CType(objFareManualTktElement.NumericAirlineCode, String)
            drDataRow("TicketNo") = CType(objFareManualTktElement.TicketNo, String)
            drDataRow("TicketNo2") = CType(objFareManualTktElement.TicketNo2, String)
            drDataRow("CheckDigit") = CType(objFareManualTktElement.CheckDigit, String)
            drDataRow("PassengerType") = CType(objFareManualTktElement.PassengerType, String)
            If InStr(drDataRow("Text"), " INF ", CompareMethod.Text) > 0 Then
                'TKT Pertenece a un infante
                drDataRow("InfantTicket") = True
            Else
                drDataRow("InfantTicket") = False
            End If

            With objFareManualTktElement
                'Add Segments Association 
                strAsoc = ""
                If .Associations.Segments.count > 0 Then
                    For Each oAsoc In .Associations.Segments
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("SegmentAssociations") = strAsoc
                Else
                    drDataRow("SegmentAssociations") = strAsoc
                End If
                'Add Passenger Association 
                strAsoc = ""
                If .Associations.Passengers.count > 0 Then
                    For Each oAsoc In .Associations.Passengers
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("PaxAssociations") = strAsoc
                Else
                    drDataRow("PaxAssociations") = strAsoc
                End If
            End With

            mdsDataSet.Tables("FareManualTktElement").Rows.Add(drDataRow)
        Next 'FareManualTktElement
        '  End If

        For Each objFareMiscTktInfoElemnt In PNR.FareMiscTktInfoElements
            drDataRow = mdsDataSet.Tables("FareMiscTktInfoElements").NewRow
            drDataRow("ElementNo") = CType(objFareMiscTktInfoElemnt.ElementNo, String)
            drDataRow("Text") = CType(objFareMiscTktInfoElemnt.Text, String)
            drDataRow("PassengerType") = CType(objFareMiscTktInfoElemnt.PassengerType, String)

            With objFareMiscTktInfoElemnt
                'Add Segments Association 
                strAsoc = ""
                If .Associations.Segments.count > 0 Then
                    For Each oAsoc In .Associations.Segments
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("SegmentAssociations") = strAsoc
                End If
                'Add Passenger Association 
                strAsoc = ""
                If .Associations.Passengers.count > 0 Then
                    For Each oAsoc In .Associations.Passengers
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("PaxAssociations") = strAsoc
                End If
            End With

            mdsDataSet.Tables("FareMiscTktInfoElements").Rows.Add(drDataRow)
        Next 'FareMiscTktInfoElements

        For Each objFareOriginalIssueElement In PNR.FareOriginalIssueElements
            drDataRow = mdsDataSet.Tables("FareOriginalIssueElement").NewRow
            drDataRow("ElementNo") = CType(objFareOriginalIssueElement.ElementNo, String)
            drDataRow("Text") = CType(objFareOriginalIssueElement.Text, String)
            drDataRow("Amount") = CType(objFareOriginalIssueElement.Amount, String)
            drDataRow("BaseFare") = CType(objFareOriginalIssueElement.BaseFare, String)
            drDataRow("Currency") = CType(objFareOriginalIssueElement.Currency, String)
            drDataRow("IssuedInExcCheckDigit") = CType(objFareOriginalIssueElement.IssuedInExcCheckDigit, String)
            drDataRow("IssuedInExcCity") = CType(objFareOriginalIssueElement.IssuedInExcCity, String)
            drDataRow("IssuedInExcConjChkDigit") = CType(objFareOriginalIssueElement.IssuedInExcConjChkDigit, String)
            drDataRow("IssuedInExcConjTktCoupon") = CType(objFareOriginalIssueElement.IssuedInExcConjTktCoupon, String)
            drDataRow("IssuedInExcConjTktNo") = CType(objFareOriginalIssueElement.IssuedInExcConjTktNo, String)
            drDataRow("IssuedInExcCoupon") = CType(objFareOriginalIssueElement.IssuedInExcCoupon, String)
            drDataRow("IssuedInExcCouponIndicator") = CType(objFareOriginalIssueElement.IssuedInExcCouponIndicator, String)
            drDataRow("IssuedInExcDate") = CType(objFareOriginalIssueElement.IssuedInExcDate, String)
            drDataRow("IssuedInExcDocument") = CType(objFareOriginalIssueElement.IssuedInExcDocument, String)
            drDataRow("IssuedInExcIataNo") = CType(objFareOriginalIssueElement.IssuedInExcIataNo, String)
            drDataRow("IssuedInExcNumericAirlineCode") = CType(objFareOriginalIssueElement.IssuedInExcNumericAirlineCode, String)
            drDataRow("IssuedInExcTicketNo") = CType(objFareOriginalIssueElement.IssuedInExcTicketNo, String)
            drDataRow("PassengerType") = CType(objFareOriginalIssueElement.PassengerType, String)
            drDataRow("Penality") = CType(objFareOriginalIssueElement.Penality, String)
            drDataRow("SecIssuedInExcChkDigit") = CType(objFareOriginalIssueElement.SecIssuedInExcChkDigit, String)
            drDataRow("SecIssuedInExcCity") = CType(objFareOriginalIssueElement.SecIssuedInExcCity, String)
            drDataRow("SecIssuedInExcConjChkDigit") = CType(objFareOriginalIssueElement.SecIssuedInExcConjChkDigit, String)
            drDataRow("SecIssuedInExcConjDate") = CType(objFareOriginalIssueElement.SecIssuedInExcConjDate, String)
            drDataRow("SecIssuedInExcConjTktCoupon") = CType(objFareOriginalIssueElement.SecIssuedInExcConjTktCoupon, String)
            drDataRow("SecIssuedInExcConjTktNo") = CType(objFareOriginalIssueElement.SecIssuedInExcConjTktNo, String)
            drDataRow("SecIssuedInExcDocument") = CType(objFareOriginalIssueElement.SecIssuedInExcDocument, String)
            drDataRow("SecIssuedInExcFreeflow") = CType(objFareOriginalIssueElement.SecIssuedInExcFreeflow, String)
            drDataRow("SecIssuedInExcIata") = CType(objFareOriginalIssueElement.SecIssuedInExcIata, String)
            drDataRow("SecIssuedInExcIataNo") = CType(objFareOriginalIssueElement.SecIssuedInExcIataNo, String)
            drDataRow("SecIssuedInExcNumericAirlineCode") = CType(objFareOriginalIssueElement.SecIssuedInExcNumericAirlineCode, String)
            drDataRow("SecIssuedInExcTicketNo") = CType(objFareOriginalIssueElement.SecIssuedInExcTicketNo, String)

            With objFareOriginalIssueElement
                'Add Segments Association 
                strAsoc = ""
                If .Associations.Segments.count > 0 Then
                    For Each oAsoc In .Associations.Segments
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("SegmentAssociations") = strAsoc
                End If
                'Add Passenger Association 
                strAsoc = ""
                If .Associations.Passengers.count > 0 Then
                    For Each oAsoc In .Associations.Passengers
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("PaxAssociations") = strAsoc
                End If
            End With

            mdsDataSet.Tables("FareOriginalIssueElement").Rows.Add(drDataRow)
        Next 'FareOriginalIssueElement

        For Each objFareTourCodeElement In PNR.FareTourCodeElements
            drDataRow = mdsDataSet.Tables("FareTourCodeElements").NewRow
            drDataRow("ElementNo") = CType(objFareTourCodeElement.ElementNo, String)
            drDataRow("TourCode") = CType(objFareTourCodeElement.TourCode, String)
            drDataRow("TourType") = CType(objFareTourCodeElement.TourType, String)
            drDataRow("PassengerType") = CType(objFareTourCodeElement.PassengerType, String)
            drDataRow("Text") = CType(objFareTourCodeElement.Text, String)

            With objFareTourCodeElement
                'Add Segments Association 
                strAsoc = ""
                If .Associations.Segments.count > 0 Then
                    For Each oAsoc In .Associations.Segments
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                End If
                drDataRow("SegmentAssociations") = strAsoc
                'Add Passenger Association 
                strAsoc = ""
                If .Associations.Passengers.count > 0 Then
                    For Each oAsoc In .Associations.Passengers
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                End If
                drDataRow("PaxAssociations") = strAsoc
            End With

            mdsDataSet.Tables("FareTourCodeElements").Rows.Add(drDataRow)
        Next 'FareTourCodeElements

        For Each objFreeFlowInvRemarkElement In PNR.FreeflowInvRemarkElements
            drDataRow = mdsDataSet.Tables("FreeflowInvRemarkElements").NewRow
            drDataRow("ElementNo") = CType(objFreeFlowInvRemarkElement.ElementNo, String)
            drDataRow("PassengerType") = CType(objFreeFlowInvRemarkElement.PassengerType, String)
            drDataRow("Text") = CType(objFreeFlowInvRemarkElement.Text, String)

            With objFreeFlowInvRemarkElement
                'Add Segments Association 
                strAsoc = ""
                If .Associations.Segments.count > 0 Then
                    For Each oAsoc In .Associations.Segments
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("SegmentAssociations") = strAsoc
                End If
                'Add Passenger Association 
                strAsoc = ""
                If .Associations.Passengers.count > 0 Then
                    For Each oAsoc In .Associations.Passengers
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("PaxAssociations") = strAsoc
                End If
            End With

            mdsDataSet.Tables("FreeflowInvRemarkElements").Rows.Add(drDataRow)
        Next 'FreeflowInvRemarkElements

        For Each objGroupNameElement In PNR.GroupNameElements
            drDataRow = mdsDataSet.Tables("GroupNameElements").NewRow
            drDataRow("ElementNo") = CType(objGroupNameElement.ElementNo, String)
            drDataRow("CabinBaggage") = CType(objGroupNameElement.CabinBaggage, String)
            drDataRow("ExtraSeat") = CType(objGroupNameElement.ExtraSeat, String)
            drDataRow("GroupName") = CType(objGroupNameElement.GroupName, String)
            drDataRow("ID") = CType(objGroupNameElement.ID, String)
            drDataRow("Infant") = CType(objGroupNameElement.Infant, String)
            drDataRow("InfantInitial") = CType(objGroupNameElement.InfantInitial, String)
            drDataRow("InfantLastName") = CType(objGroupNameElement.InfantLastName, String)
            drDataRow("Initial") = CType(objGroupNameElement.Initial, String)
            drDataRow("LastName") = CType(objGroupNameElement.LastName, String)
            drDataRow("NameElementNo") = CType(objGroupNameElement.NameElementNo, String)
            drDataRow("NbrNamesMissing") = CType(objGroupNameElement.NbrNamesMissing, String)
            drDataRow("NbrOfAssignedNames") = CType(objGroupNameElement.NbrOfAssignedNames, String)
            drDataRow("PassengerType") = CType(objGroupNameElement.PassengerType, String)
            drDataRow("Text") = CType(objGroupNameElement.Text, String)

            mdsDataSet.Tables("GroupNameElements").Rows.Add(drDataRow)
        Next 'GroupNameElements

        objHeader = PNR.Header
        drDataRow = mdsDataSet.Tables("HeaderElement").NewRow
        drDataRow("AllianceAirlineCode") = CType(objHeader.AllianceAirlineCode, String)
        drDataRow("ElementNo") = CType(objHeader.ElementNo, String)
        drDataRow("OfficeOfResponsability") = CType(objHeader.OfficeOfResponsability, String)
        drDataRow("QueueingOffice") = CType(objHeader.QueueingOffice, String)
        drDataRow("ReceiveFrom") = CType(objHeader.ReceiveFrom, String)
        drDataRow("RecordLocator") = CType(objHeader.RecordLocator, String)
        drDataRow("Text") = CType(objHeader.Text, String)

        mdsDataSet.Tables("HeaderElement").Rows.Add(drDataRow)  'Header

        For Each objHotelSegment In PNR.HotelSegments
            drDataRow = mdsDataSet.Tables("HotelSegment").NewRow
            drDataRow("ElementNo") = CType(objHotelSegment.ElementNo, String)
            drDataRow("ChainCode") = CType(objHotelSegment.ChainCode, String)
            drDataRow("City") = CType(objHotelSegment.City, String)
            drDataRow("CheckInDate") = CType(objHotelSegment.CheckinDate, String)
            drDataRow("CheckOutDate") = CType(objHotelSegment.CheckoutDate, String)
            drDataRow("RoomRate") = CType(objHotelSegment.RoomRateCode, String)
            drDataRow("Guarantee") = CType(objHotelSegment.Guarantee, String)
            drDataRow("ConfirmationNo") = CType(objHotelSegment.ConfirmationNo, String)
            drDataRow("Text") = CType(objHotelSegment.Text, String)
            drDataRow("AgencyAccounting") = CType(objHotelSegment.AgencyAccounting, String)
            drDataRow("AmericanPlan") = CType(objHotelSegment.AmericanPlan, String)
            drDataRow("AmericanPlanAmount") = CType(objHotelSegment.AmericanPlanAmount, String)
            drDataRow("AmericanPlanCurrency") = CType(objHotelSegment.AmericanPlanCurrency, String)
            drDataRow("AmericanPlanNbr") = CType(objHotelSegment.AmericanPlanNbr, String)
            drDataRow("AmountOverride") = CType(objHotelSegment.AmountOverride, String)
            drDataRow("AmountOverrideAmount") = CType(objHotelSegment.AmountOverrideAmount, String)
            drDataRow("AmountOverrideCurrency") = CType(objHotelSegment.AmountOverrideCurrency, String)
            drDataRow("BookingSource") = CType(objHotelSegment.BookingSource, String)
            drDataRow("CorporateID") = CType(objHotelSegment.CorporateID, String)
            drDataRow("Crib") = CType(objHotelSegment.Crib, String)
            drDataRow("CribAmount") = CType(objHotelSegment.CribAmount, String)
            drDataRow("CribCurrency") = CType(objHotelSegment.CribCurrency, String)
            drDataRow("CribNbr") = CType(objHotelSegment.CribNbr, String)
            drDataRow("Currency") = CType(objHotelSegment.Currency, String)
            drDataRow("CustomerID") = CType(objHotelSegment.CustomerID, String)
            drDataRow("DailyIndicator") = CType(objHotelSegment.DailyIndicator, String)
            drDataRow("Deposit") = CType(objHotelSegment.Deposit, String)
            drDataRow("ExtraPerson") = CType(objHotelSegment.ExtraPerson, String)
            drDataRow("ExtraPersonAmount") = CType(objHotelSegment.ExtraPersonAmount, String)
            drDataRow("ExtraPersonCurrency") = CType(objHotelSegment.ExtraPersonCurrency, String)
            drDataRow("ExtraPersonNbr") = CType(objHotelSegment.ExtraPersonNbr, String)
            drDataRow("FamilyAmerican") = CType(objHotelSegment.FamilyAmerican, String)
            drDataRow("FamilyAmericanAmount") = CType(objHotelSegment.FamilyAmericanAmount, String)
            drDataRow("FamilyAmericanCurrency") = CType(objHotelSegment.FamilyAmericanCurrency, String)
            drDataRow("FamilyAmericanNbr") = CType(objHotelSegment.FamilyAmericanNbr, String)
            drDataRow("FamilyModified") = CType(objHotelSegment.FamilyModified, String)
            drDataRow("FamilyModifiedAmount") = CType(objHotelSegment.FamilyModifiedAmount, String)
            drDataRow("FamilyModifiedCurrency") = CType(objHotelSegment.FamilyModifiedCurrency, String)
            drDataRow("FamilyModifiedNbr") = CType(objHotelSegment.FamilyModifiedNbr, String)
            drDataRow("HoldingInformation") = CType(objHotelSegment.HoldingInformation, String)
            drDataRow("HotelMessage") = CType(objHotelSegment.HotelMessage, String)
            drDataRow("ModifiedAmerican") = CType(objHotelSegment.ModifiedAmerican, String)
            drDataRow("ModifiedAmericanAmount") = CType(objHotelSegment.ModifiedAmericanAmount, String)
            drDataRow("ModifiedAmericanCurrency") = CType(objHotelSegment.ModifiedAmericanCurrency, String)
            drDataRow("ModifiedAmericanNbr") = CType(objHotelSegment.ModifiedAmericanNbr, String)
            drDataRow("NbrOfRooms") = CType(objHotelSegment.NbrOfRooms, String)
            drDataRow("Occupancy") = CType(objHotelSegment.Occupancy, String)
            drDataRow("PropertyName") = CType(objHotelSegment.PropertyName, String)
            drDataRow("PropetyCode") = CType(objHotelSegment.PropetyCode, String)
            drDataRow("Rate") = CType(objHotelSegment.Rate, String)
            drDataRow("RateQuoted") = CType(objHotelSegment.RateQuoted, String)
            drDataRow("RateQuotedAmount") = CType(objHotelSegment.RateQuotedAmount, String)
            drDataRow("RateQuotedCurrency") = CType(objHotelSegment.RateQuotedCurrency, String)
            drDataRow("RollawayAdult") = CType(objHotelSegment.RollawayAdult, String)
            drDataRow("RollawayAdultAmount") = CType(objHotelSegment.RollawayAdultAmount, String)
            drDataRow("RollawayAdultCurrency") = CType(objHotelSegment.RollawayAdultCurrency, String)
            drDataRow("RollawayAdultNbr") = CType(objHotelSegment.RollawayAdultNbr, String)
            drDataRow("RollawayChild") = CType(objHotelSegment.RollawayChild, String)
            drDataRow("RollawayChildAmount") = CType(objHotelSegment.RollawayChildAmount, String)
            drDataRow("RollawayChildCurrency") = CType(objHotelSegment.RollawayChildCurrency, String)
            drDataRow("RollawayChildNbr") = CType(objHotelSegment.RollawayChildNbr, String)
            drDataRow("RoomOverride") = CType(objHotelSegment.RoomOverride, String)
            drDataRow("RoomRateCode") = CType(objHotelSegment.RoomRateCode, String)
            drDataRow("SafetyCompliance") = CType(objHotelSegment.SafetyCompliance, String)
            drDataRow("SegmentID") = CType(objHotelSegment.SegmentID, String)
            drDataRow("ServiceInformation") = CType(objHotelSegment.ServiceInformation, String)
            drDataRow("StatusCode") = CType(objHotelSegment.StatusCode, String)
            drDataRow("WrittenConfirmation") = CType(objHotelSegment.WrittenConfirmation, String)

            With objHotelSegment
                'Add Segments Association 
                strAsoc = ""
                If .Associations.Segments.count > 0 Then
                    For Each oAsoc In .Associations.Segments
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("SegmentAssociations") = strAsoc
                End If
                'Add Passenger Association 
                strAsoc = ""
                If .Associations.Passengers.count > 0 Then
                    For Each oAsoc In .Associations.Passengers
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("PaxAssociations") = strAsoc
                End If
            End With

            mdsDataSet.Tables("HotelSegment").Rows.Add(drDataRow)
        Next 'HotelSegment

        For Each objInvItineraryRmkElement In PNR.InvItineraryRmkElements
            drDataRow = mdsDataSet.Tables("InvItineraryRmkElements").NewRow
            drDataRow("ElementNo") = CType(objInvItineraryRmkElement.ElementNo, String)
            drDataRow("PassengerType") = CType(objInvItineraryRmkElement.PassengerType, String)
            drDataRow("Text") = CType(objInvItineraryRmkElement.Text, String)

            With objInvItineraryRmkElement
                'Add Segments Association 
                strAsoc = ""
                If .Associations.Segments.count > 0 Then
                    For Each oAsoc In .Associations.Segments
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("SegmentAssociations") = strAsoc
                End If
                'Add Passenger Association 
                strAsoc = ""
                If .Associations.Passengers.count > 0 Then
                    For Each oAsoc In .Associations.Passengers
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("PaxAssociations") = strAsoc
                End If
            End With

            mdsDataSet.Tables("InvItineraryRmkElements").Rows.Add(drDataRow)
        Next  'InvItineraryRmkElements

        For Each objInvoiceRemarkElement In PNR.InvoiceRemarkElements
            drDataRow = mdsDataSet.Tables("InvoiceRemarkElements").NewRow
            drDataRow("ElementNo") = CType(objInvoiceRemarkElement.ElementNo, String)
            drDataRow("LineNbr") = CType(objInvoiceRemarkElement.LineNbr, String)
            drDataRow("Text") = CType(objInvoiceRemarkElement.Text, String)

            With objInvoiceRemarkElement
                'Add Segments Association 
                strAsoc = ""
                If .Associations.Segments.count > 0 Then
                    For Each oAsoc In .Associations.Segments
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("SegmentAssociations") = strAsoc
                End If
                'Add Passenger Association 
                strAsoc = ""
                If .Associations.Passengers.count > 0 Then
                    For Each oAsoc In .Associations.Passengers
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("PaxAssociations") = strAsoc
                End If
            End With

            mdsDataSet.Tables("InvoiceRemarkElements").Rows.Add(drDataRow)
        Next 'InvoiceRemarkElements

        For Each objItineraryInvRmkElement In PNR.ItineraryInvRmkElements
            drDataRow = mdsDataSet.Tables("ItineraryInvRmkElements").NewRow
            drDataRow("ElementNo") = CType(objItineraryInvRmkElement.ElementNo, String)
            drDataRow("LineNbr") = CType(objItineraryInvRmkElement.LineNbr, String)
            drDataRow("Text") = CType(objItineraryInvRmkElement.Text, String)

            With objItineraryInvRmkElement
                'Add Segments Association 
                strAsoc = ""
                If .Associations.Segments.count > 0 Then
                    For Each oAsoc In .Associations.Segments
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("SegmentAssociations") = strAsoc
                End If
                'Add Passenger Association 
                strAsoc = ""
                If .Associations.Passengers.count > 0 Then
                    For Each oAsoc In .Associations.Passengers
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("PaxAssociations") = strAsoc
                End If
            End With

            mdsDataSet.Tables("ItineraryInvRmkElements").Rows.Add(drDataRow)
        Next  'ItineraryInvRmkElements

        For Each objItineraryRemarkElement In PNR.ItineraryRemarkElements
            drDataRow = mdsDataSet.Tables("ItineraryRemarkElements").NewRow
            drDataRow("ElementNo") = CType(objItineraryRemarkElement.ElementNo, String)
            drDataRow("Text") = CType(objItineraryRemarkElement.Text, String)

            With objItineraryRemarkElement
                'Add Segments Association 
                strAsoc = ""
                If .Associations.Segments.count > 0 Then
                    For Each oAsoc In .Associations.Segments
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("SegmentAssociations") = strAsoc
                End If
                'Add Passenger Association 
                strAsoc = ""
                If .Associations.Passengers.count > 0 Then
                    For Each oAsoc In .Associations.Passengers
                        strAsoc = oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("PaxAssociations") = strAsoc
                End If
            End With

            mdsDataSet.Tables("ItineraryRemarkElements").Rows.Add(drDataRow)
        Next 'ItineraryRemarkElements

        For Each objMailingAddressElement In PNR.MailingAddressElements
            drDataRow = mdsDataSet.Tables("MailingAddressElements").NewRow
            drDataRow("ElementNo") = CType(objMailingAddressElement.ElementNo, String)
            drDataRow("AddressData") = CType(objMailingAddressElement.AddressData, String)
            drDataRow("NbrOfLines") = CType(objMailingAddressElement.NbrOfLines, String)
            drDataRow("Text") = CType(objMailingAddressElement.Text, String)

            With objMailingAddressElement
                'Add Segments Association 
                strAsoc = ""
                If .Associations.Segments.count > 0 Then
                    For Each oAsoc In .Associations.Segments
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("SegmentAssociations") = strAsoc
                End If
                'Add Passenger Association 
                strAsoc = ""
                If .Associations.Passengers.count > 0 Then
                    For Each oAsoc In .Associations.Passengers
                        strAsoc = oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("PaxAssociations") = strAsoc
                End If
            End With

            mdsDataSet.Tables("MailingAddressElements").Rows.Add(drDataRow)
        Next  'MailingAddressElements

        For Each objMemoSegment In PNR.MemoSegments
            drDataRow = mdsDataSet.Tables("MemoSegments").NewRow
            drDataRow("ElementNo") = CType(objMemoSegment.ElementNo, String)
            drDataRow("City") = CType(objMemoSegment.City, String)
            drDataRow("Date") = CType(objMemoSegment.Date, String)
            drDataRow("NbrInParty") = CType(objMemoSegment.NbrInParty, String)
            drDataRow("ProviderIndicator") = CType(objMemoSegment.ProviderIndicator, String)
            drDataRow("StatusCode") = CType(objMemoSegment.StatusCode, String)
            drDataRow("Text") = CType(objMemoSegment.Text, String)

            With objMemoSegment
                'Add Segments Association 
                strAsoc = ""
                If .Associations.Segments.count > 0 Then
                    For Each oAsoc In .Associations.Segments
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("SegmentAssociations") = strAsoc
                End If
                'Add Passenger Association 
                If .Associations.Passengers.count > 0 Then
                    For Each oAsoc In .Associations.Passengers
                        strAsoc = oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("PaxAssociations") = strAsoc
                End If
            End With

            mdsDataSet.Tables("MemoSegments").Rows.Add(drDataRow)
        Next 'MemoSegments

        For Each objNameElement In PNR.NameElements
            drDataRow = mdsDataSet.Tables("NameElement").NewRow()
            drDataRow("ElementNo") = CType(objNameElement.ElementNo, String)
            drDataRow("LastName") = CType(objNameElement.LastName, String)
            drDataRow("FirstName") = CType(objNameElement.Initial, String)
            drDataRow("Text") = CType(objNameElement.Text, String)
            drDataRow("CabinBaggage") = CType(objNameElement.CabinBaggage, String)
            drDataRow("ExtraSeat") = CType(objNameElement.ExtraSeat, String)
            drDataRow("ID") = CType(objNameElement.ID, String)
            drDataRow("Infant") = CType(objNameElement.Infant, String)
            drDataRow("InfantInitial") = CType(objNameElement.InfantInitial, String)
            drDataRow("InfantLastName") = CType(objNameElement.InfantLastName, String)
            drDataRow("PassengerType") = CType(objNameElement.PassengerType, String)

            mdsDataSet.Tables("NameElement").Rows.Add(drDataRow)

            ''INFANTES
            'If Len(CType(objNameElement.Infant, String)) > 0 Then
            '  drDataRow = mdsDataSet.Tables("NameElement").NewRow()
            '  drDataRow("ElementNo") = CType(objNameElement.ElementNo, String) & "100"
            '  drDataRow("LastName") = CType(objNameElement.InfantInitial, String)
            '  drDataRow("FirstName") = CType(objNameElement.InfantLastName, String)
            '  drDataRow("Text") = CType(objNameElement.Text, String)
            '  drDataRow("CabinBaggage") = CType(objNameElement.CabinBaggage, String)
            '  drDataRow("ExtraSeat") = CType(objNameElement.ExtraSeat, String)
            '  drDataRow("ID") = CType(objNameElement.ID, String)
            '  drDataRow("Infant") = CType(objNameElement.Infant, String)
            '  'drDataRow("InfantInitial") = 
            '  'drDataRow("InfantLastName") = 
            '  drDataRow("PassengerType") = CType(objNameElement.PassengerType, String)
            '  mdsDataSet.Tables("NameElement").Rows.Add(drDataRow)
            'End If
            ''FIN INFANTES
            ''Si se genero mas de un tkt por Pax
            ''En caso de 2 aerolineas
            'If blnDuplicateNames Then
            '  drDataRow = mdsDataSet.Tables("NameElement").NewRow()
            '  drDataRow("ElementNo") = CType(objNameElement.ElementNo, String) & "120"
            '  drDataRow("LastName") = CType(objNameElement.LastName, String)
            '  drDataRow("FirstName") = CType(objNameElement.Initial, String)
            '  drDataRow("Text") = CType(objNameElement.Text, String)
            '  drDataRow("CabinBaggage") = CType(objNameElement.CabinBaggage, String)
            '  drDataRow("ExtraSeat") = CType(objNameElement.ExtraSeat, String)
            '  drDataRow("ID") = CType(objNameElement.ID, String)
            '  drDataRow("Infant") = CType(objNameElement.Infant, String)
            '  drDataRow("InfantInitial") = CType(objNameElement.InfantInitial, String)
            '  drDataRow("InfantLastName") = CType(objNameElement.InfantLastName, String)
            '  drDataRow("PassengerType") = CType(objNameElement.PassengerType, String)

            '  mdsDataSet.Tables("NameElement").Rows.Add(drDataRow)

            'End If



        Next 'NameElement

        For Each objOtherServiceElement In PNR.OtherServiceElements
            drDataRow = mdsDataSet.Tables("OtherServiceElements").NewRow
            drDataRow("ElementNo") = CType(objOtherServiceElement.ElementNo, String)
            drDataRow("Airline") = CType(objOtherServiceElement.Airline, String)
            drDataRow("Text") = CType(objOtherServiceElement.Text, String)

            With objOtherServiceElement
                'Add Segments Association 
                strAsoc = ""
                If .Associations.Segments.count > 0 Then
                    For Each oAsoc In .Associations.Segments
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("SegmentAssociations") = strAsoc
                End If
                'Add Passenger Association
                strAsoc = ""
                If .Associations.Passengers.count > 0 Then
                    For Each oAsoc In .Associations.Passengers
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("PaxAssociations") = strAsoc
                End If
            End With

            mdsDataSet.Tables("OtherServiceElements").Rows.Add(drDataRow)
        Next 'OtherServiceElements

        For Each objOptionQueueElement In PNR.OptionQueueElements
            drDataRow = mdsDataSet.Tables("OptionQueueElements").NewRow
            drDataRow("ElementNo") = CType(objOptionQueueElement.ElementNo, String)
            drDataRow("Date") = CType(objOptionQueueElement.Date, String)
            drDataRow("OfficeId") = CType(objOptionQueueElement.OfficeId, String)
            drDataRow("QueueCategory") = CType(objOptionQueueElement.QueueCategory, String)
            drDataRow("Text") = CType(objOptionQueueElement.Text, String)

            With objOptionQueueElement
                'Add Segments Association 
                strAsoc = ""
                If .Associations.Segments.count > 0 Then
                    For Each oAsoc In .Associations.Segments
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("SegmentAssociations") = strAsoc
                End If
                'Add Passenger Association 
                strAsoc = ""
                If .Associations.Passengers.count > 0 Then
                    For Each oAsoc In .Associations.Passengers
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("PaxAssociations") = strAsoc
                End If
            End With

            mdsDataSet.Tables("OptionQueueElements").Rows.Add(drDataRow)
        Next 'OptionQueueElements

        For Each objOverrideInvTotalElement In PNR.OverrideInvoiceTotalElements
            drDataRow = mdsDataSet.Tables("OverrideInvoiceTotalElements").NewRow
            drDataRow("ElementNo") = CType(objOverrideInvTotalElement.ElementNo, String)
            drDataRow("Date") = CType(objOverrideInvTotalElement.Amount, String)
            drDataRow("OfficeId") = CType(objOverrideInvTotalElement.Currency, String)
            drDataRow("Text") = CType(objOverrideInvTotalElement.Text, String)

            With objOverrideInvTotalElement
                'Add Segments Association 
                strAsoc = ""
                If .Associations.Segments.count > 0 Then
                    For Each oAsoc In .Associations.Segments
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("SegmentAssociations") = strAsoc
                End If
                'Add Passenger Association 
                strAsoc = ""
                If .Associations.Passengers.count > 0 Then
                    For Each oAsoc In .Associations.Passengers
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("PaxAssociations") = strAsoc
                End If
            End With

            mdsDataSet.Tables("OverrideInvoiceTotalElements").Rows.Add(drDataRow)
        Next 'OverrideInvoiceTotalElements

        For Each objPhoneElement In PNR.PhoneElements
            drDataRow = mdsDataSet.Tables("PhoneElements").NewRow
            drDataRow("ElementNo") = CType(objPhoneElement.ElementNo, String)
            drDataRow("Text") = CType(objPhoneElement.Text, String)

            With objPhoneElement
                'Add Segments Association 
                strAsoc = ""
                If .Associations.Segments.count > 0 Then
                    For Each oAsoc In .Associations.Segments
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("SegmentAssociations") = strAsoc
                End If
                'Add Passenger Association 
                strAsoc = ""
                If .Associations.Passengers.count > 0 Then
                    For Each oAsoc In .Associations.Passengers
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("PaxAssociations") = strAsoc
                End If
            End With

            mdsDataSet.Tables("PhoneElements").Rows.Add(drDataRow)
        Next 'PhoneElements

        For Each objPrintAgencyDueDateElement In PNR.PrintAgencyDueDateElements
            drDataRow = mdsDataSet.Tables("PrintAgencyDueDateElements").NewRow
            drDataRow("ElementNo") = CType(objPrintAgencyDueDateElement.ElementNo, String)
            drDataRow("LineNbr") = CType(objPrintAgencyDueDateElement.LineNbr, String)
            drDataRow("Text") = CType(objPrintAgencyDueDateElement.Text, String)

            With objPrintAgencyDueDateElement
                'Add Segments Association 
                strAsoc = ""
                If .Associations.Segments.count > 0 Then
                    For Each oAsoc In .Associations.Segments
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("SegmentAssociations") = strAsoc
                End If
                'Add Passenger Association 
                strAsoc = ""
                If .Associations.Passengers.count > 0 Then
                    For Each oAsoc In .Associations.Passengers
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("PaxAssociations") = strAsoc
                End If
            End With

            mdsDataSet.Tables("PrintAgencyDueDateElements").Rows.Add(drDataRow)
        Next 'PrintAgencyDueDateElements

        For Each objProfileItineraryRmkElement In PNR.ProfileItineraryRmkElements
            drDataRow = mdsDataSet.Tables("ProfileItineraryRmkElements").NewRow
            drDataRow("ElementNo") = CType(objProfileItineraryRmkElement.ElementNo, String)
            drDataRow("LineNbr") = CType(objProfileItineraryRmkElement.LineNbr, String)
            drDataRow("Text") = CType(objProfileItineraryRmkElement.Text, String)

            With objProfileItineraryRmkElement
                'Add Segments Association 
                strAsoc = ""
                If .Associations.Segments.count > 0 Then
                    For Each oAsoc In .Associations.Segments
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("SegmentAssociations") = strAsoc
                End If
                'Add Passenger Association 
                strAsoc = ""
                If .Associations.Passengers.count > 0 Then
                    For Each oAsoc In .Associations.Passengers
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("PaxAssociations") = strAsoc
                End If
            End With

            mdsDataSet.Tables("ProfileItineraryRmkElements").Rows.Add(drDataRow)
        Next 'ProfileItineraryRmkElements

        For Each objRemarkElement In PNR.RemarkElements
            drDataRow = mdsDataSet.Tables("RemarkElement").NewRow
            drDataRow("ElementNo") = CType(objRemarkElement.ElementNo, String)
            drDataRow("FreeFlow") = CType(objRemarkElement.FreeFlow, String)
            drDataRow("Text") = CType(objRemarkElement.Text, String)
            drDataRow("ElementID") = CType(objRemarkElement.ElementID, String)

            With objRemarkElement
                'Add Segments Association 
                strAsoc = ""
                If .Associations.Segments.count > 0 Then
                    For Each oAsoc In .Associations.Segments
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("SegmentAssociations") = strAsoc
                End If
                'Add Passenger Association 
                strAsoc = ""
                If .Associations.Passengers.count > 0 Then
                    For Each oAsoc In .Associations.Passengers
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("PaxAssociations") = strAsoc
                End If
            End With

            mdsDataSet.Tables("RemarkElement").Rows.Add(drDataRow)
        Next 'RemarkElement

        For Each objServiceFeeAirElement In PNR.ServiceFeeAirElements
            drDataRow = mdsDataSet.Tables("ServiceFeeAirElements").NewRow
            drDataRow("ElementNo") = CType(objServiceFeeAirElement.ElementNo, String)
            drDataRow("FreeFlow") = CType(objServiceFeeAirElement.FreeFlow, String)
            drDataRow("Text") = CType(objServiceFeeAirElement.Text, String)
            drDataRow("Amount") = CType(objServiceFeeAirElement.Amount, String)
            drDataRow("Currency") = CType(objServiceFeeAirElement.Currency, String)

            With objServiceFeeAirElement
                'Add Segments Association 
                strAsoc = ""
                If .Associations.Segments.count > 0 Then
                    For Each oAsoc In .Associations.Segments
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("SegmentAssociations") = strAsoc
                End If
                'Add Passenger Association 
                strAsoc = ""
                If .Associations.Passengers.count > 0 Then
                    For Each oAsoc In .Associations.Passengers
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("PaxAssociations") = strAsoc
                End If
            End With

            mdsDataSet.Tables("ServiceFeeAirElements").Rows.Add(drDataRow)
        Next 'ServiceFeeAirElements

        For Each objSSRElement In PNR.SSRElements
            drDataRow = mdsDataSet.Tables("SSRElement").NewRow
            drDataRow("Airline") = CType(objSSRElement.Airline, String)
            drDataRow("Code") = CType(objSSRElement.Code, String)
            drDataRow("ElementID") = CType(objSSRElement.ElementID, String)
            drDataRow("ElementNo") = CType(objSSRElement.ElementNo, String)
            drDataRow("NbrOfPassengers") = CType(objSSRElement.NbrOfPassengers, String)
            drDataRow("StatusCode") = CType(objSSRElement.StatusCode, String)
            drDataRow("Text") = CType(objSSRElement.Text, String)

            With objSSRElement
                'Add Segments Association 
                strAsoc = ""
                If .Associations.Segments.count > 0 Then
                    For Each oAsoc In .Associations.Segments
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("SegmentAssociations") = strAsoc
                End If
                'Add Passenger Association 
                strAsoc = ""
                If .Associations.Passengers.count > 0 Then
                    For Each oAsoc In .Associations.Passengers
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("PaxAssociations") = strAsoc
                End If
            End With

            mdsDataSet.Tables("SSRElement").Rows.Add(drDataRow)
        Next 'SSRElement

        For Each objSSRFQTRElement In PNR.SSRfqtrElements
            drDataRow = mdsDataSet.Tables("SSRfqtrElements").NewRow
            drDataRow("Airline") = CType(objSSRFQTRElement.Airline, String)
            drDataRow("AirlineOfFrequentFlyerCard") = CType(objSSRFQTRElement.AirlineOfFrequentFlyerCard, String)
            drDataRow("ElementNo") = CType(objSSRFQTRElement.ElementNo, String)
            drDataRow("FrequentTravelerCode") = CType(objSSRFQTRElement.FrequentTravelerCode, String)
            drDataRow("FrequentTravelerNo") = CType(objSSRFQTRElement.FrequentTravelerNo, String)
            drDataRow("StatusCode") = CType(objSSRFQTRElement.StatusCode, String)
            drDataRow("Text") = CType(objSSRFQTRElement.Text, String)

            With objSSRFQTRElement
                'Add Segments Association 
                strAsoc = ""
                If .Associations.Segments.count > 0 Then
                    For Each oAsoc In .Associations.Segments
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("SegmentAssociations") = strAsoc
                End If
                'Add Passenger Association 
                strAsoc = ""
                If .Associations.Passengers.count > 0 Then
                    For Each oAsoc In .Associations.Passengers
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("PaxAssociations") = strAsoc
                End If
            End With

            mdsDataSet.Tables("SSRfqtrElements").Rows.Add(drDataRow)
        Next 'SSRfqtrElements

        For Each objSSRFQTSElement In PNR.SSRfqtsElements
            drDataRow = mdsDataSet.Tables("SSRfqtsElements").NewRow
            drDataRow("Airline") = CType(objSSRFQTSElement.Airline, String)
            drDataRow("AirlineOfFrequentFlyerCard") = CType(objSSRFQTSElement.AirlineOfFrequentFlyerCard, String)
            drDataRow("ElementNo") = CType(objSSRFQTSElement.ElementNo, String)
            drDataRow("FrequentTravelerCode") = CType(objSSRFQTSElement.FrequentTravelerCode, String)
            drDataRow("FrequentTravelerNo") = CType(objSSRFQTSElement.FrequentTravelerNo, String)
            drDataRow("StatusCode") = CType(objSSRFQTSElement.StatusCode, String)
            drDataRow("Text") = CType(objSSRFQTSElement.Text, String)

            With objSSRFQTSElement
                'Add Segments Association 
                strAsoc = ""
                If .Associations.Segments.count > 0 Then
                    For Each oAsoc In .Associations.Segments
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("SegmentAssociations") = strAsoc
                End If
                'Add Passenger Association 
                strAsoc = ""
                If .Associations.Passengers.count > 0 Then
                    For Each oAsoc In .Associations.Passengers
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("PaxAssociations") = strAsoc
                End If
            End With

            mdsDataSet.Tables("SSRfqtsElements").Rows.Add(drDataRow)
        Next 'SSRfqtsElements

        For Each objSSRFQTUElement In PNR.SSRfqtuElements
            drDataRow = mdsDataSet.Tables("SSRfqtuElements").NewRow
            drDataRow = mdsDataSet.Tables("SSRfqtsElements").NewRow
            drDataRow("Airline") = CType(objSSRFQTUElement.Airline, String)
            drDataRow("AirlineOfFrequentFlyerCard") = CType(objSSRFQTUElement.AirlineOfFrequentFlyerCard, String)
            drDataRow("ElementNo") = CType(objSSRFQTUElement.ElementNo, String)
            drDataRow("FrequentTravelerCode") = CType(objSSRFQTUElement.FrequentTravelerCode, String)
            drDataRow("FrequentTravelerNo") = CType(objSSRFQTUElement.FrequentTravelerNo, String)
            drDataRow("StatusCode") = CType(objSSRFQTUElement.StatusCode, String)
            drDataRow("Text") = CType(objSSRFQTUElement.Text, String)

            With objSSRFQTUElement
                'Add Segments Association 
                strAsoc = ""
                If .Associations.Segments.count > 0 Then
                    For Each oAsoc In .Associations.Segments
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("SegmentAssociations") = strAsoc
                End If
                'Add Passenger Association 
                strAsoc = ""
                If .Associations.Passengers.count > 0 Then
                    For Each oAsoc In .Associations.Passengers
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("PaxAssociations") = strAsoc
                End If
            End With

            mdsDataSet.Tables("SSRfqtuElements").Rows.Add(drDataRow)
        Next 'SSRfqtuElements

        For Each objSSRFQTVElement In PNR.SSRfqtvElements
            drDataRow = mdsDataSet.Tables("SSRfqtvElements").NewRow
            drDataRow("Airline") = CType(objSSRFQTVElement.Airline, String)
            drDataRow("AirlineOfFrequentFlyerCard") = CType(objSSRFQTVElement.AirlineOfFrequentFlyerCard, String)
            drDataRow("ElementNo") = CType(objSSRFQTVElement.ElementNo, String)
            drDataRow("FrequentTravelerCode") = CType(objSSRFQTVElement.FrequentTravelerCode, String)
            drDataRow("FrequentTravelerNo") = CType(objSSRFQTVElement.FrequentTravelerNo, String)
            drDataRow("StatusCode") = CType(objSSRFQTVElement.StatusCode, String)
            drDataRow("Text") = CType(objSSRFQTVElement.Text, String)

            With objSSRFQTVElement
                'Add Segments Association 
                strAsoc = ""
                If .Associations.Segments.count > 0 Then
                    For Each oAsoc In .Associations.Segments
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("SegmentAssociations") = strAsoc
                End If
                'Add Passenger Association 
                strAsoc = ""
                If .Associations.Passengers.count > 0 Then
                    For Each oAsoc In .Associations.Passengers
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("PaxAssociations") = strAsoc
                End If
            End With

            mdsDataSet.Tables("SSRfqtvElements").Rows.Add(drDataRow)
        Next 'SSRfqtvElements

        For Each objSSRFOIDElement In PNR.SSRFOIDElements
            drDataRow = mdsDataSet.Tables("SSRFOIDElements").NewRow
            drDataRow("Airline") = CType(objSSRFOIDElement.Airline, String)
            'drDataRow("AirlineOfFrequentFlyerCard") = CType(objSSRFOIDElement.IDCodesAndNumbers, String)
            drDataRow("IDCodesAndNumbers") = CType(objSSRFOIDElement.IDCodesAndNumbers, String)
            drDataRow("ElementNo") = CType(objSSRFOIDElement.ElementNo, String)
            drDataRow("Text") = CType(objSSRFOIDElement.Text, String)

            With objSSRFOIDElement
                'Add Segments Association 
                strAsoc = ""
                If .Associations.Segments.count > 0 Then
                    For Each oAsoc In .Associations.Segments
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("SegmentAssociations") = strAsoc
                End If
                'Add Passenger Association 
                strAsoc = ""
                If .Associations.Passengers.count > 0 Then
                    For Each oAsoc In .Associations.Passengers
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("PaxAssociations") = strAsoc
                End If
            End With

            mdsDataSet.Tables("SSRFOIDElements").Rows.Add(drDataRow)
        Next 'SSRFOIDElements

        For Each objSSRPSPTElement In PNR.SSRPSPTElements
            drDataRow = mdsDataSet.Tables("SSRPSPTElements").NewRow
            drDataRow("Airline") = CType(objSSRPSPTElement.Airline, String)
            drDataRow("ElementNo") = CType(objSSRPSPTElement.ElementNo, String)
            drDataRow("Text") = CType(objSSRPSPTElement.Text, String)

            With objSSRPSPTElement
                'Add Segments Association 
                strAsoc = ""
                If .Associations.Segments.count > 0 Then
                    For Each oAsoc In .Associations.Segments
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("SegmentAssociations") = strAsoc
                End If
                'Add Passenger Association 
                strAsoc = ""
                If .Associations.Passengers.count > 0 Then
                    For Each oAsoc In .Associations.Passengers
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("PaxAssociations") = strAsoc
                End If
            End With

            mdsDataSet.Tables("SSRPSPTElements").Rows.Add(drDataRow)
        Next 'SSRPSPTElements

        For Each objSSRSeatElement In PNR.SSRSeatElements
            drDataRow = mdsDataSet.Tables("SSRSeatElements").NewRow
            drDataRow("Airline") = CType(objSSRSeatElement.Airline, String)
            drDataRow("AirportPair") = CType(objSSRSeatElement.AirportPair, String)
            drDataRow("ElementNo") = CType(objSSRSeatElement.ElementNo, String)
            drDataRow("NbrInParty") = CType(objSSRSeatElement.NbrInParty, String)
            drDataRow("RequestType") = CType(objSSRSeatElement.RequestType, String)
            drDataRow("SeatData") = CType(objSSRSeatElement.SeatData, String)
            drDataRow("StatusCode") = CType(objSSRSeatElement.StatusCode, String)
            drDataRow("Text") = CType(objSSRSeatElement.Text, String)

            With objSSRSeatElement
                'Add Segments Association 
                strAsoc = ""
                If .Associations.Segments.count > 0 Then
                    For Each oAsoc In .Associations.Segments
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("SegmentAssociations") = strAsoc
                End If
                'Add Passenger Association 
                strAsoc = ""
                If .Associations.Passengers.count > 0 Then
                    For Each oAsoc In .Associations.Passengers
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("PaxAssociations") = strAsoc
                End If
            End With

            mdsDataSet.Tables("SSRSeatElements").Rows.Add(drDataRow)
        Next 'SSRSeatElements

        For Each objTicketElement In PNR.TicketElements
            drDataRow = mdsDataSet.Tables("TicketElements").NewRow
            drDataRow("Action") = CType(objTicketElement.Action, String)
            drDataRow("AFFlag") = CType(objTicketElement.AFFlag, String)
            drDataRow("ElementNo") = CType(objTicketElement.ElementNo, String)
            drDataRow("Date") = CType(objTicketElement.Date, String)
            drDataRow("DocumentPrintOption") = CType(objTicketElement.DocumentPrintOption, String)
            drDataRow("ETAirlineCode") = CType(objTicketElement.ETAirlineCode, String)
            drDataRow("Location") = CType(objTicketElement.Location, String)
            drDataRow("QueueCategory") = CType(objTicketElement.QueueCategory, String)
            drDataRow("Text") = CType(objTicketElement.Text, String)
            drDataRow("Time") = CType(objTicketElement.Time, String)
            drDataRow("Time2") = CType(objTicketElement.Time2, String)

            With objTicketElement
                'Add Segments Association 
                strAsoc = ""
                If .Associations.Segments.count > 0 Then
                    For Each oAsoc In .Associations.Segments
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("SegmentAssociations") = strAsoc
                End If
                'Add Passenger Association 
                strAsoc = ""
                If .Associations.Passengers.count > 0 Then
                    For Each oAsoc In .Associations.Passengers
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("PaxAssociations") = strAsoc
                End If
            End With

            mdsDataSet.Tables("TicketElements").Rows.Add(drDataRow)
        Next 'TicketElements

        For Each objTicketingAirlineElement In PNR.TicketingAirlineElements
            drDataRow = mdsDataSet.Tables("TicketingAirlineElement").NewRow
            drDataRow("Carrier") = CType(objTicketingAirlineElement.Carrier, String)
            drDataRow("ElementID") = CType(objTicketingAirlineElement.ElementID, String)
            drDataRow("ElementNo") = CType(objTicketingAirlineElement.ElementNo, String)
            drDataRow("PassengerType") = CType(objTicketingAirlineElement.PassengerType, String)
            drDataRow("Text") = CType(objTicketingAirlineElement.Text, String)

            With objTicketingAirlineElement
                'Add Segments Association 
                strAsoc = ""
                If .Associations.Segments.count > 0 Then
                    For Each oAsoc In .Associations.Segments
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("SegmentAssociations") = strAsoc
                End If
                'Add Passenger Association 
                strAsoc = ""
                If .Associations.Passengers.count > 0 Then
                    For Each oAsoc In .Associations.Passengers
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("PaxAssociations") = strAsoc
                End If
            End With

            mdsDataSet.Tables("TicketingAirlineElement").Rows.Add(drDataRow)
        Next 'TicketingAirlineElement

        For Each objTotalPriceElement In PNR.TotalPriceElements
            drDataRow = mdsDataSet.Tables("TotalPriceElement").NewRow
            drDataRow("ElementNo") = CType(objTotalPriceElement.ElementNo, String)
            drDataRow("Amount") = CType(objTotalPriceElement.Amount, String)
            drDataRow("Currency") = CType(objTotalPriceElement.Currency, String)
            drDataRow("Text") = CType(objTotalPriceElement.Text, String)

            mdsDataSet.Tables("TotalPriceElement").Rows.Add(drDataRow)
        Next 'TotalPriceElement

        For Each objTravelAssistanceElement In PNR.TravelAssistanceElements
            drDataRow = mdsDataSet.Tables("TravelAssistanceElement").NewRow
            drDataRow("BeneficiaryNames") = CType(objTravelAssistanceElement.BeneficiaryNames, String)
            drDataRow("CommissionPercentage") = CType(objTravelAssistanceElement.CommissionPercentage, String)
            drDataRow("ConfirmationNumber") = CType(objTravelAssistanceElement.ConfirmationNumber, String)
            drDataRow("Country") = CType(objTravelAssistanceElement.Country, String)
            drDataRow("CoverageAmount") = CType(objTravelAssistanceElement.CoverageAmount, String)
            drDataRow("CoverageCurrency") = CType(objTravelAssistanceElement.CoverageCurrency, String)
            drDataRow("DateOfBirth") = CType(objTravelAssistanceElement.DateOfBirth, String)
            drDataRow("DestinationZone") = CType(objTravelAssistanceElement.DestinationZone, String)
            drDataRow("ElementID") = CType(objTravelAssistanceElement.ElementID, String)
            drDataRow("ElementNo") = CType(objTravelAssistanceElement.ElementNo, String)
            drDataRow("FareDiscount") = CType(objTravelAssistanceElement.FareDiscount, String)
            drDataRow("NameOfPersonInsured") = CType(objTravelAssistanceElement.NameOfPersonInsured, String)
            drDataRow("NannyName") = CType(objTravelAssistanceElement.NannyName, String)
            drDataRow("NumberInParty") = CType(objTravelAssistanceElement.NumberInParty, String)
            drDataRow("PremiumAmount") = CType(objTravelAssistanceElement.PremiumAmount, String)
            drDataRow("PremiumCurrency") = CType(objTravelAssistanceElement.PremiumCurrency, String)
            drDataRow("Product") = CType(objTravelAssistanceElement.Product, String)
            drDataRow("ProviderCode") = CType(objTravelAssistanceElement.ProviderCode, String)
            drDataRow("Status") = CType(objTravelAssistanceElement.Status, String)
            drDataRow("SubscriberAddress") = CType(objTravelAssistanceElement.SubscriberAddress, String)
            drDataRow("SubscriberName") = CType(objTravelAssistanceElement.SubscriberName, String)
            drDataRow("SubstituteName") = CType(objTravelAssistanceElement.SubstituteName, String)
            drDataRow("SupInformation") = CType(objTravelAssistanceElement.SupInformation, String)
            drDataRow("Text") = CType(objTravelAssistanceElement.Text, String)
            drDataRow("TotalValueAmount") = CType(objTravelAssistanceElement.TotalValueAmount, String)
            drDataRow("TotalValueCurrency") = CType(objTravelAssistanceElement.TotalValueCurrency, String)
            drDataRow("TourOperatorCode") = CType(objTravelAssistanceElement.TourOperatorCode, String)
            drDataRow("TripArrivalDate") = CType(objTravelAssistanceElement.TripArrivalDate, String)
            drDataRow("TripDepartureDate") = CType(objTravelAssistanceElement.TripDepartureDate, String)
            drDataRow("TripType") = CType(objTravelAssistanceElement.TripType, String)

            With objTravelAssistanceElement
                'Add Segments Association 
                strAsoc = ""
                If .Associations.Segments.count > 0 Then
                    For Each oAsoc In .Associations.Segments
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("SegmentAssociations") = strAsoc
                End If
                'Add Passenger Association 
                strAsoc = ""
                If .Associations.Passengers.count > 0 Then
                    For Each oAsoc In .Associations.Passengers
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("PaxAssociations") = strAsoc
                End If
            End With

            mdsDataSet.Tables("TravelAssistanceElement").Rows.Add(drDataRow)
        Next 'TravelAssistanceElement     

        For Each objTrainSegment In PNR.TrainSegments
            drDataRow = mdsDataSet.Tables("TrainSegments").NewRow
            drDataRow("ElementNo") = CType(objTrainSegment.ElementNo, String)
            drDataRow("AccessIndicator") = CType(objTrainSegment.AccessIndicator, String)
            drDataRow("AccessSourceTag") = CType(objTrainSegment.AccessSourceTag, String)
            drDataRow("ArrivalTime") = CType(objTrainSegment.ArrivalTime, String)
            drDataRow("BoardCity") = CType(objTrainSegment.BoardCity, String)
            drDataRow("ClassOfService") = CType(objTrainSegment.ClassOfService, String)
            drDataRow("DayChange") = CType(objTrainSegment.DayChange, String)
            drDataRow("DayOfWeek") = CType(objTrainSegment.DayOfWeek, String)
            drDataRow("DepartureDate") = CType(objTrainSegment.DepartureDate, String)
            drDataRow("DepartureTime") = CType(objTrainSegment.DepartureTime, String)
            drDataRow("NbrInParty") = CType(objTrainSegment.NbrInParty, String)
            drDataRow("OffPointCity") = CType(objTrainSegment.OffPointCity, String)
            drDataRow("ProviderFreeflowMessage") = CType(objTrainSegment.ProviderFreeflowMessage, String)
            drDataRow("RoomNo") = CType(objTrainSegment.RoomNo, String)
            drDataRow("SegmentID") = CType(objTrainSegment.SegmentID, String)
            drDataRow("SegmentService") = CType(objTrainSegment.SegmentService, String)
            drDataRow("ServiceProvider") = CType(objTrainSegment.ServiceProvider, String)
            drDataRow("StatusCode") = CType(objTrainSegment.StatusCode, String)
            drDataRow("SystemProvider") = CType(objTrainSegment.SystemProvider, String)
            drDataRow("TrainCarNo") = CType(objTrainSegment.TrainCarNo, String)
            drDataRow("Text") = CType(objTrainSegment.Text, String)
            drDataRow("TransportModeType") = CType(objTrainSegment.TransportModeType, String)

            With objTrainSegment
                'Add Segments Association 
                strAsoc = ""
                If .Associations.Segments.count > 0 Then
                    For Each oAsoc In .Associations.Segments
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("SegmentAssociations") = strAsoc
                End If
                'Add Passenger Association 
                strAsoc = ""
                If .Associations.Passengers.count > 0 Then
                    For Each oAsoc In .Associations.Passengers
                        strAsoc = strAsoc & oAsoc.ElementNo & ","
                    Next
                    strAsoc = Mid(strAsoc, 1, Len(strAsoc) - 1)
                    drDataRow("PaxAssociations") = strAsoc
                End If
            End With

            mdsDataSet.Tables("TrainSegments").Rows.Add(drDataRow)
        Next 'TrainSegment




        '''''Unificar todos los tipos de segmentos aereos

        Dim intIndex As Integer
        Dim intIndex1 As Integer
        Dim strCiudad As String
        Dim tiempo As Integer

        Try
            Call CrearTablaSegmentosAereos()

            ''''
            drDataRow = mdsDataSet.Tables("AirSegment").NewRow()

            '''

            For intIndex = 0 To mdsDataSet.Tables("AirArnkSegments").Rows.Count - 1
                drDataRow = mdtSegmentosAereos.NewRow
                drDataRow("ElementNo") = mdsDataSet.Tables("AirArnkSegments").Rows(intIndex).Item("ElementNo")
                drDataRow("TipoSegmento") = "Arnk"
                drDataRow("DepartureDate") = CType(mdsDataSet.Tables("AirArnkSegments").Rows(intIndex).Item("DepartureDate"), DateTime)
                drDataRow("FlightNo") = "0000"
                drDataRow("Class") = "A"
                drDataRow("BoardPoint") = "000"
                drDataRow("OffPoint") = "000"
                If IsDBNull(mdsDataSet.Tables("AirArnkSegments").Rows(intIndex).Item("SegmentAssociations")) Then
                    drDataRow("SegmentAssociations") = ""
                Else
                    drDataRow("SegmentAssociations") = CType(mdsDataSet.Tables("AirArnkSegments").Rows(intIndex).Item("SegmentAssociations"), String)
                End If
                If IsDBNull(mdsDataSet.Tables("AirArnkSegments").Rows(intIndex).Item("PaxAssociations")) Then
                    drDataRow("PaxAssociations") = ""
                Else
                    drDataRow("PaxAssociations") = CType(mdsDataSet.Tables("AirArnkSegments").Rows(intIndex).Item("PaxAssociations"), String)
                End If



                mdtSegmentosAereos.Rows.Add(drDataRow)
            Next

            For intIndex = 0 To mdsDataSet.Tables("AirFlownSegments").Rows.Count - 1
                drDataRow = mdtSegmentosAereos.NewRow
                drDataRow("ElementNo") = CType(mdsDataSet.Tables("AirFlownSegments").Rows(intIndex).Item("ElementNo"), Int32)
                drDataRow("TipoSegmento") = "Flown"
                drDataRow("FlightNo") = CType(mdsDataSet.Tables("AirFlownSegments").Rows(intIndex).Item("FlightNo"), String)
                drDataRow("Class") = CType(mdsDataSet.Tables("AirFlownSegments").Rows(intIndex).Item("Class"), String)
                drDataRow("DepartureDate") = CType(mdsDataSet.Tables("AirFlownSegments").Rows(intIndex).Item("DepartureDate"), DateTime)
                drDataRow("BoardPoint") = CType(mdsDataSet.Tables("AirFlownSegments").Rows(intIndex).Item("BoardPoint"), String)
                drDataRow("OffPoint") = CType(mdsDataSet.Tables("AirFlownSegments").Rows(intIndex).Item("OffPoint"), String)
                If IsDBNull(mdsDataSet.Tables("AirFlownSegments").Rows(intIndex).Item("SegmentAssociations")) Then
                    drDataRow("SegmentAssociations") = ""
                Else
                    drDataRow("SegmentAssociations") = CType(mdsDataSet.Tables("AirFlownSegments").Rows(intIndex).Item("SegmentAssociations"), String)
                End If
                If IsDBNull(mdsDataSet.Tables("AirFlownSegments").Rows(intIndex).Item("PaxAssociations")) Then
                    drDataRow("PaxAssociations") = ""
                Else
                    drDataRow("PaxAssociations") = CType(mdsDataSet.Tables("AirFlownSegments").Rows(intIndex).Item("PaxAssociations"), String)
                End If



                mdtSegmentosAereos.Rows.Add(drDataRow)
            Next

            For intIndex = 0 To mdsDataSet.Tables("AirOpenSegments").Rows.Count - 1
                drDataRow = mdtSegmentosAereos.NewRow
                drDataRow("ElementNo") = CType(mdsDataSet.Tables("AirOpenSegments").Rows(intIndex).Item("ElementNo"), Int32)
                drDataRow("TipoSegmento") = "Open"
                drDataRow("Class") = CType(mdsDataSet.Tables("AirOpenSegments").Rows(intIndex).Item("Class"), String)
                drDataRow("DepartureDate") = CType(mdsDataSet.Tables("AirOpenSegments").Rows(intIndex).Item("DepartureDate"), DateTime)
                drDataRow("BoardPoint") = CType(mdsDataSet.Tables("AirOpenSegments").Rows(intIndex).Item("BoardPoint"), String)
                drDataRow("OffPoint") = CType(mdsDataSet.Tables("AirOpenSegments").Rows(intIndex).Item("OffPoint"), String)
                drDataRow("FlightNo") = "0000"
                If IsDBNull(mdsDataSet.Tables("AirOpenSegments").Rows(intIndex).Item("SegmentAssociations")) Then
                    drDataRow("SegmentAssociations") = ""
                Else
                    drDataRow("SegmentAssociations") = CType(mdsDataSet.Tables("AirOpenSegments").Rows(intIndex).Item("SegmentAssociations"), String)
                End If

                If IsDBNull(mdsDataSet.Tables("AirOpenSegments").Rows(intIndex).Item("PaxAssociations")) Then
                    drDataRow("PaxAssociations") = ""
                Else
                    drDataRow("PaxAssociations") = CType(mdsDataSet.Tables("AirOpenSegments").Rows(intIndex).Item("PaxAssociations"), String)
                End If

                mdtSegmentosAereos.Rows.Add(drDataRow)
            Next

            For intIndex = 0 To mdsDataSet.Tables("AirSegment").Rows.Count - 1
                drDataRow = mdtSegmentosAereos.NewRow
                drDataRow("ElementNo") = CType(mdsDataSet.Tables("AirSegment").Rows(intIndex).Item("ElementNo"), Int32)
                drDataRow("TipoSegmento") = "Air"
                drDataRow("Aerolinea") = CType(mdsDataSet.Tables("AirSegment").Rows(intIndex).Item("Airline"), String)
                drDataRow("FlightNo") = CType(mdsDataSet.Tables("AirSegment").Rows(intIndex).Item("FlightNo"), String)
                drDataRow("Class") = CType(mdsDataSet.Tables("AirSegment").Rows(intIndex).Item("Class"), String)
                drDataRow("DepartureDate") = CType(mdsDataSet.Tables("AirSegment").Rows(intIndex).Item("DepartureDate"), DateTime)
                drDataRow("BoardPoint") = CType(mdsDataSet.Tables("AirSegment").Rows(intIndex).Item("BoardPoint"), String)
                drDataRow("OffPoint") = CType(mdsDataSet.Tables("AirSegment").Rows(intIndex).Item("OffPoint"), String)

                If IsDBNull(mdsDataSet.Tables("AirSegment").Rows(intIndex).Item("SegmentAssociations")) Then
                    drDataRow("SegmentAssociations") = ""
                Else
                    drDataRow("SegmentAssociations") = CType(mdsDataSet.Tables("AirSegment").Rows(intIndex).Item("SegmentAssociations"), String)
                End If
                If IsDBNull(mdsDataSet.Tables("AirSegment").Rows(intIndex).Item("PaxAssociations")) Then
                    drDataRow("PaxAssociations") = ""
                Else
                    drDataRow("PaxAssociations") = CType(mdsDataSet.Tables("AirSegment").Rows(intIndex).Item("PaxAssociations"), String)
                End If

                mdtSegmentosAereos.Rows.Add(drDataRow)
            Next

            Dim prodView As DataView = New DataView(mdtSegmentosAereos, _
                                                  "", _
                                                  "ElementNo", _
                                                 DataViewRowState.CurrentRows)

            Dim dtSegmentosAereos As DataTable
            dtSegmentosAereos = mdtSegmentosAereos.Clone()
            mdsDataSet.Tables.Add(dtSegmentosAereos)

            For intIndex = 0 To prodView.Count - 1
                drDataRow = mdsDataSet.Tables("SegmentosAereos").NewRow
                drDataRow("ElementNo") = prodView.Item(intIndex).Item("ElementNo")
                drDataRow("ConsecutivoSegmento") = intIndex + 1
                drDataRow("TipoSegmento") = prodView.Item(intIndex).Item("TipoSegmento")
                drDataRow("Aerolinea") = prodView.Item(intIndex).Item("Aerolinea")
                drDataRow("FlightNo") = prodView.Item(intIndex).Item("FlightNo")
                drDataRow("Class") = prodView.Item(intIndex).Item("Class")
                drDataRow("DepartureDate") = prodView.Item(intIndex).Item("DepartureDate")
                drDataRow("BoardPoint") = prodView.Item(intIndex).Item("BoardPoint")
                drDataRow("OffPoint") = prodView.Item(intIndex).Item("OffPoint")
                drDataRow("SegmentAssociations") = prodView.Item(intIndex).Item("SegmentAssociations")
                drDataRow("PaxAssociations") = prodView.Item(intIndex).Item("PaxAssociations")

                mdsDataSet.Tables("SegmentosAereos").Rows.Add(drDataRow)
            Next
        Catch ex As Exception
            Me.MessageError = "Cargando Segmentos"
        End Try
        '''''Fin Unificar todos los tipos de segmentos aereos
    End Function

    Private Sub CrearTablaSegmentosAereos()
        Dim dcDataColumn As DataColumn

        mdtSegmentosAereos = New DataTable("SegmentosAereos")

        dcDataColumn = New DataColumn("ElementNo", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        mdtSegmentosAereos.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("ConsecutivoSegmento", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        mdtSegmentosAereos.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("TipoSegmento", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        mdtSegmentosAereos.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Aerolinea", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        mdtSegmentosAereos.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("FlightNo", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        mdtSegmentosAereos.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Class", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        mdtSegmentosAereos.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("DepartureDate", System.Type.GetType("System.DateTime"))
        dcDataColumn.ReadOnly = False
        mdtSegmentosAereos.Columns.Add(dcDataColumn)


        dcDataColumn = New DataColumn("BoardPoint", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        mdtSegmentosAereos.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("OffPoint", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        mdtSegmentosAereos.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("NumeroTiquete", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        mdtSegmentosAereos.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("SegmentAssociations", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        mdtSegmentosAereos.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("PaxAssociations", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        mdtSegmentosAereos.Columns.Add(dcDataColumn)


    End Sub

    Private Function ExtractFaresNumber() As Integer
        Dim strLine As String
        Dim intLineNumber As Integer
        Dim intLineNumber1 As Integer
        Dim intIndex As Integer
        Dim intTarifas As Integer
        Dim strTarifa As String
        Dim objHosts As k1aHostToolKit.Hosts
        Dim objSession As k1aHostToolKit.HostSession
        Dim objResponse As k1aHostToolKit.HostResponse

        intTarifas = 0
        strTarifa = ""

        objHosts = New k1aHostToolKit.Hosts
        objSession = New k1aHostToolKit.HostSession
        objSession.Send("TQTC")
        objResponse = objSession.Send("TQT")

        strLine = FindLine(1, "T ", objResponse, intLineNumber)

        If Len(strLine) = 0 Then
            Return 1
        Else
            strLine = FindLine(1, "DELETED", objResponse, intLineNumber1)

            If Len(strLine) > 0 Then
                For intIndex = intLineNumber + 1 To intLineNumber1 - 1
                    strLine = Trim(objResponse.GetLineFromBuffer(intIndex))
                    If Len(strLine) > 0 Then
                        If strTarifa <> Mid(strLine, 1, 1) Then
                            intTarifas += 1
                            strTarifa = Mid(strLine, 1, 1)
                        End If
                    End If
                Next
            Else
                intTarifas = 1
            End If
            Return intTarifas
        End If
    End Function

    Public Function ExistTag(ByVal tag As String, ByVal value As String) As Boolean
        Dim response As New Boolean
        response = False


        If ConfigurationManager.AppSettings.AllKeys.Contains(tag) AndAlso ConfigurationManager.AppSettings(tag).ToString().Equals(value) Then
            response = True
        End If

        Return response
    End Function
    Private Function ExtractFaresNumber1() As Integer
        Dim strLine As String
        Dim intLineNumber As Integer
        Dim intLineNumber1 As Integer
        Dim intIndex As Integer
        Dim intTarifas As Integer
        Dim strTarifa As String
        Dim objHosts As k1aHostToolKit.Hosts
        Dim objSession As k1aHostToolKit.HostSession
        Dim objResponse As k1aHostToolKit.HostResponse
        Dim blnExistFare As Boolean

        intTarifas = 0
        strTarifa = ""

        objHosts = New k1aHostToolKit.Hosts
        objSession = New k1aHostToolKit.HostSession
        objSession.Send("TQTC")
        objResponse = objSession.Send("TQT")

        strLine = FindLine(1, "T   ", objResponse, intLineNumber)

        'No esta en la parte inicial de la linea
        If InStr(Mid(strLine, 1, 6), "T   ", CompareMethod.Text) = 0 Then
            strLine = ""
        End If

        If Len(strLine) = 0 Then
            Return 1
        Else
            intIndex = intLineNumber + 1
            Do
                strLine = objResponse.GetLineFromBuffer(intIndex)
                intIndex += 1
                If IsNumeric(Mid(strLine, 1, 1)) Then
                    intTarifas += 1
                Else
                    'Verifico la siguiente por si hay un espacio entre las 2 lineas de tarifa
                    strLine = objResponse.GetLineFromBuffer(intIndex)
                    intIndex += 1
                    If IsNumeric(Mid(strLine, 1, 1)) Then
                        intTarifas += 1
                    Else
                        blnExistFare = True
                    End If
                End If
            Loop While Not blnExistFare
        End If
        Return intTarifas
    End Function

    Private Function ExtractFaresNumber2() As Object
        Dim strLine As String
        Dim intLineNumber As Integer
        Dim intLineNumber1 As Integer
        Dim intIndex As Integer
        Dim intTarifas As Integer
        Dim strTarifa As String
        Dim objHosts As k1aHostToolKit.Hosts
        Dim objSession As k1aHostToolKit.HostSession
        Dim objResponse As k1aHostToolKit.HostResponse
        Dim blnExistFare As Boolean
        Dim FareNumber() As Integer
        Dim intFareindex As Integer
        Dim intLastFare As Integer
        intTarifas = 0
        strTarifa = ""
        Dim intFare As Integer
        objSession = New k1aHostToolKit.HostSession
        If objSession.IsLastUIActive = True Then
            objSession.Send("TQTC")
            objResponse = objSession.Send("TQT")

            strLine = FindLine(1, "T   ", objResponse, intLineNumber)

            'No esta en la parte inicial de la linea
            If InStr(Mid(strLine, 1, 6), "T  ", CompareMethod.Text) = 0 Then
                strLine = ""
                intLineNumber = 0
                strLine = FindLine(1, "TST", objResponse, intLineNumber)
                intFare = CInt(strLine.Substring(3, 5))
                strLine = ""
            End If

            If Len(strLine) = 0 Then
                ReDim Preserve FareNumber(1)
                FareNumber(1) = intFare
                Return FareNumber
            Else
                intIndex = intLineNumber + 1
                Do
                    strLine = objResponse.GetLineFromBuffer(intIndex)
                    intIndex += 1
                    If IsNumeric(Trim(Mid(strLine, 1, 2))) Then
                        intTarifas += 1
                        If intLastFare <> Trim(Mid(strLine, 1, 2)) Then ' no es la misma tarifa anterior
                            intFareindex += 1
                            ReDim Preserve FareNumber(intFareindex)
                            FareNumber(intFareindex) = Trim(Mid(strLine, 1, 2))
                            intLastFare = Trim(Mid(strLine, 1, 2))
                        End If
                    Else
                        'Verifico la siguiente por si hay un espacio entre las 2 lineas de tarifa
                        strLine = objResponse.GetLineFromBuffer(intIndex)
                        intIndex += 1
                        If IsNumeric(Trim(Mid(strLine, 1, 2))) Then
                            intTarifas += 1
                            If intLastFare <> Trim(Mid(strLine, 1, 2)) Then ' no es la misma tarifa anterior
                                intFareindex += 1
                                ReDim Preserve FareNumber(intFareindex)
                                FareNumber(intFareindex) = Trim(Mid(strLine, 1, 2))

                                intLastFare = Trim(Mid(strLine, 1, 2))
                            End If
                        Else
                            blnExistFare = True
                        End If
                    End If
                Loop While Not blnExistFare
            End If
        End If
        Return FareNumber
    End Function

    Private Sub MakeTable()
        Dim dtDataTable As DataTable
        Dim dcDataColumn As DataColumn

        mdsDataSet = New DataSet

        dtDataTable = New DataTable("AccountingAIElements")

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "ElementNo"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "AccountNo"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "AccountNo"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "CostCenter"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "CostCenter"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "IataCompanyNo"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "IataCompanyNo"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "PassengerType"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "PassengerType"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "Text"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "Text"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "SegmentAssociations"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "SegmentAssociations"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "PaxAssociations"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "PaxAssociations"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        mdsDataSet.Tables.Add(dtDataTable)
        dtDataTable = Nothing 'AccountingAIElements

        dtDataTable = New DataTable("AdjRmkInvoiceElements")

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "ElementNo"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "Amount"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "Amount"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "Currency"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "Currency"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "ServiceType"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "ServiceType"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "Text"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "Text"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "SegmentAssociations"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "SegmentAssociations"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "PaxAssociations"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "PaxAssociations"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        mdsDataSet.Tables.Add(dtDataTable)
        dtDataTable = Nothing 'AdjRmkInvoiceElements

        dtDataTable = New DataTable("AgencyBillingDataElements")

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "ElementNo"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "Text"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "Text"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "SegmentAssociations"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "SegmentAssociations"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "PaxAssociations"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "PaxAssociations"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        mdsDataSet.Tables.Add(dtDataTable)
        dtDataTable = Nothing 'AgencyBillingDataElements

        dtDataTable = New DataTable("AgencyDueDateElements")

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "ElementNo"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "Text"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "Text"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "SegmentAssociations"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "SegmentAssociations"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "PaxAssociations"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "PaxAssociations"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        mdsDataSet.Tables.Add(dtDataTable)
        dtDataTable = Nothing 'AgencyDueDateElements

        dtDataTable = New DataTable("AirArnkSegments")

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "ElementNo"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "Text"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "Text"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "DepartureDate"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "Text"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)



        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "SegmentAssociations"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "SegmentAssociations"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "PaxAssociations"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "PaxAssociations"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        mdsDataSet.Tables.Add(dtDataTable)
        dtDataTable = Nothing 'AirArnkSegments

        dtDataTable = New DataTable("AirFlownSegments")

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "ElementNo"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "Airline"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "Airline"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "BoardPoint"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "BoardPoint"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "Class"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "Class"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "DayOfWeek"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "DayOfWeek"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "DepartureDate"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "DepartureDate"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "FlightNo"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "FlightNo"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "FlownIndicator"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "FlownIndicator"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "JointAirline"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "JointAirline"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "OffPoint"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "OffPoint"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "Text"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "Text"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "SegmentAssociations"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "SegmentAssociations"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "PaxAssociations"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "PaxAssociations"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        mdsDataSet.Tables.Add(dtDataTable)
        dtDataTable = Nothing 'AirFlownSegments

        dtDataTable = New DataTable("AirOpenSegments")

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "ElementNo"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "Airline"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "Airline"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "BoardPoint"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "BoardPoint"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "Class"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "Class"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "DayOfWeek"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "DayOfWeek"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "DepartureDate"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "DepartureDate"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "FlightNo"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "FlightNo"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "FlownIndicator"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "FlownIndicator"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "JointAirline"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "JointAirline"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "OffPoint"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "OffPoint"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "Text"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "Text"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "SegmentAssociations"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "SegmentAssociations"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "PaxAssociations"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "PaxAssociations"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        mdsDataSet.Tables.Add(dtDataTable)
        dtDataTable = Nothing 'AirOpenSegments

        dtDataTable = New DataTable("AirSegment")

        'Create new DataColumn, set DataType, ColumnName and add to DataTable.    
        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "ElementNo"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "AirLine"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "AirLine"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "FlightNo"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "FlightNo"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "Class"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "Class"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "DepartureDate"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "DepartureDate"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "BoardPoint"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "BoardPoint"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "OffPoint"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "OffPoint"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "DepartureTime"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "DepartureTime"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "ArrivalTime"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "ArrivalTime"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "Equipment"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "Equipment"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "Text"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "Text"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "AirlineReference"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "AirlineReference"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "AirportBoardZone"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "AirportBoardZone"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "CheckinTime"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "CheckinTime"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "DayChange"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "DayChange"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "DayOfWeek"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "DayOfWeek"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "DirectAccess"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "DirectAccess"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "ElectronicTicketingTag"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "ElectronicTicketingTag"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "Entertainment"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "Entertainment"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "JointAirline"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "JointAirline"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "Kind"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "Kind"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "MarriedSegmentId"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "MarriedSegmentId"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "MealSvc"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "MealSvc"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "NbrOfPsgrs"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "NbrOfPsgrs"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "NbrOfStops"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "NbrOfStops"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "StatusCode"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "StatusCode"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "Tag"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "Tag"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "SegmentAssociations"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "SegmentAssociations"
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "PaxAssociations"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "PaxAssociations"
        dtDataTable.Columns.Add(dcDataColumn)



        mdsDataSet.Tables.Add(dtDataTable) 'Create New DataTable AirSegment
        dtDataTable = Nothing 'AirSegment

        dtDataTable = New DataTable("AmadeusTourSegment")

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "ElementNo"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "Text"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "Text"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        mdsDataSet.Tables.Add(dtDataTable)
        dtDataTable = Nothing 'AmadeusTourSegment

        dtDataTable = New DataTable("BillingAddressElements")

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "ElementNo"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "AddressData"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "AddressData"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "NbrOfLines"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "NbrOfLines"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "Text"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "Text"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "SegmentAssociations"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "SegmentAssociations"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "PaxAssociations"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "PaxAssociations"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        mdsDataSet.Tables.Add(dtDataTable)
        dtDataTable = Nothing 'BillingAddressElements

        dtDataTable = New DataTable("CarSegment")

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "ElementNo"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "Company"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "Company"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "Location"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "Location"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "PickUpDate"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "PickUpDate"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "DropOffDate"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "DropOffDate"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "CarType"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "CarType"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "RateGuarantee"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "RateGuarantee"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "ConfirmationNo"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "ConfirmationNo"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "Text"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "Text"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "AgencyAccountingData"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "AgencyAccountingData"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "BillingNo"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "BillingNo"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "BillingReference"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "BillingReference"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "BookingAgent"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "BookingAgent"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "BookingSource"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "BookingSource"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.Decimal")
        dcDataColumn.ColumnName = "CarBaseRateAmount"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "CarBaseRateAmount"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "CarBaseRateCarCompany"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "CarBaseRateCarCompany"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "CarBaseRateCurrency"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "CarBaseRateCurrency"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "CorporateRate"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "CorporateRate"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "CustomerID"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "CustomerID"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "Delivery"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "Delivery"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "DropoffInformation"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "DropoffInformation"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "FrequentTravelerNo"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "FrequentTravelerNo"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "Name"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "Name"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.Int32")
        dcDataColumn.ColumnName = "NbrOfCars"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "NbrOfCars"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "PastTag"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "PastTag"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "PickupInstructions"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "PickupInstructions"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "RateCode"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "RateCode"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.Decimal")
        dcDataColumn.ColumnName = "RateGuaranteeAmount"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "RateGuaranteeAmount"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "RateGuaranteeCurrency"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "RateGuaranteeCurrency"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "RateGuaranteeData"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "RateGuaranteeData"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "RateQuoted"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "RateQuoted"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "RateQuotedAmount"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "RateQuotedAmount"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "RateQuotedCurrency"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "RateQuotedCurrency"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "RateQuotedData"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "RateQuotedData"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.DateTime")
        dcDataColumn.ColumnName = "ReturnTime"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "ReturnTime"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "SegmentID"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "SegmentID"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "SpecialEquipment"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "SpecialEquipment"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "SpecialInformation"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "SpecialInformation"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "StatusCode"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "StatusCode"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "SystemLocationCode"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "SystemLocationCode"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "TourNo"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "TourNo"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "TrackingData"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "TrackingData"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "VoucherValue"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "VoucherValue"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "SegmentAssociations"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "SegmentAssociations"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "PaxAssociations"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "PaxAssociations"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        ' Add the new DataTable to the DataSet.
        mdsDataSet.Tables.Add(dtDataTable) 'Create New DataTable CarSegment
        dtDataTable = Nothing 'CarSegment

        dtDataTable = New DataTable("ConfidentialRemarkElements")

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "ElementNo"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "OfficeId"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "OfficeId"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "OfficeIDAndAccessMode"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "OfficeIDAndAccessMode"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "Restricted"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "Restricted"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "Text"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "Text"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "SegmentAssociations"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "SegmentAssociations"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "PaxAssociations"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "PaxAssociations"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        mdsDataSet.Tables.Add(dtDataTable)
        dtDataTable = Nothing 'ConfidentialRemarkElements

        dtDataTable = New DataTable("FareAutoInvoiceElements")

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "ElementNo"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "InvoiceNo"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "InvoiceNo"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "PassengerType"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "PassengerType"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "Text"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "Text"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "SegmentAssociations"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "SegmentAssociations"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "PaxAssociations"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "PaxAssociations"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        mdsDataSet.Tables.Add(dtDataTable)
        dtDataTable = Nothing 'FareAutoInvoiceElements

        dtDataTable = New DataTable("FareAutoTktElement")


        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "ElementNo"
        dcDataColumn.ReadOnly = True
        dcDataColumn.Unique = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Amount", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("PaxAssociations", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("SegmentAssociations", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Currency", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "Text"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "Text"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "ConjunctedTicketNo"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "ConjunctedTicketNo"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "ElectronicTicketingCarrier"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "ElectronicTicketingCarrier"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "NumericAirlineCode"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "NumericAirlineCode"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "ElectronicTktResConfNo"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "ElectronicTktResConfNo"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "TicketNo"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "TicketNo"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "InfantTicket"
        dcDataColumn.Caption = "InfantTicket"

        dtDataTable.Columns.Add(dcDataColumn)



        mdsDataSet.Tables.Add(dtDataTable)
        dtDataTable = Nothing 'FareAutoTktElement (FA)

        dtDataTable = New DataTable("FareFormOfPaymentElement")

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "ElementNo"
        dcDataColumn.ReadOnly = True
        dcDataColumn.Unique = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Text", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("AQText", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("FPText", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("AccountNoID", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "ExtraFOPIndicator"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "ExtraFOPIndicator"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "FOP"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "FOP"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "NewFOP"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "NewFOP"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "OldFOP"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "OldFOP"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "PassengerType"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "PassengerType"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("PaxAssociations", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("SegmentAssociations", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        mdsDataSet.Tables.Add(dtDataTable)
        dtDataTable = Nothing 'FareFormOfPaymentElement 

        dtDataTable = New DataTable("Taxes")

        dcDataColumn = New DataColumn("SegmentAssociations", System.Type.GetType("System.String"))
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("PassengerAssociations", System.Type.GetType("System.String"))
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Value", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("TaxCode", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("INF", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        mdsDataSet.Tables.Add(dtDataTable)
        dtDataTable = Nothing 'Taxes

        dtDataTable = New DataTable("FareCommissionElement")

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "ElementNo"
        dcDataColumn.ReadOnly = True
        dcDataColumn.Unique = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "Percent"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "Percent"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "Cap"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "Cap"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "Flatamount"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "Flatamount"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "Indicator"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "Indicator"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "OldFlatamount"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "OldFlatamount"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "OldPercent"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "OldPercent"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "PassengerType"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "PassengerType"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "VAT"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "VAT"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "Text"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "Text"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("PaxAssociations", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("SegmentAssociations", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        mdsDataSet.Tables.Add(dtDataTable)
        dtDataTable = Nothing 'FareCommissionElement (FM)

        dtDataTable = New DataTable("FareDiscountElements")

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "ElementNo"
        dcDataColumn.ReadOnly = True
        dcDataColumn.Unique = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "Data"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "Data"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "DiscountCode"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "DiscountCode"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "ExtraDiscount"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "ExtraDiscount"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "ExtraDiscountData"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "ExtraDiscountData"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "OldPercent"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "OldPercent"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "PassengerType"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "PassengerType"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Percent", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Cap", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Indicator", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("FlatAmount", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("OldFlatAmount", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)



        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "Text"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "Text"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("PaxAssociations", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)


        dcDataColumn = New DataColumn("SegmentAssociations", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        mdsDataSet.Tables.Add(dtDataTable)
        dtDataTable = Nothing 'FareDiscountElements

        dtDataTable = New DataTable("FareEndoElements")

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "ElementNo"
        dcDataColumn.ReadOnly = True
        dcDataColumn.Unique = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "PassengerType"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "PassengerType"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "Text"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "Text"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("PaxAssociations", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("SegmentAssociations", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        mdsDataSet.Tables.Add(dtDataTable)
        dtDataTable = Nothing 'FareEndoElements

        dtDataTable = New DataTable("FareManualTktElement")

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "ElementNo"
        dcDataColumn.ReadOnly = True
        dcDataColumn.Unique = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "Text"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "Linea"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "ConjunctedTicketNo"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "ConjunctedTicketNo"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "FHType"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "FHType"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "NumericAirlineCode"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "NumericAirlineCode"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "TicketNo"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "TicketNo"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "TicketNo2"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "TicketNo2"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "PassengerType"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "PassengerType"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "CheckDigit"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "CheckDigit"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "InfantTicket"
        dcDataColumn.Caption = "InfantTicket"

        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("PaxAssociations", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("SegmentAssociations", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        'Add the new DataTable to the DataSet.
        mdsDataSet.Tables.Add(dtDataTable)
        dtDataTable = Nothing 'FareManualTktElement (FH)

        dtDataTable = New DataTable("FareMiscTktInfoElements")

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "ElementNo"
        dcDataColumn.ReadOnly = True
        dcDataColumn.Unique = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "PassengerType"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "PassengerType"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "Text"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "Text"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("PaxAssociations", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("SegmentAssociations", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        mdsDataSet.Tables.Add(dtDataTable)
        dtDataTable = Nothing 'FareMiscTktInfoElements

        dtDataTable = New DataTable("FareOriginalIssueElement")

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "ElementNo"
        dcDataColumn.ReadOnly = True
        dcDataColumn.Unique = True
        dtDataTable.Columns.Add(dcDataColumn)



        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "Text"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "Text"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Amount", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("BaseFare", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("SecIssuedInExcNumericAirlineCode", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)



        dcDataColumn = New DataColumn("Currency", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("IssuedInExcCheckDigit", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("IssuedInExcCity", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("IssuedInExcConjChkDigit", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("IssuedInExcConjTktCoupon", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("IssuedInExcConjTktNo", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("IssuedInExcCoupon", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("IssuedInExcCouponIndicator", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("IssuedInExcDate", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("IssuedInExcDocument", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("IssuedInExcIataNo", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("IssuedInExcNumericAirlineCode", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("IssuedInExcTicketNo", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("PassengerType", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Penality", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("SecIssuedInExcChkDigit", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("SecIssuedInExcCity", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("SecIssuedInExcConjChkDigit", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("SecIssuedInExcConjDate", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("SecIssuedInExcConjTktCoupon", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("SecIssuedInExcConjTktNo", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("SecIssuedInExcDocument", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("SecIssuedInExcFreeflow", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("SecIssuedInExcIata", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("SecIssuedInExcIataNo", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("SecIssuedInExcNumericAirlineCode, String", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("SecIssuedInExcTicketNo", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("PaxAssociations", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("SegmentAssociations", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)




        'Add the new DataTable to the DataSet.
        mdsDataSet.Tables.Add(dtDataTable)
        dtDataTable = Nothing 'FareOriginalIssueElement (FO)


        '''''
        ''TABLA DE TARIFAS 
        dtDataTable = New DataTable("Fares")

        dcDataColumn = New DataColumn("LocalFare", System.Type.GetType("System.String"))
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("USDFare", System.Type.GetType("System.String"))
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("TRM", System.Type.GetType("System.String"))
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Total", System.Type.GetType("System.String"))
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("PassengerAssociations", System.Type.GetType("System.String"))
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("SegmentAssociations", System.Type.GetType("System.String"))
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("InfantFare", System.Type.GetType("System.String"))
        dtDataTable.Columns.Add(dcDataColumn)

        mdsDataSet.Tables.Add(dtDataTable)
        dtDataTable = Nothing 'FareOriginalIssueElement (FO)
        '''''

        dtDataTable = New DataTable("FareTourCodeElements")

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "ElementNo"
        dcDataColumn.ReadOnly = True
        dcDataColumn.Unique = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "TourCode"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "TourCode"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("TourType", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("PassengerType", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "Text"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "Text"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("PaxAssociations", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("SegmentAssociations", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        mdsDataSet.Tables.Add(dtDataTable)
        dtDataTable = Nothing 'FareTourCodeElements

        dtDataTable = New DataTable("FreeflowInvRemarkElements")

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "ElementNo"
        dcDataColumn.ReadOnly = True
        dcDataColumn.Unique = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("PassengerType", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "Text"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "Text"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("PaxAssociations", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("SegmentAssociations", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        mdsDataSet.Tables.Add(dtDataTable)
        dtDataTable = Nothing 'FreeflowInvRemarkElements

        dtDataTable = New DataTable("GroupNameElements")

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "ElementNo"
        dcDataColumn.ReadOnly = True
        dcDataColumn.Unique = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("CabinBaggage", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("ExtraSeat", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("GroupName", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("ID", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Infant", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("InfantInitial", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("InfantLastName", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Initial", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("LastName", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("NameElementNo", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("NbrNamesMissing", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("NbrOfAssignedNames", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("PassengerType", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "Text"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "Text"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        mdsDataSet.Tables.Add(dtDataTable)
        dtDataTable = Nothing 'GroupNameElements

        dtDataTable = New DataTable("HeaderElement")

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "OfficeOfResponsability"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "OficinaResponsable"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "RecordLocator"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "Linea"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "Text"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "Linea"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "AllianceAirlineCode"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "AllianceAirlineCode"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "ElementNo"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "ElementNo"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "ReceiveFrom"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "ReceiveFrom"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "QueueingOffice"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "QueueingOffice"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        mdsDataSet.Tables.Add(dtDataTable) 'Create new DataTable Header
        dtDataTable = Nothing 'Encabezado

        dtDataTable = New DataTable("HotelSegment")

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "ElementNo"
        dcDataColumn.ReadOnly = True
        dcDataColumn.Unique = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "ChainCode"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "ChainCode"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "City"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "City"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "CheckInDate"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "CheckInDate"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "CheckOutDate"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "CheckOutDate"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "RoomRate"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "RoomRate"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "Guarantee"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "Guarantee"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "ConfirmationNo"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "ConfirmationNo"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "Text"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "Text"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("AgencyAccounting", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("AmericanPlan", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("AmericanPlanAmount", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("AmericanPlanCurrency", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("AmericanPlanNbr", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("AmountOverride", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("AmountOverrideAmount", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("AmountOverrideCurrency", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("BookingSource", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("CorporateID", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Crib", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("CribAmount", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("CribCurrency", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("CribNbr", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Currency", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("CustomerID", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("DailyIndicator", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Deposit", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("ExtraPerson", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("ExtraPersonAmount", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("ExtraPersonCurrency", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("ExtraPersonNbr", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("FamilyAmerican", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("FamilyAmericanAmount", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("FamilyAmericanCurrency", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("FamilyAmericanNbr", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("FamilyModified", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("FamilyModifiedAmount", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("FamilyModifiedCurrency", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("FamilyModifiedNbr", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("HoldingInformation", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("HotelMessage", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("ModifiedAmerican", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("ServiceInformation", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)





        dcDataColumn = New DataColumn("ModifiedAmericanAmount", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("ModifiedAmericanCurrency", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("ModifiedAmericanNbr", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("NbrOfRooms", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Occupancy", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("PropertyName", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("PropetyCode", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Rate", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("RateQuoted", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("RateQuotedAmount", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("RateQuotedCurrency", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("RollawayAdult", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("RollawayAdultAmount", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("RollawayAdultCurrency", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("RollawayAdultNbr", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("RollawayChild", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("RollawayChildAmount", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("RollawayChildCurrency", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("RollawayChildNbr", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("RoomOverride", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("RoomRateCode", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("SafetyCompliance", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("SegmentID", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("StatusCode", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("WrittenConfirmation", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("PaxAssociations", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("SegmentAssociations", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        mdsDataSet.Tables.Add(dtDataTable)
        dtDataTable = Nothing 'HotelSegment (HHL)

        dtDataTable = New DataTable("InvItineraryRmkElements")

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "ElementNo"
        dcDataColumn.ReadOnly = True
        dcDataColumn.Unique = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("PassengerType", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "Text"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "Text"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("PaxAssociations", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("SegmentAssociations", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        mdsDataSet.Tables.Add(dtDataTable)
        dtDataTable = Nothing 'InvItineraryRmkElements

        dtDataTable = New DataTable("InvoiceRemarkElements")

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "ElementNo"
        dcDataColumn.ReadOnly = True
        dcDataColumn.Unique = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("LineNbr", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "Text"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "Text"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("PaxAssociations", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("SegmentAssociations", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        mdsDataSet.Tables.Add(dtDataTable)
        dtDataTable = Nothing 'InvoiceRemarkElements

        dtDataTable = New DataTable("ItineraryInvRmkElements")

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "ElementNo"
        dcDataColumn.ReadOnly = True
        dcDataColumn.Unique = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("LineNbr", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "Text"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "Text"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("PaxAssociations", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("SegmentAssociations", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        mdsDataSet.Tables.Add(dtDataTable)
        dtDataTable = Nothing 'ItineraryInvRmkElements

        dtDataTable = New DataTable("ItineraryRemarkElements")

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "ElementNo"
        dcDataColumn.ReadOnly = True
        dcDataColumn.Unique = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "Text"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "Text"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("PaxAssociations", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("SegmentAssociations", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        mdsDataSet.Tables.Add(dtDataTable)
        dtDataTable = Nothing 'ItineraryRemarkElements

        dtDataTable = New DataTable("MailingAddressElements")

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "ElementNo"
        dcDataColumn.ReadOnly = True
        dcDataColumn.Unique = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("AddressData", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("NbrOfLines", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "Text"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "Text"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("PaxAssociations", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("SegmentAssociations", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        mdsDataSet.Tables.Add(dtDataTable)
        dtDataTable = Nothing 'MailingAddressElements

        dtDataTable = New DataTable("MemoSegments")

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "ElementNo"
        dcDataColumn.ReadOnly = True
        dcDataColumn.Unique = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("City", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Date", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("NbrInParty", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("ProviderIndicator", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("StatusCode", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "Text"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "Text"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("PaxAssociations", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("SegmentAssociations", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        mdsDataSet.Tables.Add(dtDataTable)
        dtDataTable = Nothing 'MemoSegments

        dtDataTable = New DataTable("NameElement")

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "ElementNo"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "LastName"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "LastName"
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "FirstName"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "FirstName"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "LocalFare"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "LocalFare"
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "Total"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "Total"
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "USDFare"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "USDFare"
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.Boolean")
        dcDataColumn.ColumnName = "Local"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "Local"
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "TMR"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "TMR"
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "Text"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "Text"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "CabinBaggage"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "CabinBaggage"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.Boolean")
        dcDataColumn.ColumnName = "ExtraSeat"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "ExtraSeat"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "ID"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "ID"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "Infant"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "Infant"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "InfantInitial"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "InfantInitial"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "InfantLastName"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "InfantLastName"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "PassengerType"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "PassengerType"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "CoinIata"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "CoinIata"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)


        mdsDataSet.Tables.Add(dtDataTable)  'Create New DataTable NameElemet
        dtDataTable = Nothing 'Pasajeros

        dtDataTable = New DataTable("OtherServiceElements")

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "ElementNo"
        dcDataColumn.ReadOnly = True
        dcDataColumn.Unique = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Airline", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "Text"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "Text"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("PaxAssociations", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("SegmentAssociations", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        mdsDataSet.Tables.Add(dtDataTable)
        dtDataTable = Nothing 'OtherServiceElements

        dtDataTable = New DataTable("OptionQueueElements")

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "ElementNo"
        dcDataColumn.ReadOnly = True
        dcDataColumn.Unique = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Date", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("OfficeId", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("QueueCategory", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "Text"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "Text"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("PaxAssociations", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("SegmentAssociations", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        mdsDataSet.Tables.Add(dtDataTable)
        dtDataTable = Nothing 'OptionQueueElements

        dtDataTable = New DataTable("OverrideInvoiceTotalElements")

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "ElementNo"
        dcDataColumn.ReadOnly = True
        dcDataColumn.Unique = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Amount", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Currency", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Text", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("PaxAssociations", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("SegmentAssociations", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        mdsDataSet.Tables.Add(dtDataTable)
        dtDataTable = Nothing 'OverrideInvoiceTotalElements

        dtDataTable = New DataTable("PhoneElements")

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "ElementNo"
        dcDataColumn.ReadOnly = True
        dcDataColumn.Unique = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Text", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("PaxAssociations", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("SegmentAssociations", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        mdsDataSet.Tables.Add(dtDataTable)
        dtDataTable = Nothing 'PhoneElements

        dtDataTable = New DataTable("PrintAgencyDueDateElements")

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "ElementNo"
        dcDataColumn.ReadOnly = True
        dcDataColumn.Unique = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("LineNbr", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Text", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("PaxAssociations", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("SegmentAssociations", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        mdsDataSet.Tables.Add(dtDataTable)
        dtDataTable = Nothing 'PrintAgencyDueDateElements

        dtDataTable = New DataTable("ProfileItineraryRmkElements")

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "ElementNo"
        dcDataColumn.ReadOnly = True
        dcDataColumn.Unique = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("LineNbr", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Text", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("PaxAssociations", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("SegmentAssociations", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        mdsDataSet.Tables.Add(dtDataTable)
        dtDataTable = Nothing 'ProfileItineraryRmkElements

        dtDataTable = New DataTable("RemarkElement")

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "ElementNo"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "FreeFlow"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "TextoRemark"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "Text"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "Linea"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "ElementID"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "ElementID"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("PaxAssociations", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("SegmentAssociations", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        mdsDataSet.Tables.Add(dtDataTable) 'Create new DataTable RemarkElement
        dtDataTable = Nothing 'Remark

        dtDataTable = New DataTable("ServiceFeeAirElements")

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "ElementNo"
        dcDataColumn.ReadOnly = True
        dcDataColumn.Unique = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("FreeFlow", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Text", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Amount", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Currency", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("PaxAssociations", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("SegmentAssociations", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        mdsDataSet.Tables.Add(dtDataTable)
        dtDataTable = Nothing 'ServiceFeeAirElements

        dtDataTable = New DataTable("SSRElement")

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "ElementNo"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "Text"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "Linea"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "Airline"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "Airline"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "Code"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "Code"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "ElementID"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "ElementID"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "NbrOfPassengers"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "NbrOfPassengers"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "StatusCode"
        dcDataColumn.AutoIncrement = False
        dcDataColumn.Caption = "StatusCode"
        dcDataColumn.ReadOnly = False
        dcDataColumn.Unique = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("PaxAssociations", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("SegmentAssociations", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        mdsDataSet.Tables.Add(dtDataTable) 'Create new DataTable SSRElement
        dtDataTable = Nothing 'Servicios especiales}

        dtDataTable = New DataTable("SSRfqtrElements")

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "ElementNo"
        dcDataColumn.ReadOnly = True
        dcDataColumn.Unique = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Airline", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("AirlineOfFrequentFlyerCard", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("FrequentTravelerCode", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("FrequentTravelerNo", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("StatusCode", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Text", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("PaxAssociations", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("SegmentAssociations", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        mdsDataSet.Tables.Add(dtDataTable)
        dtDataTable = Nothing 'SSRfqtrElements

        dtDataTable = New DataTable("SSRfqtsElements")

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "ElementNo"
        dcDataColumn.ReadOnly = True
        dcDataColumn.Unique = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Airline", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("AirlineOfFrequentFlyerCard", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("FrequentTravelerCode", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("FrequentTravelerNo", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("StatusCode", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Text", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("PaxAssociations", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("SegmentAssociations", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        mdsDataSet.Tables.Add(dtDataTable)
        dtDataTable = Nothing 'SSRfqtsElements

        dtDataTable = New DataTable("SSRfqtuElements")

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "ElementNo"
        dcDataColumn.ReadOnly = True
        dcDataColumn.Unique = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Airline", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("AirlineOfFrequentFlyerCard", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("FrequentTravelerCode", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("FrequentTravelerNo", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("StatusCode", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Text", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("PaxAssociations", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("SegmentAssociations", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        mdsDataSet.Tables.Add(dtDataTable)
        dtDataTable = Nothing 'SSRfqtuElements

        dtDataTable = New DataTable("SSRfqtvElements")

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "ElementNo"
        dcDataColumn.ReadOnly = True
        dcDataColumn.Unique = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Airline", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("AirlineOfFrequentFlyerCard", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("FrequentTravelerCode", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("FrequentTravelerNo", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("StatusCode", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Text", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("PaxAssociations", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("SegmentAssociations", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        mdsDataSet.Tables.Add(dtDataTable)
        dtDataTable = Nothing 'SSRfqtvElements

        dtDataTable = New DataTable("SSRFOIDElements")

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "ElementNo"
        dcDataColumn.ReadOnly = True
        dcDataColumn.Unique = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Airline", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("IDCodesAndNumbers", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Text", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("PaxAssociations", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("SegmentAssociations", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        mdsDataSet.Tables.Add(dtDataTable)
        dtDataTable = Nothing 'SSRFOIDElements

        dtDataTable = New DataTable("SSRPSPTElements")

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "ElementNo"
        dcDataColumn.ReadOnly = True
        dcDataColumn.Unique = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Airline", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Text", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("PaxAssociations", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("SegmentAssociations", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        mdsDataSet.Tables.Add(dtDataTable)
        dtDataTable = Nothing 'SSRPSPTElements

        dtDataTable = New DataTable("SSRSeatElements")

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "ElementNo"
        dcDataColumn.ReadOnly = True
        dcDataColumn.Unique = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Airline", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("AirportPair", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("NbrInParty", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("RequestType", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("SeatData", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("StatusCode", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Text", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("PaxAssociations", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("SegmentAssociations", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        mdsDataSet.Tables.Add(dtDataTable)
        dtDataTable = Nothing 'SSRSeatElements

        dtDataTable = New DataTable("TicketElements")

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "ElementNo"
        dcDataColumn.ReadOnly = True
        dcDataColumn.Unique = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Action", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("AFFlag", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Date", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("DocumentPrintOption", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("ETAirlineCode", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Location", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("QueueCategory", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Time", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Time2", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Text", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("PaxAssociations", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("SegmentAssociations", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        mdsDataSet.Tables.Add(dtDataTable)
        dtDataTable = Nothing 'TicketElements

        dtDataTable = New DataTable("TicketingAirlineElement")

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "ElementNo"
        dcDataColumn.ReadOnly = True
        dcDataColumn.Unique = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Carrier", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("ElementID", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("PassengerType", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Text", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("PaxAssociations", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("SegmentAssociations", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        mdsDataSet.Tables.Add(dtDataTable)
        dtDataTable = Nothing 'TicketingAirlineElement

        dtDataTable = New DataTable("TotalPriceElement")

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "ElementNo"
        dcDataColumn.ReadOnly = True
        dcDataColumn.Unique = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Amount", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Currency", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Text", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        mdsDataSet.Tables.Add(dtDataTable)
        dtDataTable = Nothing 'TotalPriceElement

        dtDataTable = New DataTable("TravelAssistanceElement")

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "ElementNo"
        dcDataColumn.ReadOnly = True
        dcDataColumn.Unique = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("BeneficiaryNames", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("CommissionPercentage", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("ConfirmationNumber", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Country", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("CoverageAmount", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("CoverageCurrency", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("DateOfBirth", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("DestinationZone", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("ElementID", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("FareDiscount", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("NameOfPersonInsured", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("NannyName", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("PremiumAmount", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Product", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("ProviderCode", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Status", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("SubscriberAddress", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("SubscriberName", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("SubstituteName", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("SupInformation", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Text", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("TotalValueAmount", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("TotalValueCurrency", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("TourOperatorCode", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("TripArrivalDate", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("TripDepartureDate", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("TripType", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("PaxAssociations", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("SegmentAssociations", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        mdsDataSet.Tables.Add(dtDataTable)
        dtDataTable = Nothing 'TravelAssistanceElement

        dtDataTable = New DataTable("TrainSegments")

        dcDataColumn = New DataColumn
        dcDataColumn.DataType = System.Type.GetType("System.String")
        dcDataColumn.ColumnName = "ElementNo"
        dcDataColumn.ReadOnly = True
        dcDataColumn.Unique = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("AccessIndicator", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("AccessSourceTag", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("ArrivalTime", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("BoardCity", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("ClassOfService", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("DayChange", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("DayOfWeek", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("DepartureDate", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("DepartureTime", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("NbrInParty", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("OffPointCity", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("ProviderFreeflowMessage", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("RoomNo", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("SegmentID", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("SegmentService", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("ServiceProvider", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("StatusCode", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("SystemProvider", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("TrainCarNo", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Text", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("TransportModeType", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("PaxAssociations", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("SegmentAssociations", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = True
        dtDataTable.Columns.Add(dcDataColumn)

        mdsDataSet.Tables.Add(dtDataTable)
        dtDataTable = Nothing 'TrainSegments
    End Sub


#End Region

End Class
