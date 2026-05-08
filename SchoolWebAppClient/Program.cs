var builder = WebApplication.CreateBuilder(args);

// ── Services ───────────────────────────────────────────────────────────────

builder.Services.AddControllersWithViews();

// Register a named HttpClient for our API
// ⚠️ Replace the port number with YOUR actual SchoolAPI HTTPS port
// (Check it in SchoolAPI's Properties/launchSettings.json → "applicationUrl")
builder.Services.AddHttpClient("SchoolAPIClient", client =>
{
    client.BaseAddress = new Uri("https://localhost:7048/"); // ← update your port
});

// ──────────────────────────────────────────────────────────────────────────

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

// Set SchoolClient as the default starting action
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=SchoolClient}/{action=GetAllSchools}/{id?}");

app.Run();