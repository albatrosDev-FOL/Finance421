using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CargaAutomaticaTercerosSaldos.DAL;
using CargaAutomaticaTercerosSaldos.Entidades;
using LinqToExcel;
using System.Globalization;
using System.Data;
using System.Text.RegularExpressions;

namespace CargaAutomaticaTercerosSaldos
{
    public static class CargaAutomaticaSaldos
    {
        private static Access ac;
        private static ParametrosSQL prm;
        private static string conexion;
        private static bool contabilidad;
        private static bool cartera;
        private static bool depositos;
        private static List<Contabilidad> ContabilidadL = new List<Contabilidad>();
        private static List<Cartera> CarteraL = new List<Cartera>();
        private static List<Deposito> DepositosL = new List<Deposito>();
        private static Integra_Base.Integra_Base.Encriptar objEncriop = new Integra_Base.Integra_Base.Encriptar();
        private static List<KeyValuePair<string, int>> result;
        private static string ErrorMessage;




        public static List<KeyValuePair<string, int>> Start(string con, string excelPath, bool cont, bool cart, bool depo)
        {
            result = new List<KeyValuePair<string, int>>();
            conexion = objEncriop.DesEncriptarCadena(con);
            var excelFile = new ExcelQueryFactory(excelPath);
            var hojas = excelFile.GetWorksheetNames();
            var ValidateState = from cell in excelFile.WorksheetNoHeader("Listas") select cell;
            contabilidad = cont;
            cartera = cart;
            depositos = depo;
            foreach (var hoja in hojas)
            {
                switch (hoja)
                {
                    case "Contabilidad":
                        if (!cont)
                            break;

                        if (ValidateState.ToList().ElementAt(21).ElementAt(2).Value.ToString() != "*")
                        {
                            result.Add(new KeyValuePair<string, int>("La hoja 'Contabilidad' no ha sido validada!" + Environment.NewLine + "Por favor vaya a la plantilla, valide la hoja, guarde el archivo y vuelva a subirlo.", -1));
                            return result;
                        }

                        var saldosCont = from row in excelFile.Worksheet("Contabilidad") select row;
                        foreach (var item in saldosCont)
                        {
                            if (item["*Cuenta Contable"].Value.ToString() != string.Empty)
                            {
                                try
                                {


                                    Contabilidad sc = new Contabilidad();
                                    sc.CuentaContable = item["*Cuenta Contable"].Value.ToString();
                                    sc.Tercero = item["Tercero"].Value.ToString();
                                    sc.CentroCosto = item["Centro de Costo"].Value.ToString();
                                    sc.Credito = Convert.ToDecimal(string.IsNullOrEmpty(item["Monto Crédito"].Value.ToString()) ? "0.0" : item["Monto Crédito"].Value.ToString());
                                    sc.Debito = Convert.ToDecimal(string.IsNullOrEmpty(item["Monto Débito"].Value.ToString()) ? "0.0" : item["Monto Débito"].Value.ToString());
                                    sc.Fecha = Convert.ToDateTime(string.IsNullOrEmpty(item["*Fecha (dd/mm/aaaa)"].Value.ToString()) ? null : item["*Fecha (dd/mm/aaaa)"].Value.ToString());

                                    string valNature = sc.Credito == 0 ? "D" : "C";
                                    int resultNature = CheckValueCreDebOkByAccount(item["*Cuenta Contable"].Value.ToString(), valNature);

                                    if (resultNature == 0)
                                    {
                                        result.Add(new KeyValuePair<string, int>("El valor ingresado para la cuenta: '" + item["*Cuenta Contable"].Value.ToString() + "', no corresponde a su naturaleza. Verifique la hoja excel", -1));
                                        return result;
                                    }
                                    else if (resultNature == -1)
                                        return result;

                                    ContabilidadL.Add(sc);
                                }
                                catch (Exception ex)
                                {

                                    throw;
                                }
                            }
                            else
                                break;
                        }
                        break;

                    case "Cartera":
                        if (!cart)
                            break;

                        if (ValidateState.ToList().ElementAt(22).ElementAt(2).Value.ToString() != "*")
                        {
                            result.Add(new KeyValuePair<string, int>("La hoja 'Cartera' no ha sido validada!" + Environment.NewLine + "Por favor vaya a la plantilla, valide la hoja, guarde el archivo y vuelva a subirlo.", -1));
                            return result;
                        }

                        var saldosCart = from row in excelFile.Worksheet("Cartera") select row;
                        foreach (var item in saldosCart)
                        {
                            if (item["*Número"].Value.ToString() != string.Empty)
                            {
                                Cartera cr = new Cartera();
                                cr.Numero = item["*Número"].Value.ToString();
                                //cr.Fecha = DateTime.ParseExact(item["*Fecha (dd/mm/aaaa)"].Value.ToString(), "dd/MM/yyyy", CultureInfo.InvariantCulture);
                                cr.Fecha = Convert.ToDateTime(item["*Fecha (dd/mm/aaaa)"].Value.ToString());
                                cr.FechaVencimiento = Convert.ToDateTime(item["*Fecha Vencimiento (dd/mm/aaaa)"].Value.ToString());
                                cr.Moneda = item["*Moneda"].Value.ToString();
                                cr.TRM = Convert.ToDecimal(item["*TRM"].Value.ToString());
                                cr.Valor = Convert.ToDecimal(item["*Valor  Total"].Value.ToString());
                                cr.cliente = item["*Cliente"].Value.ToString();
                                cr.Sucursal = Convert.ToInt32(item["*Sucursal"].Value.ToString().Split('_')[0]);
                                CarteraL.Add(cr);
                            }
                            else
                                break;
                        }
                        break;

                    case "Depositos":
                        if (!depo)
                            break;

                        if (ValidateState.ToList().ElementAt(23).ElementAt(2).Value.ToString() != "*")
                        {
                            result.Add(new KeyValuePair<string, int>("La hoja 'Depósitos' no ha sido validada!" + Environment.NewLine + "Por favor vaya a la plantilla, valide la hoja, guarde el archivo y vuelva a subirlo.", -1));
                            return result;
                        }

                        var saldosDep = from row in excelFile.Worksheet("Depositos") select row;
                        foreach (var item in saldosDep)
                        {
                            if (item["*Número"].Value.ToString() != string.Empty)
                            {
                                Deposito dep = new Deposito();
                                dep.Numero = item["*Número"].Value.ToString();
                                dep.Fecha = Convert.ToDateTime(item["*Fecha (dd/mm/aaaa)"].Value.ToString());
                                dep.Moneda = item["*Moneda"].Value.ToString();
                                dep.TRM = Convert.ToDecimal(item["*TRM"].Value.ToString());
                                dep.Valor = Convert.ToDecimal(item["*Valor  Total"].Value.ToString());
                                dep.cliente = item["*Cliente"].Value.ToString();
                                dep.Sucursal = Convert.ToInt32(item["*Sucursal"].Value.ToString().Split('_')[0]);
                                DepositosL.Add(dep);
                            }
                            else
                                break;
                        }
                        break;
                }
            }

            SaldosBook book = new SaldosBook();
            book.ContabilidadL = ContabilidadL;
            book.CarteraL = CarteraL;
            book.DepositoL = DepositosL;
            insertarSaldos(book);
            ContabilidadL.Clear();
            CarteraL.Clear();
            DepositosL.Clear();
            return result;
        }

