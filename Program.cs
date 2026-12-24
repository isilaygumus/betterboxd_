using betterboxd_web.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using betterboxd_web.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.OpenApi;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using betterboxd_web.Models;

AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages(options =>
{
    options.Conventions.AuthorizeFolder("/Admin", "AdminOnly");
    options.Conventions.AuthorizePage("/Profil");
    options.Conventions.AuthorizePage("/ProfilDuzenle");
});

builder.Services.AddControllers();
builder.Services.AddHttpClient<TmdbService>(client =>
{
    client.BaseAddress = new Uri("https://api.themoviedb.org/3/");
    client.Timeout = TimeSpan.FromSeconds(15);
});
builder.Services.AddScoped<MovieImportService>();
builder.Services.AddScoped<WatchlistService>();
builder.Services.AddScoped<FavoriteService>();
builder.Services.AddScoped<WatchedService>();
builder.Services.AddScoped<ListService>();
builder.Services.AddScoped<CuratedListService>();
builder.Services.AddScoped<AccountService>();
builder.Services.AddScoped<PhotoService>();
builder.Services.AddScoped<ReviewService>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.AddSecurityDefinition("bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = ""
    });
    c.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("bearer", document)] = []
    });
});
// Veritabanı bağlantısı (bağlantı cümlesi appsettings.json içinde)
builder.Services.AddDbContext<BetterboxdContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("BetterboxdContext")));

builder.Services.AddDefaultIdentity<IdentityUser>(options =>

{
    options.SignIn.RequireConfirmedAccount = false;
    options.User.RequireUniqueEmail = true;
})
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<BetterboxdContext>()
    .AddErrorDescriber<betterboxd_web.Helpers.TurkishIdentityErrorDescriber>();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Index";
});

var jwt = builder.Configuration.GetSection("Jwt");
var jwtKey = jwt["Key"];
if (string.IsNullOrWhiteSpace(jwtKey) || jwtKey.Length < 32)
    throw new InvalidOperationException();
builder.Services.AddAuthentication()
        .AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
         {
             options.TokenValidationParameters = new TokenValidationParameters
             {
                 ValidateIssuer = true,
                 ValidateAudience = true,
                 ValidateLifetime = true,
                 ValidateIssuerSigningKey = true,
                 ValidIssuer = jwt["Issuer"],
                 ValidAudience = jwt["Audience"],
                 IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
                 ClockSkew = TimeSpan.FromMinutes(1)
             };
         });

builder.Services.AddAuthorizationBuilder()
    .AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"))  
    .AddPolicy("ApiAdmin", p => p
        .AddAuthenticationSchemes(JwtBearerDefaults.AuthenticationScheme)
        .RequireRole("Admin"))                                      
    .AddPolicy("ApiUser", p => p
        .AddAuthenticationSchemes(JwtBearerDefaults.AuthenticationScheme)
        .RequireAuthenticatedUser());

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
    var config = scope.ServiceProvider.GetRequiredService<IConfiguration>();

    var roles = new[] { "Admin", "User" };

    foreach(var  role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
            await roleManager.CreateAsync(new IdentityRole(role));
    }

    var adminEmail = config["SeedAdmin:Email"]!;
    var adminPassword = config["SeedAdmin:Password"]!;

    var admin = await userManager.FindByEmailAsync(adminEmail);

    if (admin == null)
    {
        admin = new IdentityUser { UserName = adminEmail, Email = adminEmail, EmailConfirmed = true };
        var result = await userManager.CreateAsync(admin, adminPassword);

        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(admin, "Admin");
        }
        else
        {
            Console.WriteLine("seed hata: " + string.Join(" | ", result.Errors.Select(e => e.Description)));
        }
    }


}

// Veritabanında film yoksa TMDB'den otomatik çek
using (var scope = app.Services.CreateScope())
{
    try
    {
        var db = scope.ServiceProvider.GetRequiredService<BetterboxdContext>();
        if (!await db.Movies.AnyAsync())
        {
            var importer = scope.ServiceProvider.GetRequiredService<MovieImportService>();
            var (added, _) = await importer.ImportPopularAsync(3);
            app.Logger.LogInformation("TMDB'den {Count} film aktarıldı.", added);
        }
    }
    catch (Exception ex)
    {
        // TMDB anahtarı yoksa ya da internet kapalıysa uygulama yine açılsın
        app.Logger.LogWarning(ex, "Filmler TMDB'den otomatik aktarılamadı.");
    }
}

// Lists sayfasındaki hazır listelerin filmleri: eksik olanları TMDB'den ekle
using (var scope = app.Services.CreateScope())
{
    try
    {
        await CuratedSeed.EnsureAsync(
            scope.ServiceProvider.GetRequiredService<BetterboxdContext>(),
            scope.ServiceProvider.GetRequiredService<MovieImportService>(),
            app.Logger);
    }
    catch (Exception ex)
    {
        app.Logger.LogWarning(ex, "Hazır liste filmleri TMDB'den aktarılamadı.");
    }
}


// Hata yönetimi: API'ye JSON, sayfalara Türkçe hata sayfası
app.UseWhen(ctx => ctx.Request.Path.StartsWithSegments("/api"), api =>
    api.UseExceptionHandler(errorApp => errorApp.Run(async ctx =>
    {
        ctx.Response.StatusCode = StatusCodes.Status500InternalServerError;
        await ctx.Response.WriteAsJsonAsync(new
        {
            error = "Sunucuda beklenmeyen bir hata oluştu. Lütfen daha sonra tekrar deneyin."
        });
    })));

app.UseWhen(ctx => !ctx.Request.Path.StartsWithSegments("/api"), pages =>
{
    pages.UseExceptionHandler("/Error");
    pages.UseStatusCodePagesWithReExecute("/Error", "?code={0}");
});

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();
app.MapControllers();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.Run();
