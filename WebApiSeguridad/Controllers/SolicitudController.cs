using AutoMapper;
using DTO;
using Entity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System;
using System.Threading.Tasks;

namespace WebApiSeguridad.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SolicitudController : Controller
    {
        private readonly IConfiguration _configuration;
        private readonly IMapper mapper;
        private readonly string cnBD = "";
        private Service.SolicitudSER objBss;

        public SolicitudController(IConfiguration configuracion, IMapper mapper)
        {
            this._configuration = configuracion;
            this.mapper = mapper;
            this.cnBD = this._configuration.GetConnectionString("cn_bd_sige");
        }
        [HttpPost]
        [Route("insertarSolicitud")]
        public async Task<ActionResult<ResponseDTO<int>>> insertarSolicitud(SolicitudDTO solicitud)
        {
            objBss = new Service.SolicitudSER(this.cnBD, this.mapper);

            try
            {
                var result = await objBss.insertaSolicitud(solicitud);

                if (result.status == 0)
                    return BadRequest(result);

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ResponseDTO<SolicitudDTO>
                {
                    status = 0,
                    code = 500,
                    message = "Error interno del servidor",
                    errors = ex.Message
                });
            }
        }
        [HttpPost]
        [Route("actualizaSolicitudCliente")]
        public async Task<ActionResult<ResponseDTO<int>>> actualizaSolicitudCliente(SolicitudDTO solicitud)
        {
            objBss = new Service.SolicitudSER(this.cnBD, this.mapper);

            try
            {
                var result = await objBss.actualizaSolicitudCliente(solicitud);

                if (result.status == 0)
                    return BadRequest(result);

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ResponseDTO<SolicitudDTO>
                {
                    status = 0,
                    code = 500,
                    message = "Error interno del servidor",
                    errors = ex.Message
                });
            }
        }
        [HttpPost]
        [Route("actualizaSolicitud")]
        public async Task<ActionResult<ResponseDTO<int>>> actualizaSolicitud(SolicitudDTO solicitud)
        {
            objBss = new Service.SolicitudSER(this.cnBD, this.mapper);

            try
            {
                var result = await objBss.actualizaSolicitud(solicitud);

                if (result.status == 0)
                    return BadRequest(result);

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ResponseDTO<SolicitudDTO>
                {
                    status = 0,
                    code = 500,
                    message = "Error interno del servidor",
                    errors = ex.Message
                });
            }
        }
        [HttpGet]
        [Route("listarSolicitud")]
        public async Task<ActionResult<ResponseDTO<SolicitudDTO>>> listarSolicitud(string fechaIni, string fechaFin, int Idusuario)
        {
            objBss = new Service.SolicitudSER(this.cnBD, this.mapper);

            try
            {
                var result = await objBss.listarSolicitud(fechaIni, fechaFin, Idusuario);

                if (result.status == 0)
                    return BadRequest(result);

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ResponseDTO<SolicitudDTO>
                {
                    status = 0,
                    code = 500,
                    message = "Error interno del servidor",
                    errors = ex.Message
                });
            }
        }
        [HttpGet]
        [Route("listarSolicitudCliente")]
        public async Task<ActionResult<ResponseDTO<SolicitudDTO>>> listarSolicitudCliente(string fechaIni, string fechaFin, int Idusuario)
        {
            objBss = new Service.SolicitudSER(this.cnBD, this.mapper);

            try
            {
                var result = await objBss.listarSolicitudCliente(fechaIni, fechaFin, Idusuario);

                if (result.status == 0)
                    return BadRequest(result);

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ResponseDTO<SolicitudDTO>
                {
                    status = 0,
                    code = 500,
                    message = "Error interno del servidor",
                    errors = ex.Message
                });
            }
        }
        [HttpGet]
        [Route("listarTipoSolicitud")]
        public async Task<ActionResult<ResponseDTO<SolicitudDTO>>> listarTipoSolicitud()
        {
            objBss = new Service.SolicitudSER(this.cnBD, this.mapper);

            try
            {
                var result = await objBss.listarTipoSolicitud();

                if (result.status == 0)
                    return BadRequest(result);

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ResponseDTO<SolicitudDTO>
                {
                    status = 0,
                    code = 500,
                    message = "Error interno del servidor",
                    errors = ex.Message
                });
            }
        }

        [HttpGet("obtenerDashboard")]
        public async Task<ActionResult<ResponseDTO<SolicitudDashboardDTO>>> obtenerDashboard(
        [FromQuery] DateTime fechaIni,
        [FromQuery] DateTime fechaFin)
        {
            objBss = new Service.SolicitudSER(this.cnBD, this.mapper);
            var response = await objBss.obtenerDashboard(fechaIni, fechaFin);
            return Ok(response);
        }

    }

}
