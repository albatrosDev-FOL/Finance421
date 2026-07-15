using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Reflection;
using System.Windows;
using BackOffice;
using System.Threading;
using System.Data.Odbc;
using System.Collections;
using System;
using System.IO;
using Integra_Base;
namespace IntegraMenu
{
    public class Initial
    {
        #region Properties
        private bool _IsInitOk;

        private bool _IsHandledEBOk;
        private string _UserName;
        private string _UserLogin;
        private string _IntAppName;
        private bool _AppNameDS1;
        private bool blnStatistics;
          


        private string mstrcadena = "";
        public event SalirEventHandler Salir;
        public delegate void SalirEventHandler();

        public string UserLogin
        {
            get { return _UserLogin; }
            set { _UserLogin = value; }
        }

        public bool Statistics
        {
            get { return blnStatistics; }
            set { blnStatistics = value; }
        }
        public string IntAppName
        {
            get { return _IntAppName; }
            set { _IntAppName = value; }
        }

        public string UserName
        {
            get { return _UserName; }
            set { _UserName = value; }
        }

        public bool IsInitOk
        {
            get { return _IsInitOk; }
            set { _IsInitOk = value; }
        }

        public bool IsHandledEBOk
        {
            get { return _IsHandledEBOk; }
            set { _IsHandledEBOk = value; }
        }

        public bool AppNameDS1 { get => _AppNameDS1; set => _AppNameDS1 = value; }


        #endregion

        #region Methodos



        public void Main()
        {         
            string strCadenaBOS;
            string strCadenaAut;
            string strCadenaBOSH;
            string strCadenaAutH;
            string strPathDlls;
            string strPathReports;
            string strPathReportsShorts;
            string strUser;
            string strPWD;
            string strDSN;
            try
            {

                Integra_Base.Integra_Base.Encriptar a = new Integra_Base.Integra_Base.Encriptar();
                a.EncriptarCadena(@"Data Source=PSOFKA0618\SQLEXPRESS; Initial Catalog=Backoffice; User ID=sa; Password=sa123456!;");
                a.EncriptarCadena(@"Data Source=PSOFKA0618\SQLEXPRESS; Initial Catalog=Autenticacion; User ID=sa; Password=sa123456!;");


                SplashScreen splashScreen = new SplashScreen("../Images/Splash.png");
                
                strCadenaBOS = ConfigurationManager.AppSettings["ConexBOS"];
                strCadenaAut = ConfigurationManager.AppSettings["ConexAut"];
                strCadenaBOSH = ConfigurationManager.AppSettings["ConexBOSH"];
                strCadenaAutH = ConfigurationManager.AppSettings["ConexAutH"];
                strPathDlls = Directory.GetCurrentDirectory();
                strPathReports = Directory.GetCurrentDirectory() + "\\Reports\\";
                strPathReportsShorts = Directory.GetCurrentDirectory() + "\\Reports";
                strUser = ConfigurationManager.AppSettings["UserID"];

                

                if (string.IsNullOrEmpty(strCadenaBOS) || string.IsNullOrEmpty(strCadenaAut))
                {
                    IntegraConfiguration.frmConex Conex = new IntegraConfiguration.frmConex();
                    Conex.Salir += new IntegraConfiguration.frmConex.SalirEventHandler(Conex_Salir);
                    
                    Conex.ShowDialog();
                    Conex.init(System.Windows.Forms.Application.StartupPath + @"\IntegraMenu.exe.config", "");
                                      Conex.ShowDialog();
                }
                else
                {
                   
                    

                    string conn = null;
                    string strFini = null;
                    string strFfin = null;
                    conn = "";
                    Integra_Base.Integra_Base.Encriptar objEncriop = new Integra_Base.Integra_Base.Encriptar();
                    if (ConfigurationManager.AppSettings["Isto"] == "1")
                    {
                        conn = objEncriop.DesEncriptarCadena(ConfigurationManager.AppSettings["ConexBOSH"]);
                    }
                    else
                    {
                        conn = objEncriop.DesEncriptarCadena(ConfigurationManager.AppSettings["ConexBOS"]);
                    }

                    string[] temp = conn.Split(';');
                    string[] temp2 = temp[0].Split(new char[] { '=' }, StringSplitOptions.RemoveEmptyEntries);
                    string instancia = temp2[1];

                    temp = conn.Split(';');
                    temp2 = temp[2].Split(new char[] { '=' }, StringSplitOptions.RemoveEmptyEntries);
                    string usuario = temp2[1];

                    temp = conn.Split(';');
                    temp2 = temp[3].Split(new char[] { '=' }, StringSplitOptions.RemoveEmptyEntries);
                    string passw = temp2[1];

                    Users.ClsUserBD objUserBD = new Users.ClsUserBD();
                    objUserBD.UdlFileBackOffice = "BackOffice.udl";
                    objUserBD.UserBD = usuario;
                    objUserBD.PasswordBD = passw;

                    BackOffice.Backoffice.General.gstrDBUser = usuario;
                    BackOffice.Backoffice.General.gstrDBPassword = passw;
                    objUserBD.NoLog = true;
                    objUserBD.Save(UserName);
                    objUserBD = null;

                    BackOffice.Backoffice.General.Main(new string[] { });
                    _IsInitOk = BackOffice.Backoffice.General.IsInitOk;
                    _UserName = BackOffice.Backoffice.General.UserName;
                    _UserLogin = BackOffice.Backoffice.General.LoginName;
                    _IntAppName = BackOffice.Backoffice.General.IntAppName;
                    AppNameDS1 = BackOffice.Backoffice.General.AppNameDS1;
                    blnStatistics = BackOffice.Backoffice.General.gcolStatitcs;

                   
                }
            }
            catch (Exception e)
            {
                App.Current.Shutdown();
                Environment.Exit(0);
            }

        }
        private void Conex_TraerCadena(string cadena)
        {
            mstrcadena = cadena;
        }


        private void Conex_Salir()
        {
            if (Salir != null)
            {
                Salir();
            }
        }

        #endregion
    }
}
