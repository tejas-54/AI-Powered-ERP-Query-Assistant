using ERPQueryTool.API.Data;
using ERPQueryTool.API.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "ERP Query AI API", Version = "v1" });
});

builder.Services.AddDbContext<ERPContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("ERPDatabase") ?? "Data Source=Data/erp.db"));

builder.Services.AddHttpClient<NvidiaAIService>();
builder.Services.AddScoped<NvidiaAIService>();
builder.Services.AddScoped<QueryExecutorService>();
builder.Services.AddSingleton<SchemaService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("BlazorPolicy", policy =>
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod());
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ERPContext>();
    db.Database.EnsureCreated();
    SeedData.Initialize(db);
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "ERP Query AI v1"));
}

app.UseCors("BlazorPolicy");
app.UseAuthorization();
app.MapControllers();

app.Run();