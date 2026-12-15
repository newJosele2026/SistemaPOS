using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace POSIxoraSoft.Model
{
    /// <summary>Entidad de la tabla BITACORA_PRODUCTOS.</summary>
    [Table("BITACORA_PRODUCTOS")]
    public class BitacoraProductos
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long IDBITACORAPRODUCTOS { get; set; }
        [ForeignKey("Productos")]
        public virtual Productos Productos { get; set; }
        [ForeignKey("Ventas")]
        public virtual Ventas Ventas { get; set; }
        public double? FECHAVENTA { get; set; }
        public double? VALOR { get; set; }
        public double? TOTAL { get; set; }
        public string VERIFICACION { get; set; }
        public int IDUSUARIOVENDEDOR { get; set; }
        public string CONSECUTIVO { get; set; }
        public double? DESCUENTO { get; set; }
        public string FORMPAGO { get; set; }
        public double? IVA { get; set; }
        public double? TOTALADICIONAL { get; set; }
        public string TIPO { get; set; }
        public DateTime DTFECHACREACION { get; set; }
        public bool BACTIVO { get; set; }
    }
}
