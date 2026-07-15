Imports DB_Component_V2
Imports LogAuditoria
Imports PUser
Imports System.Configuration
Imports System.Collections.Generic
Imports System.Xml.Linq
Imports System.IO
Imports IntegraGlobalVars
Imports System.Linq

Namespace Backoffice
    Public Module General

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
        Public gstrPathReports As String ' Path Reprotes
        Public gstrDBPassword As String ' Path Reprotes
        Public gstrDBName As String ' Nombre de la Base de Datos
        Public gstrDBServerName As String ' Nombre del servidor
        Public gintDecimalPrecision As Integer ' Numero de Decimales 
        Public IntAppName As String 'Nombre de la Aplicación

            Public AppNameDS As String 'Nombre de la Aplicación
        Public AppNameDS1 As Boolean 'Nombre de la Aplicación

        Public gintFeeDecimalPrecision As Integer ' Numero de Decimales
        Public gbolFee As Boolean

        Public gbolUEN As Boolean


        Public gintActiveFuncionalityLog As Integer ' Numero de Decimales 

        Public gcolStatitcs As Boolean

        Public gMblnhandledEB As Boolean ' Maneja FE
        Public gMblnIsService As Boolean ' No es Agencia de Viajes
        Public gMPhase As Integer
        Public gMContingency As Integer = 0

#End Region
        'Dim objFrmMain As frmMain
        Private ocolTlbSate As New Collection

#Region "Properties"


        Private _UserName As String
        Private _LoginName As String
        Private _IsInitOk As Boolean
        Private blnStatistics As Boolean
        Public Property IsInitOk() As Boolean
            Get
                Return _IsInitOk
            End Get
            Set(ByVal Value As Boolean)
                _IsInitOk = Value
            End Set
        End Property
        Public Property Statistics() As Boolean
            Get
                Return blnStatistics
            End Get
            Set(ByVal Value As Boolean)
                blnStatistics = Value
            End Set
        End Property

        Public Property UserName() As String
            Get
                Return _UserName
            End Get
            Set(ByVal Value As String)
                _UserName = Value
            End Set
        End Property
        Public Property LoginName() As String
            Get
                Return _LoginName
            End Get
            Set(ByVal Value As String)
                _LoginName = Value
            End Set
        End Property

