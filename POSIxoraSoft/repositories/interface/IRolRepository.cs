using System.Collections.Generic;

namespace POSIxoraSoft.Interface
{
        public interface IRolRepository
    {
        List<Rol> ObtenerTodos();
        Rol ObtenerPorId(int id);
        void Insertar(Rol rol);
        void Actualizar(Rol rol);
        void Eliminar(int id);
    }
}