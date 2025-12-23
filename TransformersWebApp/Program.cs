using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.IO;
using System.Linq;
using TransformersWebApp.Data;
using TransformersWebApp.Util;

namespace TransformersWebApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var host = CreateHostBuilder(args).Build();
            using (var scope = host.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                if (!db.Users.Any())
                {
                    string login, password;
                    using (StreamReader reader = new StreamReader("key.txt"))
                    {
                        login = reader.ReadLine();
                        password = reader.ReadLine();
                    }
                        var (hash, salt) = UserSrv.PasswordHash(login, password);
                    db.Users.Add(new User
                    {
                        Login = login,
                        Password = hash,
                        Salt = salt
                    });
                    db.SaveChanges();
                }
            }
            host.Run();
        }

        public static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
                .ConfigureWebHostDefaults(webBuilder =>
                {
                    webBuilder.UseStartup<Startup>();
                });
    }
}
