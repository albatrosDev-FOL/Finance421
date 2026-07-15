Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports BackOffice
Imports ThirdParties
Imports AmadeusApi
Imports System.Configuration
Imports System.Drawing

Namespace Administration

    Public Class CustomerSub
        Inherits IntegraMenuUserC.ContainerUF

#Region "Variable"

        Private intCustomer As Integer
        Private strNit As String
        Private mdsTravelAgencyBranches As DataSet


        Private intCustomerTypeID As Integer
        Private stablishment As StablismentCommercial
        Private tributary_info As TributaryInfo
        Private camera_info As CameraInfo
        Private thirdpartyid As Integer
        Private mdsCustomerData As DataSet
        Private editCustomer As Customer.clsCustomer

        Private mintCustomerID As Integer
        Private mintSalesManID As Integer
        Private mintAgentID As Integer
        Private mintRowCount As Integer
        Private mintThirdPartyID As Integer
        Private blnEdit As Boolean
        Private suser As String
        Private Edita As Boolean = True
        Private intTercero As Integer

        Const EditarCliente = 261
        Const CambiaFechaCreacionCliente = 294
        Public Event Desechar(ByVal TagID As Integer)
        Private ZipCode As String
        Private mCurrentAddress As String
        Private mCurrentCity As String
        Private Estado As Integer
        Private EditC As Integer = 0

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

        Private Sub CustomerSub_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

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


            Me.Tittle = "SubClientes"
            Me.InitializeComponent()
            ThirdPartyBasicData1.txtCodigoSubCliente.Visible = True
            ThirdPartyBasicData1.lblSubCliente.Visible = True
            ThirdPartyBasicData1.txtCodigoSubCliente.Enabled = True

            'ThirdPartyBasicData1.txtPOBox.Visible = True
            'ThirdPartyBasicData1.lblPOBox.Visible = True
            'ThirdPartyBasicData1.txtPOBox.Enabled = True

            ThirdPartyBasicData1.txtPOBox.Location = New Point(ThirdPartyBasicData1.TextBoxContact.Location.X, 480)
            ThirdPartyBasicData1.lblPOBox.Location = New Point(ThirdPartyBasicData1.UscLabelTypeReg.Location.X, 480)

            ThirdPartyBasicData1.TextBoxEmailAlt.Visible = True
            ThirdPartyBasicData1.LblMailAlt.Visible = True
            ThirdPartyBasicData1.TextBoxEmailAlt.Enabled = True
            ThirdPartyBasicData1.LblMailAlt.Enabled = True

            ThirdPartyBasicData1.ComboBoxElectronicBill.Visible = True
            ThirdPartyBasicData1.LabelFE.Visible = True
            ThirdPartyBasicData1.ComboBoxElectronicBill.Enabled = True
            ThirdPartyBasicData1.LabelFE.Enabled = True

            ThirdPartyBasicData1.txtCodeDANE.Enabled = True
            ThirdPartyBasicData1.lblCodeDANE.Enabled = True
            ThirdPartyBasicData1.lsNaturaleza.Enabled = False

            'ThirdPartyBasicData1.lstDocumentType

            EditItem()

            If ThirdPartyBasicData1.lsNaturaleza.SelectedItem = "Natural" Then
            Else
                ThirdPartyBasicData1.LabelLastName.Text = "Nombre Comercial"
            End If

            me.StartPosition=FormStartPosition.CenterParent
        End Sub

        Private Sub cboCustomerType_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboCustomerType.SelectedIndexChanged
            Try
                If (Not IsNothing(Me.cboCustomerType.SelectedValue)) Then


                    intCustomerTypeID = CInt(Me.cboCustomerType.SelectedValue)

                    If intCustomerTypeID = 3 Then
                        'If Me.cboCustomerType.SelectedIndex = 0 Then
                        Me.grdCompanies.Enabled = True
                        If Me.chkEmployeeID.Checked = True And mintCustomerID > 0 Then
                            'Me.btnIdEmpleados.Enabled = True
                        End If

                        If Me.chkHCenterCost.Checked = True And mintCustomerID > 0 Then
                            ' Me.btnCC.Enabled = True
                        End If

                        If Me.chkReasonCode.Checked = True And mintCustomerID > 0 Then
                            ' Me.btnRazonViaje.Enabled = True
                        End If
                    Else
                        Me.grdCompanies.Enabled = False
                        ' Me.btnCC.Enabled = False
                        ' Me.btnIdEmpleados.Enabled = False
                        ' Me.btnRazonViaje.Enabled = False
                    End If

                    If intCustomerTypeID = 3 And txtCreditQuota.Text = 0 Then
                        'Me.btnCredito.Enabled = False
                    Else
                        'Me.btnCredito.Enabled = True
                    End If
                End If


            Catch ex As Exception

            End Try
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

        Private Sub btnCC_Click(sender As Object, e As EventArgs)

            Dim objCustomerCC As New frmCustomerCenterCost
         
            Dim corner As New Drawing.Point(0, 0)

            objCustomerCC.CustomerId = Me.mintCustomerID
            objCustomerCC.CustomerName = Me.ThirdPartyBasicData1.txtFirstName.Text + Space(2) + Me.ThirdPartyBasicData1.txtLastName.Text
            ' objCustomerCC.MdiParent = Me.MdiParent
            objCustomerCC.StartPosition = FormStartPosition.CenterParent
            objCustomerCC.ShowDialog()

        End Sub

        Private Sub btnRazonViaje_Click(sender As Object, e As EventArgs)

            Dim objTravelReason As New frmCustomerReasonCode
         

            objTravelReason.CustomerId = Me.mintCustomerID
            objTravelReason.CustomerName = Me.ThirdPartyBasicData1.txtFirstName.Text + Space(2) + Me.ThirdPartyBasicData1.txtLastName.Text
            '  objTravelReason.MdiParent = Me.MdiParent
            objTravelReason.StartPosition = FormStartPosition.CenterParent
            objTravelReason.ShowDialog()

        End Sub

        Private Sub btnCredito_Click(sender As Object, e As EventArgs)

            Dim objCustomerCard As New frmCustomerCards
          

            objCustomerCard.CustomerId = mintCustomerID
            objCustomerCard.CustomerName = Me.ThirdPartyBasicData1.txtFirstName.Text + Space(2) + Me.ThirdPartyBasicData1.txtLastName.Text
            ' objCustomerCard.MdiParent = Me.MdiParent
            objCustomerCard.StartPosition = FormStartPosition.CenterParent
            objCustomerCard.ShowDialog()

            objCustomerCard = Nothing

        End Sub

        Private Sub btnIdEmpleados_Click(sender As Object, e As EventArgs)

            Dim objCustomerEmployeeID As New frmCustomerEmployeeID
          

            objCustomerEmployeeID.CustomerId = mintCustomerID
            objCustomerEmployeeID.CustomerName = Me.ThirdPartyBasicData1.txtFirstName.Text + Space(2) + Me.ThirdPartyBasicData1.txtLastName.Text
            objCustomerEmployeeID.StartPosition = FormStartPosition.CenterParent
            objCustomerEmployeeID.ShowDialog()

            objCustomerEmployeeID = Nothing

        End Sub

#End Region

