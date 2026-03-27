using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.DTOS
{
    public class EvolucionDTO
    {
        public string Estado { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime? FechaRecuperacion { get; set; }
        public string Observaciones { get; set; }
    }
}
