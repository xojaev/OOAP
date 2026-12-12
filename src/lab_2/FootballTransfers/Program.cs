using System.Text.Json.Serialization;
using FootballTransfers;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers().AddJsonOptions(options =>
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddSingleton<DemoData>();
builder.Services.AddSingleton<TransferRepository, InMemoryTransferRepository>();
builder.Services.AddScoped<TransferService>();

var app = builder.Build();
app.MapControllers();
app.Run();
