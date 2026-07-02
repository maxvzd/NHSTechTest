using API.Services;
using API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy
            .AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader();
    });
});

builder.Services.AddDbContext<DatabaseContext>(opt =>
{
    var dbFileName = builder.Configuration.GetConnectionString("DefaultConnection");
    var dbPath = Path.Combine(builder.Environment.ContentRootPath, dbFileName);
    opt.UseSqlite($"Data Source={dbPath}");
});

builder.Services.AddScoped<IPatientRepository, PatientRepository>();
builder.Services.AddScoped<IPatientService, PatientService>();

var app = builder.Build();
app.UseCors();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapGet("/patient", async (int id, IPatientService patientService) =>
{
    var result = await patientService.GetPatientAsync(id);
    if(result.Success) return Results.Ok(result);
    return result.Error switch
    {
        ResultError.None => Results.Ok(result.Data),
        ResultError.NotFound => Results.NotFound(result.ErrorMessage),
        _ => Results.Problem(result.ErrorMessage)
    };
}).WithName("GetPatient");

app.Run();