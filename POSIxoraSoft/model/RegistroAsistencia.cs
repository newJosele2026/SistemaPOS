using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace POSIxoraSoft.Model
{
    /// <summary>Entidad de la tabla REGISTRO_ASISTENCIA.</summary>
    [Table("REGISTRO_ASISTENCIA")]
    public class RegistroAsistencia
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long IDREGISTRO_ASISTENCIA_TURNO { get; set; }
        [ForeignKey("AsignacionTurno")]
        public virtual AsignacionTurno AsignacionTurno { get; set; }
        public int IDTURNO_TURNO { get; set; }
        public DateTime FECHA { get; set; }
        public TimeSpan? HORA_ENTRADA { get; set; }
        public TimeSpan? HORA_SALIDA { get; set; }
        public decimal? HORA_TRABAJADAS { get; set; }
        public string ESTADO_ASISTENCIA { get; set; }
        public bool BACTIVO { get; set; }
        public DateTime DTFECHACREACION { get; set; }
    }
}
