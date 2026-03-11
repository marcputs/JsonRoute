using JsonRoute;
using Samples.MinimalWebApi.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRouting();
builder.Services.AddJsonHeaderMatching();

var app = builder.Build();

app.UseRouting();
app.AddMyCustomDatasource();
app.UseEndpoints(_ => { });

app.Run();