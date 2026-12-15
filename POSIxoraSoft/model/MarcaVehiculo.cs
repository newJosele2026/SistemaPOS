using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace POSIxoraSoft.Model
{
    /// <summary>Entidad de la tabla MARCAVEHICULO.</summary>
    [Table("MARCAVEHICULO")]
    public class MarcaVehiculo
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IDMARCAVEHICULO { get; set; }
        public string CODMARCA { get; set; }
        public string NOMBRE { get; set; }
        public string DESCRIPCION { get; set; }
        public bool BACTIVO { get; set; }
    }
}
