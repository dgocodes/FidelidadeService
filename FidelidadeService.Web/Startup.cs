using FidelidadeService.CrossCutting.Api.LinxApiService;
using FidelidadeService.Data.Context;
using FidelidadeService.Data.Repository;
using FidelidadeService.Domain.Interfaces.Repository;
using FidelidadeService.Domain.Interfaces.Services;
using FidelidadeService.Domain.Notifications;
using FidelidadeService.Service;
using FidelidadeService.Web.Filters;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FidelidadeService.Web
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.Configure<CookiePolicyOptions>(options =>
            {
                // This lambda determines whether user consent for non-essential cookies is needed for a given request.
                options.CheckConsentNeeded = context => true;
                options.MinimumSameSitePolicy = SameSiteMode.None;
            });

            services.AddDbContext<FidelidadeServiceContext>(options =>
                options.UseSqlServer(Configuration.GetConnectionString("ConnectionFidelidadeService")));

            services.AddMvc(options => options.Filters.Add<NotificationFilter>())
                .SetCompatibilityVersion(CompatibilityVersion.Version_2_2);

            services.AddScoped<ILojaService, LojaService>();
            services.AddScoped<ILojaRepository, LojaRepository>();
            services.AddScoped<ISaldoService, SaldoService>();
            services.AddScoped<ISaldoRepository, SaldoRepository>();
            services.AddScoped<FidelidadeServiceApi>();
            services.AddScoped<NotificationContext>();
            services.AddScoped<FidelidadeServiceContext>();
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IHostingEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseCookiePolicy();

            app.UseMvc(routes =>
            {
                routes.MapRoute(
                    name: "default",
                    template: "{controller=Home}/{action=Index}/{id?}");
            });
        }
    }
}
