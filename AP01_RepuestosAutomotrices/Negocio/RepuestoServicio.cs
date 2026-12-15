
using AP01_RepuestosAutomotrices.Datos;
using AP01_RepuestosAutomotrices.Models;
using System.Text.RegularExpressions;

namespace AP01_RepuestosAutomotrices.Negocio
{
    public class RepuestoServicio
    {
        private readonly RepuestoRepositorio _repositorio;
        private readonly CategoriaRepositorio _categoriaRepositorio;

        public RepuestoServicio(
            RepuestoRepositorio repositorio,
            CategoriaRepositorio categoriaRepositorio)
        {
            _repositorio = repositorio;
            _categoriaRepositorio = categoriaRepositorio;
        }

        // VALIDAR ENTRADA PARA EVITAR XSS
        private string SanitizeInput(string? input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return string.Empty;

            // Remover caracteres peligrosos
            string sanitized = Regex.Replace(input.Trim(), @"[<>""']", "");
            return sanitized;
        }

        // LISTAR Y BUSCAR
        public List<Repuesto> Listar(string busqueda = "")
        {
            string busquedaSegura = SanitizeInput(busqueda);
            return _repositorio.Listar(busquedaSegura);
        }

        // CONSULTAR POR ID
        public Repuesto? ObtenerPorId(int id)
        {
            if (id <= 0)
                return null;

            return _repositorio.ObtenerPorId(id);
        }

        // VALIDAR DATOS
        private string Validar(Repuesto repuesto, int idExcluir = 0)
        {
            if (string.IsNullOrWhiteSpace(repuesto.Codigo))
                return "El código es obligatorio.";

            if (repuesto.Codigo.Trim().Length > 20)
                return "El código no puede superar 20 caracteres.";

            if (string.IsNullOrWhiteSpace(repuesto.Nombre))
                return "El nombre es obligatorio.";

            if (repuesto.Nombre.Trim().Length > 100)
                return "El nombre no puede superar 100 caracteres.";

            if (string.IsNullOrWhiteSpace(repuesto.Marca))
                return "La marca es obligatoria.";

            if (repuesto.Marca.Trim().Length > 80)
                return "La marca no puede superar 80 caracteres.";

            if (repuesto.Precio <= 0)
                return "El precio debe ser mayor que cero.";

            if (repuesto.Precio > 99999999.99m)
                return "El precio supera el máximo permitido.";

            if (decimal.Round(repuesto.Precio, 2) != repuesto.Precio)
                return "El precio admite máximo dos decimales.";

            if (repuesto.Stock < 0)
                return "El stock no puede ser negativo.";

            if (repuesto.IdCategoria <= 0)
                return "Debe seleccionar una categoría.";

            var categorias = _categoriaRepositorio.Listar();

            if (!categorias.Any(c => c.Id == repuesto.IdCategoria))
                return "La categoría seleccionada no existe.";

            if (_repositorio.ExisteCodigo(
                repuesto.Codigo.Trim(), idExcluir))
                return "Ya existe un repuesto con ese código.";

            if (!string.IsNullOrWhiteSpace(repuesto.Descripcion)
                && repuesto.Descripcion.Length > 250)
                return "La descripción no puede superar 250 caracteres.";

            return string.Empty;
        }

        // REGISTRAR
        public bool Crear(Repuesto repuesto, out string mensaje)
        {
            mensaje = Validar(repuesto);

            if (!string.IsNullOrEmpty(mensaje))
                return false;

            // Sanitizar entradas de texto
            repuesto.Codigo = SanitizeInput(repuesto.Codigo);
            repuesto.Nombre = SanitizeInput(repuesto.Nombre);
            repuesto.Marca = SanitizeInput(repuesto.Marca);
            if (!string.IsNullOrWhiteSpace(repuesto.Descripcion))
                repuesto.Descripcion = SanitizeInput(repuesto.Descripcion);

            _repositorio.Crear(repuesto);

            mensaje = "Repuesto registrado correctamente.";
            return true;
        }

        // ACTUALIZAR
        public bool Actualizar(Repuesto repuesto, out string mensaje)
        {
            mensaje = string.Empty;

            if (repuesto.Id <= 0)
            {
                mensaje = "Identificador de repuesto inválido.";
                return false;
            }

            if (_repositorio.ObtenerPorId(repuesto.Id) == null)
            {
                mensaje = "El repuesto que desea actualizar no existe.";
                return false;
            }

            mensaje = Validar(repuesto, repuesto.Id);

            if (!string.IsNullOrEmpty(mensaje))
                return false;

            // Sanitizar entradas de texto
            repuesto.Codigo = SanitizeInput(repuesto.Codigo);
            repuesto.Nombre = SanitizeInput(repuesto.Nombre);
            repuesto.Marca = SanitizeInput(repuesto.Marca);
            if (!string.IsNullOrWhiteSpace(repuesto.Descripcion))
                repuesto.Descripcion = SanitizeInput(repuesto.Descripcion);

            _repositorio.Actualizar(repuesto);

            mensaje = "Repuesto actualizado correctamente.";
            return true;
        }

        // ELIMINAR
        public bool Eliminar(int id, out string mensaje)
        {
            mensaje = string.Empty;

            if (id <= 0)
            {
                mensaje = "Identificador inválido.";
                return false;
            }

            if (_repositorio.ObtenerPorId(id) == null)
            {
                mensaje = "El repuesto no existe.";
                return false;
            }

            _repositorio.Eliminar(id);

            mensaje = "Repuesto eliminado correctamente.";
            return true;
        }
    }
}
