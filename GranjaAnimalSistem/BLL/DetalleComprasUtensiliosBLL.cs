using DALL.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
   public class DetalleComprasUtensiliosBLL
    {
        private static GestionAnimalesDBEntities db = new GestionAnimalesDBEntities();
        public static void CrearDetalle(DetalleComprasArticulos detalle)
        {
            db.DetalleComprasArticulos.Add(detalle);
            db.SaveChanges();
        }

     
        public static void ActualizarDetalle(DetalleComprasArticulos detalle)
        {

            DetalleComprasArticulos detalleActualizar = new DetalleComprasArticulos ();

            detalleActualizar = db.DetalleComprasArticulos.First(e => e.DetalleCompraID == detalle.DetalleCompraID);
            detalleActualizar.CompraArticuloID = detalle.CompraArticuloID;
            detalleActualizar.ArticuloID = detalle.ArticuloID;
            detalleActualizar.Cantidad = detalle.Cantidad;
            detalleActualizar.PrecioUnitario = detalle.PrecioUnitario;
            detalleActualizar.Descripcion = detalle.Descripcion;

            db.SaveChanges();
                
            
        }

        public static List<DetalleComprasArticulos> ObtenerDetallesPorCompraID(int compraID)
        {
           
                return db.DetalleComprasArticulos
                         .Where(d => d.CompraArticuloID == compraID)
                         .ToList();
            
        }

        public static void EliminarDetallesPorCompraID(int compraID)
        {
          
                var detalles = db.DetalleComprasArticulos
                                 .Where(d => d.CompraArticuloID == compraID)
                                 .ToList();

                db.DetalleComprasArticulos.RemoveRange(detalles);
                db.SaveChanges();
            
        }

    }
}
