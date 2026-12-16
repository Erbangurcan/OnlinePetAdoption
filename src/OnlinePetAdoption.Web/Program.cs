using Microsoft.AspNetCore.DataProtection;
using OnlinePetAdoption.Web.Adoptions;

Program.BuildApplication(args).Run();

public partial class Program
{
    public static WebApplication BuildApplication(string[] args)
    {
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions
        {
            Args = args,
            ApplicationName = typeof(Program).Assembly.GetName().Name
        });

        builder.Services.AddRazorPages();
        builder.Services.AddHealthChecks();
        var configuredPath = builder.Configuration["Adoptions:StoragePath"];
        var storagePath = Path.GetFullPath(
            configuredPath ?? Path.Combine("App_Data", "applications.json"),
            builder.Environment.ContentRootPath);
        builder.Services.AddSingleton(new AdoptionApplicationService(storagePath));

        var keyDirectory = new DirectoryInfo(
            Path.Combine(Path.GetDirectoryName(storagePath)!, "DataProtection-Keys"));
        var dataProtection = builder.Services.AddDataProtection().PersistKeysToFileSystem(keyDirectory);
        if (OperatingSystem.IsWindows())
        {
            dataProtection.ProtectKeysWithDpapi();
        }
        else
        {
            Directory.CreateDirectory(keyDirectory.FullName,
                UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
        }

        var app = builder.Build();
        app.UseStaticFiles();
        app.MapRazorPages();
        app.MapHealthChecks("/health");
        return app;
    }
}
