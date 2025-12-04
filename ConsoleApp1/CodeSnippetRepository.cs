using System;
using System.IO;
using System.Text.Json;

namespace ConsoleApp1;

/// <summary>
/// Repository for managing code snippets used in typing simulation.
/// Supports loading from JSON file or using default embedded snippets.
/// </summary>
public static class CodeSnippetRepository
{
    private static readonly Lazy<string[]> _snippets = new(() => LoadSnippets());

    /// <summary>
    /// Gets all available code snippets as a ReadOnlySpan.
    /// </summary>
    public static ReadOnlySpan<string> GetSnippets() => _snippets.Value;

    /// <summary>
    /// Gets the count of available snippets.
    /// </summary>
    public static int Count => _snippets.Value.Length;

    /// <summary>
    /// Loads snippets from JSON file if available, otherwise returns default snippets.
    /// </summary>
    private static string[] LoadSnippets()
    {
        try
        {
            // Try to load from external JSON file first (for easy customization)
            var jsonPath = Path.Combine(AppContext.BaseDirectory, "snippets.json");
            if (File.Exists(jsonPath))
            {
                Console.WriteLine($"Loading snippets from: {jsonPath}");
                var json = File.ReadAllText(jsonPath);
                var snippets = JsonSerializer.Deserialize<string[]>(json);

                if (snippets != null && snippets.Length > 0)
                {
                    Console.WriteLine($"Loaded {snippets.Length} snippets from JSON file");
                    return snippets;
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to load snippets from JSON: {ex.Message}");
            Console.WriteLine("Falling back to default snippets");
        }

        // Fallback to default snippets
        return GetDefaultSnippets();
    }

    /// <summary>
    /// Returns the default set of code snippets for developer activity simulation.
    /// </summary>
    private static string[] GetDefaultSnippets() => new[]
    {
        "// Azure Function HTTP Trigger\n[FunctionName(\"GetUser\")]\npublic async Task<IActionResult> Run(\n    [HttpTrigger(AuthorizationLevel.Function, \"get\")] HttpRequest req)\n{\n    var userId = req.Query[\"id\"];\n    return new OkObjectResult(await _userService.GetUserAsync(userId));\n}\n",
        "// Kubernetes deployment YAML\napiVersion: apps/v1\nkind: Deployment\nmetadata:\n  name: api-service\nspec:\n  replicas: 3\n  selector:\n    matchLabels:\n      app: api\n  template:\n    spec:\n      containers:\n      - name: api\n        image: myregistry.azurecr.io/api:latest\n        ports:\n        - containerPort: 80\n",
        "// Terraform Azure Resource\nresource \"azurerm_app_service\" \"main\" {\n  name                = \"${var.prefix}-app-service\"\n  location            = azurerm_resource_group.main.location\n  resource_group_name = azurerm_resource_group.main.name\n  app_service_plan_id = azurerm_app_service_plan.main.id\n\n  site_config {\n    dotnet_framework_version = \"v6.0\"\n    always_on                = true\n  }\n}\n",
        "// Docker multi-stage build\nFROM mcr.microsoft.com/dotnet/sdk:8.0 AS build\nWORKDIR /src\nCOPY [\"API/API.csproj\", \"API/\"]\nRUN dotnet restore \"API/API.csproj\"\nCOPY . .\nWORKDIR \"/src/API\"\nRUN dotnet build \"API.csproj\" -c Release -o /app/build\n\nFROM build AS publish\nRUN dotnet publish \"API.csproj\" -c Release -o /app/publish\n\nFROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final\nWORKDIR /app\nCOPY --from=publish /app/publish .\nENTRYPOINT [\"dotnet\", \"API.dll\"]\n",
        "// CI/CD Pipeline YAML\ntrigger:\n  branches:\n    include:\n    - main\n    - develop\n\npool:\n  vmImage: 'ubuntu-latest'\n\nstages:\n- stage: Build\n  jobs:\n  - job: BuildJob\n    steps:\n    - task: DotNetCoreCLI@2\n      inputs:\n        command: 'build'\n        projects: '**/*.csproj'\n    - task: DotNetCoreCLI@2\n      inputs:\n        command: 'test'\n        projects: '**/*Tests.csproj'\n",
        "// Microservice with MediatR\npublic class CreateOrderCommand : IRequest<OrderResponse>\n{\n    public string CustomerId { get; set; }\n    public List<OrderItem> Items { get; set; }\n}\n\npublic class CreateOrderHandler : IRequestHandler<CreateOrderCommand, OrderResponse>\n{\n    private readonly IOrderRepository _repo;\n    private readonly IEventBus _eventBus;\n\n    public async Task<OrderResponse> Handle(CreateOrderCommand request, CancellationToken ct)\n    {\n        var order = new Order(request.CustomerId, request.Items);\n        await _repo.SaveAsync(order);\n        await _eventBus.PublishAsync(new OrderCreatedEvent(order.Id));\n        return new OrderResponse { OrderId = order.Id };\n    }\n}\n",
        "// Entity Framework Core with migrations\npublic class ApplicationDbContext : DbContext\n{\n    public DbSet<Product> Products { get; set; }\n    public DbSet<Order> Orders { get; set; }\n\n    protected override void OnModelCreating(ModelBuilder modelBuilder)\n    {\n        modelBuilder.Entity<Product>()\n            .HasIndex(p => p.Sku)\n            .IsUnique();\n\n        modelBuilder.Entity<Order>()\n            .HasMany(o => o.Items)\n            .WithOne()\n            .OnDelete(DeleteBehavior.Cascade);\n    }\n}\n",
        "// API Gateway pattern with YARP\nservices.AddReverseProxy()\n    .LoadFromConfig(Configuration.GetSection(\"ReverseProxy\"));\n\napp.MapReverseProxy(proxyPipeline =>\n{\n    proxyPipeline.UseSessionAffinity();\n    proxyPipeline.UseLoadBalancing();\n});\n\n// appsettings.json\n\"ReverseProxy\": {\n  \"Routes\": {\n    \"user-route\": {\n      \"ClusterId\": \"user-cluster\",\n      \"Match\": {\n        \"Path\": \"/api/users/{**catch-all}\"\n      }\n    }\n  }\n}\n",
        "// gRPC service definition\nservice UserService {\n  rpc GetUser (GetUserRequest) returns (UserResponse);\n  rpc ListUsers (ListUsersRequest) returns (stream UserResponse);\n  rpc UpdateUser (UpdateUserRequest) returns (UserResponse);\n}\n\nmessage GetUserRequest {\n  string user_id = 1;\n}\n\nmessage UserResponse {\n  string id = 1;\n  string email = 2;\n  string name = 3;\n  google.protobuf.Timestamp created_at = 4;\n}\n",
        "// Clean Architecture - Domain Entity\npublic class Order : AggregateRoot<OrderId>\n{\n    private readonly List<OrderItem> _items = new();\n    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();\n    public CustomerId CustomerId { get; private set; }\n    public OrderStatus Status { get; private set; }\n    public Money TotalAmount { get; private set; }\n\n    public void AddItem(ProductId productId, int quantity, Money price)\n    {\n        if (Status != OrderStatus.Draft)\n            throw new DomainException(\"Cannot modify confirmed order\");\n        \n        _items.Add(new OrderItem(productId, quantity, price));\n        RecalculateTotal();\n        AddDomainEvent(new OrderItemAddedEvent(Id, productId));\n    }\n}\n",
        "// Redis distributed cache implementation\npublic class CachedUserRepository : IUserRepository\n{\n    private readonly IUserRepository _inner;\n    private readonly IDistributedCache _cache;\n    private readonly TimeSpan _cacheDuration = TimeSpan.FromMinutes(15);\n\n    public async Task<User> GetByIdAsync(string userId)\n    {\n        var cacheKey = $\"user:{userId}\";\n        var cached = await _cache.GetStringAsync(cacheKey);\n        \n        if (cached != null)\n            return JsonSerializer.Deserialize<User>(cached);\n\n        var user = await _inner.GetByIdAsync(userId);\n        await _cache.SetStringAsync(cacheKey, \n            JsonSerializer.Serialize(user),\n            new DistributedCacheEntryOptions { AbsoluteExpirationRelativeToNow = _cacheDuration });\n        \n        return user;\n    }\n}\n",
        "// Event-driven architecture with MassTransit\npublic class OrderCreatedConsumer : IConsumer<OrderCreated>\n{\n    private readonly ILogger<OrderCreatedConsumer> _logger;\n    private readonly IEmailService _emailService;\n\n    public async Task Consume(ConsumeContext<OrderCreated> context)\n    {\n        _logger.LogInformation(\"Processing order {OrderId}\", context.Message.OrderId);\n        \n        await _emailService.SendOrderConfirmationAsync(\n            context.Message.CustomerEmail,\n            context.Message.OrderId);\n    }\n}\n\n// Startup configuration\nservices.AddMassTransit(x =>\n{\n    x.AddConsumer<OrderCreatedConsumer>();\n    x.UsingAzureServiceBus((context, cfg) =>\n    {\n        cfg.Host(configuration[\"AzureServiceBus:ConnectionString\"]);\n        cfg.ConfigureEndpoints(context);\n    });\n});\n",
        "// Health checks for microservices\nservices.AddHealthChecks()\n    .AddCheck(\"self\", () => HealthCheckResult.Healthy())\n    .AddSqlServer(configuration[\"ConnectionStrings:Database\"])\n    .AddAzureServiceBusTopic(configuration[\"ServiceBus:Connection\"], \"orders\")\n    .AddRedis(configuration[\"Redis:Connection\"])\n    .AddAzureKeyVault(new Uri(configuration[\"KeyVault:Url\"]), \n        new DefaultAzureCredential());\n\napp.MapHealthChecks(\"/health\", new HealthCheckOptions\n{\n    ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse\n});\n\napp.MapHealthChecks(\"/health/ready\", new HealthCheckOptions\n{\n    Predicate = check => check.Tags.Contains(\"ready\")\n});\n",
        "// Resilience patterns with Polly\nservices.AddHttpClient<IExternalApiClient, ExternalApiClient>()\n    .AddPolicyHandler(GetRetryPolicy())\n    .AddPolicyHandler(GetCircuitBreakerPolicy());\n\nstatic IAsyncPolicy<HttpResponseMessage> GetRetryPolicy()\n{\n    return HttpPolicyExtensions\n        .HandleTransientHttpError()\n        .WaitAndRetryAsync(3, retryAttempt => \n            TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)));\n}\n\nstatic IAsyncPolicy<HttpResponseMessage> GetCircuitBreakerPolicy()\n{\n    return HttpPolicyExtensions\n        .HandleTransientHttpError()\n        .CircuitBreakerAsync(5, TimeSpan.FromSeconds(30));\n}\n",
        "// CQRS with Dapper for queries\npublic class GetOrdersQueryHandler : IRequestHandler<GetOrdersQuery, List<OrderDto>>\n{\n    private readonly IDbConnection _db;\n\n    public async Task<List<OrderDto>> Handle(GetOrdersQuery request, CancellationToken ct)\n    {\n        var sql = @\"\n            SELECT o.Id, o.OrderDate, o.Status, o.TotalAmount,\n                   c.Name as CustomerName, c.Email as CustomerEmail\n            FROM Orders o\n            INNER JOIN Customers c ON o.CustomerId = c.Id\n            WHERE o.CustomerId = @CustomerId\n            AND o.Status IN @Statuses\n            ORDER BY o.OrderDate DESC\";\n\n        return (await _db.QueryAsync<OrderDto>(sql, new \n        { \n            request.CustomerId, \n            Statuses = request.StatusFilter \n        })).AsList();\n    }\n}\n",
        "// Git workflow commands\ngit checkout -b feature/add-payment-integration\ngit add .\ngit commit -m \"feat: integrate Stripe payment gateway\"\ngit push origin feature/add-payment-integration\ngit rebase main\ngit cherry-pick abc123def\n",
        "// Debugging session\n// Breakpoint: Line 45 in OrderService.cs\n// Watch: order.TotalAmount, customer.Balance\n// Call Stack: ProcessPayment > ValidateOrder > CalculateTotal\n// Locals: orderId=12345, items.Count=3, discount=0.15\n",
        "// Code review feedback\n// PR #234: Add user authentication middleware\n// ✅ LGTM - Good use of dependency injection\n// 💬 Consider: Add rate limiting for login attempts\n// ⚠️ Change requested: Missing XML docs on public methods\n// 🔧 Nitpick: Use string.IsNullOrEmpty instead of == \"\"\n",
        "// Unit test with xUnit and Moq\n[Theory]\n[InlineData(100, 0.1, 90)]\n[InlineData(50, 0.2, 40)]\npublic void ApplyDiscount_ValidInput_ReturnsDiscountedPrice(decimal price, decimal rate, decimal expected)\n{\n    var result = _calculator.ApplyDiscount(price, rate);\n    Assert.Equal(expected, result);\n}\n",
        "// SQL migration script\n-- Migration: V1.5.0__Add_Audit_Tables\nCREATE TABLE AuditLog (\n    Id BIGINT IDENTITY PRIMARY KEY,\n    EntityName NVARCHAR(100) NOT NULL,\n    EntityId NVARCHAR(50) NOT NULL,\n    Action NVARCHAR(20) NOT NULL,\n    ChangedBy NVARCHAR(100) NOT NULL,\n    ChangedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),\n    OldValues NVARCHAR(MAX),\n    NewValues NVARCHAR(MAX)\n);\nCREATE INDEX IX_AuditLog_EntityId ON AuditLog(EntityId);\nCREATE INDEX IX_AuditLog_ChangedAt ON AuditLog(ChangedAt DESC);\n",
        "// Logging with Serilog\nLog.Logger = new LoggerConfiguration()\n    .MinimumLevel.Information()\n    .WriteTo.Console()\n    .WriteTo.ApplicationInsights(telemetryConfig, TelemetryConverter.Traces)\n    .WriteTo.File(\"logs/app-.log\", rollingInterval: RollingInterval.Day)\n    .Enrich.WithProperty(\"Environment\", environment)\n    .Enrich.WithMachineName()\n    .CreateLogger();\n\n_logger.LogInformation(\"Order {OrderId} processed in {Duration}ms\", orderId, elapsed);\n",
        "// GitHub Actions workflow\nname: .NET CI\non:\n  push:\n    branches: [ main, develop ]\n  pull_request:\n    branches: [ main ]\njobs:\n  build:\n    runs-on: ubuntu-latest\n    steps:\n    - uses: actions/checkout@v3\n    - name: Setup .NET\n      uses: actions/setup-dotnet@v3\n      with:\n        dotnet-version: 8.0.x\n    - run: dotnet restore\n    - run: dotnet build --no-restore\n    - run: dotnet test --no-build --verbosity normal\n",
        "// OpenAPI/Swagger configuration\nservices.AddSwaggerGen(c =>\n{\n    c.SwaggerDoc(\"v1\", new OpenApiInfo \n    { \n        Title = \"Orders API\", \n        Version = \"v1\",\n        Description = \"Microservice for order management\"\n    });\n    var xmlFile = $\"{Assembly.GetExecutingAssembly().GetName().Name}.xml\";\n    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);\n    c.IncludeXmlComments(xmlPath);\n});\n",
        "// Dependency injection setup\nservices.AddScoped<IOrderService, OrderService>();\nservices.AddSingleton<IEmailService, SendGridEmailService>();\nservices.AddTransient<IPaymentGateway, StripePaymentGateway>();\nservices.AddDbContext<AppDbContext>(opt => \n    opt.UseSqlServer(config.GetConnectionString(\"Default\")));\nservices.AddStackExchangeRedisCache(opt =>\n    opt.Configuration = config[\"Redis:Connection\"]);\n",
        "// Integration test with WebApplicationFactory\npublic class OrdersApiTests : IClassFixture<WebApplicationFactory<Program>>\n{\n    private readonly HttpClient _client;\n    \n    public OrdersApiTests(WebApplicationFactory<Program> factory)\n    {\n        _client = factory.CreateClient();\n    }\n    \n    [Fact]\n    public async Task GetOrders_ReturnsSuccessStatusCode()\n    {\n        var response = await _client.GetAsync(\"/api/orders\");\n        response.EnsureSuccessStatusCode();\n        var orders = await response.Content.ReadFromJsonAsync<List<OrderDto>>();\n        Assert.NotNull(orders);\n    }\n}\n",
        "// Performance profiling notes\n// dotnet-trace collect --process-id 1234\n// dotnet-counters monitor --process-id 1234\n// BenchmarkDotNet results:\n// Method | Mean | Error | StdDev | Allocated\n// GetUser | 1.234 ms | 0.045 ms | 0.123 ms | 2.4 KB\n// CreateOrder | 3.567 ms | 0.089 ms | 0.234 ms | 5.8 KB\n",
        "// API versioning\nservices.AddApiVersioning(opt =>\n{\n    opt.DefaultApiVersion = new ApiVersion(1, 0);\n    opt.AssumeDefaultVersionWhenUnspecified = true;\n    opt.ReportApiVersions = true;\n});\n\n[ApiController]\n[ApiVersion(\"1.0\")]\n[ApiVersion(\"2.0\")]\n[Route(\"api/v{version:apiVersion}/[controller]\")]\npublic class OrdersController : ControllerBase\n{\n}\n",
        "// Feature flags with Azure App Configuration\nservices.AddFeatureManagement()\n    .AddFeatureFilter<PercentageFilter>()\n    .AddFeatureFilter<TimeWindowFilter>();\n\nif (await _featureManager.IsEnabledAsync(\"NewCheckoutFlow\"))\n{\n    return await _newCheckoutService.ProcessAsync(order);\n}\nreturn await _legacyCheckoutService.ProcessAsync(order);\n",
        "// Configuration management\nvar builder = new ConfigurationBuilder()\n    .SetBasePath(Directory.GetCurrentDirectory())\n    .AddJsonFile(\"appsettings.json\", optional: false)\n    .AddJsonFile($\"appsettings.{env}.json\", optional: true)\n    .AddEnvironmentVariables()\n    .AddAzureKeyVault(new Uri(kvUrl), new DefaultAzureCredential());\n\nvar connectionString = config[\"ConnectionStrings:Database\"];\nvar apiKey = config[\"ExternalServices:Payment:ApiKey\"];\n",
        "// Background job with Hangfire\nRecurringJob.AddOrUpdate(\n    \"process-pending-orders\",\n    () => _orderProcessor.ProcessPendingOrdersAsync(),\n    Cron.Minutely);\n\nBackgroundJob.Schedule(\n    () => _emailService.SendReminderAsync(userId),\n    TimeSpan.FromHours(24));\n"
    };

    /// <summary>
    /// Exports current snippets to a JSON file for customization.
    /// </summary>
    public static void ExportToJson(string path)
    {
        var options = new JsonSerializerOptions
        {
            WriteIndented = true
        };
        var json = JsonSerializer.Serialize(GetSnippets().ToArray(), options);
        File.WriteAllText(path, json);
        Console.WriteLine($"Exported {Count} snippets to: {path}");
    }
}
