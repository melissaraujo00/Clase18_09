using Clase18_09.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Clase18_09.Data
{
    public class AppRepositorio
    {
        private readonly String _connectionString;
        

        public AppRepositorio(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public IEnumerable<Cliente> GetClientes()
        {
            var clientes  = new List<Cliente>();

            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_GetClientes", con);
                cmd.CommandType = CommandType.StoredProcedure;

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    clientes.Add(new Cliente
                    {
                        Id = Convert.ToInt32(dr["Id"]),
                        nombre = dr["nombre"].ToString(),
                        dui = dr["dui"].ToString(),
                        correo = dr["correo"].ToString(),
                        telefono = dr["telefono"].ToString(),
                        direccion = dr["direccion"].ToString(),
                        fecha_venta = dr["fecha_venta"] != DBNull.Value ? Convert.ToDateTime(dr["fecha_venta"]).ToString("yyyy-MM-dd") : ""
                    }); 

                }
            }
            return clientes;
        }
        public Cliente GetClienteById(int id)
        {
            Cliente cliente = null;
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_GetClienteById", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Id", id);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    cliente = new Cliente
                    {
                        Id = Convert.ToInt32(dr["Id"]),
                        nombre = dr["nombre"].ToString(),
                        dui = dr["dui"].ToString(),
                        correo = dr["correo"].ToString(),
                        telefono = dr["telefono"].ToString(),
                        direccion = dr["direccion"].ToString(),
                        fecha_venta = dr["fecha_venta"] != DBNull.Value ? Convert.ToDateTime(dr["fecha_venta"]).ToString("yyyy-MM-dd") : ""
                    };
                }
            }
            return cliente;
        }

        public void InsertCliente(Cliente cliente)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_InsertCliente", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@nombre", cliente.nombre);
                cmd.Parameters.AddWithValue("@dui", cliente.dui);
                cmd.Parameters.AddWithValue("@correo", cliente.correo);
                cmd.Parameters.AddWithValue("@telefono", cliente.telefono);
                cmd.Parameters.AddWithValue("@direccion", cliente.direccion);
                cmd.Parameters.AddWithValue("@fecha_venta", string.IsNullOrEmpty(cliente.fecha_venta) ? (object)DBNull.Value : DateTime.Parse(cliente.fecha_venta));
            
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdateCliente(Cliente cliente)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_UpdateCliente", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Id", cliente.Id);
                cmd.Parameters.AddWithValue("@nombre", cliente.nombre);
                cmd.Parameters.AddWithValue("@dui", cliente.dui);
                cmd.Parameters.AddWithValue("@correo", cliente.correo);
                cmd.Parameters.AddWithValue("@telefono", cliente.telefono);
                cmd.Parameters.AddWithValue("@direccion", cliente.direccion);
                cmd.Parameters.AddWithValue("@fecha_venta", string.IsNullOrEmpty(cliente.fecha_venta) ? (object)DBNull.Value : DateTime.Parse(cliente.fecha_venta));

                con.Open();
                cmd.ExecuteNonQuery();

            }
        }

        public bool DeleteCliente(int id, out string mensajeError)
        {
           mensajeError = string.Empty;
            try
            {
                using (SqlConnection con = new SqlConnection(_connectionString))
                {
                    SqlCommand cmd = new SqlCommand("sp_DeleteCliente", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Id", id);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                return true;
            }
            catch(SqlException ex)
            {
                mensajeError = ex.Message;
                return false;
            }
        }
        
    }
}
