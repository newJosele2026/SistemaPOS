using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace POSIxoraSoft.Model
{
    /// <summary>Entidad de la tabla EGRESOS.</summary>
    [Table("EGRESOS")]
    public class Egresos
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]   
        public int IDEGRESOSL { get; set; }
        public string MOTIVO { get; set; }
        public double? VALOR { get; set; }
        public bool BACTIVO { get; set; }
        public DateTime DTFECHACREACION { get; set; }
        [ForeignKey("Usuario")]
        public virtual Usuario Usuario { get; set; }
    }
}
