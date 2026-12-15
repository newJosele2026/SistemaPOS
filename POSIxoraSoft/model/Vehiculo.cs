using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace POSIxoraSoft.Model
{
    /// <summary>Entidad de la tabla VEHICULO.</summary>
    [Table("VEHICULO")]
    public class Vehiculo
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long IDVEHICULO { get; set; }
        public string PLACA { get; set; }
        public string MODELO { get; set; }
        public string COLOR { get; set; }
        public string CEDULA { get; set; }
        public string NOMBRE { get; set; }
        public int IDTIPO_VEHICULO_TIPO_VEHICULO { get; set; }
        public bool BACTIVO { get; set; }
        public int IDMARCA_MARCA { get; set; }
        public string LINEA { get; set; }
        public string OBSERVACIONES { get; set; }
        public DateTime DTFECHACREACION { get; set; }
    }
}
