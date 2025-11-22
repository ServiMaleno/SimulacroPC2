using datos;
using negocio;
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
    public partial class Apps : Form
    {
        public Apps()
        {
            InitializeComponent();
        }

        private nApp negocioApp = new nApp();
        private void btnLeerApps_Click(object sender, EventArgs e)
        {
            List<App> ListaApps = negocioApp.LeerApps();
            dgvLeerApps.DataSource = ListaApps;
        }
    }
}
