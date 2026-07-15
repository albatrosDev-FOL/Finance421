using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Xml;
using LinqToExcel;
using CargaAutomaticaTercerosSaldos.Hojas;
using CargaAutomaticaTercerosSaldos.Entidades;
using CargaAutomaticaTercerosSaldos.DAL;
using System.Data;

namespace CargaAutomaticaTercerosSaldos
{
    public static class CargaAutomaticaTerceros
    {
        private static Access ac;
        private static ParametrosSQL prm;
        private static string conexion;
        private static DataSet ds;
        private static List<Vendedor> VendedoresL = new List<Vendedor>();
        private static List<Tiqueteador> TiqueteadoresL = new List<Tiqueteador>();
        private static List<Cliente> ClientesL = new List<Cliente>();
        private static List<Proveedor> ProveedoresL = new List<Proveedor>();
        private static Int32 insertedVendedores = 0;
        private static Int32 insertedTiqueteadores = 0;
        private static Int32 insertedClientes = 0;
        private static Int32 insertedProveedores = 0;
        private static Int32 updatedVendedores = 0;
        private static Int32 updatedTiqueteadores = 0;
        private static Int32 updatedClientes = 0;
        private static Int32 updatedProveedores = 0;
        private static Integra_Base.Integra_Base.Encriptar objEncriop = new Integra_Base.Integra_Base.Encriptar();
        private static List<KeyValuePair<string, int>> result = new List<KeyValuePair<string, int>>();
        public static string ErrorMessage;

