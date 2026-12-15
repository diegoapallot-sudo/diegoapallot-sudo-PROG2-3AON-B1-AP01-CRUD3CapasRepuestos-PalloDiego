
using Microsoft.Data.SqlClient;
using AP01_RepuestosAutomotrices.Models;

namespace AP01_RepuestosAutomotrices.Datos
{
    public class CategoriaRepositorio
    {
        private readonly string _conexion;

        public CategoriaRepositorio(IConfiguration configuration)
        {
            _conexion = configuration.GetConnectionString("ConexionSQL")!;
        }

        public List<Categoria> Listar()
        {
            var categorias = new List<Categoria>();

            using (SqlConnection conexion = new SqlConnection(_conexion))
            {
                string consulta = @"SELECT Id, Nombre, Descripcion
                                    FROM Categorias
                                    ORDER BY Nombre";

                using (SqlCommand comando = new SqlCommand(consulta, conexion))
                {
                    conexion.Open();

                    using (SqlDataReader reader = comando.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            categorias.Add(new Categoria
                            {
                                Id = reader.GetInt32(0),
                                Nombre = reader.GetString(1),
                                Descripcion = reader.IsDBNull(2)
                                    ? null : reader.GetString(2)
                            });
                        }
                    }
                }
            }

            return categorias;
        }
    }
}
