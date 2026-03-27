using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.DTOS
{
    public class UsuarioDTO
    {
        public int ID { get; set; }
        public string Nombre { get; set; }
        public string Cedula { get; set; }
        public string CorreoElec { get; set; }
        public string Contraseña { get; set; }
        public string Direccion { get; set; }
        public string Rol { get; set; }
        public string Estatus { get; set; }
        public DateTime? Fecha_registro { get; set; } // ✅ nullable
        public bool Bloqueado { get; set; }

    }
}
