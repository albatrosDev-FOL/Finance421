using IntegraExecDAL;
using IntegraTypes.Mercado;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Linq;
using System.Text;
using System.Xml;

namespace IntegraElectronicBilling
{
    public class ElectronicBillingAlkosto:ElectronicBilling
    {
        public override Response ConsultStates()
        {
            throw new NotImplementedException();
        }



        #region Metodos EB
        /// <summary>
        /// Genera el CUFE de una factura de alkosto
        /// </summary>
        /// <param name="InvoiceID"></param>
        /// <param name="numberInvoice"></param>
        /// <param name="idProveedor"></param>
        /// <param name="nameSpaceDoc"></param>
        /// <param name="nameRoot"></param>
        /// <param name="prefijo"></param>
        /// <param name="nameSpaceRoot"></param>
        /// <returns></returns>
        public override string GenerateCUFEInvoice(DB_Component_V2.DataBaseCompV2.clsDbOperation odb)
        {
            DataSet dsXML;
            XmlDocument xmlInvoice;
            String nameSpaceUrlAlkosto = "";
            int nameSpaceRootAlkosto = 1;
            int timeOut = 5;
            IntegraUtil.ElectronicBillingXMLAlkosto objXMLAlkosto = new IntegraUtil.ElectronicBillingXMLAlkosto();
            //DB_Component_V2.DataBaseCompV2.clsDbOperation odb = new DB_Component_V2.DataBaseCompV2.clsDbOperation();
            try
            {

                //odb.UDLFile = System.Environment.SystemDirectory + @"\DatabasesConnections\" + MstrUdlFileName;
                odb.SPName = "FE_loadInfoInvoiceXMLAlkosto";
                odb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset;
                ObjParameters = new Collection();

                AddParameter("@InvoiceId", DbType.Int32, DocumentId.ToString(), ParameterDirection.Input);

                if (odb.ExecuteSP_Tx_Result(ref ObjParameters,false ))
                {
                    dsXML = odb.Dataset;
                }
                else
                {
                    throw new System.Exception(odb.ErrorNumber.ToString() + " " + odb.ErrorDescription);
                }

                if(System.Configuration.ConfigurationSettings.AppSettings.AllKeys.Contains("TimeOutAlkosto"))
                {
                    timeOut = Convert.ToInt32(System.Configuration.ConfigurationSettings.AppSettings["TimeOutAlkosto"]);
                }
                else
                {
                    timeOut = 5;
                }
                xmlInvoice = objXMLAlkosto.ObtenerXML(NameRoot, Prefijo, NameSpaceDoc, dsXML, NameSpaceRoot);
                WebServiceSupplierEB.ClientWS GetCufe = new WebServiceSupplierEB.ClientWS();
                Cufe = GetCufe.CreateCUFEWS(NumberDocument , xmlInvoice, 2, timeOut);
                return Cufe;
                //return "";
            }
            catch (Exception ex)
            {
                throw ex;
            }
            
        }

