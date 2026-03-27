using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DALL.DTOs
{
    public class ArticuloEntradaDTO
    {
        public int ArticuloID { get; set; }
        public string Nombre { get; set; }
        public string Presentacion { get; set; }
        public int Cantidad { get; set; }
        public DateTime FechaVencimiento { get; set; } // Necesario
        public string Lote { get; set; }
    }
}
