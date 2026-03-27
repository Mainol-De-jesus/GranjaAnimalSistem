using DALL.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
  public  class AsignacionAnimalEstabloBLL
    {
        //Instancias 

        public static List<AsignacionEstabloAnimal> ListadoAsignaciones = new List<AsignacionEstabloAnimal>();
        private static GestionAnimalesDBEntities db = new GestionAnimalesDBEntities();


        //Metodos

        #region Metodos
        public static void CrearAsignacion(AsignacionEstabloAnimal objAnimal)
        {
            db.AsignacionEstabloAnimal.Add(objAnimal);
            db.SaveChanges();
        }

        public static void ActualizarAsignacion(AsignacionEstabloAnimal objAnimal)
        {
            AsignacionEstabloAnimal ActualizarAsignacion = new AsignacionEstabloAnimal();

            ActualizarAsignacion = db.AsignacionEstabloAnimal.First(e => e.AsignacionAnimalID == objAnimal.AsignacionAnimalID);
            ActualizarAsignacion.AnimalID = objAnimal.AnimalID;
            ActualizarAsignacion.EstabloID = objAnimal.EstabloID;
            ActualizarAsignacion.UsuarioID = objAnimal.UsuarioID;
            ActualizarAsignacion.FechaRegistroAsignacion = objAnimal.FechaRegistroAsignacion;
            ActualizarAsignacion.FechaInicio = objAnimal.FechaInicio;
            db.Entry(ActualizarAsignacion).State = EntityState.Modified;
            db.SaveChanges();
        }

        public static object GetAsignaciones()
        {
            var listaAsignaciones = (from asignacion in db.AsignacionEstabloAnimal
                                     join animal in db.Animal on asignacion.AnimalID equals animal.AnimalID
                                     join establo in db.Establo on asignacion.EstabloID equals establo.EstabloID
                                     join usuario in db.Usuarios on asignacion.UsuarioID equals usuario.UsuarioID
                                     join desasignacion in db.DesasignacionEstabloAnimal
                                         on asignacion.AsignacionAnimalID equals desasignacion.AsignacionAnimalID into desasignacionGroup
                                     from desasignacion in desasignacionGroup.DefaultIfEmpty() // LEFT JOIN
                                     select new
                                     {
                                         ID = asignacion.AsignacionAnimalID,
                                         ANIMAL = animal.AnimalID,
                                         Establo = establo.NombreEstablo,
                                         Fecha_Registro = asignacion.FechaRegistroAsignacion,
                                         Fecha_Inicio = asignacion.FechaInicio,
                                         Fecha_Fin = desasignacion != null ? desasignacion.FechaDesasignacion : (DateTime?)null,
                                         Usuario = usuario.NombreUsuario
                                     }).ToList();

            return listaAsignaciones;
        }

        public static object BuscarAsignacionesPorAnimalID(int animalID)
        {
            var resultados = (from asignacion in db.AsignacionEstabloAnimal
                              join animal in db.Animal on asignacion.AnimalID equals animal.AnimalID
                              join establo in db.Establo on asignacion.EstabloID equals establo.EstabloID
                              join usuario in db.Usuarios on asignacion.UsuarioID equals usuario.UsuarioID
                              join desasignacion in db.DesasignacionEstabloAnimal
                                  on asignacion.AsignacionAnimalID equals desasignacion.AsignacionAnimalID into desasignacionGroup
                              from desasignacion in desasignacionGroup.DefaultIfEmpty()
                              where animal.AnimalID == animalID
                              select new
                              {
                                  ID = asignacion.AsignacionAnimalID,
                                  ANIMAL = animal.AnimalID,
                                  Establo = establo.NombreEstablo,
                                  Fecha_Registro = asignacion.FechaRegistroAsignacion,
                                  Fecha_Inicio = asignacion.FechaInicio,
                                  Fecha_Fin = desasignacion != null ? desasignacion.FechaDesasignacion : (DateTime?)null,
                                  Usuario = usuario.NombreUsuario
                              }).ToList();

            return resultados;
        }



        #endregion
    }
}
