using Microsoft.AspNetCore.Mvc;
using SchoolWebAppClient.Models;
using System.Net.Http.Json;

namespace SchoolWebAppClient.Controllers
{
    public class SchoolClientController : Controller
    {
        private readonly HttpClient _client;

        public SchoolClientController(IHttpClientFactory httpClientFactory)
        {
            _client = httpClientFactory.CreateClient("SchoolAPIClient");
        }

        public async Task<IActionResult> GetAllSchools()
        {
            // Now consuming SchoolsRepoController (Part 4)
            HttpResponseMessage response = await _client
                .GetAsync("api/schoolsrepo/get-all-schools");

            if (response.IsSuccessStatusCode)
            {
                var schools = await response.Content
                    .ReadFromJsonAsync<IEnumerable<SchoolClient>>();
                return View(schools);
            }

            return View(new List<SchoolClient>());
        }

        public async Task<IActionResult> GetSchoolById(int id)
        {
            HttpResponseMessage response = await _client
                .GetAsync($"api/schoolsrepo/get-school-by-id/{id}");

            if (response.IsSuccessStatusCode)
            {
                var school = await response.Content
                    .ReadFromJsonAsync<SchoolClient>();
                return View(school);
            }

            return NotFound();
        }

        public async Task<IActionResult> GetSchoolByName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return View(new List<SchoolClient>());

            HttpResponseMessage response = await _client
                .GetAsync($"api/schoolsrepo/search-by-name?name={name}");

            if (response.IsSuccessStatusCode)
            {
                var schools = await response.Content
                    .ReadFromJsonAsync<IEnumerable<SchoolClient>>();
                return View(schools);
            }

            return View(new List<SchoolClient>());
        }

        [HttpGet]
        public IActionResult CreateSchool()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateSchool(SchoolClient school)
        {
            HttpResponseMessage response = await _client
                .PostAsJsonAsync("api/schoolsrepo/create-school", school);

            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(GetAllSchools));

            return View(school);
        }

        [HttpGet]
        public async Task<IActionResult> EditSchool(int id)
        {
            HttpResponseMessage response = await _client
                .GetAsync($"api/schoolsrepo/get-school-by-id/{id}");

            if (response.IsSuccessStatusCode)
            {
                var school = await response.Content
                    .ReadFromJsonAsync<SchoolClient>();
                return View(school);
            }

            return NotFound();
        }

        [HttpPost]
        public async Task<IActionResult> EditSchool(SchoolClient school)
        {
            HttpResponseMessage response = await _client
                .PutAsJsonAsync($"api/schoolsrepo/edit-school/{school.Id}", school);

            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(GetAllSchools));

            return View(school);
        }

        [HttpGet]
        public async Task<IActionResult> DeleteSchool(int id)
        {
            HttpResponseMessage response = await _client
                .GetAsync($"api/schoolsrepo/get-school-by-id/{id}");

            if (response.IsSuccessStatusCode)
            {
                var school = await response.Content
                    .ReadFromJsonAsync<SchoolClient>();
                return View(school);
            }

            return NotFound();
        }

        [HttpPost]
        public async Task<IActionResult> DeleteSchool(SchoolClient school)
        {
            HttpResponseMessage response = await _client
                .DeleteAsync($"api/schoolsrepo/delete-school/{school.Id}");

            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(GetAllSchools));

            return View(school);
        }
    }
}