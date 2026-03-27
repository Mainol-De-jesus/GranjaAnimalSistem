using DALL.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
   public class AsignacionEmpleadoEstabloBLL
    {
        //Instancias 

        public static List<AsignacionEstabloEmpleados> ListadoAsignaciones = new List<AsignacionEstabloEmpleados>();
        private static GestionAnimalesDBEntities db = new GestionAnimalesDBEntities();


        //Metodos

        #region Metodos
        public static void CrearAsignacion(AsignacionEstabloEmpleados objEmpleado)
        {
            db.AsignacionEstabloEmpleados.Add(objEmpleado);
            db.SaveChanges();
        }

        public static void ActualizarAsignacion(AsignacionEstabloEmpleados objEmpleado)
        {
            AsignacionEstabloEmpleados ActualizarAsignacion = new AsignacionEstabloEmpleados();

            ActualizarAsignacion = db.AsignacionEstabloEmpleados.First(e => e.AsignacionEmpleadoID == objEmpleado.AsignacionEmpleadoID);
            ActualizarAsignacion.EmpleadoID = objEmpleado.EmpleadoID;
            ActualizarAsignacion.EstabloID = objEmpleado.EstabloID;
            ActualizarAsignacion.Estatus = objEmpleado.Estatus;
            ActualizarAsignacion.UsuarioID = objEmpleado.UsuarioID;
            ActualizarAsignacion.FechaRegistroAsignacion = objEmpleado.FechaRegistroAsignacion;
            ActualizarAsignacion.FechaInicio = objEmpleado.FechaInicio;
            db.Entry(ActualizarAsignacion).State = EntityState.Modified;
            db.SaveChanges();
        }

        public static object GetAsignaciones()
        {
            var listaAsignaciones = (from asignacion in db.AsignacionEstabloEmpleados
                                     join empleado in db.Empleados on asignacion.EmpleadoID equals empleado.EmpleadoID
                                     join establo in db.Establo on asignacion.EstabloID equals establo.EstabloID
                                     join usuario in db.Usuarios on asignacion.UsuarioID equals usuario.UsuarioID
                                     join desasignacion in db.DesasignacionEstabloEmpleados
                                         on asignacion.AsignacionEmpleadoID equals desasignacion.AsignacionEmpleadoID into desasignacionGroup
                                     from desasignacion in desasignacionGroup.DefaultIfEmpty() // LEFT JOIN
                                     select new
                                     {
                                         ID = asignacion.AsignacionEmpleadoID,
                                         Empleado = empleado.Nombres,
                                         Establo = establo.NombreEstablo,
                                         Estatus = asignacion.Estatus,
                                         Fecha_Registro = asignacion.FechaRegistroAsignacion,
                                         Fecha_Inicio = asignacion.FechaInicio,
                                         Fecha_Fin = desasignacion != null ? desasignacion.FechaDesasignacion : (DateTime?)null,
                                         Usuario = usuario.NombreUsuario
                                     }).ToList();

            return listaAsignaciones;
        }



        public static object BuscarAsignacionesPorEmpleadoID(int empleadoID)
        {
            var resultados = (from asignacion in db.AsignacionEstabloEmpleados
                              join empleado in db.Empleados on asignacion.EmpleadoID equals empleado.EmpleadoID
                              join establo in db.Establo on asignacion.EstabloID equals establo.EstabloID
                              join usuario in db.Usuarios on asignacion.UsuarioID equals usuario.UsuarioID
                              join desasignacion in db.DesasignacionEstabloEmpleados
                                  on asignacion.AsignacionEmpleadoID equals desasignacion.AsignacionEmpleadoID into desasignacionGroup
                              from desasignacion in desasignacionGroup.DefaultIfEmpty() // LEFT JOIN
                              where empleado.EmpleadoID == empleadoID
                              select new
                              {
                                  ID = asignacion.AsignacionEmpleadoID,
                                  Empleado = empleado.Nombres,
                                  Establo = establo.NombreEstablo,
                                  Estatus = asignacion.Estatus,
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
