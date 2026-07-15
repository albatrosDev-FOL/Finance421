using IWshRuntimeLibrary;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace IntegraExecLogic
{
    public partial class UpdaterScreen : Form
    {
        private LogicUpdater logic = new LogicUpdater();
        private string versiontoUpdate = "";
        private string oldVersion = "";
        private int load = 0;
        private string pathBinaryData="";
        private string pathCustomReports = "";
        private List<string> reportsToUpdate;
        private List<string> reportsOriginalFile;
        
        public string VersiontoUpdate
        {
            get
            {
                return versiontoUpdate;
            }

            set
            {
                versiontoUpdate = value;
            }
        }

        public string OldVersion
        {
            get
            {
                return oldVersion;
            }

            set
            {
                oldVersion = value;
            }
        }

        public UpdaterScreen()
        {
            InitializeComponent();
        
        }

        private void AsyncControl_DoWork(object sender, DoWorkEventArgs e)
        {
            
            if(GenerateBackup())
                AsyncControl.ReportProgress(load+=25);
            if(GetBinaryData())
                AsyncControl.ReportProgress(load += 25);
            if(UpdateIntegraFiles())
                AsyncControl.ReportProgress(load += 25);
            if(CreateShortCut())
                AsyncControl.ReportProgress(load += 25);
        }

        private bool CreateShortCut()
        { 
            bool res = false;
            try
            {
                logic.CleanOneFile(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), oldVersion + ".lnk"));
                logic.UpdateTableFiles();
                WshShell shell = new WshShell();
                IWshShortcut link = (IWshShortcut)shell.CreateShortcut((Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), versiontoUpdate+".lnk")));
                link.TargetPath = logic.GetParentDirectory(Application.StartupPath)+@"\" + versiontoUpdate + @"\IntegraExec.exe";
                link.WorkingDirectory = logic.GetParentDirectory(Application.StartupPath) + @"\" + versiontoUpdate;
                link.IconLocation = logic.GetParentDirectory(Application.StartupPath) + @"\" + versiontoUpdate + logic.GetValueAppSetting("PathIco");
                link.Save();
               
                res = true;
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message, "Finance Updater Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }
            return res;

        }

        private bool UpdateIntegraFiles()
        {
             
            bool succesful = false;
            string target = logic.GetParentDirectory(Application.StartupPath);
            try
            {
                
                logic.MoveDirectory(pathBinaryData, target);
                logic.UpdateAppConfig(Application.StartupPath + @"\IntegraMenu.exe.config", target + @"\"+ versiontoUpdate+ @"\IntegraMenu.exe.config", "appSettings");
                logic.UpdateAppConfig(Application.StartupPath + @"\IntegraExec.exe.config", target + @"\" + versiontoUpdate + @"\IntegraExec.exe.config", "connectionStrings");
                logic.UpdateAppConfig(Application.StartupPath + @"\IntegraExec.exe.config", target + @"\" + versiontoUpdate + @"\IntegraExec.exe.config", "appSettings");
                logic.UpdateReports(reportsToUpdate);
                logic.DeleteFiles(reportsOriginalFile);
                succesful = true;
            }
            catch(Exception ex)
            {
                
                MessageBox.Show(ex.Message, "Finance Updater Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }
            finally
            {
                logic.CleanFiles(pathBinaryData);
            }
            return succesful;
        }

        private bool GenerateBackup()
        {
            bool res = false;
            try
            {
                CopyOldVersion();
                res = true;
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message, "Finance Updater Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }
            
            return res;
        }

        private void CopyOldVersion()
        {
            string targetDir = logic.GetParentDirectory(Application.StartupPath) + @"\Versiones Anteriores\" + logic.GetVersionNow();
            logic.CopyDirectory(Application.StartupPath, targetDir);
            logic.CompressPackage(targetDir);
            logic.CleanDirectory(targetDir);
        }

        private void CopyCustomReportsFiles()
        {
            
            string pathCustomReport = "";
            DataSet dsReportPaths = new DataSet();
            reportsToUpdate = new List<string>();
            reportsOriginalFile = new List<string>();
            dsReportPaths = logic.GetCustomReportsPaths();
            foreach(DataRow row in dsReportPaths.Tables[0].Rows)
            {
                pathCustomReport = Application.StartupPath + row["ReportPath"].ToString().Replace("/",@"\") + @"\" + row["ReportName"];
                logic.CopyFiles(pathCustomReport, pathCustomReports + @"\" + row["ReportName"]);
                reportsToUpdate.Add(row["ReportName"].ToString());
                if (row["ReportPath"].ToString().ToLower().Contains("/reports"))
                    reportsOriginalFile.Add(logic.GetParentDirectory(Application.StartupPath)+@"\"+versiontoUpdate+ row["ReportPath"].ToString().Replace("/", @"\") + @"\" + row["ReportName"]);
                
            }


          
         
        }

        private bool GetBinaryData()
        {
            DataSet binaryDS = new DataSet();
            bool res = false;
            try
            {
                binaryDS = logic.GetDataIntegra(versiontoUpdate);
                pathBinaryData = Application.StartupPath + @"\PaqueteIntegra";
                pathCustomReports = pathBinaryData + @"\" + versiontoUpdate + @"\CustomReports";
                if (logic.Deserialize(binaryDS, pathBinaryData))
                {
                    logic.Decompresspackage(pathBinaryData + ".zip", pathBinaryData);
                    logic.CreateDirectory(pathCustomReports);
                    CopyCustomReportsFiles();

                    res = true;
                }
            }
            catch(Exception ex)
            {
                //logic.CleanFiles(pathBinaryData);
                MessageBox.Show(ex.Message, "Finance Updater Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }
            return res;
        }

        

   

        private void AsyncControl_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            if (e.ProgressPercentage == 25)
            {
                pictureBox1.ImageLocation = Application.StartupPath + @"\Images\bien.png";
                pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
                pictureBox1.Refresh();
                pictureBox2.ImageLocation = Application.StartupPath + @"\Images\Cargando.gif";
                pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
                pictureBox2.Refresh();
            }
            if (e.ProgressPercentage == 50)
            {
                pictureBox2.ImageLocation = Application.StartupPath + @"\Images\bien.png";
                pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
                pictureBox2.Refresh();
                pictureBox3.ImageLocation = Application.StartupPath + @"\Images\Cargando.gif";
                pictureBox3.SizeMode = PictureBoxSizeMode.StretchImage;
                pictureBox3.Refresh();

            }
            if (e.ProgressPercentage == 75)
            {
                pictureBox3.ImageLocation = Application.StartupPath + @"\Images\bien.png";
                pictureBox3.SizeMode = PictureBoxSizeMode.StretchImage;
                pictureBox3.Refresh();
                
                pictureBox4.ImageLocation = Application.StartupPath + @"\Images\Cargando.gif";
                pictureBox4.SizeMode = PictureBoxSizeMode.StretchImage;
                pictureBox4.Refresh();

            }
            if (e.ProgressPercentage == 100)
            {
                pictureBox4.ImageLocation = Application.StartupPath + @"\Images\bien.png";
                pictureBox4.SizeMode = PictureBoxSizeMode.StretchImage;
                pictureBox4.Refresh();
            

            }

        }

        private void AsyncControl_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            if (e.Cancelled)
            {
                
                this.Close();
            }
            else if (e.Error != null)
            {
                MessageBox.Show("Error: " + (e.Error as Exception).Message , "Finance Updater", MessageBoxButtons.OKCancel);
                this.Close();
            }
            else
            {
                DialogResult result;
                result=MessageBox.Show("Se ha terminado la actualización. \nIngrese nuevamente","Finance Updater",MessageBoxButtons.OKCancel);
                
                switch (result)
                {
                    case DialogResult.OK:
                        this.DialogResult = DialogResult.Cancel;

                        this.Close();
                        break;
                    case DialogResult.Cancel:
                        this.Close();
                        break;
                }

            }

        }

       

        private void UpdaterScreen_Load(object sender, EventArgs e)
        {
            pictureBox1.ImageLocation = Application.StartupPath + @"\Images\Cargando.gif";
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.ImageLocation =Application.StartupPath + @"\Images\wait.png";
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox3.ImageLocation = Application.StartupPath + @"\Images\wait.png";
            pictureBox3.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox4.ImageLocation = Application.StartupPath + @"\Images\wait.png";
            pictureBox4.SizeMode = PictureBoxSizeMode.StretchImage;
            labelTitle.Text += " Versión: " + versiontoUpdate;
            labelTitle.AutoSize = true;
                   if (!AsyncControl.IsBusy)
                AsyncControl.RunWorkerAsync();
        }
    }
}
