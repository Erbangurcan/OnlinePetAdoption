using Microsoft.AspNetCore.Authentication.Cookies;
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

        builder.Services.AddRazorPages(options =>
        {
            options.Conventions.AuthorizeFolder("/Staff", StaffAccounts.Role);
            options.Conventions.AllowAnonymousToPage("/Staff/SignIn");
        });
        builder.Services.AddSingleton<StaffAccounts>();
        builder.Services.AddAuthorizationBuilder()
            .AddPolicy(StaffAccounts.Role, policy => policy.RequireRole(StaffAccounts.Role));
        builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
            .AddCookie(options =>
            {
                options.LoginPath = "/staff/signin";
                options.AccessDeniedPath = "/staff/signin";
                options.Cookie.SameSite = SameSiteMode.Strict;
                options.ExpireTimeSpan = TimeSpan.FromHours(8);
            });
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
        app.UseAuthentication();
        app.UseAuthorization();
        app.MapRazorPages();
        app.MapHealthChecks("/health");
        return app;
    }
}
