
using AP01_RepuestosAutomotrices.Datos;
using AP01_RepuestosAutomotrices.Models;

namespace AP01_RepuestosAutomotrices.Negocio
{
    public class CategoriaServicio
    {
        private readonly CategoriaRepositorio _repositorio;

        public CategoriaServicio(CategoriaRepositorio repositorio)
        {
            _repositorio = repositorio;
        }

        // Obtener todas las categorías
        public List<Categoria> Listar()
        {
            return _repositorio.Listar();
        }
    }
}
