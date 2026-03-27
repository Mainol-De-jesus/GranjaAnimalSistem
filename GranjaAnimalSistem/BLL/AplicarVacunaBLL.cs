using DALL.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class AplicarVacunaBLL
    {

        public static bool GuardarAplicacion(AplicarVacuna aplicacion)
        {
            try
            {
                using (var context = new GestionAnimalesDBEntities()) 
                {
                    context.AplicarVacuna.Add(aplicacion);
                    context.SaveChanges();
                    return true;
                }
            }
            catch (Exception ex)
            {
 
                return false;
            }
        }
    }
}
