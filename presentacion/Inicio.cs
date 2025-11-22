using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace presentacion
{
    public partial class Inicio : Form
    {
        public Inicio()
        {
            InitializeComponent();
        }

        private void btnApps_Click(object sender, EventArgs e)
        {
            Apps formApp = new Apps();
            formApp.ShowDialog();
        }

        private void btnProgramadores_Click(object sender, EventArgs e)
        {
            Programadores formProgramador = new Programadores();
            formProgramador.ShowDialog();
        }

        private void btnSolicitudes_Click(object sender, EventArgs e)
        {
            Solicitudes formSolicitud = new Solicitudes();
            formSolicitud.ShowDialog();
        }
    }
}
