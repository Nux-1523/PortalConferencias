using Microsoft.Data.SqlClient;
using PortalConferencias.Models;
using System.Data;

namespace PortalConferencias.Data
{
    public class ConferenciaDAO
    {
        private readonly string _cadenaConexion;

        public ConferenciaDAO(IConfiguration configuration)
        {
            _cadenaConexion = configuration.GetConnectionString("DefaultConnection")!;
        }

        // LISTAR
        public List<Conferencia> ListarConferencias()
        {
            List<Conferencia> lista = new List<Conferencia>();

            using (SqlConnection cn = new SqlConnection(_cadenaConexion))
            {
                SqlCommand cmd = new SqlCommand("sp_ListarConferencias", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cn.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new Conferencia()
                        {
                            ConferenciaId = Convert.ToInt32(dr["ConferenciaId"]),
                            Nombre = dr["Nombre"].ToString()!,
                            Fecha = Convert.ToDateTime(dr["Fecha"]),
                            Ubicacion = dr["Ubicacion"].ToString()!,
                            Descripcion = dr["Descripcion"].ToString()
                        });
                    }
                }
            }

            return lista;
        }

        // INSERTAR
        public bool Insertar(Conferencia conferencia)
        {
            bool respuesta;

            using (SqlConnection cn = new SqlConnection(_cadenaConexion))
            {
                SqlCommand cmd = new SqlCommand("sp_InsertarConferencia", cn);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Nombre", conferencia.Nombre);
                cmd.Parameters.AddWithValue("@Fecha", conferencia.Fecha);
                cmd.Parameters.AddWithValue("@Ubicacion", conferencia.Ubicacion);
                cmd.Parameters.AddWithValue("@Descripcion", conferencia.Descripcion ?? "");

                cn.Open();

                respuesta = cmd.ExecuteNonQuery() > 0;
            }

            return respuesta;
        }
        public Conferencia ObtenerPorId(int id)
        {
            Conferencia conferencia = new Conferencia();

            using (SqlConnection cn = new SqlConnection(_cadenaConexion))
            {
                SqlCommand cmd = new SqlCommand("sp_BuscarConferencia", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@ConferenciaId", id);

                cn.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        conferencia.ConferenciaId = Convert.ToInt32(dr["ConferenciaId"]);
                        conferencia.Nombre = dr["Nombre"].ToString()!;
                        conferencia.Fecha = Convert.ToDateTime(dr["Fecha"]);
                        conferencia.Ubicacion = dr["Ubicacion"].ToString()!;
                        conferencia.Descripcion = dr["Descripcion"].ToString();
                    }
                }
            }

            return conferencia;
        }
        public bool Actualizar(Conferencia conferencia)
        {
            bool respuesta;

            using (SqlConnection cn = new SqlConnection(_cadenaConexion))
            {
                SqlCommand cmd = new SqlCommand("sp_ActualizarConferencia", cn);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@ConferenciaId", conferencia.ConferenciaId);
                cmd.Parameters.AddWithValue("@Nombre", conferencia.Nombre);
                cmd.Parameters.AddWithValue("@Fecha", conferencia.Fecha);
                cmd.Parameters.AddWithValue("@Ubicacion", conferencia.Ubicacion);
                cmd.Parameters.AddWithValue("@Descripcion", conferencia.Descripcion ?? "");

                cn.Open();

                respuesta = cmd.ExecuteNonQuery() > 0;
            }

            return respuesta;
        }
        public bool Eliminar(int id)
        {
            bool respuesta;

            using (SqlConnection cn = new SqlConnection(_cadenaConexion))
            {
                SqlCommand cmd = new SqlCommand("sp_EliminarConferencia", cn);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@ConferenciaId", id);

                cn.Open();

                respuesta = cmd.ExecuteNonQuery() > 0;
            }

            return respuesta;
        }
    }
}