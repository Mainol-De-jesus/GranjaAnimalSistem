using DALL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
   public class RolBLL
    {
        //Instancias 

        public static List<Rol> ListadoRoles = new List<Rol>();
        private static GestionAnimalesDBEntities db = new GestionAnimalesDBEntities();


        //Metodos

        #region Metodos
        public static void Crear(Rol objRol)
        {
            db.Rol.Add(objRol);
            db.SaveChanges();
        }

        public static void Actualizar(Rol objRol)
        {
            Rol RolActualizar = new Rol();
            RolActualizar = db.Rol.First(e => e.RolID == objRol.RolID);
            RolActualizar.Nombre = objRol.Nombre;
            RolActualizar.Descripcion = objRol.Descripcion;
            db.SaveChanges();
        }

        public static List<object> GetAllRoles()
        {
            var roles = db.Rol
                .Select(r => new
                {
                    r.RolID,
                    r.Nombre,
                    r.Descripcion
                })
                .ToList<object>();

            return roles;
        }


        public static void Eliminar(int id)
        {


            Rol objRol = new Rol();
            objRol = db.Rol.First(p => p.RolID == id);
            db.Rol.Remove(objRol);
            db.SaveChanges();


        }

        #endregion

    }
}
