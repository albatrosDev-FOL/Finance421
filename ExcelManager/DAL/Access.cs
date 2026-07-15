using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Data;
using Integra_Base.Integra_Base;

namespace CargaAutomaticaTercerosSaldos.DAL
{
    class Access
    {
        #region "Variables"
        private SqlConnection _con;
        private SqlCommand sqlComm;
        private DataTable dt;
        private DataSet ds;
        private SqlTransaction trans;
        #endregion

        public String ExecProc(string conexion, string nombreProcedimiento, List<ParametrosSQL> ParametrosSQL)
        {
            try
            {
                using (sqlComm = new SqlCommand(nombreProcedimiento, _con, trans))
                {
                    sqlComm.CommandType = CommandType.StoredProcedure;
                    foreach (ParametrosSQL parametro in ParametrosSQL)
                    {
                        sqlComm.Parameters.AddWithValue(parametro.NombreParametro, parametro.TipoParametro).Value = parametro.ValorParametro;
                    }
                    return sqlComm.ExecuteScalar().ToString();
                }
            }
            catch (Exception ex)
            {               
                return "Error DB: " + ex.Message;
            }
        }

        public DataSet ExecProcWithDS (string conexion, string nombreProcedimiento, List<ParametrosSQL> ParametrosSQL)
        {
            DataSet ds = new DataSet();
            DataTable dt = new DataTable();
            dt.Columns.Add("Message", typeof(string));
            
            try
            {                
                using (sqlComm = new SqlCommand(nombreProcedimiento, _con, trans))
                {
                    sqlComm.CommandType = CommandType.StoredProcedure;
                    foreach (ParametrosSQL parametro in ParametrosSQL)
                    {
                        sqlComm.Parameters.AddWithValue(parametro.NombreParametro, parametro.TipoParametro).Value = parametro.ValorParametro;
                    }
                    SqlDataAdapter da = new SqlDataAdapter(sqlComm);
                    da.Fill(ds);
                    return ds;
                }
            }
            catch (Exception ex)
            {                
                dt.Rows.Add("Error DB: " + ex.Message);
                ds.Tables.Add(dt);
                return ds;
            }
        }

        public DataSet ExecProcNoTrans(string conexion, string nombreProcedimiento, List<ParametrosSQL> ParametrosSQL)
        {
            DataSet ds = new DataSet();
            DataTable dt = new DataTable();
            dt.Columns.Add("Message", typeof(string));
            SqlConnection con = new SqlConnection(conexion);

            try
            {
                using (sqlComm = new SqlCommand(nombreProcedimiento, con))
                {
                    sqlComm.CommandType = CommandType.StoredProcedure;
                    foreach (ParametrosSQL parametro in ParametrosSQL)
                    {
                        sqlComm.Parameters.AddWithValue(parametro.NombreParametro, parametro.TipoParametro).Value = parametro.ValorParametro;
                    }
                    SqlDataAdapter da = new SqlDataAdapter(sqlComm);
                    da.Fill(ds);
                    return ds;
                }
            }
            catch (Exception ex)
            {
                dt.Rows.Add("Error DB: " + ex.Message);
                ds.Tables.Add(dt);
                return ds;
            }
        }

        public bool InitTrans(string conexion)
        {
            try
            {
                _con = new SqlConnection(conexion);
                if (_con.State != ConnectionState.Open)
                    _con.Open();

                trans = _con.BeginTransaction(IsolationLevel.ReadCommitted, "TercerosTrans");
                return true;
            }
            catch (Exception)
            {
                return false;
            }

        }

        public bool CommitTrans()
        {
            try
            {
                trans.Commit();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public bool RollBack()
        {
            try
            {
                trans.Rollback("TercerosTrans");
                if (_con.State == ConnectionState.Open)
                    _con.Close();

                return true;
            }
            catch (Exception ex)
            {
                if (trans.Connection != null)
                    throw new Exception("Un error de tipo " + ex.GetType().ToString() + " ocurrio mientras se intentaba realizar roll back de la Transacción.");
                return false;
            }
        }

        public bool CloseCon()
        {
            try
            {
                if (_con.State == ConnectionState.Open)
                    _con.Close();
                return true;
            }
            catch (Exception)
            {
                return false;
            }

        }
    }
}