        public static List<KeyValuePair<string, int>> Start(string con, string excelPath, Int32 toRead, Int16 criterio)
        {
            VendedoresL.Clear();
            TiqueteadoresL.Clear();
            ClientesL.Clear();
            ProveedoresL.Clear();
            result.Clear();
            conexion = objEncriop.DesEncriptarCadena(con);
            var excelFile = new ExcelQueryFactory(excelPath);
            var hojas = excelFile.GetWorksheetNames().Reverse();
            var ValidateState = from cell in excelFile.WorksheetNoHeader("Listas") select cell;

            foreach (var hoja in hojas)
            {
                switch (hoja)
                {
                    case "Vendedores":
                        if (toRead == 2)
                            break;

                        if (ValidateState.ToList().ElementAt(35).ElementAt(12).Value.ToString() != "*")
                        {
                            result.Add(new KeyValuePair<string, int>("La hoja 'Vendedores' no ha sido validada!" + Environment.NewLine + "Por favor vaya a la plantilla, valide la hoja, guarde el archivo y vuelva a subirlo.", -1));
                            return result;
                        }

                        var vendedores = from row in excelFile.Worksheet("Vendedores") select row;
                        foreach (var item in vendedores)
                        {
                            if (item["*Nombres"].Value.ToString() != string.Empty && item["*Apellidos"].Value.ToString() != string.Empty && item["*Numero Documento"].Value.ToString() != string.Empty)
                            {
                                Vendedor vendedor = new Vendedor();
                                vendedor.ActividadEconomicaDIAN = Convert.ToInt32(item["*Actividad Económica DIAN"].Value.ToString().Split('_')[0]);
                                vendedor.Apellidos = item["*Apellidos"].Value.ToString();
                                vendedor.Ciudad = item["*Ciudad"].Value.ToString().Split('_')[0];
                                vendedor.CorreoElectronico = item["Correo Electrónico"].Value.ToString();
                                vendedor.Direccion = item["*Dirección"].Value.ToString();
                                vendedor.Fax = item["Fax"].Value.ToString();
                                vendedor.Nombres = item["*Nombres"].Value.ToString();
                                vendedor.NumeroDocumento = item["*Numero Documento"].Value.ToString();
                                vendedor.Pais = item["*Pais"].Value.ToString().Split('_')[0];
                                vendedor.Telefono = item["*Teléfono"].Value.ToString();
                                vendedor.TelefonoMovil = item["Teléfono Móvil"].Value.ToString();
                                vendedor.TipoContribuyente = Convert.ToInt32(item["*Tipo Contribuyente"].Value.ToString().Split('_')[0]);
                                vendedor.TipoDocumento = Convert.ToInt32(item["*Tipo Documento"].Value.ToString().Split('_')[0]);

                                VendedoresL.Add(vendedor);
                            }
                            else
                            {
                                break;
                            }
                        }
                        break;

                    case "Tiqueteadores":
                        if (toRead == 2)
                            break;

                        if (ValidateState.ToList().ElementAt(36).ElementAt(12).Value.ToString() != "*")
                        {
                            result.Add(new KeyValuePair<string, int>("La hoja 'Tiqueteadores' no ha sido validada!" + Environment.NewLine + "Por favor vaya a la plantilla, valide la hoja, guarde el archivo y vuelva a subirlo.", -1));
                            return result;
                        }

                        var tiqueteadores = from row in excelFile.Worksheet("Tiqueteadores") select row;
                        foreach (var item in tiqueteadores)
                        {
                            if (item["*Nombres"].Value.ToString() != string.Empty && item["*Apellidos"].Value.ToString() != string.Empty && item["*Numero Documento"].Value.ToString() != string.Empty)
                            {
                                Tiqueteador tiqueteador = new Tiqueteador();
                                tiqueteador.ActividadEconomicaDIAN = Convert.ToInt32(item["*Actividad Económica DIAN"].Value.ToString().Split('_')[0]);
                                tiqueteador.Apellidos = item["*Apellidos"].Value.ToString();
                                tiqueteador.Ciudad = item["*Ciudad"].Value.ToString().Split('_')[0];
                                tiqueteador.CorreoElectronico = item["Correo Electrónico"].Value.ToString();
                                tiqueteador.Direccion = item["*Dirección"].Value.ToString();
                                tiqueteador.Fax = item["Fax"].Value.ToString();
                                tiqueteador.Nombres = item["*Nombres"].Value.ToString();
                                tiqueteador.NumeroDocumento = item["*Numero Documento"].Value.ToString();
                                tiqueteador.Pais = item["*Pais"].Value.ToString().Split('_')[0];
                                tiqueteador.Telefono = item["*Teléfono"].Value.ToString();
                                tiqueteador.TelefonoMovil = item["Teléfono Móvil"].Value.ToString();
                                tiqueteador.TipoContribuyente = Convert.ToInt32(item["*Tipo Contribuyente"].Value.ToString().Split('_')[0]);
                                tiqueteador.TipoDocumento = Convert.ToInt32(item["*Tipo Documento"].Value.ToString().Split('_')[0]);

                                TiqueteadoresL.Add(tiqueteador);
                            }
                            else
                            {
                                break;
                            }
                        }
                        break;

                    case "Clientes":
                        if (toRead == 2)
                            break;

                        if (ValidateState.ToList().ElementAt(37).ElementAt(12).Value.ToString() != "*")
                        {
                            result.Add(new KeyValuePair<string, int>("La hoja 'Clientes' no ha sido validada!" + Environment.NewLine + "Por favor vaya a la plantilla, valide la hoja, guarde el archivo y vuelva a subirlo.", -1));
                            return result;
                        }

                        var clientes = from row in excelFile.Worksheet("Clientes") select row;
                        foreach (var item in clientes)
                        {
                            if (item["*Nombres"].Value.ToString() != string.Empty && item["*Apellidos"].Value.ToString() != string.Empty && item["*Numero Documento"].Value.ToString() != string.Empty)
                            {
                                Cliente cliente = new Cliente();
                                cliente.ActividadEconomicaDIAN = Convert.ToInt32(item["*Actividad Económica DIAN"].Value.ToString().Split('_')[0]);
                                cliente.Apellidos = item["*Apellidos"].Value.ToString();
                                cliente.Ciudad = item["*Ciudad"].Value.ToString().Split('_')[0];
                                cliente.CorreoElectronico = item["*Correo Electrónico"].Value.ToString();
                                cliente.Direccion = item["*Dirección"].Value.ToString();
                                cliente.Fax = item["Fax"].Value.ToString();
                                cliente.Nombres = item["*Nombres"].Value.ToString();
                                cliente.NumeroDocumento = item["*Numero Documento"].Value.ToString();
                                cliente.Pais = item["*Pais"].Value.ToString().Split('_')[0];
                                cliente.Telefono = item["*Teléfono"].Value.ToString();
                                cliente.TelefonoMovil = item["Teléfono Móvil"].Value.ToString();
                                cliente.TipoContribuyente = Convert.ToInt32(item["*Tipo Contribuyente"].Value.ToString().Split('_')[0]);
                                cliente.TipoDocumento = Convert.ToInt32(item["*Tipo Documento"].Value.ToString().Split('_')[0]);
                                cliente.TipoCliente = Convert.ToInt32(item["*Tipo Cliente"].Value.ToString().Split('_')[0]);

                                cliente.Vendedor = VendedoresL.Where(x => x.NumeroDocumento == item["*Vendedor"].Value.ToString().Split('_')[0]).FirstOrDefault();

                                cliente.Tiqueteador = TiqueteadoresL.Where(x => x.NumeroDocumento == item["*Tiqueteador"].Value.ToString().Split('_')[0]).FirstOrDefault();

                                ClientesL.Add(cliente);
                            }
                            else
                            {
                                break;
                            }
                        }
                        break;

                    case "Proveedores":
                        if (toRead == 1)
                            break;

                        if (ValidateState.ToList().ElementAt(38).ElementAt(12).Value.ToString() != "*")
                        {
                            result.Add(new KeyValuePair<string, int>("La hoja 'Proveedores' no ha sido validada!" + Environment.NewLine + "Por favor vaya a la plantilla, valide la hoja, guarde el archivo y vuelva a subirlo.", -1));
                            return result;
                        }

                        var proveedores = from row in excelFile.Worksheet("Proveedores") select row;
                        foreach (var item in proveedores)
                        {
                            if (item["*Nombres"].Value.ToString() != string.Empty && item["*Apellidos"].Value.ToString() != string.Empty && item["*Numero Documento"].Value.ToString() != string.Empty)
                            {
                                Proveedor proveedor = new Proveedor();
                                proveedor.ActividadEconomicaDIAN = Convert.ToInt32(item["*Actividad Económica DIAN"].Value.ToString().Split('_')[0]);
                                proveedor.Apellidos = item["*Apellidos"].Value.ToString();
                                proveedor.Ciudad = item["*Ciudad"].Value.ToString().Split('_')[0];
                                proveedor.CorreoElectronico = item["Correo Electrónico"].Value.ToString();
                                proveedor.Direccion = item["*Dirección"].Value.ToString();
                                proveedor.Fax = item["Fax"].Value.ToString();
                                proveedor.Nombres = item["*Nombres"].Value.ToString();
                                proveedor.NumeroDocumento = item["*Numero Documento"].Value.ToString();
                                proveedor.Pais = item["*Pais"].Value.ToString().Split('_')[0];
                                proveedor.Telefono = item["*Teléfono"].Value.ToString();
                                proveedor.TelefonoMovil = item["Teléfono Móvil"].Value.ToString();
                                proveedor.TipoContribuyente = Convert.ToInt32(item["*Tipo Contribuyente"].Value.ToString().Split('_')[0]);
                                proveedor.TipoDocumento = Convert.ToInt32(item["*Tipo Documento"].Value.ToString().Split('_')[0]);
                                proveedor.CodigoProveedor = item["*Código del Proveedor"].Value.ToString();
                                proveedor.Sigla = item["*Sigla"].Value.ToString();
                                proveedor.NaturalezaJuridica = item["*Naturaleza Jurídica"].Value.ToString().Split('_')[0];
                                proveedor.ControlaStockdeTiquetes = item["*Controla Stock de Tiquetes"].Value.ToString() == "SI" ? true : false;
                                proveedor.ControlaStockdeVoucher = item["*Controla Stock de Voucher"].Value.ToString() == "SI" ? true : false;
                                proveedor.ReportaVentasInternacionalesBSP = item["*Reporta ventas Internacionales al BSP"].Value.ToString() == "SI" ? true : false;
                                proveedor.ReportaVentasNacionalesBSP = item["*Reporta ventas Nacionales al BSP"].Value.ToString() == "SI" ? true : false;
                                proveedor.IncluyeVouchersReporte = item["*Incluye Vouchers en el Reporte"].Value.ToString() == "SI" ? true : false;

                                if (Valida_CodSiglaOk(proveedor.CodigoProveedor, proveedor.Sigla)) {
                                    result.Add(new KeyValuePair<string, int>("El código de proveedor \""+ proveedor.CodigoProveedor +
                                          "\" o la Sigla \""+ proveedor.Sigla +"\" para el proveedor: \""+ proveedor.Nombres.ToUpper() +" "+
                                          proveedor.Apellidos.ToUpper() + "\", ya existe en la base de datos!" + Environment.NewLine + "Por favor vaya a la plantilla, valide la hoja, guarde el archivo y vuelva a subirlo.", -1));
                                    return result;
                                }

                                ProveedoresL.Add(proveedor);
                            }
                            else
                            {
                                break;
                            }
                        }
                        break;
                }
            }

            TercerosBook book = new TercerosBook { ClienteSheet = ClientesL, ProveedorSheet = ProveedoresL, VendedorSheet = VendedoresL, TiqueteadorSheet = TiqueteadoresL };

            try
            {
                if (!insertarTerceros(criterio, toRead, book))
                    throw new Exception();
            }
            catch (Exception)
            {
                return result;
            }


            result.Add(new KeyValuePair<string, int>("Clientes Ingresados", insertedClientes));
            result.Add(new KeyValuePair<string, int>("Vendedores Ingresados", insertedVendedores));
            result.Add(new KeyValuePair<string, int>("Tiqueteadores Ingresados", insertedTiqueteadores));
            result.Add(new KeyValuePair<string, int>("Proveedores Ingresados", insertedProveedores));
            result.Add(new KeyValuePair<string, int>("Clientes Actualizados", updatedClientes));
            result.Add(new KeyValuePair<string, int>("Vendedores Actualizados", updatedVendedores));
            result.Add(new KeyValuePair<string, int>("Tiqueteadores Actualizados", updatedTiqueteadores));
            result.Add(new KeyValuePair<string, int>("Proveedores Actualizados", updatedProveedores));
            resetValues();
            return result;
        }

