using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace IntegraTypes.Mercado
{
    public class ElectronicBillingState
    {
        public RepresentationConsult consultar { get; set; }
        public ElectronicBillingState()
        {
            consultar = new RepresentationConsult();
        }
    }

    public class RepresentationConsult:Document 
    {
        public DataState data { get; set; }
        public RepresentationConsult()
        {
            data = new DataState();
        }
    }

    public class DataState:Data
    {
        public string cufe { get; set; }

    }
}
