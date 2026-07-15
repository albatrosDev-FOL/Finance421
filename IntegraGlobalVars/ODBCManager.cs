using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Microsoft.Win32;
using System.IO;
using System.Security.Permissions;

[assembly: RegistryPermissionAttribute(SecurityAction.RequestMinimum,  ViewAndModify = @"HKEY_LOCAL_MACHINE\SOFTWARE\Microsoft\Windows\CurrentVersion\Run")]
namespace IntegraGlobalVars
{
    ///<summary>
    /// Class to assist with creation and removal of ODBC DSN entries
    ///</summary>
    ///
    
    public static class ODBCManager
    {
        private const string ODBC_INI_REG_PATH = "SOFTWARE\\ODBC\\ODBC.INI\\";
        private const string ODBCINST_INI_REG_PATH = "SOFTWARE\\ODBC\\ODBCINST.INI\\";

        public static void CrearDSN(string Servidor)
        {
            System.IO.StreamWriter file = new System.IO.StreamWriter(System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "DSN.reg"));
            file.WriteLine("Windows Registry Editor Version 5.00");
            file.WriteLine(string.Empty);
            file.WriteLine(@"[HKEY_LOCAL_MACHINE\SOFTWARE\ODBC\ODBC.INI\ODBC Data Sources]");
            file.WriteLine(@"""BOSREPORTS""=""SQL Server""");
            file.WriteLine(string.Empty);
            file.WriteLine(@"[HKEY_LOCAL_MACHINE\SOFTWARE\ODBC\ODBC.INI\BOSREPORTS]");
            file.WriteLine(@"""Driver""=""C:\\Windows\\system32\\SQLSRV32.dll""");
            file.WriteLine(string.Format(@"""Server""=""{0}""", Servidor.Replace(@"\", @"\\")));
            file.WriteLine(@"""LastUser""=""sa""");
            file.WriteLine(@"""Database""=""Backoffice""");
            file.WriteLine(string.Empty);
            file.WriteLine(@"[HKEY_CURRENT_USER\SOFTWARE\ODBC\ODBC.INI\ODBC Data Sources]");
            file.WriteLine(@"""BOSREPORTS""=""SQL Server""");
            file.WriteLine(string.Empty);
            file.WriteLine(@"[HKEY_CURRENT_USER\SOFTWARE\ODBC\ODBC.INI\BOSREPORTS]");
            file.WriteLine(@"""Driver""=""C:\\Windows\\system32\\SQLSRV32.dll""");
            file.WriteLine(string.Format(@"""Server""=""{0}""", Servidor.Replace(@"\", @"\\")));
            file.WriteLine(@"""LastUser""=""sa""");
            file.WriteLine(@"""Database""=""Backoffice""");
            file.Close();
        }

        public static void CrearDSN(string Servidor, string User)
        {
            System.IO.StreamWriter file = new StreamWriter(Path.Combine(Application.StartupPath, "DSN.reg"));
            file.WriteLine("Windows Registry Editor Version 5.00");
            file.WriteLine(string.Empty);
            file.WriteLine(@"[HKEY_LOCAL_MACHINE\SOFTWARE\ODBC\ODBC.INI\BOSREPORTS]");
            file.WriteLine(@"""Driver""=""C:\\Windows\\system32\\SQLSRV32.dll""");
            file.WriteLine(string.Format(@"""Server""=""{0}""", Servidor.Replace(@"\", @"\\")));
            file.WriteLine(string.Format(@"""LastUser""=""{0}""", User.Replace(@"\", @"\\")));
            file.WriteLine(@"""Database""=""Backoffice""");
            file.WriteLine(string.Empty);
            file.WriteLine(@"[HKEY_LOCAL_MACHINE\SOFTWARE\ODBC\ODBC.INI\ODBC Data Sources]");
            file.WriteLine(@"""BOSREPORTS""=""SQL Server""");
            file.WriteLine(string.Empty);
            file.WriteLine(@"[HKEY_CURRENT_USER\SOFTWARE\ODBC\ODBC.INI\BOSREPORTS]");
            file.WriteLine(@"""Driver""=""C:\\Windows\\system32\\SQLSRV32.dll""");
            file.WriteLine(string.Format(@"""Server""=""{0}""", Servidor.Replace(@"\", @"\\")));
            file.WriteLine(string.Format(@"""LastUser""=""{0}""", User.Replace(@"\", @"\\")));
            file.WriteLine(@"""Database""=""Backoffice""");            
            file.WriteLine(string.Empty);
            file.WriteLine(@"[HKEY_CURRENT_USER\SOFTWARE\ODBC\ODBC.INI\ODBC Data Sources]");
            file.WriteLine(@"""BOSREPORTS""=""SQL Server""");
            file.Close();

            string regPath = Path.Combine(Application.StartupPath, "DSN.reg");
            
            file = new StreamWriter(Path.Combine(Application.StartupPath, "DSN.bat"));
            file.WriteLine("REGEDIT /s /Q " + regPath);
            file.Close();

            string regPathbat = Path.Combine(Application.StartupPath, "DSN.bat");

            if (File.Exists(regPathbat) && File.Exists(regPath))
            {
                System.Diagnostics.Process.Start(regPathbat);
            }
        }
    }
}
