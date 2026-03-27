using DALL.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace BLL
{
    public class ProduccionAnimalBLL
    {
        //Instancias 

        public static List<ProduccionAnimal> ListadoProduccionAnimal = new List<ProduccionAnimal>();
      
        private static GestionAnimalesDBEntities db = new GestionAnimalesDBEntities();


        //Metodos

        #region Metodos
        public static int CrearProduccionAnimal(ProduccionAnimal objProduccionAnimal)
        {
            db.ProduccionAnimal.Add(objProduccionAnimal);
            db.SaveChanges();
            return objProduccionAnimal.ProduccionID; // Devuelve el ID generado por la base de datos
        }

        public static void ActualizarProduccion(ProduccionAnimal objProduccionAnimal)
        {
            ProduccionAnimal ActualizarProduccion = new ProduccionAnimal();

            ActualizarProduccion = db.ProduccionAnimal.First(e => e.ProduccionID == objProduccionAnimal.ProduccionID);
            ActualizarProduccion.FechaRegistro = objProduccionAnimal.FechaRegistro;
            ActualizarProduccion.FechaProduccion = objProduccionAnimal.FechaProduccion;
            ActualizarProduccion.Observaciones = objProduccionAnimal.Observaciones;
            ActualizarProduccion.UsuarioID = objProduccionAnimal.UsuarioID;
            db.Entry(ActualizarProduccion).State = EntityState.Modified;
            db.SaveChanges();
        }

        public static void CalcularTotalProduccion(ProduccionAnimal produccion)
        {
            if (produccion.DetallesProduccionAnimal != null)
            {
                decimal total = produccion.DetallesProduccionAnimal.Sum(d => d.CantidadProducida ?? 0);
                produccion.TotalProduccion = total;
            }
            else
            {
                produccion.TotalProduccion = 0;
            }
        }

        public static object GetAllProduccionAnimale()
        {
            var resultado = (from produccion in db.ProduccionAnimal
                             join usuario in db.Usuarios on produccion.UsuarioID equals usuario.UsuarioID
                             join detalle in db.DetallesProduccionAnimal on produccion.ProduccionID equals detalle.ProduccionID
                             join tipoProd in db.TipoProduccion on produccion.TipoProduccionID equals tipoProd.TipoProduccionID
                             select new
                             {
                                 produccion.ProduccionID,
                                 Animal = detalle.AnimalID,
                                 Usuario = usuario.NombreUsuario,
                                 Fecha = produccion.FechaProduccion,
                                 produccion.Observaciones,
                                 detalle.CantidadProducida,
                                 Medida = detalle.TipoMedida,
                                 TipoProduccion = tipoProd.Nombre,
                                 Clasificacion = detalle.Clasificacion
                             }).ToList<object>();

            return resultado;
        }


        public static void Eliminar(int id)
        {


            ProduccionAnimal objProduccion = new ProduccionAnimal();

            objProduccion = db.ProduccionAnimal.First(p => p.ProduccionID == id);
            db.ProduccionAnimal.Remove(objProduccion);
            db.SaveChanges();


        }
        public static ProduccionAnimal ObtenerProduccionPorId(int id)
        {
           
            
                return db.ProduccionAnimal.FirstOrDefault(p => p.ProduccionID == id);
            
        }



        #endregion
    }
}
