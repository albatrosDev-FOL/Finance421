Imports DB_Component_V2
Imports LogAuditoria
Imports PUser
Imports System.Configuration
Imports System.Windows.Forms

Public Module GlobalVars

#Region "Variables"
    Public gstrBackOfficeUDLName As String = "BackOffice.udl" 'Guarda el UDL de conexión a la base de datos de backoffice
    Public gstrAutheticationUDLName As String = "AutConnection.udl" 'Guarda el UDL de conexión a la base de datos de autenticación
    Public gintTravelAgencyBranchID As Integer 'Guarda el ID de la sucursal a la que pertenece el usuario
    Public gstrTravelAgencyBranchName As String 'Nombre de la sucursal
    Public gstrtravelAgencyName As String 'Nombre de la Agencia
    Public gintTravelAgencyID As Integer 'Guarda el Id de la agencia a la que pertenece el usuario
    Public gintGroupID As Integer 'Guarda el Id del Grupo al que pertenece la Agencia
    Public gstrGroupName As String 'Guarda el Nombre del Grupo
    Public gintCompanyID As Integer 'Guarda el ID de la compañia contable a la que pertenece el usuario
    Public gstrUsuario As String 'Guarda Login del usuario
    Public gstrClave As String 'Guarda clave del usuario
    Public gintUserCode As Integer 'Guarda ID del usuario
    Public gintAppCode As Integer  'Guardo codigo de Aplicacion para el logout
    Public gcolPermission As Collection  'Coleción de permisos del usuario autenticado
    Public gcolTravelAgencyBranches As Collection 'Coleción de sucursales a la que tiene aceso
    Public gstrDBUser As String ' Usuario del UDL
    Public gstrDBPassword As String ' Password del UDL
    Public gstrDBName As String ' Nombre de la Base de Datos
    Public gstrDBServerName As String ' Nombre del servidor
    Public gintDecimalPrecision As Integer ' Numero de Decimales 

    Public gintFeeDecimalPrecision As Integer ' Numero de Decimales
    Public gbolFee As Boolean




    Public gintActiveFuncionalityLog As Integer ' Numero de Decimales 

#End Region

    Private ocolTlbSate As New Collection

    Public gblnApplication As Integer = 0
    Public gstrApplicationName As String


    Public Enum AppVersionEnum As Integer
        Finance = 0
        Billing = 1

    End Enum
    Public gstrBackground As String

