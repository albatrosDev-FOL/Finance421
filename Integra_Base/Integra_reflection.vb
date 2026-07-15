Imports System.Reflection
Imports System.Configuration
Imports System.IO


Namespace Integra_Base
    Public Class Integra_reflection
#Region " Variables de Modulo"
        Private mParent As System.Windows.Forms.Form
        Private MCORNER As New Drawing.Point
        Private mAssembly As String
        Private mNamespaceA As String
        Private mForm As String
        Private mEmployeeTypeID As Integer
        Private mTableName As TableNameEnum
        Private mFormName As String
        Private mPermitirEditar As Boolean
        Private mControlImp As Boolean
        Private mImpManual As Boolean
        Private mcheckVisible As Boolean
        Private mCheckChecked As Boolean
        Private mintConceptID As Integer
        Private mblnTesoreria As Boolean
        Private blnTesoreria As Boolean
        Private mintThirdPartyTypeID As Integer
        Private intTipo As Integer
        Private TravelAgencyBranches As Collection
#End Region
#Region " Enumeradores"
        Public Enum TableNameEnum
            AirClasses
            PaymentCardClasses
            Banks
            BankingNetworks
            Destinations
            GDS
            BankAccountsTypes
            ThirdPartyTypes
            IVA
            GroupsOfAgencies
            Ciudades
            Paises
            Aeropuertos
            CaracteristicasCtasContables
            ActividadesEconomicas
            SalesType
            Impuestos
            TaxPayerType
            Zones
            ConfiguracionFEE
            RangosAnalisisCartera
            CustomerType
            CustomerGroup
            CodigosDANE
        End Enum
#End Region
#Region " Propiedades"
        Public Property Parent As System.Windows.Forms.Form
            Get
                Return mParent
            End Get
            Set(value As System.Windows.Forms.Form)
                mParent = value
            End Set
        End Property

        Public Property Assembly As String
            Get
                Return mAssembly
            End Get
            Set(value As String)
                mAssembly = value
            End Set
        End Property
        Public Property mNamespace As String
            Get
                Return mNamespaceA
            End Get
            Set(value As String)
                mNamespaceA = value
            End Set
        End Property
        Public Property FormA As String
            Get
                Return mForm
            End Get
            Set(value As String)
                mForm = value
            End Set
        End Property
        'For Employees
        Public Property EmployeeTypeID As Integer
            Get
                Return mEmployeeTypeID
            End Get
            Set(value As Integer)
                mEmployeeTypeID = value
            End Set
        End Property
        'For Basic Tables
        Public Property TableName As TableNameEnum
            Get
                Return mTableName
            End Get
            Set(value As TableNameEnum)
                mTableName = value
            End Set
        End Property
        Public Property FormName As String
            Get
                Return mFormName
            End Get
            Set(value As String)
                mFormName = value
            End Set
        End Property
        'For Invoice
        Public Property PermitirEditar As Boolean
            Get
                Return mPermitirEditar
            End Get
            Set(value As Boolean)
                mPermitirEditar = value
            End Set
        End Property
        Public Property ControlImp As Boolean
            Get
                Return mControlImp
            End Get
            Set(value As Boolean)
                mControlImp = value
            End Set
        End Property
        Public Property impManual() As Boolean
            Get
                Return mImpManual
            End Get
            Set(ByVal Value As Boolean)
                mImpManual = Value
            End Set
        End Property
        'For Vouchers
        Public Property checkVisible() As Boolean
            Get
                Return mcheckVisible
            End Get
            Set(ByVal Value As Boolean)
                mcheckVisible = Value
            End Set
        End Property
        Public Property CheckChecked() As Boolean
            Get
                Return mCheckChecked
            End Get
            Set(ByVal Value As Boolean)
                mCheckChecked = Value
            End Set
        End Property
        'For Deposits
        Public Property ConceptID() As Integer
            Get
                Return mintConceptID
            End Get
            Set(ByVal Value As Integer)
                mintConceptID = Value
            End Set
        End Property
        'For Egresos
        Public Property EsTesoreria As Boolean
            Get
                Return mblnTesoreria
            End Get
            Set(value As Boolean)
                mblnTesoreria = value
            End Set
        End Property
        'For Notes of Treasury
        Public Property Tesoreria() As Boolean
            Get
                Return blnTesoreria
            End Get
            Set(ByVal Value As Boolean)
                blnTesoreria = Value
            End Set
        End Property
        'For Cartera
        Public Property ThirdPartyTypeID() As Integer
            Get
                Return mintThirdPartyTypeID
            End Get
            Set(ByVal Value As Integer)
                mintThirdPartyTypeID = Value
            End Set
        End Property
        'For Reports-Cartera
        Public Property Tipo() As Integer
            Get
                Return intTipo
            End Get
            Set(ByVal Value As Integer)
                intTipo = Value
            End Set
        End Property
        Public Property mTravelAgencyBranches As Collection
            Get
                Return TravelAgencyBranches
            End Get
            Set(value As Collection)
                TravelAgencyBranches = value
            End Set
        End Property

