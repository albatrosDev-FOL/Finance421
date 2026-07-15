using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Integra_Base.Integra_Base;
using System.IO;
using System.Windows.Forms;
using System.Drawing;
using System.Text;
using System.Collections;
using Billing;
using System.Data;
using System.Collections.Generic;
using Microsoft.VisualBasic;

namespace UnitTestEB
{
    [TestClass]
    public class UnitTest1
    {
        [TestMethod]
        public void TestMethod1()
        {
         
                QRCode code = new QRCode();
                string res = string.Empty;
                string cufe = string.Empty;
                code.InvoiceNumber = "421161";
                code.DateInvoice = "20180223101539";
                code.Cufe= "96a3674f011054a4cff90d2ed05c8fcebd2e1cef";
          
                byte[] bytes2 = new byte[0];
                string img = code.GetCodeQR();
          


                DataSet ds = new DataSet();
                
                byte[] bytes1 = new byte[0];
               

                ds = LoadQRCode(298248);
                string s1 = string.Empty;
                s1 = ds.Tables[0].Rows[0]["QRCode"].ToString();
                Assert.IsTrue(img.Equals(s1));



               
            
           
            
        }
        [TestMethod]
        public void Test2()
        {
            Encriptar enc = new Encriptar();
            string prueba=enc.EncriptarSHA1("230010;20180226170842;4345354.00;01;825617.00;02;0.00;03;0.00;5170971.00;860500506;13;72048220;FC8EAC422EBA16E22FFD8C6F94B3F40A6E38162C");
            

        }

        private DataSet LoadQRCode(int v)
        {
            System.Data.SqlClient.SqlParameter oParam = new System.Data.SqlClient.SqlParameter();
            oParam.ParameterName = "@invoiceid";
            oParam.DbType = DbType.Int32;
            oParam.Value = v;
            oParam.Direction = ParameterDirection.Input;
            Collection col = new Collection();
            col.Add(oParam);

            DB_Component_V2.DataBaseCompV2.clsDbOperation con = new DB_Component_V2.DataBaseCompV2.clsDbOperation();
            con.UDLFile = System.Environment.SystemDirectory + @"\DatabasesConnections\" + "BackOffice.udl";
            con.SPName = "FE_LoadQrCode";
            con.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset;
            con.ExecuteSP(ref col);
            DataSet res= con.Dataset;
            con = null;
            return res;
        }
    }
}
