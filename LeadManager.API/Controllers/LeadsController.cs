using LeadManager.API.Data;
using LeadManager.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LeadManager.API.Services;

namespace LeadManager.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LeadsController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IFakeEmailService _emailService;

        public LeadsController(AppDbContext context, IFakeEmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        [HttpPost("seed")]
        public IActionResult Seed()
        {
            if (_context.Leads.Any())
                return Ok("Já existem leads no banco.");

            _context.Leads.AddRange(
                new Lead
                {
                    FirstName = "Maria",
                    LastName = "Silva",
                    Suburb = "São Paulo",
                    Category = "Marketing",
                    Description = "Interessada em automação de campanhas",
                    Price = 300,
                    Status = "Invited",
                    Email = "maria.silva@test.com",
                    Phone = "(11) 98888-1234"
                },
                new Lead
                {
                    FirstName = "João",
                    LastName = "Souza",
                    Suburb = "Rio de Janeiro",
                    Category = "Vendas",
                    Description = "Busca ferramenta de CRM",
                    Price = 450,
                    Status = "Invited",
                    Email = "joao.souza@test.com",
                    Phone = "(21) 97777-4567"
                },
                new Lead
                {
                    FirstName = "Carla",
                    LastName = "Pereira",
                    Suburb = "Belo Horizonte",
                    Category = "TI",
                    Description = "Interessada em solução de cloud",
                    Price = 700,
                    Status = "Accepted",
                    Email = "carla.pereira@test.com",
                    Phone = "(31) 96666-7890"
                },
                new Lead
                {
                    FirstName = "Lucas",
                    LastName = "Almeida",
                    Suburb = "Curitiba",
                    Category = "Design",
                    Description = "Quer redesign de marca",
                    Price = 250,
                    Status = "Invited",
                    Email = "lucas.almeida@test.com",
                    Phone = "(41) 95555-9876"
                }
            );

            _context.SaveChanges();
            return Ok("Leads adicionados!");
        }

        [HttpGet("invited")]
        public async Task<IActionResult> GetInvited() =>
            Ok(await _context.Leads.Where(l => l.Status == "Invited").ToListAsync());

        [HttpGet("accepted")]
        public async Task<IActionResult> GetAccepted() =>
            Ok(await _context.Leads.Where(l => l.Status == "Accepted").ToListAsync());

        [HttpGet("declined")]
        public async Task<IActionResult> GetDeclined() =>
            Ok(await _context.Leads.Where(l => l.Status == "Declined").ToListAsync());

        [HttpPost("{id}/accept")]
        public async Task<IActionResult> AcceptLead(int id)
        {
            var lead = await _context.Leads.FindAsync(id);
            if (lead == null) return NotFound();

            if (lead.Price > 500)
                lead.Price *= 0.9m;

            lead.Status = "Accepted";
            _context.Update(lead);
            await _context.SaveChangesAsync();

            _emailService.SendEmail(
                "vendas@test.com",
                $"Lead {lead.Id} Aceito",
                $"Lead {lead.FirstName} {lead.LastName} de {lead.Suburb} foi aceito com preço final {lead.Price:C}."
            );

            return Ok(lead);
        }

        [HttpPost("{id}/decline")]
        public async Task<IActionResult> DeclineLead(int id)
        {
            var lead = await _context.Leads.FindAsync(id);
            if (lead == null) return NotFound();

            lead.Status = "Declined";
            _context.Update(lead);
            await _context.SaveChangesAsync();

            return Ok(lead);
        }
    }
}
