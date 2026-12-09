using System;

namespace POSIxoraSoft.Model
{
    /// <summary>Entidad de la tabla TIPO_VEHICULO.</summary>
    public class TipoVehiculo
    {
        public int IDTIPO_VEHICULO { get; set; }
        public string CODTIPO_VEHICULO { get; set; }
        public double TARIFAXMIN { get; set; }
        public double TARIFAXCUARTA { get; set; }
        public byte[] LOGO { get; set; }
        public string DESCRIPCION { get; set; }
        public bool BACTIVO { get; set; }
        public DateTime DTFECHACREACION { get; set; }
    }
}
