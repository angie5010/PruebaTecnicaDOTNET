using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CRM_API.Data;
using CRM_API.Models;

namespace CRM_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClientesController : ControllerBase
    {
        private readonly CRMDBContext _context;

        public ClientesController(CRMDBContext context)
        {
            _context = context;
        }

        // GET: api/Clientes
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Cliente>>> GetClientes(int page = 1, int pageSize = 10)
        {
            if (pageSize <= 0) pageSize = 10;
            if (page <= 0) page = 1;

            var totalItems = await _context.Clientes.CountAsync();
            var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            var clientes = await _context.Clientes
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var result = new
            {
                TotalItems = totalItems,
                TotalPages = totalPages,
                CurrentPage = page,
                PageSize = pageSize,
                Items = clientes
            };

            return Ok(result);
        }
        
        // GET: api/Clientes/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Cliente>> GetCliente(int id)
        {
            var cliente = await _context.Clientes
                .Include(c => c.ClienteServicios)
                .ThenInclude(cs => cs.Servicio)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (cliente == null)
            {
                return NotFound();
            }

            return cliente;
        }

        // POST: api/Clientes/{id}/Servicios
        [HttpPost("{id}/servicios")]
        public async Task<IActionResult> PostClienteServicio(int id, [FromBody] int servicioId)
        {
            var cliente = await _context.Clientes.FindAsync(id);
            var servicio = await _context.Servicios.FindAsync(servicioId);

            if (cliente == null || servicio == null)
            {
                return NotFound("Cliente o Servicio no encontrado.");
            }
            
            var clienteServicio = new ClienteServicio
            {
                ClienteId = cliente.Id,
                ServicioId = servicio.Id
            };

            _context.ClienteServicios.Add(clienteServicio);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetCliente", new { id = cliente.Id }, clienteServicio);
        }
    }
}