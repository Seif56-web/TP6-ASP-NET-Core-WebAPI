using SchoolAPI.Models;

namespace SchoolAPI.Repositories
{
    public interface IUniversityRepository
    {
        // Read operations
        IEnumerable<School> GetSchools();
        School GetSchoolById(int id);
        IEnumerable<School> GetSchoolsByName(string name);

        // Write operations
        void AddSchool(School school);
        void UpdateSchool(School school);
        void DeleteSchool(int id);
    }
}