        /// <summary>
        /// Valida si se esta asignando el valor en la naturaleza correcta asociada a la cuenta.
        /// </summary>
        /// <param name="p"></param>
        /// <returns></returns>
        private static int CheckValueCreDebOkByAccount(string cuenta, string valNature)
        {
            DataSet ds;
            string con = conexion;
            ds = ac.ExecProcNoTrans(con, "GetAccountNature", new List<ParametrosSQL>(){
                                                        new ParametrosSQL(){
                                                            NombreParametro = "@Account",
                                                            TipoParametro = DbType.String,
                                                            ValorParametro = cuenta,
                                                            Direcion = ParameterDirection.Input
                                                        }});

            if (ds.Tables[0].Rows.Count > 0)
            {
                string nature = ds.Tables[0].Rows[0][0].ToString();
                if (nature != "D" && nature != "C")
                {
                    result.Add(new KeyValuePair<string, int>("Error en validacion de naturaleza de cuenta, Descripción: " + nature, -1));
                    return -1;
                }
                if (valNature == nature)
                    return 1;
                else
                    return 0;
            }
            else {
                result.Add(new KeyValuePair<string, int>("La cuenta : " + cuenta + ", no esta definida en las cuentas contables. Corrija la hoja contabilidad.", -1));
                return -1;
            }
        }

