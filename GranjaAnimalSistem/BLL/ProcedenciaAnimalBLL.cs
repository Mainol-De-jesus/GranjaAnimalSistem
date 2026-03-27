using DALL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class ProcedenciaAnimalBLL
    {

        public static List<Procedencia> ListadoProcednecias = new List<Procedencia>();
        private static GestionAnimalesDBEntities db = new GestionAnimalesDBEntities();

        public static List<Procedencia> GetAllProcedencia()
        {
            ListadoProcednecias = db.Procedencia.ToList();
            return ListadoProcednecias;
        }
    }
}