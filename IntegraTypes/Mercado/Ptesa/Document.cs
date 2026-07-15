using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace IntegraTypes.Mercado
{
    public class Document
    {
        public Access acceso { get; set; }
        public Document()
        {
            acceso = new Access();
        }
    }
}