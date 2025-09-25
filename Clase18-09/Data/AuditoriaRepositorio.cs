using System.Data;
using Clase18_09.Models;
using Microsoft.Data.SqlClient;

namespace Clase18_09.Data
{
    public class AuditoriaRepositorio
    {
        private readonly String _connectionString;

        public AuditoriaRepositorio(IConfiguration configuration )
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");

        }

        public IEnumerable<AuditoriaCliente> GetAuditoriaClientes()
        {
            var auditoriaCliente = new List<AuditoriaCliente>();

            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_GetAuditoriaCliente", con);
                cmd.CommandType = CommandType.StoredProcedure;

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    auditoriaCliente.Add(new AuditoriaCliente
                    {
                        Id = Convert.ToInt32(dr["Id"]),
                        accion = dr["accion"].ToString(),
                        nombre = dr["nombre"].ToString(),
                        cliente_id = Convert.ToInt32(dr["cliente_id"]),
                        fecha= dr["fecha"] != DBNull.Value ? Convert.ToDateTime(dr["fecha"]).ToString("yyyy-MM-dd") : "",
                        usuario = dr["usuario"].ToString()
                    });

                }
            }
            return auditoriaCliente;
        }

        public IEnumerable<LogCorreo> GetLogCorreos()
        {
            var logCorreo = new List<LogCorreo>();

            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_GetLogCorreo", con);
                cmd.CommandType = CommandType.StoredProcedure;

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    logCorreo.Add(new LogCorreo
                    {
                        Id = Convert.ToInt32(dr["Id"]),
                        cliente_id = Convert.ToInt32(dr["cliente_id"]),
                        correo_anterior = dr["correo_anterior"].ToString(),
                        correo_nuevo = dr["correo_nuevo"].ToString(),
                        fecha = dr["fecha"] != DBNull.Value ? Convert.ToDateTime(dr["fecha"]).ToString("yyyy-MM-dd") : "",
                    });

                }
            }
            return logCorreo;
        }

    }
}
