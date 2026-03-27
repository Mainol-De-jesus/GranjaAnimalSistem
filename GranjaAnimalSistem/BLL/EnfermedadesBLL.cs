using DALL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
   public  class EnfermedadesBLL
    {

        private static GestionAnimalesDBEntities db = new GestionAnimalesDBEntities();

        // Crear una nueva enfermedad
        public static void CrearEnfermedad(Enfermedades nuevaEnfermedad)
        {
            db.Enfermedades.Add(nuevaEnfermedad);
            db.SaveChanges();
        }

        // Actualizar una enfermedad existente
        public static void ActualizarEnfermedad(Enfermedades enfermedadActualizada)
        {
            var enfermedad = db.Enfermedades.Find(enfermedadActualizada.EnfermedadID);
            if (enfermedad != null)
            {
                enfermedad.NombreEnfermedad = enfermedadActualizada.NombreEnfermedad;
                enfermedad.Descripcion = enfermedadActualizada.Descripcion;
                enfermedad.Sintomas = enfermedadActualizada.Sintomas;
                enfermedad.Tratamiento = enfermedadActualizada.Tratamiento;
                enfermedad.EspecieID = enfermedadActualizada.EspecieID;
                db.SaveChanges();
            }
        }

        // Eliminar una enfermedad por ID
        public static void EliminarEnfermedad(int id)
        {
            var enfermedad = db.Enfermedades.Find(id);
            if (enfermedad != null)
            {
                db.Enfermedades.Remove(enfermedad);
                db.SaveChanges();
            }
        }

        // Enlistar todas las enfermedades
        public static List<Enfermedades> EnlistarEnfermedades()
        {
            return db.Enfermedades.ToList();
        }


    }
}