#End Region
#Region " Metodos"
        Public Sub CreateInstance()
            Try
                MCORNER = New Drawing.Point(0, 0)
                Dim TheAssembly As System.Reflection.Assembly
                Dim PathDlls As String
                PathDlls = Directory.GetCurrentDirectory()
                TheAssembly = System.Reflection.Assembly.LoadFile(PathDlls & Me.mAssembly)
                Dim frmForm As System.Windows.Forms.Form = CType(TheAssembly.CreateInstance(Me.mNamespaceA & "." & Me.mForm), System.Windows.Forms.Form)
                frmForm.MdiParent = mParent
                frmForm.Location = MCORNER
                Dim strObjet As String = Me.mNamespaceA & "." & Me.mForm
                Select Case strObjet
                    Case "Administration.Administration.frmEmployees"
                        Dim propType As System.Reflection.PropertyInfo
                        propType = frmForm.GetType().GetProperty("EmployeeTypeID")
                        propType.SetValue(frmForm, mEmployeeTypeID, Nothing)
                    Case "Administration.Administration.frmThirdParties"
                        Dim propType As System.Reflection.PropertyInfo
                        propType = frmForm.GetType().GetProperty("EmployeeTypeID")
                        propType.SetValue(frmForm, mEmployeeTypeID, Nothing)
                    Case "Administration.Administration.frmEmployeesOne"
                        Dim propType As System.Reflection.PropertyInfo
                        propType = frmForm.GetType().GetProperty("EmployeeTypeID")
                        propType.SetValue(frmForm, mEmployeeTypeID, Nothing)
                    Case "Administration.Administration.frmBasicTable"
                        Dim propTableName As System.Reflection.PropertyInfo
                        propTableName = frmForm.GetType().GetProperty("TableName")
                        propTableName.SetValue(frmForm, mTableName.ToString, Nothing)
                        Dim propFormName As System.Reflection.PropertyInfo
                        propFormName = frmForm.GetType().GetProperty("FormName")
                        propFormName.SetValue(frmForm, FormName.ToString, Nothing)
                    Case "Billing_IO.Billing_IO.frmInvoice"
                        Dim propInvoicePermitirEditar As System.Reflection.PropertyInfo
                        propInvoicePermitirEditar = frmForm.GetType().GetProperty("PermitirEditar")
                        propInvoicePermitirEditar.SetValue(frmForm, PermitirEditar, Nothing)

                        Dim propInvoiceControlImp As System.Reflection.PropertyInfo
                        propInvoiceControlImp = frmForm.GetType().GetProperty("ControlImp")
                        propInvoiceControlImp.SetValue(frmForm, ControlImp, Nothing)

                        Dim propNotesImpManual As System.Reflection.PropertyInfo
                        propNotesImpManual = frmForm.GetType().GetProperty("impManual")
                        propNotesImpManual.SetValue(frmForm, mImpManual, Nothing)
                    Case "Notes.Notes.frmNotes"
                        Dim propNotesImpManual As System.Reflection.PropertyInfo
                        propNotesImpManual = frmForm.GetType().GetProperty("impManual")
                        propNotesImpManual.SetValue(frmForm, mImpManual, Nothing)
                        Dim propInvoiceControlImp As System.Reflection.PropertyInfo
                        propInvoiceControlImp = frmForm.GetType().GetProperty("ControlImp")
                        propInvoiceControlImp.SetValue(frmForm, ControlImp, Nothing)
                    Case "Notes.Notes.OtherNotesD"
                        Dim propNotesImpManual As System.Reflection.PropertyInfo
                        propNotesImpManual = frmForm.GetType().GetProperty("impManual")
                        propNotesImpManual.SetValue(frmForm, mImpManual, Nothing)
                        Dim propInvoiceControlImp As System.Reflection.PropertyInfo
                        propInvoiceControlImp = frmForm.GetType().GetProperty("ControlImp")
                        propInvoiceControlImp.SetValue(frmForm, ControlImp, Nothing)
                    Case "Reports.Reports.frmPrintVoucher"
                        Dim propVoucherImpManual As System.Reflection.PropertyInfo
                        propVoucherImpManual = frmForm.GetType().GetProperty("impManual")
                        propVoucherImpManual.SetValue(frmForm, mImpManual, Nothing)
                        Dim propVoucherControlImp As System.Reflection.PropertyInfo
                        propVoucherControlImp = frmForm.GetType().GetProperty("ControlImp")
                        propVoucherControlImp.SetValue(frmForm, ControlImp, Nothing)
                        Dim propcheckVisible As System.Reflection.PropertyInfo
                        propcheckVisible = frmForm.GetType().GetProperty("checkVisible")
                        propcheckVisible.SetValue(frmForm, mcheckVisible, Nothing)
                        Dim propCheckChecked As System.Reflection.PropertyInfo
                        propCheckChecked = frmForm.GetType().GetProperty("CheckChecked")
                        propCheckChecked.SetValue(frmForm, mCheckChecked, Nothing)
                    Case "Treasury_IO.Treasury_IO.frmDepositToCustomer"
                        Dim propType As System.Reflection.PropertyInfo
                        propType = frmForm.GetType().GetProperty("ConceptID")
                        propType.SetValue(frmForm, mintConceptID, Nothing)
                    Case "Treasury_IO.Treasury_IO.frmDepositToSupplier"
                        Dim propType As System.Reflection.PropertyInfo
                        propType = frmForm.GetType().GetProperty("ConceptID")
                        propType.SetValue(frmForm, mintConceptID, Nothing)

                    Case "NewTreasury.NewTreasury.frmPagoTercero"
                        Dim propType As System.Reflection.PropertyInfo
                        propType = frmForm.GetType().GetProperty("EsTesoreria")
                        propType.SetValue(frmForm, mblnTesoreria, Nothing)

                    Case "NewTreasury.NewTreasury.frmNotaTesoreria"
                        Dim propEsTesoreria As System.Reflection.PropertyInfo
                        propEsTesoreria = frmForm.GetType().GetProperty("EsTesoreria")
                        propEsTesoreria.SetValue(frmForm, mblnTesoreria, Nothing)

                        Dim propTesoreria As System.Reflection.PropertyInfo
                        propTesoreria = frmForm.GetType().GetProperty("Tesoreria")
                        propTesoreria.SetValue(frmForm, blnTesoreria, Nothing)
                    Case "Treasury_IO.Treasury_IO.frmRC"
                        Dim propRCControlImp As System.Reflection.PropertyInfo
                        propRCControlImp = frmForm.GetType().GetProperty("ControlImp")
                        propRCControlImp.SetValue(frmForm, ControlImp, Nothing)

                        Dim propVoucherImpManual As System.Reflection.PropertyInfo
                        propVoucherImpManual = frmForm.GetType().GetProperty("impManual")
                        propVoucherImpManual.SetValue(frmForm, mImpManual, Nothing)

                    Case "PortafolioManagement.PortafolioManagement.frmPortfolio"
                        Dim propThirdPartyID As System.Reflection.PropertyInfo
                        propThirdPartyID = frmForm.GetType().GetProperty("ThirdPartyTypeID")
                        propThirdPartyID.SetValue(frmForm, mintThirdPartyTypeID, Nothing)

                    Case "Reports.Reports.frmInformationOfPortfolio"
                        Dim propTipo As System.Reflection.PropertyInfo
                        propTipo = frmForm.GetType().GetProperty("Tipo")
                        propTipo.SetValue(frmForm, intTipo, Nothing)

                    Case "Treasury_IO.Treasury_IO.frmNumberDeposit"
                        Dim propThirdPartyID As System.Reflection.PropertyInfo
                        propThirdPartyID = frmForm.GetType().GetProperty("ThirdPartyID")
                        propThirdPartyID.SetValue(frmForm, mintThirdPartyTypeID, Nothing)
                    Case "Treasury_IO.Treasury_IO.frmDepositThirdParty"
                        Dim propThirdPartyID As System.Reflection.PropertyInfo
                        propThirdPartyID = frmForm.GetType().GetProperty("ThirdPartyID")
                        propThirdPartyID.SetValue(frmForm, mintThirdPartyTypeID, Nothing)

                    Case "Billing_IO.Billing_IO.frmSalesResume"
                        Dim propTravelAgencyBranches As System.Reflection.PropertyInfo
                        propTravelAgencyBranches = frmForm.GetType().GetProperty("mTravelAgencyBranches")
                        propTravelAgencyBranches.SetValue(frmForm, TravelAgencyBranches, Nothing)


                    Case "Reports.Reports.frmPrintVoucher"
                        Dim propRCControlImp As System.Reflection.PropertyInfo
                        propRCControlImp = frmForm.GetType().GetProperty("ControlImp")
                        propRCControlImp.SetValue(frmForm, ControlImp, Nothing)

                        Dim propVoucherImpManual As System.Reflection.PropertyInfo
                        propVoucherImpManual = frmForm.GetType().GetProperty("impManual")
                        propVoucherImpManual.SetValue(frmForm, mImpManual, Nothing)

                End Select
                frmForm.Show()
            Catch ex As Exception
                MsgBox(ex.Message)
                MsgBox(ex.StackTrace)
                MsgBox(ex.InnerException.ToString())
            End Try

        End Sub
        'Public Sub CreateInstanceFactura()
        '    Try
        '        MCORNER = New Drawing.Point(0, 0)

        '        Dim TheAssembly As System.Reflection.Assembly
        '        Dim PathDlls As String
        '        PathDlls = ConfigurationManager.AppSettings("PathDlls").ToString()
        '        TheAssembly = System.Reflection.Assembly.LoadFile(PathDlls & Me.mAssembly)



        '        Dim objetodinamico As Object

        '        objetodinamico = TheAssembly.CreateInstance("Billing_IO.Billing_IO.clsInv")


        '        Dim propInvoicePermitirEditar As System.Reflection.PropertyInfo
        '        propInvoicePermitirEditar = objetodinamico.GetType().GetProperty("Parent")
        '        propInvoicePermitirEditar.SetValue(objetodinamico, mParent, Nothing)






        '    Catch ex As Exception
        '        MsgBox(ex.Message)
        '        MsgBox(ex.StackTrace)
        '    End Try

        'End Sub
#End Region






    End Class
End Namespace

