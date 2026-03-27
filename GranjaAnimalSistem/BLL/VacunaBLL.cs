using DALL.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
   public class VacunaBLL
    {

        GestionAnimalesDBEntities db = new GestionAnimalesDBEntities();

        public static bool GuardarVacunaCompleta(Vacuna vacuna, List<DetalleVacuna> detalles)
        {
        
                using (var db = new GestionAnimalesDBEntities())
                {
                    db.Vacuna.Add(vacuna);
                    db.SaveChanges();

                    foreach (var detalle in detalles)
                    {
                        detalle.VacunaID = vacuna.VacunaID;
                        db.DetalleVacuna.Add(detalle);
                    }

                    db.SaveChanges();
                    return true;
                }
           
        }


        public static List<dynamic> ObtenerVacunasConDetalles()
        {
            using (var context = new GestionAnimalesDBEntities()) // Usa tu DbContext real
            {
                var resultado = (from v in context.Vacuna
                                 join d in context.DetalleVacuna
                                 on v.VacunaID equals d.VacunaID
                                 select new
                                 {
                                     v.NombreVacuna,
                                     v.Descripcion,
                                     v.EnfermedadID,
                                     v.EspecieID,
                                     d.Dosis,
                                     d.Medida,
                                     d.FrecuenciaIntervalo,
                                     d.FrecuenciaUnidad,
                                     d.NumeroDosis,
                                     d.EdadMinimaMeses,
                                     d.EdadMaximaMeses,
                                     d.ViaAdministracion,
                                 }).ToList<dynamic>();

                return resultado;
            }
            
        }



    }
}
