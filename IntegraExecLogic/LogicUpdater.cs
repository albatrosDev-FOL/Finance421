using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Reflection;
using System.Diagnostics;
using IntegraExecDAL;
using System.Windows;
using Microsoft.VisualBasic.FileIO;
using Ionic.Zip;
using System.Data;
using System.Windows.Forms;
using System.IO;
using System.Configuration;
using System.Xml.Linq;
using System.Xml;

namespace IntegraExecLogic
{
    public class LogicUpdater
    {
        
        public string GetVersionToupdate()
        {
            
            DataSet result = new DataSet();
            
            string versionToUpdate = "";
            try
            {
                SqlServerHelper objDatabase = new SqlServerHelper("Conex_Aut");
                
               
                result = objDatabase.ConsultarSinParametrosSP("IU_LoadVersionNow");
                if (result.Tables[0].Rows.Count>0)
                    versionToUpdate = result.Tables[0].Rows[0]["name"].ToString();
            }
            catch(Exception ex)
            {
                throw new Exception("Error al validar version en base de datos sp - IU_LoadVersionNow: " + ex.Message);
                
                
            }
            return versionToUpdate;
            
        }

        public string getNameVersionToUpdate()
        {
            DataSet result = new DataSet();
            string VersionToUpdate1 = "";
            SqlServerHelper objDatabase = new SqlServerHelper("Conex_Aut");
            Dictionary<string, object> dictionary = new Dictionary<string, object>();
            dictionary.Add("@app", 1);
            result = objDatabase.ConsultarSP("IU_LoadVersionName", dictionary);
            if (result.Tables[0].Rows.Count > 0)
                VersionToUpdate1 = result.Tables[0].Rows[0]["NameVersion"].ToString();
            return VersionToUpdate1;
        }

        public DataSet GetDataIntegra(string verToUpdate)
        {
            DataSet result = new DataSet();
            Dictionary<string, object> dictionary = new Dictionary<string, object>();
            SqlServerHelper objDatabase = new SqlServerHelper("Conex_Aut");
            dictionary.Add("@name", verToUpdate);
            dictionary.Add("@IUSuiteElementID", 1);
            result = objDatabase.ConsultarSP("IU_LoadObjectsLastVersion", dictionary);
            return result;
        }

        public void UpdateTableFiles()
        {
            DataSet result = new DataSet();
            Dictionary<string, object> dictionary = new Dictionary<string, object>();
            SqlServerHelper objDatabase = new SqlServerHelper("Conex_Aut");
            dictionary.Add("@app", 1);
            dictionary.Add("@state", 1);
            objDatabase.EjecutarSP("IU_UpdateFiles", dictionary);

        }

        public bool MoveDirectory(string pathBinaryData, string target)
        {
            bool res = false;
            
            FileSystem.MoveDirectory(pathBinaryData, target,true);
            res = true;

            return res;
        }

        public string GetValueAppSetting(string key)
        {
            string value = "";
            if(ConfigurationManager.AppSettings[key] != null)
                value = ConfigurationManager.AppSettings[key].ToString();
            return value;
        }

        public void CompressPackage(string directory)
        {
           
            using (ZipFile zip = new ZipFile())
            {
                zip.AddDirectory(directory);
                zip.Save(directory + ".zip");
            }

        }

        public void CopyDirectory(string sourcePath, string targetPath)
        {
            
                FileSystem.CreateDirectory(targetPath);
                FileSystem.CopyDirectory(sourcePath, targetPath, true);
            
        }

        

        public void DeleteFiles(List<string> listFiles)
        {
            foreach (string file in listFiles)
            {
               
                CleanOneFile(file);

            }
        }

        public void UpdateReports(List <string> originalReports)
        {
            SqlServerHelper objDatabase = new SqlServerHelper("Conex_Bos");
            try
            {
                
                foreach (string nameReport in originalReports)
                {
                    Dictionary<string, object> dictionary = new Dictionary<string, object>();
                    dictionary.Add("@path", "/CustomReports");
                    dictionary.Add("@reportName", nameReport);
                    objDatabase.EjecutarSP("IU_UpdateReportFormats", dictionary);

                }
            }
            catch(Exception ex)
            {
                throw new Exception("Error actualizando reportes en base de datos: " + ex.Message);
            }

            
        }

