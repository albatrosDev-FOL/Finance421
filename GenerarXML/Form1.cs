using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;

namespace GenerarXML
{
    public partial class Form1 : Form
    {
        public Collection ObjParameters;
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //int NoteID = Convert.ToInt32(txtNotaID.Text);
            //txtXML.Text = GenerateCUFENote(NoteID).OuterXml.ToString();


            DataSet dsXML = new DataSet();


            DB_Component_V2.DataBaseCompV2.clsDbOperation odb = new DB_Component_V2.DataBaseCompV2.clsDbOperation();
            odb.UDLFile = System.Environment.SystemDirectory + @"\DatabasesConnections\" + "BackOffice.udl";
            odb.SPName = "SP_LOADFGENERAR";
            odb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset;
            ObjParameters = new Collection();

            if (odb.ExecuteSP(ref ObjParameters))
            {
                dsXML = odb.Dataset;
            }
            int NoteID = 0;
            string rutaCarpeta = @"C:\DestinoArchivosXml"; // Asegúrate de que esta carpeta exista

            // Crear el directorio si no existe
            if (!Directory.Exists(rutaCarpeta))
            {
                Directory.CreateDirectory(rutaCarpeta);
            }
            foreach (DataRow dr in dsXML.Tables[0].Rows)
            {
                NoteID = Convert.ToInt32(dr["NoteID"]);
              

                // 2. Aquí llamas a tu método actual que devuelve el string XML
                string contenidoXml = GenerateCUFENote(NoteID).OuterXml.ToString();

                // 3. Definir el nombre del archivo (puedes usar un ID de la fila si existe)
                string nombreArchivo = $"Archivo_{NoteID}.xml";
                string rutaCompleta = Path.Combine(rutaCarpeta, nombreArchivo);

                // 4. Escribir el archivo plano
                File.WriteAllText(rutaCompleta, contenidoXml, Encoding.UTF8);
            }
        }
        public void AddParameter(String Name, DbType Type, String Value, System.Data.ParameterDirection Direction)
        {
            System.Data.SqlClient.SqlParameter oParam = new System.Data.SqlClient.SqlParameter
            {
                ParameterName = Name,
                DbType = Type,
                Value = Value,
                Direction = Direction
            };
            ObjParameters.Add(oParam);

        }
        public XmlDocument GenerateCUFENote(int NoteId)
        {
            DataSet dsXML = new DataSet();

            XmlDocument xmlInvoice = new XmlDocument();
            IntegraUtil.ElectronicBillingXMLMercado objXMLMercado = new IntegraUtil.ElectronicBillingXMLMercado();
            try
            {

                DB_Component_V2.DataBaseCompV2.clsDbOperation odb = new DB_Component_V2.DataBaseCompV2.clsDbOperation();
                odb.UDLFile = System.Environment.SystemDirectory + @"\DatabasesConnections\" + "BackOffice.udl";
                odb.SPName = "FE_loadInfoNoteXML";
                odb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset;
                ObjParameters = new Collection();

                AddParameter("@idNote", DbType.Int32, NoteId.ToString(), ParameterDirection.Input);

                if (odb.ExecuteSP(ref ObjParameters))
                {
                    dsXML = odb.Dataset;
                }
                xmlInvoice = objXMLMercado.ObtenerXML("Amadeus_AITM_FE", "aitm_fe", "http://www.w3.org/2001/Amadeus_AITM_FE", dsXML, true);



            }
            catch (Exception ex)
            {

            }
            return xmlInvoice;

        }
    }
}
