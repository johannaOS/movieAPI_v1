using Microsoft.EntityFrameworkCore;
using Movie.Core.DomainContracts;
using Movie.Data;
using Movie.Data.Extensions;
using Movie.Data.Repositories;
using Movie.Data.Repository;
using Movie.Services;
using Movie.Services.Contracts;
using MovieAPI.Middleware;

namespace MovieAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            var connectionString = builder.Configuration.GetConnectionString("MovieContext") ?? throw new InvalidOperationException("Connection string 'MovieContext' not found.");

            builder.Services.AddDbContext<MovieContext>(options => options.UseSqlServer(connectionString));

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            builder.Services.AddScoped<IMovieService, MovieService>();
            builder.Services.AddScoped<IReviewService, ReviewService>();
            builder.Services.AddScoped<IActorService, ActorService>();
            builder.Services.AddScoped<IServiceManager, ServiceManager>();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            app.UseMiddleware<ExceptionHandlingMiddleware>();

            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();
           
            app.SeedDatabase();

            app.Run();
        }
    }
}
