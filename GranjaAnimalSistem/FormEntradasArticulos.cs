using DALL;
using DALL.DTOs;
using DALL.Models;
using Microsoft.ReportingServices.ReportProcessing.ReportObjectModel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI.WebControls;
using System.Windows.Forms;
using Microsoft.VisualBasic;


namespace GranjaAnimalSistem
{
    public partial class FormEntradasArticulos : Form
    {
       
        GestionAnimalesDBEntities db = new GestionAnimalesDBEntities();

        private List<DetalleEntrada> articulosEnEntrada = new List<DetalleEntrada>();

        private int compraID;
        private List<DetalleComprasArticulos> detallesCompra;

        private int usuarioID;
        public FormEntradasArticulos(int userID, int compraID, List<DetalleComprasArticulos> detalles)
        {
            InitializeComponent();

            usuarioID = userID;

            this.compraID = compraID;
            this.detallesCompra = detalles;

            CargarDetallesComoEntradas();
        }

    
        private void FormEntradasArticulos_Load(object sender, EventArgs e)
        {
            ConfigurarDataGridView();
            ActualizarGridArticulos();
            dataGridViewArticulos.CellValueChanged += dataGridViewArticulos_CellValueChanged;
            dataGridViewArticulos.CellContentClick += dataGridViewArticulos_CellContentClick;
        }



        private void CargarDetallesComoEntradas()
        {
            foreach (var item in detallesCompra)
            {
                // Buscar el artículo en la base de datos
                var articulo = db.Articulo.Find(item.ArticuloID.Value);
                if (articulo == null)
                    continue; // Si no se encuentra, pasa al siguiente

                var detalleEntrada = new DetalleEntrada
                {
                    ArticuloID = item.ArticuloID.Value,
                    Presentacion = articulo.Presentacion, // ← Aquí traes la presentación desde la tabla Articulo
                    Cantidad = item.Cantidad.Value,
                    FechaVencimiento = null, // Se editará en el grid
                    Lote = $"LOTE-{DateTime.Now:yyyyMMddHHmmss}"
                };

                articulosEnEntrada.Add(detalleEntrada);
            }

            ActualizarGridArticulos();
        }


        bool articulosCargados = false;

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            // Mensaje de advertencia antes de continuar
            var confirmacion = MessageBox.Show(
                "¿Está seguro de que ha revisado todas las fechas de vencimiento?\n\n" +
                "📝 *Nota:* Si los artículos tienen distintas fechas de vencimiento, debe dividirlos en lotes diferentes.",
                "Confirmación de revisión",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirmacion != DialogResult.Yes)
            {
                MessageBox.Show("Revisión cancelada. Por favor verifique las fechas de vencimiento.");
                return;
            }


            if (articulosEnEntrada.Count == 0)
            {
                MessageBox.Show("Agregue al menos un artículo.");
                return;
            }

            if (!dateTimePickerFechaEntrada.Checked)
            {
                MessageBox.Show("Debe seleccionar la fecha de entrada.");
                return;
            }

