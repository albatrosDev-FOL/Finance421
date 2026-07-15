using IntegraExecDAL;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Linq;
using System.Text;
using System.Xml;

namespace IntegraUtil
{
    public class ElectronicBillingXMLAlkosto:ElectronicBillingXML
    {
        /// <summary>
        /// Metodo que construye el XML recursivamente a partir de un DataSet
        /// </summary>
        /// <param name="xmlDoc">XML del documento</param>
        /// <param name="xmlElementPadre">XML del ultimo padre</param>
        /// <param name="dsXML">DataSet que se desea representar en XML</param>
        /// <param name="padre">Valor del nodo padre con el cual se realia la busqueda en los nodos hijos</param>
        /// <param name="indexTabla">Indice de la tabla desde donde se empieza a realizar la construccion del XML</param>
        /// <param name="idColumn">Nombre de la colunma padre con la que se realiza la relacion entre tablas</param>
        /// <param name="tipoOperacion">0-> Campos raiz, 1->Agrupacion, 2->Lista</param>
        public override void GenerarXML(ref XmlDocument xmlDoc, XmlElement xmlElementPadre, DataSet dsXML, string padre, int indexTabla, string idColumn, int tipoOperacion, string namEspace, string namEspaceUri)
        {
            try
            {
                DataRow[] drRowChilds = null;

                string nombreColumna = "";
                if (dsXML.Tables.Count > indexTabla)
                {
                    string[] columnNames = dsXML.Tables[indexTabla].Columns.Cast<DataColumn>()
                                    .Select(x => x.ColumnName)
                                    .ToArray();
                    //Se valida si la tabla tiene el campo de TipoEstructuraXML para revisar si es una agrupacion o si es una lista
                    if (columnNames.Where(c => c.Equals("TipoEstructuraXML")).Count() > 0)
                    {
                        if (dsXML.Tables[indexTabla].Rows.Count > 0)
                        {
                            tipoOperacion = Convert.ToInt32(dsXML.Tables[indexTabla].Rows[0]["TipoEstructuraXML"].ToString());
                        }
                        else
                        {
                            tipoOperacion = 1;
                        }
                    }
                    if (!padre.Equals(""))
                    {
                        if (columnNames.Where(c => c.Equals(idColumn)).Count() > 0)
                        {
                            drRowChilds = dsXML.Tables[indexTabla].Select(idColumn + "=" + padre);
                        }
                    }
                    else
                    {
                        drRowChilds = dsXML.Tables[indexTabla].Select();
                    }

                    if (drRowChilds != null)
                    {

                        string idColumnPadre = columnNames.Where(c => c.Contains("_id_")).FirstOrDefault().ToString();
                        string idColumnRelacion = idColumnPadre.Substring(1, idColumnPadre.Length - 1);
                        string nameTagLista = idColumnPadre.Replace("_id_", "");
                        if (tipoOperacion.Equals(2))
                        {
                            string nameTagListaPlural = PluralizarPalabra(nameTagLista);
                            XmlElement xmlElementHijo = xmlDoc.CreateElement(namEspace, nameTagListaPlural, namEspaceUri);
                            AgregarNodoXML(xmlElementPadre, xmlElementHijo, xmlDoc, null);
                            GenerarXML(ref xmlDoc, xmlElementHijo, dsXML, padre, indexTabla, idColumn, 1, namEspace, namEspaceUri);
                        }
                        else
                        {
                            if (tipoOperacion.Equals(1) || tipoOperacion.Equals(0))
                            {
                                foreach (DataRow row in drRowChilds)
                                {
                                    XmlElement xmlElementHijo = null;
                                    if (tipoOperacion.Equals(1))
                                    {
                                        xmlElementHijo = xmlDoc.CreateElement(namEspace, nameTagLista, namEspaceUri);
                                        AgregarNodoXML(xmlElementPadre, xmlElementHijo, xmlDoc, null);

                                    }
                                    else
                                    {
                                        xmlElementHijo = xmlElementPadre;
                                    }

                                    for (int i = 0; i < row.Table.Columns.Count; i++)
                                    {
                                        nombreColumna = row.Table.Columns[i].ColumnName;
                                        if (!nombreColumna.Contains("id_") && !nombreColumna.Equals("TipoEstructuraXML"))
                                        {
                                            XmlElement xmlElementValor = xmlDoc.CreateElement(namEspace, nombreColumna, namEspaceUri);
                                            XmlText xmlText = xmlDoc.CreateTextNode(row[i].ToString());
                                            AgregarNodoXML(xmlElementHijo, xmlElementValor, xmlDoc, xmlText);
                                        }
                                        //Si es la ultima columna del registro, revisamos si el registro tiene mas registros hijo
                                        if (i == row.Table.Columns.Count - 1)
                                        {
                                            for (int tabla = indexTabla + 1; tabla < dsXML.Tables.Count; tabla++)
                                            {
                                                GenerarXML(ref xmlDoc, xmlElementHijo, dsXML, row[idColumnPadre].ToString(), tabla, idColumnRelacion, 2, namEspace, namEspaceUri);
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        /*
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
        public override string GeneraCUFEInvoice(int InvoiceID, string numberInvoice, int idProveedor, string nameSpaceDoc, string nameRoot, string prefijo, Boolean nameSpaceRoot)
        {
            DataSet dsXML;
            XmlDocument xmlInvoice;
            String nameSpaceUrlAlkosto = "";
            int nameSpaceRootAlkosto = 1;

            SqlServerHelper objDatabase = new SqlServerHelper("Conex_Bos");
            try
            {
                Dictionary<string, object> dictionary = new Dictionary<string, object>();
                dictionary.Add("@InvoiceId", InvoiceID);
                dsXML = objDatabase.ConsultarSP("FE_loadInfoInvoiceXMLAlkosto", dictionary);
                xmlInvoice = ObtenerXML(nameRoot, prefijo, nameSpaceDoc, dsXML, nameSpaceRoot);
                WebServiceSupplierEB.ClientWS GetCufe = new WebServiceSupplierEB.ClientWS();
                return GetCufe.CreateCUFEWS(numberInvoice, xmlInvoice, 2);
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
        public override string GeneraCUFENote(int NoteID, string numberNote, int idProveedor, string nameSpaceDoc, string nameRoot, string prefijo, Boolean nameSpaceRoot)
        {
            DataSet dsXML;
            XmlDocument xmlNote;
            String nameSpaceUrlAlkosto = "";
            int nameSpaceRootAlkosto = 1;

            SqlServerHelper objDatabase = new SqlServerHelper("Conex_Bos");
            try
            {
                Dictionary<string, object> dictionary = new Dictionary<string, object>();
                dictionary.Add("@NoteId", NoteID);
                dsXML = objDatabase.ConsultarSP("FE_loadInfoDCNoteXMLAlkosto", dictionary);
                xmlNote = ObtenerXML(nameRoot, prefijo, nameSpaceDoc, dsXML, nameSpaceRoot);
                WebServiceSupplierEB.ClientWS GetCufe = new WebServiceSupplierEB.ClientWS();
                return GetCufe.CreateCUFEWS(numberNote, xmlNote, 7);
                //return "";
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
        */
    }
}
