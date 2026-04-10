using System.Collections.Generic;
using GymAppEF.Models;

namespace GymAppEF.Repository
{
    public interface IMiembroRepository
    {
        void Add(Miembro miembro);
        List<Miembro> GetAll();
        Miembro GetByCedula(string cedula);
        void Update(Miembro miembro);
        void Delete(Miembro miembro);
    }
}
