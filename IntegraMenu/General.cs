using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.VisualBasic;
using System.Windows.Forms;
using System.Collections;
using PUser;
using System.Data;
using BackOffice.Backoffice;
using System;
using System.IO;
using System.Configuration;

namespace IntegraMenu
{
    public class General
    {
        #region Properties
        private bool _IsInitOk;
        private bool blnStatistics;

        public bool IsInitOk
        {
            get { return _IsInitOk; }
            set { _IsInitOk = value; }
        }
        public bool Statistics
        {
            get { return blnStatistics; }
            set { blnStatistics = value; }
        }

        #endregion

        //#region Variables

        ////Guarda el UDL de conexión a la base de datos de backoffice
        //public string gstrBackOfficeUDLName = "BackOffice.udl";
        ////Guarda el UDL de conexión a la base de datos de autenticación
        //public string gstrAutheticationUDLName = "AutConnection.udl";
        ////Guarda el ID de la sucursal a la que pertenece el usuario
        //public int gintTravelAgencyBranchID;
        ////Nombre de la sucursal
        //public string gstrTravelAgencyBranchName;
        ////Nombre de la Agencia
        //public string gstrtravelAgencyName;
        ////Guarda el Id de la agencia a la que pertenece el usuario
        //public int gintTravelAgencyID;
        ////Guarda el Id del Grupo al que pertenece la Agencia
        //public int gintGroupID;
        ////Guarda el Nombre del Grupo
        //public string gstrGroupName;
        ////Guarda el ID de la compañia contable a la que pertenece el usuario
        //public int gintCompanyID;
        ////Guarda Login del usuario
        //public string gstrUsuario;
        ////Guarda clave del usuario
        //public string gstrClave;
        ////Guarda ID del usuario
        //public int gintUserCode;
        ////Guardo codigo de Aplicacion para el logout
        //public int gintAppCode;
        ////Coleción de permisos del usuario autenticado
        //public Collection gcolPermission;
        ////Coleción de sucursales a la que tiene aceso
        //public Collection gcolTravelAgencyBranches;
        //// Usuario del UDL
        //public string gstrDBUser;
        //// Password del UDL
        //public string gstrDBPassword;
        //// Nombre de la Base de Datos
        //public string gstrDBName;
        //// Nombre del servidor
        //public string gstrDBServerName;
        //// Numero de Decimales 
        //public int gintDecimalPrecision;

        //// Numero de Decimales
        //public int gintFeeDecimalPrecision;

        //public bool gbolFee;



        //// Numero de Decimales 
        //public int gintActiveFuncionalityLog;
        //#endregion

        private Collection ocolTlbSate = new Collection();
        public int gblnApplication = 0;

        public string gstrApplicationName;

        public enum AppVersionEnum : int
        {
            Finance = 0,
            Billing = 1

        }
        public string gstrBackground;

        #region Methods


        //public string ValorLetras(decimal decValue, string strIataCoin)
        //{
        //    Coins.ClsCoins objCoin = default(Coins.ClsCoins);
        //    try
        //    {

        //        int intPosInitial = 0;
        //        string MontoLetras = null;
        //        string strValue = null;
        //        bool booBanderaDe = false;

        //        booBanderaDe = false;
        //        strValue = Convert.ToString(decValue);
        //        if (Strings.InStr(strValue, ".", CompareMethod.Text) == 0)
        //        {
        //            strValue = strValue + ".0000";
        //        }

        //        if ((decValue % 1000000) == 0)
        //        {
        //            booBanderaDe = true;
        //        }




