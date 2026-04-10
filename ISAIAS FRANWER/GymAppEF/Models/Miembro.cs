using System.ComponentModel.DataAnnotations;

namespace GymAppEF.Models
{
    public class Miembro
    {
        [Key]
        public int Id { get; set; }
        public string nombre_completo { get; set; }
        public string cedula { get; set; }
        public string telefono { get; set; }
    }
}
