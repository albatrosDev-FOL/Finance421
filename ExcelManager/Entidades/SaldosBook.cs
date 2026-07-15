using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CargaAutomaticaTercerosSaldos.Entidades
{
    class SaldosBook
    {
        public List<Contabilidad> ContabilidadL { get; set; }
        public List<Cartera> CarteraL { get; set; }
        public List<Deposito> DepositoL { get; set; }
    }
}
