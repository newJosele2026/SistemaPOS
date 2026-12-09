using System;

namespace POSIxoraSoft.Model
{
    /// <summary>Entidad de la tabla ASIGNACION_TURNO.</summary>
    public class AsignacionTurno
    {
        public long IDASIGNACION_TURNO { get; set; }
        public int IDUSUARIO_USUARIO { get; set; }
        public int IDTURNO_TURNO { get; set; }
        public DateTime FECHA_INICIO { get; set; }
        public DateTime FECHA_FIN { get; set; }
        public string ESTADO { get; set; }
        public bool BACTIVO { get; set; }
        public DateTime DTFECHACREACION { get; set; }
    }
}
