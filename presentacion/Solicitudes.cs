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
    public partial class Solicitudes : Form
    {
        private nSolicitud negocioSolicitud = new nSolicitud();
        private nProgramador negocioProgramador = new nProgramador();
        private nApp negocioApp = new nApp();
        public Solicitudes()
        {
            InitializeComponent();
            ListarSolicitudes();
            CargarComboProgramadores();
            CargarComboApps();
        }
        public void ListarSolicitudes()
        {
            dgvListaSolicitudes.DataSource = negocioSolicitud.LeerSolicitudes();
        }
        public void CargarComboProgramadores()
        {
            List<Programador> ListaProgramadores = negocioProgramador.LeerProgramadores();
            cmbProgramadores.DataSource = ListaProgramadores;
            cmbProgramadores.DisplayMember = "NombreCompleto";
            cmbProgramadores.ValueMember = "ProgramadorId";
        }
        public void CargarComboApps()
        {
            List<App> ListarApps = negocioApp.LeerApps();
            cmbApps.DataSource = ListarApps;
            cmbApps.DisplayMember = "Tipo";
            cmbApps.ValueMember = "AppId";
        }
        private void btnCrearSolicitud_Click(object sender, EventArgs e)
        {
            if (cmbTipoSolicitud.SelectedItem == null)
            {
                MessageBox.Show("Seleccione Tipo de Solicitud");
                return;
            }

            DateTime fechaSolicitud = dtpFechaSolicitud.Value.Date;
            TimeSpan horaSolicitud = dtpHoraSolicitud.Value.TimeOfDay;

            DateTime fechaHoraSolicitud = fechaSolicitud.Add(horaSolicitud);

            if (fechaHoraSolicitud < DateTime.Now)
            {
                MessageBox.Show("La fecha y hora de solicitud no deben ser anterior a la fecha actual");
                return;
            }

            string tipoSolicitud = cmbTipoSolicitud.SelectedItem.ToString();
            int programadorId = Convert.ToInt32(cmbProgramadores.SelectedValue);
            int appId = Convert.ToInt32(cmbApps.SelectedValue);

            negocioSolicitud.CrearSolicitud(tipoSolicitud, fechaHoraSolicitud, programadorId, appId);
            MessageBox.Show("Solicitud creada correctamente");
            ListarSolicitudes();
        }
        private void btnEliminarSolicitud_Click(object sender, EventArgs e)
        {
            if (dgvListaSolicitudes.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione una solicitud para eliminarla");
                return;
            }
            bool solicitudAtendida = Convert.ToBoolean(dgvListaSolicitudes.CurrentRow.Cells["Atendido"].Value);
            if (solicitudAtendida == true)
            {
                MessageBox.Show("No se puede eliminar una solicitud atendida");
                return;
            }
            else
            {
                int solicitudId = Convert.ToInt32(dgvListaSolicitudes.CurrentRow.Cells["SolicitudId"].Value);
                DialogResult confirmarEliminar = MessageBox.Show("¿Esta seguro que desea eliminar la solicitud?", "Confirmar", MessageBoxButtons.YesNo);
                if (confirmarEliminar == DialogResult.Yes)
                {
                    negocioSolicitud.EliminarSolicitud(solicitudId);
                    MessageBox.Show("Solicitud eliminina correctamente");
                    ListarSolicitudes();
                }
            }

        }
        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (dgvListaSolicitudes.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione una solicitud para actualizar");
                return;
            }

            bool solicitudAtendida = Convert.ToBoolean(dgvListaSolicitudes.CurrentRow.Cells["Atendido"].Value);
            if (solicitudAtendida == true)
            {
                MessageBox.Show("No se puede actualizar una solicitud atendida");
                return;
            }
            else
            {
                int solicitudId = Convert.ToInt32(dgvListaSolicitudes.CurrentRow.Cells["SolicitudId"].Value);
                ActualizarSolicitud formActualizarSolicitud = new ActualizarSolicitud(solicitudId);
                formActualizarSolicitud.ShowDialog();
                ListarSolicitudes();
            }
        }
        private void btnAtenderSolicitud_Click(object sender, EventArgs e)
        {
            if (dgvListaSolicitudes.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione una solicitud para atenderla");
                return;
            }
            else
            {
                bool solicitudAtendida = Convert.ToBoolean(dgvListaSolicitudes.CurrentRow.Cells["Atendido"].Value);
                if (solicitudAtendida == true)
                {
                    MessageBox.Show("La solicitud ya fue atendida");
                    return;
                }
                else
                {
                    int solicitudId = Convert.ToInt32(dgvListaSolicitudes.CurrentRow.Cells["SolicitudId"].Value);
                    negocioSolicitud.AtenderSolicitud(solicitudId);
                    MessageBox.Show("Solicitud atendida correctamente");
                    ListarSolicitudes();
                }
            }
        }
    }
}
