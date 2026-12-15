using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace POSIxoraSoft.Model
{
    // <summary>Entidad de la tabla USUARIO.</summary>
    [Table("Usuario")]    /// <summary>Entidad de la tabla USUARIO.</summary>
    public class Usuario
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IDUSUARIO { get; set; }
        public string NOMBRECOMPLETO { get; set; }
        public string USUARIO { get; set; }
        public string PASSWORDHASH { get; set; }
        public string HORARIO { get; set; }
        public string DESCRIPCION { get; set; }
        public bool BACTIVO { get; set; }
        public DateTime DTFECHACREACION { get; set; }
        [ForeignKey("IDROL_ROL")]
        public virtual Rol Rol { get; set; }
    }
}
