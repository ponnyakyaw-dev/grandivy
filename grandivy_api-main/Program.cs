using Microsoft.AspNetCore.OData;
using Microsoft.OData.Edm;
using Microsoft.OData.ModelBuilder;
using Microsoft.EntityFrameworkCore;
using grandivyApi.Data;
using grandivyApi.Models;
using System.Text.Json.Serialization;
using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.DataModel;
using Amazon;
using Amazon.Runtime;
using Microsoft.AspNetCore.HttpOverrides;

static IEdmModel GetEdmModel()
{
    ODataConventionModelBuilder builder = new();
    builder.EntitySet<Announcement>("Announcements");
    builder.EntitySet<Bet>("Bets");
    builder.EntitySet<Game>("Games");
    builder.EntitySet<Round>("Rounds");
    builder.EntitySet<GameTable>("GameTables");
    builder.EntitySet<Notification>("Notifications");
    builder.EntitySet<Player>("Players");
    builder.EntitySet<PlayerActivity>("PlayerActivities");
    builder.EntitySet<PlayerInvitationCode>("PlayerInvitationCodes");
    builder.EntitySet<Room>("Rooms");
    builder.EntitySet<SubRoom>("SubRooms");
    builder.EntitySet<Transaction>("Transactions");
    builder.EntitySet<Wallet>("Wallets");
    builder.EntitySet<Setting>("Settings");
    builder.EntitySet<Announcement>("Announcements");
    builder.EntitySet<PlayerAnnouncement>("PlayerAnnouncements");
    builder.EntitySet<BetView>("BetViews");

    return builder.GetEdmModel();
}

AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder
    .Services.AddControllers()
    .AddOData(
        opt =>
            opt.AddRouteComponents("v1", GetEdmModel())
                .Filter()
                .OrderBy()
                .Count()
                .Select()
                .Expand()
                .SetMaxTop(100)
    );

builder
    .Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.Preserve;
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    });

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

// Add DbContext with PostgreSQL
builder.Services.AddDbContext<DataContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddMemoryCache();

// builder.Services.AddAWSService<IAmazonDynamoDB>();
// builder.Services.AddSingleton<IDynamoDBContext, DynamoDBContext>();

builder.Services.AddSingleton<IAmazonDynamoDB>(sp =>
{
    var config = sp.GetRequiredService<IConfiguration>();
    var awsSection = config.GetSection("AWS");

    var accessKey = awsSection["AccessKey"];
    var secretKey = awsSection["SecretKey"];
    var region = awsSection["Region"];

    if (string.IsNullOrWhiteSpace(accessKey) || string.IsNullOrWhiteSpace(secretKey) || string.IsNullOrWhiteSpace(region))
    {
        throw new Exception("AWS credentials or region are missing in configuration.");
    }

    var credentials = new BasicAWSCredentials(accessKey, secretKey);
    var clientConfig = new AmazonDynamoDBConfig
    {
        RegionEndpoint = RegionEndpoint.GetBySystemName(region)
    };

    return new AmazonDynamoDBClient(credentials, clientConfig);
});

builder.Services.AddSingleton<IDynamoDBContext, DynamoDBContext>();


// Register CloudWatchLogger as Singleton
// builder.Services.AddSingleton<CloudWatchLogger>(sp =>
// {
//     var config = sp.GetRequiredService<IConfiguration>();
//     var logger = new CloudWatchLogger(config);
//     logger.InitializeAsync().Wait(); // Ensure initialization happens once
//     return logger;
// });

AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

var app = builder.Build();

// Configure forwarded headers FIRST (before other middleware)
app.UseForwardedHeaders(new ForwardedHeadersOptions
{
    ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto,
    KnownNetworks = { }, // Clear default restrictions
    KnownProxies = { },  // Clear default restrictions
    RequireHeaderSymmetry = false
});

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();
app.MapControllers();

app.Run();

