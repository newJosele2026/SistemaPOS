using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace POSIxoraSoft.Model
{
    /// <summary>Entidad de la tabla STOCK.</summary>
    [Table("STOCK")]
    public class Stock
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long IDSTOCK { get; set; }
        [ForeignKey("Productos")]
        public virtual Productos Productos { get; set; }
        public string CODIGOSTOCK { get; set; }
        public string CODIGOBARRA { get; set; }
        public string DESCRIPCIONNOVEDAD { get; set; }
        public double? PRECIOVENTA { get; set; }
        public double? PRECIOCOMPRA { get; set; }
        public DateTime? DTFECHAFABRICACION { get; set; }
        public DateTime? DTFECHAVENCIMIENTO { get; set; }
        public string ENEXISTENCIA { get; set; }
        public DateTime DTFECHACREACION { get; set; }
        public bool BACTIVO { get; set; }
    }
}
