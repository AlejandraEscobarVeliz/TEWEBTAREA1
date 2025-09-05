using Microsoft.EntityFrameworkCore;
using PRUEBA1.contexto;
using System;

namespace PRUEBA1
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            var connectionString =
                builder.Configuration.GetConnectionString("Connection");

            builder.Services.AddDbContext<AppDbContext>
                (options => options.UseSqlServer(connectionString));

            // Add services to the container.

            builder.Services.AddControllers();

            var app = builder.Build();

            // Configure the HTTP request pipeline.

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
