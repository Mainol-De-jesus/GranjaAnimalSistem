using DALL.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DALL
{
    public class UsuarioDAL
    {
        public static byte[] ObtenerFotoPerfil(int usuarioID)
        {
            using (var db = new GestionAnimalesDBEntities())
            {
                return db.Usuarios
                    .Where(u => u.UsuarioID == usuarioID)
                    .Select(u => u.FotoPerfil)
                    .FirstOrDefault();
            }
        }

        public static Usuarios ObtenerUsuarioPorID(int id)
        {
            using (var db = new GestionAnimalesDBEntities())
            {
                return db.Usuarios.Include("Rol").FirstOrDefault(u => u.UsuarioID == id);
            }
        }


        public static void GuardarFotoPerfil(int usuarioID, byte[] fotoBytes)
        {
            if (fotoBytes == null || fotoBytes.Length == 0)
                throw new ArgumentException("La imagen no puede estar vacía.", nameof(fotoBytes));

            using (var db = new GestionAnimalesDBEntities())
            {
                var usuario = db.Usuarios.Find(usuarioID);
                if (usuario != null)
                {
                    usuario.FotoPerfil = fotoBytes;

                    try
                    {
                        db.Entry(usuario).Property(u => u.FotoPerfil).IsModified = true;
                        db.SaveChanges();
                    }
                    catch (DbUpdateException ex)
                    {
                        throw new Exception("Error al guardar la foto de perfil. Detalles: " + ex.InnerException?.Message, ex);
                    }
                }
                else
                {
                    throw new Exception("Usuario no encontrado.");
                }
            }
        }


        public static string ObtenerNombreUsuario(int usuarioID)
        {
            try
            {
                using (var db = new GestionAnimalesDBEntities())
                {
                    var usuario = db.Usuarios.FirstOrDefault(u => u.UsuarioID == usuarioID);
                    return usuario?.NombreUsuario ?? "Usuario Desconocido";
                }
            }
            catch (Exception ex)
            {
                // Puedes registrar el error si tienes un log
                return "Error al obtener el nombre";
            }
        }

    }
}
