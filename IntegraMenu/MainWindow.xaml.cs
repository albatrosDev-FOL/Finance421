using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using MahApps.Metro.Controls;
using Microsoft.VisualBasic;
using System.Data;
using IntegraMenu.ValueObjects;
using Integra_Base.Integra_Base;
using Administration.Administration;
using System.Windows.Interop;
using Billing_IO.Billing_IO;
using System.Windows.Forms.Integration;
using System.Windows.Media.Effects;
using WF = System.Windows.Forms;
using System.Threading;
using Reports.Reports;
using Sabre_IO.Sabre_IO;
using BackOffice.Backoffice;
using Notes.Notes;
using SalesBudget_IO.SalesBudget_IO;
using Treasury_IO.Treasury_IO;
using NewTreasury.NewTreasury;
using CXP_IO.CXP_IO;
using Accounting.Accounting;
using PortafolioManagement.PortafolioManagement;
using AnalisisOfPortfolio.AnalisisOfPortfolio;
using Treasury_IO.Treasury_IO;
using Commision.Commision;
using BackOffice;
using System.Threading.Tasks;
using System.Windows.Threading;
using System.ComponentModel;
using System.Xml;
using IntegraMenuUserC;
using System.Security;
using System.Diagnostics;
using LogAuditoria;

namespace IntegraMenu
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class
        MainWindow : MetroWindow
    {
        Integra_Base.Integra_Base.Integra_Version version = new Integra_Base.Integra_Base.Integra_Version();
        // Esta variable controlará si permitimos el cierre sin preguntar
        private bool _permitirCierreForzado = false;

        private int FlyoutCount = 0;
        private int ActualOption = 0;
        private string sActualOption = "";
        private Integra_Base.Integra_Base.GetQueueStatus Inactive;
        bool Created = false;
        private static Timer timer;
        string UserName = string.Empty;
        string UserNameLogin = string.Empty;
        string IntAppname = string.Empty;
        bool AppNameDS1 = true;
        Initial InitF;
        DataSet Res;
        public Boolean blnStatistics;
        private DispatcherTimer dispatcherTimer;

        public Boolean gblnhandledEB;

        protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
        {
            base.OnClosing(e);
        }

        public MainWindow()
        {
            InitializeComponent();
            Thread.Sleep(5000);
        }
        private void InitF_Salir()
        {
            Environment.Exit(0);
            InitF = null;
            this.Close();
        }
        public bool Statistics
        {
            get { return blnStatistics; }
            set { blnStatistics = value; }
        }
        private void LoadWindow(object sender, RoutedEventArgs e)
        {
            try
            {
                IntegraGlobalVars.Globals.Inactivity = 0;
                dispatcherTimer = new DispatcherTimer();
                dispatcherTimer.Tick += dispatcherTimer_Tick;
                dispatcherTimer.Interval = new TimeSpan(0, 0, 300);
                dispatcherTimer.Start();
                InitF = new Initial();
                InitF.Salir += new Initial.SalirEventHandler(InitF_Salir);
                InitF.Main();
                if (InitF != null)
                {

                    //this.Title = "ATIG " + version.Version() + " - Finance " + version.Version();
                    this.Title = "ATIG " + version.Version() + " - Finance 4.2.1";

                    if (!InitF.IsInitOk)
                        Environment.Exit(0);
                    UserName = InitF.UserName;
                    UserNameLogin = InitF.UserLogin;
                    IntAppname = InitF.IntAppName;
                    AppNameDS1 = InitF.AppNameDS1;
                    gblnhandledEB = InitF.IsHandledEBOk;
                    this.blnStatistics = InitF.Statistics;

                    if (Integra_Base.IstoManager.ReadIsto())
                        this.Title += " - Histórico";

                    txbUserName.Text = UserName;
                    txbUserProfile.Text = "Sucursal: " + InitF.UserLogin;
                    txbInicioSesion.Text = "Inicio de Sesión: " + DateAndTime.Now.ToString();
                    txbVersion.Text = "Novedades:" + Environment.NewLine + "Atajos: " + Environment.NewLine + "Ctrl + F(Facturación)" + Environment.NewLine + "Ctr + R(Recibo de Caja)" + Environment.NewLine + "Ctrl + N(Notas Crédito)" + Environment.NewLine + "Tiquete por PNR, entre otros";



                    if (!InitF.IsInitOk)
                        Environment.Exit(0);
                    string Ld = String.Empty;
                    string rutaImagen;
                    //Ld = System.Configuration.ConfigurationManager.AppSettings["LD"];
                    //if (Ld == "BACT")
                    //{
                    //	this.btnMenu.IsEnabled = false;
                    //}

                    btnMenu.Visibility = Visibility.Visible;

                    inicializar();

                    CreateMenu("Finance 4.2.1 ", LoadMenu("Root"), "Finance " + version.Version());

                    LoadDocuments();


                    //if (AppNameDS1)
                    //{
                    //        CreateMenu("Finance " + version.Version(), LoadMenu("Root"), "Finance " + version.Version());

                    //        LoadDocuments();
                    //}


                }
                else
                {
                    Environment.Exit(0);
                    System.Windows.Application.Current.MainWindow.Close();
                }
            }
            catch (Exception ex)
            {
                Environment.Exit(0);
            }
        }

        private void dispatcherTimer_Tick(object sender, EventArgs e)
        {
            IntegraMenu.User32Interop objInactivity = new IntegraMenu.User32Interop();
            TimeSpan activityThreshold = TimeSpan.FromSeconds(900);
            TimeSpan machineIdle = objInactivity.GetLastInput();
            TimeSpan? appIdle = IntegraGlobalVars.Globals._lostFoclusTime == null ? null : (TimeSpan?)DateTime.Now.Subtract(Convert.ToDateTime(IntegraGlobalVars.Globals._lostFoclusTime));
            bool isMachineIdle = machineIdle > activityThreshold;
            bool isAppIdle = appIdle != null && appIdle > activityThreshold;
            if (appIdle > TimeSpan.FromSeconds(10) || isMachineIdle == true)
            {
                MessageBox.Show("Se ha superado el tiempo de inactividad permitido.", "Error!", MessageBoxButton.OK, MessageBoxImage.Stop);
                string fileName;
                fileName = System.Windows.Forms.Application.StartupPath + @"\IntegraMenu.exe";
                System.Diagnostics.Process proc = new System.Diagnostics.Process();
                proc.EnableRaisingEvents = false;
                proc.StartInfo.FileName = fileName;
                proc.Start();
                Environment.Exit(-1);
            }
        }

        public void inicializar()
        {
            //ActualizarusuariodeBDReportes();
            try
            {

                int intTotalTags = tabControl1.Items.Count;
                bool blnShowTrace = BackOffice.Backoffice.General.gcolPermission.Contains("Traza");



                bool blnShowTraceAnulatedDocs = BackOffice.Backoffice.General.gcolPermission.Contains("TrazaDocs");



                Image img;
                TabItem tb;
                StackPanel HeaderStk;
                BitmapImage bitImg;
                if (blnShowTrace)
                {
                    // Create the interop host control.
                    WindowsFormsHost host = new WindowsFormsHost();
                    //        // Create the User Control.   
                    frmFAManagement ControlU = new frmFAManagement();

                    ControlU.Tittle = "Traza Documentos Automáticos";
                    ControlU.User = BackOffice.Backoffice.General.LoginName;
                    intTotalTags = tabControl1.Items.Count;
                    ControlU.ShowManual = true;
                    ControlU.MostrarFacturas += new frmFAManagement.MostrarFacturasEventHandler(MostrarFactura);
                    ControlU.MostrarManual += new frmFAManagement.MostrarManualEventHandler(ControlU_MostrarManual);
                    ControlU.tagID = intTotalTags;
                    ControlU.Dock = WF.DockStyle.Fill; host.Child = ControlU;
                    tb = new TabItem();

                    HeaderStk = new StackPanel();
                    HeaderStk.Orientation = Orientation.Horizontal;
                    img = new Image();
                    bitImg = new BitmapImage();
                    bitImg.BeginInit();
                    bitImg.UriSource = new Uri("../Images/airplane94.png", UriKind.Relative);
                    bitImg.EndInit();
                    img.Source = bitImg;

                    img.Height = 24;
                    img.Width = 24;
                    HeaderStk.Children.Add(img);
                    HeaderStk.ToolTip = "Traza Documentos Automáticos";
                    tb.Header = HeaderStk;// "Nuevo";
                    tb.Header = HeaderStk;// "Nuevo";
                    tb.Tag = intTotalTags;
                    tb.Content = host;
                    tabControl1.Items.Add(tb);

                    //((TabItem)tabControl1.Items[0]).Content = host;
                }

                if (blnStatistics == true)
                {
                    WindowsFormsHost hostS = new WindowsFormsHost();
                    frmReportManagement ControlS = new frmReportManagement();
                    ControlS.Tittle = "Estadísticas";
                    ControlS.tagID = intTotalTags;
                    hostS.Child = ControlS;
                    ControlS.Desechar += new frmReportManagement.DesecharEventHandler(desecharIcono);
                    tb = new TabItem();
                    HeaderStk = new StackPanel();
                    HeaderStk.Orientation = Orientation.Horizontal;
                    img = new Image();
                    bitImg = new BitmapImage();
                    bitImg.BeginInit();
                    bitImg.UriSource = new Uri("../Images/books108.png", UriKind.Relative);
                    bitImg.EndInit();
                    img.Source = bitImg;
                    img.Height = 24;
                    img.Width = 24;
                    HeaderStk.Children.Add(img);
                    HeaderStk.ToolTip = "Estadísticas";
                    tb.Header = HeaderStk;// "Nuevo";
                    tb.Tag = intTotalTags;
                    tb.Content = hostS;
                    tabControl1.Items.Add(tb);

                }

                if (blnShowTraceAnulatedDocs == true)
                {
                    WindowsFormsHost hostFail = new WindowsFormsHost();
                    frmEBManagement ControlFail = new frmEBManagement();
                    ControlFail.Tittle = "Traza de Documentos Pendientes por facturación Electrónica";
                    ControlFail.tagID = intTotalTags;
                    hostFail.Child = ControlFail;
                    tb = new TabItem();
                    HeaderStk = new StackPanel();
                    HeaderStk.Orientation = Orientation.Horizontal;
                    img = new Image();
                    bitImg = new BitmapImage();
                    bitImg.BeginInit();
                    bitImg.UriSource = new Uri("../Images/data45.png", UriKind.Relative);
                    bitImg.EndInit();
                    img.Source = bitImg;
                    img.Height = 24;
                    img.Width = 24;
                    HeaderStk.Children.Add(img);
                    HeaderStk.ToolTip = "Traza de Documentos Pendientes por facturación Electrónica";
                    tb.Header = HeaderStk;// "Nuevo";
                    tb.Tag = intTotalTags;
                    tb.Content = hostFail;
                    tabControl1.Items.Add(tb);

                }

                WindowsFormsHost hostSP = new WindowsFormsHost();
                ContainerPortada ControlSP = new ContainerPortada();
                hostSP.Child = ControlSP;
                tb = new TabItem();
                HeaderStk = new StackPanel();
                HeaderStk.Orientation = Orientation.Horizontal;
                img = new Image();
                bitImg = new BitmapImage();
                bitImg.BeginInit();
                bitImg.UriSource = new Uri("../Images/logoAITM.png", UriKind.Relative);
                bitImg.EndInit();
                img.Source = bitImg;
                img.Height = 24;
                img.Width = 24;
                HeaderStk.Children.Add(img);
                HeaderStk.ToolTip = "Inicio";
                tb.Header = HeaderStk;// "Nuevo";
                tb.Tag = intTotalTags;
                tb.Content = hostSP;
                tabControl1.Items.Add(tb);


                if (blnShowTrace)
                    tabControl1.SelectedIndex = 2;
                else
                    tabControl1.SelectedIndex = 1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.InnerException.ToString());
                MessageBox.Show(ex.Message.ToString());
            }
        }
        private void ControlU_MostrarManual()
        {
            Image img = new Image();
            BitmapImage bitImg = new BitmapImage();
            TabItem tb = new TabItem();
            StackPanel HeaderStk = new StackPanel();
            HeaderStk.Orientation = Orientation.Horizontal;
            bitImg.BeginInit();
            bitImg.UriSource = new Uri("../Images/data45.png", UriKind.Relative);
            bitImg.EndInit();
            img.Source = bitImg;
            img.Height = 32;
            img.Width = 32;

            HeaderStk.Children.Add(img);

            WindowsFormsHost host = new WindowsFormsHost();
            int intTotalTags = tabControl1.Items.Count;
            Billing_IO.Billing_IO.Billing_IO.uscmanual Facturacion = new Billing_IO.Billing_IO.Billing_IO.uscmanual();

            tb.Tag = intTotalTags;
            Facturacion.Dock = WF.DockStyle.Fill; host.Child = Facturacion;
            HeaderStk.ToolTip = "Manual de Usuario";
            tb.Header = HeaderStk;
            tb.Content = host;
            tabControl1.Items.Add(tb);
            tabControl1.SelectedIndex = tabControl1.Items.Count - 1;
        }

        private void MostrarFactura(System.Collections.ArrayList FileIds, string CustomerDoc)
        {
            bool OptionShow = false;

            Image img = new Image();
            BitmapImage bitImg = new BitmapImage();
            TabItem tb = new TabItem();
            StackPanel HeaderStk = new StackPanel();
            HeaderStk.Orientation = Orientation.Horizontal;
            bitImg.BeginInit();
            bitImg.UriSource = new Uri("../Images/books108.png", UriKind.Relative);
            bitImg.EndInit();
            img.Source = bitImg;
            img.Height = 32;
            img.Width = 32;
            HeaderStk.Children.Add(img);

            WindowsFormsHost host = new WindowsFormsHost();
            int intTotalTags = tabControl1.Items.Count;/* +1;*/
            frmInvoiceUC Facturacion = new frmInvoiceUC();

            Facturacion.Tittle = "Facturación";
            Facturacion.mstrCustomerIDFromFile = CustomerDoc;
            Facturacion.tagID = intTotalTags;
            Facturacion.ShowManual = true;
            Facturacion.Desechar += new frmInvoiceUC.DesecharEventHandler(desecharIcono);
            tb.Tag = intTotalTags;
            Facturacion.EsDA = true;
            Facturacion.FileIDs = FileIds;
            if (Facturacion.Correcto && Facturacion.ValidateContactInfo())
            {
                //Facturacion.LoadFilesFromDA();
                Facturacion.Dock = WF.DockStyle.Fill; host.Child = Facturacion;
                HeaderStk.ToolTip = "Facturación";
                tb.Header = HeaderStk;

                tb.Content = host;
                tabControl1.Items.Add(tb);
                tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                OptionShow = true;
            }
        }
        private void ShowMenu(object sender, RoutedEventArgs e)
        {
            this.ToggleFlyout(1);
        }

        private void ShowAdminFlyout(object sender, RoutedEventArgs e)
        {
            this.ToggleFlyout(1);
        }

        private void ToggleFlyout(int index)
        {
            var flyout = this.Flyouts.Items[index] as Flyout;
            if (flyout == null)
            {
                return;
            }

            flyout.IsOpen = !flyout.IsOpen;
        }
        private void CreateDynamicFlyout(object sender, RoutedEventArgs e)
        {
            try
            {
                Created = false;

                string Header = string.Empty;
                string text = string.Empty;
                if (sender.GetType() == typeof(Button))
                    Header = ((System.Windows.Controls.TextBlock)(((System.Windows.Controls.ContentControl)(sender)).Content)).Text;
                String strButtonName = ((System.Windows.Controls.Button)(sender)).Name;
                text = strButtonName.Substring(3, strButtonName.Length - 4);

                string RootMenu = text;// ((System.Windows.Controls.ContentControl)(sender)).Name.Split(new char[] { '_' })[1].ToString();

                if (sActualOption != RootMenu)
                {
                    List<AITM_MenuItem> OptionsMenu = new List<AITM_MenuItem>();
                    OptionsMenu = LoadMenu(RootMenu);

                    if (Created)
                        CreateMenu(text, OptionsMenu, Header);
                }

                //sActualOption = RootMenu;

                if (!Created)
                    OptionMenu_Click(text, Header);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private List<AITM_MenuItem> LoadMenu(String Parent)
        {
            try
            {
                string Hab;
                string name;
                string value;
                string parent;
                string Tag;

                List<AITM_MenuItem> MenuItems = new List<AITM_MenuItem>();

                XmlDocument xDoc = new XmlDocument();
                xDoc.Load(System.Windows.Forms.Application.StartupPath + @"\trvMenu.xml");

                if (System.IO.File.Exists(System.Windows.Forms.Application.StartupPath + @"\trvMenu.xml"))
                {

                    xDoc.Load(System.Windows.Forms.Application.StartupPath + @"\trvMenu.xml");
                }

                if (Parent == "Root")
                {
                    XmlNodeList lista = xDoc.GetElementsByTagName("TreeViewNode");

                    for (int i = 0; i < lista.Count; i++)
                    {
                        Hab = lista[i].Attributes["Hab"].Value;
                        name = lista[i].Attributes["name"].Value;
                        value = lista[i].Attributes["value"].Value;
                        parent = lista[i].Attributes["Parent"].Value;
                        Tag = lista[i].Attributes["Tag"].Value;

                        if (Hab.ToUpper() == "TRUE" && parent == Parent)
                        {
                            AITM_MenuItem Item = new AITM_MenuItem(name, value, parent, Tag, Hab);
                            MenuItems.Add(Item);
                            Created = true;
                        }
                    }
                }
                else
                {
                    XmlNodeList lista = xDoc.GetElementsByTagName("TreeViewNode");

                    for (int i = 0; i < lista.Count; i++)
                    {
                        Hab = lista[i].Attributes["Hab"].Value;
                        name = lista[i].Attributes["name"].Value;
                        value = lista[i].Attributes["value"].Value;
                        parent = lista[i].Attributes["Parent"].Value;
                        Tag = lista[i].Attributes["Tag"].Value;

                        if (Hab.ToUpper() == "TRUE" && parent == Parent)
                        {
                            AITM_MenuItem Item = new AITM_MenuItem(name, value, parent, Tag, Hab);
                            MenuItems.Add(Item);
                            Created = true;
                        }
                    }
                }

                return MenuItems;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                throw;
            }
        }

        private void CreateMenu(string HeaderName, List<AITM_MenuItem> ItemsM, string TextName)
        {
            var bc = new BrushConverter();
            try
            {
                FlyoutCount++;
                Flyout DynFO = new Flyout();
                //DynFO.Theme = FlyoutTheme.Dark;
                DynFO.Background = (SolidColorBrush)(new BrushConverter().ConvertFrom("#011A36"));
                DynFO.Width = 200;
                DynFO.Header = TextName;
                DynFO.FontSize = 11;

                //DynFO.Width = ((MahApps.Metro.Controls.Flyout)(Flyouts.Items[0])).Width;
                StackPanel ItemsMenu = new StackPanel();
                ScrollViewer SV = new ScrollViewer();
                SV.Visibility = System.Windows.Visibility.Visible;

                SV.Background = (SolidColorBrush)(new BrushConverter().ConvertFrom("#011A36"));
                SV.VerticalScrollBarVisibility = ScrollBarVisibility.Visible;
                SV.CanContentScroll = true;
                SV.FontSize = 10;
                //ItemsMenu.ScrollOwner = SV;
                ItemsMenu.CanVerticallyScroll = true;

                foreach (AITM_MenuItem mItem in ItemsM)
                {
                    //Button Properties
                    Button OptionMenu = new Button();
                    TextBlock TextInButt = new TextBlock();
                    TextInButt.TextWrapping = TextWrapping.Wrap;
                    TextInButt.Text = mItem.Value;
                    TextInButt.FontSize = 12;
                    OptionMenu.Content = TextInButt;// mItem.Name.Replace("&", "").Replace("_", "");
                    OptionMenu.Foreground = Brushes.White;
                    OptionMenu.SetBinding(Button.BackgroundProperty, "settingsFlyout");
                    OptionMenu.Name = string.Format("btn{0}_{1}", mItem.Name, mItem.Parent);
                    OptionMenu.HorizontalContentAlignment = System.Windows.HorizontalAlignment.Left;

                    //Button Events
                    OptionMenu.Click += new RoutedEventHandler(CreateDynamicFlyout);
                    //OptionMenu.MouseMove += new MouseEventHandler(OptionMenu_MouseUp);
                    //OptionMenu.MouseLeave += new MouseEventHandler(OptionMenu_Mouseleave);

                    ItemsMenu.Children.Add(OptionMenu);
                }

                SV.Content = ItemsMenu;
                SV.FontSize = 10;

                DynFO.Content = SV;

                this.Flyouts.Items.Add(DynFO);

                var flyout = this.Flyouts.Items[FlyoutCount] as Flyout;

                flyout.IsOpen = !flyout.IsOpen;
            }
            catch (Exception ex)
            {

            }
        }

        private void OptionMenu_MouseUp(object sender, RoutedEventArgs e)
        {
            ((Button)sender).Background = Brushes.White;
            ((Button)sender).Foreground = Brushes.Black;
        }

        private void OptionMenu_Mouseleave(object sender, RoutedEventArgs e)
        {
            ((Button)sender).SetBinding(Button.BackgroundProperty, "settingsFlyout");
            ((Button)sender).Foreground = Brushes.White;
        }

        private void OptionMenu_Click(String OptionButton, String TitleControl)
        {
            int intTotalTags = tabControl1.Items.Count;
            try
            {

                bool OptionShow = false;
                Image img = new Image();

                BitmapImage bitImg = new BitmapImage();
                TabItem tb = new TabItem();
                StackPanel HeaderStk = new StackPanel();


                HeaderStk.Orientation = Orientation.Vertical;
                bitImg.BeginInit();
                switch (OptionButton)
                {
                    //Admnistrador
                    case "mnuConcepts":
                    case "mnuDocSoporte":
                    case "mnupTA":
                    case "mnuConsecutiveOfDocuments":
                    case "mnuUser":
                    case "MnuManualUsuario":
                    case "nmuAgents":
                    case "nmuTeller":
                    case "mnuEmployeeAdministrator":
                    case "mnuCustomer":
                    case "MnuConfigurarFEE":
                    case "nmuSuppliers":
                    case "nmuStock":
                    case "mnuStockSpecial":
                    case "mnuTicketCancellation":
                    case "mnuRevTkt":
                    case "mnu_TRM":
                    case "mnuProduct":
                    case "mnuSubProduct":
                    case "mnuSubProductsSupplier":
                    case "mnuPlanIncentivo":
                    case "mnuCalculateCommissions":
                    case "mnuChangeCom":
                    case "mnuEmployeesIncentives":
                    case "nmuAirClasses":
                    case "nmuCreditCards":
                    case "nmuBanks":
                    case "nmuBankingNetworks":
                    case "nmuDestinations":
                    case "nmuGDS":
                    case "nmuAccountTypes":
                    case "nmuThirdPartyTypes":
                    case "nmuIVA":
                    case "nmuCities":
                    case "nmuCountries":
                    case "nmuAirPorts":
                    case "mnuAccountCharacteristics":
                    case "mnuEconomicActivities":
                    case "mnuSalesType":
                    case "mnuTaxes":
                    case "mnuTaxPayerType":
                    case "mnuZones":
                    case "mnuFEEConfiguration":
                    case "mnuRangoCartera":
                    case "mnuCustomerTypes":
                    case "mnuCustomerGroups":
                    case "MnuCodigoDANE":
                    case "mnuMAC":
                    case "mnuVentasOnline":
                    case "mnuBankingAccounts":
                    case "mnuStochCheck":
                    case "mnuChecksPrinting":
                    case "mnuCompanies":
                    case "mnuAccountingDocuments":
                    case "mnuCostCenter":
                    case "mnuAlternatingCodes":
                    case "mnuTransactions1":
                    case "mnuAccounts":
                    case "mnuFixedTransaction":
                    case "mnuRegistries":
                    case "mnuInflation":
                    case "mnuInitialCountableBalances":
                    case "mnuCountableBudget":
                    case "mnuLostAndUtilityAccounts":
                    case "mnuResolutionChangeAgencyBranc":
                    case "mnuLogAuditoria":
                    case "mnuConfSabre":
                    case "mnuRol":
                    case "mnuModifyIdentification":
                    case "mnuUnifyThirdParties":
                    case "mnuChangePasswordUser":
                    case "mnuResolutionFE":
                    case "mnuSupplierFE":
                    case "mnuBUnit":
                    case "mnuTravelAgencies":
                    case "mnuCCAgencies":
                    case "mnuConfigEBData":
                    case "mnuErrorEB21":
                    case "mnuReenvioEB21":
                    case "mnuHelp":
                        bitImg.UriSource = new Uri("../Images/data45.png", UriKind.Relative);
                        break;
                    //Ventas

                    case "mnuInvoice":
                    case "mnuBillinClosing":
                    case "mnuNotesCR":
                    case "mnuNotesDB":
                    case "mnuChargeNotes":
                    case "mnuPaymentModified":
                    case "mnuBillReferences":
                    case "mnuSalesBudget":
                    case "mnuReferences":
                    case "mnuRevisaTkt":
                    case "mnuChangeSalesMan":
                    case "mnuChangeIataCode":
                    case "mnuChangeSupplier":
                    case "mnuPrintVoucherCopia":
                    case "mnuCambioVentaCorporativo":
                    case "mnuFilesDel":
                        bitImg.UriSource = new Uri("../Images/books108.png", UriKind.Relative);
                        break;
                    //Tesoreria
                    case "mnuDepositOfCustomer":
                    case "nmuSupplierDeposits":
                    case "mnuDepositDevolution":
                    case "mnuChangeCustomerByDeposit":
                    case "mnuWithdrawal":
                    case "mnuNC":
                    case "mnuND":
                    case "mnuIssueRC":
                    case "mnuBankingTransfer":
                    case "mnuBankingTransferTC":
                    case "mnuBalances":
                    case "mnuTreasuryClosing":
                    case "mnuManualC":
                    case "MnuAutomaticConcilation":
                    case "mnuPrintConciliation":
                    case "mnuEgreTarCred":
                    case "mnuProcTo":
                        bitImg.UriSource = new Uri("../Images/money136.png", UriKind.Relative);

                        break;
                    //CxP
                    case "mnuBillsSuppliers":
                    case "mnuSupportDocument":
                    case "mnuPaymentOfSupplier":
                    case "mnuNoteSuppliers":
                    case "mnuNotesDebit":
                    case "mnuCambioNit":
                        bitImg.UriSource = new Uri("../Images/money286.png", UriKind.Relative);

                        break;
                    //Contabilidad
                    case "mnuMovement":
                    case "mnuConfigDian":
                    case "mnuCancela":
                    case "mnuPeriodo":
                    case "mnuCierreOtras":
                    case "mnuCalInflation":
                    case "ReThirdParty":
                    case "mnuImportMov":
                    case "mnuConAer":
                    case "mnuEmpleados":
                    case "mnuConfiguraciones":
                    case "mnuRegistrarNomina":
                    case "mnuEmisionNomina":
                    case "mnuNovedadNomina":
                        bitImg.UriSource = new Uri("../Images/money439.png", UriKind.Relative);

                        break;
                    //Cartera
                    case "mnuCustomerPortofolio":
                    case "mnuSupplierPortofolio":
                        bitImg.UriSource = new Uri("../Images/incomes1.png", UriKind.Relative);

                        break;
                    //Reportes
                    case "mnuDiaryBook":
                    case "mnuAuxiliarBook":
                    case "mnuGreaterBook":
                    case "mnuBalanceAndPyG":
                    case "mnuNumOfi":
                    case "mnuIvaRetencion":
                    case "mnuRetencion":
                    case "mnuCenCosto":
                    case "mnuAlterno":
                    case "mnuReportsDocuments":
                    case "mnuPYGByCostCenter":
                    case "mnuComparaPyG":
                    case "mnuCountableBudgetReport":
                    case "MnArchivoTxtContable":
                    case "mnuCustomerAnalis":
                    case "mnuSupplierAnalis":
                    case "mnuCustomerbyCCenter":
                    case "mnuCarVenMes":
                    case "mnuEstadodecta":
                    case "mnuCartofiel":
                    case "mnuExtractMovement":
                    case "MnuRptRotacionCartera":
                    case "MnuAcountState":
                    case "mnuAccountMovement":
                    case "mnuBanks":
                    case "mnuCashMovement":
                    case "mnuRT":
                    case "mnuBanksBalance":
                    case "mnuAuxiliarBankingBook":
                    case "mnuReportDepositNumberCustomer":
                    case "mnuDepositMovementCustomer":
                    case "mnuDepositNumberSupplier":
                    case "mnuDepositMovementSupplier":
                    case "mnuControlOfTicketDeliveries":
                    case "mnuAnnulledTickets":
                    case "mnuNoSoldTicket":
                    case "mnuSaldosTiquete":
                    case "mnu_lista":
                    case "mnuReportCXP":
                    case "mnu_SalesInterface":
                    case "mnuGastoAer":
                    case "mnuRanking":
                    case "mnuClientCenCost":
                    case "mnuClientEmpleado":
                    case "mnuClientProdProvee":
                    case "mnuVenGrupo":
                    case "mnuClienPax":
                    case "mnuFacClien":
                    case "mnuClientAerRuta":
                    case "mnuCustomerSalesTicketsOTher":
                    case "mnuCustomerSalesSupplier":
                    case "mnuVenConve":
                    case "mnuVenProvVou":
                    case "mnuDesSuc":
                    case "mnuSucTipVenta":
                    case "mnuVenAnuClase":
                    case "mnuVenProSer":
                    case "mnuVenAerRuta":
                    case "mnuPartAer":
                    case "mnuDisAerRuta":
                    case "mnuCompSuc":
                    case "mnuDisDesAer":
                    case "mnuMenVenProd":
                    case "mnuVenAnuAer":
                    case "mnuResumenVentasAerolinea":
                    case "mnuEstadisticoVentasExcel":
                    case "mnuEstadisticoVentasCliAnual":
                    case "mnuCompInfDia":
                    case "mnuFacSinRec":
                    case "mnuDiaOperacion":
                    case "mnuExpeEspe":
                    case "mnuDebiCredi":
                    case "mnuInfFactu":
                    case "mnuSopPago":
                    case "mnuFacSucur":
                    case "mnuFacProveee":
                    case "mnuFacOtroProd":
                    case "mnuFacSucTipProd":
                    case "mnuSucFacSub":
                    case "mnuRemRem":
                    case "mnuFacProvProdU":
                    case "mnuVenDetalle":
                    case "mnuCliInacti":
                    case "mnuTA":
                    case "mnuControlDiario":
                    case "mnuRemuneraCombustible":
                    case "MnuNotasAboCar":
                    case "mnuPlanespeTieneE":
                    case "mnuBSPRep":
                    case "mnuEstCuentAgg":
                    case "mnuNacrepAer":
                    case "mnuInterAerRep":
                    case "mnuNoVenRep":
                    case "mnucomAseVenn":
                    case "mnuAseVenPresu":
                    case "mnuVenAseVen":
                    case "mnuAseVenProduc":
                    case "mnucomissionOne":
                    case "mnusalesbyemployeOne":
                    case "mnuVouImpr":
                    case "mnuReiFactu":
                    case "mnuReiReci":
                    case "mnuReimNota":
                    case "mnuReinNotaDeb":
                    case "mnuPlanoVenta":
                    case "mnuRptUsersRol":
                        bitImg.UriSource = new Uri("../Images/report1.png", UriKind.Relative);

                        break;
                    default:
                        bitImg.UriSource = new Uri("../Images/appbar.book.list.Blue.fw.png", UriKind.Relative);
                        break;
                }

                bitImg.EndInit();
                img.Source = bitImg;
                img.Height = 24;
                img.Width = 24;

                HeaderStk.Children.Add(img);
                //tb.Width = 1024;
                //tb.Height = 768;

                WindowsFormsHost host = new WindowsFormsHost();
                switch (OptionButton)
                {
                    #region Admin
                    //Administracion
                    case "mnufesupplier":

                        frmSupplierLogWebService fesupplier = new frmSupplierLogWebService();
                        //frmSearchDoc Conceptos = new frmSearchDoc();
                        fesupplier.Tittle = "Traza de Proveedores de facturación Electrónica";
                        fesupplier.tagID = intTotalTags;
                        fesupplier.Desechar += new frmSupplierLogWebService.DesecharEventHandler(desecharIcono);
                        fesupplier.Dock = WF.DockStyle.Fill;
                        host.Child = fesupplier;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;

                        break;

                    case "mnuStatesFE":

                        frmStatesFE feStates = new frmStatesFE();
                        //frmSearchDoc Conceptos = new frmSearchDoc();
                        feStates.Tittle = "Notificación Estado Facturación Electronica";
                        feStates.tagID = intTotalTags;
                        feStates.Desechar += new frmStatesFE.DesecharEventHandler(desecharIcono);
                        feStates.Dock = WF.DockStyle.Fill;
                        host.Child = feStates;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;

                        break;


                    case "mnuConcepts":
                        frmConcepts Conceptos = new frmConcepts();
                        //frmSearchDoc Conceptos = new frmSearchDoc();
                        Conceptos.Tittle = TitleControl;
                        Conceptos.tagID = intTotalTags;
                        Conceptos.Desechar += new frmConcepts.DesecharEventHandler(desecharIcono);
                        Conceptos.Dock = WF.DockStyle.Fill;
                        host.Child = Conceptos;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;

                    case "mnuErrorEB21":
                        ErrorEB21 frmErrorEB21 = new ErrorEB21();
                        frmErrorEB21.Tittle = TitleControl;
                        frmErrorEB21.tagID = intTotalTags;
                        frmErrorEB21.Desechar += new ErrorEB21.DesecharEventHandler(desecharIcono);
                        frmErrorEB21.Dock = WF.DockStyle.Fill;
                        host.Child = frmErrorEB21;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;

                        break;

                    case "mnuReenvioEB21":
                        ReenvioEB21 frmReenvioEB21 = new ReenvioEB21();
                        frmReenvioEB21.Tittle = TitleControl;
                        frmReenvioEB21.tagID = intTotalTags;
                        frmReenvioEB21.Desechar += new ReenvioEB21.DesecharEventHandler(desecharIcono);
                        frmReenvioEB21.Dock = WF.DockStyle.Fill;
                        host.Child = frmReenvioEB21;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;

                        break;

                    case "mnuConfigEBData":
                        DataDianElectronicBilling frmConfigDataDian = new DataDianElectronicBilling();
                        frmConfigDataDian.Tittle = TitleControl;
                        frmConfigDataDian.tagID = intTotalTags;
                        frmConfigDataDian.Desechar += new DataDianElectronicBilling.DesecharEventHandler(desecharIcono);
                        frmConfigDataDian.Dock = WF.DockStyle.Fill;
                        host.Child = frmConfigDataDian;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;

                        break;

                    case "mnuBUnit":
                        frmBusinessUnit Bu = new frmBusinessUnit();
                        Bu.Tittle = TitleControl;
                        Bu.tagID = intTotalTags;
                        Bu.Desechar += new frmBusinessUnit.DesecharEventHandler(desecharIcono);
                        Bu.Dock = WF.DockStyle.Fill;
                        host.Child = Bu;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;
                        OptionShow = true;
                        break;

                    case "mnuCCAgencies":
                        frmAgencyCards CC = new frmAgencyCards();
                        CC.Tittle = TitleControl;
                        CC.tagID = intTotalTags;
                        CC.Desechar += new frmAgencyCards.DesecharEventHandler(desecharIcono);
                        CC.Dock = WF.DockStyle.Fill;
                        host.Child = CC;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;
                        OptionShow = true;
                        break;

                    case "mnuConsecutiveOfDocuments":
                        frmConsecutiveOfDocuments Consecutivos = new frmConsecutiveOfDocuments();
                        Consecutivos.Tittle = TitleControl;
                        Consecutivos.tagID = intTotalTags;
                        Consecutivos.Desechar += new frmConsecutiveOfDocuments.DesecharEventHandler(desecharIcono);
                        Consecutivos.Dock = WF.DockStyle.Fill;
                        host.Child = Consecutivos;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;// "Nuevo";
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;
                        //System.Windows.Forms.Application.EnableVisualStyles();
                        OptionShow = true;
                        break;
                    case "mnupTA":

                        frmTASetup MnuConfigurarTA = new frmTASetup();

                        MnuConfigurarTA.Tittle = TitleControl;
                        MnuConfigurarTA.tagID = intTotalTags;
                        MnuConfigurarTA.Desechar += new frmTASetup.DesecharEventHandler(desecharIcono);
                        MnuConfigurarTA.Dock = WF.DockStyle.Fill; host.Child = MnuConfigurarTA;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;
                        //System.Windows.Forms.Application.EnableVisualStyles();
                        OptionShow = true;
                        break;
                    case "mnuUser":
                        frmUsers Usuarios = new frmUsers();
                        Usuarios.Tittle = TitleControl;
                        Usuarios.tagID = intTotalTags;
                        Usuarios.Desechar += new frmUsers.DesecharEventHandler(desecharIcono);
                        Usuarios.Dock = WF.DockStyle.Fill;
                        host.Child = Usuarios;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;// "Nuevo";
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "MnuManualUsuario":
                        Billing_IO.Billing_IO.Billing_IO.uscmanual MnuManualUsuario = new Billing_IO.Billing_IO.Billing_IO.uscmanual();
                        MnuManualUsuario.Tittle = "Manual de Usuario";
                        MnuManualUsuario.tagID = intTotalTags;
                        MnuManualUsuario.Desechar += new Billing_IO.Billing_IO.Billing_IO.uscmanual.DesecharEventHandler(desecharIcono);

                        MnuManualUsuario.Dock = WF.DockStyle.Fill; host.Child = MnuManualUsuario;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;
                        //System.Windows.Forms.Application.EnableVisualStyles();
                        OptionShow = true;
                        break;
                    case "nmuAgents":
                        frmEmployees Tiqueteadores = new frmEmployees();
                        Tiqueteadores.Tittle = TitleControl;
                        Tiqueteadores.tagID = intTotalTags;
                        Tiqueteadores.EmployeeTypeID = 2;
                        Tiqueteadores.Desechar += new frmEmployees.DesecharEventHandler(desecharIcono);
                        Tiqueteadores.Dock = WF.DockStyle.Fill; host.Child = Tiqueteadores;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "nmuTeller":
                        frmEmployees nmuTeller = new frmEmployees();
                        nmuTeller.Tittle = TitleControl;
                        nmuTeller.tagID = intTotalTags;
                        nmuTeller.EmployeeTypeID = 1;
                        nmuTeller.Desechar += new frmEmployees.DesecharEventHandler(desecharIcono);
                        nmuTeller.Dock = WF.DockStyle.Fill; host.Child = nmuTeller;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;
                        //System.Windows.Forms.Application.EnableVisualStyles();
                        OptionShow = true;
                        break;
                    case "mnuEmployeeAdministrator":
                        frmThirdParties mnuEmployeeAdministrator = new frmThirdParties();
                        mnuEmployeeAdministrator.Tittle = TitleControl;
                        mnuEmployeeAdministrator.tagID = intTotalTags;
                        mnuEmployeeAdministrator.EmployeeTypeID = 3;
                        mnuEmployeeAdministrator.Desechar += new frmThirdParties.DesecharEventHandler(desecharIcono);
                        mnuEmployeeAdministrator.Dock = WF.DockStyle.Fill; host.Child = mnuEmployeeAdministrator;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuCustomer":
                        frmCustomer mnuCustomer = new frmCustomer();
                        mnuCustomer.Tittle = TitleControl;
                        mnuCustomer.User = InitF.UserLogin;
                        mnuCustomer.tagID = intTotalTags;
                        mnuCustomer.Desechar += new frmCustomer.DesecharEventHandler(desecharIcono);
                        mnuCustomer.Dock = WF.DockStyle.Fill; host.Child = mnuCustomer;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "MnuConfigurarFEE":
                        CustomerFEE MnuConfigurarFEE = new CustomerFEE();
                        MnuConfigurarFEE.Tittle = TitleControl;
                        MnuConfigurarFEE.tagID = intTotalTags;
                        MnuConfigurarFEE.Desechar += new CustomerFEE.DesecharEventHandler(desecharIcono);
                        MnuConfigurarFEE.Dock = WF.DockStyle.Fill; host.Child = MnuConfigurarFEE;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuRemarks":
                        frmRemarks MnuRemarks = new frmRemarks();
                        MnuRemarks.Tittle = TitleControl;
                        MnuRemarks.tagID = intTotalTags;
                        MnuRemarks.Desechar += new frmRemarks.DesecharEventHandler(desecharIcono);
                        MnuRemarks.Dock = WF.DockStyle.Fill; host.Child = MnuRemarks;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;
                        OptionShow = true;
                        break;
                    case "nmuSuppliers":
                        frmSuppliers nmuSuppliers = new frmSuppliers();
                        nmuSuppliers.Tittle = TitleControl;
                        nmuSuppliers.tagID = intTotalTags;
                        nmuSuppliers.Desechar += new frmSuppliers.DesecharEventHandler(desecharIcono);
                        nmuSuppliers.Dock = WF.DockStyle.Fill; host.Child = nmuSuppliers;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;
                        //System.Windows.Forms.Application.EnableVisualStyles();
                        OptionShow = true;
                        break;
                    case "nmuStock":
                        frmStockTicket nmuStock = new frmStockTicket();
                        nmuStock.Tittle = TitleControl;
                        nmuStock.tagID = intTotalTags;
                        nmuStock.Desechar += new frmStockTicket.DesecharEventHandler(desecharIcono);
                        nmuStock.Dock = WF.DockStyle.Fill; host.Child = nmuStock;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;
                        //System.Windows.Forms.Application.EnableVisualStyles();
                        OptionShow = true;
                        break;
                    case "mnuStockSpecial":
                        FrmStockSpecial mnuStockSpecial = new FrmStockSpecial();
                        mnuStockSpecial.Tittle = TitleControl;
                        mnuStockSpecial.tagID = intTotalTags;
                        mnuStockSpecial.Desechar += new FrmStockSpecial.DesecharEventHandler(desecharIcono);
                        mnuStockSpecial.Dock = WF.DockStyle.Fill; host.Child = mnuStockSpecial;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;
                        //System.Windows.Forms.Application.EnableVisualStyles();
                        OptionShow = true;
                        break;
                    case "mnuTicketCancellation":
                        frmAnulaTkt mnuTicketCancellation = new frmAnulaTkt();
                        mnuTicketCancellation.Tittle = TitleControl;
                        mnuTicketCancellation.tagID = intTotalTags;
                        mnuTicketCancellation.Desechar += new frmAnulaTkt.DesecharEventHandler(desecharIcono);
                        mnuTicketCancellation.Dock = WF.DockStyle.Fill; host.Child = mnuTicketCancellation;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;
                        //System.Windows.Forms.Application.EnableVisualStyles();
                        OptionShow = true;
                        break;
                    case "mnuRevTkt":
                        AnnulTktRev mnuRevTkt = new AnnulTktRev();
                        mnuRevTkt.Tittle = TitleControl;
                        mnuRevTkt.tagID = intTotalTags;
                        mnuRevTkt.Desechar += new AnnulTktRev.DesecharEventHandler(desecharIcono);
                        mnuRevTkt.Dock = WF.DockStyle.Fill; host.Child = mnuRevTkt;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnu_TRM":
                        frmTRM mnu_TRM = new frmTRM();
                        mnu_TRM.Tittle = TitleControl;
                        mnu_TRM.tagID = intTotalTags;
                        mnu_TRM.Desechar += new frmTRM.DesecharEventHandler(desecharIcono);
                        mnu_TRM.Dock = WF.DockStyle.Fill; host.Child = mnu_TRM;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuProduct":
                        frmProducts mnuProduct = new frmProducts();
                        mnuProduct.Tittle = TitleControl;
                        mnuProduct.tagID = intTotalTags;
                        mnuProduct.Desechar += new frmProducts.DesecharEventHandler(desecharIcono);
                        mnuProduct.Dock = WF.DockStyle.Fill; host.Child = mnuProduct;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuSubProduct":
                        frmSubProducts mnuSubProduct = new frmSubProducts();
                        mnuSubProduct.Tittle = TitleControl;
                        mnuSubProduct.tagID = intTotalTags;
                        mnuSubProduct.Desechar += new frmSubProducts.DesecharEventHandler(desecharIcono);
                        mnuSubProduct.Dock = WF.DockStyle.Fill; host.Child = mnuSubProduct;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuSubProductsSupplier":
                        frmSubProductsBySupplier mnuSubProductsSupplier = new frmSubProductsBySupplier();
                        mnuSubProductsSupplier.Tittle = TitleControl;
                        mnuSubProductsSupplier.tagID = intTotalTags;
                        mnuSubProductsSupplier.Desechar += new frmSubProductsBySupplier.DesecharEventHandler(desecharIcono);
                        mnuSubProductsSupplier.Dock = WF.DockStyle.Fill; host.Child = mnuSubProductsSupplier;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;
                        OptionShow = true;
                        break;
                    case "mnuPlanIncentivo":
                        frmPlanIncentivo mnuPlanIncentivo = new frmPlanIncentivo();
                        mnuPlanIncentivo.Tittle = TitleControl;
                        mnuPlanIncentivo.tagID = intTotalTags;
                        mnuPlanIncentivo.Desechar += new frmPlanIncentivo.DesecharEventHandler(desecharIcono);
                        mnuPlanIncentivo.Dock = WF.DockStyle.Fill; host.Child = mnuPlanIncentivo;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuCalculateCommissions":
                        frmValuesOfCommissionsOfEmployees mnuCalculateCommissions = new frmValuesOfCommissionsOfEmployees();
                        mnuCalculateCommissions.Tittle = TitleControl;
                        mnuCalculateCommissions.tagID = intTotalTags;
                        mnuCalculateCommissions.Desechar += new frmValuesOfCommissionsOfEmployees.DesecharEventHandler(desecharIcono);
                        mnuCalculateCommissions.Dock = WF.DockStyle.Fill; host.Child = mnuCalculateCommissions;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuChangeCom":
                        frmChangeCommission mnuChangeCom = new frmChangeCommission();
                        mnuChangeCom.Tittle = TitleControl;
                        mnuChangeCom.tagID = intTotalTags;
                        mnuChangeCom.Desechar += new frmChangeCommission.DesecharEventHandler(desecharIcono);
                        mnuChangeCom.Dock = WF.DockStyle.Fill; host.Child = mnuChangeCom;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuEmployeesIncentives":
                        frmEmployeeCommission mnuEmployeesIncentives = new frmEmployeeCommission();
                        mnuEmployeesIncentives.Tittle = TitleControl;
                        mnuEmployeesIncentives.tagID = intTotalTags;
                        mnuEmployeesIncentives.Desechar += new frmEmployeeCommission.DesecharEventHandler(desecharIcono);
                        mnuEmployeesIncentives.Dock = WF.DockStyle.Fill; host.Child = mnuEmployeesIncentives;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "nmuAirClasses":
                        frmBasicTable nmuAirClasses = new frmBasicTable();
                        nmuAirClasses.Tittle = TitleControl;
                        nmuAirClasses.tagID = intTotalTags;
                        nmuAirClasses.TableName = "AirClasses";
                        nmuAirClasses.Desechar += new frmBasicTable.DesecharEventHandler(desecharIcono);
                        nmuAirClasses.Dock = WF.DockStyle.Fill; host.Child = nmuAirClasses;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "nmuCreditCards":

                        frmBasicTable nmuCreditCards = new frmBasicTable();
                        nmuCreditCards.Tittle = TitleControl;
                        nmuCreditCards.tagID = intTotalTags;
                        nmuCreditCards.TableName = "PaymentCardClasses";
                        nmuCreditCards.Desechar += new frmBasicTable.DesecharEventHandler(desecharIcono);
                        nmuCreditCards.Dock = WF.DockStyle.Fill; host.Child = nmuCreditCards;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "nmuBanks":
                        frmBasicTable nmuBanks = new frmBasicTable();
                        nmuBanks.Tittle = TitleControl;
                        nmuBanks.tagID = intTotalTags;
                        nmuBanks.TableName = "Banks";
                        nmuBanks.Desechar += new frmBasicTable.DesecharEventHandler(desecharIcono);
                        nmuBanks.Dock = WF.DockStyle.Fill; host.Child = nmuBanks;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "nmuBankingNetworks":
                        frmBasicTable nmuBankingNetworks = new frmBasicTable();
                        nmuBankingNetworks.Tittle = TitleControl;
                        nmuBankingNetworks.tagID = intTotalTags;
                        nmuBankingNetworks.TableName = "BankingNetworks";
                        nmuBankingNetworks.Desechar += new frmBasicTable.DesecharEventHandler(desecharIcono);
                        nmuBankingNetworks.Dock = WF.DockStyle.Fill; host.Child = nmuBankingNetworks;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "nmuDestinations":
                        frmBasicTable nmuDestinations = new frmBasicTable();
                        nmuDestinations.Tittle = TitleControl;
                        nmuDestinations.tagID = intTotalTags;
                        nmuDestinations.TableName = "Destinations";
                        nmuDestinations.Desechar += new frmBasicTable.DesecharEventHandler(desecharIcono);
                        nmuDestinations.Dock = WF.DockStyle.Fill; host.Child = nmuDestinations;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "nmuGDS":
                        frmBasicTable nmuGDS = new frmBasicTable();
                        nmuGDS.Tittle = TitleControl;
                        nmuGDS.tagID = intTotalTags;
                        nmuGDS.TableName = "GDS";
                        nmuGDS.Desechar += new frmBasicTable.DesecharEventHandler(desecharIcono);
                        nmuGDS.Dock = WF.DockStyle.Fill; host.Child = nmuGDS;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "nmuAccountTypes":
                        frmBasicTable nmuAccountTypes = new frmBasicTable();
                        nmuAccountTypes.Tittle = TitleControl;
                        nmuAccountTypes.tagID = intTotalTags;
                        nmuAccountTypes.TableName = "BankAccountsTypes";
                        nmuAccountTypes.Desechar += new frmBasicTable.DesecharEventHandler(desecharIcono);
                        nmuAccountTypes.Dock = WF.DockStyle.Fill; host.Child = nmuAccountTypes;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "nmuThirdPartyTypes":
                        frmBasicTable nmuThirdPartyTypes = new frmBasicTable();
                        nmuThirdPartyTypes.Tittle = TitleControl;
                        nmuThirdPartyTypes.tagID = intTotalTags;
                        nmuThirdPartyTypes.TableName = "ThirdPartyTypes";
                        nmuThirdPartyTypes.Desechar += new frmBasicTable.DesecharEventHandler(desecharIcono);
                        nmuThirdPartyTypes.Dock = WF.DockStyle.Fill; host.Child = nmuThirdPartyTypes;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "nmuIVA":
                        frmBasicTable nmuIVA = new frmBasicTable();
                        nmuIVA.Tittle = TitleControl;
                        nmuIVA.tagID = intTotalTags;
                        nmuIVA.TableName = "IVA";
                        nmuIVA.Desechar += new frmBasicTable.DesecharEventHandler(desecharIcono);
                        nmuIVA.Dock = WF.DockStyle.Fill; host.Child = nmuIVA;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "nmuCities":
                        frmCities nmuCities = new frmCities();
                        nmuCities.Tittle = TitleControl;
                        nmuCities.tagID = intTotalTags;
                        nmuCities.Desechar += new frmCities.DesecharEventHandler(desecharIcono);
                        nmuCities.Dock = WF.DockStyle.Fill; host.Child = nmuCities;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "nmuCountries":
                        frmCountry nmuCountries = new frmCountry();
                        nmuCountries.Tittle = TitleControl;
                        nmuCountries.tagID = intTotalTags;
                        nmuCountries.Desechar += new frmCountry.DesecharEventHandler(desecharIcono);
                        nmuCountries.Dock = WF.DockStyle.Fill; host.Child = nmuCountries;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "nmuAirPorts":
                        frmAirports nmuAirPorts = new frmAirports();
                        nmuAirPorts.Tittle = TitleControl;
                        nmuAirPorts.tagID = intTotalTags;
                        nmuAirPorts.Desechar += new frmAirports.DesecharEventHandler(desecharIcono);
                        nmuAirPorts.Dock = WF.DockStyle.Fill; host.Child = nmuAirPorts;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuAccountCharacteristics":
                        frmAccountCharacteristics mnuAccountCharacteristics = new frmAccountCharacteristics();
                        mnuAccountCharacteristics.Tittle = TitleControl;
                        mnuAccountCharacteristics.tagID = intTotalTags;
                        mnuAccountCharacteristics.Desechar += new frmAccountCharacteristics.DesecharEventHandler(desecharIcono);
                        mnuAccountCharacteristics.Dock = WF.DockStyle.Fill; host.Child = mnuAccountCharacteristics;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;

                    case "mnuSupplierFE":

                        frmSupplierFE mnuSupplier = new frmSupplierFE();

                        mnuSupplier.Tittle = TitleControl;
                        mnuSupplier.tagID = intTotalTags;

                        mnuSupplier.Desechar += new frmSupplierFE.DesecharEventHandler(desecharIcono);
                        mnuSupplier.Dock = WF.DockStyle.Fill;
                        host.Child = mnuSupplier;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;

                        break;


                    case "mnuEconomicActivities":
                        FrmActivitiesEconomicas mnuEconomicActivities = new FrmActivitiesEconomicas();
                        mnuEconomicActivities.Tittle = TitleControl;
                        mnuEconomicActivities.tagID = intTotalTags;
                        mnuEconomicActivities.Desechar += new FrmActivitiesEconomicas.DesecharEventHandler(desecharIcono);
                        mnuEconomicActivities.Dock = WF.DockStyle.Fill; host.Child = mnuEconomicActivities;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuSalesType":
                        frmBasicTable mnuSalesType = new frmBasicTable();
                        mnuSalesType.Tittle = TitleControl;
                        mnuSalesType.tagID = intTotalTags;
                        mnuSalesType.TableName = "SalesType";
                        mnuSalesType.Desechar += new frmBasicTable.DesecharEventHandler(desecharIcono);
                        mnuSalesType.Dock = WF.DockStyle.Fill; host.Child = mnuSalesType;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;

                    case "mnuTypeSuppliers":
                        frmBasicTable mnuTypeSuppliers = new frmBasicTable();
                        mnuTypeSuppliers.Tittle = TitleControl;
                        mnuTypeSuppliers.tagID = intTotalTags;
                        mnuTypeSuppliers.TableName = "FE_SupplierType";
                        mnuTypeSuppliers.Desechar += new frmBasicTable.DesecharEventHandler(desecharIcono);
                        mnuTypeSuppliers.Dock = WF.DockStyle.Fill; host.Child = mnuTypeSuppliers;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuTaxes":
                        frmTaxes mnuTaxes = new frmTaxes();
                        mnuTaxes.Tittle = TitleControl;
                        mnuTaxes.tagID = intTotalTags;
                        mnuTaxes.Desechar += new frmTaxes.DesecharEventHandler(desecharIcono);
                        mnuTaxes.Dock = WF.DockStyle.Fill; host.Child = mnuTaxes;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuTaxPayerType":
                        frmBasicTable mnuTaxPayerType = new frmBasicTable();
                        mnuTaxPayerType.Tittle = TitleControl;
                        mnuTaxPayerType.tagID = intTotalTags;
                        mnuTaxPayerType.TableName = "TaxPayerType";
                        mnuTaxPayerType.Desechar += new frmBasicTable.DesecharEventHandler(desecharIcono);
                        mnuTaxPayerType.Dock = WF.DockStyle.Fill; host.Child = mnuTaxPayerType;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuZones":
                        frmBasicTable mnuZones = new frmBasicTable();
                        mnuZones.Tittle = TitleControl;
                        mnuZones.tagID = intTotalTags;
                        mnuZones.TableName = "Zones";
                        mnuZones.Desechar += new frmBasicTable.DesecharEventHandler(desecharIcono);
                        mnuZones.Dock = WF.DockStyle.Fill; host.Child = mnuZones;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuFEEConfiguration":
                        frmFEEConfiguration mnuFEEConfiguration = new frmFEEConfiguration();
                        mnuFEEConfiguration.Tittle = TitleControl;
                        mnuFEEConfiguration.tagID = intTotalTags;
                        mnuFEEConfiguration.Desechar += new frmFEEConfiguration.DesecharEventHandler(desecharIcono);
                        mnuFEEConfiguration.Dock = WF.DockStyle.Fill; host.Child = mnuFEEConfiguration;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;
                        //System.Windows.Forms.Application.EnableVisualStyles();
                        OptionShow = true;
                        break;
                    case "mnuVentasOnline":
                        frmOnline mnuVentasOnline = new frmOnline();
                        //frmFEEConfiguration mnuFEEConfiguration = new frmFEEConfiguration();
                        mnuVentasOnline.Tittle = TitleControl;
                        mnuVentasOnline.tagID = intTotalTags;
                        mnuVentasOnline.Desechar += new frmOnline.DesecharEventHandler(desecharIcono);
                        mnuVentasOnline.Dock = WF.DockStyle.Fill; host.Child = mnuVentasOnline;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;
                        //System.Windows.Forms.Application.EnableVisualStyles();
                        OptionShow = true;
                        break;
                    case "mnuRangoCartera":
                        frmDiasCartera mnuRangoCartera = new frmDiasCartera();
                        mnuRangoCartera.Tittle = TitleControl;
                        mnuRangoCartera.tagID = intTotalTags;
                        mnuRangoCartera.Desechar += new frmDiasCartera.DesecharEventHandler(desecharIcono);
                        mnuRangoCartera.Dock = WF.DockStyle.Fill; host.Child = mnuRangoCartera;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuCustomerTypes":
                        frmBasicTable mnuCustomerTypes = new frmBasicTable();
                        mnuCustomerTypes.Tittle = TitleControl;
                        mnuCustomerTypes.tagID = intTotalTags;
                        mnuCustomerTypes.TableName = "CustomerType";
                        mnuCustomerTypes.Desechar += new frmBasicTable.DesecharEventHandler(desecharIcono);
                        mnuCustomerTypes.Dock = WF.DockStyle.Fill; host.Child = mnuCustomerTypes;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuCustomerGroups":
                        frmBasicTable mnuCustomerGroups = new frmBasicTable();
                        mnuCustomerGroups.Tittle = TitleControl;
                        mnuCustomerGroups.tagID = intTotalTags;
                        mnuCustomerGroups.TableName = "CustomerGroup";
                        mnuCustomerGroups.Desechar += new frmBasicTable.DesecharEventHandler(desecharIcono);
                        mnuCustomerGroups.Dock = WF.DockStyle.Fill; host.Child = mnuCustomerGroups;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "MnuCodigoDANE":
                        frmCodigoDANE MnuCodigoDANE = new frmCodigoDANE();
                        MnuCodigoDANE.Tittle = TitleControl;
                        MnuCodigoDANE.tagID = intTotalTags;
                        MnuCodigoDANE.Desechar += new frmCodigoDANE.DesecharEventHandler(desecharIcono);
                        MnuCodigoDANE.Dock = WF.DockStyle.Fill; host.Child = MnuCodigoDANE;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuMAC":
                        frmUserMAC mnuMAC = new frmUserMAC();
                        mnuMAC.Tittle = TitleControl;
                        mnuMAC.tagID = intTotalTags;
                        mnuMAC.Desechar += new frmUserMAC.DesecharEventHandler(desecharIcono);
                        mnuMAC.Dock = WF.DockStyle.Fill; host.Child = mnuMAC;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuBankingAccounts":
                        frmBankingAccounts mnuBankingAccounts = new frmBankingAccounts();
                        mnuBankingAccounts.Tittle = TitleControl;
                        mnuBankingAccounts.tagID = intTotalTags;
                        mnuBankingAccounts.Desechar += new frmBankingAccounts.DesecharEventHandler(desecharIcono);
                        mnuBankingAccounts.Dock = WF.DockStyle.Fill; host.Child = mnuBankingAccounts;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuStochCheck":
                        frmCheckStock mnuStochCheck = new frmCheckStock();
                        mnuStochCheck.Tittle = TitleControl;
                        mnuStochCheck.tagID = intTotalTags;
                        mnuStochCheck.Desechar += new frmCheckStock.DesecharEventHandler(desecharIcono);
                        mnuStochCheck.Dock = WF.DockStyle.Fill; host.Child = mnuStochCheck;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuChecksPrinting":
                        frmChecksFormats mnuChecksPrinting = new frmChecksFormats();
                        mnuChecksPrinting.Tittle = TitleControl;
                        mnuChecksPrinting.tagID = intTotalTags;
                        mnuChecksPrinting.Desechar += new frmChecksFormats.DesecharEventHandler(desecharIcono);
                        mnuChecksPrinting.Dock = WF.DockStyle.Fill; host.Child = mnuChecksPrinting;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuCompanies":
                        frmCompanies mnuCompanies = new frmCompanies();
                        mnuCompanies.Tittle = TitleControl;
                        mnuCompanies.tagID = intTotalTags;
                        mnuCompanies.Desechar += new frmCompanies.DesecharEventHandler(desecharIcono);
                        mnuCompanies.Dock = WF.DockStyle.Fill; host.Child = mnuCompanies;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuAccountingDocuments":
                        frmAccountingDocuments mnuAccountingDocuments = new frmAccountingDocuments();
                        mnuAccountingDocuments.Tittle = TitleControl;
                        mnuAccountingDocuments.tagID = intTotalTags;
                        mnuAccountingDocuments.Desechar += new frmAccountingDocuments.DesecharEventHandler(desecharIcono);
                        mnuAccountingDocuments.Dock = WF.DockStyle.Fill; host.Child = mnuAccountingDocuments;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuCostCenter":
                        frmCenterCosts mnuCostCenter = new frmCenterCosts();
                        mnuCostCenter.Tittle = TitleControl;
                        mnuCostCenter.tagID = intTotalTags;
                        mnuCostCenter.Desechar += new frmCenterCosts.DesecharEventHandler(desecharIcono);
                        mnuCostCenter.Dock = WF.DockStyle.Fill; host.Child = mnuCostCenter;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuAlternatingCodes":
                        frmAlternatingCodes mnuAlternatingCodes = new frmAlternatingCodes();
                        mnuAlternatingCodes.Tittle = TitleControl;
                        mnuAlternatingCodes.tagID = intTotalTags;
                        mnuAlternatingCodes.Desechar += new frmAlternatingCodes.DesecharEventHandler(desecharIcono);
                        mnuAlternatingCodes.Dock = WF.DockStyle.Fill; host.Child = mnuAlternatingCodes;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuTransactions1":
                        frmTransactionsCountable mnuTransactions1 = new frmTransactionsCountable();
                        mnuTransactions1.Tittle = TitleControl;
                        mnuTransactions1.tagID = intTotalTags;
                        mnuTransactions1.Desechar += new frmTransactionsCountable.DesecharEventHandler(desecharIcono);
                        mnuTransactions1.Dock = WF.DockStyle.Fill; host.Child = mnuTransactions1;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuAccounts":
                        frmAccounts mnuAccounts = new frmAccounts();
                        mnuAccounts.Tittle = TitleControl;
                        mnuAccounts.tagID = intTotalTags;
                        mnuAccounts.Desechar += new frmAccounts.DesecharEventHandler(desecharIcono);
                        mnuAccounts.Dock = WF.DockStyle.Fill; host.Child = mnuAccounts;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuFixedTransaction":
                        frmFixedTransactions mnuFixedTransaction = new frmFixedTransactions();
                        mnuFixedTransaction.Tittle = TitleControl;
                        mnuFixedTransaction.tagID = intTotalTags;
                        mnuFixedTransaction.Desechar += new frmFixedTransactions.DesecharEventHandler(desecharIcono);
                        mnuFixedTransaction.Dock = WF.DockStyle.Fill; host.Child = mnuFixedTransaction;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuRegistries":
                        frmRegistries mnuRegistries = new frmRegistries();
                        mnuRegistries.Tittle = TitleControl;
                        mnuRegistries.tagID = intTotalTags;
                        mnuRegistries.Desechar += new frmRegistries.DesecharEventHandler(desecharIcono);
                        mnuRegistries.Dock = WF.DockStyle.Fill; host.Child = mnuRegistries;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuInflation":
                        frmInflation mnuInflation = new frmInflation();
                        mnuInflation.Tittle = TitleControl;
                        mnuInflation.tagID = intTotalTags;
                        mnuInflation.Desechar += new frmInflation.DesecharEventHandler(desecharIcono);
                        mnuInflation.Dock = WF.DockStyle.Fill; host.Child = mnuInflation;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuInitialCountableBalances":
                        frmInitialCountableBalances mnuInitialCountableBalances = new frmInitialCountableBalances();
                        mnuInitialCountableBalances.Tittle = TitleControl;
                        mnuInitialCountableBalances.tagID = intTotalTags;
                        mnuInitialCountableBalances.Desechar += new frmInitialCountableBalances.DesecharEventHandler(desecharIcono);
                        mnuInitialCountableBalances.Dock = WF.DockStyle.Fill; host.Child = mnuInitialCountableBalances;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuCountableBudget":
                        frmBudget mnuCountableBudget = new frmBudget();
                        mnuCountableBudget.Tittle = TitleControl;
                        mnuCountableBudget.tagID = intTotalTags;
                        mnuCountableBudget.Desechar += new frmBudget.DesecharEventHandler(desecharIcono);
                        mnuCountableBudget.Dock = WF.DockStyle.Fill; host.Child = mnuCountableBudget;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuLostAndUtilityAccounts":
                        frmLostAndUtilityAccounts mnuLostAndUtilityAccounts = new frmLostAndUtilityAccounts();
                        mnuLostAndUtilityAccounts.Tittle = TitleControl;
                        mnuLostAndUtilityAccounts.tagID = intTotalTags;
                        mnuLostAndUtilityAccounts.Desechar += new frmLostAndUtilityAccounts.DesecharEventHandler(desecharIcono);
                        mnuLostAndUtilityAccounts.Dock = WF.DockStyle.Fill; host.Child = mnuLostAndUtilityAccounts;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuResolutionChangeAgencyBranch":
                        frmResolutionChangeAgencyBranch mnuResolutionChangeAgencyBranch = new frmResolutionChangeAgencyBranch();
                        mnuResolutionChangeAgencyBranch.Tittle = TitleControl;
                        mnuResolutionChangeAgencyBranch.tagID = intTotalTags;
                        mnuResolutionChangeAgencyBranch.Desechar += new frmResolutionChangeAgencyBranch.DesecharEventHandler(desecharIcono);
                        mnuResolutionChangeAgencyBranch.Dock = WF.DockStyle.Fill; host.Child = mnuResolutionChangeAgencyBranch;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuLogAuditoria":
                        LogAuditoria.clsLog mnuLogAuditoria = new LogAuditoria.clsLog();
                        mnuLogAuditoria.Title = TitleControl;
                        mnuLogAuditoria.TagID = intTotalTags;
                        mnuLogAuditoria.UdlFileName = "BackOffice.udl";
                        mnuLogAuditoria.UdlFileAut = "AutConnection.udl";
                        mnuLogAuditoria.TravelAgyBranchId = BackOffice.Backoffice.General.gintTravelAgencyBranchID;
                        mnuLogAuditoria.appName = "Backoffice";
                        mnuLogAuditoria.Desechar += new LogAuditoria.clsLog.DesecharEventHandler(desecharIcono);
                        host.Child = mnuLogAuditoria.Show();
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuConfSabre":
                        frmSabre mnuConfSabre = new frmSabre();
                        mnuConfSabre.Tittle = TitleControl;
                        mnuConfSabre.tagID = intTotalTags;
                        mnuConfSabre.Desechar += new frmSabre.DesecharEventHandler(desecharIcono);
                        mnuConfSabre.Dock = WF.DockStyle.Fill; host.Child = mnuConfSabre;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuRol":
                        frmRol mnuRol = new frmRol();
                        mnuRol.Tittle = TitleControl;
                        mnuRol.tagID = intTotalTags;
                        mnuRol.Desechar += new frmRol.DesecharEventHandler(desecharIcono);
                        mnuRol.Dock = WF.DockStyle.Fill; host.Child = mnuRol;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuModifyIdentification":
                        frmThirdPartiesModify mnuModifyIdentification = new frmThirdPartiesModify();
                        mnuModifyIdentification.Tittle = TitleControl;
                        mnuModifyIdentification.tagID = intTotalTags;
                        mnuModifyIdentification.Desechar += new frmThirdPartiesModify.DesecharEventHandler(desecharIcono);
                        mnuModifyIdentification.Dock = WF.DockStyle.Fill; host.Child = mnuModifyIdentification;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuUnifyThirdParties":
                        ThirdPartiesUnify mnuUnifyThirdParties = new ThirdPartiesUnify();
                        mnuUnifyThirdParties.Tittle = TitleControl;
                        mnuUnifyThirdParties.tagID = intTotalTags;
                        mnuUnifyThirdParties.Desechar += new ThirdPartiesUnify.DesecharEventHandler(desecharIcono);
                        mnuUnifyThirdParties.Dock = WF.DockStyle.Fill; host.Child = mnuUnifyThirdParties;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "MnuBranches":
                        FrmTravelAgencyBranch MnuBranches = new FrmTravelAgencyBranch();
                        MnuBranches.Tittle = TitleControl;
                        MnuBranches.tagID = intTotalTags;
                        MnuBranches.Desechar += new FrmTravelAgencyBranch.DesecharEventHandler(desecharIcono);
                        MnuBranches.Dock = WF.DockStyle.Fill; host.Child = MnuBranches;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuUserBD":
                        frmUserBD objForm = new frmUserBD();
                        objForm.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
                        objForm.ShowDialog();
                        objForm = null;
                        break;
                    case "mnuChangePasswordUser":
                        frmChangePasswordUser mnuChangePasswordUser = new frmChangePasswordUser();
                        mnuChangePasswordUser.Tittle = TitleControl;
                        mnuChangePasswordUser.tagID = intTotalTags;
                        mnuChangePasswordUser.Desechar += new frmChangePasswordUser.DesecharEventHandler(desecharIcono);
                        mnuChangePasswordUser.Dock = WF.DockStyle.Fill; host.Child = mnuChangePasswordUser;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "MnuRelogin":
                        string fileName = string.Empty;
                        fileName = System.Windows.Forms.Application.StartupPath + @"\IntegraMenu.exe";
                        System.Diagnostics.Process proc = new System.Diagnostics.Process();
                        proc.EnableRaisingEvents = false;
                        proc.StartInfo.FileName = fileName;
                        proc.Start();
                        this.Close();
                        break;
                    case "mnuHelp":
                        frmAcercade objFormA = new frmAcercade();
                        objFormA.Show();
                        objFormA = null;
                        break;
                    case "mnuLimpiaBD": //Proceso Data Quality (Purge)  
                        DateTime FechaCorteDefinida = new DateTime(1900, 1, 1);
                        BackOffice.frmConfirmacionBackUp objFormConfirmacion = new BackOffice.frmConfirmacionBackUp();
                        objFormConfirmacion.StartPosition = WF.FormStartPosition.CenterScreen;
                        objFormConfirmacion.ShowDialog();

                        if (objFormConfirmacion.DialogResult == WF.DialogResult.OK)
                        {
                            BackOffice.frmAceptacionInicioLimpiezaBD frmObj = new BackOffice.frmAceptacionInicioLimpiezaBD();
                            frmObj.StartPosition = WF.FormStartPosition.CenterScreen;

                            if (frmObj.ShowDialog() == WF.DialogResult.OK)
                            {
                                BackOffice.frmFechaCorteLimpiezaBD frmObj1 = new BackOffice.frmFechaCorteLimpiezaBD();
                                frmObj1.StartPosition = WF.FormStartPosition.CenterScreen;
                                if (frmObj1.ShowDialog() == WF.DialogResult.OK)
                                {
                                    FechaCorteDefinida = frmObj1.GetFechaCorte();
                                    //Inicio logica para Purge de la base 
                                    MessageBox.Show("Se realizó la limpieza!, la información fue eliminada desde el inicio hasta la fecha de corte " + FechaCorteDefinida.ToShortDateString() + ", recuerde que para acceder a la información eliminada debe iniciar sesión en modo \"Histórico\"", "Notificacion!", MessageBoxButton.OK, MessageBoxImage.Information);
                                }
                                else if (frmObj1.DialogResult == WF.DialogResult.Abort)
                                {
                                    MessageBox.Show("Limpieza no realizada!", "Error!", MessageBoxButton.OK, MessageBoxImage.Stop);
                                }
                            }
                        }
                        break;
                    case "mnuCargaTercerosSaldos": //Proceso Cargue automatico de Terceros y Saldos Iniciales con plantilla Excel 
                        using (WF.Form frm = new frmCargueInicialTercerosSaldos())
                        {
                            frm.StartPosition = WF.FormStartPosition.CenterScreen;
                            frm.ShowDialog();
                        }
                        break;
                    #endregion
                    #region Ventas
                    //Modulo de Ventas
                    case "mnuInvoice":

                        frmInvoiceUC Facturacion = new frmInvoiceUC();
                        Facturacion.Tittle = TitleControl;
                        Facturacion.tagID = intTotalTags;
                        Facturacion.Desechar += new frmInvoiceUC.DesecharEventHandler(desecharIcono);
                        Facturacion.MostrarManual += new frmInvoiceUC.MostrarManualEventHandler(ControlU_MostrarManual);
                        Facturacion.Dock = WF.DockStyle.Fill; host.Child = Facturacion;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;

                    case "mnuBillinClosing":
                        frmBillingClosing mnuBillinClosing = new frmBillingClosing();
                        mnuBillinClosing.Tittle = TitleControl;
                        mnuBillinClosing.tagID = intTotalTags;
                        mnuBillinClosing.Desechar += new frmBillingClosing.DesecharEventHandler(desecharIcono);
                        mnuBillinClosing.MostrarManual += new frmBillingClosing.MostrarManualEventHandler(ControlU_MostrarManual);
                        mnuBillinClosing.Dock = WF.DockStyle.Fill; host.Child = mnuBillinClosing;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;

                    case "mnuNotesCR":
                        frmNotes mnuNotesCR = new frmNotes();
                        mnuNotesCR.Tittle = TitleControl;
                        mnuNotesCR.tagID = intTotalTags;
                        mnuNotesCR.Desechar += new frmNotes.DesecharEventHandler(desecharIcono);
                        mnuNotesCR.loadNoteDebit += new frmNotes.loadNoteDebitEventHandler(loadND);
                        mnuNotesCR.MostrarManual += new frmNotes.MostrarManualEventHandler(ControlU_MostrarManual);
                        mnuNotesCR.Dock = WF.DockStyle.Fill; host.Child = mnuNotesCR;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;

                    case "mnuNotesDB":
                        OtherNotesD mnuNotesDB = new OtherNotesD();
                        mnuNotesDB.Tittle = TitleControl;
                        mnuNotesDB.tagID = intTotalTags;
                        mnuNotesDB.Desechar += new OtherNotesD.DesecharEventHandler(desecharIcono);
                        mnuNotesDB.MostrarManual += new OtherNotesD.MostrarManualEventHandler(ControlU_MostrarManual);
                        mnuNotesDB.Dock = WF.DockStyle.Fill;
                        mnuNotesDB.Mostrar = true;
                        host.Child = mnuNotesDB;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;

                    case "mnuChargeNotes":
                        frmGuaranteeChargeNotes mnuChargeNotes = new frmGuaranteeChargeNotes();
                        mnuChargeNotes.Tittle = TitleControl;
                        mnuChargeNotes.tagID = intTotalTags;
                        mnuChargeNotes.Desechar += new frmGuaranteeChargeNotes.DesecharEventHandler(desecharIcono);
                        mnuChargeNotes.MostrarManual += new frmGuaranteeChargeNotes.MostrarManualEventHandler(ControlU_MostrarManual);
                        mnuChargeNotes.Dock = WF.DockStyle.Fill; host.Child = mnuChargeNotes;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;

                    case "mnuPaymentModified":
                        frmChangePayment mnuPaymentModified = new frmChangePayment();
                        mnuPaymentModified.Tittle = TitleControl;
                        mnuPaymentModified.tagID = intTotalTags;
                        mnuPaymentModified.MostrarManual += new frmChangePayment.MostrarManualEventHandler(ControlU_MostrarManual);
                        mnuPaymentModified.Desechar += new frmChangePayment.DesecharEventHandler(desecharIcono);
                        mnuPaymentModified.Dock = WF.DockStyle.Fill; host.Child = mnuPaymentModified;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;



                    case "mnuBillReferences":
                        frmBillReference mnuBillReferences = new frmBillReference();
                        mnuBillReferences.Tittle = TitleControl;
                        mnuBillReferences.tagID = intTotalTags;
                        mnuBillReferences.Desechar += new frmBillReference.DesecharEventHandler(desecharIcono);
                        mnuBillReferences.MostrarManual += new frmBillReference.MostrarManualEventHandler(ControlU_MostrarManual);
                        mnuBillReferences.Dock = WF.DockStyle.Fill; host.Child = mnuBillReferences;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;


                    case "mnuSalesBudget":
                        frmSalesBudget mnuSalesBudget = new frmSalesBudget();
                        mnuSalesBudget.Tittle = TitleControl;
                        mnuSalesBudget.tagID = intTotalTags;
                        mnuSalesBudget.Desechar += new frmSalesBudget.DesecharEventHandler(desecharIcono);
                        mnuSalesBudget.MostrarManual += new frmSalesBudget.MostrarManualEventHandler(ControlU_MostrarManual);
                        mnuSalesBudget.Dock = WF.DockStyle.Fill; host.Child = mnuSalesBudget;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;

                    case "mnuReferences":
                        frmReference mnuReferences = new frmReference();
                        mnuReferences.Tittle = TitleControl;
                        mnuReferences.tagID = intTotalTags;
                        mnuReferences.Desechar += new frmReference.DesecharEventHandler(desecharIcono);
                        mnuReferences.MostrarManual += new frmReference.MostrarManualEventHandler(ControlU_MostrarManual);
                        mnuReferences.Dock = WF.DockStyle.Fill; host.Child = mnuReferences;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;

                    case "mnuRevisaTkt":
                        frmRevisaTKT mnuRevisaTkt = new frmRevisaTKT();
                        mnuRevisaTkt.Tittle = TitleControl;
                        mnuRevisaTkt.tagID = intTotalTags;
                        mnuRevisaTkt.Desechar += new frmRevisaTKT.DesecharEventHandler(desecharIcono);
                        mnuRevisaTkt.MostrarManual += new frmRevisaTKT.MostrarManualEventHandler(ControlU_MostrarManual);
                        mnuRevisaTkt.Dock = WF.DockStyle.Fill; host.Child = mnuRevisaTkt;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;

                    case "mnuChangeSalesMan":
                        frmChangeSalesMan mnuChangeSalesMan = new frmChangeSalesMan();
                        mnuChangeSalesMan.Tittle = TitleControl;
                        mnuChangeSalesMan.tagID = intTotalTags;
                        mnuChangeSalesMan.Desechar += new frmChangeSalesMan.DesecharEventHandler(desecharIcono);
                        mnuChangeSalesMan.MostrarManual += new frmChangeSalesMan.MostrarManualEventHandler(ControlU_MostrarManual);
                        mnuChangeSalesMan.Dock = WF.DockStyle.Fill; host.Child = mnuChangeSalesMan;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;


                    case "mnuChangeIataCode":
                        frmModifyIataOfTicket mnuChangeIataCode = new frmModifyIataOfTicket();
                        mnuChangeIataCode.Tittle = TitleControl;
                        mnuChangeIataCode.tagID = intTotalTags;
                        mnuChangeIataCode.Desechar += new frmModifyIataOfTicket.DesecharEventHandler(desecharIcono);
                        mnuChangeIataCode.MostrarManual += new frmModifyIataOfTicket.MostrarManualEventHandler(ControlU_MostrarManual);
                        mnuChangeIataCode.Dock = WF.DockStyle.Fill; host.Child = mnuChangeIataCode;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;

                    case "mnuChangeSupplier":
                        frmChangeSupplier mnuChangeSupplier = new frmChangeSupplier();
                        mnuChangeSupplier.Tittle = TitleControl;
                        mnuChangeSupplier.tagID = intTotalTags;
                        mnuChangeSupplier.Desechar += new frmChangeSupplier.DesecharEventHandler(desecharIcono);
                        mnuChangeSupplier.MostrarManual += new frmChangeSupplier.MostrarManualEventHandler(ControlU_MostrarManual);
                        mnuChangeSupplier.Dock = WF.DockStyle.Fill; host.Child = mnuChangeSupplier;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;

                    case "mnuPrintVoucherCopia":
                        frmPrintVoucher mnuPrintVoucherCopia = new frmPrintVoucher();
                        mnuPrintVoucherCopia.Tittle = TitleControl;
                        mnuPrintVoucherCopia.tagID = intTotalTags;
                        mnuPrintVoucherCopia.Desechar += new frmPrintVoucher.DesecharEventHandler(desecharIcono);
                        mnuPrintVoucherCopia.MostrarManual += new frmPrintVoucher.MostrarManualEventHandler(ControlU_MostrarManual);
                        mnuPrintVoucherCopia.Dock = WF.DockStyle.Fill; host.Child = mnuPrintVoucherCopia;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;

                    case "mnuCambioVentaCorporativo":
                        frmChangeCorporatecustomer mnuCambioVentaCorporativo = new frmChangeCorporatecustomer();
                        mnuCambioVentaCorporativo.Tittle = TitleControl;
                        mnuCambioVentaCorporativo.tagID = intTotalTags;
                        mnuCambioVentaCorporativo.Desechar += new frmChangeCorporatecustomer.DesecharEventHandler(desecharIcono);
                        mnuCambioVentaCorporativo.MostrarManual += new frmChangeCorporatecustomer.MostrarManualEventHandler(ControlU_MostrarManual);
                        mnuCambioVentaCorporativo.Dock = WF.DockStyle.Fill; host.Child = mnuCambioVentaCorporativo;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;

                    case "mnuFilesDel":
                        frmDelFiles mnuFilesDel = new frmDelFiles();
                        mnuFilesDel.Tittle = TitleControl;
                        mnuFilesDel.tagID = intTotalTags;
                        mnuFilesDel.Desechar += new frmDelFiles.DesecharEventHandler(desecharIcono);
                        mnuFilesDel.MostrarManual += new frmDelFiles.MostrarManualEventHandler(ControlU_MostrarManual);
                        mnuFilesDel.Dock = WF.DockStyle.Fill; host.Child = mnuFilesDel;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    #endregion
                    #region Tesoreria

                    case "mnuDepositOfCustomer":
                        frmDepositToCustomer mnuDepositOfCustomer = new frmDepositToCustomer();
                        mnuDepositOfCustomer.Tittle = TitleControl;
                        mnuDepositOfCustomer.tagID = intTotalTags;
                        mnuDepositOfCustomer.Desechar += new frmDepositToCustomer.DesecharEventHandler(desecharIcono);
                        mnuDepositOfCustomer.Dock = WF.DockStyle.Fill; host.Child = mnuDepositOfCustomer;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;

                    case "nmuSupplierDeposits":
                        frmDepositToSupplier nmuSupplierDeposits = new frmDepositToSupplier();
                        nmuSupplierDeposits.Tittle = TitleControl;
                        nmuSupplierDeposits.tagID = intTotalTags;
                        nmuSupplierDeposits.Desechar += new frmDepositToSupplier.DesecharEventHandler(desecharIcono);
                        nmuSupplierDeposits.Dock = WF.DockStyle.Fill; host.Child = nmuSupplierDeposits;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;

                    case "mnuDepositDevolution":
                        frmCustomerDepositDevolution mnuDepositDevolution = new frmCustomerDepositDevolution();
                        mnuDepositDevolution.Tittle = TitleControl;
                        mnuDepositDevolution.tagID = intTotalTags;
                        mnuDepositDevolution.Desechar += new frmCustomerDepositDevolution.DesecharEventHandler(desecharIcono);
                        mnuDepositDevolution.Dock = WF.DockStyle.Fill; host.Child = mnuDepositDevolution;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;

                    case "mnuChangeCustomerByDeposit":
                        frmChangeCustomerDeposit mnuChangeCustomerByDeposit = new frmChangeCustomerDeposit();
                        mnuChangeCustomerByDeposit.Tittle = TitleControl;
                        mnuChangeCustomerByDeposit.tagID = intTotalTags;
                        mnuChangeCustomerByDeposit.Desechar += new frmChangeCustomerDeposit.DesecharEventHandler(desecharIcono);
                        mnuChangeCustomerByDeposit.Dock = WF.DockStyle.Fill; host.Child = mnuChangeCustomerByDeposit;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;

                    case "mnuWithdrawal":
                        frmPagoTercero mnuWithdrawal = new frmPagoTercero();
                        mnuWithdrawal.Tittle = TitleControl;
                        mnuWithdrawal.tagID = intTotalTags;
                        mnuWithdrawal.blnTesoreria = true;
                        mnuWithdrawal.Desechar += new frmPagoTercero.DesecharEventHandler(desecharIcono);
                        mnuWithdrawal.Dock = WF.DockStyle.Fill; host.Child = mnuWithdrawal;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuNC":
                        frmNotaTesoreria mnuNC = new frmNotaTesoreria();
                        mnuNC.Tittle = TitleControl;
                        mnuNC.tagID = intTotalTags;
                        mnuNC.EsTesoreria = true;
                        mnuNC.Tesoreria = false;
                        mnuNC.Desechar += new frmNotaTesoreria.DesecharEventHandler(desecharIcono);
                        mnuNC.Dock = WF.DockStyle.Fill; host.Child = mnuNC;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuND":
                        frmNotaTesoreria mnuND = new frmNotaTesoreria();
                        mnuND.Tittle = TitleControl;
                        mnuND.tagID = intTotalTags;
                        mnuND.EsTesoreria = true;
                        mnuND.Tesoreria = true;
                        mnuND.Desechar += new frmNotaTesoreria.DesecharEventHandler(desecharIcono);
                        mnuND.Dock = WF.DockStyle.Fill; host.Child = mnuND;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuIssueRC":
                        frmRC mnuIssueRC = new frmRC();
                        mnuIssueRC.Tittle = TitleControl;
                        mnuIssueRC.tagID = intTotalTags;
                        mnuIssueRC.ControlImp = false;
                        mnuIssueRC.impManual = false;
                        mnuIssueRC.Desechar += new frmRC.DesecharEventHandler(desecharIcono);
                        mnuIssueRC.Dock = WF.DockStyle.Fill; host.Child = mnuIssueRC;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuBankingTransfer":
                        frmTransfer mnuBankingTransfer = new frmTransfer();
                        mnuBankingTransfer.Tittle = TitleControl;
                        mnuBankingTransfer.tagID = intTotalTags;
                        mnuBankingTransfer.Desechar += new frmTransfer.DesecharEventHandler(desecharIcono);
                        mnuBankingTransfer.Dock = WF.DockStyle.Fill; host.Child = mnuBankingTransfer;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;

                    case "mnuBankingTransferTC":
                        frmTransferTC BuTC = new frmTransferTC();
                        BuTC.Tittle = TitleControl;
                        BuTC.tagID = intTotalTags;
                        BuTC.Desechar += new frmTransferTC.DesecharEventHandler(desecharIcono);
                        BuTC.Dock = WF.DockStyle.Fill;
                        host.Child = BuTC;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;
                        OptionShow = true;
                        break;

                    case "mnuBalances":
                        frmAccountsBalances mnuBalances = new frmAccountsBalances();
                        mnuBalances.Tittle = TitleControl;
                        mnuBalances.tagID = intTotalTags;
                        mnuBalances.Desechar += new frmAccountsBalances.DesecharEventHandler(desecharIcono);
                        mnuBalances.Dock = WF.DockStyle.Fill; host.Child = mnuBalances;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuTreasuryClosing":
                        frmTreasuryClosing mnuTreasuryClosing = new frmTreasuryClosing();
                        mnuTreasuryClosing.Tittle = TitleControl;
                        mnuTreasuryClosing.tagID = intTotalTags;
                        mnuTreasuryClosing.Desechar += new frmTreasuryClosing.DesecharEventHandler(desecharIcono);
                        mnuTreasuryClosing.Dock = WF.DockStyle.Fill; host.Child = mnuTreasuryClosing;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuManualC":
                        CriteriesBankingConciliation mnuManualC = new CriteriesBankingConciliation();
                        mnuManualC.Tittle = TitleControl;
                        mnuManualC.tagID = intTotalTags;
                        mnuManualC.Desechar += new CriteriesBankingConciliation.DesecharEventHandler(desecharIcono);
                        mnuManualC.Dock = WF.DockStyle.Fill; host.Child = mnuManualC;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "MnuAutomaticConcilation":
                        AutomaticConcilation MnuAutomaticConcilation = new AutomaticConcilation();
                        MnuAutomaticConcilation.Tittle = TitleControl;
                        MnuAutomaticConcilation.tagID = intTotalTags;
                        MnuAutomaticConcilation.Desechar += new AutomaticConcilation.DesecharEventHandler(desecharIcono);
                        MnuAutomaticConcilation.Dock = WF.DockStyle.Fill; host.Child = MnuAutomaticConcilation;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuPrintConciliation":
                        FrmPrintBankingConciliation mnuPrintConciliation = new FrmPrintBankingConciliation();
                        mnuPrintConciliation.Tittle = TitleControl;
                        mnuPrintConciliation.tagID = intTotalTags;
                        mnuPrintConciliation.Desechar += new FrmPrintBankingConciliation.DesecharEventHandler(desecharIcono);
                        mnuPrintConciliation.Dock = WF.DockStyle.Fill; host.Child = mnuPrintConciliation;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuEgreTarCred":
                        frmTRT mnuEgreTarCred = new frmTRT();
                        mnuEgreTarCred.Tittle = TitleControl;
                        mnuEgreTarCred.tagID = intTotalTags;
                        mnuEgreTarCred.Desechar += new frmTRT.DesecharEventHandler(desecharIcono);
                        mnuEgreTarCred.Dock = WF.DockStyle.Fill; host.Child = mnuEgreTarCred;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;

                    case "mnuProcTo":
                        frmRTNew mnuProcTo = new frmRTNew();
                        mnuProcTo.Tittle = TitleControl;
                        mnuProcTo.tagID = intTotalTags;
                        mnuProcTo.Desechar += new frmRTNew.DesecharEventHandler(desecharIcono);
                        mnuProcTo.Dock = WF.DockStyle.Fill; host.Child = mnuProcTo;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    #endregion
                    #region Cuentas x Pagar
                    case "mnuBillsSuppliers":
                        frmFacturaProveedor mnuBillsSuppliers = new frmFacturaProveedor();
                        mnuBillsSuppliers.Tittle = TitleControl;
                        mnuBillsSuppliers.tagID = intTotalTags;
                        mnuBillsSuppliers.Desechar += new frmFacturaProveedor.DesecharEventHandler(desecharIcono);
                        mnuBillsSuppliers.Dock = WF.DockStyle.Fill; host.Child = mnuBillsSuppliers;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;

                    case "mnuSupportDocument":
                        frmDocumentoSoporte mnuSupportDocument = new frmDocumentoSoporte();
                        mnuSupportDocument.Tittle = TitleControl;
                        mnuSupportDocument.tagID = intTotalTags;
                        mnuSupportDocument.Desechar += new frmDocumentoSoporte.DesecharEventHandler(desecharIcono);
                        mnuSupportDocument.Dock = WF.DockStyle.Fill; host.Child = mnuSupportDocument;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;


                    case "mnuPaymentOfSupplier":
                        frmPagoTercero mnuPaymentOfSupplier = new frmPagoTercero();
                        mnuPaymentOfSupplier.Tittle = TitleControl;
                        mnuPaymentOfSupplier.tagID = intTotalTags;
                        mnuPaymentOfSupplier.EsTesoreria = false;
                        mnuPaymentOfSupplier.Desechar += new frmPagoTercero.DesecharEventHandler(desecharIcono);
                        mnuPaymentOfSupplier.Dock = WF.DockStyle.Fill; host.Child = mnuPaymentOfSupplier;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuNoteSuppliers":
                        frmNotesCxp mnuNoteSuppliers = new frmNotesCxp();
                        mnuNoteSuppliers.Tittle = TitleControl;
                        mnuNoteSuppliers.tagID = intTotalTags;
                        mnuNoteSuppliers.Desechar += new frmNotesCxp.DesecharEventHandler(desecharIcono);
                        mnuNoteSuppliers.Dock = WF.DockStyle.Fill; host.Child = mnuNoteSuppliers;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuNotesDebit":
                        frmNotesCxpD mnuNotesDebit = new frmNotesCxpD();
                        mnuNotesDebit.Tittle = TitleControl;
                        mnuNotesDebit.tagID = intTotalTags;
                        mnuNotesDebit.Desechar += new frmNotesCxpD.DesecharEventHandler(desecharIcono);
                        mnuNotesDebit.Dock = WF.DockStyle.Fill; host.Child = mnuNotesDebit;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuCambioNit":
                        frmCambioProveedor mnuCambioNit = new frmCambioProveedor();
                        mnuCambioNit.Tittle = TitleControl;
                        mnuCambioNit.tagID = intTotalTags;
                        mnuCambioNit.Desechar += new frmCambioProveedor.DesecharEventHandler(desecharIcono);
                        mnuCambioNit.Dock = WF.DockStyle.Fill; host.Child = mnuCambioNit;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    #endregion
                    #region Contabilidad
                    case "mnuMovement":
                        frmMovement mnuMovement = new frmMovement();
                        mnuMovement.Tittle = TitleControl;
                        mnuMovement.tagID = intTotalTags;
                        mnuMovement.Desechar += new frmMovement.DesecharEventHandler(desecharIcono);
                        mnuMovement.Dock = WF.DockStyle.Fill; host.Child = mnuMovement;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuTravelAgencies":
                        frmTravelAgency mnuTravleAgency = new frmTravelAgency();
                        mnuTravleAgency.Tittle = TitleControl;
                        mnuTravleAgency.tagID = intTotalTags;
                        mnuTravleAgency.Desechar += new frmTravelAgency.DesecharEventHandler(desecharIcono);
                        mnuTravleAgency.Dock = WF.DockStyle.Fill; host.Child = mnuTravleAgency;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;

                    case "mnuConfigDian":
                        frmCodeDian mnuConfigDian = new frmCodeDian();
                        mnuConfigDian.Tittle = TitleControl;
                        mnuConfigDian.tagID = intTotalTags;
                        mnuConfigDian.Desechar += new frmCodeDian.DesecharEventHandler(desecharIcono);
                        mnuConfigDian.Dock = WF.DockStyle.Fill; host.Child = mnuConfigDian;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;

                    case "mnuResolutionFE":

                        Administration.Administration.frmResolutionEB frmEB = new Administration.Administration.frmResolutionEB();
                        frmEB.Tittle = TitleControl;
                        frmEB.tagID = intTotalTags;
                        frmEB.Desechar += new Administration.Administration.frmResolutionEB.DesecharEventHandler(desecharIcono);
                        frmEB.Dock = WF.DockStyle.Fill; host.Child = frmEB;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;
                        OptionShow = true;

                        break;

                    case "mnuDocSoporte":

                        Administration.Administration.frmSupporDocumentFE frmSupportDoc = new Administration.Administration.frmSupporDocumentFE();
                        frmSupportDoc.Tittle = TitleControl;
                        frmSupportDoc.tagID = intTotalTags;
                        frmSupportDoc.Desechar += new Administration.Administration.frmSupporDocumentFE.DesecharEventHandler(desecharIcono);
                        frmSupportDoc.Dock = WF.DockStyle.Fill; host.Child = frmSupportDoc;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;
                        OptionShow = true;

                        break;

                    //case "mnuCierre":
                    //    frmYearClose mnuCierre = new frmYearClose();
                    //    mnuCierre.Tittle = TitleControl;
                    //    mnuCierre.tagID = intTotalTags;
                    //    mnuCierre.Desechar += new frmYearClose.DesecharEventHandler(desecharIcono);
                    //    .Dock = WF.DockStyle.Fill; host.Child =  mnuCierre;
                    //    HeaderStk.ToolTip = TitleControl; 
                    //    tb.Header = HeaderStk;
                    //    tb.Tag = intTotalTags + 1;
                    //    tb.Content = host;
                    //    tabControl1.Items.Add(tb);
                    //    tabControl1.SelectedIndex = tabControl1.Items.Count - 1;
                    //    //System.Windows.Forms.Application.EnableVisualStyles();
                    //    OptionShow = true;
                    //    break;

                    case "mnuCancela":
                        frmYearClose mnuCancela = new frmYearClose();
                        mnuCancela.Tittle = TitleControl;
                        mnuCancela.tagID = intTotalTags;
                        mnuCancela.Desechar += new frmYearClose.DesecharEventHandler(desecharIcono);
                        mnuCancela.Dock = WF.DockStyle.Fill; host.Child = mnuCancela;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuPeriodo":
                        frmPeriodClose mnuPeriodo = new frmPeriodClose();
                        mnuPeriodo.Tittle = TitleControl;
                        mnuPeriodo.tagID = intTotalTags;
                        mnuPeriodo.Desechar += new frmPeriodClose.DesecharEventHandler(desecharIcono);
                        mnuPeriodo.Dock = WF.DockStyle.Fill; host.Child = mnuPeriodo;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;

                    case "mnuCierreOtras":
                        frmAccountClose mnuCierreOtras = new frmAccountClose();
                        mnuCierreOtras.Tittle = TitleControl;
                        mnuCierreOtras.tagID = intTotalTags;
                        mnuCierreOtras.Desechar += new frmAccountClose.DesecharEventHandler(desecharIcono);
                        mnuCierreOtras.Dock = WF.DockStyle.Fill; host.Child = mnuCierreOtras;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;

                    case "mnuCalInflation":
                        frmCalInflation mnuCalInflation = new frmCalInflation();
                        mnuCalInflation.Tittle = TitleControl;
                        mnuCalInflation.tagID = intTotalTags;
                        mnuCalInflation.Desechar += new frmCalInflation.DesecharEventHandler(desecharIcono);
                        mnuCalInflation.Dock = WF.DockStyle.Fill; host.Child = mnuCalInflation;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;

                    case "ReThirdParty":
                        frmCambiaNIT ReThirdParty = new frmCambiaNIT();
                        ReThirdParty.Tittle = TitleControl;
                        ReThirdParty.tagID = intTotalTags;
                        ReThirdParty.Desechar += new frmCambiaNIT.DesecharEventHandler(desecharIcono);
                        ReThirdParty.Dock = WF.DockStyle.Fill; host.Child = ReThirdParty;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;

                    case "mnuImportMov":
                        frmContabImport mnuImportMov = new frmContabImport();
                        mnuImportMov.Tittle = TitleControl;
                        mnuImportMov.tagID = intTotalTags;
                        mnuImportMov.Desechar += new frmContabImport.DesecharEventHandler(desecharIcono);
                        mnuImportMov.Dock = WF.DockStyle.Fill; host.Child = mnuImportMov;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;


                    case "mnuConAer":
                        frmContAer mnuConAer = new frmContAer();
                        mnuConAer.Tittle = TitleControl;
                        mnuConAer.tagID = intTotalTags;
                        mnuConAer.Desechar += new frmContAer.DesecharEventHandler(desecharIcono);
                        mnuConAer.Dock = WF.DockStyle.Fill; host.Child = mnuConAer;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;

                    case "mnuEmpleados":
                        frmEmpleado mnuEmpleados = new frmEmpleado();
                        mnuEmpleados.Tittle = TitleControl;
                        mnuEmpleados.tagID = intTotalTags;
                        mnuEmpleados.Desechar += new frmEmpleado.DesecharEventHandler(desecharIcono);
                        mnuEmpleados.Dock = WF.DockStyle.Fill; host.Child = mnuEmpleados;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;

                    case "mnuConfiguraciones":
                        frmConfiguraciones mnuConfiguraciones = new frmConfiguraciones();
                        mnuConfiguraciones.Tittle = TitleControl;
                        mnuConfiguraciones.tagID = intTotalTags;
                        mnuConfiguraciones.Desechar += new frmConfiguraciones.DesecharEventHandler(desecharIcono);
                        mnuConfiguraciones.Dock = WF.DockStyle.Fill; host.Child = mnuConfiguraciones;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuRegistrarNomina":
                        frmRegistroNomina mnuRegistrarNomina = new frmRegistroNomina();
                        mnuRegistrarNomina.Tittle = TitleControl;
                        mnuRegistrarNomina.tagID = intTotalTags;
                        mnuRegistrarNomina.Desechar += new frmRegistroNomina.DesecharEventHandler(desecharIcono);
                        mnuRegistrarNomina.Dock = WF.DockStyle.Fill; host.Child = mnuRegistrarNomina;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;

                    case "mnuEmisionNomina":
                        frmEmisionNomina mnuEmisionNomina = new frmEmisionNomina();
                        mnuEmisionNomina.Tittle = TitleControl;
                        mnuEmisionNomina.tagID = intTotalTags;
                        mnuEmisionNomina.Desechar += new frmEmisionNomina.DesecharEventHandler(desecharIcono);
                        mnuEmisionNomina.Dock = WF.DockStyle.Fill; host.Child = mnuEmisionNomina;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;

                    case "mnuNovedadNomina":
                        frmNovedadNomina mnuNovedadNomina = new frmNovedadNomina();
                        mnuNovedadNomina.Tittle = TitleControl;
                        mnuNovedadNomina.tagID = intTotalTags;
                        mnuNovedadNomina.Desechar += new frmNovedadNomina.DesecharEventHandler(desecharIcono);
                        mnuNovedadNomina.Dock = WF.DockStyle.Fill; host.Child = mnuNovedadNomina;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;

                    case "mnuConALKOSTO":
                        frmInterfazContable mnuIntrfazAlkosto = new frmInterfazContable();
                        mnuIntrfazAlkosto.Tittle = TitleControl;
                        mnuIntrfazAlkosto.tagID = intTotalTags;
                        mnuIntrfazAlkosto.Desechar += new frmInterfazContable.DesecharEventHandler(desecharIcono);
                        mnuIntrfazAlkosto.Dock = WF.DockStyle.Fill; host.Child = mnuIntrfazAlkosto;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;


                    #endregion
                    #region Cartera
                    case "mnuCustomerPortofolio":
                        frmPortfolio mnuCustomerPortofolio = new frmPortfolio();
                        mnuCustomerPortofolio.Tittle = TitleControl;
                        mnuCustomerPortofolio.tagID = intTotalTags;
                        mnuCustomerPortofolio.Desechar += new frmPortfolio.DesecharEventHandler(desecharIcono);
                        mnuCustomerPortofolio.Dock = WF.DockStyle.Fill; host.Child = mnuCustomerPortofolio;
                        mnuCustomerPortofolio.ThirdPartyTypeID = 1;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuSupplierPortofolio":
                        frmPortfolio mnuSupplierPortofolio = new frmPortfolio();
                        mnuSupplierPortofolio.Tittle = TitleControl;
                        mnuSupplierPortofolio.tagID = intTotalTags;
                        mnuSupplierPortofolio.Desechar += new frmPortfolio.DesecharEventHandler(desecharIcono);
                        mnuSupplierPortofolio.Dock = WF.DockStyle.Fill; host.Child = mnuSupplierPortofolio;
                        mnuSupplierPortofolio.ThirdPartyTypeID = 2;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    #endregion
                    #region Reportes
                    #region Contabilidad
                    case "mnuDiaryBook":
                        frmDiaryBook mnuDiaryBook = new frmDiaryBook();
                        mnuDiaryBook.Tittle = TitleControl;
                        mnuDiaryBook.tagID = intTotalTags;
                        mnuDiaryBook.Desechar += new frmDiaryBook.DesecharEventHandler(desecharIcono);
                        mnuDiaryBook.Dock = WF.DockStyle.Fill; host.Child = mnuDiaryBook;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;

                    case "mnuAuxiliarBook":
                        frmAuxiliarBook mnuAuxiliarBook = new frmAuxiliarBook();
                        mnuAuxiliarBook.Tittle = TitleControl;
                        mnuAuxiliarBook.tagID = intTotalTags;
                        mnuAuxiliarBook.Desechar += new frmAuxiliarBook.DesecharEventHandler(desecharIcono);
                        mnuAuxiliarBook.Dock = WF.DockStyle.Fill; host.Child = mnuAuxiliarBook;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;
                        // 
                        OptionShow = true;
                        break;
                    case "mnuGreaterBook":
                        frmGreaterBook mnuGreaterBook = new frmGreaterBook();
                        mnuGreaterBook.Tittle = TitleControl;
                        mnuGreaterBook.tagID = intTotalTags;
                        mnuGreaterBook.Desechar += new frmGreaterBook.DesecharEventHandler(desecharIcono);
                        mnuGreaterBook.Dock = WF.DockStyle.Fill; host.Child = mnuGreaterBook;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuBalanceAndPyG":
                        frmPyG mnuBalanceAndPyG = new frmPyG();
                        mnuBalanceAndPyG.Tittle = TitleControl;
                        mnuBalanceAndPyG.tagID = intTotalTags;
                        mnuBalanceAndPyG.Desechar += new frmPyG.DesecharEventHandler(desecharIcono);
                        mnuBalanceAndPyG.Dock = WF.DockStyle.Fill; host.Child = mnuBalanceAndPyG;
                        mnuBalanceAndPyG.IsBunit = false;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;

                    case "mnuNumOfi":
                        frmNumera mnuNumOfi = new frmNumera();
                        mnuNumOfi.Tittle = TitleControl;
                        mnuNumOfi.tagID = intTotalTags;
                        mnuNumOfi.Desechar += new frmNumera.DesecharEventHandler(desecharIcono);
                        mnuNumOfi.Dock = WF.DockStyle.Fill; host.Child = mnuNumOfi;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuIvaRetencion":
                        frmListIvaRetencion mnuIvaRetencion = new frmListIvaRetencion();
                        mnuIvaRetencion.Tittle = TitleControl;
                        mnuIvaRetencion.tagID = intTotalTags;
                        mnuIvaRetencion.Desechar += new frmListIvaRetencion.DesecharEventHandler(desecharIcono);
                        mnuIvaRetencion.Dock = WF.DockStyle.Fill; host.Child = mnuIvaRetencion;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuRetencion":
                        frmRetention mnuRetencion = new frmRetention();
                        mnuRetencion.Tittle = TitleControl;
                        mnuRetencion.tagID = intTotalTags;
                        mnuRetencion.Desechar += new frmRetention.DesecharEventHandler(desecharIcono);
                        mnuRetencion.Dock = WF.DockStyle.Fill; host.Child = mnuRetencion;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuCenCosto":
                        frmCenCosto mnuCenCosto = new frmCenCosto();
                        mnuCenCosto.Tittle = TitleControl;
                        mnuCenCosto.tagID = intTotalTags;
                        mnuCenCosto.Desechar += new frmCenCosto.DesecharEventHandler(desecharIcono);
                        mnuCenCosto.Dock = WF.DockStyle.Fill; host.Child = mnuCenCosto;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuAlterno":
                        frmAlternatingBook mnuAlterno = new frmAlternatingBook();
                        mnuAlterno.Tittle = TitleControl;
                        mnuAlterno.tagID = intTotalTags;
                        mnuAlterno.Desechar += new frmAlternatingBook.DesecharEventHandler(desecharIcono);
                        mnuAlterno.Dock = WF.DockStyle.Fill; host.Child = mnuAlterno;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;


                    case "mnuReportsDocuments":
                        frmDocumentReport mnuReportsDocuments = new frmDocumentReport();
                        mnuReportsDocuments.Tittle = TitleControl;
                        mnuReportsDocuments.tagID = intTotalTags;
                        mnuReportsDocuments.Desechar += new frmDocumentReport.DesecharEventHandler(desecharIcono);
                        mnuReportsDocuments.Dock = WF.DockStyle.Fill; host.Child = mnuReportsDocuments;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuPYGByCostCenter":

                        frmPyG mnuBalanceAndPyG1 = new frmPyG();
                        mnuBalanceAndPyG1.Tittle = TitleControl;
                        mnuBalanceAndPyG1.tagID = intTotalTags;
                        mnuBalanceAndPyG1.Desechar += new frmPyG.DesecharEventHandler(desecharIcono);
                        mnuBalanceAndPyG1.Dock = WF.DockStyle.Fill; host.Child = mnuBalanceAndPyG1;
                        mnuBalanceAndPyG1.IsBunit = true;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;

                    //frmPYGByCenCost mnuPYGByCostCenter = new frmPYGByCenCost();
                    //mnuPYGByCostCenter.Tittle = TitleControl;
                    //mnuPYGByCostCenter.tagID = intTotalTags;
                    //mnuPYGByCostCenter.Desechar += new frmPYGByCenCost.DesecharEventHandler(desecharIcono);
                    //mnuPYGByCostCenter.Dock = WF.DockStyle.Fill; host.Child = mnuPYGByCostCenter;
                    //HeaderStk.ToolTip = TitleControl; 
                    //tb.Header = HeaderStk;
                    //tb.Tag = intTotalTags + 1;
                    //tb.Content = host;
                    //tabControl1.Items.Add(tb);
                    //tabControl1.SelectedIndex = tabControl1.Items.Count - 1;
                    //OptionShow = true;
                    //break;

                    case "mnuComparaPyG":
                        frmPyGComparativo mnuComparaPyG = new frmPyGComparativo();
                        mnuComparaPyG.Tittle = TitleControl;
                        mnuComparaPyG.tagID = intTotalTags;
                        mnuComparaPyG.Desechar += new frmPyGComparativo.DesecharEventHandler(desecharIcono);
                        mnuComparaPyG.Dock = WF.DockStyle.Fill; host.Child = mnuComparaPyG;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuCountableBudgetReport":
                        frmCountableBudgetR mnuCountableBudgetReport = new frmCountableBudgetR();
                        mnuCountableBudgetReport.Tittle = TitleControl;
                        mnuCountableBudgetReport.tagID = intTotalTags;
                        mnuCountableBudgetReport.Desechar += new frmCountableBudgetR.DesecharEventHandler(desecharIcono);
                        mnuCountableBudgetReport.Dock = WF.DockStyle.Fill; host.Child = mnuCountableBudgetReport;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "MnArchivoTxtContable":
                        FrmFileTxtCountable MnArchivoTxtContable = new FrmFileTxtCountable();
                        MnArchivoTxtContable.Tittle = TitleControl;
                        MnArchivoTxtContable.tagID = intTotalTags;
                        MnArchivoTxtContable.Desechar += new FrmFileTxtCountable.DesecharEventHandler(desecharIcono);
                        MnArchivoTxtContable.Dock = WF.DockStyle.Fill; host.Child = MnArchivoTxtContable;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    #endregion
                    #region  Informes-Cartera
                    case "mnuCustomerAnalis":
                        frmInformationOfPortfolio mnuCustomerAnalis = new frmInformationOfPortfolio();
                        mnuCustomerAnalis.Tittle = TitleControl;
                        mnuCustomerAnalis.tagID = intTotalTags;
                        mnuCustomerAnalis.Tipo = 0;
                        mnuCustomerAnalis.Desechar += new frmInformationOfPortfolio.DesecharEventHandler(desecharIcono);
                        mnuCustomerAnalis.Dock = WF.DockStyle.Fill; host.Child = mnuCustomerAnalis;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuSupplierAnalis":
                        frmInformationOfPortfolio mnuSupplierAnalis = new frmInformationOfPortfolio();
                        mnuSupplierAnalis.Tittle = TitleControl;
                        mnuSupplierAnalis.tagID = intTotalTags;
                        mnuSupplierAnalis.Tipo = 1;
                        mnuSupplierAnalis.Desechar += new frmInformationOfPortfolio.DesecharEventHandler(desecharIcono);
                        mnuSupplierAnalis.Dock = WF.DockStyle.Fill; host.Child = mnuSupplierAnalis;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuCustomerbyCCenter":
                        FrmRptCarteraByCentroCosto mnuCustomerbyCCenter = new FrmRptCarteraByCentroCosto();
                        mnuCustomerbyCCenter.Tittle = TitleControl;
                        mnuCustomerbyCCenter.tagID = intTotalTags;
                        mnuCustomerbyCCenter.Tipo = 1;
                        mnuCustomerbyCCenter.Desechar += new FrmRptCarteraByCentroCosto.DesecharEventHandler(desecharIcono);
                        mnuCustomerbyCCenter.Dock = WF.DockStyle.Fill; host.Child = mnuCustomerbyCCenter;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuCarVenMes":
                        frmInformationOfPortfolioMonth mnuCarVenMes = new frmInformationOfPortfolioMonth();
                        mnuCarVenMes.Tittle = TitleControl;
                        mnuCarVenMes.tagID = intTotalTags;
                        mnuCarVenMes.Tipo = 1;
                        mnuCarVenMes.Desechar += new frmInformationOfPortfolioMonth.DesecharEventHandler(desecharIcono);
                        mnuCarVenMes.Dock = WF.DockStyle.Fill; host.Child = mnuCarVenMes;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuEstadodecta":
                        frmEstadodeCuenta mnuEstadodecta = new frmEstadodeCuenta();
                        mnuEstadodecta.Tittle = TitleControl;
                        mnuEstadodecta.tagID = intTotalTags;
                        mnuEstadodecta.Desechar += new frmEstadodeCuenta.DesecharEventHandler(desecharIcono);
                        mnuEstadodecta.Dock = WF.DockStyle.Fill; host.Child = mnuEstadodecta;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuCartofiel":
                        FrmRptAnalisisOfPortfolio mnuCartofiel = new FrmRptAnalisisOfPortfolio();
                        mnuCartofiel.Tittle = TitleControl;
                        mnuCartofiel.tagID = intTotalTags;
                        mnuCartofiel.Desechar += new FrmRptAnalisisOfPortfolio.DesecharEventHandler(desecharIcono);
                        mnuCartofiel.Dock = WF.DockStyle.Fill; host.Child = mnuCartofiel;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuExtractMovement":
                        frmExtractAndMovements mnuExtractMovement = new frmExtractAndMovements();
                        mnuExtractMovement.Tittle = TitleControl;
                        mnuExtractMovement.tagID = intTotalTags;
                        mnuExtractMovement.Desechar += new frmExtractAndMovements.DesecharEventHandler(desecharIcono);
                        mnuExtractMovement.Dock = WF.DockStyle.Fill; host.Child = mnuExtractMovement;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "MnuRptRotacionCartera":
                        FrmRotacionCartera MnuRptRotacionCartera = new FrmRotacionCartera();
                        MnuRptRotacionCartera.Tittle = TitleControl;
                        MnuRptRotacionCartera.tagID = intTotalTags;
                        MnuRptRotacionCartera.Desechar += new FrmRotacionCartera.DesecharEventHandler(desecharIcono);
                        MnuRptRotacionCartera.Dock = WF.DockStyle.Fill; host.Child = MnuRptRotacionCartera;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "MnuAcountState":
                        frmEstadodeCuentaFull MnuAcountState = new frmEstadodeCuentaFull();
                        MnuAcountState.Tittle = TitleControl;
                        MnuAcountState.tagID = intTotalTags;
                        MnuAcountState.Desechar += new frmEstadodeCuentaFull.DesecharEventHandler(desecharIcono);
                        MnuAcountState.Dock = WF.DockStyle.Fill; host.Child = MnuAcountState;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuAccountMovement":
                        frmAccountMovement mnuAccountMovement = new frmAccountMovement();
                        mnuAccountMovement.Tittle = TitleControl;
                        mnuAccountMovement.tagID = intTotalTags;
                        mnuAccountMovement.Desechar += new frmAccountMovement.DesecharEventHandler(desecharIcono);
                        mnuAccountMovement.Dock = WF.DockStyle.Fill; host.Child = mnuAccountMovement;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    #endregion
                    #region  Informes-Tesoreria
                    case "mnuBanks":
                        frmBanksBook mnuBanks = new frmBanksBook();
                        mnuBanks.Tittle = TitleControl;
                        mnuBanks.tagID = intTotalTags;
                        mnuBanks.Desechar += new frmBanksBook.DesecharEventHandler(desecharIcono);
                        mnuBanks.Dock = WF.DockStyle.Fill; host.Child = mnuBanks;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuCashMovement":
                        frmPlanillaCaja mnuCashMovement = new frmPlanillaCaja();
                        mnuCashMovement.Tittle = TitleControl;
                        mnuCashMovement.tagID = intTotalTags;
                        mnuCashMovement.Desechar += new frmPlanillaCaja.DesecharEventHandler(desecharIcono);
                        mnuCashMovement.Dock = WF.DockStyle.Fill; host.Child = mnuCashMovement;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuRT":
                        frmRT mnuRT = new frmRT();
                        mnuRT.Tittle = TitleControl;
                        mnuRT.tagID = intTotalTags;
                        mnuRT.Desechar += new frmRT.DesecharEventHandler(desecharIcono);
                        mnuRT.Dock = WF.DockStyle.Fill; host.Child = mnuRT;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuBanksBalance":
                        frmBanksBalance mnuBanksBalance = new frmBanksBalance();
                        mnuBanksBalance.Tittle = TitleControl;
                        mnuBanksBalance.tagID = intTotalTags;
                        mnuBanksBalance.Desechar += new frmBanksBalance.DesecharEventHandler(desecharIcono);
                        mnuBanksBalance.Dock = WF.DockStyle.Fill; host.Child = mnuBanksBalance;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuAuxiliarBankingBook":
                        frmAuxiliarBanksBook mnuAuxiliarBankingBook = new frmAuxiliarBanksBook();
                        mnuAuxiliarBankingBook.Tittle = TitleControl;
                        mnuAuxiliarBankingBook.tagID = intTotalTags;
                        mnuAuxiliarBankingBook.Desechar += new frmAuxiliarBanksBook.DesecharEventHandler(desecharIcono);
                        mnuAuxiliarBankingBook.Dock = WF.DockStyle.Fill; host.Child = mnuAuxiliarBankingBook;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuReportDepositNumberCustomer":
                        frmNumberDeposit mnuReportDepositNumberCustomer = new frmNumberDeposit();
                        mnuReportDepositNumberCustomer.Tittle = TitleControl;
                        mnuReportDepositNumberCustomer.tagID = intTotalTags;
                        mnuReportDepositNumberCustomer.ThirdPartyID = 1;
                        mnuReportDepositNumberCustomer.Desechar += new frmNumberDeposit.DesecharEventHandler(desecharIcono);
                        mnuReportDepositNumberCustomer.Dock = WF.DockStyle.Fill; host.Child = mnuReportDepositNumberCustomer;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuDepositMovementCustomer":
                        frmDepositThirdParty mnuDepositMovementCustomer = new frmDepositThirdParty();
                        mnuDepositMovementCustomer.Tittle = TitleControl;
                        mnuDepositMovementCustomer.tagID = intTotalTags;
                        mnuDepositMovementCustomer.ThirdPartyID = 1;
                        mnuDepositMovementCustomer.Desechar += new frmDepositThirdParty.DesecharEventHandler(desecharIcono);
                        mnuDepositMovementCustomer.Dock = WF.DockStyle.Fill; host.Child = mnuDepositMovementCustomer;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuDepositNumberSupplier":
                        Treasury_IO.Treasury_IO.frmNumberDeposit mnuDepositNumberSupplier = new Treasury_IO.Treasury_IO.frmNumberDeposit();
                        mnuDepositNumberSupplier.Tittle = TitleControl;
                        mnuDepositNumberSupplier.tagID = intTotalTags;
                        mnuDepositNumberSupplier.ThirdPartyID = 2;
                        mnuDepositNumberSupplier.Desechar += new Treasury_IO.Treasury_IO.frmNumberDeposit.DesecharEventHandler(desecharIcono);
                        mnuDepositNumberSupplier.Dock = WF.DockStyle.Fill; host.Child = mnuDepositNumberSupplier;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuDepositMovementSupplier":
                        frmDepositThirdParty mnuDepositMovementSupplier = new frmDepositThirdParty();
                        mnuDepositMovementSupplier.Tittle = TitleControl;
                        mnuDepositMovementSupplier.tagID = intTotalTags;
                        mnuDepositMovementSupplier.ThirdPartyID = 2;
                        mnuDepositMovementSupplier.Desechar += new frmDepositThirdParty.DesecharEventHandler(desecharIcono);
                        mnuDepositMovementSupplier.Dock = WF.DockStyle.Fill; host.Child = mnuDepositMovementSupplier;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    #endregion
                    #region  Informes-Tiquetes
                    case "mnuControlOfTicketDeliveries":
                        frmControlOfTicketDeliveries mnuControlOfTicketDeliveries = new frmControlOfTicketDeliveries();
                        mnuControlOfTicketDeliveries.Tittle = TitleControl;
                        mnuControlOfTicketDeliveries.tagID = intTotalTags;
                        mnuControlOfTicketDeliveries.Desechar += new frmControlOfTicketDeliveries.DesecharEventHandler(desecharIcono);
                        mnuControlOfTicketDeliveries.Dock = WF.DockStyle.Fill; host.Child = mnuControlOfTicketDeliveries;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuAnnulledTickets":
                        frmAnnulledTickets mnuAnnulledTickets = new frmAnnulledTickets();
                        mnuAnnulledTickets.Tittle = TitleControl;
                        mnuAnnulledTickets.tagID = intTotalTags;
                        mnuAnnulledTickets.Desechar += new frmAnnulledTickets.DesecharEventHandler(desecharIcono);
                        mnuAnnulledTickets.Dock = WF.DockStyle.Fill; host.Child = mnuAnnulledTickets;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuNoSoldTicket":
                        frmNoSoldTicket mnuNoSoldTicket = new frmNoSoldTicket();
                        mnuNoSoldTicket.Tittle = TitleControl;
                        mnuNoSoldTicket.tagID = intTotalTags;
                        mnuNoSoldTicket.Desechar += new frmNoSoldTicket.DesecharEventHandler(desecharIcono);
                        mnuNoSoldTicket.Dock = WF.DockStyle.Fill; host.Child = mnuNoSoldTicket;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuSaldosTiquete":
                        frmSaldos mnuSaldosTiquete = new frmSaldos();
                        mnuSaldosTiquete.Tittle = TitleControl;
                        mnuSaldosTiquete.tagID = intTotalTags;
                        mnuSaldosTiquete.Desechar += new frmSaldos.DesecharEventHandler(desecharIcono);
                        mnuSaldosTiquete.Dock = WF.DockStyle.Fill; host.Child = mnuSaldosTiquete;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    #endregion
                    #region Informes-Listados
                    case "mnu_lista":
                        frmListReportAdmon mnu_lista = new frmListReportAdmon();
                        mnu_lista.Tittle = TitleControl;
                        mnu_lista.tagID = intTotalTags;
                        mnu_lista.Desechar += new frmListReportAdmon.DesecharEventHandler(desecharIcono);
                        mnu_lista.Dock = WF.DockStyle.Fill; host.Child = mnu_lista;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    #endregion
                    #region Informes-Informe de Pagos Cuentas por Pagar
                    case "mnuReportCXP":
                        frmReportCXP mnuReportCXP = new frmReportCXP();
                        mnuReportCXP.Tittle = TitleControl;
                        mnuReportCXP.tagID = intTotalTags;
                        mnuReportCXP.Desechar += new frmReportCXP.DesecharEventHandler(desecharIcono);
                        mnuReportCXP.Dock = WF.DockStyle.Fill; host.Child = mnuReportCXP;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    #endregion
                    #region  Informes-Interfaces
                    case "mnu_SalesInterface":
                        Univiajes mnu_SalesInterface = new Univiajes();
                        mnu_SalesInterface.Tittle = TitleControl;
                        mnu_SalesInterface.tagID = intTotalTags;
                        mnu_SalesInterface.Desechar += new Univiajes.DesecharEventHandler(desecharIcono);
                        mnu_SalesInterface.Dock = WF.DockStyle.Fill; host.Child = mnu_SalesInterface;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    #endregion
                    #region  Informes-Ventas
                    case "mnuGastoAer":
                        frmReasonCode mnuGastoAer = new frmReasonCode();
                        mnuGastoAer.Tittle = TitleControl;
                        mnuGastoAer.tagID = intTotalTags;
                        mnuGastoAer.Desechar += new frmReasonCode.DesecharEventHandler(desecharIcono);
                        mnuGastoAer.Dock = WF.DockStyle.Fill; host.Child = mnuGastoAer;
                        HeaderStk.ToolTip = TitleControl;

                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuRanking":
                        SalesByClient mnuRanking = new SalesByClient();
                        mnuRanking.Tittle = TitleControl;
                        mnuRanking.tagID = intTotalTags;
                        mnuRanking.Desechar += new SalesByClient.DesecharEventHandler(desecharIcono);
                        mnuRanking.Dock = WF.DockStyle.Fill; host.Child = mnuRanking;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuClientCenCost":
                        frmCustomerSalesByCCenter mnuClientCenCost = new frmCustomerSalesByCCenter();
                        mnuClientCenCost.Tittle = TitleControl;
                        mnuClientCenCost.tagID = intTotalTags;
                        mnuClientCenCost.Desechar += new frmCustomerSalesByCCenter.DesecharEventHandler(desecharIcono);
                        mnuClientCenCost.Dock = WF.DockStyle.Fill; host.Child = mnuClientCenCost;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuClientEmpleado":
                        frmCustomerSalesByEmpId mnuClientEmpleado = new frmCustomerSalesByEmpId();
                        mnuClientEmpleado.Tittle = TitleControl;
                        mnuClientEmpleado.tagID = intTotalTags;
                        mnuClientEmpleado.Desechar += new frmCustomerSalesByEmpId.DesecharEventHandler(desecharIcono);
                        mnuClientEmpleado.Dock = WF.DockStyle.Fill; host.Child = mnuClientEmpleado;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuClientProdProvee":
                        frmSalesbyclient mnuClientProdProvee = new frmSalesbyclient();
                        mnuClientProdProvee.Tittle = TitleControl;
                        mnuClientProdProvee.tagID = intTotalTags;
                        mnuClientProdProvee.Desechar += new frmSalesbyclient.DesecharEventHandler(desecharIcono);
                        mnuClientProdProvee.Dock = WF.DockStyle.Fill; host.Child = mnuClientProdProvee;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuVenGrupo":
                        frmCustomerSalesByGroup mnuVenGrupo = new frmCustomerSalesByGroup();
                        mnuVenGrupo.Tittle = TitleControl;
                        mnuVenGrupo.tagID = intTotalTags;
                        mnuVenGrupo.Desechar += new frmCustomerSalesByGroup.DesecharEventHandler(desecharIcono);
                        mnuVenGrupo.Dock = WF.DockStyle.Fill; host.Child = mnuVenGrupo;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuClienPax":
                        frmSalesPax mnuClienPax = new frmSalesPax();
                        mnuClienPax.Tittle = TitleControl;
                        mnuClienPax.tagID = intTotalTags;
                        mnuClienPax.Desechar += new frmSalesPax.DesecharEventHandler(desecharIcono);
                        mnuClienPax.Dock = WF.DockStyle.Fill; host.Child = mnuClienPax;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuFacClien":
                        frmCustomerBilling mnuFacClien = new frmCustomerBilling();
                        mnuFacClien.Tittle = TitleControl;
                        mnuFacClien.tagID = intTotalTags;
                        mnuFacClien.Desechar += new frmCustomerBilling.DesecharEventHandler(desecharIcono);
                        mnuFacClien.Dock = WF.DockStyle.Fill; host.Child = mnuFacClien;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuClientAerRuta":
                        frmStatisticsBySupplierCustomerItinerary mnuClientAerRuta = new frmStatisticsBySupplierCustomerItinerary();
                        mnuClientAerRuta.Tittle = TitleControl;
                        mnuClientAerRuta.tagID = intTotalTags;
                        mnuClientAerRuta.Desechar += new frmStatisticsBySupplierCustomerItinerary.DesecharEventHandler(desecharIcono);
                        mnuClientAerRuta.Dock = WF.DockStyle.Fill; host.Child = mnuClientAerRuta;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuCustomerSalesTicketsOTher":
                        frmCustomerTicketsAndOthers mnuCustomerSalesTicketsOTher = new frmCustomerTicketsAndOthers();
                        mnuCustomerSalesTicketsOTher.Tittle = TitleControl;
                        mnuCustomerSalesTicketsOTher.tagID = intTotalTags;
                        mnuCustomerSalesTicketsOTher.Desechar += new frmCustomerTicketsAndOthers.DesecharEventHandler(desecharIcono);
                        mnuCustomerSalesTicketsOTher.Dock = WF.DockStyle.Fill; host.Child = mnuCustomerSalesTicketsOTher;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuCustomerSalesSupplier":
                        frmCustomerSalesByAirline mnuCustomerSalesSupplier = new frmCustomerSalesByAirline();
                        mnuCustomerSalesSupplier.Tittle = TitleControl;
                        mnuCustomerSalesSupplier.tagID = intTotalTags;
                        mnuCustomerSalesSupplier.Desechar += new frmCustomerSalesByAirline.DesecharEventHandler(desecharIcono);
                        mnuCustomerSalesSupplier.Dock = WF.DockStyle.Fill; host.Child = mnuCustomerSalesSupplier;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuVenConve":
                        frmTourCodeReport mnuVenConve = new frmTourCodeReport();
                        mnuVenConve.Tittle = TitleControl;
                        mnuVenConve.tagID = intTotalTags;
                        mnuVenConve.Desechar += new frmTourCodeReport.DesecharEventHandler(desecharIcono);
                        mnuVenConve.Dock = WF.DockStyle.Fill; host.Child = mnuVenConve;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuVenProvVou":
                        frmSalesbyVoucher mnuVenProvVou = new frmSalesbyVoucher();
                        mnuVenProvVou.Tittle = TitleControl;
                        mnuVenProvVou.tagID = intTotalTags;
                        mnuVenProvVou.Desechar += new frmSalesbyVoucher.DesecharEventHandler(desecharIcono);
                        mnuVenProvVou.Dock = WF.DockStyle.Fill; host.Child = mnuVenProvVou;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuDesSuc":
                        frmDestiny mnuDesSuc = new frmDestiny();
                        mnuDesSuc.Tittle = TitleControl;
                        mnuDesSuc.tagID = intTotalTags;
                        mnuDesSuc.Desechar += new frmDestiny.DesecharEventHandler(desecharIcono);
                        mnuDesSuc.Dock = WF.DockStyle.Fill; host.Child = mnuDesSuc;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuSucTipVenta":
                        frmTypeSale mnuSucTipVenta = new frmTypeSale();
                        mnuSucTipVenta.Tittle = TitleControl;
                        mnuSucTipVenta.tagID = intTotalTags;
                        mnuSucTipVenta.Desechar += new frmTypeSale.DesecharEventHandler(desecharIcono);
                        mnuSucTipVenta.Dock = WF.DockStyle.Fill; host.Child = mnuSucTipVenta;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuVenAnuClase":
                        FrmStatisticBySupplier mnuVenAnuClase = new FrmStatisticBySupplier();
                        mnuVenAnuClase.Tittle = TitleControl;
                        mnuVenAnuClase.tagID = intTotalTags;
                        mnuVenAnuClase.Desechar += new FrmStatisticBySupplier.DesecharEventHandler(desecharIcono);
                        mnuVenAnuClase.Dock = WF.DockStyle.Fill; host.Child = mnuVenAnuClase;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuVenProSer":
                        FrmRptSalesSupplierVoucher mnuVenProSer = new FrmRptSalesSupplierVoucher();
                        mnuVenProSer.Tittle = TitleControl;
                        mnuVenProSer.tagID = intTotalTags;
                        mnuVenProSer.Desechar += new FrmRptSalesSupplierVoucher.DesecharEventHandler(desecharIcono);
                        mnuVenProSer.Dock = WF.DockStyle.Fill; host.Child = mnuVenProSer;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuVenAerRuta":
                        FrmStatisticBySupplierRuta mnuVenAerRuta = new FrmStatisticBySupplierRuta();
                        mnuVenAerRuta.Tittle = TitleControl;
                        mnuVenAerRuta.tagID = intTotalTags;
                        mnuVenAerRuta.Desechar += new FrmStatisticBySupplierRuta.DesecharEventHandler(desecharIcono);
                        mnuVenAerRuta.Dock = WF.DockStyle.Fill; host.Child = mnuVenAerRuta;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuPartAer":
                        frmParticipacionAerolinea mnuPartAer = new frmParticipacionAerolinea();
                        mnuPartAer.Tittle = TitleControl;
                        mnuPartAer.tagID = intTotalTags;
                        mnuPartAer.Desechar += new frmParticipacionAerolinea.DesecharEventHandler(desecharIcono);
                        mnuPartAer.Dock = WF.DockStyle.Fill; host.Child = mnuPartAer;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuDisAerRuta":
                        frmParticipationAirLinePath mnuDisAerRuta = new frmParticipationAirLinePath();
                        mnuDisAerRuta.Tittle = TitleControl;
                        mnuDisAerRuta.tagID = intTotalTags;
                        mnuDisAerRuta.Desechar += new frmParticipationAirLinePath.DesecharEventHandler(desecharIcono);
                        mnuDisAerRuta.Dock = WF.DockStyle.Fill; host.Child = mnuDisAerRuta;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuCompSuc":
                        frmBranchOffices mnuCompSuc = new frmBranchOffices();
                        mnuCompSuc.Tittle = TitleControl;
                        mnuCompSuc.tagID = intTotalTags;
                        mnuCompSuc.Desechar += new frmBranchOffices.DesecharEventHandler(desecharIcono);
                        mnuCompSuc.Dock = WF.DockStyle.Fill; host.Child = mnuCompSuc;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuDisDesAer":
                        frmParticipationAirlineDestiny mnuDisDesAer = new frmParticipationAirlineDestiny();
                        mnuDisDesAer.Tittle = TitleControl;
                        mnuDisDesAer.tagID = intTotalTags;
                        mnuDisDesAer.Desechar += new frmParticipationAirlineDestiny.DesecharEventHandler(desecharIcono);
                        mnuDisDesAer.Dock = WF.DockStyle.Fill; host.Child = mnuDisDesAer;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuMenVenProd":
                        frmMonthSalesByProduct mnuMenVenProd = new frmMonthSalesByProduct();
                        mnuMenVenProd.Tittle = TitleControl;
                        mnuMenVenProd.tagID = intTotalTags;
                        mnuMenVenProd.Desechar += new frmMonthSalesByProduct.DesecharEventHandler(desecharIcono);
                        mnuMenVenProd.Dock = WF.DockStyle.Fill; host.Child = mnuMenVenProd;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuVenAnuAer":
                        frmSalesBySupplierYear mnuVenAnuAer = new frmSalesBySupplierYear();
                        mnuVenAnuAer.Tittle = TitleControl;
                        mnuVenAnuAer.tagID = intTotalTags;
                        mnuVenAnuAer.Desechar += new frmSalesBySupplierYear.DesecharEventHandler(desecharIcono);
                        mnuVenAnuAer.Dock = WF.DockStyle.Fill; host.Child = mnuVenAnuAer;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuResumenVentasAerolinea":
                        frmSalesSummaryByAirline mnuResumenVentasAerolinea = new frmSalesSummaryByAirline();
                        mnuResumenVentasAerolinea.Tittle = TitleControl;
                        mnuResumenVentasAerolinea.tagID = intTotalTags;
                        mnuResumenVentasAerolinea.Desechar += new frmSalesSummaryByAirline.DesecharEventHandler(desecharIcono);
                        mnuResumenVentasAerolinea.Dock = WF.DockStyle.Fill; host.Child = mnuResumenVentasAerolinea;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuEstadisticoVentasExcel":
                        frmSalesExcel mnuEstadisticoVentasExcel = new frmSalesExcel();
                        mnuEstadisticoVentasExcel.Tittle = TitleControl;
                        mnuEstadisticoVentasExcel.tagID = intTotalTags;
                        mnuEstadisticoVentasExcel.Desechar += new frmSalesExcel.DesecharEventHandler(desecharIcono);
                        mnuEstadisticoVentasExcel.Dock = WF.DockStyle.Fill; host.Child = mnuEstadisticoVentasExcel;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuEstadisticoVentasCliAnual":
                        frmStatisticSalesByClientAnnual mnuEstadisticoVentasCliAnual = new frmStatisticSalesByClientAnnual();
                        mnuEstadisticoVentasCliAnual.Tittle = TitleControl;
                        mnuEstadisticoVentasCliAnual.tagID = intTotalTags;
                        mnuEstadisticoVentasCliAnual.Desechar += new frmStatisticSalesByClientAnnual.DesecharEventHandler(desecharIcono);
                        mnuEstadisticoVentasCliAnual.Dock = WF.DockStyle.Fill; host.Child = mnuEstadisticoVentasCliAnual;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuCompInfDia":
                        frmTransactionDailyReport mnuCompInfDia = new frmTransactionDailyReport();
                        mnuCompInfDia.Tittle = TitleControl;
                        mnuCompInfDia.tagID = intTotalTags;
                        mnuCompInfDia.Desechar += new frmTransactionDailyReport.DesecharEventHandler(desecharIcono);
                        mnuCompInfDia.Dock = WF.DockStyle.Fill; host.Child = mnuCompInfDia;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuFacSinRec":
                        frmrptSalesWithoutreceipt mnuFacSinRec = new frmrptSalesWithoutreceipt();
                        mnuFacSinRec.Tittle = TitleControl;
                        mnuFacSinRec.tagID = intTotalTags;
                        mnuFacSinRec.Desechar += new frmrptSalesWithoutreceipt.DesecharEventHandler(desecharIcono);
                        mnuFacSinRec.Dock = WF.DockStyle.Fill; host.Child = mnuFacSinRec;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuDiaOperacion":
                        frmDiaryOperation mnuDiaOperacion = new frmDiaryOperation();
                        mnuDiaOperacion.Tittle = TitleControl;
                        mnuDiaOperacion.tagID = intTotalTags;
                        mnuDiaOperacion.Desechar += new frmDiaryOperation.DesecharEventHandler(desecharIcono);
                        mnuDiaOperacion.Dock = WF.DockStyle.Fill; host.Child = mnuDiaOperacion;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuExpeEspe":
                        frmFileReport mnuExpeEspe = new frmFileReport();
                        mnuExpeEspe.Tittle = TitleControl;
                        mnuExpeEspe.tagID = intTotalTags;
                        mnuExpeEspe.Desechar += new frmFileReport.DesecharEventHandler(desecharIcono);
                        mnuExpeEspe.Dock = WF.DockStyle.Fill; host.Child = mnuExpeEspe;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuDebiCredi":
                        frmReportNdNc mnuDebiCredi = new frmReportNdNc();
                        mnuDebiCredi.Tittle = TitleControl;
                        mnuDebiCredi.tagID = intTotalTags;
                        mnuDebiCredi.Desechar += new frmReportNdNc.DesecharEventHandler(desecharIcono);
                        mnuDebiCredi.Dock = WF.DockStyle.Fill; host.Child = mnuDebiCredi;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuInfFactu":
                        frmSalesOfcCavat mnuInfFactu = new frmSalesOfcCavat();
                        mnuInfFactu.Tittle = TitleControl;
                        mnuInfFactu.tagID = intTotalTags;
                        mnuInfFactu.Desechar += new frmSalesOfcCavat.DesecharEventHandler(desecharIcono);
                        mnuInfFactu.Dock = WF.DockStyle.Fill; host.Child = mnuInfFactu;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuSopPago":
                        frmRptPaymentsSupport mnuSopPago = new frmRptPaymentsSupport();
                        mnuSopPago.Tittle = TitleControl;
                        mnuSopPago.tagID = intTotalTags;
                        mnuSopPago.Desechar += new frmRptPaymentsSupport.DesecharEventHandler(desecharIcono);
                        mnuSopPago.Dock = WF.DockStyle.Fill; host.Child = mnuSopPago;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuFacSucur":
                        frmSalesResume mnuFacSucur = new frmSalesResume();
                        mnuFacSucur.Tittle = TitleControl;
                        mnuFacSucur.tagID = intTotalTags;
                        mnuFacSucur.Desechar += new frmSalesResume.DesecharEventHandler(desecharIcono);
                        mnuFacSucur.Dock = WF.DockStyle.Fill; host.Child = mnuFacSucur;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuFacProveee":
                        frmSalesbySupplier mnuFacProveee = new frmSalesbySupplier();
                        mnuFacProveee.Tittle = TitleControl;
                        mnuFacProveee.tagID = intTotalTags;
                        mnuFacProveee.Desechar += new frmSalesbySupplier.DesecharEventHandler(desecharIcono);
                        mnuFacProveee.Dock = WF.DockStyle.Fill; host.Child = mnuFacProveee;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuFacOtroProd":
                        frmSalesByOtherProducts mnuFacOtroProd = new frmSalesByOtherProducts();
                        mnuFacOtroProd.Tittle = TitleControl;
                        mnuFacOtroProd.tagID = intTotalTags;
                        mnuFacOtroProd.Desechar += new frmSalesByOtherProducts.DesecharEventHandler(desecharIcono);
                        mnuFacOtroProd.Dock = WF.DockStyle.Fill; host.Child = mnuFacOtroProd;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuFacSucTipProd":
                        frmResumSales mnuFacSucTipProd = new frmResumSales();
                        mnuFacSucTipProd.Tittle = TitleControl;
                        mnuFacSucTipProd.tagID = intTotalTags;
                        mnuFacSucTipProd.Desechar += new frmResumSales.DesecharEventHandler(desecharIcono);
                        mnuFacSucTipProd.Dock = WF.DockStyle.Fill; host.Child = mnuFacSucTipProd;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuSucFacSub":
                        frmResumSalesBySubProductType mnuSucFacSub = new frmResumSalesBySubProductType();
                        mnuSucFacSub.Tittle = TitleControl;
                        mnuSucFacSub.tagID = intTotalTags;
                        mnuSucFacSub.Desechar += new frmResumSalesBySubProductType.DesecharEventHandler(desecharIcono);
                        mnuSucFacSub.Dock = WF.DockStyle.Fill; host.Child = mnuSucFacSub;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuRemRem":
                        frmRemissionByClient mnuRemRem = new frmRemissionByClient();
                        mnuRemRem.Tittle = TitleControl;
                        mnuRemRem.tagID = intTotalTags;
                        mnuRemRem.Desechar += new frmRemissionByClient.DesecharEventHandler(desecharIcono);
                        mnuRemRem.Dock = WF.DockStyle.Fill; host.Child = mnuRemRem;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuFacProvProdU":
                        frmSalesbySupplierByProduct mnuFacProvProdU = new frmSalesbySupplierByProduct();
                        mnuFacProvProdU.Tittle = TitleControl;
                        mnuFacProvProdU.tagID = intTotalTags;
                        mnuFacProvProdU.Desechar += new frmSalesbySupplierByProduct.DesecharEventHandler(desecharIcono);
                        mnuFacProvProdU.Dock = WF.DockStyle.Fill; host.Child = mnuFacProvProdU;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuVenDetalle":
                        frmVentaDetallada mnuVenDetalle = new frmVentaDetallada();
                        mnuVenDetalle.Tittle = TitleControl;
                        mnuVenDetalle.tagID = intTotalTags;
                        mnuVenDetalle.Desechar += new frmVentaDetallada.DesecharEventHandler(desecharIcono);
                        mnuVenDetalle.Dock = WF.DockStyle.Fill; host.Child = mnuVenDetalle;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuCliInacti":
                        frmInactiveCustomer mnuCliInacti = new frmInactiveCustomer();
                        mnuCliInacti.Tittle = TitleControl;
                        mnuCliInacti.tagID = intTotalTags;
                        mnuCliInacti.Desechar += new frmInactiveCustomer.DesecharEventHandler(desecharIcono);
                        mnuCliInacti.Dock = WF.DockStyle.Fill; host.Child = mnuCliInacti;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuTA":
                        frmTA mnuTA = new frmTA();
                        mnuTA.Tittle = TitleControl;
                        mnuTA.tagID = intTotalTags;
                        mnuTA.Desechar += new frmTA.DesecharEventHandler(desecharIcono);
                        mnuTA.Dock = WF.DockStyle.Fill; host.Child = mnuTA;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuControlDiario":
                        frmControlDiario mnuControlDiario = new frmControlDiario();
                        mnuControlDiario.Tittle = TitleControl;
                        mnuControlDiario.tagID = intTotalTags;
                        mnuControlDiario.Desechar += new frmControlDiario.DesecharEventHandler(desecharIcono);
                        mnuControlDiario.Dock = WF.DockStyle.Fill; host.Child = mnuControlDiario;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuRemuneraCombustible":
                        frmRemuneraCombustible mnuRemuneraCombustible = new frmRemuneraCombustible();
                        mnuRemuneraCombustible.Tittle = TitleControl;
                        mnuRemuneraCombustible.tagID = intTotalTags;
                        mnuRemuneraCombustible.Desechar += new frmRemuneraCombustible.DesecharEventHandler(desecharIcono);
                        mnuRemuneraCombustible.Dock = WF.DockStyle.Fill; host.Child = mnuRemuneraCombustible;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "MnuNotasAboCar":
                        FrmRptNotesOfRepor MnuNotasAboCar = new FrmRptNotesOfRepor();
                        MnuNotasAboCar.Tittle = TitleControl;
                        MnuNotasAboCar.tagID = intTotalTags;
                        MnuNotasAboCar.Desechar += new FrmRptNotesOfRepor.DesecharEventHandler(desecharIcono);
                        MnuNotasAboCar.Dock = WF.DockStyle.Fill; host.Child = MnuNotasAboCar;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuPlanespeTieneE":
                        frmDeskubra mnuPlanespeTieneE = new frmDeskubra();
                        mnuPlanespeTieneE.Tittle = TitleControl;
                        mnuPlanespeTieneE.tagID = intTotalTags;
                        mnuPlanespeTieneE.Desechar += new frmDeskubra.DesecharEventHandler(desecharIcono);
                        mnuPlanespeTieneE.Dock = WF.DockStyle.Fill; host.Child = mnuPlanespeTieneE;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuBSPRep":
                        frmBSP mnuBSPRep = new frmBSP();
                        mnuBSPRep.Tittle = TitleControl;
                        mnuBSPRep.tagID = intTotalTags;
                        mnuBSPRep.Desechar += new frmBSP.DesecharEventHandler(desecharIcono);
                        mnuBSPRep.Dock = WF.DockStyle.Fill; host.Child = mnuBSPRep;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuEstCuentAgg":
                        frmStateBSP mnuEstCuentAgg = new frmStateBSP();
                        mnuEstCuentAgg.Tittle = TitleControl;
                        mnuEstCuentAgg.tagID = intTotalTags;
                        mnuEstCuentAgg.Desechar += new frmStateBSP.DesecharEventHandler(desecharIcono);
                        mnuEstCuentAgg.Dock = WF.DockStyle.Fill; host.Child = mnuEstCuentAgg;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuNacrepAer":
                        frmAerialReportN mnuNacrepAer = new frmAerialReportN();
                        mnuNacrepAer.Tittle = TitleControl;
                        mnuNacrepAer.tagID = intTotalTags;
                        mnuNacrepAer.Desechar += new frmAerialReportN.DesecharEventHandler(desecharIcono);
                        mnuNacrepAer.Dock = WF.DockStyle.Fill; host.Child = mnuNacrepAer;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuInterAerRep":
                        frmAerialReportI mnuInterAerRep = new frmAerialReportI();
                        mnuInterAerRep.Tittle = TitleControl;
                        mnuInterAerRep.tagID = intTotalTags;
                        mnuInterAerRep.Desechar += new frmAerialReportI.DesecharEventHandler(desecharIcono);
                        mnuInterAerRep.Dock = WF.DockStyle.Fill; host.Child = mnuInterAerRep;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuNoVenRep":
                        frmNoVenta mnuNoVenRep = new frmNoVenta();
                        mnuNoVenRep.Tittle = TitleControl;
                        mnuNoVenRep.tagID = intTotalTags;
                        mnuNoVenRep.Desechar += new frmNoVenta.DesecharEventHandler(desecharIcono);
                        mnuNoVenRep.Dock = WF.DockStyle.Fill; host.Child = mnuNoVenRep;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnucomAseVenn":
                        FrmRptCommison mnucomAseVenn = new FrmRptCommison();
                        mnucomAseVenn.Tittle = TitleControl;
                        mnucomAseVenn.tagID = intTotalTags;
                        mnucomAseVenn.Desechar += new FrmRptCommison.DesecharEventHandler(desecharIcono);
                        mnucomAseVenn.Dock = WF.DockStyle.Fill; host.Child = mnucomAseVenn;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuAseVenPresu":
                        frmSalesBudgetR mnuAseVenPresu = new frmSalesBudgetR();
                        mnuAseVenPresu.Tittle = TitleControl;
                        mnuAseVenPresu.tagID = intTotalTags;
                        mnuAseVenPresu.Desechar += new frmSalesBudgetR.DesecharEventHandler(desecharIcono);
                        mnuAseVenPresu.Dock = WF.DockStyle.Fill; host.Child = mnuAseVenPresu;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuVenAseVen":
                        frmComisionVenta mnuVenAseVen = new frmComisionVenta();
                        mnuVenAseVen.Tittle = TitleControl;
                        mnuVenAseVen.tagID = intTotalTags;
                        mnuVenAseVen.Desechar += new frmComisionVenta.DesecharEventHandler(desecharIcono);
                        mnuVenAseVen.Dock = WF.DockStyle.Fill; host.Child = mnuVenAseVen;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuAseVenProduc":
                        frmSalesbyEmployed mnuAseVenProduc = new frmSalesbyEmployed();
                        mnuAseVenProduc.Tittle = TitleControl;
                        mnuAseVenProduc.tagID = intTotalTags;
                        mnuAseVenProduc.Desechar += new frmSalesbyEmployed.DesecharEventHandler(desecharIcono);
                        mnuAseVenProduc.Dock = WF.DockStyle.Fill; host.Child = mnuAseVenProduc;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnucomissionOne":
                        FrmRptCommisonOne mnucomissionOne = new FrmRptCommisonOne();
                        mnucomissionOne.Tittle = TitleControl;
                        mnucomissionOne.tagID = intTotalTags;
                        mnucomissionOne.Desechar += new FrmRptCommisonOne.DesecharEventHandler(desecharIcono);
                        mnucomissionOne.Dock = WF.DockStyle.Fill; host.Child = mnucomissionOne;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnusalesbyemployeOne":
                        frmSalesbyEmployedOne mnusalesbyemployeOne = new frmSalesbyEmployedOne();
                        mnusalesbyemployeOne.Tittle = TitleControl;
                        mnusalesbyemployeOne.tagID = intTotalTags;
                        mnusalesbyemployeOne.Desechar += new frmSalesbyEmployedOne.DesecharEventHandler(desecharIcono);
                        mnusalesbyemployeOne.Dock = WF.DockStyle.Fill; host.Child = mnusalesbyemployeOne;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuVouImpr":
                        frmPrintVoucher mnuVouImpr = new frmPrintVoucher();
                        mnuVouImpr.Tittle = TitleControl;
                        mnuVouImpr.tagID = intTotalTags;
                        mnuVouImpr.ControlImp = true;
                        mnuVouImpr.impManual = true;
                        mnuVouImpr.Desechar += new frmPrintVoucher.DesecharEventHandler(desecharIcono);
                        mnuVouImpr.Dock = WF.DockStyle.Fill; host.Child = mnuVouImpr;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuReiFactu":
                        frmInvoice mnuReiFactu = new frmInvoice();
                        mnuReiFactu.Tittle = TitleControl;
                        mnuReiFactu.tagID = intTotalTags;
                        mnuReiFactu.PermitirEditar = false;
                        mnuReiFactu.ControlImp = true;
                        mnuReiFactu.impManual = true;
                        mnuReiFactu.Desechar += new frmInvoice.DesecharEventHandler(desecharIcono);
                        mnuReiFactu.Dock = WF.DockStyle.Fill; host.Child = mnuReiFactu;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuReiReci":
                        frmRC mnuReiReci = new frmRC();
                        mnuReiReci.Tittle = TitleControl;
                        mnuReiReci.tagID = intTotalTags;
                        mnuReiReci.ControlImp = true;
                        mnuReiReci.impManual = true;
                        mnuReiReci.Desechar += new frmRC.DesecharEventHandler(desecharIcono);
                        mnuReiReci.Dock = WF.DockStyle.Fill; host.Child = mnuReiReci;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuReimNota":
                        frmNotes mnuReimNota = new frmNotes();
                        mnuReimNota.Tittle = TitleControl;
                        mnuReimNota.tagID = intTotalTags;
                        mnuReimNota.ControlImp = true;
                        mnuReimNota.impManual = true;
                        mnuReimNota.Desechar += new frmNotes.DesecharEventHandler(desecharIcono);
                        mnuReimNota.Dock = WF.DockStyle.Fill; host.Child = mnuReimNota;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuReinNotaDeb":
                        OtherNotesD mnuReinNotaDeb = new OtherNotesD();
                        mnuReinNotaDeb.Tittle = TitleControl;
                        mnuReinNotaDeb.tagID = intTotalTags;
                        mnuReinNotaDeb.ControlImp = true;
                        mnuReinNotaDeb.impManual = true;
                        mnuReinNotaDeb.Desechar += new OtherNotesD.DesecharEventHandler(desecharIcono);
                        mnuReinNotaDeb.Dock = WF.DockStyle.Fill; host.Child = mnuReinNotaDeb;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    case "mnuPlanoVenta":
                        FrmRptSalesReport mnuPlanoVenta = new FrmRptSalesReport();
                        mnuPlanoVenta.Tittle = TitleControl;
                        mnuPlanoVenta.tagID = intTotalTags;
                        mnuPlanoVenta.Desechar += new FrmRptSalesReport.DesecharEventHandler(desecharIcono);
                        mnuPlanoVenta.Dock = WF.DockStyle.Fill; host.Child = mnuPlanoVenta;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    #endregion
                    case "mnuRptUsersRol":
                        frmUsersRoles mnuRptUsersRol = new frmUsersRoles();
                        mnuRptUsersRol.Tittle = TitleControl;
                        mnuRptUsersRol.tagID = intTotalTags;
                        mnuRptUsersRol.Desechar += new frmUsersRoles.DesecharEventHandler(desecharIcono);
                        mnuRptUsersRol.Dock = WF.DockStyle.Fill; host.Child = mnuRptUsersRol;
                        HeaderStk.ToolTip = TitleControl;
                        tb.Header = HeaderStk;
                        tb.Tag = intTotalTags + 1;
                        tb.Content = host;
                        tabControl1.Items.Add(tb);
                        tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                        OptionShow = true;
                        break;
                    #endregion
                    default:

                        break;
                }

                if (OptionShow)
                {

                    this.Flyouts.Items.Clear();
                    FlyoutCount = -1;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("error: " + ex.Message);
                throw ex;
            }
        }

        private void loadND()
        {
            OptionMenu_Click("mnuNotesDB", "Notas Débito");
        }

        private void desecharIcono(int intIndex)
        {
            TabItem selectedTab = tabControl1.SelectedItem as TabItem;
            tabControl1.DataContext = null;
            tabControl1.Items.Remove(selectedTab);
        }

        private void btnMenu_Click(object sender, RoutedEventArgs e)
        {
            //if (AppNameDS1)
            //{
            //    this.flyoutsControl.Visibility = System.Windows.Visibility.Visible;

            //    CreateMenu("Finance " + version.Version(), LoadMenu("Root"), "Finance " + version.Version());
            //}
            //else
            //{
            //    txbUserProfile.Text = "Sucursal: " + " framework 4.5 doesn't updated";
            //}

            //CreateMenu("Finance " + version.Version(), LoadMenu("Root"), "Finance " + version.Version());
            CreateMenu("Finance 4.2.1", LoadMenu("Root"), "Finance " + version.Version());

        }

        private void Image_MouseMove(object sender, MouseEventArgs e)
        {
        }

        private void imgInvoice_MouseLeave(object sender, MouseEventArgs e)
        {
        }

        private void LlamarRC()
        {
            int intTotalTags = tabControl1.Items.Count;
            try
            {
                bool OptionShow = false;
                Image img = new Image();
                BitmapImage bitImg = new BitmapImage();
                TabItem tb = new TabItem();
                StackPanel HeaderStk = new StackPanel();
                HeaderStk.Orientation = Orientation.Horizontal;
                bitImg.BeginInit();
                bitImg.UriSource = new Uri("../Images/money136.png", UriKind.Relative);
                bitImg.EndInit();
                img.Source = bitImg;
                img.Height = 32;
                img.Width = 32;
                HeaderStk.Children.Add(img);

                WindowsFormsHost host = new WindowsFormsHost();
                frmRC mnuIssueRC = new frmRC();
                mnuIssueRC.Tittle = "Recibo de Caja";
                mnuIssueRC.tagID = intTotalTags;
                mnuIssueRC.ControlImp = false;
                mnuIssueRC.impManual = false;
                mnuIssueRC.Desechar += new frmRC.DesecharEventHandler(desecharIcono);
                mnuIssueRC.Dock = WF.DockStyle.Fill; host.Child = mnuIssueRC;
                HeaderStk.ToolTip = "Recibo de Caja";
                tb.Header = HeaderStk;
                tb.Tag = intTotalTags + 1;
                tb.Content = host;
                tabControl1.Items.Add(tb);
                tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                OptionShow = true;


            }
            catch (Exception ex)
            {
            }
        }
        private void LLamarNota()
        {
            int intTotalTags = tabControl1.Items.Count;
            try
            {
                bool OptionShow = false;
                Image img = new Image();
                BitmapImage bitImg = new BitmapImage();
                TabItem tb = new TabItem();
                StackPanel HeaderStk = new StackPanel();
                HeaderStk.Orientation = Orientation.Horizontal;
                bitImg.BeginInit();
                bitImg.UriSource = new Uri("../Images/books108.png", UriKind.Relative);
                bitImg.EndInit();
                img.Source = bitImg;
                img.Height = 32;
                img.Width = 32;
                HeaderStk.Children.Add(img);

                WindowsFormsHost host = new WindowsFormsHost();
                frmNotes mnuNotesCR = new frmNotes();
                mnuNotesCR.Tittle = "Notas Crédito";
                mnuNotesCR.tagID = intTotalTags;
                mnuNotesCR.Desechar += new frmNotes.DesecharEventHandler(desecharIcono);
                mnuNotesCR.MostrarManual += new frmNotes.MostrarManualEventHandler(ControlU_MostrarManual);
                mnuNotesCR.Dock = WF.DockStyle.Fill; host.Child = mnuNotesCR;
                HeaderStk.ToolTip = "Notas Crédito";
                tb.Header = HeaderStk;
                tb.Tag = intTotalTags + 1;
                tb.Content = host;
                tabControl1.Items.Add(tb);
                tabControl1.SelectedIndex = tabControl1.Items.Count - 1;

                OptionShow = true;


            }
            catch (Exception ex)
            {
            }

        }
        private void LLamarFacturas()
        {
            int intTotalTags = tabControl1.Items.Count;
            try
            {
                bool OptionShow = false;
                Image img = new Image();
                BitmapImage bitImg = new BitmapImage();
                TabItem tb = new TabItem();
                StackPanel HeaderStk = new StackPanel();
                HeaderStk.Orientation = Orientation.Horizontal;
                bitImg.BeginInit();
                bitImg.UriSource = new Uri("../Images/books108.png", UriKind.Relative);
                bitImg.EndInit();
                img.Source = bitImg;
                img.Height = 32;
                img.Width = 32;
                HeaderStk.Children.Add(img);


                WindowsFormsHost host = new WindowsFormsHost();
                frmInvoiceUC Facturacion = new frmInvoiceUC();
                Facturacion.Tittle = "Facturación";
                Facturacion.tagID = intTotalTags;
                Facturacion.Desechar += new frmInvoiceUC.DesecharEventHandler(desecharIcono);
                Facturacion.MostrarManual += new frmInvoiceUC.MostrarManualEventHandler(ControlU_MostrarManual);
                Facturacion.Dock = WF.DockStyle.Fill; host.Child = Facturacion;
                HeaderStk.ToolTip = "Facturación";
                tb.Header = HeaderStk;
                tb.Tag = intTotalTags + 1;
                tb.Content = host;
                tabControl1.Items.Add(tb);
                tabControl1.SelectedIndex = tabControl1.Items.Count - 1;
                OptionShow = true;


            }
            catch (Exception ex)
            {
            }

        }

        private void LLamarMovimiento()
        {
            int intTotalTags = tabControl1.Items.Count;
            try
            {
                bool OptionShow = false;
                Image img = new Image();
                BitmapImage bitImg = new BitmapImage();
                TabItem tb = new TabItem();
                StackPanel HeaderStk = new StackPanel();
                HeaderStk.Orientation = Orientation.Horizontal;
                bitImg.BeginInit();
                bitImg.UriSource = new Uri("../Images/money439.png", UriKind.Relative);
                bitImg.EndInit();
                img.Source = bitImg;
                img.Height = 32;
                img.Width = 32;
                HeaderStk.Children.Add(img);

                WindowsFormsHost host = new WindowsFormsHost();
                frmMovement mnuMovement = new frmMovement();
                mnuMovement.Tittle = "Movimiento Contable";
                mnuMovement.tagID = intTotalTags;
                mnuMovement.Desechar += new frmMovement.DesecharEventHandler(desecharIcono);
                mnuMovement.Dock = WF.DockStyle.Fill; host.Child = mnuMovement;
                HeaderStk.ToolTip = "Movimiento Contable";
                tb.Header = HeaderStk;
                tb.Tag = intTotalTags + 1;
                tb.Content = host;
                tabControl1.Items.Add(tb);
                tabControl1.SelectedIndex = tabControl1.Items.Count - 1;
                OptionShow = true;
            }
            catch (Exception ex)
            {
            }
        }

        private void MetroWindow_KeyDown_1(object sender, KeyEventArgs e)
        {
            IntegraGlobalVars.Globals.Inactivity = IntegraGlobalVars.Globals.Inactivity + 1;
            if (e.Key == Key.M)
            {
                if ((Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control)
                {
                    LLamarMovimiento();
                }
            }

            if (e.Key == Key.R)
            {
                if ((Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control)
                {
                    LlamarRC();
                }
            }
            if (e.Key == Key.N)
            {
                if ((Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control)
                {
                    LLamarNota();
                }
            }

            if (e.Key == Key.F)
            {
                if ((Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control)
                {
                    LLamarFacturas();
                }
            }
            if (e.Key == Key.A)
            {
                if ((Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control)
                {
                    CreateMenu("Finance 4.2.1", LoadMenu("Root"), "Finance " + version.Version());
                }
            }










        }

        private void MetroWindow_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            //  base.OnClosing(e);

            // Si la bandera es false, significa que alguien tocó la "X"
            if (!_permitirCierreForzado)
            {
                MessageBox.Show("Por favor, utilice el botón de la aplicación para salir o cambiar de sucursal.",
                           "Acceso Denegado", MessageBoxButton.OK, MessageBoxImage.Warning);
                e.Cancel = true; // Esto detiene el cierre de la ventana
            }


           

        }

        private void LoadDocuments()
        {
            AccountingDocuments.AccountingDocuments objAccountingDocuments = new AccountingDocuments.AccountingDocuments();
            DataSet dsAccountingDocuments = new DataSet();

            try
            {
                objAccountingDocuments.UdlFileName = "BackOffice.udl";
                objAccountingDocuments.TravelAgencyBranchID = BackOffice.Backoffice.General.gintTravelAgencyBranchID;

                dsAccountingDocuments = objAccountingDocuments.ListDocuments();
                //mintRowCount = dsAccountingDocuments.Tables(0).Rows.Count - 1



            }
            catch (Exception ex)
            {

            }
            finally
            {
                objAccountingDocuments = null;
            }
        }

        private void btnCambiarSucursal_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show(
        "Antes de cambiar de sucursal verifique que todo haya quedado guardado, al ingresar nuevamente se perdera la infornación que no se haya guardado. ¿Desea Continuar?",
        "ATIG Finance",
        MessageBoxButton.YesNo,
        MessageBoxImage.Question
    );

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    // 1. Obtener la ruta en WPF (AppDomain es más confiable que Application.StartupPath)
                    string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                    string exePath = baseDir + "IntegraMenu.exe";
                    string argumentos = "Relogin";

                    // 2. Configurar el inicio del proceso
                    ProcessStartInfo startInfo = new ProcessStartInfo();
                    startInfo.FileName = exePath;
                    startInfo.Arguments = argumentos;
                    startInfo.UseShellExecute = true; // Recomendado en .NET 4.0 para apps externas

                    // 3. Lanzar el proceso
                    Process.Start(startInfo);

                    // 4. Cerrar la aplicación WPF de forma correcta
                    Application.Current.Shutdown();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al reiniciar: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }


            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
           

            MessageBoxResult result = MessageBox.Show(
        "Antes de cerrar verifique que todo haya quedado guardado. ¿Desea Continuar?",
        "ATIG Finance",
        MessageBoxButton.YesNo,
        MessageBoxImage.Question
    );

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    // --- PASO CLAVE ---
                    _permitirCierreForzado = true;

                    clsLog oAudit = new clsLog();
                    string mstrAppUDL = "BackOffice.udl";
                    oAudit.UdlFileName = mstrAppUDL;
                    oAudit.DocumentValue = UserName;
                    oAudit.TypeCode = "7";//
                    oAudit.User = UserName;
                    oAudit.Save();

                    // Ahora al llamar a Shutdown, el evento Closing verá que _permitirCierreForzado es true
                    Application.Current.Shutdown();
                }
                catch (Exception ex)
                {
                    _permitirCierreForzado = false; // Resetear si algo falla
                    MessageBox.Show("Error: " + ex.Message);
                }
            }




            // 4. Cerrar la aplicación WPF de forma correcta
            Application.Current.Shutdown();
        }
    }
}