        private static bool Valida_CodSiglaOk(string cod, string sigla)
        {
            ac = new Access();
            List<ParametrosSQL> prms = new List<ParametrosSQL>(){
                new ParametrosSQL(){NombreParametro="@Cod",TipoParametro= DbType.String,ValorParametro=cod,Direcion=ParameterDirection.Input},
                new ParametrosSQL(){NombreParametro="@Acr",TipoParametro= DbType.String,ValorParametro=sigla,Direcion=ParameterDirection.Input}};
            return Convert.ToBoolean(ac.ExecProcNoTrans(conexion, "SupplierCodAndAcronymExists", prms).Tables[0].Rows[0][0]);
        }

        private static void resetValues()
        {
            insertedClientes = 0;
            insertedVendedores = 0;
            insertedTiqueteadores = 0;
            insertedProveedores = 0;
            updatedClientes = 0;
            updatedVendedores = 0;
            updatedTiqueteadores = 0;
            updatedProveedores = 0;
        }

        private static bool insertarTerceros(short criterio, int toRead, TercerosBook book)
        {
            ac = new Access();
            if (ac.InitTrans(conexion))
            {
                if (toRead == 0) //Todos
                {
                    if (!insertVendedoresTiqueteadores(book, criterio))
                        return false;
                    if (!insertClientes(book.ClienteSheet, criterio))
                        return false;
                    if (!insertProveedores(book.ProveedorSheet, criterio))
                        return false;
                }
                else if (toRead == 1) //Solo Clientes
                {
                    if (!insertVendedoresTiqueteadores(book, criterio))
                        return false;
                    if (!insertClientes(book.ClienteSheet, criterio))
                        return false;
                }
                else if (toRead == 2) //Solo Proveedores
                {
                    if (!insertProveedores(book.ProveedorSheet, criterio))
                        return false;
                }
                ac.CommitTrans();
                ac.CloseCon();
                return true;
            }
            else
                return false;
        }

