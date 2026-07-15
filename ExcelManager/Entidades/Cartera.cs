using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using LinqToExcel.Attributes;

namespace CargaAutomaticaTercerosSaldos.Entidades
{
    class Cartera : Saldo
    {
        [ExcelColumn("*Fecha Vencimiento (dd/mm/aaaa)")]
        public DateTime FechaVencimiento { get; set; }
    }
}
