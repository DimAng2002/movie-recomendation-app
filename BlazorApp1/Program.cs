using BlazorApp1.Components;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.WebHost.UseUrls("http://localhost:5101", "https://localhost:7210");
var app = builder.Build();

app.MapControllers();

app.UseHttpsRedirection();


app.Run();
