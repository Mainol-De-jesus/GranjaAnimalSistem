using DALL.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
   public class ArticulosBLL
    {

        //Instancias 

        public static List<Articulo> ListadoArticulos = new List<Articulo>();
        private static GestionAnimalesDBEntities db = new GestionAnimalesDBEntities();


        //Metodos

        #region Metodos
        public static void Crear(Articulo objArticulo)
        {
            db.Articulo.Add(objArticulo);
            db.SaveChanges();
        }

        public static void Actualizar(Articulo objArticulo)
        {
            Articulo actualizarArticulo = db.Articulo.First(e => e.ArticuloID == objArticulo.ArticuloID);
            actualizarArticulo.Nombre = objArticulo.Nombre;
            actualizarArticulo.TipoArticulo = objArticulo.TipoArticulo;
            actualizarArticulo.Presentacion = objArticulo.Presentacion;
            actualizarArticulo.StockMaximo = objArticulo.StockMaximo;
            actualizarArticulo.StockMinimo = objArticulo.StockMinimo;
            actualizarArticulo.Descripcion = objArticulo.Descripcion;
            db.SaveChanges();

        }



        public static object GetAllArticulos()
        {
            var listadoArticulos = (from articulo in db.Articulo.ToList()
                                    join tipoarticulo in db.TipoArticulo on articulo.TipoArticuloID equals tipoarticulo.TipoArticuloID
                                    select new
                                    {
                                        ARTICULO_ID = articulo.ArticuloID,
                                        NOMBRE = articulo.Nombre,
                                        TIPO_ARTICULO = tipoarticulo.NombreArticulo,
                                        DESCRIPCION = articulo.Descripcion,
                                        PRESENTACION = articulo.Presentacion,
                                        Fecha_Registro = articulo.FechaRegistro,
                                    }).ToList();

            return listadoArticulos;
        }


        public static List<Articulo> ObtenerArticulosVacuna()
        {
            using (var db = new GestionAnimalesDBEntities())
            {
                return db.Articulo
                         .Where(a => a.TipoArticulo.NombreArticulo == "Vacuna") // Accede a la tabla relacionada
                         .ToList();
            }
        }

        #endregion

    }
}