        private static Boolean insertVendedoresTiqueteadores(TercerosBook book, short criterio)
        {
            var success = false;
            if (book.VendedorSheet.Count > 0)
            {
                try
                {
                    foreach (Vendedor ven in book.VendedorSheet)
                    {
                        List<ParametrosSQL> prmtrosVendedor = new List<ParametrosSQL>
                        { 
                        new ParametrosSQL{NombreParametro="@intTerceroToInsert",ValorParametro=1,TipoParametro=DbType.Int32,Direcion=ParameterDirection.Input},
                        new ParametrosSQL{NombreParametro="@smallCriterio",ValorParametro=criterio,TipoParametro=DbType.Int16,Direcion=ParameterDirection.Input},
                        new ParametrosSQL{NombreParametro="@strFirsName",ValorParametro=ven.Nombres,TipoParametro=DbType.String,Direcion=ParameterDirection.Input},
                        new ParametrosSQL{NombreParametro="@strLastName",ValorParametro=ven.Apellidos,TipoParametro=DbType.String,Direcion=ParameterDirection.Input},
                        new ParametrosSQL{NombreParametro="@strDocumentNumber",ValorParametro=ven.NumeroDocumento,TipoParametro=DbType.String,Direcion=ParameterDirection.Input},
                        new ParametrosSQL{NombreParametro="@intDocumentTypeID",ValorParametro=ven.TipoDocumento,TipoParametro=DbType.Int32,Direcion=ParameterDirection.Input},
                        new ParametrosSQL{NombreParametro="@strCountryIataCode",ValorParametro=ven.Pais,TipoParametro=DbType.String,Direcion=ParameterDirection.Input},
                        new ParametrosSQL{NombreParametro="@strCityIataCode",ValorParametro=ven.Ciudad,TipoParametro=DbType.String,Direcion=ParameterDirection.Input},
                        new ParametrosSQL{NombreParametro="@strPhoneNumber",ValorParametro=ven.Telefono,TipoParametro=DbType.String,Direcion=ParameterDirection.Input},
                        new ParametrosSQL{NombreParametro="@strFaxNumber",ValorParametro=ven.Fax,TipoParametro=DbType.String,Direcion=ParameterDirection.Input},
                        new ParametrosSQL{NombreParametro="@strAddress",ValorParametro=ven.Direccion,TipoParametro=DbType.String,Direcion=ParameterDirection.Input},
                        new ParametrosSQL{NombreParametro="@strMobilePhoneNumber",ValorParametro=ven.TelefonoMovil,TipoParametro=DbType.String,Direcion=ParameterDirection.Input},
                        new ParametrosSQL{NombreParametro="@strEmail",ValorParametro=ven.CorreoElectronico,TipoParametro=DbType.String,Direcion=ParameterDirection.Input},
                        new ParametrosSQL{NombreParametro="@intTaxPayerTypeID",ValorParametro=ven.TipoContribuyente,TipoParametro=DbType.Int32,Direcion=ParameterDirection.Input},
                        new ParametrosSQL{NombreParametro="@intActividad",ValorParametro=ven.ActividadEconomicaDIAN,TipoParametro=DbType.Int32,Direcion=ParameterDirection.Input},
                        new ParametrosSQL{NombreParametro="@intEmployeeTypeId",ValorParametro=1,TipoParametro=DbType.Int32,Direcion=ParameterDirection.Input}
                        };


                        var r = ac.ExecProc(conexion, "CargaAutomaticaTerceros", prmtrosVendedor);
                        if (r == "1")
                            updatedVendedores++;
                        else if (r == "0")
                            insertedVendedores++;
                        else if (r.StartsWith("Error"))
                        {
                            ErrorMessage = r;
                            throw new Exception();
                        }
                    }
                    success = true;
                }
                catch (Exception)
                {
                    result.Clear();
                    result.Add(new KeyValuePair<string, int>(ErrorMessage, -1));
                    ac.RollBack();
                    return false;
                }
            }
            else
            {
                result.Clear();
                result.Add(new KeyValuePair<string, int>("Hoja Vendedores no diligenciada!", -1));
                return false;
            }

            if (book.TiqueteadorSheet.Count > 0)
            {
                try
                {
                    foreach (Tiqueteador ven in book.TiqueteadorSheet)
                    {
                        List<ParametrosSQL> prmtrosTiqueteador = new List<ParametrosSQL>
                        { 
                        new ParametrosSQL{NombreParametro="@intTerceroToInsert",ValorParametro=2,TipoParametro=DbType.Int32,Direcion=ParameterDirection.Input},
                        new ParametrosSQL{NombreParametro="@smallCriterio",ValorParametro=criterio,TipoParametro=DbType.Int16,Direcion=ParameterDirection.Input},
                        new ParametrosSQL{NombreParametro="@strFirsName",ValorParametro=ven.Nombres,TipoParametro=DbType.String,Direcion=ParameterDirection.Input},
                        new ParametrosSQL{NombreParametro="@strLastName",ValorParametro=ven.Apellidos,TipoParametro=DbType.String,Direcion=ParameterDirection.Input},
                        new ParametrosSQL{NombreParametro="@strDocumentNumber",ValorParametro=ven.NumeroDocumento,TipoParametro=DbType.String,Direcion=ParameterDirection.Input},
                        new ParametrosSQL{NombreParametro="@intDocumentTypeID",ValorParametro=ven.TipoDocumento,TipoParametro=DbType.Int32,Direcion=ParameterDirection.Input},
                        new ParametrosSQL{NombreParametro="@strCountryIataCode",ValorParametro=ven.Pais,TipoParametro=DbType.String,Direcion=ParameterDirection.Input},
                        new ParametrosSQL{NombreParametro="@strCityIataCode",ValorParametro=ven.Ciudad,TipoParametro=DbType.String,Direcion=ParameterDirection.Input},
                        new ParametrosSQL{NombreParametro="@strPhoneNumber",ValorParametro=ven.Telefono,TipoParametro=DbType.String,Direcion=ParameterDirection.Input},
                        new ParametrosSQL{NombreParametro="@strFaxNumber",ValorParametro=ven.Fax,TipoParametro=DbType.String,Direcion=ParameterDirection.Input},
                        new ParametrosSQL{NombreParametro="@strAddress",ValorParametro=ven.Direccion,TipoParametro=DbType.String,Direcion=ParameterDirection.Input},
                        new ParametrosSQL{NombreParametro="@strMobilePhoneNumber",ValorParametro=ven.TelefonoMovil,TipoParametro=DbType.String,Direcion=ParameterDirection.Input},
                        new ParametrosSQL{NombreParametro="@strEmail",ValorParametro=ven.CorreoElectronico,TipoParametro=DbType.String,Direcion=ParameterDirection.Input},
                        new ParametrosSQL{NombreParametro="@intTaxPayerTypeID",ValorParametro=ven.TipoContribuyente,TipoParametro=DbType.Int32,Direcion=ParameterDirection.Input},
                        new ParametrosSQL{NombreParametro="@intActividad",ValorParametro=ven.ActividadEconomicaDIAN,TipoParametro=DbType.Int32,Direcion=ParameterDirection.Input},
                        new ParametrosSQL{NombreParametro="@intEmployeeTypeId",ValorParametro=2,TipoParametro=DbType.Int32,Direcion=ParameterDirection.Input}
                        };


                        var r = ac.ExecProc(conexion, "CargaAutomaticaTerceros", prmtrosTiqueteador);
                        if (r == "2")
                            updatedTiqueteadores++;
                        else if (r == "0")
                            insertedTiqueteadores++;
                        else if (r.StartsWith("Error"))
                        {
                            ErrorMessage = r;
                            throw new Exception();
                        }
                    }
                    success = true;
                }
                catch (Exception)
                {
                    result.Clear();
                    result.Add(new KeyValuePair<string, int>(ErrorMessage, -1));
                    ac.RollBack();
                    return false;
                }
            }
            else
            {
                result.Clear();
                result.Add(new KeyValuePair<string, int>("Hoja Tiqueteadores no diligenciada!", -1));
                return false;
            }

            return success;
        }

