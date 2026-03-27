using DALL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DALL
{

    public class ValoresEstadisticos
    {
        private static GestionAnimalesDBEntities db = new GestionAnimalesDBEntities();
        public static int ObtenerTotalAnimales()
        {
            return db.Animal.Count();
        }

        public static int ObtenerAnimalesTratados()
        {
            return db.AplicacionTratamiento
                     .Select(t => t.DetalleTratamientoID)
                     .Distinct()
                     .Count();
        }

        public static int ObtenerEnTratamiento()
        {
            return db.Tratamiento.Count(t => t.FechaFin != null && t.FechaFin >= DateTime.Now);
        }

        public static int ObtenerVacunados()
        {
            return db.AplicarVacuna
                     .Select(v => v.AnimalID)
                     .Distinct()
                     .Count();
        }

        public static int ObtenerSinVacuna()
        {
            var vacunados = db.AplicarVacuna
                              .Select(v => v.AnimalID)
                              .Distinct()
                              .ToList();

            return db.Animal
                     .Count(a => !vacunados.Contains(a.AnimalID));
        }

        public static int ObtenerEnfermos()
        {
            return db.AnimalesEnfermos
                     .Count(a => a.Estado == "Activo" &&
                                 a.Animal.Estado == "Activo");
        }


        public static List<ProduccionPorMes> ObtenerProduccionMensual()
        {
            var datos = db.ProduccionAnimal
                          .ToList() // Cargar en memoria para evitar errores con EF
                          .GroupBy(p => new
                          {
                              Tipo = p.TipoProduccion.Nombre, // Asumiendo que es una clase
                              Mes = p.FechaProduccion?.Month ?? 0,
                              Año = p.FechaProduccion?.Year ?? 0
                          })
                          .Select(g => new ProduccionPorMes
                          {
                              TipoProduccion = g.Key.Tipo,
                              Mes = g.Key.Mes,
                              Año = g.Key.Año,
                              TotalCantidad = (int)g.Sum(p => p.DetallesProduccionAnimal.Sum(d => d.CantidadProducida))
                          })
                          .OrderBy(p => p.Año)
                          .ThenBy(p => p.Mes)
                          .ToList();

            return datos;
        }


        public class ProduccionPorMes
        {
            public string TipoProduccion { get; set; }
            public int Mes { get; set; }
            public int Año { get; set; }
            public int TotalCantidad { get; set; }
        }

    }
}

