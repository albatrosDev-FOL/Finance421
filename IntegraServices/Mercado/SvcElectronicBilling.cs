using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;

namespace IntegraServices.Mercado
{
    public abstract class SvcElectronicBilling
    {
        public string UrlElectronicBilling;
        public int TimeOutCufe{ get; set; }
        public int TimeOutGeneral{ get; set; }

        public abstract string PostDocumentoFirma(string paramsBody);
        public abstract string PostRepresentacionFirma(string paramsBody);
        public abstract Boolean VerifyStatusPage();
        public abstract string PostStates(string requestBody);
    }
}