        //        MontoLetras = WrittenAmount(decValue, false);
        //        var _with1 = objCoin;
        //        _with1.UdlFileName = gstrBackOfficeUDLName;
        //        _with1.IataCode = strIataCoin;
        //        _with1.Load();
        //        if (booBanderaDe == true)
        //        {
        //            MontoLetras = string.Format("{0} DE {1}", MontoLetras, _with1.Name.ToUpper());
        //        }
        //        else
        //        {
        //            intPosInitial = Strings.InStr(MontoLetras, " CON ", CompareMethod.Text);
        //            if (intPosInitial == 0)
        //            {
        //                MontoLetras = MontoLetras + Strings.Space(1) + _with1.Name.ToUpper();
        //            }
        //            else
        //            {
        //                if (Convert.ToInt32(decValue) == 1000000)
        //                {
        //                    MontoLetras = Strings.Mid(MontoLetras, 1, intPosInitial - 1) + " DE " + _with1.Name.ToUpper() + Strings.Space(1) + Strings.Mid(MontoLetras, intPosInitial + 1, Strings.Len(MontoLetras)) + Strings.Space(1) + _with1.DecimalDescription.ToUpper();
        //                }
        //                else
        //                {
        //                    MontoLetras = Strings.Mid(MontoLetras, 1, intPosInitial - 1) + Strings.Space(1) + _with1.Name.ToUpper() + Strings.Space(1) + Strings.Mid(MontoLetras, intPosInitial + 1, Strings.Len(MontoLetras)) + Strings.Space(1) + _with1.DecimalDescription.ToUpper();
        //                }
        //            }
        //        }
        //        return MontoLetras;
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
        //        return string.Empty;
        //    }
        //    finally
        //    {
        //        objCoin = null;
        //    }
        //}
        //public string WrittenAmount(decimal decValue, bool blnO_Final = true)
        //{
        //    string functionReturnValue = null;


        //    //Devuelve un número expresado en letras.

        //    //El parámetro blnO_Final se utiliza en la recursión para saber si se debe colocar

        //    //la "O" final cuando la palabra es UN(O)

        //    double dblCentavos = 0;

        //    int intContDec = 0;

        //    int intContCent = 0;

        //    int intContMil = 0;

        //    int intContMillon = 0;

        //    string strNumLetras = null;

        //    string strDecimalLetras = null;

        //    ArrayList strNumero = new ArrayList();

        //    ArrayList strDecenas = new ArrayList();

        //    ArrayList strCentenas = new ArrayList();

        //    bool blnNegativo = false;

        //    bool blnPlural = false;



        //    //Se Carga la Moneda y la descripción de los centavos para la moneda local.




        //    if (Conversion.Int(decValue) == 0.0)
        //    {
        //        strNumLetras = "CERO";

        //    }



        //    strNumero.Add(Constants.vbNullString);

        //    strNumero.Add("UN");

        //    strNumero.Add("DOS");

        //    strNumero.Add("TRES");

        //    strNumero.Add("CUATRO");

        //    strNumero.Add("CINCO");

        //    strNumero.Add("SEIS");

        //    strNumero.Add("SIETE");

        //    strNumero.Add("OCHO");

        //    strNumero.Add("NUEVE");

        //    strNumero.Add("DIEZ");

        //    strNumero.Add("ONCE");

        //    strNumero.Add("DOCE");

        //    strNumero.Add("TRECE");

        //    strNumero.Add("CATORCE");

        //    strNumero.Add("QUINCE");

        //    strNumero.Add("DIECISEIS");

        //    strNumero.Add("DIECISIETE");

        //    strNumero.Add("DIECIOCHO");

        //    strNumero.Add("DIECINUEVE");

        //    strNumero.Add("VEINTE");



        //    strDecenas.Add(Constants.vbNullString);

        //    strDecenas.Add(Constants.vbNullString);

        //    strDecenas.Add("VEINTI");

        //    strDecenas.Add("TREINTA");

        //    strDecenas.Add("CUARENTA");

        //    strDecenas.Add("CINCUENTA");

        //    strDecenas.Add("SESENTA");

        //    strDecenas.Add("SETENTA");

        //    strDecenas.Add("OCHENTA");

        //    strDecenas.Add("NOVENTA");

        //    strDecenas.Add("CIEN");



        //    strCentenas.Add(Constants.vbNullString);

        //    strCentenas.Add("CIENTO");

        //    strCentenas.Add("DOSCIENTOS");

        //    strCentenas.Add("TRESCIENTOS");

        //    strCentenas.Add("CUATROCIENTOS");

        //    strCentenas.Add("QUINIENTOS");

        //    strCentenas.Add("SEISCIENTOS");

        //    strCentenas.Add("SETECIENTOS");

        //    strCentenas.Add("OCHOCIENTOS");

        //    strCentenas.Add("NOVECIENTOS");




        //    if (decValue < 0.0)
        //    {
        //        blnNegativo = true;

