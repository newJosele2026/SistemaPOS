using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace POSIxoraSoft.Model
{
    // <summary>Entidad de la tabla ROL.</summary>
    [Table("ROL")]
    public class Rol
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IDROL { get; set; }

        public string NOMBRE { get; set; }

        public string DESCRIPCION { get; set; }
        [Column("BACTIVO")]
        public bool BACTIVO { get; set; }

        public DateTime DTFECHACREACION { get; set; }
    }
}