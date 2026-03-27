using DALL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class EspecieBLL
    {
        //Instancias 

        public static List<Especie> ListadoEspecies = new List<Especie>();
        private static GestionAnimalesDBEntities db = new GestionAnimalesDBEntities();


        //Metodos

        #region Metodos
        public static void CrearEspecie(Especie objEspecies)
        {
            db.Especie.Add(objEspecies);
            db.SaveChanges();
        }

        public static void ActualizarEspecie(Especie objEspecie)
        {
            Especie EspecieActualizar = new Especie();
            EspecieActualizar = db.Especie.First(e => e.EspecieID == objEspecie.EspecieID);
            EspecieActualizar.NombreEspecie = objEspecie.NombreEspecie;
            EspecieActualizar.Hábitat = objEspecie.Hábitat;
            EspecieActualizar.Descripcion = objEspecie.Descripcion;
            db.SaveChanges();
        }

        public static List<Especie> GetAllEspeciesForComboBox()
        {
            return db.Especie.ToList();
        }


        public static List<object> GetAllEspeciesForGrid()
        {
            var lista = db.Especie
                .Select(e => new
                {
                    e.EspecieID,
                    e.NombreEspecie,
                    e.Hábitat,
                    e.Descripcion,
                    e.UsuarioID
                    // No incluimos e.Animal ni e.Raza
                })
                .ToList<object>();

            return lista;
        }


        public static void Eliminar(int id)
        {


            Especie objEspecie = new Especie();
            objEspecie = db.Especie.First(p => p.EspecieID == id);
            db.Especie.Remove(objEspecie);
            db.SaveChanges();


        }

        #endregion

    }
}