        private static void insertarSaldos(SaldosBook book)
        {
            ac = new Access();
            if (ac.InitTrans(conexion))
            {
                if (contabilidad)
                    if (!insertContabilidad(book.ContabilidadL))
                        return;
                if (cartera || depositos)
                    if (!insertCarteraDepositos(book))
                        return;

                ac.CommitTrans();
                ac.CloseCon();
                var msg = string.Empty;
                msg += (contabilidad ? "Contabilidad" : "");
                msg += (msg.Length > 0 && cartera && depositos ? ", Cartera" : "");
                msg += (msg.Length == 0 && cartera && depositos ? "Cartera " : "");
                msg += (msg.Length == 0 && cartera && !depositos ? "Cartera." : "");
                msg += (msg.Length > 0 && contabilidad && cartera && !depositos ? " y Cartera." : "");
                msg += (msg.Length > 0 && depositos ? " y Depósitos" : "");
                msg += (msg.Length == 0 && depositos ? "Depósitos" : "");
                result.Clear();
                result.Add(new KeyValuePair<string, int>("Se cargaron los saldos iniciales de: " + msg, -2));
                Aut_ApplicationLog(2, conexion);
            }
        }

        /// <summary>
        /// Consulta o Actualiza Aut_Application CodeApp 9994
        /// </summary>
        /// <param name="tipoTrans">1.Consulta, 2.Actualizacion</param>
        /// <param name="conexion">Connection String</param>
        /// <returns></returns>
        public static DataSet Aut_ApplicationLog(int tipoTrans, string conexion)
        {
            DataSet dsRes = new DataSet();
            ac = new Access();
            try
            {
                var reg = new Regex("Catalog=backoffice", RegexOptions.IgnoreCase);
                var newCS = reg.Replace(objEncriop.DesEncriptarCadena(conexion), "Catalog=Autenticacion");

                if (ac.InitTrans(newCS))
                {
                    List<ParametrosSQL> prmtros;
                    if (tipoTrans == 2)
                    {
                        prmtros = new List<ParametrosSQL>
                    { 
                        new ParametrosSQL{NombreParametro="@intTipoTrans",ValorParametro=tipoTrans,TipoParametro=DbType.Int32,Direcion=ParameterDirection.Input},
                        new ParametrosSQL{NombreParametro="@bitContabilidad",ValorParametro=contabilidad,TipoParametro=DbType.Boolean,Direcion=ParameterDirection.Input},
                        new ParametrosSQL{NombreParametro="@bitCartera",ValorParametro=cartera,TipoParametro=DbType.Boolean,Direcion=ParameterDirection.Input},
                        new ParametrosSQL{NombreParametro="@bitDepositos",ValorParametro=depositos,TipoParametro=DbType.Boolean,Direcion=ParameterDirection.Input},
                    };
                        ac.ExecProcWithDS(newCS, "Aut_ApplicationLogFastTrack", prmtros);
                    }
                    else if (tipoTrans == 1)
                    {
                        prmtros = new List<ParametrosSQL>
                    { 
                        new ParametrosSQL{NombreParametro="@intTipoTrans",ValorParametro=tipoTrans,TipoParametro=DbType.Int32,Direcion=ParameterDirection.Input},
                    };
                        dsRes = ac.ExecProcWithDS(newCS, "Aut_ApplicationLogFastTrack", prmtros);
                    }
                    ac.CommitTrans();
                    ac.CloseCon();
                }
                return dsRes;
            }
            catch (Exception ex)
            {
                ErrorMessage = string.Empty;
                ErrorMessage = ex.Message;
                result.Clear();
                result.Add(new KeyValuePair<string, int>("Error en consulta Log: " + ex.Message, -1));
                return null;
            }
        }

