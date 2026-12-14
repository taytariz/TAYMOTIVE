using System.Security.Claims;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using TaymotiveWeb.Components;
using TaymotiveController.Controllers;
using TaymotiveController.Data;

var builder = WebApplication.CreateBuilder(args);

// Configuracion de Blazor.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Conexion con MySQL.
builder.Services.AddScoped<DatabaseConnection>();

// Repositorios.
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ITrainerRepository, TrainerRepository>();
builder.Services.AddScoped<IRoutineRepository, RoutineRepository>();
builder.Services.AddScoped<IMeasurementRepository, MeasurementRepository>();
builder.Services.AddScoped<IVisitRepository, VisitRepository>();
builder.Services.AddScoped<IFitnessGoalRepository, FitnessGoalRepository>();
builder.Services.AddScoped<IBadgeRepository, BadgeRepository>();
builder.Services.AddScoped<IRoutineProgressRepository, RoutineProgressRepository>();

// Controladores.
builder.Services.AddScoped<LoginController>();
builder.Services.AddScoped<UsersController>();
builder.Services.AddScoped<TrainersController>();
builder.Services.AddScoped<RoutinesController>();
builder.Services.AddScoped<MeasurementsController>();
builder.Services.AddScoped<VisitsController>();
builder.Services.AddScoped<FitnessGoalsController>();
builder.Services.AddScoped<BadgesController>();
builder.Services.AddScoped<RoutineProgressController>();
builder.Services.AddScoped<ProfileController>();
builder.Services.AddScoped<ReportsController>();
builder.Services.AddScoped<BadgeRulesController>();
builder.Services.AddScoped<NotificationsController>();

// Autenticacion mediante cookies.
builder.Services
    .AddAuthentication(
        CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/login";
        options.AccessDeniedPath = "/acceso-denegado";

        options.Cookie.Name = "Taymotive.Auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;

        options.ExpireTimeSpan = TimeSpan.FromHours(2);
        options.SlidingExpiration = true;

        // Verificar que la cuenta continue activa.
        options.Events.OnValidatePrincipal = async context =>
        {
            string? id = context.Principal?
                .FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(id, out int userId))
            {
                context.RejectPrincipal();

                await context.HttpContext.SignOutAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme);

                return;
            }

            var repository = context.HttpContext.RequestServices
                .GetRequiredService<IUserRepository>();

            var user = repository.GetUserById(userId);

            string? role = context.Principal?
                .FindFirstValue(ClaimTypes.Role);

            if (user == null ||
                !user.IsActive ||
                user.Role != role)
            {
                context.RejectPrincipal();

                await context.HttpContext.SignOutAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme);
            }
        };
    });

// Autorizacion por roles.
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy =>
        policy.RequireRole("Admin"));

    options.AddPolicy("UserOnly", policy =>
        policy.RequireRole("User"));

    options.AddPolicy("PaymentAdminOnly", policy =>
        policy.RequireRole("PaymentAdmin"));

    options.AddPolicy("TrainerOnly", policy =>
        policy.RequireRole("Trainer"));
});

builder.Services.AddCascadingAuthenticationState();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler(
        "/Error",
        createScopeForErrors: true);

    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();

app.MapStaticAssets();

// Inicio de sesion.
app.MapPost("/auth/login", async (
    HttpContext context,
    LoginController loginController,
    IAntiforgery antiforgery) =>
{
    if (!await antiforgery.IsRequestValidAsync(context))
    {
        return Results.BadRequest(
            "Solicitud no valida.");
    }

    var form = await context.Request.ReadFormAsync();

    string username = form["username"].ToString().Trim();
    string password = form["password"].ToString();

    if (string.IsNullOrWhiteSpace(username) ||
        string.IsNullOrWhiteSpace(password) ||
        username.Length > 100 ||
        password.Length > 512)
    {
        return Results.Redirect("/login?error=1");
    }

    bool valid = loginController.ValidateUser(
        username,
        password);

    var user = loginController.CurrentUser;

    if (!valid ||
        user == null ||
        !user.IsActive)
    {
        return Results.Redirect("/login?error=1");
    }

    if (user.Role != "Admin" &&
        user.Role != "User" &&
        user.Role != "PaymentAdmin" &&
        user.Role != "Trainer")
    {
        return Results.Redirect("/login?error=1");
    }

    var claims = new List<Claim>
    {
        new Claim(
            ClaimTypes.NameIdentifier,
            user.Id.ToString()),

        new Claim(
            ClaimTypes.Name,
            user.Name),

        new Claim(
            ClaimTypes.Role,
            user.Role)
    };

    var identity = new ClaimsIdentity(
        claims,
        CookieAuthenticationDefaults.AuthenticationScheme);

    var principal = new ClaimsPrincipal(identity);

    await context.SignInAsync(
        CookieAuthenticationDefaults.AuthenticationScheme,
        principal,
        new AuthenticationProperties
        {
            IsPersistent = false
        });

    return Results.Redirect("/");
})
.AllowAnonymous();

// Cerrar sesion.
app.MapPost("/auth/logout", async (
    HttpContext context,
    IAntiforgery antiforgery) =>
{
    if (!await antiforgery.IsRequestValidAsync(context))
    {
        return Results.BadRequest(
            "Solicitud no valida.");
    }

    await context.SignOutAsync(
        CookieAuthenticationDefaults.AuthenticationScheme);

    return Results.Redirect("/login");
})
.RequireAuthorization();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();