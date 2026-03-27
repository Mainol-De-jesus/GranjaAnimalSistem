using DALL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
   public class TipoProduccionBLL
    {
        public static List<TipoProduccion> ListadoTiposProducciones = new List<TipoProduccion>();
        private static GestionAnimalesDBEntities db = new GestionAnimalesDBEntities();



        public static List<TipoProduccion> GetAllProducciones()
        {
            ListadoTiposProducciones = db.TipoProduccion.ToList();
            return ListadoTiposProducciones;
        }

        public static void Buscar(string Criterio)
        {


            ListadoTiposProducciones = db.TipoProduccion.Where(e => e.Nombre.Contains(Criterio)).ToList();

        }
    }
}
