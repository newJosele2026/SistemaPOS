using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace POSIxoraSoft.Model
{
    /// <summary>Entidad de la tabla CONTRATO_DETALLE.</summary>
    [Table("CONTRATO_DETALLE")]
    public class ContratoDetalle
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IDCONTRATO_DETALLE { get; set; }
        public DateTime? FECHAINICIO { get; set; }
        public DateTime? FECHAFIN { get; set; }
        public DateTime? FECHAPAGO { get; set; }
        public double? VALOR { get; set; }
        public int? CONSEC { get; set; }
        [ForeignKey("Contrato")]
        public virtual Contrato Contrato { get; set; }
        public int IDUSUARIOVENDEDOR { get; set; }
        public double? TOTAL { get; set; }
        public double? IVA { get; set; }
        public double? SUBTOTAL { get; set; }
        public double? DESCUEN { get; set; }
        public string NUMFAC { get; set; }
        public bool BACTIVO { get; set; }
        public DateTime DTFECHACREACION { get; set; }
    }
}
