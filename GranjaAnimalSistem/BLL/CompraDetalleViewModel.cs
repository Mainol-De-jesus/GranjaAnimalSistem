using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
   public class CompraDetalleViewModel
    {

        public int CompraArticuloID { get; set; }
        public int ArticuloID { get; set; }
        public DateTime FechaCompra { get; set; }
        public DateTime FechaRegistroCompra { get; set; }
        public string ProveedorNombre { get; set; } // Assuming your Proveedor entity has a 'Nombre' property
        public string ArticuloNombre { get; set; }   // Assuming your Articulo entity has a 'NOMBRE' property
        public string TipoArticulo { get; set; }
        public string Descripcion { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal Subtotal { get; set; }
        public int UsuarioID { get; set; }
        // Add other relevant properties as needed
    }
}
