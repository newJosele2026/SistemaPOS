using System;

namespace POSIxoraSoft.Model
{
    /// <summary>Entidad de la tabla PRODUCTOS.</summary>
    public class Productos
    {
        public int IDPRODUCTO { get; set; }
        public int? IDMARCAPRODUCTO_MARCAPRODUCTO { get; set; }
        public int? IDPROVEEDOR_PROVEEDOR { get; set; }
        public string NOMBRE { get; set; }
        public string IMAGEN { get; set; }
        public string DESCRIPCION { get; set; }
        public DateTime DTFECHACREACION { get; set; }
        public bool BACTIVO { get; set; }
    }
}