        private static bool insertClientes(List<Cliente> cli, short criterio)
        {
            if (cli.Count > 0)
            {
                try
                {
                    foreach (Cliente cl in cli)
                    {

                        List<ParametrosSQL> prmtrosCliente = new List<ParametrosSQL>
                        { 
                        new ParametrosSQL{NombreParametro="@intTerceroToInsert",ValorParametro=3,TipoParametro=DbType.Int32,Direcion=ParameterDirection.Input},
                        new ParametrosSQL{NombreParametro="@smallCriterio",ValorParametro=criterio,TipoParametro=DbType.Int16,Direcion=ParameterDirection.Input},
                        new ParametrosSQL{NombreParametro="@strFirsName",ValorParametro=cl.Nombres,TipoParametro=DbType.String,Direcion=ParameterDirection.Input},
                        new ParametrosSQL{NombreParametro="@strLastName",ValorParametro=cl.Apellidos,TipoParametro=DbType.String,Direcion=ParameterDirection.Input},
                        new ParametrosSQL{NombreParametro="@strDocumentNumber",ValorParametro=cl.NumeroDocumento,TipoParametro=DbType.String,Direcion=ParameterDirection.Input},
                        new ParametrosSQL{NombreParametro="@intDocumentTypeID",ValorParametro=cl.TipoDocumento,TipoParametro=DbType.Int32,Direcion=ParameterDirection.Input},
                        new ParametrosSQL{NombreParametro="@strCountryIataCode",ValorParametro=cl.Pais,TipoParametro=DbType.String,Direcion=ParameterDirection.Input},
                        new ParametrosSQL{NombreParametro="@strCityIataCode",ValorParametro=cl.Ciudad,TipoParametro=DbType.String,Direcion=ParameterDirection.Input},
                        new ParametrosSQL{NombreParametro="@strPhoneNumber",ValorParametro=cl.Telefono,TipoParametro=DbType.String,Direcion=ParameterDirection.Input},
                        new ParametrosSQL{NombreParametro="@strFaxNumber",ValorParametro=cl.Fax,TipoParametro=DbType.String,Direcion=ParameterDirection.Input},
                        new ParametrosSQL{NombreParametro="@strAddress",ValorParametro=cl.Direccion,TipoParametro=DbType.String,Direcion=ParameterDirection.Input},
                        new ParametrosSQL{NombreParametro="@strMobilePhoneNumber",ValorParametro=cl.TelefonoMovil,TipoParametro=DbType.String,Direcion=ParameterDirection.Input},
                        new ParametrosSQL{NombreParametro="@strEmail",ValorParametro=cl.CorreoElectronico,TipoParametro=DbType.String,Direcion=ParameterDirection.Input},
                        new ParametrosSQL{NombreParametro="@intTaxPayerTypeID",ValorParametro=cl.TipoContribuyente,TipoParametro=DbType.Int32,Direcion=ParameterDirection.Input},
                        new ParametrosSQL{NombreParametro="@intActividad",ValorParametro=cl.ActividadEconomicaDIAN,TipoParametro=DbType.Int32,Direcion=ParameterDirection.Input},
                    
                        new ParametrosSQL{NombreParametro="@strCustSellerDocNum",ValorParametro=cl.Vendedor.NumeroDocumento,TipoParametro=DbType.String,Direcion=ParameterDirection.Input},
                        new ParametrosSQL{NombreParametro="@strCustSellerDocType",ValorParametro=cl.Vendedor.TipoDocumento,TipoParametro=DbType.Int32,Direcion=ParameterDirection.Input},
                        new ParametrosSQL{NombreParametro="@strCustAgenDocNum",ValorParametro=cl.Tiqueteador.NumeroDocumento,TipoParametro=DbType.String,Direcion=ParameterDirection.Input},
                        new ParametrosSQL{NombreParametro="@strCustAgenDocType",ValorParametro=cl.Tiqueteador.TipoDocumento,TipoParametro=DbType.Int32,Direcion=ParameterDirection.Input},
                        new ParametrosSQL{NombreParametro="@intCustomerTypeID",ValorParametro=cl.TipoCliente,TipoParametro=DbType.Int32,Direcion=ParameterDirection.Input}                                        
                        };


                        var r = ac.ExecProc(conexion, "CargaAutomaticaTerceros", prmtrosCliente);
                        if (r == "3")
                            updatedClientes++;
                        else if (r == "0")
                            insertedClientes++;
                        else if (r.StartsWith("Error"))
                        {
                            ErrorMessage = r;
                            throw new Exception();
                        }
                    }
                    return true;
                }
                catch (Exception)
                {
                    result.Clear();
                    result.Add(new KeyValuePair<string, int>(ErrorMessage, -1));
                    ac.RollBack();
                    return false;
                }
            }
            else
            {
                result.Clear();
                result.Add(new KeyValuePair<string, int>("Hoja Clientes no diligenciada!", -1));
                return false;
            }
        }

