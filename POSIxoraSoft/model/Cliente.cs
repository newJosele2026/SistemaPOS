using System;

namespace POSIxoraSoft.Model
{
    /// <summary>Entidad de la tabla CLIENTE.</summary>
    public class Cliente
    {
        public int IDCLIENTEL { get; set; }
        public string NOMBRE { get; set; }
        public string IDENTIFICACION { get; set; }
        public string TIPOIDENTIFICACION { get; set; }
        public string DESCRIPCION { get; set; }
        public bool BACTIVO { get; set; }
        public DateTime DTFECHACREACION { get; set; }
    }
}
