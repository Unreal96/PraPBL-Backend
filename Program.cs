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
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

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
                Email = "admin@gmail.com",
                PasswordHash = HashPassword("admin123"),
                FullName = "Rio Septianda",
                Role = "Admin"
            },
            new RoomBookingSystem.Models.User
            {
                Email = "mira@gmail.com",
                PasswordHash = HashPassword("12345678"),
                FullName = "Amirah Tsabitha",
                Role = "User"
            },
            new RoomBookingSystem.Models.User
            {
                Email = "rio@gmail.com",
                PasswordHash = HashPassword("Qq12092005"),
                FullName = "Rio Septianda",
                Role = "User"
            },
            new RoomBookingSystem.Models.User
            {
                Email = "aji@gmail.com",
                PasswordHash = HashPassword("12345678"),
                FullName = "Aji Pamungkas",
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
                Name = "Auditorium",
                Description = "Ruang auditorium besar untuk presentasi, seminar, dan acara penting",
                Capacity = 300,
                Location = "Gedung Pasca Sarjana",
                Facilities = "Projektor, AC, WiFi, Stage",
                IsAvailable = true
            },
            new RoomBookingSystem.Models.Room
            {
                Name = "Lab Jaringan",
                Description = "Laboratorium jaringan komputer untuk praktikum dan pembelajaran networking",
                Capacity = 40,
                Location = "Gedung D4, Lantai 3",
                Facilities = "AC, Komputer, Server, LAN, WiFi, Whiteboard",
                IsAvailable = true
            },
            new RoomBookingSystem.Models.Room
            {
                Name = "SAW 10.8",
                Description = "Ruang kelas besar untuk kuliah, seminar, dan workshop",
                Capacity = 120,
                Location = "Gedung SAW, Lantai 10",
                Facilities = "Sound System, Projektor, AC, WiFi, Whiteboard",
                IsAvailable = true
            },
            new RoomBookingSystem.Models.Room
            {
                Name = "Lab Agile",
                Description = "Laboratorium Agile untuk praktikum metodologi pengembangan perangkat lunak",
                Capacity = 60,
                Location = "Gedung D4, Lantai 2",
                Facilities = "WiFi, AC, Whiteboard",
                IsAvailable = true
            },
            new RoomBookingSystem.Models.Room
            {
                Name = "Lab Komputer",
                Description = "Laboratorium komputer untuk praktikum pemrograman dan pengolahan data",
                Capacity = 30,
                Location = "Gedung D4, Lantai 2",
                Facilities = "Komputer, Whiteboard, AC, WiFi",
                IsAvailable = true
            },
            new RoomBookingSystem.Models.Room
            {
                Name = "Mini Theatre",
                Description = "Laboratorium multimedia dengan peralatan editing audio dan video",
                Capacity = 25,
                Location = "Gedung B, Lantai 3",
                Facilities = "PC Multimedia, Camera, Mic, AC, WiFi",
                IsAvailable = true
            }
        );
        context.SaveChanges();
    }
    
    // Seed bookings if empty
    if (!context.Bookings.Any())
    {
        var users = context.Users.ToList();
        var rooms = context.Rooms.ToList();
        
        var today = DateTime.UtcNow.Date;
        
        context.Bookings.AddRange(
            // 1. Booking Approved - Amirah - Minggu lalu (sudah lewat)
            new RoomBookingSystem.Models.Booking
            {
                UserId = users.First(u => u.Email == "mira@gmail.com").Id,
                RoomId = rooms.First(r => r.Name == "Auditorium").Id,
                Purpose = "Presentasi Tugas Akhir Kelompok 1",
                StartTime = today.AddDays(-7).AddHours(9),
                EndTime = today.AddDays(-7).AddHours(12),
                Status = "Approved",
                Notes = "Butuh proyektor dan sound system",
                CreatedAt = DateTime.UtcNow.AddDays(-10)
            },
            
            // 2. Booking Approved - Rio - Kemarin (sudah lewat)
            new RoomBookingSystem.Models.Booking
            {
                UserId = users.First(u => u.Email == "rio@gmail.com").Id,
                RoomId = rooms.First(r => r.Name == "Lab Jaringan").Id,
                Purpose = "Praktikum Jaringan Komputer",
                StartTime = today.AddDays(-1).AddHours(13),
                EndTime = today.AddDays(-1).AddHours(16),
                Status = "Approved",
                Notes = "Untuk kelas semester 4",
                CreatedAt = DateTime.UtcNow.AddDays(-5)
            },
            
            // 3. Booking Pending - Aji - Hari ini
            new RoomBookingSystem.Models.Booking
            {
                UserId = users.First(u => u.Email == "aji@gmail.com").Id,
                RoomId = rooms.First(r => r.Name == "Mini Theatre").Id,
                Purpose = "Shooting Video Tugas Multimedia",
                StartTime = today.AddHours(14),
                EndTime = today.AddHours(17),
                Status = "Pending",
                Notes = "Butuh kamera dan tripod",
                CreatedAt = DateTime.UtcNow.AddHours(-3)
            },
            
            // 4. Booking Approved - Amirah - Besok
            new RoomBookingSystem.Models.Booking
            {
                UserId = users.First(u => u.Email == "mira@gmail.com").Id,
                RoomId = rooms.First(r => r.Name == "Lab Komputer").Id,
                Purpose = "Rapat Koordinasi Project Management",
                StartTime = today.AddDays(1).AddHours(10),
                EndTime = today.AddDays(1).AddHours(12),
                Status = "Approved",
                Notes = "Meeting online dengan client",
                CreatedAt = DateTime.UtcNow.AddDays(-2)
            },
            
            // 5. Booking Rejected - Rio - 3 hari lalu (sudah ditolak)
            new RoomBookingSystem.Models.Booking
            {
                UserId = users.First(u => u.Email == "rio@gmail.com").Id,
                RoomId = rooms.First(r => r.Name == "SAW 10.8").Id,
                Purpose = "Acara Gathering Kelas",
                StartTime = today.AddDays(-3).AddHours(18),
                EndTime = today.AddDays(-3).AddHours(21),
                Status = "Rejected",
                Notes = "Gathering mahasiswa angkatan 2024",
                CreatedAt = DateTime.UtcNow.AddDays(-6)
            },
            
            // 6. Booking Pending - Amirah - Minggu depan
            new RoomBookingSystem.Models.Booking
            {
                UserId = users.First(u => u.Email == "mira@gmail.com").Id,
                RoomId = rooms.First(r => r.Name == "Lab Agile").Id,
                Purpose = "Workshop Agile Methodology",
                StartTime = today.AddDays(5).AddHours(9),
                EndTime = today.AddDays(5).AddHours(15),
                Status = "Pending",
                Notes = "Workshop untuk 50 peserta",
                CreatedAt = DateTime.UtcNow.AddHours(-6)
            },
            
            // 7. Booking Approved - Aji - 2 Minggu lagi
            new RoomBookingSystem.Models.Booking
            {
                UserId = users.First(u => u.Email == "aji@gmail.com").Id,
                RoomId = rooms.First(r => r.Name == "Auditorium").Id,
                Purpose = "Seminar Teknologi AI dan Machine Learning",
                StartTime = today.AddDays(14).AddHours(8),
                EndTime = today.AddDays(14).AddHours(16),
                Status = "Approved",
                Notes = "Seminar nasional dengan 200 peserta",
                CreatedAt = DateTime.UtcNow.AddDays(-3)
            },
            
            // 8. Booking Cancelled - Rio - 5 hari lagi (dibatalkan user)
            new RoomBookingSystem.Models.Booking
            {
                UserId = users.First(u => u.Email == "rio@gmail.com").Id,
                RoomId = rooms.First(r => r.Name == "Lab Komputer").Id,
                Purpose = "Diskusi Tugas Kelompok",
                StartTime = today.AddDays(5).AddHours(13),
                EndTime = today.AddDays(5).AddHours(15),
                Status = "Cancelled",
                Notes = "Diskusi kelompok mata kuliah Basis Data",
                CreatedAt = DateTime.UtcNow.AddDays(-4)
            },
            
            // 9. Booking Approved - Aji - 3 hari lagi
            new RoomBookingSystem.Models.Booking
            {
                UserId = users.First(u => u.Email == "aji@gmail.com").Id,
                RoomId = rooms.First(r => r.Name == "Mini Theatre").Id,
                Purpose = "Recording Podcast Teknologi",
                StartTime = today.AddDays(3).AddHours(15),
                EndTime = today.AddDays(3).AddHours(18),
                Status = "Approved",
                Notes = "Recording episode 5 podcast kampus",
                CreatedAt = DateTime.UtcNow.AddDays(-1)
            },
            
            // 10. Booking Pending - Amirah - 10 hari lagi
            new RoomBookingSystem.Models.Booking
            {
                UserId = users.First(u => u.Email == "mira@gmail.com").Id,
                RoomId = rooms.First(r => r.Name == "SAW 10.8").Id,
                Purpose = "Wisuda Mahasiswa Angkatan 2022",
                StartTime = today.AddDays(10).AddHours(8),
                EndTime = today.AddDays(10).AddHours(14),
                Status = "Pending",
                Notes = "Acara wisuda periode Februari 2026",
                CreatedAt = DateTime.UtcNow.AddHours(-12)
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
