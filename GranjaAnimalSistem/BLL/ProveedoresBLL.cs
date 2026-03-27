using DALL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
   public class ProveedoresBLL
    {
        //Instancias 

        public static List<Proveedor> ListadoProveedores= new List<Proveedor>();
        private static GestionAnimalesDBEntities db = new GestionAnimalesDBEntities();


        //Metodos

        #region Metodos
        public static void CrearProveedor(Proveedor objProveedor)
        {
            db.Proveedor.Add(objProveedor);
            db.SaveChanges();
        }

        public static void ActualizarProveedor(Proveedor objProveedor)
        {
            Proveedor ActualizarProveedor = new Proveedor();
            ActualizarProveedor = db.Proveedor.First(e => e.ProveedorID == objProveedor.ProveedorID);
            ActualizarProveedor.Nombre = objProveedor.Nombre;
            ActualizarProveedor.Contacto = objProveedor.Contacto;
            ActualizarProveedor.Dirección = objProveedor.Dirección;
            ActualizarProveedor.RNC = objProveedor.RNC;
            ActualizarProveedor.FechaRegistro = objProveedor.FechaRegistro;
            db.SaveChanges();
        }

        public static List<Proveedor> GetAllProveedor()
        {
            ListadoProveedores = db.Proveedor.ToList();
            return ListadoProveedores;
        }

        public static void Eliminar(int id)
        {


            Proveedor objProveedor = new Proveedor();
            objProveedor = db.Proveedor.First(p => p.ProveedorID == id);
            db.Proveedor.Remove(objProveedor);
            db.SaveChanges();


        }

        #endregion

    }
}
