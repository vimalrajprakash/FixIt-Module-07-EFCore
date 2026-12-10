
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FixIt.Module7.Data;
using FixIt.Module7.Models;

namespace FixIt.Module7.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ServicesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        // Dependency Injection
        public ServicesController(
            ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/services
        [HttpGet]
        public async Task<ActionResult<List<Service>>> GetAll()
        {
            var services = await _context.Services
                .AsNoTracking()
                .OrderBy(s => s.Id)
                .ToListAsync();

            return Ok(services);
        }

        // GET: api/services/1
        [HttpGet("{id}")]
        public async Task<ActionResult<Service>> GetById(int id)
        {
            var service = await _context.Services.FindAsync(id);

            if (service == null)
            {
                return NotFound(new
                {
                    Message = "Service not found"
                });
            }

            return Ok(service);
        }

        // POST: api/services
        [HttpPost]
        public async Task<ActionResult<Service>> Create(
            Service service)
        {
            // SQL Server generates the ID
            service.Id = 0;

            _context.Services.Add(service);

            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = service.Id },
                service);
        }

        // PUT: api/services/1
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(
            int id, Service updatedService)
        {
            var service = await _context.Services.FindAsync(id);

            if (service == null)
            {
                return NotFound(new
                {
                    Message = "Service not found"
                });
            }

            service.Name = updatedService.Name;
            service.Category = updatedService.Category;
            service.Description = updatedService.Description;
            service.Price = updatedService.Price;
            service.IsAvailable = updatedService.IsAvailable;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                Message = "Service updated successfully",
                Data = service
            });
        }

        // DELETE: api/services/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var service = await _context.Services.FindAsync(id);

            if (service == null)
            {
                return NotFound(new
                {
                    Message = "Service not found"
                });
            }

            _context.Services.Remove(service);

            await _context.SaveChangesAsync();

            return Ok(new
            {
                Message = "Service deleted successfully"
            });
        }

        // GET: api/services/available
        [HttpGet("available")]
        public async Task<ActionResult<List<Service>>>
            GetAvailableServices()
        {
            var services = await _context.Services
                .AsNoTracking()
                .Where(s => s.IsAvailable)
                .OrderBy(s => s.Price)
                .ToListAsync();

            return Ok(services);
        }
    }
}
