using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;

using System.Data;
using System.Linq;
using System.Text;

namespace IntegraUtil
{
    public class ElectronicBillingConex
    {
        private Collection ObjParameters;
        private string MstrUdlFileName = "BackOffice.udl";
        private DB_Component_V2.DataBaseCompV2.clsDbOperation odb = new DB_Component_V2.DataBaseCompV2.clsDbOperation();

            public void AddParameter(String Name, DbType Type, String Value, System.Data.ParameterDirection Direction)
        {
            System.Data.SqlClient.SqlParameter oParam = new System.Data.SqlClient.SqlParameter();
            oParam.ParameterName = Name;
            oParam.DbType = Type;
            oParam.Value = Value;
            oParam.Direction = Direction;
            ObjParameters.Add(oParam);

        }

        public DataSet  loadStatesFE_()
        {
            DataSet ds = new DataSet();
            odb.UDLFile= System.Environment.SystemDirectory + @"\DatabasesConnections\" + MstrUdlFileName;
            ObjParameters = new Collection();
            odb.SPName = "FE_LoadFE_States";
            if (odb.ExecuteSP(ref ObjParameters))
            {
                ds = odb.Dataset;
            }
            else
            {
                throw new System.Exception(odb.ErrorNumber.ToString() + " " + odb.ErrorDescription);
            }
            
            return ds;
        }

        public bool UpdateState(string supplierlogWSid, string state)
        {
            Boolean res;
            odb.UDLFile = System.Environment.SystemDirectory + @"\DatabasesConnections\" + MstrUdlFileName;
            ObjParameters = new Collection();
            AddParameter("@FE_SupplierLogWSID", DbType.Int32, supplierlogWSid, ParameterDirection.Input);
            AddParameter("@Stateid_Supplier", DbType.Int32, state, ParameterDirection.Input);
            odb.SPName = "FE_UpdateDocumentState";
            if (odb.ExecuteSP(ref ObjParameters))
            {
                res = true;
            }
            else
            {
                throw new System.Exception(odb.ErrorNumber.ToString() + " " + odb.ErrorDescription);
            }

            return res;
        }
        public DataSet LoadStateDocuments(int typeDoc, int travelid, DateTime initdate, DateTime findate)
        {
            DataSet ds = new DataSet();
            odb.UDLFile = System.Environment.SystemDirectory + @"\DatabasesConnections\" + MstrUdlFileName;
          
           
            ObjParameters = new Collection();
            AddParameter("@TipoComprobante", DbType.Int16, typeDoc.ToString(), ParameterDirection.Input);
            AddParameter("@travelid", DbType.Int32, travelid.ToString(), ParameterDirection.Input);
            AddParameter("@initdate", DbType.Date, initdate.Date.ToShortDateString(), ParameterDirection.Input);
            AddParameter("@findate", DbType.Date, findate.Date.ToShortDateString(), ParameterDirection.Input);
            odb.SPName = "FE_LoadStateToDocument";

            if (odb.ExecuteSP(ref ObjParameters))
            {
                ds = odb.Dataset;
            }
            else
            {
                throw new System.Exception(odb.ErrorNumber.ToString() + " " + odb.ErrorDescription);
            }
            return ds;
        }


        public DataSet loadStatesUpdate(int typeDoc, DateTime ini, DateTime final)
        {
            DataSet res = new DataSet();
            odb.UDLFile = System.Environment.SystemDirectory + @"\DatabasesConnections\" + MstrUdlFileName;
            ObjParameters = new Collection();
            AddParameter("@TipoComprobante", DbType.Int32, typeDoc.ToString(), ParameterDirection.Input);
            AddParameter("@fechain", DbType.DateTime, ini.ToShortDateString(), ParameterDirection.Input);
            AddParameter("@fechafin", DbType.DateTime, final.ToShortDateString(), ParameterDirection.Input);
            odb.SPName = "FE_LoadDocumentStates";
            if (odb.ExecuteSP(ref ObjParameters))
            {
                res = odb.Dataset;
            }
            else
            {
                throw new System.Exception(odb.ErrorNumber.ToString() + " " + odb.ErrorDescription);
            }
            return res;

        }

        
    }
}
