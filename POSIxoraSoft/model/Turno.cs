using System;

namespace POSIxoraSoft.Model
{
    /// <summary>Entidad de la tabla TURNO.</summary>
    public class Turno
    {
        public int IDTURNO { get; set; }
        public string CODIGO_TURNO { get; set; }
        public string NOMBRE_TURNO { get; set; }
        public TimeSpan? HORA_INICIO { get; set; }
        public TimeSpan? HORA_FIN { get; set; }
        public decimal? HORAS_TOTALES { get; set; }
        public int? MARGEN_ERROR_MIN { get; set; }
        public bool? APLICA_FESTIVOS { get; set; }
        public bool BACTIVO { get; set; }
        public DateTime DTFECHACREACION { get; set; }
    }
}
