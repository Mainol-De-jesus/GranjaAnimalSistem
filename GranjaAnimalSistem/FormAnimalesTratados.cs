using DALL.Models;
using ReportesApp;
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
    public partial class FormAnimalesTratados : Form
    {
        public FormAnimalesTratados()
        {
            InitializeComponent();
        }


        private static GestionAnimalesDBEntities db = new GestionAnimalesDBEntities();
        private void FormAnimalesTratados_Load(object sender, EventArgs e)
        {
            CargarDatos();
        }

public void CargarDatos()
        {
            var aplicacionesTratamientos = (from at in db.AplicacionTratamiento
                                            join dt in db.DetalleTratamiento on at.DetalleTratamientoID equals dt.DetalleTratamientoID
                                            join t in db.Tratamiento on dt.TratamientoID equals t.TratamientoID
                                            join tt in db.TipoTratamiento on t.TipoTratamientoID equals tt.TipoTratamientoID
                                            join d in db.DiagnosticoAnimal on t.DiagnosticoID equals d.DiagnosticoID
                                            join a in db.Animal on d.AnimalID equals a.AnimalID
                                            join art in db.Articulo on dt.ArticuloID equals art.ArticuloID
                                            select new
                                            {
                                                Detalle_TratamientoID = dt.DetalleTratamientoID,
                                                TipoTratamiento = tt.Nombre,
                                                AnimalID = a.AnimalID,
                                                Medicamento = art.Nombre,
                                                DosisIndicada = dt.Dosis,
                                                MedidaIndicada = dt.Medida,
                                                DosisAplicada = at.DosisAplicada,
                                                MedidaAplicada = at.Medida,
                                                FechaAplicacion = at.FechaAplicacion,
                                                UsuarioID = at.Usuarios.NombreUsuario
                                            }).ToList();

            dgvAplicaciones.DataSource = aplicacionesTratamientos;

        }

    }
}
