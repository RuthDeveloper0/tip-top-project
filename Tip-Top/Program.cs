using BLL.Services;
using DAL;
using Microsoft.EntityFrameworkCore;
using Tip_Top.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ?????? ?????? ????? ?????? ?????? ConnectionStrings__DefaultConnection
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "??? ????? ?????? ConnectionStrings__DefaultConnection");

builder.Services.AddDbContext<TipTopDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddBllServices();

// CORS ל-React (שנה פורט לפי הצורך: 3000 ל-CRA, 5173 ל-Vite)
builder.Services.AddCors(options =>
{
    options.AddPolicy("ReactApp", policy =>
        policy.WithOrigins("http://localhost:3000", "http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod());
});

var app = builder.Build();

app.UseMiddleware<ExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseCors("ReactApp");
app.UseAuthorization();
app.MapControllers();

app.Run();