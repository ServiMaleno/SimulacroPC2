using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace datos
{
    public class dSolicitud
    {
        private Simulacro_PC2_202520Entities dbcontex = new Simulacro_PC2_202520Entities();

        public List<Solicitud> LeerSolicitudes()
        {
            Simulacro_PC2_202520Entities dbcontex = new Simulacro_PC2_202520Entities();
            return dbcontex.Solicitud.Where(s => s.Eliminado == false).ToList();
        }
        public void CrearSolicitud(string tipoSolicitud, DateTime fechaHoraSolicitud, int programadorId, int appId)
        {
            Solicitud nuevaSolicitud = new Solicitud
            {
                TipoSolicitud = tipoSolicitud,
                FechaHoraSolicitud = fechaHoraSolicitud,
                Atendido = false,
                FechaCreacion = DateTime.Now,
                Activo = true,
                Eliminado = false,
                ProgramadorId = programadorId,
                AppId = appId
            };
            dbcontex.Solicitud.Add(nuevaSolicitud);
            dbcontex.SaveChanges();
        }
        public void EliminarSolicitud(int solicitudId)
        {
            Solicitud solicitudEliminar = dbcontex.Solicitud.FirstOrDefault(s => s.SolicitudId == solicitudId);
            solicitudEliminar.Eliminado = true;
            dbcontex.SaveChanges();
        }
        public void ActualizarSolicitud(int solicitudId, string tipoSolicitud, DateTime fechaHoraSolicitud, int programadorId, int appId)
        {
            Solicitud solicitud = dbcontex.Solicitud.FirstOrDefault(s => s.SolicitudId == solicitudId);
            solicitud.TipoSolicitud = tipoSolicitud;
            solicitud.FechaHoraSolicitud = fechaHoraSolicitud;
            solicitud.ProgramadorId = programadorId;
            solicitud.AppId = appId;
            dbcontex.SaveChanges();
        }
        public Solicitud LeerSolicitudPorId(int solicitudId)
        {
            return dbcontex.Solicitud.FirstOrDefault(s => s.SolicitudId == solicitudId);
        }
        public void AtenderSolicitud(int solicitudId)
        {
            Solicitud solicitud = dbcontex.Solicitud.FirstOrDefault(s => s.SolicitudId == solicitudId);
            solicitud.Atendido = true;
            dbcontex.SaveChanges();
        }
    }
}
