using Dapper;
using Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;

namespace Data
{
    public class SolicitudDA
    {
        private readonly string cnBD = "";
        private string sqlQuery = "";
        public SolicitudDA(string cnBD)
        {
            this.cnBD = cnBD;
        }
        public async Task<int> insertaSolicitud(SolicitudBE solicitud)
        {
            sqlQuery = "insertaSolicitud";

            var p = new DynamicParameters();
            p.Add("proyecto", solicitud.proyecto);
            p.Add("descripcion", solicitud.descripcion);
            p.Add("idTipoSolicitud", solicitud.idTipoSolicitud);
            p.Add("fechaEstimadaUsuario", solicitud.fechaEstimadaUsuario);
            p.Add("idUsuario", solicitud.idUsuario);

            using (SqlConnection sqlCn = new SqlConnection(this.cnBD))
            {
                return sqlCn.QueryFirstOrDefault<int>(sqlQuery, p, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<List<SolicitudBE>> listarSolicitud(DateTime fechaIni, DateTime fechaFin, int idUsuario)
        {
            sqlQuery = "listarSolicitud";

            var p = new DynamicParameters();
            p.Add("fechaIni", fechaIni);
            p.Add("fechaFin", fechaFin);
            p.Add("idUsuario", idUsuario);

            using (SqlConnection sqlCn = new SqlConnection(this.cnBD))
            {
                var result = await sqlCn.QueryAsync<SolicitudBE>(sqlQuery, p, commandType: CommandType.StoredProcedure);
                return result.ToList();
            }
        }
        public async Task<int> actualizaSolicitudCliente(SolicitudBE solicitud)
        {
            sqlQuery = "actualizaSolicitudCliente";

            var p = new DynamicParameters();
            p.Add("idSolicitud", solicitud.idSolicitud);
            p.Add("proyecto", solicitud.proyecto);
            p.Add("descripcion", solicitud.descripcion);
            p.Add("idTipoSolicitud", solicitud.idTipoSolicitud);
            p.Add("fechaEstimadaUsuario", solicitud.fechaEstimadaUsuario);
            p.Add("idUsuario", solicitud.idUsuario);

            using (SqlConnection sqlCn = new SqlConnection(this.cnBD))
            {
                return sqlCn.QueryFirstOrDefault<int>(sqlQuery, p, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<int> actualizaSolicitud(SolicitudBE solicitud)
        {
            sqlQuery = "editarSolicitud";

            var p = new DynamicParameters();
            p.Add("idSolicitud", solicitud.idSolicitud);
            p.Add("idEstadoSolicitud", solicitud.idEstadoSolicitud);
            p.Add("fechaEstimadaEntrega", solicitud.fechaEstimadaEntrega);
            p.Add("comentarios", solicitud.comentarios);
            p.Add("idUsuario", solicitud.idUsuario);

            using (SqlConnection sqlCn = new SqlConnection(this.cnBD))
            {
                return sqlCn.QueryFirstOrDefault<int>(sqlQuery, p, commandType: CommandType.StoredProcedure);
            }
        }
        public async Task<List<SolicitudBE>> listarSolicitudCliente(DateTime fechaIni, DateTime fechaFin, int idUsuario)
        {
            sqlQuery = "listarSolicitudCliente";

            var p = new DynamicParameters();
            p.Add("fechaIni", fechaIni);
            p.Add("fechaFin", fechaFin);
            p.Add("idUsuario", idUsuario);

            using (SqlConnection sqlCn = new SqlConnection(this.cnBD))
            {
                var result = await sqlCn.QueryAsync<SolicitudBE>(sqlQuery, p, commandType: CommandType.StoredProcedure);
                return result.ToList();
            }
        }
        
        public async Task<List<tipoSolicitudBE>> listarTipoSolicitud()
        {
            sqlQuery = "listarTipoSolicitud";

            var p = new DynamicParameters(); 

            using (SqlConnection sqlCn = new SqlConnection(this.cnBD))
            {
                var result = await sqlCn.QueryAsync<tipoSolicitudBE>(sqlQuery, p, commandType: CommandType.StoredProcedure);
                return result.ToList();
            }
        }

        public async Task<SolicitudDashboardBE> obtenerDashboard(DateTime fechaIni, DateTime fechaFin)
        {
            sqlQuery = "dashboardSolcitud";

            var p = new DynamicParameters();
            p.Add("fechaIni", fechaIni);
            p.Add("fechaFin", fechaFin);

            using (SqlConnection sqlCn = new SqlConnection(this.cnBD))
            {
                using (var multi = await sqlCn.QueryMultipleAsync(sqlQuery, p, commandType: CommandType.StoredProcedure))
                {
                    var be = new SolicitudDashboardBE();

                    // 1er SELECT → estados
                    var estado = await multi.ReadAsync();
                    foreach (var row in estado)
                    {
                        int idEstado = (int)row.idEstadoSolicitud;
                        int cantidad = (int)row.cantidad;

                        if (idEstado == 2) be.Aprobadas = cantidad;
                        if (idEstado == 3) be.Rechazadas = cantidad;
                    }
                    be.TotalSolicitudes = be.Aprobadas + be.Rechazadas;

                    // 2do SELECT → por tipo
                    be.SolicitudesPorTipo = (await multi.ReadAsync<SolicitudPorTipoBE>()).ToList();

                    // 3er SELECT → por fecha
                    be.SolicitudesPorFecha = (await multi.ReadAsync<SolicitudPorFechaBE>()).ToList();

                    return be;
                }

            }
        }


    }
}
