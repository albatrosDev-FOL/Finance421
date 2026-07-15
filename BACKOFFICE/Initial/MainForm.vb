Imports System
Imports System.Windows.Forms
Imports PUser
Imports System.Threading
Namespace Backoffice
    Public Class frmMain
        Inherits IntegraMenuUserC.IntegraForm
#Region " Variables de Modulo"
        Public Event ToolClick(ByVal e As System.Windows.Forms.ToolBarButtonClickEventArgs)
        Public blnStatistics As Boolean
        Private CORNER As New Drawing.Point(0, 0)
        Private mPollInterval As String
        Private mUpdateUrl As String
        Private mDownloadRetryAttempts As Integer
    Friend WithEvents mnuUserBD As System.Windows.Forms.MenuItem
    Friend WithEvents mnuChangePasswordUser As System.Windows.Forms.MenuItem
        Friend WithEvents mnuResolutionChangeAgencyBranch As System.Windows.Forms.MenuItem
        Friend WithEvents mnuFEEConfiguration As System.Windows.Forms.MenuItem
        Friend WithEvents mnuMAC As System.Windows.Forms.MenuItem
        Friend WithEvents mnuConALKOSTO As System.Windows.Forms.MenuItem
        Friend WithEvents MnuResolucionFE As MenuItem
        Private objRef As Integra_Base.Integra_Base.Integra_reflection
#End Region
#Region " Propiedades"
        Public Property PollInterval As String
            Get
                Return mPollInterval
            End Get
            Set(value As String)
                mPollInterval = value
                Me.AppUpdater1.Poller.PollInterval = mPollInterval
            End Set
        End Property

        Public Property UpdateUrl As String
            Get
                Return mUpdateUrl
            End Get
            Set(value As String)
                mUpdateUrl = value
                Me.AppUpdater1.UpdateUrl = mUpdateUrl
            End Set
        End Property
        Public Property DownloadRetryAttempts As Integer
            Get
                Return mDownloadRetryAttempts
            End Get
            Set(value As Integer)
                mDownloadRetryAttempts = value
                Me.AppUpdater1.Downloader.DownloadRetryAttempts = mDownloadRetryAttempts
            End Set
        End Property