        //        decValue = Math.Abs(decValue);

        //    }




        //    if (Conversion.Int(decValue) != decValue)
        //    {
        //        dblCentavos = Math.Abs(decValue - Conversion.Int(decValue));

        //        decValue = Conversion.Int(decValue);

        //    }




        //    while (decValue >= 1000000.0)
        //    {
        //        intContMillon = intContMillon + 1;

        //        decValue = decValue - 1000000.0;

        //    }




        //    while (decValue >= 1000.0)
        //    {
        //        intContMil = intContMil + 1;

        //        decValue = decValue - 1000.0;

        //    }




        //    while (decValue >= 100.0)
        //    {
        //        intContCent = intContCent + 1;

        //        decValue = decValue - 100.0;

        //    }




        //    if (!(decValue > 10.0 & decValue <= 20.0))
        //    {

        //        while (decValue >= 10.0)
        //        {
        //            intContDec = intContDec + 1;

        //            decValue = decValue - 10.0;

        //        }

        //    }




        //    if (intContMillon > 0)
        //    {
        //        //si el número es >1000000 usa recursividad
        //        if (intContMillon >= 1)
        //        {

        //            strNumLetras = WrittenAmount(intContMillon, false);

        //            if (!blnPlural)
        //                blnPlural = (intContMillon > 1);

        //            intContMillon = 0;

        //        }

        //        strNumLetras = Strings.Trim(strNumLetras) + strNumero(intContMillon) + " MILLON";

        //        //IIf(blnPlural, "ES ", " ")
        //        if (blnPlural)
        //        {
        //            strNumLetras = strNumLetras + "ES ";
        //        }
        //        else
        //        {
        //            strNumLetras = strNumLetras + " ";
        //        }
        //    }




        //    if (intContMil > 0)
        //    {
        //        //si el número es >100000 usa recursividad
        //        if (intContMil >= 1)
        //        {

        //            strNumLetras = strNumLetras + WrittenAmount(intContMil, false);

        //            intContMil = 0;

        //        }

        //        strNumLetras = Strings.Trim(strNumLetras) + strNumero(intContMil) + " MIL ";

        //    }




        //    if (intContCent > 0)
        //    {

        //        if (intContCent == 1 & intContDec == 0 & decValue == 0.0)
        //        {
        //            strNumLetras = strNumLetras + "CIEN";


        //        }
        //        else
        //        {
        //            strNumLetras = strNumLetras + strCentenas(intContCent) + " ";

        //        }

        //    }




        //    if (intContDec >= 1)
        //    {

        //        if (intContDec == 1)
        //        {
        //            strNumLetras = strNumLetras + strNumero(10);


        //        }
        //        else
        //        {
        //            strNumLetras = strNumLetras + strDecenas(intContDec);

        //        }




        //        if (intContDec >= 3 & decValue > 0.0)
        //        {
        //            strNumLetras = strNumLetras + " Y ";

        //        }


        //    }
        //    else
        //    {

        //        if (decValue >= 0.0 & decValue <= 20.0)
        //        {
        //            strNumLetras = strNumLetras + strNumero(decValue);


        //            if (decValue == 1.0 & blnO_Final)
        //            {
        //                strNumLetras = strNumLetras + "O";

        //            }


        //            if (dblCentavos > 0.0)
        //            {
        //                strDecimalLetras = WrittenAmount(Strings.Format(Convert.ToInt32(dblCentavos * 100.0), "00"), true);

        //                strNumLetras = Strings.Trim(strNumLetras) + " CON " + strDecimalLetras;
        //                //& " CENTAVOS"

        //            }

        //            functionReturnValue = strNumLetras;
        //            return functionReturnValue;


        //        }

        //    }




        //    if (decValue > 0.0)
        //    {
        //        strNumLetras = strNumLetras + strNumero(decValue);


        //        if (decValue == 1.0 & blnO_Final)
        //        {
        //            strNumLetras = strNumLetras + "O";

        //        }

        //    }




        //    if (dblCentavos > 0.0)
        //    {
        //        strDecimalLetras = WrittenAmount(Convert.ToDecimal(dblCentavos * 100.0), true);

