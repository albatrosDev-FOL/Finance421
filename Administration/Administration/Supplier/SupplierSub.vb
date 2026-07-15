Imports BackOffice.Backoffice
Imports System.Windows.Forms

Namespace Administration

    Public Class SupplierSub
        Inherits IntegraMenuUserC.ContainerUF

#Region "Variable"

        Private mintSupplierID As Integer
        Private mintThirdPartyID As Integer
        Private mintRowCount As Integer
        Private mdsTravelAgencyBranches As DataSet
        Private intCustomer As Integer
        Private intTercero As Integer
        Private strNit As String
        Private booCliente As Boolean
        Private ds As DataSet
        Private oParams As Collection

#End Region

#Region "Properties"

        Public Property dsTravelAgencyBranches() As DataSet
            Get
                Return mdsTravelAgencyBranches
            End Get
            Set(ByVal Value As DataSet)
                mdsTravelAgencyBranches = Value
            End Set
        End Property

        Public Property Tercero() As Integer
            Get
                Return intTercero
            End Get
            Set(ByVal Value As Integer)
                intTercero = Value
            End Set
        End Property

        Public Property Customer() As Integer
            Get
                Return intCustomer
            End Get
            Set(ByVal Value As Integer)
                intCustomer = Value
            End Set
        End Property

        Public Property Nit() As String
            Get
                Return strNit
            End Get
            Set(ByVal Value As String)
                strNit = Value
            End Set
        End Property

#End Region

#Region "Events"

        Private Sub SupplierSub_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load




            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

            Me.Tittle = "SubProveedores"
            'Me.InitializeComponent()
            ThirdPartyBasicData1.txtCodigoSubCliente.Visible = True
            ThirdPartyBasicData1.lblSubCliente.Visible = True
            ThirdPartyBasicData1.txtCodigoSubCliente.Enabled = True
            'ThirdPartyBasicData1.TextBoxEmailAlt.Visible = True
            'ThirdPartyBasicData1.LblMailAlt.Visible = True
            'ThirdPartyBasicData1.TextBoxEmailAlt.Enabled = True
            'ThirdPartyBasicData1.LblMailAlt.Enabled = True

            '  ThirdPartyBasicData1.txtPOBox.Location = New System.Drawing.Point(199, 240)

            EditItem()

        End Sub

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 5 'Nuevo
                    'If Edita Then
                    '    blnEdit = True
                    '    Call NewItem()
                    'Else
                    '    MessageBox.Show("No tiene suficientes permisos para realizar esta operación", "Finance", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    'End If

                Case 6 'Editar
                    'EditItem()

                Case 7 'Grabar
                    SaveItem()

                Case 10 'Salir
                    'stablishment = Nothing
                    'tributary_info = Nothing
                    'camera_info = Nothing
                    'RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()

            End Select
        End Sub

#End Region

