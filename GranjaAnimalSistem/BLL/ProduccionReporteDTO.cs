using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class ProduccionReporteDTO
    {
        public int ProduccionID { get; set; }
        public string NombreAnimal { get; set; }
        public string TipoProduccion { get; set; }
        public decimal Cantidad { get; set; }
        public string Unidad { get; set; }
        public string Calidad { get; set; }
        public string Condicion { get; set; }
        public DateTime FechaProduccion { get; set; }
        public DateTime? FechaVencimiento { get; set; }
        public string Observaciones { get; set; }
    }
}
