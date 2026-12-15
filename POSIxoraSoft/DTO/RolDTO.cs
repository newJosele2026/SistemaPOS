using System;

namespace POSIxoraSoft.DTO
{
    public class RolDTO
    {
        public int IDROL { get; set; }

        public string NOMBRE { get; set; }

        public string DESCRIPCION { get; set; }
        public bool BACTIVO { get; set; }
        public DateTime DTFECHACREACION { get; set; }
    }
}
