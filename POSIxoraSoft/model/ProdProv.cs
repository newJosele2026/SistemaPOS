using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace POSIxoraSoft.Model
{
    /// <summary>Entidad de la tabla PROD_PROV.</summary>
    [Table("PROD_PROV")]
    public class ProdProv
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IDPRODUC_PROV { get; set; }
        [ForeignKey("Productos")]
        public virtual Productos Productos { get; set; }
        [ForeignKey("Proveedor")]
        public virtual Proveedor Proveedor { get; set; }
        public string NOMBRE { get; set; }
        public string IDENTIFICACION { get; set; }
        public string TIPOIDENTIFICACION { get; set; }
        public double? COSTOS { get; set; }
        public string DESCRIPCION { get; set; }
        public DateTime DTFECHACREACION { get; set; }
        public bool BACTIVO { get; set; }
    }
}
