using lybrary_system.Dto.Authors;
using lybrary_system.Dto.Books;
using lybrary_system.Models;
using lybrary_system.Repositories.Implementation.ListImplementation;
using lybrary_system.Repositories.Interfaces;
using lybrary_system.Services.Implementation;
using lybrary_system.Services.Interfaces;
using lybrary_system.Validation;

var builder = WebApplication.CreateBuilder(args);

//Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


// Add services to the container.

builder.Services.AddControllers();

//Services
builder.Services.AddScoped<IAuthorService, AuthorService>();
builder.Services.AddScoped<IBookService, BookService>();

//Repositories
builder.Services.AddSingleton<IAuthorRepository, ListAuthorRepository>();
builder.Services.AddSingleton<IBookRepository, ListBookRepository>();

//Validatin
builder.Services.AddSingleton<IValidator<CreateBookDto>, BookValidator>();
builder.Services.AddSingleton<IValidator<CreateAuthorDto>, AuthorValidator>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
