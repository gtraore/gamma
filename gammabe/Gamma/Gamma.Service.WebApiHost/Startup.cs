using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Logging;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.IdentityModel.Tokens;
using Gamma.Business;
using Gamma.Data;
using Gamma.Data.Contracts;
using System.Text;
using Gamma.Fondation.Logging;
using Gamma.Service.WebApiHost.Helpers;
using Gamma.Data.Contexts;
using Newtonsoft.Json;
using Microsoft.Extensions.FileProviders;
using System.IO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Authentication;
using NSwag.AspNetCore;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;


namespace Gamma.Service.WebApiHost
{
    public class Startup
    {
        public static IApplicationBuilder AppBuilder { get; set; }
        public static IWebHostEnvironment HostingEnvironment { get; private set; }
        public IConfigurationRoot Configuration { get; }
        public static ILog Logger { get; private set; }

        public Startup(IWebHostEnvironment env)
        {
            HostingEnvironment = env;

            var builder = new ConfigurationBuilder()
                .SetBasePath(env.ContentRootPath)
                .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
                .AddJsonFile($"appsettings.{env.EnvironmentName}.json", optional: true)
                .AddJsonFile("loggingconfig.json", optional: true, reloadOnChange: true)
                .AddJsonFile($"loggingconfig.{env.EnvironmentName}.json", optional: true)
                .AddEnvironmentVariables();
            Configuration = builder.Build();

            Logger = FondationLoggerFactory.SetupLogger(Configuration);
            Logger.Information("D�marrage de l'application...");
        }

        /// <summary>
        /// Cet m�thode est invoqu� par le syst�me au d�marrage. Utilisez cette m�thode pour ajouter des services au GDD.
        /// </summary>
        /// <param name="services">La collection des services.</param>
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddOptions();

            services.AddSingleton<IConfigurationRoot>(Configuration);
            services.AddSingleton<ILog>(Logger);

            services.AddDbContext<GammaContext>(options =>
            {
                options.UseSqlServer(Configuration.GetConnectionString("GammaDatabase"));
            });

            //SetupJWTServices(services);

            services.AddScoped<IApplicationUnitOfWork, ApplicationUnitOfWork>();

            services.InjectDataAccessLayer();

            services.InjectBusinessAccessLayer();

            services.AddCors(options =>
            {
                options.AddPolicy(
                    "CorsPolicy",
                    builder => builder.AllowAnyOrigin()
                    .AllowAnyMethod()
                    .AllowAnyHeader());
            });

            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = false,
                        ValidateAudience = false,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("ERMN05OPLoDvbTTa/QkqLNMI7cPLguaRyHzyg7n5qNBVjQmtBhz4SzYh4NBVCXi3KJHlSXKP+oi2+bXr6CUYTR=="))
                    };
                });

            services.AddMvc().AddMvcOptions(config =>
            {
                config.EnableEndpointRouting = false;
            })
            .AddNewtonsoftJson(options =>
            {
                options.SerializerSettings.Converters.Add(new Newtonsoft.Json.Converters.StringEnumConverter());
                options.SerializerSettings.DateTimeZoneHandling = DateTimeZoneHandling.Utc;
                options.SerializerSettings.NullValueHandling = NullValueHandling.Ignore;
            });

            services.AddEndpointsApiExplorer(); // Required for MVC/Minimal APIs

            services.AddOpenApiDocument(configure =>
            {
                configure.OperationProcessors.Add(new CleanOperationIdProcessor());
                configure.Title = "Gamma";
            });
        }

        public void Configure(IApplicationBuilder app)
        {
            AppBuilder = app;

            if (!Directory.Exists(Directory.GetCurrentDirectory() + "\\Images"))
            {
                Directory.CreateDirectory(Directory.GetCurrentDirectory() + "\\Images");
            }

            if (HostingEnvironment != null && HostingEnvironment.EnvironmentName == "Development")
            {
                app.UseDeveloperExceptionPage();
                IdentityModelEventSource.ShowPII = true;
            }

            app.UseMiddleware<ExceptionMiddleware>();

            app.UseCors("CorsPolicy");

            app.UseStaticFiles(new StaticFileOptions()
            {
                FileProvider = new PhysicalFileProvider(
                            Path.Combine(Directory.GetCurrentDirectory(), @"Images")),
                RequestPath = new PathString("/app-images")
            });

            app.UseRouting();

            app.UseAuthorization();

            app.UseMvc();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }

        private void SetupJWTServices(IServiceCollection services)
        {
            services
                .AddAuthentication(o =>
                {
                    o.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                    o.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                })
            .AddJwtBearer(options =>
              {
                  options.Configuration = new OpenIdConnectConfiguration();
                  options.Authority = Configuration["Jwt:Authority"];
                  options.RequireHttpsMetadata = false;
                  options.TokenValidationParameters = new TokenValidationParameters
                  {
                      // TODO : Set true for production with correct Issuer/Audience
                      ValidateIssuer = false,
                      ValidIssuer = Configuration["Jwt:Issuer"],
                      ValidateAudience = false,
                      ValidAudience = Configuration["Jwt:Issuer"],
                      ValidateIssuerSigningKey = true,
                      IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Configuration["Jwt:Key"]))
                  };
              });
        }
    }
}
