using DALL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DALL;
using System.Data.Entity;

namespace BLL
{
   public class EmpleadosBLL
    {
        //Instancias 

        public static List<Empleados> ListadoEmpleados = new List<Empleados>();
        private static GestionAnimalesDBEntities db = new GestionAnimalesDBEntities();


        //Metodos

        #region Metodos
        public static void CrearEmpleado(Empleados objEmpleados)
        {
            db.Empleados.Add(objEmpleados);
            db.SaveChanges();
        }

        public static void ActualizarEmpleado(Empleados objEmpleados)
        {
            Empleados EmpleadoActualizar = new Empleados();

            EmpleadoActualizar = db.Empleados.First(e => e.EmpleadoID == objEmpleados.EmpleadoID);
            EmpleadoActualizar.Nombres = objEmpleados.Nombres;
            EmpleadoActualizar.Apellidos = objEmpleados.Apellidos;
            EmpleadoActualizar.Cédula = objEmpleados.Cédula;
            EmpleadoActualizar.Telefono = objEmpleados.Telefono;
            EmpleadoActualizar.Direccion = objEmpleados.Direccion;
            EmpleadoActualizar.PuestoID = objEmpleados.PuestoID;
            EmpleadoActualizar.FechaNacimiento = objEmpleados.FechaNacimiento;
            EmpleadoActualizar.FechaRegistro = objEmpleados.FechaRegistro;
            EmpleadoActualizar.Estatus = objEmpleados.Estatus;
            db.Entry(EmpleadoActualizar).State = EntityState.Modified;
            db.SaveChanges();
        }

        public static  object  GetAllEmpleados()
        {
            var ListaEmp = (from Empleados in db.Empleados.ToList()
                                  join Puestos in db.Puestos.ToList()
                                  on Empleados.PuestoID equals  Puestos.PuestoID
                                  join Usuarios in db.Usuarios.ToList()
                                  on Empleados.UsuarioID equals Usuarios.UsuarioID
                                  select new
                                  {
                                      Id = Empleados.EmpleadoID,
                                      Nombres = Empleados.Nombres,
                                      Apellidos = Empleados.Apellidos,
                                      Cedula  = Empleados.Cédula,
                                      Telefono = Empleados.Telefono,
                                      Direccion = Empleados.Direccion,
                                      Puesto = Puestos.NombrePuesto,
                                      Sexo = Empleados.Sexo,
                                      Registro = Empleados.FechaRegistro,
                                      FechaNacimiento = Empleados.FechaRegistro,
                                      Estatus = Empleados.Estatus,
                                      Usuario = Usuarios.NombreUsuario
                                  }).ToList();


            //ListadoEmpleados = db.Empleados.ToList();
            return ListaEmp.ToList();
        }

        public static void Eliminar(int id)
        {


            Empleados objEmpleados = new Empleados();

            objEmpleados = db.Empleados.First(p => p.EmpleadoID == id);
            db.Empleados.Remove(objEmpleados);
            db.SaveChanges();


        }

        #endregion


    }
}
