using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace POSIxoraSoft.Model
{
    /// <summary>Entidad de la tabla LOGAUDI_USUARIO.</summary>
    [Table("LOGAUDI_USUARIO")]
    public class LogaudiUsuario
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long IDLOGAUDI_USUARIO { get; set; }
        public DateTime DTFECHACREACION { get; set; }
        public string OPERACION { get; set; }
        public bool BACTIVO { get; set; }
        public string DETALLES { get; set; }
        [ForeignKey("Usuario")]
        public virtual Usuario Usuario { get; set; }
    }
}
