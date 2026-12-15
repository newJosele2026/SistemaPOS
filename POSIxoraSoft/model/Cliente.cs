using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace POSIxoraSoft.Model
{
    /// <summary>Entidad de la tabla CLIENTE.</summary>
    [Table("CLIENTE")]
    public class Cliente
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IDCLIENTEL { get; set; }
        public string NOMBRE { get; set; }
        public string IDENTIFICACION { get; set; }
        public string TIPOIDENTIFICACION { get; set; }
        public string DESCRIPCION { get; set; }
        public bool BACTIVO { get; set; }
        public DateTime DTFECHACREACION { get; set; }
    }
}