#End Region
#Region " Windows Form Designer generated code "

        Public Sub New()
            MyBase.New()

            'This call is required by the Windows Form Designer.
            InitializeComponent()

            'Add any initialization after the InitializeComponent() call

        End Sub

        'Form overrides dispose to clean up the component list.
        Protected Overloads Overrides Sub Dispose(ByVal disposing As Boolean)
            If disposing Then
                If Not (components Is Nothing) Then
                    components.Dispose()
                End If
            End If
            MyBase.Dispose(disposing)
        End Sub

        'Required by the Windows Form Designer
        Private components As System.ComponentModel.IContainer

        'NOTE: The following procedure is required by the Windows Form Designer
        'It can be modified using the Windows Form Designer.  
        'Do not modify it using the code editor.
        Friend WithEvents mnuMain As System.Windows.Forms.MainMenu
        Friend WithEvents mnuHelp As System.Windows.Forms.MenuItem
        Friend WithEvents mnuWindow As System.Windows.Forms.MenuItem
        Friend WithEvents mnuCascade As System.Windows.Forms.MenuItem
        Friend WithEvents mnuTileVertical As System.Windows.Forms.MenuItem
        Friend WithEvents mnuTileHorizontal As System.Windows.Forms.MenuItem
        Friend WithEvents mnuView As System.Windows.Forms.MenuItem
        Friend WithEvents mnuStatusBar As System.Windows.Forms.MenuItem
        Friend WithEvents nmuEmployees As System.Windows.Forms.MenuItem
        Friend WithEvents nmuClients As System.Windows.Forms.MenuItem
        Friend WithEvents nmuStock As System.Windows.Forms.MenuItem
        Friend WithEvents nmuProducts As System.Windows.Forms.MenuItem
        Friend WithEvents nmuBasicTables As System.Windows.Forms.MenuItem
        Friend WithEvents nmuAirClasses As System.Windows.Forms.MenuItem
        Friend WithEvents nmuCreditCards As System.Windows.Forms.MenuItem
        Friend WithEvents nmuAgents As System.Windows.Forms.MenuItem
        Friend WithEvents nmuTeller As System.Windows.Forms.MenuItem
        Friend WithEvents nmuDestinations As System.Windows.Forms.MenuItem
        Friend WithEvents nmuBanks As System.Windows.Forms.MenuItem
        Friend WithEvents nmuBankingNetworks As System.Windows.Forms.MenuItem
        Friend WithEvents nmuSuppliers As System.Windows.Forms.MenuItem
        Friend WithEvents nmuGDS As System.Windows.Forms.MenuItem
        Friend WithEvents nmuAccountTypes As System.Windows.Forms.MenuItem
        Friend WithEvents nmuThirdPartyTypes As System.Windows.Forms.MenuItem
        Friend WithEvents nmuIVA As System.Windows.Forms.MenuItem
        Friend WithEvents mnuAdministrator As System.Windows.Forms.MenuItem
        Friend WithEvents stbUsuario As System.Windows.Forms.StatusBarPanel
        Friend WithEvents stbError As System.Windows.Forms.StatusBarPanel
        Friend WithEvents nmuCities As System.Windows.Forms.MenuItem
        Friend WithEvents nmuCountries As System.Windows.Forms.MenuItem
        Friend WithEvents nmuAirPorts As System.Windows.Forms.MenuItem
        Friend WithEvents mnuCustomer As System.Windows.Forms.MenuItem
        Friend WithEvents mnuAccountCharacteristics As System.Windows.Forms.MenuItem
        Friend WithEvents mnuEconomicActivities As System.Windows.Forms.MenuItem
        Friend WithEvents sbarControl As System.Windows.Forms.StatusBar
        Friend WithEvents imgListToolBar As System.Windows.Forms.ImageList
        Public WithEvents tlbcmdFirst As System.Windows.Forms.ToolBarButton
        Public WithEvents tlbcmdPrevius As System.Windows.Forms.ToolBarButton
        Public WithEvents tlbcmdNext As System.Windows.Forms.ToolBarButton
        Public WithEvents tlbcmdul As System.Windows.Forms.ToolBarButton
        Public WithEvents tlbcmdNew As System.Windows.Forms.ToolBarButton
        Public WithEvents tlbcmdEdit As System.Windows.Forms.ToolBarButton
        Public WithEvents tlbcmdSave As System.Windows.Forms.ToolBarButton
        Public WithEvents tlbPrincipal As System.Windows.Forms.ToolBar
        Friend WithEvents tblcmdSearch As System.Windows.Forms.ToolBarButton
        Friend WithEvents tlbcmdExit As System.Windows.Forms.ToolBarButton
        Friend WithEvents mnuProduct As System.Windows.Forms.MenuItem
        Friend WithEvents mnuSubProduct As System.Windows.Forms.MenuItem
        Friend WithEvents mnuAdmoTreasury As System.Windows.Forms.MenuItem
        Friend WithEvents mnuBankingAccounts As System.Windows.Forms.MenuItem
        Friend WithEvents mnuStochCheck As System.Windows.Forms.MenuItem
        Friend WithEvents tblcmdDeshacer As System.Windows.Forms.ToolBarButton
        Friend WithEvents tlbDelete As System.Windows.Forms.ToolBarButton
        Friend WithEvents mnuSalesType As System.Windows.Forms.MenuItem
        Friend WithEvents mnuTaxes As System.Windows.Forms.MenuItem
        Friend WithEvents mnuConcepts As System.Windows.Forms.MenuItem
        Friend WithEvents mnuTreasury As System.Windows.Forms.MenuItem
        Friend WithEvents mnuWithdrawal As System.Windows.Forms.MenuItem
        Friend WithEvents mnuLogAuditoria As System.Windows.Forms.MenuItem
        Friend WithEvents mnuAccountingDocuments As System.Windows.Forms.MenuItem
        Friend WithEvents mnuCountableAdministrator As System.Windows.Forms.MenuItem
        Friend WithEvents mnuCompanies As System.Windows.Forms.MenuItem
        Friend WithEvents mnuCostCenter As System.Windows.Forms.MenuItem
        Friend WithEvents mnuAlternatingCodes As System.Windows.Forms.MenuItem
        Friend WithEvents mnuTransactions1 As System.Windows.Forms.MenuItem
        Friend WithEvents mnuAccounts As System.Windows.Forms.MenuItem
        Friend WithEvents mnuInvoice As System.Windows.Forms.MenuItem
        Friend WithEvents mnuAccounting As System.Windows.Forms.MenuItem
        Friend WithEvents mnuMovement As System.Windows.Forms.MenuItem
        Friend WithEvents nmuCustomerDeposits As System.Windows.Forms.MenuItem
        Friend WithEvents nmuSupplierDeposits As System.Windows.Forms.MenuItem
        Friend WithEvents mnuCommision As System.Windows.Forms.MenuItem
        Friend WithEvents mnuNC As System.Windows.Forms.MenuItem
        Friend WithEvents mnuND As System.Windows.Forms.MenuItem
        Friend WithEvents mnuBankingTransfer As System.Windows.Forms.MenuItem
        Friend WithEvents mnuAccountsPayable As System.Windows.Forms.MenuItem
        Friend WithEvents mnuAccountsPayable2 As System.Windows.Forms.MenuItem
        Friend WithEvents mnuBillsSuppliers As System.Windows.Forms.MenuItem
        Friend WithEvents mnuSupportDocument As System.Windows.Forms.MenuItem
        Friend WithEvents mnuReports As System.Windows.Forms.MenuItem
        Friend WithEvents mnuAccountingReports As System.Windows.Forms.MenuItem
        Friend WithEvents mnuOficials As System.Windows.Forms.MenuItem
        Friend WithEvents mnuDiaryBook As System.Windows.Forms.MenuItem
        Friend WithEvents mnuAuxiliarBook As System.Windows.Forms.MenuItem
        Friend WithEvents mnuRC As System.Windows.Forms.MenuItem
        Friend WithEvents mnuPortofolio As System.Windows.Forms.MenuItem
        Friend WithEvents mnuCustomerPortofolio As System.Windows.Forms.MenuItem
        Friend WithEvents mnuSupplierPortofolio As System.Windows.Forms.MenuItem
        Friend WithEvents mnuUser As System.Windows.Forms.MenuItem
        Friend WithEvents mnuFixedTransaction As System.Windows.Forms.MenuItem
        Friend WithEvents mnuRegistries As System.Windows.Forms.MenuItem
        Friend WithEvents mnuInflation As System.Windows.Forms.MenuItem
        Friend WithEvents mnuGreaterBook As System.Windows.Forms.MenuItem
        Friend WithEvents mnuSubProductsSupplier As System.Windows.Forms.MenuItem
        Friend WithEvents mnuConsecutiveOfDocuments As System.Windows.Forms.MenuItem
        Friend WithEvents mnuReportPortofolio As System.Windows.Forms.MenuItem
        Friend WithEvents mnuAnalisisPortofolio As System.Windows.Forms.MenuItem
        Friend WithEvents mnuCustomerAnalis As System.Windows.Forms.MenuItem
        Friend WithEvents mnuSupplierAnalis As System.Windows.Forms.MenuItem
        Friend WithEvents mnuNotesCR As System.Windows.Forms.MenuItem
        Friend WithEvents mnuNotesDB As System.Windows.Forms.MenuItem
        Friend WithEvents mnuBalanceAndPyG As System.Windows.Forms.MenuItem
        Friend WithEvents mnuInitialCountableBalances As System.Windows.Forms.MenuItem
        Friend WithEvents mnuTreasuryReports1 As System.Windows.Forms.MenuItem
        Friend WithEvents mnuBanks As System.Windows.Forms.MenuItem
        Friend WithEvents mnuPaymentOfSupplier As System.Windows.Forms.MenuItem
        Friend WithEvents mnuIssueRC As System.Windows.Forms.MenuItem
        Friend WithEvents mnuCashMovement As System.Windows.Forms.MenuItem
        Friend WithEvents mnuChargeNotes As System.Windows.Forms.MenuItem
        Friend WithEvents mnuBillinClosing As System.Windows.Forms.MenuItem
        Friend WithEvents mnuTaxPayerType As System.Windows.Forms.MenuItem
        Friend WithEvents mnuReportStockTicket As System.Windows.Forms.MenuItem
        Friend WithEvents mnuControlOfTicketDeliveries As System.Windows.Forms.MenuItem
        Friend WithEvents mnuEstadodecta As System.Windows.Forms.MenuItem
        Friend WithEvents mnuCalculateCommissions As System.Windows.Forms.MenuItem
        Friend WithEvents mnuPaymentModified As System.Windows.Forms.MenuItem
        Friend WithEvents mnuBillReferences As System.Windows.Forms.MenuItem
        Friend WithEvents mnuRT As System.Windows.Forms.MenuItem
        Friend WithEvents mnuTicketCancellation As System.Windows.Forms.MenuItem
        Friend WithEvents mnuEmployeeAdministrator As System.Windows.Forms.MenuItem
        Friend WithEvents mnuBanksBalance As System.Windows.Forms.MenuItem
        Friend WithEvents mnuAuxiliarBankingBook As System.Windows.Forms.MenuItem
        Friend WithEvents mnuBalances As System.Windows.Forms.MenuItem
        Friend WithEvents mnu_TRM As System.Windows.Forms.MenuItem
        Friend WithEvents mnuSalesBudget As System.Windows.Forms.MenuItem
        Friend WithEvents mnuChecksPrinting As System.Windows.Forms.MenuItem
        Friend WithEvents mnuConfSabre As System.Windows.Forms.MenuItem
        Friend WithEvents mnuTreasuryClosing As System.Windows.Forms.MenuItem
        Friend WithEvents mnuRol As System.Windows.Forms.MenuItem
        Friend WithEvents mnuStockSpecial As System.Windows.Forms.MenuItem
        Friend WithEvents mnuSales As System.Windows.Forms.MenuItem
        Friend WithEvents mnuReferences As System.Windows.Forms.MenuItem
        Friend WithEvents MNUCODDIAN As System.Windows.Forms.MenuItem
        Friend WithEvents mnuConfigDian As System.Windows.Forms.MenuItem
        Friend WithEvents mnuGeneraDian As System.Windows.Forms.MenuItem
        Friend WithEvents stbVersion As System.Windows.Forms.StatusBarPanel
        Friend WithEvents stbInicioSesion As System.Windows.Forms.StatusBarPanel
        Friend WithEvents AppUpdater1 As Microsoft.Samples.AppUpdater.AppUpdater
        Friend WithEvents mnuAnnulledTickets As System.Windows.Forms.MenuItem
        Friend WithEvents mnuExtractMovement As System.Windows.Forms.MenuItem
        Friend WithEvents mnuPeriodo As System.Windows.Forms.MenuItem
        Friend WithEvents mnucierre As System.Windows.Forms.MenuItem
        Friend WithEvents mnuCancela As System.Windows.Forms.MenuItem
        Friend WithEvents mnuThirdParties As System.Windows.Forms.MenuItem
        Friend WithEvents mnuModifyIdentification As System.Windows.Forms.MenuItem
        Friend WithEvents mnuZones As System.Windows.Forms.MenuItem
        Friend WithEvents mnuRangoCartera As System.Windows.Forms.MenuItem
        Friend WithEvents mnuOperaConta As System.Windows.Forms.MenuItem
        Friend WithEvents mnuIvaRetencion As System.Windows.Forms.MenuItem
        Friend WithEvents mnuRetencion As System.Windows.Forms.MenuItem
        Friend WithEvents mnuCenCosto As System.Windows.Forms.MenuItem
        Friend WithEvents mnuAlterno As System.Windows.Forms.MenuItem
        Friend WithEvents mnuCalInflation As System.Windows.Forms.MenuItem
        Friend WithEvents mnuDeposit As System.Windows.Forms.MenuItem
        Friend WithEvents mnuReportDepositNumberCustomer As System.Windows.Forms.MenuItem
        Friend WithEvents mnuDepositMovementCustomer As System.Windows.Forms.MenuItem
        Friend WithEvents mnuDepositNumberSupplier As System.Windows.Forms.MenuItem
        Friend WithEvents mnuDepositMovementSupplier As System.Windows.Forms.MenuItem
        Friend WithEvents mnuCartofiel As System.Windows.Forms.MenuItem
        Friend WithEvents mnuChangeCom As System.Windows.Forms.MenuItem
        Friend WithEvents MnuBranches As System.Windows.Forms.MenuItem
        Friend WithEvents mnuCustomerbyCCenter As System.Windows.Forms.MenuItem
        Friend WithEvents MenuItem1 As System.Windows.Forms.MenuItem
        Friend WithEvents mnuRevisaTkt As System.Windows.Forms.MenuItem
        Friend WithEvents mnuChangeSalesMan As System.Windows.Forms.MenuItem
        Friend WithEvents mnu_lista As System.Windows.Forms.MenuItem
        Friend WithEvents mnuCountableBudget As System.Windows.Forms.MenuItem
        Friend WithEvents mnuCountableBudgetReport As System.Windows.Forms.MenuItem
        Friend WithEvents mnuNumOfi As System.Windows.Forms.MenuItem
        Friend WithEvents mnuNoSoldTicket As System.Windows.Forms.MenuItem
        Friend WithEvents mnuManualC As System.Windows.Forms.MenuItem
        Friend WithEvents mnuEgreTarCred As System.Windows.Forms.MenuItem
        Friend WithEvents mnuTreasuryC As System.Windows.Forms.MenuItem
        Friend WithEvents mnuLostAndUtilityAccounts As System.Windows.Forms.MenuItem
        Friend WithEvents mnuReportCXP As System.Windows.Forms.MenuItem
        Friend WithEvents mnuAbout As System.Windows.Forms.MenuItem
        Friend WithEvents mnuNoteSuppliers As System.Windows.Forms.MenuItem
        Friend WithEvents mnuNotesDebit As System.Windows.Forms.MenuItem
        Friend WithEvents MnuRptRotacionCartera As System.Windows.Forms.MenuItem
        Friend WithEvents mnuSaldosTiquete As System.Windows.Forms.MenuItem
        Friend WithEvents mnuDepositDevolution As System.Windows.Forms.MenuItem
        Friend WithEvents mnuReportsDocuments As System.Windows.Forms.MenuItem
        Friend WithEvents ReThirdParty As System.Windows.Forms.MenuItem
        Friend WithEvents mnu_interface As System.Windows.Forms.MenuItem
        Friend WithEvents mnu_SalesInterface As System.Windows.Forms.MenuItem
        Friend WithEvents MnuAcountState As System.Windows.Forms.MenuItem
        Friend WithEvents MnuRelogin As System.Windows.Forms.MenuItem
        Friend WithEvents MenuItem4 As System.Windows.Forms.MenuItem
        Friend WithEvents MenuItem2 As System.Windows.Forms.MenuItem
        Friend WithEvents MnuAutomaticConcilation As System.Windows.Forms.MenuItem
        Friend WithEvents mnuProcTo As System.Windows.Forms.MenuItem
        Friend WithEvents mnuCustomerTypes As System.Windows.Forms.MenuItem
        Friend WithEvents mnuCustomerGroups As System.Windows.Forms.MenuItem
        Friend WithEvents mnuImportMov As System.Windows.Forms.MenuItem
        Friend WithEvents mnuAccountMovement As System.Windows.Forms.MenuItem
        Friend WithEvents mnuCambioNit As System.Windows.Forms.MenuItem
        Friend WithEvents mnuPYGByCostCenter As System.Windows.Forms.MenuItem
        Friend WithEvents mnuChangeIataCode As System.Windows.Forms.MenuItem
        Friend WithEvents mnuPrintConciliation As System.Windows.Forms.MenuItem
        Friend WithEvents mnuChangeCustomerByDeposit As System.Windows.Forms.MenuItem
        Friend WithEvents mnuDeposits As System.Windows.Forms.MenuItem
        Friend WithEvents mnuConAer As System.Windows.Forms.MenuItem
        Friend WithEvents mnuChangeSupplier As System.Windows.Forms.MenuItem
        Friend WithEvents mnuComparaPyG As System.Windows.Forms.MenuItem
        Friend WithEvents mnuUnifyThirdParties As System.Windows.Forms.MenuItem
        Friend WithEvents mnuCarVenMes As System.Windows.Forms.MenuItem
        Friend WithEvents mnuPlanIncentivo As System.Windows.Forms.MenuItem
        Friend WithEvents mnuEmployeesIncentives As System.Windows.Forms.MenuItem
        Friend WithEvents mnuRevTkt As System.Windows.Forms.MenuItem
        Friend WithEvents mnuVentas As System.Windows.Forms.MenuItem
        Friend WithEvents mnuRepCliente As System.Windows.Forms.MenuItem
        Friend WithEvents mnuEstadistica As System.Windows.Forms.MenuItem
        Friend WithEvents mnuControl As System.Windows.Forms.MenuItem
        Friend WithEvents mnuRepProvee As System.Windows.Forms.MenuItem
        Friend WithEvents mnuRepVendedor As System.Windows.Forms.MenuItem
        Friend WithEvents mnuDocImprime As System.Windows.Forms.MenuItem
        Friend WithEvents mnuGenPlano As System.Windows.Forms.MenuItem
        Friend WithEvents mnuRanking As System.Windows.Forms.MenuItem
        Friend WithEvents mnuClientEmpleado As System.Windows.Forms.MenuItem
        Friend WithEvents mnuClientProdProvee As System.Windows.Forms.MenuItem
        Friend WithEvents mnuVenGrupo As System.Windows.Forms.MenuItem
        Friend WithEvents mnuClienPax As System.Windows.Forms.MenuItem
        Friend WithEvents mnuFacClien As System.Windows.Forms.MenuItem
        Friend WithEvents mnuClientAerRuta As System.Windows.Forms.MenuItem
        Friend WithEvents mnuVenConve As System.Windows.Forms.MenuItem
        Friend WithEvents mnuVenProvVou As System.Windows.Forms.MenuItem
        Friend WithEvents mnuDesSuc As System.Windows.Forms.MenuItem
        Friend WithEvents mnuSucTipVenta As System.Windows.Forms.MenuItem
        Friend WithEvents mnuVenAnuClase As System.Windows.Forms.MenuItem
        Friend WithEvents mnuVenProSer As System.Windows.Forms.MenuItem
        Friend WithEvents mnuVenAerRuta As System.Windows.Forms.MenuItem
        Friend WithEvents mnuPartAer As System.Windows.Forms.MenuItem
        Friend WithEvents mnuDisAerRuta As System.Windows.Forms.MenuItem
        Friend WithEvents mnuCompSuc As System.Windows.Forms.MenuItem
        Friend WithEvents mnuDisDesAer As System.Windows.Forms.MenuItem
        Friend WithEvents mnuMenVenProd As System.Windows.Forms.MenuItem
        Friend WithEvents mnuVenAnuAer As System.Windows.Forms.MenuItem
        Friend WithEvents mnuCompInfDia As System.Windows.Forms.MenuItem
        Friend WithEvents mnuFacSinRec As System.Windows.Forms.MenuItem
        Friend WithEvents mnuDiaOperacion As System.Windows.Forms.MenuItem
        Friend WithEvents mnuExpeEspe As System.Windows.Forms.MenuItem
        Friend WithEvents mnuDebiCredi As System.Windows.Forms.MenuItem
        Friend WithEvents mnuInfFactu As System.Windows.Forms.MenuItem
        Friend WithEvents mnuSopPago As System.Windows.Forms.MenuItem
        Friend WithEvents mnuFacSucur As System.Windows.Forms.MenuItem
        Friend WithEvents mnuFacProveee As System.Windows.Forms.MenuItem
        Friend WithEvents mnuFacOtroProd As System.Windows.Forms.MenuItem
        Friend WithEvents mnuFacSucTipProd As System.Windows.Forms.MenuItem
        Friend WithEvents mnuSucFacSub As System.Windows.Forms.MenuItem
        Friend WithEvents mnuRemRem As System.Windows.Forms.MenuItem
        Friend WithEvents mnuFacProvProdU As System.Windows.Forms.MenuItem
        Friend WithEvents mnuVenDetalle As System.Windows.Forms.MenuItem
        Friend WithEvents mnuCliInacti As System.Windows.Forms.MenuItem
        Friend WithEvents mnuPlanespeTieneE As System.Windows.Forms.MenuItem
        Friend WithEvents mnuBSPRep As System.Windows.Forms.MenuItem
        Friend WithEvents mnuEstCuentAgg As System.Windows.Forms.MenuItem
        Friend WithEvents mnuNacrepAer As System.Windows.Forms.MenuItem
        Friend WithEvents mnuInterAerRep As System.Windows.Forms.MenuItem
        Friend WithEvents mnuNoVenRep As System.Windows.Forms.MenuItem
        Friend WithEvents mnucomAseVenn As System.Windows.Forms.MenuItem
        Friend WithEvents mnuAseVenPresu As System.Windows.Forms.MenuItem
        Friend WithEvents mnuVenAseVen As System.Windows.Forms.MenuItem
        Friend WithEvents mnuAseVenProduc As System.Windows.Forms.MenuItem
        Friend WithEvents mnuVouImpr As System.Windows.Forms.MenuItem
        Friend WithEvents mnuReiFactu As System.Windows.Forms.MenuItem
        Friend WithEvents mnuReiReci As System.Windows.Forms.MenuItem
        Friend WithEvents mnuReimNota As System.Windows.Forms.MenuItem
        Friend WithEvents mnuPlanoVenta As System.Windows.Forms.MenuItem
        Friend WithEvents mnuTA As System.Windows.Forms.MenuItem
        Friend WithEvents mnuControlDiario As System.Windows.Forms.MenuItem
        Friend WithEvents mnuGastoAer As System.Windows.Forms.MenuItem
        Friend WithEvents mnuCustomerSalesTicketsOTher As System.Windows.Forms.MenuItem
        Friend WithEvents mnuCustomerSalesSupplier As System.Windows.Forms.MenuItem
        Friend WithEvents mnuClientCenCost As System.Windows.Forms.MenuItem
        Friend WithEvents mnuPrintVoucherCopia As System.Windows.Forms.MenuItem
        Friend WithEvents mnuReinNotaDeb As System.Windows.Forms.MenuItem
        Friend WithEvents mnucomissionOne As System.Windows.Forms.MenuItem
        Friend WithEvents mnusalesbyemployeOne As System.Windows.Forms.MenuItem
        Friend WithEvents mnuRemuneraCombustible As System.Windows.Forms.MenuItem
        Friend WithEvents mnuCierreOtras As System.Windows.Forms.MenuItem
        Friend WithEvents mnuResumenVentasAerolinea As System.Windows.Forms.MenuItem
        Friend WithEvents mnuEstadisticoVentasExcel As System.Windows.Forms.MenuItem
        Friend WithEvents mnuRptUsersRol As System.Windows.Forms.MenuItem
        Friend WithEvents mnuEstadisticoVentasCliAnual As System.Windows.Forms.MenuItem
        Friend WithEvents mnuInfoAdmon As System.Windows.Forms.MenuItem
        Friend WithEvents MnuConfigurarFEE As System.Windows.Forms.MenuItem
        Friend WithEvents mnuCambioVentaCorporativo As System.Windows.Forms.MenuItem
        Friend WithEvents MnuNotasAboCar As System.Windows.Forms.MenuItem
        Friend WithEvents MnuCodigoDANE As System.Windows.Forms.MenuItem
        Friend WithEvents MnArchivoTxtContable As System.Windows.Forms.MenuItem

        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmMain))
        Me.mnuMain = New System.Windows.Forms.MainMenu(Me.components)
        Me.mnuAdministrator = New System.Windows.Forms.MenuItem()
        Me.mnuConsecutiveOfDocuments = New System.Windows.Forms.MenuItem()
        Me.mnuUser = New System.Windows.Forms.MenuItem()
        Me.mnuConcepts = New System.Windows.Forms.MenuItem()
        Me.nmuEmployees = New System.Windows.Forms.MenuItem()
        Me.nmuAgents = New System.Windows.Forms.MenuItem()
        Me.nmuTeller = New System.Windows.Forms.MenuItem()
        Me.mnuEmployeeAdministrator = New System.Windows.Forms.MenuItem()
        Me.nmuClients = New System.Windows.Forms.MenuItem()
        Me.mnuCustomer = New System.Windows.Forms.MenuItem()
        Me.MnuConfigurarFEE = New System.Windows.Forms.MenuItem()
        Me.nmuSuppliers = New System.Windows.Forms.MenuItem()
        Me.nmuStock = New System.Windows.Forms.MenuItem()
        Me.mnuStockSpecial = New System.Windows.Forms.MenuItem()
        Me.mnuTicketCancellation = New System.Windows.Forms.MenuItem()
        Me.mnuRevTkt = New System.Windows.Forms.MenuItem()
        Me.mnu_TRM = New System.Windows.Forms.MenuItem()
        Me.nmuProducts = New System.Windows.Forms.MenuItem()
        Me.mnuProduct = New System.Windows.Forms.MenuItem()
        Me.mnuSubProduct = New System.Windows.Forms.MenuItem()
        Me.mnuSubProductsSupplier = New System.Windows.Forms.MenuItem()
        Me.mnuPlanIncentivo = New System.Windows.Forms.MenuItem()
        Me.mnuCommision = New System.Windows.Forms.MenuItem()
        Me.mnuCalculateCommissions = New System.Windows.Forms.MenuItem()
        Me.mnuChangeCom = New System.Windows.Forms.MenuItem()
        Me.mnuEmployeesIncentives = New System.Windows.Forms.MenuItem()
        Me.nmuBasicTables = New System.Windows.Forms.MenuItem()
        Me.nmuAirClasses = New System.Windows.Forms.MenuItem()
        Me.nmuCreditCards = New System.Windows.Forms.MenuItem()
        Me.nmuBanks = New System.Windows.Forms.MenuItem()
        Me.nmuBankingNetworks = New System.Windows.Forms.MenuItem()
        Me.nmuDestinations = New System.Windows.Forms.MenuItem()
        Me.nmuGDS = New System.Windows.Forms.MenuItem()
        Me.nmuAccountTypes = New System.Windows.Forms.MenuItem()
        Me.nmuThirdPartyTypes = New System.Windows.Forms.MenuItem()
        Me.nmuIVA = New System.Windows.Forms.MenuItem()
        Me.nmuCities = New System.Windows.Forms.MenuItem()
        Me.nmuCountries = New System.Windows.Forms.MenuItem()
        Me.nmuAirPorts = New System.Windows.Forms.MenuItem()
        Me.mnuAccountCharacteristics = New System.Windows.Forms.MenuItem()
        Me.mnuEconomicActivities = New System.Windows.Forms.MenuItem()
        Me.mnuSalesType = New System.Windows.Forms.MenuItem()
        Me.mnuTaxes = New System.Windows.Forms.MenuItem()
        Me.mnuTaxPayerType = New System.Windows.Forms.MenuItem()
        Me.mnuZones = New System.Windows.Forms.MenuItem()
        Me.mnuFEEConfiguration = New System.Windows.Forms.MenuItem()
        Me.mnuRangoCartera = New System.Windows.Forms.MenuItem()
        Me.mnuCustomerTypes = New System.Windows.Forms.MenuItem()
        Me.mnuCustomerGroups = New System.Windows.Forms.MenuItem()
        Me.MnuCodigoDANE = New System.Windows.Forms.MenuItem()
        Me.mnuMAC = New System.Windows.Forms.MenuItem()
        Me.mnuAdmoTreasury = New System.Windows.Forms.MenuItem()
        Me.mnuBankingAccounts = New System.Windows.Forms.MenuItem()
        Me.mnuStochCheck = New System.Windows.Forms.MenuItem()
        Me.mnuChecksPrinting = New System.Windows.Forms.MenuItem()
        Me.mnuCountableAdministrator = New System.Windows.Forms.MenuItem()
        Me.mnuCompanies = New System.Windows.Forms.MenuItem()
        Me.mnuAccountingDocuments = New System.Windows.Forms.MenuItem()
        Me.mnuCostCenter = New System.Windows.Forms.MenuItem()
        Me.mnuAlternatingCodes = New System.Windows.Forms.MenuItem()
        Me.mnuTransactions1 = New System.Windows.Forms.MenuItem()
        Me.mnuAccounts = New System.Windows.Forms.MenuItem()
        Me.mnuFixedTransaction = New System.Windows.Forms.MenuItem()
        Me.mnuRegistries = New System.Windows.Forms.MenuItem()
        Me.mnuInflation = New System.Windows.Forms.MenuItem()
        Me.mnuInitialCountableBalances = New System.Windows.Forms.MenuItem()
        Me.mnuCountableBudget = New System.Windows.Forms.MenuItem()
        Me.mnuLostAndUtilityAccounts = New System.Windows.Forms.MenuItem()
        Me.mnuResolutionChangeAgencyBranch = New System.Windows.Forms.MenuItem()
        Me.MnuResolucionFE = New System.Windows.Forms.MenuItem()
        Me.mnuLogAuditoria = New System.Windows.Forms.MenuItem()
        Me.mnuConfSabre = New System.Windows.Forms.MenuItem()
        Me.mnuRol = New System.Windows.Forms.MenuItem()
        Me.mnuThirdParties = New System.Windows.Forms.MenuItem()
        Me.mnuModifyIdentification = New System.Windows.Forms.MenuItem()
        Me.mnuUnifyThirdParties = New System.Windows.Forms.MenuItem()
        Me.MnuBranches = New System.Windows.Forms.MenuItem()
        Me.mnuUserBD = New System.Windows.Forms.MenuItem()
        Me.mnuChangePasswordUser = New System.Windows.Forms.MenuItem()
        Me.MenuItem1 = New System.Windows.Forms.MenuItem()
        Me.MenuItem4 = New System.Windows.Forms.MenuItem()
        Me.MnuRelogin = New System.Windows.Forms.MenuItem()
        Me.MenuItem2 = New System.Windows.Forms.MenuItem()
        Me.mnuSales = New System.Windows.Forms.MenuItem()
        Me.mnuInvoice = New System.Windows.Forms.MenuItem()
        Me.mnuBillinClosing = New System.Windows.Forms.MenuItem()
        Me.mnuNotesCR = New System.Windows.Forms.MenuItem()
        Me.mnuNotesDB = New System.Windows.Forms.MenuItem()
        Me.mnuChargeNotes = New System.Windows.Forms.MenuItem()
        Me.mnuPaymentModified = New System.Windows.Forms.MenuItem()
        Me.mnuBillReferences = New System.Windows.Forms.MenuItem()
        Me.mnuSalesBudget = New System.Windows.Forms.MenuItem()
        Me.mnuReferences = New System.Windows.Forms.MenuItem()
        Me.mnuRevisaTkt = New System.Windows.Forms.MenuItem()
        Me.mnuChangeSalesMan = New System.Windows.Forms.MenuItem()
        Me.mnuChangeIataCode = New System.Windows.Forms.MenuItem()
        Me.mnuChangeSupplier = New System.Windows.Forms.MenuItem()
        Me.mnuPrintVoucherCopia = New System.Windows.Forms.MenuItem()
        Me.mnuCambioVentaCorporativo = New System.Windows.Forms.MenuItem()
        Me.mnuTreasury = New System.Windows.Forms.MenuItem()
        Me.mnuDeposits = New System.Windows.Forms.MenuItem()
        Me.nmuCustomerDeposits = New System.Windows.Forms.MenuItem()
        Me.nmuSupplierDeposits = New System.Windows.Forms.MenuItem()
        Me.mnuDepositDevolution = New System.Windows.Forms.MenuItem()
        Me.mnuChangeCustomerByDeposit = New System.Windows.Forms.MenuItem()
        Me.mnuWithdrawal = New System.Windows.Forms.MenuItem()
        Me.mnuNC = New System.Windows.Forms.MenuItem()
        Me.mnuND = New System.Windows.Forms.MenuItem()
        Me.mnuRC = New System.Windows.Forms.MenuItem()
        Me.mnuIssueRC = New System.Windows.Forms.MenuItem()
        Me.mnuBankingTransfer = New System.Windows.Forms.MenuItem()
        Me.mnuBalances = New System.Windows.Forms.MenuItem()
        Me.mnuTreasuryClosing = New System.Windows.Forms.MenuItem()
        Me.mnuTreasuryC = New System.Windows.Forms.MenuItem()
        Me.mnuManualC = New System.Windows.Forms.MenuItem()
        Me.MnuAutomaticConcilation = New System.Windows.Forms.MenuItem()
        Me.mnuPrintConciliation = New System.Windows.Forms.MenuItem()
        Me.mnuEgreTarCred = New System.Windows.Forms.MenuItem()
        Me.mnuProcTo = New System.Windows.Forms.MenuItem()
            Me.mnuAccountsPayable = New System.Windows.Forms.MenuItem()
            Me.mnuAccountsPayable2 = New System.Windows.Forms.MenuItem()
            Me.mnuBillsSuppliers = New System.Windows.Forms.MenuItem()
            Me.mnuSupportDocument = New System.Windows.Forms.MenuItem()
            Me.mnuPaymentOfSupplier = New System.Windows.Forms.MenuItem()
        Me.mnuNoteSuppliers = New System.Windows.Forms.MenuItem()
        Me.mnuNotesDebit = New System.Windows.Forms.MenuItem()
        Me.mnuCambioNit = New System.Windows.Forms.MenuItem()
        Me.mnuPortofolio = New System.Windows.Forms.MenuItem()
        Me.mnuCustomerPortofolio = New System.Windows.Forms.MenuItem()
        Me.mnuSupplierPortofolio = New System.Windows.Forms.MenuItem()
        Me.mnuAccounting = New System.Windows.Forms.MenuItem()
        Me.mnuMovement = New System.Windows.Forms.MenuItem()
        Me.MNUCODDIAN = New System.Windows.Forms.MenuItem()
        Me.mnuConfigDian = New System.Windows.Forms.MenuItem()
        Me.mnuGeneraDian = New System.Windows.Forms.MenuItem()
        Me.mnucierre = New System.Windows.Forms.MenuItem()
        Me.mnuCancela = New System.Windows.Forms.MenuItem()
        Me.mnuPeriodo = New System.Windows.Forms.MenuItem()
        Me.mnuCierreOtras = New System.Windows.Forms.MenuItem()
        Me.mnuCalInflation = New System.Windows.Forms.MenuItem()
        Me.ReThirdParty = New System.Windows.Forms.MenuItem()
        Me.mnuImportMov = New System.Windows.Forms.MenuItem()
        Me.mnuConAer = New System.Windows.Forms.MenuItem()
        Me.mnuConALKOSTO = New System.Windows.Forms.MenuItem()
        Me.mnuReports = New System.Windows.Forms.MenuItem()
        Me.mnuAccountingReports = New System.Windows.Forms.MenuItem()
        Me.mnuOficials = New System.Windows.Forms.MenuItem()
        Me.mnuDiaryBook = New System.Windows.Forms.MenuItem()
        Me.mnuAuxiliarBook = New System.Windows.Forms.MenuItem()
        Me.mnuGreaterBook = New System.Windows.Forms.MenuItem()
        Me.mnuBalanceAndPyG = New System.Windows.Forms.MenuItem()
        Me.mnuNumOfi = New System.Windows.Forms.MenuItem()
        Me.mnuOperaConta = New System.Windows.Forms.MenuItem()
        Me.mnuIvaRetencion = New System.Windows.Forms.MenuItem()
        Me.mnuRetencion = New System.Windows.Forms.MenuItem()
        Me.mnuCenCosto = New System.Windows.Forms.MenuItem()
        Me.mnuAlterno = New System.Windows.Forms.MenuItem()
        Me.mnuReportsDocuments = New System.Windows.Forms.MenuItem()
        Me.mnuPYGByCostCenter = New System.Windows.Forms.MenuItem()
        Me.mnuComparaPyG = New System.Windows.Forms.MenuItem()
        Me.mnuCountableBudgetReport = New System.Windows.Forms.MenuItem()
        Me.MnArchivoTxtContable = New System.Windows.Forms.MenuItem()
        Me.mnuReportPortofolio = New System.Windows.Forms.MenuItem()
        Me.mnuAnalisisPortofolio = New System.Windows.Forms.MenuItem()
        Me.mnuCustomerAnalis = New System.Windows.Forms.MenuItem()
        Me.mnuSupplierAnalis = New System.Windows.Forms.MenuItem()
        Me.mnuCustomerbyCCenter = New System.Windows.Forms.MenuItem()
        Me.mnuCarVenMes = New System.Windows.Forms.MenuItem()
        Me.mnuEstadodecta = New System.Windows.Forms.MenuItem()
        Me.mnuCartofiel = New System.Windows.Forms.MenuItem()
        Me.mnuExtractMovement = New System.Windows.Forms.MenuItem()
        Me.MnuRptRotacionCartera = New System.Windows.Forms.MenuItem()
        Me.MnuAcountState = New System.Windows.Forms.MenuItem()
        Me.mnuAccountMovement = New System.Windows.Forms.MenuItem()
        Me.mnuTreasuryReports1 = New System.Windows.Forms.MenuItem()
        Me.mnuBanks = New System.Windows.Forms.MenuItem()
        Me.mnuCashMovement = New System.Windows.Forms.MenuItem()
        Me.mnuRT = New System.Windows.Forms.MenuItem()
        Me.mnuBanksBalance = New System.Windows.Forms.MenuItem()
        Me.mnuAuxiliarBankingBook = New System.Windows.Forms.MenuItem()
        Me.mnuDeposit = New System.Windows.Forms.MenuItem()
        Me.mnuReportDepositNumberCustomer = New System.Windows.Forms.MenuItem()
        Me.mnuDepositMovementCustomer = New System.Windows.Forms.MenuItem()
        Me.mnuDepositNumberSupplier = New System.Windows.Forms.MenuItem()
        Me.mnuDepositMovementSupplier = New System.Windows.Forms.MenuItem()
        Me.mnuReportStockTicket = New System.Windows.Forms.MenuItem()
        Me.mnuControlOfTicketDeliveries = New System.Windows.Forms.MenuItem()
        Me.mnuAnnulledTickets = New System.Windows.Forms.MenuItem()
        Me.mnuNoSoldTicket = New System.Windows.Forms.MenuItem()
        Me.mnuSaldosTiquete = New System.Windows.Forms.MenuItem()
        Me.mnu_lista = New System.Windows.Forms.MenuItem()
        Me.mnuReportCXP = New System.Windows.Forms.MenuItem()
        Me.mnu_interface = New System.Windows.Forms.MenuItem()
        Me.mnu_SalesInterface = New System.Windows.Forms.MenuItem()
        Me.mnuVentas = New System.Windows.Forms.MenuItem()
        Me.mnuRepCliente = New System.Windows.Forms.MenuItem()
        Me.mnuGastoAer = New System.Windows.Forms.MenuItem()
        Me.mnuRanking = New System.Windows.Forms.MenuItem()
        Me.mnuClientCenCost = New System.Windows.Forms.MenuItem()
        Me.mnuClientEmpleado = New System.Windows.Forms.MenuItem()
        Me.mnuClientProdProvee = New System.Windows.Forms.MenuItem()
        Me.mnuVenGrupo = New System.Windows.Forms.MenuItem()
        Me.mnuClienPax = New System.Windows.Forms.MenuItem()
        Me.mnuFacClien = New System.Windows.Forms.MenuItem()
        Me.mnuClientAerRuta = New System.Windows.Forms.MenuItem()
        Me.mnuCustomerSalesTicketsOTher = New System.Windows.Forms.MenuItem()
        Me.mnuCustomerSalesSupplier = New System.Windows.Forms.MenuItem()
        Me.mnuEstadistica = New System.Windows.Forms.MenuItem()
        Me.mnuVenConve = New System.Windows.Forms.MenuItem()
        Me.mnuVenProvVou = New System.Windows.Forms.MenuItem()
        Me.mnuDesSuc = New System.Windows.Forms.MenuItem()
        Me.mnuSucTipVenta = New System.Windows.Forms.MenuItem()
        Me.mnuVenAnuClase = New System.Windows.Forms.MenuItem()
        Me.mnuVenProSer = New System.Windows.Forms.MenuItem()
        Me.mnuVenAerRuta = New System.Windows.Forms.MenuItem()
        Me.mnuPartAer = New System.Windows.Forms.MenuItem()
        Me.mnuDisAerRuta = New System.Windows.Forms.MenuItem()
        Me.mnuCompSuc = New System.Windows.Forms.MenuItem()
        Me.mnuDisDesAer = New System.Windows.Forms.MenuItem()
        Me.mnuMenVenProd = New System.Windows.Forms.MenuItem()
        Me.mnuVenAnuAer = New System.Windows.Forms.MenuItem()
        Me.mnuResumenVentasAerolinea = New System.Windows.Forms.MenuItem()
        Me.mnuEstadisticoVentasExcel = New System.Windows.Forms.MenuItem()
        Me.mnuEstadisticoVentasCliAnual = New System.Windows.Forms.MenuItem()
        Me.mnuControl = New System.Windows.Forms.MenuItem()
        Me.mnuCompInfDia = New System.Windows.Forms.MenuItem()
        Me.mnuFacSinRec = New System.Windows.Forms.MenuItem()
        Me.mnuDiaOperacion = New System.Windows.Forms.MenuItem()
        Me.mnuExpeEspe = New System.Windows.Forms.MenuItem()
        Me.mnuDebiCredi = New System.Windows.Forms.MenuItem()
        Me.mnuInfFactu = New System.Windows.Forms.MenuItem()
        Me.mnuSopPago = New System.Windows.Forms.MenuItem()
        Me.mnuFacSucur = New System.Windows.Forms.MenuItem()
        Me.mnuFacProveee = New System.Windows.Forms.MenuItem()
        Me.mnuFacOtroProd = New System.Windows.Forms.MenuItem()
        Me.mnuFacSucTipProd = New System.Windows.Forms.MenuItem()
        Me.mnuSucFacSub = New System.Windows.Forms.MenuItem()
        Me.mnuRemRem = New System.Windows.Forms.MenuItem()
        Me.mnuFacProvProdU = New System.Windows.Forms.MenuItem()
        Me.mnuVenDetalle = New System.Windows.Forms.MenuItem()
        Me.mnuCliInacti = New System.Windows.Forms.MenuItem()
        Me.mnuTA = New System.Windows.Forms.MenuItem()
        Me.mnuControlDiario = New System.Windows.Forms.MenuItem()
        Me.mnuRemuneraCombustible = New System.Windows.Forms.MenuItem()
        Me.MnuNotasAboCar = New System.Windows.Forms.MenuItem()
        Me.mnuRepProvee = New System.Windows.Forms.MenuItem()
        Me.mnuPlanespeTieneE = New System.Windows.Forms.MenuItem()
        Me.mnuBSPRep = New System.Windows.Forms.MenuItem()
        Me.mnuEstCuentAgg = New System.Windows.Forms.MenuItem()
        Me.mnuNacrepAer = New System.Windows.Forms.MenuItem()
        Me.mnuInterAerRep = New System.Windows.Forms.MenuItem()
        Me.mnuNoVenRep = New System.Windows.Forms.MenuItem()
        Me.mnuRepVendedor = New System.Windows.Forms.MenuItem()
        Me.mnucomAseVenn = New System.Windows.Forms.MenuItem()
        Me.mnuAseVenPresu = New System.Windows.Forms.MenuItem()
        Me.mnuVenAseVen = New System.Windows.Forms.MenuItem()
        Me.mnuAseVenProduc = New System.Windows.Forms.MenuItem()
        Me.mnucomissionOne = New System.Windows.Forms.MenuItem()
        Me.mnusalesbyemployeOne = New System.Windows.Forms.MenuItem()
        Me.mnuDocImprime = New System.Windows.Forms.MenuItem()
        Me.mnuVouImpr = New System.Windows.Forms.MenuItem()
        Me.mnuReiFactu = New System.Windows.Forms.MenuItem()
        Me.mnuReiReci = New System.Windows.Forms.MenuItem()
        Me.mnuReimNota = New System.Windows.Forms.MenuItem()
        Me.mnuReinNotaDeb = New System.Windows.Forms.MenuItem()
        Me.mnuGenPlano = New System.Windows.Forms.MenuItem()
        Me.mnuPlanoVenta = New System.Windows.Forms.MenuItem()
        Me.mnuInfoAdmon = New System.Windows.Forms.MenuItem()
        Me.mnuRptUsersRol = New System.Windows.Forms.MenuItem()
        Me.mnuView = New System.Windows.Forms.MenuItem()
        Me.mnuStatusBar = New System.Windows.Forms.MenuItem()
        Me.mnuWindow = New System.Windows.Forms.MenuItem()
        Me.mnuCascade = New System.Windows.Forms.MenuItem()
        Me.mnuTileVertical = New System.Windows.Forms.MenuItem()
        Me.mnuTileHorizontal = New System.Windows.Forms.MenuItem()
        Me.mnuHelp = New System.Windows.Forms.MenuItem()
        Me.mnuAbout = New System.Windows.Forms.MenuItem()
        Me.sbarControl = New System.Windows.Forms.StatusBar()
        Me.stbUsuario = New System.Windows.Forms.StatusBarPanel()
        Me.stbError = New System.Windows.Forms.StatusBarPanel()
        Me.stbInicioSesion = New System.Windows.Forms.StatusBarPanel()
        Me.stbVersion = New System.Windows.Forms.StatusBarPanel()
        Me.imgListToolBar = New System.Windows.Forms.ImageList(Me.components)
        Me.tlbcmdFirst = New System.Windows.Forms.ToolBarButton()
        Me.tlbcmdPrevius = New System.Windows.Forms.ToolBarButton()
        Me.tlbcmdNext = New System.Windows.Forms.ToolBarButton()
        Me.tlbcmdul = New System.Windows.Forms.ToolBarButton()
        Me.tlbcmdNew = New System.Windows.Forms.ToolBarButton()
        Me.tlbcmdEdit = New System.Windows.Forms.ToolBarButton()
        Me.tlbcmdSave = New System.Windows.Forms.ToolBarButton()
        Me.tlbPrincipal = New System.Windows.Forms.ToolBar()
        Me.tblcmdSearch = New System.Windows.Forms.ToolBarButton()
        Me.tblcmdDeshacer = New System.Windows.Forms.ToolBarButton()
        Me.tlbDelete = New System.Windows.Forms.ToolBarButton()
        Me.tlbcmdExit = New System.Windows.Forms.ToolBarButton()
        Me.AppUpdater1 = New Microsoft.Samples.AppUpdater.AppUpdater(Me.components)
        CType(Me.stbUsuario,System.ComponentModel.ISupportInitialize).BeginInit
        CType(Me.stbError,System.ComponentModel.ISupportInitialize).BeginInit
        CType(Me.stbInicioSesion,System.ComponentModel.ISupportInitialize).BeginInit
        CType(Me.stbVersion,System.ComponentModel.ISupportInitialize).BeginInit
        CType(Me.AppUpdater1,System.ComponentModel.ISupportInitialize).BeginInit
        Me.SuspendLayout
        '
        'mnuMain
        '
        Me.mnuMain.MenuItems.AddRange(New System.Windows.Forms.MenuItem() {Me.mnuAdministrator, Me.mnuSales, Me.mnuTreasury, Me.mnuAccountsPayable, Me.mnuPortofolio, Me.mnuAccounting, Me.mnuReports, Me.mnuView, Me.mnuWindow, Me.mnuHelp})
        '
        'mnuAdministrator
        '
        Me.mnuAdministrator.Index = 0
        Me.mnuAdministrator.MenuItems.AddRange(New System.Windows.Forms.MenuItem() {Me.mnuConsecutiveOfDocuments, Me.mnuUser, Me.mnuConcepts, Me.nmuEmployees, Me.nmuClients, Me.nmuSuppliers, Me.nmuStock, Me.mnuStockSpecial, Me.mnuTicketCancellation, Me.mnuRevTkt, Me.mnu_TRM, Me.nmuProducts, Me.mnuCommision, Me.nmuBasicTables, Me.mnuAdmoTreasury, Me.mnuCountableAdministrator, Me.mnuLogAuditoria, Me.mnuConfSabre, Me.mnuRol, Me.mnuThirdParties, Me.MnuBranches, Me.mnuUserBD, Me.mnuChangePasswordUser, Me.MenuItem1, Me.MenuItem4, Me.MnuRelogin, Me.MenuItem2})
        Me.mnuAdministrator.Text = "&Administrador"
        Me.mnuAdministrator.Visible = false
        '
        'mnuConsecutiveOfDocuments
        '
        Me.mnuConsecutiveOfDocuments.Index = 0
        Me.mnuConsecutiveOfDocuments.Text = "Consecutivos"
        Me.mnuConsecutiveOfDocuments.Visible = false
        '
        'mnuUser
        '
        Me.mnuUser.Index = 1
        Me.mnuUser.Text = "Usuarios"
        Me.mnuUser.Visible = false
        '
        'mnuConcepts
        '
        Me.mnuConcepts.Index = 2
        Me.mnuConcepts.Text = "Conceptos"
        Me.mnuConcepts.Visible = false
        '
        'nmuEmployees
        '
        Me.nmuEmployees.Index = 3
        Me.nmuEmployees.MenuItems.AddRange(New System.Windows.Forms.MenuItem() {Me.nmuAgents, Me.nmuTeller, Me.mnuEmployeeAdministrator})
        Me.nmuEmployees.Text = "Empleados"
        Me.nmuEmployees.Visible = false
        '
        'nmuAgents
        '
        Me.nmuAgents.Index = 0
        Me.nmuAgents.Text = "Tiqueteadores"
        Me.nmuAgents.Visible = false
        '
        'nmuTeller
        '
        Me.nmuTeller.Index = 1
        Me.nmuTeller.Text = "Vendedores"
        Me.nmuTeller.Visible = false
        '
        'mnuEmployeeAdministrator
        '
        Me.mnuEmployeeAdministrator.Index = 2
        Me.mnuEmployeeAdministrator.Text = "Empleados Administrativos"
        Me.mnuEmployeeAdministrator.Visible = false
        '
        'nmuClients
        '
        Me.nmuClients.Index = 4
        Me.nmuClients.MenuItems.AddRange(New System.Windows.Forms.MenuItem() {Me.mnuCustomer, Me.MnuConfigurarFEE})
        Me.nmuClients.Text = "Clientes"
        Me.nmuClients.Visible = false
        '
        'mnuCustomer
        '
        Me.mnuCustomer.Index = 0
        Me.mnuCustomer.Text = "Crear Clientes"
        Me.mnuCustomer.Visible = false
        '
        'MnuConfigurarFEE
        '
        Me.MnuConfigurarFEE.Index = 1
        Me.MnuConfigurarFEE.Text = "Configurar FEE"
        '
        'nmuSuppliers
        '
        Me.nmuSuppliers.Index = 5
        Me.nmuSuppliers.Text = "Proveedores"
        Me.nmuSuppliers.Visible = false
        '
        'nmuStock
        '
        Me.nmuStock.Index = 6
        Me.nmuStock.Text = "&Control de Tiquetes"
        Me.nmuStock.Visible = false
        '
        'mnuStockSpecial
        '
        Me.mnuStockSpecial.Index = 7
        Me.mnuStockSpecial.Text = "Promociones"
        Me.mnuStockSpecial.Visible = false
        '
        'mnuTicketCancellation
        '
        Me.mnuTicketCancellation.Index = 8
        Me.mnuTicketCancellation.Text = "Anulación Tiquetes sin Facturar"
        Me.mnuTicketCancellation.Visible = false
        '
        'mnuRevTkt
        '
        Me.mnuRevTkt.Index = 9
        Me.mnuRevTkt.Text = "Reversion de tiquetes anulados manualmente"
        Me.mnuRevTkt.Visible = false
        '
        'mnu_TRM
        '
        Me.mnu_TRM.Index = 10
        Me.mnu_TRM.Text = "Tasa de Cambio"
        Me.mnu_TRM.Visible = false
        '
        'nmuProducts
        '
        Me.nmuProducts.Index = 11
        Me.nmuProducts.MenuItems.AddRange(New System.Windows.Forms.MenuItem() {Me.mnuProduct, Me.mnuSubProduct, Me.mnuSubProductsSupplier, Me.mnuPlanIncentivo})
        Me.nmuProducts.Text = "Productos"
        Me.nmuProducts.Visible = false
        '
        'mnuProduct
        '
        Me.mnuProduct.Index = 0
        Me.mnuProduct.Text = "Producto"
        Me.mnuProduct.Visible = false
        '
        'mnuSubProduct
        '
        Me.mnuSubProduct.Index = 1
        Me.mnuSubProduct.Text = "Sub Producto"
        Me.mnuSubProduct.Visible = false
        '
        'mnuSubProductsSupplier
        '
        Me.mnuSubProductsSupplier.Index = 2
        Me.mnuSubProductsSupplier.Text = "Sub Productos - Proveedores"
        Me.mnuSubProductsSupplier.Visible = false
        '
        'mnuPlanIncentivo
        '
        Me.mnuPlanIncentivo.Index = 3
        Me.mnuPlanIncentivo.Text = "Planes - Incentivos"
        Me.mnuPlanIncentivo.Visible = false
        '
        'mnuCommision
        '
        Me.mnuCommision.Index = 12
        Me.mnuCommision.MenuItems.AddRange(New System.Windows.Forms.MenuItem() {Me.mnuCalculateCommissions, Me.mnuChangeCom, Me.mnuEmployeesIncentives})
        Me.mnuCommision.Text = "Comisiones"
        Me.mnuCommision.Visible = false
        '
        'mnuCalculateCommissions
        '
        Me.mnuCalculateCommissions.Index = 0
        Me.mnuCalculateCommissions.Text = "Liquidación de Comisiones"
        Me.mnuCalculateCommissions.Visible = false
        '
        'mnuChangeCom
        '
        Me.mnuChangeCom.Index = 1
        Me.mnuChangeCom.Text = "Cambio de Comisiones"
        Me.mnuChangeCom.Visible = false
        '
        'mnuEmployeesIncentives
        '
        Me.mnuEmployeesIncentives.Index = 2
        Me.mnuEmployeesIncentives.Text = "Incentivos empleados"
        Me.mnuEmployeesIncentives.Visible = false
        '
        'nmuBasicTables
        '
        Me.nmuBasicTables.Index = 13
        Me.nmuBasicTables.MenuItems.AddRange(New System.Windows.Forms.MenuItem() {Me.nmuAirClasses, Me.nmuCreditCards, Me.nmuBanks, Me.nmuBankingNetworks, Me.nmuDestinations, Me.nmuGDS, Me.nmuAccountTypes, Me.nmuThirdPartyTypes, Me.nmuIVA, Me.nmuCities, Me.nmuCountries, Me.nmuAirPorts, Me.mnuAccountCharacteristics, Me.mnuEconomicActivities, Me.mnuSalesType, Me.mnuTaxes, Me.mnuTaxPayerType, Me.mnuZones, Me.mnuFEEConfiguration, Me.mnuRangoCartera, Me.mnuCustomerTypes, Me.mnuCustomerGroups, Me.MnuCodigoDANE, Me.mnuMAC})
        Me.nmuBasicTables.Text = "Tablas Básicas"
        Me.nmuBasicTables.Visible = false
        '
        'nmuAirClasses
        '
        Me.nmuAirClasses.Index = 0
        Me.nmuAirClasses.Text = "Clases Aereas"
        Me.nmuAirClasses.Visible = false
        '
        'nmuCreditCards
        '
        Me.nmuCreditCards.Index = 1
        Me.nmuCreditCards.Text = "Clases de Tarjetas"
        Me.nmuCreditCards.Visible = false
        '
        'nmuBanks
        '
        Me.nmuBanks.Index = 2
        Me.nmuBanks.Text = "Bancos"
        Me.nmuBanks.Visible = false
        '
        'nmuBankingNetworks
        '
        Me.nmuBankingNetworks.Index = 3
        Me.nmuBankingNetworks.Text = "Redes Bancarias"
        Me.nmuBankingNetworks.Visible = false
        '
        'nmuDestinations
        '
        Me.nmuDestinations.Index = 4
        Me.nmuDestinations.Text = "Destinos"
        Me.nmuDestinations.Visible = false
        '
        'nmuGDS
        '
        Me.nmuGDS.Index = 5
        Me.nmuGDS.Text = "GDS"
        Me.nmuGDS.Visible = false
        '
        'nmuAccountTypes
        '
        Me.nmuAccountTypes.Index = 6
        Me.nmuAccountTypes.Text = "Tipos de Cuentas"
        Me.nmuAccountTypes.Visible = false
        '
        'nmuThirdPartyTypes
        '
        Me.nmuThirdPartyTypes.Index = 7
        Me.nmuThirdPartyTypes.Text = "Tipos de Terceros"
        Me.nmuThirdPartyTypes.Visible = false
        '
        'nmuIVA
        '
        Me.nmuIVA.Index = 8
        Me.nmuIVA.Text = "Tipo de IVA"
        Me.nmuIVA.Visible = false
        '
        'nmuCities
        '
        Me.nmuCities.Index = 9
        Me.nmuCities.Text = "Ciudades"
        Me.nmuCities.Visible = false
        '
        'nmuCountries
        '
        Me.nmuCountries.Index = 10
        Me.nmuCountries.Text = "Países"
        Me.nmuCountries.Visible = false
        '
        'nmuAirPorts
        '
        Me.nmuAirPorts.Index = 11
        Me.nmuAirPorts.Text = "Aeropuertos"
        Me.nmuAirPorts.Visible = false
        '
        'mnuAccountCharacteristics
        '
        Me.mnuAccountCharacteristics.Index = 12
        Me.mnuAccountCharacteristics.Text = "Características de Cuentas Contables"
        Me.mnuAccountCharacteristics.Visible = false
        '
        'mnuEconomicActivities
        '
        Me.mnuEconomicActivities.Index = 13
        Me.mnuEconomicActivities.Text = "Actividades Económicas"
        Me.mnuEconomicActivities.Visible = false
        '
        'mnuSalesType
        '
        Me.mnuSalesType.Index = 14
        Me.mnuSalesType.Text = "Tipos de Ventas"
        Me.mnuSalesType.Visible = false
        '
        'mnuTaxes
        '
        Me.mnuTaxes.Index = 15
        Me.mnuTaxes.Text = "Impuestos"
        Me.mnuTaxes.Visible = false
        '
        'mnuTaxPayerType
        '
        Me.mnuTaxPayerType.Index = 16
        Me.mnuTaxPayerType.Text = "Tipo de Contribuyente"
        Me.mnuTaxPayerType.Visible = false
        '
        'mnuZones
        '
        Me.mnuZones.Index = 17
        Me.mnuZones.Text = "Zonas"
        Me.mnuZones.Visible = false
        '
        'mnuFEEConfiguration
        '
        Me.mnuFEEConfiguration.Index = 18
        Me.mnuFEEConfiguration.Text = "Configuracion FEE"
        '
        'mnuRangoCartera
        '
        Me.mnuRangoCartera.Index = 19
        Me.mnuRangoCartera.Text = "Rangos Análisis de Cartera"
        '
        'mnuCustomerTypes
        '
        Me.mnuCustomerTypes.Index = 20
        Me.mnuCustomerTypes.Text = "Tipos de Cliente"
        '
        'mnuCustomerGroups
        '
        Me.mnuCustomerGroups.Index = 21
        Me.mnuCustomerGroups.Text = "Grupos Economicos"
        '
        'MnuCodigoDANE
        '
        Me.MnuCodigoDANE.Index = 22
        Me.MnuCodigoDANE.Text = "Código DANE"
        '
        'mnuMAC
        '
        Me.mnuMAC.Index = 23
        Me.mnuMAC.Text = "Direcciones MAC"
        Me.mnuMAC.Visible = false
        '
        'mnuAdmoTreasury
        '
        Me.mnuAdmoTreasury.Index = 14
        Me.mnuAdmoTreasury.MenuItems.AddRange(New System.Windows.Forms.MenuItem() {Me.mnuBankingAccounts, Me.mnuStochCheck, Me.mnuChecksPrinting})
        Me.mnuAdmoTreasury.Text = "Tesorería"
        Me.mnuAdmoTreasury.Visible = false
        '
        'mnuBankingAccounts
        '
        Me.mnuBankingAccounts.Index = 0
        Me.mnuBankingAccounts.Text = "Cuentas Bancarias"
        Me.mnuBankingAccounts.Visible = false
        '
        'mnuStochCheck
        '
        Me.mnuStochCheck.Index = 1
        Me.mnuStochCheck.Text = "Chequeras y Cupones"
        Me.mnuStochCheck.Visible = false
        '
        'mnuChecksPrinting
        '
        Me.mnuChecksPrinting.Index = 2
        Me.mnuChecksPrinting.Text = "Impresión de Cheques y Egresos"
        Me.mnuChecksPrinting.Visible = false
        '
        'mnuCountableAdministrator
        '
        Me.mnuCountableAdministrator.Index = 15
        Me.mnuCountableAdministrator.MenuItems.AddRange(New System.Windows.Forms.MenuItem() {Me.mnuCompanies, Me.mnuAccountingDocuments, Me.mnuCostCenter, Me.mnuAlternatingCodes, Me.mnuTransactions1, Me.mnuAccounts, Me.mnuFixedTransaction, Me.mnuRegistries, Me.mnuInflation, Me.mnuInitialCountableBalances, Me.mnuCountableBudget, Me.mnuLostAndUtilityAccounts, Me.mnuResolutionChangeAgencyBranch, Me.MnuResolucionFE})
        Me.mnuCountableAdministrator.Text = "Contabilidad"
        Me.mnuCountableAdministrator.Visible = false
        '
        'mnuCompanies
        '
        Me.mnuCompanies.Index = 0
        Me.mnuCompanies.Text = "Compañias"
        Me.mnuCompanies.Visible = false
        '
        'mnuAccountingDocuments
        '
        Me.mnuAccountingDocuments.Index = 1
        Me.mnuAccountingDocuments.Text = "Documentos"
        Me.mnuAccountingDocuments.Visible = false
        '
        'mnuCostCenter
        '
        Me.mnuCostCenter.Index = 2
        Me.mnuCostCenter.Text = "Centros de Costo"
        Me.mnuCostCenter.Visible = false
        '
        'mnuAlternatingCodes
        '
        Me.mnuAlternatingCodes.Index = 3
        Me.mnuAlternatingCodes.Text = "Códigos Alternos"
        Me.mnuAlternatingCodes.Visible = false
        '
        'mnuTransactions1
        '
        Me.mnuTransactions1.Index = 4
        Me.mnuTransactions1.Text = "Comprobantes"
        Me.mnuTransactions1.Visible = false
        '
        'mnuAccounts
        '
        Me.mnuAccounts.Index = 5
        Me.mnuAccounts.Text = "Cuentas Contables"
        Me.mnuAccounts.Visible = false
        '
        'mnuFixedTransaction
        '
        Me.mnuFixedTransaction.Index = 6
        Me.mnuFixedTransaction.Text = "Comprobantes Fijos"
        Me.mnuFixedTransaction.Visible = false
        '
        'mnuRegistries
        '
        Me.mnuRegistries.Index = 7
        Me.mnuRegistries.Text = "Causaciones"
        Me.mnuRegistries.Visible = false
        '
        'mnuInflation
        '
        Me.mnuInflation.Index = 8
        Me.mnuInflation.Text = "Porcentaje de Inflación"
        Me.mnuInflation.Visible = false
        '
        'mnuInitialCountableBalances
        '
        Me.mnuInitialCountableBalances.Index = 9
        Me.mnuInitialCountableBalances.Text = "Saldos Iniciales"
        Me.mnuInitialCountableBalances.Visible = false
        '
        'mnuCountableBudget
        '
        Me.mnuCountableBudget.Index = 10
        Me.mnuCountableBudget.Text = "Presupuesto"
        Me.mnuCountableBudget.Visible = false
        '
        'mnuLostAndUtilityAccounts
        '
        Me.mnuLostAndUtilityAccounts.Index = 11
        Me.mnuLostAndUtilityAccounts.Text = "Cuentas de Utilidad y Perdida"
        Me.mnuLostAndUtilityAccounts.Visible = false
        '
        'mnuResolutionChangeAgencyBranch
        '
        Me.mnuResolutionChangeAgencyBranch.Index = 12
        Me.mnuResolutionChangeAgencyBranch.Text = "Actualización Resolución DIAN"
        Me.mnuResolutionChangeAgencyBranch.Visible = false
        '
        'MnuResolucionFE
        '
        Me.MnuResolucionFE.Index = 13
        Me.MnuResolucionFE.Text = "Resolución DIAN Factura Electrónica"
        '
        'mnuLogAuditoria
        '
        Me.mnuLogAuditoria.Index = 16
        Me.mnuLogAuditoria.Text = "Log de Auditoria "
        Me.mnuLogAuditoria.Visible = false
        '
        'mnuConfSabre
        '
        Me.mnuConfSabre.Index = 17
        Me.mnuConfSabre.Text = "Configuracion Sabre"
        '
        'mnuRol
        '
        Me.mnuRol.Index = 18
        Me.mnuRol.Text = "Roles"
        Me.mnuRol.Visible = false
        '
        'mnuThirdParties
        '
        Me.mnuThirdParties.Index = 19
        Me.mnuThirdParties.MenuItems.AddRange(New System.Windows.Forms.MenuItem() {Me.mnuModifyIdentification, Me.mnuUnifyThirdParties})
        Me.mnuThirdParties.Text = "Terceros"
        Me.mnuThirdParties.Visible = false
        '
        'mnuModifyIdentification
        '
        Me.mnuModifyIdentification.Index = 0
        Me.mnuModifyIdentification.Text = "Modificación Identificación"
        Me.mnuModifyIdentification.Visible = false
        '
        'mnuUnifyThirdParties
        '
        Me.mnuUnifyThirdParties.Index = 1
        Me.mnuUnifyThirdParties.Text = "Unificación Terceros"
        Me.mnuUnifyThirdParties.Visible = false
        '
        'MnuBranches
        '
        Me.MnuBranches.Index = 20
        Me.MnuBranches.Text = "Sucursales"
        Me.MnuBranches.Visible = false
        '
        'mnuUserBD
        '
        Me.mnuUserBD.Index = 21
        Me.mnuUserBD.Text = "Usuario Base de Datos"
        '
        'mnuChangePasswordUser
        '
        Me.mnuChangePasswordUser.Index = 22
        Me.mnuChangePasswordUser.Text = "Cambiar Contraseña"
        '
        'MenuItem1
        '
        Me.MenuItem1.Index = 23
        Me.MenuItem1.Text = "Actualizacion Scripts"
        Me.MenuItem1.Visible = false
        '
        'MenuItem4
        '
        Me.MenuItem4.Index = 24
        Me.MenuItem4.Text = "-"
        '
        'MnuRelogin
        '
        Me.MnuRelogin.Index = 25
        Me.MnuRelogin.Text = "Iniciar Sesión en otra sucursal"
        '
        'MenuItem2
        '
        Me.MenuItem2.Index = 26
        Me.MenuItem2.Text = "Salir"
        '
        'mnuSales
        '
        Me.mnuSales.Index = 1
        Me.mnuSales.MenuItems.AddRange(New System.Windows.Forms.MenuItem() {Me.mnuInvoice, Me.mnuBillinClosing, Me.mnuNotesCR, Me.mnuNotesDB, Me.mnuChargeNotes, Me.mnuPaymentModified, Me.mnuBillReferences, Me.mnuSalesBudget, Me.mnuReferences, Me.mnuRevisaTkt, Me.mnuChangeSalesMan, Me.mnuChangeIataCode, Me.mnuChangeSupplier, Me.mnuPrintVoucherCopia, Me.mnuCambioVentaCorporativo})
        Me.mnuSales.Text = "&Ventas"
        Me.mnuSales.Visible = false
        '
        'mnuInvoice
        '
        Me.mnuInvoice.Index = 0
        Me.mnuInvoice.Text = "Facturación"
        Me.mnuInvoice.Visible = false
        '
        'mnuBillinClosing
        '
        Me.mnuBillinClosing.Index = 1
        Me.mnuBillinClosing.Text = "Corte de Facturas"
        Me.mnuBillinClosing.Visible = false
        '
        'mnuNotesCR
        '
        Me.mnuNotesCR.Index = 2
        Me.mnuNotesCR.Text = "Notas Crédito"
        Me.mnuNotesCR.Visible = false
        '
        'mnuNotesDB
        '
        Me.mnuNotesDB.Index = 3
        Me.mnuNotesDB.Text = "Notas Debito"
        Me.mnuNotesDB.Visible = false
        '
        'mnuChargeNotes
        '
        Me.mnuChargeNotes.Index = 4
        Me.mnuChargeNotes.Text = "Notas de Abono y Cargo"
        Me.mnuChargeNotes.Visible = false
        '
        'mnuPaymentModified
        '
        Me.mnuPaymentModified.Index = 5
        Me.mnuPaymentModified.Text = "Modificación Formas de Pago"
        Me.mnuPaymentModified.Visible = false
        '
        'mnuBillReferences
        '
        Me.mnuBillReferences.Index = 6
        Me.mnuBillReferences.Text = "Facturación de Remisiones"
        Me.mnuBillReferences.Visible = false
        '
        'mnuSalesBudget
        '
        Me.mnuSalesBudget.Index = 7
        Me.mnuSalesBudget.Text = "Presupuesto de Ventas"
        Me.mnuSalesBudget.Visible = false
        '
        'mnuReferences
        '
        Me.mnuReferences.Index = 8
        Me.mnuReferences.Text = "Remisiones"
        Me.mnuReferences.Visible = false
        '
        'mnuRevisaTkt
        '
        Me.mnuRevisaTkt.Index = 9
        Me.mnuRevisaTkt.Text = "Revisar Tiquetes"
        Me.mnuRevisaTkt.Visible = false
        '
        'mnuChangeSalesMan
        '
        Me.mnuChangeSalesMan.Index = 10
        Me.mnuChangeSalesMan.Text = "Cambio de Vendedor en Facturas"
        Me.mnuChangeSalesMan.Visible = false
        '
        'mnuChangeIataCode
        '
        Me.mnuChangeIataCode.Index = 11
        Me.mnuChangeIataCode.Text = "Cambio Código Iata"
        Me.mnuChangeIataCode.Visible = false
        '
        'mnuChangeSupplier
        '
        Me.mnuChangeSupplier.Index = 12
        Me.mnuChangeSupplier.Text = "Cambio de Proveedor en Facturas"
        Me.mnuChangeSupplier.Visible = false
        '
        'mnuPrintVoucherCopia
        '
        Me.mnuPrintVoucherCopia.Index = 13
        Me.mnuPrintVoucherCopia.Text = "Voucher"
        Me.mnuPrintVoucherCopia.Visible = false
        '
        'mnuCambioVentaCorporativo
        '
        Me.mnuCambioVentaCorporativo.Index = 14
        Me.mnuCambioVentaCorporativo.Text = "Cambio Venta Cliente Corporativo"
        Me.mnuCambioVentaCorporativo.Visible = false
        '
        'mnuTreasury
        '
        Me.mnuTreasury.Index = 2
        Me.mnuTreasury.MenuItems.AddRange(New System.Windows.Forms.MenuItem() {Me.mnuDeposits, Me.mnuWithdrawal, Me.mnuNC, Me.mnuND, Me.mnuRC, Me.mnuBankingTransfer, Me.mnuBalances, Me.mnuTreasuryClosing, Me.mnuTreasuryC, Me.mnuEgreTarCred, Me.mnuProcTo})
        Me.mnuTreasury.Text = "&Tesorería"
        Me.mnuTreasury.Visible = false
        '
        'mnuDeposits
        '
        Me.mnuDeposits.Index = 0
        Me.mnuDeposits.MenuItems.AddRange(New System.Windows.Forms.MenuItem() {Me.nmuCustomerDeposits, Me.nmuSupplierDeposits, Me.mnuDepositDevolution, Me.mnuChangeCustomerByDeposit})
        Me.mnuDeposits.Text = "Deposito"
        Me.mnuDeposits.Visible = false
        '
        'nmuCustomerDeposits
        '
        Me.nmuCustomerDeposits.Index = 0
        Me.nmuCustomerDeposits.Text = "Depositos de Clientes"
        Me.nmuCustomerDeposits.Visible = false
        '
        'nmuSupplierDeposits
        '
        Me.nmuSupplierDeposits.Index = 1
        Me.nmuSupplierDeposits.Text = "Depositos a Proveedores"
        Me.nmuSupplierDeposits.Visible = false
        '
        'mnuDepositDevolution
        '
        Me.mnuDepositDevolution.Index = 2
        Me.mnuDepositDevolution.Text = "Devolución Depósitos de Clientes"
        Me.mnuDepositDevolution.Visible = false
        '
        'mnuChangeCustomerByDeposit
        '
        Me.mnuChangeCustomerByDeposit.Index = 3
        Me.mnuChangeCustomerByDeposit.Text = "Cambio de Cliente en Depósito"
        Me.mnuChangeCustomerByDeposit.Visible = false
        '
        'mnuWithdrawal
        '
        Me.mnuWithdrawal.Index = 1
        Me.mnuWithdrawal.Text = "Egresos"
        Me.mnuWithdrawal.Visible = false
        '
        'mnuNC
        '
        Me.mnuNC.Index = 2
        Me.mnuNC.Text = "Nota Crédito de Tesorería"
        Me.mnuNC.Visible = false
        '
        'mnuND
        '
        Me.mnuND.Index = 3
        Me.mnuND.Text = "Nota Débito de Tesorería"
        Me.mnuND.Visible = false
        '
        'mnuRC
        '
        Me.mnuRC.Index = 4
        Me.mnuRC.MenuItems.AddRange(New System.Windows.Forms.MenuItem() {Me.mnuIssueRC})
        Me.mnuRC.Text = "Recibo de Caja"
        Me.mnuRC.Visible = false
        '
        'mnuIssueRC
        '
        Me.mnuIssueRC.Index = 0
        Me.mnuIssueRC.Text = "Emitir Recibo"
        Me.mnuIssueRC.Visible = false
        '
        'mnuBankingTransfer
        '
        Me.mnuBankingTransfer.Index = 5
        Me.mnuBankingTransfer.Text = "Transferencias"
        Me.mnuBankingTransfer.Visible = false
        '
        'mnuBalances
        '
        Me.mnuBalances.Index = 6
        Me.mnuBalances.Text = "Saldos de Tesorería"
        Me.mnuBalances.Visible = false
        '
        'mnuTreasuryClosing
        '
        Me.mnuTreasuryClosing.Index = 7
        Me.mnuTreasuryClosing.Text = "Cierre de Tesoreria"
        Me.mnuTreasuryClosing.Visible = false
        '
        'mnuTreasuryC
        '
        Me.mnuTreasuryC.Index = 8
        Me.mnuTreasuryC.MenuItems.AddRange(New System.Windows.Forms.MenuItem() {Me.mnuManualC, Me.MnuAutomaticConcilation, Me.mnuPrintConciliation})
        Me.mnuTreasuryC.Text = "Conciliacion Bancaria"
        Me.mnuTreasuryC.Visible = false
        '
        'mnuManualC
        '
        Me.mnuManualC.Index = 0
        Me.mnuManualC.Text = "Conciliación Manual"
        Me.mnuManualC.Visible = false
        '
        'MnuAutomaticConcilation
        '
        Me.MnuAutomaticConcilation.Index = 1
        Me.MnuAutomaticConcilation.Text = "Concilación Automática"
        Me.MnuAutomaticConcilation.Visible = false
        '
        'mnuPrintConciliation
        '
        Me.mnuPrintConciliation.Index = 2
        Me.mnuPrintConciliation.Text = "Imprimir Conciliación"
        Me.mnuPrintConciliation.Visible = false
        '
        'mnuEgreTarCred
        '
        Me.mnuEgreTarCred.Index = 9
        Me.mnuEgreTarCred.Text = "Egresos de Tarjetas Crédito"
        Me.mnuEgreTarCred.Visible = false
        '
        'mnuProcTo
        '
        Me.mnuProcTo.Index = 10
        Me.mnuProcTo.Text = "Proceso Recibos de Tesoreria"
        Me.mnuProcTo.Visible = false
        '
        'mnuAccountsPayable
        '
        Me.mnuAccountsPayable.Index = 3
            Me.mnuAccountsPayable.MenuItems.AddRange(New System.Windows.Forms.MenuItem() {Me.mnuAccountsPayable, Me.mnuPaymentOfSupplier, Me.mnuNoteSuppliers, Me.mnuNotesDebit, Me.mnuCambioNit})
            Me.mnuAccountsPayable.Text = "C&uentas por Pagar"
            Me.mnuAccountsPayable.Visible = False

            'mnuAccountsPayable
            '
            Me.mnuAccountsPayable2.Index = 0
            Me.mnuAccountsPayable2.MenuItems.AddRange(New System.Windows.Forms.MenuItem() {Me.mnuBillsSuppliers, Me.mnuSupportDocument})
            Me.mnuAccountsPayable2.Text = "C&uentas por Pagar"
            Me.mnuAccountsPayable2.Visible = False
            '
            'mnuBillsSuppliers
            '
            Me.mnuBillsSuppliers.Index = 0
            Me.mnuBillsSuppliers.Text = "Manejo de Cuentas por Pagar"
            Me.mnuBillsSuppliers.Visible = False
            '
            'mnuSupportDocument
            '
            Me.mnuSupportDocument.Index = 1
            Me.mnuSupportDocument.Text = "Manejo de Cuentas por Pagar"
            Me.mnuSupportDocument.Visible = False
            '
            'mnuPaymentOfSupplier
            '
            Me.mnuPaymentOfSupplier.Index = 2
            Me.mnuPaymentOfSupplier.Text = "Pago Facturas Proveedores"
            Me.mnuPaymentOfSupplier.Visible = False
            '
            'mnuNoteSuppliers
            '
            Me.mnuNoteSuppliers.Index = 3
            Me.mnuNoteSuppliers.Text = "Notas Crédito"
            Me.mnuNoteSuppliers.Visible = False
            '
            'mnuNotesDebit
            '
            Me.mnuNotesDebit.Index = 4
            Me.mnuNotesDebit.Text = "Notas Débito"
        Me.mnuNotesDebit.Visible = False
            '
            'mnuCambioNit
            '
            Me.mnuCambioNit.Index = 5
            Me.mnuCambioNit.Text = "Cambio de proveedor en factura CXP"
        Me.mnuCambioNit.Visible = false
        '
        'mnuPortofolio
        '
        Me.mnuPortofolio.Index = 4
        Me.mnuPortofolio.MenuItems.AddRange(New System.Windows.Forms.MenuItem() {Me.mnuCustomerPortofolio, Me.mnuSupplierPortofolio})
        Me.mnuPortofolio.Text = "Ca&rtera"
        Me.mnuPortofolio.Visible = false
        '
        'mnuCustomerPortofolio
        '
        Me.mnuCustomerPortofolio.Index = 0
        Me.mnuCustomerPortofolio.Text = "&Clientes"
        Me.mnuCustomerPortofolio.Visible = false
        '
        'mnuSupplierPortofolio
        '
        Me.mnuSupplierPortofolio.Index = 1
        Me.mnuSupplierPortofolio.Text = "&Proveedores"
        Me.mnuSupplierPortofolio.Visible = false
        '
        'mnuAccounting
        '
        Me.mnuAccounting.Index = 5
        Me.mnuAccounting.MenuItems.AddRange(New System.Windows.Forms.MenuItem() {Me.mnuMovement, Me.MNUCODDIAN, Me.mnucierre, Me.mnuCalInflation, Me.ReThirdParty, Me.mnuImportMov, Me.mnuConAer, Me.mnuConALKOSTO})
        Me.mnuAccounting.Text = "&Contabilidad"
        Me.mnuAccounting.Visible = false
        '
        'mnuMovement
        '
        Me.mnuMovement.Index = 0
        Me.mnuMovement.Text = "Movimiento Contable"
        Me.mnuMovement.Visible = false
        '
        'MNUCODDIAN
        '
        Me.MNUCODDIAN.Index = 1
        Me.MNUCODDIAN.MenuItems.AddRange(New System.Windows.Forms.MenuItem() {Me.mnuConfigDian, Me.mnuGeneraDian})
        Me.MNUCODDIAN.Text = "Medios Magnéticos"
        Me.MNUCODDIAN.Visible = false
        '
        'mnuConfigDian
        '
        Me.mnuConfigDian.Index = 0
        Me.mnuConfigDian.Text = "Configuración"
        Me.mnuConfigDian.Visible = false
        '
        'mnuGeneraDian
        '
        Me.mnuGeneraDian.Index = 1
        Me.mnuGeneraDian.Text = "Generación Medios Magnéticos"
        Me.mnuGeneraDian.Visible = false
        '
        'mnucierre
        '
        Me.mnucierre.Index = 2
        Me.mnucierre.MenuItems.AddRange(New System.Windows.Forms.MenuItem() {Me.mnuCancela, Me.mnuPeriodo, Me.mnuCierreOtras})
        Me.mnucierre.Text = "Cierres"
        Me.mnucierre.Visible = false
        '
        'mnuCancela
        '
        Me.mnuCancela.Index = 0
        Me.mnuCancela.Text = "Comprobante de Cancelación"
        Me.mnuCancela.Visible = false
        '
        'mnuPeriodo
        '
        Me.mnuPeriodo.Index = 1
        Me.mnuPeriodo.Text = "Cierre de Periodo"
        Me.mnuPeriodo.Visible = false
        '
        'mnuCierreOtras
        '
        Me.mnuCierreOtras.Index = 2
        Me.mnuCierreOtras.Text = "Cierre Otras Cuentas"
        Me.mnuCierreOtras.Visible = false
        '
        'mnuCalInflation
        '
        Me.mnuCalInflation.Index = 3
        Me.mnuCalInflation.Text = "Cálculo Ajuste por Inflación"
        Me.mnuCalInflation.Visible = false
        '
        'ReThirdParty
        '
        Me.ReThirdParty.Index = 4
        Me.ReThirdParty.Text = "Reclasificacion de Nits"
        Me.ReThirdParty.Visible = false
        '
        'mnuImportMov
        '
        Me.mnuImportMov.Index = 5
        Me.mnuImportMov.Text = "Importacion Movimiento Contable"
        Me.mnuImportMov.Visible = false
        '
        'mnuConAer
        '
        Me.mnuConAer.Index = 6
        Me.mnuConAer.Text = "Generar Comprobante de Reportes"
        Me.mnuConAer.Visible = false
        '
        'mnuConALKOSTO
        '
        Me.mnuConALKOSTO.Index = 7
        Me.mnuConALKOSTO.Text = "Interfaz Contable ALKOSTO"
        Me.mnuConALKOSTO.Visible = false
        '
        'mnuReports
        '
        Me.mnuReports.Index = 6
        Me.mnuReports.MenuItems.AddRange(New System.Windows.Forms.MenuItem() {Me.mnuAccountingReports, Me.mnuReportPortofolio, Me.mnuTreasuryReports1, Me.mnuReportStockTicket, Me.mnu_lista, Me.mnuReportCXP, Me.mnu_interface, Me.mnuVentas, Me.mnuInfoAdmon})
        Me.mnuReports.Text = "&Informes"
        Me.mnuReports.Visible = false
        '
        'mnuAccountingReports
        '
        Me.mnuAccountingReports.Index = 0
        Me.mnuAccountingReports.MenuItems.AddRange(New System.Windows.Forms.MenuItem() {Me.mnuOficials, Me.mnuOperaConta, Me.mnuCountableBudgetReport, Me.MnArchivoTxtContable})
        Me.mnuAccountingReports.Text = "C&ontabilidad"
        Me.mnuAccountingReports.Visible = false
        '
        'mnuOficials
        '
        Me.mnuOficials.Index = 0
        Me.mnuOficials.MenuItems.AddRange(New System.Windows.Forms.MenuItem() {Me.mnuDiaryBook, Me.mnuAuxiliarBook, Me.mnuGreaterBook, Me.mnuBalanceAndPyG, Me.mnuNumOfi})
        Me.mnuOficials.Text = "Informes Oficiales"
        Me.mnuOficials.Visible = false
        '
        'mnuDiaryBook
        '
        Me.mnuDiaryBook.Index = 0
        Me.mnuDiaryBook.Text = "Libro diario"
        Me.mnuDiaryBook.Visible = false
        '
        'mnuAuxiliarBook
        '
        Me.mnuAuxiliarBook.Index = 1
        Me.mnuAuxiliarBook.Text = "Libro auxiliar"
        Me.mnuAuxiliarBook.Visible = false
        '
        'mnuGreaterBook
        '
        Me.mnuGreaterBook.Index = 2
        Me.mnuGreaterBook.Text = "Libro Mayor y Balance"
        Me.mnuGreaterBook.Visible = false
        '
        'mnuBalanceAndPyG
        '
        Me.mnuBalanceAndPyG.Index = 3
        Me.mnuBalanceAndPyG.Text = "Balance y Estado de Resultados"
        Me.mnuBalanceAndPyG.Visible = false
        '
        'mnuNumOfi
        '
        Me.mnuNumOfi.Index = 4
        Me.mnuNumOfi.Text = "Numerar Libros Oficiales"
        Me.mnuNumOfi.Visible = false
        '
        'mnuOperaConta
        '
        Me.mnuOperaConta.Index = 1
        Me.mnuOperaConta.MenuItems.AddRange(New System.Windows.Forms.MenuItem() {Me.mnuIvaRetencion, Me.mnuRetencion, Me.mnuCenCosto, Me.mnuAlterno, Me.mnuReportsDocuments, Me.mnuPYGByCostCenter, Me.mnuComparaPyG})
        Me.mnuOperaConta.Text = "Operación Contabilidad"
        Me.mnuOperaConta.Visible = false
        '
        'mnuIvaRetencion
        '
        Me.mnuIvaRetencion.Index = 0
        Me.mnuIvaRetencion.Text = "IVA y Retenciones"
        Me.mnuIvaRetencion.Visible = false
        '
        'mnuRetencion
        '
        Me.mnuRetencion.Index = 1
        Me.mnuRetencion.Text = "Certificados de retención"
        Me.mnuRetencion.Visible = false
        '
        'mnuCenCosto
        '
        Me.mnuCenCosto.Index = 2
        Me.mnuCenCosto.Text = "Centros de Costo"
        Me.mnuCenCosto.Visible = false
        '
        'mnuAlterno
        '
        Me.mnuAlterno.Index = 3
        Me.mnuAlterno.Text = "Códigos Alternos"
        Me.mnuAlterno.Visible = false
        '
        'mnuReportsDocuments
        '
        Me.mnuReportsDocuments.Index = 4
        Me.mnuReportsDocuments.Text = "Movimiento Contable por Documento"
        Me.mnuReportsDocuments.Visible = false
        '
        'mnuPYGByCostCenter
        '
        Me.mnuPYGByCostCenter.Index = 5
        Me.mnuPYGByCostCenter.Text = "Estado de Resultados por Centros de Costo"
        Me.mnuPYGByCostCenter.Visible = false
        '
        'mnuComparaPyG
        '
        Me.mnuComparaPyG.Index = 6
        Me.mnuComparaPyG.Text = "Estado de Resultados Comparativo"
        Me.mnuComparaPyG.Visible = false
        '
        'mnuCountableBudgetReport
        '
        Me.mnuCountableBudgetReport.Index = 2
        Me.mnuCountableBudgetReport.Text = "Presupuesto de Gastos"
        Me.mnuCountableBudgetReport.Visible = false
        '
        'MnArchivoTxtContable
        '
        Me.MnArchivoTxtContable.Index = 3
        Me.MnArchivoTxtContable.Text = "Archivo Txt Contable"
        Me.MnArchivoTxtContable.Visible = false
        '
        'mnuReportPortofolio
        '
        Me.mnuReportPortofolio.Index = 1
        Me.mnuReportPortofolio.MenuItems.AddRange(New System.Windows.Forms.MenuItem() {Me.mnuAnalisisPortofolio, Me.mnuEstadodecta, Me.mnuCartofiel, Me.mnuExtractMovement, Me.MnuRptRotacionCartera, Me.MnuAcountState, Me.mnuAccountMovement})
        Me.mnuReportPortofolio.Text = "Cartera"
        Me.mnuReportPortofolio.Visible = false
        '
        'mnuAnalisisPortofolio
        '
        Me.mnuAnalisisPortofolio.Index = 0
        Me.mnuAnalisisPortofolio.MenuItems.AddRange(New System.Windows.Forms.MenuItem() {Me.mnuCustomerAnalis, Me.mnuSupplierAnalis, Me.mnuCustomerbyCCenter, Me.mnuCarVenMes})
        Me.mnuAnalisisPortofolio.Text = "Analisis"
        Me.mnuAnalisisPortofolio.Visible = false
        '
        'mnuCustomerAnalis
        '
        Me.mnuCustomerAnalis.Index = 0
        Me.mnuCustomerAnalis.Text = "Clientes"
        Me.mnuCustomerAnalis.Visible = false
        '
        'mnuSupplierAnalis
        '
        Me.mnuSupplierAnalis.Index = 1
        Me.mnuSupplierAnalis.Text = "Pro&veedores"
        Me.mnuSupplierAnalis.Visible = false
        '
        'mnuCustomerbyCCenter
        '
        Me.mnuCustomerbyCCenter.Index = 2
        Me.mnuCustomerbyCCenter.Text = "Clientes por Centro de Costo"
        Me.mnuCustomerbyCCenter.Visible = false
        '
        'mnuCarVenMes
        '
        Me.mnuCarVenMes.Index = 3
        Me.mnuCarVenMes.Text = "Cartera Vencida por Mes"
        Me.mnuCarVenMes.Visible = false
        '
        'mnuEstadodecta
        '
        Me.mnuEstadodecta.Index = 1
        Me.mnuEstadodecta.Text = "Estado de Cuenta"
        Me.mnuEstadodecta.Visible = false
        '
        'mnuCartofiel
        '
        Me.mnuCartofiel.Index = 2
        Me.mnuCartofiel.Text = "Por Vendedor"
        Me.mnuCartofiel.Visible = false
        '
        'mnuExtractMovement
        '
        Me.mnuExtractMovement.Index = 3
        Me.mnuExtractMovement.Text = "Extractos y Movimientos"
        Me.mnuExtractMovement.Visible = false
        '
        'MnuRptRotacionCartera
        '
        Me.MnuRptRotacionCartera.Index = 4
        Me.MnuRptRotacionCartera.Text = "Rotación de Cartera"
        Me.MnuRptRotacionCartera.Visible = false
        '
        'MnuAcountState
        '
        Me.MnuAcountState.Index = 5
        Me.MnuAcountState.Text = "Informe estado de cuenta"
        Me.MnuAcountState.Visible = false
        '
        'mnuAccountMovement
        '
        Me.mnuAccountMovement.Index = 6
        Me.mnuAccountMovement.Text = "Movimiento Cuentas por Cobrar"
        Me.mnuAccountMovement.Visible = false
        '
        'mnuTreasuryReports1
        '
        Me.mnuTreasuryReports1.Index = 2
        Me.mnuTreasuryReports1.MenuItems.AddRange(New System.Windows.Forms.MenuItem() {Me.mnuBanks, Me.mnuCashMovement, Me.mnuRT, Me.mnuBanksBalance, Me.mnuAuxiliarBankingBook, Me.mnuDeposit})
        Me.mnuTreasuryReports1.Text = "Tesoreria"
        Me.mnuTreasuryReports1.Visible = false
        '
        'mnuBanks
        '
        Me.mnuBanks.Index = 0
        Me.mnuBanks.Text = "Libro de Bancos"
        Me.mnuBanks.Visible = false
        '
        'mnuCashMovement
        '
        Me.mnuCashMovement.Index = 1
        Me.mnuCashMovement.Text = "Movimiento de Caja"
        Me.mnuCashMovement.Visible = false
        '
        'mnuRT
        '
        Me.mnuRT.Index = 2
        Me.mnuRT.Text = "Recibos de Tesorería"
        Me.mnuRT.Visible = false
        '
        'mnuBanksBalance
        '
        Me.mnuBanksBalance.Index = 3
        Me.mnuBanksBalance.Text = "Saldos Bancarios"
        Me.mnuBanksBalance.Visible = false
        '
        'mnuAuxiliarBankingBook
        '
        Me.mnuAuxiliarBankingBook.Index = 4
        Me.mnuAuxiliarBankingBook.Text = "Libro Auxiliar de Bancos"
        Me.mnuAuxiliarBankingBook.Visible = false
        '
        'mnuDeposit
        '
        Me.mnuDeposit.Index = 5
        Me.mnuDeposit.MenuItems.AddRange(New System.Windows.Forms.MenuItem() {Me.mnuReportDepositNumberCustomer, Me.mnuDepositMovementCustomer, Me.mnuDepositNumberSupplier, Me.mnuDepositMovementSupplier})
        Me.mnuDeposit.Text = "Depósitos"
        Me.mnuDeposit.Visible = false
        '
        'mnuReportDepositNumberCustomer
        '
        Me.mnuReportDepositNumberCustomer.Index = 0
        Me.mnuReportDepositNumberCustomer.Text = "Por Numero de Depósito Cliente"
        Me.mnuReportDepositNumberCustomer.Visible = false
        '
        'mnuDepositMovementCustomer
        '
        Me.mnuDepositMovementCustomer.Index = 1
        Me.mnuDepositMovementCustomer.Text = "Depósito con Movimiento de Cliente"
        Me.mnuDepositMovementCustomer.Visible = false
        '
        'mnuDepositNumberSupplier
        '
        Me.mnuDepositNumberSupplier.Index = 2
        Me.mnuDepositNumberSupplier.Text = "Numero de Depósito Proveedor"
        Me.mnuDepositNumberSupplier.Visible = false
        '
        'mnuDepositMovementSupplier
        '
        Me.mnuDepositMovementSupplier.Index = 3
        Me.mnuDepositMovementSupplier.Text = "Depósito con Movimiento de Proveedor"
        Me.mnuDepositMovementSupplier.Visible = false
        '
        'mnuReportStockTicket
        '
        Me.mnuReportStockTicket.Index = 3
        Me.mnuReportStockTicket.MenuItems.AddRange(New System.Windows.Forms.MenuItem() {Me.mnuControlOfTicketDeliveries, Me.mnuAnnulledTickets, Me.mnuNoSoldTicket, Me.mnuSaldosTiquete})
        Me.mnuReportStockTicket.Text = "Tiquetes"
        Me.mnuReportStockTicket.Visible = false
        '
        'mnuControlOfTicketDeliveries
        '
        Me.mnuControlOfTicketDeliveries.Index = 0
        Me.mnuControlOfTicketDeliveries.Text = "Control de Tiquetes"
        Me.mnuControlOfTicketDeliveries.Visible = false
        '
        'mnuAnnulledTickets
        '
        Me.mnuAnnulledTickets.Index = 1
        Me.mnuAnnulledTickets.Text = "Tiquetes Anulados"
        Me.mnuAnnulledTickets.Visible = false
        '
        'mnuNoSoldTicket
        '
        Me.mnuNoSoldTicket.Index = 2
        Me.mnuNoSoldTicket.Text = "Saltos de Tiquete"
        Me.mnuNoSoldTicket.Visible = false
        '
        'mnuSaldosTiquete
        '
        Me.mnuSaldosTiquete.Index = 3
        Me.mnuSaldosTiquete.Text = "Saldos de Tiquetes"
        Me.mnuSaldosTiquete.Visible = false
        '
        'mnu_lista
        '
        Me.mnu_lista.Index = 4
        Me.mnu_lista.Text = "Listados"
        Me.mnu_lista.Visible = false
        '
        'mnuReportCXP
        '
        Me.mnuReportCXP.Index = 5
        Me.mnuReportCXP.Text = "Informe de Pagos Cuentas por Pagar"
        Me.mnuReportCXP.Visible = false
        '
        'mnu_interface
        '
        Me.mnu_interface.Index = 6
        Me.mnu_interface.MenuItems.AddRange(New System.Windows.Forms.MenuItem() {Me.mnu_SalesInterface})
        Me.mnu_interface.Text = "Interfaces"
        Me.mnu_interface.Visible = false
        '
        'mnu_SalesInterface
        '
        Me.mnu_SalesInterface.Index = 0
        Me.mnu_SalesInterface.Text = "Inferfaz de Ventas"
        Me.mnu_SalesInterface.Visible = false
        '
        'mnuVentas
        '
        Me.mnuVentas.Index = 7
        Me.mnuVentas.MenuItems.AddRange(New System.Windows.Forms.MenuItem() {Me.mnuRepCliente, Me.mnuEstadistica, Me.mnuControl, Me.mnuRepProvee, Me.mnuRepVendedor, Me.mnuDocImprime, Me.mnuGenPlano})
        Me.mnuVentas.Text = "Ventas"
        Me.mnuVentas.Visible = false
        '
        'mnuRepCliente
        '
        Me.mnuRepCliente.Index = 0
        Me.mnuRepCliente.MenuItems.AddRange(New System.Windows.Forms.MenuItem() {Me.mnuGastoAer, Me.mnuRanking, Me.mnuClientCenCost, Me.mnuClientEmpleado, Me.mnuClientProdProvee, Me.mnuVenGrupo, Me.mnuClienPax, Me.mnuFacClien, Me.mnuClientAerRuta, Me.mnuCustomerSalesTicketsOTher, Me.mnuCustomerSalesSupplier})
        Me.mnuRepCliente.Text = "Informes de Clientes"
        Me.mnuRepCliente.Visible = false
        '
        'mnuGastoAer
        '
        Me.mnuGastoAer.Index = 0
        Me.mnuGastoAer.Text = "Analisis de Gasto Aereo"
        Me.mnuGastoAer.Visible = false
        '
        'mnuRanking
        '
        Me.mnuRanking.Index = 1
        Me.mnuRanking.Text = "Ranking de Clientes"
        Me.mnuRanking.Visible = false
        '
        'mnuClientCenCost
        '
        Me.mnuClientCenCost.Index = 2
        Me.mnuClientCenCost.Text = "Ventas por Cliente - Centro de Costos"
        Me.mnuClientCenCost.Visible = false
        '
        'mnuClientEmpleado
        '
        Me.mnuClientEmpleado.Index = 3
        Me.mnuClientEmpleado.Text = "Ventas por Cliente por Empleado"
        Me.mnuClientEmpleado.Visible = false
        '
        'mnuClientProdProvee
        '
        Me.mnuClientProdProvee.Index = 4
        Me.mnuClientProdProvee.Text = "Ventas por Cliente por Producto - Proveedor"
        Me.mnuClientProdProvee.Visible = false
        '
        'mnuVenGrupo
        '
        Me.mnuVenGrupo.Index = 5
        Me.mnuVenGrupo.Text = "Ventas por Grupo Empresarial"
        Me.mnuVenGrupo.Visible = false
        '
        'mnuClienPax
        '
        Me.mnuClienPax.Index = 6
        Me.mnuClienPax.Text = "Ventas por Cliente - Pasajero"
        Me.mnuClienPax.Visible = false
        '
        'mnuFacClien
        '
        Me.mnuFacClien.Index = 7
        Me.mnuFacClien.Text = "Facturacion por Cliente"
        Me.mnuFacClien.Visible = false
        '
        'mnuClientAerRuta
        '
        Me.mnuClientAerRuta.Index = 8
        Me.mnuClientAerRuta.Text = "Venta por Cliente - Aerolinea - Ruta"
        Me.mnuClientAerRuta.Visible = false
        '
        'mnuCustomerSalesTicketsOTher
        '
        Me.mnuCustomerSalesTicketsOTher.Index = 9
        Me.mnuCustomerSalesTicketsOTher.Text = "Ventas tiquetes y servicios"
        Me.mnuCustomerSalesTicketsOTher.Visible = false
        '
        'mnuCustomerSalesSupplier
        '
        Me.mnuCustomerSalesSupplier.Index = 10
        Me.mnuCustomerSalesSupplier.Text = "Ventas por Aerolínea"
        Me.mnuCustomerSalesSupplier.Visible = false
        '
        'mnuEstadistica
        '
        Me.mnuEstadistica.Index = 1
        Me.mnuEstadistica.MenuItems.AddRange(New System.Windows.Forms.MenuItem() {Me.mnuVenConve, Me.mnuVenProvVou, Me.mnuDesSuc, Me.mnuSucTipVenta, Me.mnuVenAnuClase, Me.mnuVenProSer, Me.mnuVenAerRuta, Me.mnuPartAer, Me.mnuDisAerRuta, Me.mnuCompSuc, Me.mnuDisDesAer, Me.mnuMenVenProd, Me.mnuVenAnuAer, Me.mnuResumenVentasAerolinea, Me.mnuEstadisticoVentasExcel, Me.mnuEstadisticoVentasCliAnual})
        Me.mnuEstadistica.Text = "Estadisticas"
        Me.mnuEstadistica.Visible = false
        '
        'mnuVenConve
        '
        Me.mnuVenConve.Index = 0
        Me.mnuVenConve.Text = "Ventas por Convenio"
        Me.mnuVenConve.Visible = false
        '
        'mnuVenProvVou
        '
        Me.mnuVenProvVou.Index = 1
        Me.mnuVenProvVou.Text = "Ventas por Proveedor del Voucher"
        Me.mnuVenProvVou.Visible = false
        '
        'mnuDesSuc
        '
        Me.mnuDesSuc.Index = 2
        Me.mnuDesSuc.Text = "Destinos por Sucursal"
        Me.mnuDesSuc.Visible = false
        '
        'mnuSucTipVenta
        '
        Me.mnuSucTipVenta.Index = 3
        Me.mnuSucTipVenta.Text = "Sucursal - Tipo de Venta"
        Me.mnuSucTipVenta.Visible = false
        '
        'mnuVenAnuClase
        '
        Me.mnuVenAnuClase.Index = 4
        Me.mnuVenAnuClase.Text = "Ventas Anuales por Aerolinea - Clase"
        Me.mnuVenAnuClase.Visible = false
        '
        'mnuVenProSer
        '
        Me.mnuVenProSer.Index = 5
        Me.mnuVenProSer.Text = "Ventas por Proveedor del Servicio"
        Me.mnuVenProSer.Visible = false
        '
        'mnuVenAerRuta
        '
        Me.mnuVenAerRuta.Index = 6
        Me.mnuVenAerRuta.Text = "Ventas por Aerolinea - Ruta"
        Me.mnuVenAerRuta.Visible = false
        '
        'mnuPartAer
        '
        Me.mnuPartAer.Index = 7
        Me.mnuPartAer.Text = "Participacion por Aerolinea"
        Me.mnuPartAer.Visible = false
        '
        'mnuDisAerRuta
        '
        Me.mnuDisAerRuta.Index = 8
        Me.mnuDisAerRuta.Text = "Distribucion Aerolineas - Ruta"
        Me.mnuDisAerRuta.Visible = false
        '
        'mnuCompSuc
        '
        Me.mnuCompSuc.Index = 9
        Me.mnuCompSuc.Text = "Comparativo de Sucursales"
        Me.mnuCompSuc.Visible = false
        '
        'mnuDisDesAer
        '
        Me.mnuDisDesAer.Index = 10
        Me.mnuDisDesAer.Text = "Distribucion de Destinos por Aerolinea"
        Me.mnuDisDesAer.Visible = false
        '
        'mnuMenVenProd
        '
        Me.mnuMenVenProd.Index = 11
        Me.mnuMenVenProd.Text = "Comparativo Mensual de Ventas por Producto"
        Me.mnuMenVenProd.Visible = false
        '
        'mnuVenAnuAer
        '
        Me.mnuVenAnuAer.Index = 12
        Me.mnuVenAnuAer.Text = "Ventas Anuales por Aerolinea"
        Me.mnuVenAnuAer.Visible = false
        '
        'mnuResumenVentasAerolinea
        '
        Me.mnuResumenVentasAerolinea.Index = 13
        Me.mnuResumenVentasAerolinea.ShowShortcut = false
        Me.mnuResumenVentasAerolinea.Text = "Resumen ventas por Aerolinea"
        Me.mnuResumenVentasAerolinea.Visible = false
        '
        'mnuEstadisticoVentasExcel
        '
        Me.mnuEstadisticoVentasExcel.Index = 14
        Me.mnuEstadisticoVentasExcel.Text = "Informe ventas en excel"
        Me.mnuEstadisticoVentasExcel.Visible = false
        '
        'mnuEstadisticoVentasCliAnual
        '
        Me.mnuEstadisticoVentasCliAnual.Index = 15
        Me.mnuEstadisticoVentasCliAnual.Text = "Ventas por cliente anual"
        Me.mnuEstadisticoVentasCliAnual.Visible = false
        '
        'mnuControl
        '
        Me.mnuControl.Index = 2
        Me.mnuControl.MenuItems.AddRange(New System.Windows.Forms.MenuItem() {Me.mnuCompInfDia, Me.mnuFacSinRec, Me.mnuDiaOperacion, Me.mnuExpeEspe, Me.mnuDebiCredi, Me.mnuInfFactu, Me.mnuSopPago, Me.mnuFacSucur, Me.mnuFacProveee, Me.mnuFacOtroProd, Me.mnuFacSucTipProd, Me.mnuSucFacSub, Me.mnuRemRem, Me.mnuFacProvProdU, Me.mnuVenDetalle, Me.mnuCliInacti, Me.mnuTA, Me.mnuControlDiario, Me.mnuRemuneraCombustible, Me.MnuNotasAboCar})
        Me.mnuControl.Text = "Control"
        Me.mnuControl.Visible = false
        '
        'mnuCompInfDia
        '
        Me.mnuCompInfDia.Index = 0
        Me.mnuCompInfDia.Text = "Comprobante Informe Diario"
        Me.mnuCompInfDia.Visible = false
        '
        'mnuFacSinRec
        '
        Me.mnuFacSinRec.Index = 1
        Me.mnuFacSinRec.Text = "Facturas sin Recibo de Caja"
        Me.mnuFacSinRec.Visible = false
        '
        'mnuDiaOperacion
        '
        Me.mnuDiaOperacion.Index = 2
        Me.mnuDiaOperacion.Text = "Diario de Operaciones"
        Me.mnuDiaOperacion.Visible = false
        '
        'mnuExpeEspe
        '
        Me.mnuExpeEspe.Index = 3
        Me.mnuExpeEspe.Text = "Expedientes"
        Me.mnuExpeEspe.Visible = false
        '
        'mnuDebiCredi
        '
        Me.mnuDebiCredi.Index = 4
        Me.mnuDebiCredi.Text = "Informe Notas Debito - Credito"
        Me.mnuDebiCredi.Visible = false
        '
        'mnuInfFactu
        '
        Me.mnuInfFactu.Index = 5
        Me.mnuInfFactu.Text = "Informe de Facturacion"
        Me.mnuInfFactu.Visible = false
        '
        'mnuSopPago
        '
        Me.mnuSopPago.Index = 6
        Me.mnuSopPago.Text = "Soporte de Pagos"
        Me.mnuSopPago.Visible = false
        '
        'mnuFacSucur
        '
        Me.mnuFacSucur.Index = 7
        Me.mnuFacSucur.Text = "Facturacion por Sucursal"
        Me.mnuFacSucur.Visible = false
        '
        'mnuFacProveee
        '
        Me.mnuFacProveee.Index = 8
        Me.mnuFacProveee.Text = "Facturacion por Proveedor"
        Me.mnuFacProveee.Visible = false
        '
        'mnuFacOtroProd
        '
        Me.mnuFacOtroProd.Index = 9
        Me.mnuFacOtroProd.Text = "Facturacion de Otros Productos"
        Me.mnuFacOtroProd.Visible = false
        '
        'mnuFacSucTipProd
        '
        Me.mnuFacSucTipProd.Index = 10
        Me.mnuFacSucTipProd.Text = "Facturacion por Sucursal - Tipo de Sub Producto"
        Me.mnuFacSucTipProd.Visible = false
        '
        'mnuSucFacSub
        '
        Me.mnuSucFacSub.Index = 11
        Me.mnuSucFacSub.Text = "Facturacion por Sucursal - Producto"
        Me.mnuSucFacSub.Visible = false
        '
        'mnuRemRem
        '
        Me.mnuRemRem.Index = 12
        Me.mnuRemRem.Text = "Remisiones"
        Me.mnuRemRem.Visible = false
        '
        'mnuFacProvProdU
        '
        Me.mnuFacProvProdU.Index = 13
        Me.mnuFacProvProdU.Text = "Facturacion por Proveedor - Producto"
        Me.mnuFacProvProdU.Visible = false
        '
        'mnuVenDetalle
        '
        Me.mnuVenDetalle.Index = 14
        Me.mnuVenDetalle.Text = "Ventas Detalladas"
        Me.mnuVenDetalle.Visible = false
        '
        'mnuCliInacti
        '
        Me.mnuCliInacti.Index = 15
        Me.mnuCliInacti.Text = "Clientes Inactivos"
        Me.mnuCliInacti.Visible = false
        '
        'mnuTA
        '
        Me.mnuTA.Index = 16
        Me.mnuTA.Text = "Tarifa Administrativa"
        Me.mnuTA.Visible = false
        '
        'mnuControlDiario
        '
        Me.mnuControlDiario.Index = 17
        Me.mnuControlDiario.Text = "Control Diario"
        Me.mnuControlDiario.Visible = false
        '
        'mnuRemuneraCombustible
        '
        Me.mnuRemuneraCombustible.Index = 18
        Me.mnuRemuneraCombustible.Text = "Remuneracion Combustible"
        '
        'MnuNotasAboCar
        '
        Me.MnuNotasAboCar.Index = 19
        Me.MnuNotasAboCar.Text = "Notas de Abono y Cargo"
        '
        'mnuRepProvee
        '
        Me.mnuRepProvee.Index = 3
        Me.mnuRepProvee.MenuItems.AddRange(New System.Windows.Forms.MenuItem() {Me.mnuPlanespeTieneE, Me.mnuBSPRep, Me.mnuEstCuentAgg, Me.mnuNacrepAer, Me.mnuInterAerRep, Me.mnuNoVenRep})
        Me.mnuRepProvee.Text = "Reportes Aerolineas y Proveedores"
        Me.mnuRepProvee.Visible = false
        '
        'mnuPlanespeTieneE
        '
        Me.mnuPlanespeTieneE.Index = 0
        Me.mnuPlanespeTieneE.Text = "Reporte de Planes Especiales"
        Me.mnuPlanespeTieneE.Visible = false
        '
        'mnuBSPRep
        '
        Me.mnuBSPRep.Index = 1
        Me.mnuBSPRep.Text = "Reporte de Ventas BSP"
        Me.mnuBSPRep.Visible = false
        '
        'mnuEstCuentAgg
        '
        Me.mnuEstCuentAgg.Index = 2
        Me.mnuEstCuentAgg.Text = "Estado de cuenta del Agente (BSP)"
        Me.mnuEstCuentAgg.Visible = false
        '
        'mnuNacrepAer
        '
        Me.mnuNacrepAer.Index = 3
        Me.mnuNacrepAer.Text = "Reporte Nacional Aerolineas"
        Me.mnuNacrepAer.Visible = false
        '
        'mnuInterAerRep
        '
        Me.mnuInterAerRep.Index = 4
        Me.mnuInterAerRep.Text = "Reporte Internacional Aerolineas"
        Me.mnuInterAerRep.Visible = false
        '
        'mnuNoVenRep
        '
        Me.mnuNoVenRep.Index = 5
        Me.mnuNoVenRep.Text = "Reporte de No Ventas"
        Me.mnuNoVenRep.Visible = false
        '
        'mnuRepVendedor
        '
        Me.mnuRepVendedor.Index = 4
        Me.mnuRepVendedor.MenuItems.AddRange(New System.Windows.Forms.MenuItem() {Me.mnucomAseVenn, Me.mnuAseVenPresu, Me.mnuVenAseVen, Me.mnuAseVenProduc, Me.mnucomissionOne, Me.mnusalesbyemployeOne})
        Me.mnuRepVendedor.Text = "Asesores y Vendedores"
        Me.mnuRepVendedor.Visible = false
        '
        'mnucomAseVenn
        '
        Me.mnucomAseVenn.Index = 0
        Me.mnucomAseVenn.Text = "Comisiones de Vendedores y Asesores"
        Me.mnucomAseVenn.Visible = false
        '
        'mnuAseVenPresu
        '
        Me.mnuAseVenPresu.Index = 1
        Me.mnuAseVenPresu.Text = "Presupuesto de Ventas por Vendedor o Asesor"
        Me.mnuAseVenPresu.Visible = false
        '
        'mnuVenAseVen
        '
        Me.mnuVenAseVen.Index = 2
        Me.mnuVenAseVen.Text = "Ventas por Vendedor o Asesor"
        Me.mnuVenAseVen.Visible = false
        '
        'mnuAseVenProduc
        '
        Me.mnuAseVenProduc.Index = 3
        Me.mnuAseVenProduc.Text = "Ventas por Vendedor o Asesor por Producto"
        Me.mnuAseVenProduc.Visible = false
        '
        'mnucomissionOne
        '
        Me.mnucomissionOne.Index = 4
        Me.mnucomissionOne.Text = "Comisiones Travel One"
        Me.mnucomissionOne.Visible = false
        '
        'mnusalesbyemployeOne
        '
        Me.mnusalesbyemployeOne.Index = 5
        Me.mnusalesbyemployeOne.Text = "Empleados Travel One"
        Me.mnusalesbyemployeOne.Visible = false
        '
        'mnuDocImprime
        '
        Me.mnuDocImprime.Index = 5
        Me.mnuDocImprime.MenuItems.AddRange(New System.Windows.Forms.MenuItem() {Me.mnuVouImpr, Me.mnuReiFactu, Me.mnuReiReci, Me.mnuReimNota, Me.mnuReinNotaDeb})
        Me.mnuDocImprime.Text = "Impresion de Documentos"
        Me.mnuDocImprime.Visible = false
        '
        'mnuVouImpr
        '
        Me.mnuVouImpr.Index = 0
        Me.mnuVouImpr.Text = "Vouchers"
        Me.mnuVouImpr.Visible = false
        '
        'mnuReiFactu
        '
        Me.mnuReiFactu.Index = 1
        Me.mnuReiFactu.Text = "Reimpresion Factura"
        Me.mnuReiFactu.Visible = false
        '
        'mnuReiReci
        '
        Me.mnuReiReci.Index = 2
        Me.mnuReiReci.Text = "Reimpresion Recibos"
        Me.mnuReiReci.Visible = false
        '
        'mnuReimNota
        '
        Me.mnuReimNota.Index = 3
        Me.mnuReimNota.Text = "Reimpresion Notas Credito"
        Me.mnuReimNota.Visible = false
        '
        'mnuReinNotaDeb
        '
        Me.mnuReinNotaDeb.Index = 4
        Me.mnuReinNotaDeb.Text = "Reimpresion Notas Debito"
        Me.mnuReinNotaDeb.Visible = false
        '
        'mnuGenPlano
        '
        Me.mnuGenPlano.Index = 6
        Me.mnuGenPlano.MenuItems.AddRange(New System.Windows.Forms.MenuItem() {Me.mnuPlanoVenta})
        Me.mnuGenPlano.Text = "Generación de Archivos Planos"
        Me.mnuGenPlano.Visible = false
        '
        'mnuPlanoVenta
        '
        Me.mnuPlanoVenta.Index = 0
        Me.mnuPlanoVenta.Text = "Archivo de Ventas y Clientes"
        Me.mnuPlanoVenta.Visible = false
        '
        'mnuInfoAdmon
        '
        Me.mnuInfoAdmon.Index = 8
        Me.mnuInfoAdmon.MenuItems.AddRange(New System.Windows.Forms.MenuItem() {Me.mnuRptUsersRol})
        Me.mnuInfoAdmon.Text = "Administrador"
        Me.mnuInfoAdmon.Visible = false
        '
        'mnuRptUsersRol
        '
        Me.mnuRptUsersRol.Index = 0
        Me.mnuRptUsersRol.Text = "Roles Usuarios"
        Me.mnuRptUsersRol.Visible = false
        '
        'mnuView
        '
        Me.mnuView.Index = 7
        Me.mnuView.MenuItems.AddRange(New System.Windows.Forms.MenuItem() {Me.mnuStatusBar})
        Me.mnuView.MergeOrder = 10
        Me.mnuView.Text = "V&er"
        '
        'mnuStatusBar
        '
        Me.mnuStatusBar.Checked = true
        Me.mnuStatusBar.Index = 0
        Me.mnuStatusBar.Text = "&Status Bar"
        '
        'mnuWindow
        '
        Me.mnuWindow.Index = 8
        Me.mnuWindow.MdiList = true
        Me.mnuWindow.MenuItems.AddRange(New System.Windows.Forms.MenuItem() {Me.mnuCascade, Me.mnuTileVertical, Me.mnuTileHorizontal})
        Me.mnuWindow.MergeOrder = 20
        Me.mnuWindow.Text = "Ventana&s"
        '
        'mnuCascade
        '
        Me.mnuCascade.Index = 0
        Me.mnuCascade.Text = "&Cascade"
        '
        'mnuTileVertical
        '
        Me.mnuTileVertical.Index = 1
        Me.mnuTileVertical.Text = "Tile &Vertical"
        '
        'mnuTileHorizontal
        '
        Me.mnuTileHorizontal.Index = 2
        Me.mnuTileHorizontal.Text = "Tile &Horizontal"
        '
        'mnuHelp
        '
        Me.mnuHelp.Index = 9
        Me.mnuHelp.MenuItems.AddRange(New System.Windows.Forms.MenuItem() {Me.mnuAbout})
        Me.mnuHelp.MergeOrder = 30
        Me.mnuHelp.Text = "A&yuda"
        Me.mnuHelp.Visible = false
        '
        'mnuAbout
        '
        Me.mnuAbout.Index = 0
        Me.mnuAbout.Text = "Acerca de..."
        '
        'sbarControl
        '
        Me.sbarControl.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.sbarControl.Location = New System.Drawing.Point(0, -40)
        Me.sbarControl.Margin = New System.Windows.Forms.Padding(4)
        Me.sbarControl.Name = "sbarControl"
        Me.sbarControl.Panels.AddRange(New System.Windows.Forms.StatusBarPanel() {Me.stbUsuario, Me.stbError, Me.stbInicioSesion, Me.stbVersion})
        Me.sbarControl.ShowPanels = true
        Me.sbarControl.Size = New System.Drawing.Size(1460, 40)
        Me.sbarControl.TabIndex = 1
        '
        'stbUsuario
        '
        Me.stbUsuario.Name = "stbUsuario"
        Me.stbUsuario.Width = 200
        '
        'stbError
        '
        Me.stbError.Name = "stbError"
        Me.stbError.Width = 350
        '
        'stbInicioSesion
        '
        Me.stbInicioSesion.Name = "stbInicioSesion"
        Me.stbInicioSesion.Width = 250
        '
        'stbVersion
        '
        Me.stbVersion.Name = "stbVersion"
        Me.stbVersion.Text = "StatusBarPanel1"
        '
        'imgListToolBar
        '
        Me.imgListToolBar.ImageStream = CType(resources.GetObject("imgListToolBar.ImageStream"),System.Windows.Forms.ImageListStreamer)
        Me.imgListToolBar.TransparentColor = System.Drawing.Color.Transparent
        Me.imgListToolBar.Images.SetKeyName(0, "")
        Me.imgListToolBar.Images.SetKeyName(1, "")
        Me.imgListToolBar.Images.SetKeyName(2, "")
        Me.imgListToolBar.Images.SetKeyName(3, "")
        Me.imgListToolBar.Images.SetKeyName(4, "")
        Me.imgListToolBar.Images.SetKeyName(5, "")
        Me.imgListToolBar.Images.SetKeyName(6, "")
        Me.imgListToolBar.Images.SetKeyName(7, "")
        Me.imgListToolBar.Images.SetKeyName(8, "")
        Me.imgListToolBar.Images.SetKeyName(9, "")
        Me.imgListToolBar.Images.SetKeyName(10, "")
        Me.imgListToolBar.Images.SetKeyName(11, "")
        '
        'tlbcmdFirst
        '
        Me.tlbcmdFirst.ImageIndex = 0
        Me.tlbcmdFirst.Name = "tlbcmdFirst"
        Me.tlbcmdFirst.ToolTipText = "Primero"
        '
        'tlbcmdPrevius
        '
        Me.tlbcmdPrevius.ImageIndex = 1
        Me.tlbcmdPrevius.Name = "tlbcmdPrevius"
        Me.tlbcmdPrevius.ToolTipText = "Anterior"
        '
        'tlbcmdNext
        '
        Me.tlbcmdNext.ImageIndex = 2
        Me.tlbcmdNext.Name = "tlbcmdNext"
        Me.tlbcmdNext.ToolTipText = "Siguiente"
        '
        'tlbcmdul
        '
        Me.tlbcmdul.ImageIndex = 3
        Me.tlbcmdul.Name = "tlbcmdul"
        Me.tlbcmdul.ToolTipText = "Ultimo"
        '
        'tlbcmdNew
        '
        Me.tlbcmdNew.ImageIndex = 4
        Me.tlbcmdNew.Name = "tlbcmdNew"
        Me.tlbcmdNew.ToolTipText = "Nuevo"
        '
        'tlbcmdEdit
        '
        Me.tlbcmdEdit.ImageIndex = 5
        Me.tlbcmdEdit.Name = "tlbcmdEdit"
        Me.tlbcmdEdit.ToolTipText = "Editar"
        '
        'tlbcmdSave
        '
        Me.tlbcmdSave.ImageIndex = 6
        Me.tlbcmdSave.Name = "tlbcmdSave"
        Me.tlbcmdSave.ToolTipText = "Grabar"
        '
        'tlbPrincipal
        '
        Me.tlbPrincipal.AccessibleRole = System.Windows.Forms.AccessibleRole.Application
        Me.tlbPrincipal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.tlbPrincipal.Buttons.AddRange(New System.Windows.Forms.ToolBarButton() {Me.tlbcmdFirst, Me.tlbcmdPrevius, Me.tlbcmdNext, Me.tlbcmdul, Me.tblcmdSearch, Me.tlbcmdNew, Me.tlbcmdEdit, Me.tlbcmdSave, Me.tblcmdDeshacer, Me.tlbDelete, Me.tlbcmdExit})
        Me.tlbPrincipal.ButtonSize = New System.Drawing.Size(23, 22)
        Me.tlbPrincipal.Divider = false
        Me.tlbPrincipal.DropDownArrows = true
        Me.tlbPrincipal.ImageList = Me.imgListToolBar
        Me.tlbPrincipal.Location = New System.Drawing.Point(0, 0)
        Me.tlbPrincipal.Margin = New System.Windows.Forms.Padding(4)
        Me.tlbPrincipal.Name = "tlbPrincipal"
        Me.tlbPrincipal.ShowToolTips = true
        Me.tlbPrincipal.Size = New System.Drawing.Size(1460, 53)
        Me.tlbPrincipal.TabIndex = 3
        Me.tlbPrincipal.Wrappable = false
        '
        'tblcmdSearch
        '
        Me.tblcmdSearch.ImageIndex = 8
        Me.tblcmdSearch.Name = "tblcmdSearch"
        Me.tblcmdSearch.ToolTipText = "Buscar"
        '
        'tblcmdDeshacer
        '
        Me.tblcmdDeshacer.ImageIndex = 10
        Me.tblcmdDeshacer.Name = "tblcmdDeshacer"
        Me.tblcmdDeshacer.ToolTipText = "DesHacer"
        '
        'tlbDelete
        '
        Me.tlbDelete.ImageIndex = 9
        Me.tlbDelete.Name = "tlbDelete"
        Me.tlbDelete.ToolTipText = "Borrar"
        '
        'tlbcmdExit
        '
        Me.tlbcmdExit.ImageIndex = 7
        Me.tlbcmdExit.Name = "tlbcmdExit"
        Me.tlbcmdExit.Text = "S"
        Me.tlbcmdExit.ToolTipText = "Salir"
        '
        'AppUpdater1
        '
        Me.AppUpdater1.AutoFileLoad = true
        Me.AppUpdater1.ChangeDetectionMode = Microsoft.Samples.AppUpdater.ChangeDetectionModes.ServerManifestCheck
        Me.AppUpdater1.Poller.AutoStart = false
        Me.AppUpdater1.ShowDefaultUI = true
        Me.AppUpdater1.UpdateUrl = "http://200.30.111.23/integraautomaticupdates/UpdateVersion.xml"
        '
        'frmMain
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(12!, 25!)
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(1460, 0)
        Me.Controls.Add(Me.tlbPrincipal)
        Me.Controls.Add(Me.sbarControl)
        Me.Icon = CType(resources.GetObject("$this.Icon"),System.Drawing.Icon)
        Me.IsMdiContainer = true
        Me.KeyPreview = true
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.Menu = Me.mnuMain
        Me.Name = "frmMain"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
            Me.Text = "ATIG - Finance 14.0.25420.1 built by: D14REL"
            Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.stbUsuario,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.stbError,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.stbInicioSesion,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.stbVersion,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.AppUpdater1,System.ComponentModel.ISupportInitialize).EndInit
        Me.ResumeLayout(false)
        Me.PerformLayout

