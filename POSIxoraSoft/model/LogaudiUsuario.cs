using System;

namespace POSIxoraSoft.Model
{
    /// <summary>Entidad de la tabla LOGAUDI_USUARIO.</summary>
    public class LogaudiUsuario
    {
        public long IDLOGAUDI_USUARIO { get; set; }
        public DateTime DTFECHACREACION { get; set; }
        public string OPERACION { get; set; }
        public bool BACTIVO { get; set; }
        public string DETALLES { get; set; }
        public int IDUSUARIO_USUARIO { get; set; }
    }
}
