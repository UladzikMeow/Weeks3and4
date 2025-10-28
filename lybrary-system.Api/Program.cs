using lybrary_system.Application.Interfaces.Repository;
using lybrary_system.Infrastructure.Data;
using lybrary_system.Repositories.Implementation.EfImplementation;
using lybrary_system.Application.Services.Implementation;
using Microsoft.AspNetCore.Http.Json;
using System.Text.Json.Serialization;
using lybrary_system.Application.Dto.Books;
using lybrary_system.Application.Validation;
using lybrary_system.Application.Dto.Authors;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<JsonOptions>(options =>
{
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

// Add services to the container.
builder.Services.AddControllers();

//Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.UseInlineDefinitionsForEnums();
});

//Context
builder.Services.AddDbContext<AppDbContext>(option =>
    option.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));


//Services
builder.Services.AddScoped<AuthorService, AuthorService>();
builder.Services.AddScoped<BookService, BookService>();

//Repositories
builder.Services.AddScoped<IAuthorRepository, AuthorRepository>();
builder.Services.AddScoped<IBookRepository, BookRepository>();

//Validation
builder.Services.AddSingleton<IValidator<CreateBookDto>, BookValidator>();
builder.Services.AddSingleton<IValidator<CreateAuthorDto>, AuthorValidator>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    DbInitializer.Seed(context);
}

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