#End Region
        Public gblnApplication As Integer = 0
        Public gstrApplicationName As String

        Public Enum AppVersionEnum As Integer
            Finance = 0
            Billing = 1
        End Enum
        Public gstrBackground As String
        Public Event TerminarApp()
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
                                MontoLetras = Mid(MontoLetras, 1, intPosInitial - 1) & " DE " &
                                .Name.ToUpper & Space(1) & Mid(MontoLetras, intPosInitial + 1, Len(MontoLetras)) &
                                Space(1) & .DecimalDescription.ToUpper
                            Else
                                MontoLetras = Mid(MontoLetras, 1, intPosInitial - 1) & Space(1) &
                                .Name.ToUpper & Space(1) & Mid(MontoLetras, intPosInitial + 1, Len(MontoLetras)) &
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

        Public Sub Main(ByVal CmdArgs() As String)
            Dim objAuthetication As New clsAuthentication
            ' Dim objSplash As frmSplash
            Dim objPermission As New clsPermission
            Dim objTravelAgencyBranch As New TravelAgencies.clsTravelAgencyBranches
            Dim objTravelAgency As New TravelAgencies.clsTravelAgencies
            Dim objBasicTable As New BasicTables.clsBasicTable
            Dim odb As New DB_Component_V2.DataBaseCompV2.clsConnection

            odb.UDLFile = System.Environment.SystemDirectory & "/databasesConnections/" & gstrBackOfficeUDLName
            'gstrDBName = odb.DBName
            'gstrDBServerName = odb.ServerName
            'gstrDBUser = odb.User
            'gstrDBPassword = odb.Password
            odb = Nothing

            'Dim strPathSplash As String
            'Dim dsconfig As New DataSet
            'Dim imgImageSplash As System.Drawing.Image


            'If System.IO.File.Exists(Application.StartupPath & "\ConfigXmlFile.xml") Then
            '    dsconfig.ReadXml(Application.StartupPath & "\ConfigXmlFile.xml")
            'Else
            '    MsgBox("El archivo ConfigXmlFile.xml no se encuentra en la ruta: " & Application.StartupPath)
            '    Exit Sub
            '    'Throw New Exception("upps!!!")
            'End If

            'gstrApplicationName = dsconfig.Tables(0).Rows(0)("ProductName")
            'strPathSplash = dsconfig.Tables(0).Rows(0)("Splash")
            'gstrBackground = dsconfig.Tables(0).Rows(0)("Background")




            'If gstrApplicationName = "Billing" Then
            '    gblnApplication = AppVersionEnum.Billing
            'End If


            'If gstrApplicationName = "Finance" Then
            '    gblnApplication = AppVersionEnum.Finance
            'End If

            '''''''''''''''''''''
            Dim strFec As String
            Dim fFile As New IO.FileInfo("BackOffice.exe")
            strFec = fFile.LastWriteTime.ToShortDateString
            ''''''''''''''''''''''''''

            Dim objFrmTravelAgencyBranches As frmTravelAgencyBranches

            Try

                objAuthetication.AutUDLFileName = gstrAutheticationUDLName
                objAuthetication.AppUDLFileName = gstrBackOfficeUDLName

                If objAuthetication.Authenticate(Application.ProductName) Then
                    gstrUsuario = objAuthetication.User.Login
                    gstrClave = objAuthetication.User.Password
                    gintUserCode = objAuthetication.User.UserCode
                    objPermission.autUDLFileName = objAuthetication.AutUDLFileName

                    _UserName = String.Format("{0} {1}", objAuthetication.User.FirstName.Trim(), objAuthetication.User.LastName.Trim())

                    'para luego utilizarlo como parametro en el modulo de auditoria
                    objPermission.Login = objAuthetication.User.Login
                    objPermission.ApplicationName = Application.ProductName
                    IntAppName = Application.ProductName
                    objPermission.Load()
                    gintAppCode = objPermission.ApplicationCode

                    gcolPermission = objPermission.Permission
                    gcolTravelAgencyBranches = objPermission.TravelAgencyBranches

                    Dim menu As String
                    menu = "\tree.xml"

                    Dim alkosto As Boolean = False
                    If (ConfigurationManager.AppSettings.AllKeys.Contains("alkosto")) Then
                        If ConfigurationManager.AppSettings("alkosto").ToString().Equals("1") Then
                            alkosto = True
                        End If
                    End If



                       If System.IO.File.Exists(Application.StartupPath + menu) Then
                        Dim xmlDoc As XDocument = XDocument.Load(Application.StartupPath + menu)
                        Dim oItem As Object
                        Dim e As XElement
                        Try
                            For Each e In xmlDoc.Root.Descendants()
                                For Each oItem In gcolPermission
                                    If oItem.name = "Estadisticas de Gerencia" Then
                                        gcolStatitcs = True
                                    End If
                                    If oItem.Malias = e.Attribute("name").Value.ToString And oItem.Malias <> "mnuFilesDel" Then
                                        e.Attribute("Hab").SetValue("True")
                                        gcolPermission.Remove(oItem.Malias)
                                        'Exit For
                                    End If
                                    If oItem.Code=99999999Then
                                        AppNameDS=oItem.Name 
                                        AppNameDS1=objPermission.DifF(AppNameDS)
                                    End If              
                                Next
                            Next
                        Catch ex As Exception
                            
                        End Try

                        xmlDoc.Save(Application.StartupPath + "\trvMenu.xml")
                    End If





                    'If System.IO.File.Exists(Application.StartupPath + menu) Then
                    '    Dim xmlDoc As XDocument = XDocument.Load(Application.StartupPath + menu)
                    '    Dim oItem As Object
                    '    Dim e As XElement
                    '    Try
                    '        For Each e In xmlDoc.Root.Descendants()
                    '            If Not alkosto Then

                    '                If e.Attribute("name").Value = "mnuConALKOSTO" Or e.Attribute("name").Value = "mnuErrorEB21" Or e.Attribute("name").Value = "mnuReenvioEB21" Then
                    '                    e.Attribute("Hab").SetValue("False")
                    '                Else

                    '                    e.Attribute("Hab").SetValue("True")
                    '                End If
                    '            End If
                    '            For Each oItem In gcolPermission
                    '                If oItem.name = "Estadisticas de Gerencia" Then
                    '                    gcolStatitcs = True
                    '                End If
                    '                If oItem.Malias = e.Attribute("name").Value.ToString Then
                    '                    If alkosto And e.Attribute("name").Value = "mnuConALKOSTO" Or e.Attribute("name").Value = "mnuErrorEB21" Or e.Attribute("name").Value = "mnuReenvioEB21" Then
                    '                        e.Attribute("Hab").SetValue("True")
                    '                        gcolPermission.Remove(oItem.Malias)
                    '                    Else
                    '                        e.Attribute("Hab").SetValue("True")
                    '                        gcolPermission.Remove(oItem.Malias)
                    '                    End If
                    '                    'Exit For
                    '                End If
                    '            Next
                    '        Next
                    '    Catch ex As Exception




                    '    End Try

                    '    xmlDoc.Save(Application.StartupPath + "\trvMenu.xml")
                    'End If





                    If objPermission.TravelAgencyBranches.Count > 0 Then

                        objFrmTravelAgencyBranches = New frmTravelAgencyBranches
                        AddHandler objFrmTravelAgencyBranches.Salir, AddressOf Terminar
                        objFrmTravelAgencyBranches.TravelAgencyBranches = objPermission.TravelAgencyBranches
                        objFrmTravelAgencyBranches.MostrarHistorico = gcolPermission.Contains("ConsultaHistorico")

                        objFrmTravelAgencyBranches.ShowDialog()

                        gintTravelAgencyBranchID = objFrmTravelAgencyBranches.TravelAgencyBranchID
                        gMblnhandledEB = objFrmTravelAgencyBranches.HandleEB
                        gMblnIsService = objFrmTravelAgencyBranches.isService
                        IntegraGlobalVars.Globals.MhandledEB = gMblnhandledEB
                        IntegraGlobalVars.Globals.MIsService = gMblnIsService
                        objFrmTravelAgencyBranches = Nothing
                    Else
                        gintTravelAgencyBranchID = objPermission.TravelAgencyBranches.Item(1).ID
                    End If
                    gMPhase = LoadPhaseEB()
                    'Capturamos la agencia y la compañia de la sucursal
                    If gintTravelAgencyBranchID = 0 Then
                        Exit Sub
                    End If
                    With objTravelAgencyBranch
                        .UdlFileName = gstrBackOfficeUDLName
                        .ID = gintTravelAgencyBranchID
                        .Load()

                        gintTravelAgencyID = .AgencyID
                        gintCompanyID = .CompanyID
                        gstrTravelAgencyBranchName = .Name
                        _LoginName = gstrTravelAgencyBranchName
                        gbolFee = objTravelAgencyBranch.FeeAutomatic
                        gbolUEN = objTravelAgencyBranch.UEN
                        gintDecimalPrecision = .Decimales
                        gintActiveFuncionalityLog = .ActivarTraza

                    End With

                    'Capturamos el Grupo al que pertenece la agencia
                    With objTravelAgency
                        .UdlFileName = gstrBackOfficeUDLName
                        .ID = gintTravelAgencyID
                        .Load()

                        gintGroupID = .GroupID
                        gstrtravelAgencyName = .Name
                    End With

                    'Capturamos el Nombre del Grupo
                    With objBasicTable
                        .UdlFileName = gstrBackOfficeUDLName
                        .TableName = "GroupsOfAgencies"
                        .ID = gintGroupID
                        .Load()

                        gstrGroupName = .Name
                    End With

                    gintFeeDecimalPrecision = 2

                    'Cargo parametros de actualizacion automatica


                    Dim TheAssembly As System.Reflection.Assembly
                    Dim PathDlls As String
                    PathDlls = Directory.GetCurrentDirectory()
                    'TheAssembly = System.Reflection.Assembly.LoadFile(PathDlls & "AutomaticUpdate.dll")

                    'Dim objclsAutomaticUpdates As Object = TheAssembly.CreateInstance("AutomaticUpdate.AutomaticUpdate.clsAutomaticUpdates")
                    'propiedades

                    Dim Asss As String

                    Dim propUdlFileName As System.Reflection.PropertyInfo

                    objAuthetication = Nothing
                    objPermission = Nothing
                    objTravelAgencyBranch = Nothing
                    objTravelAgency = Nothing
                    objBasicTable = Nothing
                    odb = Nothing

                    'objFrmMain.ShowDialog()
                    'Call objFrmMain.Dispose()
                    'End

                    _IsInitOk = True

                Else
                    If Len(objAuthetication.DBError) > 0 Then
                        MsgBox(objAuthetication.DBError)
                    End If
                End If

            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End Try
        End Sub
        Private Function LoadPhaseEB() As Integer

            Dim ds As New DataSet()
            Dim phase As Integer
            Dim objCompanies As New CountableCompanies.clsCountableCompanies With {
                   .UdlFileName = gstrBackOfficeUDLName
               }
            ds = objCompanies.loadDataDian()
            If (ds.Tables(2).Rows.Count > 0) Then
                If ds.Tables(2).Rows(0)("Phase").ToString().Equals("Fase 2") Then
                    phase = 2
                Else
                    phase = 1
                End If

            Else
                phase = 0

            End If
            Return phase

        End Function

        Private Sub Terminar()
            IsInitOk = False
        End Sub
        Public Sub gLoadComboBoxWithBasicTables(ByVal strTableName As String, ByRef objComboBox As ComboBox)
            objComboBox.DataSource = Nothing
            objComboBox.Items.Clear()
            objComboBox.DataSource = gListBasicTable(strTableName).Tables(0)
            objComboBox.DisplayMember = "Name"
            objComboBox.ValueMember = "ID"
        End Sub
        Public Sub gLoadComboBoxWithBasicTablesForConcepts(ByVal strTableName As String, ByRef objComboBox As ComboBox)
            objComboBox.DataSource = Nothing
            objComboBox.Items.Clear()
            objComboBox.DataSource = gListBasicTableForConcepts(strTableName).Tables(0)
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
                'ocolTlbSate.Remove(frmName)
            Catch ex As Exception

            Finally
                'ocolTlbSate.Add(tlbButtons, frmName)
            End Try
        End Sub

        Public Sub gTlbRestoreToolBarState(ByVal frmName As String)
            Dim tlbButtonCollection As Object
            Dim i As Integer
            Try
                'tlbButtonCollection = ocolTlbSate.Item(frmName)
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
                'objFrmMain.tlbPrincipal.Buttons(i).Enabled = False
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
        Private Function gListBasicTableForConcepts(ByVal strTableName As String) As DataSet
            Dim objBasicTables As New BasicTables.clsBasicTable
            Dim dsThirdParty As New DataSet

            objBasicTables.UdlFileName = gstrBackOfficeUDLName
            objBasicTables.TableName = strTableName
            objBasicTables.Name = ""

            dsThirdParty = objBasicTables.ListDocumentsForConcepts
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

        Public Sub gNextItem(ByVal grdGrilla As DataGrid,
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

        Public Sub gLastItem(ByVal grdGrilla As DataGrid,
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
End Namespace