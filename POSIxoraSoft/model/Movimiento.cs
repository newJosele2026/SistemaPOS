using System;

namespace POSIxoraSoft.Model
{
    /// <summary>Entidad de la tabla MOVIMIENTO.</summary>
    public class Movimiento
    {
        public long IDMOVIMIENTO { get; set; }
        public long IDVENTAS_VENTAS { get; set; }
        public DateTime? FECHAINICIO { get; set; }
        public string HORAINICIO { get; set; }
        public string VERIFI { get; set; }
        public int IDUSUARIOVENDEDOR { get; set; }
        public string CONS { get; set; }
        public string FACSERADI { get; set; }
        public DateTime DTFECHACREACION { get; set; }
        public bool BACTIVO { get; set; }
    }
}
