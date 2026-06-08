using Asp.Versioning;
using Microsoft.EntityFrameworkCore;
using Storage.Business.Abstractions.Equipment;
using Storage.Business.Equipment;
using Storage.DataAccess;
using Storage.DataAccess.Abstractions;
using Storage.DataAccess.Equipment;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApiVersioning(options =>
{
    options.ApiVersionReader = ApiVersionReader.Combine(
        new UrlSegmentApiVersionReader(),     
        new QueryStringApiVersionReader("api-version"),  // ?api-version=1.0
        new HeaderApiVersionReader("X-API-Version")      // Header: X-API-Version: 1.0
    );
}).AddApiExplorer(options =>
{
    // Формат подстановки версии в URL для Swagger
    options.GroupNameFormat = "'v'VVV";
});

// 🔹 1. Регистрация DbContext
builder.Services.AddDbContext<StorageDbContext>(options =>
{
    var connStr = builder.Configuration.GetConnectionString("StorageDb");
    options.UseNpgsql(connStr, sql =>
    {
        // 🔹 Указываем сборку, где лежат миграции
        sql.MigrationsAssembly("Storage.DataAccess");

        // 🔹 Retry-политика для transient-ошибок (обрывы сети, deadlocks)
        sql.EnableRetryOnFailure(
            maxRetryCount: 3,
            maxRetryDelay: TimeSpan.FromSeconds(5),
            errorCodesToAdd: null);

        // 🔹 Таймаут команд
        sql.CommandTimeout(30);
    });

    // 🔹 Только для Development — логирование SQL и чувствительных данных
    if (builder.Environment.IsDevelopment())
    {
        options.EnableSensitiveDataLogging();
        options.EnableDetailedErrors();
    }
});


// 🔹 3. Регистрация сервисов (бизнес-логика)
builder.Services.AddScoped<IEquipmentService, EquipmentService>();

// 🔹 3. Регистрация сервисов (доступ к данным)
builder.Services.AddScoped<IEquipmentDao, EquipmentDao>();

// 🔹 4. Контроллеры / Minimal API / Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

// 🔹 5. Автоприменение миграций (опционально, только для dev)
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<StorageDbContext>();
    db.Database.Migrate(); // Применяет все ожидающие миграции
}

app.Map(
    "/ping",
    applicationBuilder => applicationBuilder
        .Run(async httpContext => await httpContext.Response.WriteAsync("pong").ConfigureAwait(false)));
app.UseAuthorization();
app.MapControllers();
app.Run();