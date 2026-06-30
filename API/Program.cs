using API.FluentValidation;
using Application.DTOs.ApiConfig;
using Application.DTOs.GameDownload;
using Application.DTOs.DecoPlacement;
using Application.DTOs.Shop;
using Application.DTOs.FocusSession;
using Application.DTOs.Payment;
using Application.DTOs.GameTip;
using Application.DTOs.Garden;
using Application.DTOs.Auth;
using Application.DTOs.Decor;
using Application.DTOs.FlowerTemplate;
using Application.DTOs.Item;
using Application.DTOs.Synergy;
using Application.Configuration;
using Application.DTOs.User;
using Application.Helpers;
using Application.Interfaces;
using Application.Mapper;
using Application.Services;
using Domain.Repositories;
using DotNetEnv;
using FluentValidation;
using FluentValidation.AspNetCore;
using Infrastructure.Caching;
using Infrastructure.Data;
using Infrastructure.ExternalServices;
using Infrastructure.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.RateLimiting;
using System.Net;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using PayOS;
using System.Text;
using System.Threading.RateLimiting;

Env.Load();
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Customize Validation Response to match ApiError
builder.Services.Configure<Microsoft.AspNetCore.Mvc.ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var errors = context.ModelState
            .Where(e => e.Value != null && e.Value.Errors.Count > 0)
            .SelectMany(kvp => kvp.Value!.Errors.Select(e => e.ErrorMessage))
            .ToList();

        var apiError = ApiError.Create(400, string.Join("; ", errors));
        return new Microsoft.AspNetCore.Mvc.BadRequestObjectResult(apiError);
    };
});

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new() { Title = "API Gateway", Version = "v1" });
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter token"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] {}
        }
    });
});

//setup redis cache
var redisConnection = Environment.GetEnvironmentVariable("REDIS_CONNECTION_STRING");
if (string.IsNullOrWhiteSpace(redisConnection))
{
    throw new InvalidOperationException("REDIS_CONNECTION_STRING is required.");
}
//dependency injection cho RedisCacheService (private readonly IDistributedCache _cache; de truy cap Redis cache)
builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = redisConnection;
    options.InstanceName = "eco:"; //prefix cho tat ca key trong redis
                                   //de tranh trung lap voi cac du lieu khac neu cung dung redis cho muc dich khac
});

//setup openweather config
//dependency injection cho OpenWeatherSettings de co the inject vao WeatherService sau do lay cac gia tri cau hinh nhu
//API url, API key, va TTL cache tu environment variables
var apiUrl = Environment.GetEnvironmentVariable("OPENWEATHER_API_URL") ?? string.Empty;
var apiKey = Environment.GetEnvironmentVariable("OPENWEATHER_API_KEY") ?? string.Empty;
var cacheTtlSeconds = int.TryParse(Environment.GetEnvironmentVariable("WEATHER_CACHE_TTL_SECONDS"), out var seconds) && seconds > 0
    ? seconds
    : 900;
builder.Services.Configure<OpenWeatherSettings>(options =>
{
    options.ApiUrl = apiUrl;
    options.ApiKey = apiKey;
    options.CacheTtlSeconds = cacheTtlSeconds;
});

//setup payOS config — credentials are empty placeholders until a merchant account is registered (see plan.md Risks)
var payOsClientId = Environment.GetEnvironmentVariable("PAYOS_CLIENT_ID") ?? string.Empty;
var payOsApiKey = Environment.GetEnvironmentVariable("PAYOS_API_KEY") ?? string.Empty;
var payOsChecksumKey = Environment.GetEnvironmentVariable("PAYOS_CHECKSUM_KEY") ?? string.Empty;
builder.Services.Configure<PayOsSettings>(options =>
{
    options.ClientId = payOsClientId;
    options.ApiKey = payOsApiKey;
    options.ChecksumKey = payOsChecksumKey;
    options.ReturnUrl = Environment.GetEnvironmentVariable("PAYOS_RETURN_URL") ?? string.Empty;
    options.CancelUrl = Environment.GetEnvironmentVariable("PAYOS_CANCEL_URL") ?? string.Empty;
});
builder.Services.AddSingleton(new PayOSClient(new PayOSOptions
{
    ClientId = payOsClientId,
    ApiKey = payOsApiKey,
    ChecksumKey = payOsChecksumKey,
}));

//setup http client for openweather with timeout
builder.Services.AddHttpClient(WeatherConstants.HttpClientName, client =>
{
    client.Timeout = TimeSpan.FromSeconds(10);
});

//database
var connectionString = Environment.GetEnvironmentVariable("DB_CONNECTION_STRING");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

