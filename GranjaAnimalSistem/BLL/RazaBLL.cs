using DALL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity;

namespace BLL
{
     public class RazaBLL
    {
        //Instancias 

        public static List<Raza> ListadoRazas = new List<Raza>();
        private static GestionAnimalesDBEntities db = new GestionAnimalesDBEntities();


        //Metodos

        #region Metodos
        public static void CrearRaza(Raza objRaza)
        {
            db.Raza.Add(objRaza);
            db.SaveChanges();
        }

        public static void ActualizarRaza(Raza objRaza)
        {
            Raza ActualizarRaza = new Raza();
            ActualizarRaza = db.Raza.First(e => e.RazaID == objRaza.RazaID);
            ActualizarRaza.NombreRaza = objRaza.NombreRaza;
            ActualizarRaza.Descripcion = objRaza.Descripcion;
            ActualizarRaza.Caracteristicas = objRaza.Caracteristicas;
            ActualizarRaza.EspecieID = objRaza.EspecieID;
            db.SaveChanges();
        }


        public static List<Raza> GetAllRazas()
        {
            return db.Raza.Include(r => r.Especie).ToList();
        }


        public static List<object> GetAllRazasDataGrid()
        {
            var razasConEspecie = db.Raza
                .Include(r => r.Especie)
                .Select(r => new
                {
                    RazaID = r.RazaID,
                    NombreRaza = r.NombreRaza,
                    Descripcion = r.Descripcion,
                    Caracteristicas = r.Caracteristicas,
                    NombreEspecie = r.Especie.NombreEspecie
                })
                .ToList<object>();

            return razasConEspecie;
        }


        public static List<RazaFiltrada> GetRazasByEspecie(int especieId)
        {
            var razasFiltradas = (from Raza in db.Raza
                                  join Especie in db.Especie on Raza.EspecieID equals Especie.EspecieID
                                  where Raza.EspecieID == especieId
                                  select new RazaFiltrada
                                  {
                                      RazaID = Raza.RazaID,
                                      NombreRaza = Raza.NombreRaza,
                                      Descripcion = Raza.Descripcion,
                                      Caracteristicas = Raza.Caracteristicas,
                                      EspecieID = Especie.EspecieID
                                  }).ToList();

            return razasFiltradas;
        }




        public static void EliminarRaza(int id)
        {


            Raza objRaza = new Raza();
            objRaza = db.Raza.First(p => p.RazaID == id);
            db.Raza.Remove(objRaza);
            db.SaveChanges();


        }

        #endregion

    }
}
