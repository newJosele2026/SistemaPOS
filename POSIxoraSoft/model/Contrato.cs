using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace POSIxoraSoft.Model
{
    /// <summary>Entidad de la tabla CONTRATO.</summary>
    [Table("CONTRATO")]
    public class Contrato
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IDCONTRATO { get; set; }
        [ForeignKey("Vehiculo")]
        public virtual Vehiculo Vehiculo { get; set; }
        public double? VALOR { get; set; }
        public string OBSERVACION { get; set; }
        public DateTime? FECHAINICIO { get; set; }
        public DateTime? FECHAFIN { get; set; }
        public int? REPET { get; set; }
        public string NUMCONTRATO { get; set; }
        public bool BACTIVO { get; set; }
        public DateTime DTFECHACREACION { get; set; }
    }
}
