using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace POSIxoraSoft.Model
{
    /// <summary>Entidad de la tabla VENTAS.</summary>
    [Table("VENTAS")]
    public class Ventas
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long IDVENTAS { get; set; }
        public string NROCOMPRA { get; set; }
        [ForeignKey("Cliente")]
        public virtual Cliente Cliente { get; set; }
        public DateTime FECHAVENTA { get; set; }
        public double? VALORACIONC { get; set; }
        public string CERRADO { get; set; }
        public double? DESCUENTOAC { get; set; }
        public string CUENTAC { get; set; }
        public string CUENTAD { get; set; }
        public double? VALORSUBAC { get; set; }
        public double? VALORIVAAC { get; set; }
        public double? VALORADICIONAL { get; set; }
        public DateTime DTFECHACREACION { get; set; }
        public bool BACTIVO { get; set; }
    }
}
