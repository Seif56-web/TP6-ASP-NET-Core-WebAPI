using Microsoft.EntityFrameworkCore;
using SchoolAPI.Models;

namespace SchoolAPI.Repositories
{
    public class SchoolRepository : IUniversityRepository
    {
        private readonly SchoolDbContext _context;

        // DbContext is injected — the DI container provides the same scoped instance
        public SchoolRepository(SchoolDbContext context)
        {
            _context = context;
        }

        public IEnumerable<School> GetSchools()
        {
            return _context.Schools.ToList();
        }

        public School GetSchoolById(int id)
        {
            // FindAsync is better for single-key lookups (uses EF's identity map cache)
            var school = _context.Schools.Find(id);
            return school!; // Caller checks for null
        }

        public IEnumerable<School> GetSchoolsByName(string name)
        {
            return _context.Schools
                .Where(s => s.Name.Contains(name))
                .ToList();
        }

        public void AddSchool(School school)
        {
            _context.Schools.Add(school);
            _context.SaveChanges();
        }

        public void UpdateSchool(School school)
        {
            _context.Entry(school).State = EntityState.Modified;
            _context.SaveChanges();
        }

        public void DeleteSchool(int id)
        {
            var school = _context.Schools.Find(id);
            if (school != null)
            {
                _context.Schools.Remove(school);
                _context.SaveChanges();
            }
        }
    }
}