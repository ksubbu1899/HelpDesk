using HelpDesk.Data;
using HelpDesk.DTOs;
using HelpDesk.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HelpDesk.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TicketsApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public TicketsApiController(ApplicationDbContext context)
        {
            _context = context;
        }
                                
        // GET: api/TicketsApi
        [HttpGet]
        public async Task<ActionResult<ApiResponse<IEnumerable<Ticket>>>> GetAll()
        {
            var tickets = await _context.Tickets
                .Include(t => t.Comments)
                .ToListAsync();

            var response = new ApiResponse<IEnumerable<Ticket>>
            {
                Success = true,
                Message = "Tickets retrieved successfully.",
                Data = tickets
            };
            return Ok(response);
        }

        // GET: api/TicketsApi/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<Ticket>>> Get(int id)
        {
            var ticket = await _context.Tickets
                .Include(t => t.Comments)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (ticket == null)
            {
                return NotFound(new ApiResponse<Ticket>
                {
                    Success = false,
                    Message = "Ticket not found.",
                    Data = null
                });
            }
            return Ok(new ApiResponse<Ticket>
            {
                Success = true,
                Message = "Ticket retrieved successfully.",
                Data = ticket
            });
        }

        // POST: api/TicketsApi
        [HttpPost]
        public async Task<ActionResult<ApiResponse<Ticket>>> Create([FromBody] Ticket ticket)
        {
            if (ticket == null)
            {
                return BadRequest(new ApiResponse<Ticket>
                {
                    Success = false,
                    Message = "Invalid ticket data.",
                    Data = null
                });
            }

            ticket.CreatedDate ??= DateTime.UtcNow;
            _context.Tickets.Add(ticket);
            await _context.SaveChangesAsync();

            var response = new ApiResponse<Ticket>
            {
                Success = true,
                Message = "Ticket created successfully.",
                Data = ticket
            };
            return CreatedAtAction(nameof(Get), new { id = ticket.Id }, response);
        }

        // PUT: api/TicketsApi/5
        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponse<object>>> Update(int id, [FromBody] Ticket updatedTicket)
        {
            var ticket = await _context.Tickets
                .Include(t => t.Comments)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (ticket == null)
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Ticket not found.",
                    Data = null
                });
            }

            ticket.Title = updatedTicket.Title;
            ticket.Description = updatedTicket.Description;
            ticket.Status = updatedTicket.Status;
            ticket.Priority = updatedTicket.Priority;
            ticket.CreatedDate = updatedTicket.CreatedDate;
            ticket.Comments = updatedTicket.Comments;

            _context.Tickets.Update(ticket);
            await _context.SaveChangesAsync();

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Ticket updated successfully.",
                Data = null
            });
        }

        // DELETE: api/TicketsApi/5
        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse<object>>> Delete(int id)
        {
            var ticket = await _context.Tickets
                .Include(t => t.Comments)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (ticket == null)
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Ticket not found.",
                    Data = null
                });
            }

            _context.Tickets.Remove(ticket);
            await _context.SaveChangesAsync();

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Ticket deleted successfully.",
                Data = null
            });
        }
    }
}
