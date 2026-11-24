using Eventos.Data.Inyecciones;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Google;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration
    .GetConnectionString("EventosWebContext")
    ?? throw new InvalidOperationException(
        "Connection string 'EventosWebContext' not found."
    );

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme =
        CookieAuthenticationDefaults.AuthenticationScheme;

    options.DefaultChallengeScheme =
        GoogleDefaults.AuthenticationScheme;
})
.AddCookie()
.AddGoogle(GoogleDefaults.AuthenticationScheme, options =>
{
    options.ClientId =
        builder.Configuration.GetSection("GoogleKeys:ClientId").Value!;

    options.ClientSecret =
        builder.Configuration.GetSection("GoogleKeys:ClientSecret").Value!;
});

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("Eventos.Crear",
        policy => policy.RequireClaim("Permiso", "Eventos.Crear"));

    options.AddPolicy("Eventos.Editar",
        policy => policy.RequireClaim("Permiso", "Eventos.Editar"));

    options.AddPolicy("Eventos.Eliminar",
        policy => policy.RequireClaim("Permiso", "Eventos.Eliminar"));

    options.AddPolicy("Eventos.Leer",
        policy => policy.RequireClaim("Permiso", "Eventos.Leer"));
});

builder.Services.AddDataAccess(connectionString);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

// Primero autenticación
app.UseAuthentication();

// Después autorización
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
);

app.Run();