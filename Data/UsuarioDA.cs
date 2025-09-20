using Dapper;
using Entity;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;

namespace Data
{
    public class UsuarioDA
    {
        private readonly string cnBD = "";
        private string sqlQuery = "";
        public UsuarioDA(string cnBD)
        {
            this.cnBD = cnBD;
        }

        public List<Entity.UsuarioBE> listarUsuario(int idUsuario)
        {
            sqlQuery = "listarUsuario";

            var p = new DynamicParameters();
            p.Add("idUsuario", idUsuario);

            using (SqlConnection sqlCn = new SqlConnection(this.cnBD))
            {
                var lista = sqlCn.Query<Entity.UsuarioBE>(sqlQuery, p, commandType: CommandType.StoredProcedure).ToList();
                return lista;
            }
        }
        public async Task<List<UsuarioBE>> validarLogin(string user)
        {
            const string sqlQuery = "validarUsuario";

            using (var sqlCn = new SqlConnection(this.cnBD))
            {
                var p = new DynamicParameters();
                p.Add("user", user);

                var result = await sqlCn.QueryAsync<UsuarioBE>(
                    sqlQuery,
                    p,
                    commandType: CommandType.StoredProcedure
                );

                return result.ToList();
            }
        }
        public async Task<List<RegistroUsuarioBE>> crearUsuario(RegistroUsuarioBE usuario)
        {
            const string sqlQuery = "usp_registrarUsuario"; // o el nombre de tu SP real

            using (var sqlCn = new SqlConnection(this.cnBD))
            {
                var p = new DynamicParameters();

                p.Add("esEmpresa", usuario.esEmpresa);
                p.Add("razonSocial", usuario.razonSocial);
                p.Add("rucEmpresa", usuario.ruc);
                p.Add("partidaRegistral", usuario.partidaRegistral);
                p.Add("nombres", usuario.nombres);
                p.Add("apellidoPaterno", usuario.apellidoPaterno);
                p.Add("apellidoMaterno", usuario.apellidoMaterno);
                p.Add("numeroDocumento", usuario.numeroDocumento);
                p.Add("fechaNacimiento", usuario.fechaNacimiento);
                p.Add("correo", usuario.correo);
                p.Add("celular", usuario.celular);

                p.Add("user", usuario.user);
                p.Add("password", usuario.password);
                p.Add("usuario", usuario.nombreUsuario);

                var result = await sqlCn.QueryAsync<RegistroUsuarioBE>(
                    sqlQuery,
                    p,
                    commandType: CommandType.StoredProcedure
                );

                return result.ToList();
            }
        }


        public async Task<List<ModuloBE>> listarUsuarioModulo(int idUsuario)
        {
            const string sqlQuery = "listarUsuarioModulo";

            using (var sqlCn = new SqlConnection(this.cnBD))
            {
                var p = new DynamicParameters();
                p.Add("idUsuario", idUsuario);

                var result = await sqlCn.QueryAsync<ModuloBE>(
                    sqlQuery,
                    p,
                    commandType: CommandType.StoredProcedure
                );

                return result.ToList();
            }
        }
    }
}
