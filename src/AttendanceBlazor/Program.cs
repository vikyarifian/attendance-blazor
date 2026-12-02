using System;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;

namespace AttendanceBlazor;

public class Program
{
    public static void Main(string[] args)
    {
        // Workaround for Npgsql timestamp timezone limitation in EF Core 9
        AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

        CreateHostBuilder(args).Build().Run();
    }

    public static IHostBuilder CreateHostBuilder(string[] args) =>
        Host.CreateDefaultBuilder(args)
            .ConfigureWebHostDefaults(webBuilder =>
            {
                webBuilder.UseStartup<Startup>();
            });
}
