using CitasApp.Components;
using BibliotecaClases.Data;
using Microsoft.EntityFrameworkCore;
using CitasApp.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<ProfesionalService>();
builder.Services.AddScoped<EspecialidadService>();
builder.Services.AddScoped<PacienteService>();
builder.Services.AddScoped<EstadoCitaService>();
builder.Services.AddScoped<HorarioService>();
builder.Services.AddScoped<CitaService>();

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseAntiforgery();
app.MapStaticAssets();
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
app.Run();
