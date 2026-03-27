using DALL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DALL.Extensiones
{
    public static class ExtensionesDetalleCompra
    {
        public static decimal? CalcularSubtotal(this DetalleComprasArticulos detalle)
        {
            if (detalle != null && detalle.Cantidad.HasValue && detalle.PrecioUnitario.HasValue)
            {
                return detalle.Cantidad.Value * detalle.PrecioUnitario.Value;
            }
            return 0; // O algún otro valor por defecto
        }
    }
}
