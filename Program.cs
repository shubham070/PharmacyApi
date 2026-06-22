using PharmacyApi.Services;

var builder = WebApplication.CreateBuilder(args);

// Register JSON-backed repository
builder.Services.AddSingleton<JsonMedicineRepository>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

// Development-time tools can be added here if desired.

app.MapControllers();

app.Run();

