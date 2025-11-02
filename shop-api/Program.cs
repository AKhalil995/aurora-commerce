using Microsoft.EntityFrameworkCore;
using ShopApi.Data;
using ShopApi.Endpoints;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDb>(opt =>
    opt.UseSqlite(builder.Configuration.GetConnectionString("db") ?? "Data Source=shop.db"));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

const string cors = "LocalDev";
builder.Services.AddCors(o => o.AddPolicy(cors, p =>
    p.WithOrigins("http://localhost:4200", "http://localhost:4000")
     .AllowAnyHeader()
     .AllowAnyMethod()));

var app = builder.Build();
app.UseCors(cors);

if (app.Environment.IsDevelopment()) { app.UseSwagger(); app.UseSwaggerUI(); }

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDb>();
    await db.Database.MigrateAsync();
    await DataSeeder.SeedAsync(db);
}

app.MapProducts();
app.MapCart();

app.Run();
