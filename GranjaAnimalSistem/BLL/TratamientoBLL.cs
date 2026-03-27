using DALL.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class TratamientoBLL
    {

        //Metodos

        #region Metodos
        private static GestionAnimalesDBEntities db = new GestionAnimalesDBEntities();

        // Crear tratamiento
        public static bool CrearTratamiento(Tratamiento nuevo)
        {
            try
            {
                db.Tratamiento.Add(nuevo);
                db.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                // Puedes registrar el error si quieres
                return false;
            }
        }

        // Listar tratamientos
        public static List<Tratamiento> ListarTratamientos()
        {
            return db.Tratamiento.ToList();
        }

        // Obtener tratamiento por ID
        public static Tratamiento ObtenerTratamientoPorID(int id)
        {
            return db.Tratamiento.FirstOrDefault(t => t.TratamientoID == id);
        }

        // Actualizar tratamiento
        public static bool ActualizarTratamiento(Tratamiento tratamientoActualizado)
        {
            try
            {
                var existente = db.Tratamiento.Find(tratamientoActualizado.TratamientoID);
                if (existente == null) return false;

                // Actualizar campos
                existente.FechaInicio = tratamientoActualizado.FechaInicio;
                existente.FechaFin = tratamientoActualizado.FechaFin;
                existente.Estado = tratamientoActualizado.Estado;
                existente.TipoTratamientoID = tratamientoActualizado.TipoTratamientoID;
                existente.DiagnosticoID = tratamientoActualizado.DiagnosticoID;
                existente.UsuarioID = tratamientoActualizado.UsuarioID;

                db.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        // Eliminar tratamiento
        public static bool EliminarTratamiento(int id)
        {
            try
            {
                var tratamiento = db.Tratamiento.Find(id);
                if (tratamiento == null) return false;

                db.Tratamiento.Remove(tratamiento);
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


