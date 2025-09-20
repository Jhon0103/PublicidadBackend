using System;
using System.Collections.Generic;

namespace DTO
{
    public class SolicitudDTO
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
    public class tipoSolicitudDTO
    {
        public int idTipoSolicitud { get; set; }
        public string tipoSolicitud { get; set; }
        public string descripcion { get; set; }
    }

    public class SolicitudDashboardDTO
    {
        public int TotalSolicitudes { get; set; }
        public int Aprobadas { get; set; }
        public int Rechazadas { get; set; }
        public List<SolicitudPorTipoDTO> SolicitudesPorTipo { get; set; } = new();
        public List<SolicitudPorFechaDTO> SolicitudesPorFecha { get; set; } = new();
    }

    public class SolicitudPorTipoDTO
    {
        public int IdTipoSolicitud { get; set; }
        public string NombreTipo { get; set; } = string.Empty;
        public int Cantidad { get; set; }
    }

    public class SolicitudPorFechaDTO
    {
        public DateTime Fecha { get; set; }
        public int Cantidad { get; set; }
    }

}
