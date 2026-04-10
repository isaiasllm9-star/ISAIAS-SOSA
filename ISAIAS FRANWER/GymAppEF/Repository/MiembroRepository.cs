using System.Collections.Generic;
using System.Linq;
using GymAppEF.Database;
using GymAppEF.Models;

namespace GymAppEF.Repository
{
    public class MiembroRepository : IMiembroRepository
    {
        private readonly GymDbContext _context;

        public MiembroRepository(GymDbContext context)
        {
            _context = context;
        }

        public void Add(Miembro miembro)
        {
            _context.Miembros.Add(miembro);
            _context.SaveChanges();
        }

        public List<Miembro> GetAll()
        {
            return _context.Miembros.ToList();
        }

        public Miembro GetByCedula(string cedula)
        {
            return _context.Miembros.FirstOrDefault(m => m.cedula == cedula);
        }

        public void Update(Miembro miembro)
        {
            _context.Miembros.Update(miembro);
            _context.SaveChanges();
        }

        public void Delete(Miembro miembro)
        {
            _context.Miembros.Remove(miembro);
            _context.SaveChanges();
        }
    }
}