#Region "Methods"

        Private Sub SaveItem()

            Dim obj As New Customer.SubCustomer, digitVer As Integer, elect As Integer, sale As Boolean,
                vige1 As Integer = 0, vige2 As Integer = 0, vige3 As Integer = 0, cq As Integer = 0, expi As Integer = 0

            If Not (Me.ThirdPartyBasicData1.TextBoxDV.Text = "") Then
                digitVer = Integer.Parse(ThirdPartyBasicData1.TextBoxDV.Text)
            End If

            If Not (ThirdPartyBasicData1.ComboBoxElectronicBill.SelectedValue.ToString = "") Then
                elect = Integer.Parse(ThirdPartyBasicData1.ComboBoxElectronicBill.SelectedValue.ToString)
            End If

            If Not (txtFirstVigency.Text = "") Then
                vige1 = CInt(Me.txtFirstVigency.Text)
            End If

            If Not (txtSecondVigency.Text = "") Then
                vige2 = CInt(Me.txtSecondVigency.Text)
            End If

            If Not (txtThirdVigency.Text = "") Then
                vige3 = CInt(Me.txtThirdVigency.Text)
            End If

            If Not (txtCreditQuota.Text = "") Then
                cq = CInt(Me.txtCreditQuota.Text)
            End If

            If Not (txtCreditQuota.Text = "") Then
                expi = CInt(Me.txtCreditQuota.Text)
            End If


            If mValidate() = True Then


                If (ConfigurationManager.AppSettings.AllKeys.Contains("alkosto")) Then
                    If ConfigurationManager.AppSettings("alkosto").ToString().Equals("1") Then
                        ValidateZipCode()
                    Else
                        Dim ZipCodeMun As String = ""
                        Dim BasicT As New BasicTables.clsBasicTable()
                        BasicT.UdlFileName = "BackOffice.udl"
                        Dim dsdatos As New DataSet()
                        dsdatos = BasicT.GetDaneCode(Me.ThirdPartyBasicData1.lstCity.Text.ToString())
                        If (Not IsNothing(dsdatos)) Then
                            If (dsdatos.Tables.Count > 0) Then

                                If (dsdatos.Tables(0).Rows.Count > 0) Then
                                    ZipCode = dsdatos.Tables(0).Rows(0)("ZipCode").ToString()
                                End If
                            End If
                        End If
                    End If
                End If

                Try
                    With obj
                        .UdlFileName = gstrBackOfficeUDLName
                        .SaveCustomer(intTercero, ThirdPartyBasicData1.txtFirstName.Text, ThirdPartyBasicData1.txtLastName.Text,
                            ThirdPartyBasicData1.lstDocumentType.SelectedValue, ThirdPartyBasicData1.txtDocumentNumber.Text + ThirdPartyBasicData1.txtCodigoSubCliente.Text,
                            ThirdPartyBasicData1.txtCodigoSubCliente.Text, ThirdPartyBasicData1.lstCity.SelectedValue, ThirdPartyBasicData1.txtPhone.Text,
                            ThirdPartyBasicData1.txtFax.Text, ThirdPartyBasicData1.txtAddress.Text, ThirdPartyBasicData1.txtMobile.Text,
                            ThirdPartyBasicData1.txtEmail.Text, CType(IIf(String.IsNullOrEmpty(ZipCode), Me.ThirdPartyBasicData1.txtPOBox.Text, ZipCode), String), ThirdPartyBasicData1.lstTaxPayerType.SelectedValue,
                            ThirdPartyBasicData1.txtCodeDANE.Text, ThirdPartyBasicData1.lstCountry.SelectedValue, ThirdPartyBasicData1.txtActividad.Tag,
                            ThirdPartyBasicData1.lsNaturaleza.SelectedItem, digitVer, ThirdPartyBasicData1.TextBoxEmailAlt.Text,
                            elect,   'Integer.Parse(Me.ThirdPartyBasicData1.ComboBoxElectronicBill.SelectedValue.ToString),
                            0, 0, 0, chkReasonCode.Checked, chkHCenterCost.Checked, chkEmployeeID.Checked, chkOrderonwatch.Checked,
                            mintSalesManID, mintAgentID,
                            vige1, 'CInt(Me.txtFirstVigency.Text),
                            vige2, 'CInt(Me.txtSecondVigency.Text),
                            vige3, 'CInt(Me.txtThirdVigency.Text),
                            cboListEconomicActivities.SelectedValue,
                            cq, 'CDec(Me.txtCreditQuota.Text),
                            cboConditionOfSale.SelectedItem, txtNit.Text, cboCustomerType.SelectedValue,
                            expi, 'CType(Me.TxtExpirationDays.Text, Integer),
                            cboListZones.SelectedValue, chkEnabled.Checked, chkTransactionFee.Checked, cboCustomerGroup.SelectedValue,
                            chkAddressOfCostCenter.Checked, VerCreditCup.Checked, dtpDatecustomer.Value, cboTipDocument.SelectedValue, gstrUsuario)
                    End With
                    sale = True

                Catch ex As Exception
                    MessageBox.Show(ex.Message, Me.Text)
                Finally
                    obj = Nothing
                End Try
            End If

            If sale Then
                MessageBox.Show("El subcliente se guardó correctamente", "Administración", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Me.Dispose()
            End If

        End Sub

        Private Sub EditItem()

            Dim objCustomer As Customer.clsCustomer
            Dim intIndex As Integer
            Dim intIndex1 As Integer

            EditC = 1
            mintCustomerID = intCustomer
            mintThirdPartyID = intTercero

            Try
                Call mLoadBasciTable()

                'Call mListTravelAgencyBranches()

                'Adicion para llenar el combo de tipo de Clientes
                RemoveHandler Me.cboCustomerType.SelectedIndexChanged, AddressOf Me.cboCustomerType_SelectedIndexChanged
                Call gLoadComboBoxWithBasicTables("CustomerType", cboCustomerType)
                AddHandler Me.cboCustomerType.SelectedIndexChanged, AddressOf Me.cboCustomerType_SelectedIndexChanged

                'Adicion para llenar el combo de Grupos de Clientes
                Call gLoadComboBoxWithBasicTables("CustomerGroup", cboCustomerGroup)

                objCustomer = New Customer.clsCustomer
                objCustomer.UdlFileName = gstrBackOfficeUDLName
                objCustomer.ID = mintCustomerID

                objCustomer.ThirdParty.DocumentNumber = strNit

                objCustomer.ThirdParty.TravelAgencyBranchID = gintTravelAgencyBranchID

                objCustomer.Load()
                editCustomer = objCustomer

                mdsCustomerData = objCustomer.CustomerData

                mCurrentAddress = objCustomer.ThirdParty.Address
                mCurrentCity = objCustomer.ThirdParty.CityIataCode

                Me.cboTipDocument.SelectedIndex = objCustomer.DocumentToGenerate

                Me.ThirdPartyBasicData1.txtFirstName.Text = objCustomer.ThirdParty.FirstName
                Me.ThirdPartyBasicData1.txtLastName.Text = objCustomer.ThirdParty.LastName
                Me.ThirdPartyBasicData1.txtMobile.Text = objCustomer.ThirdParty.MobilePhoneNumber
                Me.ThirdPartyBasicData1.txtPhone.Text = objCustomer.ThirdParty.PhoneNumber
                Me.ThirdPartyBasicData1.txtPOBox.Text = objCustomer.ThirdParty.POBox
                Me.ThirdPartyBasicData1.txtFax.Text = objCustomer.ThirdParty.FaxNumber
                Me.ThirdPartyBasicData1.txtEmail.Text = objCustomer.ThirdParty.Email
                Me.ThirdPartyBasicData1.txtDocumentNumber.Text = objCustomer.ThirdParty.DocumentNumber
                Me.ThirdPartyBasicData1.txtDocumentNumber.Enabled = False
                Me.ThirdPartyBasicData1.txtAddress.Text = objCustomer.ThirdParty.Address
                Me.ThirdPartyBasicData1.ComboBoxTypeReg.SelectedValue = objCustomer.TypeRegId
                Me.ThirdPartyBasicData1.txtActividad.Text = objCustomer.sActividad
                Me.ThirdPartyBasicData1.txtActividad.Tag = objCustomer.Actividad
                RemoveHandler Me.ThirdPartyBasicData1.lsNaturaleza.SelectedIndexChanged, AddressOf Me.ThirdPartyBasicData1.lsNaturaleza_SelectedIndexChanged
                Me.ThirdPartyBasicData1.lsNaturaleza.SelectedItem = objCustomer.Naturaleza
                AddHandler Me.ThirdPartyBasicData1.lsNaturaleza.SelectedIndexChanged, AddressOf Me.ThirdPartyBasicData1.lsNaturaleza_SelectedIndexChanged
                'facturacion electronica
                Me.ThirdPartyBasicData1.TextBoxEmailAlt.Text = objCustomer.ThirdParty.MstrEmailAlternative1
                Me.ThirdPartyBasicData1.ComboBoxElectronicBill.SelectedValue = IIf(objCustomer.ThirdParty.MstrElectronicBill1 = 0, 1, objCustomer.ThirdParty.MstrElectronicBill1)
                ' Me.ThirdPartyBasicData1.lsNaturaleza.SelectedValue = objCustomer.Naturaleza
                Me.ThirdPartyBasicData1.TextBoxContact.Text = objCustomer.ContactName

                RemoveHandler Me.ThirdPartyBasicData1.lstCountry.SelectedIndexChanged, AddressOf Me.ThirdPartyBasicData1.lstCountry_SelectedIndexChanged
                Me.ThirdPartyBasicData1.lstCountry.SelectedValue = objCustomer.ThirdParty.CountryID
                AddHandler Me.ThirdPartyBasicData1.lstCountry.SelectedIndexChanged, AddressOf Me.ThirdPartyBasicData1.lstCountry_SelectedIndexChanged

                Call mLoadCityByCountry()

                RemoveHandler Me.ThirdPartyBasicData1.lstCity.SelectedIndexChanged, AddressOf Me.ThirdPartyBasicData1.lstCity_SelectedIndexChanged
                Me.ThirdPartyBasicData1.lstCity.SelectedValue = objCustomer.ThirdParty.CityIataCode
                AddHandler Me.ThirdPartyBasicData1.lstCity.SelectedIndexChanged, AddressOf Me.ThirdPartyBasicData1.lstCity_SelectedIndexChanged

                RemoveHandler Me.ThirdPartyBasicData1.lstDocumentType.SelectedIndexChanged, AddressOf Me.ThirdPartyBasicData1.lstDocumentType_SelectedIndexChanged
                Me.ThirdPartyBasicData1.lstDocumentType.SelectedValue = objCustomer.ThirdParty.DocumentTypeID
                Me.ThirdPartyBasicData1.lstDocumentType.Enabled = False
                AddHandler Me.ThirdPartyBasicData1.lstDocumentType.SelectedIndexChanged, AddressOf Me.ThirdPartyBasicData1.lstDocumentType_SelectedIndexChanged
                Me.ThirdPartyBasicData1.TextBoxDV.Text = IIf(objCustomer.ThirdParty.MstrDigitVerification1.Equals(-1) Or (objCustomer.ThirdParty.DocumentTypeID <> 4), "", objCustomer.ThirdParty.MstrDigitVerification1)
                Me.ThirdPartyBasicData1.lstTaxPayerType.SelectedValue = objCustomer.ThirdParty.TaxPayerTypeID
                Me.ThirdPartyBasicData1.txtCodeDANE.Text = objCustomer.ThirdParty.CodeDANE

                Me.cboListEconomicActivities.SelectedValue = objCustomer.EconomicActivitiID
                Me.txtFirstVigency.Text = objCustomer.FirstVigency
                Me.txtSecondVigency.Text = objCustomer.SecondVigency
                Me.txtThirdVigency.Text = objCustomer.ThirdVigency
                Me.txtCreditQuota.Text = Format(CDec(objCustomer.CreditQuota), "###,###,###,###.00")
                'Me.txtConditionOfSale.Text = objCustomer.ConditionOfSale
                Me.cboConditionOfSale.SelectedItem = objCustomer.ConditionOfSale
                mintSalesManID = objCustomer.SalesManID
                mintAgentID = objCustomer.AgentID
                Me.txtSalesMan.Text = objCustomer.SalesManName
                Me.txtAgent.Text = objCustomer.AgentName
                Me.chkHCenterCost.Checked = objCustomer.HCostCenter
                If Me.chkHCenterCost.Checked = True Then
                    'Me.btnCC.Enabled = True
                End If

                ' Me.btnCredito.Enabled = True

                Me.chkEmployeeID.Checked = objCustomer.HEmployees
                If Me.chkEmployeeID.Checked = True Then
                    'Me.btnIdEmpleados.Enabled = True
                End If

                Me.VerCreditCup.Checked = objCustomer.ValidateCReditCup

                Me.chkReasonCode.Checked = objCustomer.HReasonCode
                If Me.chkReasonCode.Checked = True Then
                    'Me.btnRazonViaje.Enabled = True
                End If
                Me.chkOrderonwatch.Checked = objCustomer.HOrderonwatch
                Me.cboCustomerType.SelectedValue = objCustomer.CustomerTypeID
                Me.txtNit.Text = objCustomer.NIT
                Me.TxtExpirationDays.Text = objCustomer.ExpirationDays

                'Me.btnCredito.Enabled = True
                'Adición SR 14032005
                Me.cboListZones.SelectedValue = objCustomer.ZoneID
                Me.chkEnabled.Checked = objCustomer.Enabled
                'SR 14032005

                'Adición 24022006
                Me.cboCustomerGroup.SelectedValue = objCustomer.CustomerGroupID
                Me.chkAddressOfCostCenter.Checked = objCustomer.AddressOfCostCenter
                Me.chkTransactionFee.Checked = objCustomer.TransactionFee
                'Fin Adición 24022006

                If intCustomerTypeID = 3 And txtCreditQuota.Text = 0 Then
                    'Me.btnCredito.Enabled = False
                Else
                    ' Me.btnCredito.Enabled = True
                End If

                If IsDBNull(objCustomer.FechaCreacion) Then
                    Me.dtpDatecustomer.Value = Now
                Else
                    Me.dtpDatecustomer.Value = objCustomer.FechaCreacion
                End If

                Me.dtpDatecustomer.Enabled = True

                Dim oo As Object
                Dim ii As System.EventArgs
                cboCustomerType_SelectedIndexChanged(oo, ii)

            Catch ex As Exception
                Dim exe As New IntegraExceptions.clsException
                exe.SaveException(ex.Message.ToString, ex.StackTrace.ToString, System.Reflection.MethodInfo.GetCurrentMethod.Name, "", ex.Source.ToString)
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objCustomer = Nothing
            End Try
        End Sub

        Private Sub NewItem()

            Call mLoadBasciTable()

            RemoveHandler Me.cboCustomerType.SelectedIndexChanged, AddressOf Me.cboCustomerType_SelectedIndexChanged
            'Adicion para llenar el combo de tipo de Clientes
            Call gLoadComboBoxWithBasicTables("CustomerType", cboCustomerType)

            cboCustomerType.SelectedIndex = -1
            AddHandler Me.cboCustomerType.SelectedIndexChanged, AddressOf Me.cboCustomerType_SelectedIndexChanged
            'Adicion para llenar el combo de Grupos de Clientes
            Call gLoadComboBoxWithBasicTables("CustomerGroup", cboCustomerGroup)

            mintCustomerID = 0
            mintThirdPartyID = 0

            Me.ThirdPartyBasicData1.txtFirstName.Text = ""
            Me.ThirdPartyBasicData1.txtLastName.Text = ""
            Me.ThirdPartyBasicData1.txtMobile.Text = ""
            Me.ThirdPartyBasicData1.txtPhone.Text = ""
            Me.ThirdPartyBasicData1.txtPOBox.Text = ""
            Me.ThirdPartyBasicData1.txtFax.Text = ""
            Me.ThirdPartyBasicData1.txtEmail.Text = ""
            Me.ThirdPartyBasicData1.txtDocumentNumber.Text = ""
            Me.ThirdPartyBasicData1.txtDocumentNumber.Enabled = True
            Me.ThirdPartyBasicData1.txtAddress.Text = ""
            Me.ThirdPartyBasicData1.lstCountry.SelectedValue = 0
            'Me.ThirdPartyBasicData1.lstCity.SelectedValue = 0
            'Me.ThirdPartyBasicData1.lstCity.SelectedIndex = 0
            RemoveHandler Me.ThirdPartyBasicData1.lstDocumentType.SelectedIndexChanged, AddressOf Me.ThirdPartyBasicData1.lstDocumentType_SelectedIndexChanged
            Me.ThirdPartyBasicData1.lstDocumentType.SelectedIndex = 0
            AddHandler Me.ThirdPartyBasicData1.lstDocumentType.SelectedIndexChanged, AddressOf Me.ThirdPartyBasicData1.lstDocumentType_SelectedIndexChanged
            Me.ThirdPartyBasicData1.lstDocumentType.Enabled = True
            Me.ThirdPartyBasicData1.lstTaxPayerType.SelectedIndex = 0
            Me.ThirdPartyBasicData1.txtCodeDANE.Text = ""
            Me.ThirdPartyBasicData1.TextBoxEmailAlt.Text = ""
            Me.ThirdPartyBasicData1.TextBoxDV.Text = ""
            stablishment = Nothing
            tributary_info = Nothing
            camera_info = Nothing
            mdsCustomerData = Nothing
            Me.ThirdPartyBasicData1.txtActividad.Text = ""
            RemoveHandler Me.ThirdPartyBasicData1.lsNaturaleza.SelectedIndexChanged, AddressOf Me.ThirdPartyBasicData1.lsNaturaleza_SelectedIndexChanged
            Me.ThirdPartyBasicData1.lsNaturaleza.SelectedIndex = 0
            AddHandler Me.ThirdPartyBasicData1.lsNaturaleza.SelectedIndexChanged, AddressOf Me.ThirdPartyBasicData1.lsNaturaleza_SelectedIndexChanged
            'Me.cboListEconomicActivities.SelectedIndex = 1

            Me.txtCreditQuota.Text = 0
            Me.txtFirstVigency.Text = ""
            Me.txtSecondVigency.Text = ""
            Me.txtThirdVigency.Text = ""
            Me.txtCreditQuota.Text = 0
            'Me.txtConditionOfSale.Text = ""
            Me.cboConditionOfSale.SelectedIndex = 0
            Me.TxtExpirationDays.Text = 0
            Me.chkHCenterCost.Checked = False
            Me.chkEmployeeID.Checked = False
            Me.chkReasonCode.Checked = False
            Me.chkOrderonwatch.Checked = False
            'Me.lstCustomerTravelAgencyBranches.Items.Clear()
            ' Me.cboCustomerType.SelectedIndex = 0
            Me.dtpDatecustomer.Enabled = True
            Me.dtpDatecustomer.Value = Now
            Me.chkEnabled.Checked = True 'SR 14032005
            Me.chkTransactionFee.Checked = False ' SR 26102005
            Me.chkAddressOfCostCenter.Checked = False ' Adición 24022006
            Me.txtAgent.Text = ""
            Me.txtSalesMan.Text = ""

        End Sub

        Private Sub mLoadBasciTable()

            Dim objCountries As Countries.clsCountries
            Dim objDataSet As DataSet
            Dim objCities As Cities.clsCities
            'Dim objDataSet2 As DataSet

            Try

                ThirdPartyBasicData1.LoadTypeReg()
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

                RemoveHandler Me.ThirdPartyBasicData1.lstDocumentType.SelectedIndexChanged, AddressOf Me.ThirdPartyBasicData1.lstDocumentType_SelectedIndexChanged
                Call gLoadComboBoxWithBasicTables("IdentificationDocuments", Me.ThirdPartyBasicData1.lstDocumentType)
                AddHandler Me.ThirdPartyBasicData1.lstDocumentType.SelectedIndexChanged, AddressOf Me.ThirdPartyBasicData1.lstDocumentType_SelectedIndexChanged
                Call gLoadComboBoxWithBasicTables("FE_ElectronicBilling", Me.ThirdPartyBasicData1.ComboBoxElectronicBill)
                Call gLoadComboBoxWithBasicTables("TaxPayerType", Me.ThirdPartyBasicData1.lstTaxPayerType)
                Call gLoadComboBoxWithBasicTables("EconomicActivities", Me.cboListEconomicActivities)
                Call gLoadComboBoxWithBasicTables("Zones", Me.cboListZones) 'SR 14032005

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

        Private Sub CreateDataset()
            'Dim dtDataTable As DataTable
            'Dim dcDataColumn As DataColumn

            'mdsTravelAgencyBranches = New DataSet

            'dtDataTable = New DataTable("TravelAgencyBranches")

            'dcDataColumn = New DataColumn("CustomerID", System.Type.GetType("System.Int32"))
            'dcDataColumn.ReadOnly = False
            'dtDataTable.Columns.Add(dcDataColumn)

            'dcDataColumn = New DataColumn("TravelAgencyBranchID", System.Type.GetType("System.Int32"))
            'dcDataColumn.ReadOnly = False
            'dtDataTable.Columns.Add(dcDataColumn)

            'dcDataColumn = New DataColumn("Name", System.Type.GetType("System.String"))
            'dcDataColumn.ReadOnly = False
            'dtDataTable.Columns.Add(dcDataColumn)

            'mdsTravelAgencyBranches.Tables.Add(dtDataTable)
            'dtDataTable = Nothing
            'dcDataColumn = Nothing
        End Sub

        Private Function mValidate() As Boolean
            mValidate = True
            Dim api As clsAmadeusApi = New clsAmadeusApi


            If api.ExistTag("alkosto", "1") Then
                If (Me.ThirdPartyBasicData1.lsNaturaleza.SelectedItem.ToString().Equals("Jurídica") And ThirdPartyBasicData1.TextBoxContact.Text.Trim(" ").Length = 0) Then
                    MessageBox.Show("Es obligatorio campo de contacto para persona juridica. ", "Persona Jurídica", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    mValidate = False
                    Exit Function
                ElseIf ((Me.ThirdPartyBasicData1.lsNaturaleza.SelectedItem.ToString().Equals("Jurídica") And (ThirdPartyBasicData1.TextBoxContact.Text.ToUpper().Equals(ThirdPartyBasicData1.txtFirstName.Text.ToUpper()) Or ThirdPartyBasicData1.TextBoxContact.Text.ToUpper().Equals(ThirdPartyBasicData1.txtLastName.Text.ToUpper()) Or ThirdPartyBasicData1.TextBoxContact.Text.ToUpper().Equals(ThirdPartyBasicData1.txtFirstName.Text.ToUpper() & " " & ThirdPartyBasicData1.txtLastName.Text.ToUpper())))) Then
                    MessageBox.Show("No se puede ingresar los mismos datos de nombre comercial y/o razón social. ", "Persona Jurídica", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    mValidate = False
                    Exit Function
                End If
            End If



            If ((EditC = 0 And ThirdPartyBasicData1.lstDocumentType.SelectedValue.ToString().Equals("4") AndAlso IsNothing(tributary_info)) OrElse (ThirdPartyBasicData1.lstDocumentType.SelectedValue.ToString().Equals("4") AndAlso Not IsNothing(tributary_info) AndAlso String.IsNullOrEmpty(tributary_info.Responsabilities) AndAlso String.IsNullOrEmpty(tributary_info.Obligations1))) Then
                MessageBox.Show("Es obligatorio configurar responsabilidades y obligaciones para tipo documento NIT. ", "Persona Jurídica", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                mValidate = False
                Exit Function
            End If

            If (Not IsNothing(Me.ThirdPartyBasicData1.lsNaturaleza.SelectedItem) AndAlso Not IsNothing(Me.ThirdPartyBasicData1.lstDocumentType.SelectedValue) AndAlso Me.ThirdPartyBasicData1.lsNaturaleza.SelectedItem.ToString().Equals("Jurídica") AndAlso Not ThirdPartyBasicData1.lstDocumentType.SelectedValue.ToString().Equals("4")) Then
                MessageBox.Show("Para persona con naturaleza jurídica solo se permite Nit como tipo de documento. ", "Persona Jurídica", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                mValidate = False
                Exit Function
            End If

            If Len(Me.ThirdPartyBasicData1.txtCodigoSubCliente.Text) = 0 Then
                MessageBox.Show("Falta digitar código de subcliente", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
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

            '''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''

            If (Trim(ThirdPartyBasicData1.txtFirstName.Text) = "") Then
                MessageBox.Show("Debe ingresar " + ThirdPartyBasicData1.lblName.Text, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If
            If (ThirdPartyBasicData1.txtLastName.Visible = True AndAlso Trim(ThirdPartyBasicData1.txtLastName.Text) = "") Then
                MessageBox.Show("Debe ingresar " + ThirdPartyBasicData1.LabelLastName.Text, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If
            If (Not ThirdPartyBasicData1.IsValidEmail(ThirdPartyBasicData1.txtEmail.Text)) Then
                MessageBox.Show("El valor ingresado en " + ThirdPartyBasicData1.lblEmail.Text + " no corresponde con un correo electrónico", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If
            If (Not ThirdPartyBasicData1.IsValidEmail(ThirdPartyBasicData1.TextBoxEmailAlt.Text)) Then
                MessageBox.Show("El valor ingresado en " + ThirdPartyBasicData1.LblMailAlt.Text + " no corresponde con un correo electrónico", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If

            If mintSalesManID = 0 Then
                MessageBox.Show("Falta seleccionar el vendedor", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If

            If mintAgentID = 0 Then
                MessageBox.Show("Falta seleccionar el tiqueteador", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If

            If Len(Me.ThirdPartyBasicData1.txtFirstName.Text) = 0 Then
                MessageBox.Show("Falta digitar el nombre del cliente", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If

            If Len(Me.ThirdPartyBasicData1.txtAddress.Text) < 8 Then
                MessageBox.Show("La dirección del cliente debe tener al menos 8 dígitos", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If

            If Len(Me.ThirdPartyBasicData1.txtDocumentNumber.Text) = 0 Then
                MessageBox.Show("Falta digitar el documento de identificación", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If
            If (Me.ThirdPartyBasicData1.ComboBoxTypeReg.SelectedValue.ToString() = "0") Then
                MessageBox.Show("Falta escoger tipo de regimen", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If


            If Len(Me.ThirdPartyBasicData1.txtPhone.Text) = 0 Then
                MessageBox.Show("Falta digitar el número de teléfono", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If

            If cboConditionOfSale.SelectedIndex <> 0 Then
                If Len(Me.txtCreditQuota.Text) = 0 Then
                    MessageBox.Show("Falta digitar el cupo de crédito", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    mValidate = False
                    Exit Function
                End If
                If (Me.txtCreditQuota.Text) <= 0 Then
                    MessageBox.Show("El Cupo de crédito debe ser mayor que cero", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    mValidate = False
                    Exit Function
                End If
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


            '35 = Colombia
            If Len(Me.ThirdPartyBasicData1.txtCodeDANE.Text) < 5 And Me.ThirdPartyBasicData1.lstCountry.SelectedValue = 35 Then
                MessageBox.Show("Ingrese el código DANE de 5 dígitos del municipio", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            ElseIf Not IsNumeric(Me.ThirdPartyBasicData1.txtCodeDANE.Text) And Me.ThirdPartyBasicData1.lstCountry.SelectedValue = 35 Then
                MessageBox.Show("El código ingresado debe ser numérico", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If



            If Len(Me.TxtExpirationDays.Text) = 0 Then
                MessageBox.Show("Falta digitar el número de días de vencimiento del crédito", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            ElseIf Not IsNumeric(Me.TxtExpirationDays.Text) Then
                MessageBox.Show("Los días de vencimiento deben ser un valor numerico", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If

            If Not ValidateCodeThirdPartySub(ThirdPartyBasicData1.txtCodigoSubCliente.Text, intTercero) Then
                mValidate = False
                Exit Function
            End If




            If Me.cboCustomerType.SelectedIndex = -1 Then
                MessageBox.Show("Falta seleccionar el tipo de cliente ", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If
            If (Not Me.ThirdPartyBasicData1.validateDocumentNumber()) Then
                mValidate = False
                Exit Function
            End If

            If Len(Me.ThirdPartyBasicData1.txtDocumentNumber.Text) > 0 And mintCustomerID = 0 Then
                Dim objListCustomer As Customer.clsCustomer
                Dim objDataSet As DataSet

                objListCustomer = New Customer.clsCustomer

                objListCustomer.UdlFileName = gstrBackOfficeUDLName
                objListCustomer.ThirdPartyID = 1 'Clientes
                objListCustomer.ThirdParty.LastName = "%"
                objListCustomer.ThirdParty.FirstName = "%"

                objListCustomer.ThirdParty.DocumentNumber = Me.ThirdPartyBasicData1.txtDocumentNumber.Text
                objListCustomer.ThirdParty.TravelAgencyBranchID = gintTravelAgencyBranchID
                objDataSet = objListCustomer.List()

                If Not IsDBNull(objDataSet) Then
                    If objDataSet.Tables.Count > 0 Then
                        If objDataSet.Tables(0).Rows.Count > 0 Then
                            MessageBox.Show("Cliente ya Existe", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                            mValidate = False
                            Exit Function
                        End If
                    End If
                End If
                objListCustomer = Nothing
            End If
        End Function


        Private oParams As Collection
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
                AddParameter("@customer", 1, DbType.Int32)
                AddParameter("@ThirdPartyId_Prim", intThirdPartyId, DbType.Int32)

                If odb.ExecuteSP(oParams) Then
                    dssuppliers = odb.Dataset
                    If dssuppliers.Tables.Count > 0 Then
                        If dssuppliers.Tables(0).Rows.Count > 0 Then
                            MessageBox.Show("El código  " & strCode & " ya se encuentra asignado al subcliente " & dssuppliers.Tables(0).Rows(0)("ThirdPartyName").ToString(), "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                            mValidate = False
                        End If
                    End If
                End If

                Return mValidate

            Catch ex As Exception
                Throw New Exception(ex.Message)
            End Try
        End Function

        Private Function AddParameter(ByVal Name As String, ByVal Value As Object, ByVal Type As DbType)
            Dim oParam As New SqlClient.SqlParameter(Name, Value)
            oParam.DbType = Type
            oParams.Add(oParam)
        End Function


        Private Function ValidateZipCode() As String

            Dim Cust = New Customer.clsCustomer
            Dim LoadZipCode As Integer = 0
            If EditC = 1 Then

                If mCurrentAddress <> Me.ThirdPartyBasicData1.txtAddress.Text Then
                    LoadZipCode += 1
                End If
                If mCurrentCity <> Me.ThirdPartyBasicData1.lstCity.SelectedValue().ToString() Then
                    LoadZipCode += 1
                End If
            End If


            If EditC = 1 And LoadZipCode > 0 Then
                Cust.ThirdParty.DocumentNumber = Me.ThirdPartyBasicData1.txtDocumentNumber.Text
                Cust.ThirdParty.Address = Me.ThirdPartyBasicData1.txtAddress.Text
                Cust.ThirdParty.CityIataCode = Me.ThirdPartyBasicData1.lstCity.Text.ToString()
                Cust.UdlFileName = gstrBackOfficeUDLName
                ZipCode = Cust.ConnectServiceZipCode()
                Estado = Cust.MStateID
            ElseIf EditC = 0 Then
                Cust.ThirdParty.DocumentNumber = Me.ThirdPartyBasicData1.txtDocumentNumber.Text
                Cust.ThirdParty.Address = Me.ThirdPartyBasicData1.txtAddress.Text
                Cust.ThirdParty.CityIataCode = Me.ThirdPartyBasicData1.lstCity.Text.ToString()
                Cust.UdlFileName = gstrBackOfficeUDLName
                ZipCode = Cust.ConnectServiceZipCode()
                Estado = Cust.MStateID
            End If

        End Function

        Private Sub StablishmentLoad(mdsCustomerData As DataSet)
            If (mdsCustomerData.Tables(1).Rows.Count > 0) Then
                stablishment.Address1 = IIf(IsDBNull(mdsCustomerData.Tables(1).Rows(0)("Address")), "", mdsCustomerData.Tables(1).Rows(0)("Address"))
                stablishment.City1 = IIf(IsDBNull(mdsCustomerData.Tables(1).Rows(0)("CityIATACode")), "", mdsCustomerData.Tables(1).Rows(0)("CityIATACode"))
                stablishment.Name1 = IIf(IsDBNull(mdsCustomerData.Tables(1).Rows(0)("name")), "", mdsCustomerData.Tables(1).Rows(0)("name"))
                stablishment.MerchantNo1 = IIf(IsDBNull(mdsCustomerData.Tables(1).Rows(0)("merchantNo")), "", mdsCustomerData.Tables(1).Rows(0)("merchantNo"))
                stablishment.Zone1 = IIf(IsDBNull(mdsCustomerData.Tables(1).Rows(0)("zone")), "", mdsCustomerData.Tables(1).Rows(0)("zone"))
                stablishment.Country1 = IIf(IsDBNull(mdsCustomerData.Tables(1).Rows(0)("countryid")), "", mdsCustomerData.Tables(1).Rows(0)("countryid"))
                stablishment.Type1 = IIf(IsDBNull(mdsCustomerData.Tables(1).Rows(0)("typeID")), 0, mdsCustomerData.Tables(1).Rows(0)("typeID"))
                stablishment.Neighborhood = IIf(IsDBNull(mdsCustomerData.Tables(1).Rows(0)("Neighborhood")), 0, mdsCustomerData.Tables(1).Rows(0)("Neighborhood"))
            End If
        End Sub

        Private Sub TributaryLoad(mdsCustomerData As DataSet)
            If (mdsCustomerData.Tables(2).Rows.Count > 0) Then

                tributary_info.Name1 = IIf(IsDBNull(mdsCustomerData.Tables(2).Rows(0)("name")), "", mdsCustomerData.Tables(2).Rows(0)("name")).ToString()
                tributary_info.Obligations1 = IIf(IsDBNull(mdsCustomerData.Tables(2).Rows(0)("obligationsres")), "", mdsCustomerData.Tables(2).Rows(0)("obligationsres")).ToString()
                tributary_info.Responsabilities = IIf(IsDBNull(mdsCustomerData.Tables(2).Rows(0)("Responsabilities")), "", mdsCustomerData.Tables(2).Rows(0)("Responsabilities")).ToString()
                tributary_info.Nit1 = IIf(IsDBNull(mdsCustomerData.Tables(2).Rows(0)("nit")), "", mdsCustomerData.Tables(2).Rows(0)("nit")).ToString()
            End If
        End Sub

        Private Sub CameraLoad(mdsCustomerData As DataSet)
            If (mdsCustomerData.Tables.Count > 2 AndAlso mdsCustomerData.Tables(3).Rows.Count > 0) Then
                camera_info.Name1 = IIf(IsDBNull(mdsCustomerData.Tables(3).Rows(0)("name_business")), "", mdsCustomerData.Tables(3).Rows(0)("name_business"))
                camera_info.Merchant1 = IIf(IsDBNull(mdsCustomerData.Tables(3).Rows(0)("merchantno")), "", mdsCustomerData.Tables(3).Rows(0)("merchantno"))
            End If
        End Sub

#End Region


        Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(CustomerSub))
            Me.ThirdPartyBasicData1 = New BackOffice.Backoffice.UserControlThirdPartyBasicDataCustomer()
            Me.grbCredit = New System.Windows.Forms.GroupBox()
            Me.cboTipDocument = New System.Windows.Forms.ComboBox()
            Me.Label11 = New IntegraMenuUserC.uscLabel()
            Me.cboConditionOfSale = New System.Windows.Forms.ComboBox()
            Me.dtpDatecustomer = New System.Windows.Forms.DateTimePicker()
            Me.dtpDate = New IntegraMenuUserC.uscLabel()
            Me.chkAddressOfCostCenter = New System.Windows.Forms.CheckBox()
            Me.cboCustomerGroup = New System.Windows.Forms.ComboBox()
            Me.Label8 = New IntegraMenuUserC.uscLabel()
            Me.chkTransactionFee = New System.Windows.Forms.CheckBox()
            Me.chkEnabled = New System.Windows.Forms.CheckBox()
            Me.cboListZones = New System.Windows.Forms.ComboBox()
            Me.Label6 = New IntegraMenuUserC.uscLabel()
            Me.TxtExpirationDays = New System.Windows.Forms.TextBox()
            Me.Label5 = New IntegraMenuUserC.uscLabel()
            Me.cboCustomerType = New System.Windows.Forms.ComboBox()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.cmdSearchAgent = New IntegraMenuUserC.uscIntegraBoton()
            Me.cmdSearchSalesMan = New IntegraMenuUserC.uscIntegraBoton()
            Me.txtAgent = New System.Windows.Forms.TextBox()
            Me.txtSalesMan = New System.Windows.Forms.TextBox()
            Me.lblAgent = New IntegraMenuUserC.uscLabel()
            Me.lblSalesMan = New IntegraMenuUserC.uscLabel()
            Me.cboListEconomicActivities = New System.Windows.Forms.ComboBox()
            Me.txtCreditQuota = New System.Windows.Forms.TextBox()
            Me.Label7 = New IntegraMenuUserC.uscLabel()
            Me.Label4 = New IntegraMenuUserC.uscLabel()
            Me.Label3 = New IntegraMenuUserC.uscLabel()
            Me.grdCompanies = New System.Windows.Forms.GroupBox()
            Me.VerCreditCup = New System.Windows.Forms.CheckBox()
            Me.txtNit = New System.Windows.Forms.TextBox()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.chkOrderonwatch = New System.Windows.Forms.CheckBox()
            Me.chkEmployeeID = New System.Windows.Forms.CheckBox()
            Me.chkReasonCode = New System.Windows.Forms.CheckBox()
            Me.chkHCenterCost = New System.Windows.Forms.CheckBox()
            Me.txtThirdVigency = New System.Windows.Forms.TextBox()
            Me.txtSecondVigency = New System.Windows.Forms.TextBox()
            Me.txtFirstVigency = New System.Windows.Forms.TextBox()
            Me.lblThirdVigency = New IntegraMenuUserC.uscLabel()
            Me.lblSecondVigency = New IntegraMenuUserC.uscLabel()
            Me.lblFirstVigency = New IntegraMenuUserC.uscLabel()
            Me.Label9 = New IntegraMenuUserC.uscLabel()
            Me.grbCredit.SuspendLayout()
            Me.grdCompanies.SuspendLayout()
            Me.SuspendLayout()
            '
            'imageList1
            '
            'Me.imageList1.ImageStream = CType(resources.GetObject("imageList1.ImageStream"), System.Windows.Forms.ImageListStreamer)
            'Me.imageList1.Images.SetKeyName(0, "add.png")
            'Me.imageList1.Images.SetKeyName(1, "back.png")
            'Me.imageList1.Images.SetKeyName(2, "cancel.png")
            'Me.imageList1.Images.SetKeyName(3, "delete.png")
            'Me.imageList1.Images.SetKeyName(4, "edit.png")
            'Me.imageList1.Images.SetKeyName(5, "i.png")
            'Me.imageList1.Images.SetKeyName(6, "next.png")
            'Me.imageList1.Images.SetKeyName(7, "play.png")
            'Me.imageList1.Images.SetKeyName(8, "save.png")
            'Me.imageList1.Images.SetKeyName(9, "search.png")
            'Me.imageList1.Images.SetKeyName(10, "settings.png")
            '
            'ThirdPartyBasicData1
            '
            Me.ThirdPartyBasicData1.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.ThirdPartyBasicData1.IsCustomer1 = False
            Me.ThirdPartyBasicData1.IsSupplier1 = False
            Me.ThirdPartyBasicData1.Location = New System.Drawing.Point(9, 91)
            Me.ThirdPartyBasicData1.Margin = New System.Windows.Forms.Padding(4)
            Me.ThirdPartyBasicData1.Name = "ThirdPartyBasicData1"
            Me.ThirdPartyBasicData1.Size = New System.Drawing.Size(579, 728)
            Me.ThirdPartyBasicData1.SupplierHidden1 = False
            Me.ThirdPartyBasicData1.TabIndex = 7
            '
            'grbCredit
            '
            Me.grbCredit.Controls.Add(Me.cboTipDocument)
            Me.grbCredit.Controls.Add(Me.Label11)
            Me.grbCredit.Controls.Add(Me.cboConditionOfSale)
            Me.grbCredit.Controls.Add(Me.dtpDatecustomer)
            Me.grbCredit.Controls.Add(Me.dtpDate)
            Me.grbCredit.Controls.Add(Me.chkAddressOfCostCenter)
            Me.grbCredit.Controls.Add(Me.cboCustomerGroup)
            Me.grbCredit.Controls.Add(Me.Label8)
            Me.grbCredit.Controls.Add(Me.chkTransactionFee)
            Me.grbCredit.Controls.Add(Me.chkEnabled)
            Me.grbCredit.Controls.Add(Me.cboListZones)
            Me.grbCredit.Controls.Add(Me.Label6)
            Me.grbCredit.Controls.Add(Me.TxtExpirationDays)
            Me.grbCredit.Controls.Add(Me.Label5)
            Me.grbCredit.Controls.Add(Me.cboCustomerType)
            Me.grbCredit.Controls.Add(Me.Label1)
            Me.grbCredit.Controls.Add(Me.cmdSearchAgent)
            Me.grbCredit.Controls.Add(Me.cmdSearchSalesMan)
            Me.grbCredit.Controls.Add(Me.txtAgent)
            Me.grbCredit.Controls.Add(Me.txtSalesMan)
            Me.grbCredit.Controls.Add(Me.lblAgent)
            Me.grbCredit.Controls.Add(Me.lblSalesMan)
            Me.grbCredit.Controls.Add(Me.cboListEconomicActivities)
            Me.grbCredit.Controls.Add(Me.txtCreditQuota)
            Me.grbCredit.Controls.Add(Me.Label7)
            Me.grbCredit.Controls.Add(Me.Label4)
            Me.grbCredit.Controls.Add(Me.Label3)
            Me.grbCredit.Location = New System.Drawing.Point(595, 91)
            Me.grbCredit.Margin = New System.Windows.Forms.Padding(4)
            Me.grbCredit.Name = "grbCredit"
            Me.grbCredit.Size = New System.Drawing.Size(684, 473)
            Me.grbCredit.TabIndex = 8
            Me.grbCredit.TabStop = False
            Me.grbCredit.Text = "Información Adicional"
            '
            'cboTipDocument
            '
            Me.cboTipDocument.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboTipDocument.Items.AddRange(New Object() {"Expediente", "Remisión", "----------", "Factura"})
            Me.cboTipDocument.Location = New System.Drawing.Point(373, 251)
            Me.cboTipDocument.Margin = New System.Windows.Forms.Padding(4)
            Me.cboTipDocument.Name = "cboTipDocument"
            Me.cboTipDocument.Size = New System.Drawing.Size(287, 25)
            Me.cboTipDocument.TabIndex = 23
            '
            'Label11
            '
            Me.Label11.AutoSize = True
            Me.Label11.Location = New System.Drawing.Point(33, 255)
            Me.Label11.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label11.Name = "Label11"
            Me.Label11.Size = New System.Drawing.Size(181, 17)
            Me.Label11.TabIndex = 102
            Me.Label11.Text = "Tipo Documento a Generar"
            '
            'cboConditionOfSale
            '
            Me.cboConditionOfSale.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboConditionOfSale.FormattingEnabled = True
            Me.cboConditionOfSale.Items.AddRange(New Object() {"Contado", "Credito"})
            Me.cboConditionOfSale.Location = New System.Drawing.Point(373, 145)
            Me.cboConditionOfSale.Margin = New System.Windows.Forms.Padding(4)
            Me.cboConditionOfSale.Name = "cboConditionOfSale"
            Me.cboConditionOfSale.Size = New System.Drawing.Size(287, 25)
            Me.cboConditionOfSale.TabIndex = 20
            '
            'dtpDatecustomer
            '
            Me.dtpDatecustomer.CustomFormat = "dd/MM/yyyy"
            Me.dtpDatecustomer.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpDatecustomer.Location = New System.Drawing.Point(372, 43)
            Me.dtpDatecustomer.Margin = New System.Windows.Forms.Padding(4)
            Me.dtpDatecustomer.Name = "dtpDatecustomer"
            Me.dtpDatecustomer.Size = New System.Drawing.Size(116, 23)
            Me.dtpDatecustomer.TabIndex = 17
            '
            'dtpDate
            '
            Me.dtpDate.AutoSize = True
            Me.dtpDate.Location = New System.Drawing.Point(33, 51)
            Me.dtpDate.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.dtpDate.Name = "dtpDate"
            Me.dtpDate.Size = New System.Drawing.Size(111, 17)
            Me.dtpDate.TabIndex = 99
            Me.dtpDate.Text = "Fecha Creación:"
            '
            'chkAddressOfCostCenter
            '
            Me.chkAddressOfCostCenter.Location = New System.Drawing.Point(37, 422)
            Me.chkAddressOfCostCenter.Margin = New System.Windows.Forms.Padding(4)
            Me.chkAddressOfCostCenter.Name = "chkAddressOfCostCenter"
            Me.chkAddressOfCostCenter.Size = New System.Drawing.Size(301, 29)
            Me.chkAddressOfCostCenter.TabIndex = 98
            Me.chkAddressOfCostCenter.Text = "Maneja dirección de Centros de Costos"
            '
            'cboCustomerGroup
            '
            Me.cboCustomerGroup.Location = New System.Drawing.Point(372, 180)
            Me.cboCustomerGroup.Margin = New System.Windows.Forms.Padding(4)
            Me.cboCustomerGroup.Name = "cboCustomerGroup"
            Me.cboCustomerGroup.Size = New System.Drawing.Size(287, 25)
            Me.cboCustomerGroup.TabIndex = 21
            '
            'Label8
            '
            Me.Label8.AutoSize = True
            Me.Label8.Location = New System.Drawing.Point(33, 184)
            Me.Label8.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label8.Name = "Label8"
            Me.Label8.Size = New System.Drawing.Size(121, 17)
            Me.Label8.TabIndex = 97
            Me.Label8.Text = "Grupo Económico"
            '
            'chkTransactionFee
            '
            Me.chkTransactionFee.Location = New System.Drawing.Point(373, 422)
            Me.chkTransactionFee.Margin = New System.Windows.Forms.Padding(4)
            Me.chkTransactionFee.Name = "chkTransactionFee"
            Me.chkTransactionFee.Size = New System.Drawing.Size(164, 29)
            Me.chkTransactionFee.TabIndex = 95
            Me.chkTransactionFee.Text = "Transaction Fee"
            Me.chkTransactionFee.Visible = False
            '
            'chkEnabled
            '
            Me.chkEnabled.Location = New System.Drawing.Point(373, 422)
            Me.chkEnabled.Margin = New System.Windows.Forms.Padding(4)
            Me.chkEnabled.Name = "chkEnabled"
            Me.chkEnabled.Size = New System.Drawing.Size(96, 29)
            Me.chkEnabled.TabIndex = 94
            Me.chkEnabled.Text = "Activo"
            '
            'cboListZones
            '
            Me.cboListZones.Items.AddRange(New Object() {"Personal", "Corporativo"})
            Me.cboListZones.Location = New System.Drawing.Point(373, 387)
            Me.cboListZones.Margin = New System.Windows.Forms.Padding(4)
            Me.cboListZones.Name = "cboListZones"
            Me.cboListZones.Size = New System.Drawing.Size(287, 25)
            Me.cboListZones.TabIndex = 27
            '
            'Label6
            '
            Me.Label6.AutoSize = True
            Me.Label6.Location = New System.Drawing.Point(33, 398)
            Me.Label6.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label6.Name = "Label6"
            Me.Label6.Size = New System.Drawing.Size(41, 17)
            Me.Label6.TabIndex = 93
            Me.Label6.Text = "Zona"
            '
            'TxtExpirationDays
            '
            Me.TxtExpirationDays.Location = New System.Drawing.Point(372, 354)
            Me.TxtExpirationDays.Margin = New System.Windows.Forms.Padding(4)
            Me.TxtExpirationDays.MaxLength = 3
            Me.TxtExpirationDays.Name = "TxtExpirationDays"
            Me.TxtExpirationDays.Size = New System.Drawing.Size(173, 23)
            Me.TxtExpirationDays.TabIndex = 26
            '
            'Label5
            '
            Me.Label5.AutoSize = True
            Me.Label5.Location = New System.Drawing.Point(33, 358)
            Me.Label5.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label5.Name = "Label5"
            Me.Label5.Size = New System.Drawing.Size(232, 17)
            Me.Label5.TabIndex = 90
            Me.Label5.Text = "Días de Vencimiento de la Factura :"
            '
            'cboCustomerType
            '
            Me.cboCustomerType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboCustomerType.Location = New System.Drawing.Point(373, 216)
            Me.cboCustomerType.Margin = New System.Windows.Forms.Padding(4)
            Me.cboCustomerType.Name = "cboCustomerType"
            Me.cboCustomerType.Size = New System.Drawing.Size(287, 25)
            Me.cboCustomerType.TabIndex = 22
            '
            'Label1
            '
            Me.Label1.AutoSize = True
            Me.Label1.Location = New System.Drawing.Point(33, 220)
            Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(103, 17)
            Me.Label1.TabIndex = 89
            Me.Label1.Text = "Tipo de Cliente"
            '
            'cmdSearchAgent
            '
            Me.cmdSearchAgent.Location = New System.Drawing.Point(629, 320)
            Me.cmdSearchAgent.Margin = New System.Windows.Forms.Padding(4)
            Me.cmdSearchAgent.Name = "cmdSearchAgent"
            Me.cmdSearchAgent.Size = New System.Drawing.Size(32, 27)
            Me.cmdSearchAgent.TabIndex = 25
            Me.cmdSearchAgent.Text = "..."
            '
            'cmdSearchSalesMan
            '
            Me.cmdSearchSalesMan.Location = New System.Drawing.Point(627, 285)
            Me.cmdSearchSalesMan.Margin = New System.Windows.Forms.Padding(4)
            Me.cmdSearchSalesMan.Name = "cmdSearchSalesMan"
            Me.cmdSearchSalesMan.Size = New System.Drawing.Size(35, 27)
            Me.cmdSearchSalesMan.TabIndex = 24
            Me.cmdSearchSalesMan.Text = "..."
            '
            'txtAgent
            '
            Me.txtAgent.Enabled = False
            Me.txtAgent.Location = New System.Drawing.Point(372, 320)
            Me.txtAgent.Margin = New System.Windows.Forms.Padding(4)
            Me.txtAgent.Name = "txtAgent"
            Me.txtAgent.Size = New System.Drawing.Size(244, 23)
            Me.txtAgent.TabIndex = 87
            '
            'txtSalesMan
            '
            Me.txtSalesMan.Enabled = False
            Me.txtSalesMan.Location = New System.Drawing.Point(372, 286)
            Me.txtSalesMan.Margin = New System.Windows.Forms.Padding(4)
            Me.txtSalesMan.Name = "txtSalesMan"
            Me.txtSalesMan.Size = New System.Drawing.Size(244, 23)
            Me.txtSalesMan.TabIndex = 86
            '
            'lblAgent
            '
            Me.lblAgent.AutoSize = True
            Me.lblAgent.Location = New System.Drawing.Point(33, 326)
            Me.lblAgent.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblAgent.Name = "lblAgent"
            Me.lblAgent.Size = New System.Drawing.Size(85, 17)
            Me.lblAgent.TabIndex = 85
            Me.lblAgent.Text = "Tiqueteador"
            '
            'lblSalesMan
            '
            Me.lblSalesMan.AutoSize = True
            Me.lblSalesMan.Location = New System.Drawing.Point(33, 290)
            Me.lblSalesMan.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblSalesMan.Name = "lblSalesMan"
            Me.lblSalesMan.Size = New System.Drawing.Size(70, 17)
            Me.lblSalesMan.TabIndex = 84
            Me.lblSalesMan.Text = "Vendedor"
            '
            'cboListEconomicActivities
            '
            Me.cboListEconomicActivities.Location = New System.Drawing.Point(372, 76)
            Me.cboListEconomicActivities.Margin = New System.Windows.Forms.Padding(4)
            Me.cboListEconomicActivities.Name = "cboListEconomicActivities"
            Me.cboListEconomicActivities.Size = New System.Drawing.Size(287, 25)
            Me.cboListEconomicActivities.TabIndex = 18
            '
            'txtCreditQuota
            '
            Me.txtCreditQuota.Location = New System.Drawing.Point(373, 111)
            Me.txtCreditQuota.Margin = New System.Windows.Forms.Padding(4)
            Me.txtCreditQuota.Name = "txtCreditQuota"
            Me.txtCreditQuota.Size = New System.Drawing.Size(287, 23)
            Me.txtCreditQuota.TabIndex = 19
            '
            'Label7
            '
            Me.Label7.AutoSize = True
            Me.Label7.Location = New System.Drawing.Point(33, 149)
            Me.Label7.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label7.Name = "Label7"
            Me.Label7.Size = New System.Drawing.Size(131, 17)
            Me.Label7.TabIndex = 52
            Me.Label7.Text = "Condición de Venta"
            '
            'Label4
            '
            Me.Label4.AutoSize = True
            Me.Label4.Location = New System.Drawing.Point(33, 80)
            Me.Label4.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label4.Name = "Label4"
            Me.Label4.Size = New System.Drawing.Size(80, 17)
            Me.Label4.TabIndex = 51
            Me.Label4.Text = "Ocupación:"
            '
            'Label3
            '
            Me.Label3.AutoSize = True
            Me.Label3.Location = New System.Drawing.Point(33, 111)
            Me.Label3.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label3.Name = "Label3"
            Me.Label3.Size = New System.Drawing.Size(112, 17)
            Me.Label3.TabIndex = 50
            Me.Label3.Text = "Cupo de crédito:"
            '
            'grdCompanies
            '
            Me.grdCompanies.Controls.Add(Me.VerCreditCup)
            Me.grdCompanies.Controls.Add(Me.txtNit)
            Me.grdCompanies.Controls.Add(Me.Label2)
            Me.grdCompanies.Controls.Add(Me.chkOrderonwatch)
            Me.grdCompanies.Controls.Add(Me.chkEmployeeID)
            Me.grdCompanies.Controls.Add(Me.chkReasonCode)
            Me.grdCompanies.Controls.Add(Me.chkHCenterCost)
            Me.grdCompanies.Controls.Add(Me.txtThirdVigency)
            Me.grdCompanies.Controls.Add(Me.txtSecondVigency)
            Me.grdCompanies.Controls.Add(Me.txtFirstVigency)
            Me.grdCompanies.Controls.Add(Me.lblThirdVigency)
            Me.grdCompanies.Controls.Add(Me.lblSecondVigency)
            Me.grdCompanies.Controls.Add(Me.lblFirstVigency)
            Me.grdCompanies.Controls.Add(Me.Label9)
            Me.grdCompanies.Enabled = False
            Me.grdCompanies.Location = New System.Drawing.Point(596, 571)
            Me.grdCompanies.Margin = New System.Windows.Forms.Padding(4)
            Me.grdCompanies.Name = "grdCompanies"
            Me.grdCompanies.Size = New System.Drawing.Size(681, 158)
            Me.grdCompanies.TabIndex = 9
            Me.grdCompanies.TabStop = False
            Me.grdCompanies.Text = "Corporaciones"
            '
            'VerCreditCup
            '
            Me.VerCreditCup.Location = New System.Drawing.Point(19, 50)
            Me.VerCreditCup.Margin = New System.Windows.Forms.Padding(4)
            Me.VerCreditCup.Name = "VerCreditCup"
            Me.VerCreditCup.Size = New System.Drawing.Size(196, 20)
            Me.VerCreditCup.TabIndex = 79
            Me.VerCreditCup.Text = "Verificar cupo de crédito"
            '
            'txtNit
            '
            Me.txtNit.Location = New System.Drawing.Point(616, 18)
            Me.txtNit.Margin = New System.Windows.Forms.Padding(4)
            Me.txtNit.Name = "txtNit"
            Me.txtNit.Size = New System.Drawing.Size(31, 23)
            Me.txtNit.TabIndex = 7
            Me.txtNit.Text = "0"
            Me.txtNit.Visible = False
            '
            'Label2
            '
            Me.Label2.AutoSize = True
            Me.Label2.Location = New System.Drawing.Point(573, 22)
            Me.Label2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(25, 17)
            Me.Label2.TabIndex = 78
            Me.Label2.Text = "Nit"
            Me.Label2.Visible = False
            '
            'chkOrderonwatch
            '
            Me.chkOrderonwatch.Location = New System.Drawing.Point(387, 50)
            Me.chkOrderonwatch.Margin = New System.Windows.Forms.Padding(4)
            Me.chkOrderonwatch.Name = "chkOrderonwatch"
            Me.chkOrderonwatch.Size = New System.Drawing.Size(220, 20)
            Me.chkOrderonwatch.TabIndex = 11
            Me.chkOrderonwatch.Text = "Solicita Orden de Servicio"
            Me.chkOrderonwatch.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
            '
            'chkEmployeeID
            '
            Me.chkEmployeeID.Location = New System.Drawing.Point(387, 22)
            Me.chkEmployeeID.Margin = New System.Windows.Forms.Padding(4)
            Me.chkEmployeeID.Name = "chkEmployeeID"
            Me.chkEmployeeID.Size = New System.Drawing.Size(163, 20)
            Me.chkEmployeeID.TabIndex = 9
            Me.chkEmployeeID.Text = "ID de Empleados"
            Me.chkEmployeeID.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
            Me.chkEmployeeID.Visible = False
            '
            'chkReasonCode
            '
            Me.chkReasonCode.Location = New System.Drawing.Point(187, 22)
            Me.chkReasonCode.Margin = New System.Windows.Forms.Padding(4)
            Me.chkReasonCode.Name = "chkReasonCode"
            Me.chkReasonCode.Size = New System.Drawing.Size(171, 20)
            Me.chkReasonCode.TabIndex = 10
            Me.chkReasonCode.Text = "Razones de Viaje"
            Me.chkReasonCode.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
            Me.chkReasonCode.Visible = False
            '
            'chkHCenterCost
            '
            Me.chkHCenterCost.Location = New System.Drawing.Point(19, 22)
            Me.chkHCenterCost.Margin = New System.Windows.Forms.Padding(4)
            Me.chkHCenterCost.Name = "chkHCenterCost"
            Me.chkHCenterCost.Size = New System.Drawing.Size(160, 20)
            Me.chkHCenterCost.TabIndex = 8
            Me.chkHCenterCost.Text = "Centro de Costo"
            Me.chkHCenterCost.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
            Me.chkHCenterCost.Visible = False
            '
            'txtThirdVigency
            '
            Me.txtThirdVigency.Enabled = False
            Me.txtThirdVigency.Location = New System.Drawing.Point(469, 107)
            Me.txtThirdVigency.Margin = New System.Windows.Forms.Padding(4)
            Me.txtThirdVigency.MaxLength = 2
            Me.txtThirdVigency.Name = "txtThirdVigency"
            Me.txtThirdVigency.Size = New System.Drawing.Size(31, 23)
            Me.txtThirdVigency.TabIndex = 14
            '
            'txtSecondVigency
            '
            Me.txtSecondVigency.Enabled = False
            Me.txtSecondVigency.Location = New System.Drawing.Point(292, 107)
            Me.txtSecondVigency.Margin = New System.Windows.Forms.Padding(4)
            Me.txtSecondVigency.MaxLength = 2
            Me.txtSecondVigency.Name = "txtSecondVigency"
            Me.txtSecondVigency.Size = New System.Drawing.Size(31, 23)
            Me.txtSecondVigency.TabIndex = 13
            '
            'txtFirstVigency
            '
            Me.txtFirstVigency.Enabled = False
            Me.txtFirstVigency.Location = New System.Drawing.Point(105, 107)
            Me.txtFirstVigency.Margin = New System.Windows.Forms.Padding(4)
            Me.txtFirstVigency.MaxLength = 2
            Me.txtFirstVigency.Name = "txtFirstVigency"
            Me.txtFirstVigency.Size = New System.Drawing.Size(31, 23)
            Me.txtFirstVigency.TabIndex = 12
            '
            'lblThirdVigency
            '
            Me.lblThirdVigency.AutoSize = True
            Me.lblThirdVigency.Location = New System.Drawing.Point(369, 111)
            Me.lblThirdVigency.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblThirdVigency.Name = "lblThirdVigency"
            Me.lblThirdVigency.Size = New System.Drawing.Size(92, 17)
            Me.lblThirdVigency.TabIndex = 77
            Me.lblThirdVigency.Text = "Tercer plazo:"
            '
            'lblSecondVigency
            '
            Me.lblSecondVigency.AutoSize = True
            Me.lblSecondVigency.Location = New System.Drawing.Point(176, 111)
            Me.lblSecondVigency.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblSecondVigency.Name = "lblSecondVigency"
            Me.lblSecondVigency.Size = New System.Drawing.Size(107, 17)
            Me.lblSecondVigency.TabIndex = 76
            Me.lblSecondVigency.Text = "Segundo plazo:"
            '
            'lblFirstVigency
            '
            Me.lblFirstVigency.AutoSize = True
            Me.lblFirstVigency.Location = New System.Drawing.Point(15, 111)
            Me.lblFirstVigency.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblFirstVigency.Name = "lblFirstVigency"
            Me.lblFirstVigency.Size = New System.Drawing.Size(91, 17)
            Me.lblFirstVigency.TabIndex = 75
            Me.lblFirstVigency.Text = "Primer plazo:"
            '
            'Label9
            '
            Me.Label9.AutoSize = True
            Me.Label9.Location = New System.Drawing.Point(15, 84)
            Me.Label9.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.Label9.Name = "Label9"
            Me.Label9.Size = New System.Drawing.Size(174, 17)
            Me.Label9.TabIndex = 74
            Me.Label9.Text = "Días de Reserva Por Viaje"
            '
            'CustomerSub
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 17.0!)
            Me.ClientSize = New System.Drawing.Size(1287, 862)
            Me.Controls.Add(Me.grdCompanies)
            Me.Controls.Add(Me.grbCredit)
            Me.Controls.Add(Me.ThirdPartyBasicData1)
            Me.Name = "CustomerSub"
            Me.TopMost = True
            Me.Controls.SetChildIndex(Me.ThirdPartyBasicData1, 0)
            Me.Controls.SetChildIndex(Me.grbCredit, 0)
            Me.Controls.SetChildIndex(Me.grdCompanies, 0)
            Me.grbCredit.ResumeLayout(False)
            Me.grbCredit.PerformLayout()
            Me.grdCompanies.ResumeLayout(False)
            Me.grdCompanies.PerformLayout()
            Me.ResumeLayout(False)

        End Sub



        Friend WithEvents ThirdPartyBasicData1 As UserControlThirdPartyBasicDataCustomer
        Friend WithEvents grbCredit As GroupBox
        Friend WithEvents cboTipDocument As ComboBox
        Friend WithEvents Label11 As IntegraMenuUserC.uscLabel
        Friend WithEvents cboConditionOfSale As ComboBox
        Friend WithEvents dtpDatecustomer As DateTimePicker
        Friend WithEvents dtpDate As IntegraMenuUserC.uscLabel
        Friend WithEvents chkAddressOfCostCenter As CheckBox
        Friend WithEvents cboCustomerGroup As ComboBox
        Friend WithEvents Label8 As IntegraMenuUserC.uscLabel
        Friend WithEvents chkTransactionFee As CheckBox
        Friend WithEvents chkEnabled As CheckBox
        Friend WithEvents cboListZones As ComboBox
        Friend WithEvents Label6 As IntegraMenuUserC.uscLabel
        Friend WithEvents TxtExpirationDays As TextBox
        Friend WithEvents Label5 As IntegraMenuUserC.uscLabel
        Friend WithEvents cboCustomerType As ComboBox
        Friend WithEvents Label1 As IntegraMenuUserC.uscLabel
        Friend WithEvents cmdSearchAgent As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdSearchSalesMan As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtAgent As TextBox
        Friend WithEvents txtSalesMan As TextBox
        Friend WithEvents lblAgent As IntegraMenuUserC.uscLabel
        Friend WithEvents lblSalesMan As IntegraMenuUserC.uscLabel
        Friend WithEvents cboListEconomicActivities As ComboBox
        Friend WithEvents txtCreditQuota As TextBox
        Friend WithEvents Label7 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label4 As IntegraMenuUserC.uscLabel
        Friend WithEvents Label3 As IntegraMenuUserC.uscLabel
        Friend WithEvents grdCompanies As GroupBox
        Friend WithEvents VerCreditCup As CheckBox
        Friend WithEvents txtNit As TextBox
        Friend WithEvents Label2 As IntegraMenuUserC.uscLabel
        Friend WithEvents chkOrderonwatch As CheckBox
        Friend WithEvents chkEmployeeID As CheckBox
        Friend WithEvents chkReasonCode As CheckBox
        Friend WithEvents chkHCenterCost As CheckBox
        Friend WithEvents txtThirdVigency As TextBox
        Friend WithEvents txtSecondVigency As TextBox
        Friend WithEvents txtFirstVigency As TextBox
        Friend WithEvents lblThirdVigency As IntegraMenuUserC.uscLabel
        Friend WithEvents lblSecondVigency As IntegraMenuUserC.uscLabel
        Friend WithEvents lblFirstVigency As IntegraMenuUserC.uscLabel
        Friend WithEvents Label9 As IntegraMenuUserC.uscLabel

        Private Sub cmdSearchSalesMan_Click(sender As Object, e As EventArgs) Handles cmdSearchSalesMan.Click
            Dim objFormSerachCustomer As New frmCustomerSearch

            objFormSerachCustomer.ThirdPartyTypeID = 4
            objFormSerachCustomer.LastName = True

            objFormSerachCustomer.ShowDialog()

            If objFormSerachCustomer.OK = True Then
                mintSalesManID = objFormSerachCustomer.EmployeeID
                Me.txtSalesMan.Text = objFormSerachCustomer.ThirdPartyName
            Else
                mintSalesManID = 0
                Me.txtSalesMan.Text = ""
            End If

            objFormSerachCustomer = Nothing
        End Sub

        Private Sub cmdSearchAgent_Click(sender As Object, e As EventArgs) Handles cmdSearchAgent.Click
            Dim objFormSerachCustomer As New frmCustomerSearch

            objFormSerachCustomer.ThirdPartyTypeID = 3
            objFormSerachCustomer.LastName = True

            objFormSerachCustomer.ShowDialog()

            If objFormSerachCustomer.OK = True Then
                mintAgentID = objFormSerachCustomer.EmployeeID
                Me.txtAgent.Text = objFormSerachCustomer.ThirdPartyName
            Else
                mintAgentID = 0
                Me.txtSalesMan.Text = ""
            End If

            objFormSerachCustomer = Nothing
        End Sub
    End Class

End Namespace