        //        strNumLetras = strNumLetras + " CON " + strDecimalLetras;
        //        //& " CENTAVOS"

        //    }



        //    functionReturnValue = (blnNegativo ? "(" + strNumLetras + ")" : strNumLetras);
        //    return functionReturnValue;

        //}

        #endregion



        public void Main()
        {
            clsAuthentication objAuthetication = new clsAuthentication();
            //frmSplash objSplash = default(frmSplash);
            clsPermission objPermission = new clsPermission();
            TravelAgencies.clsTravelAgencyBranches objTravelAgencyBranch = new TravelAgencies.clsTravelAgencyBranches();
            TravelAgencies.clsTravelAgencies objTravelAgency = new TravelAgencies.clsTravelAgencies();
            BasicTables.clsBasicTable objBasicTable = new BasicTables.clsBasicTable();
            DB_Component_V2.DataBaseCompV2.clsConnection odb = new DB_Component_V2.DataBaseCompV2.clsConnection();

            odb.UDLFile = System.Environment.SystemDirectory + "/databasesConnections/" +IntegraGlobalVarsVB.GlobalVars.gstrBackOfficeUDLName;
           IntegraGlobalVarsVB.GlobalVars.gstrDBName = odb.DBName;
           IntegraGlobalVarsVB.GlobalVars.gstrDBServerName = odb.ServerName;
           IntegraGlobalVarsVB.GlobalVars.gstrDBUser = odb.User;
           IntegraGlobalVarsVB.GlobalVars.gstrDBPassword = odb.Password;
            odb = null;

            string strPathSplash = null;
            DataSet dsconfig = new DataSet();
            //System.Drawing.Image imgImageSplash = default(System.Drawing.Image);


            //if (System.IO.File.Exists(Application.StartupPath + "\\ConfigXmlFile.xml"))
            //{
            //    dsconfig.ReadXml(Application.StartupPath + "\\ConfigXmlFile.xml");
            //}
            //else
            //{
            //    Interaction.MsgBox("El archivo ConfigXmlFile.xml no se encuentra en la ruta: " + Application.StartupPath);
            //    return;
            //    //Throw New Exception("upps!!!")
            //}

            //gstrApplicationName = dsconfig.Tables(0).Rows(0)("ProductName");
            //strPathSplash = dsconfig.Tables(0).Rows(0)("Splash");
            //gstrBackground = dsconfig.Tables(0).Rows(0)("Background");




            //if (gstrApplicationName == "Billing")
            //{
            //    gblnApplication = AppVersionEnum.Billing;
            //}


            //if (gstrApplicationName == "Finance")
            //{
            //    gblnApplication = AppVersionEnum.Finance;
            //}

            ///''''''''''''''''''
            string strFec = null;
            System.IO.FileInfo fFile = new System.IO.FileInfo("BackOffice.exe");
            strFec = fFile.LastWriteTime.ToShortDateString();
            ///'''''''''''''''''''''''

            frmTravelAgencyBranches objFrmTravelAgencyBranches = default(frmTravelAgencyBranches);


            try
            {
                //objSplash = new frmSplash();

                //if (gblnApplication == AppVersionEnum.Billing)
                //{
                //    imgImageSplash = System.Drawing.Image.FromFile(Application.StartupPath + strPathSplash);
                //    objSplash.PictureBox1.Image = imgImageSplash;
                //    //.FromFile(Application.StartupPath & strPathSplash)
                //}




                //if (CmdArgs.Length == 0)
                //{
                //    if (gblnApplication == AppVersionEnum.Finance)
                //    {
                //        //objSplash = New frmSplash
                //        objSplash.strFecha = strFec;
                //    }
                //    objSplash.ShowDialog();
                //    objSplash = null;
                //}

                objAuthetication.AutUDLFileName =IntegraGlobalVarsVB.GlobalVars.gstrAutheticationUDLName;
                objAuthetication.AppUDLFileName =IntegraGlobalVarsVB.GlobalVars.gstrBackOfficeUDLName;

                if (objAuthetication.Authenticate(Application.ProductName))
                {
                   IntegraGlobalVarsVB.GlobalVars.gstrUsuario = objAuthetication.User.Login;
                   IntegraGlobalVarsVB.GlobalVars.gstrClave = objAuthetication.User.Password;
                   IntegraGlobalVarsVB.GlobalVars.gintUserCode = objAuthetication.User.UserCode;
                    objPermission.autUDLFileName = objAuthetication.AutUDLFileName;

                    //para luego utilizarlo como parametro en el modulo de auditoria
                    objPermission.Login = objAuthetication.User.Login;
                    objPermission.ApplicationName = Application.ProductName;
                    objPermission.Load();
                   IntegraGlobalVarsVB.GlobalVars.gintAppCode = objPermission.ApplicationCode;

                   IntegraGlobalVarsVB.GlobalVars.gcolPermission = objPermission.Permission;
                   IntegraGlobalVarsVB.GlobalVars.gcolTravelAgencyBranches = objPermission.TravelAgencyBranches;

                    if (objPermission.TravelAgencyBranches.Count > 1)
                    {
                        objFrmTravelAgencyBranches = new frmTravelAgencyBranches();

                        objFrmTravelAgencyBranches.TravelAgencyBranches = objPermission.TravelAgencyBranches;

                        objFrmTravelAgencyBranches.ShowDialog();

                       IntegraGlobalVarsVB.GlobalVars.gintTravelAgencyBranchID = objFrmTravelAgencyBranches.TravelAgencyBranchID;

                        objFrmTravelAgencyBranches = null;
                    }
                    else
                    {
                       //gintTravelAgencyBranchID = objPermission.TravelAgencyBranches.Item(1).ID;
                       IntegraGlobalVarsVB.GlobalVars.gintTravelAgencyBranchID = 1;
                    }

                    //Capturamos la agencia y la compañia de la sucursal
                    var _with1 = objTravelAgencyBranch;
                    _with1.UdlFileName =IntegraGlobalVarsVB.GlobalVars.gstrBackOfficeUDLName;
                    _with1.ID =IntegraGlobalVarsVB.GlobalVars.gintTravelAgencyBranchID;
                    _with1.Load();

                    IntegraGlobalVarsVB.GlobalVars.gintTravelAgencyID = _with1.AgencyID;
                   IntegraGlobalVarsVB.GlobalVars.gintCompanyID = _with1.CompanyID;
                   IntegraGlobalVarsVB.GlobalVars.gstrTravelAgencyBranchName = _with1.Name;

                   IntegraGlobalVarsVB.GlobalVars.gbolFee = objTravelAgencyBranch.FeeAutomatic;
                   IntegraGlobalVarsVB.GlobalVars.gintDecimalPrecision = _with1.Decimales;
                   IntegraGlobalVarsVB.GlobalVars.gintActiveFuncionalityLog = _with1.ActivarTraza;


                    //Capturamos el Grupo al que pertenece la agencia
                    var _with2 = objTravelAgency;
                    _with2.UdlFileName =IntegraGlobalVarsVB.GlobalVars.gstrBackOfficeUDLName;
                    _with2.ID =IntegraGlobalVarsVB.GlobalVars.gintTravelAgencyID;
                    _with2.Load();

                   IntegraGlobalVarsVB.GlobalVars.gintGroupID = _with2.GroupID;
                   IntegraGlobalVarsVB.GlobalVars.gstrtravelAgencyName = _with2.Name;

                    //Capturamos el Nombre del Grupo
                    var _with3 = objBasicTable;
                    _with3.UdlFileName =IntegraGlobalVarsVB.GlobalVars.gstrBackOfficeUDLName;
                    _with3.TableName = "GroupsOfAgencies";
                    _with3.ID =IntegraGlobalVarsVB.GlobalVars.gintGroupID;
                    _with3.Load();

                   IntegraGlobalVarsVB.GlobalVars.gstrGroupName = _with3.Name;

                   IntegraGlobalVarsVB.GlobalVars.gintFeeDecimalPrecision = 2;

                    //Cargo parametros de actualizacion automatica


                    System.Reflection.Assembly TheAssembly = default(System.Reflection.Assembly);
                    string PathDlls = null;
                    PathDlls = Directory.GetCurrentDirectory();
                    TheAssembly = System.Reflection.Assembly.LoadFile(PathDlls + "AutomaticUpdate.dll");

                    object objclsAutomaticUpdates = TheAssembly.CreateInstance("AutomaticUpdate.AutomaticUpdate.clsAutomaticUpdates");
                    //propiedades

                    System.Reflection.PropertyInfo propUdlFileName = default(System.Reflection.PropertyInfo);

                    propUdlFileName = objclsAutomaticUpdates.GetType().GetProperty("UdlFileName");

                    System.Reflection.PropertyInfo propTravelAgencyBranchId = default(System.Reflection.PropertyInfo);
                    propTravelAgencyBranchId = objclsAutomaticUpdates.GetType().GetProperty("TravelAgencyBranchId");



                    propUdlFileName.SetValue(objclsAutomaticUpdates,IntegraGlobalVarsVB.GlobalVars.gstrBackOfficeUDLName, null);
                    propTravelAgencyBranchId.SetValue(objclsAutomaticUpdates,IntegraGlobalVarsVB.GlobalVars.gintTravelAgencyBranchID, null);

                    //Fin

                    //Dim oAutomaticUpdates As New clsAutomaticUpdates
                    //oAutomaticUpdates.UdlFileName = gstrBackOfficeUDLName
                    //oAutomaticUpdates.TravelAgencyBranchId = gintTravelAgencyBranchID

                    //Fin parametros actualizacion automatica
                    //Abrimos el formulario principal de la aplicación
                    //objFrmMain = new frmMain();

                    //if (gblnApplication == AppVersionEnum.Billing)
                    //{
                    //    imgImageSplash = System.Drawing.Image.FromFile(Application.StartupPath + strPathSplash);
                    //    objFrmMain.BackgroundImage = imgImageSplash;
                    //    //.FromFile(Application.StartupPath & gstrBackground)
                    //    objFrmMain.Text = "Amadeus Finance Billing Manager";
                    //}

                    //if (gblnApplication == AppVersionEnum.Finance)
                    //{
                    //    //objFrmMain.BackgroundImage = a.FromFile(Application.StartupPath & gstrBackground)
                    //    objFrmMain.Text = "Finance Travel Management";
                    //}


                    bool blnRespuesta = false;
                    Type objType = objclsAutomaticUpdates.GetType();
                    object[] arrParam = null;
                    blnRespuesta = (bool)objType.InvokeMember("Load", System.Reflection.BindingFlags.InvokeMethod, null, objclsAutomaticUpdates, arrParam);
                    //If oAutomaticUpdates.Load Then
                    if (blnRespuesta)
                    {
                        //var _with4 = objFrmMain.AppUpdater1;

                        System.Reflection.PropertyInfo propUpdateUrl = default(System.Reflection.PropertyInfo);
                        propUpdateUrl = objclsAutomaticUpdates.GetType().GetProperty("UpdateURL");

                        System.Reflection.PropertyInfo propPollInterval = default(System.Reflection.PropertyInfo);
                        propPollInterval = objclsAutomaticUpdates.GetType().GetProperty("PollInterval");

                        System.Reflection.PropertyInfo propDownloadRetryAttempts = default(System.Reflection.PropertyInfo);
                        propDownloadRetryAttempts = objclsAutomaticUpdates.GetType().GetProperty("DownloadRetryAttemps");



                        //_with4.UpdateUrl = propUpdateUrl.GetValue(objclsAutomaticUpdates, null);
                        ////oAutomaticUpdates.UpdateURL
                        //_with4.Poller.PollInterval = propPollInterval.GetValue(objclsAutomaticUpdates, null);
                        //// oAutomaticUpdates.PollInterval
                        //_with4.Downloader.DownloadRetryAttempts = propDownloadRetryAttempts.GetValue(objclsAutomaticUpdates, null);
                        //// oAutomaticUpdates.DownloadRetryAttemps
                    }
                    objAuthetication = null;
                    objPermission = null;
                    objTravelAgencyBranch = null;
                    objTravelAgency = null;
                    objBasicTable = null;
                    odb = null;

                    _IsInitOk = true;

                    //objFrmMain.ShowDialog();
                    //objFrmMain.Dispose();
                    //End
                }
                else
                {
                    if (Strings.Len(objAuthetication.DBError) > 0)
                    {
                        Interaction.MsgBox(objAuthetication.DBError);
                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error!!!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }
        
    }
}
