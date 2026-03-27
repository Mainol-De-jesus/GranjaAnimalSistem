using DALL.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
     public class DetalleProduccionAnimalBLL
    {
        //Instancias 

        public static List<DetallesProduccionAnimal> ListadoDetalleProduccion = new List<DetallesProduccionAnimal>();

        private static GestionAnimalesDBEntities db = new GestionAnimalesDBEntities();


        //Metodos

        #region Metodos
        public static void Crear(DetallesProduccionAnimal objDetalleProduccion)
        {
            db.DetallesProduccionAnimal.Add(objDetalleProduccion);
            db.SaveChanges();
        }

        public static void Actualizar(DetallesProduccionAnimal objProduccionAnimal)
        {
            DetallesProduccionAnimal ActualizarProduccion = new DetallesProduccionAnimal();

            ActualizarProduccion = db.DetallesProduccionAnimal.First(e => e.DetalleProduccionID == objProduccionAnimal.DetalleProduccionID);
            ActualizarProduccion.ProduccionID = objProduccionAnimal.ProduccionID;
            ActualizarProduccion.CantidadProducida = objProduccionAnimal.CantidadProducida;
            ActualizarProduccion.TipoMedida = objProduccionAnimal.TipoMedida;
            ActualizarProduccion.Clasificacion = objProduccionAnimal.Clasificacion;
            db.Entry(ActualizarProduccion).State = EntityState.Modified;
            db.SaveChanges();
        }

       
        public static void Eliminar(int id)
        {


            DetallesProduccionAnimal objProduccionAnimal = new DetallesProduccionAnimal();

            objProduccionAnimal = db.DetallesProduccionAnimal.First(e => e.DetalleProduccionID == objProduccionAnimal.DetalleProduccionID);
            db.DetallesProduccionAnimal.Remove(objProduccionAnimal);
            db.SaveChanges();


        }

        #endregion
    }
}
