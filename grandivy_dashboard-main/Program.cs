using Radzen;
using Grandivydashboard.Components;
using Microsoft.EntityFrameworkCore;
using Grandivydashboard.Data;
using Microsoft.AspNetCore.Identity;
using Grandivydashboard.Models;
using Microsoft.AspNetCore.OData;
using Microsoft.OData.ModelBuilder;
using Microsoft.AspNetCore.Components.Authorization;
using System.Globalization;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.DataProtection;
using Amazon.DynamoDBv2;
using Amazon;
using Grandivydashboard.Services;

//using Grandivydashboard.Services;

// var builder = WebApplication.CreateBuilder(args);
var builder = WebApplication.CreateBuilder(new WebApplicationOptions
{
    ContentRootPath = Directory.GetCurrentDirectory(),
    EnvironmentName = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT")
});

// var cultureInfo = new CultureInfo("my-MM"); // "en-GB" for dd/MM/yyyy format
// CultureInfo.DefaultThreadCurrentCulture = cultureInfo;
// CultureInfo.DefaultThreadCurrentUICulture = cultureInfo;

// Add only the configuration you want

AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

builder.Configuration
    .SetBasePath(builder.Environment.ContentRootPath)
    .AddJsonFile(
        builder.Environment.IsDevelopment()
            ? "appsettings.Development.json"
            : "appsettings.Production.json",
        optional: false,
        reloadOnChange: true)
    .AddEnvironmentVariables();

builder.Services.AddSingleton<IAmazonDynamoDB>(sp =>
{
    var configuration = sp.GetRequiredService<IConfiguration>();
    var accessKey = configuration["Aws:AccessKey"];
    var secretKey = configuration["Aws:SecretKey"];
    var region = configuration["Aws:Region"] ?? "ap-south-1";

    var credentials = new Amazon.Runtime.BasicAWSCredentials(accessKey, secretKey);
    return new AmazonDynamoDBClient(credentials, RegionEndpoint.GetBySystemName(region));
});

builder.Services.AddScoped<DynamoDbService>(sp =>
{
    var client = sp.GetRequiredService<IAmazonDynamoDB>();
    return new DynamoDbService(client, "UserConnections"); // Replace with your actual table name
});


// Add services to the container.
builder.Services.AddRazorComponents().AddInteractiveServerComponents().AddHubOptions(options => options.MaximumReceiveMessageSize = 10 * 1024 * 1024);
builder.Services.AddControllers();
builder.Services.AddRadzenComponents();
builder.Services.AddRadzenCookieThemeService(options =>
{
    options.Name = "GrandivydashboardTheme";
    options.Duration = TimeSpan.FromDays(365);
});
builder.Services.AddHttpClient();
builder.Services.AddScoped<Grandivydashboard.AppService>();
builder.Services.AddScoped<Grandivydashboard.AppDbService>();
builder.Services.AddDbContext<Grandivydashboard.Data.ApplicationContext>(options =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString("AppConnection"));
});
builder.Services.AddScoped<Grandivydashboard.SecurityService>();
builder.Services.AddDbContext<Grandivydashboard.Data.SecurityContext>(options =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString("AppConnection"));
});
builder.Services.AddHttpClient("Grandivydashboard").ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler { UseCookies = false }).AddHeaderPropagation(o => o.Headers.Add("Cookie"));
builder.Services.AddHeaderPropagation(o => o.Headers.Add("Cookie"));
builder.Services.AddAuthentication();
builder.Services.AddAuthorization();
builder.Services.AddDbContext<ApplicationIdentityDbContext>(options =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString("AppConnection"));
});
builder.Services.AddIdentity<ApplicationUser, ApplicationRole>().AddEntityFrameworkStores<ApplicationIdentityDbContext>().AddDefaultTokenProviders();

// Configure Data Protection to persist keys in database
builder.Services.AddDataProtection()
    .PersistKeysToDbContext<ApplicationIdentityDbContext>()
    .SetApplicationName("Grandivydashboard");

builder.Services.AddControllers().AddOData(o =>
{
    var oDataBuilder = new ODataConventionModelBuilder();
    oDataBuilder.EntitySet<ApplicationUser>("ApplicationUsers");
    var usersType = oDataBuilder.StructuralTypes.First(x => x.ClrType == typeof(ApplicationUser));
    usersType.AddProperty(typeof(ApplicationUser).GetProperty(nameof(ApplicationUser.Password)));
    usersType.AddProperty(typeof(ApplicationUser).GetProperty(nameof(ApplicationUser.ConfirmPassword)));
    oDataBuilder.EntitySet<ApplicationRole>("ApplicationRoles");
    o.AddRouteComponents("odata/Identity", oDataBuilder.GetEdmModel()).Count().Filter().OrderBy().Expand().Select().SetMaxTop(null).TimeZone = TimeZoneInfo.Utc;
});



builder.Services.AddScoped<AuthenticationStateProvider, Grandivydashboard.ApplicationAuthenticationStateProvider>();

// Configure forwarded headers for ALB
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    options.KnownNetworks.Clear();
    options.KnownProxies.Clear();
    options.RequireHeaderSymmetry = false;
});

var app = builder.Build();

// Use forwarded headers BEFORE other middleware
app.UseForwardedHeaders();

app.UseHttpsRedirection();
app.MapControllers();
app.UseHeaderPropagation();
app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
app.Services.CreateScope().ServiceProvider.GetRequiredService<ApplicationIdentityDbContext>().Database.Migrate();
app.Run();