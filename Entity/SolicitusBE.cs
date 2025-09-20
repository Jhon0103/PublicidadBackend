using System;
using System.Collections.Generic;

namespace Entity
{
    public class SolicitudBE
    {
        public long idSolicitud { get; set; }
        public string proyecto { get; set; }
        public string descripcion { get; set; }
        public int idTipoSolicitud { get; set; }
        public DateTime? fechaEstimadaUsuario { get; set; }
        public DateTime? fechaEstimadaEntrega { get; set; }
        public int idEstadoSolicitud { get; set; }
        public string comentarios { get; set; }
        public int idUsuario { get; set; }

        // Campos del join
        public string tipoSolicitud { get; set; }
        public string estado { get; set; }
        public DateTime? fechaCrea { get; set; }
        public string usuario { get; set; }
    }
    public class tipoSolicitudBE
    {
        public int idTipoSolicitud { get; set; }
        public string tipoSolicitud { get; set; }
        public string descripcion { get; set; }
    }
    public class SolicitudDashboardBE
    {
        public int TotalSolicitudes { get; set; }
        public int Aprobadas { get; set; }
        public int Rechazadas { get; set; }
        public List<SolicitudPorTipoBE> SolicitudesPorTipo { get; set; } = new();
        public List<SolicitudPorFechaBE> SolicitudesPorFecha { get; set; } = new();
    }

    public class SolicitudPorTipoBE
    {
        public int IdTipoSolicitud { get; set; }
        public string NombreTipo { get; set; } = string.Empty;
        public int Cantidad { get; set; }
    }

    public class SolicitudPorFechaBE
    {
        public DateTime Fecha { get; set; }
        public int Cantidad { get; set; }
    }

}
