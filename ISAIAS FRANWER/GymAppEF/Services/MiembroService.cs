using System.Collections.Generic;
using GymAppEF.Models;
using GymAppEF.Repository;

namespace GymAppEF.Services
{
    public class MiembroService : IMiembroService
    {
        private readonly IMiembroRepository _repository;

        public MiembroService(IMiembroRepository repository)
        {
            _repository = repository;
        }

        public void RegistrarMiembro(string nombre_completo, string cedula, string telefono)
        {
            var miembro = new Miembro
            {
                nombre_completo = nombre_completo,
                cedula = cedula,
                telefono = telefono
            };
            _repository.Add(miembro);
        }

        public List<Miembro> ListarMiembros()
        {
            return _repository.GetAll();
        }

        public Miembro BuscarPorCedula(string cedula)
        {
            return _repository.GetByCedula(cedula);
        }

        public bool ActualizarTelefono(string cedula, string nuevo_telefono)
        {
            var miembro = _repository.GetByCedula(cedula);
            if (miembro != null)
            {
                miembro.telefono = nuevo_telefono;
                _repository.Update(miembro);
                return true;
            }
            return false;
        }

        public bool EliminarMiembro(string cedula)
        {
            var miembro = _repository.GetByCedula(cedula);
            if (miembro != null)
            {
                _repository.Delete(miembro);
                return true;
            }
            return false;
        }
    }
}
