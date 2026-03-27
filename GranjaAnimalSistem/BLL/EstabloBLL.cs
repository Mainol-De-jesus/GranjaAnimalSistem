using DALL.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class EstabloBLL
    {
        //Instancias 

        public static List<Establo> ListadoEstablos = new List<Establo>();
        private static GestionAnimalesDBEntities db = new GestionAnimalesDBEntities();


        //Metodos

        #region Metodos
        public static void CrearEstablo(Establo objEstablo)
        {
            db.Establo.Add(objEstablo);
            db.SaveChanges();
        }

        public static void ActualizarEstablo(Establo objEstablo)
        {
            Establo EstabloActualizar = new Establo();

            EstabloActualizar = db.Establo.First(e => e.EstabloID == objEstablo.EstabloID);
            EstabloActualizar.NombreEstablo = objEstablo.NombreEstablo;
            EstabloActualizar.Capacidad = objEstablo.Capacidad;
            EstabloActualizar.Longitud = objEstablo.Longitud;
            EstabloActualizar.Latitud = objEstablo.Latitud;
            EstabloActualizar.FechaCreacion = objEstablo.FechaCreacion;
            EstabloActualizar.FechaRegistro = objEstablo.FechaRegistro;
            EstabloActualizar.Estatus = objEstablo.Estatus;
            EstabloActualizar.Largo = objEstablo.Largo;
            EstabloActualizar.Altura = objEstablo.Altura;
            EstabloActualizar.Ancho = objEstablo.Ancho;
            EstabloActualizar.Volumen = objEstablo.Volumen;
            EstabloActualizar.Area = objEstablo.Area;
            EstabloActualizar.UsuarioID = objEstablo.UsuarioID;
            db.Entry(EstabloActualizar).State = EntityState.Modified;
            db.SaveChanges();
        }



        public static object GetAllListaEstablos()
        {
            using (GestionAnimalesDBEntities db = new GestionAnimalesDBEntities())

            {
                var ListaEstablos = (from Establo in db.Establo.ToList()
                                     join Usuarios in db.Usuarios.ToList()
                                     on Establo.UsuarioID equals Usuarios.UsuarioID
                                     select new
                                     {
                                         ID = Establo.EstabloID,
                                         NOMBRE = Establo.NombreEstablo,
                                         CAPACIDAD = Establo.Capacidad,
                                         Longitud = Establo.Longitud,
                                         Latitud = Establo.Latitud,
                                         ESTATUS = Establo.Estatus,
                                         LARGO = Establo.Largo,
                                         ANCHO = Establo.Ancho,
                                         ALTURA = Establo.Altura,
                                         AREA = Establo.Area,
                                         VOLUMEN = Establo.Volumen,
                                     }).ToList();
                //ListadoEstablos = db.Establo.ToList();
                return ListaEstablos.ToList();
            }

        }


public static void Buscar(string Criterio)
        {

            ListadoEstablos = db.Establo.Where(e => e.NombreEstablo.Contains(Criterio)).ToList();

        }

        #endregion


    }
}
