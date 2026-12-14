using Luna.Repositories;
using Luna.Services;
using static Luna.Repositories.IMoonRepository;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers();
builder.Services.AddSingleton<IMoonRepository, InMemoryMoonRepository>();
builder.Services.AddScoped<IMoonService, MoonService>();

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();
app.MapControllers();

app.Run();