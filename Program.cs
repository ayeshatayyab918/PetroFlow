
using Petroflow.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using Petroflow.Models;
using Petroflow.Services;

var builder = WebApplication.CreateBuilder(args);

// ==========================================
// DATABASE
// ==========================================

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// ==========================================
// IDENTITY CONFIGURATION
// ==========================================

builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.User.RequireUniqueEmail = true;

    // Email verification required before login
    options.SignIn.RequireConfirmedEmail = true;

    // Password requirements
    options.Password.RequiredLength = 8;
    options.Password.RequireDigit = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireNonAlphanumeric = true;

    // Account lockout
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.DefaultLockoutTimeSpan =
        TimeSpan.FromMinutes(10);

    options.Lockout.AllowedForNewUsers = true;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

// ==========================================
// AUTHENTICATION COOKIE
// ==========================================

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Login";
    options.AccessDeniedPath = "/Login";

    options.Cookie.Name = "Petroflow.Auth";
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    options.Cookie.SameSite = SameSiteMode.Lax;

    options.ExpireTimeSpan = TimeSpan.FromHours(8);
    options.SlidingExpiration = true;
});

// ==========================================
// AUTHORIZATION
// ==========================================

builder.Services.AddAuthorization();

builder.Services.AddCascadingAuthenticationState();

// ==========================================
// EMAIL SERVICES
// ==========================================

builder.Services.Configure<EmailSettings>(
    builder.Configuration.GetSection("Email"));

builder.Services.AddScoped<IEmailSender, GmailEmailSender>();

builder.Services.AddScoped<EmailVerificationService>();

// ==========================================
// RAZOR PAGES
// ==========================================

builder.Services.AddRazorPages();

// ==========================================
// BLAZOR
// ==========================================

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// ==========================================
// APPLICATION SERVICES
// ==========================================

builder.Services.AddScoped<Database>();

builder.Services.AddScoped<SupplierService>();
builder.Services.AddScoped<ProcurementService>();
builder.Services.AddScoped<ShipmentService>();
builder.Services.AddScoped<RefineryService>();
builder.Services.AddScoped<ProductionBatchService>();
builder.Services.AddScoped<InventoryService>();
builder.Services.AddScoped<CustomerService>();
builder.Services.AddScoped<DistributionService>();
builder.Services.AddScoped<DashboardService>();
builder.Services.AddScoped<ReportsService>();

// ==========================================
// BUILD APPLICATION
// ==========================================

var app = builder.Build();

// ==========================================
// ERROR HANDLING
// ==========================================

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

// ==========================================
// MIDDLEWARE
// ==========================================

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseAuthentication();

app.UseAuthorization();

app.UseAntiforgery();

// ==========================================
// APPLICATION ROUTES
// ==========================================

app.MapRazorPages();

app.MapRazorComponents<Petroflow.Components.App>()
    .AddInteractiveServerRenderMode();

// ==========================================
// RUN APPLICATION
// ==========================================

app.Run();
