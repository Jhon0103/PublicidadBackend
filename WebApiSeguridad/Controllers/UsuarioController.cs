using AutoMapper;
using DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Threading.Tasks;

namespace WebApiSeguridad.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuarioController : ControllerBase
    {

        private readonly IConfiguration _configuration;
        private readonly IMapper mapper;
        private readonly string cnBD = "";
        private Service.UsuarioSER objBss;

        private readonly string rutaArchivo = "";

        public UsuarioController(IConfiguration configuracion, IMapper mapper)
        {
            this._configuration = configuracion;
            this.mapper = mapper;
            this.cnBD = this._configuration.GetConnectionString("cn_bd_sige");
            this.rutaArchivo = this._configuration.GetSection("Usuario:partidaRegistral").Value;
        }

        [HttpGet]
        [Route("listarUsuarioModulo")]
        public async Task<ActionResult<ResponseDTO<ModuloDTO>>> listarUsuarioModulo(int idUsuario)
        {
            objBss = new Service.UsuarioSER(this.cnBD, this.mapper);

            try
            {
                var result = await objBss.listarUsuarioModulo(idUsuario);

                if (result.status == 0)
                    return NotFound(result); // ya viene con status y message

                return Ok(result); // status = 1, todo bien
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ResponseDTO<UsuarioDTO>
                {
                    status = 0,
                    code = 500,
                    message = "Error interno del servidor",
                    errors = ex.Message
                });
            }
        }


        [HttpPost]
        [Route("validarUsuario")]
        public async Task<ActionResult<ResponseDTO<UsuarioDTO>>> validarLogin(UsuarioLoginDTO dto)
        {
            objBss = new Service.UsuarioSER(this.cnBD, this.mapper);

            try
            {
                var result = await objBss.validarLogin(dto);

                if (result.status == 0)
                    return NotFound(result); // ya viene con status y message

                return Ok(result); // status = 1, todo bien
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ResponseDTO<UsuarioDTO>
                {
                    status = 0,
                    code = 500,
                    message = "Error interno del servidor",
                    errors = ex.Message
                });
            }
        }

        [HttpPost]
        [Route("crearUsuario")]
        public async Task<ActionResult<ResponseDTO<RegistroUsuarioDTO>>> crearUsuario(RegistroUsuarioDTO dto)
        {
            objBss = new Service.UsuarioSER(this.cnBD, this.mapper);

            try
            {
                var result = await objBss.crearUsuario(dto);

                if (result.status == 0)
                    return NotFound(result); // ya viene con status y message

                return Ok(result); // status = 1, todo bien
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ResponseDTO<UsuarioDTO>
                {
                    status = 0,
                    code = 500,
                    message = "Error interno del servidor",
                    errors = ex.Message
                });
            }
        }

        [HttpPost]
        [Route("uploadFile")]
        public async Task<ActionResult> uploadFile(long id, [Required][FromForm] List<IFormFile> files)
        {
            objBss = new Service.UsuarioSER(this.cnBD, this.mapper);

            for (int i = 0; i < files.Count; i++)
            {
                using var fstream = new MemoryStream();
                await files[i].CopyToAsync(fstream);
                objBss = new Service.UsuarioSER(this.cnBD, this.mapper);
                await objBss.Save(id, files[i].FileName, fstream, this.rutaArchivo);
                await fstream.DisposeAsync();
                fstream.Close();
            }

            return Ok();
        }

    }
}
