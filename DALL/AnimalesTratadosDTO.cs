using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DALL
{
    public class AnimalesTratadosDTO
    {
        public int TratamientoID { get; set; }
        public int AnimalID { get; set; }
        public string Animal { get; set; }
        public string Enfermedad { get; set; }
        public string TipoTratamiento { get; set; }
        public string Medicamento { get; set; }
        public string DosisAplicada { get; set; }
        public string Medida { get; set; }
        public DateTime FechaAplicacion { get; set; }
        public DateTime FechaRegistro { get; set; }
        public int UsuarioID { get; set; }
    }
}
