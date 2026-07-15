using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace IntegraServices.Mercado.Innapsis.Model
{
   public class ResponsePayroll
    {

        public string id { get; set; }
        public string cune { get; set; }
        public string trackId { get; set; }
        public string statusCode { get; set; }
        public string statusMessage { get; set; }
        public bool succeeded { get; set; }
        public int reasonCode { get; set; }
        public string reason { get; set; }
        public object messages { get; set; }
        public string jsonresponse { get; set; }

    }
}
