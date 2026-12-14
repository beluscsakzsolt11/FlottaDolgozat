using FlottaDolgozat.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Data;


namespace FlottaDolgozat.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SoforController : ControllerBase
    {
        private readonly FlottaContext _context;
        public SoforController(FlottaContext context)
        {
            context = _context;
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("GetAll/api/Sofor")]
        public IActionResult GetAll()
        {
            try
            {
                var soforok = _context.Sofors.ToList();
                return Ok(soforok);
            }
            catch(Exception ex)
            {
                return StatusCode(500, "Hiba történt:"+ex.Message);
            }
        }//gerall
        [HttpGet("GetById/api/Sofor/{id}")]
        public IActionResult GetById(int id)
        {
            try
            {
                var sofor =_context.Sofors.FindAsync(id);
                if (id == null)
                {
                    return StatusCode(404, "Hiányzó azonosító " + id);
                }
                return Ok(sofor);
            }
            catch(Exception ex)
            {
                return StatusCode(500, "Hiba történt:" + ex.Message);
            }
        }
        [HttpPost("Post/api/Sofor")]
        public IActionResult PostSofor(Sofor sofor)
        {
            try
            {
                if (sofor == null)
                {
                    return StatusCode(400, "Hiányzó adatok");
                }
                _context.Sofors.Add(sofor);
                _context.SaveChanges();
                return Ok(sofor);

            }
            catch(Exception ex)
            {
                return StatusCode(500, "Hiba történt:" + ex.Message);
            }

        }
        [HttpPut("Put/api/Sofor/{id}")]
        public IActionResult PutSofor(Sofor sofor, int id)
        {
            try
            {
                if (sofor.Id != id)
                {
                    return StatusCode(400, "Eltérő azonosító");
                }
                if (sofor == null)
                {
                    return StatusCode(404, "Hiányzó azonosító id");
                }
                _context.Sofors.Update(sofor);
                _context.SaveChanges();
                return Ok(sofor);

            }
            catch(Exception ex)
            {
                return StatusCode(500, "Hiba történt:" + ex.Message);
            }
        }

        [HttpDelete("Delete/api/Sofor/{id}")]
        public IActionResult DeleteSofor(int id, Sofor sofor)
        {
            try
            {
                if (id == null)
                {
                    return StatusCode(404,"Hiányzó azonosító "+ id);
                }
                _context.Sofors.Remove(sofor);
                _context.SaveChanges();
                return Ok(sofor);
            }
            catch(Exception ex)
            {
                return StatusCode(500, "Hiba történt:" + ex.Message);
            }
            
        }
    }
}