End Sub

#End Region
#Region " Metodos"
		'************Verifica si existe Cierre de Tesorería *******
		Private Function VerifyIfClosed() As Boolean
            Dim objTreasury As New Treasury.clsClosing
            Try
                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.AgencyBranchID = gintTravelAgencyBranchID
                Return objTreasury.VerifyIFClosed()

            Catch ex As Exception
                MsgBox(ex.ToString)
                Return True
            Finally
                objTreasury = Nothing
            End Try
        End Function
        'Private Sub ActualizarusuariodeBDReportes()
        '    Dim objUserBD As New Users.ClsUserBD
        '    Dim objEncriop As New Integra_Base.Integra_Base.Encriptar
        '    Dim strUserBD As String = objEncriop.DesEncriptarCadena(System.Configuration.ConfigurationManager.AppSettings("UserID").ToString())
        '    Dim strPwd As String = objEncriop.DesEncriptarCadena(System.Configuration.ConfigurationManager.AppSettings("PWD").ToString())
        '    Try
        '        With objUserBD
        '            .UdlFileBackOffice = gstrBackOfficeUDLName
        '            .UserBD = Trim(strUserBD)
        '            .PasswordBD = Trim(strPwd)
        '            .NoLog = True
        '            gstrDBUser = Trim(strUserBD)
        '            gstrDBPassword = Trim(strPwd)
        '            .Save(gstrUsuario)
        '        End With
        '        objUserBD = Nothing
        '    Catch ex As Exception

        '    End Try
        'End Sub
        Private Sub StatisticForm()

            'Dim objfrmReportManagement As frmReportManagement
            'objfrmReportManagement = New frmReportManagement
            'objfrmReportManagement.MdiParent = Me
            'objfrmReportManagement.Location = CORNER
            'objfrmReportManagement.Show()
            'objfrmReportManagement = Nothing
        End Sub
        Private Sub Createmenu(ByVal PCollection As Collection, ByRef menuCol As Menu)

            Dim lobjpropiedades() As System.Reflection.PropertyInfo
            Dim lobjTipoFormulario As Type
            Dim lobjPropActual As System.Reflection.PropertyInfo
            Dim lobjMenuActual As Object
            Dim oItem As Object
            Dim forma As Object

            forma = Me
            lobjTipoFormulario = forma.GetType

            lobjpropiedades = lobjTipoFormulario.GetProperties(Reflection.BindingFlags.NonPublic + Reflection.BindingFlags.Public + Reflection.BindingFlags.Instance +
                Reflection.BindingFlags.DeclaredOnly)

            For Each lobjPropActual In lobjpropiedades

                lobjMenuActual = lobjPropActual.GetValue(forma, Nothing)

                If TypeOf lobjMenuActual Is MenuItem Then

                    For Each oItem In PCollection

                        If oItem.name = "Estadisticas de Gerencia" Then
                            blnStatistics = True
                        End If

                        If oItem.Malias.ToString.ToUpper = lobjPropActual.Name.ToUpper Then
                            lobjMenuActual.Visible = True
                        End If


                    Next

                End If

            Next

            'Dim oMnuItem As MenuItem
            'Dim oItem As Object ' o    Dim oItem As clsUser.stPermission
            'For Each oMnuItem In menuCol.MenuItems
            '    For Each oItem In PCollection
            '        If oItem.name = "Estadisticas de Gerencia" Then
            '            blnStatistics = True
            '        End If



            '        If oItem.name = oMnuItem.Text Then
            '            oMnuItem.Visible = True
            '            PCollection.Remove(oItem.Malias)
            '            If oMnuItem.IsParent Then
            '                Createmenu(PCollection, oMnuItem)
            '            End If
            '            Exit For
            '        End If
            '    Next
            'Next

        End Sub

