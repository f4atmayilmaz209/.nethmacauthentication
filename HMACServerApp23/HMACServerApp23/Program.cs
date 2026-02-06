
using HMACServerApp23.BackgroundServices;
using HMACServerApp23.Data;
using HMACServerApp23.Middlewares;
using HMACServerApp23.Services;
using HMACServerApp23.Security;
using HMACServerApp23.Services;

using Microsoft.EntityFrameworkCore;

namespace HMACServerApp
{
    public class Program
    {
        public static void Main(string[] args)
        {

            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddControllers()
                .AddJsonOptions(options =>
                {
                    options.JsonSerializerOptions.PropertyNamingPolicy = null;
                });
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            builder.Services.AddDbContext<AppDbContext>(options =>

                options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

            builder.Services.AddDataProtection();

            builder.Services.Configure<HmacOptions>(builder.Configuration.GetSection("Hmac"));

            builder.Services.AddScoped<ISecretProtector, SecretProtector>();

            builder.Services.AddScoped<IApiClientService, ApiClientService>();
            builder.Services.AddScoped<INonceService, NonceService>();
            builder.Services.AddSingleton<IHmacHeaderParser, HmacHeaderParser>();
            builder.Services.AddSingleton<IHmacSignatureService, HmacSignatureService>();

            builder.Services.AddHostedService<NonceCleanupHostedService>();

            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }
            app.UseHttpsRedirection();
            app.UseMiddleware<HmacValidationMiddleware>();
            app.MapControllers();
            app.Run();
        }
    }
}
