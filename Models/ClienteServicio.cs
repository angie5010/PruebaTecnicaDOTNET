using System.ComponentModel.DataAnnotations.Schema;

namespace CRM_API.Models
{
    public class ClienteServicio
    {
        public int ClienteId { get; set; }
        public Cliente Cliente { get; set; }

        public int ServicioId { get; set; }
        public Servicio Servicio { get; set; }
    }
}