using DALL.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using static System.Net.Mime.MediaTypeNames;

namespace DALL
{

    public class SesionActual
    {
        // Guarda el usuario actual que ha iniciado sesión
        public static Usuarios UsuarioActual { get; set; }

        // Caché de configuraciones para evitar múltiples consultas a la BD
        private static readonly Dictionary<string, string> Configuraciones = new Dictionary<string, string>();


        // Cargar los datos de configuración al iniciar la sesión
        public static void CargarConfiguraciones()
        {
            Configuraciones["NombreEmpresa"] = ConfiguracionDAL.ObtenerConfiguracion("NombreEmpresa");
            Configuraciones["DireccionEmpresa"] = ConfiguracionDAL.ObtenerConfiguracion("DireccionEmpresa");
            Configuraciones["ContactoEmpresa"] = ConfiguracionDAL.ObtenerConfiguracion("ContactoEmpresa");
            Configuraciones["RNCEmpresa"] = ConfiguracionDAL.ObtenerConfiguracion("RNCEmpresa");
        }

        //Propiedades para acceder a los datos de la empresa 
        public static string NombreEmpresa => Configuraciones.ContainsKey("NombreEmpresa") ? Configuraciones["NombreEmpresa"] : string.Empty; 
        public static string DireccionEmpresa => Configuraciones.ContainsKey("DireccionEmpresa") ? Configuraciones["DireccionEmpresa"] : string.Empty; 
        public static string ContactoEmpresa => Configuraciones.ContainsKey("ContactoEmpresa") ? Configuraciones["ContactoEmpresa"] : string.Empty; 
        public static string RNCEmpresa => Configuraciones.ContainsKey("RNCEmpresa") ? Configuraciones["RNCEmpresa"] : string.Empty;

        public static byte[] LogoEmpresa => ConfiguracionDAL.ObtenerLogo();
        public static byte[] FotoPerfil => UsuarioActual != null
            ? UsuarioDAL.ObtenerFotoPerfil(UsuarioActual.UsuarioID)
            : null;

        public static void ActualizarFotoPerfil()
        {
            UsuarioActual.FotoPerfil = UsuarioDAL.ObtenerFotoPerfil(UsuarioActual.UsuarioID);
        }


        public static void ActualizarNombreUsuario()
        {
            UsuarioActual.NombreUsuario = UsuarioDAL.ObtenerNombreUsuario(UsuarioActual.UsuarioID);
        }

    }
}
