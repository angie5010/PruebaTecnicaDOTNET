using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CRM_API.Models
{
    public class Cliente
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [MaxLength(255)]
        public string NombreCliente { get; set; }
        [Required]
        [MaxLength(255)]
        public string Correo { get; set; }

        // Relación muchos a muchos
        public ICollection<ClienteServicio> ClienteServicios { get; set; }
    }
}