#Region "Methodos"

    Public Function ValorLetras(ByVal decValue As Decimal, ByVal strIataCoin As String) As String
        Dim objCoin As Coins.ClsCoins
        Dim intPosInitial As Integer
        Dim MontoLetras As String
        Dim strValue As String
        Dim booBanderaDe As Boolean

        booBanderaDe = False
        strValue = CStr(decValue)
        If InStr(strValue, ".", CompareMethod.Text) = 0 Then
            strValue = strValue + ".0000"
        End If

        'If Len(strValue) > 11 Then
        '        If strValue.Substring(strValue.IndexOf(".") - 6, strValue.IndexOf(".") - 2) = "000000" Then
        '            booBanderaDe = True
        '        End If
        '    End If

        If (decValue Mod 1000000) = 0 Then
            booBanderaDe = True
        End If

        objCoin = New Coins.ClsCoins

        Try
            MontoLetras = WrittenAmount(decValue, False)
            With objCoin
                .UdlFileName = gstrBackOfficeUDLName
                .IataCode = strIataCoin
                .Load()
                If booBanderaDe = True Then
                    MontoLetras = MontoLetras & " DE " & .Name.ToUpper
                Else
                    intPosInitial = InStr(MontoLetras, " CON ", CompareMethod.Text)
                    If intPosInitial = 0 Then
                        MontoLetras = MontoLetras & Space(1) & .Name.ToUpper
                    Else
                        If CInt(decValue) = 1000000 Then
                            MontoLetras = Mid(MontoLetras, 1, intPosInitial - 1) & " DE " & _
                            .Name.ToUpper & Space(1) & Mid(MontoLetras, intPosInitial + 1, Len(MontoLetras)) & _
                            Space(1) & .DecimalDescription.ToUpper
                        Else
                            MontoLetras = Mid(MontoLetras, 1, intPosInitial - 1) & Space(1) & _
                            .Name.ToUpper & Space(1) & Mid(MontoLetras, intPosInitial + 1, Len(MontoLetras)) & _
                            Space(1) & .DecimalDescription.ToUpper
                        End If
                    End If
                End If
            End With
            Return MontoLetras
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
        Finally
            objCoin = Nothing
        End Try
    End Function

    Public Function WrittenAmount(ByVal decValue As Decimal, Optional ByVal blnO_Final As Boolean = True) As String


        'Devuelve un número expresado en letras.

        'El parámetro blnO_Final se utiliza en la recursión para saber si se debe colocar

        'la "O" final cuando la palabra es UN(O)

        Dim dblCentavos As Double

        Dim intContDec As Integer

        Dim intContCent As Integer

        Dim intContMil As Integer

        Dim intContMillon As Integer

        Dim strNumLetras As String

        Dim strDecimalLetras As String

        Dim strNumero As New ArrayList

        Dim strDecenas As New ArrayList

        Dim strCentenas As New ArrayList

        Dim blnNegativo As Boolean

        Dim blnPlural As Boolean



        'Se Carga la Moneda y la descripción de los centavos para la moneda local.



        If Int(decValue) = 0.0# Then

            strNumLetras = "CERO"

        End If



        strNumero.Add(vbNullString)

        strNumero.Add("UN")

        strNumero.Add("DOS")

        strNumero.Add("TRES")

        strNumero.Add("CUATRO")

        strNumero.Add("CINCO")

        strNumero.Add("SEIS")

        strNumero.Add("SIETE")

        strNumero.Add("OCHO")

        strNumero.Add("NUEVE")

        strNumero.Add("DIEZ")

        strNumero.Add("ONCE")

        strNumero.Add("DOCE")

        strNumero.Add("TRECE")

        strNumero.Add("CATORCE")

        strNumero.Add("QUINCE")

        strNumero.Add("DIECISEIS")

        strNumero.Add("DIECISIETE")

        strNumero.Add("DIECIOCHO")

        strNumero.Add("DIECINUEVE")

        strNumero.Add("VEINTE")



        strDecenas.Add(vbNullString)

        strDecenas.Add(vbNullString)

        strDecenas.Add("VEINTI")

        strDecenas.Add("TREINTA")

        strDecenas.Add("CUARENTA")

        strDecenas.Add("CINCUENTA")

        strDecenas.Add("SESENTA")

        strDecenas.Add("SETENTA")

        strDecenas.Add("OCHENTA")

        strDecenas.Add("NOVENTA")

        strDecenas.Add("CIEN")



        strCentenas.Add(vbNullString)

        strCentenas.Add("CIENTO")

        strCentenas.Add("DOSCIENTOS")

        strCentenas.Add("TRESCIENTOS")

        strCentenas.Add("CUATROCIENTOS")

        strCentenas.Add("QUINIENTOS")

        strCentenas.Add("SEISCIENTOS")

        strCentenas.Add("SETECIENTOS")

        strCentenas.Add("OCHOCIENTOS")

        strCentenas.Add("NOVECIENTOS")



        If decValue < 0.0# Then

            blnNegativo = True

            decValue = Math.Abs(decValue)

        End If



        If Int(decValue) <> decValue Then

            dblCentavos = Math.Abs(decValue - Int(decValue))

            decValue = Int(decValue)

        End If



        Do While decValue >= 1000000.0#

            intContMillon = intContMillon + 1

            decValue = decValue - 1000000.0#

        Loop



        Do While decValue >= 1000.0#

            intContMil = intContMil + 1

            decValue = decValue - 1000.0#

        Loop



        Do While decValue >= 100.0#

            intContCent = intContCent + 1

            decValue = decValue - 100.0#

        Loop



        If Not (decValue > 10.0# And decValue <= 20.0#) Then

            Do While decValue >= 10.0#

                intContDec = intContDec + 1

                decValue = decValue - 10.0#

            Loop

        End If



        If intContMillon > 0 Then

            If intContMillon >= 1 Then   'si el número es >1000000 usa recursividad

                strNumLetras = WrittenAmount(intContMillon, False)

                If Not blnPlural Then blnPlural = (intContMillon > 1)

                intContMillon = 0

            End If

            strNumLetras = Trim(strNumLetras) & strNumero(intContMillon) & " MILLON"

            'IIf(blnPlural, "ES ", " ")
            If blnPlural Then
                strNumLetras = strNumLetras & "ES "
            Else
                strNumLetras = strNumLetras & " "
            End If
        End If



        If intContMil > 0 Then

            If intContMil >= 1 Then   'si el número es >100000 usa recursividad

                strNumLetras = strNumLetras & WrittenAmount(intContMil, False)

                intContMil = 0

            End If

            strNumLetras = Trim(strNumLetras) & strNumero(intContMil) & " MIL "

        End If



        If intContCent > 0 Then

            If intContCent = 1 And intContDec = 0 And decValue = 0.0# Then

                strNumLetras = strNumLetras & "CIEN"

            Else

                strNumLetras = strNumLetras & strCentenas(intContCent) & " "

            End If

        End If



        If intContDec >= 1 Then

            If intContDec = 1 Then

                strNumLetras = strNumLetras & strNumero(10)

            Else

                strNumLetras = strNumLetras & strDecenas(intContDec)

            End If



            If intContDec >= 3 And decValue > 0.0# Then

                strNumLetras = strNumLetras & " Y "

            End If

        Else

            If decValue >= 0.0# And decValue <= 20.0# Then

                strNumLetras = strNumLetras & strNumero(decValue)

                If decValue = 1.0# And blnO_Final Then

                    strNumLetras = strNumLetras & "O"

                End If

                If dblCentavos > 0.0# Then

                    strDecimalLetras = WrittenAmount(Format$(CInt(dblCentavos * 100.0#), "00"), True)

                    strNumLetras = Trim(strNumLetras) & " CON " & strDecimalLetras '& " CENTAVOS"

                End If

                WrittenAmount = strNumLetras

                Exit Function

            End If

        End If



        If decValue > 0.0# Then

            strNumLetras = strNumLetras & strNumero(decValue)

            If decValue = 1.0# And blnO_Final Then

                strNumLetras = strNumLetras & "O"

            End If

        End If



        If dblCentavos > 0.0# Then

            strDecimalLetras = WrittenAmount(Format$(CInt(dblCentavos * 100.0#), "00"), True)

            strNumLetras = strNumLetras & " CON " + strDecimalLetras '& " CENTAVOS"

        End If



        WrittenAmount = IIf(blnNegativo, "(" & strNumLetras & ")", strNumLetras)

    End Function

    Public Sub gLoadComboBoxWithBasicTables(ByVal strTableName As String, ByRef objComboBox As ComboBox)
        objComboBox.DataSource = Nothing
        objComboBox.Items.Clear()
        objComboBox.DataSource = gListBasicTable(strTableName).Tables(0)
        objComboBox.DisplayMember = "Name"
        objComboBox.ValueMember = "ID"
    End Sub

    Public Sub gTlbSaveToolBarState(ByVal frmName As String)
        Dim tlbButtons(10) As Boolean
        Dim i As Integer
        For i = 0 To 10
            'tlbButtons(i) = objFrmMain.tlbPrincipal.Buttons(i).Enabled
        Next

        Try
            ocolTlbSate.Remove(frmName)
        Catch ex As Exception

        Finally
            ocolTlbSate.Add(tlbButtons, frmName)
        End Try
    End Sub

    Public Sub gTlbRestoreToolBarState(ByVal frmName As String)
        Dim tlbButtonCollection As Object
        Dim i As Integer
        Try
            tlbButtonCollection = ocolTlbSate.Item(frmName)
            For i = 0 To 10
                ' objFrmMain.tlbPrincipal.Buttons(i).Enabled = tlbButtonCollection(i)
            Next

        Catch ex As Exception
            Throw New Exception("No se encontro un estado del toolbar asociado!")
        End Try


    End Sub

    Public Sub gTlbDeActivateNavigation()
        Dim i As Integer
        For i = 0 To 3
            ' objFrmMain.tlbPrincipal.Buttons(i).Enabled = False
        Next
    End Sub

    Public Sub gTlbActivateNavigation()
        Dim i As Integer
        For i = 0 To 3
            'objFrmMain.tlbPrincipal.Buttons(i).Enabled = True
        Next
    End Sub

    Public Sub gTlbDeActivatedEdition()
        Dim i As Integer
        For i = 4 To 10
            'objFrmMain.tlbPrincipal.Buttons(i).Enabled = False
        Next
    End Sub

    Public Sub gTlbActivatedEdition()
        Dim i As Integer
        For i = 4 To 10
            'objFrmMain.tlbPrincipal.Buttons(i).Enabled = True
        Next
    End Sub

    Enum enButtons
        FirstButton
        PreviousButton
        NextButton
        LastButton
        SearchButton
        NewButton
        EditButton
        SaveButton
        UndoButton
        DeleteButton
        CloseButton
    End Enum

    Public Sub gTlbActivateButton(ByVal Button As enButtons)
        'objFrmMain.tlbPrincipal.Buttons(Button).Enabled = True
    End Sub

    Public Sub gTlbDeActivateButton(ByVal Button As enButtons)
        'objFrmMain.tlbPrincipal.Buttons(Button).Enabled = False
    End Sub

    Private Function gListBasicTable(ByVal strTableName As String) As DataSet
        Dim objBasicTables As New BasicTables.clsBasicTable
        Dim dsThirdParty As New DataSet

        objBasicTables.UdlFileName = gstrBackOfficeUDLName
        objBasicTables.TableName = strTableName
        objBasicTables.Name = ""

        dsThirdParty = objBasicTables.List
        Return dsThirdParty

        objBasicTables = Nothing
    End Function

    Public Sub gFirstitem(ByVal grdGrilla As DataGrid)
        grdGrilla.UnSelect(grdGrilla.CurrentCell.RowNumber)
        grdGrilla.CurrentRowIndex = 0
        grdGrilla.Select(grdGrilla.CurrentCell.RowNumber)
        grdGrilla.Refresh()
    End Sub

    Public Sub gPrevItem(ByVal grdGrilla As DataGrid)
        grdGrilla.UnSelect(grdGrilla.CurrentCell.RowNumber)
        If grdGrilla.CurrentCell.RowNumber - 1 >= 0 Then
            grdGrilla.CurrentRowIndex = grdGrilla.CurrentCell.RowNumber - 1
            grdGrilla.Select(grdGrilla.CurrentCell.RowNumber)
            grdGrilla.Refresh()
        Else
            MessageBox.Show("Este es el Primer elemento de la lista", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
        End If
    End Sub

    Public Sub gNextItem(ByVal grdGrilla As DataGrid, _
                         ByVal intRowCount As Integer)
        grdGrilla.UnSelect(grdGrilla.CurrentCell.RowNumber)
        If grdGrilla.CurrentCell.RowNumber + 1 <= intRowCount Then
            grdGrilla.CurrentRowIndex = grdGrilla.CurrentCell.RowNumber + 1
            grdGrilla.Select(grdGrilla.CurrentCell.RowNumber)
            grdGrilla.Refresh()
        Else
            MessageBox.Show("Este es el Ultimo elemento de la lista", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
        End If
    End Sub

    Public Sub gLastItem(ByVal grdGrilla As DataGrid, _
                         ByVal intRowCount As Integer)

        grdGrilla.UnSelect(grdGrilla.CurrentCell.RowNumber)
        grdGrilla.CurrentRowIndex = intRowCount
        grdGrilla.Select(grdGrilla.CurrentCell.RowNumber)
        grdGrilla.Refresh()
    End Sub

    Public Function gSingleNumbers(ByVal Keyascii As Short) As Short
        If InStr("1234567890", Chr(Keyascii)) = 0 Then
            gSingleNumbers = 0
        Else
            gSingleNumbers = Keyascii
        End If
        Select Case Keyascii
            Case 8
                gSingleNumbers = Keyascii
            Case 13
                gSingleNumbers = Keyascii
            Case 44
                gSingleNumbers = Keyascii
            Case 45
                gSingleNumbers = Keyascii
            Case 46
                gSingleNumbers = Keyascii
        End Select
    End Function

    Public Function gSingleLetters(ByVal KeyAscii As Integer) As Integer
        KeyAscii = Asc(UCase(Chr(KeyAscii))) 'Transformar letras minusculas a Masyusculas
        ' Intercepta un codigo ASCII recibido admitiendo solamente
        ' letras, además:
        ' deja pasar sin afectar si recibe tecla de Backspace o enter
        If InStr("ABCDEFGHIJKLMNÑOPQRSTUVWXYZ", Chr(KeyAscii)) = 0 Then
            gSingleLetters = 0
        Else
            gSingleLetters = KeyAscii
        End If
        ' teclas adicionales permitidas
        If KeyAscii = 8 Then gSingleLetters = KeyAscii ' Backspace
        If KeyAscii = 13 Then gSingleLetters = KeyAscii ' Enter
    End Function
#End Region

End Module

