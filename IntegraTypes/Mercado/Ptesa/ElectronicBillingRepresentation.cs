using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace IntegraTypes.Mercado
{
    public class ElectronicBillingRepresentation
    {
        public DocumentRepresentation cargarRG { get; set; }
        public ElectronicBillingRepresentation()
        {
            cargarRG = new DocumentRepresentation();
        }
    }

    public class DocumentRepresentation : Document
    {
        public DataRepresentation data { get; set; }
        public DocumentRepresentation()
        {
            data = new DataRepresentation();
        }

    }
    public class DataRepresentation : Data
    {
        public string cufe { get; set; }
        public string numeroDocumento { get; set; }

        public string numeroDocumentoAsociado { get; set; }
        public Representation representacion { get; set; }

        public DataRepresentation()
        {
            representacion = new Representation();
        }
    }
    public class Representation
    {
        public string archivo{ get; set; }
    }
}