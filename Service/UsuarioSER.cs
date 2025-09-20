using AutoMapper;
using DTO;
using Entity;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Service
{
    public class UsuarioSER
    {
        private Data.UsuarioDA objData;
        private readonly string cnBD = "";
        private readonly IMapper mapper;        

        public UsuarioSER(string cnBD, IMapper mapper)
        {
            this.cnBD = cnBD;
            this.mapper = mapper;                 
        }

        public async Task<ResponseDTO<UsuarioDTO>> validarLogin(UsuarioLoginDTO dto)
        {
            objData = new Data.UsuarioDA(this.cnBD);

            var usuario = await objData.validarLogin(dto.user);

            if (usuario == null || usuario.Count<= 0)
            {
                return new ResponseDTO<UsuarioDTO>
                {
                    status = 0,
                    code = 404,
                    message = "Usuario no encontrado",
                    data = null
                };
            }

            var usuarioDto = mapper.Map<UsuarioDTO>(usuario.FirstOrDefault());

            if (usuarioDto.password == dto.password)
            {
                return new ResponseDTO<UsuarioDTO>
                {
                    status = 1,
                    code = 200,
                    message = "OK",
                    data = usuarioDto
                };
            }
            else
            {
                return new ResponseDTO<UsuarioDTO>
                {
                    status = 0,
                    code = 404,
                    message = "Contraseña incorrecta",
                    data = null
                };
            }
        }
        public async Task<ResponseDTO<RegistroUsuarioDTO>> crearUsuario(RegistroUsuarioDTO dto)
        {
            objData = new Data.UsuarioDA(this.cnBD);;

            var entity = mapper.Map<RegistroUsuarioBE>(dto);

            var usuario = await objData.crearUsuario(entity);

            var usuarioDto = mapper.Map<RegistroUsuarioDTO>(usuario.FirstOrDefault());

            if (usuarioDto.idUsuario <= 0)
            {
                return new ResponseDTO<RegistroUsuarioDTO>
                {
                    status = 0,
                    code = 500,
                    message = "Error al insertar la solicitud",
                    data = null
                };
            }
            return new ResponseDTO<RegistroUsuarioDTO>
            {
                status = 1,
                code = 200,
                message = "Solicitud registrada correctamente",
                data = usuarioDto
            };
        }
        public async Task<ResponseDTO<List<ModuloDTO>>> listarUsuarioModulo(int idUsuario)

        {
            objData = new Data.UsuarioDA(this.cnBD);

            byte[] claveBDBytes = null;
            var usuarioModulo = await objData.listarUsuarioModulo(idUsuario);

            if (usuarioModulo == null || usuarioModulo.Count <= 0)
            {
                return new ResponseDTO<List<ModuloDTO>>
                {
                    status = 0,
                    code = 404,
                    message = "El usuario no está habilitado para uso",
                    data = null
                };
            }

            var usuarioModuloDto = mapper.Map<List<ModuloDTO>>(usuarioModulo);


            return new ResponseDTO<List<ModuloDTO>>
            {
                status = 1,
                code = 200,
                message = "OK",
                data = usuarioModuloDto
            };
        }
        public async Task Save(long id, string fileName, MemoryStream content, string ruta)
        {
            var DirectoryPath = Path.Combine(ruta, id.ToString());
            var filePath = Path.Combine(ruta, id.ToString(), fileName);

            if (!Directory.Exists(DirectoryPath))
            {
                Directory.CreateDirectory(DirectoryPath);
            }
            content.Position = 0;
            await using var fstream = new FileStream(filePath, FileMode.Create);
            await content.CopyToAsync(fstream);
        }
    }
}
