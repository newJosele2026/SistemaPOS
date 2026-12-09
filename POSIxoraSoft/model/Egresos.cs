using System;

namespace POSIxoraSoft.Model
{
    /// <summary>Entidad de la tabla EGRESOS.</summary>
    public class Egresos
    {
        public int IDEGRESOSL { get; set; }
        public int IDUSUARIO_USUARIO { get; set; }
        public string MOTIVO { get; set; }
        public double? VALOR { get; set; }
        public bool BACTIVO { get; set; }
        public DateTime DTFECHACREACION { get; set; }
    }
}