        private static bool insertContabilidad(List<Contabilidad> list)
        {
            ErrorMessage = string.Empty;
            if (list.Count > 0)
            {
                try
                {
                    foreach (Contabilidad cnt in list)
                    {
                        List<ParametrosSQL> prmtrosCont = new List<ParametrosSQL>
                        { 
                        new ParametrosSQL{NombreParametro="@intSaldoToInsert",ValorParametro = 1,TipoParametro=DbType.Int32,Direcion=ParameterDirection.Input},
                        new ParametrosSQL{NombreParametro="@dateFecha",ValorParametro = list[0].Fecha.Value,TipoParametro=DbType.DateTime,Direcion=ParameterDirection.Input},
                        new ParametrosSQL{NombreParametro="@strCuentaContable",ValorParametro = cnt.CuentaContable,TipoParametro=DbType.String,Direcion=ParameterDirection.Input},
                        new ParametrosSQL{NombreParametro="@decValor",ValorParametro = cnt.Credito == 0 ? cnt.Debito : cnt.Credito,TipoParametro=DbType.Decimal,Direcion=ParameterDirection.Input},
                        new ParametrosSQL{NombreParametro="@ThirdPartyID",ValorParametro = cnt.Tercero.Contains(':') ? Convert.ToInt32(cnt.Tercero.Split(':')[1]) : 0,TipoParametro=DbType.Int32,Direcion=ParameterDirection.Input},
                        new ParametrosSQL{NombreParametro="@intCostCenterId",ValorParametro= cnt.CentroCosto.Contains('_') ?  Convert.ToInt32(cnt.CentroCosto.Split('_')[0]) : 0,TipoParametro=DbType.Int32,Direcion=ParameterDirection.Input}
                        };

                        var r = ac.ExecProc(conexion, "CargaAutomaticaSaldos", prmtrosCont);
                        if (r.StartsWith("Error"))
                        {
                            ErrorMessage = r;
                            throw new Exception();
                        }
                    }
                    return true;
                }
                catch (Exception ex)
                {
                    result.Clear();
                    result.Add(new KeyValuePair<string, int>(ErrorMessage == null || ErrorMessage == string.Empty ? "Contabilidad: " + ex.Message : ErrorMessage, -1));
                    ac.RollBack();
                    return false;
                }
            }
            else
            {
                result.Clear();
                result.Add(new KeyValuePair<string, int>("Hoja Contabilidad no diligenciada ", -1));
                ac.RollBack();
                return false;
            }
        }

