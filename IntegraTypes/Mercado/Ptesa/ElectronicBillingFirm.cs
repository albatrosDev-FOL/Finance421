using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace IntegraTypes.Mercado
{
    public class ElectronicBillingFirm
    {
        public DocumentFirm documento { get; set; }
        public ElectronicBillingFirm()
        {
            documento = new DocumentFirm();
        }
    }

    public class DocumentFirm : Document
    {
        public DataFirm data { get; set; }
        public DocumentFirm()
        {
            data = new DataFirm();
        }

    }
    public class DataFirm : Data
    {
        public string mensajeBase64 { get; set; }
        public string numeroDocumento { get; set; }

        public string numeroDocumentoAsociado { get; set; }

        

    }
}