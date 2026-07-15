using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics;
using System.Reflection;
using System.IO;
using System.Windows;
using IntegraExecLogic;

namespace IntegraExec
{
    static class Program
    {
        
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            string VersionToUpdate;
            string VersionNow;
            string filename;
            try
            {
                LogicUpdater logic = new LogicUpdater();
                System.Windows.Forms.Application.EnableVisualStyles();
                System.Windows.Forms.Application.SetCompatibleTextRenderingDefault(false);
                VersionToUpdate = logic.getNameVersionToUpdate();
                VersionNow = logic.GetVersionNow();
                filename = System.Windows.Forms.Application.StartupPath + @"\IntegraMenu.exe";

                if (!VersionToUpdate.Equals("") && !VersionNow.Trim().Equals(VersionToUpdate.Trim()))
                {
                                       showInfo(VersionToUpdate, VersionNow);
                }
                else
                {
                  
                    //verifyDirectoryToDelete();
                    RunIntegra(filename);
                   
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(ex.Message, "Finance Updater Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
         }

        //private static void verifyDirectoryToDelete()
        //{
        //    LogicUpdater logic = new LogicUpdater();
        //    string oldVersionTodelete = "";
        //    oldVersionTodelete = logic.GetValueAppSetting("OldVersionIntegra");
            
        //    if (oldVersionTodelete != "")
        //    {
        //        System.Windows.Forms.MessageBox.Show("Entra proceso");
        //        //if(waitForExitProcess(logic.GetParentDirectory(System.Windows.Forms.Application.StartupPath) + @"\" + oldVersionTodelete+@"\IntegraExec.exe"))
        //            logic.CleanDirectory(logic.GetParentDirectory(System.Windows.Forms.Application.StartupPath) + @"\" + oldVersionTodelete);
        //        System.Windows.Forms.MessageBox.Show("Sale proceso");
        //    }
        //}

        //private static bool waitForExitProcess(string filename)
        //{
        //    System.Diagnostics.Process proc = new System.Diagnostics.Process();
        //    proc.EnableRaisingEvents = false;
        //    proc.StartInfo.FileName = filename;
            
            
        //    return proc.WaitForExit(2000);
        //}

        private static void showInfo(string versionToUpdate, string verNow)
        {
            MessageBoxResult result = System.Windows.MessageBox.Show("Actualización disponible ¿desea realizar la descarga?", "Finance updater", MessageBoxButton.YesNo,MessageBoxImage.Information);
            switch (result)
            {
                case MessageBoxResult.Yes:
                    
                    RunProcess(versionToUpdate, verNow);
                    break;
                case MessageBoxResult.No:
                    break;

            }
        }

        private static void RunProcess(string verToUpdate, string verNow)
        {
            UpdaterScreen form = new UpdaterScreen();
            LogicUpdater logic = new LogicUpdater();
            form.VersiontoUpdate = verToUpdate;
            form.OldVersion = verNow;
            DialogResult result= form.ShowDialog();
            switch (result)
            {
                case DialogResult.OK:
                    string fileName = string.Empty;
                    fileName = logic.GetParentDirectory(System.Windows.Forms.Application.StartupPath) + @"\" + verToUpdate + @"\IntegraExec.exe";
                    RunIntegra(fileName);
                    System.Diagnostics.Process.GetCurrentProcess().Close();
                    break;
            }
           
            
        }

        private static  void RunIntegra(string filename)
        {
            
            System.Diagnostics.Process proc = new System.Diagnostics.Process();
            proc.EnableRaisingEvents = false;
            proc.StartInfo.FileName = filename;
            proc.Start();
            
        }
    }
}