        private static bool insertCarteraDepositos(SaldosBook book)
        {
            var success = false;
            if (cartera)
            {
                ErrorMessage = string.Empty;
                if (book.CarteraL.Count > 0)
                {
                    try
                    {
                        foreach (Cartera car in book.CarteraL)
                        {
                            List<ParametrosSQL> prmtrosCart = new List<ParametrosSQL>
                            { 
                            new ParametrosSQL{NombreParametro="@intSaldoToInsert" ,ValorParametro=2,TipoParametro=DbType.Int32,Direcion=ParameterDirection.Input},
                            new ParametrosSQL{NombreParametro="@Numero" ,ValorParametro=car.Numero,TipoParametro=DbType.String,Direcion=ParameterDirection.Input},
                            new ParametrosSQL{NombreParametro="@dateFecha" ,ValorParametro= car.Fecha,TipoParametro=DbType.DateTime,Direcion=ParameterDirection.Input},
                            new ParametrosSQL{NombreParametro="@dateFechaFacturaVencimiento" ,ValorParametro= car.FechaVencimiento ,TipoParametro=DbType.DateTime,Direcion=ParameterDirection.Input},
                            new ParametrosSQL{NombreParametro="@strCoinIATAcode" ,ValorParametro= car.Moneda ,TipoParametro=DbType.String,Direcion=ParameterDirection.Input},
                            new ParametrosSQL{NombreParametro="@decTMR" ,ValorParametro= car.TRM ,TipoParametro=DbType.Decimal,Direcion=ParameterDirection.Input},
                            new ParametrosSQL{NombreParametro="@decValor" ,ValorParametro= car.Valor ,TipoParametro=DbType.Decimal,Direcion=ParameterDirection.Input},
                            new ParametrosSQL{NombreParametro="@CustomerId" ,ValorParametro= car.cliente.Split(':')[1] ,TipoParametro=DbType.Int32,Direcion=ParameterDirection.Input},
                            new ParametrosSQL{NombreParametro="@Sucursal" ,ValorParametro= car.Sucursal ,TipoParametro=DbType.Int32,Direcion=ParameterDirection.Input}
                            };

                            var r = ac.ExecProc(conexion, "CargaAutomaticaSaldos", prmtrosCart);
                            if (r.StartsWith("Error"))
                            {
                                ErrorMessage = r;
                                throw new Exception();
                            }
                        }
                        success = true;
                    }
                    catch (Exception ex)
                    {
                        result.Clear();
                        result.Add(new KeyValuePair<string, int>(ErrorMessage == null || ErrorMessage == string.Empty ? "Cartera: " + ex.Message : ErrorMessage, -1));
                        ac.RollBack();
                        return false;
                    }
                }
                else
                {
                    result.Clear();
                    result.Add(new KeyValuePair<string, int>("Hoja Cartera no diligenciada ", -1));
                    ac.RollBack();
                    return false;
                }
            }

            if (depositos)
            {
                ErrorMessage = string.Empty;
                if (book.DepositoL.Count > 0)
                {
                    try
                    {
                        foreach (Deposito dep in book.DepositoL)
                        {
                            List<ParametrosSQL> prmtrosDepo = new List<ParametrosSQL>
                            { 
                            new ParametrosSQL{NombreParametro="@intSaldoToInsert" ,ValorParametro=3,TipoParametro=DbType.Int32,Direcion=ParameterDirection.Input},
                            new ParametrosSQL{NombreParametro="@Numero" ,ValorParametro=dep.Numero,TipoParametro=DbType.String,Direcion=ParameterDirection.Input},
                            new ParametrosSQL{NombreParametro="@dateFecha" ,ValorParametro= dep.Fecha,TipoParametro=DbType.DateTime,Direcion=ParameterDirection.Input},
                            new ParametrosSQL{NombreParametro="@strCoinIATAcode" ,ValorParametro= dep.Moneda ,TipoParametro=DbType.String,Direcion=ParameterDirection.Input},
                            new ParametrosSQL{NombreParametro="@decTMR" ,ValorParametro= dep.TRM ,TipoParametro=DbType.Decimal,Direcion=ParameterDirection.Input},
                            new ParametrosSQL{NombreParametro="@decValor" ,ValorParametro= dep.Valor ,TipoParametro=DbType.Decimal,Direcion=ParameterDirection.Input},
                            new ParametrosSQL{NombreParametro="@CustomerId" ,ValorParametro= dep.cliente.Split(':')[1] ,TipoParametro=DbType.Int32,Direcion=ParameterDirection.Input},
                            new ParametrosSQL{NombreParametro="@Sucursal" ,ValorParametro= dep.Sucursal ,TipoParametro=DbType.Int32,Direcion=ParameterDirection.Input}
                            };

                            var r = ac.ExecProc(conexion, "CargaAutomaticaSaldos", prmtrosDepo);
                            if (r.StartsWith("Error"))
                            {
                                ErrorMessage = r;
                                throw new Exception();
                            }
                        }
                        success = true;
                    }
                    catch (Exception ex)
                    {
                        result.Clear();
                        result.Add(new KeyValuePair<string, int>(ErrorMessage == null || ErrorMessage == string.Empty ? "Depósitos: " + ex.Message : ErrorMessage, -1));
                        ac.RollBack();
                        return false;
                    }
                }
                else
                {
                    result.Clear();
                    result.Add(new KeyValuePair<string, int>("Hoja Depósitos no diligenciada ", -1));
                    ac.RollBack();
                    return false;
                }
            }

            return success;
        }
    }
}
