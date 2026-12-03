using System;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace BPCalculator
{
    public interface IMiddlewareConfiguration
    {
        void DeveloperExceptionPage(IApplicationBuilder app);
        void ExceptionHandler(IApplicationBuilder app);
        void StaticFiles(IApplicationBuilder app);
        void Routing(IApplicationBuilder app);
        void Authorization(IApplicationBuilder app);
        void Endpoints(IApplicationBuilder app);
    }

    public class MiddlewareConfiguration : IMiddlewareConfiguration
    {
        public void DeveloperExceptionPage(IApplicationBuilder app)
            => app.UseDeveloperExceptionPage();

        public void ExceptionHandler(IApplicationBuilder app)
            => app.UseExceptionHandler("/Error");

        public void StaticFiles(IApplicationBuilder app)
            => app.UseStaticFiles();

        public void Routing(IApplicationBuilder app)
            => app.UseRouting();

        public void Authorization(IApplicationBuilder app)
            => app.UseAuthorization();

        public void Endpoints(IApplicationBuilder app)
            => app.UseEndpoints(endpoints =>
            {
                endpoints.MapRazorPages();
                endpoints.MapHealthChecks("/health");
            });
    }

    public class Startup
    {
        private readonly IMiddlewareConfiguration _middleware;

        [ActivatorUtilitiesConstructor]
        public Startup(IConfiguration configuration)
            : this(configuration, new MiddlewareConfiguration())
        {
        }

        public Startup(
            IConfiguration configuration,
            IMiddlewareConfiguration middleware)
        {
            Configuration = configuration;
            _middleware = middleware;
        }

        public IConfiguration Configuration { get; }

        public void ConfigureServices(IServiceCollection services)
        {
            services.AddRazorPages();
            services.AddHealthChecks();
        }

        public void Configure(
            IApplicationBuilder app,
            IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                _middleware.DeveloperExceptionPage(app);
            }
            else
            {
                _middleware.ExceptionHandler(app);
            }

            _middleware.StaticFiles(app);

            _middleware.Routing(app);

            _middleware.Authorization(app);

            _middleware.Endpoints(app);
        }
    }
}