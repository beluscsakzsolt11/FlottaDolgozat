using FlottaDolgozat.DTOs;
using FlottaDolgozat.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace FlottaDolgozat.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class KikuldetesekController : ControllerBase
    {
        private readonly FlottaContext _context;
        public KikuldetesekController(FlottaContext context)
        {
            context = _context;
        }

        [HttpGet("/Kikuldetesek/{id}")]
        public IActionResult GetByIdKikuldetesek(int id, Sofor sofor)
        {
            try
            {
                var result = _context.Kikuldottjarmus
                    .Include(k => k.SoforNavigation)
                    .Include(k => k.Kikuldetes)
                    .Where(k => k.Sofor == id)
                    .Select(k => new SoforKuldetesDTO
                    {
                        Id = k.Id,
                        Name = k.SoforNavigation.Name,
                        Celja = k.Kikuldetes.Celja,
                        Kezdes = k.Kikuldetes.Kezdes
                    });
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Hiba történt:" + ex.Message);
            }
        }
    }
}
