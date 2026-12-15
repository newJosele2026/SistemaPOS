using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace POSIxoraSoft.Model
{
    /// <summary>Entidad de la tabla BITACORA_VEHICULO.</summary>
    [Table("BITACORA_VEHICULO")]
    public class BitacoraVehiculo
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long IDBITACORAVEHICULO { get; set; }
        [ForeignKey("Vehiculo")]
        public virtual Vehiculo Vehiculo { get; set; }
        [ForeignKey("Ventas")]
        public virtual Ventas Ventas { get; set; }
        public string HORAINICIO { get; set; }
        public string HORAFIN { get; set; }
        public DateTime? FECHAINICIO { get; set; }
        public DateTime? FECHAFIN { get; set; }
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
