using GatewayAPI.Clients;

var builder = WebApplication.CreateBuilder(args);

// Add controllers
builder.Services.AddControllers();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// HttpClient
builder.Services.AddHttpClient<JsonPlaceholderClient>(client =>
{
    // Временно без https
    client.BaseAddress = new Uri("http://jsonplaceholder.typicode.com/");
    client.Timeout = TimeSpan.FromSeconds(30);
});

var app = builder.Build();

// Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseRouting();

app.UseHttpsRedirection();

app.UseAuthorization();

// Map controllers (ОБЯЗАТЕЛЬНО ПОСЛЕ UseRouting)
app.MapControllers();

app.Run();