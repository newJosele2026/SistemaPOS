using POSIxoraSoft.dbConfig;
using POSIxoraSoft.DTO;
using POSIxoraSoft.mapper;
using POSIxoraSoft.Model;
using POSIxoraSoft.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
namespace POSIxoraSoft.services
{
    public class RolServices
    {
        private readonly RolRepository _rolRepository;
        public RolServices()
        {
            _rolRepository = new RolRepository(new POSIxoraSoftContext(), DbConfig.Instance);
        }
        public int registrarNuevoRol(Rol rolNuevo)
        {
            return _rolRepository.guardar(rolNuevo);
        }
        public List<RolDTO> cargarListaRol()
        {
            return _rolRepository.obtenerActivos().Select(r => RolMapper.ToDTO(r)).ToList();
        }
        public Rol cargarRolId(int id)
        {
            return _rolRepository.obtenerPorId(id);
        }
        public void eliminarRol(int idActivo)
        {
            _rolRepository.eliminacionLogica(idActivo);
        }
        public void modificarRol(Rol rolActual)
        {
            _rolRepository.actualizar(rolActual);
        }
    }
}
