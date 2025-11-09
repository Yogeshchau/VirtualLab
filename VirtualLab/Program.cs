using Microsoft.EntityFrameworkCore;
using VirtualLab._2__Service.Interface;
using VirtualLab._2__Service.Services;
using VirtualLab._4__Repository.Interfaces;
using VirtualLab._5__Infrastructure.Context;
using VirtualLab._5__Infrastructure.Repository;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp",
        policy =>
        {
            policy.AllowAnyOrigin()
                  .AllowAnyMethod()
                  .AllowAnyHeader();
        });
});



  // add this line.
builder.Services.AddScoped<ILabRepository, LabRepository>();
builder.Services.AddScoped<ILab, LabService>();
builder.Services.AddScoped<IAttemptandProgressRepository, AttemptandProgressRepository>();
builder.Services.AddScoped<IAttemptandProgress, AttemptandProgressServices>();



var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("AllowReactApp");

app.UseAuthorization();

app.MapControllers();

app.Run();


