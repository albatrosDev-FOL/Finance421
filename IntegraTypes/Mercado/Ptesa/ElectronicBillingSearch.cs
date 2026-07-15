using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace IntegraTypes.Mercado
{
    public class ElectronicBillingSearch
    {
        public DocumentSearch validarDocumento { get; set; }
        public ElectronicBillingSearch()
        {
            validarDocumento = new DocumentSearch();
        }
    }

    public class DocumentSearch : Document
    {
        public DataSearch data { get; set; }
        public DocumentSearch()
        {
            data = new DataSearch();
        }
    }

    public class DataSearch : Data
    {
        public string numeroDocumento { get; set; }
        public string numeroDocumentoAsociado { get; set; }
        public string numeroIdentificacionAdq { get; set; }
        public string numeroIdentificacionObl { get; set; }
        public string tipoIdentificacionAdq { get; set; }
        public string tipoIdentificacionObl { get; set; }
    }
}