#Region "Methods"


        Public Sub New()
            MyBase.New()

            'This call is required by the Windows Form Designer.
            InitializeComponent()

            'Add any initialization after the InitializeComponent() call

        End Sub



        Private Sub SaveItem()

            Dim obj As New Customer.SubCustomer, digitVer As Integer, TipContMan As Integer, Idcm As String, dateCM As DateTime,
                sale As Boolean


            If Not (Me.ThirdPartyBasicData1.TextBoxDV.Text = "") Then
                digitVer = Integer.Parse(ThirdPartyBasicData1.TextBoxDV.Text)
            End If

            If (Not ComboBoxTypeConMan.SelectedValue Is Nothing OrElse Not ComboBoxTypeConMan.SelectedValue = 0) Then
                Idcm = TextBoxIDConMan.Text
                TipContMan = Integer.Parse(ComboBoxTypeConMan.SelectedValue.ToString)
                dateCM = DateTimeFechaMan.Value
            End If


            If mValidate() = True Then

                Try
                    With obj
                        .UdlFileName = gstrBackOfficeUDLName
                        .SaveSupplier(intTercero, Me.ThirdPartyBasicData1.txtFirstName.Text, ThirdPartyBasicData1.txtLastName.Text,
                            ThirdPartyBasicData1.lstDocumentType.SelectedValue, ThirdPartyBasicData1.txtDocumentNumber.Text +
                            ThirdPartyBasicData1.txtCodigoSubCliente.Text, ThirdPartyBasicData1.txtCodigoSubCliente.Text,
                            ThirdPartyBasicData1.lstCity.SelectedValue, ThirdPartyBasicData1.txtPhone.Text, ThirdPartyBasicData1.txtFax.Text,
                            ThirdPartyBasicData1.txtAddress.Text, ThirdPartyBasicData1.txtMobile.Text, ThirdPartyBasicData1.txtEmail.Text,
                            ThirdPartyBasicData1.txtPOBox.Text, ThirdPartyBasicData1.lstTaxPayerType.SelectedValue, ThirdPartyBasicData1.txtCodeDANE.Text,
                            ThirdPartyBasicData1.lstCountry.SelectedValue, ThirdPartyBasicData1.txtActividad.Tag, ThirdPartyBasicData1.lsNaturaleza.SelectedItem,
                            digitVer, ThirdPartyBasicData1.TextBoxEmailAlt.Text, 0, 0, 0, 0, chkTicketStock.Checked, chkVoucherStock.Checked,
                            chkReportsInternationalTicketsToBSP.Checked, chkReportsNationalTicketsToBSP.Checked, chkVouchersInToReport.Checked,
                            txtAmadeusIataCode.Text, txtAcronym.Text, ThirdPartyBasicData1.ComboBoxTypeSupplier.SelectedValue,
                            TipContMan, Idcm, dateCM, gstrUsuario)
                    End With
                    sale = True

                Catch ex As Exception

                    Dim strMessage As String
                    strMessage = ex.Message

                    If strMessage.Contains("IX_ThirdParties") Then
                        strMessage = "El número de documento " & ThirdPartyBasicData1.txtDocumentNumber.Text & ThirdPartyBasicData1.txtCodigoSubCliente.Text & " ya existe"
                    ElseIf strMessage.Contains("IX_Supplier_1") Then
                        strMessage = "La sigla " & txtAcronym.Text & " ya existe"
                    End If

                    MessageBox.Show(strMessage, Me.Text)

                Finally
                    obj = Nothing
                End Try

            End If

            If sale Then
                MessageBox.Show("El subproveedor se guardó correctamente", "Administración", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Me.Dispose()
            End If

        End Sub

        Private Sub EditItem()

            Dim objSupplier As Suppliers.clsSuppliers
            Dim intIndex As Integer
            Dim intIndex1 As Integer

            mintSupplierID = intCustomer      'Me.grdListSuppliers.Item(Me.grdListSuppliers.CurrentCell.RowNumber, 0)
            mintThirdPartyID = intTercero        ' Me.grdListSuppliers.Item(Me.grdListSuppliers.CurrentCell.RowNumber, 1)

            Try
                Call mLoadBasciTable()

                objSupplier = New Suppliers.clsSuppliers
                objSupplier.UdlFileName = gstrBackOfficeUDLName
                objSupplier.ID = mintSupplierID
                objSupplier.Load()
                Me.ThirdPartyBasicData1.ComboBoxTypeSupplier.SelectedValue = objSupplier.Suptype
                Me.ThirdPartyBasicData1.txtFirstName.Text = objSupplier.ThirdParty.FirstName
                Me.ThirdPartyBasicData1.txtLastName.Text = objSupplier.ThirdParty.LastName

                Me.ThirdPartyBasicData1.txtMobile.Text = objSupplier.ThirdParty.MobilePhoneNumber
                Me.ThirdPartyBasicData1.txtPhone.Text = objSupplier.ThirdParty.PhoneNumber
                '  Me.ThirdPartyBasicData1.txtPOBox.Location = New System.Drawing.Point(199, 240)
                Me.ThirdPartyBasicData1.txtPOBox.Text = objSupplier.ThirdParty.POBox
                Me.ThirdPartyBasicData1.txtFax.Text = objSupplier.ThirdParty.FaxNumber
                Me.ThirdPartyBasicData1.txtEmail.Text = objSupplier.ThirdParty.Email
                Me.ThirdPartyBasicData1.txtDocumentNumber.Text = objSupplier.ThirdParty.DocumentNumber
                Me.ThirdPartyBasicData1.txtDocumentNumber.Enabled = False
                Me.ThirdPartyBasicData1.txtAddress.Text = objSupplier.ThirdParty.Address

                Me.ThirdPartyBasicData1.txtActividad.Text = objSupplier.sActividad
                Me.ThirdPartyBasicData1.txtActividad.Tag = objSupplier.Actividad
                Me.ThirdPartyBasicData1.lsNaturaleza.SelectedItem = objSupplier.Naturaleza

                If (Not objSupplier.TypeCM = 0) Then
                    Me.TextBoxIDConMan.Text = objSupplier.IdCM
                    Me.ComboBoxTypeConMan.SelectedValue = objSupplier.TypeCM
                    Me.DateTimeFechaMan.Value = objSupplier.DateCM
                End If

                RemoveHandler Me.ThirdPartyBasicData1.lstCountry.SelectedIndexChanged, AddressOf Me.ThirdPartyBasicData1.lstCountry_SelectedIndexChanged
                Me.ThirdPartyBasicData1.lstCountry.SelectedValue = objSupplier.ThirdParty.CountryID
                AddHandler Me.ThirdPartyBasicData1.lstCountry.SelectedIndexChanged, AddressOf Me.ThirdPartyBasicData1.lstCountry_SelectedIndexChanged

                Call mLoadCityByCountry()

                RemoveHandler Me.ThirdPartyBasicData1.lstCity.SelectedIndexChanged, AddressOf Me.ThirdPartyBasicData1.lstCity_SelectedIndexChanged
                Me.ThirdPartyBasicData1.lstCity.SelectedValue = objSupplier.ThirdParty.CityIataCode
                AddHandler Me.ThirdPartyBasicData1.lstCity.SelectedIndexChanged, AddressOf Me.ThirdPartyBasicData1.lstCity_SelectedIndexChanged

                Me.ThirdPartyBasicData1.lstDocumentType.SelectedValue = objSupplier.ThirdParty.DocumentTypeID
                Me.ThirdPartyBasicData1.TextBoxDV.Text = IIf(objSupplier.ThirdParty.MstrDigitVerification1.ToString().Equals("-1"), "", objSupplier.ThirdParty.MstrDigitVerification1.ToString())
                Me.ThirdPartyBasicData1.lstTaxPayerType.SelectedValue = objSupplier.ThirdParty.TaxPayerTypeID
                Me.ThirdPartyBasicData1.txtCodeDANE.Text = objSupplier.ThirdParty.CodeDANE
                Me.txtAmadeusIataCode.Text = objSupplier.AmadeusIataCode
                Me.txtAcronym.Text = objSupplier.Acronym
                Me.chkVoucherStock.Checked = objSupplier.VoucherStock
                Me.chkVouchersInToReport.Checked = objSupplier.VouchersInToReport
                Me.chkTicketStock.Checked = objSupplier.TicketStock
                Me.chkReportsNationalTicketsToBSP.Checked = objSupplier.ReportsNationalTicketsToBSP
                Me.chkReportsInternationalTicketsToBSP.Checked = objSupplier.ReportsInternationalTicketsToBSP

                ThirdPartyBasicData1.ComboBoxTypeSupplier.Enabled = False
                ThirdPartyBasicData1.lsNaturaleza.Enabled = False
                ThirdPartyBasicData1.lstDocumentType.Enabled = False
                ThirdPartyBasicData1.txtCodigoSubCliente.Enabled = True

            Catch ex As Exception
                Dim exe As New IntegraExceptions.clsException
                exe.SaveException(ex.Message.ToString, ex.StackTrace.ToString, System.Reflection.MethodInfo.GetCurrentMethod.Name, "", ex.Source.ToString)
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objSupplier = Nothing
            End Try

        End Sub

        Private Function mValidate() As Boolean
            mValidate = True

            If (Not IsNothing(Me.ThirdPartyBasicData1.lsNaturaleza.SelectedItem) AndAlso Not IsNothing(Me.ThirdPartyBasicData1.lstDocumentType.SelectedValue) AndAlso Me.ThirdPartyBasicData1.lsNaturaleza.SelectedItem.ToString().Equals("Jurídica") AndAlso Not ThirdPartyBasicData1.lstDocumentType.SelectedValue.ToString().Equals("4")) Then
                MessageBox.Show("Para persona con naturaleza jurídica solo se permite Nit como tipo de documento. ", "Persona Jurídica", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                mValidate = False
                Exit Function
            End If

            If Len(Me.ThirdPartyBasicData1.txtActividad.Text) = 0 Then
                MessageBox.Show("Falta digitar la actividad económica", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If

            If Len(Me.ThirdPartyBasicData1.lsNaturaleza.SelectedItem) = 0 Then
                MessageBox.Show("Falta digitar la Naturaleza Jurídica", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If

            If Len(Me.ThirdPartyBasicData1.txtFirstName.Text) = 0 Then
                MessageBox.Show("Falta Digitar el Nombre del Proveedor", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                mValidate = False
                Exit Function
            End If

            If Len(Me.ThirdPartyBasicData1.txtAddress.Text) < 8 Then
                MessageBox.Show("La dirección de contacto debe tener al menos 8 dígitos", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If

            If Len(Me.ThirdPartyBasicData1.txtDocumentNumber.Text) = 0 Then
                MessageBox.Show("Falta Digitar el Documento de Identificación", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                mValidate = False
                Exit Function
            End If

            If Len(Me.ThirdPartyBasicData1.txtPhone.Text) = 0 Then
                MessageBox.Show("Falta digitar el numero de teléfono", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If

            If Len(Me.txtAmadeusIataCode.Text) = 0 Then
                MessageBox.Show("Falta digitar el Codigo del Proveedor", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If

            If Me.ThirdPartyBasicData1.lstCountry.SelectedValue = Nothing Then
                MessageBox.Show("Falta seleccionar el pais", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If

            If Me.ThirdPartyBasicData1.lstCity.SelectedValue = Nothing Then
                MessageBox.Show("Falta seleccionar la ciudad", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If
            If (Not Me.ThirdPartyBasicData1.validateDocumentNumber()) Then
                mValidate = False
                Exit Function
            End If

            If ThirdPartyBasicData1.ComboBoxTypeSupplier.SelectedValue = Nothing Then

                MessageBox.Show("Falta seleccionar el tipo de proveedor", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If

            If ThirdPartyBasicData1.ComboBoxTypeSupplier.Text = "Seleccione..." Then
                MessageBox.Show("Falta seleccionar el tipo de proveedor", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If

            If (Not validateConManItems()) Then
                MessageBox.Show("Debe ingresar información completa de contrato de mandato", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If

            If Not ValidateCodeThirdPartySub(ThirdPartyBasicData1.txtCodigoSubCliente.Text, intTercero) Then
                mValidate = False
                Exit Function
            End If

            If Len(Me.ThirdPartyBasicData1.txtDocumentNumber.Text) > 0 And mintSupplierID = 0 Then
                Dim objListSupplier As Suppliers.clsSuppliers
                Dim objDataSet As DataSet

                objListSupplier = New Suppliers.clsSuppliers

                objListSupplier.UdlFileName = gstrBackOfficeUDLName
                objListSupplier.ThirdPartyID = 2 'Proveedores
                objListSupplier.ThirdParty.LastName = "%"
                objListSupplier.ThirdParty.FirstName = "%"
                objListSupplier.ThirdParty.DocumentNumber = Me.ThirdPartyBasicData1.txtDocumentNumber.Text
                objListSupplier.ThirdParty.TravelAgencyBranchID = gintTravelAgencyBranchID
                objDataSet = objListSupplier.List()

                If Not IsDBNull(objDataSet) Then
                    If objDataSet.Tables.Count > 0 Then
                        If objDataSet.Tables(0).Rows.Count > 0 Then
                            MessageBox.Show(" El Proveedor ya Existe", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                            mValidate = False
                            Exit Function
                        End If
                    End If
                End If
                objListSupplier = Nothing
            End If
            If Len(Me.txtAcronym.Text) > 0 Then
                Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
                Dim dssuppliers As DataSet

                odb.UDLFile = System.Environment.SystemDirectory & "/databasesconnections/" & gstrBackOfficeUDLName
                odb.SPName = "sp_ExistAcronym"
                odb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

                oParams = New Collection

                AddParameter("@strAcronym", Me.txtAcronym.Text, DbType.String)

                If odb.ExecuteSP(oParams) Then
                    dssuppliers = odb.Dataset
                    If dssuppliers.Tables.Count > 0 Then
                        If dssuppliers.Tables(0).Rows.Count > 0 Then
                            'If dssuppliers.Tables(0).Rows(0).Item("ID") <> mintSupplierID Then
                            MessageBox.Show("La sigla " & Me.txtAcronym.Text & " ya se encuentra asignada a un Proveedor", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                            mValidate = False
                            Exit Function
                            'End If
                        End If
                    End If
                End If
            Else
                MessageBox.Show("Falta Digitar la Sigla del Proveedor", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If

        End Function

        Private Function validateConManItems() As Boolean
            Dim val As Boolean = True
            If (Not String.IsNullOrEmpty(LTrim(RTrim(Trim(TextBoxIDConMan.Text))))) Then
                If (IsNothing(ComboBoxTypeConMan.SelectedValue) OrElse ComboBoxTypeConMan.SelectedValue = 0) Then
                    val = False
                End If
            End If
            If (Not IsNothing(ComboBoxTypeConMan.SelectedValue) AndAlso Not ComboBoxTypeConMan.SelectedValue = 0) Then
                If (String.IsNullOrEmpty(LTrim(RTrim(Trim(TextBoxIDConMan.Text))))) Then
                    val = False
                End If
            End If
            Return val
        End Function


        Private Function ValidateCodeThirdPartySub(strCode As String, intThirdPartyId As Integer) As Boolean

            Try

                Dim mValidate As Boolean = True

                Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
                Dim dssuppliers As DataSet

                odb.UDLFile = System.Environment.SystemDirectory & "/databasesconnections/" & gstrBackOfficeUDLName
                odb.SPName = "SP_ValidateCodeThirdPartySub"
                odb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

                oParams = New Collection
                AddParameter("@Code", strCode, DbType.String)
                AddParameter("@customer", 0, DbType.Int32)
                AddParameter("@ThirdPartyId_Prim", intThirdPartyId, DbType.Int32)

                If odb.ExecuteSP(oParams) Then
                    dssuppliers = odb.Dataset
                    If dssuppliers.Tables.Count > 0 Then
                        If dssuppliers.Tables(0).Rows.Count > 0 Then
                            MessageBox.Show("El código  " & strCode & " ya se encuentra asignado al Subproveedor " & dssuppliers.Tables(0).Rows(0)("ThirdPartyName").ToString(), "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                            mValidate = False
                        End If
                    End If
                End If

                Return mValidate

            Catch ex As Exception
                Throw New Exception(ex.Message)
            End Try
        End Function


        Private Sub mLoadCityByCountry()

            Dim objCities As Cities.clsCities
            Dim objDataSet2 As DataSet

            Try
                objCities = New Cities.clsCities
                objCities.UdlFileName = gstrBackOfficeUDLName
                objCities.CountryID = Me.ThirdPartyBasicData1.lstCountry.SelectedValue
                objDataSet2 = objCities.ListByCountry

                RemoveHandler Me.ThirdPartyBasicData1.lstCity.SelectedIndexChanged, AddressOf Me.ThirdPartyBasicData1.lstCity_SelectedIndexChanged
                Me.ThirdPartyBasicData1.lstCity.DataSource = objDataSet2.Tables(0)
                Me.ThirdPartyBasicData1.lstCity.DisplayMember = "Name"
                Me.ThirdPartyBasicData1.lstCity.ValueMember = "IATACode"
                Me.ThirdPartyBasicData1.lstCity.SelectedIndex = -1
                AddHandler Me.ThirdPartyBasicData1.lstCity.SelectedIndexChanged, AddressOf Me.ThirdPartyBasicData1.lstCity_SelectedIndexChanged
            Catch ex As Exception
                Dim exe As New IntegraExceptions.clsException
                exe.SaveException(ex.Message.ToString, ex.StackTrace.ToString, System.Reflection.MethodInfo.GetCurrentMethod.Name, "", ex.Source.ToString)
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objCities = Nothing
                objDataSet2 = Nothing
            End Try

        End Sub

        Private Sub loadTypesSup()
            Dim objSupplier As Suppliers.clsSuppliers
            Dim dataset_Types As New DataSet
            objSupplier = New Suppliers.clsSuppliers()
            objSupplier.UdlFileName = gstrBackOfficeUDLName
            dataset_Types = objSupplier.loadTypes()
            Me.ThirdPartyBasicData1.loadSupplierTypes(dataset_Types)

        End Sub

        Private Sub loadTypeCM()
            Dim objSupplier As Suppliers.clsSuppliers
            Dim dataset_Types As New DataSet
            Dim dr As DataRow


            objSupplier = New Suppliers.clsSuppliers()
            objSupplier.UdlFileName = gstrBackOfficeUDLName
            dataset_Types = objSupplier.loadTypesCM()
            If dataset_Types.Tables(0).Rows().Count > 0 Then
                dr = dataset_Types.Tables(0).NewRow()
                dr("name") = "Seleccione..."
                dr("id") = 0
                dataset_Types.Tables(0).Rows.Add(dr)
                ComboBoxTypeConMan.DataSource = dataset_Types.Tables(0)
                ComboBoxTypeConMan.DisplayMember = "name"
                ComboBoxTypeConMan.ValueMember = "id"
                ComboBoxTypeConMan.SelectedValue = 0
            End If

        End Sub

        Private Sub mLoadBasciTable()
            Dim objCountries As Countries.clsCountries
            Dim objDataSet As DataSet
            Dim objCities As Cities.clsCities


            Try
                loadTypesSup()

                loadTypeCM()
                objCountries = New Countries.clsCountries
                objCountries.UdlFileName = gstrBackOfficeUDLName
                objDataSet = objCountries.ListByID

                Dim dtDataTable As DataTable
                Dim dcDataColumn As DataColumn
                Dim drRow As DataRow
                Dim intIndex As Integer

                dtDataTable = New DataTable("Countries")
                dcDataColumn = New DataColumn("ID", System.Type.GetType("System.Int32"))
                dcDataColumn.ReadOnly = False
                dtDataTable.Columns.Add(dcDataColumn)
                dcDataColumn = New DataColumn("Name", System.Type.GetType("System.String"))
                dcDataColumn.ReadOnly = False
                dtDataTable.Columns.Add(dcDataColumn)
                dcDataColumn = Nothing

                If objDataSet.Tables(0).Rows.Count > 1 Then
                    drRow = dtDataTable.NewRow
                    drRow("ID") = 0
                    drRow("Name") = "Seleccione..."
                    dtDataTable.Rows.Add(drRow)
                End If

                For intIndex = 0 To objDataSet.Tables(0).Rows.Count - 1
                    drRow = dtDataTable.NewRow
                    drRow("ID") = objDataSet.Tables(0).Rows(intIndex).Item("ID")
                    drRow("Name") = objDataSet.Tables(0).Rows(intIndex).Item("Name")
                    dtDataTable.Rows.Add(drRow)
                Next

                RemoveHandler Me.ThirdPartyBasicData1.lstCountry.SelectedIndexChanged, AddressOf Me.ThirdPartyBasicData1.lstCountry_SelectedIndexChanged
                Me.ThirdPartyBasicData1.lstCountry.DataSource = dtDataTable
                Me.ThirdPartyBasicData1.lstCountry.DisplayMember = "Name"
                Me.ThirdPartyBasicData1.lstCountry.ValueMember = "ID"
                AddHandler Me.ThirdPartyBasicData1.lstCountry.SelectedIndexChanged, AddressOf Me.ThirdPartyBasicData1.lstCountry_SelectedIndexChanged

                objCities = New Cities.clsCities
                objCities.UdlFileName = gstrBackOfficeUDLName
                objCities.CountryIataCode = ""
                objDataSet = objCities.List

                RemoveHandler Me.ThirdPartyBasicData1.lstCity.SelectedIndexChanged, AddressOf Me.ThirdPartyBasicData1.lstCity_SelectedIndexChanged
                Me.ThirdPartyBasicData1.lstCity.DataSource = objDataSet.Tables(0)
                Me.ThirdPartyBasicData1.lstCity.DisplayMember = "Name"
                Me.ThirdPartyBasicData1.lstCity.ValueMember = "IATACode"
                Me.ThirdPartyBasicData1.lstCity.SelectedIndex = -1
                AddHandler Me.ThirdPartyBasicData1.lstCity.SelectedIndexChanged, AddressOf Me.ThirdPartyBasicData1.lstCity_SelectedIndexChanged

                Call gLoadComboBoxWithBasicTables("IdentificationDocuments", Me.ThirdPartyBasicData1.lstDocumentType)
                Call gLoadComboBoxWithBasicTables("TaxPayerType", Me.ThirdPartyBasicData1.lstTaxPayerType)

            Catch ex As Exception
                Dim exe As New IntegraExceptions.clsException
                exe.SaveException(ex.Message.ToString, ex.StackTrace.ToString, System.Reflection.MethodInfo.GetCurrentMethod.Name, "", ex.Source.ToString)
                MessageBox.Show(ex.Message, Me.Text)

            Finally
                objDataSet = Nothing
                objCountries = Nothing
                objCities = Nothing
            End Try

        End Sub

        Private Function AddParameter(ByVal Name As String, ByVal Value As Object, ByVal Type As DbType)
            Dim oParam As New SqlClient.SqlParameter(Name, Value)
            oParam.DbType = Type
            oParams.Add(oParam)
        End Function

#End Region

        Friend WithEvents ThirdPartyBasicData1 As BackOffice.Backoffice.UserControlThirdPartyBasicDataCustomer
        Friend WithEvents grbStock As Windows.Forms.GroupBox
        Friend WithEvents GroupBox2 As Windows.Forms.GroupBox
        Friend WithEvents chkVouchersInToReport As Windows.Forms.CheckBox
        Friend WithEvents chkReportsNationalTicketsToBSP As Windows.Forms.CheckBox
        Friend WithEvents chkReportsInternationalTicketsToBSP As Windows.Forms.CheckBox
        Friend WithEvents chkVoucherStock As Windows.Forms.CheckBox
        Friend WithEvents chkTicketStock As Windows.Forms.CheckBox
        Friend WithEvents txtAcronym As Windows.Forms.TextBox
        Friend WithEvents txtAmadeusIataCode As Windows.Forms.TextBox
        Friend WithEvents Label7 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label6 As IntegraMenuUserC.uscLabel
        Friend WithEvents ComboBoxTypeConMan As Windows.Forms.ComboBox
        Friend WithEvents TextBoxIDConMan As Windows.Forms.TextBox
        Friend WithEvents DateTimeFechaMan As Windows.Forms.DateTimePicker
        Friend WithEvents Label3 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label2 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label1 As IntegraMenuUserC.uscLabel

        Private Sub InitializeComponent()
            Me.grbStock = New System.Windows.Forms.GroupBox()
            Me.GroupBox2 = New System.Windows.Forms.GroupBox()
            Me.ComboBoxTypeConMan = New System.Windows.Forms.ComboBox()
            Me.TextBoxIDConMan = New System.Windows.Forms.TextBox()
            Me.DateTimeFechaMan = New System.Windows.Forms.DateTimePicker()
            Me.Label3 = New IntegraMenuUserC.uscLabel()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.chkVouchersInToReport = New System.Windows.Forms.CheckBox()
            Me.chkReportsNationalTicketsToBSP = New System.Windows.Forms.CheckBox()
            Me.chkReportsInternationalTicketsToBSP = New System.Windows.Forms.CheckBox()
            Me.chkVoucherStock = New System.Windows.Forms.CheckBox()
            Me.chkTicketStock = New System.Windows.Forms.CheckBox()
            Me.txtAcronym = New System.Windows.Forms.TextBox()
            Me.txtAmadeusIataCode = New System.Windows.Forms.TextBox()
            Me.Label7 = New IntegraMenuUserC.uscLabel()
            Me.Label6 = New IntegraMenuUserC.uscLabel()
            Me.ThirdPartyBasicData1 = New BackOffice.Backoffice.UserControlThirdPartyBasicDataCustomer()
            Me.grbStock.SuspendLayout()
            Me.GroupBox2.SuspendLayout()
            Me.SuspendLayout()
            '
            'grbStock
            '
            Me.grbStock.Controls.Add(Me.GroupBox2)
            Me.grbStock.Controls.Add(Me.chkVouchersInToReport)
            Me.grbStock.Controls.Add(Me.chkReportsNationalTicketsToBSP)
            Me.grbStock.Controls.Add(Me.chkReportsInternationalTicketsToBSP)
            Me.grbStock.Controls.Add(Me.chkVoucherStock)
            Me.grbStock.Controls.Add(Me.chkTicketStock)
            Me.grbStock.Controls.Add(Me.txtAcronym)
            Me.grbStock.Controls.Add(Me.txtAmadeusIataCode)
            Me.grbStock.Controls.Add(Me.Label7)
            Me.grbStock.Controls.Add(Me.Label6)
            Me.grbStock.Dock = System.Windows.Forms.DockStyle.Left
            Me.grbStock.FlatStyle = System.Windows.Forms.FlatStyle.Flat
            Me.grbStock.Location = New System.Drawing.Point(440, 75)
            Me.grbStock.Margin = New System.Windows.Forms.Padding(4)
            Me.grbStock.Name = "grbStock"
            Me.grbStock.Padding = New System.Windows.Forms.Padding(4)
            Me.grbStock.Size = New System.Drawing.Size(575, 706)
            Me.grbStock.TabIndex = 8
            Me.grbStock.TabStop = False
            Me.grbStock.Text = "Stock de Documentos"
            '
            'GroupBox2
            '
            Me.GroupBox2.Controls.Add(Me.ComboBoxTypeConMan)
            Me.GroupBox2.Controls.Add(Me.TextBoxIDConMan)
            Me.GroupBox2.Controls.Add(Me.DateTimeFechaMan)
            Me.GroupBox2.Controls.Add(Me.Label3)
            Me.GroupBox2.Controls.Add(Me.Label2)
            Me.GroupBox2.Controls.Add(Me.Label1)
            Me.GroupBox2.Location = New System.Drawing.Point(33, 366)
            Me.GroupBox2.Name = "GroupBox2"
            Me.GroupBox2.Size = New System.Drawing.Size(516, 143)
            Me.GroupBox2.TabIndex = 18
            Me.GroupBox2.TabStop = False
            Me.GroupBox2.Text = "Información Contrato de Mandato"
            '
            'ComboBoxTypeConMan
            '
            Me.ComboBoxTypeConMan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.ComboBoxTypeConMan.FormattingEnabled = True
            Me.ComboBoxTypeConMan.Location = New System.Drawing.Point(71, 72)
            Me.ComboBoxTypeConMan.Name = "ComboBoxTypeConMan"
            Me.ComboBoxTypeConMan.Size = New System.Drawing.Size(235, 25)
            Me.ComboBoxTypeConMan.TabIndex = 28
            '
            'TextBoxIDConMan
            '
            Me.TextBoxIDConMan.Location = New System.Drawing.Point(71, 43)
            Me.TextBoxIDConMan.Name = "TextBoxIDConMan"
            Me.TextBoxIDConMan.Size = New System.Drawing.Size(235, 23)
            Me.TextBoxIDConMan.TabIndex = 27
            '
            'DateTimeFechaMan
            '
            Me.DateTimeFechaMan.Enabled = False
            Me.DateTimeFechaMan.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.DateTimeFechaMan.Location = New System.Drawing.Point(71, 103)
            Me.DateTimeFechaMan.Name = "DateTimeFechaMan"
            Me.DateTimeFechaMan.Size = New System.Drawing.Size(155, 23)
            Me.DateTimeFechaMan.TabIndex = 29
            '
            'Label3
            '
            Me.Label3.AutoSize = True
            Me.Label3.Location = New System.Drawing.Point(13, 80)
            Me.Label3.Name = "Label3"
            Me.Label3.Size = New System.Drawing.Size(40, 17)
            Me.Label3.TabIndex = 2
            Me.Label3.Text = "Tipo:"
            '
            'Label2
            '
            Me.Label2.AutoSize = True
            Me.Label2.Location = New System.Drawing.Point(13, 48)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(25, 17)
            Me.Label2.TabIndex = 1
            Me.Label2.Text = "ID:"
            '
            'Label1
            '
            Me.Label1.AutoSize = True
            Me.Label1.Location = New System.Drawing.Point(13, 109)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(51, 17)
            Me.Label1.TabIndex = 0
            Me.Label1.Text = "Fecha:"
            '
            'chkVouchersInToReport
            '
            Me.chkVouchersInToReport.CheckAlign = System.Drawing.ContentAlignment.MiddleRight
            Me.chkVouchersInToReport.Location = New System.Drawing.Point(47, 246)
            Me.chkVouchersInToReport.Margin = New System.Windows.Forms.Padding(4)
            Me.chkVouchersInToReport.Name = "chkVouchersInToReport"
            Me.chkVouchersInToReport.Size = New System.Drawing.Size(293, 22)
            Me.chkVouchersInToReport.TabIndex = 24
            Me.chkVouchersInToReport.Text = "Incluye Vouchers en el Reporte"
            '
            'chkReportsNationalTicketsToBSP
            '
            Me.chkReportsNationalTicketsToBSP.CheckAlign = System.Drawing.ContentAlignment.MiddleRight
            Me.chkReportsNationalTicketsToBSP.Location = New System.Drawing.Point(47, 195)
            Me.chkReportsNationalTicketsToBSP.Margin = New System.Windows.Forms.Padding(4)
            Me.chkReportsNationalTicketsToBSP.Name = "chkReportsNationalTicketsToBSP"
            Me.chkReportsNationalTicketsToBSP.Size = New System.Drawing.Size(293, 22)
            Me.chkReportsNationalTicketsToBSP.TabIndex = 23
            Me.chkReportsNationalTicketsToBSP.Text = "Reporta ventas Nacionales al BSP"
            '
            'chkReportsInternationalTicketsToBSP
            '
            Me.chkReportsInternationalTicketsToBSP.CheckAlign = System.Drawing.ContentAlignment.MiddleRight
            Me.chkReportsInternationalTicketsToBSP.Location = New System.Drawing.Point(47, 143)
            Me.chkReportsInternationalTicketsToBSP.Margin = New System.Windows.Forms.Padding(4)
            Me.chkReportsInternationalTicketsToBSP.Name = "chkReportsInternationalTicketsToBSP"
            Me.chkReportsInternationalTicketsToBSP.Size = New System.Drawing.Size(293, 22)
            Me.chkReportsInternationalTicketsToBSP.TabIndex = 22
            Me.chkReportsInternationalTicketsToBSP.Text = "Reporta ventas Internacionales al BSP"
            '
            'chkVoucherStock
            '
            Me.chkVoucherStock.CheckAlign = System.Drawing.ContentAlignment.MiddleRight
            Me.chkVoucherStock.Location = New System.Drawing.Point(47, 95)
            Me.chkVoucherStock.Margin = New System.Windows.Forms.Padding(4)
            Me.chkVoucherStock.Name = "chkVoucherStock"
            Me.chkVoucherStock.Size = New System.Drawing.Size(293, 22)
            Me.chkVoucherStock.TabIndex = 21
            Me.chkVoucherStock.Text = "Controla Stock de Voucher"
            '
            'chkTicketStock
            '
            Me.chkTicketStock.CheckAlign = System.Drawing.ContentAlignment.MiddleRight
            Me.chkTicketStock.Location = New System.Drawing.Point(47, 51)
            Me.chkTicketStock.Margin = New System.Windows.Forms.Padding(4)
            Me.chkTicketStock.Name = "chkTicketStock"
            Me.chkTicketStock.Size = New System.Drawing.Size(293, 22)
            Me.chkTicketStock.TabIndex = 20
            Me.chkTicketStock.Text = "Controla Stock de Tiquetes"
            '
            'txtAcronym
            '
            Me.txtAcronym.Location = New System.Drawing.Point(319, 333)
            Me.txtAcronym.Margin = New System.Windows.Forms.Padding(4)
            Me.txtAcronym.MaxLength = 3
            Me.txtAcronym.Name = "txtAcronym"
            Me.txtAcronym.Size = New System.Drawing.Size(52, 23)
            Me.txtAcronym.TabIndex = 26
            '
            'txtAmadeusIataCode
            '
            Me.txtAmadeusIataCode.Location = New System.Drawing.Point(319, 289)
            Me.txtAmadeusIataCode.Margin = New System.Windows.Forms.Padding(4)
            Me.txtAmadeusIataCode.Name = "txtAmadeusIataCode"
            Me.txtAmadeusIataCode.Size = New System.Drawing.Size(105, 23)
            Me.txtAmadeusIataCode.TabIndex = 25
            '
            'Label7
            '
            Me.Label7.AutoSize = True
            Me.Label7.Location = New System.Drawing.Point(47, 343)
            Me.Label7.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label7.Name = "Label7"
            Me.Label7.Size = New System.Drawing.Size(39, 17)
            Me.Label7.TabIndex = 12
            Me.Label7.Text = "Sigla"
            '
            'Label6
            '
            Me.Label6.AutoSize = True
            Me.Label6.Location = New System.Drawing.Point(47, 298)
            Me.Label6.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label6.Name = "Label6"
            Me.Label6.Size = New System.Drawing.Size(142, 17)
            Me.Label6.TabIndex = 11
            Me.Label6.Text = "Código de Proveedor"
            '
            'ThirdPartyBasicData1
            '
            Me.ThirdPartyBasicData1.AutoSize = True
            Me.ThirdPartyBasicData1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
            Me.ThirdPartyBasicData1.Dock = System.Windows.Forms.DockStyle.Left
            Me.ThirdPartyBasicData1.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.ThirdPartyBasicData1.IsCustomer1 = False
            Me.ThirdPartyBasicData1.IsSupplier1 = True
            Me.ThirdPartyBasicData1.Location = New System.Drawing.Point(0, 75)
            Me.ThirdPartyBasicData1.Margin = New System.Windows.Forms.Padding(4)
            Me.ThirdPartyBasicData1.Name = "ThirdPartyBasicData1"
            Me.ThirdPartyBasicData1.Size = New System.Drawing.Size(440, 706)
            Me.ThirdPartyBasicData1.SupplierHidden1 = False
            Me.ThirdPartyBasicData1.TabIndex = 7
            '
            'SupplierSub
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 17.0!)
            Me.ClientSize = New System.Drawing.Size(1163, 781)
            Me.Controls.Add(Me.grbStock)
            Me.Controls.Add(Me.ThirdPartyBasicData1)
            Me.Margin = New System.Windows.Forms.Padding(4)
            Me.Name = "SupplierSub"
            Me.ShowIcon = False
            Me.TopMost = True
            Me.Controls.SetChildIndex(Me.ThirdPartyBasicData1, 0)
            Me.Controls.SetChildIndex(Me.grbStock, 0)
            Me.grbStock.ResumeLayout(False)
            Me.grbStock.PerformLayout()
            Me.GroupBox2.ResumeLayout(False)
            Me.GroupBox2.PerformLayout()
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

        Private Sub ThirdPartyBasicData1_Load(sender As Object, e As EventArgs) Handles ThirdPartyBasicData1.Load

        End Sub
    End Class

End Namespace


