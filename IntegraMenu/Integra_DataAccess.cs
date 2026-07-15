using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using Microsoft.VisualBasic;

namespace IntegraMenu
{
    internal class Integra_DataAccess
    {
        DB_Component_V2.DataBaseCompV2.clsConnection odbC;
        DB_Component_V2.DataBaseCompV2.clsDbOperation odb;
        Collection oParams = new Collection();

        #region Properties

        private string _SPName = string.Empty;
        private DataSet _Result;

        internal DataSet Result
        {
            get { return _Result; }
            set { _Result = value; }
        }

        internal string SPName
        {
            get { return _SPName; }
            set { _SPName = value; }
        }

        #endregion

        internal Integra_DataAccess()
        {
            try
            {


                odb = new DB_Component_V2.DataBaseCompV2.clsDbOperation();
                odbC = new DB_Component_V2.DataBaseCompV2.clsConnection();
                //odb.UDLFile = System.Environment.SystemDirectory + @"\databasesConnections\" +"Backoffice.udl";
                //odb.ConnectionString = @"Data Source=BOGDRGONZALEZ\SQL2012; Initial Catalog=Autenticacion; User Id=sa; Password=SQL2012.;";
                //odb.OpenCx_Tx();



                odb.UDLFile = "Backoffice.udl";
                Integra_Base.Integra_Base.Encriptar objEncriop = new Integra_Base.Integra_Base.Encriptar();
                odb.ConnectionString = objEncriop.DesEncriptarCadena(System.Configuration.ConfigurationManager.AppSettings["ConexAut"].ToString());
                //@"Data Source=BOGDRGONZALEZ\SQL2012; Initial Catalog=Autenticacion; User Id=sa; Password=SQL2012.;";
                odb.OpenCx_Tx();




                odb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset;
            }
            catch (Exception)
            {

                throw;
            }
        }

        private void ExecuteSP()
        {
            try
            {
                odb.SPName = SPName;
                odb.ExecuteSP(ref oParams);
                _Result = odb.Dataset;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void AddParameter(DbType Type, string Name, object Value)
        {
            SqlParameter oParam = new SqlParameter(Name, Value);
            oParam.DbType = Type;
            oParams.Add(oParam);
        }


        internal void LoadMenu(string Login, string AppName)
        {
            try
            {
                _SPName = "SP_LIST_PERMISSION";
                AddParameter(DbType.String, "@LOGIN", Login);
                AddParameter(DbType.String, "@APPNAME", AppName);
                ExecuteSP();

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }



        /// <summary>
        /// 
        /// </summary>
        /// <param name="InvoiceId"></param>
        //internal string InsertDocTraceInfo(SRI_XMLResponse Response, int SendType)
        //{
        //    try
        //    {
        //        odb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery;
        //        if (SendType == 1)
        //        {
        //            SPName = "InsertSRIDocumentTrace";
        //            AddParameter(DbType.Int32, "@IdDocumento", Response.IdDocument);
        //            AddParameter(DbType.Int32, "@IdTipoDocumento", Response.IdDocumentType);
        //            AddParameter(DbType.String, "@ClaveAcceso", Response.Vouchers.AccessKey);
        //            AddParameter(DbType.Int32, "@IdEstadoDoc", Response.Status);
        //            AddParameter(DbType.Int32, "@CodigoError", Response.Vouchers.Messages.Id);
        //            AddParameter(DbType.String, "@Descripcion", Response.Vouchers.Messages.AditionalInfo);
        //            AddParameter(DbType.String, "@Motivo", Response.Vouchers.Messages.Message);
        //            AddParameter(DbType.Xml, "@XML", Response.XMLCont);
        //        }
        //        else if (SendType == 2)
        //        {
        //            SPName = "UpdateSRIDocumentTrace";
        //            AddParameter(DbType.Int32, "@IdDoc", Response.IdDocument);
        //            AddParameter(DbType.Int32, "@IdEstadoDoc", Response.Status);
        //            AddParameter(DbType.Int32, "@CodigoError", Response.Vouchers.Messages.Id);
        //            AddParameter(DbType.String, "@Descripcion", Response.Vouchers.Messages.AditionalInfo);
        //            AddParameter(DbType.String, "@Motivo", Response.Vouchers.Messages.Message);
        //        }
        //        else
        //        {
        //            SPName = "UpdateSRIDocumentValidation";
        //            AddParameter(DbType.Int32, "@IdDoc", Response.IdDocument);
        //            AddParameter(DbType.Int32, "@IdEstadoDoc", Response.Status);
        //            AddParameter(DbType.Int32, "@CodigoError", Response.Vouchers.Messages.Id);
        //            AddParameter(DbType.String, "@Descripcion", Response.Vouchers.Messages.AditionalInfo);
        //            AddParameter(DbType.String, "@Motivo", Response.Vouchers.Messages.Message);
        //            AddParameter(DbType.String, "@AuthKey", Response.Vouchers.AuthKey);    

        //        }
        //        ExecuteSP();

        //        return !string.IsNullOrEmpty(odb.ErrorDescription) ? odb.ErrorDescription : string.Empty;
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}
    }
}