var builder = WebApplication.CreateBuilder(args);

// Register AutomationBE.DatabaseService using connection string from configuration.
builder.Services.AddSingleton<AutomationBE.DatabaseService>(sp =>
{
    var conn = builder.Configuration.GetConnectionString("MariaDB");
    return new AutomationBE.DatabaseService(conn);
});

// Register controllers and authorization
builder.Services.AddControllers();
builder.Services.AddAuthorization();

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
