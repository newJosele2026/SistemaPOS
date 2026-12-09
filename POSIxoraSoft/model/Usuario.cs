using System;

namespace POSIxoraSoft.Model
{
    /// <summary>Entidad de la tabla USUARIO.</summary>
    public class Usuario
    {
        public int IDUSUARIO { get; set; }
        public string NOMBRECOMPLETO { get; set; }
        public string USUARIO { get; set; }
        public string PASSWORDHASH { get; set; }
        public string HORARIO { get; set; }
        public string DESCRIPCION { get; set; }
        public bool BACTIVO { get; set; }
        public DateTime DTFECHACREACION { get; set; }
        public int IDROL_ROL { get; set; }
    }
}
