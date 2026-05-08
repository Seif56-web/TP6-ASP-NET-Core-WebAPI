namespace SchoolAPI.DTOs
{
    public class SchoolDto
    {
        public string Name { get; set; } = string.Empty;

        // City is not in School model — we'll map it from the Name field
        // or leave it as a standalone field that can be set manually.
        // For this TP, we map City from Sections as a demonstration.
        public string City { get; set; } = string.Empty;

        public double Rating { get; set; }
    }
}