        public void UpdateAppConfig(string OldFileAppconfig, string NewFileApppconfig,string descendantElement)
        {
            XDocument WebConfig = XDocument.Load(OldFileAppconfig);
            WebConfig = XDocument.Parse(WebConfig.ToString());
            XDocument xd = XDocument.Parse(WebConfig.ToString());
            XElement xelement = XElement.Load(OldFileAppconfig);
            IEnumerable<XElement> appConfig = xelement.Elements();

            AppSettings objApp;

            List<AppSettings> objListApp = new List<AppSettings>();

            foreach (XElement appset in xd.Descendants("configuration").Descendants(descendantElement).Elements())
            {
                objApp = new AppSettings();
                objApp.Mstrname = appset.FirstAttribute.Value.ToString();
                if(objApp.Mstrname.Equals("PathDlls") || objApp.Mstrname.Equals("PathReports") || objApp.Mstrname.Equals("PathReportsShorts"))
                    objApp.Mstrvalue = getPath(objApp.Mstrname, NewFileApppconfig);
                else
                    objApp.Mstrvalue = appset.LastAttribute.Value;
                objListApp.Add(objApp);
            }

            WebConfig = null;
            xd = null;
            xelement = null;
            XDocument WebConfig1 = XDocument.Load(NewFileApppconfig);
            WebConfig1 = XDocument.Parse(WebConfig1.ToString());
            XDocument xd1 = XDocument.Parse(WebConfig1.ToString());
            XElement xelement1 = XElement.Load(NewFileApppconfig);
            IEnumerable<XElement> appConfig1 = xelement1.Elements();
            
            foreach (AppSettings objAppS in objListApp)
            {
                string appName = objAppS.Mstrname;
                string appvalue = objAppS.Mstrvalue;

                foreach (XElement appset in xd1.Descendants("configuration").Descendants(descendantElement).Elements())
                {
                    
                    if (appset.FirstAttribute.Value.ToString().ToUpper() == appName.ToUpper())
                    {
                        appset.LastAttribute.Value = appvalue;
                        
                    }
                }
            }

            /*Se agrega nuevo valor de version anterior*/
            if (OldFileAppconfig.Contains(@"\IntegraMenu.exe") && descendantElement.Equals("appSettings"))
            {
                XAttribute key = new XAttribute("key", "OldVersionIntegra");
                XAttribute value = new XAttribute("value", GetVersionNow());
                addNodeAppsettings(key,value,xd1);
               
            }

            System.Xml.XmlDocument xdoc = new XmlDocument();
            xdoc= this.ToXmlDocument(xd1);
            xdoc.Save(NewFileApppconfig);
            WebConfig1 = null;
            xd1 = null;
            xelement1 = null;
        }

        private void addNodeAppsettings(XAttribute key, XAttribute value, XDocument xd1)
        {
           
            XElement elementValue = new XElement("add", key, value);
            xd1.Descendants("configuration").Descendants("appSettings").FirstOrDefault().Add(elementValue);
        }

        private string getPath(string mstrname,string newFile)
        {
            string res = "";
            switch (mstrname)
            {
                case "PathDlls":
                    
                    res = GetParentDirectory(newFile);
                    break;
                case "PathReports":
                    res = GetParentDirectory(newFile) + @"\Reports";
                    break;
                case "PathReportsShorts":
                    res = GetParentDirectory(newFile);
                    break;
            }
            return res;

        }

        private System.Xml.XmlDocument ToXmlDocument(XDocument xDocument)
        {
            System.Xml.XmlDocument xmlDocument = new System.Xml.XmlDocument();

            XmlReader xmlReader = xDocument.CreateReader();
            xmlDocument.Load(xmlReader);

            return xmlDocument;
        }

        public string GetParentDirectory(string path)
        {
            return FileSystem.GetParentPath(path);
        }

        public DataSet GetCustomReportsPaths()
        {
            DataSet result = new DataSet();
            SqlServerHelper objDatabase = new SqlServerHelper("Conex_Bos");
            result = objDatabase.ConsultarSinParametrosSP("IU_LoadCustomReports");
            return result;
        }

        public void CopyFiles(string sourcePathFile, string targetPathFile)
        {
            if(FileSystem.FileExists(sourcePathFile))
                FileSystem.CopyFile(sourcePathFile, targetPathFile,true);
        }

        public void CreateDirectory(string path)
        {
            try
            {
                FileSystem.CreateDirectory(path);
            }
            catch (Exception ex)
            {
                throw new Exception("Error Creando Directorio: " + path + " | " + ex.Message);
            }
           
        }

        public string GetVersionNow()
        {
            string versionNow = "";
            Assembly assembly = Assembly.LoadFile(Application.StartupPath + @"\IntegraMenu.exe");
            FileVersionInfo fvi = FileVersionInfo.GetVersionInfo(assembly.Location);
            versionNow = fvi.ProductName;
            return versionNow;
        }

        public void CleanFiles(string path)
        {
                CleanDirectory(path);
                CleanOneFile(path + ".zip");
        }

        public void CleanDirectory(string path)
        {
            if (FileSystem.DirectoryExists(path))
                FileSystem.DeleteDirectory(path, DeleteDirectoryOption.DeleteAllContents);
        }

        public void CleanOneFile(string file)
        {
            if(FileSystem.FileExists(file))
                FileSystem.DeleteFile(file);
        }

        public bool Deserialize(DataSet binaryDS, string pathBinaryData)
        {
            bool isdeserialize = false;
            DataSet ds = new DataSet();
            string path = "";
            ds = binaryDS;
            byte[] res;
            try
            {
                if (ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0)
                {
                    res = (byte[])ds.Tables[0].Rows[0]["ObjectBinary"];
                    path = pathBinaryData + ".zip";
                    using (FileStream fs = new FileStream(path, FileMode.Create, FileAccess.Write))
                        fs.Write(res, 0, res.Length);
                    isdeserialize = true;
                }
            }
            catch (Exception ex)
            {
                
                throw new Exception("Error Deserializando achivos en BD: " + ex.Message);
                
            }
            return isdeserialize;

        }
        public bool Decompresspackage(string filename, string TargetDirectory)
        {
            bool successful = false;
            try
            {
                ZipFile zip = new ZipFile();

                using (Ionic.Zip.ZipFile zip1 = Ionic.Zip.ZipFile.Read(filename))
                {
                    zip1.ExtractAll(TargetDirectory, Ionic.Zip.ExtractExistingFileAction.OverwriteSilently);

                }
                successful = true;
            }
          
            catch (Exception ex)
            {
                
                throw new Exception("Error descomprimiendo archivo de BD: (" + ex.Message + "). Por favor comuníquese con el equipo de soporte.");
                
               
            }
            return successful;
        }
    }
}
