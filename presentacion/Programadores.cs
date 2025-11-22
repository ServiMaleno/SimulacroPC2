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
    public partial class Programadores : Form
    {
        public Programadores()
        {
            InitializeComponent();
        }
        private nProgramador negocioProgramador = new nProgramador();
        private void btnLeerProgramadores_Click(object sender, EventArgs e)
        {
            List<Programador> LeerProgramadores = negocioProgramador.LeerProgramadores();
            dgvLeerProgramadores.DataSource= LeerProgramadores;
        }
    }
}