        /// <summary>
        /// Genera el CUFE de una factura de alkosto
        /// </summary>
        /// <param name="InvoiceID"></param>
        /// <param name="numberInvoice"></param>
        /// <param name="idProveedor"></param>
        /// <param name="nameSpaceDoc"></param>
        /// <param name="nameRoot"></param>
        /// <param name="prefijo"></param>
        /// <param name="nameSpaceRoot"></param>
        /// <returns></returns>
        public override string GenerateCUFEDocSupport(DB_Component_V2.DataBaseCompV2.clsDbOperation odb)
        {
            DataSet dsXML;
            XmlDocument xmlInvoice;
            String nameSpaceUrlAlkosto = "";
            int nameSpaceRootAlkosto = 1;
            int timeOut = 5;
            IntegraUtil.ElectronicBillingXMLAlkosto objXMLAlkosto = new IntegraUtil.ElectronicBillingXMLAlkosto();
            //DB_Component_V2.DataBaseCompV2.clsDbOperation odb = new DB_Component_V2.DataBaseCompV2.clsDbOperation();
            try
            {

                //odb.UDLFile = System.Environment.SystemDirectory + @"\DatabasesConnections\" + MstrUdlFileName;
                odb.SPName = "FE_loadInfoDocSupportXML";
                odb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset;
                ObjParameters = new Collection();

                AddParameter("@InvoiceId", DbType.Int32, DocumentId.ToString(), ParameterDirection.Input);

                if (odb.ExecuteSP_Tx_Result(ref ObjParameters, false))
                {
                    dsXML = odb.Dataset;
                }
                else
                {
                    throw new System.Exception(odb.ErrorNumber.ToString() + " " + odb.ErrorDescription);
                }

                if (System.Configuration.ConfigurationSettings.AppSettings.AllKeys.Contains("TimeOutAlkosto"))
                {
                    timeOut = Convert.ToInt32(System.Configuration.ConfigurationSettings.AppSettings["TimeOutAlkosto"]);
                }
                else
                {
                    timeOut = 5;
                }
                xmlInvoice = objXMLAlkosto.ObtenerXML(NameRoot, Prefijo, NameSpaceDoc, dsXML, NameSpaceRoot);
                WebServiceSupplierEB.ClientWS GetCufe = new WebServiceSupplierEB.ClientWS();
                Cufe = GetCufe.CreateCUFEWS(NumberDocument, xmlInvoice, 2, timeOut);
                return Cufe;
                //return "";
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }



        /// <summary>
        /// Genera el CUFE de una factura de alkosto
        /// </summary>
        /// <param name="InvoiceID"></param>
        /// <param name="numberInvoice"></param>
        /// <param name="idProveedor"></param>
        /// <param name="nameSpaceDoc"></param>
        /// <param name="nameRoot"></param>
        /// <param name="prefijo"></param>
        /// <param name="nameSpaceRoot"></param>
        /// <returns></returns>
        public override string GenerateCUFENote(DB_Component_V2.DataBaseCompV2.clsDbOperation odb)
        {
            DataSet dsXML;
            XmlDocument xmlNote;
            String nameSpaceUrlAlkosto = "";
            int nameSpaceRootAlkosto = 1;
            IntegraUtil.ElectronicBillingXMLAlkosto objXMLAlkosto = new IntegraUtil.ElectronicBillingXMLAlkosto();
            int timeOut = 5;
            //DB_Component_V2.DataBaseCompV2.clsDbOperation odb = new DB_Component_V2.DataBaseCompV2.clsDbOperation();
            try
            {

                //odb.UDLFile = System.Environment.SystemDirectory + @"\DatabasesConnections\" + MstrUdlFileName;
                odb.SPName = "FE_loadInfoDCNoteXMLAlkosto";
                odb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset;
                ObjParameters = new Collection();

                AddParameter("@NoteId", DbType.Int32, DocumentId.ToString(), ParameterDirection.Input);

                if (odb.ExecuteSP_Tx_Result (ref ObjParameters,false))
                {
                    dsXML = odb.Dataset;
                }
                else
                {
                    throw new System.Exception(odb.ErrorNumber.ToString() + " " + odb.ErrorDescription);
                }
                if (System.Configuration.ConfigurationSettings.AppSettings.AllKeys.Contains("TimeOutAlkosto"))
                {
                    timeOut = Convert.ToInt32(System.Configuration.ConfigurationSettings.AppSettings["TimeOutAlkosto"]);
                }
                else
                {
                    timeOut = 5;
                }
                xmlNote = objXMLAlkosto.ObtenerXML(NameRoot, Prefijo, NameSpaceDoc, dsXML, NameSpaceRoot);
                WebServiceSupplierEB.ClientWS GetCufe = new WebServiceSupplierEB.ClientWS();
                Cufe= GetCufe.CreateCUFEWS(NumberDocument , xmlNote, 7, timeOut);
                return Cufe;
                //return "";
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        public override string GenerateCUFENoteDocumentSupport() { return ""; }
        public override string GenerateCUFENoteDocumentSupport(DB_Component_V2.DataBaseCompV2.clsDbOperation odb) { return "";  }

        /// <summary>
        /// Genera el CUFE de una factura de alkosto
        /// </summary>
        /// <param name="InvoiceID"></param>
        /// <param name="numberInvoice"></param>
        /// <param name="idProveedor"></param>
        /// <param name="nameSpaceDoc"></param>
        /// <param name="nameRoot"></param>
        /// <param name="prefijo"></param>
        /// <param name="nameSpaceRoot"></param>
        /// <returns></returns>
        public override string GenerateCUFEInvoice()
        {
            DataSet dsXML;
            XmlDocument xmlInvoice;
            String nameSpaceUrlAlkosto = "";
            int nameSpaceRootAlkosto = 1;
            int timeOut = 5;
            IntegraUtil.ElectronicBillingXMLAlkosto objXMLAlkosto = new IntegraUtil.ElectronicBillingXMLAlkosto();
            DB_Component_V2.DataBaseCompV2.clsDbOperation odb = new DB_Component_V2.DataBaseCompV2.clsDbOperation();
            try
            {

                odb.UDLFile = System.Environment.SystemDirectory + @"\DatabasesConnections\" + MstrUdlFileName;
                odb.SPName = "FE_loadInfoInvoiceXMLAlkosto";
                odb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset;
                ObjParameters = new Collection();

                AddParameter("@InvoiceId", DbType.Int32, DocumentId.ToString(), ParameterDirection.Input);

                if (odb.ExecuteSP(ref ObjParameters))
                {
                    dsXML = odb.Dataset;
                }
                else
                {
                    throw new System.Exception(odb.ErrorNumber.ToString() + " " + odb.ErrorDescription);
                }

                if (System.Configuration.ConfigurationSettings.AppSettings.AllKeys.Contains("TimeOutAlkosto"))
                {
                    timeOut = Convert.ToInt32(System.Configuration.ConfigurationSettings.AppSettings["TimeOutAlkosto"]);
                }
                else
                {
                    timeOut = 5;
                }
                xmlInvoice = objXMLAlkosto.ObtenerXML(NameRoot, Prefijo, NameSpaceDoc, dsXML, NameSpaceRoot);
                WebServiceSupplierEB.ClientWS GetCufe = new WebServiceSupplierEB.ClientWS();
                Cufe = GetCufe.CreateCUFEWS(NumberDocument, xmlInvoice, 2, timeOut);
                return Cufe;
                //return "";
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        /// <summary>
        /// Genera el CUFE de una factura de alkosto
        /// </summary>
        /// <param name="InvoiceID"></param>
        /// <param name="numberInvoice"></param>
        /// <param name="idProveedor"></param>
        /// <param name="nameSpaceDoc"></param>
        /// <param name="nameRoot"></param>
        /// <param name="prefijo"></param>
        /// <param name="nameSpaceRoot"></param>
        /// <returns></returns>
        public override string GenerateCUFENote()
        {
            DataSet dsXML;
            XmlDocument xmlNote;
            String nameSpaceUrlAlkosto = "";
            int nameSpaceRootAlkosto = 1;
            IntegraUtil.ElectronicBillingXMLAlkosto objXMLAlkosto = new IntegraUtil.ElectronicBillingXMLAlkosto();
            int timeOut = 5;
            DB_Component_V2.DataBaseCompV2.clsDbOperation odb = new DB_Component_V2.DataBaseCompV2.clsDbOperation();
            try
            {

                odb.UDLFile = System.Environment.SystemDirectory + @"\DatabasesConnections\" + MstrUdlFileName;
                odb.SPName = "FE_loadInfoDCNoteXMLAlkosto";
                odb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset;
                ObjParameters = new Collection();

                AddParameter("@NoteId", DbType.Int32, DocumentId.ToString(), ParameterDirection.Input);

                if (odb.ExecuteSP(ref ObjParameters))
                {
                    dsXML = odb.Dataset;
                }
                else
                {
                    throw new System.Exception(odb.ErrorNumber.ToString() + " " + odb.ErrorDescription);
                }
                if (System.Configuration.ConfigurationSettings.AppSettings.AllKeys.Contains("TimeOutAlkosto"))
                {
                    timeOut = Convert.ToInt32(System.Configuration.ConfigurationSettings.AppSettings["TimeOutAlkosto"]);
                }
                else
                {
                    timeOut = 5;
                }
                xmlNote = objXMLAlkosto.ObtenerXML(NameRoot, Prefijo, NameSpaceDoc, dsXML, NameSpaceRoot);
                WebServiceSupplierEB.ClientWS GetCufe = new WebServiceSupplierEB.ClientWS();
                Cufe = GetCufe.CreateCUFEWS(NumberDocument, xmlNote, 7, timeOut);
                return Cufe;
                //return "";
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }



        public override Boolean SendGraphicRepresentation(int type, byte[] archivo,bool generate)
        {
            return true;
        }

        public override bool SendGraphicRepresentation(int type, byte[] archivo, bool generate, bool isInvoice)
        {
            throw new NotImplementedException();
        }
        #endregion

    }
}
