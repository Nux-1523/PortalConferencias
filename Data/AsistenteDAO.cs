using Microsoft.Data.SqlClient;
using PortalConferencias.Models;
using System.Data;

namespace PortalConferencias.Data
{
    public class AsistenteDAO
    {
        private readonly string _cadenaConexion;

        public AsistenteDAO(IConfiguration configuration)
        {
            _cadenaConexion = configuration.GetConnectionString("DefaultConnection")!;
        }

        // LISTAR
        public List<Asistente> ListarAsistentes()
        {
            List<Asistente> lista = new List<Asistente>();

            using (SqlConnection cn = new SqlConnection(_cadenaConexion))
            {
                SqlCommand cmd = new SqlCommand("sp_ListarAsistentes", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cn.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new Asistente()
                        {
                            AsistenteId = Convert.ToInt32(dr["AsistenteId"]),
                            Nombre = dr["Nombre"].ToString()!,
                            Apellido = dr["Apellido"].ToString()!,
                            Email = dr["Email"].ToString()!,
                            Telefono = dr["Telefono"].ToString()
                        });
                    }
                }
            }

            return lista;
        }

        // BUSCAR
        public Asistente ObtenerPorId(int id)
        {
            Asistente asistente = new Asistente();

            using (SqlConnection cn = new SqlConnection(_cadenaConexion))
            {
                SqlCommand cmd = new SqlCommand("sp_BuscarAsistente", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@AsistenteId", id);

                cn.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        asistente.AsistenteId = Convert.ToInt32(dr["AsistenteId"]);
                        asistente.Nombre = dr["Nombre"].ToString()!;
                        asistente.Apellido = dr["Apellido"].ToString()!;
                        asistente.Email = dr["Email"].ToString()!;
                        asistente.Telefono = dr["Telefono"].ToString();
                    }
                }
            }

            return asistente;
        }

        // INSERTAR
        public bool Insertar(Asistente asistente)
        {
            bool respuesta;

            using (SqlConnection cn = new SqlConnection(_cadenaConexion))
            {
                SqlCommand cmd = new SqlCommand("sp_InsertarAsistente", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Nombre", asistente.Nombre);
                cmd.Parameters.AddWithValue("@Apellido", asistente.Apellido);
                cmd.Parameters.AddWithValue("@Email", asistente.Email);
                cmd.Parameters.AddWithValue("@Telefono", asistente.Telefono ?? "");

                cn.Open();

                respuesta = cmd.ExecuteNonQuery() > 0;
            }

            return respuesta;
        }

        // ACTUALIZAR
        public bool Actualizar(Asistente asistente)
        {
            bool respuesta;

            using (SqlConnection cn = new SqlConnection(_cadenaConexion))
            {
                SqlCommand cmd = new SqlCommand("sp_ActualizarAsistente", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@AsistenteId", asistente.AsistenteId);
                cmd.Parameters.AddWithValue("@Nombre", asistente.Nombre);
                cmd.Parameters.AddWithValue("@Apellido", asistente.Apellido);
                cmd.Parameters.AddWithValue("@Email", asistente.Email);
                cmd.Parameters.AddWithValue("@Telefono", asistente.Telefono ?? "");

                cn.Open();

                respuesta = cmd.ExecuteNonQuery() > 0;
            }

            return respuesta;
        }

        // ELIMINAR
        public bool Eliminar(int id)
        {
            bool respuesta;

            using (SqlConnection cn = new SqlConnection(_cadenaConexion))
            {
                SqlCommand cmd = new SqlCommand("sp_EliminarAsistente", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@AsistenteId", id);

                cn.Open();

                respuesta = cmd.ExecuteNonQuery() > 0;
            }

            return respuesta;
        }
    }
}