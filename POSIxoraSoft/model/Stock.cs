using System;

namespace POSIxoraSoft.Model
{
    /// <summary>Entidad de la tabla STOCK.</summary>
    public class Stock
    {
        public long IDSTOCK { get; set; }
        public int IDPRODUCTO { get; set; }
        public string CODIGOSTOCK { get; set; }
        public string CODIGOBARRA { get; set; }
        public string DESCRIPCIONNOVEDAD { get; set; }
        public double? PRECIOVENTA { get; set; }
        public double? PRECIOCOMPRA { get; set; }
        public DateTime? DTFECHAFABRICACION { get; set; }
        public DateTime? DTFECHAVENCIMIENTO { get; set; }
        public string ENEXISTENCIA { get; set; }
        public DateTime DTFECHACREACION { get; set; }
        public bool BACTIVO { get; set; }
    }
}
