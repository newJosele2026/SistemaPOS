
using POSIxoraSoft.Interface;
using POSIxoraSoft.Model;
using System.Collections.Generic;
using System.Linq;

namespace POSIxoraSoft.Repositories
{
    public class RolRepository : IRolRepository
    {
        private readonly POSIxoraSoftContext _context;

        public RolRepository(POSIxoraSoftContext context)
        {
            _context = context;
        }

        public Rol ObtenerPorId(int idRol)
        {
            return _context.Roles.Find(idRol);
        }

        public List<Rol> ObtenerActivos()
        {
            return _context.Roles
                .Where(r => r.BACTIVO)
                .ToList();
        }

        // Guardar o actualizar un rol
        public void Guardar(Rol rol)
        {
            if (rol.IDROL == 0)
                _context.Roles.Add(rol);

            _context.SaveChanges();
        }
    }
}