////rate limitng 
//builder.Services.AddRateLimiter(RateLimiterOptions =>
//{
//    RateLimiterOptions.AddSlidingWindowLimiter("sliding", o =>
//    {
//        o.PermitLimit = 60;
//        o.Window = TimeSpan.FromSeconds(10);
//        o.SegmentsPerWindow = 6;
//        o.QueueLimit = 2;
//        o.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
//    });
//    RateLimiterOptions.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
//});

//cloudinary
//var cloudName = Environment.GetEnvironmentVariable("CLOUDINARY_CLOUD_NAME");
//var apiKey = Environment.GetEnvironmentVariable("CLOUDINARY_API_KEY");
//var apiSecret = Environment.GetEnvironmentVariable("CLOUDINARY_API_SECRET");
//if (string.IsNullOrEmpty(cloudName) || string.IsNullOrEmpty(apiKey) || string.IsNullOrEmpty(apiSecret))
//{
//    throw new Exception("Cloudinary strings are missing in environment variables!");
//}
//builder.Services.AddSingleton<Cloudinary>(provider =>
//{
//    var account = new Account(cloudName, apiKey, apiSecret);
//    return new Cloudinary(account);
//});

//DI
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IFlowerTemplateRepository, FlowerTemplateRepository>();
builder.Services.AddScoped<ISynergyRepository, SynergyRepository>();
builder.Services.AddScoped<IDecorRepository, DecorRepository>();
builder.Services.AddScoped<IItemRepository, ItemRepository>();
builder.Services.AddScoped<IApiConfigRepository, ApiConfigRepository>();
builder.Services.AddScoped<IUserGardenRepository, UserGardenRepository>();
builder.Services.AddScoped<IInventoryRepository, InventoryRepository>();
builder.Services.AddScoped<IFocusSessionRepository, FocusSessionRepository>();
builder.Services.AddScoped<IDecoPlacementRepository, DecoPlacementRepository>();
builder.Services.AddScoped<IDecoPlacementService, DecoPlacementService>();
builder.Services.AddScoped<IRewardTierConfigRepository, RewardTierConfigRepository>();
builder.Services.AddScoped<ICoinPackageRepository, CoinPackageRepository>();
builder.Services.AddScoped<IPaymentOrderRepository, PaymentOrderRepository>();
builder.Services.AddScoped<IGameTipRepository, GameTipRepository>();
builder.Services.AddScoped<IGiftCodeRepository, GiftCodeRepository>();
builder.Services.AddScoped<IUserGiftCodeRedemptionRepository, UserGiftCodeRedemptionRepository>();
builder.Services.AddScoped<ICharacterConfigRepository, CharacterConfigRepository>();
builder.Services.AddTransient<IValidator<PlaceDecoRequest>, PlaceDecoRequestValidator>();
builder.Services.AddTransient<IValidator<BatchMoveDecoRequest>, BatchMoveDecoRequestValidator>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IFlowerTemplateService, FlowerTemplateService>();
builder.Services.AddScoped<ISynergyService, SynergyService>();
builder.Services.AddScoped<IDecorService, DecorService>();
builder.Services.AddScoped<IItemService, ItemService>();
builder.Services.AddScoped<IApiConfigService, ApiConfigService>();
builder.Services.AddScoped<IGardenService, GardenService>();
builder.Services.AddScoped<IInventoryService, InventoryService>();
builder.Services.AddScoped<IWeatherCacheService, RedisWeatherCacheService>();
builder.Services.AddScoped<IWeatherService, WeatherService>();
builder.Services.AddScoped<IFocusSessionService, FocusSessionService>();
builder.Services.AddScoped<IVitalityService, VitalityService>();
builder.Services.AddScoped<IShopService, ShopService>();
builder.Services.AddScoped<IAdminShopService, AdminShopService>();
builder.Services.AddScoped<IAdminCoinPackageService, AdminCoinPackageService>();
builder.Services.AddScoped<IRewardCalculationService, RewardCalculationService>();
builder.Services.AddScoped<IRewardTierConfigService, RewardTierConfigService>();
builder.Services.AddScoped<IGameTipService, GameTipService>();
builder.Services.AddScoped<IDailyTaskRepository, DailyTaskRepository>();
builder.Services.AddScoped<IDailyTaskService, DailyTaskService>();
builder.Services.AddScoped<IGiftCodeService, GiftCodeService>();
builder.Services.AddHostedService<DailyTaskResetJob>();
builder.Services.AddScoped<IPayOsGateway, PayOsGateway>();
builder.Services.AddScoped<IPaymentService, PaymentService>();
builder.Services.AddHostedService<PaymentReconciliationJob>();
builder.Services.AddScoped<IGameDownloadService, GameDownloadService>();

