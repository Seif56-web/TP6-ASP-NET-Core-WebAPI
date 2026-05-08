using Microsoft.AspNetCore.Mvc;
using SchoolAPI.Models;
using SchoolAPI.Repositories;

namespace SchoolAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SchoolsRepoController : ControllerBase
    {
        // We inject the INTERFACE, not the concrete class
        // This is the key benefit: the controller doesn't know/care about EF Core
        private readonly IUniversityRepository _repository;

        public SchoolsRepoController(IUniversityRepository repository)
        {
            _repository = repository;
        }

        // GET: api/SchoolsRepo/get-all-schools
        [HttpGet("get-all-schools")]
        public ActionResult<IEnumerable<School>> GetSchools()
        {
            var schools = _repository.GetSchools();
            return Ok(schools);
        }

        // GET: api/SchoolsRepo/get-school-by-id/5
        [HttpGet("get-school-by-id/{id}")]
        public ActionResult<School> GetSchool(int id)
        {
            var school = _repository.GetSchoolById(id);
            if (school == null)
                return NotFound(new { message = $"School with id {id} not found." });
            return Ok(school);
        }

        // GET: api/SchoolsRepo/search-by-name?name=ENI
        [HttpGet("search-by-name")]
        public ActionResult<IEnumerable<School>> SearchByName([FromQuery] string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return BadRequest(new { message = "Name filter cannot be empty." });

            var results = _repository.GetSchoolsByName(name);
            return Ok(results);
        }

        // POST: api/SchoolsRepo/create-school
        [HttpPost("create-school")]
        public ActionResult<School> PostSchool(School school)
        {
            _repository.AddSchool(school);
            return CreatedAtAction(nameof(GetSchool), new { id = school.Id }, school);
        }

        // PUT: api/SchoolsRepo/edit-school/5
        [HttpPut("edit-school/{id}")]
        public IActionResult PutSchool(int id, School school)
        {
            if (id != school.Id)
                return BadRequest(new { message = "Id in URL must match Id in body." });

            var existing = _repository.GetSchoolById(id);
            if (existing == null)
                return NotFound(new { message = $"School with id {id} not found." });

            _repository.UpdateSchool(school);
            return NoContent();
        }

        // DELETE: api/SchoolsRepo/delete-school/5
        [HttpDelete("delete-school/{id}")]
        public IActionResult DeleteSchool(int id)
        {
            var school = _repository.GetSchoolById(id);
            if (school == null)
                return NotFound(new { message = $"School with id {id} not found." });

            _repository.DeleteSchool(id);
            return NoContent();
        }
    }
}