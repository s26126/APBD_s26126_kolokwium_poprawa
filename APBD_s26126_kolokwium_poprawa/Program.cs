using Microsoft.EntityFrameworkCore;
using APBD_s26126_kolokwium_poprawa.Data;
using APBD_s26126_kolokwium_poprawa.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi(options =>
{
    options.OpenApiVersion = Microsoft.OpenApi.OpenApiSpecVersion.OpenApi3_0;
});



builder.Services.AddScoped<IDbService, DbService>();
builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});



var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(opt =>
    {
        opt.SwaggerEndpoint("/openapi/v1.json", "APBD_s26126_kolokwium_poprawa");
    });   
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();