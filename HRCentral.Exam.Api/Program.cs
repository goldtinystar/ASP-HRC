using HRCentral.Exam.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace HRCentral.Exam.Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddDbContext<HrcExamDbContext>(options =>
            {
                options
                    .UseSqlServer(builder.Configuration.GetConnectionString("Connection"))
                    .UseLazyLoadingProxies();
            });

            builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblyContaining<Program>());

            builder.Services.AddControllers();

            builder.Services.AddCors(options => 
            {
                options.AddPolicy("allowances", policy => policy.WithOrigins("https://localhost:7118", "http://localhost:5088").AllowAnyMethod().AllowAnyHeader());
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline.

            app.UseCors("allowances");

            app.UseHttpsRedirection();

            app.UseAuthorization();
            app.UseRouting();

            app.MapControllers();

            app.Run();
        }
    }
}
