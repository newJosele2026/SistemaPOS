using System;

namespace POSIxoraSoft.Model
{
    /// <summary>Entidad de la tabla PROVEEDOR.</summary>
    public class Proveedor
    {
        public int IDPROVEEDOR { get; set; }
        public string NOMBRE { get; set; }
        public string IDENTIFICACION { get; set; }
        public string TIPOIDENTIFICACION { get; set; }
        public double? COSTOS { get; set; }
        public string DESCRIPCION { get; set; }
        public DateTime DTFECHACREACION { get; set; }
        public bool BACTIVO { get; set; }
    }
}
