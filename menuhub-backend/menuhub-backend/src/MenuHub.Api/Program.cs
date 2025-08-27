using AutoMapper;
using FluentValidation;
using FluentValidation.AspNetCore;
using MenuHub.Api.Contracts;
using MenuHub.Api.Data;
using MenuHub.Api.Mapping;
using MenuHub.Api.Realtime;
using MenuHub.Api.Services;
using Microsoft.EntityFrameworkCore;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Serilog
builder.Host.UseSerilog((ctx, lc) => lc
    .ReadFrom.Configuration(ctx.Configuration)
    .WriteTo.Console());

// EF Core
builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

// Controllers + FluentValidation
builder.Services.AddControllers().AddFluentValidation();
builder.Services.AddTransient<IValidator<CreateOrderRequest>, CreateOrderRequestValidator>();
builder.Services.AddTransient<IValidator<PayOrderRequest>, PayOrderRequestValidator>();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// AutoMapper
builder.Services.AddAutoMapper(cfg => cfg.AddProfile<MappingProfile>());

// SignalR
builder.Services.AddSignalR();

// Services
builder.Services.AddSingleton<PaymentService>();
builder.Services.AddHttpClient<ViaCepService>();

// CORS (ajuste o origin do front)
const string FrontOrigin = "front";
builder.Services.AddCors(o => o.AddPolicy(FrontOrigin, p =>
    p.WithOrigins("http://localhost:5173").AllowAnyHeader().AllowAnyMethod().AllowCredentials()));

var app = builder.Build();

// Migrate + Seed automático (dev)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();
    await Seed.RunAsync(db);
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseSerilogRequestLogging();
app.UseCors(FrontOrigin);
app.MapControllers();
app.MapHub<OrdersHub>("/hubs/orders");

app.Run();
