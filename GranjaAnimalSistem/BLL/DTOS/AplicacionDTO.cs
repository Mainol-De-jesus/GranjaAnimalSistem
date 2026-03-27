using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.DTOS
{
    public class AplicacionDTO
    {
        public string Medicamento { get; set; }
        public DateTime FechaAplicacion { get; set; }
        public decimal DosisAplicada { get; set; }
        public string Medida { get; set; }
        public string UsuarioAplicador { get; set; }
        public string Observaciones { get; set; }
    }
}
