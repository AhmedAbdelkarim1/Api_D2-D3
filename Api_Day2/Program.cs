
using System.Reflection;
using Api_Day2.Core.Mapping;
using Api_Day2.Core.Models;
using Api_Day2.Models;
using Api_Day2.UoW;
using Microsoft.EntityFrameworkCore;

namespace Api_Day2
{
	public class Program
	{
		public static void Main(string[] args)
		{
			string txt = "";
			var builder = WebApplication.CreateBuilder(args);

			// Add services to the container.

			builder.Services.AddControllers();
			// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
			builder.Services.AddOpenApi();

			var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
			builder.Services.AddDbContext<ApplicationDbContext>(opt => opt.UseSqlServer(connectionString));

			builder.Services.AddAutoMapper(Assembly.GetAssembly(typeof(MappingProfile)));

			builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
			

			builder.Services.AddCors(options =>
			{
				options.AddPolicy(txt,
				builder =>
				{
					builder.AllowAnyOrigin();
					builder.AllowAnyMethod();
					builder.AllowAnyHeader();
				});
			});

			var app = builder.Build();

			// Configure the HTTP request pipeline.
			if (app.Environment.IsDevelopment())
			{
				app.MapOpenApi();
				app.UseSwaggerUI(option => option.SwaggerEndpoint("/openapi/v1.json", "v1"));
			}
			app.UseCors(txt);

			app.UseHttpsRedirection();

			app.UseAuthorization();


			app.MapControllers();

			app.Run();
		}
	}
}
