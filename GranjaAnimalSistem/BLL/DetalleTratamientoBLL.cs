using DALL.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class DetalleTratamientoBLL
    {

        //Metodos

        #region Metodos
        private static GestionAnimalesDBEntities db = new GestionAnimalesDBEntities();

        // Crear detalle
        public static bool CrearDetalle(DetalleTratamiento nuevo)
        {
            try
            {
                db.DetalleTratamiento.Add(nuevo);
                db.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        // Listar detalles
        public static List<DetalleTratamiento> ListarDetalles()
        {
            return db.DetalleTratamiento.ToList();
        }

        // Obtener detalle por ID
        public static DetalleTratamiento ObtenerDetallePorID(int id)
        {
            return db.DetalleTratamiento.FirstOrDefault(d => d.DetalleTratamientoID == id);
        }

        // Actualizar detalle
        public static bool ActualizarDetalle(DetalleTratamiento actualizado)
        {
            try
            {
                var existente = db.DetalleTratamiento.Find(actualizado.DetalleTratamientoID);
                if (existente == null) return false;

                existente.ArticuloID = actualizado.ArticuloID;
                existente.Dosis = actualizado.Dosis;
                existente.FrecuenciaIntervalo = actualizado.FrecuenciaIntervalo;
                existente.FrecuenciaUnidad = actualizado.FrecuenciaUnidad;

                db.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        // Eliminar detalle
        public static bool EliminarDetalle(int id)
        {
            try
            {
                var detalle = db.DetalleTratamiento.Find(id);
                if (detalle == null) return false;

                db.DetalleTratamiento.Remove(detalle);
                db.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }


        #endregion
    }
}