//DI for fluent validation
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddTransient<IValidator<RegisterRequest>, RegisterValidator>();
builder.Services.AddTransient<IValidator<LoginRequest>, LoginValidator>();
builder.Services.AddTransient<IValidator<AddFlowerTemplateRequest>, AddFlowerTemplateValidator>();
builder.Services.AddTransient<IValidator<UpdateFlowerTemplateRequest>, UpdateFlowerTemplateValidator>();
builder.Services.AddTransient<IValidator<AddSynergyRequest>, AddSynergyValidator>();
builder.Services.AddTransient<IValidator<UpdateSynergyRequest>, UpdateSynergyValidator>();
builder.Services.AddTransient<IValidator<AddDecorRequest>, AddDecorValidator>();
builder.Services.AddTransient<IValidator<UpdateDecorRequest>,UpdateDecorValidator>();
builder.Services.AddTransient<IValidator<AddItemRequest>, AddItemValidator>();
builder.Services.AddTransient<IValidator<AddGameTipRequest>, AddGameTipValidator>();
builder.Services.AddTransient<IValidator<UpdateGameTipRequest>, UpdateGameTipValidator>();
builder.Services.AddTransient<IValidator<UpdateItemRequest>, UpdateItemValidator>();
builder.Services.AddTransient<IValidator<AddApiConfigRequest>, AddApiConfigValidator>();
builder.Services.AddTransient<IValidator<AdminCreateUserRequest>, AdminCreateUserValidator>();
builder.Services.AddTransient<IValidator<AdminUpdateUserRequest>, AdminUpdateUserValidator>();
builder.Services.AddTransient<IValidator<UpdateProfileRequest>, UpdateProfileValidator>();
builder.Services.AddTransient<IValidator<ChangePasswordRequest>, ChangePasswordValidator>();
builder.Services.AddTransient<IValidator<PlantRequest>, PlantRequestValidator>();
builder.Services.AddTransient<IValidator<CareRequest>, CareRequestValidator>();
builder.Services.AddTransient<IValidator<CreateFocusSessionRequest>, CreateFocusSessionRequestValidator>();
builder.Services.AddTransient<IValidator<UpdateFocusSessionRequest>, UpdateFocusSessionRequestValidator>();
builder.Services.AddTransient<IValidator<BuyItemRequest>, BuyItemRequestValidator>();
builder.Services.AddTransient<IValidator<ShopPurchaseRequest>, ShopPurchaseRequestValidator>();
builder.Services.AddTransient<IValidator<CreateOrderRequest>, CreateOrderRequestValidator>();
//cors policy
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend",
        policy =>
        {
            policy.SetIsOriginAllowed(origin => true)
                  .AllowAnyHeader()
                  .AllowAnyMethod()
                  .AllowCredentials();
        });
});

//mapper
builder.Services.AddAutoMapper(cfg => { }, typeof(MappingProfile).Assembly);


//authentication setup
var jwtIssuer = Environment.GetEnvironmentVariable("JWT_ISSUER");
var jwtAudience = Environment.GetEnvironmentVariable("JWT_AUDIENCE");
var jwtKey = Environment.GetEnvironmentVariable("JWT_KEY") ?? "default_secret_key_for_development_must_be_long_enough";

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters()
        {
            ValidateIssuer = true,
            ValidIssuer = jwtIssuer,
            ValidateAudience = true,
            ValidAudience = jwtAudience,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });

var app = builder.Build();

//auto migrate and seed database
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    var retries = 5;
    for (int i = 0; i < retries; i++)
    {
        try
        {
            // Create DB if it doesnt exist and apply all migrations
            await db.Database.MigrateAsync();
            await Seeder.SeedAsync(db);
            Console.WriteLine("Database migrated and seeded successfully.");
            break;
        }
        catch (Exception)
        {
            Console.WriteLine($"Database not ready, retrying in 5s... ({i + 1}/{retries})");
            await Task.Delay(5000);
            if (i == retries - 1) throw;
        }
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseForwardedHeaders(new ForwardedHeadersOptions
{
    ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto,
    KnownProxies = { IPAddress.Parse("127.0.0.1") }
});
app.UseHttpsRedirection();
app.UseCors("AllowFrontend");
app.UseAuthentication();
app.UseAuthorization();
//app.UseRateLimiter();
//app.MapControllers().RequireRateLimiting("sliding");
app.MapControllers();

app.Run();