#End Region
#Region " Eventos"
#Region " Eventos de Controles"
        Private Sub mnuAbout_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuAbout.Click
            Dim objForm As frmAcercade
            objForm = New frmAcercade
            objForm.MdiParent = Me
            objForm.Location = CORNER
            objForm.Show()
            objForm = Nothing
        End Sub

        Private Sub frmMain_KeyDown(sender As Object, e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown
            Try
                If e.KeyData = System.Windows.Forms.Keys.Control + System.Windows.Forms.Keys.Alt + System.Windows.Forms.Keys.A Then
                    Me.mnuResolutionChangeAgencyBranch.Visible = True
                End If
            Catch ex As Exception

            End Try
        End Sub


        Private Sub frmMain_Resize(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Resize
            Me.stbUsuario.Width = Me.Width * 0.22
            Me.stbInicioSesion.Width = Me.Width * 0.3
            Me.stbError.Width = Me.Width * 0.28
            Me.stbVersion.Width = Me.Width * 0.2
        End Sub
        Private Sub frmMain_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles MyBase.KeyUp
            Dim intIndex As Integer
            Dim objFormChild As Object
            objFormChild = Me.ActiveMdiChild()
            intIndex = -1
            If e.Control Then
                Select Case e.KeyCode
                    Case Keys.Home  'First
                        intIndex = 0
                    Case Keys.PageUp  'Previous
                        intIndex = 1
                    Case Keys.PageDown  'Next
                        intIndex = 2
                    Case Keys.End 'Last
                        intIndex = 3
                    Case Keys.B   'Search
                        intIndex = 4
                    Case Keys.N   'New
                        intIndex = 5
                    Case Keys.M   'Modify
                        intIndex = 6
                    Case Keys.G   'Save
                        intIndex = 7
                    Case Keys.D   'Undo
                        intIndex = 8
                    Case Keys.E   'Delete
                        intIndex = 9
                    Case Keys.S   'Exit
                        intIndex = 10
                End Select
                If Not IsNothing(objFormChild) Then
                    objFormChild.ToolBarClick(intIndex)
                End If
            End If
        End Sub


        Private Sub frmMain_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Dim Ld As String = String.Empty
            'ActualizarusuariodeBDReportes()
            Call Createmenu(gcolPermission, mnuMain)
            Ld = System.Configuration.ConfigurationManager.AppSettings("LD")
            If (Ld = "BACT") Then
                tlbPrincipal.Visible = False
                mnuAdministrator.Visible = False
                mnuSales.Visible = False
                mnuAccountsPayable.Visible = False
                mnuTreasury.Visible = False
                mnuAccounting.Visible = False
                mnuAccounting.Visible = False
                mnuPortofolio.Visible = False
                mnuReports.Visible = False
                mnuView.Visible = False
                mnuWindow.Visible = False
            End If

            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Billing_IO.dll"
            objRef.FormA = "frmFAManagement"
            objRef.mNamespace = "Billing_IO.Billing_IO"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing

            If blnStatistics = True Then
                Call StatisticForm()
            End If
            Me.Controls.Add(Me.tlbPrincipal)
            Me.stbUsuario.Text = "Usuario:" & Space(1) & gstrUsuario
            Me.stbInicioSesion.Text = "Inicio de Sesión:" & Space(1) & CType(Now, String)
            Me.stbError.Text = gstrTravelAgencyBranchName
            Me.stbVersion.Text = "Version:" & Application.ProductVersion
            Me.sbarControl.Show()

        End Sub

        Private Sub mnuCascade_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuCascade.Click
            Me.LayoutMdi(MdiLayout.Cascade)
        End Sub
        Private Sub mnuStatusBar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles mnuStatusBar.Click
            ' Toggle the visibility of the status bar.
            Dim blnShow As Boolean = Not mnuStatusBar.Checked
            mnuStatusBar.Checked = blnShow
            sbarControl.Visible = blnShow
        End Sub
        Private Sub mnuTileHorizontal_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuTileHorizontal.Click
            Me.LayoutMdi(MdiLayout.TileHorizontal)
        End Sub
        Private Sub mnuTileVertical_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuTileVertical.Click
            Me.LayoutMdi(MdiLayout.TileVertical)
        End Sub
        Private Sub mnuView_Popup(ByVal sender As Object, ByVal e As System.EventArgs) Handles mnuView.Popup
            ' Determine how to treat items on the View menu.
            mnuStatusBar.Checked = sbarControl.Visible
        End Sub

        Private Sub mnuWindow_Popup(ByVal sender As Object, ByVal e As System.EventArgs) Handles mnuWindow.Popup

            ' Enable/disable child form-handling menu items.
            Dim blnEnable As Boolean = (Me.MdiChildren.Length > 0)
            mnuCascade.Enabled = blnEnable
            mnuTileHorizontal.Enabled = blnEnable
            mnuTileVertical.Enabled = blnEnable
        End Sub

        'Private Sub frmMain_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Disposed
        '    Dim objUser As New PUser.clsUser
        '    objUser.UserCode = gintUserCode
        '    objUser.AutUDLFileName = gstrAutheticationUDLName
        '    objUser.AppUDLFileName = gstrBackOfficeUDLName
        '    objUser.UserCode = gintUserCode
        '    objUser.Login = gstrUsuario
        '    objUser.LogOut(gintAppCode)
        'End Sub
        Private Sub tlbPrincipal_ButtonClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.ToolBarButtonClickEventArgs) Handles tlbPrincipal.ButtonClick
            Dim objFormChild As Object
            objFormChild = Me.ActiveMdiChild()
            If Not (objFormChild Is Nothing) Then
                objFormChild.ToolBarClick(tlbPrincipal.Buttons.IndexOf(e.Button))
            End If
        End Sub
#End Region
#Region " Modulo Administracion"
        Private Sub mnuConsecutiveOfDocuments_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuConsecutiveOfDocuments.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Administration.dll"
            objRef.FormA = "frmConsecutiveOfDocuments"
            objRef.mNamespace = "Administration.Administration"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuUser_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuUser.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Administration.dll"
            objRef.FormA = "frmUsers"
            objRef.mNamespace = "Administration.Administration"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub nmuOffices_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Administration.dll"
            objRef.FormA = "frmOffices"
            objRef.mNamespace = "Administration.Administration"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnu_TRM_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnu_TRM.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Administration.dll"
            objRef.FormA = "frmTRM"
            objRef.mNamespace = "Administration.Administration"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuConcepts_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuConcepts.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Administration.dll"
            objRef.FormA = "frmConcepts"
            objRef.mNamespace = "Administration.Administration"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub nmuAgents_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles nmuAgents.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Administration.dll"
            objRef.FormA = "frmEmployees"
            objRef.mNamespace = "Administration.Administration"
            objRef.Parent = Me
            objRef.EmployeeTypeID = 2
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub nmuTeller_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles nmuTeller.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Administration.dll"
            objRef.FormA = "frmEmployees"
            objRef.mNamespace = "Administration.Administration"
            objRef.Parent = Me
            objRef.EmployeeTypeID = 1
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuOtherThirdparties_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuEmployeeAdministrator.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Administration.dll"
            objRef.FormA = "frmThirdParties"
            objRef.mNamespace = "Administration.Administration"
            objRef.Parent = Me
            objRef.EmployeeTypeID = 3
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuVendeOne_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Administration.dll"
            objRef.FormA = "frmEmployeesOne"
            objRef.mNamespace = "Administration.Administration"
            objRef.Parent = Me
            objRef.EmployeeTypeID = 1
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuTiqOne_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Administration.dll"
            objRef.FormA = "frmEmployeesOne"
            objRef.mNamespace = "Administration.Administration"
            objRef.Parent = Me
            objRef.EmployeeTypeID = 2
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuCustomer_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuCustomer.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Administration.dll"
            objRef.FormA = "frmCustomer"
            objRef.mNamespace = "Administration.Administration"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuCustomerCenterCost_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Administration.dll"
            objRef.FormA = "frmCustomerCenterCost"
            objRef.mNamespace = "Administration.Administration"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuCustomerReasonCode_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Administration.dll"
            objRef.FormA = "frmCustomerReasonCode"
            objRef.mNamespace = "Administration.Administration"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuCustomerEmployeeID_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Administration.dll"
            objRef.FormA = "frmCustomerEmployeeID"
            objRef.mNamespace = "Administration.Administration"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub MnuConfigurarFEE_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MnuConfigurarFEE.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Administration.dll"
            objRef.FormA = "CustomerFEE"
            objRef.mNamespace = "Administration.Administration"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub nmuSuppliers_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles nmuSuppliers.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Administration.dll"
            objRef.FormA = "frmSuppliers"
            objRef.mNamespace = "Administration.Administration"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub nmuStock_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles nmuStock.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Administration.dll"
            objRef.FormA = "frmStockTicket"
            objRef.mNamespace = "Administration.Administration"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuStockSpecial_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuStockSpecial.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Administration.dll"
            objRef.FormA = "FrmStockSpecial"
            objRef.mNamespace = "Administration.Administration"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuTicketCancellation_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuTicketCancellation.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Administration.dll"
            objRef.FormA = "frmAnulaTkt"
            objRef.mNamespace = "Administration.Administration"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuRevTkt_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuRevTkt.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Administration.dll"
            objRef.FormA = "AnnulTktRev"
            objRef.mNamespace = "Administration.Administration"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub

        Private Sub mnuProduct_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuProduct.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Administration.dll"
            objRef.FormA = "frmProducts"
            objRef.mNamespace = "Administration.Administration"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuSubProduct_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuSubProduct.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Administration.dll"
            objRef.FormA = "frmSubProducts"
            objRef.mNamespace = "Administration.Administration"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuSubProductsSupplier_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuSubProductsSupplier.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Administration.dll"
            objRef.FormA = "frmSubProductsBySupplier"
            objRef.mNamespace = "Administration.Administration"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuPlanIncentivo_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuPlanIncentivo.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Administration.dll"
            objRef.FormA = "frmPlanIncentivo"
            objRef.mNamespace = "Administration.Administration"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuCalculateCommissions_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuCalculateCommissions.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Administration.dll"
            objRef.FormA = "frmValuesOfCommissionsOfEmployees"
            objRef.mNamespace = "Administration.Administration"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuChangeCom_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuChangeCom.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Reports.dll"
            objRef.FormA = "frmChangeCommission"
            objRef.mNamespace = "Reports.Reports"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuEmployeesIncentives_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuEmployeesIncentives.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Administration.dll"
            objRef.FormA = "frmEmployeeCommission"
            objRef.mNamespace = "Administration.Administration"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub nmuAirClasses_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles nmuAirClasses.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Administration.dll"
            objRef.FormA = "frmBasicTable"
            objRef.mNamespace = "Administration.Administration"
            objRef.Parent = Me
            objRef.TableName = Integra_Base.Integra_Base.Integra_reflection.TableNameEnum.AirClasses
            objRef.FormName = "Clases Aereas"
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub nmuCreditCards_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles nmuCreditCards.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Administration.dll"
            objRef.FormA = "frmBasicTable"
            objRef.mNamespace = "Administration.Administration"
            objRef.Parent = Me
            objRef.TableName = Integra_Base.Integra_Base.Integra_reflection.TableNameEnum.PaymentCardClasses
            objRef.FormName = "Clases de Tarjeta"
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub nmuBanks_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles nmuBanks.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Administration.dll"
            objRef.FormA = "frmBasicTable"
            objRef.mNamespace = "Administration.Administration"
            objRef.Parent = Me
            objRef.TableName = Integra_Base.Integra_Base.Integra_reflection.TableNameEnum.Banks
            objRef.FormName = "Bancos"
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub nmuBankingNetworks_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles nmuBankingNetworks.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Administration.dll"
            objRef.FormA = "frmBasicTable"
            objRef.mNamespace = "Administration.Administration"
            objRef.Parent = Me
            objRef.TableName = Integra_Base.Integra_Base.Integra_reflection.TableNameEnum.BankingNetworks
            objRef.FormName = "Redes Bancarias"
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub nmuDestinations_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles nmuDestinations.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Administration.dll"
            objRef.FormA = "frmBasicTable"
            objRef.mNamespace = "Administration.Administration"
            objRef.Parent = Me
            objRef.TableName = Integra_Base.Integra_Base.Integra_reflection.TableNameEnum.Destinations
            objRef.FormName = "Destinos"
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub nmuGDS_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles nmuGDS.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Administration.dll"
            objRef.FormA = "frmBasicTable"
            objRef.mNamespace = "Administration.Administration"
            objRef.Parent = Me
            objRef.TableName = Integra_Base.Integra_Base.Integra_reflection.TableNameEnum.GDS
            objRef.FormName = "GDS"
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub nmuAccountTypes_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles nmuAccountTypes.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Administration.dll"
            objRef.FormA = "frmBasicTable"
            objRef.mNamespace = "Administration.Administration"
            objRef.Parent = Me
            objRef.TableName = Integra_Base.Integra_Base.Integra_reflection.TableNameEnum.BankAccountsTypes
            objRef.FormName = "Tipos de Cuentas Bancarias"
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub nmuThirdPartyTypes_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles nmuThirdPartyTypes.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Administration.dll"
            objRef.FormA = "frmBasicTable"
            objRef.mNamespace = "Administration.Administration"
            objRef.Parent = Me
            objRef.TableName = Integra_Base.Integra_Base.Integra_reflection.TableNameEnum.ThirdPartyTypes
            objRef.FormName = "Tipos de Terceros"
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub nmuIVA_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles nmuIVA.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Administration.dll"
            objRef.FormA = "frmBasicTable"
            objRef.mNamespace = "Administration.Administration"
            objRef.Parent = Me
            objRef.TableName = Integra_Base.Integra_Base.Integra_reflection.TableNameEnum.IVA
            objRef.FormName = "Tipos de IVA"
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub nmuBrands_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Administration.dll"
            objRef.FormA = "frmBasicTable"
            objRef.mNamespace = "Administration.Administration"
            objRef.Parent = Me
            objRef.TableName = Integra_Base.Integra_Base.Integra_reflection.TableNameEnum.GroupsOfAgencies
            objRef.FormName = "Grupos"
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub nmuCities_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles nmuCities.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Administration.dll"
            objRef.FormA = "frmCities"
            objRef.mNamespace = "Administration.Administration"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub nmuCountries_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles nmuCountries.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Administration.dll"
            objRef.FormA = "frmCountry"
            objRef.mNamespace = "Administration.Administration"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub nmuAirPorts_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles nmuAirPorts.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Administration.dll"
            objRef.FormA = "frmAirports"
            objRef.mNamespace = "Administration.Administration"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuAccountCharacteristics_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuAccountCharacteristics.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Administration.dll"
            objRef.FormA = "frmAccountCharacteristics"
            objRef.mNamespace = "Administration.Administration"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuEconomicActivities_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuEconomicActivities.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Administration.dll"
            objRef.FormA = "FrmActivitiesEconomicas"
            objRef.mNamespace = "Administration.Administration"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuSalesType_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuSalesType.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Administration.dll"
            objRef.FormA = "frmBasicTable"
            objRef.mNamespace = "Administration.Administration"
            objRef.Parent = Me
            objRef.TableName = Integra_Base.Integra_Base.Integra_reflection.TableNameEnum.SalesType
            objRef.FormName = "Tipos de Ventas"
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuTaxes_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuTaxes.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Administration.dll"
            objRef.FormA = "frmTaxes"
            objRef.mNamespace = "Administration.Administration"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuTaxPayerType_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuTaxPayerType.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Administration.dll"
            objRef.FormA = "frmBasicTable"
            objRef.mNamespace = "Administration.Administration"
            objRef.Parent = Me
            objRef.TableName = Integra_Base.Integra_Base.Integra_reflection.TableNameEnum.TaxPayerType
            objRef.FormName = "Tipo de Contribuyente"
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuZones_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuZones.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Administration.dll"
            objRef.FormA = "frmBasicTable"
            objRef.mNamespace = "Administration.Administration"
            objRef.Parent = Me
            objRef.TableName = Integra_Base.Integra_Base.Integra_reflection.TableNameEnum.Zones
            objRef.FormName = "Zonas"
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuFEEConfiguration_Click_1(sender As System.Object, e As System.EventArgs) Handles mnuFEEConfiguration.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Administration.dll"
            objRef.FormA = "frmFEEConfiguration"
            objRef.mNamespace = "Administration.Administration"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuRangoCartera_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuRangoCartera.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Reports.dll"
            objRef.FormA = "frmDiasCartera"
            objRef.mNamespace = "Reports.Reports"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuCustomerTypes_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuCustomerTypes.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Administration.dll"
            objRef.FormA = "frmBasicTable"
            objRef.mNamespace = "Administration.Administration"
            objRef.Parent = Me
            objRef.TableName = Integra_Base.Integra_Base.Integra_reflection.TableNameEnum.CustomerType
            objRef.FormName = "Tipos de Clientes"
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuCustomerGroups_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuCustomerGroups.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Administration.dll"
            objRef.FormA = "frmBasicTable"
            objRef.mNamespace = "Administration.Administration"
            objRef.Parent = Me
            objRef.TableName = Integra_Base.Integra_Base.Integra_reflection.TableNameEnum.CustomerGroup
            objRef.FormName = "Grupos Económicos"
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub MnuCodigoDANE_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MnuCodigoDANE.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Administration.dll"
            objRef.FormA = "frmCodigoDANE"
            objRef.mNamespace = "Administration.Administration"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuBankingAccounts_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuBankingAccounts.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Administration.dll"
            objRef.FormA = "frmBankingAccounts"
            objRef.mNamespace = "Administration.Administration"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuStochCheck_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuStochCheck.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Administration.dll"
            objRef.FormA = "frmCheckStock"
            objRef.mNamespace = "Administration.Administration"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuChecksPrinting_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuChecksPrinting.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Administration.dll"
            objRef.FormA = "frmChecksFormats"
            objRef.mNamespace = "Administration.Administration"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuCompanies_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuCompanies.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Administration.dll"
            objRef.FormA = "frmCompanies"
            objRef.mNamespace = "Administration.Administration"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuAccountingDocuments_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuAccountingDocuments.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Administration.dll"
            objRef.FormA = "frmAccountingDocuments"
            objRef.mNamespace = "Administration.Administration"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuCostCenter_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuCostCenter.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Administration.dll"
            objRef.FormA = "frmCenterCosts"
            objRef.mNamespace = "Administration.Administration"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuAlternatingCodes_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuAlternatingCodes.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Administration.dll"
            objRef.FormA = "frmAlternatingCodes"
            objRef.mNamespace = "Administration.Administration"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuTransactions1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuTransactions1.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Administration.dll"
            objRef.FormA = "frmTransactionsCountable"
            objRef.mNamespace = "Administration.Administration"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuAccounts_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuAccounts.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Administration.dll"
            objRef.FormA = "frmAccounts"
            objRef.mNamespace = "Administration.Administration"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuFixedTransaction_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuFixedTransaction.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Administration.dll"
            objRef.FormA = "frmFixedTransactions"
            objRef.mNamespace = "Administration.Administration"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuRegistries_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuRegistries.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Administration.dll"
            objRef.FormA = "frmRegistries"
            objRef.mNamespace = "Administration.Administration"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuInflation_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuInflation.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Administration.dll"
            objRef.FormA = "frmInflation"
            objRef.mNamespace = "Administration.Administration"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuInitialCountableBalances_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuInitialCountableBalances.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Administration.dll"
            objRef.FormA = "frmInitialCountableBalances"
            objRef.mNamespace = "Administration.Administration"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuCountableBudget_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuCountableBudget.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Administration.dll"
            objRef.FormA = "frmBudget"
            objRef.mNamespace = "Administration.Administration"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuLostAndUtilityAccounts_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuLostAndUtilityAccounts.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Administration.dll"
            objRef.FormA = "frmLostAndUtilityAccounts"
            objRef.mNamespace = "Administration.Administration"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuResolutionChangeAgencyBranch_Click(sender As System.Object, e As System.EventArgs) Handles mnuResolutionChangeAgencyBranch.Click
            ' Agregado 2013Dic27 para agregar o actualizar la Resolución de la DIAN para la facturación
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Administration.dll"
            objRef.FormA = "frmResolutionChangeAgencyBranch"
            objRef.mNamespace = "Administration.Administration"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
            Me.mnuResolutionChangeAgencyBranch.Visible = False
        End Sub
        Private Sub mnuLogAuditoria_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuLogAuditoria.Click
            gTlbDeActivateNavigation()
            gTlbDeActivatedEdition()
            'gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
            'gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
            gTlbSaveToolBarState(Me.Name)
            Dim frmLogAuditoria As LogAuditoria.clsLog
            frmLogAuditoria = New LogAuditoria.clsLog
            frmLogAuditoria.MdiParent = Me
            frmLogAuditoria.UdlFileName = gstrBackOfficeUDLName
            frmLogAuditoria.UdlFileAut = gstrAutheticationUDLName
            frmLogAuditoria.TravelAgyBranchId = gintTravelAgencyBranchID
            frmLogAuditoria.appName = "Backoffice"
            frmLogAuditoria.Show()
            frmLogAuditoria = Nothing
        End Sub
        Private Sub mnuAutomaticUpdates_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Administration.dll"
            objRef.FormA = "frmupdateConfig"
            objRef.mNamespace = "Administration.Administration"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub MenuItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuConfSabre.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Sabre_IO.dll"
            objRef.FormA = "frmSabre"
            objRef.mNamespace = "Sabre_IO.Sabre_IO"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuRol_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuRol.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Administration.dll"
            objRef.FormA = "frmRol"
            objRef.mNamespace = "Administration.Administration"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuModifyIdentification_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuModifyIdentification.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Administration.dll"
            objRef.FormA = "frmThirdPartiesModify"
            objRef.mNamespace = "Administration.Administration"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuUnifyThirdParties_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuUnifyThirdParties.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Administration.dll"
            objRef.FormA = "ThirdPartiesUnify"
            objRef.mNamespace = "Administration.Administration"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub MnuBranches_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MnuBranches.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Administration.dll"
            objRef.FormA = "FrmTravelAgencyBranch"
            objRef.mNamespace = "Administration.Administration"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub MenuItem1_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MenuItem1.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Administration.dll"
            objRef.FormA = "frmScriptsUpdate"
            objRef.mNamespace = "Administration.Administration"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub MnuRelogin_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MnuRelogin.Click
            Dim fileName As String
            fileName = Application.StartupPath & "\AITM.exe Relogin"
            Shell(fileName, vbNormalFocus)
            Me.Close()
            Me.Finalize()
        End Sub
        Private Sub MenuItem2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MenuItem2.Click
            Me.Close()
        End Sub
        Private Sub mnuRptUsersRol_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuRptUsersRol.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Administration.dll"
            objRef.FormA = "frmUsersRoles"
            objRef.mNamespace = "Administration.Administration"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuChangePasswordUser_Click_1(sender As System.Object, e As System.EventArgs) Handles mnuChangePasswordUser.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Administration.dll"
            objRef.FormA = "frmChangePasswordUser"
            objRef.mNamespace = "Administration.Administration"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuUserBD_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuUserBD.Click
            Dim objForm As New frmUserBD
            objForm.MdiParent = Me
            objForm.Location = CORNER
            objForm.Show()
            objForm = Nothing
        End Sub

        Private Sub mnuMAC_Click(sender As System.Object, e As System.EventArgs) Handles mnuMAC.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Administration.dll"
            objRef.FormA = "frmUserMAC"
            objRef.mNamespace = "Administration.Administration"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub



#End Region
#Region " Modulo Ventas"
        Private Sub mnuInvoice_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuInvoice.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Billing_IO.dll"
            objRef.FormA = "frmInvoice"
            objRef.mNamespace = "Billing_IO.Billing_IO"
            objRef.Parent = Me
            objRef.PermitirEditar = True
            objRef.ControlImp = False
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuBillinClosing_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuBillinClosing.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Billing_IO.dll"
            objRef.FormA = "frmBillingClosing"
            objRef.mNamespace = "Billing_IO.Billing_IO"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuNotesCR_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuNotesCR.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Notes.dll"
            objRef.FormA = "frmNotes"
            objRef.mNamespace = "Notes.Notes"
            objRef.impManual = False
            objRef.ControlImp = False
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuNotesDB_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuNotesDB.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Notes.dll"
            objRef.FormA = "OtherNotesD"
            objRef.mNamespace = "Notes.Notes"
            objRef.Parent = Me
            objRef.impManual = False
            objRef.ControlImp = False
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuChargeNotes_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuChargeNotes.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Notes.dll"
            objRef.FormA = "frmGuaranteeChargeNotes"
            objRef.mNamespace = "Notes.Notes"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuPaymentModified_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuPaymentModified.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Billing_IO.dll"
            objRef.FormA = "frmChangePayment"
            objRef.mNamespace = "Billing_IO.Billing_IO"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuBillReferences_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuBillReferences.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Billing_IO.dll"
            objRef.FormA = "frmBillReference"
            objRef.mNamespace = "Billing_IO.Billing_IO"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuSalesBudget_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuSalesBudget.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "SalesBudget_IO.dll"
            objRef.FormA = "frmSalesBudget"
            objRef.mNamespace = "SalesBudget_IO.SalesBudget_IO"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuReferences_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuReferences.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Billing_IO.dll"
            objRef.FormA = "frmReference"
            objRef.mNamespace = "Billing_IO.Billing_IO"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuRevisaTkt_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuRevisaTkt.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Notes.dll"
            objRef.FormA = "frmRevisaTKT"
            objRef.mNamespace = "Notes.Notes"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuChangeSalesMan_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuChangeSalesMan.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Billing_IO.dll"
            objRef.FormA = "frmChangeSalesMan"
            objRef.mNamespace = "Billing_IO.Billing_IO"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuVouTCredito_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Billing_IO.dll"
            objRef.FormA = "frmVouTCredito"
            objRef.mNamespace = "Billing_IO.Billing_IO"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub MnuPrintInvoice_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Billing_IO.dll"
            objRef.FormA = "frmPrintInvoiceTravelAgencyBranch"
            objRef.mNamespace = "Billing_IO.Billing_IO"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuChangeIataCode_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuChangeIataCode.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Billing_IO.dll"
            objRef.FormA = "frmModifyIataOfTicket"
            objRef.mNamespace = "Billing_IO.Billing_IO"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuEPMConfig_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Billing_IO.dll"
            objRef.FormA = "frmEPMExcelConfig"
            objRef.mNamespace = "Billing_IO.Billing_IO"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuEPMArchivo_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Billing_IO.dll"
            objRef.FormA = "frmEPMExcel"
            objRef.mNamespace = "Billing_IO.Billing_IO"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuChangeSupplier_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuChangeSupplier.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Billing_IO.dll"
            objRef.FormA = "frmChangeSupplier"
            objRef.mNamespace = "Billing_IO.Billing_IO"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuPrintVoucherCopia_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuPrintVoucherCopia.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Reports.dll"
            objRef.FormA = "frmPrintVoucher"
            objRef.mNamespace = "Reports.Reports"
            objRef.Parent = Me
            objRef.ControlImp = True
            objRef.impManual = True
            objRef.checkVisible = False
            objRef.CheckChecked = False
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuCambioVentaCorporativo_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuCambioVentaCorporativo.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Billing_IO.dll"
            objRef.FormA = "frmChangeCorporatecustomer"
            objRef.mNamespace = "Billing_IO.Billing_IO"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
#End Region
#Region " Modulo Tesoreria"
        Private Sub mnuDepositOfCustomer_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles nmuCustomerDeposits.Click
            If VerifyIfClosed() = False Then
                objRef = New Integra_Base.Integra_Base.Integra_reflection
                objRef.Assembly = "Treasury_IO.dll"
                objRef.FormA = "frmDepositToCustomer"
                objRef.mNamespace = "Treasury_IO.Treasury_IO"
                objRef.Parent = Me
                objRef.ConceptID = 3
                objRef.CreateInstance()
                objRef = Nothing
            Else
                MsgBox("¡Ya se realizó el cierre de caja para el día de hoy!")
                Exit Sub
            End If
        End Sub

        Private Sub nmuSupplierDeposits_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles nmuSupplierDeposits.Click
            If VerifyIfClosed() = False Then
                objRef = New Integra_Base.Integra_Base.Integra_reflection
                objRef.Assembly = "Treasury_IO.dll"
                objRef.FormA = "frmDepositToSupplier"
                objRef.mNamespace = "Treasury_IO.Treasury_IO"
                objRef.Parent = Me
                objRef.ConceptID = 4
                objRef.CreateInstance()
                objRef = Nothing
            Else
                MsgBox("¡Ya se realizó el cierre de caja para el día de hoy!")
                Exit Sub
            End If
        End Sub
        Private Sub mnuDepositDevolution_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuDepositDevolution.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Treasury_IO.dll"
            objRef.FormA = "frmCustomerDepositDevolution"
            objRef.mNamespace = "Treasury_IO.Treasury_IO"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuChangeCustomerByDeposit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuChangeCustomerByDeposit.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Treasury_IO.dll"
            objRef.FormA = "frmChangeCustomerDeposit"
            objRef.mNamespace = "Treasury_IO.Treasury_IO"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuWithdrawal_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuWithdrawal.Click
            If VerifyIfClosed() = False Then
                objRef = New Integra_Base.Integra_Base.Integra_reflection
                objRef.Assembly = "NewTreasury.dll"
                objRef.FormA = "frmPagoTercero"
                objRef.mNamespace = "NewTreasury.NewTreasury"
                objRef.Parent = Me
                objRef.EsTesoreria = True
                objRef.CreateInstance()
                objRef = Nothing
            Else
                MsgBox("¡Ya se realizó el cierre de caja para el día de hoy!")
                Exit Sub
            End If
        End Sub
        Private Sub mnu1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuNC.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "NewTreasury.dll"
            objRef.FormA = "frmNotaTesoreria"
            objRef.mNamespace = "NewTreasury.NewTreasury"
            objRef.EsTesoreria = True
            objRef.Tesoreria = False
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnu2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuND.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "NewTreasury.dll"
            objRef.FormA = "frmNotaTesoreria"
            objRef.mNamespace = "NewTreasury.NewTreasury"
            objRef.EsTesoreria = True
            objRef.Tesoreria = True
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuIssueRC_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuIssueRC.Click
            If VerifyIfClosed() = False Then
                objRef = New Integra_Base.Integra_Base.Integra_reflection
                objRef.Assembly = "Treasury_IO.dll"
                objRef.FormA = "frmRC"
                objRef.mNamespace = "Treasury_IO.Treasury_IO"
                objRef.Parent = Me
                objRef.ControlImp = False
                objRef.impManual = False
                objRef.CreateInstance()
                objRef = Nothing
            Else
                MsgBox("¡Ya se realizó el cierre de caja para el día de hoy!")
                Exit Sub
            End If

        End Sub
        Private Sub mnuBankingTransfer_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuBankingTransfer.Click
            If VerifyIfClosed() = False Then
                objRef = New Integra_Base.Integra_Base.Integra_reflection
                objRef.Assembly = "Treasury_IO.dll"
                objRef.FormA = "frmTransfer"
                objRef.mNamespace = "Treasury_IO.Treasury_IO"
                objRef.Parent = Me
                objRef.CreateInstance()
                objRef = Nothing
            Else
                MsgBox("¡Ya se realizó el cierre de caja para el día de hoy!")
                Exit Sub
            End If
        End Sub
        Private Sub mnuBalances_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuBalances.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Treasury_IO.dll"
            objRef.FormA = "frmAccountsBalances"
            objRef.mNamespace = "Treasury_IO.Treasury_IO"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuTreasuryClosing_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuTreasuryClosing.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Treasury_IO.dll"
            objRef.FormA = "frmTreasuryClosing"
            objRef.mNamespace = "Treasury_IO.Treasury_IO"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuManualC_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuManualC.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Treasury_IO.dll"
            objRef.FormA = "CriteriesBankingConciliation"
            objRef.mNamespace = "Treasury_IO.Treasury_IO"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub MnuAutomaticConcilation_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MnuAutomaticConcilation.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Treasury_IO.dll"
            objRef.FormA = "AutomaticConcilation"
            objRef.mNamespace = "Treasury_IO.Treasury_IO"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuPrintConciliation_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuPrintConciliation.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Treasury_IO.dll"
            objRef.FormA = "FrmPrintBankingConciliation"
            objRef.mNamespace = "Treasury_IO.Treasury_IO"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuEgreTarCred_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuEgreTarCred.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Treasury_IO.dll"
            objRef.FormA = "frmTRT"
            objRef.mNamespace = "Treasury_IO.Treasury_IO"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuProcRT_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuProcTo.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Treasury_IO.dll"
            objRef.FormA = "frmRTNew"
            objRef.mNamespace = "Treasury_IO.Treasury_IO"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
#End Region
#Region " Modulo Cuentas por Pagar"
        Private Sub mnuBillsSuppliers_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuBillsSuppliers.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "NewTreasury.dll"
            objRef.FormA = "frmFacturaProveedor"
            objRef.mNamespace = "NewTreasury.NewTreasury"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuPaymentOfSupplier_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuPaymentOfSupplier.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "NewTreasury.dll"
            objRef.FormA = "frmPagoTercero"
            objRef.mNamespace = "NewTreasury.NewTreasury"
            objRef.EsTesoreria = False
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuNotesSupplier_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuNoteSuppliers.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "CXP_IO.dll"
            objRef.FormA = "frmNotesCxp"
            objRef.mNamespace = "CXP_IO.CXP_IO"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuNotesDebit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuNotesDebit.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "CXP_IO.dll"
            objRef.FormA = "frmNotesCxpD"
            objRef.mNamespace = "CXP_IO.CXP_IO"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuCambioNit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuCambioNit.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "NewTreasury.dll"
            objRef.FormA = "frmCambioProveedor"
            objRef.mNamespace = "NewTreasury.NewTreasury"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
#End Region
#Region " Modulo de Contabilidad"
        Private Sub mnuMovement_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuMovement.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Accounting.dll"
            objRef.FormA = "frmMovement"
            objRef.mNamespace = "Accounting.Accounting"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuConfigDian_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuConfigDian.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Accounting.dll"
            objRef.FormA = "frmCodeDian"
            objRef.mNamespace = "Accounting.Accounting"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuGeneraDian_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuGeneraDian.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Accounting.dll"
            objRef.FormA = "frmGeneraDian"
            objRef.mNamespace = "Accounting.Accounting"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuCierre_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuCancela.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Accounting.dll"
            objRef.FormA = "frmYearClose"
            objRef.mNamespace = "Accounting.Accounting"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuPeriodo_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuPeriodo.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Accounting.dll"
            objRef.FormA = "frmPeriodClose"
            objRef.mNamespace = "Accounting.Accounting"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuCierreOtras_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuCierreOtras.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Accounting.dll"
            objRef.FormA = "frmAccountClose"
            objRef.mNamespace = "Accounting.Accounting"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuCalInflation_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuCalInflation.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Accounting.dll"
            objRef.FormA = "frmCalInflation"
            objRef.mNamespace = "Accounting.Accounting"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub ReThirdParty_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ReThirdParty.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Accounting.dll"
            objRef.FormA = "frmCambiaNIT"
            objRef.mNamespace = "Accounting.Accounting"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuImportMov_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuImportMov.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Accounting.dll"
            objRef.FormA = "frmContabImport"
            objRef.mNamespace = "Accounting.Accounting"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuConAer_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuConAer.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Accounting.dll"
            objRef.FormA = "frmContAer"
            objRef.mNamespace = "Accounting.Accounting"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing

        End Sub

        Private Sub mnuConALKOSTO_Click(sender As System.Object, e As System.EventArgs) Handles mnuConALKOSTO.Click

            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Accounting.dll"
            objRef.FormA = "frmInterfazContable"
            objRef.mNamespace = "Accounting.Accounting"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing

        End Sub


#End Region
#Region " Modulo de Cartera"
        Private Sub mnuCustomerPortofolio_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuCustomerPortofolio.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "PortafolioManagement.dll"
            objRef.FormA = "frmPortfolio"
            objRef.mNamespace = "PortafolioManagement.PortafolioManagement"
            objRef.Parent = Me
            objRef.ThirdPartyTypeID = 1
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuSupplierPortofolio_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuSupplierPortofolio.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "PortafolioManagement.dll"
            objRef.FormA = "frmPortfolio"
            objRef.mNamespace = "PortafolioManagement.PortafolioManagement"
            objRef.Parent = Me
            objRef.ThirdPartyTypeID = 2
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
#End Region
#Region " Modulo de Informes"
#Region " Informes-Contabilidad"
        Private Sub mnuDiaryBook_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuDiaryBook.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Accounting.dll"
            objRef.FormA = "frmDiaryBook"
            objRef.mNamespace = "Accounting.Accounting"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuAuxiliarBook_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuAuxiliarBook.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Accounting.dll"
            objRef.FormA = "frmAuxiliarBook"
            objRef.mNamespace = "Accounting.Accounting"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuGreaterBook_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuGreaterBook.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Accounting.dll"
            objRef.FormA = "frmGreaterBook"
            objRef.mNamespace = "Accounting.Accounting"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuBalanceAndPyG_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuBalanceAndPyG.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Accounting.dll"
            objRef.FormA = "frmPyG"
            objRef.mNamespace = "Accounting.Accounting"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuNumOfi_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuNumOfi.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Accounting.dll"
            objRef.FormA = "frmNumera"
            objRef.mNamespace = "Accounting.Accounting"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub

        Private Sub mnuIvaRetencion_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuIvaRetencion.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Accounting.dll"
            objRef.FormA = "frmListIvaRetencion"
            objRef.mNamespace = "Accounting.Accounting"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuRetencion_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuRetencion.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Accounting.dll"
            objRef.FormA = "frmRetention"
            objRef.mNamespace = "Accounting.Accounting"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuCenCosto_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuCenCosto.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Accounting.dll"
            objRef.FormA = "frmCenCosto"
            objRef.mNamespace = "Accounting.Accounting"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuAlterno_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuAlterno.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Accounting.dll"
            objRef.FormA = "frmAlternatingBook"
            objRef.mNamespace = "Accounting.Accounting"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuReportsDocuments_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuReportsDocuments.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Accounting.dll"
            objRef.FormA = "frmDocumentReport"
            objRef.mNamespace = "Accounting.Accounting"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuPYGByCostCenter_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuPYGByCostCenter.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Accounting.dll"
            objRef.FormA = "frmPYGByCenCost"
            objRef.mNamespace = "Accounting.Accounting"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub MenuItem3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuComparaPyG.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Accounting.dll"
            objRef.FormA = "frmPyGComparativo"
            objRef.mNamespace = "Accounting.Accounting"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuCountableBudgetReport_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuCountableBudgetReport.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Reports.dll"
            objRef.FormA = "frmCountableBudgetR"
            objRef.mNamespace = "Reports.Reports"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub MnArchivoTxtContable_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MnArchivoTxtContable.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Accounting.dll"
            objRef.FormA = "FrmFileTxtCountable"
            objRef.mNamespace = "Accounting.Accounting"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
#End Region
#Region " Informes-Cartera"
        Private Sub mnuCustomerAnalis_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuCustomerAnalis.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Reports.dll"
            objRef.FormA = "frmInformationOfPortfolio"
            objRef.mNamespace = "Reports.Reports"
            objRef.Parent = Me
            objRef.Tipo = 0
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuSupplierAnalis_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuSupplierAnalis.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Reports.dll"
            objRef.FormA = "frmInformationOfPortfolio"
            objRef.mNamespace = "Reports.Reports"
            objRef.Parent = Me
            objRef.Tipo = 1
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuCustomerbyCCenter_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuCustomerbyCCenter.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Reports.dll"
            objRef.FormA = "FrmRptCarteraByCentroCosto"
            objRef.mNamespace = "Reports.Reports"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub MenuItem5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuCarVenMes.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Reports.dll"
            objRef.FormA = "frmInformationOfPortfolioMonth"
            objRef.mNamespace = "Reports.Reports"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuEstadodecta_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuEstadodecta.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "PortafolioManagement.dll"
            objRef.FormA = "frmEstadodeCuenta"
            objRef.mNamespace = "PortafolioManagement.PortafolioManagement"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub MnuRptCarteraPorVendedor_Click_2(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuCartofiel.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "AnalisisOfPortfolio.dll"
            objRef.FormA = "FrmRptAnalisisOfPortfolio"
            objRef.mNamespace = "AnalisisOfPortfolio.AnalisisOfPortfolio"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuExtractMovement_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuExtractMovement.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "PortafolioManagement.dll"
            objRef.FormA = "frmExtractAndMovements"
            objRef.mNamespace = "PortafolioManagement.PortafolioManagement"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub MnuRptRotacionCartera_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MnuRptRotacionCartera.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Reports.dll"
            objRef.FormA = "FrmRotacionCartera"
            objRef.mNamespace = "Reports.Reports"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub MnuAcountState_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MnuAcountState.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "PortafolioManagement.dll"
            objRef.FormA = "frmEstadodeCuentaFull"
            objRef.mNamespace = "PortafolioManagement.PortafolioManagement"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub

        Private Sub mnuAccountMovement_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuAccountMovement.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Reports.dll"
            objRef.FormA = "frmAccountMovement"
            objRef.mNamespace = "Reports.Reports"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub


#End Region
#Region " Informes-Tesoreria"
        Private Sub mnuBanks_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuBanks.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Treasury_IO.dll"
            objRef.FormA = "frmBanksBook"
            objRef.mNamespace = "Treasury_IO.Treasury_IO"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuChashMovement_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuCashMovement.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Treasury_IO.dll"
            objRef.FormA = "frmPlanillaCaja"
            objRef.mNamespace = "Treasury_IO.Treasury_IO"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuRT_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuRT.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Reports.dll"
            objRef.FormA = "frmRT"
            objRef.mNamespace = "Reports.Reports"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub

        Private Sub mnuBanksBalance_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuBanksBalance.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Treasury_IO.dll"
            objRef.FormA = "frmBanksBalance"
            objRef.mNamespace = "Treasury_IO.Treasury_IO"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuAuxiliarBankingBook_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuAuxiliarBankingBook.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Treasury_IO.dll"
            objRef.FormA = "frmAuxiliarBanksBook"
            objRef.mNamespace = "Treasury_IO.Treasury_IO"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuReportDepositNumberCustomer_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuReportDepositNumberCustomer.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Treasury_IO.dll"
            objRef.FormA = "frmNumberDeposit"
            objRef.mNamespace = "Treasury_IO.Treasury_IO"
            objRef.Parent = Me
            objRef.ThirdPartyTypeID = 1
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuDepositMovementCustomer_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuDepositMovementCustomer.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Treasury_IO.dll"
            objRef.FormA = "frmDepositThirdParty"
            objRef.mNamespace = "Treasury_IO.Treasury_IO"
            objRef.Parent = Me
            objRef.ThirdPartyTypeID = 1
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuDepositNumberSupplier_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuDepositNumberSupplier.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Treasury_IO.dll"
            objRef.FormA = "frmNumberDeposit"
            objRef.mNamespace = "Treasury_IO.Treasury_IO"
            objRef.Parent = Me
            objRef.ThirdPartyTypeID = 2
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuDepositMovementSupplier_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuDepositMovementSupplier.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Treasury_IO.dll"
            objRef.FormA = "frmDepositThirdParty"
            objRef.mNamespace = "Treasury_IO.Treasury_IO"
            objRef.Parent = Me
            objRef.ThirdPartyTypeID = 2
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
#End Region
#Region " Informes-Tiquetes"
        Private Sub mnuControlOfTicketDeliveries_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles mnuControlOfTicketDeliveries.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Reports.dll"
            objRef.FormA = "frmControlOfTicketDeliveries"
            objRef.mNamespace = "Reports.Reports"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuAnnulledTickets_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuAnnulledTickets.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Reports.dll"
            objRef.FormA = "frmAnnulledTickets"
            objRef.mNamespace = "Reports.Reports"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuNoSoldTicket_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuNoSoldTicket.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Reports.dll"
            objRef.FormA = "frmNoSoldTicket"
            objRef.mNamespace = "Reports.Reports"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuSaldosTiquete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuSaldosTiquete.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Reports.dll"
            objRef.FormA = "frmSaldos"
            objRef.mNamespace = "Reports.Reports"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub

#End Region
#Region " Informes-Listados"
        Private Sub mnu_lista_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnu_lista.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Administration.dll"
            objRef.FormA = "frmListReportAdmon"
            objRef.mNamespace = "Administration.Administration"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
#End Region
#Region " Informes-Informe de Pagos Cuentas por Pagar"
        Private Sub mnuReportCXP_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuReportCXP.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Reports.dll"
            objRef.FormA = "frmReportCXP"
            objRef.mNamespace = "Reports.Reports"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing

        End Sub
#End Region
#Region " Informes-Interfaces"
        Private Sub mnu_SalesInterface_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnu_SalesInterface.Click
            Dim objForm As Univiajes
            objForm = New Univiajes
            ' objForm.MdiParent = Me
            objForm.Location = CORNER
            objForm.Show()
            objForm = Nothing
        End Sub
#End Region
#Region " Informes-Ventas"
        Private Sub mnuGastoAer_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuGastoAer.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Reports.dll"
            objRef.FormA = "frmReasonCode"
            objRef.mNamespace = "Reports.Reports"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuRanking_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuRanking.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Reports.dll"
            objRef.FormA = "SalesByClient"
            objRef.mNamespace = "Reports.Reports"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuClientCenCost_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuClientCenCost.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Reports.dll"
            objRef.FormA = "frmCustomerSalesByCCenter"
            objRef.mNamespace = "Reports.Reports"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuClientEmpleado_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuClientEmpleado.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Reports.dll"
            objRef.FormA = "frmCustomerSalesByEmpId"
            objRef.mNamespace = "Reports.Reports"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuClientProdProvee_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuClientProdProvee.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Billing_IO.dll"
            objRef.FormA = "frmSalesbyclient"
            objRef.mNamespace = "Billing_IO.Billing_IO"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuVenGrupo_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuVenGrupo.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Reports.dll"
            objRef.FormA = "frmCustomerSalesByGroup"
            objRef.mNamespace = "Reports.Reports"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuClienPax_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuClienPax.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Reports.dll"
            objRef.FormA = "frmSalesPax"
            objRef.mNamespace = "Reports.Reports"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuFacClien_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuFacClien.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Reports.dll"
            objRef.FormA = "frmCustomerBilling"
            objRef.mNamespace = "Reports.Reports"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuClientAerRuta_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuClientAerRuta.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Reports.dll"
            objRef.FormA = "frmStatisticsBySupplierCustomerItinerary"
            objRef.mNamespace = "Reports.Reports"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuCustomerSalesTicketsOTher_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuCustomerSalesTicketsOTher.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Reports.dll"
            objRef.FormA = "frmCustomerTicketsAndOthers"
            objRef.mNamespace = "Reports.Reports"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuCustomerSalesSupplier_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuCustomerSalesSupplier.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Reports.dll"
            objRef.FormA = "frmCustomerSalesByAirline"
            objRef.mNamespace = "Reports.Reports"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub

        Private Sub mnuVenConve_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuVenConve.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Reports.dll"
            objRef.FormA = "frmTourCodeReport"
            objRef.mNamespace = "Reports.Reports"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuVenProvVou_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuVenProvVou.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Billing_IO.dll"
            objRef.FormA = "frmSalesbyVoucher"
            objRef.mNamespace = "Billing_IO.Billing_IO"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuDesSuc_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuDesSuc.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Reports.dll"
            objRef.FormA = "frmDestiny"
            objRef.mNamespace = "Reports.Reports"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuSucTipVenta_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuSucTipVenta.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Reports.dll"
            objRef.FormA = "frmTypeSale"
            objRef.mNamespace = "Reports.Reports"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuVenAnuClase_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuVenAnuClase.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Reports.dll"
            objRef.FormA = "FrmStatisticBySupplier"
            objRef.mNamespace = "Reports.Reports"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuVenProSer_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuVenProSer.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Reports.dll"
            objRef.FormA = "FrmRptSalesSupplierVoucher"
            objRef.mNamespace = "Reports.Reports"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuVenAerRuta_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuVenAerRuta.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Reports.dll"
            objRef.FormA = "FrmStatisticBySupplierRuta"
            objRef.mNamespace = "Reports.Reports"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuPartAer_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuPartAer.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Reports.dll"
            objRef.FormA = "frmParticipacionAerolinea"
            objRef.mNamespace = "Reports.Reports"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuDisAerRuta_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuDisAerRuta.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Reports.dll"
            objRef.FormA = "frmParticipationAirLinePath"
            objRef.mNamespace = "Reports.Reports"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuCompSuc_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuCompSuc.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Reports.dll"
            objRef.FormA = "frmBranchOffices"
            objRef.mNamespace = "Reports.Reports"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuDisDesAer_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuDisDesAer.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Reports.dll"
            objRef.FormA = "frmParticipationAirlineDestiny"
            objRef.mNamespace = "Reports.Reports"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuMenVenProd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuMenVenProd.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Reports.dll"
            objRef.FormA = "frmMonthSalesByProduct"
            objRef.mNamespace = "Reports.Reports"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuVenAnuAer_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuVenAnuAer.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Reports.dll"
            objRef.FormA = "frmSalesBySupplierYear"
            objRef.mNamespace = "Reports.Reports"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuResumenVentasAerolinea_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuResumenVentasAerolinea.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Reports.dll"
            objRef.FormA = "frmSalesSummaryByAirline"
            objRef.mNamespace = "Reports.Reports"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuEstadisticoVentasExcel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuEstadisticoVentasExcel.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Billing_IO.dll"
            objRef.FormA = "frmSalesExcel"
            objRef.mNamespace = "Billing_IO.Billing_IO"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuEstadisticoVentasCliAnual_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuEstadisticoVentasCliAnual.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Reports.dll"
            objRef.FormA = "frmStatisticSalesByClientAnnual"
            objRef.mNamespace = "Reports.Reports"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub

        Private Sub mnuCompInfDia_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuCompInfDia.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Reports.dll"
            objRef.FormA = "frmTransactionDailyReport"
            objRef.mNamespace = "Reports.Reports"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuFacSinRec_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuFacSinRec.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Billing_IO.dll"
            objRef.FormA = "frmrptSalesWithoutreceipt"
            objRef.mNamespace = "Billing_IO.Billing_IO"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuDiaOperacion_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuDiaOperacion.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Reports.dll"
            objRef.FormA = "frmDiaryOperation"
            objRef.mNamespace = "Reports.Reports"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuExpeEspe_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuExpeEspe.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Reports.dll"
            objRef.FormA = "frmFileReport"
            objRef.mNamespace = "Reports.Reports"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuDebiCredi_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuDebiCredi.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Reports.dll"
            objRef.FormA = "frmReportNdNc"
            objRef.mNamespace = "Reports.Reports"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuInfFactu_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuInfFactu.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Reports.dll"
            objRef.FormA = "frmSalesOfcCavat"
            objRef.mNamespace = "Reports.Reports"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuSopPago_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuSopPago.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Reports.dll"
            objRef.FormA = "frmRptPaymentsSupport"
            objRef.mNamespace = "Reports.Reports"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuFacSucur_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuFacSucur.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Billing_IO.dll"
            objRef.FormA = "frmSalesResume"
            objRef.mNamespace = "Billing_IO.Billing_IO"
            objRef.Parent = Me
            objRef.mTravelAgencyBranches = gcolTravelAgencyBranches
            objRef.CreateInstance()
            objRef = Nothing
        End Sub

        Private Sub mnuFacProveee_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuFacProveee.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Billing_IO.dll"
            objRef.FormA = "frmSalesbySupplier"
            objRef.mNamespace = "Billing_IO.Billing_IO"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub

        Private Sub mnuFacOtroProd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuFacOtroProd.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Billing_IO.dll"
            objRef.FormA = "frmSalesByOtherProducts"
            objRef.mNamespace = "Billing_IO.Billing_IO"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuFacSucTipProd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuFacSucTipProd.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Reports.dll"
            objRef.FormA = "frmResumSales"
            objRef.mNamespace = "Reports.Reports"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuSucFacSub_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuSucFacSub.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Reports.dll"
            objRef.FormA = "frmResumSalesBySubProductType"
            objRef.mNamespace = "Reports.Reports"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuRemRem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuRemRem.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Billing_IO.dll"
            objRef.FormA = "frmRemissionByClient"
            objRef.mNamespace = "Billing_IO.Billing_IO"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuFacProvProdU_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuFacProvProdU.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Billing_IO.dll"
            objRef.FormA = "frmSalesbySupplierByProduct"
            objRef.mNamespace = "Billing_IO.Billing_IO"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuVenDetalle_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuVenDetalle.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Reports.dll"
            objRef.FormA = "frmVentaDetallada"
            objRef.mNamespace = "Reports.Reports"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuCliInacti_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuCliInacti.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Reports.dll"
            objRef.FormA = "frmInactiveCustomer"
            objRef.mNamespace = "Reports.Reports"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub

        Private Sub mnuTA_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuTA.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Reports.dll"
            objRef.FormA = "frmTA"
            objRef.mNamespace = "Reports.Reports"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuControlDiario_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuControlDiario.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Reports.dll"
            objRef.FormA = "frmControlDiario"
            objRef.mNamespace = "Reports.Reports"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuRemuneraCombustible_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuRemuneraCombustible.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Reports.dll"
            objRef.FormA = "frmRemuneraCombustible"
            objRef.mNamespace = "Reports.Reports"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub MnuNotasAboCar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MnuNotasAboCar.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Reports.dll"
            objRef.FormA = "FrmRptNotesOfRepor"
            objRef.mNamespace = "Reports.Reports"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuPlanespeTieneE_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuPlanespeTieneE.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Reports.dll"
            objRef.FormA = "frmDeskubra"
            objRef.mNamespace = "Reports.Reports"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuBSPRep_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuBSPRep.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Reports.dll"
            objRef.FormA = "frmBSP"
            objRef.mNamespace = "Reports.Reports"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuEstCuentAgg_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuEstCuentAgg.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Reports.dll"
            objRef.FormA = "frmStateBSP"
            objRef.mNamespace = "Reports.Reports"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuNacrepAer_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuNacrepAer.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Reports.dll"
            objRef.FormA = "frmAerialReportN"
            objRef.mNamespace = "Reports.Reports"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub

        Private Sub mnuInterAerRep_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuInterAerRep.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Reports.dll"
            objRef.FormA = "frmAerialReportI"
            objRef.mNamespace = "Reports.Reports"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuNoVenRep_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuNoVenRep.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Reports.dll"
            objRef.FormA = "frmNoVenta"
            objRef.mNamespace = "Reports.Reports"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnucomAseVenn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnucomAseVenn.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Commision.dll"
            objRef.FormA = "FrmRptCommison"
            objRef.mNamespace = "Commision.Commision"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuAseVenPresu_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuAseVenPresu.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Reports.dll"
            objRef.FormA = "frmSalesBudgetR"
            objRef.mNamespace = "Reports.Reports"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuVenAseVen_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuVenAseVen.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Commision.dll"
            objRef.FormA = "frmComisionVenta"
            objRef.mNamespace = "Commision.Commision"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuAseVenProduc_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuAseVenProduc.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Billing_IO.dll"
            objRef.FormA = "frmSalesbyEmployed"
            objRef.mNamespace = "Billing_IO.Billing_IO"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnucomissionOne_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnucomissionOne.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Commision.dll"
            objRef.FormA = "FrmRptCommisonOne"
            objRef.mNamespace = "Commision.Commision"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnusalesbyemployeOne_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnusalesbyemployeOne.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Reports.dll"
            objRef.FormA = "frmSalesbyEmployedOne"
            objRef.mNamespace = "Reports.Reports"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuVouImpr_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuVouImpr.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Reports.dll"
            objRef.FormA = "frmPrintVoucher"
            objRef.mNamespace = "Reports.Reports"
            objRef.Parent = Me
            objRef.ControlImp = True
            objRef.impManual = True
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuReiFactu_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuReiFactu.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Billing_IO.dll"
            objRef.FormA = "frmInvoice"
            objRef.mNamespace = "Billing_IO.Billing_IO"
            objRef.Parent = Me
            objRef.PermitirEditar = False
            objRef.ControlImp = True
            objRef.impManual = True
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuReiReci_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuReiReci.Click
            If VerifyIfClosed() = False Then
                objRef = New Integra_Base.Integra_Base.Integra_reflection
                objRef.Assembly = "Treasury_IO.dll"
                objRef.FormA = "frmRC"
                objRef.mNamespace = "Treasury_IO.Treasury_IO"
                objRef.Parent = Me
                objRef.ControlImp = True
                objRef.impManual = True
                objRef.CreateInstance()
                objRef = Nothing
            Else
                MsgBox("¡Ya se realizó el cierre de caja para el día de hoy!")
                Exit Sub
            End If
        End Sub
        Private Sub mnuReimNota_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuReimNota.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Notes.dll"
            objRef.FormA = "frmNotes"
            objRef.mNamespace = "Notes.Notes"
            objRef.impManual = True
            objRef.ControlImp = True
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnureinnddd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuReinNotaDeb.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Notes.dll"
            objRef.FormA = "OtherNotesD"
            objRef.mNamespace = "Notes.Notes"
            objRef.Parent = Me
            objRef.impManual = True
            objRef.ControlImp = True
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
        Private Sub mnuPlanoVenta_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuPlanoVenta.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Reports.dll"
            objRef.FormA = "FrmRptSalesReport"
            objRef.mNamespace = "Reports.Reports"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
        End Sub
#End Region
#End Region
#Region " Eventos sin Handler"
        'Private Sub mnuSoportePagos_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        '    'Dim objFrm As frmRptPaymentsSupport
        '    'objFrm = New frmRptPaymentsSupport
        '    'objFrm.MdiParent = Me
        '    'objFrm.Location = CORNER
        '    'objFrm.Show()
        '    'objFrm = Nothing
        '    'ACA
        'End Sub
        'Private Sub mnuPax_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        '    'Dim objFrm As frmSalesPax
        '    'objFrm = New frmSalesPax
        '    'objFrm.MdiParent = Me
        '    'objFrm.Location = CORNER
        '    'objFrm.Show()
        '    'objFrm = Nothing
        '    'ACA
        'End Sub
        'Private Sub mnuResumeSalesSubproductType_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        '    'Dim objForm As frmResumSalesBySubProductType
        '    'objForm = New frmResumSalesBySubProductType
        '    'objForm.MdiParent = Me
        '    'objForm.Location = CORNER
        '    'objForm.Show()
        '    'objForm = Nothing
        '    'ACA
        'End Sub


        'Private Sub mnuCustomerBilling_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        '    'Dim objForm As frmCustomerBilling
        '    'objForm = New frmCustomerBilling
        '    'objForm.MdiParent = Me
        '    'objForm.Location = CORNER
        '    'objForm.Show()
        '    'objForm = Nothing
        '    'ACA
        'End Sub

        'Private Sub mnuClientesInactivos_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        '    'Dim objForm As frmInactiveCustomer
        '    'objForm = New frmInactiveCustomer
        '    'objForm.MdiParent = Me
        '    'objForm.Location = CORNER
        '    'objForm.Show()
        '    'objForm = Nothing
        '    'ACA
        'End Sub
        'Private Sub mnuCustomerTicketsAndOthers_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        '    'Dim objForm As frmCustomerTicketsAndOthers
        '    'objForm = New frmCustomerTicketsAndOthers
        '    'objForm.MdiParent = Me
        '    'objForm.Location = CORNER
        '    'objForm.Show()
        '    'objForm = Nothing
        '    'ACA
        'End Sub
        'Private Sub nmuPaymentCards_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        '    'Dim objCustomerCards As frmCustomerCards
        '    'objCustomerCards = New frmCustomerCards

        '    'objCustomerCards.MdiParent = Me
        '    'objCustomerCards.Location = CORNER
        '    'objCustomerCards.Show()
        '    'objCustomerCards = Nothing
        '    'ACA
        'End Sub
        'Private Sub mnuBankingAccounts_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        '    'Dim objBankingAccounts As frmBankingAccounts
        '    'objBankingAccounts = New frmBankingAccounts

        '    'objBankingAccounts.MdiParent = Me
        '    'objBankingAccounts.Location = CORNER
        '    'objBankingAccounts.Show()

        '    'objBankingAccounts = Nothing
        '    'ACA
        'End Sub
        'Private Sub mnuCommisionAgency_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        '    'Dim objCommisionAgency As frmCommisionAgency

        '    'objCommisionAgency = New frmCommisionAgency
        '    'objCommisionAgency.MdiParent = Me
        '    'objCommisionAgency.Location = CORNER
        '    'objCommisionAgency.Show()

        '    'objCommisionAgency = Nothing
        '    'ACA
        'End Sub
        'Private Sub mnuDifferedTransaction_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        '    'Dim objForm As frmDifferedTransaction

        '    'objForm = New frmDifferedTransaction
        '    'objForm.MdiParent = Me
        '    'objForm.Location = CORNER
        '    'objForm.Show()

        '    'objForm = Nothing
        '    'ACA
        'End Sub
        'Private Sub mnuPrintRC_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        '    'Dim objForm As PrintRC

        '    'objForm = New PrintRC
        '    'objForm.MdiParent = Me
        '    'objForm.Location = CORNER
        '    'objForm.Show()

        '    'objForm = Nothing
        '    'ACA
        'End Sub
        'Private Sub mnuChecks_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        '    'Dim objForm As frmRangeOfChecks
        '    'objForm = New frmRangeOfChecks
        '    'objForm.MdiParent = Me
        '    'objForm.Location = CORNER
        '    'objForm.Show()
        '    'objForm = Nothing
        '    'ACA
        'End Sub
        'Private Sub mnuOutcome_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        '    'Dim objForm As frmPrintRangeOfOutcomes
        '    'objForm = New frmPrintRangeOfOutcomes
        '    'objForm.ReportType = 2 'Egreso
        '    'objForm.MdiParent = Me
        '    'objForm.Location = CORNER
        '    'objForm.Show()
        '    'objForm = Nothing
        '    'ACA
        'End Sub
        'Private Sub mnuCommisionTiqueteador_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        '    'Dim objForm As frmCommisionEmployees
        '    'Const TIQUETEADOR As Integer = 2
        '    'objForm = New frmCommisionEmployees
        '    'objForm.MdiParent = Me
        '    'objForm.EmployeeTypeID = TIQUETEADOR
        '    'objForm.Text = "Incentivos Tiqueteadores"
        '    'objForm.Location = CORNER
        '    'objForm.Show()
        '    'objForm = Nothing
        '    'ACA

        'End Sub

        'Private Sub mnuCommisionAgent_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        '    'Dim objForm As frmCommisionEmployees
        '    'Const VENDEDOR As Integer = 1
        '    'objForm = New frmCommisionEmployees
        '    'objForm.MdiParent = Me
        '    'objForm.EmployeeTypeID = VENDEDOR
        '    'objForm.Text = "Incentivos Vendedores"
        '    'objForm.Location = CORNER
        '    'objForm.Show()
        '    'objForm = Nothing
        '    'ACA
        'End Sub
        'Private Sub mnuTransactionDailyReport_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        '    'Dim objForm As frmTransactionDailyReport
        '    'objForm = New frmTransactionDailyReport
        '    'objForm.MdiParent = Me
        '    'objForm.Location = CORNER
        '    'objForm.Show()
        '    'objForm = Nothing
        '    'ACA
        'End Sub

        'Private Sub mnuReportPlans_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        '    'Dim objForm As frmDeskubra
        '    'objForm = New frmDeskubra
        '    'objForm.MdiParent = Me
        '    'objForm.Location = CORNER
        '    'objForm.Show()
        '    'objForm = Nothing
        '    'ACA
        'End Sub

        'Private Sub mnuSalesWithoutRC_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        '    'Dim objFrmSaleswithoutRC As frmrptSalesWithoutreceipt
        '    'objFrmSaleswithoutRC = New frmrptSalesWithoutreceipt
        '    'objFrmSaleswithoutRC.MdiParent = Me
        '    'objFrmSaleswithoutRC.Location = CORNER
        '    'objFrmSaleswithoutRC.Show()
        '    'objFrmSaleswithoutRC = Nothing
        '    'ACA
        'End Sub

        'Private Sub mnuDiaryOperation_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        '    'Dim objForm As frmDiaryOperation
        '    'objForm = New frmDiaryOperation
        '    'objForm.MdiParent = Me
        '    'objForm.Location = CORNER
        '    'objForm.Show()
        '    'objForm = Nothing
        '    'ACA
        'End Sub

        'Private Sub mnuFilesReport_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        '    'Dim objForm As frmFileReport
        '    'objForm = New frmFileReport
        '    'objForm.MdiParent = Me
        '    'objForm.Location = CORNER
        '    'objForm.Show()
        '    'objForm = Nothing
        '    'ACA
        'End Sub

        'Private Sub mnuReasonCode_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        '    'Dim objForm As frmReasonCode
        '    'objForm = New frmReasonCode
        '    'objForm.MdiParent = Me
        '    'objForm.Location = CORNER
        '    'objForm.Show()
        '    'objForm = Nothing
        '    'ACA
        'End Sub

        'Private Sub mnuRptCommision_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        '    'Dim objForm As FrmRptCommison
        '    'objForm = New FrmRptCommison
        '    'objForm.MdiParent = Me
        '    'objForm.Location = CORNER
        '    'objForm.Show()
        '    'objForm = Nothing
        '    'ACA
        'End Sub

        'Private Sub mnurptsubproducts_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        '    'Dim objForm As FrmRptInvoiceSubProducts
        '    'objForm = New FrmRptInvoiceSubProducts
        '    'objForm.MdiParent = Me
        '    'objForm.Location = CORNER
        '    'objForm.Show()
        '    'objForm = Nothing
        '    'ACA
        'End Sub

        'Private Sub mnuPresupuestoV_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        '    'Dim objForm As frmSalesBudgetR
        '    'objForm = New frmSalesBudgetR
        '    'objForm.MdiParent = Me
        '    'objForm.Location = CORNER
        '    'objForm.Show()
        '    'objForm = Nothing
        '    'ACA
        'End Sub

        'Private Sub mnuSalesResume_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        '    'Dim objForm As frmSalesResume
        '    'objForm = New frmSalesResume
        '    'objForm.TravelAgencyBranches = gcolTravelAgencyBranches
        '    'objForm.MdiParent = Me
        '    'objForm.Location = CORNER
        '    'objForm.Show()
        '    'objForm = Nothing
        '    'ACA
        'End Sub

        'Private Sub mnuDestiny_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        '    'Dim objForm As frmDestiny
        '    'objForm = New frmDestiny
        '    'objForm.MdiParent = Me
        '    'objForm.Location = CORNER
        '    'objForm.Show()
        '    'objForm = Nothing
        '    'ACA
        'End Sub

        'Private Sub mnuInvoiceProduct_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        '    'Dim objForm As frmInvoiceProduct
        '    'objForm = New frmInvoiceProduct
        '    'objForm.MdiParent = Me
        '    'objForm.Location = CORNER
        '    'objForm.Show()
        '    'objForm = Nothing
        '    'ACA
        'End Sub

        'Private Sub mnuTypeSale_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        '    'Dim objForm As frmTypeSale
        '    'objForm = New frmTypeSale
        '    'objForm.MdiParent = Me
        '    'objForm.Location = CORNER
        '    'objForm.Show()
        '    'objForm = Nothing
        '    'ACA
        'End Sub

        'Private Sub mnuSalesClient_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        '    'Dim objForm As SalesByClient
        '    'objForm = New SalesByClient
        '    'objForm.MdiParent = Me
        '    'objForm.Location = CORNER
        '    'objForm.Show()
        '    'objForm = Nothing
        '    'ACA
        'End Sub

        'Private Sub mnuAirlineStatistic_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        '    'Dim objForm As FrmStatisticBySupplier
        '    'objForm = New FrmStatisticBySupplier
        '    'objForm.MdiParent = Me
        '    'objForm.Location = CORNER
        '    'objForm.Show()
        '    'objForm = Nothing
        '    'ACA
        'End Sub

        'Private Sub mnuSalesBySupplier_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        '    'Dim objForm As frmSalesbySupplier
        '    'objForm = New frmSalesbySupplier
        '    'objForm.MdiParent = Me
        '    'objForm.Location = CORNER
        '    'objForm.Show()
        '    'objForm = Nothing
        '    'ACA

        'End Sub

        'Private Sub mnuSalesByEmployed_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs)
        '    'Dim objForm As frmSalesbyEmployed
        '    'objForm = New frmSalesbyEmployed
        '    'objForm.MdiParent = Me
        '    'objForm.Location = CORNER
        '    'objForm.Show()
        '    'objForm = Nothing
        '    'ACA
        'End Sub

        'Private Sub mnuSalesByOther_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        '    'Dim objForm As frmSalesByOtherProducts
        '    'objForm = New frmSalesByOtherProducts
        '    'objForm.MdiParent = Me
        '    'objForm.Location = CORNER
        '    'objForm.Show()
        '    'objForm = Nothing
        '    'ACA
        'End Sub

        'Private Sub mnuRptSalesVouchers_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        '    'Dim objForm As FrmRptSalesSupplierVoucher
        '    'objForm = New FrmRptSalesSupplierVoucher
        '    'objForm.MdiParent = Me
        '    'objForm.Location = CORNER
        '    'objForm.Show()
        '    'objForm = Nothing
        '    'ACA
        'End Sub

        'Private Sub mnuBSPReport_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        '    'Dim objForm As frmBspReportParameters
        '    'objForm = New frmBspReportParameters
        '    'objForm.MdiParent = Me
        '    'objForm.Show()
        '    'objForm = Nothing

        '    'Dim objForm As frmBSP
        '    'objForm = New frmBSP
        '    'objForm.MdiParent = Me
        '    'objForm.Location = CORNER
        '    'objForm.Show()
        '    'objForm = Nothing
        '    'ACA

        'End Sub

        'Private Sub mnuAccountStateBSP_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        '    'Dim objForm As frmStateBSP
        '    'objForm = New frmStateBSP
        '    'objForm.MdiParent = Me
        '    'objForm.Location = CORNER
        '    'objForm.Show()
        '    'objForm = Nothing
        '    'ACA
        'End Sub

        'Private Sub mnuRepAerNational_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        '    'Dim objForm As frmAerialReportN
        '    'objForm = New frmAerialReportN
        '    'objForm.MdiParent = Me
        '    'objForm.Location = CORNER
        '    'objForm.Show()
        '    'objForm = Nothing
        '    'ACA
        'End Sub

        'Private Sub mnuRepAeInterrNational_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        '    'Dim objForm As frmAerialReportI
        '    'objForm = New frmAerialReportI
        '    'objForm.MdiParent = Me
        '    'objForm.Location = CORNER
        '    'objForm.Show()
        '    'objForm = Nothing
        '    'ACA
        'End Sub

        'Private Sub mnuCustomerSalesByCCenter_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        '    'Dim objForm As frmCustomerSalesByCCenter
        '    'objForm = New frmCustomerSalesByCCenter
        '    'objForm.MdiParent = Me
        '    'objForm.Location = CORNER
        '    'objForm.Show()
        '    'objForm = Nothing
        '    'ACA
        'End Sub

        'Private Sub mnuCustomerSalesByEmployeeId_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        '    'Dim objForm As frmCustomerSalesByEmpId
        '    'objForm = New frmCustomerSalesByEmpId
        '    'objForm.MdiParent = Me
        '    'objForm.Location = CORNER
        '    'objForm.Show()
        '    'objForm = Nothing
        '    'ACA
        'End Sub

        'Private Sub mnuSalesByClient_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        '    'Dim objForm As frmSalesbyclient
        '    'objForm = New frmSalesbyclient
        '    'objForm.MdiParent = Me
        '    'objForm.Location = CORNER
        '    'objForm.Show()
        '    'objForm = Nothing
        '    'ACA
        'End Sub



        'Private Sub mnuAeroRuta_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        '    'Dim objForm As FrmStatisticBySupplierRuta
        '    'objForm = New FrmStatisticBySupplierRuta
        '    'objForm.MdiParent = Me
        '    'objForm.Location = CORNER
        '    'objForm.Show()
        '    'objForm = Nothing
        '    'ACA
        'End Sub
        'Private Sub mnuListDbCr_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        '    'Dim objForm As frmReportNdNc
        '    'objForm = New frmReportNdNc
        '    'objForm.MdiParent = Me
        '    'objForm.Location = CORNER
        '    'objForm.Show()
        '    'objForm = Nothing
        '    'ACA
        'End Sub

        'Private Sub mnuPrintVoucher_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        '    'Dim objForm As frmPrintVoucher
        '    'objForm = New frmPrintVoucher
        '    'objForm.MdiParent = Me
        '    'objForm.Location = CORNER
        '    'objForm.ControlImp = False
        '    'objForm.impManual = False
        '    'objForm.Show()
        '    'objForm = Nothing
        '    'ACA
        'End Sub

        'Private Sub mnuSalesByTourCode_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        '    'Dim objForm As frmTourCodeReport
        '    'objForm = New frmTourCodeReport
        '    'objForm.MdiParent = Me
        '    'objForm.Location = CORNER
        '    'objForm.Show()
        '    'objForm = Nothing
        '    'ACA
        'End Sub
        'Private Sub mnuTreasuryC_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuTreasuryC.Click
        '    'Dim objForm As BankingConciliation
        '    'objForm = New BankingConciliation
        '    'objForm.MdiParent = Me
        '    'objForm.Location = CORNER
        '    'objForm.Show()
        '    'objForm = Nothing
        '    'ACA
        'End Sub
        'Private Sub mnuComiVen_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        '    'Dim objForm As frmComisionVenta
        '    'objForm = New frmComisionVenta
        '    'objForm.MdiParent = Me
        '    'objForm.Location = CORNER
        '    'objForm.Show()
        '    'objForm = Nothing
        '    'ACA
        'End Sub
        'Private Sub mnuResumSales_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        '    'Dim objForm As frmResumSales
        '    'objForm = New frmResumSales
        '    'objForm.MdiParent = Me
        '    'objForm.Location = CORNER
        '    'objForm.Show()
        '    'objForm = Nothing
        '    'ACA
        'End Sub
        'Private Sub mnuParticipacionAerolinea_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        '    'Dim objForm As frmParticipacionAerolinea
        '    'objForm = New frmParticipacionAerolinea
        '    'objForm.MdiParent = Me
        '    'objForm.Location = CORNER
        '    'objForm.Show()
        '    'objForm = Nothing
        '    'ACA
        'End Sub
        'Private Sub mnuSalesbyBranch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        '    'Dim objForm As frmBranchOffices
        '    'objForm = New frmBranchOffices
        '    'objForm.MdiParent = Me
        '    'objForm.Location = CORNER
        '    'objForm.Show()
        '    'objForm = Nothing
        '    'ACA
        'End Sub
        'Private Sub mnuNoventa_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        '    'Dim objForm As frmNoVenta
        '    'objForm = New frmNoVenta
        '    'objForm.MdiParent = Me
        '    'objForm.Location = CORNER
        '    'objForm.Show()
        '    'objForm = Nothing
        '    'ACA
        'End Sub
        'Private Sub mnuSubProductTypeTransaction_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        '    'Dim objForm As frmSalesbyclientSubProduct
        '    'objForm = New frmSalesbyclientSubProduct
        '    'objForm.MdiParent = Me
        '    'objForm.Location = CORNER
        '    'objForm.Show()
        '    'objForm = Nothing
        '    'ACA
        'End Sub
        'Private Sub RemisionPorCliente_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        '    'Dim objForm As frmRemissionByClient
        '    'objForm = New frmRemissionByClient
        '    'objForm.MdiParent = Me
        '    'objForm.Location = CORNER
        '    'objForm.Show()
        '    'objForm = Nothing
        '    'ACA
        'End Sub
        'Private Sub MnuSupplierByProduct_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        '    'Dim objForm As frmSalesbySupplierByProduct
        '    'objForm = New frmSalesbySupplierByProduct
        '    'objForm.MdiParent = Me
        '    'objForm.Location = CORNER
        '    'objForm.Show()
        '    'objForm = Nothing
        '    'ACA
        'End Sub
        'Private Sub mnuConsigment_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        '    'Dim objForm As frmConsigment
        '    'objForm = New frmConsigment
        '    'objForm.MdiParent = Me
        '    'objForm.Location = CORNER
        '    'objForm.Show()
        '    'objForm = Nothing
        '    'ACA
        'End Sub
        'Private Sub mnuCustomerbyGroups_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        '    'Dim objForm As frmCustomerSalesByGroup
        '    'objForm = New frmCustomerSalesByGroup
        '    'objForm.MdiParent = Me
        '    'objForm.Location = CORNER
        '    'objForm.Show()
        '    'objForm = Nothing
        '    'ACA
        'End Sub
        'Private Sub mnuProveVoucher_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        '    '' mio
        '    'Dim objForm As frmSalesbyVoucher
        '    'objForm = New frmSalesbyVoucher
        '    'objForm.MdiParent = Me
        '    'objForm.Location = CORNER
        '    'objForm.Show()
        '    'objForm = Nothing
        '    'ACA
        'End Sub
        'Private Sub mnuParticipacionbuyAirlineDestiny_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        '    'Dim objForm As frmParticipationAirlineDestiny
        '    'objForm = New frmParticipationAirlineDestiny
        '    'objForm.MdiParent = Me
        '    'objForm.Location = CORNER
        '    'objForm.Show()
        '    'objForm = Nothing
        '    'ACA
        'End Sub
        'Private Sub mnuReportSales_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        '    'Dim objform As FrmRptSalesReport
        '    'objform = New FrmRptSalesReport
        '    'objform.MdiParent = Me
        '    'objform.Location = CORNER
        '    'objform.Show()
        '    'objform = Nothing
        '    'ACA
        'End Sub
        'Private Sub mnuVentaDetallada_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        '    'Dim objform As frmVentaDetallada
        '    'objform = New frmVentaDetallada
        '    'objform.MdiParent = Me
        '    'objform.Location = CORNER
        '    'objform.Show()
        '    'objform = Nothing
        '    'ACA
        'End Sub
        'Private Sub mnucomissionOne_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        '    'Dim objForm As FrmRptCommisonOne
        '    'objForm = New FrmRptCommisonOne
        '    'objForm.MdiParent = Me
        '    'objForm.Location = CORNER
        '    'objForm.Show()
        '    'objForm = Nothing
        '    'ACA
        'End Sub
        'Private Sub mnusalesbyemployeOne_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        '    'Dim objForm As frmSalesbyEmployedOne
        '    'objForm = New frmSalesbyEmployedOne
        '    'objForm.MdiParent = Me
        '    'objForm.Location = CORNER
        '    'objForm.Show()
        '    'objForm = Nothing
        '    'ACA
        'End Sub
        'Private Sub mnuComiVenOne_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        '    'Dim objForm As frmComisionVentaOne
        '    'objForm = New frmComisionVentaOne
        '    'objForm.MdiParent = Me
        '    'objForm.Location = CORNER
        '    'objForm.Show()
        '    'objForm = Nothing
        '    'ACA
        'End Sub
        'Private Sub mnuImpFactura_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        '    'Dim objfrmInvoice As frmInvoice
        '    'objfrmInvoice = New frmInvoice
        '    'objfrmInvoice.MdiParent = Me
        '    'objfrmInvoice.Location = CORNER
        '    'objfrmInvoice.ControlImp = True
        '    'objfrmInvoice.impManual = True
        '    'objfrmInvoice.Show()
        '    ''objfrmInvoice.ToolBarClick(4)
        '    'objfrmInvoice = Nothing
        '    'ACA
        'End Sub
        'Private Sub mnuImpRecibo_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        '    'If VerifyIfClosed() = False Then
        '    '    Dim objForm As frmRC
        '    '    objForm = New frmRC
        '    '    objForm.MdiParent = Me
        '    '    objForm.Location = CORNER
        '    '    objForm.ControlImp = True
        '    '    objForm.impManual = True
        '    '    objForm.Show()
        '    '    'objForm.ToolBarClick(4)
        '    '    objForm = Nothing
        '    'Else
        '    '    MsgBox("¡Ya se realizó el cierre de caja para el día de hoy!")
        '    '    Exit Sub
        '    'End If
        '    'ACA
        'End Sub
        'Private Sub mnuImpNCredito_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        '    'Dim objfrmNotescr As frmNotes

        '    'objfrmNotescr = New frmNotes

        '    'objfrmNotescr.MdiParent = Me
        '    'objfrmNotescr.Location = CORNER
        '    'objfrmNotescr.ControlImp = True
        '    'objfrmNotescr.impManual = True
        '    'objfrmNotescr.Show()
        '    ''objfrmNotescr.ToolBarClick(4)
        '    'objfrmNotescr = Nothing
        '    'ACA
        'End Sub
        'Private Sub mnuImpNDebito_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        '    'Dim objfrmNotesde As OtherNotesD

        '    'objfrmNotesde = New OtherNotesD

        '    'objfrmNotesde.MdiParent = Me
        '    'objfrmNotesde.Location = CORNER
        '    'objfrmNotesde.ControlImp = True
        '    'objfrmNotesde.impManual = True
        '    'objfrmNotesde.Show()
        '    ''objfrmNotesde.ToolBarClick(4)
        '    'objfrmNotesde = Nothing
        '    'ACA
        'End Sub
        'Private Sub mnuImpVoucher_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        '    'Dim objForm As frmPrintVoucher
        '    'objForm = New frmPrintVoucher
        '    'objForm.MdiParent = Me
        '    'objForm.Location = CORNER
        '    'objForm.ControlImp = True
        '    'objForm.impManual = True
        '    'objForm.Show()
        '    ''objForm.ToolBarClick(4)
        '    'objForm = Nothing
        '    'ACA
        'End Sub
        'Private Sub mnuSalesOfcRange_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        '    'Dim objSalesOfcRange As frmSalesOfcCavat
        '    'objSalesOfcRange = New frmSalesOfcCavat
        '    'objSalesOfcRange.MdiParent = Me
        '    'objSalesOfcRange.Location = CORNER
        '    'objSalesOfcRange.Show()
        '    'objSalesOfcRange = Nothing
        '    'ACA
        'End Sub
        'Private Sub mnuMonthSalesByProduct_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        '    'Dim objForm As frmMonthSalesByProduct
        '    'objForm = New frmMonthSalesByProduct
        '    'objForm.MdiParent = Me
        '    'objForm.Location = CORNER
        '    'objForm.Show()
        '    'objForm = Nothing
        '    'ACA
        'End Sub
        'Private Sub mnuSalesBySupplierYear_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        '    'Dim objForm As frmSalesBySupplierYear
        '    'objForm = New frmSalesBySupplierYear
        '    'objForm.MdiParent = Me
        '    'objForm.Location = CORNER
        '    'objForm.Show()
        '    'objForm = Nothing
        '    'ACA
        'End Sub
        'Private Sub mnuMonthSalesEmployees_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        '    'Dim objForm As frmMonthSalesEmployees
        '    'objForm = New frmMonthSalesEmployees
        '    'objForm.MdiParent = Me
        '    'objForm.Location = CORNER
        '    'objForm.Show()
        '    'objForm = Nothing
        '    'ACA
        'End Sub
        'Private Sub mnuParticipacionAerolineaRuta_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs)
        '    'Dim objForm As New frmParticipationAirLinePath
        '    ''objForm = New frmParticipationAirLinePath
        '    'objForm.MdiParent = Me
        '    'objForm.Location = CORNER
        '    'objForm.Show()
        '    'objForm = Nothing
        '    'ACA
        'End Sub
        'Private Sub mnuAeroCliRuta_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        '    'Dim objForm As frmStatisticsBySupplierCustomerItinerary
        '    'objForm = New frmStatisticsBySupplierCustomerItinerary
        '    'objForm.MdiParent = Me
        '    'objForm.Location = CORNER
        '    'objForm.Show()
        '    'objForm = Nothing
        '    'ACA
        'End Sub
        'Private Sub mnuGastoAer_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)


        'End Sub
        'Private Sub mnuCliInact_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        '    'Dim objForm As frmInactiveCustomer
        '    'objForm = New frmInactiveCustomer
        '    'objForm.MdiParent = Me
        '    'objForm.Location = CORNER
        '    'objForm.Show()
        '    'objForm = Nothing
        '    'ACA
        'End Sub

#End Region
#End Region




        Private Sub mnuRepVendedor_Click(sender As System.Object, e As System.EventArgs) Handles mnuRepVendedor.Click

        End Sub

        Private Sub mnuThirdParties_Click(sender As Object, e As EventArgs) Handles mnuThirdParties.Click

        End Sub

        Private Sub MnuResolucionFE_Click(sender As Object, e As EventArgs) Handles MnuResolucionFE.Click
            objRef = New Integra_Base.Integra_Base.Integra_reflection
            objRef.Assembly = "Administration.dll"
            objRef.FormA = "frmResolutionChangeAgencyBranch"
            objRef.mNamespace = "Administration.Administration"
            objRef.Parent = Me
            objRef.CreateInstance()
            objRef = Nothing
            Me.mnuResolutionChangeAgencyBranch.Visible = False
        End Sub
    End Class
End Namespace
