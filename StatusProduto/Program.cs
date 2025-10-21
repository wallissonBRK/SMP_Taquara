using StatusProduto.Common.Extensions;

var builder = WebApplication.CreateBuilder(args);
builder
    .AddArchitectures()
    .AddServices()
    .AddToken();

var app = builder.Build();

app.UseArchitectures();
app.MapEndpoints();

app.Run();
