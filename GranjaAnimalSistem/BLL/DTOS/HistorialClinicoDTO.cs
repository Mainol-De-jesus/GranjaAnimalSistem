using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.DTOS
{
    public class HistorialClinicoDTO
    {
        public int AnimalID { get; set; }
        public string Especie { get; set; }
        public string Raza { get; set; }

        public DateTime FechaDiagnostico { get; set; }
        public string Condicion { get; set; }
        public string UsuarioDiagnostico { get; set; }
        public string ObservacionesDiagnostico { get; set; }

        public List<EnfermedadDTO> Enfermedades { get; set; }
        public TratamientoDTO Tratamiento { get; set; }
        public List<AplicacionDTO> Aplicaciones { get; set; }
        public EvolucionDTO Evolucion { get; set; }
    }
}