            foreach (var detalle in articulosEnEntrada)
            {
                var tipoArticulo = db.Articulo
                                     .Where(a => a.ArticuloID == detalle.ArticuloID)
                                     .Select(a => a.TipoArticulo.NombreArticulo)
                                     .FirstOrDefault();

                if (tipoArticulo != null &&
                    !tipoArticulo.Equals("Herramientas de trabajo", StringComparison.OrdinalIgnoreCase) &&
                    detalle.FechaVencimiento == null)
                {
                    MessageBox.Show($"El artículo '{db.Articulo.Find(detalle.ArticuloID).Nombre}' requiere una fecha de vencimiento.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(detalle.Lote))
                {
                    detalle.Lote = $"AUTO-{DateTime.Now:yyyyMMddHHmmss}";
                }
            }

            var entrada = new EntradaAlmacen
            {
                FechaEntrada = dateTimePickerFechaEntrada.Value,
                UsuarioID = usuarioID,
                Observaciones = textBoxObservaciones.Text
            };

            db.EntradaAlmacen.Add(entrada);
            db.SaveChanges(); // Guardar para obtener EntradaID

            foreach (var detalle in articulosEnEntrada)
            {
                detalle.EntradaID = entrada.EntradaID;
                db.DetalleEntrada.Add(detalle);

                var inventarioExistente = db.InventarioActual.FirstOrDefault(inv =>
                    inv.ArticuloID == detalle.ArticuloID &&
                    inv.Lote == detalle.Lote &&
                    inv.FechaVencimiento == detalle.FechaVencimiento);

                if (inventarioExistente != null)
                {
                    inventarioExistente.CantidadDisponible += detalle.Cantidad;
                    inventarioExistente.FechaUltimaActualizacion = DateTime.Now;
                }
                else
                {
                    var nuevoInventario = new InventarioActual
                    {
                        ArticuloID = detalle.ArticuloID,
                        FechaVencimiento = detalle.FechaVencimiento ?? DateTime.Now.AddYears(10),
                        Lote = detalle.Lote,
                        CantidadDisponible = detalle.Cantidad,
                        FechaUltimaActualizacion = DateTime.Now
                    };

                    db.InventarioActual.Add(nuevoInventario);
                }
            }

            db.SaveChanges();
            MessageBox.Show("Entrada registrada con éxito.");

            articulosEnEntrada.Clear();
            ActualizarGridArticulos();
            this.Close();
        }


        private void ActualizarGridArticulos()
        {
            dataGridViewArticulos.DataSource = null;
            dataGridViewArticulos.Columns.Clear();
            dataGridViewArticulos.AutoGenerateColumns = false;

            var lista = articulosEnEntrada.Select(a => new ArticuloEntradaDTO
            {
                ArticuloID = a.ArticuloID,
                Nombre = db.Articulo.Find(a.ArticuloID).Nombre,
                Presentacion = a.Presentacion,
                Cantidad = a.Cantidad,
                FechaVencimiento = DateTime.Now, // o a.FechaVencimiento si lo tienes
                Lote = a.Lote
            }).ToList();

            // Agregar columnas manualmente
            dataGridViewArticulos.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Artículo",
                DataPropertyName = "Nombre",
                Width = 150
            });

