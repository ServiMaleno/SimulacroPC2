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
    public partial class ActualizarSolicitud: Form
    {
        private nApp negocioApp = new nApp();
        private nProgramador negocioProgramador = new nProgramador();
        private nSolicitud negocioSolicitud = new nSolicitud();
        private int _solicitudId;
        public ActualizarSolicitud(int solicitudId)
        {
            InitializeComponent();
            CargarComboApp();
            CargarComboProgramador();
            _solicitudId = solicitudId;
            CargarDatosSolicitud();
        }
        public void CargarComboApp()
        {
            List<App> ListaApps = negocioApp.LeerApps();
            cmbApps.DataSource = ListaApps;
            cmbApps.DisplayMember = "Tipo";
            cmbApps.ValueMember = "AppId";
        }

        public void CargarComboProgramador()
        {
            List<Programador> ListaProgramadores = negocioProgramador.LeerProgramadores();
            cmbProgramadores.DataSource = ListaProgramadores;
            cmbProgramadores.DisplayMember = "NombreCompleto";
            cmbProgramadores.ValueMember = "ProgramadorId";
        }

        public void CargarDatosSolicitud()
        {
            Solicitud solicitud = negocioSolicitud.LeerSolicitudPorId(_solicitudId);
            cmbTipoSolicitud.SelectedItem = solicitud.TipoSolicitud;
            cmbApps.SelectedValue = solicitud.AppId;
            cmbProgramadores.SelectedValue = solicitud.ProgramadorId;
            dtpFecha.Value = solicitud.FechaHoraSolicitud.Date;
            dtpHora.Value = solicitud.FechaHoraSolicitud;
            txtSolicitudId.Text = solicitud.SolicitudId.ToString();
        }

        private void btnActualizarSolicitud_Click(object sender, EventArgs e)
        {
            string tipoSolicitud = cmbTipoSolicitud.SelectedItem.ToString();
            int appId = Convert.ToInt32(cmbApps.SelectedValue);
            int programadorId = Convert.ToInt32(cmbProgramadores.SelectedValue);

            DateTime fecha = dtpFecha.Value.Date;
            TimeSpan hora = dtpHora.Value.TimeOfDay;

            DateTime fechaHoraSolicitud = fecha.Add(hora);

            negocioSolicitud.ActualizarSolicitud(_solicitudId, tipoSolicitud, fechaHoraSolicitud, programadorId, appId);
            MessageBox.Show("Solicitud actualizada correctamente");
            //this.Close();
        }
    }
}
