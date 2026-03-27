using DALL;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class ConfiguracionBLL
    {

        public static string ObtenerNombreEmpresa()
      => ConfiguracionDAL.ObtenerConfiguracion("NombreEmpresa");

        public static void GuardarNombreEmpresa(string nombre)
            => ConfiguracionDAL.GuardarConfiguracion("NombreEmpresa", nombre);

        public static string ObtenerTema()
            => ConfiguracionDAL.ObtenerConfiguracion("Tema");

        public static void GuardarTema(string tema)
            => ConfiguracionDAL.GuardarConfiguracion("Tema", tema);

        // Obtener el logo como byte[]
        public static byte[] ObtenerLogoBytes()
        {
            return ConfiguracionDAL.ObtenerLogo();
        }

        // Guardar el logo desde byte[]
        public static void GuardarLogoBytes(byte[] imagenBytes)
        {
            ConfiguracionDAL.GuardarLogo(imagenBytes);
        }

        // Alias convenientes
        public static string ObtenerDireccion() => ConfiguracionDAL.ObtenerConfiguracion("DireccionEmpresa");
        public static void GuardarDireccion(string valor) => ConfiguracionDAL.GuardarConfiguracion("DireccionEmpresa", valor);

        public static string ObtenerContacto() => ConfiguracionDAL.ObtenerConfiguracion("ContactoEmpresa");
        public static void GuardarContacto(string valor) => ConfiguracionDAL.GuardarConfiguracion("ContactoEmpresa", valor);

        public static string ObtenerRNC() => ConfiguracionDAL.ObtenerConfiguracion("RNCEmpresa");
        public static void GuardarRNC(string valor) => ConfiguracionDAL.GuardarConfiguracion("RNCEmpresa", valor);

    }
}
