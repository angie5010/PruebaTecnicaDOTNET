using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CRM_API.Models
{
    public class Servicio
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [MaxLength(255)]
        public string NombreServicio { get; set; }
        [MaxLength(255)]
        public string Descripcion { get; set; }

        // Relación muchos a muchos
        public ICollection<ClienteServicio> ClienteServicios { get; set; }
    }
}