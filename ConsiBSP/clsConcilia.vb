Imports DB_Component_V2
Imports System.Data
Imports System.Data.SqlClient
Imports iTextSharp
Imports iTextSharp.text
Imports iTextSharp.text.pdf
Imports iTextSharp.text.xml
Imports System
Imports System.IO
Imports Microsoft.VisualBasic

Public Class clsConcilia

#Region "Variables"
    Private dsRegistry As DataSet
    Private dsResultado As DataSet
    Private mstrDirAr As String
    Private mstrArchivo As String
    Private drNewRow As DataRow
    Private gstrUsuario As String
    Private intAer As Integer   'aerolinea  0 todas 1 una
    Private intThirdPartyID As Integer   ' aerolinea
    Private strIataCode As String  ' el iata si es uno
    Private intIata As Integer   ' 0 todas iatas 1 un iata
    Private datInitialDate As Date
    Private datFinalDate As Date
    Private intProc As Integer   ' 0 nac 1 inter 2 ambos
    Private intTravelAgencyID As Integer
    Private intNumDecimals As Integer
    Private objDatabase As DataBaseCompV2.clsDbOperation
    Private oParams As Collection
    Private mudlFile As String
    Private objParameters As Collection
#End Region

#Region "Propertys"

    Public Property NumDecimals() As Integer
        Get
            Return intNumDecimals
        End Get
        Set(ByVal Value As Integer)
            intNumDecimals = Value
        End Set
    End Property

    Public Property TravelAgencyID() As Integer
        Get
            Return intTravelAgencyID
        End Get
        Set(ByVal Value As Integer)
            intTravelAgencyID = Value
        End Set
    End Property

    Public Property FinalDate() As Date
        Get
            Return datFinalDate
        End Get
        Set(ByVal Value As Date)
            datFinalDate = Value
        End Set
    End Property

    Public Property InitialDate() As Date
        Get
            Return datInitialDate
        End Get
        Set(ByVal Value As Date)
            datInitialDate = Value
        End Set
    End Property

    Public Property IataCode() As String
        Get
            Return strIataCode
        End Get
        Set(ByVal Value As String)
            strIataCode = Value
        End Set
    End Property

    Public Property Proc() As Integer
        Get
            Return intProc
        End Get
        Set(ByVal Value As Integer)
            intProc = Value
        End Set
    End Property

    Public Property Iata() As Integer
        Get
            Return intIata
        End Get
        Set(ByVal Value As Integer)
            intIata = Value
        End Set
    End Property

    Public Property ThirdPartyID() As Integer
        Get
            Return intThirdPartyID
        End Get
        Set(ByVal Value As Integer)
            intThirdPartyID = Value
        End Set
    End Property

    Public Property Aer() As Integer
        Get
            Return intAer
        End Get
        Set(ByVal Value As Integer)
            intAer = Value
        End Set
    End Property

    Public Property Resultado() As DataSet
        Get
            Return dsResultado
        End Get
        Set(ByVal Value As DataSet)
            dsResultado = Value
        End Set
    End Property

    Public Property udlFile() As String
        Get
            Return mudlFile
        End Get
        Set(ByVal Value As String)
            mudlFile = Value
        End Set
    End Property

    Public Property Usuario() As String
        Get
            Return gstrUsuario
        End Get
        Set(ByVal Value As String)
            gstrUsuario = Value
        End Set
    End Property

    Public Property DirAr() As String
        Get
            Return mstrDirAr
        End Get
        Set(ByVal Value As String)
            mstrDirAr = Value
        End Set
    End Property

    Public Property Archivo() As String
        Get
            Return mstrArchivo
        End Get
        Set(ByVal Value As String)
            mstrArchivo = Value
        End Set
    End Property

#End Region

