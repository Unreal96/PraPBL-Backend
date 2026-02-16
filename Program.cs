using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using RoomBookingSystem.Data;
using RoomBookingSystem.Services;
using System.Text;
using System.Security.Cryptography;

var builder = WebApplication.CreateBuilder(args);

// Configure Kestrel to use different port
builder.WebHost.UseUrls("http://localhost:5001");

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Database
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// JWT Authentication
var jwtKey = builder.Configuration["Jwt:Key"] ?? "YourSuperSecretKeyHere123456789";
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });

// Services
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IRoomService, RoomService>();
builder.Services.AddScoped<IBookingService, BookingService>();

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:3000", "http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

var app = builder.Build();

// Helper method for password hashing (same as AuthService)
string HashPassword(string password)
{
    using var sha256 = SHA256.Create();
    var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
    return Convert.ToBase64String(bytes);
}

// Seed Database with dummy data
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<AppDbContext>();
    
    // Ensure database is created
    context.Database.EnsureCreated();
    
    // Seed users if empty
    if (!context.Users.Any())
    {
        context.Users.AddRange(
            new RoomBookingSystem.Models.User
            {
                Email = "admin@booking.com",
                PasswordHash = HashPassword("admin123"),
                FullName = "Administrator",
                Role = "Admin"
            },
            new RoomBookingSystem.Models.User
            {
                Email = "john@student.com",
                PasswordHash = HashPassword("john123"),
                FullName = "John Doe",
                Role = "User"
            },
            new RoomBookingSystem.Models.User
            {
                Email = "jane@student.com",
                PasswordHash = HashPassword("jane123"),
                FullName = "Jane Smith",
                Role = "User"
            },
            new RoomBookingSystem.Models.User
            {
                Email = "mike@student.com",
                PasswordHash = HashPassword("mike123"),
                FullName = "Mike Johnson",
                Role = "User"
            }
        );
        context.SaveChanges();
    }
    
    // Seed rooms if empty
    if (!context.Rooms.Any())
    {
        context.Rooms.AddRange(
            new RoomBookingSystem.Models.Room
            {
                Name = "Ruang Meeting A",
                Description = "Ruang meeting dengan kapasitas besar, cocok untuk presentasi dan rapat penting",
                Capacity = 50,
                Location = "Gedung A, Lantai 2",
                Facilities = "Projector, AC, Whiteboard, WiFi",
                IsAvailable = true
            },
            new RoomBookingSystem.Models.Room
            {
                Name = "Lab Komputer 1",
                Description = "Laboratorium komputer dengan 40 unit PC, cocok untuk praktikum dan workshop",
                Capacity = 40,
                Location = "Gedung B, Lantai 1",
                Facilities = "40 PC, AC, Projector, WiFi",
                IsAvailable = true
            },
            new RoomBookingSystem.Models.Room
            {
                Name = "Aula Kampus",
                Description = "Aula besar untuk acara seminar, wisuda, dan acara kampus lainnya",
                Capacity = 500,
                Location = "Gedung Utama, Lantai 1",
                Facilities = "Sound System, Projector, AC, Stage, WiFi",
                IsAvailable = true
            },
            new RoomBookingSystem.Models.Room
            {
                Name = "Ruang Seminar B",
                Description = "Ruang seminar berkapasitas sedang dengan fasilitas lengkap",
                Capacity = 100,
                Location = "Gedung C, Lantai 3",
                Facilities = "Projector, Sound System, AC, WiFi",
                IsAvailable = true
            },
            new RoomBookingSystem.Models.Room
            {
                Name = "Ruang Diskusi",
                Description = "Ruang diskusi kecil untuk meeting tim atau bimbingan kelompok",
                Capacity = 15,
                Location = "Gedung A, Lantai 1",
                Facilities = "Whiteboard, AC, TV, WiFi",
                IsAvailable = true
            },
            new RoomBookingSystem.Models.Room
            {
                Name = "Lab Multimedia",
                Description = "Laboratorium multimedia dengan peralatan editing audio dan video",
                Capacity = 25,
                Location = "Gedung B, Lantai 3",
                Facilities = "PC Multimedia, Camera, Mic, AC, WiFi",
                IsAvailable = true
            }
        );
        context.SaveChanges();
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowFrontend");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
