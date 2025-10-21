using Microsoft.EntityFrameworkCore;
using Microsoft.SemanticKernel;
using TaskManager.Api.Data;
using TaskManager.Api.Repositories;
using TaskManager.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Configure SQLite Database
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Register repositories
builder.Services.AddScoped<ITaskRepository, TaskRepository>();

// Register services
builder.Services.AddScoped<ITaskService, TaskService>();

// Configure Semantic Kernel with OpenAI (Optional - commenting out to fix MCP server startup)
var openAiApiKey = builder.Configuration["OpenAI:ApiKey"];
if (!string.IsNullOrEmpty(openAiApiKey) && openAiApiKey != "your-openai-api-key-here" && openAiApiKey != "your-actual-api-key")
{
    var openAiModelId = builder.Configuration["OpenAI:ModelId"] ?? "gpt-4o-mini";

    var kernelBuilder = Kernel.CreateBuilder();
    kernelBuilder.AddOpenAIChatCompletion(
        modelId: openAiModelId,
        apiKey: openAiApiKey
    );

    // Register TaskPlugin - use service provider for scoped dependencies
    kernelBuilder.Plugins.AddFromType<TaskPlugin>();

    var kernel = kernelBuilder.Build();
    builder.Services.AddSingleton(kernel);

    // Register AI Service
    builder.Services.AddScoped<IAIService, AIService>();
}

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Seed database with sample data
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<ApplicationDbContext>();
    DbInitializer.Initialize(context);
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
