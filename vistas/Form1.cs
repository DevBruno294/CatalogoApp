using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using dominio;


namespace vistas
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            AgregarP agregar = new AgregarP();

            agregar.ShowDialog();
        }

        private void btnDetalle_Click(object sender, EventArgs e)
        {
            DetalleP detalle = new DetalleP();

            detalle.ShowDialog();
        }
    }
}
