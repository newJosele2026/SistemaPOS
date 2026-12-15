using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace POSIxoraSoft.Model
{
    /// <summary>Entidad de la tabla TURNO.</summary>
    [Table("TURNO")]
    public class Turno
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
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
