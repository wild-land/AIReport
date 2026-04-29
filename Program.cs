using SqlSugar;
using Microsoft.SemanticKernel.Embeddings;
using Microsoft.SemanticKernel.Connectors.OpenAI;
using AIStatement.Api.Services;
using AIStatement.Api.Services.DSL;
using AIStatement.Api.Services.Qdrant;
using OpenAI;
using OpenAI.Chat;

var builder = WebApplication.CreateBuilder(args);
AppContext.SetSwitch("System.Net.Http.SocketsHttpHandler.Http2UnencryptedSupport", true);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddMemoryCache(); // 启用内存缓存

// 配置 CORS（支持前端独立部署跨域请求）
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// 注册 UserService
builder.Services.AddScoped<IUserService, UserService>();

// 注册 DataSourceService
builder.Services.AddScoped<IDataSourceService, DataSourceService>();

// 配置 Embedding (Singleton)
builder.Services.AddSingleton<ITextEmbeddingGenerationService>(sp =>
{
    var config = builder.Configuration.GetSection("Embedding");
    string endpoint = config["Endpoint"] ?? "";
    var client = new HttpClient { BaseAddress = new Uri(endpoint) };
    // 增加超时时间，防止复杂推理中断
    client.Timeout = TimeSpan.FromSeconds(60);

    string apiKey = config["ApiKey"] ?? "";
    string embeddingModel = config["ModelId"] ?? "";

    // 使用 Semantic Kernel 的 OpenAI Connector
    return new OpenAITextEmbeddingGenerationService(embeddingModel, apiKey, httpClient: client);
});

// 配置 Qdrant HttpClient (RESTful API)
builder.Services.AddHttpClient("QdrantClient", client =>
{
    var config = builder.Configuration.GetSection("Qdrant");
    var urlStr = config["url"] ?? "http://localhost:6333";
    var apiKey = config["ApiKey"] ?? "";

    client.BaseAddress = new Uri(urlStr);
    if (!string.IsNullOrEmpty(apiKey))
    {
        client.DefaultRequestHeaders.Add("api-key", apiKey);
    }
    client.Timeout = TimeSpan.FromSeconds(30);
});

// 注册 Qdrant REST Service
builder.Services.AddSingleton<IQdrantRestService, QdrantRestService>();

// 移除 ISemanticTextMemory, 直接使用 VectorMemoryService
builder.Services.AddSingleton<IVectorMemoryService, VectorMemoryService>();

// 配置 SqlSugar
builder.Services.AddScoped<ISqlSugarClient>(s =>
{
    var connectionString = builder.Configuration.GetConnectionString("MySqlConnection");
    SqlSugarClient db = new SqlSugarClient(new ConnectionConfig()
    {
        ConnectionString = connectionString,
        DbType = DbType.MySql,
        IsAutoCloseConnection = true
    });

    // 可以在这里配置日志 AOP 等
    db.Aop.OnLogExecuting = (sql, pars) =>
    {
        Console.WriteLine(sql);
    };

    return db;
});

// 配置 OpenAI ChatClient (支持 OpenAI 兼容接口)
builder.Services.AddSingleton<ChatClient>(sp =>
{
    var config = builder.Configuration.GetSection("AI");
    string modelId = config["ModelId"] ?? "glm-4.7";
    string apiKey = config["ApiKey"] ?? "";
    string endpoint = config["Endpoint"] ?? "https://open.bigmodel.cn/api/paas/v4/";

    // 创建支持自定义 Endpoint 的 OpenAI 客户端
    var clientOptions = new OpenAIClientOptions
    {
        Endpoint = new Uri(endpoint),
        NetworkTimeout = TimeSpan.FromSeconds(180)
    };
    var openAiClient = new OpenAIClient(new System.ClientModel.ApiKeyCredential(apiKey), clientOptions);

    return openAiClient.GetChatClient(modelId);
});

// 注册 DSLParser（必须在 AIService 之前，因为 AIService 依赖它）
builder.Services.AddScoped<IDSLParser, DSLParser>();

// 注册 LLMResponseParser
builder.Services.AddScoped<ILLMResponseParser, LLMResponseParser>();

// 注册 AIService
builder.Services.AddScoped<IAIService, AIService>();

// 注册 ChatHistoryService
builder.Services.AddScoped<IChatHistoryService, ChatHistoryService>();

var app = builder.Build();

// 开启静态文件服务
app.UseDefaultFiles();
app.UseStaticFiles();

// 启用 CORS
app.UseCors();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();
app.MapControllers();

app.Run();
