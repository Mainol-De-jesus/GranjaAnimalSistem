using BLL.DTOS;
using DALL.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class UsuariosBLL
    {
        //Instancias 

        public static List<Usuarios> ListadoUsuarios = new List<Usuarios>();
        private static GestionAnimalesDBEntities db = new GestionAnimalesDBEntities();


        //Metodos

        #region Metodos
        public static void CrearUsuario(Usuarios objUsuarios)
        {
            db.Usuarios.Add(objUsuarios);
            db.SaveChanges();
        }

        public static void ActualizarUsuarios(Usuarios objUsuarios)
        {
            Usuarios UsuarioActualizar = new Usuarios();
            UsuarioActualizar = db.Usuarios.First(e => e.UsuarioID == objUsuarios.UsuarioID);
            UsuarioActualizar.NombreUsuario = objUsuarios.NombreUsuario;
            UsuarioActualizar.Cedula = objUsuarios.Cedula;
            UsuarioActualizar.CorreoElectronico = objUsuarios.CorreoElectronico;
            UsuarioActualizar.Contraseña = objUsuarios.Contraseña;
            UsuarioActualizar.Direccion = objUsuarios.Direccion;
            UsuarioActualizar.RolID = objUsuarios.RolID;
            UsuarioActualizar.Estatus = objUsuarios.Estatus;
            UsuarioActualizar.FechaRegistroUsuario = objUsuarios.FechaRegistroUsuario;
            db.Entry(UsuarioActualizar).State = EntityState.Modified;
            db.SaveChanges();
        }

        public static List<UsuarioDTO> GetAllUsuarios()
        {
            var ListaUsu = (from u in db.Usuarios
                            join r in db.Rol on u.RolID equals r.RolID
                            select new UsuarioDTO
                            {
                                ID = u.UsuarioID,
                                Nombre = u.NombreUsuario,
                                Cedula = u.Cedula,
                                CorreoElec = u.CorreoElectronico,
                                Contraseña = u.Contraseña,
                                Direccion = u.Direccion,
                                Rol = r.Nombre, // Nombre del rol
                                Estatus = u.Estatus,
                                Bloqueado = u.Bloqueado,
                                Fecha_registro = u.FechaRegistroUsuario?? DateTime.MinValue
                            }).ToList();

            return ListaUsu;
        }


        #endregion
    }
}
