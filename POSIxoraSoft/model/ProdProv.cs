using System;

namespace POSIxoraSoft.Model
{
    /// <summary>Entidad de la tabla PROD_PROV.</summary>
    public class ProdProv
    {
        public int IDPRODUC_PROV { get; set; }
        public int? IDPRODUCTO_PRODUCTO { get; set; }
        public int? IDPROVEEDOR_PROVEEDOR { get; set; }
        public string NOMBRE { get; set; }
        public string IDENTIFICACION { get; set; }
        public string TIPOIDENTIFICACION { get; set; }
        public double? COSTOS { get; set; }
        public string DESCRIPCION { get; set; }
        public DateTime DTFECHACREACION { get; set; }
        public bool BACTIVO { get; set; }
    }
}
