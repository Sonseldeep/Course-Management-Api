using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using University.Api.Data;
using University.Api.Repositories.Implementations;
using University.Api.Repositories.Interfaces;
using University.Api.Validators;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers();


builder.Services.AddOpenApi();

// paxi add gareko swagger ko laagi 
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<UniversityDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});
builder.Services.AddScoped<IStudentRepository, StudentRepository>();
builder.Services.AddScoped<ICourseRepository,CourseRepository>();

builder.Services.AddScoped<IEnrollmentRepository, EnrollmentRepository>();

builder.Services.AddValidatorsFromAssemblyContaining<StudentValidator >();
builder.Services.AddFluentValidationAutoValidation();
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    // scalar ko laagi add gareko
    app.MapScalarApiReference();
    
    // paxi add gareko swagger ko laagi
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();