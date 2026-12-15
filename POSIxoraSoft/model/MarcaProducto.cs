using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace POSIxoraSoft.Model
{
    /// <summary>Entidad de la tabla MARCAPRODUCTO.</summary>
    [Table("MARCAPRODUCTO")]
    public class MarcaProducto
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IDMARCAPRODUCTO { get; set; }
        public string NOMBREMARCA { get; set; }
        public string MODELO { get; set; }
        public string LOGO { get; set; }
        public string DESCRIPCION { get; set; }
        public DateTime DTFECHACREACION { get; set; }
        public bool BACTIVO { get; set; }
    }
}
