using Microsoft.Data.SqlClient;
using PortalConferencias.Models;
using System.Data;

namespace PortalConferencias.Data
{
    public class RegistroDAO
    {
        private readonly string _cadenaConexion;

        public RegistroDAO(IConfiguration configuration)
        {
            _cadenaConexion = configuration.GetConnectionString("DefaultConnection")!;
        }

        // LISTAR
        public List<Registro> ListarRegistros()
        {
            List<Registro> lista = new List<Registro>();

            using (SqlConnection cn = new SqlConnection(_cadenaConexion))
            {
                SqlCommand cmd = new SqlCommand("sp_ListarRegistros", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cn.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new Registro()
                        {
                            RegistroId = Convert.ToInt32(dr["RegistroId"]),
                            NombreConferencia = dr["Conferencia"].ToString(),
                            NombreAsistente = dr["Asistente"].ToString(),
                            FechaRegistro = Convert.ToDateTime(dr["FechaRegistro"])
                        });
                    }
                }
            }

            return lista;
        }

        // INSERTAR
        public bool Insertar(Registro registro)
        {
            bool respuesta;

            using (SqlConnection cn = new SqlConnection(_cadenaConexion))
            {
                SqlCommand cmd = new SqlCommand("sp_InsertarRegistro", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@ConferenciaId", registro.ConferenciaId);
                cmd.Parameters.AddWithValue("@AsistenteId", registro.AsistenteId);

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
                SqlCommand cmd = new SqlCommand("sp_EliminarRegistro", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@RegistroId", id);

                cn.Open();

                respuesta = cmd.ExecuteNonQuery() > 0;
            }

            return respuesta;
        }

        // BUSCAR
        public Registro ObtenerPorId(int id)
        {
            Registro registro = new Registro();

            using (SqlConnection cn = new SqlConnection(_cadenaConexion))
            {
                SqlCommand cmd = new SqlCommand("sp_BuscarRegistro", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@RegistroId", id);

                cn.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        registro.RegistroId = Convert.ToInt32(dr["RegistroId"]);
                        registro.ConferenciaId = Convert.ToInt32(dr["ConferenciaId"]);
                        registro.AsistenteId = Convert.ToInt32(dr["AsistenteId"]);
                        registro.FechaRegistro = Convert.ToDateTime(dr["FechaRegistro"]);
                    }
                }
            }

            return registro;
        }
    }
}