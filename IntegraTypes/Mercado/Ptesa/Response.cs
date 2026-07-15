using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace IntegraTypes.Mercado
{
    public partial class Response
    {
        public string CodigoRespuesta { get; set; }
        public string MensajeRespuesta { get; set; }
        public string Estado { get; set; }
        public string MotivoRechazo { get; set; }
        public string NumeroDocumento { get; set; }
    }
}