        private static Boolean insertProveedores(List<Proveedor> prov, short criterio)
        {
            if (prov.Count > 0)
            {
                try
                {
                    foreach (Proveedor pr in prov)
                    {
                        List<ParametrosSQL> prmtrosProveedor = new List<ParametrosSQL>
                        { 
                        new ParametrosSQL{NombreParametro="@intTerceroToInsert",ValorParametro=4,TipoParametro=DbType.Int32,Direcion=ParameterDirection.Input},
                        new ParametrosSQL{NombreParametro="@smallCriterio",ValorParametro=criterio,TipoParametro=DbType.Int16,Direcion=ParameterDirection.Input},
                        new ParametrosSQL{NombreParametro="@strFirsName",ValorParametro=pr.Nombres,TipoParametro=DbType.String,Direcion=ParameterDirection.Input},
                        new ParametrosSQL{NombreParametro="@strLastName",ValorParametro=pr.Apellidos,TipoParametro=DbType.String,Direcion=ParameterDirection.Input},
                        new ParametrosSQL{NombreParametro="@strDocumentNumber",ValorParametro=pr.NumeroDocumento,TipoParametro=DbType.String,Direcion=ParameterDirection.Input},
                        new ParametrosSQL{NombreParametro="@intDocumentTypeID",ValorParametro=pr.TipoDocumento,TipoParametro=DbType.Int32,Direcion=ParameterDirection.Input},
                        new ParametrosSQL{NombreParametro="@strCountryIataCode",ValorParametro=pr.Pais,TipoParametro=DbType.String,Direcion=ParameterDirection.Input},
                        new ParametrosSQL{NombreParametro="@strCityIataCode",ValorParametro=pr.Ciudad,TipoParametro=DbType.String,Direcion=ParameterDirection.Input},
                        new ParametrosSQL{NombreParametro="@strPhoneNumber",ValorParametro=pr.Telefono,TipoParametro=DbType.String,Direcion=ParameterDirection.Input},
                        new ParametrosSQL{NombreParametro="@strFaxNumber",ValorParametro=pr.Fax,TipoParametro=DbType.String,Direcion=ParameterDirection.Input},
                        new ParametrosSQL{NombreParametro="@strAddress",ValorParametro=pr.Direccion,TipoParametro=DbType.String,Direcion=ParameterDirection.Input},
                        new ParametrosSQL{NombreParametro="@strMobilePhoneNumber",ValorParametro=pr.TelefonoMovil,TipoParametro=DbType.String,Direcion=ParameterDirection.Input},
                        new ParametrosSQL{NombreParametro="@strEmail",ValorParametro=pr.CorreoElectronico,TipoParametro=DbType.String,Direcion=ParameterDirection.Input},
                        new ParametrosSQL{NombreParametro="@intTaxPayerTypeID",ValorParametro=pr.TipoContribuyente,TipoParametro=DbType.Int32,Direcion=ParameterDirection.Input},
                        new ParametrosSQL{NombreParametro="@intActividad",ValorParametro=pr.ActividadEconomicaDIAN,TipoParametro=DbType.Int32,Direcion=ParameterDirection.Input},
                    
                        new ParametrosSQL{NombreParametro="@blnControlaStockTkt",ValorParametro=pr.ControlaStockdeTiquetes,TipoParametro=DbType.Boolean,Direcion=ParameterDirection.Input},
                        new ParametrosSQL{NombreParametro="@blnControlaStockVoucher",ValorParametro=pr.ControlaStockdeVoucher,TipoParametro=DbType.Boolean,Direcion=ParameterDirection.Input},
                        new ParametrosSQL{NombreParametro="@blnReportInterBSP",ValorParametro=pr.ReportaVentasInternacionalesBSP,TipoParametro=DbType.Boolean,Direcion=ParameterDirection.Input},
                        new ParametrosSQL{NombreParametro="@blnReportNalBSP",ValorParametro=pr.ReportaVentasNacionalesBSP,TipoParametro=DbType.Boolean,Direcion=ParameterDirection.Input},
                        new ParametrosSQL{NombreParametro="@blnIncluyeVoucherReport",ValorParametro=pr.IncluyeVouchersReporte,TipoParametro=DbType.Boolean,Direcion=ParameterDirection.Input},
                        new ParametrosSQL{NombreParametro="@strSupplierCode",ValorParametro=pr.CodigoProveedor,TipoParametro=DbType.String,Direcion=ParameterDirection.Input},
                        new ParametrosSQL {NombreParametro = "@strSupplierAcronym", ValorParametro = pr.Sigla, TipoParametro = DbType.String, Direcion = ParameterDirection.Input}                                     
                        };

                        var r = ac.ExecProc(conexion, "CargaAutomaticaTerceros", prmtrosProveedor);
                        if (r == "4")
                            updatedProveedores++;
                        else if (r == "0")
                            insertedProveedores++;
                        else if (r.StartsWith("Error"))
                        {
                            ErrorMessage = r;
                            throw new Exception();
                        }

                    }
                    return true;
                }
                catch (Exception)
                {
                    result.Clear();
                    result.Add(new KeyValuePair<string, int>(ErrorMessage, -1));
                    ac.RollBack();
                    return false;
                }
            }
            else
            {
                result.Clear();
                result.Add(new KeyValuePair<string, int>("Hoja Proveedores no diligenciada!", -1));
                return false;
            }
        }
    }
}