            dataGridViewArticulos.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Presentación",
                DataPropertyName = "Presentacion",
                Width = 150
            });

            dataGridViewArticulos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Cantidad",  // 🔹 Esto es lo que faltaba
                HeaderText = "Cantidad",
                DataPropertyName = "Cantidad",
                Width = 80,
                DefaultCellStyle = {
                    Alignment = DataGridViewContentAlignment.MiddleRight,
                    Format = "N0"
                }
            });


            // Esta es tu columna personalizada con DateTimePicker
            var colFecha = new DataGridViewDateTimePickerColumn
            {
                Name = "FechaVencimiento",
                HeaderText = "Fecha Vencimiento",
                DataPropertyName = "FechaVencimiento",
                Width = 130,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "dd/MM/yyyy",
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            };
            dataGridViewArticulos.Columns.Add(colFecha);

            dataGridViewArticulos.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Lote",
                DataPropertyName = "Lote",
                Width = 150
            });


            dataGridViewArticulos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ArticuloID",
                DataPropertyName = "ArticuloID",
                Visible = false // Oculta la columna, pero permite acceder a su valor
            });

            var colBotonDividir = new DataGridViewButtonColumn
            {
                Name = "Dividir",
                HeaderText = "Dividir",
                Text = "Dividir",
                UseColumnTextForButtonValue = true,
                Width = 80
            };
            dataGridViewArticulos.Columns.Add(colBotonDividir);


            dataGridViewArticulos.DataSource = lista;

        }

        private void ConfigurarDataGridView()
        {
            dataGridViewArticulos.AutoGenerateColumns = false;
            dataGridViewArticulos.Columns.Clear();

            // Columna: Artículo
            var colArticulo = new DataGridViewTextBoxColumn
            {
                HeaderText = "Artículo",
                DataPropertyName = "ArticuloID",
                Width = 150,
                DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleLeft }
            };
            dataGridViewArticulos.Columns.Add(colArticulo);

            // Columna: Presentación
            var colPresentacion = new DataGridViewTextBoxColumn
            {
                HeaderText = "Presentación",
                DataPropertyName = "Presentacion",
                Width = 150,
                DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleLeft }
            };
            dataGridViewArticulos.Columns.Add(colPresentacion);

            // Columna: Cantidad
            var colCantidad = new DataGridViewTextBoxColumn
            {
                HeaderText = "Cantidad",
                DataPropertyName = "Cantidad",
                Width = 80,
                DefaultCellStyle = {
            Alignment = DataGridViewContentAlignment.MiddleRight,
            Format = "N0" // Sin decimales
        }
            };
            dataGridViewArticulos.Columns.Add(colCantidad);

            // Columna: Fecha de Vencimiento
            var colFechaVencimiento = new DataGridViewTextBoxColumn
            {
                HeaderText = "Fecha Vencimiento",
                DataPropertyName = "FechaVencimiento",
                Width = 130,
                DefaultCellStyle = {
            Format = "dd/MM/yyyy",
            Alignment = DataGridViewContentAlignment.MiddleCenter
        }
            };
            dataGridViewArticulos.Columns.Add(colFechaVencimiento);

            // Columna: Lote
            var colLote = new DataGridViewTextBoxColumn
            {
                HeaderText = "Lote",
                DataPropertyName = "Lote",
                Width = 150,
                DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleLeft }
            };
            dataGridViewArticulos.Columns.Add(colLote);

            // Estilos generales
            dataGridViewArticulos.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dataGridViewArticulos.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dataGridViewArticulos.RowHeadersVisible = false;
            dataGridViewArticulos.AllowUserToAddRows = false;
            dataGridViewArticulos.AllowUserToResizeRows = false;
            dataGridViewArticulos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewArticulos.MultiSelect = false;
            dataGridViewArticulos.BackgroundColor = Color.White;
            dataGridViewArticulos.GridColor = Color.LightGray;
        }

        private void dataGridViewArticulos_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dataGridViewArticulos.Columns[e.ColumnIndex].Name == "FechaVencimiento")
            {
                var fila = dataGridViewArticulos.Rows[e.RowIndex];
                int articuloID = Convert.ToInt32(fila.Cells["ArticuloID"].Value);
                int cantidad = Convert.ToInt32(fila.Cells[e.ColumnIndex].OwningRow.Cells["Cantidad"].Value);

                var nuevaFecha = fila.Cells["FechaVencimiento"].Value as DateTime?;

                // Identificar por índice
                var detalle = articulosEnEntrada[e.RowIndex];
                if (detalle.ArticuloID == articuloID && nuevaFecha.HasValue)
                {
                    detalle.FechaVencimiento = nuevaFecha.Value;
                }
            }
        }

        private void dataGridViewArticulos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dataGridViewArticulos.Columns[e.ColumnIndex].Name == "Dividir")
            {
                var fila = dataGridViewArticulos.Rows[e.RowIndex];
                int articuloID = Convert.ToInt32(fila.Cells["ArticuloID"].Value);
                int cantidad = Convert.ToInt32(fila.Cells[e.ColumnIndex].OwningRow.Cells["Cantidad"].Value);


                // Busca el detalle original
                var original = articulosEnEntrada
                        .FirstOrDefault(a => a.ArticuloID == articuloID && a.Cantidad == cantidad);

                if (original == null) return;

                // Solicita la cantidad a dividir
                string input = Microsoft.VisualBasic.Interaction.InputBox(
                    $"¿Cuántas unidades del artículo '{db.Articulo.Find(articuloID).Nombre}' desea mover al nuevo lote?",
                    "Dividir artículo",
                    "1");

                if (int.TryParse(input, out int cantidadNueva) && cantidadNueva > 0 && cantidadNueva < original.Cantidad)
                {
                    // Resta a la original
                    original.Cantidad -= cantidadNueva;

                    // Crea una nueva entrada con la cantidad dividida
                    var nuevo = new DetalleEntrada
                    {
                        ArticuloID = original.ArticuloID,
                        Cantidad = cantidadNueva,
                        Lote = $"LOTE-{DateTime.Now:yyyyMMddHHmmss}-{Guid.NewGuid().ToString().Substring(0, 4)}",
                        FechaVencimiento = null,
                        Presentacion = original.Presentacion
                    };

                    articulosEnEntrada.Add(nuevo);
                    ActualizarGridArticulos();
                }
                else
                {
                    MessageBox.Show("Cantidad no válida.");
                }
            }
        }
    }
}
