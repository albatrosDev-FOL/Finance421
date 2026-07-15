using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Xml;
using System.Data.Sql;
using System.Collections;
namespace IntegraMenuUserC
{
    public partial class frmConfig : Form
    {
        public frmConfig()
        {
            InitializeComponent();
        }

        public string mstrCadenaAut;

        public string CadenaAut
        {
            get { return mstrCadenaAut; }
            set { mstrCadenaAut = value; }
        }

        public string mstrRuta;

        public string Ruta
        {
            get { return mstrRuta; }
            set { mstrRuta = value; }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAIR_Click(object sender, EventArgs e)
        {
            this.folderBrowserDialogAIR.Description = "Ruta Archivos Sabre / A.I.R.";

            if (this.folderBrowserDialogAIR.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                if (tbcAIR_UIR.SelectedTab.Name == "tbpAIR")
                    this.txtAIR.Text = this.folderBrowserDialogAIR.SelectedPath;
                else
                    txtUIR.Text = this.folderBrowserDialogAIR.SelectedPath;

            }
        }

        private void btnOkProcess_Click(object sender, EventArgs e)
        {
            this.folderBrowserDialogAIR.Description = "Ruta Archivos Almacenados";

            if (this.folderBrowserDialogAIR.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                if (tbcAIR_UIR.SelectedTab.Name == "tbpAIR")
                    this.txtOKProcess.Text = this.folderBrowserDialogAIR.SelectedPath;
                else
                    txtUIROKProcess.Text = this.folderBrowserDialogAIR.SelectedPath;

            }
        }

        private void btnFailProcess_Click(object sender, EventArgs e)
        {
            this.folderBrowserDialogAIR.Description = "Ruta Archivos Fallidos";

            if (this.folderBrowserDialogAIR.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                if (tbcAIR_UIR.SelectedTab.Name == "tbpAIR")
                    this.txtFailProcess.Text = this.folderBrowserDialogAIR.SelectedPath;
                else
                    txtUIRFailProcess.Text = this.folderBrowserDialogAIR.SelectedPath;
            }
        }
        public bool saveConfiguration(string serverName, string user, string pwd, string sAir, string sOK, string SFail, string sPath, string Branch, bool Notifications, string sUIR, string sUIROK, string SUIRFail, string sKIU, string sKIUOK, string SKIUFail, bool IsSabre, string Country)
        {
            XmlTextWriter textWriter = null;
            bool blnSave = true;
            try
            {
                string connString = "Data Source=" + serverName + ";Initial Catalog=BackOffice;User ID=" + user + ";PWD=" + pwd + ";";

                textWriter = new XmlTextWriter(sPath + "\\ConfXmlFile.xml", null);
                textWriter.WriteStartDocument();
                textWriter.WriteComment("This is a configuration file for read AIR & IMR Application, please don't remove or add any items");
                textWriter.WriteComment("ConfXmlFile.xml in root dir");

                // Write first element
                textWriter.WriteStartElement("ReadAIR");

                // Write Path WS
                textWriter.WriteStartElement("ConnStringInfo", "");
                textWriter.WriteStartAttribute("connString", "");
                textWriter.WriteString(connString);
                textWriter.WriteEndAttribute();
                textWriter.WriteEndElement();

                //Write Path AIR
                textWriter.WriteStartElement("PathAIRInfo", "");
                textWriter.WriteStartAttribute("PathAIRFile", "");
                textWriter.WriteString(sAir);
                textWriter.WriteEndAttribute();
                textWriter.WriteEndElement();

                //Write Path File Ok Process
                textWriter.WriteStartElement("PathAIROkInfo", "");
                textWriter.WriteStartAttribute("PathAIROkFile", "");
                textWriter.WriteString(sOK);
                textWriter.WriteEndAttribute();
                textWriter.WriteEndElement();

                //Write Path File Fail Process
                textWriter.WriteStartElement("PathAIRNoInfo", "");
                textWriter.WriteStartAttribute("PathAIRNoFile", "");
                textWriter.WriteString(SFail);
                textWriter.WriteEndAttribute();
                textWriter.WriteEndElement();

                //Write Path UIR
                textWriter.WriteStartElement("PathUIRInfo", "");
                textWriter.WriteStartAttribute("PathUIRFile", "");
                textWriter.WriteString(sUIR);
                textWriter.WriteEndAttribute();
                textWriter.WriteEndElement();

                //Write Path File UIR Ok Process
                textWriter.WriteStartElement("PathUIROkInfo", "");
                textWriter.WriteStartAttribute("PathUIROkFile", "");
                textWriter.WriteString(sUIROK);
                textWriter.WriteEndAttribute();
                textWriter.WriteEndElement();

                //Write Path File UIR Fail Process
                textWriter.WriteStartElement("PathUIRNoInfo", "");
                textWriter.WriteStartAttribute("PathUIRNoFile", "");
                textWriter.WriteString(SUIRFail);
                textWriter.WriteEndAttribute();
                textWriter.WriteEndElement();

                //Write Path KIU
                textWriter.WriteStartElement("PathKIUInfo", "");
                textWriter.WriteStartAttribute("PathKIUFile", "");
                textWriter.WriteString(sKIU);
                textWriter.WriteEndAttribute();
                textWriter.WriteEndElement();

                //Write Path File KIU Ok Process
                textWriter.WriteStartElement("PathKIUOkInfo", "");
                textWriter.WriteStartAttribute("PathKIUOkFile", "");
                textWriter.WriteString(sKIUOK);
                textWriter.WriteEndAttribute();
                textWriter.WriteEndElement();

                //Write Path File KIU Fail Process
                textWriter.WriteStartElement("PathKIUNoInfo", "");
                textWriter.WriteStartAttribute("PathKIUNoFile", "");
                textWriter.WriteString(sKIUOK); //GUARDA LOS FAIL EN LA MISMA CARPETA OK
                textWriter.WriteEndAttribute();
                textWriter.WriteEndElement();

                //Write if the Sabre Files have to be in the Process
                textWriter.WriteStartElement("IsSabreProcess", "");
                textWriter.WriteStartAttribute("value", "");
                textWriter.WriteString(IsSabre == true ? "true" : "false");
                textWriter.WriteEndAttribute();
                textWriter.WriteEndElement();

                //Write Branch ID
                textWriter.WriteStartElement("BranchInfo", "");
                textWriter.WriteStartAttribute("BranchId", "");
                textWriter.WriteString(Branch);
                textWriter.WriteEndAttribute();
                textWriter.WriteEndElement();

                //Write Branch ID
                textWriter.WriteStartElement("ShowNotifications", "");
                textWriter.WriteStartAttribute("value", "");
                textWriter.WriteString(Notifications == true ? "true" : "false");
                textWriter.WriteEndAttribute();
                textWriter.WriteEndElement();

                //Write Path AIR
                textWriter.WriteStartElement("Country", "");
                textWriter.WriteStartAttribute("Country", "");
                textWriter.WriteString(Country);
                textWriter.WriteEndAttribute();
                textWriter.WriteEndElement();

                // Ends the document.
                textWriter.WriteEndDocument();
                // close writer
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (textWriter != null)
                {
                    textWriter.Close();
                }
            }
            return blnSave;
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            this.txtFailProcess.Text = this.txtOKProcess.Text;
            this.txtUIRFailProcess.Text = this.txtUIROKProcess.Text;
            if (ValidateField())
            {
                try
                {

                    bool blnSave = saveConfiguration(string.Empty, string.Empty, string.Empty, this.txtAIR.Text.Trim(), this.txtOKProcess.Text.Trim(), this.txtFailProcess.Text.Trim(),Ruta, cboListTravelAgencyBranches.SelectedValue.ToString(), chkNotifications.Checked, txtUIR.Text.Trim(), txtUIROKProcess.Text.Trim(), txtUIRFailProcess.Text.Trim(), txtKIU.Text.Trim(), txtKIUProcess.Text.Trim(), txtKIUFailProcess.Text.Trim(), chkIsSabreProcess.Checked, cmbCountry.SelectedItem.ToString());

                    if (blnSave)
                    {
                        MessageBox.Show("Se ha guardado su configuración con éxito", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        this.Close();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private bool ValidateField()
        {
            string sResult = string.Empty;
            bool blnValidate = true;

            //if (this.cbxSQLServers.Text.Length == 0)
            //{
            //    sResult += "Falta seleccionar el servidor de la base de datos" + System.Environment.NewLine;
            //    blnValidate = false;
            //}

            //if (this.txtUser.Text.Length == 0)
            //{
            //    sResult += "Falta ingresar el usuario de la base de datos" + System.Environment.NewLine;
            //    blnValidate = false;
            //}

            if (this.txtAIR.Text.Length == 0)
            {
                sResult += "Falta ingresar ruta donde se encuentran los archivos a leer" + System.Environment.NewLine;
                blnValidate = false;
            }

            if (this.txtOKProcess.Text.Length == 0)
            {
                sResult += "Falta ingresar ruta donde se almacenan los archivos procesados" + System.Environment.NewLine;
                blnValidate = false;
            }

            if (this.txtFailProcess.Text.Length == 0)
            {
                sResult += "Falta ingresar ruta donde se almacenan los archivos no procesados" + System.Environment.NewLine;
                blnValidate = false;
            }

            if (chkIsSabreProcess.Checked)
            {
                if (this.txtUIR.Text.Length == 0)
                {
                    sResult += "Falta ingresar ruta donde se encuentran los archivos UIR a leer" + System.Environment.NewLine;
                    blnValidate = false;
                }

                if (this.txtUIROKProcess.Text.Length == 0)
                {
                    sResult += "Falta ingresar ruta donde se almacenan los archivos UIR procesados" + System.Environment.NewLine;
                    blnValidate = false;
                }

                if (this.txtUIRFailProcess.Text.Length == 0)
                {
                    sResult += "Falta ingresar ruta donde se almacenan los archivos UIR no procesados" + System.Environment.NewLine;
                    blnValidate = false;
                }
            }

            if (!blnValidate)
            {
                MessageBox.Show(sResult, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            return blnValidate;
        }

        private void frmConfig_Load(object sender, EventArgs e)
        {
            //try
            //{
            //    RoutesFiles oRoutesFiles = new RoutesFiles();
            //    Utilities oUtilities = new Utilities();
            //    oRoutesFiles = oUtilities.LoadXML(Application.StartupPath);
            //    //loadSQLServers();
            //    //this.cbxSQLServers.SelectedItem = oRoutesFiles.SQLserver;
            //    //this.txtUser.Text = oRoutesFiles.SQLuser;
            //    //this.txtPassword.Text = oRoutesFiles.SQLPassword;


            //    if (oRoutesFiles.PathAir.Count >= 1)
            //    {
            //        this.txtAIR.Text = oRoutesFiles.PathAir[0];
            //        this.txtOKProcess.Text = oRoutesFiles.PathOkProcess[0];
            //        this.txtFailProcess.Text = oRoutesFiles.PathFailProcess[0];
            //    }

            //    if (oRoutesFiles.PathAir.Count > 1)
            //    {

            //        txtUIR.Text = oRoutesFiles.PathAir[1];
            //        txtUIROKProcess.Text = oRoutesFiles.PathOkProcess[1];
            //        txtUIRFailProcess.Text = oRoutesFiles.PathFailProcess[1]; 
            //        txtKIU.Text = oRoutesFiles.PathAir[2];
            //        txtKIUProcess.Text = oRoutesFiles.PathOkProcess[2];
            //        txtKIUFailProcess.Text = oRoutesFiles.PathFailProcess[2];
            //        chkIsSabreProcess.Checked = oRoutesFiles.IsSabreProc;

            //    }

            //    cmbCountry.SelectedItem = oRoutesFiles.Country;
            //    txtBranch.Text = oRoutesFiles.BranchId.ToString();
            //    chkNotifications.Checked = oRoutesFiles.ShowNotifications;

            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show(ex.Message, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //}
            try
            {
                System.Data.SqlClient.SqlConnection cnn = new System.Data.SqlClient.SqlConnection(this.mstrCadenaAut);
                cnn.Open();

                string strSQl = "SELECT [ID],[Name] FROM [dbo].[TravelAgencyBranches]";
                System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(strSQl, cnn);
                DataSet dsdatos = new DataSet();
                System.Data.SqlClient.SqlDataAdapter cDA = new System.Data.SqlClient.SqlDataAdapter(cmd);
                cDA.Fill(dsdatos);


                this.cboListTravelAgencyBranches.DataSource = dsdatos.Tables[0];
                this.cboListTravelAgencyBranches.ValueMember = "Id";
                this.cboListTravelAgencyBranches.DisplayMember = "Name";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                MessageBox.Show(ex.InnerException.ToString());
            }
        }

        private void btnSQLServers_Click(object sender, EventArgs e)
        {
            try
            {
                loadSQLServers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Se ha presentado un error: " + ex.Message, "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void loadSQLServers()
        {
            //if (cbxSQLServers.Items.Count == 0)
            //{
            //    SqlDataSourceEnumerator servidores;
            //    servidores = SqlDataSourceEnumerator.Instance;
            //    DataTable tablaServidores = new DataTable();
            //    ArrayList listaServidores = new ArrayList();
            //    if (tablaServidores.Rows.Count == 0)
            //    {
            //        tablaServidores = servidores.GetDataSources();
            //        foreach (DataRow rowServidor in tablaServidores.Rows)
            //        {
            //            if (rowServidor["InstanceName"].ToString() == string.Empty)
            //            {
            //                listaServidores.Add(rowServidor["ServerName"].ToString());
            //            }
            //            else
            //            {
            //                listaServidores.Add(rowServidor["ServerName"] + "\\" + rowServidor["InstanceName"]);
            //            }
            //        }
            //    }
            //    cbxSQLServers.DataSource = listaServidores;
            //}
        }

        private void chkEmpty_CheckedChanged(object sender, EventArgs e)
        {
            //if (chkEmpty.Checked)
            //{
            //    txtPassword.Text = string.Empty;
            //}
        }

        private void txtOKProcess_TextChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.folderBrowserDialogAIR.Description = "Ruta Archivos KIU";

            if (this.folderBrowserDialogAIR.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                if (tbcAIR_UIR.SelectedTab.Name == "tbpKIU")
                    this.txtKIU.Text = this.folderBrowserDialogAIR.SelectedPath;

            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.folderBrowserDialogAIR.Description = "Ruta Archivos KIU Almacenados";

            if (this.folderBrowserDialogAIR.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                if (tbcAIR_UIR.SelectedTab.Name == "tbpKIU")
                    this.txtKIUProcess.Text = this.folderBrowserDialogAIR.SelectedPath;

            }
        }

        private void frmConfig_MouseUp(object sender, MouseEventArgs e)
        {

        }

        private void frmConfig_MouseMove(object sender, MouseEventArgs e)
        {
            IntegraGlobalVars.Globals.Inactivity = IntegraGlobalVars.Globals.Inactivity + 1;
        }
    }
}
