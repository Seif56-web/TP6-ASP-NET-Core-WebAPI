using Microsoft.EntityFrameworkCore;
using SchoolAPI.Models;
using SchoolAPI.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<SchoolDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("SchoolConnection")));

builder.Services.AddAutoMapper(typeof(Program));

// Register the repository: when someone asks for IUniversityRepository,
// provide SchoolRepository. "Scoped" = one instance per HTTP request.
builder.Services.AddScoped<IUniversityRepository, SchoolRepository>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();