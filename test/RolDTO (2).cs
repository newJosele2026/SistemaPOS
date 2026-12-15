using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POSIxoraSoft.DTO
{
    public class RolDTO
    {
        public int IDROL { get; set; }

        public string NOMBRE { get; set; }

        public string DESCRIPCION { get; set; }
        public bool BACTIVO { get; set; }
        public DateTime DTFECHACREACION { get; set; }
    }
}
