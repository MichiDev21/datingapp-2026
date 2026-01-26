using System.Text;
using API.Data;
using API.Helpers;
using API.interfaces;
using API.Interfaces;
using API.Middleware;
using API.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);



// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddDbContext<AppDbContext>(opt =>
{
    opt.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection"));
});

builder.Services.AddCors(); // Aggiunta del cors 
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IPhotoService, PhotoService>();
builder.Services.AddScoped<IMemberRepository, MemberRepository>();
builder.Services.AddScoped<IMessageRepository, MessageRepository>();
builder.Services.AddScoped<ILikesRepository, LikesRepository>();
builder.Services.AddScoped<LogUserActivity>();
builder.Services.Configure<CloudinarySetting>(builder.Configuration
    .GetSection("CloudinarySettings"));
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme) //servizio per l'autenticazione e le opzioni per la convalida del token
.AddJwtBearer(options =>
{
    var tokenKey = builder.Configuration["TokenKey"] 
        ?? throw new Exception("Token key not found - Program.cs");
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(tokenKey)),
        ValidateIssuer = false,
        ValidateAudience = false
    
    };

});


var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseMiddleware<ExceptionMiddleware>();
app.UseCors(x => x.AllowAnyHeader().AllowAnyMethod().AllowCredentials()
.WithOrigins("http://localhost:4200", "https://localhost:4200")); 


//Qui inseriamo il Middleware
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

using var scope = app.Services.CreateScope(); //crea un  contenitore  temporaneo in  cui  puoi ottenere  servizi  con durata  “scoped”,  assicurandoti che  vengano  creati e  poi  eliminati correttamente.
var services = scope.ServiceProvider;
try
{
    var context = services.GetRequiredService<AppDbContext>();//Prendi  dal contenitore  dei  servizi l’oggetto  che  serve per  accedere  al database
    await context.Database.MigrateAsync(); //Guarda le  modifiche  che ho  fatto  al modello  dei  dati,Se  il database  non  è aggiornato,  aggiornalo  adesso
    await Seed.SeedUsers(context);

}
catch (Exception ex)
{
    var logger = services.GetRequiredService<ILogger<Program>>();
    logger.LogError(ex, "An error occured during migration");
}

app.Run();
