
using WebApplication1;

var builder = WebApplication.CreateBuilder(args);
// Add services to the container.

Console.WriteLine("Starting application...");

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<MongoDBService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.Urls.Add("http://0.0.0.0:5000"); // 0.0.0.0 = all interfaces
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
