using BLL.Services;
using BLL.Services.IServices;
using DLL.Context;
using DLL.Repositories;
using DLL.Repositories.IRepositories;
using Domain.Models.DBModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

namespace TaskManager_Api_.Infrastructure
{
    public static class ConfigurationService
    {
        public static void ConfigureServices(IServiceCollection services, IConfiguration configuration)
        {
            //DbContext
            services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(configuration["ConnectionString"]));

            //Repositories
            services.AddScoped<IBaseRepository<AppTask>, TaskRepository>();

            //Services
            services.AddScoped<ITaskService, TaskService>();
        }
    }
}
