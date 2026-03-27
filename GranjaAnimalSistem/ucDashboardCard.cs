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
    public partial class ucDashboardCard : UserControl
    {
        public ucDashboardCard()
        {
            InitializeComponent();
        }

        public string Descripcion
        {
            get => lblDescripcion.Text;
            set => lblDescripcion.Text = value;
        }

        public string Valor
        {
            get => lblValor.Text;
            set => lblValor.Text = value;
        }

        public Image Icono
        {
            get => PictureBox.Image;
            set => PictureBox.Image = value;
        }

        public Color ColorFondo
        {
            get => panel1.BackColor;
            set => panel1.BackColor = value;
        }
    }
}
