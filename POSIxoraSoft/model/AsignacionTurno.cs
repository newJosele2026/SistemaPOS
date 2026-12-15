using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace POSIxoraSoft.Model
{
    /// <summary>Entidad de la tabla ASIGNACION_TURNO.</summary>
    [Table("ASIGNACION_TURNO")]
    public class AsignacionTurno
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long IDASIGNACION_TURNO { get; set; }
        [ForeignKey("Usuario")]
        public virtual Usuario Usuario { get; set; }
        [ForeignKey("Turno")]
        public virtual Turno Turno { get; set; }
        public DateTime FECHA_INICIO { get; set; }
        public DateTime FECHA_FIN { get; set; }
        public string ESTADO { get; set; }
        public bool BACTIVO { get; set; }
        public DateTime DTFECHACREACION { get; set; }
    }
}
