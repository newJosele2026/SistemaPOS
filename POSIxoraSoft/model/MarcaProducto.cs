using System;

namespace POSIxoraSoft.Model
{
    /// <summary>Entidad de la tabla MARCAPRODUCTO.</summary>
    public class MarcaProducto
    {
        public int IDMARCAPRODUCTO { get; set; }
        public string NOMBREMARCA { get; set; }
        public string MODELO { get; set; }
        public string LOGO { get; set; }
        public string DESCRIPCION { get; set; }
        public DateTime DTFECHACREACION { get; set; }
        public bool BACTIVO { get; set; }
    }
}
