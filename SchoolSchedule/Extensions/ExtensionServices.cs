using Microsoft.EntityFrameworkCore;
using Repository;
using System.Runtime.CompilerServices;

namespace SchoolSchedule.Extensions
{
    public static class ExtensionServices
    {
        public static void AddMyDbContext(this IServiceCollection services , string connectionString) 
        {

            services.AddDbContext<SchoolDbContext>(option => option.UseSqlServer(connectionString));

        }

        

    }
}
