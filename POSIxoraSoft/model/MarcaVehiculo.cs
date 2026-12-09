using System;

namespace POSIxoraSoft.Model
{
    /// <summary>Entidad de la tabla MARCAVEHICULO.</summary>
    public class MarcaVehiculo
    {
        public int IDMARCAVEHICULO { get; set; }
        public string CODMARCA { get; set; }
        public string NOMBRE { get; set; }
        public string DESCRIPCION { get; set; }
        public bool BACTIVO { get; set; }
    }
}
