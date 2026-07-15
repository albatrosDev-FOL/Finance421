using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using LinqToExcel.Attributes;

namespace CargaAutomaticaTercerosSaldos.Entidades
{
    class Saldo
    {
        [ExcelColumn("*Número")]
        public string Numero { get; set; }

        [ExcelColumn("*Moneda")]
        public string Moneda { get; set; }

        [ExcelColumn("*TRM")]
        public Decimal TRM { get; set; }

        [ExcelColumn("*Sucursal")]
        public Int32 Sucursal { get; set; }

        [ExcelColumn("*Fecha (dd/mm/aaaa)")]
        public DateTime Fecha { get; set; }

        [ExcelColumn("*Valor  Total")]
        public Decimal Valor { get; set; }

        [ExcelColumn("*Cliente")]
        public string cliente { get; set; }
    }
}
