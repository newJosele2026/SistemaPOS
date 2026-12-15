using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace POSIxoraSoft.Model
{
    /// <summary>Entidad de la tabla MOVIMIENTO.</summary>
    [Table("MOVIMIENTO")]
    public class Movimiento
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long IDMOVIMIENTO { get; set; }

        [ForeignKey("Ventas")]
        public virtual Ventas Ventas { get; set; }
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
