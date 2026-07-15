using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CargaAutomaticaTercerosSaldos.Hojas;

namespace CargaAutomaticaTercerosSaldos.Entidades
{
    class TercerosBook
    {
        public List<Vendedor> VendedorSheet { get; set; }
        public List<Tiqueteador> TiqueteadorSheet { get; set; }
        public List<Cliente> ClienteSheet { get; set; }
        public List<Proveedor> ProveedorSheet { get; set; }
    }
}
