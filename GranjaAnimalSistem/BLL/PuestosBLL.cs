using DALL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
  public  class PuestosBLL
    {
        //Instancias 

        public static List<Puestos> ListadoPuestos = new List<Puestos>();
        private static GestionAnimalesDBEntities db = new GestionAnimalesDBEntities();


        //Metodos

        #region Metodos
        public static void Crear(Puestos objPuestos)
        {
            db.Puestos.Add(objPuestos);
            db.SaveChanges();
        }

        public static void Actualizar(Puestos objPuestos) 
        {
            Puestos PuestosActualizar = new Puestos();
            PuestosActualizar = db.Puestos.First(e => e.PuestoID == objPuestos.PuestoID);
            PuestosActualizar.NombrePuesto = objPuestos.NombrePuesto;
            PuestosActualizar.Descripción = objPuestos.Descripción;
            db.SaveChanges();
        }

        public static List<Puestos> GetAllPuestos() 
        {
            ListadoPuestos = db.Puestos.ToList();
            return ListadoPuestos;
        }

        public static void Eliminar(int id) 
        {
           
            
            Puestos objPuestos = new Puestos();
            objPuestos = db.Puestos.First(p => p.PuestoID == id);
            db.Puestos.Remove(objPuestos);
            db.SaveChanges();


        }
        
        #endregion




    }
}
