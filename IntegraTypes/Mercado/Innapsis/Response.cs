using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


namespace IntegraTypes.Mercado
{
    public partial class Response
    {
        public string CodigoError { get; set; }
        public string MensajeError { get; set; }
        public string CodigoRechazo { get; set; }
    }
}
