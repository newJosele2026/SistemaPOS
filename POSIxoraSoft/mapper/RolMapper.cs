using POSIxoraSoft.Model;
using POSIxoraSoft.DTO;

namespace POSIxoraSoft.mapper
{
    public static class RolMapper
    {
        public static RolDTO ToDTO(Rol rol)
        {
            if (rol == null) return null;

            return new RolDTO
            {
                IDROL = rol.IDROL,
                NOMBRE = rol.NOMBRE,
                DESCRIPCION = rol.DESCRIPCION,
                BACTIVO = rol.BACTIVO,
                DTFECHACREACION = rol.DTFECHACREACION
            };
        }
    }
}
