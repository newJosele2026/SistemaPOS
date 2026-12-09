using System;

namespace POSIxoraSoft.Model
{
    /// <summary>Entidad de la tabla CONTRATO.</summary>
    public class Contrato
    {
        public int IDCONTRATO { get; set; }
        public long IDVEHICULO_VEHICULO { get; set; }
        public double? VALOR { get; set; }
        public string OBSERVACION { get; set; }
        public DateTime? FECHAINICIO { get; set; }
        public DateTime? FECHAFIN { get; set; }
        public int? REPET { get; set; }
        public string NUMCONTRATO { get; set; }
        public bool BACTIVO { get; set; }
        public DateTime DTFECHACREACION { get; set; }
    }
}
