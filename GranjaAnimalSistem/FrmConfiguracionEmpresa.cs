using BLL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GranjaAnimalSistem
{
    public partial class FrmConfiguracionEmpresa : Form
    {
        private Image nuevoLogo;
        public FrmConfiguracionEmpresa()
        {
            InitializeComponent();
        }

        private void FrmConfiguracionEmpresa_Load(object sender, EventArgs e)
        {
            EstablecerModoEdicionEmpresa(false);

            txtNombreEmpresa.Text = ConfiguracionBLL.ObtenerNombreEmpresa();
            txtDireccionEmpresa.Text = ConfiguracionBLL.ObtenerDireccion();
            txtContactoEmpresa.Text = ConfiguracionBLL.ObtenerContacto();
            txtRNC.Text = ConfiguracionBLL.ObtenerRNC();

            byte[] logoBytes = ConfiguracionBLL.ObtenerLogoBytes();
            if (logoBytes != null)
            {
                using (var ms = new MemoryStream(logoBytes))
                {
                    picLogo.Image = Image.FromStream(ms);
                }
            }
        }

        private void btnCambiarLogo_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Imágenes|*.png;*.jpg";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                nuevoLogo = Image.FromFile(ofd.FileName);
                picLogo.Image = nuevoLogo;
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            ConfiguracionBLL.GuardarNombreEmpresa(txtNombreEmpresa.Text);
            ConfiguracionBLL.GuardarDireccion(txtDireccionEmpresa.Text);
            ConfiguracionBLL.GuardarContacto(txtContactoEmpresa.Text);
            ConfiguracionBLL.GuardarRNC(txtRNC.Text);
           
            if (nuevoLogo != null)
            {
                using (var ms = new MemoryStream())
                {
                    nuevoLogo.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                    ConfiguracionBLL.GuardarLogoBytes(ms.ToArray());
                }
            }

            MessageBox.Show("Datos de la empresa actualizados correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }

        private void EstablecerModoEdicionEmpresa(bool habilitar)
        {
            txtNombreEmpresa.Enabled = habilitar;
            txtDireccionEmpresa.Enabled = habilitar;
            txtContactoEmpresa.Enabled = habilitar;
            txtRNC.Enabled = habilitar;
            btnCambiarLogo.Enabled = habilitar;
            btnGuardar.Enabled = habilitar;
        }

        private bool enModoEdicionEmpresa = false;
        private void btnEditar_CheckedChanged(object sender, EventArgs e)
        {
            enModoEdicionEmpresa = !enModoEdicionEmpresa;
            EstablecerModoEdicionEmpresa(enModoEdicionEmpresa);
        }
    }
}
