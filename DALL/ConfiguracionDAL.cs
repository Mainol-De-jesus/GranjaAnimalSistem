using DALL.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DALL
{
    public class ConfiguracionDAL
    {

        public static string ObtenerConfiguracion(string clave)
        {
            using (var db = new GestionAnimalesDBEntities())
            {
                return db.ConfiguracionSistema
                    .Where(c => c.Clave == clave)
                    .Select(c => c.Valor)
                    .FirstOrDefault();
            }
        }

        public static void GuardarConfiguracion(string clave, string valor)
        {
            using (var db = new GestionAnimalesDBEntities())
            {
                var config = db.ConfiguracionSistema.Find(clave);
                if (config != null)
                    config.Valor = valor;
                else
                    db.ConfiguracionSistema.Add(new ConfiguracionSistema { Clave = clave, Valor = valor });

                db.SaveChanges();
            }
        }

        public static byte[] ObtenerLogo()
        {
            using (var db = new GestionAnimalesDBEntities())
            {
                return db.LogoEmpresa.FirstOrDefault()?.Logo;
            }
        }

        public static void GuardarLogo(byte[] logoBytes)
        {
            using (var db = new GestionAnimalesDBEntities())
            {
                var logo = db.LogoEmpresa.FirstOrDefault();
                if (logo != null)
                    logo.Logo = logoBytes;
                else
                    db.LogoEmpresa.Add(new LogoEmpresa { Id = 1, Logo = logoBytes });

                db.SaveChanges();
            }
        }
    }
}
