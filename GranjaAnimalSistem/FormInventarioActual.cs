using DALL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GranjaAnimalSistem
{
    public partial class FormInventarioActual : Form
    {
        public FormInventarioActual()
        {
            InitializeComponent();
        }

        GestionAnimalesDBEntities db = new GestionAnimalesDBEntities();
        private void FormInventarioActual_Load(object sender, EventArgs e)
        {
            CargarInventarioActual();

        }

        private void CargarInventarioActual()
        {
            var inventario = (from i in db.InventarioActual
                              join a in db.Articulo on i.ArticuloID equals a.ArticuloID
                              select new
                              {
                                  i.InventarioID,
                                  NombreArticulo = a.Nombre,
                                  Presentacion = a.Presentacion,
                                  i.Lote,
                                  i.CantidadDisponible,
                                  a.StockMinimo,
                                  a.StockMaximo,
                                  i.FechaVencimiento,
                                  i.FechaUltimaActualizacion
                              }).ToList();

            dataGridViewInventario.DataSource = inventario;
        }

        private void guna2GroupBox2_Click(object sender, EventArgs e)
        {

        }
    }
}
