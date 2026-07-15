using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;

namespace CargaAutomaticaTercerosSaldos.DAL
{
    [Serializable()]
    public class ParametrosSQL
    {
        public string NombreParametro { get; set; }
        public object ValorParametro { get; set; }
        public DbType TipoParametro { get; set; }
        public ParameterDirection Direcion { get; set; }
        
    }
}
