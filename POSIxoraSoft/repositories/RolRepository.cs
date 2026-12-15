
using FirebirdSql.Data.FirebirdClient;
using POSIxoraSoft.dbConfig;
using POSIxoraSoft.Interface;
using POSIxoraSoft.Model;
using POSIxoraSoft.util;
using System;
using System.Collections.Generic;
using System.Linq;

namespace POSIxoraSoft.Repositories
{
    public class RolRepository : IRolRepository
    {
        private readonly POSIxoraSoftContext _context;
        private readonly string _connectionString;
        //carga la cadena de conexión desde App.config usando la clase DbConfig y al mismo tiempo inyecta el contexto de EF para poder usarlo en los métodos que lo requieran.
        public RolRepository(POSIxoraSoftContext context, DbConfig dbConfig)
        {
            _connectionString = dbConfig.PosConnectionString;
            _context = context;
        }

        public Rol obtenerPorId(int idRol)
        {
            return _context.Roles.Find(idRol);
        }
        //usando EF, se puede obtener todos los roles, pero no se puede filtrar por activos usando EF porque el campo BACTIVO lo guarda como "1" y genera conflicto al mapear el nuevo rol, por eso se debe usar SQL nativo para filtrar los roles activos.
        public List<Rol> obtenerActivos()
        {
            return _context.Roles.SqlQuery("SELECT * FROM ROL WHERE BACTIVO = TRUE")
                .ToList();
        }
        // Nota: no se puede guardar un nuevo rol usando EF porque el campo BACTIVO lo guarda como "1" y genera conflicto al mapear el nuevo rol y se debe usar el método guardar() que usa SQL nativo para insertar el nuevo rol y devolver el ID generado.  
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
            Rol rolActualizar=obtenerPorId(rol.IDROL);
            if (Util.isNull(rolActualizar))
            {
                throw new ArgumentNullException(nameof(rolActualizar));
            }
            rolActualizar.NOMBRE = rol.NOMBRE;
            rolActualizar.DESCRIPCION = rol.DESCRIPCION;
            rolActualizar.BACTIVO = rol.BACTIVO;
            rolActualizar.DTFECHACREACION = rol.DTFECHACREACION;
            
            _context.SaveChanges();
        }

        // Ojo: Eliminación lógica de un rol, no eliminar registro en bases de datos
        public void eliminacionLogica(int id) {
            if (id > 0)
            {
                Rol rol = obtenerPorId(id);
                if (Util.isNull(rol))
                    throw new ArgumentNullException(nameof(rol));
                rol.BACTIVO = false;
                _context.SaveChanges();
            }
            else {
                throw new ArgumentNullException("id negativo"+nameof(id));
            }
        }
    }
}