using System;

namespace DTO
{
    public class UsuarioDTO
    {
        public int idUsuario { get; set; }
        public int? idPersona { get; set; }
        public string user { get; set; }
        public string password { get; set; }
        public string usuario { get; set; }
        public string numeroDocumento { get; set; }
        public string correo { get; set; }
        public bool estado { get; set; }
        public string codigoCliente { get; set; }
        public int idPerfil { get; set; }
    }

    public class UsuarioLoginDTO
    {   
        
        public string user { get; set; }
        public string password { get; set; }
    }
    public class RegistroUsuarioDTO
    {
        public int idUsuario { get; set; }             // campo [user] del login
        public string user { get; set; }             // campo [user] del login
        public string password { get; set; }
        public string nombreUsuario { get; set; }    // campo [usuario] del login
        public string numeroDocumento { get; set; }
        public string correo { get; set; }
        public bool estado { get; set; } = true;

        // Datos de persona (tabla persona)
        public string nombres { get; set; }
        public string apellidoPaterno { get; set; }
        public string apellidoMaterno { get; set; }
        public DateTime? fechaNacimiento { get; set; }
        public string celular { get; set; }
        public int idTipoDocumento { get; set; } = 1; // 1 = DNI por defecto, o lo que uses
        public string contacto { get; set; } = "";
        public int? codigoCliente { get; set; }

        // Datos de empresa (si aplica)
        public bool esEmpresa { get; set; }              // clave para saber si hay que insertar empresa
        public string? razonSocial { get; set; }
        public string? ruc { get; set; }
        public bool? partidaRegistral { get; set; }
        public string? nombreArchivoPartida { get; set; } // si sube archivo, puedes guardar el nombre
        public byte[]? archivoPartida { get; set; }       // opcional si deseas guardar binario
    }

}
