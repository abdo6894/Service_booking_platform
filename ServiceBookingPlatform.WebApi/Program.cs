
using ServiceBookingPlatform.Infrastructure;

namespace ServiceBookingPlatform.WebApi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);



            builder.Services.AddControllers();

            builder.Services.AddOpenApi();

            builder.Services.AddInfrastructure(builder.Configuration);

            //builder.Host.UseSerilog((context, configuration) =>
            //            configuration.ReadFrom.Configuration(context.Configuration));

            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAll",
                    builder =>
                    {
                        builder.AllowAnyOrigin()
                            .AllowAnyMethod()
                            .AllowAnyHeader();
                    });
            });

            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();
            //app.UseSerilogRequestLogging();
            app.UseCors("AllowAll");

            app.UseAuthorization();
            app.MapControllers();

            app.Run();
        }
    }
}
