using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace IntegraMenu
{
    class clsOptions
    {
        private string ruta;
        public clsOptions()
        {
        }

        public clsOptions(string Ruta)
        {
            ruta = Ruta;

        }

        public string Ruta
        {
            get
            {
                return ruta;
            }
            set
            {
                ruta = value;
            }
        }
    }
}
