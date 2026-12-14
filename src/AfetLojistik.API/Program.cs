using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

const string ReactCorsPolicy = "ReactClientPolicy";

builder.Services.AddCors(options =>
{
    options.AddPolicy(ReactCorsPolicy, policy =>
    {
        policy.WithOrigins(
                "http://localhost:5173",
                "http://127.0.0.1:5173",
                "http://localhost:3000",
                "http://127.0.0.1:3000")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Afet ve Acil Durum Lojistik Web API",
        Version = "v1",
        Description = "Afet lojistik depo, talep onay ve sevkiyat otomasyonu API katmanı."
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors(ReactCorsPolicy);
app.UseAuthorization();
app.MapControllers();

app.Run();
