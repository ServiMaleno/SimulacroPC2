using datos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace negocio
{
    public class nSolicitud
    {
        private dSolicitud datosSolicitud = new dSolicitud();

        public List<Solicitud> LeerSolicitudes()
        {
            return datosSolicitud.LeerSolicitudes();
        }
        public void CrearSolicitud(string tipoSolicitud, DateTime fechaHoraSolicitud, int programadorId, int appId)
        {
            datosSolicitud.CrearSolicitud(tipoSolicitud, fechaHoraSolicitud, programadorId, appId);
        }
        public void EliminarSolicitud(int solicitudId)
        {
            datosSolicitud.EliminarSolicitud(solicitudId);
        }
        public void ActualizarSolicitud(int solicitudId, string tipoSolicitud, DateTime fechaHoraSolicitud, int programadorId, int appId)
        {
            datosSolicitud.ActualizarSolicitud(solicitudId, tipoSolicitud, fechaHoraSolicitud, programadorId, appId);
        }
        public Solicitud LeerSolicitudPorId(int solicitudId)
        {
            return datosSolicitud.LeerSolicitudPorId(solicitudId);
        }
        public void AtenderSolicitud(int solicitudId)
        {
            datosSolicitud.AtenderSolicitud(solicitudId);
        }
    }
}
