using System.Reflection;
using EventManager.Middlewares;
using EventManager.Services.Events;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddProblemDetails();
builder.Services.AddControllers();
builder.Services.AddSwaggerGen(options =>
{
    // Путь к XML-файлу с документацией
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    options.IncludeXmlComments(xmlPath);
});

builder.Services.AddScoped<IEventService, EventService>();
builder.Services.AddScoped<IEventStorage, StaticEventStorage>();

var app = builder.Build();

app.UseMiddleware<GlobalExceptionHandlingMiddleware>();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    // I believe that documentation for a public API should be accessible;
    // however, as I currently view this application as one being developed entirely by myself,
    // I don’t see a need to make the documentation available in the production environment.
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

app.Run();