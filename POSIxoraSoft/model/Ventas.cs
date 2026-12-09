using System;

namespace POSIxoraSoft.Model
{
    /// <summary>Entidad de la tabla VENTAS.</summary>
    public class Ventas
    {
        public long IDVENTAS { get; set; }
        public string NROCOMPRA { get; set; }
        public int? IDCLIENTE { get; set; }
        public DateTime FECHAVENTA { get; set; }
        public double? VALORACIONC { get; set; }
        public string CERRADO { get; set; }
        public double? DESCUENTOAC { get; set; }
        public string CUENTAC { get; set; }
        public string CUENTAD { get; set; }
        public double? VALORSUBAC { get; set; }
        public double? VALORIVAAC { get; set; }
        public double? VALORADICIONAL { get; set; }
        public DateTime DTFECHACREACION { get; set; }
        public bool BACTIVO { get; set; }
    }
}
