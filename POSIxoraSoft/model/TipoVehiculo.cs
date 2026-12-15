using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace POSIxoraSoft.Model
{
    /// <summary>Entidad de la tabla TIPO_VEHICULO.</summary>
    [Table("TIPO_VEHICULO")]
    public class TipoVehiculo
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IDTIPO_VEHICULO { get; set; }
        public string CODTIPO_VEHICULO { get; set; }
        public double TARIFAXMIN { get; set; }
        public double TARIFAXCUARTA { get; set; }
        public byte[] LOGO { get; set; }
        public string DESCRIPCION { get; set; }
        public bool BACTIVO { get; set; }
        public DateTime DTFECHACREACION { get; set; }
    }
}
