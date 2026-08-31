using Microsoft.EntityFrameworkCore;
using Proj_Dima.Api.Data;
using Proj_Dima.Api.Endpoints;
using Proj_Dima.Api.Handlers;
using Proj_Dima.Core.Handlers;
using Proj_Dima.Core.Models;
using Proj_Dima.Core.Requests.Categories;
using Proj_Dima.Core.Responses;

var builder = WebApplication.CreateBuilder(args);
var cnnStr = builder.Configuration.GetConnectionString("DefaultConnection") ?? string.Empty;

builder.Services.AddDbContext<AppDbContext>(x =>
{
    x.UseSqlServer(cnnStr);
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(x =>
{
    x.CustomSchemaIds(n => n.FullName);
});
builder.Services.AddTransient<ICategoryHandler, CategoryHandler>();

var app = builder.Build();


app.UseSwagger();
app.UseSwaggerUI();

app.MapGet("/", () => new { message = "OK" });
app.MapEndpoints();

app.Run();

