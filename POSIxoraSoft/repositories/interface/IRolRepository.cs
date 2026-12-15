using POSIxoraSoft.Model;
using System.Collections.Generic;

namespace POSIxoraSoft.Interface
{
        public interface IRolRepository
    {
        Rol obtenerPorId(int id);
        List<Rol> obtenerActivos();
        int guardar(Rol rol);
        void actualizar(Rol rol);
        void eliminacionLogica(int id);
        
    }
}