#Region "Methods"

    Public Function LoadBSP() As Boolean
        CreateDSRegistry()

        Dim objStreamReader As System.IO.StreamReader
        Dim strFill As String
        Dim strAerolinea As String = ""

        objStreamReader = New System.IO.StreamReader(Trim(Me.mstrArchivo))
        Do While objStreamReader.Peek() >= 0

            strFill = objStreamReader.ReadLine()

            If Len(strFill) >= 4 Then

                If Len(strFill) >= 11 Then

                    If strFill.Substring(0, 11) = "*TOTAL VOID" Then
                        Exit Do
                    End If

                End If

                'aerolinea
                If IsNumeric(strFill.Substring(0, 3)) And _
                    strFill.Substring(3, 1) = "-" Then

                    strAerolinea = strFill.Substring(0, 3)

                End If

                ' es tkt   MU es venta combinada, RE reembolso
                If (strFill.Substring(0, 2) = "CC" Or _
                    strFill.Substring(0, 2) = "CA" Or _
                    strFill.Substring(0, 2) = "EX" Or _
                    strFill.Substring(0, 2) = "MU" Or _
                    strFill.Substring(0, 2) = "RE" Or _
                    strFill.Substring(0, 3) = "CNJ" Or _
                    strFill.Substring(0, 3) = "ADM" Or _
                    strFill.Substring(0, 3) = "ADC" Or _
                    strFill.Substring(0, 2) = "VD") And strAerolinea <> "" Then

                    drNewRow = dsRegistry.Tables("Arreglo").NewRow
                    drNewRow("val0") = strAerolinea

                    ' son tres lugares
                    If strFill.Substring(0, 3) = "CNJ" Or _
                        strFill.Substring(0, 3) = "ACM" Or _
                        strFill.Substring(0, 3) = "ADM" Then

                        ' serie
                        drNewRow("val1") = strFill.Substring(4, 3) & _
                            strFill.Substring(8, 1)
                        ' numero
                        drNewRow("val2") = strFill.Substring(9, 6)
                        ' CC CA etc
                        drNewRow("val3") = strFill.Substring(0, 3)

                    Else

                        If strFill.Substring(0, 2) = "VD" Then

                            drNewRow("val0") = strFill.Substring(3, 3)
                            drNewRow("val1") = strFill.Substring(7, 3) & _
                                strFill.Substring(11, 1)
                            drNewRow("val2") = strFill.Substring(12, 6)
                            drNewRow("val3") = strFill.Substring(0, 2)

                        Else

                            drNewRow("val1") = strFill.Substring(3, 3) & _
                                             strFill.Substring(7, 1)
                            drNewRow("val2") = strFill.Substring(8, 6)
                            drNewRow("val3") = strFill.Substring(0, 2)

                        End If

                    End If

                    Dim aSlach As New Collection
                    Dim intLong As Integer
                    Dim n As Integer
                    Dim cont As Integer
                    cont = 1
                    intLong = Len(strFill)

                    For n = 1 To intLong - 1

                        If strFill.Substring(n, 1) = " " Then

                            aSlach.Add(n)
                            cont = cont + 1

                        End If

                    Next

                    For n = 2 To aSlach.Count - 1

                        drNewRow("val" & Trim(CType(n + 2, String))) = _
                            strFill.Substring(aSlach.Item(n) + 1, _
                            aSlach.Item(n + 1) - aSlach.Item(n) - 1)

                    Next

                    dsRegistry.Tables("Arreglo").Rows.Add(drNewRow)

                End If  ' es tkt

            End If  ' del linea > 0

        Loop

        objStreamReader.Close()

        LogicRegistry()
        Procesa()
        Compara()
    End Function

    Public Function LoadBSP1() As Boolean
        Dim a As iTextSharp.text.pdf.PdfReader
        Dim intIndex As Integer
        Dim intIndex1 As Integer
        Dim intIndex2 As Integer
        Dim intIndex3 As Integer
        Dim str() As Byte
        Dim str1 As String
        Dim ae As New System.Text.ASCIIEncoding
        Dim str2 As Collection
        Dim strAerolinea As String
        Dim strSerie As String
        Dim strNumero As String
        Dim decEfectivo As Decimal
        Dim decCredito As Decimal
        Dim decImpuestos As Decimal
        Dim decComision As Decimal
        Dim decIvaComision As Decimal
        Dim decRetefuente As Decimal
        Dim decNetoaPagar As Decimal
        Dim drRow As DataRow
        Dim blnExchange As Boolean
        Dim blnConjuncion As Boolean
        Dim blnCancelado As Boolean
        Dim strMuestra As String
        Dim blnContado As Boolean
        Dim blnCredito As Boolean
        Dim blnAnulado As Boolean
        Dim blnInternacional As Boolean

        CreateDSRegistry()

        a = New iTextSharp.text.pdf.PdfReader(Trim(Me.mstrArchivo))

        intIndex = a.NumberOfPages
        For intIndex1 = 1 To intIndex
            str = a.GetPageContent(intIndex1)
            str1 = ae.GetChars(str)
            str2 = GetValues(str1, "(")

            For intIndex2 = 1 To str2.Count
                If InStr(1, str2(intIndex2), "CODIGO", CompareMethod.Text) > 0 Then
                    strAerolinea = Trim(Mid(str2(intIndex2 + 2), 1, 8))
                    blnContado = False
                    blnCredito = False
                    blnAnulado = False
                    If InStr(1, str2(intIndex2 - 2), "INTERNACIONAL", CompareMethod.Text) > 0 Then
                        blnInternacional = True
                    Else
                        blnInternacional = False
                    End If
                End If

                If InStr(1, str2(intIndex2), "VENTAS CONTADO", CompareMethod.Text) > 0 Or blnContado = True Then
                    blnContado = True
                    intIndex3 = intIndex2 + 1
                    Do While intIndex3 <= str2.Count
                        If InStr(1, str2(intIndex3), "CODIGO", CompareMethod.Text) > 0 Then
                            strAerolinea = Trim(Mid(str2(intIndex3 + 2), 1, 8))
                            If InStr(1, str2(intIndex3 - 2), "INTERNACIONAL", CompareMethod.Text) > 0 Then
                                blnInternacional = True
                            Else
                                blnInternacional = False
                            End If
                        End If
                        If InStr(1, str2(intIndex3), "*TOTAL CONTADO", CompareMethod.Text) = 0 Then
                            If Len(Trim(Mid(str2(intIndex3), 4, 6))) > 0 Then
                                strMuestra = Trim(Mid(str2(intIndex3), 1, 4))

                                blnConjuncion = False
                                blnExchange = False
                                blnCancelado = False
                                If strMuestra = "VD" Then
                                    strSerie = Trim(Mid(str2(intIndex3), 9, 3)) + Trim(Mid(str2(intIndex3), 13, 1))
                                    strNumero = Trim(Mid(str2(intIndex3), 14, 6))
                                Else
                                    strSerie = Trim(Mid(str2(intIndex3), 4, 4)) + Trim(Mid(str2(intIndex3), 9, 1))
                                    strNumero = Trim(Mid(str2(intIndex3), 10, 6))
                                End If
                                If IsNumeric(strSerie) And IsNumeric(strNumero) And Len(strSerie) = 4 Then
                                    decEfectivo = 0
                                    decCredito = 0
                                    decImpuestos = 0
                                    decComision = 0
                                    decIvaComision = 0
                                    decRetefuente = 0
                                    decNetoaPagar = 0

                                    If strMuestra <> "EX" And strMuestra <> "CNJ" And strMuestra <> "VD" Then
                                        If strMuestra = "CA" And blnInternacional = False Then
                                            decEfectivo = CType(Trim(Mid(str2(intIndex3), 49, 15)), Decimal)
                                            decCredito = CType(Trim(Mid(str2(intIndex3), 66, 15)), Decimal)
                                            decImpuestos = CType(Trim(Mid(str2(intIndex3), 94, 13)), Decimal) + CType(Trim(Mid(str2(intIndex3), 110, 12)), Decimal)
                                            decComision = CType(Trim(Mid(str2(intIndex3), 81, 13)), Decimal)
                                            decIvaComision = CType(Trim(Mid(str2(intIndex3), 122, 12)), Decimal)
                                            decRetefuente = CType(Trim(Mid(str2(intIndex3), 133, 12)), Decimal)
                                            decNetoaPagar = CType(Trim(Mid(str2(intIndex3), 146, 10)), Decimal)
                                        ElseIf strMuestra = "CA" And blnInternacional = True Then
                                            decEfectivo = CType(Trim(Mid(str2(intIndex3), 49, 15)), Decimal)
                                            decCredito = CType(Trim(Mid(str2(intIndex3), 66, 15)), Decimal)
                                            decImpuestos = CType(Trim(Mid(str2(intIndex3), 94, 13)), Decimal)
                                            decComision = CType(Trim(Mid(str2(intIndex3), 81, 12)), Decimal)
                                            decIvaComision = CType(Trim(Mid(str2(intIndex3), 110, 12)), Decimal)
                                            decRetefuente = CType(Trim(Mid(str2(intIndex3), 122, 12)), Decimal)
                                            decNetoaPagar = CType(Trim(Mid(str2(intIndex3), 134, 12)), Decimal)
                                        ElseIf strMuestra = "MU" And blnInternacional = True Then
                                            decEfectivo = CType(Trim(Mid(str2(intIndex3), 49, 15)), Decimal)
                                            decCredito = CType(Trim(Mid(str2(intIndex3), 62, 12)), Decimal)
                                            decImpuestos = CType(Trim(Mid(str2(intIndex3), 94, 13)), Decimal)

                                            'Try ' Mod. 19/11/2008 se agrego este codigo para no que altere la 
                                            '    'lectura de los demas archivos. Ref. Ticket No. 566490
                                            '    decImpuestos = CType(Trim(Mid(str2(intIndex3), 94, 13)), Decimal)
                                            'Catch ex As Exception
                                            '    Dim strTax As String
                                            '    strTax = Mid(Trim(str2(intIndex3)), 94, 13)
                                            '    decImpuestos = CType(Mid(Trim(strTax), 1, Len(Trim(strTax)) - 1), Decimal)
                                            'End Try

                                            decComision = CType(Trim(Mid(str2(intIndex3), 81, 12)), Decimal)
                                            decIvaComision = CType(Trim(Mid(str2(intIndex3), 110, 12)), Decimal)
                                            decRetefuente = CType(Trim(Mid(str2(intIndex3), 122, 12)), Decimal)
                                            decNetoaPagar = CType(Trim(Mid(str2(intIndex3), 134, 12)), Decimal)
                                        ElseIf strMuestra = "MU" And blnInternacional = False Then
                                            decEfectivo = CType(Trim(Mid(str2(intIndex3), 49, 15)), Decimal)
                                            decCredito = CType(Trim(Mid(str2(intIndex3), 62, 13)), Decimal)
                                            decImpuestos = CType(Trim(Mid(str2(intIndex3), 93, 11)), Decimal) + CType(Trim(Mid(str2(intIndex3), 106, 10)), Decimal)
                                            decComision = CType(Trim(Mid(str2(intIndex3), 81, 12)), Decimal)
                                            decIvaComision = CType(Trim(Mid(str2(intIndex3), 122, 12)), Decimal)
                                            decRetefuente = CType(Trim(Mid(str2(intIndex3), 134, 12)), Decimal)
                                            decNetoaPagar = CType(Trim(Mid(str2(intIndex3), 146, 12)), Decimal)
                                        End If
                                        If strMuestra = "CC" And blnInternacional = False Then
                                            decEfectivo = CType(Trim(Mid(str2(intIndex3), 50, 10)), Decimal)
                                            decCredito = CType(Trim(Mid(str2(intIndex3), 65, 10)), Decimal)
                                            decImpuestos = CType(Trim(Mid(str2(intIndex3), 94, 10)), Decimal) + CType(Trim(Mid(str2(intIndex3), 110, 6)), Decimal)
                                            decComision = CType(Trim(Mid(str2(intIndex3), 81, 15)), Decimal)
                                            decIvaComision = CType(Trim(Mid(str2(intIndex3), 122, 12)), Decimal)
                                            decRetefuente = CType(Trim(Mid(str2(intIndex3), 133, 12)), Decimal)
                                            decNetoaPagar = CType(Trim(Mid(str2(intIndex3), 146, 10)), Decimal)
                                        ElseIf strMuestra = "CC" And blnInternacional = True Then
                                            decEfectivo = CType(Trim(Mid(str2(intIndex3), 52, 10)), Decimal)
                                            decCredito = CType(Trim(Mid(str2(intIndex3), 66, 10)), Decimal)
                                            decImpuestos = CType(Trim(Mid(str2(intIndex3), 94, 10)), Decimal)
                                            decComision = CType(Trim(Mid(str2(intIndex3), 81, 12)), Decimal)
                                            decIvaComision = CType(Trim(Mid(str2(intIndex3), 110, 6)), Decimal)
                                            decRetefuente = CType(Trim(Mid(str2(intIndex3), 122, 12)), Decimal)
                                            decNetoaPagar = CType(Trim(Mid(str2(intIndex3), 134, 13)), Decimal)
                                        End If
                                    Else
                                        decEfectivo = 0
                                        decCredito = 0
                                        decImpuestos = 0
                                        decComision = 0
                                        decIvaComision = 0
                                        decRetefuente = 0
                                        decNetoaPagar = 0
                                    End If

                                    If strMuestra = "CNJ" Then
                                        blnConjuncion = True
                                        blnExchange = False
                                        blnCancelado = False
                                    ElseIf strMuestra = "EX" Then
                                        blnConjuncion = False
                                        blnCancelado = False
                                        blnExchange = True
                                    ElseIf strMuestra = "VD" Then
                                        blnConjuncion = False
                                        blnCancelado = True
                                        blnExchange = False
                                    End If

                                    If Len(strSerie) > 0 Then
                                        drRow = dsRegistry.Tables("Tkt").NewRow
                                        drRow(0) = Me.Usuario
                                        drRow(1) = strAerolinea
                                        drRow(2) = strSerie
                                        drRow(3) = strNumero
                                        drRow(4) = decEfectivo
                                        drRow(5) = decCredito
                                        drRow(6) = decImpuestos
                                        drRow(7) = decComision
                                        drRow(8) = decIvaComision
                                        drRow(9) = decNetoaPagar
                                        drRow(10) = ""
                                        drRow(11) = blnCancelado
                                        drRow(12) = 0
                                        drRow(13) = blnConjuncion
                                        drRow(14) = blnExchange

                                        dsRegistry.Tables("Tkt").Rows.Add(drRow)
                                        drRow = Nothing
                                    End If
                                End If
                            End If
                        Else
                            Exit Do
                        End If
                        intIndex3 = intIndex3 + 1
                    Loop

                    intIndex2 = intIndex3
                End If

                If intIndex2 > str2.Count Then
                    Exit For
                End If

                If InStr(1, str2(intIndex2), "VENTAS CREDITO", CompareMethod.Text) > 0 Or blnCredito = True Then
                    blnCredito = True
                    intIndex3 = intIndex2 + 1
                    Do While intIndex3 <= str2.Count
                        If InStr(1, str2(intIndex3), "*TOTAL CREDITO", CompareMethod.Text) = 0 Then
                            If Len(Trim(Mid(str2(intIndex3), 4, 6))) > 0 Then
                                strMuestra = Trim(Mid(str2(intIndex3), 1, 4))

                                blnConjuncion = False
                                blnExchange = False
                                blnCancelado = False

                                strSerie = Trim(Mid(str2(intIndex3), 4, 4)) + Trim(Mid(str2(intIndex3), 9, 1))
                                strNumero = Trim(Mid(str2(intIndex3), 10, 6))
                                If IsNumeric(strSerie) And IsNumeric(strNumero) Then
                                    If strMuestra <> "EX" And strMuestra <> "CNJ" Then
                                        decEfectivo = CType(Trim(Mid(str2(intIndex3), 50, 10)), Decimal)
                                        decCredito = CType(Trim(Mid(str2(intIndex3), 66, 10)), Decimal)
                                        decImpuestos = CType(Trim(Mid(str2(intIndex3), 96, 8)), Decimal) + CType(Trim(Mid(str2(intIndex3), 110, 6)), Decimal)
                                        decComision = CType(Trim(Mid(str2(intIndex3), 81, 15)), Decimal)
                                        decIvaComision = CType(Trim(Mid(str2(intIndex3), 122, 12)), Decimal)
                                        decRetefuente = CType(Trim(Mid(str2(intIndex3), 134, 12)), Decimal)
                                        decNetoaPagar = CType(Trim(Mid(str2(intIndex3), 146, 10)), Decimal)
                                    Else
                                        decEfectivo = 0
                                        decCredito = 0
                                        decImpuestos = 0
                                        decComision = 0
                                        decIvaComision = 0
                                        decRetefuente = 0
                                        decNetoaPagar = 0
                                    End If

                                    If strMuestra = "CNJ" Then
                                        blnConjuncion = True
                                        blnExchange = False
                                        blnCancelado = False
                                    ElseIf strMuestra = "EX" Then
                                        blnConjuncion = False
                                        blnCancelado = False
                                        blnExchange = True
                                    ElseIf strMuestra = "VD" Then
                                        blnConjuncion = False
                                        blnCancelado = True
                                        blnExchange = False
                                    End If

                                    If Len(strSerie) > 0 Then
                                        drRow = dsRegistry.Tables("Tkt").NewRow
                                        drRow(0) = Me.Usuario
                                        drRow(1) = strAerolinea
                                        drRow(2) = strSerie
                                        drRow(3) = strNumero
                                        drRow(4) = decEfectivo
                                        drRow(5) = decCredito
                                        drRow(6) = decImpuestos
                                        drRow(7) = decComision
                                        drRow(8) = decIvaComision
                                        drRow(9) = decNetoaPagar
                                        drRow(10) = ""
                                        drRow(11) = blnCancelado
                                        drRow(12) = 0
                                        drRow(13) = blnConjuncion
                                        drRow(14) = blnExchange

                                        dsRegistry.Tables("Tkt").Rows.Add(drRow)
                                        drRow = Nothing
                                    End If
                                End If
                            End If
                        Else
                            Exit Do
                        End If
                        intIndex3 = intIndex3 + 1
                    Loop

                    intIndex2 = intIndex3
                End If

                If intIndex2 > str2.Count Then
                    Exit For
                End If

                If InStr(1, str2(intIndex2), "ANUL", CompareMethod.Text) > 0 Or blnAnulado = True Then
                    blnAnulado = True
                    intIndex3 = intIndex2 + 1

                    Do While intIndex3 <= str2.Count
                        If InStr(1, str2(intIndex3), "*TOTAL ANUL", CompareMethod.Text) = 0 Then
                            If Len(Trim(Mid(str2(intIndex3), 4, 6))) > 0 Then
                                strSerie = Trim(Mid(str2(intIndex3), 9, 3)) + Trim(Mid(str2(intIndex3), 13, 1))
                                strNumero = Trim(Mid(str2(intIndex3), 14, 6))
                                If IsNumeric(strSerie) And IsNumeric(strNumero) Then
                                    decEfectivo = 0
                                    decCredito = 0
                                    decImpuestos = 0
                                    decComision = 0
                                    decIvaComision = 0
                                    decRetefuente = 0
                                    decNetoaPagar = 0
                                    blnConjuncion = False
                                    blnCancelado = True
                                    blnExchange = False

                                    If Len(strSerie) > 0 Then
                                        drRow = dsRegistry.Tables("Tkt").NewRow
                                        drRow(0) = Me.Usuario
                                        drRow(1) = strAerolinea
                                        drRow(2) = strSerie
                                        drRow(3) = strNumero
                                        drRow(4) = decEfectivo
                                        drRow(5) = decCredito
                                        drRow(6) = decImpuestos
                                        drRow(7) = decComision
                                        drRow(8) = decIvaComision
                                        drRow(9) = decNetoaPagar
                                        drRow(10) = ""
                                        drRow(11) = blnCancelado
                                        drRow(12) = 0
                                        drRow(13) = blnConjuncion
                                        drRow(14) = blnExchange

                                        dsRegistry.Tables("Tkt").Rows.Add(drRow)
                                        drRow = Nothing
                                    End If
                                End If
                            End If
                        Else
                            Exit Do
                        End If
                        intIndex3 = intIndex3 + 1
                    Loop

                    intIndex2 = intIndex3
                End If
            Next
        Next

        Call Procesa()
        Call Compara()
    End Function

    Public Function GetValues(ByVal strString As String, _
                              ByVal strCharacterSeparation As String) As Collection
        Dim astrValues As Collection
        Dim lngStartPosition As Long
        Dim lngEndPosition As Long
        Dim lngOccurrences As Long
        Dim lngIndex As Long
        Dim intIndex1 As Integer

        If Len(strString) > 0 Then
            'Determines how many ";"'s has string "strString"
            lngStartPosition = 1
            lngOccurrences = 1
            astrValues = New Collection

            Do While InStr(lngStartPosition, strString, strCharacterSeparation, CompareMethod.Text) <> 0
                lngEndPosition = InStr(lngStartPosition, strString, strCharacterSeparation, CompareMethod.Text)

                If Not IsDBNull(lngEndPosition) Or lngEndPosition > 0 Then
                    lngStartPosition = lngEndPosition + 1

                    lngOccurrences = lngOccurrences + 1
                End If
            Loop

            lngStartPosition = 1

            For lngIndex = 1 To lngOccurrences
                lngEndPosition = InStr(lngStartPosition, strString, strCharacterSeparation, CompareMethod.Text)

                If lngEndPosition = 0 Then
                    lngEndPosition = Len(strString) + 1
                End If

                astrValues.Add(Mid(strString, lngStartPosition, lngEndPosition - lngStartPosition))

                lngStartPosition = lngEndPosition + 1
            Next
        End If

        GetValues = astrValues
    End Function

    Private Function CreateDSRegistry()

        dsRegistry = New DataSet

        Dim tblArr As New DataTable("Arreglo")
        tblArr.Columns.Add("val0", System.Type.GetType("System.String"))
        tblArr.Columns.Add("val1", System.Type.GetType("System.String"))
        tblArr.Columns.Add("val2", System.Type.GetType("System.String"))
        tblArr.Columns.Add("val3", System.Type.GetType("System.String"))
        tblArr.Columns.Add("val4", System.Type.GetType("System.String"))
        tblArr.Columns.Add("val5", System.Type.GetType("System.String"))
        tblArr.Columns.Add("val6", System.Type.GetType("System.String"))
        tblArr.Columns.Add("val7", System.Type.GetType("System.String"))
        tblArr.Columns.Add("val8", System.Type.GetType("System.String"))
        tblArr.Columns.Add("val9", System.Type.GetType("System.String"))
        tblArr.Columns.Add("val10", System.Type.GetType("System.String"))
        tblArr.Columns.Add("val11", System.Type.GetType("System.String"))
        tblArr.Columns.Add("val12", System.Type.GetType("System.String"))
        tblArr.Columns.Add("val13", System.Type.GetType("System.String"))
        tblArr.Columns.Add("val14", System.Type.GetType("System.String"))
        tblArr.Columns.Add("val15", System.Type.GetType("System.String"))

        dsRegistry.Tables.Add(tblArr)

        Dim tbltKT As New DataTable("Tkt")
        tbltKT.Columns.Add("Usuario", System.Type.GetType("System.String"))
        tbltKT.Columns.Add("Aeroline", System.Type.GetType("System.String"))
        tbltKT.Columns.Add("Serie", System.Type.GetType("System.String"))
        tbltKT.Columns.Add("Numero", System.Type.GetType("System.String"))
        tbltKT.Columns.Add("Contado", System.Type.GetType("System.Decimal"))
        tbltKT.Columns.Add("Credito", System.Type.GetType("System.Decimal"))
        tbltKT.Columns.Add("Impuestos", System.Type.GetType("System.Decimal"))
        tbltKT.Columns.Add("Comision", System.Type.GetType("System.Decimal"))
        tbltKT.Columns.Add("IvaComision", System.Type.GetType("System.Decimal"))
        tbltKT.Columns.Add("APagar", System.Type.GetType("System.Decimal"))
        tbltKT.Columns.Add("Tarjeta", System.Type.GetType("System.String"))
        tbltKT.Columns.Add("Cancelado", System.Type.GetType("System.Boolean"))
        tbltKT.Columns.Add("Reembolsado", System.Type.GetType("System.Boolean"))
        tbltKT.Columns.Add("Conjuncion", System.Type.GetType("System.Boolean"))
        tbltKT.Columns.Add("Revisado", System.Type.GetType("System.Boolean"))
        dsRegistry.Tables.Add(tbltKT)
    End Function

    Private Function LogicRegistry()
        Dim row As DataRow
        Dim intPosicion As Integer
        Dim strCadena As String

        For Each row In dsRegistry.Tables("Arreglo").Rows

            drNewRow = dsRegistry.Tables("Tkt").NewRow

            drNewRow.Item("Usuario") = gstrUsuario
            drNewRow.Item("Aeroline") = row.Item("val0")
            drNewRow.Item("Serie") = row.Item("val1")
            drNewRow.Item("Numero") = row.Item("val2")
            drNewRow.Item("APagar") = 0

            ''' 14 columnas tarjeta de credito con forma de pago mixto
            '   revisado con valor
            If IsDBNull(row.Item("val15")) = False Then

                ' revisado sin valor
                If row.Item("val13").Substring(0, 2) = "EX" Then
                    drNewRow.Item("Revisado") = True
                End If

                ' revisado sin valor
                If row.Item("val15").Substring(0, 2) = "CC" Then
                    drNewRow.Item("Tarjeta") = row.Item("val15")
                End If


                If IsNumeric(row.Item("val12")) Then
                    drNewRow.Item("APagar") = CType(row.Item("val12"), Decimal)
                End If

            End If

            ''' 13 columnas tarjeta de credito con forma de pago mixto
            If IsDBNull(row.Item("val15")) = True And _
                IsDBNull(row.Item("val14")) = False Then

                'tarjeta de credito
                If row.Item("val14").Substring(0, 2) = "CC" Then
                    drNewRow.Item("Tarjeta") = row.Item("val14")
                End If

                ' valor por pagar en negativo
                intPosicion = Len(row.Item("val13"))
                If row.Item("val13").Substring(intPosicion - 1, 1) = "-" Then
                    strCadena = row.Item("val13").Substring(0, intPosicion - 1)
                    If IsNumeric(strCadena) Then
                        drNewRow.Item("APagar") = CType(strCadena, Decimal) * -1
                    End If
                ElseIf intPosicion < 3 Then    ' sin signo
                    If IsNumeric(row.Item("val12")) Then
                        drNewRow.Item("APagar") = CType(row.Item("val12"), Decimal)
                    End If
                ElseIf row.Item("val13").Substring(intPosicion - 3, 1) = "-" Then
                    strCadena = row.Item("val13").Substring(0, intPosicion - 3)
                    If IsNumeric(strCadena) Then
                        drNewRow.Item("APagar") = CType(strCadena, Decimal) * -1
                    End If
                Else
                    If IsNumeric(row.Item("val13")) Then
                        drNewRow.Item("APagar") = CType(row.Item("val13"), Decimal)
                    End If
                End If

            End If

            ''' 12 columnas
            If IsDBNull(row.Item("val14")) = True And _
                IsDBNull(row.Item("val13")) = False Then

                ' capturamos reembolsos
                If row.Item("val12").Substring(0, 2) = "RF" Then
                    drNewRow.Item("Reembolsado") = True

                    If IsNumeric(row.Item("val11")) Then
                        drNewRow.Item("APagar") = CType(row.Item("val11"), Decimal)
                    End If

                Else
                    'tarjeta de credito
                    If row.Item("val13").Substring(0, 2) = "CC" Then
                        drNewRow.Item("Tarjeta") = row.Item("val13")
                    End If

                    ' valor por pagar en negativo
                    intPosicion = Len(row.Item("val12"))
                    If row.Item("val12").Substring(intPosicion - 1, 1) = "-" Then
                        strCadena = row.Item("val12").Substring(0, intPosicion - 1)
                        If IsNumeric(strCadena) Then
                            drNewRow.Item("APagar") = CType(strCadena, Decimal) * -1
                        End If
                    ElseIf row.Item("val12").Substring(intPosicion - 3, 1) = "-" Then
                        strCadena = row.Item("val12").Substring(0, intPosicion - 3)
                        If IsNumeric(strCadena) Then
                            drNewRow.Item("APagar") = CType(strCadena, Decimal) * -1
                        End If
                    Else
                        If IsNumeric(row.Item("val12")) Then
                            drNewRow.Item("APagar") = CType(row.Item("val12"), Decimal)
                        End If
                    End If
                End If
            End If

            ''' 11 columnas
            If IsDBNull(row.Item("val14")) = True And _
                IsDBNull(row.Item("val13")) = True And _
                IsDBNull(row.Item("val12")) = False Then

                ''reembolsado de 11 '''''''''''''''''''''''''''''''
                If row.Item("val11").Substring(0, 2) = "RF" Then

                    drNewRow.Item("Reembolsado") = True

                    If IsNumeric(row.Item("val10")) Then
                        drNewRow.Item("APagar") = CType(row.Item("val10"), Decimal)
                    End If

                Else

                    ''''''''''''''''''''''''
                    'tarjeta de credito
                    If row.Item("val12").Substring(0, 2) = "CC" Then
                        drNewRow.Item("Tarjeta") = row.Item("val12")
                        intPosicion = Len(row.Item("val11"))
                        If row.Item("val11").Substring(intPosicion - 1, 1) = "-" Then
                            strCadena = row.Item("val11").Substring(0, intPosicion - 1)
                            If IsNumeric(strCadena) Then
                                drNewRow.Item("APagar") = CType(strCadena, Decimal) * -1
                            End If
                        End If

                        If row.Item("val11").Substring(intPosicion - 3, 1) = "-" Then
                            strCadena = row.Item("val11").Substring(0, intPosicion - 3)
                            If IsNumeric(strCadena) Then
                                drNewRow.Item("APagar") = CType(strCadena, Decimal) * -1
                            End If
                        End If

                    Else

                        If IsNumeric(row.Item("val12")) Then
                            drNewRow.Item("APagar") = CType(row.Item("val12"), Decimal)
                        End If

                    End If

                End If

            End If

            ''' 10 columnas
            If IsDBNull(row.Item("val14")) = True And _
                 IsDBNull(row.Item("val13")) = True And _
                 IsDBNull(row.Item("val12")) = True And _
                 IsDBNull(row.Item("val11")) = False Then

                If IsNumeric(row.Item("val11")) Then
                    drNewRow.Item("APagar") = CType(row.Item("val11"), Decimal)
                End If

            End If


            ''' 8 columnas reembolso
            If IsDBNull(row.Item("val14")) = True And _
                IsDBNull(row.Item("val13")) = True And _
                IsDBNull(row.Item("val12")) = True And _
                IsDBNull(row.Item("val11")) = True And _
                IsDBNull(row.Item("val10")) = True And _
                IsDBNull(row.Item("val9")) = False Then

                ' es un tkt sin comisión
                If row.Item("val8") = "C" Or row.Item("val8") = "R" Then

                    If IsNumeric(row.Item("val9")) Then
                        drNewRow.Item("APagar") = CType(row.Item("val9"), Decimal)
                    End If

                Else
                    'reembolsos

                    If Len(row.Item("val8")) >= 2 Then

                        If row.Item("val8").Substring(0, 2) = "RF" Then

                            drNewRow.Item("Reembolsado") = True

                            If IsNumeric(row.Item("val7")) Then
                                drNewRow.Item("APagar") = CType(row.Item("val7"), Decimal)
                            End If

                        End If

                    End If
                End If

            End If


            ''' 7 columnas cancelado
            If IsDBNull(row.Item("val14")) = True And _
                IsDBNull(row.Item("val13")) = True And _
                IsDBNull(row.Item("val12")) = True And _
                IsDBNull(row.Item("val11")) = True And _
                IsDBNull(row.Item("val10")) = True And _
                IsDBNull(row.Item("val9")) = True And _
                IsDBNull(row.Item("val8")) = False Then

                If row.Item("val7") = "CANCELADO" Then
                    drNewRow.Item("Cancelado") = True
                Else
                    ' revisado sin valor
                    If row.Item("val6").Substring(0, 2) = "EX" Then
                        drNewRow.Item("Revisado") = True
                    End If
                End If

            End If

            ''' 5 columnas cancelado
            If IsDBNull(row.Item("val14")) = True And _
                IsDBNull(row.Item("val13")) = True And _
                IsDBNull(row.Item("val12")) = True And _
                IsDBNull(row.Item("val11")) = True And _
                IsDBNull(row.Item("val10")) = True And _
                IsDBNull(row.Item("val9")) = True And _
                IsDBNull(row.Item("val8")) = True And _
                IsDBNull(row.Item("val7")) = True And _
                IsDBNull(row.Item("val6")) = False Then

                If row.Item("val6") = "CANCELADO" Then
                    drNewRow.Item("Cancelado") = True
                End If

            End If

            ''' 4 columnas conjuncion
            If IsDBNull(row.Item("val14")) = True And _
                IsDBNull(row.Item("val13")) = True And _
                IsDBNull(row.Item("val12")) = True And _
                IsDBNull(row.Item("val11")) = True And _
                IsDBNull(row.Item("val10")) = True And _
                IsDBNull(row.Item("val9")) = True And _
                IsDBNull(row.Item("val8")) = True And _
                IsDBNull(row.Item("val7")) = True And _
                IsDBNull(row.Item("val6")) = True And _
                IsDBNull(row.Item("val5")) = False Then

                If row.Item("val5") = "CNJ" Then
                    drNewRow.Item("Conjuncion") = True
                End If
            End If
            dsRegistry.Tables("Tkt").Rows.Add(drNewRow)
        Next
    End Function

    Private Function Compara()
        ' 3 Comparación de tkts
        Dim objDatabase9 As New DataBaseCompV2.clsDbOperation
        objDatabase9.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile

        objDatabase9.SPName = "sp_ComparaTKTByUser"
        objDatabase9.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        objParameters = New Collection

        AddParameter("@strUsuario", DbType.String, Me.Usuario, ParameterDirection.Input)
        AddParameter("@intAer", DbType.Int32, Me.intAer, ParameterDirection.Input)
        AddParameter("@intThirdPartyID", DbType.Int32, Me.intThirdPartyID, ParameterDirection.Input)
        AddParameter("@intIata", DbType.Int32, Me.intIata, ParameterDirection.Input)
        AddParameter("@strIataCode", DbType.String, Me.strIataCode, ParameterDirection.Input)
        AddParameter("@intProc", DbType.Int32, Me.intProc, ParameterDirection.Input)
        AddParameter("@datInitialDate", DbType.DateTime, Me.datInitialDate, ParameterDirection.Input)
        AddParameter("@datFinalDate", DbType.DateTime, Me.datFinalDate, ParameterDirection.Input)
        AddParameter("@intTravelAgencyID", DbType.Int32, Me.intTravelAgencyID, ParameterDirection.Input)
        AddParameter("@intNumDecimals", DbType.Int32, Me.intNumDecimals, ParameterDirection.Input)

        If objDatabase9.ExecuteSP(objParameters) Then

            Me.Resultado = objDatabase9.Dataset

        Else

            Throw New System.Exception(objDatabase9.ErrorNumber.ToString + _
                " " + objDatabase9.ErrorDescription)

        End If

    End Function

    Private Function Procesa()
        '1 borrar en la tabla lo que exista del usuario
        Dim objDatabase As New DataBaseCompV2.clsDbOperation
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile

        Dim conString As String = objDatabase.ConnectionString()

        objDatabase.SPName = "sp_DeleteTKTByUser"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
        objParameters = New Collection

        AddParameter("@strUsuario", DbType.String, Me.Usuario, ParameterDirection.Input)

        If objDatabase.ExecuteSP(objParameters) Then

        Else

            Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
                " " + objDatabase.ErrorDescription)

        End If

        '2 alimentamos la tabla desde el dataset
        Dim daMovement As SqlClient.SqlDataAdapter
        Dim objCommInsert As New SqlClient.SqlCommand
        Dim param As SqlParameter
        Dim myTrans As SqlTransaction
        Dim con As New SqlConnection(conString)

        daMovement = New SqlClient.SqlDataAdapter
        'INSERT
        objCommInsert.Connection = con
        objCommInsert.CommandType = CommandType.StoredProcedure
        objCommInsert.CommandText = "sp_InsertTKTConcilia"

        daMovement.InsertCommand = objCommInsert

        daMovement.InsertCommand.Parameters.Add _
           ("@strUsuario", System.Data.SqlDbType.VarChar, 50, "Usuario")
        daMovement.InsertCommand.Parameters.Add _
           ("@strAeroline", System.Data.SqlDbType.VarChar, 50, "Aeroline")
        daMovement.InsertCommand.Parameters.Add _
           ("@strSerie", System.Data.SqlDbType.VarChar, 50, "Serie")
        daMovement.InsertCommand.Parameters.Add _
           ("@strNumero", System.Data.SqlDbType.VarChar, 50, "Numero")

        param = New SqlParameter("@decContado", System.Data.SqlDbType.Decimal, 9, "Contado")
        param.Precision = 18
        param.Scale = 2
        daMovement.InsertCommand.Parameters.Add(param)

        param = New SqlParameter("@decCredito", System.Data.SqlDbType.Decimal, 9, "Credito")
        param.Precision = 18
        param.Scale = 2
        daMovement.InsertCommand.Parameters.Add(param)

        param = New SqlParameter("@decImpuestos", System.Data.SqlDbType.Decimal, 9, "Impuestos")
        param.Precision = 18
        param.Scale = 2
        daMovement.InsertCommand.Parameters.Add(param)

        param = New SqlParameter("@decComision", System.Data.SqlDbType.Decimal, 9, "Comision")
        param.Precision = 18
        param.Scale = 2
        daMovement.InsertCommand.Parameters.Add(param)

        param = New SqlParameter("@decIvaComision", System.Data.SqlDbType.Decimal, 9, "IvaComision")
        param.Precision = 18
        param.Scale = 2
        daMovement.InsertCommand.Parameters.Add(param)

        param = New SqlParameter("@decAPagar", System.Data.SqlDbType.Decimal, 9, "APagar")
        param.Precision = 18
        param.Scale = 2
        daMovement.InsertCommand.Parameters.Add(param)

        daMovement.InsertCommand.Parameters.Add _
           ("@strTarjeta", System.Data.SqlDbType.VarChar, 50, "Tarjeta")
        daMovement.InsertCommand.Parameters.Add _
           ("@blnCancelado", System.Data.SqlDbType.Bit, 1, "Cancelado")
        daMovement.InsertCommand.Parameters.Add _
           ("@blnReembolsado", System.Data.SqlDbType.Bit, 1, "Reembolsado")
        daMovement.InsertCommand.Parameters.Add _
           ("@blnConjuncion", System.Data.SqlDbType.Bit, 1, "Conjuncion")
        daMovement.InsertCommand.Parameters.Add _
           ("@blnRevisado", System.Data.SqlDbType.Bit, 1, "Revisado")

        con.Open()
        myTrans = con.BeginTransaction()
        daMovement.InsertCommand.Transaction = myTrans

        Try

            daMovement.Update(dsRegistry, "Tkt")
            myTrans.Commit()
            Return True

        Catch ex As Exception

            myTrans.Rollback()
            MsgBox(ex.Message)
            Return False

        Finally

            con.Close()

        End Try

        daMovement = Nothing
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
#End Region

End Class
