
using Microsoft.Data.SqlClient;
using AP01_RepuestosAutomotrices.Models;

namespace AP01_RepuestosAutomotrices.Datos
{
    public class RepuestoRepositorio
    {
        private readonly string _conexion;

        public RepuestoRepositorio(IConfiguration configuration)
        {
            _conexion = configuration.GetConnectionString("ConexionSQL")!;
        }

        // LISTAR Y BUSCAR REPUESTOS
        public List<Repuesto> Listar(string busqueda = "")
        {
            var repuestos = new List<Repuesto>();

            using (SqlConnection conexion = new SqlConnection(_conexion))
            {
                string consulta = @"
                    SELECT r.Id, r.Codigo, r.Nombre, r.IdCategoria,
                           c.Nombre AS NombreCategoria, r.Marca,
                           r.Precio, r.Stock, r.Estado, r.Descripcion
                    FROM Repuestos r
                    INNER JOIN Categorias c ON r.IdCategoria = c.Id
                    WHERE r.Nombre LIKE @Busqueda
                       OR r.Codigo LIKE @Busqueda
                    ORDER BY r.Id DESC";

                using (SqlCommand comando = new SqlCommand(consulta, conexion))
                {
                    // Usar parámetro para la búsqueda con caracteres comodín seguros
                    string busquedaSegura = string.IsNullOrWhiteSpace(busqueda) ? "" : busqueda.Trim();
                    comando.Parameters.Add("@Busqueda", System.Data.SqlDbType.NVarChar, 100).Value = "%" + busquedaSegura + "%";

                    conexion.Open();

                    using (SqlDataReader reader = comando.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            repuestos.Add(new Repuesto
                            {
                                Id = reader.GetInt32(0),
                                Codigo = reader.GetString(1),
                                Nombre = reader.GetString(2),
                                IdCategoria = reader.GetInt32(3),
                                NombreCategoria = reader.GetString(4),
                                Marca = reader.GetString(5),
                                Precio = reader.GetDecimal(6),
                                Stock = reader.GetInt32(7),
                                Estado = reader.GetBoolean(8),
                                Descripcion = reader.IsDBNull(9)
                                    ? null : reader.GetString(9)
                            });
                        }
                    }
                }
            }

            return repuestos;
        }

        // CONSULTAR POR ID
        public Repuesto? ObtenerPorId(int id)
        {
            Repuesto? repuesto = null;

            using (SqlConnection conexion = new SqlConnection(_conexion))
            {
                string consulta = @"
                    SELECT Id, Codigo, Nombre, IdCategoria,
                           Marca, Precio, Stock, Estado, Descripcion
                    FROM Repuestos
                    WHERE Id = @Id";

                using (SqlCommand comando = new SqlCommand(consulta, conexion))
                {
                    comando.Parameters.AddWithValue("@Id", id);

                    conexion.Open();

                    using (SqlDataReader reader = comando.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            repuesto = new Repuesto
                            {
                                Id = reader.GetInt32(0),
                                Codigo = reader.GetString(1),
                                Nombre = reader.GetString(2),
                                IdCategoria = reader.GetInt32(3),
                                Marca = reader.GetString(4),
                                Precio = reader.GetDecimal(5),
                                Stock = reader.GetInt32(6),
                                Estado = reader.GetBoolean(7),
                                Descripcion = reader.IsDBNull(8)
                                    ? null : reader.GetString(8)
                            };
                        }
                    }
                }
            }

            return repuesto;
        }

        // VERIFICAR CODIGO REPETIDO
        public bool ExisteCodigo(string codigo, int idExcluir = 0)
        {
            using (SqlConnection conexion = new SqlConnection(_conexion))
            {
                string consulta = @"
                    SELECT COUNT(*)
                    FROM Repuestos
                    WHERE Codigo = @Codigo AND Id <> @Id";

                using (SqlCommand comando = new SqlCommand(consulta, conexion))
                {
                    comando.Parameters.AddWithValue("@Codigo", codigo);
                    comando.Parameters.AddWithValue("@Id", idExcluir);

                    conexion.Open();

                    return (int)comando.ExecuteScalar()! > 0;
                }
            }
        }

        // REGISTRAR REPUESTO
        public void Crear(Repuesto repuesto)
        {
            using (SqlConnection conexion = new SqlConnection(_conexion))
            {
                string consulta = @"
                    INSERT INTO Repuestos
                    (Codigo, Nombre, IdCategoria, Marca, Precio,
                     Stock, Estado, Descripcion)
                    VALUES
                    (@Codigo, @Nombre, @IdCategoria, @Marca, @Precio,
                     @Stock, @Estado, @Descripcion)";

                using (SqlCommand comando = new SqlCommand(consulta, conexion))
                {
                    AgregarParametros(comando, repuesto);

                    conexion.Open();
                    comando.ExecuteNonQuery();
                }
            }
        }

        // ACTUALIZAR REPUESTO
        public void Actualizar(Repuesto repuesto)
        {
            using (SqlConnection conexion = new SqlConnection(_conexion))
            {
                string consulta = @"
                    UPDATE Repuestos SET
                        Codigo = @Codigo,
                        Nombre = @Nombre,
                        IdCategoria = @IdCategoria,
                        Marca = @Marca,
                        Precio = @Precio,
                        Stock = @Stock,
                        Estado = @Estado,
                        Descripcion = @Descripcion
                    WHERE Id = @Id";

                using (SqlCommand comando = new SqlCommand(consulta, conexion))
                {
                    AgregarParametros(comando, repuesto);
                    comando.Parameters.AddWithValue("@Id", repuesto.Id);

                    conexion.Open();
                    comando.ExecuteNonQuery();
                }
            }
        }

        // ELIMINAR REPUESTO
        public void Eliminar(int id)
        {
            using (SqlConnection conexion = new SqlConnection(_conexion))
            {
                string consulta = "DELETE FROM Repuestos WHERE Id = @Id";

                using (SqlCommand comando = new SqlCommand(consulta, conexion))
                {
                    comando.Parameters.AddWithValue("@Id", id);

                    conexion.Open();
                    comando.ExecuteNonQuery();
                }
            }
        }

        // PARAMETROS COMPARTIDOS
        private void AgregarParametros(
            SqlCommand comando, Repuesto repuesto)
        {
            comando.Parameters.AddWithValue("@Codigo", repuesto.Codigo);
            comando.Parameters.AddWithValue("@Nombre", repuesto.Nombre);
            comando.Parameters.AddWithValue("@IdCategoria", repuesto.IdCategoria);
            comando.Parameters.AddWithValue("@Marca", repuesto.Marca);

            comando.Parameters.Add("@Precio", System.Data.SqlDbType.Decimal).Value =
                repuesto.Precio;

            comando.Parameters["@Precio"].Precision = 10;
            comando.Parameters["@Precio"].Scale = 2;

            comando.Parameters.AddWithValue("@Stock", repuesto.Stock);
            comando.Parameters.AddWithValue("@Estado", repuesto.Estado);

            comando.Parameters.AddWithValue(
                "@Descripcion",
                (object?)repuesto.Descripcion ?? DBNull.Value);
        }
    }
}
