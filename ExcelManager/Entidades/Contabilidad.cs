using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using LinqToExcel.Attributes;

namespace CargaAutomaticaTercerosSaldos.Entidades
{
	class Contabilidad
	{
        [ExcelColumn("*Cuenta Contable")]
        public string CuentaContable { get; set; }

        [ExcelColumn("*Tercero")]
        public string Tercero { get; set; }
        
        [ExcelColumn("*Centro de Costo")]
        public string CentroCosto { get; set; }

        [ExcelColumn("Tipo Movimiento Crédito")]
        public decimal Credito { get; set; }

        [ExcelColumn("Tipo Movimiento Débito")]
        public decimal Debito { get; set; }

        [ExcelColumn("*Fecha (dd/mm/aaaa)")]
        public DateTime? Fecha { get; set; }
	}
}
