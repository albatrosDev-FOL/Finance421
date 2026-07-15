using System;
using System.Linq;
using System.Text;
using LinqToExcel.Attributes;
using System.Collections.Generic;

namespace CargaAutomaticaTercerosSaldos.Hojas
{
    class Proveedor : Tercero
    {

        [ExcelColumn("*Código del Proveedor")]
        public string CodigoProveedor { get; set; }

        [ExcelColumn("*Sigla")]
        public string Sigla { get; set; }

        [ExcelColumn("*Naturaleza Jurídica")]
        public string NaturalezaJuridica { get; set; }

        [ExcelColumn("*Controla Stock de Tiquetes")]
        public bool ControlaStockdeTiquetes { get; set; }

        [ExcelColumn("*Controla Stock de Voucher")]
        public bool ControlaStockdeVoucher { get; set; }

        [ExcelColumn("*Reporta ventas Internacionales al BSP")]
        public bool ReportaVentasInternacionalesBSP { get; set; }

        [ExcelColumn("*Reporta ventas Nacionales al BSP")]
        public bool ReportaVentasNacionalesBSP { get; set; }

        [ExcelColumn("*Incluye Vouchers en el Reporte")]
        public bool IncluyeVouchersReporte { get; set; }
        
    }
}
