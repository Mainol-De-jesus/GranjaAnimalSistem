using DALL.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
  public  class ComprasUtensiliosBLL
    {

        //Instancias 
        private static GestionAnimalesDBEntities db = new GestionAnimalesDBEntities();


        #region Metodos
        public static bool GuardarCompra(CompraArticulos compra, List<DetalleComprasArticulos> detalles)
        {
            using (var transaccion = db.Database.BeginTransaction())
            {
                try
                {
                    db.CompraArticulos.Add(compra);
                    db.SaveChanges();

                    foreach (var detalle in detalles)
                    {
                        detalle.CompraArticuloID = compra.CompraArticuloID;
                        db.DetalleComprasArticulos.Add(detalle);
                    }

                    db.SaveChanges();
                    transaccion.Commit();
                    return true;
                }
                catch (Exception)
                {
                    transaccion.Rollback();
                    return false;
                }
            }
        }

        public static int UltimoIDCompraRegistrada()
        {
            using (var db = new GestionAnimalesDBEntities()) // Cambia por el nombre real de tu contexto
            {
                return db.CompraArticulos.OrderByDescending(c => c.CompraArticuloID).Select(c => c.CompraArticuloID).FirstOrDefault();
            }
        }

        #endregion
    }
}
