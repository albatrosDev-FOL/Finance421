using System;
using System.Linq;
using System.Text;
using LinqToExcel.Attributes;
using System.Collections.Generic;

namespace CargaAutomaticaTercerosSaldos.Hojas
{
    public class Tercero
    {
        [ExcelColumn("*Nombres")]
        public string Nombres { get; set; }

        [ExcelColumn("*Apellidos")]
        public string Apellidos { get; set; }

        [ExcelColumn("*Numero Documento")]
        public string NumeroDocumento { get; set; }

        [ExcelColumn("*Tipo Documento")]
        public int TipoDocumento { get; set; }

        [ExcelColumn("*Pais")]
        public string Pais { get; set; }

        [ExcelColumn("*Ciudad")]
        public string Ciudad { get; set; }

        [ExcelColumn("*Teléfono")]
        public string Telefono { get; set; }

        [ExcelColumn("Fax")]
        public string Fax { get; set; }

        [ExcelColumn("*Dirección")]
        public string Direccion { get; set; }

        [ExcelColumn("Teléfono Móvil")]
        public string TelefonoMovil { get; set; }

        [ExcelColumn("Correo Electrónico")]
        public string CorreoElectronico { get; set; }

        [ExcelColumn("*Actividad Económica DIAN")]
        public int ActividadEconomicaDIAN { get; set; }

        [ExcelColumn("*Tipo Contribuyente")]
        public int TipoContribuyente { get; set; }
    }
}
