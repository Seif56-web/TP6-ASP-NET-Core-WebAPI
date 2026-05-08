using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SchoolAPI.DTOs;
using SchoolAPI.Models;

namespace SchoolAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SchoolsController : ControllerBase
    {
        private readonly SchoolDbContext _context;
        private readonly IMapper _mapper;  // AutoMapper interface

        // Both DbContext AND IMapper are injected via constructor injection
        public SchoolsController(SchoolDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        // ── ORIGINAL CRUD ENDPOINTS (Part 1) ──────────────────────────────

        [HttpGet("get-all-schools")]
        public async Task<ActionResult<IEnumerable<School>>> GetSchools()
        {
            var schools = await _context.Schools.ToListAsync();
            return Ok(schools);
        }

        [HttpGet("get-school-by-id/{id}")]
        public async Task<ActionResult<School>> GetSchool(int id)
        {
            var school = await _context.Schools.FindAsync(id);
            if (school == null)
                return NotFound(new { message = $"School with id {id} was not found." });
            return Ok(school);
        }

        [HttpGet("search-by-name")]
        public async Task<ActionResult<IEnumerable<School>>> SearchByName([FromQuery] string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return BadRequest(new { message = "Name filter cannot be empty." });

            var results = await _context.Schools
                .Where(s => s.Name.Contains(name))
                .ToListAsync();
            return Ok(results);
        }

        [HttpPost("create-school")]
        public async Task<ActionResult<School>> PostSchool(School school)
        {
            _context.Schools.Add(school);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetSchool), new { id = school.Id }, school);
        }

        [HttpPut("edit-school/{id}")]
        public async Task<IActionResult> PutSchool(int id, School school)
        {
            if (id != school.Id)
                return BadRequest(new { message = "Id mismatch between URL and body." });

            _context.Entry(school).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!SchoolExists(id))
                    return NotFound();
                throw;
            }

            return NoContent();
        }

        [HttpDelete("delete-school/{id}")]
        public async Task<IActionResult> DeleteSchool(int id)
        {
            var school = await _context.Schools.FindAsync(id);
            if (school == null)
                return NotFound(new { message = $"School with id {id} was not found." });

            _context.Schools.Remove(school);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // ── DTO ENDPOINTS (Part 3) — uses AutoMapper ──────────────────────

        // GET: api/Schools/list-schools
        // Returns only Name, City (mapped from Sections), Rating — hides Id, Director, WebSite
        [HttpGet("list-schools")]
        public ActionResult<IEnumerable<SchoolDto>> ListSchools()
        {
            // _mapper.Map<SchoolDto>(school) converts each School → SchoolDto automatically
            return Ok(_context.Schools
                .Select(school => _mapper.Map<SchoolDto>(school)));
        }

        // POST: api/Schools/add-new-school
        // Accepts a SchoolDto (no Id, no Director, no WebSite) and saves a School to DB
        [HttpPost("add-new-school")]
        public async Task<ActionResult> AddSchool(SchoolDto newSchool)
        {
            // AutoMapper converts SchoolDto → School
            // Director will be "" (empty string) due to our ForMember config
            var school = _mapper.Map<School>(newSchool);
            _context.Schools.Add(school);
            await _context.SaveChangesAsync();
            return Ok();
        }

        // ── HELPER ─────────────────────────────────────────────────────────

        private bool SchoolExists(int id)
        {
            return _context.Schools.Any(e => e.Id == id);
        }
    }
}