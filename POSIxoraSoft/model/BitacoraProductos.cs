using System;

namespace POSIxoraSoft.Model
{
    /// <summary>Entidad de la tabla BITACORA_PRODUCTOS.</summary>
    public class BitacoraProductos
    {
        public long IDBITACORAPRODUCTOS { get; set; }
        public int IDPRODUCTOS_PRODUCTO { get; set; }
        public long IDVENTAS_VENTAS { get; set; }
        public double? FECHAVENTA { get; set; }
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
