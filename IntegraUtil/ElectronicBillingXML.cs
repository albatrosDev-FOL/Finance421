using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace IntegraUtil
{
    public abstract class ElectronicBillingXML
    {
        //public abstract XmlDocument ObtenerXML(string tagRaiz, string namEspace, string namEspaceUri, Boolean NameSpaceRaiz = true);
        //public abstract XmlDocument ObtenerXML(string tagRaiz, string namEspace, string namEspaceUri, DataSet dsXML, Boolean NameSpaceRaiz = true);
        public abstract void GenerarXML(ref XmlDocument xmlDoc, XmlElement xmlElementPadre, DataSet dsXML, string padre, int indexTabla, string idColumn, int tipoOperacion, string namEspace, string namEspaceUri);
        /*
        public abstract string GeneraCUFEInvoice(int InvoiceID, string numberInvoice, int idProveedor, string nameSpaceDoc, string nameRoot, string prefijo, Boolean nameSpaceRoot);
        public abstract string GeneraCUFENote(int NoteID, string numberNote, int idProveedor, string nameSpaceDoc, string nameRoot, string prefijo, Boolean nameSpaceRoot);
        */
        public XmlDocument ObtenerXML(string tagRaiz, string namEspace, string namEspaceUri, DataSet dsXML, Boolean nameSpaceRaiz = true)
        {
            try
            {
                //Se crea el objeto XML principal
                XmlDocument xmlDoc = new XmlDocument();
                //XmlDeclaration xmlDeclaration = xmlDoc.CreateXmlDeclaration("1.0", "UTF-8", null);
                XmlDeclaration xmlDeclaration = xmlDoc.CreateXmlDeclaration("1.0", "UTF-16", null);
                //XmlElement root = xmlDoc.DocumentElement;
                XmlElement root = xmlDoc.DocumentElement;
                xmlDoc.InsertBefore(xmlDeclaration, root);
                //xmlDoc.DocumentElement.SetAttribute("xmlns:xsi", "http://www.w3.org/2001/XMLSchema-instance");
                //xmlDoc.DocumentElement.SetAttribute("xmlns:"+ namEspace, "http://www.w3.org/2001/"+ namEspace);

                //Cjaramillo - Se especifica en caso de que el tag raiz no posea prefijo
                //XmlElement xmlElementRaiz = xmlDoc.CreateElement(tagRaiz);
                XmlElement xmlElementRaiz;
                
                if (nameSpaceRaiz)
                {
                    xmlElementRaiz = xmlDoc.CreateElement(namEspace, tagRaiz, namEspaceUri);
                    xmlElementRaiz.SetAttribute("xmlns:xsi", "http://www.w3.org/2001/XMLSchema-instance");
                    xmlElementRaiz.SetAttribute("xmlns:" + namEspace, namEspaceUri);
                }
                else
                {
                    xmlElementRaiz = xmlDoc.CreateElement(tagRaiz);
                }
                AgregarNodoXML(null, xmlElementRaiz, xmlDoc, null);
                //DataSet dsXML = ObjElectronicBillingDAL.InformacionFactura();
                for (int i = 0; i < dsXML.Tables.Count; i++)
                {

                    string[] columnNames = dsXML.Tables[i].Columns.Cast<DataColumn>()
                                 .Select(x => x.ColumnName)
                                 .ToArray();
                    //Se revisa que la tabla solo tenga un _id y no id_ para identificar que es una tabla padre raiz
                    if (columnNames.Where(c => !c.Contains("_id_")).Where(c => c.Contains("id_")).Count().Equals(0))
                    {
                        //int tipoOperacion = (dsXML.Tables[i].Rows.Count == 1) ? 1 : 2;
                        int tipoOperacion = 2;
                        GenerarXML(ref xmlDoc, xmlElementRaiz, dsXML, "", i, "", tipoOperacion, namEspace, namEspaceUri);
                    }

                }
                return xmlDoc;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /*
        public XmlDocument ObtenerXML(string tagRaiz, string namEspace, string namEspaceUri, DataSet dsXML)
        {
            try
            {
                //Se crea el objeto XML
                XmlDocument xmlDoc = new XmlDocument();
                XmlDeclaration xmlDeclaration = xmlDoc.CreateXmlDeclaration("1.0", "UTF-8", null);
                //XmlElement root = xmlDoc.DocumentElement;
                XmlElement root = xmlDoc.DocumentElement;
                xmlDoc.InsertBefore(xmlDeclaration, root);
                //xmlDoc.DocumentElement.SetAttribute("xmlns:xsi", "http://www.w3.org/2001/XMLSchema-instance");
                //xmlDoc.DocumentElement.SetAttribute("xmlns:"+ namEspace, "http://www.w3.org/2001/"+ namEspace);
                XmlElement xmlElementRaiz = xmlDoc.CreateElement(namEspace, tagRaiz, namEspaceUri);
                xmlElementRaiz.SetAttribute("xmlns:xsi", "http://www.w3.org/2001/XMLSchema-instance");
                xmlElementRaiz.SetAttribute("xmlns:" + namEspace, namEspaceUri);
                AgregarNodoXML(null, xmlElementRaiz, xmlDoc, null);
                //DataSet dsXML = ObjElectronicBillingDAL.InformacionFactura();
                for (int i = 0; i < dsXML.Tables.Count; i++)
                {

                    string[] columnNames = dsXML.Tables[i].Columns.Cast<DataColumn>()
                                 .Select(x => x.ColumnName)
                                 .ToArray();
                    //Se revisa que la tabla solo tenga un _id y no id_ para identificar que es una tabla padre raiz
                    if (columnNames.Where(c => !c.Contains("_id_")).Where(c => c.Contains("id_")).Count().Equals(0))
                    {
                        //int tipoOperacion = (dsXML.Tables[i].Rows.Count == 1) ? 1 : 2;
                        int tipoOperacion = 2;
                        GenerarXML(ref xmlDoc, xmlElementRaiz, dsXML, "", i, "", tipoOperacion, namEspace, namEspaceUri);
                    }

                }
                return xmlDoc;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        /// <summary>
        /// Metodo que construye el XML recursivamente a partir de un DataSet
        /// </summary>
        /// <param name="xmlDoc">XML del documento</param>
        /// <param name="xmlElementPadre">XML del ultimo padre</param>
        /// <param name="dsXML">DataSet que se desea representar en XML</param>
        /// <param name="padre">Valor del nodo padre con el cual se realia la busqueda en los nodos hijos</param>
        /// <param name="indexTabla">Indice de la tabla desde donde se empieza a realizar la construccion del XML</param>
        /// <param name="idColumn">Nombre de la colunma padre con la que se realiza la relacion entre tablas</param>
        /// <param name="tipoOperacion">1->Agrupacion, 2->Lista</param>
        private void GenerarXML(ref XmlDocument xmlDoc, XmlElement xmlElementPadre, DataSet dsXML, string padre, int indexTabla, string idColumn, int tipoOperacion, string namEspace, string namEspaceUri)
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
                            if (tipoOperacion.Equals(1))
                            {
                                foreach (DataRow row in drRowChilds)
                                {

                                    XmlElement xmlElementHijo = xmlDoc.CreateElement(namEspace, nameTagLista, namEspaceUri);
                                    AgregarNodoXML(xmlElementPadre, xmlElementHijo, xmlDoc, null);

                                    for (int i = 0; i < row.Table.Columns.Count; i++)
                                    {
                                        nombreColumna = row.Table.Columns[i].ColumnName;
                                        if (!nombreColumna.Contains("id_"))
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
        */
        /// <summary>
        /// Retorna el plural de una palabra
        /// </summary>
        /// <param name="nameTagLista"></param>
        /// <returns></returns>
        public string PluralizarPalabra(string nameTagLista)
        {
            try
            {
                //CultureInfo ci = new CultureInfo("es");
                //PluralizationService ps = PluralizationService.CreateService(ci);
                char letra = char.Parse(nameTagLista.Substring((nameTagLista.Length - 1), 1));
                Boolean vocal = "aeiouAEIOU".IndexOf(letra) >= 0;
                if (vocal)
                    return nameTagLista + "s";
                else
                    return nameTagLista + "es";
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        /// <summary>
        /// Agrega un nodo a un XmlElement, teniendo en cuenta un nodo padre y un nodo hijo
        /// </summary>
        /// <param name="xmlElementPadre"></param>
        /// <param name="xmlElementHijo"></param>
        /// <param name="xmlDoc"></param>
        /// <param name="xmlText"></param>
        public void AgregarNodoXML(XmlElement xmlElementPadre, XmlElement xmlElementHijo, XmlDocument xmlDoc, XmlText xmlText)
        {
            try
            {
                if (xmlText != null)
                {
                    xmlElementHijo.AppendChild(xmlText);
                }
                if (xmlElementPadre == null)
                {
                    xmlDoc.AppendChild(xmlElementHijo);
                }
                else
                {
                    xmlElementPadre.AppendChild(xmlElementHijo);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
