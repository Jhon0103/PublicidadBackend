using AutoMapper;
using DTO;
using Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
namespace Service
{
    public class SolicitudSER
    {
        private Data.SolicitudDA objData;
        private readonly string cnBD = "";
        private readonly IMapper mapper;

        public SolicitudSER(string cnBD, IMapper mapper)
        {
            this.cnBD = cnBD;
            this.mapper = mapper;
        }
        public async Task<ResponseDTO<int>> insertaSolicitud(SolicitudDTO solicitud)
        {
            objData = new Data.SolicitudDA(this.cnBD);

            var entity = mapper.Map<SolicitudBE>(solicitud);

            var id = await objData.insertaSolicitud(entity);

            if (id <= 0)
            {
                return new ResponseDTO<int>
                {
                    status = 0,
                    code = 500,
                    message = "Error al insertar la solicitud",
                    data = 0
                };
            }

            return new ResponseDTO<int>
            {
                status = 1,
                code = 200,
                message = "Solicitud registrada correctamente",
                data = id
            };
        }
        public async Task<ResponseDTO<int>> actualizaSolicitudCliente(SolicitudDTO solicitud)
        {
            objData = new Data.SolicitudDA(this.cnBD);

            var entity = mapper.Map<SolicitudBE>(solicitud);

            var id = await objData.actualizaSolicitudCliente(entity);

            if (id <= 0)
            {
                return new ResponseDTO<int>
                {
                    status = 0,
                    code = 500,
                    message = "Error al insertar la solicitud",
                    data = 0
                };
            }

            return new ResponseDTO<int>
            {
                status = 1,
                code = 200,
                message = "Solicitud registrada correctamente",
                data = id
            };
        }

        public async Task<ResponseDTO<int>> actualizaSolicitud(SolicitudDTO solicitud)
        {
            objData = new Data.SolicitudDA(this.cnBD);

            var entity = mapper.Map<SolicitudBE>(solicitud);

            var id = await objData.actualizaSolicitud(entity);

            if (id <= 0)
            {
                return new ResponseDTO<int>
                {
                    status = 0,
                    code = 500,
                    message = "Error al insertar la solicitud",
                    data = 0
                };
            }

            return new ResponseDTO<int>
            {
                status = 1,
                code = 200,
                message = "Solicitud registrada correctamente",
                data = id
            };
        }
        public async Task<ResponseDTO<List<SolicitudDTO>>> listarSolicitud(string fechaInicio, string fechaFin, int idUsuario)
        {
            objData = new Data.SolicitudDA(this.cnBD);

            if (!DateTime.TryParse(fechaInicio, out DateTime fechaIni) ||
                !DateTime.TryParse(fechaFin, out DateTime fechaFinall))
            {
                return new ResponseDTO<List<SolicitudDTO>>
                {
                    status = 0,
                    code = 400,
                    message = "Fechas inválidas",
                    data = null
                };
            }

            var lista = await objData.listarSolicitud(fechaIni, fechaFinall, idUsuario);

            if (lista == null || !lista.Any())
            {
                return new ResponseDTO<List<SolicitudDTO>>
                {
                    status = 0,
                    code = 404,
                    message = "No se encontraron solicitudes",
                    data = null
                };
            }

            var listaDto = mapper.Map<List<SolicitudDTO>>(lista);

            return new ResponseDTO<List<SolicitudDTO>>
            {
                status = 1,
                code = 200,
                message = "OK",
                data = listaDto
            };
        }
        public async Task<ResponseDTO<List<SolicitudDTO>>> listarSolicitudCliente(string fechaInicio, string fechaFin, int idUsuario)
        {
            objData = new Data.SolicitudDA(this.cnBD);

            if (!DateTime.TryParse(fechaInicio, out DateTime fechaIni) ||
                !DateTime.TryParse(fechaFin, out DateTime fechaFinall))
            {
                return new ResponseDTO<List<SolicitudDTO>>
                {
                    status = 0,
                    code = 400,
                    message = "Fechas inválidas",
                    data = null
                };
            }

            var lista = await objData.listarSolicitudCliente(fechaIni, fechaFinall, idUsuario);

            if (lista == null || !lista.Any())
            {
                return new ResponseDTO<List<SolicitudDTO>>
                {
                    status = 0,
                    code = 404,
                    message = "No se encontraron solicitudes",
                    data = null
                };
            }

            var listaDto = mapper.Map<List<SolicitudDTO>>(lista);

            return new ResponseDTO<List<SolicitudDTO>>
            {
                status = 1,
                code = 200,
                message = "OK",
                data = listaDto
            };
        }
        public async Task<ResponseDTO<List<tipoSolicitudDTO>>> listarTipoSolicitud()
        {
            objData = new Data.SolicitudDA(this.cnBD);

            var lista = await objData.listarTipoSolicitud();

            if (lista == null || !lista.Any())
            {
                return new ResponseDTO<List<tipoSolicitudDTO>>
                {
                    status = 0,
                    code = 404,
                    message = "No se encontraron tipos de Solicitud",
                    data = null
                };
            }

            var listaDto = mapper.Map<List<tipoSolicitudDTO>>(lista);

            return new ResponseDTO<List<tipoSolicitudDTO>>
            {
                status = 1,
                code = 200,
                message = "OK",
                data = listaDto
            };
        }
        public async Task<ResponseDTO<SolicitudDashboardDTO>> obtenerDashboard(DateTime fechaIni, DateTime fechaFin)
        {
            objData = new Data.SolicitudDA(this.cnBD);

            var beResult = await objData.obtenerDashboard(fechaIni, fechaFin);

            var dto = mapper.Map<SolicitudDashboardDTO>(beResult);

            return new ResponseDTO<SolicitudDashboardDTO>
            {
                status = 1,
                code = 200,
                message = "Dashboard generado correctamente",
                data = dto
            };
        }

    }
}
