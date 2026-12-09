using System;

namespace POSIxoraSoft.Model
{
    /// <summary>Entidad de la tabla BITACORA_VEHICULO.</summary>
    public class BitacoraVehiculo
    {
        public long IDBITACORAVEHICULO { get; set; }
        public long IDVEHICULO_VEHICULO { get; set; }
        public long IDVENTAS_VENTAS { get; set; }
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
