using System;
using System.Linq;
using System.Text;
using LinqToExcel.Attributes;
using System.Collections.Generic;

namespace CargaAutomaticaTercerosSaldos.Hojas
{
    class Cliente : Tercero
    {
        [ExcelColumn("*Tipo Cliente")]
        public int TipoCliente { get; set; }

        [ExcelColumn("*Vendedor")]
        public Vendedor Vendedor { get; set; }

        [ExcelColumn("*Tiqueteador")]
        public Tiqueteador Tiqueteador { get; set; }
    }
}
