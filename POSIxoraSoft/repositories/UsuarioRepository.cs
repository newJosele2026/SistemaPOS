
using FirebirdSql.Data.FirebirdClient;
using POSIxoraSoft.Interface;
using POSIxoraSoft.Model;
using POSIxoraSoft.util;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity;
using System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder;
using System.Data.Entity.Validation;
using System.Linq;
using System.Windows.Forms;

namespace POSIxoraSoft.Repositories
{
    public class UsuarioRepository 
    {
        /*private readonly POSIxoraSoftContext _context;
        private readonly string _connectionString;
        public RolRepository(POSIxoraSoftContext context)
        {
            var cs = ConfigurationManager.ConnectionStrings["firebird-POSIxoraSoft-db"];
            if (cs == null || string.IsNullOrWhiteSpace(cs.ConnectionString))
            {
                throw new ConfigurationErrorsException(
                    "No se encontró la cadena de conexión 'firebird-POSIxoraSoft-db' en App.config.");
            }

            _connectionString = cs.ConnectionString;
            _context = context;
        }

        public Rol obtenerPorId(int idRol)
        {
            return _context.Roles.Find(idRol);
        }
        public List<Rol> obtenerTodos()
        {
            return _context.Roles.ToList();
        }
        public List<Rol> obtenerActivos()
        {
            return _context.Roles.SqlQuery("SELECT * FROM ROL WHERE BACTIVO = TRUE")
                .ToList();
        }
        public int guardar(Rol rol)
        {
            if (rol == null) throw new ArgumentNullException(nameof(rol));

            const string sql = @"INSERT INTO ROL (nombre, descripcion, bActivo, dtFechaCreacion)
                                 VALUES (@nombre, @descripcion, @bActivo, @dtFechaCreacion)
                                 RETURNING idRol";

            using (var conn = new FbConnection(_connectionString))
            using (var cmd = new FbCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@nombre", (rol.NOMBRE ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@descripcion", (object)rol.DESCRIPCION ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@bActivo", rol.BACTIVO);
                cmd.Parameters.AddWithValue("@dtFechaCreacion",
                    rol.DTFECHACREACION == default(DateTime) ? DateTime.Now : rol.DTFECHACREACION);

                conn.Open();
                object result = cmd.ExecuteScalar();
                int nuevoId = Convert.ToInt32(result);
                rol.IDROL = nuevoId; // deja el ID real en la entidad
                return rol.IDROL;
            }
        }

        public void actualizar(Rol rol)
        {
            // Verifica si el rol existe antes de actualizarlo
            if (Util.isNull(obtenerPorId(rol.IDROL)))
            {
                throw new ArgumentNullException(nameof(rol));
            }
            _context.Entry(rol).State = System.Data.Entity.EntityState.Modified;
            _context.SaveChanges();
        }

        // Ojo: Eliminación lógica de un rol, no eliminar registro en bases de datos
        public void eliminacionLogica(int id) {
            if (id == 0)
            {
                Rol rol = obtenerPorId(id);
                if (Util.isNull(rol))
                    throw new ArgumentNullException(nameof(rol));
                rol.BACTIVO = false;
                _context.Roles.Add(rol);
            }
            _context.SaveChanges();
        }*/
    }
}