using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace POSIxoraSoft.Model
{
    /// <summary>Entidad de la tabla PRODUCTOS.</summary>
    [Table("PRODUCTOS")]
    public class Productos
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IDPRODUCTO { get; set; }
        [ForeignKey("MarcaProducto")]
        public virtual MarcaProducto MarcaProducto { get; set; }
        public string NOMBRE { get; set; }
        public string IMAGEN { get; set; }
        public string DESCRIPCION { get; set; }
        public DateTime DTFECHACREACION { get; set; }
        public bool BACTIVO { get; set; }
    }
}
