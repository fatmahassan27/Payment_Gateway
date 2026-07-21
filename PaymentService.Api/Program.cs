using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using PaymentService.Application.Common.Configurations;
using PaymentService.Application.Interfaces;
using PaymentService.Application.Interfaces.IRepository;
using PaymentService.Infrastructure.Services;
using PaymentService.Persistence.Context;
using PaymentService.Persistence.Repositories;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.Configure<KashierSettings>(builder.Configuration.GetSection("Kashier"));
builder.Services.AddHttpClient<IPaymentService, KashierPaymentService>();
builder.Services.AddDbContext<PaymentDbContext>(options=>options.UseSqlServer(builder.Configuration.GetConnectionString("PaymentConnection")));
builder.Services.AddScoped<IPaymentTransactionRepository,PaymentTransactionRepository>();
builder.Services.AddScoped<ISignatureValidator,SignatureValidator>();
builder.Services.AddScoped<IOrderRepository,OrderRepository>();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.Use(async (context, next) =>
{
    context.Request.EnableBuffering();
    await next();
});
app.UseHttpsRedirection();
app.MapControllers();
app.Run();

